using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

internal class StartupHook
{
    private const string Folder = "DLL Code files";

    [DllImport("kernel32", SetLastError = true, CharSet = CharSet.Unicode, EntryPoint = "AddDllDirectory")]
    private static extern IntPtr AddDllDirectory(string newDirectory);

    [DllImport("kernel32", SetLastError = true)]
    private static extern bool SetDefaultDllDirectories(uint directoryFlags);

    public static void Initialize()
    {
        try
        {
            var folder = Path.Combine(AppContext.BaseDirectory, Folder);
            if (Directory.Exists(folder))
            {
                SetDefaultDllDirectories(0x00001000);
                AddDllDirectory(folder);
            }
        }
        catch { }
        AppDomain.CurrentDomain.AssemblyResolve += Resolve;
    }

    private static Assembly Resolve(object sender, ResolveEventArgs args)
    {
        try
        {
            var simple = new AssemblyName(args.Name).Name;
            if (string.IsNullOrEmpty(simple)) return null;
            var candidate = Path.Combine(AppContext.BaseDirectory, Folder, simple + ".dll");
            if (File.Exists(candidate)) return Assembly.LoadFrom(candidate);
        }
        catch { }
        return null;
    }
}
