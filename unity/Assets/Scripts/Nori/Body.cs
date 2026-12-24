using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using V2 = UnityEngine.Vector2;
using V3 = UnityEngine.Vector3;

// 손맛 여섯, 일곱: 몸으로, 기계

public class Penalty : Game
{
    Kid me, foe; Transform ball, cross; int shot, phase, dive, real, guess = -9; readonly int[] goal = new int[2]; float u, wait = .7f, sway, p; V2 aim, land; V3 b0; readonly int[] habit = new int[3]; bool save, kick = true, faked; const float Gw = 2.7f, Gh = 1.9f, Gz = 6; float leanT; int lastDive;
    public override void Make() { Yard("흙"); Color c = C("#f2efe6"); Rod(new V3(-Gw, 0, Gz), new V3(-Gw, Gh + .1f, Gz), .12f, c); Rod(new V3(Gw, 0, Gz), new V3(Gw, Gh + .1f, Gz), .12f, c); Rod(new V3(-Gw, Gh + .1f, Gz), new V3(Gw, Gh + .1f, Gz), .12f, c); for (int i = -9; i <= 9; i++) Rod(new V3(i * .3f, 0, Gz + 1), new V3(i * .3f, Gh, Gz + .6f), .018f, c); for (int i = 0; i < 7; i++) Rod(new V3(-Gw, i * .3f, Gz + 1 - i * .06f), new V3(Gw, i * .3f, Gz + 1 - i * .06f), .018f, c); ball = Ball(V3.zero, .30f, White); for (int i = 0; i < 6; i++) { var d = new[] { V3.up, V3.down, V3.left, V3.right, V3.forward, V3.back }[i]; Ball(d * .36f, .34f, Dark, ball); } wallZ = Gz; me = new Kid(this, V2.zero, Red, Hair, 1.25f); foe = new Kid(this, V2.zero, Yellow, Hair, 1.35f); cross = Ring(V3.zero, .5f, .07f, new Color(1, .85f, .2f, .95f)); cross.rotation = Quaternion.Euler(-90, 0, 0); Turn_(); Say(foe, "못 막을걸.", "강슛 없기다.", "공 차면 네가 주워 와."); }
    void Turn_() { phase = 0; u = 0; wait = .8f; guess = -9; faked = false; save = false; ball.position = b0 = new V3(0, .15f, kick ? 0 : 0); if (kick) { me.p = new V2(-1.5f, -.9f); me.yaw = 40; foe.p = new V2(0, Gz - .3f); foe.yaw = 180; Cam(new V3(.5f, 2.7f, -5.6f), new V3(.1f, .45f, 3), 42); } else { foe.p = new V2(-.5f, -2.2f); foe.yaw = 0; me.p = new V2(0, Gz - .3f); me.yaw = 180; Cam(new V3(0, 2.0f, Gz + 3.4f), new V3(0, .85f, 0), 46); real = rnd.Next(-1, 2); } me.y = foe.y = me.tilt = foe.tilt = 0; me.Pose(0, 0); foe.Pose(0, 0); cross.gameObject.SetActive(kick); }
    public override void Tick(float dt, In i)
    {
        n.Top($"나 {goal[0]} : {goal[1]} 덕배"); n.Left(kick ? "차기" : "막기"); n.Right($"{Mathf.Min(5, shot / 2 + 1)} / 5"); wait -= dt;
        if (kick)
        {
            if (phase == 0)
            {
                var ray = new V2(i.wall.x, i.wall.y); sway += dt * (chOn ? 5.5f : 2); aim = new V2(Mathf.Clamp(ray.x, -3, 3), Mathf.Clamp(ray.y, .15f, 2.2f)) + new V2(Mathf.Sin(sway), Mathf.Cos(sway * 1.3f)) * (chOn ? .15f + ch * .16f : .08f); cross.position = new V3(aim.x, aim.y, Gz - .05f); foe.p.x = Mathf.Sin(t * 1.6f) * .35f; foe.Walk(V2.zero, dt);
                if (Charge(i, dt, .8f, .62f, .86f, out p) && wait < 0) { phase = 1; u = 0; int side = aim.x < -.7f ? -1 : aim.x > .7f ? 1 : 0; int hot = Array.IndexOf(habit, habit.Max()) - 1; dive = habit.Sum() > 1 && Luck(.56f) ? hot : rnd.Next(-1, 2); habit[side + 1]++; land = aim; if (p > .86f) land.y += (p - .86f) * 9; }
            }
            else if (phase == 1) { u += dt / .25f; me.p = V2.Lerp(new V2(-1.5f, -.9f), new V2(-.24f, -.25f), u); me.Walk(new V2(3, 2.4f), dt, false); me.yaw = 40; me.Put(); if (u >= 1) { phase = 2; u = 0; Snd("kick", .9f); me.Pose(40, -40, 0, -75); } }
            else if (phase == 2)
            {
                float time = Mathf.Lerp(.85f, .42f, Mathf.Clamp01(p / .8f)); u += dt / time; ball.position = V3.Lerp(b0, new V3(land.x, land.y, Gz), u) + V3.up * Mathf.Sin(u * Mathf.PI) * .35f * (1 - p * .5f); ball.Rotate(900 * dt, 0, 0); float gk = Mathf.Clamp01((u * time - .13f) / .38f); foe.p.x = Mathf.Lerp(foe.p.x, dive * 1.55f, gk * .22f + .02f); foe.tilt = -dive * 62 * gk; foe.y = Mathf.Sin(gk * Mathf.PI * .6f) * (dive == 0 ? .35f : .30f); foe.Pose(-160, -160);
                if (u >= 1) { bool inn = Mathf.Abs(land.x) < Gw - .1f && land.y < Gh; float reach = (new V2(foe.p.x + dive * .55f, foe.y + (dive == 0 ? .95f : .75f)) - land).magnitude; save = inn && reach < (dive == 0 ? .95f : 1.08f); Done(inn && !save, !inn ? (land.y >= Gh ? "넘어갔다" : "빗나갔다") : save ? "막혔다" : "골"); }
            }
        }
        else
        {
            if (phase == 0) { me.Walk(V2.zero, dt); if (wait < 0) { phase = 1; u = 0; wait = R(.75f, 1.05f); leanT = wait; } }
            else if (phase == 1)
            {
                u += dt / leanT; foe.p = V2.Lerp(new V2(-.5f, -2.2f), new V2(-.2f, -.3f), u); foe.Walk(new V2(0, 3), dt, false); foe.yaw = Mathf.Lerp(0, real * 34, Mathf.InverseLerp(.30f, .75f, u)); foe.tilt = -real * 15 * Mathf.InverseLerp(.35f, .8f, u); foe.Put(); Read(i); if (guess > -9 && u < .45f && !faked) { faked = true; if (Luck(.75f)) { do real = rnd.Next(-1, 2); while (real == guess); } } if (u >= 1) { phase = 2; u = 0; foe.tilt = 0; foe.Pose(40, -40, 0, -75); Snd("kick", .9f); land = new V2(real * R(1.5f, 2.35f), R(.3f, 1.6f)); if (real == 0) land.x = R(-.4f, .4f); if (Luck(.07f)) land.y = 2.7f; }
            }
            else if (phase == 2)
            {
                u += dt / .52f; ball.position = V3.Lerp(b0, new V3(land.x, land.y, Gz - .3f), u) + V3.up * Mathf.Sin(u * Mathf.PI) * .3f; ball.Rotate(900 * dt, 0, 0); if (u < .42f) Read(i); int g = guess == -9 ? 0 : guess; me.p.x = Mathf.Lerp(me.p.x, g * 1.5f, 1 - Mathf.Exp(-9 * dt)); me.tilt = Mathf.MoveTowards(me.tilt, g * 60, dt * 330); me.y = Mathf.Sin(u * Mathf.PI * .6f) * .3f; me.yaw = 180; me.Pose(-160, -160);
                if (u >= 1) { bool inn = land.y < Gh; save = inn && guess == real; Done(inn && !save, !inn ? "넘어갔다" : save ? "막았다" : "먹혔다"); }
            }
        }
        if (phase == 3) { if (save) ball.position += new V3(0, -1.2f, kick ? -4 : -4) * dt; else ball.position = new V3(ball.position.x, Mathf.Max(.15f, ball.position.y - 2.4f * dt), Mathf.Min(Gz + (land.y < Gh ? .8f : 9), ball.position.z + 5 * dt)); if (wait < 0) Next(); }
    }
    void Read(In i) { if (guess > -9) return; if (i.l) guess = 1; else if (i.r) guess = -1; else if (i.d || i.u) guess = 0; }   // 골대 쪽에서 봐서 왼쪽이 +x
    void Done(bool g, string s) { phase = 3; wait = 1.25f; int k = kick ? 0 : 1; if (g) goal[k]++; bool nice = g == kick; Pop(s, ball.position + V3.up * .5f, nice ? Yellow : Sky); if (save) Snd("slap", .9f, .8f); Shake(nice ? .35f : .15f); if (g) { Puff(ball.position, White, 10, 2.4f, .1f); Bip(kick ? 520 : 400, kick ? 1040 : 160, .3f); } if (kick && g) Say(foe, "아 미끄러웠어.", "왼발이냐?"); else if (!kick && g) Say(foe, "골.", "봤냐, 봤냐.", "그쪽 아니지롱."); }
    void Next() { shot++; int left0 = Mathf.Max(0, 5 - (shot + 1) / 2), left1 = Mathf.Max(0, 5 - shot / 2); bool end = shot < 10 ? goal[0] > goal[1] + left1 || goal[1] > goal[0] + left0 : shot % 2 == 0 && goal[0] != goal[1]; if (end) { End(goal[0] > goal[1], $"{goal[0]}대 {goal[1]}"); return; } kick = !kick; Turn_(); }
    V2 bAim; bool bset; float bre; public override In Bot(float dt)
    {
        var i = new In(); if (kick) { if (phase != 0) { bset = false; return i; } if (!bset) { bset = true; bAim = new V2(Any(-1, 1, 1, -1, 0) * R(1.4f, 2.4f), R(.4f, 1.6f)); } i.wall = new V3(bAim.x, bAim.y, Gz); return wait < 0 ? BotCharge(i, dt, () => R(.6f, .92f)) : i; }
        if (phase == 0) bre = R(.62f, 1.05f); if (phase == 1 && u > bre || phase == 2 && u > .15f) { int g = Luck(.62f) ? real : rnd.Next(-1, 2); i.l = g == 1; i.r = g == -1; i.d = g == 0; } return i;
    }
}

public class Water : Field
{
    class Wet { public Kid k; public float wet, tank = 1, cool, think; public V2 go; public bool dead; public Transform gun; } readonly List<Wet> foe = new List<Wet>(); Wet me; class Drop { public V2 p, v; public float y, vy, t; public bool mine; public Transform o; } readonly List<Drop> drops = new List<Drop>(); readonly List<V2> tub = new List<V2>(); float hum;
    public override void Make()
    {
        Yard("모래"); fw = 6.8f; fd = 4.2f; Cam(new V3(0, 10.6f, -8.6f), new V3(0, 0, -.2f), 41); Block(new V2(-3, .8f), new V2(1.4f, .7f), .8f, C("#c98a4a")); Block(new V2(2.6f, -1.2f), new V2(.8f, 1.6f), .8f, C("#8b8a88"), .3f); Block(new V2(1, 2.6f), new V2(1.7f, .6f), .7f, C("#4f93c0")); Block(new V2(-.6f, -2.2f), new V2(1.2f, .7f), .7f, C("#8b8a88"), .3f); foreach (var p in new[] { new V2(-5.8f, -3.2f), new V2(5.9f, 3.2f), new V2(0, .4f) }) { tub.Add(p); Thing(Lathe(28, .42f, 0, .55f, .5f, .60f, .5f, .56f, .42f, .50f, .40f), C("#3f7fc0"), null).position = V(p); Spot(V(p, .42f), .98f, C("#9adcec")); } me = Mk_(new V2(-6, 0), Red, 0); Ring(new V3(0, .03f, 0), 1, .08f, Yellow, me.k.r); Color[] c = { Yellow, Green, Pink }; for (int i = 0; i < 3; i++) foe.Add(Mk_(new V2(5.6f, 2.6f - i * 2.6f), c[i], i)); Say(foe[0].k, "눈에 쏘기 없기.", "다 덤벼.", "너 옷 젖으면 혼나지?");
    }
    Wet Mk_(V2 p, Color c, int i) { var w = new Wet { k = new Kid(this, p, c, Hair, 1.35f, i == 2), think = R(0, 1) }; w.gun = Empty(new V3(.2f, .58f, .28f), w.k.r); Box(new V3(0, 0, .1f), new V3(.11f, .13f, .42f), C("#f0e050"), .04f, w.gun); Box(new V3(0, .12f, .02f), new V3(.13f, .14f, .22f), C("#5fd0e0"), .05f, w.gun); return w; }
    void Shoot(Wet w, V2 to, float miss, float dt) { if (w.tank <= 0 || (w.cool -= dt) > 0) return; w.cool = .085f; w.tank -= .0165f; var d = Turn((to - w.k.p).normalized, N(miss)); drops.Add(new Drop { p = w.k.p + d * .55f, v = d * R(8.2f, 9.4f), y = .62f, vy = 1.2f, mine = w == me, o = n.fast ? null : Ball(V3.zero, R(.11f, .17f), C("#a9e6f4"), null, 1) }); if (w == me && (hum -= dt * 6) < 0) { hum = .5f; Snd("rustle", .16f, 2.1f); } }
    void Fill(Wet w, float dt) { foreach (var q in tub) if ((q - w.k.p).magnitude < 1.05f && w.tank < 1) { w.tank = Mathf.Min(1, w.tank + dt * .75f); if (w == me && Luck(dt * 9)) Snd("splash", .25f, 1.4f); } }
    public override void Tick(float dt, In i)
    {
        n.Left($"젖음 {me.wet * 100:0}\n물 {Mathf.Max(0, me.tank) * 100:0}"); n.Right($"남은 애 {foe.Count(f => !f.dead)}"); n.Top(me.tank <= 0 ? "물이 없다. 양동이로" : ""); me.k.Walk(i.move * 3.1f, dt); me.k.p = Keep(me.k.p); var a = XZ(i.aim); if ((a - me.k.p).magnitude > .2f) me.k.yaw = Yaw(a - me.k.p); if (i.hold) Shoot(me, a, 2.2f, dt); Fill(me, dt);
        foreach (var f in foe)
        {
            if (f.dead) { f.k.Pose(-20, -20, -80, -80, -8); continue; } var d = me.k.p - f.k.p; float l = d.magnitude; f.think -= dt; bool dry = f.tank < .06f || f.tank < .7f && tub.Any(q => (q - f.k.p).magnitude < 1.1f); if (dry) { var q = tub.OrderBy(z => (z - f.k.p).magnitude).First(); f.go = q + (f.k.p - q).normalized * .8f; } else if (f.think < 0 || (f.go - f.k.p).magnitude < .3f) { f.think = R(.8f, 2.2f); f.go = Keep(me.k.p + Turn(-d.normalized, R(-75, 75)) * R(2.6f, 4.3f), .4f); } if ((f.go - f.k.p).magnitude > .2f) f.k.Walk(Way(f.k.p, f.go) * 2.15f, dt); else f.k.Walk(V2.zero, dt); f.k.p = Keep(f.k.p); if (!dry && l < 4.6f && Sees(f.k.p, me.k.p)) { f.k.yaw = Yaw(d); if (Mathf.Sin(t * 1.7f + f.k.size + foe.IndexOf(f) * 2.1f) > .15f) Shoot(f, me.k.p, 9, dt); } Fill(f, dt);
        }
        foreach (var w in foe.Append(me)) { if (!w.dead) w.k.arm[1].localRotation = Quaternion.Euler(-85, 0, 0); w.k.Put(); }
        for (int k = drops.Count - 1; k >= 0; k--)
        {
            var q = drops[k]; q.t += dt; q.vy -= 5.2f * dt; q.y += q.vy * dt; q.p += q.v * dt; if (q.o) q.o.position = V(q.p, q.y); bool end = q.y < 0; if (!end) foreach (var w in wall) if (w.Contains(q.p) && q.y < .8f) end = true; if (!end) { if (q.mine) { foreach (var f in foe) if (!f.dead && (f.k.p - q.p).magnitude < .40f) { Soak(f, .034f); end = true; break; } } else if ((me.k.p - q.p).magnitude < .38f) { Soak(me, .0135f); end = true; } }
            if (end) { if (Luck(.3f)) Puff(V(q.p, Mathf.Max(.05f, q.y)), C("#c9f0f8"), 2, 1.2f, .07f, .3f); if (q.o) UnityEngine.Object.Destroy(q.o.gameObject); drops.RemoveAt(k); }
        }
        me.wet = Mathf.Max(0, me.wet - dt * .006f); if (me.wet >= 1) End(false, "팬티까지 젖었다"); else if (foe.All(f => f.dead)) End(true, me.wet < .3f ? "거의 안 젖음" : $"셋 다 적심. 나도 {me.wet * 100:0}만큼 젖음");
    }
    void Soak(Wet w, float a) { w.wet += a; if (w != me && w.wet >= 1 && !w.dead) { w.dead = true; Snd("splash", .9f); Pop("흠뻑", w.k.head.position, Yellow); Puff(V(w.k.p, .8f), C("#c9f0f8"), 14, 2.6f, .13f); Say(w.k, "항복, 항복.", "아 엄마한테 죽었다.", "신발에 물 찼어."); } }
    public override In Bot(float dt) { var i = new In(); var f = foe.Where(q => !q.dead).OrderBy(q => (q.k.p - me.k.p).magnitude).FirstOrDefault(); if (f == null) return i; var d = f.k.p - me.k.p; float l = d.magnitude; i.aim = V(f.k.p + f.k.p * 0 + new V2(N(.35f), N(.35f))); if (me.tank < .08f || fill) { fill = me.tank < .85f; var q = tub.OrderBy(z => (z - me.k.p).magnitude).First(); if ((q - me.k.p).magnitude > .8f) i.move = Way(me.k.p, q); i.hold = me.tank > .3f && l < 4; return i; } i.hold = l < 5 && Sees(me.k.p, f.k.p); i.move = l > 3.6f || !Sees(me.k.p, f.k.p) ? Way(me.k.p, f.k.p) : Turn(d.normalized, Mathf.Sin(t * .8f) > 0 ? 95 : -95) * .8f; return i; }
    bool fill;
}

public class Sled : Game
{
    class Rider { public Kid k; public Transform bag; public float x, z, v = 4, hurt, y, vy, yaw; } Rider me, foe; readonly List<(V2 p, float r, int kind)> thing = new List<(V2, float, int)>(); const float Len = 420, Wide = 5; bool tuck; float start = 1.2f, turnF; int bumps;
    static float Bend(float z) => Mathf.Sin(z * .018f) * 6 + Mathf.Sin(z * .043f) * 2; static float High(float z) => -z * .30f + Mathf.Sin(z * .05f) * .8f; V3 At(float x, float z, float y = 0) => new V3(Bend(z) + x, High(z) + y, z);
    public override void Make()
    {
        n.cam.backgroundColor = C("#bfe0ea"); var vs = new List<V3>(); var f = new List<int>(); int rows = 0; for (float z = -14; z < Len + 40; z += 3) { for (int k = 0; k < 6; k++) { float[] xs = { -40, -Wide - 1.4f, -Wide, Wide, Wide + 1.4f, 40 }; float[] hs = { 9, 1.1f, 0, 0, 1.1f, 9 }; vs.Add(At(xs[k], z, hs[k])); } if (rows > 0) for (int k = 0; k < 5; k++) { int a = (rows - 1) * 6 + k, b = a + 6; f.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 }); } rows++; } var g = Thing(Mk(vs, f), C("#9cc05e"), null); g.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        for (float z = 26; z < Len - 12; z += R(6.2f, 9.5f)) { int c = Luck(.35f) ? 2 : 1; for (int k = 0; k < c; k++) { float x = R(-Wide + .6f, Wide - .6f); int kind = Luck(.26f) ? 2 : Luck(.5f) ? 1 : 0; if (thing.Any(q => (q.p - new V2(x, z)).magnitude < 2)) continue; thing.Add((new V2(x, z), kind == 1 ? .42f : kind == 2 ? .95f : .6f, kind)); if (kind == 1) Tree(V2.zero, 1.5f).position = At(x, z); else if (kind == 0) { var o = Ball(At(x, z, .15f), 1.15f, C("#8f8a82")); o.localScale = new V3(1.2f, .85f, 1); } else { var o = Ball(At(x, z, -.35f), 2.1f, C("#c9b070")); o.localScale = new V3(2.4f, 1.1f, 2.2f); } } }
        for (int k = 0; k < 90; k++) { float z = R(0, Len), x = (Luck(.5f) ? -1 : 1) * R(8, 19); Tree(V2.zero, R(1.4f, 2.6f)).position = At(x, z, (Mathf.Abs(x) - 6.4f) * .235f + 1); } Rod(At(-Wide, Len), At(-Wide, Len, 4), .2f, White); Rod(At(Wide, Len), At(Wide, Len, 4), .2f, White); var ban = Box(V3.zero, new V3(Wide * 2, .9f, .1f), Red, .03f); ban.position = At(0, Len, 3.6f); me = Ride(-1.2f, Red); foe = Ride(1.2f, Yellow); Say(foe.k, "포대에 물 묻혔지롱.", "먼저 간다.", "넘어지면 끝이야.");
    }
    Rider Ride(float x, Color c) { var r = new Rider { k = new Kid(this, V2.zero, c, Hair, 1.15f), x = x, bag = Empty(V3.zero) }; Box(new V3(0, .07f, .1f), new V3(.85f, .12f, 1.5f), C("#e9e4d2"), .05f, r.bag); Box(new V3(0, .135f, .1f), new V3(.5f, .01f, .7f), C("#5a9a6a"), .003f, r.bag); return r; }
    void Move(Rider r, float steer, bool low, float dt)
    {
        r.hurt -= dt; float top = low ? 19.5f : 16; r.v = Mathf.MoveTowards(r.v, r.hurt > 0 ? 4 : top, dt * (r.hurt > 0 ? 22 : low ? 4.6f : 3.6f)); r.yaw = Mathf.Lerp(r.yaw, steer, 1 - Mathf.Exp(-8 * dt)); r.x += r.yaw * (low ? 4.2f : 7) * dt * (r.y > .05f ? .3f : 1); r.z += r.v * dt; r.vy -= 14 * dt; r.y = Mathf.Max(0, r.y + r.vy * dt); if (r.y == 0) r.vy = 0; if (Mathf.Abs(r.x) > Wide) { r.x = Mathf.Sign(r.x) * Wide; r.v = Mathf.Max(6, r.v - dt * 16); }
        foreach (var q in thing) { if (Mathf.Abs(q.p.y - r.z) > 1 || Mathf.Abs(q.p.x - r.x) > q.r + .32f) continue; if (q.kind == 2) { if (r.y < .05f && Mathf.Abs(q.p.y - r.z) < .6f) { r.vy = 3.4f + r.v * .13f; r.y = .06f; r.v += 1.4f; if (r == me) { Snd("whoosh", .6f, 1.3f); Pop("붕", r.k.head.position, Yellow); } } } else if (r.hurt < -.6f && r.y < 1) { r.hurt = .55f; r.v *= .35f; r.x += Mathf.Sign(r.x - q.p.x + .001f) * .5f; if (r == me) { bumps++; Snd("shut", .9f); Shake(.8f); Pop("쿵", r.k.head.position, Sky); } else Say(foe.k, "아야.", "누가 여기 돌 놨어."); Puff(At(r.x, r.z, .5f), C("#c8b48a"), 10, 2.6f, .16f); } }
        var p = At(r.x, r.z, r.y); float dz = .8f; var dir = At(r.x, r.z + dz) - At(r.x, r.z - dz); r.bag.position = p; r.bag.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(0, r.yaw * 22, -r.yaw * 10); r.k.Pose(low ? -120 : -45, low ? -120 : -45, -82, -82, low ? 34 : -10); r.k.r.position = p + r.bag.up * -.18f; r.k.r.rotation = r.bag.rotation;
    }
    public override void Tick(float dt, In i)
    {
        n.Top($"{Mathf.Max(0, Len - me.z):0}미터 남음"); n.Left($"시속 {me.v * 3.6f:0}"); float gap = me.z - foe.z; n.Right(gap > 0 ? $"덕배 {gap:0}미터 뒤" : $"덕배 {-gap:0}미터 앞"); if (start > 0) { start -= dt; dt = 0; if (start <= 0) { n.Big("출발", .7f); Snd("whoosh", .8f, .7f); } } tuck = i.hold; Move(me, i.move.x, tuck, dt); float s = Steer(foe, 4.4f, ref turnF, dt, .05f); Move(foe, s, me.z > foe.z + 3 || Mathf.Sin(t * .7f) > .55f, dt); if (me.z > foe.z + 14) foe.v = Mathf.Max(foe.v, 15.5f);
        var e = At(me.x * .75f, me.z - 5.4f, 3.1f + me.y * .5f); Cam(e, At(me.x * .85f, me.z + 6, .7f), 44 + me.v * .75f); n.sun.transform.position = me.k.r.position; if (me.z >= Len) { End(me.z >= foe.z, me.z >= foe.z ? $"{t:0.0}초. {(bumps == 0 ? "한 번도 안 박음" : $"{bumps}번 박고도 이김")}" : "덕배가 먼저 내려감"); } else if (foe.z >= Len + 4) End(false, "덕배가 먼저 내려감");
    }
    float Steer(Rider r, float see, ref float to, float dt, float miss) { float look = see + r.v * .62f; var q = thing.Where(z => z.p.y > r.z + .5f && z.p.y < r.z + look && z.kind != 2 && Mathf.Abs(z.p.x - r.x) < z.r + .75f).OrderBy(z => z.p.y).ToList(); if (q.Count > 0) { var h = q[0]; float side = Mathf.Sign(r.x - h.p.x + .01f); if (Mathf.Abs(h.p.x + side * 1.4f) > Wide) side = -side; to = side; } else to = Mathf.MoveTowards(to, Mathf.Clamp(-r.x * .12f, -.4f, .4f), dt * 6); return Luck(miss) ? 0 : to; }
    float turnM; public override In Bot(float dt) { var i = new In(); i.move.x = Steer(me, 3.2f, ref turnM, dt, .18f); i.hold = i.move.magnitude < .3f && Mathf.Sin(t * 1.1f) > -.3f; return i; }
}

// 만들어 둔 방구차 대작전을 그대로 끼움
public class Truck : Game
{
    Banggu g; Texture2D tex; Transform scr; float wait; const int Goal = 4000; Kid pal; float dirB = 1;
    public override void Make() { Yard("시내"); Cam(new V3(0, 2.1f, -4.3f), new V3(0, 1.92f, 0), 40); g = new Banggu(n.sheet, n.back, n.rects.text) { bip = (a, b, c, d) => Bip(a, b, c, d * .6f) }; Box(new V3(0, 1.6f, .55f), new V3(3.5f, 3.3f, 1), C("#4f5fa8"), .12f); Box(new V3(0, 1.95f, .06f), new V3(3.2f, 2.4f, .06f), Dark, .03f); Box(new V3(0, .42f, -.35f), new V3(3.5f, .26f, 1.1f), C("#3a4684"), .08f); var q = GameObject.CreatePrimitive(PrimitiveType.Quad); UnityEngine.Object.Destroy(q.GetComponent<Collider>()); scr = q.transform; scr.SetParent(root); scr.position = new V3(0, 1.95f, .02f); scr.localScale = new V3(2.95f, 2.2f, 1); tex = new Texture2D(Banggu.W, Banggu.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear }; var m = new Material(n.glow); m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", Color.white); q.GetComponent<MeshRenderer>().sharedMaterial = m; pal = new Kid(this, new V2(-2.35f, .1f), Green, Hair, 1.35f); pal.Face(new V2(0, -1)); pal.Put(); g.Play(); }
    public override void Tick(float dt, In i) { pal.Walk(V2.zero, dt); n.Top($"{g.score} / {Goal}"); float s = g.shake; g.Step(dt, i.move.x, i.hold); if (g.shake > s) { Shake(.3f); if (Luck(.4f)) Say(pal, "물렸다.", "내가 하면 안 돼?"); } if (!n.fast) { g.Draw(); tex.SetPixels32(g.px); tex.Apply(false); } if (g.score >= Goal && g.mode == Banggu.Mode.Play) End(true, $"{g.score}점"); else if (g.mode == Banggu.Mode.Over && (wait += dt) > .6f) End(false, $"{g.score}점. {Goal - g.score}점 모자람"); }
    float bm; public override In Bot(float dt) { var i = new In(); if (Luck(dt * 1.6f)) bm = R(-1, 1); i.move.x = Mathf.Abs(bm) < .15f ? 0 : Mathf.Sign(bm); i.hold = Mathf.Sin(t * 2.3f) > -.2f; return i; }
}

// 밟으면 빨라지고 굽은 데서 너무 빠르면 튕겨 나감. 부품은 길을 보고 고름
public class Minicar : Game
{
    class Car { public float s, v, off, lane; public int part, lap; public Transform o; public string who; public float skill; } readonly Car[] car = new Car[3]; V2[] pt; float[] at, bend; float len; int part, phase; float wait = 3.2f; const int Laps = 3; static readonly (string n, float top, float acc, float grip)[] Parts = { ("빠른 모터", 1.13f, .96f, .93f), ("옆 롤러", .97f, 1f, 1.22f), ("큰 바퀴", 1.02f, 1.24f, 1f) }; float maxB, tight;
    public override void Make()
    {
        Yard("시내"); Cam(new V3(0, 9.4f, -7.8f), new V3(0, 0, -.2f), 42); int K = rnd.Next(6, 9); var key = new V2[K]; for (int k = 0; k < K; k++) { float a = k * 2 * Mathf.PI / K; key[k] = new V2(Mathf.Cos(a) * R(3.2f, 5.6f), Mathf.Sin(a) * R(1.7f, 3.4f)); } const int M = 240; pt = new V2[M]; for (int k = 0; k < M; k++) { float u = k * K / (float)M; int j = (int)u; float f = u - j; V2 a = key[(j + K - 1) % K], b = key[j % K], c = key[(j + 1) % K], d = key[(j + 2) % K]; pt[k] = .5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f); } for (int q = 0; q < 14; q++) { var z = new V2[M]; for (int k = 0; k < M; k++) z[k] = (pt[(k + M - 1) % M] + pt[k] * 2 + pt[(k + 1) % M]) / 4; pt = z; }
        at = new float[M + 1]; bend = new float[M]; for (int k = 0; k < M; k++) { at[k + 1] = at[k] + (pt[(k + 1) % M] - pt[k]).magnitude; var a = (pt[k] - pt[(k + M - 3) % M]).normalized; var b = (pt[(k + 3) % M] - pt[k]).normalized; bend[k] = Mathf.Abs(V2.SignedAngle(a, b)) * Mathf.Deg2Rad / ((pt[(k + 3) % M] - pt[(k + M - 3) % M]).magnitude / 2 + .001f); } len = at[M]; maxB = bend.Max(); tight = bend.Average();
        var vs = new List<V3>(); var f2 = new List<int>(); float[] off = { -.86f, -.80f, -.80f, .80f, .80f, .86f }; float[] h = { .26f, .26f, .05f, .05f, .26f, .26f }; for (int k = 0; k <= M; k++) { var d = (pt[(k + 1) % M] - pt[(k + M - 1) % M]).normalized; var nn = new V2(d.y, -d.x); for (int j = 0; j < 6; j++) vs.Add(V(pt[k % M] + nn * off[j], h[j])); if (k > 0) for (int j = 0; j < 5; j++) { int a = (k - 1) * 6 + j, b = a + 6; f2.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 }); } } Thing(Mk(vs, f2), C("#e9e6dc"), null); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < M; k += 2) { var d = (pt[(k + 1) % M] - pt[k]).normalized; var nn = new V2(d.y, -d.x); if (k % 8 < 4) Rod(V(pt[k] + nn * s * .27f, .055f), V(pt[(k + 2) % M] + nn * s * .27f, .055f), .03f, C("#b9b4a6")); if (k % 4 == 0) Rod(V(pt[k] + nn * s * .87f, 0), V(pt[k] + nn * s * .87f, .27f), .05f, C("#d8452f")); }
        { var d = (pt[1] - pt[0]).normalized; var o = Box(V(pt[0], .058f), new V3(1.58f, .012f, .14f), Dark, .003f); o.rotation = Quaternion.LookRotation(V(d)); } string[] nm = { "나", "덕배", "상구" }; Color[] c2 = { Red, Yellow, Green }; for (int k = 0; k < 3; k++) { car[k] = new Car { lane = (k - 1) * .52f, o = Body(c2[k]), who = nm[k], part = rnd.Next(3), skill = R(.76f, .90f) }; }
    }
    Transform Body(Color c) { var o = Empty(V3.zero); Box(new V3(0, .10f, 0), new V3(.24f, .08f, .50f), c, .035f, o); Box(new V3(0, .16f, -.03f), new V3(.15f, .08f, .20f), C("#2f3a52"), .035f, o); Box(new V3(0, .19f, -.23f), new V3(.27f, .02f, .07f), c, .008f, o); Box(new V3(0, .14f, .17f), new V3(.05f, .02f, .14f), White, .005f, o); for (int a = -1; a <= 1; a += 2) for (int b = -1; b <= 1; b += 2) Cyl(new V3(a * .15f, .065f, b * .16f), .13f, .07f, Dark, o).localRotation = Quaternion.Euler(0, 0, 90); return o; }
    int Idx(float s) { s = Mathf.Repeat(s, len); int lo = 0, hi = pt.Length; while (hi - lo > 1) { int m = (lo + hi) / 2; if (at[m] <= s) lo = m; else hi = m; } return lo; }
    float Limit(Car c, float s) { float b = 0; int k = Idx(s); for (int j = -2; j <= 2; j++) b += bend[(k + j + pt.Length) % pt.Length] / 5; return Mathf.Sqrt(6.4f * Parts[c.part].grip / (b + .06f)); }
    // 지금 이 빠르기면 다음 굽은 길까지 줄일 수 있는지. wait는 손이 늦는 시간
    const float Brake = 8.5f; float Safe(Car c, float slow) { float b = 99; for (int j = 0; j < 14; j++) { float d = j * .32f, l = Limit(c, c.s + d); d = Mathf.Max(0, d - c.v * slow); b = Mathf.Min(b, Mathf.Sqrt(l * l + 2 * Brake * d)); } return b; }
    void Drive(Car c, bool gas, float dt)
    {
        if (c.off > 0) { c.off -= dt; if (c.off <= 0) { c.v = .6f; c.o.localScale = V3.one; } return; } var q = Parts[c.part]; float top = 7.6f * q.top; c.v = Mathf.Max(0, c.v + (gas ? 5.4f * q.acc * (1 - c.v / top) : -Brake) * dt); float was = c.s; c.s += c.v * dt; if ((int)(c.s / len) > (int)(was / len) && c.s > len * .5f) { c.lap++; if (c == car[0] && c.lap < Laps) { n.Big(c.lap == Laps - 1 ? "마지막 바퀴" : $"{c.lap + 1}바퀴", .8f); Bip(700, 1100, .15f); } }
        if (c.v > Limit(c, c.s) * 1.04f) { c.off = 1.7f; flyV = V(Dir(c.s)) * c.v * .8f + V3.up * 2.8f; if (c == car[0]) { Snd("clack", .9f, .8f); Shake(.5f); Pop("튕겨 나갔다", c.o.position, Sky); } fly[Array.IndexOf(car, c)] = flyV; }
    }
    V3 flyV; readonly V3[] fly = new V3[3]; V2 Dir(float s) { int k = Idx(s), M = pt.Length; return (pt[(k + 2) % M] - pt[(k + M - 1) % M]).normalized; }
    void Place(Car c, int id, float dt) { if (c.off > 0) { fly[id].y -= 9 * dt; var p = c.o.position + fly[id] * dt; if (p.y < .02f) { p.y = .02f; fly[id] = new V3(fly[id].x * .5f, -fly[id].y * .35f, fly[id].z * .5f); } c.o.position = p; if (c.off > .5f) c.o.Rotate(500 * dt * c.off, 260 * dt * c.off, 0); return; } int k = Idx(c.s); float u = Mathf.InverseLerp(at[k], at[k + 1], Mathf.Repeat(c.s, len)); var d = Dir(c.s); c.o.position = V(V2.Lerp(pt[k], pt[(k + 1) % pt.Length], u) + new V2(d.y, -d.x) * c.lane, .055f); c.o.rotation = Quaternion.Slerp(c.o.rotation, Quaternion.LookRotation(V(d)), dt <= 0 ? 1 : 1 - Mathf.Exp(-20 * dt)); }
    public override void Tick(float dt, In i)
    {
        var me = car[0]; if (phase == 0) { wait -= dt; if (i.l || i.r) { part = (part + (i.r ? 1 : 2)) % 3; Snd("click", .7f); wait = Mathf.Max(wait, 1.6f); } me.part = part; n.Top($"{Parts[part].n}   {Mathf.CeilToInt(wait)}"); n.Left("부품 고르기\n<size=26>" + (part == 0 ? "곧은 길에서 빠름" : part == 1 ? "굽은 길에서 안 튕김" : "빨리 속도가 붙음") + "</size>"); for (int k = 0; k < 3; k++) Place(car[k], k, 0); if (wait < 0) { phase = 1; n.Big("출발", .7f); Snd("whoosh", .8f); } return; }
        Drive(me, i.hold, dt); for (int k = 1; k < 3; k++) { var c = car[k]; Drive(c, c.v < Safe(c, .05f) * c.skill, dt); if (Luck(dt * .02f) && c.off <= 0 && c.v > 3) { c.off = 1.7f; fly[k] = V(Dir(c.s)) * c.v * .7f + V3.up * 2.5f; } } for (int k = 0; k < 3; k++) Place(car[k], k, dt);
        int rank = 1 + car.Count(c => c != me && c.s > me.s); n.Top($"{Mathf.Min(Laps, me.lap + 1)} / {Laps} 바퀴   {rank}등"); n.Left($"빠르기 {me.v * 10:0}"); if (me.off <= 0) { float a = Safe(me, .16f); n.Gauge(Mathf.Clamp01(me.v / 8.5f), 0, Mathf.Clamp01(a / 8.5f)); n.Right(me.v > a ? "떼라" : ""); if (!n.fast && Time.frameCount % 5 == 0 && i.hold) Bip(90 + me.v * 22, 90 + me.v * 22, .06f, .07f); }
        foreach (var c in car) if (c.lap >= Laps) { End(c == me, c == me ? $"{Parts[part].n} 달고 일 등" : $"{c.who}가 먼저 들어옴. 나는 {rank}등"); return; }
    }
    public override In Bot(float dt) { var i = new In(); if (phase == 0) { if (Luck(dt * .8f)) i.r = true; return i; } var me = car[0]; i.hold = me.v < Safe(me, .10f) * (.90f + .08f * Mathf.Sin(t * 1.3f)); return i; }
}
