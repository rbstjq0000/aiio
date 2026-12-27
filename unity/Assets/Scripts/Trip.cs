using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 슈퍼 앞, 문방구 앞, 교실을 오감. 화면이 어두워졌다가 밝아지고, 어디에 도착할지는 at에 적어 둠
public class Trip : MonoBehaviour
{
    public static string at = ""; static Trip one; Image dark; TextMeshProUGUI word; public static bool Busy { get; private set; }

    public static void To(string scene, string spot, string name, TMP_FontAsset font)
    {
        if (Busy) return; Busy = true; if (!one) { one = new GameObject("오가는 길").AddComponent<Trip>(); DontDestroyOnLoad(one.gameObject); one.Make(); } at = spot; one.word.font = font; one.word.text = name; one.StartCoroutine(one.Go(scene));
    }

    // 장면은 그대로 두고 잠깐 깜깜하게. 벌서러 나갈 때처럼 자리가 훌쩍 바뀔 때
    public static IEnumerator Dark(bool on, float s = .25f) { if (Busy) yield break; if (!one) { one = new GameObject("오가는 길").AddComponent<Trip>(); DontDestroyOnLoad(one.gameObject); one.Make(); } one.word.text = ""; for (float t = 0; t < s; t += Real.Dt) { one.Set(on ? t / s : 1 - t / s); yield return null; } one.Set(on ? 1 : 0); }

    void Make()
    {
        var c = gameObject.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 50; var s = gameObject.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1;
        dark = new GameObject("어둠").AddComponent<Image>(); dark.transform.SetParent(transform, false); dark.color = new Color32(30, 20, 22, 0); dark.raycastTarget = false; var r = dark.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
        word = new GameObject("글").AddComponent<TextMeshProUGUI>(); word.transform.SetParent(transform, false); word.fontSize = 64; word.alignment = TextAlignmentOptions.Center; word.color = new Color32(255, 247, 226, 0); word.rectTransform.sizeDelta = new Vector2(1200, 120); word.raycastTarget = false;
    }
    void Set(float a) { var c = dark.color; c.a = a; dark.color = c; c = word.color; c.a = Mathf.Clamp01(a * 2 - 1); word.color = c; }

    IEnumerator Go(string scene)
    {
        Time.timeScale = 1; float v = AudioListener.volume; for (float t = 0; t < .35f; t += Real.Dt) { Set(t / .35f); AudioListener.volume = v * (1 - t / .35f); yield return null; } Set(1); yield return SceneManager.LoadSceneAsync(scene); for (int i = 0; i < 6; i++) yield return null; yield return new RealWait(.35f); Busy = false; for (float t = 0; t < .5f; t += Real.Dt) { Set(1 - t / .5f); AudioListener.volume = v * t / .5f; yield return null; } Set(0); AudioListener.volume = v;
    }
}
