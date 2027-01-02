using System.Collections.Generic;
using UnityEngine;

// 군대놀이 상상 하늘. 동네는 그대로 두고 위만 바꿈: 노을이 포연으로 바뀌고, 전투기 편대가 줄을 그으며 지나가고, 먼 데서 포탄이 터지고 연기 기둥이 서고 불빛이 하늘로 올라감
public class GunHaneul
{
    readonly Transform up; readonly GunBul bul; readonly Material sky; readonly Color t0, m0, l0, s0, fog; readonly float e0, fd, ov; readonly Light hae; readonly Color hc; readonly float hi; float w, teoT = 1, biT = 2.5f, ssT = 1; readonly float[] mo = new float[5]; readonly List<Bi> bi = new List<Bi>(); readonly List<(float t, Vector3 p, float v)> so = new List<(float, Vector3, float)>(); readonly Vector3 mid;
    class Bi { public Transform t; public LineRenderer[] l; public Vector3 p, v; public float T; public readonly List<Vector3> gil = new List<Vector3>(); public bool na; public AudioSource s; } public System.Action bihaenggi;      // 낮게 지나갈 때
    static readonly Vector3[] Yeon = { new Vector3(-78, 0, 62), new Vector3(64, 0, 92), new Vector3(96, 0, -12), new Vector3(-30, 0, -88), new Vector3(20, 0, 118) };
    public GunHaneul(Transform up, GunBul bul, Vector3 mid)
    {
        this.up = up; this.bul = bul; this.mid = mid; var s = RenderSettings.skybox; if (s && s.HasProperty("_Top")) { sky = s; t0 = s.GetColor("_Top"); m0 = s.GetColor("_Mid"); l0 = s.GetColor("_Low"); s0 = s.GetColor("_SunCol"); e0 = s.GetFloat("_Exposure"); if (s.HasProperty("_Over")) ov = s.GetFloat("_Over"); } fog = RenderSettings.fogColor; fd = RenderSettings.fogDensity; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional && l.enabled && (!hae || l.intensity > hae.intensity)) hae = l; if (hae) { hc = hae.color; hi = hae.intensity; }
    }
    public static Color tp = new Color(.150f, .155f, .215f), md = new Color(.56f, .42f, .36f), lw = new Color(1.0f, .62f, .34f);      // 하늘 위, 가운데, 아래
    void Chil(float k)
    {
        if (sky) { sky.SetColor("_Top", Color.Lerp(t0, tp, k)); sky.SetColor("_Mid", Color.Lerp(m0, md, k)); sky.SetColor("_Low", Color.Lerp(l0, lw, k)); sky.SetColor("_SunCol", Color.Lerp(s0, new Color(1, .62f, .36f), k)); if (sky.HasProperty("_Over")) sky.SetFloat("_Over", Mathf.Lerp(ov, Mathf.Max(ov, .58f), k)); sky.SetFloat("_Exposure", Mathf.Lerp(e0, e0 * .92f, k)); } RenderSettings.fogColor = Color.Lerp(fog, new Color(.46f, .30f, .24f), k); RenderSettings.fogDensity = Mathf.Lerp(fd, fd * 1.5f, k); if (hae) { hae.color = Color.Lerp(hc, new Color(1, .66f, .44f), k); hae.intensity = Mathf.Lerp(hi, hi * .96f, k); }
    }
    public void Kkeut() { Chil(0); foreach (var b in bi) if (b.t) Object.Destroy(b.t.gameObject); bi.Clear(); }
    LineRenderer Jul(Transform u, float wd) { var l = new GameObject("비행운").AddComponent<LineRenderer>(); l.transform.SetParent(u, false); l.useWorldSpace = true; l.sharedMaterial = Stuff.One.puffMat; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var b = new MaterialPropertyBlock(); b.SetTexture("_BaseMap", Texture2D.whiteTexture); b.SetColor("_BaseColor", Color.white); l.SetPropertyBlock(b); l.widthCurve = new AnimationCurve(new Keyframe(0, .25f), new Keyframe(.1f, 1), new Keyframe(1, 2.2f)); l.widthMultiplier = wd; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(new Color(1, .86f, .74f), 0), new GradientColorKey(new Color(.9f, .7f, .6f), 1) }, new[] { new GradientAlphaKey(.75f, 0), new GradientAlphaKey(.45f, .4f), new GradientAlphaKey(0, 1) }); l.colorGradient = g; return l; }
    // n대가 한꺼번에. 낮게면 지붕 위를 스치듯
    public void Pyeondae(int n, bool najge)
    {
        float a = Random.Range(0, 360f); var d = Quaternion.Euler(0, a, 0) * Vector3.forward; var r = Vector3.Cross(Vector3.up, d); float h = najge ? 27 : Random.Range(52, 78f), v = najge ? 96 : 118; var c = mid + r * Random.Range(-14, 14f) + Vector3.up * h; for (int i = 0; i < n; i++) { var g = GunMo.Jogak("gnj", up); g.name = "전투기"; g.localScale = Vector3.one * (najge ? 8.5f : 10); int k = (i + 1) / 2 * (i % 2 == 0 ? 1 : -1); var p = c - d * (210 + Mathf.Abs(k) * 11) + r * (k * 12); g.SetPositionAndRotation(p, Quaternion.LookRotation(d)); foreach (var q in g.GetComponentsInChildren<Renderer>()) q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var b = new Bi { t = g, p = p, v = d * v, l = new[] { Jul(up, .38f), Jul(up, .38f) } }; bi.Add(b); if (i == 0) { b.na = najge; b.s = GunSori.Na("bihaeng", p, najge ? .95f : .6f, najge ? 1.06f : .9f, 999, true); } }
    }
    public void T(float dt, float want, Camera eye)
    {
        w = Mathf.MoveTowards(w, want, dt * (want > w ? .55f : .8f)); float k = w * w * (3 - 2 * w); Chil(k); if (w > .5f && want > 0)
        {
            for (int i = 0; i < Yeon.Length; i++) bul.Gidung(mid + Yeon[i], 7 + i % 3 * 2.2f, dt, ref mo[i]);
            if ((biT -= dt) < 0) { biT = Random.Range(9, 17f); bool n = Random.value < .45f; Pyeondae(n ? Random.Range(1, 3) : Random.Range(2, 5), n); }
            if ((teoT -= dt) < 0) { teoT = Random.Range(.7f, 3.4f); float a = Random.Range(0, 6.283f), r = Random.Range(70, 130f); var p = mid + new Vector3(Mathf.Cos(a) * r, Random.Range(1, 9f), Mathf.Sin(a) * r); bul.Meolli(p, Random.Range(6, 13f)); so.Add((r / 340f, p, Random.Range(.28f, .5f))); }
            // 하늘로 올라가는 불빛 줄기. 먼 데서 줄줄이
            if ((ssT -= dt) < 0) { ssT = Random.value < .75f ? .09f : Random.Range(1.2f, 4); if (ssT > 1) ssA = Random.Range(0, 6.283f); var p = mid + new Vector3(Mathf.Cos(ssA) * 105, 3, Mathf.Sin(ssA) * 105); var q = p + (new Vector3(Mathf.Sin(ssA * 3 + Time.time * .5f) * 60, 95, Mathf.Cos(ssA * 2 + Time.time * .4f) * 60) - new Vector3(Mathf.Cos(ssA), 0, Mathf.Sin(ssA)) * 40); bul.Meonbit(p, q); }
        }
        for (int i = so.Count - 1; i >= 0; i--) { var s = so[i]; s.t -= dt; so[i] = s; if (s.t <= 0) { so.RemoveAt(i); GunSori.Na("meolli", s.p, s.v, Random.Range(.8f, 1.1f), 999, true); } }
        for (int i = bi.Count - 1; i >= 0; i--)
        {
            var b = bi[i]; b.T += dt; b.p += b.v * dt; b.t.position = b.p; b.t.rotation = Quaternion.LookRotation(b.v) * Quaternion.Euler(0, 0, 9 * Mathf.Sin(b.T * 1.7f + i)); b.gil.Insert(0, b.p); if (b.gil.Count > 90) b.gil.RemoveAt(90); var r = b.t.right * .30f * b.t.localScale.x; for (int j = 0; j < 2; j++) { b.l[j].positionCount = b.gil.Count; for (int q = 0; q < b.gil.Count; q++) b.l[j].SetPosition(q, b.gil[q] + r * (j == 0 ? 1 : -1)); } if (b.s && b.s.isPlaying) b.s.transform.position = b.p; if (b.na && b.T > 1.15f) { b.na = false; bihaenggi?.Invoke(); } if (b.T > 5.2f) { Object.Destroy(b.t.gameObject); foreach (var l in b.l) Object.Destroy(l.gameObject); bi.RemoveAt(i); }
        }
    }
    float ssA;
}
