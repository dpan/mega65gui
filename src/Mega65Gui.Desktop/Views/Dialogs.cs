using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Data;
using Mega65Gui.App.Services;
using Mega65Gui.App.ViewModels;
using Mega65Gui.Core.Sd;

namespace Mega65Gui.App.Views;

// Host prompts in the owner so the compositor cannot tile them or confine the pointer.
internal sealed class Prompt : Border
{
    protected override Type StyleKeyOverride => typeof(Border);
    private readonly TaskCompletionSource<bool> result = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly StackPanel buttons = new() { Orientation = Orientation.Horizontal, Spacing = 8, HorizontalAlignment = HorizontalAlignment.Right };
    private readonly StackPanel body = new() { Spacing = 12 };

    internal Prompt(string title, string message)
    {
        Classes.Add("Card");
        MaxWidth = 540;
        MaxHeight = 660;
        Padding = new Thickness(20);
        Margin = new Thickness(0);
        VerticalAlignment = VerticalAlignment.Center;
        var panel = new DockPanel();
        var heading = new TextBlock
        {
            Text = title, FontSize = 18, FontWeight = FontWeight.SemiBold,
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 12)
        };
        DockPanel.SetDock(heading, Dock.Top);
        panel.Children.Add(heading);
        DockPanel.SetDock(buttons, Dock.Bottom);
        buttons.Margin = new Thickness(0, 18, 0, 0);
        panel.Children.Add(buttons);
        panel.Children.Add(new ScrollViewer { Content = body, HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled });
        Child = panel;
        if (message.Length > 0) Add(new TextBlock { Text = message.TrimEnd(), TextWrapping = TextWrapping.Wrap });
        KeyDown += (_, e) =>
        {
            if (e.Key != Key.Escape) return;
            e.Handled = true;
            Cancel();
        };
    }

    internal T Add<T>(T c) where T : Control { body.Children.Add(c); return c; }

    internal Button Button(string label, Action? click, bool accent = false)
    {
        var b = new Button { Content = label, MinWidth = 74 };
        if (accent) b.Classes.Add("primary");
        if (click is not null) b.Click += (_, _) => click();
        buttons.Children.Add(b);
        return b;
    }

    internal bool Run(Window? owner = null) => DesktopUi.Modal(() => ShowAsync(owner ?? DesktopUi.Owner));

    private async Task<bool> ShowAsync(Window owner)
    {
        if (owner is not MainWindow main || main.PromptLayer.Child != null) return false;
        var previous = main.FocusManager?.GetFocusedElement();
        main.Workspace.IsEnabled = false;
        main.PromptLayer.Child = this;
        main.PromptLayer.IsVisible = true;
        try
        {
            var safe = buttons.Children.OfType<Button>().FirstOrDefault(b => b.Content is "No" or "Cancel" or "Close");
            (safe ?? buttons.Children[0]).Focus();
            return await result.Task;
        }
        finally
        {
            main.PromptLayer.IsVisible = false;
            main.PromptLayer.Child = null;
            main.Workspace.IsEnabled = true;
            previous?.Focus();
        }
    }

    internal void Accept() => result.TrySetResult(true);
    internal void Cancel() => result.TrySetResult(false);
}

internal enum MessageBoxButton { OK, YesNo, OKCancel }
internal enum MessageBoxImage { Warning, Information, Question, Error }
internal enum MessageBoxResult { No, Yes, OK, Cancel }

internal static class MessageBox
{
    internal static MessageBoxResult Show(Window owner, string message, string title, MessageBoxButton buttons,
        MessageBoxImage image, MessageBoxResult defaultResult = MessageBoxResult.No)
    {
        var d = new Prompt(title, message);
        bool ask = buttons == MessageBoxButton.YesNo;
        if (buttons != MessageBoxButton.OK) d.Button(ask ? "No" : "Cancel", d.Cancel);
        d.Button(ask ? "Yes" : "OK", d.Accept, image != MessageBoxImage.Warning);
        return d.Run(owner) ? (ask ? MessageBoxResult.Yes : MessageBoxResult.OK)
            : (ask ? MessageBoxResult.No : MessageBoxResult.Cancel);
    }
}

internal static class ChangeApprovalWindow
{
    internal static IReadOnlySet<string>? Ask(string title, SyncPlan plan)
    {
        var selection = new ChangeSelection(plan);
        var message = $"{ChangeSelection.Guidance}\n{selection.Totals}\n" + string.Join("\n", plan.Warnings);
        var d = new Prompt(title, message) { MaxWidth = 800 };
        foreach (var row in selection.Rows)
        {
            var item = row.Item;
            var box = d.Add(new CheckBox { Content = $"{item.Action}   {item.RelativePath}   {item.PackageSize:N0}", DataContext = row });
            box.Bind(CheckBox.IsCheckedProperty, new Binding(nameof(ChangeRow.Selected)) { Mode = BindingMode.TwoWay });
        }
        d.Button("Select all", () => selection.SelectAll(true));
        d.Button("Select none", () => selection.SelectAll(false));
        d.Button("Cancel", d.Cancel);
        d.Button("Apply selected", d.Accept, true);
        return d.Run() ? selection.SelectedPaths() : null;
    }
}

internal static class ReplaceDialog
{
    internal static OverwriteChoice Ask(string what)
    {
        var d = new Prompt("File already exists", what) { MaxWidth = 680 };
        var result = OverwriteChoice.Cancel;
        foreach (var choice in Enum.GetValues<OverwriteChoice>())
            d.Button(choice.ToString(), () => { result = choice; d.Accept(); });
        return d.Run() ? result : OverwriteChoice.Cancel;
    }
}

internal static class InputDialog
{
    internal static string? Ask(string title, string prompt, string initial = "")
    {
        var d = new Prompt(title, prompt);
        var box = d.Add(new TextBox { Text = initial });
        d.Loaded += (_, _) => { box.Focus(); box.SelectAll(); };
        d.Button("Cancel", d.Cancel);
        d.Button("OK", d.Accept, true);
        return d.Run() && !string.IsNullOrWhiteSpace(box.Text) ? box.Text.Trim() : null;
    }
}

internal static class PickItemsWindow
{
    internal static IReadOnlyList<int> Ask(string title, string prompt, IReadOnlyList<string> items, string ok = "OK")
    {
        var d = new Prompt(title, prompt);
        var list = d.Add(new ListBox { ItemsSource = items.ToArray(), SelectionMode = SelectionMode.Multiple, Height = 350 });
        d.Button("Select all", list.SelectAll);
        d.Button("Cancel", d.Cancel);
        d.Button(ok, d.Accept, true);
        return d.Run() ? list.Selection.SelectedIndexes.Order().ToList() : [];
    }
}

internal static class ReportProblemWindow
{
    internal static void Show(string details)
    {
        var d = new Prompt("Report a problem", "Check the details before sharing.") { MaxWidth = 760 };
        var report = d.Add(new TextBox { Text = details, AcceptsReturn = true, Height = 360, TextWrapping = TextWrapping.Wrap });
        d.Button("Copy", async () => { if (DesktopUi.Owner.Clipboard is { } c) await c.SetTextAsync(report.Text ?? ""); });
        d.Button("Open GitHub", () => AboutViewModel.OpenProblemReport(report.Text ?? ""));
        d.Button("Close", d.Cancel);
        d.Run();
    }
}

internal static class GitHubTokenWindow
{
    internal static bool Show(AppServices services)
    {
        var d = new Prompt("GitHub token", OperatingSystem.IsWindows() ? "Your token is protected by your Windows account." :
            "The token is kept in memory until you exit.");
        var token = d.Add(new TextBox { PasswordChar = '●', PlaceholderText = "Personal access token" });
        var status = d.Add(new TextBlock { TextWrapping = TextWrapping.Wrap });
        d.Button("Create token", () => AboutViewModel.OpenUrl(AppServices.NewGitHubTokenUrl));
        using var check = new CancellationTokenSource();
        var remove = d.Button("Remove", () => { services.RemoveGitHubToken(); d.Accept(); });
        remove.IsVisible = !string.IsNullOrWhiteSpace(services.GitHub.Token);
        d.Button("Cancel", d.Cancel);
        var save = d.Button("Check and use", null, true);
        save.Click += async (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(token.Text)) return;
            token.IsEnabled = save.IsEnabled = remove.IsEnabled = false;
            try
            {
                await services.SetGitHubTokenAsync(token.Text, check.Token);
                d.Accept();
            }
            catch (Exception ex) { status.Text = ex.Message; }
            finally { token.IsEnabled = save.IsEnabled = remove.IsEnabled = true; }
        };
        try { return d.Run(); }
        finally { check.Cancel(); }
    }
}
