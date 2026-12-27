using System.Windows;
using Mega65Gui.App.Services;

namespace Mega65Gui.App.Views;

public partial class SignInWindow : Window
{
    private readonly AppServices _services;

    private SignInWindow(AppServices services)
    {
        InitializeComponent();
        _services = services;
        if (services.Credentials.Load() is { } saved)
        {
            UserBox.Text = saved.UserName;
            RememberBox.IsChecked = saved.Password is not null;
        }
        Loaded += (_, _) => (UserBox.Text.Length == 0 ? (UIElement)UserBox : PasswordBox).Focus();
    }

    public static bool Show(AppServices services) =>
        new SignInWindow(services) { Owner = Application.Current.MainWindow }.ShowDialog() == true;

    private async void SignIn(object sender, RoutedEventArgs e)
    {
        SignInButton.IsEnabled = false;
        Busy.Visibility = Visibility.Visible;
        Message.Visibility = Visibility.Collapsed;
        try
        {
            var error = await _services.SignInAsync(UserBox.Text, PasswordBox.Password, RememberBox.IsChecked == true);
            if (error is not null) ShowMessage(error);
            else DialogResult = true;
        }
        finally
        {
            SignInButton.IsEnabled = true;
            Busy.Visibility = Visibility.Collapsed;
        }
    }

    private void ShowMessage(string text)
    {
        Message.Text = text;
        Message.Visibility = Visibility.Visible;
    }
}
