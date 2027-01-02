using System.Collections.Generic;
using UnityEngine;

// 군대놀이에서 상상으로 튀는 것들. 총구 불, 날아가는 빛줄기, 불똥은 그물 한 덩어리로 그리고 먼지랑 연기, 흙덩이는 알갱이로. 맞은 자리에는 자국이 남았다가 판이 끝나면 없어짐
public class GunBul
{
    struct Jul { public Vector3 a, d; public float far, t, w; public Color c; public bool meon; } struct Tti { public Vector3 p, v; public float t, life, w; } struct Kkot { public Vector3 p, f; public float t, k, life; public int s; }
    readonly List<Jul> jul = new List<Jul>(); readonly List<Tti> tti = new List<Tti>(); readonly List<Kkot> kkot = new List<Kkot>(); readonly Mesh me = new Mesh { name = "불빛" }; readonly List<Vector3> v = new List<Vector3>(); readonly List<Color> c = new List<Color>(); readonly List<int> t = new List<int>(); readonly Renderer r;
    public readonly Transform up; readonly ParticleSystem yeon, heuk; readonly Light[] deung = new Light[4]; readonly float[] deungT = new float[4], deungK = new float[4]; int dn;
    const int JaMax = 220, JaJ = 23; readonly Mesh jaM = new Mesh { name = "자국" }; readonly Vector3[] jaMo = new Vector3[JaJ], jaV = new Vector3[JaMax * JaJ], jaNo = new Vector3[JaMax * JaJ]; readonly Color[] jaC = new Color[JaMax * JaJ]; int jaI; bool jaB;
    static float U(float a, float b) => Random.Range(a, b);

    public GunBul(Transform up)
    {
        this.up = up; me.MarkDynamic(); var g = new GameObject("불빛"); g.transform.SetParent(up, false); g.AddComponent<MeshFilter>().sharedMesh = me; r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = Stuff.One.puffMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.sortingOrder = 6; var b = new MaterialPropertyBlock(); b.SetTexture("_BaseMap", Texture2D.whiteTexture); b.SetColor("_BaseColor", Color.white); r.SetPropertyBlock(b);
        ParticleSystem P(string n, float grav, int max, bool big) { var s = new GameObject(n).AddComponent<ParticleSystem>(); s.transform.SetParent(up, false); s.Stop(); var m = s.main; m.playOnAwake = false; m.loop = false; m.maxParticles = max; m.simulationSpace = ParticleSystemSimulationSpace.World; m.gravityModifier = grav; var e = s.emission; e.enabled = false; var sh = s.shape; sh.enabled = false; var o = s.colorOverLifetime; o.enabled = true; var q = new Gradient(); q.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, big ? new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .05f), new GradientAlphaKey(.55f, .5f), new GradientAlphaKey(0, 1) } : new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, .75f), new GradientAlphaKey(0, 1) }); o.color = q; if (big) { var z = s.sizeOverLifetime; z.enabled = true; var k = new AnimationCurve(new Keyframe(0, .35f, 0, 4), new Keyframe(.25f, .85f), new Keyframe(1, 1.5f)); z.size = new ParticleSystem.MinMaxCurve(1, k); var lv = s.limitVelocityOverLifetime; lv.enabled = true; lv.dampen = .12f; lv.limit = .5f; var ro = s.rotationOverLifetime; ro.enabled = true; ro.z = new ParticleSystem.MinMaxCurve(-.5f, .5f); } var rr = s.GetComponent<ParticleSystemRenderer>(); rr.sharedMaterial = Stuff.One.puffMat; rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; rr.maxParticleSize = 3; return s; }
        yeon = P("연기", -.012f, 1600, true); heuk = P("흙덩이", 1.3f, 900, false);
        for (int i = 0; i < 4; i++) { var l = new GameObject("불빛 등").AddComponent<Light>(); l.transform.SetParent(up, false); l.type = LightType.Point; l.shadows = LightShadows.None; l.intensity = 0; l.enabled = false; deung[i] = l; }
        { var rn = new System.Random(4); for (int i = 1; i < 12; i++) { float a = (i - 1) / 11f * 6.2832f, k = .7f + .5f * (float)rn.NextDouble(); jaMo[i] = new Vector3(Mathf.Cos(a) * k, Mathf.Sin(a) * k, 0); jaMo[i + 11] = jaMo[i] * 1.15f; } var jt = new int[JaMax * 198]; for (int q = 0, o = 0; q < JaMax; q++) for (int i = 0; i < 11; i++) { int a = q * JaJ, x = a + 1 + i, y = a + 1 + (i + 1) % 11; void Se(int e, int f, int g) { jt[o++] = e; jt[o++] = f; jt[o++] = g; jt[o++] = e; jt[o++] = g; jt[o++] = f; } Se(a, y, x); Se(x, y, x + 11); Se(y, y + 11, x + 11); } jaM.MarkDynamic(); jaM.vertices = jaV; jaM.normals = jaNo; jaM.colors = jaC; jaM.triangles = jt; jaM.bounds = new Bounds(Vector3.zero, Vector3.one * 400); var jg = new GameObject("자국"); jg.transform.SetParent(up, false); jg.AddComponent<MeshFilter>().sharedMesh = jaM; var jr = jg.AddComponent<MeshRenderer>(); jr.sharedMaterial = Stuff.One.puffMat; jr.receiveShadows = false; jr.SetPropertyBlock(b); jr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
    }
    public void Chiwo() { if (up) Object.Destroy(up.gameObject); Object.Destroy(me); Object.Destroy(jaM); }
    void Ja(Vector3 p, Vector3 n, float k) { var q = Quaternion.LookRotation(n) * Quaternion.Euler(0, 0, U(0, 360)); for (int i = 0; i < JaJ; i++) { bool keun = k > .15f; jaV[jaI * JaJ + i] = p + q * (jaMo[i] * (k * (i > 0 && i < 12 ? keun ? .42f : .68f : 1))); jaNo[jaI * JaJ + i] = n; jaC[jaI * JaJ + i] = new Color(.10f, .075f, .06f, i > 11 ? 0 : keun ? i == 0 ? .62f : .46f : .88f); } jaI = (jaI + 1) % JaMax; jaB = true; }

    void Deung(Vector3 p, Color q, float k, float range) { int i = dn++ % 4; deung[i].transform.position = p; deung[i].color = q; deung[i].range = range; deungK[i] = k; deungT[i] = 0; deung[i].enabled = true; }
    void Yeon(Vector3 p, Vector3 w, float size, float life, Color q) => yeon.Emit(new ParticleSystem.EmitParams { position = p, velocity = w, startSize = size, startLifetime = life, startColor = q, rotation = U(0, 360) }, 1);
    void Heuk(Vector3 p, Vector3 w, float size, float life, Color q) => heuk.Emit(new ParticleSystem.EmitParams { position = p, velocity = w, startSize = size, startLifetime = life, startColor = q }, 1);

    // 총구. f는 앞. nae는 내 눈앞 것이라 작게
    public void Chonggu(Vector3 p, Vector3 f, bool nae)
    {
        kkot.Add(new Kkot { p = p, f = f, k = nae ? .115f : .21f, life = .045f, s = Random.Range(0, 1000) }); Deung(p + f * .2f, new Color(1, .70f, .34f), nae ? 2.2f : 2.6f, 5); for (int i = 0; i < (nae ? 1 : 2); i++) Yeon(p + f * .05f, f * U(.5f, 1.3f) + Vector3.up * .15f, nae ? .07f : .16f, U(.25f, .5f), new Color(.86f, .84f, .80f, nae ? .10f : .24f)); for (int i = 0; i < 3; i++) tti.Add(new Tti { p = p, v = (f + Random.insideUnitSphere * .35f) * U(3, 8), life = U(.04f, .11f), w = .0016f });
    }
    // 날아가는 빛줄기. 세 발에 하나는 굵게
    public void Bitjul(Vector3 a, Vector3 b, Color q, bool gulk) { var d = b - a; float m = d.magnitude; if (m < .6f) return; jul.Add(new Jul { a = a, d = d / m, far = m, w = gulk ? .016f : .009f, c = q }); }
    public void Meonbit(Vector3 a, Vector3 b) { var d = b - a; float m = d.magnitude; jul.Add(new Jul { a = a, d = d / m, far = m, w = .05f, c = new Color(1, .52f, .18f), meon = true }); }
    public void Majeum(Vector3 p, Vector3 n, bool heuk_)
    {
        for (int i = 0; i < 2; i++) Yeon(p + n * .03f, n * U(.5f, 1.4f) + Random.insideUnitSphere * .25f, U(.12f, .24f), U(.4f, .9f), new Color(.80f, .72f, .60f, .42f)); for (int i = 0; i < 5; i++) Heuk(p + n * .02f, (n + Random.insideUnitSphere * .75f) * U(1, 3.4f), U(.010f, .030f), U(.3f, .7f), heuk_ ? new Color(.42f, .31f, .22f, 1) : new Color(.62f, .58f, .52f, 1)); for (int i = 0; i < 4; i++) tti.Add(new Tti { p = p + n * .01f, v = (n + Random.insideUnitSphere * .9f) * U(1.5f, 5), life = U(.08f, .22f), w = .0022f });
        Ja(p + n * .006f, n, U(.016f, .028f));
    }
    // 사람 몸에 맞은 것. 피 대신 흙먼지랑 나뭇잎
    public void Mom(Vector3 p, Vector3 n) { for (int i = 0; i < 3; i++) Yeon(p, n * U(.3f, 1) + Random.insideUnitSphere * .4f, U(.12f, .22f), U(.3f, .6f), new Color(.88f, .78f, .58f, .5f)); for (int i = 0; i < 5; i++) Heuk(p, (n + Random.insideUnitSphere) * U(.8f, 2.4f) + Vector3.up * .6f, U(.02f, .045f), U(.5f, 1), Color.Lerp(new Color(.36f, .50f, .20f), new Color(.72f, .56f, .24f), Random.value)); }
    // 펑. k가 1이면 솔방울, 1.7이면 포탄
    public void Pung(Vector3 p, float k)
    {
        kkot.Add(new Kkot { p = p + Vector3.up * .35f * k, f = Vector3.zero, k = 1.5f * k, life = .13f, s = Random.Range(0, 1000) }); Deung(p + Vector3.up * .6f, new Color(1, .62f, .28f), 9 * k, 13 * k); int n = (int)(26 * k);
        for (int i = 0; i < n; i++) { float a = U(0, 6.283f), u = Random.value; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); Yeon(p + Vector3.up * .15f + d * .2f, d * U(1, 4.2f) * k + Vector3.up * U(.3f, 5.5f) * u * k, U(.45f, 1.0f) * k, U(.6f, 1.5f), Color.Lerp(new Color(.50f, .42f, .33f, .46f), new Color(.26f, .22f, .20f, .40f), Random.value)); }
        for (int i = 0; i < 9 * k; i++) Yeon(p + Vector3.up * .4f + Random.insideUnitSphere * .3f * k, Random.insideUnitSphere * 1.6f * k + Vector3.up, U(.35f, .8f) * k, U(.16f, .32f), new Color(1, U(.45f, .75f), .2f, .9f));
        for (int i = 0; i < 34 * k; i++) Heuk(p + Vector3.up * .05f, (Random.insideUnitSphere + Vector3.up * 1.25f).normalized * U(2.5f, 8.5f) * Mathf.Sqrt(k), U(.03f, .10f), U(.8f, 1.6f), Color.Lerp(new Color(.36f, .26f, .18f), new Color(.54f, .42f, .30f), Random.value)); for (int i = 0; i < 26; i++) tti.Add(new Tti { p = p + Vector3.up * .2f, v = (Random.insideUnitSphere + Vector3.up * .6f).normalized * U(5, 15), life = U(.15f, .45f), w = .006f });
        Ja(p + Vector3.up * .012f, Vector3.up, .42f * k);
    }
    // 포탄이 떨어질 자리. 그늘이 점점 진해지고 좁아짐
    public void Geuneul(Vector3 p, float u) { geu.Add((p + Vector3.up * .03f, Mathf.Lerp(3.2f, .9f, u), Mathf.Lerp(.10f, .62f, u))); } readonly List<(Vector3 p, float r, float a)> geu = new List<(Vector3, float, float)>();
    // 멀리서 피어오르는 연기 기둥이랑 번쩍
    public void Gidung(Vector3 p, float w, float dt, ref float mo) { mo += dt * 5; while (mo > 1) { mo -= 1; Yeon(p + Random.insideUnitSphere * w * .3f, new Vector3(U(.5f, 1.4f), U(2.2f, 3.4f), U(-.2f, .4f)), U(3.2f, 5.5f) * w * .5f, U(6, 10), Color.Lerp(new Color(.13f, .12f, .13f, .62f), new Color(.30f, .26f, .24f, .5f), Random.value)); } }
    public void Meolli(Vector3 p, float k) { kkot.Add(new Kkot { p = p, f = Vector3.zero, k = k, life = .22f, s = Random.Range(0, 1000) }); for (int i = 0; i < 7; i++) Yeon(p + Random.insideUnitSphere * k * .3f, Random.insideUnitSphere * 1.5f + Vector3.up * 2, k * U(.5f, .9f), U(2, 4), new Color(.28f, .24f, .22f, .6f)); }

    public void T(Camera eye, float dt)
    {
        v.Clear(); c.Clear(); t.Clear(); if (!eye) return; var f = eye.transform.forward; var rt = eye.transform.right; var u_ = eye.transform.up; var ep = eye.transform.position;
        void Kkili(Vector3 a, Vector3 b, float wa, float wb, Color ca, Color cb) { var s = Vector3.Cross(b - a, (a + b) * .5f - ep); if (s.sqrMagnitude < 1e-12f) s = rt; s = s.normalized; int n = v.Count; v.Add(a - s * wa); v.Add(a + s * wa); v.Add(b + s * wb); v.Add(b - s * wb); c.Add(ca); c.Add(ca); c.Add(cb); c.Add(cb); t.Add(n); t.Add(n + 1); t.Add(n + 2); t.Add(n); t.Add(n + 2); t.Add(n + 3); t.Add(n); t.Add(n + 2); t.Add(n + 1); t.Add(n); t.Add(n + 3); t.Add(n + 2); }
        foreach (var (p, R_, al_) in geu) { int n = v.Count; v.Add(p); c.Add(new Color(.05f, .03f, .02f, al_)); for (int j = 0; j < 22; j++) { float a = j * 6.2832f / 22; v.Add(p + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * R_); c.Add(new Color(.05f, .03f, .02f, 0)); } for (int j = 0; j < 22; j++) { t.Add(n); t.Add(n + 1 + (j + 1) % 22); t.Add(n + 1 + j); t.Add(n); t.Add(n + 1 + j); t.Add(n + 1 + (j + 1) % 22); } } geu.Clear();
        for (int i = jul.Count - 1; i >= 0; i--) { var q = jul[i]; q.t += dt; jul[i] = q; float head = q.t * (q.meon ? 62 : 150) + 1.2f, tail = Mathf.Max(0, head - (q.meon ? 2.6f : 3.2f)); if (tail >= q.far) { jul.RemoveAt(i); continue; } head = Mathf.Min(head, q.far); var h = q.c * 3.4f; h.a = .95f; var e = q.c * 1.6f; e.a = 0; if (q.meon) h.a = e.a = Mathf.Clamp01((q.far - head) / 30); float w = q.meon ? q.w * Mathf.Max(1, Vector3.Distance(ep, q.a + q.d * head) * .045f) : q.w * Mathf.Clamp(Vector3.Distance(ep, q.a + q.d * head) * .10f, .6f, 2.2f); Kkili(q.a + q.d * tail, q.a + q.d * head, w * .2f, w, e, h); }
        for (int i = tti.Count - 1; i >= 0; i--) { var b = tti[i]; b.t += dt; if (b.t >= b.life) { tti.RemoveAt(i); continue; } b.v.y -= 9 * dt; b.v *= Mathf.Exp(-3 * dt); b.p += b.v * dt; tti[i] = b; float k = 1 - b.t / b.life; var h = new Color(4.6f, 2.8f, .9f, Mathf.Min(1, k * 3)); var e = h; e.a = 0; Kkili(b.p - b.v * .022f, b.p, 0, b.w, e, h); }
        for (int i = kkot.Count - 1; i >= 0; i--)
        {
            var q = kkot[i]; q.t += dt; float u = q.t / q.life; if (u >= 1) { kkot.RemoveAt(i); continue; } kkot[i] = q; var rn = new System.Random(q.s); float R() => (float)rn.NextDouble(); bool pung = q.f == Vector3.zero; float k = (pung ? Mathf.Min(q.k, .22f * Vector3.Distance(q.p, ep)) : q.k) * (pung ? .55f + .6f * u : 1), al = pung ? 1 - u * u : 1; var hot = new Color(5.5f, 4.1f, 2.0f, al); var mid = new Color(4.2f, 1.9f, .45f, al * .8f); var end = mid; end.a = 0;
            // 별 모양. 뾰족한 가지 여러 개랑 가운데 동그란 불
            int N = pung ? 13 : 6; for (int j = 0; j < N; j++) { float a = (j + R() * .7f) / N * 6.2832f, L = k * (.55f + .65f * R()); var d = rt * Mathf.Cos(a) + u_ * Mathf.Sin(a); var s = -rt * Mathf.Sin(a) + u_ * Mathf.Cos(a); float w = k * (pung ? .16f : .13f); int n = v.Count; v.Add(q.p - s * w); v.Add(q.p + s * w); v.Add(q.p + d * L); c.Add(hot); c.Add(hot); c.Add(end); t.Add(n); t.Add(n + 1); t.Add(n + 2); t.Add(n); t.Add(n + 2); t.Add(n + 1); }
            if (!pung) Kkili(q.p - q.f * .02f, q.p + q.f * k * 2.1f, k * .24f, k * .03f, hot, end); { const int M = 14; int n = v.Count; v.Add(q.p); c.Add(hot); for (int j = 0; j < M; j++) { float a = j * 6.2832f / M; v.Add(q.p + (rt * Mathf.Cos(a) + u_ * Mathf.Sin(a)) * k * .5f); c.Add(end); } for (int j = 0; j < M; j++) { t.Add(n); t.Add(n + 1 + (j + 1) % M); t.Add(n + 1 + j); t.Add(n); t.Add(n + 1 + j); t.Add(n + 1 + (j + 1) % M); } }
        }
        me.Clear(); me.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; me.SetVertices(v); me.SetColors(c); me.SetUVs(0, v); me.SetTriangles(t, 0); me.bounds = new Bounds(Vector3.zero, Vector3.one * 900); r.enabled = v.Count > 0;
        for (int i = 0; i < 4; i++) { if (!deung[i].enabled) continue; deungT[i] += dt; float k = 1 - deungT[i] / (deungK[i] > 5 ? .30f : .07f); if (k <= 0) { deung[i].enabled = false; continue; } deung[i].intensity = deungK[i] * k * k; }
        if (jaB) { jaB = false; jaM.vertices = jaV; jaM.normals = jaNo; jaM.colors = jaC; }
    }
}
