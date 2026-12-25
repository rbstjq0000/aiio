using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 경찰과 도둑. 놀이터를 다 씀. 뺑뺑이 앞이 감옥
// 쫓는 재미는 세 군데서 나옴: 막힌 것을 사이에 두고 도는 눈치 싸움, 덮치기(빗나가면 크게 비틀)랑 그걸 피하는 것, 손잡고 늘어선 애들 구하기
// 도둑: 넘고 빠져나가고, 덮칠 때 꺾거나 숙이고, 약 올려서 경찰을 끌고 다님. 아슬아슬하게 피하면 숨이 돌아옴
// 경찰: 달리는 건 조금 빠르지만 못 꺾음. 덮칠 때를 재고, 둘이 양쪽에서 몰기
// 잡히면 손잡고 늘어서서 기다림. 줄을 돌려 구하러 온 애한테 손을 내밀 수 있음
public class Gyeong : Tte
{
    public static float hard = .25f; public static bool first; public Transform jail; const float Limit = 75, Cell = .80f, HoldSec = .60f, LeapT = .30f, LeapV = 5.5f, TripT = .95f, DuckT = .40f, ArmLen = .56f;
    protected override string[] Hello => new[] { "경찰과 도둑 할 사람! 감옥은 뺑뺑이 앞!", "경도 하자, 경도!" }; protected override string[] Again => new[] { "또 해? 이번엔 다 잡는다.", "두 번 잡히면 못 나오는 거다." }; protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => 2; protected override float Big => .88f;
    protected override Vector3 Stand_(int w) => new Vector3(0, 0, w == 0 ? .4f : -.4f); protected override float Turn(int w) => 90; public override Vector3 Mark => Here ? base.Mark : W(new Vector3(0, .9f, 0)); public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x, p.z - .4f).magnitude - .9f); }
    protected override Vector3 Behind => new Vector3(2.35f, 1.10f, -.24f);

    public override string Shot => My.Busy ? "넘기" : ro[0] != null && ro[0].jailed && My.set ? "감옥" : ro[0] != null && ro[0].by != null ? "잡힘" : phase;
    class Role
    {
        public bool cop, jailed, done, crouch, save; public int times; public float wind = 1, wait, free, tick, call, mock, mockAt;       // wind 숨, free 풀려나서 안 잡히는 동안, mock 약 올린 지 얼마 안 됨
        public float leap = -1, cool, trip, near; public Vector2 dir, way;      // 덮치기: 지난 시간, 다시 할 때까지, 비틀거리는 동안
        public float duck = -1, duckCool, react = -1, veer; public int plan; public Vector2 veerTo;      // 피하기: 숙인 시간, 알아챌 때까지, 꺾는 동안
        public Kid by, prey; public float hold, spare; public int slips, order;
        public float seen = 9, flip, loopT, glance; public int side = 1, loop = -1; public Vector2 last, goal;
        public bool wPass, wLeap, wDuck, wMock; public Vector2 wDir; public float wAt;
    }
    readonly Role[] ro = new Role[7]; Vector2 cell; float left_, yank, pant_, sidePull, chain, slap, bt; int pulls, caught, turnNo; Kid holding; string why = ""; int saved, dodged, nabbed; public static readonly int[] Tally = new int[8]; static float R(float a, float b) => Random.Range(a, b); Role Me_ => ro[0];
    IEnumerable<Kid> Cops => kid.Where(k => ro[k.id].cop); IEnumerable<Kid> Thieves => kid.Where(k => !ro[k.id].cop); bool Caged(Kid k) => ro[k.id].jailed && !ro[k.id].done; bool Loose(Kid k) => !ro[k.id].cop && !ro[k.id].jailed; bool Ours(Kid k) => ro[k.id].cop == Me_.cop; bool Late => left_ < 15;
    static bool MouseHit => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame || Gamepad.current != null && Gamepad.current.rightTrigger.wasPressedThisFrame;
    static bool Down(Key k) => Keyboard.current != null && Keyboard.current[k].wasPressedThisFrame; static bool On(Key k) => Keyboard.current != null && Keyboard.current[k].isPressed;

    protected override IEnumerator Rounds()
    {
        var j = L(jail.position); cell = new Vector2(j.x, j.z); if (marks_.Count == 0) Scratch(Enumerable.Range(0, 41).Select(i => cell + new Vector2(Mathf.Cos(i / 40f * 6.2832f), Mathf.Sin(i / 40f * 6.2832f)) * Cell).ToArray());
        for (int i = 0; i < 7; i++) ro[i] = new Role(); score[0] = score[1] = 0; Count(); lookY = lookP = 0; cam.Cut(); Eye(true); bool cop = first; int n = 0; while (score[0] < 2 && score[1] < 2) { n++; yield return Bout(cop, n); cop = !cop; }
        cam.roll = 0; bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); foreach (var k in kid) { k.set = false; Still(k); if (k.m.down) Up(k); } yield return End(win, $"{score[0]} 대 {score[1]}", win ? new[] { "너 왜 이렇게 빨라?", "아, 숨차. 내가 졌다." } : new[] { "뛰어 봤자 벼룩이지.", "너 잡느라 신발 벗겨졌어." });
    }
    void Still(Kid k) { k.f.crouch = k.f.hop = k.f.lean = 0; k.f.fold[0] = k.f.fold[1] = 0; k.pass.t = -1; k.f.look = null; k.f.lookWide = 100; k.a.reachW = k.a.reachW2 = 0; }
    IEnumerator End(bool win, string big, string[] says)
    {
        phase = "끝남"; Eye(false); son.Hide(); left.Hide(); var c = cell + new Vector2(2.4f, 0); for (int i = 0; i < 7; i++) { kid[i].f.speed = 0; kid[i].m.Stand(c + new Vector2(Ours(kid[i]) ? .15f : -.55f, new[] { 0, -.55f, -.72f, .72f, .55f, 1.25f, -1.25f }[i]), 0); Pose(kid[i], .1f); }
        cam.roll = 0; cam.To(new Vector3(c.x + 3.3f, 1.2f, .3f + c.y), new Vector3(c.x, .74f, c.y), 42, 0, .4f); hud.Big(big + (win ? ", 이겼다!" : ", 졌다"), 2.2f, win ? Gold : Pale); Snd(win ? "win" : "lose", .8f); foreach (var k in kid) { bool up = Ours(k) == win; k.a.Go(up ? Acting.Cheer : Acting.Sulk, 3, .5f); k.a.Face(up ? 2 : 4); if (up) StartCoroutine(Hop(k.a, 3)); } yield return new WaitForSeconds(1.4f); Say(1, says); yield return new WaitForSeconds(1.7f);
    }
    static readonly string[] Num = { "하나", "둘", "셋", "넷", "다섯", "여섯", "일곱", "여덟", "아홉", "열!" };


    IEnumerator Bout(bool cop, int n)
    {
        phase = "모임"; talk.Hint(); holding = null; caught = saved = dodged = nabbed = 0; wide = 1; hud.Tag($"{n}번째 판", cop ? "경찰 둘, 현우랑 같이" : "도둑 다섯, 경찰은 덕배랑 보라"); foreach (var k in kid) { if (k.m.down) Up(k); k.a.Off(); k.a.Face(0); k.set = false; Still(k); ro[k.id] = new Role { cop = cop ? k.id == 0 || k.id == 2 : k.id == 1 || k.id == 4, wait = R(0, .5f), side = Random.value < .5f ? 1 : -1 }; k.slowPass = ro[k.id].cop ? 1.30f : 1; } foreach (var k in kid) if (k != My) k.skill = Ours(k) ? Mathf.Clamp01(Skills[k.id] + .10f) : Mathf.Clamp01(Skills[k.id] + (hard - .35f) * .7f);
        aim = 0; int a = 0, b = 0; var at = kid.Select(k => ro[k.id].cop ? cell + new Vector2(-.1f, (a++ - .5f) * .6f) : cell + new Vector2(1.9f, (b++ - 2) * .55f)).ToArray(); yield return Gather(k => at[k.id], k => ro[k.id].cop ? 180 : 0, 3.6f, 6); left_ = Limit;
        phase = "세기"; Tell(cop ? Deok : My, cop ? "우리 도둑이다! 튀어!" : "도둑이다, 튀자!"); hud.Big(cop ? "열 셀 때까지 기다려" : "열 셀 동안 튀어!", 1.2f, Gold); if (!cop) Hints(); foreach (var k in Cops) if (k != My) { k.a.Go(Hide_, 4, .7f); k.a.Face(1); }
        for (int i = 0; i < 10; i++) { var who = cop ? My : Cops.First(k => k != My); Voice.Say(who.mouth, Num[i], who.high, .32f * Mathf.Max(.4f, Near(who))); for (float t = 0; t < .42f; t += Time.deltaTime) { Tick_(true); if (cop) Cover(); yield return null; } }
        close = 1; foreach (var k in Cops) { k.a.Off(); k.a.Face(0); } phase = cop ? "경찰" : "도둑"; Hints(); hud.Big(cop ? "잡아라!" : "경찰 온다!", 1, Gold); Tell(cop ? kid[2] : Deok, "다 셌다! 잡으러 간다!"); if (cop) lookY += Mathf.PI; int won = -1; bool late = false;
        while (won < 0)
        {
            left_ -= Time.deltaTime; Tick_(false); int free = Thieves.Count(Loose), all = Thieves.Count(); int over = Thieves.Count(k => ro[k.id].done); hud.Tag($"{Mathf.CeilToInt(Mathf.Max(0, left_))}초", $"도둑 {free}명 남음, {all - free}명 잡힘" + (over > 0 ? $" ({over}명은 끝)" : ""));
            if (Late && !late) { late = true; hud.Big("밥 먹을 시간 다 됐다!", 1.4f, Gold); Shout(cop ? kid[2] : Deok, "빨리 잡아! 다 잡아!"); } if (free == 0) won = cop ? 0 : 1; else if (left_ <= 0) won = (free * 2 >= all) == cop ? 1 : 0; yield return null;
        }
        score[won]++; Count(); int f2 = Thieves.Count(Loose); last = $"{n}판 {(cop ? "경찰" : "도둑")} {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} 남은 시간 {left_:0} 남은 도둑 {f2} 덮침 {Tally[0]} 잡음 {Tally[1]} 뿌리침 {Tally[2]} 피함 {Tally[3]} 넘음 {Tally[4]} 탈옥 {Tally[5]} {why}"; int vault = Tally[6]; System.Array.Clear(Tally, 0, 8); why = ""; Drop(); if (f2 > 0) Voice.Say(kid[3].mouth, "얘들아, 밥 먹어라!", .74f, .30f); hud.Big(f2 == 0 ? "다 잡았다!" : won == 0 ? cop ? "거의 다 잡았다!" : "끝까지 버텼다!" : "밥 먹으러 오래!", 1.5f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f); talk.Hint(); phase = "쉼"; hud.Tag(cop ? $"내가 잡은 애 {nabbed}명" : saved > 0 ? $"내가 구한 애 {saved}명" : dodged > 0 ? $"덮칠 때 {dodged}번 피함" : f2 > 0 && Loose(My) ? "한 번도 안 잡힘" : "이번엔 헛고생", $"도둑 {5 - f2}명 잡힘"); last += $" 나: 구함 {saved} 피함 {dodged} 잡음 {nabbed} 넘음 {vault}"; foreach (var k in kid) if (k != My) k.a.Face(Ours(k) == (won == 0) ? 2 : 4); for (float t = 0; t < 1.6f; t += Time.deltaTime) { Tick_(true, true); yield return null; } foreach (var k in kid) { k.set = false; Still(k); }
    }
    void Hints() { if (Me_.cop) talk.Hint("W", "뛰기", "Space", "질주, 넘기", "왼쪽 단추", "덮치기"); else talk.Hint("Space", "질주, 넘기", "R", "숙이기", "Q", "뒤 보기", "왼쪽 단추", "약 올리기"); }
    float aim; protected override void After_(float dt) { float to = My.m.Speed > .6f ? Mathf.Atan2(-My.m.v.y, My.m.v.x) : Me_.cop ? Mathf.PI : 0; lookY += Mathf.Clamp(Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad, -5 * dt, 5 * dt); lookP = Mathf.MoveTowards(lookP, 0, dt); MyEye(); Hands(dt, false); }
    void Cover() { if (third) { lookY = Mathf.PI; close = .6f; My.m.yaw = Mathf.PI; if (My.a.want < 1) { My.a.Go(Hide_, 4, .7f); My.a.Face(1); } MyEye(); return; } lookY = Mathf.PI; lookP = -.10f; MyEye(); var e = EyeAt; var f = F3(Ahead); var r = F3(Right_); for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; (i == 0 ? son : left).Palm(W(e + f * .21f + r * s * .085f - Vector3.up * (.045f + .008f * Mathf.Sin(Time.time * 2))), stage.TransformDirection((Vector3.up - r * s * .42f).normalized), stage.TransformDirection(-f), Son.Cup); } }


    // ── 길 찾기 ── 열여섯 쪽을 다 재 보고 제일 나은 쪽으로. 벽이랑 무서운 애를 피함
    Vector2 Steer(Kid k, Vector2 want, float fear)
    {
        var r = ro[k.id]; var p = k.m.p; Vector2 best = Vector2.zero; float bs = -99; for (int i = 0; i < 16; i++) { float a = i / 16f * 6.2832f; var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); float s = Vector2.Dot(d, want) + Vector2.Dot(d, r.dir) * .30f; for (int w = 0; w < walls.Count; w++) { var q = walls[w]; bool In(Vector2 x, float g) => Mathf.Abs(x.x - q.x) < q.z + g && Mathf.Abs(x.y - q.y) < q.w + g; if (In(p + d * .45f, .24f)) s -= 3; else if (In(p + d * 1.1f, .28f)) s -= 1.3f; else if (fear > 0 && In(p + d * 2.2f, .3f)) s -= .5f; } if (fear > 0) foreach (var c in kid) if (ro[c.id].cop != r.cop && !ro[c.id].jailed) { var to = p + d * 1.2f - (c.m.p + c.m.v * .3f); s -= fear / Mathf.Max(.25f, to.sqrMagnitude); } if (s > bs) { bs = s; best = d; } } r.dir = best; return best;
    }
    static readonly Vector2[] Dirs = { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1) };
    bool Sees(Kid c, Kid t) { var d = t.m.p - c.m.p; float q = d.magnitude; if (q < 1.4f) return true; if (q < 3.6f && t.m.Speed > 2.2f || ro[t.id].mock > 0 && q < 9) return true; return q < 11 && Vector2.Dot(d / q, c.m.Fore) > .15f && See(c.m.p, t.m.p, ro[t.id].crouch ? .4f : .9f); }
    // 애들이 부르는 자리 이름
    static readonly (string n, float x, float y)[] Spots = { ("미끄럼틀", -.8f, 5.3f), ("시소", -8.2f, .2f), ("뺑뺑이", 3.6f, 2.9f), ("그네", -7, 5.6f), ("토관", -5.1f, -4.25f), ("타이어", -10, -5.2f), ("타이어", 7.2f, 4.7f), ("철봉", 7.4f, 7.4f), ("구름사다리", 7.6f, .8f), ("의자", -3.4f, 9.2f), ("의자", 4.4f, 9.2f) };
    string Where(Vector2 p) { var w = W(F3(p)); return Spots.OrderBy(s => (s.x + w.x) * (s.x + w.x) + (s.y + w.z) * (s.y + w.z)).First().n; }

    // ── 한 박자 ──
    void Tick_(bool calm, bool rest = false)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); foreach (var k in kid)
        {
            var m = k.m; var r = ro[k.id]; k.want = Vector2.zero; r.free -= dt; r.call -= dt; r.mock -= dt; r.cool -= dt; r.duckCool -= dt; float push = r.cop ? 10.5f : 14;
            if (rest) { }
            else if (r.jailed) Wait_(k, dt);
            else if (calm && r.cop) { }
            else if (k == My) { Turn_(holding != null || r.by != null ? .25f : Behind_ ? .4f : 1); Mine(calm, dt); }
            else if (r.cop) Police(k, dt); else Thief(k, dt);
            if (r.jailed) { k.f.look = null; float to = r.order * .62f + .12f; var at = r.done ? cell + new Vector2(-.15f + .25f * (r.order / 2), (r.order % 2 == 0 ? 1 : -1) * (1.35f + .55f * (r.order / 2))) : cell + Dir(chain) * to; if (r.done && k.set && k.a.want < 1) { k.a.Go(Sit_, 3, .7f); k.a.Face(4); } if (k.set) { m.p = Vector2.Lerp(m.p, at, 1 - Mathf.Exp(-7 * dt)); m.v = Vector2.zero; Block(m); } else { k.want = Route(m.p, at) * Mathf.Min(4.8f, (at - m.p).magnitude * 5 + .5f); Drive(k, dt, 16); if ((m.p - at).magnitude < .4f) k.set = true; } if (k != My || !third) Aim(m, r.done ? new Vector2(1, 0) : k.set ? Dir(chain) + Side(chain) * .5f : m.v, dt, 6); else Aim(m, k.set ? Ahead : m.v, dt, 6); k.f.crouch = Mathf.MoveTowards(k.f.crouch, 0, dt * 3); Pose(k, dt); continue; }
            Moves(k, dt, calm || rest); if (r.by != null || holding == k) k.want *= .45f; if (r.trip > 0) { r.trip -= dt; k.want *= .22f; push *= .6f; } if (r.mockAt > 0) { r.mockAt -= dt; k.want = Vector2.zero; if (r.mockAt <= 0) { k.a.Off(); k.a.Face(0); } } if (r.duck >= 0) k.want *= .62f; if (r.veer > 0) { r.veer -= dt; k.want = r.veerTo * 4.1f; push = 21; }
            if (r.leap >= 0) { m.v = r.dir * LeapV * (1 - .35f * r.leap / LeapT); m.p += m.v * dt; Block(m); Aim(m, r.dir, dt, 20); } else { Drive(k, dt, push); if (k.Busy) { } else if (k == My) Face_(dt); else if (calm && r.cop) Aim(m, new Vector2(-1, 0), dt); else Aim(m, k.want, dt, 11); }
            float lean = r.leap >= 0 ? 34 : r.trip > .25f ? 30 : 0; k.f.lean = Mathf.Lerp(k.f.lean, lean, 1 - Mathf.Exp(-(lean > 0 ? 20 : 8) * dt)); if (!k.Busy) k.f.crouch = Mathf.MoveTowards(k.f.crouch, r.duck >= 0 ? .40f : r.crouch ? .32f : 0, dt * (r.duck >= 0 ? 5 : 2.4f)); Glance(k, dt); Pose(k, dt); if (r.trip > 0) k.f.arms = Mathf.MoveTowards(k.f.arms, .8f, dt * 14);
        }
        Bump(); if (!calm) { Leaps(dt); Holds(dt); Rescue(dt); } Links(dt); View_(dt, calm && Me_.cop);
    }
    static Vector2 Dir(float a) => new Vector2(Mathf.Cos(a), Mathf.Sin(a)); static Vector2 Side(float a) => new Vector2(-Mathf.Sin(a), Mathf.Cos(a));
    // 쫓기는 애는 자꾸 뒤를 힐끔거리고, 쫓는 애는 잡을 애만 봄
    void Glance(Kid k, float dt)
    {
        var r = ro[k.id]; r.glance -= dt; Kid at = null; if (r.cop) at = k == My ? holding : r.prey; else { float b = 6; foreach (var c in Cops) { float d = (c.m.p - k.m.p).magnitude; if (d < b) { b = d; at = c; } } if (r.glance < -.55f) r.glance = R(.5f, 1.3f); if (r.glance > 0) at = null; } k.f.lookWide = 180; k.f.lookRange = 14; k.f.look = at?.a.Head;
    }
    void Mine(bool calm, float dt)
    {
        var r = Me_; bool dash = On(Key.Space) && r.wind > .02f && Pad.Move.sqrMagnitude > .1f; r.crouch = !r.cop && Pad.Sneak && r.duck < 0; float top = r.crouch ? 1.2f : dash ? r.cop ? 4.45f : 4.25f : r.cop ? 3.35f : 3.25f; Breath(My, dash && My.m.Speed > 2, dt); My.want = Keys(top); if (calm && phase == "쉼") return;
        if (r.by != null || holding != null) return; var go = My.want.sqrMagnitude > .1f ? My.want.normalized : Front; if (Down(Key.Space) || On(Key.Space) && My.m.Speed < 1.2f && My.want.sqrMagnitude > .1f) if (Leap_(My, go)) Vaulted(My);
        if (!r.cop && Down(Key.R)) Duck(My); if (MouseHit) { if (r.cop) { var d = Front; if (third) d = Ahead; Kid near = Thieves.Where(k => Loose(k) && (k.m.p - My.m.p).magnitude < 2.1f && Vector2.Dot((k.m.p - My.m.p).normalized, d) > .80f).OrderBy(k => (k.m.p - My.m.p).magnitude).FirstOrDefault(); if (near != null) d = (d + (near.m.p + near.m.v * .10f - My.m.p).normalized * .9f).normalized; Lunge(My, d); } else Mock(My); }
    }
    void Breath(Kid k, bool dash, float dt) { var r = ro[k.id]; r.wind = Mathf.Clamp01(r.wind + dt * (dash ? -.21f : k.m.Speed > 1 ? .085f : .30f)); }
    void Vaulted(Kid k) { Tally[4]++; if (k == My) Tally[6]++; var r = ro[k.id]; r.wind = Mathf.Max(0, r.wind - (k.pass.clean ? .04f : .12f)); if (k == My && k.pass.clean && Loose(k) && Cops.Any(c => (c.m.p - k.m.p).magnitude < 2.2f)) { cam.Punch(.4f); hud.Big(k.pass.low ? "훌쩍!" : "쏙!", .5f, Gold); } }

    // ── 덮치기 ── 한 번 뛰면 못 꺾음. 빗나가면 크게 비틀거려서 그 틈에 샘
    void Lunge(Kid c, Vector2 d) { var r = ro[c.id]; if (r.cool > 0 || r.trip > 0 || r.leap >= 0 || c.Busy || r.by != null || holding == c || phase != "경찰" && phase != "도둑") return; r.leap = 0; r.dir = d.normalized; r.near = 9; r.cool = c == My ? 1.35f : Mathf.Lerp(2.6f, 1.5f, hard); Tally[0]++; Snd("hwak", .55f * Near(c), .85f); Shout(c, "이얍!", "잡았…!", "거기!"); if (c == My) { cam.Punch(.5f); Rumble(.3f, .08f); }
        foreach (var t in Thieves) { if (t == My || !Loose(t) || (t.m.p - c.m.p).magnitude > 1.9f) continue; var q = ro[t.id]; if (q.react >= 0 || t.Busy) continue; q.react = Mathf.Lerp(.24f, .04f, t.skill) + R(0, .07f); q.plan = Random.value > Mathf.Lerp(.35f, .85f, t.skill) ? 0 : Random.value < .3f ? 2 : 1; q.way = r.dir; } }
    void Duck(Kid t) { var r = ro[t.id]; if (r.duckCool > 0 || t.Busy || r.by != null) return; r.duck = 0; r.duckCool = 1.0f; Snd("sabak", .3f * Near(t), 1.2f); }
    static readonly Acting.Pose Mero = new Acting.Pose().Hip(0, -.06f, -.05f, 16).Back(10, 0, 0, 8, 0, 0).Head(-14).Hand(.19f, .99f, .05f, -.19f, .99f, .05f).Elbow(2.4f, 2.4f, .1f, .1f).Foot(.05f, 0, 0, -.05f, 0, 0).Tip(0, 0, 16, -16);
    void Mock(Kid t) { var r = ro[t.id]; if (r.mock > .6f || t.Busy || r.by != null || !Loose(t)) return; r.mock = 3; r.mockAt = .62f; t.a.Go(Mero, 6, .5f); t.a.Face(2); StartCoroutine(Hop(t.a, 2)); Tell(t, "메롱!", "나 잡아 봐라!", "느림보!", "여기다, 여기!"); var c = Cops.Where(q => (q.m.p - t.m.p).magnitude < 9 && ro[q.id].by == null).OrderBy(q => (q.m.p - t.m.p).magnitude).FirstOrDefault(); if (c != null && c != My) { ro[c.id].prey = t; ro[c.id].seen = 0; ro[c.id].last = t.m.p; ro[c.id].tick = 1.2f; c.a.Face(5); } }
    void Moves(Kid k, float dt, bool calm)
    {
        var r = ro[k.id]; if (r.duck >= 0) { r.duck += dt; if (r.duck > DuckT) r.duck = -1; } if (calm) { r.leap = -1; return; }
        if (r.react >= 0) { r.react -= dt; if (r.react < 0 && r.by == null) { if (r.plan == 2) Duck(k); else if (r.plan == 1) { var s = new Vector2(-r.way.y, r.way.x); if (Vector2.Dot(s, k.m.v) < 0) s = -s; if (Random.value < .3f) s = -s; if (Inside(k.m.p + s * .7f, .2f)) s = -s; r.veer = .26f; r.veerTo = (s + r.way * .25f).normalized; Snd("sabak", .5f * Near(k)); puffs.Dust(k.m.p, .4f, 5); } } }
        if (r.wPass && k != My) { r.wPass = false; if (Leap_(k, r.wDir)) Vaulted(k); } if (r.wLeap && k != My) { r.wLeap = false; Lunge(k, r.wDir); } if (r.wMock && k != My) { r.wMock = false; Mock(k); }
    }
    void Leaps(float dt)
    {
        foreach (var c in Cops)
        {
            var r = ro[c.id]; if (r.leap < 0) continue; r.leap += dt; var tip = c.m.p + r.dir * .30f; c.a.reach = W(F3(c.m.p + r.dir * ArmLen + Side_(r.dir) * .10f) + Vector3.up * .78f); c.a.reach2 = W(F3(c.m.p + r.dir * ArmLen - Side_(r.dir) * .10f) + Vector3.up * .74f); if (!(c == My && !third)) c.a.reachW = c.a.reachW2 = 1; Kid got = null;
            foreach (var t in Thieves) { if (!Loose(t) || ro[t.id].by != null || ro[t.id].free > 0) continue; float d = (t.m.p - tip).magnitude; r.near = Mathf.Min(r.near, d); if (d > (c == My ? .52f : Mathf.Lerp(.30f, .40f, Ours(c) ? .4f : hard)) || t.Busy && t.pass.t > .12f) continue; float dk = ro[t.id].duck; if (dk >= 0 && dk < .34f) continue; got = t; break; }
            if (got != null) { r.leap = -1; r.trip = 0; Seize(c, got); continue; } if (r.leap < LeapT) continue;
            r.leap = -1; r.trip = TripT; c.a.reachW = c.a.reachW2 = 0; Snd("chik", .5f * Near(c)); puffs.Dust(c.m.p + r.dir * .3f, .9f, 12); c.a.Face(3); StartCoroutine(Later(.8f, () => { if (ro[c.id].by == null) c.a.Face(0); })); Kid slipd = Thieves.Where(Loose).OrderBy(t => (t.m.p - c.m.p).magnitude).FirstOrDefault(); if (slipd == null || r.near > .95f) { if (c == My) hud.Big("헛손질!", .6f, Pale); continue; }
            Tally[3]++; ro[slipd.id].wind = Mathf.Min(1, ro[slipd.id].wind + .28f); if (slipd == My) { dodged++; hud.Big("아슬아슬!", .7f, Gold); Snd("ting", .4f, 1.4f); cam.Punch(.7f); Rumble(.5f, .1f); StartCoroutine(Slow_(.32f, .20f)); } else { slipd.a.Face(2); if (c == My) { hud.Big("놓쳤다!", .7f, Pale); cam.Shake(.2f); } }
        }
    }
    static Vector2 Side_(Vector2 d) => new Vector2(d.y, -d.x); IEnumerator Later(float s, System.Action a) { yield return new WaitForSeconds(s); a(); } IEnumerator Slow_(float k, float sec) { pace = k; yield return new WaitForSecondsRealtime(sec); for (float t = 0; t < .18f; t += Time.unscaledDeltaTime) { pace = Mathf.Lerp(k, 1, t / .18f); yield return null; } pace = 1; }

    // ── 붙잡기 ── 덮쳐서 옷을 잡음. 바로 뿌리치면 놓침. 한 번 뿌리칠 때마다 더 어려워짐
    void Drop() { foreach (var r in ro) { r.by = null; r.hold = 0; r.leap = -1; } holding = null; }
    void Seize(Kid c, Kid t)
    {
        var q = ro[t.id]; q.by = c; q.hold = 0; q.spare = R(0, 1); q.duck = -1; q.veer = 0; pulls = 0; yank = 0; Snd("sarak", .8f * Mathf.Max(Near(c), Near(t)), .75f); Snd("teok", .5f * Mathf.Max(Near(c), Near(t)), 1.2f); t.a.Face(3); if (q.mockAt > 0) { q.mockAt = 0; t.a.Off(); } t.m.v = Vector2.Lerp(t.m.v, c.m.v, .5f); puffs.Dust(t.m.p, .7f, 9);
        if (t == My) { cam.Shake(.45f); Rumble(.8f, .2f); hud.Big("잡혔다! 뿌리쳐!", .8f, Pale); talk.Hint("마우스", "좌우로 확확 뿌리치기"); StartCoroutine(Slow_(.4f, .12f)); } if (c == My) { holding = t; Rumble(.7f, .12f); cam.Punch(.9f); cam.Shake(.3f); StartCoroutine(Slow_(.3f, .14f)); talk.Hint("왼쪽 단추 꾹", "놓치지 않기"); }
    }
    void Holds(float dt)
    {
        foreach (var c in kid)
        {
            var rc = ro[c.id]; if (!rc.cop) continue; Kid t = Thieves.FirstOrDefault(k => ro[k.id].by == c); if (t == null) continue; var r = ro[t.id]; var d = t.m.p - c.m.p; float gap = d.magnitude; r.hold += dt; if (gap > .50f) { var pull = d.normalized * (gap - .50f) * 13 * dt; t.m.v -= pull; c.m.v += pull; } if (gap > .8f) t.m.p = c.m.p + d.normalized * .8f; if (!(c == My && !third)) { c.a.reach = W(F3(t.m.p - d.normalized * .10f) + Vector3.up * .74f); c.a.reachW = 1; c.a.reach2 = W(F3(t.m.p - d.normalized * .10f + Side_(d.normalized) * .12f) + Vector3.up * .66f); c.a.reachW2 = 1; }
            bool slip; if (t == My) { float sx = stroke.x; if (Mathf.Abs(sx) / Mathf.Max(dt, .004f) > .8f && Mathf.Sign(sx) != Mathf.Sign(yank == 0 ? -sx : yank)) { yank = sx; pulls++; cam.Shake(.16f); Snd("hwak", .4f, 1.3f); t.m.v += Right_ * Mathf.Sign(sx) * 1.6f; } slip = pulls >= 3 + r.slips * 2 && r.wind > .05f; }
            else { slip = r.hold > .26f && r.spare < Mathf.Lerp(.10f, .50f, t.skill) * (r.slips > 0 ? .4f : 1) * (c == My ? 1 : .8f); t.m.v += Side_(d.normalized) * Mathf.Sin(Time.time * 26 + t.id) * 9 * dt; } if (c == My && r.hold > .12f && !Pad.Hit) slip = true;
            if (slip) { r.by = null; r.free = 1.0f; r.slips++; rc.cool = .9f; rc.trip = .55f; Tally[2]++; if (holding == t) holding = null; c.a.reachW = c.a.reachW2 = 0; c.m.v *= .2f; t.m.v += d.normalized * 2.2f; Snd("chik", .5f * Mathf.Max(Near(c), Near(t))); puffs.Dust(t.m.p, .7f, 8); if (t == My) { r.wind = Mathf.Max(.15f, r.wind - .15f); hud.Big("뿌리쳤다!", .8f, Gold); cam.Punch(.5f); Hints(); } else { t.a.Face(2); if (c == My) { hud.Big("놓쳤다!", .7f, Pale); Hints(); } } continue; }
            if (r.hold < HoldSec) continue; r.by = null; r.jailed = true; r.times++; r.done = r.times >= (t == My ? 3 : 2); r.order = r.done ? Thieves.Count(q => ro[q.id].done) - 1 : caught++; if (r.done && t == My) left_ = Mathf.Min(left_, 13); r.crouch = r.save = false; r.leap = -1; rc.cool = .7f; rc.prey = null; if (holding == t) { holding = null; Hints(); } c.a.reachW = c.a.reachW2 = 0; why += $"{c.name}>{t.name} "; Tally[1]++; Snd("chal", .9f * Mathf.Max(Near(c), Near(t)), 1.1f); t.a.Face(4);
            if (t == My) { hud.Big(r.done ? "세 번 잡혀서 끝!" : "잡혔다", 1.2f, Pale); Snd("aww", .5f); if (r.done) talk.Hint(); else talk.Hint("A D", "줄 돌려서 손 내밀기", "왼쪽 단추", "구해 달라고 외치기"); Tell(c, "잡았다! 감옥으로 가.", "넌 이제 못 나와."); } else { if (c == My) { nabbed++; hud.Big($"{t.name} 잡았다!", 1, Gold); Snd("ting", .5f); Rumble(.7f, .15f); } if (r.done) Tell(t, "에이, 난 이제 끝이다.", "나 두 번 잡혔어. 너네가 버텨!"); else Tell(t, "아, 신발 벗겨져서 그래!", "치사해, 둘이서!", "옷 늘어나잖아!"); }
        }
    }

    // ── 감옥 ── 잡힌 순서대로 손잡고 늘어섬. 맨 끝 애 손만 닿아도 차례로 다 풀림. 여럿 잡힐수록 줄이 길어서 구하기 쉬움
    static readonly Acting.Pose Sit_ = new Acting.Pose().Hip(0, -.36f, -.10f, 12).Back(16, 0, 0, 14, 0, 0).Head(6).Hand(.10f, .36f, .24f, -.10f, .36f, .24f).Elbow(1.4f, 1.4f, .1f, .1f).Foot(.04f, 0, .06f, -.04f, 0, .06f).Tip(0, 0, 14, -14);      // 다 잡혀서 쪼그려 앉아 구경
    void Wait_(Kid k, float dt)
    {
        var r = ro[k.id]; if (r.done) { if (k == My) Turn_(); return; } if (k == My) { Turn_(); chain -= Pad.Move.x * 1.7f * dt; if (MouseHit && r.call < 0) { r.call = 1.5f; Tell(My, "나 좀 꺼내 줘!", "여기야, 여기!", "빨리 쳐 줘!"); foreach (var q in Thieves) if (Loose(q)) ro[q.id].save = true; } return; } if (r.call < 0 && Random.value < dt * .25f) { r.call = 3; Shout(k, "살려 줘!", "빨리 와!", "나 여기!"); }
        if (!Me_.jailed && r.order == 0) { Kid h = null; float b = 6; foreach (var q in Thieves) if (Loose(q)) { float d = (q.m.p - cell).magnitude; if (d < b) { b = d; h = q; } } float want = h != null ? Mathf.Atan2(h.m.p.y - cell.y, h.m.p.x - cell.x) : chain; chain += Mathf.Clamp(Mathf.DeltaAngle(chain * Mathf.Rad2Deg, want * Mathf.Rad2Deg) * Mathf.Deg2Rad, -1.1f * dt, 1.1f * dt); }
    }
    void Links(float dt)
    {
        var l = Thieves.Where(k => Caged(k) && k.set).OrderBy(k => ro[k.id].order).ToList(); for (int i = 0; i < l.Count; i++) { var k = l[i]; var d = Dir(chain); Vector2 mid(Vector2 a, Vector2 b) => (a + b) / 2; var next = i + 1 < l.Count ? mid(k.m.p, l[i + 1].m.p) : k.m.p + d * .52f; bool lastOne = i + 1 == l.Count; var back = i > 0 ? mid(k.m.p, l[i - 1].m.p) : k.m.p - d * .2f; bool r0 = Vector2.Dot(Side_(k.m.Fore), d) > 0; var a1 = W(F3(next) + Vector3.up * (lastOne ? .86f + .05f * Mathf.Sin(Time.time * 7) : .58f)); var a2 = W(F3(back) + Vector3.up * .58f); k.a.reach = r0 ? a1 : a2; k.a.reach2 = r0 ? a2 : a1; float w1 = Mathf.MoveTowards(r0 ? k.a.reachW : k.a.reachW2, 1, dt * 4), w2 = i > 0 ? Mathf.MoveTowards(r0 ? k.a.reachW2 : k.a.reachW, 1, dt * 4) : 0; k.a.reachW = r0 ? w1 : w2; k.a.reachW2 = r0 ? w2 : w1; }
    }
    float freeing = -1; void Rescue(float dt)
    {
        var l = Thieves.Where(Caged).OrderByDescending(k => ro[k.id].order).ToList(); if (freeing >= 0) { freeing -= dt; if (freeing <= 0) { if (l.Count == 0) freeing = -1; else { var q = l[0]; var r = ro[q.id]; r.jailed = false; r.free = 1.7f; r.goal = Vector2.zero; r.loop = -1; r.wind = Mathf.Max(r.wind, .8f); r.slips = 0; q.set = false; q.a.reachW = q.a.reachW2 = 0; q.a.Face(2); Snd("chal", .9f * Mathf.Max(.45f, Near(q)), 1.2f + .14f * (4 - l.Count)); puffs.Dust(q.m.p, .5f, 6); if (q == My) { Hints(); cam.Punch(.5f); if (r.times == 2) hud.Big("또 잡히면 끝!", 1.2f, Pale); } freeing = l.Count > 1 ? .13f : -1; if (l.Count == 1) caught = 0; } } return; }
        if (l.Count == 0) { caught = 0; return; } for (int i = 0; i < l.Count; i++) ro[l[i].id].order = l.Count - 1 - i; caught = l.Count; foreach (var k in kid)
        {
            if (!Loose(k) || ro[k.id].by != null) continue; if (!l.Any(q => q.set && (q.m.p - k.m.p).magnitude < (k == My ? .95f : .80f))) continue; freeing = .001f; Tally[5]++; foreach (var q in Thieves) ro[q.id].save = false; ro[k.id].free = Mathf.Max(ro[k.id].free, .7f); why += $"{k.name} 탈옥시킴({l.Count}) "; hud.Big(k == My ? $"{l.Count}명 탈옥!" : "탈옥이다!", 1.1f, Me_.cop ? Pale : Gold); Tell(k, "탈옥이다! 다 튀어!", "풀어 줬다! 도망가!"); if (k == My) { saved += l.Count; slap = 1; cam.Punch(.8f); cam.Shake(.2f); Rumble(.7f, .15f); StartCoroutine(Slow_(.35f, .16f)); } return;
        }
    }

    // ── 경찰 머리 ── 잡을 애를 고르고, 막힌 데서는 한쪽을 골라 돌다가 가끔 거꾸로 돎. 같은 애를 둘이 쫓으면 하나는 앞을 막음
    void Police(Kid k, float dt)
    {
        var r = ro[k.id]; r.tick -= dt; r.seen += dt; float sk = k == My ? My.skill : Ours(k) ? .62f : hard; if (r.wait > 0) { r.wait -= dt; return; } Kid hold = Thieves.FirstOrDefault(q => ro[q.id].by == k); if (hold != null) { k.want = (hold.m.p - k.m.p).normalized * 2.4f; return; }
        if (r.prey != null && !Loose(r.prey)) r.prey = null; if (r.tick <= 0)
        {
            r.tick = R(.15f, .35f); Kid best = null; float b = 99; bool locked = Thieves.Any(Caged); foreach (var t in Thieves) { if (!Loose(t) || !Sees(k, t)) continue; var q = ro[t.id]; float d = (t.m.p - k.m.p).magnitude + (t == r.prey ? -1.2f : 0) + Cops.Count(c => c != k && ro[c.id].prey == t) * 1.8f + (t.id == 6 ? 2.5f : 0) - (t == My ? 1.4f : 0) - (q.mock > 0 ? 4 : 0) + (q.free > .3f ? 2 : 0) - (locked && (t.m.p - cell).magnitude < 4 ? 3 : 0); if (d < b) { b = d; best = t; } }
            if (best != null) { if (r.prey != best && k != My) { if (Random.value < .5f) Shout(k, "저기 있다!", "거기 서!", "잡아!"); else if (Random.value < .5f && Ours(k)) Tell(k, Where(best.m.p) + " 쪽이다!"); } r.prey = best; r.seen = 0; r.last = best.m.p; } else if (r.prey != null && !Sees(k, r.prey) && r.seen > 1.8f) r.prey = null;
        }
        bool any = Thieves.Any(Caged); float run = Mathf.Lerp(2.55f, 3.50f, sk);
        if (r.prey == null) { Breath(k, false, dt); if (r.goal == Vector2.zero || (r.goal - k.m.p).magnitude < .8f || Random.value < dt * .08f) { float a = R(0, 6.28f); r.goal = any && Random.value < .70f ? cell + Dir(a) * R(2.2f, 3.6f) : Sniff(k, sk); } k.want = Steer(k, Route(k.m.p, r.goal), 0) * 2.4f; return; }
        var p = r.prey; if (Sees(k, p)) r.last = p.m.p; var to = r.last + (r.seen < .5f ? p.m.v * Mathf.Min(.5f, (p.m.p - k.m.p).magnitude / 7) * sk : Vector2.zero); float dist = (r.last - k.m.p).magnitude; var mate = Cops.FirstOrDefault(c => c != k && ro[c.id].prey == p && (c.m.p - p.m.p).magnitude < dist); if (mate != null && dist > 1.5f) to += (p.m.p - mate.m.p).normalized * Mathf.Min(2.4f, dist * .55f);
        bool dash = dist < 4.2f && dist > .4f && r.wind > (r.trip > 0 ? 2 : .12f); Breath(k, dash, dt); int w = First(k.m.p, p.m.p, .10f); Vector2 go; if (w >= 0 && dist < 3.8f)
        {
            r.flip -= dt; if (r.flip <= 0) { r.flip = R(.45f, 1.1f) * Mathf.Lerp(1.5f, .8f, sk); var d = p.m.p - k.m.p; var sh = Route(k.m.p, to); int s = d.x * sh.y - d.y * sh.x >= 0 ? 1 : -1; r.side = Random.value < .15f + .30f * sk ? -s : s; } go = Route(k.m.p, to, r.side); if (Random.value < dt * Mathf.Lerp(.25f, 1.7f, sk) && CanPass(k.m.p, (p.m.p - k.m.p).normalized, out _)) { r.wPass = true; r.wDir = (p.m.p - k.m.p).normalized; }
        }
        else go = Route(k.m.p, to); k.want = (dist < 1.3f ? go : Steer(k, go * 1.5f, 0)) * (run + (dash ? .85f : 0));
        if (w < 0 && dist < Mathf.Lerp(1.05f, 1.35f, sk) && r.cool <= 0 && r.trip <= 0 && ro[p.id].free <= 0 && Vector2.Dot((p.m.p - k.m.p).normalized, k.m.Fore) > .8f && Random.value < dt * Mathf.Lerp(1.6f, 6, sk)) { r.wLeap = true; r.wDir = (p.m.p + p.m.v * Mathf.Lerp(.02f, .16f, sk) - k.m.p).normalized + Side(R(0, 6.28f)) * R(0, Mathf.Lerp(.35f, .06f, sk)); }
    }
    // 못 찾으면 도둑 있을 만한 데로 감. 못하는 경찰일수록 엉뚱한 데를 뒤짐
    Vector2 Sniff(Kid k, float sk) { var l = Thieves.Where(Loose).ToList(); if (l.Count == 0) return cell; float a = R(0, 6.28f), q = R(.5f, 1) * Mathf.Lerp(5.5f, 2.2f, sk); return l[Random.Range(0, l.Count)].m.p + Dir(a) * q; }

    // ── 도둑 머리 ── 막힌 것을 사이에 두고 돌다가, 숨이 차거나 둘이 몰면 다음 데로 튐. 멀면 약 올려서 끌어내고, 감옥이 비면 구하러 감
    int Loop_(Kid k, Kid cop, int not) { int best = -1; float b = 99; for (int i = 0; i < walls.Count; i++) { var w = walls[i]; if (i == not || w.z > 5 || w.w > 5 || Mathf.Max(w.z, w.w) < .6f) continue; var c = new Vector2(w.x, w.y); if (Inside(c + new Vector2(0, w.w + .45f), .15f) || Inside(c - new Vector2(0, w.w + .45f), .15f)) continue; float mine = (c - k.m.p).magnitude, his = (c - cop.m.p).magnitude, s = mine - his * .45f + (Vector2.Dot((c - k.m.p).normalized, (cop.m.p - k.m.p).normalized) > .5f && mine > (cop.m.p - k.m.p).magnitude ? 5 : 0) + Cops.Count(q => q != cop && (q.m.p - c).magnitude < 3) * 2.5f + ((c - cell).magnitude < 2.6f ? 1.5f : 0) + R(0, 1.2f); if (s < b) { b = s; best = i; } } return best; }
    void Thief(Kid k, float dt)
    {
        var r = ro[k.id]; r.tick -= dt; float near = 99, second = 99; Kid cop = null; foreach (var c in Cops) { if (ro[c.id].trip > .3f && (c.m.p - k.m.p).magnitude > 1.2f) continue; float d = (c.m.p - k.m.p).magnitude; if (d < near) { second = near; near = d; cop = c; } else if (d < second) second = d; } bool count = phase == "세기", chased = cop != null && !count && near < 4.8f && (ro[cop.id].prey == k || cop == My || near < 2.6f), jailed = Thieves.Any(Caged); if (r.wait > 0) r.wait -= dt; r.crouch = false; float run = Mathf.Lerp(2.85f, 3.30f, k.skill) * (k.id == 6 ? .94f : 1);
        if (r.tick <= 0)
        {
            r.tick = R(.5f, 1.2f); float watch = Cops.Min(c => (c.m.p - cell).magnitude); if (jailed && !chased && (watch > 3.2f || Random.value < .15f + .25f * k.skill) && Random.value < (Ours(k) ? .35f : .02f) + k.skill * .5f) r.save = true; if (!jailed || chased && near < 1.7f && (k.m.p - cell).magnitude > 2) r.save = false; if (!chased && !r.save && (r.goal == Vector2.zero || Random.value < .12f)) r.goal = Nook(k);
            if (!count && r.wind > .55f && near > 3.4f && near < 8 && r.mock < -4 && Random.value < (jailed ? .30f : .10f) + .1f * k.skill) r.wMock = true; if (jailed && Me_.jailed && k == kid[2] && Random.value < .3f) Tell(k, "기다려, 지금 간다!", "경찰 " + Where(cop != null ? cop.m.p : cell) + " 쪽에 있다!");
        }
        if (chased && !(r.save && (cell - k.m.p).magnitude < near + .6f))
        {
            bool dash = near < 2.7f && r.wind > .08f && k.m.Speed > .5f; r.goal = Vector2.zero; r.loopT -= dt; if (r.loop < 0 || r.loopT <= 0 || second < 2.3f && r.loopT < 3) { r.loop = Loop_(k, cop, r.loop); r.loopT = R(3.5f, 7); } var away = (k.m.p - cop.m.p).normalized; Vector2 go = away; bool hold = false;
            if (r.loop >= 0)
            {
                var w = walls[r.loop]; var c = new Vector2(w.x, w.y); var l = (c - cop.m.p - cop.m.v * Mathf.Lerp(.05f, .25f, k.skill)).normalized; float s = Mathf.Min((w.z + .45f) / Mathf.Max(.01f, Mathf.Abs(l.x)), (w.w + .45f) / Mathf.Max(.01f, Mathf.Abs(l.y))); var g = c + l * s; bool between = First(cop.m.p, k.m.p, .05f) == r.loop; go = Route(k.m.p, g); hold = between && near > 1.35f && (g - k.m.p).magnitude < .30f;
                if (!between && near < 1.5f && Vector2.Dot(go, -away) > .25f) go = (away + go * .4f).normalized; if (near < 2.3f && (!between || Random.value < .1f) && Random.value < dt * Mathf.Lerp(2, 9, k.skill) && r.wind > .1f) { var tc = (c - k.m.p).normalized; if (CanPass(k.m.p, tc, out var ps) && ps.wall == r.loop && Vector2.Dot(ps.to - cop.m.p, tc) > .4f) { r.wPass = true; r.wDir = tc; } }
            }
            if (hold) { dash = false; k.want = Vector2.zero; Aim(k.m, cop.m.p - k.m.p, dt, 10); if (Random.value < dt * .25f && near > 2) Tell(k, "어디로 올래?", "못 잡겠지?"); } else k.want = Steer(k, go * 1.5f, near < 1.6f ? .5f : .25f) * (run + (dash ? .85f : 0)); Breath(k, dash, dt);
        }
        else if (r.save) { bool dash = (cell - k.m.p).magnitude < 4 && r.wind > .3f; Breath(k, dash, dt); var tail = Thieves.Where(Caged).OrderBy(q => (q.m.p - k.m.p).magnitude).FirstOrDefault(); k.want = Steer(k, Route(k.m.p, tail != null ? tail.m.p : cell) * 1.4f, .5f) * (run + (dash ? .85f : 0)); }
        else { Breath(k, false, dt); if (r.goal == Vector2.zero) r.goal = Nook(k); var d = r.goal - k.m.p; if (d.magnitude < .35f) { r.crouch = true; if (cop != null) Aim(k.m, cop.m.p - k.m.p, dt, 4); } else k.want = Steer(k, Route(k.m.p, r.goal), count ? 0 : .6f) * run * (count ? 1.15f : .85f); }
    }
    // 경찰 눈에 안 띄는 구석. 놀이기구 뒤
    Vector2 Nook(Kid k) { Vector2 best = k.m.p; float b = -99; for (int i = 0; i < 26; i++) { var w = walls[Random.Range(0, walls.Count)]; var d = Dirs[Random.Range(0, 4)]; if (w.z > 5 || w.w > 5) continue; var p = new Vector2(w.x + d.x * (w.z + .42f), w.y + d.y * (w.w + .42f)); if (walls.Any(q => Mathf.Abs(p.x - q.x) < q.z + .25f && Mathf.Abs(p.y - q.y) < q.w + .25f)) continue; float s = Mathf.Min((p - cell).magnitude, 8) * .4f - (p - k.m.p).magnitude * .12f + Random.value * 1.5f - Thieves.Count(q => q != k && (q.m.p - p).magnitude < 1.6f) * 2; foreach (var c in Cops) if (!See(c.m.p, p, .5f)) s += .8f; if (s > b) { b = s; best = p; } } return best; }


    // ── 내 눈이랑 손 ──
    static readonly Vector3 U = Vector3.up;
    void View_(float dt, bool blind)
    {
        if (blind) return; float w = Me_.wind; if (w < .45f) { pant_ -= dt; if (pant_ <= 0) { pant_ = Mathf.Lerp(.42f, .8f, w / .45f); Snd("hwak", Mathf.Lerp(.30f, .08f, w / .45f), .55f); } } float near = 9; if (!Me_.cop && Loose(My)) foreach (var c in Cops) near = Mathf.Min(near, (c.m.p - My.m.p).magnitude); wide = near < 4 && phase == "도둑" ? 1.35f : Me_.jailed ? 1.5f : 1; MyEye(68 + (w < .3f ? Mathf.Sin(Time.time * 9) * 1.2f : 0)); heart -= dt; if (near < 5 && heart <= 0) { heart = Mathf.Lerp(.42f, .95f, near / 5); Snd("simjang", Mathf.Lerp(.75f, .25f, near / 5)); }
        slap = Mathf.MoveTowards(slap, 0, dt * 3); if (third) { if (slap > .3f) son.Palm(W(EyeAt + F3(Front) * .42f - U * .1f), U, U, Son.Flat); return; } var e = EyeAt; var f = F3(Ahead); var r = F3(Right_);
        if (Me_.by != null) { sidePull = Mathf.Lerp(sidePull, Mathf.Clamp(yank * 30, -1, 1), 1 - Mathf.Exp(-16 * dt)); for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; (i == 0 ? son : left).Palm(W(e + f * .36f + r * (s * .20f + sidePull * .14f) - U * (.20f - .05f * s * sidePull)), stage.TransformDirection((f * .7f + U * .6f + r * sidePull * .6f).normalized), stage.TransformDirection((r * s + U * .3f).normalized), Son.Fist); } return; }
        if (Me_.leap >= 0 || holding != null || slap > 0 || Me_.jailed) { left.Hide(); var at = e + f * .52f + r * .07f - U * .16f; if (holding != null) at = e + Vector3.ClampMagnitude((new Vector3(holding.m.p.x, .80f, holding.m.p.y) - e) * .8f, .6f); son.Palm(W(at), stage.TransformDirection((f + U * .3f).normalized), stage.TransformDirection((U + r * .3f).normalized), holding != null ? Son.Fist : Son.Flat); return; } Hands(dt, false);
    }
    protected override void Wipe() { foreach (var k in kid) Still(k); if (ro[0] != null) Drop(); pace = 1; freeing = -1; base.Wipe(); }

    // ── 시험 손 ── 다른 애들이랑 같은 머리로 정하고, 자판이랑 마우스로 누름
    bool spaceWas; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kR = kQ = false; if (phase != "도둑" && phase != "경찰" && phase != "세기" || Me_ == null || phase == "세기" && Me_.cop) return; Vector2 Look(Vector2 d) { float a = Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad; return new Vector2(Mathf.Clamp(a / (2.6f * .0004f) * .2f, -90, 90), -lookP * 60); }
        if (Me_.by != null) { bt += Time.deltaTime; mv = new Vector2(Mathf.Sin(bt * Mathf.Lerp(8, 26, skill)) * 90, 0); return; } if (Me_.jailed) { press = Mathf.Repeat(t, 2) < .05f; return; } if (holding != null) { press = true; return; }
        float w = Me_.wind; bool cr = Me_.crouch; float sk = My.skill; My.skill = skill; Me_.wPass = Me_.wLeap = Me_.wMock = false; if (Me_.cop) Police(My, Time.deltaTime); else Thief(My, Time.deltaTime); My.skill = sk; Me_.wind = w; Me_.crouch = cr; var want = My.want; My.want = Vector2.zero;
        if (!Me_.cop) foreach (var c in Cops) { var q = ro[c.id]; if (q.leap >= 0 && q.leap < dtWas && (c.m.p - My.m.p).magnitude < 1.9f && Me_.react < 0) { Me_.react = Mathf.Lerp(.30f, .08f, skill); Me_.plan = Random.value > Mathf.Lerp(.25f, .85f, skill) ? 0 : 3; } } dtWas = Time.deltaTime * 1.5f; if (Me_.plan == 3 && Me_.react >= 0 && Me_.react < Time.deltaTime * 1.5f) { kR = true; Me_.plan = 0; }
        if (want.magnitude > .3f) { mv = Look(want); Press(want.normalized); kSpace = want.magnitude > 3.75f; } if (Me_.wPass) { mv = Look(Me_.wDir); Press(Me_.wDir); kSpace = !spaceWas; if (spaceWas) Me_.wAt = .06f; } else if (Me_.wAt > 0) { Me_.wAt -= Time.deltaTime; kSpace = !spaceWas || Me_.wAt < .03f; } if (Me_.wLeap) press = true; if (Me_.wMock) press = true; spaceWas = kSpace;
    }
    float dtWas;
}
