using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 손바닥 밀치기. 마주 서서 손바닥으로만 밀고, 발이 먼저 떨어지면 짐. 세 번 먼저
// 옆에서 보니까 마우스 오른쪽이 앞. 손이 마우스를 그대로 따라감. 단추는 없음
// 세게 밀었는데 상대가 손을 빼면 내가 앞으로 쏠림. 밀다 멈추면 속아서 손을 빼고, 손을 뺀 애는 뒤로 쏠려 있어서 그때가 기회
public class Milchi : Noli
{
    public static float hard = .3f; const float Len = .36f, In = .13f;
    class St { public float b, bv, h = .36f, hv, was = .36f, load, x, danger, hitV; public bool down, end; public float fall; }      // b 몸이 기운 만큼(앞이 +, 1이면 발이 떨어짐), h 손이 나간 만큼 0~1
    class Mind { public float wait = .8f, t, want, speed, seen, react = -1, key, keyT; public int mode; public readonly Queue<(float at, float hv, float b, float h)> late = new Queue<(float, float, float, float)>(); public float fhv, fb, fh = .36f; }      // 0 가만히, 1 밀기, 2 미는 척, 3 빼기
    readonly St[] s = { new St(), new St() }; readonly Mind[] mind = { new Mind(), new Mind() }; bool live, touch; float key_, mpp = .0013f, sway; int misses, saved, feints; float clapAt;
    protected override string[] Hello => new[] { "손바닥 밀치기 할래? 발 떼면 지는 거다.", "밀치기 하자. 손바닥만 치기다." }; protected override string[] Again => new[] { "야 한 판 더. 방금 건 미끄러진 거야.", "다시 서 봐. 밀치기 또 해." };
    protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => 3; protected override float Turn(int w) => w == 0 ? 90 : -90; public override Vector3 Mark => Here ? base.Mark : W(new Vector3(0, 1.0f, 0));
    static AudioClip Jjak => Sfx.New("손바닥 짝", .20f, (t, r) => ((float)r.NextDouble() - .5f) * (1.9f * Mathf.Exp(-t * 95) + .45f * Mathf.Exp(-Mathf.Abs(t - .010f) * 230) + .12f * Mathf.Exp(-t * 20)) + Mathf.Sin(6.2832f * (420 * t - 500 * t * t)) * .30f * Mathf.Exp(-t * 48)); static AudioClip Kkik => Sfx.New("실내화 끽", .16f, (t, r) => { float f = 1500 + 500 * Mathf.Sin(t * 55); return Mathf.Sin(6.2832f * f * t) * .22f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .16f)) + ((float)r.NextDouble() - .5f) * .25f * Mathf.Exp(-t * 30); });
    protected override void Keep() { if (phase is "밀치기" or "준비" or "넘어짐") { Who(0); Who(1); } }
    protected override void Side(float sec) => cam.To(new Vector3(0, .78f, -1.18f), new Vector3(0, .575f, 0), 60, sec);
    float X(int w) => (w == 0 ? 1 : -1) * (-stand + In + s[w].h * Len + s[w].b * .09f);      // 손바닥이 있는 자리

    static Acting.Pose Body_(float b, float h, float wob) { float d = Mathf.Clamp(b, -1.3f, 1.3f), a = Mathf.Abs(d); return new Acting.Pose().Hip(0, -.045f - .015f * a - .02f * h, d * .055f - .01f, 5 + d * 13 + h * 4).Back(4 + d * 9 + h * 6, 0, wob * 5, 3 + d * 6 + h * 4, 0, -wob * 6).Head(-6 - d * 12).Hand(.16f, .88f, .24f, -.16f, .88f, .24f).Elbow(1.4f, 1.4f, .2f, .2f).Foot(.03f, 0, .05f, -.03f, 0, -.05f).Tip(d > .35f ? (d - .35f) * 46 : d < -.35f ? (d + .35f) * 34 : 0, d > .35f ? (d - .35f) * 46 : d < -.35f ? (d + .35f) * 34 : 0, 10, -10); }
    protected override void Set() { }

    protected override IEnumerator Match()
    {
        Wipe(); score[0] = score[1] = 0; misses = saved = feints = 0; Eye(false); hud.Tag("0 : 0", "발 떼면 짐"); Side(0); foreach (var a in new[] { me, him }) Up(a, 1); int n = 0; while (score[0] < 3 && score[1] < 3) yield return Bout(++n); bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); Loose(); hud.Tag();
        yield return Result(win ? 0 : 1, win ? $"{score[0]} 대 {score[1]}, 이겼다!" : $"{score[0]} 대 {score[1]}, 졌다", win ? new[] { "너 밥 뭐 먹었냐?", "나 어제 발목 삐었었잖아." } : new[] { "몸무게 차이지, 이건.", "크크, 너 종이냐?" });
    }
    void Up(Acting a, float v) { var m = a.GetComponentInChildren<Momjit>(); if (m) { m.Up[0] = m.Up[1] = v; m.Want[0] = m.Want[1] = v > 0 ? 0 : -1; m.crisp = v > 0 ? 1 : 0; } }
    void Loose() { foreach (var a in new[] { me, him }) { Up(a, 0); a.reachW = a.reachW2 = 0; } step[0] = step[1] = 0; }
    IEnumerator Bout(int n)
    {
        phase = "준비"; live = false; touch = false; for (int i = 0; i < 2; i++) { s[i] = new St(); mind[i] = new Mind { wait = Random.Range(.5f, 1.3f) }; step[i] = 0; Body(i).Face(0); } Up(me, 1); Up(him, 1); Side(.5f); talk.Hint("마우스 오른쪽", "밀기", "왼쪽", "손 빼기", "A D", "버티기"); for (float t = 0; t < .9f; t += Time.deltaTime) { Sim(Time.deltaTime, true); yield return null; }
        Say(1, n == 1 ? new[] { "손 대. 시작!", "발 붙이고. 시작!" } : new[] { "다시. 시작!", "이번엔 진짜다. 시작!" }); hud.Big("시작!", .5f, Gold); live = true; phase = "밀치기"; int lost = -1; float t0 = 0; while (lost < 0) { t0 += Time.deltaTime; Sim(Time.deltaTime, false); for (int i = 0; i < 2; i++) if (s[i].down && lost < 0) lost = i; yield return null; }
        live = false; phase = "넘어짐"; var q = s[lost]; bool fore = q.fall > 0; int win = 1 - lost; score[win]++; hud.Tag($"{score[0]} : {score[1]}", "발 떼면 짐"); last = $"{n}번째 {(win == 0 ? "이김" : "짐")} {score[0]}:{score[1]} {(fore ? "앞으로" : "뒤로")} {t0:0.0}초, 헛밀기 {misses}, 버팀 {saved}, 속임 {feints}"; var b = Body(lost); Up(b, 0); b.reachW = b.reachW2 = 0; b.Face(3); Body(win).Face(2); Snd("aww", win == 1 ? .4f : .15f); Sfx.Play(ear, Kkik, .7f); cam.Shake(.25f); Rumble(.6f, .12f);
        if (fore) { step[lost] = .16f; step[win] = -.20f; b.Go(new Acting.Pose().Hip(0, -.09f, .06f, 26).Back(20, 0, 0, 12, 0, 0).Head(-12).Hand(.26f, .78f, .26f, -.24f, .72f, .30f).Elbow(1.4f, 1.4f).Foot(.03f, 0, .26f, -.03f, 0, -.16f).Tip(0, 38, 8, -8), 5, .55f); } else { step[lost] = -.30f; bool sit = q.hitV > 1.5f; if (sit) { b.Go(new Acting.Pose().Hip(0, -.44f, -.10f, -16).Back(10, 0, 0, 12, 0, 0).Head(-6).Hand(.26f, .10f, -.16f, -.26f, .10f, -.16f).Elbow(.6f, .6f, .9f, .9f).Foot(.07f, .02f, .30f, -.07f, .02f, .30f).Tip(-18, -18, 14, -14), 3.6f, .6f); StartCoroutine(After(.22f, () => { Snd("kung", .5f, 1.2f); cam.Shake(.2f); })); } else b.Go(new Acting.Pose().Hip(0, -.07f, -.07f, -8).Back(-6, 0, 0, -6, 0, 0).Head(6).Hand(.38f, .96f, .10f, -.38f, .92f, .10f).Elbow(1.5f, 1.5f).Foot(.05f, 0, .12f, -.05f, 0, -.20f).Tip(-8, 0, 12, -14), 5, .5f); }
        cam.To(new Vector3(lost == 0 ? -.16f : .16f, .72f, -1.16f), new Vector3(lost == 0 ? -.22f : .22f, .53f, 0), 58, .35f); hud.Big(win == 0 ? fore ? "헛손질!" : "밀었다!" : fore ? "앞으로 쏠림" : "발 떨어짐", .9f, win == 0 ? Gold : Pale); float w = 0; for (float t = 0; t < 1.7f; t += Time.deltaTime) { w = Mathf.MoveTowards(w, 1, Time.deltaTime * 4); var v = Body(win); if (t < .1f) { Up(v, 0); v.Go(Acting.Stand, 3, .7f); } v.reachW = v.reachW2 = 1 - w; if (t > .55f && t - Time.deltaTime <= .55f) Say(1, win == 0 ? fore ? new[] { "아 거기서 손을 빼냐!", "야 치사하게 피하기 있냐?" } : new[] { "바닥이 미끄럽다고, 여기.", "아직 시작 안 했는데!" } : fore ? new[] { "크크, 허공에다 뭐 하냐.", "너 혼자 넘어지네?" } : new[] { "봤냐? 살짝 밀었는데.", "너 뒤에 누구 있냐? 왜 가." }); yield return null; }
        if (score[0] < 3 && score[1] < 3) { b.Off(); step[0] = step[1] = 0; b.Go(Acting.Stand, 3, .8f); yield return new WaitForSeconds(.45f); }
    }

    // ── 한 박자 ──
    void Sim(float dt, bool calm)
    {
        if (dt <= 0) return; var st = Pad.Stroke(); var at = new Vector3(X(0), .78f, 0); mpp = Mathf.Max(.0004f, Mathf.Abs(Slide(at, Vector3.back, new Vector2(Ttara.Px, 0)).x)); float dh = calm ? 0 : Slide(at, Vector3.back, st).x / Len; float k = Pad.Move.x; key_ = calm ? 0 : k; float a0; Think(1, dt, calm, out float hv1, out a0); int n = Mathf.Max(1, Mathf.CeilToInt(dt / .008f)); float h = dt / n; for (int i = 0; i < 2; i++) s[i].was = s[i].h;
        for (int i = 0; i < n; i++) { Hand(0, dh / n / h, h, calm); Hand(1, hv1, h, calm); Meet(h, calm); Lean(0, key_, h, calm); Lean(1, a0, h, calm); }
        for (int i = 0; i < 2; i++) Show(i, dt); if (live) { float d = Mathf.Max(Mathf.Abs(s[0].b), Mathf.Abs(s[1].b)); pace = Mathf.MoveTowards(pace, d > .80f ? .55f : 1, Real.Dt * 6); cam.Near(d > .7f ? .16f : 0); if (Mathf.Abs(s[0].b) > .7f) talk.Hint(s[0].b > 0 ? "A" : "D", "버티기!"); else if (danger_) talk.Hint("마우스 오른쪽", "밀기", "왼쪽", "손 빼기", "A D", "버티기"); danger_ = Mathf.Abs(s[0].b) > .7f; } else { pace = 1; cam.Near(0); }
    }
    bool danger_;
    void Hand(int w, float v, float h, bool calm)
    {
        var q = s[w]; if (calm) { q.h = Mathf.MoveTowards(q.h, .36f, h * 2); q.hv = 0; return; } v = Mathf.Clamp(v, -11, 11); q.hv = Mathf.Lerp(q.hv, v, 1 - Mathf.Exp(-60 * h)); float to = q.h + v * h; if (to >= 1) { if (!q.end && q.hv > 2.6f && !touch) { q.end = true; q.bv += q.hv * Len * 1.42f; Snd("hwak", .4f, 1.1f); if (w == 0) misses++; } to = 1; } else if (to < .9f) q.end = false; if (to < 0) to = 0; float dh = to - q.h; q.h = to; if (dh < 0) q.bv += dh * .95f; else if (!touch) q.bv += dh * .40f; q.load *= Mathf.Exp(-3.2f * h);
    }
    // 손바닥이 닿음. 빠른 쪽이 밀고, 뒤로 쏠려 있던 애가 더 밀림
    void Meet(float h, bool calm)
    {
        var a = s[0]; var b = s[1]; float gap = X(1) - X(0); clapAt -= h; if (gap > .004f) { if (touch && gap > .02f) { touch = false; for (int i = 0; i < 2; i++) { var q = s[i]; var o = s[1 - i]; if (o.hv < -1.4f && q.load > .10f) { q.bv += Mathf.Min(1.0f, q.load) * 3.4f; if (i == 0) misses++; } q.load = 0; } } return; }
        float va = Mathf.Max(0, a.hv) * Len, vb = Mathf.Max(0, b.hv) * Len; if (!touch) { touch = true; float J = va + vb; if (J > .12f && !calm) { Hit(b, va, vb); Hit(a, vb, va); float loud = Mathf.Clamp01(J / 2.4f); if (clapAt <= 0) { clapAt = .06f; Sfx.Play(ear, Jjak, .25f + .7f * loud, Mathf.Lerp(1.15f, .88f, loud) * Random.Range(.97f, 1.03f)); } var at = new Vector3((X(0) + X(1)) / 2, .80f, 0); if (J > .9f) { puffs.Spark(at, Vector3.up, (int)(3 + 6 * loud)); Thud(.03f + .05f * loud); cam.Shake(.10f + .22f * loud); cam.Punch(.4f * loud); Rumble(.3f + .6f * loud, .07f); } else Rumble(.15f, .03f); a.load = b.load = 0; } }
        else { float pa = Mathf.Max(0, a.hv) * h, pb = Mathf.Max(0, b.hv) * h; b.bv -= pa * 1.55f; a.bv -= pb * 1.55f; a.bv += pa * .25f; b.bv += pb * .25f; a.load += pa; b.load += pb; }
        float over = -gap / Len, sa = va + .25f + Mathf.Max(0, a.b) * .5f, sb = vb + .25f + Mathf.Max(0, b.b) * .5f; a.h = Mathf.Max(0, a.h - over * sb / (sa + sb)); b.h = Mathf.Max(0, b.h - over * sa / (sa + sb));
    }
    static void Hit(St q, float by, float own) { if (by < .10f) return; float soft = q.h < .22f ? 1.25f : 1, back = 1 + Mathf.Clamp(-q.b, -.4f, .6f) * 1.4f; q.bv -= Mathf.Max(0, by - own * .55f) * 1.75f * soft * back; q.bv -= by * .22f; q.hitV = by; }
    void Lean(int w, float key, float h, bool calm)
    {
        var q = s[w]; if (q.down) return; if (calm) { q.b *= Mathf.Exp(-8 * h); q.bv = 0; return; } float a = Mathf.Abs(q.b), k = a < .62f ? -21 : a < .74f ? Mathf.Lerp(-21, 5.5f, (a - .62f) / .12f) : 5.5f; q.bv += (k * q.b - 3.1f * q.bv + key * (a > .62f ? 11.5f : 7)) * h; q.b += q.bv * h; if (a > .74f) q.danger += h; else if (q.danger > 0) { if (q.danger > .10f && w == 0) { saved++; if (live) { hud.Big("버텼다!", .5f, Gold); Sfx.Play(ear, Kkik, .4f, 1.2f); } } q.danger = 0; } if (a >= 1) { q.down = true; q.fall = Mathf.Sign(q.b); }
    }
    void Show(int w, float dt)
    {
        var q = s[w]; var b = Body(w); if (q.down) return; float a = Mathf.Abs(q.b), f = Mathf.Clamp01((a - .70f) / .2f), dir = w == 0 ? 1 : -1; sway += dt; b.Go(Body_(q.b, q.h, Mathf.Sin(Time.time * 17) * f), 9, .9f); b.Face(a > .7f ? 3 : Mathf.Abs(q.hv) > 2 ? 6 : mind[w].mode == 0 ? 5 : 5); float x = X(w), y = .76f + q.h * .05f; for (int i = 0; i < 2; i++) { float s_ = i == 0 ? 1 : -1; var side = new Vector3(0, 0, -dir * s_); var p = new Vector3(x, y, 0) + side * .085f; if (f > 0) { float ph = Time.time * 15 + i * Mathf.PI; p = Vector3.Lerp(p, new Vector3(-dir * stand + dir * (.10f + .16f * Mathf.Cos(ph)), .90f + .20f * Mathf.Sin(ph), 0) + side * .30f, f); } if (i == 0) { b.reach = W(p); b.reachW = 1; } else { b.reach2 = W(p); b.reachW2 = 1; } } b.See(Body(1 - w).Head.position);
    }

    // ── 두는 머리 ── 상대 손을 조금 늦게 봄. 솜씨가 좋을수록 덜 늦음
    void Think(int w, float dt, bool calm, out float hv, out float key)
    {
        hv = 0; key = 0; if (calm) return; var m = mind[w]; var q = s[w]; var o = s[1 - w]; float sk = w == 1 ? Mathf.Clamp01(.08f + hard * .95f) : botSk, now = Time.time; m.late.Enqueue((now, o.hv, o.b, o.h)); float lag = Mathf.Lerp(.27f, .115f, sk); while (m.late.Count > 0 && now - m.late.Peek().at > lag) { var z = m.late.Dequeue(); m.fhv = z.hv; m.fb = z.b; m.fh = z.h; }
        if (Mathf.Abs(q.b) > Mathf.Lerp(.72f, .50f, sk)) { m.keyT += dt; if (m.keyT > Mathf.Lerp(.24f, .05f, sk)) key = -Mathf.Sign(q.b); } else { m.keyT = 0; if (Mathf.Abs(q.b) > .28f && sk > .4f) key = -Mathf.Sign(q.b) * .6f; }
        m.t += dt; m.wait -= dt; if (m.mode != 3 && m.fhv > 2.1f && !touch && m.seen <= 0) { m.seen = .30f; if (Random.value < Mathf.Lerp(.30f, .80f, sk) && m.mode != 1) { m.mode = 3; m.t = 0; } } m.seen -= dt;
        bool open = m.fb < -.22f || m.fh < .16f && m.fhv > -.5f; if (m.mode == 0 && open && m.fb > -.7f && Random.value < dt * Mathf.Lerp(1.5f, 9, sk)) { m.mode = 1; m.t = 0; m.speed = Mathf.Lerp(4.4f, 6.6f, sk); } if (m.mode == 0 && m.fb > .50f) { m.mode = 3; m.t = 0; }
        if (m.mode == 0 && m.wait <= 0) { m.wait = Random.Range(.55f, 1.55f) * Mathf.Lerp(1.3f, .85f, sk); m.t = 0; if (Random.value < Mathf.Lerp(.15f, .42f, sk)) { m.mode = 2; m.speed = 5.4f; if (w == 0) feints++; } else { m.mode = 1; m.speed = Random.value < Mathf.Lerp(.55f, .22f, sk) ? Random.Range(6.2f, 8.2f) : Random.Range(3.2f, 5.2f); } }
        float rest = .36f + .03f * Mathf.Sin(now * 2.3f + w * 2); switch (m.mode) { case 1: hv = m.speed * Mathf.Clamp01(m.t / .045f); if (q.h > .94f || m.t > (touch ? .26f : .30f)) { m.mode = 0; m.wait = Mathf.Max(m.wait, .3f); } break; case 2: hv = m.t < .075f ? m.speed : m.t < .15f ? 0 : -3; if (m.t > .24f) { m.mode = 0; m.wait = Random.Range(.06f, .30f); } break; case 3: hv = q.h > .05f ? -7.5f : 0; if (m.t > Mathf.Lerp(.36f, .26f, sk) && m.fhv < 1) { m.mode = 0; m.wait = Mathf.Min(m.wait, Random.Range(.1f, .5f)); } break; default: hv = Mathf.Clamp((rest - q.h) * 7, -3.2f, 2.2f); break; }
    }
    float botSk = .5f; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; botK = new Key[0]; if (!live) return; botSk = skill; float dt = Mathf.Max(.001f, Time.deltaTime); Think(0, dt, false, out float hv, out float key); mv = new Vector2(Mathf.Clamp(hv * dt * Len / mpp, -160, 160), 0); botK = key > .3f ? new[] { Key.D } : key < -.3f ? new[] { Key.A } : new Key[0];
    }
    protected override void Wipe() { live = false; pace = 1; if (cam) cam.Near(0); Loose(); }
}
