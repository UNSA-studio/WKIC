using System.Text;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Storage.Streams;

namespace WinTP;

public sealed partial class MainWindow
{
    private CancellationTokenSource _benchmarkRun;
    private readonly Dictionary<TaskKind, Measurement> _measurements = new();
    private readonly Dictionary<TaskKind, string> _outcomes = new();
    private readonly HashSet<TaskKind> _chosen = Workload.All.Select(w => w.Kind).ToHashSet();
    private readonly Dictionary<TaskKind, (CheckBox Toggle, TextBlock Metric, TextBlock Details, Image Preview)> _tiles = new();
    private Button _runButton, _saveButton;
    private ComboBox _duration;
    private TextBlock _runStatus;
    private ProgressBar _runBar;
    private string _batchMessage;
    private DateTimeOffset _batchTime;
    private int _durationIndex;
    private int _batchDuration;
    private static readonly int[] Durations = { 3000, 5000, 10000 };

    private UIElement BenchmarksPage()
    {
        _tiles.Clear();
        _duration = new ComboBox { MinWidth = 128 };
        foreach (int ms in Durations) _duration.Items.Add($"每项 {ms / 1000} 秒");
        _duration.SelectedIndex = _durationIndex;
        _duration.SelectionChanged += (_, _) =>
        {
            if (_duration.SelectedIndex >= 0) _durationIndex = _duration.SelectedIndex;
            UpdateActions();
        };
        var summary = Text("选择要测试的项目。图形测试使用系统默认显卡，测量完成后显示实际渲染的最后一帧。", 15);
        var cards = new Grid { RowSpacing = 12, ColumnSpacing = 12 };
        for (int i = 0; i < 2; ++i) cards.ColumnDefinitions.Add(new ColumnDefinition());
        for (int i = 0; i < 4; ++i) cards.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        foreach (var work in Workload.All)
        {
            var box = new CheckBox { Content = work.Title, IsChecked = _chosen.Contains(work.Kind), FontSize = 18 };
            box.Checked += (_, _) => { _chosen.Add(work.Kind); UpdateActions(); };
            box.Unchecked += (_, _) => { _chosen.Remove(work.Kind); UpdateActions(); };
            var metric = Text("待测试", 22);
            metric.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;
            var details = Text("", 13);
            details.Visibility = Visibility.Collapsed;
            var preview = new Image { Visibility = Visibility.Collapsed, MaxHeight = 195, Stretch = Stretch.Uniform };
            _tiles.Add(work.Kind, (box, metric, details, preview));
            var panel = Stack(box, Text(work.Description), metric, details, preview);
            panel.Spacing = 7;
            cards.Children.Add(Card(panel));
            DrawOutcome(work.Kind);
        }
        int previousColumns = 0;
        void Reflow(double available)
        {
            int columns = available >= 735 ? 2 : 1;
            if (columns == previousColumns) return;
            previousColumns = columns;
            cards.ColumnDefinitions[1].Width = columns == 1 ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
            for (int i = 0; i < cards.Children.Count; ++i)
            {
                var card = (FrameworkElement)cards.Children[i];
                Grid.SetRow(card, i / columns);
                Grid.SetColumn(card, i % columns);
            }
        }
        Reflow(Root.ActualWidth - 60);
        cards.SizeChanged += (_, e) => Reflow(e.NewSize.Width);
        var body = Stack(summary, cards, Text("离屏 FPS 不受显示器刷新率限制，不等同于游戏帧率。显卡不可用时会显示原因，不会用软件渲染代替硬件跑分。", 13));
        _runStatus = Text("", 14);
        _runBar = new ProgressBar { Maximum = 100, Visibility = Visibility.Collapsed };
        _runButton = Button("开始测试", async () =>
        {
            if (_benchmarkRun != null) { _benchmarkRun.Cancel(); _runStatus.Text = "正在停止…"; return; }
            await RunSelectedAsync(Durations[_durationIndex]);
        }, true);
        _saveButton = Button("导出报告", SaveBenchmarks);
        var actions = new Grid { ColumnSpacing = 12, RowSpacing = 8 };
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        actions.ColumnDefinitions.Add(new ColumnDefinition());
        actions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        actions.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        actions.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        actions.Children.Add(_runButton);
        var picker = _duration;
        var export = _saveButton;
        Grid.SetColumn(picker, 1); actions.Children.Add(picker);
        Grid.SetColumn(export, 2); actions.Children.Add(export);
        actions.SizeChanged += (_, e) =>
        {
            bool narrow = e.NewSize.Width < 445;
            Grid.SetRow(export, narrow ? 1 : 0);
            Grid.SetColumn(export, narrow ? 0 : 2);
        };
        UpdateActions();
        return TwoRows(Scroll(body), Stack(_runStatus, _runBar, actions));
    }

    private void UpdateActions()
    {
        if (_closed || _page != "bench" || _runButton == null) return;
        bool running = _benchmarkRun != null;
        _duration.IsEnabled = !running;
        foreach (var tile in _tiles.Values) tile.Toggle.IsEnabled = !running;
        _runButton.Content = running ? "停止测试" : "开始测试";
        _runButton.IsEnabled = running || (_chosen.Count > 0 && !_collecting);
        _saveButton.IsEnabled = !running && _outcomes.Count > 0;
        _runBar.Visibility = running ? Visibility.Visible : Visibility.Collapsed;
        if (running) return;
        string estimate = _chosen.Count == 0 ? "请至少选择一项" : $"已选 {_chosen.Count} 项 · 计时 {_chosen.Count * Durations[_durationIndex] / 1000} 秒（另需预热）";
        _runStatus.Text = _collecting ? "设备信息采集中，请稍候。" : string.IsNullOrEmpty(_batchMessage) ? estimate : _batchMessage + "　|　" + estimate;
    }

    private void DrawOutcome(TaskKind kind)
    {
        if (_closed || _page != "bench" || !_tiles.TryGetValue(kind, out var tile)) return;
        tile.Preview.Visibility = tile.Details.Visibility = Visibility.Collapsed;
        tile.Preview.Source = null;
        tile.Metric.Text = _outcomes.GetValueOrDefault(kind, "待测试");
        if (!_measurements.TryGetValue(kind, out var result)) return;
        tile.Metric.Text = result.Score;
        tile.Details.Text = result.Details;
        tile.Details.Visibility = Visibility.Visible;
        if (result.Frame.Length == 0) return;
        var bitmap = new WriteableBitmap(NativeBench.Width, NativeBench.Height);
        using (var output = bitmap.PixelBuffer.AsStream()) output.Write(result.Frame, 0, result.Frame.Length);
        bitmap.Invalidate();
        tile.Preview.Source = bitmap;
        tile.Preview.Visibility = Visibility.Visible;
    }

    private async Task RunSelectedAsync(int milliseconds)
    {
        if (_benchmarkRun != null || _session.Running || _collecting || _chosen.Count == 0) return;
        using var run = CancellationTokenSource.CreateLinkedTokenSource(_closing.Token);
        _benchmarkRun = run;
        var queue = Workload.All.Where(w => _chosen.Contains(w.Kind)).ToArray();
        _measurements.Clear(); _outcomes.Clear();
        _batchTime = DateTimeOffset.Now;
        _batchDuration = milliseconds;
        _batchMessage = null;
        foreach (var item in queue) _outcomes[item.Kind] = "等待中";
        foreach (var item in Workload.All) DrawOutcome(item.Kind);
        _runBar.Value = 0;
        UpdateActions();
        try
        {
            for (int index = 0; index < queue.Length; index++)
            {
                var work = queue[index];
                Program.TraceStartup("Start workload: " + work.Title);
                int step = index;
                run.Token.ThrowIfCancellationRequested();
                _runStatus.Text = $"{step + 1} / {queue.Length}　{work.Title} · 初始化与预热";
                _outcomes[work.Kind] = "测试中…";
                DrawOutcome(work.Kind);
                var progress = new Progress<int>(elapsed =>
                {
                    if (_closed || _page != "bench" || run != _benchmarkRun || run.IsCancellationRequested || _outcomes[work.Kind] != "测试中…") return;
                    _runStatus.Text = $"{step + 1} / {queue.Length}　{work.Title} · {elapsed/1000d:F1} / {milliseconds/1000d:F1} 秒";
                    _runBar.Value = 100d * (step + (double)elapsed / milliseconds) / queue.Length;
                });
                try
                {
                    var result = await Task.Run(() => NativeBench.Run(work, milliseconds, run.Token, progress), run.Token);
                    run.Token.ThrowIfCancellationRequested();
                    _measurements[work.Kind] = result;
                    _outcomes[work.Kind] = result.Score;
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex) { _outcomes[work.Kind] = "未完成 · " + ex.Message; }
                if (_closed) return;
                DrawOutcome(work.Kind);
                _runBar.Value = 100d * (step + 1) / queue.Length;
            }
            _batchMessage = $"已完成 {_measurements.Count} / {queue.Length} 项";
        }
        catch (OperationCanceledException)
        {
            foreach (var item in queue.Where(w => _outcomes[w.Kind] is "等待中" or "测试中…"))
            {
                _outcomes[item.Kind] = "已取消";
                DrawOutcome(item.Kind);
            }
            _batchMessage = $"已停止 · 保留 {_measurements.Count} 项完整结果";
        }
        finally { _benchmarkRun = null; UpdateActions(); }
    }

    private string BuildPerformanceReport()
    {
        var report = new StringBuilder($"{Program.AppTitle} {Program.AppVersion} · 性能测试\r\n{_batchTime:O}\r\n");
        report.AppendLine($"{Environment.OSVersion} · {Environment.ProcessorCount} 个可用逻辑处理器 · 每项目标 {_batchDuration} ms");
        report.AppendLine(Program.SmokeMode ? "CI 功能验证 · WARP 软件渲染 · 非硬件成绩" : "单次预热，计时不含初始化与末帧读回。GPU 计入命令提交与等待完成的时间。");
        foreach (var work in Workload.All.Where(w => _outcomes.ContainsKey(w.Kind)))
        {
            report.AppendLine().AppendLine(work.Title).AppendLine(work.Description).AppendLine(_outcomes[work.Kind]);
            if (_measurements.TryGetValue(work.Kind, out var result)) report.AppendLine(result.Details);
        }
        report.AppendLine().AppendLine("CPU 按原始输入量计算；GPU 每组含一次整数和一次浮点加法；FPS 为离屏完成帧率。详情见 THIRD_PARTY_NOTICES.md。");
        return report.ToString();
    }

    private void SaveBenchmarks()
    {
        try
        {
            string path = Report.Save(_hwnd, BuildPerformanceReport(), benchmarks: true);
            if (path != null) _runStatus.Text = "报告已保存：" + path;
        }
        catch (Exception ex) { _runStatus.Text = "保存失败：" + ex.Message; }
    }

    private async void OpenNotices()
    {
        try
        {
            string content = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "THIRD_PARTY_NOTICES.md"));
            var viewer = Scroll(Text(content));
            viewer.MaxHeight = Math.Max(140, Root.ActualHeight * .55);
            var dialog = new ContentDialog { XamlRoot = Root.XamlRoot, Title = "开源代码与许可", Content = viewer, CloseButtonText = "关闭" };
            await dialog.ShowAsync();
        }
        catch (Exception ex) { Program.ShowError("无法打开开源声明：" + ex.Message); }
    }

    private async Task CheckBenchmarksAsync()
    {
        if (!Program.SmokeMode || _page != "bench" || _tiles.Count != 4) throw new InvalidOperationException("WinTP 首页未加载");
        await Screenshot("benchmarks.png");
        await RunSelectedAsync(100);
        string evidence = BuildPerformanceReport();
        File.WriteAllText(Path.Combine(Program.SmokeDirectory, "benchmarks.txt"), evidence);
        // Preserve failure details in the evidence file before asserting success.
        if (_measurements.Count != 4 || _measurements.Values.Any(r => !r.Fixture || r.Seconds < .099 || r.Count == 0))
            throw new InvalidOperationException(evidence);
        foreach (var kind in new[] { TaskKind.Sprites, TaskKind.Cubes })
        {
            if (_tiles[kind].Preview.Source == null) throw new InvalidOperationException("未显示真实离屏帧");
        }
        await Task.Delay(250);
        await Screenshot("benchmarks-warp.png");
        var previous = _measurements.Values.ToArray();
        var running = RunSelectedAsync(3000);
        _benchmarkRun?.Cancel();
        await running;
        var pendingAfterCancel = _outcomes.Where(pair => pair.Value is "等待中" or "测试中…").Select(pair => pair.Key.ToString()).ToArray();
        File.WriteAllText(Path.Combine(Program.SmokeDirectory, "cancel-debug.txt"),
            $"benchmarkRunNull={_benchmarkRun == null}\nrunButtonEnabled={_runButton.IsEnabled}\npending={string.Join(',', pendingAfterCancel)}\noutcomes={string.Join(";", _outcomes.Select(pair => $"{pair.Key}={pair.Value}"))}\n");
        if (_benchmarkRun != null || !_runButton.IsEnabled || pendingAfterCancel.Length != 0)
            throw new InvalidOperationException("取消测试后仍有性能任务运行：" + string.Join(',', pendingAfterCancel));
        _measurements.Clear(); _outcomes.Clear();
        foreach (var result in previous) { _measurements.Add(result.Work.Kind, result); _outcomes.Add(result.Work.Kind, result.Score); }
    }
}