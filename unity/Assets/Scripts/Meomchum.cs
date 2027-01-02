using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Esc를 누르면 뜨는 멈춤 창. 저장, 불러오기, 설정이 다 여기 있음. 마우스를 붙잡고 놓는 것도 여기서만 함
// 놀이가 Esc를 기다리는 중이면(그만하기) 그쪽이 먼저고, 이 창은 안 뜸. 설정에 든 것은 Seoljeong, 저장 칸은 Jeojang
[DefaultExecutionOrder(200)]
public class Meomchum : MonoBehaviour
{
    public static bool maus;      // 첫 화면이랑 놀이 고르기에서는 마우스를 안 붙잡음
    static Meomchum one; public static bool On => one && (one.open || one.gajung); public static void Show(string page = "") { if (one) { one.gin = page; one.Open(true); } }
    static readonly Color Ink = new Color32(51, 34, 31, 255), Soft = new Color32(134, 92, 70, 255), Fill = new Color32(226, 116, 58, 255), Line = new Color32(214, 190, 160, 255), Red = new Color32(217, 64, 42, 255);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go()
    {
        if (!FindAnyObjectByType<FollowCam>(FindObjectsInactive.Include)) return; one = new GameObject("멈춤").AddComponent<Meomchum>(); DontDestroyOnLoad(one.gameObject); Seoljeong.Jjagi(); if (one.Build()) one.can.enabled = false; one.ask = Boot.Test && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-panel") > 0;
    }
    public static void Lock(bool on) { if (Boot.Test) return; Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on; }      // 시험으로 켠 창은 마우스를 안 붙잡음

    // 한 줄. 막대, 고르기, 단추, 저장 칸
    DogamPan dogam; class Jul { public RectTransform r, bar, fill, knob, left, right; public Image back; public TextMeshProUGUI val; public Seoljeong.Kan kan; public System.Action press; public bool but; public int kan_ = -1; public TextMeshProUGUI sub; }
    readonly List<Jul> jul = new List<Jul>(); readonly List<Texture2D> pics = new List<Texture2D>(); string page = "", gin = "", tab = "화면"; int sure = -1;      // gin 바로 연 쪽(첫 화면에서 설정만 열 때). sure 한 번 더 누르면 되는 칸
    Canvas can; CanvasGroup g; RectTransform pan, body; Image dark; Talk talk; bool open, ask, fresh, gajung; float show, pace = 1, wait; int at, drag = -1; byte[] jjik;

    void OnApplicationFocus(bool on) { if (on && !open && !gajung && !Pocket.Open) Lock(true); }      // 다른 창 갔다 오면 다시 붙잡음

    // ── 그리기 ──
    RectTransform Box(Transform p, Sprite q, Vector2 size, Vector2 at, Color? c = null) { var i = new GameObject("칸").AddComponent<Image>(); i.transform.SetParent(p, false); i.sprite = q; if (q && q.border != Vector4.zero) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; } if (c != null) i.color = c.Value; i.raycastTarget = false; i.rectTransform.sizeDelta = size; i.rectTransform.anchoredPosition = at; return i.rectTransform; }
    TextMeshProUGUI Word(Transform p, string t, float size, Color c, Vector2 at, TextAlignmentOptions al = TextAlignmentOptions.Center, float w = 700) { var q = new GameObject("글").AddComponent<TextMeshProUGUI>(); q.transform.SetParent(p, false); q.font = font; q.fontSize = size; q.color = c; q.text = t; q.raycastTarget = false; q.textWrappingMode = TextWrappingModes.NoWrap; q.alignment = al; q.rectTransform.sizeDelta = new Vector2(w, size * 1.6f); q.rectTransform.anchoredPosition = at; return q; }
    static TMP_FontAsset font; static Sprite bubble, key;
    bool Build()      // 켤 때 미리. 얼음땡처럼 화면 글이 없는 데서도 떠야 해서
    {
        if (can) return true; talk = FindAnyObjectByType<Talk>(FindObjectsInactive.Include); if (!talk) return false; font = talk.font; bubble = talk.bubble; key = talk.key; can = gameObject.AddComponent<Canvas>(); can.renderMode = RenderMode.ScreenSpaceOverlay; can.sortingOrder = 60; var s = gameObject.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; g = gameObject.AddComponent<CanvasGroup>(); g.alpha = 0;
        var d = Box(transform, null, Vector2.zero, Vector2.zero); d.anchorMin = Vector2.zero; d.anchorMax = Vector2.one; d.offsetMin = d.offsetMax = Vector2.zero; dark = d.GetComponent<Image>(); return true;
    }
    // 여럿이 하는 동네에서는 창을 열어도 시간이 안 섬. 한 사람이 멈추면 다 멈춤
    bool gati; static bool Dongne_
    {
        get
        {
#if EOL
            return Iyagi.dong;
#else
            return false;
#endif
        }
    }
    static bool Iya => Iyagi.one && Iyagi.one.Haneun;
    void Page(string p)
    {
        page = p; sure = -1; drag = -1; at = 0; jul.Clear(); dogam = null; if (pan) Destroy(pan.gameObject); foreach (var t in pics) Destroy(t); pics.Clear(); dark.color = new Color32(30, 20, 22, 150);
        if (p == "") MainPage(); else if (p == "설정") SetPage(); else if (p == "도감") { pan = Box(transform, null, Vector2.zero, Vector2.zero, Color.clear); dogam = pan.gameObject.AddComponent<DogamPan>(); dogam.Yeolgi(font, Dwiro); } else KanPage(p == "저장");
        for (int i = 0; i < jul.Count; i++) Geuri(jul[i], i == at, 1);
    }
    void Panel(float w, float h, string title) { pan = Box(transform, bubble, new Vector2(w, h), Vector2.zero); Word(pan, title, 46, Ink, new Vector2(0, h / 2 - 66)); }
    Jul Button(string s, Vector2 at, Vector2 size, System.Action a, float font = 34) { var r = Box(pan, key, size, at); Word(r, s, font, Ink, new Vector2(0, 5), TextAlignmentOptions.Center, size.x); var j = new Jul { r = r, press = a, but = true }; jul.Add(j); return j; }

    void MainPage()
    {
        var l = new List<(string, System.Action)> { ("계속하기", () => Open(false)) }; if (Iya) { l.Add(("저장", () => Page("저장"))); l.Add(("불러오기", () => Page("불러오기"))); } if (Iyagi.one && Iyagi.one.KkumiDoe) l.Add(("꾸미기", () => { Open(false); Iyagi.one.StartCoroutine(Iyagi.one.KkumiAn()); })); if (Iyagi.one) l.Add(("도감", () => Page("도감"))); l.Add(("설정", () => Page("설정"))); if (Iyagi.one && !Iyagi.one.Pyoji) l.Add(("첫 화면", () => Sure("첫 화면", () => StartCoroutine(Ganda(-1))))); l.Add(("게임 끄기", Application.Quit));
        var gy = Sibeom.Pyo(Sibeom.jigeum); float h = 170 + l.Count * 92 + (gy != null ? 130 : 0); Panel(620, h, Dongne_ ? "메뉴" : "잠깐 멈춤"); float y = h / 2 - 158;
        if (gy != null) { var t = Word(pan, gy[0] + "\n" + System.Text.RegularExpressions.Regex.Replace(gy[1], @"(\S+!)$", "<color=#D9402A>$1</color>"), 32, Ink, new Vector2(0, y - 12), TextAlignmentOptions.Center, 580); t.rectTransform.sizeDelta = new Vector2(580, 110); y -= 130; }      // 놀이 하다 멈추면 하는 법 두 줄을 다시 보여 줌
        foreach (var (s, a) in l) { Button(s, new Vector2(0, y), new Vector2(400, 78), a); y -= 92; }
    }
    // 첫 화면으로 가기 전에 한 번 더 물음
    void Sure(string what, System.Action a) { int i = at; if (sure == i) { a(); return; } sure = i; var w = jul[i].r.GetComponentInChildren<TextMeshProUGUI>(); w.text = "한 번 더 누르면 " + what; w.fontSize = 27; w.color = Red; }

    void SetPage()
    {
        const float W = 1240, H = 860; Panel(W, H, "설정"); float x = -W / 2 + 150; for (int i = 0; i < Seoljeong.Tabs.Length; i++) { var t = Seoljeong.Tabs[i]; var j = Button(t, new Vector2(x, 210 - i * 96), new Vector2(190, 78), () => { tab = t; Page("설정"); at = System.Array.IndexOf(Seoljeong.Tabs, t); }); if (t == tab) j.r.GetComponent<Image>().color = new Color(1, .86f, .62f); }
        Box(pan, null, new Vector2(3, H - 230), new Vector2(x + 128, -10), Line); float y = 210; const float C = 120;
        foreach (var k in Seoljeong.All)
        {
            if (k.tab != tab) continue; var r = Box(pan, null, new Vector2(900, 76), new Vector2(C, y), new Color(.55f, .30f, .12f, 0)); var j = new Jul { r = r, kan = k, back = r.GetComponent<Image>() }; jul.Add(j); Word(r, k.name, 32, Ink, new Vector2(-265, 0), TextAlignmentOptions.Left, 330);
            if (k.opts == null) { j.bar = Box(r, null, new Vector2(360, 10), new Vector2(120, 0), Line); j.fill = Box(j.bar, null, new Vector2(0, 10), Vector2.zero, Fill); j.fill.anchorMin = j.fill.anchorMax = j.fill.pivot = new Vector2(0, .5f); j.knob = Box(j.bar, key, new Vector2(34, 44), Vector2.zero); j.val = Word(r, "", 28, Soft, new Vector2(375, 0), TextAlignmentOptions.Center, 120); }
            else { j.left = Box(r, key, new Vector2(52, 56), new Vector2(-50, 0)); Word(j.left, "<", 30, Ink, new Vector2(0, 4)); j.right = Box(r, key, new Vector2(52, 56), new Vector2(395, 0)); Word(j.right, ">", 30, Ink, new Vector2(0, 4)); j.val = Word(r, "", 31, Ink, new Vector2(172, 0), TextAlignmentOptions.Center, 380); }
            y -= 82;
        }
        if (tab == "조작") { y -= 6; Box(pan, null, new Vector2(860, 3), new Vector2(C, y + 40), Line); for (int i = 0; i < Seoljeong.Geulsoe.Length; i++) { var q = Seoljeong.Geulsoe[i].Split('|'); float cx = C + (i % 2 == 0 ? -215 : 225), cy = y - i / 2 * 54; Word(pan, q[0], 25, Fill, new Vector2(cx - 95, cy), TextAlignmentOptions.Left, 230); Word(pan, q[1], 25, Ink, new Vector2(cx + 100, cy), TextAlignmentOptions.Left, 270); } }
        if (tab == "글") { var b = Box(pan, bubble, new Vector2(620, 120), new Vector2(C, y - 60)); mal_ = Word(b, "", 36, Ink, Vector2.zero, TextAlignmentOptions.Center, 600); malT = 0; } else mal_ = null;
        Button("처음대로", new Vector2(C - 170, -H / 2 + 70), new Vector2(280, 74), () => Seoljeong.Cheoeum(tab), 30); Button("뒤로", new Vector2(C + 170, -H / 2 + 70), new Vector2(280, 74), Dwiro, 30); at = Seoljeong.Tabs.Length;
    }
    TextMeshProUGUI mal_; float malT; const string Bogi = "야, 떡볶이 먹고 가자.";      // 글씨 크기랑 말 빠르기를 고르는 자리에서 바로 보여 줌

    void KanPage(bool sseugi)
    {
        const float W = 1240, H = 900; Panel(W, H, sseugi ? "저장" : "불러오기"); float y = H / 2 - 168; int from = sseugi ? 1 : 0;
        for (int i = from; i < Jeojang.Kan; i++)
        {
            int n = i; var h = Iyagi.JeoKan(i); var r = Box(pan, null, new Vector2(1100, 100), new Vector2(0, y), new Color(.55f, .30f, .12f, .05f)); var j = new Jul { r = r, back = r.GetComponent<Image>(), kan_ = i }; jul.Add(j); Word(r, i == 0 ? "저절로" : i.ToString(), i == 0 ? 25 : 36, Soft, new Vector2(-490, 0), TextAlignmentOptions.Center, 110);
            var f = Box(r, null, new Vector2(150, 84), new Vector2(-350, 0), new Color32(222, 204, 176, (byte)(i == 0 ? 0 : 255))); var pic = h != null && i > 0 ? Jeojang.Sajin(i) : null; if (pic) { pics.Add(pic); var ri = new GameObject("사진").AddComponent<RawImage>(); ri.transform.SetParent(f, false); ri.texture = pic; ri.raycastTarget = false; ri.rectTransform.sizeDelta = new Vector2(144, 81); }
            if (h == null) Word(r, "빈 칸", 30, Soft, new Vector2(60, 0), TextAlignmentOptions.Left, 620); else { Word(r, h.nal + (h.got != "" ? "   " + h.got : ""), 32, Ink, new Vector2(60, 19), TextAlignmentOptions.Left, 620); j.sub = Word(r, (h.ttae != "" ? h.ttae + "에 저장   " : "") + Purse.Write(h.don), 24, Soft, new Vector2(60, -23), TextAlignmentOptions.Left, 620); }
            j.press = () => Kan_(j, n, h, sseugi); y -= 108;
        }
        Button("뒤로", new Vector2(0, -H / 2 + 66), new Vector2(280, 74), Dwiro, 30);
    }
    void Kan_(Jul j, int i, Jeojang.Han h, bool sseugi)
    {
        if (!sseugi && h == null) return; bool mut = sseugi ? h != null : Iya; if (mut && sure != i) { if (sure >= 0) foreach (var q in jul) if (q.kan_ == sure && q.sub) q.sub.color = Soft; sure = i; if (j.sub) { j.sub.text = sseugi ? "한 번 더 누르면 여기에 덮어씀" : "한 번 더 누르면 여기부터 다시"; j.sub.color = Red; } return; }
        if (!sseugi) { StartCoroutine(Ganda(i)); return; } bool ok = Iyagi.Jeogeo(i, jjik); int was = at; Page("저장"); at = was; foreach (var q in jul) if (q.kan_ == i && q.sub) { q.sub.text = ok ? "저장했다." : "저장을 못 했다."; q.sub.color = Fill; }
    }
    void Dwiro() { if (gin != "") Open(false); else Page(""); }

    // 까맣게 덮고 이야기를 새로 켬
    IEnumerator Ganda(int i)
    {
        gajung = true; Close(); if (pan) Destroy(pan.gameObject); jul.Clear(); show = 1; dark.color = Color.black; yield return null; yield return Iyagi.Bulleo(i); yield return new WaitForSecondsRealtime(.15f); gajung = false; Lock(true);
    }

    // ── 열고 닫기 ──
    void Open(bool on)
    {
        if (gajung || on == open || on && !Build()) return; if (on) { jjik = Iya && !Boot.Test || Iya && ask ? Jeojang.Jjik() : null; Page(gin); pace = Time.timeScale; gati = Dongne_; if (!gati) Time.timeScale = 0; Pad.mute = true; open = fresh = true; if (!gati) { Real.Stop(true); AudioListener.pause = true; } Lock(false); } else { Close(); Lock(true); }
    }
    void Close() { if (!open) return; open = false; fresh = true; gin = ""; if (!Boot.Test) PlayerPrefs.Save(); if (gati) return; Time.timeScale = pace; Real.Stop(false); AudioListener.pause = false; }

    void LateUpdate()
    {
        var k = Keyboard.current; var m = Mouse.current; float dt = Time.unscaledDeltaTime; if (ask && (wait += dt) > 9 && !gajung) { ask = false; StartCoroutine(Siheom()); }
        if (gajung) { Pad.mute = true; can.enabled = true; g.alpha = 1; return; }
        if (!open && Pad.mute && !fresh) Pad.mute = false; if (can) { show = Mathf.MoveTowards(show, open ? 1 : 0, dt * 8); g.alpha = show; can.enabled = show > 0; }
        bool esc = k != null && k.escapeKey.wasPressedThisFrame; if (!open) { fresh = false; if (maus) { if (Cursor.lockState != CursorLockMode.None && !Boot.Test) Lock(false); } else if (!Pocket.Open) { if (!Boot.Test && Application.isFocused && Cursor.lockState != CursorLockMode.Locked) Lock(true); if (m != null && m.leftButton.wasPressedThisFrame && Application.isFocused) Lock(true); } if (esc && !Pad.Asked && !Trip.Busy && !(Iyagi.one && Iyagi.one.Pyoji)) { gin = ""; Open(true); } return; }
        if (fresh) { fresh = false; return; } if (esc) { if (page != "" && gin == "") Page(""); else Open(false); return; }
        if (dogam) { dogam.Dol(k, m, dt); return; }
        // 마우스로 누르고 끌거나, W S로 고르고 A D로 바꿈
        if (k != null && jul.Count > 0)
        {
            if (k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) at = (at + jul.Count - 1) % jul.Count; if (k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) at = (at + 1) % jul.Count; at = Mathf.Clamp(at, 0, jul.Count - 1); var j = jul[at]; bool R = k.dKey.isPressed || k.rightArrowKey.isPressed, L = k.aKey.isPressed || k.leftArrowKey.isPressed;
            if (j.kan != null) { if (j.kan.opts == null) { if (R != L) j.kan.U = Mathf.Clamp01(j.kan.U + (R ? 1 : -1) * dt * .5f); } else if (k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame) j.kan.Step(1); else if (k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame) j.kan.Step(-1); }
            if (k.enterKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame) { if (j.press != null) j.press(); else if (j.kan?.opts != null) j.kan.Step(1); if (!open) return; }
        }
        if (m != null && open)
        {
            var p = m.position.ReadValue(); bool In(RectTransform r) => r && RectTransformUtility.RectangleContainsScreenPoint(r, p, null); if (m.delta.ReadValue().sqrMagnitude > .5f && drag < 0) for (int i = 0; i < jul.Count; i++) if (In(jul[i].r)) at = i;
            if (m.leftButton.wasPressedThisFrame) for (int i = 0; i < jul.Count; i++) { var j = jul[i]; if (!In(j.r)) continue; at = i; if (j.press != null) { j.press(); return; } if (j.kan.opts == null) drag = i; else j.kan.Step(In(j.left) ? -1 : 1); break; }
            if (!m.leftButton.isPressed) drag = -1; if (drag >= 0 && drag < jul.Count && jul[drag].bar && RectTransformUtility.ScreenPointToLocalPointInRectangle(jul[drag].bar, p, null, out var l)) jul[drag].kan.U = Mathf.Clamp01(l.x / jul[drag].bar.rect.width + .5f);
        }
        for (int i = 0; i < jul.Count; i++) Geuri(jul[i], i == at, 1 - Mathf.Exp(-18 * dt));
        if (mal_) { malT += dt; float sec = Iyagi.Read(Bogi); mal_.fontSize = 36 * Seoljeong.geul; mal_.text = Seoljeong.nungi || malT % (sec + .6f) < sec ? Bogi : ""; }
    }
    void Geuri(Jul j, bool on, float u)
    {
        if (j.but) { j.r.localScale = Vector3.one * Mathf.Lerp(j.r.localScale.x, on ? 1.07f : 1, u); return; } if (j.back) j.back.color = new Color(.55f, .30f, .12f, on ? .15f : j.kan_ >= 0 ? .05f : 0);
        if (j.kan == null) return; j.val.text = j.kan.Text; if (j.bar) { float w = 360, q = j.kan.U; j.fill.sizeDelta = new Vector2(w * q, 10); j.knob.anchoredPosition = new Vector2((q - .5f) * w, 0); }
    }
    // 시험: -panel 파일. 쪽마다 한 장씩 찍고, 저장했다가 불러와 봄
    IEnumerator Siheom()
    {
        var a = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(a, "-panel"); var f = ai + 1 < a.Length ? a[ai + 1].Replace(".png", "") : "panel"; IEnumerator Pic(string n) { yield return new WaitForSecondsRealtime(.5f); ScreenCapture.CaptureScreenshot(f + n + ".png"); yield return new WaitForSecondsRealtime(.3f); }
        ask = true; wait = -999; gin = ""; Open(true); ask = false; yield return Pic("0"); foreach (var t in Seoljeong.Tabs) { tab = t; Page("설정"); yield return Pic("1" + t); }
        if (Iyagi.one) { Page("도감"); var dg = dogam; foreach (var n in dg.Siheom()) yield return Pic(n);
#if DEVELOPMENT_BUILD || MAKCHA_TEST
            yield return dg.Nulleo(); yield return null; yield return null; Iyagi.Note($"도감 덮음 {!dogam}, 쪽 '{page}'"); if (dogam) Page("");
#endif
        } if (Iya) { int won = Purse.Won; var lab = Iyagi.one.label; Page("저장"); jul[1].press(); if (sure >= 0) jul[1].press(); yield return Pic("2저장"); Purse.Money(777); Page("불러오기"); at = 2; jul[2].press(); yield return Pic("3불러오기"); jul[2].press(); while (gajung) yield return null; yield return new WaitForSecondsRealtime(6); Iyagi.Note($"불러옴 {lab} {won}원 → {Iyagi.one.file} {Iyagi.one.label} {Iyagi.one.scene} {Purse.Won}원"); yield return Pic("4다음"); } else Open(false);
    }
}
