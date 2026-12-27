using System.Net;
using Mega65Gui.Core.Common;
using Mega65Gui.Core.Filehost;

namespace Mega65Gui.Core.Tests;

public sealed class UserDownloadTests
{
    [Theory]
    [InlineData("xmas2026.d81", true)]
    [InlineData("DEMO.PRG", true)]
    [InlineData("music.SiD", true)]
    [InlineData("disk.d64", true)]
    [InlineData("core.cor", true)]
    [InlineData("file.zip", false)]
    [InlineData("game.d81.part", false)]
    [InlineData("notes.pdf", false)]
    public void FilterUsesFinalExtension(string name, bool expected) =>
        Assert.Equal(expected, UserDownloads.IsRelated(name));

    [Fact]
    public void RespectsRelocatedXdgFolder()
    {
        if (!OperatingSystem.IsLinux()) return;
        Assert.Equal("/home/test/My Files", UserDownloads.XdgDownloadPath(
            ["# comment", "XDG_DOWNLOAD_DIR=\"$HOME/My Files/\""], "/home/test"));
        Assert.Equal("/media/data/Λήψεις", UserDownloads.XdgDownloadPath(
            ["XDG_DOWNLOAD_DIR=\"/media/data/Λήψεις\""], "/home/test"));
    }

    private sealed class Handler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("abc") });
    }

    [Fact]
    public async Task ManualDownloadUsesOneFileAndPreservesExistingFilesOnFailure()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var paths = new AppPaths(Path.Combine(root.FullName, "app"));
            using var http = new HttpClient(new Handler());
            var manager = new DownloadManager(http, paths);
            var folder = Path.Combine(root.FullName, "My Downloads");
            var row = new FilehostVersionRow { FileId = "id", VersionId = "v1", Version = "1",
                FileName = "../demo.d81", Size = "3", Location = "../files/m/demo.d81" };
            await manager.DownloadToFolderAsync(row, folder, false);
            var file = Path.Combine(folder, "demo.d81");
            Assert.Equal("abc", File.ReadAllText(file));
            Assert.False(Directory.Exists(Path.Combine(paths.Root, "cache")));
            File.WriteAllText(file, "mine");
            await Assert.ThrowsAsync<IOException>(() => manager.DownloadToFolderAsync(row, folder, false));
            await Assert.ThrowsAsync<InvalidDataException>(() => manager.DownloadToFolderAsync(row with { Size = "9" }, folder, true));
            Assert.Equal("mine", File.ReadAllText(file));
            Assert.Equal(file, Assert.Single(Directory.GetFiles(folder)));
            await manager.DownloadToFolderAsync(row, folder, true);
            Assert.Equal("abc", File.ReadAllText(file));
            Assert.Equal(file, Assert.Single(Directory.GetFiles(folder)));
        }
        finally { root.Delete(true); }
    }
}
