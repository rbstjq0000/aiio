using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 경찰과 도둑. 놀이터를 다 씀. 정글짐 앞이 감옥이고, 잡힌 애는 안 잡힌 도둑이 손을 대 주면 풀려남
// 도둑일 때: 뛰고, 미끄럼틀이나 의자 뒤에 웅크리고, 옷을 잡히면 마우스를 옆으로 확 뿌리침
// 경찰일 때: 뛰어가서 왼쪽 단추를 누른 채 옷을 붙잡고 버팀. 감옥을 비우면 털림
public class Gyeong : Tte
{
    public static float hard = .25f; public Transform jail; const float Limit = 70, Cell = .95f, HoldSec = .65f;
    protected override string[] Hello => new[] { "경찰과 도둑 할 사람! 감옥은 정글짐 앞!", "경도 하자, 경도!" }; protected override string[] Again => new[] { "또 해? 이번엔 다 잡는다.", "탈옥은 한 번에 다 풀리는 거다." }; protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => 2; protected override float Big => .88f;
    protected override Vector3 Stand_(int w) => new Vector3(0, 0, w == 0 ? .4f : -.4f); protected override float Turn(int w) => 90; public override Vector3 Mark => Here ? base.Mark : W(new Vector3(0, .9f, 0)); public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x, p.z - .4f).magnitude - .9f); }

    class Role { public bool cop, jailed, going, crouch; public int slips; public float hold, free, wait, wind = 1, seen = 9, tick, spare = 1, call; public Kid by, prey; public Vector2 last, dir, goal; public int slot; public bool guard, save; }
    readonly Role[] ro = new Role[7]; Vector2 cell; float left_, grabUp, yank, pant_, sidePull; int pulls; Kid holding; string why = ""; static float R(float a, float b) => Random.Range(a, b); Role Me_ => ro[0];
    IEnumerable<Kid> Cops => kid.Where(k => ro[k.id].cop); IEnumerable<Kid> Thieves => kid.Where(k => !ro[k.id].cop); bool Loose(Kid k) => !ro[k.id].cop && !ro[k.id].jailed && !ro[k.id].going; static bool Ours(Kid k) => k.id == 0 || k.id == 2 || k.id == 3;

    protected override IEnumerator Rounds()
    {
        var j = L(jail.position); cell = new Vector2(j.x, j.z); if (marks_.Count == 0) Scratch(Enumerable.Range(0, 41).Select(i => cell + new Vector2(Mathf.Cos(i / 40f * 6.2832f), Mathf.Sin(i / 40f * 6.2832f)) * Cell).ToArray());
        for (int i = 0; i < 7; i++) ro[i] = new Role(); score[0] = score[1] = 0; Count(); lookY = lookP = 0; cam.Cut(); Eye(true); bool cop = false; int n = 0; while (score[0] < 2 && score[1] < 2) { n++; yield return Bout(cop, n); cop = !cop; }
        cam.roll = 0; bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); foreach (var k in kid) { k.set = false; k.f.crouch = 0; if (k.m.down) Up(k); } yield return End(win, $"{score[0]} 대 {score[1]}", win ? new[] { "너 왜 이렇게 빨라?", "아, 숨차. 내가 졌다." } : new[] { "뛰어 봤자 벼룩이지.", "너 잡느라 신발 벗겨졌어." });
    }
    IEnumerator End(bool win, string big, string[] says)
    {
        phase = "끝남"; Eye(false); son.Hide(); left.Hide(); var c = cell + new Vector2(2.4f, 0); for (int i = 0; i < 7; i++) { kid[i].f.speed = 0; kid[i].m.Stand(c + new Vector2(Ours(kid[i]) ? .15f : -.55f, new[] { 0, -.55f, -.72f, .72f, .55f, 1.25f, -1.25f }[i]), 0); Pose(kid[i], .1f); }
        cam.roll = 0; cam.To(new Vector3(c.x + 3.3f, 1.2f, .3f + c.y), new Vector3(c.x, .74f, c.y), 42, 0, .4f); hud.Big(big + (win ? ", 이겼다!" : ", 졌다"), 2.2f, win ? Gold : Pale); Snd(win ? "win" : "lose", .8f); foreach (var k in kid) { bool up = Ours(k) == win; k.a.Go(up ? Acting.Cheer : Acting.Sulk, 3, .5f); k.a.Face(up ? 2 : 4); if (up) StartCoroutine(Hop(k.a, 3)); } yield return new WaitForSeconds(1.4f); Say(1, says); yield return new WaitForSeconds(1.7f);
    }
    static readonly string[] Num = { "하나", "둘", "셋", "넷", "다섯", "여섯", "일곱", "여덟", "아홉", "열!" };

    IEnumerator Bout(bool cop, int n)
    {
        phase = "모임"; talk.Hint(); holding = null; hud.Tag($"{n}번째 판", (cop ? "우리 경찰" : "우리 도둑") + ", 현우 은지랑"); foreach (var k in kid) { if (k.m.down) Up(k); k.a.Off(); k.a.Face(0); k.set = false; k.f.crouch = 0; ro[k.id] = new Role { cop = k.id == 6 ? cop : Ours(k) == cop, wait = R(0, .5f), slot = k.id }; if (k.id == 6) ro[6].cop = false; } var gd = Cops.OrderBy(k => k.id == 0 ? 9 : k.f.dash).Last(k => k != My); ro[gd.id].guard = true;
        aim = 0; int a = 0, b = 0; var at = kid.Select(k => ro[k.id].cop ? cell + new Vector2(-.1f, (a++ - 1) * .5f) : cell + new Vector2(1.9f, (b++ - 1.5f) * .6f)).ToArray(); yield return Gather(k => at[k.id], k => ro[k.id].cop ? 180 : 0, 3.6f, 6);
        phase = "세기"; Tell(cop ? Deok : My, cop ? "우리 도둑이다! 튀어!" : "도둑이다, 튀자!"); hud.Big(cop ? "열 셀 때까지 기다려" : "열 셀 동안 숨어!", 1.2f, Gold); if (!cop) Hints(); foreach (var k in Cops) if (k != My) { k.a.Go(Hide_, 4, .7f); k.a.Face(1); }
        for (int i = 0; i < 10; i++) { var who = cop ? My : Cops.First(k => k != My); Voice.Say(who.mouth, Num[i], who.high, .32f * Mathf.Max(.4f, Near(who))); for (float t = 0; t < .48f; t += Time.deltaTime) { Tick_(true); if (cop) Cover(); yield return null; } }
        close = 1; foreach (var k in Cops) { k.a.Off(); k.a.Face(0); } phase = cop ? "경찰" : "도둑"; left_ = Limit; Hints(); hud.Big(cop ? "잡아라!" : "경찰 온다!", 1, Gold); Tell(cop ? kid[2] : Deok, "다 셌다! 잡으러 간다!"); if (cop) lookY += Mathf.PI; int won = -1;
        while (won < 0) { left_ -= Time.deltaTime; Tick_(false); int free = Thieves.Count(Loose), all = Thieves.Count(); hud.Tag($"{Mathf.CeilToInt(Mathf.Max(0, left_))}초", $"도둑 {free}명 남음, {all - free}명 잡힘"); if (free == 0) won = cop ? 0 : 1; else if (left_ <= 0) won = (free * 2 >= all) == cop ? 1 : 0; yield return null; }
        score[won]++; Count(); int f2 = Thieves.Count(Loose); last = $"{n}판 {(cop ? "경찰" : "도둑")} {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} 남은 시간 {left_:0} 남은 도둑 {f2} {why}"; why = ""; Drop(); hud.Big(f2 == 0 ? "다 잡았다!" : won == 0 ? cop ? "거의 다 잡았다!" : "끝까지 버텼다!" : "시간 끝!", 1.5f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f); talk.Hint(); phase = "쉼"; foreach (var k in kid) if (k != My) k.a.Face(Ours(k) == (won == 0) ? 2 : 4); for (float t = 0; t < 1.6f; t += Time.deltaTime) { Tick_(true, true); yield return null; } foreach (var k in kid) k.set = false;
    }
    void Hints() { if (Me_.cop) talk.Hint("W", "뛰기", "Space", "전력 질주", "왼쪽 단추 꾹", "붙잡기"); else talk.Hint("W", "뛰기", "Space", "전력 질주", "R 꾹", "웅크려 숨기"); }
    float aim; protected override void After_(float dt) { float to = My.m.Speed > .6f ? Mathf.Atan2(-My.m.v.y, My.m.v.x) : Me_.cop ? Mathf.PI : 0; lookY += Mathf.Clamp(Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad, -5 * dt, 5 * dt); lookP = Mathf.MoveTowards(lookP, 0, dt); MyEye(); Hands(dt, false); }
    void Cover() { if (third) { lookY = Mathf.PI; close = .6f; My.m.yaw = Mathf.PI; if (My.a.want < 1) { My.a.Go(Hide_, 4, .7f); My.a.Face(1); } MyEye(); return; } lookY = Mathf.PI; lookP = -.10f; MyEye(); var e = EyeAt; var f = F3(Ahead); var r = F3(Right_); for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; (i == 0 ? son : left).Palm(W(e + f * .21f + r * s * .085f - Vector3.up * (.045f + .008f * Mathf.Sin(Time.time * 2))), stage.TransformDirection((Vector3.up - r * s * .42f).normalized), stage.TransformDirection(-f), Son.Cup); } }

    // ── 길 찾기 ── 열여섯 쪽을 다 재 보고 제일 나은 쪽으로. 벽이랑 무서운 애를 피함
    Vector2 Steer(Kid k, Vector2 want, float fear)
    {
        var r = ro[k.id]; var p = k.m.p; Vector2 best = Vector2.zero; float bs = -99; for (int i = 0; i < 16; i++) { float a = i / 16f * 6.2832f; var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); float s = Vector2.Dot(d, want) + Vector2.Dot(d, r.dir) * .30f; for (int w = 0; w < walls.Count; w++) { var q = walls[w]; bool In(Vector2 x, float g) => Mathf.Abs(x.x - q.x) < q.z + g && Mathf.Abs(x.y - q.y) < q.w + g; if (In(p + d * .45f, .24f)) s -= 3; else if (In(p + d * 1.1f, .28f)) s -= 1.3f; else if (fear > 0 && In(p + d * 2.2f, .3f)) s -= .5f; } if (fear > 0) foreach (var c in kid) if (ro[c.id].cop != r.cop && !ro[c.id].jailed) { var to = p + d * 1.2f - (c.m.p + c.m.v * .3f); s -= fear / Mathf.Max(.25f, to.sqrMagnitude); } if (s > bs) { bs = s; best = d; } } r.dir = best; return best;
    }
    static readonly Vector2[] Dirs = { new Vector2(1, 0), new Vector2(-1, 0), new Vector2(0, 1), new Vector2(0, -1) };
    bool Sees(Kid c, Kid t) { var d = t.m.p - c.m.p; float q = d.magnitude; if (q < 1.3f) return true; if (q < 3.2f && t.m.Speed > 2.2f) return true; return q < 11 && Vector2.Dot(d / q, c.m.Fore) > .25f && See(c.m.p, t.m.p, ro[t.id].crouch ? .5f : .9f); }

    void Tick_(bool calm, bool rest = false)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); foreach (var k in kid)
        {
            var m = k.m; var r = ro[k.id]; k.want = Vector2.zero; r.free -= dt; r.call -= dt; float top = 0; if (rest) { }
            else if (r.going) { k.want = Go(m, cell + new Vector2(-.25f + r.slot % 2 * .35f, (r.slot - 3) * .22f), 2.3f, .3f); if (k.want.sqrMagnitude < .01f || (m.p - cell).magnitude < .35f) { r.going = false; r.jailed = true; k.set = true; } if (k == My) { Turn_(); } }
            else if (r.jailed) { if (k == My) { Turn_(); if (Click && r.call < 0) { r.call = 1.5f; Tell(My, "나 좀 꺼내 줘!", "여기야, 여기!", "빨리 쳐 줘!"); foreach (var q in Thieves) if (Loose(q)) ro[q.id].save = true; } } else if (r.call < 0 && Random.value < dt * .25f) { r.call = 3; Shout(k, "살려 줘!", "빨리 와!", "나 여기!"); } }
            else if (calm && r.cop) { if (k == My) { } }
            else if (k == My) { Turn_(holding != null || r.by != null ? .25f : 1); bool dash = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.spaceKey.isPressed && r.wind > .02f && Pad.Move.sqrMagnitude > .1f; r.crouch = !r.cop && Pad.Sneak; top = r.crouch ? 1.2f : dash ? 3.95f : 3.05f; r.wind = Mathf.Clamp01(r.wind + dt * (dash ? -.26f : m.Speed > 1 ? .10f : .28f)); k.want = Keys(top); }
            else if (r.cop) Police(k, dt); else Thief(k, dt);
            if (r.by != null || holding == k) k.want *= .38f; m.Step(dt, k.set ? Vector2.zero : k.want, Vector2.zero); m.lean *= Mathf.Exp(-5 * dt); if (m.down) Up(k); Block(m); if (k == My) Face_(dt); else if (calm && r.cop) Aim(m, new Vector2(-1, 0), dt); else if (r.jailed) Aim(m, new Vector2(1, 0), dt, 5); else Aim(m, k.want, dt, 10);
            if (r.jailed) m.p = Vector2.Lerp(m.p, cell + new Vector2(-.25f + r.slot % 2 * .35f, (r.slot - 3) * .22f), 1 - Mathf.Exp(-5 * dt)); k.f.crouch = Mathf.MoveTowards(k.f.crouch, r.crouch ? .30f : 0, dt * 1.6f); Pose(k, dt); if (r.jailed && k != My) { k.a.reach = k.a.Head.position + stage.TransformDirection(new Vector3(.5f, -.25f, .05f)); k.a.reachW = Mathf.MoveTowards(k.a.reachW, 1, dt * 3); }
        }
        Bump(); if (!calm) { Holds(dt); Rescue(); } View_(dt, calm && Me_.cop);
    }

    // ── 붙잡기 ── 옷을 잡고 버텨야 잡힌 것. 뿌리치면 놓침
    void Drop() { foreach (var r in ro) { r.by = null; r.hold = 0; } holding = null; }
    void Holds(float dt)
    {
        foreach (var c in kid)
        {
            var rc = ro[c.id]; if (!rc.cop) continue; Kid t = Thieves.FirstOrDefault(k => ro[k.id].by == c); float reach = c == My ? .86f : .56f; if (t == null)
            {
                if (rc.free > 0 || c == My && !Pad.Hit) continue; t = Thieves.Where(k => Loose(k) && ro[k.id].by == null && ro[k.id].free <= 0 && (k.m.p - c.m.p).magnitude < reach && Vector2.Dot((k.m.p - c.m.p).normalized, c == My ? Front : c.m.Fore) > .3f).OrderBy(k => (k.m.p - c.m.p).magnitude).FirstOrDefault(); if (t == null) continue;
                var q = ro[t.id]; q.by = c; q.hold = 0; q.spare = R(0, 1); pulls = 0; yank = 0; Snd("sarak", .6f * Mathf.Max(Near(c), Near(t)), .8f); t.a.Face(3); if (t == My) { cam.Shake(.35f); Rumble(.6f, .2f); hud.Big("잡혔다! 뿌리쳐!", .8f, Pale); talk.Hint("마우스", "옆으로 확확 뿌리치기"); } if (c == My) { holding = t; Rumble(.4f, .1f); cam.Punch(.4f); }
            }
            var r = ro[t.id]; var d = t.m.p - c.m.p; float gap = d.magnitude; r.hold += dt; if (gap > .55f) { var pull = d.normalized * (gap - .55f) * 9 * dt; t.m.v -= pull; c.m.v += pull; } if (c != My) { c.a.reach = W(F3(t.m.p - d.normalized * .12f) + Vector3.up * .72f); c.a.reachW = 1; }
            bool slip; if (t == My) { float sx = stroke.x; if (Mathf.Abs(sx) / Mathf.Max(dt, .004f) > .8f && Mathf.Sign(sx) != Mathf.Sign(yank == 0 ? -sx : yank)) { yank = sx; pulls++; cam.Shake(.12f); Snd("hwak", .3f, 1.3f); t.m.v += Right_ * Mathf.Sign(sx) * 1.1f; } slip = pulls >= (hard > .5f ? 4 : 3) + Mathf.Min(4, Me_.slips) && Me_.wind > .08f; }
            else slip = r.hold > .28f && r.spare < Mathf.Lerp(.10f, .42f, t.skill) * (c == My ? 1 : .7f); if (c == My && (!Pad.Hit || gap > 1.05f)) slip = true; if (gap > 1.25f) slip = true;
            if (slip) { r.by = null; r.free = 1.1f; rc.free = .55f; if (holding == t) holding = null; c.a.reachW = 0; c.m.v *= .3f; t.m.v += d.normalized * 1.3f; Snd("chik", .4f * Mathf.Max(Near(c), Near(t))); if (t == My) { Me_.wind = Mathf.Max(0, Me_.wind - .22f); Me_.slips++; hud.Big("뿌리쳤다!", .8f, Gold); Hints(); } else { t.a.Face(2); if (c == My) hud.Big("놓쳤다!", .7f, Pale); if (Random.value < .5f) Tell(t, "메롱!", "못 잡겠지?"); } continue; }
            if (r.hold >= HoldSec) { r.by = null; r.going = true; r.crouch = false; rc.free = .5f; rc.prey = null; if (holding == t) holding = null; c.a.reachW = 0; why += $"{c.name}>{t.name} "; Snd("chal", .8f * Mathf.Max(Near(c), Near(t)), 1.1f); t.a.Face(4); if (t == My) { hud.Big("잡혔다", 1.2f, Pale); Snd("aww", .5f); talk.Hint("왼쪽 단추", "구해 달라고 외치기"); Tell(c, "잡았다! 감옥으로 가.", "넌 이제 못 나와."); } else { if (c == My) { hud.Big($"{t.name} 잡았다!", 1, Gold); Snd("ting", .5f); Rumble(.7f, .15f); } Tell(t, "아, 신발 벗겨져서 그래!", "치사해, 둘이서!", "옷 늘어나잖아!"); } }
        }
    }
    void Rescue()
    {
        if (!Thieves.Any(k => ro[k.id].jailed)) return; foreach (var k in kid) { if (!Loose(k) || ro[k.id].by != null) continue; var t = Thieves.FirstOrDefault(q => ro[q.id].jailed && (q.m.p - k.m.p).magnitude < (k == My ? .95f : .75f)); if (t == null) continue; int n = 0; foreach (var q in Thieves) if (ro[q.id].jailed) { n++; ro[q.id].jailed = false; ro[q.id].free = 1.8f; ro[q.id].goal = Vector2.zero; q.set = false; q.a.reachW = 0; q.a.Face(2); } ro[k.id].save = false; ro[k.id].free = Mathf.Max(ro[k.id].free, .8f); why += $"{k.name} 탈옥시킴({n}) "; Snd("chal", .9f * Mathf.Max(.4f, Near(k)), 1.3f); hud.Big(k == My ? "탈옥 성공!" : "탈옥이다!", 1.1f, Me_.cop ? Pale : Gold); Tell(k, "탈옥이다! 다 튀어!", "풀어 줬다! 도망가!"); if (k == My) { slap = 1; cam.Punch(.5f); Rumble(.6f, .12f); } if (!Me_.cop) Hints(); return; }
    }

    // ── 애들 머리 ──
    void Police(Kid k, float dt)
    {
        var r = ro[k.id]; r.tick -= dt; r.seen += dt; float sk = Ours(k) ? .5f : hard; if (r.wait > 0) { r.wait -= dt; return; } Kid hold = Thieves.FirstOrDefault(q => ro[q.id].by == k); if (hold != null) { k.want = (hold.m.p - k.m.p).normalized * 2.4f; return; }
        if (r.prey != null && (!Loose(r.prey))) r.prey = null; if (r.tick <= 0) { r.tick = R(.15f, .35f); Kid best = null; float b = 99; foreach (var t in Thieves) { if (!Loose(t) || !Sees(k, t)) continue; float d = (t.m.p - k.m.p).magnitude + (t == r.prey ? -1.2f : 0) + Cops.Count(c => c != k && ro[c.id].prey == t) * 2.2f + (t.id == 6 ? 2.5f : 0); if (r.guard) d += Mathf.Max(0, (t.m.p - cell).magnitude - 3) * 3; if (d < b) { b = d; best = t; } } if (best != null && (!r.guard || b < 7)) { if (r.prey != best && k != My && Random.value < .4f) Shout(k, "저기 있다!", "거기 서!", "잡아!"); r.prey = best; r.seen = 0; r.last = best.m.p; } else if (r.prey != null && !Sees(k, r.prey) && r.seen > 1.6f) r.prey = null; }
        bool any = Thieves.Any(q => ro[q.id].jailed); if (r.guard && any && (k.m.p - cell).magnitude > 4.2f) r.prey = null; float run = Mathf.Lerp(2.60f, 3.50f, sk); if (r.prey != null)
        {
            var t = r.prey; if (Sees(k, t)) r.last = t.m.p; float d = (r.last - k.m.p).magnitude; bool dash = d < 2.6f && r.wind > .1f && r.wind > .1f; r.wind = Mathf.Clamp01(r.wind + dt * (dash ? -.30f : .12f)); var to = r.last + (r.seen < .6f ? t.m.v * Mathf.Min(.45f, d / 6) : Vector2.zero) - k.m.p; k.want = Steer(k, to.normalized * 1.6f, 0) * (run + (dash ? .55f : 0)); if (d < 1.1f) k.want = to.normalized * (run + (dash ? .55f : 0));
        }
        else { r.wind = Mathf.Clamp01(r.wind + dt * .2f); if (r.goal == Vector2.zero || (r.goal - k.m.p).magnitude < .8f || Random.value < dt * .08f) r.goal = r.guard ? cell + new Vector2(R(.6f, 2.2f), R(-1.8f, 1.8f)) : Sniff(k, sk); k.want = Steer(k, (r.goal - k.m.p).normalized, 0) * (r.guard ? 1.4f : 2.3f); }
    }
    // 못 찾으면 도둑 있을 만한 데로 감. 못하는 경찰일수록 엉뚱한 데를 뒤짐
    Vector2 Sniff(Kid k, float sk) { var l = Thieves.Where(Loose).ToList(); if (l.Count == 0) return cell; float a = R(0, 6.28f), q = R(.5f, 1) * Mathf.Lerp(5.5f, 2.2f, sk); return l[Random.Range(0, l.Count)].m.p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * q; }
    void Thief(Kid k, float dt)
    {
        var r = ro[k.id]; r.tick -= dt; float near = 99; Kid cop = null; foreach (var c in Cops) { float d = (c.m.p - k.m.p).magnitude; if (d < near) { near = d; cop = c; } } bool chased = cop != null && (near < 4.2f && (ro[cop.id].prey == k || cop == My || near < 2.4f)) && phase != "세기"; bool jailed = Thieves.Any(q => ro[q.id].jailed); if (r.wait > 0) r.wait -= dt;
        if (r.tick <= 0) { r.tick = R(.6f, 1.4f); float watch = Cops.Count() == 0 ? 9 : Cops.Min(c => (c.m.p - cell).magnitude); if (jailed && !chased && (watch > 2.6f || Random.value < .10f + .15f * k.skill) && Random.value < .35f + k.skill * .5f) r.save = true; if (!jailed || chased && near < 2) r.save = false; if (!chased && !r.save && (r.goal == Vector2.zero || Random.value < .12f)) r.goal = Nook(k); }
        float run = Mathf.Lerp(2.9f, 3.3f, k.skill) * (k.id == 6 ? .92f : 1); r.crouch = false; if (chased && !(r.save && (cell - k.m.p).magnitude < near)) { bool dash = near < 2.4f && r.wind > .1f; r.wind = Mathf.Clamp01(r.wind + dt * (dash ? -.26f : .10f)); var away = (k.m.p - cop.m.p).normalized; k.want = Steer(k, away * .9f + (new Vector2(3, 1) - k.m.p) * .04f, 2.2f) * (run + (dash ? .6f : 0)); r.goal = Vector2.zero; if (near < 1.4f && Random.value < dt * 1.6f) k.m.v = Quaternion.Euler(0, 0, Random.value < .5f ? 38 : -38) * k.m.v; }
        else if (r.save) { r.wind = Mathf.Clamp01(r.wind + dt * .1f); k.want = Steer(k, (cell - k.m.p).normalized * 1.4f, .5f) * run; }
        else { r.wind = Mathf.Clamp01(r.wind + dt * .25f); var d = r.goal - k.m.p; if (r.goal == Vector2.zero) r.goal = Nook(k); else if (d.magnitude < .35f) { r.crouch = true; if (cop != null) Aim(k.m, cop.m.p - k.m.p, dt, 4); } else k.want = Steer(k, d.normalized, .6f) * run * (phase == "세기" ? 1 : .8f); }
    }
    // 경찰 눈에 안 띄는 구석. 놀이기구 뒤
    Vector2 Nook(Kid k) { Vector2 best = k.m.p; float b = -99; for (int i = 0; i < 26; i++) { var w = walls[Random.Range(0, walls.Count)]; var d = Dirs[Random.Range(0, 4)]; if (w.z > 5 || w.w > 5) continue; var p = new Vector2(w.x + d.x * (w.z + .42f), w.y + d.y * (w.w + .42f)); if (walls.Any(q => Mathf.Abs(p.x - q.x) < q.z + .25f && Mathf.Abs(p.y - q.y) < q.w + .25f)) continue; float s = Mathf.Min((p - cell).magnitude, 8) * .4f - (p - k.m.p).magnitude * .12f + Random.value * 1.5f - Thieves.Count(q => q != k && (q.m.p - p).magnitude < 1.6f) * 2; foreach (var c in Cops) if (!See(c.m.p, p, .5f)) s += .8f; if (s > b) { b = s; best = p; } } return best; }

    // ── 내 눈이랑 손 ──
    float slap; static readonly Vector3 U = Vector3.up;
    void View_(float dt, bool blind)
    {
        if (blind) return; float w = Me_.wind; if (w < .45f) { pant_ -= dt; if (pant_ <= 0) { pant_ = Mathf.Lerp(.42f, .8f, w / .45f); Snd("hwak", Mathf.Lerp(.30f, .08f, w / .45f), .55f); } } MyEye(68 + (w < .3f ? Mathf.Sin(Time.time * 9) * 1.2f : 0)); if (!Me_.cop && Loose(My)) { float near = Cops.Min(c => (c.m.p - My.m.p).magnitude); heart -= dt; if (near < 5 && heart <= 0) { heart = Mathf.Lerp(.42f, .95f, near / 5); Snd("simjang", Mathf.Lerp(.75f, .25f, near / 5)); } }
        slap = Mathf.MoveTowards(slap, 0, dt * 3); var e = EyeAt; var f = F3(Ahead); var r = F3(Right_); bool jailedMe = Me_.jailed; grabUp = Mathf.MoveTowards(grabUp, Me_.cop && Pad.Hit || jailedMe || slap > 0 ? 1 : 0, dt * 7);
        if (Me_.by != null) { sidePull = Mathf.Lerp(sidePull, Mathf.Clamp(yank * 30, -1, 1), 1 - Mathf.Exp(-16 * dt)); for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; (i == 0 ? son : left).Palm(W(e + f * .36f + r * (s * .20f + sidePull * .14f) - U * (.20f - .05f * s * sidePull)), stage.TransformDirection((f * .7f + U * .6f + r * sidePull * .6f).normalized), stage.TransformDirection((r * s + U * .3f).normalized), Son.Fist); } return; }
        if (grabUp > .02f) { left.Hide(); float z = holding != null ? .50f : .40f + .10f * grabUp; Vector3 at = e + f * z + r * .07f - U * Mathf.Lerp(.42f, jailedMe ? .06f : .16f, grabUp); if (holding != null) { var h = new Vector3(holding.m.p.x, .80f, holding.m.p.y) - e; at = e + Vector3.ClampMagnitude(h * .80f, .60f); } son.Palm(W(at), stage.TransformDirection((f + U * (jailedMe ? .5f : .25f)).normalized), stage.TransformDirection((U + r * .3f).normalized), holding != null ? Son.Fist : jailedMe || slap > 0 ? Son.Flat : Son.Cup); return; } Hands(dt, false);
    }
    protected override void Wipe() { foreach (var k in kid) { k.a.reachW = 0; } if (ro[0] != null) Drop(); base.Wipe(); }

    // ── 시험 손 ──
    float bt; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; if (phase != "도둑" && phase != "경찰" && phase != "세기" || Me_ == null || phase == "세기" && Me_.cop) return; Vector2 Look(Vector2 d) { float a = Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad; return new Vector2(Mathf.Clamp(a / (2.6f * .0004f) * .2f, -90, 90), -lookP * 60); }
        if (Me_.by != null) { bt += Time.deltaTime; mv = new Vector2(Mathf.Sin(bt * Mathf.Lerp(8, 24, skill)) * 90, 0); return; } if (Me_.jailed || Me_.going) { press = Mathf.Repeat(t, 2) < .05f; return; } float w = Me_.wind; bool cr = Me_.crouch; float sk = My.skill; My.skill = skill; if (Me_.cop) Police(My, Time.deltaTime); else Thief(My, Time.deltaTime); My.skill = sk; Me_.wind = w; Me_.crouch = cr; var want = My.want; My.want = Vector2.zero;
        if (Me_.cop) { if (Me_.prey != null && (Me_.prey.m.p - My.m.p).magnitude < 1.4f || holding != null) { press = true; want = (Me_.prey != null ? Me_.prey : holding).m.p - My.m.p; want = want.normalized * 3; } } if (want.magnitude > .3f) { mv = Look(want); Press(want.normalized); kSpace = want.magnitude > 3.4f || Me_.cop && press && w > .3f; }
    }
}
