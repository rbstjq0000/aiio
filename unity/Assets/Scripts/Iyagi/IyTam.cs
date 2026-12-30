using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 물건 들여다보기, 둘러보고 찾기, 테이프로 붙이기
public partial class Iyagi
{
    static Paeng PaengOf() => FindAnyObjectByType<Paeng>(FindObjectsInactive.Include);
    static Transform Jo_(Paeng pg, string n, Transform up, Vector3 at, Quaternion r) { var m = pg ? System.Array.Find(pg.parts, x => x.name == n) : null; if (!m) { Note("팽이 조각 없음 " + n); return null; } var g = new GameObject(n).transform; g.SetParent(up, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = m; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = pg.topMat; g.localPosition = at; g.localRotation = r; return g; }

    // ── 팽이 보기 ── 코앞에 내밂. 마우스로 돌려 볼 수 있음
    IEnumerator PaengiBogi()
    {
        var b = Find("덕배"); var pg = PaengOf(); if (!b || !pg) { Note("없음 팽이 보기"); yield break; } var z = b.transform; var act = b.act; var d = me.transform.position - z.position; b.Turn(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); yield return new WaitForSeconds(.30f);
        var t = Topi(pg, Paengi.Of(0), 1.62f); left.Add(t.gameObject); Vector3 P(float u) => z.TransformPoint(Vector3.Lerp(new Vector3(.12f, .62f, .10f), new Vector3(.03f, .885f, .36f), Ease_(u))); float a = 0, v = 40, tick = 0, sec = 0; b.frozen = true; act.Face(2); Sfx.Play(ear, "rustle", .3f, 1.2f);
        void Put(float u) { act.reach = P(u) + z.right * .028f - Vector3.up * .012f; act.reachW = Mathf.Clamp01(u * 1.5f); Momjit.Nip(act, 0); t.position = P(u); t.rotation = z.rotation * Quaternion.Euler(58, 0, 0) * Quaternion.Euler(0, a, 0); act.See(me.Top, .8f); }
        eye.Fix(z.TransformPoint(new Vector3(.07f, 1.00f, 1.02f)), z.TransformPoint(new Vector3(.01f, 1.005f, .10f)), 38); yield return Over_(.32f, Put); Sfx.Play(ear, "chak", .5f);
        while (sec < 2.9f) { float dt = Time.deltaTime; sec += dt; v = Mathf.Lerp(v, 40, 1 - Mathf.Exp(-1.6f * dt)) - Stroke_().x * 1500; v = Mathf.Clamp(v, -1400, 1400); a += v * dt; tick += Mathf.Abs(v) * dt; if (tick > 30) { tick = 0; if (Mathf.Abs(v) > 160) Sfx.Play(ear, "tick", .22f, 1.4f); } Put(1); yield return null; }
        yield return Over_(.25f, u => Put(1 - u)); Destroy(t.gameObject); Momjit.Nip(act, 0, false); act.reachW = 0; act.lookW = 0; b.frozen = false; b.Look(me); eye.End(); play_ += 3;
    }

    // ── 바닥에 놓인 틀이랑 팽이 ──
    void Kkeunkin(float x, float z)
    {
        var pg = PaengOf(); if (!pg) return; var g = new GameObject("끊긴 팽이").transform; left.Add(g.gameObject); float y = Gil.Floor(new Vector3(x, 0, z), 0); g.position = new Vector3(x, y > -50 ? y : 0, z); var l = Jo_(pg, "lun0", g, new Vector3(-.05f, .006f, 0), Quaternion.Euler(0, 40, 0)); if (l) l.localScale = new Vector3(1, 1, -1);
        var t = Topi(pg, Paengi.Of(0), 1); t.SetParent(g, false); t.localPosition = new Vector3(.10f, .021f, .06f); t.localRotation = Quaternion.Euler(0, 20, 76);
    }

    // ── 줄 끊은 애 찾기 ── 한 애가 자꾸 돌아서서 등을 안 보여 줌. 빙 돌아 뒤로 가거나, 딴 데 보게 하고 뒤로 감
    IEnumerator Beomin()
    {
        var b = Find("동수"); var deok = Find("덕배"); if (!b) { Jump("실토"); yield break; } var pg = PaengOf(); var z = b.transform; Transform hip = null; foreach (var q in b.GetComponentsInChildren<Transform>(true)) if (q.name == "Hips") { hip = q; break; }
        var tie = Jo_(pg, "cord", hip ? hip : z, Vector3.zero, Quaternion.identity); if (tie) { float h = hip ? hip.position.y : z.position.y + .5f; tie.SetPositionAndRotation(new Vector3(0, h + .075f, 0) + new Vector3(z.position.x, 0, z.position.z) + z.right * .062f - z.forward * .128f, Quaternion.LookRotation(Vector3.down - z.forward * -.30f, -z.forward)); }
        if (deok) deok.Look(b); b.Halt(); b.frozen = false; foreach (var o in All) if (o && o != me && o != b) o.Look(me); if (!free) Free(); eye.Toward(z.position); ui.Task("줄 끊은 애 찾기"); boy.things = new Thing[0]; if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; }
        float t = 0, late = 0, spin = 0, dizzy = 0, fool = 0, talkT = 1.2f, foot = 0; int fooled = 0; float y0 = z.eulerAngles.y, w = 0; Vector3 hard = default; string tell = ""; Baeu tellee = null; float tellAt = 0; int st = 0; float stT = 0; var asked = new HashSet<string>();
        while (true)
        {
            float dt = Mathf.Max(.0001f, Time.deltaTime); t += dt; talkT -= dt; var d = me.transform.position - z.position; d.y = 0; float far = d.magnitude; float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; bool near = far < 4.2f;
            // 돌아서는 몸. 늦게 알아채고, 뱅뱅 돌면 어지러움
            if (fool > 0) { fool -= dt; var h = hard - z.position; want = Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg; near = true; } float off = Mathf.DeltaAngle(z.eulerAngles.y, want); late = Mathf.Abs(off) > 12 ? late + dt : 0; float goal = dizzy > 0 || !near ? 0 : late > (fool > 0 ? .05f : .16f) || Mathf.Abs(w) > 20 ? Mathf.Clamp(off * 5, fool > 0 ? -330 : -140, fool > 0 ? 330 : 140) : 0; w = Mathf.MoveTowards(w, goal, dt * 900); z.Rotate(0, w * dt, 0);
            if (Mathf.Abs(w) > 25) { b.folk.speed = Mathf.Max(b.folk.speed, .6f); if ((foot -= Mathf.Abs(w) * dt) < 0) { foot = 70; Sfx.Play(b.ear, "sabak", .18f, Random.Range(.8f, 1f)); } } else b.folk.speed = Mathf.MoveTowards(b.folk.speed, 0, dt * 4);
            if (fool <= 0) spin = Mathf.Abs(w) > 60 ? spin + w * dt : Mathf.MoveTowards(spin, 0, dt * 60); if (Mathf.Abs(spin) > 620 && dizzy <= 0) { dizzy = 2.6f; spin = 0; b.act.Face(3); Banter("범인 어지러워", b); b.act.shake = .4f; } if (dizzy > 0 && (dizzy -= dt) <= 0) { b.act.shake = 0; b.act.Face(0); }
            b.Look(fool > 0 ? hard : null); if (fool <= 0 && dizzy <= 0) b.Look(me);
            if (near && far < 2.2f && talkT < 0 && Mathf.Abs(w) > 60 && fool <= 0 && dizzy <= 0) { talkT = Banter("범인 동수", b) + 1.6f; }
            // 등 뒤로 갔으면 보임
            float behind = Vector3.Angle(-z.forward, d); bool see = far < 1.30f && behind < 62; if (see && tie) { boy.talk.Mark(tie.position + Vector3.up * .05f, "E", "뒷주머니 보기"); if (Pad.Use || gil && t > 2) break; }
            // 딴 애들한테 묻기
            Baeu who = null; float best = 1.25f; if (!see) foreach (var o in All) { if (!o || o == me || o == b || !o.isActiveAndEnabled) continue; float f = Vector3.Distance(o.transform.position, me.transform.position); if (f < best) { best = f; who = o; } }
            if (who && tellAt <= t) { boy.talk.Mark(who.Top + Vector3.up * .10f, "E", who == deok ? fooled < 2 ? "부탁하기" : "물어보기" : "물어보기"); if (Pad.Use || gil && tell == who.who) { tell = ""; tellee = who; asked.Add(who.who); var e = me.transform.position - who.transform.position; who.Turn(Mathf.Atan2(e.x, e.z) * Mathf.Rad2Deg);
                    if (who == deok && fooled < 2) { tellAt = t + Banter("범인 하드", who) + .4f; who.Do("가리킴", 1.6f); hard = z.position + Quaternion.Euler(0, fooled == 0 ? 70 : -80, 0) * (z.position - who.transform.position).normalized * 5; if (fooled == 0) { StartCoroutine(After(.55f, () => { fool = 2.7f; Banter("범인 속음", b); })); } else StartCoroutine(After(.8f, () => Banter("범인 안속음", b))); fooled++; }
                    else tellAt = t + Banter("범인 " + who.who, who) + .3f; } }
            if (son) { var o = st == 0 ? Find("지혜") : deok; if (st < 2 && (!o || asked.Contains(o.who))) st++; else Aim(st < 2 ? o.transform.position + o.transform.forward * .8f : z.position - z.forward * .85f); if (t > 60) { Note("못 찾음 범인 자판"); break; } }
            else if (bot)
            {
                stT += dt; if (st == 0) { var o = Find("지혜"); if (!o || asked.Contains("지혜")) { st = 1; stT = 0; } else if (!me.Going) { if (Vector3.Distance(o.transform.position, me.transform.position) < 1.2f) tell = "지혜"; else me.Go(o.transform.position + o.transform.forward * .8f, null); } }
                else if (st == 1) { if (!deok || asked.Contains("덕배")) { st = 2; stT = 0; } else if (!me.Going) { if (Vector3.Distance(deok.transform.position, me.transform.position) < 1.2f) tell = "덕배"; else me.Go(deok.transform.position + deok.transform.forward * .8f, null); } }
                else if (stT > .35f) { stT = 0; me.Go(z.position - z.forward * .85f, null, true); } if (t > 40) { Note("못 찾음 범인"); break; }
            }
            yield return null;
        }
        walkT += t; Lock(); me.Halt(); ui.Task(""); b.act.shake = 0; dizzy = 0; b.Halt(); b.Look((Baeu)null); var to = z.position - z.forward * .74f; var dd = z.position - me.transform.position; me.Go(to, z.eulerAngles.y); for (float k = 0; k < 1.2f && me.Going; k += Time.deltaTime) yield return null; me.Turn(z.eulerAngles.y);
        // 뽑기. 드르륵 하고 나옴
        if (tie) { eye.Fix(z.TransformPoint(new Vector3(.62f, .98f, -.98f)), tie.position + Vector3.up * .02f, 34); yield return new WaitForSeconds(.35f); var a = me.act; var p0 = tie.position; var ring = tie.TransformPoint(new Vector3(0, 0, -.016f)); me.Do("", 0); me.Look(p0); yield return Over_(.28f, u => { a.reach = Vector3.Lerp(me.transform.TransformPoint(new Vector3(.12f, .7f, .2f)), ring, Ease_(u)); a.reachW = Ease_(u); a.grip++; }); Momjit.Nip(a, 0); var off0 = tie.position - ring; for (int i = 0; i < 7; i++) StartCoroutine(After(i * .035f, () => Sfx.Play(ear, "tick", .5f, 1.5f))); Sfx.Play(ear, "zip", .5f, 1.2f); tie.SetParent(null, true); left.Add(tie.gameObject); var q0 = tie.rotation; var hold = me.transform.TransformPoint(new Vector3(.06f, .98f, .30f));
            yield return Over_(.34f, u => { a.reach = Vector3.Lerp(ring, hold, Ease_(u)); a.reachW = 1; a.grip++; tie.position = a.reach + off0; }); b.act.Face(3); b.Turn(z.eulerAngles.y + 180); me.keep = (x, dt) => { if (!x || !a) return; a.reach = x.transform.TransformPoint(new Vector3(.08f, .92f, .28f)); a.reachW = 1; a.grip++; Momjit.Nip(a, 0); if (tie) { tie.position = a.reach - tie.TransformVector(new Vector3(0, 0, -.016f)); } }; yield return new WaitForSeconds(.25f); StartCoroutine(After(7, () => { if (me && a) { me.keep = null; a.reachW = 0; Momjit.Nip(a, 0, false); if (tie) Destroy(tie.gameObject); } })); }
        play_ += t; eye.Hold(); Jump("실토");
    }

    // ── 테이프로 붙이기 ── 왼손에 든 조각을 대고 누르면 붙들고 있음. 테이프는 누른 채 끌면 드르륵 풀리고 놓으면 끊김. 조각이랑 벽에 다 걸쳐야 붙은 것
    // 분식집에서 많이 보던 파란 간이 의자
    void Stool_(Vector3 at)
    {
        var m = Cm(new Color32(52, 96, 176, 255), .55f); var r = new GameObject("간이 의자").transform; r.position = at; left.Add(r.gameObject); Vector2 V(float a, float b) => new Vector2(a, b); Ob("앉는 데", Lathe(new[] { V(.150f, StoolH - .060f), V(.146f, StoolH - .012f), V(.136f, StoolH), V(.030f, StoolH), V(.024f, StoolH - .010f), V(0, StoolH - .010f) }, 36), m, default, Quaternion.identity, Vector3.one, r); Ob("테", Lathe(new[] { V(.156f, StoolH - .064f), V(.156f, StoolH - .056f), V(.149f, StoolH - .054f) }, 36), m, default, Quaternion.identity, Vector3.one, r); Ob("허리테", Lathe(new[] { V(.150f, .150f), V(.158f, .150f), V(.157f, .166f), V(.149f, .166f) }, 36), m, default, Quaternion.identity, Vector3.one, r);
        for (int i = 0; i < 4; i++) { float a = 45 + i * 90; var q = Quaternion.Euler(0, a, 0); var l = Box("다리", q * new Vector3(0, (StoolH - .05f) / 2, .150f), new Vector3(.050f, StoolH - .05f, .014f), m, r, a); l.localRotation = q * Quaternion.Euler(4.5f, 0, 0); }
    }
    const float StoolH = .42f, JoW = .213f, JoH = .2305f, TapeW = .0165f;
    IEnumerator Butigi()
    {
        var d = dal; if (d == null) { Set("유월", 2); yield break; } if (d.jo) { yield break; } var act = me.act; me.frozen = true; var z = me.transform; float gy = z.position.y; Stool_(new Vector3(1.91f, gy, -1.20f)); var from = z.position; var up = new Vector3(1.91f, gy + StoolH, -1.20f); float y0 = z.eulerAngles.y;
        eye.Fix(new Vector3(1.24f, 1.68f, -2.24f), new Vector3(2.12f, 1.47f, -1.37f), 37); Sfx.Play(me.ear, "hop", .3f); yield return Over_(.36f, u => { z.SetPositionAndRotation(Vector3.Lerp(from, up, Ease_(u)) + Vector3.up * .10f * Mathf.Sin(u * Mathf.PI), Quaternion.Euler(0, Mathf.LerpAngle(y0, 104, Ease_(u)), 0)); }); Sfx.Play(ear, "tok", .4f, .8f);
        // 오월 장부터 넘겨 올림
        if (d.may) { Vector3 Edge() => d.root.TransformPoint(new Vector3(.02f, d.line[24].x, -d.line[24].y - .014f)); yield return Over_(.28f, u => { act.reach = Edge(); act.reachW = Ease_(u); act.grip++; act.See(d.root.TransformPoint(new Vector3(0, -.3f, 0)), 1); }); Sfx.Play(ear, "flap", .35f, 1.1f); yield return Over_(.45f, u => { d.lift = Ease_(u); Curl(d); d.may.Draw(); act.reach = Edge(); act.reachW = 1 - Ease_(Mathf.Clamp01(u * 1.8f - .8f)); act.grip++; }); }
        var jo = Pan_("유월 조각", Pm("달력조각", .1f, true), new Vector3(-.12f, -.62f, -.09f), Quaternion.identity, JoW, JoH, d.root); d.jo = jo; var cam = boy.cam.GetComponent<Camera>(); var tapeM = IyArt.One.tape ? IyArt.One.tape : Cm(new Color32(238, 226, 190, 255), .7f);
        var roll = Ob("테이프 뭉치", Lathe(new[] { new Vector2(.016f, -.008f), new Vector2(.028f, -.008f), new Vector2(.028f, .008f), new Vector2(.016f, .008f), new Vector2(.016f, -.008f) }), Cm(new Color32(222, 204, 148, 255), .75f), default, Quaternion.identity, Vector3.one, d.root); roll.gameObject.SetActive(false);
        var hand = new Vector3(-.02f, -.46f, 0); float ang = 0, t = 0, lift = 1, tick = 0; bool set = false, was = false; Transform now = null; Vector3 a0 = default; int good = 0, n = 0; float botT = 0; int botN = 0; ui.Keys("왼쪽 단추", "대고 누르기");
        Vector3 W(Vector3 p, float f = 0) => d.root.TransformPoint(new Vector3(p.x, p.y, -.005f - f)); bool On(Vector3 p) { var q = Quaternion.Euler(0, 0, -ang) * (p - new Vector3(jo.localPosition.x, jo.localPosition.y, 0)); return Mathf.Abs(q.x) < JoW / 2 && Mathf.Abs(q.y) < JoH / 2; }
        while (true)
        {
            float dt = Mathf.Max(.0001f, Time.deltaTime); t += dt; var mv = Stroke_(); var go = d.root.InverseTransformVector(Ttara.On(cam, W(hand), -d.root.forward, mv)); go.z = 0; hand += go; hand.x = Mathf.Clamp(hand.x, -.30f, .30f); hand.y = Mathf.Clamp(hand.y, -.60f, .02f); bool press = Pad.Hit;
            if (!set)
            {
                ang = Mathf.Lerp(ang, Mathf.Clamp(-go.x / dt * 14, -16, 16) + 5 * Mathf.Sin(t * 2.1f), 1 - Mathf.Exp(-7 * dt)); lift = Mathf.MoveTowards(lift, press ? 0 : 1, dt * 9); jo.localPosition = new Vector3(hand.x, hand.y, -.0045f - .030f * lift); jo.localRotation = Quaternion.Euler(-6 * lift, 0, ang);
                if (press && lift <= .02f && Mathf.Abs(hand.x) < DalW / 2 - .02f && hand.y < -.05f && hand.y > -DalH + .02f) { set = true; Sfx.Play(ear, "press", .6f); jo.localPosition = new Vector3(hand.x, hand.y, -.0045f); jo.localRotation = Quaternion.Euler(0, 0, ang); roll.gameObject.SetActive(true); ui.Keys("누른 채 끌기", "테이프 붙이기"); was = true; }
            }
            else
            {
                if (press && !was && !now) { a0 = hand; now = Box("테이프", default, new Vector3(.001f, TapeW, .0004f), tapeM, d.root); Sfx.Play(ear, "tap", .3f, 1.3f); }
                if (now) { var e = hand - a0; float l = Mathf.Min(.16f, e.magnitude); var dir = l > .004f ? e.normalized : Vector3.right; if (e.magnitude > .16f) hand = a0 + dir * .16f; now.localPosition = a0 + dir * l * .5f + Vector3.back * (.0050f + .0001f * n); now.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg); now.localScale = new Vector3(Mathf.Max(.001f, l), TapeW, .0004f); tick += go.magnitude; if (tick > .008f) { tick = 0; Sfx.Play(ear, Jjik, .22f, 1.5f + Random.Range(-.1f, .1f)); }
                    if (!press) { if (l < .022f) { Destroy(now.gameObject); } else { var b_ = a0 + dir * l; bool x = On(a0), y = On(b_); Sfx.Play(ear, Jjik, .7f, 1.1f); act.Kick(0, -.2f); if (x != y) good++; else if (!x) { bool mid = On((a0 + b_) * .5f); if (mid) good++; } d.tape.Add(now); Set("테" + n + "x", now.localPosition.x); Set("테" + n + "y", now.localPosition.y); Set("테" + n + "a", now.localEulerAngles.z); Set("테" + n + "l", l); n++; Set("테수", n); } now = null; } }
                if (good >= 2 && !now) { ui.Keys("누른 채 끌기", "테이프 붙이기", "E", "다 붙임"); if (Pad.Use || bot && n >= 4) break; } if (n >= 8 && !now) { if (good < 2) good = 2; break; }
            }
            was = press; act.reach2 = set ? W(new Vector3(jo.localPosition.x, jo.localPosition.y, 0) + Quaternion.Euler(0, 0, ang) * new Vector3(-.05f, -.06f, 0), .012f) : W(hand + new Vector3(-.03f, -JoH * .30f, 0), .012f + .030f * lift); act.reachW2 = Mathf.MoveTowards(act.reachW2, 1, dt * 5); act.reach = set ? W(hand, .022f) : z.TransformPoint(new Vector3(.17f, .78f, .20f)); act.reachW = Mathf.MoveTowards(act.reachW, set ? 1 : .6f, dt * 5); act.grip++; if (set) Momjit.Nip(act, 0); act.See(W(hand), 1);
            roll.localPosition = hand + new Vector3(.012f, .024f, -.030f); roll.localRotation = Quaternion.Euler(90, 0, 0) * Quaternion.Euler(0, hand.x * 3000, 0);
            if (bot)
            {
                botT += dt; Vector3 aim; bool pr = false; if (!set) { aim = new Vector3(.01f, -.30f, 0); pr = (aim - hand).magnitude < .02f && botT > .8f; }
                else { var c = jo.localPosition; c.z = 0; var ed = new[] { new Vector3(-JoW / 2, JoH * .3f, 0), new Vector3(JoW / 2, JoH * .3f, 0), new Vector3(-JoW / 2, -JoH * .35f, 0), new Vector3(JoW / 2, -JoH * .35f, 0) }[Mathf.Min(3, n)]; var o = new Vector3(Mathf.Sign(ed.x) * .034f, .012f, 0); if (botN == 0) { aim = c + ed - o; if ((aim - hand).magnitude < .008f && botT > .15f) { botN = 1; botT = 0; } } else { aim = c + ed + o; pr = !((aim - hand).magnitude < .008f && botT > .2f); if (!pr) { botN = 0; botT = 0; } } }
                var s0 = cam.WorldToScreenPoint(W(hand)); var s1 = cam.WorldToScreenPoint(W(hand + Vector3.ClampMagnitude(aim - hand, .55f * dt))); Hand_((Vector2)(s1 - s0) * (1080f / Screen.height), pr);
            }
            if (t > 90) { Note("못 붙임"); break; } yield return null;
        }
        Hand_(default); ui.Keys(); Set("유월", 2); Set("유월x", jo.localPosition.x); Set("유월y", jo.localPosition.y); Set("유월a", ang); roll.gameObject.SetActive(false); Momjit.Nip(act, 0, false); Sfx.Play(ear, "press", .5f); yield return Over_(.30f, u => { act.reachW = 1 - u; act.reachW2 = 1 - Ease_(u); }); act.lookW = 0; from = z.position; var dn = new Vector3(1.20f, gy, -1.38f); y0 = z.eulerAngles.y; yield return Over_(.36f, u => z.SetPositionAndRotation(Vector3.Lerp(from, dn, Ease_(u)) + Vector3.up * .06f * Mathf.Sin(u * Mathf.PI), Quaternion.Euler(0, Mathf.LerpAngle(y0, 90, Ease_(u)), 0))); Sfx.Play(ear, "tok", .4f, .7f); me.frozen = false; play_ += t + 1.5f;
    }
}
