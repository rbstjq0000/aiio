using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 도감. 그 애 종합장 한 권. 왼쪽 쪽에 모은 것들이 스티커랑 사진으로 붙어 있고, 고른 것은 오른쪽 쪽에 크게. 끌면 돌아감
// 멈춤 창(Meomchum)이랑 첫 화면에서 엶. 글은 Resources/Malssi/도감.txt, 글씨는 Sonssi, 물건 그림은 DogamMul
public class DogamPan : MonoBehaviour
{
    static readonly Color Yeon = new Color32(48, 44, 52, 255), Heu = new Color32(126, 118, 114, 255), Ppal = new Color32(206, 58, 48, 255), Hin = new Color(1, .97f, .90f, .80f);
    const float LX = -402, RX = 402; List<Dogam.Han> moa; readonly List<string> jjok = new List<string>(); List<Dogam.Han> han; static string majimak = ""; static readonly Dictionary<string, int> jari = new Dictionary<string, int>();
    int tab, at; RectTransform book, left, right; readonly List<RectTransform> kan = new List<RectTransform>(), gyeon = new List<RectTransform>(); readonly List<Object> sseun = new List<Object>(); Material st, eop; RenderTexture keun; DogamMul mul; float yaw, pit, vy, vp, pop, seon, swi; bool kkeul, dola; System.Action dwi; AudioSource ear; TMP_FontAsset font; Vector2 mae; RawImage big;

    static Texture2D T(string n) => Resources.Load<Texture2D>("Dogam/" + n);
    static RawImage Geurim(string n, Texture t, Transform up, Vector2 at, Vector2 size, float rot = 0, Color? c = null) { var i = new GameObject(n).AddComponent<RawImage>(); i.transform.SetParent(up, false); i.texture = t; i.raycastTarget = false; i.rectTransform.sizeDelta = size; i.rectTransform.anchoredPosition = at; i.rectTransform.localRotation = Quaternion.Euler(0, 0, rot); if (c != null) i.color = c.Value; return i; }
    static RectTransform Bin(string n, Transform up, Vector2 at) { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(up, false); r.anchoredPosition = at; return r; }
    void Snd(string n, float v, float p = 1) => Sfx.Play(ear, n, v, p);

    public void Yeolgi(TMP_FontAsset f, System.Action back)
    {
        font = f; dwi = back; ear = gameObject.AddComponent<AudioSource>(); ear.spatialBlend = 0; ear.playOnAwake = false; ear.ignoreListenerPause = true; moa = Dogam.Moa(); foreach (var h in moa) if (!jjok.Contains(h.jjok)) jjok.Add(h.jjok);
        var sh = Resources.Load<Shader>("Dogam/Seutikeo"); st = new Material(sh); eop = new Material(sh); eop.SetFloat("_Eop", 1); var chaek = Iyagi.Gr("책상"); Geurim("책상", chaek, transform, Vector2.zero, new Vector2(2600, 1462), 0, chaek ? Color.white : new Color32(168, 120, 78, 255));
        book = Bin("종합장", transform, new Vector2(-34, 14)); book.localScale = Vector3.one * .935f; for (int i = 0; i <= jjok.Count; i++) { bool na = i == jjok.Count; var g = Geurim("견출지", T("견출지"), book, new Vector2(860, na ? -400 : 350 - i * 122), new Vector2(232, 97)); gyeon.Add(g.rectTransform); var s = Sonssi.New(g.transform); s.Sseo(na ? "덮기" : jjok[i], new Vector2(28, -8), 34, na ? Ppal : Yeon, .5f); }
        Geurim("종이", T("종합장"), book, Vector2.zero, new Vector2(1720, 1040)); left = Bin("왼쪽", book, Vector2.zero); right = Bin("오른쪽", book, Vector2.zero);
        float hx = -640; void Hint(string k, string w) { var q = Geul(k, 23, new Color(1, .86f, .50f), new Vector2(hx, -508)); hx += q.preferredWidth + 10; q = Geul(w, 23, Hin, new Vector2(hx, -508)); hx += q.preferredWidth + 36; } Hint("W A S D", "고르기"); Hint("Q E", "쪽 넘기기"); Hint("마우스로 끌기", "돌려 보기"); Hint("Esc", "덮기");
        keun = new RenderTexture(1120, 800, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 }; tab = Mathf.Max(0, jjok.IndexOf(majimak)); Snd("flap", .5f, .9f); Pyeo(tab);
    }
    TextMeshProUGUI Geul(string s, float size, Color c, Vector2 at) { var q = new GameObject("글").AddComponent<TextMeshProUGUI>(); q.transform.SetParent(transform, false); q.font = font; q.fontSize = size; q.color = c; q.text = s; q.raycastTarget = false; q.textWrappingMode = TextWrappingModes.NoWrap; q.alignment = TextAlignmentOptions.Left; q.rectTransform.pivot = new Vector2(0, .5f); q.rectTransform.sizeDelta = new Vector2(400, 40); q.rectTransform.anchoredPosition = at; return q; }
    void OnDestroy() { Chiwo(); if (keun) { keun.Release(); Destroy(keun); } Destroy(st); Destroy(eop); if (stB_) Destroy(stB_); if (sajin) Destroy(sajin); }
    void Chiwo() { foreach (var o in sseun) { if (o is RenderTexture r) r.Release(); Destroy(o); } sseun.Clear(); }

    Vector2 Jari(int i) => new Vector2(LX + (i % 4 - 1.5f) * 174, kan5 ? 296 - i / 4 * 157 : 288 - i / 4 * 190); bool kan5;      // 다섯 줄이면 조금 작게 촘촘히
    static float Gi(int i) => Mathf.Sin(i * 12.9f + 1) * 3.2f;      // 붙인 게 조금씩 삐뚤어짐
    // ── 왼쪽 쪽 ──
    void Pyeo(int t)
    {
        tab = t; majimak = jjok[t]; foreach (Transform c in left) Destroy(c.gameObject); Chiwo(); kan.Clear(); han = moa.FindAll(h => h.jjok == jjok[t]); kan5 = han.Count > 16; int got = han.FindAll(h => h.got != null).Count; var g = Sonssi.New(left); g.Sseo(jjok[t], new Vector2(-748, 404), 64, Yeon); g.Sseo($"{got} / {han.Count}", new Vector2(-62, 408), 42, got == han.Count ? Ppal : Heu, 1);
        for (int i = 0; i < han.Count; i++)
        {
            var h = han[i]; var r = Bin(h.name, left, Jari(i)); kan.Add(r); if (kan5) r.localScale = Vector3.one * .82f; bool ok = h.got != null; r.localRotation = Quaternion.Euler(0, 0, Gi(i)); if (h.Nolda) Sajin(r, h, new Vector2(150, 94), false); else { var rt = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; sseun.Add(rt); var m = DogamMul.Of(h.key); m.Jjik(rt, m.yaw0, m.pit0, true); var q = Geurim("그림", rt, r, Vector2.zero, new Vector2(158, 158)); q.material = ok ? st : eop; }
            var w = Sonssi.New(r); w.transform.localRotation = Quaternion.Euler(0, 0, -Gi(i) * .6f); float size = Mathf.Min(29, 29 * 168 / Mathf.Max(1, Sonssi.Neolbi(h.name, 29))); w.Sseo(ok ? h.name : "?", new Vector2(0, -94), size, ok ? Yeon : Heu, .5f);
        }
        if (got == han.Count) Geurim("도장", T("도장"), left, new Vector2(-330, 418), new Vector2(150, 150), -9, new Color(1, 1, 1, .92f)); for (int i = 0; i < gyeon.Count; i++) gyeon[i].anchoredPosition = new Vector2(i == tab ? 884 : 858, gyeon[i].anchoredPosition.y);
        at = jari.TryGetValue(jjok[t], out int a) ? a : Mathf.Max(0, han.FindIndex(h => h.got != null)); Goreugi(at);
    }
    // 테이프로 붙인 사진. 아직이면 연필로 그린 네모, 사진이 없는 옛것은 누런 뒷면
    void Sajin(RectTransform up, Dogam.Han h, Vector2 s, bool keuge)
    {
        float te = keuge ? 16 : 6; if (h.got == null) { var c = new Color(.30f, .28f, .32f, .42f); for (int k = 0; k < 4; k++) { bool ga = k < 2; float L = (ga ? s.x : s.y) + te * 2, D = (ga ? s.y : s.x) / 2 + te; for (float x = -L / 2 + 6; x < L / 2 - 4; x += keuge ? 26 : 15) Geurim("점선", null, up, ga ? new Vector2(x + 4, k == 0 ? D : -D) : new Vector2(k == 2 ? D : -D, x + 4), ga ? new Vector2(keuge ? 15 : 9, 2) : new Vector2(2, keuge ? 15 : 9), Mathf.Sin(x * 9) * 3, c); } if (keuge) { var q = Sonssi.New(up); q.Sseo("?", new Vector2(0, -50), 150, new Color(.45f, .43f, .45f, .5f), .5f); } return; }
        Geurim("그늘", null, up, new Vector2(3, -4), s + Vector2.one * te * 2 + Vector2.one * 3, 0, new Color(.2f, .12f, .06f, .22f)); Geurim("흰 테", null, up, Vector2.zero, s + Vector2.one * te * 2, 0, new Color32(252, 250, 244, 255)); var t = Dogam.Sajin(h.key); if (t) { if (keuge) sajin = t; else sseun.Add(t); float A = s.x / s.y, B = t.width / (float)t.height; var r = Geurim("사진", t, up, Vector2.zero, s, 0, new Color(1, .985f, .95f)); r.uvRect = A > B ? new Rect(0, (1 - B / A) / 2, 1, B / A) : new Rect((1 - A / B) / 2, 0, A / B, 1); }
        else { Geurim("뒷면", null, up, Vector2.zero, s, 0, new Color32(232, 224, 204, 255)); var q = Sonssi.New(up); float z = keuge ? 58 : 19; q.Sseo("사진 없다", new Vector2(0, -z * .35f), z, new Color(.62f, .57f, .50f, .8f), .5f); } var tp = T("테이프"); Geurim("테이프", tp, up, new Vector2(0, s.y / 2 + te), keuge ? new Vector2(150, 48) : new Vector2(56, 19), 2);
    }
    Texture2D sajin;
    // ── 오른쪽 쪽 ──
    void Goreugi(int i)
    {
        at = Mathf.Clamp(i, 0, han.Count - 1); jari[jjok[tab]] = at; var h = han[at]; bool ok = h.got != null; foreach (Transform c in right) Destroy(c.gameObject); if (sajin) Destroy(sajin); sajin = null; mul = null; big = null; pop = 0;
        if (h.Nolda) { var r = Bin("큰 사진", right, new Vector2(RX + 4, 196)); r.localRotation = Quaternion.Euler(0, 0, -1.6f); Sajin(r, h, new Vector2(600, 375), true); keunR = r; }
        else { mul = DogamMul.Of(h.key); yaw = mul.yaw0; pit = mul.pit0; vy = vp = 0; dola = false; swi = 0; big = Geurim("큰 그림", keun, right, new Vector2(RX, 176), new Vector2(770, 550)); big.material = ok ? stB : eop; keunR = big.rectTransform; }
        var g = Sonssi.New(right); var c0 = Yeon; if (!ok) { g.Sseo("아직 없다", new Vector2(80, -172), 58, Heu); g.Jul(h.eodi, new Vector2(80, -250), 38, 650, 58, Heu); }
        else
        {
            g.Sseo(h.name, new Vector2(80, -172), 66, c0); g.Jul(h.geul, new Vector2(80, -250), 40, 650, 60, c0); var (nal, _) = h.got.nal != "" ? Iyagi.Nalja(h.got.nal) : ("", ""); if (nal != "") g.Sseo(nal, new Vector2(80, -440), 32, Heu); string se = h.key.StartsWith("놀이:") ? "" : h.Nolda ? $"{h.got.n}번 해 봤다" : h.jjok == "먹을 것" ? $"{h.got.n}번 먹었다" : h.got.n > 1 ? $"{h.got.n}개" : ""; if (se != "") g.Sseo(se, new Vector2(740, -440), 32, Heu, 1);
        }
    }
    RectTransform keunR; Material stB_; Material stB { get { if (!stB_) { stB_ = new Material(st); stB_.SetFloat("_Te", .011f); } return stB_; } }

    // ── 매 장 ── 멈춤 창이 부름. 시간이 멈춰 있어서 dt는 진짜 시간
    public void Dol(Keyboard k, Mouse m, float dt)
    {
        int n = han.Count, was = at, t = tab; if (k != null)
        {
            if (k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame) at++; if (k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame) at--; if ((k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame) && at / 4 < (n - 1) / 4) at += 4; if ((k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame) && at >= 4) at -= 4; at = Mathf.Clamp(at, 0, n - 1); if (k.eKey.wasPressedThisFrame || k.tabKey.wasPressedThisFrame) t = (tab + 1) % jjok.Count; if (k.qKey.wasPressedThisFrame) t = (tab + jjok.Count - 1) % jjok.Count;
        }
        int hot = -1, gh = -1; if (m != null)
        {
            var p = m.position.ReadValue(); bool In(RectTransform r, Vector2 half) => r && RectTransformUtility.ScreenPointToLocalPointInRectangle(r, p, null, out var l) && Mathf.Abs(l.x) < half.x && Mathf.Abs(l.y) < half.y; for (int i = 0; i < kan.Count; i++) if (In(kan[i], new Vector2(82, 90))) hot = i; for (int i = 0; i < gyeon.Count; i++) if (In(gyeon[i], new Vector2(112, 46)) && p.x > RectTransformUtility.WorldToScreenPoint(null, book.TransformPoint(new Vector3(806, 0))).x) gh = i;
            if (m.leftButton.wasPressedThisFrame) { if (gh == jjok.Count) { dwi(); return; } if (gh >= 0) t = gh; else if (hot >= 0) at = hot; else if (big && In(keunR, new Vector2(385, 275))) { kkeul = dola = true; vy = vp = 0; } } if (!m.leftButton.isPressed) kkeul = false; float wh = m.scroll.ReadValue().y; if (Mathf.Abs(wh) > .1f && t == tab && swi <= 0) { t = Mathf.Clamp(tab + (wh < 0 ? 1 : -1), 0, jjok.Count - 1); swi = .18f; }
            if (kkeul && dt > 0) { var d = m.delta.ReadValue() * (1080f / Screen.height); float a = -d.x * .42f, b = d.y * .30f; yaw += a; pit = Mathf.Clamp(pit - b, -70, 80); vy = Mathf.Clamp(Mathf.Lerp(vy, a / dt, .4f), -420, 420); vp = Mathf.Clamp(Mathf.Lerp(vp, -b / dt, .4f), -200, 200); }
        }
        swi -= dt; if (t != tab) { if (sajin) { Destroy(sajin); sajin = null; } Snd("flap", .45f, 1.05f + .1f * (t % 3)); Pyeo(t); neomT = 0; } else if (at != was) { Snd("tok", .22f, 1.5f); Goreugi(at); }
        // 놓으면 돌던 대로 돌다가 섬. 안 만졌으면 살살 좌우로
        if (big) { if (!kkeul) { yaw += vy * dt; pit = Mathf.Clamp(pit + vp * dt, -70, 80); float e = Mathf.Exp(-4.5f * dt); vy *= e; vp *= e; } seon += dt; bool ok = han[at].got != null; mul.Jjik(keun, yaw + (dola || !ok ? 0 : 16 * Mathf.Sin(seon * .9f)), pit, false, 1); }
        pop = Mathf.MoveTowards(pop, 1, dt * 5); if (keunR) keunR.localScale = Vector3.one * (1 + .07f * Mathf.Sin(pop * Mathf.PI) * (1 - pop * .4f)); neomT = Mathf.MoveTowards(neomT, 1, dt * 6); left.localScale = right.localScale = Vector3.one; float al = Mathf.SmoothStep(0, 1, neomT); foreach (var r in new[] { left, right }) { var cg = r.GetComponent<CanvasGroup>(); if (!cg) cg = r.gameObject.AddComponent<CanvasGroup>(); cg.alpha = al; }
        float u = 1 - Mathf.Exp(-16 * dt); for (int i = 0; i < kan.Count; i++) kan[i].localScale = Vector3.one * Mathf.Lerp(kan[i].localScale.x, i == at ? 1.13f : i == hot ? 1.07f : 1, u); for (int i = 0; i < gyeon.Count; i++) { var q = gyeon[i].anchoredPosition; gyeon[i].anchoredPosition = new Vector2(Mathf.Lerp(q.x, i == tab ? 884 : i == gh ? 874 : 858, u), q.y); } Dongeurami();
    }
    float neomT = 1;
    // 고른 것에 빨간 색연필 동그라미
    int dongAt = -1; Dongeul won; void Dongeurami() { if (!won) { won = new GameObject("동그라미").AddComponent<Dongeul>(); won.transform.SetParent(book, false); won.raycastTarget = false; } won.rectTransform.anchoredPosition = Jari(at) + Vector2.up * 4; won.color = new Color(Ppal.r, Ppal.g, Ppal.b, .78f * neomT); if (dongAt != at + tab * 100) { dongAt = at + tab * 100; won.Dasi(at); } }
    public class Dongeul : MaskableGraphic
    {
        int ssi; public void Dasi(int s) { ssi = s; SetVerticesDirty(); }
        protected override void OnPopulateMesh(VertexHelper v) { v.Clear(); const int N = 70; for (int i = 0; i <= N; i++) { float t = i / (float)N, q = -2.1f + t * 6.75f + ssi, k = 1 + .045f * Mathf.Sin(q * 2.3f + ssi) + .05f * (t - .5f), w = 2.5f * (.8f + .5f * Mathf.PerlinNoise(i * .3f, ssi)) * Mathf.Clamp01(Mathf.Min(t, 1 - t) * 14 + .3f); var d = new Vector2(Mathf.Cos(q), Mathf.Sin(q)); var p = Vector2.Scale(d, new Vector2(88, 78)) * k; v.AddVert(p + d * w, color, Vector2.zero); v.AddVert(p - d * w, color, Vector2.zero); if (i > 0) { int o = i * 2; v.AddTriangle(o - 2, o - 1, o); v.AddTriangle(o, o - 1, o + 1); } } }
    }

#if DEVELOPMENT_BUILD || MAKCHA_TEST
    // 시험. 마우스랑 글쇠로 진짜 눌러 봄
    public System.Collections.IEnumerator Nulleo()
    {
        Vector2 P(Transform r, Vector2 o) => RectTransformUtility.WorldToScreenPoint(null, r.TransformPoint(o)); System.Collections.IEnumerator N(int k) { for (int i = 0; i < k; i++) yield return null; } System.Collections.IEnumerator Kl(Vector2 p) { IyTest.Mouse_At(p, Vector2.one, false); yield return N(2); IyTest.Mouse_At(p, Vector2.zero, true); yield return N(2); IyTest.Mouse_At(p, Vector2.zero, false); yield return N(2); } System.Collections.IEnumerator Gl(Key k) { IyTest.Keys(k); yield return N(2); IyTest.Keys(); yield return N(2); }
        var s = new List<string>(); void Bo(string w, bool ok) => s.Add(w + (ok ? " 됨" : " 안 됨")); yield return Kl(P(gyeon[0], new Vector2(40, 0))); Bo("견출지", tab == 0); yield return Kl(P(kan[6], Vector2.zero)); Bo("칸", at == 6); yield return Gl(Key.D); Bo("D", at == 7); yield return Gl(Key.S); Bo("S", at == 11); yield return Gl(Key.W); yield return Gl(Key.A); Bo("W A", at == 6);
        float y0 = yaw; var c = P(keunR, Vector2.zero); IyTest.Mouse_At(c, Vector2.one, false); yield return N(2); for (int i = 0; i < 12; i++) { IyTest.Mouse_At(c + Vector2.right * i * 9, new Vector2(9, 3), true); yield return null; } float y1 = yaw; IyTest.Mouse_At(c + Vector2.right * 110, Vector2.zero, false); yield return N(20); Bo($"끌기({y0:0}→{y1:0}→{yaw:0})", Mathf.Abs(y1 - y0) > 5 && Mathf.Abs(yaw - y1) > .1f); yield return Gl(Key.E); Bo("E", tab == 1); yield return Gl(Key.Q); Bo("Q", tab == 0 && at == 6); Iyagi.Note("도감 눌러 보기: " + string.Join(", ", s)); yield return Kl(P(gyeon[jjok.Count], new Vector2(40, 0)));
    }
#endif
    // 시험. 쪽마다, 그리고 몇 개 골라서
    public IEnumerable<string> Siheom()
    {
        for (int i = 0; i < jjok.Count; i++) { if (i != tab) Pyeo(i); yield return "5도감" + i; } Pyeo(0); foreach (var i in new[] { 1, 6 }) { Goreugi(i); yield return "6고름" + i; } Pyeo(1); foreach (var i in new[] { 6, 9 }) { Goreugi(i); yield return "7고름" + i; } Pyeo(3); Goreugi(9); yield return "8고름"; Pyeo(0); foreach (var i in new[] { 4, 8, 10, 12 }) { Goreugi(i); yield return "9고름" + i; }
    }
}
