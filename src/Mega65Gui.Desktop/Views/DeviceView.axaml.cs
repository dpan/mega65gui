using Mega65Gui.App.ViewModels;
using Avalonia.Controls;

namespace Mega65Gui.App.Views;

public partial class DeviceView : UserControl
{
    public DeviceView()
    {
        InitializeComponent();
        FileDrops.Register(SendDrop, () => DataContext is DeviceViewModel, async files =>
        {
            if (DataContext is DeviceViewModel vm)
                await vm.SendFilesAsync(files);
        });
    }
}
