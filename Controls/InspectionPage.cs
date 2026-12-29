using System.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI.ViewManagement;

namespace WinTP;

public sealed partial class MainWindow
{
    private readonly InspectionLog _inspections = new();
    private readonly Dictionary<InspectionKind, (Button Item, TextBlock Badge)> _tools = new();
    private InspectionKind _tool;
    private ContentControl _inspectionBody;
    private ComboBox _toolChoice;
    private TextBlock _inspectionStatus, _inspectionCount, _inspectionNote;
    private Button _saveInspection, _clearTool, _confirm, _suspect, _stopCheck;
    private ProgressBar _checkBar;
    private ContentControl _toolInput;
    private ScrollViewer _inspectionScroll;
    private TextBox _observation;
    private CancellationTokenSource _inspectionRun;
    private bool _picking;
    private readonly SolidColorBrush _toolAccent = new(new UISettings().GetColorValue(UIColorType.Accent));
    private bool InspectionBusy => _inspectionRun != null || _benchmarkRun != null || _collecting || _picking || _session.Running;

    private static string InspectionGlyph(InspectionKind kind) => kind switch
    {
        InspectionKind.Display => "\uE7F4", InspectionKind.Audio => "\uE767", InspectionKind.Mouse => "\uE962",
        InspectionKind.Touch => "\uE815", InspectionKind.Memory => "\uE950", InspectionKind.Disk => "\uEDA2",
        _ => "\uE83F"
    };

    private static Grid SplitLine(FrameworkElement start, FrameworkElement end, double threshold = 0)
    {
        var grid = new Grid { ColumnSpacing = 10, RowSpacing = 6 };
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        start.VerticalAlignment = end.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(end, 1);
        grid.Children.Add(start); grid.Children.Add(end);
        if (threshold > 0) grid.SizeChanged += (_, e) =>
        {
            bool compact = e.NewSize.Width < threshold;
            Grid.SetColumn(end, compact ? 0 : 1); Grid.SetRow(end, compact ? 1 : 0);
        };
        return grid;
    }

    private UIElement InspectionPage()
    {
        _tools.Clear();
        var list = new StackPanel { Spacing = 5 };
        _toolChoice = new ComboBox { HorizontalAlignment = HorizontalAlignment.Stretch, PlaceholderText = "选择验机项目" };
        foreach (var kind in InspectionLog.Kinds)
        {
            var icon = new FontIcon { Glyph = InspectionGlyph(kind), FontSize = 17, Foreground = _toolAccent };
            var name = Horizontal(icon, Text(InspectionLog.Title(kind), 15));
            ((TextBlock)name.Children[1]).IsTextSelectionEnabled = false;
            name.Spacing = 9;
            var status = Text("未测试", 12); status.IsTextSelectionEnabled = false; status.Opacity = .8;
            var row = SplitLine(name, status); row.IsHitTestVisible = false;
            var button = Button(InspectionLog.Title(kind), () => SelectTool(kind));
            button.Content = row;
            button.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            button.HorizontalAlignment = HorizontalAlignment.Stretch;
            button.Padding = new Thickness(10, 8, 10, 6);
            Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(button, InspectionLog.Title(kind));
            list.Children.Add(button);
            _tools.Add(kind, (button, status));
            _toolChoice.Items.Add(InspectionLog.Title(kind));
        }
        _toolChoice.SelectedIndex = (int)_tool;
        _toolChoice.SelectionChanged += (sender, _) =>
        {
            if (ReferenceEquals(sender, _toolChoice) && _toolChoice.SelectedIndex >= 0) SelectTool((InspectionKind)_toolChoice.SelectedIndex);
        };
        _inspectionBody = new ContentControl { HorizontalContentAlignment = HorizontalAlignment.Stretch };
        _inspectionScroll = Scroll(_inspectionBody);
        _sequence = new SequencePanel(this);
        var detail = new Grid { Children = { _inspectionScroll, _sequence.View } };
        var side = Scroll(list);
        var main = new Grid { ColumnSpacing = 12 };
        main.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(205) });
        main.ColumnDefinitions.Add(new ColumnDefinition());
        main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        main.RowDefinitions.Add(new RowDefinition());
        Grid.SetColumnSpan(_toolChoice, 2); Grid.SetRow(side, 1); Grid.SetRow(detail, 1); Grid.SetColumn(detail, 1);
        main.Children.Add(_toolChoice); main.Children.Add(side); main.Children.Add(detail);
        var choice = _toolChoice;
        choice.Visibility = Visibility.Collapsed;
        main.SizeChanged += (_, e) =>
        {
            bool narrow = e.NewSize.Width < 710;
            side.Visibility = narrow ? Visibility.Collapsed : Visibility.Visible;
            choice.Visibility = narrow ? Visibility.Visible : Visibility.Collapsed;
            main.ColumnDefinitions[0].Width = new GridLength(narrow ? 0 : 205);
            main.ColumnSpacing = narrow ? 0 : 12; main.RowSpacing = narrow ? 10 : 0;
        };
        _inspectionCount = Text("", 14);
        _inspectionNote = Text("", 13);
        _inspectionNote.Visibility = Visibility.Collapsed;
        _saveInspection = Button("导出验机汇总", SaveInspection, true);
        BuildTool();
        return TwoRows(main, Stack(_inspectionNote, SplitLine(_inspectionCount, Horizontal(_sequence.Toggle, _saveInspection), 555)));
    }

    private void SelectTool(InspectionKind kind)
    {
        if (_page != "inspect" || _inspectionRun != null || _picking) return;
        if (SequenceVisible)
        {
            if (InspectionBusy) return;
            _tool = kind;
            ShowSequence(false);
        }
        else if (_tool == kind) return;
        ClearHeldPointers();
        _tool = kind;
        _toolChoice.SelectedIndex = (int)kind;
        BuildTool();
        _inspectionScroll.ChangeView(null, 0, null, true);
    }

    private void BuildTool()
    {
        var kind = _tool;
        string title = kind switch
        {
            InspectionKind.Display => "屏幕坏点与灰阶", InspectionKind.Audio => "左右声道",
            InspectionKind.Mouse => "鼠标按键与滚轮", InspectionKind.Touch => "多点触控",
            InspectionKind.Memory => "内存写入与回读", InspectionKind.Disk => "磁盘读写与校验", _ => "电池容量与充放电"
        };
        _clearTool = Button("重置此项", ResetTool);
        var heading = Text(title, 21); heading.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;
        FrameworkElement input = kind switch
        {
            InspectionKind.Display => DisplayTool(), InspectionKind.Audio => AudioTool(),
            InspectionKind.Mouse => MouseTool(), InspectionKind.Touch => TouchTool(),
            InspectionKind.Memory => BufferTool(false), InspectionKind.Disk => BufferTool(true),
            _ => BatteryTool()
        };
        _toolInput = new ContentControl { HorizontalContentAlignment = HorizontalAlignment.Stretch, Content = input };
        _observation = new TextBox
        {
            Text = _inspections.Note(kind), MaxLength = 180, PlaceholderText = "备注（选填，随验机汇总导出）",
            HorizontalAlignment = HorizontalAlignment.Stretch, TextWrapping = TextWrapping.Wrap
        };
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(_observation, "验机备注");
        _observation.TextChanging += (sender, _) =>
        {
            if (!ReferenceEquals(sender, _observation) || _page != "inspect") return;
            _inspections.SetNote(kind, _observation.Text);
            RefreshExport();
        };
        _inspectionStatus = Text("", 15);
        _checkBar = new ProgressBar { Maximum = 100, Visibility = Visibility.Collapsed };
        _stopCheck = Button("停止测试", StopInspection);
        _confirm = Button("确认正常", () => MarkTool(Finding.Confirmed));
        _suspect = Button("标记异常", () => MarkTool(Finding.Suspect));
        var verdict = Horizontal(_confirm, _suspect);
        if (kind is not (InspectionKind.Mouse or InspectionKind.Touch or InspectionKind.Audio or InspectionKind.Display))
            verdict.Visibility = Visibility.Collapsed;
        var content = Stack(SplitLine(heading, _clearTool, 360), _toolInput, _checkBar, _inspectionStatus, _stopCheck, verdict, _observation);
        _inspectionBody.Content = Card(content);
        RefreshInspection();
    }

    private void RefreshExport()
    {
        _saveInspection.IsEnabled = !InspectionBusy && (_inspections.HasNotes || _inspections.Count > 0 || _outcomes.Count > 0 || _session.Started != default);
    }

    private void RefreshInspection()
    {
        if (_closed || _page != "inspect" || _inspectionStatus == null) return;
        var result = _inspections[_tool];
        bool idle = !InspectionBusy;
        foreach (var (kind, row) in _tools)
        {
            row.Badge.Text = _inspections[kind]?.Label ?? "未测试";
            row.Item.IsEnabled = _inspectionRun == null && !_picking;
            if (!SequenceVisible && kind == _tool) row.Item.BorderBrush = _toolAccent;
            else row.Item.ClearValue(Control.BorderBrushProperty);
        }
        _toolChoice.IsEnabled = _inspectionRun == null && !_picking;
        _sequence.Toggle.IsEnabled = idle;
        _sequence.Refresh();
        _toolInput.IsEnabled = idle && !SequenceVisible;
        _clearTool.IsEnabled = idle && !SequenceVisible;
        RefreshExport();
        _inspectionCount.Text = $"已记录 {_inspections.Count} / {InspectionLog.Kinds.Length} 项 · 汇总含跑分和键盘摘要";
        _confirm.IsEnabled = idle && !SequenceVisible && CanConfirm();
        _suspect.IsEnabled = idle && !SequenceVisible;
        bool stoppable = _tool is InspectionKind.Memory or InspectionKind.Disk;
        _stopCheck.Visibility = _checkBar.Visibility = _inspectionRun != null && stoppable ? Visibility.Visible : Visibility.Collapsed;
        _stopCheck.IsEnabled = _inspectionRun is { IsCancellationRequested: false };
        _inspectionStatus.Text = _inspectionRun?.IsCancellationRequested == true ? "正在停止，等待当前操作结束…" :
            (_benchmarkRun != null || _collecting) ? "其他测试正在收尾，请稍候。" :
            result == null ? "未测试" : $"{result.Label} · {result.Time:HH:mm:ss}\n{result.Detail}";
    }

    private bool CanConfirm() => _tool switch
    {
        InspectionKind.Display => _patternsSeen.Count == Patterns.Length,
        InspectionKind.Audio => _channelsPlayed == 3 && _inspections[_tool]?.State is Finding.Waiting or Finding.Suspect,
        InspectionKind.Mouse => _mouse.CanConfirm,
        InspectionKind.Touch => _touch.Coverage == TouchSample.Cells && _touch.Active == 0,
        _ => false
    };

    private void MarkTool(Finding verdict)
    {
        if (InspectionBusy || SequenceVisible || (verdict == Finding.Confirmed && !CanConfirm())) return;
        var record = _inspections[_tool];
        _inspections.Record(_tool, new(verdict, record?.Detail ?? "人工标记：设备没有反馈或无法使用。"));
        RefreshInspection();
    }

    private void ResetTool()
    {
        if (InspectionBusy || SequenceVisible) return;
        switch (_tool)
        {
            case InspectionKind.Mouse: _mouse = new(); break;
            case InspectionKind.Touch: _touch = new(); break;
            case InspectionKind.Display: _patternsSeen.Clear(); break;
            case InspectionKind.Audio: _channelsPlayed = 0; break;
            case InspectionKind.Disk: _testDirectory = null; break;
        }
        _inspections.Clear(_tool); _inspectionNote.Visibility = Visibility.Collapsed;
        BuildTool();
    }

    private void LeaveInspection()
    {
        _inspectionRun?.Cancel();
        EndDisplayCheck(); ClearHeldPointers();
        _tools.Clear(); _inspectionBody = null; _toolChoice = null; _inspectionStatus = null;
        _sequence = null;
        _inspectionScroll = null; _observation = null; _toolInput = null; _openDisplay = null;
        _touchText = _mouseText = null; _inspectionCount = _inspectionNote = null;
        _clearTool = _confirm = _suspect = _saveInspection = _stopCheck = null; _checkBar = null;
    }

    private string InspectionReport()
    {
        var text = new StringBuilder($"{Program.AppTitle} {Program.AppVersion} · 验机汇总\r\n{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}\r\n\r\n");
        _inspections.WriteTo(text);
        text.AppendLine("键盘检测摘要");
        if (_session.Started != default && !_session.Running)
            text.AppendLine($"{_session.Started:yyyy-MM-dd HH:mm:ss} · 完整响应 {_session.Responded}/{_session.Required} · 超时 {_session.Skipped} · 未完整响应 {_session.Unfinished}");
        else text.AppendLine("尚无已结束的检测");
        text.AppendLine().AppendLine(_outcomes.Count == 0 ? "性能测试 · 未测试" : BuildPerformanceReport());
        text.AppendLine("人工判断、局部抽检与系统读数不等于硬件无故障。磁盘速度含系统缓存；内存仅检查所选缓冲区。");
        return text.ToString();
    }

    private void SaveInspection()
    {
        if (InspectionBusy) return;
        try
        {
            var path = Report.Save(_hwnd, InspectionReport(), inspection: true);
            if (path == null) return;
            _inspectionNote.Text = "已保存到 " + path;
        }
        catch (Exception ex) { _inspectionNote.Text = "保存失败：" + ex.Message; }
        _inspectionNote.Visibility = Visibility.Visible;
    }
}
