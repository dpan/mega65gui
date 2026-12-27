using Mega65Gui.Core.Common;
using Mega65Gui.Core.Device;
using Mega65Gui.Core.Sd;
using Mega65Gui.Core.Tools;

namespace Mega65Gui.Core.Tests;

public sealed class ComparisonSessionTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("comparison test ").FullName;
    public void Dispose() => Directory.Delete(_root, recursive: true);

    private sealed class Activity : IProgress<string>
    {
        public List<string> Lines { get; } = [];
        public void Report(string value) => Lines.Add(value);
    }

    [Theory]
    [InlineData("complete")]
    [InlineData("short")]
    [InlineData("incomplete-list")]
    [InlineData("error")]
    public async Task UsesOneHelperAndRequiresACompleteBackup(string scenario)
    {
        if (OperatingSystem.IsWindows()) return;
        var exe = Path.Combine(_root, "mega65_ftp");
        File.WriteAllText(exe, """
            #!/bin/sh
            if [ "$1" = "-h" ]; then exit 0; fi
            cd "$(dirname "$0")" || exit 1
            echo start >> commands
            printf 'MEGA65 SD-Card:/> '
            while IFS= read -r cmd; do
                echo "$cmd" >> commands
                case "$cmd" in
                    dir)
                        echo "3 | date | ONE.M65 | "
                        echo "3 | date | TWO.M65 | "
                        echo "0 Dir(s), FILECOUNT File(s)" ;;
                    get*)
                        dest=$(printf '%s' "$cmd" | cut -d '"' -f4)
                        printf 'PAYLOAD' > "$dest"
                        ERRORCOMMAND ;;
                    exit) exit 0 ;;
                    *) exit 1 ;;
                esac
                printf 'MEGA65 SD-Card:/> '
            done
            """.Replace("FILECOUNT", scenario == "incomplete-list" ? "3" : "2")
               .Replace("PAYLOAD", scenario == "short" ? "x" : "abc")
               .Replace("ERRORCOMMAND", scenario == "error" ? "echo 'ERROR failed'" : ":"));
        File.SetUnixFileMode(exe, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        var tools = new ToolInstallation(_root, new Dictionary<string, string> { ["mega65_ftp"] = exe }, null, "test", DateTimeOffset.UtcNow);
        var card = new Mega65FtpCard(new Mega65Commands(tools, new ProcessRunner()), ConnectionTarget.Serial("test"));
        var package = Directory.CreateDirectory(Path.Combine(_root, "pkg")).FullName;
        foreach (var name in new[] { "ONE.M65", "TWO.M65", "NEW.M65" })
            File.WriteAllText(Path.Combine(package, name), "abc");
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        var log = new Activity();
        var task = new RemoteSdSync(card).PlanAsync(package, _root, log, cts.Token);
        if (scenario == "complete")
        {
            var (plan, _) = await task;
            Assert.Single(plan.Changes);
            Assert.Contains(log.Lines, s => s.Contains("2 of 2") && s.Contains("TWO.M65"));
        }
        else await Assert.ThrowsAsync<IOException>(() => task);
        var commands = File.ReadAllLines(Path.Combine(_root, "commands"));
        Assert.Single(commands, c => c == "start");
        Assert.Equal("dir", commands[1]);
        Assert.Equal("exit", commands[^1]);
        Assert.DoesNotContain(commands, c => c.StartsWith("put "));
        if (scenario == "complete")
        {
            Assert.Equal(5, commands.Length);
            Assert.StartsWith("get \"ONE.M65\"", commands[2]);
            Assert.StartsWith("get \"TWO.M65\"", commands[3]);
        }
        if (scenario == "incomplete-list") Assert.Equal(3, commands.Length);
    }
}
