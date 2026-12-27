using Mega65Gui.Core.Device;
using Mega65Gui.Core.Sd;

namespace Mega65Gui.Core.Cores;

/// <summary>MEGAFLASH looks for .COR files in the card root and its CORE directory.</summary>
public static class CardCoreFiles
{
    private static bool IsCore(string name) => name.EndsWith(".cor", StringComparison.OrdinalIgnoreCase);

    public static IEnumerable<(string CardPath, FileInfo File)> Local(string root)
    {
        var card = new DirectoryInfo(root);
        var folders = card.EnumerateDirectories()
            .Where(d => d.Name.Equals("CORE", StringComparison.OrdinalIgnoreCase) &&
                        !d.Attributes.HasFlag(FileAttributes.ReparsePoint));
        foreach (var folder in folders.Prepend(card))
        {
            foreach (var file in folder.EnumerateFiles().Where(f => IsCore(f.Name))
                         .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase))
                yield return (folder == card ? "/" + file.Name : $"/{folder.Name}/{file.Name}", file);
        }
    }

    public static async Task<IReadOnlyList<(string CardPath, RemoteEntry File)>> RemoteAsync(
        FtpSession session, CancellationToken ct)
    {
        var rows = new List<(string, RemoteEntry)>();
        void AddFiles(string prefix, IReadOnlyList<RemoteEntry> listing)
        {
            foreach (var file in listing.Where(e => !e.IsDirectory && IsCore(e.Name))
                         .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase))
                rows.Add((prefix + file.Name, file));
        }

        var root = await Mega65FtpCard.ReadDirectoryAsync(session, ct);
        AddFiles("/", root);
        var folder = root.FirstOrDefault(e => e.IsDirectory && e.Matches("CORE"));
        if (folder != null)
        {
            var cd = await session.ChangeDirectoryAsync(folder.ShortName, ct);
            var current = cd.CurrentDirectory.Trim('/');
            if (cd.Failed || current.Length == 0 || !folder.Matches(current))
                throw new IOException("Could not enter /CORE. " + string.Join(" ", cd.Errors));
            AddFiles($"/{folder.Name}/", await Mega65FtpCard.ReadDirectoryAsync(session, ct));
        }
        return rows;
    }
}
