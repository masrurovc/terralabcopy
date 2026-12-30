using System.Text;
using System.Text.RegularExpressions;

namespace JohaLab;

public sealed class LabResult { public string Code = "", Name = "", Value = "", Unit = "", Flag = "", Type = ""; }
public sealed class LabSample { public string Sid = "", Patient = ""; public DateTime? At; public bool Qc; public List<LabResult> Results = new(); }
public sealed class LabMessage { public string Proto = "", Control = "", MsgType = "", Version = "2.3.1", Sender = "", Facility = ""; public bool Query; public string QuerySid = ""; public string QueryKind = ""; public List<LabSample> Samples = new(); public Dictionary<string, string> Raw = new(); }

/// <summary>HL7 v2 va ASTM E1394 xabarlarini o'qish hamda javob tuzish.</summary>
public static class LabProto
{
    static readonly Encoding Cp1251 = GetCp();
    static Encoding GetCp() { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(1251); }
    static readonly Encoding U8 = new UTF8Encoding(false, true);
    /// <summary>Har bir yozuv alohida o'qiladi: bitta buzuq bayt butun xabarni (masalan bemor ismini) buzmaydi.</summary>
    public static string Decode(byte[] b, string enc)
    {
        if (enc is "1251" or "windows-1251") return Cp1251.GetString(b);
        try { return U8.GetString(b); } catch { }
        var sb = new StringBuilder(); int s = 0;
        for (int i = 0; i <= b.Length; i++)
            if (i == b.Length || b[i] is 13 or 10)
            {
                var seg = b.AsSpan(s, i - s).ToArray();
                try { sb.Append(U8.GetString(seg)); }
                catch { var t = Encoding.Latin1.GetString(seg); sb.Append(seg.Count(x => x >= 0xC0) > 2 ? Cp1251.GetString(seg) : t); }
                if (i < b.Length) sb.Append((char)b[i]); s = i + 1;
            }
        return sb.ToString();
    }
    static string G(string[] a, int i) => i < a.Length ? a[i] : "";
    static string C(string f, int i, char c = '^') { var p = f.Split(c); return i < p.Length ? p[i] : ""; }
    static DateTime? Ts(string s) { s = new string((s ?? "").TakeWhile(char.IsDigit).ToArray()); foreach (var (l, f) in new[] { (14, "yyyyMMddHHmmss"), (12, "yyyyMMddHHmm"), (8, "yyyyMMdd") }) if (s.Length >= l && DateTime.TryParseExact(s[..l], f, null, 0, out var d)) return d; return null; }
    static string Unesc(string s) => s.Contains('\\') ? s.Replace("\\S\\", "^").Replace("\\T\\", "&").Replace("\\F\\", "|").Replace("\\R\\", "~").Replace("\\E\\", "\\") : s;

    public static LabMessage Parse(string text, string sidField = "")
    {
        var t = text.TrimStart('\v', '\r', '\n', ' ', '\u0002');
        int h = t.IndexOf("MSH|", StringComparison.Ordinal); if (h >= 0) return Hl7(t[h..], sidField);
        if (Regex.IsMatch(t, @"(^|[\r\n])\d?H\|")) return Astm(t, sidField);
        return Text(t);
    }
    static string PickSid(IEnumerable<string> c) { var l = c.Select(x => x.Trim()).Where(x => x != "").ToList(); return l.FirstOrDefault(x => x.Length >= 6 && x.All(char.IsDigit)) ?? l.FirstOrDefault() ?? ""; }

    static LabMessage Hl7(string t, string sidField)
    {
        var m = new LabMessage { Proto = "HL7" }; LabSample? s = null; string pat = "", pid = "";
        string Field(string[] f, string seg, string want) { var p = want.Split('-', '.'); return p.Length >= 2 && p[0].Equals(seg, StringComparison.OrdinalIgnoreCase) && int.TryParse(p[1], out var n) ? C(G(f, seg == "MSH" ? n - 1 : n), p.Length > 2 && int.TryParse(p[2], out var k) ? k - 1 : 0) : ""; }
        foreach (var line in t.Split('\r', '\n'))
        {
            var ln = line.Trim('\u001c', '\v', ' '); if (ln.Length < 4) continue; var f = ln.Split('|'); var seg = f[0];
            if (seg == "MSH") { m.Sender = G(f, 2); m.Facility = G(f, 3); m.MsgType = G(f, 8); m.Control = G(f, 9); m.Version = G(f, 11).Split('^')[0] is { Length: > 0 } v ? v : "2.3.1"; if (G(f, 15) == "2") m.Raw["qc"] = "1"; }
            else if (seg == "PID") { pat = Unesc(G(f, 5)).Replace('^', ' ').Trim(); pid = C(G(f, 3), 0); s = null; }
            else if (seg == "OBR")
            {
                var sid = sidField != "" ? Field(f, "OBR", sidField) : ""; if (sid == "" && sidField.StartsWith("PID")) sid = pid;
                if (sid == "") sid = PickSid(new[] { C(G(f, 3), 0), C(G(f, 2), 0), C(G(f, 18), 0) });
                if (s == null || s.Sid != sid && sid != "") { s = new LabSample { Sid = sid, Patient = pat, Qc = m.Raw.ContainsKey("qc") }; m.Samples.Add(s); }
                s.At = Ts(G(f, 7)) ?? Ts(G(f, 22)) ?? s.At;
            }
            else if (seg == "SPM" && s != null && s.Sid == "") s.Sid = C(G(f, 2), 0);
            else if (seg == "OBX")
            {
                if (s == null) { s = new LabSample { Sid = PickSid(new[] { pid }), Patient = pat, Qc = m.Raw.ContainsKey("qc") }; m.Samples.Add(s); }
                var id = G(f, 3); var code = C(id, 1) != "" && Regex.IsMatch(C(id, 0), @"^[\d\-]+$") ? C(id, 1) : C(id, 0); if (code == "") code = G(f, 4);
                s.Results.Add(new LabResult { Code = code.Trim(), Name = Unesc(C(id, 1) != "" ? C(id, 1) : G(f, 4)).Trim(), Value = Unesc(G(f, 5)).Trim(), Unit = Unesc(G(f, 6)).Trim(), Flag = G(f, 8).Trim(), Type = G(f, 2) });
                s.At ??= Ts(G(f, 14));
            }
            else if (seg == "QRD") { m.Query = true; m.QueryKind = "QRY"; m.QuerySid = C(G(f, 8), 0); m.Raw["QRD"] = ln; }
            else if (seg == "QRF") m.Raw["QRF"] = ln;
            else if (seg == "QPD") { m.Query = true; m.QueryKind = "QBP"; m.QuerySid = C(G(f, 3), 0); m.Raw["QPD"] = ln; }
            else if (seg == "ORC" && m.MsgType.StartsWith("ORM")) { m.Query = true; m.QueryKind = "ORM"; m.QuerySid = C(G(f, 3), 0) is { Length: > 0 } a ? a : C(G(f, 2), 0); }
        }
        return m;
    }
    static LabMessage Astm(string t, string sidField)
    {
        var m = new LabMessage { Proto = "ASTM" }; LabSample? s = null; string pat = "";
        foreach (var line in t.Split('\r', '\n'))
        {
            var ln = line.Trim('\u0003', '\u0017', '\u0002', ' '); if (ln.Length < 2) continue; if (char.IsDigit(ln[0]) && ln.Length > 2 && ln[2] == '|') ln = ln[1..];
            var f = ln.Split('|');
            switch (f[0])
            {
                case "H": m.Sender = G(f, 4); break;
                case "P": pat = G(f, 5).Replace('^', ' ').Trim(); s = null; break;
                case "O":
                    var sid = sidField is "O-4" or "O-4.1" ? C(G(f, 3), 0) : C(G(f, 2), 0); if (sid == "" || sidField == "") sid = PickSid(new[] { C(G(f, 2), 0), C(G(f, 2), 1), C(G(f, 3), 0), C(G(f, 3), 1) });
                    s = new LabSample { Sid = sid.Trim(), Patient = pat, Qc = G(f, 11) == "Q", At = Ts(G(f, 6)) }; m.Samples.Add(s); break;
                case "R":
                    if (s == null) { s = new LabSample { Patient = pat }; m.Samples.Add(s); }
                    var id = G(f, 2).Split('^'); var code = id.Skip(3).FirstOrDefault(x => x.Trim() != "") ?? id.FirstOrDefault(x => x.Trim() != "") ?? "";
                    var val = G(f, 3); if (val.Contains('^')) val = val.Split('^').LastOrDefault(x => x.Trim() != "") ?? "";
                    s.Results.Add(new LabResult { Code = code.Trim(), Name = code.Trim(), Value = val.Trim(), Unit = G(f, 4).Trim(), Flag = G(f, 6).Trim(), Type = "NM" }); s.At = Ts(G(f, 12)) ?? s.At; break;
                case "M": { var pos = Array.FindIndex(f, z => z.Contains("base64", StringComparison.OrdinalIgnoreCase)); if (pos > 0) { if (s == null) { s = new LabSample { Patient = pat }; m.Samples.Add(s); } s.Results.Add(new LabResult { Code = G(f, 3), Name = (G(f, 3) != "" ? G(f, 3).Replace("^", " ").Trim() : G(f, 2)) + " Histogram. Binary", Value = f[pos], Type = "ED" }); } break; }
                case "Q": m.Query = true; m.QueryKind = "ASTM"; var q = G(f, 2).Split('^'); m.QuerySid = PickSid(q.Reverse()); m.Raw["Q"] = ln; break;
            }
        }
        return m;
    }
    static readonly Regex Row = new(@"^\s*([A-Za-zА-Яа-я][A-Za-zА-Яа-я0-9#%\-_/\.]*)\s*[:=]?\s+([<>]?\s*-?\d+(?:[.,]\d+)?|\+{1,4}|-|neg\.?|pos\.?|norm\.?)\s*([A-Za-zµμ%/\^0-9\*]*)\s*([HL\*]{0,2})\s*$", RegexOptions.IgnoreCase);
    static LabMessage Text(string t)
    {
        var m = new LabMessage { Proto = "MATN" }; var s = new LabSample(); m.Samples.Add(s);
        foreach (var line in t.Split('\r', '\n'))
        {
            var i = Regex.Match(line, @"\b(?:ID|NO|No\.|SEQ|Sample)\s*[:=#\.]?\s*([0-9]{3,})", RegexOptions.IgnoreCase); if (i.Success && s.Sid == "") { s.Sid = i.Groups[1].Value; continue; }
            if (Regex.IsMatch(line, @"^\s*(DATE|TIME|NAME|SEX|AGE|OPER|USER|DOCTOR|MODE|PAGE)", RegexOptions.IgnoreCase)) continue;
            var r = Row.Match(line); if (r.Success) s.Results.Add(new LabResult { Code = r.Groups[1].Value, Name = r.Groups[1].Value, Value = r.Groups[2].Value.Replace(" ", ""), Unit = r.Groups[3].Value, Flag = r.Groups[4].Value, Type = "NM" });
        }
        return m;
    }

    static string Now => DateTime.Now.ToString("yyyyMMddHHmmss");
    static string Msh(LabMessage m, string type, string ver) => $"MSH|^~\\&|JohaLAB|LIS|{m.Sender}|{m.Facility}|{Now}||{type}|{(m.Control == "" ? "1" : m.Control)}|P|{ver}||||0||UNICODE UTF-8|||\r";
    public static string Ack(LabMessage m, bool ok = true) => Msh(m, m.MsgType.StartsWith("QRY") ? "QCK^Q02" : "ACK^" + (C(m.MsgType, 1) is { Length: > 0 } e ? e : "R01"), m.Version) + $"MSA|{(ok ? "AA" : "AE")}|{m.Control}|{(ok ? "Message accepted" : "Rejected")}|||0|\r" + (m.MsgType.StartsWith("QRY") ? "ERR|0|\rQAK|SR|" + (ok ? "OK" : "NF") + "|\r" : "");

    /// <summary>So'rovga javob: bemor va buyurilgan kodlar.</summary>
    public static List<string> Hl7Orders(LabMessage m, Rec? w)
    {
        var L = new List<string>(); var codes = w?.Arr("codes").Select(Val.S).ToList() ?? new(); string sex = w?.I("sex") == 1 ? "M" : w?.I("sex") == 2 ? "F" : "O", dob = w?.L("dob") > 0 ? w!.L("dob") + "000000" : ""; string sid = m.QuerySid, nm = w?.S("patient") ?? "", cito = w?.B("cito") == true ? "Y" : "N";
        if (m.QueryKind == "QRY")
        {
            L.Add(Ack(m, w != null)); if (w == null) return L; var b = new StringBuilder(Msh(m, "DSR^Q03", m.Version)); b.Append($"MSA|AA|{m.Control}|Message accepted|||0|\rERR|0|\rQAK|SR|OK|\r").Append(m.Raw.GetValueOrDefault("QRD", "QRD|" + Now + "|R|D|1|||RD|" + sid + "|OTH|||T|")).Append('\r').Append(m.Raw.GetValueOrDefault("QRF", "QRF||||||RCT|COR|ALL||")).Append('\r');
            var ds = new List<string> { w.S("card"), "", nm, dob, sex, "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", sid, sid, Now, cito, "", w.S("material", "serum"), "", "" }; ds.AddRange(codes.Select(c => c + "^^^"));
            for (int i = 0; i < ds.Count; i++) b.Append($"DSP|{i + 1}||{ds[i]}|||\r"); L.Add(b.Append("DSC||\r").ToString());
        }
        else if (m.QueryKind == "ORM")
        {
            var b = new StringBuilder(Msh(m, "ORR^O02", m.Version)); b.Append($"MSA|{(w == null ? "AR" : "AA")}|{m.Control}\r");
            if (w != null) { b.Append($"PID|1||{w.S("card")}^^^^MR||{nm}||{dob}|{(sex == "M" ? "Male" : sex == "F" ? "Female" : "")}\rPV1|1\rORC|AF|{sid}|||\rOBR|1|{sid}||{w.S("panel", "00001^Automated Count^99MRC")}\r"); int i = 1; foreach (var c in codes) b.Append($"OBX|{i++}|IS|{c}||\r"); }
            L.Add(b.ToString());
        }
        else
        {
            var b = new StringBuilder(Msh(m, "RSP^K11^RSP_K11", m.Version)); b.Append($"MSA|AA|{m.Control}\rQAK|{C(m.Raw.GetValueOrDefault("QPD", ""), 2, '|')}|{(w == null ? "NF" : "OK")}|{C(m.Raw.GetValueOrDefault("QPD", ""), 1, '|')}\r{m.Raw.GetValueOrDefault("QPD", "")}\r"); L.Add(b.ToString());
            if (w != null) { var o = new StringBuilder(Msh(m, "OML^O33^OML_O33", m.Version)); o.Append($"PID|||{w.S("card")}||{nm}||{dob}|{sex}\rSPM|1|{sid}||SER\r"); int i = 1; foreach (var c in codes) o.Append($"ORC|NW|{sid}-{i}\rOBR|{i}|{sid}-{i++}||{c}^{c}\r"); L.Add(o.ToString()); }
        }
        return L;
    }
    /// <summary>So'rovsiz buyurtma: HL7 OML^O21. Bitta namuna, bir nechta tahlil.</summary>
    public static string Hl7Push(Rec w, string to, int no)
    {
        var m = new LabMessage { Sender = to, Facility = "", Control = Now + no, Version = "2.5.1" }; string sid = w.S("sid"), sex = w.I("sex") == 1 ? "M" : w.I("sex") == 2 ? "F" : "U"; var b = new StringBuilder(Msh(m, "OML^O21^OML_O21", m.Version)); b.Append($"PID|1||{w.S("card")}^^^JohaLAB||{w.S("patient").Replace(' ', '^')}||{(w.L("dob") > 0 ? w.L("dob").ToString() : "")}|{sex}\r"); int i = 1; foreach (var c in w.Arr("codes").Select(Val.S)) b.Append($"ORC|NW|{sid}-{i}||{sid}|||||{Now}\rTQ1|1||||||||{(w.B("cito") ? "S" : "R")}\rOBR|{i}|{sid}-{i++}||{c}^{c}|||{Now}\rSPM|1|{sid}||{w.S("material", "SER")}\r"); return b.ToString();
    }
    public static List<string> AstmOrders(LabMessage m, Rec? w)
    {
        var L = new List<string> { @"H|\^&|||JohaLAB|||||" + m.Sender + "||P|1|" + Now };
        if (w == null) { L.Add("Q|1|^" + m.QuerySid + "||ALL||||||||X"); L.Add("L|1|I"); return L; }
        string sex = w.I("sex") == 1 ? "M" : w.I("sex") == 2 ? "F" : "U";
        L.Add($"P|1|{w.S("card")}|||{w.S("patient").Replace(' ', '^')}||{(w.L("dob") > 0 ? w.L("dob").ToString() : "")}|{sex}");
        L.Add($"O|1|{m.QuerySid}||{string.Join("\\", w.Arr("codes").Select(c => "^^^" + Val.S(c)))}|{(w.B("cito") ? "S" : "R")}||{Now}||||N||||{w.S("material", "Serum")}||||||||||Q");
        L.Add("L|1|N"); return L;
    }
}

/// <summary>Ulanish sathi: ASTM E1381 ramkalari, HL7 MLLP va ramkasiz matn. Buzilgan ramka qayta so'raladi, chala qiymat olinmaydi, takror ramka bir marta yoziladi.</summary>
public sealed class Wire
{
    const byte ENQ = 5, ACK = 6, NAK = 21, STX = 2, ETX = 3, ETB = 23, EOT = 4, VT = 11, FS = 28, CR = 13, LF = 10;
    readonly Action<byte[]> send; readonly Func<byte[], bool, (List<string>? hl7, List<string>? astm)> onMsg; readonly Action<string> log;
    readonly List<byte> buf = new(), acc = new(); byte[]? lastFrame, badFrame, stash; bool astmOpen, broken; public int Bad; public DateTime LastRx = DateTime.UtcNow;
    List<byte[]>? tx; int txI, txTry; DateTime txAt; List<string>? txWait; byte[]? quiet; DateTime quietAt;

    /// <param name="onMsg">(xabar baytlari, tinch holatda yopilganmi) → HL7 javoblari yoki ASTM yozuvlari</param>
    public Wire(Action<byte[]> send, Func<byte[], bool, (List<string>? hl7, List<string>? astm)> onMsg, Action<string> log) { this.send = send; this.onMsg = onMsg; this.log = log; }

    /// <summary>Server tashabbusi bilan yuborish: buyurtmani middleware yoki analizatorga oldindan berish.</summary>
    public void Push(List<string>? hl7, List<string>? astm) { if (hl7 != null) foreach (var x in hl7) { var u = Encoding.UTF8.GetBytes(x); var o = new byte[u.Length + 3]; o[0] = VT; u.CopyTo(o, 1); o[^2] = FS; o[^1] = CR; send(o); } if (astm != null) { if (txWait == null) txWait = astm.ToList(); else txWait.AddRange(astm); if (!astmOpen && tx == null) StartTx(); } }
    public bool Busy => tx != null || astmOpen || txWait != null;
    public void Feed(ReadOnlySpan<byte> d) { foreach (var b in d) buf.Add(b); LastRx = DateTime.UtcNow; Run(); }
    static string Cs(IEnumerable<byte> b) { int s = 0; foreach (var x in b) s += x; return (s % 256).ToString("X2"); }
    int Next(params byte[] m) => buf.FindIndex(b => m.Contains(b));

    void Run()
    {
        while (buf.Count > 0)
        {
            var b = buf[0];
            if (b == ENQ)
            {
                buf.RemoveAt(0); if (tx != null) { tx = null; log("Ikkala tomon birga yubordi, analizatorga yo'l berildi"); }
                if (acc.Count > 0) { stash = Whole(); acc.Clear(); }
                astmOpen = true; lastFrame = null; badFrame = null; send(new[] { ACK }); continue;
            }
            if (b == ACK) { buf.RemoveAt(0); TxAck(); continue; }
            if (b == NAK) { buf.RemoveAt(0); TxNak(); continue; }
            if (b == EOT) { buf.RemoveAt(0); astmOpen = false; Done(false); if (txWait != null) StartTx(); continue; }
            if (b == STX)
            {
                int e = buf.FindIndex(1, x => x is ETX or ETB), lf = buf.FindIndex(1, x => x is LF or ENQ or EOT);
                if (e < 0 || (lf >= 0 && lf < e)) { if (lf >= 0 && buf[lf] == LF) { buf.RemoveRange(0, lf + 1); Bad++; send(new[] { NAK }); continue; } if (lf >= 0) { buf.RemoveRange(0, lf); continue; } return; }
                if (buf.Count < e + 2) return; string cs = "";
                if (buf[e + 1] != CR) { if (buf.Count < e + 3) return; cs = "" + (char)buf[e + 1] + (char)buf[e + 2]; }
                var fr = buf.GetRange(1, e).ToArray(); buf.RemoveRange(0, e + 1 + (cs == "" ? 0 : 2)); while (buf.Count > 0 && buf[0] is CR or LF) buf.RemoveAt(0);
                if (cs != "" && !cs.Equals(Cs(fr), StringComparison.OrdinalIgnoreCase))
                {   // birinchi marta rad etiladi; xuddi shu ramka aynan takrorlansa, analizator yig'indini boshqacha hisoblaydi
                    var id = fr.Concat(Encoding.ASCII.GetBytes(cs)).ToArray(); if (badFrame == null || !badFrame.SequenceEqual(id)) { badFrame = id; Bad++; log("ASTM nazorat yig'indisi mos emas, qayta so'raldi"); send(new[] { NAK }); continue; }
                }
                badFrame = null;
                if (lastFrame != null && lastFrame.SequenceEqual(fr)) { send(new[] { ACK }); continue; }
                lastFrame = fr; if (!astmOpen && quiet != null && Contains(quiet, fr.AsSpan(1, fr.Length - 2).ToArray())) { send(new[] { ACK }); continue; }
                int st = fr.Length > 1 && fr[0] is >= (byte)'0' and <= (byte)'7' ? 1 : 0; acc.AddRange(fr[st..^1]); if (fr[^1] == ETX && acc.Count > 0 && acc[^1] != CR) acc.Add(CR); broken = fr[^1] == ETB; send(new[] { ACK }); continue;
            }
            if (b == VT)
            {
                int e = buf.FindIndex(1, x => x is FS or VT); if (e < 0) return;
                if (buf[e] == VT) { buf.RemoveRange(0, e); Bad++; log("Chala HL7 xabari tashlandi"); continue; }
                var m = buf.GetRange(1, e - 1).ToArray(); buf.RemoveRange(0, e + 1); while (buf.Count > 0 && buf[0] is CR or LF) buf.RemoveAt(0); Give(m, false, true); continue;
            }
            if (b is CR or LF or FS or 0) { buf.RemoveAt(0); continue; }
            int n = Next(ENQ, STX, VT, EOT, ACK, NAK); if (n < 0) return; // ramkasiz matn: jimlik kutiladi
            var raw = buf.GetRange(0, n).ToArray(); buf.RemoveRange(0, n); if (raw.Length > 20) Give(raw, false, false);
        }
    }
    static bool Contains(byte[] a, byte[] b) => b.Length > 0 && a.AsSpan().IndexOf(b) >= 0;
    byte[] Whole() { var a = acc.ToArray(); if (broken) { int i = Array.LastIndexOf(a, CR); a = i < 0 ? Array.Empty<byte>() : a[..(i + 1)]; } broken = false; return a; }
    void Done(bool isQuiet)
    {
        var m = Whole(); acc.Clear();
        if (stash != null) { var s = stash; stash = null; if (s.Length > 0 && !(m.Length >= s.Length && m.AsSpan(0, s.Length).SequenceEqual(s)) && !IsQuery(s)) Give(s, false, false); }
        if (m.Length == 0) return;
        if (!isQuiet && quiet != null && (DateTime.UtcNow - quietAt).TotalMinutes < 5 && quiet.SequenceEqual(m)) { quiet = null; return; }
        if (isQuiet) { quiet = m; quietAt = DateTime.UtcNow; if (IsQuery(m)) return; } else quiet = null;
        Give(m, isQuiet, false);
    }
    static bool IsQuery(byte[] m) => Encoding.Latin1.GetString(m) is var t && Regex.IsMatch(t, @"(^|\r)Q\|") && !Regex.IsMatch(t, @"(^|\r)R\|");
    void Give(byte[] m, bool isQuiet, bool mllp)
    {
        var (h, a) = onMsg(m, isQuiet);
        if (h != null && mllp) foreach (var x in h) { var u = Encoding.UTF8.GetBytes(x); var o = new byte[u.Length + 3]; o[0] = VT; u.CopyTo(o, 1); o[^2] = FS; o[^1] = CR; send(o); }
        if (a != null) { txWait = a; if (!astmOpen) StartTx(); }
    }
    public void Tick()
    {
        var idle = (DateTime.UtcNow - LastRx).TotalMilliseconds;
        if (buf.Count > 0 && idle > 3000)
        {
            if (buf[0] == VT) { var m = buf.Skip(1).ToArray(); buf.Clear(); if (m.Length > 30 && m[^1] == CR) Give(m, true, true); else { Bad++; log("Chala HL7 xabari tashlandi"); } }
            else if (buf[0] == STX) { buf.Clear(); Bad++; if (astmOpen) send(new[] { NAK }); }
            else { var m = buf.ToArray(); buf.Clear(); if (m.Length > 20) Give(m, true, false); }
        }
        if (acc.Count > 0 && idle > 3000 && !broken) { astmOpen = false; Done(true); }
        else if (stash != null && acc.Count == 0 && idle > 3000) { var s = stash; stash = null; if (s.Length > 0 && !IsQuery(s)) Give(s, true, false); }
        if (tx != null && (DateTime.UtcNow - txAt).TotalSeconds > 15) { send(new[] { EOT }); tx = null; log("Analizator javobni qabul qilmadi (15 s)"); }
    }
    public void Close() { if (buf.Count > 0 && buf[0] == VT) { Bad++; buf.Clear(); } else if (buf.Count > 20 && buf[0] is not STX) { var m = buf.ToArray(); buf.Clear(); Give(m, true, false); } astmOpen = false; Done(true); }

    void StartTx()
    {
        var recs = txWait!; txWait = null; tx = new List<byte[]>(); int fn = 1;
        foreach (var r in recs)
        {
            var b = Encoding.UTF8.GetBytes(r + "\r");
            for (int i = 0; i < b.Length; i += 240) { var part = b.AsSpan(i, Math.Min(240, b.Length - i)); var f = new List<byte> { (byte)('0' + fn % 8) }; f.AddRange(part); f.Add(i + 240 >= b.Length ? ETX : ETB); var o = new List<byte> { STX }; o.AddRange(f); o.AddRange(Encoding.ASCII.GetBytes(Cs(f))); o.Add(CR); o.Add(LF); tx.Add(o.ToArray()); fn++; }
        }
        txI = -1; txTry = 0; txAt = DateTime.UtcNow; send(new[] { ENQ });
    }
    void TxAck() { if (tx == null) return; txI++; txTry = 0; txAt = DateTime.UtcNow; if (txI >= tx.Count) { send(new[] { EOT }); tx = null; if (txWait != null && !astmOpen) StartTx(); } else send(tx[txI]); }
    void TxNak() { if (tx == null) return; txAt = DateTime.UtcNow; if (++txTry > 6) { send(new[] { EOT }); tx = null; log("Analizator javobni qabul qilmadi (NAK)"); } else send(txI < 0 ? new[] { ENQ } : tx[txI]); }
}
