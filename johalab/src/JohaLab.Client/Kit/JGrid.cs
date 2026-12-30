using Avalonia.VisualTree;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace JohaLab.Client;

public sealed class GCol
{
    public string Key = "", Title = "", Fmt = ""; public double W = 100; public bool Flex, Hidden, Bold, Edit; public char Al = 'l'; public Func<Rec, string>? Text; public Func<Rec, string?>? Fg; public Action<DrawingContext, Rect, Rec, JGrid>? Paint; public Func<Rec, List<string>?>? Choices; public Func<Rec, object?>? Sort; public Func<Rec, bool>? CanEdit;
    public GCol(string key, string title, double w, string fmt = "") { Key = key; Title = title; W = fmt == "dt" ? Math.Max(w, 128) : w; Fmt = fmt; if (fmt is "money" or "num" or "int" or "pct") Al = 'r'; }
    /// <summary>Tahrirlanadigan katak va natija qiymati hech qachon tarjima qilinmaydi: ekrandagi matn bazaga qaytib yozilishi mumkin.</summary>
    bool Raw => Edit || Key is "val" or "txt" or "last" or "prev";
    public string Show(Rec r) => Til.Lang == "uz" ? Text != null ? Text(r) : Fmt == "" ? r.S(Key) : Export.Text(r[Key], Fmt) : Raw ? Text != null ? Text(r) : Fmt == "" ? r.S(Key) : Export.Text(r[Key], Fmt) : Key == "age" ? Til.M(Text != null ? Text(r) : r.S(Key)) : Text != null ? Til.Q(Text(r)) : Fmt == "" ? Til.Q(r.S(Key)) : Export.Text(r[Key], Fmt); internal double X, Wd; internal bool Own;
}

/// <summary>Zich ish jadvali: o'zi chizadi, minglab qatorda ham tez. Klaviatura, saralash, guruh, belgilash, tahrirlash, ustunlarni sozlash.</summary>
public sealed class JGrid : Grid
{
    public readonly List<GCol> Cols = new(); List<Rec> src = new(); List<object> view = new(); readonly Face face; readonly ScrollBar vs = new() { Orientation = Orientation.Vertical, SmallChange = 30 }, hs = new() { Orientation = Orientation.Horizontal, SmallChange = 40 }; readonly Canvas over = new() { ClipToBounds = true, IsHitTestVisible = true, Background = null }; Control? ed; (Rec r, GCol c)? edAt;
    /// <summary>Qatorlar zichligi, hamma jadval uchun bitta.</summary>
    public static double Dens = 1; double rh = 30; public double RowH { get => Math.Round(rh * Dens); set => rh = value; } public double HeadH = 30; public string Id = "", Empty = "Ma'lumot yo'q";
    /// <summary>Katak bosilganda: true qaytarsa odatdagi tanlash ishlamaydi.</summary>
    public Func<Rec, GCol, double, bool>? Cell; public bool NoSort; public bool Checks, NoAll, Strong, ClickMarks, Sticky, Down = true; public Func<Rec, bool>? CanMark; bool Cm(Rec r) => CanMark?.Invoke(r) ?? true; internal bool Inv; static IBrush Sb(string h) => new Avalonia.Media.Immutable.ImmutableSolidColorBrush(Color.Parse(h)); internal static readonly Dictionary<string, IBrush> InvBr = new() { ["Ink"] = Brushes.White, ["Ink2"] = Sb("#D3DEF8"), ["Ink3"] = Sb("#A9BCEB"), ["Crit"] = Sb("#FFB3C0"), ["Warn"] = Sb("#FFD68A"), ["Ok"] = Sb("#8CEBC0"), ["Accent"] = Sb("#A9CBFF"), ["AccentDeep"] = Sb("#CFE1FF"), ["Glass"] = Sb("#8FA8E6"), ["Line"] = Sb("#5F7FCB"), ["Paper"] = Sb("#143C8F") }; readonly Dictionary<Rec, DateTime> flash = new(); public Func<Rec, string>? Group; public Func<Rec, string?>? RowBg; public Rec? Total; public Func<Rec, Task>? Open; public Func<bool>? AllKey; public Action<Rec?>? Pick; public Func<Rec, List<(string t, string ic, Func<Task> go)>>? Menu; public Func<Rec, GCol, string, bool>? Edited; public Func<Rec, string>? Tip; public bool ShowHead = true;
    public readonly HashSet<Rec> Marked = new(); int sel = -1; string sortKey = ""; bool sortDesc; double ox, oy; public bool Busy { get => busy; set { busy = value; face.InvalidateVisual(); } } bool busy; int editCol = -1;
    public JGrid(string id, params GCol[] cols)
    {
        Id = id; Cols.AddRange(cols); RowDefinitions = new("*,Auto"); ColumnDefinitions = new("*,Auto"); face = new Face(this) { Focusable = true, ClipToBounds = true }; Children.Add(face); Children.Add(over); Grid.SetColumn(vs, 1); Grid.SetRow(hs, 1); Children.Add(vs); Children.Add(hs); LoadLayout();
        vs.PropertyChanged += (_, e) => { if (e.Property == RangeBase.ValueProperty) { oy = vs.Value; EndEdit(true); face.InvalidateVisual(); } }; hs.PropertyChanged += (_, e) => { if (e.Property == RangeBase.ValueProperty) { ox = hs.Value; EndEdit(true); face.InvalidateVisual(); } }; face.SizeChanged += (_, _) => Lay();
    }
    // ---- ma'lumot ----
    public List<Rec> Items { get => src; set { var key = Current?["id"]; int old = sel; src = value ?? new(); var mk = Marked.Select(m => m["id"]).Where(v => v != null).ToHashSet(); Marked.Clear(); if (mk.Count > 0) foreach (var r in src) if (r["id"] != null && mk.Contains(r["id"])) Marked.Add(r); Build(); sel = key == null ? -1 : view.FindIndex(v => v is Rec r && Equals(r["id"], key)); if (sel < 0) sel = view.Count == 0 ? -1 : Math.Clamp(old, 0, view.Count - 1); if (sel >= 0 && view[sel] is string) sel = Next(sel, 1); busy = false; face.InvalidateVisual(); Pick?.Invoke(Current); } }
    public IEnumerable<Rec> Shown => view.OfType<Rec>(); public Rec? Current => sel >= 0 && sel < view.Count ? view[sel] as Rec : null; public List<Rec> Picked => Marked.Count > 0 ? Shown.Where(Marked.Contains).ToList() : Current is { } c ? new() { c } : new();
    void Build()
    {
        IEnumerable<Rec> q = src; if (sortKey != "" && Cols.Find(c => c.Key == sortKey) is { } sc) { object? K(Rec r) => sc.Sort != null ? sc.Sort(r) : sc.Text == null || sc.Fmt != "" ? r[sc.Key] : sc.Text(r); var cmp = Comparer<object?>.Create((a, b) => a is null or "" ? b is null or "" ? 0 : 1 : b is null or "" ? -1 : Val.D(a) is { } x && Val.D(b) is { } y ? x.CompareTo(y) : string.Compare(Val.S(a), Val.S(b), StringComparison.OrdinalIgnoreCase)); q = sortDesc ? q.OrderByDescending(K, cmp) : q.OrderBy(K, cmp); }
        view = new(); if (Group == null) view.AddRange(q); else foreach (var g in q.GroupBy(Group)) { view.Add(g.Key); view.AddRange(g); } Lay();
    }
    public void Refresh() { Build(); face.InvalidateVisual(); } public void Redraw() => face.InvalidateVisual(); public void FocusGrid() => face.Focus();
    public void Select(Func<Rec, bool> f) { int i = view.FindIndex(v => v is Rec r && f(r)); if (i >= 0) SetSel(i); }
    int Next(int i, int d) { while (i >= 0 && i < view.Count && view[i] is string) i += d; return i < 0 || i >= view.Count ? -1 : i; }
    void SetSel(int i, bool scroll = true) { if (view.Count == 0) return; int d = i < sel ? -1 : 1; i = Next(Math.Clamp(i, 0, view.Count - 1), d); if (i < 0) i = Next(Math.Clamp(sel, 0, view.Count - 1), 1); if (i < 0) return; bool ch = i != sel; sel = i; if (scroll) Show(i); face.InvalidateVisual(); if (ch) Pick?.Invoke(Current); }
    double BodyH => Math.Max(0, face.Bounds.Height - (ShowHead ? HeadH : 0) - (Total != null ? RowH : 0)); void Show(int i) { double y = i * RowH; if (y < oy) vs.Value = y; else if (y + RowH > oy + BodyH) vs.Value = y + RowH - BodyH; }
    double ChkW => Checks ? 34 : 0; double tw;
    void Lay() { double w = face.Bounds.Width; if (w <= 0) return; var v = Cols.Where(c => !c.Hidden).ToList(); double fix = ChkW + v.Sum(c => c.W), ex = Math.Max(0, w - fix); int fl = v.Count(c => c.Flex); double x = ChkW, over = fix - w; double Min(GCol c) => c.Own || c.Key == "no" || c.Al != 'l' || c.W <= 80 || c.Fmt is "dt" or "day" or "ymd" or "time" ? c.W : Math.Max(76, c.W * (c.Paint != null ? .8 : .55)); double pool = v.Sum(c => c.W - Min(c)), sh = over > 0 && pool > 0 ? Math.Min(1, over / pool) : 0; foreach (var c in v) { c.X = x; c.Wd = c.W - (c.W - Min(c)) * sh + (fl > 0 ? c.Flex ? ex / fl : 0 : c == v[^1] ? ex : 0); x += c.Wd; } tw = x; vs.Maximum = Math.Max(0, view.Count * RowH - BodyH); vs.ViewportSize = BodyH; vs.LargeChange = Math.Max(30, BodyH - RowH); vs.IsVisible = vs.Maximum > 0; hs.Maximum = Math.Max(0, tw - w); hs.ViewportSize = w; hs.LargeChange = w * .8; hs.IsVisible = hs.Maximum > 1; if (!hs.IsVisible) ox = 0; oy = Math.Min(oy, vs.Maximum); face.InvalidateVisual(); }
    // ---- ko'rinishni saqlash ----
    internal void LoadLayout() { if (Id == "") return; var l = Cfg.R("grid").R(Id); if (l == null) return; foreach (var c in Cols) if (l.R(c.Key) is { } q) { c.W = Math.Clamp(q.D("w", c.W), 24, 900); c.Hidden = q.B("h"); } } void SaveLayout() { if (Id == "") return; var g = new Rec(Cfg.R("grid")); var l = new Rec(); foreach (var c in Cols) l[c.Key] = Rec.Of("w", Math.Round(c.W), "h", c.Hidden); g[Id] = l; Cfg.Put("grid", g); }
    public TableDoc Doc(string title, string sub = "") => new() { Title = Tr.T(title), Sub = Til.Q(sub), Cols = Cols.Where(c => !c.Hidden && c.Title != "").Select(c => (c.Key, Tr.T(c.Title), c.Text != null && c.Fmt == "" ? "" : c.Fmt, Math.Max(40, c.Wd > 0 ? c.Wd : c.W))).ToList(), Rows = Shown.Select(r => { var o = new Rec(); foreach (var c in Cols) if (!c.Hidden && c.Title != "") o[c.Key] = c.Text != null && c.Fmt == "" ? c.Text(r) : r[c.Key]; return o; }).ToList(), Total = Total };

    // ---- tahrirlash ----
    public void BeginEdit(Rec r, GCol c, string? ch = null)
    {
        EndEdit(true); if (!c.Edit || c.CanEdit != null && !c.CanEdit(r)) return; int i = view.IndexOf(r); if (i < 0) return; SetSel(i); double y = (ShowHead ? HeadH : 0) + i * RowH - oy; var cur = c.Show(r); var tb = new TextBox { Text = ch ?? cur, Width = c.Wd - 2, Height = RowH - 2, MinHeight = 0, Padding = new Thickness(7, 0), FontWeight = FontWeight.SemiBold, CornerRadius = new CornerRadius(2), TextAlignment = c.Al == 'r' ? TextAlignment.Right : TextAlignment.Left }; Canvas.SetLeft(tb, c.X - ox + 1); Canvas.SetTop(tb, y + 1); over.Children.Add(tb); ed = tb; edAt = (r, c); burst = 0; tb.AddHandler(TextInputEvent, (_, e) => { var n = Environment.TickCount64; int k = (e.Text ?? "").Length; burst = n - lastTx < 25 ? burst + k : k; lastTx = n; }, RoutingStrategies.Tunnel, true); editCol = Cols.IndexOf(c); var list = c.Choices?.Invoke(r); Popup? pp = null; ListBox? lb = null;
        if (list is { Count: > 0 }) { lb = new ListBox { ItemsSource = list, MaxHeight = 260, MinWidth = Math.Max(160, c.Wd) }; pp = new Popup { PlacementTarget = tb, Placement = PlacementMode.BottomEdgeAlignedLeft, Child = U.Box(lb, "Paper", 4).Ln("Line", new Thickness(1)), IsOpen = true, IsLightDismissEnabled = false }; over.Children.Add(pp); lb.SelectedItem = cur; lb.PointerReleased += (_, _) => { if (lb.SelectedItem is string s) { tb.Text = s; EndEdit(true); Move(1); } }; tb.PropertyChanged += (_, z_) => { if (z_.Property == TextBox.TextProperty) { var k = Fmt.Key(tb.Text); var t = tb.Text ?? ""; var m = list.FirstOrDefault(s => s == t) ?? list.FirstOrDefault(s => k != "" && Fmt.Key(s).StartsWith(k)); lb.SelectedItem = m; } }; }
        tb.AddHandler(KeyDownEvent, (_, e) => { if (e.Key is Key.Enter or Key.Tab or Key.Up or Key.Down) burst = 0; switch (e.Key) { case Key.Enter: if (lb?.SelectedItem is string s && ch != null && (tb.Text ?? "").Length < 3) tb.Text = s; EndEdit(true); Move(1); e.Handled = true; break; case Key.Escape: EndEdit(false); face.Focus(); e.Handled = true; break; case Key.Down when lb != null: lb.SelectedIndex = Math.Min(list!.Count - 1, lb.SelectedIndex + 1); tb.Text = lb.SelectedItem as string; tb.SelectAll(); e.Handled = true; break; case Key.Up when lb != null: lb.SelectedIndex = Math.Max(0, lb.SelectedIndex - 1); tb.Text = lb.SelectedItem as string; tb.SelectAll(); e.Handled = true; break; case Key.Down: EndEdit(true); Move(1); e.Handled = true; break; case Key.Up: EndEdit(true); Move(-1); e.Handled = true; break; case Key.Tab: EndEdit(true); Side(e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1); e.Handled = true; break; } }, RoutingStrategies.Tunnel);
        tb.LostFocus += (_, _) => U.Later(() => { if (ed == tb && !tb.IsFocused && !(lb?.IsKeyboardFocusWithin ?? false) && !(lb?.IsPointerOver ?? false)) EndEdit(true); }); void Fo() { if (ed != tb) return; if (!tb.IsFocused) { tb.Focus(); if (ch == null) tb.SelectAll(); else tb.CaretIndex = (tb.Text ?? "").Length; } } Fo(); U.Later(Fo);
    }
    void Move(int d) { int i = sel; var c = editCol >= 0 ? Cols[editCol] : null; while (true) { i = Next(i + d, d); if (i < 0 || i == sel) { face.Focus(); return; } if (c == null || view[i] is Rec q && (c.CanEdit == null || c.CanEdit(q))) break; if (d > 0 && i >= view.Count - 1 || d < 0 && i <= 0) { face.Focus(); return; } } SetSel(i); if (c != null && Current is { } r) BeginEdit(r, c); }
    /// <summary>Pistolet kodi yozuvga tushib qolganda: bo'sh qolsa eski qiymat tiklanadi, aks holda qolgani saqlanadi.</summary>
    public void Take(string rest) { if (ed == null) return; burst = 0; if (rest == "") EndEdit(false); else { if (ed is TextBox t) t.Text = rest; EndEdit(true); } }
    void Side(int d) { if (Current is not { } r) return; int k = editCol; while (true) { k += d; if (k < 0 || k >= Cols.Count) { Move(d); return; } if (Cols[k].Edit && !Cols[k].Hidden && (Cols[k].CanEdit?.Invoke(r) ?? true)) { BeginEdit(r, Cols[k]); return; } } }
    public void EndEdit(bool save) { if (ed is not TextBox tb || edAt is not { } at) return; ed = null; edAt = null; over.Children.Clear(); var t = (tb.Text ?? "").Trim(); if (save && burst >= 3 && Environment.TickCount64 - lastTx < 150) { save = false; Snd.Bad(); Shell.Say("Skaner yozuvi uzilib qoldi, natija yozilmadi. Qaytadan skanerlang", true); } if (save && t != at.c.Show(at.r)) { if (Edited == null || Edited(at.r, at.c, t)) { if (Edited == null) at.r[at.c.Key] = t; } } face.InvalidateVisual(); }
    public bool Editing => ed != null; int burst; long lastTx;
    /// <summary>Hozir katagiga yozilayotgan jadval.</summary>
    public static JGrid? Active => (Dlg.TopDlg as TopLevel ?? Shell.Me)?.FocusManager?.GetFocusedElement() is TextBox t && t.FindAncestorOfType<JGrid>() is { Editing: true } g ? g : null;

    IBrush DeepB => this.Br("Deep"); static readonly IBrush CurB = Sb("#FFB020");
    /// <summary>Belgilangan qator bir lahza yorishadi.</summary>
    public void Blink(Rec r) { if (!Anim.On) return; flash[r] = DateTime.UtcNow; Anim.Run(this, 260, _ => face.InvalidateVisual(), () => flash.Remove(r)); }

    sealed class Face : Control
    {
        readonly JGrid g; int hov = -1; GCol? rs; double rsX, rsW; string tip = "";
        public Face(JGrid o) { g = o; DoubleTapped += (_, e) => { if (Hit(e.GetPosition(this)) is var (i, c) && i >= 0 && g.view[i] is Rec r) { if (c is { Edit: true } && (c.CanEdit?.Invoke(r) ?? true)) g.BeginEdit(r, c); else if (g.Open != null) U.Go(() => g.Open(r), this); } }; }
        double HH => g.ShowHead ? g.HeadH : 0;
        (int, GCol?) Hit(Point p) { if (p.Y < HH || p.Y > HH + g.BodyH) return (-1, null); int i = (int)((p.Y - HH + g.oy) / g.RowH); if (i < 0 || i >= g.view.Count) return (-1, null); double x = p.X + g.ox; return (i, g.Cols.FirstOrDefault(c => !c.Hidden && x >= c.X && x < c.X + c.Wd)); }
        public override void Render(DrawingContext c)
        {
            double w = Bounds.Width, h = Bounds.Height; IBrush ink = g.Br("Ink"), ink2 = g.Br("Ink2"), ink3 = g.Br("Ink3"), line = g.Br("Line2"), acc = g.Br("Accent"); c.FillRectangle(g.Br("Paper"), new Rect(0, 0, w, h)); var ln = new Pen(line, 1); int a = (int)(g.oy / g.RowH), z = Math.Min(g.view.Count, a + (int)(g.BodyH / g.RowH) + 2); var vis = g.Cols.Where(q => !q.Hidden).ToList();
            using (c.PushClip(new Rect(0, HH, w, g.BodyH)))
                for (int i = a; i < z; i++)
                {
                    double y = HH + i * g.RowH - g.oy; var rr = new Rect(0, y, w, g.RowH); if (g.view[i] is string gs) { c.FillRectangle(g.Br("Tray"), rr); Dw.Txt(c, gs, new Rect(12, y, w - 20, g.RowH), Dw.Tb, 12.5, ink); c.DrawLine(ln, new Point(0, y + g.RowH - .5), new Point(w, y + g.RowH - .5)); continue; }
                    var r = (Rec)g.view[i]; bool sl = i == g.sel; var bg = g.RowBg?.Invoke(r); bool mk = g.Marked.Contains(r), st = g.Strong && (g.Checks ? mk : sl); if (st) c.FillRectangle(g.Br("Deep"), rr, 0); else if (sl) c.FillRectangle(g.Br("Sel"), rr); else if (mk && !g.Sticky) c.FillRectangle(g.Br("Hover"), rr); else if (bg != null) c.FillRectangle(g.Br(bg), rr); else if (i == hov) c.FillRectangle(g.Br("Hover"), rr); if (g.Strong && sl) c.DrawRectangle(null, new Pen(IsFocused ? CurB : g.Br("Accent"), 2), new Rect(1, y + 1, w - 2, g.RowH - 2)); else if (sl) c.FillRectangle(IsFocused ? acc : ink3, new Rect(0, y, 3, g.RowH)); if (g.flash.TryGetValue(r, out var ft)) { double k = 1 - (DateTime.UtcNow - ft).TotalMilliseconds / 260; if (k > 0) { using (c.PushOpacity(k * .55)) c.FillRectangle(g.Br("Cyan"), rr); } } g.Inv = st;
                    if (g.Checks && g.Cm(r)) { var bx = new Rect(12.5 - g.ox, y + (g.RowH - 15) / 2 + .5, 14, 14); bool on = mk; c.DrawRectangle(on ? st ? Brushes.White : acc : st ? null : null, new Pen(on ? st ? Brushes.White : acc : st ? g.Br("Ink2") : ink3, 1.2), bx, 3, 3); if (on) Ico.Draw(c, "check", bx.Inflate(-1), st ? g.DeepB : Brushes.White, 3.2); }
                    foreach (var q in vis) { double x = q.X - g.ox; if (x > w || x + q.Wd < 0) continue; var cr = new Rect(x + 8, y, Math.Max(0, q.Wd - 14), g.RowH); if (q.Paint != null) { using (c.PushClip(new Rect(x, y, q.Wd, g.RowH))) q.Paint(c, cr, r, g); continue; } var s = q.Show(r); if (q.Edit && (q.CanEdit?.Invoke(r) ?? true)) c.DrawRectangle(null, new Pen(g.Br("Line"), 1), new Rect(x + 2.5, y + 3.5, q.Wd - 5, g.RowH - 7), 2, 2); if (s == "") continue; var fk = q.Fg?.Invoke(r); Dw.Txt(c, s, cr, q.Bold ? Dw.Tb : Dw.Tf, 13, fk != null ? g.Br(fk) : st ? Brushes.White : ink, q.Al); } g.Inv = false;
                    c.DrawLine(ln, new Point(0, y + g.RowH - .5), new Point(w, y + g.RowH - .5));
                }
            if (g.view.Count == 0 && !g.busy) { var t = Dw.Ft(Tr.T(g.Empty), Dw.Tf, 13, ink2); t.MaxTextWidth = Math.Max(60, w - 60); t.TextAlignment = TextAlignment.Center; c.DrawText(t, new Point(30, HH + Math.Max(24, g.BodyH * .3))); }
            if (g.Total != null) { double y = h - g.RowH; c.FillRectangle(g.Br("Tray"), new Rect(0, y, w, g.RowH)); c.DrawLine(new Pen(g.Br("Line"), 1), new Point(0, y + .5), new Point(w, y + .5)); foreach (var q in vis) if (g.Total[q.Key] != null) Dw.Txt(c, Til.Q(Export.Text(g.Total[q.Key], q.Fmt)), new Rect(q.X - g.ox + 8, y, q.Wd - 14, g.RowH), Dw.Tb, 13, ink, q.Al); }
            if (g.ShowHead)
            {
                c.FillRectangle(g.Br("Tray"), new Rect(0, 0, w, g.HeadH)); if (g.Checks && !g.NoAll) { bool all = g.Marked.Count > 0 && g.Marked.Count >= g.Shown.Count(g.Cm); var bx = new Rect(12.5 - g.ox, (g.HeadH - 15) / 2 + .5, 14, 14); c.DrawRectangle(all ? acc : null, new Pen(all ? acc : ink3, 1.2), bx, 3, 3); if (all) Ico.Draw(c, "check", bx.Inflate(-1), Brushes.White, 3.2); }
                foreach (var q in vis) { double x = q.X - g.ox; if (x > w || x + q.Wd < 0) continue; bool so = q.Key == g.sortKey; if (q.Title.Contains('\n')) { var hp = q.Title.Split('\n'); Dw.Txt(c, hp[0], new Rect(x + 8, 4, Math.Max(0, q.Wd - 14), 20), Dw.Tm, 12, ink, q.Al); Dw.Txt(c, Tr.T(hp[1]), new Rect(x + 8, 22, Math.Max(0, q.Wd - 14), 20), Dw.Tf, 11.5, ink2, q.Al); } else Dw.Txt(c, Tr.T(q.Title), new Rect(x + 8, 0, Math.Max(0, q.Wd - (so ? 30 : 14)), g.HeadH), Dw.Tm, 12, so ? ink : ink2, so ? 'l' : q.Al); if (so) Ico.Draw(c, g.sortDesc ? "arrow-down" : "arrow-up", new Rect(x + q.Wd - 20, (g.HeadH - 12) / 2, 12, 12), acc, 2.4); c.DrawLine(ln, new Point(x + q.Wd - .5, 6), new Point(x + q.Wd - .5, g.HeadH - 6)); } c.DrawLine(new Pen(g.Br("Line"), 1), new Point(0, g.HeadH - .5), new Point(w, g.HeadH - .5));
            }
            if (g.busy) c.FillRectangle(g.Br("Cyan"), new Rect(0, HH, w * .4, 2));
        }
        protected override void OnPointerMoved(PointerEventArgs e)
        {
            var p = e.GetPosition(this); if (rs != null) { rs.W = Math.Clamp(rsW + p.X - rsX, 24, 900); g.Lay(); return; } bool ed = g.ShowHead && p.Y < g.HeadH && Edge(p.X) != null; Cursor = ed ? new Cursor(StandardCursorType.SizeWestEast) : Cursor.Default; var (i, c) = Hit(p); if (i != hov) { hov = i; InvalidateVisual(); } var t = ""; if (i >= 0 && g.view[i] is Rec r) { if (c is { Paint: null } && c.Show(r) is { Length: > 0 } s && Dw.Ft(s, c.Bold ? Dw.Tb : Dw.Tf, 13, Brushes.Black).Width > c.Wd - 14) t = s; else if (g.Tip != null) t = g.Tip(r); } if (t != tip) { tip = t; ToolTip.SetIsOpen(this, false); ToolTip.SetTip(this, t == "" ? null : t); }
        }
        protected override void OnPointerExited(PointerEventArgs e) { hov = -1; InvalidateVisual(); }
        GCol? Edge(double x) => g.Cols.FirstOrDefault(c => !c.Hidden && Math.Abs(x + g.ox - c.X - c.Wd) < 5);
        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            Focus(); var pt = e.GetCurrentPoint(this); var p = pt.Position; g.EndEdit(true);
            if (g.ShowHead && p.Y < g.HeadH)
            {
                if (pt.Properties.IsRightButtonPressed) { var m = new ContextMenu(); foreach (var c in g.Cols.Where(c => c.Title != "")) { var it = new MenuItem { Header = Tr.T(c.Title), Icon = c.Hidden ? null : new Ico("check", 14) }; it.Click += (_, _) => { c.Hidden = !c.Hidden; if (g.Cols.All(q => q.Hidden)) c.Hidden = false; g.SaveLayout(); g.Lay(); }; m.Items.Add(it); } m.Open(this); return; }
                if (Edge(p.X) is { } r0) { rs = r0; rsX = p.X; rsW = r0.Wd; r0.W = r0.Wd; r0.Flex = false; r0.Own = true; e.Pointer.Capture(this); return; } if (g.Checks && p.X + g.ox < g.ChkW) { if (g.NoAll) return; if (g.Shown.Where(g.Cm).All(g.Marked.Contains)) g.Marked.Clear(); else foreach (var r in g.Shown.Where(g.Cm)) g.Marked.Add(r); InvalidateVisual(); g.Pick?.Invoke(g.Current); return; }
                var hc = g.Cols.FirstOrDefault(c => !c.Hidden && p.X + g.ox >= c.X && p.X + g.ox < c.X + c.Wd); if (hc == null || hc.Title == "" || g.NoSort) return; if (g.sortKey != hc.Key) { g.sortKey = hc.Key; g.sortDesc = false; } else if (!g.sortDesc) g.sortDesc = true; else g.sortKey = ""; var cur = g.Current; g.Build(); if (cur != null) g.sel = g.view.IndexOf(cur); InvalidateVisual(); return;
            }
            var (i, col) = Hit(p); if (i < 0 || g.view[i] is not Rec row) return; if (col != null && g.Cell?.Invoke(row, col, p.X + g.ox - col.X) == true) return; bool ctrl = e.KeyModifiers.HasFlag(KeyModifiers.Control), sh = e.KeyModifiers.HasFlag(KeyModifiers.Shift); if (g.Checks && (p.X + g.ox < g.ChkW || ctrl || g.ClickMarks && !sh && pt.Properties.IsLeftButtonPressed)) { if (!g.Cm(row)) { } else if (!g.Marked.Remove(row)) g.Marked.Add(row); g.Blink(row); } else if (g.Checks && sh && g.sel >= 0) { for (int k = Math.Min(i, g.sel); k <= Math.Max(i, g.sel); k++) if (g.view[k] is Rec q && g.Cm(q)) g.Marked.Add(q); } else if (g.Checks && !g.Sticky && pt.Properties.IsLeftButtonPressed && g.Marked.Count > 0 && !g.Marked.Contains(row)) g.Marked.Clear(); bool same = i == g.sel; g.SetSel(i, false); if (same) g.Pick?.Invoke(g.Current); if (pt.Properties.IsLeftButtonPressed && col is { Edit: true } && e.ClickCount == 1 && (col.CanEdit?.Invoke(row) ?? true)) { g.BeginEdit(row, col); e.Handled = true; }
            if (pt.Properties.IsRightButtonPressed && g.Menu?.Invoke(row) is { Count: > 0 } L) { var m = new ContextMenu(); foreach (var (t, ic, go) in L) { if (t == "-") { m.Items.Add(new Separator()); continue; } var it = new MenuItem { Header = Tr.T(t), Icon = ic == "" ? null : new Ico(ic, 15) }; it.Click += (_, _) => U.Go(go, this); m.Items.Add(it); } m.Open(this); }
        }
        protected override void OnPointerReleased(PointerReleasedEventArgs e) { if (rs != null) { rs = null; e.Pointer.Capture(null); g.SaveLayout(); } }
        protected override void OnPointerWheelChanged(PointerWheelEventArgs e) { if (e.KeyModifiers.HasFlag(KeyModifiers.Shift) && g.hs.IsVisible) g.hs.Value = Math.Clamp(g.hs.Value - e.Delta.Y * 60, 0, g.hs.Maximum); else if (g.vs.IsVisible) g.vs.Value = Math.Clamp(g.vs.Value - e.Delta.Y * g.RowH * 3, 0, g.vs.Maximum); else return; e.Handled = true; }
        protected override void OnGotFocus(GotFocusEventArgs e) => InvalidateVisual(); protected override void OnLostFocus(RoutedEventArgs e) => InvalidateVisual();
        protected override void OnKeyDown(KeyEventArgs e)
        {
            int pg = Math.Max(1, (int)(g.BodyH / g.RowH) - 1); bool ctrl = e.KeyModifiers.HasFlag(KeyModifiers.Control); e.Handled = true; switch (e.Key)
            {
                case Key.Down: g.SetSel(g.sel + 1); break; case Key.Up: g.SetSel(g.sel - 1); break; case Key.PageDown: g.SetSel(g.sel + pg); break; case Key.PageUp: g.SetSel(g.sel - pg); break; case Key.Home: g.SetSel(0); break; case Key.End: g.SetSel(g.view.Count - 1); break;
                case Key.Space or Key.Insert when g.Checks && g.Current is { } r: if (g.Cm(r) && !g.Marked.Remove(r)) g.Marked.Add(r); g.Blink(r); if (g.Down) g.SetSel(g.sel + 1); InvalidateVisual(); g.Pick?.Invoke(g.Current); break; case Key.A when ctrl && g.Checks: if (g.AllKey != null && !g.AllKey()) break; if (g.Shown.Where(g.Cm).All(g.Marked.Contains)) g.Marked.Clear(); else foreach (var q in g.Shown.Where(g.Cm)) g.Marked.Add(q); InvalidateVisual(); g.Pick?.Invoke(g.Current); break;
                case Key.C when ctrl: { var cs = g.Cols.Where(c => !c.Hidden && c.Title != "").ToList(); var t = string.Join("\r\n", (g.Marked.Count > 0 ? g.Picked : g.Current is { } q ? new() { q } : new List<Rec>()).Select(q => string.Join("\t", cs.Select(c => c.Show(q))))); if (t != "") _ = TopLevel.GetTopLevel(this)?.Clipboard?.SetTextAsync(t); break; }
                case Key.Enter or Key.F2 when g.Current is { } r: { var ec = g.Cols.Find(c => c.Edit && !c.Hidden && (c.CanEdit?.Invoke(r) ?? true)); if (ec != null) g.BeginEdit(r, ec); else if (g.Open != null) U.Go(() => g.Open(r), this); else if (g.ClickMarks) { if (!g.Marked.Remove(r)) g.Marked.Add(r); g.Blink(r); InvalidateVisual(); g.Pick?.Invoke(r); } break; } default: e.Handled = false; break;
            }
        }
        protected override void OnTextInput(TextInputEventArgs e) { if (string.IsNullOrEmpty(e.Text) || char.IsControl(e.Text[0]) || e.Text == " " || g.Current is not { } r) return; if (g.ed is TextBox et) { et.Text += e.Text; et.CaretIndex = (et.Text ?? "").Length; e.Handled = true; return; } var c = g.editCol >= 0 && g.Cols[g.editCol].Edit ? g.Cols[g.editCol] : g.Cols.Find(q => q.Edit && !q.Hidden); if (c != null && (c.CanEdit?.Invoke(r) ?? true)) { g.BeginEdit(r, c, e.Text); e.Handled = true; } }
    }
}
