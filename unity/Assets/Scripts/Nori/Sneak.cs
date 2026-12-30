using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using V2 = UnityEngine.Vector2;
using V3 = UnityEngine.Vector3;

// 손맛 넷: 눈치

// 위에서 본 마당. 네모난 것에 안 걸리게 돌아다님
public abstract class Field : Game
{
    protected float fw = 7, fd = 4.4f; protected readonly List<Rect> wall = new List<Rect>();
    protected V2 Keep(V2 p, float r = .28f)
    {
        p.x = Mathf.Clamp(p.x, -fw, fw); p.y = Mathf.Clamp(p.y, -fd, fd);
        foreach (var w in wall) { float x0 = w.xMin - r, x1 = w.xMax + r, y0 = w.yMin - r, y1 = w.yMax + r; if (p.x <= x0 || p.x >= x1 || p.y <= y0 || p.y >= y1) continue; float a = p.x - x0, b = x1 - p.x, c = p.y - y0, d = y1 - p.y, m = Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d)); if (m == a) p.x = x0; else if (m == b) p.x = x1; else if (m == c) p.y = y0; else p.y = y1; } return p;
    }
    protected bool Sees(V2 a, V2 b) { float l = (b - a).magnitude; for (float q = .2f; q < l; q += .16f) { var p = V2.Lerp(a, b, q / l); foreach (var w in wall) if (w.Contains(p)) return false; } return true; }
    // 벽을 피해 가는 길. 막히면 옆으로 틂
    protected V2 Way(V2 a, V2 b) { var d = (b - a).normalized; if (Sees(a, a + d * Mathf.Min(1.2f, (b - a).magnitude))) return d; for (int k = 30; k <= 150; k += 30) for (int s = -1; s <= 1; s += 2) { var q = Turn(d, k * s); if (Sees(a, a + q * 1.1f)) return q; } return d; }
    protected void Block(V2 c, V2 s, float h, Color col, float round = .1f) { wall.Add(new Rect(c - s / 2, s)); Box(V(c, h / 2), new V3(s.x, h, s.y), col, round); }
    protected bool Free(V2 p, float r) { foreach (var w in wall) if (p.x > w.xMin - r && p.x < w.xMax + r && p.y > w.yMin - r && p.y < w.yMax + r) return false; return true; }
    protected V2 Open(float r = .5f) { for (int k = 0; k < 60; k++) { var p = new V2(R(-fw + .5f, fw - .5f), R(-fd + .5f, fd - .5f)); if (Free(p, r)) return p; } return V2.zero; }
}

public class Ice : Field
{
    class Runner { public Kid k; public bool ice, gone; public float safe; public Transform cube; public V2 to; } readonly List<Runner> all = new List<Runner>(); Kid tag; Runner me, target; float bored; V2 off; float left = 45, sp = 2.15f, think; int saved; V2 last; float held;
    public override void Make()
    {
        Yard("골목"); fw = 6.6f; fd = 4; Cam(new V3(0, 10.4f, -8.4f), new V3(0, 0, -.25f), 41); Block(new V2(-3.2f, 1.2f), new V2(1.6f, .8f), 1.1f, C("#c86a4a")); Block(new V2(3, -1), new V2(.9f, 1.8f), .9f, C("#5a8fb0")); Block(new V2(.3f, 2.4f), new V2(2, .5f), .7f, C("#8a9a5a")); Block(new V2(-1.6f, -2.2f), new V2(.7f, .7f), 1.6f, C("#a7a39d"));
        Color[] c = { Red, Green, Pink, Sky }; for (int i = 0; i < 4; i++) { var r = new Runner { k = new Kid(this, new V2(-5 + i * 1.1f, -3.2f + (i % 2) * .8f), c[i], Hair, 1.35f, i == 2) }; r.cube = Box(V3.zero, new V3(1, 1.8f, 1), new Color(.65f, .88f, 1, .55f), .16f, null, 2); all.Add(r); } me = all[0]; Ring(new V3(0, .02f, 0), 1, .08f, Yellow, me.k.r); tag = new Kid(this, new V2(5.4f, 3), C("#3a3230"), Hair, 1.5f); Box(new V3(0, 1.22f, 0), new V3(.5f, .1f, .5f), Red, .04f, tag.r); target = me; Say(tag, "열 셌다.", "간다.", "너부터 잡는다.");
    }
    public override void Tick(float dt, In i)
    {
        left -= dt; sp = Mathf.Min(3f, sp + dt * .019f); n.Top($"{Mathf.CeilToInt(left)}초"); n.Left($"땡 {saved}번"); n.Right($"얼음 {all.Count(r => r.ice)}   잡힘 {all.Count(r => r.gone)}");
        if (!me.ice) { V2 mv = i.move * 3.15f; me.k.Walk(mv, dt); if (i.down && me.safe <= 0) Freeze(me); }
        for (int q = 1; q < all.Count; q++)
        {
            var r = all[q]; if (r.ice && !r.gone && t - r.safe > 5 && (r.k.p - tag.p).magnitude > 2.4f && Luck(dt * .35f)) { r.ice = false; r.safe = 1; Say(r.k, "사실 안 얼었지롱.", "나 아까 녹았는데."); } if (r.gone || r.ice) continue; var away = r.k.p - tag.p; float l = away.magnitude; V2 v; var help = all.Where(o => o.ice && !o.gone).OrderBy(o => (o.k.p - r.k.p).magnitude - (o == me ? 2.5f : 0)).FirstOrDefault();
            if (l < 1.0f && r.safe <= 0 && Luck(dt * 6)) { Freeze(r); continue; }
            if (l < 2.1f) { v = away.normalized; if (Mathf.Abs(r.k.p.x) > fw - .6f) v.x = -Mathf.Sign(r.k.p.x) * .7f; if (Mathf.Abs(r.k.p.y) > fd - .6f) v.y = -Mathf.Sign(r.k.p.y) * .7f; v = Way(r.k.p, r.k.p + v); } else if (help != null && (help.k.p - tag.p).magnitude > 1.15f) v = Way(r.k.p, help.k.p); else { if ((r.to - r.k.p).magnitude < .5f || r.to == V2.zero) r.to = Open(); v = Way(r.k.p, r.to) * .5f; } r.k.Walk(v * 2.75f, dt);
        }
        foreach (var r in all) if (!r.gone) { r.safe -= dt; r.k.p = Keep(r.k.p); if (!r.ice) foreach (var o in all) if (o.ice && !o.gone && o != r && (o.k.p - r.k.p).magnitude < .85f && t - o.safe > .7f) { o.ice = false; o.safe = 1.1f; Snd("glass", .6f, .8f); Puff(V(o.k.p, .7f), Sky, 10, 2.2f, .12f); Pop("땡", o.k.head.position, Yellow); if (r == me) saved++; } }
        // 술래. 안 언 애 중에 가까운 쪽으로. 가끔 마음을 바꿈
        bored -= dt; if (target.ice && !target.gone && bored < -1) { bored = 1.9f; off = Open(); if (Luck(.4f)) Say(tag, "쳇.", "언제까지 얼어 있나 보자.", "땡 하러 오기만 해."); } if ((think -= dt) < 0 || target.ice || target.gone) { think = R(1.2f, 3); target = all.Where(r => !r.ice && !r.gone).OrderBy(r => (r.k.p - tag.p).magnitude + R(0, 2.5f)).FirstOrDefault() ?? target; }
        if (!all.Any(r => !r.ice && !r.gone)) { End(false, "다 얼어서 땡 해 줄 애가 없다"); return; } tag.Walk(Way(tag.p, bored > 0 ? off : target.k.p) * sp * (bored > 0 ? .8f : 1), dt); tag.p = Keep(tag.p, .3f);
        foreach (var r in all) if (!r.gone && !r.ice && r.safe <= 0 && (r.k.p - tag.p).magnitude < .62f) { r.gone = true; Snd("slap", .8f); Shake(.4f); Pop("잡았다", r.k.head.position, Sky); if (r == me) { End(false, $"{45 - left:0}초 만에 잡힘"); } else { r.k.p = new V2(-6.6f + all.IndexOf(r) * .7f, 4.4f); r.k.yaw = 180; } Say(tag, "하나 잡았고.", "너 술래야."); }
        foreach (var r in all) { r.cube.gameObject.SetActive(r.ice && !r.gone); r.cube.position = V(r.k.p, .92f); if (r.ice || r.gone) { r.k.Pose(-20, 20, 10, -10); } }
        if (left <= 0) { End(true, saved > 0 ? $"안 잡힘. 땡도 {saved}번 해 줌" : "안 잡힘. 땡은 한 번도 안 해 줌"); }
    }
    void Freeze(Runner r) { r.ice = true; r.safe = t; Snd("seal", .7f, 1.5f); Pop("얼음", r.k.head.position, Sky); if (r != me) Say(r.k, "얼음!", "얼음. 얼음이라고."); else if (all.Count(o => !o.ice && !o.gone) > 0) Say(all.First(o => !o.ice && !o.gone).k, "기다려, 갈게.", "나 바빠."); }
    public override In Bot(float dt) { var i = new In(); if (me.ice) return i; var away = me.k.p - tag.p; if (away.magnitude < 1.05f && me.safe <= 0 && Luck(dt * 9)) { i.hold = true; return i; } var help = all.FirstOrDefault(o => o.ice && !o.gone && (o.k.p - tag.p).magnitude > 1.8f); V2 v; if (away.magnitude < 2.7f) { v = away.normalized; if (Mathf.Abs(me.k.p.x) > fw - .8f) v.x = -Mathf.Sign(me.k.p.x); if (Mathf.Abs(me.k.p.y) > fd - .8f) v.y = -Mathf.Sign(me.k.p.y); } else v = help != null ? help.k.p - me.k.p : -me.k.p * .2f; i.move = V2.ClampMagnitude(Way(me.k.p, me.k.p + v), 1) * Mathf.Min(1, v.magnitude); return i; }
}

// 놀이터. 술래는 눈을 감고 더듬다가 지옥이라고 외침. 그때 땅에 있으면 걸림
public class Hell : Field
{
    class Deck { public Rect r; public float h; public Transform flag; public bool got; } readonly List<Deck> deck = new List<Deck>(); Kid me, tag, pal; int life = 3, got; float call = 4, warn, safe, y, tired; V2 goal, hear; Transform band; V2 start; Deck palTo;
    public override void Make()
    {
        Yard("흙"); fw = 7.2f; fd = 4.4f; Cam(new V3(0, 11.2f, -8.8f), new V3(0, 0, -.2f), 41); Color[] c = { C("#e07a4a"), C("#4f93c0"), C("#5fa866"), C("#e6b53c"), C("#c06a92"), C("#7a86c4") };
        V2[] at = { new V2(-5.6f, -2.6f), new V2(-4.2f, 2.4f), new V2(-.6f, -.4f), new V2(1.6f, 3), new V2(3.2f, -2.8f), new V2(5.6f, 1.2f) }; for (int k = 0; k < 6; k++) { var s = new V2(R(1.3f, 2.2f), R(1.1f, 1.7f)); var p = at[k] + new V2(R(-.4f, .4f), R(-.3f, .3f)); float h = k == 2 ? 1.1f : R(.45f, .9f); var d = new Deck { r = new Rect(p - s / 2, s), h = h }; Box(V(p, h - .06f), new V3(s.x, .12f, s.y), c[k], .05f); for (int a = -1; a <= 1; a += 2) for (int b = -1; b <= 1; b += 2) Rod(V(p + new V2(a * s.x * .44f, b * s.y * .44f), 0), V(p + new V2(a * s.x * .44f, b * s.y * .44f), h + (k % 2 == 0 ? .5f : -.05f)), .08f, White); if (k > 0) { d.flag = Empty(V(p, h)); Rod(V3.zero, V3.up * .7f, .04f, Dark, d.flag); Box(new V3(.18f, .58f, 0), new V3(.36f, .24f, .03f), Red, .01f, d.flag); } deck.Add(d); }
        deck[0].got = true; me = new Kid(this, start = deck[0].r.center, Red, Hair, 1.3f); Ring(new V3(0, .03f, 0), 1, .08f, Yellow, me.r); pal = new Kid(this, deck[3].r.center, Green, Hair, 1.3f); tag = new Kid(this, new V2(0, -3.2f), C("#3a3230"), Hair, 1.45f); band = Box(new V3(0, .97f, .02f), new V3(.47f, .11f, .47f), White, .04f, tag.r); goal = tag.p; Say(tag, "다 들린다.", "눈 진짜 감았어.");
    }
    Deck On(V2 p) { foreach (var d in deck) if (d.r.Contains(p)) return d; return null; }
    public override void Tick(float dt, In i)
    {
        n.Top(got == 5 ? "처음 자리로" : $"깃발 {got} / 5"); n.Left($"기회 {life}"); safe -= dt; var was = On(me.p); me.Walk(i.move * (was != null ? 2.3f : 3.2f), dt); me.p = Keep(me.p); var on = On(me.p); me.y = Mathf.MoveTowards(me.y, on != null ? on.h : 0, dt * 6); me.Put();
        if (on != null && was == null) { Snd("wood", .5f); hear = me.p; tired = .1f; } if (on == null && i.move.magnitude > .5f && Luck(dt * 1.2f)) { hear = me.p; }
        if (on != null && !on.got) { on.got = true; got++; on.flag.gameObject.SetActive(false); Pop($"{got}개", me.head.position, Yellow); Bip(600, 1300, .2f); if (got == 5) { n.Big("처음 자리로", 1); Say(tag, "못 돌아갈걸."); } }
        if (got == 5 && on == deck[0]) { End(true, life == 3 ? "한 번도 안 걸리고 다 모음" : "깃발 다섯 개 다 모음"); return; }
        // 술래는 소리 난 데로 감. 오래 한 곳에 있으면 올라옴
        tired += dt; if ((goal - tag.p).magnitude < .35f) goal = Luck(.62f) && hear != V2.zero ? hear : Open(); if (on != null && tired > 3.2f) goal = me.p; float ts = warn > 0 ? 0 : 2.2f + got * .09f; tag.Walk((goal - tag.p).normalized * ts, dt); var td = On(tag.p); tag.y = Mathf.MoveTowards(tag.y, td != null ? td.h : 0, dt * 3); if (ts > 0) { tag.arm[0].localRotation = Quaternion.Euler(-80, 0, 0); tag.arm[1].localRotation = Quaternion.Euler(-80, 0, 0); } tag.Put();
        call -= dt; if (warn > 0) { warn -= dt; if (warn <= 0) { n.Big("지옥!", .8f); Snd("slap", .9f, .6f); Shake(.3f); if (on == null && me.y < .15f && safe <= 0) { Hit("땅에 있었다"); if (over) return; } call = R(1.8f, 4.2f); } } else if (call < 0) { warn = R(.55f, .85f); Say(tag, "지이이…"); Bip(200, 320, .4f, .25f); }
        if (safe <= 0 && (tag.p - me.p).magnitude < .6f && Mathf.Abs(tag.y - me.y) < .7f) Hit("잡혔다");
        if (palTo == null || palTo.r.Contains(pal.p) && Luck(dt * .5f) && warn <= 0) palTo = deck[rnd.Next(6)]; if (!palTo.r.Contains(pal.p) || (palTo.r.center - pal.p).magnitude > .4f) pal.Walk((palTo.r.center - pal.p).normalized * 2.8f, dt); else pal.Walk(V2.zero, dt); pal.y = Mathf.MoveTowards(pal.y, On(pal.p)?.h ?? 0, dt * 6); pal.Put(); foreach (var d in deck) if (d.flag && !d.got) d.flag.rotation = Quaternion.Euler(0, Mathf.Sin(t * 3 + d.h * 9) * 18, 0);
    }
    void Hit(string s) { life--; safe = 1.6f; Pop(s, me.head.position, Sky); Snd("wood", .8f, .6f); if (life <= 0) { End(false, $"깃발 {got}개 모으고 걸림"); return; } me.p = start; me.y = deck[0].h; hear = V2.zero; goal = Open(); Say(tag, "걸렸다.", "거기 있을 줄 알았어."); }
    Deck bt_; float bwait; public override In Bot(float dt)
    {
        var i = new In(); var on = On(me.p); if (bt_ == null || bt_.got && got < 5) { bt_ = deck.Where(d => !d.got).OrderBy(d => (d.r.center - me.p).magnitude + R(0, 1)).FirstOrDefault(); bwait = R(.2f, .6f); } if (bt_ == null) bt_ = deck[0]; if (on != null) { bwait -= dt; bool risky = call < 1.1f || warn > 0 || (tag.p - me.p).magnitude < 1.2f && Vector2.Dot(tag.p - me.p, bt_.r.center - me.p) > 0; if ((risky && (tag.p - me.p).magnitude > 1 && !Luck(.004f)) || bwait > 0) return i; i.move = (bt_.r.center - me.p).normalized; return i; }
        var to = bt_.r.center; if (warn > 0) { var near = deck.OrderBy(d => (d.r.center - me.p).magnitude).First(); to = near.r.center; } i.move = (to - me.p).normalized; return i;
    }
}

// 다섯이 차례로 뛰어 올라탐. 멀리 간 애부터 자리를 잡아야 뒤가 들어감
public class Horse : Game
{
    readonly List<Kid> back = new List<Kid>(), mine = new List<Kid>(); readonly List<float> sat = new List<float>(); int cur, phase; float u, x0, x1, tilt, tv, hold, power = 1, wait = .6f, push, start; Kid foe; const float H = .38f, Sx = -.8f, Gap = .92f; bool fall; float front = 4.4f;
    public override void Make()
    {
        Yard("흙"); Cam(new V3(0, 2.5f, -8.4f), new V3(0, 1.05f, 0), 40); Rod(new V3(5.05f, 0, 0), new V3(5.05f, 2.4f, 0), .5f, C("#8a6242")); for (int i = 0; i < 5; i++) { var k = new Kid(this, new V2(Sx + .35f + i * Gap, 0), Color.Lerp(Blue, White, i * .12f), Hair, 1.35f, i % 3 == 1); k.yaw = 90; k.Pose(-60, -60, -4, 4, 82); back.Add(k); } foe = new Kid(this, new V2(5.05f, .75f), Yellow, Hair, 1.35f); foe.yaw = 180; foe.Put();
        Color[] c = { Red, Green, Pink, Yellow, Sky }; for (int i = 0; i < 5; i++) mine.Add(new Kid(this, new V2(-5 - i * .55f, 0), c[i], Hair, 1.35f, i == 2) { yaw = 90 }); foreach (var k in mine) k.Put(); Say(foe, "버텨. 버텨.", "살살 뛰어라.", "무너지면 또 말이다.");
    }
    public override void Tick(float dt, In i)
    {
        n.Left($"탄 애 {sat.Count} / 5"); n.Right($"말 힘 {Mathf.Max(0, power) * 100:0}"); wait -= dt; for (int k = 0; k < back.Count; k++) { float sag = (1 - Mathf.Max(0, power)) * 14 + Mathf.Sin(t * (6 + (1 - power) * 9) + k) * (1.5f + (1 - power) * 3); back[k].Pose(-60, -60, -4 - sag * .5f, 4 + sag * .3f, 82 + sag * .4f); back[k].y = -(1 - Mathf.Max(0, power)) * .10f; back[k].Put(); }
        if (phase == 0)
        {
            var k = mine[cur]; n.Top($"{cur + 1}번째"); if (wait > 0) return; float ideal = Mathf.Clamp01((front - .55f - Sx) / 5.6f); if (Charge(i, dt, .85f, Mathf.Max(0, ideal - .10f), ideal + .02f, out var p)) { phase = 1; u = 0; start = p; x0 = -2.6f; } if (chOn) k.Walk(V2.zero, dt * 6, false);
        }
        else if (phase == 1) { var k = mine[cur]; k.Walk(new V2(6.4f, 0), dt); if (k.p.x >= x0) { phase = 2; u = 0; x0 = k.p.x; x1 = Sx + start * 5.6f; Snd("step", .9f, .8f); Snd("whoosh", .5f); } }
        else if (phase == 2)
        {
            var k = mine[cur]; u += dt / (.42f + start * .22f); k.p.x = Mathf.Lerp(x0, x1, u); k.y = Mathf.Lerp(0, H, u) + Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI) * (.6f + start * .5f); k.Pose(-150, -150, -60, 60, 20); if (u >= 1)
            {
                bool far = x1 > front - .42f, near = x1 < Sx + .02f; if (far || near) { fall = true; phase = 3; u = 0; Snd("shut", .8f); Shake(.4f); Pop(near ? "못 올라탔다" : "앞에 부딪쳤다", V(k.p, 2.2f), Sky); Say(foe, "떨어졌다. 교대.", "우리 차례지?"); }
                else { sat.Add(x1); front = x1; float hit = .10f + start * .09f; power -= hit; Snd("shut", .7f, 1.2f); Shake(.3f); Pop("올라탔다", V(k.p, 2.2f), Yellow); Puff(V(k.p, 1.2f), C("#e6d2ac"), 7, 1.8f, .12f); k.y = H; k.Put(); k.Ride(14); cur++; wait = .55f; phase = 0; if (cur == 5) { phase = 4; wait = .4f; hold = 0; n.Big("버텨", .9f); Say(foe, "흔들어!", "다 떨어뜨려."); } }
            }
        }
        else if (phase == 3) { u += dt; var k = mine[cur]; k.y = Mathf.Max(0, k.y - dt * 4); k.tilt = Mathf.MoveTowards(k.tilt, 85, dt * 300); k.Put(); if (u > 1) End(false, $"{cur + 1}번째 애가 떨어졌다"); }
        else
        {
            hold += dt; n.Top($"버티기 {hold:0.0}"); if ((push -= dt) < 0) { push = R(.4f, .95f); tv += N(1.35f) * (1 + hold * .07f); } tv += (tilt * 2.5f + i.move.x * 5.2f) * dt; tv *= Mathf.Exp(-1.0f * dt); tilt += tv * dt; power -= dt * .052f; n.Gauge(.5f + tilt * .5f, .34f, .66f); for (int k = 0; k < 5; k++) { mine[k].tilt = 0; mine[k].r.rotation = Quaternion.Euler(tilt * 32, 90, 0); mine[k].r.position = new V3(sat[k], H - (1 - Mathf.Max(0, power)) * .1f, tilt * -.22f); mine[k].Ride(14 + Mathf.Sin(t * 9 + k) * 5); }
            if (Mathf.Abs(tilt) > 1) { Snd("shut", .9f); Shake(.5f); foreach (var k in mine) { k.y = 0; k.p.y = Mathf.Sign(tilt) * -.9f; k.tilt = 80; k.Put(); } End(false, $"{hold:0}초 버티다 다 같이 떨어짐"); } else if (power <= 0) { Snd("boom", .7f); Shake(.8f); foreach (var k in back) { k.y = -.2f; k.Pose(-150, -150, 60, 60, 88); } for (int k = 0; k < 5; k++) { mine[k].p.x = sat[k]; mine[k].y = .5f; mine[k].Pose(-160, -160, -60, -60, 0); } End(true, "말이 무너졌다"); }
        }
        foe.Walk(V2.zero, dt);
    }
    public override In Bot(float dt) { var i = new In(); if (phase == 0 && wait <= 0) return BotCharge(i, dt, () => Mathf.Clamp((front - .85f - Sx) / 5.6f + N(.035f), .05f, 1)); if (phase == 4) { float w = tilt + tv * .4f; i.move.x = Mathf.Abs(w) > .10f && !Luck(.4f) ? -Mathf.Sign(w) : 0; } return i; }
}

// 기계는 버릇대로 냄. 열에 여덟은 그대로 하고 둘은 아무거나
public class Mukjji : Game
{
    static readonly string[] Hand = { "묵", "찌", "빠" }; readonly Transform[] word = new Transform[3]; int medal = 5, phase, mine = -1, his, last = -1, lastMine = -1, habit, atk = -1, round, lose; float u, wheel, spinV; Kid pal; readonly Transform[] lampO = new Transform[12]; readonly Transform[] face = new Transform[3]; const int Goal = 16; int bet; bool told; readonly Transform[] btn = new Transform[3]; static readonly int[] Pay = { 2, 3, 2, 5, 2, 3, 2, 4, 2, 3, 2, 8 }; int stopAt; float glowT;
    static readonly string[] Tell = { "쟤 방금 낸 거 또 안 내더라.", "쟤 네가 낸 거 따라 내는 것 같은데.", "쟤 네가 방금 낸 거 이기는 걸로 내더라.", "쟤 공격할 때는 묵만 내더라." };
    public override void Make()
    {
        Yard("시장"); Cam(new V3(0, 1.95f, -5f), new V3(0, 1.62f, 0), 40); for (int k = 0; k < 3; k++) word[k] = Letter(Hand[k], new V3((k - 1) * .62f, 2.78f, -.05f), .34f, C("#7a4a12")); habit = rnd.Next(4); Box(new V3(0, 1.3f, .5f), new V3(2.3f, 2.6f, 1), C("#d8452f"), .1f); Box(new V3(0, 2.78f, .5f), new V3(2.4f, .42f, 1.05f), Yellow, .1f); Box(new V3(0, 1.62f, -.02f), new V3(1.95f, 1.62f, .08f), C("#26304f"), .04f); for (int k = 0; k < 12; k++) { float a = k * Mathf.PI / 6; lampO[k] = Ball(new V3(Mathf.Sin(a) * .74f, 1.62f + Mathf.Cos(a) * .68f, -.07f), .17f, C("#6a5a3a"), null, 1); }
        for (int k = 0; k < 3; k++) { face[k] = Fist(k); face[k].position = new V3(0, 1.62f, -.10f); btn[k] = Cyl(new V3((k - 1) * .56f, .58f, -.06f), .34f, .12f, k == 0 ? Sky : k == 1 ? Green : Pink); btn[k].localRotation = Quaternion.Euler(90, 0, 0); var m = Fist(k); m.localScale = V3.one * .26f; m.position = new V3((k - 1) * .56f, .58f, -.17f); } pal = new Kid(this, new V2(-1.9f, .1f), Green, Hair, 1.35f); pal.Face(new V2(0, -1.5f)); pal.Put(); Say(pal, "이거 어제 형이 다 털어 갔어.", "한 판만 해 봐.", "기계도 버릇이 있다니까."); Next();
    }
    Transform Fist(int k) { var o = Empty(V3.zero); if (k == 0) { Box(V3.zero, new V3(.46f, .42f, .16f), Skin, .10f, o); for (int j = 0; j < 4; j++) Box(new V3(-.16f + j * .107f, .04f, -.09f), new V3(.10f, .26f, .08f), C("#f6cfac"), .04f, o); } else if (k == 1) { Box(new V3(0, -.12f, 0), new V3(.40f, .34f, .16f), Skin, .09f, o); for (int s = -1; s <= 1; s += 2) Box(new V3(s * .12f, .20f, 0), new V3(.12f, .48f, .12f), C("#f6cfac"), .055f, o).localRotation = Quaternion.Euler(0, 0, -s * 14); } else { Box(new V3(0, -.12f, 0), new V3(.42f, .34f, .14f), Skin, .09f, o); for (int j = 0; j < 4; j++) Box(new V3(-.165f + j * .11f, .20f, 0), new V3(.095f, .44f, .11f), C("#f6cfac"), .045f, o).localRotation = Quaternion.Euler(0, 0, 7 - j * 5); Box(new V3(.27f, -.02f, 0), new V3(.10f, .30f, .11f), C("#f6cfac"), .045f, o).localRotation = Quaternion.Euler(0, 0, -42); } return o; }
    int Beat(int h) => (h + 2) % 3;     // h를 이기는 손. 묵(0)은 빠(2)한테 짐
    void Next() { phase = 0; u = 0; mine = -1; int g = habit; his = g == 0 ? (last < 0 ? rnd.Next(3) : (last + 1 + rnd.Next(2)) % 3) : g == 1 ? (lastMine < 0 ? rnd.Next(3) : lastMine) : g == 2 ? (lastMine < 0 ? rnd.Next(3) : Beat(lastMine)) : atk == 1 ? 0 : 1 + rnd.Next(2); if (Luck(.2f)) his = rnd.Next(3); }
    public override void Tick(float dt, In i)
    {
        n.Top(atk < 0 ? "먼저 이기면 공격" : atk == 0 ? "내 공격. 똑같으면 이김" : "기계 공격. 똑같으면 짐"); n.Left($"메달 {medal}\n<size=26>{Goal}개 모으면 이김</size>"); pal.Walk(V2.zero, dt); glowT -= dt; u += dt; float b = .50f;
        if (phase == 0)
        {
            int show = u < b * 3 ? (int)(u / .07f) % 3 : his; for (int k = 0; k < 3; k++) face[k].gameObject.SetActive(k == show); int was = (int)((u - dt) / b), now = (int)(u / b); if (now != was && now <= 3) Bip(now == 3 ? 880 : 440, now == 3 ? 880 : 440, .10f); for (int k = 0; k < 3; k++) word[k].localScale = V3.one * (now == k ? 1.2f : .85f);
            if (u < b * 3 + .16f) { if (i.l) mine = 0; if (i.d) mine = 1; if (i.r) mine = 2; if (i.l || i.d || i.r) Snd("click", .7f); } for (int k = 0; k < 3; k++) btn[k].localPosition = new V3((k - 1) * .56f, .58f, k == mine ? 0 : -.06f);
            if (u > b * 3 + .2f) { phase = 1; u = 0; Judge(); }
        }
        else if (phase == 1) { if (u > (bet == 0 ? .75f : 1.1f)) { if (bet > 0) { phase = 2; u = 0; stopAt = rnd.Next(12); wheel = 0; } else if (medal <= 0) End(false, "메달을 다 먹혔다"); else Next(); } }
        else { float len = 24 + stopAt; wheel = Mathf.Min(len, wheel + dt * Mathf.Lerp(26, 3, wheel / len)); if ((int)wheel != (int)(wheel - dt * 9)) Bip(700 + (int)wheel % 12 * 30, 700, .03f, .12f); if (wheel >= len) { int g = Pay[stopAt]; medal += g; Pop($"메달 {g}개", new V3(0, 2.4f, -.3f), Yellow); for (int k = 0; k < 3; k++) Snd("coin", .6f, 1 + k * .1f); Puff(new V3(0, .4f, -.3f), Yellow, 6 + g * 2, 2.2f, .09f); bet = 0; atk = -1; if (medal >= Goal) End(true, $"메달 {medal}개. 주머니가 처진다"); else { phase = 1; u = 0; if (g >= 5) Say(pal, "우와.", "나 하나만."); } } }
        if (!n.fast) for (int k = 0; k < 12; k++) Tint(lampO[k], phase == 2 ? ((int)wheel % 12 == k ? C("#fff0a0") : C("#6a5a3a")) : (k + (int)(t * 5)) % 4 == 0 ? Yellow : C("#6a5a3a"), 1);
    }
    void Judge()
    {
        round++; bet = 0; string r; if (mine < 0) { medal--; r = "늦게 냈다"; atk = -1; } else if (mine == his) { if (atk == 0) { bet = 1; r = "이겼다!"; Bip(500, 1500, .3f); Shake(.2f); } else if (atk == 1) { medal -= 3; atk = -1; lose++; r = "먹혔다"; Bip(400, 100, .4f); } else r = "다시"; } else if (mine == Beat(his)) { atk = 0; r = "내 공격"; } else { atk = 1; r = "기계 공격"; }
        Pop(r, new V3(0, 1.2f, -.4f), bet > 0 ? Yellow : Color.white); last = his; if (mine >= 0) lastMine = mine; if (!told && (lose >= 2 || round >= 9)) { told = true; Say(pal, Tell[habit]); }
    }
    bool bd; public override In Bot(float dt)
    {
        var i = new In(); if (phase != 0) { bd = false; return i; } if (bd || u < 1) return i; bd = true; int g = -1; if (told || Luck(.3f)) g = habit == 0 ? -1 : habit == 1 ? lastMine : habit == 2 ? (lastMine < 0 ? -1 : Beat(lastMine)) : atk == 1 ? 0 : -1; int c; if (g < 0) { c = habit == 0 && last >= 0 && told ? (atk == 1 ? last : (last + 1 + rnd.Next(2)) % 3) : rnd.Next(3); } else c = atk == 0 ? g : atk == 1 ? Beat(g) : Beat(g); i.l = c == 0; i.d = c == 1; i.r = c == 2; return i;
    }
}

// 술래가 깡통을 지킴. 부채꼴 안에 들어가면 들킴
public class Can : Field
{
    Kid me, tag; readonly List<Kid> caught = new List<Kid>(); V2 can = new V2(-.6f, 0), goal; int got, life = 3, mode; float seen, look, turnTo, wait, noise; Transform tin; Mesh cone; Transform coneO; V2 kv; float ky, kyv; V2 heard; const float Range = 4.6f, Half = 33; V2 startAt; const int Need = 2;
    public override void Make()
    {
        Yard("풀"); fw = 7.4f; fd = 4.6f; Cam(new V3(0, 11.6f, -9f), new V3(0, 0, -.2f), 41); V2[] at = { new V2(-4.6f, 2.2f), new V2(-3.9f, -2.2f), new V2(-1, 3.1f), new V2(1.6f, -2.7f), new V2(3, 1.5f), new V2(5.4f, -1.2f), new V2(5.2f, 3.4f) }; foreach (var a in at) { var p = a + new V2(R(-.5f, .5f), R(-.4f, .4f)); if (Luck(.5f)) { wall.Add(new Rect(p - V2.one * .42f, V2.one * .84f)); Tree(p, 1.15f); } else Block(p, new V2(R(1, 1.9f), R(.6f, .9f)), R(.9f, 1.2f), Any(C("#9a8f82"), C("#8a7a5c"), C("#a5a89a")), .25f); }
        Ring(V(can, .02f), 1.5f, .06f, White); tin = Empty(V3.zero); Cyl(new V3(0, .19f, 0), .26f, .38f, C("#c9ccd0"), tin); Cyl(new V3(0, .19f, 0), .268f, .2f, Red, tin); me = new Kid(this, startAt = new V2(6.7f, -3.8f), Red, Hair, 1.3f); Ring(new V3(0, .03f, 0), 1, .08f, Yellow, me.r); tag = new Kid(this, can + new V2(0, .9f), Blue, Hair, 1.45f); Color[] c = { Green, Pink }; for (int k = 0; k < 2; k++) { var q = new Kid(this, new V2(-6.9f, -1 + k * .9f), c[k], Hair, 1.3f, k == 1); q.yaw = 90; q.Put(); caught.Add(q); } cone = new Mesh(); cone.MarkDynamic(); coneO = Thing(cone, new Color(1, .85f, .35f, .34f), null, 2); goal = can; Say(caught[0], "빨리 차 줘.", "여기야, 여기."); Reset();
    }
    void Reset() { me.p = startAt = Any(new V2(6.7f, -3.8f), new V2(6.8f, 3.9f), new V2(6.9f, 0)); tag.p = can + new V2(0, .9f); mode = 0; seen = 0; kv = V2.zero; ky = 0; wait = .6f; heard = V2.zero; goal = can; }
    public override void Tick(float dt, In i)
    {
        n.Top($"{got} / {Need}번 참"); n.Left($"기회 {life}\n<size=26>해 지기까지 {Mathf.Max(0, 120 - t):0}</size>"); if (t > 120) { End(false, "해 졌다. 밥 먹으러 감"); return; } foreach (var k in caught) k.Walk(V2.zero, dt); wait -= dt;
        if (mode == 2) { kyv -= 9 * dt; ky = Mathf.Max(0, ky + kyv * dt); if (ky == 0) kyv = -kyv * .4f; var q = can2 + kv * dt; can2 = q; kv *= Mathf.Exp(-1.2f * dt); tin.position = V(can2, ky); tin.Rotate(400 * dt, 0, 300 * dt); foreach (var k in caught) { k.p += new V2(3, 0) * dt; k.Walk(new V2(2.6f, 0), dt); } if (wait < 0) { if (got >= Need) End(true, life == 3 ? "한 번도 안 들킴" : "잡힌 애들 다 풀려남"); else { for (int k = 0; k < caught.Count; k++) caught[k].p = new V2(-6.9f, -1 + k * .9f); Reset(); Say(tag, "이번엔 안 속아."); } } return; }
        if (mode == 3) { if (wait < 0) { if (life <= 0) End(false, $"깡통 {got}번 참"); else Reset(); } return; }
        tin.position = V(can); tin.rotation = Quaternion.identity; bool run = i.hold && i.move.magnitude > .3f; me.Walk(i.move * (run ? 3.9f : 2.2f), dt); me.p = Keep(me.p); if (run && (me.p - tag.p).magnitude < 3.6f) { heard = me.p; }
        // 술래. 깡통 둘레를 돌면서 두리번거림. 소리가 나면 그쪽을 봄
        if (mode == 0) { if ((goal - tag.p).magnitude < .3f) { look -= dt; tag.Walk(V2.zero, dt); tag.yaw = Mathf.MoveTowardsAngle(tag.yaw, turnTo, dt * 95); if (look < 0) { look = R(.8f, 1.9f); if (Luck(.45f)) turnTo = tag.yaw + R(-130, 130); else { goal = can + Turn(V2.right, R(0, 360)) * R(1.6f, 4.4f); if (!Free(goal, .4f)) goal = can; } } } else tag.Walk(Way(tag.p, goal) * 1.45f, dt); if (heard != V2.zero) { goal = tag.p; turnTo = Yaw(heard - tag.p); look = 1.1f; heard = V2.zero; tag.yaw = Mathf.MoveTowardsAngle(tag.yaw, turnTo, dt * 260); } tag.p = Keep(tag.p); tag.Put(); }
        var d = me.p - tag.p; bool see = d.magnitude < Range && (Mathf.Abs(Mathf.DeltaAngle(tag.yaw, Yaw(d))) < Half || d.magnitude < .8f) && Sees(tag.p, me.p); if (mode == 0) { seen = Mathf.Clamp01(seen + (see ? dt * (3.4f - d.magnitude * .35f) : -dt * 1.2f)); if (seen >= 1) { mode = 1; n.Big("찾았다", .8f); Snd("slap", .8f, .7f); Shake(.3f); Say(tag, "거기 있는 거 다 보여.", "찾았다. 나무 뒤."); } }
        if (mode == 1) { tag.Walk(Way(tag.p, can) * 3.25f, dt); tag.p = Keep(tag.p); if ((tag.p - can).magnitude < .5f) { life--; mode = 3; wait = 1.2f; Pop("깡통 밟았다", V(can, .8f), Sky); Snd("clack", .8f); return; } }
        if ((me.p - can).magnitude < .55f) { got++; mode = 2; wait = 1.9f; can2 = can; kv = (can - me.p).normalized * 7; kyv = 5; Snd("tin", .9f); Shake(.5f); n.Slow(.5f); Pop("깡", V(can, .9f), Yellow); me.Pose(40, -60, 20, -85); Say(caught[1], "나왔다.", "도망가."); if (mode == 1) Say(tag, "아 거의 다 왔는데."); return; }
        n.Right(seen > .05f ? $"들킴 {seen * 100:0}" : ""); if (!n.fast) Draw(mode == 1);
    }
    V2 can2; void Draw(bool red) { var v = new List<V3> { V3.zero }; var f = new List<int>(); for (int k = 0; k <= 26; k++) { var u = Turn(V2.up, -(tag.yaw - Half + k * Half * 2 / 26)); float l = Range; for (float q = .3f; q < Range; q += .18f) if (!Sees(tag.p + u * (q - .2f), tag.p + u * q) || !Clear(tag.p + u * q)) { l = q; break; } v.Add(V(u * l)); if (k > 0) f.AddRange(new[] { 0, k, k + 1 }); } cone.Clear(); cone.SetVertices(v); cone.SetTriangles(f, 0); cone.RecalculateBounds(); coneO.position = V(tag.p, .035f); Tint(coneO, red ? new Color(1, .3f, .2f, .4f) : new Color(1, .85f, .35f, .34f), 2); }
    bool Clear(V2 p) { foreach (var w in wall) if (w.Contains(p)) return false; return true; }
    // 술래가 딴 데 볼 때만 다음 자리로 감
    V2 bgo; public override In Bot(float dt) { var i = new In(); if (mode > 1) { bgo = V2.zero; return i; } var d = me.p - tag.p; float off = Mathf.Abs(Mathf.DeltaAngle(tag.yaw, Yaw(d))); float c = (can - me.p).magnitude; bool rush = c / 3.9f < (tag.p - can).magnitude / 3.25f + .05f; if (rush && mode < 2) { i.move = Way(me.p, can); i.hold = true; return i; } bool go = mode == 1 || c < 3.0f && off > 60 || off > 62 || d.magnitude > Range + .5f; if (!go && Sees(tag.p, me.p)) { var hide = wall.OrderBy(w => (w.center - me.p).magnitude).First(); var h = hide.center + (hide.center - tag.p).normalized * 1.0f; i.move = Way(me.p, h); if ((h - me.p).magnitude < .2f) i.move = V2.zero; return i; } if (!go) return i; i.move = Way(me.p, can); i.hold = mode == 1 || c < 2.6f; return i; }
}
