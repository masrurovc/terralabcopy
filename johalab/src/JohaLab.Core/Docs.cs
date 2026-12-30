using System.Reflection;
using System.Text;
using SkiaSharp;

namespace JohaLab;

/// <summary>Chop etiladigan hujjatlar: vektor sahifalar bir marta chiziladi, keyin PDF, ekran va printerga beriladi.</summary>
public sealed class Doc : IDisposable
{
    public readonly List<SKPicture> Pages = new(); public readonly float W, H; SKPictureRecorder? rec; public SKCanvas C = null!;
    public Doc(double wMm, double hMm) { W = (float)(wMm * Mm); H = (float)(hMm * Mm); }
    public const double Mm = 72 / 25.4;
    public void Begin() { End(); rec = new SKPictureRecorder(); C = rec.BeginRecording(new SKRect(0, 0, W, H)); }
    public void End() { if (rec != null) { Pages.Add(rec.EndRecording()); rec.Dispose(); rec = null; } }
    public byte[] Pdf(string title = "JohaLAB")
    {
        End(); using var ms = new MemoryStream();
        using (var d = SKDocument.CreatePdf(ms, new SKDocumentPdfMetadata { Title = title, Creator = "JohaLAB", RasterDpi = 300, EncodingQuality = 92 })) { foreach (var p in Pages) { var c = d.BeginPage(W, H); c.DrawPicture(p); d.EndPage(); } d.Close(); }
        return ms.ToArray();
    }
    /// <summary>Bir nechta hujjatni bitta PDF ga yig'ish: har bet o'z o'lchamida qoladi.</summary>
    public static byte[] Join(string title, IEnumerable<Doc> docs)
    {
        using var ms = new MemoryStream(); using (var d = SKDocument.CreatePdf(ms, new SKDocumentPdfMetadata { Title = title, Creator = "JohaLAB", RasterDpi = 300, EncodingQuality = 92 })) { foreach (var x in docs) { x.End(); foreach (var p in x.Pages) { var c = d.BeginPage(x.W, x.H); c.DrawPicture(p); d.EndPage(); } } d.Close(); }
        return ms.ToArray();
    }
    public SKBitmap Bitmap(int page, double dpi) { End(); float k = (float)(dpi / 72); var b = new SKBitmap(Math.Max(1, (int)Math.Round(W * k)), Math.Max(1, (int)Math.Round(H * k)), SKColorType.Bgra8888, SKAlphaType.Premul); using var c = new SKCanvas(b); c.Clear(SKColors.White); c.Scale(k); c.DrawPicture(Pages[page]); c.Flush(); return b; }
    public byte[] Png(int page, double dpi) { using var b = Bitmap(page, dpi); using var i = SKImage.FromBitmap(b); using var d = i.Encode(SKEncodedImageFormat.Png, 100); return d.ToArray(); }
    public void Dispose() { End(); foreach (var p in Pages) p.Dispose(); }
}

public static partial class Docs
{
    public static readonly SKTypeface Reg = Load("JohaText-Regular"), Med = Load("JohaText-Medium"), Semi = Load("JohaText-SemiBold"), Bold = Load("JohaText-Bold"), Disp = Load("JohaDisplay-Regular");
    static SKTypeface Load(string n) { using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("font." + n + ".ttf")!; using var m = new MemoryStream(); s.CopyTo(m); return SKTypeface.FromData(SKData.CreateCopy(m.ToArray())); }
    static readonly Lazy<Dictionary<string, SKPath>> Mark = new(() => { using var r = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("mark.txt")!); return r.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(l => l.Split('\t')).ToDictionary(p => p[0], p => SKPath.ParseSvgPathData(p[1].Trim())); });
    public static readonly SKColor Navy = new(0x0A, 0x17, 0x47), Blue = new(0x0B, 0x5C, 0xFF), Mute = new(0x5B, 0x67, 0x85), Line = new(0xD3, 0xDB, 0xEC), Red = new(0xC8, 0x1E, 0x3A), Soft = new(0xF3, 0xF6, 0xFC);

    public static SKPaint P(SKTypeface f, double size, SKColor c, SKTextAlign a = SKTextAlign.Left) => new() { Typeface = f, TextSize = (float)size, Color = c, IsAntialias = true, TextAlign = a, SubpixelText = true };
    public static float Tw(string s, SKTypeface f, double size) { using var p = P(f, size, SKColors.Black); return p.MeasureText(s); }
    public static void T(SKCanvas c, string s, double x, double y, SKTypeface f, double size, SKColor col, SKTextAlign a = SKTextAlign.Left) 
    {
        if (string.IsNullOrEmpty(s)) return; int k = s.IndexOf("10^", StringComparison.Ordinal); if (k >= 0 && k + 3 < s.Length && (char.IsDigit(s[k + 3]) || s[k + 3] == '-')) // daraja: 10^9 yozuvi ustki raqam bilan chiqadi
        {
            int e = k + 4; while (e < s.Length && char.IsDigit(s[e])) e++; string h = s[..(k + 2)], up = s[(k + 3)..e], t = s[e..]; double us = size * .68, wh = Tw(h, f, size), wu = Tw(up, f, us) + size * .04, w = wh + wu + Tw(t, f, size); x -= a == SKTextAlign.Center ? w / 2 : a == SKTextAlign.Right ? w : 0; T(c, h, x, y, f, size, col); T(c, up, x + wh + size * .02, y - size * .36, f, us, col); T(c, t, x + wh + wu, y, f, size, col); return;
        }
        using var p = P(f, size, col, a); c.DrawText(s, (float)x, (float)y, p);
    }
    public static List<string> Wrap(string s, SKTypeface f, double size, double w)
    {
        var res = new List<string>(); using var p = P(f, size, SKColors.Black);
        foreach (var para in (s ?? "").Replace("\r", "").Split('\n'))
        {
            var cur = "";
            foreach (var wd in para.Split(' '))
            {
                var t = cur == "" ? wd : cur + " " + wd; if (p.MeasureText(t) <= w || cur == "" && p.MeasureText(wd) <= w) { cur = t; continue; }
                if (cur != "") { res.Add(cur); cur = ""; }
                var x = wd; while (x.Length > 1 && p.MeasureText(x) > w) { int n = Math.Max(1, (int)p.BreakText(x, (float)w)); res.Add(x[..n]); x = x[n..]; } cur = x;
            }
            res.Add(cur);
        }
        return res;
    }
    public static double Tb(SKCanvas c, string s, double x, double y, double w, SKTypeface f, double size, SKColor col, double lh = 1.3, SKTextAlign a = SKTextAlign.Left) { foreach (var l in Wrap(s, f, size, w)) { T(c, l, a == SKTextAlign.Center ? x + w / 2 : a == SKTextAlign.Right ? x + w : x, y, f, size, col, a); y += size * lh; } return y; }
    public static void R(SKCanvas c, double x, double y, double w, double h, SKColor col, double r = 0) { using var p = new SKPaint { Color = col, IsAntialias = r > 0 }; if (r > 0) c.DrawRoundRect((float)x, (float)y, (float)w, (float)h, (float)r, (float)r, p); else c.DrawRect((float)x, (float)y, (float)w, (float)h, p); }
    public static void L(SKCanvas c, double x0, double y0, double x1, double y1, SKColor col, double w = 0.6) { using var p = new SKPaint { Color = col, StrokeWidth = (float)w, IsStroke = true, IsAntialias = true }; c.DrawLine((float)x0, (float)y0, (float)x1, (float)y1, p); }
    public static void DrawMark(SKCanvas c, double x, double y, double h, bool onLight = true)
    {
        c.Save(); c.Translate((float)x, (float)y); float k = (float)(h / 700); c.Scale(k); c.Translate(-150, -260);
        foreach (var (n, p) in Mark.Value) { using var q = new SKPaint { IsAntialias = true, Color = n is "liquid" ? Blue : n is "orbit" ? new SKColor(0x10, 0xA8, 0xF5) : onLight ? Navy : SKColors.White }; c.DrawPath(p, q); }
        c.Restore();
    }
    /// <summary>Rasm chetidagi bo'sh (oq yoki shaffof) hoshiyani kesadi: yuklangan logotip qog'ozda kichrayib qolmaydi.</summary>
    static SKBitmap Trim(SKBitmap d) { int x0 = d.Width, y0 = d.Height, x1 = -1, y1 = -1; var px = d.Pixels; for (int y = 0; y < d.Height; y++) for (int x = 0; x < d.Width; x++) { var p = px[y * d.Width + x]; if (p.Alpha < 24 || p.Red > 244 && p.Green > 244 && p.Blue > 244) continue; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; } if (x1 <= x0 || y1 <= y0) return d; var r = new SKBitmap(x1 - x0 + 1, y1 - y0 + 1); using var c = new SKCanvas(r); c.Clear(SKColors.Transparent); c.DrawBitmap(d, -x0, -y0); return r; }
    static void Img(SKCanvas c, string b64, double x, double y, double w, double h, bool right = false, bool center = false)
    { try { using var d0 = SKBitmap.Decode(System.Convert.FromBase64String(b64)); if (d0 == null) return; using var d = Trim(d0); double k = Math.Min(w / d.Width, h / d.Height), iw = d.Width * k, ih = d.Height * k; using var p = new SKPaint { FilterQuality = SKFilterQuality.High, IsAntialias = true }; c.DrawBitmap(d, SKRect.Create((float)(right ? x + w - iw : center ? x + (w - iw) / 2 : x), (float)(y + (h - ih) / 2), (float)iw, (float)ih), p); } catch { } }
    public static void Qr(SKCanvas c, string text, double x, double y, double s)
    {
        using var g = new QRCoder.QRCodeGenerator(); using var d = g.CreateQrCode(text, QRCoder.QRCodeGenerator.ECCLevel.M); var m = d.ModuleMatrix; int n = m.Count; double k = s / n; using var p = new SKPaint { Color = SKColors.Black };
        for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) if (m[i][j]) c.DrawRect((float)(x + j * k), (float)(y + i * k), (float)k + 0.05f, (float)k + 0.05f, p);
    }

    // ---- Code 128 ----
    static readonly string[] C128 = "212222 222122 222221 121223 121322 131222 122213 122312 132212 221213 221312 231212 112232 122132 122231 113222 123122 123221 223211 221132 221231 213212 223112 312131 311222 321122 321221 312212 322112 322211 212123 212321 232121 111323 131123 131321 112313 132113 132311 211313 231113 231311 112133 112331 132131 113123 113321 133121 313121 211331 231131 213113 213311 213131 311123 311321 331121 312113 312311 332111 314111 221411 431111 111224 111422 121124 121421 141122 141221 112214 112412 122114 122411 142112 142211 241211 221114 413111 241112 134111 111242 121142 121241 114212 124112 124211 411212 421112 421211 212141 214121 412121 111143 111341 131141 114113 114311 411113 411311 113141 114131 311141 411131 211412 211214 211232 2331112".Split(' ');
    public static List<bool> Code128(string s)
    {
        var v = new List<int>(); int i = 0; bool cm = false; int Dg(int p) { int n = 0; while (p + n < s.Length && char.IsDigit(s[p + n])) n++; return n; }
        cm = Dg(0) >= 4 && (Dg(0) % 2 == 0 || Dg(0) >= 6); v.Add(cm && Dg(0) % 2 == 0 ? 105 : 104); cm = v[0] == 105;
        while (i < s.Length)
        {
            if (cm) { if (Dg(i) >= 2) { v.Add(int.Parse(s.Substring(i, 2))); i += 2; } else { v.Add(100); cm = false; } }
            else { if (Dg(i) >= 4 && Dg(i) % 2 == 0) { v.Add(99); cm = true; } else { int c = s[i] - 32; v.Add(c is < 0 or > 94 ? 0 : c); i++; } }
        }
        int sum = v[0]; for (int k = 1; k < v.Count; k++) sum += v[k] * k; v.Add(sum % 103); v.Add(106);
        var b = new List<bool>(); foreach (var x in v) { bool on = true; foreach (var ch in C128[x]) { for (int k = 0; k < ch - '0'; k++) b.Add(on); on = !on; } } return b;
    }
    /// <summary>Termoprinter nuqtalari zichligi: chiziq eni butun nuqtaga tushsa, skaner birinchi urinishda o'qiydi. Ikki yonida bo'sh joy qoladi.</summary>
    [ThreadStatic] public static double Grid;
    public static void Bar(SKCanvas c, string s, double x, double y, double w, double h, bool snap = false)
    { if (s == "") return; var b = Code128(s); double k = w / b.Count; if (snap) { double g = Grid > 0 ? Grid : 203; k = Math.Max(1, Math.Floor(w * g / 72 / (b.Count + 16))) * 72 / g; x = Math.Round((x + (w - k * b.Count) / 2) * g / 72) * 72 / g; y = Math.Round(y * g / 72) * 72 / g; } using var p = new SKPaint { Color = SKColors.Black, IsAntialias = false }; for (int i = 0; i < b.Count;) { if (!b[i]) { i++; continue; } int j = i; while (j < b.Count && b[j]) j++; c.DrawRect((float)(x + i * k), (float)y, (float)((j - i) * k), (float)h, p); i = j; } }

    // ---- natija blanki ----
    static readonly Dictionary<string, (string uz, string ru, string en)> W = new()
    {
        ["title"] = ("Laboratoriya tekshiruvi natijasi", "Результат лабораторного исследования", "Laboratory report"), ["patient"] = ("Bemor", "Пациент", "Patient"), ["dob"] = ("Tug'ilgan sana", "Дата рождения", "Date of birth"), ["sex"] = ("Jinsi", "Пол", "Sex"), ["m"] = ("erkak", "мужской", "male"), ["f"] = ("ayol", "женский", "female"),
        ["no"] = ("Buyurtma №", "Заказ №", "Order No."), ["card"] = ("Karta №", "Карта №", "Card No."), ["taken"] = ("Namuna olindi", "Взятие пробы", "Collected"), ["ready"] = ("Tasdiqlandi", "Утверждено", "Validated"), ["doctor"] = ("Yo'llagan shifokor", "Направил врач", "Referred by"), ["org"] = ("Tashkilot", "Организация", "Organization"),
        ["name"] = ("Ko'rsatkich", "Показатель", "Test"), ["val"] = ("Natija", "Результат", "Result"), ["unit"] = ("Birlik", "Ед. изм.", "Unit"), ["ref"] = ("Me'yor", "Референс", "Reference"), ["prev"] = ("Oldingi", "Предыдущий", "Previous"), ["method"] = ("Usul", "Метод", "Method"), ["comment"] = ("Izoh", "Комментарий", "Comment"),
        ["lab"] = ("Laborant", "Лаборант", "Performed by"), ["clin"] = ("Shifokor-laborant", "Врач-лаборант", "Validated by"), ["page"] = ("bet", "стр.", "page"), ["org_"] = ("Mikroorganizm", "Микроорганизм", "Organism"), ["abx"] = ("Antibiotik", "Антибиотик", "Antibiotic"), ["mic"] = ("MIC, mg/L", "МПК, мг/л", "MIC, mg/L"), ["zone"] = ("Zona, mm", "Зона, мм", "Zone, mm"), ["sir"] = ("Sezgirlik", "Чувств.", "S/I/R"),
        ["nogrowth"] = ("O'sish aniqlanmadi", "Рост не обнаружен", "No growth"), ["check"] = ("Haqiqiyligini tekshirish", "Проверка подлинности", "Verify authenticity"), ["part"] = ("Natijalarning bir qismi. Qolganlari tayyorlanmoqda.", "Часть результатов. Остальные в работе.", "Partial report. Remaining tests are in progress."), ["age"] = ("yoshi", "возраст", "age"),
        ["pname"] = ("Bemorning F.I.Sh.", "Ф.И.О. пациента", "Patient name"), ["dobsex"] = ("Tug'ilgan sana, jinsi", "Дата рождения, пол", "Date of birth, sex"), ["odate"] = ("Buyurtma sanasi", "Дата заказа", "Order date"), ["rdate"] = ("Tayyor bo'lgan sana", "Дата выполнения", "Completion date"), ["restitle"] = ("Tahlil\nnatijalari", "Результаты\nанализов", "Test\nresults"), ["sample"] = ("namuna", "проба", "sample"), ["by"] = ("Tahlilni bajardi", "Анализ выполнил(а)", "Performed by"), ["okby"] = ("Tasdiqladi", "Проверил(а)", "Validated by"), ["signl"] = ("Imzo", "Подпись", "Signature"), ["legend"] = ("me'yordan tashqaridagi natija", "результат вне референсных значений", "result outside the reference range"), ["addr"] = ("Manzil", "Адрес", "Address"), ["tel"] = ("Tel.", "Тел.", "Phone"), ["lic"] = ("Litsenziya", "Лицензия", "License"), ["scan"] = ("Haqiqiyligini\ntekshirish", "Проверка\nподлинности", "Verify\nthis report"), ["concl"] = ("Xulosa", "Заключение", "Conclusion"), ["graph"] = ("Diapazon", "Диапазон", "Range"), ["draft"] = ("Qoralama", "Черновик", "Draft"),
        ["note"] = ("Natijani davolovchi shifokor talqin qiladi. Bu hujjat tashxis emas.", "Результат интерпретирует лечащий врач. Не является диагнозом.", "Results must be interpreted by the treating physician.")
    };
    public static string Tr(string k, string lang) => W.TryGetValue(k, out var v) ? lang == "ru" ? v.ru : lang == "en" ? v.en : v.uz : k;
    public static string DefaultLayout() => """{"page":"A4","margin":14,"lang":"uz","size":9.5,"accent":"#0B5CFF","blocks":[{"t":"header","logo":true},{"t":"title"},{"t":"patient","fields":["patient","dob","sex","card","no","taken","ready","doctor","org"]},{"t":"results","cols":["name","val","unit","ref","graph"],"group":true,"method":true},{"t":"sign","stamp":true},{"t":"qr"},{"t":"text","text":"","note":true}]}""";
    /// <summary>Klinika va Terra foydalanuvchilariga tanish tuzilish: uch qismli sarlavha, o'rtada raqam, bemor jadvali, bo'lim tasmalari, imzo qatori.</summary>
    public static string ClassicLayout() => """{"page":"A4","margin":12,"lang":"uz","size":9.4,"accent":"#0B5CFF","style":"klassik","blocks":[{"t":"head3","h":58,"qr":true},{"t":"orderno"},{"t":"card"},{"t":"results","style":"band","cols":["name","val","ref","unit","graph"],"group":true,"code":true,"sample":true,"method":false},{"t":"sign2","stamp":true},{"t":"text","text":"","note":true}]}""";
    static SKColor Tint(SKColor c, double k) => new((byte)(255 - (255 - c.Red) * k), (byte)(255 - (255 - c.Green) * k), (byte)(255 - (255 - c.Blue) * k)); static SKColor Deep(SKColor c, double k) => new((byte)(c.Red * (1 - k)), (byte)(c.Green * (1 - k)), (byte)(c.Blue * (1 - k)));
    static void Dash(SKCanvas c, double x0, double y0, double x1, double y1, SKColor col) { using var p = new SKPaint { Color = col, StrokeWidth = .6f, IsStroke = true, IsAntialias = true, PathEffect = SKPathEffect.CreateDash(new[] { 2.4f, 2.2f }, 0) }; c.DrawLine((float)x0, (float)y0, (float)x1, (float)y1, p); }
    static SKColor Col(string s, SKColor d) => SKColor.TryParse(s, out var c) ? c : d;

    /// <summary>Muharrir uchun: har elementning qog'ozdagi joyi (sahifa, tartib raqami, to'rtburchak pt da). Oddiy chop etishda bo'sh.</summary>
    [ThreadStatic] public static List<(int page, int i, SKRect r)>? Marks; static SKRect Sr(double x, double y, double w, double h) => SKRect.Create((float)x, (float)y, (float)w, (float)h);
    /// <summary>Klassik blank ikkinchi betga ozgina o'tib ketsa, shrift bir oz kichrayib bitta betga sig'adi.</summary>
    public static Doc Blank(Rec lay, Rec d)
    {
        if (lay.S("style") != "klassik") return Draw(lay, d, 0); double fs = lay.D("size", 9.4); int n; using (var t = Draw(lay, d, 0)) n = t.Pages.Count; if (n > 1 && lay["fit"] is not false) foreach (var k in new[] { .95, .9, .85, .81 }) { var q = new Rec(lay) { ["size"] = Math.Max(7.4, fs * k), ["tight"] = k }; using var t = Draw(q, d, 0); if (t.Pages.Count < n) { lay = q; n = t.Pages.Count; if (n == 1) break; } } return Draw(lay, d, n);
    }
    static Doc Draw(Rec lay, Rec d, int pages)
    {
        Marks?.Clear(); var all_ = lay.Rs("blocks"); bool a5 = lay.S("page") == "A5"; double W_ = a5 ? 148 : 210, H_ = a5 ? 210 : 297; var doc = new Doc(W_, H_); double m = lay.D("margin", 14) * Doc.Mm, w = doc.W - 2 * m, fs = lay.D("size", 9.5), y = 0; string lang = lay.S("lang", "uz"); var acc = Col(lay.S("accent"), Blue);
        string X(string k) => Tr(k, lang); var cl = d.R("clinic") ?? new Rec(); int page = 0; string foot = $"{X("no")} {d.S("no")}   {d.S("patient")}";
        void Foot() { if (d.B("draft")) { doc.C.Save(); doc.C.Translate((float)(doc.W / 2), (float)(doc.H * .56)); doc.C.RotateDegrees(-32); T(doc.C, X("draft"), 0, 0, Disp, 62, new SKColor(0x0B, 0x5C, 0xFF, 24), SKTextAlign.Center); doc.C.Restore(); } if (pages > 0) { T(doc.C, foot, m, doc.H - m + 13, Reg, 7.2, Mute); T(doc.C, lang == "uz" ? $"{page}-bet, jami {pages}" : lang == "ru" ? $"Стр. {page} из {pages}" : $"Page {page} of {pages}", m + w, doc.H - m + 13, Med, 7.6, Navy, SKTextAlign.Right); return; } L(doc.C, m, doc.H - m + 4, m + w, doc.H - m + 4, Line, 0.5); T(doc.C, foot, m, doc.H - m + 14, Reg, 7.5, Mute); T(doc.C, X("page") + " " + page, m + w, doc.H - m + 14, Reg, 7.5, Mute, SKTextAlign.Right); }
        void New() { if (page > 0) Foot(); doc.Begin(); page++; y = m; foreach (var q in lay.Rs("blocks")) if (q.S("t") == "free" && (q.S("pg") == "all" || q.S("pg") == "" && page == 1)) Free(q); }
        bool Need(double h) { if (y + h <= doc.H - m - 6) return false; New(); return true; }
        string BF(string f) => System.Text.RegularExpressions.Regex.Replace(f, @"\{(\w+)\}", q => q.Groups[1].Value switch { "clinic" => cl.S("name"), "address" => cl.S("address"), "clinic_phone" => cl.S("phone"), "license" => cl.S("license"), "dob" => Dt.YmdStr(d.L("dob")), "sex" => d.I("sex") == 1 ? X("m") : d.I("sex") == 2 ? X("f") : "", "date" => Dt.Full(d.L("at")), "taken" => Dt.Full(d.L("taken")), "ready" => Dt.Full(d.L("ready")), "today" => Dt.Full(Dt.Now), var k => d.S(k) }); static SKTextAlign Al(Rec b) => b.S("a") switch { "c" => SKTextAlign.Center, "r" => SKTextAlign.Right, _ => SKTextAlign.Left }; double Ax(Rec b, double x, double box, double wd) => b.S("a") switch { "c" => x + (box - wd) / 2, "r" => x + box - wd, _ => x }; static SKTypeface Tf(Rec b) => b.B("b") ? Bold : Reg;
        // sahifaning istalgan joyiga qo'yiladigan element: o'rni varaqning chap yuqori burchagidan, mm da
        void Free(Rec b)
        {
            double fx = b.D("x") * Doc.Mm, fy = b.D("y") * Doc.Mm, bw = Math.Max(4, b.D("w", 40) * Doc.Mm), bh = Math.Max(2, b.D("h", 20) * Doc.Mm); Marks?.Add((page - 1, all_.IndexOf(b), Sr(fx, fy, bw, bh))); int al = (int)Math.Clamp(b.D("op", 100) * 2.55, 10, 255); if (al < 255) doc.C.SaveLayer(new SKPaint { Color = SKColors.White.WithAlpha((byte)al) }); switch (b.S("f", "text"))
            { case "image": if (b.S("img") != "") Img(doc.C, b.S("img"), fx, fy, bw, bh, b.S("a") == "r", b.S("a") == "c"); break; case "qr": if (BF(b.S("text")).Trim() is { Length: > 0 } qv) Qr(doc.C, qv, fx, fy, Math.Min(bw, bh)); break; case "bar": if (BF(b.S("text", "{no}")).Trim() is { Length: > 0 } bv) Bar(doc.C, bv, fx, fy, bw, bh); break; case "line": R(doc.C, fx, fy, bw, Math.Max(.4, b.D("size", 1)), Col(b.S("color"), Navy)); break; case "rect": { using var pn = new SKPaint { Color = Col(b.S("color"), Navy), IsStroke = !b.B("b"), StrokeWidth = (float)Math.Max(.4, b.D("size", 1)), IsAntialias = true }; doc.C.DrawRoundRect((float)fx, (float)fy, (float)bw, (float)bh, 3, 3, pn); break; } default: { double sz = b.D("size", 9), ty = fy + sz; foreach (var ln in BF(b.S("text")).Split('\n')) ty = Tb(doc.C, ln == "" ? " " : ln, fx, ty, bw, Tf(b), sz, Col(b.S("color"), Navy), 1.3, Al(b)); break; } }
            if (al < 255) doc.C.Restore();
        }
        New(); double w0 = w, zk = 1, zy = 0;
        // bo'lak kattaligi: shu bo'lak o'z joyida kattalashtirib yoki kichraytirib chiziladi, eni sahifaga sig'averadi
        void Zoom(Rec b, double least) { zk = Math.Clamp(b.D("k", 100), 40, 250) / 100; if (zk == 1) return; Need(least * zk); zy = y; doc.C.Save(); doc.C.Translate((float)m, (float)y); doc.C.Scale((float)zk); doc.C.Translate((float)-m, (float)-y); w = w0 / zk; } void Unzoom() { if (zk == 1) return; doc.C.Restore(); y = zy + (y - zy) * zk; w = w0; zk = 1; }
        foreach (var b in all_)
        {
            int p0 = page; double yA = y; if (b.S("t") is "header" or "head3" or "title" or "patient" or "orderno" or "card" or "sign" or "sign2" or "qr") Zoom(b, b.S("t") switch { "header" or "head3" => b.D("h", 58) + 40, "patient" or "card" => 110, "sign" or "sign2" => 78, "qr" => 58, _ => 30 }); double fsWas = fs; if (b.S("t") == "results" && b.D("size") >= 5) fs = Math.Min(20, b.D("size")) * lay.D("tight", 1); switch (b.S("t"))
            {
                case "header":
                    {
                        double lh = b.D("h", 44), ns = b.D("ns", 14), ts = b.D("ts", 8); if (b.B("logo")) { if (cl.S("logo") != "") Img(doc.C, cl.S("logo"), m, y, lh * 2.2, lh); else DrawMark(doc.C, m, y, lh * 0.95); }
                        double tx = m + (b.B("logo") ? (cl.S("logo") != "" ? lh * 2.2 + 8 : lh * 1.45 + 8) : 0); T(doc.C, cl.S("name", "Laboratoriya"), tx, y + ns, Semi, ns, Navy);
                        double yy = y + ns * 1.35 + ts; foreach (var s in new[] { cl.S("address"), string.Join("   ", new[] { cl.S("phone"), cl.S("email"), cl.S("site") }.Where(s => s != "")), cl.S("license") is { Length: > 0 } lic && !lic.StartsWith("Lits") && !lic.StartsWith("Лиц") ? "Litsenziya " + lic : cl.S("license") }.Where(s => s != "")) { yy = Tb(doc.C, s, tx, yy, m + w - tx, Reg, ts, Mute, 1.35); }
                        y = Math.Max(y + lh, yy - 6) + 8; R(doc.C, m, y, w, 1.6, acc); y += 14; break;
                    }
                case "title": T(doc.C, b.S("text", X("title")), m, y + 10, Semi, 13, Navy); y += 22; if (d.B("partial")) { T(doc.C, X("part"), m, y, Med, 8.5, Red); y += 12; } break;
                case "patient":
                    {
                        var F = new List<(string, string)>();
                        foreach (var k in b.Arr("fields").Select(Val.S)) { var v = k switch { "patient" => d.S("patient"), "dob" => Dt.YmdStr(d.L("dob")) + (d.S("age") != "" ? "  (" + d.S("age") + ")" : ""), "sex" => d.I("sex") == 1 ? X("m") : d.I("sex") == 2 ? X("f") : "", "taken" => Dt.Full(d.L("taken")), "ready" => Dt.Full(d.L("ready")), _ => d.S(k) }; if (v.Trim() != "") F.Add((X(k), v)); }
                        int cols = 2; double cw = w / cols; int rows = (F.Count + 1) / 2; double rh = fs + 5.5; Need(rows * rh + 14); R(doc.C, m, y - 2, w, rows * rh + 9, Soft, 3); double y0 = y + fs + 2;
                        for (int i = 0; i < F.Count; i++) { double x = m + 8 + i / rows * cw, yy = y0 + i % rows * rh; T(doc.C, F[i].Item1, x, yy, Reg, fs - 1.2, Mute); double lx = x + cw * 0.36; var v = F[i].Item2; double sz = fs; var tf = i == 0 ? Semi : Med; while (sz > 6 && Tw(v, tf, sz) > cw * 0.64 - 14) sz -= 0.3; T(doc.C, v, lx, yy, tf, sz, Navy); }
                        y += rows * rh + 18; break;
                    }
                case "head3":
                    {
                        double lh = b.D("h", 58), nz = b.D("ns", 10.5), ts = b.D("ts", 7.8), lw = w * .36, rw = w * .2, ly = Tb(doc.C, cl.S("name"), m, y + nz * .86, lw, Semi, nz, Navy, 1.2) + ts * .3;
                        foreach (var (k, v) in new[] { ("addr", cl.S("address")), ("tel", cl.S("phone")), ("", string.Join("   ", new[] { cl.S("email"), cl.S("site") }.Where(q => q != ""))), ("lic", cl.S("license")) }) if (v != "") ly = Tb(doc.C, (k == "" ? "" : X(k) + (k == "tel" ? " " : ": ")) + v, m, ly, lw, Reg, ts, Mute, 1.32);
                        double cx0 = m + lw, cw = w - lw - rw; if (cl.S("logo") != "") Img(doc.C, cl.S("logo"), cx0, y - 2, cw, lh, false, true); else { DrawMark(doc.C, cx0 + cw / 2 - lh * .5, y - 2, lh * .72); var nm = cl.S("name") is { Length: > 0 and < 26 } z ? z : "JohaLAB"; double ns = 11.5; while (ns > 7 && Tw(nm, Disp, ns) > cw - 8) ns -= .4; T(doc.C, nm, cx0 + cw / 2, y + lh - 3, Disp, ns, Deep(acc, .15), SKTextAlign.Center); }
                        if (cl.S("eqa") != "") Img(doc.C, cl.S("eqa"), m + w - rw, y - 2, rw, lh, true); else if (b.B("qr") && d.S("qr") != "") { double q = Math.Clamp(b.D("qs", 46), 24, rw); Qr(doc.C, d.S("qr"), m + w - q + 3, y - 5, q); double qy = y + 6; foreach (var l in X("scan").Split('\n')) { T(doc.C, l, m + w - q - 2, qy, Reg, 6.6, Mute, SKTextAlign.Right); qy += 8.4; } T(doc.C, d.S("code"), m + w - q - 2, qy + 1, Med, 7, Navy, SKTextAlign.Right); }
                        y = Math.Max(Math.Max(y + lh, ly - 7), b.B("qr") && d.S("qr") != "" && cl.S("eqa") == "" ? y + Math.Clamp(b.D("qs", 46), 24, rw) - 6 : 0) + 7; R(doc.C, m, y, w, 1.8, acc); R(doc.C, m + w * .36, y, w * .44, 1.8, new SKColor(0x10, 0xB4, 0xF0)); y += 20; break;
                    }
                case "orderno": T(doc.C, X("no") + " " + d.S("no"), m + w / 2, y, Semi, 13, Navy, SKTextAlign.Center); y += 8; if (d.B("partial")) { T(doc.C, X("part"), m + w / 2, y + 5, Med, 8, Red, SKTextAlign.Center); y += 11; } break;
                case "card":
                    {
                        var F = new List<(string k, string v)> { ("pname", d.S("patient")), ("dobsex", Dt.YmdStr(d.L("dob")) + (d.S("age") != "" ? "  (" + d.S("age") + ")" : "") + (d.I("sex") is 1 or 2 ? ", " + X(d.I("sex") == 1 ? "m" : "f") : "")), ("odate", Dt.Full(d.L("at"))), ("rdate", Dt.Full(d.L("ready"))) }; if (d.S("doctor") != "") F.Add(("doctor", d.S("doctor"))); if (d.S("org") != "") F.Add(("org", d.S("org")));
                        double rh = 16.5, H = rh * F.Count, lw = w * .235, rw = w * .17, x1 = m + lw, x2 = m + w - rw; var clip = new SKRoundRect(SKRect.Create((float)m, (float)y, (float)w, (float)H), 4, 4); doc.C.Save(); doc.C.ClipRoundRect(clip, SKClipOperation.Intersect, true); R(doc.C, m, y, w, H, SKColors.White); R(doc.C, m, y, lw, H, acc); R(doc.C, x2, y, rw, H, Tint(acc, .1));
                        for (int i = 0; i < F.Count; i++) { double yy = y + i * rh; if (i > 0) { L(doc.C, m, yy, x1, yy, Tint(acc, .72), .7); L(doc.C, x1, yy, x2, yy, Tint(acc, .28), .7); } T(doc.C, X(F[i].k), m + 8, yy + 11.4, Med, 8.2, SKColors.White); var tf = i == 0 ? Bold : Semi; double sz = i == 0 ? 11 : 9.2; while (sz > 6 && Tw(F[i].v, tf, sz) > x2 - x1 - 12) sz -= .3; T(doc.C, F[i].v, (x1 + x2) / 2, yy + 11.8, tf, sz, Navy, SKTextAlign.Center); }
                        doc.C.Restore(); using (var p = new SKPaint { Color = acc, IsStroke = true, StrokeWidth = 1, IsAntialias = true }) doc.C.DrawRoundRect(clip, p); var ls = X("restitle").Split('\n'); double ty = y + H / 2 - (ls.Length - 1) * 7 + 4; foreach (var l in ls) { T(doc.C, l, x2 + rw / 2, ty, Semi, 11, Deep(acc, .35), SKTextAlign.Center); ty += 14; } y += H + 9; break;
                    }
                case "sign2":
                    {
                        Need(72); y += 16; double hw = w * .5; int k = 0; foreach (var (lb, who, sg) in new[] { ("by", d.S("lab_by"), d.S("lab_sign")), ("okby", d.S("clin_by"), d.S("clin_sign")) }) { double x = m + 6 + k++ * hw; T(doc.C, X(lb), x, y, Reg, 8, Mute); T(doc.C, who == "" ? "" : who, x, y + 13, Semi, 9.6, Navy); if (sg != "") Img(doc.C, sg, x, y + 40 - b.D("sh", 26), 160, b.D("sh", 26)); L(doc.C, x, y + 40, x + hw * .72, y + 40, Navy, .8); T(doc.C, X("signl"), x, y + 49, Reg, 7, Mute); }
                        if (b.B("stamp") && cl.S("stamp") != "") { double st = b.D("st", 74); Img(doc.C, cl.S("stamp"), m + w * .5 - 21 - st / 2, y + 27 - st / 2, st, st); } y += 62; break;
                    }
                case "results": if (b.S("style") == "band") Band(b); else Results(b); break;
                case "sign":
                    {
                        Need(64); y += 6; double x = m; foreach (var (k, who, sg) in new[] { ("lab", d.S("lab_by"), d.S("lab_sign")), ("clin", d.S("clin_by"), d.S("clin_sign")) }) { if (who == "") continue; T(doc.C, X(k), x, y + 10, Reg, 8, Mute); if (sg != "") Img(doc.C, sg, x, y + 38 - b.D("sh", 28), 160, b.D("sh", 28)); L(doc.C, x, y + 38, x + w * 0.3, y + 38, Line, 0.8); T(doc.C, who, x, y + 49, Med, 9, Navy); x += w * 0.36; }
                        if (b.B("stamp") && cl.S("stamp") != "") { double st = b.D("st", 70); Img(doc.C, cl.S("stamp"), m + w - 39 - st / 2, y + 29 - st / 2, st, st); } y += 62; break;
                    }
                case "qr": if (d.S("qr") != "") { Need(58); Qr(doc.C, d.S("qr"), m, y, 48); T(doc.C, X("check"), m + 56, y + 14, Med, 8.5, Navy); Tb(doc.C, d.S("qr_text", d.S("qr")), m + 56, y + 27, w - 60, Reg, 7.5, Mute); y += 58; } break;
                case "text": { var s = BF(b.S("text")); if (b.B("note")) s = s == "" ? X("note") : s + "\n" + X("note"); if (s == "") break; double sz = b.D("size", 8); if (sz < 3) sz = 8; foreach (var ln in s.Split('\n')) { var one = ln == "" ? " " : ln; Need(Wrap(one, Tf(b), sz, w).Count * sz * 1.35 + 4); y = Tb(doc.C, one, m, y + sz, w, Tf(b), sz, Col(b.S("color"), Mute), 1.35, Al(b)) - sz; } y += sz + 4; break; }
                case "image": if (b.S("img") != "") { double h = b.D("h", 60); Need(h); Img(doc.C, b.S("img"), m, y, w, h, b.S("a") == "r", b.S("a") == "c"); y += h + 6; } break;
                case "myqr": if (BF(b.S("text")).Trim() is { Length: > 0 } qv) { double q = Math.Clamp(b.D("h", 60), 20, 300); var cap = BF(b.S("cap")); Need(q + (cap != "" ? 14 : 4)); double qx = Ax(b, m, w, q); Qr(doc.C, qv, qx, y, q); y += q + 4; if (cap != "") y = Tb(doc.C, cap, m, y + 6, w, Reg, 7.6, Mute, 1.3, Al(b)); y += 4; } break;
                case "mybar": if (BF(b.S("text", "{no}")).Trim() is { Length: > 0 } bv) { double h = Math.Clamp(b.D("h", 30), 10, 200), bw = Math.Clamp(b.D("w", 50) * Doc.Mm, 40, w); Need(h + 16); double bx = Ax(b, m, w, bw); Bar(doc.C, bv, bx, y, bw, h); T(doc.C, bv, bx + bw / 2, y + h + 9, Med, 7.6, Navy, SKTextAlign.Center); y += h + 16; } break;
                case "table":
                    {
                        var rows = BF(b.S("text")).Split('\n').Where(q => q.Trim() != "").Select(q => q.Split('|').Select(z => z.Trim()).ToList()).ToList(); if (rows.Count == 0) break; int nc = rows.Max(q => q.Count); double cw = w / nc, sz = Math.Clamp(b.D("size", 8.6), 5, 24); for (int ri = 0; ri < rows.Count; ri++) { bool hd = ri == 0 && b.B("head"); var cs = Enumerable.Range(0, nc).Select(i => Wrap(i < rows[ri].Count ? rows[ri][i] : "", hd ? Semi : Reg, sz, cw - 10)).ToList(); double rh = cs.Max(q => Math.Max(1, q.Count)) * sz * 1.28 + 6; Need(rh); if (hd) R(doc.C, m, y, w, rh, acc, 2); for (int i = 0; i < nc; i++) { double ty = y + sz + 2.4; foreach (var l in cs[i]) { T(doc.C, l, m + i * cw + 5, ty, hd ? Semi : Reg, sz, hd ? SKColors.White : Navy); ty += sz * 1.28; } } y += rh; if (!hd) L(doc.C, m, y, m + w, y, Line, .6); } y += 8; break;
                    }
                case "line": y += 4; if (b.B("dash")) Dash(doc.C, m, y, m + w, y, Col(b.S("color"), Line)); else R(doc.C, m, y, w, Math.Clamp(b.D("size", .8), .3, 20), Col(b.S("color"), Line)); y += 6 + Math.Clamp(b.D("size", .8), .3, 20); break;
                case "space": y += b.D("h", 10); break;
                case "break": New(); break;
            }
            Unzoom(); fs = fsWas; if (Marks != null && b.S("t") is not ("free" or "break")) { int ix = all_.IndexOf(b); if (page == p0) Marks.Add((page - 1, ix, Sr(m - 3, yA - 9, w + 6, Math.Max(10, y - yA)))); else for (int g = p0; g <= page; g++) Marks.Add((g - 1, ix, g == p0 ? Sr(m - 3, yA - 6, w + 6, Math.Max(8, doc.H - m - yA)) : g == page ? Sr(m - 3, m - 6, w + 6, Math.Max(8, y - m)) : Sr(m - 3, m - 6, w + 6, doc.H - 2 * m))); }
        }
        foreach (var q in lay.Rs("blocks")) if (q.S("t") == "free" && q.S("pg") == "last") Free(q);
        Foot(); doc.End(); return doc;

        void Band(Rec b)
        {
            var cols = b.Arr("cols").Select(Val.S).ToList(); if (cols.Count == 0) cols = new() { "name", "val", "ref", "unit" }; bool anyAb = false; var band = Tint(acc, .11); double tk = lay.D("tight", 1); var dash = new SKColor(0xB9, 0xC5, 0xDB);
            foreach (var sec in d.Rs("sections"))
            {
                var items = sec.Rs("items"); bool micro = sec.I("kind") == 1; if (micro || sec.B("text")) { Title(sec); Results2(sec, b); continue; }
                var uc = cols.Where(c => c switch { "graph" => items.Any(i => i.Dn("lo") != null && i.Dn("hi") != null && i.Dn("num") != null), "prev" => items.Any(i => i.S("prev") != ""), "unit" => items.Any(i => i.S("unit") != ""), "ref" => items.Any(i => i.S("ref") != ""), _ => true }).ToList(); var wt = uc.Select(c => c switch { "name" => 4.2, "val" => 1.75, "unit" => 1.15, "ref" => 1.95, "graph" => 1.25, "prev" => 1.6, _ => 1.0 }).ToArray(); double ws = wt.Sum(); var cx = new double[uc.Count + 1]; for (int i = 0; i < uc.Count; i++) cx[i + 1] = cx[i] + wt[i] / ws * w;
                List<string>[] Cells(Rec it) => uc.Select((c, i) => Wrap(c switch { "val" => it.S("val"), "graph" => "", "name" => it.S("name") + (b.B("code") && it.S("code") is { Length: > 0 and < 9 } cd && !cd.StartsWith("P2") && !it.S("name").TrimEnd().EndsWith(')') && !it.S("name").Contains(cd) && items.Count > 1 ? $" ({cd})" : ""), _ => it.S(c) }, c == "val" ? Bold : c == "name" ? Med : Reg, c is "name" or "val" ? fs : fs - .6, cx[i + 1] - cx[i] - (c == "val" ? 22 : 10))).ToArray(); double Rh(Rec it) => it.B("head") ? 14.5 * tk : Cells(it).Max(q => q.Count) * fs * 1.2 + 4.2 * tk * tk;
                double full = 40 + items.Sum(Rh) + (sec.S("comment") != "" ? 20 : 0); if (full > doc.H - m - 6 - y && (full < doc.H - 2 * m - 20 || y > doc.H * .72)) New(); else Need(70); Title(sec); Head();
                void Head() { R(doc.C, m, y, w, 16.5, acc, 2.5); for (int i = 0; i < uc.Count; i++) { if (i > 0) L(doc.C, m + cx[i], y, m + cx[i], y + 16.5, SKColors.White, 1.4); T(doc.C, X(uc[i]), m + (cx[i] + cx[i + 1]) / 2, y + 11.4, Semi, 8.6, SKColors.White, SKTextAlign.Center); } y += 17.5; }
                foreach (var it in items)
                {
                    double rh = Rh(it); if (Need(rh + (it.B("head") ? 16 : 0))) Head(); if (it.B("head")) { R(doc.C, m, y, w, rh - 1, band); T(doc.C, it.S("name"), m + w / 2, y + 10, Semi, 8.8, Deep(acc, .45), SKTextAlign.Center); y += rh; continue; }
                    int fl = it.I("flag"); bool ab = Flag.IsAbn(fl); anyAb |= ab; var pt = Cells(it); if (Flag.IsCrit(fl)) R(doc.C, m, y, w, rh - .6, new SKColor(0xFD, 0xE9, 0xEC));
                    for (int i = 0; i < uc.Count; i++)
                    {
                        double x0 = m + cx[i], xw = cx[i + 1] - cx[i]; if (uc[i] == "graph") { Bar3(it, x0 + 7, y + rh / 2, xw - 14, ab); continue; } bool nm = uc[i] == "name", v = uc[i] == "val"; double sz = nm || v ? fs : fs - .6, ty = y + (rh - pt[i].Count * fs * 1.2) / 2 + fs * .98; foreach (var l in pt[i]) { T(doc.C, l, nm ? x0 + 6 : x0 + xw / 2, ty, v ? Bold : nm ? Med : Reg, sz, v && ab ? Red : nm || v ? Navy : Mute, nm ? SKTextAlign.Left : SKTextAlign.Center); ty += fs * 1.2; }
                        if (v && ab) { T(doc.C, Flag.IsCrit(fl) ? "!!" : "!", x0 + 6, y + rh / 2 + fs * .36, Bold, fs + .6, Red); if (Flag.Mark(fl) is { } mk && mk.Any(c => c is '↑' or '↓')) T(doc.C, mk[..1], x0 + xw - 6, y + rh / 2 + fs * .36, Bold, fs, Red, SKTextAlign.Right); }
                    }
                    y += rh; Dash(doc.C, m, y - .4, m + w, y - .4, dash); for (int i = 1; i < uc.Count; i++) Dash(doc.C, m + cx[i], y - rh, m + cx[i], y, Tint(dash, .6));
                }
                y += 3; foreach (var (k, v) in new[] { ("method", b.B("method") ? sec.S("method") : ""), ("concl", sec.S("comment")) }) if (v != "") { var n = Wrap(X(k) + ": " + v, Reg, fs - .4, w - 16).Count; Need(n * fs * 1.3 + 10); if (k == "concl") { R(doc.C, m, y, 2.4, n * fs * 1.28 + 6, acc); y = Tb(doc.C, X(k) + ": " + v, m + 9, y + fs + 1, w - 16, Med, fs - .4, Navy, 1.28) + 1; } else y = Tb(doc.C, X(k) + ": " + v, m + 6, y + fs, w - 12, Reg, fs - 1.4, Mute, 1.25); }
                { var gs = sec.Arr("graphs").Select(Val.S).ToList(); int per = gs.Count == 2 ? 2 : gs.Count == 1 ? 2 : Math.Min(4, gs.Count == 4 ? 4 : 3); double gw = (w - 8 * (per - 1)) / per, gh = Math.Min(92, gw * .55); for (int gi = 0; gi < gs.Count; gi += per) { Need(gh + 8); y += 4; for (int k = 0; k < per && gi + k < gs.Count; k++) Img(doc.C, gs[gi + k], m + k * (gw + 8), y, gw, gh); y += gh + 4; } }
                foreach (var im in sec.Arr("images").Select(Val.S)) { Need(130); Img(doc.C, im, m + 6, y, w - 12, 124); y += 130; } y += 9;
            }
            if (anyAb) { Need(14); T(doc.C, "!", m + 6, y + 4, Bold, 9, Red); T(doc.C, X("legend"), m + 13, y + 4, Reg, 7.6, Mute); y += 10; }
            void Title(Rec sec) { var id = b.B("sample") && sec.S("sample") != "" ? $"  ({X("sample")} {sec.S("sample")})" : ""; double tw = Tw(sec.S("title"), Semi, 12), iw = Tw(id, Reg, 8.6), cap = sec.S("ccolor") != "" ? 12 : 0, x = m + (w - Math.Min(w, tw + iw + cap)) / 2; if (tw + iw + cap > w) { y = Tb(doc.C, sec.S("title"), m, y + 8, w, Semi, 11, Deep(acc, .2), 1.2, SKTextAlign.Center) - 4; if (id != "") T(doc.C, id.Trim(), m + w / 2, y + 4, Reg, 8, Mute, SKTextAlign.Center); y += 10; return; } if (cap > 0) { var k = Col(sec.S("ccolor"), Blue); R(doc.C, x, y - .5, 7, 4.2, k, 1.2); R(doc.C, x + 1, y + 3.7, 5, 6.5, Tint(k, .35), 2); } T(doc.C, sec.S("title"), x + cap, y + 9, Semi, 12, Deep(acc, .2)); T(doc.C, id, x + cap + tw, y + 9, Reg, 8.6, Mute); y += 16; }
            void Bar3(Rec it, double gx, double gy, double gw, bool ab) { if (it.Dn("lo") is not { } lo || it.Dn("hi") is not { } hi || it.Dn("num") is not { } nv || hi <= lo) return; double span = hi - lo, a = lo - span * .5, z = hi + span * .5, t = Math.Clamp((nv - a) / (z - a), .03, .97); R(doc.C, gx, gy - 1.4, gw, 2.8, new SKColor(0xE2, 0xE8, 0xF3), 1.4); R(doc.C, gx + gw * .25, gy - 1.4, gw * .5, 2.8, new SKColor(0x7F, 0xD2, 0xF6), 0); using var p = new SKPaint { Color = ab ? Red : Navy, IsAntialias = true }; doc.C.DrawCircle((float)(gx + gw * t), (float)gy, 2.7f, p); }
        }
        void Results2(Rec sec, Rec b) { var o = d["sections"]; d["sections"] = new List<object?> { sec }; try { Results(Rec.Of("cols", new List<object?> { "name", "val", "ref", "unit" }, "bare", true)); } finally { d["sections"] = o; } }
        void Results(Rec b)
        {
            var cols = b.Arr("cols").Select(Val.S).ToList(); if (cols.Count == 0) cols = new() { "name", "val", "unit", "ref" };
            var wt = cols.Select(c => c switch { "name" => 3.6, "val" => 1.7, "unit" => 1.25, "ref" => 1.9, "graph" => 1.5, "prev" => 1.6, _ => 1.0 }).ToArray(); double ws = wt.Sum(); var cx = new double[cols.Count + 1]; for (int i = 0; i < cols.Count; i++) cx[i + 1] = cx[i] + wt[i] / ws * w;
            void Head() { R(doc.C, m, y, w, 16, Navy, 2); for (int i = 0; i < cols.Count; i++) if (cols[i] != "graph") T(doc.C, X(cols[i]), m + cx[i] + 6, y + 11, Med, 8, SKColors.White); y += 20; }
            bool head = false;
            foreach (var sec in d.Rs("sections"))
            {
                var items = sec.Rs("items"); var iso = sec.Rs("isolates"); bool micro = sec.I("kind") == 1; if (Need(56)) head = false; if (!head && !micro) { Head(); head = true; }
                bool single = items.Count == 1 && Fmt.Key(items[0].S("name")) == Fmt.Key(sec.S("title"));
                if ((b.B("group") && !single || micro) && !b.B("bare")) { y = Tb(doc.C, sec.S("title"), m + 2, y + fs, w - 4, Semi, fs + 0.8, Navy, 1.25) - fs + 5; }
                foreach (var it in items)
                {
                    if (it.B("head")) { if (Need(20)) Head(); T(doc.C, it.S("name"), m + 6, y + fs + 1, Med, fs - 0.5, acc); y += fs + 6; continue; }
                    int flag = it.I("flag"); bool ab = Flag.IsAbn(flag); var parts = new List<string>[cols.Count]; int mx = 1;
                    for (int i = 0; i < cols.Count; i++) { var tf = cols[i] == "val" ? (ab ? Bold : Semi) : Reg; var s = cols[i] switch { "val" => it.S("val") + (Flag.Mark(flag) is { Length: > 0 } k ? " " + k : ""), "graph" => "", _ => it.S(cols[i]) }; parts[i] = Wrap(s, tf, cols[i] is "name" or "val" ? fs : fs - 0.8, cx[i + 1] - cx[i] - 9); mx = Math.Max(mx, parts[i].Count); }
                    double rh = mx * fs * 1.22 + 5; if (Need(rh)) Head(); if (Flag.IsCrit(flag)) R(doc.C, m, y - 1, w, rh, new SKColor(0xFD, 0xEE, 0xF0));
                    for (int i = 0; i < cols.Count; i++)
                    {
                        if (cols[i] == "graph") { if (it.Dn("lo") is { } lo && it.Dn("hi") is { } hi && it.Dn("num") is { } nv && hi > lo) { double gx = m + cx[i] + 4, gw = cx[i + 1] - cx[i] - 10, gy = y + rh / 2; double span = hi - lo, a = lo - span * .5, z = hi + span * .5, t = Math.Clamp((nv - a) / (z - a), 0.02, 0.98); R(doc.C, gx, gy - 1.5, gw, 3, Line, 1.5); R(doc.C, gx + gw * .25, gy - 1.5, gw * .5, 3, new SKColor(0x8C, 0xD3, 0xF5), 1.5); using var p = new SKPaint { Color = ab ? Red : Navy, IsAntialias = true }; doc.C.DrawCircle((float)(gx + gw * t), (float)gy, 2.9f, p); } continue; }
                        double yy = y + fs + 1; double sz = cols[i] is "name" or "val" ? fs : fs - 0.8; foreach (var l in parts[i]) { T(doc.C, l, m + cx[i] + 6, yy, cols[i] == "val" ? (ab ? Bold : Semi) : Reg, sz, cols[i] == "val" ? (ab ? Red : Navy) : cols[i] == "name" ? Navy : Mute); yy += fs * 1.22; }
                    }
                    y += rh; L(doc.C, m, y - 1.5, m + w, y - 1.5, new SKColor(0xE9, 0xEE, 0xF7), 0.5);
                }
                if (micro && iso.Count == 0 && sec.S("comment") == "" && items.Count == 0) { T(doc.C, X("nogrowth"), m + 6, y + fs, Med, fs, Navy); y += fs + 8; }
                foreach (var q in iso)
                {
                    Need(60); y = Tb(doc.C, q.S("name") + (q.S("cfu") != "" ? "   " + q.S("cfu") : "") + (q.S("marks") != "" ? "   [" + q.S("marks") + "]" : ""), m + 6, y + fs, w - 12, Semi, fs, Navy); if (q.S("note") != "") y = Tb(doc.C, q.S("note"), m + 6, y, w - 12, Reg, fs - 0.8, Mute);
                    var S = q.Rs("sens"); if (S.Count == 0) { y += 4; continue; }
                    void H2() { double[] f = { 0, .46, .62, .78 }; string[] k = { "abx", "mic", "zone", "sir" }; R(doc.C, m, y - fs + 3, w, 14, Soft); for (int i = 0; i < 4; i++) T(doc.C, X(k[i]), m + 6 + f[i] * w, y + 4, Med, 8, Mute); y += 15; } H2();
                    foreach (var a in S) { if (Need(15)) { y += fs; H2(); } var c = a.S("sir") switch { "R" => Red, "S" => new SKColor(0x0E, 0x8A, 0x5F), _ => new SKColor(0xB4, 0x6A, 0) }; T(doc.C, a.S("name"), m + 6, y + 3, Reg, fs - 0.4, Navy); T(doc.C, a.S("mic"), m + 6 + .46 * w, y + 3, Reg, fs - 0.6, Mute); T(doc.C, a.S("zone"), m + 6 + .62 * w, y + 3, Reg, fs - 0.6, Mute); T(doc.C, a.S("sir"), m + 6 + .78 * w, y + 3, Bold, fs, c); y += fs + 4; } y += 6;
                }
                foreach (var (k, v) in new[] { ("method", b.B("method") ? sec.S("method") : ""), ("comment", sec.S("comment")) }) if (v != "") { var n = Wrap(X(k) + ": " + v, Reg, fs - 1, w - 12).Count; Need(n * fs * 1.25); y = Tb(doc.C, X(k) + ": " + v, m + 6, y + fs - 1, w - 12, Reg, fs - 1, k == "comment" ? Navy : Mute, 1.25) - 4; }
                { var gs = sec.Arr("graphs").Select(Val.S).ToList(); int per = gs.Count == 2 ? 2 : gs.Count == 1 ? 2 : Math.Min(4, gs.Count == 4 ? 4 : 3); double gw = (w - 8 * (per - 1)) / per, gh = Math.Min(92, gw * .55); for (int gi = 0; gi < gs.Count; gi += per) { Need(gh + 8); y += 4; for (int k = 0; k < per && gi + k < gs.Count; k++) Img(doc.C, gs[gi + k], m + k * (gw + 8), y, gw, gh); y += gh + 4; } }
                foreach (var im in sec.Arr("images").Select(Val.S)) { Need(130); Img(doc.C, im, m + 6, y, w - 12, 124); y += 130; }
                y += 7;
            }
        }
    }

    // ---- yorliq ----
    public static string DefaultLabel() => """{"w":50,"h":30,"items":[{"t":"text","f":"{patient}","x":2,"y":1.6,"s":8.5,"b":true,"w":46},{"t":"text","f":"{dob}  {sex}  {age}","x":2,"y":5.6,"s":6.5,"w":30},{"t":"text","f":"{cito}","x":34,"y":5.2,"s":8,"b":true,"w":14,"a":"r"},{"t":"bar","f":"{barcode}","x":2,"y":9.4,"w":46,"h":10.5},{"t":"text","f":"{barcode}","x":2,"y":20.2,"s":7.5,"b":true,"w":30},{"t":"text","f":"{tube}","x":32,"y":20.2,"s":7.5,"b":true,"w":16,"a":"r"},{"t":"text","f":"{tests}","x":2,"y":24,"s":5.6,"w":46},{"t":"text","f":"{no}  {date}","x":2,"y":26.8,"s":5.6,"w":46}]}""";
    static string Fill(string f, Rec d) => System.Text.RegularExpressions.Regex.Replace(f, @"\{(\w+)\}", m => d.S(m.Groups[1].Value)).Trim();
    public static Doc Label(Rec lay, IEnumerable<Rec> data, double dpi = 203)
    {
        var was = Grid; Grid = dpi; var doc = new Doc(lay.D("w", 50), lay.D("h", 30));
        foreach (var d in data) for (int n = 0; n < Math.Max(1, d.I("copies", 1)); n++) { doc.Begin(); LabelTo(doc.C, lay, d); }
        doc.End(); Grid = was; return doc;
    }
    public static void LabelTo(SKCanvas c, Rec lay, Rec d)
    {
        Marks?.Clear(); var its = lay.Rs("items"); foreach (var i in its)
        {
            double x = i.D("x") * Doc.Mm, y = i.D("y") * Doc.Mm, w = i.D("w", 40) * Doc.Mm, h = i.D("h", 8) * Doc.Mm; var s = Fill(i.S("f"), d); Marks?.Add((0, its.IndexOf(i), Sr(x, y, w, i.S("t") is "text" or "" ? i.D("s", 7) * 1.25 : i.S("t") == "line" ? Math.Max(2, i.D("h", .3) * Doc.Mm) : h))); if (s == "" && i.S("t") is not ("line" or "image")) continue;
            switch (i.S("t"))
            {
                case "bar": Bar(c, s, x, y, w, h, true); break;
                case "qr": Qr(c, s, x, y, Math.Min(w, h)); break;
                case "line": R(c, x, y, w, i.ContainsKey("h") && i.D("h") > 0 ? Math.Min(20, i.D("h") * Doc.Mm) : .8, SKColors.Black); break; case "image": if (i.S("img") != "") Img(c, i.S("img"), x, y, w, h, i.S("a") == "r", i.S("a") == "c"); break;
                default:
                    var tf = i.B("b") ? Bold : Med; double sz = i.D("s", 7); while (sz > 4 && Tw(s, tf, sz) > w) sz -= 0.25; while (s.Length > 3 && Tw(s, tf, sz) > w) s = s[..^2] + "…"; var a = i.S("a") == "r" ? SKTextAlign.Right : i.S("a") == "c" ? SKTextAlign.Center : SKTextAlign.Left; T(c, s, a == SKTextAlign.Right ? x + w : a == SKTextAlign.Center ? x + w / 2 : x, y + sz * 0.95, tf, sz, SKColors.Black, a); break;
            }
        }
    }
    /// <summary>Yorliq printeriga to'g'ridan-to'g'ri yuboriladigan buyruq: GoDEX (EZPL), Zebra (ZPL), Xprinter va TSC (TSPL).
    /// Yorliq butun rasm bo'lib ketadi, shuning uchun printerda shrift bo'lmasa ham kirill va o'zbekcha harflar to'g'ri chiqadi.</summary>
    public static byte[] Raw(Doc doc, string lang, int dpi = 203, double gap = 2, int dark = 0, int copies = 1)
    {
        var o = new MemoryStream(); void S(string s) => o.Write(Encoding.ASCII.GetBytes(s)); doc.End();
        for (int p = 0; p < doc.Pages.Count; p++)
        {
            static string Mm(double pt) => Math.Round(pt / Doc.Mm).ToString("0"); using var b = doc.Bitmap(p, dpi); int bw = (b.Width + 7) / 8; var bits = new byte[bw * b.Height]; var px = b.Pixels;
            for (int y = 0; y < b.Height; y++) for (int x = 0; x < b.Width; x++) { var c = px[y * b.Width + x]; if (c.Red * 3 + c.Green * 6 + c.Blue < 1500) bits[y * bw + x / 8] |= (byte)(0x80 >> (x % 8)); }
            string w0 = Mm(doc.W), h0 = Mm(doc.H), g0 = gap.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture); if (lang == "ezpl") { S($"^Q{h0},{g0}\r\n^W{w0}\r\n^H{(dark > 0 ? Math.Clamp(dark, 1, 19) : 10)}\r\n^S3\r\n^C1\r\n^P{copies}\r\n^R0\r\n^L\r\nQ0,0,{bw},{b.Height}\r\n"); o.Write(bits); S("\r\nE\r\n"); }
            else if (lang == "tspl") { S($"SIZE {w0} mm,{h0} mm\r\nGAP {g0} mm,0\r\n{(dark > 0 ? $"DENSITY {Math.Clamp(dark, 1, 15)}\r\n" : "")}CLS\r\nBITMAP 0,0,{bw},{b.Height},0,"); o.Write(bits.Select(x => (byte)~x).ToArray()); S($"\r\nPRINT {copies}\r\n"); }
            else S($"^XA^PW{b.Width}^LL{b.Height}{(dark > 0 ? $"^MD{Math.Clamp(dark, 1, 30)}" : "")}^PQ{copies}^FO0,0^GFA,{bits.Length},{bits.Length},{bw},{System.Convert.ToHexString(bits)}^FS^XZ\r\n");
        }
        return o.ToArray();
    }


    // ---- jadval va rasmiy hujjat ----
    public static byte[] Table(TableDoc t) { using var d = TableDocument(t); return d.Pdf(t.Title); }
    public static Doc TableDocument(TableDoc t, Rec? clinic = null, List<string>? before = null, List<string>? sign = null)
    {
        bool land = t.Cols.Sum(c => c.w) > 620; var doc = new Doc(land ? 297 : 210, land ? 210 : 297); double m = 34, w = doc.W - 2 * m, y = 0, fs = 8; int page = 0; double ws = t.Cols.Sum(c => c.w); var cx = new double[t.Cols.Count + 1]; for (int i = 0; i < t.Cols.Count; i++) cx[i + 1] = cx[i] + t.Cols[i].w / ws * w;
        void Foot() { T(doc.C, "JohaLAB   " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), m, doc.H - 18, Reg, 7, Mute); T(doc.C, page.ToString(), m + w, doc.H - 18, Reg, 7, Mute, SKTextAlign.Right); }
        void Head() { double hh = 0; var l = t.Cols.Select((c, i) => Wrap(c.title, Med, 7.5, cx[i + 1] - cx[i] - 7)).ToList(); hh = l.Max(a => a.Count) * 9.5 + 6; R(doc.C, m, y, w, hh, Navy, 2); for (int i = 0; i < t.Cols.Count; i++) { double yy = y + 10; foreach (var s in l[i]) { bool nm = t.Cols[i].fmt is "money" or "num" or "int" or "pct"; T(doc.C, s, nm ? m + cx[i + 1] - 4 : m + cx[i] + 4, yy, Med, 7.5, SKColors.White, nm ? SKTextAlign.Right : SKTextAlign.Left); yy += 9.5; } } y += hh + 3; }
        void New() { if (page > 0) Foot(); doc.Begin(); page++; y = m; }
        New(); if (clinic != null) { DrawMark(doc.C, m, y - 6, 26); T(doc.C, clinic.S("name"), m + 46, y + 4, Semi, 10, Navy); T(doc.C, string.Join("   ", new[] { clinic.S("address"), clinic.S("phone") }.Where(s => s != "")), m + 46, y + 16, Reg, 7.5, Mute); y += 34; }
        T(doc.C, t.Title, m, y + 10, Semi, 13, Navy); y += 18; if (t.Sub != "") { y = Tb(doc.C, t.Sub, m, y + 7, w, Reg, 8.5, Mute) + 2; } foreach (var s in before ?? new()) y = Tb(doc.C, s, m, y + 7, w, Reg, 9, Navy) + 1; y += 5; if (t.Cols.Count > 0) Head();
        foreach (var (r, tot) in t.Rows.Select(r => (r, false)).Concat(t.Total == null ? Array.Empty<(Rec, bool)>() : new[] { (t.Total, true) }))
        {
            var c = t.Cols.Select((q, i) => Wrap(Export.Text(r[q.key], q.fmt), tot || r.B("_bold") ? Semi : Reg, fs, cx[i + 1] - cx[i] - 7)).ToList(); double rh = c.Max(a => a.Count) * fs * 1.25 + 4; if (y + rh > doc.H - 30) { New(); Head(); } if (tot) R(doc.C, m, y - 1, w, rh, Soft);
            for (int i = 0; i < c.Count; i++) { bool num = t.Cols[i].fmt is "money" or "num" or "int" or "pct"; double yy = y + fs; foreach (var s in c[i]) { T(doc.C, s, num ? m + cx[i + 1] - 4 : m + cx[i] + 4, yy, tot || r.B("_bold") ? Semi : Reg, fs, Navy, num ? SKTextAlign.Right : SKTextAlign.Left); yy += fs * 1.25; } } y += rh; L(doc.C, m, y - 1, m + w, y - 1, Line, 0.4);
        }
        if (sign != null) { if (y + 60 > doc.H - 30) New(); y += 26; double sx = m; foreach (var s in sign) { T(doc.C, s, sx, y, Reg, 9, Navy); L(doc.C, sx, y + 24, sx + w * .4, y + 24, Navy, .6); sx += w * .52; } }
        Foot(); doc.End(); return doc;
    }
}
