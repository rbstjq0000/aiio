using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 요요. 놀이터에 마주 서서 같은 기술을 번갈아 함. 못 하면 하나씩 깎이고, 셋 다 깎이면 짐
// 누른 채 아래로 탁 던지고, 돌고 있을 때 위로 탁 채면 감겨 올라옴. 손에 닿을 때 눌러서 잡기
public class Yoyo : Noli
{
    public Material stringMat; [HideInInspector] public YoyoRule rule; [HideInInspector] public string now = ""; [HideInInspector] public int trick, stage_n; Cord cord; readonly Transform[] yo = new Transform[2]; readonly Vector3[] line = new Vector3[9]; int who; Vector3 h; float want, val, jam, open, miss = .5f, tick; bool ok; readonly int[] used = new int[4]; string tagWas;
    static readonly string[] Name_ = { "내리고 올리기", "잠재우기", "강아지 산책", "세계일주" };
    protected override string[] Hello => new[] { "요요 새로 샀다. 기술 따라 하기 하자.", "너 강아지 산책 할 줄 아나?" }; protected override string[] Again => new[] { "나 줄 새로 갈았다.", "줄 새로 감았다. 와." }; protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => 3; protected override float Big => 1.05f; protected override Vector3 Arm => new Vector3(.17f, -.33f, .02f); const float Fat = 1.45f;
    float Sg => who == 0 ? 1 : -1; Vector3 S(Vector3 p) => new Vector3(p.x * Sg, p.y, p.z * Sg); Vector3 Home => who == 0 ? new Vector3(-.40f, .72f, -.075f) : new Vector3(-.47f, .68f, -.10f);

    protected override void Set() { for (int w = 0; w < 2; w++) { yo[w] = Part("yo" + w, Vector3.zero); yo[w].localScale = Vector3.one * (YoyoRule.R / .0283f * Fat); yo[w].gameObject.SetActive(false); var b = new MaterialPropertyBlock(); b.SetColor("_BaseColor", new Color(.74f, .74f, .74f)); yo[w].GetComponent<Renderer>().SetPropertyBlock(b); } cord = new Cord(stage, stringMat, line.Length, 6); }
    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    protected override void Side(float sec) => cam.To(new Vector3(-.05f, 1.02f, -2.3f), new Vector3(0, .62f, 0), 40, sec);

    void Paint()
    {
        var t = yo[who]; t.gameObject.SetActive(true); bool held = rule.at == YoyoRule.At.Hand; var a = S(h) + Vector3.down * .004f; var b = S(rule.p); t.localPosition = b; t.localRotation = Quaternion.AngleAxis(rule.turn * -Sg, Vector3.forward) * Quaternion.FromToRotation(Vector3.up, Vector3.forward);
        if (held) cord.Hide(); else { float sag = Mathf.Max(0, rule.L - (a - b).magnitude) * .55f; for (int i = 0; i < line.Length; i++) { float u = i / (line.Length - 1f); line[i] = Vector3.Lerp(a, b, u) + (Vector3.down * sag + Vector3.forward * sag * .3f * Mathf.Sin(u * 9)) * (4 * u * (1 - u)); } cord.Draw(line, i => .0017f); }
        open = Mathf.MoveTowards(open, held ? 0 : 1, Time.deltaTime * 9); if (who == 0) son.Palm(W(S(h) + Vector3.up * (.044f + .004f * open)), stage.TransformDirection(new Vector3(1, .10f, 0)), stage.TransformDirection(new Vector3(-.10f, 1, 0)), Son.Pose.Mix(Son.Grab, Son.Cup, open)); else { him.reachW = Mathf.MoveTowards(him.reachW, 1, Time.deltaTime * 5); him.reach = W(S(h) + Vector3.up * .035f); }
    }

    // ── 손 ──
    Vector2 move; bool grip, gripWas; float seenT; readonly Queue<(float t, float y)> trail = new Queue<(float, float)>(); float toss = -1, tossSum, tossT, tossSide;
    void Read(float dt, int sign)
    {
        gripWas = grip; Vector2 a; if (who == 0) { a = Pad.Stroke(); grip = Held; } else { var mv = Vector2.zero; bool pr = false; float wh = 0; seenT += dt; Brain(1 - miss, seenT, ref mv, ref pr, ref wh); a = mv * .0004f * (dt * 60); grip = pr; }
        move = Turned(a); trail.Enqueue((Time.time, move.x * sign)); while (trail.Count > 0 && Time.time - trail.Peek().t > .06f) trail.Dequeue(); toss = -1; if (tossT > 0) { tossSum += Mathf.Max(0, move.x * sign); tossSide += move.y; tossT -= dt; if (tossT <= 0) toss = Mathf.InverseLerp(.18f, 1.25f, tossSum / .085f); }
        h.y = Mathf.Clamp(h.y + move.x * 1.1f, .50f, .88f); h.z = Mathf.Clamp(h.z + move.y * .7f, -.24f, .10f); float fx = Home.x; if (rule.floor && rule.at == YoyoRule.At.Sleep) fx = Mathf.Clamp(rule.p.x - .16f, Home.x, Home.x + (who == 0 ? .22f : .12f)); h.x = Mathf.Lerp(h.x, fx, 1 - Mathf.Exp(-6 * dt)); jam -= dt;
    }
    void Flicked() { if (tossT > 0) return; float s = trail.Sum(q => q.y); if (s > .011f) { tossSum = s; tossSide = 0; tossT = .035f; } }
    float acc; Vector3 h0; void Run(float dt) { acc += Mathf.Min(dt, .05f); int n = (int)(acc / YoyoRule.Dt), e = rule.ends; for (int i = 0; i < n; i++) rule.Step(Vector3.Lerp(h0, h, (i + 1f) / n)); acc -= n * YoyoRule.Dt; if (n > 0) h0 = h; if (rule.ends > e) { Snd("tok", .45f, .8f); if (who == 0) Rumble(.25f, .05f); } if (rule.floor && rule.at == YoyoRule.At.Sleep && (tick -= dt) < 0) { tick = .10f; Snd("rustle", .16f, Random.Range(1.3f, 1.6f)); } Paint(); }

    protected override IEnumerator Match()
    {
        phase = "준비"; now = ""; stage_n = 0; System.Array.Clear(used, 0, 4); score[0] = score[1] = Goal; Count(); me.Go(Acting.Stand); him.Go(Acting.Stand); Eye(true); son.Hide(); See(1, .5f); Say(1, met ? "하던 대로. 셋 틀리면 끝." : "같은 기술 번갈아 하는 거다. 셋 틀리면 끝."); met = true; yield return new WaitForSeconds(1.5f); int f = Random.Range(0, 2);
        while (true)
        {
            trick = stage_n < 4 ? stage_n : Random.Range(1, 4); int k = used[trick]++; want = trick == 0 ? 2 + k : trick == 1 ? Mathf.Min(5, 1.5f + .75f * k) : trick == 2 ? Mathf.Min(.46f, .20f + .08f * k) : Mathf.Min(3, 1 + k); stage_n++;
            See(1, .4f); hud.Big(Name_[trick], 1.2f); hud.Tag(Name_[trick], Need_()); Snd("ting", .4f); Say(1, trick == 0 ? "일단 기본부터." : trick == 1 ? "오래 재워야 된다." : trick == 2 ? "바닥에 살살 내려놔." : "앞으로 크게 돌려. 머리 조심하고."); yield return new WaitForSeconds(1.3f);
            for (int i = 0; i < 2; i++) { int w = i == 0 ? f : 1 - f; yield return Try(w); if (!ok) { score[w]--; Count(); } last = $"{(w == 0 ? "나" : "덕배")} {Name_[trick]} {Need_()} {(ok ? "됨" : "안 됨")}, 남은 것 {score[0]} 대 {score[1]}"; }
            f = 1 - f; if (score[0] <= 0 && score[1] <= 0) { score[0] = score[1] = 1; Count(); hud.Big("둘 다 하나씩 더!", 1.1f); yield return new WaitForSeconds(.9f); } else if (score[0] <= 0 || score[1] <= 0) break;
        }
        int win = score[0] > 0 ? 0 : 1; Off(); hud.Tag(); yield return Result(win, null, win == 0 ? new[] { "내 거 줄이 꼬여서 그래.", "어, 그거 어떻게 했어?" } : new[] { "팔 말고 손을 탁 내려.", "강아지가 말을 안 듣지?" }); miss = Mathf.Clamp(miss + (win == 0 ? -.10f : .10f), .10f, .85f);
    }
    string Need_() => trick == 0 ? $"{want:0}번 이어서" : trick == 1 ? $"{want:0.0}초" : trick == 2 ? $"{want * 100:0}센티" : $"{want:0}바퀴";
    void See(int w, float sec) { if (w == 0 && trick == 3) cam.To(new Vector3(-.74f, .95f, .05f), new Vector3(-.10f, .74f, -.05f), 78, sec, .1f); else if (w == 0) cam.To(new Vector3(-.70f, .97f, .02f), new Vector3(-.37f, .43f, -.05f), 58, sec, .1f); else cam.To(new Vector3(-.62f, .90f, -.36f), new Vector3(.46f, trick == 3 ? .74f : .60f, -.02f), trick == 3 ? 62 : 58, sec); }
    void Off() { foreach (var t in yo) t.gameObject.SetActive(false); cord.Hide(); son.Hide(); }

    IEnumerator Try(int w)
    {
        if (who == 1 && w == 0) StartCoroutine(Let(him)); Off(); who = w; ok = false; h = h0 = Home; rule = new YoyoRule { hand = h, p = h }; trail.Clear(); tossT = 0; toss = -1; acc = 0; open = 0; val = 0; jam = 0; tagWas = null; int done = 0; bool good = false, told = false; string bad = null; See(w, w == 0 ? 0 : .4f); if (w == 0) cam.Cut(); hud.Tag(Name_[trick], (w == 0 ? "내 차례  " : "덕배 차례  ") + Need_()); Paint(); if (w == 1) yield return new WaitForSeconds(.4f);
        while (true)
        {
            // 던지기
            int s = trick == 3 ? 1 : -1; phase = w + "던지기"; now = "던지기"; seenT = 0; trail.Clear(); if (w == 0) talk.Hint("왼쪽 단추", trick == 3 ? "누른 채 위로 휙 던지기" : "누른 채 아래로 탁 던지기"); float t = 0; while (true) { float dt = Time.deltaTime; t += dt; Read(dt, s); if (!grip) h.y = Mathf.Lerp(h.y, Home.y, 1 - Mathf.Exp(-5 * dt)); if (grip && t > .15f) Flicked(); Run(dt); if (toss >= 0) break; if (done > 0 && t > 2.2f) { bad = "끊겼다!"; break; } yield return null; }
            if (bad != null) break; rule.Throw(toss, Mathf.Clamp(tossSide / Mathf.Max(.001f, tossSum), -1, 1), trick == 3); Snd("whoosh", .35f, trick == 3 ? .9f : 1.2f); trail.Clear(); if (w == 1) him.Kick(1, -.6f);
            // 도는 동안. 위로 채고, 올라오면 잡기
            phase = w + "돌기"; now = "돌기"; seenT = 0; if (w == 0) talk.Hint("위로 탁", "채서 감기", "왼쪽 단추", "손에 올 때 잡기"); bool tugged = false; float slow = 0;
            while (true)
            {
                float dt = Time.deltaTime; Read(dt, 1); if (rule.at == YoyoRule.At.Sleep) { Flicked(); if (toss >= 0) { if (rule.Tug()) { tugged = true; Snd("zip", .30f, 1.5f); if (!good && trick != 0) bad = trick == 1 ? "너무 빨랐다!" : trick == 2 ? "산책이 짧다!" : "덜 돌았다!"; } else { bad = "힘이 다 됐다!"; } } }
                if (grip && !gripWas && rule.at == YoyoRule.At.Up) { if (jam <= 0 && rule.Catch(.13f)) { Snd("clap", .5f, 1.2f); cam.Punch(.2f); if (w == 0) Rumble(.5f, .06f); Run(dt); break; } jam = .22f; }
                Run(dt); val = trick == 1 ? rule.slept : trick == 2 ? rule.rolled : trick == 3 ? (rule.round + 30) / 360 : done; if (trick != 0 && !good && val >= want) { good = true; Snd("ting", .6f, 1.3f); hud.Tag(Name_[trick], "됐다! 채!"); } if (trick != 0 && !good) { var g = trick == 1 ? $"{val:0.0} / {want:0.0}초" : trick == 2 ? $"{val * 100:0} / {want * 100:0}센티" : $"{Mathf.Max(0, val):0.0} / {want:0}바퀴"; if (g != tagWas) hud.Tag(Name_[trick], tagWas = g); }
                if (trick == 3 && !told && rule.round > 60) { told = true; slow = .34f; Snd("whoosh", .5f, .7f); } if (slow > 0) { slow -= Time.unscaledDeltaTime; pace = slow > 0 ? .45f : 1; }
                if (rule.falls > 0) { bad = "놓쳤다!"; break; } if (rule.at == YoyoRule.At.Dead) { bad ??= "멈췄다!"; break; } if (bad == "힘이 다 됐다!") break; yield return null;
            }
            pace = 1; if (bad != null) break; if (trick == 0) { done++; if (done < want) { hud.Big(done + "!", .5f); continue; } } ok = true; break;
        }
        talk.Hint(); now = ""; phase = w + "끝"; if (ok) { hud.Big("성공!", .9f, w == 0 ? Gold : Pale); Snd("yay", .45f, 1.1f); if (w == 0) Say(1, "어, 하네?", "어, 되네."); else { him.Face(2); Say(1, "오, 됐다.", "봤나?"); } } else { hud.Big(bad ?? "실패", .9f, w == 0 ? Pale : Gold); Snd("aww", .35f, 1.1f); if (w == 1) { him.Face(4); Say(1, "아, 줄이 짧아서.", "아, 줄 꼬였어."); } else if (Random.value < .6f) Say(1, "힘을 더 줘야지.", "채는 게 늦었다."); }
        for (float x = 0; x < 1.0f; x += Time.deltaTime) { Run(Time.deltaTime); yield return null; } him.Face(0);
    }
    protected override void Wipe() { StopAllCoroutines(); pace = 1; now = ""; Off(); hud.Tag(); him.reachW = 0; }

    // ── 두는 손 ──
    string was = ""; float pow, slip, late;
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        if (rule == null) return; if (now != was || t < .02f) { was = now; slip = Bell() * Mathf.Lerp(.11f, .012f, skill); late = Mathf.Lerp(.5f, .12f, skill) * Random.Range(.6f, 1.4f); pow = Mathf.Clamp01((trick == 0 ? .30f : trick == 1 ? .28f + .13f * want : trick == 2 ? .75f : .42f + .14f * want) + Bell() * Mathf.Lerp(.26f, .04f, skill)); }
        float k = who == 0 ? Time.deltaTime * 60 : 1; const float px = 1 / .0004f / 60; if (now == "던지기") { press = t > .25f; if (t > (who == 1 && val == 0 ? .8f : .5f)) mv = new Vector2(0, Mathf.Lerp(.18f, 1.25f, pow) * px * (trick == 3 ? 1 : -1)) * k; return; }
        if (now != "돌기") return; if (rule.at == YoyoRule.At.Sleep) { bool enough = trick == 0 ? rule.slept > .10f : val >= want; if (enough) { late -= Time.deltaTime; if (late < 0) mv = new Vector2(0, .8f * px) * k; } else if (trick == 2 && h.y > .578f + slip * .25f) mv = new Vector2(0, -.20f * px) * k; }
        else if (rule.at == YoyoRule.At.Up) press = rule.Eta < .075f + slip;
    }
}
