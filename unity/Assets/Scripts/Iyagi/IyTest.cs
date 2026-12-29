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
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-" + k); return i < 0 || i + 1 >= a.Length ? d : a[i + 1]; } static bool Has(string k) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-" + k) > 0; static float Num(string k, string d) => float.Parse(Arg(k, d), System.Globalization.CultureInfo.InvariantCulture);
    public static bool On { get { var d = Arg("iyagi", ""); return d != "" && d[0] != '-'; } } static bool say; static float every;

    // 대본을 고쳐 가며 볼 때. -daebon 폴더를 주면 파일을 다시 안 뽑아도 거기 글을 읽음
    public static string Text(string f) { var d = Arg("daebon", ""); if (d == "") return null; var p = Path.Combine(d, f + ".txt"); return File.Exists(p) ? File.ReadAllText(p) : null; }
    public static void Pic(string s) { foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_'); ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{n++:0000}_{s.Replace(" ", "")}.png")); }
    // 말 한마디가 뜬 다음 한 장
    public static void Line(Iyagi iy, string who, string s) { if (say) iy.StartCoroutine(After(iy, who, s)); }
    static IEnumerator After(Iyagi iy, string who, string s) { yield return new WaitForSecondsRealtime(Has("quick") ? .16f : .42f); Pic($"{iy.file}_{iy.label}_{who}_{(s.Length > 14 ? s.Substring(0, 14) : s)}"); }

    public static IEnumerator Run(Iyagi iy)
    {
        dir = Arg("iyagi", ""); Directory.CreateDirectory(dir); Iyagi.bot = true; Iyagi.fast = Has("quick"); Iyagi.skill = Num("skill", ".6"); skip = Has("skip"); say = Has("say"); every = Num("every", "0"); Purse.memo = Meok.robot = true; Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; foreach (var d in InputSystem.devices.ToArray()) InputSystem.RemoveDevice(d); key = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>();
        Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors++; File.AppendAllText(Path.Combine(dir, "errors.txt"), $"[{iy.file} {iy.label}] {m}\n{s}\n"); } }; var g = new GameObject("시험"); DontDestroyOnLoad(g); g.AddComponent<IyTest>();
        iy.picks = (int)Num("picks", "0"); foreach (var q in Arg("set", "").Split(';')) { int i = q.IndexOf('='); if (i > 0) iy.var[q.Substring(0, i)] = q.Substring(i + 1); } Purse.Money((int)Num("won", "200") - Purse.Won); if (Has("view")) { yield return Views(iy); yield return new WaitForSecondsRealtime(.4f); Application.Quit(); yield break; } var st = Arg("start", "01:").Split(':'); float t0 = Time.realtimeSinceStartup; if (Has("cover")) { iy.StartCoroutine(iy.Cover_()); yield return new WaitForSecondsRealtime(2); Pic("첫 화면"); foreach (var q in Arg("press", "").Split(',')) if (q != "") { yield return Tap(Key.Digit1 + int.Parse(q) - 1); yield return new WaitForSecondsRealtime(1.2f); Pic("누름" + q); } yield return new WaitForSecondsRealtime(Num("wait", ".5")); Iyagi.Note($"첫 화면. {iy.file} {iy.label}, 오류 {errors}"); yield return new WaitForSecondsRealtime(.3f); Application.Quit(); yield break; }
        if (Has("free")) Application.targetFrameRate = -1; yield return iy.Run(st[0], st.Length > 1 ? st[1] : "", Arg("upto", null)); float real = Time.realtimeSinceStartup - t0; Iyagi.Note($"다 함. {iy.file} {iy.label}, 오류 {errors}, 모르는 말 {Iyagi.odd}, 시험 {real:0}초, 말 {iy.said}마디 {iy.lineT:0}초, 걷기 {iy.walkT:0}초, 놀이 {iy.play_:0}초, 얼굴 가림 {IyCam.bad}번(잰 것 {IyCam.shots}), 사람이 하면 {(iy.lineT + iy.walkT * 1.3f + iy.play_) / 60:0.0}분쯤, 통 {iy.N("통")}, 화면 {Time.frameCount / Time.realtimeSinceStartup:0}장/초"); Iyagi.Note("빠르기 " + Screen.width + "x" + Screen.height + " " + Paces()); yield return new WaitForSecondsRealtime(.5f); Application.Quit();
    }
    // 장면마다 얼마나 부드럽나. -free를 붙이면 60장에서 안 막음. 평균이랑 제일 느린 20분의 1
    static readonly Dictionary<string, List<float>> pace = new Dictionary<string, List<float>>(); static float calm;
    static void Pace(Iyagi iy) { float dt = Time.unscaledDeltaTime; if (dt > .25f || iy.ui.Black) { calm = .6f; return; } if ((calm -= dt) > 0) return; var k = iy.scene ?? ""; if (!pace.TryGetValue(k, out var l)) pace[k] = l = new List<float>(); l.Add(dt); }
    static string Paces() { var s = ""; foreach (var q in pace) { var l = q.Value; if (l.Count < 60) continue; l.Sort(); float a = 0; foreach (var x in l) a += x; float b = 0; int m = Mathf.Max(1, l.Count / 20); for (int i = l.Count - m; i < l.Count; i++) b += l[i]; s += $"{q.Key} {l.Count / a:0}(느릴 때 {m / b:0}) "; } return s; }
    bool played; void Update() { if (Iyagi.one) Pace(Iyagi.one); if (Iyagi.game && Iyagi.nori) { Play(Iyagi.nori); played = true; } else if (played) { played = false; Mouse_(Vector2.zero, false); Keys(); } if (every > 0 && (shut += Time.unscaledDeltaTime) > every) { shut = 0; var iy = Iyagi.one; Pic($"{iy.file}_{iy.label}"); } }

    // ── 가짜 손 ──
    public static void Mouse_(Vector2 d, bool press, float wheel = 0, bool right = false) { var m = new MouseState { delta = d, scroll = new Vector2(0, wheel) }; if (press) m = m.WithButton(MouseButton.Left); if (right) m = m.WithButton(MouseButton.Right); InputSystem.QueueStateEvent(mouse, m); }
    public static void Keys(params Key[] k) => InputSystem.QueueStateEvent(key, new KeyboardState(k));
    public static IEnumerator Tap(Key k) { Keys(k); yield return null; yield return null; Keys(); yield return null; }
    static float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f;
}
#endif
