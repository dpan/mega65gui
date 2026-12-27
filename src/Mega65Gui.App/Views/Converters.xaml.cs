using System.Globalization;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using Mega65Gui.App.ViewModels;

namespace Mega65Gui.App.Views;

public sealed partial class PathToImageConverter
{
    private static object Decode(string path, int width)
    {
        var img = new BitmapImage();
        img.BeginInit();
        img.CacheOption = BitmapCacheOption.OnLoad;
        img.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
        img.DecodePixelWidth = width;
        img.UriSource = new Uri(path);
        img.EndInit();
        img.Freeze();
        return img;
    }
}

/// <summary>Icon for the connection notification: a tick for success, a warning sign otherwise.</summary>
public sealed class ToastGlyphConverter : IValueConverter
{
    public object Convert(object? value, Type t, object? p, CultureInfo c) =>
        value is ShellStatusViewModel.ToastKind.Success ? "\uE73E" : "\uE7BA";
    public object ConvertBack(object? value, Type t, object? p, CultureInfo c) => throw new NotSupportedException();
}
