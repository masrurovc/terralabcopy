using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace JohaLab.Client;

public sealed class TNode
{
    public string Key = "", Title = "", Icon = ""; public string? Color, Cap; public int Count, Marks, Level; public bool Open, Bold; public TNode? Up; public readonly List<TNode> Kids = new(); public long Id; public object? Tag; internal double K = 1, Y, H; internal Rect Box;
    public IEnumerable<TNode> All() { yield return this; foreach (var k in Kids) foreach (var x in k.All()) yield return x; }
    public TNode Add(TNode n) { n.Up = this; n.Level = Level + 1; Kids.Add(n); return n; }
}

/// <summary>Tahlillar daraxti: bo'lim, guruh, tahlil. Bo'lim o'z rangida, guruh o'z probirkasi qopqog'ida. O'zi chizadi, minglab tugunda ham qotmaydi.</summary>
public sealed class Tree : Grid
{
    readonly Face face; readonly ScrollBar vs = new() { Orientation = Orientation.Vertical, SmallChange = 28 }; public List<TNode> Roots = new(); public TNode? Current; public Action<TNode>? Pick, Act, Mark; public Func<TNode, List<(string t, string ic, Func<Task> go)>>? Menu; public Func<TNode, TNode, bool>? Drop; public double RowH = 27; public string Empty = "Bo'sh"; readonly HashSet<string> open = new(); public string Id = "";
    public Tree() { ColumnDefinitions = new("*,Auto"); face = new Face(this) { Focusable = true, ClipToBounds = true }; Children.Add(face); SetColumn(vs, 1); Children.Add(vs); vs.PropertyChanged += (_, e) => { if (e.Property == RangeBase.ValueProperty) face.InvalidateVisual(); }; face.SizeChanged += (_, _) => Lay(); }
    public void Set(List<TNode> r, string? cur = null)
    {
        if (open.Count == 0 && Id != "") foreach (var k in Cfg.S("tree-" + Id).Split('\n')) if (k != "") open.Add(k); var ck = cur ?? Current?.Key; Roots = r; foreach (var n in Flat()) { if (open.Contains(n.Key)) n.Open = true; n.K = n.Open ? 1 : 0; } Current = Flat().FirstOrDefault(n => n.Key == ck) ?? r.FirstOrDefault(); for (var p = Current?.Up; p != null; p = p.Up) { p.Open = true; p.K = 1; } Lay();
    }
    public IEnumerable<TNode> Flat() => Roots.SelectMany(r => r.All()); public void Redraw() => face.InvalidateVisual(); public void FocusTree() => face.Focus();
    public void Go(TNode? n, bool fire = true) { if (n == null) return; for (var p = n.Up; p != null; p = p.Up) if (!p.Open) { p.Open = true; p.K = 1; } bool ch = Current != n; Current = n; Lay(); Show(n); if (fire && ch) Pick?.Invoke(n); }
    public void Toggle(TNode n, bool? on = null) { if (n.Kids.Count == 0) return; bool v = on ?? !n.Open; if (v == n.Open) return; n.Open = v; if (v) open.Add(n.Key); else open.Remove(n.Key); if (Id != "") Cfg.Put("tree-" + Id, string.Join("\n", open)); double a = n.K, b = v ? 1 : 0; Anim.Run(this, 150, k => { n.K = a + (b - a) * k; Lay(); }); }
    readonly List<TNode> vis = new(); double total;
    void Lay() { vis.Clear(); double y = 0; void W(TNode n, double f) { double h = RowH * f; if (h < .5) return; n.Y = y; n.H = h; vis.Add(n); y += h; if (n.K > 0) foreach (var k in n.Kids) W(k, f * n.K); } foreach (var r in Roots) W(r, 1); total = y; double H = face.Bounds.Height; vs.Maximum = Math.Max(0, total - H); vs.ViewportSize = H; vs.LargeChange = Math.Max(28, H - 28); vs.IsVisible = vs.Maximum > 1; face.InvalidateVisual(); }
    void Show(TNode n) { double H = face.Bounds.Height; if (n.Y < vs.Value) vs.Value = n.Y; else if (n.Y + RowH > vs.Value + H) vs.Value = n.Y + RowH - H; }

    sealed class Face : Control
    {
        readonly Tree t; TNode? hov, drag, over; Point down; public Face(Tree o) { t = o; DoubleTapped += (_, e) => { if (At(e.GetPosition(this)) is { } n) { if (n.Kids.Count > 0) t.Toggle(n); else t.Act?.Invoke(n); } }; }
        TNode? At(Point p) { double y = p.Y + t.vs.Value; return t.vis.FirstOrDefault(n => y >= n.Y && y < n.Y + n.H); } double X(TNode n) => 8 + (n.Level) * 15;
        public override void Render(DrawingContext c)
        {
            double w = Bounds.Width, h = Bounds.Height, oy = t.vs.Value; c.FillRectangle(t.Br("Paper"), new Rect(Bounds.Size)); IBrush ink = t.Br("Ink"), i2 = t.Br("Ink2"), i3 = t.Br("Ink3"), gl = t.Br("Line"), deep = t.Br("Deep"), wh = Brushes.White; if (t.Roots.Count == 0) { Dw.Txt(c, Tr.T(t.Empty), new Rect(12, 0, w - 24, 80), Dw.Tf, 12.5, i2, 'c'); return; }
            foreach (var n in t.vis)
            {
                double y = n.Y - oy; if (y + n.H < 0) continue; if (y > h) break; double x = X(n); bool sl = n == t.Current; using var _ = c.PushClip(new Rect(0, y, w, n.H)); double op = Math.Clamp(n.H / t.RowH, 0, 1); using var __ = c.PushOpacity(op);
                if (sl) c.DrawRectangle(deep, null, new Rect(3, y + 1, w - 6, n.H - 2), 3, 3); else if (n == over) c.DrawRectangle(t.Br("Sel"), new Pen(t.Br("Accent"), 1), new Rect(3.5, y + 1.5, w - 7, n.H - 3), 3, 3); else if (n == hov) c.DrawRectangle(t.Br("Hover"), null, new Rect(3, y + 1, w - 6, n.H - 2), 3, 3);
                if (n.Level > 0) { var pen = new Pen(gl, 1); double gx = Math.Round(x - 8) + .5; bool last = n.Up!.Kids[^1] == n; c.DrawLine(pen, new Point(gx, y), new Point(gx, y + (last ? n.H / 2 : n.H))); c.DrawLine(pen, new Point(gx, Math.Round(y + n.H / 2) + .5), new Point(gx + 5, Math.Round(y + n.H / 2) + .5)); for (var p = n.Up; p is { Level: > 0 }; p = p.Up) if (p.Up!.Kids[^1] != p) { double px = Math.Round(X(p) - 8) + .5; c.DrawLine(pen, new Point(px, y), new Point(px, y + n.H)); } }
                double tx = x; if (n.Kids.Count > 0) { var bx = new Rect(x, y + n.H / 2 - 6, 12, 12); using (c.PushTransform(Matrix.CreateTranslation(-bx.Center.X, -bx.Center.Y) * Matrix.CreateRotation(Math.PI / 2 * n.K) * Matrix.CreateTranslation(bx.Center.X, bx.Center.Y))) Ico.Draw(c, "chevron-right", bx, sl ? wh : i2, 2.4); } tx += 16;
                if (n.Color != null) { c.DrawRectangle(new SolidColorBrush(U.C(n.Color)), null, new Rect(tx, y + n.H / 2 - 7, 4, 14), 2, 2); tx += 10; } else if (n.Cap != null) { Dw.Tube(c, tx, y + n.H / 2 - 7.5, 15, n.Cap, 1, sl ? t.Br("Glass") : t.Br("Glass"), t.Br("Crit")); tx += 11; } else if (n.Icon != "") { Ico.Draw(c, n.Icon, new Rect(tx - 1, y + n.H / 2 - 7, 14, 14), sl ? wh : t.Br("Accent"), 2); tx += 18; }
                double rx = w - 12; if (n.Marks > 0) { var mt = Dw.Ft(n.Marks.ToString(), Dw.Tb, 11, wh); double mw = mt.Width + 18; c.DrawRectangle(t.Br(sl ? "Accent" : "Ok"), null, new Rect(rx - mw, y + n.H / 2 - 8, mw, 16), 8, 8); Ico.Draw(c, "check", new Rect(rx - mw + 4, y + n.H / 2 - 4.5, 9, 9), wh, 3.4); c.DrawText(mt, new Point(rx - mt.Width - 5, y + n.H / 2 - mt.Height / 2)); rx -= mw + 6; }
                if (n.Count > 0) { var ct = Dw.Ft(n.Count.ToString(), Dw.Tf, 11.5, sl ? wh : i3); c.DrawText(ct, new Point(rx - ct.Width, y + (n.H - ct.Height) / 2)); rx -= ct.Width + 8; } Dw.Txt(c, Til.Q(n.Title), new Rect(tx, y, Math.Max(0, rx - tx), n.H), n.Bold || n.Level == 1 && n.Kids.Count > 0 ? Dw.Tb : n.Level < 3 ? Dw.Tm : Dw.Tf, 12.8, sl ? wh : ink);
            }
            if (IsFocused && t.Current is { } q) c.DrawRectangle(null, new Pen(t.Br("Accent"), 1.2), new Rect(2.5, q.Y - oy + .5, w - 5, q.H - 1), 4, 4);
        }
        protected override void OnPointerMoved(PointerEventArgs e) { var p = e.GetPosition(this); var n = At(p); if (drag != null && (Math.Abs(p.Y - down.Y) > 6 || over != null)) { var o = n != null && n != drag && t.Drop != null && t.Drop(drag, n) ? n : null; if (o != over) { over = o; InvalidateVisual(); } Cursor = new Cursor(over != null ? StandardCursorType.DragMove : StandardCursorType.No); return; } if (n != hov) { hov = n; var s = n?.Title ?? ""; ToolTip.SetTip(this, n != null && Dw.Ft(s, Dw.Tm, 12.8, Brushes.Black).Width > Bounds.Width - X(n) - 70 ? s : null); InvalidateVisual(); } }
        protected override void OnPointerExited(PointerEventArgs e) { hov = null; InvalidateVisual(); }
        public Func<TNode, TNode, Task>? Moved => t.Moved;
        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            Focus(); var pt = e.GetCurrentPoint(this); var n = At(pt.Position); if (n == null) return; if (n.Kids.Count > 0 && pt.Position.X < X(n) + 15) { t.Toggle(n); return; } bool ch = t.Current != n; t.Current = n; InvalidateVisual(); if (pt.Properties.IsRightButtonPressed) { if (ch) t.Pick?.Invoke(n); if (t.Menu?.Invoke(n) is { Count: > 0 } L) { var m = new ContextMenu(); foreach (var (s, ic, go) in L) { if (s == "-") { m.Items.Add(new Separator()); continue; } var i = new MenuItem { Header = Tr.T(s), Icon = new Ico(ic, 15) }; i.Click += (_, _) => U.Go(go, this); m.Items.Add(i); } m.Open(this); } return; }
            if (n.Kids.Count > 0 && !n.Open) t.Toggle(n, true); if (t.Drop != null) { drag = n; down = pt.Position; e.Pointer.Capture(this); } t.Pick?.Invoke(n);
        }
        protected override void OnPointerReleased(PointerReleasedEventArgs e) { var (a, b) = (drag, over); drag = over = null; Cursor = Cursor.Default; InvalidateVisual(); if (a != null && b != null && t.Moved != null) U.Go(() => t.Moved(a, b), this); }
        protected override void OnPointerWheelChanged(PointerWheelEventArgs e) { t.vs.Value = Math.Clamp(t.vs.Value - e.Delta.Y * 54, 0, t.vs.Maximum); e.Handled = true; }
        protected override void OnGotFocus(GotFocusEventArgs e) => InvalidateVisual(); protected override void OnLostFocus(Avalonia.Interactivity.RoutedEventArgs e) => InvalidateVisual();
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (t.Current is not { } n) return; int i = t.vis.IndexOf(n); e.Handled = true; void S(int k) { if (k >= 0 && k < t.vis.Count) t.Go(t.vis[k]); }
            switch (e.Key) { case Key.Down: S(i + 1); break; case Key.Up: S(i - 1); break; case Key.Home: S(0); break; case Key.End: S(t.vis.Count - 1); break; case Key.Right: if (n.Kids.Count > 0 && !n.Open) t.Toggle(n, true); else if (n.Kids.Count > 0) t.Go(n.Kids[0]); break; case Key.Left: if (n.Open && n.Kids.Count > 0) t.Toggle(n, false); else if (n.Up != null) t.Go(n.Up); break; case Key.Enter: if (n.Kids.Count > 0) t.Toggle(n); t.Act?.Invoke(n); break; case Key.Space or Key.Insert: t.Mark?.Invoke(n); S(i + 1); break; default: e.Handled = false; break; }
        }
    }
    public Func<TNode, TNode, Task>? Moved;

    /// <summary>Bo'lim, guruh (ichma-ich), xohlasa tahlil. Sanoq faqat berilgan tahlillardan.</summary>
    public static List<TNode> OfTests(IEnumerable<Rec> tests, bool leaf, string all = "Hamma tahlillar", Func<Rec, int>? count = null, IEnumerable<TNode>? extra = null)
    {
        int C(IEnumerable<Rec> q) => count == null ? q.Count() : q.Sum(count); var L = tests as List<Rec> ?? tests.ToList(); var root = new TNode { Key = "", Title = Tr.T(all), Icon = "layers", Bold = true, Count = C(L), Open = true }; if (extra != null) foreach (var x in extra) root.Add(x); var deps = Net.B("departments").ToDictionary(d => d.L("id")); var grs = Net.B("groups").ToDictionary(g => g.L("id")); var ds = deps.Keys.Select((k, i) => (k, i)).ToDictionary(p => p.k, p => p.i); var gs = grs.Keys.Select((k, i) => (k, i)).ToDictionary(p => p.k, p => p.i); string Cap(IEnumerable<Rec> q) => q.GroupBy(t => t.S("ccolor")).OrderByDescending(g => g.Count()).First().Key;
        foreach (var d in L.GroupBy(t => t.L("dept_id")).OrderBy(g => ds.GetValueOrDefault(g.Key, 999)))
        {
            var dn = root.Add(new TNode { Key = "d" + d.Key, Id = d.Key, Title = deps.GetValueOrDefault(d.Key)?.S("name") ?? Tr.T("Boshqa"), Color = deps.GetValueOrDefault(d.Key)?.S("color", "#8290B8") ?? "#8290B8", Count = C(d), Tag = d.ToList() }); var made = new Dictionary<long, TNode>();
            TNode Gn(long g) { if (made.TryGetValue(g, out var m)) return m; var r = grs.GetValueOrDefault(g); var up = r != null && r.L("parent_id") > 0 && r.L("parent_id") != g ? Gn(r.L("parent_id")) : dn; return made[g] = up.Add(new TNode { Key = dn.Key + "g" + g, Id = g, Title = r?.S("name") ?? Tr.T("Guruhsiz") }); }
            foreach (var g in d.GroupBy(t => t.L("group_id")).OrderBy(g => gs.GetValueOrDefault(g.Key, 999))) { var n = Gn(g.Key); var M = g.ToList(); for (var p = n; p != dn && p != null; p = p.Up) { p.Count += C(M); (p.Tag as List<Rec> ?? (List<Rec>)(p.Tag = new List<Rec>())).AddRange(M); } n.Cap = Cap(M) is { Length: > 0 } cp ? cp : null; if (n.Cap == null) n.Icon = "folder"; if (leaf) foreach (var t in M) n.Add(new TNode { Key = "t" + t.L("id"), Id = t.L("id"), Title = t.S("name"), Tag = new List<Rec> { t }, Count = count == null ? 0 : count(t), Icon = "" }); }
            if (!leaf && dn.Kids.Count == 1 && dn.Kids[0].Kids.Count == 0) dn.Kids.Clear();
        }
        return new() { root };
    }
}
