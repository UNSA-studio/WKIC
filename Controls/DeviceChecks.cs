using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;

namespace WinTP;

public sealed partial class MainWindow
{
    private int _channelsPlayed, _gain = 6, _memoryMiB = 64, _fileMiB = 32;
    private string _testDirectory;

    private async Task RunInspectionAsync(string start,
        Func<CancellationToken, IProgress<CheckProgress>, InspectionRecord> check)
    {
        if (InspectionBusy || _page != "inspect" || _closed) return;
        var kind = _tool;
        using var run = CancellationTokenSource.CreateLinkedTokenSource(_closing.Token);
        _inspectionRun = run;
        _checkBar.Value = 0;
        _inspections.Record(kind, new(Finding.Running, start));
        RefreshInspection();
        var progress = new Progress<CheckProgress>(item =>
        {
            if (_closed || _inspectionRun != run || run.IsCancellationRequested || _page != "inspect" || _tool != kind) return;
            _checkBar.Value = item.Percent;
            _inspectionStatus.Text = $"{item.Phase} · {item.Percent}%";
        });
        try
        {
            var record = await Task.Run(() => check(run.Token, progress), run.Token);
            run.Token.ThrowIfCancellationRequested();
            _inspections.Record(kind, record);
        }
        catch (OperationCanceledException) { _inspections.Record(kind, new(Finding.Canceled, "本次未完成，不计为通过。")); }
        catch (Exception ex)
        {
            _inspections.Record(kind, new(Finding.Failed, ex.Message));
        }
        finally
        {
            _inspectionRun = null;
            RefreshInspection(); UpdateActions();
        }
    }

    private FrameworkElement AudioTool()
    {
        var gain = new Slider { Minimum = 1, Maximum = 12, StepFrequency = 1, Value = _gain };
        var value = Text($"信号幅度 {_gain}% · 不改系统音量", 13);
        gain.ValueChanged += (_, e) =>
        {
            _gain = (int)Math.Round(e.NewValue);
            value.Text = $"信号幅度 {_gain}% · 不改系统音量";
        };
        async Task Play(bool left)
        {
            if (InspectionBusy) return;
            int level = _gain, flag = left ? 1 : 2;
            _channelsPlayed &= ~flag;
            int played = _channelsPlayed | flag;
            string channels = played == 3 ? "左、右声道" : left ? "左声道" : "右声道";
            await RunInspectionAsync(left ? "正在播放左声道…" : "正在播放右声道…", (token, _) =>
            {
                InspectionDevices.PlayChannel(left, level, token);
                return new(Finding.Waiting, $"已播放{channels} · 440 Hz，单次 0.7 秒。请按实际听感判断。");
            });
            if (_inspections[InspectionKind.Audio]?.State == Finding.Waiting) _channelsPlayed = played;
            RefreshInspection();
        }
        return Stack(Text("先调低耳机或音箱音量。依次点左右两侧，确认声音方向、杂音和断续。使用系统默认输出设备。"),
            value, gain, Horizontal(Button("播放左声道", async () => await Play(true)), Button("播放右声道", async () => await Play(false))),
            Text("两边都播放后才可确认正常。若两边同时响，请先排查 Windows 的单声道音频设置。", 13));
    }

    private FrameworkElement BatteryTool() => Stack(
        Text("读取 Windows 提供的电池组快照，不进行充放电压测。插拔电源后可重新读取。"),
        Button("读取电池状态", async () => await RunInspectionAsync("正在读取电池…", (_, _) => InspectionDevices.ReadBattery()), true),
        Text("满充 / 设计是容量比，不是寿命承诺。电池固件可能缺报数据或报告大于 100% 的数值。", 13));

    private Task CheckBufferAsync(bool disk, int size, string folder)
    {
        return RunInspectionAsync("检查可用空间…", (token, progress) =>
        {
            if (disk)
            {
                string root = InspectionDevices.CheckFolder(folder, size);
                var stats = BufferChecks.CheckFile(folder, size, token, progress);
                return new(Finding.Matched, $"{root} · {stats.MiB} MiB 临时文件回读一致\n顺序写入 {stats.WriteRate:N1} MiB/s · 读取 {stats.ReadRate:N1} MiB/s（含系统缓存）");
            }
            InspectionDevices.CheckAvailableMemory(size);
            BufferChecks.CheckMemory(size, token, progress);
            return new(Finding.Matched, $"{size} MiB 缓冲区 · 4 轮写入与逐字核对，未发现差异。");
        });
    }

    private FrameworkElement BufferTool(bool disk)
    {
        int[] sizes = { 16, 32, 64, 128, 256 };
        var picker = new ComboBox { ItemsSource = sizes.Select(n => $"{n} MiB").ToArray(),
            SelectedIndex = Array.IndexOf(sizes, disk ? _fileMiB : _memoryMiB), MinWidth = 108 };
        picker.SelectionChanged += (_, _) =>
        {
            if (picker.SelectedIndex < 0) return;
            if (disk) _fileMiB = sizes[picker.SelectedIndex]; else _memoryMiB = sizes[picker.SelectedIndex];
        };
        var start = Button(disk ? "开始读写" : "开始校验", async () =>
        {
            if (InspectionBusy) return;
            int size = disk ? _fileMiB : _memoryMiB;
            var folder = _testDirectory;
            if (disk && folder == null) return;
            await CheckBufferAsync(disk, size, folder);
        }, true);
        var line = Horizontal(picker, start);
        if (!disk) return Stack(Text("使用交替位、位置编号和反码写入一块内存，每轮写满后再回读。可随时停止。"), line,
            Text("仅抽检当前进程的缓冲区，不代表整机物理内存无故障。至少保留 256 MiB 可用内存。", 13));
        var selected = Text(_testDirectory ?? "尚未选择文件夹", 13);
        start.IsEnabled = _testDirectory != null;
        var browse = Button("选择文件夹", async () =>
        {
            if (InspectionBusy) return;
            _picking = true; RefreshInspection();
            try
            {
                var result = await new FolderPicker(AppWindow.Id).PickSingleFolderAsync();
                if (result == null || _closed || _page != "inspect" || _tool != InspectionKind.Disk) return;
                _testDirectory = result.Path;
                selected.Text = _testDirectory;
                start.IsEnabled = !string.IsNullOrEmpty(_testDirectory);
            }
            catch (Exception ex) { _inspections.Record(InspectionKind.Disk, new(Finding.Failed, "未能选择文件夹：" + ex.Message)); }
            finally { _picking = false; RefreshInspection(); }
        });
        return Stack(Text("选择要测的本地盘或移动盘文件夹。只新建一个临时文件，写入、刷盘、回读比对后自动清理，至少预留 128 MiB。"),
            SplitLine(selected, browse, 395), line, Text("会产生所选容量的实际写入。读取可能命中系统缓存，不能当作裸盘速度或磁盘健康结论。", 13));
    }
}