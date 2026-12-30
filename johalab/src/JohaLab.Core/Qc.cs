namespace JohaLab;

public sealed record QcPoint(long Id, long At, double Val, double Z, int Level = 0, string Run = "");

/// <summary>Laboratoriya ichki nazorati: Westgard, Shewhart, EWMA, CUSUM, Sigma, QGI, noaniqlik.</summary>
public static class Qc
{
    public const string Default = "1-3s,2-2s,R-4s,4-1s,10x";
    public static readonly string[] Rules = { "1-2s", "1-2.5s", "1-3s", "1-3.5s", "2-2s", "2of3-2s", "R-4s", "3-1s", "4-1s", "6x", "7T", "8x", "9x", "10x", "12x" };

    /// <summary>Oxirgi nuqta uchun buzilgan qoidalar. z — eskidan yangiga, shu darajadagi o'lchovlar; peer — shu seriyadagi boshqa darajalar.</summary>
    public static List<string> Check(IReadOnlyList<double> z, IEnumerable<string> rules, IReadOnlyList<double>? peer = null)
    {
        var bad = new List<string>(); int n = z.Count; if (n == 0) return bad; double x = z[n - 1];
        bool Side(int k, double lim) { if (n < k) return false; bool up = true, dn = true; for (int i = n - k; i < n; i++) { if (z[i] <= lim) up = false; if (z[i] >= -lim) dn = false; } return up || dn; }
        foreach (var r in rules.Select(r => r.Trim()))
        {
            bool b = r switch
            {
                "1-2s" => Math.Abs(x) > 2, "1-2.5s" => Math.Abs(x) > 2.5, "1-3s" => Math.Abs(x) > 3, "1-3.5s" => Math.Abs(x) > 3.5,
                "2-2s" => Side(2, 2) || (peer != null && peer.Any(p => (p > 2 && x > 2) || (p < -2 && x < -2))),
                "2of3-2s" => n >= 3 && (Enumerable.Range(n - 3, 3).Count(i => z[i] > 2) >= 2 && x > 2 || Enumerable.Range(n - 3, 3).Count(i => z[i] < -2) >= 2 && x < -2),
                "R-4s" => peer != null && peer.Count > 0 ? peer.Any(p => (p > 2 && x < -2) || (p < -2 && x > 2)) : n >= 2 && ((x > 2 && z[n - 2] < -2) || (x < -2 && z[n - 2] > 2)),
                "3-1s" => Side(3, 1), "4-1s" => Side(4, 1), "6x" => Side(6, 0), "8x" => Side(8, 0), "9x" => Side(9, 0), "10x" => Side(10, 0), "12x" => Side(12, 0),
                "7T" => n >= 7 && (Enumerable.Range(n - 6, 6).All(i => z[i] > z[i - 1]) || Enumerable.Range(n - 6, 6).All(i => z[i] < z[i - 1])),
                _ => false
            };
            if (b) bad.Add(r);
        }
        return bad;
    }
    /// <summary>0 — joyida, 1 — ogohlantirish, 2 — rad etildi</summary>
    public static int State(List<string> bad) => bad.Count == 0 ? 0 : bad.All(b => b is "1-2s" or "1-2.5s") ? 1 : 2;

    public static (double mean, double sd, double cv, int n) Stats(IEnumerable<double> v)
    {
        var a = v.ToArray(); if (a.Length == 0) return (0, 0, 0, 0); double m = a.Average(), s = a.Length > 1 ? Math.Sqrt(a.Sum(x => (x - m) * (x - m)) / (a.Length - 1)) : 0;
        return (m, s, m == 0 ? 0 : s / Math.Abs(m) * 100, a.Length);
    }
    public static double[] Ewma(IReadOnlyList<double> z, double lambda = 0.2) { var r = new double[z.Count]; double e = 0; for (int i = 0; i < z.Count; i++) { e = lambda * z[i] + (1 - lambda) * e; r[i] = e; } return r; }
    public static double EwmaLimit(int i, double lambda = 0.2, double l = 3) => l * Math.Sqrt(lambda / (2 - lambda) * (1 - Math.Pow(1 - lambda, 2 * (i + 1))));
    public static (double[] up, double[] dn) Cusum(IReadOnlyList<double> z, double k = 0.5) { var u = new double[z.Count]; var d = new double[z.Count]; double a = 0, b = 0; for (int i = 0; i < z.Count; i++) { a = Math.Max(0, a + z[i] - k); b = Math.Min(0, b + z[i] + k); u[i] = a; d[i] = b; } return (u, d); }

    /// <summary>Sigma, sifat maqsadi indeksi (QGI), tavsiya etilgan qoidalar, RMSD.</summary>
    public static Rec Quality(double mean, double sd, double target, double tea, double? extBias)
    {
        double cv = mean == 0 ? 0 : sd / Math.Abs(mean) * 100, bias = extBias ?? (target == 0 ? 0 : (mean - target) / Math.Abs(target) * 100);
        var r = Rec.Of("cv", cv, "bias", bias, "rmsd", Math.Sqrt(cv * cv + bias * bias));
        if (tea > 0 && cv > 0)
        {
            double sg = (tea - Math.Abs(bias)) / cv, q = Math.Abs(bias) / (1.5 * cv); r["sigma"] = sg; r["qgi"] = q; r["te"] = Math.Abs(bias) + 1.65 * cv;
            r["cause"] = sg >= 6 ? "" : q < 0.8 ? "Takrorlanish past (tasodifiy xato)" : q > 1.2 ? "Siljish bor (sistematik xato)" : "Ikkala xato ham bor";
            r["advice"] = sg >= 6 ? "1-3s" : sg >= 5 ? "1-3s,2-2s,R-4s" : sg >= 4 ? "1-3s,2-2s,R-4s,4-1s" : "1-3s,2-2s,R-4s,4-1s,8x";
        }
        return r;
    }
    /// <summary>O'lchov noaniqligi (ISO/TS 20914 yondashuvi): u = √(uRw² + uCal² + bias²), U = 2u.</summary>
    public static (double u, double U) Uncertainty(double cvLong, double uCal, double bias) { var u = Math.Sqrt(cvLong * cvLong + uCal * uCal + bias * bias); return (u, 2 * u); }

    /// <summary>Ikki analizatorni solishtirish: Bland-Altman, Passing-Bablok va korrelyatsiya.</summary>
    public static Rec Compare(IReadOnlyList<(double x, double y)> p)
    {
        int n = p.Count; if (n < 3) return Rec.Of("n", n);
        var df = p.Select(a => a.y - a.x).ToArray(); var (md, sd, _, _) = Stats(df); double mx = p.Average(a => a.x), my = p.Average(a => a.y);
        double sxy = p.Sum(a => (a.x - mx) * (a.y - my)), sxx = p.Sum(a => (a.x - mx) * (a.x - mx)), syy = p.Sum(a => (a.y - my) * (a.y - my));
        var sl = new List<double>(); for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++) { double dx = p[j].x - p[i].x, dy = p[j].y - p[i].y; if (dx == 0 && dy == 0) continue; var s = dx == 0 ? (dy > 0 ? 1e12 : -1e12) : dy / dx; if (s != -1) sl.Add(s); }
        sl.Sort(); int K = sl.Count(s => s < -1), N = sl.Count; double b = N == 0 ? 1 : N % 2 == 1 ? sl[Math.Min(N - 1, (N - 1) / 2 + K)] : (sl[Math.Min(N - 1, N / 2 - 1 + K)] + sl[Math.Min(N - 1, N / 2 + K)]) / 2;
        var ic = p.Select(a => a.y - b * a.x).OrderBy(v => v).ToArray(); double a0 = n % 2 == 1 ? ic[n / 2] : (ic[n / 2 - 1] + ic[n / 2]) / 2;
        return Rec.Of("n", n, "diff", md, "sd", sd, "lo", md - 1.96 * sd, "hi", md + 1.96 * sd, "r", sxx * syy == 0 ? 0 : sxy / Math.Sqrt(sxx * syy), "slope", b, "icept", a0, "pct", mx == 0 ? 0 : md / Math.Abs(mx) * 100);
    }
}
