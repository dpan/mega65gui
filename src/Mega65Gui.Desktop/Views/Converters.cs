using System.Globalization;
using Avalonia.Media;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Data.Converters;

namespace Mega65Gui.App.Views;

public sealed partial class PathToImageConverter
{
    private static object Decode(string path, int width)
    {
        using var file = File.OpenRead(path);
        return Bitmap.DecodeToWidth(file, width);
    }
}

public abstract class DisplayConverter : IValueConverter
{
    public abstract object Format(object? value);
    public object Convert(object? value, Type t, object? p, CultureInfo c) => Format(value);
    public object ConvertBack(object? value, Type t, object? p, CultureInfo c) => throw new NotSupportedException();
}

public sealed class FolderGlyphConverter : DisplayConverter { public override object Format(object? value) => GlyphConverter.Resolve(value is true ? "▤" : "File"); }
public sealed class FavoriteGlyphConverter : DisplayConverter { public override object Format(object? value) => value is true ? "★" : "☆"; }
public sealed class IndicatorConverter : DisplayConverter { public override object Format(object? value) => value is true ? Brushes.SeaGreen : Brushes.Gray; }
public sealed class SymbolExtension(string symbol) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider serviceProvider) => GlyphConverter.Resolve(symbol);
}

public sealed class GlyphConverter : DisplayConverter
{
    private static readonly bool Nerd = FontManager.Current.SystemFonts.Any(f => f.Name == "Symbols Nerd Font");
    public static FontFamily Font { get; } = Nerd ? new("Symbols Nerd Font") : new("Segoe UI Symbol, DejaVu Sans, Apple Symbols, sans-serif");

    public override object Format(object? value) => Resolve(value as string ?? "");

    public static string Resolve(string symbol)
    {
        var (fallback, nerd) = symbol switch
        {
            "\uE710" or "+" => ("+", "\uf067"),
            "\uE711" or "×" => ("×", "\uf00d"),
            "\uE721" or "⌕" => ("⌕", "\uf002"),
            "\uE72A" or "←" => ("←", "\uf060"),
            "\uE72B" or "→" => ("→", "\uf061"),
            "\uE72C" or "↻" => ("↻", "\uf021"),
            "\uE72E" or "⚿" => ("⚿", "\uf023"),
            "\uE735" or "★" => ("★", "\uf005"),
            "\uE73E" or "✓" => ("✓", "\uf00c"),
            "\uE756" or "❯" => ("❯", "\uf120"),
            "\uE768" or "▶" => ("▶", "\uf04b"),
            "\uE774" or "◎" => ("◎", "\uf0ac"),
            "\uE7B8" or "◉" => ("◉", "\uf0c7"),
            "\uE7BA" or "⚠" => ("⚠", "\uf071"),
            "\uE7F4" or "▣" => ("▣", "\uf108"),
            "\uE823" or "○" => ("○", "\uf017"),
            "\uE88E" or "↔" => ("↔", "\uf0a0"),
            "\uE895" or "↓" => ("↓", "\uf019"),
            "\uE898" or "↑" => ("↑", "\uf093"),
            "\uE8B7" or "▤" => ("▤", "\uf07b"),
            "\uE8BD" or "☰" => ("☰", "\uf03a"),
            "\uE90F" or "⚙" => ("⚙", "\uf0ad"),
            "\uE946" or "ⓘ" => ("ⓘ", "\uf05a"),
            "\uE950" or "◈" => ("◈", "\uf2db"),
            "\uE9D5" or "☑" => ("☑", "\uf046"),
            "\uE9F5" or "◐" => ("◐", "\uf042"),
            "\uE8DA" or "▸" => ("▸", "\uf07c"),
            "\uE74A" or "▥" => ("▥", "\uf1f8"),
            "\uF3B1" or "↪" => ("↪", "\uf08b"),
            "Laptop" => ("▣", "\uf109"),
            "File" => ("▪", "\uf15b"),
            _ => ("ⓘ", "\uf05a")
        };
        return Nerd ? nerd : fallback;
    }
}
