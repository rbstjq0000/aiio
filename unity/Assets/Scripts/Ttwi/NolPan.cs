#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// 놀이터에서 그냥 노는 판(./shot.sh nolda -). 규칙도 점수도 없음. 기구에 매달리고 올라가고 돌리고 뛰어내리는 것만
// 시험: -nol <폴더> [-only 이름,이름 -step 몇 장마다]. 이름은 아래 Sae. 옆에서 따라가며 찍고, 손이 봉에서 뜬 거리랑 머리가 봉에 닿는지를 log.txt에 적음
public partial class EolPan
{
#if NOL
    const bool Nol = true;
#else
    const bool Nol = false;
#endif
    static EolPan pan_; Vector3 nunAim; float tipT; string mwo; readonly Dictionary<string, float> bom_ = new Dictionary<string, float>();
    void NolAgain()
    {
        pan_ = this; st = St.Play; it = null; clock = 0; foreach (var k in All) { k.ice = false; k.word = null; k.say = 0; k.eol.Clear(); Mood(k, 0); k.t.hold = false; }
        void Put(Kid k, float x, float z, float yaw) { k.t.Put(new Vector3(x, .02f, z), yaw); k.go = k.home = new Vector2(x, z); } Put(me, 2.4f, -3.4f, 20); Put(kids[0], 1.6f, 3.4f, 20); Put(kids[1], -2.6f, 4.4f, 160); Put(kids[2], 3.2f, 4.6f, 330); Put(kids[3], 7.4f, -1.6f, 90); Put(kids[4], 4.2f, -4.2f, 200);
        NolAe.Jja(); foreach (var k in kids) { var q = k; var ae = new NolAe(k.t, (a, b) => Path(a, b, false), s => Say(q, s, 1.2f + s.Length * .085f)); k.t.bot = ae.Bot; }
        fc.yaw = 20; fc.pitch = 14; fc.dist = 4.4f; nunAim = fc.aim; fc.Jump(); var ar = System.Environment.GetCommandLineArgs(); int o = System.Array.IndexOf(ar, "-nol"); if (o > 0) StartCoroutine(NolFilm(ar[o + 1]));
    }
    void NolTick(float dt)
    {
        foreach (var k in All) { k.t.mud = M.Mud(k.P); M.Live(k.t.transform.position, k.t.vel, dt); Mood(k, k.t.eoji > .25f ? 4 : k.t.tam is Ttwigi.TamGeune or Ttwigi.TamDul or Ttwigi.TamEop or Ttwigi.TamDeung or Ttwigi.TamTagi or Ttwigi.TamMilgi or Ttwigi.TamDol ? 2 : 0); } M.Move(dt); NolCam(dt); Apart(); M.Veil(cam.transform.position, me.t.Nun, dt);
    }
    // 카메라는 발밑 말고 몸을 따라감. 어지러우면 화면도 조금 기우뚱
    void NolCam(float dt) { fc.near = 0; fc.aim = nunAim + me.t.Nun - me.t.transform.position; float e = me.t.eoji * me.t.eoji; fc.roll = Mathf.Lerp(fc.roll, e <= 0 ? 0 : Mathf.Sin(clock * 3.1f) * 5f * e + Mathf.Sin(clock * 1.7f) * 3 * e, 1 - Mathf.Exp(-6 * dt)); }
    // 기구마다 처음 몇 번만 단추를 알려 줌
    string NolTip() => me.t.tam switch
    {
        null => (mwo is { } m ? "Space  " + m : null), Ttwigi.TamGureum => "W  건너기      Space  위로 올라가기      Ctrl  놓기", Ttwigi.TamWi w => w.Sitting ? "Ctrl  내려가기" : "Ctrl  앉기      Space  뛰기", Ttwigi.TamKkok => "W A S D  내려가기      Space  뛰어내리기", Ttwigi.TamByeok => "W S  오르내리기      A D  옆으로      Space  뛰어내리기", Ttwigi.TamBar b => "W S  흔들기      A D  옆으로      Space  앞으로 뛰기",
        Ttwigi.TamBong => "W  오르기      A D  돌기      Ctrl  미끄러지기", Ttwigi.TamMilgi => "W  밀기      Shift  세게      Space  올라타기      Ctrl  놓기", Ttwigi.TamTagi => "W  가운데로      S  끝으로      Space  뛰어내리기", Ttwigi.TamGeune q => q.Dol ? "W  다리 뻗기      Space  내리기" : "앞으로 갈 때 W      뒤로 갈 때 S      Shift  서서 타기      A D  줄 꼬기      Space  뛰어내리기", Ttwigi.TamDul => "앞으로 갈 때 W      뒤로 갈 때 S      Space  내리기", Ttwigi.TamEop => "W S  발로 차기      Space  내리기", Ttwigi.TamDeung => "W  세게 밀기      Ctrl  그만", _ => null
    };
    void NolGui(float w, float h)
    {
        Rect Up(Kid k) { var v = cam.WorldToScreenPoint(k.head ? k.head.position + Vector3.up * .30f : k.Head); return v.z > 0 ? new Rect(v.x - 250, h - v.y - 40, 500, 40) : new Rect(-999, -999, 1, 1); } foreach (var k in kids) if (k.say > 0 && k.word != null && (k.P - me.P).magnitude < 9) Text(Up(k), k.word, 22, Color.white);
        if (Real.Now > tipT) { tipT = Real.Now + .12f; mwo = me.t.Mwo; } var s = NolTip(); if (s == null) return; bom_.TryGetValue(s, out float seen); if (seen > 14) return; if (Event.current.type == EventType.Repaint) bom_[s] = seen + Time.deltaTime; Text(new Rect(0, h * .87f, w, h * .06f), s, 22, new Color(1, 1, 1, Mathf.Clamp01((14 - seen) * 1.5f)));
    }

    // ── 시험 ── (이름, 초, 처음 자리, 보는 쪽, 카메라가 있는 쪽, 거리, 누르는 것(세상 방향))
    static (Vector2, bool, bool, bool) N_(float x = 0, float z = 0, bool run = false, bool down = false, bool jump = false) => (new Vector2(x, z), run, down, jump);
    static readonly (string n, float sec, Vector3 at, float yaw, float cam, float dist, System.Func<float, (Vector2, bool, bool, bool)> f)[] Sae =
    {
        ("hang", 2.6f, new Vector3(6.125f, 0, -.35f), 0, 90, 3.4f, t => N_(0, 0, false, false, t > .15f)),
        ("hangf", 2.6f, new Vector3(6.125f, 0, .35f), 0, 0, 3.4f, t => N_(0, 0, false, false, t > .15f)),
        ("cross", 7.5f, new Vector3(6.125f, 0, -.35f), 0, 90, 3.6f, t => N_(0, t > .9f ? 1 : 0, false, false, t > .15f && t < 1.0f)),
        ("crossf", 7.5f, new Vector3(6.125f, 0, -.35f), 0, 20, 3.4f, t => N_(0, t > .9f ? 1 : 0, false, false, t > .15f && t < 1.0f)),
        ("crossrun", 4.5f, new Vector3(6.125f, 0, -.35f), 0, 90, 3.6f, t => N_(0, t > .7f ? 1 : 0, true, false, t > .15f && t < .8f)),
        ("top", 6.5f, new Vector3(6.125f, 0, .35f), 0, 60, 3.6f, t => N_(0, t > 3.0f && t < 5.2f ? 1 : 0, false, false, t > .15f && t < .3f || t > .9f && t < 1.0f || t > 5.6f && t < 5.7f)),
        ("topf", 3.4f, new Vector3(6.125f, 0, .35f), 0, 0, 3.4f, t => N_(0, 0, false, false, t > .15f && t < .3f || t > .9f && t < 1.0f)),
        ("ladder", 5.5f, new Vector3(6.125f, 0, -1.45f), 0, 60, 3.4f, t => N_(0, t > .15f && t < 4.8f ? 1 : 0, false, false, t > .15f && t < .3f)),
        ("ladhang", 5.0f, new Vector3(6.125f, 0, -1.45f), 0, 90, 3.4f, t => N_(0, t > .15f && t < 1.9f || t > 2.5f ? 1 : 0, false, false, t > .15f && t < .3f || t > 2.0f && t < 2.1f)),
        ("sit", 6.0f, new Vector3(6.125f, 0, .35f), 0, 50, 3.6f, t => N_(0, 0, false, t > 2.8f && t < 2.9f || t > 5.0f && t < 5.1f, t > .15f && t < .3f || t > .9f && t < 1.0f)),
        ("jungle", 7.5f, new Vector3(10.4f, 0, -.63f), 0, 110, 3.8f, t => N_(0, t > .15f && t < 6.6f ? 1 : 0, false, false, t > .15f && t < .3f)),
        ("jungside", 6.0f, new Vector3(11.0f, 0, -.63f), 0, 160, 3.8f, t => N_(t > 1.4f && t < 4.6f ? -1 : 0, t > .15f && t < 1.3f ? 1 : t > 4.8f ? -1 : 0, false, false, t > .15f && t < .3f)),
        ("bar", 5.0f, new Vector3(-7.3f, 0, -2.1f), 90, 20, 3.6f, t => N_(t < .8f ? 0 : Mathf.Sin((t - .8f) * 3.9f) > 0 ? 1 : -1, 0, false, false, t > .15f && t < .3f || t > 3.95f && t < 4.05f)),
        ("barside", 4.0f, new Vector3(-7.3f, 0, -1.8f), 90, 90, 3.6f, t => N_(0, t > .8f && t < 2.6f ? -1 : 0, false, false, t > .15f && t < .3f)),
        ("pole", 6.5f, new Vector3(-.525f, 0, 4.30f), 0, 70, 3.6f, t => N_(0, t > .5f && t < 4.6f ? 1 : 0, false, t > 4.9f, t > .15f && t < .3f)),
        ("polef", 3.5f, new Vector3(-.525f, 0, 4.30f), 0, 180, 3.2f, t => N_(0, t > .5f ? 1 : 0, false, false, t > .15f && t < .3f)),
        ("polespin", 2.4f, new Vector3(-2.6f, 0, 4.35f), 90, 200, 3.8f, t => N_(1, 0, false, false, t > .60f && t < 1.0f)),
        ("tire", 2.2f, new Vector3(.6f, 0, -6.4f), 0, 90, 3.8f, t => N_(0, 1, false, false, t > .36f && t < .5f)),
        ("bench", 2.2f, new Vector3(-2.2f, 0, 4.9f), 0, 90, 3.8f, t => N_(0, t < 1.3f ? 1 : 0, false, false, t > .28f && t < .4f)),
        ("roll", 4.8f, new Vector3(6.125f, 0, 1.1f), 0, 90, 4.2f, t => N_(0, t > 2.9f ? 1 : 0, false, false, t > .15f && t < .3f || t > .9f && t < 1.0f || t > 3.3f && t < 3.4f)),
        ("chak", 4.6f, new Vector3(6.125f, 0, .35f), 0, 60, 3.8f, t => N_(t > 3.0f && t < 3.12f ? 1 : 0, 0, false, false, t > .15f && t < .3f || t > .9f && t < 1.0f || t > 3.02f && t < 3.1f)),
        ("push", 5.0f, new Vector3(6.0f, 0, -4.75f), 90, 180, 5.0f, t => Baeng_(t > .3f ? 1 : 0, false, false, t > .15f && t < .3f)),
        ("ride", 11.0f, new Vector3(6.0f, 0, -4.75f), 90, 180, 5.0f, t => t > 7.4f ? N_(0, 0, false, false, t < 7.5f) : t > 3.6f ? N_(0, t > 5.2f && t < 6.4f ? 1 : 0) : Baeng_(t > .3f ? 1 : 0, true, false, t > .15f && t < .3f || t > 3.5f)),
        ("dizzy", 9.0f, new Vector3(6.0f, 0, -4.75f), 90, 180, 4.4f, t => N_(t > 1.4f && t < 4.5f ? -1 : 0, 0)),
        ("dizzyf", 6.5f, new Vector3(5.6f, 0, -5.9f), 270, 270, 4.4f, t => N_(t < 5.0f ? -1 : 0, 0)),
        ("spinoff", 14.0f, new Vector3(6.0f, 0, -4.75f), 90, 180, 5.0f, t => t > 9.2f ? N_(t > 9.9f && t < 12.8f ? -1 : 0, 0, false, false, t < 9.3f) : t > 4.6f ? N_(0, t > 5.4f && t < 5.9f ? 1 : 0) : Baeng_(t > .3f ? 1 : 0, true, false, t > .15f && t < .3f || t > 4.5f)),
        ("jungjump", 9.0f, new Vector3(10.4f, 0, -.63f), 0, 110, 4.2f, t => N_(0, t > .15f && t < 5.6f ? 1 : t > 6.2f ? -1 : 0, false, false, t > .15f && t < .3f || t > 6.3f && t < 6.4f || t > 7.4f && t < 7.5f)),
        ("swing", 11.0f, new Vector3(4.5f, 0, 4.95f), 0, 90, 4.6f, t => N_(0, t < .6f || t > 9.2f ? 0 : pan_.me.t.tam is Ttwigi.TamGeune q ? q.om_ >= 0 ? 1 : -1 : 0, false, false, t > .15f && t < .3f || t > 8.0f && pan_.me.t.tam is Ttwigi.TamGeune w && w.th_ > .30f && w.om_ > 0)),
        ("swingup", 12.0f, new Vector3(4.5f, 0, 4.95f), 0, 90, 4.6f, t => N_(0, t < .6f ? 0 : Gu_(pan_.me), t > 2.2f && t < 2.3f, false, t > .15f && t < .3f)),
        ("swingupf", 9.0f, new Vector3(4.5f, 0, 4.95f), 0, 20, 4.4f, t => N_(0, t < .6f ? 0 : Gu_(pan_.me), t > 1.2f && t < 1.3f, false, t > .15f && t < .3f)),
        ("swingtw", 15.0f, new Vector3(4.5f, 0, 4.95f), 0, 24, 4.2f, t => N_(t > .9f && t < 7.6f ? 1 : 0, t > 10.4f && t < 11.4f ? 1 : 0, false, false, t > .15f && t < .3f || t > 13.4f && t < 13.5f)),
        ("swingduo", 13.0f, new Vector3(4.5f, 0, 6.02f), 180, 90, 4.8f, t => N_(0, t < 2.6f ? 0 : Gu_(pan_.me), false, false, t > 1.35f && t < 1.45f || t > 12.0f && t < 12.1f)),
        ("swingduof", 9.0f, new Vector3(4.5f, 0, 6.02f), 180, 35, 4.6f, t => N_(0, t < 2.6f ? 0 : Gu_(pan_.me), false, false, t > 1.35f && t < 1.45f)),
        ("swingeop", 10.0f, new Vector3(4.5f, 0, 2.5f), 0, 70, 4.8f, t => N_(0, pan_.me.t.tam is Ttwigi.TamEop ? t < 7.4f ? Gu_(pan_.me) : 0 : t < 3 ? 1 : 0, false, t > 7.6f && t < 7.7f, t > .30f && t < 1.2f && pan_.me.t.transform.position.z > 4.22f)),
        ("swingmil", 13.0f, new Vector3(4.5f, 0, 4.25f), 0, 90, 5.2f, t => N_(0, t > 4.5f && t < 8.5f ? 1 : 0, false, t > 11.6f && t < 11.7f, t > 1.35f && t < 1.45f)),
        ("skip", 3.5f, new Vector3(6.125f, 0, -.35f), 0, 90, 3.6f, t => N_(0, t > .7f ? 1 : 0, false, false, t > .15f && t < .8f || t > 1.6f && t < 1.7f || t > 2.4f && t < 2.5f)),
    };
    // 그네 구르기. 지금 가는 쪽으로 누름
    static float Gu_(Kid k) => k.t.tam switch { Ttwigi.TamGeune q => q.om_ >= 0 ? 1 : -1, Ttwigi.TamDul q => q.om_ >= 0 ? 1 : -1, Ttwigi.TamEop q => q.om_ >= -.05f ? 1 : -1, _ => 0 };
    // 둘이 하는 것 시험에서 같이 나오는 애(덕배). (자리, 보는 쪽, 누르는 것)
    static (Vector3 at, float yaw, System.Func<float, (Vector2, bool, bool, bool)> f)? Jjak_(string n) => n.StartsWith("swingduo") ? (new Vector3(4.5f, 0, 4.95f), 0, t => N_(0, t < 2.6f ? 0 : Gu_(pan_.kids[0]), false, false, t > .15f && t < .3f)) : n == "swingmil" ? (new Vector3(4.5f, 0, 4.95f), 0, t => N_(0, 0, false, false, t > .15f && t < .3f)) : null;
    // 뺑뺑이 둘레를 따라 누르기(접선 쪽)
    static (Vector2, bool, bool, bool) Baeng_(float f, bool run, bool down, bool jump) { var d = pan_.me.t.transform.position - Gigu.baengs[0].at; d.y = 0; var n = Vector3.Cross(Vector3.up, d.normalized) * f; return (new Vector2(n.x, n.z), run, down, jump); }
    IEnumerator NolFilm(string dir)
    {
        var a = System.Environment.GetCommandLineArgs(); string S(string k, string d) { int i = System.Array.IndexOf(a, k); return i > 0 ? a[i + 1] : d; } string only = S("-only", ""); int step = int.Parse(S("-step", "2")); float side = float.Parse(S("-side", "0")), far = float.Parse(S("-far", "1")); Directory.CreateDirectory(dir); Real.Cap(1 / 60f); Application.targetFrameRate = -1; fc.enabled = false; cam.fieldOfView = 26; me.t.cam = null; string s = ""; var hd = me.t.GetComponentsInChildren<Transform>().First(x => x.name == "Head");
        if (only == "watch")      // 애들이 저희끼리 노는 것. -sec 초 -at x,z -cam 각도 -dist 거리
        {
            me.t.bot = () => N_(); me.t.Put(new Vector3(-8.2f, .02f, -6.8f), 40); var v = S("-at", "2,0").Split(','); float sec = float.Parse(S("-sec", "40")), yw = float.Parse(S("-cam", "200")), ds = float.Parse(S("-dist", "13")); cam.fieldOfView = 40; var c0 = new Vector3(float.Parse(v[0]), .8f, float.Parse(v[1])); cam.transform.position = c0 + Quaternion.Euler(24, yw, 0) * Vector3.back * ds; cam.transform.LookAt(c0); int f = 0; float tt = 0, note = 0; if (S("-geu", "") is { Length: > 0 } gw) { var il = NolAe.All.Find(i => i.n == "그네"); var a0 = NolAe.aes[1]; a0.t.Put(il.at(a0) + Vector3.up * .02f, il.yaw(a0)); a0.Sijak(il, 0, 0, float.Parse(gw)); }      // -geu 0~1: 한 애를 그네에 바로 앉힘(0~.18은 밀어 달라고, .7부터는 같이 타자고 부름)
            while (tt < sec) { yield return new WaitForEndOfFrame(); if (f % (step * 15) == 0) { var x = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes($"{dir}/watch_{f / (step * 15):000}.jpg", x.EncodeToJPG(88)); Destroy(x); } if (tt >= note) { note += 1; s += $"{tt:0} "; foreach (var ae in NolAe.aes) s += $"| {ae.il?.n}{(ae.on ? "*" : "")} {ae.t.tam?.GetType().Name} {ae.At.x:0.0},{ae.At.y:0.0},{ae.At.z:0.0} "; s += "\n"; } f++; tt += 1 / 60f; yield return null; }
            File.WriteAllText(dir + "/log.txt", s); Application.Quit(); yield break;
        }
        foreach (var k in kids) { var q0 = k.t.bot; k.t.bot = () => N_(); k.t.Put(new Vector3(-8.4f + k.id * .5f, .02f, -7.0f), 0); }
        foreach (var q in Sae)
        {
            if (only != "" && !only.Split(',').Contains(q.n)) continue; float c = 0; me.t.bot = () => N_(); me.t.Put(q.at + Vector3.up * .02f, q.yaw); foreach (var b in Gigu.baengs) b.w = 0; foreach (var g in Gigu.geunes) { g.th = g.om = g.tw = g.twV = 0; } if (q.n.StartsWith("dizzy")) { me.t.eoji = 1; me.t.eojiS = 1; } kids[0].t.bot = () => N_(); if (Jjak_(q.n) is { } jj) { kids[0].t.Put(jj.at + Vector3.up * .02f, jj.yaw); kids[0].t.bot = () => jj.f(c); } else kids[0].t.Put(new Vector3(-8.4f, .02f, -7.0f), 0); for (int i = 0; i < 30; i++) yield return null; me.t.bot = () => q.f(c); int n = 0; var at = me.t.Nun;
            while (c < q.sec)
            {
                at = Vector3.Lerp(at, me.t.Nun, .2f); var look = at + Vector3.up * .80f; cam.transform.position = look + Quaternion.Euler(5, q.cam + side + 180, 0) * Vector3.back * (q.dist * far * 1.35f); cam.transform.LookAt(look); yield return new WaitForEndOfFrame();
                if (n % step == 0) { var x = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes($"{dir}/{q.n}_{n / step:000}.jpg", x.EncodeToJPG(88)); Destroy(x); }
                float gap = 9; foreach (var b in Gigu.sals) for (int k = 0; k < b.n; k++) { var d = hd.position + hd.up * .14f - b.At(k); gap = Mathf.Min(gap, new Vector2(d.y, Vector3.Dot(d, b.f)).magnitude); } s += $"{q.n} {c:0.00} {(me.t.tam == null ? "땅" : me.t.tam.GetType().Name)} {me.t.transform.position.x:0.00} {me.t.transform.position.y:0.00} {me.t.transform.position.z:0.00} 손뜸 {me.t.lack[0] * 100:0.0} {me.t.lack[1] * 100:0.0}cm 머리 {gap * 100:0}cm\n"; n++; c += 1 / 60f; yield return null;
            }
            if (me.t.tam != null) me.t.Naeri(Vector3.zero);
        }
        File.WriteAllText(dir + "/log.txt", s); Application.Quit();
    }
}
#endif
