using System.Collections.Generic;
using UnityEngine;

// 길 찾기. 장면을 25센티 칸으로 보고 몸이 들어가는 데만 지나감. 칸은 처음 밟을 때 한 번만 잼
public static class Gil
{
    const float S = .25f; const int N = 480; static byte[] kind; static float[] high; static int scene = -1; static readonly Collider[] buf = new Collider[24]; static readonly RaycastHit[] hits = new RaycastHit[24];
    static float[] g; static int[] from, mark; static int round; static readonly List<(float f, int i)> heap = new List<(float, int)>();
    public static int Mask = ~(1 << 2 | 1 << 5); static int M => mom ? ~(1 << 5) : Mask;      // 놀이터 기구를 막는 것은 2번 켜에 있음

    static bool inside; static float Step => inside ? .19f : .34f;      // 집이랑 교실에서는 밥상 위로 안 올라감
    static void Ready() { int h = UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle.GetHashCode(); if (kind != null && scene == h) return; scene = h; inside = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name is "Jip" or "Gyo" or "Oh" or "Pc"; kind = new byte[N * N]; high = new float[N * N]; bital = new byte[N * N]; g ??= new float[N * N]; from ??= new int[N * N]; mark ??= new int[N * N]; }
    // 켜면 걷는 몸(CharacterController)이랑 똑같이 봄. 한 걸음에 17센티까지만 올라서고 그보다 높은 걸상이나 턱은 돌아감
    public static bool mom; static byte[] bital;
    public static void Forget() => scene = -1;      // 물건을 새로 놓았을 때
    static int I(Vector3 p) => Mathf.Clamp(Mathf.RoundToInt(p.x / S) + N / 2, 0, N - 1) + N * Mathf.Clamp(Mathf.RoundToInt(p.z / S) + N / 2, 0, N - 1);
    static Vector3 P(int i) => new Vector3((i % N - N / 2) * S, high[i], (i / N - N / 2) * S);
    static bool Man(Collider c) => c is CapsuleCollider or CharacterController && c.GetComponentInParent<FolkAnim>();

    // 바닥 높이. 사람은 빼고 near보다 조금 위에서 아래로 봄. 없으면 -99
    static bool bi_; public static float Floor(Vector3 p, float near)
    {
        int n = Physics.RaycastNonAlloc(new Vector3(p.x, near + .62f, p.z), Vector3.down, hits, 1.5f, M, QueryTriggerInteraction.Ignore); float y = -99; for (int i = 0; i < n; i++) if (hits[i].point.y > y && hits[i].normal.y > .5f && !Man(hits[i].collider)) { y = hits[i].point.y; bi_ = hits[i].normal.y < .985f; } return y;
    }
    public static bool Free(Vector3 p, float r = .19f) { int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * ((mom ? .18f : .30f) + r), p + Vector3.up * 1.15f, r, buf, M, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!Man(buf[i])) return false; return true; }
    // 정강이 높이에 걸리는 것. 밥상, 상자
    static bool Low(Vector3 p) { int n = Physics.OverlapSphereNonAlloc(p + Vector3.up * .23f, .12f, buf, M, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!Man(buf[i])) return true; return false; }
    static bool Ok(int i, float near)
    {
        if (kind[i] == 0) { float y = Floor(P(i), near); high[i] = y; bital[i] = (byte)(bi_ ? 1 : 0); kind[i] = (byte)(y > -50 && Free(P(i)) && !(inside && Low(P(i))) ? 1 : 2); if (y <= -50) high[i] = near; } if (mom && kind[i] == 1 && high[i] - near > (bital[i] == 1 ? .34f : .18f)) return false; return kind[i] == 1 && Mathf.Abs(high[i] - near) < (mom ? .34f : Step);
    }
    public static bool Open(Vector3 p) { Ready(); return Ok(I(p), p.y); }
    public static Vector3 Near(Vector3 p) { Ready(); int a = I(p); if (Ok(a, p.y)) return p; for (int r = 1; r < 10; r++) { float best = 1e9f; int at = -1; for (int v = -r; v <= r; v++) for (int u = -r; u <= r; u++) { if (Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) != r) continue; int q = a + u + v * N; if (q < 0 || q >= N * N || !Ok(q, p.y)) continue; float d = (P(q) - p).sqrMagnitude; if (d < best) { best = d; at = q; } } if (at >= 0) return P(at); } return p; }

    // 곧장 갈 수 있나
    public static bool Line(Vector3 a, Vector3 b)
    {
        Ready(); var d = b - a; d.y = 0; int n = Mathf.CeilToInt(d.magnitude / (S * .5f)); float y = a.y; for (int i = 1; i < n; i++) { int q = I(a + d * (i / (float)n)); if (!Ok(q, y)) return false; y = high[q]; } return true;
    }

    // a에서 b까지. 못 가면 가장 가까운 데까지
    public static List<Vector3> Find(Vector3 a, Vector3 b)
    {
        Ready(); var o = new List<Vector3>(); if (Line(a, b)) { o.Add(b); return o; } var goal = Near(b); int s = I(a), t = I(goal); round++; heap.Clear(); g[s] = 0; from[s] = s; mark[s] = round; if (kind[s] != 1) { kind[s] = 1; high[s] = a.y; } Push((goal - a).magnitude, s); int near = s; float nd = (P(s) - goal).sqrMagnitude; int left = 26000;
        while (heap.Count > 0 && left-- > 0)
        {
            int c = Pop(); if (c == t) { near = c; break; } float d = (P(c) - goal).sqrMagnitude; if (d < nd) { nd = d; near = c; }
            for (int k = 0; k < 8; k++)
            {
                int u = k == 0 || k == 4 || k == 5 ? 1 : k == 1 || k == 6 || k == 7 ? -1 : 0, v = k == 2 || k == 4 || k == 6 ? 1 : k == 3 || k == 5 || k == 7 ? -1 : 0, q = c + u + v * N; if (q < 0 || q >= N * N || Mathf.Abs(q % N - c % N) > 1 || !Ok(q, high[c])) continue; if (u != 0 && v != 0 && (!Ok(c + u, high[c]) || !Ok(c + v * N, high[c]))) continue;
                float w = g[c] + (u != 0 && v != 0 ? 1.414f : 1) * S + Tight(q) * .10f; if (mark[q] == round && g[q] <= w) continue; mark[q] = round; g[q] = w; from[q] = c; Push(w + (P(q) - goal).magnitude, q);
            }
        }
        var l = new List<Vector3>(); for (int i = near; i != s; i = from[i]) l.Add(P(i)); l.Reverse(); if (near == t) { if (l.Count > 0) l[l.Count - 1] = goal; if ((b - goal).sqrMagnitude < .04f) l.Add(b); }
        // 보이는 데까지 줄을 팽팽하게
        var at = a; for (int i = 0; i < l.Count;) { int j = i; for (int k = Mathf.Min(l.Count - 1, i + 60); k > i; k--) if (Line(at, l[k])) { j = k; break; } o.Add(l[j]); at = l[j]; i = j + 1; } if (o.Count == 0) o.Add(b); return o;
    }
    static int Tight(int i) { int n = 0; if (i > N && i < N * N - N - 1) { if (kind[i + 1] == 2) n++; if (kind[i - 1] == 2) n++; if (kind[i + N] == 2) n++; if (kind[i - N] == 2) n++; } return n; }
    static void Push(float f, int i) { heap.Add((f, i)); int c = heap.Count - 1; while (c > 0) { int p = (c - 1) / 2; if (heap[p].f <= heap[c].f) break; (heap[p], heap[c]) = (heap[c], heap[p]); c = p; } }
    static int Pop() { int o = heap[0].i; int n = heap.Count - 1; heap[0] = heap[n]; heap.RemoveAt(n); int p = 0; while (true) { int c = p * 2 + 1; if (c >= n) break; if (c + 1 < n && heap[c + 1].f < heap[c].f) c++; if (heap[p].f <= heap[c].f) break; (heap[p], heap[c]) = (heap[c], heap[p]); p = c; } return o; }
}
