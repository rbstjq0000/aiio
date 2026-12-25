#if DEVELOPMENT_BUILD
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// 시험용 빌드에만. Makcha.exe -matdae 폴더 -which paeng|hak|mini|jiu|alkka [-games 판수] [-skill 0~1] [-every 초] [-only 단계] [-cheat] [-bail 단계(그 단계에서 Esc)] : 놀이 고르기로 찾아가서 가짜 마우스로 두면서 사진이랑 숫자를 남기고 꺼짐
[DefaultExecutionOrder(200)] public class MatdaeTest : MonoBehaviour
{
    static string dir; static Keyboard key; static Mouse mouse; static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-" + k); return i < 0 || i + 1 >= a.Length ? d : a[i + 1]; } static bool Has(string k) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-" + k) > 0; static float Num(string k, string d) => float.Parse(Arg(k, d), System.Globalization.CultureInfo.InvariantCulture);
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go() { dir = Arg("matdae", ""); if (dir == "") return; Directory.CreateDirectory(dir); Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; foreach (var d in InputSystem.devices.ToArray()) InputSystem.RemoveDevice(d); key = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>(); var g = new GameObject("시험"); DontDestroyOnLoad(g); g.AddComponent<MatdaeTest>(); }

    static readonly string[] Kinds = { "Ddak", "Paeng", "Ddak", "Hak", "Mini", "Jiu", "Alkka", "Morae", "Dalgo", "Gong", "Muk", "Kkeun", "Yoyo" };      // 놀이 고르기 순서대로
    int n, errors; readonly float[] slip = new float[2]; readonly Dictionary<string, float[]> frame = new Dictionary<string, float[]>(); string flow = ""; readonly Dictionary<string, Vector3> slow = new Dictionary<string, Vector3>();      // 단계마다 화면 수, 걸린 시간, 제일 오래 걸린 한 장
    // -film 3 [-from 초 -shots 장]: 게임 시간을 한 장에 1/60초로 묶고 세 장마다 찍음. 느려져도 움직임은 그대로 담김. 놀이가 시작하고 나서부터
    IEnumerator Film(int step, float from, int shots) { Duel d = null; while (!d || !(d.phase == "낚기" || from > 0 && d.phase != "")) { foreach (var x in FindObjectsByType<Duel>(FindObjectsSortMode.None)) if (x.phase != "") d = x; yield return null; } yield return new WaitForSeconds(from); Time.captureDeltaTime = 1 / 60f; for (int i = 0; i < shots * step; i++) { if (i % step == 0) Pic("필름" + d.phase); yield return new WaitForEndOfFrame(); yield return null; } Time.captureDeltaTime = 0; Application.Quit(); }
    void Note(string s) => Debug.Log("[맞대] " + s); void Pic(string s) => ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{n++:000}_{s.Replace(" ", "")}.png"));
    void Mouse_(Vector2 d, bool press, float wheel = 0) { var m = new MouseState { delta = d, scroll = new Vector2(0, wheel) }; if (press) m = m.WithButton(MouseButton.Left); InputSystem.QueueStateEvent(mouse, m); }
    IEnumerator Tap(Key k) { InputSystem.QueueStateEvent(key, new KeyboardState(k)); yield return null; yield return null; InputSystem.QueueStateEvent(key, new KeyboardState()); yield return null; }
    static float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f;
    // 손목이 꺾인 각도. 단계마다 평균이랑 제일 큰 것, 45도 넘은 시간
    readonly Dictionary<string, float[]> bent = new Dictionary<string, float[]>();
    void Wrist(string p, params Son[] hands) { foreach (var h in hands) if (h && h.Shown && p != "") { var k = p + (h.left ? " 왼손" : ""); if (!bent.TryGetValue(k, out var b)) bent[k] = b = new float[4]; float dt = Time.unscaledDeltaTime; b[0] += dt; b[1] += h.wrist * dt; b[2] = Mathf.Max(b[2], h.wrist); if (h.wrist > 45) b[3] += dt; } }
    string Wrists() { var s = "손목"; foreach (var b in bent) s += $" / {b.Key} {b.Value[1] / Mathf.Max(.01f, b.Value[0]):0}·{b.Value[2]:0}도 {b.Value[3]:0.0}초"; return s; }
    void Edge(Duel d) { Wrist(d.phase, d.son, d.left); var c = d.cam.GetComponent<Camera>(); if (!d.cam.enabled || d.phase == "") return; float o = 0; foreach (var k in d.cam.keep) { var v = c.WorldToViewportPoint((Vector3)k); o = Mathf.Max(o, v.z < 0 ? 1 : Mathf.Max(-v.x, v.x - 1, -v.y, v.y - 1)); } if (!frame.TryGetValue(d.phase, out var f)) frame[d.phase] = f = new float[3]; f[0] += Time.unscaledDeltaTime; if (o > .002f) f[1] += Time.unscaledDeltaTime; f[2] = Mathf.Max(f[2], o); }

    // 놀이 고르기 일곱 장을 다 눌러 보고, 길목마다 걸어서도 넘어가 봄
    IEnumerator Tour()
    {
        int bad = 0; string Scene() => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name; Vector3 Me() => FindAnyObjectByType<Walker>().transform.position;
        for (int i = (int)Num("from", "0"); i < Kinds.Length; i++)
        {
            yield return new WaitForSeconds(1); yield return Tap(Key.Tab); yield return new WaitForSeconds(.4f); for (int k = 0; k < i; k++) { Mouse_(Vector2.zero, false, -120); yield return null; Mouse_(Vector2.zero, false); yield return new WaitForSeconds(.2f); } if (i == 0) Pic("놀이 고르기"); yield return new WaitForSeconds(.2f); Mouse_(Vector2.zero, true); yield return null; yield return null; Mouse_(Vector2.zero, false); yield return new WaitForSeconds(5); var t = FindAnyObjectByType<Toucher>(); float d = 99; Thing near = null; foreach (var x in t.things) if (x && x.Far(Me()) < d) { d = x.Far(Me()); near = x; }
            bool ok = Scene() == FindAnyObjectByType<Menu>().items[i].scene && near && near.GetType().Name == Kinds[i]; if (!ok) bad++; Pic("도착" + i); Note($"{(ok ? "됨" : "안 됨")} 카드 {i} -> {Scene()}, 제일 가까운 것 {(near ? near.GetType().Name : "없음")} {d:0.00}m");
        }
        foreach (var go in new[] { "Super", "Mun", "Nol", "Mun", "Gyo", "Mun" })
        {
            Road r = null; foreach (var x in FindObjectsByType<Road>(FindObjectsSortMode.None)) if (x.scene == go) r = x; if (!r) { bad++; Note($"안 됨 {Scene()}에서 {go} 가는 길목 없음"); continue; } var w = FindAnyObjectByType<Walker>(); var cc = w.GetComponent<CharacterController>(); if (cc) cc.enabled = false; w.transform.position = new Vector3(r.transform.position.x, w.transform.position.y, r.transform.position.z); if (cc) cc.enabled = true; yield return new WaitForSeconds(.8f); string was = Scene(); Pic("길목" + go); yield return new WaitForSeconds(.2f); yield return Tap(Key.E); yield return new WaitForSeconds(6); bool ok = Scene() == go; if (!ok) bad++; Pic("넘어옴" + go); var y0 = Me().y; yield return new WaitForSeconds(.5f); Note($"{(ok ? "됨" : "안 됨")} {was}에서 {go} 걸어서 넘어감 -> {Scene()}, 바닥 {y0:0.00}, 걷기 {!FindAnyObjectByType<Walker>().busy}");
        }
        Note($"오가기 다 함. 안 된 것 {bad}, 오류 {errors}"); yield return new WaitForSeconds(.3f); Application.Quit();
    }

    IEnumerator Start()
    {
        Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception) { errors++; File.AppendAllText(Path.Combine(dir, "errors.txt"), m + "\n" + s + "\n"); } };
        if (Num("film", "0") > 0) StartCoroutine(Film((int)Num("film", "3"), Num("from", "0"), (int)Num("shots", "60"))); string which = Arg("which", "paeng"); float skill = Num("skill", ".6"), every = Num("every", "0"), t0 = Time.realtimeSinceStartup, sec = Num("sec", "90"); int want = (int)Num("games", "1"), games = 0; string only = Arg("only", "");
        if (which == "tour") { yield return Tour(); yield break; }
        // 놀이 고르기로 찾아감
        yield return new WaitForSeconds(1); yield return Tap(Key.Tab); yield return new WaitForSeconds(.5f); int step = which switch { "paeng" => 1, "hak" => 3, "mini" => 4, "jiu" => 5, "alkka" => 6, _ => System.Array.FindIndex(Kinds, k => k.ToLower() == which) }; Duel Find() => which switch { "paeng" => FindAnyObjectByType<Paeng>(), "hak" => FindAnyObjectByType<Hak>(), "mini" => FindAnyObjectByType<Mini>(), "jiu" => FindAnyObjectByType<Jiu>(), "alkka" => FindAnyObjectByType<Alkka>(), _ => System.Array.Find(FindObjectsByType<Noli>(FindObjectsSortMode.None), x => x.GetType().Name == Kinds[step]) }; for (int i = 0; i < step; i++) { Mouse_(Vector2.zero, false, -120); yield return null; Mouse_(Vector2.zero, false); yield return new WaitForSeconds(.2f); } Pic("놀이 고르기"); yield return new WaitForSeconds(.2f); Mouse_(Vector2.zero, true); yield return null; yield return null; Mouse_(Vector2.zero, false); for (float w = 0; w < 25 && !Find(); w += .2f) yield return new WaitForSecondsRealtime(.2f); yield return new WaitForSeconds(2.2f); Pic("도착");
        Duel d = Find(); if (!d) { Note("놀이 없음"); Application.Quit(); yield break; } yield return Tap(Key.E); if (Has("fast")) { Application.targetFrameRate = -1; Time.captureDeltaTime = 1 / 60f; } if (Num("hard", "-1") >= 0) Kkeun.hard = Num("hard", "0"); string was = ""; AlkkaRule.Shot plan = default; int lap = -1; float beat = 0; float inp = 0, shut = 0, shot = 0, err = 0, hold = 0; Vector2 miss = default; string last = ""; bool pressed = false;
        // -drag: 마우스를 오른쪽, 위, 왼쪽, 아래로 밀고 화면에서 손이 간 데를 적음
        if (Has("drag") && d is Kkeun kd) { while (d.phase != "기다림") yield return null; yield return new WaitForSeconds(.3f); foreach (var (name, by) in new[] { ("오른쪽", Vector2.right), ("위", Vector2.up), ("왼쪽", Vector2.left), ("아래", Vector2.down), ("위오른쪽", new Vector2(1, 1)) }) { Vector2 At() { var q = Camera.main.WorldToScreenPoint(kd.stage.TransformPoint(kd.s[0].g)); return new Vector2(q.x, q.y) * 1080 / Screen.height; } var from = At(); for (int i = 0; i < 12; i++) { Mouse_(by * 5, false); yield return null; } Mouse_(Vector2.zero, false); yield return null; yield return null; var go = At() - from; Note($"밀기 {name} {by.x * 60:0},{by.y * 60:0} -> 손 {go.x:0},{go.y:0}"); } }
        while (games < want && Time.realtimeSinceStartup - t0 < sec)
        {
            if (d.phase == "끝" && was == "끝" && inp > 1) { yield return Tap(Key.E); inp = 0; }
            string p = d.phase; if (p != was) { flow += $"{p}({inp:0.0}) "; was = p; inp = 0; shot = .5f; err = Bell() * Mathf.Lerp(.22f, .03f, skill); miss = new Vector2(Bell(), Bell()) * Mathf.Lerp(.035f, .006f, skill); hold = Rule.Full + .12f + Bell() * Mathf.Lerp(.25f, .05f, skill); pressed = false; if (p == "끝") { games++; Pic("끝"); Note($"끝난 판 {games}" + (d is Noli q9 ? $", 점수 {q9.score[0]}:{q9.score[1]}" : d is Paeng q0 ? $", 점수 {q0.score[0]}:{q0.score[1]}" : d is Hak q1 ? $", 장수 {q1.Got(0)}:{q1.Got(1)}, 친 횟수 {q1.rule.blows}" : d is Mini q2 ? $", 점수 {q2.score[0]}:{q2.score[1]}" : d is Jiu q3 ? $", 딴 것 {q3.Won(0)}:{q3.Won(1)}" : d is Alkka q4 && q4.rule != null ? $", 남은 알 {q4.rule.Left(0)}:{q4.rule.Left(1)}, 친 횟수 {q4.rule.shots}" : "") + $", 흐른 시간 {Time.realtimeSinceStartup - t0:0}초"); } }
            inp += Mathf.Min(.04f, Time.unscaledDeltaTime); Edge(d); if (p != "") { slow.TryGetValue(p, out var z0); float ud = Time.unscaledDeltaTime; slow[p] = new Vector3(z0.x + 1, z0.y + ud, Mathf.Max(z0.z, ud)); } if (Arg("bail", "-") == p && inp > 1.3f) break; if (d is Paeng h0 && p == "쏘기" && inp > .4f && inp < 1.8f) for (int i = 0; i < 2; i++) slip[i] = Mathf.Max(slip[i], h0.Slip(i)); if (every > 0 ? only == "" || p.Contains(only) : false) { shut += Time.unscaledDeltaTime; if (shut > every) { shut = 0; Pic(p); } } else if (every <= 0 && shot > 0 && inp > shot) { shot = 0; Pic(p); }
            var mv = Vector2.zero; bool press = false; float wheel = 0; if (d is Noli o)
            {
                if (o.last != last) { last = o.last; Note(last); } if (o is Kkeun kk) kk.s[0].late = Num("late", "0"); o.Brain(skill, inp, ref mv, ref press, ref wheel);
            }
            else if (d is Paeng a)
            {
                if (a.last != last) { last = a.last; Note(last); } if (p == "부품") { if (!pressed && Mathf.Repeat(inp, .8f) < .05f) wheel = Random.value < .5f ? 120 : -120; press = Mathf.Repeat(inp, .8f) > .55f && Mathf.Repeat(inp, .8f) < .65f; pressed = wheel != 0; } else if (p == "겨누기") { mv = new Vector2(Mathf.Sin(inp * 4), Mathf.Cos(inp * 3)) * 6; press = inp > 1 && Mathf.Repeat(inp, .4f) < .1f; } else if (p == "쏘기") { press = inp > .9f; if (inp > 1.86f + err) mv = new Vector2(miss.x * 400, -Mathf.Lerp(25, 70, skill)) * Time.deltaTime * 60; } else if (p == "사이") press = inp > .6f && Mathf.Repeat(inp, .4f) < .1f;
                else if (p == "싸움" && Has("cheat") && inp > 2.2f && a.kicks < 3) { yield return Tap(Key.R); }
            }
            else if (d is Hak h && h.rule != null)
            {
                if (h.last != last) { last = h.last; Note(p + " " + last); } if (p == "0겨누기") { if (inp < .05f) { beat = Bell() * Mathf.Lerp(.4f, .05f, skill); hold = Mathf.Clamp(1.0f - Mathf.Abs(Bell()) * Mathf.Lerp(.5f, .08f, skill), .2f, 1); pressed = false; if (Random.value < .25f) wheel = 120; } var to = h.rule.Best(h.way) + miss - h.aim; if (!h.held) { mv = Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / .0004f * .25f, 30); press = inp > 1.1f && to.magnitude < .006f; } else { press = true; if (h.draw >= hold - .01f) pressed = true; mv = pressed ? new Vector2(beat, 1) * 2600 * Time.unscaledDeltaTime : new Vector2(0, -3); } if (Has("cheat") && h.sneaks < 3 && inp > .8f) { press = false; mv = Vector2.zero; if (inp > 3 || h.sneaks == 1) { yield return Tap(Key.R); } } }
            }
            else if (d is Mini c)
            {
                if (c.last != last) { last = c.last; Note(last); } if (p == "부품") { if (Has("cheat") && c.away && c.sneaks < 1) { yield return Tap(Key.R); } if (!pressed && Mathf.Repeat(inp, .8f) < .05f) wheel = Random.value < .5f ? 120 : -120; bool wait = Has("cheat") && c.sneaks < 1; press = !wait && Mathf.Repeat(inp, .8f) > .55f && Mathf.Repeat(inp, .8f) < .65f; pressed = wheel != 0; } else if (p == "사이") press = inp > .6f && Mathf.Repeat(inp, .4f) < .1f; else if (p == "준비") { if (inp < .1f || c.clock < -8) beat = Bell() * Mathf.Lerp(.16f, .035f, skill) + (Has("foul") && Random.value < .4f ? -.3f : .02f); press = inp > 1 && !(c.clock > -3 && c.clock >= beat); if (c.clock > -3 && c.clock >= beat - .07f) mv = new Vector2(Mathf.Lerp(8, 32, skill), miss.y * 200) * Time.unscaledDeltaTime * 60; }
                else if (p == "달리기" && c.rule != null) { var m = c.rule.car[0]; if (m.lap != lap) { lap = m.lap; beat = Random.value < Mathf.Lerp(.5f, .02f, skill) || Has("lazy") ? -9 : Bell() * Mathf.Lerp(.16f, .035f, skill); } var to = c.spot - c.palm; mv = Vector2.ClampMagnitude(new Vector2(-to.x, -to.y) / .0004f * .15f, 30); press = beat > -8 && !m.off && m.done < 0 && !m.passed && m.press < 0 && c.rule.ToGo(0) <= beat; } if (p != "달리기") lap = -1;
            }
            else if (d is Jiu j)
            {
                if (j.last != last) { last = j.last; Note(last); } if (p == "고르기") { if (!pressed && inp > .5f) { pressed = true; wheel = Random.value < .5f ? 120 : -120; } press = inp > 1.4f && Mathf.Repeat(inp, .4f) < .1f; } else if (p == "0겨누기" && j.rule != null) { var foe = new Vector2(j.rule.put[1].p.x, j.rule.put[1].p.z); var from = new Vector2(j.rule.put[0].p.x, j.rule.put[0].p.z); if (inp < .05f) { hold = Bell() * Mathf.Lerp(5, 1, skill); miss = new Vector2(Bell() * Mathf.Lerp(.35f, .05f, skill), Bell() * Mathf.Lerp(.025f, .006f, skill)); pressed = false; if (Random.value < .2f) wheel = 120; } float need = JiuRule.Need(j.rule.put[0].kind, j.way, (foe - from).magnitude + .008f + miss.y + (j.way == 1 ? .12f : 0));
                    if (!j.held) { float da = Mathf.DeltaAngle(j.yaw, Mathf.Atan2(foe.y - from.y, foe.x - from.x) * Mathf.Rad2Deg + hold); mv = new Vector2(Mathf.Clamp(-da * 10, -30, 30), inp < .6f ? 1.5f : 0); press = inp > 1.4f && Mathf.Abs(da) < .15f; } else { press = true; if (j.draw >= need - .01f) pressed = true; mv = pressed ? new Vector2(miss.x, 1) * 2600 * Time.unscaledDeltaTime : new Vector2(0, -3); } if (Has("cheat") && j.sneaks < 3 && inp > .8f) { press = false; mv = Vector2.zero; if (inp > 3 || j.sneaks == 1) yield return Tap(Key.R); } }
            }
            else if (d is Alkka k)
            {
                if (k.last != last) { last = k.last; Note(last); } if (p == "모양") { if (!pressed && inp > 1) { pressed = true; wheel = 120; } press = inp > 1.8f && Mathf.Repeat(inp, .4f) < .1f; } else if (p == "0겨누기" && k.rule != null) { if (inp < .3f) { lap = -1; } else if (lap != k.rule.shots) { lap = k.rule.shots; plan.score = -99; foreach (var s in k.rule.Ideas(0)) { var q = s; q.score = k.rule.Score(q, 0); if (q.score > plan.score) plan = q; } plan = AlkkaRule.Miss(plan, Bell() * Mathf.Lerp(4.5f, 1, skill), Bell() * .1f); } else { if (!k.down) { var to = k.rule.all[plan.id].p - k.cursor; mv = Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / .0004f * .3f, 40); press = inp > .9f && to.magnitude < .003f && k.sel == plan.id; hold = 0; pressed = false; } else if (!k.held) { hold += Time.deltaTime; float da = Mathf.DeltaAngle(k.yaw, Mathf.Atan2(plan.dir.y, plan.dir.x) * Mathf.Rad2Deg); mv = new Vector2(Mathf.Clamp(-da * 10, -30, 30), hold < .4f ? 1.5f : 0); press = hold > 1.2f && Mathf.Abs(da) < .12f; miss = new Vector2(Bell() * Mathf.Lerp(.35f, .05f, skill), 0); } else { press = true; if (k.draw >= plan.power - .01f) pressed = true; mv = pressed ? new Vector2(miss.x, 1) * 2600 * Time.unscaledDeltaTime : new Vector2(0, -3); } if (Has("cheat") && k.sneaks < 3 && inp > .8f) { press = false; mv = Vector2.zero; if (inp > 3 || k.sneaks == 1) yield return Tap(Key.R); } } }
            }
            Mouse_(mv, press, wheel); yield return null;
        }
        Note("흐름 " + flow); foreach (var f in slow) Note($"빠르기 {f.Key}: 초당 {f.Value.x / f.Value.y:0}장, 제일 느린 한 장 {f.Value.z * 1000:0}ms"); Note(Wrists()); if (d is Paeng) Note($"손이 틀에서 떨어진 것 나 {slip[0] * 100:0.0}cm, 덕배 {slip[1] * 100:0.0}cm"); foreach (var f in frame) Note($"화면 {f.Key}: {f.Value[0]:0.0}초 가운데 밖에 {f.Value[1]:0.00}초, 제일 많이 나간 것 {f.Value[2] * 100:0}%"); if (d is Paeng z) Note($"부딪힌 것 {z.bumps}, 제일 센 것 {z.biggest:0.00}, 찬 것 {z.kicks}, 청룡 {z.yongs}"); Mouse_(Vector2.zero, false); yield return Tap(Key.Escape); yield return new WaitForSeconds(1.6f); Pic("그만둠"); foreach (var y in FindObjectsByType<Sasin>(FindObjectsSortMode.None)) Note("그만둔 뒤 남은 상상 " + System.Array.FindAll(y.transform.parent.GetComponentsInChildren<Renderer>(), r => r.enabled && (r == y.yong.body || r == y.ho.body || r.name == "먹구름" || r.name == "빛기둥" || r.name == "줄기" || r.name == "고리")).Length); Note($"다 함. 판 {games}, 오류 {errors}, 화면 수 {Time.frameCount / Time.realtimeSinceStartup:0}, 그만둔 뒤 걷기 {!FindAnyObjectByType<Walker>().busy}, 시간 {Time.timeScale}"); yield return new WaitForSeconds(.5f); Application.Quit();
    }
}
#endif
