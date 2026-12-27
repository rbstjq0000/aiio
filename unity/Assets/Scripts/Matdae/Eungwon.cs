using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 응원 겨루기. 내가 청군 응원단장. 삼삼칠 박수, 응원 술 율동, 파도타기를 덕배랑 번갈아 하고 함성이 큰 쪽이 이김
// 박수는 북소리에 맞춰 누름. 덕배 차례에는 쉬는 박자에 우우 하고 야유를 넣으면 백군이 헷갈림. 박자를 놓치면 오히려 박수 쳐 준 꼴
public class Eungwon : Undong
{
    public static float hard = .3f; const float X0 = -7.0f, X1 = 7.0f, Yl = -10.35f; static readonly int[] Pat = { 1, 1, 1, 0, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 0 };
    protected override string[] Hello => new[] { "우리 응원석이 더 시끄러워. 귀 막아라.", "응원단장은 목소리 큰 사람이 하는 거야. 나처럼." }; protected override string[] Again => new[] { "우리 애들 물 마시러 가서 그래. 다시 해.", "목 안 쉬었지? 또 하자." };
    protected override int Goal => 1; protected override Vector3 Behind => new Vector3(3, 1.5f, -.2f);
    static readonly Acting.Pose Lead = new Acting.Pose().Hip(0, -.05f, 0, 3).Back(2, 0, 0, 3, 0, 0).Head(-4).Hand(.26f, .92f, .24f, -.26f, .92f, .24f).Elbow(1.1f, 1.1f, .4f, .4f).Foot(.09f, 0, .02f, -.09f, 0, .02f).Tip(0, 0, 16, -16), LeadDn = new Acting.Pose().Hip(0, -.12f, 0, 6).Back(4, 0, 0, 5, 0, 0).Head(-8).Hand(.26f, .92f, .24f, -.26f, .92f, .24f).Elbow(1.1f, 1.1f, .4f, .4f).Foot(.09f, 0, .02f, -.09f, 0, .02f).Tip(0, 0, 16, -16), Buk = new Acting.Pose().Hip(0, -.05f, .03f, 9).Back(7, 0, 0, 6, 0, 0).Head(-4).Hand(.24f, .82f, .32f, -.24f, .82f, .32f).Elbow(1.1f, 1.1f, .5f, .5f).Foot(.08f, 0, -.05f, -.08f, 0, .07f).Tip(8, 0, 10, -10);
    static AudioClip Many(int k) => Sfx.New("응원 박수" + k, .22f, (t, r) => { float n = (float)r.NextDouble() * 2 - 1, e = 0; for (int i = 0; i < 9; i++) { float a = .004f + .0075f * i * (1 + .2f * ((i * 7 + k * 3) % 5)); if (t > a) e += Mathf.Exp(-(t - a) * 95) * (i < 4 ? 1 : .6f); } return n * e * .40f; }); static AudioClip Woo => Sfx.New("응원 야유", .9f, (t, r) => { float y = 0; for (int i = 0; i < 7; i++) { float f = 205 + 21 * i + 24 * Mathf.Sin(t * 3 + i) - 60 * t; y += Mathf.Sin(6.2832f * f * t + .5f * Mathf.Sin(6.2832f * f * 2 * t)); } return y / 7 * .7f * Mathf.Clamp01(t * 9) * Mathf.Clamp01((.9f - t) * 4); }); static AudioClip Swish => Sfx.New("응원 술 사락", .24f, (t, r) => ((float)r.NextDouble() * 2 - 1) * .42f * Mathf.Sin(Mathf.PI * Mathf.Min(1, t / .24f)) * (.5f + .5f * Mathf.Sin(t * 460)));

    float us, them, beatT, rate, mult, clapT, clapT2, hitQ, swX, swK, swGood, say, clock; int slot, stage_; bool live, mine; readonly float[] vol = new float[2]; readonly HashSet<int> done = new HashSet<int>(); Vector2 arm, armV, his, hisTo; readonly Hwik hw = new Hwik(); Vector2 dirW = Vector2.up; readonly List<(Transform p, Kid k, int h)> pom = new List<(Transform, Kid, int)>(); Transform[] sticks = new Transform[4]; readonly float[] buk = new float[2]; int perfect, good, miss, heckle, bad, moves; float waves;
    static readonly string[] Way4 = { "위", "오른쪽", "아래", "왼쪽" }; static readonly Vector2[] V4 = { Vector2.up, Vector2.right, Vector2.down, Vector2.left };

    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); phase = "모임"; talk.Hint(); Fresh_(); us = them = 0; perfect = good = miss = heckle = bad = moves = 0; waves = 0; live = false; say = 0; clock = 0; vol[0] = vol[1] = .15f; arm = his = hisTo = Vector2.zero; clapT = clapT2 = 9; pom.Clear(); hw.Clear(); mine = true;
        void At(int i, float x, float y) { kid[i].m.Stand(new Vector2(x, y), -Mathf.PI / 2); kid[i].want = Vector2.zero; kid[i].set = true; } At(0, X0, Yl); At(3, X0 - 1.25f, Yl - .35f); At(6, X0 + 1.25f, Yl - .35f); At(7, -9.0f, -10.72f); At(2, X0 + 2.6f, Yl + .1f); At(1, X1, Yl); At(4, X1 - 1.25f, Yl - .35f); At(8, X1 + 1.25f, Yl - .35f); At(5, 9.0f, -10.72f); At(9, X1 - 2.6f, Yl + .1f);
        foreach (int i in new[] { 0, 3, 6, 1, 4, 8 }) for (int h = 0; h < 2; h++) pom.Add((Prop(Blue(i) ? "pomA" : "pomB", Vector3.zero, R(0, 360)), kid[i], h)); for (int i = 0; i < 4; i++) sticks[i] = Prop("stick", Vector3.zero); SamAt(new Vector2(0, -9.2f), new Vector2(0, -1)); foreach (var k in kid) k.a.Go(k.id == 7 || k.id == 5 ? Buk : Lead); for (int i = 0; i < 3; i++) Body(.05f); Eye(true); cam.Cut(); See_(.02f, true); hud.Tag("응원 겨루기", "함성이 더 큰 쪽이 이김"); gwan.led = true; Sam("양쪽 응원단장 앞으로!", "먼저 청군부터 해 봐라."); yield return Run(1.7f); live = true;
        // 하나, 삼삼칠
        yield return Title("삼삼칠 박수"); yield return Clap337(0, 1); yield return Clap337(1, 1); yield return Title("응원 술 흔들기"); yield return Dance(); yield return Clap337(1, 2); yield return Title("파도타기"); yield return Wave_(); yield return His_wave();
        live = false; bool win = us >= them; score[win ? 0 : 1] = 1; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {us:0}:{them:0}, 딱 {perfect} 비슷 {good} 놓침 {miss} 술 {moves}/8 파도 {waves:0.0}/3 야유 {heckle} 헛야유 {bad}"; phase = "겨룸"; talk.Hint(); hud.Cards(null); hud.Tag($"우리 {us:0}, 백군 {them:0}", "어디가 더 컸나"); Sam("자, 양쪽 다 같이 소리 질러!"); gwan.Up(0, Mathf.Clamp01(.45f + us / 90), 3); gwan.Up(1, Mathf.Clamp01(.45f + them / 90), 3); Shout(Deok, "백군 이겨라아아!"); StartCoroutine(After(.2f, () => Shout(My, "청군 이겨라아아!"))); yield return Run(2.4f); Play(Whistle, .5f);
        yield return Team(win, win ? "청군이 더 크다!" : "백군이 더 크다", win ? new[] { "너네 쪽엔 스피커 숨겼지?", "우리 일 학년들이 목소리가 작아서 그래.", "나 목 쉬었어. 어제부터." } : new[] { "봐, 응원석도 나를 좋아한다니까.", "너네는 박수가 왜 그렇게 따로따로야?", "우리 파도 봤어? 진짜 바다 같았지?" });
    }
    protected override void Wipe() { foreach (var k in kid) k.set = false; hud.Cards(null); hud.low = false; pom.Clear(); base.Wipe(); }
    IEnumerator Title(string s) { phase = s; hud.Cards(null); talk.Hint(); hud.Big(s, 1.0f, Cream); Play(Whistle, .35f); yield return Run(1.25f); }
    IEnumerator Run(float sec) { for (float t = 0; t < sec; t += Time.deltaTime) { stroke = Pad.Stroke(); Step_(Time.deltaTime); yield return null; } }

    // ── 삼삼칠 ── side 0이면 내가 치고, 1이면 덕배가 치고 나는 야유. 한 칸이 반 박자
    IEnumerator Clap337(int side, int round)
    {
        mine = side == 0; phase = mine ? "박수" : "덕배 박수"; stage_ = 0; rate = (mine ? 2.75f : 2.9f) + .5f * hard + (round - 1) * .4f; mult = 1; if (mine) talk.Hint("왼쪽 단추", "북소리에 맞춰 박수", "W", "더 빨리(소리 커짐)"); else talk.Hint("왼쪽 단추", "쉬는 박자에 우우"); if (!mine) { Tell(Deok, round == 1 ? "백군 박수 시작!" : "이번엔 더 크게! 하나, 둘!"); }
        beatT = -4; slot = -5; done.Clear(); gwan.rate = 0; int cyc = 2, end = 16 * cyc; float heckled = 0; while (beatT < end)
        {
            float dt = Time.deltaTime; stroke = Pad.Stroke(); beatT += dt * rate; int now = Mathf.FloorToInt(beatT); bool cue = beatT < 0; if (now != slot) { slot = now; if (slot >= 0 && slot < end) { bool hit = Pat[slot % 16] == 1; if (hit) { Drum_(side); if (!mine) His_(slot); } if (slot % 16 == 0 && mine && slot > 0) { rate += .22f; hud.Big("더 빨리!", .5f, Gold); } if (!hit && mine) Shout(R(0, 1) < .5f ? kid[3] : kid[2], slot % 16 == 15 ? "청군 이겨라!" : "이겨라!"); } else if (cue) { Play(Whistle, .22f, 1.2f); if (slot >= -4) hud.Big((-slot).ToString(), .28f, Cream); } }
            // 치기
            if (mine && Down(Key.W) && mult < 1.55f) { rate *= 1.10f; mult += .14f; hud.Big("더 빨리!", .4f, Gold); } if (MouseHit && beatT > -.4f && beatT < end) Hit(side, ref heckled); if (mine) for (int i = Mathf.Max(0, slot - 1); i <= slot && i < end; i++) if (Pat[i % 16] == 1 && !done.Contains(i) && (beatT - i) / rate > .155f) { done.Add(i); miss++; us = Mathf.Max(0, us - .35f); vol[0] = Mathf.Max(.1f, vol[0] - .16f); if (Random.value < .3f && say < 0) { say = 3; Shout(kid[6], "어? 박자 놓쳤다!"); } }
            int grp = slot % 16 < 4 ? 0 : slot % 16 < 8 ? 1 : 2; hud.Cards(new[] { "삼", "삼", "칠" }, cue ? -1 : grp); Step_(dt); yield return null;
        }
        hud.Cards(null); gwan.clap[side] = 0; gwan.Up(side, .35f + .6f * vol[side], 1.4f); if (!mine && heckled > 2) Tell(Deok, "야! 우리 할 때 떠들지 마!", "누구야! 누가 자꾸 우우 해!"); yield return Run(.9f);
    }
    void Hit(int side, ref float heckled)
    {
        float at = beatT - .02f * rate; int n = Mathf.RoundToInt(at); float off = Mathf.Abs(at - n) / rate; bool on = n >= 0 && Pat[n % 16] == 1; if (mine)
        {
            clapT = 0; Sfx.Play(ear, Clap(Random.Range(0, 3)), .7f, R(.95f, 1.05f)); if (!on || done.Contains(n)) { us = Mathf.Max(0, us - .3f); vol[0] = Mathf.Max(.1f, vol[0] - .10f); if (!on && say < 0) { say = 3; Shout(kid[2], "거긴 쉬는 데거든?"); } return; } done.Add(n); if (off < .062f) { perfect++; us += 1.0f * mult; vol[0] = Mathf.Min(1, vol[0] + .10f); hitQ = 1; Rumble(.35f, .04f); Sfx.Play(ear, Many(n % 3), .75f); cam.Punch(.08f); if (n % 16 == 14) { hud.Big("딱 맞았다!", .5f, Gold); gwan.Up(0, .7f, .7f); } } else if (off < .135f) { good++; us += .55f * mult; vol[0] = Mathf.Min(1, vol[0] + .03f); hitQ = .5f; Sfx.Play(ear, Many(n % 3), .45f, .94f); } else { miss++; vol[0] = Mathf.Max(.1f, vol[0] - .08f); }
        }
        else { if (done.Contains(1000 + n)) return; done.Add(1000 + n); if (n >= 0 && !on && off < .16f) { heckle++; heckled++; them = Mathf.Max(0, them - 1.3f); vol[1] = Mathf.Max(.1f, vol[1] - .22f); Sfx.Play(ear, Woo, .7f, R(.95f, 1.1f)); gwan.Up(0, .5f, .6f); hud.Big("우우우!", .45f, Gold); Rumble(.4f, .06f); hisMiss = 3; } else if (n >= 0) { bad++; them += .5f; Sfx.Play(ear, Clap(1), .6f); hud.Big("박수 쳐 줬다", .45f, Pale); } }
    }
    int hisMiss; void His_(int n) { float s = Mathf.Lerp(.60f, .95f, Mathf.Clamp01(.1f + hard * .9f)) - (hisMiss > 0 ? .30f : 0); hisMiss--; bool ok = Random.value < s; clapT2 = 0; if (ok) { them += 1.2f; vol[1] = Mathf.Min(1, vol[1] + .08f); Sfx.Play(ear, Many(n % 3), .55f, .97f); } else { vol[1] = Mathf.Max(.1f, vol[1] - .12f); Sfx.Play(ear, Clap(n % 3), .35f, .8f); } }
    void Drum_(int side) { buk[side] = 0; Play(Drum, .55f, side == 0 ? 1.06f : .96f); }

    // ── 술 흔들기 ── 카드에 나온 쪽으로 박자에 맞춰 휙. 둘 옆 애들이 한 박자 늦게 따라 함
    IEnumerator Dance()
    {
        mine = true; phase = "술"; stage_ = 1; rate = 1.12f + .38f * hard; talk.Hint("마우스 휙", "카드에 나온 쪽으로"); var seq = new int[8]; for (int i = 0; i < 8; i++) do seq[i] = Random.Range(0, 4); while (i > 0 && seq[i] == seq[i - 1]); beatT = -3; slot = -4; int at = 0; bool did = false; hw.Clear(); while (beatT < 8.4f)
        {
            float dt = Time.deltaTime; stroke = Pad.Stroke(); beatT += dt * rate; int now = Mathf.FloorToInt(beatT); if (now != slot) { slot = now; if (slot >= 0 && slot < 8) { Drum_(0); clapT = 9; } else if (slot < 0) { Play(Whistle, .22f, 1.2f); hud.Big((-slot).ToString(), .4f, Cream); } }
            if (at < 8 && stroke.sqrMagnitude > 1e-8f || hw.Going) { var way = hw.Going ? dirW : stroke.normalized; if (!hw.Going) dirW = way; if (hw.Step(stroke, way, Real.Dt) && at < 8) { int w = Enumerable.Range(0, 4).OrderByDescending(i => Vector2.Dot(V4[i], dirW)).First(); float off = (beatT - at) / rate; Sfx.Play(ear, Swish, .6f, R(.9f, 1.1f)); armV += V4[w] * 2.2f; if (off > -.30f) { if (w == seq[at]) { float q = Mathf.Abs(off) < .13f ? 1 : .6f; moves++; us += 3.2f * q; vol[0] = Mathf.Min(1, vol[0] + .14f * q); gwan.Up(0, .35f + .4f * q, .45f); gwan.Wave(0, X0 + V4[w].x * 6, q * .8f); Rumble(.4f, .05f); cam.Punch(.12f); hud.Big(q == 1 ? "착!" : "살짝 늦음", .35f, q == 1 ? Gold : Cream); hisTo = V4[w]; } else { vol[0] = Mathf.Max(.1f, vol[0] - .15f); hud.Big("반대쪽", .4f, Pale); if (say < 0) { say = 3; Shout(kid[3], "어, 어느 쪽이야!"); } } at++; } } }
            if (at < 8 && (beatT - at) / rate > .36f) { at++; miss++; vol[0] = Mathf.Max(.1f, vol[0] - .12f); } int b0 = at < 4 ? 0 : 4; cardNow = at < 8 ? seq[at] : -1; hud.Cards(at >= 8 ? null : Enumerable.Range(b0, 4).Select(i => Way4[seq[i]]).ToArray(), at - b0, i => b0 + i < at ? 2 : b0 + i == at ? 1 : 0); Step_(dt); yield return null;
        }
        hud.Cards(null); gwan.Wave(0, 0, 0); gwan.Up(0, .4f + .5f * vol[0], 1.2f); yield return Run(.8f); hisTo = Vector2.zero;
    }

    // ── 파도 ── 손으로 응원석을 끝에서 끝까지 고르게 쓸기. 너무 빠르거나 멈추면 파도가 꺼짐
    IEnumerator Wave_()
    {
        mine = true; phase = "파도"; stage_ = 2; talk.Hint("마우스", "끝에서 끝까지 고르게 쓸기"); swX = -16.8f; hud.Big("왼쪽 끝부터!", .8f, Cream); float dirX = 1; for (int s = 0; s < 3; s++)
        {
            float t = 0, sum = 0, w = 0; swK = 0; float goal = dirX > 0 ? -1.9f : -16.8f; while (t < 5.5f)
            {
                float dt = Time.deltaTime; stroke = Pad.Stroke(); t += dt; var c = cam.transform; var at = W(new Vector3(swX, 1.2f, -13.4f)); var d = Ttara.On(c.position, c.rotation, cam.GetComponentInChildren<Camera>().fieldOfView, at, stage.forward, stroke, 1.3f); float dx = stage.InverseTransformDirection(d).x; float was = swX; swX = Mathf.Clamp(swX + dx, -17, -1.7f); float v = (swX - was) * dirX / Mathf.Max(dt, .002f); swV = Mathf.Lerp(swV, v, 1 - Mathf.Exp(-9 * dt)); bool even = swV > 4.2f && swV < 12.5f; swK = Mathf.MoveTowards(swK, even ? 1 : swV > 12.5f ? .1f : .0f, dt * (even ? 2.6f : swV > 12.5f ? 3.0f : 1.6f)); if (swV > .5f) { sum += swK * Mathf.Max(0, swX - was) * (dirX > 0 ? 1 : 0) + swK * Mathf.Max(0, was - swX) * (dirX > 0 ? 0 : 1); w += Mathf.Abs(swX - was); }
                vol[0] = Mathf.Lerp(vol[0], .3f + .7f * swK, dt * 4); gwan.Wave(0, swX, swK); if (swK > .5f && Random.value < dt * 7) { Shout(kid[Random.value < .5f ? 3 : 6], "우와아"); } if (swV > 13.5f && say < 0) { say = 2.2f; hud.Big("너무 빨라", .5f, Pale); } arm = Vector2.Lerp(arm, new Vector2(Mathf.Clamp((swX - X0) * Ri_().x / 9, -.75f, .75f), .22f), 1 - Mathf.Exp(-14 * dt)); Step_(dt); if ((goal - swX) * dirX < .5f) break; yield return null;
            }
            float q = Mathf.Clamp01(sum / 14f); waves += q; us += 9 * q; gwan.Up(0, .3f + .6f * q, .7f); Play(Drum, .5f); if (q > .72f) { hud.Big("파도다!", .6f, Gold); Rumble(.5f, .1f); } else hud.Big(q > .4f ? "조금 끊겼다" : "파도가 꺼졌다", .6f, Pale); dirX = -dirX; for (float x = 0; x < .35f; x += Time.deltaTime) { stroke = Vector2.zero; swK = Mathf.MoveTowards(swK, 0, Time.deltaTime * 4); gwan.Wave(0, swX, swK); Step_(Time.deltaTime); yield return null; } if (s < 2) hud.Big(dirX > 0 ? "다시 저쪽으로!" : "이번엔 반대로!", .6f, Cream);
        }
        gwan.Wave(0, 0, 0); yield return Run(.6f);
    } float swV;
    IEnumerator His_wave()
    {
        mine = false; phase = "덕배 파도"; talk.Hint(); stage_ = 2; Tell(Deok, "우리는 더 높은 파도다!", "백군 파도 간다!"); yield return Run(.7f); float s = Mathf.Clamp01(.15f + hard * .85f); for (int i = 0; i < 2; i++) { float k = Mathf.Clamp01(R(.45f, .75f) + .35f * s), x = 0; while (x < 1) { x += Time.deltaTime / 1.35f; float u = i == 0 ? x : 1 - x; hisTo = new Vector2((u - .5f) * 1.3f * (i >= 0 ? -1 : 1), .22f); vol[1] = Mathf.Lerp(vol[1], .3f + .7f * k, Time.deltaTime * 4); gwan.Wave(1, Mathf.Lerp(1.9f, 16.8f, u), k); stroke = Pad.Stroke(); Step_(Time.deltaTime); yield return null; } them += 13.5f * k; Play(Drum, .4f, .95f); } gwan.Wave(1, 0, 0); hisTo = Vector2.zero; yield return Run(.6f);
    }

    // ── 몸 ──
    Vector2 Ri_() => -Turn90(Dir(-Mathf.PI / 2));
    void Step_(float dt)
    {
        clock += dt; say -= dt; clapT += dt; clapT2 += dt; buk[0] += dt; buk[1] += dt; for (int i = 0; i < 2; i++) { bool on = live && phase != "" && (stage_ == 0) == true && (mine ? i == 0 : i == 1); gwan.clap[i] = on && beatT > -1 ? .35f + .65f * vol[i] : 0; gwan.base_[i] = live ? .06f + .22f * vol[i] * ((mine ? 0 : 1) == i ? 1 : .3f) : .05f; } if (stage_ == 0 && beatT > -1) gwan.beat = beatT; else gwan.beat += dt * 1.9f;
        // 내 두 손은 늘 마우스를 따라감
        if (phase != "파도") { var c = cam.transform; var d = Ttara.On(c.position, c.rotation, cam.GetComponentInChildren<Camera>().fieldOfView, W(new Vector3(X0, 1.0f, Yl - .25f)), stage.forward, stroke, .9f); var s = stage.InverseTransformDirection(d); arm += new Vector2(s.x * Ri_().x, s.y); armV += -arm * 60 * dt; armV *= Mathf.Exp(-11 * dt); arm += armV * dt; arm = Vector2.ClampMagnitude(arm, .52f); } his = Vector2.Lerp(his, hisTo * (stage_ == 1 ? .45f : 1), 1 - Mathf.Exp(-9 * dt)); Body(dt); See_(dt); if (live) hud.Tag($"우리 {us:0}, 백군 {them:0}", mine ? "청군 차례" : "백군 차례");
    }
    Vector2 echo_; void Body(float dt)
    {
        echo_ = Vector2.Lerp(echo_, arm, 1 - Mathf.Exp(-7 * dt)); foreach (var k in kid)
        {
            bool b = Blue(k), drum = k.id == 7 || k.id == 5, lead = k.id == 0 || k.id == 1; int t = b ? 0 : 1; k.m.v = Vector2.zero; bool turn = live && (mine ? t == 0 : t == 1); float cl = b ? clapT : clapT2, u = Mathf.Clamp01(cl / .16f); bool down = turn && stage_ == 0 && cl < .10f || stage_ == 1 && turn && buk[t] < .12f; if (!drum) { k.a.Go(down ? LeadDn : Lead, 7, .55f); k.a.Face(turn ? lead ? 6 : 2 : 0); }
            var a = b ? k.id == 0 ? arm : echo_ : his * (lead ? 1 : .85f); float open = stage_ == 0 && turn ? Mathf.Lerp(.035f, .24f, Mathf.SmoothStep(0, 1, (cl - .03f) / .16f)) : .20f; var o = k.m.p; float hy = (stage_ == 0 ? .92f : .98f) * k.scale / My.scale; Vector3 H(int h) => new Vector3(o.x + Ri_().x * ((h == 0 ? open : -open) + a.x), hy + a.y + (stage_ == 0 ? .05f * (1 - u) : 0), o.y - .31f + .06f * a.magnitude);
            if (drum) { float w = buk[t]; k.a.Go(Buk, 5, .7f); int h0 = Mathf.Max(0, slot) % 2; for (int h = 0; h < 2; h++) { float x = h == h0 ? w < .05f ? 1 - w / .05f : w < .26f ? (w - .05f) / .21f : 1 : 1; var at = W(new Vector3(o.x + Ri_().x * (h == 0 ? .13f : -.13f), .80f + .16f * x, o.y - .27f + .04f * x)); if (h == 0) k.a.reach = at; else k.a.reach2 = at; var st = sticks[t * 2 + h]; var hb = Hand_(k, h); st.position = hb.position; st.rotation = Quaternion.LookRotation(stage.TransformDirection(Vector3.right), stage.TransformDirection(new Vector3(Ri_().x * (h == 0 ? -.10f : .10f), .25f + .75f * x, -1).normalized)); } k.a.reachW = k.a.reachW2 = 1; if (turn) k.a.Face(6); }
            else { k.a.reach = W(H(0)); k.a.reach2 = W(H(1)); k.a.reachW = k.a.reachW2 = 1; }
            Pose(k, dt);
        }
        foreach (var (p, k, h) in pom) { var hb = Hand_(k, h); var a = k.id == 0 ? armV : Vector2.zero; p.position = hb.position + (hb.position - k.a.transform.position - Vector3.up * .85f).normalized * .05f; p.rotation = Quaternion.Slerp(p.rotation, Quaternion.Euler(a.y * -40 + 14 * Mathf.Sin(clock * 9 + h), h * 70 + k.id * 40, a.x * 40), dt * 12); float s = 1 + .10f * Mathf.Clamp01(1 - (Blue(k) ? clapT : clapT2) / .15f); p.localScale = new Vector3(s, 2 - s, s); }
    }
    readonly Dictionary<int, Transform> hb_ = new Dictionary<int, Transform>(); Transform Hand_(Kid k, int h) { int q = k.id * 2 + h; if (!hb_.TryGetValue(q, out var t)) { foreach (var x in k.a.GetComponentsInChildren<Transform>()) if (x.name == (h == 0 ? "HandR" : "HandL")) t = x; hb_[q] = t; } return t; }
    void See_(float dt, bool cut = false) { cam.clear = true; float x = mine ? X0 : X1; if (phase == "파도") Glide(new Vector3(-9.3f, 3.15f, -3.6f), new Vector3(-9.3f, 1.05f, -13.2f), 57, .7f, cut); else if (phase == "덕배 파도") Glide(new Vector3(9.3f, 3.15f, -3.6f), new Vector3(9.3f, 1.05f, -13.2f), 57, .7f, cut); else if (phase == "겨룸") Glide(new Vector3(0, 4.0f, -1.8f), new Vector3(0, .9f, -13), 62, .8f, cut); else if (mine) Glide(new Vector3(x + .75f, 1.95f, Yl + 3.0f), new Vector3(x + .1f, .98f, Yl - 2.2f), 50, .6f, cut); else Glide(new Vector3(x - 1.3f, 1.95f, Yl + 3.3f), new Vector3(x + .1f, .98f, Yl - 2.2f), 50, .6f, cut); }

    int botAt = -99; float botOff; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = false; press = false; if (!live) return; float dt = Mathf.Max(.004f, Time.deltaTime); if (phase == "박수" || phase == "덕배 박수") { int n = Mathf.FloorToInt(beatT + .5f); if (n != botAt && n >= 0 && n < 32) { bool on = Pat[n % 16] == 1; float ph = (beatT - n) / rate; if (botOff == 0) botOff = Mathf.Clamp(Bell() * Mathf.Lerp(.15f, .035f, skill) + .02f, -.12f, .12f); if (on == (phase == "박수") && ph > botOff) { press = true; botAt = n; botOff = 0; } else if (on != (phase == "박수")) { botAt = n; } } }
        else if (phase == "술") { int n = Mathf.RoundToInt(beatT); float ph = (beatT - n) / rate; var c = botSeq(); if (n >= 0 && n < 8 && ph > -.06f && ph < .06f && c >= 0) { int w = Random.value < .0f ? 0 : c; mv = V4[w] * 2.8f * dt / .0004f; } } else if (phase == "파도") { float px = 1; var c = cam.transform; float z = 10, k = 2 * Mathf.Tan(28.5f * Mathf.Deg2Rad) / 1080 * z * 1.3f; float want = 7.5f * (1 + (1 - skill) * .9f * Mathf.Sin(clock * 5)); float side = waveDir(); mv.x = side * px * want * dt / k * Mathf.Sign(Vector3.Dot(c.right, stage.right)); }
    }
    int botSeq() { return cardNow; } int cardNow = -1; int wd = 1; float waveDir() { if (swX > -2.3f) wd = -1; else if (swX < -16.4f) wd = 1; return wd; }
}
