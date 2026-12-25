using System.Collections.Generic;
using UnityEngine;

// 끈끈이 손. 고무줄이랑 말랑한 손을 점으로 이어서 굴림. 화면이랑 상관없음
// 자리는 판 기준 미터. 0번 점이 손에 쥔 끝, 뒤쪽 넷이 끈끈이 손(손목, 손바닥, 손가락 밑, 손가락 끝)
public class KkeunRule
{
    public const int Rope = 12, Hand = 4, N = Rope + Hand, Kinds = 6; public const float DeskX = .215f, DeskZ = .31f, Dt = 1f / 960, Seg = .0055f, Palm = .0185f, Grav = 7.5f;
    public class Item { public int kind, by = -1, state; public Vector3 p, v; public float yaw; }      // state: 0 책상, 1 붙음, 2 구르거나 떨어지는 중, 3 누가 가져감, 4 바닥으로 떨어짐, 5 채여서 날아가는 중(by 쪽으로)
    // 자리는 책상 기준. sg가 -1이면 건너편에서 던지는 사람. 규칙 안에서는 늘 자기 쪽에서 본 자리로 셈
    public float sg = 1; Vector3 off; Vector3 F(Vector3 q) => new Vector3(q.x * sg, q.y, q.z * sg); public bool duo;
    // 동전, 사탕, 쪽지, 반지, 주사위, 코 푼 휴지: 무게, 크기, 높이, 붙는 넓이
    public static readonly float[] Mass = { .0062f, .0050f, .0012f, .0026f, .0040f, .0016f }, Wide = { .0135f, .0150f, .0165f, .0120f, .0100f, .0170f }, Tall = { .0022f, .0140f, .0030f, .0035f, .0130f, .0230f }, Area = { 1.25f, .72f, 1.15f, .62f, .85f, 1.2f };
    public readonly Vector3[] p = new Vector3[N], v = new Vector3[N]; readonly float[] m = new float[N], rest = new float[N], k = new float[N], load = new float[N], slack = new float[N]; Vector3 last; float yank, fresh; public readonly bool[] stuck = new bool[N]; readonly Vector3[] f = new Vector3[N], at = new Vector3[N]; public readonly List<Item> items = new List<Item>(); public Item held; public float clean = 1, grab, pull; float acc; int[] on = new int[N];
    // 팽팽함. ten은 살짝 늦게 따라가는 줄 힘, Cap은 붙어서 버티는 힘. 넘기면 손가락부터 떨어짐
    public static float Pull = .24f; public float ten, peel, crisp; public int peels, wound; public float Cap => .13f + .11f * Mathf.Clamp(cover * clean + .20f * crisp, 0, 1.2f); public float Ratio => held != null ? ten / Cap : Stuck ? ten / .22f : 0;
    // 확 채기. 0 헛챔(늘어지기만), 1 물건이 날아옴, 2 뜯김
    public int Jerk(Vector3 to, float err) { if (held == null) return 0; float r = Ratio; if (r < .55f) { peel += .40f; return 0; } if (r > 1.12f) { Drop(); return 2; } const float T = .32f; var it = held; float miss = Mathf.Abs(r - .84f) / .28f; to.z += err * miss * .16f; it.state = 5; it.v = F((to - F(it.p)) / T) + Vector3.up * .5f * Grav * T; Free(); return 1; }
    public void Free() { held = null; for (int i = Rope; i < N; i++) { on[i] = -1; stuck[i] = false; } peel = 0; peels = 0; }
    void Drop() { drops++; if (!duo) { held.state = 2; held.v = Vector3.zero; } Free(); }      // 둘이 붙어 있었으면 남은 쪽이 쥠
    public void Lose() { if (held != null) { drops++; Free(); } }
    public void Ready() { flying = been = false; crisp = 0; wound = 0; for (int i = 1; i < Rope; i++) slack[i] = Seg; }
    // 줄을 손가락에 한 바퀴 감기
    public bool Wind() { if (wound >= 4) return false; wound++; for (int i = 1; i < Rope; i++) { slack[i] = Seg * Mathf.Pow(.84f, wound); rest[i] = Mathf.Min(rest[i], rest[i] * .84f); } return true; }
    // 세게 치면 옆에 있던 것도 통 튐
    public int Jolt(Vector3 q, float h) { int n = 0; foreach (var it in items) if (it.state == 0) { var ip = F(it.p); var d = new Vector3(ip.x - q.x, 0, ip.z - q.z); float l = d.magnitude; if (l > .10f) continue; float u = (1 - l / .10f) * h; it.v = F(d) / Mathf.Max(l, .01f) * u * .14f + Vector3.up * u * .34f; it.state = 2; n++; } return n; }
    public int slaps, pops, drops; public float hit; public bool flying; public static float Tear = .012f, Snap = 12f;
    public KkeunRule() { for (int i = 0; i < N; i++) { bool h = i >= Rope; m[i] = h ? .0020f : .00035f; rest[i] = slack[i] = h ? i == Rope ? .004f : Palm : Seg; k[i] = h ? 26 : 13; on[i] = -1; } }
    public void Hang(Vector3 g) { for (int i = 0; i < N; i++) { p[i] = g + Vector3.down * (i == 0 ? 0 : Mathf.Min(i, Rope - 1) * Seg * 1.25f + Mathf.Max(0, i - Rope + 1) * Palm); v[i] = Vector3.zero; stuck[i] = false; on[i] = -1; load[i] = 0; rest[i] = slack[i]; } last = g; yank = fresh = ten = peel = 0; peels = wound = 0; for (int i = 1; i < Rope; i++) slack[i] = rest[i] = Seg; if (held != null) { held.state = 2; held = null; } flying = false; }
    bool been; public void Launch(Vector3 vel) { flying = true; been = false; for (int i = 1; i < N; i++) { float u = Mathf.Clamp01((i + 1f) / Rope); stuck[i] = false; v[i] = vel * u; } }
    public bool Stuck { get { for (int i = Rope; i < N; i++) if (stuck[i]) return true; return false; } }
    static bool Over(Vector3 q) => Mathf.Abs(q.x) < DeskX && Mathf.Abs(q.z) < DeskZ;

    public void Step(Vector3 grip)
    {
        const float dt = Dt; var gv = (grip - last) / dt; last = grip; yank = Mathf.Lerp(yank, Mathf.Min(gv.magnitude, 3), .02f); bool st = Stuck && fresh > 0; for (int i = 1; i < Rope; i++) { float l = (p[i] - p[i - 1]).magnitude; rest[i] = Mathf.Lerp(rest[i], st ? Mathf.Max(slack[i], l * .94f) : slack[i], (st ? 11 : Stuck ? .5f : 4) * dt); } fresh = Mathf.Max(0, fresh - dt / .45f);      // 젤이라 늘어난 채 붙어 있으면 스르르 풀리고, 떨어지면 다시 오므라듦
        for (int i = 0; i < N; i++) f[i] = Vector3.down * Grav * m[i] - v[i] * ((i >= Rope ? .0032f : .0011f) + (flying ? 0 : m[i] * 14));
        for (int i = 1; i < N; i++) { var d = p[i] - p[i - 1]; float l = d.magnitude; if (l < 1e-6f) continue; d /= l; float s = l - rest[i], t = (s > 0 ? s : i >= Rope ? s : s * .15f) * k[i] + Vector3.Dot(v[i] - v[i - 1], d) * (i >= Rope ? .055f : .010f); f[i] -= d * t; f[i - 1] += d * t; if (i == Rope) pull = t; }
        for (int i = Rope + 1; i < N; i++) { var a = p[i - 1] - p[i - 2]; var b = p[i] - p[i - 1]; var c = (a.normalized - b.normalized) * .010f; f[i] += c; f[i - 1] -= c; }      // 손바닥은 펴지려고 함
        float extra = 0; int cnt = 0; if (held != null) { for (int i = Rope; i < N; i++) if (on[i] == 1) cnt++; if (cnt > 0) extra = Mass[held.kind] / cnt; } var was = Vector3.zero; var now = Vector3.zero;
        for (int i = 1; i < N; i++)
        {
            if (duo && held != null && on[i] == 1) { v[i] = F(held.v); p[i] += v[i] * dt; stuck[i] = false; continue; }
            if (stuck[i]) { var u = f[i]; float need = Tear * grab * clean * (1 + Snap * yank + 9 * fresh); load[i] = Mathf.Lerp(load[i], Mathf.Max(u.y, 0) + new Vector2(u.x, u.z).magnitude * .45f, .06f); if (load[i] > need) { stuck[i] = false; pops++; load[i] = 0; } else { v[i] = Vector3.zero; continue; } }
            float mm = m[i]; if (held != null && on[i] == 1) { mm += extra; f[i].y -= extra * Grav; was += v[i]; }
            v[i] += f[i] / mm * dt; p[i] += v[i] * dt; float floor = -.68f, th = i >= Rope ? .0032f : .0012f; if (held != null && on[i] == 1) th += Tall[held.kind];
            if (Over(p[i]) && p[i].y > -.02f) { floor = 0; if (i >= Rope && held == null && v[i].y < 0) foreach (var it in items) if ((it.state <= 1 || it.state == 2 && it.p.y < .035f) && new Vector2(it.p.x * sg - p[i].x, it.p.z * sg - p[i].z).magnitude < Wide[it.kind] + .010f && p[i].y < it.p.y + Tall[it.kind] + th) { Take(it, i); th += Tall[it.kind]; break; } }
            if (p[i].y < floor + th)
            {
                p[i].y = floor + th; if (i >= Rope && flying && floor == 0) { float h = -v[i].y; if (h > .12f) { if (i == N - 1 || i == Rope + 1) { if (hit <= 0) slaps++; hit = Mathf.Max(hit, h); } } if (held == null || on[i] != 1) { if (!stuck[i] && load[i] == 0) { stuck[i] = true; if (!been) { been = true; fresh = 1; } grab = Mathf.Clamp(h / 1.1f + .25f * crisp, .45f, 1.2f); } } v[i] = Vector3.zero; }
                else { if (v[i].y < 0) v[i].y = 0; v[i].x *= .90f; v[i].z *= .90f; }
            }
            if (held != null && on[i] == 1) now += v[i];
        }
        p[0] = grip; v[0] = Vector3.zero; if (held != null && cnt > 0 && !duo) Carry((now - was) / cnt / dt, dt);
        ten = Mathf.Lerp(ten, Mathf.Max(0, pull) + Pull * yank, .02f); if (held != null) { float r = ten / Cap; peel = Mathf.Max(0, peel + (r > 1 ? 1.4f + (r - 1) * 14 : -.6f) * dt); int w = Mathf.Min(3, (int)(peel * 3)); if (w > peels) { pops++; stuck[Rope + w - 1] = false; load[Rope + w - 1] = .001f; } peels = w; if (peel >= 1) Drop(); }
    }
    // 물건 혼자 움직이는 것. 두 사람 것을 다 굴린 다음 한 번
    public static void Loose(List<Item> items)
    {
        const float dt = Dt; foreach (var it in items) if (it.state == 5) { it.v.y -= Grav * dt; it.p += it.v * dt; if (it.p.y < -.30f) it.state = 4; }
        foreach (var it in items) if (it.state == 2) { it.v.y -= Grav * dt; it.p += it.v * dt; if (Over(it.p) && it.p.y > -.03f) { if (it.p.y <= 0) { it.p.y = 0; if (it.v.y < -.3f) { it.v.y *= -.25f; it.v.x *= .6f; it.v.z *= .6f; } else { it.v.y = 0; it.v.x *= .985f; it.v.z *= .985f; if (new Vector2(it.v.x, it.v.z).magnitude < .02f) { it.v = Vector3.zero; it.state = 0; } } } } else if (it.p.y < -.68f) { it.p.y = -.68f; it.state = 4; } }
    }
    // 끈끈이 줄다리기. 팽팽한 쪽으로 끌려감
    public static void Tug(KkeunRule a, KkeunRule b, Item it) { Vector3 Way(KkeunRule r) { var d = r.F(r.p[0]) - it.p; d.y = 0; return d.normalized * r.ten; } var v = (Way(a) + Way(b)) * 2.6f; it.v = Vector3.Lerp(it.v, new Vector3(v.x, 0, v.z), .03f); it.p += it.v * Dt; }
    // 줄다리기 중에 채기. 팽팽할 때 잘 채면 상대 손에서 뜯어 옴
    public int Snatch(KkeunRule o, Vector3 to, float err) { if (held == null) return 0; float q = Mathf.Clamp01(1 - Mathf.Abs(Ratio - .84f) / .30f); if (ten * (1 + q) < o.Cap * (1.32f - .7f * o.peel)) { peel += .30f; if (peel >= 1) { Lose(); return 2; } return 0; } o.Lose(); peel = 0; duo = false; ten = Mathf.Clamp(ten, Cap * .7f, Cap); return Jerk(to, err); }

    void Take(Item it, int i) { held = it; it.state = 1; float near = 9; int best = i; for (int j = Rope; j < N; j++) { float d = new Vector2(it.p.x * sg - p[j].x, it.p.z * sg - p[j].z).magnitude; if (d < near) { near = d; best = j; } } int n = 0; for (int j = Rope; j < N; j++) { on[j] = -1; float d = new Vector2(it.p.x * sg - p[j].x, it.p.z * sg - p[j].z).magnitude; if (d < Wide[it.kind] + .013f) { on[j] = 1; n++; } } if (n == 0) on[best] = 1; for (int j = Rope; j < N; j++) if (on[j] == 1) { stuck[j] = true; load[j] = 0; v[j] = Vector3.zero; } grab = 1; if (!been) { been = true; fresh = 1; } float side = Mathf.Max(0, near - Tall[it.kind] * .9f); it.v = Vector3.zero; if (it.p.y < .035f && it.state == 2) it.p.y = 0; off = F(it.p) - p[best]; off.y = 0; mid = best; cover = Mathf.Clamp01(1.15f - side / (Wide[it.kind] + .012f)) * Area[it.kind]; acc = 0; }
    int mid; float cover; public float Hold => cover * clean * .150f; public int Mid => mid;      // 붙어서 버티는 힘
    void Carry(Vector3 a, float dt)
    {
        var q = p[mid] + off - Vector3.up * (Tall[held.kind] + .003f); if (q.y < 0 && Over(q)) q.y = 0; q = F(q); held.v = (q - held.p) / dt; held.p = q; float need = Mass[held.kind] * (a + Vector3.up * Grav).magnitude; bool rests = Over(q) && q.y < .001f; acc = Mathf.Lerp(acc, rests ? need * .3f : need, .02f); if (acc > Hold) { var it = held; drops++; it.state = 2; it.v = F(v[mid]) * .6f; Free(); }
    }
    public float Load => acc;
    public void Let() { if (held != null) { held = null; for (int i = 0; i < N; i++) on[i] = -1; } }

    // 던지는 세기마다 어디에 떨어지는지 미리 굴려 봄. 덕배 손이 씀
    static float[] far; public static Vector3 Speed(float pow, float side) { float s = Mathf.Lerp(.9f, 4.4f, pow); var d = new Vector3(1, 0, side).normalized; return new Vector3(d.x * s, .30f, d.z * s); }
    public static readonly Vector3 Base = new Vector3(-.205f, .170f, 0);
    public static float Need(float dist)
    {
        if (far == null) { var g = new float[21]; for (int i = 0; i < 21; i++) { var r = new KkeunRule(); var h = Base + new Vector3(-.05f, .04f, 0); r.Hang(h); for (int t = 0; t < 400; t++) r.Step(h); h = Base + new Vector3(.03f, 0, 0); r.Step(h); r.Launch(Speed(i / 20f, 0)); float x = Base.x; for (int t = 0; t < 900; t++) { h = Vector3.Lerp(h, new Vector3(Base.x + .05f, .10f, 0), .02f); r.Step(h); if (r.stuck[Rope + 1] || r.stuck[Rope + 2]) { x = (r.p[Rope + 1].x + r.p[Rope + 2].x) / 2; break; } x = 9; } g[i] = x - Base.x; } far = g; }
        for (int i = 1; i < 21; i++) if (far[i] < 5 && far[i] >= dist && far[i - 1] < 5) return (i - 1 + Mathf.InverseLerp(far[i - 1], far[i], dist)) / 20f; return 1;
    }
    public static string Table() { Need(.1f); return string.Join(" ", System.Array.ConvertAll(far, x => x.ToString("0.00"))); }
}
