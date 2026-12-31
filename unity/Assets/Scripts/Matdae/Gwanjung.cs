using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 응원석 애들. 스탠드에 백몇십 명. 왼쪽(블렌더 -x) 청군, 오른쪽 백군. 모양은 BuildUn.Gwan이 적어 둔 파일에서 읽고, 움직이는 건 Cartoon 셰이더가 함
// 놀이는 Up(벌떡), clap(손뼉), beat(박자), Wave(파도)만 만지면 됨
public class Gwanjung : MonoBehaviour
{
    public TextAsset data; public Material[] mats, tti; public Material gi; public int lay; bool jin; public static Gwanjung one;      // lay 0 운동장 스탠드, 1 거리응원 찻길. gi는 손에 든 태극기
    [System.NonSerialized] public readonly float[] clap = new float[2], base_ = new float[2]; [System.NonSerialized] public float beat, rate = 1.9f; [System.NonSerialized] public bool led;      // led면 박자를 놀이가 직접 넣음
    readonly float[] up = new float[2], hold = new float[2], now = new float[2], cl = new float[2]; readonly Vector2[] wave = new Vector2[2]; readonly AudioSource[] roar = new AudioSource[2]; static readonly int[] Gw = { Shader.PropertyToID("_Gw0"), Shader.PropertyToID("_Gw1") }; static readonly int T_ = Shader.PropertyToID("_GwT");
    public int Count { get; private set; }

    // 한쪽이 벌떡 일어나 소리 지름. k 얼마나, sec 얼마 동안
    public void Up(int team, float k, float sec) { if (k >= up[team] || hold[team] <= 0) { up[team] = k; hold[team] = sec; } }
    public void Wave(int team, float x, float k) => wave[team] = new Vector2(x, k);      // x는 블렌더 가로 자리
    public void Calm() { for (int i = 0; i < 2; i++) { up[i] = hold[i] = clap[i] = base_[i] = 0; wave[i] = Vector2.zero; } led = false; rate = 1.9f; }
    public float Loud(int team) => now[team];

    void Awake() { one = this; Build(); for (int i = 0; i < 2; i++) { var a = roar[i] = gameObject.AddComponent<AudioSource>(); a.loop = true; a.playOnAwake = false; a.spatialBlend = 0; a.volume = 0; var wa = Sfx.Ham((lay == 1 ? "와아" : "애들") + i); jin |= wa; a.clip = wa ? wa : Roar(i); a.panStereo = i == 0 ? -.35f : .35f; } }
    void OnDestroy() { Shader.SetGlobalVector(Gw[0], Vector4.zero); Shader.SetGlobalVector(Gw[1], Vector4.zero); }

    void Update()
    {
        float dt = Time.deltaTime; if (!led) beat += dt * rate; for (int i = 0; i < 2; i++)
        {
            if ((hold[i] -= dt) < 0) up[i] = 0; float to = Mathf.Max(up[i], base_[i]); now[i] = Mathf.MoveTowards(now[i], to, dt * (to > now[i] ? 3.6f : 1.1f)); cl[i] = Mathf.MoveTowards(cl[i], clap[i], dt * 5);
            Shader.SetGlobalVector(Gw[i], new Vector4(now[i], cl[i], -wave[i].x, wave[i].y)); float v = Mathf.Clamp01(now[i] * 1.05f + wave[i].y * .4f) * (!jin ? .34f : lay == 1 ? .19f : .15f); if (v > .004f && !roar[i].isPlaying) { roar[i].time = Random.value * (roar[i].clip.length - .5f); roar[i].Play(); } roar[i].volume = Mathf.MoveTowards(roar[i].volume, v, dt * .8f); if (roar[i].volume < .003f && v < .004f && roar[i].isPlaying) roar[i].Stop();
        }
        Shader.SetGlobalFloat(T_, beat);
    }

    // 큰길 어른들은 ham/와아, 운동회 애들은 ham/애들. 둘 다 진짜 녹음. 이건 그 파일이 없을 때만.
    // 여럿이 와아 하는 소리. 목소리 스물몇 개를 겹치고 입 모양(아)으로 거름. 끝이 처음이랑 이어짐
    static AudioClip Roar(int seed)
    {
        const int rate = 32000; const float sec = 4; int n = (int)(rate * sec), fade = rate / 2; var d = new float[n + fade]; var r = new System.Random(40 + seed); float R() => (float)r.NextDouble(); int V = 22; var ph = new float[V]; var f = new float[V]; var lf = new float[V]; var lp = new float[V]; for (int i = 0; i < V; i++) { f[i] = 250 + 240 * R(); lf[i] = .5f + 1.3f * R(); lp[i] = R() * 6.28f; ph[i] = R(); }
        float a1 = 0, a2 = 0, b1 = 0, b2 = 0, c1 = 0, c2 = 0, lpn = 0; float Q(float fr, float bw, float x, ref float y1, ref float y2) { float rr = Mathf.Exp(-Mathf.PI * bw / rate), k = 2 * rr * Mathf.Cos(2 * Mathf.PI * fr / rate), y = x * (1 - rr) + k * y1 - rr * rr * y2; y2 = y1; y1 = y; return y; }
        for (int i = 0; i < d.Length; i++) { float t = i / (float)rate, x = 0; for (int v = 0; v < V; v++) { float am = Mathf.Clamp01(.55f + .6f * Mathf.Sin(t * lf[v] * 6.28f + lp[v])); ph[v] += f[v] * (1 + .03f * Mathf.Sin(t * (3 + lf[v]) + lp[v])) / rate; float q = Mathf.Repeat(ph[v], 1); x += (q < .6f ? Mathf.Sin(q / .6f * Mathf.PI) : -.3f) * am; } x = x / V * 2.2f; float w = R() * 2 - 1; lpn += (w - lpn) * .4f; x += lpn * .55f; d[i] = Q(880, 160, x, ref a1, ref a2) + .7f * Q(1450, 220, x, ref b1, ref b2) + .3f * Q(2900, 420, x, ref c1, ref c2); }
        for (int i = 0; i < fade; i++) { float k = i / (float)fade; d[i] = d[i] * Mathf.Sqrt(k) + d[n + i] * Mathf.Sqrt(1 - k); } float m = 1e-4f; for (int i = 0; i < n; i++) m = Mathf.Max(m, Mathf.Abs(d[i])); var o = new float[n]; for (int i = 0; i < n; i++) o[i] = d[i] / m * .8f; var c = AudioClip.Create("와아" + seed, n, 1, rate, false); c.SetData(o, 0); return c;
    }

    // ── 앉히기 ──
    class Look { public float scale; public Vector3[][] p, u, c, n; public Vector2[][] uv, fc, ol; public int[][] t; }
    void Build()
    {
        if (!data) return; var L = new List<Look>(); using (var i = new BinaryReader(new MemoryStream(data.bytes)))
        {
            float H() => Mathf.HalfToFloat(i.ReadUInt16()); int cnt = i.ReadInt32(); for (int k = 0; k < cnt; k++)
            {
                var o = new Look { scale = i.ReadSingle(), p = new Vector3[4][], u = new Vector3[4][], c = new Vector3[4][], n = new Vector3[4][], uv = new Vector2[4][], fc = new Vector2[4][], ol = new Vector2[4][], t = new int[4][] }; i.ReadInt32();
                for (int l = 0; l < 4; l++) { int m = i.ReadInt32(); o.p[l] = new Vector3[m]; o.u[l] = new Vector3[m]; o.c[l] = new Vector3[m]; o.n[l] = new Vector3[m]; o.uv[l] = new Vector2[m]; o.fc[l] = new Vector2[m]; o.ol[l] = new Vector2[m]; for (int q = 0; q < m; q++) { o.p[l][q] = new Vector3(H(), H(), H()); o.u[l][q] = new Vector3(H(), H(), H()); o.c[l][q] = new Vector3(H(), H(), H()); o.n[l][q] = new Vector3(H(), H(), H()); o.uv[l][q] = new Vector2(H(), H()); o.fc[l][q] = new Vector2(H(), H()); o.ol[l][q] = new Vector2(H(), H()); } int tn = i.ReadInt32(); o.t[l] = new int[tn]; for (int q = 0; q < tn; q++) o.t[l][q] = i.ReadUInt16(); } L.Add(o);
            }
        }
        if (lay == 1) { Street(L); return; } var rng = new System.Random(11); float R() => (float)rng.NextDouble(); var use = new[] { 2, 3, 4, 5, 7, 8, 9 }; for (int side = 0; side < 2; side++)
        {
            var S = new Sack[use.Length + 1]; for (int k = 0; k < S.Length; k++) S[k] = new Sack(); int was = -1; for (int tier = 0; tier < 4; tier++) for (float x = 1.75f + R() * .3f; x < 17.1f; x += .60f + R() * .13f)
                {
                    if (R() < .09f) { x += .25f; continue; } int k; do k = rng.Next(use.Length); while (k == was); was = k; var o = L[use[k]]; float s = o.scale * (.94f + .10f * R()), bx = side == 0 ? -x : x, by = -12.4f - .88f * tier - .17f, bz = .38f * tier; bool flip = R() < .5f; var rot = Quaternion.Euler(0, 180 + (R() - .5f) * 34, 0); var at = new Vector3(-bx, bz, -by); int lod = tier == 0 ? 0 : tier < 3 ? 1 : 2; var who = new Vector4(R(), side, -bx, bz + .42f); Count++;
                    S[k].Add(o, lod, at, rot, s, flip, who); S[use.Length].Add(o, 3, at, rot, s, flip, who);
                }
            for (int k = 0; k < S.Length; k++) { var g = new GameObject(k < use.Length ? "응원" + side + k : "응원 띠" + side); g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = S[k].Out(); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = k < use.Length ? mats[use[k]] : tti[side]; r.shadowCastingMode = k < use.Length ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; }
        }
    }
    // 찻길에 빽빽하게 선 사람들. 북쪽(+y) 전광판을 봄. 가운데로 한 사람 지나갈 틈이 있고 왼쪽이 0편, 오른쪽이 1편. 키가 들쭉날쭉해서 형 누나들로 보임
    public const float SY0 = 1.4f, SY1 = 26.6f;
    void Street(List<Look> L)
    {
        var rng = new System.Random(11); float R() => (float)rng.NextDouble(); var use = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; int U = use.Length; var flag = Flag_(); for (int side = 0; side < 2; side++) for (int part = 0; part < 2; part++)
            {
                var S = new Sack[U + 2]; for (int k = 0; k < S.Length; k++) S[k] = new Sack(); int was = -1, row = part == 0 ? 0 : 4; for (float y = SY0 + row * .80f; y < SY1 && (part == 1 || row < 4); y += .80f, row++) for (float x = 1.25f + R() * .3f; x < 11.2f; x += .60f + R() * .16f)
                    {
                        if (R() < .05f) { x += .3f; continue; } int k; do k = rng.Next(U); while (k == was); was = k; var o = L[use[k]]; float s = (use[k] == 6 ? 1 : o.scale) * (row < 2 ? .98f + .16f * R() : 1.04f + .28f * R()), bx = side == 0 ? -x : x, by = y + (R() - .5f) * .34f; bool flip = R() < .5f; var rot = Quaternion.Euler(0, 180 + (R() - .5f) * 44, 0); var at = new Vector3(-bx, 0, -by); int lod = row < 2 ? 0 : row < 8 ? 1 : 2; var who = new Vector4(R(), side, -by, .5f * s); Count++;
                        S[k].Add(o, lod, at, rot, s, flip, who); if (R() < .34f) S[U].Add(o, 3, at, rot, s, flip, who); if (R() < .24f) S[U + 1].Add(flag, 0, at, rot, s, flip, who);
                    }
                for (int k = 0; k < S.Length; k++) { if (S[k].Empty) continue; var g = new GameObject(k < U ? "인파" + side + part + k : k == U ? "인파 띠" : "인파 태극기"); g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = S[k].Out(); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = k < U ? mats[use[k]] : k == U ? tti[side] : gi; r.shadowCastingMode = k < U && part == 0 ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; }
            }
    }
    // 손에 쥔 종이 태극기. 가만있을 땐 가슴 앞, 만세하면 머리 위
    static Look Flag_()
    {
        var p = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); void Q(Vector3 a, Vector3 x, Vector3 y, bool pic) { int b = p.Count; for (int i = 0; i < 4; i++) { float u = i % 2, v = i / 2; p.Add(a + x * u + y * v); uv.Add(pic ? new Vector2(u, v) : new Vector2(.5f, .93f)); } t.AddRange(new[] { b, b + 1, b + 2, b + 1, b + 3, b + 2 }); }
        var h = new Vector3(.10f, .52f, .30f); Q(h + Vector3.down * .04f, new Vector3(.010f, 0, 0), new Vector3(0, .38f, 0), false); Q(h + new Vector3(.010f, .17f, 0), new Vector3(.25f, 0, .03f), new Vector3(0, .165f, 0), true); int n = p.Count; Vector3[] All(Vector3 v) { var a = new Vector3[n]; for (int i = 0; i < n; i++) a[i] = v; return a; } var up = new Vector3[n]; for (int i = 0; i < n; i++) up[i] = new Vector3(.12f, .80f, -.26f) + (p[i] - h) * .55f;
        return new Look { scale = 1, p = new[] { p.ToArray() }, u = new[] { up }, c = new[] { All(new Vector3(-.05f, .12f, -.02f)) }, n = new[] { All(Vector3.back) }, uv = new[] { uv.ToArray() }, fc = new[] { new Vector2[n] }, ol = new[] { new Vector2[n] }, t = new[] { t.ToArray() } };
    }
    class Sack
    {
        readonly List<Vector3> p = new List<Vector3>(), n = new List<Vector3>(), u = new List<Vector3>(), c = new List<Vector3>(); readonly List<Vector2> uv = new List<Vector2>(), fc = new List<Vector2>(), ol = new List<Vector2>(); readonly List<Vector4> w = new List<Vector4>(); readonly List<int> t = new List<int>();
        public void Add(Look o, int l, Vector3 at, Quaternion r, float s, bool flip, Vector4 who)
        {
            int b = p.Count; Vector3 F(Vector3 q) => flip ? new Vector3(-q.x, q.y, q.z) : q; for (int i = 0; i < o.p[l].Length; i++) { p.Add(at + r * F(o.p[l][i]) * s); n.Add(r * F(o.n[l][i])); u.Add(r * (F(o.u[l][i]) + new Vector3(0, 0, .40f)) * s); c.Add(r * F(o.c[l][i]) * s); uv.Add(o.uv[l][i]); fc.Add(o.fc[l][i]); ol.Add(o.ol[l][i]); w.Add(who); }
            var q3 = o.t[l]; for (int i = 0; i < q3.Length; i += 3) { t.Add(b + q3[i]); t.Add(b + q3[i + (flip ? 2 : 1)]); t.Add(b + q3[i + (flip ? 1 : 2)]); }
        }
        public bool Empty => p.Count == 0;
        public Mesh Out() { var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(p); m.SetNormals(n); m.SetUVs(0, uv); m.SetUVs(1, fc); m.SetUVs(2, ol); m.SetUVs(3, u); m.SetUVs(4, c); m.SetUVs(5, w); m.SetTriangles(t, 0); m.RecalculateBounds(); var b = m.bounds; b.Expand(1.6f); m.bounds = b; m.UploadMeshData(true); return m; }
    }
}
