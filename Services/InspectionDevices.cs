using System.ComponentModel;
using System.Runtime.InteropServices;
using Windows.Devices.Power;
using Windows.System.Power;

namespace WinTP;

internal static class InspectionDevices
{
    [DllImport("winmm.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PlaySoundW([In] byte[] wave, nint module, uint flags);

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatus
    {
        public uint Length, Load;
        public ulong TotalPhysical, AvailablePhysical, TotalPageFile, AvailablePageFile;
        public ulong TotalVirtual, AvailableVirtual, AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetDiskFreeSpaceExW(string directory, out ulong available, out ulong total, out ulong free);

    internal static IReadOnlyList<CheckStep> Plan(CheckSelection selection)
    {
        if (selection.BlockedReason is string error) throw new ArgumentException(error, nameof(selection));
        var steps = new List<CheckStep>();
        if (selection.MemoryMiB is int ram) steps.Add(BufferStep(false, ram, null));
        if (selection.Battery) steps.Add(BatteryStep());
        if (selection.DiskMiB is int disk) steps.Add(BufferStep(true, disk, selection.Folder));
        return steps;
    }

    internal static CheckStep BatteryStep() => new(InspectionKind.Battery, "正在读取电池…", (_, _) => ReadBattery());

    internal static CheckStep BufferStep(bool disk, int size, string folder) => new(
        disk ? InspectionKind.Disk : InspectionKind.Memory, "检查可用空间…", (token, progress) =>
        {
            if (disk)
            {
                string root = CheckFolder(folder, size);
                var stats = BufferChecks.CheckFile(folder, size, token, progress);
                return new(Finding.Matched, $"{root} · {stats.MiB} MiB 临时文件回读一致\n顺序写入 {stats.WriteRate:N1} MiB/s · 读取 {stats.ReadRate:N1} MiB/s（含系统缓存）");
            }
            CheckAvailableMemory(size);
            BufferChecks.CheckMemory(size, token, progress);
            return new(Finding.Matched, $"{size} MiB 缓冲区 · 4 轮写入与逐字核对，未发现差异。");
        });

    private static void CheckAvailableMemory(int size)
    {
        var status = new MemoryStatus { Length = (uint)Marshal.SizeOf<MemoryStatus>() };
        if (!GlobalMemoryStatusEx(ref status)) throw new Win32Exception(Marshal.GetLastWin32Error());
        ulong minimum = (ulong)(size + 256) * BufferChecks.MiB;
        if (status.AvailablePhysical < minimum || status.AvailablePageFile < minimum)
            throw new InvalidOperationException("可用内存不足。请减小样本或关闭其他程序，至少预留 256 MiB。");
    }

    internal static string CheckFolder(string directory, int size)
    {
        if (string.IsNullOrWhiteSpace(directory) || !Path.IsPathFullyQualified(directory) || directory.StartsWith(@"\\"))
            throw new IOException("请选择本地磁盘或移动盘上的文件夹。");
        string root = Path.GetPathRoot(directory);
        var drive = new DriveInfo(root);
        if (drive.DriveType is not (DriveType.Fixed or DriveType.Removable or DriveType.Ram))
            throw new IOException("不在网络映射盘、光盘或未知卷上运行。请选择本地盘。");
        // Do not follow links, junctions, cloud placeholders or volume mount points
        // into a different destination than the drive being reported.
        for (var item = new DirectoryInfo(directory); item != null; item = item.Parent)
            if ((item.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("所选目录包含重解析点，请直接选择磁盘上的普通文件夹。");
        if (!GetDiskFreeSpaceExW(directory, out ulong available, out _, out _))
            throw new Win32Exception(Marshal.GetLastWin32Error());
        if (available < (ulong)(size + BufferChecks.ReserveMiB) * BufferChecks.MiB)
            throw new IOException($"可用空间不足，请至少留出 {size + BufferChecks.ReserveMiB} MiB。");
        return root;
    }

    internal static void PlayChannel(bool left, int gain, CancellationToken token)
    {
        var wav = InspectionSignals.StereoWave(left, gain);
        token.ThrowIfCancellationRequested();
        // SND_SYNC | SND_MEMORY | SND_NODEFAULT. The native call cannot outlive the array.
        if (!PlaySoundW(wav, 0, 0x0004 | 0x0002))
            throw new InvalidOperationException("播放失败，请确认默认输出设备已连接且驱动可用。");
    }

    internal static InspectionRecord ReadBattery()
    {
        static string Capacity(int? value) => value is >= 0 ? $"{value:N0} mWh" : "未知";
        var report = Battery.AggregateBattery?.GetReport();
        if (report == null || report.Status == BatteryStatus.NotPresent)
            return new(Finding.Unavailable, "系统未报告电池。台式机或未提供电池接口的设备可跳过此项。");
        string status = report.Status switch
        {
            BatteryStatus.Charging => "充电中", BatteryStatus.Discharging => "放电中",
            BatteryStatus.Idle => "空闲", _ => "状态未知"
        };
        int? full = report.FullChargeCapacityInMilliwattHours;
        int? design = report.DesignCapacityInMilliwattHours;
        int? remaining = report.RemainingCapacityInMilliwattHours;
        int? rate = report.ChargeRateInMilliwatts;
        string power = rate.HasValue ? $"{rate.Value / 1000d:+0.00;-0.00;0.00} W" : "未知";
        string charge = full is > 0 && remaining is >= 0 ? $"{100d * remaining.Value / full.Value:F1}%" : "未知";
        return new(Finding.Read, $"{status} · 估算电量 {charge} · 充放电功率 {power}\n" +
            $"剩余 {Capacity(remaining)}　充满 {Capacity(full)}\n设计容量 {Capacity(design)}　满充 / 设计 {InspectionSignals.CapacityRatio(full, design)}");
    }
}