using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace ZunoDesktop;

internal sealed class MainForm : Form
{
    private readonly UserSettings _settings;
    private readonly UpdateService _updater;
    private readonly SingleInstance _singleInstance;
    private readonly string _launchId = Guid.NewGuid().ToString("N");
    private readonly string _logoHtml = AppConfig.BuildLogoHtml();

    private readonly WebView2 _mainWebView;
    private WebView2? _splashWebView;
    private NotifyIcon? _trayIcon;
    private ToolStripMenuItem? _menuAsk;
    private ToolStripMenuItem? _menuTray;
    private ToolStripMenuItem? _menuQuit;
    private System.Windows.Forms.Timer? _updateTimer;

    private bool _splashStarted;
    private bool _siteReady;
    private bool _handoffDone;
    private bool _forceExit;
    private bool _trayHintShown;

    public MainForm(UserSettings settings, SingleInstance singleInstance)
    {
        _settings = settings;
        _singleInstance = singleInstance;
        _updater = new UpdateService(_settings);

        Text = AppConfig.AppTitle;
        FormBorderStyle = FormBorderStyle.None;
        BackColor = Color.Black;
        MinimumSize = new Size(AppConfig.MinWidth, AppConfig.MinHeight);
        StartPosition = FormStartPosition.CenterScreen;
        Icon = AppConfig.LoadAppIcon();

        RestoreSavedBounds();
        InitializeTray();

        _mainWebView = new WebView2
        {
            Dock = DockStyle.Fill,
            DefaultBackgroundColor = Color.Black
        };
        Controls.Add(_mainWebView);

        _singleInstance.StartListening(() =>
        {
            if (IsDisposed) return;
            BeginInvoke(RestoreFromTray);
        });

        Load += async (_, _) => await InitializeAsync();
        Resize += OnFormResize;
        Move += OnFormMove;
        FormClosing += OnFormClosing;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        NativeWindowChrome.ApplyModernDarkChrome(Handle, rounded: WindowState != FormWindowState.Maximized);
    }

    private void RestoreSavedBounds()
    {
        var b = _settings.WindowBounds;
        if (b.HasSavedPosition && b.Width >= AppConfig.MinWidth && b.Height >= AppConfig.MinHeight)
        {
            var rect = new Rectangle(b.X, b.Y, b.Width, b.Height);
            bool onAnyScreen = false;
            foreach (var scr in Screen.AllScreens)
            {
                if (scr.WorkingArea.IntersectsWith(rect))
                {
                    onAnyScreen = true;
                    break;
                }
            }
            if (onAnyScreen)
            {
                StartPosition = FormStartPosition.Manual;
                Location = new Point(b.X, b.Y);
                Size = new Size(b.Width, b.Height);
            }
            else
            {
                Size = new Size(AppConfig.DefaultWidth, AppConfig.DefaultHeight);
            }
        }
        else
        {
            Size = new Size(AppConfig.DefaultWidth, AppConfig.DefaultHeight);
        }

        if (b.IsMaximized)
            WindowState = FormWindowState.Maximized;
    }

    private void SaveCurrentBounds()
    {
        var b = _settings.WindowBounds;
        b.IsMaximized = WindowState == FormWindowState.Maximized;
        var rect = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
        if (rect.Width >= AppConfig.MinWidth && rect.Height >= AppConfig.MinHeight)
        {
            b.X = rect.X;
            b.Y = rect.Y;
            b.Width = rect.Width;
            b.Height = rect.Height;
            b.HasSavedPosition = true;
        }
        _settings.Save();
    }

    private void InitializeTray()
    {
        var menu = new ContextMenuStrip();
        menu.Renderer = new DarkMenuRenderer();
        menu.BackColor = Color.FromArgb(20, 20, 24);
        menu.ForeColor = Color.White;

        var openItem = new ToolStripMenuItem("Open Zuno") { Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        openItem.Click += (_, _) => RestoreFromTray();

        var checkUpdItem = new ToolStripMenuItem("Check for Updates...");
        checkUpdItem.Click += async (_, _) =>
        {
            RestoreFromTray();
            await RunUpdateCheckAsync(manual: true);
        };

        var prefsItem = new ToolStripMenuItem("Preferences...");
        prefsItem.Click += async (_, _) =>
        {
            RestoreFromTray();
            await ExecMainJsAsync("window.__zunoOpenSettings && window.__zunoOpenSettings();");
        };

        _menuAsk = new ToolStripMenuItem("Always Ask");
        _menuTray = new ToolStripMenuItem("Minimize to System Tray");
        _menuQuit = new ToolStripMenuItem("Quit Application");

        _menuAsk.Click += (_, _) => SetCloseBehavior(CloseBehavior.Ask);
        _menuTray.Click += (_, _) => SetCloseBehavior(CloseBehavior.Tray);
        _menuQuit.Click += (_, _) => SetCloseBehavior(CloseBehavior.Quit);

        var closeSubMenu = new ToolStripMenuItem("Close Button Behavior");
        closeSubMenu.DropDownItems.AddRange(new ToolStripItem[] { _menuAsk, _menuTray, _menuQuit });
        SyncTrayCheckmarks();

        var quitItem = new ToolStripMenuItem("Quit Zuno");
        quitItem.Click += (_, _) => ExitCompletely();

        menu.Items.Add(openItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(prefsItem);
        menu.Items.Add(closeSubMenu);
        menu.Items.Add(checkUpdItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(quitItem);

        _trayIcon = new NotifyIcon
        {
            Icon = Icon ?? SystemIcons.Application,
            Text = AppConfig.AppTitle,
            Visible = true,
            ContextMenuStrip = menu
        };
        _trayIcon.DoubleClick += (_, _) => RestoreFromTray();
    }

    private void SyncTrayCheckmarks()
    {
        if (_menuAsk is null || _menuTray is null || _menuQuit is null) return;
        _menuAsk.Checked = _settings.CloseBehavior == CloseBehavior.Ask;
        _menuTray.Checked = _settings.CloseBehavior == CloseBehavior.Tray;
        _menuQuit.Checked = _settings.CloseBehavior == CloseBehavior.Quit;
    }

    private void SetCloseBehavior(CloseBehavior behavior)
    {
        _settings.CloseBehavior = behavior;
        _settings.Save();
        SyncTrayCheckmarks();
        _ = SyncSettingsToWebAsync();
    }

    private async Task InitializeAsync()
    {
        try
        {
            var env = await CoreWebView2Environment.CreateAsync(
                browserExecutableFolder: null,
                userDataFolder: AppConfig.WebViewDataDir
            );

            await _mainWebView.EnsureCoreWebView2Async(env);
            ConfigureCoreSettings(_mainWebView.CoreWebView2, allowDevTools: false);

            _mainWebView.CoreWebView2.WebMessageReceived += OnWebMessageReceived;
            _mainWebView.CoreWebView2.NavigationCompleted += OnMainNavigationCompleted;
            _mainWebView.CoreWebView2.NewWindowRequested += OnNewWindowRequested;

            await StartDualSplashAndPreloadAsync(env);

            if (_settings.AutoCheckUpdates)
            {
                _updateTimer = new System.Windows.Forms.Timer { Interval = (int)TimeSpan.FromHours(4).TotalMilliseconds };
                _updateTimer.Tick += async (_, _) => await RunUpdateCheckAsync(manual: false);
                _updateTimer.Start();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Failed to initialize WebView2 runtime:\n{ex.Message}",
                AppConfig.AppTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private static void ConfigureCoreSettings(CoreWebView2 core, bool allowDevTools)
    {
        var s = core.Settings;
        s.AreBrowserAcceleratorKeysEnabled = allowDevTools;
        s.AreDefaultContextMenusEnabled = allowDevTools;
        s.AreDevToolsEnabled = allowDevTools;
        s.IsBuiltInErrorPageEnabled = true;
        s.IsStatusBarEnabled = false;
        s.IsSwipeNavigationEnabled = false;
        s.IsZoomControlEnabled = true;
        s.IsScriptEnabled = true;
        s.IsWebMessageEnabled = true;
    }

    private async Task StartDualSplashAndPreloadAsync(CoreWebView2Environment env)
    {
        if (_splashStarted) return;
        _splashStarted = true;

        _splashWebView = new WebView2
        {
            Dock = DockStyle.Fill,
            DefaultBackgroundColor = Color.Black
        };
        Controls.Add(_splashWebView);
        _splashWebView.BringToFront();

        _splashWebView.CoreWebView2InitializationCompleted += (_, args) =>
        {
            if (!args.IsSuccess || _splashWebView?.CoreWebView2 is null)
            {
                PerformHandoff();
                return;
            }
            ConfigureCoreSettings(_splashWebView.CoreWebView2, allowDevTools: false);
            _splashWebView.CoreWebView2.WebMessageReceived += OnWebMessageReceived;
            _splashWebView.CoreWebView2.NavigationCompleted += (_, _) =>
            {
                if (_siteReady && !_handoffDone)
                    _ = _splashWebView?.CoreWebView2?.ExecuteScriptAsync("window.__zunoSetSiteReady && window.__zunoSetSiteReady();");
            };
            _splashWebView.CoreWebView2.NavigateToString(WebAssets.BuildSplashHtml(_logoHtml));
        };

        await _splashWebView.EnsureCoreWebView2Async(env);

        var curtainScript = WebAssets.BuildCurtainScript(_logoHtml, _launchId);
        await _mainWebView.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(curtainScript);
        _mainWebView.CoreWebView2.Navigate(AppConfig.ZunoUrl);
    }

    private async void OnMainNavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs args)
    {
        if (_mainWebView.CoreWebView2 is null) return;
        var url = _mainWebView.CoreWebView2.Source ?? string.Empty;
        if (string.IsNullOrEmpty(url) || url == "about:blank") return;

        try
        {
            await _mainWebView.CoreWebView2.ExecuteScriptAsync(WebAssets.BuildShellOverlayJs(AppConfig.AppVersion));
            await SyncSettingsToWebAsync();

            if (!args.IsSuccess || url.Contains("chrome-error:", StringComparison.OrdinalIgnoreCase))
            {
                MarkSiteReady();
                return;
            }

            if (url.Contains("zuno-official", StringComparison.OrdinalIgnoreCase))
                await _mainWebView.CoreWebView2.ExecuteScriptAsync(WebAssets.BuildReadinessProbeJs());
            else
                MarkSiteReady();

            if (_updater.LatestRelease is not null)
                await PushUpdateUiAsync(_updater.LatestRelease);
        }
        catch
        {
            MarkSiteReady();
        }
    }

    private void OnNewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs args)
    {
        var uri = args.Uri ?? "";
        if (uri.Contains("zuno-official", StringComparison.OrdinalIgnoreCase))
        {
            args.Handled = true;
            _mainWebView.CoreWebView2?.Navigate(uri);
            return;
        }

        args.Handled = true;
        try
        {
            Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
        }
        catch
        {
            // Ignore malformed URLs
        }
    }

    private void OnWebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs args)
    {
        try
        {
            var raw = args.TryGetWebMessageAsString();
            if (string.IsNullOrWhiteSpace(raw)) return;
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;
            if (!root.TryGetProperty("cmd", out var cmdEl)) return;

            var cmd = cmdEl.GetString();
            switch (cmd)
            {
                case "site_ready":
                    MarkSiteReady();
                    break;
                case "splash_handoff":
                    PerformHandoff();
                    break;
                case "start_drag":
                    if (WindowState == FormWindowState.Maximized)
                        WindowState = FormWindowState.Normal;
                    NativeWindowChrome.BeginNativeDrag(Handle);
                    break;
                case "resize_edge":
                    if (root.TryGetProperty("edge", out var edgeEl))
                    {
                        if (WindowState == FormWindowState.Maximized)
                            WindowState = FormWindowState.Normal;
                        NativeWindowChrome.BeginNativeResize(Handle, edgeEl.GetString() ?? "");
                    }
                    break;
                case "minimize":
                    WindowState = FormWindowState.Minimized;
                    break;
                case "toggle_maximize":
                    WindowState = WindowState == FormWindowState.Maximized
                        ? FormWindowState.Normal
                        : FormWindowState.Maximized;
                    break;
                case "request_close":
                    HandleCloseRequest();
                    break;
                case "close_decision":
                    HandleCloseDecision(root);
                    break;
                case "get_settings":
                    _ = SyncSettingsToWebAsync();
                    break;
                case "set_close_behavior":
                    if (root.TryGetProperty("value", out var valEl) &&
                        Enum.TryParse<CloseBehavior>(valEl.GetString(), true, out var parsed))
                    {
                        SetCloseBehavior(parsed);
                        _ = ExecMainJsAsync("window.__zunoMiniToast && window.__zunoMiniToast('Close behavior updated');");
                    }
                    break;
                case "save_update_url":
                    if (root.TryGetProperty("url", out var urlEl))
                    {
                        _settings.UpdateUrlOverride = (urlEl.GetString() ?? "").Trim();
                        _settings.Save();
                    }
                    break;
                case "check_updates":
                    _ = RunUpdateCheckAsync(manual: true);
                    break;
                case "skip_update":
                    if (root.TryGetProperty("version", out var verEl))
                    {
                        _settings.SkippedVersion = verEl.GetString();
                        _settings.Save();
                    }
                    break;
                case "install_update":
                    _ = InstallUpdateAsync();
                    break;
            }
        }
        catch
        {
            // Ignore malformed web messages
        }
    }

    private void MarkSiteReady()
    {
        _siteReady = true;
        if (_handoffDone)
        {
            _ = ExecMainJsAsync("window.__zunoPlayReveal && window.__zunoPlayReveal(false);");
            return;
        }

        if (_splashWebView?.CoreWebView2 is not null)
        {
            _ = _splashWebView.CoreWebView2.ExecuteScriptAsync("window.__zunoSetSiteReady && window.__zunoSetSiteReady();");
        }
    }

    private async void PerformHandoff()
    {
        if (_handoffDone) return;
        _handoffDone = true;

        if (_splashWebView is not null)
        {
            try
            {
                _splashWebView.Visible = false;
                Controls.Remove(_splashWebView);
                _splashWebView.Dispose();
            }
            catch { }
            _splashWebView = null;
        }

        _mainWebView.Focus();
        await ExecMainJsAsync("window.__zunoPlayReveal && window.__zunoPlayReveal(false);");

        if (_settings.AutoCheckUpdates)
        {
            await Task.Delay(1200);
            await RunUpdateCheckAsync(manual: false);
        }
    }

    private void HandleCloseRequest()
    {
        if (!_handoffDone)
        {
            ExitCompletely();
            return;
        }

        switch (_settings.CloseBehavior)
        {
            case CloseBehavior.Tray:
                HideToTray();
                break;
            case CloseBehavior.Quit:
                ExitCompletely();
                break;
            default:
                _ = ExecMainJsAsync("window.__zunoShowCloseModal && window.__zunoShowCloseModal();");
                break;
        }
    }

    private void HandleCloseDecision(JsonElement root)
    {
        var action = root.TryGetProperty("action", out var aEl) ? aEl.GetString() : "tray";
        var remember = root.TryGetProperty("remember", out var rEl) && rEl.ValueKind == JsonValueKind.True;

        if (remember)
            SetCloseBehavior(string.Equals(action, "quit", StringComparison.OrdinalIgnoreCase)
                ? CloseBehavior.Quit
                : CloseBehavior.Tray);

        if (string.Equals(action, "quit", StringComparison.OrdinalIgnoreCase))
            ExitCompletely();
        else
            HideToTray();
    }

    private void HideToTray()
    {
        SaveCurrentBounds();
        Hide();
        if (!_trayHintShown && _trayIcon is not null)
        {
            _trayHintShown = true;
            _trayIcon.ShowBalloonTip(
                2200,
                "Zuno is running in the tray",
                "Double-click the tray icon anytime to reopen Zuno.",
                ToolTipIcon.Info
            );
        }
    }

    private void RestoreFromTray()
    {
        if (!Visible) Show();
        if (WindowState == FormWindowState.Minimized)
            WindowState = FormWindowState.Normal;
        Activate();
        BringToFront();
        _mainWebView.Focus();
    }

    private void ExitCompletely()
    {
        _forceExit = true;
        SaveCurrentBounds();
        Close();
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!_forceExit && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            HandleCloseRequest();
            return;
        }

        SaveCurrentBounds();
        _updateTimer?.Stop();
        _updateTimer?.Dispose();
        if (_trayIcon is not null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        _singleInstance.Dispose();
    }

    private void OnFormResize(object? sender, EventArgs e)
    {
        NativeWindowChrome.ApplyModernDarkChrome(Handle, rounded: WindowState != FormWindowState.Maximized);
        if (Visible && WindowState != FormWindowState.Minimized)
            SaveCurrentBounds();
    }

    private void OnFormMove(object? sender, EventArgs e)
    {
        if (Visible && WindowState == FormWindowState.Normal)
            SaveCurrentBounds();
    }

    private async Task RunUpdateCheckAsync(bool manual)
    {
        var (hasUpdate, info, status) = await _updater.CheckForUpdateAsync(manual);
        if (IsDisposed) return;

        BeginInvoke(async () =>
        {
            await ExecMainJsAsync($"window.__zunoSetUpdateCheckStatus && window.__zunoSetUpdateCheckStatus({JsonSerializer.Serialize(status)});");
            if (hasUpdate && info is not null)
            {
                await PushUpdateUiAsync(info);
            }
            else if (manual)
            {
                await ExecMainJsAsync($"window.__zunoMiniToast && window.__zunoMiniToast({JsonSerializer.Serialize(status)});");
            }
        });
    }

    private Task PushUpdateUiAsync(UpdateReleaseInfo info)
    {
        var payload = JsonSerializer.Serialize(new
        {
            version = info.Version,
            notes = info.Notes,
            mandatory = info.Mandatory
        });
        return ExecMainJsAsync($"window.__zunoShowUpdate && window.__zunoShowUpdate({payload});");
    }

    private async Task InstallUpdateAsync()
    {
        await _updater.DownloadAndInstallAsync(
            reportProgress: (pct, text, failed) =>
            {
                if (IsDisposed) return;
                BeginInvoke(() =>
                {
                    _ = ExecMainJsAsync(
                        $"window.__zunoUpdateProgress && window.__zunoUpdateProgress({pct}, {JsonSerializer.Serialize(text)}, {(failed ? "true" : "false")});"
                    );
                });
            },
            prepareForExit: () =>
            {
                if (IsDisposed) return;
                Invoke(() =>
                {
                    _forceExit = true;
                    SaveCurrentBounds();
                    if (_trayIcon is not null)
                    {
                        _trayIcon.Visible = false;
                        _trayIcon.Dispose();
                    }
                    _singleInstance.Dispose();
                });
            }
        );
    }

    private Task SyncSettingsToWebAsync()
    {
        var payload = JsonSerializer.Serialize(new
        {
            closeBehavior = _settings.CloseBehavior.ToString(),
            updateUrlOverride = _settings.UpdateUrlOverride
        });
        return ExecMainJsAsync($"window.__zunoSyncSettings && window.__zunoSyncSettings({payload});");
    }

    private async Task ExecMainJsAsync(string script)
    {
        try
        {
            if (_mainWebView?.CoreWebView2 is not null && !IsDisposed)
                await _mainWebView.CoreWebView2.ExecuteScriptAsync(script);
        }
        catch
        {
            // Ignore if WebView is disposing
        }
    }

    private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkColorTable()) { }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = Color.White;
            base.OnRenderItemText(e);
        }
    }

    private sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(42, 42, 48);
        public override Color MenuItemBorder => Color.FromArgb(62, 62, 70);
        public override Color MenuBorder => Color.FromArgb(45, 45, 52);
        public override Color ToolStripDropDownBackground => Color.FromArgb(20, 20, 24);
        public override Color ImageMarginGradientBegin => Color.FromArgb(20, 20, 24);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(20, 20, 24);
        public override Color ImageMarginGradientEnd => Color.FromArgb(20, 20, 24);
        public override Color SeparatorDark => Color.FromArgb(48, 48, 54);
        public override Color CheckBackground => Color.FromArgb(60, 60, 68);
        public override Color CheckSelectedBackground => Color.FromArgb(75, 75, 84);
    }
}
