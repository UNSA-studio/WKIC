using WinTP;
using System.Text;

internal static class InspectionTests
{
    private sealed class ProgressSink(Action<CheckProgress> act) : IProgress<CheckProgress>
    {
        public void Report(CheckProgress item) => act(item);
    }

    private static bool Throws<T>(Action action) where T : Exception
    {
        try { action(); return false; } catch (T) { return true; }
    }

    public static void Run(Action<bool, string> check)
    {
        var mouse = new MouseSample();
        check(!mouse.Release(0) && !mouse.HasClick, "a stray mouse-up cannot create a click");
        check(mouse.Press(0) && !mouse.Press(0) && mouse.Press(4) && mouse.Held == 17, "mouse chord and duplicate press");
        mouse.LostCapture();
        check(!mouse.Release(4) && !mouse.HasClick && mouse.Held == 0, "capture loss is not a physical release");
        check(Enumerable.Range(0, 5).All(i => mouse.Press(i) && mouse.Release(i)) && mouse.HasClick, "five independent mouse button pairs");
        mouse.Wheel(15, false); mouse.Wheel(-30, false); mouse.Wheel(120, true); mouse.Wheel(-15, true);
        check((mouse.Up, mouse.Down, mouse.Right, mouse.Left) == (15,30,120,15), "retain small wheel deltas and both axes");
        var touch = new TouchSample();
        touch.Begin(2); touch.Begin(2); touch.Begin(4);
        check(touch.Active == 2 && touch.Peak == 2, "distinct concurrent contacts");
        check(touch.Visit(2, 0, 0) == 0 && touch.Visit(4, 0, 0) == -1 && touch.Visit(2, .999, .999) == 39, "unique coverage including both corners");
        touch.End(2);
        check(touch.Visit(2, .5, .5) < 0 && touch.Visit(4, 1, .5) < 0 && touch.Visit(4, double.NaN, 0) < 0 && touch.Coverage == 2, "ignore lifted or out-of-pad contacts");
        touch.ReleaseAll();
        check(touch.Active == 0 && touch.Peak == 2 && touch.Visited(39), "touch capture loss preserves evidence");
        foreach (bool left in new[] { true, false })
        {
            byte[] wav = InspectionSignals.StereoWave(left, 6);
            check(wav.AsSpan(0, 4).SequenceEqual("RIFF"u8) && BitConverter.ToInt32(wav, 40) == wav.Length - 44 && BitConverter.ToInt16(wav, 22) == 2 && BitConverter.ToInt32(wav, 24) == 48000, "valid PCM stereo header");
            int peak = 0, other = 0;
            for (int i = 44; i < wav.Length; i += 4)
            {
                peak = Math.Max(peak, Math.Abs(BitConverter.ToInt16(wav, i + (left ? 0 : 2))));
                other |= BitConverter.ToUInt16(wav, i + (left ? 2 : 0));
            }
            check(peak is > 1900 and <= 1967 && other == 0 && BitConverter.ToInt32(wav, 44) == 0 && BitConverter.ToInt32(wav, wav.Length - 4) == 0, "silent opposite channel, limited level and fade endpoints");
        }
        check(Throws<ArgumentOutOfRangeException>(() => InspectionSignals.StereoWave(true, 13)), "reject excessive test tone levels");
        check(InspectionSignals.CapacityRatio(500, 0) == "未知" && InspectionSignals.CapacityRatio(null, 50) == "未知" && InspectionSignals.CapacityRatio(0, 50) == "未知", "never infer zero battery health from unavailable capacity");
        check(InspectionSignals.CapacityRatio(101, 100).StartsWith("101"), "preserve reported ratios above design rather than inventing limits");
        var log = new InspectionLog();
        log.Record(InspectionKind.Memory, new(Finding.Canceled, "stopped"));
        log.Record(InspectionKind.Display, new(Finding.Waiting, "viewed"));
        var text = new StringBuilder(); log.WriteTo(text);
        check(log.Count == 2 && text.ToString().Contains("内存 · 已取消") && text.ToString().Contains("屏幕 · 待确认") && text.ToString().Contains("电池 · 未测试") && !text.ToString().Contains("正常"), "report distinguishes untested, canceled and human confirmation");
        log.SetNote(InspectionKind.Display, "  top\r\nright  ");
        text.Clear(); log.WriteTo(text);
        check(text.ToString().Contains("备注：top  right") && log.Note(InspectionKind.Memory) == "", "preserve notes per tool without extra report lines");
        log.Clear(InspectionKind.Display);
        check(!log.HasNotes && log.Note(InspectionKind.Display) == "", "reset clears notes");
        check(log.Count == 1 && log[InspectionKind.Display] == null, "reset one tool without losing other records");

        var steps = new List<int>();
        BufferChecks.CheckMemory(2, default, new ProgressSink(p => steps.Add(p.Percent)));
        check(steps.Last() == 100 && steps.SequenceEqual(steps.OrderBy(x => x)), "four memory patterns complete in order");
        BufferChecks.VerifyWords(new uint[]{ 23,24 }, 2, 23);
        check(Throws<InvalidDataException>(() => BufferChecks.VerifyWords(new uint[]{23,25}, 2, 23)), "detect a changed word at a nonzero offset");
        check(Throws<ArgumentOutOfRangeException>(() => BufferChecks.CheckMemory(257, default, null)), "bound allocation before work");
        using var canceled = new CancellationTokenSource();
        check(Throws<OperationCanceledException>(() => BufferChecks.CheckMemory(2, canceled.Token, new ProgressSink(_ => canceled.Cancel()))), "stop memory test during a pass");
        string folder = Path.Combine(AppContext.BaseDirectory, "test volume " + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        string original = Path.Combine(folder, "WinTP-existing.tmp");
        File.WriteAllText(original, "untouched");
        try
        {
            steps.Clear();
            var result = BufferChecks.CheckFile(folder, 2, default, new ProgressSink(p => steps.Add(p.Percent)));
            check(result.MiB == 2 && result.ReadRate > 0 && result.WriteRate > 0 && steps.Last() == 100 && Directory.GetFiles(folder).Length == 1, "real temporary file write, flush, read, compare and cleanup");
            foreach (int threshold in new[] { 25, 75 })
            {
                using var stop = new CancellationTokenSource();
                var sink = new ProgressSink(p => { if (p.Percent >= threshold) stop.Cancel(); });
                check(Throws<OperationCanceledException>(() => BufferChecks.CheckFile(folder, 2, stop.Token, sink)) && Directory.GetFiles(folder).Length == 1, "cancel file check and clean up during write/read");
            }
            check(Throws<IOException>(() => BufferChecks.CheckFile(folder, 1, default, new ProgressSink(_ => throw new IOException()))) && Directory.GetFiles(folder).Length == 1, "unexpected I/O failures also close the temporary handle");
            check(Throws<DirectoryNotFoundException>(() => BufferChecks.CheckFile(original, 1, default, null)) && File.ReadAllText(original) == "untouched", "never overwrite or remove pre-existing user files");
        }
        finally { File.Delete(original); Directory.Delete(folder); }
    }
}
