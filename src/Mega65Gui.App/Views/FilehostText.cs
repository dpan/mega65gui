using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Mega65Gui.App.Views;

/// <summary>
/// Attached behaviour: shows a Filehost description in a TextBlock the way the website shows it.
/// The website's only formatting is #bs#…#be# for bold, line breaks as typed, and web addresses
/// turned into links (html/filedetail.php).
/// </summary>
public static partial class FilehostText
{
    public static readonly DependencyProperty TextProperty = DependencyProperty.RegisterAttached(
        "Text", typeof(string), typeof(FilehostText), new PropertyMetadata(null, OnChanged));

    public static string? GetText(DependencyObject d) => (string?)d.GetValue(TextProperty);
    public static void SetText(DependencyObject d, string? value) => d.SetValue(TextProperty, value);

    private static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextBlock block) return;
        block.Inlines.Clear();
        Format(block.Inlines, (string?)e.NewValue);
    }

    private static void AddLink(InlineCollection block, string text, Uri uri, bool bold)
    {
        var link = new Hyperlink(new Run(text)) { NavigateUri = uri, FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal };
        link.RequestNavigate += (_, args) => Process.Start(new ProcessStartInfo(args.Uri.ToString()) { UseShellExecute = true });
        block.Add(link);
    }
}
