using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 공책 오목. 줄공책에 연필로 칸을 긋고 동그라미랑 까만 점으로 둠. 두 판 먼저. 이긴 판은 바를 정 자로 셈
// 마우스가 곧 연필 끝. 덕배가 딴 데 볼 때 Space로 몰래 하나 더 둘 수 있고, 덕배도 가끔 그럼. 두 번 둔 것 같으면 R로 따짐(아니면 내가 한 번 쉼)
public class Omok : Chaek
{
    public static float hard = .3f; public Texture2D blank; public Mesh quad; public Material pageMat, pencilMat, woodMat, leadMat, redMat, rubberMat; public Mesh eraser; readonly OmokRule r = new OmokRule(); Gongchaek.Jong ji; Transform page, pencil, pen, rub; const float W2 = .091f, H2 = .1287f, Top = .0014f, Cell = .0125f; static readonly Vector2 Mid = new Vector2(0, -.0053f); Vector2 cur; float nib; int turn, extra = -1, sneaks, caught, tricked; float limit, away, awayT; bool mine_, used, hisUsed, busy; readonly int[] tally = new int[2]; string lastWay = "";
    static readonly Color32 Lead = new Color32(58, 58, 68, 255), Red = new Color32(196, 34, 40, 255);
    protected override string[] Hello => new[] { "오목 둘래? 칸은 내가 다 그어 놨다.", "야 오목 두자. 삼삼 되는 걸로." }; protected override string[] Again => new[] { "오목 한 판 더. 아직 칸 남았어.", "연필 깎아 왔냐? 다시 둬." }; protected override float SideZ => 1.55f; protected override float Big => .62f;
    static Vector2 Of(int i) => Mid + new Vector2((i % OmokRule.N - 6) * Cell, (i / OmokRule.N - 6) * Cell); static int Near_(Vector2 p) { var q = (p - Mid) / Cell; int x = Mathf.RoundToInt(q.x) + 6, y = Mathf.RoundToInt(q.y) + 6; return x < 0 || y < 0 || x >= OmokRule.N || y >= OmokRule.N ? -1 : y * OmokRule.N + x; } static Vector3 At(Vector2 p, float y = 0) => new Vector3(p.y, Top + y, -p.x); static string Name(int i) => $"{i % OmokRule.N + 1}-{i / OmokRule.N + 1}";
    static AudioClip Ssak => Sfx.New("오목 쓱", .20f, (t, q) => ((float)q.NextDouble() - .5f) * .8f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .2f)) * (.6f + .4f * Mathf.Sin(6.2832f * 31 * t))); static AudioClip Kkuk => Sfx.New("오목 꾹", .09f, (t, q) => Mathf.Sin(6.2832f * 240 * t) * .5f * Mathf.Exp(-t * 60) + ((float)q.NextDouble() - .5f) * .6f * Mathf.Exp(-t * 110));

    protected override void Set()
    {
        base.Set(); ji = new Gongchaek.Jong(blank.width, blank.height, blank.GetPixels32(), W2, H2); var m = new Material(pageMat); m.SetTexture("_BaseMap", ji.tex); page = Put("오목 종이", quad, m, new Vector3(0, Top, 0)); page.localRotation = Quaternion.LookRotation(Vector3.down, Vector3.right); page.localScale = new Vector3(W2 * 2, H2 * 2, 1); pencil = Stick("연필", .150f, pencilMat, .0040f); pen = Stick("볼펜", .135f, redMat, .0040f); rub = Put("지우개", eraser, rubberMat, Vector3.zero); rub.gameObject.SetActive(false); Bed(true); Bed(false);
    }
    Transform Stick(string n, float len, Material body, float r) { var o = new GameObject(n).transform; o.SetParent(stage, false); Put("심", Gongchaek.Tube((.0001f, 0), (r * .30f, .0045f)), leadMat, Vector3.zero, o); Put("나무", Gongchaek.Tube((r * .30f, .0045f), (r, .015f)), woodMat, Vector3.zero, o); Put("몸", Gongchaek.Tube((r, .015f), (r, len), (0, len)), body, Vector3.zero, o); return o; }
    void Bed(bool me_) { if (me_) { pencil.localPosition = new Vector3(-.09f, .0040f, -.128f); pencil.localRotation = Quaternion.Euler(0, 8, 90); } else { pen.localPosition = new Vector3(.12f, .0040f, .128f); pen.localRotation = Quaternion.Euler(0, -10, 90); } }
    void Late_() => ji?.Send(); protected override void Tick(float dt) { base.Tick(dt); Late_(); }

    protected override IEnumerator Match()
    {
        Wipe(); score[0] = score[1] = 0; sneaks = caught = tricked = 0; yield return SitDown(); Eye(true); int first = 0; while (score[0] < 2 && score[1] < 2) { yield return One(first); first = 1 - first; } bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); last = $"오목 {score[0]} 대 {score[1]}, 몰래 {sneaks}, 들킴 {caught}, 덕배 속임 {tricked}"; son.Hide(); him.reachW = 0; Bed(true); Bed(false);
        yield return Result(win ? 0 : 1, $"{score[0]} 대 {score[1]}", win ? new[] { "나 원래 바둑 파야.", "아 사 만든 거 말을 해야지!" } : new[] { "오목은 내가 반에서 제일 잘 둔다.", "니가 한눈팔아서 그래." });
    }
    void Look(float sec) => cam.To(new Vector3(-.245f, .335f, 0), new Vector3(-.004f, 0, 0), 39, sec, .05f);
    IEnumerator One(int first)
    {
        phase = "새 판"; r.Clear(); extra = -1; used = hisUsed = false; ji.Wipe(); for (int w = 0; w < 2; w++) for (int k = 0; k < tally[w]; k++) Stroke_(w, k, 1); Look(.6f); hud.Tag($"{score[0]} : {score[1]}", "다섯 개 이으면 이김"); Snd("rustle", .5f, 1.1f); cur = new Vector2(.02f, -.03f); turn = first; Say(1, first == 0 ? new[] { "니가 먼저 둬.", "먼저 해. 나 봐준다." } : new[] { "이번엔 나부터.", "진 사람이 나중에 두는 거야." }); for (float t = 0; t < .8f; t += Time.deltaTime) { Pencil(true); yield return null; } int won = -1; bool skip = false; away = 0; awayT = Random.Range(4f, 7f);
        while (won < 0 && r.count < OmokRule.N * OmokRule.N - 4) { int w = turn; last = ""; if (w == 0) { yield return Mine(); skip = mine_; } else yield return His(); last = $"{(w == 0 ? "나" : "덕배")} {lastWay}, 돌 {r.count}"; if (r.line.Count >= 5) { won = w; break; } if (skip && w == 1) { skip = false; turn = 1; hud.Big("한 번 쉼", .6f, Pale); yield return new WaitForSeconds(.5f); continue; } turn = 1 - w; }
        if (won < 0) { Say(1, "꽉 찼다. 다시 해."); yield return new WaitForSeconds(1); yield break; } phase = "오목"; score[won]++; hud.Tag($"{score[0]} : {score[1]}", "다섯 개 이으면 이김"); busy = true; Vector2 a = Of(r.line[0]), b = Of(r.line[r.line.Count - 1]), n = (b - a).normalized * .006f; a -= n; b += n; Sfx.Play(ear, Ssak, .9f, .8f); var p0 = a; for (float t = 0; t < .34f; t += Time.deltaTime) { var p = Vector2.Lerp(a, b, Mathf.SmoothStep(0, 1, t / .34f)); ji.Line(p0, p, .0011f, won == 0 ? Lead : Red, .95f); p0 = p; if (won == 0) { cur = p; Pencil(false, true); } else Pen_(p, 0); yield return null; } ji.Line(p0, b, .0011f, won == 0 ? Lead : Red, .95f); hud.Big("오목!", 1.0f, won == 0 ? Gold : Pale); Snd(won == 0 ? "win" : "aww", .4f, 1.1f); cam.Shake(.12f); him.Face(won == 0 ? 4 : 2); if (won == 0) Say(1, "어? 언제 네 개였어?", "아 거기 막으려고 했는데!"); else Say(1, "오목! 봤어? 봤어?", "다섯 개! 세어 봐라."); yield return new WaitForSeconds(1.0f);
        // 바를 정 자에 한 획
        var c = Tally(won, tally[won]); for (float t = 0; t < .32f; t += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, t / .32f); var p = Vector2.Lerp(c.a, c.b, u); if (won == 0) { cur = p; Pencil(false, true); } else Pen_(p, 0); if (t < .02f) Sfx.Play(ear, Ssak, .6f, 1.2f); ji.Line(c.a, p, .0010f, won == 0 ? Lead : Red, .9f); yield return null; } tally[won] = (tally[won] + 1) % 10; busy = false; him.Face(0); yield return new WaitForSeconds(.4f);
    }
    static (Vector2 a, Vector2 b) Tally(int w, int k) { var o = new Vector2((w == 0 ? -.050f : .052f) + k / 5 * .020f, .0935f); return (k % 5) switch { 0 => (o + new Vector2(-.007f, .008f), o + new Vector2(.007f, .008f)), 1 => (o + new Vector2(0, .008f), o + new Vector2(0, -.008f)), 2 => (o + new Vector2(.0005f, .0005f), o + new Vector2(.006f, .0005f)), 3 => (o + new Vector2(-.005f, .002f), o + new Vector2(-.005f, -.008f)), _ => (o + new Vector2(-.009f, -.008f), o + new Vector2(.009f, -.008f)) }; }
    void Stroke_(int w, int k, float u) { var c = Tally(w, k); ji.Line(c.a, Vector2.Lerp(c.a, c.b, u), .0010f, w == 0 ? Lead : Red, .9f); }

    // ── 연필 ──
    void Move_() { var m = Slide2(new Vector2(cur.y, -cur.x), Top, Pad.Stroke()); cur += new Vector2(-m.y, m.x); cur = new Vector2(Mathf.Clamp(cur.x, -W2 + .003f, W2 - .003f), Mathf.Clamp(cur.y, -H2 + .003f, H2 - .003f)); }
    void Pencil(bool move, bool down = false) { if (move) Move_(); nib = Mathf.MoveTowards(nib, down ? 0 : .006f, Time.deltaTime * .14f); var at = At(cur, nib); var ax = new Vector3(-.40f, .82f, -.58f).normalized; pencil.localPosition = at; pencil.localRotation = Quaternion.FromToRotation(Vector3.up, ax); var g = at + ax * .022f; son.bend = 12; son.Put(W(g), stage.TransformDirection(new Vector3(.8f, -.30f, .5f)), Son.Pinch, -45, 20, Son.Pinch); }
    void Pen_(Vector2 p, float up) { var ax = new Vector3(.5f, 1, .30f).normalized; pen.localPosition = At(p, up); pen.localRotation = Quaternion.FromToRotation(Vector3.up, ax); him.reachW = Mathf.MoveTowards(him.reachW, 1, Time.deltaTime * 8); him.reach = W(At(p, up) + ax * .042f); Momjit.Nip(him); him.Go(Hak.Sit(17, .60f, .22f), 4, .85f); him.See(W(At(p))); }
    IEnumerator Round_(int i, bool fast = false) { var o = Of(i); float len = fast ? .15f : .24f, j = Random.value * 6; Vector2 P(float u) => o + new Vector2(Mathf.Cos(j + u * 6.6f), Mathf.Sin(j + u * 6.6f)) * (.0044f + .0003f * Mathf.Sin(u * 5 + j)); Sfx.Play(ear, Ssak, fast ? .35f : .7f, fast ? 1.5f : 1.1f); var p0 = P(0); busy = true; for (float t = 0; t < len; t += Time.deltaTime) { var p = P(t / len); ji.Line(p0, p, .00095f, Lead, .88f); p0 = p; cur = p; Pencil(false, true); yield return null; } ji.Line(p0, P(1), .00095f, Lead, .88f); r.Put(i, 1); cur = o + new Vector2(.004f, -.003f); busy = false; Rumble(.15f, .04f); }
    IEnumerator Blot(int i, bool fast = false) { var o = Of(i); float len = fast ? .16f : .34f, j = Random.value * 6; Vector2 P(float u) => o + new Vector2(Mathf.Cos(j + u * 21), Mathf.Sin(j + u * 21)) * (.0042f * (1 - u * .85f)); Sfx.Play(ear, Ssak, fast ? .25f : .6f, fast ? 1.4f : .85f); var p0 = P(0); for (float t = 0; t < len; t += Time.deltaTime) { var p = P(t / len); ji.Line(p0, p, .0015f, Red, .9f); p0 = p; Pen_(p, 0); if (turn == 0 || fast) Pencil(true); yield return null; } ji.Line(p0, P(1), .0018f, Red, .9f); ji.Line(o, o, .0030f, Red, .9f); r.Put(i, 2); }
    IEnumerator Erase(int i, int by) { var o = Of(i); rub.gameObject.SetActive(true); Snd("rustle", .4f, 1.7f); for (float t = 0; t < .5f; t += Time.deltaTime) { var p = o + new Vector2(Mathf.Sin(t * 42) * .004f, 0); ji.Rub(o, .0056f * Mathf.Clamp01(t / .3f)); rub.localPosition = At(p, .006f); rub.localRotation = Quaternion.Euler(0, 20, 25); if (by == 1) { him.reach = W(At(p, .020f)); him.reachW = 1; } Pencil(true); yield return null; } rub.gameObject.SetActive(false); r.Take(i); }

    // 덕배가 딴 데 봄. 그때만 몰래 하나 더
    void Gaze(float dt) { if (away > 0) { away -= dt; if (away <= 0) { him.Face(0); awayT = Random.Range(6f, 10f); } else him.See(W(new Vector3(.6f, .5f, 2.4f))); return; } awayT -= dt; if (awayT <= 0) { away = Random.Range(1.5f, 2.3f); if (!Talking(1)) Say(1, "어, 밖에 비 오나?", "저거 누구 실내화야?", "급식 냄새 난다."); } else him.See(W(At(cur))); }
    IEnumerator Mine()
    {
        phase = "내 차례"; mine_ = false; limit = 14; bool armed = false, warned = false; Pencil(true); if (r.count < 4) talk.Hint("마우스", "연필", "왼쪽 단추", "여기 두기", "R", "두 번 뒀지?"); else talk.Hint(); him.reachW = 0; Bed(false); him.Go(Hak.Sit(14, .55f, .13f), 3, .85f); int first = r.count;
        while (true)
        {
            float dt = Time.deltaTime; if (!Held) armed = true; limit -= dt; hud.Bar(0, limit / 14); Gaze(dt); Pencil(true); int i = Near_(cur); bool ok = i >= 0 && r.c[i] == 0 && (Of(i) - cur).magnitude < .0072f; if (limit < 5 && !warned) { warned = true; Say(1, "빨리 둬. 나 졸려.", "다섯 센다. 다섯, 넷."); }
            if (away > 0 && !used && r.count > 3) talk.Mark(W(At(new Vector2(.072f, .03f), .03f)), "Space", "몰래 하나 더");
            if (Pad.Tap && ok && r.count > 0 && armed) { bool seen = away <= .12f; used = true; sneaks++; yield return Round_(i, true); if (r.Five(i)) { lastWay = "몰래 " + Name(i); hud.Bar(0, -1); yield break; } if (seen || away <= 0) { yield return Busted(i); yield break; } armed = false; if (Random.value < Mathf.Lerp(.25f, .65f, hard)) late = i; else late = -1; continue; }
            if (Pad.Sneak) { if (extra >= 0) { caught++; phase = "따지기"; Say(0, "너 방금 두 번 뒀지!", "야 이거 뭐야, 두 개잖아!"); him.Face(3); yield return new WaitForSeconds(.9f); Say(1, "아... 들켰네.", "손이 미끄러진 거야."); hud.Big("잡았다!", .7f, Gold); Snd("ting", .5f); yield return Erase(extra, 1); extra = -1; mine_ = true; him.Face(4); him.reachW = 0; limit = Mathf.Max(limit, 9); phase = "내 차례"; armed = false; continue; } phase = "따지기"; Say(0, "너 두 번 뒀지?", "하나 더 둔 거 아냐?"); yield return new WaitForSeconds(.8f); him.Face(5); Say(1, "안 그랬거든? 너 한 번 쉬어.", "세어 봐. 아니잖아. 내가 둔다."); yield return new WaitForSeconds(1.0f); him.Face(0); lastWay = "잘못 따짐"; break; }
            if (armed && Click && ok) { yield return Round_(i); int k = Shape_(i, 1); lastWay = Name(i) + (k == 3 ? " 사" : k == 2 ? " 삼" : ""); if (r.Five(i)) break; if (k is 3 or 4) Say(0, "사!"); else if (k == 2) Say(0, "삼."); break; }
            if (limit <= 0) { Say(1, "땡. 내가 둔다.", "시간 끝. 나 둔다."); lastWay = "시간 넘김"; yield return new WaitForSeconds(.6f); break; }
            yield return null;
        }
        extra = -1; hud.Bar(0, -1); talk.Hint(); if (late >= 0) { if (r.line.Count < 5) { int e = late; late = -1; yield return new WaitForSeconds(.4f); yield return Busted(e); } late = -1; }
    }
    int late = -1; int Shape_(int i, int w) { r.c[i] = 0; r.Worth(i, w, out int k); r.c[i] = w; return k; }
    IEnumerator Busted(int i) { caught++; phase = "들킴"; away = 0; him.Face(5); hud.Big("들켰다!", .8f, Pale); Say(1, "야! 두 번 뒀잖아!", "어? 이거 아까 없었는데?", "내가 바보냐? 지워."); yield return new WaitForSeconds(.9f); yield return Erase(i, 1); him.reachW = 0; him.Face(0); hud.Bar(0, -1); talk.Hint(); lastWay = "몰래 두다 들킴"; }
    IEnumerator His()
    {
        phase = "덕배 차례"; float sk = Mathf.Clamp01(.06f + hard * .96f); away = 0; him.Face(0); int i = r.Think(2, Mathf.Lerp(.46f, .03f, sk), Mathf.Lerp(.9f, .10f, sk), () => Random.value); float think = Random.Range(.5f, 1.2f); var from = new Vector2(.06f, .10f); var hover = Of(i) + Random.insideUnitCircle * .02f; for (float t = 0; t < think; t += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, t / think); Pen_(Vector2.Lerp(from, Vector2.Lerp(hover, Of(i), u * u), Mathf.Clamp01(u * 1.6f)), .012f * (1 - u) + .003f); Pencil(true); yield return null; }
        yield return Blot(i); Sfx.Play(ear, Kkuk, .4f); int k = Shape_(i, 2); lastWay = Name(i) + (k == 3 ? " 사" : k == 2 ? " 삼" : ""); if (r.Five(i)) yield break; bool say = Random.value < Mathf.Lerp(.9f, .45f, sk); if (k is 3 or 4 && say) Say(1, "사다, 사!"); else if (k == 2 && say) Say(1, "삼이야.");
        // 가끔 슬쩍 하나 더
        if (!hisUsed && r.count > 7 && Random.value < Mathf.Lerp(.10f, .22f, sk)) { int e = r.Think(2, .5f, .8f, () => Random.value); r.Worth(e, 2, out int kk); if (kk < 5) { hisUsed = true; tricked++; Say(1, "어, 너 뒤에 벌!", "야 선생님 온 거 아냐?"); for (float t = 0; t < .32f; t += Time.deltaTime) { Pen_(Vector2.Lerp(Of(i), Of(e), Mathf.SmoothStep(0, 1, t / .32f)), .005f); Pencil(true); him.See(cam.transform.position); yield return null; } yield return Blot(e, true); extra = e; lastWay += " 몰래 " + Name(e); if (r.Five(e)) yield break; } }
        for (float t = 0; t < .22f; t += Time.deltaTime) { Pen_(Vector2.Lerp(Of(i), from, t / .22f), .012f); Pencil(true); yield return null; } him.reachW = 0; Momjit.Nip(him, 0, false); Bed(false);
    }

    // ── 두는 손 ──
    int bi = -1, bn = -1; float bt; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; botR = false; botK = new UnityEngine.InputSystem.Key[0]; if (phase != "내 차례" || busy) { bi = -1; return; } bt += Time.deltaTime; if (bi < 0 || bn != r.count) { bn = r.count; bi = r.Think(1, Mathf.Lerp(.45f, .02f, skill), Mathf.Lerp(.9f, .08f, skill), () => Random.value); bt = 0; if (extra >= 0 && Random.value < skill * .8f) botR = true; } var d = Of(bi) - cur; if (d.magnitude < .003f) { if (bt > .7f) press = true; return; } var ox = Slide2(new Vector2(cur.y, -cur.x), Top, new Vector2(Ttara.Px, 0)); var oy = Slide2(new Vector2(cur.y, -cur.x), Top, new Vector2(0, Ttara.Px)); var px = new Vector2(-ox.y, ox.x); var py = new Vector2(-oy.y, oy.x); mv = new Vector2(Mathf.Clamp(Vector2.Dot(d, px) / px.sqrMagnitude * .3f, -60, 60), Mathf.Clamp(Vector2.Dot(d, py) / py.sqrMagnitude * .3f, -60, 60));
    }
    protected override void Wipe() { base.Wipe(); busy = false; late = extra = -1; if (rub) rub.gameObject.SetActive(false); if (pencil) { Bed(true); Bed(false); } if (ji != null) { ji.Wipe(); ji.Send(); } Momjit.Nip(him, 0, false); talk.Hint(); }
}
