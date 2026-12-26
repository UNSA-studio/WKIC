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
        Program.TraceStartup("Application constructor entered");
        InitializeComponent();
        Program.TraceStartup("Application XAML resources initialized");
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
        Program.TraceStartup("Create MainWindow");
        _window = new MainWindow();
        _window.Activate();
        Program.TraceStartup("MainWindow activated");
    }
}