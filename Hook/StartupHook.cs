using System;
using System.IO;
using System.Reflection;

namespace WinTP.Hook;

internal class StartupHook
{
    private const string Folder = "DLL Code files";

    public static void Initialize()
    {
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