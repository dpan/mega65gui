using CommunityToolkit.Mvvm.ComponentModel;
using Mega65Gui.Core.Sd;

namespace Mega65Gui.App.ViewModels;

public partial class ChangeRow(SyncItem item) : ObservableObject
{
    public SyncItem Item { get; } = item;
    [ObservableProperty] private bool _selected = true;
}

internal sealed class ChangeSelection(SyncPlan plan)
{
    public const string Guidance = "Only the ticked files will be written. Replaced files are backed up first. Files that exist only on your card are never touched.";
    public IReadOnlyList<ChangeRow> Rows { get; } = plan.Changes.Select(item => new ChangeRow(item)).ToList();
    public string Totals => $"{Rows.Count} change(s), {plan.BytesToWrite:N0} bytes";

    public void SelectAll(bool selected)
    {
        foreach (var row in Rows) row.Selected = selected;
    }

    public IReadOnlySet<string> SelectedPaths() =>
        Rows.Where(row => row.Selected).Select(row => row.Item.RelativePath).ToHashSet();
}
