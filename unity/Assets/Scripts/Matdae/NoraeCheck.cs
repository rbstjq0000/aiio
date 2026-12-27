#if DEVELOPMENT_BUILD || MAKCHA_TEST
using UnityEngine;

// 시험용. -norae를 붙이면 지금 도는 긴 소리(노래, 장소 소리)가 바뀔 때마다 적음. 크기는 소리마다 따로 잰 것. 소리가 꺼져 있으면 0만 나와서 아주 작게 켬
public class NoraeCheck : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Begin() { if (Boot.Test && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-norae") >= 0) { AudioListener.volume = Boot.Low; var said = new System.Collections.Generic.HashSet<string>(); Sfx.heard = (g, n, c) => { if (said.Add(g + n)) Debug.Log($"[소리] {g} {n} → {c}"); }; DontDestroyOnLoad(new GameObject("노래 보기").AddComponent<NoraeCheck>().gameObject); } }
    readonly float[] ear = new float[1024]; string was = "-"; float t, hold; readonly System.Collections.Generic.Dictionary<string, (double s, int n)> big = new System.Collections.Generic.Dictionary<string, (double, int)>();
    void Say_(string s) => Debug.Log($"[노래] {Time.realtimeSinceStartup:0.0}초 {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} {s}");
    void Update()
    {
        t += Real.Dt; hold += Real.Dt; if (t < .1f) return; t = 0; var on = new System.Collections.Generic.List<string>();
        foreach (var a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) if (a.isPlaying && a.clip && a.clip.length > 15 && a.volume > .02f) { on.Add(a.clip.name); a.GetOutputData(ear, 0); big.TryGetValue(a.clip.name, out var b); foreach (var e in ear) { double v = e / Boot.Low; b.s += v * v; } b.n += ear.Length; big[a.clip.name] = b; }
        on.Sort(); var s = string.Join(", ", on); if (s == was) return; Tell(); was = s; hold = 0; big.Clear();
    }
    void Tell() { if (was != "-" && hold > .4f) Say_($"{hold:0.0}초 동안 " + (was == "" ? "조용함" : was) + " / 크기" + string.Concat(System.Linq.Enumerable.Select(big, b => $" {b.Key} {System.Math.Sqrt(b.Value.s / System.Math.Max(1, b.Value.n)):0.000}"))); }
    void OnApplicationQuit() => Tell();
}
#endif
