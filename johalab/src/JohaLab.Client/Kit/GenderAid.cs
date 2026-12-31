using Avalonia.Controls;

namespace JohaLab.Client;

/// <summary>Familiya, ism va sharifdan jinsni o'zi tanlaydi. Xodim qo'lda o'zgartirsa, shu bemorda boshqa tegmaydi. Me'yorlar jinsga bog'liq, shuning uchun o'zi tanlangani maydon nomida yozib turiladi.</summary>
public sealed class GenderAid
{
    readonly Form f; bool on, self; int asked; readonly TextBlock tip = U.Tx("", "dim", "Accent"); string last = "";
    GenderAid(Form f, bool on)
    {
        this.f = f; this.on = on; var c = f.Ctl<ComboBox>("sex"); if (c.Parent is StackPanel p && p.Children[0] is StackPanel l) l.Children.Add(tip); foreach (var k in new[] { "last", "first", "middle" }) f.Ctl<TextBox>(k).PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) Look(); }; c.SelectionChanged += (_, _) => { if (!self) { if (c.SelectedIndex >= 0) this.on = false; tip.Text = ""; } };
    }
    public static GenderAid Attach(Form f, bool on = true) => new(f, on);
    /// <summary>Yangi bemor boshlandi: yana o'zi tanlaydi. Bazadagi bemor ochilsa o'chiriladi.</summary>
    public void Reset(bool on) { this.on = on; last = ""; tip.Text = ""; }
    void Look()
    {
        if (!on) return; string T(string k) => f.Ctl<TextBox>(k).Text ?? ""; string a = T("last"), b = T("first"), m = T("middle"), key = a + "|" + b + "|" + m; if (key == last) return; last = key; int s = Jins.Top(a, b, m); Put(s); int me = ++asked;
        // ism ro'yxatda yo'q bo'lsa, bazadagi adashlariga qaraladi
        if (s == 0 && b.Trim().Length >= 3 && m == "") U.Later(async () => { if (me != asked || !on) return; try { int x = (int)Val.L(await Net.C("pat.sexof", "first", b)); if (me == asked && on && x > 0) Put(x); } catch (Exception e) when (e is NetError or JohaException) { } }, 350);
    }
    void Put(int s) { self = true; f.Set("sex", s == 0 ? "" : s.ToString()); self = false; tip.Text = s == 0 ? "" : Tr.T("ismdan"); ToolTip.SetTip(tip, Tr.T("Jins ism-familiyadan o'zi tanlandi. Noto'g'ri bo'lsa, o'zgartiring")); }
}
