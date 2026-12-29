using Microsoft.UI.Xaml;
using Windows.Graphics;

namespace WinTP;

public sealed partial class MainWindow
{
    // Synthetic UI checks never play a sound, invoke the picker or mark a device healthy.
    private async Task CheckInspectionAsync()
    {
        if (!Program.SmokeMode) throw new InvalidOperationException("Smoke mode required");
        Program.TraceStartup("Inspection: tools and display patterns");
        Navigate(InspectItem);
        await Task.Delay(160);
        Root.UpdateLayout();
        if (_inspectionBody.ActualWidth <= 0 || _tools.Count != 7 || _confirm.IsEnabled || _inspections.Count != 0)
            throw new InvalidOperationException("验机工具初始化失败");
        await Screenshot("inspection.png");
        BeginDisplayCheck(0);
        for (int i = 0; i < Patterns.Length; i++)
        {
            if (_fullPattern == null || _pattern != i || _fullPattern.Children.Count != 1)
                throw new InvalidOperationException("测试图切换失败");
            StepPattern(1);
        }
        if (_fullPattern != null || _displayTimer.IsEnabled || Root.Children[0].Visibility != Visibility.Visible ||
            !_confirm.IsEnabled || _inspections[_tool]?.State != Finding.Waiting)
            throw new InvalidOperationException("退出测试图后未还原，或误判为正常");
        _observation.Text = "synthetic observation";
        await Task.Delay(50);
        if (!InspectionReport().Contains("synthetic observation")) throw new InvalidOperationException("验机备注缺失");
        ResetTool();
        if (_inspections.Count != 0 || _observation.Text.Length != 0 || _confirm.IsEnabled)
            throw new InvalidOperationException("重置屏幕检查失败");
        foreach (var kind in InspectionLog.Kinds)
        {
            Program.TraceStartup("Inspection: " + kind);
            SelectTool(kind);
            Root.UpdateLayout();
            if (_tool != kind || _toolInput.ActualWidth <= 0 || _toolChoice.SelectedIndex != (int)kind || _confirm.IsEnabled)
                throw new InvalidOperationException("验机子页布局或初始状态异常：" + kind);
        }
        SelectTool(InspectionKind.Memory);
        await CheckBufferAsync(false, 2, null);
        if (_inspections[_tool]?.State != Finding.Matched || _inspectionRun != null)
            throw new InvalidOperationException("验机内存自检失败：" + _inspections[_tool]?.Detail);
        SelectTool(InspectionKind.Disk);
        await CheckBufferAsync(true, 2, Program.SmokeDirectory);
        if (_inspections[_tool]?.State != Finding.Matched || Directory.EnumerateFiles(Program.SmokeDirectory, "WinTP-*.tmp").Any())
            throw new InvalidOperationException("验机文件自检失败：" + _inspections[_tool]?.Detail);
        var report = InspectionReport();
        if (!report.Contains("内存 · 校验一致") || !report.Contains("磁盘 · 校验一致") || !report.Contains("触控 · 未测试") || report.Contains("人工正常"))
            throw new InvalidOperationException("验机汇总状态错误");
        Program.TraceStartup("Inspection: interrupted operation");
        SelectTool(InspectionKind.Memory);
        var pending = RunInspectionAsync("测试中", (token, _) =>
        {
            token.WaitHandle.WaitOne(TimeSpan.FromSeconds(3));
            token.ThrowIfCancellationRequested();
            throw new TimeoutException("未收到取消信号");
        });
        OnNavigationClick(BenchItem);
        await pending;
        if (_inspectionRun != null || _inspections[InspectionKind.Memory]?.State != Finding.Canceled || _page != "bench")
            throw new InvalidOperationException("离开验机页未取消任务");
        Navigate(InspectItem);
        SelectTool(InspectionKind.Touch);
        var previous = AppWindow.Size;
        try
        {
            AppWindow.Resize(new SizeInt32(650, 700));
            await Task.Delay(220);
            Root.UpdateLayout();
            if (_toolChoice.Visibility != Visibility.Visible || _toolInput.ActualWidth <= 0 || _inspections.Count != 2)
                throw new InvalidOperationException("窄窗无法选择验机工具或检测记录丢失");
            await Screenshot("inspection-narrow.png");
            ShowSequence(true);
            Root.UpdateLayout();
            if (!SequenceVisible || _sequence.View.ActualWidth <= 0 || !_sequence.Toggle.IsEnabled)
                throw new InvalidOperationException("窄窗无法打开连续检查");
            await Screenshot("sequence-narrow.png");
        }
        finally { AppWindow.Resize(previous); }
        await Task.Delay(180);
        await CheckSequenceAsync();
        Program.TraceStartup("Inspection: passed");
    }
}