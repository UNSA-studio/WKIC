using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Windowing;
using Windows.System;
using Windows.UI;

namespace WinTP;

public sealed partial class MainWindow
{
    private static readonly string[] Patterns = { "纯黑", "纯白", "红色", "绿色", "蓝色", "中灰", "16 级灰阶" };
    private readonly HashSet<int> _patternsSeen = new();
    private readonly DispatcherTimer _displayTimer = new() { Interval = TimeSpan.FromSeconds(60) };
    private Grid _fullPattern;
    private AppWindowPresenter _beforePattern;
    private int _pattern;
    private Button _openDisplay;

    private static Grid PatternImage(int id)
    {
        var panel = new Grid { IsHitTestVisible = false };
        if (id < Patterns.Length - 1)
        {
            var color = id switch
            {
                0 => Microsoft.UI.Colors.Black, 1 => Microsoft.UI.Colors.White,
                2 => Microsoft.UI.Colors.Red, 3 => Microsoft.UI.Colors.Lime,
                4 => Microsoft.UI.Colors.Blue, _ => Microsoft.UI.Colors.Gray
            };
            panel.Background = new SolidColorBrush(color);
        }
        else
        {
            for (int i = 0; i < 16; i++)
            {
                panel.ColumnDefinitions.Add(new ColumnDefinition());
                byte c = (byte)(i * 17);
                var strip = new Border { Background = new SolidColorBrush(Color.FromArgb(255, c, c, c)) };
                Grid.SetColumn(strip, i); panel.Children.Add(strip);
            }
        }
        return panel;
    }

    private FrameworkElement DisplayTool()
    {
        var preview = new Grid { Height = 60, CornerRadius = new CornerRadius(5) };
        for (int i = 0; i < Patterns.Length; i++)
        {
            preview.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(i == 6 ? 3 : 1, GridUnitType.Star) });
            var strip = PatternImage(i);
            Grid.SetColumn(strip, i); preview.Children.Add(strip);
        }
        var choose = new ComboBox { ItemsSource = Patterns, SelectedIndex = 0, MinWidth = 126 };
        _openDisplay = Button("全屏检查", () => BeginDisplayCheck(Math.Max(0, choose.SelectedIndex)), true);
        return Stack(preview, Text("黑底看亮点和漏光，白底和彩色看坏点与色斑，灰阶看明暗层次。先将窗口移到要检查的显示器。"),
            Horizontal(choose, _openDisplay), Text("轻触或按 → 切到下一张，← 返回。最后一张再点即可退出；按 Esc、切换窗口或闲置 60 秒也会退出。看完 7 张后可确认正常。", 13));
    }

    private void BeginDisplayCheck(int start)
    {
        if (InspectionBusy || _fullPattern != null || _page != "inspect" || _tool != InspectionKind.Display) return;
        try
        {
            _fullPattern = new Grid { IsTabStop = true, Background = new SolidColorBrush(Microsoft.UI.Colors.Black) };
            _fullPattern.Tapped += (_, e) => { e.Handled = true; StepPattern(1); };
            _fullPattern.KeyDown += (_, e) =>
            {
                e.Handled = true;
                if (e.Key == VirtualKey.Escape) EndDisplayCheck();
                else if (e.Key == VirtualKey.Left) StepPattern(-1);
                else if (e.Key is VirtualKey.Right or VirtualKey.Space or VirtualKey.Enter) StepPattern(1);
            };
            _fullPattern.Loaded += (_, _) => _fullPattern?.Focus(FocusState.Programmatic);
            _displayTimer.Tick += DisplayTimeout;
            _beforePattern = AppWindow.Presenter;
            Root.Children[0].Visibility = Visibility.Collapsed;
            Root.Children.Add(_fullPattern);
            if (!Program.SmokeMode) AppWindow.SetPresenter(AppWindowPresenterKind.FullScreen);
            _pattern = start;
            StepPattern(0);
        }
        catch (Exception ex)
        {
            EndDisplayCheck();
            _inspections.Record(InspectionKind.Display, new(Finding.Failed, "全屏切换失败：" + ex.Message));
            RefreshInspection();
        }
    }

    private void DisplayTimeout(object sender, object e) => EndDisplayCheck();

    private void StepPattern(int delta)
    {
        if (_fullPattern == null) return;
        _pattern += delta;
        if (_pattern == Patterns.Length) { EndDisplayCheck(); return; }
        if (_pattern < 0) _pattern = Patterns.Length - 1;
        _fullPattern.Children.Clear();
        _fullPattern.Children.Add(PatternImage(_pattern));
        _patternsSeen.Add(_pattern);
        _displayTimer.Stop(); _displayTimer.Start();
    }

    private void EndDisplayCheck()
    {
        if (_fullPattern == null || _closed) return;
        var overlay = _fullPattern;
        _fullPattern = null;
        _displayTimer.Stop(); _displayTimer.Tick -= DisplayTimeout;
        Root.Children.Remove(overlay);
        Root.Children[0].Visibility = Visibility.Visible;
        string warning = "";
        try
        {
            if (!Program.SmokeMode && _beforePattern != null && AppWindow.Presenter.Kind == AppWindowPresenterKind.FullScreen)
                AppWindow.SetPresenter(_beforePattern);
        }
        catch (Exception ex)
        {
            warning = "\n窗口还原失败：" + ex.Message;
            try { AppWindow.SetPresenter(AppWindowPresenterKind.Default); } catch { /* The window may be closing. */ }
        }
        _beforePattern = null;
        _inspections.Record(InspectionKind.Display, new(Finding.Waiting,
            $"已展示 {_patternsSeen.Count}/{Patterns.Length} 张 · {string.Join("、", _patternsSeen.Order().Select(i => Patterns[i]))}{warning}"));
        RefreshInspection();
        _openDisplay?.Focus(FocusState.Programmatic);
    }
}