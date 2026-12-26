using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using V2 = UnityEngine.Vector2;
using V3 = UnityEngine.Vector3;

// 손맛 다섯: 살살

// 하나 던져 놓고 떨어지기 전에 바닥 돌을 쓸어 담음
public class Gonggi : Game
{
    class St { public V2 p, to; public float y; public Transform o; public int where; } // 0 바닥, 1 손, 2 공중
    readonly St[] st = new St[5]; Kid foe; Transform hand, spot; int stage = 1, need, picked, phase, life = 3, years, back; float air, fly, u, wait = .6f; V2 at, hp; const int Goal = 7; float power;
    static readonly string[] Names = { "", "한 알 집기", "두 알 집기", "세 알 집기", "네 알 집기", "꺾기" };
    public override void Make()
    {
        Yard("교실"); Cam(new V3(0, 4.7f, -4.9f), new V3(0, .55f, .45f), 42); foe = new Kid(this, new V2(0, 2.75f), Pink, Hair, 1.4f, true); foe.yaw = 180; foe.Put(); Color[] c = { C("#e8485e"), C("#f5b83d"), C("#4fae6a"), C("#4a8fd0"), C("#a06ac0") }; for (int k = 0; k < 5; k++) { var o = Empty(V3.zero); Thing(Lathe(10, 0, -.13f, .10f, -.11f, .17f, 0, .10f, .11f, 0, .13f), c[k], o); Ball(new V3(.06f, .06f, -.06f), .08f, Color.Lerp(c[k], Color.white, .7f), o); st[k] = new St { o = o }; }
        hand = Empty(V3.zero); Box(V3.zero, new V3(.46f, .13f, .44f), Skin, .06f, hand); for (int k = 0; k < 4; k++) Box(new V3(-.17f + k * .113f, -.01f, .32f), new V3(.10f, .10f, .30f), C("#f6cfac"), .045f, hand); Box(new V3(-.30f, -.01f, .06f), new V3(.24f, .10f, .11f), C("#f6cfac"), .045f, hand).localRotation = Quaternion.Euler(0, 35, 0); spot = Ring(V3.zero, 1.1f, .06f, new Color(1, .95f, .6f, .9f)); Deal(); Say(foe, "콩알 만지면 죽는 거다.", "나 어제 이십 년 냈어.", "건들었지. 건들었지?");
    }
    void Deal() { phase = 0; picked = 0; need = stage == 3 ? 3 : stage < 5 ? stage : 0; for (int k = 0; k < 5; k++) { V2 p; int g = 0; do p = new V2(R(-1.9f, 1.9f), R(-.9f, 1.4f)) * (.7f + Mathf.Min(.3f, years * .03f)); while (++g < 60 && st.Take(k).Any(s => (s.to - p).magnitude < .46f)); st[k].to = p; st[k].where = stage == 5 ? 1 : 0; } if (stage < 5) { st[4].where = 1; at = new V2(0, -1.3f); } }
    void Fail(string s) { life--; Pop(s, V(hp, .6f), Sky); Snd("wood", .6f, .7f); Shake(.2f); if (life <= 0) { End(false, $"{years}년에서 끝"); return; } Say(foe, "내 차례.", "아깝다.", "손이 작네."); Deal(); wait = .9f; phase = 5; }
    public override void Tick(float dt, In i)
    {
        n.Top($"{Names[stage]}"); n.Left($"{years}년 / {Goal}년\n기회 {life}"); foe.Walk(V2.zero, dt); wait -= dt; hp = V2.Max(new V2(-2.8f, -1.9f), V2.Min(new V2(2.8f, 2), XZ(i.aim))); float hy = phase == 2 && i.hold ? .12f : .34f; spot.gameObject.SetActive(phase == 2 || phase == 3); spot.position = V(at, .02f);
        if (phase == 5) { if (wait < 0) phase = 0; }
        else if (phase == 0)
        {
            if (Charge(i, dt, .7f, stage == 5 ? .45f : .7f, stage == 5 ? .62f : .9f, out power) && wait < 0) { at = hp; fly = .85f + power * .75f - Mathf.Min(.22f, years * .025f); if (power > .93f) fly += .1f; u = 0; phase = stage == 5 ? 3 : 2; picked = 0; Snd("whoosh", .4f, 1.3f); if (stage == 5) { back = 0; fly = .8f + power * .3f; foreach (var s in st) { s.where = 2; s.to = at + new V2(N(.75f), N(.55f)) * (Mathf.Abs(power - .53f) * 2.4f + .5f); } } else st[4].where = 2; }
        }
        else if (phase == 2)
        {
            u += dt / fly; int left = st.Take(4).Count(s => s.where == 0), want = Mathf.Min(need, left + picked); if (i.hold) foreach (var s in st.Take(4)) if (s.where == 0 && picked < want && (s.to - hp).magnitude < .34f) { s.where = 1; picked++; Snd("clack", .5f, 1.2f + picked * .1f); }
            if (u >= 1) { if ((hp - at).magnitude > .62f) { st[4].where = 0; Fail("못 받았다"); } else if (picked < want) Fail("덜 집었다"); else { st[4].where = 1; Snd("glass", .6f); Pop("탁", V(at, .6f), Yellow); picked = 0; phase = 0; wait = .1f; if (st.Take(4).All(s => s.where == 1)) { stage++; wait = .5f; if (stage == 5) n.Big("꺾기", .7f); Deal(); } } }
        }
        else if (phase == 3) { u += dt / fly; if (u >= 1) { back = st.Count(s => (s.to - hp).magnitude < .50f); foreach (var s in st) s.where = (s.to - hp).magnitude < .50f ? 1 : 0; if (back == 0) { stage = 5; Fail("하나도 못 얹었다"); return; } Snd("clack", .7f); Pop($"{back}개 얹었다", V(hp, .8f), Yellow); phase = 4; u = 0; wait = R(.7f, 1.2f); fly = 1; } }
        else if (phase == 4)
        {
            // 손등에 얹은 걸 다시 띄워서 채기. 내려올 때 누름
            if (wait > 0) { hy = .4f; } else { u += dt / .85f; if (i.down) { float e = Mathf.Abs(u - .82f); if (e < .17f) { years += back; score = years; Snd("slap", .6f, 1.4f); Bip(600, 600 + back * 160, .25f); Pop($"{back}년", V(hp, .8f), Yellow); if (years >= Goal) { End(true, $"{years}년. 손등이 빨갛다"); return; } stage = 1; Deal(); wait = .5f; } else Fail(u < .82f ? "빨랐다" : "늦었다"); return; } if (u > 1.05f) { Fail("다 쏟았다"); return; } }
        }
        hand.position = Vector3.Lerp(hand.position, V(hp, hy + (phase == 4 && wait < 0 ? .1f : 0)), n.fast ? 1 : 1 - Mathf.Exp(-30 * dt)); bool palm = phase == 3 || phase == 4 && wait > 0; hand.rotation = Quaternion.Euler(phase == 2 && i.hold ? 25 : 0, 0, 0); int h = 0; float arc = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI);
        for (int k = 0; k < 5; k++) { var s = st[k]; V3 p; if (s.where == 0) p = V(s.to, .13f); else if (s.where == 1) { p = hand.position + new V3((h % 3 - 1) * .15f, .16f, (h / 3) * .16f - .05f); h++; if (phase == 4 && wait < 0) p.y += arc * 1.1f; } else p = V(V2.Lerp(at, phase == 3 ? s.to : at, u), .5f + arc * (1.1f + power * 1.3f)); s.o.position = p; if (s.where == 2) s.o.Rotate(500 * dt, 300 * dt, 0); }
    }
    V2 bto; float be; public override In Bot(float dt)
    {
        var i = new In(); i.aim = V(hp0); if (phase == 5) return i; if (phase == 0) { Move(new V2(0, -1.2f), dt, 5); i.aim = V(hp0); return BotCharge(i, dt, () => (stage == 5 ? .53f : .82f) + N(.06f)); }
        if (phase == 2) { be = 0; i.hold = true; var s = st.Take(4).Where(q => q.where == 0).OrderBy(q => (q.to - hp0).magnitude).FirstOrDefault(); int left = st.Take(4).Count(q => q.where == 0); bool more = picked < Mathf.Min(need, left + picked) && s != null; Move(more ? s.to : at + new V2(.05f, 0), dt, 7.6f); i.aim = V(hp0); return i; }
        if (phase == 3) { Move(new V2(st.Average(s => s.to.x), st.Average(s => s.to.y)), dt, 5); i.aim = V(hp0); return i; } if (phase == 4 && wait < 0) { if (be == 0) be = .82f + N(.085f); if (u > be) i.hold = true; } return i;
    }
    V2 hp0 = new V2(0, -1.2f); void Move(V2 to, float dt, float sp) => hp0 = V2.MoveTowards(hp0, to, dt * sp);
}

public class Dalgona : Game
{
    static readonly string[] Names = { "세모", "별", "우산", "하트", "물고기", "집" }; readonly List<V2> path = new List<V2>(); bool[] cut; Transform[] dot; float heat, left = 75, dig; Transform pin; int shape, done; V2 was; Kid seller; float skin; bool broke;
    public override void Make()
    {
        Yard("시장"); plane = .12f; Cam(new V3(0, 6.2f, -2.7f), new V3(0, 0, .08f), 40); shape = rnd.Next(6); Cyl(new V3(0, .02f, 0), 5, .1f, C("#b9bdc2")); Cyl(new V3(0, .07f, 0), 4.2f, .12f, C("#d79a3c")); for (int k = 0; k < 26; k++) { var p = Turn(V2.right, R(0, 360)) * R(.2f, 2); Cyl(V(p, .131f), R(.03f, .10f), .012f, C("#c4862c")); }
        var key = new List<V2>(); void Arc(V2 c, float r, float a, float b, int q) { for (int k = 0; k <= q; k++) key.Add(c + Turn(V2.right, Mathf.Lerp(a, b, k / (float)q)) * r); }
        if (shape == 0) for (int k = 0; k < 4; k++) key.Add(Turn(V2.up, k * 120) * 1.45f); else if (shape == 1) for (int k = 0; k <= 10; k++) key.Add(Turn(V2.up, k * 36) * (k % 2 == 0 ? 1.55f : .68f)); else if (shape == 2) { Arc(new V2(0, 0), 1.35f, 0, 180, 18); Arc(new V2(-.9f, 0), .45f, 180, 0, 6); key.Add(new V2(-.12f, -.95f)); Arc(new V2(.18f, -.95f), .30f, 180, 360, 8); key.Add(new V2(.30f, -.95f)); Arc(new V2(.18f, -.95f), .12f, 360, 180, 5); key.Add(new V2(.06f, 0)); Arc(new V2(.70f, 0), .64f, 180, 0, 8); } else if (shape == 3) for (int k = 0; k <= 40; k++) { float a = k * Mathf.PI / 20; key.Add(new V2(16 * Mathf.Pow(Mathf.Sin(a), 3), 13 * Mathf.Cos(a) - 5 * Mathf.Cos(2 * a) - 2 * Mathf.Cos(3 * a) - Mathf.Cos(4 * a) + 1.5f) * .092f); } else if (shape == 4) { for (int k = 0; k <= 30; k++) { float a = Mathf.Lerp(-150, 150, k / 30f) * Mathf.Deg2Rad; key.Add(new V2(Mathf.Cos(a) * 1.1f - .1f, Mathf.Sin(a) * .72f)); } key.Add(new V2(-1.6f, .85f)); key.Add(new V2(-1.35f, 0)); key.Add(new V2(-1.6f, -.85f)); key.Add(key[0]); } else { key.AddRange(new[] { new V2(-1, -1.15f), new V2(-1, .2f), new V2(-1.35f, .2f), new V2(0, 1.35f), new V2(1.35f, .2f), new V2(1, .2f), new V2(1, -1.15f), new V2(.3f, -1.15f), new V2(.3f, -.4f), new V2(-.3f, -.4f), new V2(-.3f, -1.15f), new V2(-1, -1.15f) }); }
        for (int k = 0; k + 1 < key.Count; k++) { float l = (key[k + 1] - key[k]).magnitude; int q = Mathf.Max(1, Mathf.RoundToInt(l / .11f)); for (int j = 0; j < q; j++) path.Add(V2.Lerp(key[k], key[k + 1], j / (float)q)); }
        cut = new bool[path.Count]; dot = new Transform[path.Count]; for (int k = 0; k < path.Count; k++) dot[k] = Cyl(V(path[k], .134f), .115f, .02f, C("#a8691f")); pin = Empty(V3.zero); Rod(V3.zero, new V3(.35f, 1.1f, -.45f), .035f, C("#c7ccd2"), pin); Rod(new V3(.22f, .69f, -.28f), new V3(.42f, 1.32f, -.54f), .12f, Red, pin); seller = new Kid(this, new V2(3.2f, 1.3f), C("#8a7a66"), C("#77706a"), 1.7f); seller.Face(V2.zero); seller.Put(); skin = shape == 1 || shape == 2 ? .85f : 1; Say(seller, "침 바르지 마라. 다 보인다.", "안 부러뜨리면 하나 더 준다.", "살살 해, 살살."); was = V2.one * 9;
    }
    public override void Tick(float dt, In i)
    {
        left -= dt; n.Top($"{Names[shape]}   {done * 100 / path.Count}%"); n.Left($"{Mathf.CeilToInt(left)}초"); n.Gauge(heat, 0, .55f); seller.Walk(V2.zero, dt); var p = XZ(i.aim); float sp = was.x > 8 || i.down ? 0 : Mathf.Min(5, (p - was).magnitude / dt); was = p; pin.position = V(p, i.hold ? .13f : .35f) + (i.hold ? new V3(Mathf.Sin(t * 60), 0, Mathf.Cos(t * 71)) * .012f : V3.zero);
        if (broke) { return; } bool on = p.magnitude < 2.1f;
        if (i.hold && on)
        {
            float near = 9; int hit = 0; for (int k = 0; k < path.Count; k++) { float d = (path[k] - p).magnitude; near = Mathf.Min(near, d); if (!cut[k] && d < .105f) { cut[k] = true; done++; hit++; dot[k].localScale = new V3(1.1f, 1, 1.1f); Tint(dot[k], C("#f7e3b0")); } }
            if (hit > 0 && (dig -= dt) < 0) { dig = .07f; Snd("click", .3f, R(1.5f, 2)); Puff(V(p, .16f), C("#e8b85a"), 2, .7f, .05f, .4f); }
            heat += dt * (.40f + Mathf.Max(0, sp - 1.1f) * .55f + (near > .22f ? 1.0f : 0)) / skin;
        }
        else heat = Mathf.Max(0, heat - dt * .55f);
        if (heat > .8f && !n.fast) { Shake(.05f); if (Luck(dt * 5)) Snd("click", .5f, .7f); }
        if (heat >= 1) { broke = true; Snd("clack", 1, .6f); Snd("slap", .8f); Shake(.6f); Puff(V(p, .2f), C("#d79a3c"), 18, 2.5f, .16f); for (int k = 0; k < 3; k++) { var a = Turn(V2.up, R(0, 360)); V2 q = p; for (int j = 0; j < 5; j++) { var z = q + Turn(a, R(-30, 30)) * .5f; Rod(V(q, .14f), V(z, .14f), .03f, C("#6e4312")); q = z; } } Say(seller, "거 봐라.", "부러졌네. 그냥 먹어라."); End(false, $"{done * 100 / path.Count}%에서 부러짐"); }
        else if (done >= path.Count * .975f) { Say(seller, "용케 했네.", "하나 더 줄게."); End(true, $"{Names[shape]} 모양 그대로. {75 - left:0}초"); } else if (left <= 0) End(false, "다 녹았다");
    }
    int bi; V2 bpos; bool rest; float lim; public override In Bot(float dt) { var i = new In(); if (lim == 0) { lim = R(.62f, .92f); bpos = path[0]; } if (heat > lim) { rest = true; lim = R(.62f, .98f); } if (heat < .12f) rest = false; if (!rest) { while (bi < path.Count - 1 && cut[bi]) bi++; if (cut[bi]) bi = Array.IndexOf(cut, false); if (bi < 0) bi = 0; bpos = V2.MoveTowards(bpos, path[bi], dt * 1.25f); i.hold = (bpos - path[bi]).magnitude < .3f; } i.aim = V(bpos + new V2(Mathf.PerlinNoise(t * 3, 0) - .5f, Mathf.PerlinNoise(0, t * 3) - .5f) * .12f); return i; }
}

public class Breath : Game
{
    readonly Kid[] k = new Kid[3]; readonly float[] outAt = new float[3]; readonly bool[] up = new bool[3]; float air = 1, beat, gap = 1.15f, funny = 5, face, dark; Transform heart, water; int good, bad; bool did; readonly List<(Transform o, V3 v)> bub = new List<(Transform, V3)>();
    public override void Make()
    {
        n.cam.backgroundColor = C("#dfe9e6"); Box(new V3(0, 2, 2.2f), new V3(12, 6, .2f), C("#e9f1ee"), .01f); for (int i = -6; i <= 6; i++) Box(new V3(i * .9f, 2, 2.09f), new V3(.03f, 6, .02f), C("#b9d2cc"), .005f); for (int i = -2; i <= 4; i++) Box(new V3(0, i * .9f, 2.09f), new V3(12, .03f, .02f), C("#b9d2cc"), .005f); Box(new V3(0, -.55f, .4f), new V3(8, .3f, 3.4f), C("#8fc3cc"), .02f); water = Box(new V3(0, .52f, .4f), new V3(8, 1.85f, 3.3f), new Color(.35f, .72f, .80f, .42f), .02f, null, 2); for (int s = -1; s <= 1; s += 2) Box(new V3(s * 4.1f, .3f, .4f), new V3(.3f, 2, 3.6f), C("#cfe0dc"), .06f); Cam(new V3(0, 1.35f, -5.6f), new V3(0, .98f, 0), 40);
        Color[] c = { Skin, Skin, Skin }; float[] x = { -1.7f, 0, 1.7f }; for (int i = 0; i < 3; i++) { k[i] = new Kid(this, new V2(x[i], .3f), c[i], Hair, 1.5f); k[i].yaw = 180; k[i].y = -.55f; Box(new V3(0, 1.17f, 0), new V3(.40f, .10f, .34f), i == 1 ? White : i == 0 ? Yellow : C("#9ad0c0"), .04f, k[i].r); } outAt[0] = R(26, 44); outAt[2] = R(24, 42); heart = Empty(new V3(0, 2.02f, -.5f)); heart.localScale = V3.one; for (int s = -1; s <= 1; s += 2) { Ball(new V3(s * .12f, .06f, 0), .30f, Red, heart, 1); Box(new V3(s * .075f, -.07f, 0), new V3(.21f, .34f, .16f), Red, .08f, heart, 1).localRotation = Quaternion.Euler(0, 0, s * -42); } beat = 1.6f; Say(k[0], "먼저 나오면 바나나 우유 사기.", "하나, 둘, 셋.");
    }
    public override void Tick(float dt, In i)
    {
        n.Left($"숨 {Mathf.Max(0, air) * 100:0}"); n.Top($"{t:0}초"); beat -= dt; gap = Mathf.Max(.56f, 1.15f - t * .0135f); air -= dt * .0165f; float e = Mathf.Min(beat, gap - beat); heart.localScale = V3.one * (1 + .45f * Mathf.Exp(-9 * Mathf.Max(0, gap - beat)) - .12f * Mathf.Clamp01(1 - beat * 3));
        if (beat <= 0) { beat += gap; Bip(70, 48, .12f, .5f); if (did) did = false; else pend = .15f; } if (pend > 0 && (pend -= dt) <= 0) { bad++; air -= .040f; Shake(.12f); Pop("쿵", heart.position, Sky); }
        if (i.down) { if (pend > 0) { pend = 0; Hit(); } else if (beat < .15f && !did) { did = true; Hit(); } else { air -= .030f; Pop("엇박", heart.position, Color.white); Bub(k[1], 3); } }
        // 옆에서 웃긴 얼굴을 함. 눈 감을 때까지 숨이 샘
        funny -= dt; if (funny < 0 && face <= 0) { face = 2.4f; int w = Any(0, 2); if (up[w]) w = 2 - w; if (up[w]) { face = 0; funny = 99; } else { who = w; Say(k[w], "부글부글부그르", "으브브브브"); } }
        if (face > 0) { face -= dt; air -= dt * .085f; k[who].tilt = Mathf.Sin(t * 22) * 16; if (i.d) { dark = 1; face = 0; Pop("안 봤다", k[1].head.position, Yellow); } if (face <= 0) { funny = R(5, 9); k[who].tilt = 0; } } dark = Mathf.MoveTowards(dark, 0, dt * .8f);
        for (int q = 0; q < 3; q += 2) if (!up[q] && t > outAt[q]) { up[q] = true; Snd("splash", .8f); Puff(k[q].head.position + V3.up * .4f, C("#bfe6ec"), 12, 2.4f, .13f); Say(k[q], "푸하!", "아 못 참아.", "귀에 물 들어갔어."); if (face > 0 && who == q) { face = 0; funny = R(5, 9); k[q].tilt = 0; } }
        for (int q = 0; q < 3; q++) { float to = up[q] ? -.12f : -.72f; k[q].y = Mathf.MoveTowards(k[q].y, to, dt * 1.6f); k[q].Pose(up[q] ? -150 : -30 + Mathf.Sin(t * 2 + q) * 12, up[q] ? -150 : -30 - Mathf.Sin(t * 2 + q) * 12); k[q].yaw = q != 1 && face > 0 && who == q ? (q == 0 ? 120 : -120) : 180; k[q].Put(); if (!up[q] && Luck(dt * .8f)) Bub(k[q], 1); }
        for (int q = bub.Count - 1; q >= 0; q--) { var b = bub[q]; b.o.position += b.v * dt; if (b.o.position.y > 1.42f) { UnityEngine.Object.Destroy(b.o.gameObject); bub.RemoveAt(q); } } if (!n.fast) n.cam.backgroundColor = Color.Lerp(C("#dfe9e6"), C("#6a4a50"), 1 - air);
        if (air <= 0) { up[1] = true; k[1].y = -.12f; Snd("splash", .9f, .9f); End(false, $"{t:0}초. {(up[0] || up[2] ? "둘째로" : "제일 먼저")} 나옴"); } else if (up[0] && up[2]) End(true, $"{t:0}초. 바나나 우유는 얻어먹는다");
    }
    float pend; int who; void Hit() { good++; air = Mathf.Min(1, air + .004f); Puff(heart.position, Red, 5, 1.2f, .07f, .3f); if (good % 6 == 0) Pop("차분하다", heart.position, Yellow); }
    void Bub(Kid q, int c) { if (n.fast) return; for (int j = 0; j < c; j++) bub.Add((Ball(q.head.position + new V3(R(-.2f, .2f), .1f, -.35f), R(.05f, .13f), new Color(1, 1, 1, .6f), null, 2), new V3(0, R(.7f, 1.3f), 0))); }
    float be = 9; bool bdone; public override In Bot(float dt) { var i = new In(); if (be > 8) be = N(.085f); float ph = beat > gap * .5f ? beat - gap : beat; if (!bdone && -ph >= be - .02f && Mathf.Abs(ph) < .25f) { bdone = true; if (!Luck(.06f)) i.hold = true; } if (Mathf.Abs(ph) > .3f || beat > gap * .4f && beat < gap * .6f) { if (bdone) be = 9; bdone = false; } if (face > 0 && Luck(dt * 1.9f)) i.d = true; return i; }
}

public class Claw : Game
{
    class Doll { public Transform o; public V2 p; public float r, y, vy; public bool got; } readonly List<Doll> all = new List<Doll>(); Transform head, wire; readonly Transform[] arm = new Transform[3]; V2 c = new V2(-1.6f, -1.1f), v; float y = 2.5f, open = 1, wait, grip, left; int phase, coin = 6, got; Doll held; const float W = 2.1f, D = 1.45f; static readonly V2 Hole = new V2(-1.6f, -1.1f); Transform shade; bool slip; float slipAt; V2 slipV;
    public override void Make()
    {
        Yard("시내"); Cam(new V3(0, 3.6f, -6.6f), new V3(0, 1.35f, 0), 40); Box(new V3(0, .2f, 0), new V3(W * 2 + .3f, .4f, D * 2 + .3f), C("#e0567a"), .08f); Box(new V3(0, .41f, 0), new V3(W * 2, .04f, D * 2), C("#f4e8ee"), .01f); Box(new V3(0, 3.5f, 0), new V3(W * 2 + .3f, .3f, D * 2 + .3f), C("#e0567a"), .08f); for (int a = -1; a <= 1; a += 2) for (int b = -1; b <= 1; b += 2) Box(new V3(a * (W + .05f), 1.9f, b * (D + .05f)), new V3(.1f, 3.1f, .1f), C("#f6d25c"), .03f); Box(new V3(0, 1.9f, D + .08f), new V3(W * 2, 3, .04f), C("#5a4a86"), .01f); Box(V(Hole, .43f), new V3(.95f, .03f, .85f), C("#2a2438"), .01f); Box(V(Hole + new V2(.5f, 0), .55f), new V3(.05f, .3f, .9f), new Color(.8f, .9f, 1, .5f), .01f, null, 2); Box(V(Hole + new V2(0, .45f), .55f), new V3(1, .3f, .05f), new Color(.8f, .9f, 1, .5f), .01f, null, 2);
        Color[] col = { C("#f0a0b0"), C("#f3c14a"), C("#8fc7e6"), C("#a4d08a"), C("#c7a2e0"), C("#f08a5a"), C("#e9e4da") }; for (int k = 0; k < 13; k++) { V2 p; int g = 0; float r = R(.24f, .34f); do p = new V2(R(-W + .4f, W - .4f), R(-D + .4f, D - .4f)); while (++g < 90 && ((p - Hole).magnitude < .85f || all.Any(d => (d.p - p).magnitude < d.r + r - .05f))); all.Add(new Doll { p = p, r = r, y = .43f, o = Doll_(r, col[k % 7], k % 3) }); }
        head = Empty(V3.zero); Cyl(new V3(0, .1f, 0), .34f, .24f, C("#cfd3da"), head); for (int k = 0; k < 3; k++) { arm[k] = Empty(new V3(0, 0, 0), head); arm[k].localRotation = Quaternion.Euler(0, k * 120, 0); var q = Empty(new V3(0, 0, .12f), arm[k]); q.name = "손"; Box(new V3(0, -.16f, .10f), new V3(.09f, .38f, .05f), C("#aeb4bf"), .02f, q).localRotation = Quaternion.Euler(-35, 0, 0); Box(new V3(0, -.40f, .12f), new V3(.09f, .26f, .05f), C("#aeb4bf"), .02f, q).localRotation = Quaternion.Euler(28, 0, 0); } wire = Rod(V3.zero, V3.up, .05f, Dark); shade = Spot(V3.zero, .5f, new Color(.2f, .1f, .2f, .4f)); left = 15;
    }
    Transform Doll_(float r, Color c, int kind) { var o = Empty(V3.zero); Ball(new V3(0, r * .75f, 0), r * 1.5f, c, o); Ball(new V3(0, r * 1.8f, 0), r * 1.45f, c, o); for (int s = -1; s <= 1; s += 2) { if (kind == 0) Ball(new V3(s * r * .5f, r * 2.4f, 0), r * .6f, c, o); else if (kind == 1) Box(new V3(s * r * .28f, r * 2.75f, 0), new V3(r * .3f, r * .95f, r * .2f), c, .04f, o); Ball(new V3(s * r * .25f, r * 1.88f, -r * .66f), r * .16f, Dark, o); Ball(new V3(s * r * .75f, r * .8f, -r * .1f), r * .5f, c, o); } Ball(new V3(0, r * 1.62f, -r * .68f), r * .22f, Color.Lerp(c, Color.black, .5f), o); o.rotation = Quaternion.Euler(0, R(-25, 25), 0); return o; }
    public override void Tick(float dt, In i)
    {
        n.Top($"인형 {got} / 2"); n.Left($"백 원 {coin}개"); wait -= dt; float over = .43f; foreach (var d in all) if (!d.got && d != held) { float q = (d.p - c).magnitude; if (q < d.r + .1f) over = Mathf.Max(over, .43f + d.r * 1.55f); }
        if (phase == 0) { n.Right($"{Mathf.CeilToInt(left)}초"); if (i.move.magnitude > .1f || left < 14.9f) left -= dt; v = V2.MoveTowards(v, i.move * 1.5f, dt * 5); c += v * dt; c = V2.Max(new V2(-W + .3f, -D + .3f), V2.Min(new V2(W - .3f, D - .3f), c)); if (i.down && left < 14.7f || left <= 0) { phase = 1; coin--; Snd("click", .8f); } }
        else if (phase == 1) { c += v * dt; v *= Mathf.Exp(-4 * dt); y -= dt * 1.7f; if (y <= over + .28f) { phase = 2; wait = .55f; Snd("clack", .5f, .8f); } }
        else if (phase == 2)
        {
            open = Mathf.MoveTowards(open, .15f, dt * 2.4f); if (wait < 0)
            {
                held = all.Where(d => !d.got && (d.p - c).magnitude < d.r * 1.25f).OrderBy(d => (d.p - c).magnitude).FirstOrDefault(); slip = false; if (held != null) { float off = (held.p - c).magnitude; grip = .98f - off * 2.7f - held.r * .62f; slip = !Luck(Mathf.Clamp01(grip)); slipAt = R(.15f, 1.0f); open = .42f; }
                phase = 3; Snd("whoosh", .3f, .7f);
            }
        }
        else if (phase == 3) { y = Mathf.MoveTowards(y, 2.5f, dt * 1.5f); if (held != null && slip && slipAt < .5f && y > 1.1f + slipAt * 2) Drop(); if (y >= 2.5f) { phase = 4; } }
        else if (phase == 4) { var d = Hole - c; v = d.normalized * 1.35f; c = V2.MoveTowards(c, Hole, dt * 1.35f); if (held != null && slip && Luck(dt * 1.1f) && d.magnitude > .3f) Drop(); if (d.magnitude < .02f) { phase = 5; wait = .8f; v = V2.zero; if (held != null) { held.got = true; held.vy = 0; } } }
        else { open = Mathf.MoveTowards(open, 1, dt * 3); if (held != null) { held.vy -= 8 * dt; held.y += held.vy * dt; if (held.y < -.6f && held.o.gameObject.activeSelf) { held.o.gameObject.SetActive(false); got++; Snd("shut", .6f); Bip(600, 1500, .3f); Pop("나왔다", V(Hole, 1), Yellow); Puff(V(Hole, .6f), Yellow, 12, 2.4f, .1f); } } if (wait < 0) { held = null; if (got >= 2) End(true, $"백 원 {coin}개 남기고 두 마리"); else if (coin <= 0) End(false, got == 1 ? "한 마리. 하나 모자란다" : "빈손"); else { phase = 0; left = 15; } } }
        if (held != null && !held.got) { held.p = c; held.y = Mathf.Max(.43f, y - .30f - held.r * 1.6f); if (slip && phase == 3) held.o.rotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 20) * 8); } foreach (var d in all) { if (d != held && d.y > .43f) { d.vy -= 9 * dt; d.y += d.vy * dt; if (d.y < .43f) { d.y = .43f; d.vy = 0; Snd("step", .7f); Spread(d); } } d.o.position = V(d.p, d.y); }
        head.position = V(c, y); head.rotation = Quaternion.Euler(v.y * 7, 0, -v.x * 7); for (int k = 0; k < 3; k++) arm[k].GetChild(0).localRotation = Quaternion.Euler(-26 * open + 12, 0, 0); Span(wire, V(c, y + .2f), V(c, 3.4f)); shade.position = V(c, over + .012f);
    }
    void Drop() { Pop("놓쳤다", V(held.p, held.y + .5f), Sky); Snd("whoosh", .4f); held.vy = 0; held = null; }
    void Spread(Doll d) { if ((d.p - Hole).magnitude < .5f) { d.got = true; d.o.gameObject.SetActive(false); got++; Pop("굴러 들어갔다", V(Hole, 1), Yellow); return; } for (int k = 0; k < 12; k++) foreach (var o in all) if (o != d && !o.got && (o.p - d.p).magnitude < o.r + d.r - .06f) { var u = (d.p - o.p).sqrMagnitude < 1e-4f ? V2.right : (d.p - o.p).normalized; o.p -= u * .03f; d.p += u * .03f; o.p = V2.Max(new V2(-W + .3f, -D + .3f), V2.Min(new V2(W - .3f, D - .3f), o.p)); d.p = V2.Max(new V2(-W + .3f, -D + .3f), V2.Min(new V2(W - .3f, D - .3f), d.p)); } }
    Doll bd; V2 boff; public override In Bot(float dt) { var i = new In(); if (phase != 0) { bd = null; return i; } if (bd == null) { bd = all.Where(d => !d.got).OrderBy(d => d.r * 2 + (d.p - Hole).magnitude * .3f + R(0, .5f)).First(); boff = new V2(N(.10f), N(.13f)); } var q = bd.p + boff - c; i.move = q.magnitude < .04f ? V2.zero : V2.ClampMagnitude(q * 3, 1); if (q.magnitude < .05f && v.magnitude < .15f) i.hold = true; return i; }
}

// 모래를 파낼수록 깃발이 그쪽으로 기욺. 기운 반대쪽을 파야 버팀
public class Flag : Game
{
    const int S = 40, Rr = 9; readonly float[] cut = new float[S]; Mesh pile; Transform flag; Kid foe, me; int turn, round; V2 lean; float took, limit, dig, wait = 1, fall, wob, ang, foeAng, foeGo, all; bool digging, down; Transform mark; V2 lv; int[] won = new int[2];
    public override void Make() { Yard("모래"); Cam(new V3(0, 4.3f, -5.4f), new V3(0, .75f, 0), 40); pile = new Mesh(); pile.MarkDynamic(); Thing(pile, C("#e3c58a"), null); flag = Empty(V3.zero); Rod(V3.zero, V3.up * 1.7f, .06f, C("#8a6242"), flag); Box(new V3(.36f, 1.42f, 0), new V3(.7f, .46f, .03f), Red, .01f, flag); foe = new Kid(this, new V2(1.5f, 2.6f), Green, Hair, 1.5f); foe.Face(V2.zero); foe.Put(); mark = Empty(V3.zero); Box(new V3(0, .30f, 0), new V3(.16f, .5f, .16f), Yellow, .05f, mark, 1); Thing(Lathe(16, 0, -.18f, .20f, .10f, 0, .10f), Yellow, mark, 1); New(); Say(foe, "많이 가져가는 사람이 이기는 거 아니다.", "살살 파라.", "바람 불면 무효."); }
    void New() { round++; for (int k = 0; k < S; k++) cut[k] = R(0, .05f); lean = Turn(V2.right, R(0, 360)) * R(.02f, .16f); took = 0; limit = R(.60f, .78f); down = false; fall = 0; turn = (round + 1) % 2; wait = 1.2f; Mold(); if (round > 1) n.Big($"{won[0]} : {won[1]}", 1); }
    void Mold()
    {
        if (n.fast) return; var v = new List<V3> { new V3(0, 1.02f - took * .22f, 0) }; var f = new List<int>(); float[] r = { .10f, .24f, .42f, .66f, .92f, 1.2f, 1.5f, 1.8f, 2.1f }; for (int j = 0; j < Rr; j++) for (int k = 0; k < S; k++) { float a = k * 2 * Mathf.PI / S, c = cut[k]; float q = r[j] * (1 - Mathf.Min(.72f, c * .85f) * Mathf.SmoothStep(.0f, 1, j / 5f)); float h = (1.02f - took * .22f) * Mathf.Pow(1 - j / (Rr - 1f), 1.15f) - .01f; v.Add(new V3(Mathf.Sin(a) * q, h, Mathf.Cos(a) * q)); }
        for (int k = 0; k < S; k++) { int b = (k + 1) % S; f.AddRange(new[] { 0, 1 + k, 1 + b }); for (int j = 0; j < Rr - 1; j++) { int p = 1 + j * S + k, q = 1 + j * S + b; f.AddRange(new[] { p, p + S, q, q, p + S, q + S }); } } pile.Clear(); pile.SetVertices(v); pile.SetTriangles(f, 0); pile.RecalculateNormals(); pile.RecalculateBounds();
    }
    float Risk => lean.magnitude * .95f + took * .40f;
    void Scoop(float a, float amt) { all += amt; took += amt * .52f; for (int k = 0; k < S; k++) { float d = Mathf.Abs(Mathf.DeltaAngle(k * 360f / S, a)); cut[k] += amt * 1.5f * Mathf.Exp(-(d / 26) * (d / 26)); } lean += new V2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * amt * 1.0f; Mold(); }
    public override void Tick(float dt, In i)
    {
        n.Left($"나 {won[0]}"); n.Right($"상구 {won[1]}"); n.Top(down ? "" : turn == 0 ? "내 차례" : "상구 차례"); foe.Walk(V2.zero, dt); wait -= dt; wob += dt * (3 + Risk * 9); float lim = Mathf.Clamp01(Risk / limit); var show = lean / limit * 24 + new V2(Mathf.Sin(wob), Mathf.Cos(wob * .8f)) * lim * lim * 3.4f;
        if (down) { fall = Mathf.Min(1, fall + dt * 2.6f); show = lean.normalized * Mathf.Lerp(24, 86, fall * fall); if (wait < 0) { if (won[0] == 2 || won[1] == 2) End(won[0] == 2, won[0] == 2 ? "두 판 먼저 이김" : "깃발을 두 번 쓰러뜨림"); else New(); } }
        else if (turn == 0)
        {
            var a = XZ(i.aim); if (!digging && a.magnitude > .1f) ang = Yaw(a); if (i.down && wait < 0) { digging = true; dig = 0; }
            if (digging) { if (i.hold && dig < .55f) { float q = dt * .20f; dig += q; Scoop(ang, q); if (Luck(dt * 16)) Snd("step", .3f, R(1.3f, 1.7f)); Puff(V(Turn(V2.up, -ang) * 1.2f, .3f), C("#e3c58a"), 1, 1, .08f, .4f); if (Risk > limit) Tip(); } else { if (dig < .06f) { Scoop(ang, .06f - dig); if (Risk > limit) { Tip(); return; } } digging = false; turn = 1; wait = R(.5f, 1); Pick(1); } }
        }
        else { ang = foeAng; if (wait < 0) { if (dig < foeGo) { float q = dt * .20f; dig += q; Scoop(foeAng, q); if (Luck(dt * 14)) Snd("step", .25f, 1.5f); if (Risk > limit) Tip(); } else { turn = 0; wait = .3f; if (lim > .8f) Say(foe, "후. 네 차례.", "숨 쉬지 마."); } } }
        mark.gameObject.SetActive(!down); mark.position = V(Turn(V2.up, -ang) * 1.5f, digging || turn == 1 && wait < 0 ? .45f : .62f + Mathf.Sin(t * 5) * .05f); mark.localScale = V3.one * (turn == 0 ? 1 : .8f); flag.position = new V3(0, .92f - took * .22f - fall * .3f, 0) + V(show * .004f); flag.rotation = Quaternion.Euler(show.y, 0, -show.x);
    }
    void Pick(int who) { dig = 0; float a = Yaw(-lean) + N(who == 1 ? 42 : 30), room = (limit - Risk); foeAng = a; foeGo = Mathf.Clamp(R(.07f, .20f) + (room < .25f ? -.08f : 0), .05f, .3f); }
    void Tip() { down = true; digging = false; won[1 - turn]++; wait = 1.9f; Snd("whoosh", .6f, .6f); Snd("shut", .6f, .7f); Shake(.4f); Pop("쓰러졌다", new V3(0, 1.8f, 0), turn == 0 ? Sky : Yellow); if (turn == 0) Say(foe, "네가 건드렸다.", "이마 대."); else Say(foe, "아, 숨 쉬어서.", "모래가 이상해."); }
    public override In Bot(float dt) { var i = new In(); if (turn != 0 || down) return i; if (!digging && wait < 0) { Pick(0); dig = 0; } i.aim = V(Turn(V2.up, -foeAng)); i.hold = wait < 0 && (!digging || dig < foeGo); return i; }
}

// 세 번 튕겨 돌아오면 지나온 안쪽이 내 땅
public class Land : Game
{
    const int G = 72; const float H = 3; readonly int[] own = new int[G * G]; Texture2D tex; Color32[] px; Transform[] st = new Transform[2]; readonly V2[] home = new V2[2]; V2 p, v; readonly List<V2> path = new List<V2>(); int turn, left = 3, rounds; bool go; float wait = .8f; Kid foe; readonly List<Transform> line = new List<Transform>(); const int Turns = 6; readonly V2[] bend = new V2[3]; readonly int[] grain = new int[G * G]; static readonly Color32[] Cs = { new Color32(226, 190, 128, 255), new Color32(224, 104, 78, 255), new Color32(84, 140, 196, 255) };
    public override void Make()
    {
        Yard("모래"); Cam(new V3(0, 8.4f, -6.9f), new V3(0, 0, -.2f), 41); tex = new Texture2D(G, G, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; px = new Color32[G * G]; var q = GameObject.CreatePrimitive(PrimitiveType.Quad).transform; UnityEngine.Object.Destroy(q.GetComponent<Collider>()); q.SetParent(root); q.position = new V3(0, .02f, 0); q.rotation = Quaternion.Euler(90, 0, 0); q.localScale = V3.one * H * 2; var m = new Material(n.lit); m.SetTexture("_BaseMap", tex); q.GetComponent<MeshRenderer>().sharedMaterial = m;
        for (int s = -1; s <= 1; s += 2) { Rod(new V3(-H, .03f, s * H), new V3(H, .03f, s * H), .07f, C("#8a6a3a")); Rod(new V3(s * H, .03f, -H), new V3(s * H, .03f, H), .07f, C("#8a6a3a")); } for (int k = 0; k < grain.Length; k++) grain[k] = UnityEngine.Random.Range(-7, 8); home[0] = new V2(-H, -H); home[1] = new V2(H, H); for (int k = 0; k < G * G; k++) for (int w = 0; w < 2; w++) if ((Cell(k) - home[w]).magnitude < 1.05f) own[k] = w + 1; for (int k = 0; k < 2; k++) { st[k] = Thing(Lathe(20, 0, -.06f, .13f, -.04f, .16f, 0, .13f, .04f, 0, .06f), k == 0 ? White : C("#3c4250"), null); } foe = new Kid(this, new V2(3.1f, 3.4f), Yellow, Hair, 1.3f); foe.Face(V2.zero); foe.Put(); Start(0); Paint(); Say(foe, "손톱으로 튕기기.", "금 밟지 마.", "저기까지 다 내 땅 될 거야.");
    }
    static V2 Cell(int k) => new V2((k % G + .5f) / G * 2 * H - H, (k / G + .5f) / G * 2 * H - H);
    int At(V2 a) { int x = (int)((a.x + H) / (2 * H) * G), y = (int)((a.y + H) / (2 * H) * G); return x < 0 || y < 0 || x >= G || y >= G ? -1 : own[y * G + x]; }
    int Count(int w) { int c = 0; foreach (var o in own) if (o == w) c++; return c * 100 / (G * G); }
    void Paint() { if (n.fast) return; for (int k = 0; k < px.Length; k++) { var c = Cs[own[k]]; int s = grain[k]; px[k] = new Color32((byte)Mathf.Clamp(c.r + s, 0, 255), (byte)Mathf.Clamp(c.g + s, 0, 255), (byte)Mathf.Clamp(c.b + s, 0, 255), 255); } tex.SetPixels32(px); tex.Apply(false); }
    void Start(int w) { turn = w; left = 3; path.Clear(); foreach (var l in line) UnityEngine.Object.Destroy(l.gameObject); line.Clear(); p = home[w] + (w == 0 ? 1 : -1) * new V2(.62f, .62f); path.Add(p); wait = .9f; Plan(w); }
    void Plan(int w) { float s = w == 0 ? 1 : -1, big = R(1.7f, 3.3f); bool flip = Luck(.5f); var a = p + Turn(new V2(s, s).normalized, flip ? 38 : -38) * big; var b = p + Turn(new V2(s, s).normalized, flip ? -34 : 34) * big * R(.8f, 1); bend[0] = a; bend[1] = b; bend[2] = p; }
    const float Fr = 3.4f; static V2 Shot(V2 d) => d.normalized * Mathf.Min(6.6f, Mathf.Sqrt(2 * Fr * d.magnitude));
    public override void Tick(float dt, In i)
    {
        n.Left($"나 {Count(1)}%"); n.Right($"덕배 {Count(2)}%"); n.Top($"{(turn == 0 ? "내 차례" : "덕배 차례")}   {left}번 남음   {rounds / 2 + 1} / {Turns}"); foe.Walk(V2.zero, dt); wait -= dt;
        if (go)
        {
            float s = v.magnitude; v = s < Fr * dt ? V2.zero : v * (1 - Fr * dt / s); p += v * dt; if (Mathf.Abs(p.x) > H || Mathf.Abs(p.y) > H) { go = false; Lose("금 밖"); return; }
            if (v == V2.zero) { go = false; path.Add(p); if (!n.fast) line.Add(Rod(V(path[path.Count - 2], .06f), V(p, .06f), .05f, White)); left--; wait = .6f; bool back = At(p) == turn + 1; if (back && path.Count >= 3) { Claim(); return; } if (left == 0) { Lose("못 돌아왔다"); return; } }
        }
        else if (wait > -5 && over) return; else if (turn == 0) { if (Pull(i, p, 1.4f, out var q, 2.4f, .06f)) { v = q * 6.6f; go = true; Snd("flick", .7f); } }
        else if (wait < 0) { var d = bend[3 - left] - p; v = Turn(Shot(d), N(8)) * (1 + N(.08f)); go = true; Snd("flick", .6f); }
        for (int k = 0; k < 2; k++) st[k].position = k == turn ? V(p, .09f) : V(home[k] + (k == 0 ? 1 : -1) * new V2(.62f, .62f), .09f);
    }
    void Lose(string s) { Pop(s, V(V2.ClampMagnitude(p, 4), .3f), turn == 0 ? Sky : Yellow); Snd("wood", .5f, .7f); if (turn == 1) Say(foe, "아 미끄러졌어.", "한 번만 다시."); Swap(); }
    void Claim()
    {
        int c = 0; for (int k = 0; k < own.Length; k++) { if (own[k] != 0) continue; var q = Cell(k); bool ins = false; for (int a = 0, b = path.Count - 1; a < path.Count; b = a++) if (path[a].y > q.y != path[b].y > q.y && q.x < (path[b].x - path[a].x) * (q.y - path[a].y) / (path[b].y - path[a].y) + path[a].x) ins = !ins; if (ins) { own[k] = turn + 1; c++; } }
        Paint(); int per = Mathf.RoundToInt(c * 100f / own.Length); Pop(per > 0 ? $"{per}% 먹음" : "먹은 땅 없음", V(path[1], .4f), turn == 0 ? Yellow : Sky); Bip(400, 400 + c, .3f); Shake(.2f); if (turn == 1 && per > 8) Say(foe, "됐다.", "여기도 내 땅."); Swap();
    }
    void Swap() { rounds++; int a = Count(1), b = Count(2); if (rounds >= Turns * 2 || a > 50 || b > 50) { End(a > b, $"{a}% 대 {b}%"); return; } Start(turn ^ 1); }
    public override In Bot(float dt) { var i = new In(); if (turn != 0 || go) return i; i = BotPull(i, dt, 1.4f, () => Turn(Shot(bend[3 - left] - p), N(5.5f)) * (1 + N(.05f)) / 6.6f); i.aim += V(p); return i; }
}

public class Plane : Game
{
    Transform pl, me_; Kid me, foe; int phase, chance = 3; float x, y, v, pitch, best, goal, wait, roll; readonly List<(float x, float w, Transform o)> warm = new List<(float, float, Transform)>(); readonly List<(float x, float h)> tree = new List<(float, float)>(); const float Top = 9.6f; float amp;
    float Hill(float q) => q < 2 ? Top : Mathf.Max(0, Top - (q - 2) * .55f) * (q < 2 ? 1 : .92f) + (q > 20 ? Mathf.Sin(q * .21f + amp) * .5f + .3f : 0);
    public override void Make()
    {
        n.cam.backgroundColor = C("#bfe0ea"); amp = R(0, 6); goal = rnd.Next(62, 84); var vs = new List<V3>(); var f = new List<int>(); for (int k = 0; k <= 150; k++) { float q = -8 + k * 1.2f; vs.Add(new V3(q, Hill(q), -3)); vs.Add(new V3(q, Hill(q), 14)); vs.Add(new V3(q, Hill(q), -3)); vs.Add(new V3(q, -8, -3)); if (k > 0) { int a = k * 4; f.AddRange(new[] { a - 4, a - 3, a, a, a - 3, a + 1, a - 1, a - 2, a + 3, a + 3, a - 2, a + 2 }); } } Thing(Mk(vs, f), C("#95b862"), null);
        for (int k = 0; k < 22; k++) { float q = R(6, 150); var o = Tree(new V2(q, R(3, 11)), R(1, 1.9f)); o.position += V3.up * Hill(q); } for (int k = 0; k < 6; k++) { float q = 30 + k * 19 + R(-5, 5), h = R(1.8f, 3.1f); tree.Add((q, h)); var o = Tree(new V2(q, 0), h / 2.2f); o.position += V3.up * Hill(q); } for (int k = 0; k < 7; k++) { float q = 17 + k * 16 + R(-5, 5); var o = Empty(new V3(q, Hill(q), 0)); for (int j = 0; j < 9; j++) Ball(new V3(R(-1.6f, 1.6f), R(.5f, 8), R(-.6f, .6f)), R(.10f, .2f), new Color(1, 1, 1, .75f), o, 2); Spot(new V3(0, .06f, 0), 3.4f, new Color(.72f, .55f, .3f, .6f), o); warm.Add((q, 1.7f, o)); }
        for (int k = 1; k < 16; k++) { float q = k * 10; Rod(new V3(q, Hill(q), -1.4f), new V3(q, Hill(q) + .7f, -1.4f), .07f, White); } var fl = Rod(new V3(goal, Hill(goal), -.8f), new V3(goal, Hill(goal) + 2.2f, -.8f), .08f, Dark); Box(new V3(goal + .4f, Hill(goal) + 1.9f, -.8f), new V3(.8f, .5f, .04f), Yellow, .01f); me = new Kid(this, new V2(0, 0), Red, Hair, 1.1f); me.y = Top; me.yaw = 90; me.Put(); foe = new Kid(this, new V2(-1.4f, .8f), Yellow, Hair, 1.1f); foe.y = Top; foe.yaw = 90; foe.Put();
        pl = Empty(V3.zero); for (int s = -1; s <= 1; s += 2) { var w = new List<V3> { new V3(.62f, 0, 0), new V3(-.5f, .06f, s * .42f), new V3(-.5f, .03f, 0) }; Thing(Mk(new List<V3> { w[0], w[1], w[2], w[0], w[2], w[1] }, new List<int> { 0, 1, 2, 3, 4, 5 }), White, pl); } Thing(Mk(new List<V3> { new V3(.62f, 0, 0), new V3(-.5f, .03f, 0), new V3(-.45f, -.2f, 0), new V3(.62f, 0, 0), new V3(-.45f, -.2f, 0), new V3(-.5f, .03f, 0) }, new List<int> { 0, 1, 2, 3, 4, 5 }), C("#dfe6ea"), pl); Ready(); Say(foe, $"저기 노란 깃발이 내 기록.", $"나 {goal}미터 갔다.");
    }
    void Ready() { phase = 0; x = .5f; y = Top + 1; v = 0; pitch = 8; bw = .8f; }
    public override void Tick(float dt, In i)
    {
        n.Top($"{Mathf.Max(0, x):0}미터"); n.Left($"덕배 {goal:0}미터\n내 기록 {best:0}미터"); n.Right($"기회 {chance}"); foe.Walk(V2.zero, dt); foe.yaw = 90; foe.Put(); wait -= dt;
        if (phase == 0) { me.Pose(0, chOn ? -200 : -130, 0, 0, 0); pl.position = new V3(.15f, Top + 1.35f, -.25f); pl.rotation = Quaternion.Euler(0, 0, 8); Cam(new V3(3.2f, Top + 2, -10), new V3(3.2f, Top + .6f, 0), 40); if (Charge(i, dt, .75f, .74f, .90f, out var p)) { v = p > .90f ? 6.6f : 4 + p * 5; phase = 1; pitch = p > .90f ? 24 : 6; me.Pose(0, -60, -20, 20, 16); Snd("whoosh", .7f, 1.2f); y = Top + 1.35f; } }
        else if (phase == 1)
        {
            // 코를 숙이면 빨라지고 들면 떠오름. 느려지면 코가 저절로 떨어짐
            float up = i.move.y; pitch += up * 62 * dt; float stall = Mathf.Clamp01((3.6f - v) / 1.6f); pitch -= stall * 95 * dt; if (up == 0) pitch = Mathf.MoveTowards(pitch, -9, dt * 16); pitch = Mathf.Clamp(pitch, -52, 42); float a = pitch * Mathf.Deg2Rad; v += (-7.2f * Mathf.Sin(a) - .0135f * v * v - .12f - Mathf.Abs(up) * .35f) * dt; v = Mathf.Clamp(v, 1.2f, 15); float lift = 0; foreach (var w in warm) if (Mathf.Abs(w.x - x) < w.w && y - Hill(w.x) < 8.5f) { lift = 2.3f; if (Luck(dt * 5)) Puff(new V3(x, y - .3f, 0), White, 1, .6f, .08f); } x += v * Mathf.Cos(a) * dt; y += (v * Mathf.Sin(a) + lift - .62f) * dt; roll = Mathf.Lerp(roll, lift > 0 ? Mathf.Sin(t * 14) * 14 : 0, dt * 6); pl.position = new V3(x, y, 0); pl.rotation = Quaternion.Euler(roll, 0, pitch); Cam(new V3(x + 3.4f, Mathf.Max(y, Hill(x) + 1.5f) + 1.1f, -11.5f), new V3(x + 3.4f, Mathf.Max(y, Hill(x) + 1.5f) - .4f, 0), 42);
            bool hit = tree.Any(q => Mathf.Abs(q.x - x) < q.h * .26f && y < Hill(q.x) + q.h * .95f); if (hit || y < Hill(x) + .08f) { phase = 2; wait = 1.5f; chance--; best = Mathf.Max(best, x); Snd(hit ? "rustle" : "step", .8f); Puff(pl.position, hit ? C("#5f8f4c") : C("#c8b48a"), 8, 1.6f, .14f); Pop(hit ? "나무에 걸렸다" : $"{x:0}미터", pl.position, x > goal ? Yellow : Sky); }
        }
        else if (wait < 0) { if (best > goal) End(true, $"{best:0}미터. 주우러 가기가 멀다"); else if (chance == 0) End(false, $"{best:0}미터. 덕배는 {goal:0}미터"); else { Ready(); Say(foe, "종이가 무거워.", "입김 불어야 돼.", "내가 접어 줄까?"); } }
    }
    public override In Bot(float dt) { var i = new In(); if (phase == 0) return BotCharge(i, dt, () => .82f + N(.08f)); if (phase == 1) { var tr = tree.Where(q => q.x > x - .5f && q.x < x + 11).Select(q => (Hill(q.x) + q.h + .8f)).DefaultIfEmpty(0).Max(); float want = v > 7.2f ? 13 : v < 5.2f ? -13 : -5; if (tr > y && v > 5) want = 18; if (y - Hill(x + 2) < 1 && v > 4) want = 12; if (Mathf.Abs(want - pitch) > 4 && !Luck(.25f)) i.move.y = Mathf.Sign(want - pitch); } return i; }
}
