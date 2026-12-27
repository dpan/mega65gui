using System.Diagnostics;

namespace Mega65Gui.App.Services;

internal static class FileBrowser
{
    public static void Open(string folder) => Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true });

    public static void Reveal(string file)
    {
        if (OperatingSystem.IsWindows())
            Process.Start(new ProcessStartInfo("explorer.exe") { ArgumentList = { "/select,", file } });
        else if (OperatingSystem.IsMacOS())
            Process.Start(new ProcessStartInfo("open") { ArgumentList = { "-R", file } });
        else Open(Path.GetDirectoryName(file)!);
    }
}
