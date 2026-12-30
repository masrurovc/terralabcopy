using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace JohaLab.Client;

/// <summary>Qisqa harakatlar: foydalanuvchi amaliga javob beradi, ishni to'xtatmaydi. Sozlamadan yoki Windows'ning «animatsiyasiz» rejimida o'chadi.</summary>
public static class Anim
{
    [DllImport("user32.dll")] static extern bool SystemParametersInfoW(uint a, uint p, ref int v, uint f);
    static readonly bool sys = !OperatingSystem.IsWindows() || Sys(); static bool Sys() { try { int v = 1; return !SystemParametersInfoW(0x1042, 0, ref v, 0) || v != 0; } catch { return true; } }
    public static bool On => sys && Cfg.S("anim", "1") != "0"; public static double Out(double t) => 1 - Math.Pow(1 - t, 3);
    /// <summary>step 0 dan 1 gacha chaqiriladi. Qaytgan amal harakatni darhol yakunlaydi.</summary>
    public static Action Run(Control at, double ms, Action<double> step, Action? done = null)
    {
        var top = TopLevel.GetTopLevel(at); if (!On || top == null) { step(1); done?.Invoke(); return () => { }; } bool end = false; TimeSpan? t0 = null; void Fin() { if (end) return; end = true; step(1); done?.Invoke(); }
        void F(TimeSpan t) { if (end) return; t0 ??= t; double k = (t - t0.Value).TotalMilliseconds / ms; if (k >= 1 || TopLevel.GetTopLevel(at) == null) { Fin(); return; } step(Out(k)); top.RequestAnimationFrame(F); } step(0); top.RequestAnimationFrame(F); DispatcherTimer.RunOnce(Fin, TimeSpan.FromMilliseconds(ms * 2 + 120)); return Fin;
    }
    /// <summary>Oyna almashganda: ozgina siljib, tiniqlashadi.</summary>
    public static void Enter(Control c, double dx = 0, double dy = 7, double ms = 150) { if (!On) { c.Opacity = 1; c.RenderTransform = null; return; } var tr = new TranslateTransform(dx, dy); c.RenderTransform = tr; Run(c, ms, k => { c.Opacity = .25 + .75 * k; tr.X = dx * (1 - k); tr.Y = dy * (1 - k); }, () => { c.Opacity = 1; c.RenderTransform = null; }); }
    public static void Pop(Control c, double ms = 140) { if (!On) return; var s = new ScaleTransform(.975, .975); c.RenderTransformOrigin = RelativePoint.Center; c.RenderTransform = s; Run(c, ms, k => { c.Opacity = k; s.ScaleX = s.ScaleY = .975 + .025 * k; }, () => { c.Opacity = 1; c.RenderTransform = null; }); }
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<TextBlock, object> num = new();
    /// <summary>Summa yangisiga silliq o'tadi, ko'z qayerda o'zgarganini ko'radi.</summary>
    public static void Money(TextBlock t, long v, string tail = "") { long a = num.TryGetValue(t, out var o) ? (long)o : 0; num.Remove(t); num.Add(t, v); if (a == v || !On) { t.Text = Fmt.Money(v) + tail; return; } Run(t, 220, k => { if (num.TryGetValue(t, out var c) && (long)c != v) return; t.Text = Fmt.Money(k >= 1 ? v : (long)(a + (v - a) * k)) + tail; }); }
}
