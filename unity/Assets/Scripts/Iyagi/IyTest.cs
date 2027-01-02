#if DEVELOPMENT_BUILD || MAKCHA_TEST
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// 시험용 빌드에만. Iyagi.exe -iyagi 폴더 [-start 01:라벨] [-upto 02:라벨] [-every 초] [-say(말마다 한 장)] [-quick(말을 짧게)] [-skip(놀이는 건너뜀)] [-set "통=1200;점수=3"] [-skill 0~1]
// 저절로 넘기고, 길 찾아 걷고, 놀이도 혼자 둠. 끝에 사람이 하면 몇 분쯤 걸릴지랑 오류를 적음
[DefaultExecutionOrder(210)]
public partial class IyTest : MonoBehaviour
{
    static string dir; static Keyboard key; static Mouse mouse; public static bool skip; static int n, errors; static float shut; static string tag = "";
    internal static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-" + k); return i < 0 || i + 1 >= a.Length ? d : a[i + 1]; } static bool Has(string k) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-" + k) > 0; static float Num(string k, string d) => float.Parse(Arg(k, d), System.Globalization.CultureInfo.InvariantCulture);
    public static bool On { get { var d = Arg("iyagi", ""); return d != "" && d[0] != '-'; } } static bool say; static float every;

    // 대본을 고쳐 가며 볼 때. -daebon 폴더를 주면 파일을 다시 안 뽑아도 거기 글을 읽음
    public static string Text(string f) { var d = Arg("daebon", ""); if (d == "") return null; var p = Path.Combine(d, f + ".txt"); return File.Exists(p) ? File.ReadAllText(p) : null; }
    public static void Pic(string s) { foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_'); ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{n++:0000}_{s.Replace(" ", "")}.png")); }
    // 말 한마디가 뜬 다음 한 장
    public static void Line(Iyagi iy, string who, string s) { if (say) iy.StartCoroutine(After(iy, who, s)); }
    static IEnumerator After(Iyagi iy, string who, string s) { yield return new WaitForSecondsRealtime(Has("quick") ? .16f : .42f); Pic($"{iy.file}_{iy.label}_{who}_{(s.Length > 14 ? s.Substring(0, 14) : s)}"); }

    public static IEnumerator Run(Iyagi iy)
    {
        dir = Arg("iyagi", ""); Directory.CreateDirectory(dir); File.Delete(Path.Combine(dir, "seen.txt")); Iyagi.bot = true; Iyagi.fast = Has("quick"); Iyagi.skill = Num("skill", ".6"); Iyagi.son = Has("son"); skip = Has("skip"); Gwanjeol.gugyeong = Has("gwan"); say = Has("say"); every = Num("every", "0"); Purse.memo = Meok.robot = true; Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; foreach (var d in InputSystem.devices.ToArray()) InputSystem.RemoveDevice(d); key = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>();
#if EOL
        JiuLab.Gada(); Cctv.Kyeo();
#endif
        Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors++; File.AppendAllText(Path.Combine(dir, "errors.txt"), $"[{iy.file} {iy.label}] {m}\n{s}\n"); } }; var g = new GameObject("시험"); DontDestroyOnLoad(g); var one_ = g.AddComponent<IyTest>();
        iy.picks = (int)Num("picks", "0"); foreach (var q in Arg("set", "").Split(';')) { int i = q.IndexOf('='); if (i > 0) iy.var[q.Substring(0, i)] = q.Substring(i + 1); } Purse.Money((int)Num("won", "200") - Purse.Won); if (Has("geul")) Talk.jeok = true; if (Has("jjik")) one_.StartCoroutine(one_.Jjik((int)Num("jjik", "2"), Arg("jjikat", ""), (int)Num("jang", "3000"))); Jeong(Arg("jeong", "")); if (Has("pan")) { if (Num("hard", "-1") >= 0) Gwaja.hard = Num("hard", ".3"); Gwaja.kind = (int)Num("ga", "-1"); Gwaja.gak = Num("gak", "-34"); if (Has("ppalli")) { Application.targetFrameRate = -1; Real.Cap(1 / 60f); } if (Num("every", "0") > 0) one_.StartCoroutine(Jakku(Num("every", "2"))); yield return iy.Nolgi_(Arg("pan", ""), (int)Num("beon", "1")); Iyagi.Note($"놀이만 다 함. 오류 {errors}"); yield return new WaitForSecondsRealtime(.4f); Application.Quit(); yield break; } if (Has("pati")) { if (Has("ppalli")) { Application.targetFrameRate = -1; Real.Cap(1 / 60f); } int pn = (int)Num("pati", "3"); iy.StartCoroutine(iy.Pati_(pn)); { float ev = Num("every", "0"), nx = 0; while (!iy.patiKkeut) { if (ev > 0 && Time.realtimeSinceStartup > nx) { nx = Time.realtimeSinceStartup + ev; Pic("파티"); } yield return null; } } yield return new WaitForSecondsRealtime(2); Pic("시상"); Iyagi.Note($"파티 다 함. 오류 {errors}"); yield return new WaitForSecondsRealtime(.4f); Application.Quit(); yield break; } if (Has("dongbogi")) { yield return iy.DongBogi_(dir, Arg("dongbogi", ""), Arg("nugu", "덕배,지혜,동수")); yield break; } if (Has("view")) { yield return Views(iy); yield return new WaitForSecondsRealtime(.4f); Application.Quit(); yield break; } var st = Arg("start", "01:").Split(':'); float t0 = Time.realtimeSinceStartup; if (Has("cover")) { iy.StartCoroutine(iy.Cover_()); yield return new WaitForSecondsRealtime(2); Pic("첫 화면"); foreach (var q in Arg("press", "").Split(',')) if (q != "") { yield return Tap(Key.Digit1 + int.Parse(q) - 1); yield return new WaitForSecondsRealtime(1.2f); Pic("누름" + q); } { float wt = Num("wait", ".5"), ev = Num("every", "99"); for (float t = 0; t < wt; t += ev) { yield return new WaitForSecondsRealtime(Mathf.Min(ev, wt - t)); if (ev < 90) Pic("뒤"); } } Iyagi.Note($"첫 화면. {iy.file} {iy.label}, 오류 {errors}"); yield return new WaitForSecondsRealtime(.3f); Application.Quit(); yield break; }
        if (Has("gut")) GutTest.Sijak((int)Num("gut", "8"), Has("gutyet"));
        if (Has("f1")) { IEnumerator F1_() { yield return new WaitForSecondsRealtime(Num("f1", "12")); IyJjik.want = true; } one_.StartCoroutine(F1_()); }      // -f1 초: 그때 F1을 누른 것처럼
        if (Has("free")) Application.targetFrameRate = -1; yield return iy.Run(st[0], st.Length > 1 ? st[1] : "", Arg("upto", null)); float real = Time.realtimeSinceStartup - t0; Iyagi.Note("팔 꺾임" + Gwanjeol.Da().Replace("없음", "0")); Iyagi.Note($"다 함. {iy.file} {iy.label}, 오류 {errors}, 모르는 말 {Iyagi.odd}, 시험 {real:0}초, 말 {iy.said}마디 {iy.lineT:0}초, 걷기 {iy.walkT:0}초, 놀이 {iy.play_:0}초, 화면 바뀜 {IyCam.bakkwim}번, 얼굴 가림 {IyCam.bad}번(잰 것 {IyCam.shots}), 말풍선이 얼굴 가림 {100 * IyUi.garimT / Mathf.Max(1, IyUi.pungT):0.0}%(안 피하면 {100 * IyUi.garimT0 / Mathf.Max(1, IyUi.pungT):0.0}%), 사람이 하면 {(iy.lineT + iy.walkT * 1.3f + iy.play_) / 60:0.0}분쯤, 통 {iy.N("통")}, 화면 {Time.frameCount / Time.realtimeSinceStartup:0}장/초"); if (Iyagi.son) Iyagi.Note($"자판으로 걸은 것 {walked_:0}미터, E {uses}번, 카메라가 저절로 돈 것 {swingN:0}도 {swingK}번({swingT:0}초 동안)"); Iyagi.Note("빠르기 " + Screen.width + "x" + Screen.height + " " + Paces()); yield return new WaitForSecondsRealtime(.5f); Application.Quit();
    }
    // 장면마다 얼마나 부드럽나. -free를 붙이면 60장에서 안 막음. 평균이랑 제일 느린 20분의 1
    static readonly Dictionary<string, List<float>> pace = new Dictionary<string, List<float>>(); static float calm;
    static void Pace(Iyagi iy) { float dt = Time.unscaledDeltaTime; if (dt > .25f || iy.ui.Black) { calm = .6f; return; } if ((calm -= dt) > 0) return; var k = iy.scene ?? ""; if (!pace.TryGetValue(k, out var l)) pace[k] = l = new List<float>(); l.Add(dt); }
    static string Paces() { var s = ""; foreach (var q in pace) { var l = q.Value; if (l.Count < 60) continue; l.Sort(); float a = 0; foreach (var x in l) a += x; float b = 0; int m = Mathf.Max(1, l.Count / 20); for (int i = l.Count - m; i < l.Count; i++) b += l[i]; s += $"{q.Key} {l.Count / a:0}(느릴 때 {m / b:0}) "; } return s; }
    // ── 사람 손 흉내 ── -son이면 걷는 것도 자판으로 하고, E랑 고르기도 자판으로 누르고, 말도 가끔 눌러서 넘김. 막히면 적고 옮겨 놓음
    static float useT, talkT, pickT, roadT, stuckT; static int up_, uses; static float walked_; static Vector3 wasAt, lastAt; static bool held_; static List<Vector3> road = new List<Vector3>();
    static Vector3 Flat_(Vector3 v) { v.y = 0; return v; }
    // -mul이면 가는 길에 만질 수 있는 물건을 다 한 번씩 만져 봄
    static readonly HashSet<Thing> tried = new HashSet<Thing>(); static Thing mul; static float mulT; static bool mulIn; static int geuT;
    static bool Mul_(Iyagi iy, float dt, out Vector3 to)
    {
        to = default; if (!Has("mul") || !iy.Mine || !iy.boy) { mul = null; return false; } mulT += dt; if (mulIn) { if (iy.boy.walk.busy) { if (mul is Bench && mulT > 5 && (int)mulT % 2 == 0 && up_ <= 0) { Keys(Key.E); up_ = 2; } if (mulT > 50) { mulT = 44; Iyagi.Note("안 끝남 물건 " + (mul ? mul.word : "")); Pic("안끝남"); Pad.geuman = true; geuT = 2; } return false; } Iyagi.Note($"물건 {(mul ? mul.word : "")} {mulT:0}초"); mulIn = false; mul = null; }
        var p = iy.boy.transform.position; if (mul && mulT > 14) { Iyagi.Note("못 만짐 물건 " + mul.word); mul = null; } if (!mul) { float best = 14; foreach (var t in iy.boy.things) if (t && !tried.Contains(t) && t.word.Contains(Arg("mulman", "")) && t.Far(p) is var d && d < best) { best = d; mul = t; } if (!mul) return false; tried.Add(mul); mulT = 0; }
        to = mul is Ch c ? c.stand : mul is Jit j ? j.stand : mul.Mark; return true;
    }
    static float swing0, swingN, swingT, sitT, sideT, sideC; static int swingK, swingS, side = 1; static Vector3 sideAt;
    static readonly HashSet<string> seen = new HashSet<string>(); public static void Saw(string s) { if (dir != null && seen.Add(s)) File.AppendAllText(Path.Combine(dir, "seen.txt"), s + "\n"); }
    static void Sonsu(Iyagi iy)
    {
        if (geuT > 0 && --geuT == 0) Pad.geuman = false;
        if (iy.Mine && iy.boy && !iy.boy.walk.busy) { float w = iy.boy.cam.Swing, dw = w - swing0; swing0 = w; swingT += Time.unscaledDeltaTime; if (Mathf.Abs(dw) < 60) swingN += Mathf.Abs(dw); int sg = dw > .4f ? 1 : dw < -.4f ? -1 : 0; if (sg != 0 && sg != swingS) { swingK++; swingS = sg; } }
        float dt = Time.unscaledDeltaTime; if (Iyagi.game || Meomchum.On) { up_ = 0; return; } if (up_ > 0) { if (--up_ == 0) { Keys(); Mouse_(Vector2.zero, false); } return; }
        if (iy.Mine && Bench.on && !mulIn && (sitT += dt) > 3) { sitT = 0; Keys(Key.E); up_ = 2; return; }
        if (iy.ui.picking > 0) { if ((pickT += dt) > .9f) { pickT = 0; Keys(Key.Digit1 + iy.picks++ % iy.ui.picking); up_ = 2; } return; } pickT = 0;
        if (iy.can_ && (talkT -= dt) < 0) { talkT = Random.Range(.35f, 1.5f); Mouse_(Vector2.zero, true); up_ = 2; return; }
        bool my = Mul_(iy, dt, out var mt), go = iy.Mine && iy.boy && Iyagi.me && (!iy.boy.walk.busy || iy.Jik && Iyagi.me.tt.bot == null) && (my || Time.frameCount - Iyagi.aimF <= 2); if (!go) { if (held_) { held_ = false; Keys(); } stuckT = 0; return; }
        var p = iy.boy.transform.position; var to = my ? mt : Iyagi.aim; to.y = p.y; float far = Flat_(to - p).magnitude; walked_ += Flat_(p - lastAt).magnitude is var s_ && s_ < 1 ? s_ : 0; lastAt = p;
        if (GutTest.ga == null && Time.frameCount - Talk.markF <= 1 && Talk.markK == "E" && far < (my ? .8f : 2.2f) && (useT -= dt) < 0) { useT = 1.1f; uses++; if (my) { mulIn = true; mulT = 0; } Keys(Key.E); up_ = 2; held_ = false; return; }
        if ((roadT -= dt) < 0) { roadT = .35f; road = Gil.Find(p, to); } var next = to; foreach (var q in road) if (Flat_(q - p).magnitude > .30f) { next = q; break; }
        var d = Flat_(next - p).normalized; if ((sideC += dt) > .8f) { if (Flat_(p - sideAt).magnitude < .15f && far > .5f) { side = -side; sideT = .8f; } sideAt = p; sideC = 0; } if ((sideT -= dt) > 0) d = Quaternion.Euler(0, 100 * side, 0) * d; var f = Flat_(iy.boy.walk.cam.forward).normalized; float y = Vector3.Dot(d, f), x = Vector3.Dot(d, Vector3.Cross(Vector3.up, f)); var l = new List<Key>(); if (far > .30f) { if (y > .38f) l.Add(Key.W); if (y < -.38f) l.Add(Key.S); if (x > .38f) l.Add(Key.D); if (x < -.38f) l.Add(Key.A); if (far > 4) l.Add(Key.LeftShift); } Keys(l.ToArray()); held_ = true;
        stuckT += dt; if (stuckT > 5) { if (Flat_(p - wasAt).magnitude < .30f && far > .6f) { Iyagi.Note($"못 감 자판 {iy.file} {iy.label} {p.x:0.00} {p.z:0.00} 에서 {to.x:0.00} {to.z:0.00} 로"); var cc = iy.boy.GetComponent<CharacterController>(); cc.enabled = false; iy.boy.transform.position = Gil.Near(new Vector3(to.x, p.y, to.z)); cc.enabled = true; } stuckT = 0; wasAt = p; }
    }
    // 놀이 숫자 바꿔 보기. -jeong Bak.hard=.3;Bak.kind=2 (클래스의 static 칸)
    static void Jeong(string s)
    {
        foreach (var q in s.Split(';')) { int i = q.IndexOf('='), j = q.IndexOf('.'); if (i < 0 || j < 0 || j > i) continue; var c = typeof(IyTest).Assembly.GetType(q.Substring(0, j)); var f = c?.GetField(q.Substring(j + 1, i - j - 1), System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic); if (f == null) { Iyagi.Note("그런 칸 없음 " + q); continue; } f.SetValue(null, f.FieldType == typeof(string) ? q.Substring(i + 1) : f.FieldType == typeof(bool) ? q.Substring(i + 1) is "1" or "true" : System.Convert.ChangeType(float.Parse(q.Substring(i + 1), System.Globalization.CultureInfo.InvariantCulture), f.FieldType)); }
    }
    // 이어 찍기. 놀이가 시작하고(-jjikat 단계면 그 단계부터) 한 장에 60분의 1초씩, -jjik 장마다 하나
    static IEnumerator Jakku(float ev) { while (true) { yield return new WaitForSecondsRealtime(ev); Pic("놀이"); } }
    IEnumerator Jjik(int step, string on, int most)
    {
        string Ph() => Iyagi.nori is ISiheom h ? h.Dan : Iyagi.nori is Duel d ? d.phase : ""; while (!(Iyagi.game && (on == "" ? Ph() != "" && Ph() != "걸어감" : Ph().Contains(on)))) yield return null; Real.Cap(1 / 60f); Application.targetFrameRate = -1; int i = 0, k = 0; step = Mathf.Max(1, step);
        while (k < most && Iyagi.game) { yield return new WaitForEndOfFrame(); if (i++ % step == 0) { var x = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(dir, $"jj_{k++:0000}_{Ph()}.jpg"), x.EncodeToJPG(86)); Destroy(x); } yield return null; } Real.Cap(0); Application.targetFrameRate = 60;
    }
    bool played; void Update() { if (Iyagi.son && Iyagi.one) Sonsu(Iyagi.one); if (Iyagi.one) Pace(Iyagi.one); if (Iyagi.game && Iyagi.nori) { Play(Iyagi.nori); played = true; } else if (played) { played = false; Mouse_(Vector2.zero, false); Keys(); } if (every > 0 && (shut += Time.unscaledDeltaTime) > every) { shut = 0; var iy = Iyagi.one; Pic($"{iy.file}_{iy.label}"); } }

    // ── 가짜 손 ──
    public static void Mouse_(Vector2 d, bool press, float wheel = 0, bool right = false) { var m = new MouseState { delta = d, scroll = new Vector2(0, wheel) }; if (press) m = m.WithButton(MouseButton.Left); if (right) m = m.WithButton(MouseButton.Right); InputSystem.QueueStateEvent(mouse, m); }
    public static void Mouse_At(Vector2 p, Vector2 d, bool press) { var m = new MouseState { position = p, delta = d }; if (press) m = m.WithButton(MouseButton.Left); InputSystem.QueueStateEvent(mouse, m); }      // 멈춤 창 단추를 눌러 볼 때
    public static void Keys(params Key[] k) => InputSystem.QueueStateEvent(key, new KeyboardState(k));
    public static IEnumerator Tap(Key k) { Keys(k); yield return null; yield return null; Keys(); yield return null; }
    static float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f;
}
#endif
