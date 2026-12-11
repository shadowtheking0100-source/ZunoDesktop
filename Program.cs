using System;
using System.Windows.Forms;

namespace ZunoDesktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        NativeWindowChrome.SetAppUserModelId(AppConfig.AppUserModelId);
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        ApplicationConfiguration.Initialize();

        using var singleInstance = new SingleInstance();
        if (!singleInstance.IsPrimaryInstance)
        {
            SingleInstance.SignalExistingInstance();
            return;
        }

        var settings = UserSettings.Load();
        using var form = new MainForm(settings, singleInstance);
        Application.Run(form);
    }
}
