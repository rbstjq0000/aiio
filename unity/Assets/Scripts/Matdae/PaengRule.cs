using System.Collections.Generic;
using UnityEngine;

// 팽이 하나. 윗날, 쇠 원판, 밑동을 갈아 끼움
[System.Serializable] public class Paengi
{
    public int ring, disk, tip; public Paengi(int ring, int disk, int tip) { this.ring = ring; this.disk = disk; this.tip = tip; }
    public static readonly string[] Rings = { "톱날", "방패날", "쌍날개" }, Disks = { "열각 쇠", "통쇠", "여섯모 쇠" }, Tips = { "납작촉", "뾰족촉", "둥근촉" };
    public static readonly string[] RingSay = { "세게 때리는데 저도 힘이 빠짐", "맞아도 잘 안 밀림", "비스듬히 올려 쳐서 밖으로 밀어냄" }, DiskSay = { "넓어서 오래 돎", "제일 무거워서 잘 안 밀림", "가벼워서 빠름" }, TipSay = { "빨빨거리면서 돌아다님", "한자리에서 오래 돎", "가운데로 천천히 돌아옴" };
    public float R => new[] { .0325f, .0300f, .0322f }[ring];
    public float Mass => 1 + new[] { .00f, .06f, .0f }[ring] + new[] { .02f, .20f, -.12f }[disk];
    public float Spin => new[] { 1.012f, 1, .996f }[disk];                                  // 무게가 바깥에 있을수록 오래 돎
    public float Hit => new[] { 1.34f, .74f, 1.10f }[ring] * new[] { 1, .95f, 1.08f }[disk];  // 상대를 미는 힘
    public float Hurt => new[] { 1.12f, .80f, .98f }[ring];                                   // 부딪힐 때 제 힘이 빠지는 정도
    public float Drive => new[] { .52f, .20f, .56f }[tip]; public float Drag => new[] { 1.05f, 1.75f, 1.45f }[tip]; public float Loss => new[] { .0270f, .0300f, .0285f }[tip];
    public string Name => Rings[ring] + " · " + Disks[disk] + " · " + Tips[tip];
}

// 팽이 싸움 계산. 화면은 하나도 모름. 들어오는 건 (어떤 팽이, 어디에, 얼마나 세게, 몇 초 늦게)뿐이고 씨앗이 같으면 결과도 같음
// 오목한 판을 타고 내려오는 힘, 촉이 바닥을 긁으며 옆으로 가는 힘, 부딪힘, 힘 빠짐을 1/480초마다 셈
public class PaengRule
{
    public class S { public Paengi top; public Vector2 p, v; public float w, lean, wait, angle, turn; public bool live, gone, dead; }        // w는 도는 힘(1이 꽉), lean은 기운 각도, turn은 기운 쪽이 도는 각도
    public struct Bump { public Vector2 at, way; public float power, t; public bool rim; }
    // 블렌더 toys.py의 PR, PD, LIP이랑 맞출 것
    public const float R = .185f, Deep = .034f, Lip = .017f, Step = 1 / 480f, Count = 3; const float G = 9.8f;
    public static float High(float r) => r < R ? Deep * (r / R) * (r / R) + .003f : Deep + .003f;
    // 턱이 트인 데 셋. 1이면 막힘
    public static float Gate(float deg) { float q = Mathf.Repeat(deg / 360 * 3 + .25f, 1), d = Mathf.Abs(q - .5f); return Mathf.SmoothStep(0, 1, (d - .13f) / .07f); }

    public readonly S[] s = { new S(), new S() }; public readonly List<Bump> bumps = new List<Bump>(); public float t; public int loser = -1; public bool rang; public int hits; uint seed; float cool, idle;      // idle은 안 부딪히고 지난 시간
    public PaengRule(uint seed) { this.seed = seed == 0 ? 1 : seed; }
    float Rnd() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed & 0xffffff) / 16777216f; }
    float Rnd(float a, float b) => a + (b - a) * Rnd();

    public void Shoot(int i, Paengi top, Vector2 at, float power, float wait, Vector2 way) { var q = s[i]; q.top = top; q.p = at; q.w = (.66f + .34f * Mathf.Clamp01(power)) * top.Spin; q.v = way * (.10f + .25f * power); q.wait = wait; q.live = q.gone = q.dead = false; q.lean = 7 - 5 * power; q.angle = Rnd() * 360; q.turn = Rnd() * 360; }
    public bool Over => loser >= 0;
    public int Point => rang ? 2 : 1;      // 밖으로 내보내면 2점, 먼저 멈추면 1점

    // 판을 툭 침. 둘 다 같은 쪽으로 밀림
    public void Nudge(Vector2 way) { foreach (var q in s) if (q.live) q.v += way * Rnd(.8f, 1.2f); }

    public void Tick()
    {
        t += Step; cool -= Step; idle += Step; for (int i = 0; i < 2; i++)
        {
            var q = s[i]; if (q.gone || q.dead || q.top == null) continue; if (!q.live) { if (t < q.wait) continue; q.live = true; }
            float r = q.p.magnitude; var n = r > 1e-5f ? q.p / r : Vector2.right; var side = new Vector2(-n.y, n.x);   // 오른쪽으로 도는 팽이가 비탈에서 도는 쪽
            float sp = Mathf.Clamp01(q.w); var a = -n * (G * 2 * Deep / (R * R) * r) + side * q.top.Drive * sp * Mathf.Clamp01(r / .05f) * (.75f + .35f * Mathf.Sin(t * 2.3f + i * 2)) - q.v * q.top.Drag;
            if (q.top.tip == 0) a += q.v.normalized * .30f * sp; if (q.top.tip == 2) a -= n * 1.1f * Mathf.Clamp01(r / .04f);
            // 서로 피해 돌기만 하면 심심함. 한참 안 부딪히면 슬슬 끌려감
            var o = s[1 - i]; if (idle > 1.3f && o.live) a += (o.p - q.p).normalized * Mathf.Min(2.4f, (idle - 1.3f) * 1.3f);
            q.v += a * Step; q.p += q.v * Step; q.w -= (q.top.Loss + .010f * q.v.magnitude * q.top.Drag) / Mathf.Pow(q.top.Spin, 1.4f) * Step;
            // 힘이 빠지면 고개를 까딱까딱하다가 쓰러짐
            float want = 1.2f + 26 * Mathf.Pow(Mathf.Clamp01(1 - q.w / .36f), 2.2f); q.lean = Mathf.Lerp(q.lean, want, Step * 2.2f); q.turn += (150 + 420 * (1 - sp)) * Step; q.angle += (900 + 3300 * sp) * Step;
            if (q.w <= .085f) { q.dead = true; q.live = false; if (loser < 0) { loser = i; rang = false; } continue; }
            // 가장자리
            r = q.p.magnitude; float edge = R - q.top.R * .55f; if (r > edge)
            {
                n = q.p / r; float vr = Vector2.Dot(q.v, n), g = Gate(Mathf.Atan2(q.p.y, q.p.x) * Mathf.Rad2Deg), wall = Lip * g; if (vr > 0 && g > .25f && vr * vr < 2 * G * (wall + .012f)) { q.v -= n * vr * 1.55f; q.v += side * .10f * sp; q.p = n * edge; q.w -= .006f + .02f * vr; bumps.Add(new Bump { at = q.p, way = -n, power = Mathf.Min(1, vr), t = t, rim = true }); }
                else if (r > R + .010f) { q.gone = true; q.live = false; if (loser < 0) { loser = i; rang = true; } }
            }
        }
        var x = s[0]; var y = s[1]; if (!x.live || !y.live) return; var d = y.p - x.p; float gap = d.magnitude, min = x.top.R + y.top.R - .006f; if (gap >= min || gap < 1e-5f) return;
        var m = d / gap; float push = (min - gap) / 2; x.p -= m * push; y.p += m * push; float ma = x.top.Mass, mb = y.top.Mass, rel = Vector2.Dot(x.v - y.v, m); if (rel <= 0 && cool > 0) return;
        // 부딪힘. 몸이 튕기는 것에 날이 때리는 힘을 더함. 톱날은 걸릴 때랑 안 걸릴 때 차이가 큼
        float Bite(S q) => q.top.Hit * (q.top.ring == 0 ? Rnd(.35f, 1.65f) : q.top.ring == 2 ? Rnd(.55f, 1.45f) : Rnd(.85f, 1.15f)) * (.35f + .65f * Mathf.Clamp01(q.w)); float Snag(S q) => Rnd() < (q.top.ring == 0 ? .16f : q.top.ring == 2 ? .15f : .06f) * (.4f + q.w) ? 2.7f : 1;      // 날이 제대로 걸리면 확 튕겨 나감
        float ba = Bite(x) * Snag(x), bb = Bite(y) * Snag(y), hit = .10f + Mathf.Max(0, rel) * .55f;
        float j = Mathf.Max(0, rel) * 1.62f / (1 / ma + 1 / mb); x.v -= m * (j / ma + bb * hit * .62f / ma); y.v += m * (j / mb + ba * hit * .62f / mb); var tan = new Vector2(-m.y, m.x) * (.16f * hit * (ba + bb)); x.v += tan / ma; y.v -= tan / mb;
        x.v = Vector2.ClampMagnitude(x.v, 2.3f); y.v = Vector2.ClampMagnitude(y.v, 2.3f); x.w -= hit * .105f * (bb * .62f + .38f) * x.top.Hurt * Rnd(.15f, 1.85f); y.w -= hit * .105f * (ba * .62f + .38f) * y.top.Hurt * Rnd(.15f, 1.85f); float p = Mathf.Clamp01(hit * (ba + bb) * .85f); x.lean += 9 * p; y.lean += 9 * p; cool = .035f; idle = 0; hits++;
        bumps.Add(new Bump { at = (x.p + y.p) / 2, way = new Vector2(-m.y, m.x), power = p, t = t });
    }
}
