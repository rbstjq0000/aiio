using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 꾸미는 화면(2027-01-02 사용자: "글고 커스터마이징 하는데가 없던데", "커스터마이징도 다양하게좀 짜줘"). 왼쪽 종이에 칸을 나누고, 입힌 모습을 조그맣게 찍어서 그림만 보고 고르게 함. 오른쪽엔 지금 모습
// 첫 화면이랑 동네(메뉴)에서 같이 씀. 찍는 건 EolJjik(DongPyeon.cs), 입히는 건 Moseup이랑 Kku
public partial class Iyagi
{
    public static bool kkumiS; public static int kkumiK = -1; public static float kkumiC = 1.6f;      // 시험. 켜자마자 꾸미기, 그 칸만(-1이면 차례로 다), 칸마다 몇 초
    bool kkumi; Vector3 kkumiAt = new Vector3(3.7f, 0, 3.1f); float kkumiYaw, kkumiZ, kkumiDol, kkumiMo;
    static readonly string[] KkumiK = { "얼굴", "머리", "모자", "안경", "낙서", "옷", "바지", "등", "별명" };
    // 카메라 자리. 오른쪽에 몸을 두고, 머리 쪽을 고를 땐 다가감
    (Vector3 p, Vector3 l, float f) KkumiCam() { var q = Quaternion.Euler(0, kkumiYaw, 0); float z = kkumiZ * kkumiZ * (3 - 2 * kkumiZ), d = Mathf.Lerp(2.25f, 1.28f, z), x = -d * .345f; return (kkumiAt + q * new Vector3(x, Mathf.Lerp(.98f, 1.16f, z), -d), kkumiAt + q * new Vector3(x, Mathf.Lerp(.66f, 1.00f, z), 0), 42); }
    IEnumerator Kkumigi()
    {
        yield return ui.Dark(true, .25f); var m = Moseup.Ilgi(Moseup.Nae.ToString()); kkumi = true; if (!cheot) { while (dwiC) yield return null; } kkumiAt = new Vector3(3.7f, Here_, 3.1f); kkumiYaw = 0; kkumiZ = 0; Baeu b = null;
#if MAKCHA_TEST && EOL
        if (kkumiDa) { StartCoroutine(ui.Dark(false, .1f)); yield return KkumiDajjik(); Application.Quit(); yield break; }
#endif
        void Seugi() { if (b) { Off(b); b = null; } b = Spawn(m.Model, "모습"); if (!b) return; b.Put(kkumiAt, 190); KkumiBal(b); m.Chil(b.gameObject); } Seugi(); StartCoroutine(ui.Dark(false, .4f)); yield return KkumiGoreugi(m, () => b, mo => { if (mo) Seugi(); else if (b) m.Chil(b.gameObject); });
        m.Jeojang(); KkumiHaetda(); yield return ui.Dark(true, .25f); if (b) Off(b); kkumi = false; chaAt = 0; yield return null; StartCoroutine(ui.Dark(false, .4f));
    }
    // 해 질 녘이라 그늘에 서면 옷 빛깔이 안 보여서 제 빛깔로 나오게 함
    static void KkumiBal(Baeu b) { foreach (var r in b.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { var l = r.sharedMaterials; for (int i = 0; i < l.Length; i++) if (l[i] && l[i].HasProperty("_LitTint")) { l[i] = new Material(l[i]); l[i].SetColor("_LitTint", new Color(1, .98f, .95f)); l[i].SetColor("_ShadeTint", new Color(.97f, .93f, .93f)); } r.sharedMaterials = l; } }
    public static bool KkumiAnhaebom => !Boot.Test && PlayerPrefs.GetInt("꾸며봄", 0) == 0; static void KkumiHaetda() { if (!Boot.Test) PlayerPrefs.SetInt("꾸며봄", 1); }
#if EOL
    // 동네에서. 선 자리에서 바로 갈아입음
    public bool KkumiDoe => dong && free && me && boy && !boy.walk.busy && !Jikjeop && !InraBoim && !kkumi && (han == null || han.Na == null);
    public IEnumerator KkumiAn()
    {
        if (!KkumiDoe) yield break; kkumi = true; Lock(); var m = Moseup.Ilgi(Moseup.Nae.ToString()); kkumiAt = me.transform.position; kkumiZ = 0; float best = -1; for (int i = 0; i < 12; i++) { float y = boy.cam.yaw + 180 + (i % 2 == 0 ? 1 : -1) * (i + 1) / 2 * 30; var d = Quaternion.Euler(0, y, 0); float s = 9; foreach (float x in new[] { -.95f, -.3f, .35f }) { var o = kkumiAt + Vector3.up * 1.0f; var to = kkumiAt + d * new Vector3(x, .98f, -2.5f); if (Physics.SphereCast(o, .12f, (to - o).normalized, out var h, (to - o).magnitude, ~0, QueryTriggerInteraction.Ignore) && !h.transform.IsChildOf(me.transform)) s = Mathf.Min(s, h.distance); } if (s > best + .15f) { best = s; kkumiYaw = y; } if (s > 8) break; }
        var (p, l, f) = KkumiCam(); eye.Fix(p, l, f); Meomchum.Lock(false); string was = m.ToString(); yield return KkumiGoreugi(m, () => me, mo => m.Ipgi(me.gameObject)); Meomchum.maus = false; Meomchum.Lock(true); m.Jeojang(); KkumiHaetda(); m.Ipgi(me.gameObject); foreach (var h in FindObjectsByType<Son>(FindObjectsInactive.Include, FindObjectsSortMode.None)) m.Pal(h); if (m.ToString() != was) NamJangso(); kkumi = false; if (me) me.Face(0); Free();
    }
#else
    public bool KkumiDoe => false; public IEnumerator KkumiAn() { yield break; }
#endif

    static int kkumiKan = 2; bool kkumiDwi; /* 꽁지는 뒤에서 찍음 */ static Sprite kkWon; static Sprite KkWon { get { if (kkWon) return kkWon; const int N = 96; var x = new Texture2D(N, N, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave }; for (int b = 0; b < N; b++) for (int a = 0; a < N; a++) x.SetPixel(a, b, new Color(1, 1, 1, Mathf.Clamp01(N / 2f - 1 - new Vector2(a + .5f - N / 2f, b + .5f - N / 2f).magnitude))); x.Apply(); return kkWon = Sprite.Create(x, new Rect(0, 0, N, N), new Vector2(.5f, .5f)); } }
    static readonly Dictionary<int, RenderTexture> kkEol = new Dictionary<int, RenderTexture>();      // 얼굴 열 가지. 한 번만 찍음
    IEnumerator KkumiGoreugi(Moseup m, System.Func<Baeu> nugu, System.Action<bool> ipda)
    {
        var Jin = new Color32(56, 42, 40, 255); var Jongi2 = new Color32(252, 246, 233, 250); var Gyul = new Color32(240, 128, 52, 255); var Yeot = new Color32(238, 226, 204, 255); var key = boy && boy.talk ? boy.talk.key : null;
        RectTransform Kn(string n, Transform u, Vector2 p, Vector2 s, Color c, bool won = false) { var r = ui.Pic(n, won ? KkWon : key, u); r.anchoredPosition = p; r.sizeDelta = s; var i = r.GetComponent<Image>(); i.color = c; if (!won) i.pixelsPerUnitMultiplier = .9f; return r; }
        TextMeshProUGUI Wd(string s, Transform u, Vector2 p, float size, Color c, float w = 200) { var q = ui.Word(s, u, size, c); q.rectTransform.sizeDelta = new Vector2(w, size * 1.5f); q.rectTransform.anchoredPosition = p; return q; }
        var pan = new GameObject("꾸미기", typeof(RectTransform)).GetComponent<RectTransform>(); pan.SetParent(ui.root, false); var cg = pan.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; pan.anchoredPosition = new Vector2(-430, 0); Kn("그림자", pan, new Vector2(6, -10), new Vector2(984, 1004), new Color(0, 0, 0, .26f)); Kn("종이", pan, Vector2.zero, new Vector2(984, 1004), Jongi2); Kn("칸 바탕", pan, new Vector2(-386, 0), new Vector2(176, 968), Yeot);
        var ye = new List<RenderTexture>(); var yeT = new List<Texture>(); int yeK = -1;      // 앞에 찍어 둔 그림. 고를 때마다 판을 새로 짜는데, 새로 찍을 때까지 이걸 걸어 둬서 안 깜빡임
        var rts = new List<RenderTexture>(); float t = 0, ut = 0; int at = -1; kkumiDol = 0; if (kkumiK >= 0) kkumiKan = kkumiK; else if (Boot.Test) kkumiKan = 0; bool kkeut = false; while (!kkeut)
        {
            var r = new GameObject("칸 안", typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(pan, false); var go = new Gorum(ui.root); var il = new List<System.Action>(); var jjik = new Queue<(RawImage im, System.Action<Moseup> ba, int mom)>(); bool dasi = false, sae = false, cheot = true; int kan0 = kkumiKan; var its = new List<Texture>();
            for (int i = 0; i < KkumiK.Length; i++) { int n = i; bool na = i == kkumiKan; var q = Kn("칸", r, new Vector2(-386, 400 - i * 92), new Vector2(150, 74), na ? Gyul : new Color(1, 1, 1, 0)); var w = Wd(KkumiK[i], q, new Vector2(0, 2), 34, na ? Color.white : Jin, 150); w.fontStyle = FontStyles.Bold; var qi = q.GetComponent<Image>(); go.k.Add(new Gorum.Kan { r = q, half = new Vector2(78, 42), tto = (y, dt) => { if (!na) qi.color = new Color(1, 1, 1, Mathf.MoveTowards(qi.color.a, y ? .9f : 0, dt * 8)); } }); il.Add(() => { if (kkumiKan == n) return; kkumiKan = n; at = n; dasi = true; }); }
            float cy = 372; int yeol = 0; void Kadeu(string n, bool on, System.Action nul, System.Action<Moseup> ba, int mom = -1)      // 그림 한 칸
            {
                var p = new Vector2(-166 + yeol % 4 * 178, cy - yeol / 4 * 192); yeol++; var c = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); c.SetParent(r, false); c.anchoredPosition = p; var tt = Kn("테두리", c, new Vector2(0, 8), new Vector2(170, 170), on ? Gyul : new Color(0, 0, 0, 0)); Kn("바탕", c, new Vector2(0, 8), new Vector2(156, 156), on ? new Color32(255, 236, 196, 255) : Yeot); if (ba != null || mom >= 0) { var im = Raw_("모습", null, c, new Vector2(0, 8), new Vector2(138, 138)); if (yeK == kan0 && jjik.Count < yeT.Count) { im.texture = yeT[jjik.Count]; im.color = Color.white; } else im.color = new Color(1, 1, 1, 0); jjik.Enqueue((im, ba, mom)); } if (n != "") Wd(n, c, new Vector2(0, -87), 23, Jin, 176);
                float s = 0; go.k.Add(new Gorum.Kan { r = c, half = new Vector2(87, 94), tto = (y, dt) => { s = Mathf.Lerp(s, y ? 1 : 0, 1 - Mathf.Exp(-dt * 16)); c.localScale = Vector3.one * (1 + .07f * s); if (!on) tt.GetComponent<Image>().color = new Color(Gyul.r / 255f, Gyul.g / 255f, Gyul.b / 255f, .45f * s); } }); int k = go.k.Count - 1; il.Add(() => { at = k; nul(); dasi = sae = true; });
            }
            void Saekjul(string n, (string n, Color c)[] l, int na, bool won, System.Action<int> nul)      // 빛깔 한 줄
            {
                float y = cy - Mathf.Max(0, (yeol - 1) / 4 + (yeol > 0 ? 1 : 0)) * 192 + 42; Wd(n, r, new Vector2(-222, y), 24, Jin, 110).alignment = TextAlignmentOptions.Left; int from = won ? -1 : 0, su = l.Length - from; float gan = Mathf.Min(58, 590f / su); for (int i = from; i < l.Length; i++) { int v = i; var p = new Vector2(-142 + (i - from + .5f) * gan, y); var h = Kn("빛깔", r, p, Vector2.one * 50, i == na ? Gyul : new Color(0, 0, 0, .18f), true); var c = Kn("빛깔", h, Vector2.zero, Vector2.one * (i == na ? 38 : 46), i < 0 ? Jongi2 : l[i].c, true); if (i < 0) Wd("원래", c, Vector2.zero, 17, Jin, 60); go.k.Add(new Gorum.Kan { r = h, half = new Vector2(gan / 2, 30), tto = (on, dt) => h.localScale = Vector3.Lerp(h.localScale, Vector3.one * (on ? 1.18f : 1), 1 - Mathf.Exp(-dt * 18)) }); int k = go.k.Count - 1; il.Add(() => { at = k; nul(v); dasi = sae = true; }); } cy -= 64;
            }
            bool mo = false; switch (kkumiKan)
            {
                case 0: for (int i = 0; i < Moseup.Mo.Length; i++) { int n = i; Kadeu("", m.mo == i, () => { mo = m.mo != n; m.mo = n; }, null, i); } break;
                case 1: for (int i = 0; i < Kku.Meori.Length; i++) { int n = i; Kadeu(Kku.Meori[i].n, m.mh == i, () => m.mh = n, q => { q.mh = n; q.kk = q.mj = 0; }); } Kadeu("+ 꽁지", m.kk == 1, () => m.kk = 1 - m.kk, q => { q.kk = 1; q.mj = 0; if (q.de is 1 or 2) q.de = 0; kkumiDwi = true; }); Saekjul("염색", Moseup.Meorisaek, m.meori, true, v => m.meori = v); break;
                case 2: for (int i = 0; i < Kku.Moja.Length; i++) { int n = i; Kadeu(Kku.Moja[i].n, m.mj == i, () => { if (m.mj != n) m.mjC = -1; m.mj = n; }, q => { if (q.mj != n) q.mjC = -1; q.mj = n; }); } if (Kku.Moja[m.mj].saek >= 0) Saekjul("빛깔", Moseup.Saek, m.mjC < 0 ? Kku.Moja[m.mj].saek : m.mjC, false, v => m.mjC = v); break;
                case 3: for (int i = 0; i < Kku.Angyeong.Length; i++) { int n = i; Kadeu(Kku.Angyeong[i].n, m.an == i, () => m.an = n, q => q.an = n); } break;
                case 4: for (int i = 0; i < Kku.Nakseo.Length; i++) { int n = i; Kadeu(Kku.Nakseo_[i], m.na == i, () => m.na = n, q => { q.na = n; q.an = 0; }); } break;
                case 5: for (int i = 0; i < Moseup.Munui.Length; i++) { int n = i; Kadeu(Moseup.Munui[i], m.mu == i, () => { m.mu = n; if (n > 0 && m.ot < 0) m.ot = 0; if (n > 0 && m.muC == m.ot) m.muC = m.ot == 1 ? 0 : 1; }, q => { q.mu = n; if (n > 0 && q.ot < 0) q.ot = 0; if (n > 0 && q.muC == q.ot) q.muC = q.ot == 1 ? 0 : 1; if (q.de is 1 or 2) q.de = 0; }); } Saekjul("윗옷", Moseup.Saek, m.ot, true, v => { m.ot = v; if (v < 0) m.mu = 0; }); if (m.mu > 0) Saekjul("무늬", Moseup.Saek, m.muC, false, v => m.muC = v); break;
                case 6: for (int i = -1; i < Moseup.Baji.Length; i++) { int n = i; Kadeu(i < 0 ? "원래" : Moseup.Baji[i].n, m.baji == i, () => m.baji = n, q => { q.baji = n; q.de = 0; }); } break;
                case 7: for (int i = 0; i < Kku.Deung.Length; i++) { int n = i; Kadeu(Kku.Deung[i].n, m.de == i, () => { if (m.de != n) m.deC = -1; m.de = n; }, q => { if (q.de != n) q.deC = -1; q.de = n; }); } if (Kku.Deung[m.de].saek >= 0) Saekjul("빛깔", Moseup.Saek, m.deC < 0 ? Kku.Deung[m.de].saek : m.deC, false, v => m.deC = v); break;
                default: for (int i = 0; i < Moseup.Byeolmyeong.Length; i++) { int n = i; bool on = m.by == i; var q = Kn(Moseup.Byeolmyeong[i], r, new Vector2(-166 + i % 4 * 178, 392 - i / 4 * 100), new Vector2(164, 78), on ? Gyul : Yeot); Wd(Moseup.Byeolmyeong[i], q, new Vector2(0, 2), 31, on ? Color.white : Jin, 160); go.k.Add(new Gorum.Kan { r = q, half = new Vector2(86, 46), tto = (y, dt) => q.localScale = Vector3.Lerp(q.localScale, Vector3.one * (y ? 1.06f : 1), 1 - Mathf.Exp(-dt * 16)) }); int k = go.k.Count - 1; il.Add(() => { at = k; m.by = n; dasi = true; }); } break;
            }
            foreach (var (n, x, c, a) in new (string, float, Color, System.Action)[] { ("아무거나", -66, Yeot, () => { int b0 = m.by, m0 = m.mo; var q = Moseup.Ilgi(Moseup.Amugeona().ToString()); m.mo = q.mo; m.meori = q.meori; m.ot = q.ot; m.mu = q.mu; m.muC = q.muC; m.baji = q.baji; m.mj = q.mj; m.mjC = q.mjC; m.an = q.an; m.na = q.na; m.de = q.de; m.deC = q.deC; m.kk = q.kk; m.mh = q.mh; mo = m0 != m.mo; at = -2; dasi = sae = true; }), ("다 됐다", 248, Gyul, () => kkeut = true) }) { var q = Kn(n, r, new Vector2(x, -438), new Vector2(290, 76), c); Wd(n, q, new Vector2(0, 2), 34, n == "다 됐다" ? Color.white : Jin, 280).fontStyle = FontStyles.Bold; go.k.Add(new Gorum.Kan { r = q, half = new Vector2(150, 42), tto = (y, dt) => q.localScale = Vector3.Lerp(q.localScale, Vector3.one * (y ? 1.05f : 1), 1 - Mathf.Exp(-dt * 16)) }); il.Add(a); }
            if (at == -2) at = go.k.Count - 2; go.at = Mathf.Clamp(at < 0 ? kkumiKan : at, 0, go.k.Count - 1); go.bakkwim = _ => Sfx.Play(ear, "fold", .22f, 1.35f); ut = 0;
#if MAKCHA_TEST && EOL
            kkGo = go; if (kkumiMa && kkM == null) { kkM = m; StartCoroutine(KkumiMaus()); }
#endif
            int ppop = 0; while (!dasi && !kkeut)
            {
                float dt = Real.Dt; t += dt; ut += dt; cg.alpha = Mathf.Clamp01(t * 4); Meomchum.maus = true; KkumiMom(nugu(), dt); for (int i = 0; i < 2 && jjik.Count > 0 && nugu() && t > .15f; i++) { var (im, ba, mom) = jjik.Dequeue(); im.texture = mom >= 0 ? KkumiEol(mom) : KkumiJjik(nugu(), m, ba, rts); im.color = Color.white; its.Add(im.texture); }
                if (cheot) { cheot = false; yield return null; continue; }      // 방금 누른 것이 또 눌리지 않게
                int p = go.Dol(dt); if (p == -2) { kkeut = true; break; } if (p >= 0) { Sfx.Play(ear, "flap", .35f, 1.15f); il[p](); }
#if MAKCHA_TEST
                if (Boot.Test && !son && !kkumiMa && ut > kkumiC && jjik.Count == 0) { ppop++; if (kkumiK >= 0) { if (t > 60) kkeut = true; } else if (kkumiKan < KkumiK.Length - 1) { kkumiKan++; at = -1; dasi = true; } else if (t < 50) { il[il.Count - 2](); ut = 0; } else kkeut = true; }
#endif
                yield return null;
            }
            if (sae) { ipda(mo); kkumiMo = .8f; } Destroy(r.gameObject); if (yeK == kan0) for (int i = its.Count; i < yeT.Count; i++) its.Add(yeT[i]); ye.AddRange(rts); rts.Clear(); foreach (var x in ye) if (kkeut || !its.Contains(x)) { x.Release(); Destroy(x); } ye.RemoveAll(x => !its.Contains(x)); yeT = its; yeK = kan0;
        }
        Sfx.Play(ear, "flap", .5f, .95f); Destroy(pan.gameObject); foreach (var x in kkEol.Values) { x.Release(); Destroy(x); } kkEol.Clear(); yield return null;
    }
    // 오른쪽에 선 몸. 등을 고를 땐 돌아서고, 오른쪽 단추를 누른 채 끌면 돌려 볼 수 있음. 새로 입으면 잠깐 웃음
    void KkumiMom(Baeu b, float dt)
    {
        kkumiZ = Mathf.MoveTowards(kkumiZ, kkumiKan is 0 or 1 or 2 or 3 or 4 ? 1 : 0, dt * 2.2f); if (!b) return; if (Pad.Ms != null && Pad.Ms.rightButton.isPressed) kkumiDol -= Pad.Ms.delta.ReadValue().x * .45f; else kkumiDol = Mathf.Lerp(kkumiDol, 0, 1 - Mathf.Exp(-dt * .6f)); float y = kkumiYaw + (kkumiKan == 7 ? 335 : kkumiKan == 1 ? 222 : 196) + 9 * Mathf.Sin(Real.Now * .7f) + kkumiDol; b.transform.rotation = Quaternion.Slerp(b.transform.rotation, Quaternion.Euler(0, y, 0), 1 - Mathf.Exp(-dt * 7)); if (kkumiMo > 0) { kkumiMo -= dt; b.Face(kkumiMo > 0 && kkumiKan != 4 ? 2 : 0); }
#if EOL
        if (dong) { var (p, l, _) = KkumiCam(); eye.Slide(p, l); }
#endif
    }
    static RenderTexture KkumiRt() => new RenderTexture(192, 192, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
    // 잠깐 그걸로 입히고 찍은 다음 도로 벗김. 같은 장 안에서 끝나서 화면에는 안 보임
    RenderTexture KkumiJjik(Baeu b, Moseup m, System.Action<Moseup> ba, List<RenderTexture> rts)
    {
        var q = Moseup.Ilgi(m.ToString()); kkumiDwi = false; ba(q); var rt = KkumiRt(); rts.Add(rt); var rs = b.GetComponentsInChildren<SkinnedMeshRenderer>(true); var was = System.Array.ConvertAll(rs, x => x.sharedMaterials); q.Chil(b.gameObject); if (b.TryGetComponent<KkuMom>(out var k)) k.Dasi(true);
#if EOL
        var (yaw, wi, hwa) = kkumiKan switch { 1 => kkumiDwi ? (128f, .09f, 17.5f) : (30f, .125f, 20.5f), 2 => (24f, .160f, 20.5f), 3 => (-20f, .125f, 13.5f), 4 => (-8f, .105f, 12.5f), 5 => (-12f, -.20f, 17f), 6 => (-14f, -.52f, 21f), 7 => (q.de == 4 ? -14f : 152f, -.16f, q.de == 3 ? 30f : 25f), _ => (-14f, .135f, 18.6f) }; EolJjik.Jjik(b, rt, yaw, wi, 1.5f, hwa);
#endif
        for (int i = 0; i < rs.Length; i++) { foreach (var x in rs[i].sharedMaterials) if (x && System.Array.IndexOf(was[i], x) < 0) Destroy(x); rs[i].sharedMaterials = was[i]; } KkuMom.Ipda(b.gameObject, m); return rt;
    }
#if MAKCHA_TEST && EOL
    // 시험. 열 명한테 하나씩 다 입혀 보고 한 장에 모음. 뚫고 나오거나 뜨는 것 찾기
    public static bool kkumiDa; IEnumerator KkumiDajjik()
    {
        const int P = 176; var rt = new RenderTexture(P, P, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; foreach (var (n, su, yaw, wi, hwa, ba) in new (string, int, float, float, float, System.Action<Moseup, int>)[] { ("모자앞", Kku.Moja.Length, 24, .16f, 20.5f, (m, i) => m.mj = i), ("모자뒤", Kku.Moja.Length, 160, .13f, 21f, (m, i) => { m.mj = i; m.kk = i % 2; }), ("머리앞", Kku.Meori.Length, 24, .15f, 21f, (m, i) => m.mh = i), ("머리뒤", Kku.Meori.Length, 155, .11f, 22f, (m, i) => m.mh = i), ("머리모자", Kku.Meori.Length, 24, .15f, 21f, (m, i) => { m.mh = i; m.mj = 1 + i % (Kku.Moja.Length - 1); }), ("머리모자뒤", Kku.Meori.Length, 155, .11f, 22f, (m, i) => { m.mh = i; m.mj = 1 + i % (Kku.Moja.Length - 1); }), ("안경", Kku.Angyeong.Length, -35, .12f, 15f, (m, i) => m.an = i), ("낙서", Kku.Nakseo.Length, 0, .11f, 13f, (m, i) => m.na = i), ("등뒤", Kku.Deung.Length, 150, -.20f, 30f, (m, i) => m.de = i), ("등앞", Kku.Deung.Length, -18, -.16f, 26f, (m, i) => m.de = i), ("무늬", Moseup.Munui.Length, -14, -.20f, 17f, (m, i) => { m.mu = i; m.ot = 4; m.muC = 0; }) })
        {
            var t = new Texture2D(P * su, P * Moseup.Mo.Length, TextureFormat.RGB24, false); for (int a = 0; a < Moseup.Mo.Length; a++) { var b = Spawn(Moseup.Mo[a], "모습"); b.Put(kkumiAt, 190); KkumiBal(b); yield return null; yield return null; for (int i = 0; i < su; i++) { var m = new Moseup { mo = a }; ba(m, i); m.Chil(b.gameObject); if (b.TryGetComponent<KkuMom>(out var k)) k.Dasi(true); EolJjik.Jjik(b, rt, yaw, wi, 1.5f, hwa); RenderTexture.active = rt; t.ReadPixels(new Rect(0, 0, P, P), P * i, P * (Moseup.Mo.Length - 1 - a)); RenderTexture.active = null; } Off(b); yield return null; } t.Apply(); System.IO.File.WriteAllBytes(System.IO.Path.Combine(outK, "kk_" + n + ".png"), t.EncodeToPNG()); Destroy(t); Note("꾸미기 모아 찍음 " + n);
        }
    }
    // 시험. 진짜 마우스랑 자판으로 칸마다 눌러 봄. 누른 만큼 한 번씩만 바뀌나
    public static bool kkumiMa; static Gorum kkGo; static Moseup kkM; IEnumerator KkumiMaus()
    {
        IEnumerator N(int n) { for (int i = 0; i < n; i++) yield return null; } Vector2 P(int i) => RectTransformUtility.WorldToScreenPoint(null, kkGo.k[i].r.position); IEnumerator Nul(int i) { var p = P(i); IyTest.Mouse_At(p, new Vector2(5, 5), false); yield return N(3); IyTest.Mouse_At(p, Vector2.zero, true); yield return N(3); IyTest.Mouse_At(p, Vector2.zero, false); yield return N(14); } IEnumerator Gl(UnityEngine.InputSystem.Key k) { IyTest.Keys(k); yield return N(2); IyTest.Keys(); yield return N(16); }
        int b = KkumiK.Length, teul = 0, f0 = Time.frameCount; float t0 = Time.unscaledTime; void Bo(string n, bool o) { if (!o) teul++; Note($"[꾸미기 손] {(o ? "됨" : "안 됨")} {n} -> {kkM} {(Time.frameCount - f0) / Mathf.Max(.01f, Time.unscaledTime - t0):0}장"); f0 = Time.frameCount; t0 = Time.unscaledTime; } yield return N(50);
        for (int i = 0; i < b; i++)
        {
            yield return Nul(i); Bo("칸 " + KkumiK[i], kkumiKan == i); int su = kkGo.k.Count - b - 2; string s0 = kkM.ToString(); yield return Nul(b + 3); string s1 = kkM.ToString(); Bo("넷째", s0 != s1 && kkumiKan == i); int kk = kkGo.k.Count; if (kk - b - 2 > su || i is 1 or 5) { yield return Nul(kk - 4); Bo("빛깔", kkM.ToString() != s1 && kkumiKan == i); }
            if (i == 1) { s0 = kkM.ToString(); yield return Nul(b + Kku.Meori.Length); int k1 = kkM.kk; yield return Nul(b + Kku.Meori.Length); Bo("꽁지 켜고 끄기", k1 == 1 && kkM.kk == 0); }
        }
        yield return Nul(1); int at = kkGo.at; yield return Gl(UnityEngine.InputSystem.Key.D); Bo("D로 옮기기", kkGo.at != at); int h0 = kkM.mh; yield return Gl(UnityEngine.InputSystem.Key.S); yield return Gl(UnityEngine.InputSystem.Key.Space); Bo("Space로 고르기", kkM.mh != h0); yield return Nul(kkGo.k.Count - 2); Bo("아무거나", true); string z = kkM.ToString(); yield return Nul(kkGo.k.Count - 1); yield return N(60); Bo("다 됐다", !kkumi && Moseup.Nae.ToString() == z); Note($"[꾸미기 손] 끝, 안 된 것 {teul}"); kkM = null; kkumiMa = false;
    }
    // 시험. 방장이 동네에서 갈아입고 손님은 그걸 봄. 갈아입은 다음 한 바퀴 걸어 봄
    IEnumerator KkumiSiheom()
    {
        yield return new WaitForSeconds(6); Note($"[꾸미기] {Jeonseon.Na} 열 수 있나 {KkumiDoe} 내 것 {Moseup.Nae}"); if (Jeonseon.Na > 0) { for (int i = 0; i < 40; i++) { foreach (var n in nam.Values) if (n.b) { var h = n.b.transform.position; var d = Ground(boy.cam.transform.position - h).normalized; if (d.sqrMagnitude < .1f) d = Vector3.forward; eye.Fix(h + d * 2.3f + Vector3.up * 1.05f, h + Vector3.up * .72f, 40); if (i % 8 == 0) Note($"[꾸미기] 보이는 것 {n.mos} 붙은 것 {n.b.GetComponentsInChildren<MeshRenderer>().Length}"); } yield return new WaitForSeconds(1); } yield break; }
        yield return KkumiAn(); Note($"[꾸미기] 갈아입음 {Moseup.Nae} 풀림 {free} 바쁨 {boy.walk.busy}"); var p0 = me.transform.position; eye.Free(); for (int i = 0; i < 4; i++) { var to = p0 + Quaternion.Euler(0, 90 * i, 0) * Vector3.forward * 2.2f; Lock(); me.Go(Gil.Near(to), null); for (float t = 0; t < 2.4f && me.Going; t += Time.deltaTime) yield return null; } Free(); Note("[꾸미기] 끝");
    }
    static string outK => System.Environment.GetCommandLineArgs() is var a && System.Array.IndexOf(a, "-iyagi") is var i && i >= 0 ? a[i + 1] : ".";
#endif
    RenderTexture KkumiEol(int mo)
    {
        if (kkEol.TryGetValue(mo, out var rt)) return rt; kkEol[mo] = rt = KkumiRt(); var b = Spawn(Moseup.Mo[mo], "얼굴"); if (!b) return rt; b.Put(kkumiAt + Vector3.down * 30, 0); KkumiBal(b);
#if EOL
        EolJjik.Jjik(b, rt, -14, .135f, 1.5f, 19);
#endif
        Off(b); return rt;
    }
}
