# Correcao segura SGA 1.37 - executar na raiz do projeto apos extrair o ZIP.
$ErrorActionPreference = 'Stop'
$raiz = 'C:\projetos\SGA_Corporativo'
$backend = Join-Path $raiz 'backend\src'
$original = Join-Path $backend 'SGA.Domain\Entities\Backup.cs'
$db = Join-Path $backend 'SGA.Infrastructure\Persistence\SgaDbContext.cs'
$oldEntity = Join-Path $backend 'SGA.Domain\Entities\BackupRestoreTest.cs'
$oldConfig = Join-Path $backend 'SGA.Infrastructure\Persistence\BackupRestoreTestConfiguration.cs'
$newEntity = Join-Path $backend 'SGA.Domain\Entities\BackupRestoreAuditTest.cs'
$newConfig = Join-Path $backend 'SGA.Infrastructure\Persistence\BackupRestoreAuditTestConfiguration.cs'
$endpoint = Join-Path $backend 'SGA.Api\BackupRestoreTestEndpoints.cs'
foreach($p in @($original,$db,$newEntity,$newConfig,$endpoint)) {
 if(!(Test-Path $p)){throw "Arquivo requerido nao encontrado: $p"}
}
if(-not (Select-String -Path $original -Pattern 'class BackupRestoreTest' -Quiet)) {throw 'Entidade original nao encontrada em Backup.cs'}
if(-not (Select-String -Path $newEntity -Pattern 'class BackupRestoreAuditTest' -Quiet)) {throw 'Pacote corrigido nao instalado: BackupRestoreAuditTest.cs'}
if(-not (Select-String -Path $newConfig -Pattern 'backup_restore_audit_tests' -Quiet)) {throw 'Configuracao da tabela separada nao encontrada'}
if(-not (Select-String -Path $endpoint -Pattern 'Set<BackupRestoreAuditTest>' -Quiet)) {throw 'Endpoint corrigido nao instalado'}
$timestamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$backup = Join-Path $raiz ("_backup_correcao_137_" + $timestamp)
New-Item -ItemType Directory -Path $backup -Force | Out-Null
foreach($p in @($db,$oldEntity,$oldConfig,$newEntity,$newConfig,$endpoint)) {
 if(Test-Path $p) {Copy-Item $p -Destination (Join-Path $backup ([IO.Path]::GetFileName($p))) -Force}
}
$txt = Get-Content -Raw -Path $db
if($txt -notmatch 'DbSet<BackupRestoreAuditTest>') {
  $anchor = 'public DbSet<BackupRestoreTest> BackupRestoreTests => Set<BackupRestoreTest>();'
  if(-not $txt.Contains($anchor)) {throw 'Linha original do DbContext nao localizada. Nao alterei ou exclui arquivos.'}
  $txt=$txt.Replace($anchor, $anchor + [Environment]::NewLine + '    public DbSet<BackupRestoreAuditTest> BackupRestoreAuditTests => Set<BackupRestoreAuditTest>();')
  [IO.File]::WriteAllText($db,$txt,[Text.UTF8Encoding]::new($false))
}
# Retira somente os dois arquivos que foram acrescentados por engano na Fase 1.
# O arquivo Backup.cs original e BackupConfigurations.cs NAO sao alterados.
if(Test-Path $oldEntity){
 if(-not (Select-String -Path $oldEntity -Pattern 'class BackupRestoreTest' -Quiet)) {throw 'BackupRestoreTest.cs inesperado: nao removido.'}
 Remove-Item $oldEntity -Force
}
if(Test-Path $oldConfig){
 if(-not (Select-String -Path $oldConfig -Pattern 'class BackupRestoreTestConfiguration' -Quiet)) {throw 'Configuracao antiga inesperada: nao removida.'}
 Remove-Item $oldConfig -Force
}
Write-Host "Copia de seguranca: $backup"
Write-Host 'Conflito de entidades corrigido. Compile a API.'
dotnet build (Join-Path $backend 'SGA.Api\SGA.Api.csproj') -c Release
if($LASTEXITCODE -ne 0){throw 'A compilacao falhou. Nao execute migrations.'}
Write-Host 'Compilacao OK. Nao execute migracao sem validar o SQL gerado.'
