using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

namespace WinTP;

public partial class App : Application, IXamlMetadataProvider
{
    private MainWindow _window;
    private Microsoft.UI.Xaml.XamlTypeInfo.XamlControlsXamlMetaDataProvider _metadata;
    private Microsoft.UI.Xaml.XamlTypeInfo.XamlControlsXamlMetaDataProvider Metadata => _metadata ??= new();
    public IXamlType GetXamlType(Type type) => Metadata.GetXamlType(type);
    public IXamlType GetXamlType(string fullName) => Metadata.GetXamlType(fullName);
    public XmlnsDefinition[] GetXmlnsDefinitions() => Metadata.GetXmlnsDefinitions();
    public App()
    {
        if (Program.SmokeMode) DebugSettings.XamlResourceReferenceFailed += (_, args) =>
        {
            Directory.CreateDirectory(Program.SmokeDirectory);
            File.AppendAllText(Path.Combine(Program.SmokeDirectory, "xaml-resources.txt"), args.Message + "\n");
        };
        Program.TraceStartup("Application constructor: initialize resources");
        // Application creates its ResourceDictionary before the constructor runs.
        // Replacing it here crashes unpackaged Microsoft.UI.Xaml on some runners.
        Resources.MergedDictionaries.Add(new XamlControlsResources());
        Program.TraceStartup("WinUI controls resources added; load project theme");
        var styles = (ResourceDictionary)XamlReader.Load(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Theme.xaml")));
        Resources.MergedDictionaries.Add(styles);
        Program.TraceStartup("Project theme parsed");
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
        Program.TraceStartup("Create MainWindow");
        _window = new MainWindow();
        _window.Activate();
        Program.TraceStartup("MainWindow activated");
    }
}
