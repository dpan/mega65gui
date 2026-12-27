using System.Windows;
using Mega65Gui.App.ViewModels;
using Mega65Gui.Core.Sd;

namespace Mega65Gui.App.Views;

public partial class ChangeApprovalWindow : Window
{
    private readonly ChangeSelection _selection;
    private IReadOnlySet<string>? _result;

    private ChangeApprovalWindow(string title, SyncPlan plan)
    {
        InitializeComponent();
        Heading.Text = title;
        _selection = new ChangeSelection(plan);
        Guidance.Text = ChangeSelection.Guidance;
        Items.ItemsSource = _selection.Rows;
        WarningList.ItemsSource = plan.Warnings;
        Totals.Text = _selection.Totals;
    }

    public static IReadOnlySet<string>? Ask(string title, SyncPlan plan)
    {
        var w = new ChangeApprovalWindow(title, plan) { Owner = Application.Current.MainWindow };
        w.ShowDialog();
        return w._result;
    }

    private void SelectAll(object s, RoutedEventArgs e) => _selection.SelectAll(true);
    private void SelectNone(object s, RoutedEventArgs e) => _selection.SelectAll(false);
    private void Cancel(object s, RoutedEventArgs e) { _result = null; Close(); }

    private void Apply(object s, RoutedEventArgs e)
    {
        _result = _selection.SelectedPaths();
        Close();
    }
}
