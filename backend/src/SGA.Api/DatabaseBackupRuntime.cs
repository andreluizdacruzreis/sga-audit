using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Npgsql;
using SGA.Domain.Entities;
namespace SGA.Api;

// Only this service resolves environment/Key Vault references. Never return its values to the API.
public sealed class DatabaseBackupRuntime(IConfiguration config,IWebHostEnvironment environment)
{
    public static bool ValidKey(string? key)=>key!=null&&Regex.IsMatch(key,@"\A[A-Za-z][A-Za-z0-9_]{0,63}\z");
    public bool Enabled=>config.GetValue<bool>("DatabaseBackups:Enabled");
    private string Dump=>config["DatabaseBackups:PgDumpPath"]??"";
    public bool Temporary=>string.Equals(config["DatabaseBackups:StorageMode"],"Temporary",StringComparison.OrdinalIgnoreCase);
    private bool ModeKnown=>string.IsNullOrEmpty(config["DatabaseBackups:StorageMode"])||Temporary||string.Equals(config["DatabaseBackups:StorageMode"],"Auto",StringComparison.OrdinalIgnoreCase);
    private bool Blob=>!Temporary&&!string.IsNullOrWhiteSpace(config["DatabaseBackups:BlobContainerUri"]);
    public string DeliveryMode=>Temporary?"Temporary":Blob?"Blob":"Development";
    public bool SingleInstanceConfirmed=>config.GetValue<bool>("DatabaseBackups:TemporarySingleInstance");
    public long MaxBytes=>Math.Clamp(config.GetValue<long?>("DatabaseBackups:MaxBytes")??(Temporary?512L*1024*1024:5L*1024*1024*1024),1024*1024,50L*1024*1024*1024);
    public long MaxStoredBytes=>Math.Clamp(config.GetValue<long?>("DatabaseBackups:MaxStoredBytes")??(Temporary?1024L*1024*1024:20L*1024*1024*1024),MaxBytes,500L*1024*1024*1024);
    public int TimeoutMinutes=>Math.Clamp(config.GetValue<int?>("DatabaseBackups:TimeoutMinutes")??60,1,360);
    public int RetentionHours=>Math.Clamp(config.GetValue<int?>("DatabaseBackups:RetentionHours")??(Temporary?2:24),1,168);
    public bool Ready() {
        try {
            if(!Enabled||!ModeKnown||!Path.IsPathFullyQualified(Dump)||!File.Exists(Dump))return false;
            if(Temporary&&!SingleInstanceConfirmed)return false;
            if(Blob) {if(!Uri.TryCreate(config["DatabaseBackups:BlobContainerUri"],UriKind.Absolute,out var u)||u.Scheme!="https"||!string.IsNullOrEmpty(u.Query)||!string.IsNullOrEmpty(u.UserInfo))return false;}
            else if(!Temporary&&!environment.IsDevelopment())return false;
            if(!Blob&&string.IsNullOrWhiteSpace(config["DatabaseBackups:StoragePath"]))return false;
            var provision=config["DatabaseBackups:ProvisionReadyFile"];
            if(!string.IsNullOrWhiteSpace(provision)&&(!Path.IsPathFullyQualified(provision)||!File.Exists(provision)))return false;
            var certificate=config["DatabaseBackups:SslRootCertificate"];
            if(!string.IsNullOrWhiteSpace(certificate)&&(!Path.IsPathFullyQualified(certificate)||!File.Exists(certificate)))return false;
            _=StorageRoot;return true;
        }catch{return false;}
    }
    // Temporary delivery is intentionally local to one API instance. Never expose its path.
    public bool Available(Guid id) {
        if(!Temporary)return true;
        try {var file=new FileInfo(FilePath(id));return file.Exists&&file.Length>5;}catch{return false;}
    }
    public bool HasCapacity() {
        if(!Temporary)return true;
        try{return new DriveInfo(StorageRoot).AvailableFreeSpace>=MaxBytes+128L*1024*1024;}catch{return false;}
    }
    public void CleanupTemporaryOrphans(IReadOnlySet<Guid> retained) {
        if(!Temporary)return;
        foreach(var path in Directory.EnumerateFiles(StorageRoot).Take(2000)) {
            var extension=Path.GetExtension(path);if(extension!=".backup"&&extension!=".pgpass")continue;
            if(!Guid.TryParseExact(Path.GetFileNameWithoutExtension(path),"N",out var id)||(extension==".backup"&&retained.Contains(id)))continue;
            try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}
        }
    }
    public string StorageRoot {
        get {
            var configured=config["DatabaseBackups:StoragePath"]??Path.Combine(Path.GetTempPath(),"sga-private-dumps");
            if(!Path.IsPathFullyQualified(configured))throw new InvalidOperationException("Absolute private storage required");
            var root=Path.TrimEndingDirectorySeparator(Path.GetFullPath(configured));
            if(root==Path.GetPathRoot(root)||root==Path.TrimEndingDirectorySeparator(Path.GetTempPath()))throw new InvalidOperationException("Dedicated private directory required");
            if(new DirectoryInfo(root).LinkTarget!=null)throw new InvalidOperationException("Private directory cannot be a symbolic link");
            var web=Path.GetFullPath(environment.WebRootPath??Path.Combine(environment.ContentRootPath,"wwwroot"));
            if(root.Equals(web,StringComparison.OrdinalIgnoreCase)||root.StartsWith(web+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Private storage required");
            if(OperatingSystem.IsWindows())Directory.CreateDirectory(root);
            else Directory.CreateDirectory(root,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
            if(!OperatingSystem.IsWindows())File.SetUnixFileMode(root,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
            return root;
        }
    }
    private BlobContainerClient Container()=>new(new Uri(config["DatabaseBackups:BlobContainerUri"]!),new DefaultAzureCredential());
    public string FilePath(Guid id)=>Path.Combine(StorageRoot,id.ToString("N")+".backup");
    private async Task<BlobContainerClient> PrivateContainer(CancellationToken ct) {
        var container=Container();var properties=await container.GetPropertiesAsync(cancellationToken:ct);
        if(properties.Value.PublicAccess!=PublicAccessType.None)throw new InvalidOperationException("Private container required");return container;
    }
    public async Task<Stream> Open(Guid id,CancellationToken ct) {
        if(Blob)return await (await PrivateContainer(ct)).GetBlobClient(id.ToString("N")+".backup").OpenReadAsync(cancellationToken:ct);
        return new FileStream(FilePath(id),FileMode.Open,FileAccess.Read,FileShare.Read,65536,FileOptions.Asynchronous|FileOptions.SequentialScan);
    }
    public async Task Delete(Guid id,CancellationToken ct) {
        if(Blob)await Container().GetBlobClient(id.ToString("N")+".backup").DeleteIfExistsAsync(cancellationToken:ct);
        File.Delete(FilePath(id));
        File.Delete(Path.Combine(StorageRoot,id.ToString("N")+".pgpass"));
    }
    public NpgsqlConnectionStringBuilder Connection(string key) {
        if(!ValidKey(key))throw new InvalidOperationException("Invalid reference");
        var value=config["DatabaseBackups:Connections:"+key];
        if(string.IsNullOrWhiteSpace(value)||value.StartsWith("@Microsoft.KeyVault",StringComparison.Ordinal))throw new InvalidOperationException("Missing connection");
        return ValidateConnection(new NpgsqlConnectionStringBuilder(value));
    }
    public NpgsqlConnectionStringBuilder Connection(DatabaseBackupSource source) {
        if(string.IsNullOrEmpty(source.EncryptedConnection))return Connection(source.ConnectionKey);
        return ValidateConnection(new NpgsqlConnectionStringBuilder(new DatabaseBackupCredentials(config).Decrypt(source.Id,source.EncryptedConnection)));
    }
    public NpgsqlConnectionStringBuilder ValidateConnection(NpgsqlConnectionStringBuilder c) {
        // Explicit allowlist of Azure PostgreSQL hosts; no arbitrary destination supplied by a browser.
        var hosts=(config["DatabaseBackups:AllowedHosts"]??"").Split(',',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries);
        if(!hosts.Contains(c.Host,StringComparer.OrdinalIgnoreCase)||!Regex.IsMatch(c.Host??"",@"\A[a-zA-Z0-9-]+\.postgres\.database\.azure\.com\z")||c.Port!=5432||string.IsNullOrWhiteSpace(c.Database)||string.IsNullOrWhiteSpace(c.Username)||string.IsNullOrEmpty(c.Password)||c.SslMode!=SslMode.VerifyFull)throw new InvalidOperationException("Connection rejected");
        if(c.Database!.Length>63||c.Database.IndexOfAny(['=',':','/','\\','*'])>=0)throw new InvalidOperationException("Invalid database name");
        foreach(var v in new[]{c.Database,c.Username,c.Password})if(v!.IndexOfAny(['\r','\n','\0'])>=0)throw new InvalidOperationException("Invalid connection");
        return c;
    }
    private static string Escape(string value)=>value.Replace("\\","\\\\").Replace(":","\\:");
    public Task<(long Size,string Hash)> Generate(Guid id,string key,CancellationToken stopping,Func<CancellationToken,Task>? heartbeat=null)=>GenerateCore(id,Connection(key),stopping,heartbeat);
    public Task<(long Size,string Hash)> Generate(Guid id,DatabaseBackupSource source,CancellationToken stopping,Func<CancellationToken,Task>? heartbeat=null)=>GenerateCore(id,Connection(source),stopping,heartbeat);
    private async Task<(long Size,string Hash)> GenerateCore(Guid id,NpgsqlConnectionStringBuilder c,CancellationToken stopping,Func<CancellationToken,Task>? heartbeat) {
        if(!Ready())throw new InvalidOperationException("Executor unavailable");
        if(!HasCapacity())throw new IOException("Insufficient temporary capacity");
        var destination=FilePath(id);
        // Per-job password file: no password in arguments or PGPASSWORD environment.
        var pass=Path.Combine(StorageRoot,id.ToString("N")+".pgpass");
        using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stopping);timeout.CancelAfter(TimeSpan.FromMinutes(TimeoutMinutes));
        if(heartbeat!=null)await heartbeat(timeout.Token);
        async Task Monitor() {
            if(heartbeat==null)return;
            try {while(true){await Task.Delay(TimeSpan.FromSeconds(5),timeout.Token);await heartbeat(timeout.Token);}}
            catch(OperationCanceledException) when(timeout.IsCancellationRequested) { }
            catch {timeout.Cancel();}
        }
        var monitor=Monitor();
        try {
            var mode=UnixFileMode.UserRead|UnixFileMode.UserWrite;
            var privateOptions=new FileStreamOptions{Mode=FileMode.CreateNew,Access=FileAccess.Write};
            if(!OperatingSystem.IsWindows())privateOptions.UnixCreateMode=mode;
            await using(var f=new FileStream(pass,privateOptions)) {
                await using var w=new StreamWriter(f);await w.WriteAsync($"{Escape(c.Host!)}:{c.Port}:{Escape(c.Database!)}:{Escape(c.Username!)}:{Escape(c.Password!)}\n");
            }
            var outputOptions=new FileStreamOptions{Mode=FileMode.CreateNew,Access=FileAccess.Write};
            if(!OperatingSystem.IsWindows())outputOptions.UnixCreateMode=mode;
            using(var placeholder=new FileStream(destination,outputOptions)){}
            var start=new ProcessStartInfo(Dump){UseShellExecute=false,RedirectStandardError=true,RedirectStandardOutput=true,CreateNoWindow=true};
            foreach(var k in start.Environment.Keys.Where(k=>k.StartsWith("PG",StringComparison.OrdinalIgnoreCase)).ToArray())start.Environment.Remove(k);
            start.Environment["PGHOST"]=c.Host;start.Environment["PGPORT"]=c.Port.ToString();start.Environment["PGDATABASE"]=c.Database;start.Environment["PGUSER"]=c.Username;
            start.Environment["PGPASSFILE"]=pass;start.Environment["PGSSLMODE"]="verify-full";start.Environment["PGCONNECT_TIMEOUT"]="30";start.Environment["PGAPPNAME"]="SGA-Backup";
            var ca=config["DatabaseBackups:SslRootCertificate"];if(!string.IsNullOrWhiteSpace(ca))start.Environment["PGSSLROOTCERT"]=ca;
            foreach(var a in new[]{"--format=custom","--no-owner","--no-acl","--no-password","--lock-wait-timeout=30000","--file",destination})start.ArgumentList.Add(a);
            using var process=new Process{StartInfo=start};process.Start();
            // Drain and discard diagnostics: server errors can contain database/user details or data.
            var err=process.StandardError.BaseStream.CopyToAsync(Stream.Null);var stdout=process.StandardOutput.BaseStream.CopyToAsync(Stream.Null);
            try {
                while(!process.HasExited) {
                    timeout.Token.ThrowIfCancellationRequested();
                    if(File.Exists(destination)&&new FileInfo(destination).Length>MaxBytes)throw new IOException("Size limit");
                    await Task.Delay(500,timeout.Token);
                }
                await Task.WhenAll(err,stdout);if(process.ExitCode!=0)throw new InvalidOperationException("Dump failed");
            } catch {if(!process.HasExited){process.Kill(true);await process.WaitForExitAsync(CancellationToken.None);}await Task.WhenAll(err,stdout);throw;}
            var size=new FileInfo(destination).Length;if(size<=5||size>MaxBytes)throw new IOException("Size limit");
            await using(var f=File.OpenRead(destination)) {
                var header=new byte[5];await f.ReadExactlyAsync(header,timeout.Token);if(!header.SequenceEqual("PGDMP"u8.ToArray()))throw new IOException("Invalid dump");
            }
            string hash;await using(var f=File.OpenRead(destination))hash=Convert.ToHexString(await SHA256.HashDataAsync(f,timeout.Token)).ToLowerInvariant();
            if(Blob){await (await PrivateContainer(timeout.Token)).GetBlobClient(id.ToString("N")+".backup").UploadAsync(destination,overwrite:false,cancellationToken:timeout.Token);File.Delete(destination);}
            return(size,hash);
        }catch {File.Delete(destination);throw;}finally {timeout.Cancel();await monitor;File.Delete(pass);}
    }
}
