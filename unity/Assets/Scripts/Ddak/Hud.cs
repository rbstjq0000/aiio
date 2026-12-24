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
    public float Row(int s) => row[s].Count == 0 ? 0 : 70 + row[s].Count * 92;   // 위쪽 구석에 딱지 그림이 차지한 폭. 말풍선이 비켜 감
    public void Show(bool on) => want = on ? 1 : 0;
    public float Wide => big.alpha > .05f ? big.preferredWidth / 2 + 36 : 0;
    public void Big(string s, float sec, Color? c = null) { big.text = s; foreach (var u in under) u.text = s; big.color = c ?? Cream; bigT = 0; bigSec = sec; }

    // 딱지 이름이랑 성질. 비우면 사라짐
    public void Tag(string a = null, string b = null)
    {
        tagW = a == null ? 0 : 1; if (a == null || name_.text == a && trait.text == b) return; name_.text = a; trait.text = b ?? ""; float w = Mathf.Max(name_.preferredWidth, trait.preferredWidth) + 76; bool two = !string.IsNullOrEmpty(b); tag.sizeDelta = new Vector2(w, two ? 104 : 70);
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
                    var c = row[s].Find(q => q.id == id && !q.gone); if (c == null) { c = new Chip { id = id, i = new GameObject("딱지").AddComponent<Image>() }; c.r = c.i.rectTransform; c.r.SetParent(root, false); c.i.sprite = icons[r.all[id].paper]; c.i.raycastTarget = false; c.r.sizeDelta = Vector2.one * (r.all[id].paper == 5 ? 116 : 92); c.r.anchorMin = c.r.anchorMax = new Vector2(s, 1); c.r.localRotation = Quaternion.Euler(0, 0, id * 37 % 23 - 11); row[s].Add(c); c.at = Vector2.zero; }
                    c.i.color = id == r.ground ? new Color(1, 1, 1, .42f) : Color.white;
                }
        }
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime; all.alpha = Mathf.MoveTowards(all.alpha, want, dt * 4);
        for (int s = 0; s < 2; s++)
        {
            int n = 0; for (int i = row[s].Count - 1; i >= 0; i--) if (row[s][i].gone) { var c = row[s][i]; c.show -= dt * 5; if (c.show <= 0) { Destroy(c.r.gameObject); row[s].RemoveAt(i); } }
            foreach (var c in row[s]) { if (!c.gone) c.show = Mathf.Min(1, c.show + dt * 3.2f); var to = new Vector2((s == 0 ? 1 : -1) * (92 + n * 92), -84); c.at = c.at == Vector2.zero ? to : Vector2.Lerp(c.at, to, 1 - Mathf.Exp(-12 * dt)); c.big = Mathf.Lerp(c.big, s == 0 && c.id == pick ? 1 : 0, 1 - Mathf.Exp(-14 * dt)); c.r.anchoredPosition = c.at + Vector2.down * 12 * c.big; c.r.localScale = Vector3.one * Mathf.Max(0, Pop(c.show)) * (1 + .28f * c.big); n++; }
        }
        bigT += dt; float a = Mathf.Clamp01(bigT / .26f), o = Mathf.Clamp01((bigT - bigSec) / .22f); bigR.localScale = Vector3.one * Mathf.LerpUnclamped(1.9f, 1, Pop(a)) * (1 + o * .12f); bigR.localRotation = Quaternion.Euler(0, 0, -4 + 2 * a); big.alpha = Mathf.Clamp01(a * 2.5f) * (1 - o); foreach (var u in under) u.alpha = big.alpha;
        tagG.alpha = Mathf.MoveTowards(tagG.alpha, tagW, dt * 8);
    }

    static float Pop(float u) { u = Mathf.Clamp01(u) - 1; return 1 + u * u * (2.7f * u + 1.7f); }
}
