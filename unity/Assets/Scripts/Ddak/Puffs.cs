using UnityEngine;

// 바닥에 그린 분필 동그라미. 울퉁불퉁한 바닥을 따라 휨
public class Ring
{
    readonly GameObject g; readonly Mesh mesh; readonly System.Func<float, float, float> floor; readonly Vector3[] v = new Vector3[N * N]; const int N = 14; readonly Material b; readonly Renderer r;

    public Ring(Transform stage, Material m, System.Func<float, float, float> floor, int bold = 0)
    {
        this.floor = floor; g = new GameObject("겨눈 데"); g.transform.SetParent(stage, false); mesh = new Mesh(); mesh.MarkDynamic(); var uv = new Vector2[N * N]; var tri = new int[(N - 1) * (N - 1) * 6]; int k = 0;
        for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { uv[j * N + i] = new Vector2(i, j) / (N - 1f); if (i < N - 1 && j < N - 1) { int a = j * N + i; tri[k++] = a; tri[k++] = a + N; tri[k++] = a + N + 1; tri[k++] = a; tri[k++] = a + N + 1; tri[k++] = a + 1; } }
        mesh.vertices = v; mesh.uv = uv; var white = new Color32[N * N]; for (int i = 0; i < white.Length; i++) white[i] = new Color32(255, 255, 255, 255); mesh.colors32 = white; mesh.triangles = tri; mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 3); g.AddComponent<MeshFilter>().sharedMesh = mesh; r = g.AddComponent<MeshRenderer>(); b = new Material(m); r.sharedMaterial = b;      // 전에는 유니티 안에서만 보이고 켜 볼 파일에서는 안 보였음. 꼭짓점 색 넣고 재질을 따로 써서 고침
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        // 분필 자국은 그때 그려 씀
        const int S = 256; var t = new Texture2D(S, S, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[S * S]; for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float dx = (x - 127.5f) / 128, dy = (y - 127.5f) / 128, q = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx), w = q - (.80f + .018f * Mathf.Sin(a * 3 + 1) + .010f * Mathf.Sin(a * 7)); float line = Mathf.Clamp01(1.25f - Mathf.Abs(w) / .052f), chalk = Mathf.PerlinNoise(x * .22f, y * .22f) * .7f + Mathf.PerlinNoise(x * .61f + 9, y * .61f) * .5f, dot = Mathf.Clamp01(1.3f - q / .065f); px[y * S + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(Mathf.Max(line, dot) * Mathf.Clamp01(chalk * 2.4f - .35f)))); }
        // 1은 검은 테두리 두른 굵은 동그라미, 2는 꽉 찬 점
        if (bold > 0) for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float dx = (x - 127.5f) / 128, dy = (y - 127.5f) / 128, q = Mathf.Sqrt(dx * dx + dy * dy), w = bold == 1 ? Mathf.Abs(q - .80f) : Mathf.Max(0, q - .46f); float half = bold == 1 ? .085f : .10f; byte l = (byte)(255 * Mathf.Clamp01((half - w) / .02f)); px[y * S + x] = new Color32((byte)Mathf.Max(l, 26), (byte)Mathf.Max(l, 18), (byte)Mathf.Max(l, 14), (byte)(255 * Mathf.Clamp01((half + .075f - w) / .03f))); }
        t.SetPixels32(px); t.Apply(); b.SetTexture("_BaseMap", t); g.SetActive(false);
    }

    public void Set(Vector2 at, float rad, Color c)
    {
        if (!g.activeSelf) g.SetActive(true); float h = rad / .80f; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float x = at.x + (i / (N - 1f) * 2 - 1) * h, z = at.y + (j / (N - 1f) * 2 - 1) * h; v[j * N + i] = new Vector3(x, floor(x, z) + .0045f, z); }
        mesh.vertices = v; b.SetColor("_BaseColor", c);
    }
    public void Hide() { if (g) g.SetActive(false); }
}

// 먼지, 종이 부스러기, 물방울
public class Puffs
{
    readonly ParticleSystem dust, bits, water; readonly Transform stage;

    public Puffs(Transform stage, Material m)
    {
        this.stage = stage; dust = New("흙먼지", m, .55f, 1.15f, .05f, .13f, -.02f, 3.2f, true); bits = New("부스러기", m, .5f, 1.1f, .004f, .010f, .55f, 1.2f, false); water = New("물방울", m, .35f, .7f, .005f, .013f, .8f, .4f, false);
    }

    ParticleSystem New(string n, Material m, float l0, float l1, float s0, float s1, float grav, float drag, bool grow)
    {
        var g = new GameObject(n); g.transform.SetParent(stage, false); var p = g.AddComponent<ParticleSystem>(); p.Stop(); var a = p.main; a.playOnAwake = false; a.loop = false; a.startLifetime = new ParticleSystem.MinMaxCurve(l0, l1); a.startSize = new ParticleSystem.MinMaxCurve(s0, s1); a.startSpeed = 0; a.gravityModifier = grav; a.simulationSpace = ParticleSystemSimulationSpace.World; a.maxParticles = 400; a.useUnscaledTime = true; /* 멈칫하는 동안에도 먼지는 터져 나옴 */ a.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f);
        var e = p.emission; e.enabled = false; var s = p.shape; s.enabled = false; var l = p.limitVelocityOverLifetime; l.enabled = true; l.limit = 9; l.drag = drag; var c = p.colorOverLifetime; c.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(grow ? .55f : 1, .35f), new GradientAlphaKey(0, 1) }); c.color = gr;
        if (grow) { var z = p.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .5f, 1, 2.4f)); } var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = m; r.sortingOrder = 2; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.sortingFudge = -2; return p;
    }

    void Emit(ParticleSystem p, Vector3 at, Vector3 v, Color c) { var e = new ParticleSystem.EmitParams { position = stage.TransformPoint(at), velocity = stage.TransformDirection(v), startColor = c, applyShapeToPosition = false }; p.Emit(e, 1); }
    static readonly Color Soil = new Color(.90f, .79f, .64f, .52f);

    // 딱 친 자리에서 둥글게 퍼짐
    public void Ring(Vector2 at, float k) { int n = (int)(18 + 22 * k); for (int i = 0; i < n; i++) { float a = (i + Random.value) / n * 6.283f, s = Random.Range(.7f, 1.35f) * (.35f + .9f * k); var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); Emit(dust, new Vector3(at.x, .012f, at.y) + d * .05f, d * s + Vector3.up * Random.Range(.02f, .16f), Soil); } }
    public void Dust(Vector2 at, float k, int n) { for (int i = 0; i < n; i++) { float a = Random.value * 6.283f; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); Emit(dust, new Vector3(at.x, .010f, at.y) + d * .04f, d * Random.Range(.3f, 1) * k + Vector3.up * .06f, new Color(Soil.r, Soil.g, Soil.b, .24f)); } }
    public void Bits(Vector2 at, int n) { for (int i = 0; i < n; i++) { float a = Random.value * 6.283f; Emit(bits, new Vector3(at.x, .02f, at.y), new Vector3(Mathf.Cos(a) * Random.Range(.2f, .8f), Random.Range(.6f, 1.7f), Mathf.Sin(a) * Random.Range(.2f, .8f)), Color.Lerp(new Color(1, .96f, .86f), new Color(.66f, .55f, .42f), Random.value)); } }
    // 쇠끼리 부딪혀 튀는 불똥
    public void Spark(Vector3 at, Vector3 way, int n) { for (int i = 0; i < n; i++) { var d = (way.normalized * Random.Range(.2f, 1) + Random.insideUnitSphere * .8f); d.y = Mathf.Abs(d.y) * .8f + .15f; Emit(bits, at, d * Random.Range(.5f, 1.7f), Color.Lerp(new Color(1, .93f, .55f), new Color(1, .55f, .16f), Random.value)); } }
    public void Water(Vector3 at, int n) { for (int i = 0; i < n; i++) { float a = Random.value * 6.283f; Emit(water, at, new Vector3(Mathf.Cos(a) * Random.Range(.1f, .6f), Random.Range(.5f, 1.4f), Mathf.Sin(a) * Random.Range(.1f, .6f)), new Color(.78f, .90f, .96f, .9f)); } }
}
