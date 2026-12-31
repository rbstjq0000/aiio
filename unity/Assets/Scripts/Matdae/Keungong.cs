using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 큰 공 굴리기. 둘이 한 조로 애만 한 공을 밀고 가서 고깔을 돌아 옴. 미는 자리에 따라 공이 휨. 앞에서 몸으로 막아야 섬
// 마우스를 휙 하면 그쪽으로 손바닥으로 밀침. 덕배네 공이랑 부딪칠 수 있고, 굴러오는 공에 치이면 엉덩방아
public class Keungong : Undong
{
    public static float hard = .3f; const float Rb = .82f, Xs = -9.2f, Xc = 7.6f; static readonly float[] Y0 = { -7.0f, -8.8f };
    protected override string[] Hello => new[] { "야, 저 공 봤냐? 나보다 크다.", "나는 보라랑 굴릴 거니까 너는 지혜랑 해라." }; protected override string[] Again => new[] { "야, 저 공 한 번만 더 굴리자. 나 힘 남았다.", "보라가 한 판 더 하자 그런다." };
    protected override Vector3 Behind => new Vector3(3.5f, 1.95f, -.42f); static readonly string[] Pair = { "청군", "백군" };
    static readonly Acting.Pose Lean = new Acting.Pose().Hip(0, -.06f, 0, 18).Back(5, 0, 0, 3, 0, 0).Head(-24).Hand(.16f, .82f, .36f, -.16f, .82f, .36f).Elbow(1.2f, 1.2f, .3f, .3f).Foot(.03f, 0, -.24f, -.03f, 0, -.02f).Tip(26, 0, 6, -6), Hold = new Acting.Pose().Hip(0, -.13f, -.10f, -6).Back(5, 0, 0, 7, 0, 0).Head(-6).Hand(.18f, .80f, .32f, -.18f, .80f, .32f).Elbow(1.0f, 1.0f, .4f, .4f).Foot(.10f, 0, .20f, -.10f, 0, -.06f).Tip(-14, 0, 14, -14);
    static AudioClip Tung => Sfx.New("큰 공 퉁", .5f, (t, r) => Mathf.Sin(6.2832f * (128 * t - 40 * t * t)) * .62f * Mathf.Exp(-t * 11) + Mathf.Sin(6.2832f * 211 * t) * .22f * Mathf.Exp(-t * 16) + ((float)r.NextDouble() - .5f) * .4f * Mathf.Exp(-t * 70)); static AudioClip Roll => Sfx.New("큰 공 구르기", 1f, (t, r) => { rl += ((float)r.NextDouble() * 2 - 1 - rl) * .10f; return rl * 1.1f * (.7f + .3f * Mathf.Sin(6.2832f * 3 * t)); }); static float rl;

    class Orb { public Transform t; public Vector2 p, v; public float y, vy, squash; public Vector2 dent; public Quaternion q = Quaternion.identity; public int leg; public float cone; public bool done; public float time; }      // leg 0 가는 길, 1 고깔 도는 중, 2 오는 길
    readonly Orb[] orb = new Orb[2]; readonly Hwik hw = new Hwik(); readonly float[] shove = new float[10], flat = new float[10], say = new float[10]; readonly Vector2[] cones = new Vector2[2]; float clock; int bumps, squashed, pushes; bool live; float anbo, bakT, neomT; AudioSource rollS; Kid[] Run_ => new[] { My, kid[3], Deok, kid[4] }; static int T_(Kid k) => k.id == 0 || k.id == 3 ? 0 : 1; static bool In_(Kid k) => k.id == 0 || k.id == 3 || k.id == 1 || k.id == 4;

    protected override IEnumerator Rounds()
    {
        phase = "모임"; talk.Hint(); Fresh_(); hud.Set(0, score[0], Goal, null); hud.Set(1, score[1], Goal, null); live = false; anbo = R(1.8f, 3.4f); bakT = neomT = 0; clock = 0; bumps = squashed = pushes = 0; hw.Clear(); for (int i = 0; i < 10; i++) { shove[i] = flat[i] = 0; say[i] = anbo + (i == 3 ? 1.4f : 2.6f); } close = 1;
        for (int t = 0; t < 2; t++) { orb[t] = new Orb { t = Prop(t == 0 ? "gongA" : "gongB", Vector3.zero), p = new Vector2(Xs + .95f, Y0[t]), y = Rb }; Draw(orb[t], 0); cones[t] = new Vector2(Xc, Y0[t]); Prop("cone", V3(cones[t], 0)); }
        My.m.Stand(new Vector2(Xs - .1f, Y0[0] - .30f), 0); kid[3].m.Stand(new Vector2(Xs - .1f, Y0[0] + .34f), 0); Deok.m.Stand(new Vector2(Xs - .1f, Y0[1] - .30f), 0); kid[4].m.Stand(new Vector2(Xs - .1f, Y0[1] + .34f), 0); kid[3].skill = .55f; Deok.skill = Mathf.Clamp01(.10f + hard * .85f); kid[4].skill = Mathf.Clamp01(.16f + hard * .7f);
        Watch(); lookY = 0; lookP = .02f; Eye(true); cam.Cut(); hud.Tag("큰 공 굴리기"); foreach (var k in kid) Pose(k, .1f); yield return Ready(new Vector2(Xs + .6f, Y0[0] + 1.75f), new Vector2(.6f, -1), Run_, false);
        live = true; phase = "굴리기"; talk.Hint("W A S D", "움직이기", "마우스", "휙 밀치기", "Space", "공 세우기"); if (!rollS) { rollS = gameObject.AddComponent<AudioSource>(); rollS.loop = true; rollS.playOnAwake = false; rollS.clip = Roll; } rollS.volume = 0; rollS.Play();
        while (!orb[0].done && !orb[1].done && clock < 70) { float dt = Time.deltaTime; clock += dt; stroke = Pad.Stroke(); Mine(dt); foreach (var k in Run_) if (k != My) Think(k, dt); Step_(dt); yield return null; }
        live = false; rollS.Stop(); foreach (var k in Run_) { k.a.Off(); k.a.reachW = k.a.reachW2 = 0; } bool win = orb[0].done || !orb[1].done && Way_(0) >= Way_(1); score[win ? 0 : 1]++; last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {clock:0.0}초, 밀침 {pushes} 공끼리 {bumps} 깔림 {squashed}, 온 길 {Way_(0):0.0}/{Way_(1):0.0}"; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); phase = "들어옴"; talk.Hint(); Play(Whistle, .5f); Malhae(win ? kid[3] : Random.value < .5f ? Deok : kid[4], "들어옴", true); gwan.Up(win ? 0 : 1, 1, 3); for (float t = 0; t < 1.5f; t += Time.deltaTime) { stroke = Vector2.zero; foreach (var k in Run_) k.want = Vector2.zero; Step_(Time.deltaTime); yield return null; } Son_(false);
        yield return Team(win, win ? "청군 승!" : "백군 승!", null);
    }
    // 안 나온 애들은 줄 옆에서 응원
    void Watch() { int i = 0; foreach (var k in kid) if (!In_(k)) { bool b = Blue(k); k.m.Stand(new Vector2(-6.5f + 2.3f * i++, -4.55f + .1f * (i % 2)), -Mathf.PI / 2 + R(-.2f, .2f)); k.want = Vector2.zero; } }
    float Way_(int t) { var o = orb[t]; return o.leg == 0 ? o.p.x - Xs : o.leg == 1 ? Xc - Xs + 1.4f * Mathf.Clamp01(o.cone) : Xc - Xs + 1.6f + Xc - o.p.x; }

    void Step_(float dt)
    {
        foreach (var k in kid)
        {
            shove[k.id] -= dt; say[k.id] -= dt; if (flat[k.id] > 0) { flat[k.id] -= dt; k.want = Vector2.zero; if (flat[k.id] <= 0) { Up(k); k.a.Face(0); } } if (!In_(k)) { k.want = Vector2.zero; int t = Blue(k) ? 0 : 1; Aim(k.m, orb[t].p - k.m.p, dt, 4); k.f.arms = 0; if (live && Random.value < dt * .25f) StartCoroutine(Hop(k.a, 2)); if (live && say[k.id] < 0 && Random.value < dt * .02f) say[k.id] = Malhae(k, "응원") ? 99 : 2; Drive(k, dt, 9); Seo(k, dt); continue; }
            if (flat[k.id] > 0) { k.m.Step(dt, Vector2.zero, Vector2.zero); Block(k.m); } else Drive(k, dt, 13); var o = orb[T_(k)]; var d = o.p - k.m.p; bool by = d.magnitude < Rb + .52f; if (flat[k.id] <= 0) Aim(k.m, by ? d : k.want.sqrMagnitude > .3f ? k.want : d, dt, 13);
        }
        Bump(.17f); int n = Mathf.Max(1, Mathf.CeilToInt(dt / .008f)); float h = dt / n; for (int i = 0; i < n; i++) Ball(h); float big = 0; for (int t = 0; t < 2; t++) { Laps(t); Draw(orb[t], dt); big = Mathf.Max(big, orb[t].v.magnitude * Mathf.Clamp01(1.2f - (orb[t].p - My.m.p).magnitude / 9)); } if (rollS) rollS.volume = Mathf.Lerp(rollS.volume, live ? Mathf.Clamp01(big / 4) * .30f : 0, dt * 8);
        foreach (var k in Run_) Body(k, dt); View(dt, 1.3f); if (!live) return; hud.Tag(orb[0].leg < 2 ? "고깔까지 " + Mathf.Max(1, Mathf.CeilToInt(Xc + .45f - orb[0].p.x)) + "걸음" : "결승선까지 " + Mathf.Max(0, Mathf.CeilToInt(orb[0].p.x - Xs)) + "걸음");
    }
    // 공이 굴러가고, 애들한테 밀리고, 둘이 부딪침
    void Ball(float h)
    {
        foreach (var o in orb)
        {
            o.v *= Mathf.Exp(-.42f * h); float sp = o.v.magnitude; if (sp < .06f) o.v *= Mathf.Exp(-4 * h); o.p += o.v * h; o.vy -= 9.8f * h; o.y += o.vy * h; if (o.y < Rb) { if (o.vy < -1) o.squash = Mathf.Min(1, -o.vy * .25f); o.y = Rb; o.vy = o.vy < -.6f ? -o.vy * .55f : 0; } o.p.y = Mathf.Clamp(o.p.y, -11.2f, 2.5f); if (o.p.y <= -11.19f) o.v.y = Mathf.Abs(o.v.y) * .6f; o.p.x = Mathf.Clamp(o.p.x, -14, 13);
            foreach (var k in kid)
            {
                var d = o.p - k.m.p; float r = d.magnitude, min = Rb + (o.y > Rb + .2f ? -.1f : .10f); if (r > min || r < 1e-3f || flat[k.id] > 0) continue; var n = d / r; float into = Vector2.Dot(k.m.v - o.v, n); bool mine = In_(k) && T_(k) == System.Array.IndexOf(orb, o);
                // 굴러오는 공에 치이면 엉덩방아
                if (into > 2.6f && Vector2.Dot(o.v, -n) > 1.9f && flat[k.id] <= -.5f) { Flat_(k, o); continue; }
                k.m.p -= n * (min - r) * .72f; o.p += n * (min - r) * .28f; if (into > 0) { float m = k.fell > 0 ? .1f : Vector2.Dot(k.want, n) > .3f ? .62f : .34f; o.v += n * into * m; k.m.v -= n * into * (1 - m) * .75f; if (into > 1.0f) { o.dent = -n; o.squash = Mathf.Max(o.squash, Mathf.Clamp01(into * .22f)); if (shove[k.id] < -.25f) { shove[k.id] = 0; Sfx.Play(ear, Tung, Mathf.Clamp01(into * .16f) * Near(k), R(.95f, 1.1f)); } } }
                if (Vector2.Dot(k.want, n) > .4f && Vector2.Dot(o.v, n) < 3.1f) o.v += n * (mine ? 2.5f : 1.4f) * h;
            }
        }
        var a = orb[0]; var b = orb[1]; var c = b.p - a.p; float l = c.magnitude; if (l < Rb * 2 && l > 1e-3f) { var n = c / l; float over = Rb * 2 - l; a.p -= n * over * .5f; b.p += n * over * .5f; float v = Vector2.Dot(a.v - b.v, n); if (v > 0) { a.v -= n * v * .92f; b.v += n * v * .92f; a.dent = n; b.dent = -n; a.squash = b.squash = Mathf.Clamp01(v * .35f); if (v > .8f) { bumps++; Sfx.Play(ear, Tung, Mathf.Clamp01(v * .3f), .8f); if (live) { Thud(.05f); cam.Shake(Mathf.Min(.3f, v * .08f)); Rumble(.6f, .08f); if (v > 1 && clock > bakT) { bakT = clock + 4; say[1] = Mathf.Max(say[1], 2.5f); Malhae(kid[new[] { 1, 3, 4 }[(bumps + 2) % 3]], "부딪힘", true); } } } } }
    }
    void Flat_(Kid k, Orb o) { flat[k.id] = k == My ? 1.25f : 1.5f; k.m.v = o.v * .75f; k.m.down = true; k.a.Off(); k.a.reachW = k.a.reachW2 = 0; Aim(k.m, -o.v, 1, 9); k.a.Face(3); o.vy = 1.6f; o.v *= .72f; Sfx.Play(ear, Tung, .8f * Near(k), .7f); puffs.Dust(k.m.p, .9f, 12); if (k == My) { squashed++; cam.Shake(.4f); Thud(.08f); Rumble(.9f, .15f); } if (clock > neomT) { neomT = clock + 3; say[k.id] = Mathf.Max(say[k.id], 3); Malhae(k, "넘어짐", true); } }
    void Laps(int t)
    {
        var o = orb[t]; if (o.done) return; var c = cones[t]; if (o.leg == 0 && o.p.x > c.x + .15f) { o.leg = 1; o.cone = 0; } if (o.leg == 1) { o.cone = Mathf.Clamp01((o.p.x - c.x) / .9f) * .6f; if (o.p.x > c.x + .45f && Mathf.Abs(o.p.y - c.y) < 3) { o.leg = 2; o.cone = 1; Play(Clap(1), .3f, 1.3f); if (t == 0) { gwan.Up(0, .7f, 1.5f); Malhae(kid[3], "돎", true); } else if (say[1] < 0) { say[1] = 4; Malhae(orb[0].leg == 0 ? Deok : kid[4], "돎"); } } } if (o.leg == 2 && o.p.x < Xs + .3f && live) { o.done = true; o.time = clock; }
    }
    void Draw(Orb o, float dt)
    {
        var d = o.v * dt; if (d.sqrMagnitude > 1e-9f) { var ax = Vector3.Cross(Vector3.up, F3(d.normalized)); o.q = Quaternion.AngleAxis(d.magnitude / Rb * Mathf.Rad2Deg, ax) * o.q; } o.squash = Mathf.MoveTowards(o.squash, 0, dt * 3.4f); float s = o.squash * .11f * Mathf.Cos(o.squash * 9); o.t.localPosition = new Vector3(o.p.x, o.y - Mathf.Abs(s) * .3f, o.p.y); o.t.localRotation = o.q; o.t.localScale = new Vector3(1 + s * .5f, 1 - s, 1 + s * .5f); if (o.v.magnitude > 1.6f && Random.value < dt * 9) puffs.Dust(o.p - o.v.normalized * .2f, .25f, 1);
    }
    // 규칙은 공 겉에서 10cm까지 붙는데 그대로 그리면 머리랑 가슴이 공에 파묻힘. 그리는 자리만 공에서 떼어 놓음
    readonly float[] tteum = new float[10], muge = new float[10]; readonly Momjit[] mj = new Momjit[10]; Momjit Mj(Kid k) => mj[k.id] ? mj[k.id] : mj[k.id] = k.a.GetComponentInChildren<Momjit>(); void Son_(bool on) { foreach (var k in kid) Sonmok(k, on ? 1 : 0); } void Sonmok(Kid k, float v) { var m = Mj(k); if (!m) return; m.Up[0] = m.Up[1] = v; m.Want[0] = m.Want[1] = v > 0 ? .10f : Momjit.Auto; }
    void Seo(Kid k, float dt, float gap = 1.08f) { int i = k.id; tteum[i] = tteum[i] <= 0 ? gap : Mathf.MoveTowards(tteum[i], gap, dt * (gap > tteum[i] ? 2.6f : .9f)); muge[i] = Mathf.MoveTowards(muge[i], flat[i] > 0 || k.fell > .5f ? 0 : 1, dt * 3); var p = k.m.p; foreach (var o in orb) { var d = k.m.p - o.p; float r = d.magnitude, m = o.y > Rb + .9f ? 0 : o == orb[T_(k)] ? tteum[i] : 1.08f; if (r < m && r > 1e-3f) k.m.p += d / r * (m - r) * muge[i]; } Pose(k, dt); k.m.p = p; }
    // 준비할 때부터 공에 손을 짚고 섬
    protected override void Stay(float dt) { foreach (var k in kid) if (!k.set) { if (In_(k) && phase == "준비") Body(k, dt); else Seo(k, dt); } View(dt); }
    // 손바닥을 공에 붙이고 기댐
    void Body(Kid k, float dt)
    {
        var o = orb[T_(k)]; var d = o.p - k.m.p; float r = d.magnitude; bool on = r < Rb + .42f && flat[k.id] <= 0 && k.fell <= 0; bool stop = on && Vector2.Dot(o.v, d) < -.35f || k == My && holding; var n = d / Mathf.Max(.1f, r); if (on) { k.a.Go(stop ? Hold : Lean, 5, .8f); float u = shove[k.id] > 0 ? Mathf.Sin(Mathf.Clamp01(1 - shove[k.id] / .26f) * Mathf.PI) : 0; float sonY = (stop ? .62f : .67f) + .04f * u, bul = o.t.localScale.x, gi = (Rb + .022f) * bul, dy = sonY - o.t.localPosition.y, R_ = Mathf.Sqrt(Mathf.Max(.2f, gi * gi - dy * dy)); Vector3 At(float s) { float a = .165f * s; var q = -n * Mathf.Cos(a) + Turn90(n) * Mathf.Sin(a); return W(new Vector3(o.p.x + q.x * R_, sonY, o.p.y + q.y * R_)); } k.a.reach = At(-1); k.a.reach2 = At(1); k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, 1, dt * 8); k.f.lean = Mathf.Lerp(k.f.lean, stop ? -10 : 8 + 10 * u, dt * 10); } else { if (flat[k.id] <= 0 && k.fell <= 0) k.a.Off(); k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, 0, dt * 7); k.f.lean = Mathf.Lerp(k.f.lean, 0, dt * 8); } Sonmok(k, on ? .75f : 0); Seo(k, dt, on ? stop ? 1.0f : 1.17f : 1.08f);
    }
    bool Shove(Kid k, Vector2 dir, float pw)
    {
        var o = orb[T_(k)]; var d = o.p - k.m.p; if (shove[k.id] > 0 || flat[k.id] > 0 || d.magnitude > Rb + .60f) return false; var n = d.normalized; dir = dir.normalized; float into = Vector2.Dot(dir, n); if (into < .15f) return false; shove[k.id] = .26f; var side = dir - n * into; var push = n * into + side * .55f; o.v += push.normalized * Mathf.Lerp(.9f, 2.3f, pw); o.v = Vector2.ClampMagnitude(o.v, 5.2f); o.dent = -n; o.squash = .5f + .4f * pw; k.a.Kick(3, -120); Sfx.Play(ear, Tung, (.35f + .5f * pw) * Near(k), 1.05f - .15f * pw); puffs.Dust(k.m.p, .3f, 3); if (k == My) { pushes++; Rumble(.3f + .5f * pw, .06f); cam.Shake(.06f + .10f * pw); } return true;
    }

    bool holding; void Mine(float dt)
    {
        holding = false; if (flat[0] > 0) { My.want = Vector2.zero; return; } Turn_(.45f); My.want = Keys(3.5f); var o = orb[0]; var d = o.p - My.m.p; bool by = d.magnitude < Rb + .42f; if (On(Key.Space) && by) { holding = true; o.v *= Mathf.Exp(-3.6f * dt); My.want *= .4f; My.m.v = Vector2.Lerp(My.m.v, o.v, dt * 8); if (o.v.magnitude > 1.2f && Random.value < dt * 20) puffs.Dust(My.m.p, .3f, 1); }
        // 화면에서 휙 한 쪽이 바닥에서 미는 쪽
        if (stroke.sqrMagnitude < 1e-8f && !hw.Going) return; var way = hw.Going ? dirW : stroke.normalized; if (!hw.Going) dirW = way; if (hw.Step(stroke, way, Real.Dt)) { var g = (Ahead * dirW.y + Right_ * dirW.x).normalized; if (!Shove(My, g, hw.power) && by) Snd("hwik", .2f, 1.2f); }
    } Vector2 dirW = Vector2.up;

    // 짝이랑 덕배네. 공을 보낼 쪽의 반대편으로 가서 밂
    void Think(Kid k, float dt)
    {
        if (flat[k.id] > 0) return; int t = T_(k); var o = orb[t]; var c = cones[t]; var foe = orb[1 - t]; bool a = k.id == 0 || k.id == 1; float sd = a ? -1 : 1; if (o.done) { k.want = Vector2.zero; return; }
        Vector2 to; if (o.leg == 0) to = new Vector2(c.x + .95f, c.y + (Mathf.Abs(o.p.x - c.x) < 3.2f ? .85f : 0) * (t == 0 ? 1 : -1)); else to = new Vector2(Xs - .5f, c.y + (o.p.x > c.x - .6f ? (t == 0 ? 1.15f : -1.15f) : 0)); var dir = (to - o.p).normalized; float vl = Vector2.Dot(o.v, Turn90(dir)); dir = (dir - Turn90(dir) * Mathf.Clamp(vl * .34f, -.7f, .7f) * Mathf.Lerp(.3f, 1, k.skill)).normalized; float wob = (Mathf.PerlinNoise(k.id * 9.1f, clock * .7f) - .5f) * Mathf.Lerp(1.5f, .25f, k.skill); dir = (dir + Turn90(dir) * wob).normalized;
        // 바로 뒤에서 살짝 옆자리. 반대편에 있으면 공을 돌아서 감
        var spot = o.p - dir * (Rb + .10f) + Turn90(dir) * sd * .30f; var rel = (k.m.p - o.p); float ang = Mathf.DeltaAngle(Mathf.Atan2(rel.y, rel.x) * Mathf.Rad2Deg, Mathf.Atan2(-dir.y, -dir.x) * Mathf.Rad2Deg); if (Mathf.Abs(ang) > 48) { float q = Mathf.Atan2(rel.y, rel.x) + Mathf.Sign(ang) * .75f; spot = o.p + Dir(q) * (Rb + .55f); }
        var go = spot - k.m.p; float fast = Mathf.Lerp(2.7f, 3.4f, k.skill); if (Mathf.Abs(ang) < 40 && go.magnitude < .55f) { float along = Vector2.Dot(o.v, dir); k.want = dir * (along > Mathf.Lerp(1.9f, 3.2f, k.skill) ? 1.6f : fast) + go * 1.4f; if (shove[k.id] < -.4f && along < Mathf.Lerp(1.7f, 3.0f, k.skill) && Random.value < dt * Mathf.Lerp(1.1f, 2.6f, k.skill)) Shove(k, dir + Turn90(dir) * Bell() * .3f * (1 - k.skill), R(.2f, .45f + .5f * k.skill)); } else k.want = go.normalized * fast;
        if (Vector2.Dot(foe.v, k.m.p - foe.p) > 0 && (foe.p - k.m.p).magnitude < 1.7f && foe.v.magnitude > 1.5f) k.want = Turn90(foe.v.normalized) * Mathf.Sign(Vector2.Dot(Turn90(foe.v), k.m.p - foe.p) + .01f) * 3.3f;
        // 딴 말에 밀려서 늦었으면 안 함. 고깔 도는 말이랑 붙음
        if (k.id == 3 && live && clock > anbo) { if (clock > anbo + 1.3f) anbo = 999; else if (Malhae(k, "안보임")) { anbo = 999; say[3] = 5; Daekku(My, 1.4f, "안보임"); } }
        if (live && say[k.id] < 0 && Random.value < dt * .22f)
        {
            say[k.id] = 1; if (k.id == 3) { if (Mathf.Abs(o.p.y - c.y) > 1.4f ? Malhae(k, "샘") : o.v.magnitude < 1 && clock > 3 && Malhae(k, "느림")) say[3] = 7; }
            else if (k == Deok && Malhae(k, "다툼")) { say[1] = 8; Daekku(kid[4], 1.7f, "다툼"); }
        }
    }
    // 앞말이 아직 떠 있을 때만 대꾸함
    void Daekku(Kid k, float s, string when) { var w = talk.Last; StartCoroutine(After(s, () => { if (live && flat[k.id] <= 0 && (talk.Last == w || talk.Last == "")) Malhae(k, when, true); })); }
    protected override void Wipe() { if (rollS) rollS.Stop(); Son_(false); base.Wipe(); }

    float r_; Vector2 mvd; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; if (phase != "굴리기") return; float was = My.skill; My.skill = skill; var keep = My.want; Think(My, 0); var w = My.want; My.want = keep; My.skill = was; if (w.sqrMagnitude > .1f) Press(w.normalized); var o = orb[0]; mv = LookTo(new Vector2(o.leg == 2 ? -1 : 1, 0), .02f) * .25f; r_ += Time.deltaTime; float gap = Mathf.Lerp(2.2f, .75f, skill); var d = o.p - My.m.p; if (r_ > gap && r_ < gap + .10f && d.magnitude < Rb + .4f) { if (mvd == Vector2.zero) { var to = o.leg == 2 ? new Vector2(Xs - 1, Y0[0]) - o.p : new Vector2(Xc + 1.2f, Y0[0] + .5f) - o.p; var g = to.normalized; if (Vector2.Dot(g, d.normalized) < .4f) { r_ = gap * .6f; return; } mvd = new Vector2(Vector2.Dot(g, Right_), Vector2.Dot(g, Ahead)).normalized; } mv = mvd * Hwik.Speed(.35f + .4f * skill) * Mathf.Max(.004f, Time.deltaTime) / .0004f; } else if (r_ > gap) { r_ = 0; mvd = Vector2.zero; }
    }
}
