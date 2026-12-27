using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Mega65Gui.App.ViewModels;

namespace Mega65Gui.App.Views;

public partial class TerminalView : UserControl
{
    public TerminalView()
    {
        InitializeComponent();
        DataContextChanged += (_, e) =>
        {
            if (e.OldValue is TerminalViewModel old) old.TranscriptAppended -= ScrollToEnd;
            if (e.NewValue is TerminalViewModel vm) vm.TranscriptAppended += ScrollToEnd;
        };
    }

    private TerminalViewModel? Vm => DataContext as TerminalViewModel;

    private void ScrollToEnd() => Output.ScrollToEnd();

    private void CommandKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) Vm?.SendCommand.Execute(null);
    }

    private void KeyboardOn(object sender, RoutedEventArgs e) => Dispatcher.BeginInvoke(() => KeyCapture.Focus());
    private void CaptureClick(object sender, MouseButtonEventArgs e) => KeyCapture.Focus();
}
