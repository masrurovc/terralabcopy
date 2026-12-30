using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Styling;
using JohaLab.Client.Views;

namespace JohaLab.Client;

public partial class App : Application
{
    public override void Initialize() { AvaloniaXamlLoader.Load(this); Cfg.Load(); Tr.Lang = Cfg.S("lang", "uz"); Skin.Apply(Cfg.S("skin", "blue")); Skin.Font(Cfg.S("font")); JGrid.Dens = Val.D(Cfg.S("dens", "1")) ?? 1; Theme(Cfg.S("theme", "Light")); }
    public static void Theme(string t) { if (Current != null) Current.RequestedThemeVariant = t == "Dark" ? ThemeVariant.Dark : t == "Auto" ? ThemeVariant.Default : ThemeVariant.Light; U.Later(Shell.Repaint, 30); }
    public static bool IsDark => Current?.ActualThemeVariant == ThemeVariant.Dark;
    public override void OnFrameworkInitializationCompleted() { if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d) { d.ShutdownMode = ShutdownMode.OnExplicitShutdown; d.MainWindow = new Login(); d.MainWindow.Show(); } base.OnFrameworkInitializationCompleted(); }
    public static void Quit() { if (Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime d) d.Shutdown(); }
    public static void LogErr(Exception e) { try { Directory.CreateDirectory(Cfg.Dir); File.AppendAllText(Path.Combine(Cfg.Dir, "xato.log"), $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {e}\n\n"); } catch { } }
}

public static class Program
{
    [STAThread]
    public static void Main(string[] a)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, e) => App.LogErr(e.ExceptionObject as Exception ?? new Exception("?")); TaskScheduler.UnobservedTaskException += (_, e) => { App.LogErr(e.Exception); e.SetObserved(); };
        for (int i = 0; i < a.Length; i++) { if (a[i].StartsWith("--server=")) { Cfg.Load(); Cfg.Put("server", a[i][9..]); } if (a[i].StartsWith("--profile=")) { Cfg.Dir = Path.Combine(Cfg.Dir, a[i][10..]); } }
        try { Build().StartWithClassicDesktopLifetime(a); } catch (Exception e) { App.LogErr(e); throw; }
    }
    public static AppBuilder Build() => AppBuilder.Configure<App>().UsePlatformDetect().With(new Win32PlatformOptions { RenderingMode = new[] { Win32RenderingMode.AngleEgl, Win32RenderingMode.Software } }).With(new FontManagerOptions { DefaultFamilyName = "avares://JohaLAB/Assets/Fonts#Joha Text", FontFallbacks = new[] { new FontFallback { FontFamily = new FontFamily("Segoe UI") } } });
}
