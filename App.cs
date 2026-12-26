using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.XamlTypeInfo;

namespace WinTP;

public sealed class App : Application, IXamlMetadataProvider
{
    private readonly IXamlMetadataProvider _controlsMetadata = new XamlControlsXamlMetaDataProvider();
    private MainWindow _window;

    public IXamlType GetXamlType(Type type) => _controlsMetadata.GetXamlType(type);
    public IXamlType GetXamlType(string fullName) => _controlsMetadata.GetXamlType(fullName);
    public XmlnsDefinition[] GetXmlnsDefinitions() => _controlsMetadata.GetXmlnsDefinitions();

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
        Resources.MergedDictionaries.Add(new XamlControlsResources());
        Program.TraceStartup("WinUI controls resources loaded");
        _window = new MainWindow();
        _window.Activate();
        Program.TraceStartup("MainWindow activated");
    }
}