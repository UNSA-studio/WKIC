using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.UI.Dispatching;

namespace WinTP;

internal static class Program
{
    private static App _application;
    public const string AppTitle = "Windows Test Program-WinTP";
    public const string AppTitleCn = "Windows 测试程序 · WinTP";
    public const string AppVersion = "1.0.0";
    public const string ManagedDllFolder = "DLL Code files";
    public static bool SmokeMode { get; private set; }
    public static string SmokeDirectory { get; private set; }

    [STAThread]
    private static void Main(string[] args)
    {
        // 入口只做一件事：注册程序集解析器。托管 DLL 统一放在 DLL Code files 子目录。
        RegisterManagedResolver();
        Run(args);
    }

    private static void RegisterManagedResolver()
    {
        AppDomain.CurrentDomain.AssemblyResolve += (sender, e) =>
        {
            try
            {
                var simple = new AssemblyName(e.Name).Name;
                if (string.IsNullOrEmpty(simple)) return null;
                var folder = Path.Combine(AppContext.BaseDirectory, ManagedDllFolder);
                var candidate = Path.Combine(folder, simple + ".dll");
                if (File.Exists(candidate)) return Assembly.LoadFrom(candidate);
            }
            catch { }
            return null;
        };
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Run(string[] args)
    {
        var smoke = args.FirstOrDefault(a => a.StartsWith("--smoke-test=", StringComparison.Ordinal));
        SmokeMode = !string.IsNullOrWhiteSpace(smoke?.Substring("--smoke-test=".Length));
        SmokeDirectory = smoke?.Substring("--smoke-test=".Length);
        if (SmokeMode) SmokeDirectory = Path.GetFullPath(SmokeDirectory);
        TraceStartup("Program.Main entered");
        if (!SmokeMode && !IsAdministrator())
        {
            ShowError("Windows键盘完整性检测需要依靠管理员运行,请使用管理员权限打开");
            Environment.ExitCode = 1;
            return;
        }
        try
        {
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);
            WinRT.ComWrappersSupport.InitializeComWrappers();
            Microsoft.UI.Xaml.Application.Start(_ =>
            {
                SynchronizationContext.SetSynchronizationContext(
                    new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
                _application = new App();
            });
        }
        catch (Exception ex)
        {
            if (SmokeMode)
            {
                Directory.CreateDirectory(SmokeDirectory);
                File.WriteAllText(Path.Combine(SmokeDirectory, "startup-error.txt"), ex.ToString());
            }
            else ShowError("程序启动失败：\n" + ex.Message + "\n请完整解压免安装包，不要单独复制 EXE。");
            Environment.ExitCode = 2;
        }
    }
    internal static void TraceStartup(string phase)
    {
        if (!SmokeMode) return;
        Directory.CreateDirectory(SmokeDirectory);
        File.AppendAllText(Path.Combine(SmokeDirectory, "startup-phase.txt"), $"{DateTime.Now:HH:mm:ss.fff} {phase}\n");
    }
    public static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }
    public static void ShowError(string message) => MessageBox(0, message, AppTitleCn, 0x10);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW")]
    private static extern int MessageBox(nint owner, string message, string caption, uint type);
}
