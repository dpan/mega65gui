using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Mega65Gui.Core.Common;

namespace Mega65Gui.Core.Filehost;

/// <summary>Sidecar written next to every cached download. The Filehost publishes no checksums, so we record our own.</summary>
public sealed record DownloadManifest(string FileId, string VersionId, string FileName, long Size, string Sha256,
    string SourceUrl, string? ETag, DateTimeOffset DownloadedAt);

public sealed record DownloadProgress(long Received, long? Total)
{
    public double Percent => Total is > 0 ? 100.0 * Received / Total.Value : 0;
}

public sealed class DownloadManager(HttpClient http, AppPaths paths)
{
    public string FolderFor(string versionId) => Path.Combine(paths.Downloads, versionId);

    public DownloadManifest? TryGetCached(string versionId)
    {
        var manifest = Path.Combine(FolderFor(versionId), "manifest.json");
        if (!File.Exists(manifest)) return null;
        var m = JsonSerializer.Deserialize<DownloadManifest>(File.ReadAllText(manifest));
        if (m is null) return null;
        var file = new FileInfo(Path.Combine(FolderFor(versionId), m.FileName));
        return file.Exists && file.Length == m.Size ? m : null;
    }

    public string PathOf(DownloadManifest m) => Path.Combine(FolderFor(m.VersionId), m.FileName);

    /// <summary>Downloads a version into the cache, resuming a partial file and verifying size and SHA-256.</summary>
    public async Task<DownloadManifest> DownloadAsync(FilehostVersionRow version, IProgress<DownloadProgress>? progress = null,
        CancellationToken ct = default)
    {
        if (TryGetCached(version.VersionId) is { } cached && await VerifyAsync(cached, ct)) return cached;

        var dir = FolderFor(version.VersionId);
        Directory.CreateDirectory(dir);
        var final = Path.Combine(dir, SanitiseFileName(version.FileName));
        var manifest = await TransferAsync(version, final, final + ".part", true, true, progress, ct);
        await File.WriteAllTextAsync(Path.Combine(dir, "manifest.json"), JsonSerializer.Serialize(manifest), ct);
        return manifest;
    }

    /// <summary>Manual Filehost downloads go straight to the user's folder, without cache sidecars.</summary>
    public async Task<DownloadManifest> DownloadToFolderAsync(FilehostVersionRow version, string directory,
        bool overwrite, IProgress<DownloadProgress>? progress = null, CancellationToken ct = default)
    {
        Directory.CreateDirectory(directory);
        var final = Path.Combine(directory, SanitiseFileName(version.FileName));
        if (!overwrite && File.Exists(final)) throw new IOException($"File already exists: {final}");
        var part = Path.Combine(directory, $".mega65-{Guid.NewGuid():N}.part");
        try
        {
            return await TransferAsync(version, final, part, overwrite, false, progress, ct);
        }
        finally { File.Delete(part); }
    }

    private async Task<DownloadManifest> TransferAsync(FilehostVersionRow version, string final, string part,
        bool overwrite, bool resume, IProgress<DownloadProgress>? progress, CancellationToken ct)
    {
        var url = FilehostClient.ResolveDownloadUri(version) ?? throw new InvalidOperationException("Version has no download location.");
        long existing = resume && File.Exists(part) ? new FileInfo(part).Length : 0;
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        if (existing > 0) req.Headers.Range = new RangeHeaderValue(existing, null);

        using var resp = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        if (existing > 0 && resp.StatusCode != HttpStatusCode.PartialContent) existing = 0; // server ignored range: restart
        resp.EnsureSuccessStatusCode();

        long? total = resp.Content.Headers.ContentLength is { } len ? len + existing : version.SizeBytes;
        await using (var src = await resp.Content.ReadAsStreamAsync(ct))
        await using (var dst = new FileStream(part, existing > 0 ? FileMode.Append : resume ? FileMode.Create : FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 16, true))
        {
            var buffer = new byte[1 << 16];
            long received = existing;
            int n;
            while ((n = await src.ReadAsync(buffer, ct)) > 0)
            {
                await dst.WriteAsync(buffer.AsMemory(0, n), ct);
                received += n;
                progress?.Report(new DownloadProgress(received, total));
            }
        }

        var size = new FileInfo(part).Length;
        if (version.SizeBytes is { } expected && expected != size)
        {
            File.Delete(part);
            throw new InvalidDataException($"Downloaded {size:N0} bytes but the Filehost lists {expected:N0}.");
        }
        var hash = await Hashing.Sha256FileAsync(part, ct);
        ct.ThrowIfCancellationRequested();
        File.Move(part, final, overwrite);
        return new DownloadManifest(version.FileId, version.VersionId, Path.GetFileName(final), size,
            hash, url.ToString(), resp.Headers.ETag?.Tag, DateTimeOffset.Now);
    }

    public async Task<bool> VerifyAsync(DownloadManifest m, CancellationToken ct = default)
    {
        var path = PathOf(m);
        return File.Exists(path) && string.Equals(await Hashing.Sha256FileAsync(path, ct), m.Sha256, StringComparison.Ordinal);
    }

    public static string SanitiseFileName(string name)
    {
        var clean = string.Concat(Path.GetFileName(name).Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).TrimEnd('.', ' ');
        return string.IsNullOrEmpty(clean) ? "download.bin" : clean;
    }
}
