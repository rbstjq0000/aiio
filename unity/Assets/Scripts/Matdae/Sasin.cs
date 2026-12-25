using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 상상 속 일기토. 제대로 당기면 내 팽이에서 청룡이, 덕배 팽이에서 백호가 홀로그램처럼 솟아 한판 붙고 도로 팽이로 들어감
// 여기는 보여 주기만 함. 팽이 싸움 계산이랑 결과는 안 건드림. 더 세게 쏜 쪽이 밀어붙이는 것만 맞춤
public class Sasin : MonoBehaviour
{
    public static readonly Color Blue = new Color(.22f, .78f, 1.0f), Gold = new Color(1.0f, .62f, .14f);
    public Yong yong; public Baekho ho; Material[] yMat, hMat; Material sky, beamA, beamB, glow; Renderer skyR, rA, rB; Light la, lb; Camera eye; Transform st; Texture2D hoop; MaterialPropertyBlock white; readonly List<(GameObject g, float t, float life, int kind, Color c)> bits = new List<(GameObject, float, float, int, Color)>();
    float open, clock, split, rush, ink, flash, cutY, cutH, on0, on1; Vector3 a0, b0, from; public Vector3 Him, Me; public float clash;      // 0이면 비김, +면 내가 밀어붙임

    public static Renderer Skin(GameObject g, Mesh m, Material[] a, int order) { g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = a; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.sortingOrder = order; return r; }
    // 재질 둘. 하나는 깊이만 먼저 찍어서 비쳐도 속이 안 보이게
    static Material[] Holo(Material m, Color c) { var z = new Material(m) { renderQueue = 3010 }; z.SetFloat("_ZOut", 1); z.SetFloat("_ColorOut", 0); var p = new Material(m) { renderQueue = 3011 }; p.SetFloat("_ZOut", 0); p.SetFloat("_ColorOut", 15); foreach (var q in new[] { z, p }) { q.SetColor("_Tint", c); q.SetFloat("_Wash", c == Gold ? .45f : 1); } return new[] { z, p }; }

    public static Sasin Make(Transform stage, Mesh yMesh, Material yMat, GameObject hModel, Material hMat, Material storm, Material beam, Material glow, Camera eye)
    {
        var s = new GameObject("상상").AddComponent<Sasin>(); s.transform.SetParent(stage, false); s.st = stage; s.eye = eye; s.glow = glow; s.yMat = Holo(yMat, Blue); s.hMat = Holo(hMat, Gold); s.yong = Yong.Make(stage, yMesh, s.yMat, 1.22f); s.ho = Baekho.Make(stage, hModel, s.hMat, 1.18f); s.white = new MaterialPropertyBlock(); s.white.SetTexture("_BaseMap", Texture2D.whiteTexture);
        var q = new GameObject("먹구름"); q.transform.SetParent(stage, false); s.sky = new Material(storm); s.skyR = Skin(q, Quad(.5f), new[] { s.sky }, 0); s.skyR.localBounds = new Bounds(Vector3.zero, Vector3.one * 20); s.rA = Beam(stage, s.beamA = new Material(beam), Blue); s.rB = Beam(stage, s.beamB = new Material(beam), Gold); s.la = Lamp(stage, Blue); s.lb = Lamp(stage, Gold); s.Show(false); return s;
    }
    static Mesh Quad(float k) => new Mesh { vertices = new[] { new Vector3(-k, -k, 0), new Vector3(-k, k, 0), new Vector3(k, k, 0), new Vector3(k, -k, 0) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, colors = new[] { Color.white, Color.white, Color.white, Color.white } };
    static Light Lamp(Transform st, Color c) { var l = new GameObject("팽이 빛").AddComponent<Light>(); l.transform.SetParent(st, false); l.type = LightType.Point; l.color = c; l.range = 1.6f; l.intensity = 0; l.shadows = LightShadows.None; return l; }
    static Renderer Beam(Transform st, Material m, Color c)
    {
        const int A = 48, B = 10; var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { float q = j / (float)B, a = i * Mathf.PI * 2 / A, r = .022f + .34f * Mathf.Pow(q, 1.25f); v.Add(new Vector3(Mathf.Cos(a) * r, q * 1.35f, Mathf.Sin(a) * r)); n.Add(new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a))); uv.Add(new Vector2(i / (float)A, q)); if (i < A && j < B) { int k = j * (A + 1) + i; t.AddRange(new[] { k, k + A + 1, k + 1, k + 1, k + A + 1, k + A + 2 }); } }
        var e = new Mesh(); e.SetVertices(v); e.SetNormals(n); e.SetUVs(0, uv); e.SetTriangles(t, 0); m.SetColor("_Tint", c); var g = new GameObject("빛기둥"); g.transform.SetParent(st, false); return Skin(g, e, new[] { m }, 1);
    }
    void Show(bool on) { skyR.enabled = rA.enabled = rB.enabled = la.enabled = lb.enabled = on; if (!on) { yong.body.enabled = ho.body.enabled = false; foreach (var b in bits) Destroy(b.g); bits.Clear(); } }
    public void Gone() { StopAllCoroutines(); Show(false); }

    void Draw(float dt)
    {
        clock += dt; yong.clock = ho.clock = clock; if (yong.body.enabled) yong.Lay(); if (ho.body.enabled) ho.Lay(); flash = Mathf.MoveTowards(flash, 0, dt * 5); float low = st.position.y;
        foreach (var (m, c) in new[] { (yMat, cutY), (hMat, cutH) }) foreach (var q in m) { q.SetFloat("_Clock", clock); q.SetFloat("_Cut", low + c); q.SetFloat("_Low", low + .05f); q.SetFloat("_Ink", ink); q.SetFloat("_Glitch", glitch); }
        glitch = Mathf.MoveTowards(glitch, 0, dt * 3.2f); beamA.SetFloat("_On", on0 * (ink > 0 ? 0 : 1)); beamB.SetFloat("_On", on1 * (ink > 0 ? 0 : 1)); beamA.SetFloat("_Clock", clock); beamB.SetFloat("_Clock", clock + 3); rA.transform.localPosition = a0; rB.transform.localPosition = b0; la.transform.localPosition = a0 + Vector3.up * .16f; lb.transform.localPosition = b0 + Vector3.up * .16f; float fl = .85f + .15f * Mathf.Sin(clock * 31); la.intensity = on0 * 1.5f * fl; lb.intensity = on1 * 1.5f * fl;
        var v = eye.WorldToViewportPoint(st.TransformPoint(from)); sky.SetVector("_From", v); sky.SetVector("_Pan", st.position); bool alone0 = split <= 0 && !ho.body.enabled, alone1 = split <= 0 && ho.body.enabled; sky.SetVector("_Him", new Vector4(Him.x, Him.y, Him.z, alone0 ? 1 : 0)); sky.SetVector("_Me", new Vector4(Me.x, Me.y, Me.z, alone1 ? 1 : 0)); sky.SetColor("_ColA", split <= 0 && on1 > on0 ? new Color(1, .40f, .06f) : new Color(.10f, .45f, 1)); sky.SetFloat("_On", open); sky.SetFloat("_Clock", clock); sky.SetFloat("_Flash", flash); sky.SetFloat("_Split", split); sky.SetFloat("_Rush", rush); sky.SetFloat("_Ink", ink); sky.SetFloat("_Mid", eye.WorldToViewportPoint(st.TransformPoint(new Vector3(clash * .10f, .6f, 0))).x); for (int i = bits.Count - 1; i >= 0; i--) { var b = bits[i]; b.t += dt; if (b.t >= b.life) { Destroy(b.g); bits.RemoveAt(i); continue; } bits[i] = b; float q = b.t / b.life; b.g.SetActive(ink <= 0 && (b.kind > 0 || b.t < .05f || b.t > .075f)); if (b.kind > 0 && b.kind < 3) { b.g.transform.rotation = eye.transform.rotation; b.g.transform.localScale = Vector3.one * Mathf.Lerp(.05f, b.kind == 2 ? 2.4f : .75f, 1 - (1 - q) * (1 - q)); var m = new MaterialPropertyBlock(); m.SetTexture("_BaseMap", hoop); m.SetColor("_BaseColor", new Color(b.c.r * 1.8f, b.c.g * 1.8f, b.c.b * 1.8f, .9f * (1 - q))); b.g.GetComponent<Renderer>().SetPropertyBlock(m); } }
    }
    float glitch;

    // 번개랑 퍼지는 고리
    void Bolt(Vector3 a, Vector3 b, Color c, float w = .016f)
    {
        var d = Vector3.Cross(b - a, eye.transform.forward).normalized; float L = (b - a).magnitude; var pt = new List<Vector3>(); for (int i = 0; i <= 9; i++) pt.Add(Vector3.Lerp(a, b, i / 9f) + d * (i % 9 == 0 ? 0 : Random.Range(-.085f, .085f) * L)); var g = new GameObject("번개"); g.transform.SetParent(st, false); Strip(g, pt, w, new Color(c.r * 2.2f, c.g * 2.2f, c.b * 2.2f, .95f), 0, d); Strip(g, pt, w * .4f, new Color(5, 5, 5), -.004f, d); bits.Add((g, 0, .13f, 0, c));
    }
    void Strip(GameObject g, List<Vector3> pt, float w, Color c, float near, Vector3 r)
    {
        var o = new GameObject("줄기"); o.transform.SetParent(g.transform, false); var v = new List<Vector3>(); var t = new List<int>(); var k = new List<Color>(); for (int i = 0; i < pt.Count; i++) { float q = w * (1 - .75f * i / (pt.Count - 1f)); var z = pt[i] + eye.transform.forward * near; v.Add(o.transform.InverseTransformPoint(z - r * q)); v.Add(o.transform.InverseTransformPoint(z + r * q)); k.Add(c); k.Add(c); if (i > 0) { int j = i * 2; t.AddRange(new[] { j - 2, j, j - 1, j - 1, j, j + 1, j - 2, j - 1, j, j - 1, j + 1, j }); } }
        var m = new Mesh(); m.SetVertices(v); m.SetColors(k); m.SetTriangles(t, 0); m.uv = new Vector2[v.Count]; m.RecalculateBounds(); var e = Skin(o, m, new[] { glow }, near < 0 ? 4 : 3); white.SetColor("_BaseColor", Color.white); e.SetPropertyBlock(white);
    }
    // 눈이 번쩍. 가로로 긴 빛줄기
    void Glint(System.Func<Vector3> at, Color c) => StartCoroutine(Glint_(at, c));
    IEnumerator Glint_(System.Func<Vector3> at, Color c)
    {
        var g = new GameObject("눈빛"); g.transform.SetParent(st, false); var v = new List<Vector3>(); var k = new List<Color>(); var t = new List<int>(); void Star(float w, float h, Color q) { int n = v.Count; v.AddRange(new[] { new Vector3(-w, 0, 0), new Vector3(0, h, 0), new Vector3(w, 0, 0), new Vector3(0, -h, 0) }); for (int i = 0; i < 4; i++) k.Add(q); t.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); } Star(1, .030f, new Color(c.r * 2.5f, c.g * 2.5f, c.b * 2.5f, .9f)); Star(.10f, .34f, new Color(c.r * 2, c.g * 2, c.b * 2, .8f)); Star(.55f, .016f, new Color(6, 6, 6)); Star(.09f, .09f, new Color(6, 6, 6));
        var m = new Mesh(); m.SetVertices(v); m.SetColors(k); m.SetTriangles(t, 0); m.uv = new Vector2[v.Count]; var r = Skin(g, m, new[] { glow }, 6); white.SetColor("_BaseColor", Color.white); r.SetPropertyBlock(white); bits.Add((g, 0, .40f, 3, c)); for (float x = 0; x < .40f && g; x += Time.unscaledDeltaTime) { float q = x / .40f, s = Mathf.Max(0, Mathf.Sin(Mathf.Clamp01(q * 1.02f) * Mathf.PI)); g.transform.position = at() - eye.transform.forward * .06f; g.transform.rotation = eye.transform.rotation * Quaternion.Euler(0, 0, -8); g.transform.localScale = new Vector3(.50f * s, .50f * Mathf.Sqrt(s), 1); yield return null; }
    }
    void Wave(Vector3 at, Color c, bool big = false)
    {
        if (!hoop) { const int Z = 256; hoop = new Texture2D(Z, Z, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[Z * Z]; for (int y = 0; y < Z; y++) for (int x = 0; x < Z; x++) { float a = (x - 127.5f) / 128, b = (y - 127.5f) / 128, q = Mathf.Sqrt(a * a + b * b), k = Mathf.Clamp01((.030f - Mathf.Abs(q - .92f)) / .014f); px[y * Z + x] = new Color32(255, 255, 255, (byte)(255 * k)); } hoop.SetPixels32(px); hoop.Apply(); }
        var g = new GameObject("고리"); g.transform.SetParent(st, false); g.transform.position = at; Skin(g, Quad(1), new[] { glow }, 5); bits.Add((g, 0, big ? .5f : .42f, big ? 2 : 1, c));
    }

    // ── 차례 ── 청룡 솟음 → 백호 솟음 → 마주 섬 → 내달림 → 부딪힘 → 힘겨루기 → 도로 팽이로. full이 아니면 마주 서는 데부터
    public enum Cue { Dragon, DragonRoar, Tiger, TigerRoar, Face, Charge, Hit, Push, Back, End }
    static float E(float u) { u = Mathf.Clamp01(u); return 1 - Mathf.Pow(1 - u, 3); } static float Smooth(float u) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(u));
    public IEnumerator Fight(Vector3 a, Vector3 b, bool full, System.Func<float> speed, System.Action<Cue> cue, System.Action<float> each)
    {
        a0 = a; b0 = b; from = a; open = split = rush = ink = flash = glitch = on0 = on1 = 0; clock = Random.value * 9; cutY = cutH = 99; Show(true); yong.body.enabled = ho.body.enabled = false; float bolt = .3f; float Dt() => Mathf.Min(.04f, Time.unscaledDeltaTime) * speed(); IEnumerator Run(float sec, System.Action<float, float> f) { for (float t = 0; t < sec;) { float dt = Dt(); t += dt; open = Mathf.MoveTowards(open, 1, dt * 2.6f); f(t / sec, dt); Draw(dt); each(dt); yield return null; } }
        void Sky(float dt, float gap) { bolt -= dt; if (bolt < 0) { bolt = Random.Range(.6f, 1.4f) * gap; var r = eye.transform.right; var p = eye.transform.position + eye.transform.forward * 2.6f + r * Random.Range(-1.6f, 1.6f) + Vector3.up * 1.4f; Bolt(p, p + r * Random.Range(-.4f, .4f) - Vector3.up * Random.Range(.8f, 1.5f), split > 0 ? Vector3.Dot(p - st.position, eye.transform.right) < 0 ? Blue : Gold : on1 > .1f ? Gold : Blue); } }

        if (full)
        {
            // 청룡. 팽이에서 감아 올라 위에서 이쪽을 내려다보며 울부짖음
            var c = new List<Vector3> { a }; for (int i = 1; i <= 9; i++) { float t = i / 9f, w = (150 + t * 430) * Mathf.Deg2Rad, r = Mathf.Lerp(.03f, .30f, Mathf.Pow(t, .7f)); c.Add(a + new Vector3(Mathf.Cos(w) * r - .10f * t, .05f + .62f * t, Mathf.Sin(w) * r + .06f * t)); } c.Add(new Vector3(-.56f, .88f, .14f)); c.Add(new Vector3(-.50f, 1.06f, .02f)); int hold = c.Count; c.Add(new Vector3(-.32f, 1.05f, -.10f)); c.Add(new Vector3(-.10f, .96f, -.20f)); c.Add(new Vector3(.14f, .86f, -.28f)); yong.Path(c, hold, Vector3.up);
            yong.now = 0; yong.jaw = 6; cue(Cue.Dragon); bool roar = false; yield return Run(1.75f, (u, dt) => { float t = u * 1.75f; on0 = Mathf.MoveTowards(on0, 1, dt * 4); yong.body.enabled = t > .14f; yong.now = yong.Stop * E((t - .14f) / .95f) + .10f * Smooth((t - .9f) / .8f); if (!roar && t > .92f) { roar = true; glitch = .35f; cue(Cue.DragonRoar); Glint(() => yong.Eye(eye.transform.position), Blue); Wave(yong.Mouth, Blue); StartCoroutine(Waves(() => yong.Mouth, Blue)); } yong.jaw = Mathf.Lerp(yong.jaw, roar && u < .93f ? 36 + 3 * Mathf.Sin(clock * 55) : 5, 1 - Mathf.Exp(-20 * dt)); Sky(dt, .5f); });
            // 백호. 아래에서 위로 그려지며 나타나 앞발을 들고 울부짖음
            yong.body.enabled = false; on0 = 0; from = b; ho.transform.localPosition = new Vector3(b.x + .30f, .04f, b.z + .02f); ho.transform.localRotation = Quaternion.LookRotation(new Vector3(-.62f, 0, -.55f)); ho.Set(Baekho.Crouch, 1); ho.body.enabled = true; cutH = 0; cue(Cue.Tiger); roar = false; yield return Run(1.75f, (u, dt) => { float t = u * 1.75f; on1 = Mathf.MoveTowards(on1, 1, dt * 4); cutH = Mathf.Lerp(.02f, 1.7f, Smooth((t - .08f) / .75f)); if (t < .82f) glitch = Mathf.Max(glitch, .12f); else if (!roar) { roar = true; cutH = 99; glitch = .35f; cue(Cue.TigerRoar); Glint(() => ho.Eye(eye.transform.position), Gold); Wave(ho.Mouth, Gold); StartCoroutine(Waves(() => ho.Mouth, Gold)); } if (roar) { cutH = 99; ho.Set(Baekho.Roar, 1 - Mathf.Exp(-13 * dt)); } Sky(dt, .5f); });
        }
        // 마주 섬. 화면이 반으로 갈리고 왼쪽 청룡, 오른쪽 백호
        const float Z = -.10f; float ax = 0; var p2 = new List<Vector3> { a, a + new Vector3(-.06f, .16f, .05f), new Vector3(-.55f, .30f, .14f), new Vector3(-1.08f, .50f, .12f), new Vector3(-1.20f, .92f, .02f), new Vector3(-1.00f, 1.20f, Z + .02f) }; int h2 = p2.Count; p2.Add(new Vector3(-.74f, 1.20f, Z)); p2.Add(new Vector3(-.50f, 1.10f, Z)); p2.Add(new Vector3(-.24f, 1.04f, Z)); p2.Add(new Vector3(.06f, 1.02f, Z)); p2.Add(new Vector3(.40f, 1.02f, Z)); yong.Path(p2, h2, Vector3.up);
        yong.body.enabled = ho.body.enabled = true; cutY = cutH = full ? 99 : 0; split = 1; on0 = on1 = 1; open = 1; ho.transform.localRotation = Quaternion.LookRotation(Vector3.left); ho.Set(Baekho.Crouch, 1); yong.jaw = 8; float from2 = full ? yong.Stop - .12f : yong.Stop * .45f; cue(Cue.Face); bool lit = false; float X = 1.30f;
        yield return Run(full ? .95f : .85f, (u, dt) => { if (!full) { cutY = cutH = Mathf.Lerp(.02f, 1.9f, Smooth(u * 1.5f)); if (u < .6f) glitch = Mathf.Max(glitch, .10f); else cutY = cutH = 99; } yong.now = Mathf.Lerp(from2, yong.Stop - .02f, E(u * 1.25f)); yong.jaw = 12 + 6 * Mathf.Sin(clock * 6); ho.transform.localPosition = new Vector3(X, .10f, Z); rush = u * .25f; if (!lit && u > .62f) { lit = true; Glint(() => yong.Eye(eye.transform.position), Blue); Glint(() => ho.Eye(eye.transform.position), Gold); } Sky(dt, .4f); });
        // 뒤로 살짝 빼다가 내달림
        cue(Cue.Charge); bool cut = false; float reach = .40f; yield return Run(.42f, (u, dt) => { float back = Mathf.Sin(Mathf.Clamp01(u / .4f) * Mathf.PI) * .07f, go = Mathf.Pow(Mathf.Clamp01((u - .32f) / .68f), 2.2f); yong.now = yong.Stop - .02f - back + reach * go; yong.jaw = Mathf.Lerp(12, 40, go); ho.Set(u < .32f ? Baekho.Crouch : Baekho.Leap, 1 - Mathf.Exp(-(u < .32f ? 10 : 20) * dt)); ho.transform.localPosition = new Vector3(X + back - .34f * go, .10f, Z); rush = Mathf.Lerp(.25f, 1, go); if (!cut && u > .36f) { cut = true; glitch = .2f; } });
        // 부딪힘. 두 장면만 색을 뒤집고 잠깐 멈춤
        ho.Set(Baekho.Claw, .75f); ink = 1; cue(Cue.Hit); Draw(0); for (float t = 0; t < .085f; t += Time.unscaledDeltaTime) { each(0); yield return null; } ink = 2; Draw(0); for (float t = 0; t < .070f; t += Time.unscaledDeltaTime) { each(0); yield return null; } ink = 0; var mid = st.TransformPoint(new Vector3(.06f, 1.04f, Z - .12f)); Wave(mid, Color.white, true); Wave(mid, clash >= 0 ? Blue : Gold); flash = 1; glitch = .5f; rush = .3f; cue(Cue.Push);
        // 힘겨루기. 더 세게 쏜 쪽이 밀어붙임
        float spark = 0; yield return Run(full ? 1.15f : .75f, (u, dt) => { float push = Smooth(u * 1.1f) * clash * .26f, jit = Mathf.PerlinNoise(clock * 23, 0) - .5f; ax = push; yong.now = yong.Stop - .02f + reach + .05f + push * .8f + jit * .02f; yong.jaw = 34 + 8 * jit; ho.tremble = 1; ho.Set(Baekho.Claw, 1 - Mathf.Exp(-16 * dt)); ho.transform.localPosition = new Vector3(X - .34f + push + jit * .012f, .10f, Z); spark -= dt; if (spark < 0) { spark = Random.Range(.03f, .08f); var m = st.TransformPoint(new Vector3(.06f + push, 1.02f, Z - .14f)); var d = (Vector3)Random.insideUnitCircle.normalized; Bolt(m, m + (eye.transform.right * d.x + Vector3.up * d.y) * Random.Range(.25f, .65f), Random.value < .5f ? Blue : Gold, .011f); } Sky(dt, .4f); });
        // 터지면서 위에서부터 꺼지고 빛이 팽이로 빨려 듦
        ho.tremble = 0; cue(Cue.Back); Wave(st.TransformPoint(new Vector3(.06f + ax, 1.02f, Z - .12f)), Color.white, true); flash = 1; glitch = 1; float n0 = yong.now; yield return Run(.42f, (u, dt) => { yong.now = n0 - .5f * u * u; cutY = cutH = Mathf.Lerp(1.7f, -.05f, Mathf.Pow(u, .8f)); glitch = Mathf.Max(glitch, .3f); on0 = on1 = 1 + .8f * u; ho.transform.localPosition += new Vector3(.5f, 0, 0) * dt; rush = .3f * (1 - u); });
        yong.body.enabled = ho.body.enabled = false; cue(Cue.End); from = a; for (float x = 0; x < .30f;) { float dt = Mathf.Min(.04f, Time.unscaledDeltaTime); x += dt; open = 1 - Smooth(x / .30f); split = 0; on0 = on1 = 1.8f * (1 - x / .30f); Draw(dt); each(dt); yield return null; }
        Show(false);
    }
    IEnumerator Waves(System.Func<Vector3> at, Color c) { for (int i = 0; i < 2; i++) { yield return new WaitForSecondsRealtime(.17f); if (skyR.enabled) Wave(at(), c); } }
}
