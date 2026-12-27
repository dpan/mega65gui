using Mega65Gui.App.Views;
using Mega65Gui.Core.Sd;
using Mega65Gui.Core.Update;

namespace Mega65Gui.App.Services;

public sealed class ApprovalGate : IApprovalGate
{
    public Task<bool> ConfirmAsync(string title, string message, CancellationToken ct) =>
        DesktopUi.InvokeAsync(() => !ct.IsCancellationRequested &&
            MessageBox.Show(DesktopUi.Owner, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes);

    public Task<IReadOnlySet<string>?> ApproveChangesAsync(string title, SyncPlan plan, CancellationToken ct) =>
        DesktopUi.InvokeAsync(() => ct.IsCancellationRequested ? null : ChangeApprovalWindow.Ask(title, plan));
}
