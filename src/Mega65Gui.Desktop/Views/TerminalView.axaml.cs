using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Mega65Gui.App.ViewModels;

namespace Mega65Gui.App.Views;

public partial class TerminalView : UserControl
{
    public TerminalView()
    {
        InitializeComponent();
        Output.TextChanged += (_, _) => Output.CaretIndex = Output.Text?.Length ?? 0;
        CommandInput.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter && Vm?.SendCommand.CanExecute(null) == true)
            {
                Vm.SendCommand.Execute(null);
                e.Handled = true;
            }
        };
        KeyboardToggle.IsCheckedChanged += (_, _) =>
        {
            if (KeyboardToggle.IsChecked == true) Dispatcher.UIThread.Post(() => KeyCapture.Focus());
        };
        KeyCapture.PointerPressed += (_, _) => KeyCapture.Focus();
        KeyCapture.AddHandler(KeyDownEvent, CaptureKeyDown, RoutingStrategies.Tunnel);
        KeyCapture.TextInput += CaptureTextInput;
    }

    private TerminalViewModel? Vm => DataContext as TerminalViewModel;
}
