using System.Text;

namespace WinTP;

internal enum InspectionKind { Display, Audio, Mouse, Touch, Memory, Disk, Battery }
internal enum Finding { Waiting, Confirmed, Suspect, Running, Matched, Read, Unavailable, Canceled, Failed }

internal sealed record InspectionRecord(Finding State, string Detail)
{
    internal DateTimeOffset Time { get; } = DateTimeOffset.Now;
    internal string Label => State switch
    {
        Finding.Waiting => "待确认", Finding.Confirmed => "人工正常", Finding.Suspect => "人工异常",
        Finding.Running => "进行中", Finding.Matched => "校验一致", Finding.Read => "已读取",
        Finding.Unavailable => "不可用", Finding.Canceled => "已取消", Finding.Failed => "检查失败",
        _ => "未测试"
    };
}

internal sealed class InspectionLog
{
    internal static readonly InspectionKind[] Kinds = Enum.GetValues<InspectionKind>();
    internal static string Title(InspectionKind kind) => kind switch
    {
        InspectionKind.Display => "屏幕", InspectionKind.Audio => "扬声器", InspectionKind.Mouse => "鼠标",
        InspectionKind.Touch => "触控", InspectionKind.Memory => "内存", InspectionKind.Disk => "磁盘",
        InspectionKind.Battery => "电池", _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    private readonly Dictionary<InspectionKind, InspectionRecord> _records = new();
    internal InspectionRecord this[InspectionKind kind] => _records.GetValueOrDefault(kind);
    internal int Count => _records.Count;
    internal void Record(InspectionKind kind, InspectionRecord entry) => _records[kind] = entry;
    private readonly Dictionary<InspectionKind, string> _notes = new();
    internal string Note(InspectionKind kind) => _notes.GetValueOrDefault(kind, "");
    internal bool HasNotes => _notes.Count > 0;
    internal void SetNote(InspectionKind kind, string note)
    {
        string value = note.Replace('\r', ' ').Replace('\n', ' ').Trim();
        if (value.Length == 0) _notes.Remove(kind);
        else _notes[kind] = value;
    }
    internal string LastBatch { get; set; }
    internal void Clear(InspectionKind kind)
    {
        _records.Remove(kind); _notes.Remove(kind);
        if (kind is InspectionKind.Memory or InspectionKind.Disk or InspectionKind.Battery) LastBatch = null;
    }

    internal void WriteTo(StringBuilder text)
    {
        if (LastBatch != null) text.AppendLine(LastBatch).AppendLine().AppendLine("各项最近记录");
        foreach (var kind in Kinds)
        {
            var r = this[kind];
            text.AppendLine($"{Title(kind)} · {r?.Label ?? "未测试"}");
            if (r != null) text.AppendLine($"{r.Time:yyyy-MM-dd HH:mm:ss zzz}  {r.Detail}");
            if (_notes.TryGetValue(kind, out var note)) text.AppendLine("备注：" + note);
            text.AppendLine();
        }
    }
}

internal sealed class MouseSample
{
    private static readonly string[] Names = { "左", "右", "中", "侧键 1", "侧键 2" };
    private readonly int[] _downs = new int[5], _ups = new int[5];
    private int _held;
    internal int Up { get; private set; }
    internal int Down { get; private set; }
    internal int Left { get; private set; }
    internal int Right { get; private set; }
    internal bool HasClick => _ups.Any(count => count > 0);
    internal int Held => _held;
    // Compare the two down timestamps only after both clicks have matching ups.
    // PointerPoint.Timestamp is in microseconds, not milliseconds or UI dispatch time.
    internal const int RapidMs = 50;
    private readonly ulong?[] _started = new ulong?[5], _lastClick = new ulong?[5];
    private readonly int[] _rapid = new int[5];
    internal int RapidCount => _rapid.Sum();
    internal ulong? ShortestUs { get; private set; }
    internal bool CanConfirm => HasClick && Held == 0 && _downs.SequenceEqual(_ups);
    internal bool Press(int index, ulong? timestampUs = null)
    {
        if ((uint)index >= 5 || (_held & 1 << index) != 0) return false;
        _held |= 1 << index;
        _downs[index]++;
        _started[index] = timestampUs;
        return true;
    }
    internal bool Release(int index)
    {
        if ((uint)index >= 5 || (_held & 1 << index) == 0) return false;
        _held &= ~(1 << index);
        _ups[index]++;
        if (_started[index] is ulong now && _lastClick[index] is ulong previous && now >= previous)
        {
            ulong gap = now - previous;
            ShortestUs = Math.Min(ShortestUs ?? gap, gap);
            if (gap <= RapidMs * 1000UL) _rapid[index]++;
        }
        _lastClick[index] = _started[index];
        _started[index] = null;
        return true;
    }
    internal void LostCapture()
    {
        _held = 0;
        Array.Clear(_started);
        Array.Clear(_lastClick);
    }
    internal void Wheel(int delta, bool horizontal)
    {
        if (horizontal) { if (delta > 0) Right += delta; else Left -= delta; }
        else { if (delta > 0) Up += delta; else Down -= delta; }
    }
    internal string Describe()
    {
        string text = "按下 / 松开：" + string.Join("　", Names.Select((name, i) => $"{name} {_downs[i]}/{_ups[i]}")) +
            $"\n滚轮累计增量：上 {Up}　下 {Down}　左 {Left}　右 {Right}";
        if (ShortestUs is ulong gap) text += $"\n同键最短间隔 {gap / 1000d:0.###} ms";
        if (RapidCount > 0)
        {
            var hits = Names.Select((n, i) => _rapid[i] > 0 ? $"{n} × {_rapid[i]}" : null).Where(s => s != null);
            text += $"\n建议复测：短间隔连击（≤ {RapidMs} ms）· " + string.Join("、", hits);
        }
        return text;
    }
}

internal sealed class TouchSample
{
    internal const int Columns = 8, Rows = 5, Cells = Columns * Rows;
    private readonly HashSet<uint> _ids = new();
    private readonly HashSet<int> _visited = new();
    internal int Active => _ids.Count;
    internal int Peak { get; private set; }
    internal int Coverage => _visited.Count;
    internal bool Visited(int cell) => _visited.Contains(cell);
    internal void Begin(uint id) { _ids.Add(id); Peak = Math.Max(Peak, Active); }
    internal void End(uint id) => _ids.Remove(id);
    internal void ReleaseAll() => _ids.Clear();
    internal int Visit(uint id, double x, double y)
    {
        if (!_ids.Contains(id) || !(x >= 0 && y >= 0 && x < 1 && y < 1)) return -1;
        int cell = (int)(y * Rows) * Columns + (int)(x * Columns);
        return _visited.Add(cell) ? cell : -1;
    }
    internal string Describe() => $"峰值 {Peak} 指 · 触达 {Coverage} / {Cells} 格";
}

internal static class InspectionSignals
{
    // Generate a single short test tone. No recorded audio and no changes to system volume.
    internal static byte[] StereoWave(bool left, int gainPercent)
    {
        if (gainPercent is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(gainPercent));
        const int rate = 48000, frames = rate * 7 / 10, ramp = rate / 50;
        using var data = new MemoryStream(44 + frames * 4);
        using var w = new BinaryWriter(data);
        w.Write("RIFF"u8); w.Write(36 + frames * 4); w.Write("WAVEfmt "u8);
        w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(rate); w.Write(rate * 4);
        w.Write((short)4); w.Write((short)16); w.Write("data"u8); w.Write(frames * 4);
        for (int i = 0; i < frames; i++)
        {
            double fade = Math.Min(1, Math.Min(i, frames - 1 - i) / (double)ramp);
            short value = (short)Math.Round(short.MaxValue * (gainPercent / 100d) * fade * Math.Sin(2 * Math.PI * 440 * i / rate));
            w.Write(left ? value : (short)0);
            w.Write(left ? (short)0 : value);
        }
        return data.ToArray();
    }

    internal static string CapacityRatio(int? full, int? design) => full is > 0 && design is > 0
        ? $"{100d * full.Value / design.Value:F1}%" : "未知";
}
