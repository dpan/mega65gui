using Mega65Gui.Core.Device;
#if WINDOWS
using System.Windows.Input;
using KeyModifiers = System.Windows.Input.ModifierKeys;
using TextEvent = System.Windows.Input.TextCompositionEventArgs;
#else
using Avalonia.Input;
using TextEvent = Avalonia.Input.TextInputEventArgs;
#endif

namespace Mega65Gui.App.Views;

public partial class TerminalView
{
    private async void CaptureKeyDown(object? sender, KeyEventArgs e)
    {
        if (Vm is not { KeyboardActive: true } vm) return;
#if WINDOWS
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        var modifiers = Keyboard.Modifiers;
#else
        var key = e.Key;
        var modifiers = e.KeyModifiers;
#endif
        var shift = modifiers.HasFlag(KeyModifiers.Shift);
        var ctrl = modifiers.HasFlag(KeyModifiers.Control);
        var alt = modifiers.HasFlag(KeyModifiers.Alt);
        // AltGr reports as Ctrl+Alt; leave it to type its character (@, { … on many layouts).
        if ((ctrl ^ alt) && KeyChar(key) is { } c && KeyMatrix.ForChar(c) is { } plain)
        {
            e.Handled = true;
            await vm.PressAsync(KeyMatrix.With(plain, ctrl ? KeyMatrix.Ctrl : KeyMatrix.Alt));
            return;
        }

        SpecialKey? special = key switch
        {
            Key.Enter => SpecialKey.Return,
            Key.Back => SpecialKey.InstDel,
            Key.Left => SpecialKey.Left,
            Key.Right => SpecialKey.Right,
            Key.Up => SpecialKey.Up,
            Key.Down => SpecialKey.Down,
            Key.Home => shift ? SpecialKey.Clr : SpecialKey.Home,
            Key.Escape => SpecialKey.RunStop,
            Key.F1 => SpecialKey.F1, Key.F2 => SpecialKey.F2, Key.F3 => SpecialKey.F3, Key.F4 => SpecialKey.F4,
            Key.F5 => SpecialKey.F5, Key.F6 => SpecialKey.F6, Key.F7 => SpecialKey.F7, Key.F8 => SpecialKey.F8,
            Key.F9 => SpecialKey.F9, Key.F10 => SpecialKey.F10, Key.F11 => SpecialKey.F11, Key.F12 => SpecialKey.F12,
            Key.Tab => SpecialKey.Tab,
            Key.Scroll => SpecialKey.NoScroll,
            _ => null,
        };
        if (special is { } k)
        {
            e.Handled = true;
            await vm.PressAsync(KeyMatrix.For(k));
        }
    }

    private static char? KeyChar(Key key) => key switch
    {
        >= Key.A and <= Key.Z => (char)('a' + (key - Key.A)),
        >= Key.D0 and <= Key.D9 => (char)('0' + (key - Key.D0)),
        _ => null,
    };

    private async void CaptureTextInput(object? sender, TextEvent e)
    {
        if (Vm is not { KeyboardActive: true } vm) return;
        e.Handled = true;
        foreach (var c in e.Text ?? "")
            if (KeyMatrix.ForChar(c) is { } key) await vm.PressAsync(key);
    }
}
