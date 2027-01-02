using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 군대놀이 화면. 가운데 조준표, 맞혔을 때 X, 남은 발이랑 솔방울, 누가 누구를, 맞은 쪽, 아플 때 둘레가 붉어지는 것. 게이지는 없음
public class GunHwa : MonoBehaviour
{
    static readonly Color Pa = new Color32(122, 176, 255, 255), Ppa = new Color32(255, 128, 108, 255); RectTransform ga; readonly Image[] jul = new Image[4], x = new Image[4]; Image jeom; RawImage te, kkam; TextMeshProUGUI bal, sol, jul_, su; TMP_FontAsset font; float xT = 9, chaT = 9, malT = 9, teA; bool xJuk; RectTransform cha; Image chaI;
    class Jul { public TextMeshProUGUI w; public float t; public string s; public int id; } readonly List<Jul> da = new List<Jul>();
    public static GunHwa Yeol(TMP_FontAsset f) { var o = new GameObject("군대놀이 화면"); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 19; var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; var h = o.AddComponent<GunHwa>(); h.font = f; h.Jja(); return h; }
    RectTransform Ja(Transform u, Vector2 a, Vector2 p, Vector2 s) { var q = new GameObject("칸", typeof(RectTransform)).GetComponent<RectTransform>(); q.SetParent(u, false); q.anchorMin = q.anchorMax = a; q.sizeDelta = s; q.anchoredPosition = p; return q; }
    Image Im(Transform u, Vector2 p, Vector2 s, Color c) { var i = Ja(u, new Vector2(.5f, .5f), p, s).gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = false; var o = i.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, .55f); o.effectDistance = new Vector2(1, -1); return i; }
    TextMeshProUGUI Wd(Vector2 a, Vector2 p, float w, float size, TextAlignmentOptions al) { var q = Ja(transform, a, p, new Vector2(w, size * 1.5f)).gameObject.AddComponent<TextMeshProUGUI>(); q.rectTransform.pivot = new Vector2(al == TextAlignmentOptions.Right ? 1 : al == TextAlignmentOptions.Left ? 0 : .5f, .5f); q.font = font; q.fontSize = size; q.raycastTarget = false; q.textWrappingMode = TextWrappingModes.NoWrap; q.alignment = al; Geul.Hin(q); q.text = ""; return q; }
    static Texture2D Te() { const int N = 96; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float u = (x + .5f) / N * 2 - 1, v = (y + .5f) / N * 2 - 1, r = Mathf.Sqrt(u * u * .9f + v * v * .9f); float a = Mathf.Clamp01((r - .62f) / .66f); a = a * a * (3 - 2 * a); t.SetPixel(x, y, new Color(.62f, .07f, .03f, a)); } t.Apply(); return t; }
    void Jja()
    {
        te = Ja(transform, Vector2.zero, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>(); te.rectTransform.anchorMax = Vector2.one; te.texture = Te(); te.raycastTarget = false; te.color = new Color(1, 1, 1, 0); kkam = Ja(transform, Vector2.zero, Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>(); kkam.rectTransform.anchorMax = Vector2.one; kkam.raycastTarget = false; kkam.color = new Color(1, .96f, .86f, 0);
        ga = Ja(transform, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero); for (int i = 0; i < 4; i++) { jul[i] = Im(ga, Vector2.zero, i < 2 ? new Vector2(12, 2.6f) : new Vector2(2.6f, 12), new Color(1, 1, .94f, .92f)); x[i] = Im(ga, Vector2.zero, new Vector2(17, 3.4f), Color.white); x[i].rectTransform.localRotation = Quaternion.Euler(0, 0, 45 + i * 90); } jeom = Im(ga, Vector2.zero, new Vector2(3.4f, 3.4f), new Color(1, 1, .94f, .9f));
        cha = Ja(transform, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero); chaI = Im(cha, new Vector2(0, 168), new Vector2(104, 9), new Color(1, .30f, .16f, 1)); bal = Wd(new Vector2(1, 0), new Vector2(-64, 84), 300, 72, TextAlignmentOptions.Right); sol = Wd(new Vector2(1, 0), new Vector2(-64, 150), 400, Geul.Jag, TextAlignmentOptions.Right); jul_ = Wd(new Vector2(.5f, 0), new Vector2(0, 236), 1400, Geul.Bo, TextAlignmentOptions.Center); su = Wd(new Vector2(.5f, 1), new Vector2(0, -230), 400, 84, TextAlignmentOptions.Center);
    }
    public void X(bool juk) { xT = 0; xJuk = juk; } public void Cha(float gak) { chaT = 0; cha.localRotation = Quaternion.Euler(0, 0, -gak); teA = Mathf.Min(1, teA + .5f); } public void Mal(string s) { jul_.text = s; malT = 0; } public void Beonjjeok(float a) { kkam.color = new Color(1, .96f, .86f, a); }
    static string Saek(string n, int p) => $"<color=#{ColorUtility.ToHtmlStringRGB(p == 0 ? Pa : Ppa)}>{n}</color>";
    // 누가 누구를. by가 빈칸이면 포탄이나 제 솔방울. mu면 방금 것에 줄을 긋고 무효
    public void Nugu(int id, string by, int bp, string who, int wp, int part)
    {
        var mid = part == 3 ? "솔방울" : part == 4 ? "포탄" : part == 1 ? "머리" : ""; var s = (by == "" ? "" : Saek(by, bp) + "  ") + (mid == "" ? "→" : $"<size=80%>{mid}</size>") + "  " + Saek(who, wp); var w = Wd(new Vector2(1, 1), new Vector2(-56, -60), 900, Geul.Jag, TextAlignmentOptions.Right); w.text = s; da.Insert(0, new Jul { w = w, s = s, id = id }); while (da.Count > 5) { Destroy(da[da.Count - 1].w.gameObject); da.RemoveAt(da.Count - 1); }
    }
    public void Muhyo(int id) { var j = da.Find(q => q.id == id); if (j == null) return; j.w.text = "<s>" + j.s + "</s>   무효!"; j.t = Mathf.Min(j.t, 1); }
    public void T(float dt, bool on, float peo, float gyeo, int tan, int so, float apeum, string n, bool dak)
    {
        ga.gameObject.SetActive(on); for (int i = 0; i < 4; i++) { var d = i == 0 ? Vector2.left : i == 1 ? Vector2.right : i == 2 ? Vector2.up : Vector2.down; jul[i].rectTransform.anchoredPosition = d * (peo + 9); var c = jul[i].color; c.a = .92f * (1 - gyeo); jul[i].color = c; } { var c = jeom.color; c.a = .9f - .25f * gyeo; jeom.color = c; }
        xT += dt; for (int i = 0; i < 4; i++) { float u = xT / (xJuk ? .42f : .2f); x[i].gameObject.SetActive(u < 1); var q = Quaternion.Euler(0, 0, 45 + i * 90) * Vector3.right; x[i].rectTransform.anchoredPosition = q * ((xJuk ? 20 : 15) + 7 * u); x[i].color = xJuk ? new Color(1, .25f, .16f, 1 - u * u) : new Color(1, 1, 1, 1 - u * u); }
        chaT += dt; { var c = chaI.color; c.a = Mathf.Clamp01(1.1f - chaT) * .85f; chaI.color = c; chaI.gameObject.SetActive(c.a > .01f); } teA = Mathf.MoveTowards(teA, 0, dt * 1.6f); te.color = new Color(1, 1, 1, Mathf.Clamp01(apeum * (.46f + .10f * Mathf.Sin(Time.time * 6.5f)) + teA * .36f)); { var c = kkam.color; c.a = Mathf.MoveTowards(c.a, 0, dt * 1.5f); kkam.color = c; }
        bal.text = on ? dak ? "철컥" : tan.ToString() : ""; bal.fontSize = dak ? 44 : 72; bal.color = tan <= 6 && !dak ? new Color(1, .55f, .42f) : Geul.Cream; sol.text = on && so > 0 ? "솔방울 " + so : ""; su.text = n; malT += dt; jul_.alpha = Mathf.Clamp01(malT * 8) * Mathf.Clamp01((2.6f - malT) * 3);
        for (int i = da.Count - 1; i >= 0; i--) { var j = da[i]; j.t += dt; if (j.t > 6) { Destroy(j.w.gameObject); da.RemoveAt(i); continue; } j.w.alpha = Mathf.Clamp01(j.t * 8) * Mathf.Clamp01(6 - j.t); var p = j.w.rectTransform; p.anchoredPosition = Vector2.Lerp(p.anchoredPosition, new Vector2(-56, -60 - i * 42), 1 - Mathf.Exp(-14 * dt)); }
    }
}
