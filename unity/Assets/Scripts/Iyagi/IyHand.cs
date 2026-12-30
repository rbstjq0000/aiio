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
        float skill = Iyagi.skill, dt = Mathf.Max(.001f, Time.unscaledDeltaTime); string p = d is Duel u ? u.phase : d is Ddak k0 ? k0.phase : ""; if (p != was) { was = p; inp = 0; pressed = down = false; lap = -1; hold = 0; err = Bell() * Mathf.Lerp(.22f, .03f, skill); miss = new Vector2(Bell(), Bell()) * Mathf.Lerp(.035f, .006f, skill); errD = new Vector2(Bell(), Bell()) * Mathf.Lerp(.05f, .006f, skill); }
        inp += Mathf.Min(.04f, Real.Dt); var mv = Vector2.zero; bool press = false; float wheel = 0;
        if (d is Noli o)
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
