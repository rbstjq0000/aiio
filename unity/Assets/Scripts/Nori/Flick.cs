using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using V2 = UnityEngine.Vector2;
using V3 = UnityEngine.Vector3;

// 손맛 하나: 당겼다 놓기

// 바닥을 미끄러지는 동그란 것들끼리 부딪치기
public class Puck
{
    public V2 p, v; public float r, m = 1, fall; public int who; public bool off; public Transform o; public bool roll;
    public bool Still => v.sqrMagnitude < .0016f;
    public static void Slide(List<Puck> all, float dt, float drag, float bounce, Action<Puck, Puck, float> hit)
    {
        foreach (var a in all) { if (a.off) continue; float s = a.v.magnitude; a.v = s < drag * dt ? V2.zero : a.v * (1 - drag * dt / s); a.p += a.v * dt; if (a.roll && a.o && s > 0) a.o.Rotate(new V3(a.v.y, 0, -a.v.x), s * dt / a.r * Mathf.Rad2Deg, Space.World); }
        for (int i = 0; i < all.Count; i++) for (int j = i + 1; j < all.Count; j++)
        {
            var a = all[i]; var b = all[j]; if (a.off || b.off) continue; var d = b.p - a.p; float q = d.magnitude, r = a.r + b.r; if (q >= r || q < 1e-5f) continue; d /= q; float push = r - q, w = a.m + b.m; a.p -= d * push * b.m / w; b.p += d * push * a.m / w;
            float c = V2.Dot(a.v - b.v, d); if (c <= 0) continue; float k = (1 + bounce) * c / w; a.v -= d * k * b.m; b.v += d * k * a.m; hit(a, b, c);
        }
    }
}

public class Marble : Game
{
    readonly List<Puck> all = new List<Puck>(); Puck[] big = new Puck[2]; Kid foe; int turn, took; int[] got = new int[2]; bool shot; float wait = .6f; V2[] tri; int run; V2 slope;
    static readonly Color[] Beads = { C("#3f8fc4"), C("#d8562f"), C("#4fa66a"), C("#e8b93c"), C("#8a62b0"), C("#e07c9a"), C("#3aa7a0") };
    public override void Make()
    {
        Yard("흙"); plane = .15f; Cam(new V3(0, 6.3f, -7.5f), new V3(0, 0, -.95f), 39); tri = new[] { new V2(-1.55f, -.75f), new V2(1.55f, -.75f), new V2(0, 1.85f) }; for (int i = 0; i < 3; i++) Rod(V(tri[i], .01f), V(tri[(i + 1) % 3], .01f), .05f, C("#8a6a45")); Rod(new V3(-2.6f, .01f, -3), new V3(2.6f, .01f, -3), .05f, C("#8a6a45"));
        var at = new List<V2>(); while (at.Count < 7) { var q = new V2(R(-1.1f, 1.1f), R(-.5f, 1.2f)); if (Inside(q, .30f) && at.All(z => (z - q).magnitude > .44f)) at.Add(q); }
        for (int i = 0; i < 7; i++) all.Add(new Puck { p = at[i], r = .17f, who = -1, roll = true, o = Bead(.34f, Beads[i]) });
        for (int k = 0; k < 2; k++) all.Add(big[k] = new Puck { r = .21f, m = 1.3f, who = k, roll = true, o = Bead(.42f, k == 0 ? White : C("#2c3a52")) });
        slope = Turn(V2.right, R(0, 360)) * R(0, .30f); foe = new Kid(this, new V2(2.2f, 2.6f), Yellow, Hair, 1.5f); foe.Face(V2.zero); foe.Put(); turn = rnd.Next(2); Home(0); Home(1); big[turn ^ 1].off = true; big[turn ^ 1].o.gameObject.SetActive(false); wait = 1.6f;
        Say(foe, "나 어제 서른 개 땄다.", "왕구슬 쓰기 없기다.", "선 밟으면 무효야.");
    }
    Transform Bead(float d, Color c) { var o = Ball(V3.zero, d, c); Ball(new V3(0, .2f, .33f), .42f, Color.Lerp(c, Color.white, .75f), o); Ball(new V3(.1f, -.25f, -.32f), .36f, Color.Lerp(c, Color.black, .35f), o); return o; }
    bool Inside(V2 q, float pad = 0) { for (int i = 0; i < 3; i++) { var e = (tri[(i + 1) % 3] - tri[i]).normalized; if (e.x * (q.y - tri[i].y) - e.y * (q.x - tri[i].x) < pad) return false; } return true; }
    void Home(int k) { big[k].p = new V2(k == 0 ? -.2f : .2f, -3); big[k].v = V2.zero; big[k].off = false; big[k].o.gameObject.SetActive(true); }
    public override void Tick(float dt, In i)
    {
        foe.Walk(V2.zero, dt); n.Left($"나 {got[0]}"); n.Right($"덕배 {got[1]}"); n.Top($"남은 구슬 {all.Count(b => b.who < 0 && !b.off)}");
        if (shot)
        {
            foreach (var b in all) if (!b.off && !b.Still) b.v += slope * dt;
            Puck.Slide(all, dt, 2.7f, .82f, (a, b, s) => { Snd("glass", Mathf.Clamp01(s / 5), R(.9f, 1.2f)); if (s > 3) { Shake(.18f); Puff(V((a.p + b.p) / 2, .15f), White, 5, 1.4f, .07f); } });
            foreach (var b in all) if (b.who < 0 && !b.off && !Inside(b.p)) { b.off = true; got[turn]++; took++; Pop(turn == 0 ? "내 거" : "덕배 거", V(b.p, .3f), turn == 0 ? Yellow : Sky); Bip(700, 1300, .12f); b.fall = .5f; }
            if (all.All(b => b.off || b.Still)) { shot = false; wait = .5f; if (all.All(b => b.who >= 0 || b.off)) { End(got[0] > got[1], got[0] > got[1] ? $"{got[0]}대 {got[1]}. 주머니가 묵직하다" : $"{got[0]}대 {got[1]}. 다 뺏겼다"); return; } if (took == 0 || ++run >= 2) { if (took > 0) n.Big(turn == 0 ? "덕배 차례" : "내 차례", .8f); run = 0; big[turn].off = true; big[turn].o.gameObject.SetActive(false); turn ^= 1; Home(turn); if (turn == 1) Say(foe, "봐라.", "비켜 봐.", "이건 껌이지."); } else { if (turn == 1) Say(foe, "아싸.", "또 내 차례."); if (big[turn].p.magnitude > 4.6f) Home(turn); } took = 0; }
        }
        else if (turn == 0) { if (Pull(i, big[0].p, 1.4f, out var v, 2.4f, .1f)) Go(v * 8); }
        else if ((wait -= dt) < 0) Go(Think(2.6f));
        foreach (var b in all) { if (b.off && b.who < 0) { b.fall -= dt; b.o.localScale = V3.one * Mathf.Max(0, b.fall * 2) * b.r * 2; if (b.fall < 0) b.o.gameObject.SetActive(false); } b.o.position = V(b.p, b.r); }
    }
    void Go(V2 v) { big[turn].v = v; shot = true; Snd("flick", .7f); }
    // 세모 가장자리에 가까운 구슬을 골라 똑바로 침
    V2 Think(float err) { var me = big[turn]; var g = all.Where(b => b.who < 0 && !b.off).OrderBy(b => (b.p - me.p).magnitude * .25f - V2.Dot((b.p - me.p).normalized, b.p) + R(0, .5f)).First(); return Turn((g.p - me.p).normalized, N(err)) * R(6.4f, 8); }
    public override In Bot(float dt) { var i = new In(); if (turn != 0 || shot) return i; i = BotPull(i, dt, 1.4f, () => Think(2.6f) / 8); i.aim += V(big[0].p); return i; }
}

public class Alkkagi : Game
{
    readonly List<Puck> all = new List<Puck>(); Puck sel; Kid foe; int turn; bool shot; float wait; const float H = 2.1f;
    public override void Make()
    {
        Yard("풀"); plane = .55f; Cam(new V3(0, 6.0f, -5.7f), new V3(0, .4f, .25f), 40); Box(new V3(0, .27f, 0), new V3(H * 2 + .1f, .5f, H * 2 + .1f), C("#d9a860"), .04f); for (int i = -4; i <= 4; i++) { Box(new V3(i * .46f, .521f, 0), new V3(.018f, .006f, 3.7f), Dark, .002f); Box(new V3(0, .521f, i * .46f), new V3(3.7f, .006f, .018f), Dark, .002f); }
        for (int k = 0; k < 2; k++) for (int i = 0; i < 5; i++) { float x = (i - 2) * .78f + R(-.12f, .12f), z = (k == 0 ? -1 : 1) * (1.35f + (i % 2) * .34f + R(-.08f, .08f)); var o = Thing(Lathe(28, 0, -.07f, .12f, -.05f, .19f, 0, .12f, .05f, 0, .07f), k == 0 ? White : C("#25252b"), null); all.Add(new Puck { p = new V2(x, z), r = .19f, who = k, o = o }); }
        foe = new Kid(this, new V2(0, 3.1f), Green, Hair, 1.3f); foe.yaw = 180; foe.Put(); Say(foe, "내가 흑.", "손톱으로 치기 없기.", "두 판 지면 라면 끓이기.");
    }
    public override void Tick(float dt, In i)
    {
        int a = all.Count(b => b.who == 0 && !b.off), z = all.Count(b => b.who == 1 && !b.off); n.Left($"나 {a}"); n.Right($"상구 {z}");
        if (shot)
        {
            Puck.Slide(all, dt, 3.1f, .93f, (p, q, s) => { Snd("wood", Mathf.Clamp01(s / 6), R(1.1f, 1.4f)); if (s > 4) Shake(.2f); });
            foreach (var b in all) if (!b.off && (Mathf.Abs(b.p.x) > H + .04f || Mathf.Abs(b.p.y) > H + .04f)) { b.off = true; Snd("shut", .4f, 1.4f); Pop(b.who == 0 ? "앗" : "나가라", V(b.p, .7f), b.who == 0 ? Sky : Yellow); if (b.who == 0) Say(foe, "잘 가라.", "하나 갔다."); }
            if (all.All(b => b.off || b.Still)) { shot = false; wait = .8f; turn ^= 1; int a2 = all.Count(b => b.who == 0 && !b.off), z2 = all.Count(b => b.who == 1 && !b.off); if (z2 == 0) End(a2 > 0, a2 > 0 ? $"알 {a2}개 남기고 이김" : "같이 떨어져서 비김. 비기면 진 거라고 우긴다"); else if (a2 == 0) End(false, $"상구 알이 {z2}개 남았다"); }
        }
        else if (turn == 0)
        {
            if (i.down) sel = all.Where(b => b.who == 0 && !b.off).OrderBy(b => (b.p - XZ(i.aim)).sqrMagnitude).First();
            if (sel != null && Pull(i, sel.p, 1.5f, out var v, 2, .64f)) { sel.v = v * 9; shot = true; Snd("flick", .8f); }
        }
        else if ((wait -= dt) < 0) { var (p, v) = Think(1, 2.6f); p.v = v; shot = true; Snd("flick", .8f); }
        foreach (var b in all) { if (b.off) { b.fall += dt; b.p += b.v * dt; b.o.position = V(b.p, Mathf.Max(.07f, .60f - 6 * b.fall * b.fall)); } else b.o.position = V(b.p, .60f); }
        foe.Walk(V2.zero, dt);
    }
    // 상대 알 뒤로 판 끝이 가까운 짝을 고름
    (Puck, V2) Think(int who, float err)
    {
        float best = -99; Puck p = null; V2 v = V2.up; foreach (var a in all) foreach (var b in all) { if (a.off || b.off || a.who != who || b.who == who) continue; var d = b.p - a.p; var u = d.normalized; float edge = Mathf.Min(u.x > 0 ? (H - b.p.x) / Mathf.Max(u.x, .01f) : (-H - b.p.x) / Mathf.Min(u.x, -.01f), u.y > 0 ? (H - b.p.y) / Mathf.Max(u.y, .01f) : (-H - b.p.y) / Mathf.Min(u.y, -.01f)); float s = -edge - d.magnitude * .5f + R(0, 1); foreach (var c in all) if (c != a && c != b && !c.off) { float q = V2.Dot(c.p - a.p, u); if (q > 0 && q < d.magnitude && (c.p - a.p - u * q).magnitude < .36f) s -= 2.5f; } if (s > best) { best = s; p = a; v = Turn(u, N(err)) * Mathf.Clamp(Mathf.Sqrt(2 * 3.1f * (edge + d.magnitude + .7f)) * 1.12f, 3, 9); } }
        return (p, v);
    }
    Puck bs; public override In Bot(float dt)
    {
        var i = new In(); if (turn != 0 || shot) return i; if (!drag && bw - dt < 0) { var (p, v) = Think(0, 3); bs = p; bwant = v / 9; } i = BotPull(i, dt, 1.5f, () => bwant); if (bs != null) i.aim += V(bs.p); return i;
    }
    V2 bwant;
}

// 지우개는 미끄러지지 않고 톡 튀어 오름. 내려앉을 때 상대 지우개에 걸치면 이김
public class Eraser : Game
{
    class Rub { public V2 p, from, to; public float yaw, yaw0, yaw1, w, h, u = 1, dist; public Transform o; }
    readonly Rub[] rub = new Rub[2]; Kid foe; int turn, round; int[] won = new int[2]; float wait = .8f, calm; const float W = 1.9f, D = 1.25f; bool shot;
    static readonly (string n, float w, float h, Color a, Color b)[] Kinds = { ("왕지우개", .92f, .52f, C("#f4f1ea"), C("#2f6fb8")), ("하얀 거", .74f, .40f, C("#f4f1ea"), C("#2e8b7a")), ("딸기향", .62f, .44f, C("#f29bb0"), C("#e2486a")), ("말랑이", .66f, .36f, C("#bfe3c4"), C("#3f9a58")), ("반쪽", .44f, .38f, C("#e8e2d4"), C("#d86a2f")), ("긴 거", 1.05f, .34f, C("#f4f1ea"), C("#b8372a")) };
    public override void Make()
    {
        Yard("교실"); plane = 1.02f; Cam(new V3(0, 4.2f, -3.7f), new V3(0, 1, .12f), 42); Box(new V3(0, .94f, 0), new V3(W * 2, .1f, D * 2), C("#d8a868"), .05f); for (int a = -1; a <= 1; a += 2) for (int b = -1; b <= 1; b += 2) Cyl(new V3(a * 1.7f, .45f, b * 1.05f), .08f, .9f, C("#8a8f96"));
        Box(new V3(0, .992f, 0), new V3(.02f, .01f, D * 2 - .1f), C("#8a5f3a"), .003f); foe = new Kid(this, new V2(0, 1.95f), Pink, Hair, 1.35f, true); foe.yaw = 180; foe.Put(); Deal();
    }
    void Deal() { round++; for (int k = 0; k < 2; k++) { if (rub[k] != null) UnityEngine.Object.Destroy(rub[k].o.gameObject); var q = Kinds[rnd.Next(Kinds.Length)]; var o = Empty(V3.zero); Box(V3.zero, new V3(q.w, .2f, q.h), q.a, .05f, o); Box(new V3(.06f, 0, 0), new V3(q.w * .62f, .212f, q.h + .012f), q.b, .03f, o); Box(new V3(.06f, .108f, 0), new V3(q.w * .4f, .006f, q.h * .3f), White, .002f, o); rub[k] = new Rub { p = new V2(k == 0 ? -1.1f : 1.1f, R(-.7f, .7f)), w = q.w, h = q.h, yaw = R(-30, 30), o = o }; } turn = round % 2; wait = 1; shot = false; if (round == 1) Say(foe, "떨어지면 바로 내 거야.", "선생님 오기 전에 빨리.", "금 넘어온 건 내 거다."); }
    static bool Over(Rub a, Rub b) { int c = 0; for (int i = -2; i <= 2; i++) for (int j = -1; j <= 1; j++) { var q = a.p + Turn(new V2(i * .5f * a.w / 2, j * a.h / 2), -a.yaw); var l = Turn(q - b.p, b.yaw); if (Mathf.Abs(l.x) < b.w / 2 && Mathf.Abs(l.y) < b.h / 2) c++; } return c >= 2; }
    static V2 Miss(V2 v, float a, float b) { float l = v.magnitude; return Turn(v, a * l * 7) * (1 + b * .13f); }
    void Go(V2 v) { var r = rub[turn]; r.from = r.p; r.to = r.p + Miss(v, N(1), N(1)); r.u = 0; r.dist = v.magnitude; r.yaw0 = r.yaw; r.yaw1 = r.yaw + N(70); shot = true; Snd("flick", .7f, .8f); }
    public override void Tick(float dt, In i)
    {
        foe.Walk(V2.zero, dt); n.Top($"{won[0]} : {won[1]}"); n.Left("나"); n.Right("은지"); var r = rub[turn];
        if (calm > 0) { if ((calm -= dt) < 0) { if (won[0] == 3 || won[1] == 3) End(won[0] == 3, won[0] == 3 ? "필통이 꽉 찼다" : "연필밖에 안 남았다"); else Deal(); } }
        else if (shot)
        {
            r.u = Mathf.Min(1, r.u + dt / (.30f + .12f * r.dist)); r.p = V2.Lerp(r.from, r.to, r.u); r.yaw = Mathf.Lerp(r.yaw0, r.yaw1, r.u);
            if (r.u >= 1)
            {
                shot = false; Snd("wood", .7f, .8f); Puff(V(r.p, 1.05f), White, 5, 1, .05f);
                if (Mathf.Abs(r.p.x) > W || Mathf.Abs(r.p.y) > D) { won[1 - turn]++; calm = 1.3f; Pop("떨어졌다", V(r.p, 1.2f), turn == 0 ? Sky : Yellow); if (turn == 0) Say(foe, "아싸 내 거.", "잘 쓸게."); else Say(foe, "아 책상 기울었어.", "무효. 바람 불었어."); }
                else if (Over(r, rub[1 - turn])) { won[turn]++; calm = 1.3f; Pop("올라탔다", V(r.p, 1.3f), turn == 0 ? Yellow : Sky); Shake(.3f); Bip(600, 1400, .2f); if (turn == 0) Say(foe, "그거 새 거란 말이야.", "걸친 거지 탄 게 아니야."); else Say(foe, "이거 향기 난다.", "고마워."); }
                else { turn ^= 1; wait = .7f; }
            }
        }
        else if (turn == 0) { if (Pull(i, r.p, 1.3f, out var v, 1.9f, 1.03f, .09f)) Go(v * 1.9f); }
        else if ((wait -= dt) < 0) Go(Think(1.35f));
        for (int k = 0; k < 2; k++) { var q = rub[k]; bool off = Mathf.Abs(q.p.x) > W || Mathf.Abs(q.p.y) > D; float y = q.u < 1 ? 1.1f + Mathf.Sin(q.u * Mathf.PI) * (.2f + q.dist * .45f) : off && calm > 0 ? Mathf.Max(.1f, 1.1f - (1.3f - calm) * (1.3f - calm) * 6) : 1.1f + (k == turn && calm > 0 && !off && Over(q, rub[1 - k]) ? .16f : 0); q.o.position = V(q.p, y); q.o.rotation = Quaternion.Euler(q.u < 1 ? Mathf.Sin(q.u * Mathf.PI) * 40 : 0, q.yaw, 0); }
    }
    // 닿을 만하면 덮치고 아니면 조금 다가감
    V2 Think(float err) { var d = rub[1 - turn].p - rub[turn].p; float l = d.magnitude; if (l > 1.55f) { d = d.normalized * (l - 1.15f) + new V2(0, N(.2f)); } return Miss(d, N(err), N(err)); }
    public override In Bot(float dt) { var i = new In(); return turn == 0 && !shot && calm <= 0 ? Near(BotPull(i, dt, 1.3f, () => Think(.9f) / 1.9f)) : i; }
    In Near(In i) { i.aim += V(rub[0].p); return i; }
}

// 옆에서 본 언덕 두 개. 학용품으로 만든 대포끼리 쏨
public class Cannon : Game
{
    const int K = 200; const float X0 = -10, Step = .1f; readonly float[] h = new float[K + 1]; Mesh ground; class Tank { public float x, hp = 100, ang = 55, fuel = 1.6f; public Transform o, gun; public int dir; } readonly Tank[] tk = new Tank[2];
    class Shell { public V2 p, v; public Transform o; public int kind; } readonly List<Shell> sh = new List<Shell>(); int turn, kind; float wind, wait = 1, left; Transform flag; float aiA, aiP, aiErr = 1; bool fired; V2 lastHit; int shots;
    static readonly string[] Kinds = { "지우개", "분필 세 개", "왕지우개" };
    public override void Make()
    {
        n.cam.backgroundColor = C("#a9d3e6"); plane = 0; Cam(new V3(0, 3.4f, -19), new V3(0, 2.6f, 0), 34); float a = R(0, 9), b = R(0, 9), amp = R(.5f, 1.2f); for (int i = 0; i <= K; i++) { float x = X0 + i * Step; h[i] = 1.6f + Mathf.Sin(x * .55f + a) * amp + Mathf.Sin(x * 1.3f + b) * .35f + 1.1f * Mathf.Exp(-x * x / 3) * R0; }
        ground = new Mesh(); ground.MarkDynamic(); Thing(ground, C("#8fb35e"), null); Box(new V3(0, -3.2f, .6f), new V3(60, 6, 2), C("#7a5c3e"), .01f); for (int k = 0; k < 2; k++) { var t = tk[k] = new Tank { x = k == 0 ? R(-8.6f, -6) : R(6, 8.6f), dir = k == 0 ? 1 : -1 }; t.o = Empty(V3.zero); var c = k == 0 ? Red : Blue; Box(new V3(0, .22f, 0), new V3(.9f, .34f, .7f), c, .1f, t.o); Box(new V3(0, .45f, 0), new V3(.5f, .26f, .5f), Color.Lerp(c, Color.white, .3f), .1f, t.o); for (int i = -1; i <= 1; i++) Cyl(new V3(i * .3f, .08f, -.3f), .24f, .12f, Dark, t.o).localRotation = Quaternion.Euler(90, 0, 0); t.gun = Empty(new V3(0, .5f, 0), t.o); Rod(V3.zero, new V3(.62f, 0, 0), .15f, C("#f0d060"), t.gun); }
        for (int i = 0; i < 5; i++) { var q = Ball(new V3(R(-13, 13), R(6, 9), 8), R(1.5f, 3), White); q.localScale = new V3(q.localScale.x * 1.8f, q.localScale.y * .6f, 1); } flag = Box(new V3(0, 7.2f, 0), new V3(1, .12f, .1f), White, .03f); Dig(0, -99, 0); New();
    }
    float R0 = 1;
    float H(float x) { float q = Mathf.Clamp((x - X0) / Step, 0, K - .001f); int i = (int)q; return Mathf.Lerp(h[i], h[i + 1], q - i); }
    void Dig(float x, float y, float r)
    {
        for (int i = 0; i <= K; i++) { float d = X0 + i * Step - x; if (Mathf.Abs(d) < r) { float dy = Mathf.Sqrt(r * r - d * d); if (h[i] > y - dy) h[i] = Mathf.Max(.1f, Mathf.Min(h[i], y - dy)); } } if (n.fast) return;
        var v = new V3[(K + 1) * 4]; var f = new List<int>(); for (int i = 0; i <= K; i++) { float px = X0 + i * Step; v[i * 4] = new V3(px, -3, -1); v[i * 4 + 1] = v[i * 4 + 2] = new V3(px, h[i], -1); v[i * 4 + 3] = new V3(px, h[i], 1); if (i < K) { int a = i * 4, b = a + 4; f.AddRange(new[] { a, a + 1, b, b, a + 1, b + 1, a + 2, a + 3, b + 2, b + 2, a + 3, b + 3 }); } }
        ground.Clear(); ground.vertices = v; ground.SetTriangles(f, 0); ground.RecalculateNormals(); ground.RecalculateBounds();
    }
    void New() { wind = R(-1.9f, 1.9f); kind = Any(0, 0, 1, 2); fired = false; tk[turn].fuel = 1.6f; wait = 1; left = 20; if (turn == 1) { Solve(); } }
    // 되는 각도를 아무거나 여러 번 던져 보고 제일 가까운 걸 고름
    void Solve() { float best = 99; for (int q = 0; q < 160; q++) { float a = R(25, 80), p = R(.3f, 1); var e = Fly1(tk[turn], a, p); float d = Mathf.Abs(e - tk[1 - turn].x); if (d < best) { best = d; aiA = a; aiP = p; } } float s = 1.0f / (1 + shots * .22f) * aiErr; aiA += N(4 * s); aiP += N(.07f * s); }
    float Fly1(Tank t, float a, float p) { var s = Muzzle(t, a); var v = Vel(t, a, p); for (int i = 0; i < 260; i++) { v += new V2(wind, -6) * .03f; s += v * .03f; if (s.y < H(s.x)) return s.x; if (Mathf.Abs(s.x) > 11) return s.x; } return 99; }
    V2 Muzzle(Tank t, float a) => new V2(t.x, H(t.x) + .5f) + Dir(t, a) * .7f; static V2 Dir(Tank t, float a) => new V2(Mathf.Cos(a * Mathf.Deg2Rad) * t.dir, Mathf.Sin(a * Mathf.Deg2Rad)); static V2 Vel(Tank t, float a, float p) => Dir(t, a) * (3 + 9.5f * p);
    void Fire(float p) { var t = tk[turn]; fired = true; shots++; Snd("cannon", .8f); Shake(.25f); for (int k = 0; k < (kind == 1 ? 3 : 1); k++) sh.Add(new Shell { p = Muzzle(t, t.ang), v = Vel(t, t.ang + (kind == 1 ? (k - 1) * 4 : 0), p), kind = kind, o = kind == 1 ? Box(V3.zero, new V3(.12f, .3f, .12f), White, .04f) : Box(V3.zero, V3.one * (kind == 2 ? .42f : .28f), kind == 2 ? Pink : White, .08f) }); Puff(V3.zero + (V3)Muzzle(t, t.ang), White, 7, 1.5f, .25f); }
    public override void Tick(float dt, In i)
    {
        var t = tk[turn]; n.Left($"나 {Mathf.Max(0, tk[0].hp):0}"); n.Right($"상구 {Mathf.Max(0, tk[1].hp):0}"); n.Top($"{Kinds[kind]}   바람 {(wind < 0 ? "왼쪽" : "오른쪽")} {Mathf.Abs(wind) * 5:0}");
        flag.localScale = new V3(Mathf.Abs(wind) * 1.2f + .1f, 1, 1); flag.position = new V3(wind * .6f, 7.3f, 0);
        if (!fired)
        {
            if (turn == 0) { left -= dt; t.ang = Mathf.Clamp(t.ang + i.move.y * 34 * dt, 5, 88); if (!chOn && Mathf.Abs(i.move.x) > .1f && t.fuel > 0) { t.x = Mathf.Clamp(t.x + i.move.x * 1.2f * dt, -9.4f, -3); t.fuel -= dt; } if (Charge(i, dt, 1.7f, 0, 0, out var p)) Fire(p); }
            else { t.ang = Mathf.MoveTowards(t.ang, aiA, 40 * dt); if ((wait -= dt) < 0 && Mathf.Abs(t.ang - aiA) < .5f) Fire(Mathf.Clamp(aiP, .1f, 1)); }
        }
        for (int k = sh.Count - 1; k >= 0; k--)
        {
            var s = sh[k]; s.v += new V2(wind, -6) * dt; s.p += s.v * dt; s.o.position = s.p; s.o.Rotate(0, 0, -400 * dt); bool hit = false; foreach (var q in tk) if (!hit && (new V2(q.x, H(q.x) + .3f) - s.p).magnitude < .5f) hit = true;
            if (hit || Mathf.Abs(s.p.x) < 10 && s.p.y < H(s.p.x)) { Boom(s); UnityEngine.Object.Destroy(s.o.gameObject); sh.RemoveAt(k); } else if (Mathf.Abs(s.p.x) > 13 || s.p.y < -3) { UnityEngine.Object.Destroy(s.o.gameObject); sh.RemoveAt(k); }
        }
        if (fired && sh.Count == 0 && (wait -= dt) < -.9f) { if (tk[1].hp <= 0 || tk[0].hp <= 0) { End(tk[1].hp <= 0 && tk[0].hp > 0, tk[1].hp <= 0 ? (tk[0].hp > 0 ? $"{shots / 2 + 1}번 쏴서 맞힘" : "둘 다 날아감") : "바람 탓이다"); return; } turn ^= 1; New(); }
        foreach (var q in tk) { q.o.position = new V3(q.x, Mathf.Lerp(q.o.position.y, H(q.x), 1 - Mathf.Exp(-9 * dt)), 0); float sl = Mathf.Atan2(H(q.x + .3f) - H(q.x - .3f), .6f) * Mathf.Rad2Deg; q.o.rotation = Quaternion.Euler(0, 0, sl); q.gun.rotation = Quaternion.Euler(0, 0, q.dir > 0 ? q.ang : 180 - q.ang); }
    }
    void Boom(Shell s) { float r = s.kind == 2 ? 1.25f : s.kind == 1 ? .6f : .9f, dmg = s.kind == 2 ? 48 : s.kind == 1 ? 20 : 38; wait = 0; Dig(s.p.x, s.p.y, r * .8f); Snd("boom", .8f); Shake(.5f); Puff(s.p, C("#f0a040"), 14, 3, .3f, .6f); foreach (var q in tk) { float d = (new V2(q.x, H(q.x) + .3f) - s.p).magnitude; if (d < r + .35f) { float z = dmg * Mathf.Clamp01(1.35f - d / (r + .35f)); q.hp -= z; Pop($"-{z:0}", new V3(q.x, H(q.x) + 1, 0), q == tk[0] ? Sky : Yellow); } } }
    float ba = -1, bpw; public override In Bot(float dt)
    {
        var i = new In(); if (turn != 0 || fired) { ba = -1; return i; } if (ba < 0) { aiErr = .8f; Solve(); aiErr = 1; ba = aiA; bpw = Mathf.Clamp01(aiP); }
        if (!chOn && Mathf.Abs(tk[0].ang - ba) > 1) { i.move.y = Mathf.Sign(ba - tk[0].ang); return i; } return BotCharge(i, dt, () => bpw);
    }
}

// 돌이 물에 닿는 순간마다 누르기
public class Skip : Game
{
    Kid me, foe; Transform stone, ring; int phase, hops, goal, tries = 3, best; float x, y, vx, vy, press = -9, flash, side; V2 at; readonly List<(Transform o, float t)> wave = new List<(Transform, float)>(); float cool;
    public override void Make()
    {
        Yard("모래", 40); Box(new V3(0, -.45f, 62), new V3(160, 1, 120), C("#5aa7c4"), .01f); Box(new V3(0, -.44f, 3), new V3(160, 1, 1.2f), C("#e9f4f2"), .3f); n.cam.backgroundColor = C("#cfe8ee"); for (int i = 0; i < 130; i++) { float z = R(5, 90); Box(new V3(R(-1, 1) * (6 + z * .45f), .065f, z), new V3(R(.8f, 2.8f), .01f, .07f + z * .002f), i % 3 == 0 ? C("#d3edf2") : C("#86c6d8"), .004f); }
        goal = rnd.Next(6, 12); me = new Kid(this, new V2(0, 1), Red, Hair, 1.2f); foe = new Kid(this, new V2(2, .4f), Yellow, Hair, 1.2f); foe.Face(new V2(0, 8)); foe.Put(); stone = Ball(V3.zero, .34f, C("#8b8a88")); stone.localScale = new V3(.4f, .13f, .4f); ring = Ring(V3.zero, 1, .08f, new Color(1, 1, 1, .9f)); Ready(); Say(foe, $"나 {goal}번 튕겼다.", $"{goal}번 넘으면 인정.");
    }
    void Ready() { phase = 0; press = -9; hops = 0; x = 1.6f; y = .9f; side = 0; bw = .8f; }
    public override void Tick(float dt, In i)
    {
        n.Top($"{hops}번"); n.Left($"덕배 {goal}번\n내 기록 {best}번"); n.Right($"돌 {tries}개"); cool -= dt; foe.Walk(V2.zero, dt);
        if (phase == 0)
        {
            me.Pose(chOn ? -40 : 0, chOn ? 70 : 10, 0, 0, chOn ? 12 : 0); ring.gameObject.SetActive(false); stone.position = new V3(.45f, .75f, 1.1f); Cam(new V3(1.4f, 2.7f, -5), new V3(0, .8f, 6), 45);
            if (Charge(i, dt, .8f, .78f, .92f, out var p)) { float q = p > .92f ? .82f : p > .78f ? 1 : .55f + p * .4f; vx = 13.5f * q; vy = 1.1f; phase = 1; side = N(1); me.Pose(60, -90, 0, 0, 20); Snd("whoosh", .7f); if (q == 1) Pop("좋다", me.head.position, Yellow); }
        }
        else if (phase == 1)
        {
            vy -= 9.2f * dt; x += vx * dt; y += vy * dt; var pos = new V3(side * x * .04f, Mathf.Max(y, 0) + .1f, x); stone.position = pos; stone.Rotate(0, 900 * dt, 0); float land = (vy + Mathf.Sqrt(Mathf.Max(0, vy * vy + 2 * 9.2f * y))) / 9.2f;
            ring.gameObject.SetActive(true); ring.position = new V3(side * (x + vx * land) * .04f, .10f, x + vx * land); ring.localScale = V3.one * (.5f + land * 4.5f); Cam(new V3(pos.x + .9f, 2.1f, x - 4.8f), new V3(pos.x, .3f, x + 2.6f), 45);
            if (i.down && cool < 0) { if (land < .19f && vy < 0) press = land; else { cool = .3f; Pop("빠르다", pos, Sky); } }
            if (y <= 0)
            {
                if (press >= 0) Bounce(press); else { late = .10f; phase = 3; vx *= .3f; vy = 0; y = 0; }
            }
        }
        else if (phase == 3)
        {
            // 조금 늦게 눌러도 봐줌
            late -= dt; if (i.down && cool < 0) { phase = 1; vx /= .3f; Bounce(.1f - late); } else if (late < 0) { phase = 2; late = 1.2f; Snd("splash", .8f, .7f); Puff(stone.position, White, 12, 2.4f, .14f); Pop("퐁당", stone.position, Sky); Wave(); stone.gameObject.SetActive(false); ring.gameObject.SetActive(false); tries--; if (hops > best) best = hops; }
        }
        else if ((late -= dt) < 0) { stone.gameObject.SetActive(true); if (best > goal) { End(true, $"{best}번. 덕배가 못 본 척한다"); return; } if (tries == 0) { End(false, $"{best}번. 덕배는 {goal}번"); return; } Ready(); if (hops == 0) Say(foe, "돌을 버렸네.", "납작한 거 주워."); }
        for (int k = wave.Count - 1; k >= 0; k--) { var w = wave[k]; w.t += dt; wave[k] = w; w.o.localScale = V3.one * (.4f + w.t * 3); if (w.t > .8f) { UnityEngine.Object.Destroy(w.o.gameObject); wave.RemoveAt(k); } }
    }
    float late;
    void Wave() { if (!n.fast) wave.Add((Ring(new V3(stone.position.x, .09f, x), 1, .06f, new Color(1, 1, 1, .7f)), 0)); }
    void Bounce(float err) { hops++; score = hops; press = -9; cool = .05f; bool good = err < .055f; vx *= good ? .955f : .86f; float air = Mathf.Max(.27f, .62f - hops * .032f); y = .001f; vy = 9.2f * air / 2; Snd("splash", .5f, 1 + hops * .06f); Puff(new V3(stone.position.x, .1f, x), White, good ? 9 : 5, 1.6f, .1f); Wave(); if (good) Pop("착", stone.position, Yellow); if (vx < 3.2f) { vx = 0; phase = 3; late = 0; } }
    float bErr = 9; public override In Bot(float dt)
    {
        var i = new In(); if (phase == 0) return BotCharge(i, dt, () => .85f + N(.09f)); if (phase == 3) { i.hold = !last; last = i.hold; return i; } if (phase != 1) { bErr = 9; return i; } float land = (vy + Mathf.Sqrt(Mathf.Max(0, vy * vy + 2 * 9.2f * y))) / 9.2f; if (bErr > 8) bErr = .075f + N(.045f); if (vy < 0 && land < bErr) { i.hold = !last; } last = i.hold; if (vy > 0) bErr = 9; return i;
    }
    bool last;
}

public class Yut : Game
{
    static readonly int[][] Road = { new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 0 }, new[] { 5, 20, 21, 22, 23, 24, 15, 16, 17, 18, 19, 0 }, new[] { 10, 25, 26, 22, 27, 28, 0 }, new[] { 22, 27, 28, 0 } };
    class Mal { public int road, at = -1, who; public bool done; public Transform o; public V3 pos; public int Node => at < 0 ? -1 : Road[road][at]; }
    readonly V2[] spot = new V2[29]; readonly Mal[] mal = new Mal[4]; readonly Transform[] stick = new Transform[4]; readonly bool[] flat = new bool[4]; readonly V3[] s0 = new V3[4], s1 = new V3[4]; Kid foe; int turn, phase, pick, steps; float wait = 1, air; bool nak; string word; Transform mark; float sweetAt; readonly List<V3> hop = new List<V3>(); Mal walker;
    static readonly string[] Names = { "빽도", "", "도", "개", "걸", "윷", "모" };
    public override void Make()
    {
        Yard("풀"); Cam(new V3(1.7f, 9.2f, -6.6f), new V3(1.7f, 0, -.25f), 42); Box(new V3(0, .02f, 0), new V3(6.4f, .08f, 6.4f), C("#efe0b8"), .03f); Box(new V3(5.2f, .02f, -.4f), new V3(3.4f, .06f, 4.6f), C("#c8544a"), .03f);
        for (int i = 0; i < 20; i++) { int s = i / 5; float u = i % 5 / 5f * 5.2f - 2.6f; spot[i] = s == 0 ? new V2(2.6f, u) : s == 1 ? new V2(-u, 2.6f) : s == 2 ? new V2(-2.6f, -u) : new V2(u, -2.6f); }
        V2 a = spot[5], b = spot[15], c = spot[10], d = spot[0]; float[] q = { .20f, .36f, .5f, .64f, .80f }; for (int i = 0; i < 5; i++) spot[20 + i] = V2.Lerp(a, b, q[i]); spot[25] = V2.Lerp(c, d, .20f); spot[26] = V2.Lerp(c, d, .36f); spot[27] = V2.Lerp(c, d, .64f); spot[28] = V2.Lerp(c, d, .80f);
        for (int i = 0; i < 4; i++) Rod(V(spot[i * 5], .058f), V(spot[(i + 1) % 4 * 5], .058f), .03f, C("#b39a6a")); Rod(V(a, .058f), V(b, .058f), .03f, C("#b39a6a")); Rod(V(c, .058f), V(d, .058f), .03f, C("#b39a6a")); for (int i = 0; i < 29; i++) { bool big = i == 0 || i == 5 || i == 10 || i == 15 || i == 22; Cyl(V(spot[i], .065f), big ? .72f : .42f, .03f, big ? C("#b8372a") : C("#7a5c3e")); if (big) Cyl(V(spot[i], .075f), .5f, .03f, C("#efe0b8")); }
        for (int k = 0; k < 4; k++) { mal[k] = new Mal { who = k / 2, o = Thing(Lathe(24, 0, 0, .2f, 0, .22f, .05f, .10f, .3f, .15f, .40f, .10f, .5f, 0, .54f), k < 2 ? Red : Blue, null) }; mal[k].pos = Wait(k); stick[k] = Empty(V3.zero); var h = Box(V3.zero, new V3(.24f, .16f, 1.5f), C("#c9a06a"), .07f, stick[k]); Box(new V3(0, .075f, 0), new V3(.2f, .03f, 1.42f), C("#f0dcae"), .01f, stick[k]); if (k == 0) Box(new V3(0, .092f, 0), new V3(.12f, .01f, .12f), Dark, .003f, stick[k]); for (int j = -2; j <= 2; j++) Box(new V3(0, -.082f, j * .22f), new V3(.16f, .01f, .03f), Dark, .003f, stick[k]); s1[k] = new V3(4.3f + k * .6f, .15f, -.4f); stick[k].position = s1[k]; }
        mark = Ring(V3.zero, .75f, .09f, new Color(1, .82f, .2f, .95f)); mark.gameObject.SetActive(false); foe = new Kid(this, new V2(5.2f, 3), Green, Hair, 1.4f); foe.Face(new V2(5, 0)); foe.Put(); sweetAt = R(.55f, .75f); Say(foe, "업고 가면 된다.", "윷은 살살 던져야 돼.", "할머니한테 배웠지.");
    }
    V3 Wait(int k) => new V3(k < 2 ? 3.6f + k * .5f : 5.9f + (k - 2) * .5f, .06f, -3.2f);
    void Throw(float q)
    {
        phase = 1; air = 0; nak = q > .955f; float good = Mathf.Clamp01(1 - Mathf.Abs(q - sweetAt) / .16f); var w = new float[7]; w[0] = .035f; w[2] = .20f - .08f * good; w[3] = .345f - .10f * good; w[4] = .28f + .02f * good; w[5] = .10f + .11f * good; w[6] = .05f + .09f * good; float r = R(0, w.Sum()); int res = 0; for (int i = 0; i < 7; i++) if ((r -= w[i]) < 0) { res = i; break; } if (res == 1) res = 2;
        steps = res == 0 ? -1 : res - 1; word = Names[res]; int fl = res == 0 ? 1 : res == 6 ? 0 : res - 1; for (int k = 0; k < 4; k++) flat[k] = false; if (res == 0) flat[0] = true; else { var id = new List<int> { 0, 1, 2, 3 }; if (fl == 1) id.Remove(0); for (int k = 0; k < fl; k++) { int z = rnd.Next(id.Count); flat[id[z]] = true; id.RemoveAt(z); } }
        for (int k = 0; k < 4; k++) { s0[k] = new V3(5.2f + R(-.2f, .2f), .4f, -2.6f); s1[k] = new V3(4.2f + k * .66f + R(-.1f, .1f), .12f, -.4f + R(-.6f, .6f)); if (nak && k == 3) s1[k] = new V3(7.7f, .1f, R(-1, 1)); } Snd("whoosh", .5f); sweetAt = R(.45f, .8f);
    }
    // 어디로 가는지. 돌아온 값은 (길, 자리, 나갔는지)
    (int road, int at, bool done) Dest(Mal m, int s) { int road = m.at < 0 ? 0 : m.road, at = Mathf.Max(m.at, 0) + s; if (s < 0) { if (m.at <= 0) return (road, m.at, false); } if (at >= Road[road].Length - 1) return (road, Road[road].Length - 1, true); int nd = Road[road][Mathf.Max(at, 0)]; if (road == 0 && nd == 5) return (1, 0, false); if (road == 0 && nd == 10) return (2, 0, false); if (nd == 22) return (3, 0, false); return (road, at, false); }
    List<Mal> Can() { var a = mal.Where(m => m.who == turn && !m.done && (steps > 0 || m.at > 0)).ToList(); if (steps > 0) { var seen = new HashSet<int>(); a = a.Where(m => seen.Add(m.Node)).ToList(); } return a; }
    float Worth(Mal m) { var d = Dest(m, steps); if (d.done) return 50; int nd = Road[d.road][d.at]; float s = mal.Any(o => o.who != turn && !o.done && o.Node == nd && o.at >= 0) ? 40 : 0; s += d.road == 0 ? d.at : d.road == 3 ? 17 : 12 + d.at; if (mal.Any(o => o.who == turn && o != m && !o.done && o.at >= 0 && o.Node == nd)) s += 6; return s + R(0, 4); }
    void Go(Mal m)
    {
        var d = Dest(m, steps); walker = m; hop.Clear(); int road = m.at < 0 ? 0 : m.road, at = Mathf.Max(m.at, 0); if (steps < 0) hop.Add(V(spot[Road[d.road][Mathf.Max(d.at, 0)]], .09f)); else for (int k = 1; k <= steps && at + k < Road[road].Length; k++) hop.Add(V(spot[Road[road][at + k]], .09f)); if (d.done) hop.Add(new V3(m.who == 0 ? 3.6f : 6.3f, .06f, 3 + rnd.Next(2) * .5f));
        var pack = mal.Where(o => o.who == turn && !o.done && (o == m || m.at >= 0 && o.at >= 0 && o.Node == m.Node)).ToList(); foreach (var o in pack) { o.road = d.road; o.at = d.at; o.done = d.done; } phase = 3; wait = 0; mark.gameObject.SetActive(false);
    }
    public override void Tick(float dt, In i)
    {
        n.Left($"나 {mal.Count(m => m.who == 0 && m.done)} / 2"); n.Right($"상구 {mal.Count(m => m.who == 1 && m.done)} / 2"); n.Top(turn == 0 ? phase == 0 ? "내 차례" : word ?? "" : phase == 0 ? "상구 차례" : word ?? ""); foe.Walk(V2.zero, dt); wait -= dt;
        if (phase == 0) { if (turn == 0) { if (Charge(i, dt, .85f, sweetAt - .08f, sweetAt + .08f, out var q)) Throw(q); } else if (wait < 0) Throw(sweetAt + N(.2f)); }
        else if (phase == 1)
        {
            air += dt / .9f; for (int k = 0; k < 4; k++) { float u = Mathf.Clamp01(air * (1 + k * .06f)); var p = V3.Lerp(s0[k], s1[k], u); p.y += Mathf.Sin(u * Mathf.PI) * 2.6f; stick[k].position = p; stick[k].rotation = Quaternion.Euler(0, k * 9 - 14, u < 1 ? u * 900 + k * 60 : flat[k] ? 0 : 180); }
            if (air >= 1)
            {
                phase = 2; wait = .7f; Snd("wood", .9f, .7f); Shake(.2f); if (nak) { n.Big("낙"); phase = 4; wait = 1; if (turn == 0) Say(foe, "멍석 밖이다. 낙.", "힘이 남아도네."); return; }
                n.Big(word, .9f); if (steps >= 4) { Bip(520, 1300, .3f); if (turn == 1) Say(foe, $"{word}!", "한 번 더."); } var a = Can(); if (a.Count == 0) { phase = 4; wait = .8f; return; } pick = 0; if (turn == 1) pick = a.IndexOf(a.OrderByDescending(Worth).First());
            }
        }
        else if (phase == 2)
        {
            var a = Can(); pick = Mathf.Clamp(pick, 0, a.Count - 1); if (turn == 0 && a.Count > 1) { if (i.l || i.r) { pick = (pick + 1) % a.Count; Snd("click", .5f); } } var m = a[pick]; var d = Dest(m, steps); mark.gameObject.SetActive(true); mark.position = d.done ? V(spot[0], .1f) : V(spot[Road[d.road][Mathf.Max(d.at, 0)]], .11f); mark.localScale = V3.one * (1 + .12f * Mathf.Sin(t * 9)); m.pos.y = .09f + Mathf.Abs(Mathf.Sin(t * 6)) * .12f;
            if (turn == 0 ? i.down || a.Count == 1 && wait < 0 : wait < 0) Go(m);
        }
        else if (phase == 3)
        {
            var pack = mal.Where(o => o == walker || o.who == walker.who && o.at == walker.at && o.road == walker.road && o.done == walker.done && (o.pos - walker.pos).magnitude < .4f).ToList(); if (hop.Count > 0) { wait += dt; var to = hop[0]; var p = V3.MoveTowards(new V3(walker.pos.x, .09f, walker.pos.z), to, dt * 6); foreach (var o in pack) o.pos = p + V3.up * Mathf.Min(.25f, (to - p).magnitude * .5f); if ((to - p).magnitude < .01f) { hop.RemoveAt(0); Snd("wood", .4f, 1.3f); } }
            else
            {
                bool again = steps >= 4; if (!walker.done && walker.at >= 0) { var hit = mal.Where(o => o.who != walker.who && !o.done && o.at >= 0 && o.Node == walker.Node).ToList(); foreach (var o in hit) { o.at = -1; o.road = 0; o.pos = Wait(Array.IndexOf(mal, o)); } if (hit.Count > 0) { again = true; Pop("잡았다", walker.pos, turn == 0 ? Yellow : Sky); Shake(.4f); Snd("slap", .8f); if (turn == 1) Say(foe, "집에 가라.", "처음부터 다시."); else Say(foe, "아 거의 다 갔는데.", "이건 아니지."); } }
                if (mal.Count(m => m.who == turn && m.done) == 2) { End(turn == 0, turn == 0 ? "말 두 개 다 나감" : "상구가 먼저 나감"); return; } if (!again) turn ^= 1; phase = 0; wait = .8f; word = null;
            }
        }
        else if (wait < 0) { turn ^= 1; phase = 0; wait = .8f; word = null; }
        for (int k = 0; k < 4; k++) { var m = mal[k]; bool two = mal.Any(o => o != m && o.who == m.who && (o.pos - m.pos).magnitude < .1f && Array.IndexOf(mal, o) < k); m.o.position = m.pos + (two ? new V3(.16f, .1f, 0) : V3.zero); }
    }
    public override In Bot(float dt) { var i = new In(); if (turn != 0) return i; if (phase == 0) return BotCharge(i, dt, () => sweetAt + N(.12f)); if (phase == 2 && wait < 0) { var a = Can(); int w = a.IndexOf(a.OrderByDescending(Worth).First()); if (w != pick && !chose) { i.r = true; } else i.hold = true; chose = !chose; } return i; }
    bool chose;
}
