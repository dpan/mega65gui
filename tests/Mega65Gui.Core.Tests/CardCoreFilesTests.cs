using System.IO.Pipelines;
using System.Text;
using Mega65Gui.Core.Cores;
using Mega65Gui.Core.Device;

namespace Mega65Gui.Core.Tests;

public sealed class CardCoreFilesTests
{
    [Fact]
    public void ReaderChecksBothLocationsWithoutSearchingUnrelatedFolders()
    {
        var card = Directory.CreateTempSubdirectory();
        try
        {
            var folder = card.CreateSubdirectory("Core");
            File.WriteAllText(Path.Combine(card.FullName, "GAME.COR"), "root");
            File.WriteAllText(Path.Combine(folder.FullName, "GAME.COR"), "folder");
            File.WriteAllText(Path.Combine(folder.FullName, "test.Cor"), "mixed");
            File.WriteAllText(Path.Combine(folder.FullName, "readme.txt"), "");
            File.WriteAllText(Path.Combine(card.CreateSubdirectory("games").FullName, "skip.cor"), "");
            File.WriteAllText(Path.Combine(folder.CreateSubdirectory("sub").FullName, "skip.cor"), "");

            var files = CardCoreFiles.Local(card.FullName).ToList();
            Assert.Equal(new[] { "/GAME.COR", "/Core/GAME.COR", "/Core/test.Cor" }, files.Select(f => f.CardPath));
            Assert.Equal("folder", File.ReadAllText(files[1].File.FullName));
        }
        finally { card.Delete(true); }
    }

    [Fact]
    public async Task RemoteUsesOneSessionAndKeepsDuplicateNamesDistinct()
    {
        var pipe = new Pipe();
        var writer = new Replies(pipe.Writer,
            "12 | date | GAME.COR | \n<DIR> | date | CORE | Core\n1 Dir(s), 1 File(s)\nMEGA65 SD-Card:/> ",
            "MEGA65 SD-Card:/CORE/> ",
            "22 | date | GAME.COR | \n31 | date | TEST~1.COR | Test Core.cor\n3 | date | A.TXT | \n0 Dir(s), 3 File(s)\nMEGA65 SD-Card:/CORE/> ");
        await using var session = new FtpSession(writer, pipe.Reader.AsStream());
        var files = await CardCoreFiles.RemoteAsync(session, default);
        Assert.Equal("dir\ncd \"CORE\"\ndir\n", writer.ToString());
        Assert.Equal(new[] { "/GAME.COR", "/Core/GAME.COR", "/Core/Test Core.cor" }, files.Select(f => f.CardPath));
        Assert.Equal(22, files[1].File.Size);
    }

    [Fact]
    public async Task MissingFolderRequiresOnlyRootListing()
    {
        var pipe = new Pipe();
        var writer = new Replies(pipe.Writer, "12 | date | GAME.COR | \n0 Dir(s), 1 File(s)\nMEGA65 SD-Card:/> ");
        await using var session = new FtpSession(writer, pipe.Reader.AsStream());
        Assert.Equal("/GAME.COR", Assert.Single(await CardCoreFiles.RemoteAsync(session, default)).CardPath);
        Assert.Equal("dir\n", writer.ToString());
    }

    [Fact]
    public async Task FailedDirectoryChangeCannotRelabelRootFilesAsCoreFiles()
    {
        var pipe = new Pipe();
        var writer = new Replies(pipe.Writer,
            "<DIR> | date | CORE | \n1 Dir(s), 0 File(s)\nMEGA65 SD-Card:/> ",
            "MEGA65 SD-Card:/> ");
        await using var session = new FtpSession(writer, pipe.Reader.AsStream());
        await Assert.ThrowsAsync<IOException>(() => CardCoreFiles.RemoteAsync(session, default));
    }

    private sealed class Replies(PipeWriter output, params string[] replies) : StringWriter
    {
        private int index;
        public override async Task WriteAsync(string? value)
        {
            Write(value);
            await output.WriteAsync(Encoding.Latin1.GetBytes(replies[index++]));
        }
    }
}
