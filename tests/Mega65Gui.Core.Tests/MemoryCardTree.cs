using Mega65Gui.Core.Cores;
using Mega65Gui.Core.Sd;

namespace Mega65Gui.Core.Tests;

/// <summary>The card inside the MEGA65 as folders and files in memory; entries have 8.3 names in capitals.</summary>
internal sealed class MemoryCardTree(bool corrupt = false) : ICardTree
{
    public Dictionary<string, byte[]> Files { get; } = new(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> Dirs { get; } = new(StringComparer.OrdinalIgnoreCase) { "" };
    public List<string> Made { get; } = [];
    public List<string> Uploaded { get; } = [];
    public string Description => "card";

    private static string Short(string name) => name.ToUpperInvariant().Replace(' ', '_');

    public Task<IReadOnlyList<RemoteEntry>?> ListAsync(string dir, CancellationToken ct)
    {
        // Folders may be named by their short or long name, as mega65_ftp's cd accepts.
        var real = Dirs.FirstOrDefault(d => string.Equals(Short(d), Short(dir), StringComparison.Ordinal));
        if (real is null) return Task.FromResult<IReadOnlyList<RemoteEntry>?>(null);
        string Child(string p) => p[(real.Length == 0 ? 0 : real.Length + 1)..];
        bool In(string p) => p.Length > 0 && (real.Length == 0 ? !p.Contains('/') : p.StartsWith(real + "/", StringComparison.OrdinalIgnoreCase) && !Child(p).Contains('/'));
        IReadOnlyList<RemoteEntry> list = Dirs.Where(In).Select(d => new RemoteEntry(Short(Child(d)), Child(d), 0, true))
            .Concat(Files.Where(f => In(f.Key)).Select(f => new RemoteEntry(Short(Child(f.Key)), Child(f.Key), f.Value.Length, false))).ToList();
        return Task.FromResult<IReadOnlyList<RemoteEntry>?>(list);
    }

    public Task MakeDirectoryAsync(string parent, string name, CancellationToken ct)
    {
        // As FtpCardTree: the parent folder has to be there.
        if (!Dirs.Contains(parent)) throw new IOException($"The folder /{parent} is not on the card.");
        var path = parent.Length == 0 ? name : parent + "/" + name;
        Dirs.Add(path);
        Made.Add(path);
        return Task.CompletedTask;
    }

    public Task UploadAsync(string localPath, string dir, string name, CancellationToken ct)
    {
        var path = (dir.Length == 0 ? "" : dir + "/") + name;
        Files[path] = File.ReadAllBytes(localPath);
        Uploaded.Add(path);
        return Task.CompletedTask;
    }

    public Task DownloadAsync(string dir, RemoteEntry entry, string localPath, CancellationToken ct)
    {
        var real = Dirs.First(d => string.Equals(Short(d), Short(dir), StringComparison.Ordinal));
        var bytes = Files[(real.Length == 0 ? "" : real + "/") + entry.Name].ToArray();
        if (corrupt && bytes.Length > 0) bytes[0] ^= 1;
        File.WriteAllBytes(localPath, bytes);
        return Task.CompletedTask;
    }
}
