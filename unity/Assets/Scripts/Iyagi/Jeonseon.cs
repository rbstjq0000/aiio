using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;

// 게임이랑 게임을 잇는 전선. 지금은 한 컴퓨터 안(127.0.0.1)에서만. 먼저 켠 쪽이 방장(0번), 나중에 켠 쪽은 손님(1~7번)
// 밖에서는 이 표면만 씀: Deureoga로 들어가고, Bonae로 보내고, Deutgi[종류]에 받을 함수를 걸어 둠. 스팀으로 바꿀 땐 이 파일 속만 바꾸면 됨
// 방장은 손님끼리 보내는 것도 받아서 넘겨줌. 온 것은 본줄기에서 Doligi를 부를 때 한꺼번에 처리하니 받는 함수에서 유니티 것을 마음대로 써도 됨
public static class Jeonseon
{
    public const int Pan = 25, Mun = 47213, Maks = 8;      // Pan은 주고받는 꼴이 바뀔 때마다 올림. 다르면 못 들어감
    public static int Na = -1; public static bool Itda => Na >= 0; public static int Jang = -1; public static bool Bang => Na >= 0 && Na == Jang; public static bool Itneun => olT >= 0; public static string Wae = "";      // 내 번호. 안 이어졌으면 -1. Jang은 방장 번호(나가면 남은 사람 가운데 제일 작은 번호가 이어받음). Itneun은 새 방장한테 다시 잇는 중. Wae는 끊긴 까닭
    public static readonly Dictionary<byte, Action<int, BinaryReader>> Deutgi = new Dictionary<byte, Action<int, BinaryReader>>();      // (보낸 사람 번호, 내용)
    public static event Action<int> Wasseo, Gasseo; public static event Action Kkeunkim, Jangdoem;      // 누가 들어옴, 나감, 방이 없어짐, 내가 방장을 이어받고 남은 사람이 다 붙음
    public static readonly SortedSet<int> Saram = new SortedSet<int>();      // 나 말고 이어진 사람들
    const byte Annyeong = 1, Beonho = 2, On = 3, Gan = 4;

    class Jul { public TcpClient c; public NetworkStream s; public int id = -1; public volatile bool dead; public readonly BlockingCollection<byte[]> na = new BlockingCollection<byte[]>(4096); }
    struct Pyeonji { public Jul j; public byte[] b; public bool neom; }      // b가 비면 그 줄이 끊긴 것. neom은 읽는 줄기에서 벌써 넘긴 것
    // 몸 편지(Mom)는 제일 많고 늦으면 바로 티가 나서, 방장 화면이 멈춰 있어도 가게 읽는 줄기에서 바로 넘김. 같은 장소에 있는 사람한테만
    public const byte Mom = 10; static volatile Jul[] julBok = new Jul[0]; static readonly byte[] got = new byte[128]; public static void Jari(int id, byte g) { if (id >= 0 && id < got.Length) got[id] = g; } static bool Gat(int a, int b) => a >= 0 && b >= 0 && got[a] != 0 && got[a] == got[b];
    static TcpListener gwi; static readonly List<Jul> jul = new List<Jul>(); static readonly ConcurrentQueue<Pyeonji> ham = new ConcurrentQueue<Pyeonji>(); static readonly ConcurrentQueue<TcpClient> mun = new ConcurrentQueue<TcpClient>(); static int hoe;

    // 방이 없으면 내가 열고, 있으면 들어감. 몇 초 걸릴 수 있어서 코루틴. 끝나고 Itda를 볼 것
    public static int munSi;      // 시험 여러 벌을 한꺼번에 돌릴 때만. 0이면 늘 쓰는 문
    public static System.Collections.IEnumerator Deureoga(int port = Mun)
    {
        Kkeunki(); Wae = ""; int my = hoe; if (munSi > 0) port = munSi;
        olMun = port; if (Yeolgi(port)) { Na = Jang = 0; yield break; }
        var t = new TcpClient(); var e = t.BeginConnect(IPAddress.Loopback, port, null, null); float to = Time.realtimeSinceStartup + 4; while (!e.IsCompleted && Time.realtimeSinceStartup < to) yield return null; bool ok = false; try { if (e.IsCompleted) { t.EndConnect(e); ok = true; } } catch { } if (!ok || my != hoe) { t.Close(); Wae = "방에 못 들어감"; yield break; }
        var j = Itgi(t); j.id = 0; Sseo(j, Ssa(-1, 0, Annyeong, w => { w.Write(Pan); w.Write((sbyte)-1); })); to = Time.realtimeSinceStartup + 5; while (Na < 0 && !j.dead && Time.realtimeSinceStartup < to) { Doligi(); yield return null; } if (Na < 0) { var w = Wae; Kkeunki(); Wae = w == "" ? "방에 못 들어감" : w; }
    }
    static bool Yeolgi(int port) { try { var g = new TcpListener(IPAddress.Loopback, port) { ExclusiveAddressUse = true }; g.Start(); gwi = g; new Thread(() => { try { while (true) { var c = g.AcceptTcpClient(); mun.Enqueue(c); } } catch { } }) { IsBackground = true }.Start(); return true; } catch (SocketException) { return false; } }
    public static void Kkeunki() { hoe++; OlBiugi(); bogwan.Clear(); Array.Clear(bon, 0, bon.Length); nabeon = 0; julBok = new Jul[0]; Array.Clear(got, 0, got.Length); try { gwi?.Stop(); } catch { } gwi = null; foreach (var j in jul) Datgi(j); jul.Clear(); while (ham.TryDequeue(out _)) { } while (mun.TryDequeue(out var c)) c.Close(); Saram.Clear(); Na = Jang = -1; }

    // 보내기. to가 -1이면 모두, 아니면 그 사람만
    public static void Bonae(byte jong, Action<BinaryWriter> sseugi = null, int to = -1)
    {
        if (!Itda || to == Na) return; var b = Ssa(Na, to, jong, sseugi, jong == Mom ? 0 : ++nabeon); if (jong != Mom && (!Bang || gidae != null)) Bogwan(Na, to, b); if (Itneun) return; if (!Bang) { if (jul.Count > 0) Sseo(jul[0], b); return; } foreach (var j in jul) if (j.id >= 0 && (to < 0 || j.id == to) && (jong != Mom || Gat(Na, j.id))) Sseo(j, b);
    }

    // 매 장 한 번. 온 편지를 차례로 처리
    public static void Doligi()
    {
        if (Itneun) OlT(); else if (gidae != null) GidaeT(); while (mun.TryDequeue(out var c)) if (Bang) Itgi(c); else c.Close();
        for (int n = ham.Count; n > 0 && ham.TryDequeue(out var p); n--)
        {
            if (!jul.Contains(p.j)) continue; if (p.b == null) { Kkeunheo(p.j); continue; }
            var r = new BinaryReader(new MemoryStream(p.b)); int from = r.ReadSByte(), to = r.ReadSByte(); byte jong = r.ReadByte(); int bn = r.ReadInt32(); if (Bang) from = p.j.id;      // 남인 척 못 하게
            try
            {
                if (jong < 10) { Injeong(p.j, from, jong, r); continue; }
                if (from < 0) continue; if (Bang && to != Na && !p.neom) { p.b[0] = (byte)(sbyte)from; if (gidae != null && jong != Mom) Bogwan(from, to, p.b); foreach (var q in jul) if (q != p.j && q.id >= 0 && (to < 0 || q.id == to)) Sseo(q, p.b); if (to >= 0) continue; }
                if (bn > 0 && from < bon.Length) { if (bn <= bon[from]) continue; bon[from] = bn; }      // 방장이 바뀔 때 다시 보낸 것이 두 번 오는 일이 있음
                if (Deutgi.TryGetValue(jong, out var f)) f(from, r);
            }
            catch (Exception e) { Debug.LogException(e); }
        }
    }
    static void Injeong(Jul j, int from, byte jong, BinaryReader r)
    {
        if (jong == Annyeong && Bang)
        {
            int pan = r.ReadInt32(), id = -1, won = pan == Pan ? r.ReadSByte() : -1; if (won >= 0 && gidae != null && gidae.Remove(won)) { j.id = won; BeonhoBonae(j); foreach (var q in bogwan) if (q.from != won && (q.to < 0 || q.to == won)) Sseo(j, q.b); return; }      // 쓰던 번호 그대로 다시 붙음. 그사이 오간 것을 몰아서 줌
            if (won >= 0 && won < Maks && won != Na && !Saram.Contains(won)) id = won; for (int i = 0; i < Maks && id < 0; i++) if (i != Na && !Saram.Contains(i)) id = i; if (pan != Pan || id < 0) { Sseo(j, Ssa(Na, -1, Gan, w => { w.Write((byte)255); w.Write(pan != Pan ? "게임 판이 서로 다름" : "방이 꽉 참"); })); return; } j.id = id; bon[id] = 0; BeonhoBonae(j); foreach (var q in jul) if (q != j && q.id >= 0) Sseo(q, Ssa(Na, q.id, On, w => w.Write((byte)id))); Saram.Add(id); Wasseo?.Invoke(id);
        }
        else if (jong == Beonho && !Bang) { int na = r.ReadByte(), jang = r.ReadByte(); var l = new SortedSet<int> { jang }; for (int n = r.ReadByte(); n > 0; n--) l.Add(r.ReadByte()); l.Remove(na); j.id = jang; if (Itneun) { OlBucheum(j, na, jang, l); return; } Na = na; Jang = jang; Saram.UnionWith(l); }
        else if (jong == On && !Bang) { int id = r.ReadByte(); if (Saram.Add(id)) { bon[id] = 0; Wasseo?.Invoke(id); } }
        else if (jong == Gan && !Bang) { int id = r.ReadByte(); if (id == 255) { Wae = r.ReadString(); Kkeunheo(j); } else if (Saram.Remove(id)) Gasseo?.Invoke(id); }
    }
    static void Kkeunheo(Jul j)
    {
        Datgi(j); jul.Remove(j); julBok = jul.ToArray(); if (!Bang) { if (j == olJ) { olJ = null; olDaeum = Time.realtimeSinceStartup + .12f; return; } if (Itneun) return; bool was = Na >= 0; if (was && Wae == "") { OlSijak(); return; } if (Wae == "") Wae = "방장이 나감"; Saram.Clear(); Na = Jang = -1; if (was) Kkeunkim?.Invoke(); return; }
        if (j.id >= 0) Nagam(j.id);
    }
    static void Nagam(int id) { if (!Saram.Remove(id)) return; got[id] = 0; foreach (var q in jul) if (q.id >= 0) Sseo(q, Ssa(Na, q.id, Gan, w => w.Write((byte)id))); Gasseo?.Invoke(id); }
    static void BeonhoBonae(Jul j) => Sseo(j, Ssa(Na, j.id, Beonho, w => { w.Write((byte)j.id); w.Write((byte)Na); w.Write((byte)Saram.Count); foreach (int q in Saram) w.Write((byte)q); }));

    // ── 방장이 나가면 ── 남은 사람 가운데 번호가 제일 작은 쪽이 같은 문을 다시 열고, 나머지는 거기로 다시 붙음. 번호는 그대로
    // 끊기던 때 오가던 편지가 없어질 수 있어서, 저마다 제가 보낸 것 몇 초 치를 갖고 있다가 붙자마자 다시 보냄. 받은 쪽은 차례 번호(bon)를 보고 벌써 받은 것을 버림
    static readonly int[] bon = new int[128]; static int nabeon; static readonly Queue<(float t, int from, int to, byte[] b)> bogwan = new Queue<(float, int, int, byte[])>(); static SortedSet<int> gidae; static float gidaeT;      // gidae는 아직 안 붙은 사람
    static float olT = -1, olDaeum, olCT; static int olJang, olSun, olMun; static TcpClient olC; static IAsyncResult olE; static Jul olJ; const float Mukhim = 3, OlMaks = 14;
    static void Bogwan(int from, int to, byte[] b) { float t = Time.realtimeSinceStartup; if (b.Length < 20000) bogwan.Enqueue((t, from, to, b)); if (!Itneun && gidae == null) while (bogwan.Count > 0 && bogwan.Peek().t < t - Mukhim) bogwan.Dequeue(); }
    static void OlBiugi() { olT = -1; gidae = null; try { olC?.Close(); } catch { } olC = null; olE = null; olJ = null; }
    static void OlSijak() { olJang = Jang; Jang = -1; olT = Time.realtimeSinceStartup; olDaeum = olT + .03f; olSun = 0; foreach (int q in Saram) if (q != olJang && q < Na) olSun++; }
    static void OlT()
    {
        float t = Time.realtimeSinceStartup; if (t - olT > OlMaks) { OlBiugi(); Wae = "방장이 나감"; Saram.Clear(); Na = Jang = -1; Kkeunkim?.Invoke(); return; }
        if (olC != null) { if (!olE.IsCompleted) { if (t - olCT < 3) return; try { olC.Close(); } catch { } olC = null; return; } try { olC.EndConnect(olE); olJ = Itgi(olC); olC = null; olCT = t; Sseo(olJ, Ssa(-1, 0, Annyeong, w => { w.Write(Pan); w.Write((sbyte)Na); })); } catch { try { olC?.Close(); } catch { } olC = null; olDaeum = t + .12f; } return; }
        if (olJ != null) { if (t - olCT > 2.5f) Datgi(olJ); return; } if (t < olDaeum) return;
        // 내 차례면 문을 엶. 앞사람이 못 열면 3초 뒤에 다음 사람이
        if (t - olT >= olSun * 3 && Yeolgi(olMun)) { int id = olJang; olT = -1; Jang = Na; gidae = new SortedSet<int>(Saram); gidae.Remove(id); gidaeT = t; Nagam(id); return; }
        olDaeum = t + .15f; if (olSun == 0 && t - olT < 2) return; olC = new TcpClient(); olCT = t; try { olE = olC.BeginConnect(IPAddress.Loopback, olMun, null, null); } catch { olC = null; }
    }
    static void OlBucheum(Jul j, int na, int jang, SortedSet<int> l)
    {
        olT = -1; olJ = null; Jang = jang; Na = na; foreach (var q in bogwan) if (q.from == na) Sseo(j, q.b); foreach (int q in new List<int>(Saram)) if (!l.Contains(q)) { Saram.Remove(q); got[q] = 0; Gasseo?.Invoke(q); } foreach (int q in l) if (Saram.Add(q)) { bon[q] = 0; Wasseo?.Invoke(q); }
    }
    static void GidaeT() { if (gidae.Count > 0 && Time.realtimeSinceStartup - gidaeT < 8) return; var l = new List<int>(gidae); gidae = null; foreach (int q in l) Nagam(q); Jangdoem?.Invoke(); }


    // ── 줄 하나 ── 앞 네 자리는 길이. 읽는 손, 쓰는 손을 따로 둬서 본줄기가 안 멈춤
    static Jul Itgi(TcpClient c)
    {
        c.NoDelay = true; var j = new Jul { c = c, s = c.GetStream() }; jul.Add(j); julBok = jul.ToArray();
        new Thread(() => { var h = new byte[4]; try { while (true) { Ilgi(j.s, h, 4); int n = BitConverter.ToInt32(h, 0); if (n < 7 || n > 1 << 20) break; var b = new byte[n]; Ilgi(j.s, b, n); bool neom = Bang && j.id >= 0 && b[2] == Mom && b[1] == 255; if (neom) { b[0] = (byte)j.id; foreach (var q in julBok) if (q != j && q.id >= 0 && Gat(j.id, q.id)) Sseo(q, b); if (!Gat(Na, j.id)) continue; } ham.Enqueue(new Pyeonji { j = j, b = b, neom = neom }); } } catch { } j.dead = true; ham.Enqueue(new Pyeonji { j = j }); }) { IsBackground = true }.Start();
        new Thread(() => { try { foreach (var b in j.na.GetConsumingEnumerable()) { j.s.Write(BitConverter.GetBytes(b.Length), 0, 4); j.s.Write(b, 0, b.Length); } } catch { } try { j.c.Close(); } catch { } }) { IsBackground = true }.Start(); return j;
    }
    static void Ilgi(Stream s, byte[] b, int n) { for (int i = 0; i < n;) { int k = s.Read(b, i, n - i); if (k <= 0) throw new EndOfStreamException(); i += k; } }
    static void Sseo(Jul j, byte[] b) { if (j.dead || j.na.IsAddingCompleted) return; if (!j.na.TryAdd(b)) Datgi(j); }
    static void Datgi(Jul j) { j.dead = true; try { j.na.CompleteAdding(); } catch { } }      // 쌓인 것까지 다 쓰고 닫힘
    static byte[] Ssa(int from, int to, byte jong, Action<BinaryWriter> f, int bn = 0) { var m = new MemoryStream(); var w = new BinaryWriter(m); w.Write((sbyte)from); w.Write((sbyte)to); w.Write(jong); w.Write(bn); f?.Invoke(w); w.Flush(); return m.ToArray(); }

    // ── 자주 쓰는 꼴 ──
    public static void Sseu(this BinaryWriter w, Vector3 v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); } public static Vector3 V3(this BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
    // 돌린 각도 하나를 네 자리로. 제일 큰 것 하나는 빼고 셋만 10비트씩
    public static void Sseu(this BinaryWriter w, Quaternion q) { int m = 0; float b = 0; for (int i = 0; i < 4; i++) if (Mathf.Abs(q[i]) > b) { b = Mathf.Abs(q[i]); m = i; } float s = q[m] < 0 ? -1 : 1; uint u = (uint)m; for (int i = 0; i < 4; i++) if (i != m) u = u << 10 | (uint)Mathf.Clamp(Mathf.RoundToInt((q[i] * s / 1.41422f + .5f) * 1023), 0, 1023); w.Write(u); }
    public static Quaternion Qt(this BinaryReader r) { uint u = r.ReadUInt32(); int m = (int)(u >> 30); var q = new Quaternion(); float s = 0; for (int i = 3; i >= 0; i--) if (i != m) { float v = ((u & 1023) / 1023f - .5f) * 1.41422f; u >>= 10; q[i] = v; s += v * v; } q[m] = Mathf.Sqrt(Mathf.Max(0, 1 - s)); return q.normalized; }
}
