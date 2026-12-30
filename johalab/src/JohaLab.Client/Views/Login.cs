using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;

namespace JohaLab.Client.Views;

/// <summary>Kirish. Kolbadagi suyuqlik ulanish bosqichlari bilan ko'tariladi.</summary>
public sealed class Login : Window
{
    static Login? me; readonly Mark mark = new(230) { Level = .12 }; readonly TextBox user = new(), pass = new() { PasswordChar = '•' }, server = new() { Watermark = "192.168.1.10" }; readonly TextBlock err = new() { TextWrapping = TextWrapping.Wrap, IsVisible = false }; readonly Button go; readonly StackPanel srv; double target = .3; readonly DispatcherTimer tm;
    public Login()
    {
        me = this; Title = "JohaLAB"; Icon = new WindowIcon(AssetLoader.Open(new Uri("avares://JohaLAB/Assets/johalab.ico"))); Width = 860; Height = 520; CanResize = false; WindowStartupLocation = WindowStartupLocation.CenterScreen; ExtendClientAreaToDecorationsHint = true; ExtendClientAreaChromeHints = ExtendClientAreaChromeHints.NoChrome; ExtendClientAreaTitleBarHeightHint = -1;
        var name = new TextBlock { FontFamily = new FontFamily("avares://JohaLAB/Assets/Fonts#Joha Display"), FontSize = 30, HorizontalAlignment = HorizontalAlignment.Center, Foreground = Brushes.White, Inlines = { new Avalonia.Controls.Documents.Run("Joha"), new Avalonia.Controls.Documents.Run("LAB") { Foreground = new SolidColorBrush(Color.Parse("#3FC0FF")) } } }; mark.HorizontalAlignment = HorizontalAlignment.Center; var left = new Border { Background = new LinearGradientBrush { StartPoint = new(0, 0, RelativeUnit.Relative), EndPoint = new(.6, 1, RelativeUnit.Relative), GradientStops = { new(Color.Parse("#0C1C5E"), 0), new(Color.Parse("#060D30"), 1) } }, Child = U.V(22, mark, name, new TextBlock { Text = Tr.T("Laboratoriya boshqaruv tizimi"), Foreground = new SolidColorBrush(Color.Parse("#A9BAEC")), HorizontalAlignment = HorizontalAlignment.Center }).At(HorizontalAlignment.Center) }; left.PointerPressed += (_, e) => BeginMoveDrag(e);
        user.Text = Cfg.S("login"); server.Text = Cfg.S("server"); go = U.Btn("Kirish", "", Try, "go"); go.HorizontalAlignment = HorizontalAlignment.Stretch; go.HorizontalContentAlignment = HorizontalAlignment.Center; go.Height = 38; err.Res(TextBlock.ForegroundProperty, "Crit"); srv = U.V(3, U.T("Server manzili", "lbl"), U.Cols("*,auto", server, U.Btn("Topish", "radio", Find).M(6))); srv.IsVisible = Cfg.S("server") == ""; var sw = U.Btn("Server sozlamasi", "", () => { srv.IsVisible = !srv.IsVisible; }, "link"); var x = new Button { Content = new Ico("x", 15), Width = 44, Height = 40, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top, HorizontalContentAlignment = HorizontalAlignment.Center }; x.Classes.Add("flat"); x.Click += (_, _) => App.Quit();
        var form = U.V(12, U.T("Xush kelibsiz", "h1"), U.V(3, U.T("Login", "lbl"), user), U.V(3, U.T("Parol", "lbl"), pass), srv, err, go, sw.At(HorizontalAlignment.Left)); form.Width = 300; form.At(HorizontalAlignment.Center); var rp = new Border { Child = new Panel { Children = { form, x } } }.Bg("Paper"); rp.PointerPressed += (_, e) => { if (e.Source is Border or Panel) BeginMoveDrag(e); }; Content = U.Cols("420,*", left, rp);
        KeyDown += (_, e) => { if (e.Key == Key.Enter) { U.Go(Try); e.Handled = true; } }; Opened += (_, _) => { if (user.Text == "") user.Focus(); else pass.Focus(); if (server.Text == "") U.Go(Find); }; tm = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) }; tm.Tick += (_, _) => { if (Math.Abs(mark.Level - target) > .002) mark.Level += (target - mark.Level) * .14; }; tm.Start(); Closed += (_, _) => { tm.Stop(); if (me == this) me = null; };
    }
    public static void Say(string t) { if (me != null) Dispatcher.UIThread.Post(() => me.Fail(t)); }
    void Fail(string t) { err.Text = t; err.IsVisible = t != ""; target = .3; }
    async Task Find() { srv.IsVisible = true; var L = await Net.Discover(); if (L.Count == 0) { if (server.Text == "") Fail("Tarmoqda JohaLAB serveri topilmadi. Server kompyuteri IP manzilini kiriting."); return; } server.Text = L[0].S("ip") + (L[0].L("port") != 47100 ? ":" + L[0].L("port") : ""); Fail(""); if (L.Count > 1) { var m = new ContextMenu(); foreach (var s in L) { var i = new MenuItem { Header = $"{s.S("lab")} ({s.S("name")}, {s.S("ip")})" }; i.Click += (_, _) => server.Text = s.S("ip"); m.Items.Add(i); } m.Open(server); } }
    async Task Try()
    {
        Fail(""); var h = (server.Text ?? "").Trim(); if (h == "") { srv.IsVisible = true; Fail("Server manzilini kiriting"); return; } if (user.Text is not { Length: > 0 } || pass.Text is not { Length: > 0 }) { Fail("Login va parolni kiriting"); return; } target = .45; Net.Connect(h);
        try { await Net.Login(user.Text.Trim(), pass.Text); }
        catch (NetError e) when (e.Code == "cert") { target = .3; if (await Dlg2("Server almashgan", "Bu manzildagi server avval eslab qolinganidan boshqa. Server qayta o'rnatilgan bo'lsa davom eting, aks holda administratorga ayting.\n\nYangi iz: " + Net.SeenPrint[..16], "Yangi serverga ishonish")) { Net.Trust(); await Try(); } return; }
        catch (NetError e) { Fail(e.Message); if (e.Code == "net") srv.IsVisible = true; return; }
        if (Net.KnownPrint == "") Net.Trust(); Cfg.Put("login", user.Text.Trim()); Cfg.Put("server", h); target = .8; if (Net.Me.B("must")) { if (!await ChangePass(this, true)) { Fail("Davom etish uchun yangi parol qo'ying"); return; } } await Net.LoadBoot(); target = 1; await Task.Delay(330); Net.StartEvents(); var s = new Shell(); if (Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime d) d.MainWindow = s; s.Show(); if (Net.OldVer != "") Shell.Say($"Serverdagi versiya {Net.OldVer}, bu kompyuterda {typeof(Net).Assembly.GetName().Version!.ToString(3)}. Yangi o'rnatgichni shu kompyuterda ham ishga tushiring.", true); Close();
    }
    async Task<bool> Dlg2(string t, string x, string y) { var d = new Dlg(t, U.Tx(x, "wrap"), 460); d.Cancel().Main(y, () => Task.FromResult(true)); await d.ShowDialog(this); return d.Ok; }
    /// <summary>Tayyor hisob paroli: birinchi hafta eslatiladi, keyin server majburiy qiladi.</summary>
    public static async Task Soft(int days) { var d = new Dlg("Parolni almashtiring", U.V(10, U.Tx(Net.Me.S("name") + " hisobi hali boshlang'ich parolda.", "h3 wrap"), U.Tx($"Bu parol qo'llanmada yozilgan, uni boshqalar ham biladi. Yana {days} kun shu parol bilan kirish mumkin, keyin almashtirish majburiy bo'ladi.", "wrap sub")), 460, icon: "key-round"); d.Cancel("Keyinroq").Main("Hozir almashtirish", () => Task.FromResult(true), "key-round"); if (await d.Open()) await ChangePass(Shell.Me, false); }
    public static async Task<bool> ChangePass(Control? at, bool must)
    {
        var f = new Form(1).Text("old", "Joriy parol", 1, true, "", true).Text("p1", "Yangi parol", 1, true, "", true).Text("p2", "Yangi parolni takrorlang", 1, true, "", true); var d = new Dlg("Parolni almashtirish", U.V(12, must ? U.T("Bu vaqtinchalik parol. Ishni boshlash uchun o'zingizning parolingizni qo'ying.", "wrap sub") : null, f), 420, icon: "key-round"); d.Cancel().Main("Saqlash", async () => { var r = f.Get(); if (r.S("p1") != r.S("p2")) { d.Flash("Yangi parollar bir xil emas"); return false; } try { await Net.C("auth.password", "old", r.S("old"), "pass", r.S("p1")); } catch (NetError e) { d.Flash(e.Message); return false; } Net.PassChanged(r.S("p1")); return true; }); if (at is Window w) { await d.ShowDialog(w); return d.Ok; } return await d.Open(at);
    }
}
