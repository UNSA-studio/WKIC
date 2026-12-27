using System.Diagnostics;

namespace WinTP;

internal readonly record struct CheckProgress(string Phase, int Percent);
internal readonly record struct FileRates(int MiB, double WriteRate, double ReadRate);

// Limited, user-initiated checks, not a physical-address RAM test or raw disk I/O.
internal static class BufferChecks
{
    internal const int MiB = 1024 * 1024;
    internal const int ReserveMiB = 128;
    private const int Words = MiB / sizeof(uint);
    private const int Passes = 4;

    private static void CheckSize(int size)
    {
        if (size is < 1 or > 256) throw new ArgumentOutOfRangeException(nameof(size));
    }

    private static uint Pattern(int pass, int index) => pass switch
    {
        0 => 0x55555555u,
        1 => 0xAAAAAAAAu,
        2 => (uint)index,
        3 => ~(uint)index,
        _ => throw new ArgumentOutOfRangeException(nameof(pass))
    };

    internal static void VerifyWords(ReadOnlySpan<uint> words, int pass, int offset)
    {
        for (int i = 0; i < words.Length; i++)
        {
            uint expected = Pattern(pass, offset + i);
            if (words[i] != expected)
                throw new InvalidDataException($"第 {pass + 1} 轮不一致 · 缓冲区偏移 0x{(offset + i) * sizeof(uint):X}，预期 {expected:X8}，读到 {words[i]:X8}");
        }
    }

    // Fill the entire allocation before reading any block back. Checking one word
    // immediately after writing it would miss aliasing between different offsets.
    internal static void CheckMemory(int size, CancellationToken token, IProgress<CheckProgress> progress)
    {
        CheckSize(size);
        token.ThrowIfCancellationRequested();
        var data = GC.AllocateUninitializedArray<uint>(size * Words);
        for (int pass = 0; pass < Passes; pass++)
        {
            for (int mode = 0; mode < 2; mode++)
            {
                string phase = $"第 {pass + 1} / {Passes} 轮 · {(mode == 0 ? "写入" : "核对")}";
                for (int block = 0; block < size; block++)
                {
                    token.ThrowIfCancellationRequested();
                    int offset = block * Words;
                    var span = data.AsSpan(offset, Words);
                    if (mode == 0)
                        for (int i = 0; i < span.Length; i++) span[i] = Pattern(pass, offset + i);
                    else VerifyWords(span, pass, offset);
                    int done = (pass * 2 + mode) * size + block + 1;
                    Report(progress, phase, done, Passes * 2 * size);
                }
            }
        }
        token.ThrowIfCancellationRequested();
    }

    private static void Report(IProgress<CheckProgress> progress, string phase, int done, int total)
    {
        int percent = done * 100 / total;
        if (done == 1 || percent != (done - 1) * 100 / total)
            progress?.Report(new(phase, percent));
    }

    internal static FileRates CheckFile(string folder, int size, CancellationToken token, IProgress<CheckProgress> progress)
    {
        CheckSize(size);
        token.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(folder) || !Path.IsPathFullyQualified(folder) || !Directory.Exists(folder))
            throw new DirectoryNotFoundException("请选择存在的本地文件夹。");
        string path = Path.Combine(folder, $"WinTP-{Guid.NewGuid():N}.tmp");
        var expected = new byte[MiB];
        var actual = new byte[MiB];
        var write = new Stopwatch();
        var read = new Stopwatch();
        // Never open an existing file, never delete by user-supplied name. Windows
        // closes the handle and removes the temporary file even on process exit.
        using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None,
            1, FileOptions.SequentialScan | FileOptions.DeleteOnClose))
        {
            var pattern = new Random(7031);
            for (int i = 0; i < size; i++)
            {
                token.ThrowIfCancellationRequested();
                pattern.NextBytes(expected);
                write.Start();
                file.Write(expected);
                write.Stop();
                Report(progress, "顺序写入", i + 1, size * 2);
            }
            token.ThrowIfCancellationRequested();
            write.Start();
            file.Flush(flushToDisk: true);
            write.Stop();
            file.Position = 0;
            pattern = new Random(7031);
            for (int i = 0; i < size; i++)
            {
                token.ThrowIfCancellationRequested();
                pattern.NextBytes(expected);
                read.Start();
                file.ReadExactly(actual);
                read.Stop();
                if (!actual.AsSpan().SequenceEqual(expected))
                    throw new InvalidDataException($"临时文件第 {i + 1} MiB 回读不一致。");
                Report(progress, "顺序回读与比对", size + i + 1, size * 2);
            }
            token.ThrowIfCancellationRequested();
        }
        if (write.ElapsedTicks <= 0 || read.ElapsedTicks <= 0) throw new IOException("计时精度不足，请增大样本后复测。");
        return new(size, size / write.Elapsed.TotalSeconds, size / read.Elapsed.TotalSeconds);
    }
}
