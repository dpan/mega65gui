using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Mega65Gui.App.ViewModels;

namespace Mega65Gui.App.Views;

public sealed class DescriptionConverter : DisplayConverter
{
    public override object Format(object? value)
    {
        var block = new InlineCollection();
        FilehostText.Format(block, value as string);
        return block;
    }
}

public static partial class FilehostText
{
    private static void AddLink(InlineCollection block, string text, Uri uri, bool bold)
    {
        var link = new HyperlinkButton
        {
            Content = text, FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal,
            FontSize = 12.5, Padding = new Thickness(0), MinHeight = 0
        };
        link.Click += (_, _) => AboutViewModel.OpenUrl(uri.AbsoluteUri);
        block.Add(new InlineUIContainer(link));
    }
}
