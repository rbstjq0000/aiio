using System.Collections.Generic;
using UnityEngine;

// 꼭대기 대장 규칙. 둘부터 여덟까지. 네 귀퉁이 땅에서 한꺼번에 시작해서, 꼭대기 한 자리에 버틴 만큼 점수. 술래는 없고 누구나 서로 발목을 잡아 끌어내림
// 오르기: 왼쪽 단추랑 오른쪽 단추로 손을 번갈아 짚음. 앞 손이 봉에 닿는 때에 맞추면 점점 빨라지고, 서두르면 미끌
// 잡기: 손 닿는 데 발목이 있을 때 단추를 꾹. 잡힌 애는 A D로 버티고, 안 기울었을 때 잡힌 쪽 단추를 누르면 발을 털어 냄. 잡힌 채로 버티는 꼭대기는 두 배
// 몸은 안 움직임. 자리(p, dan)는 밖에서 적어 줌. 제 몸에 걸리는 셈은 Na, 점수는 Jeomsu. 혼자 하는 판(KkokPan.cs), 동네(Iyagi/DongKkok.cs), 숫자 재기(unity/kkok/Lab.cs)가 같이 씀
public class KkokRule
{
    // 정글짐. 아래 단부터 서는 데 바깥 반 폭, 안쪽에 못 서는 반 폭, 발 디디는 높이, 그 단에 오르려면 손을 몇 번 짚나. 모양은 Gigu.Nori랑 같아야 함
    public static Vector3 Jari = new Vector3(10.4f, 0, 1.6f); public static readonly float[] Ban = { 1.66f, 1.18f, .70f, .22f }, An = { 1.35f, .87f, .39f, 0 }, Nopi = { .917f, 1.817f, 2.267f, 2.717f }; public static readonly int[] Son = { 4, 4, 2, 2 };
    public const int Kkok = 3, Ttang = -1, Ttan = 9;      // 꼭대기 단, 땅, 정글짐 말고 딴 기구
    public static float Goal = 30, Len = 120, SeT = 3, Ppaet = 5;      // 몇 점 먼저, 제일 길게, 처음 세는 초, 끌어내리면 가져오는 점수
    public static float SonT = .40f, SonM = .27f, Ppareum = .035f, Iljjik = .72f, Neut = 1.30f, MikkT = .42f;      // 손 한 번에 드는 초, 제일 빠를 때, 박자 맞출 때마다 줄어드는 초, 이보다 일찍 누르면 미끌(몫), 이보다 늦으면 박자가 끊김, 미끄러지고 멈칫
    public static float GgukT = .11f, JapT = 2.6f, JapC = 1.0f, TeolC = .95f, BohoT = 1.3f, TteolT = .9f;      // 꾹 누른 것으로 치는 초, 한 번에 잡고 있는 초, 놓고 나서 쉬는 초, 털려서 휘청, 풀려난 애 봐주는 초, 떨어지고 멈칫
    public static float GiK = 2.8f, GiJap = .9f, GiDang = 3.6f, GiA = 6.8f, GiD = 1.9f, GiNa = .55f, GiNaT = .14f, TeolGi = .34f, TeolN = .7f, TeolH = 1.2f;      // 기우는 대로 더 기움, 잡은 애 하나마다 더, 당기는 힘, 버티는 힘, 눅임, 꼭대기에서 저절로 흔들림, 오래 있을수록 더, 이만큼 안쪽이어야 털림, 잡히고 이 초가 지나야 털림, 한 발을 들어서 흔들리는 만큼

    public struct Nul { public bool c0, c1, h0, h1; public float gyun; public bool C(int i) => i == 0 ? c0 : c1; public bool H(int i) => i == 0 ? h0 : h1; }      // 막 누름, 누르고 있음, 버티는 쪽(-1 왼쪽, 1 오른쪽). 0이 왼손
    public class Saram
    {
        public int id, dan = Ttang, jab, jabH, tteol; public float jeom, dae, boho, yaw; public Vector3 p; public bool namNom, du; public int Jeom => (int)(jeom + .001f); public Vector2 P => new Vector2(p.x, p.z);      // jab 끌어내린 수, jabH 끌려 내려온 수, tteol 혼자 떨어진 수, du 지금 두 배
        public float gi, giV, mot, daeT; public int an = -1; public float sT = 9, sD = .4f, mikk; public int combo, sonN;      // 기운 만큼(±1이면 떨어짐), 멈칫하는 초, 이번에 꼭대기에 있은 초. an 마지막에 짚은 손, sT 짚기 시작하고 지난 초, sonN 다 짚은 수(단이 바뀌면 0)
        public int nu = -1, nuS, nuB, bom = -1, bomS; public float nuT, swi, bomT; public readonly int[] jap = { -1, -1 }; public float japT;      // nu는 내가 잡은 애(nuS 내 손, nuB 그 애 발). bom은 아직 꾹 누를지 보는 중. jap은 내 왼발, 오른발을 잡은 애
        public bool Japhim => jap[0] >= 0 || jap[1] >= 0; internal float no, noT, mem;
    }
    // k 0 손 짚음(n 손, wi 박자), 1 미끌, 2 발목 잡음(wi 잡힌 애, n 발), 3 놓음(wi), 4 털어 냄(id 턴 애, wi 털린 애), 5 떨어짐(wi 끌어내린 애, n 뺏은 점수), 6 점수(n), 7 꼭대기에 올라섬, 8 끝(id 이긴 애), 9 셈(n), 10 땅!, 11 털다가 더 기움
    public struct Il { public byte k; public int id, wi, n; public Vector3 p; }
    public System.Func<Saram, Saram, int> Bal;      // 어느 발이 가까운가
    public readonly List<Saram> da = new List<Saram>(); public readonly List<Il> il = new List<Il>(); public int igin = -1, dae = -1; public float se, t; public bool kkeut; int seN; public Saram Of(int id) { foreach (var s in da) if (s.id == id) return s; return null; }
    void Al(byte k, Saram s, int wi = -1, int n = 0) => il.Add(new Il { k = k, id = s != null ? s.id : -1, wi = wi, n = n, p = s != null ? s.p : Jari });
    public bool Sene => se > 0;
    public void Sijak() { se = SeT; seN = 0; t = 0; kkeut = false; igin = dae = -1; foreach (var s in da) { s.jeom = s.dae = s.boho = s.gi = s.giV = s.mot = s.daeT = s.mikk = s.swi = 0; s.jab = s.jabH = s.tteol = s.combo = s.sonN = 0; s.an = s.nu = s.bom = s.jap[0] = s.jap[1] = -1; s.sT = 9; } }

    // 손 닿는 데 발목이 있나. a의 발밑이랑 b의 발밑으로 잼
    public static bool Dah(Vector3 a, Vector3 b) { float y = b.y - a.y, d = new Vector2(a.x - b.x, a.z - b.z).magnitude; return y > .22f && y < 1.22f && d < (y < .62f ? .66f : .56f); }
    public Saram Apgi(Saram s) { Saram o = null; float m = 9; foreach (var z in da) { if (z == s || z.boho > 0 || z.namNom || z.dan == Ttang || z.mot > 0 || z.jap[0] >= 0 && z.jap[1] >= 0 || !Dah(s.p, z.p)) continue; float d = (z.p - s.p).magnitude; if (d < m) { m = d; o = z; } } return o; }

    // ── 제 몸에 걸리는 셈 ── orl은 지금 짚고 오를 데가 있나(벽에 붙었거나 벽이 코앞). 돌아오는 값은 막 짚은 손(없으면 -1)
    public int Na(Saram s, Nul u, bool orl, float dt)
    {
        if (kkeut || Sene) return -1; int o = -1; s.sT += dt; s.boho = Mathf.Max(0, s.boho - dt); s.swi = Mathf.Max(0, s.swi - dt); s.mikk = Mathf.Max(0, s.mikk - dt); if (s.mot > 0) { s.mot -= dt; s.gi = Mathf.MoveTowards(s.gi, 0, dt * 2); s.giV = 0; if (s.nu >= 0) Noh(s, false); s.bom = -1; return -1; }
        // 잡고 있는 중
        if (s.nu >= 0) { var z = Of(s.nu); s.nuT += dt; if (z == null || !u.H(s.nuS) || s.nuT > JapT || z.jap[s.nuB] != s.id || (z.p - s.p).magnitude > 1.7f || s.Japhim) Noh(s, s.nuT > JapT); }
        Gyun(s, u.gyun, dt); if (s.mot > 0) return -1;
        // 잡혔으면 단추는 발 털기
        if (s.Japhim) { s.bom = -1; for (int i = 0; i < 2; i++) if (u.C(i)) { if (s.jap[i] >= 0 && Mathf.Abs(s.gi) < TeolGi && s.japT > TeolN) { s.giV += (i == 0 ? 1 : -1) * TeolH; int w = s.jap[i]; s.jap[i] = -1; if (!s.Japhim) s.boho = BohoT; Al(4, s, w, i); } else { s.giV += .9f * (Mathf.Abs(s.gi) > .05f ? Mathf.Sign(s.gi) : i == 0 ? -1 : 1); Al(11, s, -1, i); } } return -1; }
        // 꾹 누르나 보는 중. 금방 떼면 그냥 짚은 것
        if (s.bom >= 0) { s.bomT += dt; var z = Of(s.bom); bool gguk = u.H(s.bomS); if (!gguk) { s.bom = -1; if (orl) o = Jip(s, s.bomS); } else if (s.bomT >= GgukT) { s.bom = -1; if (z != null && Dah(s.p, z.p) && z.boho <= 0) { int ba = Bal?.Invoke(s, z) ?? s.bomS; if (z.jap[ba] >= 0) ba = 1 - ba; if (z.jap[ba] < 0) { s.nu = z.id; s.nuS = s.bomS; s.nuB = ba; s.nuT = 0; s.combo = 0; Jap(s, z, ba); Al(2, s, z.id, ba); } } else if (orl) o = Jip(s, s.bomS); } return o; }
        if (s.nu >= 0) return -1; for (int i = 0; i < 2; i++) if (u.C(i)) { var z = s.swi <= 0 ? Apgi(s) : null; if (z != null) { s.bom = z.id; s.bomS = i; s.bomT = 0; } else if (orl) o = Jip(s, i); break; } return o;
    }
    public static void Jap(Saram s, Saram z, int ba) { if (!z.Japhim) z.japT = 0; z.jap[ba] = s.id; }
    void Noh(Saram s, bool jichim) { var z = Of(s.nu); int w = s.nu; s.nu = -1; s.swi = jichim ? JapC : JapC * .5f; if (z != null) for (int i = 0; i < 2; i++) if (z.jap[i] == s.id) { z.jap[i] = -1; if (!z.Japhim) z.boho = Mathf.Max(z.boho, BohoT * .6f); } Al(3, s, w); }
    // 털림. 잡고 있던 쪽이 휘청
    public void Teollim(Saram s) { s.nu = -1; s.swi = JapC; s.mot = TeolC; s.combo = 0; }
    int Jip(Saram s, int i)
    {
        if (s.dan == Kkok || s.mikk > 0) return -1; float r = s.sT / s.sD; if (s.an == i && r < 1.6f) return -1; if (r < Iljjik) { s.mikk = MikkT; s.combo = 0; s.sT = 9; Al(1, s, -1, i); return -1; } s.combo = r < Neut && s.an >= 0 ? s.combo + 1 : 0; s.an = i; s.sT = 0; s.sD = Mathf.Max(SonM, SonT - Ppareum * s.combo); Al(0, s, s.combo, i); return i;
    }
    void Gyun(Saram s, float g, float dt)
    {
        bool wi = s.dan == Kkok; s.daeT = wi ? s.daeT + dt : 0; if (!s.Japhim && !wi) { s.gi = Mathf.MoveTowards(s.gi, 0, dt * 2.5f); s.giV = 0; return; } s.japT += dt; int n = (s.jap[0] >= 0 ? 1 : 0) + (s.jap[1] >= 0 ? 1 : 0); float him = ((s.jap[1] >= 0 ? 1 : 0) - (s.jap[0] >= 0 ? 1 : 0)) * GiDang * Mathf.Clamp01(s.japT * 4);
        s.noT -= dt; if (s.noT <= 0) { s.noT = .35f + .5f * Mathf.Abs(Mathf.Sin(s.id * 7.1f + t * 3.3f)); s.no = Mathf.Sin(s.id * 12.9f + t * 5.7f + s.daeT * 1.3f) > 0 ? 1 : -1; } float na = wi ? GiNa + GiNaT * Mathf.Min(14, s.daeT) : 0; if (n == 2) na += .5f;
        s.giV += ((GiK * (wi || n > 0 ? 1 : 0) + GiJap * n) * s.gi + him + s.no * na + g * GiA - GiD * s.giV) * dt; s.gi += s.giV * dt; if (Mathf.Abs(s.gi) < 1) return; int w = s.jap[s.gi > 0 ? 1 : 0] >= 0 ? s.jap[s.gi > 0 ? 1 : 0] : s.jap[0] >= 0 ? s.jap[0] : s.jap[1]; Al(5, s, w, 0); Tteol(s);
    }
    public void Tteol(Saram s) { for (int i = 0; i < 2; i++) { var z = Of(s.jap[i]); if (z != null && z.nu == s.id) { z.nu = -1; z.swi = .25f; } s.jap[i] = -1; } s.mot = TteolT; s.boho = TteolT + BohoT; s.combo = 0; s.giV = 0; s.sT = 9; s.an = -1; }
    // 끌어내린 애가 가져오는 점수. 꼭대기에 있던 애한테서만
    public int Ppaetgi(Saram z, Saram by, bool wi) { if (by != null) { by.jab++; z.jabH++; } else z.tteol++; int n = by != null && wi ? Mathf.Min(z.Jeom, (int)Ppaet) : 0; z.jeom -= n; if (by != null) by.jeom += n; if (by != null && by.jeom >= Goal) Iginda(by); return n; }
    void Iginda(Saram s) { if (kkeut) return; kkeut = true; igin = s.id; Al(8, s); }

    // ── 점수 ── 꼭대기에 선 애가 초마다 하나, 누가 매달려 있으면 둘
    public void Jeomsu(float dt)
    {
        if (kkeut) return; if (se > 0) { int n = Mathf.Min(3, (int)((SeT - se) / SeT * 3) + 1); if (n != seN) { seN = n; Al(9, null, -1, n); } se -= dt; if (se <= 0) { se = 0; Al(10, null); } return; } t += dt; int d0 = dae; dae = -1;
        foreach (var s in da) { s.du = false; if (s.dan != Kkok || dae >= 0 || s.mot > 0) continue; dae = s.id; if (d0 != s.id) Al(7, s); s.dae += dt; s.du = s.Japhim; int a = s.Jeom; s.jeom += dt * (s.du ? 2 : 1); if (s.Jeom != a) Al(6, s, -1, s.Jeom); if (s.jeom >= Goal) { Iginda(s); return; } }
        if (t >= Len) { kkeut = true; Al(8, null); }
    }
    public void Ppaegi(int id) { var s = Of(id); if (s == null) return; if (s.nu >= 0) Noh(s, false); Tteol(s); da.Remove(s); }
    public List<Saram> Sunwi() { var l = new List<Saram>(da); l.Sort((a, b) => a.id == igin ? -1 : b.id == igin ? 1 : a.Jeom != b.Jeom ? b.Jeom - a.Jeom : a.jabH != b.jabH ? a.jabH - b.jabH : a.id - b.id); return l; }
}

// 애들 머리. 갈 자리랑 누를 단추를 내놓음. 몸은 부르는 쪽이 움직임
public class KkokMeori
{
    public struct Tteut { public int dan; public Vector2 p; public bool run, ttwieo, gaman; public KkokRule.Nul nul; }      // dan은 가려는 단(위면 짚고 오름), p는 그 단에서 설 자리, ttwieo는 뛰어내리기
    public float sil = .6f, geup = .5f; readonly System.Random rd; float R(float a, float b) => a + (float)rd.NextDouble() * (b - a); float Gs() => R(-1, 1) * .5f + R(-1, 1) * .5f; public KkokMeori(int ssi, float sil, float geup) { rd = new System.Random(ssi); this.sil = sil; this.geup = geup; }
    // 네모 둘레를 0~8로 잰 자리. 귀퉁이가 홀수
    public static float U(Vector2 q) { float x = q.x, y = q.y; if (Mathf.Abs(x) < .001f && Mathf.Abs(y) < .001f) return 0; if (Mathf.Abs(x) >= Mathf.Abs(y)) { float k = y / Mathf.Abs(x); return x > 0 ? Mathf.Repeat(k, 8) : 4 - k; } else { float k = x / Mathf.Abs(y); return y > 0 ? 2 - k : 6 + k; } }
    public static Vector2 Q(float u, float r) { u = Mathf.Repeat(u, 8); return u < 1 ? new Vector2(r, u * r) : u < 3 ? new Vector2((2 - u) * r, r) : u < 5 ? new Vector2(-r, (4 - u) * r) : u < 7 ? new Vector2((u - 6) * r, -r) : new Vector2(r, (u - 8) * r); }
    public static float DU(float a, float b) { float d = Mathf.Repeat(b - a, 8); return d > 4 ? d - 8 : d; } public static Vector2 C => new Vector2(KkokRule.Jari.x, KkokRule.Jari.z); public static float Ga(int dan) => dan < 0 ? KkokRule.Ban[0] + .44f : dan >= KkokRule.Kkok ? 0 : (KkokRule.An[dan] + KkokRule.Ban[dan]) / 2;
    // 처음 서는 자리. 넷까지는 귀퉁이 옆, 다섯부터는 그 사이
    public static float Ssijak(int i) => i < 4 ? i * 2 + 5.45f : (i - 4) * 2 + 6.2f;

    float makT, jip = 1, giB, giVB, wait, teol = -1, norimT, pick; int norim = -1, bP = -1; float yeolU = -1, yeolT, nolT; bool dae; float daeT; readonly float[] dwi = new float[24]; int dwiN; float dwiT;
    public int Norim => norim;
    public Tteut Hae(KkokRule r, KkokRule.Saram me, float dt)
    {
        var o = new Tteut { dan = me.dan, p = me.P, gaman = true }; if (r.Sene || r.kkeut || me.mot > 0) { teol = -1; return o; } var q = me.P - C; float u = U(q); int l = me.dan == KkokRule.Ttan ? -1 : Mathf.Clamp(me.dan, -1, KkokRule.Kkok); wait -= dt; norimT -= dt; pick -= dt; yeolT -= dt; nolT -= dt;
        // 기운 건 조금 늦게 앎
        dwiT += dt; while (dwiT > .02f) { dwiT -= .02f; dwi[dwiN++ % dwi.Length] = me.gi; } int late = Mathf.RoundToInt(Mathf.Lerp(19, 10, sil)); float x0 = dwi[((dwiN - 1 - late) % dwi.Length + dwi.Length) % dwi.Length], x1 = dwi[((dwiN - 4 - late) % dwi.Length + dwi.Length) % dwi.Length]; float ap = x0 + (x0 - x1) / .06f * Mathf.Lerp(.14f, .36f, sil); bool deul = me.Japhim; 
        if (deul || l == KkokRule.Kkok) { float du = Mathf.Lerp(.20f, .09f, sil); if (bP == 0 || ap * bP > -.02f) bP = Mathf.Abs(ap) > du ? ap > 0 ? -1 : 1 : 0; o.nul.gyun = bP; } else bP = 0;
        if (deul) { if (teol < 0) teol = KkokRule.TeolN + R(.05f, .45f) + (1 - sil) * R(0, .9f); teol -= dt; if (teol <= 0) { teol = R(.22f, .5f) + (1 - sil) * .4f; int i = me.jap[0] >= 0 ? 0 : 1; if (R(0, 1) < (1 - sil) * .25f) i = 1 - i; if (Mathf.Abs(x0) < KkokRule.TeolGi * Mathf.Lerp(1.25f, .8f, sil)) { if (i == 0) o.nul.c0 = true; else o.nul.c1 = true; } } return o; }
        teol = -1; if (me.nu >= 0) { if (me.nuS == 0) o.nul.h0 = true; else o.nul.h1 = true; return o; } if (me.bom >= 0) { if (me.bomS == 0) o.nul.h0 = dae; else o.nul.h1 = dae; return o; }
        void Nureo(int i, bool gguk) { dae = gguk; if (i == 0) { o.nul.c0 = true; o.nul.h0 = true; } else { o.nul.c1 = true; o.nul.h1 = true; } }
        if (l == KkokRule.Kkok) return o;
        // 손 닿는 데 누가 있으면 잡을까. 꼭대기에 있는 애는 거의 늘, 지나가는 애는 성질대로
        var z = me.swi <= 0 ? r.Apgi(me) : null; if (z != null && wait <= 0) { bool wi = z.dan == KkokRule.Kkok; if (norim != z.id) { norim = z.id; norimT = wi ? R(.15f, .5f) + (1 - sil) * .3f : R(.1f, .4f); nolT = R(0, 1) < (wi ? .97f : .12f + .55f * geup) ? 0 : 2; } if (nolT <= 0 && norimT <= 0) { Nureo(R(0, 1) < .5f ? 0 : 1, true); wait = R(.5f, .9f); norim = -1; return o; } } else if (z == null) norim = -1;
        // 위가 찼으면 그 밑에서 잡을 데로, 비었으면 올라감. 사람 없는 줄을 고름
        KkokRule.Saram wang = null; foreach (var s in r.da) if (s != me && s.dan == KkokRule.Kkok) wang = s; bool cha = wang != null; int go = Mathf.Min(KkokRule.Kkok, l + 1); if (cha && l == KkokRule.Kkok - 1) { float Gau(float v) { float sd = Mathf.Round(Mathf.Repeat(v, 8) / 2) * 2; return sd + Mathf.Clamp(DU(sd, v), -.5f, .5f); } /* 귀퉁이에서는 손이 안 닿음 */ if (!KkokRule.Dah(me.p, wang.p)) { /* 앞에 애가 막고 있으면 딴 쪽으로 돌아감 */ makT += dt; if (makT > 1.1f) { makT = -1.6f; yeolU = Gau(u + (R(0, 1) < .5f ? -1 : 1) * R(1.3f, 3)); } o.dan = l; o.p = C + Q(makT < 0 ? yeolU : Gau(u), Ga(l)); o.gaman = false; o.run = true; } else if (pick <= 0) { makT = 0; pick = R(.8f, 2); yeolU = Gau(u + R(-1.4f, 1.4f)); } if (yeolU >= 0 && pick > .6f) { o.dan = l; o.p = C + Q(yeolU, Ga(l)); o.gaman = false; } return o; }
        if (yeolT <= 0) { yeolT = R(.6f, 1.4f); float top = -99; for (int i = -3; i <= 3; i++) { float uu = u + i * .5f, s = -Mathf.Abs(i) * .5f; foreach (var x in r.da) { if (x == me || x.dan == KkokRule.Ttang && l >= 0) continue; float dd = Mathf.Abs(DU(U(x.P - C), uu)) * Mathf.Max(.5f, Ga(Mathf.Max(0, l))), dy = x.p.y - me.p.y; if (dy > -.2f && dy < 1.3f && dd < .6f) s -= (.6f - dd) * 5; } s += R(0, .3f); if (s > top) { top = s; yeolU = uu; } } }
        // 벽 가운데 쪽으로. 귀퉁이 밖은 못 탐
        float side = Mathf.Round(Mathf.Repeat(yeolU, 8) / 2) * 2, na = KkokRule.Ban[go] / Mathf.Max(.3f, Ga(l)) * .8f, eu = side + Mathf.Clamp(DU(side, yeolU), -na, na); float off = Mathf.Abs(DU(u, eu)) * Mathf.Max(.4f, Ga(l)); o.dan = go; o.p = C + Q(eu, Ga(l)); o.gaman = false; o.run = true;
        // 짚는 박자. 못하는 애는 들쭉날쭉
        if (me.sonN > 0 || off < .22f) { float rr = me.sT / me.sD; if (me.mikk <= 0 && rr >= jip) { jip = Mathf.Max(.5f, 1.0f + Gs() * Mathf.Lerp(.95f, .30f, sil) + (1 - sil) * .12f); Nureo(me.an == 0 ? 1 : 0, false); } } return o;
    }
}
