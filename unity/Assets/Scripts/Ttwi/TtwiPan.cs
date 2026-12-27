#if TTWI
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// 뛰기만 해 보는 판(./shot.sh ttwi -). 놀이터 장면을 열고 주인공이랑 배경만 남김
// 시험: -ttwi <폴더> [-only 이름] 이면 정해 둔 대로 뛰면서 초당 30장 찍음
public class TtwiPan : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Go() => SceneManager.sceneLoaded += Clear;
    static void Clear(Scene sc, LoadSceneMode _)
    {
        Boot.Clean = true; var boy = GameObject.Find("boy"); var cam = Camera.main; string[] keep = { "골목", "튕긴 빛", "비침", "먼지" };
        foreach (var g in sc.GetRootGameObjects()) { if (g == boy || g == cam.gameObject || keep.Contains(g.name) || g.GetComponent<Light>() || g.GetComponent<UnityEngine.Rendering.Volume>()) continue; g.SetActive(false); Destroy(g); }
        var w = boy.GetComponent<Walker>(); var step = w.steps.Length > 0 ? w.steps[0] : null; foreach (var m in boy.GetComponents<MonoBehaviour>()) { m.enabled = false; Destroy(m); }
        foreach (var m in cam.GetComponents<MonoBehaviour>()) if (m is DdakCam) { m.enabled = false; Destroy(m); }
        boy.transform.SetPositionAndRotation(new Vector3(0, .02f, 4.2f), Quaternion.Euler(0, 180, 0)); var t = boy.AddComponent<Ttwigi>(); t.cam = cam.transform; t.step = step; var f = cam.GetComponent<FollowCam>(); f.enabled = true; f.target = boy.transform; f.aim = new Vector3(0, .85f, 0); f.yaw = 180; f.pitch = 14; f.dist = 3.9f;
        var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-ttwi"); if (i < 0) new GameObject("안내").AddComponent<TtwiPan>(); if (i > 0) { int o = System.Array.IndexOf(a, "-only"); f.enabled = false; new GameObject("시험").AddComponent<TtwiPan>().StartCoroutine(Film(a[i + 1], o > 0 ? a[o + 1] : "", t, cam)); }
    }

    // (이름, 초, 그 순간 누르고 있는 것). 화면은 늘 옆이나 비스듬히 뒤에서 따라감. x가 화면 오른쪽
    // 켜고 잠깐만 뜨는 안내
    GUIStyle st; void OnGUI()
    {
        float a = Mathf.Clamp01(9 - Time.timeSinceLevelLoad); if (a <= 0 || Boot.Test) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = Screen.height / 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerCenter }; var r = new Rect(0, 0, Screen.width, Screen.height * .95f); const string w = "WASD 뛰기     Shift 전력 질주     Space 점프     Ctrl 걷기     마우스 둘러보기     Esc 멈춤";
        st.normal.textColor = new Color(.1f, .07f, .05f, a); GUI.Label(new Rect(2, 2, r.width, r.height), w, st); st.normal.textColor = new Color(1, 1, 1, a); GUI.Label(r, w, st);
    }

    static readonly (string n, float sec, float yaw, System.Func<float, (Vector2, bool, bool, bool)> f)[] All =
    {
        ("run", 2.6f, 0, t => (t > .4f && t < 1.7f ? Vector2.right : Vector2.zero, false, false, false)),
        ("dash", 2.8f, 0, t => (t > .3f && t < 1.9f ? Vector2.right : Vector2.zero, true, false, false)),
        ("walk", 2.4f, 0, t => (t > .3f && t < 1.9f ? Vector2.right : Vector2.zero, false, true, false)),
        ("turn", 2.8f, 0, t => (t < .2f ? Vector2.zero : t < 1.1f ? Vector2.right : t < 2.0f ? Vector2.left : Vector2.zero, false, false, false)),
        ("jump", 1.8f, 0, t => (Vector2.zero, false, false, t > .3f && t < .7f)),
        ("runjump", 2.6f, 0, t => (t > .2f && t < 2.0f ? Vector2.right : Vector2.zero, false, false, t > .9f && t < 1.2f)),
        ("circle", 3.4f, 40, t => (t < .2f || t > 2.9f ? Vector2.zero : new Vector2(Mathf.Cos(t * 2.6f), Mathf.Sin(t * 2.6f)), false, false, false)),
        ("idle", 5.5f, 150, t => (Vector2.zero, false, false, false)),
        ("view", 6f, 0, t => (t < .3f ? Vector2.zero : t < 1.6f ? Vector2.up : t < 2.8f ? new Vector2(1, .3f) : t < 3.6f ? Vector2.down : t < 4.8f ? new Vector2(-1, .4f) : Vector2.zero, t > .8f && t < 2.4f, false, t > 1.2f && t < 1.5f || t > 3.9f && t < 4.05f)),
        ("keys", 2.2f, 0, null),
        ("front", 2.4f, 90, t => (t > .3f && t < 1.7f ? Vector2.right : Vector2.zero, false, false, false)),
    };
    static IEnumerator Film(string dir, string only, Ttwigi t, Camera cam)
    {
        Time.captureFramerate = 60; Directory.CreateDirectory(dir); cam.fieldOfView = 30; float t0 = 0; Vector3 at = default; var pick = new GameObject("화면").transform; t.cam = pick; pick.rotation = Quaternion.Euler(0, 180, 0); int frame = 0; string log = ""; var kb = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>(); kb.MakeCurrent(); Transform B(string n) => t.GetComponentsInChildren<Transform>().First(x => x.name == n); var fl = B("FootL"); var fr = B("FootR");
        foreach (var q in All)
        {
            if (only != "" && !only.Split(',').Contains(q.n)) continue; var cc = t.GetComponent<CharacterController>(); cc.enabled = false; t.transform.SetPositionAndRotation(new Vector3(q.n is "circle" or "jump" ? 0 : 2.6f, .02f, 5.2f), Quaternion.Euler(0, q.n == "jump" ? 120 : 270, 0)); cc.enabled = true; t.vel = Vector3.zero; float c = 0; if (q.f != null) t.bot = () => q.f(c); else { t.bot = null; UnityEngine.InputSystem.InputSystem.QueueStateEvent(kb, new UnityEngine.InputSystem.LowLevel.KeyboardState()); } at = t.transform.position; for (int k = 0; k < 40; k++) yield return null; frame = 0; var fc = cam.GetComponent<FollowCam>(); fc.enabled = q.n == "view"; t.cam = fc.enabled ? cam.transform : pick; if (fc.enabled) { cam.fieldOfView = 40; fc.yaw = 180; fc.Jump(); } else cam.fieldOfView = 30;
            while (c < q.sec)
            {
                if (q.f == null) { var ks = new UnityEngine.InputSystem.LowLevel.KeyboardState(); if (c > .2f && c < 1.7f) ks.Set(UnityEngine.InputSystem.Key.D, true); if (c > .5f && c < 1.4f) ks.Set(UnityEngine.InputSystem.Key.LeftShift, true); if (c > .9f && c < 1.1f) ks.Set(UnityEngine.InputSystem.Key.Space, true); UnityEngine.InputSystem.InputSystem.QueueStateEvent(kb, ks); }
                at = Vector3.Lerp(at, t.transform.position, .16f); var look = new Vector3(at.x, .68f + at.y * .5f, at.z); if (!fc.enabled) cam.transform.position = look + Quaternion.Euler(6, 180 + q.yaw, 0) * Vector3.back * 3.6f; if (!fc.enabled) cam.transform.LookAt(look); yield return new WaitForEndOfFrame();
                if (frame % 2 == 0) { var s = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes($"{dir}/{q.n}_{frame / 2:000}.jpg", s.EncodeToJPG(88)); Destroy(s); } log += $"{q.n} {c:0.000} x{t.transform.position.x:0.000} y{t.transform.position.y:0.000} v{t.vel.magnitude:0.00} g{(t.ground ? 1 : 0)} L {fl.position.x:0.000} {fl.position.y:0.000} R {fr.position.x:0.000} {fr.position.y:0.000}\n"; frame++; c += 1 / 60f; yield return null;
            }
        }
        File.WriteAllText(dir + "/log.txt", log); Application.Quit();
    }
}
#endif
