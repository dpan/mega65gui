using Avalonia.VisualTree;
using Avalonia.Platform.Storage;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Mega65Gui.App.Services;
using Mega65Gui.App.ViewModels;

namespace Mega65Gui.App;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (args is ["--version"])
        {
            Console.WriteLine($"MEGA65 GUI {typeof(Program).Assembly.GetName().Version}");
            return 0;
        }

        return AppBuilder.Configure<App>().UsePlatformDetect()
            // Keep X11 tooltips and menus inside the window so tiling rules cannot resize them.
            .With(new X11PlatformOptions { OverlayPopups = true })
            .LogToTrace().StartWithClassicDesktopLifetime(args);
    }
}

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var services = new AppServices();
            services.Tools.Discover();
            var main = new MainWindow();
            if (OperatingSystem.IsMacOS())
            {
                using var downloads = DesktopUi.Modal(() => main.StorageProvider.TryGetWellKnownFolderAsync(WellKnownFolder.Downloads));
                if (downloads?.TryGetLocalPath() is { } path) services.DownloadsFolder = path;
            }
            var vm = new MainViewModel(services);
            main.DataContext = vm;
            Avalonia.Media.TextOptions.SetTextRenderingMode(main, Avalonia.Media.TextRenderingMode.Antialias);
            desktop.MainWindow = main;
            var args = desktop.Args ?? [];
            var render = Array.IndexOf(args, "--render-pages");
            if (render >= 0) System.Diagnostics.Trace.Listeners.Add(new System.Diagnostics.TextWriterTraceListener(Console.Error));
            main.Opened += async (_, _) =>
            {
                if (render >= 0 && render + 1 < args.Length)
                {
                    await vm.Selected.OnShownAsync();
                    try { await RenderAsync(main, vm, args[render + 1], args.Contains("--expand-help")); desktop.Shutdown(); }
                    catch (Exception ex) { Console.Error.WriteLine(ex); desktop.Shutdown(1); }
                    return;
                }
                await vm.StartAsync();
            };
            var closing = false;
            main.Closing += async (_, e) =>
            {
                if (closing) return;
                if (main.PromptLayer.Child is Prompt prompt)
                {
                    e.Cancel = true;
                    prompt.Cancel();
                    return;
                }
                if (services.DeviceGate.Current is { } operation && services.ServedDisk is null)
                {
                    e.Cancel = true;
                    MessageBox.Show(main, $"Wait for {operation} to finish before quitting.", "MEGA65 busy", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                e.Cancel = true;
                await vm.Terminal.OnHiddenAsync();
                await vm.CardBrowser.OnHiddenAsync();
                await services.StopServingDiskAsync();
                closing = true;
                Dispatcher.UIThread.Post(main.Close);
            };
        }
        base.OnFrameworkInitializationCompleted();
    }

    private static async Task RenderAsync(Window window, MainViewModel vm, string path, bool expandHelp)
    {
        static async Task WaitForPageAsync(PageViewModel page)
        {
            await Task.Delay(300);
            for (var n = 0; n < 100 && page.IsBusy; n++) await Task.Delay(200);
        }

        Directory.CreateDirectory(path);
        foreach (var page in vm.Pages)
        {
            vm.Selected = page;
            await WaitForPageAsync(page);
            if (page is CatalogueViewModel catalogue)
            {
                catalogue.SelectedFile = catalogue.Results.FirstOrDefault(f => f.Title.Contains("Release Package (mega65r6)"));
                await WaitForPageAsync(page);
            }
            if (expandHelp)
            {
                foreach (var help in window.GetVisualDescendants().OfType<Expander>().Where(e => e.Classes.Contains("PageHelp")).ToArray())
                    help.IsExpanded = true;
                await Task.Delay(150);
            }
            // Match the WPF reference client area regardless of compositor tiling.
            var size = new PixelSize(1269, 1394);
            var root = (Control)window.Content!;
            root.Measure(size.ToSize(1));
            root.Arrange(new Rect(size.ToSize(1)));
            using var image = new RenderTargetBitmap(size);
            image.Render(root);
            image.Save(Path.Combine(path, page.GetType().Name + ".png"), new PngBitmapEncoderOptions());
            Console.WriteLine(page.Title);
        }
    }
}

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();
}
