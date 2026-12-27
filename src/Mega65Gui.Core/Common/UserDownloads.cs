using System.Runtime.InteropServices;

namespace Mega65Gui.Core.Common;

/// <summary>The user's download destination, independent of the application's package cache.</summary>
public static class UserDownloads
{
    private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".d81", ".d64", ".d71", ".d80", ".d82", ".dnp", ".g64", ".g71", ".t64", ".tap", ".crt",
        ".prg", ".p00", ".seq", ".reu", ".sid", ".mod", ".m65", ".c65", ".cor", ".bit", ".mcs",
        ".rom", ".bin", ".hic", ".rdf", ".bdf", ".cfg", ".tcr", ".chr", ".bas", ".lst", ".asm"
    };

    public static bool IsRelated(string fileName) => Extensions.Contains(Path.GetExtension(fileName));

    public static string DefaultFolder()
    {
        if (OperatingSystem.IsWindows())
        {
            var id = new Guid("374DE290-123F-4565-9164-39C4925E467B"); // FOLDERID_Downloads
            var result = SHGetKnownFolderPath(in id, 0x4000, IntPtr.Zero, out var path);
            try
            {
                if (result == 0 && Marshal.PtrToStringUni(path) is { Length: > 0 } downloads) return downloads;
            }
            finally { Marshal.FreeCoTaskMem(path); }
        }
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (OperatingSystem.IsLinux())
        {
            var config = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            if (string.IsNullOrEmpty(config) || !Path.IsPathFullyQualified(config)) config = Path.Combine(home, ".config");
            try
            {
                var file = Path.Combine(config, "user-dirs.dirs");
                if (File.Exists(file) && XdgDownloadPath(File.ReadLines(file), home) is { } folder) return folder;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        return Path.Combine(home, "Downloads");
    }

    internal static string? XdgDownloadPath(IEnumerable<string> lines, string home)
    {
        foreach (var line in lines)
        {
            var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
            if (parts.Length != 2 || parts[0] != "XDG_DOWNLOAD_DIR") continue;
            var value = parts[1].Trim('"');
            if (value.StartsWith("$HOME/", StringComparison.Ordinal)) value = home + value[5..];
            if (Path.IsPathFullyQualified(value)) return Path.TrimEndingDirectorySeparator(value);
        }
        return null;
    }

    [DllImport("shell32.dll", ExactSpelling = true)]
    private static extern int SHGetKnownFolderPath(in Guid id, uint flags, IntPtr token, out IntPtr path);
}
