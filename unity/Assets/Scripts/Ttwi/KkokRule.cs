using System.Collections.Generic;
using UnityEngine;

// 정글짐 잡기(꼭대기 대장) 규칙. 둘부터 여덟까지, 다 눈 뜨고 함. 술래 하나가 쫓고, 꼭대기 한 자리에 버틴 만큼 점수가 쌓임
// 술래가 코앞까지 왔는데도 버티면 두 배. 꼭대기에 있는 애를 잡으면 걔 점수에서 5점을 가져옴. 땅은 3초까지고 넘으면 술래. 먼저 20점이면 끝
// 몸은 안 움직임. 자리(p, dan)는 밖에서 적어 주고 여기서는 점수, 잡혔나, 땅 초만 셈함. 혼자 하는 판(KkokPan.cs), 동네, 숫자 재기(unity/kkok/Lab.cs)가 같이 씀
public class KkokRule
{
    // 정글짐. 아래 단부터 반 폭, 안쪽에 못 서는 반 폭, 발 디디는 높이. 모양은 Gigu.Nori랑 같아야 함
    public static readonly Vector3 Jari = new Vector3(3, 0, 1.2f); public static readonly float[] Ban = { 1.18f, .70f, .22f }, An = { .87f, .39f, 0 }, Nopi = { .917f, 1.817f, 2.267f };
    public const int Kkok = 2, Ttang = -1, Ttan = 9;      // 꼭대기 단, 땅, 정글짐 말고 딴 기구
    public static float Goal = 20, Len = 120, DeopR = .82f, Nop = 1.0f, Yeop = .50f, Koap = 1.30f, Ppaet = 5;      // 몇 점 먼저, 제일 길게, 손 뻗어 닿는 거리, 위아래로 닿는 높이, 옆으로(cos 60도), 코앞, 꼭대기 애를 잡으면 가져오는 점수
    public static float SeT = 3, BakT = 1.5f, BohoT = 2.5f, TtangT = 3, DeopA = .12f, DeopB = .30f, HwiT = .9f;      // 처음 세는 초, 술래가 바뀌고 멈칫하는 초, 풀려난 애 봐주는 초, 땅에 있어도 되는 초, 팔 뻗기랑 끝, 헛손질하고 휘청

    public class Saram { public int id, dan = Ttang, jab, jabH; public float jeom, boho, ttang, dae, yaw; public Vector3 p; public bool namNom, koap; internal int cho; public int Jeom => (int)(jeom + .001f); public Vector2 P => new Vector2(p.x, p.z); }      // jab 잡은 수, jabH 잡힌 수, dae 꼭대기에 있던 초, koap 술래가 코앞이라 두 배
    // k 0 잡힘(wi가 잡은 애, n 뺏은 점수), 1 땅에 오래 있어서 술래, 2 점수(n), 3 꼭대기에 올라섬, 4 손 뻗음, 5 헛손질, 6 술래가 셈(n), 7 다 셈, 8 끝(id 이긴 애), 9 땅 초(n), 10 꼭대기에서 내려옴
    public struct Il { public byte k; public int id, wi, n; public Vector3 p; }
    public readonly List<Saram> da = new List<Saram>(); public readonly List<Il> il = new List<Il>(); public int sul = -1, igin = -1, dae = -1, bakkwim; public float se, deop = -1, hwi, t, sulT; public bool kkeut, cheo; int seN; System.Random rd = new System.Random(3);
    public Saram Of(int id) { foreach (var s in da) if (s.id == id) return s; return null; } public Saram Sul => Of(sul); void Al(byte k, int id, Vector3 p, int wi = -1, int n = 0) => il.Add(new Il { k = k, id = id, wi = wi, n = n, p = p });
    public static bool Dah(Vector3 a, Vector3 b, float r) => new Vector2(a.x - b.x, a.z - b.z).sqrMagnitude < r * r && Mathf.Abs(a.y - b.y) < Nop; public bool Sene => se > 0;

    public void Sijak(int nu) { sul = nu; se = SeT; cheo = true; seN = 0; t = sulT = 0; deop = -1; hwi = 0; kkeut = false; igin = dae = -1; bakkwim = 0; foreach (var s in da) { s.jeom = s.boho = s.ttang = s.dae = 0; s.jab = s.jabH = 0; s.koap = false; } }
    public void Gada(float dt)
    {
        if (kkeut) return; var su = Sul; if (se > 0) { if (cheo) { int n = Mathf.Min(3, (int)((SeT - se) / SeT * 3) + 1); if (n != seN) { seN = n; Al(6, sul, su != null ? su.p : Jari, -1, n); } } se -= dt; if (se <= 0) { se = 0; cheo = false; Al(7, sul, su != null ? su.p : Jari); } } if (!cheo) t += dt; if (se <= 0) sulT += dt; if (hwi > 0) hwi -= dt; int d0 = dae; dae = -1;
        foreach (var s in da)
        {
            if (s.boho > 0) s.boho -= dt; s.koap = false; if (s.id == sul) { s.ttang = 0; continue; }
            if (s.dan == Kkok && dae < 0) { dae = s.id; if (d0 != s.id) Al(3, s.id, s.p); if (!cheo) { s.dae += dt; s.koap = su != null && Dah(s.p, su.p, Koap); int a = s.Jeom; s.jeom += dt * (s.koap ? 2 : 1); if (s.Jeom != a) Al(2, s.id, s.p, -1, s.Jeom); if (s.jeom >= Goal) { kkeut = true; igin = s.id; Al(8, s.id, s.p); return; } } }
            if (s.dan == Ttang && !cheo) { s.ttang += dt; int c = (int)s.ttang; if (c != s.cho) { s.cho = c; if (c > 0 && c < TtangT) Al(9, s.id, s.p, -1, c); } if (s.ttang >= TtangT && !s.namNom) { Bakkum(s, -1); return; } } else { s.ttang = 0; s.cho = 0; }
        }
        if (d0 >= 0 && dae != d0) Al(10, d0, Jari); if (su == null || Sene) { deop = -1; return; }
        if (deop >= 0) { deop += dt; if (deop >= DeopA) { var q = Jap_(su); if (q != null) { Bakkum(q, su.id); return; } if (deop >= DeopB) { deop = -1; hwi = HwiT; Al(5, sul, su.p); } } }
        if (t >= Len) { kkeut = true; Al(8, -1, Jari); }
    }
    // 손 앞에 있는 애. 가까운 쪽부터
    public Saram Jap_(Saram su)
    {
        Saram q = null; float m = 9, a = su.yaw * Mathf.Deg2Rad; var f = new Vector2(Mathf.Sin(a), Mathf.Cos(a)); foreach (var s in da) { if (s == su || s.boho > 0 || s.namNom || !Dah(s.p, su.p, DeopR)) continue; var d = s.P - su.P; float l = d.magnitude; if (l > .15f && Vector2.Dot(d / l, f) < Yeop) continue; if (l < m) { m = l; q = s; } } return q;
    }
    public bool Deopseok() { if (kkeut || Sene || deop >= 0 || hwi > 0 || Sul == null) return false; deop = 0; Al(4, sul, Sul.p); return true; }
    // 술래가 바뀜. by가 0보다 작으면 땅에 오래 있어서
    public void Bakkum(Saram s, int by)
    {
        if (kkeut || s.id == sul) return; var o = Sul; int n = 0; if (by >= 0 && o != null) { o.jab++; s.jabH++; if (s.dan == Kkok) { n = Mathf.Min(s.Jeom, (int)Ppaet); s.jeom -= n; o.jeom += n; } } Al((byte)(by >= 0 ? 0 : 1), s.id, s.p, by, n); if (o != null) { o.boho = BohoT; o.ttang = 0; o.cho = 0; } s.ttang = 0; sul = s.id; se = BakT; cheo = false; deop = -1; hwi = 0; sulT = 0; bakkwim++;
        if (o != null && o.jeom >= Goal) { kkeut = true; igin = o.id; Al(8, o.id, o.p); }
    }
    public void Ppaegi(int id) { var s = Of(id); if (s == null) return; da.Remove(s); if (id != sul || da.Count == 0) return; var x = da[rd.Next(da.Count)]; sul = x.id; se = BakT; cheo = false; deop = -1; hwi = 0; sulT = 0; Al(1, x.id, x.p); }
    // 차례. 점수 많은 쪽, 같으면 덜 잡힌 쪽
    public List<Saram> Sunwi() { var l = new List<Saram>(da); l.Sort((a, b) => a.id == igin ? -1 : b.id == igin ? 1 : a.Jeom != b.Jeom ? b.Jeom - a.Jeom : a.jabH != b.jabH ? a.jabH - b.jabH : a.id - b.id); return l; }
}

// 애들 머리. 가고 싶은 단이랑 자리, 뛸지, 손 뻗을지만 내놓음. 몸은 부르는 쪽이 움직임
public class KkokMeori
{
    public struct Tteut { public int dan; public Vector2 p; public bool run, deop, ttwieo, gaman; public float yaw; }      // ttwieo는 뛰어내리기, yaw는 손 뻗을 쪽
    public float sil = .6f, geup = .5f; readonly System.Random rd; float R(float a, float b) => a + (float)rd.NextDouble() * (b - a); public KkokMeori(int ssi, float sil, float geup) { rd = new System.Random(ssi); this.sil = sil; this.geup = geup; }
    // 네모 둘레를 0~8로 잰 자리
    public static float U(Vector2 q) { float x = q.x, y = q.y; if (Mathf.Abs(x) < .001f && Mathf.Abs(y) < .001f) return 0; if (Mathf.Abs(x) >= Mathf.Abs(y)) { float k = y / Mathf.Abs(x); return x > 0 ? Mathf.Repeat(k, 8) : 4 - k; } else { float k = x / Mathf.Abs(y); return y > 0 ? 2 - k : 6 + k; } }
    public static Vector2 Q(float u, float r) { u = Mathf.Repeat(u, 8); return u < 1 ? new Vector2(r, u * r) : u < 3 ? new Vector2((2 - u) * r, r) : u < 5 ? new Vector2(-r, (4 - u) * r) : u < 7 ? new Vector2((u - 6) * r, -r) : new Vector2(r, (u - 8) * r); }
    public static float DU(float a, float b) { float d = Mathf.Repeat(b - a, 8); return d > 4 ? d - 8 : d; } public static Vector2 C => new Vector2(KkokRule.Jari.x, KkokRule.Jari.z); public static float Ga(int dan) => dan < 0 ? 1.62f : dan >= 2 ? 0 : (KkokRule.An[dan] + KkokRule.Ban[dan]) / 2;
    // 술래가 거기까지 오는 데 걸리는 초. 어림
    public static float Cho(KkokRule.Saram a, int dan, float u, float r, float v) { float us = U(a.P - C); int l = Mathf.Clamp(a.dan == KkokRule.Ttan ? -1 : a.dan, -1, 2); float t = 0; if (l < dan) for (int i = l + 1; i <= dan; i++) t += i == 2 ? 1.1f : 1.35f; else if (l > dan) t += .55f * (l - dan) + .2f; float m = l < 0 && dan < 0 ? 3.1f : v; return t + Mathf.Abs(DU(us, u)) * Mathf.Max(.45f, r) / m; }

    float nal, wait, ban, mok; int nalD = -9; float nalU; bool gal; int apSul = -9; float ttae;
    public Tteut Ae(KkokRule r, KkokRule.Saram me, float dt)
    {
        var o = new Tteut { dan = me.dan, p = me.P, gaman = true }; var su = r.Sul; if (su == null) return o; var q = me.P - C; float u = U(q), us = U(su.P - C), d = (me.P - su.P).magnitude, dy = Mathf.Abs(me.p.y - su.p.y), du = DU(us, u); bool dah = dy < KkokRule.Nop; int l = Mathf.Clamp(me.dan == KkokRule.Ttan ? -1 : me.dan, -1, 2);
        nal -= dt; wait -= dt; ttae -= dt; if (apSul != r.sul) { apSul = r.sul; nal = 0; wait = R(.15f, .5f); } float meom = r.se + Mathf.Max(0, r.hwi);      // 술래가 묶여 있는 초
        void Ga_(int dan, float uu, bool run) { o.dan = dan; o.p = C + Q(uu, Ga(dan)); o.run = run; o.gaman = false; }
        float cho = Cho(su, l, u, Ga(l), 2.1f) + meom; bool wi = d < 1.05f && dah && meom < .25f || cho < Mathf.Lerp(.55f, .95f, sil) && me.boho < .3f; ban = wi ? ban + dt : Mathf.Max(0, ban - dt * 2); bool al = ban > Mathf.Lerp(.34f, .10f, sil);      // 알아채는 데 걸리는 초
        // 도망. 갈 만한 데를 몇 개 보고 술래가 제일 늦게 오는 데로
        void Dom() { if (nal <= 0 || nalD == me.dan && Mathf.Abs(DU(u, nalU)) < .3f) { nal = R(.45f, .8f); float top = -99; for (int dn = Mathf.Max(-1, l - 1); dn <= Mathf.Min(1, l + 1); dn++) for (int i = 0; i < 8; i++) { float uu = u + i - 4, ga = Mathf.Abs(DU(u, uu)) * Mathf.Max(.45f, Ga(l)) / (l < 0 ? 3.1f : 2.0f) + (dn > l ? 1.35f : dn < l ? .5f : 0), s = Mathf.Min(3.5f, Cho(su, dn, uu, Ga(dn), 2.1f) + meom) - ga * .55f + R(0, .5f) * (1.2f - sil); float w = DU(u, uu); if (w * -Mathf.Sign(du) > .4f && Mathf.Abs(DU(u, us)) < Mathf.Abs(w) + .3f && dah && dn == l) s -= 2.5f; if (dn > l && dah && d < 1.3f) s -= 1.6f; if (dn < 0 && me.ttang > 1) s -= 2; if (dn < 0) s -= .5f; if (s > top) { top = s; nalD = dn; nalU = uu; } } } o.ttwieo = nalD < l; Ga_(nalD, nalU, true); }
        if (l == KkokRule.Kkok)
        {
            // 꼭대기. 코앞이면 두 배라 얼마나 버티나가 그 애 배짱
            float na = KkokRule.Goal - me.jeom; bool dan1 = su.dan >= 1 && su.dan <= 2; float beo = Mathf.Lerp(1.06f, .80f, geup); if (meom < .25f && dan1 && (d < beo || r.deop >= 0 && d < 1.3f) && al && na > .8f) { nal = .6f; nalU = us + 4 + R(-.8f, .8f); nalD = R(0, 1) < .55f ? -1 : 1; } if (nal > 0 && nalD < 2 && (d < 1.5f || nalD < 0)) { o.ttwieo = nalD < 0; Ga_(nalD, nalU, true); return o; } return o;
        }
        if (nal > 0 && nalD != l && (l < 0 || d < 2)) { Dom(); return o; } if (al) { Dom(); return o; }
        if (l < 0) { float best = u, top = -9; for (int i = -2; i <= 2; i++) { float s = Cho(su, 0, u + i, 1.1f, 2.1f) - Mathf.Abs(i) * .35f; if (s > top) { top = s; best = u + i; } } Ga_(0, best, true); return o; }
        // 꼭대기가 비었거나 곧 비겠으면 올라감
        bool cha = r.dae >= 0; foreach (var x in r.da) if (x != me && x.dan == KkokRule.Kkok) cha = true; float na2 = (l == 1 ? 1.1f : 2.6f) + Mathf.Abs(DU(u, us + 4)) * .2f, neo = Cho(su, 1, u, .6f, 2.1f) + meom; if (!cha && me.boho > 1) neo += 1.5f; if (!cha && neo > na2 + Mathf.Lerp(1.6f, -.1f, geup)) gal = true; if (cha || neo < na2 * .5f) gal = false; if (gal) { Ga_(l + 1, u, true); return o; }
        // 술래 반대쪽 한 단 아래나 가운데 단에서 틈을 봄
        mok -= dt; if (mok > 0) return o; int want = su.dan == 1 ? R(0, 1) < .5f ? 0 : 1 : 1; if (ttae < 0) { ttae = R(1.2f, 2.5f); nalD = want; } if (Mathf.Abs(du) < 2.6f && dah && d < 2.1f) { Ga_(l, us + (du >= 0 ? 3.4f : -3.4f), d < 1.6f); return o; } if (nalD is 0 or 1 && nalD != l && cho > 2.2f) { Ga_(nalD, u, false); return o; } mok = R(.1f, .4f); return o;
    }

    // ── 술래 ── 제일 빨리 닿는 애. 꼭대기에 있거나 점수가 많으면 더 노림. 한참 못 잡으면 바꿈
    int prey = -1; float pick, tail, dir, dirT, sul_;
    public int Prey => prey;
    public Tteut Sul_(KkokRule r, KkokRule.Saram me, float dt)
    {
        var o = new Tteut { dan = me.dan, p = me.P, gaman = true, yaw = me.yaw }; if (r.Sene) { prey = -1; pick = tail = 0; return o; } var q = me.P - C; float u = U(q); int l = Mathf.Clamp(me.dan == KkokRule.Ttan ? -1 : me.dan, -1, 2); pick -= dt; tail += dt; dirT -= dt; if (r.hwi > .1f) return o;
        if (pick <= 0 || r.Of(prey) == null || r.Of(prey).boho > .5f) { int was = prey; pick = R(.3f, .6f); float top = 99; foreach (var s in r.da) { if (s == me || s.boho > .6f) continue; int dn = Mathf.Clamp(s.dan == KkokRule.Ttan ? -1 : s.dan, -1, 2); float c = Cho(me, Mathf.Min(dn, 1), U(s.P - C), Ga(Mathf.Min(1, dn)), 2.1f) - (s.dan == KkokRule.Kkok ? 1.1f : 0) - s.jeom * .03f - (s.id == was ? .5f : 0) + (s.id == was && tail > 6 ? 3 : 0); if (c < top) { top = c; prey = s.id; } } if (prey != was) tail = 0; }
        var z = r.Of(prey); if (z == null) return o; var to = z.P - me.P; float d = to.magnitude; if (d > .05f) o.yaw = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg; int pd = Mathf.Clamp(z.dan == KkokRule.Ttan ? -1 : z.dan, -1, 2), g = Mathf.Min(pd, 1); bool dah = Mathf.Abs(z.p.y - me.p.y) < KkokRule.Nop;
        if (d < Mathf.Lerp(.80f, .90f, sil) && dah && z.boho < .1f) { sul_ += dt; if (sul_ > Mathf.Lerp(.24f, .07f, sil)) { o.deop = true; sul_ = 0; } } else sul_ = 0;
        float uz = U(z.P - C), du = DU(u, uz); void Ga_(int dan, float uu, bool run) { o.dan = dan; o.p = C + Q(uu, Ga(dan)); o.run = run; o.gaman = false; o.ttwieo = dan < l; }
        if (g != l) { if (g > l && Mathf.Abs(du) > 1.5f && l >= 0) Ga_(l, uz, true); else Ga_(g, l < 0 ? uz : u, true); return o; }
        // 같은 단이면 짧은 쪽으로. 한참 돌기만 하면 반대로 꺾음
        if (dirT <= 0) { dirT = R(.8f, 2.2f); dir = Mathf.Abs(du) > 2.8f && R(0, 1) < .5f ? -Mathf.Sign(du) : Mathf.Sign(du); } if (Mathf.Abs(du) < 2.2f) dir = Mathf.Sign(du); Ga_(l, Mathf.Abs(du) < .5f ? uz : u + dir * Mathf.Min(1.5f, Mathf.Abs(du)), true); if (d < .9f && dah) o.p = z.P; return o;
    }
}
