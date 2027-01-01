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
    public const int Pan = 6, Mun = 47213, Maks = 8;      // Pan은 주고받는 꼴이 바뀔 때마다 올림. 다르면 못 들어감
    public static int Na = -1; public static bool Itda => Na >= 0; public static bool Bang => Na == 0; public static string Wae = "";      // 내 번호. 안 이어졌으면 -1. Wae는 끊긴 까닭
    public static readonly Dictionary<byte, Action<int, BinaryReader>> Deutgi = new Dictionary<byte, Action<int, BinaryReader>>();      // (보낸 사람 번호, 내용)
    public static event Action<int> Wasseo, Gasseo; public static event Action Kkeunkim;      // 누가 들어옴, 나감, 방장이 나가서 방이 없어짐
    public static readonly SortedSet<int> Saram = new SortedSet<int>();      // 나 말고 이어진 사람들
    const byte Annyeong = 1, Beonho = 2, On = 3, Gan = 4;

    class Jul { public TcpClient c; public NetworkStream s; public int id = -1; public volatile bool dead; public readonly BlockingCollection<byte[]> na = new BlockingCollection<byte[]>(4096); }
    struct Pyeonji { public Jul j; public byte[] b; public bool neom; }      // b가 비면 그 줄이 끊긴 것. neom은 읽는 줄기에서 벌써 넘긴 것
    // 몸 편지(Mom)는 제일 많고 늦으면 바로 티가 나서, 방장 화면이 멈춰 있어도 가게 읽는 줄기에서 바로 넘김. 같은 장소에 있는 사람한테만
    public const byte Mom = 10; static volatile Jul[] julBok = new Jul[0]; static readonly byte[] got = new byte[128]; public static void Jari(int id, byte g) { if (id >= 0 && id < got.Length) got[id] = g; } static bool Gat(int a, int b) => got[a] != 0 && got[a] == got[b];
    static TcpListener gwi; static readonly List<Jul> jul = new List<Jul>(); static readonly ConcurrentQueue<Pyeonji> ham = new ConcurrentQueue<Pyeonji>(); static readonly ConcurrentQueue<TcpClient> mun = new ConcurrentQueue<TcpClient>(); static int hoe;

    // 방이 없으면 내가 열고, 있으면 들어감. 몇 초 걸릴 수 있어서 코루틴. 끝나고 Itda를 볼 것
    public static int munSi;      // 시험 여러 벌을 한꺼번에 돌릴 때만. 0이면 늘 쓰는 문
    public static System.Collections.IEnumerator Deureoga(int port = Mun)
    {
        Kkeunki(); Wae = ""; int my = hoe; if (munSi > 0) port = munSi;
        try { var g = new TcpListener(IPAddress.Loopback, port) { ExclusiveAddressUse = true }; g.Start(); gwi = g; Na = 0; new Thread(() => { try { while (true) { var c = g.AcceptTcpClient(); mun.Enqueue(c); } } catch { } }) { IsBackground = true }.Start(); yield break; } catch (SocketException) { }
        var t = new TcpClient(); var e = t.BeginConnect(IPAddress.Loopback, port, null, null); float to = Time.realtimeSinceStartup + 4; while (!e.IsCompleted && Time.realtimeSinceStartup < to) yield return null; bool ok = false; try { if (e.IsCompleted) { t.EndConnect(e); ok = true; } } catch { } if (!ok || my != hoe) { t.Close(); Wae = "방에 못 들어감"; yield break; }
        var j = Itgi(t); j.id = 0; Sseo(j, Ssa(-1, 0, Annyeong, w => w.Write(Pan))); to = Time.realtimeSinceStartup + 5; while (Na < 0 && !j.dead && Time.realtimeSinceStartup < to) { Doligi(); yield return null; } if (Na < 0) { var w = Wae; Kkeunki(); Wae = w == "" ? "방에 못 들어감" : w; }
    }
    public static void Kkeunki() { hoe++; julBok = new Jul[0]; Array.Clear(got, 0, got.Length); try { gwi?.Stop(); } catch { } gwi = null; foreach (var j in jul) Datgi(j); jul.Clear(); while (ham.TryDequeue(out _)) { } while (mun.TryDequeue(out var c)) c.Close(); Saram.Clear(); Na = -1; }

    // 보내기. to가 -1이면 모두, 아니면 그 사람만
    public static void Bonae(byte jong, Action<BinaryWriter> sseugi = null, int to = -1)
    {
        if (!Itda || to == Na) return; var b = Ssa(Na, to, jong, sseugi); if (!Bang) { if (jul.Count > 0) Sseo(jul[0], b); return; } foreach (var j in jul) if (j.id > 0 && (to < 0 || j.id == to) && (jong != Mom || Gat(0, j.id))) Sseo(j, b);
    }

    // 매 장 한 번. 온 편지를 차례로 처리
    public static void Doligi()
    {
        while (mun.TryDequeue(out var c)) if (Bang) Itgi(c); else c.Close();
        for (int n = ham.Count; n > 0 && ham.TryDequeue(out var p); n--)
        {
            if (!jul.Contains(p.j)) continue; if (p.b == null) { Kkeunheo(p.j); continue; }
            var r = new BinaryReader(new MemoryStream(p.b)); int from = r.ReadSByte(), to = r.ReadSByte(); byte jong = r.ReadByte(); if (Bang) from = p.j.id;      // 남인 척 못 하게
            try
            {
                if (jong < 10) { Injeong(p.j, from, jong, r); continue; }
                if (from < 0) continue; if (Bang && to != 0 && !p.neom) { p.b[0] = (byte)(sbyte)from; foreach (var q in jul) if (q != p.j && q.id > 0 && (to < 0 || q.id == to)) Sseo(q, p.b); if (to > 0) continue; }
                if (Deutgi.TryGetValue(jong, out var f)) f(from, r);
            }
            catch (Exception e) { Debug.LogException(e); }
        }
    }
    static void Injeong(Jul j, int from, byte jong, BinaryReader r)
    {
        if (jong == Annyeong && Bang) { int pan = r.ReadInt32(), id = -1; for (int i = 1; i < Maks && id < 0; i++) if (!Saram.Contains(i)) id = i; if (pan != Pan || id < 0) { Sseo(j, Ssa(0, -1, Gan, w => { w.Write((byte)0); w.Write(pan != Pan ? "게임 판이 서로 다름" : "방이 꽉 참"); })); return; } j.id = id; Sseo(j, Ssa(0, id, Beonho, w => { w.Write((byte)id); w.Write((byte)Saram.Count); foreach (int q in Saram) w.Write((byte)q); })); foreach (var q in jul) if (q != j && q.id > 0) Sseo(q, Ssa(0, q.id, On, w => w.Write((byte)id))); Saram.Add(id); Wasseo?.Invoke(id); }
        else if (jong == Beonho && !Bang) { Na = r.ReadByte(); Saram.Add(0); for (int n = r.ReadByte(); n > 0; n--) Saram.Add(r.ReadByte()); }
        else if (jong == On && !Bang) { int id = r.ReadByte(); if (Saram.Add(id)) Wasseo?.Invoke(id); }
        else if (jong == Gan && !Bang) { int id = r.ReadByte(); if (id == 0) { Wae = r.ReadString(); Kkeunheo(j); } else if (Saram.Remove(id)) Gasseo?.Invoke(id); }
    }
    static void Kkeunheo(Jul j)
    {
        Datgi(j); jul.Remove(j); julBok = jul.ToArray(); if (!Bang) { bool was = Na >= 0; if (Wae == "") Wae = "방장이 나감"; Saram.Clear(); Na = -1; if (was) Kkeunkim?.Invoke(); return; }
        if (j.id > 0 && Saram.Remove(j.id)) { got[j.id] = 0; foreach (var q in jul) if (q.id > 0) Sseo(q, Ssa(0, q.id, Gan, w => w.Write((byte)j.id))); Gasseo?.Invoke(j.id); }
    }

    // ── 줄 하나 ── 앞 네 자리는 길이. 읽는 손, 쓰는 손을 따로 둬서 본줄기가 안 멈춤
    static Jul Itgi(TcpClient c)
    {
        c.NoDelay = true; var j = new Jul { c = c, s = c.GetStream() }; jul.Add(j); julBok = jul.ToArray();
        new Thread(() => { var h = new byte[4]; try { while (true) { Ilgi(j.s, h, 4); int n = BitConverter.ToInt32(h, 0); if (n < 3 || n > 1 << 20) break; var b = new byte[n]; Ilgi(j.s, b, n); bool neom = j.id > 0 && b[2] == Mom && b[1] == 255; if (neom) { b[0] = (byte)j.id; foreach (var q in julBok) if (q != j && q.id > 0 && Gat(j.id, q.id)) Sseo(q, b); if (!Gat(0, j.id)) continue; } ham.Enqueue(new Pyeonji { j = j, b = b, neom = neom }); } } catch { } j.dead = true; ham.Enqueue(new Pyeonji { j = j }); }) { IsBackground = true }.Start();
        new Thread(() => { try { foreach (var b in j.na.GetConsumingEnumerable()) { j.s.Write(BitConverter.GetBytes(b.Length), 0, 4); j.s.Write(b, 0, b.Length); } } catch { } try { j.c.Close(); } catch { } }) { IsBackground = true }.Start(); return j;
    }
    static void Ilgi(Stream s, byte[] b, int n) { for (int i = 0; i < n;) { int k = s.Read(b, i, n - i); if (k <= 0) throw new EndOfStreamException(); i += k; } }
    static void Sseo(Jul j, byte[] b) { if (j.dead || j.na.IsAddingCompleted) return; if (!j.na.TryAdd(b)) Datgi(j); }
    static void Datgi(Jul j) { j.dead = true; try { j.na.CompleteAdding(); } catch { } }      // 쌓인 것까지 다 쓰고 닫힘
    static byte[] Ssa(int from, int to, byte jong, Action<BinaryWriter> f) { var m = new MemoryStream(); var w = new BinaryWriter(m); w.Write((sbyte)from); w.Write((sbyte)to); w.Write(jong); f?.Invoke(w); w.Flush(); return m.ToArray(); }

    // ── 자주 쓰는 꼴 ──
    public static void Sseu(this BinaryWriter w, Vector3 v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); } public static Vector3 V3(this BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
    // 돌린 각도 하나를 네 자리로. 제일 큰 것 하나는 빼고 셋만 10비트씩
    public static void Sseu(this BinaryWriter w, Quaternion q) { int m = 0; float b = 0; for (int i = 0; i < 4; i++) if (Mathf.Abs(q[i]) > b) { b = Mathf.Abs(q[i]); m = i; } float s = q[m] < 0 ? -1 : 1; uint u = (uint)m; for (int i = 0; i < 4; i++) if (i != m) u = u << 10 | (uint)Mathf.Clamp(Mathf.RoundToInt((q[i] * s / 1.41422f + .5f) * 1023), 0, 1023); w.Write(u); }
    public static Quaternion Qt(this BinaryReader r) { uint u = r.ReadUInt32(); int m = (int)(u >> 30); var q = new Quaternion(); float s = 0; for (int i = 3; i >= 0; i--) if (i != m) { float v = ((u & 1023) / 1023f - .5f) * 1.41422f; u >>= 10; q[i] = v; s += v * v; } q[m] = Mathf.Sqrt(Mathf.Max(0, 1 - s)); return q.normalized; }
}
