using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 거리응원. 큰길 전광판 앞에서 지고 있는 경기를 목소리로 뒤집음. 화면 속 축구가 놀이를 끌고 감
// 우리가 몰고 갈 땐 함성을 길게 지르다가 팔 파도가 우리 줄에 닿을 때 떼고, 손뼉 다섯 번. 외치는 구호는 없음(2027-01-01 사용자). 슛 하는 순간엔 같이 소리 지름
// 저쪽이 몰고 올 땐 내가 보면 꼭 먹힘. 눈을 가리고 덕배 말이랑 사람들 소리만 듣다가, 진짜 찰 때 막아! 하고 한 번만 외침
public class Hamseong : Ddwi
{
    public static float hard = .3f; public Jeongwang jw; public Gwanjung gwan; public Acting hyung;
    protected override string[] Hello => new[] { "왜 이제 오냐! 우리 벌써 한 골 먹었다.", "자리 맡아 놨으니까 하드 하나 사라." }; protected override string[] Again => new[] { "아까 너 입만 벌렸지? 다 봤다.", "야, 또 한다. 자리 뺏기기 전에 빨리 와." };
    protected override int Goal => 1; protected override Vector3 Stand_(int w) => w == 0 ? new Vector3(-.45f, 0, -1.25f) : new Vector3(.45f, 0, -1.18f); protected override float Turn(int w) => 0; public override Vector3 Mark => W(new Vector3(0, 1.45f, -1.9f));
    public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x, p.z + 2.2f).magnitude - .9f); }
    protected override void Keep() { }

    static readonly Acting.Pose Bom = new Acting.Pose().Hip(0, -.02f, 0, 1).Back(-2, 0, 0, -3, 0, 0).Head(-10).Hand(.17f, .60f, .10f, -.17f, .60f, .10f).Elbow(.8f, .8f).Foot(.05f, 0, .02f, -.05f, 0, 0).Tip(0, 0, 12, -12),
        Bureum = new Acting.Pose().Hip(0, -.05f, -.02f, -6).Back(-9, 0, 0, -9, 0, 0).Head(-14).Hand(.095f, .985f, .160f, -.095f, .985f, .160f).Elbow(1.9f, 1.9f, .3f, .3f).Foot(.08f, 0, .05f, -.08f, 0, -.05f).Tip(0, 0, 14, -14),
        Ppeot = new Acting.Pose().Hip(0, -.06f, .05f, 13).Back(12, 0, 0, 10, 0, 0).Head(-26).Hand(.12f, .95f, .24f, -.12f, .95f, .24f).Elbow(1.7f, 1.7f, .3f, .3f).Foot(.08f, 0, .10f, -.08f, 0, -.08f).Tip(0, 12, 14, -14),
        Son_ = new Acting.Pose().Hip(0, -.03f, .01f, 3).Back(0, 0, 0, -3, 0, 0).Head(-10).Hand(.26f, .90f, .14f, -.26f, .90f, .14f).Elbow(1.2f, 1.2f, .1f, .1f).Foot(.08f, 0, .02f, -.08f, 0, -.02f).Tip(4, 4, 14, -14),
        Dudeul = new Acting.Pose().Hip(0, -.07f, .02f, 8).Back(6, 0, 0, 5, 0, 0).Head(-16).Hand(.15f, .80f, .28f, -.15f, .56f, .26f).Elbow(1.2f, 1.2f, .5f, .5f).Foot(.09f, 0, -.03f, -.09f, 0, .05f).Tip(4, 0, 14, -14),
        Garim = new Acting.Pose().Hip(0, -.09f, -.02f, 12).Back(10, 0, 0, 10, 0, 0).Head(10).Hand(.060f, .965f, .205f, -.060f, .965f, .205f).Elbow(1.9f, 1.9f, .2f, .2f).Foot(-.01f, 0, .02f, .01f, 0, 0).Tip(0, 0, -10, 10),
        Meori = new Acting.Pose().Hip(0, -.05f, -.03f, -3).Back(-5, 0, 0, -5, 0, 0).Head(6).Hand(.205f, 1.02f, .10f, -.205f, 1.02f, .10f).Elbow(1.6f, 1.6f, .1f, .1f).Foot(.05f, 0, .02f, -.05f, 0, 0).Tip(0, 0, 12, -12),
        Beonjjeok = new Acting.Pose().Hip(0, .02f, 0, -6).Back(-8, 0, 0, -8, 0, 0).Head(-14).Hand(.30f, 1.06f, .08f, -.30f, 1.06f, .08f).Elbow(1.8f, 1.8f, .1f, .1f).Foot(.07f, .10f, -.10f, -.07f, .05f, .06f).Tip(30, 24, 10, -10),
        Deulgi = new Acting.Pose().Hip(0, -.04f, -.03f, -4).Back(-6, 0, 0, -5, 0, 0).Head(-12).Hand(.12f, .80f, .24f, -.12f, .80f, .24f).Elbow(1.1f, 1.1f, .4f, .4f).Foot(.09f, 0, .05f, -.09f, 0, -.03f).Tip(0, 0, 16, -16);

    // 소리. 둥, 여럿 손뼉, 길게 지르는 함성, 생수통, 쟁반, 심장, 경적
    static AudioClip Buk => Sfx.New("거리 북", .9f, (t, r) => Mathf.Sin(6.2832f * (62 * t + 26 * (1 - Mathf.Exp(-t * 22)) / 22 * 3)) * Mathf.Exp(-t * 6.5f) * .9f + ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 120) * .35f);
    static AudioClip Many(int k) => Sfx.Jjak() is var jj && jj ? jj : Sfx.New("거리 손뼉" + k, .34f, (t, r) => { float n = (float)r.NextDouble() * 2 - 1, e = 0; for (int i = 0; i < 16; i++) { float a = .002f + .0085f * i * (1 + .25f * ((i * 7 + k * 3) % 5)); if (t > a) e += Mathf.Exp(-(t - a) * 70) * (i < 5 ? 1 : .55f); } return n * e * .32f; });
    static AudioClip Mine(int k) => Sfx.Nae() is var jj && jj ? jj : Sfx.New("거리 내 손뼉" + k, .12f, (t, r) => ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 78) * .85f + Mathf.Sin(6.2832f * (900 + 130 * k) * t) * Mathf.Exp(-t * 95) * .3f);
    static AudioClip Tong => Sfx.New("거리 생수통", .5f, (t, r) => (Mathf.Sin(6.2832f * 148 * t) * .7f + Mathf.Sin(6.2832f * 233 * t) * .35f) * Mathf.Exp(-t * 15) + ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 90) * .4f); static AudioClip Chaeng => Sfx.New("거리 쟁반", .8f, (t, r) => { float y = 0; foreach (float f in new[] { 611f, 1033f, 1571f, 2310f, 3377f }) y += Mathf.Sin(6.2832f * f * t * (1 + .002f * Mathf.Sin(t * 60))) * Mathf.Exp(-t * (5 + f * .002f)); return y * .20f + ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 140) * .4f; });
    static AudioClip Heart => Sfx.New("거리 두근", .8f, (t, r) => (Mathf.Sin(6.2832f * 54 * t) * Mathf.Exp(-t * 17) + (t > .24f ? Mathf.Sin(6.2832f * 48 * (t - .24f)) * Mathf.Exp(-(t - .24f) * 17) * .7f : 0)) * .95f); static AudioClip Horn(int k) => Sfx.Ham("경적" + k % 3) is var gj && gj ? gj : Sfx.New("거리 경적", .30f, (t, r) => { float e = Mathf.Clamp01(t * 60) * Mathf.Clamp01((.30f - t) * 24), y = 0; for (int h = 1; h < 8; h++) y += (Mathf.Sin(6.2832f * 415 * h * t) + Mathf.Sin(6.2832f * 523 * h * t)) / h; return y * .13f * e; });
    // 여럿이 와아아. 진짜 녹음이고, 뒤는 그 파일이 없을 때만. 끝이 이어지게 파동 수를 딱 맞춤
    static AudioClip Dae => Sfx.Ham("와아1") is var wa && wa ? wa : Sfx.New("거리 대", 2, (t, r) => { float y = 0; for (int i = 0; i < 9; i++) { int f = 262 + i * 17 + (i * 5 % 7); float v = 6.2832f * f * t + .10f * Mathf.Sin(6.2832f * (5 + i % 3) * t + i); for (int h = 1; h < 10; h++) { float q = f * h; float a = Mathf.Exp(-Mathf.Pow((q - 620) / 190, 2)) + .75f * Mathf.Exp(-Mathf.Pow((q - 1850) / 260, 2)) + .3f * Mathf.Exp(-Mathf.Pow((q - 2700) / 330, 2)) + .10f / h; y += Mathf.Sin(v * h) * a; } } return y * .055f; });

    // ── 지금 ──
    static readonly string[] Yeon = { "맨손", "생수통", "쟁반" }; static readonly float[] Jul_ = { 1, .85f, .70f }, Ttak = { 1, 1.2f, 1.4f }, Bis = { .60f, .72f, .42f }; static readonly float[] Beat5 = { 0, .5f, 1, 2, 2.5f };
    int tool, us, them, perfect, good, miss, saved, dalgn, saidW, side_; float clapT = 9, voice, sec, lookX, lookYy, heartT, lift, hornT; bool calling, cover, clapping; float beat, rate = 2.2f; Transform[] held = new Transform[2]; readonly float[] own = new float[5]; int near5; float shotT; bool shooting, early; float botErr, botT; int botI = -1; Vector3 camP, camL; bool faceCam; Vector3 hyHome; Quaternion hyTurn; readonly List<AudioSource> mouths = new List<AudioSource>();

    protected override IEnumerator Rounds()
    {
        foreach (var k in kid) if (k.name == "덕순이") k.name = "덕순"; score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); Fresh_(); mal_ ??= Voice.eopsi; Voice.eopsi = true; us = 0; them = story ? 0 : 1; perfect = good = miss = saved = dalgn = 0; voice = 1; lift = 0; clapping = calling = cover = shooting = false; lookX = lookYy = 0; faceCam = false; hornT = 9; if (hyung) { hyHome = hyung.transform.position; hyTurn = hyung.transform.rotation; }
        var P0 = new[] { (-.45f, -1.25f), (.45f, -1.18f), (-1.45f, -1.35f), (1.42f, -1.32f), (2.35f, -1.5f), (-2.4f, -1.45f), (-1.0f, -2.25f), (3.25f, -1.35f), (-3.3f, -1.35f), (4.15f, -1.6f) }; for (int i = 0; i < kid.Count; i++) { kid[i].m.Stand(new Vector2(P0[i].Item1, P0[i].Item2), Mathf.PI / 2); kid[i].want = Vector2.zero; kid[i].set = true; kid[i].a.Go(Bom); }
        jw.half1 = story; jw.Reset_(0, them, story ? 24 : 78 + Random.Range(0, 3)); jw.rate = 5; gwan.Calm(); gwan.base_[0] = gwan.base_[1] = .04f; Eye(true); cam.Cut(); hud.TagUp(true); Tag_(); phase = "고르기"; Watch(.02f, true); yield return Pick_();
        phase = "준비"; yield return Run(tool == 2 ? 1.6f : .6f);
        for (int turn = 0; turn < (story ? 3 : 5); turn++) { if (story && turn == 2) { jw.half1 = false; jw.clock = Mathf.Max(jw.clock, 52 * 60); } if (turn % 2 == 0) yield return Attack(turn / 2); else yield return Danger(turn / 2); Tag_(); if (us - them >= 2 && turn >= 2) break; }
        // 비기면 연장. 먼저 넣는 쪽이 이김
        if (us == them && !story) { phase = "연장"; jw.extra = true; jw.clock = 90 * 60; Many_("한 골만 더!"); yield return Run(.9f); Malhae(kid[2], "연장", true); yield return Run(1.3f); for (int i = 0; i < 4 && us == them; i++) { if (i % 2 == 0) yield return Attack(3 + i); else yield return Danger(3 + i); } }
        bool win = us > them, tie = us == them; if (story && tie) { us++; win = true; tie = false; } if (tie) { win = Random.value < .5f; jw.Say(win ? "ige" : "jyeo", 5); if (win) us++; else them++; } score[win ? 0 : 1] = 1; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {us}:{them}, 딱 {perfect} 비슷 {good} 놓침 {miss}, 소리 {dalgn} 막음 {saved}, 연장 {jw.extra}, 도구 {Yeon[tool]}"; yield return End_(win);
    }
    bool? mal_;      // 여기서는 사람 소리가 진짜 함성뿐. 계산한 목소리는 끄고, 끝나면 되돌림
    protected override void Wipe() { if (mal_ is bool mm) { Voice.eopsi = mm; mal_ = null; } foreach (var k in kid) k.set = false; hud.Cards(null); hud.low = false; Drop_(); if (jw) { jw.Free(); jw.rate = 6; } if (gwan) { gwan.Calm(); gwan.base_[0] = gwan.base_[1] = .04f; } if (hyung) { hyung.Off(); hyung.hop = 0; hyung.reachW = hyung.reachW2 = 0; if (hyHome != Vector3.zero) hyung.transform.SetPositionAndRotation(hyHome, hyTurn); } lift = 0; foreach (var k in kid) { k.a.reachW = k.a.reachW2 = 0; k.a.hop = 0; } base.Wipe(); }
    void Tag_() => hud.Tag($"우리 {us} : {them} 저쪽");
    void Drop_() { Jwin.No(me); for (int i = 0; i < 2; i++) if (held[i]) { Destroy(held[i].gameObject); held[i] = null; } }

    // 뭘 두드릴지. 생수통은 소리가 크고, 쟁반은 딱 맞을 때만 크게 먹힘
    IEnumerator Pick_()
    {
        talk.Hint("A D", "고르기", "E", "이걸로"); float t = 0; while (true) { stroke = Pad.Stroke(); t += Time.deltaTime; if (Down(Key.A)) { tool = (tool + 2) % 3; Snd("tok", .4f, 1.2f); } if (Down(Key.D)) { tool = (tool + 1) % 3; Snd("tok", .4f, 1.3f); } hud.Cards(Yeon, tool); Step_(Time.deltaTime); yield return null; if (t > .2f && (Pad.Use || Meok.robot)) break; }
        hud.Cards(null); talk.Hint(); Snd("press", .5f); if (tool == 1) { held[0] = Part("jug", Vector3.zero); held[1] = Part("chae", Vector3.zero); } else if (tool == 2) held[0] = Part("sik", Vector3.zero); if (tool == 2) Malhae(Deok, "쟁반듦", true);
    }

    // ── 우리가 몰고 감 ──
    IEnumerator Attack(int n)
    {
        phase = "공격"; jw.Attack(); jw.push = .05f; Many_("간다! 간다!"); float sum = 0; faceCam = false; int all = n < 2 ? 2 : 3; for (int round = 0; round < all; round++)
        {
            float q = 0; yield return Call(round, x => q += x * .40f); yield return Claps(round, x => q += x * .60f); sum += q; float to = .28f + .44f / (all - 1) * round + .10f * q, from = jw.push; gwan.Up(0, .35f + .5f * q, .9f); gwan.Up(1, .35f + .5f * q, .9f); for (float t = 0; t < .8f; t += Time.deltaTime) { jw.push = Mathf.Lerp(from, to, t / .8f); stroke = Pad.Stroke(); Step_(Time.deltaTime); yield return null; }
        }
        // 슛. 벌칙 구역 금을 넘을 때가 차는 때
        sum /= all; phase = "슛"; talk.Hint("왼쪽 단추", "소리 지르기"); if (n == 0) Malhae(Deok, "슛전", true); float T = R(1.5f, 2.5f), p0 = jw.push; shooting = early = false; float yell = -1; heartT = 0; bool shot = false; for (int i = 0; i < kid.Count; i++) kid[i].a.Go(i % 3 == 1 ? Meori : Bom); botErr = R(-1, 1); foreach (int g in new[] { 0, 1 }) gwan.clap[g] = 0; for (float t = 0; t < T + .30f; t += Time.deltaTime)
        {
            shotT = t - T; shooting = true; jw.push = Mathf.Lerp(p0, 1, t / T); gwan.base_[0] = gwan.base_[1] = Mathf.Lerp(.04f, .46f, t / T); heartT -= Time.deltaTime; if (heartT < 0 && t < T) { heartT = Mathf.Lerp(.75f, .42f, t / T); Sfx.Play(ear, Heart, .7f); } if (!shot && t >= T) { shot = true; jw.Shoot(0); Thud(.05f); }
            if (MouseHit && yell < 0 && !early) { if (t < T - .14f) { early = true; Shout(My, "들어가라아!"); Malhae(Deok, "일렀음", true); } else { yell = Mathf.Clamp01(1.15f - Mathf.Abs(t - T - .06f) / .24f); Yell_("들어가라아아!"); } } stroke = Pad.Stroke(); Step_(Time.deltaTime); yield return null;
        }
        shooting = false; talk.Hint(); float p = Mathf.Clamp01(-.06f + 1.02f * Mathf.Pow(sum, 1.25f) + (yell >= 0 ? .16f * yell : early ? -.10f : -.05f) - .16f * hard + .08f); int how = story ? 1 : Random.value < p ? 1 : Random.value < .35f ? 2 : 0; jw.Fix(how); while (!jw.Done) { Step_(Time.deltaTime); yield return null; } last = $"공격 {n}: 응원 {sum:0.00} 외침 {yell:0.0} 될 몫 {p:0.00} -> {(how == 1 ? "골" : how == 2 ? "골대" : "막힘")}"; gwan.base_[0] = gwan.base_[1] = .04f; if (yell > .5f) dalgn++;
        if (how == 1) { us++; yield return Gol(); } else { foreach (var k in kid) { k.a.Go(Meori); k.a.Face(3); } gwan.Up(0, .5f, .6f); gwan.Up(1, .5f, .6f); Snd("whiff", .5f, .7f); yield return Run(.9f); if (how == 2) Malhae(kid[9], "골대", true); else Malhae(kid[7], "막힘", true); yield return Run(1.0f); Gwaen(); yield return Run(1.4f); } foreach (var k in kid) { k.a.Go(Bom); k.a.Face(0); }
    }
    // 함성. 저 앞에서 팔 파도가 밀려옴. 우리 줄에 닿을 때 뗌
    IEnumerator Call(int round, System.Action<float> give)
    {
        phase = "부르기"; talk.Hint("왼쪽 단추 꾹", "함성 지르기"); float L_ = R(1.45f, 2.7f) / (1 + .22f * hard), wait = 0; botErr = Bell(); botT = L_; foreach (var k in kid) k.a.Go(Bom); while (!MouseHit && wait < 5) { wait += Time.deltaTime; stroke = Pad.Stroke(); Step_(Time.deltaTime); yield return null; }
        if (wait >= 5) { miss++; Malhae(kid[4], "안함", true); yield return Run(.8f); give(0); yield break; }
        calling = true; talk.Hint("왼쪽 단추", "파도 오면 떼기"); foreach (var k in kid) k.a.Go(Bureum, 2.2f); hud.Big("와아아~", L_ + .6f, Cream); me.Face(6); him.Face(6); sec = 0; bool hoarse = false; while (MouseOn) { sec += Time.deltaTime; float u = sec / L_, y = Mathf.LerpUnclamped(27.5f, -1.2f, u); for (int g = 0; g < 2; g++) gwan.Wave(g, y, u < 1.12f ? 1 : 0); Hum(Dae, (.10f + .24f * Mathf.Min(1, sec * 1.4f)) * voice, 1 + .10f * Mathf.Min(1.2f, u)); me.shake = Mathf.Clamp01((sec - .6f) * .5f) * .35f; if (sec > L_ + .42f) { hoarse = true; break; } stroke = Pad.Stroke(); Step_(Time.deltaTime); yield return null; }
        calling = false; me.shake = 0; float off = Mathf.Abs(sec - L_), q; if (hoarse) { q = .1f; miss++; voice = Mathf.Max(.5f, voice - .15f); Shout(My, "켁, 켁!"); } else if (off < .10f) { q = 1; perfect++; hud.Big("와아!", .9f, Gold); Thud(.05f); Rumble(.5f, .12f); cam.Punch(.12f); } else if (off < .24f) { q = .62f; good++; hud.Big("와아!", .8f, Cream); } else { q = .22f; miss++; hud.bigX = sec < L_ ? -240 : 240; hud.Big("와아!", .7f, Pale); hud.bigX = 0; }
        for (int g = 0; g < 2; g++) { gwan.Wave(g, 0, 0); gwan.Up(g, .30f + .65f * q, .55f + .3f * q); } foreach (var k in kid) k.a.Go(Ppeot, 4.5f); StartCoroutine(Fade_()); beat = 0; rate = 2.05f + .28f * round + .45f * hard; give(q); Sfx.Play(ear, Buk, .6f);
    }
    IEnumerator Fade_() { for (int i = 0; i < 14 && !calling; i++) { Hum(Dae, 0); yield return null; } }
    // 손뼉 다섯. 짝짝짝 짝짝
    IEnumerator Claps(int round, System.Action<float> give)
    {
        phase = "손뼉"; talk.Hint("왼쪽 단추", "손뼉 치기"); clapping = true; for (int i = 0; i < 5; i++) { own[i] = -1; } near5 = 0; botI = -1; bool drum = false; beat = -2f; float w = Jul_[tool] * (1 - .20f * hard); foreach (var k in kid) k.a.Go(k.id == 0 && tool > 0 ? Dudeul : Son_, 3.4f); gwan.led = true; float tot = 0; int hits = 0, now = 0; var word = new[] { "짝", "짝", "짝", "짝", "짝" }; while (beat < 3.05f)
        {
            float dt = Time.deltaTime; stroke = Pad.Stroke(); beat += dt * rate; if (!drum && beat > -1) { drum = true; Sfx.Play(ear, Buk, .5f, 1.1f); } while (now < 5 && beat >= Beat5[now]) { Sfx.Play(ear, Many(now % 3), .50f, R(.97f, 1.04f)); Sfx.Play(ear, Buk, .35f, 1.15f); for (int g = 0; g < 2; g++) gwan.clap[g] = 1; clapAll = 0; now++; }
            if (MouseHit) { clapT = 0; int b = -1; float bd = 9; for (int i = 0; i < 5; i++) { float d = Mathf.Abs(beat - Beat5[i]) / rate; if (own[i] < 0 && d < bd) { bd = d; b = i; } } Sfx.Play(ear, tool == 0 ? Mine(Random.Range(0, 3)) : tool == 1 ? Tong : Chaeng, tool == 0 ? .8f : .7f, R(.97f, 1.04f)); if (b >= 0 && bd < .070f * w) { own[b] = Ttak[tool]; perfect++; hits++; Rumble(.35f, .05f); cam.Punch(.05f + .02f * b); Spark(); } else if (b >= 0 && bd < .150f * w) { own[b] = Bis[tool]; good++; } else tot -= .10f; }
            for (int i = 0; i < 5; i++) if (own[i] < 0 && (beat - Beat5[i]) / rate > .150f * w) { own[i] = 0; miss++; } gwan.beat = beat; int lit = -1; for (int i = 0; i < 5; i++) if (beat > Beat5[i] - .12f) lit = i; hud.Cards(word, lit, i => own[i] >= 1 ? 1 : own[i] > 0 ? 2 : own[i] == 0 ? 3 : 0); Step_(dt); yield return null;
        }
        for (int i = 0; i < 5; i++) tot += Mathf.Max(0, own[i]); tot = Mathf.Clamp(tot / 5, 0, 1.2f); clapping = false; hud.Cards(null); talk.Hint(); gwan.led = false; gwan.clap[0] = gwan.clap[1] = 0; if (hits == 5) { Snd("win", .35f, 1.25f); gwan.Up(0, .9f, 1); gwan.Up(1, .9f, 1); } else if (tot < .3f && saidW-- < 0) { saidW = 2; Malhae(kid[3], "박자틀림", true); } foreach (var k in kid) k.a.Go(Bom); give(tot);
    }
    float clapAll = 9; void Spark() { if (puffs != null) puffs.Dust(My.m.p + new Vector2(0, .1f), .12f, 2); }

    // ── 저쪽이 몰고 옴 ── 볼수록 불안함이 커짐. 덕배는 가끔 뻥을 침. 진짜 찰 땐 앞사람들이 다 소리 지름
    IEnumerator Danger(int n)
    {
        phase = "위기"; jw.Danger(); jw.push = .05f; gwan.Up(0, .3f, .4f); gwan.Up(1, .3f, .4f); Snd("whiff", .5f, .8f); foreach (var k in kid) k.a.Go(Bom); if (n == 0) { yield return Run(.8f); Malhae(My, "위기", true); } talk.Hint("Space 꾹", "눈 가리기", "왼쪽 단추", "막아! 외치기");
        float worry = .22f, T = R(6.0f, 9.5f) - 1.5f * hard, seen = 0, yell = -1, next = 1.2f, fake = R(2.4f, 4.2f), cooked = 0; bool shot = false, used = false; heartT = 0; shooting = true; botErr = Random.value; botT = -1; for (float t = 0; t < T + .55f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; bool was = cover; cover = On(Key.Space); if (cover != was) { foreach (var k in new[] { My }) k.a.Go(cover ? Garim : Bom, 5); me.Face(cover ? 1 : 3); if (cover) Snd("sarak", .3f, 1.2f); faceCam = cover; Watch(dt, true); } shotT = t - T; float u = t / T; jw.push = Mathf.Min(1, Mathf.Lerp(.05f, .86f, u) + (u > .9f ? (u - .9f) * 1.4f : 0) + .06f * Mathf.Sin(t * 1.7f)); if (!cover) { worry += dt * (.085f + .05f * hard); seen += dt; } else worry -= dt * .030f; worry = Mathf.Clamp01(worry);
            gwan.base_[0] = gwan.base_[1] = .04f + .16f * u * u; heartT -= dt; if (heartT < 0) { heartT = Mathf.Lerp(.95f, .45f, Mathf.Max(u, worry)); Sfx.Play(ear, Heart, cover ? .8f : .45f); }
            next -= dt; fake -= dt; if (!shot && fake < 0 && t < T - .9f) { fake = R(2.6f, 4.4f); next = 1.5f; cooked = .75f; Malhae(Deok, "뻥", true); him.Face(3); him.Kick(1, -1.2f); } else if (cooked > 0 && (cooked -= dt) <= 0) { Malhae(Deok, "뻥뒤", true); next = 1.6f; him.Face(0); } else if (!shot && next < 0 && cooked <= 0) { next = R(2.0f, 2.8f); Malhae(Deok, u < .35f ? "중계1" : u < .7f ? "중계2" : "중계3", true); }
            if (!shot && t >= T) { shot = true; jw.Shoot(0); gwan.Up(0, .85f, .8f); gwan.Up(1, .85f, .8f); talk.Hush(); Shout(kid[3], "안 돼!"); Shout(kid[5], "으아악!"); Thud(.04f); cam.Shake(.12f); }
            if (MouseHit && !used) { used = true; if (shotT < -.02f) { Shout(My, "막아!"); worry = Mathf.Min(1, worry + .12f); if (cooked > 0) StartCoroutine(After(.7f, () => Malhae(My, "속음", true))); } else { yell = Mathf.Clamp01(1.2f - Mathf.Max(0, shotT - .12f) / .40f); Yell_("막아아아!"); } } stroke = Pad.Stroke(); Step_(dt); yield return null;
        }
        shooting = false; talk.Hint(); float p = Mathf.Clamp01(.76f - .66f * worry + (yell >= 0 ? .30f * yell : used ? -.12f : -.10f) - .14f * hard); bool save = story || Random.value < p; int how = save ? Random.value < .25f ? 2 : 0 : 1; faceCam = false; if (cover) { cover = false; me.Go(Bom, 5); } me.Face(3); Watch(.02f, true); jw.Fix(how); while (!jw.Done) { Step_(Time.deltaTime); yield return null; } last = $"위기 {n}: 불안 {worry:0.00} 본 시간 {seen:0.0} 외침 {yell:0.0} 막을 몫 {p:0.00} -> {(save ? "막음" : "먹음")}"; gwan.base_[0] = gwan.base_[1] = .04f; if (save)
        {
            saved++; Snd("win", .5f, 1.1f); foreach (var k in kid) { k.a.Go(Acting.Cheer, 3.4f, .5f); k.a.Face(2); StartCoroutine(Hop(k.a, 2)); } gwan.Up(0, .9f, 1.4f); gwan.Up(1, .9f, 1.4f); yield return Run(1.0f); if (seen < 1.5f) Malhae(Deok, "안보고막음", true); else Malhae(kid[5], "막음", true); yield return Run(1.4f);
        }
        else { them++; foreach (var k in kid) { k.a.Go(Acting.Sulk); k.a.Face(4); } Snd("lose", .5f); yield return Run(1.3f); if (seen > 2.5f) Malhae(Deok, "봐서먹음", true); else Malhae(kid[6], "먹음", true); yield return Run(1.4f); Gwaen(); yield return Run(1.6f); }
        foreach (var k in kid) { k.a.Go(Bom); k.a.Face(0); }
    }
    // 놓쳐도 사람들이 다 같이 괜찮아
    void Gwaen() { Many_("괜찮아! 괜찮아!", .22f); gwan.Up(0, .55f, 1.1f); gwan.Up(1, .55f, 1.1f); StartCoroutine(Tuk()); } IEnumerator Tuk() { for (int i = 0; i < 6; i++) { Sfx.Play(ear, Many(i % 3), .32f); yield return new WaitForSeconds(.26f); } }

    // ── 골! ── 모르는 형이 와서 번쩍 안아 듦. 뒤에선 차들이 빵빵
    IEnumerator Gol()
    {
        phase = "골"; Tag_(); Thud(.13f); Rumble(1, .4f); cam.Shake(.35f); hud.Big("골!", 2.2f, Gold); gwan.Up(0, 1, 6); gwan.Up(1, 1, 6); Wa(.55f); Yell_("골이다아아!"); foreach (var k in kid) { k.a.Go(Acting.Cheer, 3.4f, .5f); k.a.Face(2); StartCoroutine(Hop(k.a, 6)); } hornT = 0; StartCoroutine(Horns()); StartCoroutine(Ttang()); yield return Run(1.5f);
        if (hyung) { var back = new Vector2(-.45f, -1.62f); hyung.transform.position = W(new Vector3(-1.5f, L(hyung.transform.position).y, -4.4f)); hyung.Face(2); yield return Walk_(hyung, back, 4.6f); faceCam = true; Watch(.02f, true); hyung.Go(Deulgi, 4); me.Go(Beonjjeok, 3.4f); Snd("hwak", .5f, .8f); Malhae(My, "안김", true); float spin = 0; for (float t = 0; t < 2.6f; t += Time.deltaTime) { float dt = Time.deltaTime; lift = Mathf.MoveTowards(lift, t < 2.1f ? 1 : 0, dt * (t < 2.1f ? 4.2f : 2.6f)); spin = Mathf.Min(360, spin + dt * (t < 2.1f ? 170 : 220)); Hug(back, spin); stroke = Pad.Stroke(); Step_(dt); yield return null; } lift = 0; My.y = L0; Snd("step", .6f, .8f); hyung.reachW = hyung.reachW2 = 0; hyung.Go(Acting.Cheer, 3); StartCoroutine(Hop(hyung, 2)); My.m.Stand(new Vector2(-.45f, -1.25f), Mathf.PI / 2); yield return Run(.5f); Malhae(kid[us % 2 == 1 ? 7 : 8], "형누구", true); yield return Run(1.0f); hyung.Off(); hyung.transform.SetPositionAndRotation(hyHome, hyTurn); } else yield return Run(1.6f); faceCam = false; Watch(.02f, true); jw.Free(); yield return Run(.5f);
    }
    void Wa(float v) { var c = Sfx.Ham("골"); if (c) Sfx.Play(ear, c, v); }      // 광장이 한꺼번에 터지는 소리
    readonly float[] yeol = new float[32];
    float L0; void Hug(Vector2 at, float spin) { float a = Mathf.PI / 2 + spin * Mathf.Deg2Rad, k = Mathf.SmoothStep(0, 1, lift); var f = Dir(a); var hp = new Vector3(at.x, L(hyung.transform.position).y, at.y); hyung.transform.SetPositionAndRotation(W(hp), stage.rotation * Quaternion.Euler(0, 90 - a * Mathf.Rad2Deg, 0)); My.m.p = at + f * Mathf.Lerp(.37f, .30f, k); My.m.yaw = a; My.y = L0 + .40f * k; var t = me.transform; hyung.reach = t.position + t.up * .56f + t.right * .13f + t.forward * .03f; hyung.reach2 = t.position + t.up * .56f - t.right * .13f + t.forward * .03f; hyung.reachW = hyung.reachW2 = Mathf.MoveTowards(hyung.reachW, k > .02f ? 1 : 0, Time.deltaTime * 6); }
    IEnumerator Walk_(Acting a, Vector2 to, float sp) { var y = L(a.transform.position).y; while (true) { var p = L(a.transform.position); var d = to - new Vector2(p.x, p.z); if (d.magnitude < .05f) break; d = Vector2.ClampMagnitude(d, sp * Time.deltaTime); a.folk.speed = Mathf.Min(sp, 3.2f); a.transform.position = W(new Vector3(p.x + d.x, y, p.z + d.y)); a.transform.rotation = Quaternion.LookRotation(Wd(d.normalized)); stroke = Pad.Stroke(); Step_(Time.deltaTime); yield return null; } a.folk.speed = 0; a.transform.rotation = Quaternion.LookRotation(Wd(Vector2.up)); }
    // 다 같이 뛰어서 길바닥이 울림. 갈수록 잦아듦
    IEnumerator Ttang() { for (int i = 0; i < 13; i++) { float k = 1 - i / 14f; cam.Punch(.07f * k); if (i % 2 == 0) cam.Shake(.07f * k); Sfx.Play(ear, Buk, .42f * k, R(.60f, .70f)); yield return new WaitForSeconds(R(.36f, .42f)); } }
    // 길가에 선 차들이 같이 빵빵. 진짜 녹음(ham/경적)
    IEnumerator Horns() { yield return new WaitForSeconds(.8f); for (int r = 0; r < 2; r++) { foreach (float w in new[] { .20f, .20f, .40f, .20f, .50f }) { Sfx.Play(ear, Horn(r), .11f, R(.94f, 1.02f)); yield return new WaitForSeconds(w); } } }
    void Yell_(string s) { Shout(My, s); foreach (int i in new[] { 1, 3, 5, 6 }) StartCoroutine(After(R(.02f, .14f), () => Shout(kid[i], s))); foreach (var k in kid) k.a.Go(Acting.Cheer, 4); me.Face(6); gwan.Up(0, .8f, .8f); gwan.Up(1, .8f, .8f); Rumble(.6f, .2f); cam.Punch(.15f); }
    // 애들 여럿이 같이 외침. 말풍선은 나한테만
    void Many_(string s, float loud = .2f) { talk.Tell(me.Head, s, true, true); for (int i = 0; i < 7 && i < kid.Count; i++) { int q = i; StartCoroutine(After(R(0, .07f), () => Voice.Say(kid[q].mouth, s, kid[q].high * R(.92f, 1.06f), loud))); } }

    IEnumerator End_(bool win)
    {
        phase = "끝남"; jw.Free(); jw.Say(win ? "ige" : "jyeo", 9); hud.Big(win ? "이겼다!" : "졌다", 2.6f, win ? Gold : Pale); Snd(win ? "win" : "lose", .8f); foreach (var k in kid) { k.a.Go(win ? Acting.Cheer : Acting.Sulk, 3, .5f); k.a.Face(win ? 2 : 4); if (win) StartCoroutine(Hop(k.a, 8)); } if (win) { gwan.Up(0, 1, 12); gwan.Up(1, 1, 12); StartCoroutine(Horns()); Wa(.5f); Yell_("이겼다아아!"); } else gwan.Calm(); yield return Run(1.6f); wideShot = true; yield return Run(2.4f); wideShot = false; faceCam = true; Watch(.02f, true); yield return Run(.6f);
        Malhae(Deok, win ? "우리이김" : "우리짐", true); yield return Run(1.8f); Malhae(kid[Random.value < .5f ? 6 : win ? 2 : 4], win ? "우리이김뒤" : "우리짐뒤", true); yield return Run(1.8f); if (!win) { Gwaen(); yield return Run(1.6f); } faceCam = false;
    }
    bool wideShot;

    // ── 매 장 ──
    IEnumerator Run(float s) { for (float t = 0; t < s; t += Time.deltaTime) { stroke = Pad.Stroke(); Step_(Time.deltaTime); yield return null; } }
    void Step_(float dt)
    {
        clapT += dt; clapAll += dt; if (L0 == 0) L0 = My.y; if (!calling) Hum(Dae, 0); foreach (var k in kid) { Pose(k, dt); k.f.look = null; } jw.enabled = true;
        // 손뼉. 머리 위에서 침. 나는 누른 때, 애들은 박자대로
        for (int i = 0; i < kid.Count; i++)
        {
            var k = kid[i]; var a = k.a; bool me_ = i == 0; if (!clapping) { a.reachW = Mathf.MoveTowards(a.reachW, 0, dt * 7); a.reachW2 = Mathf.MoveTowards(a.reachW2, 0, dt * 7); continue; } float t = me_ ? clapT : clapAll + (i % 3) * .012f, want = t < .06f ? 0 : 1; var T = a.transform; if (me_ && tool > 0) continue; if (!me_) for (int b = 0; b < 5; b++) { float to = (Beat5[b] - beat) / rate; if (to > 0 && to < .11f) want = 0; }      // 다음 박자에 맞춰 미리 오므림. 팔이 머리 위까지는 안 닿아서 턱 앞에서 치고 옆으로 크게 벌림
            yeol[i] = Mathf.MoveTowards(yeol[i], want, dt * (want < .5f ? (me_ ? 20 : 10) : 6)); float o = Mathf.SmoothStep(0, 1, yeol[i]); Vector3 At(float d) => T.TransformPoint(d * Mathf.Lerp(.022f, .315f, o), Mathf.Lerp(.955f, 1.02f, o), Mathf.Lerp(.250f, .130f, o)); a.reach = At(1); a.reach2 = At(-1); a.reachW = Mathf.MoveTowards(a.reachW, 1, dt * 8); a.reachW2 = Mathf.MoveTowards(a.reachW2, 1, dt * 8); if (t < dt * 1.5f) a.Kick(1, -.5f);
        }
        Tool_(dt); Watch(dt, false);
    }
    void Tool_(float dt)
    {
        if (!held[0]) return; var T = me.transform; float hit = clapT < .04f ? 1 : Mathf.Exp(-(clapT - .04f) * 11), up = clapping ? 1 : .35f; bool busy = calling || cover || phase is "골" or "끝남" || shooting;
        if (tool == 1) { var at = T.position + T.up * (.36f + .06f * up) + T.forward * .235f - T.right * .03f + Random.insideUnitSphere * .006f * hit; if (busy) at = T.position + T.right * -.34f + T.forward * .10f + T.up * .01f; held[0].SetPositionAndRotation(Vector3.Lerp(held[0].position == Vector3.zero ? at : held[0].position, at, 1 - Mathf.Exp(-14 * dt)), T.rotation * Quaternion.Euler(busy ? 0 : -14, 0, 0)); held[1].gameObject.SetActive(!busy); if (busy) { Jwin.No(me); return; } me.reach2 = held[0].position + T.up * .30f - T.right * .145f; me.reachW2 = Mathf.MoveTowards(me.reachW2, 1, dt * 7); var top = held[0].position + held[0].up * .40f; me.reach = top + T.right * .20f + T.up * (.05f + .20f * (1 - hit)) - T.forward * .06f; me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 7); var h = me.Palm; held[1].SetPositionAndRotation(h, Quaternion.FromToRotation(Vector3.up, top + T.up * .22f * (1 - hit) + T.right * .02f - h)); Jwin.Jap(me, 0, held[1], new Vector3(0, .05f, 0), Vector3.up, .011f); }
        else { held[0].gameObject.SetActive(!busy); if (busy) return; var at = T.position + T.up * (.62f + .20f * up) + T.forward * .265f - T.right * .06f + T.forward * .02f * hit; held[0].SetPositionAndRotation(at, T.rotation * Quaternion.Euler(-72 + 5 * hit * Mathf.Sin(clapT * 90), 0, 0)); me.reach2 = at - T.right * .165f; me.reachW2 = Mathf.MoveTowards(me.reachW2, 1, dt * 7); me.reach = at + T.right * .03f - T.forward * (.05f + .15f * (1 - hit)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 7); }
    }
    // 애들 등 뒤에서 전광판. 눈 가리는 동안이랑 골 넣고 좋아할 땐 얼굴. 마우스로 두리번거릴 수 있음
    void Watch(float dt, bool cut)
    {
        if (faceCam) { var c = lift > .01f ? new Vector3(-.45f, 1.05f, -1.4f) : new Vector3(-.02f, .92f, -1.2f); lookX = Mathf.Lerp(lookX, 0, dt * 3); Glide(lift > .01f || phase == "골" ? new Vector3(-.20f, 1.35f, 1.25f) : new Vector3(-.10f, 1.10f, .62f), c, phase == "골" ? 58 : 48, .25f, cut); return; }
        if (wideShot) { Glide(new Vector3(-2.4f, 3.4f, -10.5f), new Vector3(0, 4.6f, 16), 60, 2.2f); return; }
        bool st = stroke.sqrMagnitude > 1e-7f; still_ = st ? 0 : still_ + dt; lookX = Mathf.Clamp(lookX + stroke.x * 2.0f, -1.3f, 1.3f); lookYy = Mathf.Clamp(lookYy + stroke.y * 1.4f, -.35f, .4f); if (still_ > .8f) { lookX = Mathf.Lerp(lookX, 0, 1 - Mathf.Exp(-2.2f * dt)); lookYy = Mathf.Lerp(lookYy, 0, 1 - Mathf.Exp(-2.2f * dt)); }
        bool close = phase == "슛" || jw.Shooting; var p = new Vector3(-.10f, 1.58f, close ? -3.55f : -4.15f); var d = new Vector3(0, close ? 5.4f : 4.7f, 21) - p; d = Quaternion.Euler(-lookYy * 57, lookX * 57, 0) * d; Glide(p, p + d, close ? 50 : 58, .5f, cut);
    }
    protected override void After_(float dt) { }

    // ── 시험 손 ──
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kSpace = false; press = false; if (phase == "부르기") press = calling ? sec < botT + botErr * Mathf.Lerp(.20f, .035f, skill) : t > .4f; else if (phase == "손뼉") { for (int i = 0; i < 5; i++) { float e = Mathf.Lerp(.105f, .022f, skill) * Mathf.Sin(i * 7.7f + botErr * 9 + near5) * 1.3f, at = (beat - Beat5[i]) / rate - e; if (at > -.012f && at < .055f && !(skill < .35f && (i * 13 + Mathf.FloorToInt(botErr * 50)) % 4 == 0)) press = true; } }
        else if (phase == "슛" && shooting) press = shotT > .06f + botErr * Mathf.Lerp(.30f, .05f, skill) && shotT < .4f; else if (phase == "위기" && shooting) { kSpace = Mathf.Repeat(t + botErr * 3, 3) < Mathf.Lerp(.4f, 2.7f, skill); press = shotT > Mathf.Lerp(.42f, .16f, skill) && shotT < .55f || skill < .4f && shotT < -1 && shotT > -1.1f; }
    }
}
