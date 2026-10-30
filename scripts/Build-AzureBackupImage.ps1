param(
    [ValidatePattern('^[a-zA-Z0-9-]+$')][string]$ResourceGroup = 'sga',
    [ValidatePattern('^[a-z][a-z0-9]{4,49}$')][string]$RegistryName = 'sgaauditbf90efaa',
    [ValidatePattern('^[a-zA-Z0-9-]+$')][string]$AppName = 'sga-audit',
    [ValidatePattern('^[a-zA-Z0-9-]+$')][string]$Slot = 'homolog',
    [ValidatePattern('^[a-fA-F0-9-]{36}$')][string]$SubscriptionId = 'bf90efaa-71af-4ddb-9827-8f1f3182f722',
    [string]$Location = 'eastus',
    [switch]$PrepareOnly
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
function Assert-Az([string]$Message) { if ($LASTEXITCODE -ne 0) { throw $Message } }
$releasePath = Join-Path $projectRoot 'release.json'
if (-not (Test-Path -LiteralPath $releasePath)) { throw 'Extraia o pacote na raiz do projeto SGA.' }
$release = Get-Content -LiteralPath $releasePath -Raw -Encoding UTF8 | ConvertFrom-Json
if ($release.version -notmatch '^\d+\.\d+\.\d+(-[A-Za-z0-9.-]+)?$') { throw 'Versao invalida em release.json.' }
foreach ($required in @('backend/src/SGA.Api/SGA.Api.csproj','frontend/package.json','frontend/package-lock.json','frontend/ui5.yaml','frontend/webapp/manifest.json','deploy/database-backups/Dockerfile')) {
    if (-not (Test-Path -LiteralPath (Join-Path $projectRoot $required))) { throw ('Arquivo ausente: ' + $required) }
}
$buildId = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + ([Guid]::NewGuid().ToString('N').Substring(0,8))
$imageTag = $release.version + '-' + $buildId
$contextRoot = Join-Path $projectRoot ('backend/artifacts/container-' + $buildId)
New-Item -ItemType Directory -Path $contextRoot -Force | Out-Null
$blockedDirectories = @('bin','obj','node_modules','artifacts','dist','.git','.vs','.idea','logs','upload','uploads')
$backendExtensions = @('.cs','.csproj','.props','.targets','.slnx','.ttf')
$frontendExtensions = @('.js','.xml','.json','.html','.css','.properties','.png','.jpg','.jpeg','.svg','.ico','.woff','.woff2','.ttf')
function Copy-SourceTree([string]$Source,[string]$Destination,[string[]]$Extensions) {
    foreach ($entry in Get-ChildItem -LiteralPath $Source -Force) {
        if (($entry.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0) { continue }
        if ($entry.PSIsContainer) {
            if ($blockedDirectories -contains $entry.Name) { continue }
            Copy-SourceTree $entry.FullName (Join-Path $Destination $entry.Name) $Extensions
        } else {
            if ($entry.Name -match '(?i)(^appsettings|secrets|credentials|^\.env)') { continue }
            $allowed = ($Extensions -contains $entry.Extension.ToLowerInvariant()) -or ($entry.Name -like 'LICENSE*.txt')
            if (-not $allowed) { continue }
            New-Item -ItemType Directory -Path $Destination -Force | Out-Null
            Copy-Item -LiteralPath $entry.FullName -Destination (Join-Path $Destination $entry.Name)
        }
    }
}
# Only selected source files enter the build context. No project-root upload.
Copy-SourceTree (Join-Path $projectRoot 'backend') (Join-Path $contextRoot 'backend') $backendExtensions
Copy-SourceTree (Join-Path $projectRoot 'frontend/webapp') (Join-Path $contextRoot 'frontend/webapp') $frontendExtensions
foreach ($file in @('package.json','package-lock.json','ui5.yaml')) {
    Copy-Item -LiteralPath (Join-Path $projectRoot ('frontend/' + $file)) -Destination (Join-Path $contextRoot ('frontend/' + $file))
}
Copy-Item -LiteralPath (Join-Path $projectRoot 'deploy/database-backups/Dockerfile') -Destination (Join-Path $contextRoot 'Dockerfile')
$ignorePath = Join-Path $projectRoot 'deploy/database-backups/Dockerfile.dockerignore'
if (Test-Path -LiteralPath $ignorePath) { Copy-Item -LiteralPath $ignorePath -Destination (Join-Path $contextRoot '.dockerignore') }
$release.generatedAt = [DateTimeOffset]::UtcNow.ToString('o')
$release.buildId = $buildId
$utf8 = [System.Text.UTF8Encoding]::new($false)
$releaseJson = $release | ConvertTo-Json -Depth 10
[IO.File]::WriteAllText((Join-Path $contextRoot 'release.json'), $releaseJson, $utf8)
[IO.File]::WriteAllText((Join-Path $contextRoot 'frontend/webapp/release.json'), $releaseJson, $utf8)
$projectFile = Join-Path $contextRoot 'backend/src/SGA.Api/SGA.Api.csproj'
[xml]$projectXml = Get-Content -LiteralPath $projectFile -Raw
$projectVersion = $projectXml.SelectSingleNode('//Version')
if ($null -eq $projectVersion -or $projectVersion.InnerText -ne $release.version) { throw 'Versao da API difere de release.json. A imagem nao foi enviada.' }
Write-Host ('SGA ' + $release.version + ' | Build ' + $buildId)
Write-Host ('Contexto preparado: ' + $contextRoot)
if ($PrepareOnly) { Write-Host 'Somente preparacao local. Nenhum comando Azure foi executado.'; return }
Get-Command az -ErrorAction Stop | Out-Null
& az account set --subscription $SubscriptionId
Assert-Az 'Falha ao selecionar a assinatura.'
$slotId = & az webapp show --resource-group $ResourceGroup --name $AppName --slot $Slot --query id -o tsv
Assert-Az 'Slot nao encontrado. Nenhum destino de publicacao foi alterado.'
if (-not $slotId) { throw 'Slot nao localizado.' }
$existing = & az acr show --name $RegistryName --query '{id:id,resourceGroup:resourceGroup,loginServer:loginServer}' -o json 2>$null
$registryFound = $LASTEXITCODE -eq 0
if ($registryFound) {
    $registry = $existing | ConvertFrom-Json
    if ($registry.resourceGroup -ne $ResourceGroup -or $registry.id -notlike ('/subscriptions/' + $SubscriptionId + '/*')) { throw 'O Registry existente pertence a outro grupo/assinatura. Informe o Registry correto.' }
} else {
    $available = & az acr check-name --name $RegistryName --query nameAvailable -o tsv
    Assert-Az 'Nao foi possivel verificar o nome do Registry.'
    if ($available -ne 'true') { throw 'Nome de Registry indisponivel. Execute novamente com -RegistryName NOME_UNICO.' }
    Write-Host ('Criando Azure Container Registry Basic: ' + $RegistryName)
    & az acr create --resource-group $ResourceGroup --name $RegistryName --location $Location --sku Basic --admin-enabled false -o none
    Assert-Az 'Falha ao criar o Registry.'
}
$loginServer = & az acr show --name $RegistryName --query loginServer -o tsv
Assert-Az 'Falha ao consultar o Registry.'
& az acr build --registry $RegistryName --image ('sga:' + $imageTag) --file Dockerfile --platform linux $contextRoot
Assert-Az 'Build da imagem falhou. Nenhum App Service foi alterado.'
$publication = [ordered]@{version=$release.version;buildId=$buildId;image=($loginServer+'/sga:'+$imageTag);registry=$RegistryName;subscriptionId=$SubscriptionId;resourceGroup=$ResourceGroup;appName=$AppName;slot=$Slot;context=$contextRoot}
$manifestPath = Join-Path (Split-Path $contextRoot -Parent) ('SGA-image-' + $buildId + '.json')
[IO.File]::WriteAllText($manifestPath, ($publication | ConvertTo-Json -Depth 5), $utf8)
Write-Host ('IMAGEM PRONTA: ' + $publication.image)
Write-Host ('Resumo da preparacao: ' + $manifestPath)
Write-Host 'Proxima etapa: configurar identidade, Blob privado, Key Vault e banco do slot antes de apontar a imagem.'
