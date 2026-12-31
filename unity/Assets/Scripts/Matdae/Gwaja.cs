using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 과자 따먹기. 넷이 뒷짐 지고 서서, 실에 꿴 과자 세 개(고리, 꽈배기, 단팥빵)를 입으로만 뜯어 먹음. 먼저 다 먹으면 이김. 하나를 다 먹으면 위에 걸린 게 실을 타고 내려옴
// 손짓은 하나. 마우스가 곧 머리고, 과자에 입을 대고 누르면 앙, 문 채로 아래로 끌면 뚝. 문 데가 그대로 파이고, 먹을수록 높은 데만 남아서 까치발을 해야 함
// 많이 물수록 오래 씹어야 해서 그동안은 못 묾. 한 줄에 매달려 있어서 하나가 당기는 동안 옆 애들 과자가 올라가고, 뜯기는 순간 다 같이 출렁함. 확 뜯을수록 빨리 뜯기는 대신 내 과자가 춤을 춤
// 몸은 NolMom(얼음땡에서 쓰는 몸), 손짓 기준은 docs/손짓.md
public class Gwaja : Undong
{
    public static float hard = .18f; protected override int Goal => 1;
    protected override string[] Hello => new[] { "손 쓰면 반칙이야.", "나 이거 삼 초면 다 먹어." }; protected override string[] Again => new[] { "아까 내 거만 높이 달려 있었어. 자리 바꿔.", "또 해." };
    static readonly Nyam.Sik Gwa = new Nyam.Sik { n = 3, beat = .21f, jaw = .75f, hard = .8f, vol = .5f, land = "와작", chew = "바삭", after = -1, crumb = 7, tone = new Color(.88f, .64f, .32f) };
    const float Z0 = 3.1f, Kan = .64f, Ap = .178f, Kkeun_ = .130f, Deol = .22f;      // 선 줄, 애들 사이, 과자까지 앞으로, 뜯기는 만큼, 이만큼 남으면 마저 다 들어감
    static readonly int[] Who = { 0, 1, 3, 5 }, Dwi = { 2, 6, 7, 4, 8, 9 };      // 화면 왼쪽부터 나, 덕배, 지혜, 동수. 뒤에서 구경하는 애들
    static AudioClip Ting => Sfx.New("줄 팅", .4f, (t, r) => Mathf.Sin(6.2832f * (150 + 40 * Mathf.Exp(-t * 20)) * t) * .35f * Mathf.Exp(-t * 11)); static float kkT; static AudioClip Kkik => Sfx.Jin("creak") is var gc && gc ? gc : Sfx.New("줄 끼익", .16f, (t, r) => (Mathf.Sin(6.2832f * (310 + 90 * t) * t) * .12f + ((float)r.NextDouble() - .5f) * .16f) * Mathf.Sin(Mathf.Clamp01(t / .16f) * 3.1416f));

    // 과자 모양. 점으로 나눠 두고 점마다 먹었나를 앎. p는 매단 데서 본 자리(미터), dda는 이만큼 가까우면 이어진 것, tu는 두께 반, mu는 이만큼 가까우면 물림, han은 한입, top은 실 묶인 데
    class Mo { public string n; public float keu, dda, tu, mu, han, top, low, base_; public Vector2[] p; public Vector3 at; public Quaternion turn = Quaternion.identity; }
    static readonly Mo[] mo = new Mo[3]; static Mo Mo_(int g)
    {
        if (mo[g] != null) return mo[g]; var l = new List<Vector2>(); Mo m; if (g == 0) { m = new Mo { keu = 1.9f, dda = .012f, tu = .026f, mu = .034f, han = .037f, top = .030f, base_ = .050f }; for (int j = 0; j < 40; j++) { float a = (j + .5f) / 40 * 6.2832f; l.Add(new Vector2(Mathf.Sin(a) * .030f, -.034f - Mathf.Cos(a) * .030f) * m.keu); } }
        else if (g == 1) { m = new Mo { keu = 1.42f, dda = .008f, tu = .042f, mu = .040f, han = .026f, top = .030f, base_ = .030f }; for (int j = 0; j < 30; j++) l.Add(new Vector2(0, -.010f - .117f * j / 29) * m.keu); }
        else { m = new Mo { keu = 1.5f, dda = .021f, tu = .043f, mu = .026f, han = .036f, top = .030f, base_ = .050f, at = new Vector3(0, -.047f * 1.5f, -.030f * 1.5f), turn = Quaternion.Euler(-90, 0, 0) }; for (int y = -4; y <= 4; y++) for (int x = -4; x <= 4; x++) { var q = new Vector2(x + (y & 1) * .5f, y * .9f) * .0165f; if (q.magnitude < .068f) l.Add(q + new Vector2(0, -.0705f)); } }
        m.n = "gwa" + g; m.p = l.ToArray(); foreach (var q in l) m.low = Mathf.Min(m.low, q.y); return mo[g] = m;
    }
    // 입에 문 조각. 끝부터 오물오물 들어감
    class Jo { public Mo g; public Transform t; public Ip ip; public List<int> l; public float T; }

    class Meok
    {
        public Kid k; public NolMom m; public int i, left, beon, rank, heot; public Mo g; public Jo jo; public int sae; public float slide; public readonly Transform[] gi = new Transform[2]; public float x0, ip, si, ang, mulT, raw, dang, sok, h0, time, apz, up; public Vector2 w, h; public bool mul, jwi, done;      // w는 마우스가 가리키는 입 자리, h는 진짜 입 자리(선 데서 옆, 위)
        public float ny, nv; public Vector2 p, v, off; public bool[] ate; public Transform snack; public Ip mark; public Cord sil; public readonly Vector3[] sp = new Vector3[9]; public Chul bx, by, tilt, tt, kick;
        public Vector2 see, err; public float next, said; public bool teu;
    }
    readonly List<Meok> all = new List<Meok>(); readonly List<NolMom> dwi = new List<NolMom>(); Meok Na; Cord rope; readonly Vector3[] rp = new Vector3[64]; float clock, heunT, heunIn, sayIn, gain = 1.8f; int ranks; bool live, yeon; Sibeom card; float muT; Vector3 cp, cl; float cf;

    protected override IEnumerator Rounds()
    {
        yield return Charigi(); if (Sibeom.Cheoeum("과자")) yield return Yeonseup();
        phase = "준비"; Saegwaja(); hud.Tag(); Shot(0, true); Sam("손은 뒤로."); for (float t = 0; t < 1.7f; t += Time.deltaTime) { Hana(Time.deltaTime, false); yield return null; }
        Sam("준비"); gwan.base_[0] = gwan.base_[1] = 0; for (float t = 0, w = R(.7f, 1.3f); t < w; t += Time.deltaTime) { Hana(Time.deltaTime, false); yield return null; }
        phase = "과자"; live = true; Play(Whistle, .5f); hud.Tag(); gwan.Up(0, .6f, 1.4f); gwan.Up(1, .6f, 1.4f); heunIn = R(7, 9); foreach (int q in Enumerable.Range(0, dwi.Count)) if (q % 2 == 0) dwi[q].Eung(q * .37f);
        float end = -1; while (end < 0 || clock < end) { float dt = Time.deltaTime; clock += dt; Seonsaeng(dt); Hana(dt, true); if (end < 0 && (Na.done || ranks >= 3 || clock > 75)) { end = clock + .75f; } yield return null; }
        yield return Kkeut();
    }

    // ── 차리기 ──
    IEnumerator Charigi()
    {
        phase = "모임"; score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); hud.Tag(); talk.Hint(); Fresh_(); all.Clear(); dwi.Clear(); haen.Clear(); clock = 0; ranks = 0; live = yeon = false; sayIn = 1.5f; heunT = 9; Buri.quiet = true; Eye(false); son.Hide(); left.Hide(); float yaw = stage.eulerAngles.y + 180;
        for (int i = 0; i < 4; i++) { var k = kid[Who[i]]; var e = new Meok { k = k, i = i, x0 = (i - 1.5f) * Kan }; all.Add(e); k.set = true; k.m.Stand(new Vector2(e.x0, Z0), -Mathf.PI / 2); e.m = NolMom.On(k.f); e.m.Put(W(new Vector3(e.x0, k.y, Z0)), yaw); if (k.id == 0) Na = e; e.sil = new Cord(stage, thread, 9, 5); set_.Add(e.sil.go); e.next = R(.3f, .9f); }
        float[] X = { -1.72f, -1.22f, -.64f, .02f, .66f, 1.24f }, Y = { 1.5f, 1.95f, 2.2f, 2.0f, 2.25f, 1.85f }; for (int q = 0; q < 6; q++) { var k = kid[Dwi[q]]; k.set = true; k.m.Stand(new Vector2(X[q], Z0 + Y[q]), -Mathf.PI / 2); var m = NolMom.On(k.f); m.Put(W(new Vector3(X[q], k.y, Z0 + Y[q])), yaw - X[q] * 9); m.Gidarim(q * 1.7f); m.t.bogi = W(new Vector3(X[q] * .3f, 1.0f, Z0)); dwi.Add(m); }
        yield return null; yield return null; foreach (var e in all) { e.ip = L(e.m.Lips).y; var q = e; e.m.Jja((n, dt) => Mom_(q, n, dt), (n, dt) => Son_(q, n)); }
        foreach (int s in new[] { -1, 1 }) { var p = Put("줄 기둥", Stuff.One.Rod, whiteMat, new Vector3(s * 1.36f, .78f, Z0 - Ap)); p.localScale = new Vector3(.05f, .78f, .05f); set_.Add(p.gameObject); } rope = new Cord(stage, ropeMat, 64, 6); set_.Add(rope.go); SamAt(new Vector2(1.80f, Z0 - .10f), new Vector2(-1, -.42f)); sam.lookW = 1;
        Saegwaja(); Hana(.016f, false);
    }
    // 새 과자로 갈아 달기. 첫 판은 고리 과자
    void Saegwaja()
    {
        int g = Mathf.Max(0, kind); foreach (var e in all)
        {
            Jeo(e); if (e.snack) { e.mark.Back(); Destroy(e.snack.gameObject); e.snack = null; } e.sae = 0; for (int j = 0; j < 2; j++) { if (e.gi[j]) Destroy(e.gi[j].gameObject); e.gi[j] = Put("걸린 과자", null, null, Vector3.zero); set_.Add(e.gi[j].gameObject); var m = Mo_(Kind(g, j + 1)); var t = Part(m.n, m.at, null, e.gi[j]); t.localRotation = m.turn; t.localScale = Vector3.one * m.keu; } Dalgi(e, g); e.slide = 0; e.beon = e.rank = 0; e.done = e.mul = e.jwi = false; e.ang = e.si = e.dang = e.raw = 0; e.ny = e.nv = 0; e.w = e.h = Vector2.zero; e.v = new Vector2(R(-.25f, .25f), 0); e.p = new Vector2(e.x0, Mae(e) - Sil(e)); e.m.nyam.Stop(); e.m.Pyo(null);
        }
    }
    public static float gak = -34; public static int kind = -1; static int Kind(int g, int j) => (g + j) % 3;
    void Dalgi(Meok e, int g) { g = Kind(g, e.sae); e.g = Mo_(g); e.snack = Put("과자", null, null, Vector3.zero); set_.Add(e.snack.gameObject); e.mark = Body_(e.g, e.snack); e.ate = new bool[e.g.p.Length]; e.left = e.ate.Length; }
    // 다 먹었으면 위에 걸린 게 실을 타고 내려옴
    void Daeum(Meok e) { e.mark.Back(); Destroy(e.snack.gameObject); e.sae++; e.slide = .42f; if (e.gi[e.sae - 1]) Destroy(e.gi[e.sae - 1].gameObject); Dalgi(e, Mathf.Max(0, kind)); e.p = new Vector2(e.x0, Mae(e) - Sil(e)); e.v = Vector2.zero; Sfx.Play(e.m.Ear, "seuk", .25f, 1.3f); }
    Ip Body_(Mo g, Transform up) { var t = Part(g.n, g.at, null, up); t.localRotation = g.turn; t.localScale = Vector3.one * g.keu; return new Ip(t, new Color(.95f, .84f, .60f)); }
    void Jeo(Meok e) { if (e.jo == null) return; e.jo.ip.Back(); if (e.jo.t) Destroy(e.jo.t.gameObject); e.jo = null; }
    // 먹힌 자리에 동그라미를 겹쳐 놓아 도려냄. 남은 데서 먼 점부터
    static readonly List<Vector4> hole = new List<Vector4>(); static void Pa(Mo g, System.Func<int, bool> gone, Ip ip)
    {
        hole.Clear(); int n = g.p.Length; var d = new float[n]; var l = new List<int>(); for (int j = 0; j < n; j++) { if (!gone(j)) continue; float q = 9; for (int k = 0; k < n; k++) if (!gone(k)) q = Mathf.Min(q, (g.p[k] - g.p[j]).sqrMagnitude); d[j] = Mathf.Sqrt(q); l.Add(j); } l.Sort((x, y) => d[y].CompareTo(d[x])); var inv = Quaternion.Inverse(g.turn); var c = new List<(Vector2 p, float r)>();
        foreach (int j in l) { float r = Mathf.Min(g.tu, d[j] + .007f); if (r < .012f && c.Count > 0) break; bool in_ = false; foreach (var q in c) if ((q.p - g.p[j]).magnitude < q.r * .62f) { in_ = true; break; } if (in_) continue; c.Add((g.p[j], r)); if (c.Count >= 32) break; } foreach (var q in c) { var o = inv * ((Vector3)q.p - g.at) / g.keu; hole.Add(new Vector4(o.x, o.y, o.z, q.r)); } ip.Geuri(hole);
    }
    // 실에 이어진 데만 남기고, 떨어져 나온 건 문 데서 가까운 차례로
    static List<int> Tteoreojin(Meok e)
    {
        int n = e.ate.Length; var on = new bool[n]; var q = new Queue<int>(); for (int j = 0; j < n; j++) if (!e.ate[j] && e.g.p[j].magnitude < e.g.top) { on[j] = true; q.Enqueue(j); } while (q.Count > 0) { int j = q.Dequeue(); for (int k = 0; k < n; k++) if (!on[k] && !e.ate[k] && (e.g.p[k] - e.g.p[j]).magnitude < e.g.dda) { on[k] = true; q.Enqueue(k); } } var l = new List<int>(); for (int j = 0; j < n; j++) if (!e.ate[j] && !on[j]) l.Add(j); return l;
    }
    protected override void Wipe() { if (card) card.Chiwo(); foreach (var e in all) { Jeo(e); e.mark?.Back(); if (e.m) e.m.Off(); e.k.set = false; } foreach (var m in dwi) if (m) m.Off(); foreach (int q in Dwi) kid[q].set = false; all.Clear(); dwi.Clear(); cam.keep.Clear(); base.Wipe(); }

    // ── 연습 ── 나만 가까이. 한 번 뜯어 보면 시작. 이야기에서는 옆에 선 덕배가 먼저 한 번 해 보임
    Meok bo; Vector2 boD; bool boJ; float boX;
    IEnumerator Boyeo(Meok e)
    {
        bo = e; boX = 0; card.Nugu(e.k.name + " 먼저"); card.Mat(0); Mal(e, true, "야, 봐 봐. 이빨로 꽉 물고 확 당겨."); for (float t = 0; t < .9f; t += Time.deltaTime) { card.Mat(0); Hana(Time.deltaTime, false); yield return null; }
        float u = 0, y0 = card.Gil_(0).y, span = Mathf.Abs(card.Gil_(.62f).y - y0); int was = e.beon; for (float t = 0; t < 7 && u < 1; t += Time.deltaTime)
        {
            float dt = Time.deltaTime, k = Gakka(e, out int j); if (e.beon > was || e.mul || k < e.g.mu * .7f || u > .24f) u += dt / 2.3f; u = Mathf.Min(u, 1); var a = card.Gil_(u); boJ = a.z > .5f && e.beon == was; boD = Vector2.zero; if (e.mul) boD.y = (a.y - y0) / span * .62f; else if (u < .24f && j >= 0) boD = Vector2.ClampMagnitude((Jom(e, j) - Ip_(e)) * 7 * dt, .55f * dt); if (e.mul) { y0 = a.y; }
            card.Mat(u); Hana(dt, false); boD = Vector2.zero; yield return null; if (u > .66f && e.beon == was) { u = 0; y0 = card.Gil_(0).y; }
        }
        boJ = false; bo = null; for (float t = 0; t < .5f; t += Time.deltaTime) { Hana(Time.deltaTime, false); yield return null; }
    }
    IEnumerator Yeonseup()
    {
        phase = "연습"; yeon = true; Shot(0, true); foreach (var e in all) if (e != Na) e.m.t.bogi = Na.m.Head; card = Sibeom.Pyeo(hud, "과자", "물고 당기기", "", Sibeom.Kkeulgi, 2.1f, true); if (story) { yield return Boyeo(all[1]); card.Nugu("내 차례", true); } int was = Na.beon; while (Na.beon == was) { Hana(Time.deltaTime, false, true); yield return null; }
        card.Jal(); for (float t = 0; t < 1.0f; t += Time.deltaTime) { Hana(Time.deltaTime, false, true); yield return null; } yeon = false; foreach (var e in all) e.m.t.bogi = null;
    }

    // ── 한 장 ──
    void Hana(float dt, bool go, bool na = false)
    {
        if (dt <= 0) return; sayIn -= dt; foreach (var e in all) { Vector2 d = Vector2.zero; bool jwi = false; if (e == bo) { d = boD; jwi = boJ; } else if (e == Na) { if (go || na) { d = Sonnol.Gan * gain; jwi = Pad.Hit; } } else if (go) { Meori(e, e.k.skill, dt, out d, out jwi); d *= dt; } Umjik(e, d, jwi, dt); } Bikyeo(); Jul(dt); foreach (var e in all) { Geuri(e); Omul(e, dt); } Rope(); Shot(dt);
    }
    // 입이 있는 자리
    Vector2 Ip_(Meok e) => new Vector2(e.x0 + e.h.x, e.ip + e.h.y); static Vector2 Gau(Meok e) => e.p + new Vector2(0, e.g.low * .5f); static Vector2 Jom(Meok e, int j) => e.p + e.g.p[j];
    static bool Kkok(Meok e, int j) => e.left > e.ate.Length * .42f && e.g.p[j].magnitude < e.g.top;      // 실 묶인 데는 웬만큼 먹은 다음에
    float Gakka(Meok e, out int best) { float q = 9; best = -1; if (e.slide > 0) return q; var m = Ip_(e); for (int j = 0; j < e.ate.Length; j++) { if (e.ate[j] || Kkok(e, j)) continue; float d = (Jom(e, j) - m).magnitude; if (d < q) { q = d; best = j; } } return q; }
    const float Max_ = .158f; static float Wi(float y) => y < .10f ? y : .10f + (Max_ - .10f) * (1 - Mathf.Exp(-(y - .10f) / (Max_ - .10f)));      // 까치발은 갈수록 안 올라감

    // 옆 애랑 머리가 박히지 않게 비켜 줌. 나는 안 밀리고 애들이 비킴
    void Bikyeo() { for (int i = 0; i + 1 < all.Count; i++) { var a = all[i]; var b = all[i + 1]; float o = .375f - (b.x0 + b.w.x - a.x0 - a.w.x); if (o <= 0) continue; float u = a == Na ? 0 : b == Na ? 1 : .5f; a.w.x -= o * u; b.w.x += o * (1 - u); a.h.x = a.w.x; b.h.x = b.w.x; } }

    void Umjik(Meok e, Vector2 d, bool jwi, float dt)
    {
        e.si -= dt; if (e.slide > 0 && (e.slide -= dt) <= 0) { Sfx.Play(e.m.Ear, "tok", .25f, 1.2f); e.nv -= .55f; } bool mak = jwi && !e.jwi; e.jwi = jwi; if (e.done) return;
        if (e.mul)
        {
            // 물고 당기기. 갈수록 뻑뻑함
            e.mulT += dt; e.raw = Mathf.Max(-.04f, e.raw - d.y + dt * .02f); e.sok = Mathf.Lerp(e.sok, Mathf.Max(0, -d.y / dt), 1 - Mathf.Exp(-dt / .045f)); e.w.x = Mathf.Clamp(e.w.x + d.x * .3f, -.20f, .20f); e.dang = e.raw < 0 ? e.raw * .4f : .178f * (1 - Mathf.Exp(-e.raw / .37f)); e.h = new Vector2(e.w.x, e.h0 - e.dang);
            if (e.dang > .02f && e.dang < Kkeun_ && Mathf.Abs(Time.time - kkT) > .7f && Random.value < dt * (6 + 26 * e.sok)) { kkT = Time.time; Sfx.Play(e.m.Ear, Kkik, .16f, R(1.0f, 1.2f) + e.dang * 3); } if (!jwi && e.mulT > .12f) Noa(e, .4f); else if (e.dang > Kkeun_) Tteut(e); else if (e.mulT > 2.6f) { Noa(e, 1); e.si = .35f; if (e == Na) Snd("creak", .2f, 1.8f); }
        }
        else
        {
            // 누르고 있는 동안 입을 벌리고 다님. 닿으면 물림
            e.w += d; e.w = new Vector2(Mathf.Clamp(e.w.x, -.20f, .20f), Mathf.Clamp(e.w.y, -.15f, .20f)); e.h = new Vector2(e.w.x, Wi(e.w.y)); if (jwi && e.si <= 0 && e.ang <= 0 && (mak || e.teu)) { e.ang = .001f; e.teu = false; if (e == Na) Snd("jjeok", .10f, 1.5f); } if (mak && e.si > 0) e.teu = true; if (!jwi && e.si > 0) e.teu = false;
            if (e.ang > 0) { e.ang += dt; if (Gakka(e, out _) < e.g.mu) Mul(e); else if (e.ang > 1.5f || !jwi && e.ang > .13f) { e.ang = 0; e.heot++; e.si = .24f; e.m.Pyo("aya", .30f); Sfx.Play(e.m.Ear, "tagak", .20f * Near(e.k) + .05f, 1.3f); e.kick.v += .5f; if ((Gau(e) - Ip_(e)).magnitude < .15f) e.v += new Vector2(Mathf.Sign(Gau(e).x - Ip_(e).x) * R(.25f, .5f), .1f); } }
        }
    }
    void Mul(Meok e) { e.mul = true; e.ang = 0; e.mulT = e.raw = e.dang = e.sok = 0; e.h0 = e.h.y; e.off = e.p - Ip_(e); e.v = Vector2.zero; e.m.Pyo(null); Sfx.Play(e.m.Ear, "clack", .28f, 1.5f); e.kick.v -= .35f; if (e == Na && Time.time - muT > .3f) { muT = Time.time; Thud(.035f); Rumble(.35f, .05f); } }
    void Noa(Meok e, float k) { e.mul = false; e.dang = 0; e.w.y = e.h.y; e.si = Mathf.Max(e.si, .18f); e.v = new Vector2(R(-.5f, .5f), .3f) * k; e.nv += 1.0f * k; e.m.nyam.tug = 0; }
    // 뚝. 문 데가 파이고, 실에서 떨어져 나온 데까지 입에 딸려 옴. 많이 물수록 오래 씹음
    void Tteut(Meok e)
    {
        float s = Mathf.Clamp01((e.sok - .8f) / 3.2f); e.mul = false; e.beon++; var m = Ip_(e); e.p = m + e.off; int n = e.ate.Length; var got = new List<int>(); for (int j = 0; j < n; j++) if (!e.ate[j] && (Jom(e, j) - m).magnitude < e.g.han) got.Add(j); if (got.Count == 0) { Gakka(e, out int b); if (b >= 0) got.Add(b); } foreach (int j in got) e.ate[j] = true; var tt = Tteoreojin(e); foreach (int j in tt) e.ate[j] = true; e.left = e.ate.Count(x => !x); bool all_ = e.left <= n * Deol; if (all_) { for (int j = 0; j < n; j++) if (!e.ate[j]) { e.ate[j] = true; tt.Add(j); } e.left = 0; }
        got.AddRange(tt); var o = m - e.p; got.Sort((x, y) => (e.g.p[x] - o).sqrMagnitude.CompareTo((e.g.p[y] - o).sqrMagnitude)); Pa(e.g, j => e.ate[j], e.mark); float big = got.Count / (float)n; Jeo(e); if (got.Count > 3) { var t = Put("입에 문 것", null, null, Vector3.zero); set_.Add(t.gameObject); e.jo = new Jo { g = e.g, t = t, ip = Body_(e.g, t), l = got }; Pa(e.g, j => !got.Contains(j), e.jo.ip); }
        e.m.nyam.Snap(.5f + .5f * s); e.m.nyam.Bite(Gwa, .35f + 1.6f * big); e.si = .22f + 3.0f * big; e.dang = 0; e.w.y = e.h.y; e.kick.v += 1.1f + 1.5f * s; Sfx.Play(e.m.Ear, Ting, .5f * (e == Na ? 1 : .5f), .9f + .3f * s); e.nv += .9f + 1.1f * s; e.v = new Vector2(R(-1, 1) > 0 ? .35f : -.35f, .35f) * (.4f + 1.1f * s); foreach (var q in all) if (q != e) { float f = Mathf.Abs(q.i - e.i); q.nv -= (.65f + .8f * s) / f; q.v.x += R(-.4f, .4f) * (.4f + s) / f; }
        if (e == Na) { Thud(.05f + .03f * s); Rumble(.7f, .08f); cam.Shake(.10f + .10f * s); cam.Punch(.18f); } if (!all_) return; if (yeon) e.snack.gameObject.SetActive(false); else if (e.sae < 2) { Daeum(e); if (e.k.id == 5) Mal(e, false, e.sae == 1 ? "꽈배기다." : "빵이다, 빵."); } else Da(e); if (e == Na && !yeon && big > .30f && sayIn < 2) { sayIn = 0; var h = kid[2]; if (haen.Add("조금")) { sayIn = 5; Tell(h, "야, 조금씩 물어! 씹느라 더 늦어!"); } }
    }
    // 입에 문 조각이 줄어듦. 머리에 붙어 다님
    void Omul(Meok e, float dt)
    {
        var o = e.jo; if (o == null) return; o.T += dt; int n = Mathf.Min(o.l.Count, Mathf.CeilToInt(dt > 0 ? (o.T > .09f ? 1 : 0) : 0)); if (n > 0) { o.T -= .045f; o.l.RemoveRange(0, n); if (o.l.Count <= 2) { Jeo(e); return; } var l = o.l; Pa(o.g, j => !l.Contains(j), o.ip); } var h = e.k.f.HeadBone; if (o.t.parent != h) o.t.SetParent(h, true); o.t.rotation = stage.rotation; var ny = e.m.nyam; o.t.position = ny.Lips + ny.Way * .016f - o.t.rotation * (Vector3)o.g.p[o.l[0]];
    }
    void Da(Meok e)
    {
        e.done = true; e.rank = ++ranks; e.time = clock; e.snack.gameObject.SetActive(false); e.left = 0; e.m.nyam.Bite(Gwa, .8f); e.k.a.Face(2); e.m.Igim(e.i * .19f); int t = Blue(e.k) ? 0 : 1; gwan.Up(t, e.rank == 1 ? 1 : .6f, 2); if (e.rank == 1) { Snd("yay", .4f); for (int q = 0; q < dwi.Count; q++) { if (Blue(Dwi[q]) == Blue(e.k)) { dwi[q].Igim(q * .23f); kid[Dwi[q]].a.Face(2); } else dwi[q].Gugyeong(q * 1.3f, .2f); } } if (e != Na) Mal(e, true, e.k.id == 1 ? new[] { "나 다 머어따!", "내가 일등!" } : e.k.id == 5 ? new[] { "하나 더 없어요?", "맛있다." } : new[] { "나 다 먹었어!", "먹었다!" }); else Tell(My, "머어따!", "다 머거따!");
    }
    // 한 말은 그 판에서 또 안 함
    readonly HashSet<string> haen = new HashSet<string>(); void Mal(Meok e, bool now, params string[] s) { if (sayIn > 0 && !now) return; s = s.Where(x => !haen.Contains(x)).ToArray(); if (s.Length == 0) return; var w = s[Random.Range(0, s.Length)]; haen.Add(w); sayIn = R(4, 6.5f); Tell(e.k, w); }

    // ── 줄 ── 물고 당기는 데는 내려오고 나머지는 올라감. 과자는 실에 매달린 추
    float Mae(Meok e) => e.ip + .54f + e.ny;      // 매듭 높이
    static float Sil(Meok e) => .54f - e.g.base_ + e.g.low;      // 실 길이. 과자 맨 아래가 입보다 조금 위라 턱을 들어야 닿음
    void Jul(float dt)
    {
        int n = Mathf.Clamp(Mathf.CeilToInt(dt / .005f), 1, 24); float s = dt / n; for (int u = 0; u < n; u++)
        {
            foreach (var e in all)
            {
                float L_ = Sil(e), to = heunT < 1.7f ? .062f * Mathf.Sin(heunT * 11 + e.i * .9f) * Mathf.Sin(heunT / 1.7f * 3.1416f) : 0; foreach (var q in all) if (q != e && q.mul && q.dang > 0) to += q.dang * (Mathf.Abs(q.i - e.i) == 1 ? .72f : .45f);
                if (e.mul) { var p = Ip_(e) + e.off; float dx = p.x - e.x0, y = p.y + Mathf.Sqrt(Mathf.Max(.02f, L_ * L_ * 1.06f - dx * dx)) - (Mae(e) - e.ny); e.ny = Mathf.Lerp(e.ny, Mathf.Min(y, to), 1 - Mathf.Exp(-45 * s)); e.nv = 0; e.p = p; e.v = Vector2.zero; }
                else { e.nv += ((to - e.ny) * 205 - e.nv * 3.9f) * s; float w = e.ny; e.ny += e.nv * s; var c = new Vector2(e.x0, Mae(e)); e.v.y -= 9.8f * s; e.v *= 1 - .55f * s; e.p += e.v * s; var d = e.p - c; float l = d.magnitude; if (l > L_) { d /= l; e.p = c + d * L_; float o = Vector2.Dot(e.v - new Vector2(0, e.nv), d); if (o > 0) e.v -= d * o; } }
            }
        }
        heunT += dt;
    }
    void Geuri(Meok e)
    {
        e.apz = Mathf.Lerp(e.apz == 0 ? Ap : e.apz, e.mul ? .150f : Ap, .3f); var t = new Vector3(e.p.x, e.p.y, Z0 - e.apz); var c = new Vector3(e.x0, Mae(e), Z0 - Ap); for (int j = 0; j < 2; j++) if (e.gi[j]) { e.gi[j].localPosition = c + new Vector3(j == 0 ? -.075f : .075f, -.012f, .012f * j); e.gi[j].localRotation = Quaternion.Euler(0, 0, 5 * Mathf.Sin(Time.time * 2.3f + e.i + j * 2) - e.nv * 6); } if (e.slide > 0) { float u = 1 - e.slide / .42f; t = Vector3.Lerp(c + new Vector3(0, -.012f, 0), t, u * u * (1.6f - .6f * u)); } if (e.snack && !e.done) { e.snack.localPosition = t; e.snack.localRotation = Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(Vector3.up, (c - t).normalized, .8f)) * Quaternion.Euler(0, e.mul ? 0 : 16 * Mathf.Sin(Time.time * 1.7f + e.i * 2.1f), 0); }
        if (e.done) { for (int i = 0; i < 9; i++) e.sp[i] = c + new Vector3(.011f * Mathf.Sin(Time.time * 3.1f + i * .35f) * i, -.27f * i / 8, 0); } else { if (e.slide > 0) t = new Vector3(e.p.x, e.p.y, Z0 - e.apz); float loose = Mathf.Max(0, Sil(e) - (c - t).magnitude); for (int i = 0; i < 9; i++) { float u = i / 8f; e.sp[i] = Vector3.Lerp(t, c, u) + new Vector3(loose * .9f * Mathf.Sin(u * 3.1416f), 0, 0); } } e.sil.Draw(e.sp, _ => .0017f);
    }
    void Rope()
    {
        var k = new List<Vector2> { new Vector2(-1.36f, 1.545f) }; foreach (var e in all) k.Add(new Vector2(e.x0, Mae(e))); k.Add(new Vector2(1.36f, 1.545f)); var hand = new Vector3(1.565f, 1.16f + .05f * (heunT < 1.7f ? Mathf.Sin(heunT * 11) : 0), Z0 - .15f); int n = rp.Length - 6;
        for (int i = 0; i < n; i++) { float u = i / (n - 1f) * (k.Count - 1); int a = Mathf.Min((int)u, k.Count - 2); float f = u - a; var p = Vector2.Lerp(k[a], k[a + 1], f); p.y -= .010f * 4 * f * (1 - f); rp[i] = new Vector3(p.x, p.y, Z0 - Ap); } for (int i = 0; i < 6; i++) rp[n + i] = Vector3.Lerp(new Vector3(1.372f, 1.535f, Z0 - Ap), hand, (i + 1) / 6f); rope.Draw(rp, _ => .0085f); sam.right = W(hand); sam.rightW = 1; sam.look = Na.m.Head;
    }
    void Seonsaeng(float dt) { heunIn -= dt; if (heunIn > 0 || !live) return; heunIn = R(5, 8); heunT = 0; Snd("creak", .22f, 1.4f); if (sayIn < 1) { sayIn = 3; Sam("이것도 먹어 봐라.", "어허, 어디 보자."); } }

    // ── 몸 ── 입은 마우스 자리에 딱 맞고, 엉덩이랑 등은 조금 늦게 따라옴
    void Mom_(Meok e, Ttwigi.TamNol q, float dt)
    {
        float x = -e.h.x, y = e.h.y + e.kick.To(0, 4.2f, .30f, dt) * -.05f, ch = Mathf.SmoothStep(0, 1, (y + .02f) / .115f) * 27, up = Mathf.Clamp(y - .131f * Mathf.Sin(ch * Mathf.Deg2Rad) + .062f * (1 - Mathf.Cos(ch * Mathf.Deg2Rad)), 0, .108f), dn = Mathf.Max(0, -y), t = Time.time + e.i * 1.37f; float hx = e.bx.To(x * .55f, 3.0f, .62f, dt), lean = e.tt.To(e.mul ? 1 : 0, 4, .7f, dt), dance = live && !e.mul ? 1 : .35f; e.up = Mathf.Lerp(e.up, up, 1 - Mathf.Exp(-dt * 22));
        q.Eong(hx + .008f * Mathf.Sin(t * 2.3f), up - dn * .96f - .006f + .006f * Mathf.Sin(t * 9) * dance, .010f - .42f * dn - .035f * lean + ch * .0009f); float ro = -Mathf.Atan2(x - hx, .47f) * Mathf.Rad2Deg, ti = e.tilt.To(ro, 5, .55f, dt), pi = 4 + 62 * dn + 6 * lean - 20 * up - ch * .16f; q.Deung(pi, -26 * x, ti, .5f, .8f);
        q.Gogae(-ch - 15 * dn + 6 * lean, -14 * x, ti * .35f - 26 * x); for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1, side = Mathf.Max(0, -x * s - .05f) * .42f; q.Kkachi(i, .045f + .10f * dn, (.022f + .02f * dn) * s, Mathf.Clamp(e.up + side + .010f * dance * Mathf.Max(0, Mathf.Sin(t * 9 + (i == 0 ? 0 : 1.6f))), 0, .112f), 9 + 90 * dn); }
        float mz = -.131f - .012f * lean - (e.ang > 0 ? .016f : 0); q.ip = W(new Vector3(e.x0 - x, e.ip + y, Z0 + mz)); q.ipW = 1; var ny = e.m.nyam; if (e.ang > 0) ny.Come(ny.Lips + ny.Way * .02f, 1); ny.tug = e.mul ? Mathf.Clamp(.22f + e.dang / Kkeun_ * .8f, 0, 1) : 0; if (live && !e.mul && e.ang <= 0 && !ny.Chewing) e.m.Pyo(y > .118f ? "him" : null);
    }
    void Son_(Meok e, Ttwigi.TamNol q) => q.Dwitjim();

    // ── 카메라 ── 앞에서 넷 다. 연습할 땐 나만 가까이
    void Shot(float dt, bool cut = false)
    {
        Vector3 p, l; float f, g_ = gak * Mathf.Deg2Rad; if (yeon) { boX = Mathf.MoveTowards(boX, bo != null ? 1 : 0, dt * 1.8f); float x_ = Mathf.Lerp(Na.x0, all[1].x0 - .12f, Mathf.SmoothStep(0, 1, boX)), r_ = Mathf.Lerp(1.85f, 2.05f, boX); p = new Vector3(x_ + r_ * Mathf.Sin(g_ * 1.1f), 1.05f, Z0 - r_ * Mathf.Cos(g_ * 1.1f)); l = new Vector3(x_ - .10f, .985f, Z0); f = 33; } else { l = new Vector3(.05f, 1.0f, Z0); p = l + new Vector3(2.85f * Mathf.Sin(g_), .10f, -2.85f * Mathf.Cos(g_)); f = 36.5f; if (live && Na.mul) p += (new Vector3(Na.x0, 1, Z0) - p) * .06f; }
        cam.clear = true; Glide(p, l, f, .32f, cut); gain = Sonnol.Nopi((new Vector3(Na.x0, 1, Z0) - p).magnitude, f);
    }

    // ── 끝 ──
    IEnumerator Kkeut()
    {
        live = false; phase = "들어옴"; int rank = Na.done ? Na.rank : 4; bool win = rank == 1; var dk = all.First(e => e.k == Deok); score[dk.done && (!Na.done || dk.rank < rank) ? 1 : 0] = 1; hard = Mathf.Clamp(hard + (win ? .13f : rank == 2 ? .02f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {rank}등 {clock:0.0}초, {Na.beon}입 헛물기 {Na.heot}, 남은 것 {string.Join(" ", all.Select(e => $"{e.k.name} {(e.done ? e.time.ToString("0.0") + "초" : e.sae + "개")}{e.beon}입"))}";
        hud.low = true; hud.Big(rank == 4 ? "꼴찌" : rank + "등", 1.6f, win ? Gold : rank < 4 ? Cream : Pale); Snd(win ? "win" : rank < 4 ? "ting" : "lose", .7f); foreach (var e in all) { e.mul = false; e.m.nyam.tug = 0; if (e.done) continue; e.k.a.Face(4); e.m.Pyo(e == Na || e.k.id == 1 ? "ul" : null, 9); e.m.Jim(e.i * .6f); } if (Na.done && !win) { Na.m.Baksu(.1f); }
        var who = win || !all.Any(e => e.rank == 1) ? Na : all.First(e => e.rank == 1); float mx = Mathf.Lerp(who.x0, Na.x0, .5f), wide = Mathf.Abs(who.x0 - Na.x0); bool said = false; for (float t = 0; t < 2.5f; t += Time.deltaTime) { float dt = Time.deltaTime; Jul(dt); foreach (var e in all) { Geuri(e); Omul(e, dt); } Rope(); cam.clear = true; Glide(new Vector3(mx + .22f, 1.06f, Z0 - 2.02f - wide * .75f), new Vector3(mx, 1.03f, Z0), 34, .45f); if (!said && t > .9f) { said = true; if (win) Tell(Deok, "내 거만 높이 달려 있었어.", "아, 거의 다 먹었는데.", "너 언제 다 먹었냐?"); else if (who.k == Deok) Tell(Deok, "봤냐? 봤지?", "나 급식도 이렇게 먹어."); else if (who.k.id == 5) Tell(who.k, "한 개만 더 주면 안 돼요?"); else Tell(who.k, "입천장 다 까졌어.", "헤헤, 이겼다."); } yield return null; }
        foreach (var e in all) { e.m.Off(); e.k.set = false; } foreach (var m in dwi) m.Off(); foreach (int q in Dwi) kid[q].set = false; sam.rightW = 0; hud.low = false; if (rank < 4) yield return Stamp(rank); else place_ = 4;
    }

    // ── 딴 애들 머리 ── 시험 손도 같은 머리. 과자를 조금 늦게 보고, 솜씨만큼 빗나감
    void Meori(Meok e, float s, float dt, out Vector2 go, out bool jwi)
    {
        go = Vector2.zero; jwi = false; e.next -= dt; if (e.done) return; if (e.mul) { jwi = true; if (e.mulT > Mathf.Lerp(.34f, .08f, s)) go = new Vector2(0, -Mathf.Lerp(.75f, 2.8f, s)); return; }
        var m = Ip_(e); int N = e.ate.Length; float best = -99; var to = Gau(e); for (int j = 0; j < N; j++) { if (e.ate[j] || Kkok(e, j)) continue; int n = 0; var q = Jom(e, j); for (int k = 0; k < N; k++) if (!e.ate[k] && (e.g.p[k] - e.g.p[j]).magnitude < e.g.han) n++; float g = 24f * n / N * Mathf.Lerp(.4f, 1.6f, s) - (q - m).magnitude * 20 - Mathf.Max(0, q.y - e.ip - Mathf.Lerp(.085f, .145f, s)) * 200; if (g > best) { best = g; to = q; } }
        to -= new Vector2(e.x0, e.ip); e.see = Vector2.Lerp(e.see, to + e.v * Mathf.Lerp(0, .09f, s), 1 - Mathf.Exp(-dt / Mathf.Lerp(.26f, .06f, s))); var aim = e.see + e.err; aim.y = Mathf.Min(aim.y, .165f); if (e.next > .25f) aim.y -= .040f; go = Vector2.ClampMagnitude((aim - e.w) * Mathf.Lerp(5, 15, s), Mathf.Lerp(.45f, 1.8f, s)); if (e.ang > 0) { jwi = e.ang < Mathf.Lerp(.75f, .35f, s); return; }
        if (e.next < 0 && e.si <= 0 && (to - e.h).magnitude < Mathf.Lerp(.075f, .042f, s) && !e.jwi) { jwi = true; e.err = new Vector2(Bell(), Bell()) * Mathf.Lerp(.034f, .005f, s); e.next = R(.35f, .8f) * Mathf.Lerp(2.7f, .7f, s); } if (e.next < -1.2f) { e.next = R(.1f, .4f); e.err = new Vector2(Bell(), Bell()) * .02f; }
        if (e.ny > .075f && sayIn < 0 && Na.mul && e.k == Deok) Mal(e, false, "야, 당기지 마!", "내 거 올라가잖아!", "아 좀 놔 봐!", "선생님, 얘 자꾸 당겨요!"); else if (e.ny > .075f && sayIn < 0 && e.k.id == 3) Mal(e, false, e.sae == 0 && e.beon < 3 ? "나 아직 하나도 못 먹었어." : "누가 자꾸 당겨?", "좀 살살 당겨.");
    }
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kE = false; if (all.Count == 0 || phase != "과자" && phase != "연습") return; if (phase == "연습" && t < 2.2f) return; Meori(Na, skill, Mathf.Max(.004f, Time.deltaTime), out var go, out press); mv = go * (Time.deltaTime / gain * 1080) / (1.25f * .8f);
    }
}
