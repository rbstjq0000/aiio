using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 묵찌빠 기계. 문방구 앞에서 백 원씩 다섯 번. 이기면 숫자판 불이 돌고, 단추를 눌러 세운 숫자만큼 메달이 나옴. 덕배랑 번갈아 해서 메달 많은 쪽이 이김
// 기계마다 버릇이 있어서 잘 보면 다음에 뭘 낼지 짐작이 감. 숫자판은 누른 데서 늘 다섯 칸 더 가서 섬
public class Muk : Noli
{
    public Material keyMat; public Material[] lit; public Mesh quad; public static readonly int[] Ring_ = { 1, 2, 1, 4, 2, 1, 7, 2, 1, 4, 1, 20 }; public const int Slide = 5; static readonly string[] Say_ = { "묵", "찌", "빠" }, Habit = { "방금 낸 손을 또 냄", "방금 낸 걸 이기는 손을 냄", "묵, 찌, 빠 차례로 냄" };
    readonly Renderer[] hand = new Renderer[3], num = new Renderer[12], word = new Renderer[3]; readonly float[] glow = new float[18]; MaterialPropertyBlock b; readonly Transform[] key = new Transform[3]; readonly float[] down = new float[3]; readonly List<Transform> pile = new List<Transform>(); int prev = -1, habit, who, coins, spinAt; float drift = .18f; [HideInInspector] public int[] medal = new int[2]; [HideInInspector] public Vector2 finger; [HideInInspector] public string now = ""; readonly List<int> seen = new List<int>(); static float skill1 = .45f; float hisT; const float FaceX = -.128f;
    protected override string[] Hello => new[] { "너 백 원짜리 있냐? 나 이 기계 잘 안다.", "어제 여기서 육 학년 형이 스무 개 땄다." }; protected override string[] Again => new[] { "나 백 원 주웠다. 또 하자.", "너 아직 동전 남았지? 일로 와." };
    protected override Vector3 Stand_(int w) => w == 0 ? new Vector3(-.60f, 0, 0) : new Vector3(-.50f, 0, .52f); protected override float Turn(int w) => w == 0 ? 90 : 118; protected override Vector3 Fore(int w) => Vector3.right; protected override Acting.Pose Rest => Acting.Watch; protected override float Big => 1.2f; protected override Vector3 Arm => new Vector3(.20f, -.26f, .10f);
    protected override Vector3[] Way(Vector3 from) => new[] { new Vector3(-1.0f, 0, 0) }; protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(-1.0f, 0, .6f) }; protected override int Goal => 1;
    public override float Far(Vector3 who_) { var p = L(who_); return Mathf.Max(0, new Vector2(p.x + .5f, p.z).magnitude - .35f); }
    static readonly Quaternion Tilt = Quaternion.Euler(0, 0, -9.2f);
    protected override void Set()
    {
        b = new MaterialPropertyBlock(); for (int i = 0; i < 3; i++) key[i] = Part("mkey" + i, new Vector3(-.215f, .672f, -(i - 1) * .115f), keyMat); var face = new GameObject("불판").transform; face.SetParent(stage, false); face.localPosition = new Vector3(-.1365f, .865f, 0); face.localRotation = Tilt;
        Renderer Q(int m, Vector2 p, float s) { var o = Put("불", quad, lit[m], new Vector3(0, p.y, -p.x), face); o.localRotation = Quaternion.LookRotation(Vector3.right, Vector3.up); o.localScale = Vector3.one * s; var r = o.GetComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return r; }
        for (int i = 0; i < 3; i++) { hand[i] = Q(i, new Vector2((i - 1) * .088f, .028f), .088f); word[i] = Q(3 + i, new Vector2((i - 1) * .076f, -.056f), .078f); } for (int i = 0; i < 12; i++) { float x, y; if (i < 5) { x = (i - 2) * .072f; y = .134f; } else if (i < 6) { x = .148f; y = .062f; } else if (i < 7) { x = .148f; y = -.064f; } else if (i < 11) { x = (8.5f - i) * .080f; y = -.134f; } else { x = -.148f; y = 0; } num[i] = Q(6 + System.Array.IndexOf(new[] { 1, 2, 4, 7, 20 }, Ring_[i]), new Vector2(x, y), i == 11 ? .066f : .052f); } Lamps(0);
    }
    void On(int i, float v) => glow[i] = v; void Dark() { for (int i = 0; i < 18; i++) glow[i] = 0; }
    readonly float[] seenG = new float[18]; void Lamps(float dt) { for (int i = 0; i < 18; i++) { seenG[i] = Mathf.Lerp(seenG[i], glow[i], dt <= 0 ? 1 : 1 - Mathf.Exp(-26 * dt)); var r = i < 3 ? hand[i] : i < 6 ? word[i - 3] : num[i - 6]; b.SetColor("_BaseColor", Color.white * Mathf.Lerp(.42f, 1.75f, seenG[i])); r.SetPropertyBlock(b); } }
    protected override void Tick(float dt) { if (phase == "") return; Lamps(dt); for (int i = 0; i < 3; i++) { down[i] = Mathf.MoveTowards(down[i], 0, dt * 6); key[i].localPosition = new Vector3(-.215f, .672f - .010f * down[i], -(i - 1) * .115f); } }
    protected override void Idle() { float t = Time.time; Dark(); int k = (int)(t * 7) % 12; On(6 + k, .8f); On((int)(t * 1.5f) % 3, .7f); Lamps(Time.deltaTime); }
    protected override void Keep() { if (fp) return; Who(0); Who(1); Add(W(new Vector3(-.1f, 1.08f, .2f)), .9f); Add(W(new Vector3(-.1f, 1.08f, -.2f)), .9f); }
    protected override void Side(float sec) => cam.To(new Vector3(-1.85f, 1.18f, -.80f), new Vector3(-.36f, .74f, .16f), 42, sec);

    void Fingers(float dt) { var at = new Vector3(-.215f + finger.x,   .704f - .020f * Mathf.Max(down[0], down[1], down[2]), finger.y); son.Put(W(at), stage.TransformDirection(new Vector3(1, 0, .18f)), Son.Point, -8, 38, Son.Point); }
    int Over_() { int k = Mathf.Clamp(Mathf.RoundToInt(-finger.y / .115f) + 1, 0, 2); return k; }      /* 단추 사이를 눌러도 가까운 쪽이 눌림 */
    void Move_(float dt) { finger += Slide2(finger, .70f, Pad.Stroke()); finger = new Vector2(Mathf.Clamp(finger.x, -.05f, .06f), Mathf.Clamp(finger.y, -.17f, .17f)); Fingers(dt); }
    bool wasHeld; bool Press(int w, out int k) { k = -1; if (w == 0) { bool p = Held && !wasHeld; wasHeld = Held; if (!p) return false; k = Over_(); if (k < 0) return false; } else { Vector2 m = default; bool q = false; float wh = 0; hisT += Time.deltaTime; Brain(skill1, hisT, ref m, ref q, ref wh); if (!q) return false; k = want < 0 ? 1 : want; } down[k] = 1; Snd("click", .7f, .9f); return true; }

    int Next() { int r = Random.Range(0, 3); if (prev < 0 || Random.value > .74f) return r; return habit switch { 0 => prev, 1 => (prev + 2) % 3, _ => (prev + 1) % 3 }; }      // 0 묵 1 찌 2 빠. 묵은 찌를, 찌는 빠를, 빠는 묵을 이김
    static int Beat(int a, int c) => a == c ? 0 : (a + 1) % 3 == c ? 1 : -1;
    protected override IEnumerator Match()
    {
        Wipe(); habit = Random.Range(0, 3); prev = -1; angry = 0; seen.Clear(); medal[0] = medal[1] = 0; coins = 5; who = 0; Dark(); if (!met) { met = true; Malhae(1, "소문", true); yield return new WaitForSeconds(1.3f); }
        for (int c = 0; c < 10; c++) { who = c % 2; coins = 5 - c / 2; hisBang = Random.value < skill1 ? 1 : 0; yield return Coin_(); } last = $"메달 나 {medal[0]}, 덕배 {medal[1]}, 버릇: {Habit[habit]}"; int w = medal[0] > medal[1] ? 0 : medal[1] > medal[0] ? 1 : -1; score[0] = w == 0 ? 1 : 0; score[1] = w == 1 ? 1 : 0; hud.Tag();
        yield return Result(w, $"{medal[0]} 대 {medal[1]}", w >= 0 ? null : Malssi.Itda(foe, "비김", Nori_) ? Malssi.All(foe, "비김", Nori_) : new[] { "비겼네." }); skill1 = Mathf.Clamp(skill1 + (w == 0 ? .12f : w == 1 ? -.10f : 0), .1f, .95f);
    }
    void Tally() => hud.Tag($"메달 {medal[0]} : {medal[1]}", $"{(who == 0 ? "내" : foe)} 차례, 동전 {coins}개");
    IEnumerator Coin_()
    {
        Tally(); wasHeld = true; hisT = 0; if (who == 0) { phase = "0동전"; Eye(true); cam.To(new Vector3(-.78f, 1.20f, 0), new Vector3(-.18f, .755f, 0), 48, .5f, .12f); finger = new Vector2(0, 0); } else { phase = "1동전"; Eye(true); son.Hide(); cam.To(new Vector3(-.74f, 1.16f, -.26f), new Vector3(-.17f, .77f, .05f), 50, .5f); me.Go(Acting.Watch); him.Go(Lean_); StartCoroutine(Reach(him, W(new Vector3(-.215f, .73f, .115f)), .3f)); }
        Snd("coin", .7f); yield return new WaitForSeconds(.45f); int kind = 0; bool again = false; if (who == 0) talk.Hint("마우스", "고르기", "왼쪽 단추", "누르기");
        while (true)
        {
            phase = who + "내기"; if (!again) Tally(); now = "내기"; hisT = 0; want = -1; int mine = -1, pre = -1; float t = 0, beat = 0; int n = 0; Dark(); while (mine < 0) { float dt = Time.deltaTime; t += dt; beat -= dt; if (beat < 0) { beat = .13f; n++; for (int i = 0; i < 3; i++) On(i, i == n % 3 ? .8f : 0); Snd("tok", .12f, 1.2f + .15f * (n % 3)); } if (who == 0) Move_(dt); if (Press(who, out int k)) pre = k; if (pre >= 0 && t > .25f) mine = pre;      /* 일찍 누른 것도 버리지 않고 바로 이어서 냄 */
                yield return null; }
            now = "봄"; int its = Next(); prev = its; seen.Add(its); Dark(); On(its, 1); Snd(again ? "ttak" : "ttak", .4f, 1.4f); hud.Tag($"{Say_[mine]} : {Say_[its]}", $"{(who == 0 ? "나" : foe)} : 기계"); kind = Beat(mine, its); On(3 + (kind == 1 ? 0 : kind == 0 ? 1 : 2), 1); for (float x = 0; x < (kind == 0 ? .55f : .7f); x += Time.deltaTime) { if (who == 0) Move_(Time.deltaTime); yield return null; } if (kind != 0) break; again = true; Snd("ting", .3f, .8f);
        }
        if (kind < 0) { phase = who + "졌음"; Snd("lose", .35f, 1.3f); last = $"{(who == 0 ? "나" : "덕배")} 짐"; if (who == 1) him.Face(4); if (who == 1 || Random.value < .5f) Malhae(who, "돈날림"); yield return Wait_(.8f); }
        else
        {
            phase = who + "숫자"; now = "숫자"; hisT = 0; Snd("yay", .4f, 1.5f); Dark(); On(3, 1); if (who == 0) talk.Hint("왼쪽 단추", "멈추기"); bang = 0; float bangT = 0; bool fired = false; float at = Random.Range(0, 12), t = 0; spinAt = (int)at; int stop = -1; bool pr = false; float left = 0; wasHeld = true; const float Fast = 11.5f;
            while (true) { float dt = Time.deltaTime; t += dt; float sp = stop < 0 ? Fast : Mathf.Lerp(2.2f, Fast * .8f, Mathf.Clamp01(left / Slide)); at += sp * dt; int k = (int)at; if (k != spinAt) { spinAt = k; Snd("click", .30f, 1.6f + (k % 12 == 11 ? .5f : 0)); if (stop >= 0) left--; } for (int i = 0; i < 12; i++) On(6 + i, i == k % 12 ? 1 : i == (k + 11) % 12 ? .3f : 0); if (who == 0) Move_(dt); if (stop < 0 && (who == 0 || t > .5f) && Press(who, out _)) pr = true; if (stop < 0 && t > .5f && (pr || t > 6)) { stop = k; left = Slide; if (who == 0) talk.Hint("R", "기계 치기"); }
                // 불이 멎기 전에 기계 옆구리를 치면 한 칸 더 감. 세 번째부터는 아저씨가 봄
                bangT -= dt; if (stop >= 0 && left > 0 && bangT <= 0 && (who == 0 ? Pad.Sneak : hisBang > 0 && left <= 1.5f)) { bangT = .35f; if (who == 1) hisBang--; bang++; angry += who == 0 ? 1 : 0; Snd("kung", .7f, 1.3f); cam.Shake(.35f); Rumble(.6f, .08f); left++; StartCoroutine(Bang_()); if (who == 0 && angry > 2 && Random.value < .5f) { fired = true; break; } } if (stop >= 0 && left <= 0) break; yield return null; }
            if (fired) { angry = 0; Snd("whoosh", .3f); for (int i = 0; i < 12; i++) On(6 + i, 0); talk.Tell(Boss_(), Fresh(new[] { "그거 부서지면 삼십만 원이다.", "치지 마라. 안에서 다 보인다." }), false, true); him.Face(3); last = "나 기계 치다 걸림"; yield return Wait_(1.4f); him.Face(0); talk.Hint(); yield break; }
            int won = Ring_[spinAt % 12]; if (who == 0 ? won < 20 : won < 20 && won > 1 && medal[1] < medal[0]) { bool go = false; yield return Double(won, r => { go = r > 0; won = r; }); if (!go) { last = (who == 0 ? "나" : "덕배") + " 두 배 걸었다 다 잃음"; if (who == 1) { him.Face(0); yield return Let(him); him.Go(Acting.Watch); } talk.Hint(); yield break; } } medal[who] += won; last = $"{(who == 0 ? "나" : "덕배")} 이김, 메달 {won}"; if (won >= 7) { hud.Big(won == 20 ? "스무 개!" : won + "개!", 1.1f, who == 0 ? Gold : Pale); Snd("win", .7f); cam.Shake(.25f); Rumble(.8f, .3f); } else Snd("ting", .7f); phase = who + "메달"; now = "메달"; for (int i = 0; i < won; i++) { On(6 + spinAt % 12, i % 2); StartCoroutine(Medal(i)); for (float x = 0; x < (won > 7 ? .055f : .10f); x += Time.deltaTime) { if (who == 0) Move_(Time.deltaTime); yield return null; } } On(6 + spinAt % 12, 1); Tally(); if (won >= 7) { int k = who == 0 && Random.value < .5f ? 0 : 1; Malhae(k, k == who ? "많이땀" : "남많이땀", true); } if (who == 1) him.Face(2); yield return Wait_(.8f);
        }
        if (who == 1) { him.Face(0); yield return Let(him); him.Go(Acting.Watch); } talk.Hint();
    }
    // 두 배. 딴 메달을 받을지, 기계랑 한 번 더 붙어서 두 배로 만들지. 지면 하나도 못 받음. 두 번까지
    IEnumerator Double(int won, System.Action<int> done)
    {
        for (int round = 0; round < 2; round++)
        {
            phase = who + "걸기"; now = "걸기"; hisT = 0; wasHeld = true; Dark(); for (int i = 0; i < 12; i++) if (i % 2 == round % 2) On(6 + i, .5f); hud.Tag($"메달 {won}개", $"이기면 {won * 2}개"); if (who == 0) { talk.Hint("왼쪽 단추", "두 배 걸기", "E", "그냥 받기"); if (won > 1 && Random.value < .5f) Malhae(1, "부추김"); } int mine = -1, pre = -1; float t = 0; bool take = false; Snd("ting", .3f, 1.6f);
            while (mine < 0 && !take) { float dt = Time.deltaTime; t += dt; for (int i = 0; i < 3; i++) On(i, (int)(t * 7) % 3 == i ? .7f : .1f); if (who == 0) { Move_(dt); take = Pad.Use || t > 9; if (Press(0, out int k)) pre = k; if (pre >= 0 && t > .3f) mine = pre; } else { if (t > .8f) { if (Random.value < .5f || round > 0) take = true; else mine = Random.Range(0, 3); } } yield return null; }
            if (take) { done(won); talk.Hint(); yield break; } int its = Next(); prev = its; seen.Add(its); Dark(); On(its, 1); Snd("ttak", .5f, 1.2f); hud.Tag($"{Say_[mine]} : {Say_[its]}", $"메달 {won}개"); int kind = Beat(mine, its); On(3 + (kind == 1 ? 0 : kind == 0 ? 1 : 2), 1); yield return Wait_(.7f); if (kind == 0) { round--; continue; }
            if (kind < 0) { Snd("lose", .4f, 1.2f); him.Face(who == 0 ? 2 : 4); { int k = who == 0 && Random.value < .5f ? 0 : 1; Malhae(k, k == who ? "다잃음" : "남다잃음", true, won + "개"); } done(0); yield return Wait_(1); him.Face(0); yield break; } won *= 2; Snd("yay", .5f, 1.4f); yield return Wait_(.5f);
        }
        done(won);
    }
    Transform boss; Transform Boss_() { if (!boss) { var g = GameObject.Find("문방구 아저씨"); if (g) boss = g.transform; else { boss = new GameObject("아저씨 목소리").transform; boss.position = W(new Vector3(.4f, 1.3f, .9f)); } } return boss; }
    int bang, angry, hisBang; IEnumerator Bang_() { if (who == 0) { var f = finger; for (float x = 0; x < .16f; x += Time.deltaTime) { finger = f + new Vector2(.02f, -.10f) * Mathf.Sin(x / .16f * Mathf.PI); yield return null; } finger = f; } else { him.Kick(1, -.5f); yield break; } }
    static readonly Acting.Pose Lean_ = new Acting.Pose().Hip(0, -.05f, .02f, 14, 20).Back(8, 6, 0, 6, 6, 0).Head(-4).Hand(.10f, .62f, .34f, -.13f, .56f, .05f).Elbow(.9f, 1.1f, .2f, .3f).Foot(.03f, 0, .05f, -.03f, 0, -.05f).Tip(0, 0, 12, -10);
    IEnumerator Wait_(float s) { for (float x = 0; x < s; x += Time.deltaTime) { if (who == 0) Move_(Time.deltaTime); yield return null; } }
    IEnumerator Medal(int i)
    {
        if (pile.Count > 40) { var o = pile[0]; pile.RemoveAt(0); if (o) Destroy(o.gameObject); } var m = Part("medal", new Vector3(-.19f, .22f, .07f)); pile.Add(m); var v = new Vector3(Random.Range(-.45f, -.2f), Random.Range(.1f, .5f), Random.Range(-.25f, .25f)); var ax = Random.onUnitSphere; float w = Random.Range(500, 1100); int hit = 0; float fl = .153f + pile.Count % 14 * .0011f;
        while (m) { float dt = Time.deltaTime; v.y -= 9 * dt; var p = m.localPosition + v * dt; if (p.x < -.252f) { p.x = -.252f; v.x *= -.4f; } p.z = Mathf.Clamp(p.z, -.01f, .15f); if (p.y < fl && v.y < 0) { p.y = fl; v.y *= -.35f; v.x *= .5f; v.z *= .5f; w *= .4f; if (hit++ < 2) Snd("coin", .22f, Random.Range(1.3f, 1.8f)); if (hit > 3) { m.localPosition = p; m.localRotation = Quaternion.Euler(Random.Range(-6, 6), Random.Range(0, 360), Random.Range(-6, 6)); break; } } m.localPosition = p; m.localRotation = Quaternion.AngleAxis(w * dt, ax) * m.localRotation; yield return null; }
    }
    protected override void Wipe() { foreach (var m in pile) if (m) Destroy(m.gameObject); pile.Clear(); hud.Tag(); him.reachW = 0; }

    // 버릇을 눈치챈 만큼 맞춰 냄
    int want = -1; float slip = 0, wt = 99; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        bool mine = who == 0; if (t < wt) { want = -1; } wt = t; if (now == "내기")
        {
            if (want < 0) { var guess = new int[3]; for (int h = 0; h < 3; h++) for (int i = 1; i < seen.Count; i++) if (seen[i] == (h == 0 ? seen[i - 1] : h == 1 ? (seen[i - 1] + 2) % 3 : (seen[i - 1] + 1) % 3)) guess[h]++; int best = 0; for (int h = 1; h < 3; h++) if (guess[h] > guess[best]) best = h; int its = prev < 0 || Random.value > skill ? Random.Range(0, 3) : best == 0 ? prev : best == 1 ? (prev + 2) % 3 : (prev + 1) % 3; want = (its + 2) % 3; slip = Bell() * Mathf.Lerp(.16f, .022f, skill); }
            var to = new Vector2(0, -(want - 1) * .115f) - finger; if (mine) mv = Px(to); press = t > .7f && (!mine || to.magnitude < .012f) && Mathf.Repeat(t, .3f) < .1f;
        }
        else if (now == "걸기") { if (want < 0) { want = Random.Range(0, 3); if (seen.Count > 3 && Random.value < skill) want = ((habit == 0 ? prev : habit == 1 ? (prev + 2) % 3 : (prev + 1) % 3) + 2) % 3; } var to = new Vector2(0, -(want - 1) * .115f) - finger; if (mine) mv = Px(to); press = t > .8f && to.magnitude < .012f && Mathf.Repeat(t, .3f) < .1f; }
        else if (now == "숫자") { float to = 11.45f - Slide - (spinAt % 12) + slip * 11.5f; press = t > .8f && to < .5f && to > -.6f; }
    }
}
