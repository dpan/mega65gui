global using DispatcherTimer = System.Windows.Threading.DispatcherTimer;
global using Microsoft.Win32;
global using System.Windows;
global using System.Windows.Media;

namespace Mega65Gui.App;

internal static class DesktopUi
{
    internal static Window Owner => Application.Current.MainWindow;
    internal static Task<T> InvokeAsync<T>(Func<T> action) => Application.Current.Dispatcher.InvokeAsync(action).Task;
    internal static void Invoke(Action action) => Application.Current.Dispatcher.Invoke(action);
    internal static void Post(Action action) => Application.Current.Dispatcher.BeginInvoke(action);
    internal static void Freeze(SolidColorBrush brush) => brush.Freeze();
}
