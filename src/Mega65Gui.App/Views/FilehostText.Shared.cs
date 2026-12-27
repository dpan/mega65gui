using System.Text.RegularExpressions;
#if WINDOWS
using System.Windows.Documents;
using FontWeights = System.Windows.FontWeights;
#else
using Avalonia.Controls.Documents;
using FontWeights = Avalonia.Media.FontWeight;
#endif

namespace Mega65Gui.App.Views;

public static partial class FilehostText
{
    [GeneratedRegex(@"#bs#|#be#", RegexOptions.IgnoreCase)]
    private static partial Regex BoldMarker();

    [GeneratedRegex(@"(?:https?://|www\.)[^\s<>()]*[^\s<>().,;:!?""']", RegexOptions.IgnoreCase)]
    private static partial Regex Link();

    internal static void Format(InlineCollection block, string? value)
    {
        var text = System.Net.WebUtility.HtmlDecode(value ?? "").Replace("\r\n", "\n");
        var bold = false;
        var last = 0;
        foreach (Match m in BoldMarker().Matches(text))
        {
            AddText(block, text[last..m.Index], bold);
            bold = m.Value.Equals("#bs#", StringComparison.OrdinalIgnoreCase);
            last = m.Index + m.Length;
        }
        AddText(block, text[last..], bold);
    }

    private static void AddText(InlineCollection block, string text, bool bold)
    {
        var last = 0;
        foreach (Match m in Link().Matches(text))
        {
            AddRun(block, text[last..m.Index], bold);
            var url = m.Value.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? "https://" + m.Value : m.Value;
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                AddLink(block, m.Value, uri, bold);
            }
            else AddRun(block, m.Value, bold);
            last = m.Index + m.Length;
        }
        AddRun(block, text[last..], bold);
    }

    private static void AddRun(InlineCollection block, string text, bool bold)
    {
        var lines = text.Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            if (i > 0) block.Add(new LineBreak());
            if (lines[i].Length > 0) block.Add(new Run(lines[i]) { FontWeight = bold ? FontWeights.SemiBold : FontWeights.Normal });
        }
    }
}
