using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 손짓 카드. 놀이를 처음 할 때 구석에 공책 종이가 한 장 붙고, 그림 마우스가 하는 짓을 되풀이해서 보여 줌
// 맨 위에 하는 법 두 줄(Gyu), 가운데 손짓 그림, 밑에 이름 하나. 말투는 닌텐도 놀이 설명처럼 "~하자! ~하면 승리!"(2026-12-30 사용자). 그대로 한 번 해 보면 선생님 동그라미가 쳐지고 시작함. 딴 단추를 안 눌러도 됨
// 이야기에서는 친구가 먼저 한 번 해 보임: Nugu("덕배 먼저")로 이름표를 붙이고, 그 애가 움직이는 동안 매 장 Mat(u)로 카드 속 마우스를 그 애 몸짓에 맞춤. 끝나면 Nugu("내 차례", true). 그림은 blender/sonpyo.py
public class Sibeom : MonoBehaviour
{
    // 길. u가 0~1일 때 마우스가 있는 자리(카드 안 점)랑 z가 1이면 누름
    public static readonly System.Func<float, Vector3> Kkeulgi = u => u < .22f ? new Vector3(0, 46, 0) : u < .62f ? new Vector3(0, Mathf.Lerp(46, -46, S(u, .28f, .58f)), 1) : new Vector3(0, Mathf.Lerp(-46, 46, S(u, .72f, .98f)), 0);      // 누르고 아래로
    public static readonly System.Func<float, Vector3> Wiro = u => u < .30f ? new Vector3(0, -46, u > .2f ? 1 : 0) : u < .50f ? new Vector3(0, Mathf.Lerp(-46, 50, S(u, .30f, .44f)), 1) : new Vector3(0, Mathf.Lerp(50, -46, S(u, .66f, .98f)), 0);      // 누르고 위로 휙
    public static readonly System.Func<float, Vector3> Wihwik = u => u < .28f ? new Vector3(0, -46, 0) : u < .50f ? new Vector3(0, Mathf.Lerp(-46, 50, S(u, .28f, .42f)), 0) : new Vector3(0, Mathf.Lerp(50, -46, S(u, .66f, .98f)), 0);      // 그냥 위로 휙
    public static readonly System.Func<float, Vector3> Araehwik = u => u < .28f ? new Vector3(0, 46, 0) : u < .50f ? new Vector3(0, Mathf.Lerp(46, -50, S(u, .28f, .42f)), 0) : new Vector3(0, Mathf.Lerp(-50, 46, S(u, .66f, .98f)), 0);
    public static readonly System.Func<float, Vector3> Jwau = u => new Vector3(74 * Mathf.Sin(u * 6.2832f), 0, 0);      // 왔다 갔다
    public static readonly System.Func<float, Vector3> Jwau2 = u => new Vector3(70 * Mathf.Sin(u * 12.5664f), 0, 1);      // 누르고 문지르기
    public static readonly System.Func<float, Vector3> Dolli = u => new Vector3(52 * Mathf.Cos(u * 6.2832f), 52 * Mathf.Sin(u * 6.2832f), 1);      // 누르고 돌리기
    public static readonly System.Func<float, Vector3> Tok = u => new Vector3(0, 0, u > .4f && u < .56f ? 1 : 0);      // 톡
    static float S(float u, float a, float b) { u = Mathf.Clamp01((u - a) / (b - a)); return u * u * (3 - 2 * u); }

    // 선 하나. 색연필처럼 도톰하게
    class Seon : MaskableGraphic { public readonly List<Vector2> p = new List<Vector2>(); public float w = 9; protected override void OnPopulateMesh(VertexHelper h) { h.Clear(); for (int i = 0; i < p.Count; i++) { var d = (p[Mathf.Min(i + 1, p.Count - 1)] - p[Mathf.Max(0, i - 1)]).normalized; var n = new Vector2(-d.y, d.x) * w * .5f; h.AddVert(p[i] - n, color, Vector2.zero); h.AddVert(p[i] + n, color, Vector2.zero); if (i > 0) { int k = i * 2; h.AddTriangle(k - 2, k - 1, k + 1); h.AddTriangle(k - 2, k + 1, k); } } } }

    static readonly HashSet<string> bon = new HashSet<string>(); public static bool Cheoeum(string n) => !bon.Contains(n) && (Purse.memo || PlayerPrefs.GetInt("손짓_" + n, 0) == 0); public static void Bwatda(string n) { bon.Add(n); if (!Purse.memo) PlayerPrefs.SetInt("손짓_" + n, 1); }
    RectTransform card, bon_, mau, kko; RawImage im; Image dong; Seon line; System.Func<float, Vector3> gil; float sec, t, show, jal = -1; string name_; Texture up, dn; CanvasGroup g; Vector2 home; public bool Kkeut => jal >= 0;

    // 하는 법. 글은 Resources/Malssi/하는법.txt에 다 모아 둠. { 뭘 하자!, 어떻게 되면 승리!, 손짓 이름, 놀이 이름 }. 여기 있으면 Pyeo에 준 글 대신 이걸 씀
    static Dictionary<string, string[]> gyu_; public static Dictionary<string, string[]> Gyu { get { if (gyu_ == null) { gyu_ = new Dictionary<string, string[]>(); foreach (var r in Malssi.Geul("하는법").Split('\n')) { var q = r.Trim('\r').Split('\t'); if (q.Length >= 5 && q[0][0] != '#') gyu_[q[0]] = new[] { q[2], q[3], q[4], q[1] }; } } return gyu_; } }
    public static string jigeum;      // 지금 하는 놀이. 멈춤 창이 하는 법을 다시 보여 줄 때 봄
    // 손짓 그림 없이 두 줄만 적은 쪽지. 아직 카드가 없는 놀이는 처음 할 때 이걸 띄움. 놀이가 제 카드를 펴면 안 뜸
    public static string foe = "덕배"; public static Sibeom Jjokji(Hud h, string name, float sec = 5.5f, string foe_ = "덕배") { foe = foe_ ?? "덕배"; return Jjok_(h.font, h.paper, name, sec); } public static Sibeom Jjokji(TMP_FontAsset f, Sprite p, string name, float sec = 5.5f) { foe = "덕배"; return Jjok_(f, p, name, sec); } public static Sibeom Jjokji(Talk t, string name, float sec = 5.5f) { foe = "덕배"; return Jjok_(t.font, t.bubble, name, sec); }
    // 표에는 상대가 다 덕배로 적혀 있음. 지혜나 보라랑 할 땐 그 이름으로 바꿔서 보여 줌
    public static string[] Pyo(string name) { if (name == null || !Gyu.TryGetValue(name, out var r)) return null; if (foe == "덕배" || foe == "나") return r; r = (string[])r.Clone(); for (int i = 0; i < 2; i++) r[i] = r[i].Replace("덕배", Malssi.I(foe)); return r; }
    // 제 카드를 따로 펴는 놀이. 여기 있으면 쪽지는 안 띄우고 멈춤 창에서 볼 이름만 적어 둠
    static readonly Dictionary<string, string> Ttan = new Dictionary<string, string> { { "Gwaja", "과자" }, { "Bak", "박" }, { "Ieo", "이어" }, { "Sonnim", "엄마 찾기" }, { "Ddak", "딱지" } };
    static Sibeom Jjok_(TMP_FontAsset f, Sprite p, string name, float sec) { if (Ttan.TryGetValue(name, out var tt)) { jigeum = tt; return null; } if (!Gyu.ContainsKey(name)) return null; if (han && han.jal < 0) return null; jigeum = name; if (!Cheoeum(name)) return null; var m = Pyeo_(f, p, name, null, null, null, sec, false); m.ttae = sec; return m; }
    // 놀이가 끝났음. 카드가 남아 있으면 떼고, 멈춤 창에서도 뺌
    public static void Da() { if (han) han.Chiwo(); jigeum = null; foe = "덕배"; }
    float ttae = -1;
    RectTransform tag_; TextMeshProUGUI tagT; Image tagI; float tagP; int mat; TMP_FontAsset font_; Sprite paper_;
    // 누구 차례인지 이름표. na면 나(빨강), 아니면 친구(파랑)
    public void Nugu(string s, bool na = false)
    {
        if (!tag_) { tag_ = new GameObject("이름표", typeof(RectTransform)).GetComponent<RectTransform>(); tag_.SetParent(card, false); tag_.anchorMin = tag_.anchorMax = new Vector2(0, 1); tag_.anchoredPosition = new Vector2(78, 14); tag_.localRotation = Quaternion.Euler(0, 0, 5); tagI = tag_.gameObject.AddComponent<Image>(); tagI.sprite = paper_; tagI.type = Image.Type.Sliced; tagI.raycastTarget = false; var o = new GameObject("글", typeof(RectTransform)); o.transform.SetParent(tag_, false); tagT = o.AddComponent<TextMeshProUGUI>(); tagT.font = font_; tagT.fontSize = 32; tagT.color = Color.white; tagT.alignment = TextAlignmentOptions.Center; tagT.textWrappingMode = TextWrappingModes.NoWrap; tagT.raycastTarget = false; }
        tagT.text = s; tagT.rectTransform.sizeDelta = new Vector2(400, 50); tag_.sizeDelta = new Vector2(tagT.preferredWidth + 46, 58); tagI.color = na ? new Color32(222, 72, 52, 255) : new Color32(58, 112, 184, 255); tagP = 1;
    }
    // 카드 속 마우스를 이 자리(0~1)에 둠. 매 장 부르는 동안만. 안 부르면 저 혼자 되풀이함
    public void Mat(float u) { t = Mathf.Clamp01(u) * .999f; mat = 2; }
    public System.Func<float, Vector3> Gil_ => gil;

    // 카드 펴기. a는 큰 글, b는 작은 글, right면 오른쪽 구석
    public static Sibeom Pyeo(Hud h, string name, string a, string b, System.Func<float, Vector3> gil, float sec = 2, bool right = false) => Pyeo_(h.font, h.paper, name, a, b, gil, sec, right);
    // 점수판이 없는 데(장난감, 작은 물건)서는 말풍선 글꼴이랑 종이를 빌림
    public static Sibeom Pyeo(Talk t, string name, string a, string b, System.Func<float, Vector3> gil, float sec = 2, bool right = false) => Pyeo_(t.font, t.bubble, name, a, b, gil, sec, right);
    static Sibeom han;      // 한 번에 한 장만
    static Sibeom Pyeo_(TMP_FontAsset font, Sprite paper, string name, string a, string b, System.Func<float, Vector3> gil, float sec, bool right)
    {
        if (han && han.jal < 0) Destroy(han.gameObject); jigeum = name; var o = new GameObject("손짓 카드"); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 11; var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; var m = o.AddComponent<Sibeom>(); han = m; m.name_ = name; m.gil = gil; m.sec = sec; m.font_ = font; m.paper_ = paper; var gyu = Pyo(name); float dh = 0, bk = 1; if (gyu != null) { a = gyu[2]; b = ""; dh = 148; bk = gil == null ? 0 : .80f; } m.g = o.AddComponent<CanvasGroup>(); m.g.alpha = 0;
        RectTransform R(string n, Transform p, Vector2 at, Vector2 size) { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(p, false); r.sizeDelta = size; r.anchoredPosition = at; return r; }
        TextMeshProUGUI W(string t, float size, float y, Color32 k) { var w = R("글", m.bon_, new Vector2(0, y), new Vector2(560, size * 1.5f)).gameObject.AddComponent<TextMeshProUGUI>(); w.font = font; w.text = t; w.fontSize = size; w.color = k; w.alignment = TextAlignmentOptions.Center; w.textWrappingMode = TextWrappingModes.NoWrap; w.raycastTarget = false; return w; }
        m.card = R("카드", o.transform, Vector2.zero, new Vector2(400, 430 * bk + dh)); m.bon_ = R("속", m.card, Vector2.zero, new Vector2(400, 430)); m.bon_.anchorMin = m.bon_.anchorMax = m.bon_.pivot = new Vector2(.5f, 0); m.bon_.localScale = Vector3.one * bk; m.card.anchorMin = m.card.anchorMax = m.card.pivot = new Vector2(right ? 1 : 0, 0); m.home = new Vector2(right ? -58 : 58, 58); var i = m.card.gameObject.AddComponent<Image>(); i.sprite = paper; i.type = Image.Type.Sliced; i.raycastTarget = false; m.card.localRotation = Quaternion.Euler(0, 0, right ? -2.2f : 2.2f);
        var t1 = W(a, 40, string.IsNullOrEmpty(b) ? -158 : -136, new Color32(51, 34, 31, 255)); float wide = t1.preferredWidth; if (!string.IsNullOrEmpty(b)) wide = Mathf.Max(wide, W(b, 34, -184, new Color32(214, 74, 46, 255)).preferredWidth); foreach (RectTransform q in m.bon_) q.anchorMin = q.anchorMax = new Vector2(.5f, .5f);
        if (dh > 0)
        {
            wide *= bk; TextMeshProUGUI Jul(string s_, float y_) { var w = W(s_, 38, 0, new Color32(40, 28, 26, 255)); w.transform.SetParent(m.card, false); w.rectTransform.anchorMin = w.rectTransform.anchorMax = new Vector2(.5f, 1); w.rectTransform.anchoredPosition = new Vector2(0, y_); wide = Mathf.Max(wide, w.preferredWidth); return w; }
            var hi = R("형광펜", m.card, new Vector2(0, -108), new Vector2(100, 24)); hi.anchorMin = hi.anchorMax = new Vector2(.5f, 1); var hc = hi.gameObject.AddComponent<Image>(); hc.color = new Color32(255, 222, 74, 225); hc.raycastTarget = false; hi.localRotation = Quaternion.Euler(0, 0, -.6f);
            Jul(gyu[0], -50); var g2 = Jul(System.Text.RegularExpressions.Regex.Replace(gyu[1], @"(\S+!)$", "<color=#D9402A>$1</color>"), -98); hi.sizeDelta = new Vector2(g2.preferredWidth + 24, 24);
            if (gil != null) { var sn = R("줄", m.card, new Vector2(0, -142), new Vector2(100, 3)); sn.anchorMin = new Vector2(.08f, 1); sn.anchorMax = new Vector2(.92f, 1); sn.sizeDelta = new Vector2(0, 3); var sc = sn.gameObject.AddComponent<Image>(); sc.color = new Color32(196, 172, 140, 150); sc.raycastTarget = false; }
        }
        m.card.sizeDelta = new Vector2(Mathf.Max(350, wide + 70), 430 * bk + dh);
        if (gil == null) { m.bon_.gameObject.SetActive(false); m.Update(); return m; }
        var ln = R("길", m.bon_, new Vector2(0, 52), new Vector2(10, 10)); ln.anchorMin = ln.anchorMax = new Vector2(.5f, .5f); m.line = ln.gameObject.AddComponent<Seon>(); m.line.color = new Color32(234, 90, 58, 200); m.line.raycastTarget = false; m.kko = R("화살촉", m.line.transform, Vector2.zero, new Vector2(44, 44)); m.kko.gameObject.AddComponent<RawImage>().texture = Geurim.Get("Sibeom/kko");
        bool pad = Pad.Name("E") != "E"; m.up = Geurim.Get(pad ? "Sibeom/paeK" : "Sibeom/mau"); m.dn = pad ? m.up : Geurim.Get("Sibeom/mauL"); if (pad) { var ba = R("스틱", m.line.transform, Vector2.zero, new Vector2(230, 230)); ba.gameObject.AddComponent<RawImage>().texture = Geurim.Get("Sibeom/pae"); ba.SetAsFirstSibling(); }
        m.mau = R("마우스", m.line.transform, Vector2.zero, pad ? new Vector2(190, 190) : new Vector2(144, 240)); m.im = m.mau.gameObject.AddComponent<RawImage>(); m.im.texture = m.up; m.im.raycastTarget = false;
        var tx = Geurim.Get("Sibeom/dong"); m.dong = R("동그라미", m.bon_, new Vector2(0, 40), new Vector2(390, 340)).gameObject.AddComponent<Image>(); if (tx) m.dong.sprite = Sprite.Create(tx, new Rect(0, 0, tx.width, tx.height), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect); m.dong.type = Image.Type.Filled; m.dong.fillMethod = Image.FillMethod.Radial360; m.dong.fillOrigin = (int)Image.Origin360.Top; m.dong.fillClockwise = true; m.dong.fillAmount = 0; m.dong.raycastTarget = false; m.dong.rectTransform.anchorMin = m.dong.rectTransform.anchorMax = new Vector2(.5f, .5f);
        m.Gil(); m.Update(); return m;
    }
    // 누르고 가는 길만 선으로. 누르는 데가 없으면 빠른 데
    void Gil()
    {
        var p = new List<Vector2>(); bool any = false; for (int i = 0; i <= 80; i++) any |= gil(i / 80f).z > .5f; float top = 0; for (int i = 1; i <= 80; i++) top = Mathf.Max(top, ((Vector2)(gil(i / 80f) - gil((i - 1) / 80f))).magnitude); bool on = false; int best = 0; List<Vector2> run = null;
        for (int i = 0; i <= 80; i++) { var q = gil(i / 80f); bool k = any ? q.z > .5f : i > 0 && ((Vector2)(q - gil((i - 1) / 80f))).magnitude > top * .5f; if (k) { if (!on) run = new List<Vector2>(); if (run.Count == 0 || (run[run.Count - 1] - (Vector2)q).magnitude > 1.5f) run.Add(q); } if (on && (!k || i == 80) && run.Count > best) { best = run.Count; p = run; } on = k; }
        if (gil == Jwau || gil == Jwau2) { for (int i = -8; i <= 8; i++) line.p.Add(new Vector2(i * 12, -122)); kko.anchoredPosition = new Vector2(106, -122); kko.localRotation = Quaternion.Euler(0, 0, -90); var k2 = Instantiate(kko, kko.parent); k2.anchoredPosition = new Vector2(-106, -122); k2.localRotation = Quaternion.Euler(0, 0, 90); line.SetVerticesDirty(); return; }
        // 마우스 그림에 가려지니 옆으로 비켜서 그림
        if (p.Count > 2) { bool ver = Mathf.Abs(p[p.Count - 1].y - p[0].y) > Mathf.Abs(p[p.Count - 1].x - p[0].x) * 1.5f, ring = (p[p.Count - 1] - p[0]).magnitude < 30; var off = ring ? Vector2.zero : ver ? new Vector2(116, -14) : new Vector2(0, -122); for (int i = 0; i < p.Count; i++) p[i] = ring ? p[i] * 2.3f : p[i] * 1.35f + off; line.p.AddRange(p); var d = p[p.Count - 1] - p[Mathf.Max(0, p.Count - 4)]; kko.anchoredPosition = p[p.Count - 1] + d.normalized * 12; kko.localRotation = Quaternion.Euler(0, 0, Vector2.SignedAngle(Vector2.up, d)); } else kko.gameObject.SetActive(false); line.SetVerticesDirty();
    }
    // 잘했음. 동그라미 치고 떼어 냄
    public void Jal() { if (jal >= 0) return; jal = 0; Bwatda(name_); Sfx.Play(Ear, Ding, .5f); }
    public void Chiwo() { if (jal < 0) jal = 1; }
    AudioSource ear_; AudioSource Ear { get { if (!ear_) { ear_ = gameObject.AddComponent<AudioSource>(); ear_.playOnAwake = false; ear_.spatialBlend = 0; } return ear_; } }
    static AudioClip Ding => Sfx.New("딩동댕", .95f, (t, r) => { float s = 0; for (int i = 0; i < 3; i++) { float u = t - i * .13f; if (u < 0) continue; float f = i == 0 ? 784 : i == 1 ? 988 : 1318; s += (Mathf.Sin(6.2832f * f * u) * .30f + Mathf.Sin(6.2832f * f * 2.76f * u) * .06f * Mathf.Exp(-u * 14)) * Mathf.Exp(-u * 5.5f); } return s; });

    void Update()
    {
        float dt = Real.Dt; if (ttae > 0 && (ttae -= dt) <= 0) { Bwatda(name_); Chiwo(); } if (mat > 0) mat--; else t += dt / sec; if (t > 1) t -= 1; if (tag_) { tagP = Mathf.MoveTowards(tagP, 0, dt * 4); tag_.localScale = Vector3.one * (1 + .45f * tagP * tagP); } if (gil != null) { var q = gil(t); mau.anchoredPosition = q; im.texture = q.z > .5f ? dn : up; mau.localScale = Vector3.one * (q.z > .5f ? .96f : 1); } if (jal < 0) show = Mathf.MoveTowards(show, 1, dt * 3.4f); else { jal += dt; if (dong) dong.fillAmount = Mathf.Clamp01(jal / .26f); if (jal > .72f) show = Mathf.MoveTowards(show, 0, dt * 4); if (show <= 0) { Destroy(gameObject); return; } }
        float u = Mathf.Clamp01(show) - 1, e = 1 + u * u * (2.7f * u + 1.7f); g.alpha = Mathf.Clamp01(show * 2.2f); card.anchoredPosition = home + new Vector2(0, (1 - e) * -170);
    }
}
