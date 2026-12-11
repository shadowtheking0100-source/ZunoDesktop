# Zuno Desktop

Native Windows desktop shell for [Zuno](https://zuno-official.vercel.app/) built with **C# / .NET 10** and **Microsoft Edge WebView2**.

## Features
- **Synced Splash & Pre-Paint Curtain**: Loads Zuno in the background behind an animated splash screen and transitions seamlessly using `AddScriptToExecuteOnDocumentCreatedAsync` with zero flash.
- **Native Windows 11 Chrome**: Rounded corners, 1px dark border, Aero Snap drag, and 8-edge native resizing.
- **System Tray & Close Confirmation**: Modern popup when clicking `×` asking whether to **Minimize to Tray** or **Quit Zuno**, with **"Remember my choice"** and a **Preferences** modal (Gear icon) to switch anytime.
- **GitHub Auto-Updater**: Automatically checks GitHub Releases on launch and every 4 hours, downloads updates with SHA-256 verification, and restarts cleanly.

---

## One-Time GitHub Setup (2 Minutes)

1. Create a **public** GitHub repository (for example, `zuno-desktop`).
2. Run `setup-github.ps1` in this folder and enter your GitHub username and repo name:
   ```powershell
   .\setup-github.ps1
   ```
3. Upload the contents of `ZunoDesktop` to your GitHub repo (`main` branch).

---

## How to Publish Updates to All Users

For the complete step-by-step tutorial, all commands, local testing, and every troubleshooting situation, see **[HOW_TO_PUBLISH_UPDATES.md](HOW_TO_PUBLISH_UPDATES.md)**.

### Option A — Upload/Push to GitHub (Automatic Cloud Build)
1. Edit files (or let an AI edit files).
2. Bump `<Version>` in `ZunoDesktop.csproj` (e.g. `1.0.0` → `1.1.0`) and update `RELEASE_NOTES.md`.
3. Upload/push to GitHub (`main` branch).
4. **GitHub Actions** (`.github/workflows/release.yml`) automatically builds `Zuno.exe`, generates `zuno-desktop.json` + `.sha256`, and publishes Release `v1.1.0`.
5. Every user's Zuno Desktop app pops up the **Update Available** alert and installs `v1.1.0` automatically.

### Option B — One-Command Local Release
Run:
```powershell
.\publish-github.ps1 -Version "1.1.0" -Notes "What changed in v1.1.0"
```
This builds `Zuno.exe`, generates `zuno-desktop.json` + `.sha256`, and either publishes automatically via `gh` CLI or opens the GitHub Release page for drag-and-drop upload.
