# Zuno Desktop — Complete GitHub Update & Release Tutorial

This guide explains **every single step, command, file, and edge-case scenario** for setting up GitHub updates, building new versions, publishing releases, testing updates locally, and fixing anything that goes wrong.

---

## Table of Contents
1. [When Do You Need a Desktop Update vs. Website Deploy?](#1-when-do-you-need-a-desktop-update-vs-website-deploy)
2. [How the GitHub Auto-Updater Works](#2-how-the-github-auto-updater-works)
3. [One-Time Setup (Do This Once)](#3-one-time-setup-do-this-once)
4. [Publishing an Update — Method A (Automatic GitHub Cloud Build)](#4-publishing-an-update--method-a-automatic-github-cloud-build)
5. [Publishing an Update — Method B (1-Command Local Build)](#5-publishing-an-update--method-b-1-command-local-build)
6. [Copy-Paste Prompt for AI Agents](#6-copy-paste-prompt-for-ai-agents)
7. [How to Test an Update Locally Before Users See It](#7-how-to-test-an-update-locally-before-users-see-it)
8. [Every Situation & Troubleshooting Guide](#8-every-situation--troubleshooting-guide)
9. [Quick Command Cheat Sheet](#9-quick-command-cheat-sheet)

---

## 1. When Do You Need a Desktop Update vs. Website Deploy?

| What You Changed | What You Need to Update | Do Users Need to Reinstall? |
|---|---|---|
| **Website features, feed, music, login, web UI** (`yaptok-main`) | Deploy website (`vercel --prod`) | **No** — Desktop & Android load `https://zuno-official.vercel.app/` live. |
| **Desktop wrapper** (`ZunoDesktop`: splash screen, reveal animation, toolbar, tray, close popup, preferences, updater, icon) | Publish a new **GitHub Release** (`v1.x.x`) | **Yes, automatically** — Zuno Desktop pops up the update alert and updates itself. |

---

## 2. How the GitHub Auto-Updater Works

Inside `ZunoDesktop`:
1. On launch (~1.2 seconds after the reveal animation) and every **4 hours** while minimized to the tray, `UpdateService.cs` checks:
   - **Primary URL:**
     `https://github.com/<Owner>/<Repo>/releases/latest/download/zuno-desktop.json`
     *(No GitHub API rate limit.)*
   - **Automatic Fallback URL:**
     `https://api.github.com/repos/<Owner>/<Repo>/releases/latest`
     *(If a manual release only has `Zuno.exe` attached without `zuno-desktop.json`.)*
2. It compares the remote version (`Major.Minor.Patch`) against the app's compiled version (`AppConfig.AppVersion`).
3. If `remote > local` (and the user did not click **Skip** on that version):
   - A toast pops up at the bottom-right with the version badge, release notes, **Skip**, **Later**, and **Install & Restart**.
   - Clicking **Install & Restart** downloads `Zuno.exe`, verifies its **SHA-256** hash, launches a tiny temporary Windows updater script, swaps the old `Zuno.exe` with the new one after exit, and restarts Zuno automatically.

---

## 3. One-Time Setup (Do This Once)

### Step 1: Create a Public GitHub Repository
1. Go to https://github.com/new
2. Repository name: `zuno-desktop` (or any name you want).
3. Visibility: select **Public**.
   - **Why Public?** Users' apps check GitHub Releases without logging in. Private repos return `404`/`401` to users. `ZunoDesktop` contains **no secrets, API keys, or backend code** — only the desktop window shell.
4. Click **Create repository**.

### Step 2: Configure `ZunoDesktop` With Your GitHub Username & Repo
Open **PowerShell** and run:
```powershell
cd "E:\Programming\yaptok-main\zuno pc\ZunoDesktop"
.\setup-github.ps1
```
*(If PowerShell blocks `.ps1` scripts, run this first in the same window:)*
```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```
When prompted:
- Enter your GitHub username (e.g. `shadow`)
- Enter your repo name (press Enter for default `zuno-desktop`)

*(You can also pass them directly:)*
```powershell
.\setup-github.ps1 -Owner "YOUR_USERNAME" -Repo "zuno-desktop"
```
This script:
- Updates `GitHubOwner` and `GitHubRepo` in `AppConfig.cs`.
- Rebuilds `Zuno.exe` so it points to your repo.

### Step 3: Upload `ZunoDesktop` to GitHub (`main` branch)
Choose whichever upload method you prefer:

- **Option 3A — GitHub Web Upload (No Git CLI needed):**
  1. Open your new empty repo on GitHub.
  2. Click **uploading an existing file**.
  3. Open `E:\Programming\yaptok-main\zuno pc\ZunoDesktop` in File Explorer.
  4. Select these items and drag them into GitHub:
     - `.github` folder *(important: turn on "Hidden items" in File Explorer → View → Show → Hidden items so `.github` is visible!)*
     - `Resources` folder
     - All `.cs` files, `ZunoDesktop.csproj`, `app.manifest`, `NuGet.config`, `RELEASE_NOTES.md`, `README.md`, `HOW_TO_PUBLISH_UPDATES.md`, `setup-github.ps1`, `publish-github.ps1`, `.gitignore`
     - *(Do NOT upload `bin/`, `obj/`, or `release/`.)*
  5. Commit directly to `main`.

- **Option 3B — GitHub Desktop:**
  1. File → Add local repository → choose `E:\Programming\yaptok-main\zuno pc\ZunoDesktop`.
  2. Commit to `main` and click **Publish repository** (keep "Keep this code private" **unchecked**).

- **Option 3C — Git CLI (if Git is installed):**
  ```powershell
  cd "E:\Programming\yaptok-main\zuno pc\ZunoDesktop"
  git init -b main
  git add .
  git commit -m "Initial Zuno Desktop v1.0.0"
  git remote add origin https://github.com/YOUR_USERNAME/zuno-desktop.git
  git push -u origin main
  ```

### Step 4: Verify Your First Release (`v1.0.0`)
1. Open your GitHub repo → click the **Actions** tab.
2. You will see **"Build and Release Zuno Desktop"** running.
3. Within ~1–2 minutes it turns green and creates **Release `v1.0.0`** under the **Releases** sidebar with:
   - `Zuno.exe`
   - `Zuno.exe.sha256`
   - `zuno-desktop.json`
4. Download `Zuno.exe` from that `v1.0.0` release (or use your locally built `Zuno.exe` after running `setup-github.ps1`) to distribute to users. Every user running that `.exe` is now connected to your GitHub updater!

---

## 4. Publishing an Update — Method A (Automatic GitHub Cloud Build)

Use this method whenever you (or an AI) edit code and push/upload to GitHub.

### Step 1: Make Your Code Changes
Edit any files inside `E:\Programming\yaptok-main\zuno pc\ZunoDesktop\`.

Test locally before releasing:
```powershell
cd "E:\Programming\yaptok-main\zuno pc\ZunoDesktop"
dotnet build ZunoDesktop.csproj -c Release
```
Run `bin\Release\net10.0-windows\Zuno.exe` to verify your changes work.

### Step 2: Bump the Version in `ZunoDesktop.csproj`
Open `ZunoDesktop.csproj` and increase `<Version>`, `<AssemblyVersion>`, and `<FileVersion>`:
```xml
<Version>1.1.0</Version>
<AssemblyVersion>1.1.0.0</AssemblyVersion>
<FileVersion>1.1.0.0</FileVersion>
```
> **Rule:** Always use 3 numeric parts (`Major.Minor.Patch`, e.g. `1.0.1`, `1.1.0`, `2.0.0`) and always make the new version **strictly higher** than the previous release.

### Step 3: Update `RELEASE_NOTES.md`
Edit `RELEASE_NOTES.md` with short, clean user-facing notes (this text appears directly inside the update popup!):
```markdown
- Added keyboard shortcut for Preferences
- Improved startup speed and tray animation
- Fixed minor window resize edge behavior
```

### Step 4: Upload / Push to GitHub (`main` branch)
- Using GitHub Desktop: click **Commit to main** → **Push origin**.
- Or using Git CLI:
  ```powershell
  cd "E:\Programming\yaptok-main\zuno pc\ZunoDesktop"
  git add .
  git commit -m "Release v1.1.0"
  git push
  ```
- Or drag the updated files (`ZunoDesktop.csproj`, `RELEASE_NOTES.md`, and changed `.cs` files) into GitHub's web uploader and commit to `main`.

### Step 5: Done!
GitHub Actions automatically:
1. Detects that `v1.1.0` does not exist yet.
2. Compiles a standalone single-file `Zuno.exe`.
3. Computes `Zuno.exe.sha256` and builds `zuno-desktop.json`.
4. Publishes GitHub Release `v1.1.0`.
5. Every user's Zuno app sees `v1.1.0` on next launch (or within 4 hours, or immediately via **Settings → Check Now**), pops up the update card, and installs `v1.1.0`!

---

## 5. Publishing an Update — Method B (1-Command Local Build)

If you prefer building on your own PC and publishing directly to GitHub Releases without waiting for GitHub Actions:

```powershell
cd "E:\Programming\yaptok-main\zuno pc\ZunoDesktop"
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass

.\publish-github.ps1 -Version "1.1.0" -Notes "- Faster startup`n- Bug fixes"
```

What `publish-github.ps1` does automatically:
1. Updates `<Version>`, `<AssemblyVersion>`, `<FileVersion>` in `ZunoDesktop.csproj`.
2. Saves your notes to `RELEASE_NOTES.md`.
3. Builds standalone `release\1.1.0\Zuno.exe`, `Zuno.exe.sha256`, and `zuno-desktop.json`.
4. **If GitHub CLI (`gh`) is installed and logged in:** creates and publishes Release `v1.1.0` automatically in one shot!
5. **If `gh` is not installed:** opens `release\1.1.0\` in File Explorer and opens the exact GitHub **New Release** page in your browser — just drag the 3 files (`Zuno.exe`, `Zuno.exe.sha256`, `zuno-desktop.json`) onto the page and click **Publish release**.

> **Optional smaller build:** Pass `-FrameworkDependent` if all target PCs already have .NET 10 Desktop Runtime installed (`~1 MB` instead of `~113 MB`). For public users, keep the default self-contained build so it works on any Windows 10/11 PC with zero prerequisites.

---

## 6. Copy-Paste Prompt for AI Agents

Whenever you want an AI agent to modify `ZunoDesktop` and prepare a release for you, paste this:

> Work in `E:\Programming\yaptok-main\zuno pc\ZunoDesktop\`. Read `HOW_TO_PUBLISH_UPDATES.md` and `E:\Programming\yaptok-main\Zuno-Vault\00 - Home (MOC).md` first.
> Make the following changes: [DESCRIBE YOUR FEATURE OR FIX].
> After testing with `dotnet build -c Release` and launching `Zuno.exe` to verify, bump `<Version>`, `<AssemblyVersion>`, and `<FileVersion>` in `ZunoDesktop.csproj` to the next version, update `RELEASE_NOTES.md` with clear user-facing notes, and update `E:\Programming\yaptok-main\Zuno-Vault\04 - Multi-Agent Workspace\Changelog & Session Log.md`.

Then you just push/upload to GitHub!

---

## 7. How to Test an Update Locally Before Users See It

You can test the full download + SHA-256 verification + self-replace + restart flow on your own PC without publishing anything to real users:

1. Build a test higher version (say `1.0.99`) locally:
   ```powershell
   cd "E:\Programming\yaptok-main\zuno pc\ZunoDesktop"
   dotnet publish ZunoDesktop.csproj -c Release -r win-x64 --self-contained true -p:Version=1.0.99 -p:AssemblyVersion=1.0.99.0 -p:FileVersion=1.0.99.0 -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o release\1.0.99
   ```
2. Generate `zuno-desktop.json` inside `release\1.0.99\` pointing to `http://127.0.0.1:8787/Zuno.exe`:
   ```powershell
   $sha = (Get-FileHash "release\1.0.99\Zuno.exe" -Algorithm SHA256).Hash.ToLowerInvariant()
   @{
     version = "1.0.99"
     notes = "Local update test"
     url = "http://127.0.0.1:8787/Zuno.exe"
     sha256 = $sha
     mandatory = $false
   } | ConvertTo-Json | Set-Content "release\1.0.99\zuno-desktop.json" -Encoding UTF8
   ```
3. Start a temporary local web server in `release\1.0.99\`:
   ```powershell
   cd "E:\Programming\yaptok-main\zuno pc\ZunoDesktop\release\1.0.99"
   python -m http.server 8787
   ```
4. Copy your `v1.0.0` `Zuno.exe` into a test folder (for example Desktop `TestZuno\Zuno.exe`) and launch it.
5. Click the **Gear icon (Preferences)** → paste `http://127.0.0.1:8787/zuno-desktop.json` into the custom update URL box → click **Check Now**.
6. You will see the **Update Available (`v1.0.99`)** popup! Click **Install & Restart** to watch it download, verify SHA-256, replace `TestZuno\Zuno.exe`, and relaunch as `v1.0.99`.
7. Remember to clear the custom update URL in Preferences (click **Done** with an empty box) afterward!

---

## 8. Every Situation & Troubleshooting Guide

### Situation 1: "I uploaded/pushed code, why didn't GitHub Actions create a new Release?"
Check these 4 things in order:
1. **Did you bump `<Version>` in `ZunoDesktop.csproj`?**
   If `ZunoDesktop.csproj` still says `1.0.0` and Release `v1.0.0` already exists on GitHub, `.github/workflows/release.yml` intentionally skips creating a duplicate release (so normal code commits don't spam releases). Bump `<Version>` to `1.0.1` (or `1.1.0`) and push again.
2. **Did you push to `main` or `master`?**
   The workflow triggers on `main` or `master`. Pushing to a feature branch won't trigger a release.
3. **Is `.github/workflows/release.yml` actually in the GitHub repo?**
   On Windows File Explorer, `.github` starts with a dot and may be hidden if you dragged files manually. Make sure `.github/workflows/release.yml` appears on GitHub.com.
4. **Did GitHub Actions fail in the Actions tab?**
   Open your repo → **Actions** → click the red run → check the failing step. Also check **Settings → Actions → General → Workflow permissions** and ensure **Read and write permissions** is allowed if your account restricted `GITHUB_TOKEN`.

### Situation 2: "I pushed with `<Version>1.1.0</Version>`, then found a small typo before/after release."
- **If the release hasn't been seen by users yet or failed partway:**
  - Fix the typo, push to `main`, and either:
    - Bump to `1.1.1` (cleanest, always works!), **OR**
    - Go to GitHub → **Releases** → delete `v1.1.0` (and delete tag `v1.1.0` under Tags) → go to **Actions** → **Build and Release Zuno Desktop** → click **Run workflow**.

### Situation 3: "I published a broken update (`v1.2.0`) and some users already installed it. How do I fix it?"
- **Best & fastest fix:** Fix the bug right away, bump `<Version>` to `1.2.1`, and push/publish `v1.2.1`. Every user on `v1.2.0` (and `v1.1.0`) will automatically be prompted to upgrade to `v1.2.1`.
- **Emergency stop:** Delete Release `v1.2.0` on GitHub so new checkers stop seeing `v1.2.0` while you prepare `v1.2.1`.

### Situation 4: "Users say they aren't seeing the update popup."
Check these causes:
1. **They are running an old `.exe` built before `setup-github.ps1` was run.**
   If `AppConfig.cs` still had `YOUR_GITHUB_USERNAME` when that `.exe` was compiled, it has no repo URL. Users can either paste `https://github.com/YOUR_USERNAME/zuno-desktop` into Preferences → custom update URL, or download your configured `.exe` once.
2. **The release on GitHub was saved as a Draft or Pre-release.**
   GitHub's `/releases/latest` endpoint ignores Drafts and Pre-releases. Edit the release on GitHub, uncheck **Set as a pre-release**, and click **Update release**.
3. **They clicked "Skip" on that version earlier.**
   Skipped versions are saved in `%USERPROFILE%\.zuno_data\settings.json` (`SkippedVersion`). Automatic background checks ignore a skipped version, while **Preferences → Check Now** still shows it — and publishing the next version (e.g. `1.1.1`) notifies them automatically again.
4. **Version comparison didn't increase.**
   `UpdateService.ParseSemVer` compares `Major.Minor.Patch`. Use `1.0.1` > `1.0.0`, `1.1.0` > `1.0.9`, etc. Do not expect `1.1.0` vs `1.1.0-beta` to differ (pre-release suffixes after `-` are stripped).

### Situation 5: "Update fails with `Checksum verification failed. Update aborted.`"
- `Zuno.exe` and `zuno-desktop.json` in the GitHub Release came from **different builds** (or `Zuno.exe` was replaced manually without updating `zuno-desktop.json`).
- Fix: Never mix files from different builds. Re-run `.github/workflows/release.yml` or `.\publish-github.ps1` and upload all 3 matching files together.

### Situation 6: "Update fails with `Update server returned 404` or `403`."
- **`404`:** Either the repository is **Private** (must be Public), the `GitHubOwner`/`GitHubRepo` spelling in `AppConfig.cs` is wrong, or **no releases** have been published yet.
- **`403`:** GitHub API anonymous rate limit hit (60/hr on shared IP) — normally avoided because `zuno-desktop.json` uses `github.com/.../releases/latest/download/zuno-desktop.json` (no API rate limit). Wait a bit or check if `zuno-desktop.json` is missing from the Release assets.

### Situation 7: "PowerShell says `running scripts is disabled on this system`."
Run this once in your current PowerShell window (only affects that window):
```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
```

### Situation 8: "Windows SmartScreen warns `Windows protected your PC` when opening `Zuno.exe`."
- New/unsigned `.exe` files show SmartScreen until either Microsoft reputation builds up or the `.exe` is signed with an Authenticode code-signing certificate.
- Users can click **More info → Run anyway** on first run. If distributing widely later, you can sign `Zuno.exe` in `.github/workflows/release.yml` using Azure Trusted Signing or a code-signing certificate.

### Situation 9: "Where are user settings, login cookies, and update skips stored?"
In `%USERPROFILE%\.zuno_data\`:
- `settings.json` — Close behavior (`Ask` / `Tray` / `Quit`), `SkippedVersion`, `UpdateUrlOverride`, `WindowBounds`.
- `WebView2\` — Zuno website cookies, login session, and cache (preserved across app updates!).

---

## 9. Quick Command Cheat Sheet

| Goal | Command |
|---|---|
| Allow scripts in current PowerShell window | `Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass` |
| One-time GitHub setup | `.\setup-github.ps1` |
| Build & test locally | `dotnet build ZunoDesktop.csproj -c Release` |
| Run built app locally | `.\bin\Release\net10.0-windows\Zuno.exe` |
| Publish release locally (with `gh` or browser) | `.\publish-github.ps1 -Version "1.1.0" -Notes "- What changed"` |
| Trigger cloud release via Git | Bump `<Version>` in `ZunoDesktop.csproj` + edit `RELEASE_NOTES.md` → `git add . ; git commit -m "v1.1.0" ; git push` |
