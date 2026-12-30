using System.Buffers.Binary;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace JohaLab;

/// <summary>Kompyuterning tarmoqlari: simli, Wi-Fi va VPN kartalari, yo'nalishlar va qo'shni qurilmalar. Serverni qidirish va manzilni ko'rsatish uchun.</summary>
public static class Nics
{
    static readonly string[] Vpn = { "vpn", "tap-", "wintun", "wireguard", "zerotier", "tailscale", "radmin", "hamachi", "openvpn", "l2tp", "pptp", "softether", "tun", "ppp" }, Fake = { "docker", "vethernet", "virtualbox", "vmware", "hyper-v", "wsl", "br-", "veth" };
    static string Kind(NetworkInterface n) { var d = (n.Name + " " + n.Description).ToLowerInvariant(); if (n.NetworkInterfaceType is NetworkInterfaceType.Ppp or NetworkInterfaceType.Tunnel || Vpn.Any(d.Contains)) return "VPN"; return n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || d.Contains("wi-fi") || d.Contains("wireless") || d.StartsWith("wl") ? "Wi-Fi" : "Simli tarmoq"; }
    /// <summary>Ishlab turgan tarmoq kartalarining IPv4 manzillari. Virtual mashina kartalari oxirida turadi.</summary>
    public static List<(string ip, string mask, string kind, string name)> Cards()
    {
        var L = new List<(string ip, string mask, string kind, string name, int o)>(); try { foreach (var n in NetworkInterface.GetAllNetworkInterfaces()) { if (n.OperationalStatus is not (OperationalStatus.Up or OperationalStatus.Unknown) || n.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue; var d = (n.Name + " " + n.Description).ToLowerInvariant(); foreach (var u in n.GetIPProperties().UnicastAddresses) if (u.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(u.Address)) L.Add((u.Address.ToString(), u.IPv4Mask?.ToString() is { } m && m != "0.0.0.0" ? m : "255.255.255.0", Kind(n), n.Name, u.Address.ToString().StartsWith("169.254.") ? 2 : Fake.Any(d.Contains) ? 1 : 0)); } } catch { } return L.OrderBy(q => q.o).Select(q => (q.ip, q.mask, q.kind, q.name)).ToList();
    }
    public static uint U(string ip) => BinaryPrimitives.ReadUInt32BigEndian(IPAddress.Parse(ip).GetAddressBytes()); public static IPAddress Ip(uint u) { var b = new byte[4]; BinaryPrimitives.WriteUInt32BigEndian(b, u); return new IPAddress(b); }
    /// <summary>10.x, 172.16–31.x, 192.168.x va 100.64–127.x (VPN): faqat ichki tarmoqlar qidiriladi, internetga so'rov yuborilmaydi.</summary>
    public static bool Private(uint u) => u >> 24 == 10 || u >> 20 == 0xAC1 || u >> 16 == 0xC0A8 || u >> 22 == 0x191;
    [DllImport("iphlpapi.dll")] static extern int GetIpForwardTable(IntPtr p, ref int size, bool order); [DllImport("iphlpapi.dll")] static extern int GetIpNetTable(IntPtr p, ref int size, bool order);
    static List<int[]> Table(Func<IntPtr, int, (int rc, int size)> f, int cols) { var L = new List<int[]>(); int sz = f(IntPtr.Zero, 0).size; if (sz <= 0) return L; var p = Marshal.AllocHGlobal(sz + 4096); try { if (f(p, sz + 4096).rc != 0) return L; int n = Marshal.ReadInt32(p); for (int i = 0; i < n; i++) { var r = new int[cols]; Marshal.Copy(p + 4 + i * cols * 4, r, 0, cols); L.Add(r); } } finally { Marshal.FreeHGlobal(p); } return L; }
    static uint N(int v) => BinaryPrimitives.ReverseEndianness((uint)v);
    /// <summary>Yo'nalishlar jadvali: VPN orqali ochilgan tarmoqlar shu yerdan topiladi.</summary>
    public static List<(uint net, uint mask)> Routes()
    {
        var L = new List<(uint, uint)>(); try { if (OperatingSystem.IsWindows()) foreach (var r in Table((p, s) => { int z = s; int rc = GetIpForwardTable(p, ref z, false); return (rc, z); }, 14)) L.Add((N(r[0]), N(r[1]))); else if (File.Exists("/proc/net/route")) foreach (var s in File.ReadLines("/proc/net/route").Skip(1)) { var c = s.Split('\t'); if (c.Length > 7) L.Add((N((int)Convert.ToUInt32(c[1], 16)), N((int)Convert.ToUInt32(c[7], 16)))); } } catch { } return L.Where(r => r.Item1 != 0 && Private(r.Item1)).Distinct().ToList();
    }
    /// <summary>Yaqinda aloqa bo'lgan qurilmalar (ARP jadvali).</summary>
    public static List<uint> Near()
    {
        var L = new List<uint>(); try { if (OperatingSystem.IsWindows()) foreach (var r in Table((p, s) => { int z = s; int rc = GetIpNetTable(p, ref z, false); return (rc, z); }, 6)) L.Add(N(r[4])); else if (File.Exists("/proc/net/arp")) foreach (var s in File.ReadLines("/proc/net/arp").Skip(1)) if (IPAddress.TryParse(s.Split(' ')[0], out var a)) L.Add(U(a.ToString())); } catch { } return L.Where(u => Private(u) && (u & 255) != 255).Distinct().ToList();
    }
    /// <summary>Qidiriladigan manzillar: har karta tarmog'i, VPN yo'nalishlari va qo'shnilar. Juda katta tarmoqda o'z bo'lagi va qo'shni bo'laklari olinadi.</summary>
    public static List<uint> Sweep(int max = 6000)
    {
        var S = new HashSet<uint>(); var own = Cards().Select(c => U(c.ip)).ToHashSet(); foreach (var u in Near()) S.Add(u); void Net(uint net, uint mask, uint? me) { uint n = ~mask; if (n == 0) { S.Add(net); return; } if (n > 1023) { if (me is { } m) Net(m & 0xFFFFFF00, 0xFFFFFF00, null); else for (uint k = 0; k < 4; k++) Net((net & mask) + (k << 8), 0xFFFFFF00, null); return; } for (uint i = 1; i < n && S.Count < max; i++) S.Add((net & mask) + i); }
        foreach (var c in Cards()) if (Private(U(c.ip))) Net(U(c.ip), U(c.mask), U(c.ip)); foreach (var (net, mask) in Routes().OrderByDescending(r => r.mask)) if (!own.Any(o => (o & mask) == (net & mask) && ~mask <= 1023)) Net(net, mask, null); S.ExceptWith(own); return S.Take(max).ToList();
    }
}
