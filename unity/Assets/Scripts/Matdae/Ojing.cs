using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 오징어 놀이판. 자리는 판 기준(x 머리에서 다리 쪽, z 옆). 화면이랑 떼어 둠
// 머리(동그라미)가 공격 집, 몸통(세모랑 네모)이 수비 집. 공격은 밖에서 한 발, 허리를 한 번에 건너면 두 발. 문으로 들어가서 머리까지 가면 이김
public static class OjingField
{
    public const float Head = 1.3f, R = 1.3f, Apex = 1.5f, Base = 6.4f, End = 10.4f, Wide = 2.3f, Body = 1.7f, Gate = .75f, Edge = .05f;
    public static Vector2 HeadAt => new Vector2(Head, 0);
    public static float Half(float x) => x < Apex ? 0 : x < Base ? (x - Apex) / (Base - Apex) * Wide : x <= End ? Body : 0;
    public static bool InHead(Vector2 p) => (p - HeadAt).magnitude < R; public static bool InBody(Vector2 p) => p.x > Apex && p.x < End && Mathf.Abs(p.y) < Half(p.x); public static bool Goal(Vector2 p) => InBody(p) && InHead(p);
    public static readonly Vector2[][] Lines = {
        Enumerable.Range(0, 49).Select(i => HeadAt + new Vector2(Mathf.Cos(i / 48f * 6.2832f), Mathf.Sin(i / 48f * 6.2832f)) * R).ToArray(),
        new[] { new Vector2(Base, Wide), new Vector2(Apex, 0), new Vector2(Base, -Wide) }, new[] { new Vector2(Base, Wide), new Vector2(Base, Body), new Vector2(End, Body), new Vector2(End, Gate) }, new[] { new Vector2(Base, -Wide), new Vector2(Base, -Body), new Vector2(End, -Body), new Vector2(End, -Gate) } };
    static float Seg(Vector2 p, Vector2 a, Vector2 b, out Vector2 at) { var d = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude); at = a + d * t; return (p - at).magnitude; }
    // 몸통 금까지 거리. 머리는 뺌
    public static float Near(Vector2 p, out Vector2 at) { float b = 99; at = p; for (int l = 1; l < Lines.Length; l++) for (int i = 0; i + 1 < Lines[l].Length; i++) { float q = Seg(p, Lines[l][i], Lines[l][i + 1], out var c); if (q < b) { b = q; at = c; } } return b; }
    // a에서 b로 가는 동안 몸통 금을 넘었나(문은 금이 없어서 안 걸림)
    public static bool Cross(Vector2 a, Vector2 b) { float C(Vector2 u, Vector2 v) => u.x * v.y - u.y * v.x; for (int l = 1; l < Lines.Length; l++) for (int i = 0; i + 1 < Lines[l].Length; i++) { var p = Lines[l][i]; var q = Lines[l][i + 1]; var r = b - a; var s = q - p; float k = C(r, s); if (Mathf.Abs(k) < 1e-7f) continue; float t = C(p - a, s) / k, u = C(p - a, r) / k; if (t >= 0 && t <= 1 && u >= 0 && u <= 1 && !InHead(a + r * t)) return true; } return false; }
    // 밖으로 돌아서 문 앞까지 가는 길. side는 도는 쪽
    public static Vector2 Round(Vector2 p, float side) { if (p.x < Base - .3f) return new Vector2(Base + .5f, side * (Wide + .8f)); if (p.x < End - .2f || Mathf.Abs(p.y) > 1.5f && p.x < End + .5f) return new Vector2(End + .9f, side * 1.3f); return new Vector2(End + .8f, 0); }
}

// 오징어 놀이. 셋씩 편 갈라서 공격이랑 수비를 번갈아 함. 한 발로 뛰고, 손으로 밀고 당겨서 금을 밟게 함
public class Ojing : Tte
{
    // 수비가 더 어려워서 우리가 막을 때는 상대를 조금 무르게, 칠 때는 조금 세게(Think 맨 앞)
    public static float hard = .25f; const float Limit = 80;
    protected override string[] Hello => new[] { "오징어 하자! 판 그린다, 비켜!", "오징어 할 사람! 세 명씩 편먹자." }; protected override string[] Again => new[] { "또 해? 편 다시 먹자.", "금 다시 그어야겠다." }; protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => 2; protected override float Big => .90f;
    protected override Vector3 Stand_(int w) => new Vector3(-.6f, 0, w == 0 ? .4f : -.4f); protected override float Turn(int w) => 90; public override Vector3 Mark => Here ? base.Mark : W(new Vector3(-.3f, .9f, 0)); public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x + .6f, p.z - .4f).magnitude - .9f); }

    class Role { public bool atk, up, dead, gateIn; public float cool, wind, power, wait, side = 1, big, rest, grab, dodge, dodgeCool, slip, dread, nerve = .6f, hold; public bool fake, quick; public float hurt = -99; public string by = ""; public Vector2 dir, was; public Kid foe; public int foot; public bool pull, air; public float airT, airU, high; public Vector2 goal; }
    readonly Role[] ro = new Role[7]; readonly List<GameObject> lines = new List<GameObject>(); float left_, handsUp, push, pushV, warn; bool over; int won; Kid Lock; Kid Ref => kid[6]; readonly List<Kid> play = new List<Kid>(); static float R(float a, float b) => Random.Range(a, b); Role Me_ => ro[0];

    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; Count(); lookY = lookP = 0; cam.Cut(); Eye(true); for (int i = 0; i < 7; i++) ro[i] = new Role(); phase = "금 긋기"; hud.Tag("오징어 놀이", "세 명씩"); play.Clear(); foreach (var k in kid) if (k != Ref) play.Add(k); StartCoroutine(Go_()); yield return Draw(); bool atk = true; int n = 0;
        while (score[0] < 2 && score[1] < 2) { n++; yield return Bout(atk, n); atk = !atk; }
        cam.roll = 0; bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); foreach (var k in kid) { k.set = false; k.f.fold[0] = k.f.fold[1] = 0; k.f.hop = 0; if (k.m.down) Up(k); k.m.one = false; } yield return End(win, $"{score[0]} 대 {score[1]}", win ? new[] { "너 언제 이렇게 세졌냐.", "내일 또 붙어." } : new[] { "우리 편 최고!", "금 밟고 우기지 마라." });
    }
    protected IEnumerator End(bool win, string big, string[] says)
    {
        phase = "끝남"; Eye(false); son.Hide(); left.Hide(); var c = new Vector2(8.2f, 0); for (int i = 0; i < kid.Count; i++) { bool mine = i == 0 || i == 2 || i == 3; kid[i].f.speed = 0; kid[i].m.Stand(c + new Vector2(mine ? .1f : -.75f, (new[] { 0, -.75f, -.62f, .62f, .75f, 0, 1.35f })[i]), Mathf.PI); Pose(kid[i], .1f); if (!mine) kid[i].a.transform.position = W(new Vector3(c.x + .8f, kid[i].y, kid[i].m.p.y)); }
        cam.roll = 0; cam.To(new Vector3(c.x - 3.2f, 1.2f, .3f), new Vector3(c.x, .72f, 0), 42, 0, .4f); hud.Big(big + (win ? ", 이겼다" : ", 졌다"), 2.2f, win ? Gold : Pale); Snd(win ? "win" : "lose", .8f); bool Up_(Kid k) => (k.id == 0 || k.id == 2 || k.id == 3) == win || k == Ref; Igijim(Up_); yield return Kkeutmal(Up_, says);
    }

    // ── 금 긋기 ── 덕배가 뒤꿈치로 모래를 파며 걸음. 그은 자리는 파이고 양옆으로 모래가 밀림
    IEnumerator Draw()
    {
        drawn = false; foreach (var g in lines) if (g) Destroy(g); lines.Clear(); int l = 0; foreach (var raw in OjingField.Lines)
        {
            var P = Fine(raw); var parts = new List<(GameObject, int)>(); for (int k = 0; k < 3; k++) { var o = new GameObject("금"); o.transform.SetParent(stage, false); var mf = Groove(o, P, k, l); lines.Add(o); parts.Add((o, mf.sharedMesh.triangles.Length)); }
            var idx = parts.Select(q => q.Item1.GetComponent<MeshFilter>().sharedMesh.triangles).ToArray(); void Show(float u) { for (int k = 0; k < 3; k++) { var m = parts[k].Item1.GetComponent<MeshFilter>().sharedMesh; int c = Mathf.Clamp((int)(u * idx[k].Length / 12) * 12, 0, idx[k].Length); m.SetTriangles(idx[k].Take(c).ToArray(), 0); } } Show(0);
            float sec = P.Length * .10f / 7.2f, puff = 0; for (float t = 0; t < sec; t += Time.deltaTime) { float u = t / sec; Show(u); var at = P[Mathf.Clamp((int)(u * P.Length), 0, P.Length - 1)]; drawAt = at; puff -= Time.deltaTime; if (puff < 0) { puff = .09f; puffs.Dust(at, .3f, 2); Snd("chik", .22f, R(.9f, 1.2f)); } yield return null; } Show(1); l++;
        }
        drawn = true;
    }
    bool drawn; Vector2 drawAt;
    IEnumerator Go_() { while (!drawn) { float dt = Time.deltaTime; stroke = Pad.Stroke(); Turn_(); foreach (var k in kid) { var to = k == Deok ? drawAt : k == My ? k.m.p : new Vector2(1.2f + k.id * 1.2f, k.id % 2 == 0 ? 3.4f : -3.4f); bool near = (to - k.m.p).magnitude < .1f; k.m.Step(dt, k == My ? Keys(2.6f) : near ? Vector2.zero : k == Deok ? (to - k.m.p) * 9 : Go(k.m, to, 3), Vector2.zero); if (k == Deok && k.m.v.magnitude > 7) k.m.v = k.m.v.normalized * 7; k.m.lean = k.m.leanV = Vector2.zero; if (k == My) Face_(dt); else Aim(k.m, near ? -k.m.p + new Vector2(5, 0) : k.m.v, dt); Block(k.m); Pose(k, dt); } Bump(); MyEye(); Hands(dt, false); yield return null; } }

    // ── 한 판 ──
    IEnumerator Bout(bool atk, int n)
    {
        phase = "자리 잡기"; over = false; left_ = Limit; won = -1; Lock = null; handsUp = 0; talk.Hint(); hud.Tag($"{n}번째 판", (atk ? "우리 공격" : "우리 수비") + ", 현우 지혜랑"); foreach (var k in kid) { if (k.m.down) Up(k); k.a.Off(); k.a.Face(0); k.m.one = false; k.f.fold[0] = k.f.fold[1] = 0; k.f.hop = 0; k.set = false; bool mine = k.id == 0 || k.id == 2 || k.id == 3; ro[k.id] = new Role { atk = mine == atk, cool = R(.6f, 1.4f), nerve = R(.3f, .9f), wait = mine ? R(1.5f, 3) + (k.id == 3 ? 3.5f : 0) : k.id == 1 ? R(.8f, 1.6f) : k.id == 4 ? R(6, 8) : R(11, 14), side = k.id % 2 == 0 ? 1 : -1 }; } if (atk) Me_.wait = 0;
        Vector2 At(Kid k) { if (k == Ref) return new Vector2(6, 4.0f); int i = k.id == 0 ? 0 : k.id == 2 || k.id == 4 ? 1 : k.id == 1 ? 0 : 2; return ro[k.id].atk ? new Vector2(1.1f + (i == 0 ? .25f : -.2f), i == 0 ? 0 : i == 1 ? .6f : -.6f) : i == 0 ? new Vector2(3.9f, 0) : i == 1 ? new Vector2(9.2f, .3f) : new Vector2(6.8f, -.4f); } aim = atk ? 0 : Mathf.PI; yield return Gather(At, k => k == Ref ? -90 : ro[k.id].atk ? 0 : 180, 3.6f, 5);
        foreach (var k in play) ro[k.id].was = k.m.p; phase = atk ? "공격" : "수비"; hud.Big(atk ? "공격" : "수비", .9f, Gold); Tell(Deok, atk ? new[] { "와 봐, 와 봐!", "한 놈도 못 지나간다!" } : new[] { "간다! 비켜!", "뚫어 버리자!" }); if (atk) talk.Hint("WASD", "한 발 뛰기", "Space", "크게 뛰기", "왼쪽 단추", "손 내밀기"); else talk.Hint("왼쪽 단추", "누른 채 앞으로 밀기, 뒤로 당기기", "Space", "옆으로 쏙 비키기");
        while (!over)
        {
            left_ -= Time.deltaTime; Tick_(); var A = play.Where(k => ro[k.id].atk && !ro[k.id].dead).ToList(); var D = play.Where(k => !ro[k.id].atk && !ro[k.id].dead).ToList(); if (won >= 0) break; if (A.Count == 0) { won = atk ? 1 : 0; Tell(atk ? Deok : My, "다 잡았다!"); } else if (D.Count == 0) { won = atk ? 0 : 1; } else if (left_ <= 0) { won = atk ? 1 : 0; hud.Big("시간 끝", 1, Cream); } if (won >= 0) break; hud.Tag($"{Mathf.CeilToInt(left_)}초", $"{(atk ? "공격" : "수비")}  우리 {(atk ? A : D).Count}  쟤네 {(atk ? D : A).Count}"); yield return null;
        }
        score[won]++; Count(); last = $"{n}판 {(atk ? "공격" : "수비")} {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} 남은 시간 {left_:0} [{string.Join(", ", play.Select(k => k.name + (ro[k.id].dead ? " 죽음" : ro[k.id].up ? " 암행어사" : "")))}] {why} 어려움 {hard:0.00}"; why = ""; hud.Big(won == 0 ? "만세!" : "졌다", 1.4f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f); talk.Hint(); phase = "쉼"; foreach (var k in kid) { bool mine = k.id == 0 || k.id == 2 || k.id == 3; if (!ro[k.id].dead && k != My) k.a.Face(mine == (won == 0) ? 2 : 4); } for (float t = 0; t < 1.5f; t += Time.deltaTime) { Tick_(true); yield return null; }
    }
    float aim; string why = "";
    float shoul = .26f, foeNear; protected override float Shoulder_ => shoul;      // 붙어서 밀 때는 어깨 옆으로 비켜서 상대가 보이게
    protected override Vector3 Behind => new Vector3(2.45f - .25f * foeNear, .98f + .06f * foeNear, -.36f + .04f * foeNear);      // 발이랑 금이 보여야 해서 더 내려다봄
    protected override void After_(float dt) { float to = My.m.Speed > .6f ? Mathf.Atan2(-My.m.v.y, My.m.v.x) : aim; lookY += Mathf.Clamp(Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad, -5 * dt, 5 * dt); lookP = Mathf.MoveTowards(lookP, -.12f, dt); MyEye(); Hands(dt, false); }

    // 한 발로 뛰어야 하는 자리인가
    bool OneFoot(Kid k) { var r = ro[k.id]; if (r.dead) return false; bool body = OjingField.InBody(k.m.p); return r.atk ? !r.up && !OjingField.InHead(k.m.p) : !body; }
    void Out(Kid k, string by) { var r = ro[k.id]; if (r.dead || over) return; r.dead = true; r.wind = 0; k.m.one = false; why += $"{k.name} {by}. "; Snd("aww", .28f * Near(k), 1.1f); k.a.Face(k.m.down ? 3 : 4); if (k == My) { last = $"내 끝 {phase} {left_:0.0} {by} 자리 {k.m.p.x:0.0},{k.m.p.y:0.0} 앞 {r.was.x:0.0},{r.was.y:0.0} 뛴 데 {r.dir.x:0.0},{r.dir.y:0.0} 한 발 {k.m.one} 뜸 {r.air} 맞은 지 {Time.time - r.hurt:0.00} {r.by} 큰 {r.high:0.00}"; hud.Big(by + "!", 1.1f, Pale); Rumble(.6f, .15f); talk.Hint(); } else { Shout(Ref, $"{k.name} 죽었다!", by + "!"); if (Random.value < .5f) Tell(k, "안 밟았거든!", "아, 아깝다!", "밀지 마, 진짜."); } r.wait = 1.3f; }

    void Tick_(bool rest = false)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); foreach (var k in kid)
        {
            var m = k.m; var r = ro[k.id]; if (k == Ref) { m.Step(dt, Go(m, new Vector2(Mathf.Lerp(2, 9, Mathf.InverseLerp(0, 10, play.Average(q => q.m.p.x))), 3.9f), 1.4f), Vector2.zero); Aim(m, m.Speed > .3f ? m.v : new Vector2(0, -1), dt); Pose(k, dt); continue; }
            if (r.dead) { r.wait -= dt; if (r.wait < 0) { if (m.down) Up(k); k.f.fold[0] = k.f.fold[1] = 0; k.f.hop = 0; var to = new Vector2(3 + k.id * .9f, r.atk ? -3.7f : -4.2f); m.Step(dt, Go(m, to, 1.8f), Vector2.zero); m.lean = m.leanV = Vector2.zero; } else m.Step(dt, Vector2.zero, Vector2.zero); if (k == My) { Turn_(); Face_(dt); } else Aim(m, m.Speed > .3f ? m.v : new Vector2(0, 1), dt); Pose(k, dt); continue; }
            r.cool -= dt; r.dodge -= dt; r.dodgeCool -= dt; r.slip -= dt; r.grab = Mathf.MoveTowards(r.grab, 0, dt * 2); if (k == My) Mine(dt, rest); else if (!rest) Think(k, dt); else k.want = Vector2.zero;
            if (r.slip > 0 && r.dodge <= 0) k.want *= .15f; r.was = m.p; bool one = OneFoot(k); if (one || r.air) Hopping(k, dt); else { m.one = false; k.f.hop = Mathf.MoveTowards(k.f.hop, 0, dt); for (int i = 0; i < 2; i++) k.f.fold[i] = Mathf.MoveTowards(k.f.fold[i], 0, dt * 6); m.Step(dt, k.want, Vector2.zero); if (!m.down) Line(k, true); }
            if (m.down && !r.dead) Out(k, one ? "두 발 닿음" : "넘어짐"); Block(m); if (!over && r.atk && !r.dead && OjingField.Goal(m.p) && r.gateIn) { won = k.id == 0 || k.id == 2 || k.id == 3 ? 0 : 1; over = true; why += k.name + " 만세. "; Tell(k, "만세!"); StartCoroutine(Hop(k.a, 3)); }
            if (r.atk && OjingField.InBody(m.p) && !r.gateIn && m.p.x > OjingField.Base) r.gateIn = true; Arms(k, dt); Pose(k, dt); if (r.wind <= 0 && !m.one && k.a.reachW > 0) { k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 4); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 0, dt * 4); }
        }
        bool face_ = !rest && !Me_.dead && play.Any(q => Foe(My, q) && (q.m.p - My.m.p).magnitude < 1.5f); foeNear = Mathf.MoveTowards(foeNear, face_ ? 1 : 0, dt * (face_ ? 4 : 1.5f)); shoul = Mathf.Lerp(.26f, .62f, Mathf.SmoothStep(0, 1, foeNear)); Bump(.17f); push = Mathf.SmoothDamp(push, 0, ref pushV, .13f); MyEye(68); if (!Me_.dead && (HandsOn || handsUp > .02f)) Shoving(dt); else { if (Me_.air || My.m.one) Balance(); else Hands(dt, false); } if (!rest) Neck(dt);
    }
    // 금. 두 발이면 디딜 때마다, 한 발이면 내려올 때만 봄
    void Line(Kid k, bool walk)
    {
        var r = ro[k.id]; var p = k.m.p; if (!over && !(r.atk && r.gateIn) && OjingField.InHead(r.atk ? (walk ? r.was : r.dir) : p) && (r.atk ? OjingField.InBody(p) && !OjingField.InHead(p) : true)) { Out(k, "금 넘음"); return; } if (walk) { if (OjingField.Cross(r.was, p)) { if (r.atk && OjingField.InHead(r.was) && OjingField.InHead(p) && !r.gateIn) return; Out(k, "금 밟음"); } return; }
        float d = OjingField.Near(p, out _); if (d < OjingField.Edge && !OjingField.InHead(p) && p.x > 2) Out(k, "금 밟음"); else if (OjingField.Cross(r.dir, p) && !(OjingField.InBody(r.dir) && OjingField.InBody(p)))
        {
            // 허리를 한 번에 건넘
            if (r.atk && !OjingField.InBody(r.dir) && !OjingField.InBody(p) && Mathf.Sign(r.dir.y) != Mathf.Sign(p.y) && p.x < OjingField.Base) { r.up = true; Snd("ting", .7f * Near(k), 1.2f); if (k == My) { hud.Big("암행어사 출두요!", 1.3f, Gold); Tell(My, "암행어사다! 두 발!"); talk.Hint("왼쪽 단추", "누른 채 밀기, 당기기", "Space", "쏙 비키기"); } else Tell(k, "암행어사 출두요!"); }
            else Out(k, r.atk ? "금 넘음" : "금 밟음");
        }
    }
    // 깽깽이. 디디고, 웅크렸다, 뜸. 떠 있는 동안은 방향을 못 바꿈. 밀리면 넘어지지 않으려고 쏠린 쪽으로 저절로 뛰게 됨
    void Hopping(Kid k, float dt)
    {
        var m = k.m; var r = ro[k.id]; m.one = true; r.foot = r.side > 0 ? 0 : 1; for (int i = 0; i < 2; i++) k.f.fold[i] = Mathf.MoveTowards(k.f.fold[i], i == r.foot ? 0 : 1, dt * 7);
        if (r.air) { r.airU += dt / r.airT; k.f.hop = r.high * 4 * r.airU * (1 - r.airU); m.lean *= Mathf.Exp(-2.5f * dt); m.Step(dt, m.v, -m.lean * 10); if (r.airU >= 1) { r.air = false; m.air = 0; k.f.hop = 0; r.rest = r.high > .2f ? .24f : .13f; m.leanV += m.v * (r.high > .2f ? .13f : .06f); m.v *= .12f; Snd("sabak", .55f * Near(k), R(.8f, 1)); if (r.high > .2f) puffs.Dust(m.p, .6f, 5); Line(k, false); } return; }
        r.rest -= dt; k.f.hop = -.035f * Mathf.Clamp01(r.rest / .13f); m.Step(dt, Vector2.zero, -m.lean * 5 - m.leanV * 1.2f); float tilt = m.lean.magnitude; bool go = k.want.magnitude > .3f, must = tilt > .13f; if (r.rest <= 0 && (go || must) && !m.down)
        {
            bool big = r.big > 0; float len = big ? 1.62f : .50f; if (big && k == My && r.atk && !r.up && m.p.x > 2.1f && m.p.x < 3.4f && Mathf.Abs(m.p.y) < 1.25f) { var over_ = new Vector2(2.68f, -Mathf.Sign(m.p.y) * .84f) - m.p; if (Vector2.Dot(over_.normalized, k.want.normalized) > .55f) k.want = over_; }      // 허리 건너기는 대충 그쪽이면 똑바로
            var by = (go ? k.want.normalized * (big ? len : Mathf.Min(len, k.want.magnitude * .24f)) : Vector2.zero) + (must ? m.lean.normalized * Mathf.Min(.7f, tilt * 2.6f) : Vector2.zero); r.airT = big ? .43f : .27f; r.high = big ? .25f : .10f; r.airU = 0; r.air = true; r.dir = m.p; r.big = 0; m.v = by / r.airT; m.air = r.airT + .1f; m.lean *= .35f; m.leanV *= .3f; if (k == My) Snd("press", big ? .3f : .16f, big ? .9f : 1.3f);
        }
    }

    // ── 밀고 당기기 ── dir로 power만큼. 한 발이면 훨씬 크게 휘청함. 헛치면 자기가 쏠림
    void Shove(Kid a, Kid b, Vector2 dir, float power)
    {
        var rb = b != null ? ro[b.id] : null; bool near = b != null && !rb.dead && (b.m.p - a.m.p).magnitude < 1.02f, gone = b != null && rb.dodge > 0 && (b.m.p - a.m.p).magnitude < 1.5f; Snd("hwak", .4f * Near(a), 1.2f);
        // 비켰음. 민 애가 제 힘에 앞으로 쏠려 감. 금이 가까우면 그대로 넘음
        if (gone) { a.m.lean = Vector2.zero; a.m.leanV = dir * power * (a.m.one ? .30f : .34f); a.m.v = dir * power * (a.m.one ? .5f : 1.05f); a.m.air = a.m.one ? 0 : .20f; ro[a.id].slip = .75f; ro[a.id].cool = 1.1f; Snd("sabak", .6f * Mathf.Max(Near(a), Near(b)), .7f); puffs.Dust(a.m.p, .7f, 8); a.a.Face(3); StartCoroutine(After(.8f, () => { if (!ro[a.id].dead) a.a.Face(0); })); if (b == My) { hud.Big("", .7f, Gold); rb.dodgeCool = 0; rb.slip = 0; Thud(.07f); last = "비킴 " + a.name; } else if (a == My) { hud.Big("", .6f, Pale); Rumble(.3f, .1f); } return; }
        if (!near) { a.m.leanV += dir * power * .22f; if (!a.m.one) a.m.v += dir * power * .3f; return; }
        // 가던 쪽으로 보태면 크게 휘청, 거슬러 버티고 있으면 덜 밀림
        rb.hurt = Time.time; rb.by = $"{a.name} {(Vector2.Dot(dir, b.m.p - a.m.p) > 0 ? "밀기" : "당기기")} {power:0.0}"; bool one = b.m.one || rb.air; float al = Vector2.Dot(b.want, dir), k = one ? (al < -.8f ? .65f : 1) : rb.slip > 0 ? 1.55f : al > .8f ? 1.35f : al < -.8f && b.m.Speed < 1.1f ? .50f : 1; if (!one && k > .6f && rb.slip <= 0) { b.m.v *= .25f; rb.slip = .16f + .10f * power * k; } b.m.leanV += dir * power * (one ? .30f : k > 1.5f ? .20f : .12f) * k; b.m.v += dir * power * (rb.air ? .40f : one ? .18f : 1.15f) * k; a.m.v -= dir * power * (k < .6f ? .45f : .18f); rb.wind = 0; rb.fake = false; rb.cool = Mathf.Max(rb.cool, k > 1.3f ? .6f : .35f); Snd("chal", .55f * Mathf.Max(Near(a), Near(b)), k < .6f ? R(.6f, .7f) : R(.75f, .9f)); if (power * k > 2.2f) puffs.Dust(b.m.p, .5f, 5); if (b == My) { cam.Shake(.2f + power * k * .10f); Rumble(.5f, .12f); if (k < .6f) hud.Big("", .6f, Gold); } else b.a.Face(k < .6f ? 6 : 3);
        if (a == My) { cam.Punch(k > 1.3f ? .8f : .5f); Rumble(.35f, .08f); if (k > 1.3f) { hud.Big("", .6f, Gold); Thud(.08f); } else if (k < .6f) hud.Big("", .5f, Pale); last = $"{(Vector2.Dot(dir, b.m.p - a.m.p) > 0 ? "밀기" : "당기기")} {b.name} 세기 {power:0.0} 곱 {k:0.00}{(one ? " 한 발" : "")}"; } StartCoroutine(After(.5f, () => { if (!rb.dead) b.a.Face(0); }));
    }
    // 두 발일 때 쏙 비키기. 상대가 손을 뻗는 순간에 맞추면 헛손질. 괜히 비키면 잠깐 빔
    bool Dodge(Kid k, Vector2 way) { var r = ro[k.id]; if (r.dodgeCool > 0 || r.slip > 0 || r.air || k.m.one || k.m.down || r.dead || way.sqrMagnitude < .01f) return false; r.dodge = .30f; r.slip = .52f; r.dodgeCool = 1.2f; r.wind = 0; k.m.v = way.normalized * 3.7f; k.m.air = .15f; k.m.lean = k.m.leanV = Vector2.zero; Snd("sabak", .5f * Near(k), 1.2f); puffs.Dust(k.m.p, .4f, 5); return true; }
    // 금을 안 밟고 비킬 수 있는 쪽
    bool Room(Kid k, Vector2 from, out Vector2 way) { var m = k.m; var s = new Vector2(-from.y, from.x) * (Random.value < .5f ? 1 : -1); way = s; foreach (var w in new[] { s, -s, from }) { var to = m.p + w * .72f; if (!OjingField.Cross(m.p, to) && (OjingField.InHead(to) || OjingField.Near(to, out _) > .16f)) { way = w; return true; } } return false; }
    bool HandsOn => Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.rightShoulder.isPressed;
    bool Foe(Kid a, Kid b) => b != Ref && ro[a.id].atk != ro[b.id].atk && !ro[b.id].dead;
    void Mine(float dt, bool rest)
    {
        var r = Me_; bool hands = HandsOn && !rest; handsUp = Mathf.MoveTowards(handsUp, hands ? 1 : 0, dt * 9); k_ = Keys(r.up || !r.atk ? 2.7f : 2.4f); My.want = rest ? Vector2.zero : k_; bool sp_ = Pad.Kb != null && Pad.Kb.spaceKey.wasPressedThisFrame || Pad.Gm != null && Pad.Gm.buttonSouth.wasPressedThisFrame; if (OneFoot(My) || r.air) { if (Pad.Fire && Pad.Kb != null && Pad.Kb.spaceKey.isPressed || Pad.Gm != null && Pad.Gm.buttonSouth.isPressed) r.big = .3f; else r.big = 0; } else { r.big = 0; if (sp_ && !rest) Dodge(My, k_.magnitude > .3f ? k_ : -Ahead); } if (r.big <= 0) My.want = Hem(My.m, r, My.want, OneFoot(My)); if (Time.time - mak < .05f && makH != r) { makH = r; talk.Hint("A D", "옆으로 나가기"); } Face_(dt, hands && Lock != null);
        if (!hands) { Lock = null; Turn_(); return; } if (Lock == null || ro[Lock.id].dead || (Lock.m.p - My.m.p).magnitude > 2.2f) Lock = play.Where(k => Foe(My, k) && (k.m.p - My.m.p).magnitude < 1.9f && Vector2.Dot((k.m.p - My.m.p).normalized, Ahead) > .3f).OrderBy(k => (k.m.p - My.m.p).magnitude).FirstOrDefault();
        if (Lock != null) { var d = Lock.m.p - My.m.p; float to = Mathf.Atan2(-d.y, d.x); lookY += Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad * (1 - Mathf.Exp(-10 * dt)); lookP = Mathf.Lerp(lookP, -.22f, 1 - Mathf.Exp(-6 * dt)); } else Turn_(.5f);
        float sp = stroke.magnitude / Mathf.Max(dt, .004f); if (r.cool <= 0 && handsUp > .7f) { if (sp > .55f) { gather += stroke; peak = Mathf.Max(peak, sp); held += dt; } else if (held <= 0) { gather = Vector2.zero; peak = 0; } if (held > .07f || held > 0 && sp < .55f) { var way = gather.normalized; var dir = (Ahead * way.y + Right_ * way.x * .8f).normalized; float pw = Mathf.Clamp(1.0f + peak * .85f, 1.2f, 3.1f); Shove(My, Lock, dir, pw); r.cool = .45f; pushV = way.y >= -.2f ? 5.5f : -5; sideV = way.x * .25f; gather = Vector2.zero; peak = held = 0; } }
    }
    Vector2 k_, gather; float peak, held, sideV;
    static readonly Vector3 U = Vector3.up;
    void Shoving(float dt) { var e = EyeAt; var f = F3(Ahead); var r = F3(Right_); sideV = Mathf.MoveTowards(sideV, 0, dt * .8f); float z = .36f + Mathf.Clamp(push, -.6f, 1) * .24f; for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; (i == 0 ? son : left).Palm(W(e + f * z + r * (s * .13f + sideV) - U * Mathf.Lerp(.42f, .15f, handsUp)), stage.TransformDirection((U * (push < -.05f ? .25f : .9f) + f * .55f).normalized), stage.TransformDirection((-f + U * .5f).normalized), push < -.05f ? Son.Grab : Son.Flat); } }
    void Balance() { if (third) return; var e = EyeAt; var f = F3(Ahead); var r = F3(Right_); float u = Me_.air ? Mathf.Sin(Me_.airU * Mathf.PI) : 0, tilt = Vector2.Dot(My.m.lean, Right_) / Mom.Fall; for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; (i == 0 ? son : left).Palm(W(e + f * .36f + r * s * .29f - U * (.25f - .10f * u - .15f * tilt * s)), stage.TransformDirection((f * .8f + r * s * .7f + U * .15f).normalized), stage.TransformDirection(U), Son.Flat); } }
    // 나 말고 딴 애들 팔. 밀기 전에 뒤로 뺐다가 뻗음
    void Arms(Kid k, float dt) { var r = ro[k.id]; if (k == My || r.foe == null || r.wind <= 0 && r.grab <= 0) return; var d = r.foe.m.p - k.m.p; var n = d.normalized; var s = new Vector2(-n.y, n.x); float ext = r.grab > 0 ? Mathf.Min(.52f, d.magnitude - .16f) : Mathf.Lerp(.16f, .28f, Mathf.Clamp01(r.wind * 3)); k.a.reach = W(F3(k.m.p + n * ext - s * .10f) + U * .84f); k.a.reach2 = W(F3(k.m.p + n * ext + s * .10f) + U * .84f); k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, 1, dt * 9); }
    void Neck(float dt) { warn -= dt; if (phase != "공격" || Me_.up || Me_.dead || warn > 0) return; var p = My.m.p; if (p.x > 2.45f && p.x < 3.3f && !OjingField.InBody(p) && !OjingField.InHead(p) && Mathf.Abs(p.y) < 1.5f) { warn = 6; hud.Big("허리", .9f, Cream); } }

    // ── 애들 머리 ──
    void Think(Kid k, float dt)
    {
        var r = ro[k.id]; var m = k.m; bool mine = k.id == 2 || k.id == 3; float sk = mine ? r.atk ? .32f : .48f : Mathf.Clamp(hard + (r.atk ? -.14f : .12f), .03f, .97f); Kid foe = null; float fd = 9; foreach (var q in play) if (Foe(k, q)) { float d = (q.m.p - m.p).magnitude; if (d < fd) { fd = d; foe = q; } }
        // 밀치기
        if (r.wind > 0) { r.wind -= dt; k.want *= .4f; if (r.foe != null && !ro[r.foe.id].dead) { Aim(m, r.foe.m.p - m.p, dt); if (r.fake && r.wind < .10f) { r.fake = false; r.wind = 0; r.cool = R(.12f, .3f); r.quick = true; } else if (r.wind <= 0) { var d = (r.foe.m.p - m.p).normalized; r.grab = 1; Shove(k, r.foe, r.pull ? -d : d, r.power); r.cool = Mathf.Max(r.cool, R(.8f, 1.7f) * Mathf.Lerp(1.5f, .8f, sk)); } } return; }
        // 상대가 손을 들고 있으면 눈치 보다가 비킴. 너무 일찍 비키면 그 틈에 당함
        if (foe != null && fd < 1.15f && !m.one && !r.air && r.dodgeCool <= 0) { bool up_ = foe == My ? handsUp > .7f && Me_.cool < .1f : ro[foe.id].wind > 0; if (up_) { r.dread += dt; if (r.dread > r.nerve) { r.dread = 0; r.nerve = R(.35f, 1.3f) * Mathf.Lerp(1.4f, .7f, sk); if (Random.value < Mathf.Lerp(.35f, .8f, sk) && Room(k, (m.p - foe.m.p).normalized, out var w)) { Dodge(k, w); return; } } } else r.dread = 0; }
        if (foe != null && fd < .88f && r.cool <= 0 && !r.air && r.slip <= 0)
        {
            r.foe = foe; r.wind = Mathf.Lerp(.50f, .27f, sk) * R(.85f, 1.2f) * (r.quick ? .7f : 1); r.power = Mathf.Lerp(1.35f, 2.3f, sk) * R(.8f, 1.15f); r.fake = !r.quick && foe == My && !Me_.dead && Random.value < Mathf.Lerp(.12f, .38f, sk); r.quick = false; var dd = (foe.m.p - m.p) / Mathf.Max(fd, .01f); float go_ = Vector2.Dot(foe.want, dd); bool line = OjingField.InBody(foe.m.p) != OjingField.InBody(m.p); r.pull = Random.value < (line ? (go_ < -.3f ? .3f + sk * .5f : .15f + sk * .3f) : go_ < -.3f ? .2f + sk * .6f : .08f); return;
        }
        Vector2 to; if (r.atk)
        {
            r.wait -= dt; if (r.wait > 0) { k.want = Vector2.zero; Aim(m, new Vector2(1, 0), dt); return; }
            if (r.gateIn || OjingField.InBody(m.p)) { to = new Vector2(2.0f, 0); if (foe != null && fd < 1.3f) to = m.p + (new Vector2(-1, 0) * 1.2f + new Vector2(0, Mathf.Sign(m.p.y - foe.m.p.y + .01f)) * .8f); float lim = OjingField.Half(Mathf.Max(to.x, OjingField.Apex + .4f)) - .32f; to.y = Mathf.Clamp(to.y, -Mathf.Max(lim, .05f), Mathf.Max(lim, .05f)); k.want = (to - m.p).normalized * 2.6f; k.want = Shy(m, k.want); }
            else if (!r.up)
            {
                // 허리 앞까지 가서 기회를 봄. 막는 애가 붙어 있으면 물러났다 다시 감
                var edge = new Vector2(2.74f, r.side * .80f); var stand = new Vector2(2.66f, r.side * 1.45f); if (OjingField.InHead(m.p)) to = new Vector2(1.9f, r.side * 1.9f); else { r.goal = r.goal == Vector2.zero ? stand : r.goal; bool guard = foe != null && Mathf.Abs(foe.m.p.x - 3.1f) < .7f && fd < 1.15f; if ((m.p - stand).magnitude < .4f && (!guard || Random.value < dt * 1.3f)) r.goal = edge; if (guard && (m.p - edge).magnitude > .5f && Random.value < dt * .3f) r.goal = stand; to = r.goal; }
                if (!OjingField.InHead(m.p) && (m.p - edge).magnitude < .15f) { k.want = new Vector2(R(-.02f, .10f), -r.side) * 2.4f; r.big = 1; r.goal = Vector2.zero; } else { var d = to - m.p; k.want = d.magnitude < .10f ? Vector2.zero : d.normalized * Mathf.Clamp(d.magnitude * 5, .5f, 2.4f); k.want = Shy(m, k.want, true); }
            }
            else { r.side = m.p.y == 0 ? r.side : Mathf.Sign(m.p.y); to = OjingField.Round(m.p, r.side); bool door = Mathf.Abs(m.p.y) < .55f && m.p.x > OjingField.End; bool lead = mine ? Me_.dead || Me_.gateIn || left_ < 24 : left_ < 38 || play.Count(q => ro[q.id].atk && !ro[q.id].dead) < 2 || play.Count(q => ro[q.id].atk && !ro[q.id].dead && ro[q.id].up && q.m.p.x > OjingField.Base) > 1; if (!lead && m.p.x > OjingField.End - .3f) { r.hold -= dt; if (r.hold < 0) { r.hold = R(.7f, 1.6f); r.goal = new Vector2(OjingField.End + R(.45f, 1.0f), r.side * R(.1f, .9f)); } var hd = r.goal - m.p; k.want = hd.magnitude < .12f ? Vector2.zero : hd.normalized * Mathf.Min(1.9f, hd.magnitude * 3); k.want = Shy(m, k.want); Aim(m, foe != null && fd < 2.6f ? foe.m.p - m.p : new Vector2(-1, 0), dt); return; } if (door) { bool block = play.Any(q => Foe(k, q) && (q.m.p - new Vector2(OjingField.End - .6f, 0)).magnitude < .9f); r.wait = block && Random.value < dt * 2 ? R(.2f, .6f) : 0; to = new Vector2(OjingField.End - 1.5f, 0); } k.want = (to - m.p).normalized * 2.7f; if (!door) k.want = Shy(m, k.want); }
        }
        else
        {
            // 수비. 덕배 자리는 허리, 한 명은 문, 한 명은 제일 급한 데
            int post = k.id == 1 || k.id == 0 ? 0 : k.id == 4 || k.id == 2 ? 1 : 2; Kid hot = null; float b = 99; foreach (var q in play) if (Foe(k, q) && !OjingField.InHead(q.m.p)) { var rr = ro[q.id]; float cost = (OjingField.InBody(q.m.p) ? -6 + q.m.p.x * .5f : 0) + (post == 0 ? Mathf.Abs(q.m.p.x - 3) + (rr.up ? 2.5f : 0) : post == 1 ? (rr.up ? (q.m.p - new Vector2(OjingField.End, 0)).magnitude : 9) : (q.m.p - m.p).magnitude); if (cost < b) { b = cost; hot = q; } }
            bool left1 = play.Any(q => Foe(k, q) && !ro[q.id].up); to = post == 0 ? new Vector2(left1 ? 3.5f : 3.0f, 0) : post == 1 ? new Vector2(9.6f, .2f) : left1 ? new Vector2(6.6f, 0) : new Vector2(8.7f, -.3f); if (hot != null && (OjingField.InBody(hot.m.p) || b < 3.2f)) { to = hot.m.p; if (!OjingField.InBody(to)) { OjingField.Near(to, out var at); to = at + (new Vector2(Mathf.Clamp(at.x, 3.3f, 9.6f), 0) - at).normalized * .30f; } else to += (new Vector2(1.9f, 0) - to).normalized * .50f; if ((to - OjingField.HeadAt).magnitude < OjingField.R + .30f) to = OjingField.HeadAt + (to - OjingField.HeadAt).normalized * (OjingField.R + .30f); }      /* 수비는 머리에 들어가면 죽으니 그 앞까지만 */
             var d = to - m.p; k.want = d.magnitude < .10f ? Vector2.zero : d.normalized * Mathf.Min(Mathf.Lerp(1.9f, 2.7f, sk), d.magnitude * 4); k.want = Shy(m, k.want);
        }
        var face = foe != null && fd < 2.4f ? foe.m.p - m.p : k.want; Aim(m, face, dt);
    }
    // 내 발로는 금을 안 밟음. 밀리거나 헛손질하면 넘어감
    Role makH; static float mak = -9;      // 머리에서 몸통으로 바로 가려다 막힌 때
    static Vector2 Hem(Mom m, Role r, Vector2 want, bool hop) { if (want.sqrMagnitude < .01f) return want; var p = m.p + (hop ? want.normalized * .56f : m.v * (m.v.magnitude / 22 + .03f) + want.normalized * .12f); if (OjingField.InHead(m.p)) { if (r.atk && !r.gateIn && OjingField.InBody(p)) { if (want.x > .5f) mak = Time.time; want.x = Mathf.Min(0, want.x); } return want; } if (OjingField.InHead(p)) { if (r.atk) return want; if (!r.atk) want.x = Mathf.Max(0, want.x); return want; } if (!OjingField.Cross(m.p, p) && OjingField.Near(p, out _) > .10f) return want; OjingField.Near(m.p, out var at); var n = (m.p - at).normalized; float into = Vector2.Dot(want, n); if (into < 0) want -= n * into; return want; }
    // 금 앞에서는 멈칫함
    static Vector2 Shy(Mom m, Vector2 want, bool hop = false) { if (OjingField.InHead(m.p)) return want; var p = m.p + (hop ? want.normalized * .58f : m.v * .16f + want * .08f); float d = OjingField.Near(p, out var at); bool cross = OjingField.Cross(m.p, p); if (!cross && d > .17f) return want; OjingField.Near(m.p, out at); var n = (m.p - at).normalized; float into = Vector2.Dot(want, n); if (into < 0) want -= n * into; return want * .8f + n * (hop ? .9f : .7f); }

    protected override void Wipe() { foreach (var g in lines) if (g) Destroy(g); lines.Clear(); foreach (var k in kid) { k.f.hop = 0; k.a.reachW = k.a.reachW2 = 0; } base.Wipe(); }

    // ── 시험 손 ──
    float bflick, bdare;
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; if (phase != "공격" && phase != "수비" || Me_ == null || Me_.dead) return; var m = My.m; Vector2 Look(Vector2 d) { float a = Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad; return new Vector2(Mathf.Clamp(a / (2.6f * .0004f) * .2f, -90, 90), 0); }
        Kid foe = null; float fd = 9; foreach (var q in play) if (Foe(My, q)) { float d = (q.m.p - m.p).magnitude; if (d < fd) { fd = d; foe = q; } } var keep = (My.want, Me_.wait, Me_.goal); float side = Me_.side; var big = Me_.big;
        if (foe != null && fd < 1.05f && Vector2.Dot((foe.m.p - m.p).normalized, Ahead) > .4f && Me_.cool < .25f) { press = true; if (Me_.cool <= 0 && handsUp > .75f && Lock != null) { bflick += Time.deltaTime; var dd = (foe.m.p - m.p).normalized; float go = Vector2.Dot(foe.want, dd), lag = ro[foe.id].slip > 0 || Mathf.Abs(go) > .8f || skill < .4f ? Mathf.Lerp(.35f, .08f, skill) : .75f; if (bflick > lag) { mv = new Vector2(0, Mathf.Lerp(45, 110, skill) * (skill > .4f && go < -.8f && ro[foe.id].slip <= 0 ? -1 : 1)); if (bflick > lag + .12f) bflick = 0; } } return; } bflick = 0;
        var hit = play.FirstOrDefault(q => Foe(My, q) && ro[q.id].foe == My && ro[q.id].wind > 0 && ro[q.id].wind < .24f); if (hit != null && !m.one && !Me_.air && Me_.dodgeCool <= 0 && bdare < Time.time) { bdare = Time.time + .5f; if (Random.value < skill && Room(My, (m.p - hit.m.p).normalized, out var w)) { Press(w); kSpace = true; return; } }
        float c = Me_.cool; Me_.cool = 9; Think(My, Time.deltaTime); Me_.cool = c; var want = My.want; bool jump = Me_.big > .9f; My.want = keep.Item1; Me_.big = big; if (!third) m.yaw = -lookY; kSpace = jump; if (want.magnitude > .3f) { mv = Look(foe != null && fd < 2 ? foe.m.p - m.p : want); Press(want.normalized); }
    }
}
