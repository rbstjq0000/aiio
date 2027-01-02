using System.Collections.Generic;
using UnityEngine;

// 딱지 한 장. 무슨 종이로 접었고, 속에 몇 장 끼웠고, 얼마나 밟았고, 물을 먹였는지
[System.Serializable] public class Card
{
    public int paper, stuff, flat, hue; public bool wet;      // hue는 고무 딱지 색. 고무는 paper 6부터
    public Card(int paper, int stuff = 0, int flat = 0, bool wet = false) { this.paper = paper; this.stuff = stuff; this.flat = flat; this.wet = wet; }
    public Card Copy() => new Card(paper, stuff, flat, wet) { hue = hue };
    public bool King => paper == 5 || paper == 11; public bool Rubber => paper > 5; public float Size => Rubber ? Half / .064f : 1;
    public float Half => Rule.Halves[paper]; public float Fat => (1 + .34f * stuff) * (1 - .11f * Mathf.Min(flat, 3)); public float Thick => Rule.Thicks[paper] * Fat;
    public float Heavy => Rule.Heavies[paper] * (1 + .26f * stuff) * (wet ? 1.45f : 1);
    // 칠 때 무게. 왕딱지는 너무 커서 휘두르기 둔함
    public float Swing => King ? Mathf.Min(Heavy, .95f) : Heavy;
    // 들뜨는 정도. 두꺼우면 바람이 잘 들어가고, 밟아 두면 바닥에 붙음. 너무 밟으면 찢어져서 도로 벌어짐
    public float Loose => Rule.Looses[paper] * (1 + .28f * stuff) * (flat > 3 ? 1.25f : 1 - .13f * flat);
    public string Name => Rule.Names[paper];
}

// 딱지치기 규칙이랑 판정. 화면, 소리, 카메라는 하나도 모름.
// 들어오는 건 (어떤 딱지, 어디를, 몇 초 모아서) 세 가지뿐이고, 같은 씨앗에 같은 입력이면 결과가 늘 같음. 그래서 사람, 컴퓨터, 나중에 온라인 상대가 다 같은 길로 들어옴
public class Rule
{
    public class Track { public readonly List<Vector3> p = new List<Vector3>(); public readonly List<Quaternion> r = new List<Quaternion>(); public float Sec => (p.Count - 1) * Tick; }
    public class Hit { public bool flip; public int card, target; public float power, fit, q, peak, flipAt; public Track a, b; public Vector2 aim, stop; public bool far, face; public float yaw; }   // a 맞은 딱지, b 친 딱지. stop, face, yaw는 친 딱지가 멈춘 모양, far는 놀 자리를 벗어남. peak는 제일 많이 선 각도

    public const float Tick = 1 / 120f, Reach = .24f;
    // 달력, 우유갑, 시험지, 과자 상자, 숙제장, 장판. 블렌더 ddakji.py의 KIND랑 크기를 맞출 것
    public static readonly string[] Names = { "달력", "우유갑", "시험지", "과자 상자", "숙제장", "장판 왕딱지", "아기 공룡", "문어", "깡통 로봇", "꼬마 유령", "개구리", "대왕 괴물" };
    public static readonly float[] Halves = { .066f, .058f, .062f, .065f, .067f, .088f, .031f, .031f, .032f, .031f, .028f, .046f }, Thicks = { .0076f, .0090f, .0056f, .0100f, .0084f, .0160f, .0110f, .0115f, .0100f, .0100f, .0110f, .0140f }, Heavies = { 1, .85f, .72f, 1.30f, 1.12f, 2.2f, 1, .95f, 1.20f, .80f, .90f, 2.1f }, Looses = { .92f, .78f, .72f, 1.08f, 1, .74f, .95f, 1.06f, .80f, 1, .88f, .74f };

    public readonly List<Card> all = new List<Card>(); public readonly List<int>[] hand = { new List<int>(), new List<int>() }; public int turn, ground = -1, owner; public Vector2 at; public float yaw, gap, lift; public bool face = true;   // 바닥에 깔린 것. lift는 들뜬 변(0~3)
    public Vector2 mid;   // 둘이 마주 선 가운데. 딱지가 자리를 옮기면 따라감
    // 놀 수 있는 자리. 이 밖은 대야, 가방, 딱지 더미 쪽이라 딱지가 서면 이상함
    static readonly Vector2 Heart = new Vector2(.07f, .02f); public static float Wild = .03f;   // Wild는 일부러 멀리 튀게 해 보는 비율
    public static bool Room(Vector2 p, float k = 1) { float x = (p.x - Heart.x) / (.28f * k), z = (p.y - Heart.y) / (.21f * k); return x * x + z * z < 1; }
    uint seed;

    public Rule(uint seed, IEnumerable<Card> a, IEnumerable<Card> b) { this.seed = seed == 0 ? 1 : seed; foreach (var c in a) { hand[0].Add(all.Count); all.Add(c); } foreach (var c in b) { hand[1].Add(all.Count); all.Add(c); } }
    Rule(uint s) { seed = s; }
    // 사람끼리 할 때 들어온 쪽이 쓰는 것. 셈은 방장 쪽 자리 그대로 안에서 하고(bon) 밖에는 반 바퀴 돌려서 보여 줌. 돌려서 셈하면 끝자리가 달라져 둘이 어긋남. a는 방장 것
    Rule bon; public static Rule Dollin(uint seed, IEnumerable<Card> a, IEnumerable<Card> b, int turn) { var n = new Rule(seed, a, b) { turn = turn }; var r = new Rule(1u) { bon = n }; r.all.AddRange(n.all); r.hand[0] = n.hand[1]; r.hand[1] = n.hand[0]; r.Bada(); return r; }
    void Bada() { turn = 1 - bon.turn; ground = bon.ground; owner = 1 - bon.owner; at = -bon.at; mid = -bon.mid; yaw = bon.yaw + 180; gap = bon.gap; lift = bon.lift; face = bon.face; stomps = bon.stomps; hits = bon.hits; }
    static void Dol(Track t) { if (t == null) return; var h = Quaternion.Euler(0, 180, 0); for (int i = 0; i < t.p.Count; i++) { t.p[i] = new Vector3(-t.p[i].x, t.p[i].y, -t.p[i].z); t.r[i] = h * t.r[i]; } }
    // 둘이 같은 판을 보고 있나 견주는 수
    public int Hap { get { var r = bon ?? this; return r.hits * 131 + r.ground * 17 + r.turn * 7 + r.stomps * 3 + Mathf.RoundToInt((r.at.x + r.at.y * 3) * 2000) + r.hand[0].Count * 5077 + r.hand[1].Count * 9001; } }
    public Rule Copy() { var r = new Rule(seed) { turn = turn, ground = ground, owner = owner, at = at, mid = mid, yaw = yaw, gap = gap, lift = lift, face = face, stomps = stomps, hits = hits }; r.all.AddRange(all); for (int i = 0; i < 2; i++) r.hand[i].AddRange(hand[i]); return r; }

    float Rnd() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed & 0xffffff) / 16777216f; }
    float Rnd(float a, float b) => a + (b - a) * Rnd();

    public int Winner => hand[1].Count == 0 ? 0 : hand[0].Count == 0 ? 1 : -1;
    static Vector2 Dir(float deg) => new Vector2(Mathf.Sin(deg * Mathf.Deg2Rad), Mathf.Cos(deg * Mathf.Deg2Rad));
    public Vector2 Lift => Dir(yaw + lift * 90);
    public Vector2 Best => at + Lift * (all[ground].Half * 2.04f);      // 친 딱지가 들린 변에 딱 붙는 자리

    // 모은 시간이 세기가 됨. 다 모인 순간에 놓으면 조금 더 세고, 너무 끌면 팔에 힘이 빠짐
    public const float Full = .85f, Late = 1.12f;
    public static float Power(float sec) => sec < Full ? Mathf.Pow(sec / Full, .9f) : sec < Late ? 1.06f : Mathf.Max(.55f, 1 - (sec - Late) * .5f);
    public static float Hold(float pw) => pw >= .92f ? Full + .03f : Full * Mathf.Pow(Mathf.Max(.02f, pw / .92f), 1 / .9f);      // 내 눈 시점에서 민 세기(0~1)를 모은 시간으로
    public static bool Sweet(float sec) => sec >= Full && sec < Late;

    // 들뜬 모서리 바로 바깥 바닥이 제일 좋음. 딱지 위를 치면 눌러 버려서 반 토막
    public float Fit(Vector2 aim)
    {
        if (ground < 0) return 0; float d = (aim - Best).magnitude, s = .045f * Mathf.Pow(all[ground].Size, .4f), f = Mathf.Exp(-(d / s) * (d / s)); var v = aim - at; float x = Mathf.Abs(Vector2.Dot(v, Dir(yaw))), y = Mathf.Abs(Vector2.Dot(v, Dir(yaw + 90))), h = all[ground].Half;
        return x < h && y < h ? f * .60f : f;
    }

    public void Lay(int who, int card) { if (bon != null) { bon.Lay(1 - who, card); Bada(); return; } stomps = 0; ground = card; owner = who; at = mid * .5f + new Vector2(Rnd(-.035f, .035f), Rnd(-.030f, .030f)); mid = at; yaw = Rnd(-28, 28); face = true; gap = Mathf.Min(1.3f, Rnd(.50f, 1) * all[card].Loose); lift = (int)(Rnd() * 3.999f); }

    // 깔린 내 딱지 밟기. 한 번 깔린 동안 몇 번째인지 돌려줌. 세 번째는 반칙이라 상대가 도로 벌려 놓음
    public int Stomp()
    {
        if (bon != null) { int n = bon.Stomp(); Bada(); return n; } stomps++; var c = all[ground]; if (stomps < Foul) { c.flat++; gap = c.flat > 3 ? Mathf.Max(gap, 1) : gap * .62f; } else gap = 1.15f; return stomps;
    }
    // 물 묻히다 걸림. 말려서 돌려주고, 치지도 못하고 그 자리에 벌어진 채로 깖
    public void Caught(int card) { int me = turn; all[card].wet = false; Lay(me, card); gap = 1.15f; turn = 1 - me; }
    public const int Foul = 3; public int stomps;

    // 뺏고 뺏기느라 안 끝나는 판. 이만큼 치고 나면 다음에 넘기는 사람이 다 가짐
    public const int LastAt = 12; public int hits; public bool Last => hits >= LastAt;

    // 맞은 딱지가 어떻게 될지만. 판은 안 바뀜
    public Hit Guess(int card, Vector2 aim, float sec) { var r = Copy(); return r.Struck(card, aim, sec); }

    Hit Struck(int card, Vector2 aim, float sec)
    {
        var h = new Hit { card = card, target = ground, aim = aim, power = Power(sec), fit = Fit(aim) }; float wf = Mathf.Clamp(Mathf.Pow(all[card].Swing / all[ground].Heavy, .28f), .62f, 1.22f);
        h.q = 1.22f * Mathf.Pow(h.power, .40f) * (.10f + .90f * h.fit) * wf * Mathf.LerpUnclamped(.78f, 1.14f, gap) + Rnd(-.03f, .03f);      /* 자리가 먼저, 힘은 그다음. 전에는 딱 맞는 자리라도 있는 힘껏 안 치면 꿈쩍도 안 했음 */ h.a = Blow(ground, h); return h;
    }

    public Hit Play(int card, Vector2 aim, float sec)
    {
        if (bon != null) { var g = bon.Play(card, -aim, sec); g.aim = aim; g.stop = -g.stop; g.yaw += 180; Dol(g.a); Dol(g.b); Bada(); return g; } var h = Struck(card, aim, sec); int me = turn; bool all_ = Last; hits++; Quaternion end = Quaternion.identity;
        // 친 딱지는 옆으로 튐. 맞은 딱지랑 겹치거나 친 사람 발밑이거나 놀 자리 밖이면 다시. 네 번 안 되면 설 만한 데를 골라 그쪽으로 튀게 하고, 끝까지 안 되면 제일 덜 어긋난 걸로 함
        var o = h.a.p[h.a.p.Count - 1]; var hit = new Vector2(o.x, o.z); float gapTo = (all[card].Half + all[ground].Half) * 1.12f, least = 1e9f;
        float Bad(Vector2 q) => (h.flip ? 0 : Mathf.Max(0, gapTo - (q - hit).magnitude)) + Mathf.Max(0, (q.x - mid.x) * (me == 0 ? -1 : 1) - .24f) + (Room(q) ? 0 : .05f + (q - Heart).magnitude);
        for (int k = 0; k < 16 && least > 0; k++)
        {
            var side = (aim - at).sqrMagnitude < 1e-5f ? Lift : (aim - at).normalized; var v = side * Rnd(.16f, .46f) + new Vector2(Rnd(-.16f, .16f), Rnd(-.16f, .16f)); float hop = .55f + .75f * Mathf.Min(1, h.power), spin = 1; bool wild = k < 4 && !h.flip && Rnd() < Wild; if (wild) v *= 2; float z = Mathf.Sqrt(all[card].Size); hop *= z;      // 가끔은 진짜로 멀리 튐. 주워다 가운데 다시 놓음
            if (k >= 4) { var goal = Heart; for (int n = 0; n < 24; n++) { goal = Heart + new Vector2(Rnd(-.28f, .28f), Rnd(-.21f, .21f)); if (Bad(goal) <= 0) break; } v = (goal - aim) * 2.3f; spin = .5f; }
            var b = Sim(all[card], new Vector3(aim.x, all[card].Thick / 2 + .004f, aim.y), Quaternion.Euler(0, Rnd(-40, 40), 0), new Vector3(v.x, hop, v.y), new Vector3(Rnd(-5, 5), Rnd(-6, 6), Rnd(-5, 5)) * (spin / z), out _); var e = b.p[b.p.Count - 1]; var q = new Vector2(e.x, e.z); float bad = Bad(q);
            wild = wild && !Room(q, 1.25f) && Room(q, 1.8f);
            if (bad < least || wild) { least = wild ? 0 : bad; h.b = b; h.stop = q; end = b.r[b.r.Count - 1]; } if (wild) break;
        }
        h.far = !h.flip && !Room(h.stop, 1.05f); h.face = (end * Vector3.up).y >= 0; var f = end * Vector3.forward; h.yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        if (h.flip) { hand[1 - me].Remove(ground); hand[me].Add(ground); ground = -1; if (all_) { hand[me].AddRange(hand[1 - me]); hand[1 - me].Clear(); } }
        else { stomps = 0; ground = card; owner = me; turn = 1 - me; face = h.face; if (h.far) { at = mid * .4f + new Vector2(Rnd(-.04f, .04f), Rnd(-.04f, .04f)); yaw = Rnd(-28, 28); } else { at = h.stop; yaw = h.yaw; } mid = at; gap = Mathf.Min(1.3f, Rnd(.40f, 1) * all[card].Loose); lift = (int)(Rnd() * 3.999f); }
        return h;
    }

    // 바람이 들뜬 쪽 밑으로 들어가서 반대쪽 변을 축으로 일어남
    Track Blow(int card, Hit h)
    {
        var l = Lift; var g = new Vector3(l.x, 0, l.y); float q = Mathf.Max(0, h.q); q = q < 1 ? q * .71f : .71f + Mathf.Min(.18f, (q - 1) * .30f); float k = Mathf.Clamp01(q * 2.4f), tilt = Tilt(gap); var ax = Vector3.Cross(g, Vector3.up); var r = Quaternion.AngleAxis(tilt, ax) * Quaternion.Euler(0, yaw, 0) * (face ? Quaternion.identity : Quaternion.Euler(0, 0, 180));
        float z = Mathf.Sqrt(all[card].Size); var side = h.aim - at; float off = side.x * l.y - side.y * l.x;   // 옆으로 비껴 치면 비스듬히 돎
        var t = Sim(all[card], new Vector3(at.x, Lie(all[card], gap), at.y), r, (Vector3.up * (.18f + 1.42f * q) * k - g * (.08f + .16f * q)) * z, (ax * (1 + 8.3f * q) * k + Vector3.up * off * 26) / z, out h.peak); h.flip = Vector3.Dot(t.r[t.r.Count - 1] * Vector3.up, Vector3.up) > 0 != face;
        for (int i = 0; i < t.r.Count; i++) if (((t.r[i] * Vector3.up).y >= 0) != face) { h.flipAt = i * Tick; break; }
        return t;
    }

    public static float Tilt(float gap) => gap * 8.5f;
    public static float Lie(Card c, float gap) => c.Thick * .52f + c.Half * Mathf.Sin(Tilt(gap) * Mathf.Deg2Rad);

    // 납작한 상자가 바닥에서 튀고 구르는 계산. 유니티 물리를 안 써서 어디서 돌려도 같음
    static Track Sim(Card card, Vector3 p, Quaternion r, Vector3 v, Vector3 w, out float peak)
    {
        const float dt = 1 / 960f, G = 7.6f; float a = card.Half, t = card.Thick / 2, spring = card.Rubber ? .46f : .20f, iX = 3 / (a * a + t * t), iY = 3 / (2 * a * a); var up0 = r * Vector3.up; var tr = new Track(); tr.p.Add(p); tr.r.Add(r); peak = 0; float still = 0, fall = 0; var ii = new Vector3(iX, iY, iX);
        Vector3 Inv(Vector3 m) { var l = Quaternion.Inverse(r) * m; return r * Vector3.Scale(l, ii); }
        for (int n = 1; n < 960 * 3; n++)
        {
            v.y -= G * dt; w *= 1 - .5f * dt; int touch = 0;
            for (int it = 0; it < 5; it++)
                for (int c = 0; c < 8; c++)
                {
                    var o = r * new Vector3((c & 1) == 0 ? a : -a, (c & 2) == 0 ? t : -t, (c & 4) == 0 ? a : -a); float y = p.y + o.y; if (y > 0) continue; touch++;
                    var u = v + Vector3.Cross(w, o); float bounce = it == 0 && u.y < -.35f ? -spring * u.y : 0, want = bounce + Mathf.Min(.25f, -y * 18) - u.y; if (want <= 0) continue;
                    float kn = 1 + Vector3.Dot(Vector3.Cross(Inv(Vector3.Cross(o, Vector3.up)), o), Vector3.up), jn = want / kn; var j = Vector3.up * jn; var s = new Vector3(u.x, 0, u.z); float sm = s.magnitude;
                    if (sm > 1e-4f) { var d = s / sm; float kt = 1 + Vector3.Dot(Vector3.Cross(Inv(Vector3.Cross(o, d)), o), d); j -= d * Mathf.Min(sm / kt, .55f * jn); }
                    v += j; w += Inv(Vector3.Cross(o, j));
                }
            // 모서리로 서서 버티는 건 .7초까지만. 그 뒤엔 기운 쪽으로 밀어서 쓰러뜨림
            if (n > 670 && p.y < a * 1.6f) { var up = r * Vector3.up; if (Mathf.Abs(up.y) < .5f) { if (fall == 0) fall = up.y >= 0 ? 1 : -1; w += Vector3.Cross(up, Vector3.up * fall) * 110 * dt; } }
            p += v * dt; float wm = w.magnitude; if (wm > 1e-5f) r = Quaternion.AngleAxis(wm * dt * Mathf.Rad2Deg, w / wm) * r; r.Normalize(); peak = Mathf.Max(peak, Vector3.Angle(up0, r * Vector3.up));
            if (n % 8 == 0) { tr.p.Add(p); tr.r.Add(r); }
            still = touch > 0 && v.sqrMagnitude < .0025f && w.sqrMagnitude < .20f ? still + dt : 0; if (still > .05f && Mathf.Abs((r * Vector3.up).y) > .96f) break;
        }
        return tr;
    }
}

// 한 자리에 앉은 사람. 화면은 이 값만 보고 그림. 마우스든 컴퓨터든 나중에 멀리 있는 사람이든 여기에 채우기만 하면 됨
public abstract class Seat
{
    public Vector2 aim; public float hold; public bool fire; public int card = -1;
    public virtual void Begin(Rule r, int me) { hold = 0; fire = false; if (!r.hand[me].Contains(card)) card = r.hand[me][0]; aim = r.at + new Vector2(me == 0 ? -.10f : .10f, -.10f); }
    public abstract void Tick(Rule r, int me, float dt);
}

public class Human : Seat
{ public static System.Func<Vector2, Vector2, Vector2> slide;
    // 겨누기랑 딱지 바꾸기만. 치는 건 Ddak이 마우스 미는 걸 보고 hold랑 fire에 채움. 내 눈으로 보니까 마우스 위가 덕배 쪽(x)
    public override void Tick(Rule r, int me, float dt) { var m = Pad.Aim(dt); aim = r.at + Vector2.ClampMagnitude(aim + (slide != null ? slide(aim, m) : new Vector2(m.y, -m.x)) - r.at, Rule.Reach); int w = Pad.Wheel; if (w != 0 && r.hand[me].Count > 1) { int i = r.hand[me].IndexOf(card); card = r.hand[me][(i + w + r.hand[me].Count) % r.hand[me].Count]; } }
}

// 컴퓨터 상대. sure가 클수록 잘 겨누고 잘 맞춰 놓음. show면 일부러 아슬아슬하게 안 넘어가는 한 방을 골라 침(처음에 어떻게 치는지 보여 줄 때)
public class Bot : Seat
{
    public float sure = .5f; public bool show; Vector2 from, goal; float t, think, until;
    public System.Random dice; float R() => dice != null ? (float)dice.NextDouble() : Random.value; float R(float a, float b) => a + (b - a) * R(); float Bell() => (R() + R() + R() - 1.5f) / .87f;   // dice를 주면 거기서만 뽑음
    public override void Begin(Rule r, int me)
    {
        base.Begin(r, me); card = r.hand[me][Mathf.Min((int)(R() * r.hand[me].Count), r.hand[me].Count - 1)]; if (r.hand[me].Count > 1 && r.all[card].King) card = r.hand[me].Find(c => !r.all[c].King); from = aim; t = 0; think = R(.9f, 1.5f); float e = Mathf.Lerp(.048f, .012f, sure);
        goal = r.Best + new Vector2(Bell(), Bell()) * e; until = Mathf.Clamp(Rule.Full + .10f + Bell() * Mathf.Lerp(.24f, .07f, sure), .45f, 1.5f);
        if (!show) return; show = false; float best = 1e9f;
        for (int i = 0; i < 40; i++) { var g = r.Best + new Vector2(Bell(), Bell()) * .05f; float s = R(.55f, 1.1f); var h = r.Guess(card, g, s); float d = h.flip ? 1e6f : Mathf.Abs(h.peak - 78); if (d < best) { best = d; goal = g; until = s; } }
    }
    public override void Tick(Rule r, int me, float dt)
    {
        t += dt; float u = Mathf.Clamp01(t / think); aim = Vector2.Lerp(from, goal, Mathf.SmoothStep(0, 1, u * 1.15f)) + new Vector2(Mathf.Sin(t * 5), Mathf.Cos(t * 4)) * .035f * (1 - u); if (t < think + .25f) return; hold += dt; if (hold >= until) { hold = until; fire = true; }
    }
}
