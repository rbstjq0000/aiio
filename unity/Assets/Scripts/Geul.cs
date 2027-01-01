using System.Collections.Generic;
using TMPro;
using UnityEngine;

// 화면 글씨 한 벌(2027-01-01 사용자: "인터페이스랑 조잡한 느낌이 들긴하다. 딱 깔끔한 느낌이아니네"). 흰 종이는 말풍선이랑 고르는 창에만 씀. 안내, 이름표, 돈, E 표시는 종이 없이 크림색 글씨에 진한 테두리만
// 크기는 셋: Keun 큰 것, Bo 보통, Jag 작은 것. 새 글씨를 띄울 땐 Hin(글)만 부를 것
public static class Geul
{
    public const float Keun = 40, Bo = 30, Jag = 24; public static readonly Color Cream = new Color32(255, 249, 235, 255), Geum = new Color32(255, 222, 128, 255), Jin = new Color32(46, 32, 30, 255);
    static readonly Dictionary<TMP_FontAsset, Material> mat = new Dictionary<TMP_FontAsset, Material>();
    static Material Mat(TMP_FontAsset f) { if (mat.TryGetValue(f, out var m) && m) return m; m = new Material(f.material) { hideFlags = HideFlags.HideAndDontSave }; m.EnableKeyword("OUTLINE_ON"); m.SetFloat("_OutlineWidth", .17f); m.SetFloat("_FaceDilate", .18f); m.SetColor("_OutlineColor", new Color(Jin.r, Jin.g, Jin.b, .92f)); return mat[f] = m; }
    public static TextMeshProUGUI Hin(TextMeshProUGUI w, Color? c = null) { w.fontSharedMaterial = Mat(w.font); w.color = c ?? Cream; w.fontStyle = FontStyles.Bold; return w; }
    // 글씨 뒤에 까는 그늘. 왼쪽이 진하고 오른쪽으로 사라짐
    static Texture2D geuneul; public static Texture2D Geuneul { get { if (geuneul) return geuneul; geuneul = new Texture2D(64, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; for (int i = 0; i < 64; i++) { float u = 1 - i / 63f; geuneul.SetPixel(i, 0, new Color(.10f, .06f, .09f, u * u * (3 - 2 * u))); } geuneul.Apply(); return geuneul; } }

    // 아래 안내 줄이 언제 보이나. 처음 몇 번은 오래, 그다음은 잠깐만 뜨고 사라짐. 손을 놓고 가만히 있으면 다시 나옴
    public static int nul;      // 설정: 0 알아서, 1 늘 보이기, 2 안 보이기
    class Bon { public int n; public float t, kkeut = -9; } static readonly Dictionary<string, Bon> bon = new Dictionary<string, Bon>(); static float gaman; static int jang = -1;
    public static float Annae(string s)
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, .1f), now = Time.unscaledTime; if (Time.frameCount != jang) { jang = Time.frameCount; var m = Pad.Ms; var k = Pad.Kb; bool son = k != null && k.anyKey.isPressed || m != null && (m.delta.ReadValue().sqrMagnitude > 1 || m.leftButton.isPressed || m.rightButton.isPressed); gaman = son ? 0 : gaman + dt; }
        if (!bon.TryGetValue(s, out var b)) { bon[s] = b = new Bon(); if (!Boot.Test) b.n = PlayerPrefs.GetInt("안내_" + Beonho(s), 0); } if (now - b.kkeut > .6f) { b.t = 0; b.n++; if (!Boot.Test && b.n <= 4) PlayerPrefs.SetInt("안내_" + Beonho(s), b.n); } b.kkeut = now; b.t += dt;
        if (nul > 0) return nul == 1 ? 1 : 0; return b.t < (b.n <= 2 ? 12 : b.n == 3 ? 6 : 2.5f) || gaman > 4 ? 1 : 0;
    }
    static int Beonho(string s) { int h = 17; foreach (char c in s) h = h * 31 + c; return h; }      // 켤 때마다 안 바뀌는 번호
}
