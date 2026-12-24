#if DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// 시험용 빌드에만. Makcha.exe -ddaktest 폴더 [-games 판수] [-skill 0~1] [-every 초] [-cheat] : 가짜 마우스로 접고 치면서 사진이랑 숫자를 남기고 꺼짐
public class DdakTest : MonoBehaviour
{
    static string dir; static Keyboard key; static Mouse mouse; static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-" + k); return i < 0 || i + 1 >= a.Length ? d : a[i + 1]; }
    static bool Has(string k) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-" + k) > 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go()
    {
        dir = Arg("ddaktest", ""); if (dir == "") return; Directory.CreateDirectory(dir); Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; foreach (var d in InputSystem.devices.ToArray()) InputSystem.RemoveDevice(d); key = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>(); new GameObject("시험").AddComponent<DdakTest>();
    }

    Ddak d; string was = ""; float inPhase, shotT; int n, errors; readonly List<string> log = new List<string>(); bool down; float skill; Vector2 err; float hold; int hits, flips, myFlips, myHits; Rule.Hit seen; int games; float t0; string flow = "";
    void Note(string s) { Debug.Log("[딱지] " + s); }
    void Pic(string s) => ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{n++:000}_{s.Replace(" ", "")}.png"));
    void Mouse_(Vector2 delta, bool press, float wheel = 0) { var m = new MouseState { delta = delta, scroll = new Vector2(0, wheel) }; if (press) m = m.WithButton(MouseButton.Left); InputSystem.QueueStateEvent(mouse, m); }
    IEnumerator Tap(Key k) { InputSystem.QueueStateEvent(key, new KeyboardState(k)); yield return null; yield return null; InputSystem.QueueStateEvent(key, new KeyboardState()); yield return null; }
    static float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f;

    IEnumerator Start()
    {
        Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception) { errors++; File.AppendAllText(Path.Combine(dir, "errors.txt"), m + "\n" + s + "\n"); } };
        if (Has("last")) Ddak.Began = 11; skill = float.Parse(Arg("skill", "0.6"), System.Globalization.CultureInfo.InvariantCulture); int want = int.Parse(Arg("games", "1")); float every = float.Parse(Arg("every", "0"), System.Globalization.CultureInfo.InvariantCulture); d = FindAnyObjectByType<Ddak>(); yield return new WaitForSeconds(1.5f); Pic("시작 전"); yield return Tap(Key.E); yield return new WaitForSeconds(.5f); if (!FindAnyObjectByType<Walker>().busy) { Note("시작 안 됨"); Application.Quit(); yield break; } t0 = Time.realtimeSinceStartup; bool cheat = Has("cheat"); float shut = 0; bool stuffed = false; float quiet = 0;
        while (games < want && Time.realtimeSinceStartup - t0 < 60 * want + 60)
        {
            string p = d.phase; quiet += Time.unscaledDeltaTime; if (p != was) { flow += $"{p}({inPhase:0.0}) "; was = p; inPhase = 0; quiet = 0; err = new Vector2(Bell(), Bell()) * Mathf.Lerp(.055f, .010f, skill); hold = Rule.Full + .12f + Bell() * Mathf.Lerp(.25f, .05f, skill); stuffed = false; shotT = .01f; if (p == "끝") { games++; Note($"끝난 판 {games}, 이긴 쪽 {(d.rule != null ? d.rule.Winner : -1)}, 흐른 시간 {Time.realtimeSinceStartup - t0:0}초"); } }
            inPhase += Time.unscaledDeltaTime; if (Has("burst") && p.EndsWith("치기") && p.StartsWith(Arg("burst", "0"))) { shut += Time.unscaledDeltaTime; if (shut > .066f) { shut = 0; Pic(p); } } else if (every > 0) { shut += Time.unscaledDeltaTime; if (shut > every) { shut = 0; Pic(p); } } else { if (shotT > 0 && inPhase > .45f) { shotT = 0; Pic(p); } }
            if (d.last != null && d.last != seen) { seen = d.last; bool mine = p.StartsWith("0"); hits++; if (mine) { myHits++; if (seen.flip) myFlips++; } if (seen.flip) flips++; Note($"{(mine ? "나" : "덕배")} 침: 세기 {seen.power:0.00}, 겨냥 {seen.fit:0.00}, 합 {seen.q:0.00}, 제일 선 각도 {seen.peak:0}, 넘어감 {seen.flip}, 구른 시간 {seen.a.Sec:0.00}/{seen.b.Sec:0.00}"); }
            // 단계마다 손이 할 일
            bool press = false; var delta = Vector2.zero; float wheel = 0;
            if (p == "고르기") { delta.x = Mathf.Sin(inPhase * 5) * 6; press = inPhase > .9f && Mathf.Repeat(inPhase, .3f) < .1f; }
            else if (p == "접는 중") { if (!stuffed && inPhase > .55f) { stuffed = true; if (Random.value < .6f) yield return Tap(Key.E); } press = inPhase > .9f && Mathf.Repeat(inPhase, .34f) < .12f; }
            else if (p == "0깔기") { wheel = Mathf.Abs(inPhase - .4f) < .008f ? 1 : 0; press = inPhase > .9f && Mathf.Repeat(inPhase, .4f) < .12f; }
            else if (p == "0겨누기" && d.rule != null && d.rule.ground >= 0 && d.seat[0] is Human h) { var to = d.rule.Best + err - h.aim; delta = Vector2.ClampMagnitude(to / .0004f * .12f, 40); if (inPhase > 1.2f && to.magnitude < .008f || h.hold > 0) press = h.hold < hold; if (cheat && h.hold <= 0 && inPhase > .6f) { InputSystem.QueueStateEvent(key, new KeyboardState(Key.R)); press = false; if (inPhase > 9) InputSystem.QueueStateEvent(key, new KeyboardState()); else { Mouse_(Vector2.zero, false); yield return null; continue; } } }
            else if (p == "1겨누기" && Has("stomp") && inPhase > .5f && inPhase < .6f) yield return Tap(Key.E);
            else if (p == "끝" && inPhase > 1.2f && games < want) { yield return Tap(Key.E); }
            Mouse_(delta, press, wheel); down = press; yield return null;
        }
        Note("흐름 " + flow); Note($"다 함. 판 {games}, 친 것 {hits}, 넘어간 것 {flips}, 내가 친 것 {myHits} 넘긴 것 {myFlips}, 오류 {errors}, 화면 수 {Time.frameCount / Time.realtimeSinceStartup:0}"); InputSystem.QueueStateEvent(key, new KeyboardState()); Mouse_(Vector2.zero, false); yield return Tap(Key.Escape); yield return new WaitForSeconds(1.5f); Pic("그만둠"); Note("그만둔 뒤 멈춘 시간 " + Time.timeScale + ", 걷기 " + !FindAnyObjectByType<Walker>().busy); yield return new WaitForSeconds(.5f); Application.Quit();
    }
}
#endif
