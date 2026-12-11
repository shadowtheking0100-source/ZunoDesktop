param(
    [Parameter(Mandatory = $false)]
    [string]$Owner,

    [Parameter(Mandatory = $false)]
    [string]$Repo
)

$ErrorActionPreference = "Stop"
$ProjectDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$AppConfigPath = Join-Path $ProjectDir "AppConfig.cs"

Write-Host ""
Write-Host "=== Zuno Desktop GitHub Updater Setup ===" -ForegroundColor Cyan
Write-Host ""

if (-not $Owner) {
    $Owner = Read-Host "Enter your GitHub username or org (e.g. shadow)"
}
if (-not $Repo) {
    $RepoInput = Read-Host "Enter your GitHub repository name [default: zuno-desktop]"
    $Repo = if ([string]::IsNullOrWhiteSpace($RepoInput)) { "zuno-desktop" } else { $RepoInput.Trim() }
}

$Owner = $Owner.Trim()
$Repo = $Repo.Trim()
if (-not $Owner -or -not $Repo) { throw "GitHub Owner and Repo cannot be empty." }

$content = Get-Content -Path $AppConfigPath -Raw -Encoding UTF8
$content = [regex]::Replace($content, 'public const string GitHubOwner = "[^"]*";', "public const string GitHubOwner = `"$Owner`";")
$content = [regex]::Replace($content, 'public const string GitHubRepo = "[^"]*";', "public const string GitHubRepo = `"$Repo`";")
Set-Content -Path $AppConfigPath -Value $content -Encoding UTF8 -NoNewline

Write-Host ""
Write-Host "Configured AppConfig.cs -> https://github.com/$Owner/$Repo" -ForegroundColor Green

Write-Host "Rebuilding Release binary..." -ForegroundColor Cyan
& dotnet build (Join-Path $ProjectDir "ZunoDesktop.csproj") -c Release
if ($LASTEXITCODE -ne 0) { throw "Build failed." }

Write-Host ""
Write-Host "Setup complete! How to publish updates anytime:" -ForegroundColor Green
Write-Host "  1. Create a PUBLIC GitHub repo named '$Repo' under '$Owner': https://github.com/new"
Write-Host "  2. Upload the contents of this folder ($ProjectDir) to that GitHub repo (branch 'main')."
Write-Host "  3. Whenever you or an AI edit files:"
Write-Host "       - Update <Version> in ZunoDesktop.csproj (e.g. 1.0.0 -> 1.1.0)"
Write-Host "       - Update RELEASE_NOTES.md"
Write-Host "       - Push/upload to GitHub -> GitHub Actions automatically builds Zuno.exe & publishes the update!"
Write-Host "     OR run .\publish-github.ps1 locally to build and upload to GitHub Releases directly."
Write-Host ""
