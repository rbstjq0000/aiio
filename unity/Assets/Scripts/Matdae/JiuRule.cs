using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 지우개 따먹기 규칙이랑 판정. 치는 순간 따로 떼어 둔 물리 장면에서 멈출 때까지 다 굴려 보고, 화면은 적어 둔 걸 그대로 틀기만 함
// 상대 지우개 위에 올라타거나 상대가 책상에서 떨어지면 이김. 들어오는 건 (어느 쪽, 얼마나 멀리, 치는 법, 씨앗)뿐
// 같은 걸 넣어도 아주 조금씩 다르게 구를 때가 있음. 온라인으로 붙일 땐 다시 굴리지 말고 적어 둔 걸 그대로 보낼 것
// 작은 물건은 물리가 못 미더워서 열 배로 키워서 굴림(중력도 열 배)
public class JiuRule : System.IDisposable
{
    public const int Kinds = 6; const float K = 10, G = 98.1f; public const float Dt = 1 / 120f, Hx = .20f, Hz = .30f;      // 책상 반 폭. x는 둘 사이, z는 옆
    public static readonly Vector3[] Size = { new Vector3(.070f, .0155f, .036f), new Vector3(.052f, .0115f, .023f), new Vector3(.044f, .0100f, .034f), new Vector3(.060f, .0070f, .026f), new Vector3(.030f, .0120f, .022f), new Vector3(.050f, .0105f, .019f) };
    public static readonly string[] Names = { "왕지우개", "말랑 지우개", "딸기 냄새 지우개", "날쌘 지우개", "쓰다 만 토막", "연필 볼펜 지우개" }, Says = { "무거워서 잘 안 밀림. 대신 올라타이기도 쉬움", "잘 안 미끄러지고 폭신함", "넓적함. 냄새는 진짜 딸기", "얇아서 밑에는 못 들어가도 위로는 잘 올라감", "작아서 맞히기 힘듦. 멀리도 날아감", "꺼끌꺼끌해서 그 자리에 딱 섬" };
    static readonly float[] Grip = { .42f, .62f, .48f, .36f, .56f, .78f }, Spring = { .08f, .22f, .16f, .10f, .20f, .05f };
    public class Put { public int kind; public Vector3 p; public Quaternion q = Quaternion.identity; }
    public struct Knock { public float t, k; public int who; public bool each; }      // each면 지우개끼리 부딪힌 것
    public class Play_ { public readonly List<Vector3>[] p = { new List<Vector3>(), new List<Vector3>() }; public readonly List<Quaternion>[] q = { new List<Quaternion>(), new List<Quaternion>() }; public readonly List<Knock> knocks = new List<Knock>(); public int top = -1, lean = -1; public readonly bool[] off = new bool[2]; public float Sec => p[0].Count * Dt; public int Winner(int by) => off[0] && off[1] ? 1 - by : off[0] ? 1 : off[1] ? 0 : top; }

    public readonly Put[] put = new Put[2]; public int turn, shots; readonly Scene scene; readonly PhysicsScene phys; readonly bool own; readonly List<Object> junk = new List<Object>(); readonly Rigidbody[] rb = new Rigidbody[2]; readonly BoxCollider[] col = new BoxCollider[2]; uint seed;
    public JiuRule(Scene s, uint seed, bool own) { scene = s; this.own = own; phys = s.GetPhysicsScene(); this.seed = seed == 0 ? 1 : seed; Box("책상", new Vector3(0, -.011f, 0), new Vector3(Hx * 2, .022f, Hz * 2), .40f, .12f); Box("바닥", new Vector3(0, -.68f - .05f, 0), new Vector3(3, .1f, 3), .5f, .2f); }
    public static JiuRule Make(uint seed) => new JiuRule(SceneManager.CreateScene("지우개 물리 " + seed, new CreateSceneParameters(LocalPhysicsMode.Physics3D)), seed, true);
    public void Dispose() { foreach (var o in junk) if (o) Object.DestroyImmediate(o); junk.Clear(); if (own && scene.isLoaded) SceneManager.UnloadSceneAsync(scene); }

    static float Rnd(ref uint s) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return (s & 0xffffff) / 16777216f; }
    public uint Next() { Rnd(ref seed); return seed; }
    BoxCollider Box(string n, Vector3 at, Vector3 size, float grip, float spring)
    {
        var g = new GameObject(n) { hideFlags = HideFlags.DontSave }; SceneManager.MoveGameObjectToScene(g, scene); g.transform.position = at * K; var b = g.AddComponent<BoxCollider>(); b.size = size * K; var m = new PhysicsMaterial { dynamicFriction = grip, staticFriction = grip * 1.15f, bounciness = spring, frictionCombine = PhysicsMaterialCombine.Average, bounceCombine = PhysicsMaterialCombine.Average }; b.sharedMaterial = m; junk.Add(g); junk.Add(m); return b;
    }

    // 세기(0~1)만큼 치면 얼마나 가나. 무거운 건 덜 가고 가벼운 건 더 감
    static readonly float[] Light = { .90f, 1.00f, .97f, 1.08f, 1.10f, 1.02f };
    public static float Reach(int kind, int way, float power) => Mathf.Lerp(way == 1 ? .10f : .05f, way == 1 ? .52f : .37f, power) * Light[kind];
    public static float Need(int kind, int way, float dist) => Mathf.InverseLerp(way == 1 ? .10f : .05f, way == 1 ? .52f : .37f, dist / Light[kind]);
    // 치는 쪽으로 반 길이(x)랑 지금 높이(y). 비스듬히 놓였거나 서 있어도 맞음
    public Vector2 Span(int w, Vector2 d) { var s = Size[put[w].kind] / 2; var q = put[w].q; var f = new Vector3(d.x, 0, d.y); Vector3 a = q * Vector3.right, b = q * Vector3.up, c = q * Vector3.forward; return new Vector2(Mathf.Abs(Vector3.Dot(a, f)) * s.x + Mathf.Abs(Vector3.Dot(b, f)) * s.y + Mathf.Abs(Vector3.Dot(c, f)) * s.z, put[w].p.y + Mathf.Abs(a.y) * s.x + Mathf.Abs(b.y) * s.y + Mathf.Abs(c.y) * s.z); }
    public static float Weight(int kind) { var s = Size[kind]; return s.x * s.y * s.z * 1.4e3f; }
    public void Lay(int a, int b)
    {
        for (int w = 0; w < 2; w++) { int k = w == 0 ? a : b; put[w] = new Put { kind = k, p = new Vector3((w == 0 ? -1 : 1) * (.105f + .02f * Rnd(ref seed)), Size[k].y / 2, (Rnd(ref seed) - .5f) * .14f), q = Quaternion.Euler(0, (Rnd(ref seed) - .5f) * 36, 0) }; } shots = 0;
    }

    // 걸친 건 무효라 친 사람 지우개를 제 쪽에 다시 놓음
    public void Back(int w) { int k = put[w].kind; float z = Mathf.Clamp(put[1 - w].p.z + (Rnd(ref seed) - .5f) * .10f, -.10f, .10f); put[w] = new Put { kind = k, p = new Vector3((w == 0 ? -1 : 1) * (.125f + .02f * Rnd(ref seed)), Size[k].y / 2, z), q = Quaternion.Euler(0, (Rnd(ref seed) - .5f) * 36, 0) }; var o = put[1 - w]; o.p = new Vector3(o.p.x, Mathf.Max(o.p.y, 0), o.p.z); }

    // way 0은 눌러 튕기기(폴짝 뜀), 1은 밀어 치기(미끄러짐), 2는 무릎으로 책상 툭(둘 다 들썩)
    public Play_ Play(int w, Vector2 dir, float dist, int way, uint luck)
    {
        var r = new Play_(); luck = luck == 0 ? 1 : luck; for (int i = 0; i < 4; i++) Rnd(ref luck); float N() => Rnd(ref luck) * 2 - 1;
        for (int i = 0; i < 2; i++)
        {
            var s = Size[put[i].kind]; col[i] = Box("지우개", put[i].p, s, Grip[put[i].kind], Spring[put[i].kind]); col[i].transform.rotation = put[i].q; col[i].contactOffset = .004f; var b = rb[i] = col[i].gameObject.AddComponent<Rigidbody>(); b.useGravity = false; b.mass = Weight(put[i].kind) * 100; b.linearDamping = 0; b.angularDamping = .15f; b.maxAngularVelocity = 60; b.sleepThreshold = 0; b.solverIterations = 12; b.solverVelocityIterations = 6; b.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }
        Physics.SyncTransforms(); dir = dir.normalized; var f = new Vector3(dir.x, 0, dir.y); var side = Vector3.Cross(Vector3.up, f); dist = Mathf.Max(.01f, dist) * (1 + .006f * N());
        if (way == 0) { float A = Mathf.Clamp(Mathf.Atan2(4 * .034f, dist), 60 * Mathf.Deg2Rad, 79 * Mathf.Deg2Rad), v = Mathf.Sqrt(G * dist * K / Mathf.Sin(2 * A)); rb[w].linearVelocity = (f * Mathf.Cos(A) + Vector3.up * Mathf.Sin(A)) * v; rb[w].angularVelocity = side * (.35f * N() + .6f) + Vector3.up * .6f * N() + f * .25f * N(); }
        else if (way == 1) { float mu = (Grip[put[w].kind] + .40f) / 2; rb[w].linearVelocity = f * Mathf.Sqrt(2 * mu * G * dist * K) * 1.50f; rb[w].angularVelocity = Vector3.up * .5f * N(); }
        else { int o = 1 - w; float s = o == 1 ? 1 : -1; rb[o].linearVelocity = new Vector3(s * (5.7f + 2.0f * N()), 7.0f, N() * 4); rb[o].angularVelocity = new Vector3(N() * 4, N() * 2, N() * 4); rb[w].linearVelocity = new Vector3(0, 3.5f, 0); }
        var was = new[] { rb[0].linearVelocity, rb[1].linearVelocity }; int calm = 0; for (int i = 0; i < 480; i++)
        {
            for (int k = 0; k < 2; k++) rb[k].AddForce(Vector3.down * G, ForceMode.Acceleration); phys.Simulate(Dt); bool still = true; float[] hit = new float[2];
            for (int k = 0; k < 2; k++) { r.p[k].Add(rb[k].position / K); r.q[k].Add(rb[k].rotation); var v = rb[k].linearVelocity; hit[k] = (v - was[k] - Vector3.down * G * Dt).magnitude; was[k] = v; if (rb[k].position.y < -1.5f) r.off[k] = true; if (v.sqrMagnitude > .012f || rb[k].angularVelocity.sqrMagnitude > .03f) still = false; }
            bool both = hit[0] > 1.6f && hit[1] > 1.6f; for (int k = 0; k < 2; k++) if (hit[k] > 2.2f && (!both || k == 0)) { int n = r.knocks.Count; if (n > 0 && r.knocks[n - 1].who == k && i * Dt - r.knocks[n - 1].t < .04f) continue; r.knocks.Add(new Knock { t = i * Dt, k = Mathf.Clamp01(hit[k] / 14), who = k, each = both }); }
            calm = still ? calm + 1 : 0; if (calm > 14 || (r.off[0] || r.off[1]) && i * Dt > 1.3f) break;
        }
        for (int k = 0; k < 2; k++) if (!r.off[k] && rb[k].position.y < -.5f) r.off[k] = true; if (!r.off[0] && !r.off[1]) for (int k = 0; k < 2; k++) { int n = On(k); if (n == 2) r.top = k; else if (n == 1) r.lean = k; }
        for (int k = 0; k < 2; k++) { put[k].p = rb[k].position / K; put[k].q = rb[k].rotation; var g = rb[k].gameObject; junk.Remove(g); junk.Remove(col[k].sharedMaterial); Object.DestroyImmediate(col[k].sharedMaterial); Object.DestroyImmediate(g); } return r;
    }
    // k번 지우개를 아래로 살짝 내려 보고 상대에 닿으면 올라탄 것(2). 한 귀퉁이가 책상에 닿아 있으면 걸친 것(1)이라 무효
    int On(int k)
    {
        var h = Size[put[k].kind] * K / 2; if (!phys.BoxCast(rb[k].position + Vector3.up * .03f, h * .94f, Vector3.down, out var hit, rb[k].rotation, .075f) || hit.collider != col[1 - k] || hit.normal.y < .5f || rb[k].position.y < rb[1 - k].position.y) return 0;
        float low = 9; for (int i = 0; i < 8; i++) low = Mathf.Min(low, (rb[k].position + rb[k].rotation * new Vector3((i & 1) == 0 ? -h.x : h.x, (i & 2) == 0 ? -h.y : h.y, (i & 4) == 0 ? -h.z : h.z)).y); return low > Size[put[1 - k].kind].y * K * .24f ? 2 : 1;
    }

    // ── 덕배 머리 ── 자리를 안 바꾸고 굴려만 봄
    public Play_ Try(int w, Vector2 dir, float dist, int way, uint luck) { var a = put[0]; var b = put[1]; put[0] = new Put { kind = a.kind, p = a.p, q = a.q }; put[1] = new Put { kind = b.kind, p = b.p, q = b.q }; var r = Play(w, dir, dist, way, luck); put[0] = a; put[1] = b; return r; }
    public struct Shot { public Vector2 dir; public float dist, score; public int way; }
    public Shot Idea(int w, int i)
    {
        var d3 = put[1 - w].p - put[w].p; var d = new Vector2(d3.x, d3.z); int way = i % 3 == 2 ? 1 : 0; float turn = way == 1 ? new[] { 0, 6, -6 }[i / 3 % 3] : new[] { 0, 3.5f, -3.5f }[i / 6 % 3]; var s = new Shot { way = way, dir = Quaternion.Euler(0, 0, turn) * d.normalized, dist = way == 1 ? d.magnitude + .10f + .08f * (i / 9 % 3) : d.magnitude * new[] { 1, .90f, .80f, 1.08f }[i / 2 % 4] }; var r = Try(w, s.dir, s.dist, s.way, 77u + (uint)i); int n = r.Winner(w); s.score = n == w ? 1 : n >= 0 ? -1 : 0;
        if (n < 0) { var e = put[1 - w].p; float me = Edge(r.p[w][r.p[w].Count - 1]), it = Edge(r.p[1 - w][r.p[1 - w].Count - 1]); s.score += .3f * (Mathf.Clamp01(1 - it / .08f) - Mathf.Clamp01(1 - me / .08f)); } return s;
    }
    static float Edge(Vector3 p) => Mathf.Min(Hx - Mathf.Abs(p.x), Hz - Mathf.Abs(p.z));
}
