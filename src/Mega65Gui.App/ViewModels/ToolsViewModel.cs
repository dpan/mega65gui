using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mega65Gui.App.Services;
using Mega65Gui.Core.Tools;

namespace Mega65Gui.App.ViewModels;

public sealed partial class ToolsViewModel : PageViewModel
{
    private readonly AppServices services;

    public ToolsViewModel(AppServices services) : base("Device Tools", "\uE90F")
    {
        this.services = services;
        services.ToolsChanged += () => DesktopUi.Invoke(() => Show(services.Tools.Current));
    }

    public ObservableCollection<KeyValuePair<string, string>> Executables { get; } = [];

    [ObservableProperty] private string _installedText = "";

    public override Task OnShownAsync()
    {
        Show(services.Tools.Current);
        return Task.CompletedTask;
    }

    private void Show(ToolInstallation? t)
    {
        Executables.Clear();
        if (t is null)
        {
            InstalledText = "No device tools detected. Select an existing folder or install the tools from the Filehost. Ethernet requires etherload.";
            return;
        }
        InstalledText = t.Source;
        if (t.Version is { } version) InstalledText += $" · Version {version}";
        if (t.InstalledAt is { } date && t.Source.StartsWith("Filehost ", StringComparison.Ordinal))
            InstalledText += $" · installed {date.LocalDateTime:g}";
        foreach (var e in t.Executables.OrderBy(e => e.Key)) Executables.Add(e);
    }

    [RelayCommand] private Task InstallReleaseAsync() => InstallAsync(ToolChannel.Release);
    [RelayCommand] private Task InstallDevelopmentAsync() => InstallAsync(ToolChannel.Development);

    private Task InstallAsync(ToolChannel channel) => GuardAsync(async () =>
    {
        var progress = new Progress<string>(s => Status = s);
        await services.InstallDeviceToolsAsync(channel, progress);
        Status = "Installed.";
    }, "Installing…");

    [RelayCommand]
    private Task UseFolderAsync()
    {
        var dlg = new OpenFolderDialog { Title = "Folder containing m65 and mega65_ftp" };
        if (dlg.ShowDialog() != true) return Task.CompletedTask;
        return GuardAsync(async () =>
        {
            await services.Tools.UseFolderAsync(dlg.FolderName);
            services.NotifyToolsChanged();
            Status = "Using tools from folder.";
        });
    }

    [RelayCommand]
    private void OpenFolder()
    {
        if (services.Tools.Current is { } t) FileBrowser.Open(t.Folder);
    }
}
