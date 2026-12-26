using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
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
        Program.TraceStartup("Load WinUI controls resources");
        var transparent = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        foreach (var key in new[]
        {
            "AcrylicBackgroundFillColorDefaultBrush", "AcrylicBackgroundFillColorDefaultFallbackBrush",
            "SolidBackgroundFillColorBaseBrush", "SolidBackgroundFillColorSecondaryBrush",
            "CardBackgroundFillColorDefaultBrush", "CardBackgroundFillColorSecondaryBrush", "CardStrokeColorDefaultBrush",
            "ControlFillColorDefaultBrush", "ControlFillColorSecondaryBrush", "ControlFillColorTertiaryBrush", "ControlFillColorDisabledBrush",
            "ControlStrokeColorDefaultBrush", "ControlStrokeColorSecondaryBrush", "ControlStrokeColorOnAccentDefaultBrush", "ControlStrokeColorOnAccentSecondaryBrush",
            "TextFillColorPrimaryBrush", "TextFillColorSecondaryBrush", "TextFillColorTertiaryBrush", "TextFillColorDisabledBrush",
            "TextOnAccentFillColorPrimaryBrush", "TextOnAccentFillColorSecondaryBrush", "TextOnAccentFillColorDisabledBrush",
            "AccentFillColorDefaultBrush", "AccentFillColorSecondaryBrush", "AccentFillColorTertiaryBrush", "AccentFillColorDisabledBrush",
            "ControlStrongFillColorDefaultBrush", "ControlStrongFillColorDisabledBrush", "ControlStrongStrokeColorDefaultBrush"
        }) Resources[key] = transparent;
        Resources["ControlCornerRadius"] = new CornerRadius(4);
        Resources["OverlayCornerRadius"] = new CornerRadius(8);
        Resources["TabViewItemAddButtonFontSize"] = 14d;
        Resources.MergedDictionaries.Add(new XamlControlsResources());
        Program.TraceStartup("WinUI controls resources loaded");
        _window = new MainWindow();
        _window.Activate();
        Program.TraceStartup("MainWindow activated");
    }
}