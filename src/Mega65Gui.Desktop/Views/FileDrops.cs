using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;

namespace Mega65Gui.App.Views;

internal static class FileDrops
{
    public static void Register(Control control, Func<bool> enabled, Func<string[], Task> receive)
    {
        DragDrop.AddDragOverHandler(control, (_, e) =>
        {
            e.DragEffects = enabled() && e.DataTransfer.Contains(DataFormat.File)
                ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        });
        DragDrop.AddDropHandler(control, async (_, e) =>
        {
            e.Handled = true;
            if (!enabled()) return;
            var files = e.DataTransfer.TryGetFiles()?.Select(f => f.TryGetLocalPath()).OfType<string>().ToArray();
            if (files is { Length: > 0 }) await receive(files);
        });
    }
}
