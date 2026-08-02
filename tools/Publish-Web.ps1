[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$PackageName = "FoxholeCombatLab-Web-CloudflareDrop.zip",
    [switch]$Aot
)

$ErrorActionPreference = "Stop"
$projectRoot = [System.IO.Path]::GetFullPath(
    (Join-Path $PSScriptRoot ".."))
$artifactsRoot = [System.IO.Path]::GetFullPath(
    (Join-Path $projectRoot "artifacts"))
$publishRoot = [System.IO.Path]::GetFullPath(
    (Join-Path $artifactsRoot "web\publish"))
$packageRoot = [System.IO.Path]::GetFullPath(
    (Join-Path $artifactsRoot "packages"))
$archivePath = Join-Path $packageRoot $PackageName
$webProject = Join-Path $projectRoot `
    "src\FoxholeCombatSim.Web\FoxholeCombatSim.Web.csproj"

if (-not $publishRoot.StartsWith(
    $artifactsRoot + [System.IO.Path]::DirectorySeparatorChar,
    [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "Refusing to clean a publish path outside the artifacts directory."
}

if (Test-Path -LiteralPath $publishRoot) {
    Remove-Item -LiteralPath $publishRoot -Recurse -Force
}

New-Item -ItemType Directory -Force -Path `
    $publishRoot, $packageRoot | Out-Null

$publishArguments = @(
    "publish",
    $webProject,
    "-c", $Configuration,
    "-o", $publishRoot)

if ($Aot) {
    $publishArguments += "-p:RunAOTCompilation=true"
}

dotnet @publishArguments

if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

$siteRoot = Join-Path $publishRoot "wwwroot"
$indexPath = Join-Path $siteRoot "index.html"
if (-not (Test-Path -LiteralPath $indexPath)) {
    throw "Published web output does not contain index.html."
}

if (Test-Path -LiteralPath $archivePath) {
    Remove-Item -LiteralPath $archivePath -Force
}

# Compress-Archive writes Windows path separators into ZIP entry names.
# Some static-hosting uploaders, including Cloudflare Drop, only recognize
# the ZIP-standard forward slash and otherwise lose every nested directory.
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

$archiveStream = [System.IO.File]::Open(
    $archivePath,
    [System.IO.FileMode]::CreateNew)
$zipArchive = New-Object System.IO.Compression.ZipArchive(
    $archiveStream,
    [System.IO.Compression.ZipArchiveMode]::Create,
    $false)

try {
    Get-ChildItem -LiteralPath $siteRoot -File -Recurse | ForEach-Object {
        $relativePath = $_.FullName.Substring($siteRoot.Length).TrimStart(
            [char[]]@('\', '/'))
        $entryName = $relativePath.Replace('\', '/')

        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
            $zipArchive,
            $_.FullName,
            $entryName,
            [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
    }
}
finally {
    $zipArchive.Dispose()
    $archiveStream.Dispose()
}

$archive = Get-Item -LiteralPath $archivePath
Write-Host "Cloudflare Drop package: $($archive.FullName)"
Write-Host "Size: $([Math]::Round($archive.Length / 1MB, 2)) MB"
