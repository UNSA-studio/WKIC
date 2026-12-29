using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace WinTP;

public sealed partial class MainWindow
{
    private SequencePanel _sequence;
    private bool SequenceVisible => _sequence?.View.Visibility == Visibility.Visible;

    // Own the controls as a group. When a page is left, old callbacks cannot update
    // a newly constructed page or carry disk consent over to the next run.
    private sealed partial class SequencePanel
    {
        private readonly MainWindow _owner;
        private readonly CheckBox _memory = new() { Content = "内存校验", IsChecked = true };
        private readonly CheckBox _battery = new() { Content = "读取电池状态", IsChecked = true };
        internal readonly CheckBox Disk = new() { Content = "磁盘读写", IsChecked = false };
        private readonly ComboBox _ramSize, _diskSize;
        private readonly ContentControl _options;
        private readonly TextBlock _destination, _status, _summary;
        private readonly ProgressBar _bar = new() { Maximum = 100, Visibility = Visibility.Collapsed };
        private readonly Button _browse;
        private string _folder;
        internal readonly Button Toggle, Start;
        internal readonly ScrollViewer View;
        private static readonly int[] Sizes = { 16, 32, 64, 128, 256 };

        internal SequencePanel(MainWindow owner)
        {
            _owner = owner;
            Toggle = Button("连续检查", () => owner.ShowSequence(!owner.SequenceVisible));
            _ramSize = SizeBox(64, "内存样本大小");
            _diskSize = SizeBox(32, "磁盘写入大小");
            _destination = Text("尚未选择文件夹", 13);
            _browse = Button("选择文件夹", async () =>
            {
                var path = await owner.PickInspectionFolderAsync();
                if (owner._sequence != this || path == null) return;
                SetFolder(path);
            });
            var options = Stack(SplitLine(_memory, _ramSize, 300), _battery,
                SplitLine(Disk, _diskSize, 300), SplitLine(_destination, _browse, 355));
            options.Spacing = 6;
            _options = new ContentControl { HorizontalContentAlignment = HorizontalAlignment.Stretch, Content = options };
            _status = Text("", 14);
            _summary = Text("", 14);
            Start = Button("开始检查", async () =>
            {
                if (owner._inspectionRun != null) { owner.StopInspection(); return; }
                await RunAsync();
            }, true);
            var title = Text("连续检查", 21); title.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;
            var body = Stack(title, Text("按顺序检查勾选项。单项失败不影响下一项；需人工判断的项目请单独测试。"),
                _options, Text("磁盘只在所选目录创建临时文件，回读后清理。至少预留 128 MiB，速度含系统缓存。", 13),
                _bar, SplitLine(_status, Start, 380), _summary);
            body.Spacing = 10;
            View = Scroll(Card(body));
            View.Visibility = Visibility.Collapsed;
            foreach (var box in new[] { _memory, _battery, Disk })
            {
                box.Checked += (_, _) => Refresh();
                box.Unchecked += (_, _) => { if (box == Disk) ForgetFolder(); Refresh(); };
            }
            _ramSize.SelectionChanged += (_, _) => Refresh();
            _diskSize.SelectionChanged += (_, _) => Refresh();
        }

        private static ComboBox SizeBox(int initial, string name)
        {
            var box = new ComboBox { ItemsSource = Sizes.Select(n => $"{n} MiB").ToArray(),
                SelectedIndex = Array.IndexOf(Sizes, initial), MinWidth = 108 };
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(box, name);
            return box;
        }

        internal CheckSelection Selection => new(
            _memory.IsChecked == true ? (_ramSize.SelectedIndex < 0 ? 0 : Sizes[_ramSize.SelectedIndex]) : null,
            _battery.IsChecked == true,
            Disk.IsChecked == true ? (_diskSize.SelectedIndex < 0 ? 0 : Sizes[_diskSize.SelectedIndex]) : null,
            Disk.IsChecked == true ? _folder : null);

        private void SetFolder(string path)
        {
            if (Disk.IsChecked != true || _owner.InspectionBusy || !_owner.SequenceVisible || _owner._sequence != this) return;
            _folder = path;
            _destination.Text = path;
            Refresh();
        }

        private void ForgetFolder()
        {
            _folder = null;
            _destination.Text = "尚未选择文件夹";
        }

        internal void ClearDiskChoice()
        {
            Disk.IsChecked = false;
            ForgetFolder();
            Refresh();
        }

        internal async Task RunAsync()
        {
            if (_owner._sequence != this || !_owner.SequenceVisible || _owner.InspectionBusy) return;
            var plan = Selection;
            if (plan.BlockedReason != null) return;
            try { await _owner.RunStepsAsync(InspectionDevices.Plan(plan), true); }
            finally { if (_owner._sequence == this && !_owner._closed) ClearDiskChoice(); }
        }

        internal void Progress(string message, double percent)
        {
            _status.Text = message;
            _bar.Value = percent;
        }

        internal void Refresh()
        {
            if (_owner._sequence != this || !_owner.SequenceVisible || _owner._closed) return;
            var plan = Selection;
            var run = _owner._inspectionRun;
            _options.IsEnabled = !_owner.InspectionBusy;
            _ramSize.IsEnabled = plan.MemoryMiB.HasValue;
            _diskSize.IsEnabled = _browse.IsEnabled = plan.DiskMiB.HasValue;
            _destination.Visibility = _browse.Visibility = plan.DiskMiB.HasValue ? Visibility.Visible : Visibility.Collapsed;
            _bar.Visibility = run == null ? Visibility.Collapsed : Visibility.Visible;
            Start.Content = run == null ? "开始检查" : "停止检查";
            Start.IsEnabled = run == null ? !_owner.InspectionBusy && plan.BlockedReason == null : !run.IsCancellationRequested;
            _summary.Text = run == null ? _owner._inspections.LastBatch ?? "" : "";
            _summary.Visibility = _summary.Text.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
            if (run?.IsCancellationRequested == true) _status.Text = "正在停止，等待当前操作结束…";
            if (run == null) _status.Text = plan.BlockedReason ?? ($"已选 {plan.Count} 项" +
                (plan.DiskMiB.HasValue ? $" · 将写入 {plan.DiskMiB} MiB" : " · 不写入磁盘测试文件"));
        }
    }

    private void ShowSequence(bool show)
    {
        if (_page != "inspect" || _sequence == null || InspectionBusy || SequenceVisible == show) return;
        ClearHeldPointers();
        _inspectionScroll.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
        _sequence.View.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        _sequence.Toggle.Content = show ? "返回单项" : "连续检查";
        if (!show) _sequence.ClearDiskChoice();
        _toolChoice.SelectedIndex = show ? -1 : (int)_tool;
        _toolChoice.PlaceholderText = show ? "连续检查 · 选择单项" : "选择验机项目";
        RefreshInspection();
    }

    private void StopInspection()
    {
        _inspectionRun?.Cancel();
        RefreshInspection();
    }

    private async Task RunStepsAsync(IReadOnlyList<CheckStep> steps, bool batch)
    {
        if (InspectionBusy || _page != "inspect" || _closed || SequenceVisible != batch) return;
        using var run = CancellationTokenSource.CreateLinkedTokenSource(_closing.Token);
        _inspectionRun = run;
        _inspectionNote.Visibility = Visibility.Collapsed;
        int active = -1;
        IProgress<CheckProgress> Begin(int index)
        {
            active = index;
            var step = steps[index];
            RefreshInspection();
            void Draw(CheckProgress item)
            {
                if (_closed || _inspectionRun != run || run.IsCancellationRequested || _page != "inspect" || active != index) return;
                string detail = $"{item.Phase} · {item.Percent}%";
                if (batch) _sequence.Progress($"{index + 1}/{steps.Count} · {InspectionLog.Title(step.Kind)} · {detail}",
                    (index * 100d + item.Percent) / steps.Count);
                else
                {
                    _checkBar.Value = item.Percent;
                    _inspectionStatus.Text = item.Percent == 0 ? step.Start : detail;
                }
            }
            Draw(new(step.Start, 0));
            return new Progress<CheckProgress>(Draw);
        }
        try { await InspectionSequence.RunAsync(steps, _inspections, run.Token, Begin, batch); }
        finally
        {
            _inspectionRun = null;
            RefreshInspection(); UpdateActions();
        }
    }
}
