using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Esc를 누르면 뜨는 멈춤 창. 둘러보는 속도, 손 속도, 소리를 여기서 맞춤. 마우스를 붙잡고 놓는 것도 여기서만 함
// 놀이가 Esc를 기다리는 중이면(그만하기) 그쪽이 먼저고, 이 창은 안 뜸
[DefaultExecutionOrder(200)]
public class Meomchum : MonoBehaviour
{
    static Meomchum one; public static bool On => one && one.open; public static void Show() { if (one) one.Open(true); }
    static readonly Color Ink = new Color32(51, 34, 31, 255), Soft = new Color32(134, 92, 70, 255), Fill = new Color32(226, 116, 58, 255);
    static readonly string[] Name = { "둘러보기", "손", "소리" }, Save = { "둘러보기속도", "손속도", "소리크기" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go()
    {
        if (!FindAnyObjectByType<FollowCam>(FindObjectsInactive.Include)) return; one = new GameObject("멈춤").AddComponent<Meomchum>(); DontDestroyOnLoad(one.gameObject); if (Boot.Test) { one.ask = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-panel") > 0; return; }
        for (int i = 0; i < 3; i++) Put(i, PlayerPrefs.GetFloat(Save[i], 1));
    }
    static float Get(int i) => i == 0 ? Pad.look : i == 1 ? Pad.hand : AudioListener.volume;
    static void Put(int i, float v) { if (i == 0) Pad.look = Mathf.Clamp(v, .2f, 3); else if (i == 1) Pad.hand = Mathf.Clamp(v, .2f, 3); else AudioListener.volume = Mathf.Clamp01(v); }
    static float To(int i) => i == 2 ? Get(i) : Mathf.InverseLerp(Mathf.Log(.2f), Mathf.Log(3), Mathf.Log(Get(i)));      // 칸에서의 자리. 반으로 줄이는 거랑 두 배로 늘리는 게 같은 거리
    static void From(int i, float u) => Put(i, i == 2 ? u : Mathf.Exp(Mathf.Lerp(Mathf.Log(.2f), Mathf.Log(3), u)));

    public static void Lock(bool on) { if (Boot.Test) return; Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on; }      // 시험으로 켠 창은 마우스를 안 붙잡음

    RectTransform beop; TextMeshProUGUI beopT;      // 놀이 하다 멈추면 하는 법 두 줄을 위에 다시 보여 줌
    Canvas can; CanvasGroup g; bool open, ask, fresh; float show, pace = 1, wait; int at; int drag = -1; RectTransform[] row, bar, fill, knob, but; TextMeshProUGUI[] num;

    void OnApplicationFocus(bool on) { if (on && !open) Lock(true); }      // 다른 창 갔다 오면 다시 붙잡음

    void Build()
    {
        var talk = FindAnyObjectByType<Talk>(FindObjectsInactive.Include); if (!talk) return; can = gameObject.AddComponent<Canvas>(); can.renderMode = RenderMode.ScreenSpaceOverlay; can.sortingOrder = 40; var s = gameObject.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; g = gameObject.AddComponent<CanvasGroup>(); g.alpha = 0;
        RectTransform Box(Transform p, Sprite q, Vector2 size, Vector2 at, Color? c = null) { var i = new GameObject("칸").AddComponent<Image>(); i.transform.SetParent(p, false); i.sprite = q; if (q && q.border != Vector4.zero) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; } if (c != null) i.color = c.Value; i.raycastTarget = false; i.rectTransform.sizeDelta = size; i.rectTransform.anchoredPosition = at; return i.rectTransform; }
        TextMeshProUGUI Word(Transform p, string t, float size, Color c, Vector2 at, TextAlignmentOptions al = TextAlignmentOptions.Center, float w = 700) { var q = new GameObject("글").AddComponent<TextMeshProUGUI>(); q.transform.SetParent(p, false); q.font = talk.font; q.fontSize = size; q.color = c; q.text = t; q.raycastTarget = false; q.textWrappingMode = TextWrappingModes.NoWrap; q.alignment = al; q.rectTransform.sizeDelta = new Vector2(w, size * 1.6f); q.rectTransform.anchoredPosition = at; return q; }
        var d = Box(transform, null, Vector2.zero, Vector2.zero, new Color32(30, 20, 22, 150)); d.anchorMin = Vector2.zero; d.anchorMax = Vector2.one; d.offsetMin = d.offsetMax = Vector2.zero; var pa = Box(transform, talk.bubble, new Vector2(860, 640), Vector2.zero); Word(pa, "잠깐 멈춤", 50, Ink, new Vector2(0, 238)); beop = Box(transform, talk.bubble, new Vector2(860, 138), new Vector2(0, 412)); beopT = Word(beop, "", 38, Ink, Vector2.zero, TextAlignmentOptions.Center, 820); beopT.rectTransform.sizeDelta = new Vector2(820, 130); row = new RectTransform[3]; bar = new RectTransform[3]; fill = new RectTransform[3]; knob = new RectTransform[3]; num = new TextMeshProUGUI[3];
        for (int i = 0; i < 3; i++) { float y = 138 - i * 84; row[i] = Box(pa, null, new Vector2(760, 76), new Vector2(0, y), new Color(.55f, .30f, .12f, 0)); Word(pa, Name[i] + (i < 2 ? " 속도" : " 크기"), 32, Ink, new Vector2(-225, y), TextAlignmentOptions.Left, 280); bar[i] = Box(pa, null, new Vector2(360, 10), new Vector2(90, y), new Color32(214, 190, 160, 255)); fill[i] = Box(bar[i], null, new Vector2(0, 10), Vector2.zero, Fill); fill[i].anchorMin = fill[i].anchorMax = fill[i].pivot = new Vector2(0, .5f); knob[i] = Box(bar[i], talk.key, new Vector2(34, 44), Vector2.zero); num[i] = Word(pa, "", 28, Soft, new Vector2(330, y), TextAlignmentOptions.Center, 120); }
        Word(pa, "휠 누르고 움직이면 놀다가도 둘러보기", 26, Soft, new Vector2(0, -108)); but = new RectTransform[2]; for (int i = 0; i < 2; i++) { but[i] = Box(pa, talk.key, new Vector2(300, 84), new Vector2(i == 0 ? -170 : 170, -216)); Word(but[i], i == 0 ? "계속하기" : "게임 끄기", 34, Ink, new Vector2(0, 5)); }
    }

    void Open(bool on)
    {
        if (on && !can) Build(); if (!can || on == open) return; open = on; fresh = true; at = 3; drag = -1; if (on && beop) { var gy = Sibeom.Pyo(Sibeom.jigeum); beop.gameObject.SetActive(gy != null); if (gy != null) beopT.text = gy[0] + "\n" + System.Text.RegularExpressions.Regex.Replace(gy[1], @"(\S+!)$", "<color=#D9402A>$1</color>"); } if (on) { pace = Time.timeScale; Time.timeScale = 0; Pad.mute = true; } else { Time.timeScale = pace; PlayerPrefs.Save(); } Real.Stop(on); AudioListener.pause = on; Lock(!on);
    }

    void LateUpdate()
    {
        var k = Keyboard.current; var m = Mouse.current; float dt = Time.unscaledDeltaTime; if (ask && (wait += dt) > 9) { if (!open) Open(true); var a = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(a, "-panel"); if (wait > 10.2f && ai + 1 < a.Length) { ScreenCapture.CaptureScreenshot(a[ai + 1]); ask = false; } }
        if (!open && Pad.mute && !fresh) Pad.mute = false; if (can) { show = Mathf.MoveTowards(show, open ? 1 : 0, dt * 8); g.alpha = show; can.enabled = show > 0; }
        bool esc = k != null && k.escapeKey.wasPressedThisFrame; if (!open) { fresh = false; if (!Boot.Test && Application.isFocused && Cursor.lockState != CursorLockMode.Locked) Lock(true); if (m != null && m.leftButton.wasPressedThisFrame && Application.isFocused) Lock(true); if (esc && !Pad.Asked && !Trip.Busy) Open(true); return; }
        if (fresh) { fresh = false; return; } if (esc) { Open(false); return; }
        // 마우스로 끌거나, W S로 고르고 A D로 바꿈
        if (k != null) { if (k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) at = Mathf.Max(0, at - 1); if (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) at = Mathf.Min(4, at + 1); float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0); if (at < 3) From(at, Mathf.Clamp01(To(at) + x * dt * .5f)); else if (x != 0) at = x > 0 ? 4 : 3; if (k.enterKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame) Press(at); }
        if (m != null && open)
        {
            var p = m.position.ReadValue(); bool In(RectTransform r) => RectTransformUtility.RectangleContainsScreenPoint(r, p, null); if (m.delta.ReadValue().sqrMagnitude > .5f && drag < 0) { for (int i = 0; i < 3; i++) if (In(row[i])) at = i; for (int i = 0; i < 2; i++) if (In(but[i])) at = 3 + i; }
            if (m.leftButton.wasPressedThisFrame) { for (int i = 0; i < 3; i++) if (In(row[i])) drag = i; for (int i = 0; i < 2; i++) if (In(but[i])) Press(3 + i); } if (!m.leftButton.isPressed) drag = -1; if (drag >= 0 && RectTransformUtility.ScreenPointToLocalPointInRectangle(bar[drag], p, null, out var l)) From(drag, Mathf.Clamp01(l.x / bar[drag].rect.width + .5f));
        }
        for (int i = 0; i < 3; i++) { float u = To(i), w = bar[i].rect.width; fill[i].sizeDelta = new Vector2(w * u, 10); knob[i].anchoredPosition = new Vector2((u - .5f) * w, 0); num[i].text = i == 2 ? Mathf.RoundToInt(Get(i) * 100).ToString() : Get(i).ToString("0.0"); row[i].GetComponent<Image>().color = new Color(.55f, .30f, .12f, at == i ? .12f : 0); if (!Boot.Test) PlayerPrefs.SetFloat(Save[i], Get(i)); }
        for (int i = 0; i < 2; i++) but[i].localScale = Vector3.one * Mathf.Lerp(but[i].localScale.x, at == 3 + i ? 1.08f : 1, 1 - Mathf.Exp(-18 * dt));
    }
    void Press(int i) { if (i == 3) Open(false); else if (i == 4) Application.Quit(); }
}
