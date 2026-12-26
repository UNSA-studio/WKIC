using Microsoft.UI.Xaml;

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
        InitializeComponent();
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
