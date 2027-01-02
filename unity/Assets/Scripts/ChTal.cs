using System.Collections;
using UnityEngine;

// ── 백 원 말 ── 문방구 옆에 서 있는 동전 말. 흔들리는 박자에 맞춰 몸을 들썩이면 점점 크게 흔들림. 너무 세게 타면 아저씨가 말리고, 그래도 안 들으면 덜컥 꺼짐
public class Mokma : Ch
{
    protected override bool Wide => true;
    const float K = .85f, Beat_ = .8f; Transform horse; AudioSource mu, mo; float ph, amp, spd, a; Vector3 C;
    void Start()
    {
        C = transform.position; transform.rotation = Quaternion.identity; Chu("horb", transform, K); horse = Chu("horse", transform, K); Wall(C + new Vector3(0, .5f, 0), new Vector3(.52f, 1.0f, .92f)); Wall(C + new Vector3(-.255f, .3f, .53f), new Vector3(.18f, .6f, .16f)); mu = Loop(Song); mo = Loop(Hum); mu.maxDistance = 11; Rock();
    }
    // 받침 위 쇠기둥을 가운데로 앞뒤로 까딱이면서 조금씩 오르내림
    void Rock() { float g = (4.5f + 12.5f * amp) * spd; a = g * Mathf.Sin(ph); var r = Quaternion.Euler(a, 0, 0); var c = new Vector3(0, .40f, 0); horse.localPosition = c - r * c + new Vector3(0, (.010f + .024f * amp) * spd * (1 - Mathf.Cos(ph * 2)) * .5f, .0025f * a * .3f); horse.localRotation = r; }
    Vector3 Seat() => horse.TransformPoint(new Vector3(0, .885f, .045f)); Vector3 Bar(float s) => horse.TransformPoint(new Vector3(s * .150f, 1.055f, .345f)); Vector3 Slot => C + new Vector3(-.255f, .445f, .615f);

    // 「캠프타운 경마」(스티븐 포스터, 1850). 동전 말에 든 싸구려 전자 소리로
    static readonly int[] Tune = { 69, 1, 69, 1, 66, 1, 69, 1, 71, 1, 69, 1, 66, 2, 66, 3, 64, 1, 66, 3, 64, 1, 69, 1, 69, 1, 66, 1, 69, 1, 71, 1, 69, 1, 66, 2, 64, 2, 66, 1, 64, 1, 62, 4, 62, 3, 62, 1, 66, 2, 69, 2, 74, 6, 0, 2, 71, 3, 71, 1, 74, 2, 71, 2, 69, 6, 0, 2, 69, 1, 69, 1, 66, 1, 69, 1, 71, 1, 69, 1, 66, 2, 64, 1, 66, 1, 67, 1, 66, 1, 64, 1, 64, 1, 62, 2 };
    static AudioClip Song { get { int n = 0; for (int i = 1; i < Tune.Length; i += 2) n += Tune[i]; const float E = Beat_ / 4; var at = new float[n]; var hz = new float[n]; int k = 0; for (int i = 0; i < Tune.Length; i += 2) for (int j = 0; j < Tune[i + 1]; j++) { at[k] = (k - j) * E; hz[k] = Tune[i] == 0 ? 0 : 440 * Mathf.Pow(2, (Tune[i] + 12 - 69) / 12f); k++; } return Sfx.New("말 노래", n * E, (x, r) => { int q = Mathf.Min(n - 1, (int)(x / E)); float f = hz[q], s = x - at[q]; if (f <= 0) return 0; float e = Mathf.Exp(-s * 3.4f) * Mathf.Clamp01(s * 500); return (Sin(f, x) + .32f * Sin(f * 2, x) + .20f * Sin(f * 3, x)) * .20f * e; }); } }
    static AudioClip Hum => Sfx.New("말 모터", .8f, (x, r) => (Sin(60, x) * .20f + Sin(120, x) * .16f + Sin(240, x) * .05f + Rnd(r) * .035f) * (.85f + .15f * Sin(5, x)));
    static AudioClip Clunk => Sfx.New("말 덜컹", .16f, (x, r) => (Sin(96, x) * .55f + Sin(173, x) * .25f + Rnd(r) * .22f * Mathf.Exp(-x * 90)) * Mathf.Exp(-x * 30));
    static AudioClip Neigh => Sfx.New("말 히힝", .85f, (x, r) => { float f = (1150 - 620 * x) * (1 + .10f * Mathf.Sin(x * 74)); return (Mathf.Repeat(f * x, 1) < .5f ? 1 : -1) * .12f * Mathf.Clamp01(x * 60) * Mathf.Clamp01((.85f - x) * 6); });
    static AudioClip Trot => Sfx.New("말 따각", .60f, (x, r) => { float q = Mathf.Repeat(x, .15f); return Sin(Mathf.Floor(x / .15f) % 2 == 0 ? 780 : 620, q) * Mathf.Exp(-q * 70) * .4f; });

    IEnumerator Walk_(Vector3 p, float sec) { var a = T.position; var d = p - a; d.y = 0; var r0 = T.rotation; var r1 = d.sqrMagnitude > .001f ? Quaternion.LookRotation(d) : r0; b.speed = d.magnitude / sec; yield return Over(sec, u => { T.position = Vector3.Lerp(a, p, u); T.rotation = Quaternion.Slerp(r0, r1, u * 3); }); b.speed = 0; }
    void Eye(float y) { var at = C + new Vector3(-.02f, .76f + y, .05f); var e = C + new Vector3(-1.60f, 1.14f, 2.12f); t.cam.shot = new Pose(e, Quaternion.LookRotation(at - e)); t.cam.shotFov = 40; t.cam.shooting = true; t.talk.low = true; }
    protected override IEnumerator Do()
    {
        if (Purse.Won < 100) { Say("아, 백 원만 있으면 타는데."); yield return W(1); yield break; }
        // 동전 넣기
        T.rotation = Quaternion.LookRotation(new Vector3(Slot.x - T.position.x, 0, Slot.z - T.position.z)); me.Go(Acting.Lean, 3); var coin = Lump(new Color32(206, 208, 206, 255), new Vector3(.024f, .001f, .024f), true, .9f); coin.position = me.Palm; var hold = Slot + new Vector3(0, .012f, .045f); yield return Over(.40f, u => { me.reach = Vector3.Lerp(me.Palm, hold, Ease(u)); me.reachW = Ease(u); coin.position = me.Palm; coin.rotation = Quaternion.Euler(0, 0, 90); }); var c0 = coin.position; yield return Over(.16f, u => coin.position = Vector3.Lerp(c0, Slot - Vector3.forward * .02f, u * u)); Destroy(coin.gameObject); Snd("tin", .4f, 1.5f); Purse.Money(-100); Dogam.Norida("말 타기", () => t && t.walk.busy); yield return W(.12f); Snd(Clunk, .5f, 1.5f); yield return Drop(.2f); me.Go(Acting.Stand, 4);
        // 옆으로 돌아가서 올라타기
        var side = C + new Vector3(-.60f, 0, -.02f); side.y = T.position.y; yield return Walk_(C + new Vector3(-.62f, side.y - C.y, .62f), .55f); yield return Walk_(side, .42f); Eye(0); var q0 = T.rotation; yield return Over(.2f, u => T.rotation = Quaternion.Slerp(q0, Quaternion.Euler(0, 90, 0), Ease(u)));
        ph = amp = spd = 0; float push = 0; void On() { Rock(); me.shrug = 1; me.Go(Astride(.2f, .10f, 17 - a * .35f + 7 * push).Foot(.112f, .150f, -.050f, -.112f, .150f, -.050f).Tip(6, 6, 16, -16), 7); Ride(Seat(), T_(), 0); Grab(Bar(1), Bar(-1)); } Quaternion T_() => horse.rotation;
        var p0 = T.position; q0 = T.rotation; me.Go(Dip, 5); yield return W(.12f); Snd("sabak", .3f, 1.2f); yield return Over(.42f, u => { On(); float e = Ease(u); T.position = Vector3.Lerp(p0, T.position, e) + Vector3.up * .20f * Mathf.Sin(u * Mathf.PI); T.rotation = Quaternion.Slerp(q0, T.rotation, e); me.reachW *= e; me.reachW2 *= e; }); Snd("teok", .3f, .8f);
        mu.volume = .5f; mu.pitch = 1; mu.time = 0; mu.Play(); mo.volume = .35f; mo.Play(); t.talk.Hint("W S", "들썩이기", "왼쪽 단추", "말 소리", "E", "내리기"); Goal("목마", "미터", 70, 100, 125);
        float s = 0, dist = 0, over = 0, sl = 0, teased = -1; int horn = 0; bool warned = false, dead = false; Vector2 mouse = Vector2.zero; const float Len = 30; var pal = ChDan.Kid("deok"); float skill = Arg_();
        while (true)
        {
            yield return null; s += dt; bool end = s > Len || dead; spd = Mathf.MoveTowards(spd, end ? 0 : 1, dt * (end ? .75f : .9f)); mouse = Vector2.ClampMagnitude(mouse * Mathf.Exp(-6 * dt) + Pad.Stroke() * 14, 1); float f = Mathf.Clamp(Pad.Move.y + mouse.y, -1, 1); if (Robot) f = (skill > .9f || amp < .72f) ? Mathf.Sign(Mathf.Cos(ph)) : 0; push = Mathf.Lerp(push, f, 1 - Mathf.Exp(-14 * dt)); float was = Mathf.Sin(ph); ph += 6.2831853f / Beat_ * Mathf.Max(.25f, spd) * (spd > 0 ? 1 : 0) * dt; float now = Mathf.Sin(ph);
            amp = Mathf.Clamp01(amp + (f * Mathf.Cos(ph) * .60f - .13f - .10f * amp) * dt * spd); On(); if (was * now < 0 && spd > .2f) Snd(Clunk, .10f + .5f * amp, .9f + .2f * Mathf.Sign(now)); if (amp > .7f && was < now && was * now < 0) Snd(Squeak, .22f * amp, .7f);
            dist += (1.2f + 4.4f * amp) * spd * dt; sl += dt; mu.pitch = Mathf.Max(.05f, (.25f + .75f * spd) * (1 + .010f * Mathf.Sin(s * 1.7f) + .022f * amp * Mathf.Sin(s * 6.1f))); mu.volume = .5f * Mathf.Clamp01(spd * 3); mo.volume = .35f * spd; mo.pitch = .7f + .3f * spd + .15f * amp; Eye(.02f * now);
            over = Mathf.Max(0, over + (amp > .86f ? dt : -dt * .6f)); if (over > 1.3f && !warned) { warned = true; Boss("야, 살살 타라!", "그거 고치는 데 만 원이다."); } if (over > 4.4f && !dead) { dead = true; Snd(Clunk, 1, .6f); Snd("kung", .4f, 1.4f); Say("어…… 나 그냥 앉아만 있었는데."); }
            if (Robot ? s > 5 && horn < 2 && s > 5 + horn * 3 : Pad.Click) { horn++; Snd(horn % 2 == 1 ? Neigh : Trot, .8f); if (horn == 1) Say("이랴!"); }
            if (teased < 0 && s > 7 && pal && !ChDan.taken.Contains(pal) && (pal.transform.position - C).magnitude < 12) { teased = s; Tell(pal.folk, "야, 그거 애기들 타는 거잖아.", "너 몇 살이냐."); } if (teased > 0 && s > teased + 1.7f) { teased = 0; Say("너도 어제 탔잖아.", "아무도 없을 때 타려고 했는데."); }
            if (end && spd <= 0 || s > .5f && (Pad.Use || Pad.Back)) break;
        }
        mu.Stop(); mo.Stop(); spd = 0; if (dead) { yield return Over(.5f, u => On()); Boss("살살 타라 그랬지.", "오늘은 그만 타라."); yield return W(.6f); } if (s > 12) Beat("목마", dist, false, "미터", 70, 100, 125);
        var q = T.position; var r0 = T.rotation; me.reachW = me.reachW2 = 0; me.shrug = 0; me.hop = 0; me.Go(Dip, 5); yield return Over(.42f, u => { T.position = Vector3.Lerp(q, side, Ease(u)) + Vector3.up * .16f * Mathf.Sin(u * Mathf.PI); T.rotation = Quaternion.Slerp(r0, Quaternion.Euler(0, -90, 0), Ease(u)); }); Snd("tok", .3f, .8f); me.Kick(12, 60); yield return W(.15f); me.Go(Acting.Stand, 3); amp = 0; Rock(); yield return W(.2f);
    }
    static float Arg_() { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-skill"); return i >= 0 && i + 1 < a.Length && float.TryParse(a[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : .6f; }
    void Boss(params string[] s) { var j = FindAnyObjectByType<Jeom>(); if (j && j.owner) t.talk.Tell(j.owner, s[Random.Range(0, s.Length)], false, true); }
}

// ── 계단에서 용수철 ── 맨 위 칸에 놓고 윗고리를 잡아 아래로 넘겨 주면 저 혼자 걸어 내려감. 살살 넘기면 가다 말고, 확 넘기면 굴러떨어짐
public class Gyedan : Ch
{
    new static Vector3 V(float x, float y, float z = 0) => ChDan.V(x, y, z);
    public float X; const int Up = 5, N = Yongsu.N; const float H = .0027f; Yongsu y; Light fill; int row; static readonly Vector3 Rt = Vector3.right; static readonly Vector3 High = Vector3.up;
    void Start() { Wall(V(X + .72f, 3.55f, .85f), new Vector3(.98f, 1.7f, 2.30f)); }
    public override float Far(Vector3 who) => Meok.robot || Purse.Have(21) > 0 ? base.Far(who) : 99;
    // 디딤판 위 자리. -1이면 바닥. lane은 난간 쪽이 용수철, 벽 쪽이 나
    Vector3 Pt(int i, float lane) => i < 0 ? V(X + lane, 2.24f + .28f * (i + 1), .18f) : V(X + lane, 2.53f + .28f * i, .18f + .17f * (i + 1)); const float La = .33f, Lb = .70f;
    IEnumerator Hop_(Vector3 p, float yaw, float sec = .22f) { var a = T.position; var r0 = T.rotation; me.Go(Dip, 6); yield return Over(sec, u => { T.position = Vector3.Lerp(a, p, Ease(u)) + Vector3.up * .09f * Mathf.Sin(u * Mathf.PI); T.rotation = Quaternion.Slerp(r0, Quaternion.Euler(0, yaw, 0), u * 2); if (u > .4f) me.Go(Acting.Stand, 6); }); Snd("tok", .22f, .9f + .1f * Random.value); }
    // 용수철이 가는 데를 옆에서 따라감
    Vector3 eye, aim; void Eye(Vector3 p, bool cut = false) { var e = p + new Vector3(.96f, .30f, .42f); e.x = Mathf.Min(e.x, V(X - 1.02f, 0).x); var a_ = p + new Vector3(-.10f, .13f, -.04f); if (cut) { eye = e; aim = a_; } eye = Vector3.Lerp(eye, e, 1 - Mathf.Exp(-5 * dt)); aim = Vector3.Lerp(aim, a_, 1 - Mathf.Exp(-7 * dt)); t.cam.shot = new Pose(eye, Quaternion.LookRotation(aim - eye)); t.cam.shotFov = 44; t.cam.shooting = true; t.talk.low = true; if (fill) fill.transform.position = p + new Vector3(.55f, .55f, .35f); }

    // 가운데 고리 더미 B에서 자유로운 끝이 A(뒤)에서 C(앞)로 넘어감. p는 -180(뒤에 붙음) → 0(꼭대기) → 180(앞에 닿음)
    Vector3 ring; void Swing(Vector3 A, Vector3 B, Vector3 C, float p, bool back) { float k = Mathf.Abs(p) / 180, c = Mathf.Lerp(5, 12, k); var top = B + High * (H * (N - c) + .085f); var end = (p < 0 ? A : C); ring = Vector3.Lerp(top, end, Mathf.Sin(k * Mathf.PI / 2)); ring.y = Mathf.Lerp(top.y, end.y, 1 - Mathf.Cos(k * Mathf.PI / 2)); var d = Quaternion.AngleAxis(p, Rt) * High; y.Pose(B, High, N - c, ring, -d, 0, Rt, Mathf.Lerp(.040f, .17f, k), back); }
    void Flow(Vector3 B, Vector3 C, float u, bool back) { float k = (N - 12) * u; y.Pose(B, High, N - 12 - k, C, High, k, Rt, .17f, back); ring = C; }
    IEnumerator Settle(Vector3 A, Vector3 B, bool back) { yield return Over(.17f, u => { Swing(A, B, B, -180 * (1 - u * u), back); Eye(B); }); Snd("tagak", .4f, 1.1f); yield return Over(.40f, u => { float c = 5 * (1 - Mathf.Clamp01(u * 2.2f)) + .02f, w = .010f * Mathf.Exp(-u * 5) * Mathf.Sin(u * 34); y.Pose(B, High, N - c, B + High * (H * (N - c) + .001f + .070f * (1 - Mathf.Clamp01(u * 2.2f))) + new Vector3(0, w, w * .5f), -High, 0, Rt, .02f, back); Eye(B); }); y.Pose(B, High, N, B, High, 0, Rt, 0, back); }

    protected override IEnumerator Do()
    {
        if (t.Holding) { Say("이거 먹던 손으로 만지면 안 되는데."); yield return W(.8f); yield break; } y = new Yongsu(null, H / .0020f); y.go.SetActive(false); row = 0; if (!fill) { fill = new GameObject("용수철 비추는 불").AddComponent<Light>(); fill.transform.SetParent(transform, false); fill.type = LightType.Point; fill.range = 2.6f; fill.color = new Color(1, .95f, .86f); fill.shadows = LightShadows.None; } fill.intensity = .9f; fill.enabled = true; Eye(Pt(0, La) + High * .2f, true); for (int i = 0; i <= Up; i++) { if (i == 3) Eye(Pt(Up, La), false); yield return Hop_(Pt(i, Lb), 180, .20f); Eye(Pt(Mathf.Min(Up + 1, i + 2), La)); } Goal("용수철", "칸", 3, 5, 6); int round = 0; float st = Pt(Up + 1, La).y;
        while (true)
        {
            // 위 칸에 놓기
            round++; T.rotation = Quaternion.Euler(0, 163, 0); var S = Pt(Up + 1, La); me.Go(Acting.Squat, 5); me.shrug = 1; y.go.SetActive(true); bool back = false; y.Pose(Vector3.zero, High, N, Vector3.zero, High, 0, Rt, 0, false); yield return Over(.40f, u => { float e = Ease(u); var p = Vector3.Lerp(T.TransformPoint(new Vector3(-.13f, .50f, .10f)), S, e) + High * .06f * Mathf.Sin(u * Mathf.PI); y.go.transform.position = p; y.go.transform.localScale = Vector3.one * Mathf.Clamp01(u * 5); me.reach2 = p + High * (H * N + .02f); me.reachW2 = Ease(Mathf.Min(1, u * 3)); me.See(p); Eye(S); }); y.go.transform.position = Vector3.zero; Snd("tagak", .4f, .9f); y.Pose(S, High, N, S, High, 0, Rt, 0, false); t.talk.Hint("마우스", "아래로 넘기기", "E", "그만");
            // 윗고리를 잡고 넘김. 마우스 오른쪽이 아래 칸 쪽
            float p_ = 0, w = 0, s = 0; bool quit = false; float rw = new[] { 7f, 3.0f, 15f, 7.6f }[(round - 1) % 4]; while (true) { yield return null; s += dt; Eye(S); var d = Pad.Stroke(); float v = Robot ? (s > .7f ? rw * dt : 0) : (d.x - .5f * d.y) * 27 + (Pad.Move.x > .3f ? 6.5f * dt : 0); float p1 = Mathf.Clamp(p_ + v * Mathf.Rad2Deg, 0, 170); w = Mathf.Lerp(w, (p1 - p_) * Mathf.Deg2Rad / Mathf.Max(dt, .003f), 1 - Mathf.Exp(-22 * dt)); p_ = p1; Swing(S, S, Pt(Up, La), Mathf.Max(.01f, p_), false); if (p_ < 3) y.Pose(S, High, N, S, High, 0, Rt, 0, false); me.reach2 = ring + High * .015f; me.reachW2 = 1; me.See(ring); if (p_ > 104) break; if (s > .5f && !Robot && (Pad.Use || Pad.Back)) { quit = true; break; } }
            if (quit) { yield return Over(.25f, u => { p_ *= 1 - u; Swing(S, S, Pt(Up, La), Mathf.Max(.01f, p_), false); me.reachW2 = 1 - u; }); y.Pose(S, High, N, S, High, 0, Rt, 0, false); yield return Take(S); break; }
            // 넘긴 빠르기에 따라 몇 칸 가나. 1초에 5~9라디안이 딱 좋음
            t.talk.Hint(); float bad = w < 5 ? (5 - w) / 3.2f : w > 9 ? (w - 9) / 3.4f : 0; bool roll = w > 13.5f; int most = Up + 2, go = roll ? Random.Range(1, 3) : Mathf.Clamp(Mathf.RoundToInt(most - bad * 4.5f - (Random.value < .12f ? Random.Range(1, 3) : 0)), 1, most); int at = Up + 1, done = 0; Vector3 A = S, B = S; float from = p_, sp = .33f; me.shrug = 0;
            for (; done < go; done++)
            {
                var C = Pt(at - 1, La); float f0 = done == 0 ? from : -180, len = sp * (180 - f0) / 360 * (done == 0 ? 1.3f : 1); yield return Over(len, u => { Swing(A, B, C, Mathf.Lerp(f0, 180, u < .5f ? 2 * u * u : 1 - 2 * (1 - u) * (1 - u)), back); me.reachW2 = Mathf.MoveTowards(me.reachW2, 0, dt * 7); me.See(ring); Eye(Vector3.Lerp(B, C, u * .6f)); }); Snd("tagak", .34f, Random.Range(.95f, 1.1f)); Snd(Yongsu.Rat, .22f, 1.15f); yield return Over(.21f, u => { Flow(B, C, u, back); me.See(C); Eye(Vector3.Lerp(B, C, .6f + .4f * u)); }); A = B; B = C; at--; back = !back; sp = Mathf.Max(.27f, sp - .008f);
            }
            if (roll)
            {
                // 굴러떨어짐. 칸마다 통통 튀면서 늘어지고 엉킴
                Say("어어!", "아, 너무 세게 밀었나."); float ang = -180; int to = Mathf.Max(-2, at - 6); var c0 = B; for (int i = at - 1; i >= to; i--) { var c1 = Pt(Mathf.Max(i, -2), La) + High * .035f; float a0 = ang; ang += 170; yield return Over(.17f, u => { var c = Vector3.Lerp(c0, c1, u) + High * .11f * Mathf.Sin(u * Mathf.PI); y.tangle = Mathf.MoveTowards(y.tangle, .55f, dt * .8f); var d = Quaternion.AngleAxis(Mathf.Lerp(a0, ang, u), Rt) * High; y.Pose(c - d * .05f, d, 9, c + d * .06f + Rt * .02f, -d, 9, Rt, .06f, back); me.See(c); Eye(c); }); Snd("tagak", .5f, Random.Range(.7f, 1)); Snd(Yongsu.Rat, .3f, .9f); c0 = c1; if (i <= -2) break; } B = c0 - High * .035f; at = -2;
            }
            else { yield return Settle(A, B, back); }
            int n = Up + 1 - Mathf.Max(at, -1); if (roll) { row = 0; yield return W(.3f); me.Face(4); Say("이거 엉키면 못 쓰는데."); yield return W(.7f); me.Face(0); } else if (at < 0) { Snd("yay", .3f); me.Face(2); row++; if (!Beat("용수철", n, false, "칸", 3, 5, 6)) { if (row > 1) Say(row == 2 ? "두 번 연속!" : row == 3 ? "세 번 연속!" : row + "번 연속!"); else Say("얘 진짜 혼자 걸어가네."); } yield return W(.8f); me.Face(0); } else { row = 0; if (!Beat("용수철", n, false, "칸", 3, 5, 6)) Say(w < 5 ? "너무 살살 밀었나." : "왜 거기서 서.", "아, 조금만 더 가지."); yield return W(.6f); }
            // 내려가서 주워 옴
            me.Off(); t.talk.Hint("왼쪽 단추", "다시 하기", "E", "그만"); s = 0; bool again = false; while (true) { yield return null; s += dt; Eye(B); if (Robot ? s > .4f : Pad.Click) { again = !Robot || round < 4; break; } if (s > .3f && (Pad.Use || Pad.Back)) break; } t.talk.Hint(); int down = Mathf.Clamp(at, -1, Up); for (int i = Up - 1; i >= down; i--) { yield return Hop_(i < 0 ? V(X + Lb, 2.16f, .18f) : Pt(i, Lb), i == down ? 60 : 0, .17f); Eye(B); } yield return Take(B); if (!again) break; for (int i = down + 1; i <= Up; i++) { yield return Hop_(Pt(i, Lb), 180, .17f); Eye(Pt(Mathf.Min(Up + 1, i + 1), La)); }
        }
        if (y != null && y.go) Destroy(y.go); fill.enabled = false; Unshot(); int k = Up; while (k >= 0 && Pt(k, 0).y > T.position.y + .05f) k--; for (int i = k - 1; i >= 0; i--) yield return Hop_(Pt(i, Lb), 0, .17f); if (T.position.y > .25f || T.position.z < V(0, 2.2f).z) yield return Hop_(V(X + .50f, 2.05f, .18f), 0, .2f); me.Off();
    }
    // 집어서 주머니로
    IEnumerator Take(Vector3 p)
    {
        var d = p - T.position; float low = p.y - T.position.y; d.y = 0; if (d.sqrMagnitude > .01f) { var r0 = T.rotation; var r1 = Quaternion.LookRotation(d); yield return Over(.12f, u => T.rotation = Quaternion.Slerp(r0, r1, u)); } me.Go(low > .1f ? Acting.Squat : Acting.Pick, 5); var h = p + High * (H * N + .01f); yield return Hand(h, .28f); Snd("tagak", .3f, 1.3f); float tg = y.tangle; yield return Over(.32f, u => { float e = Ease(u); var q = Vector3.Lerp(p, T.TransformPoint(new Vector3(.15f, .52f, .06f)), e); y.tangle = tg * (1 - e); y.Pose(q, High, N, q, High, 0, Rt, 0, false); me.reach = q + High * (H * N + .01f); y.go.transform.localScale = Vector3.one; }); y.go.SetActive(false); y.tangle = 0; me.reachW = 0; me.Off();
    }
}
