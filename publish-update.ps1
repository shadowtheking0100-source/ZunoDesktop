param(
    [Parameter(Mandatory = $true)]
    [string]$Version,

    [Parameter(Mandatory = $false)]
    [string]$Notes = "Performance improvements, smoother UI, and stability fixes.",

    [Parameter(Mandatory = $true)]
    [string]$DownloadUrl,

    [Parameter(Mandatory = $false)]
    [switch]$SelfContained
)

$ErrorActionPreference = "Stop"

$ProjectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RootDir = Split-Path -Parent $ProjectDir
$WebPublicDownloads = Join-Path (Split-Path -Parent $RootDir) "yaptok-main\public\downloads"
$OutDir = Join-Path $ProjectDir "release\$Version"

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$publishArgs = @(
    "publish",
    (Join-Path $ProjectDir "ZunoDesktop.csproj"),
    "-c", "Release",
    "-r", "win-x64",
    "-p:Version=$Version",
    "-p:AssemblyVersion=$Version.0",
    "-p:FileVersion=$Version.0",
    "-p:PublishSingleFile=true",
    "-p:IncludeNativeLibrariesForSelfExtract=true",
    "-o", $OutDir
)

if ($SelfContained) {
    $publishArgs += "--self-contained"
    $publishArgs += "true"
} else {
    $publishArgs += "--self-contained"
    $publishArgs += "false"
}

Write-Host "Building Zuno v$Version..." -ForegroundColor Cyan
& dotnet @publishArgs
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

$ExePath = Join-Path $OutDir "Zuno.exe"
if (-not (Test-Path $ExePath)) { throw "Expected Zuno.exe not found at $ExePath" }

$Sha256 = (Get-FileHash -Path $ExePath -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -Path (Join-Path $OutDir "Zuno.exe.sha256") -Value "$Sha256  Zuno.exe" -Encoding Ascii

$Manifest = [ordered]@{
    version   = $Version
    notes     = $Notes
    url       = $DownloadUrl
    sha256    = $Sha256
    mandatory = $false
} | ConvertTo-Json -Depth 4

$ManifestOut = Join-Path $OutDir "zuno-desktop.json"
Set-Content -Path $ManifestOut -Value $Manifest -Encoding UTF8

if (Test-Path (Split-Path -Parent $WebPublicDownloads)) {
    New-Item -ItemType Directory -Force -Path $WebPublicDownloads | Out-Null
    Copy-Item -Path $ManifestOut -Destination (Join-Path $WebPublicDownloads "zuno-desktop.json") -Force
    Write-Host "Synced manifest to $WebPublicDownloads\zuno-desktop.json" -ForegroundColor Green
}

Write-Host ""
Write-Host "Release v$Version ready!" -ForegroundColor Green
Write-Host "  EXE:      $ExePath"
Write-Host "  SHA-256:  $Sha256"
Write-Host "  Manifest: $ManifestOut"
Write-Host ""
Write-Host "Next step: upload $ExePath to $DownloadUrl (e.g. GitHub Release) and redeploy Next.js (if hosting zuno-desktop.json on Vercel)."
