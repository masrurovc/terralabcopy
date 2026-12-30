using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using JohaLab.Client.Views;

namespace JohaLab.Client;

/// <summary>Qog'oz qayerdan chiqishi: printer, u turgan kompyuter (0 — shu kompyuter), avtomatikmi, necha nusxa va qoida qayerdan kelgani.</summary>
public sealed record Route(string Kind, string Printer, long St, string StName, string Mode, int Copies, Rec Props, string From);

/// <summary>Shu kompyuter: serverga o'zini va printerlarini tanitadi, qoidalarni oladi, boshqa kompyuterdan kelgan chop etish topshirig'ini bajaradi.</summary>
public static class Station
{
    public static Rec Conf = new(); /// <summary>Kompyuterning doimiy belgisi: Windows'ning o'z raqamidan olinadi, shuning uchun bitta kompyuterda bir necha kishi kirsa ham ro'yxatda bitta bo'lib turadi.</summary>
    public static string Uid { get { var u = Cfg.S("uid"); string m = ""; try { if (OperatingSystem.IsWindows()) { using var b = Microsoft.Win32.RegistryKey.OpenBaseKey(Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry64); using var k = b.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography"); m = k?.GetValue("MachineGuid") as string ?? ""; } else if (Environment.GetEnvironmentVariable("JOHA_UID") is { Length: > 0 } e) m = e; } catch { } if (m == "" && u != "") return u; var o = u; u = m == "" ? Guid.NewGuid().ToString("N") : Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(m + "|" + Environment.MachineName)))[..32].ToLowerInvariant(); if (u != o) Cfg.Put("uid", u); return u; } } public static long Id => Conf.L("id"); public static string Name => Conf.S("name", Environment.MachineName); public static long Cash => Conf.L("cash_id");
    public static async Task Hello()
    {
        if (Net.Me.S("kind") != "" || Net.Me.B("standby")) return; try { var old = Cfg.R("printer"); var o = new Rec(); if (Cfg.S("uid") == "") foreach (var (a, b) in new[] { ("reg", "receipt"), ("paid", "receipt"), ("queue", "receipt"), ("label", "label"), ("blank", "blank"), ("report", "blank") }) if (old.S(b) != "") o[a] = old.S(b); Conf = await Net.R("pc.hello", "uid", Uid, "host", Environment.MachineName, "ver", typeof(Net).Assembly.GetName().Version!.ToString(3), "found", Printer.Found().Select(f => (object?)f).ToList(), "old", o); } catch (NetError) { }
    }
    public static async Task Refresh() { try { if (Conf.Count > 0) Conf = await Net.R("pc.conf"); } catch (NetError) { } }
    /// <summary>Boshqa kompyuterdan yuborilgan qog'ozlar shu yerda chiqadi.</summary>
    public static async Task Jobs() { if (Conf.Count == 0) return; List<Rec> L; try { L = await Net.L("pc.jobs"); } catch (NetError) { return; } foreach (var j in L) try { if (j.B("test")) await Printer.Test(j.S("printer"), j.S("kind")); else { using var f = new PdfFile(Convert.FromBase64String(j.S("data"))); await Printer.Local(j.S("printer"), Printer.PropsOf(j.S("printer")), f, j.S("title"), Math.Max(1, j.I("copies", 1))); Shell.Say(Tr.F($"{j.S("by")} yuborgan qog'oz chop etildi: {j.S("title")}")); } } catch (Exception e) { Shell.Say(Tr.T("Boshqa kompyuterdan kelgan qog'oz chiqmadi: ") + e.Message, true); } }
}

/// <summary>Chop etish. Qaysi qog'oz qaysi printerdan chiqishi qoidalardan olinadi; qoida bo'lmasa printer nomiga qarab mosi tanlanadi.</summary>
public static class Printer
{
    // ---- o'rnatilgan printerlar ----
    static List<Rec>? found; static readonly string[] Virt = { "pdf", "xps", "onenote", "fax", "anydesk", "document writer" };
    public static List<Rec> Found(bool again = false)
    {
        if (found != null && !again) return found; var L = new List<Rec>(); if (OperatingSystem.IsWindows()) try { var def = new System.Drawing.Printing.PrinterSettings().PrinterName; foreach (string s in System.Drawing.Printing.PrinterSettings.InstalledPrinters) L.Add(Rec.Of("name", s, "def", s == def, "type", Guess(s).S("type"))); } catch { }
        else if (Environment.GetEnvironmentVariable("JOHA_PRINTERS") is { Length: > 0 } t) foreach (var s in t.Split(';')) L.Add(Rec.Of("name", s, "def", L.Count == 0, "type", Guess(s).S("type"))); return found = L;
    }
    public static List<string> All() => Found().Select(f => f.S("name")).ToList();
    /// <summary>Printer nomidan turini aniqlaydi: GoDEX, Zebra, TSC — yorliq; XP-80, POS-58 — chek; qolgani oddiy qog'oz.</summary>
    public static Rec Guess(string name)
    {
        var n = name.ToLowerInvariant(); Rec Lb(string lang, string dpi) => Rec.Of("type", "label", "lang", lang, "dpi", dpi, "gap", "2", "dark", "0"); if (Virt.Any(n.Contains)) return Rec.Of("type", "file");
        if (n.Contains("godex") || System.Text.RegularExpressions.Regex.IsMatch(n, @"\b(g500|g530|g300|g330|ez-?1[123]0\d|ez-?2\d{3}|rt2\d0|rt7\d\d|dt[24]x?|ge3\d0|bp5\d\dl?)\b")) return Lb("ezpl", System.Text.RegularExpressions.Regex.IsMatch(n, @"g530|g330|rt230|rt730i|ez-?1300|ge330|ez-?2350|ez-?2300") ? "300" : "203");
        if (n.Contains("zebra") || n.Contains("zdesigner")) return Lb("zpl", n.Contains("300") ? "300" : "203"); if (n.Contains("tsc") || System.Text.RegularExpressions.Regex.IsMatch(n, @"xp-?(2[34]\d|3[3567]\d|4[12467]\d)|label|gprinter gp-(1|2|9)|hprt (sl|ht)|tdp-|ttp-|te2\d0")) return Lb("tspl", "203");
        if (System.Text.RegularExpressions.Regex.IsMatch(n, @"58|xp-?5\d|pos-?58")) return Rec.Of("type", "receipt", "w", "58"); if (System.Text.RegularExpressions.Regex.IsMatch(n, @"\b80|pos|receipt|chek|check|thermal|xp-?(8|n|q|c)\d*|tm-[tmu]|rongta|rpt?-?80|sunmi|bixolon srp|star tsp|citizen ct|atol|shtrih|80mm")) return Rec.Of("type", "receipt", "w", "80"); return Rec.Of("type", "a4");
    }
    /// <summary>Printer xususiyati: administrator yozgani, bo'lmasa nomidan taxmin.</summary>
    public static Rec PropsOf(string printer, Rec? set = null) { var r = Guess(printer); foreach (var (k, v) in set ?? Station.Conf.R("printers")?.R(printer) ?? new Rec()) if (Val.S(v) != "") r[k] = v; return r; }

    // ---- yo'naltirish ----
    public static readonly (string k, string t)[] Kinds = { ("reg", "Ro'yxat cheki"), ("queue", "Navbat taloni"), ("label", "Probirka yorlig'i"), ("paid", "To'lov cheki"), ("blank", "Natija blanki"), ("report", "Hisobot va ro'yxatlar") };
    static string Norm(string k) => k switch { "table" => "report", "receipt" => "reg", _ => k }; static string Want(string k) => k switch { "label" => "label", "reg" or "paid" or "queue" => "receipt", _ => "a4" };
    /// <summary>Qog'oz turi bo'yicha qayerdan chiqishi. Avval qoidalar (aniqrog'i ustun), keyin shu kompyuterdagi mos printer.</summary>
    public static Route For(string kind)
    {
        kind = Norm(kind); var R = Station.Conf.Rs("rules").Where(r => r.S("kind") == kind).ToList(); var mode = R.FirstOrDefault(r => r.S("mode") != "")?.S("mode") ?? (kind is "reg" or "paid" or "queue" ? "auto" : "ask"); var here = All(); foreach (var r in R) { if (r.S("printer") == "") continue; long st = r.L("station_id"); bool me = st == 0 || st == Station.Id; if (me && here.Count > 0 && !here.Contains(r.S("printer"))) continue; return new(kind, r.S("printer"), me ? 0 : st, me ? "" : r.S("station"), mode, Math.Max(1, r.I("copies", 1)), PropsOf(r.S("printer"), r.R("props")), r.S("scope")); }
        var w = Want(kind); var f = Found().Where(q => q.S("type") == w).OrderByDescending(q => q.B("def")).FirstOrDefault() ?? (w == "a4" ? null : null); return new(kind, f?.S("name") ?? "", 0, "", mode, 1, PropsOf(f?.S("name") ?? ""), "");
    }
    /// <summary>Hujjatni o'z printeriga yuboradi. Printer boshqa kompyuterda bo'lsa, o'sha yerdan chiqadi.</summary>
    public static async Task Print(Doc d, string kind, string title, int copies = 0, Route? to = null)
    {
        var r = to ?? For(kind); if (r.Printer == "" && OperatingSystem.IsWindows()) { await MyPrinters.Open(Norm(kind)); r = For(kind); if (r.Printer == "") throw new JohaException("Printer tanlanmagan"); } d.End(); if (copies <= 0) copies = r.Copies; await Send(r, d, null, title, copies);
    }
    public static async Task Print(PdfFile f, string kind, string title, int copies = 0, Route? to = null, List<int>? pages = null) { var r = to ?? For(kind); if (r.Printer == "" && OperatingSystem.IsWindows()) { await MyPrinters.Open(Norm(kind)); r = For(kind); if (r.Printer == "") throw new JohaException("Printer tanlanmagan"); } await Send(r, null, f, title, copies > 0 ? copies : r.Copies, pages); }
    static async Task Send(Route r, Doc? d, PdfFile? f, string title, int copies, List<int>? pages = null)
    {
        if (r.St > 0) { if (pages != null && f != null) { using var c = Cut(f, pages); await Net.C("pc.print", "station", r.St, "printer", r.Printer, "kind", r.Kind, "title", title, "copies", copies, "data", Convert.ToBase64String(c.Pdf(title))); } else await Net.C("pc.print", "station", r.St, "printer", r.Printer, "kind", r.Kind, "title", title, "copies", copies, "data", Convert.ToBase64String(d != null ? d.Pdf(title) : f!.Data)); Shell.Say(Tr.F($"«{r.StName}» kompyuteridagi printerga yuborildi")); return; }
        if (d != null) await Local(r.Printer, r.Props, d, title, copies); else await Local(r.Printer, r.Props, f!, title, copies, pages);
    }
    static Doc Cut(PdfFile f, List<int> pages) { var (w, h) = f.Pages[pages[0]]; var d = new Doc(w / Doc.Mm, h / Doc.Mm); foreach (var i in pages) { d.Begin(); using var b = f.Render(i, 200); d.C.DrawBitmap(b, new SkiaSharp.SKRect(0, 0, d.W, d.H)); } d.End(); return d; }
    static int Dpi(Rec p) => p.S("dpi") == "300" ? 300 : p.S("dpi") == "600" ? 600 : 203;
    public static Task Local(string printer, Rec p, Doc d, string title, int copies) { if (p.S("type") == "label" && p.S("lang") is "ezpl" or "zpl" or "tspl") return Raw(printer, title, Docs.Raw(d, p.S("lang"), Dpi(p), p.D("gap", 2), p.I("dark"), copies)); return Gdi(printer, title, copies, d.Pages.Count, _ => (d.W, d.H), (i, dpi, _) => d.Bitmap(i, dpi), p.S("type") is "label" or "receipt"); }
    public static Task Local(string printer, Rec p, PdfFile f, string title, int copies, List<int>? pages = null)
    {
        var P = pages ?? Enumerable.Range(0, f.Pages.Count).ToList(); if (p.S("type") == "label" && p.S("lang") is "ezpl" or "zpl" or "tspl") { using var o = new MemoryStream(); foreach (var i in P) { var (w, h) = f.Pages[i]; var d = new Doc(w / Doc.Mm, h / Doc.Mm); d.Begin(); using (var b = f.Render(i, Dpi(p), 0, true)) d.C.DrawBitmap(b, new SkiaSharp.SKRect(0, 0, d.W, d.H)); d.End(); o.Write(Docs.Raw(d, p.S("lang"), Dpi(p), p.D("gap", 2), p.I("dark"), copies)); } return Raw(printer, title, o.ToArray()); }
        return Gdi(printer, title, copies, P.Count, i => f.Pages[P[i]], (i, dpi, mono) => f.Render(P[i], dpi, 0, mono), p.S("type") is "label" or "receipt");
    }
    static Task Raw(string printer, string title, byte[] b) => Task.Run(() => { if (!OperatingSystem.IsWindows()) { File.WriteAllBytes(Path.Combine(Path.GetTempPath(), "johalab_yorliq.prn"), b); Sent?.Invoke(printer, title); return; } RawPrint(printer, title, b); });
    /// <summary>Sinovlar uchun: qog'oz qaysi printerga ketgani.</summary>
    public static Action<string, string>? Sent;
    static Task Gdi(string printer, string title, int copies, int n, Func<int, (double w, double h)> size, Func<int, double, bool, SkiaSharp.SKBitmap> page, bool mono) => Task.Run(() => { if (!OperatingSystem.IsWindows()) { Sent?.Invoke(printer, title); return; } WinPrint(printer, title, copies, n, size, page, mono); });
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    static void WinPrint(string printer, string title, int copies, int n, Func<int, (double w, double h)> size, Func<int, double, bool, SkiaSharp.SKBitmap> page, bool mono)
    {
        using var pd = new System.Drawing.Printing.PrintDocument { DocumentName = title, PrintController = new System.Drawing.Printing.StandardPrintController() }; pd.PrinterSettings.PrinterName = printer; if (!pd.PrinterSettings.IsValid) throw new JohaException("Printer topilmadi: " + printer); pd.PrinterSettings.Copies = (short)copies; pd.DefaultPageSettings.Margins = new(0, 0, 0, 0); int pg = 0;
        System.Drawing.Printing.PaperSize Paper(int i) { var (w, h) = size(i); double wi = w / 72 * 100, hi = h / 72 * 100; foreach (System.Drawing.Printing.PaperSize s in pd.PrinterSettings.PaperSizes) if (Math.Abs(s.Width - wi) < 6 && Math.Abs(s.Height - hi) < 6) return s; return new System.Drawing.Printing.PaperSize("JohaLAB", (int)Math.Round(wi), (int)Math.Round(hi)); }
        pd.DefaultPageSettings.PaperSize = Paper(0); pd.QueryPageSettings += (_, e) => { if (pg < n) e.PageSettings.PaperSize = Paper(pg); }; pd.PrintPage += (_, e) =>
        {
            // chek va yorliq: printerning har nuqtasiga bitta nuqta, soyasiz; A4: 300 nuqta
            var g = e.Graphics!; double dpi = mono ? g.DpiX is > 100 and < 700 and var x ? x : 203 : Math.Clamp(g.DpiX, 203, 300); using var b = page(pg, dpi, mono); if (mono) Mono(b); using var img = new System.Drawing.Bitmap(b.Width, b.Height, b.RowBytes, System.Drawing.Imaging.PixelFormat.Format32bppPArgb, b.GetPixels()); g.PageUnit = System.Drawing.GraphicsUnit.Pixel; float k = (float)(g.DpiX / dpi), hx = e.PageSettings.HardMarginX / 100f * g.DpiX, hy = e.PageSettings.HardMarginY / 100f * g.DpiY;
            g.InterpolationMode = mono ? System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor : System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half; g.DrawImage(img, new System.Drawing.RectangleF(-(float)Math.Round(hx), -(float)Math.Round(hy), b.Width * k, b.Height * k)); pg++; e.HasMorePages = pg < n; if (!e.HasMorePages) pg = 0;
        }; pd.Print();
    }
    /// <summary>Kulrang nuqtalarni qora-oq qiladi: rasmdagi soya nuqtalar zichligiga aylanadi, matn va shtrix-kod chetlari o'tkir qoladi.</summary>
    static unsafe void Mono(SkiaSharp.SKBitmap b) { int w = b.Width, h = b.Height; var err = new float[w + 2]; var p = (byte*)b.GetPixels(); for (int y = 0; y < h; y++) { var nx = new float[w + 2]; float c = 0; for (int x = 0; x < w; x++) { var q = p + y * b.RowBytes + x * 4; float v = q[2] * .3f + q[1] * .59f + q[0] * .11f; if (v is > 40 and < 215) { v += c + err[x + 1]; bool wh = v > 128; float e = v - (wh ? 255 : 0); c = e * 7 / 16; nx[x] += e * 3 / 16; nx[x + 1] += e * 5 / 16; nx[x + 2] += e / 16; q[0] = q[1] = q[2] = (byte)(wh ? 255 : 0); } else { c = 0; q[0] = q[1] = q[2] = (byte)(v >= 215 ? 255 : 0); } q[3] = 255; } err = nx; } }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct DI { public string Doc; public string? Out; public string Type; }
    [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)] static extern bool OpenPrinterW(string n, out IntPtr h, IntPtr d); [DllImport("winspool.drv", CharSet = CharSet.Unicode, SetLastError = true)] static extern int StartDocPrinterW(IntPtr h, int l, ref DI d); [DllImport("winspool.drv")] static extern bool StartPagePrinter(IntPtr h); [DllImport("winspool.drv")] static extern bool WritePrinter(IntPtr h, byte[] b, int n, out int w); [DllImport("winspool.drv")] static extern bool EndPagePrinter(IntPtr h); [DllImport("winspool.drv")] static extern bool EndDocPrinter(IntPtr h); [DllImport("winspool.drv")] static extern bool ClosePrinter(IntPtr h);
    static void RawPrint(string p, string title, byte[] b) { if (!OpenPrinterW(p, out var h, IntPtr.Zero)) throw new JohaException("Printer ochilmadi: " + p); try { var d = new DI { Doc = title, Type = "RAW" }; if (StartDocPrinterW(h, 1, ref d) == 0) throw new JohaException("Printer ishni qabul qilmadi"); StartPagePrinter(h); if (!WritePrinter(h, b, b.Length, out var n) || n != b.Length) throw new JohaException("Printerga to'liq yozilmadi"); EndPagePrinter(h); EndDocPrinter(h); } finally { ClosePrinter(h); } }
    /// <summary>Printer sinovi: turiga mos namuna qog'oz.</summary>
    public static async Task Test(string printer, string kind = "", Rec? props = null)
    {
        var p = PropsOf(printer, props); if (p.S("type") == "label" || kind == "label") { var l = Net.B("labels").FirstOrDefault(); using var d = Docs.Label(Rec.Parse(l?.S("layout") is { Length: > 5 } s ? s : Docs.DefaultLabel()), new[] { Rec.Of("patient", "Sinov Bemor", "dob", "01.01.1990", "sex", "E", "age", "36 yosh", "barcode", "2600000001", "tube", "SINOV", "tests", printer, "no", "SINOV", "date", Dt.Full(Dt.Now)) }, Dpi(p)); await Local(printer, p, d, "JohaLAB sinov", 1); return; }
        if (p.S("type") == "receipt") { var cfg = Docs.ReceiptCfg(); foreach (var (k, v) in Rec.Parse(Net.Set("rcp", "{}"))) cfg[k] = v; if (p.S("w") != "") cfg["width"] = p.S("w"); var (_, _, d) = Docs.Slips(SettingsPage.Sample(true), cfg)[0]; await Local(printer, p, d, "JohaLAB sinov", 1); return; }
        var t = new TableDoc { Title = "JohaLAB: printer sinovi", Sub = $"{printer}\n{Station.Name}, {Dt.Full(Dt.Now)}", Cols = { ("a", "Tekshiruv", "", 300), ("b", "Natija", "", 200) }, Rows = new() { Rec.Of("a", "Harflar: A B D E F G H I J K L M N O P Q R S T U V X Y Z O' G' Sh Ch Ng", "b", "o'qiladi"), Rec.Of("a", "Кириллица: Ў Қ Ғ Ҳ Ё Ж Ш Ч", "b", "o'qiladi") } }; using var q = Docs.TableDocument(t, Rec.Of("name", Net.Set("clinic_name"), "address", Net.Set("clinic_address"), "phone", Net.Set("clinic_phone"))); await Local(printer, p, q, "JohaLAB sinov", 1);
    }
    public static Task Setup() => MyPrinters.Open("");
    /// <summary>Sahifa rasmi, PNG ga aylantirmasdan: oldindan ko'rish kutdirmaydi.</summary>
    public static Bitmap Img(Doc d, int page, double dpi) { using var b = d.Bitmap(page, dpi); return new Bitmap(b.ColorType == SkiaSharp.SKColorType.Rgba8888 ? Avalonia.Platform.PixelFormat.Rgba8888 : Avalonia.Platform.PixelFormat.Bgra8888, Avalonia.Platform.AlphaFormat.Premul, b.GetPixels(), new PixelSize(b.Width, b.Height), new Vector(96, 96), b.RowBytes); }
    /// <summary>Hujjatni ichki ko'ruvchida ochadi: kattalashtirish, qidirish, chop etish, PDF saqlash.</summary>
    public static async Task Preview(Doc d, string kind, string title, Func<Task>? printed = null, Func<string, Task<Doc>>? lang = null, Func<Task>? send = null)
    {
        d.End(); var v = new PdfView { Kind = Norm(kind), Name_ = title, Printed = printed, Lang = lang == null ? null : async k => { var x = await lang(k); return x.Pdf(title); }, SendTo = send }; await v.Load(d.Pdf(title)); var w = new Dlg(title, v, Norm(kind) is "blank" or "report" ? 980 : 620, 860, 0, "file-text"); v.Host = w; await w.Open();
    }
    /// <summary>Rasmni bitta sahifali hujjatga aylantiradi: ko'rish va chop etish uchun.</summary>
    public static Doc? OfImage(byte[] b) { using var i = SkiaSharp.SKBitmap.Decode(b); if (i == null) return null; double k = Math.Min(190.0 / i.Width, 277.0 / i.Height), w = Math.Min(k, 25.4 / 96); var d = new Doc(i.Width * w + 10, i.Height * w + 10); d.Begin(); d.C.DrawBitmap(i, new SkiaSharp.SKRect((float)(5 * Doc.Mm), (float)(5 * Doc.Mm), (float)(d.W - 5 * Doc.Mm), (float)(d.H - 5 * Doc.Mm)), new SkiaSharp.SKPaint { FilterQuality = SkiaSharp.SKFilterQuality.High }); d.End(); return d; }
    /// <summary>Tayyor PDF faylni ochadi (biriktirilgan hujjat, eski natija).</summary>
    public static async Task Open(byte[] pdf, string title, string kind = "blank") { var v = new PdfView { Kind = Norm(kind), Name_ = title }; await v.Load(pdf); var w = new Dlg(title, v, 980, 860, 0, "file-text"); v.Host = w; await w.Open(); }
    static ScrollViewer Bgs(this ScrollViewer s, string k) => s.Res(ScrollViewer.BackgroundProperty, k);
    static readonly char[] BadCh = Path.GetInvalidFileNameChars().Concat("/\\:*?\"<>|").Distinct().ToArray();
    public static async Task SaveAs(byte[] b, string name) { name = string.Concat(name.Select(c => BadCh.Contains(c) ? '_' : c)); var top = Shell.Me ?? throw new JohaException("Oyna yo'q"); var f = await top.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { SuggestedFileName = name, DefaultExtension = Path.GetExtension(name).TrimStart('.') }); if (f == null) return; await using var s = await f.OpenWriteAsync(); s.SetLength(0); await s.WriteAsync(b); Shell.Say(Tr.T("Saqlandi: ") + f.Name); }
    public static async Task<(string name, byte[] data)?> OpenFile(string title, params string[] ext) { var r = await Shell.Me!.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = Tr.T(title), FileTypeFilter = ext.Length == 0 ? null : new[] { new FilePickerFileType(string.Join(", ", ext)) { Patterns = ext.Select(e => "*." + e).ToList() } } }); if (r.Count == 0) return null; await using var s = await r[0].OpenReadAsync(); using var m = new MemoryStream(); await s.CopyToAsync(m); return (r[0].Name, m.ToArray()); }
    public static async Task Table(TableDoc t) { var c = Rec.Of("name", Net.Set("clinic_name"), "address", Net.Set("clinic_address"), "phone", Net.Set("clinic_phone")); await Preview(Docs.TableDocument(t, c), "report", t.Title); }
    /// <summary>Jadvalni 8 formatdan biriga chiqarish menyusi.</summary>
    public static Button ExportBtn(Func<TableDoc> doc) { var b = new Button { Content = U.H(7, new Ico("download", 15), U.T("Eksport"), new Ico("chevron-down", 13)) }; b.Click += (_, _) => { var m = new ContextMenu(); foreach (var (f, n, ic) in new[] { ("xlsx", "Excel (.xlsx)", "file-spreadsheet"), ("pdf", "PDF", "file-text"), ("docx", "Word (.docx)", "file-text"), ("csv", "CSV", "table"), ("xml", "XML", "file-text"), ("json", "JSON", "file-text"), ("html", "HTML fayl", "file-text"), ("txt", "Matn (.txt)", "type") }) { var it = new MenuItem { Header = n, Icon = new Ico(ic, 15) }; it.Click += (_, _) => U.Go(async () => { if (!Net.Can("rep.export")) throw new JohaException("Faylga chiqarish huquqingiz yo'q"); var d = doc(); await SaveAs(Export.Make(d, f), $"{d.Title}_{DateTime.Now:yyyyMMdd}.{f}"); }); m.Items.Add(it); } m.Items.Add(new Separator()); var p = new MenuItem { Header = Tr.T("Chop etish"), Icon = new Ico("printer", 15) }; p.Click += (_, _) => U.Go(() => Table(doc())); m.Items.Add(p); m.Open(b); }; return b; }
}

/// <summary>Bir buyurtmaning bir necha qog'ozi: chapda ro'yxat (Probel belgilaydi), o'ngda chekning o'zi.</summary>
public static class SlipDlg
{
    public static Control Paper(Doc d, double z = 1.5) { var img = new Image { Source = Printer.Img(d, 0, 200), Width = d.W * z, Height = d.H * z }; var g = new Avalonia.Media.StreamGeometry(); double w = d.W * z + 24, st = 7; int n = (int)Math.Ceiling(w / st); using (var c = g.Open()) { c.BeginFigure(new Point(0, 0), true); for (int i = 0; i < n; i++) { c.LineTo(new Point(i * st + st / 2, 5)); c.LineTo(new Point((i + 1) * st, 0)); } c.EndFigure(true); } var teeth = new Avalonia.Controls.Shapes.Path { Data = g, Fill = Avalonia.Media.Brushes.White, Height = 6, Width = n * st, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, ClipToBounds = true }; return new StackPanel { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, Margin = new(20, 18), Children = { new Border { Background = Avalonia.Media.Brushes.White, Padding = new(12, 12, 12, 8), Width = n * st, Child = img }, teeth } }; }
    public static async Task Open(List<(string key, string name, Doc doc)> L, string title, Func<IEnumerable<(string, string, Doc)>, Task> print)
    {
        var host = new ScrollViewer { HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto }.Res(ScrollViewer.BackgroundProperty, "Bench"); var g = new JGrid("", new GCol("name", "Qog'oz", 200) { Flex = true, Bold = true }) { Checks = true, Sticky = true, Items = L.Select((s, i) => Rec.Of("id", i + 1, "name", s.name)).ToList() }; foreach (var r in g.Items) g.Marked.Add(r); g.Pick = r => { if (r == null) return; var p = Paper(L[r.I("id") - 1].doc); host.Content = p; Anim.Enter(p, 0, -14, 180); }; g.Select(_ => true); if (host.Content == null) host.Content = Paper(L[0].doc); bool one = L.Count == 1; var body = one ? (Control)host : U.Cols("230,*", U.Sheet(g).M(10, 10, 4, 10), host); var d = new Dlg(title, body, one ? 420 : 680, 760, 0, "receipt-text"); d.Side(U.Btn("", "file-down", () => { var s = L[Math.Max(0, (g.Current?.I("id") ?? 1) - 1)]; return Printer.SaveAs(s.doc.Pdf(s.name), title + ".pdf"); }, "flat", "PDF saqlash")).Side(U.Btn("", "settings-2", Printer.Setup, "flat", "Printerlar")); d.Cancel("Yopish").Main("Chop etish", async () => { var q = g.Shown.Where(g.Marked.Contains).Select(r => L[r.I("id") - 1]).ToList(); if (q.Count == 0) throw new JohaException("Chop etiladigan qog'ozni belgilang"); await print(q); return true; }, "printer"); d.KeyDown += (_, e) => { if (e.Key == Avalonia.Input.Key.F9) { U.Go(async () => { await print(g.Shown.Where(g.Marked.Contains).Select(r => L[r.I("id") - 1])); d.Close(); }, d); e.Handled = true; } }; await d.Open();
    }
}
