using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 이야기 화면. 말풍선 여럿(화면 밖이면 가장자리에 붙음), 까만 화면 글, 할 일 쪽지, 날짜, 고르기, 돈통, 어두워지기
public class IyUi : MonoBehaviour
{
    public static readonly Color Ink = new Color32(51, 34, 31, 255), Soft = new Color32(134, 92, 70, 255), Red = new Color32(200, 60, 44, 255), Milk = new Color32(255, 247, 226, 255);
    public RectTransform root; public Vector2 Half => root.rect.size / 2; Image dark; CanvasGroup darkG; TMP_FontAsset font; IyArt art; float darkNow, darkTo, darkV = 3; public bool Black => darkTo > .5f; public float DarkNow => darkNow;

    public static IyUi Make(Transform up)
    {
        var o = new GameObject("이야기 화면", typeof(RectTransform)); o.transform.SetParent(up, false); return o.AddComponent<IyUi>();
    }
    void Awake()
    {
        art = IyArt.One; font = art.font; root = Canvas_(gameObject, 30);
        for (int i = 0; i < says.Length; i++) says[i] = new Say(this); todo = new Todo(this); box = new Money(this); gwon = new Money(this, "공책", "권", 1); sae = new Money(this, "흰머리", "개", 1);
        var d = new GameObject("어둠", typeof(RectTransform)); d.transform.SetParent(transform, false); Fill((RectTransform)d.transform); darkG = d.AddComponent<CanvasGroup>(); darkG.alpha = 0; dark = Pic("까만", null, d.transform).GetComponent<Image>(); dark.color = new Color32(14, 10, 11, 255); Fill(dark.rectTransform);
        lines = new GameObject("글들", typeof(RectTransform)).AddComponent<CanvasGroup>(); lines.transform.SetParent(transform, false); Fill((RectTransform)lines.transform);
    }
    public static RectTransform Canvas_(GameObject o, int order) { var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order; var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; return (RectTransform)o.transform; }
    public static void Fill(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
    public RectTransform Pic(string n, Sprite s, Transform p) { var i = new GameObject(n).AddComponent<Image>(); i.transform.SetParent(p, false); i.sprite = s; i.raycastTarget = false; if (s && s.border != Vector4.zero) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; } return i.rectTransform; }
    [System.NonSerialized] public RectTransform dodge;      // 말풍선이 피할 딱지
    // 글씨 뒤에 말풍선 종이를 깐 작은 딱지. 시계나 +500 같은 것
    public RectTransform Chip(string s, float size, Color c, out TextMeshProUGUI w) { var r = Pic("딱지", art.bubble, root); w = Word(s, r, size, c); Fill(w.rectTransform); var z = w.GetPreferredValues(s); r.sizeDelta = new Vector2(z.x + 48, z.y + 20); return r; }
    public TextMeshProUGUI Word(string s, Transform p, float size, Color c, TextAlignmentOptions al = TextAlignmentOptions.Center) { var w = new GameObject("글").AddComponent<TextMeshProUGUI>(); w.transform.SetParent(p, false); w.font = font; w.fontSize = size; w.color = c; w.text = s; w.raycastTarget = false; w.textWrappingMode = TextWrappingModes.NoWrap; w.alignment = al; return w; }
    static float Pop(float u) { u = Mathf.Clamp01(u) - 1; return 1 + u * u * (2.7f * u + 1.7f); }

    // ── 말풍선 ──
    public class Say
    {
        readonly IyUi u; public RectTransform r, tail; public CanvasGroup g; public TextMeshProUGUI w, tag; public Transform who; public Vector3 at; public float left, show, born; public int kind; public float up = .47f, garim; public int side;      // kind 0 보통, 1 속마음, 2 작게, 3 크게, 4 전화, 5 화면 자리
        public Say(IyUi u) { this.u = u; r = u.Pic("말풍선", u.art.bubble, u.root); r.pivot = new Vector2(.5f, 0); g = r.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; tail = u.Pic("꼬리", u.art.tail, r); tail.anchorMin = tail.anchorMax = new Vector2(.5f, 0); tail.pivot = new Vector2(.4f, 1); tail.sizeDelta = new Vector2(44, 37); tail.anchoredPosition = new Vector2(0, 7); w = u.Word("", r, 36, Ink); w.textWrappingMode = TextWrappingModes.Normal; Fill(w.rectTransform); w.rectTransform.offsetMin = new Vector2(32, 15); w.rectTransform.offsetMax = new Vector2(-32, -15); tag = u.Word("", r, 24, Soft); tag.rectTransform.anchorMin = tag.rectTransform.anchorMax = new Vector2(0, 1); tag.rectTransform.pivot = new Vector2(0, 0); tag.alignment = TextAlignmentOptions.BottomLeft; tag.rectTransform.sizeDelta = new Vector2(300, 30); tag.rectTransform.anchoredPosition = new Vector2(24, 2); }
        public void Set(Transform who, Vector3 at, string s, int kind, float sec, string name)
        {
            this.who = who; this.at = at; this.kind = kind; side = 0; garim = 0; left = sec; born = Time.unscaledTime; show = 0; if (name != "") s = $"<size=64%><color=#a0714f>{name}</color></size>\n{s}"; w.text = s; w.fontSize = (kind == 3 ? 42 : kind == 2 ? 29 : kind == 1 ? 33 : 36) * Seoljeong.geul; w.fontStyle = FontStyles.Normal; float wide = (kind == 3 ? 620 : kind == 5 ? 760 : 560) * Mathf.Sqrt(Seoljeong.geul); var z = w.GetPreferredValues(s, wide, 0); r.sizeDelta = new Vector2(Mathf.Min(z.x, wide) + 68, z.y + 34); tail.gameObject.SetActive(kind is 0 or 2 or 3); r.GetComponent<Image>().color = kind == 1 ? new Color(1, 1, 1, .86f) : kind == 4 ? new Color(.90f, .96f, 1) : Color.white; tag.gameObject.SetActive(false);
        }
    }
    readonly Say[] says = new Say[5]; readonly List<Rect> put = new List<Rect>(); Camera cam;
    public Say Tell(Transform who, string s, int kind, float sec, string name = "", Vector3 at = default)
    {
        Talk.Jeok("말", $"<{(who && who.GetComponentInParent<FolkAnim>() is FolkAnim f_ && f_ ? f_.name : name)}> {s}"); Say q = null; foreach (var x in says) if ((x.left > 0 || x.show > .01f) && x.who == who && (who || x.at == at)) q = x; if (q == null) foreach (var x in says) if (x.left <= 0 && x.show <= .01f) { q = x; break; } if (q == null) { q = says[0]; foreach (var x in says) if (x.left < q.left) q = x; } q.Set(who, at, s, kind, sec, name); return q;
    }
    public void Hush(float keep = 0) { foreach (var q in says) q.left = Mathf.Min(q.left, keep); }
    public void Butjap() { foreach (var q in says) if (q.left > 0) q.left = Mathf.Max(q.left, .25f); }      // 눌러서 넘기기일 때 떠 있는 말을 안 지움
    public bool Talking { get { foreach (var q in says) if (q.left > .05f) return true; return false; } }
    bool On(Vector3 p, out Vector2 o) { if (!cam || !cam.isActiveAndEnabled) cam = Camera.main; if (!cam) { o = default; return false; } var v = cam.WorldToViewportPoint(p); var s = root.rect.size; if (v.z < .05f) { v.x = v.x < .5f ? 1.2f : -.2f; v.y = .35f; o = new Vector2((v.x - .5f) * s.x, (v.y - .5f) * s.y); return false; } o = new Vector2((v.x - .5f) * s.x, (v.y - .5f) * s.y); return true; }
    [System.NonSerialized] public float low, high;      // 아래랑 위에서 말풍선이 못 들어가는 만큼
    [System.NonSerialized] public Transform aside;     // 오락기 앞에 앉은 애. 머리 위가 게임 화면이라 말풍선을 왼쪽 옆에 띄움
    // ── 말풍선이 얼굴 피하기 ── 머리 위가 먼저. 남의 얼굴이나 제 얼굴이 걸리면 옆으로 밀고, 그래도 걸리면 머리 옆에 붙임
    readonly List<(Transform who, Vector2 c, float r, float k)> eol = new List<(Transform, Vector2, float, float)>(); static readonly float[] Silta = { 0, 0, .05f, .05f, .10f, .10f, .24f, .24f }; Vector3 camP, camF; public static float pungT, garimT, garimT0;
    void Eolgul()
    {
        eol.Clear(); if (!cam) return; var half = Half; bool cut = (cam.transform.position - camP).sqrMagnitude > .16f || Vector3.Dot(cam.transform.forward, camF) < .97f; camP = cam.transform.position; camF = cam.transform.forward; if (cut) foreach (var q in says) if (q.kind != 4) q.side = 0;
        foreach (var b in Iyagi.All)
        {
            if (!b || !b.folk || !b.gameObject.activeInHierarchy) continue; var m = b.folk.Mouth + b.folk.HeadTurn * new Vector3(0, .075f, -.03f); if (!On(m, out var c)) continue; On(m + cam.transform.right * .15f, out var e); float r = Mathf.Abs(e.x - c.x); if (r < 15 || Mathf.Abs(c.x) > half.x + r || Mathf.Abs(c.y) > half.y + r) continue;
            eol.Add((b.head, c, r, Mathf.Clamp(Vector3.Dot(b.folk.HeadTurn * Vector3.forward, (camP - m).normalized) + .5f, .12f, 1)));      // 뒤통수는 덜 따짐
        }
    }
    float Garim(Vector2 p, float w, float h) { float s = 0; foreach (var (_, c, r, k) in eol) { float a = Mathf.Min(p.x + w, c.x + r) - Mathf.Max(p.x - w, c.x - r), b = Mathf.Min(p.y + h, c.y + r * .8f) - Mathf.Max(p.y, c.y - r * .8f); if (a > 0 && b > 0) s += k * Mathf.Min(1, a * b / (r * r * 2)); } return s; }
    // 옆에 붙을 얼굴. 말하는 애 얼굴이고, 목소리만 나는 사람은 말풍선이 제일 많이 가리는 얼굴
    bool Yeopeol(Say q, Vector2 p, float w, float h, out Vector2 c, out float r)
    {
        c = default; r = 0; float most = 0; foreach (var f in eol) { if (q.who) { if (f.who != q.who) continue; c = f.c; r = f.r; return true; } float a = Mathf.Min(p.x + w, f.c.x + f.r) - Mathf.Max(p.x - w, f.c.x - f.r), b = Mathf.Min(p.y + h, f.c.y + f.r * .8f) - Mathf.Max(p.y, f.c.y - f.r * .8f); if (a > 0 && b > 0 && a * b * f.k > most) { most = a * b * f.k; c = f.c; r = f.r; } } return most > 0;
    }
    Vector2 Jari(int i, Say q, Vector2 p, float w, float h)
    {
        if (i > 5 && Yeopeol(q, p, w, h, out var c, out var r)) p = new Vector2(c.x + (i == 6 ? -1 : 1) * (r * 1.22f + w + 8), q.who ? c.y - h * .30f : p.y);
        if (i is > 1 and < 6) p.x += (i % 2 == 0 ? -1 : 1) * (i < 4 ? .5f : 1) * Mathf.Max(0, w - 54); var half = Half; return new Vector2(Mathf.Clamp(p.x, -half.x + w + 26, half.x - w - 26), Mathf.Clamp(p.y, -half.y + 70 + low, half.y - h - 26 - high));
    }
    int Goreugi(Say q, Vector2 p, float w, float h)
    {
        int best = 1; float least = 9; bool na = Yeopeol(q, p, w, h, out _, out _); if (!q.who && Garim(p, w, h) < .30f) return 1; for (int i = 1; i < (na ? 8 : 6); i++) { var j = Jari(i, q, p, w, h); float c = Silta[i] + Garim(j, w, h) * 1.4f; foreach (var o in put) if (Mathf.Abs(j.x - o.center.x) < w + o.width / 2 - 14 && j.y < o.yMax + 8 && j.y + h > o.yMin - 8) c += .16f; if (i > 5 && q.who && (Mathf.Abs(j.x - p.x) < w || Mathf.Abs(j.x) > Half.x - w - 27)) c += .3f; if (c < least - .001f) { least = c; best = i; } } return best;
    }

    void Bubbles(float dt)
    {
        Eolgul(); put.Clear(); var half = Half; if (todo != null && todo.Shown) put.Add(todo.Area(half)); if (box != null && box.Shown) put.Add(box.Area(half)); if (gwon != null && gwon.Shown) put.Add(gwon.Area(half)); if (sae != null && sae.Shown) put.Add(sae.Area(half)); if (Wallet.one && Wallet.one.Shown) put.Add(Wallet.one.Area(half)); if (dodge) { var z = dodge.sizeDelta; var q = dodge.anchoredPosition; put.Add(new Rect(q.x + (dodge.anchorMin.x - .5f) * half.x * 2 - z.x / 2, q.y + (dodge.anchorMin.y - .5f) * half.y * 2 - z.y / 2, z.x, z.y)); } System.Array.Sort(says, (a, b) => b.born.CompareTo(a.born)); int pan = put.Count;
        foreach (var q in says)
        {
            q.left -= dt; q.show = Mathf.MoveTowards(q.show, q.left > 0 ? 1 : 0, dt * (q.left > 0 ? 7 : 5)); q.g.alpha = q.show; if (q.show <= 0) continue; float s = Mathf.LerpUnclamped(.72f, 1, Pop(q.show)); q.r.localScale = new Vector3(s, s, 1);
            float w = q.r.sizeDelta.x / 2, h = q.r.sizeDelta.y; Vector2 p; bool on = true; float dx = 0;
            if (q.kind == 1) { p = new Vector2(0, -half.y + 118 + low); on = false; } else if (q.kind == 5) { p = q.at; on = false; }      // 화면 정해진 자리에
            else if (q.kind == 4 && cam)      // 전화 목소리는 얼굴 옆 빈 데에. 옆이 좁으면 머리 위에
            {
                var c = q.at + Vector3.down * .20f; On(c, out p); On(c + cam.transform.right * .25f, out var e); float rad = Mathf.Abs(e.x - p.x) + 14; if (q.side == 0) { bool l = p.x - rad - w * 2 > -half.x + 20, r = p.x + rad + w * 2 < half.x - 20; q.side = l && (!r || p.x > 0) ? 1 : r ? 2 : 3; }
                if (q.side == 3) { On(q.at + Vector3.up * .1f, out p); p.y += 34; } else { p.x += (q.side == 1 ? -1 : 1) * (rad + w); p.y -= h * .5f; }
            }
            else if (aside && q.who == aside) { p = new Vector2(-half.x + 590, -half.y + 236); dx = -w; }
            else
            {
                on = On(q.who ? q.who.position + Vector3.up * q.up : q.at, out p); p.y += 34; if (q.who ? on && q.kind != 4 : q.kind is 0 or 2 or 3)
                {
                    var z = q.who ? p : Jari(1, q, p, w, h); if (q.side == 0 || q.side > 1 && q.show < .1f) q.side = Goreugi(q, z, w, h); var j = Jari(q.side, q, z, w, h); float g = Garim(j, w, h); q.garim = g > .30f ? q.garim + dt : 0; if (q.garim > .30f) { q.garim = 0; q.side = Goreugi(q, z, w, h); j = Jari(q.side, q, z, w, h); } if (q.left > 0) { pungT += dt; if (g > .30f) garimT += dt; if (Garim(Jari(1, q, z, w, h), w, h) > .30f) garimT0 += dt; } dx = j.x - p.x; if (q.side > 5) p.y = j.y;
                }
            }
            float x = Mathf.Clamp(p.x + dx, -half.x + w + 26, half.x - w - 26), y = Mathf.Clamp(p.y, -half.y + 70 + low, half.y - h - 26 - high);
            // 먼저 뜬 것 위로 비켜 줌
            for (int n = 0; n < 4; n++) foreach (var o in put) if (Mathf.Abs(x - o.center.x) < w + o.width / 2 - 14 && y < o.yMax + 8 && y + h > o.yMin - 8) { float over = o.yMax + 12, under = o.yMin - h - 12; y = over + h < half.y - 20 - high ? over : under; }
            // 위아래로 비킬 데가 없으면 구석 판(돈통, 할 일) 옆으로
            for (int k = 0; k < pan; k++) { var o = put[k]; if (Mathf.Abs(x - o.center.x) < w + o.width / 2 - 14 && y < o.yMax + 8 && y + h > o.yMin - 8) x = Mathf.Clamp(o.center.x > 0 ? o.xMin - w - 12 : o.xMax + w + 12, -half.x + w + 26, half.x - w - 26); }
            put.Add(new Rect(x - w, y, w * 2, h)); q.r.anchoredPosition = Vector2.Lerp(q.r.anchoredPosition, new Vector2(x, y), q.show < .5f ? 1 : 1 - Mathf.Exp(-22 * dt)); var at = q.r.anchoredPosition; bool t = q.kind is 0 or 2 or 3; q.tail.gameObject.SetActive(t && p.y - at.y < 60 && at.y - p.y < 120); q.tail.anchoredPosition = new Vector2(Mathf.Clamp(p.x - at.x, -w + 46, w - 46), 7);
        }
    }

    // ── 까만 화면에 뜨는 글 ──
    CanvasGroup lines; readonly List<(TextMeshProUGUI w, float born, float sec)> said = new List<(TextMeshProUGUI, float, float)>();
    public void Line(string name, string s, float sec, bool mid = false)
    {
        foreach (var q in said) q.w.rectTransform.anchoredPosition += Vector2.up * 0; var w = Word(name == "" ? s : $"<size=78%><color=#b98f74>{name}</color></size>   {s}", lines.transform, mid ? 56 : 46, Milk); w.rectTransform.sizeDelta = new Vector2(1500, 80); w.rectTransform.anchoredPosition = new Vector2(0, mid ? 20 : -60); w.alpha = 0; said.Add((w, Time.unscaledTime, sec));
    }
    void Lines(float dt)
    {
        for (int i = said.Count - 1; i >= 0; i--)
        {
            var (w, born, sec) = said[i]; float t = Time.unscaledTime - born; int up = said.Count - 1 - i; w.alpha = Mathf.Clamp01(t * 4) * Mathf.Clamp01((sec - t) * 3) * (up == 0 ? 1 : .38f); var r = w.rectTransform; r.anchoredPosition = Vector2.Lerp(r.anchoredPosition, new Vector2(0, -60 + up * 78), up > 0 ? 1 - Mathf.Exp(-9 * dt) : 0); if (t > sec) { Destroy(w.gameObject); said.RemoveAt(i); }
        }
    }
    public void Wipe() { foreach (var q in said) Destroy(q.w.gameObject); said.Clear(); }
    public bool Melt() { for (int i = 0; i < said.Count; i++) said[i] = (said[i].w, said[i].born, Mathf.Min(said[i].sec, Time.unscaledTime - said[i].born + .4f)); return said.Count > 0; }      // 스르르 지움. 지울 글이 있었으면 참

    // ── 어두워지기 ──
    public IEnumerator Dark(bool on, float sec = .4f) { darkTo = on ? 1 : 0; darkV = 1 / Mathf.Max(.01f, sec); while (Mathf.Abs(darkNow - darkTo) > .001f) yield return null; }
    public void Huin(bool on) => dark.color = on ? new Color(.97f, .97f, .94f, 1) : (Color)new Color32(14, 10, 11, 255);      // 까만 막을 잠깐 하얗게
    public void DarkCut(bool on) { darkNow = darkTo = on ? 1 : 0; darkG.alpha = darkNow; }

    // ── 할 일 쪽지. 다 하면 줄을 긋고 사라짐 ──
    class Todo
    {
        readonly IyUi u; readonly RectTransform r, tick, line; readonly CanvasGroup g; readonly TextMeshProUGUI w; public string now = "", next; float show, done = -1; public bool Shown => show > .2f; public Rect Area(Vector2 half) => new Rect(-half.x + 34, half.y - 30 - r.sizeDelta.y, r.sizeDelta.x, r.sizeDelta.y);
        public Todo(IyUi u) { this.u = u; r = u.Pic("할 일", u.art.bubble, u.root); r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(34, -30); g = r.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; tick = u.Pic("네모", u.art.key, r); tick.anchorMin = tick.anchorMax = new Vector2(0, .5f); tick.sizeDelta = new Vector2(30, 30); tick.anchoredPosition = new Vector2(42, 0); w = u.Word("", r, 32, Ink, TextAlignmentOptions.Left); w.rectTransform.anchorMin = w.rectTransform.anchorMax = w.rectTransform.pivot = new Vector2(0, .5f); w.rectTransform.anchoredPosition = new Vector2(74, 0); line = u.Pic("줄", null, r); line.GetComponent<Image>().color = Red; line.anchorMin = line.anchorMax = line.pivot = new Vector2(0, .5f); line.anchoredPosition = new Vector2(70, 0); }
        public void Set(string s) { if (s == now) return; if (now != "") { next = s; done = 0; } else Put(s); }
        void Put(string s) { now = s; next = null; done = -1; line.sizeDelta = new Vector2(0, 5); w.text = s; if (s != "") { float x = w.GetPreferredValues(s).x; w.rectTransform.sizeDelta = new Vector2(x + 6, 50); r.sizeDelta = new Vector2(x + 112, 70); show = 0; } }
        public void Tick(float dt, bool hide) { if (done >= 0) { done += dt; line.sizeDelta = new Vector2((r.sizeDelta.x - 104) * Mathf.Clamp01(done / .22f), 5); if (done > .85f) Put(next ?? ""); } show = Mathf.MoveTowards(show, now != "" && done < .6f && !hide ? 1 : 0, dt * 4); g.alpha = show; r.anchoredPosition = new Vector2(34 - 60 * (1 - Pop(show)), -30); }
    }
    Todo todo; public void Task(string s) => todo.Set(s); [System.NonSerialized] public bool hideTodo;

    // 날짜는 까만 화면 가운데
    public void Date(string s) { Wipe(); Line("", s, 60, true); }

    // ── 덕배 회사 돈통 ──
    class Money
    {
        readonly RectTransform r; readonly CanvasGroup g; readonly TextMeshProUGUI w; float shown, show, pop; readonly string name, unit; readonly int step; public int now; public bool open; public Money(IyUi u, string name = "돈통", string unit = "원", int step = 10) { this.name = name; this.unit = unit; this.step = step; r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(u.root, false); r.anchorMin = r.anchorMax = r.pivot = new Vector2(1, 1); r.anchoredPosition = new Vector2(-34, -30); g = r.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; w = Geul.Hin(u.Word("", r, Geul.Keun, Ink)); Fill(w.rectTransform); }
        public void Set(int n, bool cut) { if (n != now) pop = 1; now = n; if (cut) shown = n; open = true; } public void Close() => open = false; public bool Shown => show > .2f; public Rect Area(Vector2 h) => new Rect(h.x - 34 - r.sizeDelta.x, h.y - 104, r.sizeDelta.x, 74);
        public void Tick(float dt) { pop = Mathf.MoveTowards(pop, 0, dt * 3); shown = step == 1 ? now : Mathf.MoveTowards(shown, now, Mathf.Max(300, Mathf.Abs(now - shown) * 5) * dt); show = Mathf.MoveTowards(show, open ? 1 : 0, dt * 5); g.alpha = show; w.text = $"<size=74%><color=#FFDE80>{name}</color></size>  {Mathf.RoundToInt(shown / step) * step:#,0}{unit}"; r.sizeDelta = new Vector2(w.preferredWidth + 62, 74); r.localScale = Vector3.one * (1 + .10f * Mathf.Sin(pop * Mathf.PI)); }
    }
    // 공책 따먹기 하는 날만. 돈통 자리에 가진 공책이 몇 권인지
    Money gwon; public void Gwon(int n, bool on) { if (on) { bool fresh = !gwon.open; gwon.Set(n, fresh); box.Close(); } else gwon.Close(); } Money sae; public void Sae(int n, bool on) { if (on) sae.Set(n, !sae.open); else sae.Close(); }
    public void TongShow(float n, bool on) { if (on) box.Set((int)n, true); else box.Close(); }
    Money box; public void Tong(int n, bool cut = false) => box.Set(n, cut); public void TongOff() => box.Close();

    // ── 갈 데 화살표. 화면 안이면 위에서 통통 뛰고 밖이면 가장자리에 붙음 ──
    RectTransform way; float wayA, wayT; Vector3 wayAt; float wayTo;
    public void Way(Vector3 at, float show) { if (at != default) Iyagi.Aim(at); wayTo = show; if (show > 0) wayAt = at; }
    void Ways(float dt)
    {
        if (!way) { if (wayTo <= 0) return; way = Pic("갈 데", art.tail, root); way.pivot = new Vector2(.5f, .5f); way.sizeDelta = new Vector2(58, 50); way.GetComponent<Image>().color = new Color(1, .86f, .36f); way.SetAsFirstSibling(); }
        wayA = Mathf.MoveTowards(wayA, Iyagi.one && Iyagi.one.Manjim ? 0 : wayTo, dt * 3); way.gameObject.SetActive(wayA > .01f); if (wayA <= .01f) return; wayT += dt; var half = Half; bool on = On(wayAt, out var p); var q = new Vector2(Mathf.Clamp(p.x, -half.x + 70, half.x - 70), Mathf.Clamp(p.y, -half.y + 90, half.y - 150)); bool inside = on && (q - p).sqrMagnitude < 4; way.anchoredPosition = q + (inside ? Vector2.up * (12 + 9 * Mathf.Abs(Mathf.Sin(wayT * 4))) : Vector2.zero); float a = inside ? 0 : Mathf.Atan2(p.x - q.x * .2f, -(p.y - q.y * .2f)) * Mathf.Rad2Deg; way.localRotation = Quaternion.Euler(0, 0, a); var c = way.GetComponent<Image>().color; c.a = wayA; way.GetComponent<Image>().color = c;
    }

    // ── 아래쪽 글쇠 안내. 놀이가 장면의 말풍선을 치워도 남음 ──
    RectTransform keys; CanvasGroup keysG; string keysNow; float keysTo; [System.NonSerialized] public Vector2 keysAt = new Vector2(0, 40);
    public void Keys(params string[] kv)
    {
        Talk.Jeok("안내", string.Join(" | ", kv)); keysTo = kv.Length > 0 ? 1 : 0; if (kv.Length == 0) return; var s = string.Join("|", kv) + Pad.Name("E"); if (s == keysNow) return; keysNow = s; const float size = Geul.Bo;
        if (!keys) { keys = new GameObject("글쇠 안내", typeof(RectTransform)).GetComponent<RectTransform>(); keys.SetParent(root, false); keys.anchorMin = keys.anchorMax = new Vector2(.5f, 0); keys.pivot = new Vector2(.5f, 0); keys.anchoredPosition = new Vector2(0, 40); keysG = keys.gameObject.AddComponent<CanvasGroup>(); keysG.alpha = 0; } for (int i = keys.childCount - 1; i >= 0; i--) Destroy(keys.GetChild(i).gameObject);
        float x = size * .7f; void Put(RectTransform q, float w, float h, float y) { q.anchorMin = q.anchorMax = q.pivot = new Vector2(0, .5f); q.anchoredPosition = new Vector2(x, y); q.sizeDelta = new Vector2(w, h); }
        for (int i = 0; i + 1 < kv.Length; i += 2)
        {
            var n = Pad.Name(kv[i]); if (n != "") { var k = Pic("글쇠", art.key, keys); var w = Word(n, k, size * .76f, Ink); float kw = Mathf.Max(size * 1.4f, w.GetPreferredValues(n).x + size * .85f); Put(k, kw, size * 1.4f, 0); Fill(w.rectTransform); w.rectTransform.offsetMin = new Vector2(0, size * .12f); x += kw + size * .36f; }
            var q = Geul.Hin(Word(kv[i + 1], keys, size, Ink)); float qw = q.GetPreferredValues(kv[i + 1]).x + 4; Put(q.rectTransform, qw, size * 1.5f, 0); x += qw + size * .9f;
        }
        keys.sizeDelta = new Vector2(x - size * .25f, size * 2.05f);
    }

    // ── 얼음 속에서 내다보기. 가장자리에 서리, 깨질수록 금 ──
    RawImage[] ices; float iceA, iceTo; int iceAt;
    public void Ice(float alpha, int stage)
    {
        iceTo = alpha; iceAt = stage; if (alpha > 0) iceA = alpha; if (ices != null || art.ice == null || art.ice.Length == 0) return; ices = new RawImage[art.ice.Length]; for (int i = 0; i < ices.Length; i++) { ices[i] = new GameObject("얼음" + i).AddComponent<RawImage>(); ices[i].transform.SetParent(root, false); ices[i].texture = art.ice[i]; ices[i].raycastTarget = false; Fill(ices[i].rectTransform); ices[i].transform.SetSiblingIndex(i); }
    }

    // ── 고르기. 마우스를 움직이거나 W S, 숫자 글쇠 ──
    public int picked; float roll;
    public int picking;      // 지금 고를 것이 몇 개. 없으면 0
    public bool Goreuneun => picking > 0; public void Dadda() { if (picking > 0 && picked < 0) picked = picking - 1; }      // 밖에서 창을 닫을 때. 맨 끝이 늘 그만
    public IEnumerator Pick(string[] s, System.Func<int> bot = null, Vector2? where = null)
    {
        picked = -1; int at = 0, n = picking = s.Length; var g = new GameObject("고르기", typeof(RectTransform)).AddComponent<CanvasGroup>(); g.transform.SetParent(root, false); var gr = (RectTransform)g.transform; gr.anchorMin = gr.anchorMax = new Vector2(.5f, 0); gr.anchoredPosition = where ?? new Vector2(0, 96); var row = new RectTransform[n]; float show = 0, wait = 0; roll = 0; if (where == null) low = n * 78 + 40;
        for (int i = 0; i < n; i++) { row[i] = Pic("말", art.bubble, gr); var k = Pic("글쇠", art.key, row[i]); k.anchorMin = k.anchorMax = new Vector2(0, .5f); k.sizeDelta = new Vector2(44, 44); k.anchoredPosition = new Vector2(44, 0); Word((i + 1).ToString(), k, 25, Ink).rectTransform.anchoredPosition = new Vector2(0, 3); var w = Word(s[i], row[i], 34, Ink, TextAlignmentOptions.Left); w.rectTransform.anchorMin = w.rectTransform.anchorMax = w.rectTransform.pivot = new Vector2(0, .5f); w.rectTransform.anchoredPosition = new Vector2(80, 0); float x = w.GetPreferredValues(s[i]).x; w.rectTransform.sizeDelta = new Vector2(x + 6, 60); row[i].sizeDelta = new Vector2(x + 124, 70); }
        float wide = 0; foreach (var r in row) wide = Mathf.Max(wide, r.sizeDelta.x); foreach (var r in row) r.sizeDelta = new Vector2(wide, 70);
        while (picked < 0)
        {
            float dt = Real.Dt; wait += dt; show = Mathf.MoveTowards(show, 1, dt * 5); g.alpha = show; roll += Pad.Aim(dt).y * 34; int w = Pad.Wheel; if (Mathf.Abs(roll) > 1) { w = roll > 0 ? -1 : 1; roll = 0; } var m = Pad.Move; if (Mathf.Abs(m.y) > .5f) { if (held <= 0) { w = m.y > 0 ? -1 : 1; held = .24f; } } else held = 0; held -= dt; if (w != 0) at = Mathf.Clamp(at + w, 0, n - 1);
            var kb = Pad.Kb; if (kb != null) for (int i = 0; i < n; i++) if (kb[UnityEngine.InputSystem.Key.Digit1 + i].wasPressedThisFrame) { at = i; picked = i; }
            for (int i = 0; i < n; i++) { float k = i == at ? 1 : 0; row[i].anchoredPosition = Vector2.Lerp(row[i].anchoredPosition, new Vector2(k * 14, (n - 1 - i) * 78 + 35), 1 - Mathf.Exp(-18 * dt)); row[i].GetComponent<Image>().color = Color.Lerp(new Color(1, 1, 1, .80f), new Color(1, .93f, .72f), k); row[i].localScale = Vector3.one * Mathf.Lerp(row[i].localScale.x, 1 + .04f * k, 1 - Mathf.Exp(-18 * dt)); }
            if (wait > .3f && (Pad.Click || Pad.Use)) picked = at; if (bot != null && wait > .9f) picked = bot(); yield return null;
        }
        low = 0; picking = 0; Destroy(g.gameObject);
    }
    float held; public static bool EolClean;      // 얼음땡은 장면 글씨를 끄려고 Boot.Clean을 켜니 그동안은 그려도 됨

    void LateUpdate()
    {
        float dt = Real.Dt; darkNow = Mathf.MoveTowards(darkNow, darkTo, dt * darkV); darkG.alpha = darkNow; Bubbles(dt); Lines(dt); todo.Tick(dt, hideTodo || darkNow > .5f); box.Tick(dt); gwon.Tick(dt); sae.Tick(dt); Ways(dt); if (keysG) { keys.anchoredPosition = keysAt; keysG.alpha = Mathf.MoveTowards(keysG.alpha, Boot.Clean && !EolClean || Iyagi.one && Iyagi.one.Manjim ? 0 : keysTo > 0 ? Geul.Annae(keysNow) : 0, dt * 4); }
        if (ices != null) { iceA = Mathf.MoveTowards(iceA, iceTo, dt * 5); for (int i = 0; i < ices.Length; i++) { ices[i].color = new Color(1, 1, 1, iceA * (i == 0 || i <= iceAt ? 1 : 0)); ices[i].enabled = iceA > .01f; } }
    }
}
