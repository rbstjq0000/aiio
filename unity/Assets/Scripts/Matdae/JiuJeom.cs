using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 지우개 판 오른쪽 위: 남은 초랑 저마다 몇 개 있나. 글씨 빛깔이 곧 지우개 껍데기 빛깔
public class JiuJeom : MonoBehaviour
{
    public JiuPan pan; TextMeshProUGUI cho; readonly TextMeshProUGUI[] w = new TextMeshProUGUI[4]; readonly int[] su = { -1, -1, -1, -1 }; readonly float[] kk = new float[4]; string[] irum; int na;
    public static JiuJeom Make(Hud hud, JiuPan p, string[] irum, int na)
    {
        var g = new GameObject("지우개 점수"); var c = g.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 8; var s = g.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; var j = g.AddComponent<JiuJeom>(); j.pan = p; j.irum = irum; j.na = na;
        TextMeshProUGUI W(float y, float size) { var t = new GameObject("글").AddComponent<TextMeshProUGUI>(); t.transform.SetParent(g.transform, false); t.font = hud.font; t.fontSize = size; t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.NoWrap; t.alignment = TextAlignmentOptions.Center; var r = t.rectTransform; r.anchorMin = r.anchorMax = new Vector2(1, 1); r.sizeDelta = new Vector2(300, size * 1.6f); r.anchoredPosition = new Vector2(-130, y); return Geul.Hin(t); }
        j.cho = W(-50, Geul.Keun * 1.2f); for (int i = 0; i < 4; i++) { j.w[i] = W(-110 - i * 46, Geul.Bo); j.w[i].color = Color.Lerp(JiuPan.Saek[i], Color.white, .48f); } return j;
    }
    void Update()
    {
        if (!pan || Boot.Clean) { cho.text = ""; foreach (var q in w) q.text = ""; return; } int c = Mathf.CeilToInt(pan.nam); cho.text = pan.dan == 2 ? "" : c > 0 ? c.ToString() : ""; cho.color = c <= 10 ? new Color(1, .55f, .42f) : Geul.Cream; int n = pan.r.n; for (int s = 0; s < 4; s++) { w[s].gameObject.SetActive(s < n); if (s >= n) continue; int m = pan.r.Myeot(s); if (m != su[s]) { if (su[s] >= 0) kk[s] = 1; su[s] = m; w[s].text = $"{irum[s]} {m}"; } kk[s] = Mathf.MoveTowards(kk[s], 0, Time.deltaTime * 2.5f); w[s].rectTransform.localScale = Vector3.one * (1 + .5f * kk[s] * kk[s]); w[s].alpha = m == 0 ? .4f : 1; }
    }
}
