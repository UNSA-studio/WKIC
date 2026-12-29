namespace WinTP;

// Snapshot taken at Start. Absence of a size means that the corresponding test
// was not selected. Merely choosing a directory never authorizes a disk write.
internal readonly record struct CheckSelection(int? MemoryMiB, bool Battery, int? DiskMiB, string Folder)
{
    public int Count => (MemoryMiB.HasValue ? 1 : 0) + (DiskMiB.HasValue ? 1 : 0) + (Battery ? 1 : 0);
    public string BlockedReason
    {
        get
        {
            if (Count == 0) return "请至少勾选一项。";
            if (MemoryMiB is < 1 or > 256 || DiskMiB is < 1 or > 256) return "样本大小超出允许范围。";
            if (DiskMiB.HasValue && (string.IsNullOrWhiteSpace(Folder) || !Path.IsPathFullyQualified(Folder)))
                return "已勾选磁盘，请先选择本地文件夹。";
            return null;
        }
    }
}

internal sealed record CheckStep(InspectionKind Kind, string Start,
    Func<CancellationToken, IProgress<CheckProgress>, InspectionRecord> Execute);

// A single owner (the UI context) commits results. Only the check itself runs
// on a worker. Never replace a previous measurement for an unstarted check.
internal static class InspectionSequence
{
    internal static async Task RunAsync(IReadOnlyList<CheckStep> steps, InspectionLog log,
        CancellationToken token, Func<int, IProgress<CheckProgress>> onStart, bool batch)
    {
        if (steps.Count == 0 || (!batch && steps.Count != 1) ||
            steps.Select(step => step.Kind).Distinct().Count() != steps.Count ||
            (batch && steps.Any(s => s.Kind is not (InspectionKind.Memory or InspectionKind.Disk or InspectionKind.Battery))))
            throw new ArgumentException("无效的检查组合。", nameof(steps));

        var started = DateTimeOffset.Now;
        var states = new string[steps.Count];
        for (int i = 0; i < steps.Count && !token.IsCancellationRequested; i++)
        {
            var step = steps[i];
            log.Record(step.Kind, new(Finding.Running, step.Start));
            var progress = onStart?.Invoke(i);
            InspectionRecord result;
            try
            {
                result = await Task.Run(() => step.Execute(token, progress), token);
                token.ThrowIfCancellationRequested();
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                result = new(Finding.Canceled, "本次未完成，不计为通过。");
            }
            catch (Exception ex)
            {
                // One unavailable or failed component must not suppress independent checks.
                result = new(Finding.Failed, ex.Message);
            }
            log.Record(step.Kind, result);
            states[i] = result.Label;
        }
        if (!batch) return;
        var lines = steps.Select((step, i) => $"{InspectionLog.Title(step.Kind)} · {states[i] ?? "未执行"}");
        log.LastBatch = $"连续检查 · {started:yyyy-MM-dd HH:mm:ss} · {(token.IsCancellationRequested ? "已停止" : "已结束")}\n" +
            string.Join("　", lines);
        if (states.Contains(null)) log.LastBatch += "\n未执行项保留原单项记录，不属于本轮结果。";
    }
}
