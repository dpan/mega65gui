using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mega65Gui.App.Services;
using Mega65Gui.App.Views;
using Mega65Gui.Core.Packages;
using Mega65Gui.Core.Sd;

namespace Mega65Gui.App.ViewModels;

public sealed partial class SdSyncViewModel(AppServices services) : PageViewModel("SD Card Sync", "\uE88E")
{
    private SyncPlan? _plan;

    public ObservableCollection<SyncItem> Items { get; } = [];
    public ObservableCollection<string> Warnings { get; } = [];

    [ObservableProperty] private string _packagePath = "";
    [ObservableProperty] private string _sdCardPath = "";
    [ObservableProperty] private string _summary = "Choose a release package (.7z/.zip or a folder) and your SD card, then compare.";
    [ObservableProperty] private bool _hideUnchanged = true;
    [ObservableProperty] private bool _canApply;

    partial void OnHideUnchangedChanged(bool value) => ShowItems();

    [RelayCommand]
    private void BrowsePackageFile()
    {
        var dlg = new OpenFileDialog { Filter = "Release packages (*.7z;*.zip)|*.7z;*.zip", InitialDirectory = services.Paths.Downloads };
        if (dlg.ShowDialog() == true) PackagePath = dlg.FileName;
    }

    [RelayCommand]
    private void BrowsePackageFolder()
    {
        var dlg = new OpenFolderDialog { Title = "Folder holding the files to copy to the SD card" };
        if (dlg.ShowDialog() == true) PackagePath = dlg.FolderName;
    }

    [RelayCommand]
    private Task CheckFragmentationAsync() => GuardAsync(async () =>
    {
        var picker = new OpenFileDialog
        {
            Title = "Check a disk image on the card",
            Filter = "Disk images|*.d64;*.D64;*.d65;*.D65;*.d81;*.D81|All files|*.*",
            InitialDirectory = SdCardPath
        };
        if (picker.ShowDialog() != true) return;
        Status = "Checking file layout…";
        var layout = await Task.Run(() => FileLayout.Check(services.Contiguity, picker.FileName));
        Status = $"{Path.GetFileName(picker.FileName)}: {layout}";
    });

    [RelayCommand]
    private void EjectCard() => Status = CardEjector.EjectCard(SdCardPath);

    [RelayCommand]
    private void BrowseSdCard()
    {
        var dlg = new OpenFolderDialog { Title = "Select your MEGA65 SD card" };
        if (dlg.ShowDialog() == true) SdCardPath = dlg.FolderName;
    }

    [RelayCommand]
    private Task CompareAsync() => GuardAsync(RefreshPlanAsync, "Comparing…");

    private async Task RefreshPlanAsync()
    {
        var source = await ResolveSourceAsync();
        var progress = new Progress<string>(s => Status = s);
        _plan = await Task.Run(() => new SdSyncPlanner().PlanAsync(source, SdCardPath, progress));
        ShowPlan();
        Status = "";
    }

    private async Task<string> ResolveSourceAsync()
    {
        if (Directory.Exists(PackagePath)) return PackagePath;
        if (!File.Exists(PackagePath)) throw new FileNotFoundException("Choose a release package or folder.");
        var dest = Path.Combine(services.Paths.Extracted, "manual-" + Path.GetFileNameWithoutExtension(PackagePath));
        await PackageExtractor.ExtractAsync(PackagePath, dest);
        var pkg = ReleasePackage.Inspect(dest);
        return pkg.SdCardRoot ?? dest;
    }

    private void ShowItems()
    {
        Items.Clear();
        if (_plan is null) return;
        foreach (var i in _plan.Items.Where(i => !HideUnchanged || i.Action != SyncAction.Unchanged)) Items.Add(i);
    }

    private void ShowPlan()
    {
        ShowItems();
        Warnings.Clear();
        if (_plan is null) return;
        foreach (var w in _plan.Warnings) Warnings.Add(w);
        var n = _plan.Items.GroupBy(i => i.Action).ToDictionary(g => g.Key, g => g.Count());
        Summary = $"{n.GetValueOrDefault(SyncAction.Add)} to add · {n.GetValueOrDefault(SyncAction.Replace)} to replace · " +
                  $"{n.GetValueOrDefault(SyncAction.Unchanged)} unchanged · {n.GetValueOrDefault(SyncAction.TargetOnly)} only on card (left alone)";
        CanApply = _plan.Changes.Any();
    }

    [RelayCommand]
    private Task ApplyAsync() => GuardAsync(async () =>
    {
        if (_plan is null) return;
        var approved = ChangeApprovalWindow.Ask("Approve SD-card changes", _plan);
        if (approved is null || approved.Count == 0) { Status = "Nothing applied."; return; }
        var progress = new Progress<string>(s => Status = s);
        var result = await Task.Run(() => new SdSyncExecutor(services.Contiguity).ApplyAsync(_plan, approved, services.Paths.Backups, progress));
        var failed = result.Results.Where(r => r.Outcome == ItemOutcome.Failed).ToList();
        try { await RefreshPlanAsync(); }
        finally
        {
            foreach (var warning in result.LayoutWarnings) Warnings.Add(warning);
        }
        Status = failed.Count == 0
            ? $"Applied {result.Results.Count(r => r.Outcome == ItemOutcome.Written)} change(s)." + (result.BackupDirectory is null ? "" : $" Backups: {result.BackupDirectory}")
            : $"{failed.Count} change(s) failed: {string.Join("; ", failed.Select(f => $"{f.Item.RelativePath} – {f.Message}"))}";
    }, "Applying…");
}
