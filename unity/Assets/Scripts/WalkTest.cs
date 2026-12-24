#if DEVELOPMENT_BUILD
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// 시험용 빌드에만 들어감. Makcha.exe -walktest 폴더 로 켜면 글쇠를 대신 눌러 걸어 다니며 사진이랑 숫자를 남기고 꺼짐
public class WalkTest : MonoBehaviour
{
    static string dir; static Keyboard key; static Mouse mouse;
    Transform boy, footL, footR; Walker w; FolkAnim f; Vector3 pl, pr; float slide, slideT, blink; int shuts;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go()
    {
        var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-walktest"); if (i < 0) return;
        dir = a[i + 1]; Directory.CreateDirectory(dir); Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        // 진짜 마우스랑 키보드가 끼어들면 숫자가 흔들려서 떼어 내고 가짜를 붙임
        foreach (var d in InputSystem.devices.ToArray()) InputSystem.RemoveDevice(d);
        key = InputSystem.AddDevice<Keyboard>(); mouse = InputSystem.AddDevice<Mouse>();
        new GameObject("시험").AddComponent<WalkTest>();
    }

    IEnumerator Start()
    {
        w = FindAnyObjectByType<Walker>(); f = w.anim; boy = w.transform; f.Step += () => steps++;
        foreach (var t in boy.GetComponentsInChildren<Transform>()) { if (t.name == "FootL") footL = t; if (t.name == "FootR") footR = t; }
        yield return new WaitForSeconds(2);
        yield return Do("가만히", 1.2f);
        yield return Do("왼쪽으로 걷기", 1.0f, Key.A);
        yield return Do("앞으로 걷기", 1.1f, Key.S);
        yield return Do("오른쪽으로 투스텝", 1.0f, Key.D, Key.LeftShift);
        Time.captureFramerate = 25; yield return Do("왼쪽 투스텝 찍기", 2.4f, Key.A, Key.LeftShift); Time.captureFramerate = 0;
        yield return Do("오른쪽으로 투스텝", 2.4f, Key.D, Key.LeftShift);
        yield return Do("가게 벽으로 뛰기", 3.0f, Key.W, Key.LeftShift);
        yield return Do("왼쪽으로 걸어 할머니한테", 1.6f, Key.A);
        yield return Do("도로로 나가기", 2.6f, Key.S, Key.LeftShift);
        yield return Do("마우스로 돌려 보기", 1.0f);
        Climb();
        Debug.Log("[시험] 끝. 눈 감은 횟수 " + shuts + ", 제일 큰 소리 " + loud.ToString("0.00") + ", 울리는 것 " + string.Join(" ", System.Array.ConvertAll(FindObjectsByType<AudioSource>(FindObjectsSortMode.None), x => x.name + (x.isPlaying ? "(남)" : "(쉼)"))) + ", 평균 화면 수 " + (Time.frameCount / Time.time).ToString("0")); Application.Quit();
    }

    // 부딪히는 물건마다 네 쪽에서 1초씩 밀어 보고 위로 올라서는지 봄
    void Climb()
    {
        w.enabled = false; var cc = boy.GetComponent<CharacterController>(); int tried = 0; string bad = ""; float worst = 0;
        foreach (var c in FindObjectsByType<Collider>(FindObjectsSortMode.None))
        {
            if (c is CharacterController || c.bounds.max.y < .17f || c.bounds.min.y > 1) continue;
            foreach (var dir in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
            {
                var b = c.bounds; var from = b.center - Vector3.Scale(dir, b.extents + Vector3.one * .45f); from.y = .05f; if (Mathf.Abs(from.x) > 11 || from.z < -.2f || from.z > 14) continue;
                cc.enabled = false; boy.position = from; cc.enabled = true; if (Physics.CheckSphere(from + Vector3.up * .5f, .15f, ~(1 << 2))) continue;
                tried++; float top = 0; for (int i = 0; i < 50; i++) { cc.Move(dir * .058f + Vector3.down * .02f); top = Mathf.Max(top, boy.position.y); }
                worst = Mathf.Max(worst, top); if (top > .08f) bad += $" {c.name}({b.max.y:0.00}m)";
            }
        }
        Debug.Log($"[시험] 올라서기: {tried}번 밀어 봄, 제일 높이 올라간 것 {worst:0.00}m, 올라선 물건:{(bad == "" ? " 없음" : bad)}");
    }

    int steps, film;

    IEnumerator Do(string name, float sec, params Key[] keys)
    {
        InputSystem.QueueStateEvent(key, new KeyboardState(keys));
        yield return new WaitForSeconds(.35f);
        var p = boy.position; float t0 = Time.time, far = 0; steps = 0; slide = slideT = 0; bool shot = false; var cam = w.cam.position;
        while (Time.time - t0 < sec)
        {
            if (name.StartsWith("마우스")) InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(4, -1) });
            if (!shot && Time.time - t0 > sec * .55f) { shot = true; ScreenCapture.CaptureScreenshot(Path.Combine(dir, (n++) + ".png")); }
            if (name.EndsWith("찍기")) ScreenCapture.CaptureScreenshot(Path.Combine(dir, "f" + (film++).ToString("00") + ".png"));
            far = Mathf.Max(far, Vector3.Distance(w.cam.position, boy.position)); yield return null;
        }
        var d = boy.position - p; Debug.Log($"[시험] {name}: 간 거리 {new Vector2(d.x, d.z).magnitude:0.00}m, 빠르기 {new Vector2(d.x, d.z).magnitude / (Time.time - t0):0.00}, 걸음 {steps}, 디딘 발 미끄러짐 {(slideT > 0 ? slide / slideT : 0):0.00}m/s, 자리 ({-boy.position.x:0.00}, {-boy.position.z:0.00}, {boy.position.y:0.00}), 카메라 움직임 {Vector3.Distance(cam, w.cam.position):0.00}");
        InputSystem.QueueStateEvent(key, new KeyboardState()); yield return new WaitForSeconds(.25f);
    }

    int n; bool was; float loud; readonly float[] ear = new float[1024];

    void LateUpdate() { StartCoroutine(After()); }

    // 자세를 다 잡은 뒤에 디딘 발이 얼마나 밀리는지 잼
    IEnumerator After()
    {
        yield return new WaitForEndOfFrame(); if (!footL) yield break;
        AudioListener.GetOutputData(ear, 0); foreach (var e in ear) loud = Mathf.Max(loud, Mathf.Abs(e));
        var l = footL.position; var r = footR.position; if (f.speed > .5f && Time.deltaTime > 0) { float c = Mathf.Repeat(f.phase / (2 * Mathf.PI), 1); for (int i = 0; i < 2; i++) { float q = Mathf.Repeat(c + .5f * i, 1); if (f.speed < 2 ? q < .1f || q > .28f : q < .028f || q > .083f) continue; var d = i == 0 ? l - pl : r - pr; d.y = 0; slide += d.magnitude; slideT += Time.deltaTime; } }
        pl = l; pr = r; var b = new MaterialPropertyBlock(); f.GetComponentInChildren<SkinnedMeshRenderer>().GetPropertyBlock(b); bool now = b.GetFloat("_Blink") > .5f; if (now && !was) shuts++; was = now;
    }
}
#endif
