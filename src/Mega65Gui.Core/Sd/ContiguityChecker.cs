using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Mega65Gui.Core.Sd;

public interface IContiguityChecker
{
    /// <summary>Number of contiguous runs on the volume, or null if the mapping is incomplete.</summary>
    int? CountFragments(string path);
}

public readonly record struct FileLayout(int? Fragments)
{
    public static FileLayout Check(IContiguityChecker checker, string path)
    {
        try { return new(checker.CountFragments(path)); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            // A layout query can fail even after the copy and content verification succeeded.
            return new(null);
        }
    }

    public override string ToString() => Fragments switch
    {
        1 => "Verified contiguous.",
        > 1 => $"Fragmented ({Fragments} runs). The MEGA65 may not mount this image.",
        _ => "Could not verify the layout. With the card in the MEGA65, use SD Card Browser → Info."
    };
}

public sealed class ContiguityChecker : IContiguityChecker
{
    public int? CountFragments(string path)
    {
        using var file = File.OpenHandle(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        long length = RandomAccess.GetLength(file);
        if (length == 0) return null;
        if (OperatingSystem.IsWindows()) return Windows(file);
        if (OperatingSystem.IsLinux()) return Linux(file, length);
        if (OperatingSystem.IsMacOS()) return Mac(file, length);
        return null;
    }

    // Each API reports runs in its own units. Adjacent runs can cross a response boundary.
    internal struct Runs
    {
        public long Position { get; private set; }
        public int Count { get; private set; }
        private long _physicalEnd;

        public bool Add(long logical, long physical, long length)
        {
            if (logical != Position || physical < 0 || length <= 0 ||
                length > long.MaxValue - logical || length > long.MaxValue - physical) return false;
            if (Count == 0 || physical != _physicalEnd) Count++;
            Position += length;
            _physicalEnd = physical + length;
            return true;
        }
    }

    private static int? Windows(SafeFileHandle file)
    {
        const uint getRetrievalPointers = 0x00090073;
        const int moreData = 234;
        byte[] buffer = new byte[64 * 1024];
        Runs runs = default;
        while (true)
        {
            long start = runs.Position;
            bool ok = DeviceIoControl(file, getRetrievalPointers, ref start, sizeof(long),
                buffer, buffer.Length, out int bytes, IntPtr.Zero);
            if (!ok && Marshal.GetLastPInvokeError() != moreData) return null;
            int count = BitConverter.ToInt32(buffer);
            if (bytes < 16 || count <= 0 || count > (bytes - 16) / 16 || BitConverter.ToInt64(buffer, 8) != start)
                return null;
            for (int i = 0; i < count; i++)
            {
                long next = BitConverter.ToInt64(buffer, 16 + i * 16);
                long cluster = BitConverter.ToInt64(buffer, 24 + i * 16);
                if (!runs.Add(runs.Position, cluster, next - runs.Position)) return null;
            }
            if (ok) return runs.Count;
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeviceIoControl(SafeFileHandle file, uint code, ref long input, int inputSize,
        [Out] byte[] output, int outputSize, out int returned, IntPtr overlapped);

    private static int? Linux(SafeFileHandle file, long length)
    {
        // linux/fiemap.h: 32-byte header followed by 56-byte fiemap_extent records.
        const uint fiemap = 0xc020660b, sync = 1, last = 1, merged = 0x1000, shared = 0x2000;
        const int capacity = 128, enotty = 25, eopnotsupp = 95;
        byte[] buffer = new byte[32 + capacity * 56];
        Runs runs = default;
        while (runs.Position < length)
        {
            Array.Clear(buffer, 0, 32);
            BitConverter.TryWriteBytes(buffer, runs.Position);
            BitConverter.TryWriteBytes(buffer.AsSpan(8), length - runs.Position);
            BitConverter.TryWriteBytes(buffer.AsSpan(16), sync);
            BitConverter.TryWriteBytes(buffer.AsSpan(24), capacity);
            if (Ioctl(file, fiemap, buffer) != 0)
                return runs.Position == 0 && Marshal.GetLastPInvokeError() is enotty or eopnotsupp
                    ? LinuxBlocks(file, length) : null;

            int count = BitConverter.ToInt32(buffer, 20);
            if (count is <= 0 or > capacity) return null;
            for (int i = 0; i < count; i++)
            {
                int offset = 32 + i * 56;
                uint flags = BitConverter.ToUInt32(buffer, offset + 40);
                if ((flags & ~(last | merged | shared)) != 0 ||
                    !runs.Add(BitConverter.ToInt64(buffer, offset), BitConverter.ToInt64(buffer, offset + 8),
                        BitConverter.ToInt64(buffer, offset + 16))) return null;
                if ((flags & last) != 0 && runs.Position < length) return null;
            }
        }
        return runs.Count;
    }

    // FAT exposes bmap on Linux. The kernel may deny this query to ordinary users.
    private static int? LinuxBlocks(SafeFileHandle file, long length)
    {
        const uint fibmap = 1, getBlockSize = 2;
        int size = 0;
        if (Ioctl(file, getBlockSize, ref size) != 0 || size <= 0) return null;
        Runs runs = default;
        for (long block = 0; block <= (length - 1) / size; block++)
        {
            if (block > int.MaxValue) return null;
            int index = (int)block;
            if (Ioctl(file, fibmap, ref index) != 0 || index <= 0 || !runs.Add(block, index, 1)) return null;
        }
        return runs.Count;
    }

    [DllImport("libc", EntryPoint = "ioctl", SetLastError = true)]
    private static extern int Ioctl(SafeFileHandle file, nuint request, [In, Out] byte[] buffer);

    [DllImport("libc", EntryPoint = "ioctl")]
    private static extern int Ioctl(SafeFileHandle file, nuint request, ref int block);

    private static int? Mac(SafeFileHandle file, long length)
    {
        const int logToPhysicalExt = 65;
        Runs runs = default;
        while (runs.Position < length)
        {
            var map = new Log2Phys { Offset = runs.Position, Length = length - runs.Position };
            // Darwin arm64 passes the variadic argument on the stack, after x0..x7.
            int error = RuntimeInformation.ProcessArchitecture == Architecture.Arm64
                ? FcntlArm64(file, logToPhysicalExt, 0, 0, 0, 0, 0, 0, ref map)
                : Fcntl(file, logToPhysicalExt, ref map);
            if (error != 0 || !runs.Add(runs.Position, map.Offset, map.Length)) return null;
        }
        return runs.Count;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct Log2Phys
    {
        public uint Flags;
        public long Length;
        public long Offset;
    }

    [DllImport("libc", EntryPoint = "fcntl")]
    private static extern int Fcntl(SafeFileHandle file, int command, ref Log2Phys map);

    [DllImport("libc", EntryPoint = "fcntl")]
    private static extern int FcntlArm64(SafeFileHandle file, int command, nint x2, nint x3, nint x4,
        nint x5, nint x6, nint x7, ref Log2Phys map);
}
