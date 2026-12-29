#if EOL
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

// 오징어 회색 판(./shot.sh oj -). 규칙은 OjRule, 애들 머리는 OjMind, 몸짓은 TtwiOj. 여기는 누르는 것, 카메라, 소리, 글씨만
// 셋 대 셋. 가위바위보 이긴 편이 먼저 공격. 만세 부르면 한 점이고 또 공격, 막히면 공수 교대. 만세 두 번 먼저 부르면 이김
// 죽으면 구경하지 않고 살아 있는 우리 편을 이어서 함
public partial class EolPan
{
#if OJ
    const bool Oj = true;
#else
    const bool Oj = false;
#endif
    const int Goal_ = 2; const float Beat_ = 1 / 60f, Keep_ = .14f;      // 이기는 만세 수, 규칙 한 걸음, 조금 일찍 눌러도 봐주는 시간
    OjRule oj; OjRule.P my; Kid mine_; readonly int[] mans = new int[2]; int atk_, round_, wins_, losses_; float acc_, pushB, pullB, jumpB, swap_, callT, still; readonly float[] outT = new float[6], lunge_ = new float[6], tug_ = new float[6], comp_ = new float[6], sayT = new float[6]; readonly Vector2[] side_ = new Vector2[6];
    LineRenderer[] feet; GameObject court; static readonly Color Ours = new Color(.35f, .70f, 1), Theirs = new Color(1, .52f, .25f);
    static Vector3 V3(Vector2 p, float y = 0) => new Vector3(p.x, y, p.y - 5); Kid K_(OjRule.P p) => p.id == 0 ? me : kids[p.id - 1]; OjRule.P P_(Kid k) => oj.all[k.id];
    static AudioClip Kong => Sfx.New("콩", .11f, (t, r) => (Mathf.Sin(6.28f * (150 - 520 * t) * t) * .55f + ((float)r.NextDouble() * 2 - 1) * .42f) * Mathf.Exp(-t * 46)); static AudioClip Peok => Sfx.New("퍽", .16f, (t, r) => (Mathf.Sin(6.28f * (210 - 640 * t) * t) * .7f + ((float)r.NextDouble() * 2 - 1) * .55f * Mathf.Exp(-t * 60)) * Mathf.Exp(-t * 27));

    void OjAgain() { tries++; mans[0] = mans[1] = 0; round_ = 0; lv = fixed_ ? lv : fair ? .5f : PlayerPrefs.GetFloat("오징어세기", .25f); log += $"\n#{tries} 세기 {lv:0.00} "; foreach (var k in All) k.t.Around(8); me.t.Around(100); fc.target = me.t.transform; mine_ = me; oj = null; Lines(); if (feet != null) foreach (var f in feet) f.enabled = false; Rps(); }
    void OjCount() { atk_ = it == me ? 1 : 0; it = null; Round(); }
    void Round()
    {
        round_++; oj = new OjRule(Boot.Test ? 100 * tries + round_ : Random.Range(0, 1 << 30), atk_); for (int i = 0; i < 6; i++) { oj.h[i] = oj.all[i].team == 0 ? .5f : Mathf.Lerp(.10f, .92f, lv); outT[i] = -1; lunge_[i] = tug_[i] = comp_[i] = sayT[i] = 0; var k = K_(oj.all[i]); k.t.Put(V3(oj.all[i].p), oj.all[i].atk ? 180 : 0); k.t.hold = false; k.say = 0; Mood(k, 0); }
        st = St.Play; t = 0; acc_ = 0; swap_ = 0; pushB = pullB = jumpB = 0; Take(oj.all[0]); fc.yaw = atk_ == 0 ? 180 : 0; fc.pitch = 34; fc.dist = 6.0f; fc.Jump(); tipOf = 0; Big(atk_ == 0 ? "우리 편 공격!" : "우리 편 수비!", atk_ == 0 ? Gold : Ours); log += $"\n {round_}번째 {(atk_ == 0 ? "공격" : "수비")}: ";
    }
    void Take(OjRule.P p) { if (my != null && oj.all.Contains(my)) my.slow = 1; my = p; oj.human = p; p.slow = 1; mine_ = K_(p); fc.target = mine_.t.transform; tipOf = 0; if (auto) oj.h[p.id] = skill; }

    // ── 한 장 ──
    void OjTick(float dt)
    {
        if (st == St.Over) { hold += Real.Dt; if (hold > .7f && (auto ? hold > 1.6f : Pad.Click || Pad.Use)) { Again(); return; } Pose(dt); return; }
        if (st == St.Won) { left -= dt; Pose(dt); if (left <= 0) { if (mans[0] >= Goal_ || mans[1] >= Goal_) Finish(); else Round(); } return; }
        t += dt; var m = Vector2.zero; if (!auto)
        {
            var v = Pad.Move; var f = new Vector2(cam.transform.forward.x, cam.transform.forward.z).normalized; m = f * v.y + new Vector2(f.y, -f.x) * v.x; var ms = Pad.Ms; var kb = Pad.Kb; var gm = Pad.Gm; pushB -= dt; pullB -= dt; jumpB -= dt;
            if (ms != null && ms.leftButton.wasPressedThisFrame || gm != null && gm.buttonWest.wasPressedThisFrame) { pushB = Keep_; pullB = 0; } if (ms != null && ms.rightButton.wasPressedThisFrame || gm != null && gm.buttonEast.wasPressedThisFrame) { pullB = Keep_; pushB = 0; } if (kb != null && kb.spaceKey.wasPressedThisFrame || gm != null && gm.buttonSouth.wasPressedThisFrame) jumpB = Keep_;
            if (kb != null && kb.eKey.wasPressedThisFrame || gm != null && gm.buttonNorth.wasPressedThisFrame) Now_();
        }
        callT -= dt; acc_ = Mathf.Min(acc_ + dt, .1f); while (acc_ >= Beat_ && oj.won < 0)
        {
            acc_ -= Beat_; if (oj.call > 0) oj.call -= Beat_; foreach (var k in oj.all) if (k != my || auto) k.i = oj.Think(k, Beat_); if (!auto && !my.dead) my.i = new OjRule.In { m = m, push = pushB > 0, pull = pullB > 0, jump = jumpB > 0 };
            oj.Step(Beat_); foreach (var e in oj.ev) Hear(e);
        }
        Pose(dt); if (oj.won >= 0) { Settle(); return; }
        // 죽으면 조금 있다 살아 있는 우리 편으로
        if (my.dead) { swap_ += dt; if (swap_ > 1.0f) { var q = oj.all.Where(k => !k.dead && k.team == 0).OrderBy(k => k.inn ? 0 : k.up ? 1 : 2).FirstOrDefault(); if (q != null) { swap_ = 0; Take(q); Pop(mine_.Head + Vector3.up * .3f, "이제 " + Name[q.id], Gold, 1); } } } else swap_ = 0;
        still = my.v.magnitude < .1f ? still + dt : 0; if (Boot.Test && still > 9) { still = 0; log += $"[멈춤 {my.p} {(my.inn ? "안" : my.up ? "두 발" : "")}] "; }
    }
    void Now_() { if (callT > 0 || !my.atk || my.dead) return; callT = 3; oj.Call(0); Say(mine_, Pick("지금!", "지금이야!", "가자!"), 1); Sfx.Play(ear, "ting", .25f, 1.3f); }

    // 규칙에서 난 일을 소리랑 말로
    void Hear(OjRule.Ev e)
    {
        var a = K_(e.a); var b = e.b == null ? null : K_(e.b); bool us = e.a == my || e.b == my; float far = Mathf.Clamp01(1.15f - (e.at - my.p).magnitude / 11), loud = us ? 1 : .55f * far; void S(Kid k, float sec, params string[] w) { if (sayT[k.id] > Real.Now) return; sayT[k.id] = Real.Now + 1.6f; Say(k, Pick(w), sec); }
        switch (e.k)
        {
            case "콩": Sfx.Play(ear, Kong, .16f * loud, Random.Range(1.05f, 1.2f)); break; case "크게": Sfx.Play(ear, "hwak", .22f * loud, 1.25f); break; case "쿵": comp_[e.a.id] = e.n > 0 ? 1 : .55f; Sfx.Play(ear, Kong, (e.n > 0 ? .5f : .26f) * loud, e.n > 0 ? .8f : Random.Range(.92f, 1.05f)); break;
            case "밀려고": if (e.a == my) pushB = 0; Sfx.Play(ear, "hwak", .18f * loud, 1.1f); break; case "당기려고": if (e.a == my) pullB = 0; Sfx.Play(ear, "hwak", .14f * loud, .85f); break;
            case "비킴": if (e.a == my) jumpB = 0; Sfx.Play(ear, "sabak", .5f * loud, 1.2f); break;
            case "밀침": lunge_[e.a.id] = 1; Sfx.Play(ear, Peok, .75f * loud, Random.Range(.94f, 1.06f)); if (us) StartCoroutine(Hit(.05f)); if (Random.value < .12f) S(a, .7f, "저리 가!", "나가!", "에잇!"); break;
            case "당김": tug_[e.a.id] = 1; Sfx.Play(ear, Peok, .6f * loud, Random.Range(.72f, .80f)); if (us) StartCoroutine(Hit(.05f)); if (Random.value < .12f) S(a, .7f, "이리 와!", "잡았다!"); break;
            case "쾅": lunge_[e.a.id] = lunge_[e.b.id] = 1; Sfx.Play(ear, Peok, .9f * loud, .85f); if (us) StartCoroutine(Hit(.06f)); break; case "헛손": if (e.a == my && e.b != null && e.b.inv > 0) Pop(b.Head, "샥", Color.white, .9f); break;
            case "휘청": S(a, .6f, "어어!", "어, 어!", "으아!"); Mood(a, 3); Sfx.Play(ear, "sabak", .7f * loud, .8f); break; case "버팀": Mood(a, 0); Pop(a.Head, "버팀!", Gold, us ? 1.2f : .8f); Sfx.Play(ear, "ting", .3f * loud, 1.2f); S(a, .8f, "휴", "안 밟았다!", "살았다!"); break;
            case "후들": S(a, .9f, "다리 아파!", "아 다리!", "힘들어!"); break;
            case "죽음": Dead(e.a, e.b); break;
            case "암행어사": e.a.leg = 1; sayT[a.id] = 0; S(a, 1.3f, "암행어사다!", "암행어사!"); Mood(a, 2); if (e.a.team == 0) { Pop(a.Head + Vector3.up * .3f, "두 발!", Gold, us ? 1.4f : 1); Sfx.Play(ear, "ting", .45f); } else { Sfx.Play(ear, "ting", .3f, .7f); var g = oj.all.FirstOrDefault(k => !k.dead && !k.atk && k != my); if (g != null) S(K_(g), 1, "문 막아!", "문! 문!"); } break;
            case "들어감": { var g = oj.all.Where(k => !k.dead && !k.atk && k != my).OrderBy(k => (k.p - e.at).magnitude).FirstOrDefault(); if (g != null) S(K_(g), .9f, "들어왔다!", "막아!", "야 막아!"); Sfx.Play(ear, "sabak", .6f * loud); break; }
        }
    }
    void Dead(OjRule.P p, OjRule.P by)
    {
        var a = K_(p); outT[p.id] = 0; side_[p.id] = new Vector2(p.p.x + (p.id % 2 == 0 ? .01f : -.01f) > 0 ? 6.9f : -6.9f, 1.5f + p.id * 1.3f); Mood(a, 4); bool good = p.team == 1; log += $"{(p.atk ? "공" : "수")}{Name[p.id]} {p.why} {oj.now:0}초, "; Sfx.Play(ear, "ttak", p == my || by == my ? .7f : .4f, .8f);
        string w = p.why switch { "두 발 닿음" => "두 발 닿았다!", "금 밟음" => "금 밟았다!", "금 넘음" => "금 넘었다!", _ => "나갔다!" }; Pop(a.Head + Vector3.up * .32f, w, good ? Gold : Red, p == my || by == my ? 1.25f : .85f); var s = by != null ? K_(by) : null; sayT[a.id] = 0; Say(a, p.why == "금 밟음" ? Pick("안 밟았어!", "아 진짜!", "아 밟았네") : Pick("아 진짜!", "아오!", "아깝다!", "치사해!"), 1.3f); if (s != null) { Mood(s, 2); Say(s, Pick("죽었다!", "너 죽었어!", "아싸!", "나이스!"), 1); }
        if (p == my || by == my) StartCoroutine(Hit(.09f)); 
    }
    void Settle()
    {
        st = St.Won; bool a_ = oj.won == atk_, us = oj.won == 0; left = a_ ? 2.8f : 2.3f; if (a_)
        {
            mans[atk_]++; foreach (var k in oj.all) if (k.team == atk_) { Mood(K_(k), 2); if (!k.dead) Say(K_(k), "만세!", 2); } else Mood(K_(k), 4); Big("만세!", us ? Gold : Red); Sfx.Play(ear, us ? "win" : "aww", .55f); if (mans[atk_] < Goal_) log += $"만세 {oj.now:0}초"; fc.dist = 5.2f; if (oj.hero != null) fc.target = K_(oj.hero).t.transform;
        }
        else { Big(oj.left <= 0 ? "시간 끝! 공수 교대" : us ? "다 막았다! 공수 교대" : "다 죽었다! 공수 교대", us ? Gold : Red); Sfx.Play(ear, us ? "win" : "aww", .4f); foreach (var k in oj.all) Mood(K_(k), k.team == oj.won ? 2 : 4); log += $"막음 {oj.now:0}초"; atk_ = 1 - atk_; }
        if (!fixed_ && !fair) { lv = Mathf.Clamp01(lv + (us ? .05f : -.05f)); if (!Boot.Test) PlayerPrefs.SetFloat("오징어세기", lv); }
    }
    void Finish() { st = St.Over; hold = 0; bool us = mans[0] > mans[1]; if (us) wins_++; else losses_++; call = us ? "우리 편이 이김!" : "덕배네가 이김"; Big(call, us ? Gold : Red); Sfx.Play(ear, us ? "win" : "lose", .5f); log += $"\n[한 판 끝 {mans[0]}:{mans[1]} {round_}번] "; }

    // ── 자리랑 몸짓 ── 규칙은 1초에 60번이라 그 사이는 이어 줌
    readonly float[] yaw_ = new float[6];
    void Pose(float dt)
    {
        foreach (var p in oj.all)
        {
            int i = p.id; var k = K_(p); var a = k.t; float u = Mathf.Clamp01(acc_ / Beat_); var at = st == St.Play ? Vector2.Lerp(p.was, p.p, u) : p.p; var v = V3(p.v) - V3(Vector2.zero); lunge_[i] = Mathf.MoveTowards(lunge_[i], 0, dt * 4.2f); tug_[i] = Mathf.MoveTowards(tug_[i], 0, dt * 3.6f); comp_[i] = Mathf.MoveTowards(comp_[i], 0, dt * 8);
            if (outT[i] >= 0)
            {
                // 엉덩방아 찧고 일어나서 옆으로 걸어 나감
                outT[i] += dt; a.one = a.wob = false; a.reel = 0; a.wind = a.lunge = a.tug = 0; a.hopU = -1; a.shaky = 0; a.down = outT[i] < .85f; var g = side_[i] - p.p; v = Vector3.zero; if (outT[i] > 1.25f && g.magnitude > .1f) { var w = Vector2.ClampMagnitude(g, 1) * 1.7f; p.p += w * dt; p.was = p.p; at = p.p; v = new Vector3(w.x, 0, w.y); p.face = w.normalized; } else if (outT[i] > 1.25f) p.face = new Vector2(-Mathf.Sign(side_[i].x), 0); a.sulk = outT[i] > 1.25f && st == St.Play ? .8f : 0;
            }
            else
            {
                if (st != St.Play) { v = Vector3.zero; p.v = Vector2.zero; } bool act = p.act is OjRule.A.Push or OjRule.A.Pull && st == St.Play; float T = (p.act == OjRule.A.Push ? OjRule.PushT : OjRule.PullT) * p.slow, w = act ? Mathf.Clamp01(p.t / T) : 0; a.one = oj.One(p) && !(oj.won == p.team); a.hopU = p.air ? p.airU : -1; a.comp = comp_[i]; a.shaky = a.one && p.leg < .28f ? 1 - p.leg / .28f : 0; a.wob = p.teet > 0 && st == St.Play; a.down = false; a.sulk = 0;
                a.wind = p.act == OjRule.A.Push && act ? Mathf.Sin(Mathf.Min(1, w * 1.25f) * 1.57f) : Mathf.MoveTowards(a.wind, 0, dt * 12); a.lunge = p.act == OjRule.A.Pull && act ? w * .75f : lunge_[i]; a.tug = act ? 0 : tug_[i]; a.reel = p.sT > 0 && p.by != null && st == St.Play ? 1 : 0; if (a.reel > 0) { a.to = V3(p.slide) - V3(Vector2.zero); v = Vector3.zero; } if (a.wob) a.to = V3(p.brink) - V3(Vector2.zero); a.man = oj.won == p.team && p.atk ? 1 : 0;
                // 가만히 있을 때는 가까운 상대 쪽을 봄
                if (st == St.Play && !act && p.sT <= 0 && !p.air && p.v.magnitude < .35f && p.i.m.sqrMagnitude < .05f) { var q = oj.all.Where(x => !x.dead && x.team != p.team).OrderBy(x => (x.p - p.p).magnitude).FirstOrDefault(); if (q != null && (q.p - p.p).magnitude < 6) p.face = Vector2.MoveTowards(p.face, (q.p - p.p).normalized, dt * 6); }
            }
            float to = Mathf.Atan2(p.face.x, p.face.y) * Mathf.Rad2Deg; yaw_[i] = !a.lead ? to : Mathf.LerpAngle(yaw_[i], to, 1 - Mathf.Exp(-16 * dt)); a.Lead(V3(at, .02f + (outT[i] < 0 ? p.high : 0)), yaw_[i], v);
        }
        Feet();
    }

    // ── 바닥에 그은 금 ── 물주전자로 그은 것처럼 삐뚤빼뚤, 굵기도 들쭉날쭉
    void Lines()
    {
        if (court) return; court = new GameObject("금"); var mat = new Material(line); mat.SetColor("_BaseColor", new Color(.96f, .94f, .88f)); var rnd = new System.Random(4);
        void Line(params Vector2[] c)
        {
            var g = new GameObject("금"); g.transform.SetParent(court.transform); g.transform.rotation = Quaternion.Euler(90, 0, 0); var r = g.AddComponent<LineRenderer>(); r.sharedMaterial = mat; r.alignment = LineAlignment.TransformZ; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.numCapVertices = 3; r.numCornerVertices = 2; var ps = new List<Vector3>(); float seed = (float)rnd.NextDouble() * 90; for (int i = 1; i < c.Length; i++) { int n = Mathf.Max(1, Mathf.CeilToInt((c[i] - c[i - 1]).magnitude / .16f)); for (int k = i == 1 ? 0 : 1; k <= n; k++) { var p = Vector2.Lerp(c[i - 1], c[i], k / (float)n); float s = ps.Count * .37f + seed; ps.Add(V3(p + new Vector2(Mathf.PerlinNoise(s, 1) - .5f, Mathf.PerlinNoise(s, 7) - .5f) * .05f, .008f)); } }
            r.positionCount = ps.Count; r.SetPositions(ps.ToArray()); var w = new AnimationCurve(); for (int i = 0; i <= 12; i++) w.AddKey(i / 12f, .75f + (float)rnd.NextDouble() * .5f); r.widthCurve = w; r.widthMultiplier = .078f;
        }
        Vector2[] Ring(Vector2 o, float rad) => Enumerable.Range(0, 49).Select(i => { float a = i / 48f * 6.2832f + 1.2f; return o + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rad; }).ToArray();
        float S = OjRule.S, Y1 = OjRule.Y1, Y2 = OjRule.Y2, B = OjRule.Base; Line(new Vector2(-OjRule.Gate, 0), new Vector2(-S, 0), new Vector2(-S, Y1), new Vector2(S, Y1), new Vector2(S, 0), new Vector2(OjRule.Gate, 0)); Line(new Vector2(-B, Y2), new Vector2(0, OjRule.Apex), new Vector2(B, Y2), new Vector2(-B, Y2)); Line(Ring(OjRule.H, OjRule.HR)); Line(Ring(OjRule.D, OjRule.DR));
    }
    // 발밑 동그라미로 편을 가름. 내가 잡은 애는 굵고, 한 발일 때는 남은 다리 힘만큼만 그려짐
    void Feet()
    {
        if (feet == null) feet = Enumerable.Range(0, 6).Select(_ => { var g = new GameObject("고리"); g.transform.rotation = Quaternion.Euler(90, 0, 0); var r = g.AddComponent<LineRenderer>(); r.sharedMaterial = new Material(line); r.alignment = LineAlignment.TransformZ; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return r; }).ToArray();
        foreach (var p in oj.all) { var r = feet[p.id]; r.enabled = !p.dead; if (p.dead) continue; bool I = p == my; float part = I && oj.One(p) ? Mathf.Max(.03f, p.leg) : 1, rad = I ? .40f : .33f; int n = Mathf.Max(2, Mathf.CeilToInt(40 * part)); r.positionCount = n + 1; r.widthMultiplier = I ? .085f : .05f; r.sharedMaterial.SetColor("_BaseColor", I && oj.One(p) && p.leg < .28f ? Red : I ? Gold : p.team == 0 ? Ours : Theirs); var c = K_(p).t.transform.position; for (int i = 0; i <= n; i++) { float a = i / 40f * 6.2832f + 1.57f; r.SetPosition(i, new Vector3(c.x + Mathf.Cos(a) * rad, .022f, c.z + Mathf.Sin(a) * rad)); } }
    }

    // ── 글씨 ──
    void OjGui(float w, float h)
    {
        if (oj == null) return; Rect At_(Vector3 p, float up) { var v = cam.WorldToScreenPoint(p); return v.z > 0 ? new Rect(v.x - 250, h - v.y - 40 - up * h / 720, 500, 40) : new Rect(-999, -999, 1, 1); }
        void Mark(Vector2 at, string s) { if ((at - my.p).magnitude < 1.3f) return; var p = V3(at, .25f); float b = 6 * Mathf.Sin(Time.time * 7); Text(At_(p, 26 + b), s, 20, Gold); Text(At_(p, b), "▼", 24, Gold); Edge(p, s, Gold, 26); }
        if (st == St.Play && !my.dead && my.atk) { if (my.inn) Mark(new Vector2(0, 10.1f), "만세"); else if (my.up) Mark(new Vector2(0, -.2f), "문"); else if (!OjRule.InW(my.p)) { float s = my.p.x < 0 ? -1 : 1; Mark(new Vector2(s * 2.0f, OjRule.Mid), "허리"); } }
        foreach (var k in All.OrderBy(k => k != mine_)) if (k.say > 0 && k.word != null) Text(At_(k.Head, k == mine_ ? 6 : 0), k.word, k == mine_ ? 25 : 21, oj.all[k.id].team == 0 ? Color.white : new Color(1, .84f, .70f));
        if (st == St.Play) foreach (var p in oj.all) if (!p.dead && p.team != 0 && p.foe == my && p.act is OjRule.A.Push or OjRule.A.Pull && p.team != 0 && !p.dead && p.foe == my) Text(At_(K_(p).Head, 34), "!", 54, Red); if (my.teet > 0 && st == St.Play) Text(At_(mine_.Head, 44), "반대로!", 30, Red);
        for (int i = pops.Count - 1; i >= 0; i--) { var p = pops[i]; float a = (Real.Now - p.born) / 1.0f; if (a >= 1) { pops.RemoveAt(i); continue; } var v = cam.WorldToScreenPoint(p.at + Vector3.up * (.34f + .5f * (1 - (1 - a) * (1 - a)))); if (v.z > 0) Text(new Rect(v.x - 200, Mathf.Max(h * .17f, h - v.y - 40), 400, 80), p.s, 30 * p.big * (1 + .5f * Mathf.Exp(-a * 18)), new Color(p.c.r, p.c.g, p.c.b, Mathf.Clamp01((1 - a) * 3))); }
        if (st != St.Over)
        {
            Text(new Rect(0, h * .025f, w, h * .09f), $"{mans[0]} : {mans[1]}", 48, Color.white); Text(new Rect(0, h * .04f, w * .43f, h * .06f), "우리 " + Bar(0), 22, Ours, TextAnchor.MiddleRight); Text(new Rect(w * .57f, h * .04f, w * .4f, h * .06f), Bar(1) + " 덕배네", 22, Theirs, TextAnchor.MiddleLeft);
            float to = Mathf.Max(0, oj.left); if (st == St.Play) Text(new Rect(w * .03f, h * .03f, w * .3f, h * .07f), Mathf.CeilToInt(to).ToString(), to < 10 ? 34 : 26, to < 10 ? Red : Color.white, TextAnchor.MiddleLeft); Text(new Rect(0, h * .115f, w, h * .045f), $"만세 {Goal_}번 먼저", 17, new Color(1, 1, 1, .75f));
        }
        string Bar(int team) { int n = oj.all.Count(k => k.team == team && !k.dead); return new string('●', n) + new string('○', 3 - n); }
        float b_ = (Real.Now - bigAt) / 1.4f; if (b_ < 1) Text(new Rect(0, h * .20f, w, h * .14f), big, 48 * (1 + .4f * Mathf.Exp(-b_ * 16)), new Color(bigC.r, bigC.g, bigC.b, Mathf.Clamp01((1 - b_) * 4)));
        if (st == St.Play && !my.dead)
        {
            int now = !my.atk ? 1 : my.inn ? 4 : my.up ? 3 : 2; if (now != tipOf) { tipOf = now; tipAt = Real.Now; tipN[now]++; } float a = tipN[now] > 4 ? 0 : Mathf.Clamp01(9 - (Real.Now - tipAt)); if (a > 0)
            {
                Text(new Rect(0, h * .82f, w, h * .05f), now == 1 ? "금 밖으로 내보내면 죽음. 허리랑 문을 막을 것" : now == 2 ? "한 발로 허리를 가로지르면 두 발" : now == 3 ? "문으로 들어가기" : "위쪽 동그라미까지 가면 만세", 23, new Color(1, 1, 1, a)); Text(new Rect(0, h * .87f, w, h * .05f), "왼쪽 단추  밀기      오른쪽 단추  당기기      Space  " + (now == 2 ? "크게 뛰기" : "비키기") + (my.atk ? "      E  지금!" : ""), 19, new Color(1, 1, 1, a));
            }
        }
        if (st == St.Over && hold > .6f) { GUI.color = new Color(0, 0, 0, .45f); GUI.DrawTexture(new Rect(0, h * .56f, w, h * .42f), Texture2D.whiteTexture); GUI.color = Color.white; bool us = mans[0] > mans[1]; Text(new Rect(0, h * .57f, w, h * .07f), call, 28, us ? Gold : Red); Text(new Rect(0, h * .65f, w, h * .15f), $"{mans[0]} : {mans[1]}", 72, Color.white); Text(new Rect(0, h * .81f, w, h * .05f), $"이긴 판 {wins_}   진 판 {losses_}", 20, new Color(1, 1, 1, .85f)); Text(new Rect(0, h * .88f, w, h * .05f), "아무 데나 누르면 한 판 더", 19, Color.white); }
    }
    readonly int[] tipN = new int[5];

    // 진짜 자판이랑 마우스로 해 보는 시험 손. 뭘 할지는 같은 머리가 고름
    bool hadP, hadQ, hadJ; void OjHands(ref KeyboardState ks, ref MouseState m)
    {
        if (st != St.Play || my == null || my.dead) return; oj.h[my.id] = skill; var o = oj.Think(my, Time.deltaTime); my.slow = 1; var f = new Vector2(cam.transform.forward.x, cam.transform.forward.z).normalized; float y = Vector2.Dot(o.m, f), x = Vector2.Dot(o.m, new Vector2(f.y, -f.x)); ks.Set(Key.W, y > .38f); ks.Set(Key.S, y < -.38f); ks.Set(Key.D, x > .38f); ks.Set(Key.A, x < -.38f);
        if (o.push && !hadP) m = m.WithButton(MouseButton.Left); hadP = o.push && !hadP; if (o.pull && !hadQ) m = m.WithButton(MouseButton.Right); hadQ = o.pull && !hadQ; if (o.jump && !hadJ) ks.Set(Key.Space, true); hadJ = o.jump && !hadJ; ks.Set(Key.E, Time.frameCount % 700 < 3);
    }
}
#endif
