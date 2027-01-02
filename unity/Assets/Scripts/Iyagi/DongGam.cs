#if EOL
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Q = Ttwigi.TamNol;

// 감정표현. T를 꾹 누르면 둥글게 펴지고, 마우스로 그쪽을 밀고 떼면 함. 휠이나 1~4로 몸짓, 말, 표정, 이모티콘을 바꿈
// 누가 무엇을 하든 DnGam(누구, 묶음, 번호) 하나로 들어옴. 온라인이면 이 세 값만 주고받으면 됨. 고르는 화면은 나만 쓰는 것이라 따로 둠
// 글은 Resources/Malssi/놀이/DongGam.txt. 몸짓은 NolMom에 장마다 자세를 짜 줌
public partial class Iyagi
{
    enum Gm { Son, Manse, Merong, Ssil, Yak, Baksu, Insa, Otl }      // 몸짓 번호. 글 파일 차례랑 같음
    static readonly string[] GamMu = { "몸짓", "말", "표정", "이모티콘" }, GamEol = { "2", "ul", "5", "eo", "4", "heh", "mer", "meong" }, GamI = { "^^", "ㅠㅠ", "-_-;", "ㅋㅋㅋ", "ㅡㅡ+", "*^^*", "=_=", "OTL" };
    static readonly Color[] GamSaek = { new Color32(51, 34, 31, 255), new Color32(44, 96, 176, 255), new Color32(51, 34, 31, 255), new Color32(222, 104, 24, 255), new Color32(200, 44, 36, 255), new Color32(214, 62, 118, 255), new Color32(92, 78, 120, 255), new Color32(51, 34, 31, 255) };
    static readonly float[] GamSec = { 2.5f, 3.2f, 3.0f, 4.2f, 3.6f, 3.2f, 2.1f, 90 };
    static string[] GamGeul(int mu) => mu == 3 ? GamI : Malssi.All("나", GamMu[mu], "DongGam");

    // ── 하기 ── mu는 묶음, beon은 번호
    void DnGam(Baeu b, int mu, int beon)
    {
        if (!b || !b.isActiveAndEnabled || mu < 0 || mu > 3 || beon < 0 || beon > 7) return;
        switch (mu)
        {
            case 0: if (!DnGamMom(b, beon)) return; break;
            case 1: { var s = b.mine ? "" : Malssi.Get(b.who, "말" + beon, "DongGam"); if (s == "") { var l = GamGeul(1); if (beon >= l.Length) return; s = l[beon]; } DnMalhae(b, s, beon == 1 || beon == 4 ? 3 : 0); break; }
            case 2: DnGamEol(b, beon, 5); break;
            case 3: GamTteu.Tteu(ui.root, b, GamI[beon], GamSaek[beon], 2.6f); Sfx.Play(b.ear, "pop", .22f, 1.25f); if (b.jit && !b.Tago) b.jit.Bump(Vector3.up, .12f); break;
        }
        if (b == me && mu == 0 && beon == (int)Gm.Ssil) StartCoroutine(After(.8f, JjokTeol)); if (b == me && MulBo_ && (mu == 3 || mu == 0 && beon == 7)) Jeonseon.Bonae(33, w => w.Write((byte)beon));
        if (b == me && MulBo_ && mu == 0 && !gamKang) Jeonseon.Bonae(82, w => w.Write((byte)beon));      /* 곁에 있는 애가 따라 할 수 있게 */ StartCoroutine(DnGamBan(b, mu, beon));
    }

    // 얼굴. 잠깐 바꿨다가 제 얼굴로. 내 얼굴은 화면에 보이게 돌아섬(옆에 애가 있으면 그쪽으로 조금)
    readonly Dictionary<Baeu, int> gamEolN = new Dictionary<Baeu, int>();
    static Texture2D DnGamGeurim(Baeu b, int i) { var n = GamEol[i]; if (int.TryParse(n, out int k)) return b.act && b.act.faces != null && k < b.act.faces.Length ? b.act.faces[k] : null; return Baeu.Model.TryGetValue(b.who, out var m) ? Geurim.Get("Eolgul/" + m + "_" + n) : null; }
    void DnGamEol(Baeu b, int i, float sec) { var g = DnGamGeurim(b, i); if (g) StartCoroutine(DnGamEol_(b, g, sec)); }
    IEnumerator DnGamEol_(Baeu b, Texture2D g, float sec)
    {
        int n = gamEolN[b] = (gamEolN.TryGetValue(b, out var o) ? o : 0) + 1; b.folk.Over(g); if (b.jit && !b.Tago) b.jit.Bump(Vector3.up, .10f);
        if (b == me && !Jikjeop) { var c = Ground(boy.cam.transform.position - b.transform.position).normalized; var d = (c + DnGamHyang(b, 4) * .45f).normalized; if (d.sqrMagnitude < .1f) d = c; for (float t = 0; t < .5f && b && Pad.Move.magnitude < .3f && !boy.walk.busy; t += Time.deltaTime) { b.transform.rotation = Quaternion.RotateTowards(b.transform.rotation, Quaternion.LookRotation(d), 540 * Time.deltaTime); yield return null; sec -= Time.deltaTime; } }
        yield return new WaitForSeconds(Mathf.Max(.1f, sec)); if (b && gamEolN[b] == n && !gamDa.ContainsKey(b)) b.folk.Over(null);
    }

    // ── 몸짓 ── 나는 움직이면 바로 풀림
    class Gam1 { public Baeu b; public Ae a; public NolMom m; public int beon; public float t, sec; public Vector3 hyang; public bool kkeun, jagi; public GamTteu tteu; }
    readonly Dictionary<Baeu, Gam1> gamDa = new Dictionary<Baeu, Gam1>();
    bool gamKang; /* 놀이가 시킨 몸짓. 안 끊김 */ bool DnGamDoena => !JulNa && (gamKang || gamDa.ContainsKey(me) || (Jikjeop ? me.tt.tam == null && me.tt.ground : !boy.walk.busy)); bool DnGamYeolja => !Pad.mute && !Pocket.Open && !(Meok.one && Meok.one.Busy) && (Jikjeop || !boy.walk.busy || JulTta || Bench.on || gamDa.ContainsKey(me));      // 기구에 매달려 있거나 평상에 앉아 있으면 몸짓은 못 하고, 기계를 만지는 중이면 창도 안 엶
    bool DnGamMom(Baeu b, int beon)
    {
        bool na = b == me; if (gamDa.TryGetValue(b, out var g)) { g.beon = beon; g.t = 0; g.sec = GamSec[beon]; g.hyang = DnGamHyang(b, beon); if (g.tteu) g.tteu.Kkeut(); g.tteu = null; DnGamJase(g); return true; }
        if (na) { if (!DnGamDoena || SimJung) return false; if (Jikjeop) DnBom(false); if (dnEokkae) { DnDo("어깨동무 나 끝"); dnEokkae = null; } DnKeys(); dnF = -1; } else if (b.Tago || b.kkeul != null) return false;
        var o = gongDa.Find(q => q.deun == b); if (o != null) DnNoha(o, o.t.position, Vector3.zero); var a = ae.Find(q => q.b == b); g = new Gam1 { b = b, a = a, beon = beon, sec = na || beon != (int)Gm.Otl ? GamSec[beon] : 5, jagi = a != null && !a.bappa }; if (g.jagi) a.bappa = true; g.hyang = DnGamHyang(b, beon); gamDa[b] = g; StartCoroutine(DnGamDon(g)); return true;
    }
    IEnumerator DnGamDon(Gam1 g)
    {
        var b = g.b; bool na = b == me; b.Halt(); b.Rise(); if (b.jit) b.jit.Clear(); foreach (var q in b.folk.grip) q.w = 0; b.frozen = true; b.folk.speed = 0; if (na) boy.walk.busy = true; Olla(b); g.m = NolMom.On(b.folk); DnGamJase(g); var late = new GameObject("손 펴기").AddComponent<Late>(); late.go = () => { if (!b || !g.m || !g.m.on) { Destroy(late.gameObject); return; } var k = g.m.t; float w = Mathf.Clamp01(g.t / .2f); switch ((Gm)g.beon) { case Gm.Son: if (g.t < g.sec - .2f) k.SonPyeo(0, w * 38, w * 42, w); break; case Gm.Manse: case Gm.Baksu: k.SonPyeo(0, w * 48, w * 60, 0); k.SonPyeo(1, w * 48, w * 60, 0); break; case Gm.Yak: k.SonPyeo(0, w * 48, w * 60, w); k.SonPyeo(1, w * 48, w * 60, w); break; case Gm.Insa: k.SonPyeo(0, w * 24, w * 24, 0); k.SonPyeo(1, w * 24, w * 24, 0); break; case Gm.Otl: if (g.t > .36f) { k.SonPyeo(0, 14, 16, .6f); k.SonPyeo(1, 14, 16, .6f); } break; case Gm.Merong: k.GeomjiPyeo(0); break; } };
        while (b && g.t < g.sec && !g.kkeun)
        {
            float dt = Time.deltaTime; g.t += dt; if (na && DnGamMeom(g.t)) break; if (g.hyang != default) b.transform.rotation = Quaternion.RotateTowards(b.transform.rotation, Quaternion.LookRotation(g.hyang), 560 * dt * Mathf.Clamp01(1.3f - g.t));
            if (g.beon == (int)Gm.Otl && g.t > .85f && !g.tteu) g.tteu = GamTteu.Tteu(ui.root, b, "OTL", GamSaek[7], 99); yield return null;
        }
        if (g.tteu) g.tteu.Kkeut(); if (!b) { gamDa.Remove(b); yield break; }
        if (g.beon == (int)Gm.Otl) { g.m.Seo(.24f); for (float t = 0; t < .20f && b; t += Time.deltaTime) yield return null; if (!b) { gamDa.Remove(b); yield break; } }
        g.m.Eol(0); g.m.Off(); b.frozen = false; b.folk.hold = false; gamDa.Remove(b); if (gamEolN.ContainsKey(b)) gamEolN[b]++; b.folk.Over(null);
        if (na) { dnBomT = .5f; if (free && boy) { if (!dnGo) boy.walk.busy = false; boy.GetComponent<CharacterController>().enabled = true; } } else if (g.jagi && g.a != null) { g.a.bappa = false; g.a.il = ""; g.a.t = Random.Range(.5f, 2); }
    }
    bool DnGamMeom(float t) => !gamKang && (Pad.Move.magnitude > .35f || t > .15f && (Pad.Use || Pad.Jit || Pad.Bag || Pad.Tap || !gamYeol && Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame) || dnGo || !free || game || black || gaS != null || !dong);
    // 어디를 보고 할까. 가까운 애, 없으면 화면 쪽. 엉덩이춤은 등을 돌리고, 엎드리는 건 옆모습이 보이게
    Vector3 DnGamHyang(Baeu b, int beon)
    {
        Vector3 d = Vector3.zero; float r = 4.5f; if (b != me) { float f = Ground(me.transform.position - b.transform.position).magnitude; if (f < r) { r = f * 1.3f; d = Ground(me.transform.position - b.transform.position); } } foreach (var a in ae) if (a.b && a.b != b && a.b.isActiveAndEnabled) { var e = Ground(a.b.transform.position - b.transform.position); if (e.magnitude < r) { r = e.magnitude; d = e; } }
        var c = Ground(boy.cam.transform.position - b.transform.position); if (d.sqrMagnitude < .01f) d = c; if (beon == (int)Gm.Otl && b == me) { var e = Vector3.Cross(Vector3.up, c); d = (Vector3.Dot(e, d == c ? b.transform.forward : d) < 0 ? -e : e).normalized + c.normalized * .35f; } if (beon == (int)Gm.Ssil) d = -d; return d.sqrMagnitude < .0001f ? b.transform.forward : d.normalized;
    }

    static Vector3 V3(float x, float y, float z) => new Vector3(x, y, z); static float Mae(float u) { u = Mathf.Clamp01(u); return u * u * (3 - 2 * u); }
    // 손을 뼈에 붙은 자리에 댐. 왼손은 거울에 비춘 자리
    static void Dae_(Q q, int i, int bone, Vector3 at, Vector3 na, Vector3 son, float jwi, Vector3 pal) { float s = i == 0 ? 1 : -1; var r = q.Turn(bone); Vector3 M(Vector3 v) => new Vector3(v.x * s, v.y, v.z); q.Son(i, q.Spot(bone, M(at) * q.Me.lossyScale.y), r * M(na), r * M(son), jwi, q.Me.rotation * M(pal), 0, bone); }
    void DnGamJase(Gam1 g)
    {
        var m = g.m; if (!m) return; m.Pyo(null); m.Eol(0); m.t.bogi = null; float sec = g.sec; float Sn(float x) => Mathf.Sin(x);
        switch ((Gm)g.beon)
        {
            // 팔을 번쩍 들어 크게. 손이 팔보다 조금 늦게 따라옴
            case Gm.Son: m.Eol(2); m.Jja((q, dt) => { float t = q.Sec, w = Sn(t * 11); q.Eong(-.022f, -.010f + .010f * Mathf.Abs(Sn(t * 5.5f)), 0); q.Deung(-2, 4, 3.5f + 2 * w); q.Gogae(-5, 0, -7 + 3 * w); q.Bal(0, .03f, 0, .02f, 0, 12); q.Bal(1, .02f, 0, -.02f, 0, 12); q.Pal(1, V3(-.16f, -1, -.05f + .04f * w), V3(-.06f, -1, .22f)); }, (q, dt) => { float t = q.Sec, k = Mae((sec - t) / .25f), w = Sn(t * 11), v = Sn(t * 11 - .7f); if (k < .5f) { q.Nwa(0); return; } Dae_(q, 0, Jase.Chest, V3(.305f + .090f * w, .400f - .035f * w * w, .035f), V3(0, -.05f, 1), V3(.05f + .42f * v, 1, .04f), 0, V3(1, -.7f, -.25f)); }); break;
            case Gm.Manse: m.Eol(2); m.Manse(); break;
            // 혀 내밀고 한쪽 눈 밑을 잡아당김. 윗몸을 쑥 내밀었다 뺌
            case Gm.Merong: m.Pyo("mer"); m.Jja((q, dt) => { float t = q.Sec, k = Mae(t / .22f), b = Mathf.Abs(Sn(t * 6.2f)); q.Eong(0, -.030f * k - .012f * b, -.045f * k); q.Deung((20 + 5 * b) * k, 0, 4 * Sn(t * 3.1f)); q.Gogae((2 + 3 * b) * k, 0, -9 * k + 6 * Sn(t * 6.2f)); q.Bal(0, .035f, 0, .035f, 0, 12); q.Bal(1, .035f, 0, -.035f, 0, 14); q.Pal(1, V3(-.50f, -.72f, -.55f), V3(-.30f, -.80f, -.20f + .12f * b), k); }, (q, dt) => Dae_(q, 0, Jase.Head, V3(.094f, .082f, .148f), V3(-.62f, -.05f, -.78f), V3(-.42f, .90f, -.08f), .80f, V3(1, -.75f, .1f))); break;
            // 허리에 손 얹고 엉덩이를 좌우로. 얼굴은 어깨 너머로 뒤를 봄
            case Gm.Ssil: m.Eol(2); m.Jja((q, dt) => { float t = q.Sec, k = Mae(t / .3f), w = Sn(t * 10.4f) * k, h = Mathf.Abs(Sn(t * 10.4f)); q.Eong(.060f * w, -.085f * k + .018f * h * k, -.060f * k); q.Deung(30 * k, 0, 0, .9f, .8f); q.a.q[0] = Quaternion.Euler(26 * k, 7 * w, 13 * w); q.a.q[1] = Quaternion.Euler(26 * k, 18 * k, 2 * w); q.a.q[2] = Quaternion.Euler(22 * k, 40 * k, -5 * w); q.Gogae(2 * k, 96 * k, -6 * w); q.Bal(0, .055f, 0, 0, 0, 16, .35f); q.Bal(1, .055f, 0, 0, 0, 16, .35f); }, (q, dt) => { for (int i = 0; i < 2; i++) Dae_(q, i, Jase.Hips, V3(.158f, .080f, .030f), V3(-1, -.15f, .10f), V3(-.25f, -.35f, .90f), .35f, V3(1, .15f, -.55f)); }); break;
            // 두 손을 귀 옆에 대고 팔랑팔랑. 발을 바꿔 가며 깡충
            case Gm.Yak: m.Pyo("mer"); m.Jja((q, dt) => { float t = q.Sec, k = Mae(t / .2f), u = t * 7.6f, w = Sn(u) * k, h = Mathf.Abs(Sn(u)); float l = Mathf.Max(0, Sn(u)) * k, r = Mathf.Max(0, -Sn(u)) * k; q.Eong(-.028f * w, -.030f + .038f * h * k, 0); q.nul = -.018f * (1 - h) * k; q.Deung(9 * k, 0, 5 * w); q.Gogae(-4, 0, 9 * w); q.Bal(0, .030f, .070f * l, -.03f * l, 22 * l, 14, .3f); q.Bal(1, .030f, .070f * r, -.03f * r, 22 * r, 14, .3f); }, (q, dt) => { float v = Sn(q.Sec * 21); for (int i = 0; i < 2; i++) Dae_(q, i, Jase.Head, V3(.168f, .135f, .030f), V3(-.10f - .25f * v, .05f, 1), V3(.55f + .35f * v, .85f, .05f), 0, V3(1, -.35f, -.15f)); }); break;
            case Gm.Baksu: m.Eol(2); m.Baksu(); break;
            // 배에 손 모으고 꾸벅
            case Gm.Insa: m.Jja((q, dt) => { float t = q.Sec, k = Mae((t - .12f) / .48f) * Mae((sec - .12f - t) / .50f); q.Eong(0, -.012f * k, -.105f * k); q.Deung(74 * k, 0, 0, .78f, .92f); q.Gogae(84 * k, 0, 0); q.Bal(0, -.012f, 0, 0, 0, 7, .1f); q.Bal(1, -.012f, 0, 0, 0, 7, .1f); }, (q, dt) => { Dae_(q, 1, Jase.Hips, V3(.006f, .070f, .128f), V3(0, 0, -1), V3(-.80f, -.60f, 0), 0, V3(1, -.1f, -.5f)); Dae_(q, 0, Jase.Hips, V3(.006f, .085f, .146f), V3(0, 0, -1), V3(-.80f, -.60f, 0), 0, V3(1, -.1f, -.5f)); }); break;
            // OTL. 무릎부터 털썩, 그다음 두 손, 마지막에 고개가 떨어짐. 가만히 숨만 쉬다가 한 번씩 한숨
            case Gm.Otl:
                m.Eol(4); m.Jja((q, dt) =>
                {
                    float t = q.Sec, a = Mathf.Clamp01(t / .30f), n = a * a, s = Mae((t - .26f) / .30f), h = Mae((t - .55f) / .40f), b = Mathf.Max(0, t - 1) < .01f ? 0 : Sn((t - 1) * 1.9f), c = Mathf.Repeat(t - 1.6f, 4.2f), sum = t < 1.6f ? 0 : Mae(c / .5f) * Mae((1.5f - c) / .8f), kung = t > .30f ? Mathf.Exp(-(t - .30f) * 9) * Mathf.Abs(Sn((t - .30f) * 16)) : 0;
                    q.Eong(0, -.300f * n + .020f * kung, -.050f * n - .060f * s); q.nul = -.03f * kung;
                    q.a.q[0] = Quaternion.Euler(14 * n + 56 * s, 0, 0); q.a.q[1] = Quaternion.Euler(18 * n + 64 * s - 2 * b + 3 * sum, 0, 0); q.a.q[2] = Quaternion.Euler(20 * n + 74 * s - 2.5f * b + 5 * sum, 0, 0); q.Gogae(12 * n + 78 * s + 34 * h + 2 * b + 5 * sum, 3 * Sn(t * .7f) * h, 2 * Sn(t * .9f) * h);
                    for (int i = 0; i < 2; i++) { q.Bal(i, .025f, .035f * n, -.390f * n, 78 * n, 2, .06f); q.a.pole[i] = V3(i == 0 ? .05f : -.05f, 0, 1).normalized; float d = i == 0 ? 1 : -1; q.Pal(i, V3(.20f * d, -1, .10f + .5f * s), V3(.05f * d, -1, .35f)); }
                }, (q, dt) => { if (q.Sec < .36f) { q.Nwa(); return; } for (int i = 0; i < 2; i++) { float d = i == 0 ? 1 : -1; var p = q.Me.position + q.To(.150f * d, .010f, .365f) * q.Me.lossyScale.y; q.Son(i, p, Vector3.down, q.To(-.18f * d, 0, 1), 0, q.To(.40f * d, .1f, -1)); } }, .12f); break;
        }
    }

    // ── 고르기 ── 내 둘레에 여덟 칸. 걸으면서도 됨
    static int gamMu, gamAn; bool gamYeol; RectTransform gamR; readonly List<(RectTransform r, Image i, Vector2 at)> gamKan = new List<(RectTransform, Image, Vector2)>(); Vector2 gamP; int gamSel = -1; RectTransform gamJeom; float gamAnT; RectTransform gamAnR;
#if MAKCHA_TEST
    Vector2? gamBot;
#endif
    bool DnGamNul
    {
        get
        {
#if MAKCHA_TEST
            if (gamBot != null) return true;
#endif
            return Pad.GamNul;
        }
    }
    // DnGori가 장마다 부름. 고르거나 몸짓을 하는 동안은 참이라 E랑 F가 안 나옴
    bool DnGamGori(float dt)
    {
        DnGamJarik(dt); if (Pocket.Open || Meok.one && Meok.one.Busy) return false; if (!gamYeol && Pad.Gam && DnGamYeolja) StartCoroutine(DnGamGoreum());
        if (gamAn == 0 && (gamAnT += dt) > 5 && !bot) { gamAn = PlayerPrefs.GetInt(DnKi("감정안내"), 0) + 1; if (gamAn == 1) { PlayerPrefs.SetInt(DnKi("감정안내"), 1); StartCoroutine(DnGamAnnae()); } } bool ha = gamDa.ContainsKey(me) || gamYeol && !Jikjeop; if (ha) { DnKeys(); dnF = -1; if (dnHint != "") { dnHint = ""; boy.talk.Hint(); } } return ha;
    }
    IEnumerator DnGamAnnae()
    {
        const float size = 30; gamAnR = new GameObject("감정표현 안내", typeof(RectTransform)).GetComponent<RectTransform>(); gamAnR.SetParent(ui.root, false); gamAnR.anchorMin = gamAnR.anchorMax = gamAnR.pivot = new Vector2(1, 0); var k = ui.Pic("글쇠", IyArt.One.key, gamAnR); var n = ui.Word(Pad.Name("T"), k, size * .76f, IyUi.Ink); IyUi.Fill(n.rectTransform); n.rectTransform.offsetMin = new Vector2(0, size * .12f); var w = Geul.Hin(ui.Word("꾹 감정표현", gamAnR, size, IyUi.Ink)); float ww = w.GetPreferredValues(w.text).x;
        gamAnR.sizeDelta = new Vector2(ww + size * 3.6f, size * 2); k.anchorMin = k.anchorMax = k.pivot = new Vector2(0, .5f); k.anchoredPosition = new Vector2(size * .6f, 0); k.sizeDelta = Vector2.one * size * 1.4f; w.rectTransform.anchorMin = w.rectTransform.anchorMax = w.rectTransform.pivot = new Vector2(0, .5f); w.rectTransform.anchoredPosition = new Vector2(size * 2.4f, 0); w.rectTransform.sizeDelta = new Vector2(ww + 4, size * 1.5f);
        var g = gamAnR.gameObject.AddComponent<CanvasGroup>(); for (float t = 0; t < 7 && gamAnR && !gamYeol; t += Time.deltaTime) { float e = Mae(t / .35f); g.alpha = e * Mae((7 - t) / .4f); gamAnR.anchoredPosition = new Vector2(-40, 40 - 16 * (1 - e)); yield return null; } if (gamAnR) Destroy(gamAnR.gameObject);
    }
    void DnGamGeurigi()
    {
        foreach (var k in gamKan) if (k.r) Destroy(k.r.gameObject); gamKan.Clear(); for (int i = gamR.childCount - 1; i >= 0; i--) Destroy(gamR.GetChild(i).gameObject); var l = GamGeul(gamMu); bool doe = gamMu != 0 || DnGamDoena;
        for (int i = 0; i < 8 && i < l.Length; i++)
        {
            float a = i * 45 * Mathf.Deg2Rad; var at = new Vector2(Mathf.Sin(a) * 300, Mathf.Cos(a) * 232); var r = ui.Pic("칸", IyArt.One.bubble, gamR); var im = r.GetComponent<Image>(); im.color = new Color(1, 1, 1, doe ? .95f : .45f); r.anchoredPosition = at; r.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(i * 12.9f + gamMu) * 2.2f);
            var t = gamMu == 2 ? DnGamGeurim(me, i) : null; if (t) { r.sizeDelta = new Vector2(132, 96); var x = new GameObject("얼굴").AddComponent<RawImage>(); x.transform.SetParent(r, false); x.texture = t; x.raycastTarget = false; x.uvRect = new Rect(.02f, .05f, .96f, .62f); x.rectTransform.sizeDelta = new Vector2(122, 79); x.rectTransform.anchoredPosition = new Vector2(0, 2); }
            else { var w = ui.Word(l[i], r, gamMu == 3 ? 38 : 30, gamMu == 3 ? GamSaek[i] : IyUi.Ink); if (gamMu == 3) { w.font = GamTteu.Geul; w.fontStyle = FontStyles.Bold; w.characterSpacing = GamTteu.Sai(l[i]); } IyUi.Fill(w.rectTransform); float ww = w.GetPreferredValues(l[i]).x; r.sizeDelta = new Vector2(Mathf.Max(96, ww + 44), 62); } gamKan.Add((r, im, at));
        }
        // 아래에 묶음 넷. 종이 띠 하나에 적고 고른 것만 형광펜으로 칠함
        const float fs = 27; var tti = ui.Pic("묶음", IyArt.One.bubble, gamR); tti.GetComponent<Image>().color = new Color(1, 1, 1, .95f); float X = 24; var mw = new List<(RectTransform r, float w)>(); for (int i = 0; i < 4; i++) { RectTransform hyeong = null; if (i == gamMu) { hyeong = ui.Pic("형광펜", null, tti); hyeong.GetComponent<Image>().color = new Color(1, .84f, .36f, 1); } var n = ui.Word((i + 1).ToString(), tti, fs * .66f, IyUi.Soft); var w = ui.Word(GamMu[i], tti, fs, i == gamMu ? IyUi.Ink : IyUi.Soft); float ww = w.GetPreferredValues(GamMu[i]).x; void Nwa(RectTransform q, float x, float wid, float hh, float y) { q.anchorMin = q.anchorMax = q.pivot = new Vector2(0, .5f); q.anchoredPosition = new Vector2(x, y); q.sizeDelta = new Vector2(wid, hh); } Nwa(n.rectTransform, X, 18, 36, 1); Nwa(w.rectTransform, X + 20, ww + 2, 40, 0); if (hyeong) { Nwa(hyeong, X + 16, ww + 10, 15, -7); hyeong.localRotation = Quaternion.Euler(0, 0, .8f); } X += ww + 48; }
        tti.sizeDelta = new Vector2(X - 4, 52); tti.anchoredPosition = new Vector2(0, -322);
        gamJeom = ui.Pic("점", GamTteu.Dong, gamR); gamJeom.sizeDelta = Vector2.one * 20; gamJeom.GetComponent<Image>().color = Norang; gamSel = -1;
    }
    IEnumerator DnGamGoreum()
    {
        gamYeol = true; if (gamAn == 0) { gamAn = 2; if (!bot) PlayerPrefs.SetInt(DnKi("감정안내"), 1); } gamR = new GameObject("감정표현", typeof(RectTransform)).GetComponent<RectTransform>(); gamR.SetParent(ui.root, false); var cg = gamR.gameObject.AddComponent<CanvasGroup>(); gamP = Vector2.zero; DnGamGeurigi(); var c = boy.cam; float yaw = c.yaw, pit = c.pitch; bool lk = c.locked, chwi = false; c.locked = true; Sfx.Play(ear, "fold", .2f, 1.3f); float t = 0;
        while (DnGamNul && DnGamYeolja && dong && me && boy && !dnGo && !dnNolda && free && !game && !black && gaS == null)
        {
            float dt = Real.Dt; t += dt; c.yaw = yaw; c.pitch = pit; var kb = Pad.Kb; int to = gamMu; if (kb != null) for (int i = 0; i < 4; i++) if (kb[UnityEngine.InputSystem.Key.Digit1 + i].wasPressedThisFrame) to = i; int wh = Pad.Wheel; if (wh != 0) to = (gamMu + wh + 4) % 4; if (to != gamMu) { gamMu = to; DnGamGeurigi(); Sfx.Play(ear, "flap", .22f, 1.3f); }
            if (Pad.Ms != null) { gamP += Pad.Ms.delta.ReadValue() * (.0075f * Pad.hand); if (Pad.Ms.rightButton.wasPressedThisFrame) { chwi = true; break; } } if (Pad.Gm != null) { var s = Pad.Gm.rightStick.ReadValue(); if (s.magnitude > .5f) gamP = s; if (Pad.Gm.buttonEast.wasPressedThisFrame) { chwi = true; break; } } gamP = Vector2.ClampMagnitude(gamP, 1);
#if MAKCHA_TEST
            if (gamBot is Vector2 gb) gamP = Vector2.MoveTowards(gamP, gb, dt * 4);
#endif
            int sel = gamP.magnitude < .36f ? -1 : Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(gamP.x, gamP.y) * Mathf.Rad2Deg, 360) / 45) % 8; if (sel >= gamKan.Count || gamMu == 0 && !DnGamDoena) sel = -1; if (sel != gamSel) { gamSel = sel; if (sel >= 0) Sfx.Play(ear, "tok", .12f, 1.5f); }
            float e = Mae(t / .13f); cg.alpha = e; gamR.localScale = Vector3.one * (.86f + .14f * e); gamJeom.anchoredPosition = new Vector2(gamP.x * 150, gamP.y * 108);
            for (int i = 0; i < gamKan.Count; i++) { var (r, im, at) = gamKan[i]; bool y = i == gamSel; float k = 1 - Mathf.Exp(-dt * 20); r.localScale = Vector3.Lerp(r.localScale, Vector3.one * (y ? 1.20f : 1), k); im.color = Color.Lerp(im.color, y ? new Color(1, .86f, .45f, 1) : new Color(1, 1, 1, im.color.a < .6f && !y ? .45f : .95f), k); if (y) r.SetAsLastSibling(); }
            yield return null;
        }
        int p = chwi || !DnGamYeolja || dnGo || !free || gaS != null ? -1 : gamSel; if (c) c.locked = lk; if (gamR) Destroy(gamR.gameObject); gamKan.Clear(); gamR = null; gamYeol = false; gamSel = -1; if (p >= 0 && me) DnGam(me, gamMu, p);      // 멈춤 창이나 주머니가 떠서 닫힌 거면 고르던 건 없던 걸로
    }

    // ── 애들이 알아봄 ── 보던 애 하나만. 성질대로 다르게
    readonly Dictionary<Baeu, float> gamSwi = new Dictionary<Baeu, float>(); float gamJT = 14;
    void DnGamPul(Ae a) { if (a == null || !a.b) return; a.bappa = false; a.il = ""; a.t = Random.Range(.8f, 2.5f); a.b.Face(0); }
    // 돌아서서 봄. far를 주면 그 앞까지 걸어옴
    IEnumerator DnGamBom(Ae a, Baeu b, float far = 0, bool run = false)
    {
        a.bappa = true; a.b.Halt(); a.b.follow = null; a.b.Rise(); a.b.Look(b); if (far > 0 && Ground(b.transform.position - a.b.transform.position).magnitude > far + .15f) { var d = -Jjog(a.b, b); var to = b.transform.position + d * far; if (!Gil.Open(to)) to = Gil.Near(to); a.b.Go(to, Yaw_(Ground(b.transform.position - to)), run); for (float t = 0; t < 6 && a.b && b && a.b.Going; t += Time.deltaTime) { if (Ground(b.transform.position - to).magnitude > far + 1.2f) break; yield return null; } if (!a.b || !b) yield break; a.b.Halt(); }
        a.b.Turn(Yaw_(Ground(b.transform.position - a.b.transform.position))); yield return new WaitForSeconds(.3f);
    }
    IEnumerator DnGamBan(Baeu b, int mu, int beon)
    {
        bool na = b == me; yield return new WaitForSeconds(Random.Range(.5f, .9f)); if (!b || !dong || game || black || dnGo && na) yield break; Baeu B(Ae x) => x.b;
        if (na && mu == 1 && beon == 5) { var j = ae.Find(x => x.jjot == me && x.b); if (j != null) { j.jjot = null; j.b.Halt(); j.bappa = true; DnMalG(j, "사과"); yield return new WaitForSeconds(1.2f); DnGamPul(j); yield break; } }      // 미안하다고 하면 쫓아오다 섬
        var l = new List<Ae>(); foreach (var x in ae) if (x.b != b && DnHanga(x) && x.jjot == null && Ground(x.b.transform.position - b.transform.position).magnitude < 6.5f && (!gamSwi.TryGetValue(x.b, out var s_) || Time.time > s_)) l.Add(x); if (l.Count == 0) yield break; l.Sort((x, y) => (B(x).transform.position - b.transform.position).sqrMagnitude.CompareTo((B(y).transform.position - b.transform.position).sqrMagnitude)); if (na && mu == 1 && beon == 0) { var x = l.Find(y => !y.s.ttara); if (x != null) { l.Remove(x); l.Insert(0, x); } }
        var q = l[0]; gamSwi[q.b] = Time.time + 6; var g = Seonggyeok.Of(q.s.who);
        if (mu == 0) switch ((Gm)beon)
            {
                case Gm.Son: yield return DnGamBom(q, b); if (!q.b) yield break; DnGamMom(q.b, (int)Gm.Son); DnMalG(q, "인사"); if (l.Count > 1 && Random.value < .5f) { gamSwi[l[1].b] = Time.time + 6; yield return new WaitForSeconds(.35f); if (DnHanga(l[1])) DnGamMom(l[1].b, (int)Gm.Son); } yield return DnGamGida(q.b); DnGamPul(q); break;
                case Gm.Manse: case Gm.Baksu: foreach (var x in l) { if (x != q && Random.value < .6f || !DnHanga(x)) continue; gamSwi[x.b] = Time.time + 6; x.b.Look(b); DnGamMom(x.b, beon); yield return new WaitForSeconds(Random.Range(.15f, .4f)); } break;
                case Gm.Merong: case Gm.Yak: yield return DnGamBom(q, b); if (!q.b) yield break; q.b.Face(5); yield return new WaitForSeconds(.35f); if (!q.b) yield break; if (Random.value < g.geup) yield return DnGamJjot(q, b); else yield return DnGamPpijim(q, b); break;
                case Gm.Ssil: yield return DnGamBom(q, b); if (!q.b) yield break; q.b.Face(2); if (!DnMalG(q, "웃김") && g.geup > .8f) { yield return DnGamJjot(q, b); break; } DnGamEol(q.b, 0, 2.4f); if (q.b.jit) q.b.jit.Play("발구르기"); yield return new WaitForSeconds(2.4f); DnGamPul(q); break;
                case Gm.Insa: yield return DnGamBom(q, b); if (!q.b) yield break; DnGamMom(q.b, (int)Gm.Insa); yield return DnGamGida(q.b); DnGamPul(q); break;
                // 다가와서 쪼그려 앉아 들여다봄. 일어나면 같이 일어남
                case Gm.Otl: yield return DnGamBom(q, b, .85f, g.ppa > .6f); if (!q.b || !b) { DnGamPul(q); yield break; } if (gamDa.ContainsKey(b)) { q.b.Body("구경"); q.b.Look(b.transform.position + Vector3.up * .35f); DnMalG(q, "왜그래"); for (float t = 0; t < 7 && q.b && gamDa.ContainsKey(b); t += Time.deltaTime) yield return null; if (!q.b) yield break; yield return new WaitForSeconds(.3f); if (q.b) q.b.Rise(); } DnGamPul(q); break;
            }
        else if (mu == 1) switch (beon)
            {
                case 0: yield return DnGamBom(q, b, 1.3f); if (!q.b) yield break; if (na && !q.s.ttara) { DnMal(q, "따라감", 1); q.b.Face(2); q.s.ttara = true; q.bappa = false; q.il = "따라"; q.t = 10; yield return new WaitForSeconds(1.5f); if (q.b) q.b.Face(0); } else { if (q.b.jit) q.b.jit.Play("끄덕"); yield return new WaitForSeconds(1); DnGamPul(q); } break;
                case 1: { var x = l.Find(y => y.b.Going) ?? q; gamSwi[x.b] = Time.time + 6; yield return DnGamBom(x, b); if (!x.b) yield break; DnMalG(x, "기다림"); yield return new WaitForSeconds(3.5f); DnGamPul(x); break; }
                case 2: yield return DnGamBom(q, b, .95f, g.geup > .6f); if (!q.b) yield break; DnMalG(q, "와서"); yield return new WaitForSeconds(4); DnGamPul(q); break;
                case 7: yield return DnGamBom(q, b); if (!q.b) yield break; DnGamMom(q.b, (int)Gm.Son); DnMalG(q, "배웅"); yield return DnGamGida(q.b); DnGamPul(q); break;
                default: yield return DnGamBom(q, b); if (!q.b) yield break; DnMalG(q, beon switch { 3 => "먼저", 4 => "한판더", 5 => "사과", _ => "고맙대" }); yield return new WaitForSeconds(2); DnGamPul(q); break;
            }
        else if (mu == 2) { yield return DnGamBom(q, b, beon == 1 ? .9f : 0); if (!q.b) yield break; if (beon == 1) DnMalG(q, "울어"); else if (beon == 6) { DnGamEol(q.b, g.geup > .6f ? 6 : 4, 2.5f); } else DnGamEol(q.b, beon is 0 or 5 ? 0 : beon is 2 or 4 ? 3 : 7, 2.5f); yield return new WaitForSeconds(beon == 1 ? 3 : 2); DnGamPul(q); }
        else if (Random.value < .7f) { yield return DnGamBom(q, b); if (!q.b) yield break; GamTteu.Tteu(ui.root, q.b, GamI[beon switch { 0 => 0, 1 => 2, 2 => 3, 3 => 3, 4 => 2, 5 => 2, 6 => 6, _ => 3 }], GamSaek[beon switch { 0 => 0, 1 => 2, 2 => 3, 3 => 3, 4 => 2, 5 => 2, 6 => 6, _ => 3 }], 2.4f); Sfx.Play(q.b.ear, "pop", .18f, 1.1f); yield return new WaitForSeconds(1.6f); DnGamPul(q); }
    }
    bool DnMalG(Ae a, string ttae) { if (a == null || !a.b || !me || Ground(a.b.transform.position - me.transform.position).magnitude > 9) return false; var s = Malssi.Get(a.s.who, ttae, "DongGam"); if (s == "") return false; a.malS = s; a.malT = Random.Range(9f, 18f); dnMalT = 2.2f; DnMalhae(a.b, s); return true; }
    IEnumerator DnGamGida(Baeu b) { for (float t = 0; t < 6 && b && gamDa.ContainsKey(b); t += Time.deltaTime) yield return null; }
    // 급한 애는 달려와서 등짝. 놀리던 사람이 도망가면 쫓아감
    IEnumerator DnGamJjot(Ae q, Baeu b)
    {
        DnGamEol(q.b, 2, 3); DnMal(q, "쫓기", 1); for (float t = 0; t < 5 && q.b && b && gamDa.ContainsKey(b); t += Time.deltaTime) { if (Ground(b.transform.position - q.b.transform.position).magnitude < .74f) { q.b.Halt(); gamDa[b].kkeun = true; while (b && gamDa.ContainsKey(b)) yield return null; yield return null; if (!q.b || !b) { DnGamPul(q); yield break; } yield return DnTuk(q.b, b, true); DnMal(q, "잡음", .8f); yield return new WaitForSeconds(.7f); DnGamPul(q); yield break; } if (!q.b.Going || Ground(q.b.Goal - b.transform.position).magnitude > .9f) q.b.Go(b.transform.position - Jjog(q.b, b) * .55f, null, true); yield return null; }
        if (!q.b) yield break; DnGamPul(q); if (!b) yield break; DnJjotda(q, b, 7); var a = ae.Find(x => x.b == b); if (a != null && DnHanga(a)) DnDomang(a, q.b);
    }
    // 느긋한 애는 삐져서 돌아섬
    IEnumerator DnGamPpijim(Ae q, Baeu b) { DnMalG(q, "삐짐"); DnGamEol(q.b, 4, 4.5f); q.b.Look((Baeu)null); yield return new WaitForSeconds(.7f); if (!q.b || !b) { DnGamPul(q); yield break; } q.b.Turn(Yaw_(Ground(q.b.transform.position - b.transform.position)) + Random.Range(-25f, 25f)); q.b.Body("삐짐"); yield return new WaitForSeconds(3.6f); if (q.b) q.b.Rise(); DnGamPul(q); }
    // 애들끼리. 30초쯤에 한 번
    void DnGamJarik(float dt)
    {
        if ((gamJT -= dt) > 0 || dongS == "gam") return; gamJT = Random.Range(24f, 48f); Ae a = null, q = null; float best = 4.5f; foreach (var x in ae) { if (!DnHanga(x) || x.jjot != null || x.b.Going || Ground(x.b.transform.position - me.transform.position).magnitude > 12) continue; foreach (var y in ae) { if (y == x || !DnHanga(y)) continue; float d = Ground(x.b.transform.position - y.b.transform.position).magnitude; if (d < best && d > .7f) { best = d; a = x; q = y; } } } if (a == null) { gamJT = 6; return; }
        var g = Seonggyeok.Of(a.s.who); float r = Random.value; int mu, beon; var mal = new List<int>(); for (int i = 0; i < 8; i++) if (Malssi.Itda(a.s.who, "말" + i, "DongGam")) mal.Add(i); if (r < .30f && mal.Count > 0) { mu = 1; beon = mal[Random.Range(0, mal.Count)]; } else if (r < .55f) { mu = 3; beon = g.geup > .6f ? (Random.value < .5f ? 3 : 4) : Random.value < .5f ? 0 : 2; } else { mu = 0; beon = g.geup > .6f && Random.value < .7f ? (Random.value < .5f ? 2 : Random.value < .5f ? 3 : 4) : Random.value < .7f ? 0 : 1; } a.b.Look(q.b); if (bot) Note($"저희끼리 {a.s.who} {GamMu[mu]} {beon}"); DnGam(a.b, mu, beon);
    }

#if MAKCHA_TEST
    // 시험: dongW를 비우면 묶음 넷을 차례로. "0"이면 몸짓만, "0_7"이면 OTL만, "goreum"은 고르는 화면, "ban_0_2"는 애가 어떻게 받나, "geot"은 물건을 들고 진짜 자판으로 T를 누르고, 하는 중에 걸어 보기
    static int kkoimN; IEnumerator DnGamSiheom()
    {
        yield return new WaitForSeconds(.5f); var w = dongW.Split('_'); gamAn = 9; if (Jikjeop) DnBom(false);
        if (w[0] == "annae") { yield return DnGamAnnae(); yield break; }
        if (w[0] == "goreum") { for (int i = 0; i < 4; i++) { gamMu = i; gamBot = Vector2.zero; StartCoroutine(DnGamGoreum()); yield return new WaitForSeconds(.7f); int k = new[] { 7, 2, 5, 3 }[i]; gamBot = new Vector2(Mathf.Sin(k * .7854f), Mathf.Cos(k * .7854f)); yield return new WaitForSeconds(1.1f); gamBot = null; yield return new WaitForSeconds(2.2f); if (gamDa.TryGetValue(me, out var g0)) g0.kkeun = true; yield return new WaitForSeconds(.6f); } yield break; }
        if (w[0] == "kkoim")      // 진짜 마우스로 밀기, 숫자랑 휠, 고르다 멈춤 창, 평상에 앉아서, 엎드린 채 장소 옮기기
        {
            void Kk(params UnityEngine.InputSystem.Key[] k) => IyTest.Keys(k); var T = UnityEngine.InputSystem.Key.T; string Sang() => $"몸짓 {gamDa.Count}, 창 {(gamYeol ? 1 : 0)}, 바쁨 {(boy.walk.busy ? 1 : 0)}, 굳음 {(me.frozen ? 1 : 0)}, 화면 잠김 {(boy.cam.locked ? 1 : 0)}, 걷는 몸 {(boy.GetComponent<CharacterController>().enabled ? 1 : 0)}";
            if (kkoimN++ > 0) { Note("다시 옴 " + Sang()); if (kkoimN > 2) yield break; }
            gamMu = 0; float ya = boy.cam.yaw; for (int i = 0; i < 4; i++) { var d = i == 0 ? Vector2.up : i == 1 ? Vector2.right : i == 2 ? Vector2.down : Vector2.left; Kk(T); yield return null; yield return null; for (int n = 0; n < 8; n++) { IyTest.Mouse_(d * 12, false); Kk(T); yield return null; } IyTest.Mouse_(Vector2.zero, false); yield return null; yield return null; Note($"민 쪽 {d} 고른 칸 {gamSel}, 둘러본 각도 {Mathf.DeltaAngle(ya, boy.cam.yaw):0.0}"); Kk(T, UnityEngine.InputSystem.Key.Digit1 + (i + 1) % 4); yield return null; yield return null; Note("숫자 " + gamMu); IyTest.Mouse_(Vector2.zero, false, -120); yield return null; yield return null; Note("휠 " + gamMu); IyTest.Mouse_(Vector2.zero, false); yield return new WaitForSeconds(.5f); IyTest.Mouse_(Vector2.zero, false, 0, true); yield return null; yield return null; IyTest.Mouse_(Vector2.zero, false); Kk(); yield return new WaitForSeconds(.3f); Note("오른쪽 단추로 그만 " + Sang()); }
            gamMu = 0; Kk(T); yield return null; yield return null; for (int n = 0; n < 8; n++) { IyTest.Mouse_(Vector2.up * 12, false); yield return null; } IyTest.Mouse_(Vector2.zero, false); Kk(T, UnityEngine.InputSystem.Key.Escape); for (int n = 0; n < 6; n++) yield return null; Note($"멈춤 창 {(Meomchum.On ? 1 : 0)} " + Sang()); Kk(T); yield return null; yield return null; Kk(UnityEngine.InputSystem.Key.Escape); yield return null; yield return null; Kk(); for (int n = 0; n < 20; n++) yield return null; Note($"닫고 {(Meomchum.On ? 1 : 0)} " + Sang());
            var be = FindAnyObjectByType<Bench>(); if (be) { for (int i = 0; i < 4; i++) { var bp = be.transform.TransformPoint(i == 0 ? new Vector3(0, 0, be.half.y + .3f) : i == 1 ? new Vector3(0, 0, -be.half.y - .3f) : new Vector3((i == 2 ? 1 : -1) * (be.half.x + .3f), 0, 0)); bp.y = Here_; me.Put(Gil.Near(bp), Yaw_(be.transform.position - bp)); yield return new WaitForSeconds(.3f); Note($"평상까지 {be.Far(me.transform.position):0.00}"); if (be.Far(me.transform.position) < .4f) break; } Kk(UnityEngine.InputSystem.Key.E); yield return null; yield return null; Kk(); yield return new WaitForSeconds(2); Note($"평상 {(Bench.on ? 1 : 0)} " + Sang()); DnGam(me, 0, 7); yield return new WaitForSeconds(.5f); DnGam(me, 1, 2); DnGam(me, 2, 0); Kk(T); yield return new WaitForSeconds(.6f); Note($"앉아서 {(Bench.on ? 1 : 0)} " + Sang()); Kk(); yield return new WaitForSeconds(.8f); Kk(UnityEngine.InputSystem.Key.E); yield return null; yield return null; Kk(); yield return new WaitForSeconds(1.5f); Note($"일어남 {(Bench.on ? 1 : 0)} " + Sang()); }
            DnGam(me, 0, 0); yield return new WaitForSeconds(.3f); DnGam(me, 0, 7); yield return new WaitForSeconds(3); var a0 = ae.Find(x => DnHanga(x)); if (a0 != null) { DnGam(a0.b, 0, 7); yield return new WaitForSeconds(.5f); } Note("엎드린 채 옮김 " + Sang()); yield return DnNagam(munDa.Find(x => x.sc == "Danji" || x.sc == "Sangga") ?? munDa[0]); yield break;
        }
        if (w[0] == "naga") { DnGam(me, 0, 7); yield return new WaitForSeconds(2); gamBot = Vector2.up; StartCoroutine(DnGamGoreum()); yield return new WaitForSeconds(.6f); FindAnyObjectByType<Meomchum>().StartCoroutine(Bulleo(-1)); yield break; }      // 엎드려서 창까지 연 채 첫 화면으로
        if (w[0] == "geot")
        {
            for (int n = 0; n < 2; n++)
            {
                Gong1 o = null; if (n == 0) { float best = 1e9f; foreach (var q in gongDa) if (q.g != null && (q.t.position - me.transform.position).magnitude is var d && d < best) { best = d; o = q; } if (o != null) { me.Put(Gil.Near(o.t.position + Vector3.back * .7f), 0); yield return new WaitForSeconds(.6f); yield return DnJup(me, o); yield return new WaitForSeconds(.8f); } }
                gamMu = 0; string Sang() => $"든 것 {(sonGong != null ? 1 : 0)}, 몸짓 {(gamDa.ContainsKey(me) ? 1 : 0)}, 고르는 중 {(gamYeol ? 1 : 0)}, 놀이터 몸 {(Jikjeop ? 1 : 0)}, 굳음 {(me.frozen ? 1 : 0)}"; Note("전 " + Sang());
                gamBot = new Vector2(-.7f, .7f); var p = me.transform.position; for (float t = 0; t < .8f; t += Time.deltaTime) { IyTest.Keys(UnityEngine.InputSystem.Key.T, UnityEngine.InputSystem.Key.W); yield return null; } Note($"고르며 걸은 거리 {(me.transform.position - p).magnitude:0.00}, " + Sang());
                for (float t = 0; t < .2f; t += Time.deltaTime) { IyTest.Keys(UnityEngine.InputSystem.Key.T); yield return null; } IyTest.Keys(); gamBot = null; yield return new WaitForSeconds(2); Note("하는 중 " + Sang());
                p = me.transform.position; for (float t = 0; t < 1.2f; t += Time.deltaTime) { IyTest.Keys(UnityEngine.InputSystem.Key.W); yield return null; } Note($"걸은 거리 {(me.transform.position - p).magnitude:0.00}, " + Sang()); IyTest.Keys(); yield return new WaitForSeconds(1.5f); Note("끝 " + Sang());
            }
            yield break;
        }
        if (w[0] == "ban") { int mu = int.Parse(w[1]), bn = int.Parse(w[2]); for (int n = 0; n < 4 && dong; n++) { var l = ae.FindAll(x => DnHanga(x)); if (w.Length > 3) l = l.FindAll(x => x.s.who == w[3]); if (l.Count == 0) { yield return new WaitForSeconds(1); n--; continue; } var a = l[n % l.Count]; a.b.Put(Gil.Near(me.transform.position + Quaternion.Euler(0, boy.cam.yaw + 75, 0) * Vector3.forward * 2.4f), 0); foreach (var x in ae) if (x != a) gamSwi[x.b] = Time.time + 9; gamSwi.Remove(a.b); boy.cam.dist = 3.4f; boy.cam.pitch = 12; yield return null; Note($"받기 {a.s.who} {mu} {bn}"); DnGam(me, mu, bn); yield return new WaitForSeconds(bn == 7 && mu == 0 ? 9 : mu == 1 && bn == 0 ? 4.5f : 7.5f); if (mu == 1 && bn == 0) { boy.cam.yaw += 180; for (float t = 0; t < 3; t += Time.deltaTime) { IyTest.Keys(UnityEngine.InputSystem.Key.W); yield return null; } IyTest.Keys(); yield return new WaitForSeconds(2.5f); if (a.b) Note($"따라옴 {(a.s.ttara ? 1 : 0)}, 사이 {(a.b.transform.position - me.transform.position).magnitude:0.0}미터"); boy.cam.yaw += 180; yield return new WaitForSeconds(1.5f); } if (gamDa.TryGetValue(me, out var g1)) g1.kkeun = true; yield return new WaitForSeconds(1.2f); } yield break; }
        foreach (var x in ae) if (x.b) gamSwi[x.b] = Time.time + 999; int only = w[0] != "" ? int.Parse(w[0]) : -1, hana = w.Length > 1 ? int.Parse(w[1]) : -1; boy.cam.dist = 2.5f; boy.cam.pitch = 7; boy.cam.aim = new Vector3(0, .70f, 0);
        for (int mu = 0; mu < 4; mu++) for (int i = 0; i < 8; i++)
            {
                if (only >= 0 && mu != only || hana >= 0 && i != hana) continue; var b = me; Note($"{GamMu[mu]} {GamGeul(mu)[i]}"); DnGam(b, mu, i); yield return new WaitForSeconds(mu == 0 ? .25f : .1f); float ya = b.transform.eulerAngles.y; if (gamDa.TryGetValue(b, out var g)) { ya = Yaw_(g.hyang); } if (mu == 0 && i == (int)Gm.Ssil) ya += 180; float y0 = ya + 180 + 22, y1 = ya + 180 + 92; if (mu == 2 || mu == 3) { boy.cam.dist = 2.2f; yield return new WaitForSeconds(1.5f); } else { boy.cam.yaw = y0; yield return new WaitForSeconds(hana >= 0 ? 2.2f : 1.3f); boy.cam.yaw = y1; yield return new WaitForSeconds(hana >= 0 ? 2.2f : 1.3f); if (hana >= 0) { boy.cam.yaw = ya + 30; yield return new WaitForSeconds(1.2f); } }
                if (gamDa.TryGetValue(b, out g)) g.kkeun = true; for (float t = 0; t < 1 && gamDa.ContainsKey(b); t += Time.deltaTime) yield return null; yield return new WaitForSeconds(.5f);
            }
    }
#endif
}

// 손가락 모양. TtwiTam의 Gorak은 봉 쥐는 손이라 늘 조금 오므림
public partial class Ttwigi
{
    // 손가락을 처음 모양에서 그만큼(도) 뒤로 폄. 처음 모양이 벌써 조금 굽어 있어서 안 펴면 주먹으로 보임. eom은 엄지 벌리기
    public void SonPyeo(int i, float an, float kkeut, float eom) { var h = b[6 + 3 * i].t.rotation * Quaternion.Inverse(b[6 + 3 * i].rest); for (int n = 0; n < 4; n++) fin[i, n].t.rotation = h * Quaternion.AngleAxis(-((n & 1) == 1 ? kkeut : an), curl[i]) * fin[i, n].rest; if (eom > 0) fin[i, 4].t.rotation = h * Quaternion.FromToRotation(thumbD[i], Vector3.Slerp(thumbD[i], thumbOut[i], eom * .5f)) * fin[i, 4].rest; }
    public void GeomjiPyeo(int i) { var h = b[6 + 3 * i].t.rotation * Quaternion.Inverse(b[6 + 3 * i].rest); fin[i, 0].t.rotation = h * Quaternion.AngleAxis(6, curl[i]) * fin[i, 0].rest; fin[i, 1].t.rotation = h * Quaternion.AngleAxis(22, curl[i]) * fin[i, 1].rest; }
}

// 머리 위로 튀어나왔다 사라지는 글. 오려 붙인 것처럼 하얀 테를 두름
[DefaultExecutionOrder(210)]
public class GamTteu : MonoBehaviour
{
    static TMP_FontAsset geul; static Sprite dong; static readonly Dictionary<Baeu, GamTteu> da = new Dictionary<Baeu, GamTteu>(); Baeu b; RectTransform r, root; CanvasGroup g; float t, sec; public void Kkeut() => sec = Mathf.Min(sec, t + .25f);
    // ㅠ, ㅋ 같은 낱자는 장면 글꼴에 없어서 여기 쓸 것만 그때 만듦
    public static TMP_FontAsset Geul { get { if (geul) return geul; var f = IyArt.One.ttf ? IyArt.One.ttf : Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic Bold", "Malgun Gothic" }, 64); geul = TMP_FontAsset.CreateFontAsset(f, 72, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 512, 512); if (!geul) return geul = IyArt.One.font; geul.TryAddCharacters("^ㅠ-_;ㅋㅡ+*=OTL", out var eop); if (!string.IsNullOrEmpty(eop)) Iyagi.Note("이모티콘 글자 없음 " + eop); return geul; } }
    public static float Sai(string s) => s[0] == 'ㅋ' ? -32 : 0;      // 낱자는 칸이 넓어서 띄엄띄엄 보임
    public static Sprite Dong { get { if (dong) return dong; const int n = 48; var x = new Texture2D(n, n, TextureFormat.RGBA32, false); for (int i = 0; i < n * n; i++) { float d = new Vector2(i % n - n / 2f + .5f, i / n - n / 2f + .5f).magnitude; x.SetPixel(i % n, i / n, new Color(1, 1, 1, Mathf.Clamp01(n / 2f - 1 - d))); } x.Apply(); return dong = Sprite.Create(x, new Rect(0, 0, n, n), Vector2.one / 2); } }

    public static GamTteu Tteu(RectTransform root, Baeu b, string s, Color c, float sec)
    {
        if (da.TryGetValue(b, out var o) && o) Destroy(o.gameObject); var e = new GameObject("이모티콘", typeof(RectTransform)).AddComponent<GamTteu>(); da[b] = e; e.b = b; e.root = root; e.sec = sec; e.r = (RectTransform)e.transform; e.r.SetParent(root, false); e.r.SetAsFirstSibling(); e.g = e.gameObject.AddComponent<CanvasGroup>(); e.g.alpha = 0;
        void W(Vector2 at, Color k) { var w = new GameObject("글").AddComponent<TextMeshProUGUI>(); w.transform.SetParent(e.r, false); w.font = Geul; w.fontSize = 84; w.fontStyle = FontStyles.Bold; w.color = k; w.text = s; w.characterSpacing = Sai(s); w.raycastTarget = false; w.textWrappingMode = TextWrappingModes.NoWrap; w.alignment = TextAlignmentOptions.Center; w.rectTransform.anchoredPosition = at; w.rectTransform.sizeDelta = new Vector2(500, 120); }
        W(new Vector2(3, -9), new Color(.07f, .04f, .06f, .35f)); for (int i = 0; i < 12; i++) { float a = i / 12f * Mathf.PI * 2; W(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 6, new Color(1, .985f, .94f)); } W(Vector2.zero, c); return e;
    }
    void LateUpdate()
    {
        t += Time.deltaTime; var cam = Camera.main; if (!b || !b.isActiveAndEnabled || !cam || t > sec) { if (b is not null && da.TryGetValue(b, out var o) && o == this) da.Remove(b); Destroy(gameObject); return; } float u = Mathf.Clamp01(t / .22f) - 1, pop = 1 + u * u * (2.7f * u + 1.7f), e = Mathf.Clamp01((sec - t) / .35f);
        var p = b.Top + Vector3.up * (b.folk.HeadTurn.x is > .35f or < -.35f ? .16f : .27f); var v = cam.WorldToViewportPoint(p); if (v.z < .1f) { g.alpha = 0; return; } var z = root.rect.size; var at = new Vector2((v.x - .5f) * z.x, (v.y - .5f) * z.y + 42 + 26 * (1 - e) * (1 - e)); at.y = Mathf.Min(at.y, z.y / 2 - 70); r.anchoredPosition = at; float k = Mathf.Clamp(3.4f / v.z, .42f, 1.1f) * (.25f + .75f * pop); r.localScale = new Vector3(k, k, 1); r.localRotation = Quaternion.Euler(0, 0, 5 * Mathf.Sin(t * 10) * Mathf.Exp(-t * 1.5f) + 1.5f * Mathf.Sin(t * 2.2f)); g.alpha = Mathf.Min(Mathf.Clamp01(t / .06f), e);
    }
}
#endif
