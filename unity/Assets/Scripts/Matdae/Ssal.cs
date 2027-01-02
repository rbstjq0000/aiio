using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 쌀보리. 한 사람이 두 손을 벌리고, 한 사람이 주먹을 넣었다 뺌. "쌀"일 때 잡으면 잡은 것, "보리"일 때 잡으면 속은 것
// 넣을 때: 주먹이 마우스를 그대로 따라감. 왼쪽 단추를 누르고 넣으면 쌀, 그냥 넣으면 보리. 바닥까지 콕 찍고 나오면 두 점
// 잡을 때: 왼쪽 단추로 꽉. 마지막에 한 말이 진짜("쌀보리"는 보리, "보리쌀"은 쌀). 덕배는 쌀 하기 전에 얼굴에 티가 남
public class Ssal : Chaek
{
    public static float hard = .3f; const int Throws = 9, Turns = 4; const float Limit = 17;
    protected override string[] Hello => new[] { "너 손 빠르냐? 쌀보리 하자.", "야, 주먹 줘 봐. 나 이거 다 잡는다." }; protected override string[] Again => new[] { "나 손톱 깎고 왔다. 다시 앉아.", "너 어디 가냐. 손 줘 봐." };
    static AudioClip Puk => Sfx.New("쌀 퍽", .16f, (t, r) => Mathf.Sin(6.2832f * (150 * t - 220 * t * t)) * .7f * Mathf.Exp(-t * 34) + ((float)r.NextDouble() - .5f) * (.8f * Mathf.Exp(-t * 90) + .2f * Mathf.Exp(-t * 26))); static AudioClip Teok => Sfx.New("쌀 턱", .22f, (t, r) => ((float)r.NextDouble() - .5f) * (1.6f * Mathf.Exp(-t * 80) + .8f * Mathf.Exp(-Mathf.Abs(t - .016f) * 170)) + Mathf.Sin(6.2832f * 170 * t) * .55f * Mathf.Exp(-t * 30));
    protected override float Big => .90f;      // 손이 작으면 팔만 길어 보임. 두 손 사이도 이만큼 벌려야 안 뚫음
    const float Hy = .150f; float fist, fistV, side, shut, shutAt = -1, gone, open_ = 1, closeT; bool inside, rice, deep, stuck_; int n, turn, mine0, streak; float t0, slack; string word = ""; int caught, fooled, lost; float hisReact = -1; bool hisShut; float blink; bool again; float jit; Vector2 slip;
    // 자리는 넣는 쪽에서 본 것. 0이 손 밖, 1이 손바닥 바닥
    static readonly float[] Bowl = { -.075f, .000f }; float FistX(int w) => w == 0 ? Mathf.LerpUnclamped(-.222f, -.010f, fist) : Mathf.LerpUnclamped(.205f, -.065f, fist); int Who_ => turn % 2;      // 0이면 내가 넣음

    protected override void Set() { base.Set(); Chaeksang.On(this); }
    protected override IEnumerator Match()
    {
        Wipe(); score[0] = score[1] = 0; caught = fooled = lost = 0; yield return SitDown(); Eye(true); hud.bigX = -480; for (turn = 0; turn < Turns; turn++) yield return Turn_(); hud.bigX = 0; Fingers(him, -1, -1); him.reachW = him.reachW2 = 0; son.Hide(); left.Hide(); int w = score[0] > score[1] ? 0 : score[1] > score[0] ? 1 : -1; hard = Mathf.Clamp(hard + (w == 0 ? .12f : w == 1 ? -.12f : 0), .05f, .95f); last = $"쌀보리 {score[0]} 대 {score[1]}, 잡음 {caught}, 속음 {fooled}, 놓침 {lost}"; hud.Tag();
        yield return Result(w, $"{score[0]} 대 {score[1]}", w >= 0 ? null : Malssi.Itda(foe, "비김", Nori_) ? Malssi.All(foe, "비김", Nori_) : new[] { "비겼네." });
    }
    void Tag_() => hud.Tag($"쌀 {score[0]} : {score[1]}", $"{(Who_ == 0 ? "내" : foe)} 차례 {Mathf.Min(n + 1, Throws)}/{Throws}");
    void Cam_(float sec) { if (Who_ == 0) cam.To(new Vector3(-.475f, .490f, .030f), new Vector3(.030f, .142f, 0), 46, sec, .1f); else cam.To(new Vector3(-.485f, .480f, 0), new Vector3(.040f, .145f, 0), 47, sec, .1f); }

    IEnumerator Turn_()
    {
        n = 0; fist = fistV = 0; inside = rice = deep = stuck_ = hisShut = false; shut = 0; shutAt = -1; word = ""; streak = 0; slip = Vector2.zero; hisReact = -1; phase = "바꿈"; Tag_(); Cam_(turn == 0 ? .5f : .35f); Fingers(him, -1, -1, 0); Malhae(1, Who_ == 0 ? "잡을차례" : "넣을차례", true); if (Who_ == 0) { Sibeom.Jjokji(hud, "Ssal 넣기", 5.5f, foe); talk.Hint("마우스", "주먹 넣기", "왼쪽 단추 꾹", "쌀 하기"); } else talk.Hint("왼쪽 단추", "꽉 잡기");
        for (float t = 0; t < 1.0f; t += Time.deltaTime) { Hands_(Time.deltaTime); yield return null; } phase = Who_ == 0 ? "넣기" : "잡기"; t0 = Time.time; slack = 0; plan = null; again = false;
        while (n < Throws && !again && (Who_ == 1 || Time.time - t0 < Limit)) { float dt = Time.deltaTime; if (Who_ == 0) Mine(dt); else yield return His(); Hands_(dt); if (Who_ == 0) hud.Bar(0, 1 - (Time.time - t0) / Limit); yield return null; } hud.Bar(0, -1); phase = "쉼"; for (float t = 0; t < .8f; t += Time.deltaTime) { if (!stuck_) fist = Mathf.Lerp(fist, -.1f, 1 - Mathf.Exp(-9 * Time.deltaTime)); Hands_(Time.deltaTime); yield return null; } stuck_ = false;
    }

    // ── 내가 넣기 ──
    void Mine(float dt)
    {
        var at = new Vector3(FistX(0), Hy, side); float was = fist; if (!stuck_) { var d = Slide(at, Vector3.up, Pad.Stroke(), 1.15f); fist = Mathf.Clamp(fist + d.x / .212f, -.25f, 1.03f); side = Mathf.Clamp(side + d.z * .5f, -.035f, .035f); side *= Mathf.Exp(-3 * dt); if (hisShut && was < .42f && fist > .42f) { fist = .42f; if (closeT > .1f) { closeT = 0; Sfx.Play(ear, Puk, .5f, 1.3f); } } } fistV = Mathf.Lerp(fistV, (fist - was) / Mathf.Max(dt, .001f), 1 - Mathf.Exp(-40 * dt)); closeT += dt; slack += dt;
        if (!inside && !hisShut && fist > .46f && fistV > 0)
        {
            inside = true; deep = false; rice = Held; word = rice ? "쌀!" : "보리!"; Speak(0, word); float sk = Mathf.Clamp01(.05f + hard * .95f); streak = rice ? 0 : streak + 1; float lag = Mathf.Lerp(.36f, .185f, sk) + Random.Range(-.03f, .05f) + Mathf.Min(3, streak) * .012f - (slack > 1.1f ? .05f : 0); hisReact = rice ? Random.value < Mathf.Lerp(.80f, .97f, sk) ? lag : 9 : Random.value < Mathf.Lerp(.30f, .09f, sk) + (slack > 1.1f ? .08f : 0) ? lag * .9f : 9; slack = 0;
        }
        if (inside) { if (!deep && fist > .94f) { deep = true; Sfx.Play(ear, Puk, .6f, .95f); Rumble(.3f, .05f); cam.Shake(.06f); if (him.Mood != 3) him.Face(3); } hisReact -= dt; if (hisReact <= 0 && hisReact > -1) { hisReact = -5; hisShut = true; closeT = 0; Sfx.Play(ear, Teok, .7f); if (rice) { stuck_ = true; fist = Mathf.Clamp(fist, .55f, .95f); lost++; Got_(1); return; } fooled++; score[0]++; him.Face(3); Snd("ting", .4f); Malhae(1, "속음", true); } if (fist < .40f) { inside = false; n++; hisReact = -5; if (rice) { int p = deep ? 2 : 1; score[0] += p; if (p == 2) hud.Big("+2", .55f, Gold); Snd("ting", .45f, p == 2 ? 1.25f : 1); him.Face(4); if (Random.value < .35f) Malhae(1, "놓침"); } else if (!hisShut) him.Face(0); Tag_(); } }
        else if (hisShut && closeT > .45f && fist < .4f) { hisShut = false; him.Face(0); }
    }
    void Got_(int by) { again = true; cam.Shake(.30f); Thud(.07f); Rumble(.8f, .12f); int k = Random.value < .35f ? 0 : 1; Malhae(k, k == by ? "잡음" : "잡힘", true); if (by == 1) { him.Face(2); last = $"{turn + 1}번 넣다가 잡힘 {score[0]}:{score[1]}, {n}번 만에"; } else { Snd("ting", .6f); him.Face(3); last = $"{turn + 1}번 잡음 {score[0]}:{score[1]}, {n}번 만에"; } }
    void Speak(int w, string s) { talk.Tell(Body(w).Head, s, w == 0, true); Voice.Say(w == 0 ? mouth0 : mouth1, s, w == 0 ? 1.10f : .94f, .42f); }

    // ── 덕배가 넣기 ── 박자를 탔다가 바꿈
    List<(string say, bool rice, float gap)> plan; int at_; IEnumerator His()
    {
        if (plan == null || at_ >= plan.Count) { plan = Song(); at_ = 0; } var p = plan[at_++]; float sk = Mathf.Clamp01(.05f + hard * .95f), speed = Mathf.Lerp(.150f, .085f, sk), stay = Mathf.Lerp(.15f, .055f, sk); bool two = p.say.Length > 3; rice = p.rice;
        // 쌀 하기 전에 눈을 가늘게 뜸. 잘할수록 티가 덜 나고, 가끔은 보리에도 그럼
        bool tell = p.rice ? Random.value < Mathf.Lerp(.90f, .45f, sk) : Random.value < Mathf.Lerp(.05f, .25f, sk); for (float t = 0; t < p.gap; t += Time.deltaTime) { if (tell && t > p.gap - .24f) him.Face(5); else if (him.Mood == 5) him.Face(0); fist = Mathf.Lerp(fist, tell && t > p.gap - .16f ? -.16f : 0, 1 - Mathf.Exp(-14 * Time.deltaTime)); Hands_(Time.deltaTime); if (Grab(false)) yield break; yield return null; }
        string first = two ? p.rice ? "보리" : "쌀" : p.say; Speak(1, two ? first : p.say); inside = false; deep = false; if (two) for (float t = 0; t < .13f; t += Time.deltaTime) { fist = Mathf.Lerp(fist, .22f, 1 - Mathf.Exp(-16 * Time.deltaTime)); Hands_(Time.deltaTime); if (Grab(false)) yield break; yield return null; }
        float f0 = fist; for (float t = 0; t < speed; t += Time.deltaTime) { fist = Mathf.Lerp(f0, .97f, Mathf.Pow(t / speed, .8f)); if (!inside && fist > .42f) { if (two) Speak(1, p.say); if (shut > .6f) { Sfx.Play(ear, Puk, .5f, 1.3f); fist = .38f; break; } inside = true; } Hands_(Time.deltaTime); if (inside && Grab(true)) yield break; if (!inside && Grab(false)) yield break; yield return null; }
        if (inside) { Sfx.Play(ear, Puk, .55f); Rumble(.25f, .05f); cam.Shake(.05f); for (float t = 0; t < stay; t += Time.deltaTime) { fist = .97f; Hands_(Time.deltaTime); if (Grab(true)) yield break; yield return null; } } f0 = fist; for (float t = 0; t < speed * 1.15f; t += Time.deltaTime) { if (inside && shutAt >= 0) { Hands_(Time.deltaTime); Grab(false); t -= Time.deltaTime; yield return null; continue; }      /* 보리를 잡았으면 펴질 때까지 주먹이 못 나감 */
            fist = Mathf.Lerp(f0, 0, t / (speed * 1.15f)); Hands_(Time.deltaTime); if (Grab(inside && fist > .36f)) yield break; if (fist < .36f && inside) { inside = false; if (p.rice) { score[1]++; lost++; Snd("aww", .2f, 1.2f); him.Face(2); if (Random.value < .3f) StartCoroutine(After(.15f, () => { if (phase == "잡기") Speak(1, "메롱"); })); } } yield return null; }
        fist = 0; n++; Tag_(); if (him.Mood == 5) him.Face(0);
    }
    List<(string, bool, float)> Song() { float sk = Mathf.Clamp01(hard), g = Mathf.Lerp(.46f, .24f, sk); float G() => g * Random.Range(.85f, 1.2f); return Random.Range(0, 5) switch { 0 => new List<(string, bool, float)> { ("보리!", false, G()), ("보리!", false, G()), ("쌀!", true, G()) }, 1 => new List<(string, bool, float)> { ("쌀!", true, G() + .5f), ("보리!", false, G()) }, 2 => new List<(string, bool, float)> { ("보리!", false, G()), ("쌀보리!", false, G() * .8f), ("쌀!", true, G() * .7f) }, 3 => new List<(string, bool, float)> { ("보리!", false, G() * .7f), ("보리!", false, G() * .7f), ("보리!", false, G() * .7f), ("쌀!", true, G() * 1.9f) }, _ => new List<(string, bool, float)> { ("보리!", false, G()), ("보리쌀!", true, G() + .2f) } }; }
    // 내가 꽉 쥐기. in_이면 주먹이 안에 있음
    bool Grab(bool in_) { if (shutAt >= 0) { shutAt += Time.deltaTime; if (shutAt > .42f) shutAt = -1; return false; }      /* 쥐고만 있을 수는 없음. 저절로 펴지고 다시 눌러야 쥠 */ if (!Click) return false; shutAt = 0; if (!in_) { score[1]++; fooled++; Sfx.Play(ear, Teok, .4f, 1.25f); Tag_(); him.Face(2); if (Random.value < .5f) Malhae(1, "헛잡음"); return false; } Sfx.Play(ear, Teok, .85f); if (rice) { stuck_ = true; caught++; Got_(0); return true; } fooled++; score[1]++; Tag_(); him.Face(2); Malhae(1, "보리잡음", true); Rumble(.4f, .08f); return false; }

    // ── 손 그리기 ── 벌린 손은 조개처럼 입을 벌리고, 쥐면 주먹을 감쌈
    void Hands_(float dt)
    {
        jit += dt; int w = Who_; float fx = FistX(w); bool sh = w == 0 ? hisShut : shutAt >= 0 || stuck_; shut = Mathf.MoveTowards(shut, sh ? 1 : 0, dt * (sh ? 19 : 6)); var shake_ = stuck_ ? new Vector3(Mathf.Sin(jit * 46), Mathf.Sin(jit * 39 + 1), Mathf.Sin(jit * 43 + 2)) * .004f : Vector3.zero;
        if (w == 0)
        {
            son.Palm(W(new Vector3(fx - .018f, Hy + .004f, side) + shake_), stage.TransformDirection(new Vector3(1, -.06f, .10f)), stage.TransformDirection(new Vector3(.02f, .92f, -.38f)), Son.Fist); left.Hide();
            float g = Mathf.Lerp(.062f, .036f, shut), bx = Bowl[1] - .012f * shut + (stuck_ ? 0 : .006f * Mathf.Sin(jit * 2.2f)); var c = new Vector3(bx, Hy - .012f, side * .6f) + shake_; him.reach = W(c + new Vector3(0, 0, g)); him.reach2 = W(c - new Vector3(0, 0, g)); him.reachW = him.reachW2 = Mathf.MoveTowards(him.reachW, 1, dt * 5); Fingers(him, Mathf.Lerp(.10f, .74f, shut), Mathf.Lerp(.10f, .74f, shut), 1, .45f * (1 - shut)); him.Go(Hak.Sit(9 + 5 * shut, .86f, .30f), 5, .8f); him.See(phase is "넣기" ? W(new Vector3(-.10f, Hy, 0)) : cam.transform.position);
        }
        else
        {
            var c = new Vector3(Bowl[0], Hy - .006f, 0) + shake_; float o = 1 - shut; son.Palm(W(c + new Vector3(-.004f + .014f * shut, 0, -Mathf.Lerp(.057f, .085f, o))), stage.TransformDirection(new Vector3(.92f, .30f + .16f * o, -.62f * o + .30f * shut)), stage.TransformDirection(new Vector3(.62f * o - .12f, -.10f, -1)), Son.Pose.Mix(Son.Cup, Son.Grab, shut)); left.Palm(W(c + new Vector3(-.004f + .014f * shut, 0, Mathf.Lerp(.057f, .085f, o))), stage.TransformDirection(new Vector3(.92f, .30f + .16f * o, .62f * o - .30f * shut)), stage.TransformDirection(new Vector3(.62f * o - .12f, -.10f, 1)), Son.Pose.Mix(Son.Cup, Son.Grab, shut));
            { float back = 1 - Mathf.Clamp01(fist * 2.6f); him.reach = W(new Vector3(fx + .012f - .02f * back, Hy + .004f - .045f * back, .085f * back) + shake_); }      // 뺀 주먹은 자기 오른쪽 가슴 앞에. 가운데로 당기면 팔이 턱 밑에서 접힘
            him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 5); him.reachW2 = Mathf.MoveTowards(him.reachW2, 0, dt * 5); Fingers(him, 1, -1, 1); him.Go(Hak.Sit(7 + 9 * Mathf.Clamp01(fist), .80f, .28f), 6, .85f); him.See(cam.transform.position);
        }
    }

    // ── 두는 손 ──
    float bt, bWait = .3f, bTo, bSpeed, bAt = -1; bool bRice, bIn; int bRun; string bw = ""; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; float dt = Mathf.Max(.001f, Time.deltaTime); if (phase == "넣기")
        {
            if (stuck_) return; bt += dt; if (!bIn && bt > bWait) { bIn = true; bt = 0; bRice = bRun >= Mathf.Lerp(0, 2, skill) && Random.value < .65f || bRun > 3; bRun = bRice ? 0 : bRun + 1; bTo = bRice && Random.value < Mathf.Lerp(.1f, .35f, skill) ? 1 : .72f; bSpeed = Mathf.Lerp(4.2f, 11.5f, skill) * Random.Range(.85f, 1.1f); } press = bIn && bRice; float want = bIn ? bTo : -.02f; if (bIn && fist > bTo - .06f) { bIn = false; bt = 0; bWait = Random.Range(.16f, .42f) + (1 - skill) * .2f; want = -.02f; } if (!bIn && fist > .3f) press = bRice; float v = Mathf.Clamp((want - fist) * 26, -bSpeed, bSpeed); var one = Slide(new Vector3(FistX(0), Hy, side), Vector3.up, new Vector2(0, Ttara.Px), 1.15f); mv = new Vector2(0, Mathf.Clamp(v * dt * .212f / Mathf.Max(1e-5f, one.x), -200, 200)); return;
        }
        if (phase != "잡기") { bAt = -1; return; } if (inside && !bIn) { bIn = true; bool wrong = Random.value < Mathf.Lerp(.28f, .03f, skill); bAt = rice != wrong ? Mathf.Lerp(.40f, .17f, skill) + Random.Range(-.03f, .04f) : -1; } if (!inside) { bIn = false; if (Random.value < dt * Mathf.Lerp(.15f, .01f, skill)) press = true; } if (bAt >= 0) { bAt -= dt; if (bAt < 0 && fist > .2f) press = true; }
    }
    protected override void Wipe() { base.Wipe(); Fingers(him, -1, -1); fist = 0; stuck_ = false; }
}
