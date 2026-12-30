using System.Runtime.InteropServices;
using System.Text;
using SkiaSharp;
namespace JohaLab.Client;

/// <summary>PDF faylni o'qish va chizish (PDFium). Kutubxona bir vaqtda bitta oqimda ishlaydi, shuning uchun hamma chaqiruv qulf ostida.</summary>
public sealed class PdfFile : IDisposable
{
    const string L = "pdfium"; static readonly object gate = new(); static bool init;
    [DllImport(L)] static extern void FPDF_InitLibrary(); [DllImport(L)] static extern IntPtr FPDF_LoadMemDocument(IntPtr b, int n, string? pass); [DllImport(L)] static extern void FPDF_CloseDocument(IntPtr d); [DllImport(L)] static extern int FPDF_GetPageCount(IntPtr d); [DllImport(L)] static extern uint FPDF_GetLastError();
    [DllImport(L)] static extern IntPtr FPDF_LoadPage(IntPtr d, int i); [DllImport(L)] static extern void FPDF_ClosePage(IntPtr p); [DllImport(L)] static extern double FPDF_GetPageWidth(IntPtr p); [DllImport(L)] static extern double FPDF_GetPageHeight(IntPtr p);
    [DllImport(L)] static extern IntPtr FPDFBitmap_CreateEx(int w, int h, int fmt, IntPtr buf, int stride); [DllImport(L)] static extern void FPDFBitmap_FillRect(IntPtr b, int x, int y, int w, int h, uint c); [DllImport(L)] static extern void FPDFBitmap_Destroy(IntPtr b); [DllImport(L)] static extern void FPDF_RenderPageBitmap(IntPtr b, IntPtr p, int x, int y, int w, int h, int rot, int flags);
    [DllImport(L)] static extern IntPtr FPDFText_LoadPage(IntPtr p); [DllImport(L)] static extern void FPDFText_ClosePage(IntPtr t); [DllImport(L)] static extern int FPDFText_CountChars(IntPtr t); [DllImport(L)] static extern int FPDFText_GetText(IntPtr t, int from, int n, byte[] b);
    [DllImport(L)] static extern IntPtr FPDFText_FindStart(IntPtr t, byte[] what, uint flags, int from); [DllImport(L)] static extern int FPDFText_FindNext(IntPtr h); [DllImport(L)] static extern int FPDFText_GetSchResultIndex(IntPtr h); [DllImport(L)] static extern int FPDFText_GetSchCount(IntPtr h); [DllImport(L)] static extern void FPDFText_FindClose(IntPtr h); [DllImport(L)] static extern int FPDFText_CountRects(IntPtr t, int from, int n); [DllImport(L)] static extern int FPDFText_GetRect(IntPtr t, int i, out double l, out double top, out double r, out double b);
    readonly IntPtr mem; IntPtr doc; public readonly byte[] Data; public readonly List<(double w, double h)> Pages = new();
    public PdfFile(byte[] data)
    {
        Data = data; mem = Marshal.AllocHGlobal(data.Length); Marshal.Copy(data, 0, mem, data.Length); lock (gate) { if (!init) { FPDF_InitLibrary(); init = true; } doc = FPDF_LoadMemDocument(mem, data.Length, null); if (doc == IntPtr.Zero) { var e = FPDF_GetLastError(); Marshal.FreeHGlobal(mem); throw new JohaException(e == 4 ? "PDF parol bilan himoyalangan" : "PDF fayl buzilgan yoki bo'sh"); } int n = FPDF_GetPageCount(doc); for (int i = 0; i < n; i++) { var p = FPDF_LoadPage(doc, i); Pages.Add((FPDF_GetPageWidth(p), FPDF_GetPageHeight(p))); FPDF_ClosePage(p); } }
    }
    /// <summary>Sahifa rasmi. mono — termoprinter uchun: kulrang soya qo'shilmaydi.</summary>
    public SKBitmap Render(int page, double dpi, int rot = 0, bool mono = false)
    {
        var (w0, h0) = Pages[page]; if (rot % 2 == 1) (w0, h0) = (h0, w0); int w = Math.Max(1, (int)Math.Round(w0 * dpi / 72)), h = Math.Max(1, (int)Math.Round(h0 * dpi / 72)); var b = new SKBitmap(w, h, SKColorType.Bgra8888, SKAlphaType.Premul); lock (gate) { if (doc == IntPtr.Zero) return b; var fb = FPDFBitmap_CreateEx(w, h, 4, b.GetPixels(), b.RowBytes); FPDFBitmap_FillRect(fb, 0, 0, w, h, 0xFFFFFFFF); var p = FPDF_LoadPage(doc, page); FPDF_RenderPageBitmap(fb, p, 0, 0, w, h, rot, mono ? 0x1000 | 0x2000 | 0x4000 | 0x01 : 0x01); FPDF_ClosePage(p); FPDFBitmap_Destroy(fb); } return b;
    }
    public string Text(int page) { lock (gate) { if (doc == IntPtr.Zero) return ""; var p = FPDF_LoadPage(doc, page); var t = FPDFText_LoadPage(p); int n = FPDFText_CountChars(t); var b = new byte[(n + 1) * 2]; if (n > 0) FPDFText_GetText(t, 0, n, b); FPDFText_ClosePage(t); FPDF_ClosePage(p); return Encoding.Unicode.GetString(b).TrimEnd('\0'); } }
    /// <summary>Matnni qidiradi. Natija: sahifa va uning nuqtalardagi (72 dpi, tepadan) to'rtburchaklari.</summary>
    public List<(int page, List<(double x, double y, double w, double h)> box)> Find(string q)
    {
        var R = new List<(int, List<(double, double, double, double)>)>(); if (q.Trim().Length < 2) return R; lock (gate) { if (doc == IntPtr.Zero) return R; for (int i = 0; i < Pages.Count; i++) { var p = FPDF_LoadPage(doc, i); var t = FPDFText_LoadPage(p); var h = FPDFText_FindStart(t, Encoding.Unicode.GetBytes(q.Trim() + "\0"), 0, 0); while (FPDFText_FindNext(h) != 0) { int at = FPDFText_GetSchResultIndex(h), n = FPDFText_GetSchCount(h), k = FPDFText_CountRects(t, at, n); var B = new List<(double, double, double, double)>(); for (int j = 0; j < k; j++) if (FPDFText_GetRect(t, j, out var l, out var top, out var r, out var bt) != 0) B.Add((l, Pages[i].h - top, r - l, top - bt)); if (B.Count > 0) R.Add((i, B)); } FPDFText_FindClose(h); FPDFText_ClosePage(t); FPDF_ClosePage(p); } } return R;
    }
    public void Dispose() { lock (gate) { if (doc == IntPtr.Zero) return; FPDF_CloseDocument(doc); doc = IntPtr.Zero; Marshal.FreeHGlobal(mem); } }
}
