using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ZunoDesktop;

internal sealed record UpdateReleaseInfo(
    string Version,
    string Notes,
    string DownloadUrl,
    string Sha256,
    bool Mandatory
);

internal sealed class UpdateService
{
    private static readonly HttpClient Http = CreateHttpClient();

    private readonly UserSettings _settings;
    private readonly SemaphoreSlim _checkLock = new(1, 1);
    private UpdateReleaseInfo? _latest;
    private bool _installing;

    public UpdateService(UserSettings settings)
    {
        _settings = settings;
    }

    public UpdateReleaseInfo? LatestRelease => _latest;

    private static HttpClient CreateHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd($"ZunoDesktop/{AppConfig.AppVersion}");
        return client;
    }

    public static Version ParseSemVer(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new Version(0, 0, 0);
        var cleaned = raw.Trim().TrimStart('v', 'V');
        var dash = cleaned.IndexOf('-');
        if (dash >= 0) cleaned = cleaned[..dash];
        var parts = cleaned.Split('.', StringSplitOptions.RemoveEmptyEntries);
        int maj = parts.Length > 0 && int.TryParse(parts[0], out var p0) ? p0 : 0;
        int min = parts.Length > 1 && int.TryParse(parts[1], out var p1) ? p1 : 0;
        int pat = parts.Length > 2 && int.TryParse(parts[2], out var p2) ? p2 : 0;
        return new Version(maj, min, pat);
    }

    public async Task<(bool HasUpdate, UpdateReleaseInfo? Info, string StatusMessage)> CheckForUpdateAsync(bool manual)
    {
        await _checkLock.WaitAsync().ConfigureAwait(false);
        try
        {
            var rawUrl = _settings.EffectiveUpdateUrl;
            if (string.IsNullOrWhiteSpace(rawUrl))
                return (false, null, manual
                    ? "GitHub repo not configured yet. Run setup-github.ps1 or enter your GitHub URL below."
                    : "Update check skipped.");

            var candidates = BuildCandidateUrls(rawUrl);
            UpdateReleaseInfo? release = null;
            int lastStatus = 0;

            foreach (var url in candidates)
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.TryAddWithoutValidation("Accept", "application/vnd.github+json, application/json");
                req.Headers.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue { NoCache = true };

                using var resp = await Http.SendAsync(req).ConfigureAwait(false);
                if (!resp.IsSuccessStatusCode)
                {
                    lastStatus = (int)resp.StatusCode;
                    continue;
                }

                var body = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                release = await ParseReleasePayloadAsync(url, body).ConfigureAwait(false);
                if (release is not null && !string.IsNullOrWhiteSpace(release.DownloadUrl))
                    break;
            }

            if (release is null || string.IsNullOrWhiteSpace(release.DownloadUrl))
            {
                if (lastStatus == 404)
                    return (false, null, "No published releases found on GitHub yet.");
                if (lastStatus != 0)
                    return (false, null, $"Update server returned {lastStatus}.");
                return (false, null, $"You're on the latest version (v{AppConfig.AppVersion}).");
            }

            var remoteVer = ParseSemVer(release.Version);
            var localVer = ParseSemVer(AppConfig.AppVersion);
            if (remoteVer <= localVer)
                return (false, null, $"You're up to date (v{AppConfig.AppVersion}).");

            if (!manual && string.Equals(_settings.SkippedVersion, release.Version, StringComparison.OrdinalIgnoreCase))
                return (false, null, $"Update v{release.Version} was skipped.");

            _latest = release;
            return (true, release, $"Update v{release.Version} available.");
        }
        catch (Exception ex)
        {
            return (false, null, manual ? $"Could not check updates: {ex.Message}" : "Update check skipped.");
        }
        finally
        {
            _checkLock.Release();
        }
    }

    private static string[] BuildCandidateUrls(string rawUrl)
    {
        var trimmed = rawUrl.Trim().TrimEnd('/');

        // Allow pasting a plain GitHub repo URL like https://github.com/user/zuno-desktop
        if (Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) &&
            string.Equals(uri.Host, "github.com", StringComparison.OrdinalIgnoreCase))
        {
            var segs = uri.AbsolutePath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segs.Length == 2)
            {
                var owner = segs[0];
                var repo = segs[1].EndsWith(".git", StringComparison.OrdinalIgnoreCase)
                    ? segs[1][..^4]
                    : segs[1];
                return
                [
                    $"https://github.com/{owner}/{repo}/releases/latest/download/zuno-desktop.json",
                    $"https://api.github.com/repos/{owner}/{repo}/releases/latest"
                ];
            }
            if (segs.Length >= 5 && segs[2] == "releases" && segs[3] == "latest")
            {
                var owner = segs[0];
                var repo = segs[1];
                return [trimmed, $"https://api.github.com/repos/{owner}/{repo}/releases/latest"];
            }
        }

        if (!string.IsNullOrWhiteSpace(AppConfig.GitHubApiLatestUrl) &&
            !string.Equals(trimmed, AppConfig.GitHubApiLatestUrl, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(trimmed, AppConfig.DefaultUpdateUrl.TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
        {
            return [trimmed, AppConfig.GitHubApiLatestUrl];
        }

        return [trimmed];
    }

    private static async Task<UpdateReleaseInfo?> ParseReleasePayloadAsync(string sourceUrl, string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        // GitHub Releases API shape: { tag_name, body, assets: [...] }
        if (root.TryGetProperty("tag_name", out var tagEl))
        {
            var version = tagEl.GetString()?.Trim().TrimStart('v', 'V') ?? "";
            var notes = root.TryGetProperty("body", out var bodyEl) ? (bodyEl.GetString() ?? "") : "";
            string? assetUrl = null;
            string? shaUrl = null;

            if (root.TryGetProperty("assets", out var assetsEl) && assetsEl.ValueKind == JsonValueKind.Array)
            {
                foreach (var asset in assetsEl.EnumerateArray())
                {
                    var name = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                    var dl = asset.TryGetProperty("browser_download_url", out var u) ? u.GetString() ?? "" : "";
                    if (name.EndsWith(".sha256", StringComparison.OrdinalIgnoreCase))
                        shaUrl = dl;
                    else if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && assetUrl is null)
                        assetUrl = dl;
                    else if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) && assetUrl is null)
                        assetUrl = dl;
                }
            }

            string sha = "";
            if (!string.IsNullOrWhiteSpace(shaUrl))
            {
                try
                {
                    var rawSha = await Http.GetStringAsync(shaUrl).ConfigureAwait(false);
                    sha = rawSha.Split([' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries)[0];
                }
                catch { }
            }

            return string.IsNullOrWhiteSpace(assetUrl)
                ? null
                : new UpdateReleaseInfo(version, notes, assetUrl, sha, false);
        }

        // Standard Updater.json / zuno-desktop.json manifest shape
        var ver = root.TryGetProperty("version", out var vEl) ? (vEl.GetString() ?? "").Trim() : "";
        var dlUrl = root.TryGetProperty("url", out var uEl) ? (uEl.GetString() ?? "").Trim() : "";
        if (string.IsNullOrWhiteSpace(ver) || string.IsNullOrWhiteSpace(dlUrl))
            return null;

        if (!Uri.TryCreate(dlUrl, UriKind.Absolute, out _) && Uri.TryCreate(sourceUrl, UriKind.Absolute, out var baseUri))
            dlUrl = new Uri(baseUri, dlUrl).ToString();

        var manifestNotes = root.TryGetProperty("notes", out var nEl) ? (nEl.GetString() ?? "") : "";
        var manifestSha = root.TryGetProperty("sha256", out var sEl) ? (sEl.GetString() ?? "").Trim() : "";
        var mandatory = root.TryGetProperty("mandatory", out var mEl) && mEl.ValueKind == JsonValueKind.True;

        return new UpdateReleaseInfo(ver, manifestNotes, dlUrl, manifestSha, mandatory);
    }

    public async Task DownloadAndInstallAsync(
        Action<int, string, bool> reportProgress,
        Action prepareForExit)
    {
        if (_installing || _latest is null) return;
        _installing = true;

        try
        {
            var info = _latest;
            reportProgress(10, "Connecting to download server...", false);

            using var resp = await Http.GetAsync(info.DownloadUrl, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
            resp.EnsureSuccessStatusCode();

            var totalBytes = resp.Content.Headers.ContentLength ?? -1L;
            var fileName = Path.GetFileName(new Uri(info.DownloadUrl).LocalPath);
            var ext = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(ext)) ext = ".exe";

            var tmpFile = Path.Combine(Path.GetTempPath(), $"zuno_update_{info.Version}_{Guid.NewGuid():N}{ext}");
            await using (var remoteStream = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false))
            await using (var fileStream = new FileStream(tmpFile, FileMode.Create, FileAccess.Write, FileShare.None, 65536, true))
            {
                var buffer = new byte[65536];
                long totalRead = 0;
                int read;
                var lastReport = DateTime.UtcNow;

                while ((read = await remoteStream.ReadAsync(buffer).ConfigureAwait(false)) > 0)
                {
                    await fileStream.WriteAsync(buffer.AsMemory(0, read)).ConfigureAwait(false);
                    totalRead += read;

                    if ((DateTime.UtcNow - lastReport).TotalMilliseconds >= 120)
                    {
                        lastReport = DateTime.UtcNow;
                        if (totalBytes > 0)
                        {
                            int pct = 12 + (int)(totalRead * 74.0 / totalBytes);
                            double mbGot = totalRead / (1024.0 * 1024.0);
                            double mbTot = totalBytes / (1024.0 * 1024.0);
                            reportProgress(Math.Min(86, pct), $"Downloading... {mbGot:F1} / {mbTot:F1} MB", false);
                        }
                        else
                        {
                            double mbGot = totalRead / (1024.0 * 1024.0);
                            reportProgress(50, $"Downloading... {mbGot:F1} MB", false);
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(info.Sha256))
            {
                reportProgress(90, "Verifying package checksum...", false);
                await using var verifyStream = File.OpenRead(tmpFile);
                var hashBytes = await SHA256.HashDataAsync(verifyStream).ConfigureAwait(false);
                var actualHash = Convert.ToHexString(hashBytes);
                if (!string.Equals(actualHash, info.Sha256, StringComparison.OrdinalIgnoreCase))
                {
                    try { File.Delete(tmpFile); } catch { }
                    reportProgress(0, "Checksum verification failed. Update aborted.", true);
                    _installing = false;
                    return;
                }
            }

            reportProgress(96, "Applying update & restarting...", false);
            await Task.Delay(300).ConfigureAwait(false);

            LaunchSelfUpdaterAndExit(tmpFile, fileName, prepareForExit);
        }
        catch (Exception ex)
        {
            reportProgress(0, $"Update failed: {ex.Message}", true);
            _installing = false;
        }
    }

    private static void LaunchSelfUpdaterAndExit(string downloadedPath, string originalFileName, Action prepareForExit)
    {
        var currentExe = Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName ?? "";
        var appDir = Path.GetDirectoryName(currentExe) ?? AppContext.BaseDirectory;
        var pid = Environment.ProcessId;
        var batPath = Path.Combine(Path.GetTempPath(), $"zuno_apply_{pid}.cmd");

        string applyBlock;
        if (downloadedPath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
        {
            var stageDir = Path.Combine(Path.GetTempPath(), $"zuno_stage_{pid}");
            Directory.CreateDirectory(stageDir);
            ZipFile.ExtractToDirectory(downloadedPath, stageDir, overwriteFiles: true);
            try { File.Delete(downloadedPath); } catch { }

            applyBlock = $"""
                xcopy /E /Y /I "{stageDir}\*" "{appDir}\" >NUL
                rmdir /S /Q "{stageDir}" >NUL 2>&1
                start "" "{currentExe}"
                """;
        }
        else if (originalFileName.Contains("setup", StringComparison.OrdinalIgnoreCase))
        {
            applyBlock = $"""
                start "" "{downloadedPath}" /SILENT
                """;
        }
        else
        {
            applyBlock = $"""
                copy /Y "{downloadedPath}" "{currentExe}" >NUL
                del /F /Q "{downloadedPath}" >NUL 2>&1
                start "" "{currentExe}"
                """;
        }

        var script = $"""
            @echo off
            setlocal
            :waitloop
            tasklist /FI "PID eq {pid}" 2>NUL | find /I "{pid}" >NUL
            if not errorlevel 1 (
                timeout /t 1 /nobreak >NUL
                goto waitloop
            )
            {applyBlock}
            del /F /Q "%~f0" >NUL 2>&1
            """;

        File.WriteAllText(batPath, script);
        prepareForExit();

        Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c \"{batPath}\"",
            CreateNoWindow = true,
            UseShellExecute = false,
            WindowStyle = ProcessWindowStyle.Hidden
        });

        Environment.Exit(0);
    }
}
