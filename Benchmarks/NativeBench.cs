using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace WinTP;

internal enum TaskKind { Cpu, Compute, Sprites, Cubes }
internal sealed record Workload(TaskKind Kind, string Title, string Description, string Unit)
{
    public static readonly Workload[] All =
    {
        new(TaskKind.Cpu, "CPU · 压缩与解压", "LZ4 单线程 · 1 MiB 固定数据往返，核对还原内容", "MiB/s"),
        new(TaskKind.Compute, "GPU · 并行计算", "DirectCompute · 1,048,576 组整数与浮点数相加，逐项校验", "百万组/秒"),
        new(TaskKind.Sprites, "2D · 精灵绘制", "8,192 个运动图元 · 960 × 540 离屏渲染", "FPS"),
        new(TaskKind.Cubes, "3D · 立方体阵列", "4,096 个旋转立方体 · 深度测试 · 960 × 540", "FPS")
    };
    public double Rate(ulong iterations, double seconds) =>
        iterations * (Kind == TaskKind.Compute ? 1_048_576 / 1_000_000d : 1) / seconds;
}

internal sealed record Measurement(Workload Work, string Device, double Seconds, ulong Count, byte[] Frame, bool Fixture)
{
    public string Score => Fixture ? "功能验证通过（非跑分）" : $"{Work.Rate(Count, Seconds):N2} {Work.Unit}";
    public string Details => $"{Device} · {Seconds:F3} 秒 · {Count:N0} 次 · 结果已校验";
}

internal static class NativeBench
{
    internal const int Width = 960, Height = 540;
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int Poll(int milliseconds);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct Output
    {
        public double Seconds;
        public ulong Count;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Adapter;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)] public string Error;
    }
    [DefaultDllImportSearchPaths(DllImportSearchPath.ApplicationDirectory | DllImportSearchPath.System32)]
    [DllImport("WinTP.Bench.dll", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
    private static extern int RunBenchmark(TaskKind kind, int milliseconds, int smoke, Poll poll,
        out Output result, [Out] byte[] pixels, int bytes);

    internal static Measurement Run(Workload work, int duration, CancellationToken token, IProgress<int> progress)
    {
        token.ThrowIfCancellationRequested();
        var pixels = work.Kind is TaskKind.Sprites or TaskKind.Cubes ? new byte[Width * Height * 4] : Array.Empty<byte>();
        int last = -100;
        int Callback(int elapsed)
        {
            if (token.IsCancellationRequested) return 1;
            if (elapsed >= 0 && elapsed - last >= 80)
            {
                last = elapsed;
                try { progress?.Report(Math.Min(elapsed, duration)); }
                catch { return 1; } // never unwind managed exceptions through D3D/native frames
            }
            return 0;
        }
        int status = RunBenchmark(work.Kind, duration, Program.SmokeMode ? 1 : 0, Callback, out var r, pixels, pixels.Length);
        if (status == 1 || token.IsCancellationRequested) throw new OperationCanceledException(token);
        if (status != 0 || !double.IsFinite(r.Seconds) || r.Seconds <= 0 || r.Count == 0)
            throw new InvalidOperationException((work.Kind == TaskKind.Cpu ? "CPU 测试未完成。" : "请检查 Direct3D 11 功能级别 11_0 与显卡驱动。") + " " + r.Error);
        string device = r.Adapter;
        if (work.Kind == TaskKind.Cpu)
        {
            device = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "CPU";
            try { device = (Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString", null) as string)?.Trim() ?? device; }
            catch (System.Security.SecurityException) { }
        }
        else if (Program.SmokeMode) device = "WARP 软件渲染 · " + device;
        return new(work, device, r.Seconds, r.Count, pixels, Program.SmokeMode);
    }
}