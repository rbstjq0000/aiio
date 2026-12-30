using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Q = Ttwigi.TamNol;

// 이어달리기. 나는 마지막 주자. 지혜한테 바통을 받아 앞서간 덕배를 따라잡고 결승 테이프까지 감
// 손짓은 하나. 마우스를 좌우로 흔드는 게 곧 팔 흔들기고, 방향이 바뀔 때마다 한 걸음. 옆에서 보니까 화면 속 팔이 마우스랑 똑같이 감
// 빠르기마다 맞는 박자가 있음. 처음엔 크고 느리게, 붙는 대로 빨라져야 더 붙음. 너무 빨리 흔들면 발이 헛돌고, 느리면 힘이 빠지고, 갑자기 어긋나면 발이 꼬임
// 몸은 사람이 만든 달리기를 손이 간 만큼 돌린 것. 디딘 발은 땅에 붙여 둠. 손짓 기준은 docs/손짓.md
public class Ieo : Undong
{
    public static float hard = .18f; protected override int Goal => 1;
    protected override string[] Hello => new[] { "내가 마지막이야.", "바통 떨어뜨리면 너네 반 다 운다." }; protected override string[] Again => new[] { "바통이 미끄러웠어.", "나 마지막에 신발 벗겨질 뻔했거든? 다시 해." };
    // 만지면서 맞출 숫자. 한 걸음 힘, 빠지는 힘, 카메라 각도랑 거리랑 화각, 바통 받는 데. mak은 시험(1 막 흔드는 손, 2 누르고만 있는 손, 3 너무 일찍 뛰고 손을 세웠다가 박자를 갑자기 반토막 내는 손)
    public static float him_ = 1.02f, kkeul = .30f, gak = 22, meol = 2.85f, hwa = 45, S0 = 33.5f; public static int mak;
    static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float Il(float a, float b, float x) => Mathf.InverseLerp(a, b, x);

    // ── 소리 ──
    static AudioClip Tak => Sfx.New("바통 탁", .2f, (t, r) => (Mathf.Sin(6.2832f * 980 * t) * .5f + Mathf.Sin(6.2832f * 1570 * t) * .3f) * Mathf.Exp(-t * 44) + ((float)r.NextDouble() - .5f) * .7f * Mathf.Exp(-t * 120));
    static float hn; static AudioClip Huk => Sfx.New("이어 헉헉", .42f, (t, r) => { hn += ((float)r.NextDouble() * 2 - 1 - hn) * .22f; return hn * (t < .18f ? Mathf.Sin(t / .18f * Mathf.PI) : .7f * Mathf.Sin(Mathf.Clamp01((t - .22f) / .20f) * Mathf.PI)) * .8f; });

    // 뛰는 애 하나
    class Rn
    {
        public Kid k; public NolMom m; public bool na, jeo, swim; public Vector2 p, way; public readonly Sn[] h = new Sn[2]; public Tti tti;      // jeo는 저절로 뛰는 애(앞 주자, 들어온 다음)
        public float s, off, v, vg, jq, acc, vWas, time = -1, gyeol = 9;      // 온 길, 안쪽 금에서 바깥으로, 빠르기, 땅에서 간 빠르기, 아직 덜 나온 힘
        public float a = -.3f, db = 1, far, back, T, Tp, avg = .30f, swi = 9; public int dir, N;      // a는 카메라 쪽 팔이 앞으로 간 만큼(-1~1). far 이번에 그은 길이, back 되돌아간 만큼, T 이번 걸음에 걸린 시간, avg 늘 긋는 길이, swi 손이 쉰 시간
        public float q = 1, mi, miT, pung, pungT, pungU, jal, nal, him = 1; public int kko; public float heot;      // q 맞는 박자의 몇 배인가, mi 발이 헛도는 만큼, pung 팔이 풍차가 된 만큼, jal 잘 맞은 걸음이 이어진 수, him 힘 몫
        public float U, Ub, Ud, sc = .2f, act, jeong; public readonly bool[] on = new bool[2]; public readonly Vector3[] mot = new Vector3[2], eo = new Vector3[2]; public int bal = -9;      // U 다리가 도는 자리, Ub 이번 걸음이 시작한 자리, sc 보폭, jeong 급히 서는 만큼
        public float bi, biIn, biD = 1, dw, ap, apT, dol, dolT, gas, top, yeop, tw, deul, nol; public Chul le, ba, hy, no; public Vh vh = new Vh(); public string eol = "";      // bi 휘청, dw 뒤로 뻗은 손, ap 앞으로 내민 손, dol 뒤돌아봄, gas 가슴 내밀기, yeop 다 뛴 애가 비켜 갈 데, tw 몸을 더 돌린 만큼, deul 바통을 세워 든 만큼, nol 놀란 얼굴 남은 시간
    }
    class Vh { public float th, f = 2.2f, er = 1, am = .30f, bias = 1, wob, wobT; public int n; }      // 딴 애들 손. 사람처럼 조금 늦고 조금 틀림
    class Bt { public Transform t; public Rn r, old; public float u = 1; }      // 바통. u는 손에서 손으로 넘어간 만큼

    readonly List<Rn> all = new List<Rn>(); Rn Na, De, Ji, Cl; readonly Bt[] bt = new Bt[2]; readonly List<(Kid k, NolMom m)> yeop = new List<(Kid, NolMom)>(); float clock, sayIn, still, batV; bool yeon, gidae, kkun; Sibeom card; Ddi ddi; Rn first, bon; int jang; float nam, jeul, gw, chu;      // jeul 발이 헛돈 지. chu 앞지른 데. jang 0 연습, 1 기다림, 2 뛰기, 3 끝. kkun 많이 뒤처져서 화면이 결승 줄로 먼저 감, nam 그때 남은 거리, bon 카메라가 따라가는 애
    readonly HashSet<string> haen = new HashSet<string>(); void Mal(Kid k, bool now, params string[] s) { if (sayIn > 0 && !now) return; s = s.Where(x => !haen.Contains(x)).ToArray(); if (s.Length == 0) return; var w = s[Random.Range(0, s.Length)]; haen.Add(w); sayIn = R(2.6f, 4.2f); Tell(k, w); }

    protected override IEnumerator Rounds()
    {
        yield return Charigi(); if (Sibeom.Cheoeum("이어")) yield return Yeonseup(); yield return Gidarim(); yield return Dallim(); yield return Kkeut();
    }

    // ── 차리기 ──
    float Yaw(Vector2 d) => stage.eulerAngles.y + Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
    Rn Nae(int id, float s, float off) { var k = kid[id]; var r = new Rn { k = k, na = id == 0, s = s, off = off }; all.Add(r); k.set = true; var p = Track(s, off, out var w); k.m.Stand(p, Mathf.Atan2(w.y, w.x)); r.m = NolMom.On(k.f); r.m.Put(W(V3(p, k.y)), Yaw(w)); for (int i = 0; i < 2; i++) r.h[i] = new Sn(k.f, i); r.tti = new Tti(k.f); r.U = r.Ub = 0; return r; }
    NolMom Yeop(int id, Vector2 at, Vector2 face) { var k = kid[id]; k.set = true; k.m.Stand(at, Mathf.Atan2(face.y, face.x)); var m = NolMom.On(k.f); m.Put(W(V3(at, k.y)), Yaw(face)); yeop.Add((k, m)); return m; }
    IEnumerator Charigi()
    {
        phase = "모임"; score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); hud.Tag(); talk.Hint(); Fresh_(); all.Clear(); yeop.Clear(); haen.Clear(); first = bon = null; kkun = ap_ = false; clock = still = batV = nam = gw = chu = 0; sayIn = .5f; yeon = gidae = false; jang = 1; pace = 1; buri ??= Buri.quiet; Buri.quiet = true; Eye(false); son.Hide(); left.Hide();
        Na = Nae(0, S0, 1.62f); De = Nae(1, S0 + .55f, .48f); Ji = Nae(3, S0 - 16.2f, 1.57f); Cl = Nae(9, S0 - 11.8f, .48f); Ji.jeo = Cl.jeo = true; Ji.v = Cl.v = 4.1f; De.him = 1; De.vh.bias = 1; Na.vh.bias = 0; foreach (var r in all) r.yeop = r.off;
        for (int i = 0; i < 2; i++) bt[i] = new Bt { t = Prop(i == 0 ? "batonA" : "batonB", Vector3.zero), r = i == 0 ? Ji : Cl }; var late = new GameObject("바통 붙이기").AddComponent<Late>(); late.go = Batong; set_.Add(late.gameObject);
        foreach (float e in new[] { -3.6f, 3.6f }) { var c = Track(S0 + e, 2.75f, out _); Prop("cone", V3(c, 0)); } for (int i = 0; i < 5; i++) { var c = Track(S0 + 14 + i * 6.2f, 2.55f, out _); Prop("cone", V3(c, 0)); }
        // 결승 줄. 안쪽은 유나가 잡고 바깥쪽은 말뚝에 매어 둠
        var e0 = Track(0, -.38f, out var w0); var yu = Yeop(8, e0, -w0); ddi = new Ddi(stage, whiteMat); set_.Add(ddi.go); var pole = Put("결승 말뚝", Stuff.One.Rod, whiteMat, V3(Track(0, 2.42f, out _), .46f)); pole.localScale = new Vector3(.035f, .46f, .035f); set_.Add(pole.gameObject);
        // 처음이면 현우가 옆 줄에서 먼저 해 보이고, 덕배는 뒤에서 구경
        bool cheo = Sibeom.Cheoeum("이어"); Hy = null; boyeo = cheo && story; jang = cheo ? 0 : 1; ap_ = !cheo; for (int i = boyeo ? 1 : 0; i < Eung.Length; i++) Eungwonja(i); if (boyeo) { Hy = Nae(2, S0 + .55f, .48f); Hy.yeop = Hy.off; Hy.vh.bias = .92f; De.s = S0 - .78f; De.off = De.yeop = -.35f; } SamAt(new Vector2(-.75f, -3.3f), new Vector2(-.5f, -1)); sam.lookW = 1;
        Julyeop(); Shot(0, true); yield return null; yield return null;
        foreach (var r in all) { var q = r; r.m.Jja((n, dt) => Mom_(q, n, dt), (n, dt) => Son_(q, n, dt), .3f); } yu.Jja((n, dt) => Julson(n, dt), (n, dt) => { if (!ddi.kkeun) n.Son(1, W(ddi.a) + n.To(0, 0, .01f), n.To(0, 0, 1), n.To(-1, .1f, 0), .8f); else n.Nwa(1); }); for (int i = 0; i < yeop.Count; i++) { var (k, m) = yeop[i]; if (k.id == 8) continue; m.Eung(i * .37f); k.a.Face(2); }
        foreach (var r in all) Noki(r); ddi.a = V3(Track(0, -.10f, out _), .78f); ddi.b = V3(Track(0, 2.42f, out _), .80f); Shot(0, true);
    }
    // 결승 줄 잡고 있는 애
    static void Julson(Q q, float dt) { float t = q.Sec; q.Eong(-.02f, -.02f, 0); q.Deung(6 + Mathf.Sin(t * 2.1f), -14, 0); q.Gogae(-2, 8, 4 * Mathf.Sin(t * 1.3f)); q.Pal(1, new Vector3(-.8f, -.45f, .2f), new Vector3(-1, .05f, .1f)); q.Pal(0, new Vector3(.15f, -1, .05f), new Vector3(-.1f, -.8f, .5f)); }
    bool? buri; protected override void Wipe() { if (card) card.Chiwo(); foreach (var r in all) { r.tti?.Off(); if (r.m) r.m.Off(); r.k.set = false; r.k.a.Face(0); } foreach (var (k, m) in yeop) { if (m) m.Off(); k.set = false; k.a.Face(0); } all.Clear(); yeop.Clear(); pace = 1; hud.low = false; cam.keep.Clear(); if (buri != null) { Buri.quiet = buri.Value; buri = null; } base.Wipe(); }

    // ── 연습 ── 제자리에서 뛰어 보기. 몇 걸음 해 보면 시작. 이야기에서는 옆 줄에 선 현우가 먼저 해 보이고, 내 차례가 되면 보고 있다가 내가 뛰기 시작할 때 같이 뜀
    Rn Hy; bool boyeo, gachi; float boT;      // Hy 해 보이는 현우(연습 때만), boyeo 해 보이는 중, gachi 현우 손이 가는 중, boT 내 차례가 된 때
    static readonly (int id, float x, float y)[] Eung = { (2, -1.5f, -4.55f), (6, -2.5f, -4.35f), (7, -3.4f, -4.60f), (4, 1.3f, -4.50f), (5, 2.2f, -4.70f) }; NolMom Eungwonja(int i) => Yeop(Eung[i].id, new Vector2(Eung[i].x, Eung[i].y), new Vector2(-.35f, -1).normalized);
    // 카드 속 마우스는 현우 팔을 그대로 따라감. 보는 중에 내가 먼저 흔들면 바로 내 차례
    IEnumerator Boyeo()
    {
        int n = Na.N; card.Nugu("현우 먼저"); Hy.eol = "heh"; Mal(Hy.k, true, "야, 팔을 이렇게 흔들어야 빨라."); for (float t = 0; t < 3.3f && Na.N - n < 3; t += Time.deltaTime) { gachi = t > .7f; float u = Mathf.Asin(Mathf.Clamp(Hy.a, -1, 1)) / 6.2832f; card.Mat(Mathf.Repeat(Hy.dir < 0 ? .5f - u : u, 1)); Hana(Time.deltaTime); yield return null; }
        boyeo = gachi = false; Hy.eol = ""; boT = Time.time; card.Nugu("내 차례", true);
    }
    IEnumerator Yeonseup()
    {
        phase = "연습"; yeon = true; gachi = false; boT = Time.time + 1; jang = 0; Shot(0, true); card = Sibeom.Pyeo(hud, "이어", "좌우로 왔다 갔다", "팔 흔들기", Sibeom.Jwau, .92f, true); if (Hy != null) yield return Boyeo(); float jom = 0; int n = Na.N;
        while (jom < 5) { Hana(Time.deltaTime); if (Na.N != n) { n = Na.N; jom += Na.q > 1.45f ? .12f : Na.q > .5f ? 1 : .5f; } gachi = Hy != null && jom >= 1.4f && Na.swi < .5f; yield return null; }
        card.Jal(); for (float t = 0; t < 1.0f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; } yeon = false; jang = 1; Na.swi = 9; Na.dir = 0; Na.N = 0; Na.jal = Na.mi = Na.miT = Na.pungT = 0;
    }

    // 연습이 끝나면 현우는 결승 줄로, 덕배는 자기 줄로. 화면이 딴 데로 넘어가는 바로 그 장에 불러서 안 보임
    void Jejari()
    {
        if (Hy == null) return; all.Remove(Hy); Hy.tti.Off(); Hy.m.Pyo(null); Hy.m.t.bogi = null; var m = Eungwonja(0); m.nol?.Nwa(0); m.nol?.Nwa(1); m.Eung(0); Hy.k.a.Face(2); Hy = null; De.s = S0 + .55f; De.off = De.yeop = .48f; Noki(De);
    }

    // ── 기다림 ── 굽은 데를 돌아오는 앞 주자들을 잠깐 보고 나한테로 옴(그동안 연습하던 손도 멈춤). 덕배가 먼저 받아 가고, 나는 지혜랑 빠르기를 맞춰 받음
    IEnumerator Gidarim()
    {
        phase = "기다림"; jang = 1; hud.Tag("이어달리기", "마지막 주자"); gwan.Up(0, .8f, 3); gwan.Up(1, .8f, 3); bool ya = false, gat = false; float T = 0; Na.top = 9; ap_ = true; Jejari(); Shot(0, true);
        while (bt[0].r != Na)
        {
            float dt = Time.deltaTime; T += dt; if (T > 1.15f) ap_ = false; Hana(dt); Neomgi(Cl, De, bt[1], dt); Neomgi(Ji, Na, bt[0], dt); float gap = Na.s - Ji.s; if (T > 1.6f) hud.Tag();
            if (!ya && gap < 7.2f && Na.v < .4f) { ya = true; Mal(Ji.k, true, "야, 뛰어!"); } if (!gat && Na.v > 1.5f && gap > 2.2f && (gap - .7f) / Mathf.Max(.1f, Ji.v - Na.v) > 1.7f) { gat = true; Mal(Ji.k, true, "야, 같이 가!"); }
            Na.top = Mathf.Lerp(9, .3f, Il(S0 + 4, S0 + 7, Na.s)); yield return null;
        }
        Na.top = 99;
    }
    // 넘겨주기. g가 뒤에서 와서 r 손에 놓음
    void Neomgi(Rn g, Rn r, Bt b, float dt)
    {
        if (b.r == r) { g.apT -= dt; g.v = Mathf.MoveTowards(g.v, 0, dt * 2.4f); if (g.apT < 0) { g.ap = Mathf.MoveTowards(g.ap, 0, dt * 3.5f); r.dw = Mathf.MoveTowards(r.dw, 0, dt * 6); } if (g.v < 1) g.eol = "hek"; if (g == Cl) g.yeop = -1.2f; if (g.v < .3f && !g.swim) { g.swim = true; g.m.Jja((q, d) => Mureup(q, d), (q, d) => Mureupson(q), .4f); } return; }
        float gap = r.s - g.s, to = 4.15f - Mathf.Clamp(g.s - S0, 0, 8) * .13f; if (gap < 1.7f) to = Mathf.Min(to, r.v + .20f + (gap - .62f) * 2.8f); g.v = Mathf.Lerp(g.v, to, 1 - Mathf.Exp(-dt * 9)); g.ap = Mathf.MoveTowards(g.ap, gap < 2.1f ? 1 : 0, dt * 6); r.dw = Mathf.MoveTowards(r.dw, gap < 3.4f ? 1 : .35f, dt * 4);
        if (gap < .74f && g.ap > .7f && r.dw > .7f) Bada(g, r, b);
    }
    void Bada(Rn g, Rn r, Bt b)
    {
        b.old = g; b.r = r; b.u = 0; g.apT = .13f; float dv = g.v - r.v; Sfx.Play(r.m.Ear, Tak, r.na ? .9f : .4f, r.v > 2 ? 1.08f : .92f); puffs.Dust(r.p, .5f, 5); if (Mathf.Abs(dv) < 1.2f && r.v > 1.9f) { r.v += .25f; r.jal += 3; } else if (r.v < 1) { r.bi = .3f; r.biD = -1; }
        if (!r.na) { Mal(De.k, true, "먼저 간다!"); De.dolT = R(1.7f, 2.1f); return; } batV = r.v; Thud(.055f); cam.Punch(.5f); cam.Shake(.12f); Rumble(.7f, .07f); Mal(Ji.k, true, "받아!"); gwan.Up(0, 1, 1.6f);
    }

    // ── 뛰기 ──
    IEnumerator Dallim()
    {
        phase = "뛰기"; jang = 2; float end = -1; clock = 0;
        while (end < 0 || clock < end)
        {
            float dt = Time.deltaTime; clock += dt; Hana(dt); Neomgi(Cl, De, bt[1], dt); Neomgi(Ji, Na, bt[0], dt); Deokbae(dt); if (!kkun && first == null && Lap - De.s < 2.2f && De.s - Na.s > 4.2f) { kkun = true; nam = Lap - Na.s; Na.s = Mathf.Max(Na.s, Lap - 7.5f); Na.jeo = true; Na.v = 3.3f; Noki(Na); foreach (int i in new[] { 0, 1 }) Na.on[i] = false; Shot(0, true); } if (first == null && Lap - Mathf.Max(Na.s, De.s) < 10) { gwan.Up(0, 1, .4f); gwan.Up(1, 1, .4f); } else if (sayIn < 0 && gwan.Loud(0) < .3f) { gwan.Up(0, .6f, 1.2f); gwan.Up(1, .6f, 1.2f); }
            foreach (var r in new[] { Na, De }) if (r.time < 0 && Ap(r) >= Lap) { r.time = clock; r.jeo = true; r.Ud = Mathf.Max(1, r.Ud); if (first == null) { first = r; phase = r.na ? "들어옴" : phase; ddi.Kkeun(r); Snd("press", .5f, 1.5f); Thud(.05f); cam.Shake(.2f); gwan.Up(Blue(r.k) ? 0 : 1, 1, 4); end = clock + (kkun ? 1.9f : 3.2f); } }
            if (first != null && Na.time >= 0 && De.time >= 0) end = Mathf.Min(end, Mathf.Max(Na.time, De.time, first.time + .8f) + .4f); float near = Mathf.Max(Ap(Na), Ap(De)); pace = first == null ? near > Lap - .55f && Mathf.Abs(Ap(Na) - Ap(De)) < .8f ? .38f : 1 : clock < first.time + .22f ? .38f : 1; yield return null;
        }
        pace = 1;
    }
    static float Ap(Rn r) => r.s + .12f + .17f * r.gas;      // 가슴이 닿는 데
    // 덕배. 처음에 힘을 다 써서 뒤로 갈수록 지침. 앞서가면 뒤를 돌아보고, 바짝 붙으면 놀라고, 끝에서 이를 악묾
    void Deokbae(float dt)
    {
        var r = De; float g = r.s - Na.s, end = Lap - r.s; if (g < 0 && gw >= 0) chu = Na.s - S0; gw = g; r.him = Mathf.Lerp(.80f, .98f, hard) + .16f * (1 - S((r.s - S0 - 12) / 14)) + .05f * S((11 - end) / 4) - Mathf.Clamp(g - 1.2f, 0, 3) * (gidae ? .05f : .08f) + Mathf.Clamp(-g - .1f, 0, 1.8f) * .30f * S(end / 7); if (r.time >= 0) { r.dol = Mathf.MoveTowards(r.dol, 0, dt * 5); return; }
        r.dolT -= dt; bool bom = r.dolT < 0 && r.dolT > -1.35f; if (r.dolT < -1.35f) r.dolT = R(2.2f, 3.2f); if (bom && (g < .5f || end < 12 || g > 4.5f)) { bom = false; if (r.dol < .3f) r.dolT = R(.4f, .8f); } bool was = r.dol > .5f; r.dol = Mathf.MoveTowards(r.dol, bom ? 1 : 0, dt * 4.5f); if (r.dol > .5f) { r.him *= .62f; if (!was) { Mal(r.k, false, "빨리 와라!", "어디까지 왔냐?", "벌써 지쳤냐?"); r.eol = "heh"; } }
        if (g < -.05f && r.nol > -1) r.nol = r.nol > 0 ? Mathf.Max(-2, r.nol - dt) : .7f; if (g > .6f) r.nol = 0; if (r.dol > .3f && g < .95f && bom) { r.dolT = -9; r.eol = "eo"; r.bi = .4f; r.biD = 1; r.v *= .86f; Mal(r.k, true, "어!"); } if (r.dol < .3f) r.eol = r.nol > 0 ? "eo" : end < 11 ? "him" : r.eol == "eo" && r.bi > 0 ? "eo" : g < 0 ? "him" : ""; if (g < -.8f && !jinda) { jinda = true; Mal(r.k, false, "야, 거기 서!", "어어, 야!"); } if (g > 0) jinda = false;
    }

    // ── 한 장 ──
    void Hana(float dt)
    {
        if (dt <= 0) return; sayIn -= dt; float d = Naeson(dt); if (!Na.jeo && !ap_) Heun(Na, d, pace < 1 ? dt : Real.Dt);
        if (!De.jeo) { bool gal = bt[1].r == De || De.s - Cl.s < 4.5f; if (yeon) { gal = Hy == null; De.vh.bias = .9f; } Heun(De, gal ? Meori(De, Mathf.Lerp(.42f, .92f, hard), dt) : 0, dt); }
        if (Hy != null) Heun(Hy, gachi ? Meori(Hy, .95f, dt) : 0, dt); jeul = Na.mi > .5f && !Na.jeo ? jeul + dt : 0; if (jang == 0 && Na.pung > .6f && jeul > .5f) Mal((Hy ?? De).k, false, "야, 너 뭐 하냐?"); if (jang == 0 && jeul > 2.2f) Mal((Hy ?? De).k, false, "야, 천천히 흔들어."); if (jang == 2 && jeul > 1) Mal(Ji.k, false, "야, 넘어지겠다!"); foreach (var r in all) { r.off = Mathf.MoveTowards(r.off, r.yeop, dt * .3f * r.v); Umjik(r, dt); Dari(r, dt); Noki(r); } foreach (var b in bt) b.u = Mathf.Min(1, b.u + dt / .11f); Eolgul(dt); Geut(dt); ddi.Step(dt, first, this); Shot(dt);
    }
    // 내 손. 단추를 누르고만 있어도 알아서 뜀(느린 길)
    float Naeson(float dt)
    {
        float d = Sonnol.Gan.x; still = Mathf.Abs(d) < .15f * Real.Dt ? still + Real.Dt : 0; gidae = Sonnol.Jwi && still > .16f; Na.him = gidae ? .74f : 1; if (!gidae) return d; Na.vh.bias = 1; return Meori(Na, .5f, dt);
    }
    // 빠르기에 맞는 박자(1초에 몇 걸음)랑, 맞는 박자의 q배로 흔들었을 때 힘이 얼마나 실리나
    static float Bakja(float v) => Mathf.Lerp(2.25f, 3.5f, v / 4.5f); static float Sil(float q) => q < .90f ? Mathf.Lerp(.06f, 1, Il(.56f, .90f, q)) : Mathf.Lerp(1, 0, Il(1.13f, 1.52f, q));

    // 손이 d만큼 감. 팔은 그 자리에서 따라가고, 방향이 바뀌면 한 걸음
    void Heun(Rn r, float d, float dt)
    {
        r.T += dt; if (Mathf.Abs(d) < .02f * dt) r.swi += dt; else { if (r.swi > .4f) { r.T = dt; r.Tp = 0; r.far = r.back = 0; r.dir = 0; } r.swi = 0; } if (r.swi > .8f && r.act < .2f) r.a = Mathf.Lerp(r.a, -.3f, 1 - Mathf.Exp(-dt * 3)); if (d == 0) return;
        r.a = Mathf.Clamp(r.a + 2 * d / Mathf.Clamp(r.avg * .92f, .10f, 2.6f), -1.08f, 1.08f); int s = d > 0 ? 1 : -1; float q = Mathf.Abs(d); if (r.dir == 0) { r.dir = s; Sijak(r); } if (s == r.dir) { r.far += q; r.back = Mathf.Max(0, r.back - q); return; }
        r.back += q; if (r.back < Mathf.Max(.012f, .10f * r.avg) || r.T < .035f) return; float pok = r.far; r.far = r.back; r.back = 0; r.dir = s; Sijak(r); if (pok < Mathf.Max(.045f, .3f * r.avg)) return; float T = r.T; r.T = 0; r.avg = Mathf.Lerp(r.avg, pok, r.N < 3 ? .6f : .35f); Geot(r, pok, T); r.Tp = T;
    }
    // 발밑에서 뒤로 튀는 흙먼지
    ParticleSystem meon; void Heuk(Rn r, Vector2 side, float k)
    {
        if (!meon)
        {
            // 뭉게뭉게 한 덩이. 테두리까지 그려야 흙바닥 위에서 보임
            const int N = 96; var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[N * N]; var B = new[] { new Vector3(48, 46, 25), new Vector3(28, 40, 17), new Vector3(68, 38, 18), new Vector3(38, 64, 18), new Vector3(62, 62, 16) }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float d = 99; foreach (var b in B) d = Mathf.Min(d, new Vector2(x - b.x, y - b.y).magnitude - b.z); float a = Mathf.Clamp01(3.6f - d), l = Mathf.Clamp01(.6f - d), sh = Mathf.Clamp01((y - 26) / 34f); px[y * N + x] = Color.Lerp(new Color(.45f, .31f, .17f, a), Color.Lerp(new Color(.90f, .77f, .55f, a), new Color(1, .96f, .86f, a), sh), l); } t.SetPixels32(px); t.Apply();
            var g = new GameObject("발밑 먼지"); g.transform.SetParent(stage, false); meon = g.AddComponent<ParticleSystem>(); meon.Stop(); var m = meon.main; m.playOnAwake = false; m.loop = false; m.startSpeed = 0; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 200; m.gravityModifier = -.03f; var e = meon.emission; e.enabled = false; var s = meon.shape; s.enabled = false; var li = meon.limitVelocityOverLifetime; li.enabled = true; li.limit = 9; li.drag = 4; var z = meon.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .35f, 0, 6), new Keyframe(.28f, 1, 0, 0), new Keyframe(1, 0, -1.6f, 0))); var rr = g.GetComponent<ParticleSystemRenderer>(); rr.sharedMaterial = new Material(puffMat); rr.sharedMaterial.SetTexture("_BaseMap", t); rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        var v = F3(-r.way * R(.6f, 2.4f) * k + Turn90(r.way) * R(-.5f, .5f)) + Vector3.up * R(.3f, 1.3f) * k; meon.Emit(new ParticleSystem.EmitParams { position = W(V3(r.p + side - r.way * R(.02f, .20f), .05f)), velocity = stage.TransformDirection(v), startSize = R(.15f, .27f) * k, startLifetime = R(.34f, .62f), rotation = R(-40, 40), startColor = Color.white }, 1);
    }
    // 다리가 갈 자리. 오른팔이 앞으로 갈 땐 0에서 .5, 뒤로 갈 땐 .5에서 1
    static void Sijak(Rn r) { float h = r.dir > 0 ? 0 : .5f; r.Ub = Mathf.Ceil(r.U - .34f - h) + h; }
    void Geot(Rn r, float pok, float T)
    {
        r.N++; float f = r.Tp > 0 ? 2 / (T + r.Tp) : 1 / T, q = r.q = f / Bakja(r.v), g = pace < 1 ? 1 : Sil(q), k = Mathf.Clamp01(pok / .11f);
        // 잘 나가다 박자가 갑자기 반토막 나면 발이 꼬임
        if (r.v > 2.6f && r.jal > 3 && r.biIn <= 0 && r.Tp > 0 && T < r.Tp * .55f && pace == 1) { r.bi = .46f; r.biD = r.dir; r.biIn = 2.4f; r.kko++; r.v *= .74f; r.jq = 0; r.jal = 0; Sfx.Play(r.m.Ear, "sabak", .6f, .8f); for (int i = 0; i < 6; i++) Heuk(r, Turn90(r.way) * R(-.12f, .12f), .9f); if (r.na) { cam.Shake(.25f); Rumble(.5f, .12f); } return; }
        r.jal = g > .75f ? Mathf.Min(12, r.jal + 1) : Mathf.Max(0, r.jal - 2.5f); r.miT = Il(1.18f, 1.52f, q); r.pungT = q > 2.05f ? 1 : 0; r.jq += him_ * k * g * r.him * Mathf.Max(0, 1 - r.v / 7);
        if (r.time < 0 && Lap - r.s < 1.75f && (pok > r.avg * 1.16f || !r.na && Random.value < hard)) r.gas = .01f;
    }
    void Umjik(Rn r, float dt)
    {
        r.biIn -= dt; r.bi = Mathf.Max(0, r.bi - dt); bool swim = r.swi > .30f && !r.jeo; if (r.swi > .30f || r.jeo) r.miT = r.pungT = 0; r.mi = Mathf.MoveTowards(r.mi, r.miT, dt * 5); r.pung = Mathf.MoveTowards(r.pung, r.pungT, dt * 4.5f); if (r.mi > .5f) r.heot += dt; if (r.gas > 0) r.gas = Mathf.MoveTowards(r.gas, r.time >= 0 && clock > r.time + .35f ? 0 : 1, dt * 7);
        if (yeon) { r.v = r.jq = 0; } else if (r.jeo) { if (r.time >= 0) { if (r == first || first == null) r.v = Mathf.MoveTowards(r.v, 0, dt * 2.2f); else { float to = first.s + first.v * first.v / 4.4f - 1.45f - r.s; r.v = Mathf.Min(Mathf.MoveTowards(r.v, 3.4f, dt * 2), Mathf.Sqrt(5.6f * Mathf.Max(0, to))); } } }
        else { float j = r.jq * (1 - Mathf.Exp(-dt / .08f)); r.jq -= j; r.v += j; r.v -= kkeul * r.v * dt; if (r.miT > .3f && r.swi < .2f) r.v += .90f * (1 - r.v / 3.4f) * dt; if (swim) r.v = Mathf.MoveTowards(r.v, 0, dt * Mathf.Lerp(.5f, 4.2f, Il(.30f, .55f, r.swi))); if (r.v > r.top && r.top > 0) r.v = Mathf.Lerp(r.v, r.top, 1 - Mathf.Exp(-dt * 6)); }
        r.jeong = Mathf.MoveTowards(r.jeong, swim && r.v > 1.2f ? 1 : 0, dt * (swim ? 6 : 4)); if (r.jeong > .5f && r.v > .8f && Random.value < dt * 26) Heuk(r, r.way * .28f + Turn90(r.way) * R(-.1f, .1f), .8f); r.acc = Mathf.Lerp(r.acc, (r.v - r.vWas) / dt, 1 - Mathf.Exp(-dt * 10)); r.vWas = r.v; r.s += r.v * dt; r.vg = r.v * (Curve(r.s) ? (R0 + r.off) / (R0 + Lw * .5f) : 1); r.nal = Mathf.Lerp(r.nal, S(r.jal / 6) * S((r.v - 1.6f) / 2.2f), 1 - Mathf.Exp(-dt * 3.5f)); if (r.time < 0) r.gyeol = r.v;
        bool um = r.jeo ? r.v > .12f : r.swi < .25f; r.act = Mathf.MoveTowards(r.act, um || r.v > .5f ? 1 : 0, dt * (um ? 9 : 4.5f)); r.db = Mathf.MoveTowards(r.db, r.dir >= 0 ? 1 : 0, dt / .06f);
    }
    // 다리는 손을 바짝 따라감. 디디고 있는 동안은 땅이 지나간 만큼은 돌아야 안 미끄러짐
    void Dari(Rn r, float dt)
    {
        float L = r.m.nol != null ? r.m.nol.Dari0 : .39f, P = L * Mathf.Lerp(5.99f, 6.32f, S((r.v - 2.3f) / 1.6f)), u = r.U; if (r.jeo) { r.sc = Mathf.Lerp(.42f, 1.02f, r.v / 4); r.U += r.vg / (P * r.sc) * dt; r.Ud = (r.U - u) / dt; Balso(r); return; }
        float p = Mathf.Clamp01(r.far / (r.avg * .95f)), to = r.Ub + .5f * Mathf.Acos(1 - 2 * p) / Mathf.PI, go = Mathf.Clamp((to - r.U) / .045f, 0, 6.5f) + 1.7f * r.mi, least = r.jeong > .4f || yeon ? 0 : r.vg / (P * 1.12f) * (r.on[0] || r.on[1] ? 1 : .75f); if (r.swi > .5f && r.v < .3f) least = 0; r.U += Mathf.Max(go, least) * dt; r.Ud = Mathf.Lerp(r.Ud, (r.U - u) / dt, 1 - Mathf.Exp(-dt * 12));
        float sc = Mathf.Clamp(r.vg / (Mathf.Max(.7f, r.Ud) * P), .13f, 1.15f); sc = Mathf.Lerp(sc, .80f, r.mi * .9f); r.sc = Mathf.Lerp(r.sc, sc, 1 - Mathf.Exp(-dt * 11)); Balso(r);
    }
    // 발이 닿을 때마다 소리랑 먼지
    void Balso(Rn r)
    {
        int b = Mathf.FloorToInt((r.U - .04f) * 2); if (b == r.bal) return; r.bal = b; if (r.act < .3f) return; float k = Mathf.Clamp01(r.v / 4), v = Near(r.k) * (r.na ? 1 : .6f); int i = (b & 1) == 0 ? 0 : 1; var side = Turn90(r.way) * (i == 0 ? -.06f : .06f);
        if (r.mi > .45f) { Sfx.Play(r.m.Ear, "sabak", .34f * v, R(1.2f, 1.45f)); puffs.Dust(r.p + side - r.way * .12f, .9f, 4); if (r.time < 0) for (int e = 0; e < 3; e++) Heuk(r, side * 1.4f, 1); } else { Sfx.Play(r.m.Ear, "step", (.24f + .30f * k) * v, R(.94f, 1.02f) * (.92f + .22f * r.nal)); if (k > .3f) puffs.Dust(r.p + side, .22f + .25f * k, 1 + (int)(2.4f * r.nal)); }
        if (r.na && jang == 2 && r.v > 3 && (b & 3) == 0) Sfx.Play(r.m.Ear, Huk, .16f + .14f * Il(S0, Lap, r.s), 1.15f);
    }
    void Noki(Rn r) { r.p = Track(r.s, r.off, out var w); r.way = w; r.k.m.p = r.p; r.k.m.v = w * r.v; r.m.transform.SetPositionAndRotation(W(V3(r.p, r.k.y)), Quaternion.Euler(0, Yaw(w) + r.tw, 0)); }

    // ── 딴 애들 손 ── 시험 손도 같은 머리. 빠르기에 맞는 박자를 조금 늦게 따라감
    float Meori(Rn r, float s, float dt)
    {
        var h = r.vh; if ((h.wobT -= dt) < 0) { h.wobT = R(.5f, 1.2f); h.wob = Bell() * Mathf.Lerp(.13f, .03f, s); } h.f = Mathf.Lerp(h.f, Bakja(r.v) * (h.bias + h.wob), 1 - Mathf.Exp(-dt / Mathf.Lerp(.7f, .12f, s))); float was = h.th; h.th += Mathf.PI * h.f * h.er * dt; float d = .5f * h.am * (Mathf.Cos(was) - Mathf.Cos(h.th));
        int n = Mathf.FloorToInt(h.th / Mathf.PI); if (n != h.n) { h.n = n; h.er = 1 + Bell() * Mathf.Lerp(.13f, .03f, s); h.am = .30f * (1 + Bell() * Mathf.Lerp(.20f, .05f, s)); if (r.time < 0 && Lap - r.s < 2.2f) h.am *= 1.35f; } return d;
    }
    float ttwi = -1, chak, chakT, chakN; bool ga;      // 시험 손. ttwi 뛰기 시작할 거리, chak 박자를 잘못 아는 만큼, chakN 막 받아서 서두르는 만큼
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kE = false; if (all.Count == 0 || !(phase is "연습" or "기다림" or "뛰기") || Na.jeo || phase == "연습" && (boyeo || Time.time < boT + .7f)) return; float dt = Mathf.Max(.004f, Time.deltaTime); var h = Na.vh; if (mak == 2) { press = phase != "기다림" || Na.s - Ji.s < 5; return; }
        float u = mak == 3 && phase == "뛰기" ? t : 0; if (u > 2.6f && u < 3.5f) return; if (h.bias == 0) { ttwi = mak == 3 ? 13 : 5.2f + Bell() * Mathf.Lerp(2.2f, .35f, skill); ga = false; chakT = 0; chakN = Mathf.Lerp(.75f, .02f, skill); } if ((chakT -= dt) < 0) { chakT = R(1.1f, 2.4f); chak = Bell() * Mathf.Lerp(.42f, .03f, skill); } if (Na.mi > .4f) { chak = Mathf.MoveTowards(chak, 0, dt * Mathf.Lerp(.12f, 1, skill)); chakN = Mathf.MoveTowards(chakN, 0, dt * Mathf.Lerp(.16f, 1, skill)); } h.bias = 1 + chak + chakN;
        if (phase == "기다림") { float gap = Na.s - Ji.s; if (gap < ttwi) ga = true; if (!ga || mak != 3 && gap > 1.3f && Na.v > Ji.v - Mathf.Lerp(.1f, .9f, skill)) return; } if (phase == "연습") chakN = Mathf.Lerp(.75f, .02f, skill); float d = mak == 1 ? .5f * .26f * (Mathf.Cos(h.th) - Mathf.Cos(h.th += Mathf.PI * 7.2f * dt)) : Meori(Na, skill, u > 6.6f && u < 7 ? dt * 2.4f : dt); mv = new Vector2(d * 1080, 0);
    }

    // ── 몸 ──
    static readonly Jase J0 = new Jase(), J1 = new Jase(), J2 = new Jase(), J3 = new Jase(), Seo_ = new Jase(), SeoF = new Jase(); static bool seo;
    static Quaternion Up_(Quaternion q, float k) { var u = q * Vector3.up; return Quaternion.Euler(-Mathf.Atan2(u.z, u.y) * Mathf.Rad2Deg * k, 0, 0) * q; } static void Pyeo(Jase a, float hips, float chest) { a.q[0] = Up_(a.q[0], hips); a.q[1] = Up_(a.q[1], hips); a.q[2] = Up_(a.q[2], chest); }
    static void Dallimjase(Jase to, Jase tmp, float u, float kd) { Dongjak.Get("Jog_Fwd_Loop").Loop(u, to); Pyeo(to, .35f, .66f); Dongjak.Get("Sprint_Loop").Loop(u, tmp); Pyeo(tmp, .30f, .50f); to.hip.y *= .85f; tmp.hip.y *= .9f; to.To(tmp, kd); }
    // 급히 서기. 앞발 뒤꿈치로 버팀(뛰기 판에서 쓰던 자세)
    static void Seogi()
    {
        seo = true; var a = Seo_; Quaternion E(float x, float y = 0, float z = 0) => Quaternion.Euler(x, y, z); a.hip = new Vector3(0, -.20f, -.13f); a.q[0] = E(-2, -20); a.q[1] = E(2, -12); a.q[2] = E(8, -4); a.q[3] = E(8, 0); a.q[4] = E(-38, 0, 40); a.q[5] = E(-38, 0, 40) * E(-52); a.q[6] = a.q[5] * E(12); a.q[7] = E(14, 0, -48); a.q[8] = E(14, 0, -48) * E(-58); a.q[9] = a.q[8] * E(14);
        a.ankle[0] = new Vector3(.05f, .03f, .46f); a.q[10] = E(-20, 6); a.ankle[1] = new Vector3(-.09f, .08f, -.26f); a.q[11] = E(28, -12); a.pole[0] = new Vector3(.12f, 0, 1).normalized; a.pole[1] = new Vector3(-.25f, 0, 1).normalized; SeoF.Flip(a);
    }
    // 손이 있는 자리로 정하는 팔 박자
    static float Palja(float a) => Mathf.Acos(Mathf.Clamp(-a, -1, 1)) / 6.2832f;
    void Mom_(Rn r, Q q, float dt)
    {
        if (!seo) Seogi(); var a = q.a; float L = q.Dari0, v = r.v, t = Time.time + r.k.id * 1.37f, act = S(r.act), kd = S((v - 2.3f) / 1.6f); var ac = r.k.a; Vector3 An(int i) => ac.Ankle(i);
        // 기다리는 자세. 왼발 앞, 오른발 뒤. 까딱까딱
        float ba = Mathf.Sin(t * 5.2f), jun = Mathf.Lerp(.4f, 1, r.dw); q.Eong(.01f, -.035f - .035f * jun + .010f * ba, -.01f); q.Deung(8 + 10 * jun, 10 * jun, 0); q.Gogae(-6, 0, 0); q.Kkachi(0, .03f, -.15f, .045f + .012f * ba, 14); q.Bal(1, .03f, 0, .13f, 0, 6);
        // 뛰는 자세. 다리는 U, 팔은 손이 있는 자리에서
        Dallimjase(J0, J1, r.U, kd); J0.hip.z *= r.sc; for (int i = 0; i < 2; i++) J0.ankle[i].z *= r.sc; a.To(J0, act);
        if (r.jeo) Dallimjase(J2, J1, r.U, kd); else { float h = Palja(r.a); Dallimjase(J2, J1, h, kd); if (r.db < 1) { Dallimjase(J3, J1, 1 - h, kd); J2.To(J3, 1 - r.db); } } for (int i = 1; i < 3; i++) a.q[i] = Quaternion.Slerp(a.q[i], J2.q[i], act); for (int i = 4; i < 10; i++) a.q[i] = J2.q[i];
        for (int i = 0; i < 2; i++) { var u = a.q[4 + 3 * i]; var b = u * Quaternion.Euler(-16, 0, 0) * Quaternion.Inverse(u); a.q[5 + 3 * i] = b * a.q[5 + 3 * i]; a.q[6 + 3 * i] = b * a.q[6 + 3 * i]; }
        if (r.jeong > 0) { bool f = Mathf.Repeat(r.U, 1) < .5f; J3.Set(f ? Seo_ : SeoF); a.To(J3, S(r.jeong) * .9f); }
        // 두 발이 다 뜨는 높이를 줄이고, 땅은 안 뚫음
        float Low(int i) { var f = a.q[10 + i]; float y = -An(i).y; return An(i).y + a.ankle[i].y * L + Mathf.Min((f * new Vector3(0, y, .125f)).y, (f * new Vector3(0, y, -.035f)).y); } float up = Mathf.Max(0, Mathf.Min(Low(0), Low(1))) * .55f / L; a.hip.y -= up; for (int i = 0; i < 2; i++) { a.ankle[i].y -= up; float lo = Low(i); if (lo < 0) a.ankle[i].y -= lo / L; }
        Batim(r, q, L, act, dt);
        // 앞으로 숙이기, 굽은 데서 안쪽으로 기울기, 휘청
        float bk = r.bi > 0 ? Mathf.Sin(Mathf.Clamp01(r.bi / .46f) * Mathf.PI) : 0, le = r.le.To(Mathf.Clamp(r.acc * 1.5f, -8, 8) * act + 8 * r.nal - 9 * r.mi - 9 * r.jeong + 24 * bk * r.biD - 10 * r.gas, 2.6f, .5f, dt), ro = r.ba.To((Curve(r.s) ? 7 * S(v / 3.5f) : 0) + 9 * bk * (r.N % 2 == 0 ? 1 : -1), 2.4f, .5f, dt); var tl = Quaternion.Euler(le, 0, ro); var hr = new Vector3(0, r.k.f.HipRest, 0); a.hip = (tl * (hr + a.hip * L) - hr) / L; for (int i = 0; i < 10; i++) a.q[i] = tl * a.q[i];
        float hy = r.hy.To(r.dol > .1f ? 40 * S(r.dol) : act * (r.na ? 20 : 26), 3, .6f, dt); a.q[3] = Quaternion.Slerp(a.q[3], Quaternion.Euler(4 + 3.5f * Mathf.Sin(r.U * 12.566f + 1.2f) * act - 10 * r.gas - 6 * r.mi, hy, ro * .3f + 3.5f * Mathf.Sin(r.U * 6.283f) * act), Mathf.Lerp(.2f, .75f, act)); if (r.dol > 0) { var tw = Quaternion.Euler(0, 36 * S(r.dol), 0); a.q[1] = Quaternion.Slerp(Quaternion.identity, tw, .5f) * a.q[1]; a.q[2] = tw * a.q[2]; }
        if (r.gas > 0) { float k = S(r.gas); a.q[1] = Quaternion.Euler(-10 * k, 0, 0) * a.q[1]; a.q[2] = Quaternion.Euler(-16 * k, 0, 0) * a.q[2]; for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; q.Pal(i, new Vector3(.72f * s, -.25f, -.62f), new Vector3(.55f * s, -.15f, -.75f), k * .85f); } }
        // 뒤로 뻗은 손, 앞으로 내민 손
        if (r.dw > .36f) { float k = S(Il(.35f, 1, r.dw)), w = .06f * Mathf.Sin(r.U * 12.566f) * act; a.q[2] = Quaternion.Euler(0, 16 * k, 0) * a.q[2]; q.Pal(0, new Vector3(.34f, -.62f + w, -.74f), new Vector3(.20f, -.34f + w, -.92f), k); }
        if (r.ap > 0) { float k = S(r.ap), w = .05f * Mathf.Sin(r.U * 12.566f); a.q[2] = Quaternion.Euler(0, -16 * k, 0) * a.q[2]; q.Pal(0, new Vector3(.06f, -.42f + w, .90f), new Vector3(-.02f, -.06f + w, 1), k); }
        // 팔이 풍차. 발이 못 따라갈 만큼 빨리 흔들었을 때
        if (r.pung > 0) { r.pungU += dt * 2.6f; for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1, w = (r.pungU + i * .5f) * 6.2832f; Vector3 C(float x) => new Vector3(.62f * s, Mathf.Cos(x), Mathf.Sin(x)); q.Pal(i, C(w), C(w - .5f), S(r.pung)); } }
        if (bk > 0) for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1, w = .35f * Mathf.Sin(t * 21 + i * 2.2f); q.Pal(i, new Vector3(.80f * s, .05f + w, .45f), new Vector3(.55f * s, .35f + w, .65f), bk * .85f); }
    }
    // 디딘 발은 땅에 붙여 둠. 떼면 뛰는 자세로 스르르 돌아감
    void Batim(Rn r, Q q, float L, float act, float dt)
    {
        var T = q.Me; var a = q.a; for (int i = 0; i < 2; i++)
        {
            float c = Mathf.Repeat(r.U - (i == 0 ? .03f : .54f), 1); var an = r.k.a.Ankle(i) + a.ankle[i] * L; bool on = c < .18f && act > .9f && r.v > .15f && r.mi < .4f && r.jeong < .2f && !yeon;
            if (on && !r.on[i]) r.mot[i] = T.TransformPoint(an + r.eo[i]); if (on) { var lo = T.InverseTransformPoint(r.mot[i]); if (lo.z - r.k.a.Ankle(i).z < -.70f * L) on = false; else r.eo[i] = new Vector3(lo.x - an.x, 0, lo.z - an.z); } r.on[i] = on; if (!on) r.eo[i] *= Mathf.Exp(-dt * 15); a.ankle[i] += r.eo[i] / L;
        }
    }
    void Son_(Rn r, Q q, float dt) { for (int i = 0; i < 2; i++) { var h = r.h[i]; bool pyeo = i == 0 && r.dw > .5f || r.pung > .5f || r.bi > .1f && i == 1; if (pyeo) { q.Nwa(i); continue; } h.Jae(); q.Bong(i, h.at, h.S, h.N, .019f, h.E); } }
    // 손 하나. 뼈에서 손바닥 가운데랑 막대 쥐는 쪽을 잼
    class Sn
    {
        readonly Transform h, fa, fb, ix, el, sh; public Vector3 at, S, N, Z, E;
        public Sn(FolkAnim f, int i) { string s = i == 0 ? "L" : "R"; foreach (var t in f.GetComponentsInChildren<Transform>(true)) { if (t.name == "Hand" + s) h = t; else if (t.name == "FinA" + s) fa = t; else if (t.name == "FinB" + s) fb = t; else if (t.name == "IdxA" + s) ix = t; else if (t.name == "ArmL" + s) el = t; else if (t.name == "ArmU" + s) sh = t; } }
        public void Jae() { Z = (fa.position - h.position).normalized; S = Vector3.ProjectOnPlane(ix.position - fa.position, Z).normalized; N = Vector3.Cross(S, Z); if (Vector3.Dot(fb.position - fa.position, N) < 0) N = -N; at = h.position + Z * .046f + N * .032f; E = (el.position - (sh.position + h.position) * .5f).normalized; }
    }
    // 바통을 손에 붙임. 팔이 다 놓인 다음에 불림
    void Batong() { foreach (var b in bt) { if (b == null || !b.t || b.r == null) continue; var (p, q) = Jwin(b.r); if (b.u < 1 && b.old != null) { var (p0, q0) = Jwin(b.old); float k = S(b.u); p = Vector3.Lerp(p0, p, k); q = Quaternion.Slerp(q0, q, k); } b.t.SetPositionAndRotation(p, q); } foreach (var r in all) r.tti.Geuri(stage.TransformDirection(F3(-r.way)), Mathf.Clamp01(r.v / 3.6f) * .72f + .28f * r.nal, Time.deltaTime); }
    static (Vector3, Quaternion) Jwin(Rn r) { var h = r.h[0]; h.Jae(); var s = Vector3.Slerp(h.S, h.Z, .66f * r.deul); return (h.at + s * .062f, Quaternion.LookRotation(h.N, s)); }

    // 얼굴
    void Eolgul(float dt)
    {
        float g_ = De.s - Na.s; foreach (var r in all)
        {
            string e = r.eol; int f = 0; if (r.na) { e = r.bi > 0 ? "eo" : r.pung > .4f ? "aya" : r.mi > .55f ? "eo" : jang == 2 && (Lap - r.s < 9 || r.gas > 0) ? "him" : ""; f = r.act < .5f ? 0 : r.nal > .55f ? 6 : jang == 2 ? 5 : 0; } else if (!r.jeo && r.bi > 0) e = "eo"; else if (r == Ji || r == Cl) f = r.v > 1 ? 6 : 0; else if (jang == 0 || jang == 2 && g_ > .5f) f = 2; else f = r.act > .5f ? 5 : 0; if (jang == 3) { bool ig = r == first; e = r == Na || r == De ? ig ? "" : "hek" : r.eol; f = ig ? 2 : 0; } r.m.Pyo(e == "" ? null : e); r.k.a.Face(e == "" ? f : 0);
            r.m.t.bogi = yeon ? Hy == null ? null : r == Hy ? Na.m.Head : r == De ? (boyeo ? Hy : Na).m.Head : r == Na && boyeo ? Hy.m.Head : null : jang == 3 ? r == De && first == Na ? Na.m.Head : null : r == Na && bt[0].r != Na && !yeon ? Ji.m.Head : r == De && bt[1].r != De && !yeon ? Cl.m.Head : r == De && (r.dol > .4f || jang == 2 && r.time < 0 && Mathf.Abs(g_) < .5f) ? Na.m.Head : null;
        }
    }

    // ── 카메라 ── 바깥쪽 옆에서 따라감. 조금 앞에서 보니까 얼굴이 보임
    float cT, cD, cF, cH, cL, cS, cO; readonly float[] cv = new float[7]; bool dwi, ap_;      // ap_ 앞 주자들을 보는 중. dwi 덕배가 내 뒤로 처짐. 나란할 땐 앞쪽에서 봐야 한 애가 딴 애한테 안 가림
    void Shot(float dt, bool cut = false)
    {
        var nu = jang == 3 && first != null ? first : kkun ? De : ap_ ? Ji : Na; if (bon != null && bon != nu) cS += bon.s - nu.s; bon = nu; float g0 = De.s - Na.s, g = Mathf.Clamp(g0, -2.6f, 3.4f), end = Lap - Mathf.Max(Na.s, De.s), th, D, f, H, l, s, o; if (jang == 0) { th = 34; D = 2.9f; f = 36; H = 1.02f; l = .72f; s = boyeo ? .85f : .40f; o = 1.3f; }
        else if (ap_) { th = 40; D = 2.7f; f = 40; H = .98f; l = .72f; s = .50f; o = 1.3f; }
        else if (jang == 1) { float gap = Mathf.Clamp(Na.s - Ji.s, 0, 8); th = Mathf.Lerp(34, 50, S(gap / 5)); D = Mathf.Lerp(2.9f, 3.7f, S(gap / 6)); f = 40; H = 1.06f; l = .76f; s = -Mathf.Lerp(.35f, .85f, S(gap / 5)); o = 1.25f; }
        else if (jang == 2 && kkun) { th = 40; D = 2.75f; f = hwa; H = .92f; l = .70f; s = .10f; o = .75f; }
        else if (jang == 2)
        {
            if (g < -.65f) dwi = true; if (g > -.42f) dwi = false; float e = first == null ? S(1 - end / 5.5f) : 1; th = dwi ? Mathf.Lerp(gak, gak + 9, S((-g - 1) / 1.4f)) : Mathf.Lerp(42, gak, S((g + .2f) / 1.3f)); if (!dwi) th = Mathf.Max(th, 34 * e); D = meol + Mathf.Clamp(Mathf.Abs(g) - 1.4f, 0, 2) * .50f - .25f * e; f = hwa + 4 * Na.nal; H = .92f; l = .70f; s = dwi ? .16f * g : .42f * Mathf.Max(0, g) * Mathf.Lerp(1, .35f, S((g0 - 3.6f) / 2.4f)) + .20f * S((1 - g) / 1.2f); o = 1.15f;
        }
        else { bool win = first == Na; th = 24; D = 3.05f; f = 42; H = 1.0f; l = .64f; s = win ? -.32f : -.50f; o = 1.0f; dwi = false; }
        if (cut) { cT = th; cD = D; cF = f; cH = H; cL = l; cS = s; cO = o; for (int i = 0; i < 7; i++) cv[i] = 0; } else { float k = jang == 2 ? .30f : .42f; float G(ref float x, float to, int i, float sec) => x = Mathf.SmoothDamp(x, to, ref cv[i], sec, 99, Mathf.Max(1e-4f, dt)); G(ref cT, th, 0, k); G(ref cD, D, 1, k); G(ref cF, f, 2, k); G(ref cH, H, 3, k); G(ref cL, l, 4, k); G(ref cS, s, 5, k * .9f); G(ref cO, o, 6, k); }
        var c = Track(nu.s + cS, cO, out var w); var n = -Turn90(w); float a = cT * Mathf.Deg2Rad; var p = c + (w * Mathf.Sin(a) + n * Mathf.Cos(a)) * cD; cam.clear = true; cam.To(V3(p, cH), V3(c, cL), cF, 0, .25f);
    }

    // ── 끝 ── 몸은 치울 때(Wipe) 놓음. 여기서 놓으면 어두워지는 동안 만세하던 애들이 차렷함
    IEnumerator Kkeut()
    {
        phase = "끝남"; jang = 3; bool win = first == Na; score[win ? 0 : 1] = 1; place_ = 0; last = $"{bouts + 1}판 {(win ? "이김" : "짐")} 나 {(nam > 0 ? "못 옴 " + nam.ToString("0.0") : Na.time < 0 ? "못 옴 " + (Lap - Na.s).ToString("0.0") : Na.time.ToString("0.0"))} 덕배 {(De.time < 0 ? "못 옴" : De.time.ToString("0.0"))}, 받을 때 {batV:0.0} 앞지름 {chu:0} 걸음 {Na.N} 헛발 {Na.heot:0.0}초 꼬임 {Na.kko} 끝 빠르기 {Na.gyeol:0.0} (어려움 {hard:0.00})"; hard = Mathf.Clamp(hard + (win ? .13f : -.12f), .05f, .95f);
        Na.jeo = De.jeo = true; if (Na.time < 0) Na.time = clock; if (De.time < 0) De.time = clock; hud.low = true; hud.Big(win ? "청군 승!" : "백군 승!", 2, win ? Gold : Pale); Snd(win ? "win" : "lose", .7f); gwan.Up(win ? 0 : 1, 1, 3.6f); if (win) Confetti(V3(Na.p + Na.way * 1.6f, 2.5f), 90, 1.7f); bool said = false, jja = false, jjb = false; Rn w = win ? Na : De, l = win ? De : Na; var us = win ? Cheong : Baek; int n = 0;
        foreach (var (k, m) in yeop) if (us.Contains(k.id) && k.id != 8) { int i = n++; StartCoroutine(Oreo(k, m, win ? Na : De, i)); k.a.Face(2); } else if (k.id != 8) { m.Jim(k.id * .4f); k.a.Face(4); }
        for (float t = 0; t < 3.9f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; clock += dt; foreach (var r in all) { Umjik(r, dt); Dari(r, dt); Noki(r); } Eolgul(dt); Geut(dt); ddi.Step(dt, first, this); Shot(dt);
            if (!jja && w.v < .4f) { jja = true; w.m.Jja((q, d) => Manse_(q), (q, d) => Son_(w, q, d), .2f); } if (!jjb && l.v < .4f) { jjb = true; l.m.Jja((q, d) => Mureup(q, d), (q, d) => Mureupson(q), .35f); } if (jja) { w.tw = Mathf.MoveTowards(w.tw, 58, dt * 260); w.deul = Mathf.MoveTowards(w.deul, 1, dt * 5); } if (jjb) l.tw = Mathf.MoveTowards(l.tw, l.na ? 6 : 14, dt * 90); if (jjb && Mathf.Repeat(t, .46f) < dt) Sfx.Play(l.m.Ear, Huk, .22f, l.na ? 1.1f : .98f);
            if (!said && t > 1.1f) { said = true; if (win) Tell(De.k, "철민이가 늦게 줬잖아!", "아, 맞바람이었어.", "너 먼저 뛰었잖아!"); else Tell(De.k, "나 진짜 빠르지?", "난 하나도 안 힘들어."); } yield return null;
        }
    }
    // 바통 쥔 채 팔짝팔짝
    static void Manse_(Q q)
    {
        float t = q.Sec, u = Mathf.Repeat(t / .47f, 1), a = Mathf.Clamp01((u - .30f) / .70f), y = 4 * a * (1 - a), sq = u < .30f ? Mathf.Sin(u / .30f * Mathf.PI) : 0, k = S(t / .16f); q.nul = (.055f * y * (a < .5f ? 1 : .3f) - .06f * sq) * k; q.Eong(0, (.16f * y - .080f * sq) * k, .01f); q.Deung(3 + 9 * sq - 9 * y, 5 * Mathf.Sin(t * 6.7f)); q.Gogae(-11 * y + 3 * sq, 0, 7 * Mathf.Sin(t * 6.7f));
        for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; q.Bal(i, .045f, .16f * y * k, (.03f - .05f * y) * s, 38 * y, 14, .32f); q.Pal(i, new Vector3((.46f + .20f * sq) * s, .92f - .50f * sq, .16f), new Vector3((.16f + .06f * Mathf.Sin(t * 26 + i)) * s, .97f, .10f + .2f * sq), k); }
    }
    // 무릎 짚고 헥헥
    static void Mureup(Q q, float dt) { float t = q.Sec, b = Mathf.Sin(t * 8.5f), k = S(t / .4f); q.Eong(0, -.075f * k + .010f * b, -.10f * k); q.Deung((43 + 6 * b) * k, 6 * k, 0, .55f, .8f); q.Gogae((-6 - 7 * b) * k, 34 * k); for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; q.Bal(i, .055f, 0, .02f * s, 0, 14, .3f); q.Pal(i, new Vector3(.16f * s, -.72f, .55f), new Vector3(.05f * s, -.95f, .12f), k); } }
    static void Mureupson(Q q) { q.Nwa(0); q.Nwa(1); }
    // 우르르 달려옴
    IEnumerator Oreo(Kid k, NolMom m, Rn to, int i)
    {
        yield return new WaitForSeconds(.1f + .12f * i); var o = new[] { new Vector2(.62f, .30f), new Vector2(.18f, .72f), new Vector2(1.10f, .62f) }[i % 3]; Vector2 G() => to.p + to.way * (o.x + to.v * to.v / 4.4f) + Turn90(to.way) * o.y; m.Ttwi(() => { var d = G() - F2(L(m.transform.position)); if (d.magnitude < .16f) return default; var w = stage.TransformDirection(F3(d.normalized)); return (new Vector2(w.x, w.z), d.magnitude > .9f, false, false); });
        for (float t = 0; t < 2.4f; t += Time.deltaTime) { k.m.p = F2(L(m.transform.position)); if ((G() - k.m.p).magnitude < .20f) break; yield return null; } var f = -Turn90(to.way) + to.way * (.3f - .5f * o.x); m.Put(m.transform.position, Yaw(f)); m.Igim(i * .17f);
    }

    // ── 줄 옆에 나와 선 애들 ── 트랙 안쪽에 몇씩 모여 만세. 모양은 응원석 파일에서 선 것만 꺼냄. 뛰는 애를 따라 몸을 돌림
    static Mesh[] gm, gt; static float[] gs; class Gu { public Transform t; public Vector2 at; public float ph, yaw; public int pyeon; } readonly List<Gu> gu = new List<Gu>(); bool jinda;
    static void Ilgi(byte[] b)
    {
        gm = new Mesh[10]; gt = new Mesh[10]; gs = new float[10]; using (var i = new BinaryReader(new MemoryStream(b)))
        {
            float H() => Mathf.HalfToFloat(i.ReadUInt16()); int cnt = i.ReadInt32(); for (int k = 0; k < cnt && k < 10; k++)
            {
                gs[k] = i.ReadSingle(); i.ReadInt32(); for (int l = 0; l < 4; l++)
                {
                    int m = i.ReadInt32(); if (l == 0 || l == 2) { i.BaseStream.Position += m * 36; int z = i.ReadInt32(); i.BaseStream.Position += z * 2; continue; } var p = new Vector3[m]; var n = new Vector3[m]; Vector2[] uv = new Vector2[m], fc = new Vector2[m], ol = new Vector2[m]; var who = new Vector4[m]; for (int q = 0; q < m; q++) { p[q] = new Vector3(H(), H(), H()) + new Vector3(H(), H(), H()); i.BaseStream.Position += 6; n[q] = new Vector3(H(), H(), H()); uv[q] = new Vector2(H(), H()); fc[q] = new Vector2(H(), H()); ol[q] = new Vector2(H(), H()); who[q] = new Vector4(.08f + .09f * k, k & 1, 0, .42f); }
                    var t = new int[i.ReadInt32()]; for (int q = 0; q < t.Length; q++) t[q] = i.ReadUInt16(); var me = new Mesh { name = "줄 옆 " + k + l }; me.vertices = p; me.normals = n; me.SetUVs(0, uv); me.SetUVs(1, fc); me.SetUVs(2, ol); me.SetUVs(3, new Vector3[m]); me.SetUVs(4, new Vector3[m]); me.SetUVs(5, who); me.triangles = t; me.RecalculateBounds(); var bo = me.bounds; bo.Expand(.6f); me.bounds = bo; if (l == 1) gm[k] = me; else gt[k] = me;
                }
            }
        }
    }
    void Julyeop()
    {
        gu.Clear(); jinda = false; if (!gwan || !gwan.data || gwan.lay != 0) return; if (gm == null || !gm[2]) Ilgi(gwan.data.bytes); var rg = new System.Random(5); float Rr() => (float)rg.NextDouble(); var ss = new[] { 2, 4, 5, 7, 8 }; int n = 0, was = -1; foreach (float s0 in new[] { 3.5f, 9.5f, 16, 22, 28.5f, 34.5f })
        {
            int pyeon = n++ % 2; for (int j = 0; j < 5; j++)
            {
                int k; do k = ss[rg.Next(ss.Length)]; while (k == was); was = k; if (!gm[k]) continue; var at = Track(S0 + s0 + (j - 2) * .74f + (Rr() - .5f) * .2f, -.90f - (j % 2) * .60f - Rr() * .2f, out _); var o = new GameObject("줄 옆 애").transform; o.SetParent(stage, false); o.localPosition = V3(at, 0); o.localScale = Vector3.Scale(Vector3.one * (gs[k] * (.92f + .14f * Rr())), new Vector3(j % 2 == 0 ? 1 : -1, 1, 1));
                void P(Mesh me, Material m) { var g = new GameObject(me.name); g.transform.SetParent(o, false); g.AddComponent<MeshFilter>().sharedMesh = me; g.AddComponent<MeshRenderer>().sharedMaterial = m; } P(gm[k], gwan.mats[k]); P(gt[k], gwan.tti[pyeon]); set_.Add(o.gameObject); gu.Add(new Gu { t = o, at = at, ph = Rr() * 9, yaw = 999, pyeon = pyeon });
            }
        }
    }
    void Geut(float dt)
    {
        float T = Time.time; foreach (var u in gu) { if (!u.t) continue; var to = (u.pyeon == 0 ? Na : De).p - u.at; float yw = Yaw(to), d = to.magnitude, k = Mathf.Clamp01(1.6f - d / 7); u.yaw = u.yaw > 900 ? yw : Mathf.LerpAngle(u.yaw, yw, 1 - Mathf.Exp(-dt * 7)); float h = Mathf.Abs(Mathf.Sin(T * (6.2f + u.ph * .2f) + u.ph)); u.t.localPosition = V3(u.at, .10f * h * k); u.t.rotation = Quaternion.Euler(4 * k, u.yaw, 5 * Mathf.Sin(T * 5 + u.ph)); }
    }

    // ── 결승 테이프 ── 폭이 있는 흰 띠. 가슴에 걸리면 끊겨서 몸에 감긴 채 펄럭임. 자리는 판 기준
    class Ddi
    {
        const int N = 34; readonly Vector3[] p = new Vector3[N], w = new Vector3[N], v = new Vector3[N * 4], nn = new Vector3[N * 4]; readonly Mesh me = new Mesh { name = "결승 띠" }; public readonly GameObject go; public Vector3 a, b; public bool kkeun; int mid; float seg, t;
        public Ddi(Transform up, Material m)
        {
            go = new GameObject("결승 띠"); go.transform.SetParent(up, false); var tr = new List<int>(); for (int i = 0; i + 1 < N; i++) for (int f = 0; f < 2; f++) { int q = i * 4 + f * 2; if (f == 0) tr.AddRange(new[] { q, q + 1, q + 4, q + 1, q + 5, q + 4 }); else tr.AddRange(new[] { q, q + 4, q + 1, q + 1, q + 4, q + 5 }); } me.MarkDynamic(); me.vertices = v; me.uv = new Vector2[N * 4]; me.uv3 = new Vector2[N * 4]; me.triangles = tr.ToArray(); me.bounds = new Bounds(Vector3.zero, Vector3.one * 60); go.AddComponent<MeshFilter>().sharedMesh = me; go.AddComponent<MeshRenderer>().sharedMaterial = m;
        }
        public void Kkeun(Rn r) { kkeun = true; float best = 9; for (int i = 6; i < N - 6; i++) { float d = Mathf.Abs(p[i].z - r.p.y); if (d < best) { best = d; mid = i; } } for (int i = 0; i < N; i++) w[i] = p[i]; }
        public void Step(float dt, Rn r, Ieo g)
        {
            t += dt; if (!kkeun) { seg = (b - a).magnitude / (N - 1); for (int i = 0; i < N; i++) { float u = i / (N - 1f); p[i] = Vector3.Lerp(a, b, u) + new Vector3(.020f * Mathf.Sin(u * 7 + t * 4.3f) * Mathf.Sin(u * 3.1416f), -.035f * 4 * u * (1 - u), 0); } }
            else if (r != null && dt > 0)
            {
                var c = g.L(r.m.nol != null ? r.m.nol.Spot(Jase.Chest, new Vector3(0, .02f, 0)) : r.m.transform.position + Vector3.up * .75f); var f = new Vector3(r.way.x, 0, r.way.y); var s = new Vector3(f.z, 0, -f.x); const float Ra = .128f; int n = Mathf.Clamp(Mathf.CeilToInt(dt / .006f), 1, 8); float h = dt / n;
                for (int e = 0; e < n; e++)
                {
                    for (int i = 0; i < N; i++) { var x = p[i]; var ve = (p[i] - w[i]) * Mathf.Exp(-h * 3.2f); var wind = new Vector3(Mathf.Sin(t * 11 + i * .7f), .6f * Mathf.Sin(t * 13 + i * .9f), Mathf.Cos(t * 9 + i * .8f)) * (r.v * 1.5f * h * h * 9); p[i] += Vector3.ClampMagnitude(ve, .12f) + Vector3.down * (3.4f * h * h) + wind; w[i] = x; }
                    for (int q = 0; q < 5; q++) { for (int i = 0; i + 1 < N; i++) { var d = p[i + 1] - p[i]; float l = d.magnitude; if (l < 1e-5f) continue; d *= (l - seg) / l * .5f; p[i] += d; p[i + 1] -= d; } for (int i = 0; i < N; i++) { int o = i - mid; if (Mathf.Abs(o) <= 3) { float g_ = o * seg / Ra; p[i] = c + (f * Mathf.Cos(g_) + s * (Mathf.Sin(g_) * Mathf.Sign(b.z - a.z) * Mathf.Sign(s.z))) * Ra; continue; } var y = p[i] - c; if (y.y > -.36f && y.y < .16f) { float m = new Vector2(y.x, y.z).magnitude; if (m < Ra && m > 1e-4f) { p[i].x = c.x + y.x * Ra / m; p[i].z = c.z + y.z * Ra / m; } } if (p[i].y < .01f) p[i].y = .01f; } }
                }
            }
            for (int i = 0; i < N; i++) { var d = (p[Mathf.Min(i + 1, N - 1)] - p[Mathf.Max(i - 1, 0)]).normalized; var u = Vector3.ProjectOnPlane(Vector3.up + (kkeun ? new Vector3(.5f * Mathf.Sin(i * .8f + t * 12), 0, .5f * Mathf.Cos(i * .7f + t * 10)) * Mathf.Clamp01(Mathf.Abs(i - mid) / 8f) : Vector3.zero), d).normalized; var o = Vector3.Cross(d, u); for (int j = 0; j < 4; j++) { v[i * 4 + j] = p[i] + u * (j % 2 == 0 ? -.026f : .026f) + o * (j < 2 ? .0012f : -.0012f); nn[i * 4 + j] = j < 2 ? o : -o; } } me.vertices = v; me.normals = nn;
        }
    }

    // ── 머리띠 꼬리 ── 빠르면 뒤로 날림. 장면에 있던 머리띠 모양을 베껴서 꼬리 점만 옮김
    class Tti
    {
        const int K0 = 336, T0 = 396, All = 452; readonly Mesh was, me; readonly MeshFilter mf; readonly Vector3[] v, n; readonly Transform h; readonly FolkAnim f; readonly Vector3 kn; float ph, k_;
        public Tti(FolkAnim f)
        {
            this.f = f; h = f.HeadBone; foreach (Transform c in h) if (c.name == "머리띠") mf = c.GetComponent<MeshFilter>(); if (!mf) return; was = mf.sharedMesh; if (!was || !was.isReadable || was.vertexCount != All) { mf = null; return; } me = Object.Instantiate(was); me.MarkDynamic(); v = me.vertices; n = me.normals; for (int i = K0; i < T0; i++) kn += v[i] / (T0 - K0); mf.sharedMesh = me;
        }
        public void Geuri(Vector3 dwi, float k, float dt)
        {
            if (!mf) return; k_ = Mathf.Lerp(k_, k, 1 - Mathf.Exp(-dt * 6)); k = k_; ph += dt * Mathf.Lerp(3, 17, k); var R_ = f.HeadTurn; Vector3 ri = R_ * Vector3.right, up = Vector3.up, o = h.TransformPoint(kn), hb = R_ * Vector3.back; dwi = Vector3.Slerp(hb, dwi, .35f + .6f * k).normalized; float len = Mathf.Lerp(.112f, .20f, k);
            for (int sd = 0; sd < 2; sd++)
            {
                float s = sd == 0 ? -1 : 1; var c = o + ri * (.012f * s) + up * -.006f + hb * .006f; for (int i = 0; i < 7; i++)
                {
                    float q = i / 6f, th = (Mathf.Lerp(9, 78, k) + (9 + 19 * k) * q * Mathf.Sin(ph - q * 4.2f + sd * 1.9f)) * Mathf.Deg2Rad, yo = (.22f * (1 - k) + .10f) * s + .30f * k * q * Mathf.Sin(ph * .8f - q * 3.5f + sd * 2.6f); var d = (Vector3.down * Mathf.Cos(th) + dwi * Mathf.Sin(th) + ri * yo).normalized; if (i > 0) c += d * (len / 6); var w = Vector3.ProjectOnPlane(Vector3.Slerp(ri, up, k * .85f), d).normalized; var no = Vector3.Cross(w, d); float wd = .010f + .004f * q + .003f * k;
                    for (int face = 0; face < 2; face++) for (int j = 0; j < 2; j++) { int x = T0 + (sd * 2 + face) * 14 + i * 2 + j; v[x] = h.InverseTransformPoint(c + w * ((j - .5f) * 2 * wd) + no * (face == 0 ? .0009f : -.0009f)); n[x] = h.InverseTransformDirection(no); }
                }
            }
            me.vertices = v; me.normals = n; me.RecalculateBounds();
        }
        public void Off() { if (mf && was) mf.sharedMesh = was; }
    }
}
