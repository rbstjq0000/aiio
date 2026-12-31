using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 흰머리 뽑기. 저녁에 누워서 드라마 보는 엄마 머리맡. 내 눈이랑 큰 손
//  흰머리 둘레를 마우스로 쓱쓱 문지르면 까만 머리가 양쪽으로 갈라지고 흰 것만 남음. 왼쪽 단추로 집고 확 당기면 뽑힘
//  살살 당기면 손가락에서 쏙 빠지고 아프다고 함. 까만 게 옆에 있으면 같이 집힘. 드라마에서 놀라면 엄마 머리가 홱 움직임
public partial class Iyagi
{
    // ── 머리카락 ── 머리 겉면을 편 종이(x 오른쪽, y 이마 쪽, 미터) 위에서 움직이고, 그릴 때만 둥근 머리에 감음
    public class Meori
    {
        public const int K = 12; public const float AX = .170f, AF = .192f, AU = .158f; public readonly int N, W, All; public readonly Transform root; readonly Mesh m; readonly Vector3[] v, nn; public readonly Vector2[] p, rest; public readonly float[] seg, high, wid, wake; public readonly bool[] huin, jjal, gone; public readonly int[] pin; public readonly float[] lift; readonly System.Random r; public readonly Material mat, skin; const int G = 160; const float GW = .80f; readonly float[] su = new float[G * G]; readonly Texture2D suT; int suN;
        float R(float a, float b) => a + (b - a) * (float)r.NextDouble();
        // 편 종이의 한 점이 머리 어디인지. n은 바깥쪽
        public static Vector3 Surf(Vector2 q, float h, out Vector3 n) { float u = q.x / AX, w = q.y / AF, th = Mathf.Sqrt(u * u + w * w), s = th > 1e-4f ? Mathf.Sin(th) / th : 1; var a = new Vector3(u * s, Mathf.Cos(th), w * s); n = new Vector3(a.x / AX, a.y / AU, a.z / AF).normalized; return new Vector3(a.x * AX, a.y * AU, a.z * AF) + n * h; }
        public static Vector3 Surf(Vector2 q, float h) => Surf(q, h, out _); public Vector3 World(Vector2 q, float h) => root.TransformPoint(Surf(q, h));
        static float Gareuma(float y) => -.020f + .0010f * Mathf.Sin(y * 71);      // 가르마. 이마 쪽에만 짧게
        static Vector2 Flow(Vector2 q) { float g = q.x - Gareuma(q.y), f = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.094f, .120f, q.y)), x = g / .105f, sm = x / Mathf.Sqrt(1 + x * x) * .66f + .05f * Mathf.Sin(q.y * 23 + q.x * 9); return new Vector2(Mathf.Lerp(sm, g > 0 ? 1 : -1, f), Mathf.Lerp(-1, -.34f, f)).normalized; }

        public Meori(Transform root, int n, int white, int seed)
        {
            this.root = root; r = new System.Random(seed); N = n; W = white; All = n + white; p = new Vector2[All * K]; rest = new Vector2[All * K]; seg = new float[All]; high = new float[All]; wid = new float[All]; wake = new float[All]; huin = new bool[All]; jjal = new bool[All]; gone = new bool[All]; pin = new int[All]; lift = new float[All]; bc = new Vector2[All]; bz = new float[All]; gal = new float[W * K]; v = new Vector3[All * K * 2]; nn = new Vector3[All * K * 2];
            var uv = new Vector2[v.Length]; var uk = new Vector2[v.Length]; var c = new Color[v.Length]; var t = new List<int>(All * (K - 1) * 6); var spots = new List<Vector2>();
            for (int i = 0; i < All; i++)
            {
                bool w = huin[i] = i >= n; pin[i] = -1; Vector2 q; float len;
                if (!w) { int t_ = i % 18; bool g = t_ is 0 or 6, m_ = i % 6 == 1; q = i % 6 == 3 ? new Vector2(R(-.085f, .070f), R(-.130f, .040f)) : m_ ? new Vector2(R(-.075f, .060f), R(.050f, .128f)) : g ? new Vector2(0, R(.096f, .162f)) : new Vector2(R(-.185f, .185f), R(-.200f, .164f)); if (g) q.x = Gareuma(q.y) + (t_ == 0 ? 1 : -1) * R(.0002f, .0034f); len = R(.105f, .150f); high[i] = R(0, 1); wid[i] = R(.0019f, .0030f); }
                else { int k = 0; do q = new Vector2(R(-.082f, .088f), R(-.066f, .078f)); while (spots.Exists(z => (z - q).magnitude < .026f - k * .0004f) && k++ < 60); spots.Add(q); jjal[i] = (i - n) % 4 == 3; len = jjal[i] ? R(.020f, .026f) : R(.085f, .125f); high[i] = jjal[i] ? 1.15f : R(.10f, .55f); wid[i] = jjal[i] ? .00100f : .00088f; }
                seg[i] = len / (K - 1); var d = Flow(q); float curl = R(-1, 1) * (w ? 16 : 5), ph = R(0, 6.28f); var at = q; for (int j = 0; j < K; j++) { rest[i * K + j] = at; var f = Flow(at); d = Vector2.Lerp(d, f, .28f).normalized; float a = curl * Mathf.Sin(j * (w ? 1.1f : .6f) + ph) * Mathf.Deg2Rad; at += new Vector2(d.x * Mathf.Cos(a) - d.y * Mathf.Sin(a), d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a)) * seg[i]; }
                System.Array.Copy(rest, i * K, p, i * K, K); float lit = R(.72f, 1.32f), deep = Mathf.Lerp(.40f, 1.05f, high[i]); var col = w ? new Color(.60f, .61f, .64f, .5f) : new Color(.094f * lit * deep, .054f * lit * deep, .034f * lit * deep, 0); float sd = R(0, 1);
                for (int j = 0; j < K; j++) { int b = (i * K + j) * 2; uv[b] = new Vector2(0, j / (K - 1f)); uv[b + 1] = new Vector2(1, j / (K - 1f)); uk[b] = uk[b + 1] = new Vector2(sd, w ? 1 : 6); var cc = col; if (!w) { float k = Mathf.Lerp(.55f, 1, Mathf.Clamp01(j / 3.4f)); cc.r *= k; cc.g *= k; cc.b *= k; } c[b] = c[b + 1] = cc; if (j < K - 1) { t.Add(b); t.Add(b + 2); t.Add(b + 1); t.Add(b + 1); t.Add(b + 2); t.Add(b + 3); } }
            }
            m = new Mesh { name = "머리카락", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.MarkDynamic(); for (int i = 0; i < All; i++) Shape(i); Garugi(); m.SetVertices(v); m.SetNormals(nn); m.uv = uv; m.uv2 = uk; m.colors = c; m.SetTriangles(t, 0); m.bounds = new Bounds(Vector3.zero, Vector3.one); mat = new Material(Resources.Load<Shader>("Baeu/Meori")); skin = new Material(mat); suT = new Texture2D(G, G, TextureFormat.RFloat, false, true) { wrapMode = TextureWrapMode.Clamp }; Sut(); skin.SetTexture("_Su", suT);
            Part_("머리카락", m, mat); Part_("밑살", Dome(), skin);
        }
        void Part_(string n, Mesh q, Material a) { var g = new GameObject(n); g.transform.SetParent(root, false); g.AddComponent<MeshFilter>().sharedMesh = q; var e = g.AddComponent<MeshRenderer>(); e.sharedMaterial = a; e.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; e.receiveShadows = false; }
        Mesh Dome() { const int k = 40; var a = new Vector3[(k + 1) * (k + 1)]; var b = new Vector3[a.Length]; var u = new Vector2[a.Length]; var c = new Color[a.Length]; var t = new List<int>(); for (int y = 0; y <= k; y++) for (int x = 0; x <= k; x++) { int i = y * (k + 1) + x; var q = new Vector2(Mathf.Lerp(-.36f, .36f, x / (float)k), Mathf.Lerp(-.40f, .40f, y / (float)k)); a[i] = Surf(q, 0, out b[i]); u[i] = q; c[i] = Color.white; if (x < k && y < k) t.AddRange(new[] { i, i + k + 1, i + 1, i + 1, i + k + 1, i + k + 2 }); } var o = new Mesh { name = "밑살", vertices = a, normals = b, uv = u, uv2 = u, colors = c }; o.SetTriangles(t, 0); return o; }

        // 가닥 하나를 둥근 머리에 감음
        readonly Vector3[] cp = new Vector3[K], cn = new Vector3[K]; readonly Vector2[] bc; readonly float[] bz;
        void Shape(int i)
        {
            int o = i * K, g = pin[i]; bool w = huin[i], jj = jjal[i]; float h = w ? jj ? .0125f : .0060f : .0095f, hi = h * high[i], wd = gone[i] ? 0 : wid[i] * .5f;
            var bo = (p[o] + p[o + K / 2] + p[o + K - 1]) / 3; float bq = 0; for (int j = 0; j < K; j++) { float l = (p[o + j] - bo).sqrMagnitude; if (l > bq) bq = l; } bc[i] = bo; bz[i] = Mathf.Sqrt(bq); for (int j = 0; j < K; j++) { float u = j / (K - 1f), up = gone[i] ? 0 : .0004f + hi * (jj ? u * 1.1f : Mathf.Min(1, u * 6) * (1 - .25f * u)); if (g >= 0) up += lift[i] * (j <= g ? j / (float)g : Mathf.Exp((g - j) * .40f)); cp[j] = Surf(p[o + j], up, out cn[j]); }
            for (int j = 0; j < K; j++) { float u = j / (K - 1f); var T = (cp[j < K - 1 ? j + 1 : j] - cp[j > 0 ? j - 1 : 0]).normalized; var s = Vector3.Cross(cn[j], T) * (wd * (w ? 1 - .45f * u : Mathf.Lerp(.10f, 1, Mathf.Clamp01(u * 5)))); int q = (o + j) * 2; v[q] = cp[j] - s; v[q + 1] = cp[j] + s; nn[q] = nn[q + 1] = T; }
        }
        public void Wake(int i, float t) { if (wake[i] < t) wake[i] = t; } public void WakeAll(float t) { for (int i = 0; i < All; i++) Wake(i, t); }

        // ── 헤치기 ── 손가락이 지나가는 동안은 까만 머리가 밀렸다가 돌아오고, 흰머리 둘레를 문지르면 그 옆 까만 것들이 양쪽으로 갈라져서 흰 것만 남음
        const float D0 = .0150f, DA = .0058f; public readonly float[] gal; float[] galT; class Jjak { public int w; public readonly float[] d = new float[K], u = new float[K], k = new float[K]; public readonly Vector2[] n = new Vector2[K]; } Jjak[][] jjak; List<int>[] pyeon; Vector2 a0 = new Vector2(9, 9), b0 = new Vector2(9, 9); public int near_;
        // 흰머리마다 옆에 있는 까만 것이 어느 쪽으로 갈라질지 미리 셈
        void Garugi()
        {
            jjak = new Jjak[N][]; pyeon = new List<int>[W]; galT = new float[W]; for (int w = 0; w < W; w++) pyeon[w] = new List<int>(); var l = new List<Jjak>(); for (int i = 0; i < N; i++)
            {
                l.Clear(); int o = i * K; for (int w = 0; w < W; w++)
                {
                    int e = N + w, z = e * K; if ((bc[i] - bc[e]).magnitude > bz[i] + bz[e] + D0) continue; var t = new Jjak { w = w }; float min = 9, side = 0; for (int j = 0; j < K; j++)
                    {
                        float best = 9, sd = 9, bu = 0; Vector2 bn = default; for (int g = 0; g < K - 1; g++) { var A = rest[z + g]; var d = rest[z + g + 1] - A; float u = Mathf.Clamp01(Vector2.Dot(rest[o + j] - A, d) / d.sqrMagnitude); var q = rest[o + j] - A - d * u; float m2 = q.sqrMagnitude; if (m2 < best) { best = m2; bu = g + u; var no = new Vector2(-d.y, d.x).normalized; bn = no; sd = Mathf.Sign(Vector2.Dot(q, no)) * Mathf.Sqrt(m2); } }
                        t.d[j] = sd; t.u[j] = bu; t.n[j] = bn; t.k[j] = Mathf.Lerp(.55f, 1, Mathf.SmoothStep(0, 1, j * seg[i] / .018f)); if (Mathf.Abs(sd) < min) min = Mathf.Abs(sd); side += Mathf.Max(0, D0 - Mathf.Abs(sd)) * sd * t.k[j];
                    }
                    if (min > D0) continue; if (side == 0) side = (i & 1) - .5f; if (side < 0) for (int j = 0; j < K; j++) { t.d[j] = -t.d[j]; t.n[j] = -t.n[j]; } l.Add(t); pyeon[w].Add(i);
                }
                if (l.Count > 0) jjak[i] = l.ToArray();
            }
        }
        static float Beol(float g) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.30f, 1, g));
        // 이 흰머리의 u번째 마디 둘레가 얼마나 벌어졌나
        public float Gal(int i, float u) { int z = (i - N) * K, j = Mathf.Min(K - 2, (int)u); return Beol(Mathf.Lerp(gal[z + j], gal[z + j + 1], u - j)); }
        Vector2 Ga(int i, int j) { var r = rest[i * K + j]; var l = jjak[i]; if (l == null) return r; foreach (var t in l) { float x = t.d[j]; if (x >= D0 || x <= -D0 || galT[t.w] <= 0) continue; float g = Gal(N + t.w, t.u[j]); if (g <= 0) continue; float want = x >= 0 ? DA * g + x * (1 - DA * g / D0) : Mathf.Lerp(x, DA * g, Mathf.Min(1, g * 1.6f)); r += t.n[j] * ((want - x) * t.k[j]); } return r; }
        public void Step(Vector2 a, Vector2 b, float rad, float dt)
        {
            if ((a - a0).magnitude > .3f) { a0 = a; b0 = b; } float go = Mathf.Max((a - a0).magnitude, (b - b0).magnitude); int sub = rad > 0 ? Mathf.Clamp(Mathf.CeilToInt(go / (rad * .5f)), 1, 10) : 1; var c = (a + b + a0 + b0) * .25f; float far = (a - b).magnitude * .5f + go * .5f + rad + .002f; bool any = false;
            // 문지른 만큼 벌어지고, 가만두면 천천히 다시 덮임
            { Vector2 m0 = (a0 + b0) * .5f, m1 = (a + b) * .5f, md = m1 - m0; float ml = md.magnitude, mm = Mathf.Max(1e-12f, md.sqrMagnitude); for (int w = 0; w < W; w++) { if (gone[N + w]) continue; float top = 0; bool ch = false; for (int j = 0; j < K; j++) { int z = w * K + j; float g = gal[z]; if (rad > 0) { var q = rest[N * K + z]; var e = q - m0 - md * Mathf.Clamp01(Vector2.Dot(q - m0, md) / mm); float f = 1 - e.magnitude / .021f; if (f > 0) g = Mathf.Min(1.25f, g + ml / .046f * Mathf.Min(1, f * 1.7f) * rad / .0095f); } g = Mathf.Max(0, g - dt * .055f); if (g != gal[z]) { gal[z] = g; ch = true; } if (g > top) top = g; } galT[w] = Beol(top); if (ch && top > .28f) foreach (int i in pyeon[w]) Wake(i, .35f); } }
            float back = 1 - Mathf.Exp(-dt * 8), wq = 1 - Mathf.Exp(-dt * 16); near_ = 0; for (int i = 0; i < All; i++)
            {
                if (gone[i]) { if (wake[i] > 0) { wake[i] = 0; Shape(i); any = true; } continue; } int o = i * K; float s = seg[i], reach = far + bz[i]; bool near = rad > 0 && pin[i] < 0 && (bc[i] - c).sqrMagnitude < reach * reach; if (!near && wake[i] <= 0 && pin[i] < 0) continue; wake[i] -= dt; any = true; bool w = huin[i];
                if (pin[i] < 0)
                {
                    for (int j = w ? 1 : 0; j < K; j++) p[o + j] += ((w ? rest[o + j] : Ga(i, j)) - p[o + j]) * (w ? wq : back);
                    if (near) { near_++; float rw = w ? rad * .30f : rad; bool hit = false; for (int z = 1; z <= sub; z++) { float u = z / (float)sub; bool h = Push(o, Vector2.LerpUnclamped(a0, a, u), rw); h |= Push(o, Vector2.LerpUnclamped(b0, b, u), rw); if (h) { Len(o, s * 1.06f); hit = true; } } if (hit) Wake(i, .9f); }
                }
                Shape(i);
            }
            a0 = a; b0 = b; if (any) { m.SetVertices(v); m.SetNormals(nn); if (suN++ % 2 == 0) Sut(); }
        }
        // 마디 하나하나를 손가락 밖으로
        bool Push(int o, Vector2 c, float r)
        {
            bool hit = false; float r2 = r * r; var A = p[o]; for (int j = 0; j < K - 1; j++)
            {
                var B = p[o + j + 1]; float dx = B.x - A.x, dy = B.y - A.y, cx = c.x - A.x, cy = c.y - A.y, u = (cx * dx + cy * dy) / Mathf.Max(1e-9f, dx * dx + dy * dy); u = u < 0 ? 0 : u > 1 ? 1 : u; float ex = dx * u - cx, ey = dy * u - cy, l2 = ex * ex + ey * ey; if (l2 >= r2) { A = B; continue; }
                float l = Mathf.Sqrt(l2), k0 = j == 0 ? 0 : 1 - u, k = (r - l) / Mathf.Max(.30f, k0 * k0 + u * u); if (l < 1e-6f) { ex = -dy; ey = dx; l = Mathf.Max(1e-6f, Mathf.Sqrt(ex * ex + ey * ey)); } k /= l; p[o + j] = new Vector2(A.x + ex * k * k0, A.y + ey * k * k0); A = p[o + j + 1] = new Vector2(B.x + ex * k * u, B.y + ey * k * u); hit = true;
            }
            return hit;
        }
        // 자리마다 머리카락이 몇 겹이나 덮고 있나
        void Sut()
        {
            System.Array.Clear(su, 0, su.Length); const float c = G / GW; for (int i = 0; i < N; i++) { float a = wid[i] * seg[i] / 2 * c * c; int o = i * K; for (int j = 0; j < K - 1; j++) for (int s = 0; s < 2; s++) { var q = Vector2.LerpUnclamped(p[o + j], p[o + j + 1], s * .5f + .25f); float x = (q.x + GW / 2) * c - .5f, y = (q.y + GW / 2) * c - .5f; int ix = (int)x, iy = (int)y; if (ix < 0 || iy < 0 || ix >= G - 1 || iy >= G - 1) continue; x -= ix; y -= iy; int g = iy * G + ix; su[g] += a * (1 - x) * (1 - y); su[g + 1] += a * x * (1 - y); su[g + G] += a * (1 - x) * y; su[g + G + 1] += a * x * y; } } suT.SetPixelData(su, 0); suT.Apply(false);
        }
        void Len(int o, float s) { for (int j = K - 2; j > 0; j--) { var d = p[o + j] - p[o + j + 1]; float l = d.magnitude; if (l > s) p[o + j] = Vector2.Lerp(p[o + j], p[o + j + 1] + d * (s / l), .5f); } for (int j = 1; j < K; j++) { var d = p[o + j] - p[o + j - 1]; float l = d.magnitude; if (l > s) p[o + j] = p[o + j - 1] + d * (s / l); } }
        // 손가락에 잡힌 가닥. 뿌리에서 손끝까지는 곧게, 남은 끝은 늘어짐
        public void Held(int i, Vector2 q, float up, float side) { int o = i * K, g = pin[i]; lift[i] = up; float want = g * seg[i], d = Vector2.Distance(q, p[o]), sag = Mathf.Sqrt(Mathf.Max(0, want * want - d * d)) * .34f; var dir = (q - p[o]).normalized; var no = new Vector2(-dir.y, dir.x) * side; for (int j = 1; j < g; j++) { float u = j / (float)g; p[o + j] = Vector2.Lerp(p[o], q, u) + no * sag * Mathf.Sin(u * Mathf.PI); } p[o + g] = q; for (int j = g + 1; j < K; j++) { var e = p[o + j] - p[o + j - 1]; float l = e.magnitude; p[o + j] = p[o + j - 1] + (l < 1e-6f ? dir : e / l) * seg[i]; } wake[i] = 1; }
        // c에서 제일 가까운 데. k는 몇 번째 점인지
        public float Near(int i, Vector2 c, out int k) { int o = i * K; float best = 9; k = 1; for (int j = 0; j < K - 1; j++) { var a = p[o + j]; var d = p[o + j + 1] - a; float u = Mathf.Clamp01(Vector2.Dot(c - a, d) / Mathf.Max(1e-8f, d.sqrMagnitude)), l = (a + d * u - c).magnitude; if (l < best) { best = l; k = Mathf.Clamp(Mathf.RoundToInt(j + u), 1, K - 1); } } return best; }
        // 머리를 홱 움직이면 물결치고, 헤쳐 둔 것도 반쯤 돌아옴
        public void Shake(Vector2 d, float forget) { for (int i = 0; i < gal.Length; i++) gal[i] *= 1 - forget; for (int i = 0; i < All; i++) { int o = i * K; for (int j = 1; j < K; j++) { float u = j / (K - 1f); if (pin[i] < 0) p[o + j] += d * u * u; } Wake(i, 1.6f); } }
        // 여기 까만 게 얼마나 덮고 있나. 시험 손이 봄
        public int Cover(Vector2 c, float rr) { int n = 0; for (int i = 0; i < N; i++) if ((p[i * K] - c).sqrMagnitude < .026f && Near(i, c, out _) < rr) n++; return n; }
    }

    // ── 뽑힌 한 올 ── 손끝에 매달려 있다가 수건 위에 가서 누움
    class Ol { public readonly Vector3[] p = new Vector3[Meori.K], a = new Vector3[Meori.K], to = new Vector3[Meori.K]; public bool huin; public float t, seg, wid; public int k; public bool lay, down; }

    static AudioClip Ppok() => Sfx.New("iy뽁", .10f, (t, r) => { float n = (float)r.NextDouble() * 2 - 1, e = Mathf.Exp(-t * 85), f = 620 + 5200 * t; return e * (.62f * Mathf.Sin(6.2832f * (620 * t + 2600 * t * t)) + .22f * n * Mathf.Exp(-t * 240)) + .10f * Mathf.Exp(-t * 34) * Mathf.Sin(6.2832f * 190 * t) * Mathf.Clamp01(t * 400); });
    static AudioClip Heuteo() => Sfx.New("iy헤침", .16f, (t, r) => { float n = (float)r.NextDouble() * 2 - 1, e = Mathf.Sin(Mathf.Clamp01(t / .16f) * Mathf.PI); return n * e * e * .30f * (.55f + .45f * Mathf.Sin(t * 6.2832f * 420)); });
    static AudioClip Paeng_() => Sfx.New("iy팽팽", .26f, (t, r) => { float e = Mathf.Clamp01(t * 30) * Mathf.Clamp01((.26f - t) * 9), f = 1450 + 900 * t; return e * .11f * (Mathf.Sin(6.2832f * f * t) + .4f * Mathf.Sin(6.2832f * f * 2.02f * t)) * (.6f + .4f * Mathf.Sin(t * 6.2832f * 62)); });
    static AudioClip Heok() => Sfx.New("iy헉", .34f, (t, r) => { float n = (float)r.NextDouble() * 2 - 1, e = Mathf.Sin(Mathf.Clamp01(t / .34f) * Mathf.PI); return n * e * .22f + .05f * e * Mathf.Sin(t * 6.2832f * (330 + 520 * t)); });

    // ── 자리 ── 엄마는 텔레비전 쪽으로 발을 뻗고 눕고, 나는 머리맡
    static readonly Vector3 NuJari = new Vector3(.22f, 0, .56f); Late heunL; Transform heunB; Quaternion? heunN; Baeu heunM;
    void HeunJunbi()
    {
        var mom = heunM = Find("엄마"); if (!mom) { Note("없음 흰머리 엄마"); return; } var ib = FindAnyObjectByType<Ibul>(); if (ib) ib.Away(); mom.Body(""); mom.Put(new Vector3(NuJari.x, Here_, NuJari.z), 90); mom.Body("눕기"); if (mom.folk) mom.folk.look = null;
        // 접은 담요에 수건 한 장. 그 위에 머리를 뉨
        var c = new Vector3(-.56f, Here_, NuJari.z); var su = Pm("수건", .02f); var b = Leaf.Make("접은 담요", su, su, 34, 46, (u, w) => { float a = Mathf.Abs(2 * u - 1), d = Mathf.Abs(2 * w - 1), h = .120f * Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(a, 9)), .5f) * Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(d, 12)), .5f); float x = (u - .5f) * .58f, z = (w - .5f) * .92f; h -= .030f * Mathf.Exp(-(x * x / .014f + z * z / .016f)) * Mathf.Clamp01(h * 20); h += .0016f * Mathf.Sin(x * 41 + z * 13) * Mathf.Sin(z * 29) * (1 - Mathf.Pow(a, 4)); return new Vector3(-x, Mathf.Max(.002f, h), -z); }); Keep_(b.transform, null); b.transform.position = c; b.Draw(); heunB = b.transform;
        // 고개를 살짝 숙여서 텔레비전을 봄. 두 손은 배 위에
        if (heunL) Destroy(heunL.gameObject); heunL = new GameObject("누운 고개").AddComponent<Late>(); left.Add(heunL.gameObject); var hd = mom.head; heunL.go = () => { if (!mom || !hd || mom.body != "눕기") return; hd.parent.rotation = Quaternion.AngleAxis(-16, Vector3.forward) * hd.parent.rotation; hd.rotation = Quaternion.AngleAxis(-14, Vector3.forward) * hd.rotation; }; if (mom.act) { mom.keep = (o, dt) => { var z = o.transform; o.act.reach = z.TransformPoint(.045f, .84f, .215f); o.act.reach2 = z.TransformPoint(-.050f, .79f, .235f); o.act.reachW = o.act.reachW2 = 1; o.act.grip++; }; }
        voice["텔레비전"] = new Vector3(1.65f, Here_ + .85f, .55f);
    }
    IEnumerator Huinmeori()
    {
        var mom = heunM; if (!mom || !heunB) { HeunJunbi(); mom = heunM; } if (!mom) yield break; yield return Fade(true, .3f); float t0 = Real.Now, y = Here_; var cam = boy.cam.GetComponent<Camera>(); if (!Nun(true, Nt("흰손크기", 1.12f), new Vector3(Nt("흰어깨x", .25f), Nt("흰어깨y", -.13f), Nt("흰어깨z", -.06f)))) { Note("큰 손 없음"); yield break; } var hs = mom.head.localScale; mom.head.localScale = Vector3.one * .001f; me.frozen = true; Dogam.Norida("Heun", () => me && me.frozen);
        // 내 쪽(-x)으로 정수리가 48도쯤 올라와 있음. 이마는 화면 위
        float tilt = Nt("흰숙임", 48) * Mathf.Deg2Rad; Vector3 cr = new Vector3(-Mathf.Cos(tilt), Mathf.Sin(tilt), 0), fw = new Vector3(Mathf.Sin(tilt), Mathf.Cos(tilt), 0); var C = new Vector3(Nt("흰x", -.55f), y + Nt("흰y", .262f), NuJari.z); var root = new GameObject("코앞 머리").transform; left.Add(root.gameObject); var q0 = Quaternion.LookRotation(fw, cr); root.SetPositionAndRotation(C, q0); var hr = new Meori(root, 2600, 16, (int)Nt("흰씨앗", 1000 * Mathf.Repeat(N("흰머리판") * .37f + .11f, 1)));
        Vector3 e0 = C + cr * Nt("흰멀리", .475f) + fw * Nt("흰위", -.006f), l0 = C + cr * .12f + fw * Nt("흰봄", .006f); float fov = Nt("흰화각", 41); eye.Fix(e0, l0, fov); var olM = new Mesh { name = "뽑힌 것", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; olM.MarkDynamic(); var ol = new List<Ol>(); { var g = new GameObject("뽑힌 것"); left.Add(g); g.AddComponent<MeshFilter>().sharedMesh = olM; var e = g.AddComponent<MeshRenderer>(); e.sharedMaterial = hr.mat; e.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        // 텔레비전 빛. 화면이 바뀔 때마다 색이랑 세기가 바뀜
        TvPan(); if (tvL) { tvR.enabled = tvL.enabled = true; tvR.material.SetTexture("_BaseMap", Gr("드라마1")); } float tvK = .5f, tvTo = .5f, tvN_ = 0, flash = 0; Color tvC = new Color(.55f, .75f, 1); var vg = new GameObject("드라마 소리"); left.Add(vg); vg.transform.position = voice["텔레비전"]; var va = vg.AddComponent<AudioSource>(); va.spatialBlend = 0; vg.AddComponent<AudioLowPassFilter>().cutoffFrequency = 1900;
        Vector2 q = new Vector2(.055f, -.075f), bow = default; float gap = 1, near = 0, up = .006f, stretch = 0, tens = 0, hurt = 0, squeak = 0, brush = 0, t = 0, fast_ = 0; var held = new List<int>(); bool hold = false, was = false, armed = false, end = false; int white = 0, shorts = 0, black_ = 0, slip = 0, jerked = 0, plucked = 0; Vector2 gq = default; Vector3 hp = default, hv = default; float ha = 0, hw = 0, hot = 0; var vel = new Queue<(float d, float dt)>(); var o_ = new Vector2(.80f, .60f);
        Vector3 At(Vector2 s, float h) => hr.World(s, h); void Say_(string g, float wait = 0) { StartCoroutine(After(wait, () => { if (!end) HeunMal(Duel.Fresh(Said(g)), va, C + fw * .27f, C - fw * .128f - Vector3.forward * .27f); })); }
        // 수건 위에 하나씩 뉘어 놓는 자리. 화면 왼쪽. 까만 건 그 밑에 따로
        Vector3 Slot(int n, bool w) => new Vector3(C.x + (w ? .165f - .030f * (n % 8) : -.115f - .024f * (n % 4)), y + .1225f, C.z + .262f + .098f * (w ? n / 8 : n / 4 % 2));
        void Ppop_(int i, bool w)
        {
            var o = new Ol { huin = w, seg = hr.seg[i], wid = w ? hr.wid[i] : .00075f, k = hr.pin[i] }; int b = i * Meori.K; for (int j = 0; j < Meori.K; j++) o.p[j] = At(hr.p[b + j], hr.lift[i] * (j <= o.k ? j / (float)Mathf.Max(1, o.k) : Mathf.Exp((o.k - j) * .40f)) + .004f); var s = Slot(w ? white : black_, w); var rt = Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized; var bk = Vector3.Cross(rt, Vector3.up); float bend = Random.Range(-1f, 1f); for (int j = 0; j < Meori.K; j++) { float u = j / (Meori.K - 1f) - .5f; o.to[j] = s + rt * (u * o.seg * (Meori.K - 1) * .72f) + bk * (bend * .012f * (1 - 4 * u * u)) + Vector3.up * .0012f; } ol.Add(o); if (w) { hr.gone[i] = true; hr.wake[i] = 1; white++; if (hr.jjal[i]) shorts++; } else black_++;
        }
        void Let() { foreach (int i in held) { hr.pin[i] = -1; hr.lift[i] = 0; hr.Wake(i, 1.5f); } held.Clear(); hold = false; tens = stretch = hurt = 0; up = .006f; }
        void Jerk(Vector2 d, float a) { hv += (Vector3.back * d.x + fw * d.y) * .34f; hw += a; hr.Shake(d * -.010f, .55f); }
        // 뽑힘. by가 1이면 엄마가 움직여서
        void Ppop(int by)
        {
            int w = 0, b = 0; bool sh = false; foreach (int i in held) if (hr.huin[i]) { sh |= hr.jjal[i]; Ppop_(i, true); w++; } else if (b < 2) { Ppop_(i, false); b++; } plucked++; Sfx.Play(ear, Ppok(), b > 0 ? .62f : .50f, sh ? 1.35f : w > 0 ? 1.0f : .82f); eye.Bump(b > 0 ? .006f : .0035f); if (w > 0) StartCoroutine(HeunSu(At(q, up), sh ? "+100" : "+50", 0)); if (b > 0) StartCoroutine(HeunSu(At(q, up), $"-{b * 50}", w > 0 ? 1 : 0)); Let(); hot = .16f; Jerk(new Vector2(Random.Range(-.2f, .2f), b > 0 ? .55f : .20f), b > 0 ? 40 : 14);
            if (by == 1) { jerked++; Say_("흰머리 홱", .15f); } else if (b > 0) Say_(w > 0 ? "흰머리 같이" : "흰머리 까만", .12f); else if (sh) Say_("흰머리 짧은", .2f); else if (plucked % 3 == 1) Say_("흰머리 뽑음", .25f); ui.Sae(white, true);
        }
        // 손이랑 머리는 자세가 다 정해진 다음에
        var late = new GameObject("집는 손").AddComponent<Late>(); left.Add(late.gameObject); float roll = Nt("흰손돌림", 8), pit = Nt("흰손들기", 34), yw = Nt("흰손방향", -24); late.go = () =>
        {
            if (end) return; float g = Mathf.Lerp(.0012f, .0088f, gap); Vector3 a = At(q + o_ * g, up + .004f), b = At(q - o_ * g, up + .004f); var dir = Quaternion.AngleAxis(yw, Vector3.up) * Vector3.right; big.Put(a, dir, Son.Pinch, roll, pit, Son.Pinch); big.Touch(4, b); var s = At(q, .004f); hr.mat.SetVector("_Son", new Vector4(s.x, s.y - .004f, s.z, .062f)); hr.skin.SetVector("_Son", new Vector4(s.x, s.y - .004f, s.z, .062f)); OlDraw(olM, ol, cam.transform.position);
        };
        ui.TongOff(); ui.Sae(0, true); ui.Keys("마우스 쓱쓱", "머리 헤치기", "왼쪽 단추 꾹", "집기"); yield return new WaitForSeconds(.15f); black = false; ui.Wipe(); yield return ui.Dark(false, .3f); var play = StartCoroutine(Deurama(va, C + fw * .27f, C - fw * .128f - Vector3.forward * .27f, () => { flash = 1; Sfx.Play(ear, Heok(), .5f); warn = .62f; }, k => tvTo = k, () => end = true));
        // 시험 손
        int bs = 0, bi = -1; float bt = 0, bw = 0; int stage = -1; warn = 0;
        while (!end)
        {
            float dt = Mathf.Clamp(Time.deltaTime, .0005f, .05f); t += dt; var mv = Stroke_(); hr.root.GetPositionAndRotation(out var rp, out var rq); Vector3 P = At(q, .006f), n_; Meori.Surf(q, 0, out n_); n_ = rq * n_; var go = Ttara.On(cam, P, n_, mv);
            // 놀라서 홱. 그때 붙들고 있으면 그대로 뽑힘
            if (warn > 0 && (warn -= dt) <= 0) { bool has = hold && held.Count > 0; Jerk(new Vector2(Random.value < .5f ? -1 : 1, .55f), Random.value < .5f ? -120 : 120); if (has) Ppop(1); }
            // 걸려 있으면 손이 덜 감
            float heavy = 1 / (1 + 7 * tens * tens); var ld = Quaternion.Inverse(rq) * go * heavy; const float ep = .002f; var ex = (Meori.Surf(q + Vector2.right * ep, 0) - Meori.Surf(q - Vector2.right * ep, 0)) / (2 * ep); var ey = (Meori.Surf(q + Vector2.up * ep, 0) - Meori.Surf(q - Vector2.up * ep, 0)) / (2 * ep); var dq = new Vector2(Vector3.Dot(ld, ex) / Mathf.Max(.2f, ex.sqrMagnitude), Vector3.Dot(ld, ey) / Mathf.Max(.2f, ey.sqrMagnitude)); q += dq; q = new Vector2(Mathf.Clamp(q.x, -.150f, .150f), Mathf.Clamp(q.y, -.135f, .150f)); vel.Enqueue((mv.magnitude, dt)); float vs = 0, vt = 0; foreach (var z in vel) { vs += z.d; vt += z.dt; } while (vel.Count > 1 && vt > .055f) { var z = vel.Dequeue(); vs -= z.d; vt -= z.dt; } fast_ = vs / Mathf.Max(.02f, vt);
            if (!Pad.Hit) armed = true; bool press = Pad.Hit && armed && hot <= 0; hot -= dt; gap = Mathf.MoveTowards(gap, press ? 0 : 1, dt * (press ? 16 : 9)); if (press && !was) { gq = q; Jip_(); } if (!press && hold) { if (tens > .5f) Sfx.Play(ear, "tick", .12f, 1.5f); Let(); } was = press;
            void Jip_()
            {
                held.Clear(); int wi = -1, wk = 1; float best = .0056f; for (int i = hr.N; i < hr.All; i++) if (!hr.gone[i] && hr.Near(i, q, out int k) is var d && d < best * (hr.jjal[i] ? .72f : 1)) { best = d; wi = i; wk = k; } var near_ = new List<(float d, int i, int k)>(); float br = wi >= 0 ? .0013f : .0022f; for (int i = 0; i < hr.N; i++) { if ((hr.p[i * Meori.K] - q).sqrMagnitude > .026f) continue; float d = hr.Near(i, q, out int k); if (d < br) near_.Add((d, i, k)); } near_.Sort((a, b) => a.d.CompareTo(b.d)); if (wi >= 0) { held.Add(wi); hr.pin[wi] = Mathf.Max(2, wk); } for (int i = 0; i < near_.Count && i < (wi >= 0 ? 2 : 3); i++) { held.Add(near_[i].i); hr.pin[near_[i].i] = Mathf.Max(2, near_[i].k); } hold = held.Count > 0; hurt = 0; Sfx.Play(ear, "tick", hold ? .16f : .07f, wi >= 0 ? 1.9f : 1.3f);
            }
            if (hold)
            {
                float far = (q - gq).magnitude; up = .006f + Mathf.Min(.060f, far * .62f); var hand3 = Meori.Surf(q, up); stretch = -9; foreach (int i in held) { hr.Held(i, q, up, (i & 1) == 0 ? 1 : -1); stretch = Mathf.Max(stretch, (hand3 - Meori.Surf(hr.p[i * Meori.K], 0)).magnitude - hr.pin[i] * hr.seg[i]); } float was_ = tens; tens = Mathf.Clamp01(stretch / .0062f); if (tens > .15f) { hurt += dt; if ((squeak -= dt) < 0) { squeak = .20f; Sfx.Play(ear, Paeng_(), .30f + .4f * tens, 1 + .25f * tens); } }
                if (tens >= 1 && fast_ > .62f || tens > .55f && fast_ > 1.5f) Ppop(0); else if (hurt > .55f) { slip++; Sfx.Play(ear, "chik", .20f, 1.7f); Let(); hot = .22f; Jerk(new Vector2(Random.Range(-.3f, .3f), -.5f), 22); Say_("흰머리 살살", .05f); }
            }
            else if (dq.magnitude > 0) { brush += dq.magnitude; if (brush > .020f) { brush = 0; Sfx.Play(ear, Heuteo(), Mathf.Clamp(.10f + fast_ * .16f, .10f, .34f), Random.Range(.85f, 1.2f)); } }
            float rad = hold || hot > 0 || gap < .5f ? 0 : .0095f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.170f, .300f, fast_)); float gg = Mathf.Lerp(.0012f, .0088f, gap); hr.Step(q + o_ * gg, q - o_ * gg, rad, dt);
            // 머리가 숨 쉬고, 홱 했다가 돌아옴
            for (int k = 0; k < 4; k++) { float h = dt / 4; hv += (-hp * 210 - hv * 15) * h; hp += hv * h; hw += (-ha * 190 - hw * 14) * h; ha += hw * h; } root.SetPositionAndRotation(C + hp + Vector3.up * (.0011f * Mathf.Sin(t * 1.85f)) + (hold ? (At(q, up) - At(gq, 0)).normalized * .0022f * tens : default), Quaternion.AngleAxis(ha, cr) * q0);
            // 텔레비전 빛
            flash = Mathf.MoveTowards(flash, 0, dt * 1.7f); if ((tvN_ -= dt) < 0) { tvN_ = Random.Range(1.1f, 3.6f); tvTo = Random.Range(.35f, .85f); tvC = Random.value < .4f ? new Color(1, .78f, .58f) : new Color(.55f, .75f, 1); } tvK = Mathf.MoveTowards(tvK, tvTo, dt * 5); var tc = Color.Lerp(tvC, Color.white, flash) * (tvK * (.9f + .1f * Mathf.PerlinNoise(t * 9, 1)) * .34f + flash * .85f); foreach (var z in new[] { hr.mat, hr.skin }) { z.SetColor("_Tv", tc); z.SetVector("_TDir", (Vector3)(voice["텔레비전"] - C)); z.SetFloat("_Dan", Nt("흰밝기", 1)); } if (tvL) tvL.intensity = .5f + tvK + 3 * flash;
            // 뽑힌 것
            foreach (var o in ol) OlStep(o, At(q, up + .004f), dt, ear);
            // 집으면 조금 다가감
            near = Mathf.MoveTowards(near, hold ? 1 : 0, dt * (hold ? 3 : 2)); bow = Vector2.Lerp(bow, q, 1 - Mathf.Exp(-3 * dt)); var sh = -Vector3.forward * bow.x * .16f + fw * bow.y * .16f; float nr = Ease_(near); eye.Slide(Vector3.Lerp(e0, At(q, 0), .10f * nr) + sh, Vector3.Lerp(l0, At(q, 0), .12f * nr) + sh * .7f);
            int st = plucked >= 2 ? 2 : hold ? 1 : 0; if (st != stage) { stage = st; if (st == 1) ui.Keys("마우스 휙", "뽑기"); else if (st == 0) ui.Keys("마우스 쓱쓱", "머리 헤치기", "왼쪽 단추 꾹", "집기"); else ui.Keys("마우스 쓱쓱", "머리 헤치기", "왼쪽 단추 꾹", "집기", "마우스 휙", "뽑기"); }
            if (bot) Son_();
            void Son_()
            {
                bt += dt; Vector2 aim = q; float sp = fast ? .9f : .24f; bool pr = false; int left_ = 0; for (int i = hr.N; i < hr.All; i++) if (!hr.gone[i]) left_++; if (left_ == 0) { Hand_(default); return; } bool cheol = skill > .45f; if (warn > 0 && cheol && bs < 4) { Hand_(default); return; }
                if (bs == 0) { bi = -1; float bd_ = 9; for (int i = hr.N; i < hr.All; i++) if (!hr.gone[i]) { float d = (hr.p[i * Meori.K + 5] - q).magnitude; if (d < bd_) { bd_ = d; bi = i; } } if (bt < (fast ? .05f : 1.5f - skill)) { Hand_(default); return; } bw = 0; bs = cheol || Random.value < skill ? 1 : 3; bt = 0; }
                var wp = hr.p[bi * Meori.K + (hr.jjal[bi] ? 7 : 4)]; var wd = (hr.p[bi * Meori.K + 7] - hr.p[bi * Meori.K + 3]).normalized; var no = new Vector2(-wd.y, wd.x); if (bs == 1) { aim = wp + no * (.017f * Mathf.Sign(Mathf.Sin(bt * 15))); sp = Mathf.Max(sp, .42f); if (hr.Gal(bi, hr.jjal[bi] ? 7 : 4) > .85f || bt > 2.4f) { bs = 3; bt = 0; } } else if (bs == 3) { aim = wp; if ((q - wp).magnitude < .034f && !fast) sp = .095f; if ((q - wp).magnitude < .0016f && bt > .12f || bt > 3) { bs = 4; bt = 0; bw = plucked + slip; } } else if (bs == 4) { pr = true; if (bt > .14f) { bool soft_ = !cheol && Random.value < .5f && plucked % 3 == 2; aim = q + new Vector2(.35f, 1) * .2f; sp = soft_ ? .12f : 1.5f; if (plucked + slip > bw || bt > 1.2f) { bs = 0; bt = 0; pr = false; aim = q; } } }
                if (bs == 1 && bt < .1f && hr.Cover(wp, .0022f) == 0) { bs = 3; bt = 0; } var s0 = cam.WorldToScreenPoint(At(q, .006f)); var s1 = cam.WorldToScreenPoint(At(q + Vector2.ClampMagnitude(aim - q, sp * dt), .006f)); Hand_((Vector2)(s1 - s0) * (1080f / Screen.height), pr);
            }
            bool all = true; for (int i = hr.N; i < hr.All; i++) all &= hr.gone[i]; if (all && ol.TrueForAll(o => o.down)) { if (play != null) StopCoroutine(play); Note("흰머리 다 뽑음"); break; } yield return null;
        }
        end = false; Hand_(default); ui.Keys(); if (hold) Let(); big.Hide(); late.go = () => OlDraw(olM, ol, cam.transform.position); hr.Step(new Vector2(9, 9), new Vector2(9, 9), 0, .02f);
        // 수건에 모아 둔 것을 한번 봄
        var m0 = Vector3.Lerp(Slot(4, true), Slot(1, false), black_ > 0 ? .35f : 0) + Vector3.back * .02f; var e1 = cam.transform.position; var l1 = e1 + cam.transform.forward * .4f; yield return Over_(.8f, u => { float k = Ease_(u); eye.Slide(Vector3.Lerp(e1, m0 + new Vector3(-.12f, .34f, 0), k), Vector3.Lerp(l1, m0, k)); foreach (var o in ol) OlStep(o, At(q, up), Time.deltaTime, ear); }); Set("흰머리", white); Set("짧은거", shorts); Set("검은거", black_); Set("흰머리값", Mathf.Max(0, (white - shorts) * 50 + shorts * 100 - black_ * 50)); Set("흰머리판", N("흰머리판") + 1); me.Body(""); me.Put(new Vector3(-1.06f, Here_, NuJari.z - .02f), 90); me.Body("밥"); me.Look(new Vector3(-.5f, Here_ + .3f, NuJari.z)); me.Pin(30); Note($"흰머리 {white}(짧은 것 {shorts}) 까만 것 {black_} 놓침 {slip} 홱 {jerked}, {Real.Now - t0:0}초"); yield return Part("흰머리세기"); yield return Fade(true, .35f);
        end = true; Destroy(late.gameObject); Destroy(root.gameObject); Nun(false); me.frozen = false; mom.head.localScale = hs; ui.Sae(0, false); play_ += Real.Now - t0; yield return Wait(.2f, false); black = false; eye.End();
    }
    float warn;
    // 뽑을 때마다 손 옆에 값이 잠깐 뜸
    IEnumerator HeunSu(Vector3 at, string s, int row) { var r = ui.Chip(s, 32, s[0] == '-' ? IyUi.Red : IyUi.Ink, out _); r.anchorMin = r.anchorMax = Vector2.zero; var g = r.gameObject.AddComponent<CanvasGroup>(); var v = boy.cam.GetComponent<Camera>().WorldToViewportPoint(at); var cs = ui.root.rect.size; var p = new Vector2(v.x * cs.x - 96, v.y * cs.y + 40 - row * 78); for (float t = 0; t < 1.05f && r; t += Time.deltaTime) { r.anchoredPosition = p + Vector2.up * (56 * Mathf.Sqrt(t)); g.alpha = Mathf.Clamp01((1.05f - t) * 4); float k = Mathf.Min(1, t * 9); r.localScale = Vector3.one * Mathf.LerpUnclamped(.6f, 1, 1 + (k - 1) * (k - 1) * (2.7f * (k - 1) + 1.7f)); yield return null; } if (r) Destroy(r.gameObject); }

    // 드라마 차례. "- 3"은 3초 쉼, 자세가 헉이면 조금 있다 홱 움직임
    IEnumerator Deurama(AudioSource tv, Vector3 pm, Vector3 pn, System.Action gasp, System.Action<float> cut, System.Action done)
    {
        yield return new WaitForSeconds(2.2f); int pic = 0; foreach (var s in Said("흰머리 드라마")) { if (s.StartsWith("-")) { yield return new WaitForSeconds(F(s.Substring(1).Trim())); continue; } bool g = s.Contains("(헉"); if (g) { gasp(); if (tvR) tvR.material.SetTexture("_BaseMap", Gr("드라마2")); } else if (s.StartsWith("텔레비전")) { cut(Random.Range(.4f, .9f)); if (tvR) tvR.material.SetTexture("_BaseMap", Gr(pic++ % 2 == 0 ? "드라마1" : "드라마3")); } yield return new WaitForSeconds(HeunMal(s, tv, pm, pn) + .15f); } yield return new WaitForSeconds(.8f); done();
    }
    // 말 한 줄. 엄마 말은 화면 위쪽, 내 말은 아래쪽
    float HeunMal(string s, AudioSource tv, Vector3 pm, Vector3 pn) { int i = s.IndexOf(": "); if (i < 0) return 0; var h = s.Substring(0, i); s = Fill(s.Substring(i + 2)); int k = h.IndexOf('('); if (k > 0) h = h.Substring(0, k); float sec = Read(s) + .25f; bool t = h == "텔레비전"; Voice.Say(t ? tv : mouth, s, t ? .92f : Baeu.Pitch(h), t ? .30f : .17f); ui.Tell(null, s, t ? 2 : s.EndsWith("!") && s.Length <= 9 ? 3 : 0, sec, t ? "텔레비전" : "", h == "나" ? pn : t ? voice["텔레비전"] : pm); return sec; }

    // 손끝에서 대롱거리다 수건으로
    static void OlStep(Ol o, Vector3 hand, float dt, AudioSource ear)
    {
        if (o.down) return; o.t += dt; const int K = Meori.K; if (!o.lay) { for (int j = 0; j < K; j++) o.p[j] += Vector3.down * (dt * .55f); o.p[o.k] = hand; for (int j = o.k + 1; j < K; j++) o.p[j] = o.p[j - 1] + (o.p[j] - o.p[j - 1]).normalized * o.seg; for (int j = o.k - 1; j >= 0; j--) o.p[j] = o.p[j + 1] + (o.p[j] - o.p[j + 1]).normalized * o.seg; if (o.t > .30f) { o.lay = true; o.t = 0; System.Array.Copy(o.p, o.a, K); } return; }
        float u = Mathf.Clamp01(o.t / .42f); for (int j = 0; j < K; j++) { float w = Mathf.SmoothStep(0, 1, Mathf.Clamp01(u * 1.25f - .25f * j / K)); o.p[j] = Vector3.Lerp(o.a[j], o.to[j], w) + Vector3.up * (.045f * Mathf.Sin(w * Mathf.PI)); } if (u >= 1) { o.down = true; System.Array.Copy(o.to, o.p, K); Sfx.Play(ear, "tick", .05f, 2.2f); }
    }
    static readonly List<Vector3> olV = new List<Vector3>(), olN = new List<Vector3>(); static readonly List<Vector2> olU = new List<Vector2>(), olK = new List<Vector2>(); static readonly List<Color> olC = new List<Color>(); static readonly List<int> olT = new List<int>();
    static void OlDraw(Mesh m, List<Ol> l, Vector3 eye)
    {
        olV.Clear(); olN.Clear(); olU.Clear(); olK.Clear(); olC.Clear(); olT.Clear(); const int K = Meori.K; foreach (var o in l) { int b = olV.Count; for (int j = 0; j < K; j++) { var T = (o.p[Mathf.Min(K - 1, j + 1)] - o.p[Mathf.Max(0, j - 1)]).normalized; float u = j / (K - 1f); var s = Vector3.Cross(eye - o.p[j], T).normalized * (o.wid * .5f * (j == 0 ? 1.9f : 1 - .4f * u)); olV.Add(o.p[j] - s); olV.Add(o.p[j] + s); olN.Add(T); olN.Add(T); olU.Add(new Vector2(0, u)); olU.Add(new Vector2(1, u)); olK.Add(new Vector2(.5f, 1)); olK.Add(new Vector2(.5f, 1)); var c = j == 0 ? new Color(.80f, .76f, .70f, .5f) : o.huin ? new Color(.62f, .63f, .66f, .5f) : new Color(.030f, .020f, .015f, .4f); olC.Add(c); olC.Add(c); if (j < K - 1) { int q = b + j * 2; olT.Add(q); olT.Add(q + 2); olT.Add(q + 1); olT.Add(q + 1); olT.Add(q + 2); olT.Add(q + 3); } } }
        m.Clear(); if (olV.Count == 0) return; m.SetVertices(olV); m.SetNormals(olN); m.SetUVs(0, olU); m.SetUVs(1, olK); m.SetColors(olC); m.SetTriangles(olT, 0); m.bounds = new Bounds(Vector3.zero, Vector3.one * 20);
    }
}
