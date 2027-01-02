using System.Collections.Generic;
using UnityEngine;

// 뽑기 3~5등 생김새. 펌프 물총 「물벼락」(49), 번쩍 칼 「불꽃용사」(50), 스티로폼 비행기 「갈매기 7호」(51). 모형은 blender/deul.py(dlx)
// 셋 다 원점이 손에 쥐는 데. 앞이 +z, 위가 +y. 뽑혀 나온 조각은 앞뒤가 반대라 반 바퀴 돌려 씀
public static class DeulMo
{
    public const int Chong = 49, Kal = 50, Bi = 51; public static bool Da(int k) => k >= Chong && k <= Bi; static readonly Quaternion Ban = Quaternion.Euler(0, 180, 0);
    public static Transform Jogak(string n, Transform up, float x, float y, float z) { var t = Stuff.One.Make(n, up); t.localPosition = new Vector3(x, y, z) * .01f; t.localRotation = Ban; return t; }
    static Shader tum, mul; public static Material Tum(Color c, float jin) { if (!tum) tum = Resources.Load<Shader>("Baeu/Tumyeong"); var m = new Material(tum); m.SetColor("_Mul", c); m.SetFloat("_Jin", jin); return m; }
    public static Material Mul() { if (!mul) mul = Resources.Load<Shader>("Baeu/Tongmul"); var m = new Material(mul); m.SetColor("_Mul", new Color(.50f, .62f, .70f)); m.SetFloat("_Jin", .50f); m.renderQueue = 2990;      /* 통보다 먼저 그려야 통 빛깔에 물듦 */ return m; }
    public static Transform Make(int k) => k == Chong ? ChongMo.Make().transform : k == Kal ? KalMo.Make().transform : BiMo.Make().transform;
    // 주머니랑 상품 그림에 쓸 한 덩어리. 칼은 편 것
    static Material talT, talK; public static void Hapchigi(int k, System.Action<Mesh, Matrix4x4, Material> f)
    {
        var s = Stuff.One; void P(string n, float x, float y, float z, Material m = null) { var g = s.Chu(n, out var q); f(g, Matrix4x4.TRS(new Vector3(x, y, z) * .01f, Ban, Vector3.one), m ? m : q); }
        if (!talT) talT = Tum(ChongMo.Tong, .42f); if (!talK) { talK = Tum(KalMo.Nal, .5f); talK.SetVector("_Gil", new Vector4(-.106f, 1, .34f)); talK.SetColor("_Bit", KalMo.Bul * .8f); }
        if (k == Chong) { P("dlg", 0, 0, 0); P("dlp", 0, 1.2f, 18.9f); P("dlt", 0, 3.9f, 5.2f); P("dlk", 0, 15.1f, 0, talT); P("dlo", 0, 14, 19, talT); } else if (k == Kal) { P("dls", 0, 0, 0); for (int i = 0; i < 3; i++) P("dl" + i, 0, 0, KalMo.Zari[i], talK); } else { P("dlb", 0, 0, 0); P("dle", 0, 2.2f, -33); }
    }
}

[DefaultExecutionOrder(99)]
public class ChongMo : MonoBehaviour
{
    public static readonly Color Tong = new Color(1, .42f, .10f); public const float Gil = .06f;      // 펌프가 오가는 길이
    public float pump, jug, mul = .9f, dang; Transform p, t, mt, mo; Material mtM, moM; Vector3 was, wasV, n = Vector3.up, nV; float chul;      // pump 0 앞으로 민 것, jug 눌린 바람 0~1, mul 물통 물 0~1, dang 방아쇠
    public Vector3 Chonggu => transform.TransformPoint(0, .083f, .434f); public Vector3 Pump => transform.TransformPoint(0, .012f, .189f - Gil * pump);
    public static ChongMo Make()
    {
        var g = new GameObject("펌프 물총"); var o = g.AddComponent<ChongMo>(); var u = g.transform; DeulMo.Jogak("dlg", u, 0, 0, 0); o.p = DeulMo.Jogak("dlp", u, 0, 1.2f, 18.9f); o.t = DeulMo.Jogak("dlt", u, 0, 3.9f, 5.2f); var tm = DeulMo.Tum(Tong, .22f);
        o.mt = DeulMo.Jogak("dlk", u, 0, 15.1f, 0); o.mt.localScale = Vector3.one * .955f; o.mt.name = "물"; o.mt.GetComponent<MeshRenderer>().sharedMaterial = o.mtM = DeulMo.Mul(); o.mo = DeulMo.Jogak("dlo", u, 0, 14, 19); o.mo.localScale = Vector3.one * .93f; o.mo.name = "물"; o.mo.GetComponent<MeshRenderer>().sharedMaterial = o.moM = DeulMo.Mul();
        foreach (var (k, y, z) in new[] { ("dlk", 15.1f, 0f), ("dlo", 14f, 19f) }) DeulMo.Jogak(k, u, 0, y, z).GetComponent<MeshRenderer>().sharedMaterial = tm; foreach (var r in new[] { o.mt, o.mo }) r.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; o.was = u.position; o.Maj(); return o;
    }
    void OnDestroy() { Destroy(mtM); Destroy(moM); }
    public void Maj() { p.localPosition = new Vector3(0, .012f, .189f - Gil * pump); t.localPosition = new Vector3(0, .039f, .052f - .011f * dang); t.localRotation = Quaternion.Euler(-7 * dang, 180, 0); Myeon(mt, mtM, mul, .068f, .046f); Myeon(mo, moM, .18f + jug * .62f, 0, .028f); }
    void Myeon(Transform q, Material m, float f, float l, float r) { float a = Mathf.Abs(Vector3.Dot(n, transform.forward)), h = (l * a + r) * transform.lossyScale.y; m.SetVector("_Myeon", new Vector4(n.x, n.y, n.z, Vector3.Dot(n, q.position) + (f <= .005f ? -9 : f * 2 - 1) * h)); }
    void LateUpdate()
    {
        float dt = Mathf.Min(Time.deltaTime, .04f); if (dt > 0) { var v = (transform.position - was) / dt; if (v.magnitude > 20) v = wasV; var a = Vector3.ClampMagnitude((v - wasV) / dt, 14); was = transform.position; wasV = v; nV += ((Vector3.up - a * .03f).normalized - n) * (150 * dt); nV *= Mathf.Exp(-3.2f * dt); n = (n + nV * dt).normalized; if (n.y < .5f) { n = Vector3.Slerp(n, Vector3.up, .3f).normalized; nV *= .5f; } }
        Maj();
    }
}

public class KalMo : MonoBehaviour
{
    public static readonly Color Nal = new Color(1, .30f, .14f), Bul = new Color(1.5f, .27f, .05f); public static readonly float[] Zari = { 10.6f, 32.0f, 52.6f }; static readonly float[] Jeop = { -10.6f, -9.8f, -8.8f };      // 편 자리, 접은 자리
    public float pyeo = 1, bul = 1, kkam; readonly Transform[] n = new Transform[3]; readonly Material[] m = new Material[3]; Light deung; float kk;      // pyeo 0 접음 1 폄, bul 켜짐, kkam 부딪혀서 깜빡이는 동안
    public Vector3 Kkeut => transform.TransformPoint(0, 0, Gil); public float Gil => Mathf.Lerp(.125f, .731f, pyeo); public Vector3 At(float u) => transform.TransformPoint(0, 0, Mathf.Lerp(.11f, Gil, u));
    public static KalMo Make(bool jeop = false)
    {
        var g = new GameObject("번쩍 칼"); var o = g.AddComponent<KalMo>(); DeulMo.Jogak("dls", g.transform, 0, 0, 0); for (int i = 0; i < 3; i++) { o.n[i] = DeulMo.Jogak("dl" + i, g.transform, 0, 0, Zari[i]); o.n[i].GetComponent<MeshRenderer>().sharedMaterial = o.m[i] = DeulMo.Tum(Nal, .62f); }
        o.deung = new GameObject("빛").AddComponent<Light>(); o.deung.transform.SetParent(g.transform, false); o.deung.transform.localPosition = new Vector3(0, 0, .34f); o.deung.type = LightType.Point; o.deung.range = 1.5f; o.deung.color = new Color(1, .42f, .18f); o.deung.shadows = LightShadows.None; if (jeop) { o.pyeo = 0; o.bul = 0; } o.Maj(); return o;
    }
    void OnDestroy() { foreach (var q in m) Destroy(q); }
    public void Maj()
    {
        float u = Mathf.Clamp01(pyeo) * 3; float z0 = Mathf.Lerp(Jeop[0], Zari[0], Mathf.Clamp01(u)), z1 = Mathf.Lerp(Jeop[1], z0 + 21.4f, Mathf.Clamp01(u - .4f) * 1.0f), z2; z1 = Mathf.Lerp(z0 + .8f, z0 + 21.4f, Mathf.Clamp01((u - .6f) / 1.4f)); z2 = Mathf.Lerp(z1 + 1.0f, z1 + 20.6f, Mathf.Clamp01((u - 1.6f) / 1.4f)); float b = bul * (kkam > 0 ? (Mathf.Sin(kk * 90) > 0 ? .15f : 1.5f) : 1);
        for (int i = 0; i < 3; i++) { float z = i == 0 ? z0 : i == 1 ? z1 : z2; n[i].localPosition = new Vector3(0, 0, z * .01f); m[i].SetVector("_Gil", new Vector4((z - 10.9f) * .01f, -1, .30f)); m[i].SetColor("_Bit", Bul * b); } deung.intensity = b * .14f * pyeo; deung.enabled = b > .02f;
    }
    void LateUpdate() { float dt = Time.deltaTime; kk += dt; kkam = Mathf.MoveTowards(kkam, 0, dt); Maj(); }
    // 휘두른 자리에 남는 빛. 다 끝난 자리를 매 장 적음(순서 100에서 부름). 한 장에 많이 돌아도 둥글게 이음
    const int Gn = 12; readonly Vector3[] ga = new Vector3[Gn], gb = new Vector3[Gn]; readonly float[] gt = new float[Gn]; int gn; Mesh gm; static Material gmt; static bool gEop; readonly System.Collections.Generic.List<Vector3> gp = new System.Collections.Generic.List<Vector3>(); readonly System.Collections.Generic.List<Vector2> gu = new System.Collections.Generic.List<Vector2>(); readonly System.Collections.Generic.List<Color32> gc = new System.Collections.Generic.List<Color32>(); readonly System.Collections.Generic.List<int> gi = new System.Collections.Generic.List<int>();
    public void Gil_(float dt)
    {
        if (gEop) return; if (!gmt) { var s = Resources.Load<Shader>("Baeu/Kalgil"); if (!s) { gEop = true; return; } gmt = new Material(s); } for (int i = 0; i < gn; i++) gt[i] += dt; for (int i = Mathf.Min(gn, Gn - 1); i > 0; i--) { ga[i] = ga[i - 1]; gb[i] = gb[i - 1]; gt[i] = gt[i - 1]; } gn = Mathf.Min(gn + 1, Gn); ga[0] = transform.TransformPoint(0, 0, .22f); gb[0] = Kkeut; gt[0] = 0; while (gn > 1 && gt[gn - 1] > .13f) gn--;
        if (gn < 3 || bul < .05f || pyeo < .5f || (gb[0] - gb[1]).magnitude + (gb[1] - gb[2]).magnitude < .06f && (gb[0] - gb[gn - 1]).magnitude < .25f) return; if (!gm) { gm = new Mesh { name = "칼빛" }; gm.MarkDynamic(); } gp.Clear(); gu.Clear(); gc.Clear(); gi.Clear(); Vector3 C(Vector3[] v, int i, float u) { Vector3 a = v[Mathf.Max(0, i - 1)], b = v[i], c = v[Mathf.Min(gn - 1, i + 1)], d = v[Mathf.Min(gn - 1, i + 2)]; return .5f * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u * u * u); }
        for (int i = 0; i < gn - 1; i++) for (int k = 0; k < 5; k++) { float u = k / 5f, t = Mathf.Lerp(gt[i], gt[i + 1], u); var q = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(1 - t / .13f) * bul)); gp.Add(C(ga, i, u)); gp.Add(C(gb, i, u)); gu.Add(new Vector2(t, 0)); gu.Add(new Vector2(t, 1)); gc.Add(q); gc.Add(q); int n = gp.Count; if (n >= 4) { gi.Add(n - 4); gi.Add(n - 3); gi.Add(n - 2); gi.Add(n - 3); gi.Add(n - 1); gi.Add(n - 2); } }
        gm.Clear(); gm.SetVertices(gp); gm.SetUVs(0, gu); gm.SetColors(gc); gm.SetTriangles(gi, 0); gm.bounds = new Bounds(transform.position, Vector3.one * 6); Graphics.DrawMesh(gm, Matrix4x4.identity, gmt, 0, null, 0, null, false, false);
    }
}

public class BiMo : MonoBehaviour
{
    public float kkori, biteul; Transform e; public Vector3 Kkori => e.TransformPoint(0, 0, .034f);      // 뒷날개 끝. 비튼 만큼은 biteul
    public static BiMo Make() { var g = new GameObject("스티로폼 비행기"); var o = g.AddComponent<BiMo>(); DeulMo.Jogak("dlb", g.transform, 0, 0, 0); o.e = DeulMo.Jogak("dle", g.transform, 0, 2.2f, -33); return o; }      // kkori 뒷날개 꺾은 만큼. +가 위로(들림)
    void LateUpdate() { e.localRotation = Quaternion.Euler(kkori, 180, biteul); }
}
