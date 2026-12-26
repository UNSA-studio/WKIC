using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace WinTP;

public sealed class App : Application
{
    private MainWindow _window;
    public App()
    {
        if (Program.SmokeMode) DebugSettings.XamlResourceReferenceFailed += (_, args) =>
        {
            Directory.CreateDirectory(Program.SmokeDirectory);
            File.AppendAllText(Path.Combine(Program.SmokeDirectory, "xaml-resources.txt"), args.Message + "\n");
        };
        Program.TraceStartup("Application constructor entered");
        UnhandledException += (_, e) =>
        {
            _window?.ReleaseKeyboard();
            e.Handled = true;
            if (Program.SmokeMode)
            {
                Directory.CreateDirectory(Program.SmokeDirectory);
                File.WriteAllText(Path.Combine(Program.SmokeDirectory, "unhandled.txt"), e.Exception.ToString());
                return;
            }
            Program.ShowError("界面发生错误，键盘接管已解除：\n" + e.Message);
            _window?.Close();
        };
        Program.TraceStartup("Application constructor finished");
    }
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Program.TraceStartup("Populate post-launch resource fallbacks");
        Resources["ControlCornerRadius"] = new CornerRadius(4);
        Resources["ButtonCornerRadius"] = new CornerRadius(4);
        Resources["TextControlCornerRadius"] = new CornerRadius(4);
        Resources["OverlayCornerRadius"] = new CornerRadius(8);
        Resources["TabViewItemAddButtonFontSize"] = 14d;
        var transparent = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        foreach (var key in new[]
        {
            "TabViewButtonBackground", "TabViewButtonBackgroundDisabled", "TabViewButtonBackgroundPointerOver", "TabViewButtonBackgroundPressed",
            "TabViewButtonForeground", "TabViewButtonForegroundDisabled", "TabViewButtonForegroundPointerOver", "TabViewButtonForegroundPressed",
            "TabViewScrollButtonBackground", "TabViewScrollButtonBackgroundDisabled", "TabViewScrollButtonBackgroundPointerOver", "TabViewScrollButtonBackgroundPressed",
            "TabViewScrollButtonForeground", "TabViewScrollButtonForegroundDisabled", "TabViewScrollButtonForegroundPointerOver", "TabViewScrollButtonForegroundPressed",
            "TabViewItemHeaderBackground", "TabViewItemHeaderBackgroundSelected", "TabViewItemHeaderBackgroundPointerOver", "TabViewItemHeaderBackgroundPressed", "TabViewItemHeaderBackgroundDisabled",
            "TabViewItemHeaderForeground", "TabViewItemHeaderForegroundSelected", "TabViewItemHeaderForegroundPointerOver", "TabViewItemHeaderForegroundPressed", "TabViewItemHeaderForegroundDisabled"
        }) Resources[key] = transparent;
        Program.TraceStartup("Create MainWindow");
        _window = new MainWindow();
        _window.Activate();
        Program.TraceStartup("MainWindow activated");
    }
}