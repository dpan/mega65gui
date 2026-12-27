global using DispatcherTimer = Avalonia.Threading.DispatcherTimer;
global using Avalonia.Media;
global using Mega65Gui.App.Views;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Avalonia.Platform.Storage;

namespace Mega65Gui.App;

internal static class DesktopUi
{
    internal static Window Owner => Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { MainWindow: { } window } ? window : throw new InvalidOperationException("No main window.");
    internal static async Task<T> InvokeAsync<T>(Func<T> action) => await Dispatcher.UIThread.InvokeAsync(action);
    internal static void Invoke(Action action) => Dispatcher.UIThread.Invoke(action);
    internal static void Post(Action action) => Dispatcher.UIThread.Post(action);
    internal static void Freeze(SolidColorBrush brush) { }

    // Existing commands use modal dialogs. Pump events only on the owning UI thread,
    // just as Window.ShowDialog does on WPF. Never block a platform picker callback.
    internal static T Modal<T>(Func<Task<T>> open)
    {
        if (!Dispatcher.UIThread.CheckAccess()) return Dispatcher.UIThread.Invoke(() => Modal(open));
        var task = open();
        if (!task.IsCompleted)
        {
            var frame = new DispatcherFrame();
            task.GetAwaiter().OnCompleted(() => frame.Continue = false);
            Dispatcher.UIThread.PushFrame(frame);
        }
        return task.GetAwaiter().GetResult();
    }
}

internal abstract class Picker
{
    public string? Title { get; set; }
    public string? InitialDirectory { get; set; }
    public string Filter { get; set; } = "";
    public string FileName { get; set; } = "";
    public string[] FileNames { get; private set; } = [];
    public bool Multiselect { get; set; }
    public string FolderName => FileName;
    public bool ShowDialog() => DesktopUi.Modal(SelectAsync);
    private async Task<bool> SelectAsync()
    {
        var storage = DesktopUi.Owner.StorageProvider;
        var folder = Directory.Exists(InitialDirectory) ? await storage.TryGetFolderFromPathAsync(InitialDirectory) : null;
        var types = Filter.Split('|').Chunk(2).Where(pair => pair.Length == 2)
            .Select(pair => new FilePickerFileType(pair[0]) { Patterns = pair[1].Replace("*.*", "*").Split(';') }).ToArray();
        IEnumerable<IStorageItem> items;
        if (this is OpenFolderDialog)
            items = await storage.OpenFolderPickerAsync(new() { Title = Title, SuggestedStartLocation = folder });
        else if (this is SaveFileDialog)
        {
            var file = await storage.SaveFilePickerAsync(new() { Title = Title, SuggestedStartLocation = folder,
                SuggestedFileName = FileName, FileTypeChoices = types, ShowOverwritePrompt = true });
            items = file is null ? [] : [file];
        }
        else items = await storage.OpenFilePickerAsync(new() { Title = Title, SuggestedStartLocation = folder,
            FileTypeFilter = types, AllowMultiple = Multiselect });
        var paths = new List<string>();
        foreach (var item in items)
        {
            using (item)
                if (item.TryGetLocalPath() is { } path) paths.Add(path);
        }
        if (paths.Count == 0) return false;
        FileNames = paths.ToArray();
        FileName = FileNames[0];
        return true;
    }
}
internal sealed class OpenFolderDialog : Picker;
internal sealed class OpenFileDialog : Picker;
internal sealed class SaveFileDialog : Picker;
