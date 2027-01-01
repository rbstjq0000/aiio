using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 주머니 화면. 청바지 주머니 한 장에 가진 것들이 붙어 있음. 고르면 주인공이 그걸 손에 들어 보이고, 갖고 놀기(먹기, 쓰기)를 누르면 진짜로 꺼냄
// 걷기만 멈추고 뒤는 그대로 돌아감. 마우스로도, W A S D로도 고름. 띄우고 끄는 건 Pocket이 함. 그림은 blender/labels26.py, 물건 그림은 도감 것(DogamMul)
public class PocketPan : MonoBehaviour
{
    public static PocketPan one; public static readonly string[] Jjok = { "장난감", "먹을 것", "입는 것" }; static int tab_; static readonly int[] jari = new int[3];
    const int Yeol = 5; const float Kan = 138; readonly List<int> l = new List<int>(); readonly List<RectTransform> kan = new List<RectTransform>(), pyo = new List<RectTransform>(); readonly List<RenderTexture> rt = new List<RenderTexture>(); RectTransform pan, body, dan; Image danI, dan2; public bool deul; bool Dd => Pocket.deulgi != null && Got >= 0 && GongPan.Doe(Got) && Got is not (8 or 33); TextMeshProUGUI ireum, danG, bin; Material st; TMP_FontAsset font; Sprite key; Toucher t; bool anja, up; int tab, at; float show, pop, nul; DogamPan.Dongeul won; static Vector3 mWas;
    static readonly Color Hin = new Color32(255, 248, 232, 255), Meok_ = new Color32(51, 34, 31, 255);

    // 어느 쪽에 드나. 0 장난감 1 먹을 것 2 입는 것
    public static int Gal(int k) => k > 28 && k < 33 ? 2 : k < 6 || k == 7 || k > 13 && k < 20 || k is 44 or 45 ? 1 : 0;
    public static string Hal(int k) => Gal(k) == 1 ? "먹기" : Gal(k) == 2 ? "입어 보기" : k == 9 ? Purse.ring ? "빼기" : "끼기" : k > 22 && k < 27 ? "꺼내 보기" : "갖고 놀기";
    public int Got => l.Count > 0 ? l[at] : -1;

    public static PocketPan Yeolgi(Toucher t, bool anja)
    {
        var o = new GameObject("주머니 화면"); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 13; var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; var p = one = o.AddComponent<PocketPan>(); p.t = t; p.anja = anja; p.font = t.talk.font; p.key = t.talk.key; p.Jja(); return p;
    }
    Image Im(string n, Sprite q, Transform u, Vector2 at_, Vector2 size, Color c) { var i = new GameObject(n).AddComponent<Image>(); i.transform.SetParent(u, false); i.sprite = q; if (q && q.border != Vector4.zero) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; } i.color = c; i.raycastTarget = false; i.rectTransform.sizeDelta = size; i.rectTransform.anchoredPosition = at_; return i; }
    RawImage Geu(string n, Texture x, Transform u, Vector2 at_, Vector2 size, float rot = 0) { var i = new GameObject(n).AddComponent<RawImage>(); i.transform.SetParent(u, false); i.texture = x; i.raycastTarget = false; i.rectTransform.sizeDelta = size; i.rectTransform.anchoredPosition = at_; i.rectTransform.localRotation = Quaternion.Euler(0, 0, rot); return i; }
    TextMeshProUGUI Wd(string s, float size, Color c, Transform u, Vector2 at_, float w = 600) { var q = new GameObject("글").AddComponent<TextMeshProUGUI>(); q.transform.SetParent(u, false); q.font = font; q.fontSize = size; q.color = c; q.text = s; q.raycastTarget = false; q.textWrappingMode = TextWrappingModes.NoWrap; q.alignment = TextAlignmentOptions.Center; q.rectTransform.sizeDelta = new Vector2(w, size * 1.6f); q.rectTransform.anchoredPosition = at_; return q; }
    void Jja()
    {
        st = new Material(Resources.Load<Shader>("Dogam/Seutikeo")); st.SetFloat("_Te", .020f); pan = new GameObject("주머니", typeof(RectTransform)).GetComponent<RectTransform>(); pan.SetParent(transform, false); pan.anchorMin = pan.anchorMax = new Vector2(1, .5f); pan.localRotation = Quaternion.Euler(0, 0, -1.2f); var cg = gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0;
        Geu("청바지", Geurim.Get("Dogam/주머니"), pan, Vector2.zero, new Vector2(820, 980)); body = new GameObject("속", typeof(RectTransform)).GetComponent<RectTransform>(); body.SetParent(pan, false); var tp = Geurim.Get("Dogam/천표");
        if (!anja) for (int i = 0; i < 3; i++) { var g = Geu("이름표", tp, pan, new Vector2(-236 + i * 236, 442), new Vector2(214, 76), (i - 1) * -1.1f); Wd(Jjok[i], 34, Meok_, g.transform, new Vector2(0, 1), 214); pyo.Add(g.rectTransform); }
        ireum = Wd("", 44, Hin, pan, new Vector2(0, -312)); danI = Im("단추", key, pan, new Vector2(0, -384), new Vector2(320, 80), Color.white); dan = danI.rectTransform; danG = Wd("", 34, Meok_, dan, new Vector2(0, 5), 320); dan2 = Im("단추", key, pan, new Vector2(168, -384), new Vector2(300, 80), Color.white); Wd("손에 들기", 34, Meok_, dan2.transform, new Vector2(0, 5), 300); Wd("R", 26, Hin, dan2.transform, new Vector2(0, -56), 80); bin = Wd("", 36, Hin, pan, new Vector2(0, 40)); won = new GameObject("동그라미").AddComponent<DogamPan.Dongeul>(); won.transform.SetParent(pan, false); won.raycastTarget = false; won.color = new Color(1, .84f, .36f, .95f); won.transform.localScale = Vector3.one * .80f;
        int s = anja ? 1 : tab_; if (!anja && Iss(s) == 0) for (int i = 0; i < 3; i++) if (Iss(i) > 0) { s = i; break; } Pyeo(s); Update_(0);
    }
    int Iss(int g) { int n = 0; for (int k = 0; k < Purse.Kinds; k++) if (Purse.Have(k) > 0 && Gal(k) == g && (!anja || Meok.Sit_(k))) n++; return n; }
    static Vector2 Jari(int i) => new Vector2((i % Yeol - (Yeol - 1) * .5f) * Kan, 292 - i / Yeol * (Kan - 2));
    void Pyeo(int g)
    {
        tab = g; if (!anja) tab_ = g; foreach (Transform c in body) Destroy(c.gameObject); kan.Clear(); foreach (var r in rt) { r.Release(); Destroy(r); } rt.Clear(); l.Clear(); for (int k = 0; k < Purse.Kinds; k++) if (Purse.Have(k) > 0 && Gal(k) == g && (!anja || Meok.Sit_(k))) l.Add(k);
        for (int i = 0; i < l.Count; i++)
        {
            int k = l[i]; var r = new GameObject(Purse.Names[k], typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(body, false); r.anchoredPosition = Jari(i); r.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * 12.9f + 1) * 4); kan.Add(r); var x = new RenderTexture(192, 192, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; rt.Add(x); var m = DogamMul.Of(Purse.Names[k]); m.Jjik(x, m.yaw0, m.pit0, true); Geu("그림", x, r, Vector2.zero, new Vector2(126, 126)).material = st;
            int n = k == 11 && Purse.kong > 0 ? Purse.kong : Purse.Have(k); if (n > 1) { var w = Wd("x" + n, 26, Hin, r, new Vector2(40, -46), 90); w.fontMaterial.EnableKeyword("OUTLINE_ON"); w.outlineWidth = .28f; w.outlineColor = new Color32(30, 40, 70, 255); w.transform.rotation = pan.rotation; }
        }
        bin.text = l.Count == 0 ? "없음" : ""; at = Mathf.Clamp(jari[g], 0, Mathf.Max(0, l.Count - 1)); Goreum(); for (int i = 0; i < pyo.Count; i++) pyo[i].GetComponent<RawImage>().color = i == g ? Color.white : new Color(.62f, .64f, .72f, 1);
    }
    void Goreum() { jari[tab] = at; pop = 0; bool ok = l.Count > 0; ireum.text = ok ? Purse.Names[l[at]] : ""; dan.gameObject.SetActive(ok); if (!ok) dan2.gameObject.SetActive(false); won.gameObject.SetActive(ok); if (!ok) return; danG.text = Hal(l[at]); dan2.gameObject.SetActive(Dd); dan.anchoredPosition = new Vector2(Dd ? -168 : 0, -384); dan.sizeDelta = new Vector2(Dd ? 300 : 320, 80); won.rectTransform.anchoredPosition = Jari(at); won.Dasi(l[at]); }

    // 매 장. 꺼내기로 했으면 그 번호, 그만두면 -2, 아직이면 -1
    public int Haru(float dt)
    {
        int o = -1, was = at, g = tab; var mv = Pad.Move; if (mv.magnitude < .4f) up = false; else if (!up) { up = true; if (Mathf.Abs(mv.x) > Mathf.Abs(mv.y)) at += mv.x > 0 ? 1 : -1; else if (mv.y > 0) { if (at >= Yeol) at -= Yeol; } else if (at / Yeol < (l.Count - 1) / Yeol) at += Yeol; at = Mathf.Clamp(at, 0, Mathf.Max(0, l.Count - 1)); }
        var k = Pad.Kb; if (!anja && k != null) { if (k.tabKey.wasPressedThisFrame) g = (g + 1) % 3; if (k.qKey.wasPressedThisFrame) g = (g + 2) % 3; } if (!anja && Pad.Gm is { } p_) { if (p_.rightShoulder.wasPressedThisFrame) g = (g + 1) % 3; if (p_.leftShoulder.wasPressedThisFrame) g = (g + 2) % 3; }
        int hot = -1, gh = -1; bool hd = false; if (Pad.Ms is { } m)
        {
            var p = m.position.ReadValue(); bool In(RectTransform r, Vector2 half) => r && r.gameObject.activeSelf && RectTransformUtility.ScreenPointToLocalPointInRectangle(r, p, null, out var q) && Mathf.Abs(q.x) < half.x && Mathf.Abs(q.y) < half.y; for (int i = 0; i < kan.Count; i++) if (In(kan[i], Vector2.one * 64)) hot = i; for (int i = 0; i < pyo.Count; i++) if (In(pyo[i], new Vector2(104, 34))) gh = i; hd = In(dan, new Vector2(160, 40));
            if (m.leftButton.wasPressedThisFrame) { if (gh >= 0) g = gh; else if (hd) o = Got; else if (Dd && In(dan2.rectTransform, new Vector2(150, 40))) { o = Got; deul = true; } else if (hot >= 0) { if (hot == at && nul > 0) o = Got; at = hot; nul = .38f; } }
        }
        nul -= dt; if (Pad.Use || Pad.Tap) o = Got; if (Dd && (k != null && k.rKey.wasPressedThisFrame || Pad.Gm is { } p2 && p2.buttonWest.wasPressedThisFrame)) { o = Got; deul = true; } if (Pad.Bag || Pad.Back) o = -2; if (g != tab) { Sfx.Play(t.ear, "rustle", .3f, 1.2f); Pyeo(g); } else if (at != was) { Sfx.Play(t.ear, "tok", .22f, 1.5f); Goreum(); } hot_ = hot; hd_ = hd; Update_(dt); return o;
    }
    int hot_ = -1; bool hd_;
    void Update_(float dt)
    {
        show = Mathf.MoveTowards(show, 1, dt * 5.5f); float e = 1 - (1 - show) * (1 - show); pan.anchoredPosition = new Vector2(-450 + (1 - e) * 240, -6 - 40 * (1 - e)); GetComponent<CanvasGroup>().alpha = e; pop = Mathf.MoveTowards(pop, 1, dt * 5); float u = 1 - Mathf.Exp(-16 * dt), pp = .10f * Mathf.Sin(pop * Mathf.PI); for (int i = 0; i < kan.Count; i++) kan[i].localScale = Vector3.one * (Mathf.Lerp(kan[i].localScale.x, i == at ? 1.12f : i == hot_ ? 1.06f : 1, u) + (i == at ? pp * .2f : 0)); dan.localScale = Vector3.one * Mathf.Lerp(dan.localScale.x, hd_ ? 1.05f : 1, u); danI.color = hd_ ? new Color(1, .92f, .70f) : Color.white;
    }
#if MAKCHA_TEST
    Vector2 Hwa(RectTransform r) => RectTransformUtility.WorldToScreenPoint(null, r.position); public Vector2 Pyo_(int i) => Hwa(pyo[i]); public Vector2 Kan_(int k) => l.Contains(k) ? Hwa(kan[l.IndexOf(k)]) : Vector2.zero; public Vector2 Dan_ => Hwa(dan);
#endif
    public void Datgi() { if (one == this) one = null; Destroy(gameObject); }
    void OnDestroy() { foreach (var r in rt) { r.Release(); Destroy(r); } Destroy(st); }
}
