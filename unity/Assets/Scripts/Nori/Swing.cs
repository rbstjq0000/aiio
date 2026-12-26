using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using V2 = UnityEngine.Vector2;
using V3 = UnityEngine.Vector3;

// 손맛 다섯: 놀이터

// 꼭대기가 대장 자리. 옆 칸에 온 애를 간지럽히면 두 칸 미끄러짐
public class Jungle : Game
{
    class Ape { public Kid k; public string who; public int x, y; public V2 from; public float u = 1, stun, cool, wind, sat, think, pace; public bool fell; }
    readonly Ape[] a = new Ape[3]; int[] half; readonly HashSet<int> wet = new HashSet<int>(); readonly int[] far = new int[64]; const float Sx = .92f, Sy = .80f, Need = 15; float cheer; Transform crown;
    bool Is(int x, int y) => y >= 0 && y < 6 && Mathf.Abs(x) <= half[y]; static int Id(int x, int y) => y * 8 + x + 3; static V2 At(float x, float y) => new V2(x * Sx, .22f + y * Sy);
    public override void Make()
    {
        Yard("모래"); Cam(new V3(0, 3.3f, -11), new V3(0, 2.72f, 0), 36); half = Any(new[] { 3, 3, 2, 2, 1, 0 }, new[] { 3, 2, 2, 1, 1, 0 }, new[] { 3, 3, 3, 2, 1, 0 }); Color[] c = { C("#4f93c0"), C("#4f93c0"), C("#e6b53c"), C("#e6b53c"), C("#d8562f"), C("#d8562f") };
        while (wet.Count < 3) { int y = rnd.Next(1, 4), x = rnd.Next(-half[y], half[y] + 1); if (x != 0) wet.Add(Id(x, y)); }
        for (int z = 0; z < 3; z++) for (int y = 0; y < 6; y++)
            {
                if (z == 2 && y == 5) continue; var q = z == 0 ? c[y] : Color.Lerp(c[y], C("#dcc79c"), .25f + z * .18f); float d = z * .85f; var l = At(-half[y], y); var r = At(half[y], y); if (half[y] > 0) Rod(new V3(l.x, l.y, d), new V3(r.x, r.y, d), .07f, q);
                for (int x = -half[y]; x <= half[y]; x++) { var p = At(x, y); Rod(new V3(p.x, y == 0 ? 0 : At(0, y - 1).y, d), new V3(p.x, p.y, d), .07f, q); if (z < 2 && (y < 5 || z < 1)) Rod(new V3(p.x, p.y, d), new V3(p.x, p.y, d + .85f), .055f, q); }
            }
        foreach (var w in wet) { var p = At(w % 8 - 3, w / 8); Ball(new V3(p.x, p.y, -.02f), .22f, new Color(.55f, .82f, 1, .75f), null, 2); Rod(new V3(p.x - .3f, p.y, -.01f), new V3(p.x + .3f, p.y, -.01f), .10f, Sky); }
        for (int k = 0; k < 64; k++) far[k] = 99; var todo = new Queue<(int x, int y)>(); far[Id(0, 5)] = 0; todo.Enqueue((0, 5)); while (todo.Count > 0) { var (x, y) = todo.Dequeue(); foreach (var (X, Y) in Next(x, y)) if (far[Id(X, Y)] == 99 && !wet.Contains(Id(X, Y))) { far[Id(X, Y)] = far[Id(x, y)] + 1; todo.Enqueue((X, Y)); } }
        string[] nm = { "나", "덕배", "상구" }; Color[] s = { Red, Yellow, Green }; int[] at = { 0, -3, 3 }; for (int k = 0; k < 3; k++) { a[k] = new Ape { k = new Kid(this, V2.zero, s[k], Hair, 1.2f), who = nm[k], x = at[k], y = 0, from = At(at[k], 0), pace = k == 0 ? .25f : R(.28f, .36f), think = R(.1f, .5f) }; }
        crown = Empty(V3.zero); for (int k = 0; k < 5; k++) Box(new V3(Mathf.Cos(k * 1.257f) * .15f, .08f, Mathf.Sin(k * 1.257f) * .15f), new V3(.08f, .16f, .05f), C("#f7cf5a"), .02f, crown); Say(a[1].k, "꼭대기는 원래 내 자리야.", "대장은 나다."); foreach (var q in a) Place(q);
    }
    IEnumerable<(int, int)> Next(int x, int y) { if (Is(x + 1, y)) yield return (x + 1, y); if (Is(x - 1, y)) yield return (x - 1, y); if (Is(x, y + 1)) yield return (x, y + 1); if (Is(x, y - 1)) yield return (x, y - 1); }
    bool Taken(int x, int y, Ape me) => a.Any(q => q != me && q.x == x && q.y == y);
    static bool Near(Ape p, Ape q) => p != q && Mathf.Abs(p.x - q.x) <= 1 && Mathf.Abs(p.y - q.y) <= 1;
    bool Move(Ape q, int x, int y) { if (!Is(x, y) || Taken(x, y, q)) return false; q.from = At(q.x, q.y); q.x = x; q.y = y; q.u = 0; q.fell = false; if (q == a[0]) Snd("tin", .10f, R(1.5f, 1.9f)); return true; }
    void Drop(Ape o, int rows)
    {
        o.wind = 0; o.stun = rows > 1 ? 1.15f : .35f; int y = Mathf.Max(0, o.y - rows), x = o.x; for (int k = 0; k < 4 && Taken(x, y, o); k++) x = Mathf.Clamp(o.x + (k % 2 == 0 ? 1 : -1) * (1 + k / 2), -half[y], half[y]); o.from = At(o.x, o.y); o.x = x; o.y = y; o.u = 0; o.fell = true;
    }
    void Tickle(Ape q)
    {
        q.cool = q == a[0] ? 1 : 1.2f; Snd("rustle", .5f, 1.4f); bool hit = false; foreach (var o in a) if (Near(q, o) && o.stun <= 0 && !(o.u < .5f && o.fell)) { bool top = o.y == 5; if (q == a[0] && o.wind <= 0 && !top && Luck(.42f)) { hit = true; Pop("안 간지러움", o.k.head.position, White); o.cool = Mathf.Min(o.cool, .15f); continue; } Drop(o, 2); hit = true; Pop(o == a[0] ? "으하학" : "간질", o.k.head.position, o == a[0] ? Sky : Yellow); if (o == a[0]) Shake(.35f); else if (q == a[0]) Say(o.k, "아 하지 마.", "겨드랑이는 반칙이지.", "잠깐만, 잠깐만."); if (top) Bip(300, 900, .15f); }
        if (!hit && q == a[0]) Pop("허공", q.k.head.position, Sky);
    }
    public override void Tick(float dt, In i)
    {
        var top = a.FirstOrDefault(q => q.y == 5 && q.u >= 1); foreach (var q in a) { q.cool -= dt; q.stun -= dt; if (q.u < 1) { q.u += dt / (q.fell ? .34f : q.pace); if (q.u >= 1 && wet.Contains(Id(q.x, q.y))) { Pop("미끌", q.k.head.position, Sky); Drop(q, 1); } } }
        if (top != null) { float w = top.sat; top.sat += dt; if ((int)top.sat != (int)w) Bip(top == a[0] ? 660 + top.sat * 22 : 300, top == a[0] ? 700 + top.sat * 22 : 280, .07f, .12f); if (top.sat >= Need) { End(top == a[0], top == a[0] ? "오늘 대장은 나" : $"{top.who}가 대장 됨"); return; } }
        n.Top(top == null ? "꼭대기가 비었다" : top == a[0] ? $"대장  {Need - top.sat:0}초만 더" : $"{top.who}가 대장"); n.Left($"나 {a[0].sat:0} / {Need:0}초"); n.Right($"덕배 {a[1].sat:0}   상구 {a[2].sat:0}");
        var me = a[0]; if (me.stun <= 0) { if (i.down && me.cool <= 0) Tickle(me); if (me.u >= 1 && i.move.magnitude > .4f) { bool h = Mathf.Abs(i.move.x) > Mathf.Abs(i.move.y); int sx = i.move.x > 0 ? 1 : -1, sy = i.move.y > 0 ? 1 : -1; if (!(h ? Move(me, me.x + sx, me.y) : Move(me, me.x, me.y + sy)) && !h && sy > 0 && me.x != 0 && !Is(me.x, me.y + 1)) Move(me, me.x - Math.Sign(me.x), me.y); } }
        for (int k = 1; k < 3; k++)
        {
            var q = a[k]; if (q.stun > 0 || q.u < 1) { q.wind = 0; continue; }
            if (q.wind > 0) { if ((q.wind -= dt) <= 0) Tickle(q); continue; } bool on = q.y == 5; if (q.cool <= 0 && a.Any(o => Near(q, o) && o.stun <= 0 && (o.y == 5 || on || Luck(dt * .5f))) && Luck(dt * (on ? 1.9f : 3.4f))) { q.wind = R(.36f, .60f); continue; } if (on) continue;
            if ((q.think -= dt) < 0) { q.think = R(.02f, .20f); int best = far[Id(q.x, q.y)]; (int x, int y) to = (q.x, q.y); foreach (var (x, y) in Next(q.x, q.y)) if (!Taken(x, y, q) && far[Id(x, y)] < best) { best = far[Id(x, y)]; to = (x, y); } if (to != (q.x, q.y)) Move(q, to.x, to.y); else if (Luck(.2f)) { var s = Next(q.x, q.y).Where(z => !Taken(z.Item1, z.Item2, q) && far[Id(z.Item1, z.Item2)] < 90).ToArray(); if (s.Length > 0) { var z = Any(s); Move(q, z.Item1, z.Item2); } } }
        }
        foreach (var q in a) Place(q); crown.gameObject.SetActive(top != null); if (top != null) { crown.position = top.k.head.position + V3.up * .26f; crown.Rotate(0, 60 * dt, 0); }
    }
    void Place(Ape q)
    {
        float u = Mathf.Clamp01(q.u); var p = V2.Lerp(q.from, At(q.x, q.y), q.fell ? u * u : Mathf.SmoothStep(0, 1, u)); bool sit = q.y == 5 && q.u >= 1; q.k.p = new V2(p.x, sit ? .05f : -.20f); q.k.y = p.y - (sit ? .34f : .02f); q.k.yaw = sit ? 180 : 0; q.k.tilt = q.stun > 0 ? Mathf.Sin(t * 30) * 9 : 0; float s = Mathf.Sin(t * 5 + q.x), m = q.u < 1 ? Mathf.Sin(q.u * Mathf.PI) * 45 : 0; bool odd = (q.x + q.y & 1) == 0;
        if (sit) { q.k.Pose(0, 0); q.k.Ride(s * 3); if (q.wind > 0 || q.cool > (q == a[0] ? .75f : .95f)) for (int h = 0; h < 2; h++) q.k.arm[h].localRotation = Quaternion.Euler(-60 + Mathf.Sin(t * 40 + h * 2) * 30, 0, h == 0 ? -50 : 50); } else if (q.stun > 0) q.k.Pose(-172, -172, 14, -10, 0); else if (q.wind > 0 || q.cool > (q == a[0] ? .75f : .95f)) q.k.Pose(-160 + Mathf.Sin(t * 42) * 34, -160 + Mathf.Cos(t * 42) * 34, -10, 12, 0); else q.k.Pose(-158 + (odd ? m : 0), -158 + (odd ? 0 : m), odd ? -m : -8, odd ? 8 : -m, 0);
    }
    float bt2; public override In Bot(float dt)
    {
        var i = new In(); var me = a[0]; if (me.stun > 0) return i; bool on = me.y == 5 && me.u >= 1; if (me.cool <= 0 && a.Any(o => Near(me, o) && o.stun <= 0 && (on ? o.wind > 0 || Luck(.02f) : o.y >= me.y)) && Luck(dt * 6)) { i.hold = true; return i; } if (on || me.u < 1 || (bt2 -= dt) > 0) return i; bt2 = .05f;
        int best = far[Id(me.x, me.y)]; foreach (var (x, y) in Next(me.x, me.y)) if (!Taken(x, y, me) && far[Id(x, y)] < best) { best = far[Id(x, y)]; i.move = new V2(x - me.x, y - me.y); } return i;
    }
}

// 내가 경찰. 도둑 다섯을 정글짐 밑에 가둠. 남은 도둑이 손대면 다 풀려남
public class Cops : Field
{
    class Thief { public Kid k; public bool jail; public float safe, breath = 1; public V2 to; } readonly List<Thief> th = new List<Thief>(); Kid me, pal; bool guard; float left = 80; V2 jail; int freed; const int Many = 5;
    public override void Make()
    {
        Yard("흙"); fw = 7.2f; fd = 4.4f; Cam(new V3(0, 11.2f, -8.8f), new V3(0, 0, -.2f), 41); jail = Any(new V2(-4.8f, 1.9f), new V2(4.8f, 1.7f), new V2(0, 2.1f)); for (int x = -1; x <= 1; x++) for (int z = -1; z <= 1; z++) { var p = jail + new V2(x, z) * .85f; Rod(V(p, 0), V(p, 1.7f), .06f, C("#4f93c0")); } for (int y = 1; y <= 2; y++) for (int x = -1; x <= 1; x++) { float h = y * .85f; Rod(V(jail + new V2(x, -1) * .85f, h), V(jail + new V2(x, 1) * .85f, h), .055f, C("#e6b53c")); Rod(V(jail + new V2(-1, x) * .85f, h), V(jail + new V2(1, x) * .85f, h), .055f, C("#e6b53c")); } Ring(V(jail, .02f), 2.9f, .06f, White);
        V2[] at = { new V2(-2.4f, -1.6f), new V2(2.6f, -1.8f), new V2(-5.2f, -2.4f), new V2(5.4f, -1.4f), new V2(-2.4f, 1.8f), new V2(2.5f, 1.9f) }; int put = 0; foreach (var q in at.OrderBy(_ => rnd.Next())) { if (put >= 4 || (q - jail).magnitude < 2.6f) continue; var p = q + new V2(R(-.3f, .3f), R(-.3f, .3f)); if (put == 0) Slide(p); else if (put == 1) Seesaw(p); else if (put == 2) { wall.Add(new Rect(p - V2.one * .42f, V2.one * .84f)); Tree(p, 1.15f); } else Block(p, new V2(1.8f, .55f), .42f, C("#a8763f"), .06f); put++; }
        me = new Kid(this, new V2(-.6f, -.2f), Red, Hair, 1.35f); Ring(new V3(0, .03f, 0), 1, .08f, Yellow, me.r); pal = new Kid(this, new V2(.8f, -.2f), Yellow, Hair, 1.35f); foreach (var k in new[] { me, pal }) { Cyl(new V3(0, 1.20f, 0), .40f, .10f, C("#2c3a5e"), k.r); Box(new V3(0, 1.17f, .20f), new V3(.26f, .03f, .16f), C("#2c3a5e"), .01f, k.r); }
        Color[] c = { Green, Pink, Sky, C("#9a7ac0"), C("#e8e2d4") }; for (int i = 0; i < Many; i++) { V2 p; do p = Open(); while ((p - me.p).magnitude < 3.6f || (p - jail).magnitude < 2.4f); th.Add(new Thief { k = new Kid(this, p, c[i], Hair, 1.25f, i == 1 || i == 3) }); } Say(pal, "내가 지킬까, 쫓을까?", "하나, 둘, 셋. 잡으러 간다.");
    }
    void Slide(V2 p) { wall.Add(new Rect(p - new V2(1, .4f), new V2(2, .8f))); Rod(V(p + new V2(-.9f, 0), .10f), V(p + new V2(.55f, 0), 1.15f), .1f, Dark); var s = Box(V(p + new V2(-.18f, 0), .66f), new V3(1.85f, .06f, .62f), C("#d8562f"), .02f); s.rotation = Quaternion.Euler(0, 0, 36); Box(V(p + new V2(.72f, 0), 1.15f), new V3(.42f, .06f, .62f), C("#d8562f"), .02f); for (int k = -1; k <= 1; k += 2) { Rod(V(p + new V2(.92f, k * .28f), 0), V(p + new V2(.92f, k * .28f), 1.6f), .06f, C("#4f93c0")); Rod(V(p + new V2(.52f, k * .28f), 0), V(p + new V2(.52f, k * .28f), 1.6f), .06f, C("#4f93c0")); } }
    void Seesaw(V2 p) { wall.Add(new Rect(p - new V2(1.1f, .3f), new V2(2.2f, .6f))); var b = Box(V(p, .42f), new V3(2.5f, .07f, .28f), C("#4f9a5b"), .03f); b.rotation = Quaternion.Euler(0, 0, 14); Cyl(V(p, .2f), .3f, .42f, C("#8a8f96")); }
    public override void Tick(float dt, In i)
    {
        left -= dt; int held = th.Count(q => q.jail); n.Top($"도둑 {held} / {Many}"); n.Left($"{Mathf.CeilToInt(left)}초"); n.Right(guard ? "덕배 지키는 중" : "덕배 쫓는 중"); if (i.down) { guard = !guard; Snd("click", .6f); if (guard) Say(pal, "알았어, 지킬게.", "여긴 나한테 맡겨."); else Say(pal, "나도 잡으러 간다.", "간다."); }
        me.Walk(i.move * 3.3f, dt); me.p = Keep(me.p); var free = th.Where(q => !q.jail).ToList(); { var near = free.OrderBy(q => (q.k.p - jail).magnitude).FirstOrDefault(); V2 v = V2.zero; if (guard) { if (near != null && (near.k.p - jail).magnitude < 2.4f) v = Way(pal.p, near.k.p) * 2.9f; else { var h = jail + (near != null ? (near.k.p - jail).normalized : V2.down) * 1.5f; if ((h - pal.p).magnitude > .25f) v = Way(pal.p, h) * 2.4f; } } else { var g = free.OrderBy(q => (q.k.p - pal.p).magnitude - (q.k.p - me.p).magnitude * .5f).FirstOrDefault(); if (g != null) v = Way(pal.p, g.k.p) * 2.75f; } pal.Walk(v, dt); pal.p = Keep(pal.p); }
        float open = Mathf.Min((me.p - jail).magnitude, (pal.p - jail).magnitude); var hero = held > 0 && open > 1.6f ? free.OrderBy(q => (q.k.p - jail).magnitude).FirstOrDefault() : null; int slot = 0;
        foreach (var q in th)
        {
            q.safe -= dt; if (q.jail) { var s = jail + new V2((slot % 3 - 1) * .55f, slot / 3 * .5f - .2f); slot++; var g = s - q.k.p; if (g.magnitude > .12f) q.k.Walk(g.normalized * 5.5f, dt); else { q.k.Walk(V2.zero, dt); q.k.yaw = Mathf.MoveTowardsAngle(q.k.yaw, 180, 300 * dt); } continue; }
            var c = (me.p - q.k.p).magnitude < (pal.p - q.k.p).magnitude ? me : pal; var away = q.k.p - c.p; float l = away.magnitude; V2 v; if (l < 2.9f && !(q == hero && (q.k.p - jail).magnitude < l)) { q.breath = Mathf.Max(0, q.breath - dt * .25f); v = away.normalized; if (Mathf.Abs(q.k.p.x) > fw - .7f) v.x = -Mathf.Sign(q.k.p.x) * .8f; if (Mathf.Abs(q.k.p.y) > fd - .7f) v.y = -Mathf.Sign(q.k.p.y) * .8f; v = Way(q.k.p, q.k.p + v) * (q.breath > .02f ? 3.45f : 2.72f); }
            else { q.breath = Mathf.Min(1, q.breath + dt * .28f); if (q == hero) v = Way(q.k.p, jail) * 3.2f; else { if ((q.to - q.k.p).magnitude < .5f || q.to == V2.zero || (q.to - jail).magnitude < 2) q.to = Open(); v = Way(q.k.p, q.to) * 1.5f; } } q.k.Walk(v, dt); q.k.p = Keep(q.k.p);
            if (q.safe <= 0 && ((q.k.p - me.p).magnitude < .66f || (q.k.p - pal.p).magnitude < .52f)) { q.jail = true; q.breath = 1; Snd("slap", .8f); Shake(.3f); Pop("잡았다", q.k.head.position, Yellow); Bip(500, 900, .12f); if (th.All(z => z.jail)) { End(true, freed == 0 ? $"{80 - left:0}초. 한 명도 안 놓침" : $"{80 - left:0}초 만에 다 잡음"); return; } Say(q.k, "아 안 닿았어.", "신발끈 풀렸다니까.", "야 살려 줘."); }
            else if (held > 0 && (q.k.p - jail).magnitude < 1.0f) { foreach (var z in th) if (z.jail) { z.jail = false; z.safe = 1.4f; z.to = Open(); z.breath = 1; } freed++; held = 0; Snd("yay", .3f, 1.4f); Shake(.4f); n.Big("탈옥", .8f); Say(q.k, "다 튀어.", "나왔다."); Say(pal, "아 누가 지키랬잖아.", "야, 뒤에."); }
        }
        if (left <= 0) End(false, $"{th.Count(q => !q.jail)}명 놓침. 종 쳤다");
    }
    public override In Bot(float dt) { var i = new In(); int held = th.Count(q => q.jail); if (held > 0 != guard && Luck(dt * 2)) i.hold = true; var g = th.Where(q => !q.jail).OrderBy(q => (q.k.p - me.p).magnitude + q.breath * 1.5f + Mathf.Min(2, (q.k.p - jail).magnitude) * .4f).FirstOrDefault(); if (g != null) i.move = Way(me.p, g.k.p); return i; }
}

// 돌아볼 때 움직이면 걸림. 달리다 멈추면 휘청거려서 중심도 잡아야 함. 등을 치면 줄까지 튐
public class Mugung : Game
{
    static readonly string[] Line = { "무", "무궁", "무궁화", "무궁화 꽃", "무궁화 꽃이", "무궁화 꽃이 피", "무궁화 꽃이 피었", "무궁화 꽃이 피었습", "무궁화 꽃이 피었습니", "무궁화 꽃이 피었습니다" }; static readonly int[] Tone = { 0, 0, 0, -3, 0, 0, -3, -3, -5, 0 };
    Kid me, tag; readonly List<Kid> pals = new List<Kid>(); readonly float[] pz = new float[3], ps = new float[3]; readonly bool[] pc = new bool[3]; float z, v, lean, lv, wait, look, zt, tv; int phase, at, life = 2, foot; readonly float[] gap = new float[10]; const float D = 16; float x0 = -.35f; bool sure; string said = "";
    public override void Make()
    {
        Yard("흙", 80); for (int k = -1; k <= 1; k += 2) for (int j = 0; j < 6; j++) Tree(new V2(k * R(4.6f, 7), 2 + j * 3.4f), R(1.1f, 1.6f)); Rod(new V3(-3.4f, .01f, 0), new V3(3.4f, .01f, 0), .07f, White); Cyl(new V3(0, 2, D + .75f), .34f, 4, C("#8f8a80")); Box(new V3(0, 1.1f, D + .57f), new V3(.36f, .3f, .03f), C("#f2ead6"), .01f); me = new Kid(this, new V2(x0, 0), Red, Hair, 1.3f); tag = new Kid(this, new V2(0, D), Yellow, Hair, 1.5f); Color[] c = { Green, Pink, Sky }; float[] x = { -2.7f, 2.0f, 3.3f }; for (int k = 0; k < 3; k++) { pals.Add(new Kid(this, new V2(x[k], 0), c[k], Hair, 1.25f, k == 1)); ps[k] = R(1.2f, 1.9f); } Chant(); wait = 1.3f; View();
    }
    // 부르는 빠르기를 매번 바꿈. 끝을 몰아치거나 끝 글자 앞에서 뜸을 들임
    void Chant() { at = -1; said = ""; float b = R(.11f, .27f); int w = rnd.Next(4); for (int k = 0; k < 10; k++) gap[k] = b * (w == 0 ? 1 : w == 1 ? Mathf.Lerp(1.6f, .42f, k / 9f) : w == 2 ? Mathf.Lerp(.6f, 1.35f, k / 9f) : k == 9 ? 3.4f : .85f); wait = R(.35f, .8f); phase = 0; }
    void View() { if (phase < 2) Cam(new V3(1.0f, 2.9f, z - 4.6f), new V3(.1f, 1.0f, z + 5), 42); else Cam(new V3(1.5f, 2.6f, z - 5.6f), new V3(0, .9f, z + 1.4f), 44); }
    public override void Tick(float dt, In i)
    {
        n.Left($"기회 {life}"); View(); if (t > 95 && phase < 2) { End(false, "해 졌다. 다들 집에 감"); return; }
        if (phase < 2)
        {
            float want = i.hold ? 3.1f : i.move.y > .3f ? 1.65f : 0; v = Mathf.MoveTowards(v, want, dt * (want > v ? 7 : v > 1.8f ? 5 : 9)); z += v * dt; n.Right($"{Mathf.Max(0, D - .8f - z):0}걸음"); n.Top(said == "" ? "..." : said);
            if (phase == 0)
            {
                tag.Walk(V2.zero, dt); tag.yaw = Mathf.MoveTowardsAngle(tag.yaw, 0, 900 * dt); tag.Pose(-165, -165, 0, 0, 8); lean = Mathf.MoveTowards(lean, 0, dt * 3); lv = 0;
                if ((wait -= dt) < 0) { at++; if (at < 10) { said = Line[at]; wait = gap[Mathf.Min(9, at + 1)]; if (at == 9) wait = .05f; float f = 392 * Mathf.Pow(2, Tone[at] / 12f); Bip(f, f, .11f, .22f); } else { phase = 1; look = R(1.0f, 2.3f); wait = 0; lv = (Luck(.5f) ? 1 : -1) * (.16f + v * .24f); sure = false; Snd("whoosh", .6f, 1.3f); for (int k = 0; k < 3; k++) if (!pc[k] && Luck(.13f)) { pc[k] = true; Pop("걸렸다", pals[k].head.position, Sky); } } }
                if (z >= D - .8f) { phase = 2; wait = .55f; zt = D; v = 1.6f; tv = 0; Snd("slap", 1); Shake(.5f); n.Slow(.25f); n.Big("튀어", .8f); Pop("탁", tag.head.position, Yellow); Say(tag, "야!", "거기 서."); for (int k = 0; k < 3; k++) pc[k] = false; return; }
            }
            else
            {
                wait += dt; tag.yaw = Mathf.MoveTowardsAngle(tag.yaw, 180, 1100 * dt); tag.Pose(0, 0); lv += (lean * 2.4f + i.move.x * 5.2f) * dt; lean += lv * dt; n.Gauge(.5f + lean * .5f, .18f, .82f); bool move = wait > .24f && v > .14f, fall = Mathf.Abs(lean) >= 1;
                if (move || fall) { life--; Shake(.5f); Snd("slap", .8f, .7f); Pop(fall ? "휘청" : "움직였다", me.head.position, Sky); Say(tag, "너 나와.", "봤다. 발 움직였어.", "숨 쉬는 것도 봤어."); if (life <= 0) { End(false, $"{Mathf.Max(1, D - .8f - z):0}걸음 남기고 걸림"); return; } z = Mathf.Max(0, z - 5); v = 0; lean = lv = 0; look = .5f; n.Big("뒤로 다섯 걸음", .9f); }
                if (!sure && wait > .7f) { sure = true; if (Luck(.4f)) Say(tag, "누가 웃었어.", "다 보인다.", "흠."); } if (wait > look) Chant();
            }
            z = Mathf.Max(0, z); me.p = new V2(x0, z); me.tilt = -lean * 26; me.yaw = 0; if (v > .1f) me.Walk(new V2(0, v), dt, false); else if (phase == 1) me.Pose(-50 - lean * 40, 40 - lean * 40, -28, 22, 6); else me.Walk(V2.zero, dt);
            for (int k = 0; k < 3; k++) { var p = pals[k]; if (pc[k]) { p.p = V2.MoveTowards(p.p, new V2(1 + k * .75f, D - .1f), dt * 4); p.yaw = 180; p.Pose(-60, -60); continue; } if (phase == 0 && at >= 0 && pz[k] < D - 3) { pz[k] += ps[k] * dt; p.p.y = pz[k]; p.Walk(new V2(0, ps[k]), dt, false); p.yaw = 0; } else if (phase == 1) p.Pose(-40, 50, -25, 20, 5); }
            return;
        }
        // 등을 쳤으면 A랑 D를 번갈아 눌러 줄까지
        n.Top("줄까지 달리기"); n.Right($"{Mathf.Max(0, z):0}걸음"); if (i.l && foot != 1 || i.r && foot != 2) { foot = i.l ? 1 : 2; v = Mathf.Min(4.7f, v + .82f); Snd("step", .3f, R(.9f, 1.2f)); } v *= Mathf.Exp(-.95f * dt); z -= v * dt; me.p = new V2(x0, z); me.tilt = 0; me.yaw = 180; me.Walk(new V2(0, -v), dt, false); me.yaw = 180; me.Put();
        if ((wait -= dt) < 0) tv = Mathf.MoveTowards(tv, 4.1f, dt * 9); zt -= tv * dt; tag.p = new V2(.15f, zt); tag.Walk(new V2(0, -tv), dt, false); tag.yaw = 180; tag.Put(); for (int k = 0; k < 3; k++) { var p = pals[k]; p.p.y = Mathf.MoveTowards(p.p.y, -2, dt * 4.4f); p.Walk(new V2(0, -4), dt, false); p.yaw = 180; p.Put(); }
        if (z <= 0) End(true, $"등 치고 줄까지. {t:0}초"); else if (zt - z < .5f) End(false, "다 와서 잡힘");
    }
    float bs = .7f, bn; bool bf; public override In Bot(float dt)
    {
        var i = new In(); if (phase == 2) { if ((bn -= dt) < 0) { bn = R(.13f, .21f); bf = !bf; i.l = bf; i.r = !bf; } return i; } if (phase == 1) { float w = lean + lv * .45f; if (w > .10f) i.move.x = -1; else if (w < -.10f) i.move.x = 1; bs = R(.35f, .85f); return i; } if (at < 0) return i; float u = (at + 1) / 10f; if (u < bs) i.hold = true; else if (u < Mathf.Min(.95f, bs + .25f)) i.move.y = 1; return i;
    }
}

// 땅에 그린 오징어. 깨금발로 허리를 건너면 두 발로 다닐 수 있고, 밑으로 들어가 머리를 밟으면 만세
public class Squid : Field
{
    class Def { public Kid k; public V2 v, home; public float wind, cool, sit; } readonly Def[] d = new Def[2]; Kid me; V2 mv; int phase, life = 3, foot; bool mid; float cool, wait, hop, stuck; static readonly V2 Head = new V2(0, 3.2f); const float W = 2.3f, S0 = -4.1f, S1 = -.80f, T0 = .20f, T1 = 2.6f, Rh = .95f, Gate = .75f; V2 Start_ = new V2(-1.9f, 3.3f);
    static float HalfAt(float z) => Mathf.Lerp(W, .30f, (z - T0) / (T1 - T0));
    static bool In_(V2 p, float m, bool waist) => Mathf.Abs(p.x) < W - m && p.y > S0 + m && p.y < S1 - (waist ? 0 : m) || waist && Mathf.Abs(p.x) < W - m && p.y >= S1 && p.y <= T0 || p.y > T0 + (waist ? 0 : m) && p.y < T1 && Mathf.Abs(p.x) < HalfAt(p.y) - m || (p - Head).magnitude < Rh - m;
    public override void Make()
    {
        Yard("흙"); fw = 6.4f; fd = 5; Cam(new V3(0, 11.8f, -8.2f), new V3(0, 0, -.45f), 39); Color c = C("#f3ead2"); void L(float x0, float z0, float x1, float z1) => Rod(new V3(x0, .012f, z0), new V3(x1, .012f, z1), .07f, c); L(-W, S0, -W, S1); L(W, S0, W, S1); L(-W, S1, W, S1); L(-W, S0, -Gate, S0); L(Gate, S0, W, S0); L(-W, T0, W, T0); L(-W, T0, -.30f, T1 - .2f); L(W, T0, .30f, T1 - .2f); Ring(V(Head, .02f), Rh * 2, .075f, c);
        me = new Kid(this, Start_, Red, Hair, 1.5f); Ring(new V3(0, .03f, 0), 1, .08f, Yellow, me.r); d[0] = new Def { k = new Kid(this, new V2(0, .55f), Yellow, Hair, 1.5f) }; d[1] = new Def { k = new Kid(this, new V2(0, -1.2f), Green, Hair, 1.5f) }; Reset(); Say(d[0].k, "금 밟으면 죽는 거다.", "깨금발이야, 깨금발.");
    }
    void Reset() { phase = 0; foot = 2; mid = false; me.p = Start_; mv = V2.zero; me.tilt = 0; me.y = 0; cool = 0; for (int k = 0; k < 2; k++) { d[k].k.p = new V2(0, k == 0 ? .55f : -1.2f); d[k].v = V2.zero; d[k].wind = d[k].sit = 0; d[k].cool = R(.4f, 1); } }
    void Out(string s) { life--; phase = 3; wait = 1.2f; Shake(.5f); Snd("slap", .8f, .7f); Pop(s, me.head.position, Sky); Say(d[0].k, "금 밟았다.", "죽었어, 나가.", "발 짚은 거 봤어."); }
    public override void Tick(float dt, In i)
    {
        n.Left($"기회 {life}"); cool -= dt; if (t > 110) { End(false, "해 져서 금이 안 보임"); return; } if (phase == 3) { me.tilt = Mathf.MoveTowards(me.tilt, 80, dt * 400); me.Put(); if ((wait -= dt) < 0) { if (life <= 0) End(false, "세 번 다 죽음"); else Reset(); } return; }
        n.Top(phase == 0 ? "깨금발로 허리 건너기" : phase == 1 ? "밑으로 돌아 들어가기" : "머리 밟기"); n.Right(phase == 0 ? $"중심 {foot}" : "두 발"); float sp = phase == 0 ? 1.45f : phase == 1 ? 3 : 2.3f; var was = me.p; mv *= Mathf.Exp(-4.2f * dt); var to = was + (i.move * sp * (mv.magnitude > 1.2f ? .3f : 1) + mv) * dt; to.x = Mathf.Clamp(to.x, -fw, fw); to.y = Mathf.Clamp(to.y, -fd, fd - .3f);
        if (phase < 2 && In_(to, -.10f, false)) { if (phase == 1 && Mathf.Abs(to.x) < Gate && was.y <= S0 + .05f) { phase = 2; to.y = S0 + .22f; Pop("들어왔다", me.head.position, Yellow); Snd("whoosh", .5f); } else { var a = new V2(to.x, was.y); var b = new V2(was.x, to.y); to = !In_(a, -.10f, false) ? a : !In_(b, -.10f, false) ? b : was; if (phase == 1 && (stuck += dt) > 1.4f) { stuck = -3; Say(d[1].k, "밑으로 들어와야지.", "거긴 문 아니야."); } } }
        if (phase == 2) foreach (var q in d) if (q.sit <= 0) { var g = to - q.k.p; if (g.magnitude < .62f) to = q.k.p + (g.sqrMagnitude > .001f ? g.normalized : V2.down) * .62f; }
        me.Walk(to - was == V2.zero ? V2.zero : (to - was) / Mathf.Max(dt, .001f), dt, false); me.p = to; bool go = i.move.magnitude > .2f; if (phase == 0) { hop += dt * (go ? 9.5f : 3); me.leg[1].localRotation = Quaternion.Euler(78, 0, 0); me.leg[0].localRotation = Quaternion.identity; me.y = go ? Mathf.Abs(Mathf.Sin(hop)) * .17f : 0; me.tilt = Mathf.Sin(hop * .5f) * (foot == 1 ? 11 : 5); me.arm[0].localRotation = Quaternion.Euler(0, 0, -62); me.arm[1].localRotation = Quaternion.Euler(0, 0, 62); } else { me.y = 0; me.tilt = 0; } me.Put();
        bool waist = phase == 0 && to.y > S1 && to.y < T0; if (waist && Mathf.Abs(to.x) < .3f) mid = true; if (phase == 0 && mid && Mathf.Abs(to.x) > W + .12f) { phase = 1; n.Big("암행어사", .9f); Snd("yay", .35f, 1.3f); Say(d[1].k, "아 건너갔다.", "밑에 막아, 밑에."); } if (phase == 2) { if ((to - Head).magnitude < .55f) { End(true, life == 3 ? "만세. 한 번도 안 죽음" : "만세"); return; } if (!In_(to, .02f, true)) { Out("금 밟음"); return; } }
        if (i.down && cool <= 0) { cool = .9f; bool hit = false; me.Pose(-95, -95, 0, phase == 0 ? 78 : -20, 14); foreach (var q in d) { var g = q.k.p - me.p; if (q.sit > 0 || g.magnitude > 1.15f) continue; hit = true; q.v += g.normalized * (phase == 0 ? 3.4f : 5.4f) * (q.wind > 0 ? 1.35f : 1); q.wind = 0; q.cool = R(.8f, 1.3f); Pop("밀기", V((q.k.p + me.p) / 2, 1.1f), Yellow); Puff(V(q.k.p, .1f), C("#cdb081"), 6, 1.5f, .12f); } Snd(hit ? "kick" : "whoosh", hit ? .8f : .4f); if (hit) Shake(.25f); } else if (cool > .65f) { me.arm[0].localRotation = me.arm[1].localRotation = Quaternion.Euler(-95, 0, 0); }
        for (int k = 0; k < 2; k++)
        {
            var q = d[k]; q.cool -= dt; if (q.sit > 0) { q.sit -= dt; q.k.p = V2.MoveTowards(q.k.p, new V2(4.6f, 2.6f - k), dt * 5); q.k.Pose(0, 0, -80, -80); q.k.y = -.25f; q.k.yaw = 250; q.k.Put(); if (q.sit <= 0) { q.k.p = new V2(0, k == 0 ? 1.4f : -2.2f); q.k.y = 0; q.v = V2.zero; q.cool = .8f; } continue; }
            var g = me.p - q.k.p; float l = g.magnitude; q.v *= Mathf.Exp(-4.2f * dt); V2 h = phase == 0 ? new V2(Mathf.Clamp(me.p.x, -1.75f, 1.75f), k == 0 ? .52f : -1.12f) : phase == 1 ? new V2(Mathf.Clamp(me.p.x * .3f, -.8f, .8f), k == 0 ? .9f : -2.5f) : k == 1 || me.p.y > .9f ? me.p - g.normalized * .75f : new V2(Mathf.Clamp(me.p.x * .8f, -.55f, .55f), 1.55f); float s = phase == 0 ? 1.8f : 2.35f; V2 v = V2.zero; if (q.wind > 0) { if ((q.wind -= dt) <= 0) { q.cool = R(.9f, 1.5f); Snd("whoosh", .4f, .8f); if (l < 1.12f) { mv += g.normalized * (phase == 0 ? 3.2f : 5.4f); Snd("kick", .7f, .8f); Shake(.3f); Pop("밀렸다", me.head.position, Sky); if (phase == 0 && --foot <= 0) { Out("두 발 짚음"); return; } } } } else if (l < 1.0f && q.cool <= 0) q.wind = phase == 0 ? R(.42f, .66f) : R(.30f, .52f); else if ((h - q.k.p).magnitude > .1f) v = (h - q.k.p).normalized * s;
            q.k.Walk(v, dt); q.k.p += q.v * dt; if (q.v.magnitude < 1) { var c = q.k.p; if (!In_(c, .12f, phase == 2)) { for (int j = 0; j < 8 && !In_(c, .12f, phase == 2); j++) c = V2.MoveTowards(c, new V2(0, k == 0 ? .8f : -2), .08f); q.k.p = c; } } else if (!In_(q.k.p, -.05f, true)) { q.sit = 5; q.wind = 0; Pop("금 밟음", q.k.head.position, Yellow); Say(q.k, "아 안 밟았어.", "선이 삐뚤잖아."); Bip(500, 1000, .15f); }
            q.k.Face(me.p); q.k.tilt = 0; if (q.wind > 0) { q.k.arm[0].localRotation = q.k.arm[1].localRotation = Quaternion.Euler(-150 + Mathf.Sin(t * 50) * 6, 0, 0); } else if (q.cool > .85f && phase != 1) q.k.arm[0].localRotation = q.k.arm[1].localRotation = Quaternion.Euler(-90, 0, 0); q.k.Put();
        }
    }
    int bw_; public override In Bot(float dt)
    {
        var i = new In(); if (phase == 3) { bw_ = 0; return i; } V2[] way = { new V2(-3, 2.6f), new V2(-3, -.3f), new V2(3, -.3f), new V2(3.1f, -4.6f), new V2(0, -4.75f), new V2(0, -3), new V2(0, 0), Head }; if (phase == 0 && bw_ > 2) bw_ = 0; if (phase == 0 && me.p == Start_) bw_ = 0; if (bw_ < way.Length - 1 && (way[bw_] - me.p).magnitude < .25f) bw_++; if (phase == 1 && bw_ < 3) bw_ = 3; i.move = (way[bw_] - me.p).normalized;
        foreach (var q in d) if (q.sit <= 0 && (q.k.p - me.p).magnitude < 1.05f && cool <= 0 && Luck(dt * (q.wind > 0 ? 7 : 1.5f))) i.hold = true; if (phase == 2 && Mathf.Abs(me.p.x) > 1 && mv.magnitude > 1) i.move = new V2(-Mathf.Sign(me.p.x), 0); return i;
    }
}

// 그네를 굴러서 신발을 멀리 날림
public class Swing : Game
{
    Kid me, foe, next; Transform seat, shoe; readonly Transform[] chain = new Transform[2]; float a = -.38f, w, push, left, goal, best; bool pumped; int tries = 3, phase, good; float tree, tall, wait; V2 sp, sv; const float L = 2.35f, G = 14, Py = 3.0f;
    public override void Make()
    {
        Yard("모래", 90); for (int k = -1; k <= 1; k += 2) { Rod(new V3(-.9f, 0, k * 1.1f), new V3(0, Py + .05f, k * .95f), .11f, C("#4f93c0")); Rod(new V3(.9f, 0, k * 1.1f), new V3(0, Py + .05f, k * .95f), .11f, C("#4f93c0")); } Rod(new V3(0, Py + .05f, -1), new V3(0, Py + .05f, 1), .11f, C("#d8562f"));
        for (int k = 1; k <= 9; k++) { Rod(new V3(k * 2, .01f, -1.3f), new V3(k * 2, .01f, 1.3f), .05f, k % 5 == 0 ? White : C("#c3ab7c")); Letter((k * 2).ToString(), new V3(k * 2, .02f, -1.75f), .55f, C("#8a7448"), 90); } tree = R(6, 11.5f); tall = R(1.25f, 1.7f); Tree(new V2(tree, .7f), tall); goal = R(8, 11.5f); { var q = Shoe(Yellow); q.position = new V3(goal, .08f, .5f); Rod(new V3(goal, .02f, -1.2f), new V3(goal, .02f, 1.2f), .06f, Yellow); }
        seat = Box(V3.zero, new V3(.26f, .06f, .62f), C("#3a3230"), .02f); for (int k = 0; k < 2; k++) chain[k] = Rod(V3.zero, V3.up, .035f, C("#a9adb3")); me = new Kid(this, V2.zero, Red, Hair, 1.15f); foe = new Kid(this, new V2(-1.5f, 2.9f), Yellow, Hair, 1.2f); foe.yaw = 90; foe.Put(); next = new Kid(this, new V2(-2.5f, 3.2f), Pink, Hair, 1.15f, true); next.yaw = 90; next.Put(); shoe = Shoe(White); Ready(); Say(foe, $"내 신발 저기 있다. {goal:0}미터.", "신발 잃어버리면 엄마한테 죽는다.");
    }
    Transform Shoe(Color c) { var o = Empty(V3.zero); Box(new V3(0, .02f, 0), new V3(.30f, .07f, .14f), C("#f6f1e4"), .02f, o); Box(new V3(-.03f, .07f, 0), new V3(.22f, .09f, .13f), c == White ? Red : c, .035f, o); return o; }
    void Ready() { phase = 0; a = -.38f; w = 0; push = 0; left = 26; pumped = false; good = 0; }
    public override void Tick(float dt, In i)
    {
        n.Left($"덕배 {goal:0.0}미터\n내 기록 {best:0.0}미터"); n.Right($"신발 {tries}번"); foe.Walk(V2.zero, dt); foe.yaw = 90; next.Walk(V2.zero, dt); next.yaw = 90; float om = Mathf.Sqrt(G / L), amp = Mathf.Sqrt(a * a + w * w / (om * om));
        w += (-G / L * Mathf.Sin(a) - w * .035f + (push > 0 ? 3.0f * push : 0)) * dt; push = Mathf.Max(0, push - dt * 1.9f); float cap = Mathf.Sqrt(Mathf.Max(0, 2 * G / L * (Mathf.Cos(a) - Mathf.Cos(1.38f)))); w = Mathf.Clamp(w, -cap, cap); a = Mathf.Clamp(a + w * dt, -1.38f, 1.38f); if (a > 0 && w > 0) pumped = false; if (phase == 2) w *= Mathf.Exp(-.9f * dt);
        if (phase == 0)
        {
            left -= dt; n.Top(left > 8 ? $"높이 {Mathf.Min(100, amp / 1.38f * 100):0}" : $"뒤에 줄 섰다. {Mathf.CeilToInt(left)}초"); float e = Mathf.Abs(w) / (om * Mathf.Max(.2f, amp)); if (i.down && !pumped) { if (a < 0 && e < .62f) { pumped = true; float q = 1 - e / .62f; push = .45f + q * .55f; good++; Snd("creak", .4f, 1.1f + amp * .3f); Pop(q > .6f ? "영차" : "슥", me.head.position, q > .6f ? Yellow : White); Bip(300 + amp * 300, 420 + amp * 420, .1f, .15f); } else { w *= .9f; pumped = a < 0; Pop("엇박", me.head.position, Sky); } }
            if (i.u && t > .6f || left <= 0) { if (left <= 0) Say(next, "이제 내 차례야.", "야 빨리 내려."); phase = 1; sp = Foot(); sv = new V2(Mathf.Cos(a), Mathf.Sin(a)) * (L * w * 1.12f) + new V2(Mathf.Cos(a + .5f), Mathf.Sin(a + .5f)) * 3.3f; Snd("whoosh", .9f); n.Slow(.15f); Pop("휙", V3.right * sp.x + V3.up * sp.y, Yellow); }
        }
        else if (phase == 1)
        {
            sv.y -= 9.8f * dt; sp += sv * dt; n.Top($"{Mathf.Max(0, sp.x):0.0}미터"); shoe.Rotate(0, 0, -520 * dt); var cr = new V2(tree, 1.5f * tall); if ((sp - cr).magnitude < .62f * tall) { phase = 2; wait = 1.7f; sv = V2.zero; sp = cr + (sp - cr).normalized * .6f * tall; Snd("rustle", .9f); Shake(.3f); Pop("나무에 걸림", new V3(sp.x, sp.y + .4f, 0), Sky); Say(foe, "저거 못 내린다.", "돌 던져서 맞혀 봐."); Land(); }
            else if (sp.y < .08f) { sp.y = .08f; if (sv.y < -1.2f) { sv = new V2(sv.x * .42f, -sv.y * .3f); Snd("step", .7f); Puff(new V3(sp.x, .1f, 0), C("#dcc79c"), 8, 1.6f, .14f); } else { phase = 2; wait = 1.4f; Land(); Pop($"{sp.x:0.0}미터", new V3(sp.x, .6f, 0), sp.x > goal ? Yellow : Color.white); if (sp.x > goal) Snd("yay", .4f); } }
        }
        else if ((wait -= dt) < 0) { if (best > goal) { End(true, $"{best:0.0}미터. 덕배 신발보다 멀리"); return; } if (tries == 0) { End(false, $"{best:0.0}미터. 깽깽이로 주우러 감"); return; } if (Mathf.Abs(a) < .55f || wait < -1) Ready(); }
        // 몸이랑 줄
        var u = new V3(-Mathf.Sin(a), Mathf.Cos(a), 0); var s = new V3(0, Py, 0) - u * L; seat.position = s; seat.rotation = Quaternion.Euler(0, 0, a * Mathf.Rad2Deg); for (int k = 0; k < 2; k++) { var z = V3.forward * (k == 0 ? -.27f : .27f); Span(chain[k], new V3(0, Py, 0) + z, s + z); }
        float kick = phase == 1 ? 1 : 0, lean = pumped || push > 0 ? 24 : w > 0 ? 12 : -8; me.Pose(-120, -120, a < 0 && w < 0 ? -30 : -86, kick > 0 ? -115 : a < 0 && w < 0 ? -30 : -86, -lean); me.r.position = s - u * (.34f * 1.15f); me.r.rotation = Quaternion.Euler(0, 90, 0) * Quaternion.Euler(-a * Mathf.Rad2Deg, 0, 0); if (phase == 0) { shoe.position = me.leg[1].TransformPoint(new V3(0, -.31f, .03f)); shoe.rotation = me.leg[1].rotation * Quaternion.Euler(0, -90, 0); } else shoe.position = new V3(sp.x, sp.y, 0);
        float cx = phase == 0 ? 2.4f : Mathf.Max(2.4f, sp.x - 1.5f); Cam(new V3(cx, 3.3f, -9.8f), new V3(cx, 1.55f, 0), 38);
    }
    V2 Foot() => new V2(0, Py) + new V2(Mathf.Sin(a), -Mathf.Cos(a)) * L + new V2(Mathf.Cos(a), Mathf.Sin(a)) * .4f;
    void Land() { tries--; score = Mathf.RoundToInt(sp.x * 10); best = Mathf.Max(best, sp.x); }
    float be, bk = .55f; public override In Bot(float dt)
    {
        var i = new In(); if (phase != 0) { bk = R(.25f, .85f); return i; } float om = Mathf.Sqrt(G / L), amp = Mathf.Sqrt(a * a + w * w / (om * om)); if (be == 0) be = N(.28f); if (a < 0 && !pumped && w / (om * amp) > be - .05f && w / (om * amp) < .6f) { i.hold = true; be = N(.28f); } if ((amp > 1.2f || left < 3) && w > 0 && a > bk) i.u = true; return i;
    }
}
