using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 요요 따라 하기. 먼저 하는 애가 기술을 고르고 하고 싶은 만큼 버팀. 그만큼을 상대가 넘겨야 함. 못 넘기면 하나 깎임
// 오래 버틸수록 상대가 어렵지만, 힘이 다 빠지면 못 감아올려서 차례만 날림. 남은 힘은 도는 소리랑 흔들림으로 앎
// 손은 마우스 간 만큼. 누른 채 아래로 탁 던지고, 돌 때 위로 탁 채고(세게 채면 힘이 적어도 올라오는데 빨라서 잡기 어려움), 손에 닿을 때 눌러서 잡기
public class Yoyo : Noli
{
    public Material stringMat; [HideInInspector] public YoyoRule rule; [HideInInspector] public string now = ""; [HideInInspector] public int trick, stage_n; Cord cord; readonly Transform[] yo = new Transform[2]; readonly Vector3[] line = new Vector3[9]; int who; Vector3 h; float want, need, val, jam, open, tick, seen, since; static float miss = .5f; bool ok, leads; int ban, done; string tagWas; readonly Hwik hwik = new Hwik(); readonly Jjon jj = new Jjon(250, 8, .30f, .055f); Vector3 g;
    static readonly string[] Name_ = { "내리고 올리기", "잠재우기", "강아지 산책", "세계일주" };
    protected override string[] Hello => new[] { "야, 나 요요 샀다. 베어링 들어간 거다.", "너 강아지 산책 할 줄 아냐? 나는 된다." }; protected override string[] Again => new[] { "나 줄 새로 갈았다. 다시 해.", "야, 나 세계일주 이제 열 바퀴 된다." }; protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => 3; protected override float Big => 1.05f; protected override Vector3 Arm => new Vector3(.17f, -.33f, .02f); const float Fat = 1.45f;
    float Sg => who == 0 ? 1 : -1; Vector3 S(Vector3 p) => new Vector3(p.x * Sg, p.y, p.z * Sg); Vector3 Home => who == 0 ? new Vector3(-.40f, .72f, -.075f) : new Vector3(-.47f, .68f, -.10f);

    protected override void Set() { for (int w = 0; w < 2; w++) { yo[w] = Part("yo" + w, Vector3.zero); yo[w].localScale = Vector3.one * (YoyoRule.R / .0283f * Fat); yo[w].gameObject.SetActive(false); var b = new MaterialPropertyBlock(); b.SetColor("_BaseColor", new Color(.74f, .74f, .74f)); yo[w].GetComponent<Renderer>().SetPropertyBlock(b); } cord = new Cord(stage, stringMat, line.Length, 6); }
    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    protected override void Side(float sec) => cam.To(new Vector3(-.05f, 1.02f, -2.3f), new Vector3(0, .62f, 0), 40, sec);

    static float hz1, hz2; static AudioClip Whirr => Sfx.New("요요 도는 소리", 1, (x, r) => { float n = (float)r.NextDouble() * 2 - 1; hz1 += (n - hz1) * .22f; hz2 += (hz1 - hz2) * .05f; return (hz1 - hz2) * .55f * (.75f + .25f * Mathf.Sin(x * 6.2832f * 38)) + Mathf.Sin(x * 6.2832f * 172) * .10f + Mathf.Sin(x * 6.2832f * 345) * .05f; });
    void Paint()
    {
        var t = yo[who]; t.gameObject.SetActive(true); bool held = rule.at == YoyoRule.At.Hand; var a = S(g) + Vector3.down * .004f; var b = S(rule.p); t.localPosition = b; float weak = rule.at == YoyoRule.At.Sleep ? Mathf.InverseLerp(1.5f, .2f, rule.spin) : 0; t.localRotation = Quaternion.Euler(weak * 15 * Mathf.Sin(Time.time * 15), weak * 11 * Mathf.Sin(Time.time * 11 + 1), 0) * Quaternion.AngleAxis(rule.turn * -Sg, Vector3.forward) * Quaternion.FromToRotation(Vector3.up, Vector3.forward);
        if (held) cord.Hide(); else { float sag = Mathf.Max(0, rule.L - (a - b).magnitude) * .55f; for (int i = 0; i < line.Length; i++) { float u = i / (line.Length - 1f); line[i] = Vector3.Lerp(a, b, u) + (Vector3.down * sag + Vector3.forward * sag * .3f * Mathf.Sin(u * 9)) * (4 * u * (1 - u)); } cord.Draw(line, i => .0017f); }
        open = Mathf.MoveTowards(open, held ? 0 : 1, Time.deltaTime * 9); if (who == 0) son.Palm(W(S(g) + Vector3.up * (.044f + .004f * open)), stage.TransformDirection(new Vector3(1, .10f, 0)), stage.TransformDirection(new Vector3(-.10f, 1, 0)), Son.Pose.Mix(Son.Grab, Son.Cup, open)); else { him.reachW = Mathf.MoveTowards(him.reachW, 1, Time.deltaTime * 5); Jwigi(1 - open); }
        bool on_ = rule.at == YoyoRule.At.Sleep || rule.at == YoyoRule.At.Up; Hum(Whirr, on_ ? (who == 0 ? .30f : .16f) * Mathf.Clamp01(.35f + rule.spin * .2f) : 0, .55f + .17f * rule.spin);
    }

    // 덕배 손. 들고 있을 땐 요요를 손바닥에 대고 손가락으로 감싸고, 던지면 줄이 손끝에서 나감
    Momjit mj; Vector3 bn = Vector3.forward; static readonly Vector3 Bon = new Vector3(-.62f, .10f, .78f).normalized;
    void Jwigi(float w)
    {
        if (!mj) mj = him.GetComponentInChildren<Momjit>(); var q = him.transform; var n = him.folk.palm ? -him.folk.palm.right : q.rotation * Bon; bn = Vector3.Slerp(bn, n, 1 - Mathf.Exp(-14 * Time.deltaTime)).normalized; float ax = Mathf.Abs(Vector3.Dot(bn, stage.forward)), r = (.049f * Mathf.Sqrt(1 - ax * ax) + .032f * ax) + .018f;
        him.reach = W(S(g)) + Vector3.Lerp(Vector3.up * .045f, Vector3.up * .012f - bn * r, w * w * (3 - 2 * w)); if (mj) { mj.Son[0] = Bon; mj.SonW[0] = w; mj.Want[0] = w > .5f ? .55f : Momjit.Auto; }
    }
    void Nota() { if (!mj) return; mj.SonW[0] = 0; mj.Want[0] = Momjit.Auto; }

    // ── 손 ── 마우스가 간 만큼 그대로. 줄이 팽팽하면 끌려가 있고 위로 갈 때 덜 감
    bool grip, gripWas; float seenT, toss = -1, tossSide;
    void Read(float dt, int sign)
    {
        gripWas = grip; Vector2 a; if (who == 0) { a = Pad.Stroke(); grip = Held; } else { var mv = Vector2.zero; bool pr = false; float wh = 0; seenT += dt; Brain(1 - miss, seenT, ref mv, ref pr, ref wh); a = mv * .0004f * (dt * 60); grip = pr; }
        toss = -1; if (now == "던지기" && !grip) hwik.Clear(); else if (hwik.Step(a, new Vector2(0, sign), dt)) { toss = hwik.power; tossSide = -hwik.side * sign; }
        var m = who == 0 ? new Vector3(0, a.y * 1.08f, -a.x * .85f) : new Vector3(0, a.y * .9f, -a.x * .5f); bool sleep = rule.at == YoyoRule.At.Sleep, up = rule.at == YoyoRule.At.Up; var to = (rule.p - h).normalized; float load = sleep ? rule.loop ? .9f : .30f + .10f * rule.spin : up ? .7f : 0; float away = -Vector3.Dot(m, to); if (load > 0 && away > 0) m += to * away * (1 - Jjon.Heavy(load));
        h.y = Mathf.Clamp(h.y + m.y, now == "던지기" && trick != 3 ? .63f : .50f, .90f); h.z = Mathf.Clamp(h.z + m.z, -.24f, .10f); float fx = Home.x; if (rule.floor && sleep) fx = Mathf.Clamp(rule.p.x - .16f, Home.x, Home.x + (who == 0 ? .22f : .12f)); h.x = Mathf.Lerp(h.x, fx, 1 - Mathf.Exp(-6 * dt)); jam -= dt;
        jj.Step(sleep ? to * (rule.loop ? rule.v.sqrMagnitude * .9f : 2.5f + rule.spin * .7f) : up ? to * 7 : rule.at == YoyoRule.At.Down ? to * 1.5f : Vector3.zero, dt); g = h + jj.off;
    }
    float acc; Vector3 h0; void Run(float dt)
    {
        acc += Mathf.Min(dt, .05f); int n = (int)(acc / YoyoRule.Dt), e = rule.ends; float vl = rule.vL; for (int i = 0; i < n; i++) rule.Step(Vector3.Lerp(h0, g, (i + 1f) / n)); acc -= n * YoyoRule.Dt; if (n > 0) h0 = g;
        if (rule.ends > e) { Snd("tok", .45f, .8f); jj.Hit((rule.p - h).normalized * (.35f + vl * .22f)); if (who == 0) { cam.Punch(.05f + .05f * vl); Rumble(.3f, .05f); } } if (rule.floor && rule.at == YoyoRule.At.Sleep && (tick -= dt) < 0) { tick = .10f; Snd("rustle", .16f, Random.Range(1.3f, 1.6f)); } Paint();
    }

    // ── 한 판 ── 앞사람이 한 만큼을 뒷사람이 넘김. 못 넘기면 하나 깎이고 앞사람이 또 먼저. 넘기면 차례가 바뀜
    static readonly float[] Min_ = { 2, 1, .10f, 1 };
    string Say_(float v) => trick == 0 ? $"{v:0}번" : trick == 1 ? $"{v:0.0}초" : trick == 2 ? $"{v * 100:0}센티" : $"{Mathf.Floor(v):0}바퀴";
    protected override IEnumerator Match()
    {
        phase = "준비"; now = ""; stage_n = 0; ban = -1; score[0] = score[1] = Goal; Count(); me.Go(Acting.Stand); him.Go(Acting.Stand); Eye(true); son.Hide(); See(1, .5f); Malhae(1, "준비", true); met = true; yield return new WaitForSeconds(1.6f); int f = Random.value < .6f ? 0 : 1; trick = 0;
        while (score[0] > 0 && score[1] > 0)
        {
            stage_n++; if (f == 1 || trick == ban) do trick = Random.Range(0, 4); while (trick == ban); leads = true; need = Min_[trick]; if (f == 1) want = Aim_(1 - miss); yield return Try(f);
            if (!ok) { last = $"{(f == 0 ? "나" : "덕배")} {Name_[trick]} 못 함, 차례 넘어감"; f = 1 - f; continue; }
            float v = trick == 0 ? done : trick == 3 ? Mathf.Floor(since) : since; hud.Big(Say_(v), 1, f == 0 ? Gold : Pale); if (f == 1) Mal(1, "잘함", .55f); else if (v > Aim_(1)) Mal(1, "내기록큼", .9f); else Mal(1, "내기록", .5f); yield return new WaitForSeconds(1.1f);
            leads = false; need = want = v; if (trick == 1) need = want = Mathf.Floor(v * 10) / 10; yield return Try(1 - f); last = $"{(f == 0 ? "나" : "덕배")} {Name_[trick]} {Say_(v)}, 따라 하기 {(ok ? "됨" : "안 됨")}"; ban = trick; if (ok) f = 1 - f; else { score[1 - f]--; Count(); Snd("lose", .3f, 1.4f); } last += $", 남은 것 {score[0]} 대 {score[1]}";
        }
        int win = score[0] > 0 ? 0 : 1; Off(); hud.Tag(); yield return Result(win, null, null); miss = Mathf.Clamp(miss + (win == 0 ? -.10f : .10f), .10f, .85f);
    }
    float Aim_(float k) => trick == 0 ? Mathf.Round(Mathf.Lerp(2, 5, k) + Bell() * .6f) : trick == 1 ? Mathf.Lerp(1.4f, 4.4f, k) + Bell() * .3f : trick == 2 ? Mathf.Lerp(.18f, .75f, k) + Bell() * .05f : Mathf.Max(1, Mathf.Round(Mathf.Lerp(1, 4, k) + Bell() * .5f)) + .05f;
    void See(int w, float sec) { if (w == 0 && trick == 3) cam.To(new Vector3(-.74f, .95f, .05f), new Vector3(-.10f, .74f, -.05f), 78, sec, .1f); else if (w == 0) cam.To(new Vector3(-.70f, .97f, .02f), new Vector3(-.37f, .43f, -.05f), 58, sec, .1f); else cam.To(new Vector3(-.62f, .90f, -.36f), new Vector3(.46f, trick == 3 ? .74f : .60f, -.02f), trick == 3 ? 62 : 58, sec); }
    void Off() { Nota(); foreach (var t in yo) t.gameObject.SetActive(false); cord.Hide(); son.Hide(); Hush(); }
    // 한 번 주고받을 때마다 말하면 시끄러우니 가끔만
    void Mal(int w, string when, float p) { if (Random.value < p) Malhae(w, when, true); }
    void Tag_() { string s = leads ? null : Say_(need); hud.Tag(Name_[trick], s); tagWas = s; }

    IEnumerator Try(int w)
    {
        if (who == 1 && w == 0) StartCoroutine(Let(him)); Off(); who = w; ok = false; h = h0 = g = Home; rule = new YoyoRule { hand = h, p = h }; hwik.Clear(); jj.Clear(); toss = -1; acc = 0; open = 0; val = since = 0; jam = 0; done = 0; bool good = false, told = false, armed = false; string bad = null; See(w, w == 0 ? 0 : .4f); if (w == 0) cam.Cut(); Tag_(); if (!leads) Snd("ting", .4f); Paint(); if (w == 1) yield return new WaitForSeconds(.5f); if (w == 0 && leads && !Pad.Hit) want = Aim_(.8f);
        while (true)
        {
            // 던지기
            phase = w + "던지기"; now = "던지기"; seenT = 0; hwik.Clear(); void H() { var q = trick == 3 ? "누른 채 위로 던지기" : "누른 채 내려치기"; if (leads && done == 0) talk.Hint("왼쪽 단추", q, "A D", "기술 바꾸기"); else talk.Hint("왼쪽 단추", q); } if (w == 0) H(); float t = 0; bool stop = false;
            while (true)
            {
                float dt = Time.deltaTime; t += dt; int s = trick == 3 ? 1 : -1; if (w == 0 && leads && done == 0) { var k = Pad.Kb; int c = Pad.Wheel; if (k != null) { if (k.aKey.wasPressedThisFrame) c = -1; if (k.dKey.wasPressedThisFrame) c = 1; } if (c != 0) { do trick = (trick + c + 4) % 4; while (trick == ban); need = Min_[trick]; want = Aim_(.8f); See(0, .25f); Tag_(); H(); Snd("fold", .3f, 1.3f); } }
                Read(dt, s); if (!grip) { armed = true; if (w == 1 || done > 0) h.y = Mathf.Lerp(h.y, Home.y, 1 - Mathf.Exp(-3 * dt)); } Run(dt); if (toss >= 0 && armed) break; if (done > 0 && t > (leads ? 1.6f : 2.4f)) { if (leads && done >= need) stop = true; else bad = "끊김"; break; } yield return null;
            }
            if (bad != null) break; if (stop) { ok = true; break; } rule.Throw(toss, tossSide, trick == 3); Snd("whoosh", .25f + .3f * toss, (trick == 3 ? .9f : 1.1f) + .3f * toss); hwik.Clear(); if (w == 1) him.Kick(1, -.6f);
            // 도는 동안. 위로 채고, 올라오면 잡기
            phase = w + "돌기"; now = "돌기"; seenT = 0; if (w == 0) talk.Hint("마우스", "위로 채기", "왼쪽 단추", "잡기"); float slow = 0;
            while (true)
            {
                float dt = Time.deltaTime; Read(dt, 1); if (rule.at == YoyoRule.At.Sleep && toss >= 0 && rule.slept > .30f) { if (rule.Tug(toss)) { since = val; Snd("zip", .30f, 1.3f + .4f * toss); jj.Hit(Vector3.down * (.5f + .5f * toss)); if (!good && trick != 0) bad = leads ? "일찍" : "짧음"; } else if (rule.spin < .16f) bad = "멈춤"; else Snd("rustle", .3f, .8f); }
                if (grip && !gripWas && rule.at == YoyoRule.At.Up) { if (jam <= 0 && rule.Catch(.13f)) { Snd("clap", .6f, 1.2f); cam.Punch(.25f); jj.Hit(Vector3.up * .7f); Thud(.05f); if (w == 0) Rumble(.5f, .06f); Run(dt); break; } jam = .11f; Snd("tok", .25f, 1.6f); }
                Run(dt); val = trick == 1 ? rule.slept : trick == 2 ? rule.rolled : trick == 3 ? Mathf.Max(0, (rule.round + 30) / 360) : done; if (trick != 0 && !good && val >= need) { good = true; if (!leads) Snd("ting", .6f, 1.3f); } if (trick != 0 && rule.at == YoyoRule.At.Sleep) { var q = leads ? trick == 3 ? $"{val:0.0}바퀴" : Say_(val) : trick == 1 ? $"{val:0.0} / {need:0.0}초" : trick == 2 ? $"{val * 100:0} / {need * 100:0}센티" : $"{val:0.0} / {need:0}바퀴"; if (q != tagWas) hud.Tag(Name_[trick], tagWas = q); }
                if (trick == 3 && !told && rule.round > 60) { told = true; slow = .34f; Snd("whoosh", .5f, .7f); } if (slow > 0) { slow -= Real.Dt; pace = slow > 0 ? .45f : 1; }
                if (rule.falls > 0) { bad = "놓침"; break; } if (rule.at == YoyoRule.At.Dead) bad = "멈춤"; if (bad == "멈춤") break; yield return null;
            }
            pace = 1; if (bad != null) break; if (trick == 0) { done++; Thud(.03f); if (leads || done < need) { hud.Big(done.ToString(), .5f); if (done >= 9) { ok = true; break; } continue; } } ok = true; break;
        }
        talk.Hint(); now = ""; if (w == 1 && rule.at != YoyoRule.At.Hand) Nota(); phase = w + "끝"; if (ok) { if (!leads) { Snd("yay", .45f, 1.1f); if (w == 1) { him.Face(2); Mal(1, "따라함", .5f); } else if (Random.value < .2f) Mal(0, "잘함", 1); else Mal(1, "남잘함", .6f); } } else { Snd("aww", .35f, 1.1f); if (w == 1) { him.Face(4); Mal(1, "아까움", .8f); } else if (Random.value < .2f) Mal(0, "아까움", 1); else if (bad != null) Mal(1, bad, .75f); }
        for (float x = 0; x < .9f; x += Time.deltaTime) { Read(Time.deltaTime, 1); Run(Time.deltaTime); yield return null; } him.Face(0);
    }
    protected override void Wipe() { StopAllCoroutines(); pace = 1; now = ""; Off(); hud.Tag(); him.reachW = 0; }

    // ── 두는 손 ──
    string was = ""; float pow, slip, late;
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        if (rule == null) return; if (now != was || t < .02f) { was = now; slip = Bell() * Mathf.Lerp(.11f, .012f, skill); late = Mathf.Lerp(.5f, .12f, skill) * Random.Range(.6f, 1.4f); pow = Mathf.Clamp01((trick == 0 ? .30f : trick == 1 ? .30f + .14f * want : trick == 2 ? .60f + .4f * want : .42f + .16f * want) + Bell() * Mathf.Lerp(.24f, .04f, skill)); }
        float k = who == 0 ? Time.deltaTime * 60 : 1; const float px = 1 / .0004f / 60; if (now == "던지기") { press = t > .25f; if (leads && done >= want && done > 0) press = false; else if (t > (who == 1 && done == 0 ? .8f : .45f)) mv = new Vector2(0, Hwik.Speed(pow) * px * (trick == 3 ? 1 : -1)) * k; return; }
        if (now != "돌기") return; if (rule.at == YoyoRule.At.Sleep) { bool enough = trick == 0 ? rule.slept > .10f : val >= want; if (enough) { late -= Time.deltaTime; if (late < 0) mv = new Vector2(0, Hwik.Speed(.5f) * px) * k; } else if (trick == 2 && h.y > .56f + slip * .25f) mv = new Vector2(0, -.30f * px) * k; }
        else if (rule.at == YoyoRule.At.Up) press = rule.Eta < .075f + slip;
    }
}
