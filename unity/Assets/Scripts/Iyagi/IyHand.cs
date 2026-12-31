#if DEVELOPMENT_BUILD || MAKCHA_TEST
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 이야기 속 놀이를 혼자 두는 손. MatdaeTest랑 DdakTest에 있는 것을 짧게 옮김
public partial class IyTest
{
    string was = "", hint = ""; float inp, err, hold, slant; Vector2 miss, errD; bool pressed, down, aimed; AlkkaRule.Shot plan; int lap = -1;
    void Play(Thing d)
    {
        float skill = Iyagi.skill, dt = Mathf.Max(.001f, Time.unscaledDeltaTime); string p = d is ISiheom ih && !(d is Ddak { rubber: true }) ? ih.Dan : d is Duel u ? u.phase : d is Ddak k0 ? k0.phase : ""; if (p != was) { was = p; inp = 0; pressed = down = false; lap = -1; hold = 0; err = Bell() * Mathf.Lerp(.22f, .03f, skill); miss = new Vector2(Bell(), Bell()) * Mathf.Lerp(.035f, .006f, skill); errD = new Vector2(Bell(), Bell()) * Mathf.Lerp(.05f, .006f, skill); }
        inp += Mathf.Min(.04f, Real.Dt); var mv = Vector2.zero; bool press = false; float wheel = 0;
        if (d is ISiheom si && !(d is Ddak { rubber: true })) si.Siheom(skill, inp, ref mv, ref press);
        else if (d is Noli o)
        {
            o.Brain(skill, inp, ref mv, ref press, ref wheel); if (o is Gong gg && gg.His) press = gg.ScareNow(skill); if (!Pad.Busy && !(o is Tte)) mv = Vector2.zero; var ks = new List<Key>(); if (o.botR) { o.botR = false; ks.Add(Key.R); } if (o.botK != null) ks.AddRange(o.botK); if (o is Tte te) { if (te.kW) ks.Add(Key.W); if (te.kA) ks.Add(Key.A); if (te.kS) ks.Add(Key.S); if (te.kD) ks.Add(Key.D); if (te.kSpace) ks.Add(Key.Space); if (te.kR) ks.Add(Key.R); if (te.kQ) ks.Add(Key.Q); if (te.kE) ks.Add(Key.E); } Keys(ks.ToArray());
        }
        else if (d is Paeng a)
        {
            if (p == "고르기") press = inp > 1.6f && Mathf.Repeat(inp, .4f) < .1f; else if (p == "겨누기") { mv = new Vector2(Mathf.Sin(inp * 4), Mathf.Cos(inp * 3)) * 6; press = inp > 1 && Mathf.Repeat(inp, .4f) < .1f; } else if (p == "사이") press = inp > .6f && Mathf.Repeat(inp, .4f) < .1f;
            else if (p == "쏘기") { if (a.clock > .06f + Mathf.Abs(err) * .5f) mv = new Vector2(miss.x * 300, -Mathf.Lerp(.9f, 2.3f, skill) / .00032f) * dt; else if (a.clock > -1.2f && a.clock < -.4f) mv = new Vector2(0, -.02f / .00032f) * dt; } else if (p == "싸움" && a.rule != null && a.rule.Mind(0, skill, Time.deltaTime)) press = true;
        }
        else if (d is Alkka k)
        {
            if (p == "모양") { if (!pressed && inp > 1) { pressed = true; wheel = 120; } press = inp > 1.8f && Mathf.Repeat(inp, .4f) < .1f; }
            else if (p == "0겨누기" && k.rule != null) { if (inp < .3f) lap = -1; else if (lap != k.rule.shots) { lap = k.rule.shots; plan.score = -99; foreach (var s in k.rule.Ideas(0)) { var q = s; q.score = k.rule.Score(q, 0); if (q.score > plan.score) plan = q; } plan = AlkkaRule.Miss(plan, Bell() * Mathf.Lerp(4.5f, 1, skill), Bell() * .1f); } else if (!k.down) { var to = k.rule.all[plan.id].p - k.cursor; mv = Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / .0004f * .3f, 40); press = inp > .9f && to.magnitude < .003f && k.sel == plan.id; hold = 0; pressed = aimed = false; } else if (!k.held) { hold += Time.deltaTime; float da = Mathf.DeltaAngle(k.yaw, Mathf.Atan2(plan.dir.y, plan.dir.x) * Mathf.Rad2Deg); mv = new Vector2(Mathf.Clamp(-da * 10, -30, 30), hold < .4f ? 1.5f : 0); aimed |= hold > 1.2f && Mathf.Abs(da) < .12f; press = aimed; /* 살짝 지나쳐도 한번 누르면 안 뗌 */ if (aimed) mv = Vector2.zero; miss = new Vector2(Bell() * Mathf.Lerp(.35f, .05f, skill), 0); } else { press = true; if (k.draw >= .9f) pressed = true; if (pressed) mv = Flick.Hand(plan.power, miss.x, Vector2.up); } }
        }
        else if (d is Hak hk && hk.rule != null)
        {
            if (p == "끝") { if (inp > 1.5f && Mathf.Repeat(inp, .8f) < .1f) Keys(Key.E); else Keys(); } else if (p == "0겨누기") { if (inp < .05f) { slant = Bell() * Mathf.Lerp(.4f, .05f, skill); hold = Mathf.Clamp(1.0f - Mathf.Abs(Bell()) * Mathf.Lerp(.5f, .08f, skill), .2f, 1); pressed = false; if (Random.value < .25f) wheel = 120; } var to = hk.rule.Best(hk.way) + miss - hk.aim; if (!hk.held) { mv = Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / .0004f * .25f, 30); press = inp > 1.1f && to.magnitude < .006f; } else { press = true; if (hk.draw >= .9f) pressed = true; if (pressed) mv = Flick.Hand(hold, slant, hk.way == 0 ? Vector2.up : Vector2.down); } if (Has("cheat") && hk.sneaks < 4 && inp > .8f) { press = false; mv = Vector2.zero; if (inp > 3 || hk.sneaks % 2 == 1) { if (Mathf.Repeat(inp, .4f) < .08f) Keys(Key.R); else Keys(); } } else if (Has("cheat")) Keys(); }
        }
        else if (d is Mini mn)
        {
            if (p == "끝") { if (inp > 1.5f && Mathf.Repeat(inp, .8f) < .1f) Keys(Key.E); else Keys(); } else if (p == "부품") { bool wait = Has("cheat") && mn.sneaks < 1; if (wait && (mn.away || Has("deul"))) { if (Mathf.Repeat(inp, .3f) < .06f) Keys(Key.R); else Keys(); } else if (Has("cheat")) Keys(); if (!pressed && Mathf.Repeat(inp, .8f) < .05f) wheel = Random.value < .5f ? 120 : -120; press = !wait && Mathf.Repeat(inp, .8f) > .55f && Mathf.Repeat(inp, .8f) < .65f; pressed = wheel != 0; } else if (p == "사이") press = inp > .6f && Mathf.Repeat(inp, .4f) < .1f; else if (p == "준비") { if (inp < .1f || mn.clock < -8) hold = Bell() * Mathf.Lerp(.16f, .035f, skill) + (Has("foul") && Random.value < .5f ? -.3f : .02f); press = inp > 1 && !(mn.clock > -3 && mn.clock >= hold); if (mn.clock > -3 && mn.clock >= hold - .07f) mv = new Vector2(Mathf.Lerp(24, 95, skill), miss.y * 200) * Real.Dt * 60; }
            else if (p == "달리기" && mn.rule != null) { var mc = mn.rule.car[0]; if (mc.lap != lap) { lap = mc.lap; hold = Random.value < Mathf.Lerp(.5f, .02f, skill) || Has("lazy") ? -9 : Bell() * Mathf.Lerp(.16f, .035f, skill); } var to = mn.spot - mn.palm; mv = Vector2.ClampMagnitude(new Vector2(-to.x, -to.y) / .0004f * .15f, 30); press = hold > -8 && !mc.off && mc.done < 0 && !mc.passed && mc.press < 0 && mn.rule.ToGo(0) <= hold; if (Has("lazy") && Mathf.Repeat(inp, 3) < .1f) { mv = Vector2.zero; press = true; } } if (p != "달리기") lap = -1;
        }
        else if (d is Jiu ju)
        {
            if (p == "끝") { if (inp > 1.5f && Mathf.Repeat(inp, .8f) < .1f) Keys(Key.E); else Keys(); } else if (p == "고르기") { if (!pressed && inp > .5f) { pressed = true; wheel = Random.value < .5f ? 120 : -120; } press = inp > 1.4f && Mathf.Repeat(inp, .4f) < .1f; } else if (p == "0겨누기" && ju.rule != null) { var foe = new Vector2(ju.rule.put[1].p.x, ju.rule.put[1].p.z); var from = new Vector2(ju.rule.put[0].p.x, ju.rule.put[0].p.z); if (inp < .05f) { slant = Bell() * Mathf.Lerp(5, 1, skill); miss = new Vector2(Bell() * Mathf.Lerp(.35f, .05f, skill), Bell() * Mathf.Lerp(.025f, .006f, skill)); pressed = false; if (Random.value < .2f) wheel = 120; } float need = JiuRule.Need(ju.rule.put[0].kind, ju.way, (foe - from).magnitude + .008f + miss.y + (ju.way == 1 ? .12f : 0)); if (!ju.held) { float da = Mathf.DeltaAngle(ju.yaw, Mathf.Atan2(foe.y - from.y, foe.x - from.x) * Mathf.Rad2Deg + slant); mv = new Vector2(Mathf.Clamp(-da * 10, -30, 30), inp < .6f ? 1.5f : 0); press = inp > 1.4f && Mathf.Abs(da) < .15f; } else { press = true; if (ju.draw >= .9f) pressed = true; if (pressed) mv = Flick.Hand(need, miss.x, Vector2.up); } if (Has("cheat") && ju.sneaks < 4 && inp > .8f) { press = false; mv = Vector2.zero; if (inp > 3 || ju.sneaks % 2 == 1) { if (Mathf.Repeat(inp, .4f) < .08f) Keys(Key.R); else Keys(); } } else if (Has("cheat")) Keys(); }
        }
        else if (d is IceBox) { if (inp > 2.5f && Mathf.Repeat(inp, .8f) < .1f) Keys(Key.E); else Keys(); }
        else if (d is Ddak z)
        {
            if (p == "0깔기") { mv = new Vector2(Mathf.Sin(inp * 4) * 9, Mathf.Cos(inp * 3) * 5); press = inp > 2.0f && Mathf.Repeat(inp, .4f) < .12f; }
            else if (p == "0겨누기" && z.rule != null && z.rule.ground >= 0 && z.seat[0] is Human h) { if (inp < .05f) { slant = Bell() * Mathf.Lerp(.35f, .05f, skill); hold = Mathf.Clamp(1.0f - Mathf.Abs(Bell()) * Mathf.Lerp(.5f, .08f, skill), .15f, 1); pressed = false; } var to = z.rule.Best + errD - h.aim; if (!z.wound) { pressed = false; mv = Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / .0004f * .12f, 40); press = inp > 1.5f && (to.magnitude < .008f || down); } else { press = true; if (z.draw >= .9f) pressed = true; if (pressed) mv = Flick.Hand(hold, slant, Vector2.down); } }
        }
        // 한 자리에서 오래 못 넘어가면 손을 떼고 처음부터. 왜 그랬는지 적어 둠
        if (d is Alkka k1 && p == "0겨누기" && inp > 14) { Iyagi.Note($"알까기 손 멈춤 고른 {k1.sel} 할 {plan.id} 눌림 {k1.down} {k1.held} 각 {Mathf.DeltaAngle(k1.yaw, Mathf.Atan2(plan.dir.y, plan.dir.x) * Mathf.Rad2Deg):0.00} 기다림 {hold:0.0} 당김 {k1.draw:0.00} 세기 {plan.power:0.00} 누름 {press} 마우스 {Mouse.current == mouse} {Mouse.current?.leftButton.isPressed} 움직임 {mv.x:0.00}"); Pic("알까기멈춤"); inp = .2f; hold = 0; pressed = press = aimed = false; mv = Vector2.zero; }
        Mouse_(mv, press, wheel); down = press;
    }
}
#endif
