using Avalonia.Controls;
using Avalonia.Interactivity;
using Mega65Gui.App.Services;

namespace Mega65Gui.App.Views;

public partial class SignInWindow : Window
{
    private readonly AppServices? _services;

    public SignInWindow()
    {
        InitializeComponent();
    }

    internal SignInWindow(AppServices services) : this()
    {
        _services = services;
        RememberBox.IsVisible = OperatingSystem.IsWindows();
        if (services.Credentials.Load() is { } saved)
        {
            UserBox.Text = saved.UserName;
            RememberBox.IsChecked = saved.Password is not null;
        }
        Opened += (_, _) => (string.IsNullOrEmpty(UserBox.Text) ? UserBox : PasswordBox).Focus();
    }

    public static bool Show(AppServices services) =>
        DesktopUi.Modal(() => new SignInWindow(services).ShowDialog<bool>(DesktopUi.Owner));

    private void Cancel(object? sender, RoutedEventArgs e) => Close(false);

    private async void SignIn(object? sender, RoutedEventArgs e)
    {
        if (_services is null || !SignInButton.IsEnabled) return;
        SignInButton.IsEnabled = false;
        Busy.IsVisible = true;
        Message.IsVisible = false;
        try
        {
            var error = await _services.SignInAsync(UserBox.Text, PasswordBox.Text ?? "", RememberBox.IsChecked == true);
            if (error is not null) ShowMessage(error);
            else Close(true);
        }
        finally
        {
            SignInButton.IsEnabled = true;
            Busy.IsVisible = false;
        }
    }

    private void ShowMessage(string text)
    {
        Message.Text = text;
        Message.IsVisible = true;
    }
}
