using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ZunoDesktop;

internal enum CloseBehavior
{
    Ask,
    Tray,
    Quit
}

internal sealed class WindowBoundsState
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; } = AppConfig.DefaultWidth;
    public int Height { get; set; } = AppConfig.DefaultHeight;
    public bool IsMaximized { get; set; }
    public bool HasSavedPosition { get; set; }
}

internal sealed class UserSettings
{
    private static readonly object SyncLock = new();
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public CloseBehavior CloseBehavior { get; set; } = CloseBehavior.Ask;
    public string? SkippedVersion { get; set; }
    public string UpdateUrlOverride { get; set; } = string.Empty;
    public bool AutoCheckUpdates { get; set; } = true;
    public WindowBoundsState WindowBounds { get; set; } = new();

    public string EffectiveUpdateUrl =>
        string.IsNullOrWhiteSpace(UpdateUrlOverride)
            ? AppConfig.DefaultUpdateUrl
            : UpdateUrlOverride.Trim();

    public static UserSettings Load()
    {
        lock (SyncLock)
        {
            try
            {
                if (File.Exists(AppConfig.SettingsPath))
                {
                    var json = File.ReadAllText(AppConfig.SettingsPath);
                    var parsed = JsonSerializer.Deserialize<UserSettings>(json, JsonOptions);
                    if (parsed is not null)
                    {
                        parsed.WindowBounds ??= new WindowBoundsState();
                        return parsed;
                    }
                }
            }
            catch
            {
                // Corrupt settings file: fall back to clean defaults
            }
            return new UserSettings();
        }
    }

    public void Save()
    {
        lock (SyncLock)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(AppConfig.SettingsPath)!);
                var tmp = AppConfig.SettingsPath + ".tmp";
                var json = JsonSerializer.Serialize(this, JsonOptions);
                File.WriteAllText(tmp, json);
                File.Move(tmp, AppConfig.SettingsPath, overwrite: true);
            }
            catch
            {
                // Ignore transient disk lock errors
            }
        }
    }
}
