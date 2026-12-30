// Ekransiz sinov: haqiqiy mijoz kodi haqiqiy serverga ulanib, oynalarni ochadi va suratga oladi.
// Ishlatish: JohaLab.Shots <server> <papka> [kalitlar vergul bilan] [Light|Dark] [login] [parol] [eni] [bo'yi]
using Avalonia; using Avalonia.Controls; using Avalonia.Headless; using Avalonia.Input; using Avalonia.Media; using Avalonia.Threading; using Avalonia.VisualTree; using JohaLab; using JohaLab.Client; using JohaLab.Client.Views;
var dir = args[1]; Directory.CreateDirectory(dir); Cfg.Dir = Path.Combine(dir, "cfg"); if (Directory.Exists(Cfg.Dir)) Directory.Delete(Cfg.Dir, true); var keys = args.Length > 2 && args[2] != "" ? args[2].Split(',') : Array.Empty<string>(); string A(int i, string d) => args.Length > i && args[i] != "" ? args[i] : d; double W = double.Parse(A(6, "1440")), H = double.Parse(A(7, "860"));
AppBuilder.Configure<App>().UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).With(new FontManagerOptions { DefaultFamilyName = "avares://JohaLAB/Assets/Fonts#Joha Text" }).SetupWithoutStarting();
int bad = 0; var cts = new CancellationTokenSource(); Shell.OnSay = (t, b) => { if (b) bad++; Console.WriteLine((b ? "  !! " : "  .. ") + t.Replace("\n", " | ")); };
Dispatcher.UIThread.Post(async () => { try { App.Theme(A(3, "Light")); if (Environment.GetEnvironmentVariable("TIL") is { Length: > 0 } tl) Tr.Lang = tl; await Script(); } catch (Exception e) { bad++; Console.WriteLine("XATO " + e); } finally { cts.Cancel(); } }); Dispatcher.UIThread.MainLoop(cts.Token);
var lf = Path.Combine(Cfg.Dir, "xato.log"); if (File.Exists(lf)) { Console.WriteLine("---- xato.log ----\n" + string.Join("\n", File.ReadAllText(lf).Split("\n\n").Select(x => string.Join("\n", x.Split('\n').Take(6))).Distinct().Take(12))); } Console.WriteLine(bad == 0 ? "xatosiz" : bad + " ta xato"); return bad;

async Task Settle(int ms = 350) { await Task.Delay(ms); AvaloniaHeadlessPlatform.ForceRenderTimerTick(3); await Task.Delay(20); }
void Shot(Window w, string name) { AvaloniaHeadlessPlatform.ForceRenderTimerTick(2); var f = w.CaptureRenderedFrame(); f?.Save(Path.Combine(dir, name + ".png")); }
async Task Script()
{
    Net.Connect(args[0]); if (keys.Contains("login")) { var l = new Login(); l.Show(); await Settle(2600); Shot(l, "login-topildi"); void Do(string m, params object?[] p) => typeof(Login).GetMethod(m, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(l, p); Do("Busy", "Simli va Wi-Fi tarmoqda qidirilmoqda"); await Settle(200); Shot(l, "login-qidiruv"); Do("Ask", true); await Settle(300); Shot(l, "login-qolda"); l.Close(); if (keys.Length == 1) return; }
    await Net.Login(A(4, "admin"), A(5, "JohaLab2026")); Net.Trust(); await Net.LoadBoot(); Net.StartEvents(); var s = new Shell { WindowState = WindowState.Normal, Width = W, Height = H }; s.Show(); await Settle(700); var all = Shell.Modules.SelectMany(m => m.Items).Select(i => i.Key).ToList(); if (keys.Length == 0 || keys.Contains("dash") || keys[0] == "hamma") Shot(s, "00-" + (keys.Length > 0 && keys[0] == "hamma" ? "kirish" : "dash"));
    int n = 0; foreach (var k in all) { n++; if (keys.Length > 0 && !keys.Contains(k) && keys[0] != "hamma") continue; Console.WriteLine(k); var t = System.Diagnostics.Stopwatch.StartNew(); var v = Shell.Go(k); if (v == null) continue; await Settle(450); await First(v); await Settle(450); Shot(s, $"{n:00}-{k}"); }
    foreach (var k in keys.Where(k => k.StartsWith("x-"))) { Console.WriteLine(k); await Scen.Run(k, s, Settle, Shot); }
}
// har oynada birinchi qatorni tanlaydi, shunda o'ngdagi tafsilotlar ham ko'rinadi
static async Task First(Control v) { var g = v.GetVisualDescendants().OfType<JGrid>().FirstOrDefault(x => x.IsEffectivelyVisible && x.Items.Count > 0); if (g != null) g.Select(r => true); await Task.CompletedTask; }

