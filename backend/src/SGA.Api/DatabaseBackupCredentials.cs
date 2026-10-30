using System.Security.Cryptography;
using System.Text;

using Npgsql;
using SGA.Domain.Entities;
namespace SGA.Api;

// A versioned key ring kept outside the database. Key Vault references may supply these settings.
public sealed class DatabaseBackupCredentials(IConfiguration config)
{
    public bool Configured {
        get {try{var key=Key(ActiveId);CryptographicOperations.ZeroMemory(key);return true;}catch{return false;}}
    }
    private string ActiveId=>config["DatabaseBackups:ActiveEncryptionKeyId"]??"";
    private byte[] Key(string id) {
        if(!DatabaseBackupRuntime.ValidKey(id))throw new CryptographicException("Credential key unavailable");
        var text=config["DatabaseBackups:EncryptionKeys:"+id];byte[] bytes;
        try{bytes=Convert.FromBase64String(text??"");}catch{throw new CryptographicException("Credential key unavailable");}
        if(bytes.Length!=32){CryptographicOperations.ZeroMemory(bytes);throw new CryptographicException("Credential key unavailable");}return bytes;
    }
    private static byte[] Purpose(Guid id)=>Encoding.UTF8.GetBytes("SGA.DatabaseBackupSource.Connection.v1|"+id.ToString("N"));
    public string Encrypt(Guid id,string connection) {
        var keyId=ActiveId;var key=Key(keyId);var nonce=RandomNumberGenerator.GetBytes(12);var tag=new byte[16];var plain=Encoding.UTF8.GetBytes(connection);var cipher=new byte[plain.Length];
        try{using var aes=new AesGcm(key,16);aes.Encrypt(nonce,plain,cipher,tag,Purpose(id));return string.Join('.',"v1",keyId,Convert.ToBase64String(nonce),Convert.ToBase64String(tag),Convert.ToBase64String(cipher));}
        finally{CryptographicOperations.ZeroMemory(key);CryptographicOperations.ZeroMemory(plain);}
    }
    public string Decrypt(Guid id,string encrypted) {
        var parts=encrypted.Split('.');if(parts.Length!=5||parts[0]!="v1")throw new CryptographicException("Invalid credential envelope");
        var key=Key(parts[1]);byte[]? plain=null;
        try {var nonce=Convert.FromBase64String(parts[2]);var tag=Convert.FromBase64String(parts[3]);var cipher=Convert.FromBase64String(parts[4]);
            if(nonce.Length!=12||tag.Length!=16||cipher.Length==0||cipher.Length>20000)throw new CryptographicException("Invalid credential envelope");
            plain=new byte[cipher.Length];using var aes=new AesGcm(key,16);aes.Decrypt(nonce,cipher,tag,plain,Purpose(id));return Encoding.UTF8.GetString(plain);
        } finally{CryptographicOperations.ZeroMemory(key);if(plain!=null)CryptographicOperations.ZeroMemory(plain);}
    }
    public (NpgsqlConnectionStringBuilder Connection,string Encrypted) Prepare(DatabaseBackupSource source,DatabaseSourceInput input,DatabaseBackupRuntime runtime) {
        var password=input.Password;
        if(string.IsNullOrEmpty(password)) {
            if(string.IsNullOrEmpty(source.EncryptedConnection))throw new ArgumentException("PASSWORD_REQUIRED");
            password=new NpgsqlConnectionStringBuilder(Decrypt(source.Id,source.EncryptedConnection)).Password;
        }
        var connection=new NpgsqlConnectionStringBuilder{Host=input.Server.Trim().ToLowerInvariant(),Port=input.Port,Database=input.DatabaseName.Trim(),Username=input.Username.Trim(),Password=password,SslMode=SslMode.VerifyFull};
        runtime.ValidateConnection(connection);
        return(connection,Encrypt(source.Id,connection.ConnectionString));
    }
    // Administrator projection is explicit. No password, encrypted envelope or connection string.
    public static object AdministrationView(DatabaseBackupSource x)=>new{x.Id,x.Name,x.Environment,x.Server,x.Port,x.DatabaseName,x.Username,x.Active,x.Revision,
        passwordConfigured=!string.IsNullOrEmpty(x.EncryptedConnection),legacyReference=!string.IsNullOrEmpty(x.ConnectionKey)&&string.IsNullOrEmpty(x.EncryptedConnection)};
}
