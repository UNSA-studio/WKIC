using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

namespace WinTP;

public partial class App : Application
{
    private MainWindow _window;
    public App()
    {
        if (Program.SmokeMode) DebugSettings.XamlResourceReferenceFailed += (_, args) =>
        {
            Directory.CreateDirectory(Program.SmokeDirectory);
            File.AppendAllText(Path.Combine(Program.SmokeDirectory, "xaml-resources.txt"), args.Message + "\n");
        };
        Resources = new ResourceDictionary();
        Resources.MergedDictionaries.Add(new XamlControlsResources());
        var styles = (ResourceDictionary)XamlReader.Load(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Theme.xaml")));
        Resources.MergedDictionaries.Add(styles);
        if (!Resources.ContainsKey("SurfaceStyle") || !Resources.ContainsKey("WindowSurfaceStyle"))
            throw new InvalidOperationException("WinTP theme dictionary was not loaded.");
        UnhandledException += (_, e) =>
        {
            _window?.ReleaseKeyboard();
            e.Handled = true;
            if (Program.SmokeMode)
            {
                Directory.CreateDirectory(Program.SmokeDirectory);
                File.WriteAllText(Path.Combine(Program.SmokeDirectory, "ui-error.txt"), e.Exception.ToString());
                Environment.Exit(3);
            }
            Program.ShowError("界面发生错误，键盘接管已解除：\n" + e.Message);
            if (_window == null) Environment.Exit(3);
            _window.Close();
        };
    }
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }
}
