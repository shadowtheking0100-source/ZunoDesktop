param(
    [Parameter(Mandatory = $false)]
    [string]$Version,

    [Parameter(Mandatory = $false)]
    [string]$Notes,

    [Parameter(Mandatory = $false)]
    [switch]$FrameworkDependent
)

$ErrorActionPreference = "Stop"
$ProjectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$CsprojPath = Join-Path $ProjectDir "ZunoDesktop.csproj"
$AppConfigPath = Join-Path $ProjectDir "AppConfig.cs"
$NotesPath = Join-Path $ProjectDir "RELEASE_NOTES.md"

$appCfg = Get-Content -Path $AppConfigPath -Raw -Encoding UTF8
$ownerMatch = [regex]::Match($appCfg, 'public const string GitHubOwner = "([^"]*)";')
$repoMatch = [regex]::Match($appCfg, 'public const string GitHubRepo = "([^"]*)";')
$Owner = $ownerMatch.Groups[1].Value
$Repo = $repoMatch.Groups[1].Value

if (-not $Owner -or $Owner -like "YOUR_*" -or -not $Repo) {
    Write-Host "GitHub repo is not configured yet. Launching setup-github.ps1..." -ForegroundColor Yellow
    & (Join-Path $ProjectDir "setup-github.ps1")
    $appCfg = Get-Content -Path $AppConfigPath -Raw -Encoding UTF8
    $Owner = [regex]::Match($appCfg, 'public const string GitHubOwner = "([^"]*)";').Groups[1].Value
    $Repo = [regex]::Match($appCfg, 'public const string GitHubRepo = "([^"]*)";').Groups[1].Value
}

[xml]$projXml = Get-Content -Path $CsprojPath -Encoding UTF8
$currentVer = ($projXml.Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1).Trim()

if (-not $Version) {
    $promptVer = Read-Host "Release version [current: $currentVer]"
    $Version = if ([string]::IsNullOrWhiteSpace($promptVer)) { $currentVer } else { $promptVer.Trim().TrimStart('v', 'V') }
} else {
    $Version = $Version.Trim().TrimStart('v', 'V')
}

if ($Version -ne $currentVer) {
    $csprojRaw = Get-Content -Path $CsprojPath -Raw -Encoding UTF8
    $csprojRaw = [regex]::Replace($csprojRaw, '<Version>[^<]*</Version>', "<Version>$Version</Version>")
    $csprojRaw = [regex]::Replace($csprojRaw, '<AssemblyVersion>[^<]*</AssemblyVersion>', "<AssemblyVersion>$Version.0</AssemblyVersion>")
    $csprojRaw = [regex]::Replace($csprojRaw, '<FileVersion>[^<]*</FileVersion>', "<FileVersion>$Version.0</FileVersion>")
    Set-Content -Path $CsprojPath -Value $csprojRaw -Encoding UTF8 -NoNewline
    Write-Host "Updated ZunoDesktop.csproj to v$Version" -ForegroundColor Green
}

if ($Notes) {
    Set-Content -Path $NotesPath -Value $Notes -Encoding UTF8
} elseif (Test-Path $NotesPath) {
    $Notes = (Get-Content -Path $NotesPath -Raw -Encoding UTF8).Trim()
}
if (-not $Notes) { $Notes = "Performance improvements and bug fixes." }

$OutDir = Join-Path $ProjectDir "release\$Version"
New-Item -ItemType Directory -Force -Path $OutDir | Out-Null

$selfContainedVal = if ($FrameworkDependent) { "false" } else { "true" }
Write-Host "Building Zuno v$Version (self-contained=$selfContainedVal)..." -ForegroundColor Cyan

& dotnet publish $CsprojPath `
    -c Release `
    -r win-x64 `
    --self-contained $selfContainedVal `
    -p:Version=$Version `
    -p:AssemblyVersion="$Version.0" `
    -p:FileVersion="$Version.0" `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $OutDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

$ExePath = Join-Path $OutDir "Zuno.exe"
$ShaPath = Join-Path $OutDir "Zuno.exe.sha256"
$ManifestPath = Join-Path $OutDir "zuno-desktop.json"

$Sha = (Get-FileHash -Path $ExePath -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -Path $ShaPath -Value "$Sha  Zuno.exe" -Encoding Ascii

$DownloadUrl = "https://github.com/$Owner/$Repo/releases/download/v$Version/Zuno.exe"
$Manifest = [ordered]@{
    version   = $Version
    notes     = $Notes
    url       = $DownloadUrl
    sha256    = $Sha
    mandatory = $false
} | ConvertTo-Json -Depth 4
Set-Content -Path $ManifestPath -Value $Manifest -Encoding UTF8

Write-Host ""
Write-Host "Built v$Version release files:" -ForegroundColor Green
Write-Host "  $ExePath"
Write-Host "  $ShaPath"
Write-Host "  $ManifestPath"

$ghCmd = Get-Command gh -ErrorAction SilentlyContinue
if ($ghCmd) {
    Write-Host ""
    Write-Host "GitHub CLI (gh) detected — publishing v$Version release to $Owner/$Repo..." -ForegroundColor Cyan
    & gh release create "v$Version" $ExePath $ShaPath $ManifestPath `
        --repo "$Owner/$Repo" `
        --title "Zuno Desktop v$Version" `
        --notes $Notes
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Published! All users will now receive the v$Version update popup." -ForegroundColor Green
        exit 0
    }
    Write-Host "gh release create failed — falling back to manual browser upload." -ForegroundColor Yellow
}

$ReleasePage = "https://github.com/$Owner/$Repo/releases/new?tag=v$Version&title=Zuno+Desktop+v$Version"
Write-Host ""
Write-Host "Opening release folder & GitHub Release page..." -ForegroundColor Yellow
Write-Host "Drag these 3 files into the GitHub release page and click 'Publish release':"
Write-Host "  1. Zuno.exe"
Write-Host "  2. Zuno.exe.sha256"
Write-Host "  3. zuno-desktop.json"
Start-Process explorer.exe $OutDir
Start-Process $ReleasePage
