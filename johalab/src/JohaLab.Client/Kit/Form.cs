using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace JohaLab.Client;

/// <summary>Ma'lumotnomadan qidirib tanlash maydoni.</summary>
public sealed class RefBox : Grid
{
    readonly TextBox tb = new(); readonly ListBox lb = new() { MaxHeight = 300, MinWidth = 320 }; readonly Popup pp; public long Id; string name = ""; public readonly string Table; readonly string kind; public Action? Changed; public Func<string, Task<List<Rec>>>? Source; public Func<Rec, string>? Label; public Rec? Rec; public List<Rec>? Fixed; bool lk; public TextBox Box => tb;
    public RefBox(string table, string hint = "", string kind = "")
    {
        Table = table; this.kind = kind; tb.Watermark = Tr.T(hint == "" ? "Yozib qidiring" : hint); var x = new Button { Content = new Ico("chevron-down", 14), Width = 26, Height = 26, Padding = new(0), HorizontalAlignment = HorizontalAlignment.Right, Margin = new(0, 0, 2, 0), Focusable = false, HorizontalContentAlignment = HorizontalAlignment.Center }; x.Classes.Add("flat"); tb.Padding = new(8, 5, 28, 5); pp = new Popup { PlacementTarget = tb, Placement = PlacementMode.BottomEdgeAlignedLeft, IsLightDismissEnabled = true, Child = U.Box(lb, "Paper", 4).Ln("Line", new Thickness(1)) }; Children.Add(tb); Children.Add(x); Children.Add(pp);
        var go = U.Debounce(() => U.Go(Find), 180); tb.PropertyChanged += (_, z_) => { if (z_.Property == TextBox.TextProperty) { if (lk) return; if (tb.Text != name) { if (Id != 0) { Id = 0; Rec = null; Changed?.Invoke(); } go(); } } }; x.Click += (_, _) => { tb.Focus(); tb.SelectAll(); U.Go(() => Find("")); };
        tb.AddHandler(KeyDownEvent, (_, e) => { if (e.Key == Key.Down && !pp.IsOpen || e.Key == Key.F4) { U.Go(() => Find("")); e.Handled = true; } else if (pp.IsOpen) { if (e.Key is Key.Down or Key.Up) { lb.SelectedIndex = Math.Clamp(lb.SelectedIndex + (e.Key == Key.Down ? 1 : -1), 0, Math.Max(0, lb.ItemCount - 1)); lb.ScrollIntoView(lb.SelectedIndex); e.Handled = true; } else if (e.Key is Key.Enter or Key.Tab) { Take(); e.Handled = e.Key == Key.Enter; } else if (e.Key == Key.Escape) { pp.IsOpen = false; e.Handled = true; } } }, RoutingStrategies.Tunnel); lb.PointerReleased += (_, _) => Take(); tb.LostFocus += (_, _) => { if (Id == 0 && !pp.IsOpen && tb.Text is { Length: > 0 }) Set(0, ""); };
        lb.ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<Rec>((r, _) => { if (r == null) return new TextBlock(); var t = U.Tx(Lab(r)); var s = r.S("code") != "" && !Lab(r).Contains(r.S("code")) ? r.S("code") : r.S("clinic", r.S("spec", r.S("phone"))); return U.Cols("*,auto", t, s == "" ? null : U.Tx(s, "dim").M(14)); });
    }
    string Lab(Rec r) => Label?.Invoke(r) ?? r.S("name"); Task Find() => Find(tb.Text ?? "");
    async Task Find(string q) { var L = Fixed != null ? Fixed.Where(r => Fmt.Key(Lab(r) + " " + r.S("code")).Contains(Fmt.Key(q))).ToList() : Source != null ? await Source(q) : await Net.L("dir.find", "t", Table, "q", q, "kind", kind); lb.ItemsSource = L; lb.SelectedIndex = L.Count > 0 ? 0 : -1; pp.IsOpen = L.Count > 0; if (L.Count > 0) lb.MinWidth = Math.Max(300, Bounds.Width); }
    void Take() { if (lb.SelectedItem is Rec r) { Rec = r; Set(r.L("id"), Lab(r)); Changed?.Invoke(); } pp.IsOpen = false; }
    public void Set(long id, string n) { lk = true; Id = id; name = n; tb.Text = n; lk = false; } public string Text => name;
}

/// <summary>Forma quruvchi: maydonlar panjarada, yorliq tepada.</summary>
public sealed class Form : Grid
{
    readonly int cols; int cx, cy; readonly Dictionary<string, (Func<object?> get, Action<object?> set, Control c, string label, bool req)> f = new(); public Action? Changed, Last;
    /// <summary>Enter keyingi maydonga o'tkazadi, oxirgisidan keyin Last chaqiriladi.</summary>
    public Form EnterNext() { AddHandler(KeyDownEvent, (_, e) => { if (e.Key != Key.Enter || e.KeyModifiers != KeyModifiers.None || e.Handled || e.Source is TextBox { AcceptsReturn: true } or Button) return; var L = f.Where(p => !p.Key.EndsWith("~")).Select(p => p.Value.c).Where(c => c.IsEffectivelyVisible && c.IsEffectivelyEnabled).ToList(); int i = L.FindIndex(c => c.IsKeyboardFocusWithin); if (i < 0) return; e.Handled = true; if (i + 1 >= L.Count) { Last?.Invoke(); return; } var n = L[i + 1]; Control t = n is RefBox b ? b.Box : n is DateBox d ? d.Box : n; t.Focus(NavigationMethod.Tab); (t as TextBox)?.SelectAll(); }, RoutingStrategies.Bubble, true); return this; }
    public Form(int n = 2) { cols = n; for (int i = 0; i < n; i++) { if (i > 0) ColumnDefinitions.Add(new ColumnDefinition(14, GridUnitType.Pixel)); ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star)); } }
    public Form Put(Control c, int span = 1, string label = "", bool req = false)
    {
        span = Math.Min(span, cols); if (cx + span > cols) { cx = 0; cy++; } while (RowDefinitions.Count <= cy) RowDefinitions.Add(new RowDefinition(GridLength.Auto)); Control x = c; if (label != "") { var l = U.T(label, "lbl"); x = U.V(3, req ? U.H(4, l, U.Tx("*", "", "Crit")) : l, c); } x.Margin = new Thickness(0, cy == 0 ? 0 : 9, 0, 0); SetColumn(x, cx * 2); SetColumnSpan(x, span * 2 - 1); SetRow(x, cy); Children.Add(x); cx += span; if (cx >= cols) { cx = 0; cy++; } return this;
    }
    Form Reg(string k, Control c, string label, bool req, int span, Func<object?> g, Action<object?> s) { f[k] = (g, s, c, label, req); return Put(c, span, label, req); }
    /// <summary>Shu maydonga odam ismi yoziladi: bosh harflar o'zi katta bo'ladi.</summary>
    public Form Names(string k) { if (Ctl<TextBox>(k) is { } t) Typing.Names(t); return this; }
    /// <summary>Maydonni yorlig'i bilan yashiradi yoki ko'rsatadi.</summary>
    public void Show(string k, bool on) { if (f.TryGetValue(k, out var q) && q.c.Parent is Control p) p.IsVisible = on; }
    public Form Head(string t) { if (cx > 0) { cx = 0; cy++; } return Put(U.T(t, "h3").M(0, 6), cols); }
    public Form Text(string k, string l, int span = 1, bool req = false, string hint = "", bool pass = false) { var t = new TextBox { Watermark = Tr.T(hint) }; if (pass) t.PasswordChar = '•'; if (k is "last" or "first" or "middle") Typing.Names(t); if (k is "phone" or "phone2") Typing.Phone(t); t.PropertyChanged += (_, z_) => { if (z_.Property == TextBox.TextProperty) Changed?.Invoke(); }; return Reg(k, t, l, req, span, () => t.Text ?? "", v => t.Text = Val.S(v)); }
    public Form Multi(string k, string l, int span = 2, double h = 64, bool req = false) { var t = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, Height = h, VerticalContentAlignment = VerticalAlignment.Top }; t.PropertyChanged += (_, z_) => { if (z_.Property == TextBox.TextProperty) Changed?.Invoke(); }; return Reg(k, t, l, req, span, () => t.Text ?? "", v => t.Text = Val.S(v)); }
    public Form Num(string k, string l, int span = 1, bool req = false, bool money = false) { var t = new TextBox { TextAlignment = TextAlignment.Right }; t.PropertyChanged += (_, z_) => { if (z_.Property == TextBox.TextProperty) Changed?.Invoke(); }; if (money) t.LostFocus += (_, _) => { if (Val.D(t.Text) is { } d) t.Text = Fmt.Money(d); }; return Reg(k, t, l, req, span, () => string.IsNullOrWhiteSpace(t.Text) ? null : Val.D(t.Text) is { } d ? (object)d : t.Text, v => t.Text = money ? Fmt.Money(v) : Val.D(v) is { } d ? Fmt.Num(d) : Val.S(v)); }
    public Form Money(string k, string l, int span = 1, bool req = false) => Num(k, l, span, req, true);
    public Form Date(string k, string l, int span = 1, bool req = false) { var t = new DateBox(); t.Box.PropertyChanged += (_, z_) => { if (z_.Property == TextBox.TextProperty) Changed?.Invoke(); }; return Reg(k, t, l, req, span, () => t.Value, v => t.Value = v is string s ? Dt.ParseYmd(s) : Val.L(v)); }
    public Form Check(string k, string l, int span = 1) { var t = new CheckBox { Content = Tr.T(l), VerticalAlignment = VerticalAlignment.Bottom }; t.IsCheckedChanged += (_, _) => Changed?.Invoke(); f[k] = (() => t.IsChecked == true, v => t.IsChecked = Val.B(v), t, l, false); var w = new Border { Child = t, VerticalAlignment = VerticalAlignment.Bottom, MinHeight = 30 }; return Put(w, span); }
    public Form Combo(string k, string l, IEnumerable<(string v, string t)> opt, int span = 1, bool req = false) { var L = opt.ToList(); var c = new ComboBox { ItemsSource = L.Select(o => Tr.T(o.t)).ToList(), SelectedIndex = L.FindIndex(o => o.v == "") }; c.SelectionChanged += (_, _) => Changed?.Invoke(); return Reg(k, c, l, req, span, () => c.SelectedIndex < 0 ? "" : L[c.SelectedIndex].v, v => c.SelectedIndex = L.FindIndex(o => o.v == Val.S(v))); }
    public Form Pick(string k, string l, string dir, int span = 1, bool req = false) => Combo(k, l, (req ? Array.Empty<(string, string)>() : new[] { ("", "—") }).Concat(Net.B(dir).Select(r => (r.S("id"), r.S("name")))), span, req);
    public Form Ref(string k, string l, string table, int span = 1, bool req = false, string kind = "", string nameKey = "") { var t = new RefBox(table, "", kind); t.Changed += () => Changed?.Invoke(); f[k + "~"] = (() => t.Text, v => { }, t, l, false); return Reg(k, t, l, req, span, () => t.Id == 0 ? null : t.Id, v => { if (v is ValueTuple<long, string> p) t.Set(p.Item1, p.Item2); else if (Val.L(v) == 0) t.Set(0, ""); else t.Set(Val.L(v), pending.S(nameKey == "" ? k + "~" : nameKey, "#" + Val.S(v))); }); }
    public Form Color(string k, string l, int span = 1) { var sw = new Border { Width = 26, Height = 26, CornerRadius = new(3) }.Ln("Line", new(1)); var t = new TextBox { Watermark = "#0B5CFF" }; t.PropertyChanged += (_, z_) => { if (z_.Property == TextBox.TextProperty) { sw.Background = new SolidColorBrush(U.C(t.Text ?? "")); Changed?.Invoke(); } }; var row = U.Cols("auto,*,auto", sw, t.M(6), U.Btn("", "shapes", () => { var w = new WrapPanel { Width = 190 }; var fl = new Flyout { Content = w }; foreach (var c in new[] { "#8E5BD0", "#B79AE6", "#D6303F", "#E8B417", "#58A9E0", "#23262E", "#8C97A6", "#2E9E62", "#E5C94A", "#8A6238", "#3DA79A", "#147F74", "#C96B2C", "#0B5CFF", "#C2489A" }) { var b = new Button { Width = 30, Height = 30, Margin = new(3), Background = new SolidColorBrush(U.C(c)) }; b.Click += (_, _) => { t.Text = c; fl.Hide(); }; w.Children.Add(b); } fl.ShowAt(sw); }).M(6)); return Reg(k, row, l, false, span, () => t.Text ?? "", v => t.Text = Val.S(v)); }
    Rec pending = new(); public Form Set(Rec r) { pending = r; foreach (var (k, v) in f) if (r.ContainsKey(k) && !k.EndsWith("~")) v.set(r[k]); return this; } public Form Set(string k, object? v) { if (f.TryGetValue(k, out var x)) x.set(v); return this; }
    public T Ctl<T>(string k) where T : Control => (T)f[k].c; public object? this[string k] => f[k].get();
    public Rec Get() { var r = new Rec(); foreach (var (k, v) in f) { if (k.EndsWith("~")) continue; var x = v.get(); if (v.req && Val.S(x).Trim() == "" || v.req && v.c is DateBox && Val.L(x) == 0) { (v.c as TextBox)?.Focus(); throw new JohaException($"«{Tr.T(v.label)}» maydonini to'ldiring"); } r[k] = x; } return r; }
    public void FocusFirst() { var c = f.Values.Select(v => v.c).FirstOrDefault(c => c is TextBox or RefBox or DateBox); var t = c is RefBox b ? b.Box : c is DateBox d ? d.Box : c; t?.Focus(); (t as TextBox)?.SelectAll(); }
}

public sealed class DateBox : Grid
{
    public readonly TextBox Box = new() { Watermark = "kk.oo.yyyy" }; public Action? Changed;
    public DateBox() { Typing.Date(Box); var b = new Button { Content = new Ico("calendar", 14), Width = 26, Height = 26, Padding = new(0), HorizontalAlignment = HorizontalAlignment.Right, Margin = new(0, 0, 2, 0), Focusable = false, HorizontalContentAlignment = HorizontalAlignment.Center }; b.Classes.Add("flat"); Children.Add(Box); Children.Add(b); Box.LostFocus += (_, _) => { var v = Dt.ParseYmd(Box.Text); if (v > 0) Box.Text = Dt.YmdStr(v); Changed?.Invoke(); }; b.Click += (_, _) => { var c = new Avalonia.Controls.Calendar { SelectedDate = Dt.FromYmd(Value), DisplayDate = Dt.FromYmd(Value) ?? DateTime.Today }; var fl = new Flyout { Content = c, Placement = PlacementMode.BottomEdgeAlignedRight }; c.SelectedDatesChanged += (_, _) => { if (c.SelectedDate is { } d) { Box.Text = d.ToString("dd.MM.yyyy"); fl.Hide(); Changed?.Invoke(); } }; fl.ShowAt(this); }; }
    public long Value { get => Dt.ParseYmd(Box.Text); set => Box.Text = Dt.YmdStr(value); }
}

/// <summary>Davr tanlash: tayyor oraliqlar yoki ikki sana.</summary>
public sealed class Period : Button
{
    protected override Type StyleKeyOverride => typeof(Button); public DateTime A, B; string nm; public Action? Changed; readonly TextBlock t = U.Tx("");
    public Period(string def = "Bugun") { nm = def; Content = U.H(7, new Ico("calendar-days", 15), t, new Ico("chevron-down", 13)); Apply(def); Click += (_, _) => Show(); }
    static readonly (string, Func<(DateTime, DateTime)>)[] P = { ("Bugun", () => (DateTime.Today, DateTime.Today)), ("Kecha", () => (DateTime.Today.AddDays(-1), DateTime.Today.AddDays(-1))), ("3 kun", () => (DateTime.Today.AddDays(-2), DateTime.Today)), ("7 kun", () => (DateTime.Today.AddDays(-6), DateTime.Today)), ("30 kun", () => (DateTime.Today.AddDays(-29), DateTime.Today)), ("Shu oy", () => (new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today)), ("O'tgan oy", () => (new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1), new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddDays(-1))), ("Shu yil", () => (new DateTime(DateTime.Today.Year, 1, 1), DateTime.Today)), ("O'tgan yil", () => (new DateTime(DateTime.Today.Year - 1, 1, 1), new DateTime(DateTime.Today.Year - 1, 12, 31))) };
    void Apply(string n) { nm = n; (A, B) = P.First(p => p.Item1 == n).Item2(); t.Text = Tr.T(n); }
    void Show() { var a = new DateBox { Value = Dt.Ymd(A), Width = 130 }; var b = new DateBox { Value = Dt.Ymd(B), Width = 130 }; var fl = new Flyout { Placement = PlacementMode.BottomEdgeAlignedLeft }; var g = new WrapPanel { Width = 290 }; foreach (var (n, _) in P) { var x = new Button { Content = Tr.T(n), Width = 92, Margin = new(0, 0, 4, 4), HorizontalContentAlignment = HorizontalAlignment.Center }; x.Click += (_, _) => { Apply(n); fl.Hide(); Changed?.Invoke(); }; g.Children.Add(x); } var ok = new Button { Content = Tr.T("Qo'llash") }; ok.Classes.Add("go"); ok.Click += (_, _) => { if (Dt.FromYmd(a.Value) is { } p && Dt.FromYmd(b.Value) is { } q) { (A, B) = p <= q ? (p, q) : (q, p); nm = ""; t.Text = A == B ? A.ToString("dd.MM.yyyy") : $"{A:dd.MM.yy} – {B:dd.MM.yy}"; fl.Hide(); Changed?.Invoke(); } }; fl.Content = U.V(8, g, U.H(8, a, U.Tx("–"), b), ok); fl.ShowAt(this); }
    public long From => Dt.Unix(A); public long To => Dt.Unix(B.AddDays(1)); public string Label => A == B ? A.ToString("dd.MM.yyyy") : $"{A:dd.MM.yyyy} – {B:dd.MM.yyyy}";
}
