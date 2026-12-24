using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using V2 = UnityEngine.Vector2;
using V3 = UnityEngine.Vector3;

// 손맛 둘: 내려치기

// 딱지는 바닥에 반듯이 안 눕고 한쪽이 살짝 들려 있음. 들린 모서리 바로 옆을 세게 쳐야 바람이 밑으로 들어가서 넘어감
public class Ddakji : Game
{
    public class Kind { public string name; public float w, size; public Color a, b; public Kind(string n, float w, float s, string a, string b) { name = n; this.w = w; size = s; this.a = Game.C(a); this.b = Game.C(b); } }
    static readonly Kind[] Kinds = { new Kind("공책 딱지", .85f, .95f, "#f3ead2", "#7fb0cf"), new Kind("달력 딱지", 1f, 1.12f, "#fbfaf5", "#d8562f"), new Kind("우유갑 딱지", 1.12f, .86f, "#eef4f6", "#4f9a5b"), new Kind("과자 상자 딱지", 1.25f, 1f, "#f2b02c", "#8a4a2e"), new Kind("장판 딱지", 1.5f, 1.05f, "#c9a06a", "#6e5334") };
    class Pad { public Kind k; public V2 p; public float yaw, lift, dir; public Transform o; public float air = 1, spin, h, flipU = 1; public V2 from; public bool dead; public V2 Up => new V2(Mathf.Sin(dir * Mathf.Deg2Rad), Mathf.Cos(dir * Mathf.Deg2Rad)); }
    readonly List<Kind>[] pile = { new List<Kind>(), new List<Kind>() }; readonly Pad[] lay = new Pad[2]; Pad fly; Kid foe; Transform shade, glow; int turn, own, got, phase; float power, wait = 1, u; V2 hit, foeAim; bool flips, close, tricked; Transform rack; readonly List<Transform> show = new List<Transform>();

    public override void Make()
    {
        Yard("골목"); Cam(new V3(0, 5.0f, -5.0f), new V3(0, .4f, .62f), 41); foe = new Kid(this, new V2(1.25f, 2.9f), Yellow, Hair, 1.6f); foe.yaw = 180; foe.Put();
        pile[0].Add(Kinds[0]); pile[0].Add(Any(Kinds[1], Kinds[2])); pile[0].Add(Any(Kinds[2], Kinds[3])); for (int i = 0; i < 3; i++) pile[1].Add(Kinds[Mathf.Min(4, i + rnd.Next(3))]);
        lay[0] = Lay(pile[0][0], new V2(-1.1f, -.5f)); lay[1] = Lay(pile[1][0], new V2(.5f, .5f)); shade = Spot(V3.zero, .34f, new Color(.2f, .1f, .05f, .55f)); glow = Ring(V3.zero, 1, .035f, new Color(1, .9f, .4f, .95f)); rack = Empty(new V3(-2.75f, 0, -.7f)); Rack(); Say(foe, "이거 달력으로 접은 거다.", "넘어가면 가져가는 거다. 진짜로.", "발로 막기 없기.");
    }
    Transform Card(Kind k, Transform par)
    {
        var o = Empty(V3.zero, par); float s = k.size; Box(V3.zero, new V3(s, .13f, s), k.a, .035f, o); for (int i = 0; i < 4; i++) { var q = Empty(V3.zero, o); q.localRotation = Quaternion.Euler(0, i * 90, 0); Box(new V3(s * .13f, .066f + i * .004f, s * .27f), new V3(s * .70f, .022f, s * .40f), i % 2 == 0 ? k.b : Color.Lerp(k.a, k.b, .35f), .01f, q); }
        Box(new V3(0, -.07f, 0), new V3(s * .92f, .02f, s * .92f), Color.Lerp(k.a, Color.black, .10f), .01f, o); return o;
    }
    Pad Lay(Kind k, V2 p) => new Pad { k = k, p = p, yaw = R(-40, 40), lift = R(.35f, 1), dir = R(0, 360), o = Card(k, null) };
    void Rack() { foreach (var o in show) UnityEngine.Object.Destroy(o.gameObject); show.Clear(); if (n.fast) return; for (int i = 0; i < pile[0].Count; i++) { var o = Card(pile[0][i], rack); o.localPosition = new V3(0, .08f, i * .62f - .6f); o.localScale = V3.one * (i == own ? .6f : .42f); show.Add(o); } }

    // 얼마나 바람이 들어가나. 1을 넘으면 넘어감
    float Force(Pad q, V2 at, float p, Kind by)
    {
        var d = at - q.p; float half = q.k.size / 2, along = V2.Dot(d, q.Up), side = V2.Dot(d, new V2(q.Up.y, -q.Up.x)); float Bell(float x, float w) => Mathf.Exp(-(x / w) * (x / w));
        float edge = Bell(along - half - .13f, .24f) * Bell(side, .42f), stomp = .62f * Bell(along + half - .08f, .16f) * Bell(side, .35f), any = .30f * Bell(Mathf.Max(0, d.magnitude - half), .35f);
        return p * (.72f + .28f * by.w) * Mathf.Max(edge, Mathf.Max(stomp, any)) * (.75f + .55f * q.lift) / (q.k.w * .72f);
    }
    void Slam(int who, V2 at, float p)
    {
        hit = at; power = p; var k = pile[who][who == 0 ? own : 0]; if (lay[who].o) UnityEngine.Object.Destroy(lay[who].o.gameObject); lay[who] = fly = Lay(k, at); fly.yaw = R(0, 90); u = 0; phase = 1; Snd("whoosh", .5f, .8f + p * .5f);
    }
    public override void Tick(float dt, In i)
    {
        n.Left($"나 {pile[0].Count}장\n<size=26>{pile[0][Mathf.Min(own, pile[0].Count - 1)].name}</size>"); n.Right($"덕배 {pile[1].Count}장"); if (got > 0) n.Top($"딴 딱지 {got}장"); wait -= dt; var me = turn; var tar = lay[1 - turn]; shade.gameObject.SetActive(phase == 0); glow.gameObject.SetActive(phase == 0 && turn == 0 && chOn); foe.Pose(0, 0);
        if (phase == 0 && turn == 0)
        {
            hit = V2.Max(new V2(-3, -2), V2.Min(new V2(3, 2.4f), XZ(i.aim))); shade.position = V(hit, .02f); if (!chOn && (i.l || i.r) && pile[0].Count > 1) { own = (own + (i.r ? 1 : pile[0].Count - 1)) % pile[0].Count; Snd("click", .5f); Rack(); }
            if (Charge(i, dt, .75f, .86f, 1, out var p)) Slam(0, hit, p); glow.position = V(hit, .025f); glow.localScale = V3.one * (1.5f - p);
        }
        else if (phase == 0)
        {
            // 덕배는 팔을 들고 겨눔. 그때 한 번은 딴소리로 흔들 수 있음
            float w = Mathf.Clamp01(1 - wait); foe.Pose(0, -170 * w); shade.position = V(V2.Lerp(new V2(0, 1.6f), foeAim, w) + new V2(Mathf.Sin(t * 7), Mathf.Cos(t * 5)) * .12f * (1 - w), .02f);
            if (!tricked && !n.fast) n.Top("Space  야 선생님 온다"); if (i.down && !tricked) { tricked = true; foeAim += new V2(N(.7f), N(.7f)); Say(foe, "어디?", "어, 진짜?"); wait = .5f; } if (wait < 0) Slam(1, foeAim, R(.62f, .98f));
        }
        else if (phase == 1)
        {
            u += dt / .13f; fly.o.position = V(fly.p, .08f + (1 - Mathf.Clamp01(u)) * 2.6f); fly.o.rotation = Quaternion.Euler(0, fly.yaw + (1 - u) * 90, 0);
            if (u >= 1)
            {
                float f = Force(tar, hit, power, fly.k); flips = f >= 1; close = f > .88f && f < 1.12f; Snd("slap", .5f + power * .5f, R(.9f, 1.1f)); Shake(.25f + power * .5f); Puff(V(hit, .05f), C("#d8cfbf"), 6 + (int)(power * 8), 1.8f * power, .13f); if (close) n.Slow(1.1f);
                var away = (tar.p - hit).sqrMagnitude > .01f ? (tar.p - hit).normalized : V2.up; tar.from = tar.p; tar.p += away * f * (flips ? .45f : .28f); tar.p = V2.Max(new V2(-2, -1.3f), V2.Min(new V2(2, 1.6f), tar.p)); tar.flipU = 0; tar.h = .35f + Mathf.Min(f, 1.5f) * .9f; tar.spin = flips ? 180 : Mathf.Min(f, .98f) * 78; { float gap = (fly.k.size + tar.k.size) * .56f; var dd = fly.p - tar.p; if (dd.magnitude < gap) fly.p = tar.p + (dd.sqrMagnitude > .001f ? dd.normalized : V2.down) * gap; } phase = 2;
            }
        }
        else if (phase == 2)
        {
            tar.flipU += dt / (.42f + tar.h * .18f); if (tar.flipU >= 1)
            {
                tar.flipU = 1; phase = 3; wait = flips ? 1.2f : .7f; Snd("slap", .35f, 1.3f);
                if (flips)
                {
                    Pop("넘어갔다", V(tar.p, .5f), turn == 0 ? Yellow : Sky); Bip(520, turn == 0 ? 1300 : 200, .25f); Shake(.4f); if (turn == 0) got++; if (turn == 0) Say(foe, "아 진짜.", "방금 바람 불었어.", "그거 내가 아끼는 건데."); else Say(foe, "내 거.", "봤지.", "손맛 좋고.");
                }
                else { tar.yaw += N(40); tar.dir = R(0, 360); tar.lift = R(.35f, 1); if (close) { Pop("아깝다", V(tar.p, .5f)); if (turn == 0) Say(foe, "휴.", "심장 떨어질 뻔."); } }
            }
        }
        else if (wait < 0)
        {
            if (flips)
            {
                int lose = 1 - turn; pile[lose].Remove(tar.k); UnityEngine.Object.Destroy(tar.o.gameObject); if (pile[lose].Count == 0) { End(lose == 1, lose == 1 ? $"딱지 {got}장 땄다" : "다 잃었다. 달력 또 뜯어야 됨"); return; }
                if (lose == 0) own = 0; lay[lose] = Lay(pile[lose][0], lose == 0 ? new V2(R(-1.4f, -.4f), R(-.8f, .2f)) : new V2(R(-.2f, 1.2f), R(0, 1))); Rack();
            }
            turn ^= 1; phase = 0; wait = 1.1f; if (turn == 1) { var q = lay[0]; foeAim = q.p + q.Up * (q.k.size / 2 + .13f) + new V2(N(.34f), N(.34f)); }
        }
        for (int k = 0; k < 2; k++)
        {
            var q = lay[k]; if (q == fly && phase == 1) continue; float z = Mathf.Sin(Mathf.Clamp01(q.flipU) * Mathf.PI) * q.h * (q.flipU < 1 ? 1 : 0), a = q.flipU < 1 ? (flips ? q.spin * Mathf.SmoothStep(0, 1, q.flipU) : q.spin * Mathf.Sin(q.flipU * Mathf.PI)) : (flips && phase == 3 && q == tar ? 180 : 0); var axis = V(new V2(q.Up.y, -q.Up.x)); var pos = q.flipU < 1 ? V2.Lerp(q.from, q.p, q.flipU) : q.p; float rest = q.flipU < 1 || a > 0 ? 0 : q.lift * 13;
            q.o.position = V(pos, .08f + z + Mathf.Sin(rest * Mathf.Deg2Rad) * q.k.size * .5f); q.o.rotation = Quaternion.AngleAxis(-(a + rest), axis) * Quaternion.Euler(0, q.yaw, 0);
        }
    }
    V2 bh; public override In Bot(float dt)
    {
        var i = new In(); if (phase != 0) return i; if (turn == 1) return i; if (!chOn && bw - dt < 0) { var q = lay[1]; bh = q.p + q.Up * (q.k.size / 2 + .13f) + new V2(N(.22f), N(.22f)); } i.aim = V(bh); return BotCharge(i, dt, () => R(.7f, 1));
    }
}

// 고무 대야 안에서 팽이끼리 부딪침. 도는 힘이 먼저 다 떨어지면 쓰러짐
public class Top : Game
{
    class Spin { public V2 p, v; public float s, ang, fall; public Transform o, body; } readonly Spin[] a = new Spin[2]; Kid foe; int phase, side, wound; float left = 2.6f, whip, cool, hurt; Transform ring; const float Rim = 3.1f; float mood;
    public override void Make()
    {
        Yard("시장"); Cam(new V3(0, 7.2f, -7.4f), new V3(0, .2f, .35f), 40); var o = Thing(Lathe(56, Rim + .75f, -.02f, Rim + .85f, .62f, Rim + .70f, .70f, Rim + .55f, .62f, 2.4f, .16f, 1.2f, .06f, 0, .04f), C("#b5432f"), null); foe = new Kid(this, new V2(0, 4.7f), Yellow, Hair, 1.6f); foe.yaw = 180; foe.Put();
        for (int k = 0; k < 2; k++) { var c = k == 0 ? C("#3f6fa8") : Yellow; var t = a[k] = new Spin { p = new V2(0, k == 0 ? -1.8f : 1.8f), o = Empty(V3.zero) }; t.body = Empty(V3.zero, t.o); Thing(Lathe(32, 0, 0, .05f, .02f, .06f, .12f, .42f, .52f, .46f, .62f, .46f, .78f, .38f, .84f, .10f, .86f, .09f, 1.04f, 0, 1.06f), c, t.body); Thing(Lathe(32, .468f, .64f, .468f, .74f), White, t.body); Box(new V3(.22f, .855f, 0), new V3(.26f, .02f, .10f), Red, .008f, t.body); Box(new V3(-.22f, .855f, 0), new V3(.26f, .02f, .10f), Dark, .008f, t.body); }
        ring = Ring(V3.zero, 1.3f, .06f, new Color(1, .95f, .6f, .9f)); a[1].s = R(72, 88); Say(foe, "줄 많이 감아라.", "내 거 쇠 박은 거다.", "대야 밖으로 나가도 진 거다.");
    }
    static float Floor(float r) => r < 1.2f ? .06f : r < 2.4f ? Mathf.Lerp(.06f, .16f, (r - 1.2f) / 1.2f) : Mathf.Lerp(.16f, .62f, (r - 2.4f) / 1.25f);
    public override void Tick(float dt, In i)
    {
        n.Left($"나 {a[0].s:0}"); n.Right($"덕배 {a[1].s:0}"); foe.Walk(V2.zero, dt);
        if (phase == 0)
        {
            n.Top($"줄 감기 {wound}"); left -= dt; if ((side <= 0 && i.r) || (side >= 0 && i.l)) { side = i.r ? 1 : -1; wound++; Snd("click", .5f, 1 + wound * .03f); } n.Gauge(Mathf.Clamp01(wound / 22f), .8f, 1); a[0].o.position = new V3(0, .9f, -3.2f); a[0].body.localRotation = Quaternion.Euler(0, wound * 50, 0); a[1].o.position = new V3(0, .9f, 3.2f);
            if (left < 0) { phase = 1; a[0].s = Mathf.Min(100, 48 + wound * 2.4f); a[0].v = new V2(R(-1, 1), 1.5f); a[1].v = new V2(R(-1, 1), -1.5f); Snd("whoosh", .8f); n.Big("돌려", .7f); } ring.gameObject.SetActive(false); return;
        }
        n.Top(""); cool -= dt; hurt -= dt; mood -= dt; whip = Mathf.Repeat(whip + dt / 1.5f, 1); bool open = cool < 0; ring.gameObject.SetActive(open); if (open) { ring.position = V(a[0].p, .12f + Floor(a[0].p.magnitude)); ring.localScale = V3.one * Mathf.Lerp(2.1f, .55f, whip); }
        if (i.down && open) { float q = Mathf.Abs(whip - .74f); if (q < .10f) { a[0].s = Mathf.Min(100, a[0].s + 9); Pop("찰싹", V(a[0].p, 1), Yellow); Snd("slap", .8f, 1.3f); cool = 1.4f; Shake(.15f); } else { a[0].s -= 2; Pop("헛쳤다", V(a[0].p, 1), Sky); Snd("whoosh", .4f); cool = .9f; } whip = 0; }
        // 덕배 팽이. 힘이 남으면 덤비고 모자라면 돎
        var d = a[0].p - a[1].p; V2 want = a[1].s > a[0].s * .8f || mood > 0 ? d.normalized : new V2(-a[1].p.y, a[1].p.x).normalized; if (mood < -2.4f) mood = R(.6f, 1.6f); a[1].v += want * 5.6f * dt; if (Luck(dt * .55f)) a[1].s = Mathf.Min(100, a[1].s + 7);
        a[0].v += i.move * 6.2f * dt;
        foreach (var q in a) { q.s -= dt * 1.7f; float r = q.p.magnitude; q.v -= q.p.normalized * (r > 1.2f ? (r - 1.2f) * 2.6f + .5f : .4f) * dt; q.v *= Mathf.Exp(-.62f * dt); q.v += new V2(Mathf.Sin(q.ang * .01f), Mathf.Cos(q.ang * .013f)) * (60 / (q.s + 25)) * dt; q.p += q.v * dt; if (q.p.magnitude > Rim) { q.p = q.p.normalized * Rim; float o = V2.Dot(q.v, q.p.normalized); if (o > 0) { q.v -= q.p.normalized * o * 1.6f; q.s -= o * .8f; Snd("wood", .3f); } } }
        float l = d.magnitude; if (l < .93f && l > 0)
        {
            var u = d / l; float push = (.93f - l) / 2; a[0].p += u * push; a[1].p -= u * push; float c = V2.Dot(a[1].v - a[0].v, u); if (c > .1f || hurt < 0)
            {
                c = Mathf.Max(c, .6f); float mine = V2.Dot(a[0].v, -u), his = V2.Dot(a[1].v, u); float kick = 1.1f + c * .55f; a[0].v += u * kick * Mathf.Clamp(a[1].s / (a[0].s + 1), .5f, 1.6f); a[1].v -= u * kick * Mathf.Clamp(a[0].s / (a[1].s + 1), .5f, 1.6f);
                // 들이받은 쪽이 덜 깎임
                float all = 2.4f + c * 1.5f, k = Mathf.Clamp((his - mine) / 5f, -.32f, .32f); a[0].s -= all * (.5f + k); a[1].s -= all * (.5f - k); hurt = .25f; Snd("clack", Mathf.Clamp01(.3f + c / 5), R(.9f, 1.2f)); Shake(.12f + c * .06f); Puff(V((a[0].p + a[1].p) / 2, .7f), C("#ffd96a"), 8, 2.6f, .08f, .3f);
            }
        }
        for (int k = 0; k < 2; k++) { var q = a[k]; q.s = Mathf.Max(0, q.s); q.ang += (300 + q.s * 16) * dt; float wob = Mathf.Lerp(24, 1.5f, Mathf.Clamp01(q.s / 34)); if (q.s <= 0) { q.fall = Mathf.Min(1, q.fall + dt * 3); wob = Mathf.Lerp(24, 80, q.fall); } q.o.position = V(q.p, Floor(q.p.magnitude) + .02f); q.o.rotation = Quaternion.AngleAxis(q.ang * .35f, V3.up) * Quaternion.Euler(wob, 0, 0) * Quaternion.AngleAxis(-q.ang * .35f, V3.up); q.body.localRotation = Quaternion.Euler(0, q.ang, 0); }
        if (a[0].fall >= 1 || a[1].fall >= 1) { bool w = a[1].fall >= 1 && a[0].fall < 1; End(w, w ? $"내 팽이는 아직 {a[0].s:0}" : "먼저 쓰러졌다"); }
    }
    float bk; public override In Bot(float dt) { var i = new In(); if (phase == 0) { if ((bk -= dt) < 0) { bk = R(.09f, .15f); if (side <= 0) i.r = true; else i.l = true; } return i; } var d = a[1].p - a[0].p; i.move = (a[0].s > 30 ? d.normalized : -a[0].p.normalized * .6f); if (cool < 0 && Mathf.Abs(whip - .74f) < .02f + R(0, .06f) && Luck(.18f)) i.hold = true; return i; }
}

// 세 단. 던져서 맞히기, 발등에 얹고 가기, 머리에 이고 가기
public class Biseok : Game
{
    Kid me, foe; Transform stone, tar, arrow; int stage, miss, phase; float aim, u, tilt, tv, dist, px, wait, push; V3 s0, s1; bool ok; const int Chances = 3; float tarX;
    static readonly string[] Names = { "던지기", "발등에 얹기", "머리에 이기" };
    public override void Make() { Yard("모래"); me = new Kid(this, V2.zero, Red, Hair, 1.4f); foe = new Kid(this, new V2(2.6f, 4.6f), Green, Hair, 1.4f); Rod(new V3(-3, .01f, 0), new V3(3, .01f, 0), .06f, C("#a98a55")); Rod(new V3(-3, .01f, 5), new V3(3, .01f, 5), .06f, C("#a98a55")); stone = Box(V3.zero, new V3(.34f, .12f, .30f), C("#8b8a88"), .05f); tar = Empty(V3.zero); Box(new V3(0, .26f, 0), new V3(.36f, .52f, .14f), C("#6f6a64"), .05f, tar); arrow = Box(V3.zero, new V3(.10f, .02f, 1.5f), C("#fff2b0"), .01f, null, 1); Ready(); Say(foe, "세 단 다 해야 이긴 거야.", "떨어뜨리면 한 번 끝."); }
    void Ready() { phase = 0; u = 0; tilt = N(.1f); tv = 0; dist = 0; wait = 0; tarX = R(-.9f, .9f); tar.position = new V3(tarX, 0, 5); tar.rotation = Quaternion.identity; me.p = new V2(0, -.2f); me.yaw = 0; if (stage > 0) { me.p = new V2(tarX, -.2f); } n.Big(Names[stage], .9f); ch = 0; chOn = false; }
    void Fail(string s) { miss++; ok = false; phase = 9; wait = 1.2f; Snd("wood", .6f, .7f); Pop(s, me.head.position, Sky); Say(foe, "아이고.", "그것도 못 하냐.", "다음 나."); }
    public override void Tick(float dt, In i)
    {
        n.Top($"{stage + 1}단  {Names[Mathf.Min(stage, 2)]}"); n.Left($"기회 {Chances - miss}"); foe.Walk(V2.zero, dt); arrow.gameObject.SetActive(stage == 0 && phase == 0); wait -= dt; Cam(new V3(0, 3.1f, me.p.y - 4.6f), new V3(0, .7f, me.p.y + 2.4f), 42);
        if (stage == 0 && phase < 2)
        {
            if (phase == 0) { aim = Mathf.Sin(t * 2.3f) * 15; arrow.position = V(me.p + Turn(V2.up, -aim) * 1.1f, .03f); arrow.rotation = Quaternion.Euler(0, aim, 0); stone.position = V(me.p, .9f) + new V3(.32f, 0, .15f); me.Pose(0, -20); if (i.down) { phase = 1; Snd("click", .7f); chOn = true; ch = 0; } }
            else { arrow.gameObject.SetActive(true); me.Pose(-20, 60, 0, 0, 10); float lo = .66f, hi = .80f; var j = i; j.up = j.down = false; Charge(j, dt, .8f, lo, hi, out var p); if (i.down && ch > .05f) { chOn = false; float reach = 5.2f * (p / .73f); phase = 2; u = 0; s0 = stone.position; var e = me.p + Turn(V2.up, -aim) * reach; s1 = V(e, .06f); ok = Mathf.Abs(Mathf.Lerp(me.p.x, e.x, 5.2f / Mathf.Max(reach, .1f)) - tarX) < .34f && reach > 4.75f && reach < 6.2f; if (ok) s1 = new V3(tarX, .3f, 4.9f); me.Pose(20, -110, 0, 0, 18); Snd("whoosh", .7f); } }
        }
        else if (phase == 2) { u += dt / .55f; stone.position = V3.Lerp(s0, s1, u) + V3.up * Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI) * .8f; stone.Rotate(0, 700 * dt, 0); if (u >= 1) { if (ok) Hit(); else Fail(Mathf.Abs(s1.x - tarX) > .5f ? "옆으로 샜다" : s1.z < 5 ? "짧다" : "넘어갔다"); } }
        else if (phase == 0)
        {
            // 얹고 걷기. 기운 쪽 반대로 눌러 세움. 빨리 걸을수록 더 흔들림
            bool head = stage == 2; float go = Mathf.Max(0, i.move.y); float g = head ? 3.4f : 2.8f; if ((push -= dt) < 0) { push = R(.35f, .9f); tv += N(head ? .75f : .6f) * (.4f + go); } tv += (tilt * g + i.move.x * 4.6f) * dt; tv *= Mathf.Exp(-.9f * dt); tilt += tv * dt; me.Walk(V2.up * go * (head ? 1.15f : 1.3f), dt); me.yaw = 0; me.tilt = -tilt * 14; me.Put();
            if (head) { me.arm[0].localRotation = Quaternion.Euler(0, 0, -75 + tilt * 30); me.arm[1].localRotation = Quaternion.Euler(0, 0, 75 + tilt * 30); stone.position = me.head.position + me.r.up * .36f + me.r.right * tilt * .16f; } else { me.leg[1].localRotation = Quaternion.Euler(-32, 0, 0); stone.position = me.leg[1].TransformPoint(new V3(tilt * .1f, -.22f, .12f)); } stone.rotation = Quaternion.Euler(0, 0, -tilt * 38);
            n.Gauge(.5f + tilt * .5f, .36f, .64f); if (Mathf.Abs(tilt) > 1) { me.tilt = 0; Fail("떨어졌다"); } else if (me.p.y > 4.35f) { phase = 2; u = .3f; s0 = stone.position; s1 = new V3(tarX, .3f, 4.95f); ok = true; me.tilt = 0; }
        }
        else if (phase == 5) { u = Mathf.Min(1, u + dt * 4); tar.rotation = Quaternion.Euler(88 * u * u, 0, 0); stone.position = V3.Lerp(stone.position, new V3(tarX + .3f, .06f, 5.3f), dt * 5); if (wait < 0) { stage++; if (stage == 3) { stage = 2; End(true, miss == 0 ? "한 번도 안 떨어뜨림" : $"{miss}번 떨어뜨리고 세 단 다 함"); } else Ready(); } }
        else if (phase == 9) { stone.position = new V3(stone.position.x, Mathf.Max(.06f, stone.position.y - dt * 4), stone.position.z); if (wait < 0) { if (miss >= Chances) End(false, $"{Names[stage]}에서 끝"); else Ready(); } }
    }
    void Hit() { phase = 5; u = 0; wait = 1.1f; Snd("clack", .9f, .7f); Shake(.4f); Pop("맞았다", new V3(tarX, .8f, 5), Yellow); Puff(new V3(tarX, .4f, 5), C("#d9bd8e"), 10, 2, .12f); }
    float br; public override In Bot(float dt)
    {
        var i = new In(); if (phase == 0 && stage == 0) { float w = Mathf.Atan2(tarX - me.p.x, 5.2f) * Mathf.Rad2Deg; if (t > .8f && Mathf.Abs(aim - w) < 1.6f && Luck(.3f)) i.hold = true; return i; }
        if (phase == 1) { if (br == 0) br = .73f + N(.055f); if (ch > .3f && Mathf.Abs(Mathf.PingPong(ch, 1) - br) < .02f) { i.hold = true; br = 0; } return i; }
        if (phase == 0) { float w = tilt + tv * .35f; i.move = new V2(Mathf.Abs(w) > .10f ? -Mathf.Sign(w) : 0, Mathf.Abs(tilt) < .45f ? 1 : 0); if (Luck(.35f)) i.move.x = 0; } return i;
    }
}
