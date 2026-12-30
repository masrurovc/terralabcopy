using System.IO.Compression;
using System.Security;
using System.Text;

namespace JohaLab;

public sealed class TableDoc { public string Title = "", Sub = ""; public List<(string key, string title, string fmt, double w)> Cols = new(); public List<Rec> Rows = new(); public Rec? Total; }

/// <summary>Jadvalni fayllarga chiqarish: XLSX, DOCX, CSV, XML, JSON, HTML, TXT (PDF — Docs sinfida).</summary>
public static class Export
{
    public static readonly string[] Formats = { "xlsx", "pdf", "docx", "csv", "xml", "json", "html", "txt" };
    static string E(object? s) { var t = SecurityElement.Escape(Val.S(s)) ?? ""; return new string(t.Where(c => c >= ' ' || c is '\n' or '\t').ToArray()); }
    public static string Text(object? v, string fmt) => fmt switch
    {
        "money" => Fmt.Money(v), "dt" => Dt.Full(Val.L(v)), "day" => Dt.Day(Val.L(v)), "time" => Dt.Time(Val.L(v)), "ymd" => Dt.YmdStr(Val.L(v)), "bool" => Val.B(v) ? "ha" : "",
        "pct" => Val.D(v) is { } p ? Fmt.Num(p, 1) + "%" : "", "num" => Val.D(v) is { } n ? Fmt.Num(Math.Round(n, 3)) : Val.S(v), "int" => v == null ? "" : Val.L(v).ToString(), _ => Val.S(v)
    };
    static bool IsNum(string f) => f is "money" or "num" or "int" or "pct";
    public static byte[] Make(TableDoc d, string fmt) => fmt switch { "xlsx" => Xlsx(d), "docx" => Docx(d), "csv" => Csv(d), "xml" => Xml(d), "json" => Encoding.UTF8.GetBytes(J.Str(d.Rows)), "html" => Html(d), "txt" => Txt(d), "pdf" => Docs.Table(d), _ => throw new JohaException("Noma'lum format: " + fmt) };

    static void Put(ZipArchive z, string n, string s) { using var w = new StreamWriter(z.CreateEntry(n, CompressionLevel.Optimal).Open(), new UTF8Encoding(false)); w.Write(s); }
    static string Cn(int i) { var s = ""; for (i++; i > 0; i = (i - 1) / 26) s = (char)('A' + (i - 1) % 26) + s; return s; }
    public static byte[] Xlsx(TableDoc d)
    {
        using var ms = new MemoryStream();
        using (var z = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            Put(z, "[Content_Types].xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/><Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/></Types>");
            Put(z, "_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
            Put(z, "xl/workbook.xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"JohaLAB\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
            Put(z, "xl/_rels/workbook.xml.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/><Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>");
            Put(z, "xl/styles.xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><numFmts count=\"2\"><numFmt numFmtId=\"164\" formatCode=\"dd.mm.yyyy hh:mm\"/><numFmt numFmtId=\"165\" formatCode=\"dd.mm.yyyy\"/></numFmts><fonts count=\"3\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"14\"/><color rgb=\"FF0A1C5C\"/><name val=\"Calibri\"/></font></fonts><fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF0A1C5C\"/></patternFill></fill></fills><borders count=\"2\"><border/><border><bottom style=\"thin\"><color rgb=\"FFD5DCEB\"/></bottom></border></borders><cellStyleXfs count=\"1\"><xf/></cellStyleXfs><cellXfs count=\"7\"><xf/><xf fontId=\"1\" fillId=\"2\" applyFont=\"1\" applyFill=\"1\"/><xf fontId=\"2\" applyFont=\"1\"/><xf numFmtId=\"3\" borderId=\"1\" applyNumberFormat=\"1\"/><xf numFmtId=\"164\" borderId=\"1\" applyNumberFormat=\"1\"/><xf numFmtId=\"165\" borderId=\"1\" applyNumberFormat=\"1\"/><xf borderId=\"1\" applyAlignment=\"1\"><alignment wrapText=\"1\" vertical=\"top\"/></xf></cellXfs></styleSheet>");
            var b = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"3\" topLeftCell=\"A4\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews><cols>");
            for (int i = 0; i < d.Cols.Count; i++) b.Append($"<col min=\"{i + 1}\" max=\"{i + 1}\" width=\"{Math.Clamp(d.Cols[i].w / 7, 8, 60).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)}\" customWidth=\"1\"/>");
            b.Append("</cols><sheetData>"); int r = 1; void S(int c, string t, int st) => b.Append($"<c r=\"{Cn(c)}{r}\" s=\"{st}\" t=\"inlineStr\"><is><t xml:space=\"preserve\">{E(t)}</t></is></c>");
            b.Append("<row r=\"1\">"); S(0, d.Title, 2); b.Append("</row>"); r = 2; b.Append("<row r=\"2\">"); S(0, d.Sub, 0); b.Append("</row>"); r = 3; b.Append("<row r=\"3\">"); for (int i = 0; i < d.Cols.Count; i++) S(i, d.Cols[i].title, 1); b.Append("</row>");
            foreach (var row in d.Total == null ? d.Rows : d.Rows.Append(d.Total))
            {
                r++; b.Append($"<row r=\"{r}\">");
                for (int i = 0; i < d.Cols.Count; i++)
                {
                    var (k, _, f, _) = d.Cols[i]; var v = row[k]; if (v is null or "") continue;
                    if (IsNum(f) && Val.D(v) is { } n) b.Append($"<c r=\"{Cn(i)}{r}\" s=\"{(f == "money" ? 3 : 6)}\"><v>{n.ToString("R", System.Globalization.CultureInfo.InvariantCulture)}</v></c>");
                    else if (f is "dt" or "day" && Val.L(v) > 0) b.Append($"<c r=\"{Cn(i)}{r}\" s=\"{(f == "dt" ? 4 : 5)}\"><v>{Dt.Loc(Val.L(v)).ToOADate().ToString("R", System.Globalization.CultureInfo.InvariantCulture)}</v></c>");
                    else S(i, Text(v, f), 6);
                }
                b.Append("</row>");
            }
            b.Append("</sheetData>"); if (d.Rows.Count > 0 && d.Cols.Count > 0) b.Append($"<autoFilter ref=\"A3:{Cn(d.Cols.Count - 1)}{3 + d.Rows.Count}\"/>"); b.Append("</worksheet>"); Put(z, "xl/worksheets/sheet1.xml", b.ToString());
        }
        return ms.ToArray();
    }
    static byte[] Docx(TableDoc d)
    {
        using var ms = new MemoryStream();
        using (var z = new ZipArchive(ms, ZipArchiveMode.Create, true))
        {
            Put(z, "[Content_Types].xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/></Types>");
            Put(z, "_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
            string P(string t, bool b = false, int sz = 18) => $"<w:p><w:pPr><w:spacing w:after=\"0\"/></w:pPr><w:r><w:rPr>{(b ? "<w:b/>" : "")}<w:sz w:val=\"{sz}\"/></w:rPr><w:t xml:space=\"preserve\">{E(t)}</w:t></w:r></w:p>";
            var s = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?><w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>"); s.Append(P(d.Title, true, 28)).Append(P(d.Sub)).Append("<w:tbl><w:tblPr><w:tblW w:w=\"5000\" w:type=\"pct\"/><w:tblBorders><w:top w:val=\"single\" w:sz=\"4\"/><w:left w:val=\"single\" w:sz=\"4\"/><w:bottom w:val=\"single\" w:sz=\"4\"/><w:right w:val=\"single\" w:sz=\"4\"/><w:insideH w:val=\"single\" w:sz=\"4\"/><w:insideV w:val=\"single\" w:sz=\"4\"/></w:tblBorders></w:tblPr><w:tr>");
            foreach (var c in d.Cols) s.Append("<w:tc>").Append(P(c.title, true, 16)).Append("</w:tc>"); s.Append("</w:tr>");
            foreach (var r in d.Total == null ? d.Rows : d.Rows.Append(d.Total)) { s.Append("<w:tr>"); foreach (var c in d.Cols) s.Append("<w:tc>").Append(P(Text(r[c.key], c.fmt), false, 16)).Append("</w:tc>"); s.Append("</w:tr>"); }
            s.Append("</w:tbl><w:sectPr><w:pgSz w:w=\"16838\" w:h=\"11906\" w:orient=\"landscape\"/><w:pgMar w:top=\"720\" w:right=\"720\" w:bottom=\"720\" w:left=\"720\"/></w:sectPr></w:body></w:document>"); Put(z, "word/document.xml", s.ToString());
        }
        return ms.ToArray();
    }
    static byte[] Csv(TableDoc d) { string Q(string s) => s.IndexOfAny(new[] { ';', '"', '\n' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s; var b = new StringBuilder(); b.AppendLine(string.Join(";", d.Cols.Select(c => Q(c.title)))); foreach (var r in d.Rows) b.AppendLine(string.Join(";", d.Cols.Select(c => Q(c.fmt == "money" ? Val.S(r[c.key]) : Text(r[c.key], c.fmt))))); return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(b.ToString())).ToArray(); }
    static byte[] Xml(TableDoc d) { var b = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<table title=\"" + E(d.Title) + "\">\n"); foreach (var r in d.Rows) { b.Append(" <row"); foreach (var c in d.Cols) b.Append($" {new string(c.key.Where(ch => char.IsLetterOrDigit(ch) || ch == '_').ToArray())}=\"{E(r[c.key])}\""); b.Append("/>\n"); } return Encoding.UTF8.GetBytes(b.Append("</table>").ToString()); }
    static byte[] Html(TableDoc d) { var b = new StringBuilder($"<!doctype html><meta charset=\"utf-8\"><title>{E(d.Title)}</title><style>body{{font:14px Segoe UI,sans-serif;margin:24px}}table{{border-collapse:collapse}}th{{background:#0a1c5c;color:#fff}}td,th{{border:1px solid #d5dceb;padding:4px 8px;text-align:left}}</style><h2>{E(d.Title)}</h2><p>{E(d.Sub)}</p><table><tr>"); foreach (var c in d.Cols) b.Append($"<th>{E(c.title)}</th>"); b.Append("</tr>"); foreach (var r in d.Total == null ? d.Rows : d.Rows.Append(d.Total)) { b.Append("<tr>"); foreach (var c in d.Cols) b.Append($"<td>{E(Text(r[c.key], c.fmt))}</td>"); b.Append("</tr>"); } return Encoding.UTF8.GetBytes(b.Append("</table>").ToString()); }
    static byte[] Txt(TableDoc d) { var w = d.Cols.Select(c => Math.Min(40, Math.Max(c.title.Length, d.Rows.Select(r => Text(r[c.key], c.fmt).Length).DefaultIfEmpty(0).Max()))).ToArray(); string L(IEnumerable<string> v) => string.Join("  ", v.Select((x, i) => (x.Length > w[i] ? x[..w[i]] : x).PadRight(w[i]))).TrimEnd(); var b = new StringBuilder(d.Title + "\r\n" + d.Sub + "\r\n\r\n"); b.Append(L(d.Cols.Select(c => c.title))).Append("\r\n").Append(new string('-', Math.Min(200, w.Sum() + 2 * w.Length))).Append("\r\n"); foreach (var r in d.Rows) b.Append(L(d.Cols.Select(c => Text(r[c.key], c.fmt)))).Append("\r\n"); return Encoding.UTF8.GetBytes(b.ToString()); }
}
