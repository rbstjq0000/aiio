using UnityEngine;

// 모래 뺏기의 모래. 칸마다 높이가 있고, 비탈이 가파르면 흘러내리고, 손날에 막히면 앞으로 밀려 쌓임. 모래는 새로 생기거나 없어지지 않음
// 가지는 둘레 모래가 받쳐 주는 만큼 서 있음. 화면이랑 떨어져 있어서 덕배가 머릿속으로 해 볼 때도 씀. x가 음수인 쪽이 나
public class MoraeRule
{
    public const int NX = 136, NZ = 92; public const float Cell = .0062f, HX = NX * Cell / 2, HZ = NZ * Cell / 2, Dt = 1 / 60f, Mine = .165f;      // Mine보다 바깥이 가져온 모래
    const float Handful = 2.6e-4f, Steep = .90f, Rest = .64f, Cling = 1.05f, Skin = .0032f;      // 한 줌 부피, 무너지기 시작하는 비탈, 멈추는 비탈, 축축하면 더 버티는 만큼, 겉에서 구르는 두께
    // 도구. 두 손날이거나 손가락 하나. 반쪽 너비, 끝이 휜 만큼, 막는 높이, 한 번에 박히는 깊이
    public class Tool { public float half, curve, wall, dig, sink; public bool hands; } public static readonly Tool Hands = new Tool { half = .100f, curve = .050f, wall = .050f, dig = .034f, sink = .60f, hands = true }, Finger = new Tool { half = .0115f, curve = .005f, wall = .026f, dig = .016f, sink = .45f };
    // 겉은 햇볕에 말랐고 속은 축축함. wet은 지금 겉으로 드러난 모래가 젖은 만큼. 젖은 모래는 뭉쳐서 턱이 지게 서 있다가 덩어리로 무너짐
    public readonly float[] wet = new float[NX * NZ]; readonly float[] born = new float[NX * NZ]; public System.Collections.Generic.List<Vector2> crumbs; float full; float Damp(int k, float y) { float u = Mathf.Clamp01((born[k] - y - .005f) / .017f); return u * u * (3 - 2 * u); } void Bare(int k) { float w = Damp(k, h[k]); if (w > wet[k]) wet[k] = w; } void Mix(int from, int to, float m) => wet[to] = Mathf.Lerp(wet[to], wet[from], Mathf.Min(1, m / .005f));
    public float Left { get { float s = 0; for (int j = 0; j < NZ; j++) for (int i = 0; i < NX; i++) if (At(i, j).sqrMagnitude < .0144f) s += h[j * NX + i]; return full > 0 ? Mathf.Clamp01(s / full) : 1; } } public float Need => Mathf.Lerp(.34f, .85f, Mathf.Clamp01((Left - .25f) / .4f));      // 가운데 남은 모래, 한 번에 꼭 가져올 만큼(줌). 모래가 줄면 조금만 가져가도 됨
    public readonly float[] h = new float[NX * NZ]; public readonly Vector2[] flow = new Vector2[NX * NZ]; readonly bool[] hot = new bool[NX * NZ]; public Vector2 tilt, vel; public float slid; public bool down, loose; float quiet; static readonly int[] di = { 1, -1, 0, 0, 1, -1, 1, -1 }, dj = { 0, 0, 1, -1, 1, -1, -1, 1 };
    public MoraeRule Copy() { var c = new MoraeRule(); System.Array.Copy(h, c.h, h.Length); System.Array.Copy(hot, c.hot, hot.Length); System.Array.Copy(wet, c.wet, wet.Length); System.Array.Copy(born, c.born, born.Length); c.full = full; c.tilt = tilt; c.vel = vel; c.loose = loose; c.down = down; c.round = round; return c; }
    public static Vector2 At(int i, int j) => new Vector2((i + .5f) * Cell - HX, (j + .5f) * Cell - HZ);
    static int I(float x) => Mathf.Clamp((int)((x + HX) / Cell), 0, NX - 1); static int J(float z) => Mathf.Clamp((int)((z + HZ) / Cell), 0, NZ - 1);
    public float High(Vector2 p) { float x = Mathf.Clamp((p.x + HX) / Cell - .5f, 0, NX - 1.001f), y = Mathf.Clamp((p.y + HZ) / Cell - .5f, 0, NZ - 1.001f); int i = (int)x, j = (int)y, k = j * NX + i; x -= i; y -= j; return Mathf.Lerp(Mathf.Lerp(h[k], h[k + 1], x), Mathf.Lerp(h[k + NX], h[k + NX + 1], x), y); }
    public float Pile(int w) { float s = 0; for (int j = 0; j < NZ; j++) for (int i = 0; i < NX; i++) { float x = At(i, j).x; if (w == 0 ? x < -Mine : x > Mine) s += h[j * NX + i]; } return s * Cell * Cell / Handful; }

    public void Heap(System.Random r)
    {
        float a = (float)r.NextDouble() * 6.28f, b = (float)r.NextDouble() * 6.28f; for (int j = 0; j < NZ; j++) for (int i = 0; i < NX; i++) { var p = At(i, j); float g = Mathf.Atan2(p.y, p.x), R = .172f * (1 + .045f * Mathf.Sin(2 * g + a) + .03f * Mathf.Sin(3 * g + b)), d = p.magnitude; h[j * NX + i] = Mathf.Max(0, .125f * (1.10f - Mathf.Sqrt(d * d + .0009f) / R) + ((float)r.NextDouble() - .5f) * .0022f * (d < R ? 1 : 0)); }
        tilt = vel = Vector2.zero; down = false; loose = true; for (int k = 0; k < 30; k++) Settle(); System.Array.Copy(h, born, h.Length); System.Array.Clear(wet, 0, wet.Length); full = 0; full = Raw(); System.Array.Clear(flow, 0, flow.Length);
    }

    float Raw() { float s = 0; for (int j = 0; j < NZ; j++) for (int i = 0; i < NX; i++) if (At(i, j).sqrMagnitude < .0144f) s += h[j * NX + i]; return s; }

    // ── 손날 ── 두 손이 가운데서 만나는 둥근 벽. p는 벽 한가운데, sg는 끌어오는 쪽(나 -1, 덕배 1), low는 손날 밑 높이
    public static Vector2 Edge(Vector2 p, float s, int sg, Tool u) => p + new Vector2(sg * u.curve * s * s, s * u.half);
    static readonly float[] ahead = { .95f, 1.75f, 2.6f }, part = { .42f, .35f, .23f };
    public void Push(Vector2 a, Vector2 b, int sg, float low, Tool u)
    {
        var d = b - a; int n = Mathf.Max(1, Mathf.CeilToInt(d.magnitude / (Cell * .5f))), E = u.hands ? 22 : 4; var go = d.sqrMagnitude > 1e-10f ? d.normalized : new Vector2(sg, 0); if (Vector2.Dot(go, new Vector2(sg, 0)) < 0) go = new Vector2(sg, 0);
        for (int k = 1; k <= n; k++)
        {
            var p = Vector2.Lerp(a, b, k / (float)n); for (int e = -E; e <= E; e++)
            {
                float s = e / (float)E; var q = Edge(p, s, sg, u); var into = (go + new Vector2(0, -s * .45f)).normalized; float bed = low + (u.hands ? .0030f * Mathf.Abs(Mathf.Sin(s * 13)) : 0), wall = u.wall * (u.hands && Mathf.Abs(s) < .08f ? .5f : 1);      // 손가락 자국, 두 손 사이로 새는 틈
                for (int t = 0; t < 2; t++) { var c = q - into * (t * Cell * .8f); int from = J(c.y) * NX + I(c.x); if (h[from] - bed > u.wall * 1.7f && t > 0) continue; float over = Mathf.Min(h[from] - bed, wall); if (over <= 1e-5f) continue; h[from] -= over; Bare(from); for (int m = 0; m < 3; m++) { var f = q + into * Cell * ahead[m]; int to = J(f.y) * NX + I(f.x); float g = over * part[m]; h[to] += g; Mix(from, to, g); hot[to] = true; flow[to] += into * Mathf.Min(1, g / Skin) * .6f; } flow[from] += into * Mathf.Min(1, over / Skin); loose = true; quiet = 0; }
            }
            if ((k & 1) == 0) Settle();
        }
        // 손이 가지를 건드리면 그대로 밀림
        for (int e = -7; e <= 7; e++) if (Edge(b, e / 7f, sg, u).magnitude < (u.hands ? .013f : .008f)) { vel += go * (4 + d.magnitude / Dt * 130); break; }
    }

    // 가파른 데는 옆 칸으로 흘러내림. 한 번 무너진 자리는 완만해질 때까지 계속 흐름
    void Settle()
    {
        if (!loose) return; float move = 0; bool any = false; for (int j = 1; j < NZ - 1; j++) for (int i = 1; i < NX - 1; i++)
        {
            int k = j * NX + i; float hk = h[k]; if (hk < 2e-4f) { hot[k] = false; continue; } float lim = (hot[k] ? Rest + wet[k] * .42f : Steep + wet[k] * Cling) * Cell; int best = -1; float top = 0; for (int q = 0; q < 8; q++) { float o = (hk - h[k + dj[q] * NX + di[q]]) - lim * (q < 4 ? 1 : 1.4142f); if (o > top) { top = o; best = q; } }
            if (best < 0) { hot[k] = false; continue; } int to = k + dj[best] * NX + di[best]; float m = Mathf.Min(hk, top * .42f); if (m < 2e-6f) { hot[k] = false; continue; } if (!hot[k] && wet[k] > .3f && crumbs != null && crumbs.Count < 60) crumbs.Add(At(i, j)); h[k] -= m; Bare(k); h[to] += m; Mix(k, to, m); hot[k] = hot[to] = true; any = true; move += m; var dir = new Vector2(di[best], dj[best]) * (best < 4 ? 1 : .7071f); float f = Mathf.Min(1, m / Skin); flow[k] += dir * f; flow[to] += dir * f * .5f;
        }
        slid += move; if (!any) { quiet += Dt; if (quiet > .1f) loose = false; } else quiet = 0;
    }

    // ── 가지 ── 둘레 열두 군데 모래 높이로 버티는 힘. 한쪽이 비면 그쪽으로 기울고, 옆 모래가 쓸려 가면 같이 끌려감
    static readonly Vector2[] Dirs = MakeDirs(); static Vector2[] MakeDirs() { var d = new Vector2[12]; for (int k = 0; k < 12; k++) d[k] = new Vector2(Mathf.Cos(k * .5236f), Mathf.Sin(k * .5236f)); return d; }
    float Prop(int k) => Mathf.Clamp01((High(Dirs[k] * .024f) * .6f + High(Dirs[k] * .046f) * .55f - .020f) / .098f);
    public int round; public float Hold { get { float s = 0; for (int k = 0; k < 12; k++) s += Prop(k); return s / 12 * (1 - .035f * Mathf.Clamp(round - 6, 0, 14)); } } public Vector2 Lean { get { var v = Vector2.zero; for (int k = 0; k < 12; k++) v += Dirs[k] * (1 - Prop(k)); return v / 12; } }
    public const float Fall = 10;
    public void Tick()
    {
        slid = 0; Settle(); Settle(); for (int k = 0; k < wet.Length; k++) wet[k] *= .99985f; if (down) return; float hold = Hold; var drag = Vector2.zero; int ci = NX / 2, cj = NZ / 2; for (int j = -3; j <= 3; j++) for (int i = -3; i <= 3; i++) drag += flow[(cj + j) * NX + ci + i];
        var n = tilt.sqrMagnitude > .0001f ? tilt.normalized : Lean.normalized; var to = Lean * (30 / Mathf.Max(.14f, hold)) + n * Mathf.Max(0, .50f - hold) * 52; float stiff = 50 + 300 * hold; vel += ((to - tilt) * stiff - vel * (3 + 13 * hold)) * Dt + Vector2.ClampMagnitude(drag, 12) * .16f; tilt += vel * Dt; if (tilt.magnitude > Fall || hold < .20f) down = true;
    }
    public bool Quiet => !loose && vel.magnitude < .8f; public float Risk => Mathf.Clamp01(tilt.magnitude / Fall * .75f + Mathf.Clamp01((.62f - Hold) / .5f) * .5f);

    // 한 번 끌어오기를 통째로 해 보기. 덕배가 어디를 팔지 고를 때 씀
    public static float LowAt(float top, float gone, Tool u) => Mathf.Max(.003f, top - u.dig - gone * u.sink);
    public float Try(Vector2 from, int sg, float speed, Tool u) { float had = Pile(sg < 0 ? 0 : 1), top = High(from); var p = from; for (int i = 0; i < 160 && !down; i++) { var q = p + new Vector2(sg, 0) * speed * Dt; if (q.x * sg > .29f) break; Push(p, q, sg, LowAt(top, (q - from).magnitude, u), u); p = q; Tick(); } for (int i = 0; i < 24 && !down; i++) Tick(); return Pile(sg < 0 ? 0 : 1) - had; }
}
