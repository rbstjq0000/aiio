using System;
using System.Collections.Generic;
using UnityEngine;

// 팽이 부품. 날 + 쇠 원판 + 촉. 튜닝은 여기 줄만 늘리면 됨. 단위는 미터, 킬로그램, 초
public class Kal { public string name; public float R, h, f, m, mu, kk, pw; public int n; }      // R 반지름, h 날 높이, n 날 수, f 앞면이 차지하는 몫(작을수록 가파르고 확 걸림), m 무게, mu 미끄럼, kk 때리고 나서 저도 밀리는 몫, pw 상대를 미는 몫
public class Soe { public string name; public float m, k; }                                     // k는 무게가 가운데서 얼마나 멀리 있나
public class Chok { public string name; public float r, mu, st, m, wr; }                         // r 바닥에 닿는 반지름, st 흔들려도 버티는 정도, wr 닳아서 힘 빠지는 몫

// 팽이 하나. 부품 번호 셋만 들고 있음
[Serializable] public class Paengi
{
    public static readonly Kal[] Rings = { new Kal { name = "세날", R = .0222f, h = .0030f, n = 3, f = .16f, m = .0045f, mu = .22f, kk = .586f, pw = .768f }, new Kal { name = "깃날", R = .0226f, h = .0022f, n = 4, f = .30f, m = .0042f, mu = .20f, kk = .657f, pw = 1.082f }, new Kal { name = "발톱날", R = .0222f, h = .0018f, n = 6, f = .34f, m = .0042f, mu = .18f, kk = .878f, pw = .795f }, new Kal { name = "방패날", R = .0236f, h = .0006f, n = 8, f = .50f, m = .0052f, mu = .12f, kk = 1.019f, pw = .614f } };
    public static readonly Soe[] Disks = { new Soe { name = "얇은 쇠", m = .0127f, k = .0175f }, new Soe { name = "넓은 쇠", m = .0145f, k = .0186f }, new Soe { name = "무거운 쇠", m = .0170f, k = .0160f }, new Soe { name = "구슬 쇠", m = .0205f, k = .0168f } };
    public static readonly Chok[] Tips = { new Chok { name = "고무촉", r = .0034f, mu = .36f, st = .90f, m = .0085f, wr = .275f }, new Chok { name = "납작촉", r = .0033f, mu = .22f, st = 1, m = .0085f, wr = .782f }, new Chok { name = "둥근촉", r = .0019f, mu = .20f, st = 1.05f, m = .0085f, wr = .935f }, new Chok { name = "구슬촉", r = .0016f, mu = .15f, st = 1.20f, m = .0095f, wr = 1.654f }, new Chok { name = "뾰족촉", r = .0010f, mu = .20f, st = .95f, m = .0085f, wr = .95f } };
    // 문방구에서 파는 넷
    public static readonly string[] Names = { "청룡", "주작", "백호", "현무" }, Say = { "공격형", "균형형", "지구력형", "방어형" }; public static readonly float[] Spot = { .070f, .080f, .045f, .016f };
    public static Paengi Of(int k) => new Paengi(k, k, new[] { 0, 1, 1, 3 }[k], new[] { 0, 1, 2, 3 }[k]);

    public int kind, ring, disk, tip; public Paengi(int kind, int ring, int disk, int tip) { this.kind = kind; this.ring = ring; this.disk = disk; this.tip = tip; }
    public Kal A => Rings[ring]; public Soe D => Disks[disk]; public Chok T => Tips[tip]; public float M => A.m + D.m + T.m; public float I => A.m * .0195f * .0195f + D.m * D.k * D.k + T.m * .0085f * .0085f; public string Name => Names[kind];
}

// 팽이 싸움 계산. 화면은 하나도 모름. 씨앗이랑 들어온 게 같으면 결과도 같음
// 실력은 쏘는 순간(세기, 곧기)이랑 필살기 때 맞추기뿐이고, 나머지는 오목한 판이랑 날 부딪힘이 정함
public class PaengRule
{
    public class S
    {
        public Paengi top; public Vector2 p, v; public float w, th, lean, pre, wait, pull; public bool live, gone, dead; internal Kal a; internal Soe d; internal Chok t; internal float m, I;      // w 도는 빠르기(라디안), th 도는 각도, lean 기운 각도, pre 기운 쪽이 도는 각도, pull 당긴 세기
        public int pil; public float arm = -1; internal float hitT = -9, hitP;      // 필살기. 0 안 씀, 1 벼르는 중, 2 맞음, 3 빗나가서 잠깐 못 씀
        public float K => Mathf.Clamp01(w / Max);
    }
    public enum Kind { Hit, Rim, Land, Miss }
    public struct Ev { public Kind kind; public int who; public Vector2 at, way; public float power, t; }

    // 블렌더 toys9.py의 판이랑 맞출 것
    public const float R = .150f, Deep = .031f, Lip = .013f, Step = 1 / 3000f, Max = 560, Die = 78, Wide = .34f, G = 9.8f; public const int Gates = 3;
    public static float Bite = .385f, Base = 19.520f, Out = .671f, Pull_ = 8.140f, Fade = .62f, Drag = .30f, Gy = .459f, Ok = .116f, El = .38f;
    public const float Win = .26f, Back = .09f;      // 필살기. 누르고 이 안에 부딪히면 맞음. 부딪힌 바로 뒤에 눌러도 됨
    public static float High(float r) => r < R ? Deep * r * r / (R * R) : Deep;
    public readonly S[] s = { new S(), new S() }; public readonly List<Ev> evs = new List<Ev>(); public float t, turn; public int loser = -1, hits; public bool rang; uint seed; float idle;
    public PaengRule(uint seed) { this.seed = seed == 0 ? 1 : seed; for (int i = 0; i < 8; i++) Rnd(); turn = Rnd() * Mathf.PI * 2; }
    public float Rnd() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed & 0xffffff) / 16777216f; }
    public bool Over => loser >= 0; public int Point => rang ? 2 : 1; public bool Both => s[0].live && s[1].live;

    // 세기 power 0~1, 삐뚤어진 정도 skew 0~1, 쏠린 쪽 way
    public void Shoot(int i, Paengi top, Vector2 at, float power, float skew, Vector2 way, float wait)
    {
        var q = s[i]; q.top = top; q.a = top.A; q.d = top.D; q.t = top.T; q.m = top.M; q.I = top.I; q.p = at; q.pull = power; q.w = Max * (.30f + .70f * power); q.v = way.normalized * (.08f + .35f * skew); q.lean = .03f + .30f * skew; q.wait = wait; q.th = Rnd() * 6.2832f; q.pre = Rnd() * 6.2832f; q.live = q.gone = q.dead = false; q.pil = 0; q.arm = -1; q.hitT = -9;
    }
    // 톱니 모양. 그 각도에서 반지름이랑 기울기
    public static void Prof(Kal a, float ph, out float r, out float sl) { float p = ph / 6.2831853f * a.n; p -= Mathf.Floor(p); float w = 6.2831853f / a.n; if (p < 1 - a.f) { r = a.R + a.h * p / (1 - a.f); sl = a.h / ((1 - a.f) * w); } else { r = a.R + a.h * (1 - p) / a.f; sl = -a.h / (a.f * w); } }
    public bool Open(float ang) { float q = (ang - turn) / 6.2831853f * Gates; q -= Mathf.Floor(q); q = Mathf.Min(q, 1 - q) * 6.2831853f / Gates; return q < Wide; }

    // ── 필살기 ── 한 번 쏠 때마다 한 번. 부딪히는 순간에 맞추면 도는 힘이 살아나고 상대를 확 밀어냄. 세게 당겼을수록 크게
    public bool Pil(int i) { var q = s[i]; if (q.pil != 0 || !q.live || Over) return false; q.pil = 1; q.arm = t + Win; if (t - q.hitT < Back && q.hitP > .08f && Both) { Land(i); var o = s[1 - i]; var d = o.p - q.p; if (d.sqrMagnitude > 1e-8f) o.v += d.normalized * .55f; } return true; }
    void Land(int i) { var q = s[i]; q.pil = 2; q.w = Mathf.Min(Max * 1.05f, q.w + Max * (.08f + .20f * q.pull)); q.lean *= .3f; evs.Add(new Ev { kind = Kind.Land, who = i, at = q.p, t = t, power = q.pull }); }
    // 덕배가 필살기 누를지. 붙으러 오는 걸 보고 누르는데, 못할수록 엉뚱한 때 누름
    readonly float[] think = new float[2]; public bool Mind(int i, float skill, float dt) { var q = s[i]; var o = s[1 - i]; if (q.pil != 0 || !Both || t < q.wait + .8f) return false; think[i] -= dt; if (think[i] > 0) return false; think[i] = .05f; var d = o.p - q.p; float g = d.magnitude - .046f, c = -Vector2.Dot(o.v - q.v, d.normalized), eta = c > .05f ? g / c : 9; if (eta < .16f && c > .16f) return Rnd() < .10f + .30f * skill; return Rnd() < .010f * (1 - skill); }

    public void Tick()
    {
        t += Step; idle += Step; const float DT = Step;
        for (int i = 0; i < 2; i++)
        {
            var q = s[i]; if (q.gone || q.dead || q.top == null || t < q.wait) continue; q.live = true; float r = Mathf.Max(q.p.magnitude, 1e-6f); var n = q.p / r; float k = q.K, v = q.v.magnitude, sl = 2 * Deep * r / (R * R), mg = q.t.mu * G;
            if (q.pil == 3 && t > q.arm) q.pil = 0; if (q.pil == 1 && t > q.arm) { q.pil = 3; q.arm = t + 1.1f; q.w *= .96f; evs.Add(new Ev { kind = Kind.Miss, who = i, at = q.p, t = t }); }
            var a = -n * (G * sl); var o = s[1 - i]; float lone = Mathf.Clamp01((idle - .22f) * 2.2f); if (o.live && lone > 0) { var d = o.p - q.p; a += d.normalized * (Pull_ * lone * Mathf.Sqrt(q.t.r / .0033f)); }      // 떨어져서 따로 돌기만 하면 심심해서 서로 끌려감
            // 촉 모서리가 바닥을 긁으며 옆으로 달림. 안팎으로 흔들려서 꽃잎처럼 돎
            float roll = q.w * q.t.r, edge = Mathf.Clamp01(sl * 3.1f + q.lean * 1.5f); if (roll > .01f) { float g = Mathf.Max(0, 1 - v / roll), f = mg * edge * g * (1 - .6f * lone), wv = 1.25f * Mathf.Sin(t * 5.6f + i * 2.4f + turn), cs = Mathf.Cos(wv) * f, sn = Mathf.Sin(wv) * f; a += new Vector2(-n.y * cs - n.x * sn, n.x * cs - n.y * sn); float lx = Mathf.Cos(q.pre), ly = Mathf.Sin(q.pre), e = mg * Mathf.Clamp(q.lean * 1.2f, 0, .6f) * g; a += new Vector2(-ly, lx) * e; }
            if (v > 1e-5f) a -= q.v / v * (mg * v / (roll + v + .02f) * Drag); q.v += a * DT; q.p += q.v * DT; q.th += q.w * DT;
            // 힘 빠짐: 촉이 비비는 것, 바람, 기울어서 끌리는 것
            float rr = q.a.R / .022f; q.w -= Fade * (q.t.mu * q.m * G * q.t.r * q.t.wr / q.I + 1.5e-5f * q.w * q.w * rr * rr + Base + Mathf.Max(0, q.lean - .42f) * 96) * DT;
            // 휘청임. 느려질수록 고개가 돌고 커짐
            float st = q.t.st * Mathf.Pow(q.I / 8e-6f, .35f), want = .022f + .75f * Mathf.Pow(Mathf.Clamp01(1 - q.w / (215 / st)), 2.1f); q.lean += (want - q.lean) * DT * (q.lean > want ? 1.1f + 2.4f * k : 1.6f); q.pre += (7 + 22 * (1 - k) * (1 - k)) * DT;
            if (q.w < Die) { q.dead = true; q.live = false; if (loser < 0) { loser = i; rang = false; } continue; }
            float m = q.p.magnitude, L = R - q.a.R * .45f; if (m > L)
            {
                var u = q.p / m; float vo = Vector2.Dot(q.v, u); bool open = Open(Mathf.Atan2(q.p.y, q.p.x));
                if (m < R + .004f && (open ? vo < Out * (1 - Ok + 2 * Ok * k) : vo < 1.45f)) { if (vo > 0) { q.p = u * L; q.v -= u * (vo * (open ? 1.15f : 1.42f)); q.w -= vo * 7; if (vo > .16f) evs.Add(new Ev { kind = Kind.Rim, who = i, at = u * R, way = new Vector2(u.y, -u.x), power = vo, t = t }); } }
                else if (m > R + .012f) { q.gone = true; q.live = false; if (loser < 0) { loser = i; rang = true; } }
            }
        }
        if (!Both) return; var x = s[0]; var y = s[1]; var dd = y.p - x.p; float D = dd.magnitude; if (D > .056f || D < 1e-6f) return; var N0 = dd / D; float an = Mathf.Atan2(N0.y, N0.x);
        Prof(x.a, an - x.th, out var ra, out var sa); Prof(y.a, an + Mathf.PI - y.th, out var rb, out var sb); float pen = ra + rb - D; if (pen <= 0) return;
        // 맞닿은 자리에서 주고받음. 날 앞면이 걸리면 도는 힘이 미는 힘으로 바뀜
        var tn = new Vector2(-N0.y, N0.x); float qq = -(sa / ra + sb / rb) / 2, ql = Mathf.Sqrt(1 + qq * qq), nt = qq / ql, tt = 1 / ql; var N = (N0 + tn * qq) / ql; var T = new Vector2(-N.y, N.x); var rel = x.v - y.v + tn * (x.w * ra + y.w * rb); float vn = Vector2.Dot(rel, N), vt = Vector2.Dot(rel, T), push = pen / (1 / x.m + 1 / y.m) * .5f; x.p -= N0 * (push / x.m); y.p += N0 * (push / y.m); if (vn <= 0) return;
        float im = 1 / x.m + 1 / y.m, Kn = im + ra * ra * nt * nt / x.I + rb * rb * nt * nt / y.I, Kt = im + ra * ra * tt * tt / x.I + rb * rb * tt * tt / y.I, jn = (1 + El) * vn / Kn * Bite, mu = (x.a.mu + y.a.mu) / 2, jt = Mathf.Clamp(vt / Kt, -mu * jn, mu * jn); var J = N * jn + T * jt; float p = J.magnitude / .03f;
        float gy = Mathf.Pow(Mathf.Clamp(x.w / y.w, .3f, 3.3f), Gy), fa = x.a.kk * y.a.pw / gy, fb = y.a.kk * x.a.pw * gy;      // 많이 도는 쪽이 덜 밀림
        if (p > .08f) { bool la = x.pil == 1, lb = y.pil == 1; if (la) Land(0); if (lb) Land(1); if (la && !lb) { fb *= 2.2f; fa *= .4f; } if (lb && !la) { fa *= 2.2f; fb *= .4f; } }
        x.v -= J * (fa / x.m); y.v += J * (fb / y.m); float jq = jn * nt + jt * tt; x.w -= jq * ra / x.I * fa; y.w -= jq * rb / y.I * fb; idle = 0; hits++;
        foreach (var q in s) { q.v = Vector2.ClampMagnitude(q.v, 1.9f); q.lean = Mathf.Min(.6f, q.lean + p * .10f / q.t.st * (.03f / q.m)); q.hitT = t; q.hitP = p; }
        evs.Add(new Ev { kind = Kind.Hit, at = x.p + N0 * ra, way = T * (vt < 0 ? -1 : 1), power = p, t = t });
    }
}
