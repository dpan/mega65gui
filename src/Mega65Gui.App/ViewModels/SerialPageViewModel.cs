using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mega65Gui.App.Services;
using Mega65Gui.Core.Device;

namespace Mega65Gui.App.ViewModels;

/// <summary>Each serial-capable page keeps its own selection across refreshes.</summary>
public abstract partial class SerialPageViewModel(string title, string glyph, AppServices services)
    : PageViewModel(title, glyph)
{
    public ObservableCollection<SerialPortInfo> Ports { get; } = [];
    [ObservableProperty] private string? _selectedPort;

    [RelayCommand]
    protected virtual void RefreshPorts()
    {
        var keep = SelectedPort;
        Ports.Clear();
        foreach (var p in SerialPorts.List()) Ports.Add(p);
        SelectedPort = keep is not null && Ports.Any(p => p.Name == keep) ? keep : SerialPorts.Preferred(Ports);
    }

    [RelayCommand]
    private Task InstallToolsAsync() => GuardAsync(async () =>
    {
        await services.InstallDeviceToolsAsync(progress: new Progress<string>(p => Status = p));
        Status = "Device tools installed.";
    }, "Installing device tools…");
}
