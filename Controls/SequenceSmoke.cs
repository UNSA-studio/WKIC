using Microsoft.UI.Xaml;
using System.Text;

namespace WinTP;

public sealed partial class MainWindow
{
    // Smoke tests drive the actual checkboxes, plan builder, runner and report writer.
    // Only the system picker and the cancellation barrier are replaced by fixtures.
    private sealed partial class SequencePanel
    {
        internal async Task VerifySelectionAsync()
        {
            if (!Program.SmokeMode || !ReferenceEquals(_owner._sequence, this) || !_owner.SequenceVisible)
                throw new InvalidOperationException("仅在当前验机自检页运行。");
            if (Selection.DiskMiB != null || Selection.Folder != null || !Start.IsEnabled ||
                !InspectionDevices.Plan(Selection).Select(step => step.Kind)
                    .SequenceEqual(new[] { InspectionKind.Memory, InspectionKind.Battery }))
                throw new InvalidOperationException("默认计划必须排除磁盘写入。");

            _battery.IsChecked = false;
            _memory.IsChecked = false;
            if (Start.IsEnabled || Selection.Count != 0) throw new InvalidOperationException("空计划仍能启动。");
            _memory.IsChecked = true;
            _ramSize.SelectedIndex = 0;
            _diskSize.SelectedIndex = 0;
            Disk.IsChecked = true;
            if (Start.IsEnabled || Selection.BlockedReason == null) throw new InvalidOperationException("未选目录时不应启用磁盘测试。");
            await RunAsync();
            if (_owner._inspections.LastBatch != null) throw new InvalidOperationException("缺少目录时执行了部分计划。");

            SetFolder(Program.SmokeDirectory);
            Disk.IsChecked = false;
            Disk.IsChecked = true;
            if (_folder != null || Start.IsEnabled) throw new InvalidOperationException("取消勾选后复用了旧目录。");
            SetFolder(Program.SmokeDirectory);
            if (!Start.IsEnabled || Selection is not { MemoryMiB: 16, DiskMiB: 16, Battery: false })
                throw new InvalidOperationException("连续检查未采用界面选择的样本。");
            var priorDisk = _owner._inspections[InspectionKind.Disk];
            var priorMemory = _owner._inspections[InspectionKind.Memory];
            await RunAsync();
            var log = _owner._inspections;
            if (log[InspectionKind.Memory]?.State != Finding.Matched || log[InspectionKind.Disk]?.State != Finding.Matched ||
                ReferenceEquals(priorDisk, log[InspectionKind.Disk]) || ReferenceEquals(priorMemory, log[InspectionKind.Memory]) ||
                log[InspectionKind.Battery] != null || log.LastBatch == null || !log.LastBatch.Contains("磁盘 · 校验一致") ||
                Disk.IsChecked == true || _folder != null || !Start.IsEnabled || _owner.InspectionBusy ||
                Directory.EnumerateFiles(Program.SmokeDirectory, "WinTP-*.tmp").Any())
                throw new InvalidOperationException("连续检查或文件清理失败：" + _owner.InspectionReport());
        }
    }

    private async Task CheckSequenceAsync()
    {
        Program.TraceStartup("Inspection: sequential memory and file round trip");
        await _sequence.VerifySelectionAsync();
        Root.UpdateLayout();
        await Screenshot("sequence-complete.png");

        // Wait for the worker to enter the first step, not for an arbitrary time.
        // A late successful return must not overwrite cancellation or start disk I/O.
        var oldDisk = _inspections[InspectionKind.Disk];
        var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        bool diskStarted = false;
        var first = new CheckStep(InspectionKind.Memory, "等待取消", (token, _) =>
        {
            entered.TrySetResult(true);
            if (!token.WaitHandle.WaitOne(TimeSpan.FromSeconds(8))) throw new TimeoutException("停止超时");
            return new(Finding.Matched, "unexpected late success");
        });
        var next = new CheckStep(InspectionKind.Disk, "不得执行", (_, _) =>
        {
            diskStarted = true;
            throw new InvalidOperationException("停止后启动了剩余项");
        });
        var pending = RunStepsAsync([first, next], true);
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(5));
            if (_sequence.Toggle.IsEnabled || _saveInspection.IsEnabled || !_sequence.Start.IsEnabled || _toolChoice.IsEnabled)
                throw new InvalidOperationException("运行中未锁定选择、导出或停止按钮失效。");
        }
        finally { StopInspection(); await pending; }
        if (diskStarted || !ReferenceEquals(oldDisk, _inspections[InspectionKind.Disk]) ||
            _inspections[InspectionKind.Memory]?.State != Finding.Canceled || !_sequence.Toggle.IsEnabled ||
            !_saveInspection.IsEnabled || InspectionBusy || !_inspections.LastBatch.Contains("磁盘 · 未执行"))
            throw new InvalidOperationException("连续检查取消后未正确保留上轮记录。");

        SelectTool(InspectionKind.Mouse);
        if (SequenceVisible || _toolChoice.SelectedIndex != (int)InspectionKind.Mouse)
            throw new InvalidOperationException("连续检查无法返回单项。");
        _mouse.Press(0, 1_000_000); _mouse.Release(0);
        _mouse.Press(0, 1_027_000); _mouse.Release(0);
        RecordMouseSample();
        if (!_confirm.IsEnabled || !_inspectionStatus.Text.Contains("建议复测") ||
            _inspections[_tool]?.State != Finding.Waiting) throw new InvalidOperationException("短间隔点击不应被自动判定好坏。");
        _mouse.Press(1, 2_000_000); RecordMouseSample(); ClearHeldPointers();
        if (_confirm.IsEnabled) throw new InvalidOperationException("缺少抬起记录时仍允许确认正常。");
        _observation.Text = "模拟鼠标复测 · synthetic";
        if (_inspections.Note(InspectionKind.Mouse) != _observation.Text) throw new InvalidOperationException("备注必须同步保存");
        Root.UpdateLayout();
        await Screenshot("mouse-rapid.png");
    }

    private void VerifyInspectionExport()
    {
        if (!Program.SmokeMode) throw new InvalidOperationException("Smoke mode required");
        string report = InspectionReport();
        string path = Report.WriteText(Path.Combine(Program.SmokeDirectory, "inspection-report.txt"), report);
        byte[] bytes = File.ReadAllBytes(path);
        if (!bytes.AsSpan().StartsWith(Encoding.UTF8.GetPreamble()) || File.ReadAllText(path, new UTF8Encoding(false, true)) != report)
            throw new InvalidDataException("验机汇总 UTF-8 文件回读不一致。");
        foreach (string expected in new[] { "内存 · 已取消", "磁盘 · 未执行", "磁盘 · 校验一致", "不属于本轮结果",
            "鼠标 · 待确认", "建议复测", "模拟鼠标复测 · synthetic", "完整响应 1/104", "WARP 软件渲染" })
            if (!report.Contains(expected)) throw new InvalidDataException("验机汇总缺少：" + expected);
        if (report.Contains("人工正常") || report.Contains("unexpected late success"))
            throw new InvalidDataException("验机汇总包含错误判定。");
    }
}