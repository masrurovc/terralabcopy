using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using JohaLab.Client.Views;

namespace JohaLab.Client;

/// <summary>Dastur ichidagi PDF ko'ruvchi: kattalashtirish, sahifalar, matn qidirish, burish, nusxalash, chop etish, saqlash va yuborish. Natija blanki, hisobot va biriktirilgan fayllar shu yerda ochiladi.</summary>
public sealed class PdfView : UserControl
{
    public string Kind = "blank", Name_ = "Natija"; public Func<Task>? Printed, SendTo; public Func<string, Task<byte[]>>? Lang; public Dlg? Host; /// <summary>Asosiy tugma savolsiz shu ishni bajaradi (natija berish oynasi); yonidagi kichik tugma printer va sahifalarni tanlatadi.</summary>
    public Func<Task>? Quick; readonly Button more; public bool HasFile => f != null;
    PdfFile? f; readonly StackPanel pages = new() { Spacing = 14, Margin = new(16) }; readonly ScrollViewer sv; readonly TextBlock pg = U.Tx("", "sub"), zt = U.Tx("", "sub"), hitT = U.Tx("", "dim"), no = U.T("", "sub wrap"); readonly TextBox q; readonly WrapPanel bar = new(), right = new() { HorizontalAlignment = HorizontalAlignment.Right }; string fit = "w"; double z = 1; int rot, hit = -1, ver; List<(int page, List<(double x, double y, double w, double h)> box)> hits = new(); readonly Button print, save; Button? send; ComboBox? langs; /// <summary>Asboblar qatorining chap tomoni: oyna o'z tanlovini qo'yadi (masalan blank tili).</summary>
    public readonly StackPanel Slot = new() { Orientation = Orientation.Horizontal, Spacing = 6 };
    readonly bool compact;
    public PdfView(bool compact = false)
    {
        this.compact = compact; Focusable = true; sv = new ScrollViewer { Content = new Panel { Children = { no, pages } }, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto }.Res(ScrollViewer.BackgroundProperty, "Tray"); no.TextAlignment = TextAlignment.Center; no.Margin = new(24, 60); no.IsVisible = false; sv.ScrollChanged += (_, _) => See(); sv.SizeChanged += (_, _) => { if (fit != "") Fit(); };
        Button B(string ic, string tip, Action go) { var b = new Button { Content = new Ico(ic, 16), Width = 34, Padding = new(0), HorizontalContentAlignment = HorizontalAlignment.Center }; b.Classes.Add("flat"); b.Tip(tip); b.Click += (_, _) => go(); return b; }
        q = new TextBox { Width = 170, Watermark = Tr.T("Matnni qidirish"), InnerLeftContent = new Ico("search", 14).M(8) }; var dq = U.Debounce(Seek, 220); q.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) dq(); }; q.KeyDown += (_, e) => { if (e.Key == Key.Enter) { Next(e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1); e.Handled = true; } if (e.Key == Key.Escape && q.Text != "") { q.Text = ""; e.Handled = true; } };
        zt.MinWidth = 44; zt.TextAlignment = TextAlignment.Center; pg.MinWidth = 46; pg.TextAlignment = TextAlignment.Center; var zg = U.H(0, B("zoom-out", "Kichraytirish (Ctrl −)", () => Zoom(-1)), zt, B("zoom-in", "Kattalashtirish (Ctrl +)", () => Zoom(1)), B("scan-line", "Eniga moslash (Ctrl 0)", () => { fit = "w"; Fit(); }), B("maximize-2", "Butun sahifa", () => { fit = "p"; Fit(); }));
        var pn = U.H(0, B("chevron-up", "Oldingi sahifa (PageUp)", () => Page(-1)), pg, B("chevron-down", "Keyingi sahifa (PageDown)", () => Page(1))); bar.Children.Add(zg.M(0, 0, 8)); bar.Children.Add(pn.M(0, 0, 8)); if (!compact) { bar.Children.Add(U.H(4, q, hitT).M(0, 0, 8)); bar.Children.Add(B("rotate-ccw", "Burish", () => { rot = (rot + 3) % 4; Build(); })); bar.Children.Add(B("copy", "Sahifa matnini nusxalash", Copy)); }
        save = U.Btn("PDF saqlash", "file-down", Save, "", "Ctrl+S"); print = U.Btn("Chop etish", "printer", () => Quick != null ? Quick() : PrintAsk(), "go", "Ctrl+P"); more = U.Btn("", "settings-2", PrintAsk, "", "Printer, nusxa va sahifalarni tanlab chop etish"); more.IsVisible = false; if (!compact) { right.Children.Add(save.M(0, 0, 6)); right.Children.Add(print); right.Children.Add(more.M(4)); AttachedToVisualTree += (_, _) => more.IsVisible = Quick != null; }
        var head = new Border { Padding = new(10, 7), Child = compact ? bar : U.V(6, U.Cols("*,auto", Slot, right), bar) }.Bg("Paper").Ln("Line", new Thickness(0, 0, 0, 1)); Content = U.Rows("auto,*", head, sv); AddHandler(KeyDownEvent, Keys, Avalonia.Interactivity.RoutingStrategies.Tunnel); sv.AddHandler(PointerWheelChangedEvent, (_, e) => { if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) { Zoom(e.Delta.Y > 0 ? 1 : -1); e.Handled = true; } }, Avalonia.Interactivity.RoutingStrategies.Tunnel); DetachedFromVisualTree += (_, _) => { if (Host != null) Free(); };
    }
    /// <summary>Hujjatni xotiradan bo'shatadi: oyna yopilganda.</summary>
    public void Free() { ver++; f?.Dispose(); f = null; }
    void Keys(object? s, KeyEventArgs e) { bool c = e.KeyModifiers.HasFlag(KeyModifiers.Control); e.Handled = true; if (c && e.Key == Key.P) U.Go(Quick ?? PrintAsk, this); else if (c && e.Key == Key.S) U.Go(Save, this); else if (c && e.Key == Key.F && !compact) { q.Focus(); q.SelectAll(); } else if (c && e.Key is Key.OemPlus or Key.Add && c) Zoom(1); else if (c && e.Key is Key.OemMinus or Key.Subtract && c) Zoom(-1); else if (c && e.Key is Key.D0 or Key.NumPad0 && c) { fit = "w"; Fit(); } else if (e.Key == Key.PageDown) Page(1); else if (e.Key == Key.PageUp) Page(-1); else if (e.Key == Key.F9 && !compact) U.Go(Quick ?? PrintAsk, this); else e.Handled = false; }
    /// <summary>Matn: hujjat yo'qligida nima qilish kerakligi.</summary>
    public void Text(string t) { ver++; f?.Dispose(); f = null; pages.Children.Clear(); no.Text = Tr.T(t); no.IsVisible = true; pg.Text = zt.Text = ""; print.IsEnabled = save.IsEnabled = more.IsEnabled = false; if (send != null) send.IsEnabled = false; }
    public async Task Load(byte[] pdf)
    {
        int me = ++ver; var n = await Task.Run(() => new PdfFile(pdf)); if (me != ver) { n.Dispose(); return; } f?.Dispose(); f = n; no.IsVisible = false; print.IsEnabled = save.IsEnabled = more.IsEnabled = true; rot = 0; hits.Clear(); hit = -1; hitT.Text = ""; if (langs == null && Lang != null && !compact) { var LL = new[] { ("", Views.IssuePage.Main_()), ("uz", "O'zbekcha"), ("ru", "Русский"), ("en", "English") }; langs = new ComboBox { ItemsSource = LL.Select(l => Tr.T(l.Item2)).ToList(), SelectedIndex = 0, Width = 140 }; langs.SelectionChanged += (_, _) => { if (langs.SelectedIndex >= 0) U.Go(async () => await Load(await Lang(LL[langs.SelectedIndex].Item1)), this); }; Slot.Children.Add(langs); } if (send == null && SendTo != null && !compact) { send = U.Btn("Yuborish", "send", async () => await SendTo(), "", "Telegram, SMS yoki pochta"); right.Children.Insert(right.Children.IndexOf(print), send.M(0, 0, 6)); } if (send != null) send.IsEnabled = true; Build();
    }
    public byte[]? Data => f?.Data; public bool CanPrint { set { print.IsVisible = value; if (!value) more.IsVisible = false; } }
    void Build() { pages.Children.Clear(); if (f == null) return; for (int i = 0; i < f.Pages.Count; i++) pages.Children.Add(new Sheet(this, i)); Fit(); if (hits.Count > 0) Seek(); }
    (double w, double h) Size(int i) { var (w, h) = f!.Pages[i]; return rot % 2 == 1 ? (h, w) : (w, h); }
    void Fit() { if (f == null) return; double w = Enumerable.Range(0, f.Pages.Count).Max(i => Size(i).w), h = Size(Cur).h, vw = Math.Max(100, sv.Bounds.Width - 50), vh = Math.Max(100, sv.Bounds.Height - 36); if (fit == "w") z = Math.Clamp(vw / w, .2, w < 260 ? 2.4 : 1.9); else if (fit == "p") z = Math.Clamp(Math.Min(vw / w, vh / h), .15, 3); Lay(); }
    static readonly double[] Steps = { .25, .33, .5, .67, .75, .9, 1, 1.1, 1.25, 1.5, 1.75, 2, 2.5, 3, 4 }; void Zoom(int d) { double n = d > 0 ? Steps.FirstOrDefault(s => s > z + .01, 4) : Steps.LastOrDefault(s => s < z - .01, .25); double k = sv.Extent.Height > 0 ? sv.Offset.Y / sv.Extent.Height : 0; fit = ""; z = n; Lay(); U.Later(() => sv.Offset = new(sv.Offset.X, k * sv.Extent.Height), 20); }
    void Lay() { foreach (var s in pages.Children.OfType<Sheet>()) { var (w, h) = Size(s.I); s.Width = Math.Round(w * z); s.Height = Math.Round(h * z); s.Drop(); } zt.Text = $"{z * 100:0}%"; U.Later(See, 15); }
    int Cur { get { double y = sv.Offset.Y + sv.Viewport.Height * .35; int i = 0; foreach (var s in pages.Children.OfType<Sheet>()) if (s.Bounds.Y <= y) i = s.I; return i; } }
    void See() { if (f == null) return; double a = sv.Offset.Y - 300, b = sv.Offset.Y + sv.Viewport.Height + 300; foreach (var s in pages.Children.OfType<Sheet>()) if (s.Bounds.Bottom >= a && s.Bounds.Y <= b) s.Need(); else s.Drop(); pg.Text = $"{Cur + 1} / {f.Pages.Count}"; }
    void Page(int d) { var L = pages.Children.OfType<Sheet>().ToList(); if (L.Count == 0) return; var s = L[Math.Clamp(Cur + d, 0, L.Count - 1)]; sv.Offset = new(sv.Offset.X, Math.Max(0, s.Bounds.Y - 10)); }
    void Seek() { hits = f == null ? new() : f.Find(q.Text ?? ""); hit = hits.Count > 0 ? 0 : -1; Mark(); }
    void Next(int d) { if (hits.Count == 0) return; hit = (hit + d + hits.Count) % hits.Count; Mark(); }
    void Mark() { hitT.Text = (q.Text ?? "").Trim().Length < 2 ? "" : hits.Count == 0 ? Tr.T("topilmadi") : $"{hit + 1} / {hits.Count}"; foreach (var s in pages.Children.OfType<Sheet>()) s.InvalidateVisual(); if (hit >= 0 && pages.Children.OfType<Sheet>().FirstOrDefault(s => s.I == hits[hit].page) is { } t) { double y = t.Bounds.Y + hits[hit].box[0].y * z; if (y < sv.Offset.Y + 20 || y > sv.Offset.Y + sv.Viewport.Height - 60) sv.Offset = new(sv.Offset.X, Math.Max(0, y - sv.Viewport.Height / 3)); } }
    async void Copy() { if (f == null) return; var t = f.Text(Cur); if (t.Trim() == "") { Shell.Say("Bu sahifada matn yo'q, faqat rasm"); return; } if (TopLevel.GetTopLevel(this)?.Clipboard is { } c) await c.SetTextAsync(t); Shell.Say("Sahifa matni nusxalandi"); }
    public async Task Save() { if (f != null) await Printer.SaveAs(f.Data, Name_ + ".pdf"); }

    // ---- chop etish: printer, nusxa va sahifalar ----
    public async Task PrintAsk()
    {
        if (f == null) return; var r = Printer.For(Kind); var L = new List<(string v, string t, Route r)>(); void Add(Route x) { var k = x.St + "|" + x.Printer; if (x.Printer != "" && L.All(z => z.v != k)) L.Add((k, x.St > 0 ? $"{x.Printer} ({x.StName})" : x.Printer, x)); } Add(r); foreach (var n in Printer.All()) Add(new(r.Kind, n, 0, "", "", 1, Printer.PropsOf(n), "")); try { foreach (var s in (await Net.L("pc.list")).Where(s => s.B("online") && s.L("id") != Station.Id)) foreach (var p in s.Rs("found").Where(p => p.S("type") != "file")) Add(new(r.Kind, p.S("name"), s.L("id"), s.S("name"), "", 1, Printer.PropsOf(p.S("name"), s.R("printers")?.R(p.S("name")) ?? new()), "")); } catch (NetError) { }
        if (L.Count == 0) { if (OperatingSystem.IsWindows()) throw new JohaException("Bu kompyuterda printer o'rnatilmagan. Windows sozlamasida printerni qo'shing yoki PDF saqlang."); L.Add(("0|PDF", "PDF", new(r.Kind, "PDF", 0, "", "", 1, new(), ""))); }
        var fm = new Form(2).Combo("p", "Printer", L.Select(x => (x.v, x.t)), 2).Num("n", "Nusxa").Combo("w", "Sahifalar", new[] { ("a", Tr.F($"Hammasi ({f.Pages.Count})")), ("c", Tr.F($"Faqat shu sahifa ({Cur + 1})")), ("r", "Tanlangan sahifalar") }).Text("r", "Sahifa raqamlari", 2, false, "1-2, 4").Check("keep", "Shu printerni bu qog'oz uchun eslab qol").Set(Rec.Of("p", L[0].v, "n", r.Copies, "w", "a")); void Vis() => fm.Show("r", Val.S(fm["w"]) == "r"); fm.Changed = Vis; Vis(); var d = new Dlg("Chop etish", fm, 460, icon: "printer"); d.Cancel().Main("Chop etish", async () => { var x = L.First(z => z.v == Val.S(fm["p"])).r; List<int>? ps = Val.S(fm["w"]) switch { "c" => new() { Cur }, "r" => Range(Val.S(fm["r"]), f.Pages.Count), _ => null }; if (Val.B(fm["keep"])) await MyPrinters.Keep(Kind, x); await Printer.Print(f, Kind, Name_, (int)Math.Clamp(Val.L(fm["n"]), 1, 99), x, ps); return true; }, "printer"); if (await d.Open(this)) { if (Printed != null) await Printed(); Shell.Say("Chop etishga yuborildi"); Host?.Close(true); }
    }
    static List<int> Range(string s, int n) { var L = new List<int>(); foreach (var p in s.Split(',', ' ', ';')) { var m = p.Trim().Split('-'); if (m[0] == "") continue; int a = (int)Val.L(m[0]), b = m.Length > 1 ? (int)Val.L(m[1]) : a; if (a < 1 || b < a || b > n) throw new JohaException($"Sahifa raqami 1 dan {n} gacha bo'lsin"); for (int i = a; i <= b; i++) if (!L.Contains(i - 1)) L.Add(i - 1); } return L.Count > 0 ? L : throw new JohaException("Sahifa raqamlarini yozing, masalan: 1-2, 4"); }

    /// <summary>Bitta sahifa. Rasmi faqat ko'ringanda chiziladi, uzoqdagisi xotiradan bo'shatiladi.</summary>
    sealed class Sheet : Control
    {
        readonly PdfView v; public readonly int I; Bitmap? img; double at; bool busy; public Sheet(PdfView v, int i) { this.v = v; I = i; HorizontalAlignment = HorizontalAlignment.Center; }
        public void Drop() { if (img == null) return; if (Math.Abs(at - v.z) > .001 || !IsEffectivelyVisible) { at = 0; } }
        public async void Need() { if (busy || v.f is not { } f || img != null && Math.Abs(at - v.z) < .001) return; busy = true; double z = v.z, sc = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1; int r = v.rot; try { var b = await Task.Run(() => { using var s = f.Render(I, Math.Clamp(72 * z * sc, 30, 420), r); return new Bitmap(Avalonia.Platform.PixelFormat.Bgra8888, Avalonia.Platform.AlphaFormat.Premul, s.GetPixels(), new PixelSize(s.Width, s.Height), new Vector(96, 96), s.RowBytes); }); if (v.f == f) { img = b; at = z; InvalidateVisual(); } } catch (JohaException) { } finally { busy = false; } if (v.f != null && Math.Abs(at - v.z) > .001) U.Later(v.See, 30); }
        public override void Render(DrawingContext c)
        {
            var r = new Rect(Bounds.Size); c.DrawRectangle(Brushes.White, null, r, 0, 0, BoxShadows.Parse("0 1 6 0 #2A000A30")); if (img != null) { using (c.PushRenderOptions(new RenderOptions { BitmapInterpolationMode = BitmapInterpolationMode.HighQuality })) c.DrawImage(img, r); }
            if (v.hits.Count > 0 && v.rot == 0) for (int i = 0; i < v.hits.Count; i++) if (v.hits[i].page == I) foreach (var (x, y, w, h) in v.hits[i].box) c.FillRectangle(new SolidColorBrush(Color.Parse(i == v.hit ? "#80FF9A1F" : "#55FFE14D")), new Rect(x * v.z - 1, y * v.z - 1, w * v.z + 2, h * v.z + 2));
        }
    }
}
