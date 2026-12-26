#if DEVELOPMENT_BUILD || MAKCHA_TEST
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// 시험용 빌드에만 들어감. Nori.exe -noritest 폴더 -from 0 -to 29 -n 24 로 켜면 자동 손이 그만큼 끝까지 해 보고 표로 남김. -shots를 붙이면 화면을 찍고, -hand를 붙이면 가짜 글쇠랑 마우스로 진짜 하듯이 해 봄
public class NoriTest : MonoBehaviour
{
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-" + k); return i < 0 ? d : i + 1 < a.Length ? a[i + 1] : ""; }
    static string dir; Nori n; int bad; string first = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go() { dir = Arg("noritest", null); if (dir == null) return; Directory.CreateDirectory(dir); Application.runInBackground = true; new GameObject("시험").AddComponent<NoriTest>(); }

    IEnumerator Start()
    {
        n = FindAnyObjectByType<Nori>(); n.bot = true; Application.logMessageReceived += (m, s, k) => { if (k == LogType.Exception || k == LogType.Error) { bad++; if (first == "") first = m + " " + s.Split('\n')[0]; } };
        int from = int.Parse(Arg("from", "0")), to = int.Parse(Arg("to", "29")), many = int.Parse(Arg("n", "24")); yield return null;
        if (Arg("shots", null) != null) { yield return Shots(from, to); Application.Quit(); yield break; }
        if (Arg("hand", null) != null) { yield return Hand(from, to); Application.Quit(); yield break; }
        n.fast = true; var o = new StringBuilder();
        for (int g = from; g <= to; g++)
        {
            int win = 0, late = 0, score = 0; float sum = 0, longest = 0; bad = 0; first = ""; string why = ""; var clock = System.Diagnostics.Stopwatch.StartNew();
            for (int k = 0; k < many && clock.ElapsedMilliseconds < 9000; k++)
            {
                n.Begin(g, 100 + k); int f = 0; const float dt = 1 / 50f; bool died = false;
                try { while (!n.game.over && f++ < 50 * 300) n.Step(dt, n.game.Bot(dt)); } catch (System.Exception e) { bad++; if (first == "") first = e.GetType().Name + " " + e.StackTrace.Split('\n')[0].Trim(); died = true; }
                if (!died) { if (!n.game.over) late++; else if (n.game.win) win++; } sum += n.game.t; longest = Mathf.Max(longest, n.game.t); score += n.game.score; if (n.game.over) why = (n.game.win ? "이김 " : "짐 ") + n.game.why; many_ = k + 1; yield return null;
            }
            o.AppendLine($"{Nori.All[g].name}\t이김 {win * 100 / many_}%\t{many_}판\t평균 {sum / many_:0}초\t제일 긴 판 {longest:0}초\t안 끝남 {late}\t오류 {bad} {first}\t{why}"); File.WriteAllText(Path.Combine(dir, $"결과{from}.txt"), o.ToString());
        }
        Application.Quit();
    }
    int many_;

    IEnumerator Shots(int from, int to)
    {
        Time.captureFramerate = 30; if (from == 0) { yield return new WaitForSeconds(.4f); yield return Snap("menu"); }
        if (Arg("bare", null) != null) foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)) c.enabled = false;
        var at = Arg("at", "3,9").Split(','); for (int g = from; g <= to; g++) { n.Begin(g, int.Parse(Arg("seed", "7"))); float was = 0; for (int k = 0; k < at.Length; k++) { float w = float.Parse(at[k], System.Globalization.CultureInfo.InvariantCulture); yield return new WaitForSeconds(w - was); was = w; yield return Snap($"{g:00}_{k}"); } }
    }
    // ── 진짜 손처럼 ──
    Keyboard key; Mouse mouse; Vector2 at_; bool stick;
    void Send(In i, bool click, params Key[] more)
    {
        var k = more.ToList(); if (i.l || i.move.x < -.38f) k.Add(Key.A); if (i.r || i.move.x > .38f) k.Add(Key.D); if (i.u || i.move.y > .38f) k.Add(Key.W); if (i.d || i.move.y < -.38f) k.Add(Key.S); if (i.hold && !click) k.Add(Key.Space);
        InputSystem.QueueStateEvent(key, new KeyboardState(k.ToArray())); var m = new MouseState { position = at_ }; if (i.hold && click) m = m.WithButton(MouseButton.Left); InputSystem.QueueStateEvent(mouse, m);
    }
    IEnumerator Hand(int from, int to)
    {
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; foreach (var d in InputSystem.devices.ToArray()) InputSystem.RemoveDevice(d); key = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>(); n.bot = false; Time.captureFramerate = 50; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; var o = new StringBuilder(); yield return null;
        void Note(string s) { o.AppendLine(s); File.WriteAllText(Path.Combine(dir, $"손{from}.txt"), o.ToString()); }
        IEnumerator Tap(params Key[] k) { Send(default, false, k); yield return null; yield return null; Send(default, false); yield return null; yield return null; }
        if (from == 0)
        {
            yield return Tap(Key.D); yield return Tap(Key.S); yield return new WaitForSeconds(.3f); yield return Snap("손_고르기"); yield return Tap(Key.Space); Note("고르고 Space\t" + (n.game != null ? n.game.GetType().Name : "안 켜짐")); yield return new WaitForSeconds(.5f); yield return Tap(Key.Escape); Note("Esc로 목록\t" + (n.game == null ? "됨" : "안 됨"));
            at_ = new Vector2(Screen.width * .27f, Screen.height * .79f); InputSystem.QueueStateEvent(mouse, new MouseState { position = at_, delta = new Vector2(5, 1) }); yield return null; yield return null; InputSystem.QueueStateEvent(mouse, new MouseState { position = at_ }.WithButton(MouseButton.Left)); yield return null; yield return null; Send(default, false); yield return null; Note("마우스로 고르기\t" + (n.game != null ? n.game.GetType().Name : "안 켜짐"));
        }
        for (int g = from; g <= to; g++)
        {
            bad = 0; first = ""; n.Begin(g, 300); var me = n.game; bool click = Nori.All[g].keys.Contains("마우스"); float idle = 0; yield return null;
            while (!me.over && me.t < 110) { var i = me.Bot(Mathf.Min(Time.deltaTime, .034f)); if (click) { var w = i.wall != Vector3.zero ? i.wall : i.aim != Vector3.zero ? new Vector3(i.aim.x, me.plane, i.aim.z) : Vector3.zero; if (w != Vector3.zero) { var s = n.cam.WorldToScreenPoint(w); at_ = new Vector2(Mathf.Clamp(s.x, 0, Screen.width - 1), Mathf.Clamp(s.y, 0, Screen.height - 1)); } else if (i.ptr != Vector2.zero) at_ = new Vector2(i.ptr.x * Screen.width, i.ptr.y * Screen.height); } Send(i, click); yield return null; }
            string res = me.over ? (me.win ? "이김 " : "짐 ") + me.why : "110초 안에 안 끝남"; Send(default, false); for (idle = 0; idle < 1.8f; idle += Time.deltaTime) yield return null; if (g % 5 == 0) yield return Snap($"손_끝{g:00}"); string again = "-"; if (me.over) { yield return Tap(Key.Space); again = n.game != null && n.game != me && !n.game.over ? "다시 됨" : "다시 안 됨"; } yield return Tap(Key.Escape); Note($"{Nori.All[g].name}\t{res}\t{me.t:0}초\t{again}\t목록 {(n.game == null ? "됨" : "안 됨")}\t오류 {bad} {first}");
        }
    }
    IEnumerator Snap(string s) { yield return new WaitForEndOfFrame(); var t = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(dir, s + ".jpg"), t.EncodeToJPG(88)); Destroy(t); }
}
#endif
