using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 저녁 빛. 어느 장면이든 0이면 낮, .55면 해 넘어갈 때, 1이면 어두워진 다음. 구운 빛은 그대로 두고 세기만 줄임
public partial class Iyagi
{
    class Nuk : MonoBehaviour { public System.Action off; void OnDestroy() => off?.Invoke(); }
    Nuk nuk; Light nSun; Quaternion nQ; Color nC, nTop, nMid, nLow, nSc, nFog, nA, nB, nD; float nBk, nI, nRefl, nEx, nBox; Material nSky; ColorAdjustments nCa; ProbeVolumesOptions nPv; ReflectionProbe nR; bool inside; readonly List<(Light l, float i)> nLamp = new List<(Light, float)>(); readonly List<(Light l, float i)> nNew = new List<(Light, float)>(); Material nBul; readonly List<Renderer> nAl = new List<Renderer>(); float nK;
    static Color L3(Color a, Color b, Color c, float k) => k < .55f ? Color.Lerp(a, b, k / .55f) : Color.Lerp(b, c, (k - .55f) / .45f); static float L3(float a, float b, float c, float k) => k < .55f ? Mathf.Lerp(a, b, k / .55f) : Mathf.Lerp(b, c, (k - .55f) / .45f);
    float Nt(string k, float d) => var.TryGetValue(k, out var s) ? F(s) : d;      // 밝기 맞춰 볼 때 대본에서 바꿔 봄
    public void Jeonyeok(float k)
    {
        k = Mathf.Clamp01(k); if (!nuk) { if (k <= 0) return; NukMake(); } if (Mathf.Abs(k - nK) < .002f) return; nK = k; float e = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0, .55f, k)), gone = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.58f, .86f, k)), on = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.50f, .80f, k));
        if (nSun) { var a = nQ.eulerAngles; nSun.transform.rotation = Quaternion.Euler(Mathf.Lerp(Mathf.DeltaAngle(0, a.x), inside ? 16 : 9, e), a.y, 0); nSun.color = Color.Lerp(nC, new Color(1, .47f, .20f), e); nSun.intensity = nI * Mathf.Lerp(1, .86f, e) * (1 - gone); if (scene is "Dan" or "Maeul" && k > .70f) { float m = Mathf.SmoothStep(0, 1, (k - .70f) / .08f); nSun.transform.rotation = Quaternion.Slerp(nSun.transform.rotation, Quaternion.Euler(50, a.y + 140, 0), m); nSun.color = Color.Lerp(nSun.color, new Color(.52f, .62f, 1), m); nSun.intensity = Mathf.Lerp(nSun.intensity, nI * Nt("밤달", .30f), m); nSun.shadowStrength = Mathf.Lerp(1, Nt("밤그늘", .45f), m); } }      // 단지는 가로등이 드물어서 달빛을 조금. 그늘이 새까매지지 않게 그림자도 옅게
        if (nSky) { nSky.SetColor("_Top", L3(nTop, new Color(.20f, .27f, .52f), new Color(.030f, .042f, .115f), k)); nSky.SetColor("_Mid", L3(nMid, new Color(.86f, .55f, .50f), new Color(.105f, .115f, .245f), k)); nSky.SetColor("_Low", L3(nLow, new Color(1.0f, .60f, .32f), new Color(.34f, .22f, .27f), k)); nSky.SetColor("_SunCol", L3(nSc, new Color(1, .46f, .18f), new Color(.10f, .06f, .08f), k)); nSky.SetFloat("_Exposure", L3(nEx, nEx * .92f, nEx * .80f, k)); if (nSun) nSky.SetVector("_SunDir", -nSun.transform.forward + Vector3.down * .06f * gone); }
        RenderSettings.ambientSkyColor = L3(nA, new Color(.42f, .40f, .58f), new Color(.085f, .10f, .20f), k); RenderSettings.ambientEquatorColor = L3(nB, new Color(.62f, .44f, .38f), new Color(.075f, .080f, .145f), k); RenderSettings.ambientGroundColor = L3(nD, new Color(.34f, .26f, .22f), new Color(.045f, .045f, .070f), k); RenderSettings.fogColor = L3(nFog, new Color(.78f, .52f, .44f), new Color(.080f, .085f, .165f), k); RenderSettings.reflectionIntensity = nRefl * L3(1, .70f, inside ? .45f : .22f, k); if (nR) nR.intensity = nBox * L3(1, .70f, inside ? .45f : .22f, k);
        nPv.intensityMultiplier.Override(inside ? L3(1, .96f, Nt("밤벽", 1.25f), k) : L3(1, .60f, Nt("밤벽", scene is "Dan" or "Maeul" ? .60f : .24f), k) * (Pocket.dongne ? L3(dnGeu, dnGeu * 1.35f, 1.4f, k) : 1)); /* 동네는 오래 노는 데라 그늘이 새까매지지 않게 */ nCa.colorFilter.Override(inside ? L3(Color.white, new Color(1.02f, .97f, .92f), new Color(1.02f, .98f, .91f), k) : L3(Color.white, new Color(1.03f, .95f, .92f), new Color(.93f, .96f, 1.07f), k)); float more = 0;
#if EOL
        if (EolPan.story) more = .75f;      // 뛰어다니는 판은 누가 어디 있는지 보여야 해서 조금 밝게
#endif
        if (cheot) more = Mathf.Lerp(.30f, .55f, k);
        nCa.postExposure.Override((inside ? scene == "Jip" ? L3(nBk, .08f, Nt("밤노출", .12f), k) : L3(nBk, nBk * .94f, nBk * .88f, k) : L3(0, .06f, Nt("밤노출", scene is "Dan" or "Maeul" ? .88f : .42f), k)) + more);
        foreach (var (l, i) in nLamp) if (l) l.intensity = i * Mathf.Lerp(1, inside ? scene == "Jip" ? Nt("밤등", 2.4f) : 1.2f : 1.5f, on); foreach (var (l, i) in nNew) if (l) l.intensity = i * on; if (nBul) nBul.SetColor("_BaseColor", new Color(1.75f, 1.22f, .62f) * on); foreach (var al in nAl) if (al) al.enabled = on > .04f;      /* 낮에는 안 그림. 불 꺼진 알이랑 창이 새까맣게 덮였음 */
        // 사람은 그린 색이라 따로 물들임. 집 안은 형광등이 있으니 조금만
        var t = inside ? L3(Color.white, new Color(1, .94f, .88f), new Color(.97f, .93f, .87f), k) : L3(Color.white, new Color(.98f, .76f, .62f), new Color(.40f, .42f, .60f), k); Shader.SetGlobalVector("_Dark", new Vector4(t.r, t.g, t.b, 1)); if (nSun && gu > 0 && scene is not ("Dan" or "Maeul")) nSun.shadowStrength = 1; if (nBich && nR) nR.intensity = 1; if (gu + halo + muji > 0 || jeot || nSky && nSky.GetFloat("_Over") > 0) Heurin(k);
    }
    void NukMake()
    {
        nBk = 0; foreach (var b in FindObjectsByType<Volume>(FindObjectsSortMode.None)) if (b.name == "화면 색" && b.sharedProfile && b.sharedProfile.TryGet<ColorAdjustments>(out var ba)) nBk = ba.postExposure.value; nuk = new GameObject("저녁").AddComponent<Nuk>(); left.Add(nuk.gameObject); inside = scene is "Jip" or "Oh" or "Pc" or "Gyo"; nK = -1; nLamp.Clear(); nNew.Clear(); nAl.Clear(); nBul = null; nSun = RenderSettings.sun; foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { if (!nSun) nSun = l; } else if (l.enabled) { nLamp.Add((l, l.intensity)); if (scene == "Jip") l.range *= 1.4f; } if (nSun) { nQ = nSun.transform.rotation; nC = nSun.color; nI = nSun.intensity; }
        var s0 = RenderSettings.skybox; nSky = null; if (s0 && s0.HasProperty("_Top")) { nSky = RenderSettings.skybox = new Material(s0); nTop = nSky.GetColor("_Top"); nMid = nSky.GetColor("_Mid"); nLow = nSky.GetColor("_Low"); nSc = nSky.GetColor("_SunCol"); nEx = nSky.GetFloat("_Exposure"); } nA = RenderSettings.ambientSkyColor; nB = RenderSettings.ambientEquatorColor; nD = RenderSettings.ambientGroundColor; nFog = RenderSettings.fogColor; anF = RenderSettings.fogDensity; nBich = false; done_ = -1; nRefl = RenderSettings.reflectionIntensity; nR = FindAnyObjectByType<ReflectionProbe>(); if (nR) nBox = nR.intensity;
        var v = nuk.gameObject.AddComponent<Volume>(); v.isGlobal = true; v.priority = 20; var pr = ScriptableObject.CreateInstance<VolumeProfile>(); v.profile = pr; nPv = pr.Add<ProbeVolumesOptions>(); nCa = pr.Add<ColorAdjustments>(); nCl = -1; nuk.off = () => { Shader.SetGlobalVector("_Dark", Vector4.zero); Shader.SetGlobalFloat("_Flat", 0); }; if (scene is "Dan" or "Maeul") DanBul(); if (scene is "Super" or "Maeul") SuperBul(); if (scene == "Maeul") HakBul();
    }
    public static float dnGeu = 1.4f;
    // 학원 상가 가게 안 형광등이랑 떡볶이 포장마차 알전구(자리는 BuildEol.Sang 것). 거리로 이어 붙일 때 등을 안 옮겨서 낮에도 안이 깜깜했음
    void HakBul()
    {
        void L(float x, float y, float z, float r, float k, Color c) { var l = new GameObject("학원 등").AddComponent<Light>(); l.type = LightType.Point; l.color = c; l.range = r; l.intensity = k; l.shadows = LightShadows.None; l.transform.position = new Vector3(x, y, z + 26.8f); l.transform.SetParent(nuk.transform, true); }
        var w = new Color(.93f, 1, .97f); foreach (var (x, z) in new[] { (-8.6f, 4.5f), (-5.6f, 4.5f), (-.6f, 4.5f), (2.4f, 4.5f), (-8f, 6.8f), (-4.6f, 6.8f), (-1.2f, 6.8f), (2.2f, 6.8f), (-3f, 4.4f), (-8.8f, 8.8f), (-6f, 8.8f), (.2f, 8.8f), (2.6f, 8.8f), (-3.3f, 8.8f), (-12.6f, -8f), (-9.9f, -7.9f), (-11.2f, -6.2f), (-11.2f, -9.8f) }) L(x, 2.15f, z, 3.8f, 1.7f, w); foreach (float x in new[] { -7.2f, -5.6f }) L(x, 1.75f, -1.8f, 2.4f, 1.6f, new Color(1, .78f, .48f));
    }
    void Deung1(Vector3 p, float power, float far, Color c) { var l = new GameObject("저녁 등").AddComponent<Light>(); l.type = LightType.Point; l.color = c; l.range = far; l.intensity = 0; l.shadows = LightShadows.None; l.transform.position = p; l.transform.SetParent(nuk.transform, true); nNew.Add((l, power)); }
    Material Bul() { if (nBul) return nBul; var src = Resources.Load<Material>("Baeu/code"); nBul = new Material(src); nBul.SetColor("_BaseColor", Color.black); return nBul; }

    // 단지. 창마다 불이 켜지고 가로등이 들어옴. 창 자리는 blender/danji.py랑 같은 숫자
    void DanBul()
    {
        var v = new List<Vector3>(); var t = new List<int>(); var r = new System.Random(5); bool dj = scene == "Maeul"; var J = dj ? ChDan.DanJa : Vector3.zero; void Q(Vector3 o, Quaternion q, float x, float y, float z, float w, float h) { int k = v.Count; o += J; foreach (var (a, b) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) v.Add(o + q * new Vector3(x + a * w / 2, y + b * h / 2, z)); t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3, k, k + 2, k + 1, k, k + 3, k + 2 }); }
        // 우리 동은 계단 쪽. 301호 부엌이랑 작은방은 꼭 켜짐
        foreach (float X in new[] { -9f, 9f }) for (int f = 0; f < 5; f++) { float z = .45f + f * 2.7f; foreach (int s in new[] { -1, 1 }) { bool us = X < 0 && f == 2 && s > 0; if (us || r.NextDouble() < .52) Q(Vector3.zero, Quaternion.identity, X + s * 3.0f, z + 1.65f, .090f, 1.40f, .95f); if (us || r.NextDouble() < .40) Q(Vector3.zero, Quaternion.identity, X + s * 6.3f, z + 1.45f, .090f, 1.90f, 1.35f); } if (f < 4) Q(Vector3.zero, Quaternion.identity, X, z + 2.7f + .84f, .205f, 1.45f, 1.05f); }
        // 건너편 동은 베란다 쪽
        foreach (var (o, y) in new[] { (new Vector3(0, 0, dj ? 47.5f : 21), 180f), (new Vector3(24.6f, 0, 10), -90f), (new Vector3(24.6f, 0, 50), -90f) }) if (dj || o.z < 30) for (int i = 0; i < 4; i++) for (int f = 0; f < 5; f++) { float X = -18 + 9 * (i + .5f), m = i % 2 == 1 ? -1 : 1, z = .45f + f * 2.7f; if (r.NextDouble() < .55) Q(o, Quaternion.Euler(0, y, 0), X - m * 1.35f, z + 1.78f, 1.092f, 5.0f, 1.42f); if (r.NextDouble() < .35) Q(o, Quaternion.Euler(0, y, 0), X + m * 3.05f, z + 1.40f, .090f, 2.0f, 1.45f); }
        var me_ = new Mesh { name = "켜진 창" }; me_.indexFormat = IndexFormat.UInt32; me_.SetVertices(v); me_.SetTriangles(t, 0); me_.RecalculateBounds(); nAl.Add(Ob("켜진 창", me_, Bul(), Vector3.zero, Quaternion.identity, Vector3.one, nuk.transform).GetComponent<Renderer>());
        foreach (var (x, z) in dj ? new[] { (7.6f, 14.6f), (-4.4f, 14.6f), (-17.4f, 14.6f), (12.6f, 20f), (-10.6f, 20f), (14.9f, 34.6f), (-14.2f, 33f), (4.7f, 42.6f), (-12.4f, 26.9f), (12.4f, 28.3f) } : new[] { (7.6f, 14.6f), (-4.4f, 14.6f), (-17.4f, 14.6f) }) { Deung1(J + new Vector3(x, 3.55f, z), 9f, 9.5f, new Color(1, .80f, .52f)); float ny = dj && (z > 42 || z > 26 && z < 29) ? 3.80f : 3.92f; nAl.Add(Ob("가로등 알", Ball_, Bul(), J + new Vector3(x, ny, z), Quaternion.identity, Vector3.one * (ny - 3.42f), nuk.transform).GetComponent<Renderer>()); } foreach (float x in new[] { -9f, 9f }) Deung1(J + new Vector3(x, 2.35f, .55f), 4f, 5.5f, new Color(1, .86f, .60f));
    }
    // 상가. 가게 안 불빛이 길로 나옴
    void SuperBul() { foreach (var (x, p, c) in new[] { (-.6f, 7f, new Color(1, .95f, .82f)), (-5.4f, 3.5f, new Color(.80f, .90f, 1)), (-10.4f, 4.5f, new Color(1, .72f, .66f)), (5.4f, 5f, new Color(1, .84f, .60f)) }) Deung1(new Vector3(x, 2.5f, 1.5f), p, 7, c); }
    static Mesh ball_; static Mesh Ball_ { get { if (!ball_) { var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); ball_ = g.GetComponent<MeshFilter>().sharedMesh; Destroy(g); } return ball_; } }

    // 오락기 순위표. 맨 위가 남의 것, 그다음이 우리 것
    (string, int)[] Sunwi() { int s = Mathf.Max(300, (int)N("첫점수")); if (N("첫점수") < 1) s = 9300; var n = var.TryGetValue("이름", out var w) && w.Length > 0 ? w : "DBK"; int top = Mathf.Max(41200, (s + 8000) / 100 * 100); return new[] { ("ZZZ", top), (n, s), ("AAA", s * 6 / 1000 * 100), ("AAA", s * 5 / 1000 * 100), ("AAA", s * 4 / 1000 * 100) }; }
    Orak Byeoldae() { Orak o = null; foreach (var q in FindObjectsByType<Orak>(FindObjectsSortMode.None)) if (q.kind == "별똥대" && !q.player && (!o || (q.transform.position - new Vector3(.02f, 0, -.74f)).sqrMagnitude < (o.transform.position - new Vector3(.02f, 0, -.74f)).sqrMagnitude)) o = q; return o; }
    void Sunwipyo(bool see) { var o = Byeoldae(); if (!o) { Note("오락기 없음"); return; } o.Rank_(Sunwi(), true); if (see) { var p = o.View; eye.Fix(p.position + p.rotation * Vector3.forward * .10f, p.position + p.rotation * Vector3.forward * 2, 30); } }
}
