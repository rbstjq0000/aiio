#if DEVELOPMENT_BUILD || MAKCHA_TEST
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// 시험용 빌드에만. Makcha.exe -ddaktest 폴더 [-games 판수] [-skill 0~1] [-every 초] [-cheat] : 가짜 마우스로 접고 치면서 사진이랑 숫자를 남기고 꺼짐
[DefaultExecutionOrder(200)] public class DdakTest : MonoBehaviour
{
    static string dir; static Keyboard key; static Mouse mouse; static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-" + k); return i < 0 || i + 1 >= a.Length ? d : a[i + 1]; }
    static float Num(string k, float d) => float.TryParse(Arg(k, ""), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : d; static bool Has(string k) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-" + k) > 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go()
    {
        dir = Arg("ddaktest", ""); if (dir == "") return; Directory.CreateDirectory(dir); Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; foreach (var d in InputSystem.devices.ToArray()) InputSystem.RemoveDevice(d); key = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>(); new GameObject("시험").AddComponent<DdakTest>();
    }

    Ddak d; string was = ""; float inPhase, shotT; int n, errors; readonly List<string> log = new List<string>(); bool down; float skill; Vector2 err; float hold, slantBy, want_; bool pushed; int hits, flips, myFlips, myHits; Rule.Hit seen; int games; float t0; string flow = "";
    readonly Dictionary<string, float[]> frame = new Dictionary<string, float[]>();   // 단계마다 꼭 나와야 하는 게 화면 밖에 있던 시간
    // 손목이 꺾인 각도. 단계마다 평균이랑 제일 큰 것, 45도 넘은 시간
    readonly Dictionary<string, float[]> bent = new Dictionary<string, float[]>();
    void Wrist(string p, params Son[] hands) { foreach (var h in hands) if (h && h.Shown && p != "") { var k = p + (h.left ? " 왼손" : ""); if (!bent.TryGetValue(k, out var b)) bent[k] = b = new float[4]; float dt = Real.Dt; b[0] += dt; b[1] += h.wrist * dt; b[2] = Mathf.Max(b[2], h.wrist); if (h.wrist > 45) b[3] += dt; } }
    string Wrists() { var s = "손목"; foreach (var b in bent) s += $" / {b.Key} {b.Value[1] / Mathf.Max(.01f, b.Value[0]):0}·{b.Value[2]:0}도 {b.Value[3]:0.0}초"; return s; }
    void Edge(string p)
    {
        Wrist(p, d.son);
        var c = d.cam.GetComponent<Camera>(); if (!d.cam.enabled || p == "") return; float o = 0; foreach (var k in d.cam.keep) { var v = c.WorldToViewportPoint((Vector3)k); o = Mathf.Max(o, v.z < 0 ? 1 : Mathf.Max(-v.x, v.x - 1, -v.y, v.y - 1)); } if (!frame.TryGetValue(p, out var f)) frame[p] = f = new float[3]; f[0] += Real.Dt; if (o > .002f) { f[1] += Real.Dt; if (o > f[2] && o > .06f) Pic("밖_" + p); } f[2] = Mathf.Max(f[2], o);
    }
    // 디딘 발이 몸 따라 미끄러지는지. 몸이 옮겨 가는 동안만 잼
    readonly Transform[] foot = new Transform[4]; readonly Vector3[] fw = new Vector3[4], bw = new Vector3[2]; readonly bool[] dw = new bool[4]; float slip, slipT, bodyGo, most; int took;
    void LateUpdate()
    {
        if (!d || !d.me || !d.cam.enabled || Time.deltaTime <= 0) return; if (!foot[0]) for (int w = 0; w < 2; w++) { var a = w == 0 ? d.me : d.him; a.Step += () => took++; foreach (var t in a.GetComponentsInChildren<Transform>()) { if (t.name == "FootL") foot[w * 2] = t; if (t.name == "FootR") foot[w * 2 + 1] = t; } }
        for (int w = 0; w < 2; w++) { var a = w == 0 ? d.me : d.him; var g = a.transform.position - bw[w]; g.y = 0; bw[w] = a.transform.position; bool go = g.magnitude / Time.deltaTime > .15f && g.magnitude < .3f; if (go) bodyGo += g.magnitude; for (int i = 0; i < 2; i++) { int k = w * 2 + i; var p = foot[k].position; var s = p - fw[k]; s.y = 0; fw[k] = p; bool on = a.Down(i); if (go && on && dw[k]) { slip += s.magnitude; slipT += g.magnitude; } dw[k] = on; } }
        if (d.phase != "" && d.phase != "걸어감") most = Mathf.Max(most, d.spot.magnitude);
    }
    void Note(string s) { Debug.Log("[딱지] " + s); }
    // -film 1 [-on 단계 -from 초 -shots 장]: 게임 시간을 한 장에 1/60초로 묶고 이어서 찍음. -on을 안 붙이면 딱지치기가 시작하고 나서부터
    bool roll; IEnumerator Film(int step, float from, int shots) { string on = Arg("on", ""); while (!d || !(on != "" ? d.phase.Contains(on) : d.phase != "")) yield return null; yield return new WaitForSeconds(from); roll = true; Real.Cap(1 / 60f); for (int i = 0; i < shots * step; i++) { if (i % step == 0) Pic("필름" + d.phase); yield return new WaitForEndOfFrame(); yield return null; } Real.Cap(0); Application.Quit(); }
    void Pic(string s) { if (roll && !s.StartsWith("필름")) return; ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{(n++).ToString(Num("shots", 60) > 990 ? "0000" : "000")}_{s.Replace(" ", "")}.png")); }
    void Mouse_(Vector2 delta, bool press, float wheel = 0) { var m = new MouseState { delta = delta, scroll = new Vector2(0, wheel) }; if (press) m = m.WithButton(MouseButton.Left); InputSystem.QueueStateEvent(mouse, m); }
    IEnumerator Tap(Key k) { InputSystem.QueueStateEvent(key, new KeyboardState(k)); yield return null; yield return null; InputSystem.QueueStateEvent(key, new KeyboardState()); yield return null; }
    static float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f;

    IEnumerator Start()
    {
        Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception) { errors++; File.AppendAllText(Path.Combine(dir, "errors.txt"), m + "\n" + s + "\n"); } };
        if (Num("film", 0) > 0) StartCoroutine(Film((int)Num("film", 1), Num("from", 0), (int)Num("shots", 60))); if (Has("last")) Ddak.Began = 11; if (Has("wild")) Rule.Wild = 1; skill = float.Parse(Arg("skill", "0.6"), System.Globalization.CultureInfo.InvariantCulture); int want = int.Parse(Arg("games", "1")); float every = float.Parse(Arg("every", "0"), System.Globalization.CultureInfo.InvariantCulture); if (Arg("at", "") != "") { DontDestroyOnLoad(gameObject); yield return new WaitForSeconds(.5f); Trip.To(Arg("at", ""), Arg("spot", ""), "시험", FindAnyObjectByType<Talk>().font); yield return new WaitForSeconds(3); } d = FindAnyObjectByType<Ddak>(); yield return new WaitForSeconds(1.5f); Pic("시작 전"); yield return Tap(Key.E); yield return new WaitForSeconds(.5f); if (!FindAnyObjectByType<Walker>().busy) { Note("시작 안 됨"); Application.Quit(); yield break; } t0 = Time.realtimeSinceStartup; bool cheat = Has("cheat"); float shut = 0; bool stuffed = false, turned = false; float quiet = 0;
        while (games < want && Time.realtimeSinceStartup - t0 < float.Parse(Arg("sec", (Num("film", 0) > 0 ? 1500 : 60 * want + 60).ToString()), System.Globalization.CultureInfo.InvariantCulture))
        {
            string p = d.phase; quiet += Real.Dt; if (p != was) { flow += $"{p}({inPhase:0.0}) "; was = p; inPhase = 0; quiet = 0; err = new Vector2(Bell(), Bell()) * Mathf.Lerp(.055f, .010f, skill); hold = Rule.Full + .12f + Bell() * Mathf.Lerp(.25f, .05f, skill); stuffed = turned = false; shotT = .01f; if (p == "끝") { games++; Note($"끝난 판 {games}, 이긴 쪽 {(d.rule != null ? d.rule.Winner : -1)}, 흐른 시간 {Time.realtimeSinceStartup - t0:0}초"); } }
            inPhase += Mathf.Min(.04f, Real.Dt); Edge(p); if (Has("burst") && p.EndsWith("치기") && p.StartsWith(Arg("burst", "0"))) { shut += Real.Dt; if (shut > .066f) { shut = 0; Pic(p); } } else if (every > 0) { shut += Real.Dt; if (shut > every) { shut = 0; Pic(p); } } else { if (shotT > 0 && inPhase > .45f) { shotT = 0; Pic(p); } }
            if (d.last != null && d.last != seen) { seen = d.last; bool mine = p.StartsWith("0"); hits++; if (mine) { myHits++; if (seen.flip) myFlips++; } if (seen.flip) flips++; Note($"{(mine ? "나" : "덕배")} 침: 세기 {seen.power:0.00}, 겨냥 {seen.fit:0.00}, 합 {seen.q:0.00}, 제일 선 각도 {seen.peak:0}, 넘어감 {seen.flip}, 구른 시간 {seen.a.Sec:0.00}/{seen.b.Sec:0.00}, 멈춘 자리 ({seen.stop.x * 100:0}, {seen.stop.y * 100:0})cm{(seen.far ? " 너무 멀어서 다시 놓음" : "")}"); }
            // 단계마다 손이 할 일
            bool press = false; var delta = Vector2.zero; float wheel = 0;
            if (p == "고르기") { delta.x = Mathf.Sin(inPhase * 5) * 6; press = inPhase > .9f && Mathf.Repeat(inPhase, .3f) < .1f; }
            else if (p == "접는 중") { if (!stuffed && inPhase > .55f) { stuffed = true; if (Random.value < .6f) yield return Tap(Key.E); } press = inPhase > .9f && Mathf.Repeat(inPhase, .34f) < .12f; }
            else if (p == "0깔기") { delta = new Vector2(Mathf.Sin(inPhase * 4) * 9, Mathf.Cos(inPhase * 3) * 5); press = inPhase > 2.0f && Mathf.Repeat(inPhase, .4f) < .12f; }
            else if (p == "0겨누기" && d.rule != null && d.rule.ground >= 0 && d.seat[0] is Human h)
            {
                if (inPhase < .05f) { slantBy = Bell() * Mathf.Lerp(.35f, .05f, skill); want_ = Mathf.Clamp(1.0f - Mathf.Abs(Bell()) * Mathf.Lerp(.5f, .08f, skill), .15f, 1); pushed = false; } var to = d.rule.Best + err - h.aim;
                if (!d.wound) { pushed = false; delta = Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / .0004f * .12f, 40); if (!turned && inPhase > .8f) { turned = true; if (Random.value < .6f) wheel = Random.value < .5f ? 1 : -1; } press = inPhase > 1.5f && (to.magnitude < .008f || down); }
                else { press = true; if (d.draw >= want_ - .01f) pushed = true; delta = pushed ? new Vector2(slantBy, 1) * 2600 * Real.Dt : new Vector2(0, -3); }
                if (cheat && !d.wound && inPhase > .6f) { InputSystem.QueueStateEvent(key, new KeyboardState(Key.R)); press = false; if (inPhase > 9) InputSystem.QueueStateEvent(key, new KeyboardState()); else { Mouse_(Vector2.zero, false); yield return null; continue; } }
            }
            else if (p == "1겨누기" && Has("stomp") && inPhase > .5f && inPhase < .6f) yield return Tap(Key.E);
            else if (p == "끝" && inPhase > 1.2f && games < want) { yield return Tap(Key.E); }
            Mouse_(delta, press, wheel); down = press; yield return null;
        }
        Note("흐름 " + flow); Note(Wrists()); foreach (var f in frame) Note($"화면 {f.Key}: {f.Value[0]:0.0}초 가운데 밖에 {f.Value[1]:0.00}초, 제일 많이 나간 것 {f.Value[2] * 100:0}%"); Note($"자리 옮긴 것 {bodyGo:0.0}m, 걸음 {took}, 그동안 디딘 발이 밀린 것 몸이 간 거리의 {100 * slip / Mathf.Max(.01f, slipT):0}%, 가운데가 제일 멀리 간 것 {most * 100:0}cm"); Note($"다 함. 판 {games}, 친 것 {hits}, 넘어간 것 {flips}, 내가 친 것 {myHits} 넘긴 것 {myFlips}, 오류 {errors}, 화면 수 {Time.frameCount / Time.realtimeSinceStartup:0}"); InputSystem.QueueStateEvent(key, new KeyboardState()); Mouse_(Vector2.zero, false); yield return Tap(Key.Escape); yield return new WaitForSeconds(1.5f); Pic("그만둠"); Note("그만둔 뒤 멈춘 시간 " + Time.timeScale + ", 걷기 " + !FindAnyObjectByType<Walker>().busy); yield return new WaitForSeconds(.5f); Application.Quit();
    }
}
#endif
