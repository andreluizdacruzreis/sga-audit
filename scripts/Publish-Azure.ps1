param(
    [ValidatePattern('^[a-zA-Z0-9-]+$')][string]$AppName = "sga-audit",
    [ValidatePattern('^[a-zA-Z0-9_.()-]+$')][string]$ResourceGroup = "sga",
    [ValidatePattern('^[a-zA-Z0-9-]*$')][string]$Slot = ""
)
$ErrorActionPreference = "Stop"
$slotArgument = if ($Slot) { " --slot " + $Slot } else { "" }
$projectRoot = Split-Path $PSScriptRoot -Parent
$frontendPath = Join-Path $projectRoot "frontend"
$release = Get-Content -LiteralPath (Join-Path $projectRoot "release.json") -Raw -Encoding UTF8 | ConvertFrom-Json
$semver = '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-(0|[1-9][0-9]*|[0-9]*[A-Za-z-][0-9A-Za-z-]*)(\.(0|[1-9][0-9]*|[0-9]*[A-Za-z-][0-9A-Za-z-]*))*)?$'
if ($release.version -notmatch $semver) { throw "Versao invalida em release.json. Use MAJOR.MINOR.PATCH ou uma candidata, como 1.1.0-rc.1." }
if (-not (Test-Path (Join-Path $projectRoot "CHANGELOG.md"))) { throw "CHANGELOG.md ausente." }
$buildId = (Get-Date -Format "yyyyMMdd-HHmmss") + "-" + ([guid]::NewGuid().ToString("N").Substring(0, 8))
$artifactsPath = Join-Path $projectRoot "backend/artifacts"
$runPath = Join-Path $artifactsPath ("publicacao-" + $buildId)
$outputPath = Join-Path $runPath "api"
$frontendBuildPath = Join-Path $runPath "frontend"
$zipPath = Join-Path $artifactsPath ("SGA-" + $release.version + "-" + $buildId + ".zip")
$partialZipPath = $zipPath + ".partial"
New-Item -ItemType Directory -Force -Path $runPath | Out-Null
$release.generatedAt = [DateTimeOffset]::UtcNow.ToString("o")
$release.buildId = $buildId
$releaseJson = $release | ConvertTo-Json -Depth 10
$utf8 = [System.Text.UTF8Encoding]::new($false)
Write-Host ("SGA versao " + $release.version + " | Destino: " + $ResourceGroup + "/" + $AppName)

Push-Location $frontendPath
try {
    if (Test-Path "package-lock.json") { npm ci } else { npm install }
    if ($LASTEXITCODE -ne 0) { throw "Falha ao instalar dependencias do frontend." }
    npm run build -- --dest $frontendBuildPath
    if ($LASTEXITCODE -ne 0) { throw "Falha no build do frontend." }
} finally { Pop-Location }

dotnet publish (Join-Path $projectRoot "backend/src/SGA.Api/SGA.Api.csproj") -c Release -o $outputPath ("-p:Version=" + $release.version) ("-p:InformationalVersion=" + $release.version)
if ($LASTEXITCODE -ne 0) { throw "Falha ao publicar a API." }

foreach ($script in @("startup-sga.sh", "install-backup-tools.sh")) {
    $source = Join-Path $PSScriptRoot $script
    if (-not (Test-Path -LiteralPath $source)) { throw "Script de inicializacao ausente: $script" }
    $scriptText = (Get-Content -LiteralPath $source -Raw -Encoding UTF8).Replace("`r`n", "`n").Replace("`r", "`n")
    [System.IO.File]::WriteAllText((Join-Path $outputPath $script), $scriptText, $utf8)
}
$webRoot = Join-Path $outputPath "wwwroot"
New-Item -ItemType Directory -Force -Path $webRoot | Out-Null
Copy-Item (Join-Path $frontendBuildPath "*") $webRoot -Recurse -Force
[System.IO.File]::WriteAllText((Join-Path $outputPath "release.json"), $releaseJson, $utf8)
[System.IO.File]::WriteAllText((Join-Path $webRoot "release.json"), $releaseJson, $utf8)
[System.IO.File]::WriteAllText((Join-Path $runPath "release.json"), $releaseJson, $utf8)
Copy-Item (Join-Path $projectRoot "CHANGELOG.md") (Join-Path $runPath "CHANGELOG.md")
$apiRelease = Get-Content (Join-Path $outputPath "release.json") -Raw -Encoding UTF8 | ConvertFrom-Json
$uiRelease = Get-Content (Join-Path $webRoot "release.json") -Raw -Encoding UTF8 | ConvertFrom-Json
if ($apiRelease.version -ne $uiRelease.version -or $apiRelease.buildId -ne $uiRelease.buildId -or $apiRelease.generatedAt -ne $uiRelease.generatedAt) { throw "API e interface com metadados divergentes." }
foreach ($required in @("startup-sga.sh", "install-backup-tools.sh", "SGA.Api.dll", "release.json", "wwwroot/release.json", "wwwroot/index.html", "wwwroot/Component.js", "wwwroot/resources/sap-ui-core.js")) {
    if (-not (Test-Path (Join-Path $outputPath $required))) { throw "Arquivo ausente no pacote: $required" }
}
$preloadPath = Join-Path $outputPath "wwwroot/Component-preload.js"
if (-not (Test-Path $preloadPath)) { throw "Component-preload.js ausente no build." }
$preloadContent = Get-Content -LiteralPath $preloadPath -Raw -Encoding UTF8
foreach ($feature in @("ticketCategories", "ticketSlas", "TicketSlas.controller", "ticketCalendars", "TicketCalendars.controller", "ticketSlaAlerts", "TicketSlaAlerts.controller", "ticketSlaContacts", "TicketOverview", "onStateCard", "_rate", "Knowledge.controller", "knowledge", "TicketHr", "onResumeHr", "TicketAccess", "onCreateAccess", "onLicenses", "onCoordinators", "Changes.controller", "changes", "onCalendarSelect", "Problems.controller", "problems", "onCreateProblem", "WorkCenter.controller", "workCenter", "onOpenWorkItem")) {
    if (-not $preloadContent.Contains($feature)) { throw "Frontend incompleto: recurso $feature ausente do preload. Pacote nao gerado." }
}
# Grava caminhos ZIP com /, inclusive no Windows PowerShell 5.1.
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = (Resolve-Path $outputPath).Path.TrimEnd([char[]]"\/")
$archive = [System.IO.Compression.ZipFile]::Open($partialZipPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in Get-ChildItem -LiteralPath $root -Recurse -File) {
        $entryName = $file.FullName.Substring($root.Length + 1).Replace('\', '/')
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $file.FullName, $entryName, [System.IO.Compression.CompressionLevel]::Fastest) | Out-Null
    }
} finally { $archive.Dispose() }
$check = [System.IO.Compression.ZipFile]::OpenRead($partialZipPath)
try {
    if (@($check.Entries | Where-Object { $_.FullName.Contains('\') }).Count -gt 0) { throw "ZIP contem caminhos incompativeis com Linux." }
    foreach ($entry in @("startup-sga.sh", "install-backup-tools.sh", "SGA.Api.dll", "release.json", "wwwroot/release.json", "wwwroot/index.html", "wwwroot/resources/sap-ui-core.js")) {
        if ($null -eq $check.GetEntry($entry)) { throw "Entrada ausente no ZIP: $entry" }
    }
} finally { $check.Dispose() }
Move-Item -LiteralPath $partialZipPath -Destination $zipPath
Write-Host "Pacote completo gerado: $zipPath"
Write-Host "Execute o comando abaixo somente apos a geracao bem-sucedida:"
Write-Host ('az webapp deploy --resource-group ' + $ResourceGroup + ' --name ' + $AppName + $slotArgument + ' --src-path "' + $zipPath + '" --type zip')
