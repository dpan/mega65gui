using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using Mega65Gui.App.ViewModels;
using Mega65Gui.Core.Sd;

namespace Mega65Gui.App.Views;

public partial class CardBrowserView : UserControl
{
    private CardBrowserViewModel? Vm => DataContext as CardBrowserViewModel;
    private List<RemoteEntry>? _remote;

    public CardBrowserView()
    {
        InitializeComponent();
        LocalList.DoubleTapped += (_, e) =>
        {
            if (Row(e.Source)) Vm?.OpenLocalCommand.Execute(LocalList.SelectedItem);
        };
        RemoteList.DoubleTapped += (_, e) =>
        {
            if (Row(e.Source)) Vm?.OpenRemoteCommand.Execute(RemoteList.SelectedItem);
        };
        EnableDrag(LocalList);
        EnableDrag(RemoteList);
        FileDrops.Register(RemoteList, () => Vm?.IsOpen == true, paths => Vm!.UploadFilesAsync(paths));
        DragDrop.AddDragOverHandler(LocalList, (_, e) =>
        {
            e.DragEffects = _remote is null ? DragDropEffects.None : DragDropEffects.Copy;
            e.Handled = true;
        });
        DragDrop.AddDropHandler(LocalList, async (_, e) =>
        {
            e.Handled = true;
            if (_remote is { } entries && Vm is { IsOpen: true } vm) await vm.DownloadAsync(entries);
        });
    }

    private static bool Row(object? source) => (source as Visual)?.FindAncestorOfType<DataGridRow>() != null;

    private void EnableDrag(DataGrid list)
    {
        PointerPressedEventArgs? press = null;
        Point start = default;
        list.AddHandler(PointerPressedEvent, (_, e) =>
        {
            press = Row(e.Source) && e.GetCurrentPoint(list).Properties.IsLeftButtonPressed ? e : null;
            start = e.GetPosition(list);
        }, RoutingStrategies.Tunnel);
        list.AddHandler(PointerMovedEvent, async (_, e) =>
        {
            if (press is not { } initial || !e.GetCurrentPoint(list).Properties.IsLeftButtonPressed ||
                ((Vector)(e.GetPosition(list) - start)).Length < 5 || list.SelectedItems.Count == 0) return;
            press = null;
            using var data = new DataTransfer();
            try
            {
                if (list == LocalList)
                {
                    var provider = TopLevel.GetTopLevel(this)!.StorageProvider;
                    foreach (var item in list.SelectedItems.OfType<LocalItem>().ToArray())
                    {
                        IStorageItem? file = item.IsDirectory
                            ? await provider.TryGetFolderFromPathAsync(item.FullPath)
                            : await provider.TryGetFileFromPathAsync(item.FullPath);
                        if (file != null) data.Add(DataTransferItem.CreateFile(file));
                    }
                    if (data.Items.Count == 0) return;
                }
                else
                {
                    _remote = list.SelectedItems.OfType<RemoteEntry>().ToList();
                    data.Add(DataTransferItem.CreateText("MEGA65"));
                }
                await DragDrop.DoDragDropAsync(initial, data, DragDropEffects.Copy);
            }
            finally { _remote = null; }
        }, RoutingStrategies.Tunnel);
    }
}
