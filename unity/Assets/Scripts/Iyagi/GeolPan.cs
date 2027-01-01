#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 한 사람이 건 것. 바꿀 때마다 beon이 오르고, 준비는 "네 몇 번째 것을 보고 좋다고 했나"로 적음. 그래서 한쪽이 몰래 바꾸면 준비가 저절로 풀림
public class GeolMok
{
    public int don, beon, bon = -1; public readonly SortedDictionary<int, int> mul = new SortedDictionary<int, int>();
    public bool Bin => don == 0 && mul.Count == 0; public bool Junbi(GeolMok o) => bon >= 0 && bon == o.pan; public int pan;      // pan은 건 것이 바뀐 횟수, beon은 보낼 것이 바뀐 횟수
    public void Sseugi(BinaryWriter w) { w.Write(don); w.Write(pan); w.Write(bon); w.Write((byte)mul.Count); foreach (var q in mul) { w.Write((byte)q.Key); w.Write((byte)q.Value); } }
    public static GeolMok Ilgi(BinaryReader r) { var g = new GeolMok { don = Mathf.Clamp(r.ReadInt32(), 0, 100000), pan = r.ReadInt32(), bon = r.ReadInt32() }; for (int n = r.ReadByte(); n > 0; n--) { int k = r.ReadByte(), c = r.ReadByte(); if (k < Purse.Kinds) g.mul[k] = c; } return g; }
    public void Jumeoni(int s) { if (don > 0) Purse.Money(s * don); foreach (var q in mul) Purse.Give(q.Key, s * q.Value); }
    public override string ToString() { var l = new List<string>(); if (don > 0) l.Add(don + "원"); foreach (var q in mul) l.Add(Purse.Names[q.Key] + " " + q.Value); return l.Count == 0 ? "없음" : string.Join(", ", l); }
}

// 걸 것 고르는 창. 펼친 종합장 왼쪽이 내가 건 것, 오른쪽이 친구가 건 것, 밑에 내 주머니. 누르면 올라가고 다시 누르면 내려옴
// 마우스, 아니면 W A S D랑 E. 준비는 Space, 그만은 Esc
public class GeolPan : MonoBehaviour
{
    public readonly GeolMok nae = new GeolMok(); GeolMok ne = new GeolMok(); int nePan = -1, neBon = -2; Toucher t; TMP_FontAsset font; Sprite key; Material st; RectTransform pan, jum; CanvasGroup cg; float show; bool up; int at, jjok;
    class Kan { public RectTransform r; public int k; public RenderTexture x; public float pop; } readonly List<Kan> mulK = new List<Kan>(), naeK = new List<Kan>(), neK = new List<Kan>(); readonly Dictionary<int, RenderTexture> geu = new Dictionary<int, RenderTexture>(); RectTransform naeB, neB, mulB, jb; Image jbI; TextMeshProUGUI jbG, donG, donNae, donNe; readonly RectTransform[] donD = new RectTransform[2]; RectTransform dojNa, dojNe; float dojNaT, dojNeT; RectTransform ap, dwi;
    static readonly Color Ink = new Color32(51, 34, 31, 255), Hin = new Color32(255, 248, 232, 255); const int Yeol = 10;

    public static GeolPan Yeolgi(Toucher t, string nori, RectTransform root)
    {
        var o = new GameObject("거는 창"); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 30; var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; var p = o.AddComponent<GeolPan>(); p.t = t; p.font = t.talk.font; p.key = t.talk.key; p.Jja(nori); t.talk.Hint(); Meomchum.Lock(false); Meomchum.maus = false; return p;
    }
    public void Datgi() { Meomchum.Lock(true); Meomchum.maus = true; Destroy(gameObject); } void OnDestroy() { foreach (var r in geu.Values) { r.Release(); Destroy(r); } Destroy(st); }

    RectTransform Ja(string n, Transform u, Vector2 p, Vector2 size) { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(u, false); r.sizeDelta = size; r.anchoredPosition = p; return r; }
    RawImage Geu(string n, Texture x, Transform u, Vector2 p, Vector2 size, float rot = 0) { var r = Ja(n, u, p, size); var i = r.gameObject.AddComponent<RawImage>(); i.texture = x; i.raycastTarget = false; r.localRotation = Quaternion.Euler(0, 0, rot); return i; }
    Image Im(string n, Transform u, Vector2 p, Vector2 size) { var r = Ja(n, u, p, size); var i = r.gameObject.AddComponent<Image>(); i.sprite = key; i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; i.raycastTarget = false; return i; }
    TextMeshProUGUI Wd(string s, float size, Color c, Transform u, Vector2 p, float w = 400, TextAlignmentOptions al = TextAlignmentOptions.Center) { var q = Ja("글", u, p, new Vector2(w, size * 1.6f)).gameObject.AddComponent<TextMeshProUGUI>(); q.font = font; q.fontSize = size; q.color = c; q.text = s; q.raycastTarget = false; q.textWrappingMode = TextWrappingModes.NoWrap; q.alignment = al; return q; }
    void Jja(string nori)
    {
        st = new Material(Resources.Load<Shader>("Dogam/Seutikeo")); st.SetFloat("_Te", .020f); cg = gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; pan = Ja("판", transform, new Vector2(0, 0), new Vector2(1240, 1000)); var tp = Geurim.Get("Dogam/천표");
        Geu("종합장", Geurim.Get("Dogam/종합장"), pan, new Vector2(0, 156), new Vector2(1160, 702)); var t1 = Geu("이름표", tp, pan, new Vector2(-290, 470), new Vector2(214, 76), 1.2f); Wd("나", 36, Ink, t1.transform, new Vector2(0, 1), 214); var t2 = Geu("이름표", tp, pan, new Vector2(290, 470), new Vector2(214, 76), -1); Wd("친구", 36, Ink, t2.transform, new Vector2(0, 1), 214);
        naeB = Ja("내 것", pan, new Vector2(-284, 180), Vector2.zero); neB = Ja("친구 것", pan, new Vector2(284, 180), Vector2.zero); donNae = Wd("", 54, Ink, pan, new Vector2(-284, -46), 460); donNe = Wd("", 54, Ink, pan, new Vector2(284, -46), 460);
        donD[0] = Im("빼기", pan, new Vector2(-452, -126), new Vector2(128, 62)).rectTransform; Wd("-100", 30, Ink, donD[0], new Vector2(0, 3), 128); donD[1] = Im("더하기", pan, new Vector2(-116, -126), new Vector2(128, 62)).rectTransform; Wd("+100", 30, Ink, donD[1], new Vector2(0, 3), 128); Wd("Q", 24, new Color32(134, 92, 70, 255), donD[0], new Vector2(0, -46), 60); Wd("R", 24, new Color32(134, 92, 70, 255), donD[1], new Vector2(0, -46), 60); donG = Wd("", 28, new Color32(134, 92, 70, 255), pan, new Vector2(-284, -126), 210);
        var dj = Geurim.Get("Dogam/도장"); var d1 = Geu("준비", dj, pan, new Vector2(-96, 392), new Vector2(150, 150), 12); dojNa = d1.rectTransform; var d2 = Geu("준비", dj, pan, new Vector2(476, 392), new Vector2(150, 150), -9); dojNe = d2.rectTransform; foreach (var d in new[] { d1, d2 }) d.rectTransform.localScale = Vector3.zero;
        jum = Ja("주머니", pan, new Vector2(0, -322), new Vector2(1160, 210)); var jg = Geu("천", Geurim.Get("Dogam/주머니"), jum, Vector2.zero, new Vector2(1160, 226)); jg.uvRect = new Rect(.02f, .30f, .96f, .58f); mulB = Ja("속", jum, Vector2.zero, Vector2.zero); jbI = Im("준비", pan, new Vector2(0, -482), new Vector2(330, 84)); jb = jbI.rectTransform; jbG = Wd("준비", 38, Ink, jb, new Vector2(0, 4), 330); Wd("Space", 24, Hin, jb, new Vector2(214, 0), 120); ap = Ja("앞", pan, new Vector2(-604, -322), new Vector2(60, 120)); Wd("<", 60, Hin, ap, Vector2.zero, 60); dwi = Ja("뒤", pan, new Vector2(604, -322), new Vector2(60, 120)); Wd(">", 60, Hin, dwi, Vector2.zero, 60); Ttaro(); Dasi(); Neo(ne);
    }
    readonly List<int> l = new List<int>(); int Nam(int k) => Purse.Have(k) - (nae.mul.TryGetValue(k, out var n) ? n : 0);
    void Ttaro() { l.Clear(); for (int k = 0; k < Purse.Kinds; k++) if (Purse.Have(k) > 0) l.Add(k); }
    RenderTexture Geurimi(int k) { if (geu.TryGetValue(k, out var x)) return x; x = new RenderTexture(192, 192, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; var m = DogamMul.Of(Purse.Names[k]); m.Jjik(x, m.yaw0, m.pit0, true); return geu[k] = x; }
    Kan Noki(Transform u, int k, int n, Vector2 p, float size, Color c, bool heulit = false) { var r = Ja(Purse.Names[k], u, p, Vector2.one * size); r.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * 12.9f + 1) * 4); var i = Geu("그림", Geurimi(k), r, Vector2.zero, Vector2.one * size); i.material = st; if (heulit) i.color = new Color(1, 1, 1, .28f); if (n > 1) { var w = Wd("x" + n, 26, Hin, r, new Vector2(size * .32f, -size * .34f), 90); w.fontMaterial.EnableKeyword("OUTLINE_ON"); w.outlineWidth = .28f; w.outlineColor = new Color32(30, 40, 70, 255); } return new Kan { r = r, k = k }; }
    static void Biugi(RectTransform r, List<Kan> q) { foreach (Transform c in r) Destroy(c.gameObject); q.Clear(); }
    void Neolgi(RectTransform u, List<Kan> q, GeolMok g) { var was = new HashSet<int>(); foreach (var x in q) was.Add(x.k); Biugi(u, q); int i = 0, n = Mathf.Min(12, g.mul.Count), y = n > 8 ? 4 : n > 3 ? Mathf.Min(4, (n + 1) / 2) : n; float s = n > 8 ? 112 : 132; int jul = y > 0 ? (n + y - 1) / y : 0; foreach (var m in g.mul) { if (i >= 12) break; int a = i % y, b = i / y, im = Mathf.Min(y, n - b * y); var kn = Noki(u, m.Key, m.Value, new Vector2((a - (im - 1) * .5f) * s * 1.02f, ((jul - 1) * .5f - b) * s), s - 6, Color.white); kn.pop = was.Contains(m.Key) ? 0 : 1; q.Add(kn); i++; } }
    void Dasi()      // 내 쪽이랑 주머니
    {
        Neolgi(naeB, naeK, nae); Biugi(mulB, mulK); jjok = Mathf.Clamp(jjok, 0, Mathf.Max(0, (l.Count - 1) / Yeol)); for (int i = jjok * Yeol; i < l.Count && i < (jjok + 1) * Yeol; i++) { int n = Nam(l[i]); mulK.Add(Noki(mulB, l[i], n, new Vector2((i % Yeol - (Yeol - 1) * .5f) * 106, 0), 102, Color.white, n <= 0)); } donNae.text = nae.don > 0 ? nae.don + "원" : ""; donG.text = (Purse.Won - nae.don) + "원 있음"; ap.gameObject.SetActive(jjok > 0); dwi.gameObject.SetActive((jjok + 1) * Yeol < l.Count);
    }
    void Neo(GeolMok g) { ne = g; if (g.pan != nePan) { bool cheot = nePan < 0; nePan = g.pan; Neolgi(neB, neK, g); donNe.text = g.don > 0 ? g.don + "원" : ""; if (!cheot) Sfx.Play(t.ear, "tok", .22f, 1.2f); } }
    void Bakkwim() { nae.pan++; nae.bon = -1; nae.beon++; Dasi(); }

    // ── 누르는 것 ── 시험 손도 이걸 부름
    public void Nota(int k) { if (k < 0 || Nam(k) <= 0 || nae.mul.Count >= 12 && !nae.mul.ContainsKey(k)) return; nae.mul[k] = (nae.mul.TryGetValue(k, out var n) ? n : 0) + 1; Sfx.Play(t.ear, "tok", .3f, 1.4f); Bakkwim(); }
    public void Ppaegi(int k) { if (!nae.mul.TryGetValue(k, out var n)) return; if (n > 1) nae.mul[k] = n - 1; else nae.mul.Remove(k); Sfx.Play(t.ear, "rustle", .25f, 1.3f); Bakkwim(); }
    public void Don(int d) { int v = Mathf.Clamp(nae.don + d, 0, Purse.Won); if (v == nae.don) return; nae.don = v; Sfx.Play(t.ear, "coin", .3f, d > 0 ? 1.1f : .9f); Bakkwim(); }
    public void Junbi() { nae.bon = nae.Junbi(ne) ? -1 : ne.pan; nae.beon++; Sfx.Play(t.ear, nae.bon >= 0 ? "teok" : "rustle", .4f, 1.2f); }
    public int Amu() { var q = l.FindAll(k => Nam(k) > 0); return q.Count == 0 ? -1 : q[Random.Range(0, q.Count)]; }

    // 매 장. 그만뒀으면 -1
    public int Haru(float dt, GeolMok g)
    {
        Neo(g); var k = Pad.Kb; Kan hot = null; bool hj = false; int hd = -1; if (Pad.Ms is { } m)
        {
            var p = m.position.ReadValue(); bool In(RectTransform r, float w, float h) => r && r.gameObject.activeSelf && RectTransformUtility.ScreenPointToLocalPointInRectangle(r, p, null, out var q) && Mathf.Abs(q.x) < w && Mathf.Abs(q.y) < h; foreach (var q in mulK) if (In(q.r, 52, 60)) hot = q; foreach (var q in naeK) if (In(q.r, 60, 60)) hot = q; hj = In(jb, 165, 42); for (int i = 0; i < 2; i++) if (In(donD[i], 64, 34)) hd = i;
            if (m.delta.ReadValue().sqrMagnitude > .1f) ja = false; if (m.leftButton.wasPressedThisFrame) { if (hj) Junbi(); else if (hd >= 0) Don(hd == 0 ? -100 : 100); else if (hot != null) { if (naeK.Contains(hot)) Ppaegi(hot.k); else Nota(hot.k); } else if (In(ap, 34, 70)) { jjok--; Dasi(); } else if (In(dwi, 34, 70)) { jjok++; Dasi(); } hot = null; }
        }
        // 자판. 밑줄이 주머니, 윗줄이 건 것, W S로 오감
        var mv = Pad.Move; if (mv.magnitude < .4f) up = false; else if (!up) { up = true; if (!ja) ja = true; else if (Mathf.Abs(mv.y) > Mathf.Abs(mv.x)) wi = mv.y > 0 && naeK.Count > 0; else { at += mv.x > 0 ? 1 : -1; if (!wi) { if (at >= mulK.Count && dwi.gameObject.activeSelf) { jjok++; at = 0; Dasi(); } else if (at < 0 && ap.gameObject.activeSelf) { jjok--; at = Yeol - 1; Dasi(); } } } Sfx.Play(t.ear, "tok", .14f, 1.6f); } if (wi && naeK.Count == 0) wi = false; var jl = wi ? naeK : mulK; at = Mathf.Clamp(at, 0, Mathf.Max(0, jl.Count - 1)); if (ja && jl.Count > 0) { hot = jl[at]; if (Pad.Use) { int kk = hot.k; if (wi) Ppaegi(kk); else Nota(kk); hot = null; } } if (k != null) { if (k.qKey.wasPressedThisFrame) Don(-100); if (k.rKey.wasPressedThisFrame) Don(100); } if (Pad.Tap) Junbi();
        Move_(dt, hot, hj, hd); return Pad.Back ? -1 : 0;
    }
    bool ja, wi;
    void Move_(float dt, Kan hot, bool hj, int hd)
    {
        show = Mathf.MoveTowards(show, 1, dt * 5); float e = 1 - (1 - show) * (1 - show), u = 1 - Mathf.Exp(-16 * dt); cg.alpha = e; pan.anchoredPosition = new Vector2(0, -50 * (1 - e)); void Ki(List<Kan> q) { foreach (var x in q) { x.pop = Mathf.MoveTowards(x.pop, 0, dt * 4); if (x.r) x.r.localScale = Vector3.one * (Mathf.Lerp(x.r.localScale.x, x == hot ? 1.14f : 1, u) + .05f * Mathf.Sin(x.pop * Mathf.PI)); } } Ki(mulK); Ki(naeK); Ki(neK);
        bool jn = nae.Junbi(ne), je = ne.Junbi(nae); void Do_(RectTransform r, ref float v, bool on) { bool was = v > 0; v = on ? Mathf.MoveTowards(v, 1, dt * 7) : 0; r.localScale = Vector3.one * (v <= 0 ? 0 : Mathf.Lerp(1.7f, 1, v)); if (on && !was && r == dojNe) Sfx.Play(t.ear, "teok", .35f, 1.05f); } Do_(dojNa, ref dojNaT, jn); Do_(dojNe, ref dojNeT, je); jbG.text = jn ? "준비 풀기" : "준비"; jbI.color = jn ? new Color(.80f, .78f, .74f) : hj ? new Color(1, .92f, .70f) : Color.white; jb.localScale = Vector3.one * Mathf.Lerp(jb.localScale.x, hj ? 1.05f : 1, u); for (int i = 0; i < 2; i++) donD[i].GetComponent<Image>().color = hd == i ? new Color(1, .92f, .70f) : Color.white;
    }
    // ── 바꾸기 ── 내 것이랑 친구 것이 서로 엇갈려 건너감
    public IEnumerator Bakkwijyeo()
    {
        foreach (var x in new[] { jum, jb, donD[0], donD[1], ap, dwi }) x.gameObject.SetActive(false); donG.text = ""; for (float s = 0; s < .35f; s += Time.deltaTime) { Move_(Time.deltaTime, null, false, -1); yield return null; } var a0 = naeK.ConvertAll(x => x.r.anchoredPosition); var b0 = neK.ConvertAll(x => x.r.anchoredPosition); Vector2 p = donNae.rectTransform.anchoredPosition, q = donNe.rectTransform.anchoredPosition; Sfx.Play(t.ear, "rustle", .45f, 1.1f);
        void Ga(List<Kan> l, List<Vector2> o, float d, float h, float s) { for (int i = 0; i < l.Count; i++) { float u = Mathf.SmoothStep(0, 1, Mathf.Clamp01((s - .05f * i) / .5f)); l[i].r.anchoredPosition = o[i] + new Vector2(d * u, h * Mathf.Sin(u * Mathf.PI)); l[i].r.localScale = Vector3.one * (1 + .12f * Mathf.Sin(u * Mathf.PI)); } } float T = .55f + .05f * Mathf.Max(naeK.Count, neK.Count); for (float s = 0; s < T; s += Time.deltaTime) { Ga(naeK, a0, 568, 70, s); Ga(neK, b0, -568, -70, s); float w = Mathf.SmoothStep(0, 1, Mathf.Clamp01(s / .5f)); donNae.rectTransform.anchoredPosition = p + new Vector2(568 * w, 30 * Mathf.Sin(w * 3.14f)); donNe.rectTransform.anchoredPosition = q - new Vector2(568 * w, 30 * Mathf.Sin(w * 3.14f)); yield return null; } if (donNae.text != "" || donNe.text != "") Sfx.Play(t.ear, "coin", .5f); yield return new WaitForSeconds(.9f);
    }
    // ── 끝나고 ── 건 것이 이긴 쪽으로 죽 미끄러져 감
    public IEnumerator Gajyeo(GeolMok a, GeolMok b, bool igim)
    {
        foreach (var x in new[] { jum, jb, donD[0], donD[1], ap, dwi }) x.gameObject.SetActive(false); donG.text = ""; foreach (var m in a.mul) nae.mul[m.Key] = m.Value; nae.don = a.don; Neolgi(naeB, naeK, nae); donNae.text = a.don > 0 ? a.don + "원" : ""; nePan = -1; b.bon = -1; Neo(b); foreach (var x in naeK) x.pop = 0; for (float s = 0; s < .6f; s += Time.deltaTime) { Move_(Time.deltaTime, null, false, -1); yield return null; }
        var from = igim ? neB : naeB; var don = igim ? donNe : donNae; var l2 = igim ? neK : naeK; var l1 = igim ? naeK : neK; var r0 = new List<Vector2>(); foreach (var x in l1) r0.Add(x.r.anchoredPosition); float al = l1.Count > 0 && l2.Count > 0 ? 82 : 0; float d = igim ? -568 : 568; var p0 = new List<Vector2>(); foreach (var x in l2) p0.Add(x.r.anchoredPosition); var q0 = don.rectTransform.anchoredPosition; Sfx.Play(t.ear, "rustle", .45f, 1.1f); from.SetAsLastSibling();
        float T = .5f + .06f * l2.Count; for (float s = 0; s < T; s += Time.deltaTime) { for (int i = 0; i < l2.Count; i++) { float u = Mathf.SmoothStep(0, 1, Mathf.Clamp01((s - .06f * i) / .42f)); l2[i].r.anchoredPosition = p0[i] + new Vector2(d * u, 40 * Mathf.Sin(u * Mathf.PI) - al * u); l2[i].r.localScale = Vector3.one * (1 + .12f * Mathf.Sin(u * Mathf.PI)); } float w = Mathf.SmoothStep(0, 1, Mathf.Clamp01(s / .42f)); for (int i = 0; i < l1.Count; i++) l1[i].r.anchoredPosition = r0[i] + new Vector2(0, al * w); don.rectTransform.anchoredPosition = q0 + new Vector2(d * w, 0); var o = igim ? donNae : donNe; if (don.text != "" && o.text != "" && w > .9f) { o.text = (a.don + b.don) + "원"; don.text = ""; } yield return null; }
        if (a.don + b.don > 0) Sfx.Play(t.ear, "coin", .5f); for (float s = 0; s < 2.2f && !(s > .4f && (Pad.Use || Pad.Tap || Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame)); s += Time.deltaTime) yield return null;
    }
}
#endif
