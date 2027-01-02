using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Q = Ttwigi.TamNol;
using Dj = SseuriRule.Jang;

// 딱지 판쓸이. 여덟 장을 깔아 놓고 번갈아 침. 들린 변 바로 옆에 내 딱지를 내려치면 넘어가면서 반대쪽으로 한 뼘 날아가고, 내려앉은 데 있던 것도 따라 넘어감
// 넘긴 건 무릎 앞에 쌓이고 계속 침. 그 더미를 누르면 그만 먹기. 욕심내다 못 넘기면 더미가 도로 깔림. 스무 장 먼저 먹으면 이김(맨 처음 판은 열다섯 장. 왕딱지는 두 장으로 침)
// 손짓은 하나. 마우스가 곧 딱지 든 손이고, 누르면 번쩍 들고, 누른 채 아래로 휙 하면 내려침. 잘 치는 것은 자리가 먼저(네모를 들린 변에 딱 붙이기), 빠르기가 그다음. 이어서 넘길수록 치켜든 손이 조금씩 떨림
// 이어서 하는 판은 진 쪽이 먼저 침(먼저 치는 쪽이 유리해서). 규칙이랑 덕배 머리는 SseuriRule, 몸은 NolMom, 손짓 기준은 docs/손짓.md. 카메라는 맞은편에 낮게 있고, 치는 애는 딱지 뒤에서 이쪽을 보고 숙임
public partial class Ddak : ISiheom
{
    // 만져 볼 숫자. hard 덕배 솜씨, Goal_ 몇 장 먼저(Goal1은 맨 처음 판), Naneun 딱지가 한 번 나는 시간, Hov 겨눌 때 뜬 높이, Harn 다 내려오는 데 드는 마우스(화면 높이), Hwi 제대로 친 빠르기(1초에 화면 높이의 몇 배), Jehan 사람끼리 칠 때 한 번 치는 데 쓸 수 있는 시간
    public static float hard = .18f, Naneun = .34f, Hov = .062f, Harn = .13f, Hwi = SseuriRule.Yak, Jehan = 20; public static int Goal_ = 20, Goal1 = 15; public static bool mak, ik, annol;      // 셋 다 시험용. mak은 막 휘두르는 손, ik은 연습 건너뛰고 여덟 장짜리부터, annol은 시험 손이 안 놀래킴
    const int An = 0, Gyeo = 1, Deul = 2, Chim = 3, Seo = 4;      // 쪼그려 구경, 겨눔, 치켜듦, 막 쳤음, 서 있음

    class Bal { public Vector2 p, a, b; public float u = 1, T = .14f, up; }
    // 두는 머리 하나. 덕배도 시험 손도 이걸로
    class Ma { public int dan = -1, beon; public float t, wait, hold, err, ppa, gan, yok = 1.6f, saeng, bo; public Vector2 to; public bool meom, hwi, bal; public float gak; }
    class Sa
    {
        public int w, mode; public Acting a; public NolMom m; public readonly Transform[] mu = new Transform[2], ga = new Transform[4]; public readonly Vector3[] mup = new Vector3[2]; public Transform me; public Momgwan gw; public float gwT; public readonly Bal[] bal = { new Bal(), new Bal() }; public Vector2 r, rv, h, hv, uzh, hit, nolp; public float yaw, yv, y0, h0, up, sw, nae, top, ppa, ttae, si, uz, chin = 9; public TrailRenderer kko; public float gak, balW; public bool dae; public Dj bj; public bool ssak, gal = true; public float natT, galT, wen, tak = 9, nol, cha; public int jeon = -1;
        public Chul hx, hy, hz, le, ly, lr, gp, gy, gr, an, jji, tung; public Card c; public Ttakji t; public readonly Ma q = new Ma(); public Vector3 pp; public Quaternion pq = Quaternion.identity;
        public readonly List<Dj> deomi = new List<Dj>(), mog = new List<Dj>(); public int beon, meot, nal, geu;      // 친 횟수, 넘긴 횟수, 날린 횟수, 그만 먹은 횟수
    }
    // 정해 둔 길을 가는 것 하나. mak이 켜진 게 다 끝나야 또 칠 수 있음
    class Nal { public float u, T = .3f, wait; public bool began, mak; public System.Action<float> gil; public System.Action start, then; }

    [System.NonSerialized] SseuriRule ssu; readonly Sa[] sa = new Sa[2]; readonly Dictionary<Dj, Ttakji> jang = new Dictionary<Dj, Ttakji>(); readonly List<Nal> nal = new List<Nal>(); bool saeng, cheo; bool mulK; float stuck, clock, sayIn, jeomT, simT; Camera ca; Sibeom pyo; int sun; readonly HashSet<string> haen = new HashSet<string>(); System.Random joosa; Late late; Transform mark; Material markMat; int naNam, hae; float malT;

    static float Sm(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float Rn(float a, float b) => Random.Range(a, b); static float Jong() => (Random.value + Random.value + Random.value - 1.5f) / .87f;
    static Vector3 V3(Vector2 p, float y = 0) => new Vector3(p.x, y, p.y); Vector3 Wp(Vector2 p, float y = 0) => stage.TransformPoint(new Vector3(p.x, y + Floor(p.x, p.y), p.y));
    static float Beol(Dj j) => .60f + 1.60f * j.gap;      // 눈에 보이는 벌어짐. 규칙 것보다 크게 벌려서 그림자가 지게
    static Vector2 Jip(int w) => new Vector2(w == 0 ? -.92f : .92f, .42f); static Vector2 Deomi_(int w) => new Vector2(w == 0 ? -.71f : .71f, .02f);      // 쪼그려 기다리는 자리, 그 무릎 앞 더미

    // ── 판 하나 처음부터 끝까지 ──
    IEnumerator Sseuri()
    {
        Charigi(); cheo = nam == null && !ik && Sibeom.Cheoeum("딱지"); if (cheo) yield return Yeonseup();
        while (true)
        {
            yield return HanPan(); int g = ssu.Igim; if (Duel.story) { winner = g; done = true; yield break; }
            phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만"); while (!Pad.Use) { Hana(Time.deltaTime); yield return null; } talk.Hint(); foreach (var s in sa) { Nat(s, 0); s.mode = An; Mom(s); } Biugi();
        }
    }

    void Charigi()
    {
        saeng = true; Buri.quiet = true; ring.Hide(); talk.low = false; talk.roof = 24; talk.Hint(); hud.Hands(null); hud.Tag(); cam.keep.Clear(); cam.off = Vector3.zero; Eye(false); ca = cam.GetComponentInChildren<Camera>(); joosa = new System.Random(Random.Range(1, 1 << 30)); clock = 0; sayIn = 0; stuck = jeomT = 0; sun = 0; mulK = false; haen.Clear(); Sibeom.jigeum = "딱지";
        for (int w = 0; w < 2; w++)
        {
            var a = Body(w); var p = stage.InverseTransformPoint(a.transform.position); var s = sa[w] = new Sa { w = w, a = a, m = NolMom.On(a.folk), y0 = a.transform.position.y, h0 = a.folk.HipRest, r = new Vector2(p.x, p.z), yaw = Mathf.DeltaAngle(stage.eulerAngles.y, a.transform.eulerAngles.y), mode = An }; if (s.yaw < 0) s.yaw += 360;
            foreach (var t in a.GetComponentsInChildren<Transform>()) if (t.name == "LegLL") s.mu[0] = t; else if (t.name == "LegLR") s.mu[1] = t; else if (t.name == "IdxAR") s.ga[0] = t; else if (t.name == "FinAR") s.ga[1] = t; else if (t.name == "IdxBR") s.ga[2] = t; else if (t.name == "FinBR") s.ga[3] = t; for (int i = 0; i < 2; i++) s.bal[i].p = Balt(s, i); s.h = new Vector2(w == 0 ? -.30f : .10f, -.06f); s.hy.Put(0); s.pp = a.Palm;
            s.c = w == 0 ? mine_ ?? new Card(0) : his_ ?? new Card(3); s.t = Ttakji.Make(this, s.c, shapes[s.c.paper], cardMat); s.t.Hold(a.folk.palm); made.Add(s.t); Kkori_(s); Mom(s);
        }
        late = new GameObject("딱지 끝손질").AddComponent<Late>(); late.go = Kkeut; Pyosi(); Kam(0, true); if (Ttan()) { talk.right = 240; talk.roof = 108; } phase = "준비";
    }
    // 표정. 잠깐 짓고 저절로 풀림
    void Nat(Sa s, int k, float sec = 0) { s.m.Pyo(null); s.m.Eol(k); s.natT = sec; } void Nat(Sa s, string k, float sec) { s.m.Eol(0); s.m.Pyo(k, sec); s.natT = 0; }
    void Mom(Sa s) => s.m.Jja((q, dt) => Mom_(s, q, dt), (q, dt) => Son_(s, q, dt), .3f);
    // 끝나거나 도중에 나갈 때
    void Geodu()
    {
        Sibeom.Da(); pyo = null; foreach (var s in sa) if (s != null && s.m) { s.m.t.bogi = null; s.m.Off(); if (s.gw) s.gw.enabled = true; } Biugi(); if (late) Destroy(late.gameObject); if (mark) Destroy(mark.gameObject); if (markMat) Destroy(markMat); if (kkoM) Destroy(kkoM); Buri.quiet = false; Pad.Gm?.SetMotorSpeeds(0, 0); cam.clear = false; cam.keep.Clear(); cam.roll = 0; hud.bigX = 0; hud.low = false; stuck = 0; saeng = false;
        him.transform.SetPositionAndRotation(new Vector3(HisSpot.x, baseY[1], HisSpot.z), Quaternion.Euler(0, stage.eulerAngles.y - 90, 0)); sa[0] = sa[1] = null; ssu = null;
    }
    void Biugi() { Pan_Chiwo(); nal.Clear(); foreach (var t in jang.Values) if (t) Destroy(t.gameObject); jang.Clear(); foreach (var s in sa) if (s != null) { s.deomi.Clear(); s.mog.Clear(); s.beon = s.meot = s.nal = s.geu = 0; } }
    void Sae() { if (Pad.mute) return; stuck -= Real.Dt; Time.timeScale = stuck > 0 ? .02f : 1; cam.off = Vector3.zero; if (song) song.volume = Mathf.MoveTowards(song.volume, songVol * .45f, Real.Dt * .3f); }

    // 한 장. 다 이걸 거침
    void Hana(float dt) { if (dt <= 0) return; Pan_Tick(dt); clock += dt; sayIn -= dt; jeomT -= dt; foreach (var s in sa) { if (s.natT > 0 && (s.natT -= dt) <= 0) s.m.Eol(0); Jari_(s, dt); } Nal_(dt); Kam(dt); }

    // ── 연습 ── 활짝 벌어진 것 한 장. 이야기에서는 저쪽 애가 먼저 쳐 보임. 한 번 넘기면 시작
    void Gori(Dj j) => ring.Set(SseuriRule.Jari(j), .052f + .004f * Mathf.Sin(clock * 5), new Color(1, 1, 1, .85f));
    // 카드 속 마우스가 가는 대로 그 애가 번쩍 들고 내려침. 친 딱지는 제자리에 도로 놔 줌
    IEnumerator Boyeo(Dj j)
    {
        var s = sa[1]; var a = sa[0]; Vector2 h0 = new Vector2(.42f, -.02f), to = SseuriRule.Jari(j); phase = "보기"; ssu.turn = 1; s.mode = Gyeo; s.up = s.sw = 0; s.h = s.uzh = h0; bool chin = false; float u = 0, y = Gil_(0).y, chT = 0; pyo.Nugu(Ireum(s.m.who) + " 먼저"); pyo.Mat(0); Mal(1, true, "야, 봐 봐. 여기 들린 데 옆을 팍 치는 거야.");
        for (float t = 0; t < 7 && chT < .62f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; if (dt <= 0) { pyo.Mat(u); yield return null; continue; } if (t > .75f) u = Mathf.Min(.999f, u + dt / 2.1f); var m = Gil_(u); pyo.Mat(u); if (!chin) Gori(j);
            if (chin) { chT += dt; if (chT > .20f && s.mode == Chim) { s.mode = Gyeo; s.t.Hold(s.a.folk.palm, .10f); } }
            else if (s.mode == Gyeo) { s.h = Vector2.Lerp(h0, to, Sm((t - .15f) / .55f)); s.hv = Vector2.Lerp(s.hv, (s.h - s.uzh) / dt, 1 - Mathf.Exp(-dt * 20)); s.uzh = s.h; Pyo_(s, s.h, .30f); if (m.z > .5f) Deulgi(s); }
            else { chin = Naeri_(s, new Vector2(0, (m.y - y) / 92 * .42f), true, dt) == 1; if (chin) { Ttak(s, true); ring.Hide(); } else Pyo_(s, s.hit, .85f); }
            y = m.y; Hana(dt); yield return null;
        }
        j.at = -1; j.gap = 1; var w = jang[j]; Olmgi(w, V3(j.p, Floor(j.p.x, j.p.y) + j.c.Thick * .52f), Quaternion.Euler(0, j.yaw, 0), .30f, .15f, 0, "tok", () => w.Lie(j.p, j.yaw, true, Beol(j), j.lift, .14f)); nal[nal.Count - 1].mak = true;
        s.mode = An; s.beon = s.meot = s.q.beon = 0; ssu.turn = ssu.iBeon = 0; pyo.Nugu("내 차례", true);
    }
    IEnumerator Yeonseup()
    {
        ssu = new SseuriRule(7, new[] { new Card(4) }, 99); var j = ssu.all[0]; j.p = new Vector2(.03f, -.09f); j.yaw = -8; j.lift = 3; j.gap = 1; Noh(j, new Vector3(.8f, .35f, .1f), .1f); var s = sa[0]; if (!Duel.story) s.mode = Gyeo; s.h = new Vector2(-.30f, -.04f); for (float t = 0; t < .7f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; }
        pyo = Sibeom.Pyeo(hud, "딱지", "들린 쪽 옆에 대고", "누르고 아래로 휙", Gil_, 2.1f); hae = 0; if (Duel.story) yield return Boyeo(j); bool ok = false; while (!ok) { Gori(j); yield return Hanbeon(s, true); ok = han == 1; if (!ok) hae++; if (han == 0) { j.gap = 1; jang[j].Lie(j.p, j.yaw, true, Beol(j), j.lift, .12f); } }
        ring.Hide(); pyo.Jal(); pyo = null; for (float t = 0; t < .95f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; } Biugi(); s.mode = An;
    }
    // 카드 속 마우스. 눌러서 잠깐 들고 있다가 휙
    static readonly System.Func<float, Vector3> Gil_ = u => u < .20f ? new Vector3(0, 44, 0) : u < .48f ? new Vector3(0, 44, 1) : u < .66f ? new Vector3(0, Mathf.Lerp(44, -48, Sm((u - .48f) / .10f)), 1) : new Vector3(0, Mathf.Lerp(-48, 44, Sm((u - .74f) / .24f)), 0);

    // ── 한 판 ──
    IEnumerator HanPan()
    {
        phase = "준비"; bool first = cheo; cheo = false; nolP = 0; sa[1].q.bo = first ? .8f : Mathf.Clamp01((.4f - hard) / .4f) * .6f; seong = Seonggyeok.Of(Ireum(sa[1].m.who)); if (nam != null) { sun = nam.sun; first = true; } var jr = new System.Random(nam != null ? nam.ssi : Random.Range(1, 1 << 30)); sa[1].q.yok = Mathf.Lerp(1.9f, 1.15f, hard) * Mathf.Lerp(1.36f, .70f, seong.geop + .14f); int n = first ? 6 : 8; var l = new List<Card>(); int o0 = jr.Next(5); bool wang = jr.NextDouble() < .5; for (int i = 0; i < n; i++) l.Add(new Card(i == n / 2 && wang ? 5 : (o0 + i) % 5)); ssu = new SseuriRule(jr.Next(1, 1 << 30), l, first ? Goal1 : Goal_, nam != null && nam.geoul) { turn = sun }; clock = 0; naNam = 0; mulK = false; Pan_();
        for (int i = 0; i < n; i++) Noh(ssu.all[i], Jumeoni(i % 2), .12f + .07f * i); foreach (var s in sa) { s.mode = An; s.q.dan = -1; } Mal(1, true, first ? new[] { "열다섯 장 먼저 먹는 사람이 이기는 거다. 너부터 쳐." } : sun == 1 ? new[] { "내가 졌으니까 이번엔 나부터 친다.", "진 사람이 먼저 하는 거다. 나부터야." } : new[] { "스무 장 먼저 먹기야. 니가 먼저 쳐.", "이번에도 스무 장이다. 너부터 해." }); for (float t = 0; t < .85f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; }
        while (ssu.Igim < 0) yield return Charye(sa[ssu.turn]); yield return Kkeut_(ssu.Igim);
    }
    Vector3 Jumeoni(int w) { var s = sa[w]; return new Vector3(s.r.x + (w == 0 ? .12f : -.12f), .34f, s.r.y - .10f); }      // 딱지 꺼내는 데

    // 한 사람 차례. 넘기는 동안 계속 침. 손은 늘 제 쪽에서 나옴(지난번 자리에서 나오면 온몸이 휙 날아감)
    IEnumerator Charye(Sa s)
    {
        var o = sa[1 - s.w]; int w = s.w; s.mode = Gyeo; o.mode = An; s.q.dan = -1; s.q.beon = 0; s.nol = 0; nolN = true; if (w == 1 && nolM < 2) talk.Hint("왼쪽 단추", "놀래키기"); else talk.Hint(); s.gal = true; s.h = s.uzh = new Vector2(w == 0 ? -.45f : .42f, -.05f); s.hv = Vector2.zero; s.cha = .32f; Nat(s, 0);
        int yakN = 0; while (true)
        {
            yield return Hanbeon(s, false); if (han == 3 && ++yakN > 2) han = 0; if (han == 2) { yield return Meomchum(s); yield break; } if (han == 0) { yield return Nallim(s); yield break; } if (han == 3) { Mal(1, false, Deokbae ? new[] { "그게 친 거냐? 세게 쳐야지.", "그건 안 친 걸로 해 줄게. 다시 쳐." } : new[] { "살살 치면 안 넘어가. 다시 쳐.", "야, 팍 쳐야지." }); continue; }
            if (ssu.Meok(w) + ssu.Deomi(w) >= ssu.goal || ssu.Nameun == 0) { while (nal.Exists(x => x.mak)) { Hana(Time.deltaTime); yield return null; } for (float t = 0; t < .25f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; } if (ssu.Nameun == 0) { hud.low = true; hud.Big("싹쓸이!", 1.1f, new Color32(255, 214, 74, 255)); } yield return Meomchum(s); yield break; }
        }
    }

    // 고르고, 치켜들고, 내려치기까지 한 번. han에 1 넘김, 0 못 넘김, 2 그만 먹기
    int han; IEnumerator Hanbeon(Sa s, bool yeon)
    {
        int w = s.w; while (true)
        {
            // 고르기. 마우스가 곧 손
            s.mode = Gyeo; s.up = s.sw = 0; bool armed = false, geu = false, jadong = false; float t = 0; if (w == 0) Annae();
            while (true)
            {
                float dt = Time.deltaTime; t += dt; bool nul; if (jeomT <= 0) phase = w + "겨누기"; if (w == 0) { Ttara_(s, dt); nul = Pad.Hit; if (nam != null) { NamNolla(s); nam.Son(s.h, dt); float na = Jehan - t; hud.Tag(na < 6 && na > 0 ? $"{Mathf.CeilToInt(na)}" : ""); if (na < 0 && !nal.Exists(x => x.mak)) { jadong = nul = armed = true; hud.Tag(); if (ssu.Deomi(0) > 0) s.h = Deomi_(0); } } } else { _ = Sonnol.Gan; Nolla(s); Vector2 v; if (nam != null) NamGoreum(s, dt, out v, out nul); else Meori(s, s.q, Mathf.Clamp01(hard), dt, out v, out nul, out _); s.h += v * dt; } Gadu(s); s.hv = Vector2.Lerp(s.hv, dt > 0 ? (s.h - s.uzh) / dt : Vector2.zero, 1 - Mathf.Exp(-dt * 20)); s.uzh = s.h; if (!nul) armed = true;
                geu = ssu.Deomi(w) > 0 && (s.h - Deomi_(w)).magnitude < .15f; if (!yeon && w == 0 && ssu.Deomi(0) > 0) talk.Mark(Wp(Deomi_(0), .15f + .0125f * s.deomi.Count), "왼쪽 단추", "그만 먹기"); Pyo_(s, s.h, geu ? 0 : .42f);
                if (w == 0 && !yeon && t > 9 && sayIn < -5) Mal(1, false, "언제 칠 거야. 나 다리 저려.", "빨리 쳐. 뭘 그렇게 오래 봐."); if (armed && nul && !nal.Exists(x => x.mak)) break; Hana(dt); yield return null;
            }
            if (nam != null && w == 0) nam.Han((byte)(geu ? 5 : 2), s.h, 0, ssu.chim, Hap_(), 0, false); if (geu) { han = 2; yield break; }
            // 번쩍
            if (nam != null) hud.Tag(); Deulgi(s); namDeul = 0; float hu = Mathf.Max(.01f, 1.2f - (clock - malT)); int r = 0; while (r == 0) { if (hu > 0 && (hu -= Time.deltaTime) <= 0) talk.Hush(); float dt = Time.deltaTime; Vector2 d; bool nul; if (w == 1) Nolla(s); if (w == 0) { d = Sonnol.Gan; nul = Pad.Hit; if (!s.ssak) { var mk = siF >= Time.frameCount - 2 ? siMv : Pad.Move; Kkeok_(s, mk.x, mk.y < -.5f, dt); } if (nam != null) { namDeul += dt; NamNolla(s); nam.Son(s.ssak ? s.hit : s.h, dt); if (jadong |= namDeul > 8) { nul = true; if (s.up >= .8f) { s.top = Mathf.Max(s.top, Hwi + .4f); s.nae = Mathf.Max(s.nae, .05f); } } } } else if (nam != null) { _ = Sonnol.Gan; NamDeul(s, out nul); d = Vector2.zero; } else { _ = Sonnol.Gan; if (!s.ssak) Kkeok_(s, Mathf.Clamp((s.q.gak - s.gak) * 8, -1, 1), s.q.bal, dt); Meori(s, s.q, Mathf.Clamp01(hard), dt, out _, out nul, out float nae); d = new Vector2(0, -nae * dt); } r = Naeri_(s, d, nul, dt); if (r == 0) { if (s.w == 0 && s.q.beon > 1 && (simT -= dt) < 0) { simT = 1.05f - .12f * Mathf.Min(4, s.q.beon); Sfx.Play(s.m.Ear, "simjang", .16f + .07f * Mathf.Min(4, s.q.beon), 1.05f); } Pyo_(s, s.hit, .85f); Hana(dt); yield return null; } }
            if (nam != null && w == 0) nam.Han((byte)(r < 0 ? 3 : 4), r < 0 ? s.h : s.hit, s.top, ssu.chim, Hap_(), s.gak, s.dae); if (r < 0) { Nat(s, 0); s.mode = Gyeo; s.up = 0; continue; } Ttak(s, yeon); for (float x = 0; x < (han == 1 ? .20f : .34f); x += Time.deltaTime) { if (w == 0) Ttara_(s, Time.deltaTime); else _ = Sonnol.Gan; Gadu(s); Hana(Time.deltaTime); yield return null; } s.t.Hold(s.a.folk.palm, .10f); yield break;
        }
    }
    void Deulgi(Sa s) { phase = s.w + "들기"; s.mode = Deul; s.up = s.sw = s.nae = s.top = s.ppa = 0; s.nolp = Vector2.zero; s.ssak = false; s.ttae = 0; s.gak = 0; s.dae = false; s.bj = null; s.q.dan = -1; s.hit = s.h; if (s.w == 0 && s.beon is > 0 and < 5) talk.Hint("A D", "손목 꺾기", "S", "발 대기"); Sfx.Play(s.m.Ear, "hwik", .20f, 1.25f); Snd("pull", .22f, 1.2f); Nat(s, "him", 0); }
    // 상대가 치켜드는 순간 바닥을 탁 쳐서 놀래킴. 한 차례에 한 번. 빨리 칠수록 크게 움찔해서 엉뚱한 데를 침. 자꾸 하면 안 놀람. 치켜들기 전에 치면 헛것
    bool nolN; int nolM, nolP; void Nolla(Sa s)
    {
        var a = sa[0]; bool n = Pad.Hit, eo = n && !nolN; nolN = n; if (s.nol > 0 || !eo) return; s.nol = 1; a.tak = 0; talk.Hint(); if (nam != null) { nam.Nolla(); if (s.mode == Deul) { nolM++; StartCoroutine(After(.15f, () => { if (sa[1] != null && sa[1].mode == Deul) Nat(sa[1], "eo", .7f); })); } return; } if (s.ssak) return; if (s.mode != Deul) { Mal(1, false, Deokbae ? new[] { "치지도 않았는데 왜 그래." } : new[] { "나 아직 안 쳤거든?" }); return; }
        float k = (1 - Mathf.InverseLerp(.18f, .52f, s.q.t)) * Mathf.Pow(.55f, nolP) * Mathf.Lerp(1, .6f, hard); if (k < .14f) { Nat(s, "heh", .7f); Mal(1, false, Deokbae ? new[] { "하나도 안 놀랐거든?", "이제 그거 안 통해." } : new[] { "안 놀랐거든?", "그런다고 내가 놀랄 줄 아냐." }); return; }
        nolM++; nolP++; float b = Random.value * 6.283f; s.nolp = new Vector2(Mathf.Cos(b), Mathf.Sin(b) * .6f) * (.012f + .085f * k); s.q.hwi = true; StartCoroutine(After(.07f, () => Nat(s, "eo", .9f)));
    }
    void Annae() { if (sa[0].beon == 0) talk.Hint("마우스", "겨누기", "왼쪽 단추", "누른 채 아래로 휙"); else talk.Hint(); }
    // 내려친 힘으로 마우스가 더 미끄러지는 동안은 손이 안 따라감. 멎으면 바로 따라감
    void Ttara_(Sa s, float dt) { var d = Sonnol.Gan; if (dt <= 0) return; if (!s.gal) { s.galT += dt; if (s.galT > .07f && d.magnitude / dt < .9f || s.galT > .45f) s.gal = true; else return; } Umjik(s, d); }
    // 손은 화면에서 마우스가 간 만큼 그대로
    void Umjik(Sa s, Vector2 d) { if (d == Vector2.zero) return; var v = stage.InverseTransformVector(Ttara.On(ca, stage.TransformPoint(new Vector3(s.h.x, Hov, s.h.y)), stage.up, d * .432f)); s.h += new Vector2(v.x, v.z); }
    static void Gadu(Sa s) => s.h = new Vector2(Mathf.Clamp(s.h.x, s.w == 0 ? -.84f : -.68f, s.w == 0 ? .68f : .84f), Mathf.Clamp(s.h.y, -.355f, .16f));

    // 치켜든 다음. 아래로 간 만큼 팔이 내려오고, 바닥에 닿기까지 제일 빨랐던 걸로 세게 쳤는지 봄. 1 쳤음, -1 도로 내림
    int Naeri_(Sa s, Vector2 d, bool nul, float dt)
    {
        if (dt <= 0) return 0; int n = s.q.beon; s.up = Mathf.Min(1, s.up + dt / .17f); s.ttae += dt * SseuriRule.Ppareugi(n); float dn = -d.y, A = SseuriRule.Tteollim(n) * Mathf.Min(1, s.ttae / (.25f * SseuriRule.Ppareugi(n))); s.ppa = Mathf.Lerp(s.ppa, Mathf.Max(0, dn / dt), 1 - Mathf.Exp(-dt / .020f)); s.top = Mathf.Max(s.top, s.ppa); s.nae = Mathf.Max(0, s.nae + dn);
        if (!s.ssak) { s.uz = A * Mathf.Sin(s.ttae); s.hit = s.h + new Vector2(.93f, .37f) * s.uz + s.nolp; if (s.top > Hwi && s.nae > .035f && s.up >= .8f) { s.ssak = true; Sfx.Play(s.m.Ear, "whoosh", .46f, 1.1f); if (s.kko) { s.kko.Clear(); s.kko.emitting = true; } } }
        /* 마우스가 빠를수록 팔도 빨리. 아무리 빨라도 서너 장은 눈에 보이게 */ if (s.up >= 1 || s.up >= .8f && s.ssak) s.sw = s.ssak ? Mathf.Min(1, Mathf.Max(s.sw, Mathf.Min(.28f, s.nae / Harn * .3f)) + dt / Mathf.Lerp(.088f, .056f, Se_(s))) : Mathf.MoveTowards(s.sw, Mathf.Clamp01(s.nae / Harn), dt / .05f); if (s.sw >= 1) return 1; return !nul && !s.ssak ? -1 : 0;
    }

    static float Se_(Sa s) => Mathf.InverseLerp(Hwi, 5.5f, s.top);      // 친 세기 0~1
    // ── 딱! ── 연습에서 두 번 넘게 못 맞히면 자리를 맞춰 줌
    void Ttak(Sa s, bool yeon)
    {
        s.gal = false; s.galT = 0; s.wen = .20f; if (yeon && hae > 1) { var ja = SseuriRule.Jari(ssu.all[0]); if (hae > 4 || (s.hit - ja).magnitude < .22f) s.hit = ja; } var h = ssu.Bogi(s.hit, s.top, s.gak, s.dae); bool ok = ssu.Chigi(h); han = ok ? 1 : h.yak ? 3 : 0; float p = Se_(s); s.beon++; s.mode = Chim; s.sw = 1; s.chin = 0; s.jji.v = h.yak ? 9 : 38 + 34 * p; s.tung.v = h.yak ? 1.3f : 0; if (s.kko) s.kko.emitting = false; if (ok) s.q.beon++; int n = h.nam.Count, dan = 0; foreach (var x in h.nam) dan = Mathf.Max(dan, x.dan);
        if (h.yak) { Snd("jjak", .30f, 1.3f); puffs.Dust(s.hit, .25f, 5); cam.Shake(.05f); }
        else { Snd(p > .25f || n > 2 ? "jjakbig" : "jjak", (ok ? .85f : .70f) + .15f * p, Rn(.95f, 1.05f)); Sfx.Play(s.m.Ear, "kung", .22f + .30f * p, .85f); puffs.Ring(s.hit, .65f + .6f * p); puffs.Bits(s.hit, (ok ? 4 : 2) + (int)(7 * p)); stuck = ok ? Mathf.Lerp(.060f, .105f, p) + (n > 2 ? .02f : 0) : .030f + .025f * p; if (!Pad.mute) Time.timeScale = .02f; cam.Shake(.30f + .34f * p); cam.Kung(.7f + 1.1f * p); cam.Punch(1.2f + 1.6f * p); if (s.w == 0) StartCoroutine(Buzz_(.5f + .5f * p, .12f)); }      // 바닥에 닿은 그 장에 바로 멈칫. 한 장이라도 늦으면 떠 있는 채로 멈춰 보임
        s.t.Lie(s.hit, 180 + Rn(-7, 7), true, 0, 0, 0); Twi(s, p); Pyo_(s, s.hit, 0);
        foreach (var x in h.nam) Neom_(x, s, yeon, p); if (ok) { s.meot += n; if (s.w == 0) naNam += n; }
        Dj near = null; float best = -.45f; if (!ok && !h.yak) foreach (var j in ssu.Badak) { float m = SseuriRule.Matna(j, s.hit, s.dae); if (m > best) { best = m; near = j; } } if (near != null) Seol_(near, best > 0 ? 50 + 34 * Mathf.Clamp01(s.top / SseuriRule.Need(best)) : 64 * Mathf.Clamp01(1 + best / .45f)); if (!h.yak) foreach (var j in ssu.Badak) if (j != near) Deulsseok(j, (j.p - s.hit).magnitude, p);
        StartCoroutine(After(.13f, () => { if (!saeng) return; if (!ok) { if (s.nolp == Vector2.zero) Nat(s, "aya", .8f); } else if (n > 2) Nat(s, 2, .95f); else Nat(s, "heh", .6f); })); if (!yeon && ok) StartCoroutine(After(.12f + dan * Naneun, () => Haetda(s, n)));
    }
    // 치켜든 채 손목을 꺾으면 날아가는 쪽이 돌아가고, 발을 대면 걸려서 잘 넘어감
    void Kkeok_(Sa s, float x, bool bal, float dt) { float was = s.gak; s.gak = Mathf.Clamp(s.gak + x * 3.4f * dt, -1, 1); if (Mathf.Abs(s.gak) >= 1 && Mathf.Abs(was) < 1) Snd("pull", .10f, 1.6f); if (bal != s.dae) { s.dae = bal; if (bal) { Dj near = null; float best = -2.5f; foreach (var j in ssu.Badak) { float m = SseuriRule.Matna(j, s.hit, true); if (m > best) { best = m; near = j; } } s.bj = near; Snd("sabak", .45f, 1.1f); } } }
    IEnumerator Buzz_(float k, float sec) { var g = Pad.Gm; if (g == null) yield break; g.SetMotorSpeeds(k * .6f, k); yield return new RealWait(sec); g.SetMotorSpeeds(0, 0); }

    // 넘어가기. 들린 변부터 벌떡 서서 반대쪽 변을 딛고 훌렁 넘어가 한 뼘 옆에 짝. 세게 칠수록 높이 뜸. 거기 있던 것도 그 순간에 넘어감
    void Neom_(SseuriRule.Nam x, Sa s, bool yeon, float se)
    {
        var t = jang[x.j]; var dir = new Vector3(x.dir.x, 0, x.dir.y); var ax = Vector3.Cross(Vector3.up, dir); Vector3 a = Vector3.zero, b = Vector3.zero; Quaternion q0 = Quaternion.identity, q1 = Quaternion.identity; float T = Naneun, ang = 180, hb = x.j.Half, high = x.dan > 0 ? .07f : Mathf.Lerp(.025f, .17f, se);
        nal.Add(new Nal { wait = x.dan * T + .004f, T = T, mak = true, start = () => { Pul(t); a = t.transform.localPosition; q0 = t.transform.localRotation; b = V3(x.to, Floor(x.to.x, x.to.y) + x.j.c.Thick * .52f); q1 = Quaternion.AngleAxis(ang, ax) * Quaternion.Euler(0, x.j.yaw, 0); Sfx.Play(ear, Sfx.Jin("sarak"), .40f, .95f + .08f * x.dan); }, gil = u => { float th = ang * (1 - Mathf.Pow(1 - u, 1.5f)), r = th * Mathf.Deg2Rad; var p = Vector3.Lerp(a, b, u) + dir * (hb * (1 - Mathf.Cos(r) - 2 * u)); p.y += hb * Mathf.Sin(r) + high * 4 * u * (1 - u); t.transform.localPosition = p; t.transform.localRotation = Quaternion.Slerp(Quaternion.AngleAxis(th, ax) * q0, q1, Sm((u - .72f) / .28f)); }, then = () => { Snd("jjak", x.dan > 0 ? .75f : .45f, 1.12f + .10f * x.dan); puffs.Dust(x.to, .35f, 6); if (x.dan > 0) { cam.Shake(.12f + .05f * x.dan); cam.Kung(.35f); } if (yeon) return; int k = s.deomi.Count; s.deomi.Add(x.j); Olmgi(t, Ssat(s.w, k), Quaternion.Euler(0, x.j.i * 53 % 70 - 35, 180), .26f, .16f, .10f + .05f * x.dan, "fold"); Jeomsu(); } });
    }
    // 친 딱지가 바닥에서 한 번 튐
    void Twi(Sa s, float p) { var t = s.t; Vector3 a = t.transform.localPosition; var q = t.transform.localRotation; var ax = new Vector3(Rn(-1, 1), 0, Rn(-1, 1)).normalized; float h = .006f + .020f * p; nal.Add(new Nal { wait = .004f, T = .15f, gil = u => { if (t.transform.parent != stage) return; float k = Mathf.Sin(u * Mathf.PI); t.transform.localPosition = a + Vector3.up * h * k; t.transform.localRotation = Quaternion.AngleAxis((4 + 7 * p) * k, ax) * q; } }); }
    // 내려칠 때 딱지가 지나간 자리. 멈칫하는 동안 남아 있어서 어디서 내려왔는지 보임
    Material kkoM; void Kkori_(Sa s) => s.kko = KkoriT(s.t.transform, .085f);
    TrailRenderer KkoriT(Transform o, float wide) { if (!kkoM) kkoM = new Material(puffMat) { mainTexture = null }; var g = new GameObject("지나간 자리"); g.transform.SetParent(o, false); var t = g.AddComponent<TrailRenderer>(); t.sharedMaterial = kkoM; t.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; t.minVertexDistance = .01f; t.time = .09f; t.widthCurve = AnimationCurve.EaseInOut(0, wide, 1, wide * .25f); t.startColor = new Color(1, 1, 1, .34f); t.endColor = new Color(1, 1, 1, 0); t.emitting = false; return t; }
    static void Pul(Ttakji t) { t.ToStage(); t.Fly(t.transform.localPosition, t.transform.localRotation, 0, 0).MoveNext(); }
    // 딴 자리로 폴짝 옮김
    void Olmgi(Ttakji t, Vector3 to, Quaternion r, float T, float high, float wait, string sori = null, System.Action then = null, float spin = 0) { Vector3 a = Vector3.zero; var q0 = Quaternion.identity; nal.Add(new Nal { wait = wait, T = T, start = () => { Pul(t); a = t.transform.localPosition; q0 = t.transform.localRotation; }, gil = u => { var p = Vector3.Lerp(a, to, u); p.y += high * 4 * u * (1 - u); t.transform.localPosition = p; t.transform.localRotation = Quaternion.AngleAxis(spin * (1 - u), Vector3.up) * Quaternion.Slerp(q0, r, Sm(u)); }, then = () => { if (sori != null) Snd(sori, .35f, Rn(.95f, 1.15f)); then?.Invoke(); } }); }
    Vector3 Ssat(int w, int k) { var p = Deomi_(w) + new Vector2(.010f * Mathf.Sin(k * 5 + w), .010f * Mathf.Cos(k * 7)); return V3(p, Floor(p.x, p.y) + .009f + .0125f * k); }
    // 바닥에 깔기. from에서 던져서 제자리에 앉고, 한쪽이 스르르 들뜸
    void Noh(Dj j, Vector3 from, float wait) { if (!jang.TryGetValue(j, out var t)) { t = jang[j] = Ttakji.Make(this, j.c, shapes[j.c.paper], cardMat); t.ToStage(); t.transform.localPosition = from; t.transform.localRotation = Quaternion.Euler(0, j.yaw, 0); t.gameObject.SetActive(false); } nal.Add(new Nal { wait = wait, T = .01f, mak = true, gil = _ => { }, then = () => { t.gameObject.SetActive(true); Olmgi(t, V3(j.p, Floor(j.p.x, j.p.y) + j.c.Thick * .52f), Quaternion.Euler(0, j.yaw, 0), .30f, .13f, 0, "tok", () => { puffs.Dust(j.p, .2f, 3); t.Lie(j.p, j.yaw, true, Beol(j), j.lift, .16f); }, 300 * (j.i % 2 == 0 ? 1 : -1)); nal[nal.Count - 1].mak = true; } }); }
    // 바닥이 쿵 해서 둘레 딱지가 같이 톡 튐. 멀수록 조금 늦게, 조금만
    void Deulsseok(Dj j, float far, float p) { var t = jang[j]; float k = Mathf.Clamp01(1.15f - far / .42f) * (.35f + .65f * p); if (k < .05f) return; Vector3 a = Vector3.zero; var q = Quaternion.identity; var l = SseuriRule.Deul(j); var ax = Vector3.Cross(V3(l), Vector3.up); nal.Add(new Nal { wait = .004f + far * .10f, T = .15f, start = () => { a = t.transform.localPosition; q = t.transform.localRotation; }, gil = u => { float s = Mathf.Sin(u * Mathf.PI); t.transform.localPosition = a + Vector3.up * .022f * k * s; t.transform.localRotation = Quaternion.AngleAxis(5 * k * s, ax) * q; }, then = () => { t.transform.localPosition = a; t.transform.localRotation = q; t.Lie(j.p, j.yaw, true, Beol(j), j.lift, .10f); } }); }
    // 거의 넘어갈 뻔. 벌떡 섰다가 도로 누움. 가까이 칠수록 많이 섬
    void Seol_(Dj j, float seon) { if (seon < 12) return; var t = jang[j]; var l = V3(SseuriRule.Deul(j)); var ax = Vector3.Cross(l, Vector3.up); float h = j.Half; Vector3 pi = Vector3.zero; Quaternion q = Quaternion.identity; nal.Add(new Nal { wait = .004f, T = .50f, mak = true, start = () => { pi = V3(j.p, Floor(j.p.x, j.p.y) + j.c.Thick * .5f) - l * h; q = Quaternion.Euler(0, j.yaw, 0); Pul(t); Sfx.Play(ear, Sfx.Jin("sarak"), .34f, .85f); }, gil = u => { float th = seon * (u < .36f ? Mathf.Sin(u / .36f * Mathf.PI * .5f) : u < .52f ? 1 : 1 - Mathf.Pow((u - .52f) / .48f, 2)); th = Mathf.Max(th, Beol(j) * 8.5f); var r = Quaternion.AngleAxis(th, ax); t.transform.localPosition = pi + r * (l * h); t.transform.localRotation = r * q; }, then = () => { Snd("jjak", .22f + .003f * seon, 1.25f); puffs.Dust(j.p, .2f, 4); t.Lie(j.p, j.yaw, true, Beol(j), j.lift, .08f); } }); }
    void Nal_(float dt) { for (int i = 0; i < nal.Count; i++) { var n = nal[i]; if (n.wait > 0) { n.wait -= dt; if (n.wait > 0) continue; } if (!n.began) { n.began = true; n.start?.Invoke(); } n.u = Mathf.Min(1, n.u + dt / n.T); n.gil(n.u); if (n.u < 1) continue; nal.RemoveAt(i--); n.then?.Invoke(); } }

    // ── 그만 먹기, 날리기 ──
    // 더미가 멀면(다 먹어서 저절로 끝날 때) 먼저 그리로 감
    IEnumerator Meomchum(Sa s)
    {
        phase = s.w + "그만"; talk.Hint(); int w = s.w, n = s.deomi.Count; bool last = ssu.Meok(w) + ssu.Deomi(w) >= ssu.goal; Vector2 g0 = s.h, g1 = Deomi_(w); float T = (g1 - g0).magnitude; if (T > .18f) { s.mode = Gyeo; T = .20f + .30f * T; for (float t = 0; t < T; t += Time.deltaTime) { s.h = Vector2.Lerp(g0, g1, Sm(t / T)); s.hv = Vector2.Lerp(s.hv, (g1 - g0) / T, .2f); Hana(Time.deltaTime); yield return null; } } s.hv = Vector2.zero; s.mode = Chim; s.sw = 1; s.up = 0; s.hit = s.h = Deomi_(w); s.tung.v = .8f; s.jji.v = 3; Snd("slap", .5f, 1.1f); while (nal.Exists(x => !x.mak && x.wait > 0 && x.T == .26f)) { Hana(Time.deltaTime); yield return null; }
        ssu.Geuman(); s.geu++; mulK = last; for (int i = s.deomi.Count - 1, k = 0; i >= 0; i--, k++) { var j = s.deomi[i]; int q = k; Olmgi(jang[j], new Vector3(Mathf.Lerp(Deomi_(w).x, Jip(w).x, .6f), .27f, Jip(w).y - .10f), Quaternion.Euler(-60, 20 * Mathf.Sin(k * 3), 180), .21f, .10f, .07f + .055f * k, null, () => { Snd("fold", .45f, .95f + .07f * q); s.mog.Add(j); jang[j].gameObject.SetActive(false); Jeomsu(); }); } s.deomi.Clear(); Nat(s, 2, .9f); if (!last) { if (w == 0) Mal(1, false, Deokbae ? new[] { "에이, 벌써 그만 먹어? 더 치지.", "왜, 쫄았냐?", "그럼 이제 내가 다 먹는다." } : new[] { "벌써 그만 먹어? 치사하게.", "됐어, 이제 나 칠래." }); else Mal(1, false, Deokbae ? new[] { "나 그만 먹을래. 이거 다 내 거.", "더 치면 날릴 거 같애. 그만 먹을래." } : new[] { "됐어, 이건 내 거.", "나 여기까지만 먹을래." }); }
        for (float t = 0; t < .34f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; } while (last && nal.Count > 0) { Hana(Time.deltaTime); yield return null; } if (last) yield break; s.mode = An; Kkalgi_(s.w); for (float t = 0; t < .42f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; }
    }
    void Kkalgi_(int w) { int k = 0; foreach (var j in ssu.saero) Noh(j, Jumeoni(k % 2 == 0 ? w : 1 - w), .05f * k++); }
    IEnumerator Nallim(Sa s)
    {
        phase = s.w + "날림"; talk.Hint(); int w = s.w, n = s.deomi.Count; var o = sa[1 - w]; s.nal += n > 0 ? 1 : 0; for (float t = 0; t < .30f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; }
        if (w == 1 && s.nolp != Vector2.zero) { Nat(s, 5, 1.4f); Nat(o, 2, 1.4f); Mal(1, true, Deokbae ? new[] { "야, 놀래키는 게 어딨어!", "아 진짜, 치는데 놀래키지 마!" } : new[] { "야! 치는데 왜 놀래켜!", "너 그러면 진짜 안 놀아." }); }
        else if (n > 0) { Nat(s, "hek", 1.3f); Nat(o, 2, 1.3f); if (w == 0) Mal(1, true, Deokbae ? new[] { "거봐, 아까 그만 먹었어야지.", "빨리 도로 깔아. 하나도 빼지 말고.", "아싸, 다 쏟았다." } : new[] { "내가 그럴 줄 알았어. 도로 다 깔아.", "욕심부리니까 그렇지. 빨리 깔아." }); else Mal(1, true, Deokbae ? new[] { "아니, 방금 바람 불었잖아. 너도 봤지?", "내가 언제 쳤어. 손이 미끄러진 거지.", "야, 니가 자꾸 쳐다보니까 그렇지." } : new[] { "내가 언제! 방금 건 안 친 거야.", "니가 옆에서 말 시켰잖아.", "아 짜증 나. 거의 다 넘어갔는데." }); }
        else { Nat(s, 4, 1.0f); if (w == 1 && Random.value < .6f) Mal(1, false, Deokbae ? new[] { "여기 땅이 울퉁불퉁해서 그래.", "아, 손에 땀 나." } : new[] { "땅이 왜 이래.", "아 뭐야, 왜 안 넘어가." }); else if (w == 0 && Random.value < .5f) Mal(1, false, Deokbae ? new[] { "하나도 안 넘어갔대요.", "이제 내 차례지?" } : new[] { "비켜 봐, 이제 나야.", "하나도 못 넘겼네." }); }
        while (nal.Exists(x => x.mak)) { Hana(Time.deltaTime); yield return null; } var l = ssu.Dojil(); s.deomi.Clear(); Jeomsu(); if (l.Count > 0) Snd("rustle", .5f); int k = 0; foreach (var j in l) { var t = jang[j]; var q = j; Olmgi(t, V3(q.p, Floor(q.p.x, q.p.y) + q.c.Thick * .52f), Quaternion.Euler(0, q.yaw, 0), .34f, .20f, .045f * k++, "tok", () => { puffs.Dust(q.p, .2f, 3); t.Lie(q.p, q.yaw, true, Beol(q), q.lift, .16f); }, 240); nal[nal.Count - 1].mak = true; } s.mode = An; Kkalgi_(w); for (float t = 0; t < .45f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; }
    }

    // ── 끝 ──
    IEnumerator Kkeut_(int g)
    {
        phase = "끝남"; talk.Hint(); bool win = g == 0; sun = win ? 1 : 0; if (nam == null) hard = Mathf.Clamp(hard + (win ? .13f : -.12f), .05f, .95f); var a = sa[0]; var b = sa[1]; string s_ = $"딱지 {(win ? "이김" : "짐")} {ssu.Meok(0)}:{ssu.Meok(1)} {clock:0.0}초, 나 {a.beon}번 쳐서 {a.meot}장, 그만 {a.geu} 날림 {a.nal} / 상대 {b.beon}번 {b.meot}장, 그만 {b.geu} 날림 {b.nal}, 상대 솜씨 {hard:0.00}"; Debug.Log("[이야기] " + s_);
        foreach (var s in sa) s.mode = Seo; hud.low = true; for (float t = 0; t < .45f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; } hud.Big(win ? "이겼다!" : "졌다", 1.5f, win ? new Color32(255, 214, 74, 255) : (Color?)null); Snd(win ? "win" : "lose", .6f); var i = sa[g]; var j = sa[1 - g]; Nat(i, 2); i.m.Manse(0, .15f); Nat(j, "ul", 9); j.m.Simuruk(.3f); if (!Duel.story) Mal(1, true, win ? new[] { "야, 한 판만 더 해. 이번엔 진짜로 친다.", "너 그 딱지 뭐로 접었냐? 되게 잘 넘어가네." } : new[] { "아싸, 내가 다 먹었다.", "한 판 더 할래? 또 이겨 줄게." });
        for (float t = 0; t < 1.9f; t += Time.deltaTime) { Hana(Time.deltaTime); yield return null; } hud.low = false;
    }

    // ── 말 ── 한 말은 그 판에서 또 안 함
    bool Deokbae => sa[1] != null && sa[1].m.who.StartsWith("deok"); void Mal(int w, bool now, params string[] s) { if (nam != null || sayIn > 0 && !now) return; var l = s.Where(x => !haen.Contains(x)).ToArray(); if (l.Length == 0) return; var t = Duel.Fresh(l); haen.Add(t); sayIn = now ? 1.8f : Rn(3.2f, 5); malT = clock; Say(w, t); }
    void Haetda(Sa s, int n)
    {
        if (!saeng || ssu == null) return; if (n > 2) { phase = "점수"; jeomT = .5f; } int d = ssu.Deomi(s.w); if (s.w == 0)
        {
            if (n > 2) { if (Random.value < .4f) Mal(0, false, "와, 세 장!", "우와, 봤어?"); Nat(sa[1], "eo", 1.1f); Mal(1, false, Deokbae ? new[] { "세 장을 한 번에 먹는 게 어딨어!", "야 잠깐만, 너 손으로 민 거 아니야?" } : new[] { "장난해? 세 장이 말이 돼?", "야, 방금 손으로 밀었지!" }); }
            else if (d > 2 && haen.Add("규칙")) Mal(1, true, "그러다 못 넘기면 그거 다 도로 까는 거 알지?"); else if (n > 1) Mal(1, false, Deokbae ? new[] { "야, 그거 원래 반쯤 뒤집혀 있었어.", "너 언제 이렇게 잘 쳤냐?", "아, 그거 내가 먹으려고 했는데." } : new[] { "뭐야, 두 장이나 넘어갔어?", "아, 그거 내가 치려던 건데." });
        }
        else if (n > 2) { Nat(sa[0], "eo", 1.1f); Mal(1, false, Deokbae ? new[] { "우와, 나 진짜 세 장 넘겼어!", "봤지? 나 어제 연습했다." } : new[] { "야, 세 장이다! 세 장!", "봤지? 나 이거 잘해." }); }
        else if (d > 2 && ssu.Meok(1) + d < ssu.goal) Mal(1, false, Deokbae ? new[] { "딱 한 번만 더 치고 그만할게.", "하나만 더 먹어야지." } : new[] { "가만있어 봐. 한 번만 더 치게.", "한 장만 더 먹고." });
    }

    // ── 점수판 ── 위 구석 종이 두 장. 먹은 장수가 크게, 이번 차례에 쌓은 건 옆에 +로. 그만 먹으면 합쳐지고 못 넘기면 떨어져 나감
    class Pae { public RectTransform r, d; public TMPro.TextMeshProUGUI n, p; public CanvasGroup g; public float pop, dpop, drop = 1; public int ni = -1, pi; }
    readonly Pae[] pae = new Pae[2]; static string Ireum(string who) => who.StartsWith("deok") ? "덕배" : who.StartsWith("bora") ? "보라" : who.StartsWith("dong") ? "동수" : who.StartsWith("hyun") ? "현우" : who.StartsWith("eun") ? "지혜" : who.StartsWith("soon") ? "덕순이" : "너";
    // 오른쪽 위에 이야기가 붙여 둔 종이(공책 몇 권)가 있나. 있으면 점수판이랑 말풍선이 그 밑으로
    static bool Ttan() { foreach (var q in FindObjectsByType<CanvasGroup>(FindObjectsSortMode.None)) if (q.name == "공책" && q.alpha > .1f && ((RectTransform)q.transform).pivot == Vector2.one) return true; return false; }
    void Pan_()
    {
        var ink = new Color32(51, 34, 31, 255); TMPro.TextMeshProUGUI Geul(Transform o, string s, float size, Color c, float x, float y, float wide, TMPro.TextAlignmentOptions al) { var t = new GameObject("글").AddComponent<TMPro.TextMeshProUGUI>(); t.transform.SetParent(o, false); t.font = hud.font; t.fontSize = size; t.color = c; t.raycastTarget = false; t.textWrappingMode = TMPro.TextWrappingModes.NoWrap; t.alignment = al; t.rectTransform.sizeDelta = new Vector2(wide, size * 1.5f); t.rectTransform.anchoredPosition = new Vector2(x, y); t.text = s; return t; }
        UnityEngine.UI.Image Jongi(Transform o, float w, float h, Color c) { var i = new GameObject("종이").AddComponent<UnityEngine.UI.Image>(); i.transform.SetParent(o, false); i.sprite = hud.paper; i.type = UnityEngine.UI.Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; i.color = c; i.raycastTarget = false; i.rectTransform.sizeDelta = new Vector2(w, h); return i; }
        float nae = Ttan() ? 84 : 0;
        for (int w = 0; w < 2; w++)
        {
            var p = pae[w] = new Pae(); float sg = w == 0 ? 1 : -1; var b = Jongi(hud.transform, 226, 72, Color.white); p.r = b.rectTransform; p.r.anchorMin = p.r.anchorMax = new Vector2(w, 1); p.r.anchoredPosition = new Vector2(sg * 137, -50 - w * nae); p.g = b.gameObject.AddComponent<CanvasGroup>(); Geul(p.r, w == 0 ? "나" : nam != null ? "친구" : Ireum(sa[1].m.who), 32, ink, -64, 0, 110, TMPro.TextAlignmentOptions.Center); p.n = Geul(p.r, "0", 52, ink, 12, 1, 90, TMPro.TextAlignmentOptions.Right); Geul(p.r, "/" + ssu.goal, 28, new Color32(134, 92, 70, 255), 86, -6, 70, TMPro.TextAlignmentOptions.Left);
            var q = Jongi(p.r, 88, 62, new Color32(255, 206, 74, 255)); p.d = q.rectTransform; p.d.anchoredPosition = new Vector2(sg * 162, -3); p.d.localRotation = Quaternion.Euler(0, 0, sg * -5); p.p = Geul(p.d, "+1", 42, ink, 0, 1, 110, TMPro.TextAlignmentOptions.Center); p.d.localScale = Vector3.zero;
        }
        talk.left = talk.right = 290; talk.roof = 96 + nae; Jeomsu();
    }
    void Pan_Chiwo() { for (int w = 0; w < 2; w++) if (pae[w] != null) { if (pae[w].r) Destroy(pae[w].r.gameObject); pae[w] = null; } talk.left = talk.right = 0; talk.roof = 24; }
    void Jeomsu() { for (int w = 0; w < 2; w++) { var p = pae[w]; if (p == null) continue; int n = 0, d = 0; foreach (var j in sa[w].mog) n += j.Gap; foreach (var j in sa[w].deomi) d += j.Gap; if (n != p.ni) { if (p.ni >= 0) p.pop = 1; p.ni = n; p.n.text = n.ToString(); } if (d != p.pi) { if (d > p.pi) { p.dpop = 1; p.drop = 0; p.p.text = "+" + d; } else if (d == 0) p.drop = .001f; p.pi = d; } } }
    void Pan_Tick(float dt) { foreach (var p in pae) { if (p == null || !p.r) continue; p.pop = Mathf.MoveTowards(p.pop, 0, dt * 5); p.dpop = Mathf.MoveTowards(p.dpop, 0, dt * 4); if (p.drop > 0) p.drop = Mathf.Min(1, p.drop + dt * 4); p.n.rectTransform.localScale = Vector3.one * (1 + .35f * p.pop); float s = 1 - Sm(p.drop); p.d.localScale = Vector3.one * (s * (1 + .4f * p.dpop + (p.pi > 2 ? .04f * Mathf.Sin(Time.time * 9) : 0))); p.g.alpha = Boot.Clean ? 0 : 1; } }

    // 딱지가 떨어질 자리. 분필로 그은 네모랑 옅은 그림자
    void Pyosi()
    {
        var g = new GameObject("떨어질 자리"); mark = g.transform; mark.SetParent(stage, false); var m = new Mesh { vertices = new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1), new Vector3(1, 0, -1) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, colors32 = new[] { (Color32)Color.white, (Color32)Color.white, (Color32)Color.white, (Color32)Color.white }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; m.RecalculateNormals(); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); markMat = new Material(ringMat); r.sharedMaterial = markMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        const int S = 128; var t = new Texture2D(S, S, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[S * S]; for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float dx = Mathf.Abs(x - 63.5f) / 64, dy = Mathf.Abs(y - 63.5f) / 64, q = Mathf.Max(dx, dy), k = Mathf.Clamp01((.80f - q) / .05f), li = Mathf.Clamp01(1.3f - Mathf.Abs(q - .80f) / .055f), chalk = Mathf.Clamp01((Mathf.PerlinNoise(x * .27f, y * .27f) * .8f + Mathf.PerlinNoise(x * .7f + 9, y * .7f) * .5f) * 2.2f - .30f); float a = Mathf.Max(li * chalk, k * .34f); byte l = (byte)(255 * Mathf.Clamp01(li * chalk / Mathf.Max(a, .01f))); px[y * S + x] = new Color32(l, l, l, (byte)(255 * a)); } t.SetPixels32(px); t.Apply(); markMat.SetTexture("_BaseMap", t); g.SetActive(false);
    }
    // 구경하는 쪽에 내 몸을 좌우로 뒤집어 보낼 때, 몸은 뒤집혀도 오른손은 오른쪽이라 치는 자리가 손까지 거리의 두 배만큼 어긋남. 치는 동안만 몸을 그만큼 옆으로
    float sonX, sonT; public float SonX() { var s = sa[0]; float to = ssu != null && s != null && (s.mode is Gyeo or Deul or Chim) ? s.h.x - s.r.x : 0; sonX = Mathf.MoveTowards(sonX, to, Mathf.Clamp(Time.time - sonT, 0, .1f) * 1.6f); sonT = Time.time; return sonX; }
    void Pyo_(Sa s, Vector2 p, float a) { if (!mark) return; if (a <= 0) { mark.gameObject.SetActive(false); return; } mark.gameObject.SetActive(true); mark.localPosition = V3(p, Floor(p.x, p.y) + .006f); mark.localRotation = Quaternion.Euler(0, 180, 0); mark.localScale = Vector3.one * .066f / .80f; markMat.SetColor("_BaseColor", new Color(1, 1, 1, a)); }

    // ── 자리 ── 치는 애는 손 따라 게걸음, 구경하는 애는 옆에 쪼그림. 발은 디딘 데 있다가 멀어지면 한 발씩 뗌
    static Vector2 Oreun(float yaw) { float a = yaw * Mathf.Deg2Rad; return new Vector2(Mathf.Cos(a), -Mathf.Sin(a)); } static Vector2 Ap(float yaw) { float a = yaw * Mathf.Deg2Rad; return new Vector2(Mathf.Sin(a), Mathf.Cos(a)); }
    static Vector2 Balt(Sa s, int i) { float wide = s.mode == An ? .10f : s.mode == Seo ? .07f : .135f; return s.r + Oreun(s.yaw) * (i == 0 ? wide : -wide) + Ap(s.yaw) * ((s.mode == An ? .01f : .035f) + (i == 0 ? -.012f : .012f)); }
    // 발이 갈 데. 딴 발을 넘어가지 않음
    static Vector2 Dil(Sa s, int i, float ap) { var R = Oreun(s.yaw); var to = Balt(s, i) + s.rv * ap; float o = Vector2.Dot(s.bal[1 - i].p - to, R) * (i == 0 ? 1 : -1) + .15f; return o > 0 ? to + R * (i == 0 ? o : -o) : to; }
    void Jari_(Sa s, float dt)
    {
        Vector2 to; float yaw; if (s.mode == An) { to = Jip(s.w); var o = sa[1 - s.w]; if (o != null && o.mode != An) { float sg = s.w == 0 ? -1 : 1, m = o.r.x * sg; to.x = sg * Mathf.Clamp(m + .60f + .17f * Mathf.Clamp01((m - .06f) / .24f), .92f, 1.19f); } yaw = s.w == 0 ? 142 : 201; } else if (s.mode == Seo) { to = new Vector2(s.w == 0 ? -.40f : .40f, .24f); yaw = s.w == 0 ? 172 : 188; } else { to = new Vector2(Mathf.Clamp(s.h.x + .10f, s.w == 0 ? -.70f : -.36f, s.w == 0 ? .38f : .70f), Mathf.Clamp(s.h.y + .40f, .21f, .50f)); var e = to - s.r; float m = e.magnitude; to = m < .05f ? s.r : s.r + e * ((m - .05f) / m); yaw = 180 - Mathf.Clamp((s.h.x - s.r.x + .10f) * 60, -16, 16); if (s.mode != Gyeo) to = s.r; }
        s.cha = Mathf.Max(0, s.cha - dt); s.r = Vector2.SmoothDamp(s.r, to, ref s.rv, s.mode == Gyeo ? .11f + .25f * s.cha : .17f, 3.4f, dt); s.yaw = Mathf.SmoothDampAngle(s.yaw, yaw, ref s.yv, .12f, 900, dt); var R = Oreun(s.yaw); float v = s.rv.magnitude, th = v > .5f ? .06f : .085f; if (s.bal[0].u >= 1 && s.bal[1].u >= 1)
        {
            int lead = Vector2.Dot(s.rv, R) >= 0 ? 0 : 1; float D(int i) => (Balt(s, i) - s.bal[i].p).magnitude; int go = D(lead) > th && (s.jeon != lead || D(1 - lead) <= th) ? lead : D(1 - lead) > th ? 1 - lead : -1;
            if (go >= 0) { var b = s.bal[go]; b.a = b.p; b.u = 0; b.T = Mathf.Lerp(.15f, .085f, v / 1.8f); b.b = Dil(s, go, .07f); s.jeon = go; }
        }
        for (int i = 0; i < 2; i++) { var b = s.bal[i]; if (b.u >= 1) { b.up = 0; continue; } b.u = Mathf.Min(1, b.u + dt / b.T); b.b = Vector2.Lerp(b.b, Dil(s, i, .04f), dt * 8); b.p = Vector2.Lerp(b.a, b.b, Sm(b.u)); b.up = (.030f + .25f * (b.b - b.a).magnitude * .3f) * Mathf.Sin(b.u * Mathf.PI); if (b.u >= 1) Sfx.Play(s.m.Ear, "step", .09f, Rn(.95f, 1.2f)); }
    }

    // 앉아도 되나. 옆으로 비켜 가는 중에 앉으면 발이 뒤에 남아서 가랑이가 찢어지고 정강이가 땅에 묻힘
    static bool Meotna(Sa s) { float d = 0; for (int i = 0; i < 2; i++) d = Mathf.Max(d, (Balt(s, i) - s.bal[i].p).magnitude); return s.an.x > .5f ? d < .30f : d < .11f && s.rv.magnitude < .50f; }

    // ── 몸 ── 손은 마우스에 바로 붙고, 엉덩이랑 등은 조금 늦게. 내려칠 때만 몸이 먼저 접히고 손이 바닥에 닿는 순간 딱 맞음
    void Mom_(Sa s, Q q, float dt)
    {
        if (!saeng || s.m == null) return; float by = s.y0 - stage.position.y, k = s.h0 / .52f; s.me = q.Me; q.Me.SetPositionAndRotation(stage.TransformPoint(new Vector3(s.r.x, by, s.r.y)), stage.rotation * Quaternion.Euler(0, s.yaw, 0)); var d = s.h - s.r; float hx = Vector2.Dot(d, Oreun(s.yaw)), D = Vector2.Dot(d, Ap(s.yaw)), T_ = Time.time + s.w * 1.7f;
        if (s.tak < 9) { float b = s.tak; s.tak += dt; if (b < .085f && s.tak >= .085f) { var at = Tak_(s); Snd("slap", .8f, .92f); puffs.Ring(at, .32f); cam.Shake(.09f); s.jji.v = 4; } if (s.tak > .5f) s.tak = 9; } float tk = s.tak < 9 ? Mathf.Clamp01(s.tak / .085f) * (1 - Sm((s.tak - .24f) / .24f)) : 0;
        bool deul = s.mode is Deul or Chim; float sw = deul ? s.sw : 0, fold = Sm(sw * 1.12f), u = deul ? Sm(s.up) * (1 - fold) : 0, an = Mathf.Clamp01(s.an.To(s.mode == An && Meotna(s) ? 1 : 0, 3.0f, .95f, dt)), seo = s.mode == Seo ? 1 : 0, ex = Mathf.Clamp(hx - .10f, -.32f, .32f), jj = s.jji.To(0, 4.6f, .34f, dt);
        // 겨눔: 다리를 벌리고 엉덩이를 든 채 납작 숙여서 들린 데를 들여다봄. 발이 엉덩이에 바짝 붙으면 몸(Ttwigi.Tteo)이 도로 밀어 올리니 엉덩이는 이보다 안 낮춤
        float X = ex * .5f, Y = .345f, Z = Mathf.Clamp(D - .50f, -.18f, .10f), L = 99, LY = -12 + ex * 55, LR = -5 - ex * 55, GP = 19 + 3 * Mathf.Sin(T_ * 1.3f), GY = Mathf.Clamp(ex * 40, -14, 14), GR = 4; if (sw > 0) { Y -= .045f * fold; L += 8 * fold; LR -= 7 * fold; GP += 9 * fold; }
        void To(float x, float y, float z, float l, float ly, float lr, float gp, float gy, float gr, float m) { X = Mathf.Lerp(X, x, m); Y = Mathf.Lerp(Y, y, m); Z = Mathf.Lerp(Z, z, m); L = Mathf.Lerp(L, l, m); LY = Mathf.Lerp(LY, ly, m); LR = Mathf.Lerp(LR, lr, m); GP = Mathf.Lerp(GP, gp, m); GY = Mathf.Lerp(GY, gy, m); GR = Mathf.Lerp(GR, gr, m); }
        float tre = deul && !s.ssak ? .8f * Mathf.Sin(T_ * 47) * (1 + s.q.beon) * u : 0; To(.080f, .560f, -.020f, -15, 24 + s.uz * 220, 6 + tre, 3, -8 - s.uz * 60, 7, u); To(.01f * Mathf.Sin(T_ * .9f), .100f, -.235f, 62 + 1.2f * Mathf.Sin(T_ * 2.2f), 0, 0, 3, 0, s.w == 0 ? -3 : 3, Sm(an)); To(0, .52f, 0, 3, 0, 0, 0, 0, 0, seo); if (tk > 0) { L += 20 * tk; LY += 12 * tk; Z += .05f * tk; }
        float fast = deul && s.sw > 0 ? Mathf.Clamp01(.35f + s.sw) : 0; float G(ref Chul c, float to, float hz, float dm) { c.To(to, hz, dm, dt); if (fast > 0) { c.x = Mathf.Lerp(c.x, to, fast); c.v *= 1 - fast; } return c.x; } float up_ = s.mode == Deul ? 5.6f : 4.2f; if (s.hy.x == 0) { s.hx.Put(X); s.hy.Put(.52f); s.hz.Put(Z * 0); s.le.Put(3); }
        float gx = G(ref s.hx, X, up_, .72f), gy_ = G(ref s.hy, Y, up_, .66f), gz = G(ref s.hz, Z, up_, .75f), l_ = G(ref s.le, L, up_, .62f), ly_ = G(ref s.ly, LY, up_, .7f), lr_ = G(ref s.lr, LR, up_, .7f), gp_ = G(ref s.gp, GP, up_ * .8f, .5f), gyy = G(ref s.gy, GY, up_, .7f), gr_ = G(ref s.gr, GR, up_, .6f);
        q.Eong(gx * k, (gy_ - .52f - .012f * jj) * k, gz * k); q.Deung(l_ + 2.6f * jj, ly_, lr_, Mathf.Lerp(.70f, .38f, an), Mathf.Lerp(.90f, .74f, an)); q.Gogae(gp_ + 5 * jj, gyy, gr_); q.nul = (deul && s.sw == 0 ? .035f * Mathf.Sin(Mathf.Clamp01(s.up) * Mathf.PI) : 0) - .010f * jj; float mu = Mathf.Lerp(Mathf.Lerp(1.0f, .25f, u), .62f, Sm(an)); for (int i = 0; i < 2; i++) q.Bal(i, 0, 0, 0, 0, 11, mu);
        // 빈손. 치켜들 땐 앞으로 뻗어 겨누고, 내려칠 땐 옆으로 채임. 옆에 누가 바짝 있으면 뒤로
        float jom = s.w == 0 ? Mathf.Clamp01((s.r.x - .08f) / .22f) : 0;
        q.Pal(1, Vector3.Slerp(new Vector3(-.42f, -.10f, .95f), Vector3.Slerp(new Vector3(-1, .10f, -.10f), new Vector3(-.45f, .30f, -1), jom), fold), Vector3.Slerp(new Vector3(.05f, .20f, 1), Vector3.Slerp(new Vector3(-.80f, .45f, .25f), new Vector3(-.35f, .75f, -.60f), jom), fold), Mathf.Max(u, deul ? fold : Mathf.Clamp01(s.wen * 8))); var o = sa[1 - s.w]; s.m.t.bogi = s.mode == An && o != null ? stage.TransformPoint(new Vector3(o.h.x, .16f + .5f * (o.mode == Deul ? o.up * (1 - o.sw) : 0), o.h.y - .25f)) : (Vector3?)null;
    }
    static Vector2 Tak_(Sa s) => s.r + Ap(s.yaw) * .26f - Oreun(s.yaw) * .13f; static Quaternion TakQ(Sa s) => Quaternion.Euler(0, -46, 0) * s.me.rotation;
    // 뼈를 다 놓은 다음. 무릎 자리를 적어 두고, 바닥을 칠 땐 손가락을 쫙 폄
    void Kkeut()
    {
        if (!saeng) return; foreach (var s in sa) if (s != null && s.me)
        {
            // 내려치는 건 .06초. 관절 층(Momgwan)이 튄 자세인 줄 알고 .13초 늘려 이어서, 딱지가 터진 뒤에야 손이 내려오고 발이 땅에 묻혔음. 그동안만 끔
            if (!s.gw) s.gw = s.a.GetComponentInChildren<Momgwan>(); if (s.gw) { s.gwT = s.mode == Deul && s.sw > 0 ? .14f : s.gwT - Time.deltaTime; s.gw.enabled = s.gwT <= 0; }
            var qi = Quaternion.Inverse(s.me.rotation); for (int i = 0; i < 2; i++) if (s.mu[i]) s.mup[i] = qi * (s.mu[i].position - s.me.position);
            if (s.tak < .5f && s.ga[3]) { float v = Mathf.Clamp01(s.tak / .05f) * (1 - Sm((s.tak - .30f) / .15f)); var ax = TakQ(s) * Vector3.right; for (int i = 0; i < 4; i++) s.ga[i].rotation = (i < 2 ? Quaternion.AngleAxis((i == 0 ? 11 : -9) * v, Vector3.up) : Quaternion.identity) * Quaternion.AngleAxis((i < 2 ? -27 : -13) * v, ax) * s.ga[i].rotation; }
        }
    }
    static Quaternion Son0(Vector3 na, Vector3 son) => Quaternion.LookRotation(son, -na);
    void Son_(Sa s, Q q, float dt)
    {
        if (!saeng || s.m == null) return; bool deul = s.mode is Deul or Chim; var R = q.Me.rotation; Vector3 St(float x, float y, float z) => stage.TransformDirection(new Vector3(x, y, z)); float sw = deul ? s.sw : 0, u = deul ? Sm(s.up) : 0, fold = Sm(sw * 1.12f), an = Sm(s.an.x), k = s.h0 / .52f; float lift = u * (1 - Sm(sw * 1.5f));
        // 발. 치켜들 땐 왼발을 들고 오른발은 까치발. 내려치면 쿵
        for (int i = 0; i < 2; i++) { var b = s.bal[i]; float up = b.up + (i == 1 ? .165f * lift : 0), pit = i == 1 ? 24 * lift : 27 * lift; var at = b.p + Ap(s.yaw) * (i == 1 ? .035f * lift : 0); if (i == 1) { s.balW = Mathf.MoveTowards(s.balW, s.dae && s.bj != null && deul ? 1 : 0, dt * 9); if (s.balW > 0 && s.bj != null) { var g = s.bj.p - SseuriRule.Deul(s.bj) * (s.bj.Half + .055f); g = b.p + Vector2.ClampMagnitude(g - b.p, .40f); float v = Sm(s.balW); at = Vector2.Lerp(at, g, v); up = Mathf.Lerp(up, .05f * Mathf.Sin(v * Mathf.PI), v); pit *= 1 - v; } } q.Dideum(i, stage.TransformPoint(new Vector3(at.x, s.y0 - stage.position.y + up, at.y)), stage.rotation * Quaternion.Euler(0, s.yaw + (i == 0 ? 1 : -1) * Mathf.Lerp(26, 12, u), 0) * Quaternion.Euler(pit, 0, 0), true); }
        if (s.mode == Seo) { q.Nwa(); return; }
        // 오른손. 바닥 위, 머리 위, 내려친 자리를 이음
        float hov = Hov + Mathf.Max(0, s.tung.To(0, 4.2f, .45f, dt)) * .6f; var sh = q.Spot(Jase.ArmU, Vector3.zero); var ti = Vector2.ClampMagnitude(s.hv * .16f, .22f); var P = Wp(s.h, hov + .013f) + St(0, 0, .055f); var H = Son0(St(ti.x, -1, -.16f + ti.y), St(.06f, -.17f, -1)); if (deul)
        {
            var U = sh + R * new Vector3(.085f + s.uz * -1.6f + .003f * s.q.beon * Mathf.Sin(Time.time * 61), .325f, -.045f) * k; var UH = Quaternion.AngleAxis(-34 * s.gak, R * Vector3.forward) * Son0(R * new Vector3(-.05f, .28f, 1), R * new Vector3(.10f, 1, -.30f)); if (s.mode == Chim) s.chin += dt; float na = s.mode == Chim ? s.chin < .07f ? Sm(s.chin / .07f) : 1 - Sm((s.chin - .07f) / .12f) : 0, se = Se_(s); var F = Wp(s.hit, s.mode == Chim ? Mathf.Lerp(.060f, .030f, Sm(s.chin / .19f)) : .060f) + St(0, 0, .055f) + St(.10f, .035f, .15f) * (na * (.55f + .45f * se));      /* 딱지를 놓고 손은 가랑이 쪽으로 지나갔다가 주우러 돌아옴 */ var FH = Son0(St(0, -1, .55f * na), St(.04f + .35f * s.gak + .35f * na, -.10f - .5f * na, -1)); if (s.mode == Chim) { P = F + Vector3.up * Mathf.Max(0, s.tung.x) * .5f; H = FH; }
            else { P = Vector3.Lerp(P, U, u) + R * new Vector3(.11f, 0, .10f) * Mathf.Sin(u * Mathf.PI); H = Quaternion.Slerp(H, UH, u); if (sw > 0) { float a = sw * sw * (1.6f - .6f * sw); var c = Vector3.Lerp(U, F, .45f) + St(0, .15f, -.17f); P = Vector3.Lerp(Vector3.Lerp(P, c, a), Vector3.Lerp(c, F, a), a); H = Quaternion.Slerp(H, FH, Sm(sw * 1.1f)); } }
        }
        var J = q.Me.position + R * (new Vector3(.110f, .155f, .195f) * k); var JH = Son0(R * new Vector3(-.28f, -.50f, -.82f), R * new Vector3(-.06f, -.84f, .54f)); if (an > 0) { P = Vector3.Lerp(P, J, an); H = Quaternion.Slerp(H, JH, an); } s.pp = P; s.pq = H; q.Son(0, P, -(H * Vector3.up), H * Vector3.forward, .45f, Vector3.Slerp(R * new Vector3(1, .30f, -.15f + .30f * an), R * new Vector3(1, -.15f, .35f), deul ? u * (1 - sw) : 0));
        // 왼손은 무릎 짚기. 구경할 땐 두 팔을 무릎에 걸치고 손을 늘어뜨림. 치켜들면 놓고, 친 다음에도 잠깐 벌리고 있음
        if (deul && s.mode == Deul && s.up > .1f || s.wen > 0) { s.wen -= dt; q.Nwa(1); } else if (s.tak < .30f) { float v = s.tak < .05f ? 0 : Mathf.Clamp01((s.tak - .05f) / .035f); var g = Tak_(s); q.Son(1, Wp(g, Mathf.Lerp(.20f, .022f, v)), Vector3.down, TakQ(s) * Vector3.forward, 0, R * new Vector3(-1, .2f, -.1f)); }
        else if (s.mup[1] != Vector3.zero) { var kl = q.Me.position + R * s.mup[1]; q.Son(1, Vector3.Lerp(kl + R * new Vector3(.012f, .050f, .010f), q.Me.position + R * (new Vector3(-.115f, .165f, .180f) * k), an), R * Vector3.Slerp(new Vector3(.12f, -1, -.10f), new Vector3(.28f, -.56f, -.78f), an), R * Vector3.Slerp(new Vector3(.45f, -.35f, .85f), new Vector3(.10f, -.80f, .58f), an), .25f, R * new Vector3(-1, .1f + .2f * an, -.2f + .35f * an)); }
    }

    // ── 카메라 ── 맞은편에 낮게. 치켜들면 뒤로 물러나 팔 끝까지 보이고, 치면 확 다가옴
    Vector3 cp, cl, cpv, clv; float cf, cfv;
    void Kam(float dt, bool cut = false)
    {
        var s = sa[ssu == null ? 0 : ssu.turn]; Vector3 p, l; float f, sec; if (phase == "끝남" || phase == "끝" || mulK) { p = new Vector3(.05f, .92f, -2.0f); l = new Vector3(0, .66f, .20f); f = 43; sec = .5f; } else if (s != null && s.mode == Chim && s.chin < .30f || s != null && s.mode == Deul && s.ssak && s.sw > 0) { float hx = Mathf.Clamp(s.hit.x, -.45f, .45f); p = new Vector3(hx * .42f, .50f, -1.16f); l = new Vector3(hx * .55f, .17f, .02f + s.hit.y * .3f); f = 46; sec = .13f; } else if (s != null && s.mode == Deul && s.sw < .5f) { p = new Vector3(0, .62f, -1.58f); l = new Vector3(0, .515f, .15f); f = 55; sec = .18f; if (s.w == 1) { l.y = .56f; f = 57; } } else { p = new Vector3(0, .64f, -1.33f); l = new Vector3(0, .275f, .12f); f = 49; sec = s != null && s.mode == Chim ? .12f : .28f; if (s != null && s.w == 1) { p.z -= .15f; p.y += .02f; l.y += .03f; } }
        cam.clear = true; cam.keep.Clear(); if (cut) { cp = p; cl = l; cf = f; cpv = clv = Vector3.zero; cfv = 0; } else { float h = sec * .5f; dt = Mathf.Max(1e-4f, dt); cp = Vector3.SmoothDamp(cp, p, ref cpv, h, 60, dt); cl = Vector3.SmoothDamp(cl, l, ref clv, h, 60, dt); cf = Mathf.SmoothDamp(cf, f, ref cfv, h, 900, dt); } cam.To(cp, cl, cf, 0, 0);
    }

    // ── 머리 ── 어디로 갈지, 누를지, 얼마나 빨리 내릴지. 덕배랑 시험 손이 같이 쓰고 솜씨만 다름. v는 바닥에서 1초에 몇 미터, nae는 1초에 화면 높이의 몇 배
    Seong seong = Seonggyeok.Of("덕배");      // 노는 버릇. 보라는 더 욕심내고 빨리 치고, 현우는 한참 보고 일찍 그만둠
    void Meori(Sa s, Ma q, float sol, float dt, out Vector2 v, out bool nul, out float nae)
    {
        v = Vector2.zero; nul = false; nae = 0; if (q.dan != s.mode)
        {
            q.dan = s.mode; q.t = q.gan = 0; if (s.mode == Gyeo) { var su = ssu.Goreum(sol, joosa); q.gak = su?.gak ?? 0; q.bal = su?.bal ?? false; q.meom = ssu.goal < 50 && !ssu.Deo(su, q.yok); q.to = q.meom || su == null ? Deomi_(s.w) + new Vector2(Jong(), Jong()) * .02f : su.s + new Vector2(Jong(), Jong()) * Mathf.Lerp(.016f, .005f, sol) * (1 + q.bo); q.to = new Vector2(Mathf.Clamp(q.to.x, s.w == 0 ? -.83f : -.67f, s.w == 0 ? .67f : .83f), Mathf.Clamp(q.to.y, -.35f, .155f)); q.wait = Mathf.Lerp(.42f, .20f, sol) + Rn(0, .18f) + (q.meom ? .15f : 0) + (q.beon == 0 && s.w == 1 ? .25f : 0) + q.saeng * Rn(.7f, 1.3f); if (q != na) q.wait *= Mathf.Lerp(1.7f, .62f, seong.geup); }
            else if (s.mode == Deul) { q.hold = Mathf.Lerp(.34f, .24f, sol) + Rn(0, .14f); q.err = Jong() * Mathf.Lerp(.15f, .05f, sol) * .8f * (1 + q.bo); q.ppa = Mathf.Lerp(3.0f, 5.2f, sol) + Rn(-.4f, .4f); if (q != na) { q.hold *= Mathf.Lerp(1.6f, .75f, seong.geup); q.ppa *= Mathf.Lerp(.90f, 1.12f, seong.him); } q.hwi = false; }
        }
        q.t += dt; if (s.mode == Gyeo) { if (q.t < q.wait) return; var d = q.to - s.h; v = Vector2.ClampMagnitude(d / .09f, Mathf.Lerp(1.3f, 2.2f, sol)); if (d.magnitude < .008f || q.t > q.wait + 2.5f) { q.gan += dt; v = d / .09f; nul = q.gan > .06f; } } else if (s.mode == Deul) { nul = true; if (q.hwi) { nae = q.ppa; return; } if (q.t < q.hold + Mathf.Abs(q.gak) * .25f) return; float o = SseuriRule.Ppareugi(q.beon), ph = s.ttae + o * (.085f - q.err); if (Mathf.Abs(Mathf.Sin(ph)) < Mathf.Max(.10f, o * dt * .8f) || q.t > q.hold + 2.2f) q.hwi = true; }
    }

    // ── 시험 손 ──
    public string Dan => phase; readonly Ma na = new Ma { yok = 1 }; float makT, nolT, nolW; Vector2 makV, siMv; int siF;
    public void Siheom(float skill, float t, ref Vector2 mv, ref bool press)
    {
        if (!saeng || ssu == null || sa[0] == null || !ca) return; var s = sa[0]; float dt = Mathf.Max(.001f, Real.Dt); var f = sa[1]; if (ssu.turn == 1 && !mak) { if (f.mode != Deul) { nolW = !annol && Random.value < .25f + .7f * skill ? .30f + Rn(-.10f, .22f) * (1.3f - skill) : 9; nolT = 0; press = false; } else { nolT += dt; press = f.nol <= 0 && ssu.Deomi(1) >= 2 && nolT > nolW; } na.dan = -1; return; } if (s.mode != Gyeo && s.mode != Deul) { na.dan = -1; return; } if (!s.gal) { na.dan = -1; return; }
        if (mak) { if ((makT -= dt) < 0) { makT = Rn(.10f, .35f); makV = new Vector2(Jong(), Jong()) * 2.4f; } mv = makV * dt * 1080; press = Mathf.Repeat(t, .7f) > .30f; if (press && Mathf.Repeat(t, .7f) > .52f) mv = new Vector2(Jong() * .4f, -4) * dt * 1080; return; }
        na.beon = s.q.beon; na.saeng = Mathf.Lerp(1.15f, .60f, skill); siF = Time.frameCount; siMv = new Vector2(Mathf.Clamp((na.gak - s.gak) * 8, -1, 1), na.bal ? -1 : 0); Meori(s, na, skill, dt, out var v, out press, out float nae); if (nae > 0) { mv = new Vector2(0, -nae * dt * 1080); return; } if (v == Vector2.zero) return; var a = ca.WorldToScreenPoint(stage.TransformPoint(new Vector3(s.h.x, Hov, s.h.y))); var b = ca.WorldToScreenPoint(stage.TransformPoint(new Vector3(s.h.x + v.x * dt, Hov, s.h.y + v.y * dt))); mv = (Vector2)(b - a) * (1080f / Screen.height);
    }
}
