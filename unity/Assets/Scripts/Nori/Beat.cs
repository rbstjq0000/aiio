using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using V2 = UnityEngine.Vector2;
using V3 = UnityEngine.Vector3;

// 손맛 셋: 박자

// 박자 놀이 둘이 같이 쓰는 뼈대. 음 높낮이를 판마다 새로 지어서 노래가 매번 다름
public abstract class Tune : Game
{
    protected class Note { public float at; public int lane; public int done; public Transform o; } protected readonly List<Note> notes = new List<Note>(); protected float time = -2.2f, beat, life = 1, len; protected int combo, best, hit, seen; int step; int[] song; protected int lanes;
    protected void Compose(int lanes_, float bpm, int bars, Func<int, float> dense)
    {
        lanes = lanes_; beat = 60 / bpm; int[] scale = { 0, 2, 4, 7, 9, 12, 14, 16 }; song = new int[bars * 8]; int a = 2; var motif = new int[8]; for (int i = 0; i < 8; i++) motif[i] = rnd.Next(-2, 3);
        for (int b = 0; b < bars; b++) for (int i = 0; i < 8; i++) { a = Mathf.Clamp(a + (b % 4 == 3 ? rnd.Next(-2, 3) : motif[i]), 0, 7); song[b * 8 + i] = i % 2 == 1 && Luck(.5f) ? -1 : scale[a]; if (i == 7) a = 2 + b % 3; }
        int was = 0; for (int b = 0; b < bars; b++) for (int i = 0; i < 8; i++) { if (i % 2 == 1 ? !Luck(dense(b) - .55f) : !Luck(Mathf.Min(1, dense(b) + .35f))) continue; int l = rnd.Next(lanes); if (l == was && Luck(.6f)) l = (l + 1) % lanes; was = l; notes.Add(new Note { at = (b * 4 + i * .5f) * beat, lane = l }); } len = bars * 4 * beat;
    }
    protected abstract void Good(Note q, bool great); protected abstract void Bad(Note q);
    protected void Play(float dt, In i, params bool[] key)
    {
        time += dt; while (time >= step * beat / 2 && step < song.Length) { int s = song[step]; if (s >= 0) { float f = 330 * Mathf.Pow(2, s / 12f); Bip(f, f, .16f, .13f); } if (step % 4 == 0) Bip(82, 60, .10f, .3f); if (step % 4 == 2) Snd("click", .4f, 1.6f); step++; }
        for (int l = 0; l < lanes; l++) if (key[l])
        {
            var q = notes.Where(k => k.done == 0 && k.lane == l && Mathf.Abs(k.at - time) < .17f).OrderBy(k => Mathf.Abs(k.at - time)).FirstOrDefault(); if (q == null) { if (notes.Any(k => k.done == 0 && Mathf.Abs(k.at - time) < .3f)) { life -= .03f; combo = 0; } continue; }
            bool g = Mathf.Abs(q.at - time) < .075f; q.done = 1; hit++; seen++; combo++; best = Mathf.Max(best, combo); life = Mathf.Min(1, life + (g ? .022f : .01f)); score += g ? 100 : 50; Good(q, g);
        }
        foreach (var q in notes) if (q.done == 0 && time - q.at > .17f) { q.done = 2; seen++; combo = 0; life -= .075f; Bad(q); }
        n.Left($"기운 {Mathf.Max(0, life) * 100:0}"); n.Right($"{score}"); if (combo > 4) n.Top($"{combo}번 이어서"); else n.Top("");
        if (life <= 0) End(false, $"{seen}개 중에 {hit}개"); else if (time > len + 1) End(true, $"{notes.Count}개 중에 {hit}개. 제일 길게 {best}번");
    }
    readonly HashSet<Note> aimed = new HashSet<Note>(); readonly Dictionary<Note, float> err = new Dictionary<Note, float>();
    protected int BotLane() { foreach (var q in notes) { if (q.done != 0 || q.at - time > .3f || aimed.Contains(q)) continue; if (!err.TryGetValue(q, out var e)) err[q] = e = N(.055f) + (Luck(.05f) ? .3f : 0); if (time >= q.at + e) { aimed.Add(q); return q.lane; } } return -1; }
}

public class Gomujul : Tune
{
    Kid me; readonly Kid[] hold = new Kid[2]; Transform[] band; int level; float jump = 1, side, bh, bh0; Transform[] pad = new Transform[3]; static readonly string[] Up = { "발목", "무릎", "허리", "어깨" }; static readonly float[] High = { .14f, .38f, .62f, .92f }; static readonly float[] LaneX = { -.75f, .75f, 0 };
    public override void Make()
    {
        Yard("골목"); Compose(3, R(112, 126), 16, b => .35f + b / 4 * .13f); Cam(new V3(0, 3.1f, -5.2f), new V3(0, .45f, .3f), 42); me = new Kid(this, V2.zero, Red, Hair, 1.2f); for (int k = 0; k < 2; k++) { hold[k] = new Kid(this, new V2(k == 0 ? -2.7f : 2.7f, .3f), k == 0 ? Pink : Sky, Hair, 1.25f, true); hold[k].yaw = k == 0 ? 90 : -90; hold[k].Put(); }
        band = new[] { Rod(V3.zero, V3.up, .035f, Dark, null), Rod(V3.zero, V3.up, .035f, Dark, null) }; Color[] c = { C("#f2a53a"), C("#4f9ad0"), C("#e06a86") }; for (int l = 0; l < 3; l++) { pad[l] = Ring(new V3(LaneX[l], .02f, -1.1f), .62f, .07f, c[l]); foreach (var q in notes.Where(q => q.lane == l)) { q.o = Empty(V3.zero); Cyl(V3.zero, .56f, .07f, c[l], q.o); Letter(l == 0 ? "A" : l == 1 ? "D" : "Space", new V3(0, .05f, 0), l == 2 ? .17f : .34f, White, 60, q.o); q.o.gameObject.SetActive(false); } } bh = High[0];
    }
    protected override void Good(Note q, bool g) { jump = 0; side = q.lane == 0 ? -1 : q.lane == 1 ? 1 : 0; Snd("step", .5f, 1.2f); Puff(new V3(LaneX[q.lane], .1f, -1.1f), White, g ? 8 : 4, 1.5f, .08f); if (g) Pop("좋다", new V3(LaneX[q.lane], .5f, -1.1f), Yellow); q.o.gameObject.SetActive(false); }
    protected override void Bad(Note q) { q.o.gameObject.SetActive(false); Shake(.2f); Snd("wood", .5f, .6f); Pop("걸렸다", me.head.position, Sky); if (Luck(.3f)) Say(hold[0], "줄 밟았다.", "야 걸렸어."); }
    public override void Tick(float dt, In i)
    {
        int lv = Mathf.Clamp((int)(time / (len / 4)), 0, 3); if (time > 0 && lv != level) { level = lv; n.Big(Up[lv], .9f); Say(hold[1], $"다음 {Up[lv]}.", "더 올려."); } bh = Mathf.MoveTowards(bh, High[level], dt * .8f); Play(dt, i, i.l, i.r, i.down);
        jump = Mathf.Min(1, jump + dt / (beat * .8f)); float z = Mathf.Sin(jump * Mathf.PI); me.y = z * (.25f + bh * .8f); me.p.x = Mathf.Lerp(me.p.x, side * .45f, 1 - Mathf.Exp(-14 * dt)); me.Pose(-40 * z, -40 * z, side <= 0 ? -70 * z : 20 * z, side >= 0 ? -70 * z : 20 * z);
        for (int k = 0; k < 2; k++) { float a = k == 0 ? .16f : .46f; Span(band[k], new V3(-2.7f, bh, a), new V3(2.7f, bh, a)); hold[k].Walk(V2.zero, dt); }
        foreach (var q in notes) if (q.done == 0) { float d = q.at - time; bool on = d < 1.7f; if (q.o.gameObject.activeSelf != on) q.o.gameObject.SetActive(on); if (on) q.o.position = new V3(LaneX[q.lane], .05f, -1.1f + d * 3.4f); }
        for (int l = 0; l < 3; l++) pad[l].localScale = V3.one * (1 + .06f * Mathf.Cos(time / beat * 2 * Mathf.PI));
    }
    public override In Bot(float dt) { var i = new In(); int l = BotLane(); i.l = l == 0; i.r = l == 1; i.hold = l == 2; return i; }
}

public class Dance : Tune
{
    Kid me; readonly Transform[] pad = new Transform[4]; readonly float[] lit = new float[4]; static readonly V2[] Dir = { V2.left, V2.down, V2.up, V2.right }; static readonly Color[] Cs = { C("#ef5a7a"), C("#4fb7e8"), C("#f6c945"), C("#7ad07f") }; const float Line = 3.35f; readonly List<Transform> lamp = new List<Transform>();
    public override void Make()
    {
        Yard("시내"); Compose(4, R(118, 142), 18, b => .30f + b * .030f); Cam(new V3(0, 2.5f, -7.6f), new V3(0, 1.95f, 0), 40); Box(new V3(0, .1f, 0), new V3(2.6f, .2f, 2.6f), C("#3a3f55"), .06f); Box(new V3(0, 2.3f, 1.9f), new V3(4.2f, 4.6f, .3f), C("#232a4a"), .1f); for (int k = -1; k <= 1; k += 2) { Box(new V3(k * 2.35f, 2.3f, 1.7f), new V3(.5f, 4.7f, .6f), C("#e0567a"), .1f); for (int j = 0; j < 6; j++) lamp.Add(Ball(new V3(k * 2.35f, .6f + j * .72f, 1.38f), .24f, Yellow, null, 1)); }
        for (int l = 0; l < 4; l++) { pad[l] = Box(V(Dir[l] * .82f, .21f), new V3(.76f, .05f, .76f), Cs[l] * .6f, .04f); var a = Arrow(l, Color.Lerp(Cs[l], Color.white, .75f), 2); a.position = new V3((l - 1.5f) * .82f, Line, 1.55f); foreach (var q in notes.Where(q => q.lane == l)) { q.o = Arrow(l, Cs[l], 1); q.o.gameObject.SetActive(false); } }
        me = new Kid(this, V2.zero, Red, Hair, 1.15f); me.y = .22f; me.Put();
    }
    Transform Arrow(int l, Color c, int kind) { var o = Empty(V3.zero); if (kind == 2) c.a = .45f; for (int k = -1; k <= 1; k += 2) Box(new V3(k * .115f, .10f, 0), new V3(.16f, .44f, .05f), c, .04f, o, kind).localRotation = Quaternion.Euler(0, 0, k * 45); Box(new V3(0, -.10f, 0), new V3(.16f, .42f, .05f), c, .04f, o, kind); o.localRotation = Quaternion.Euler(0, 0, l == 0 ? 90 : l == 1 ? 180 : l == 2 ? 0 : -90); return o; }
    protected override void Good(Note q, bool g) { q.o.gameObject.SetActive(false); Puff(new V3((q.lane - 1.5f) * .82f, Line, 1.4f), Cs[q.lane], g ? 10 : 5, 2, .1f, .35f); Pop(g ? "딱" : "휴", new V3((q.lane - 1.5f) * .82f, Line, 1.4f), g ? Yellow : Color.white); }
    protected override void Bad(Note q) { q.o.gameObject.SetActive(false); Pop("놓침", new V3((q.lane - 1.5f) * .82f, Line, 1.4f), Sky); }
    public override void Tick(float dt, In i)
    {
        bool[] k = { i.l, i.d, i.u, i.r }; Play(dt, i, k); for (int l = 0; l < 4; l++) { if (k[l]) { lit[l] = 1; me.p = Dir[l] * .5f; Snd("step", .5f); } lit[l] = Mathf.MoveTowards(lit[l], 0, dt * 4); if (!n.fast) Tint(pad[l], Color.Lerp(Cs[l] * .6f, Color.white, Mathf.Round(lit[l] * 6) / 8)); }
        me.p = V2.Lerp(me.p, V2.zero, dt * 5); float b = Mathf.Abs(Mathf.Sin(time / beat * Mathf.PI)); me.y = .22f + b * .07f; me.Pose(-30 - 60 * lit[0] - 80 * lit[2], -30 - 60 * lit[3] - 80 * lit[2], -40 * lit[0], -40 * lit[3]); if (!n.fast) for (int j = 0; j < lamp.Count; j++) Tint(lamp[j], (j + (int)(time / beat * 2) + 100) % 3 == 0 ? Yellow : C("#7a3a52"), 1);
        foreach (var q in notes) if (q.done == 0) { float d = q.at - time; bool on = d < 1.5f; if (q.o.gameObject.activeSelf != on) q.o.gameObject.SetActive(on); if (on) q.o.position = new V3((q.lane - 1.5f) * .82f, Line - d * 2.4f, 1.5f); }
    }
    public override In Bot(float dt) { var i = new In(); int l = BotLane(); i.l = l == 0; i.d = l == 1; i.u = l == 2; i.r = l == 3; return i; }
}

// 줄이 발밑을 지날 때 떠 있어야 함. 노래가 가끔 시킴
public class Rope : Game
{
    Kid me; readonly Kid[] turnr = new Kid[2]; readonly Transform[] seg = new Transform[18]; float ph = Mathf.PI, sp = 3.6f, want = 3.6f, air, vy, y, order, spin; int count, chance = 3, cmd, next = 5; float stop = 1.4f; const int Goal = 30; float bend;
    static readonly string[] Cmd = { "", "땅을 짚어라", "뒤로 돌아라" };
    public override void Make() { Yard("흙"); Cam(new V3(0, 2.3f, -6), new V3(0, 1.05f, 0), 42); me = new Kid(this, V2.zero, Red, Hair, 1.2f); for (int k = 0; k < 2; k++) { turnr[k] = new Kid(this, new V2(k == 0 ? -2.9f : 2.9f, 0), k == 0 ? Green : Pink, Hair, 1.3f, k == 1); turnr[k].yaw = k == 0 ? 90 : -90; turnr[k].Put(); } for (int i = 0; i < seg.Length; i++) seg[i] = Rod(V3.zero, V3.up, .06f, C("#e8d9b0")); me.yaw = 180; Say(turnr[0], "하나, 둘, 셋.", "들어와.", "빨리 돌린다."); }
    V3 At(float u, float a) { float r = Mathf.Sin(u * Mathf.PI) * 1.02f; r = Mathf.Pow(Mathf.Max(0, r), .75f); return new V3(Mathf.Lerp(-2.55f, 2.55f, u), 1.02f - Mathf.Cos(a) * r * .98f, Mathf.Sin(a) * r * .9f); }
    public override void Tick(float dt, In i)
    {
        n.Top($"{count} / {Goal}"); n.Left($"기회 {chance}"); if (stop > 0) { stop -= dt; if (stop <= 0) { ph = Mathf.PI; } }
        else
        {
            sp = Mathf.MoveTowards(sp, want, dt * 1.6f); float was = ph; ph += sp * dt; if (ph > 2 * Mathf.PI)
            {
                ph -= 2 * Mathf.PI; Snd("whoosh", .25f, .7f + sp * .08f); Snd("click", .5f, .8f);
                if (y < .07f) { Miss("걸렸다"); return; }
                count++; Bip(440 + count % 8 * 40, 440 + count % 8 * 40, .06f, .1f); if (count >= Goal) { End(true, chance == 3 ? "한 번도 안 걸림" : $"{Goal}개 채움"); return; }
                if (cmd > 0) { if (order <= 0) { Miss(cmd == 1 ? "안 짚었다" : "안 돌았다"); return; } }
                if (cmd == 0 && --next <= 0) { cmd = rnd.Next(1, 3); order = 2.2f * 2 * Mathf.PI / sp; n.Big(Cmd[cmd], 1.2f); next = rnd.Next(3, 6); } if (count % 7 == 0) { want = Luck(.3f) ? R(3.4f, 4) : Mathf.Min(7.2f, 3.6f + count * .11f + R(0, .7f)); if (want > sp + .5f) Say(turnr[1], "빨리빨리.", "더 빨리."); }
            }
        }
        if (cmd > 0) { order -= dt; if (cmd == 1 && i.d || cmd == 2 && (i.l || i.r)) { if (cmd == 1) bend = 1; else spin = 360; cmd = 0; Snd("step", .7f); Pop("옳지", me.head.position, Yellow); } }
        if (i.down && y <= 0) { vy = 3.05f; Snd("step", .5f); } vy -= 13.5f * dt; y = Mathf.Max(0, y + vy * dt); if (y == 0) vy = Mathf.Max(vy, 0) * (i.down ? 1 : 0); bend = Mathf.MoveTowards(bend, 0, dt * 3); float ds = Mathf.Min(spin, dt * 1100); spin -= ds; me.yaw += ds; me.y = y; me.Pose(-20 - y * 120, -20 - y * 120, -y * 90, -y * 60, bend * 70);
        for (int k = 0; k < 2; k++) turnr[k].Pose(k == 1 ? -60 + Mathf.Cos(ph) * 40 : 0, k == 0 ? -60 + Mathf.Cos(ph) * 40 : 0); if (!n.fast) for (int k = 0; k < seg.Length; k++) Span(seg[k], At(k / (float)seg.Length, ph), At((k + 1f) / seg.Length, ph));
    }
    void Miss(string s) { chance--; Pop(s, me.head.position, Sky); Shake(.3f); Snd("wood", .7f, .6f); cmd = 0; order = 0; stop = 1.3f; ph = Mathf.PI; want = Mathf.Max(3.4f, want - .8f); if (chance <= 0) End(false, $"{count}개에서 걸렸다"); else Say(turnr[rnd.Next(2)], "걸렸다.", "다시, 다시.", "발 들어."); }
    float be = .16f; public override In Bot(float dt) { var i = new In(); if (stop > 0) return i; float left = (2 * Mathf.PI - ph) / sp; if (left < be && y <= 0) { i.hold = true; } else if (left > .4f) be = .17f + N(.075f); if (cmd > 0 && Luck(.035f)) { i.d = cmd == 1; i.l = cmd == 2; } return i; }
}

public class Jegi : Game
{
    Kid me, foe; Transform jegi; V2 p, v; int count, best, chance = 3, goal; float kick = 1, wait = 1.2f, wind; bool up, right;
    public override void Make() { Yard("시장"); Cam(new V3(0, 2.2f, -6.2f), new V3(0, 1.75f, 0), 42); goal = rnd.Next(12, 18); me = new Kid(this, V2.zero, Red, Hair, 1.3f); me.yaw = 180; foe = new Kid(this, new V2(2.7f, 1.3f), Yellow, Hair, 1.3f); foe.yaw = 200; foe.Put(); jegi = Empty(V3.zero); Cyl(new V3(0, -.05f, 0), .15f, .05f, C("#c7c9cc"), jegi); Color[] c = { Red, Yellow, Green, Blue, White }; for (int k = 0; k < 10; k++) { var q = Empty(V3.zero, jegi); q.localRotation = Quaternion.Euler(R(18, 38), k * 36, 0); Box(new V3(0, .16f, 0), new V3(.05f, .34f, .012f), c[k % 5], .004f, q); } Say(foe, $"나 {goal}개.", $"{goal}개 넘으면 내가 하드 산다."); Serve(); }
    void Serve() { p = new V2(me.p.x, 2.1f); v = new V2(0, 1.6f); count = 0; up = false; wait = .9f; wind = R(-.25f, .25f); }
    public override void Tick(float dt, In i)
    {
        n.Top($"{count}개"); n.Left($"덕배 {goal}개\n내 기록 {best}개"); n.Right($"기회 {chance}"); foe.Walk(V2.zero, dt); wait -= dt; me.p.x = Mathf.Clamp(me.p.x + i.move.x * 2.9f * dt, -2.6f, 2.6f); kick = Mathf.Min(1, kick + dt / .26f); if (wait > 0) { jegi.position = new V3(p.x, p.y, -.25f); Legs(i); return; }
        v.y -= 5.6f * dt; v *= Mathf.Exp(-.25f * dt); v.x += wind * dt * (count > 5 ? 1 : 0); p += v * dt;
        if (i.down && kick >= 1)
        {
            kick = 0; right = p.x > me.p.x; float dx = p.x - me.p.x, dy = p.y - .42f; if (Mathf.Abs(dx) < .52f && Mathf.Abs(dy) < .40f && v.y < .5f)
            {
                count++; score = count; best = Mathf.Max(best, count); bool good = Mathf.Abs(dy) < .16f && Mathf.Abs(dx) < .30f; v = new V2(dx * 1.7f + N(good ? .12f : .55f), good ? 4.5f : R(3.4f, 4.9f)); Snd("clack", .5f, 1.5f); Puff(new V3(p.x, p.y, -.25f), White, good ? 6 : 3, 1.2f, .06f, .3f); if (good) Pop("착", new V3(p.x, p.y, -.3f), Yellow); if (count == goal + 1) { n.Big("덕배 넘었다", 1); Say(foe, "세다가 까먹은 거 아니야?", "두 발로 찬 거 아니야?"); } if (count >= goal + 5) { End(true, $"{count}개. 덕배가 하드 사러 감"); return; }
            }
            else Snd("whoosh", .3f);
        }
        jegi.position = new V3(p.x, p.y, -.25f); jegi.rotation = Quaternion.Euler(v.y > 0 ? 160 * Mathf.Clamp01(v.y / 3) : 0, t * 260, -v.x * 14); Legs(i);
        if (p.y < .06f || Mathf.Abs(p.x) > 3.4f) { Snd("wood", .5f, 1.2f); chance--; Pop($"{count}개", new V3(p.x, .5f, 0), Sky); if (best > goal) End(true, $"{best}개. 덕배가 하드 사러 감"); else if (chance == 0) End(false, $"{best}개. 덕배는 {goal}개"); else { if (count < 4) Say(foe, "신발 벗고 해 봐.", "눈 감고도 하겠다."); Serve(); } }
    }
    void Legs(In i) { float z = Mathf.Sin(kick * Mathf.PI); me.Walk(new V2(i.move.x, 0) * 2, 0, false); me.yaw = 180; me.Pose(-30 * z, -30 * z, right ? 0 : 0, 0); int k = right ? 0 : 1; me.leg[k].localRotation = Quaternion.Euler(-50 * z, 0, (k == 0 ? -1 : 1) * -55 * z); }
    float by = .42f; public override In Bot(float dt) { var i = new In(); float d = p.x + v.x * .2f - me.p.x; if (Mathf.Abs(d) > .10f) i.move.x = Mathf.Clamp(d * 5, -1, 1); if (wait < 0 && v.y < 0 && p.y < by && kick >= 1) { i.hold = true; by = .43f + N(.13f); } return i; }
}
