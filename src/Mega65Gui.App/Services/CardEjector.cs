using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Mega65Gui.App.Services;

/// <summary>
/// Safely ejects an SD card in a PC card reader: flushes, locks and dismounts the volume, then
/// asks the reader to eject the media (the same steps as Windows' "Eject" for removable drives).
/// </summary>
public static class CardEjector
{
    private const uint GenericRead = 0x80000000, GenericWrite = 0x40000000, ShareReadWrite = 3, OpenExisting = 3;
    private const uint FsctlLockVolume = 0x00090018, FsctlDismountVolume = 0x00090020;
    private const uint IoctlStorageMediaRemoval = 0x002D4804, IoctlStorageEjectMedia = 0x002D4808;

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr security, uint creation, uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DeviceIoControl(SafeFileHandle device, uint code, byte[]? inBuffer, int inSize, IntPtr outBuffer, int outSize, out int returned, IntPtr overlapped);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool FlushFileBuffers(SafeFileHandle handle);

    public static bool IsCardReader(DriveInfo drive)
    {
        if (OperatingSystem.IsWindows()) return drive.DriveType == DriveType.Removable;
        return OperatingSystem.IsMacOS() ? drive.Name.StartsWith("/Volumes/", StringComparison.Ordinal)
            : drive.Name.StartsWith("/run/media/", StringComparison.Ordinal) || drive.Name.StartsWith("/media/", StringComparison.Ordinal);
    }

    public static string EjectCard(string path)
    {
        if (RemovableDriveOf(path) is not { } drive) return "Choose the SD card's removable drive first.";
        try
        {
            Eject(drive);
            return $"The SD card in {drive} has been ejected. You can take it out of the card reader.";
        }
        catch (Exception e) when (e is IOException or Win32Exception) { return e.Message; }
    }

    /// <summary>Drive letter or desktop mount point containing this path.</summary>
    public static string? RemovableDriveOf(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        try
        {
            if (!OperatingSystem.IsWindows())
            {
                var full = Path.GetFullPath(path);
                return DriveInfo.GetDrives().Where(IsCardReader).Select(d => d.Name)
                    .Where(m => full == m || full.StartsWith(m + "/", StringComparison.Ordinal))
                    .MaxBy(m => m.Length);
            }
            var root = Path.GetPathRoot(Path.GetFullPath(path));
            if (root is null || root.Length < 2 || root[1] != ':') return null;
            var drive = new DriveInfo(root);
            return drive.DriveType == DriveType.Removable ? root[..2].ToUpperInvariant() : null;
        }
        catch (Exception e) when (e is ArgumentException or IOException) { return null; }
    }

    /// <summary>Ejects the card. Throws with a plain explanation when a program still has files open on it.</summary>
    public static void Eject(string drive)
    {
        if (!OperatingSystem.IsWindows())
        {
            if (RemovableDriveOf(drive) != drive) throw new IOException("The card is no longer mounted.");
            var mac = OperatingSystem.IsMacOS();
            var info = new ProcessStartInfo(mac ? "/usr/sbin/diskutil" : "gio") { UseShellExecute = false };
            if (mac) info.ArgumentList.Add("unmount");
            else
            {
                info.ArgumentList.Add("mount");
                info.ArgumentList.Add("-u");
            }
            info.ArgumentList.Add(drive);
            using var process = Process.Start(info) ?? throw new IOException("Unable to start the unmount utility.");
            if (!process.WaitForExit(10000) || process.ExitCode != 0)
                throw new IOException($"Could not confirm unmount of {drive}. Check your file manager before removing the card.");
            return;
        }
        using var h = CreateFile(@"\\.\" + drive, GenericRead | GenericWrite, ShareReadWrite, IntPtr.Zero, OpenExisting, 0, IntPtr.Zero);
        if (h.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error(), $"Could not open {drive}.");
        FlushFileBuffers(h);
        var locked = false;
        for (var i = 0; i < 10 && !locked; i++)
        {
            locked = DeviceIoControl(h, FsctlLockVolume, null, 0, IntPtr.Zero, 0, out _, IntPtr.Zero);
            if (!locked) Thread.Sleep(300);
        }
        if (!locked)
            throw new IOException($"{drive} is still in use. Close any windows or programs using the card (including Explorer windows) and try again.");
        if (!DeviceIoControl(h, FsctlDismountVolume, null, 0, IntPtr.Zero, 0, out _, IntPtr.Zero))
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"Could not dismount {drive}.");
        DeviceIoControl(h, IoctlStorageMediaRemoval, [0], 1, IntPtr.Zero, 0, out _, IntPtr.Zero);
        if (!DeviceIoControl(h, IoctlStorageEjectMedia, null, 0, IntPtr.Zero, 0, out _, IntPtr.Zero))
            throw new Win32Exception(Marshal.GetLastWin32Error(), $"Could not eject {drive}.");
    }
}
