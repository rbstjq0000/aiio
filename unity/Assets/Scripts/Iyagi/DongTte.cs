#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 동네에서 사람끼리 하는 떼 놀이. 장면을 안 바꾸고 있던 자리에서 바로 함. 한 사람이 외치면(장) 같은 장소에 있는 사람들이 끼고, 장이 시작을 누름
// 판 하나는 Han. 장 컴퓨터가 셈하고(TteJang) 바뀔 때마다 통째로 보냄. 나머지는 부탁만 함(낄래, 빠질래, 쳤다, 얼음, 땡)
// 편지: 53 판 통째로, 54 장한테 부탁
public partial class Iyagi
{
    public enum TteN { Chuk, Eol, Sul, Gyeong, Mu, Sum, Ieo, Oj, Uyu, Jiu, Gun }
    static readonly (TteN n, string i, int min, float sec, string[] ha)[] TtePyo =
    {
        (TteN.Chuk, "축구 한 판", 2, 150, new[] { "상대편 골대에 공을 넣자!", "더 많이 넣은 편이 승리!" }), (TteN.Sul, "술래잡기", 2, 90, new[] { "술래한테 안 잡히게 도망가자!", "끝날 때 술래만 아니면 승리!" }),
        (TteN.Eol, "얼음땡", 3, 120, new[] { "위험하면 얼음! 친구는 땡!", "술래는 모두 얼리면 승리!" }), (TteN.Gyeong, "경찰과 도둑", 3, 150, new[] { "도둑은 달아나고 경찰은 잡자!", "다 잡으면 경찰이 승리!" }), (TteN.Mu, "무궁화 꽃이 피었습니다", 2, 150, new[] { "술래가 안 볼 때 가서 끊자!", "튀어서 안 잡히면 승리!" }),
        (TteN.Sum, "숨바꼭질", 2, 180, new[] { "숨었다가 술래보다 먼저 집을 짚자!", "안 잡히고 집에 오면 승리!" }), (TteN.Ieo, "이어달리기", 2, 240, new[] { "한 바퀴 돌고 바통을 넘기자!", "마지막 사람이 먼저 들어오면 승리!" }),
        (TteN.Oj, "오징어", 2, 120, new[] { "공격은 허리를 건너고 머리까지 가자!", "수비는 금 밖으로 밀어내면 승리!" }),
        (TteN.Uyu, "우유 폭탄 돌리기", 2, 300, new[] { "상한 우유를 친구한테 떠넘기자!", "안 터지고 끝까지 남으면 승리!" }),
        (TteN.Jiu, "지우개 따먹기", 2, 300, new[] { "지우개 끝을 눌러서 친구 것에 올라타자!", "종 칠 때 제일 많으면 승리!" }),
        (TteN.Gun, "군대놀이", 2, (int)GunRule.Sec, new[] { "나뭇가지 총으로 상대편을 쏘자!", "30점을 먼저 따면 승리!" })
    };
    class Gi { public int id, sang, jeom; public byte cha, son; public int pyeon; public bool igim; public float ban; }      // sang 0 뛰는 중, 1 얼음, 2 감옥, 3 나감. pyeon은 술래·경찰·백군이 1. ban은 방금 바뀌어서 못 잡고 못 잡히는 초
    class Han
    {
        public string jangso = ""; public int jang, won, dan, don; public TteN n; public float t; public Vector3 at; public int[] jeom = new int[2]; public readonly List<Gi> g = new List<Gi>(); public bool naen; public float golT, bonaeT, hoT; public int gong, mu, beol = 255, beolS; public bool beolHa; public float muT, muS; public byte ga, gaD, gaN, gaC, kd = 255; public readonly byte[] dp = new byte[2]; public float gaT;      // ga부터는 편 나누기(DongPyeon.cs). kd는 깍두기 번호, 없으면 255
        public Gi Of(int id) => g.Find(q => q.id == id); public bool Kk(int id) => kd == id && dan > 0;      // 깍두기. 처음 편 가를 때 정하고 끝까지 그 편. 돈은 안 걸고 끼고, 잡히거나 죽어도 안 쳐줌
        public Gi Na => Of(NaB); public bool Jang => jang == NaB;
        public void Sseugi(BinaryWriter w) { w.Write(jangso); w.Write((byte)jang); w.Write(won); w.Write((byte)dan); w.Write(don); w.Write((byte)n); w.Write(t); w.Sseu(at); w.Write((byte)jeom[0]); w.Write((byte)jeom[1]); w.Write((byte)mu); w.Write(gong); w.Write(muT); w.Write(muS); w.Write(beolHa); w.Write(ga); w.Write(gaD); w.Write(gaN); w.Write(gaC); w.Write(kd); w.Write(dp[0]); w.Write(dp[1]); w.Write(gaT); w.Write((byte)beol); w.Write((byte)beolS); w.Write((byte)g.Count); foreach (var q in g) { w.Write((byte)q.id); w.Write((byte)q.sang); w.Write((byte)q.pyeon); w.Write((byte)q.jeom); w.Write(q.igim); w.Write(q.cha); w.Write((byte)Mathf.Clamp(q.ban * 50, 0, 255)); w.Write(gaD is 1 or 3 ? q.son : (byte)0); } }      /* 뭘 냈는지는 다 같이 펼 때만 알림 */
        public static Han Ilgi(BinaryReader r) { var h = new Han { jangso = r.ReadString(), jang = r.ReadByte(), won = Mathf.Clamp(r.ReadInt32(), 0, 1000), dan = r.ReadByte(), don = r.ReadInt32(), n = (TteN)Mathf.Min(r.ReadByte(), TtePyo.Length - 1), t = r.ReadSingle(), at = r.V3() }; h.jeom[0] = r.ReadByte(); h.jeom[1] = r.ReadByte(); h.mu = r.ReadByte(); h.gong = r.ReadInt32(); h.muT = r.ReadSingle(); h.muS = r.ReadSingle(); h.beolHa = r.ReadBoolean(); h.ga = r.ReadByte(); h.gaD = r.ReadByte(); h.gaN = r.ReadByte(); h.gaC = (byte)(r.ReadByte() & 1); h.kd = r.ReadByte(); h.dp[0] = r.ReadByte(); h.dp[1] = r.ReadByte(); h.gaT = r.ReadSingle(); h.beol = r.ReadByte(); h.beolS = r.ReadByte(); for (int n = r.ReadByte(); n > 0; n--) h.g.Add(new Gi { id = r.ReadByte(), sang = r.ReadByte(), pyeon = r.ReadByte(), jeom = r.ReadByte(), igim = r.ReadBoolean(), cha = r.ReadByte(), ban = r.ReadByte() / 50f, son = r.ReadByte() }); return h; }
    }
    static int NaB => Mathf.Max(0, Jeonseon.Na); static (TteN n, string i, int min, float sec, string[] ha) TteOf(TteN n) { foreach (var q in TtePyo) if (q.n == n) return q; return TtePyo[0]; }
    static readonly Dictionary<string, Han> hanDa = new Dictionary<string, Han>();      // 열쇠는 장소. 바깥 맵에서는 상가 쪽, 단지 쪽, 운동장이 따로라 세 판까지 같이 돌 수 있음
    Han han { get { if (hanDa.Count == 0) return null; Han a = null; string g = Guyeok; foreach (var h in hanDa.Values) { if (DnHap(h.jangso) != scene) continue; if (h.Na != null) return h; if (h.jangso == g) a = h; } return a; } }      // 내가 낀 판이 먼저, 아니면 내가 선 쪽 판
    bool TteHaneun => han is { dan: 1 or 2 } h && h.Na != null;      // 내가 낀 판이 도는 중
    static IEnumerable<TteN> TteJangso(string s) => s switch { "Un" => new[] { TteN.Chuk, TteN.Oj, TteN.Ieo, TteN.Eol, TteN.Sul, TteN.Gyeong, TteN.Mu, TteN.Uyu }, "Danji" => new[] { TteN.Gun, TteN.Eol, TteN.Sul, TteN.Sum, TteN.Gyeong, TteN.Mu, TteN.Uyu }, "Sangga" => new[] { TteN.Sul, TteN.Sum, TteN.Eol, TteN.Gyeong, TteN.Uyu }, "Gyo" => new[] { TteN.Jiu, TteN.Uyu }, _ => new TteN[0] };

    static void TteGeolgi()
    {
        Jeonseon.Deutgi[53] = (from, r) => { var h = Han.Ilgi(r); if (h.jang != from && !(hanDa.TryGetValue(h.jangso, out var w0) && w0.jang == from)) return; if (hanDa.TryGetValue(h.jangso, out var w) && w.Jang && w.dan != 9 && !(w.dan == 0 && from < NaB && h.dan != 9)) { TteAl(w); return; } TteBada(h); };      // 둘이 한꺼번에 모으기 시작했으면 번호 작은 쪽 것으로
        Jeonseon.Deutgi[54] = (from, r) => { var s = r.ReadString(); int op = r.ReadByte(), a = r.ReadByte(); if (hanDa.TryGetValue(s, out var h) && h.Jang) TteButak(h, from, op, a); };
        OjGeolgi(); JiuGeolgi(); GunGeolgi(); Jeonseon.Wasseo += id => { foreach (var h in hanDa.Values) if (h.Jang && h.dan < 3) TteAl(h, id); };
        Jeonseon.Gasseo += id => { foreach (var h in new List<Han>(hanDa.Values)) if (h.jang == id) { int j = TteDaeum(h, id); if (j < 0) { h.dan = 9; TteBada(h); continue; } h.jang = j; if (h.Jang) TteButak(h, id, 1, 0); } else if (h.Jang) TteButak(h, id, 1, 0); };
        Jeonseon.Kkeunkim += () => { foreach (var h in new List<Han>(hanDa.Values)) { if (h.naen && h.won > 0 && h.dan < 3) Purse.Money(h.won); h.naen = false; h.dan = 9; hanDa.Remove(h.jangso); if (one && one.scene == DnHap(h.jangso)) one.TteDallajim(h, h); } };      // 이때는 내 번호가 벌써 없어서 h.Na로는 못 찾음
    }
    // 모은 애가 놀다가 나가면 셈하는 일을 남은 애가 이어받음. 다들 같은 셈으로 번호가 제일 작은 애를 고름. 아직 모으는 중이었으면 그만둠
    static int TteDaeum(Han h, int ppae) { if (h.dan is not (1 or 2)) return -1; int j = -1; foreach (var q in h.g) if (q.id != ppae && (j < 0 || q.id < j)) j = q.id; return j; }
    static int TteMax(TteN n) => n == TteN.Jiu ? 4 : 8;
    static void TteAl(Han h, int to = -1) { h.bonaeT = 1; if (MulBo_) Jeonseon.Bonae(53, h.Sseugi, to); }
    void TteButak_(int op, int a = 0) { var h = han; if (h == null) return; if (h.Jang) { TteButak(h, NaB, op, a); return; } Jeonseon.Bonae(54, w => { w.Write(h.jangso); w.Write((byte)op); w.Write((byte)a); }, h.jang); }

    // 새 모습이 오면 앞 모습이랑 견줘서 달라진 데만 눈에 보이게 함
    static void TteBada(Han h)
    {
        hanDa.TryGetValue(h.jangso, out var was); if (h.dan == 9) hanDa.Remove(h.jangso); else hanDa[h.jangso] = h; if (was != null && !ReferenceEquals(was, h)) h.naen = was.naen; var na = h.Na; if (na == null && was != null && was.Na != null && h.naen && was.dan is 1 or 2) { }      // 중간에 나간 사람은 건 돈을 못 받음
        if (na != null && h.dan == 1 && !h.naen) { h.naen = true; if (h.won > 0 && !h.Kk(NaB)) Purse.Money(-Mathf.Min(h.won, Purse.Won)); } if (na != null && h.naen && h.dan is 3 or 9 && (was == null || ReferenceEquals(was, h) || was.dan != 3) && na != null && h.naen) { h.naen = false; int n = 0; foreach (var q in h.g) if (q.igim && !h.Kk(q.id)) n++; if (h.won > 0 && !h.Kk(NaB)) Purse.Money(h.dan == 9 || n == 0 ? h.won : na.igim ? h.don / n : 0); }
        if (one && one.scene == DnHap(h.jangso)) one.TteDallajim(was, h);
    }
    // 장이 제 판을 고친 다음. 앞 모습은 tteAp에 떠 둔 것
    void TteKkeut_(Han h, Han ap) { TteAl(h); hanDa[h.jangso] = ap; TteBada(h); if (h.dan == 9) hanDa.Remove(h.jangso); }
    static Han Tteugi(Han h) { var m = new MemoryStream(); h.Sseugi(new BinaryWriter(m)); m.Position = 0; var o = Han.Ilgi(new BinaryReader(m)); o.naen = h.naen; return o; }
    static void TteBakkum(Han h, System.Action f) { var ap = Tteugi(h); f(); if (h.n == TteN.Mu && bot) Note($"무궁화 {h.dan} {h.mu} t {h.t:0} 잡힘 {SonjaL(h).Count} 이김 {string.Join("", h.g.ConvertAll(q => q.igim ? q.pyeon == 1 ? "술" : "o" : "x"))}"); if (one) one.TteKkeut_(h, ap); }

    // ── 장이 받는 부탁 ── 0 낄래, 1 빠질래, 2 쳤다(a), 3 얼음, 4 땡(a), 5 구하기, 6 시작, 7 움직였다고 짚음(a), 8 술래 등 침, 9 무궁화 외치기 시작(a는 빠르기), 10 뒤돌아봄
    static void TteButak(Han h, int from, int op, int a)
    {
        var g = h.Of(from); if (op == 0) { if (h.dan == 0 && h.ga == 0 && g == null && h.g.Count < TteMax(h.n)) TteBakkum(h, () => h.g.Add(new Gi { id = from })); return; } if (g == null) return;
        if (op == 1) { TteBakkum(h, () => { if (from == h.jang && h.dan < 3) { int j = TteDaeum(h, from); if (j < 0) { h.dan = 9; return; } h.jang = j; } h.g.Remove(g); if (h.dan is 1 or 2) { if (h.g.Count < TteOf(h.n).min) TtePan(h, q => true); else if (h.n is TteN.Ieo or TteN.Oj or TteN.Gun or TteN.Chuk) { if (h.kd == from) h.kd = 255; for (int w = 0; w < 2; w++) if (h.won == 0 && !h.g.Exists(q => q.pyeon == w && !h.Kk(q.id)) && h.Of(h.kd) is { } kk) { kk.pyeon = w; h.kd = 255; }      /* 한편이 비면 깍두기가 그 자리로 */
                if (!h.g.Exists(q => q.pyeon == 0) || !h.g.Exists(q => q.pyeon == 1)) TtePan(h, q => true); } else if (h.n is not (TteN.Uyu or TteN.Jiu) && !h.g.Exists(q => q.pyeon == 1)) { var l = h.g.FindAll(q => q.sang == 0); if (l.Count == 0) l = h.g; var x = l[Random.Range(0, l.Count)]; x.pyeon = 1; x.sang = 0; }
                if (h.dan == 2) { if (h.n == TteN.Oj) { if (!PySal(h, 0)) OjPan_(h, 1); else if (!PySal(h, 1)) OjPan_(h, 0); } else if (h.n == TteN.Sum) one?.SumDa(h); else TteDa(h); } } }); return; }      // 나간 사람 때문에 벌써 끝난 판이면 바로 끝냄
        if (op == 6) { if (h.dan == 0 && from == h.jang) { if (h.g.RemoveAll(q => q.id != h.jang && !(nam.TryGetValue(q.id, out var n_) && n_.jangso == DnHap(h.jangso))) > 0) TteAl(h); if (h.g.Count >= TteOf(h.n).min) TteBakkum(h, () => TteSijak(h)); } return; }      /* 끼고 나서 딴 데로 간 사람은 뺌 */
        if (op is > 18 and < 22) { PyButak(h, g, op, a); return; } if (h.dan != 2 || h.n == TteN.Gun) return; var b = h.Of(a); if (h.n == TteN.Uyu) { UyuButak(h, g, b, op); return; } if (h.n == TteN.Oj) { if (op == 18) ojJuin[a] = from; else if (one) one.OjButak(h, g, op); return; } if (h.n is TteN.Sum or TteN.Ieo) { if (one) one.TteButak2(h, g, b, op); return; }
        if (op == 2 && h.n == TteN.Mu) { if (h.mu == 3 && b != null && g.pyeon == 1 && b.pyeon == 0 && b.sang == 0) TteBakkum(h, () => TtePan(h, q => q != b)); return; } if (op == 2 && b != null && g.pyeon == 1 && b.pyeon == 0 && b.sang == 0 && g.ban <= 0 && b.ban <= 0) TteBakkum(h, () => { if (h.n == TteN.Gyeong) { b.cha = SonjaCha(h); b.sang = 2; g.jeom++; } else { g.pyeon = 0; g.ban = 1.5f; b.pyeon = 1; b.ban = 1.6f; } TteDa(h); });
        else if (op == 3 && h.n == TteN.Eol && g.pyeon == 0 && g.sang == 0 && g.ban <= 0) TteBakkum(h, () => { g.sang = 1; TteDa(h); }); else if (op == 4 && h.n == TteN.Eol && b != null && g.pyeon == 0 && g.sang == 0 && b.sang == 1) TteBakkum(h, () => { b.sang = 0; b.ban = .8f; g.jeom++; });
        else if (op == 5 && h.n == TteN.Gyeong && g.pyeon == 0 && g.sang == 0 && h.g.Exists(q => q.sang == 2)) TteBakkum(h, () => { foreach (var q in h.g) if (q.sang == 2) { q.sang = 0; q.ban = 1.2f; } g.jeom++; });
        else if (h.n == TteN.Mu) { if (op == 7 && g.pyeon == 1 && h.mu == 2 && b != null && b.sang == 0) TteBakkum(h, () => { b.cha = SonjaCha(h); b.sang = 2; g.jeom++; TteDa(h); }); else if (op == 8 && g.pyeon == 0 && g.sang == 0 && h.mu != 3) TteBakkum(h, () => { var l = SonjaL(h); for (int i = a; i < l.Count; i++) l[i].sang = 0; h.mu = 3; h.muT = 0; }); else if (op == 9 && g.pyeon == 1 && h.mu is not (1 or 3)) TteBakkum(h, () => { h.mu = 1; h.muT = 0; h.muS = Mathf.Lerp(3.6f, 1.15f, a / 100f); }); else if (op == 10 && g.pyeon == 1 && h.mu == 1) TteBakkum(h, () => { h.mu = 2; h.muT = 0; }); }
    }
    static void TteSijak(Han h, bool nanum = false)      // nanum이면 편은 벌써 나뉨
    {
        if (h.n == TteN.Mu) h.at = MuAt(h.at); if (h.n == TteN.Chuk) h.gong = one ? one.ChGongGoreum() : 0; h.dan = 1; h.t = h.n is TteN.Chuk or TteN.Mu or TteN.Ieo or TteN.Oj or TteN.Gun ? 3.2f : h.n == TteN.Sum ? tteSec > 0 ? 8 : 20 : h.n == TteN.Uyu ? 4 : h.n == TteN.Jiu ? 3.4f : 5.5f; h.jeom[0] = h.jeom[1] = 0; h.mu = h.n == TteN.Uyu ? UyuNo : 0; foreach (var q in h.g) { q.sang = q.jeom = 0; q.igim = false; q.ban = 0; } var l = h.g.FindAll(q => q.id != h.kd); if (h.n == TteN.Chuk && !nanum && h.kd == 255 && l.Count > 2 && l.Count % 2 == 1) { int k = Random.Range(0, l.Count); h.kd = (byte)l[k].id; l.RemoveAt(k); }      /* 축구를 아무렇게나 나눌 때 홀수면 하나는 깍두기 */ for (int i = l.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (l[i], l[j]) = (l[j], l[i]); } int n = l.Count, sul = h.n switch { TteN.Chuk or TteN.Ieo or TteN.Oj or TteN.Gun => n / 2, TteN.Sum => 1, TteN.Gyeong => Mathf.Max(1, (n + 1) / 3), TteN.Mu => 1, TteN.Uyu or TteN.Jiu => 0, _ => n >= 7 ? 2 : 1 }; if (!nanum) { for (int i = 0; i < n; i++) l[i].pyeon = i < sul ? 1 : 0; if (h.Of(h.kd) is { } kk) kk.pyeon = PyJeok(h); } h.don = h.won * (h.g.Count - (h.Of(h.kd) != null ? 1 : 0)); if (h.n == TteN.Ieo) IeoJun(h); if (h.n == TteN.Jiu) { h.mu = n; for (int i = 0; i < n; i++) l[i].jeom = i; }
    }
    static void TteDa(Han h) { var d = h.g.FindAll(q => q.pyeon == 0); if (d.Count > 1 && h.Of(h.kd) is { } kk) d.Remove(kk); if (h.n is TteN.Eol or TteN.Gyeong or TteN.Mu && d.Count > 0 && d.TrueForAll(q => q.sang != 0)) TtePan(h, q => q.pyeon == 1); }
    static void TtePan(Han h, System.Func<Gi, bool> igim) { h.dan = 3; h.t = 5.5f; foreach (var q in h.g) q.igim = igim(q); h.beol = h.beolHa ? BeolGoreugi(h) : 255; h.beolS = Random.Range(0, 256); if (h.beol < 255) h.t = 12.6f; if (h.n == TteN.Jiu) h.t += 5.5f; }
    static void TteJang(Han h, float dt)
    {
        foreach (var q in h.g) q.ban = Mathf.Max(0, q.ban - dt); if (h.dan == 0) { if (h.ga > 0) PyJang(h, dt); if ((h.bonaeT -= dt) <= 0) TteAl(h); return; } h.t -= dt; h.muT += dt;
        if (h.dan == 1 && h.t <= 0) TteBakkum(h, () => { h.dan = 2; h.muT = 0; h.t = tteSec > 0 ? tteSec : TteOf(h.n).sec; }); else if (h.dan == 2 && h.t <= 0 && !(h.n == TteN.Mu && h.mu == 3)) TteBakkum(h, () => { if (h.n == TteN.Chuk) { int a = h.jeom[0], b = h.jeom[1]; TtePan(h, q => a == b || h.Kk(q.id) || q.pyeon == (b > a ? 1 : 0)); } else if (h.n == TteN.Gun) { int a = h.jeom[0], b = h.jeom[1]; TtePan(h, q => a == b || q.pyeon == (b > a ? 1 : 0)); } else if (h.n == TteN.Oj) OjPan_(h, 1); else if (h.n == TteN.Uyu) TtePan(h, q => q.sang == 0); else if (h.n == TteN.Mu) TtePan(h, q => q.pyeon == 1); else if (h.n == TteN.Sum) SumPan_(h); else if (h.n == TteN.Ieo) TtePan(h, q => q.pyeon == (ieoS[1] > ieoS[0] ? 1 : 0)); else TtePan(h, q => q.pyeon == 0); });
        else if (h.dan == 3 && h.t <= 0) TteBakkum(h, () => h.dan = 9); else { if (h.n == TteN.Uyu && h.dan == 2) UyuJang(h); if (h.n == TteN.Jiu) { JiuHaru(h, dt); if (h.dan != 2) return; } if (h.n == TteN.Mu && h.dan == 2 && h.mu == 1 && h.muT > h.muS) TteBakkum(h, () => { h.mu = 2; h.muT = 0; }); else if (h.n == TteN.Mu && h.dan == 2 && h.mu == 3) { if (h.muT > MuTwi) TteBakkum(h, () => TtePan(h, q => q.pyeon == 0)); } else if (h.n == TteN.Mu && h.dan == 2 && h.mu != 1 && h.muT > 7) TteBakkum(h, () => { h.mu = 1; h.muT = 0; h.muS = 2.7f; });      /* 술래가 안 외치고 버티면 저절로 외침 */ if ((h.bonaeT -= dt) <= 0) TteAl(h); }
    }

    // ── 눈에 보이는 것 ──
    readonly Dictionary<int, Eoleum> tteEol = new Dictionary<int, Eoleum>(); TtePan1 ttePan; bool tteMeom; float tteKk; Transform tteWon;
    void TteDallajim(Han a, Han b)
    {
        if (!me) return; var na = b.Na; bool nado = na != null || a?.Na != null; int ad = a?.dan ?? 0; if (!nado && han is { } hn && hn.jangso != b.jangso) { TteMeolli(a, b); return; }
        if (b.dan == 1 && ad == 0 && na != null) { StartCoroutine(TteJunbi(b)); } if (b.dan == 2 && ad == 1 && na != null) { Sfx.Play(boy.ear, Undong.Whistle, .5f); ttePan?.Keuge("시작!"); }
        if (ad == 2 && b.dan is 2 or 3) foreach (var q in b.g)
            {
                var p = a.Of(q.id); var x = NamB(q.id); if (p == null || !x) continue;
                if (b.n == TteN.Eol && p.sang == 0 && q.sang == 1) TteEol(q.id, x, true); if (b.n == TteN.Eol && p.sang == 1 && q.sang == 0) TteEol(q.id, x, false); if (p.sang == 0 && q.sang == 2 || b.n == TteN.Sum && p.sang == 1 && q.sang == 2) { Sfx.Play(x.ear, "chak", .5f, .9f); if (x == me && b.n != TteN.Oj) StartCoroutine(TteGamok(b)); } if (p.sang == 2 && q.sang == 0 && x == me) { DnMalhae(me, Malssi.Get("나", "풀려남", "Dongne"), 3); }
                if (b.n is TteN.Sul or TteN.Eol && p.pyeon == 0 && q.pyeon == 1) { Sfx.Play(x.ear, "chak", .55f, 1); if (x == me) StartCoroutine(TteMeong(1.3f, false)); }
            }
        if (b.n == TteN.Oj) OjDallajim(a, b); if (b.n == TteN.Uyu) UyuDallajim(a, b); if (b.n == TteN.Gun) GunDallajim(a, b); if (b.n == TteN.Jiu) JiuDallajim(a, b); if (b.n is TteN.Sum or TteN.Ieo) Dallajim2(a, b, na);
        if (b.n == TteN.Chuk && a != null && b.dan == 2 && (a.jeom[0] != b.jeom[0] || a.jeom[1] != b.jeom[1])) { ttePan?.Jeom(a.jeom[0] != b.jeom[0] ? 0 : 1); Sfx.Play(boy.ear, Undong.Whistle, .4f); } if (b.n == TteN.Mu && a != null && b.dan == 2 && a.mu != b.mu && nado) { if (b.mu == 1) StartCoroutine(TteMuMal(b)); else if (b.mu == 3) { Sfx.Play(boy.ear, Sfx.Ham("애들" + Random.Range(0, 2)), .7f); if (na is { sang: 0 }) ttePan?.Keuge(na.pyeon == 1 ? "잡아!" : "튀어!"); } else { Sfx.Play(boy.ear, "tak", .5f, 1); muJari.Clear(); foreach (var q in b.g) { var x = NamB(q.id); if (x) muJari[q.id] = x.transform.position; } StartCoroutine(After(.35f, () => { if (han is { n: TteN.Mu, mu: 2 } h_ && h_.muT < .6f) foreach (var q in h_.g) { var x = NamB(q.id); if (x) muJari[q.id] = x.transform.position; } })); } }      // 남의 몸은 조금 늦게 따라와서, 막 멈춘 사람이 안 억울하게 자리를 다시 적음
       
        if (b.dan == 3 && b.n == TteN.Oj && ojOn) { if (ojM && ojM.on) ojM.Off(); if (me.cc) me.cc.enabled = true; ojOn = false; } if (b.dan == 3 && ad is 1 or 2) { foreach (var e in tteEol.Values) if (e) e.Clear(); if (na != null) { Sfx.Play(boy.ear, Undong.Whistle, .5f); StartCoroutine(TteKkeut(b, na, Real.Now)); } } if (b.dan == 9) { TteChiwo(); } TteTti(b);
    }
    // 내가 안 낀 저쪽 판. 얼음에 갇히고 풀리는 것만 보임
    void TteMeolli(Han a, Han b) { if (a != null && b.n == TteN.Eol && b.dan == 2) foreach (var q in b.g) { var p = a.Of(q.id); var x = NamB(q.id); if (p != null && x && p.sang != q.sang && (p.sang == 1 || q.sang == 1)) TteEol(q.id, x, q.sang == 1); } if (b.dan >= 3) foreach (var q in b.g) if (tteEol.TryGetValue(q.id, out var e)) { if (e) { e.Clear(); Destroy(e.gameObject); } tteEol.Remove(q.id); } }
    void TteChiwo() { if (uyuBadak) Destroy(uyuBadak.gameObject); foreach (var e in tteEol.Values) if (e) { e.Clear(); Destroy(e.gameObject); } tteEol.Clear(); if (ttePan) Destroy(ttePan.gameObject); ttePan = null; Chiwo2(); OjChiwo(); GunChiwo(); if (tteMeom) { tteMeom = false; boy.walk.busy = false; dnGo = false; if (me) { if (me.act) me.act.Off(); me.Face(0); } }      /* 얼거나 잡힌 채로 판이 없어져도 풀림 */ if (tteWon) Destroy(tteWon.gameObject); tteWon = null; }
    void TteEol(int id, Baeu x, bool on)
    {
        if (!tteEol.TryGetValue(id, out var e) || !e) tteEol[id] = e = Eoleum.Make(x.transform); if (on) { e.Freeze(); Sfx.Play(x.ear, Eoleum.Froze, .7f); if (x == me) StartCoroutine(TteEolmyeon()); } else { var n = TteGakka(x, 9); e.Crack(n ? n.transform.position + Vector3.up : x.transform.position + Vector3.forward, null); Sfx.Play(x.ear, Eoleum.Split, .7f); StartCoroutine(After(Eoleum.Hold, () => { if (x) Sfx.Play(x.ear, Eoleum.Broke, .6f); })); }
    }
    Baeu TteGakka(Baeu x, float r) { Baeu q = null; foreach (var b in TteDa_()) if (b.b != x) { float d = Ground(b.b.transform.position - x.transform.position).magnitude; if (d < r) { r = d; q = b.b; } } return q; }
    IEnumerable<(Gi g, Baeu b)> TteDa_() { var h = han; if (h == null) yield break; foreach (var q in h.g) { var b = NamB(q.id); if (q.id == NaB) b = me; if (b) yield return (q, b); } }
    // 청군 백군 머리띠. 운동회 몸에는 달려 있음
    void TteTti(Han h) { foreach (var q in new List<Baeu>(All)) { if (!q || !q.head) continue; if (h != null && h.dan is 1 && h.n is (TteN.Chuk or TteN.Ieo or TteN.Oj) && h.Of(q == me ? NaB : NamId(q)) != null && !q.head.Find("머리띠") && Resources.Load<Mesh>("Tti/" + Moseup.Ireum_(q.gameObject)) is { } tm) { var tg = new GameObject("머리띠"); tg.transform.SetParent(q.head, false); tg.AddComponent<MeshFilter>().sharedMesh = tm; tg.AddComponent<MeshRenderer>().sharedMaterial = Cm(Color.white, .1f); } foreach (Transform t in q.head) if (t.name == "머리띠") { int id = q == me ? NaB : NamId(q); var g = h != null && h.dan is > 0 and < 9 && h.n is (TteN.Chuk or TteN.Ieo or TteN.Oj) ? h.Of(id) : null; t.gameObject.SetActive(g != null); if (g != null) { int tim = h.n == TteN.Oj ? g.pyeon ^ (h.mu & 1) : g.pyeon; var r = t.GetComponent<Renderer>(); if (r.sharedMaterial && r.sharedMaterial.name.StartsWith("Tti")) r.sharedMaterial = Cm(Color.white, .1f);      /* 주인공 것은 원래 파랗게 칠한 그림이라 백군이 돼도 파랬음 */ r.material.SetColor("_BaseColor", tim == 0 ? new Color(.16f, .34f, .86f) : new Color(.96f, .96f, .93f)); r.material.SetColor("_Color", tim == 0 ? new Color(.16f, .34f, .86f) : new Color(.96f, .96f, .93f)); } } } }

    public Talk boyTalk => boy.talk; public string TteSu(object o) => o is Han { n: TteN.Sum, dan: 1 } s ? Mathf.CeilToInt(s.t).ToString() : UyuSu((Han)o);
    public (bool, float, int, int, int, string, string) TteBogo(object o) { var h = (Han)o; var na = h.Na; string k = null; if (h.dan == 3) { int a = h.jeom[0], b = h.jeom[1]; k = h.n == TteN.Chuk ? a == b ? "비김" : a > b ? "청군 승" : "백군 승" : h.n == TteN.Gun ? a == b ? "비김" : a > b ? "파랑 승" : "빨강 승" : h.won <= 0 || na == null || h.Kk(na.id) ? "" : h.g.TrueForAll(q => q.igim) ? "비김" : na.igim ? "+" + (h.don / Mathf.Max(1, h.g.FindAll(q => q.igim && !h.Kk(q.id)).Count)).ToString("N0") + "원" : "-" + h.won + "원"; } string y = h.n switch { TteN.Chuk or TteN.Gun => null, TteN.Ieo => null, TteN.Oj => na == null ? "" : na.sang == 2 ? "죽음" : na.pyeon == 0 ? "공격" : "수비", TteN.Sum => na == null ? "" : na.pyeon == 1 ? "술래" : na.sang == 1 ? "들킴" : na.sang == 2 ? "잡힘" : na.sang == 4 ? "야도" : "", TteN.Gyeong => na == null ? "" : na.pyeon == 1 ? "경찰" : na.sang == 2 ? "감옥" : "도둑", TteN.Jiu => "", TteN.Uyu => na == null ? "" : na.sang == 3 ? "터짐" : h.mu == NaB ? "우유" : "", _ => na is { pyeon: 1 } ? "술래" : "" }; bool ie = h.n == TteN.Ieo; if (ie && h.dan == 3 && na != null) k = h.g.TrueForAll(q => q.igim) ? "비김" : h.g.Exists(q => q.igim && q.pyeon == 0) ? "청군 승" : "백군 승"; return (h.n is TteN.Chuk or TteN.Oj or TteN.Gun || ie, h.t, h.jeom[0] + (ie ? 1 : 0), h.jeom[1] + (ie ? 1 : 0), h.dan, k, y); }

    // ── 모으기 ──
    IEnumerator TteModugi(Jari j)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); string gu = GuAt(scene, j.at); var l = new List<TteN>(TteJangso(gu)); var s = l.ConvertAll(q => TteOf(q) is var o && !bot && nam.Count + 1 < o.min ? $"{o.i} ({o.min}명부터)" : TteOf(q).i); s.Add("그만"); int pk = 0, pw = 0; bool pb = tteBeol > 0; if (!bot && j.tn >= 0) { l.Clear(); l.Add((TteN)j.tn); } if (bot) { pk = Mathf.Max(0, s.IndexOf(dongW.Replace("_", " "))); pw = tteDon; } else { if (l.Count > 1) { yield return Gol(s.ToArray()); pk = ui.picked; } if (pk >= 0 && pk < l.Count) { int[] dn = { 0, 0, 100, 300, 500 }; yield return Gol("진 사람 등 두드리기", "안 걸고 하기", "100원씩", "300원씩", "500원씩", "그만"); pw = ui.picked < 0 || ui.picked > 4 ? -1 : dn[ui.picked]; pb = ui.picked == 0; } }
        if (pk < 0 || pk >= l.Count || pw < 0 || Purse.Won < pw || han is { Na: not null } || hanDa.ContainsKey(gu)) { Free(); dnGo = false; yield break; }
        var h = new Han { jangso = gu, jang = NaB, n = l[pk], won = pw, at = j.at, beolHa = pb }; h.g.Add(new Gi { id = NaB }); hanDa[gu] = h; TteAl(h); me.Turn(boy.cam.yaw + 108); yield return new WaitForSeconds(.15f); DnMalhae(me, Malssi.Neo(Malssi.Get("나", "붙어라", "Dongne"), TteOf(h.n).i), 3); var m = new Moim { dae = me, na = true }; yield return DnEomjiNaem(me, m, 0); float mal = 0;
        while (dong && han == h && h.dan == 0) { DnDanda(m); bool doe = h.g.Count >= TteOf(h.n).min; if (doe) DnKeys("E", "시작", "F", "그만"); else DnKeys("F", "그만"); if (doe && Pad.Use || bot && h.g.Count >= Mathf.Max(2, tteBotN)) { if (PyN(h.n)) { Momjit.Eomji_(me, 0, 0); DnKeys(); yield return PyGoreugi(h, (g, k) => { if (g < 0 || h.dan != 0) return; if (h.g.RemoveAll(q => q.id != NaB && !(nam.TryGetValue(q.id, out var n_) && n_.jangso == DnHap(h.jangso))) > 0) TteAl(h); if (h.g.Count >= TteOf(h.n).min) PySijak(h, g, h.g.Count > 2 && h.Of(k) != null ? k : -1); }); if (h.dan != 0 || h.ga > 0) break; yield return null; continue; } TteButak(h, NaB, 6, 0); if (h.dan != 0) break; } if (Pad.Jit) { TteButak(h, NaB, 1, 0); break; } if ((mal += Time.deltaTime) > 13) { mal = 0; DnMalhae(me, Malssi.Neo(Malssi.Get("나", "붙어라", "Dongne"), TteOf(h.n).i), 3); } yield return null; }
        Momjit.Eomji_(me, 0, 0); if (h.dan == 0 && h.ga > 0 && han == h) yield break;      /* 편 나누기(PyHagi)가 이어서 함 */ Son1(me, 0, Rest_(me, 0), 0); DnKeys(); if (h.dan != 1) { Free(); dnGo = false; }
    }
    // 시험: tteNagaN번 창이 시작하고 tteNaga초 뒤에 혼자 빠짐. tteKkeo면 아예 꺼 버림
    public static float tteNaga; public static int tteNagaN, tteKkeo, tteJangN; float tteNagaT; void TteNagaSi(Han h) { if (tteNaga <= 0 || h.dan != 2 || NaB != tteNagaN || (tteNagaT += Time.deltaTime) < tteNaga) return; tteNaga = 0; Note($"빠짐 {h.n} 장 {h.jang}"); if (tteKkeo > 0) { Jeonseon.Kkeunki(); return; } TteButak_(1); }
    public static float tteSec; public static int tteBotN = 2, tteAnN = -1, tteDon;      /* tteAnN번 창은 안 끼고 구경 */      // 시험에서 몇이 모이면 시작할지
    // 남이 모으는 데. 뭘 눌렀으면 true
    bool TteMoE(Vector3 p)
    {
        var h = han; if (h == null || h.dan != 0 || h.Jang) return false; var b = NamB(h.jang); if (!b) return false; bool kkin = h.Na != null; var at = b.transform.position; string w = TteOf(h.n).i + (h.won > 0 ? $" {h.won}원" : h.beolHa ? " 등 두드리기" : "") + $" {h.g.Count}명" + (h.g.Count < TteOf(h.n).min ? $" ({TteOf(h.n).min}명부터)" : ""); if (h.ga > 0) return false; boy.talk.Pyo(at + Vector3.up * 1.85f, w); if (Ground(at - p).magnitude > 2.4f) return false;
        dnWi = true; boy.talk.Mark(at + Vector3.up * 1.62f, "E", kkin ? "빠지기" : TteOf(h.n).i + " 끼기"); if (kkin) { if (Pad.Use) { TteButak_(1); Sfx.Play(boy.ear, "tok", .3f, .9f); return true; } return false; } if (Pad.Use || bot && NaB != tteAnN) { if (Purse.Won < h.won) { Sfx.Play(boy.ear, "tok", .4f, .8f); return true; } TteButak_(0); Sfx.Play(boy.ear, "tok", .3f, 1.2f); DnMalhae(me, Malssi.Get("나", "붙음", "Dongne")); return true; } return false;
    }

    // ── 시작 ── 편 자리로 가고 하는 법 두 줄, 셋 둘 하나
    IEnumerator TteJunbi(Han h)
    {
        sumNagat = false; sumCha = 20; if (namDae >= 0 && !geolKkeut) { Jeonseon.Bonae(45, null, namDae); geolKkeut = true; } if (Meok.one && Meok.one.Busy) Meok.one.Stop(); for (float w = 0; boy && (boy.jigeum || ui.Goreuneun || dnGo && !h.Jang) && w < 4; w += Time.deltaTime) { Pad.geuman = boy.jigeum && (int)(w * 6) % 2 == 0; if (ui.Goreuneun) ui.Dadda(); if (w > 1.8f && donNae != null) donJim = true; yield return null; } dnGo = true; Pad.geuman = false; if (!boy || h.dan == 9) { dnGo = false; yield break; } yield return null;      // 만지던 기계나 열어 둔 창은 닫고 옴
        if (Jikjeop) DnBom(false); ChNoa(); dnGo = true; Lock(); DnKeys(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); if (ttePan) Destroy(ttePan.gameObject); if (h.n == TteN.Jiu) { ttePan = null; yield return JiuHagi(h); yield break; } ttePan = TtePan1.Yeolgi(this); var na = h.Na; int i = 0; foreach (var q in h.g) { if (q == na) break; if (q.pyeon == na.pyeon) i++; } tteKk = 0;
        if (h.n is TteN.Chuk or TteN.Mu or TteN.Ieo or TteN.Oj or TteN.Gun) { yield return Fade(true, .2f); if (!me) yield break; if (h.n == TteN.Gun) GunSeum(h, na); else if (h.n == TteN.Oj) { OjSeum(h, na); ttePan.Yeokhal(na.pyeon == 0 ? "공격" : "수비", na.pyeon); } else if (h.n == TteN.Ieo) { IeoSeum(h, na); ttePan.Yeokhal(na.pyeon == 0 ? "청군" : "백군", na.pyeon); } else if (h.n == TteN.Chuk) { float s = na.pyeon == 0 ? -1 : 1; me.Put(new Vector3(UnGeot.Ja.x + s * (3 + i % 2 * 3), Here_, UnGeot.Ja.z + (i % 2 == 0 ? 1 : -1) * (.8f + i / 2 * 2.2f)), -s * 90); ttePan.Yeokhal(h.Kk(NaB) ? "깍두기" : na.pyeon == 0 ? "청군" : "백군", na.pyeon); if (h.Jang) ChGaun(); } else { var f = MuF(h); me.Put(Gil.Near(na.pyeon == 1 ? h.at : h.at + f * (MuGil_(h.at, f) - .5f) + Vector3.Cross(Vector3.up, f) * ((i + 1) / 2 * (i % 2 == 0 ? 1 : -1) * .9f)), Yaw_(-f)); ttePan.Yeokhal(na.pyeon == 1 ? "술래" : "", na.pyeon); } eye.Free(me.transform.eulerAngles.y); boy.cam.Jump(); yield return Fade(false, .25f); eye.Free(me.transform.eulerAngles.y); }
        else ttePan.Yeokhal(h.n == TteN.Gyeong ? na.pyeon == 1 ? "경찰" : "도둑" : na.pyeon == 1 ? "술래" : "", na.pyeon); if (!bot && PlayerPrefs.GetInt("떼배움" + h.n, 0) == 0) { PlayerPrefs.SetInt("떼배움" + h.n, 1); ttePan.Ha(TteOf(h.n).ha); }
        if (h.Kk(NaB)) StartCoroutine(After(1, () => { if (me) DnMalhae(me, Malssi.Get("나", "깍두기", "Dongne"), 3); }));
        bool gada = h.n is TteN.Chuk or TteN.Mu or TteN.Ieo or TteN.Oj or TteN.Gun || na.pyeon == 1; if (!gada) { Free(); dnGo = false; yield break; }      // 도망갈 사람은 바로 뜀
        if (h.n is not (TteN.Chuk or TteN.Mu or TteN.Ieo or TteN.Oj or TteN.Gun)) { me.act.Go(Nungari, 4); } if (h.n == TteN.Sum) ttePan?.Nun(true);      // 술래는 눈 가리고 셈
        int was = 9; while (dong && han != null && han.dan == 1) { int c = Mathf.CeilToInt(han.t); if (c != was && c > 5 && h.n == TteN.Sum) { was = c; ttePan?.Keuge(c.ToString()); Sfx.Play(boy.ear, "tok", .25f, .9f); } if (c != was && c is > 0 and < 6) { was = c; if (c <= 3 || !(h.n is TteN.Chuk or TteN.Mu or TteN.Ieo or TteN.Oj or TteN.Gun)) { ttePan?.Keuge(new[] { "", "하나", "둘", "셋", "넷", "다섯" }[c]); Sfx.Play(boy.ear, "tok", .35f, .9f); } } han.t -= han.Jang ? 0 : Time.deltaTime; yield return null; } ttePan?.Nun(false); me.act.Off(); Free(); dnGo = false;
    }
    static readonly Acting.Pose Nungari = new Acting.Pose().Hip(0, -.03f, -.02f, 8, 0).Back(10, 0, 0, 12, 0, 0).Head(14).Hand(.050f, .93f, .20f, -.050f, .93f, .20f).Elbow(.9f, .9f);

    // ── 끝 ──
    IEnumerator TteKkeut(Han h, Gi na, float t0)
    {
        while (dnGo && !tteMeom) yield return null; tteMeom = false; dnGo = true; if (bot) TteBotMeom(); SonjaNoki(); boy.walk.busy = true; if (Jikjeop) DnBom(false); boy.walk.busy = true; me.folk.speed = 0; ttePan?.Kkeut(h, na); int n = 0; foreach (var q in h.g) if (q.igim) n++; bool bi = n == h.g.Count; if (!bi && h.Of(h.kd) is { igim: true }) n = Mathf.Max(1, n - 1); if (h.Kk(NaB)) { DnGam(me, 0, (int)Gm.Baksu); DnMalhae(me, Malssi.Get("나", "깍두기끝", "Dongne"), 3); yield return new WaitForSeconds(h.beol < 255 ? 2.1f : 3); } else if (!bi && na.igim) { haruIgim++; StartCoroutine(Hwanho(h.beol < 255 ? 1.9f : 2.8f)); DnMalhae(me, Malssi.Get("나", "떼이김", "Dongne"), 3); if (h.won > 0) { Sfx.Play(boy.ear, "coin", .6f); GaepDwae(h.don / n - h.won); } yield return new WaitForSeconds(h.beol < 255 ? 2.1f : 3); } else if (!bi) { gamKang = true; DnGam(me, 0, 7); yield return new WaitForSeconds(h.beol < 255 ? 1.7f : 3.4f); gamKang = false; if (gamDa.TryGetValue(me, out var g_)) g_.kkeun = true; yield return new WaitForSeconds(.35f); } else yield return new WaitForSeconds(2); if (h.beol < 255) yield return BeolHagi(h, t0);
        boy.walk.busy = false; dnGo = false; if (me.act) me.act.Off();
    }

    // ── 매 장 ── 장이면 셈하고, 화면 위 점수판을 고침
    void TteT(float dt)
    {
        foreach (var x in new List<Han>(hanDa.Values)) if (x.Jang) { if (DnHap(x.jangso) != scene && x.dan < 3) { TteButak(x, NaB, 1, 0); continue; } TteJang(x, dt); } else if (x.dan is 1 or 2) { x.t = Mathf.Max(0, x.t - dt); if (x.dan == 2) x.muT += dt; foreach (var q in x.g) q.ban = Mathf.Max(0, q.ban - dt); } Eoleum.Fly(dt, q => Here_ > -50 ? Here_ : 0); var h = han; if (h is { dan: 0 } && h.Na != null && !h.Jang && (tteMeolT -= dt) < 0 && Ground(me.transform.position - h.at).magnitude > 22) { tteMeolT = 1; TteButak_(1); }      /* 끼어 놓고 멀리 가 버리면 빠진 것 */ JiuT(h); PyT(h, dt); if (h == null) { if (ttePan || gunUp) TteChiwo(); return; } TteNagaSi(h);
#if MAKCHA_TEST
        TteJae(h, dt);
#endif
        if (h.n == TteN.Jiu) { if (ttePan) ttePan.Haru(h, dt); return; }
        if (h.n == TteN.Chuk && h.dan == 2 && h.Jang) ChHanT(h, dt); if (bot && tteGol > 0 && h.n == TteN.Chuk && h.dan == 2 && h.Jang && (golSi += dt) > tteGol) { golSi = 0; int i_ = golBeon++ % 3 == 1 ? 0 : 1; Note($"떼 시험 골 {i_} 깍두기 {h.kd} 편 {h.Of(h.kd)?.pyeon}"); ChPanGol(i_, NaB); Note($"떼 점수 {h.jeom[0]}:{h.jeom[1]} 깍두기 편 {h.Of(h.kd)?.pyeon}"); } if (ttePan) ttePan.Haru(h, dt); if (h.n == TteN.Gun) { GunT(h, dt); return; } if (h.n is TteN.Chuk or TteN.Ieo && h.dan is 1 or 2 && h.kd != NaB && h.Of(h.kd) != null && NamB(h.kd) is { } kkb) boy.talk.Pyo(kkb.transform.position + Vector3.up * 1.72f, "깍두기"); if (h.n == TteN.Oj) { OjT(h); return; } if (h.n is TteN.Sum or TteN.Ieo) { T2(h, dt); return; } if (h.dan is 1 or 2 && h.n != TteN.Chuk) { foreach (var (g, b) in TteDa_()) { if (h.n == TteN.Uyu) { if (g.id == h.mu && b != me) boy.talk.Pyo(b.transform.position + Vector3.up * 1.98f, "우유"); } else if (g.pyeon == 1 && b != me) boy.talk.Pyo(b.transform.position + Vector3.up * 1.72f, h.n == TteN.Gyeong ? "경찰" : "술래"); else if (g.sang == 2 && h.n == TteN.Gyeong && b != me) boy.talk.Pyo(b.transform.position + Vector3.up * 1.72f, "잡힘"); } } if (h.n == TteN.Gyeong && h.dan is 1 or 2) { if (!tteWon) tteWon = TteDongG(h.at, 1.25f); } boy.walk.runSpeed = tteRun0 * (h.n == TteN.Uyu && h.dan == 2 ? h.mu == NaB ? 1.13f : 1 : h.dan == 2 && h.n is not (TteN.Chuk or TteN.Mu) && h.Na is { pyeon: 1 } ? 1.06f : h.n == TteN.Mu && h.dan == 2 ? h.mu == 3 ? h.Na is { pyeon: 1 } ? 1.10f : 1 : .42f : 1) * (jeotT > 0 && h.dan == 2 ? .5f : 1);
    }
#if MAKCHA_TEST
    // 시험 tteJae=1: 떼 놀이 내내 놀이터 몸으로 바꿔 놓고 제일 빨랐던 것(반 초 평균)을 적음
    public static int tteJae; Vector3 jaeP; float jaeT, jaeV; void TteJae(Han h, float dt) { if (tteJae <= 0 || h.Na == null || h.dan is not (2 or 3)) return; if (h.dan == 3) { if (jaeV > 0) Note($"[빠르기] {h.n} 편 {h.Na.pyeon} {jaeV:0.00}"); jaeV = 0; return; } if (!Jikjeop && !dnGo) DnBom(true); if ((jaeT += dt) < .5f) return; jaeV = Mathf.Max(jaeV, Ground(me.transform.position - jaeP).magnitude / jaeT is var v && v < 9 ? v : 0); jaeT = 0; jaeP = me.transform.position; }
#endif
    float tteMeolT; const float tteRun0 = 2.9f; public static float tteGol; float golSi; int golBeon;      // tteGol은 시험에서 몇 초마다 골 넣은 것으로 칠지
    // 바닥에 분필로 그은 동그라미
    Transform TteDongG(Vector3 c, float r) { var g = new GameObject("동그라미"); var l = g.AddComponent<LineRenderer>(); l.sharedMaterial = Cm(new Color32(246, 243, 232, 255), .05f); l.useWorldSpace = true; l.loop = true; l.alignment = LineAlignment.TransformZ; g.transform.rotation = Quaternion.Euler(90, 0, 0); l.widthMultiplier = .055f; l.positionCount = 48; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; for (int i = 0; i < 48; i++) { float a = i / 48f * 6.2832f, k = r + .03f * Mathf.Sin(a * 3) + .012f * Mathf.Sin(a * 11); var p = c + new Vector3(Mathf.Cos(a) * k, 0, Mathf.Sin(a) * k); float y = Gil.Floor(p, c.y); p.y = (y > -50 ? y : c.y) + .012f; l.SetPosition(i, p); } return g.transform; }

    // 놀이 중에 손으로 하는 것. true면 이 장은 놀이 것이라 다른 건 안 봄
    float tteCha; bool TteSon(float dt)
    {
        var h = han; tteCha -= dt; if (h == null || h.dan is not (1 or 2) || h.Na is not { } na) return false; if (h.n == TteN.Chuk) return false; if (h.n == TteN.Jiu) { DnKeys(); return true; } if (!Jikjeop) Ne(true); if (dnHint != "") { dnHint = ""; boy.talk.Hint(); } bool nul = Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame || Pad.Gm != null && Pad.Gm.rightTrigger.wasPressedThisFrame || Pad.Use; TteGadugi(h); if (h.dan == 1) { DnKeys();
#if MAKCHA_TEST
#endif
            return true; }
#if MAKCHA_TEST
        if (bot) nul |= TteBot(h, na);
#endif
        if (h.n == TteN.Oj) return OjSon(h, na, dt); if (h.n == TteN.Ieo) return IeoSon(h, na, nul, dt); if (h.n == TteN.Sum && na.sang != 2) return SumSon(h, na, nul, dt); if (h.n == TteN.Mu) return MuSon(h, na, nul, dt); if (h.n == TteN.Uyu) return UyuSon(h, na, nul); if (na.sang == 2 && h.n == TteN.Gyeong) { DnKeys(); Sonja(h, dt); return true; } if (na.sang == 2) { DnKeys(); var d = Ground(me.transform.position - h.at); if (d.magnitude > 1.1f) { var p = h.at + d.normalized * 1.1f; if (me.cc && me.cc.enabled) me.cc.Move(Ground(p - me.transform.position)); else me.transform.position = new Vector3(p.x, me.transform.position.y, p.z); } return true; }
        if (na.pyeon == 1) { if (h.n == TteN.Eol) EolSon(dt); DnKeys(Ks, "잡기"); if (nul && tteCha <= 0) StartCoroutine(TteChigi(h, true)); return true; }
        if (h.n == TteN.Eol) { EolSon(dt); DnKeys("F", "얼음", Ks, "땡"); if (Pad.Jit) { DnMalhae(me, "얼음!", 3); TteButak_(3); return true; } if (nul && tteCha <= 0) StartCoroutine(TteChigi(h, false)); return true; }
        if (h.n == TteN.Gyeong && h.g.Exists(q => q.sang == 2)) { DnKeys(Ks, "구하기"); if (nul && tteCha <= 0) StartCoroutine(TteChigi(h, false)); return true; } DnKeys(); return true;
    }
    // 너무 멀리 못 가게. 놀이터는 울타리 안, 나머지는 모인 데서 이만큼
    void TteGadugi(Han h)
    {
        if (h.n == TteN.Oj || h.n == TteN.Mu && h.mu != 3) return; if (h.n == TteN.Ieo) { IeoGadugi(h); return; } var p = me.transform.position; var q = p; { var d = Ground(p - h.at); float r = h.jangso == "Un" ? 13 : h.jangso == "Danji" ? 20 : 26; if (d.magnitude > r) q = h.at + d.normalized * r + Vector3.up * (p.y - h.at.y); } if (q == p) return; if (me.cc && me.cc.enabled) me.cc.Move(Ground(q - p)); else me.transform.position = q;
    }
    const string Ks = "왼쪽 단추";

    // 손 뻗어 치기. 몸이 앞으로 쏠리면서 한 걸음 더 나감. 빗나가면 비틀거리는 틈이 생김
    IEnumerator TteChigi(Han h, bool jap)
    {
        bool jj = Jikjeop; tteCha = .8f; if (!jj) { dnGo = true; boy.walk.busy = true; } var q = TteNoryeo(h, jap, 2.0f, 80); var f = q ? v_(q.transform.position - me.transform.position) : me.transform.forward; float sp = Mathf.Max(3.2f, boy.walk.vel.magnitude * 1.25f); Sfx.Play(boy.ear, "whoosh", .25f, 1.3f); bool da = false; var p0 = Rest_(me, 0);
        for (float t = 0; t < .30f && !da; t += Time.deltaTime)
        {
            float u = t / .30f; if (q) f = Vector3.RotateTowards(f, v_(q.transform.position - me.transform.position), 3.2f * Time.deltaTime, 0); me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(f), 900 * Time.deltaTime); if (!jj) { if (me.cc && me.cc.enabled) me.cc.Move((f * sp * (1 - u * .35f) + Vector3.down * 2) * Time.deltaTime); me.folk.speed = 2.4f; me.folk.lean = 20 * Mathf.Sin(u * 1.57f); } var hp = q ? q.transform.position + Vector3.up * .95f : Nae(me, .05f, .98f, .55f); Son1(me, 0, Vector3.Lerp(p0, Vector3.MoveTowards(Nae(me, .05f, .98f, .42f), hp, .22f), Ease_(Mathf.Min(1, u * 1.8f))), 1);
            if (u > .2f) { var b = TteNoryeo(h, jap, .74f, 95); if (b) { da = true; int id = NamId(b); if (h.n == TteN.Uyu) { DnMalhae(me, Malssi.Get("나", "우유줌", "Dongne"), 3); TteButak_(11, id); } else if (jap) { DnMalhae(me, h.n == TteN.Gyeong ? "잡았다!" : Malssi.Get("나", "잡음", "Dongne"), 3); TteButak_(2, id); } else if (h.n == TteN.Eol) { DnMalhae(me, "땡!", 3); TteButak_(4, id); } else { DnMalhae(me, "야, 튀어!", 3); TteButak_(5); } Sfx.Play(boy.ear, "chak", .5f, 1.1f); } } yield return null; if (!me) yield break;
        }
        float T = da ? .16f : .50f; for (float t = 0; t < T; t += Time.deltaTime) { float u = t / T; if (!jj) { me.folk.speed = Mathf.Lerp(1.6f, 0, u); me.folk.lean = Mathf.Lerp(20, 0, u) + (da ? 0 : 6 * Mathf.Sin(u * 12) * (1 - u)); if (me.cc && me.cc.enabled) me.cc.Move((f * 1.3f * (1 - u) + Vector3.down * 2) * Time.deltaTime); } Son1(me, 0, Vector3.Lerp(Nae(me, .05f, .98f, .42f), Rest_(me, 0), u), 1 - u); yield return null; if (!me) yield break; } Son1(me, 0, Rest_(me, 0), 0); me.folk.lean = 0; if (!jj && !tteMeom) { boy.walk.busy = false; dnGo = false; }
    }
    Baeu TteNoryeo(Han h, bool jap, float r, float gak)
    {
        Baeu o = null; bool mak = jap || h.n == TteN.Uyu; if (mak && h.Na is { ban: > 0 }) return null; foreach (var (g, b) in TteDa_()) { if (b == me || mak && g.ban > 0 || (jap ? g.pyeon == 1 || g.sang != 0 : h.n == TteN.Eol ? g.sang != 1 : g.sang != 2)) continue; var d = b.transform.position - me.transform.position; if (Mathf.Abs(d.y) > 1.1f) continue; d.y = 0; if (Vector3.Angle(d, me.transform.forward) > gak && d.magnitude > .5f || d.magnitude > r) continue; r = d.magnitude; o = b; } return o;
    }
    // 잡히고 나서 멍하니. 술래가 막 바뀌면 이만큼 못 뜀
    IEnumerator TteMeong(float sec, bool al) { tteMeom = true; if (Jikjeop) DnBom(false); dnGo = true; boy.walk.busy = true; me.folk.speed = 0; if (me.jit) { me.jit.Bump(me.transform.forward, .9f); me.jit.Play("움찔"); } NamEol(3, sec); ttePan?.Yeokhal("술래", 1); for (float t = 0; t < sec && tteMeom; t += Time.deltaTime) yield return null; if (!tteMeom) yield break; tteMeom = false; boy.walk.busy = false; dnGo = false; }
    IEnumerator TteEolmyeon()
    {
        tteMeom = true; if (Jikjeop) DnBom(false); dnGo = true; boy.walk.busy = true; me.folk.speed = 0; me.act.Go(new Acting.Pose().Hip(0, -.05f, 0, 4, 0).Back(6, 4, 0, 4, 4, 0).Hand(.20f, .96f, .20f, -.22f, .82f, .10f).Foot(.08f, .02f, .10f, -.08f, 0, -.08f), 7); me.Face(3); var mil = Vector3.zero; eolWas.Clear(); while (dong && han is { dan: 2 } h && h.Na is { sang: 1 }) { DnKeys(); EolMilgi(h, ref mil, Mathf.Min(.05f, Time.deltaTime)); yield return null; if (!me) yield break; } if (han is not { dan: 3 }) { yield return new WaitForSeconds(Eoleum.Hold); } me.act.Off(); me.Face(0); if (!tteMeom) yield break; tteMeom = false; boy.walk.busy = false; dnGo = false;
    }
    // 언 애는 얼음덩어리라 밀면 쭉 미끄러짐. 제 몸은 제 컴퓨터가 움직이니, 다가온 애가 얼마나 빨리 오나 보고 그만큼 밀림. 미끄러지다 딴 언 애한테 부딪히면 그 애도 밀림
    bool EolIn(int id) => han is { n: TteN.Eol, dan: 2 } h && h.Of(id) is { sang: 1 };
    // 언 애한테 다가가면 두 손으로 얼음을 짚음. 그대로 걸어가면 밀림
    float eolSon; void EolSon(float dt)
    {
        Baeu o = null; if (!dnGo) foreach (var n in nam.Values) if (n.b && EolIn(n.id)) { var d = Ground(n.b.transform.position - me.transform.position); if (d.magnitude < .98f && Vector3.Dot(d.normalized, me.transform.forward) > .55f) { o = n.b; break; } }
        bool was = eolSon > 0; eolSon = Mathf.MoveTowards(eolSon, o ? 1 : 0, dt / .16f); if (!o) { if (was) for (int i = 0; i < 2; i++) Son1(me, i, Rest_(me, i), eolSon); return; }
        var c = o.transform.position; var u = Ground(me.transform.position - c).normalized; var r = Vector3.Cross(Vector3.up, -u); for (int i = 0; i < 2; i++) { Son1(me, i, c + u * .50f + r * (i == 0 ? .15f : -.15f) + Vector3.up * .86f, eolSon); Kkida.Jwi(me, i, .06f); Kkida.Bada(me, i, -u); }
    }
    readonly Dictionary<int, (Vector3 p, Vector3 v)> eolWas = new Dictionary<int, (Vector3, Vector3)>(); float eolKungT, eolSe;
    void EolMilgi(Han h, ref Vector3 mil, float dt)
    {
        if (dt <= 0) return; var p0 = me.transform.position; foreach (var n in nam.Values)
        {
            if (!n.b) continue; var q = n.b.transform.position; if (!eolWas.TryGetValue(n.id, out var w)) { eolWas[n.id] = (q, default); continue; } var v = Vector3.Lerp(w.v, Vector3.ClampMagnitude(Ground(q - w.p) / dt, 6), 1 - Mathf.Exp(-16 * dt)); eolWas[n.id] = (q, v); var d = p0 - q; if (Mathf.Abs(d.y) > .8f) continue; d.y = 0; float f = d.magnitude; if (f > .84f) continue; var u = f > .03f ? d / f : me.transform.forward; float ga = Vector3.Dot(v, u), na = Vector3.Dot(mil, u); if (ga > .35f && ga * 1.08f > na) { if (na < .3f) { bool eol = h.Of(n.id) is { sang: 1 }; Sfx.Play(boy.ear, eol ? "clack" : "sarak", eol ? .6f : .4f, eol ? .9f : .8f); } mil += u * (ga * 1.08f - na); } else if (f < .66f) mil += u * (2.5f * dt);
        }
        if (bot && mil.magnitude > eolSe + .3f) Note($"밀림 {mil.magnitude:0.0}"); eolSe = mil.magnitude; mil = Vector3.ClampMagnitude(mil, 4.6f) * Mathf.Exp(-.95f * dt); if (mil.magnitude < .06f) { mil = Vector3.zero; return; } if (me.cc && me.cc.enabled) me.cc.Move((mil + Vector3.down * 2.5f) * dt); else me.transform.position += mil * dt; TteGadugi(h); var gan = Ground(me.transform.position - p0) / dt; eolKungT -= dt; if (mil.magnitude > .7f && gan.magnitude < mil.magnitude * .45f) { if (eolKungT <= 0) { eolKungT = .25f; Sfx.Play(boy.ear, "clack", Mathf.Min(.7f, mil.magnitude * .22f), .75f); } mil = gan - (mil - gan) * .35f; }
    }
    IEnumerator TteGamok(Han h)
    {
        tteMeom = true; if (Jikjeop) DnBom(false); dnGo = true; boy.walk.busy = true; me.folk.speed = 0; if (me.jit) me.jit.Play("움찔"); NamEol(3, 1.2f); yield return new WaitForSeconds(.7f); if (h.n is TteN.Gyeong or TteN.Sum) { yield return Fade(true, .22f); me.Put(Gil.Near(h.at + Quaternion.Euler(0, NaB * 47, 0) * Vector3.forward * .7f), NaB * 47); eye.Free(NaB * 47); boy.cam.Jump(); yield return Fade(false, .25f); eye.Free(NaB * 47); } if (!tteMeom) yield break; if (h.n == TteN.Mu) { yield return SonjaGagi(h); if (!tteMeom) yield break; } tteMeom = false; boy.walk.busy = false; dnGo = false;
    }

    // ── 무궁화 ── 술래는 벽 보듯 등을 돌리고 누른 채로 외침. 빠르기는 마우스를 얼마나 빨리 미나. 떼면 뒤돌아봄. 움직인 사람을 눈으로 찾아서 누름
    readonly Dictionary<int, Vector3> muJari = new Dictionary<int, Vector3>(); const float MuMeol = 14, MuGakka = 8.5f; /* 출발선까지. 트인 만큼 멀리 서고 못해도 8.5미터 */ float muNul, muGil; Vector3 muWas; float muUm; int muJip;      /* 한 번 돌아봐서 둘까지만 짚음. 잘못 짚으면 잠깐 못 짚음 */
    static float MuTteul(Vector3 at, Vector3 d) { var o = Vector3.Cross(Vector3.up, d); float s = 0, gg = MuGil_(at, d); if (gg < MuGakka) return -1; for (int k = -2; k <= 2; k++) for (float r = k == 0 ? 0 : 1.5f; r <= gg; r += .5f) { if (!Gil.Open(at + d * r + o * k * .8f)) { break; } s += .5f; } return s; }
    static float MuGil_(Vector3 at, Vector3 d) { var o = Vector3.Cross(Vector3.up, d) * .7f; float r = 0; while (r < MuMeol + .5f && Gil.Open(at + d * (r + .5f)) && (r < 1 || Gil.Open(at + d * (r + .5f) + o) && Gil.Open(at + d * (r + .5f) - o))) r += .5f; return r; }
    static Vector3 MuF(Han h) { Vector3 f = Vector3.forward; float best = -1; for (int i = 0; i < 24; i++) { var d = Quaternion.Euler(0, i * 15, 0) * Vector3.forward; float s = MuTteul(h.at, d); if (s > best + .1f) { best = s; f = d; } } return f; }
    // 앞이 제일 트인 술래 자리. 모인 데 둘레에서 찾음
    static Vector3 MuAt(Vector3 c) { var q = c; float best = -1; for (float x = -7; x <= 7; x += 1) for (float z = -7; z <= 7; z += 1) { var p = c + new Vector3(x, 0, z); if (!Gil.Open(p)) continue; bool jop = false; for (int i = 0; i < 8; i++) jop |= !Gil.Open(p + Quaternion.Euler(0, i * 45, 0) * Vector3.forward * 1.1f); if (jop) continue; for (int i = 0; i < 12; i++) { float s = MuTteul(p, Quaternion.Euler(0, i * 30, 0) * Vector3.forward) - new Vector2(x, z).magnitude * .2f; if (s > best + .1f) { best = s; q = p; } } } return q; }
    bool MuSon(Han h, Gi na, bool nul, float dt)
    {
        if (na.pyeon == 1)
        {
            if (h.mu == 3) { if (dnGo) return true; SonjaNoki(); bool kk = h.muT < .5f; boy.walk.busy = kk; if (kk) { me.folk.speed = 0; DnKeys(); } else { DnKeys(Ks, "잡기"); if (nul && tteCha <= 0) StartCoroutine(TteChigi(h, true)); } return true; }
            boy.walk.busy = true; me.folk.speed = 0; var f = MuF_(h); var sl = SonjaL(h); SonjaSon(sl.Count > 0 ? SonjaM(sl[0]) : null, null); muUm -= dt; me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(h.mu == 2 ? f : -f), 620 * dt); if (h.mu != 2) { boy.cam.yaw = Mathf.MoveTowardsAngle(boy.cam.yaw, Yaw_(-f), 500 * dt); }
            if (h.mu != 1) { if (h.mu == 2 && h.muT < .15f) boy.cam.yaw = Yaw_(f); DnKeys(h.mu == 2 ? new[] { Ks, "움직인 사람 짚기", "Space", "다시 외치기" } : new[] { "Space", "외치기" }); bool da = Pad.Tap && Pad.Ms is not { leftButton: { wasPressedThisFrame: true } }; if (bot) da = h.muT > 2.2f; if (da) TteButak_(9, Pad.Kb != null && Pad.Kb.shiftKey.isPressed || bot && Random.value < .5f ? 95 : 35); if (h.mu != 2) { muJip = 0; muUm = bot ? Random.Range(.2f, .8f) : 0; } if (h.mu == 2 && nul && h.muT > .45f && muUm <= 0 && muJip < 2) { Baeu b = null; float s = 7; var c = boy.cam.transform; foreach (var (g, x) in TteDa_()) if (g.pyeon == 0 && g.sang == 0) { if (bot && !(muJari.TryGetValue(NamId(x), out var bp) && Ground(x.transform.position - bp).magnitude > .17f)) continue; if (bot) { b = x; break; } float a = Vector3.Angle(x.transform.position + Vector3.up * .8f - c.position, c.forward); if (a < s) { s = a; b = x; } } if (b) { int pi = sonjaA == 0 ? 1 : 0; Son1(me, pi, Nae(me, pi == 0 ? .1f : -.1f, 1.02f, .46f), 1); StartCoroutine(After(.5f, () => Son1(me, pi, Rest_(me, pi), 0))); int id = NamId(b); bool um = muJari.TryGetValue(id, out var p0) && Ground(b.transform.position - p0).magnitude > .16f; muUm = um ? .7f : 1.4f; if (um) muJip++; if (um) { DnMalhae(me, Malssi.Get("나", "움직였다", "Dongne"), 3); TteButak_(7, id); } else Sfx.Play(boy.ear, "tok", .4f, .7f); } } }
            else { DnKeys(); for (int i = 0; i < 2; i++) if (i != sonjaA) Son1(me, i, Nae(me, i == 0 ? .05f : -.05f, 1.12f, .17f), 1); } if (h.mu != 1 && h.muT is > .02f and < .3f) for (int i = 0; i < 2; i++) if (i != sonjaA) Son1(me, i, Rest_(me, i), 0); return true;
        }
        if (na.sang != 0) { DnKeys(); if (!dnGo) { if (h.mu == 3) { SonjaNoki(); boy.walk.busy = true; me.folk.speed = 0; if (MuSul(h) is { } bs) me.Look(bs); } else { boy.walk.busy = false; Sonja(h, dt); } } return true; } if (sonjaA >= 0) SonjaNoki(); muMilT -= dt; if (dnGo || muBaz) return true; if (h.mu == 3) { boy.walk.busy = false; DnKeys(); return true; } boy.walk.busy = h.mu == 0; if (h.mu == 0) { me.folk.speed = 0; DnKeys(); return true; } var ape = muMilT <= 0 ? MuApae(h) : null; if (MuGori(h, out int gi, out var gp)) { DnKeys(Ks, SonjaL(h).Count > 0 ? "끊기" : "치기"); if (nul) { StartCoroutine(MuKkeun(gi, gp)); return true; } } else if (ape) DnKeys("F", "밀기"); else DnKeys(); if (ape && Pad.Jit) StartCoroutine(MuMilgi(ape)); return true;
    }
    Vector3 muF; Han muH; Vector3 MuF_(Han h) { if (muH?.at != h.at || muH?.jang != h.jang) { muF = MuF(h); muH = h; } return muF; }
    IEnumerator TteMuMal(Han h) { var b = NamB(h.g.Find(q => q.pyeon == 1)?.id ?? -1); if (h.g.Find(q => q.pyeon == 1)?.id == NaB) b = me; if (!b) yield break; string s = "무궁화 꽃이 피었습니다"; float T = h.muS; ui.Tell(b.head, s, 3, T + .5f, ""); for (int i = 0; i < 10; i++) { Sfx.Play(b.ear, "tok", .22f, .95f + (i % 2) * .12f); yield return new WaitForSeconds(T / 10); } }

    // ── 축구 ──
    // 판에 쓰는 공. 모은 사람이 운동장에서 제일 가까운 축구공으로 골라서 번호를 알려 줌(어느 화면에서나 같은 공)
    Gong1 ChHanGong() { int k = han is { } h ? h.gong : 0; return k == 0 ? null : gongDa.Find(q => q.m.id == k); }
    int ChGongGoreum() { Gong1 o = null; float r = 1e9f; foreach (var q in gongDa) { if (q.m.k is not (33 or -1)) continue; float d = Ground((q.g != null ? q.g.P : q.m.p) - UnGeot.Ja).magnitude + (q.m.k == 33 ? 0 : 200); if (d < r) { r = d; o = q; } } return o == null ? 0 : o.m.id; }
    bool ChHaneun => han is { n: TteN.Chuk, dan: 1 or 2 };
    void ChGaun() { var o = ChHanGong(); if (o == null) return; if (o.deun) { DnNoha(o, o.deun.transform.position + Vector3.up, Vector3.zero); o.m.deun = ""; } if (o.g == null) return; o.g.b.WakeUp(); o.g.b.position = UnGeot.Ja + Vector3.up * .3f; o.g.V = Vector3.zero; o.g.b.angularVelocity = Vector3.zero; o.g.hwi = o.g.ddeu = 0; o.golE = null; o.chan = null; o.nal = false; MulNota(o); if (!MulBo_) o.m.jansu = NaB; }
    float chBakT; void ChHanT(Han h, float dt) { var o = ChHanGong(); if (h.golT > 0) { if ((h.golT -= dt) <= 0) { ChGaun(); Sfx.Play(boy.ear, Undong.Whistle, .4f); } return; } if (o == null || o.g == null) return; var p = o.g.P - UnGeot.Ja; chBakT = Mathf.Abs(p.x) > 15.5f || Mathf.Abs(p.z) > 9.5f ? chBakT + dt : 0; if (chBakT > 4) { chBakT = 0; ChGaun(); } }
    void ChPanGol(int i, int nu) { var h = han; if (h == null || h.n != TteN.Chuk || h.dan != 2 || !h.Jang || h.golT > 0) return; TteBakkum(h, () => { h.jeom[1 - i] = Mathf.Min(99, h.jeom[1 - i] + 1); var g = h.Of(nu); if (g != null && g.pyeon == 1 - i) g.jeom++; }); h.golT = 2.6f; }
#if !MAKCHA_TEST
    void TteBotMeom() { }
#else
    void TteBotMeom() => IyTest.Keys(); Vector3 botP; float botT, botS, botST; float tteBT; bool TteBot(Han h, Gi na)
    {
        if (h.n == TteN.Uyu) return UyuBot(h, na); if (h.n == TteN.Oj) { OjBot(h, na); return false; } if (h.n is TteN.Sum or TteN.Ieo) return Bot2(h, na); if (h.n == TteN.Mu && h.mu != 3) { if (na.sang != 0) { if (Random.value < .03f) { botS = Random.value < .5f ? 1 : 0; boy.cam.yaw = Yaw_(MuF_(h)) + Random.Range(-60, 60f); } IyTest.Keys(botS > 0 ? new[] { UnityEngine.InputSystem.Key.W } : new UnityEngine.InputSystem.Key[0]); return false; } if (na.pyeon == 0) { if (MuSul(h) is { } ms) boy.cam.yaw = Yaw_(Ground((MuGori(h, out _, out var gq) ? gq : SonjaL(h).Count > 0 && SonjaM(SonjaL(h)[^1]) is { } mk ? mk.transform.position : ms.transform.position) - me.transform.position)); if (h.mu == 1) tteBT = Random.Range(.05f, .50f); bool mj = h.mu == 2 && h.muT > tteBT; if (MuApae(h) && Random.value < .02f) IyTest.Tap(UnityEngine.InputSystem.Key.F); else IyTest.Keys(mj || MuGori(h, out _, out _) ? new UnityEngine.InputSystem.Key[0] : new[] { UnityEngine.InputSystem.Key.W }); } return Random.value < .05f; } if (na.sang != 0) { IyTest.Keys(); return false; } if (tteMil > 0 && h.n == TteN.Eol && na.pyeon == 0 && NaB % 2 == 1) { if (h.t < tteSec - 3) TteButak_(3); return false; } if (tteMil > 0 && h.n == TteN.Eol && na.pyeon == 0) { Baeu e = null; float er = 99; foreach (var (g, b) in TteDa_()) if (g.sang == 1 && b != me) { float d = Ground(b.transform.position - me.transform.position).magnitude; if (d < er) { er = d; e = b; } } if (e) { if (er > 2.6f) botST = 0; if (er < .5f) botST = Time.time + 1.2f; boy.cam.yaw = Yaw_(Ground(e.transform.position - me.transform.position)) + (Time.time < botST ? 180 : 0); IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); } return false; } if (tteMil > 0 && h.n == TteN.Eol) { IyTest.Keys(); return false; } Baeu o = null; float r = 99; foreach (var (g, b) in TteDa_()) { if (b == me || g.pyeon == na.pyeon && (g.sang == 0 || h.n == TteN.Mu)) continue; float d = Ground(b.transform.position - me.transform.position).magnitude; if (d < r) { r = d; o = b; } } if (!o) { IyTest.Keys(); return false; } bool jjot = na.pyeon == 1 || h.Of(NamId(o))?.sang != 0; var v = Ground(o.transform.position - me.transform.position) * (jjot ? 1 : -1); if (!jjot) v += Ground(h.at - me.transform.position) * .35f; if (Ground(me.transform.position - botP).magnitude > .4f) { botP = me.transform.position; botT = Time.time; } if (Time.time - botT > .5f) { botS = Random.Range(-1, 2) * 75 + 20; botST = Time.time + Random.Range(.5f, 1.3f); botT = Time.time; } boy.cam.yaw = Mathf.MoveTowardsAngle(boy.cam.yaw, Yaw_(v) + (Time.time < botST ? botS : 0), 400 * Time.deltaTime); IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); if (!jjot && h.n == TteN.Eol && r < 1.3f && Random.value < .06f) { DnMalhae(me, "얼음!", 3); TteButak_(3); } return jjot && r < 1.3f && Random.value < .2f;
    }
    static int tteBeon = 1, tteMil; IEnumerator TteTto(Jari j) { for (int n = 1; n < tteBeon; n++) { while (han == null || han.dan != 9 && hanDa.ContainsKey(han.jangso)) { if (han == null) break; yield return null; } yield return new WaitForSeconds(3); while (dnGo || !free) yield return null; Note($"다시 모음 {n + 1}"); me.Put(Gil.Near(j.at + Vector3.right * .4f), 0); yield return null; yield return TteModugi(j); } }
    public static string tteDul = "";      // 홀수 번 창은 단지 쪽에 가서 이 놀이를 따로(두 판 같이 도는지)
    IEnumerator TteSiheom() { StartCoroutine(DnJjik("떼", 30)); yield return new WaitForSeconds(2); int jg = tteJangN; if (tteDul != "") { if (NaB % 2 == 1) { jg = 1; dongW = tteDul; me.Put(DanP(1, Here_, 3 + NaB), 0); } for (float t = 0; t < 12; t += Time.deltaTime) yield return null; } if (NaB == jg) { var mj = moimJari.FindAll(q => q.tte); mj.Sort((x, y) => Ground(x.at - me.transform.position).magnitude.CompareTo(Ground(y.at - me.transform.position).magnitude)); var j = mj[0]; me.Put(Gil.Near(j.at + Vector3.right * .4f), 0); yield return null; yield return TteModugi(j); if (tteBeon > 1) StartCoroutine(TteTto(j)); } while (dong) { var h = han; if (h != null && h.dan == 0 && h.Na == null && NamB(h.jang) is var b && b) { me.Put(Gil.Near(b.transform.position + b.transform.forward * 1.2f), 0); } if (h != null && (tteBT -= Time.deltaTime) < 0) { tteBT = 5; Note($"[떼] {h.n} 단계 {h.dan} 남음 {h.t:0} 사람 {h.g.Count} 편나누기 {h.ga}/{h.gaD}/{h.gaN} 내 편 {h.Na?.pyeon} 상태 {h.Na?.sang} 점수 {h.jeom[0]}:{h.jeom[1]} 이김 {h.Na?.igim} 걷기 {free} 바쁨 {dnGo} 돈 {Purse.Won}"); } if (h is { n: TteN.Chuk, dan: 2 } && !dnGo) { var o = ChHanGong(); if (o?.g != null) { if (mol != null) { float ax = UnGeot.Ja.x + (h.Na.pyeon == 0 ? 12.6f : -12.6f); boy.cam.yaw = Yaw_(new Vector3(ax, 0, UnGeot.Ja.z) - me.transform.position); if (Mathf.Abs(ax - me.transform.position.x) < 8) chSi = new ChSi { w = 'S', pw = .7f, side = Random.Range(-.1f, .1f) }; } else boy.cam.yaw = Yaw_(o.g.P - me.transform.position); IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); } } yield return null; } }
#endif
}

// 떼 놀이 점수판. 화면 위 가운데. 왼쪽 청군, 가운데 남은 시간, 오른쪽 백군. 축구가 아니면 시간이랑 내가 누구인지만
public class TtePan1 : MonoBehaviour
{
    Iyagi i; TMP_FontAsset font; Sprite key; RectTransform r; TextMeshProUGUI si, a, b, keun, yeok, ha1, ha2, gyeol; Image ai, bi, yi, hi; CanvasGroup hg; float keT = 9, popA, popB, haT = 9; static readonly Color Ink = new Color32(51, 34, 31, 255), Hin = new Color32(255, 248, 232, 255), Cheong = new Color32(52, 104, 206, 255), Ppal = new Color32(214, 74, 58, 255);
    public static TtePan1 Yeolgi(Iyagi i) { var o = new GameObject("떼 점수판"); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 20; var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; var p = o.AddComponent<TtePan1>(); p.i = i; p.font = i.boyTalk.font; p.key = i.boyTalk.key; p.Jja(); return p; }
    RectTransform Ja(Transform u, Vector2 p, Vector2 size) { var q = new GameObject("칸", typeof(RectTransform)).GetComponent<RectTransform>(); q.SetParent(u, false); q.sizeDelta = size; q.anchoredPosition = p; return q; }
    Image Im(Transform u, Vector2 p, Vector2 size, Color c) { var q = Ja(u, p, size).gameObject.AddComponent<Image>(); q.sprite = key; q.type = Image.Type.Sliced; q.pixelsPerUnitMultiplier = 1.1f; q.color = c; q.raycastTarget = false; return q; }
    TextMeshProUGUI Wd(float size, Color c, Transform u, Vector2 p, float w) { var q = Ja(u, p, new Vector2(w, size * 1.5f)).gameObject.AddComponent<TextMeshProUGUI>(); q.font = font; q.fontSize = size; q.color = c; q.raycastTarget = false; q.textWrappingMode = TextWrappingModes.NoWrap; q.alignment = TextAlignmentOptions.Center; return q; }
    void Jja()
    {
        r = Ja(transform, Vector2.zero, Vector2.zero); r.anchorMin = r.anchorMax = new Vector2(.5f, 1); r.anchoredPosition = new Vector2(0, -64); ai = Im(r, new Vector2(-172, 0), new Vector2(170, 76), Cheong); bi = Im(r, new Vector2(172, 0), new Vector2(170, 76), Hin); var t = Im(r, Vector2.zero, new Vector2(184, 84), Hin); si = Wd(44, Ink, t.transform, new Vector2(0, 3), 184); a = Wd(46, Hin, ai.transform, new Vector2(0, 3), 170); b = Wd(46, Ink, bi.transform, new Vector2(0, 3), 170); yi = Im(r, new Vector2(0, -84), new Vector2(170, 60), Ppal); yeok = Wd(32, Hin, yi.transform, new Vector2(0, 2), 170);
        keun = Wd(150, Hin, transform, new Vector2(0, 270), 1400); keun.fontMaterial.EnableKeyword("OUTLINE_ON"); keun.outlineWidth = .22f; keun.outlineColor = Ink; keun.text = ""; gyeol = Wd(40, Ink, transform, new Vector2(0, 60), 900); gyeol.text = ""; hi = Im(transform, new Vector2(0, -130), new Vector2(780, 170), Hin); hg = hi.gameObject.AddComponent<CanvasGroup>(); hg.alpha = 0; ha1 = Wd(38, Ink, hi.transform, new Vector2(0, 34), 760); ha2 = Wd(38, Ink, hi.transform, new Vector2(0, -28), 760); yi.gameObject.SetActive(false);
    }
    Image nun; public void Nun(bool on) { if (on && !nun) { nun = Im(transform, Vector2.zero, new Vector2(4000, 2400), new Color(.02f, .015f, .02f, 1)); nun.sprite = null; nun.transform.SetAsFirstSibling(); } if (nun) nun.gameObject.SetActive(on); }
    Image sumB, sumI; public void Sum_(float v, bool jichim) { if (!sumB) { sumB = Im(r, new Vector2(0, -136), new Vector2(214, 26), Ink); sumI = Im(sumB.transform, Vector2.zero, new Vector2(204, 16), Cheong); sumI.rectTransform.pivot = new Vector2(0, .5f); sumI.rectTransform.anchoredPosition = new Vector2(-102, 0); } sumI.rectTransform.sizeDelta = new Vector2(Mathf.Max(8, 204 * v), 16); sumI.color = jichim ? Ppal : Cheong; }
    public void Keuge(string s) { keun.text = s; keT = 0; } public void Ha(string[] s) { ha1.text = s[0]; ha2.text = s[1]; haT = 0; }
    public void Yeokhal(string s, int pyeon) { yi.gameObject.SetActive(s != ""); yeok.text = s; bool hin = s == "백군" || s == "깍두기" && pyeon == 1; yi.color = hin ? Hin : s is "청군" or "파랑" or "도둑" or "공격" or "깍두기" ? Cheong : Ppal; yeok.color = hin ? Ink : Hin; }
    public void Jeom(int p) { if (p == 0) popA = 1; else popB = 1; } public void Pyeon(Color c, bool hinGeul) { bi.color = c; b.color = hinGeul ? Hin : Ink; }
    internal void Kkeut(object h, object na) { kk = true; } bool kk;
    internal void Haru(object h_, float dt)
    {
        var (chuk, t, x, y, dan, kkeut, yeokhal) = i.TteBogo(h_); ai.gameObject.SetActive(chuk); bi.gameObject.SetActive(chuk); int s = Mathf.Max(0, Mathf.CeilToInt(t)); var su = i.TteSu(h_); si.text = su ?? (dan == 2 ? $"{s / 60}:{s % 60:00}" : dan == 1 ? "준비" : "끝"); si.color = dan == 2 && su == null && s <= 10 ? Ppal : Ink; a.text = x.ToString(); b.text = y.ToString(); popA = Mathf.MoveTowards(popA, 0, dt * 2); popB = Mathf.MoveTowards(popB, 0, dt * 2); ai.rectTransform.localScale = Vector3.one * (1 + .45f * Mathf.Sin(popA * 3.14f)); bi.rectTransform.localScale = Vector3.one * (1 + .45f * Mathf.Sin(popB * 3.14f)); if (yeokhal != null && dan == 2) Yeokhal(yeokhal, 0);
        keT += dt; float e = Mathf.Clamp01(keT / .12f); keun.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.5f, 1, e); keun.alpha = e * Mathf.Clamp01((kk ? 4.5f : .85f) - keT) ; if (kk && kkeut != null) { keun.text = kkeut; keT = 0; kkS = true; kk = false; } if (kkS) { kkT += dt; keun.alpha = Mathf.Clamp01(kkT * 6) * Mathf.Clamp01((4.6f - kkT) * 3); } haT += dt; hg.alpha = Mathf.Clamp01(haT * 5) * Mathf.Clamp01(5.2f - haT);
    }
    bool kkS; float kkT;
}
#endif
