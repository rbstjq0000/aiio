using System.Collections.Generic;
using UnityEngine;

// 끈끈이 손. 젤리 손을 점 열여덟, 줄을 점 스물둘로 나눠서 무게, 늘어남, 끈적임을 진짜 단위로 굴림. 화면이랑 상관없음
// 자리는 던지는 사람 쪽에서 본 미터(x 앞, y 위). sg가 -1이면 건너편 사람. 0번 점이 쥔 끝, Rope번이 손목
public class KkeunRule
{
    public const int Rope = 22, Hand = 18, N = Rope + Hand, Kinds = 6; public const float DeskX = .215f, DeskZ = .31f, Dt = 1f / 3840, Grav = 9.81f, Long = .100f, Seg = Long / Rope, Size = 1.245f, Skin = .0030f;
    public class Item { public int kind, by = -1, state; public Vector3 p, v, f; public float yaw; }      // state: 0 책상, 1 붙음, 2 구르거나 떨어지는 중, 3 누가 가져감, 4 바닥으로 떨어짐, 5 채여서 날아가는 중(by 쪽으로)
    // 동전, 사탕, 쪽지, 반지, 주사위, 코 푼 휴지: 무게, 반지름, 높이, 붙는 넓이
    public static readonly float[] Mass = { .0062f, .0050f, .0014f, .0026f, .0040f, .0018f }, Wide = { .0150f, .0165f, .0180f, .0135f, .0110f, .0170f }, Tall = { .0024f, .0170f, .0036f, .0066f, .0160f, .0260f }, Area = { 1.2f, .85f, 1.15f, .75f, .90f, 1.1f };

    // 손 모양: 손목, 손바닥 일곱, 손가락 넷이 둘씩, 엄지 둘. 옆, 앞
    public static readonly Vector2[] Rest = Scale(new[] { 0, -.004f, -.0085f, .006f, 0, .006f, .0085f, .006f, -.0105f, .0175f, -.0038f, .019f, .0036f, .019f, .0105f, .018f, -.0124f, .0245f, -.0144f, .0300f, -.0048f, .0285f, -.0055f, .0370f, .0040f, .0290f, .0044f, .0380f, .0122f, .0260f, .0135f, .0325f, .0140f, .0120f, .0200f, .0178f });
    static Vector2[] Scale(float[] a) { var r = new Vector2[a.Length / 2]; for (int i = 0; i < r.Length; i++) r[i] = new Vector2(a[i * 2], a[i * 2 + 1]) * Size; return r; }
    // 이어진 점. 세기는 살 두께로 본 값(N/m)
    static readonly int[] A = { 0, 0, 0, 1, 2, 1, 2, 2, 3, 4, 5, 6, 1, 2, 3, 2, 4, 8, 5, 10, 6, 12, 7, 14, 3, 16, 7, /* 접히지 말라고 */ 1, 4, 2, 5, 2, 6, 3, 7, 2, 3, 0, 0 }, B = { 1, 2, 3, 2, 3, 4, 5, 6, 7, 5, 6, 7, 5, 4, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 16, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 5, 6 }; const int Real = 27;
    public const float EA = .120f, Palm = 110, Bend = 22, Firm = 8, Stiff = 7; const float Mh = .00026f, Mr = .000020f;

    public readonly Vector3[] p = new Vector3[N], v = new Vector3[N]; readonly Vector3[] f = new Vector3[N]; readonly float[] m = new float[N], load = new float[N], len = new float[39]; public readonly bool[] stuck = new bool[N]; readonly bool[] on = new bool[N];
    public readonly List<Item> items = new List<Item>(); public Item held; public float sg = 1, clean = 1, crisp, pull, ten, peel, hit; public int slaps, pops, drops, peels, wound; public bool flying, duo; float since; float seg = Seg, yank, boost, left, grab = 1, cover, age; Vector3 last, vel, goal, off; public Vector3 T = Vector3.right, Up = Vector3.up, Sd = Vector3.back;
    Vector3 F(Vector3 q) => new Vector3(q.x * sg, q.y, q.z * sg); static bool Over(Vector3 q) => Mathf.Abs(q.x) < DeskX && Mathf.Abs(q.z) < DeskZ; public Vector3 Center => (p[Rope + 2] + p[Rope + 5] + p[Rope + 6]) / 3;
    public bool Stuck { get { for (int i = Rope; i < N; i++) if (stuck[i]) return true; return false; } } public int Bonds { get { int n = 0; for (int i = Rope; i < N; i++) if (stuck[i]) n++; return n; } } public float Stretch { get { float l = 0; for (int i = 1; i <= Rope; i++) l += (p[i] - p[i - 1]).magnitude; return l / Long; } }

    public KkeunRule() { for (int i = 0; i < N; i++) m[i] = i >= Rope ? Mh : Mr; for (int i = 0; i < 39; i++) len[i] = (Rest[A[i]] - Rest[B[i]]).magnitude; }
    public void Hang(Vector3 g) { for (int i = 0; i <= Rope; i++) p[i] = g + Vector3.down * i * Seg * 1.12f; var w = p[Rope]; for (int i = 0; i < Hand; i++) p[Rope + i] = w + Vector3.down * (Rest[i].y - Rest[0].y) + Vector3.back * Rest[i].x; for (int i = 0; i < N; i++) { v[i] = Vector3.zero; stuck[i] = on[i] = false; load[i] = 0; } last = g; yank = ten = peel = boost = 0; peels = 0; Ready(); if (held != null) { held.state = 2; held = null; } }
    public void Ready() { flying = false; crisp = 0; wound = 0; seg = Seg; left = 0; }

    // 던지기. 어디에 떨어질지(자기 쪽에서 본 x, z). 딱 멈출수록 낮고 빠르게 깔려서 세게 붙음
    public void Launch(float x, float z) { flying = true; hit = 0; goal = new Vector3(x, 0, z); var c = Center; float vy = Mathf.Lerp(.62f, .22f, crisp), y = Mathf.Max(.02f, c.y); left = (vy + Mathf.Sqrt(vy * vy + 2 * Grav * y)) / Grav; vel = new Vector3((x - c.x) / left, vy, (z - c.z) / left); boost = .030f; left += .012f; for (int i = 1; i < N; i++) { stuck[i] = false; load[i] = 0; } }

    public void Step(Vector3 grip)
    {
        const float dt = Dt; var gv = (grip - last) / dt; last = grip; yank = Mathf.Lerp(yank, Mathf.Min(gv.magnitude, 3), .006f);
        // 살 속에서 힘이 먹혀서 두어 번 출렁이면 멎음
        bool calm = !flying && held == null && !Stuck; var slow = Vector3.ClampMagnitude(gv, 1.5f);
        for (int i = 0; i < N; i++) f[i] = Vector3.down * Grav * m[i] - v[i] * (i >= Rope ? .00016f : .000022f) - (calm ? (v[i] - slow) * (i >= Rope ? .0034f : .00018f) : Vector3.zero);
        // 줄. 고무처럼 처음 조금은 빡빡하고, 그다음부터 쭉 늘어나다가, 다섯 배쯤에서 다시 뻣뻣해짐
        for (int i = 1; i <= Rope; i++)
        {
            var d = p[i] - p[i - 1]; float l = d.magnitude; if (l < 1e-7f) continue; d /= l; float e = l / seg - 1, e2 = e * e, t = e > 0 ? EA * (1 + e - 1 / ((1 + e) * (1 + e)) + .006f * e2 * e2) : EA * .8f * e; t += Vector3.Dot(v[i] - v[i - 1], d) * .0050f; if (e > 0 && t < 0) t = 0; f[i] -= d * t; f[i - 1] += d * t; if (i == Rope) pull = Mathf.Max(0, t);
        }
        // 줄도 굵기가 있어서 실처럼 꺾이지 않음
        for (int i = 1; i < Rope; i++) { var q = ((p[i - 1] + p[i + 1]) * .5f - p[i]) * Stiff; f[i] += q; f[i - 1] -= q * .5f; f[i + 1] -= q * .5f; }
        // 살
        for (int i = 0; i < 39; i++) { int a = Rope + A[i], b = Rope + B[i]; var d = p[b] - p[a]; float l = d.magnitude; if (l < 1e-7f) continue; d /= l; float k = i < Real ? Palm : Bend, e = l / len[i] - 1, t = k * (l - len[i]) * (1 + .15f * e * e) + Vector3.Dot(v[b] - v[a], d) * (i < Real ? .030f : .020f); f[a] += d * t; f[b] -= d * t; }
        // 펴진 손 모양으로 돌아가려는 힘. 도톰해서 잘 안 접힘. 붙어 있을 땐 차례로 떨어지게 약하게
        Frame(); var ft = T; var fs = Sd; float ks = calm ? Firm : Stuck || held != null ? 3 : 5; if (calm) { var ref_ = Vector3.back - T * Vector3.Dot(Vector3.back, T); if (ref_.sqrMagnitude > .04f) { fs = Vector3.Lerp(Sd, ref_.normalized, .12f); fs = (fs - T * Vector3.Dot(fs, T)).normalized; } } if (flying && left > 0 && !Any()) { float w = Mathf.Clamp01(1 - left / .17f); var wt = new Vector3(goal.x - p[0].x, 0, goal.z - p[0].z).normalized; var ws = new Vector3(wt.z, 0, -wt.x); ft = Vector3.Lerp(T, wt, w).normalized; fs = Vector3.Lerp(Sd, ws, w); fs = (fs - ft * Vector3.Dot(fs, ft)).normalized; ks = 5 + 6 * w; } var c = Vector3.zero; var cv = Vector3.zero; for (int i = Rope; i < N; i++) { c += p[i]; cv += v[i]; } c /= Hand; cv /= Hand; var sum = Vector3.zero; for (int i = 0; i < Hand; i++) { var r = Rest[i] - Mid; var q = (c + ft * r.y + fs * r.x - p[Rope + i]) * ks - (v[Rope + i] - cv) * (calm ? .016f : .006f); f[Rope + i] += q; sum += q; } sum /= Hand; for (int i = Rope; i < N; i++) f[i] -= sum;
        // 손목 힘으로 밀어 주는 동안이랑, 날아가는 동안 겨눈 데로
        if (flying && left > 0) { left -= dt; if (boost > 0) { boost -= dt; float k = 1 - Mathf.Exp(-dt / .008f); for (int i = 1; i < N; i++) { float u = i >= Rope ? 1 + .10f * (Rest[i - Rope].y / Rest[13].y) : (float)i / Rope; v[i] += (vel * u - v[i]) * k; } } else if (left > .008f && !Any()) { var need = (goal - c) / left; var acc = new Vector3(need.x - cv.x, 0, need.z - cv.z) * (3 / left); var tug = p[Rope - 1] - p[Rope]; tug.y *= .6f; acc -= tug.normalized * (pull / (Mh * Hand)); acc = Vector3.ClampMagnitude(acc, 160); for (int i = Rope; i < N; i++) f[i] += acc * m[i]; } }
        // 붙은 물건. 손바닥에 매달림
        if (held != null) { int n = 0; var q = Vector3.zero; var qv = Vector3.zero; for (int i = Rope; i < N; i++) if (on[i]) { q += p[i]; qv += v[i]; n++; } if (n > 0) { q /= n; qv /= n; var want = q + T * off.x + Sd * off.z - Up * (Tall[held.kind] + Skin); var pull_ = (want - F(held.p)) * 55 + (qv - F(held.v)) * .16f; held.f += F(pull_); pull_ /= n; for (int i = Rope; i < N; i++) if (on[i]) f[i] -= pull_; } }

        since = Stuck || held != null ? since + dt : 0; float rate = (.75f + .85f * Mathf.Sqrt(yank)) * (1 + 5 * Mathf.Clamp01(1 - since / .09f));      // 빨리 떼려고 할수록 더 버팀
        for (int i = 1; i < N; i++)
        {
            bool h = i >= Rope; if (stuck[i])
            {
                var u = f[i]; float need = (h ? Tear * grab * clean * (held != null ? .72f : 1) : .0022f) * rate; load[i] = Mathf.Lerp(load[i], Mathf.Max(u.y, 0) + new Vector2(u.x, u.z).magnitude * .35f, .03f); if (load[i] > need) { stuck[i] = false; if (h) pops++; load[i] = -.02f; } else { v[i] = Vector3.zero; continue; }
            }
            if (load[i] < 0) load[i] = Mathf.Min(0, load[i] + dt * .5f); v[i] += f[i] / m[i] * dt; float sp = v[i].sqrMagnitude; if (sp > 400) v[i] *= 20 / Mathf.Sqrt(sp); p[i] += v[i] * dt; float th = h ? Skin : .0012f, floor = -.68f; if (Over(p[i]) && p[i].y > -.02f) floor = 0;
            // 물건 위에 얹힘
            if (floor == 0 && h) foreach (var it in items) if (it.state <= 1 || it.state == 2 && it.p.y < .035f) { var ip = F(it.p); float dx = ip.x - p[i].x, dz = ip.z - p[i].z, w = Wide[it.kind] + .004f; if (dx * dx + dz * dz > w * w || p[i].y > it.p.y + Tall[it.kind] + th || p[i].y < it.p.y - .004f) continue; if (it.p.y < .003f) floor = Tall[it.kind]; if (held == null && flying && v[i].y < 0) Take(it); if (held == it && age < .05f) on[i] = true; break; }
            if (p[i].y >= floor + th) continue; p[i].y = floor + th; float s = -v[i].y; if (floor > -.1f)
            {
                if (h && flying && s > .12f) { if (hit <= 0) slaps++; hit = Mathf.Max(hit, s); grab = Mathf.Clamp(hit / 1.3f + .3f * crisp, .55f, 1.25f); } if (floor == 0 && load[i] >= 0 && (!h || flying)) { stuck[i] = true; load[i] = 0; v[i] = Vector3.zero; } else { v[i].y = Mathf.Max(0, v[i].y); v[i].x *= .97f; v[i].z *= .97f; }
            }
            else { v[i].y = 0; v[i].x *= .98f; v[i].z *= .98f; }
        }
        p[0] = grip; v[0] = gv.sqrMagnitude < 100 ? gv : Vector3.zero; ten = Mathf.Lerp(ten, pull + Pull * yank * (held != null || Stuck ? 1 : 0), .006f);
        if (held != null) { if ((age += dt) >= .05f && cover < 0) { var ip = F(held.p) - Center; cover = Mathf.Clamp(1.30f - new Vector2(ip.x, ip.z).magnitude / .036f, .12f, 1) * Area[held.kind]; } float r = Ratio; peel = Mathf.Max(0, peel + (r > 1 ? 1.4f + (r - 1) * 14 : duo ? 0 : -.6f) * dt); int w = Mathf.Min(3, (int)(peel * 3)); if (w > peels) pops++; peels = w; if (peel >= 1) Drop(); }
    }
    static readonly Vector2 Mid = Mean(); static Vector2 Mean() { var a = Vector2.zero; foreach (var r in Rest) a += r; return a / Hand; }
    bool Any() { for (int i = Rope; i < N; i++) if (stuck[i]) return true; return held != null; }
    // 손이 지금 어디를 보나. T 손가락 쪽, Sd 엄지 쪽, Up 손등
    void Frame() { var t = p[Rope + 5] + p[Rope + 6] - p[Rope] - p[Rope + 2]; var s = p[Rope + 7] - p[Rope + 4] + p[Rope + 3] - p[Rope + 1]; t.Normalize(); s -= t * Vector3.Dot(s, t); if (s.sqrMagnitude < 1e-10f) s = Sd - t * Vector3.Dot(Sd, t); s.Normalize(); T = t; Sd = s; Up = Vector3.Cross(t, s); }

    // 팽팽함. ten은 살짝 늦게 따라가는 줄 힘(N), Cap은 물건을 붙들고 버티는 힘. 넘기면 떨어져 나감
    public static float Pull = .10f, Tear = .100f, CapA = .36f, CapB = .15f; public float Cap => CapA + CapB * Mathf.Clamp(Mathf.Max(cover, .3f) * clean + .20f * crisp, 0, 1.2f); public float Ratio => held != null ? ten / Cap : Stuck ? ten / .34f : 0; public float Cover => cover;
    void Take(Item it) { held = it; if (it.state == 2) { it.v = Vector3.zero; it.p.y = 0; } it.state = 1; age = 0; cover = -1; for (int i = Rope; i < N; i++) on[i] = false; var ip = F(it.p) - Center; off = new Vector3(Vector3.Dot(ip, T), 0, Vector3.Dot(ip, Sd)) * 0; peel = 0; peels = 0; }
    public void Free() { held = null; for (int i = Rope; i < N; i++) { on[i] = stuck[i] = false; load[i] = -.02f; } peel = 0; peels = 0; }
    void Drop() { drops++; if (!duo) held.state = 2; Free(); }      // 둘이 붙어 있었으면 남은 쪽이 쥠
    public void Lose() { if (held != null) { drops++; Free(); } }
    // 확 채기. 0 헛챔(늘어지기만), 1 물건이 날아옴, 2 뜯김
    // easy는 사람 손. 느슨할 때 채도 벌이 없고 너무 팽팽해도 안 놓침
    public int Jerk(Vector3 to, float err, bool easy = false) { if (held == null) return 0; float r = Ratio; if (easy) { if (r < .28f) return 3; r = Mathf.Clamp(r, .60f, 1.08f); } if (r < .55f) { peel += .40f; return 0; } if (r > 1.15f) { Drop(); return 2; } const float T = .31f; var it = held; to.z += err * Mathf.Abs(r - .84f) / .28f * .16f; it.state = 5; it.v = F((to - F(it.p)) / T) + Vector3.up * .5f * Grav * T; Free(); return 1; }
    // 줄다리기 중에 채기. 팽팽할 때 잘 채면 상대 손에서 뜯어 옴
    public int Snatch(KkeunRule o, Vector3 to, float err, bool easy = false) { if (held == null) return 0; if (easy && Ratio < .28f) return 3; float q = Mathf.Clamp01(1 - Mathf.Abs(Ratio - .84f) / (easy ? .55f : .30f)); if (ten * (1 + q) * (easy ? 1.15f : 1) < o.Cap * (1.32f - .7f * o.peel)) { if (easy) { o.peel += .30f + .25f * q; if (o.peel < 1) return 0; } peel += easy ? 0 : .30f; if (peel >= 1) { Lose(); return 2; } if (!easy) return 0; } o.Lose(); peel = 0; duo = false; ten = Mathf.Clamp(ten, Cap * .7f, Cap); return Jerk(to, err, easy); }
    // 줄을 손가락에 한 바퀴 감기
    public bool Wind() { if (wound >= 4) return false; wound++; seg = Seg * Mathf.Pow(.82f, wound); return true; }
    // 세게 치면 옆에 있던 것도 통 튐
    public int Jolt(Vector3 q, float h) { int n = 0; foreach (var it in items) if (it.state == 0) { var ip = F(it.p); var d = new Vector3(ip.x - q.x, 0, ip.z - q.z); float l = d.magnitude; if (l > .10f) continue; float u = (1 - l / .10f) * h; it.v = F(d) / Mathf.Max(l, .01f) * u * .14f + Vector3.up * u * .34f; it.state = 2; n++; } return n; }

    // 물건 혼자 움직이는 것. 두 사람 것을 다 굴린 다음 한 번. 붙은 건 양쪽 줄이 당기는 힘을 그대로 받음
    public static void Loose(List<Item> items)
    {
        const float dt = Dt; foreach (var it in items)
        {
            if (it.state == 5) { it.v.y -= Grav * dt; it.p += it.v * dt; if (it.p.y < -.30f) it.state = 4; }
            else if (it.state == 1 || it.state == 2)
            {
                float mm = Mass[it.kind]; it.v += (it.f / mm + Vector3.down * Grav) * dt; it.p += it.v * dt; if (Over(it.p) && it.p.y > -.03f) { if (it.p.y <= 0) { it.p.y = 0; if (it.v.y < -.3f && it.state == 2) { it.v.y *= -.25f; it.v.x *= .6f; it.v.z *= .6f; } else { it.v.y = Mathf.Max(0, it.v.y); var h = new Vector3(it.v.x, 0, it.v.z); float l = h.magnitude, cut = .32f * Mathf.Max(0, Grav - it.f.y / mm) * dt; h = l > cut ? h * (1 - cut / l) : Vector3.zero; it.v = new Vector3(h.x, it.v.y, h.z); if (it.state == 2 && l < .02f && it.v.y <= 0) { it.v = Vector3.zero; it.state = 0; } } } } else if (it.p.y < -.68f) { it.p.y = -.68f; if (it.state == 2) it.state = 4; }
            }
            it.f = Vector3.zero;
        }
    }
    public static readonly Vector3 Base = new Vector3(-.228f, .200f, 0);
}
