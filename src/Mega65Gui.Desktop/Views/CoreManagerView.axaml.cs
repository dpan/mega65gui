using Mega65Gui.App.ViewModels;
using Avalonia.Controls;

namespace Mega65Gui.App.Views;

public partial class CoreManagerView : UserControl
{
    public CoreManagerView()
    {
        InitializeComponent();
        FileDrops.Register(LibraryDrop, () => true, files => ((CoreManagerViewModel)DataContext!).ImportPathsAsync(files));
        LogList.Items.CollectionChanged += (_, _) =>
        {
            if (LogList.Items.Count > 0) LogList.ScrollIntoView(LogList.Items.Count - 1);
        };
    }
}
