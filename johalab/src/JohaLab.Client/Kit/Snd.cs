using System.Runtime.InteropServices;

namespace JohaLab.Client;

/// <summary>Skaner ovozi: bitta baland signal qabul qilindi, ikkita past signal xato degani. Ekranga qaramay ishlash uchun.</summary>
public static class Snd
{
    [DllImport("kernel32.dll")] static extern bool Beep(uint f, uint ms); public static string Last = "";
    static void Go(string k, params (uint f, uint ms)[] t) { Last = k; if (!OperatingSystem.IsWindows() || Cfg.S("sound", "1") == "0") return; Task.Run(() => { try { foreach (var (f, ms) in t) if (f == 0) Thread.Sleep((int)ms); else Beep(f, ms); } catch { } }); }
    public static void Ok() => Go("ok", (1800, 90)); public static void Bad() => Go("bad", (420, 200), (0, 60), (420, 260));
}
