using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 세 글자 끝말잇기. 넷이 둘러앉아 박자를 탐. 낱말 세 글자, 그다음 다 같이 쿵 쿵 짝. 갈수록 빨라짐. 세 번 틀린 애가 딱밤
// 내 차례: 마우스 좌우로 낱말 카드를 고르고 박자에 맞춰 세 번 누름. 이을 말이 적은 낱말을 고르면 다음 애가 막힘
// 남의 차례: 쿵 쿵 짝을 같이 누르면 흥이 차고, 흥이 다 차면 틀린 카드가 하나 지워짐. 없는 말을 우기는 것 같으면 R로 따짐
public class Kkeut : Ddwi
{
    public static float hard = .3f; const float Rs = .92f; const int Lives = 3, N = 4; protected override string[] Hello => new[] { "세 글자 끝말잇기 하자. 다 모여 봐.", "끝말잇기 할래? 세 글자로만." }; protected override string[] Again => new[] { "끝말잇기 또 할래? 이번엔 안 틀려.", "모여 봐, 끝말잇기. 지면 딱밤이다." }; protected override Vector2 Yard => new Vector2(0, 0);
    static AudioClip Kung => Sfx.New("끝말 쿵", .16f, (t, r) => Mathf.Sin(6.2832f * (128 * t - 190 * t * t)) * .85f * Mathf.Exp(-t * 30) + ((float)r.NextDouble() - .5f) * .35f * Mathf.Exp(-t * 95)); static AudioClip Jjak => Sfx.New("끝말 짝", .15f, (t, r) => ((float)r.NextDouble() - .5f) * (1.5f * Mathf.Exp(-t * 88) + .7f * Mathf.Exp(-Mathf.Abs(t - .011f) * 200)) + Mathf.Sin(6.2832f * 860 * t) * .10f * Mathf.Exp(-t * 55)); static AudioClip Ttak_ => Sfx.New("딱밤 딱", .12f, (t, r) => Mathf.Sin(6.2832f * (560 * t - 900 * t * t)) * .8f * Mathf.Exp(-t * 52) + ((float)r.NextDouble() - .5f) * 1.1f * Mathf.Exp(-t * 160));
    static readonly Acting.Pose Sit = new Acting.Pose().Hip(0, -.450f, -.10f, -6).Back(12, 0, 0, 10, 0, 0).Head(-6).Hand(.10f, .30f, .24f, -.10f, .30f, .24f).Elbow(1.4f, 1.4f, .3f, .3f).Foot(.02f, 0, .19f, -.02f, 0, .19f).Tip(-4, -4, 12, -12);
    readonly int[] life = new int[N]; readonly HashSet<string> used = new HashSet<string>(); int who; string word = ""; float beat, now, hype, sel; int tick; string[] cards; int[] state; int typed; bool dead, listen; string why = ""; Kid failed; float clapK, kneeK; int good, taps, rights, tricked, called; bool fakeNow, objected; float[] err = new float[3]; readonly float[] tapAt = new float[8]; int tapN;
    Kid Who_ => kid[who]; static float A(int i) => Mathf.PI + i * Mathf.PI / 2; Vector2 Seat(int i) => Dir_(A(i)) * Rs; static Vector2 Dir_(float a) => new Vector2(Mathf.Cos(a), Mathf.Sin(a)); string Nm(Kid k) => k == My ? "나" : k.name; float Win => Mathf.Lerp(.150f, .105f, hard);

    protected override IEnumerator Rounds()
    {
        for (int i = 0; i < 7; i++) leg[i] = new Legs(); Eye(false); used.Clear(); good = taps = rights = tricked = called = 0; hype = 0; phase = "모임"; hud.Tag("세 글자 끝말잇기", "세 번 틀리면 딱밤"); for (int i = 0; i < N; i++) life[i] = Lives; for (int i = 1; i < 7; i++) kid[i].skill = Mathf.Clamp01(new[] { 0, .46f, .56f, .66f }[Mathf.Min(i, 3)] + (hard - .3f) * .85f); Fresh_(); Cam_(true);
        Vector2 Spot(Kid k) => k.id < N ? Seat(k.id) : k.id == 4 ? new Vector2(1.9f, 1.05f) : k.id == 5 ? new Vector2(2.05f, .45f) : new Vector2(1.95f, -.85f); float Yaw_(Kid k) { var d = -Spot(k); return Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg; } yield return Gather(Spot, Yaw_, 3.4f, 7); for (int i = 0; i < N; i++) { kid[i].a.Go(Sit, 3, .8f); Snd("sarak", .12f, Random.Range(.8f, 1.2f)); } for (float t = 0; t < .7f; t += Time.deltaTime) { Still(Time.deltaTime); yield return null; }
        who = Random.Range(0, N); if (who == 0) who = 1; int n = 0; while (life.All(l => l > 0)) { yield return Run(++n); } int lose = System.Array.IndexOf(life, 0); bool win = lose != 0; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); last = $"끝말잇기 꼴찌 {Nm(kid[lose])}, 내 낱말 {rights}, 박자 {good}/{taps}, 따짐 {called}, 속음 {tricked}"; score[win ? 0 : 1] = 1; yield return Bam(kid[lose]); foreach (var k in kid) { k.a.Off(); k.a.reachW = k.a.reachW2 = 0; }
        yield return Finale(win, win ? $"꼴찌는 {Nm(kid[lose])}!" : "내가 꼴찌...", k => k != kid[lose], win ? lose == 1 ? new[] { "아 이마 뜨거워. 누가 세게 때렸어?", "내가 말한 거 진짜 있는 말이라니까!" } : new[] { "크크 이마 빨개졌다.", "국어책 좀 읽어라." } : new[] { "국어 시간에 뭐 했냐?", "딱밤 소리 좋았다. 수박인 줄." });
    }

    // 둘러앉아서 한 번 이어짐. 누가 틀릴 때까지
    IEnumerator Run(int n)
    {
        phase = "시작"; word = ""; dead = false; failed = null; fakeNow = objected = false; beat = Mathf.Lerp(.315f, .270f, hard); now = -4 * beat; tick = -5; typed = 0; cards = null; hud.Cards(null); Lives_(); bool talkOnce = n == 1; if (talkOnce) talk.Hint("왼쪽 단추", "박자에 맞춰 누르기", "마우스 좌우", "낱말 고르기", "R", "그런 말 없어!"); Tell(Who_, n == 1 ? "나부터! 쿵 쿵 짝 하면 시작." : "다시 나부터! 쿵 쿵 짝!"); for (float t = 0; t < 1.1f; t += Time.deltaTime) { Still(Time.deltaTime); yield return null; } int turns = 0; Deal(); while (!dead)
        {
            phase = who == 0 ? "내 차례" : "듣기"; yield return Say_(); if (dead) break; phase = "쿵쿵짝"; int was = who; who = (who + 1) % N; Deal(); yield return Chorus(was); if (dead) break; turns++; beat = Mathf.Max(Mathf.Lerp(.215f, .165f, hard), beat * .972f);
        }
        phase = "틀림"; hud.Cards(null); fakeNow = false; int f = failed.id; life[f]--; Lives_(); Snd("aww", .4f); hud.Big(why, .9f, failed == My ? Pale : Gold); failed.a.Face(3); last = $"{n}번 {turns}바퀴째 {Nm(failed)} {why} ({word}), 남은 목숨 {string.Join(" ", life)}"; for (int i = 0; i < 7; i++) if (kid[i] != failed) kid[i].a.Face(2); var o = kid[f == 1 ? 2 : 1]; if (failed == My) Tell(o, why == "늦었다!" ? "땡! 너무 오래 생각했어." : why == "박자!" ? "박자 안 맞았어. 땡!" : why == "그 말 아니야!" ? "그걸로 시작하는 거 아니잖아!" : why == "했던 말!" ? "그거 아까 했어. 땡!" : why == "있는 말!" ? "있는 말이거든? 땡!" : "그런 말이 어딨어, 땡!"); else Tell(failed, why == "없는 말!" ? failed == Deok ? "우리 할머니는 그런 말 쓰거든?" : "어? 없는 말이야?" : failed == Deok ? "아 생각났었는데!" : "아, 입에서 맴돌았는데."); for (float t = 0; t < 1.7f; t += Time.deltaTime) { Still(Time.deltaTime); yield return null; } who = f; foreach (var k in kid) k.a.Face(0);
    }
    void Lives_() { hud.Tag($"나 {Heart(0)}  덕배 {Heart(1)}  현우 {Heart(2)}  지혜 {Heart(3)}", hype >= 1 ? "흥 다 참!" : $"흥 {(int)(hype * 100)}"); } string Heart(int i) => life[i].ToString();

    // ── 낱말 고르기 ── 차례가 오기 전, 쿵쿵짝 하는 동안 카드가 먼저 보임
    void Deal()
    {
        typed = 0; cards = null; if (who != 0) { hud.Cards(null); return; } var l = new List<(string s, int k)>(); var all = Nammal.Words; if (word == "") { foreach (var s in all.Where(w => !used.Contains(w) && Left(w) > 2).OrderBy(_ => Random.value).Take(4)) l.Add((s, 1)); }
        else
        {
            char e = word[2]; var ok = Nammal.Next(e).Where(w => !used.Contains(w)).OrderBy(_ => Random.value).ToList(); if (ok.Count == 0) ok = Nammal.Next(e).ToList(); var hardest = ok.OrderBy(Left).First(); l.Add((ok[0], 1)); if (ok.Count > 1 && Random.value < Mathf.Lerp(1, .55f, hard)) l.Add((hardest == ok[0] ? ok[1] : hardest, 1)); var old = Nammal.Next(e).Where(w => used.Contains(w)).ToList(); if (old.Count > 0 && Random.value < .6f) l.Add((old[Random.Range(0, old.Count)], 3)); var fk = Nammal.Fakes.Where(w => Nammal.Fits(e, w)).ToList(); if (fk.Count > 0 && Random.value < .55f) l.Add((fk[Random.Range(0, fk.Count)], 4));
            // 헷갈리는 것: 끝 글자가 가운데나 끝에 든 말, 아니면 아무 말
            var near = all.Where(w => !Nammal.Fits(e, w) && (w[1] == e || w[2] == e || w[0] == word[0])).OrderBy(_ => Random.value).ToList(); int q = 0; while (l.Count < 4) { var s = q < near.Count && Random.value < .7f ? near[q++] : all[Random.Range(0, all.Count)]; if (Nammal.Fits(e, s) || l.Any(z => z.s == s)) continue; l.Add((s, 2)); }
        }
        l = l.GroupBy(z => z.s).Select(g => g.First()).OrderBy(_ => Random.value).Take(4).ToList(); if (!l.Any(z => z.k == 1)) { l[0] = (Nammal.Next(word[2]).First(), 1); } cards = l.Select(z => z.s).ToArray(); state = l.Select(z => z.k).ToArray(); sel = 1.5f; if (hype >= 1) { int x = System.Array.FindIndex(state, k => k != 1); if (x >= 0) { state[x] = -state[x]; hype = 0; Snd("ting", .4f, 1.3f); } } Show_();
    }
    int Left(string w) => Nammal.Next(w[2]).Count(q => q != w && !used.Contains(q)); int Sel => cards == null ? 0 : Mathf.Clamp(Mathf.RoundToInt(sel), 0, cards.Length - 1);
    void Show_() { if (cards == null) { hud.Cards(null); return; } hud.Cards(cards, Sel, i => state[i] < 0 ? 2 : typed > 0 && i == Sel ? 1 : 0); }

    // ── 말하기 ── 세 박자에 한 글자씩. 넷째 박자는 쉼
    IEnumerator Say_()
    {
        float t0 = now = 0; typed = 0; string w = null; tapN = 0; listen = true; fakeNow = objected = false;
        if (who == 0)
        {
            // 첫 박자 조금 전부터 눌러도 됨
            int got = 0; while (now < beat * 4) { Still(Time.deltaTime); now += Time.deltaTime; if (got < 3) { float at = got * beat; if (Pad.Ms.leftButton.wasPressedThisFrame || Pad.Kb.spaceKey.wasPressedThisFrame) { float d = now - at; if (Mathf.Abs(d) < Win) { if (got == 0) { w = cards[Sel]; int k = state[Sel]; if (k < 0) k = -k; bool fits = word == "" || Nammal.Fits(word[2], w); if (!fits) { Speak(w, 1); Fail(My, "그 말 아니야!"); yield break; } } got = ++typed; err[got - 1] = d; taps++; good++; Speak(w, got); if (got == 3) { int k = Mathf.Abs(state[Sel]); if (k == 3) { Fail(My, "했던 말!"); yield break; } if (k == 4) { if (Random.value < .55f) { Fail(My, "없는 말!"); yield break; } Tell(kid[Random.Range(2, 4)], "그런 말이 있어?", "처음 듣는데?"); } } } else if (d < 0 && d > -beat * .6f && got > 0) { taps++; Speak(w ?? cards[Sel], got); Fail(My, "박자!"); yield break; } } else if (now > at + Win) { taps++; Fail(My, got == 0 ? "늦었다!" : "박자!"); yield break; } } if (got == 0) Choose(); Show_(); yield return null; }
            rights++; Take_(w); hud.Cards(null); yield break;
        }
        // 다른 애들. 이을 말이 적으면 잘 막힘
        var me_ = Who_; var next = word == "" ? Nammal.Words.Where(q => !used.Contains(q) && Left(q) > 3).ToList() : Nammal.Next(word[2]).Where(q => !used.Contains(q)).ToList(); int m = next.Count; float stuck = Mathf.Lerp(.17f, .045f, me_.skill) * (m <= 1 ? 5.0f : m <= 2 ? 3.4f : m <= 4 ? 1.7f : 1) * Mathf.Lerp(1, 1.5f, Mathf.InverseLerp(.30f, .18f, beat)); bool fail = m == 0 || word != "" && Random.value < stuck; if (me_ == Deok && word != "" && !fail) { var fk = Nammal.Fakes.Where(q => Nammal.Fits(word[2], q) && !used.Contains(q)).ToList(); if (fk.Count > 0 && Random.value < .44f) { w = fk[Random.Range(0, fk.Count)]; fakeNow = true; } }
        if (fail) { me_.a.Face(3); Tell(me_, "어... 어...", "그... 그 뭐냐."); while (now < beat * 1.6f) { Still(Time.deltaTime); now += Time.deltaTime; yield return null; } Fail(me_, "늦었다!"); yield break; }
        w ??= Random.value < Mathf.Lerp(.05f, .45f, me_.skill * hard * 1.6f) ? next.OrderBy(q => Left(q) + Random.value).First(q => Left(q) > 0 || next.All(z => Left(z) == 0)) : next[Random.Range(0, next.Count)]; int said = 0; while (now < beat * 4) { Still(Time.deltaTime); now += Time.deltaTime; if (said < 3 && now >= said * beat) Speak(w, ++said); if (said == 3 && Object_(w)) yield break; yield return null; } Take_(w);
    }
    void Choose() { sel = Mathf.Clamp(sel + stroke.x / .042f, 0, cards.Length - 1); int s = Sel; if (s != selWas) { selWas = s; Snd("tok", .18f, 1.7f + .1f * s); } }
    int selWas; void Take_(string w) { used.Add(w); word = w; }
    void Speak(string w, int n) { string a = w.Substring(0, n); hud.Big(n == 3 ? w.Substring(0, 2) + "<color=#ff7a3a>" + w[2] + "</color>" : a, n == 3 ? beat * 4.5f : beat * 2, Cream); Voice.Say(Who_.mouth, w[n - 1].ToString(), Who_.high * (n == 3 ? .96f : 1.04f), .40f); Who_.a.Kick(2, 10); sayT = 1; }
    float sayT; bool Object_(string w) { if (objected || !Pad.Sneak || who == 0) return false; return Object2(w, Who_); }
    bool Object2(string w, Kid k) { objected = true; Tell(My, "그런 말이 어딨어!"); if (!Nammal.Real(w)) { called++; Fail(k, "없는 말!"); return true; } Fail(My, "있는 말!"); return true; }
    void Fail(Kid k, string s) { dead = true; failed = k; why = s; }

    // ── 쿵 쿵 짝 ── 다 같이. 나도 누르면 흥이 참
    IEnumerator Chorus(int was)
    {
        now = 0; int b = 0; bool[] hit = new bool[3]; bool first = who == 0; while (now < beat * 4)
        {
            Still(Time.deltaTime); now += Time.deltaTime; if (b < 3 && now >= b * beat) { bool cl = b == 2; if (cl) clapK = 1; else kneeK = 1; Sfx.Play(ear, cl ? Jjak : Kung, cl ? .55f : .60f, Random.Range(.97f, 1.03f)); if (cl) cam.Punch(.25f); b++; } if (Pad.Ms.leftButton.wasPressedThisFrame || Pad.Kb.spaceKey.wasPressedThisFrame) { int i = Mathf.RoundToInt(now / beat); if (i < 3 && !hit[i] && Mathf.Abs(now - i * beat) < Win * .85f) { hit[i] = true; hype = Mathf.Min(1, hype + .056f); Rumble(.2f, .03f); if (i == 2) puffs.Spark(new Vector3(-Rs + .25f, .5f, 0), Vector3.up, 3); if (hype >= 1) { Snd("ting", .5f, 1.5f); } } else if (i < 3) hype = Mathf.Max(0, hype - .06f); Lives_(); }
            if (first) { Choose(); Show_(); } if (!objected && Pad.Sneak && was != 0) { if (Object2(word, kid[was])) yield break; } if (fakeNow && !objected && now > beat * 3.8f) { tricked++; fakeNow = false; if (Random.value < .5f) kid[was].a.Face(2); } yield return null;
        }
    }

    // ── 몸 ──
    void Still(float dt)
    {
        stroke = Pad.Stroke(); clapK = Mathf.MoveTowards(clapK, 0, dt / Mathf.Max(.12f, beat * .9f)); kneeK = Mathf.MoveTowards(kneeK, 0, dt / Mathf.Max(.10f, beat * .7f)); sayT = Mathf.MoveTowards(sayT, 0, dt * 3); foreach (var k in kid)
        {
            k.m.v = Vector2.zero; if (k.id < N) { k.m.p = Seat(k.id); k.m.yaw = Mathf.Atan2(-k.m.p.y, -k.m.p.x); if (k.a.want < 1) k.a.Go(Sit, 3, .8f); } Pose(k, dt); k.f.lookWide = 90; k.f.look = k.id < N && k == Who_ ? kid[(who + 1) % N].a.Head : Who_.a.Head; var tr = k.a.transform; bool sit = k.id < N; float hy = sit ? .30f : .60f; bool pre = phase == "쿵쿵짝" || phase == "시작"; float open = clapK > .55f ? 0 : phase == "쿵쿵짝" && now > beat * 1.25f && now < beat * 2 ? 1 : 0, slap = kneeK; if (dead) { k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 6); k.a.reachW2 = k.a.reachW; continue; }
            float c = clapK > 0 ? 1 : open; var knee = tr.position + tr.forward * .20f + Vector3.up * (hy + .02f + .07f * (1 - slap)); var mid = tr.position + tr.forward * .27f + Vector3.up * (hy + .22f); float gap = Mathf.Lerp(.022f, .15f, open); k.a.reach = Vector3.Lerp(knee + tr.right * .12f, mid + tr.right * gap, Mathf.SmoothStep(0, 1, c)); k.a.reach2 = Vector3.Lerp(knee - tr.right * .12f, mid - tr.right * gap, Mathf.SmoothStep(0, 1, c)); k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, 1, dt * 6); k.a.hop = .012f * clapK;
        }
        Cam_(false);
    }
    float camOff; void Cam_(bool cut) { float dt = Time.deltaTime; if (phase == "모임") { Glide(new Vector3(-3.2f, 1.9f, -1.5f), new Vector3(0, .4f, 0), 48, .5f, cut); return; } var to = Who_ == My ? Vector2.zero : Who_.m.p * .22f; Glide(new Vector3(-Rs - 1.42f, 1.34f, .42f), F3(new Vector2(.10f, .02f) + to) + Vector3.up * .44f, 50, .35f, cut); }

    // ── 딱밤 ── 이긴 애들이 차례로 한 대씩
    IEnumerator Bam(Kid l)
    {
        phase = "딱밤"; talk.Hint(); hud.Cards(null); foreach (var k in kid) { k.a.reachW = k.a.reachW2 = 0; } l.a.Face(1); var by = l == My ? Deok : My; Tell(by, l == My ? "이마 대. 앞머리 까." : "이마 대!"); var lp = l.m.p; var o = lp.normalized; var side = new Vector2(-o.y, o.x); Vector2 stand = lp - o * .50f; float yl = Mathf.Atan2(-o.y, -o.x); by.a.Off(); by.a.Go(new Acting.Pose().Hip(0, -.30f, 0, 8).Back(10, 0, 0, 8, 0, 0).Head(-4).Hand(.18f, .55f, .20f, -.18f, .50f, .16f).Elbow(1.3f, 1.3f, .2f, .2f).Foot(.05f, .02f, .10f, -.05f, 0, -.12f).Tip(0, 22, 10, -10), 3.4f, .8f); var p0 = by.m.p; var e = F3(lp) + new Vector3(0, .62f, 0); Glide(F3(lp - o * .25f + side * 1.15f) + Vector3.up * .80f, F3(lp - o * .25f) + Vector3.up * .56f, 40, .3f, true); Vector3 Brow() => l.a.Head.position + l.a.transform.forward * .155f + Vector3.up * .11f;
        for (float t = 0; t < 1.0f; t += Time.deltaTime) { float dt = Time.deltaTime; foreach (var k in kid) if (k != by) Pose(k, dt); float u = Mathf.SmoothStep(0, 1, t / .6f); by.m.p = Vector2.Lerp(p0, stand, u); by.m.yaw = yl + Mathf.PI; by.m.v = Vector2.zero; Pose(by, dt); by.a.See(l.a.Head.position); if (t > .5f) { by.a.reach = Brow() - l.a.transform.forward * -.05f; by.a.reachW = Mathf.MoveTowards(by.a.reachW, 1, dt * 4); } yield return null; }
        for (int n = 0; n < 3; n++) { for (float t = 0; t < .34f; t += Time.deltaTime) { float dt = Time.deltaTime; foreach (var k in kid) Pose(k, dt); by.a.reach = Brow() + l.a.transform.forward * (.05f + .10f * Mathf.SmoothStep(0, 1, t / .3f)); by.a.reachW = 1; yield return null; } by.a.reach = Brow(); Sfx.Play(ear, Ttak_, .8f, 1 - .06f * n); Thud(.07f); cam.Shake(.22f); Rumble(.6f, .08f); l.a.Kick(3, -34); l.a.Face(n == 2 ? 4 : 1); puffs.Spark(stage.InverseTransformPoint(Brow()), Vector3.up, 6); if (n == 0) Tell(l, "아!", "아야!"); for (float t = 0; t < .22f; t += Time.deltaTime) { foreach (var k in kid) Pose(k, Time.deltaTime); yield return null; } } for (float t = 0; t < .6f; t += Time.deltaTime) { by.a.reachW = Mathf.MoveTowards(by.a.reachW, 0, Time.deltaTime * 4); foreach (var k in kid) Pose(k, Time.deltaTime); yield return null; }
    }

    // ── 두는 손 ──
    int bT = -9, bPick = -1; string[] bC; float bE; bool bR_; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; botR = false; if (dead || phase == "틀림" || phase == "딱밤") return; if (cards != null && bC != cards) { bC = cards; bool miss = Random.value < Mathf.Lerp(.40f, .03f, skill); var ok = Enumerable.Range(0, cards.Length).Where(i => miss ? state[i] != 1 && state[i] > 0 : state[i] == 1).ToList(); if (ok.Count == 0) ok = Enumerable.Range(0, cards.Length).ToList(); bPick = skill > .6f ? ok.OrderBy(i => Left(cards[i])).First() : ok[Random.Range(0, ok.Count)]; bT = -9; }
        if (cards != null && typed == 0) { float d = bPick - sel; mv = new Vector2(Mathf.Clamp(d * .042f / .0004f * .35f, -40, 40), 0); } if (phase == "내 차례") { int i = typed; if (i < 3) { if (bT != i) { bT = i; bE = (Random.value + Random.value + Random.value - 1.5f) / .87f * Mathf.Lerp(.085f, .022f, skill); if (Random.value < Mathf.Lerp(.05f, 0, skill)) bE = .3f; } if (now >= i * beat + bE - Time.deltaTime * .5f) press = true; } } else if (phase == "쿵쿵짝") { int i = Mathf.RoundToInt(now / beat); if (i < 3 && Mathf.Abs(now - i * beat) < .02f && Random.value < skill) press = true; if (fakeNow && !bR_ && now > beat) { bR_ = true; if (Random.value < skill * .7f) botR = true; } } if (!fakeNow) bR_ = false;
    }
    protected override void Wipe() { base.Wipe(); hud.Cards(null); cards = null; dead = false; }
}
