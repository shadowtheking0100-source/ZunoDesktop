using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;

namespace ZunoDesktop;

internal static class AppConfig
{
    public const string AppTitle = "Zuno";
    public const string AppUserModelId = "Zuno.Desktop.App.1";
    public const string ZunoUrl = "https://zuno-official.vercel.app/";

    // GitHub repository for automatic desktop updates (run setup-github.ps1 to configure)
    public const string GitHubOwner = "shadowtheking0100-source";
    public const string GitHubRepo = "ZunoDesktop";

    public static bool IsGitHubConfigured =>
        !string.IsNullOrWhiteSpace(GitHubOwner)
        && !GitHubOwner.Contains("YOUR_", StringComparison.OrdinalIgnoreCase)
        && !string.IsNullOrWhiteSpace(GitHubRepo);

    public static string DefaultUpdateUrl =>
        IsGitHubConfigured
            ? $"https://github.com/{GitHubOwner}/{GitHubRepo}/releases/latest/download/zuno-desktop.json"
            : string.Empty;

    public static string GitHubApiLatestUrl =>
        IsGitHubConfigured
            ? $"https://api.github.com/repos/{GitHubOwner}/{GitHubRepo}/releases/latest"
            : string.Empty;

    public const int DefaultWidth = 1280;
    public const int DefaultHeight = 800;
    public const int MinWidth = 800;
    public const int MinHeight = 600;

    public const int MinSplashMs = 2400;
    public const int MaxSplashWaitMs = 12000;
    public const int SiteHydrateHoldMs = 220;
    public const int RevealDurationMs = 820;

    public static string AppVersion
    {
        get
        {
            var ver = Assembly.GetExecutingAssembly().GetName().Version;
            return ver is null ? "1.0.0" : $"{ver.Major}.{ver.Minor}.{ver.Build}";
        }
    }

    public static string DataDir { get; } = InitializeDataDir();
    public static string WebViewDataDir => Path.Combine(DataDir, "WebView2");
    public static string SettingsPath => Path.Combine(DataDir, "settings.json");

    private static string InitializeDataDir()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".zuno_data"
        );
        Directory.CreateDirectory(dir);
        Directory.CreateDirectory(Path.Combine(dir, "WebView2"));
        return dir;
    }

    public static Icon? LoadAppIcon()
    {
        try
        {
            var asm = Assembly.GetExecutingAssembly();
            foreach (var name in asm.GetManifestResourceNames())
            {
                if (name.EndsWith("icon.ico", StringComparison.OrdinalIgnoreCase))
                {
                    using var stream = asm.GetManifestResourceStream(name);
                    if (stream is not null)
                        return new Icon(stream);
                }
            }

            var diskPath = Path.Combine(AppContext.BaseDirectory, "icon.ico");
            if (File.Exists(diskPath))
                return new Icon(diskPath);
        }
        catch
        {
            // Fallback to default icon if unavailable
        }
        return null;
    }

    public static string BuildLogoDataUri()
    {
        try
        {
            using var icon = LoadAppIcon();
            if (icon is not null)
            {
                using var large = new Icon(icon, 256, 256);
                using var bmp = large.ToBitmap();
                using var resized = new Bitmap(bmp, new Size(192, 192));
                using var ms = new MemoryStream();
                resized.Save(ms, ImageFormat.Png);
                return "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
            }
        }
        catch
        {
            // Fall through to SVG fallback
        }
        return string.Empty;
    }

    public static string BuildLogoHtml()
    {
        var uri = BuildLogoDataUri();
        if (!string.IsNullOrEmpty(uri))
            return $"<img class=\"logo\" src=\"{uri}\" alt=\"Zuno\" />";

        return """
            <svg class="logo" viewBox="0 0 96 96" xmlns="http://www.w3.org/2000/svg">
                <rect width="96" height="96" rx="24" fill="#000000" stroke="#262626" stroke-width="1.5"/>
                <text x="48" y="67" text-anchor="middle" font-size="54" font-weight="800" fill="#FFFFFF" font-family="sans-serif">Z</text>
            </svg>
            """;
    }
}
