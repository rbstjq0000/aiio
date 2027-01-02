using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 화면에 뜨는 글. 물건 위 E 표시, 아래쪽 조작 안내, 말풍선
public class Talk : MonoBehaviour
{
    public Sprite bubble, key, tail; public TMP_FontAsset font;
    static readonly Color Ink = new Color32(51, 34, 31, 255);
    RectTransform root; Camera cam; Row mark, hint; Say[] says; bool marked, marked_; public float roof = 24, left, right; public bool low;   // 화면을 봐야 할 때는 혼잣말을 아래로 내림

    // 글쇠 그림이랑 낱말이 한 줄로 늘어선 종이
    class Row
    {
        public RectTransform r; public CanvasGroup g; public float want, show; public string now = ""; public bool sara; readonly Talk t; readonly float size;
        public Row(Talk t, string n, float size) { this.t = t; this.size = size; r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(t.root, false); g = r.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; }

        public void Set(params string[] kv)
        {
            var s = string.Join("|", kv) + Pad.Name("E"); if (s == now) return; now = s;
            for (int i = r.childCount - 1; i >= 0; i--) Destroy(r.GetChild(i).gameObject);
            float x = size * .55f;
            for (int i = 0; i + 1 < kv.Length; i += 2)
            {
                var name = Pad.Name(kv[i]);
                if (name != "")
                {
                    var k = t.Pic("글쇠", t.key, r); var w = t.Word(name, k, size * .74f); float kw = Mathf.Max(size * 1.36f, w.preferredWidth + size * .8f);
                    Put(k, x, kw, size * 1.36f); w.rectTransform.anchorMin = Vector2.zero; w.rectTransform.anchorMax = Vector2.one; w.rectTransform.offsetMin = new Vector2(0, size * .10f); w.rectTransform.offsetMax = Vector2.zero; x += kw + size * .34f;
                }
                var q = Geul.Hin(t.Word(kv[i + 1], r, size)); Put(q.rectTransform, x, q.preferredWidth + 2, size * 1.5f); x += q.preferredWidth + size * .85f;
            }
            r.sizeDelta = new Vector2(x - size * .20f, size * 2.0f);
        }

        static void Put(RectTransform q, float x, float w, float h) { q.anchorMin = q.anchorMax = q.pivot = new Vector2(0, .5f); q.anchoredPosition = new Vector2(x, 0); q.sizeDelta = new Vector2(w, h); }

        public void Tick(float dt) { show = Mathf.MoveTowards(show, sara && want > 0 ? Geul.Annae(now) : want, dt * (sara ? 4 : 7)); g.alpha = show; float s = Mathf.LerpUnclamped(.8f, 1, Pop(show)); r.localScale = new Vector3(s, s, 1); }
    }

    class Say { public RectTransform r, tail; public CanvasGroup g; public TextMeshProUGUI w; public Transform who; public float left, show; public bool alone; }

    static float Pop(float u) { u = Mathf.Clamp01(u) - 1; return 1 + u * u * (2.7f * u + 1.7f); }

    void Awake()
    {
        var c = gameObject.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 10;
        var s = gameObject.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; root = (RectTransform)transform;
        mark = new Row(this, "표시", Geul.Bo); hint = new Row(this, "안내", Geul.Bo) { sara = true }; hint.r.anchorMin = hint.r.anchorMax = new Vector2(.5f, 0); hint.r.pivot = new Vector2(.5f, 0); hint.r.anchoredPosition = new Vector2(0, 46);
        says = new Say[2];
        for (int i = 0; i < 2; i++)
        {
            var q = new Say { r = Paper("말풍선", root) }; q.r.pivot = new Vector2(.5f, 0); q.g = q.r.gameObject.AddComponent<CanvasGroup>(); q.g.alpha = 0;
            q.tail = Pic("꼬리", tail, q.r); q.tail.anchorMin = q.tail.anchorMax = new Vector2(.5f, 0); q.tail.pivot = new Vector2(.4f, 1); q.tail.sizeDelta = new Vector2(44, 37); q.tail.anchoredPosition = new Vector2(0, 7);
            q.w = Word("", q.r, 34); q.w.textWrappingMode = TextWrappingModes.Normal; var t = q.w.rectTransform; t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = new Vector2(34, 16); t.offsetMax = new Vector2(-34, -16); q.w.alignment = TextAlignmentOptions.Center; says[i] = q;
        }
    }

    RectTransform Pic(string n, Sprite s, Transform p) { var i = new GameObject(n).AddComponent<Image>(); i.transform.SetParent(p, false); i.sprite = s; i.raycastTarget = false; return i.rectTransform; }
    RectTransform Paper(string n, Transform p) { var r = Pic(n, bubble, p); var i = r.GetComponent<Image>(); i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; return r; }
    TextMeshProUGUI Word(string s, Transform p, float size) { var w = new GameObject("글").AddComponent<TextMeshProUGUI>(); w.transform.SetParent(p, false); w.font = font; w.fontSize = size; w.color = Ink; w.text = s; w.raycastTarget = false; w.textWrappingMode = TextWrappingModes.NoWrap; w.alignment = TextAlignmentOptions.Center; return w; }

    // 세계 자리를 화면 자리로. 뒤에 있으면 false
    bool On(Vector3 at, out Vector2 p) { if (!cam) cam = Camera.main; var v = cam.WorldToViewportPoint(at); var s = root.rect.size; p = new Vector2((v.x - .5f) * s.x, (v.y - .5f) * s.y); return v.z > .05f; }

    [System.NonSerialized] public float mit;      // 아래 안내 글이랑 안 포개지게 표시를 이만큼 위로(화면 밑에서)
    // 이번 화면에 물건 위에 표시를 띄움. 안 부르면 사라짐
    public static int markF; public static string markK = "";      // 마지막으로 띄운 표시. 시험 손이 봄
    public void Mark(Vector3 at, string k, string word)
    {
        Jeok("표시", k + " " + word); markF = Time.frameCount; markK = k; if (!On(at, out var p)) return;
        mark.Set(k, word); if (Mathf.Abs(p.x) < 460) p.y = Mathf.Max(p.y, -root.rect.height / 2 + mit); mark.r.anchoredPosition = p + Vector2.up * Mathf.Sin(Time.time * 3) * 3; marked = true;
    }

    // 가는 데 이름표. 멀리서도 저기가 어딘지 보임. 다가가서 E 표시가 뜨면 비켜 줌. 매 장 부르고, 안 부르면 사라짐
    class Pyo_ { public RectTransform r; public CanvasGroup g; public float want, show, bom; public bool gari; public TextMeshProUGUI w; } readonly Dictionary<string, Pyo_> pyos = new Dictionary<string, Pyo_>();
    // 머리 위 숫자. 글이 자꾸 바뀌는 것이라 이름 말고 key로 하나만 두고 고쳐 씀. k는 크기
    public void Su(string key, Vector3 at, string text, Color c, float k = 1)
    {
        if (text == "" || !On(at, out var p)) return; if (!pyos.TryGetValue(key, out var q)) { q = new Pyo_ { r = new GameObject("숫자", typeof(RectTransform)).GetComponent<RectTransform>() }; q.r.SetParent(root, false); q.r.SetAsFirstSibling(); q.g = q.r.gameObject.AddComponent<CanvasGroup>(); q.g.alpha = 0; q.w = Geul.Hin(Word(text, q.r, Geul.Bo)); q.w.rectTransform.anchorMin = Vector2.zero; q.w.rectTransform.anchorMax = Vector2.one; q.w.rectTransform.offsetMin = q.w.rectTransform.offsetMax = Vector2.zero; q.r.sizeDelta = new Vector2(260, 52); pyos[key] = q; }
        if (q.w.text != text) q.w.text = text; q.w.color = c; q.want = .95f; q.r.anchoredPosition = p; float s = k * Mathf.Lerp(1.05f, .8f, Mathf.InverseLerp(6, 20, Vector3.Distance(cam.transform.position, at))); q.r.localScale = new Vector3(s, s, 1);
    }
    FollowCam fc; public void Pyo(Vector3 at, string name, bool jageun = false)
    {
        if (name == "" || !On(at, out var p)) return; if (!fc) fc = cam.GetComponent<FollowCam>(); if (fc && fc.enabled && fc.shooting) return; float far = Vector3.Distance(cam.transform.position, at); if (far > 34) return;
        if (!pyos.TryGetValue(name, out var q)) { q = new Pyo_ { r = new GameObject("이름표", typeof(RectTransform)).GetComponent<RectTransform>() }; q.r.SetParent(root, false); q.r.SetAsFirstSibling(); q.g = q.r.gameObject.AddComponent<CanvasGroup>(); q.g.alpha = 0; var w = Geul.Hin(Word(name, q.r, jageun ? Geul.Jag : Geul.Bo)); w.rectTransform.anchorMin = Vector2.zero; w.rectTransform.anchorMax = Vector2.one; w.rectTransform.offsetMin = w.rectTransform.offsetMax = Vector2.zero; q.r.sizeDelta = new Vector2(w.preferredWidth + 46, 52); pyos[name] = q; }
        if ((q.bom -= Real.Dt) <= 0) { q.bom = .2f; q.gari = Physics.Linecast(cam.transform.position, at, out var h, ~(1 << 4 | 1 << 8), QueryTriggerInteraction.Ignore) && h.distance < far - 1.2f && !h.collider.GetComponentInParent<FolkAnim>(); }
        q.want = q.gari ? 0 : Mathf.InverseLerp(34, 24, far) * .92f; q.r.anchoredPosition = p; float s = Mathf.Lerp(1, .72f, Mathf.InverseLerp(6, 26, far)); q.r.localScale = new Vector3(s, s, 1);
    }

    // 시험할 때 화면에 뜬 글을 차례대로 로그에 적음(-geul). 말투 볼 때 씀
    public static bool jeok; static readonly Dictionary<string, string> jeokWas = new Dictionary<string, string>();
    [System.Diagnostics.Conditional("MAKCHA_TEST")] public static void Jeok(string k, string s) { if (!jeok || jeokWas.TryGetValue(k, out var w) && w == s) return; jeokWas[k] = s; if (!string.IsNullOrEmpty(s)) Debug.Log($"[글] {Time.time:0.0} {k} {s.Replace("\n", " / ")}"); }

    public bool AnnaeOn => hint != null && hint.want > 0; public void Hint(params string[] kv) { Jeok("안내", string.Join(" | ", kv)); if (kv.Length > 0) hint.Set(kv); hint.want = kv.Length > 0 ? 1 : 0; }

    // 말풍선. alone이면 혼잣말이라 꼬리가 없음
    public void Tell(Transform who, string s, bool alone = false, bool tailed = false)
    {
        if (jeok) { var f_ = who ? who.GetComponentInParent<FolkAnim>() : null; jeokWas.Remove("말"); Jeok("말", $"<{(f_ ? f_.name : who ? who.name : "혼잣말")}> {s}"); } var q = says[alone ? 1 : 0]; q.who = who; q.alone = alone; q.left = 1.5f + s.Length * .085f; q.show = 0; q.w.text = s; q.w.fontSize = alone ? 30 : 34;
        var z = q.w.GetPreferredValues(s, 600, 0); q.r.sizeDelta = new Vector2(Mathf.Min(z.x, 600) + 72, z.y + 36); q.tail.gameObject.SetActive(!alone || tailed); if (tailed) { q.alone = false; q.left = 1.1f + s.Length * .07f; }
    }

    public void Hush() { foreach (var q in says) q.left = Mathf.Min(q.left, 0); }
    public bool Telling(bool alone) => says[alone ? 1 : 0].left > 0;
    public string Last { get { foreach (var q in says) if (q.left > 0) return q.w.text; return ""; } }

    // 가운데 큰 글씨가 떠 있는 동안 말풍선이 비켜 줄 너비(반쪽)
    [System.NonSerialized] public float part; float parted;
    // 화면에 안 나오는 사람 말풍선을 화면 한 자리에 붙임(가운데가 0). 칸 안에 얼굴만 따로 나올 때
    [System.NonSerialized] public Transform pinned; [System.NonSerialized] public Vector2 pinAt; public Vector2 Half => root.rect.size / 2;

    void LateUpdate()
    {
        parted = Mathf.MoveTowards(parted, part, Real.Dt * 2600);
        mark.want = marked ? 1 : 0; marked_ = marked; marked = false; mark.Tick(Time.deltaTime); hint.Tick(Time.deltaTime); if (Boot.Clean) mark.g.alpha = hint.g.alpha = 0;
        foreach (var q in pyos.Values) { q.show = Mathf.MoveTowards(q.show, marked_ ? q.want * .35f : q.want, Real.Dt * 4); q.want = 0; q.g.alpha = Boot.Clean ? 0 : q.show; } marked_ = false;
        foreach (var q in says)
        {
            q.left -= Time.deltaTime; q.show = Mathf.MoveTowards(q.show, q.left > 0 ? 1 : 0, Time.deltaTime * 6); q.g.alpha = q.show; if (!q.who) continue;
            bool on = On(q.who.position + Vector3.up * (q.alone ? .50f : .47f), out var p); if (pinned && q.who == pinned) { on = true; p = pinAt; } if (q.alone && low) p = new Vector2(0, -root.rect.height / 2 + 124); else if (!on) q.g.alpha = 0; float s = Mathf.LerpUnclamped(.7f, 1, Pop(q.show)); q.r.localScale = new Vector3(s, s, 1);
            // 화면 밖으로 안 나가게 밀어 넣음. 꼬리는 말한 사람 쪽에 남김
            var half = root.rect.size / 2; float w = q.r.sizeDelta.x / 2; float aside = p.x; if (parted > 1 && !q.alone && p.y > 120) aside = p.x < 0 ? Mathf.Min(p.x, -parted - w) : Mathf.Max(p.x, parted + w); float x = Mathf.Clamp(aside, -half.x + w + 24, half.x - w - 24), y = Mathf.Clamp(p.y + 34, -half.y + 60, half.y - q.r.sizeDelta.y - ((x < 0 ? x - w < left - half.x : x + w > half.x - right) ? roof : 24));
            if (Wallet.one && Wallet.one.Shown) { var wa = Wallet.one.Area(half); if (x + w > wa.xMin - 14) y = Mathf.Min(y, wa.yMin - 14 - q.r.sizeDelta.y); }      // 오른쪽 위 돈 글씨는 안 가림
            q.r.anchoredPosition = new Vector2(x, y); q.tail.anchoredPosition = new Vector2(Mathf.Clamp(p.x - x, -w + 50, w - 50), 7);
        }
    }
}
