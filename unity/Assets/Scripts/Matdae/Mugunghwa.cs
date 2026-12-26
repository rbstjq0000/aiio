using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 무궁화 꽃이 피었습니다. 술래는 나무에 엎드려 외치고, 나머지는 금에서부터 다가감. 걸리면 술래랑 새끼손가락 걸고 줄줄이 섬
// 다가갈 때: 뛰다 서면 몸이 휘청함. 마우스로 버팀. 줄을 손날로 끊거나 술래 등을 치면 다 같이 금까지 도망
// 술래일 때: 누르는 박자대로 외치고, 휙 돌아보고, 움직인 애를 손가락으로 짚음
public class Mugunghwa : Tte
{
    public static float hard = .2f; public static bool seek; public const float Far_ = 11.8f; const int Rounds_ = 3;
    protected override string[] Hello => new[] { "무궁화 꽃 하자! 야, 다 모여!", "무궁화 꽃 할 사람 여기 붙어라!" }; protected override string[] Again => new[] { "한 판 더 해? 다 모여!", "이번엔 술래 안 해야지." }; protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => Rounds_; protected override float Big => .86f;
    protected override Vector3 Stand_(int w) => new Vector3(-.5f, 0, w == 0 ? .3f : -.5f); protected override float Turn(int w) => 90; public override Vector3 Mark => Here ? base.Mark : W(new Vector3(-.2f, .9f, 0)); public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x + .5f, p.z - .3f).magnitude - .9f); }

    static readonly string[] Word = { "무", "궁", "화", "꽃", "이", "피", "었", "습", "니", "다" }; static readonly float[] Tune = { 1, 1.12f, 1, .84f, .84f, 1, 1.12f, 1.06f, .94f, .80f };
    static readonly string[] Joke = { "방금 누가 방귀 뀌었냐?", "어? 너 콧물 나왔다.", "야, 네 바지 지퍼 열렸어.", "움직이면 바보.", "선생님 오신다!", "원숭이 엉덩이는 빨개." };
    int it, said; Kid It => kid[it]; bool facing, cut; float faceT, gaze; Kid eyeing; readonly List<Kid> chain = new List<Kid>(); readonly float[] sus = new float[7], peak = new float[7], dare = new float[7], leave = new float[7]; readonly Vector2[] line = new Vector2[7]; readonly bool[] safe = new bool[7]; Kid next; readonly float[] saidAt = new float[11]; int Heard(Kid k) { float late = Mathf.Lerp(.36f, .13f, k.skill); int n = 0; for (int i = 0; i < said; i++) if (Time.time > saidAt[i] + late) n++; return n; } float beatAt, chop, handUp, hintT; string word = ""; int calls; bool caught, wasEyed; float spin; readonly float[] goAt = new float[7];
    bool Chained(Kid k) => chain.Contains(k); Vector2 Spot => new Vector2(Far_, 0); Vector2 Link(int i) => new Vector2(Far_ - .62f * (i + 1), (i % 2 == 0 ? -.05f : .05f) - .12f * i);
    static float R(float a, float b) => Random.Range(a, b);
    // 움직인 게 얼마나 티 나나
    static float Stir(Kid k) => Mathf.Max(0, k.m.leanV.magnitude + k.m.v.magnitude * 1.2f + (k.m.down ? 3 : 0));

    protected override IEnumerator Rounds()
    {
        if (posts.Count == 0) posts.Add(new Vector3(Far_ + .45f, 0, .36f)); it = seek ? 0 : 1; score[0] = score[1] = 0; Count(); if (marks_.Count == 0) Scratch(new Vector2(0, -2.1f), new Vector2(0, 2.1f)); lookY = lookP = 0; cam.Cut(); Eye(true); int round = 0; hud.Big("먼저 치고 돌아오면 1점!", 1.8f, Gold); if (it == 1) Tell(Deok, "내가 먼저 술래 한다. 금 밟지 마라!");
        while (score[0] < Rounds_ && score[1] < Rounds_ && round < 6)
        {
            round++; calls = 0; next = null; cut = caught = false; hitter = null; chain.Clear(); phase = "모임"; facing = false; foreach (var k in kid) { k.set = false; if (k.m.down) Up(k); k.a.Off(); k.f.still = false; k.m.sway = .42f; k.m.calm = 1.2f; dare[k.id] = Mathf.Clamp01(k.skill + R(-.28f, .28f)); safe[k.id] = false; sus[k.id] = peak[k.id] = 0; }
            var run = kid.Where(k => k != It).ToList(); for (int i = 0; i < run.Count; i++) { int c = (i % 2 == 0 ? 1 : -1) * ((i + 1) / 2); line[run[i].id] = new Vector2(-.32f, (run[0] == My ? 0 : .1f) + c * .56f); } line[it] = Spot; hud.Tag($"{round}번째 판", it == 0 ? "내가 술래" : It.name + " 술래");
            aimHome = it == 0 ? Mathf.PI : 0; yield return Gather(k => line[k.id], k => k == It ? 0 : 0, 3.4f); foreach (var k in kid) { k.m.v = Vector2.zero; }
            if (it == 0) yield return Seek(); else yield return Creep(); if (next == null && chain.Count > 0) next = chain[0];
            talk.Hint(); foreach (var k in kid) k.set = false; bool good = it == 0 ? next != null && next != My : next != My && !caught, mine2 = it != 0 && hitter == My && next != My; score[(it == 0 ? good : mine2) ? 0 : 1]++; Count(); last = $"{round}판 술래 {It.name}, 외침 {calls}, 줄 {string.Join(",", chain.Select(k => k.name))} {(cut ? "끊김" : "다 잡힘")}, 다음 술래 {(next == null ? "그대로" : next.name)} {(good ? "살았음" : caught ? "걸렸음" : "짐")}{(mine2 ? ", 내가 침" : "")} {score[0]}:{score[1]}"; float w = 1.7f;
            if (mine2) { hud.Big("1점!", 1.5f, Gold); Snd("win", .5f); My.a.Face(2); } else if (hitter != null && it != 0 && next != My) hud.Big($"{hitter.name}한테 뺏겼다", 1.5f, Pale); if (next == null) Tell(It, "아, 또 나야?", "다시, 다시!"); else if (next == My) { hud.Big("내가 술래", 1.5f, Pale); Snd("aww", .5f); if (it != 0) Tell(It, "잡았다! 네가 술래.", "아싸, 술래 탈출!"); } else { if (hitter == null) hud.Big($"{next.name} 술래", 1.5f, Gold); Tell(next, "아 뭐야, 나 안 잡혔어.", "치, 다시 해.", "내가 술래야?"); next.a.Face(4); }
            for (float t = 0; t < w; t += Time.deltaTime) { Frame(0, false); yield return null; } it = next == null ? it : next.id;
        }
        cam.roll = 0; foreach (var k in kid) { k.f.still = false; k.f.arms = 0; if (k.m.down) Up(k); } bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); yield return End(win, $"{score[0]} 대 {score[1]}", win ? new[] { "너 안 움직이는 거 진짜 잘한다.", "내일은 내가 술래 안 해." } : new[] { "너 다 움직이는 거 보였어.", "술래 체질이네." });
    }
    // 다 같이 모여서 끝내기
    protected IEnumerator End(bool win, string big, string[] says)
    {
        phase = "끝남"; Eye(false); son.Hide(); left.Hide(); var c = My.m.p; foreach (var k in kid) { k.m.v = Vector2.zero; k.m.lean = k.m.leanV = Vector2.zero; k.f.speed = 0; } for (int i = 0; i < kid.Count; i++) { float a = -.75f + i * 1.5f / (kid.Count - 1); kid[i].m.Stand(c + new Vector2(Mathf.Cos(a * 1.1f) * .55f - .4f, (i - 3) * .46f), Mathf.PI); Pose(kid[i], .1f); }
        cam.roll = 0; cam.To(new Vector3(c.x - 3.3f, 1.25f, c.y - .2f), new Vector3(c.x, .74f, c.y), 42, 0, .4f); hud.Big(big, 2.2f, win ? Gold : Pale); Snd(win ? "win" : "lose", .8f); foreach (var k in kid) { k.a.Go(win == (k == My) || k.id % 3 == 2 ? Acting.Cheer : Acting.Stand, 3, .5f); k.a.Face(k == My ? win ? 2 : 4 : k.id % 2 == 0 ? 2 : 0); if (k.a.want > 0) StartCoroutine(Hop(k.a, 2)); } yield return new WaitForSeconds(1.4f); Say(1, says); yield return new WaitForSeconds(1.7f);
    }

    // ── 내가 다가갈 때 ──
    float aimHome;
    float[] Pattern() { float u = Random.value; var d = new float[10]; for (int i = 0; i < 10; i++) d[i] = u < .30f ? .17f : u < .62f ? (i < 5 ? .29f : .080f) : u < .80f ? .085f : i == 8 ? R(.5f, 1.2f) : i == 9 ? .10f : .15f; return d; }
    IEnumerator Creep()
    {
        yield return Turn(false); int guard = 0; if (!Chained(My)) talk.Hint("W", "앞으로", "마우스", "기우는 반대로 살살"); foreach (var k in kid) k.a.Off();
        while (guard++ < 22)
        {
            // 외치는 동안
            phase = Chained(My) ? "잡힘" : "가기"; var d = Pattern(); float t = R(.15f, .5f); said = 0; word = ""; calls++; foreach (var k in kid) { leave[k.id] = R(.02f, .35f) * (1.3f - dare[k.id]); k.clock = 10 - Mathf.Lerp(4.6f, 1.2f, Mathf.Clamp01(dare[k.id] + R(-.3f, .3f))); }
            while (said < 10 || t > 0) { t -= Time.deltaTime; if (t <= 0 && said < 10) { Voice.Say(It.mouth, Word[said] + (said > 7 ? "!" : ""), It.high * Tune[said], .36f * Mathf.Max(.55f, Near(It))); t = d[said]; saidAt[said] = Time.time; word += Word[said] + (said == 2 || said == 4 ? " " : ""); said++; hud.Tag(word, It.name + " 술래"); } Frame(1, false); if (Reached()) { yield return Flee(); yield break; } yield return null; }
            // 돌아봄. 속임수로 두 번 돌아보기도 함
            int looks = Random.value < .22f + hard * .2f ? 2 : 1; for (int l = 0; l < looks; l++)
            {
                phase = Chained(My) ? "잡힘" : "얼음"; Snd("hwak", .7f, 1.1f); hud.Tag("얼음!", It.name + " 술래"); cam.Punch(.35f); foreach (var k in kid) if (k != It && !Chained(k)) { sus[k.id] = 0; Freeze(k); } yield return Turn(true); Kid got = null; float look = R(1.1f, 2.3f) + hard * .8f, joke = Random.value < .34f ? R(.3f, .7f) : 99, pick = 0;
                for (float x = 0; x < look; x += Time.deltaTime)
                {
                    pick -= Time.deltaTime; if (pick <= 0) { pick = R(.35f, .75f); var free = kid.Where(k => k != It && !Chained(k)).ToList(); if (free.Count == 0) break; eyeing = free.OrderByDescending(k => sus[k.id] * 6 + Random.value + k.m.p.x * .05f).First(); }
                    if (x > joke) { joke = 99; Tell(It, Joke); StartCoroutine(Giggle()); } Frame(2, true); got = Spotted(); if (got != null) break; yield return null;
                }
                if (got != null) { yield return Catch(got); if (kid.All(k => k == It || Chained(k))) yield break; }
                if (l + 1 < looks) { yield return Turn(false); Snd("hwak", .4f, .9f); for (float x = 0; x < .32f; x += Time.deltaTime) { Frame(1, false); yield return null; } }
            }
            phase = Chained(My) ? "잡힘" : "가기"; yield return Turn(false);
        }
    }
    void Freeze(Kid k) { var m = k.m; if (k == My) { windA = R(0, 9); windB = R(0, 9); wob = false; } m.one = Time.time - goAt[k.id] < .45f && Mathf.Abs(Mathf.Cos(k.f.phase)) < .52f; }
    IEnumerator Turn(bool see) { float a = It.m.yaw, b = see ? Mathf.PI : 0; It.a.Go(see ? Acting.Stand : Hide_, 4, .7f); It.a.Face(see ? 5 : 1); if (!see) It.a.lookW = 0; facing = false; for (float t = 0; t < .20f; t += Time.deltaTime) { It.m.yaw = Mathf.Lerp(a, b, Mathf.SmoothStep(0, 1, t / .20f)); Frame(see ? 2 : 1, see); yield return null; } It.m.yaw = b; facing = see; faceT = 0; }
    IEnumerator Giggle() { for (int i = 0; i < 9; i++) { foreach (var k in kid) if (k != It && !Chained(k)) { k.m.leanV += new Vector2(R(-1, 1), R(-1, 1)) * (k == My ? .15f : Mathf.Lerp(.22f, .08f, k.skill)); if (Random.value < .3f) k.a.Face(2); } if (i % 3 == 0) Voice.Say(kid[2 + Random.Range(0, 5)].mouth, "크흡", 1.2f, .12f); yield return new WaitForSeconds(.12f); } foreach (var k in kid) if (k != It && !k.m.down) k.a.Face(0); }
    // 내가 버티는 동안. 가만두면 기울어 가고, 마우스를 기우는 반대쪽으로 살살 밀어 세움. 기운 만큼 들킴(바로잡는 움직임은 안 침)
    float TipAt => Mathf.Lerp(.17f, .115f, hard) * (eyeing == My ? 1 : 1.35f); bool wob; float windA, windB;
    void Teeter(Kid k, float dt)
    {
        var m = k.m; float t = Time.time; m.leanV += new Vector2(Mathf.Sin(t * 1.7f + windA) + .5f * Mathf.Sin(t * 3.7f + windA * 2), Mathf.Sin(t * 1.7f + windB) + .5f * Mathf.Sin(t * 3.7f + windB * 2)) * dt * (m.one ? .28f : .18f);
        float u = m.lean.magnitude / TipAt; if (u > .72f && !wob) { wob = true; k.a.Face(3); Snd("sabak", .5f, .8f); Shout(k, "으", "어어", "흡"); } else if (u < .4f && wob) { wob = false; k.a.Face(0); }
    }
    Kid Spotted()
    {
        faceT += Time.deltaTime; if (!facing || faceT < Mathf.Lerp(.14f, .04f, hard)) return null; foreach (var k in kid)
        {
            if (k == It || Chained(k)) continue; if (k == My) { float q = k.m.down ? .3f : k.m.lean.magnitude; sus[0] = Mathf.Max(0, sus[0] + (q - TipAt) * Time.deltaTime * (q > TipAt ? 1 : .5f)); if (sus[0] > .012f || k.m.down) return k; continue; } float thr = k == eyeing ? Mathf.Lerp(.22f, .11f, hard) : Mathf.Lerp(.45f, .25f, hard); float near = Mathf.Lerp(1.25f, 1, k.m.p.x / Far_); sus[k.id] = Mathf.Max(0, sus[k.id] + (Mathf.Min(2, Stir(k)) - thr * near) * Time.deltaTime * (Stir(k) > thr * near ? 1 : .25f)); if (sus[k.id] > .025f) return k;
        }
        return null;
    }
    IEnumerator Catch(Kid k)
    {
        bool mine = k == My; k.set = false; It.a.Go(Acting.Point, 4, .6f); It.a.See(k.a.Head.position); Tell(It, mine ? new[] { "너! 움직였어. 나와!", "봤다, 봤어! 나와." } : new[] { $"{k.name}! 움직였어!", $"{k.name} 나와. 다 봤어." }); Snd("ting", .5f, .8f); chain.Add(k); int i = chain.Count - 1; for (float t = 0; t < .7f; t += Time.deltaTime) { Frame(2, true); yield return null; }
        if (mine) { caught = true; Tell(My, "아, 진짜 안 움직였는데."); phase = "잡힘"; talk.Hint("마우스", "손 뻗기", "왼쪽 단추", "구해 달라고 외치기"); } else { k.a.Face(4); Shout(k, "아이 씨", "안 움직였어!", "억울해"); } if (k.m.down) Up(k); k.m.one = false; It.a.Go(Acting.Stand, 3, .7f);
        for (float t = 0; t < .25f; t += Time.deltaTime) { Frame(3, false); yield return null; }
    }

    // 등을 치거나 줄을 끊음
    bool Reached()
    {
        if (!cut && !Chained(My) && it != 0)
        {
            var g = Goal_(My.m.p); float d = (g - My.m.p).magnitude; handUp = Mathf.MoveTowards(handUp, d < 1.5f ? 1 : 0, Time.deltaTime * 6); if (d < .95f && !told) { told = true; talk.Hint("마우스 휙", chain.Count > 0 ? "줄 끊기" : "등 치기"); } if (d < .95f && Swipe()) { chop = 1; cut = true; hitter = My; hitAt = g; return true; }
        }
        foreach (var k in kid) { if (k.id == 0 || k == It || Chained(k) || k.m.down) continue; var g = Goal_(k.m.p); if ((g - k.m.p).magnitude < .62f) { cut = true; hitter = k; hitAt = g; return true; } } return false;
    }
    bool told; Kid hitter; Vector2 hitAt;
    Vector2 Goal_(Vector2 from) { for (int i = chain.Count - 1; i >= 0; i--) if (chain[i].set) return Link(i); return Spot; }
    IEnumerator Flee()
    {
        Snd("chal", 1, chain.Count > 0 ? 1.15f : .92f); cam.Shake(.35f); Rumble(.7f, .15f); puffs.Dust(hitAt, .6f, 6); if (hitter != My) { hitter.a.reach = W(new Vector3(hitAt.x, .8f, hitAt.y)); hitter.a.reachW = 1; StartCoroutine(Let(hitter.a, .3f)); } Tell(hitter, chain.Count > 0 ? new[] { "끊었다! 튀어!", "다 도망가!" } : new[] { "쳤다! 튀어!", "메롱, 도망가자!" }); hud.Big(chain.Count > 0 ? "끊었다! 뛰어!" : "쳤다! 뛰어!", .9f, Gold);
        phase = "도망"; hud.Tag("금까지 뛰어!", It.name + " 술래"); talk.Hint("W", "뛰기", "A D", "피하기"); cam.Punch(1.1f); StartCoroutine(Hop(It.a, 1)); It.a.Off(); It.a.Face(3); pace = .06f; for (float t = 0; t < .07f; t += Time.unscaledDeltaTime) { Frame(4, false); yield return null; } pace = .30f; for (float t = 0; t < .32f; t += Time.unscaledDeltaTime) { Frame(4, false); yield return null; } pace = 1; spin = third ? .45f : 0; foreach (var k in kid) { if (k == It) continue; k.set = false; if (k.m.down) Up(k); k.a.Off(); k.m.one = false; k.m.sway = .20f; k.m.calm = 3; k.f.still = false; k.clock = k == My ? 0 : Mathf.Lerp(.38f, .10f, k.skill) * R(.7f, 1.3f) + (Chained(k) ? .06f : 0); } aimHome = Mathf.PI; turnFree = true;
        float wake = Mathf.Lerp(.55f, .30f, hard); It.a.Off(); It.a.Face(3); bool yell = false; for (float t = 0; t < 7; t += Time.deltaTime)
        {
            if (t > wake && !yell) { yell = true; Tell(It, "야아! 거기 서!", "다 잡는다!"); It.a.Face(6); } Frame(4, false); if (t > wake) { Chase(It, Mathf.Lerp(3.75f, 4.6f, hard) - t * .12f); foreach (var k in kid) if (k != It && !safe[k.id] && (k.m.p - It.m.p).magnitude < .52f) { next = k; break; } }
            foreach (var k in kid) if (k != It && k.m.p.x < -.02f && !safe[k.id]) { safe[k.id] = true; if (k == My) { hud.Big("살았다!", 1, Gold); Snd("ting", .6f); } else Shout(k, "살았다!", "헥헥", "아싸!"); } if (next != null || kid.All(k => k == It || safe[k.id])) break; yield return null;
        }
        if (next != null) { pace = .25f; cam.Punch(.8f); Snd("chal", 1, 1.2f); It.a.reach = next.a.Head.position - Vector3.up * .2f; It.a.reachW = 1; StartCoroutine(Let(It.a, .5f)); next.a.Face(3); if (next == My) { cam.Shake(.5f); Rumble(.8f, .2f); } for (float t = 0; t < .45f; t += Time.unscaledDeltaTime) { Frame(3, false); yield return null; } pace = 1; } turnFree = false;
    }
    bool turnFree;
    void Chase(Kid c, float top) { Kid best = null; float b = 99; foreach (var k in kid) if (k != c && !safe[k.id] && !(k.m.p.x < 0)) { float d = (k.m.p - c.m.p).magnitude; if (d < b) { b = d; best = k; } } if (best == null) { c.want = Vector2.zero; return; } var to = best.m.p + best.m.v * Mathf.Min(.35f, b / 5); c.want = (to - c.m.p).normalized * top; }

    // ── 한 화면 ── mode 0 쉼, 1 다가감, 2 얼음, 3 한 명이 끌려감, 4 도망, 5 내가 외치는 중, 6 내가 보는 중
    void Frame(int mode, bool frozen, Kid walk = null)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); foreach (var k in kid)
        {
            var m = k.m; if (m.Speed > .5f) goAt[k.id] = Time.time; k.want = k == It && mode == 4 ? k.want : Vector2.zero; bool free = k != It && !Chained(k), ice = frozen && free || mode == 6 && free; Vector2 help = Vector2.zero;
            if (k == My && free) { if (mode == 1) k.want = Keys(1.75f); else if (mode == 4 || mode == 0) k.want = Keys(mode == 4 ? 3.45f : 2.4f); if (mode == 4) Homeward(k, dt); m.topple = ice ? 3 : 0; if (ice) { m.leanV += (Right_ * stroke.x + Ahead * stroke.y) * 7.5f; Teeter(k, dt); } else Turn_(handUp > .5f && mode == 1 ? .3f : 1); if (mode == 1 && said == 0) k.want.x = Mathf.Min(k.want.x, 0); }
            else if (k == My && it == 0 && mode == 4) { k.want = Keys(3.65f); Turn_(); }
            else if (k == My) { if (Chained(k) && mode != 4) { lookY += stroke.x * 1.2f; lookY = Mathf.PI + Mathf.Clamp(Mathf.DeltaAngle(180, lookY * Mathf.Rad2Deg) * Mathf.Deg2Rad, -1.1f, 1.1f); lookP = Mathf.Clamp(lookP + stroke.y * 1.5f, -.6f, .5f); } if (mode == 4) { k.want = Keys(3.45f); Homeward(k, dt); } if (Chained(k) && !k.set && mode != 4) Join(k); }
            else if (free && (mode == 1 || mode == 5)) { leave[k.id] -= dt; bool rush = Heard(k) < k.clock && leave[k.id] <= 0; var g = Goal_(m.p); var to = new Vector2(g.x, Mathf.Lerp(line[k.id].y, g.y, Mathf.InverseLerp(5, 1.2f, g.x - m.p.x))); if (rush) k.want = (to - m.p).normalized * Mathf.Lerp(.85f, 1.50f, dare[k.id]) * Mathf.Lerp(.82f, 1.22f, hard) * k.f.transform.lossyScale.x; }
            else if (Chained(k) && !k.set && mode != 4) Join(k);
            else if (mode == 4 && k != It) { k.clock -= dt; if (k.clock <= 0 && !safe[k.id]) { var away = m.p - It.m.p; float near = Mathf.InverseLerp(1.6f, .5f, away.magnitude); k.want = (new Vector2(-1, Mathf.Clamp(-m.p.y * .06f, -.2f, .2f)) + new Vector2(0, Mathf.Sign(away.y) * near * .8f)).normalized * Mathf.Lerp(3.05f, 3.5f, k.skill) * (k.id == 6 ? .94f : 1); } }
            if (ice && k != My) { help = k.nerve.Of(m, k.skill, dt, R(-1, 1)); } if (ice && m.one && k.id > 0 && mode == 6) m.leanV += new Vector2(R(-1, 1), R(-1, 1)) * dt * 1.4f; if (ice && k != My) { m.leanV += new Vector2(Mathf.PerlinNoise(Time.time * 1.7f, k.id) - .5f, Mathf.PerlinNoise(k.id, Time.time * 1.7f) - .5f) * dt * (m.one ? 4.8f : 1.6f); }
            if (!ice) { m.one = false; if (mode != 0) { m.lean *= Mathf.Exp(-3 * dt); } if (m.down && (mode == 1 || mode == 5) && free) { k.fell -= dt * 1.2f; if (k.fell < .1f) Up(k); } }
            if (k.set) { m.v = Vector2.zero; m.p = Vector2.Lerp(m.p, Link(chain.IndexOf(k)), 1 - Mathf.Exp(-8 * dt)); m.lean = m.leanV = Vector2.zero; } else m.Step(dt, m.down ? Vector2.zero : k.want, help); if (k != It || mode == 4) m.p.x = Mathf.Min(m.p.x, Far_ - .15f); Block(m);
            if (k == My) { if (it != 0 || mode == 4) { if (Chained(k) && mode != 4) { if (k.set) Aim(m, new Vector2(-1, 0), dt, 7); else Aim(m, k.want, dt, 11); } else if (!ice) Face_(dt, mode == 1 && handUp > .5f); } } else if (k.want.sqrMagnitude > .3f) Aim(m, k.want, dt, 11); else if (k.set) Aim(m, new Vector2(-1, 0), dt, 7); else if (free && mode <= 1 && !k.set) Aim(m, new Vector2(1, 0), dt, 6);
            Fold(k, ice); Pose(k, dt, ice && !m.down); if (k == It && facing && eyeing != null && it != 0) { k.a.See(eyeing.a.Head.position); Aim(m, (eyeing.m.p - m.p), dt, 2.2f); }
        }
        Bump(); Joined(); chop = Mathf.MoveTowards(chop, 0, dt * 3.5f); View_(mode, frozen, dt);
    }
    // 등 뒤 시점에서는 튀는 순간 화면이 저절로 금 쪽으로 돌아감
    void Homeward(Kid k, float dt) { if (spin <= 0) return; spin -= dt; lookY += Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, 180) * Mathf.Deg2Rad * (1 - Mathf.Exp(-9 * dt)); if (Pad.Move.sqrMagnitude > .1f) k.want = new Vector2(-1, 0) * 3.45f; }
    void Join(Kid k) { var to = Link(chain.IndexOf(k)); if ((to - k.m.p).magnitude < .12f) { k.set = true; Snd("sabak", .4f * Near(k)); return; } k.want = Go(k.m, to, 3.1f, .3f); }
    void Fold(Kid k, bool ice) { float c = Mathf.Cos(k.f.phase), s = Mathf.Sin(k.f.phase); for (int i = 0; i < 2; i++) k.f.fold[i] = 0; }
    // 새끼손가락 걸기. 줄 선 애들이 서로 손을 뻗어 닿음
    void Joined() { for (int i = 0; i < chain.Count; i++) { var k = chain[i]; if (!k.set || phase == "도망") { if (k.a.reachW2 > 0) k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 0, Time.deltaTime * 5); continue; } var before = i == 0 ? new Vector2(Far_ - .16f, -.04f) : (Link(i - 1) + Link(i)) / 2; k.a.reach = W(new Vector3(before.x, .60f, before.y)); k.a.reachW = Mathf.MoveTowards(k.a.reachW, 1, Time.deltaTime * 4); bool end = i == chain.Count - 1; var o = end ? Link(i) + new Vector2(-.42f, 0) : (Link(i) + Link(i + 1)) / 2; k.a.reach2 = W(new Vector3(o.x, end ? .86f : .60f, o.y)); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 1, Time.deltaTime * 4); } }
    protected override void After_(float dt) { if (Mathf.Abs(Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, aimHome * Mathf.Rad2Deg)) > 1) { var to = My.m.Speed > .6f ? Mathf.Atan2(-My.m.v.y, My.m.v.x) : aimHome; lookY += Mathf.Clamp(Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad, -5 * dt, 5 * dt); } lookP = Mathf.MoveTowards(lookP, 0, dt); View_(0, false, dt); }

    void View_(int mode, bool frozen, float dt)
    {
        if (!fp) return; heart -= dt; bool ice = frozen && it != 0 && !Chained(My), eyed = ice && eyeing == My && facing; if (eyed != wasEyed) { wasEyed = eyed; if (eyed) { hud.Tag("나를 본다!", "가만히"); cam.Punch(.25f); Rumble(.3f, .1f); } else if (ice) hud.Tag("얼음!", It.name + " 술래"); } if (eyed) heart -= dt * .8f; if (ice && heart <= 0) { heart = Mathf.Lerp(.95f, .55f, Mathf.InverseLerp(0, Far_, My.m.p.x)); Snd("simjang", .5f); } MyEye(eyed ? 50 : ice ? 57 : 66); var e = EyeAt; var f = F3(third && mode < 5 ? Front : Ahead); var r = F3(Right_);
        if (mode >= 5) return; if (Chained(My) && My.set) { var o = Link(chain.IndexOf(My)); float rch = Mathf.Clamp(Mathf.DeltaAngle(180, lookY * Mathf.Rad2Deg) / 60, -1, 1); if (!third) left.Palm(W(e + f * .48f - up_ * .12f), stage.TransformDirection((f + up_ * .15f).normalized), stage.TransformDirection(Vector3.Slerp(up_, r, .3f)), Son.Flat); son.Hide(); if (Click) { Tell(My, "나 좀 구해 줘!", "여기, 여기! 빨리!", "손 뻗었어!"); foreach (var k in kid) dare[k.id] = Mathf.Min(1, dare[k.id] + .10f); } return; }
        if (chop > 0) { float u = 1 - chop; var at = e + f * (.42f + .10f * Mathf.Sin(u * 3)) + r * .06f + up_ * Mathf.Lerp(.10f, -.34f, Mathf.SmoothStep(0, 1, u * 2.2f)); son.Palm(W(at), stage.TransformDirection((f - up_ * u * .4f).normalized), stage.TransformDirection(r), Son.Flat); left.Hide(); } else Hands(dt, ice, handUp * (mode == 1 ? 1 : 0));
    }
    static readonly Vector3 up_ = Vector3.up;

    // ── 내가 술래 ──
    IEnumerator Seek()
    {
        yield return SpinTo(0); int guard = 0; talk.Hint("왼쪽 단추", "한 글자씩 외치기", "마우스 휙", "돌아보기"); while (guard++ < 24)
        {
            phase = "외치기"; facing = false; said = 0; calls++; word = ""; hud.Tag("내가 술래", "..."); beatAt = 0; foreach (var k in kid) { leave[k.id] = R(.05f, .4f); k.clock = 10 - Mathf.Lerp(3.6f, .6f, Mathf.Clamp01(dare[k.id] + R(-.3f, .3f))); }
            while (true)
            {
                beatAt -= Time.deltaTime; if (said < 10 && Click && beatAt <= 0) { Voice.Say(My.mouth, Word[said] + (said > 7 ? "!" : ""), My.high * Tune[said], .36f); saidAt[said] = Time.time; word += Word[said] + (said == 2 || said == 4 ? " " : ""); said++; beatAt = .055f; hud.Tag("내가 술래", word); } Frame(5, false); Cover(); if (Reached()) { yield return Hunt(); yield break; } if (said >= 10 && Swipe(.9f) && Mathf.Abs(stroke.x) > Mathf.Abs(stroke.y)) break; yield return null;
            }
            Snd("hwak", .7f); foreach (var k in kid) if (k != My && !Chained(k)) { Freeze(k); peak[k.id] = 0; } yield return SpinTo(Mathf.PI); phase = "찾기"; facing = true; talk.Hint("마우스", "살피기", "왼쪽 단추", "짚기", "S", "다시 외치기"); float t = 0, gig = R(.6f, 2);
            while (t < 4.2f)
            {
                t += Time.deltaTime; Frame(6, true); Turn_(.75f); lookY = Mathf.PI + Mathf.Clamp(Mathf.DeltaAngle(180, lookY * Mathf.Rad2Deg) * Mathf.Deg2Rad, -1.15f, 1.15f); foreach (var k in kid) if (k != My && !Chained(k)) peak[k.id] = Mathf.Max(peak[k.id] * Mathf.Exp(-Time.deltaTime * .8f), t > .06f ? Stir(k) : 0); if (t > gig) { gig = 99; StartCoroutine(Giggle()); }
                Aimed(); if (Pad.Move.y < -.5f) break; if (Click) { var k = Under(); if (k != null) { bool yes = peak[k.id] > .36f; if (yes) { chain.Add(k); int i = chain.Count - 1; Tell(My, $"{k.name}! 움직였어!"); Snd("ting", .5f); k.a.Face(4); hud.Big("걸렸다!", .8f, Gold); if (k.m.down) Up(k); k.m.one = false; for (float x = 0; x < .5f; x += Time.deltaTime) { Frame(3, true); Aimed(); yield return null; } if (kid.All(q => q == My || Chained(q))) { next = chain[0]; yield break; } t = Mathf.Max(t - 1, 0); } else { Tell(k, "나 안 움직였거든!", "눈 삐었냐?", "우기지 마!"); k.a.Face(5); k.m.p.x = Mathf.Min(Far_ - 1.2f, k.m.p.x + .9f); hud.Big("안 움직였는데?", .8f, Pale); t += .8f; } last = $"짚음 {k.name} {(yes ? "맞음" : "틀림")} 티 {peak[k.id]:0.00}"; } } yield return null;
            }
            foreach (var k in kid) if (k != My) k.m.one = false; talk.Hint("왼쪽 단추", "한 글자씩 외치기", "마우스 휙", "돌아보기"); Snd("hwak", .4f, .9f); yield return SpinTo(0);
        }
    }
    IEnumerator SpinTo(float to) { close = 1; var from = My.m.p; var stand = to == 0 || !third ? Spot : Spot + new Vector2(-.35f, .85f); if (to != 0) { My.a.Off(); My.a.Face(0); } float a = lookY, d = Mathf.DeltaAngle(a * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad; for (float t = 0; t < .20f; t += Time.deltaTime) { lookY = a + d * Mathf.SmoothStep(0, 1, t / .20f); lookP = Mathf.MoveTowards(lookP, 0, Time.deltaTime * 5); My.m.yaw = -lookY; My.m.p = Vector2.Lerp(from, stand, t / .20f); Frame(to == 0 ? 5 : 6, false); yield return null; } lookY = to; My.m.yaw = -to; My.m.p = stand; }
    // 나무에 이마 대고 두 손으로 눈 가림
    void Cover() { if (third) { close = .55f; lookP = 0; My.m.yaw = 0; if (My.a.want < 1) { My.a.Go(Hide_, 4, .7f); My.a.Face(1); } return; } lookP = -.10f; var e = EyeAt; var f = F3(Ahead); var r = F3(Right_); float b = said > 0 ? Mathf.Clamp01(beatAt / .055f) * .006f : 0; for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; (i == 0 ? son : left).Palm(W(e + f * (.21f + b) + r * s * .085f - up_ * (.045f + .008f * Mathf.Sin(Time.time * 2))), stage.TransformDirection((up_ - r * s * .42f).normalized), stage.TransformDirection(-f), Son.Cup); } }
    Kid Under() { Kid best = null; float b = 9; var e = AimFrom; var sight = AimDir; foreach (var k in kid) { if (k == My || Chained(k)) continue; var d = new Vector3(k.m.p.x, .75f, k.m.p.y) - e; float q = d.magnitude, a = Vector3.Angle(d, sight); if (a < Mathf.Max(third ? 6 : 4, Mathf.Atan(.34f / q) * Mathf.Rad2Deg) && a < b) { b = a; best = k; } } return best; }
    void Aimed() { var e = EyeAt; if (third) { var u = Under(); var d = (u != null ? new Vector3(u.m.p.x, .85f, u.m.p.y) : AimFrom + AimDir * 7) - e; My.m.yaw = Mathf.Atan2(d.z, d.x); son.Put(W(e + d.normalized * .55f + up_ * .10f), Vector3.up, Son.Point, 0, 0); hud.Tag("내가 술래", u != null ? u.name + "?" : "누가 움직이나"); return; } left.Hide(); var at = e + Sight * .56f - up_ * .035f; son.Put(W(at), stage.TransformDirection(Sight), Son.Point, -20, 4, Son.Point); }
    IEnumerator Hunt()
    {
        Snd("chal", 1, 1.05f); cam.Shake(.5f); Rumble(.8f, .2f); Tell(hitter, "끊었다! 튀어!", "메롱! 도망가!"); hud.Big("잡아!", .9f, Gold); phase = "쫓기"; hud.Tag("한 명만 잡아!", "내가 술래"); talk.Hint("W", "뛰기", "마우스", "방향"); foreach (var k in kid) { if (k == My) continue; k.set = false; if (k.m.down) Up(k); k.a.Off(); k.m.one = false; k.m.sway = .20f; k.m.calm = 3; k.clock = Mathf.Lerp(.42f, .14f, k.skill) * R(.8f, 1.5f); } StartCoroutine(Spun());
        for (float t = 0; t < 7; t += Time.deltaTime) { Frame(4, false); foreach (var k in kid) { if (k == My || safe[k.id]) continue; if (k.m.p.x < 0) { safe[k.id] = true; Shout(k, "살았다!", "아싸!"); continue; } var d = k.m.p - My.m.p; if (d.magnitude < .80f && Vector2.Dot(d.normalized, Front) > .4f) { next = k; Snd("chal", 1, 1.2f); chop = 1; hud.Big("잡았다!", 1, Gold); k.a.Face(3); } } if (next != null || kid.All(k => k == My || safe[k.id])) break; yield return null; }
    }
    IEnumerator Spun() { close = 1; My.a.Off(); My.a.Face(6); float a = lookY; for (float t = 0; t < .16f; t += Time.deltaTime) { lookY = Mathf.Lerp(a, a + Mathf.PI, t / .16f); yield return null; } }

    float camY => AimFrom.y;
    // ── 시험 손 ──
    float bt, bh; Vector2 bseen, blag;
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = false; Vector2 Look(float want, float k = .25f) { float d = Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, want * Mathf.Rad2Deg) * Mathf.Deg2Rad; return new Vector2(Mathf.Clamp(d / (2.6f * .0004f) * k, -120, 120), 0); }
        var g = Goal_(My.m.p); var to = g - My.m.p; if (phase == "가기") { float stop = 10 - Mathf.Lerp(4.5f, 1.6f, skill); if (said < stop && to.magnitude > .7f) { Press(to.normalized); } mv = Look(Mathf.Atan2(-to.y, to.x)); if (to.magnitude < .9f) mv = new Vector2(0, -90); }
        else if (phase == "얼음") { bt -= Time.deltaTime; if (bt <= 0) { bt = Mathf.Lerp(.24f, .10f, skill); bseen = -(blag * Mathf.Lerp(2.6f, 3.6f, skill) + My.m.leanV * Mathf.Lerp(.6f, .9f, skill)) * R(Mathf.Lerp(.3f, .85f, skill), Mathf.Lerp(1.7f, 1.15f, skill)) + new Vector2(Bell(), Bell()) * Mathf.Lerp(.07f, .01f, skill); bseen /= 7.5f * .0004f; bh = 6; blag = My.m.lean; } if (bh-- > 0) mv = new Vector2(Vector2.Dot(bseen, Right_), Vector2.Dot(bseen, Ahead)) / 6; }
        else if (phase == "도망") { mv = Look(Mathf.PI, .3f); Press(new Vector2(-1, 0)); }
        else if (phase == "쫓기") { Kid b = null; foreach (var k in kid) if (k != My && !safe[k.id] && (b == null || (k.m.p - My.m.p).magnitude < (b.m.p - My.m.p).magnitude)) b = k; if (b != null) { var d = b.m.p + b.m.v * .15f - My.m.p; mv = Look(Mathf.Atan2(-d.y, d.x), .3f); Press(d.normalized); } }
        else if (phase == "외치기") { bt -= Time.deltaTime; if (said < 10) { press = bt < 0; if (bt < -.03f) bt = said < 5 ? .2f : Mathf.Lerp(.16f, .07f, skill); } else mv = new Vector2(120, 0); }
        else if (phase == "찾기") { Kid b = null; foreach (var k in kid) if (k != My && !Chained(k) && (b == null || peak[k.id] > peak[b.id])) b = k; if (b != null && peak[b.id] > Mathf.Lerp(.22f, .38f, skill)) { var d = b.m.p - My.m.p; float a = Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg); mv = Look(Mathf.Atan2(-d.y, d.x)); mv.y = Mathf.Clamp((third ? Mathf.DeltaAngle(0, (Mathf.Atan2(.75f - camY, d.magnitude + 2) + .20f) / .75f * Mathf.Rad2Deg) * Mathf.Deg2Rad - lookP : Mathf.Atan2(.75f - EyeAt.y, d.magnitude) - lookP) / (2.2f * .0004f) * .25f, -60, 60); press = Mathf.Abs(a) < 2 && Mathf.Repeat(t, .3f) < .1f; } else if (t > 2.6f) kS = true; }
        else if (phase == "잡힘") press = Mathf.Repeat(t, 1.6f) < .05f;
    }
}
