using System.Text;
using WinTP;

internal static class InspectionSequenceTests
{
    public static async Task Run(Action<bool, string> check)
    {
        var sample = new MouseSample();
        sample.Press(0, 1_000_000); sample.Release(0);
        sample.Press(1, 1_005_000); sample.Release(1);
        check(sample.RapidCount == 0 && sample.ShortestUs == null, "different buttons do not create rapid-click pairs");
        sample.Press(0, 1_050_000);
        check(!sample.Press(0, 1_080_000) && sample.RapidCount == 0 && !sample.CanConfirm, "a held key or duplicate down is not a complete click");
        sample.Release(0);
        check(sample.RapidCount == 1 && sample.ShortestUs == 50_000 && sample.CanConfirm && sample.Describe().Contains("建议复测"), "50 ms boundary and user-visible rapid-click suggestion");
        sample.Press(0, 1_100_001); sample.Release(0);
        check(sample.RapidCount == 1 && sample.ShortestUs == 50_000, "do not round 50.001 ms into the detection window");
        sample.Press(0, 1_000); sample.Release(0);
        check(sample.RapidCount == 1, "timestamp rollback cannot underflow or create an extra click");
        sample.Press(0, 1_010); sample.LostCapture(); sample.Press(0, 1_020); sample.Release(0);
        check(!sample.CanConfirm && sample.RapidCount == 1, "a missing release breaks the comparison chain and blocks a false manual pass");
        sample = new MouseSample();
        sample.Press(4, 100); sample.Release(4); sample.Press(4, 5_100); sample.Release(4);
        check(sample.ShortestUs == 5_000 && sample.Describe().Contains("侧键 2") && sample.RapidCount == 1, "side buttons use the same timing measurement");

        var selected = new CheckSelection(64, true, null, AppContext.BaseDirectory);
        check(selected.Count == 2 && selected.BlockedReason == null && selected.DiskMiB == null, "folder alone never requests a write");
        check(new CheckSelection(null, false, null, null).BlockedReason != null, "empty selection is rejected");
        check(new CheckSelection(16, true, 64, null).BlockedReason != null && new CheckSelection(null, false, 16, "relative").BlockedReason != null, "disk requires an explicit absolute folder before starting");
        check(new CheckSelection(257, true, null, null).BlockedReason != null && new CheckSelection(null, false, 0, AppContext.BaseDirectory).BlockedReason != null, "invalid sample sizes cannot reach devices");

        var log = new InspectionLog();
        var order = new List<int>();
        CheckStep memory = new(InspectionKind.Memory, "memory", (_, _) => new(Finding.Matched, "buffer OK"));
        CheckStep battery = new(InspectionKind.Battery, "battery", (_, _) => new(Finding.Unavailable, "not installed"));
        CheckStep fail = new(InspectionKind.Disk, "disk", (_, _) => throw new IOException("test drive missing"));
        await InspectionSequence.RunAsync([fail, battery, memory], log, default, i => { order.Add(i); return null; }, true);
        check(order.SequenceEqual(new[] { 0, 1, 2 }) && log[InspectionKind.Disk].State == Finding.Failed && log[InspectionKind.Battery].State == Finding.Unavailable && log[InspectionKind.Memory].State == Finding.Matched, "a failed check and a missing battery do not mask independent results");
        check(log.LastBatch.Contains("检查失败") && log.LastBatch.Contains("不可用") && !log.LastBatch.Contains("未执行"), "batch completion is not a blanket hardware pass");
        var previous = log[InspectionKind.Disk];
        bool diskTouched = false;
        using var stop = new CancellationTokenSource();
        var cancel = new CheckStep(InspectionKind.Battery, "stop", (_, _) => { stop.Cancel(); return new(Finding.Read, "late completion"); });
        var skipped = new CheckStep(InspectionKind.Disk, "must skip", (_, _) => { diskTouched = true; return new(Finding.Matched, "unexpected"); });
        await InspectionSequence.RunAsync([memory, cancel, skipped], log, stop.Token, null, true);
        check(!diskTouched && ReferenceEquals(previous, log[InspectionKind.Disk]) && log[InspectionKind.Battery].State == Finding.Canceled && log[InspectionKind.Memory].State == Finding.Matched, "stop preserves completed items, cancels the active one, and never starts the next");
        var text = new StringBuilder(); log.WriteTo(text);
        check(text.ToString().Contains("磁盘 · 未执行") && text.ToString().Contains("电池 · 已取消") && text.ToString().Contains("不属于本轮结果") && !text.ToString().Contains("late completion"), "export distinguishes prior results from canceled or unstarted checks");
        log.Clear(InspectionKind.Memory);
        check(log.LastBatch == null && log[InspectionKind.Disk] != null, "reset does not retain stale sequence status");
        var invalid = new CheckStep(InspectionKind.Audio, "no audio", (_, _) => throw new Exception("must never play audio"));
        bool refused = false;
        try { await InspectionSequence.RunAsync([invalid], log, default, null, true); }
        catch (ArgumentException) { refused = true; }
        check(refused && log[InspectionKind.Audio] == null, "manual and audio checks cannot be queued");
    }
}