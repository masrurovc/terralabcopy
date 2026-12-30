using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
namespace JohaLab;

/// <summary>Excel (xlsx) faylini o'qish va shablonni to'ldirish. Tashqi kutubxonasiz.</summary>
public static class Xlsx
{
    static readonly XNamespace M = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", R = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    public static int Col(string a1) { int n = 0; foreach (var c in a1) if (char.IsLetter(c)) n = n * 26 + (char.ToUpperInvariant(c) - 64); else break; return n - 1; }
    public static string Name(int c) { var s = ""; for (c++; c > 0; c = (c - 1) / 26) s = (char)(65 + (c - 1) % 26) + s; return s; }
    /// <summary>Matn bo'laklari. Ustki belgi (izoh raqami) tashlab yuboriladi: «8¹» qiymati 8 bo'lib o'qiladi.</summary>
    static string Txt(XElement? e) => e == null ? "" : e.Elements(M + "r").Any() ? string.Concat(e.Elements(M + "r").Where(r => (string?)r.Element(M + "rPr")?.Element(M + "vertAlign")?.Attribute("val") != "superscript").Select(r => (string?)r.Element(M + "t") ?? "")) : string.Concat(e.Elements(M + "t").Select(t => t.Value));
    static XDocument Doc(ZipArchive z, string p) { using var s = (z.GetEntry(p) ?? throw new JohaException("Excel fayli buzuq: " + p)).Open(); return XDocument.Load(s); }
    static List<(string name, string path)> Sheets(ZipArchive z) { var rel = Doc(z, "xl/_rels/workbook.xml.rels").Root!.Elements().ToDictionary(e => (string)e.Attribute("Id")!, e => (string)e.Attribute("Target")!); return Doc(z, "xl/workbook.xml").Descendants(M + "sheet").Select(s => ((string)s.Attribute("name")!, rel[(string)s.Attribute(R + "id")!] is var t && t.StartsWith('/') ? t[1..] : "xl/" + t)).ToList(); }
    public static List<(string name, List<string[]> rows)> Read(byte[] b)
    {
        try
        {
            using var z = new ZipArchive(new MemoryStream(b)); var ss = z.GetEntry("xl/sharedStrings.xml") == null ? new() : Doc(z, "xl/sharedStrings.xml").Root!.Elements(M + "si").Select(Txt).ToList(); var L = new List<(string, List<string[]>)>();
            foreach (var (n, p) in Sheets(z)) { var rows = new List<string[]>(); foreach (var r in Doc(z, p).Descendants(M + "row")) { int ri = (int?)r.Attribute("r") ?? rows.Count + 1; while (rows.Count < ri - 1) rows.Add(Array.Empty<string>()); var c = new List<string>(); foreach (var q in r.Elements(M + "c")) { int k = (string?)q.Attribute("r") is { } a ? Col(a) : c.Count; while (c.Count < k) c.Add(""); var v = (string?)q.Element(M + "v") ?? ""; c.Add((string?)q.Attribute("t") switch { "s" => int.TryParse(v, out var i) && i < ss.Count ? ss[i] : "", "inlineStr" => Txt(q.Element(M + "is")), "b" => v == "1" ? "ha" : "yo'q", _ => v }); } rows.Add(c.ToArray()); } L.Add((n, rows)); }
            return L;
        }
        catch (Exception e) when (e is InvalidDataException or System.Xml.XmlException or KeyNotFoundException or NullReferenceException) { throw new JohaException("Bu Excel (xlsx) fayli emas yoki buzilgan"); }
    }
    /// <summary>Shablondagi {belgi} larni to'ldiradi. Katakda faqat bitta belgi bo'lsa, raqam raqamligicha yoziladi. {#ro'yxat} bilan boshlangan qator har yozuv uchun takrorlanadi.</summary>
    public static byte[] Fill(byte[] tpl, Func<string, object?> val, Func<string, List<Rec>?> list) => Fill(tpl, (k, _) => val(k), list);
    /// <summary>Takrorlanadigan qatorda val shu qator yozuvini ham oladi, shuning uchun belgi shu kesimda hisoblanadi.</summary>
    public static byte[] Fill(byte[] tpl, Func<string, Rec?, object?> val, Func<string, List<Rec>?> list)
    {
        using var ms = new MemoryStream(); ms.Write(tpl); using (var z = new ZipArchive(ms, ZipArchiveMode.Update, true))
        {
            var ss = z.GetEntry("xl/sharedStrings.xml") == null ? new() : Doc(z, "xl/sharedStrings.xml").Root!.Elements(M + "si").Select(Txt).ToList(); foreach (var (_, p) in Sheets(z))
            {
                var d = Doc(z, p); var sd = d.Descendants(M + "sheetData").First(); int shift = 0; var outRows = new List<XElement>(); string Cell(XElement q) { var v = (string?)q.Element(M + "v") ?? ""; return (string?)q.Attribute("t") switch { "s" => int.TryParse(v, out var i) && i < ss.Count ? ss[i] : "", "inlineStr" => Txt(q.Element(M + "is")), _ => "" }; }
                var merges = d.Descendants(M + "mergeCell").ToList(); var at = new List<(int row, int add)>();
                foreach (var r in sd.Elements(M + "row").ToList())
                {
                    int src = (int)r.Attribute("r")!; string key = ""; foreach (var q in r.Elements(M + "c")) if (Regex.Match(Cell(q), @"\{#([^}]+)\}") is { Success: true } k) key = k.Groups[1].Value; var items = key == "" ? new List<Rec?> { null } : (list(key) ?? new()).Cast<Rec?>().ToList(); int n = 0;
                    foreach (var it in items)
                    {
                        var c = new XElement(r); int no = src + shift + n; c.SetAttributeValue("r", no); foreach (var q in c.Elements(M + "c")) { q.SetAttributeValue("r", Regex.Replace((string)q.Attribute("r")!, @"\d+", no.ToString())); var t = Cell(q); if (!t.Contains('{')) { if (shift + n != 0 && q.Element(M + "f") is { } f0) f0.Value = Move(f0.Value, src, shift + n); continue; } object? one = null; bool whole = false; var o = Regex.Replace(t, @"\{#[^}]+\}", ""); if (Regex.Match(o.Trim(), @"^\{([^}]+)\}$") is { Success: true } w) { one = Get(w.Groups[1].Value); whole = true; } var res = whole ? Val.S(one) : Regex.Replace(o, @"\{([^}]+)\}", m => Val.S(Get(m.Groups[1].Value))); object? Get(string k) => k == "n" && it != null ? items.IndexOf(it) + 1 : it != null && it.ContainsKey(k) ? it[k] : val(k, it); q.Elements().Where(e => e.Name != M + "f").Remove(); if (whole && one is int or long or double or decimal) { q.SetAttributeValue("t", null); q.Add(new XElement(M + "v", Convert.ToString(one, System.Globalization.CultureInfo.InvariantCulture))); } else { q.SetAttributeValue("t", "inlineStr"); q.Add(new XElement(M + "is", new XElement(M + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), res))); } }
                        outRows.Add(c); n++;
                    }
                    if (n != 1) { at.Add((src, n - 1)); shift += n - 1; }
                }
                foreach (var g in merges) g.SetAttributeValue("ref", Regex.Replace((string)g.Attribute("ref")!, @"\d+", m => { int q = int.Parse(m.Value); return (q + at.Where(a => a.row < q).Sum(a => a.add)).ToString(); })); foreach (var q in outRows.SelectMany(r => r.Elements(M + "c"))) if (q.Element(M + "f") != null) q.Element(M + "v")?.Remove(); // formula Excel ochilganda qayta hisoblanadi
                sd.ReplaceNodes(outRows); d.Descendants(M + "dimension").Remove(); z.GetEntry(p)!.Delete(); using var o2 = z.CreateEntry(p, CompressionLevel.Optimal).Open(); d.Save(o2);
            }
            z.GetEntry("xl/calcChain.xml")?.Delete(); foreach (var f in new[] { "[Content_Types].xml", "xl/_rels/workbook.xml.rels" }) { var d = Doc(z, f); d.Root!.Elements().Where(e => e.Attributes().Any(a => a.Value.Contains("calcChain"))).Remove(); z.GetEntry(f)!.Delete(); using var o = z.CreateEntry(f).Open(); d.Save(o); }
            var wb = Doc(z, "xl/workbook.xml"); var cp = wb.Descendants(M + "calcPr").FirstOrDefault(); if (cp == null) wb.Root!.Add(cp = new XElement(M + "calcPr")); cp.SetAttributeValue("fullCalcOnLoad", 1); z.GetEntry("xl/workbook.xml")!.Delete(); using var w2 = z.CreateEntry("xl/workbook.xml").Open(); wb.Save(w2);
        }
        return ms.ToArray();
    }
    static string Move(string f, int src, int by) => Regex.Replace(f, @"(?<![A-Za-z0-9_])(\$?[A-Z]{1,3})(\d+)(?![\d(])", m => int.Parse(m.Groups[2].Value) == src ? m.Groups[1].Value + (src + by) : m.Value);
}

/// <summary>EUCAST rasmiy «Breakpoint Tables» Excel fayli: har varaqda bitta organizm guruhi, MIC va zona ustunlari.</summary>
public static class Eucast
{
    static readonly (string rx, string grp)[] Groups = { ("Enterobact", "Enterobacterales"), ("Pseudomonas", "Pseudomonas"), ("Stenotrophomonas|S.maltophilia", "Stenotrophomonas"), ("Acinetobacter", "Acinetobacter"), ("Staph", "Staphylococcus"), ("Enterococcus", "Enterococcus"), ("pneumoniae", "Streptococcus pneumoniae"), ("Viridans", "Streptococcus viridans"), ("Strep", "Streptococcus"), ("influenzae|Haemophilus", "Haemophilus"), ("catarrhalis|Moraxella", "Moraxella"), ("gonorrhoeae", "Neisseria gonorrhoeae"), ("meningitidis", "Neisseria meningitidis"), ("Anaerob|Bacteroides|Prevotella|Fusobacterium|Clostridium|Clostridioides|Cutibacterium", "Anaeroblar"), ("Campylobacter", "Campylobacter"), ("Corynebact", "Corynebacterium"), ("Listeria", "Listeria monocytogenes"), ("Helicobacter|pylori", "Helicobacter pylori"), ("Pasteurella", "Pasteurella multocida"), ("Aerococcus", "Aerococcus"), ("Kingella", "Kingella kingae"), ("Aeromonas", "Aeromonas"), ("Vibrio", "Vibrio"), ("Bacillus", "Bacillus") };
    static readonly Dictionary<string, string> Abx = "ampicillin-sulbactam=SAM;amoxicillin-clavulanic acid=AMC;ampicillin=AMP;amoxicillin=AMX;benzylpenicillin=PEN;penicillin=PEN;piperacillin-tazobactam=TZP;piperacillin=PIP;ticarcillin-clavulanic acid=TCC;temocillin=TEM;oxacillin=OXA;cloxacillin=CLO;mecillinam=MEC;cefaclor=CEC;cefadroxil=CFR;cefalexin=LEX;cefazolin=CZO;cefepime=FEP;cefiderocol=FDC;cefixime=CFM;cefotaxime=CTX;cefoxitin=FOX;cefpodoxime=CPD;ceftaroline=CPT;ceftazidime-avibactam=CZA;ceftazidime=CAZ;ceftobiprole=BPR;ceftolozane-tazobactam=CZT;ceftriaxone=CRO;cefuroxime=CXM;doripenem=DOR;ertapenem=ETP;imipenem-relebactam=IMR;imipenem=IPM;meropenem-vaborbactam=MEV;meropenem=MEM;aztreonam=ATM;ciprofloxacin=CIP;delafloxacin=DLX;levofloxacin=LVX;moxifloxacin=MXF;nalidixic acid=NAL;norfloxacin=NOR;ofloxacin=OFX;amikacin=AMK;gentamicin=GEN;netilmicin=NET;tobramycin=TOB;streptomycin=STR;dalbavancin=DAL;oritavancin=ORI;teicoplanin=TEC;vancomycin=VAN;azithromycin=AZM;clarithromycin=CLR;erythromycin=ERY;roxithromycin=RXT;clindamycin=CLI;quinupristin-dalfopristin=QDA;doxycycline=DOX;eravacycline=ERV;minocycline=MNO;tetracycline=TCY;tigecycline=TGC;linezolid=LNZ;tedizolid=TZD;chloramphenicol=CHL;colistin=COL;daptomycin=DAP;fosfomycin=FOS;fusidic acid=FUS;metronidazole=MTR;mupirocin=MUP;nitrofurantoin=NIT;nitroxoline=NTR;rifampicin=RIF;spectinomycin=SPT;trimethoprim-sulfamethoxazole=SXT;trimethoprim=TMP".Split(';').Select(s => s.Split('=')).ToDictionary(p => p[0], p => p[1]);
    static double? N(string s) { s = Regex.Replace(s.Trim().Trim('(', ')').Replace(',', '.'), @"\s+", ""); var m = Regex.Match(s, @"^\d+(\.\d+)?"); return m.Success && double.TryParse(m.Value, System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : null; }
    /// <summary>Antibiotik nomidan kod va qavsdagi ko'rsatma (material yoki tashxis).</summary>
    static (string code, string site) Drug(string s) { var t = Regex.Replace(s, @"\s+", " ").Trim(); var site = string.Join("; ", Regex.Matches(t, @"\(([^)]+)\)").Select(m => m.Groups[1].Value)); var k = Regex.Replace(Regex.Replace(t, @"\([^)]*\)", ""), @"\s+(iv|oral|topical|screen)\b.*$|,.*$|\d+$", "", RegexOptions.IgnoreCase).Trim().ToLowerInvariant().Replace(" - ", "-").Replace("clavulanate", "clavulanic acid"); if (Regex.IsMatch(t, @"\b(iv|oral|topical|screen)\b", RegexOptions.IgnoreCase) && Regex.Match(t, @"\b(iv|oral|topical|screen)\b", RegexOptions.IgnoreCase).Value is var how) site = (how.ToLowerInvariant() + "; " + site).Trim(' ', ';'); return (Abx.GetValueOrDefault(k, ""), site); }
    public static List<Rec> Parse(byte[] xlsx)
    {
        var res = new List<Rec>(); foreach (var (name, rows) in Xlsx.Read(xlsx))
        {
            var head = name + " " + string.Join(" ", rows.Take(4).SelectMany(r => r).Take(12)); var g = Groups.FirstOrDefault(q => Regex.IsMatch(name, q.rx, RegexOptions.IgnoreCase)); if (g.grp == null) g = Groups.FirstOrDefault(q => Regex.IsMatch(head, q.rx, RegexOptions.IgnoreCase)); if (g.grp == null) continue; int ms = -1, mr = -1, zs = -1, zr = -1, dk = -1;
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i]; bool H(int c, string rx) => Regex.IsMatch(r[c].Replace(" ", ""), rx); int a = Enumerable.Range(0, r.Length).FirstOrDefault(c => H(c, @"^S(≤|<=)"), -1), b = Enumerable.Range(0, r.Length).FirstOrDefault(c => H(c, @"^R>"), -1); if (a >= 0 && b >= 0) { ms = a; mr = b; zs = Enumerable.Range(0, r.Length).FirstOrDefault(c => H(c, @"^S(≥|>=)"), -1); zr = Enumerable.Range(0, r.Length).FirstOrDefault(c => H(c, @"^R<"), -1); dk = -1; for (int u = Math.Max(0, i - 2); u <= i; u++) { int q = Array.FindIndex(rows[u], x => x.Contains("Disk", StringComparison.OrdinalIgnoreCase) && x.Contains("content", StringComparison.OrdinalIgnoreCase)); if (q >= 0) dk = q; } continue; }
                if (ms < 0 || r.Length == 0) continue; string C(int k) => k >= 0 && k < r.Length ? r[k] : ""; var (code, site) = Drug(r[0]); if (code == "") continue; double? s1 = N(C(ms)), r1 = N(C(mr)), s2 = N(C(zs)), r2 = N(C(zr)); if (s1 == null && r1 == null && s2 == null) continue; res.Add(Rec.Of("grp", g.grp, "abx", code, "mic_s", s1, "mic_r", r1, "zone_s", s2, "zone_r", r2, "disk", C(dk).Trim() is { Length: > 0 and < 20 } dd ? dd + " µg" : "", "site", site, "note", C(ms).Trim().StartsWith('(') ? "Qavsdagi chegara: boshqa davo bilan birga" : ""));
            }
        }
        return res;
    }
}
