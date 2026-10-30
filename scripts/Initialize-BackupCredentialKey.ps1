# Run locally once. Re-running preserves the existing credential encryption key.
$ErrorActionPreference = 'Stop'
$projectPath = Join-Path (Split-Path $PSScriptRoot -Parent) 'backend/src/SGA.Api/SGA.Api.csproj'
[xml]$projectXml = Get-Content -LiteralPath $projectPath -Raw
$secretsId = $projectXml.SelectSingleNode('//UserSecretsId').InnerText
if ([string]::IsNullOrWhiteSpace($secretsId)) { throw 'UserSecretsId nao encontrado no projeto da API.' }
Get-Command dotnet -ErrorAction Stop | Out-Null
if ($env:APPDATA) { $secretsBase = Join-Path $env:APPDATA 'Microsoft/UserSecrets' }
else { $secretsBase = Join-Path $env:HOME '.microsoft/usersecrets' }
$secretsPath = Join-Path (Join-Path $secretsBase $secretsId) 'secrets.json'
$settings = if (Test-Path -LiteralPath $secretsPath) { Get-Content -LiteralPath $secretsPath -Raw | ConvertFrom-Json } else { [pscustomobject]@{} }
function Read-BackupSetting([object]$Object, [string]$Key) {
    $direct = $Object.PSObject.Properties[$Key]
    if ($null -ne $direct) { return $direct.Value }
    $current = $Object
    foreach ($segment in $Key.Split(':')) {
        if ($null -eq $current) { return $null }
        $property = $current.PSObject.Properties[$segment]
        if ($null -eq $property) { return $null }
        $current = $property.Value
    }
    return $current
}
$activeId = $env:DatabaseBackups__ActiveEncryptionKeyId
if (-not $activeId) { $activeId = Read-BackupSetting $settings 'DatabaseBackups:ActiveEncryptionKeyId' }
if (-not $activeId) { $activeId = 'KEY_01' }
if ($activeId -notmatch '^[A-Za-z][A-Za-z0-9_]{0,63}$') { throw 'Identificador de chave invalido. Nenhuma chave foi substituida.' }
$keyName = 'DatabaseBackups:EncryptionKeys:' + $activeId
$storedKey = [Environment]::GetEnvironmentVariable('DatabaseBackups__EncryptionKeys__' + $activeId)
if (-not $storedKey) { $storedKey = Read-BackupSetting $settings $keyName }
if ($storedKey) {
    try { $decoded = [Convert]::FromBase64String($storedKey) } catch { throw 'Chave existente invalida. Nenhuma chave foi substituida.' }
    if ($decoded.Length -ne 32) { throw 'A chave existente precisa ter 32 bytes. Nenhuma chave foi substituida.' }
    [Array]::Clear($decoded, 0, $decoded.Length)
    & dotnet user-secrets set $keyName $storedKey --project $projectPath
    if ($LASTEXITCODE -ne 0) { throw 'Falha ao preservar a chave local.' }
    & dotnet user-secrets set 'DatabaseBackups:ActiveEncryptionKeyId' $activeId --project $projectPath
    if ($LASTEXITCODE -ne 0) { throw 'Falha ao configurar o identificador ativo.' }
    Write-Host 'Chave existente preservada. Reinicie a API local para carregar a configuracao.'
} else {
    if ((Read-BackupSetting $settings 'DatabaseBackups:ActiveEncryptionKeyId') -or $env:DatabaseBackups__ActiveEncryptionKeyId) { throw 'A chave ativa nao foi localizada. Restaure a configuracao original; nenhuma nova chave foi criada.' }
    $keyBytes = New-Object byte[] 32
    $random = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $random.GetBytes($keyBytes)
        $newKey = [Convert]::ToBase64String($keyBytes)
        & dotnet user-secrets set $keyName $newKey --project $projectPath
        if ($LASTEXITCODE -ne 0) { throw 'Falha ao salvar a chave local.' }
        & dotnet user-secrets set 'DatabaseBackups:ActiveEncryptionKeyId' $activeId --project $projectPath
        if ($LASTEXITCODE -ne 0) { throw 'Chave salva, mas falta configurar o identificador ativo. Execute este script novamente.' }
        Write-Host 'Protecao de credenciais configurada no perfil local, fora do projeto. Reinicie a API.'
    } finally {
        $random.Dispose()
        [Array]::Clear($keyBytes, 0, $keyBytes.Length)
        $newKey = $null
    }
}
$storedKey = $null
$settings = $null
