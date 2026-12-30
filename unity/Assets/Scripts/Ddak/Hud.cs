using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 딱지치기 화면 글. 양쪽 위에 남은 딱지, 가운데 큰 글씨, 아래쪽 딱지 이름
public class Hud : MonoBehaviour
{
    public Sprite[] icons; public Sprite paper; public TMP_FontAsset font;
    static readonly Color Ink = new Color32(51, 34, 31, 255), Cream = new Color32(255, 247, 226, 255);
    class Chip { public RectTransform r; public Image i; public int id; public float show, big; public bool gone; public Vector2 at; }
    readonly List<Chip>[] row = { new List<Chip>(), new List<Chip>() }; RectTransform root; CanvasGroup all; TextMeshProUGUI big, name_, trait; readonly List<TextMeshProUGUI> under = new List<TextMeshProUGUI>(); RectTransform bigR, tag; CanvasGroup tagG; float bigT = 9, bigSec = 1, want, tagW;

    void Awake()
    {
        var c = gameObject.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 9; var s = gameObject.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; root = (RectTransform)transform; all = gameObject.AddComponent<CanvasGroup>(); all.alpha = 0;
        bigR = new GameObject("큰 글씨").AddComponent<RectTransform>(); bigR.SetParent(root, false); bigR.sizeDelta = new Vector2(1600, 300); bigR.anchoredPosition = new Vector2(0, 318);
        for (int k = 0; k < 17; k++) { var u = Word(bigR, 150, new Color32(74, 26, 22, 255)); float a = k * 6.283f / 16; u.rectTransform.anchoredPosition = k == 16 ? new Vector2(0, -20) : new Vector2(Mathf.Cos(a) * 10, Mathf.Sin(a) * 10 - (k % 2) * 6); under.Add(u); } big = Word(bigR, 150, Cream);
        tag = new GameObject("이름표").AddComponent<Image>().rectTransform; tag.SetParent(root, false); var i = tag.GetComponent<Image>(); i.sprite = paper; i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; i.raycastTarget = false; tag.anchorMin = tag.anchorMax = tag.pivot = new Vector2(.5f, 0); tag.anchoredPosition = new Vector2(0, 122); tagG = tag.gameObject.AddComponent<CanvasGroup>(); tagG.alpha = 0;
        name_ = Word(tag, 38, Ink); trait = Word(tag, 26, new Color32(134, 92, 70, 255));
    }

    TextMeshProUGUI Word(Transform p, float size, Color c) { var w = new GameObject("글").AddComponent<TextMeshProUGUI>(); w.transform.SetParent(p, false); w.font = font; w.fontSize = size; w.color = c; w.raycastTarget = false; w.textWrappingMode = TextWrappingModes.NoWrap; w.alignment = TextAlignmentOptions.Center; w.rectTransform.sizeDelta = new Vector2(1600, size * 1.6f); w.fontStyle = size > 100 ? FontStyles.Bold : 0; return w; }

    [System.NonSerialized] public int pick = -1;   // 지금 쥐려는 내 딱지. 그림이 커짐
    public float Row(int s) => row[s].Count == 0 || Boot.Clean ? 0 : 70 + row[s].Count * gap[s];   // 위쪽 구석에 딱지 그림이 차지한 폭. 말풍선이 비켜 감
    public void Show(bool on) => want = on ? 1 : 0;
    public float Wide => big.alpha > .05f ? big.preferredWidth / 2 + 36 : 0;
    public void Dim(bool on) { foreach (var q in row) foreach (var c in q) if (c.i) c.i.enabled = !on; }      // 장면 볼 때 점수 그림 감춤
    // 얼굴이 화면 위쪽에 크게 나올 땐 켜서 큰 글씨를 아래로
    [HideInInspector] public bool low; [HideInInspector] public float bigX;      // 가운데 얼굴이 있는 놀이는 큰 글씨를 옆으로
    public void Big(string s, float sec, Color? c = null) { Talk.Jeok("큰글씨", s); if (string.IsNullOrEmpty(s) || Duel.story && s is "이겼다" or "이겼다!" or "졌다" or "비겼다") return; bigR.anchoredPosition = new Vector2(bigX, low ? -250 : 318); big.text = s; string flat = s.IndexOf('<') < 0 ? s : System.Text.RegularExpressions.Regex.Replace(s, "<[^>]*>", ""); foreach (var u in under) u.text = flat; big.color = c ?? Cream; bigT = 0; bigSec = sec; }

    // 딱지 이름이랑 성질. 비우면 사라짐
    // 손을 가리는 놀이는 이름표를 왼쪽 위로
    Vector2 tagAt; bool tagUp; public void TagUp(bool on) { if (on == tagUp) return; tagUp = on; if (on) tagAt = tag.anchoredPosition; tag.anchorMin = tag.anchorMax = tag.pivot = on ? new Vector2(0, 1) : new Vector2(.5f, 0); tag.anchoredPosition = on ? new Vector2(28, -128) : tagAt; }
    public Vector2 Corner => tagUp && tagW > 0 ? new Vector2(tag.sizeDelta.x + 44, tag.sizeDelta.y + 140) : Vector2.zero;      // 왼쪽 위 이름표가 차지한 자리
    public void Tag(string a = null, string b = null)
    {
        Talk.Jeok("이름표", a + (string.IsNullOrEmpty(b) ? "" : " / " + b)); if (a == "") a = null; tagW = a == null ? 0 : 1; if (a == null || name_.text == a && trait.text == b) return; name_.text = a; trait.text = b ?? ""; float w = Mathf.Max(name_.preferredWidth, trait.preferredWidth) + 76; bool two = !string.IsNullOrEmpty(b); tag.sizeDelta = new Vector2(w, two ? 104 : 70);
        name_.rectTransform.anchoredPosition = new Vector2(0, two ? 17 : 0); trait.rectTransform.anchoredPosition = new Vector2(0, -24);
    }

    // 남은 딱지 맞춰 놓기. 새로 생긴 건 톡 튀어나옴. ground는 깔려 있는 것
    public void Hands(Rule r)
    {
        for (int s = 0; s < 2; s++)
        {
            foreach (var c in row[s]) if (r == null || !r.hand[s].Contains(c.id)) c.gone = true;
            if (r != null) foreach (int id in r.hand[s])
                {
                    var c = row[s].Find(q => q.id == id && !q.gone); if (c == null) { c = new Chip { id = id, i = new GameObject("딱지").AddComponent<Image>() }; c.r = c.i.rectTransform; c.r.SetParent(root, false); c.i.sprite = icons[r.all[id].paper]; c.i.raycastTarget = false; c.r.sizeDelta = Vector2.one * (r.all[id].King ? 116 : 92); c.r.anchorMin = c.r.anchorMax = new Vector2(s, 1); c.r.localRotation = Quaternion.Euler(0, 0, id * 37 % 23 - 11); row[s].Add(c); c.at = Vector2.zero; }
                    var tint = r.all[id].Rubber ? Color.Lerp(Ttakji.Jelly[r.all[id].hue], Color.white, .18f) : Color.white; tint.a = id == r.ground ? .42f : 1; c.i.color = tint;
                }
        }
    }

    // 점수나 모은 장수처럼 아무 그림이나 줄 세우기. alpha가 낮으면 아직 못 딴 것
    public void Set(int s, int n, int icon, System.Func<int, Color> tint, float size = 92, System.Func<int, int> which = null)
    {
        gap[s] = size; for (int i = 0; i < n; i++) { var c = row[s].Find(q => q.id == i && !q.gone); if (c == null) { c = new Chip { id = i, i = new GameObject("그림").AddComponent<Image>() }; c.r = c.i.rectTransform; c.r.SetParent(root, false); c.i.raycastTarget = false; c.r.sizeDelta = Vector2.one * size; c.r.anchorMin = c.r.anchorMax = new Vector2(s, 1); c.r.localRotation = Quaternion.Euler(0, 0, i * 37 % 23 - 11); row[s].Add(c); } c.i.sprite = icons[which == null ? icon : which(i)]; var to = tint(i); if (c.i.color != to) { if (to.a > .9f && c.i.color.a < .9f) c.show = .15f; c.i.color = to; } }
        foreach (var c in row[s]) if (c.id >= n) c.gone = true;
    }
    readonly float[] gap = { 92, 92 };

    // 아래쪽에 낱말 카드 늘어놓기. look은 0 보통, 1 고른 것, 2 지워진 것. 비우면 사라짐
    readonly List<(RectTransform r, Image i, TextMeshProUGUI t, CanvasGroup g)> card = new List<(RectTransform, Image, TextMeshProUGUI, CanvasGroup)>();
    public void Cards(string[] s, int sel = -1, System.Func<int, int> look = null)
    {
        int n = s == null ? 0 : s.Length; float wide = 232; for (int k = 0; k < n; k++) if (k < card.Count) { if (card[k].t.text != s[k]) card[k].t.text = s[k]; wide = Mathf.Max(wide, card[k].t.GetPreferredValues(s[k], 900, 0).x + 60); } while (card.Count < n) { var i = new GameObject("카드").AddComponent<Image>(); i.transform.SetParent(root, false); i.sprite = paper; i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.1f; i.raycastTarget = false; var q = i.rectTransform; q.anchorMin = q.anchorMax = q.pivot = new Vector2(.5f, 0); q.sizeDelta = new Vector2(232, 104); card.Add((q, i, Word(q, 52, Ink), i.gameObject.AddComponent<CanvasGroup>())); }
        for (int k = 0; k < card.Count; k++) { var c = card[k]; bool on = k < n; c.r.gameObject.SetActive(on); if (!on) continue; int l = look == null ? 0 : look(k); bool me = k == sel; if (c.t.text != s[k]) c.t.text = s[k]; c.r.sizeDelta = new Vector2(wide, 104); c.t.fontStyle = l == 2 ? FontStyles.Strikethrough : 0; c.g.alpha = l == 2 ? .42f : 1; c.i.color = l == 1 ? new Color32(255, 214, 92, 255) : me ? new Color32(255, 240, 178, 255) : Color.white; float z = me ? 1.16f : .94f; c.r.localScale = Vector3.Lerp(c.r.localScale, Vector3.one * z, 1 - Mathf.Exp(-20 * Time.unscaledDeltaTime)); c.r.anchoredPosition = new Vector2((k - (n - 1) / 2f) * (wide + 20), 168 + (me ? 16 : 0)); }
    }

    // 할 말 고르기. 아래에서 위로 쌓고, jit만큼 떨림
    readonly List<(RectTransform r, Image i, TextMeshProUGUI t)> says = new List<(RectTransform, Image, TextMeshProUGUI)>();
    public void Lines(string[] s, int sel = -1, float jit = 0)
    {
        int n = s == null ? 0 : s.Length; while (says.Count < n) { var i = new GameObject("할 말").AddComponent<Image>(); i.transform.SetParent(root, false); i.sprite = paper; i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.1f; i.raycastTarget = false; var q = i.rectTransform; q.anchorMin = q.anchorMax = q.pivot = new Vector2(.5f, 0); says.Add((q, i, Word(q, 44, Ink))); }
        for (int k = 0; k < says.Count; k++) { var c = says[k]; bool on = k < n; c.r.gameObject.SetActive(on); if (!on) continue; bool me = k == sel; if (c.t.text != s[k]) { c.t.text = s[k]; c.r.sizeDelta = new Vector2(Mathf.Max(300, c.t.GetPreferredValues(s[k], 1200, 0).x + 84), 82); } c.i.color = me ? new Color32(255, 240, 178, 255) : Color.white; float z = me ? 1.10f : .94f, w = Time.unscaledTime * 31 + k * 2.1f; c.r.localScale = Vector3.Lerp(c.r.localScale, Vector3.one * z, 1 - Mathf.Exp(-20 * Time.unscaledDeltaTime)); c.r.anchoredPosition = new Vector2(Mathf.Sin(w * 1.3f) * jit * 9, 132 + (n - 1 - k) * 94 + Mathf.Sin(w * 1.9f + 1) * jit * 7); c.r.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(w) * jit * 3.2f); }
    }

    // 팽이가 얼마나 남았는지 보여 주는 줄. 0보다 작으면 숨김
    readonly Image[] bar = new Image[2], fill = new Image[2]; readonly float[] barV = { -1, -1 }, barA = new float[2];
    public void Bar(int s, float v) { barV[s] = v; }
    void Bars(float dt)
    {
        for (int s = 0; s < 2; s++)
        {
            if (!bar[s]) { if (barV[s] < 0) continue; bar[s] = new GameObject("줄").AddComponent<Image>(); bar[s].transform.SetParent(root, false); bar[s].raycastTarget = false; bar[s].color = new Color32(51, 34, 31, 200); var r = bar[s].rectTransform; r.anchorMin = r.anchorMax = new Vector2(s, 1); r.pivot = new Vector2(s, 1); r.anchoredPosition = new Vector2(s == 0 ? 52 : -52, -152); r.sizeDelta = new Vector2(300, 26); fill[s] = new GameObject("찬 것").AddComponent<Image>(); fill[s].transform.SetParent(r, false); fill[s].raycastTarget = false; var f = fill[s].rectTransform; f.anchorMin = f.anchorMax = f.pivot = new Vector2(s, .5f); f.anchoredPosition = new Vector2(s == 0 ? 4 : -4, 0); }
            barA[s] = Mathf.MoveTowards(barA[s], barV[s] < 0 ? 0 : 1, dt * 4); if (s == 0 && tagUp) tag.anchoredPosition = new Vector2(28, -128 - 62 * barA[0]); var c = bar[s].color; c.a = .78f * barA[s]; bar[s].color = c; float v = Mathf.Clamp01(barV[s]); fill[s].rectTransform.sizeDelta = new Vector2(292 * v, 18); var q = Color.Lerp(new Color32(226, 74, 44, 255), new Color32(255, 206, 74, 255), Mathf.Clamp01(v * 2.2f)); q.a = barA[s]; fill[s].color = q;
        }
    }

    void Update()
    {
        Bars(Real.Dt); float dt = Real.Dt; all.alpha = Mathf.MoveTowards(all.alpha, want, dt * 4);
        for (int s = 0; s < 2; s++)
        {
            int n = 0; for (int i = row[s].Count - 1; i >= 0; i--) if (row[s][i].gone) { var c = row[s][i]; c.show -= dt * 5; if (c.show <= 0) { Destroy(c.r.gameObject); row[s].RemoveAt(i); } }
            foreach (var c in row[s]) { if (!c.gone) c.show = Mathf.Min(1, c.show + dt * 3.2f); var to = new Vector2((s == 0 ? 1 : -1) * (46 + gap[s] * .5f + n * gap[s]), -84); c.at = c.at == Vector2.zero ? to : Vector2.Lerp(c.at, to, 1 - Mathf.Exp(-12 * dt)); c.big = Mathf.Lerp(c.big, s == 0 && c.id == pick ? 1 : 0, 1 - Mathf.Exp(-14 * dt)); c.r.anchoredPosition = c.at + Vector2.down * 12 * c.big; c.r.localScale = Vector3.one * Mathf.Max(0, Pop(c.show)) * (1 + .28f * c.big); n++; }
        }
        bigT += dt; float a = Mathf.Clamp01(bigT / .26f), o = Mathf.Clamp01((bigT - bigSec) / .22f); bigR.localScale = Vector3.one * Mathf.LerpUnclamped(1.9f, 1, Pop(a)) * (1 + o * .12f); bigR.localRotation = Quaternion.Euler(0, 0, -4 + 2 * a); big.alpha = Mathf.Clamp01(a * 2.5f) * (1 - o); foreach (var u in under) u.alpha = big.alpha;
        tagG.alpha = Mathf.MoveTowards(tagG.alpha, tagW, dt * 8); if (Boot.Clean) { tagG.alpha = 0; Dim(true); for (int s = 0; s < 2; s++) if (bar[s]) bar[s].gameObject.SetActive(false); }
    }

    static float Pop(float u) { u = Mathf.Clamp01(u) - 1; return 1 + u * u * (2.7f * u + 1.7f); }
}
