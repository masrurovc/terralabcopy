using JohaLab; using JohaLab.Server; using JohaLab.Tests;
Console.OutputEncoding = System.Text.Encoding.UTF8;
var what = args.Length > 0 ? args[0] : "all"; var dir = args.Length > 1 ? args[1] : Path.Combine(Path.GetTempPath(), "jltest_" + Environment.ProcessId);
if (what is "rasm") { Rasm.Run(dir); return 0; }
if (what is "bench") { Bench.Run(dir, args.Length > 2 ? int.Parse(args[2]) : 100000); return 0; }
if (what is "blank") { BlankShot.Run(dir); return 0; }
if (what is "demo") { Demo.Run(dir); return 0; }
if (what is "all" or "core") CoreTests.Run(); if (what is "all" or "wire") WireTests.Run(); if (what is "all" or "flow") FlowTests.Run(dir); if (what is "all" or "ext") ExtTests.Run(dir + "_e"); if (what is "all" or "pay") ExtTests.RunB(dir + "_p"); if (what is "all" or "rep") RepTests.Run(dir + "_r"); if (what is "all" or "rol") RolTests.Run(dir + "_r"); if (what is "all" or "cab") CabTests.Run(dir + "_c"); if (what is "all" or "sys") SysTests.Run(dir + "_s"); if (what is "all" or "clinic") ClinicTests.Run(dir + "_k", args.Length > 2 ? args[2] : null);
Console.WriteLine($"\n{(T.Bad == 0 ? "HAMMASI O'TDI" : "XATO BOR")}: {T.Good} o'tdi, {T.Bad} xato"); return T.Bad;

namespace JohaLab.Tests
{
    public static class T
    {
        public static int Good, Bad; public static void H(string s) => Console.WriteLine("\n== " + s);
        public static void Ok(string n, bool c, object? got = null) { if (c) Good++; else { Bad++; Console.WriteLine($"  XATO  {n}   {(got == null ? "" : J.Str(got))}"); } }
        public static void Eq(string n, object? got, object? want) => Ok(n, Val.S(got) == Val.S(want), Rec.Of("olindi", got, "kutildi", want));
        public static void Near(string n, double got, double want, double e = 1e-3) => Ok(n, Math.Abs(got - want) <= e, Rec.Of("olindi", got, "kutildi", want));
        public static string Err(Func<object?> f) { try { f(); return ""; } catch (JohaException e) { return e.Message; } }
        public static void Fail(string n, string part, Func<object?> f) { var e = Err(f); Ok(n, e != "" && e.Contains(part, StringComparison.OrdinalIgnoreCase), e == "" ? "xato chiqmadi" : e); }
    }
    /// <summary>Bitta foydalanuvchi nomidan RPC chaqiruvlari.</summary>
    public sealed class User(JohaLab.Server.Server s, Session u) { public Session S => u; public object? this[string m, params object?[] kv] => s.Call(m, Rec.Of(kv), u); public Rec R(string m, params object?[] kv) => (Rec)s.Call(m, Rec.Of(kv), u)!; public List<Rec> L(string m, params object?[] kv) => ((System.Collections.IEnumerable)s.Call(m, Rec.Of(kv), u)!).Cast<object?>().OfType<Rec>().ToList(); public object? C(string m, Rec a) => s.Call(m, a, u); }
}
