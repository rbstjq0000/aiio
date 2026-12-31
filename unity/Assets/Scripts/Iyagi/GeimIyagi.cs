using System.Collections;
using UnityEngine;

// 이야기에서 쓰는 게임기(ChJip.cs의 나머지 반쪽). 손님이 하겠다는 팩을 찾아 꽂고, 하는 동안 화면이 깨지면 잠깐 멀쩡해지는 때에 맞춰 때림
// 부르는 건 IyBiga.cs. 누가 와서 뭘 하는지는 대본이 정함. 시험 손은 Robot
public partial class Geim
{
    public static System.Func<Geim, IEnumerator> story; bool flash, live, paused; int force = -1; Baeu son; float acc, tiltTo, vlift; System.Func<Pan.In> hand; AudioSource buzz; Coroutine dol; Iyagi iy => Iyagi.one;
    new void Say(params string[] s) { if (story == null) base.Say(s); }      // 이야기에서는 말도 대본에서
    public static int Beon(string n) => System.Array.IndexOf(Kind, n); public bool On => power; Vector3 Jari => new Vector3(.92f, T_, .02f); Vector3 Yeop => new Vector3(1.336f, T_, -.066f); float T_ => Iyagi.me ? Iyagi.me.transform.position.y : 0; Vector3 Tv => tv ? tv.transform.position + Vector3.up * .3f : new Vector3(1.68f, .78f, .55f);
    void Got(float fov = 46) => Eye(-.40f, -1.04f, .92f, V(-1.60f, -.46f, .60f), fov);      // 게임기, 텔레비전, 때리는 내가 한 화면에

    // ── 남이 하는 동안 배경에서 도는 것 ── 1/60초씩 잘라야 저절로 두는 손이 제대로 둠
    IEnumerator Dol(bool held)
    {
        live = true; acc = vlift = lift = tilt = tiltTo = 0; float grab = held ? 2 : 0; var a = pad.position; var ra = pad.rotation; pad.SetParent(null, true); if (son && son.act && !held) son.act.Go(son.Anja(1), 2.4f, .9f); bool sat = held;
        while (live && son && g != null)
        {
            yield return null; if (!son || !pad) break; float d = Mathf.Min(dt, .12f); grab = Mathf.MoveTowards(grab, 2, d * 3f); if (grab > 1 && !sat) { sat = true; if (son.act) son.act.Go(son.Anja(0), 2.4f, .9f); }
            if (!broken && !paused && grab >= 2) { acc += d; for (int n = 0; acc >= 1 / 60f && n < 8; n++) { acc -= 1 / 60f; var i = hand != null ? hand() : default; g.Step(1 / 60f, i); tiltTo = i.move.x; if (i.ad) { vlift += .30f; if (son.act) son.act.Kick(1, .12f); } } }
            vlift += (-lift * 420 - vlift * 26) * d; lift += vlift * d; tilt = Mathf.Lerp(tilt, tiltTo, 1 - Mathf.Exp(-12 * d)); if ((late -= d) <= 0) { late = 1 / 40f; Show(); }
            if (say == "아야" && son.act) son.act.Kick(12, 50); say = null; var z = son.transform; var r = z.rotation * Quaternion.Euler(-34 - lift * 260, 0, -tilt * 16) * Quaternion.Euler(0, 180, 0); var p = z.position + z.rotation * new Vector3(tilt * .012f, .30f + lift, .27f); float u = Ease(Mathf.Clamp01(grab - 1)); pad.SetPositionAndRotation(Vector3.Lerp(a, p, u), Quaternion.Slerp(ra, r, u)); Jwi(son, pad, Mathf.Clamp01(grab * 1.4f));
        }
        live = false;
    }
    void Jwi(Baeu o, Transform p, float w) { if (!o || !o.act) return; o.act.reach = p.TransformPoint(-.060f, 0, -.008f); o.act.reach2 = p.TransformPoint(.060f, 0, -.008f); o.act.reachW = o.act.reachW2 = w; o.act.grip++; Kkida.Dwi(o.act, () => Pae(o, p, w)); }
    // 양쪽에서 받쳐 쥐고 엄지는 단추 위(ChJip의 Jwi_랑 같음)
    static void Pae(Baeu o, Transform p, float w) { if (!o || !p) return; var r = o.transform.rotation; for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; JipSon.Daegi(o.act, i, p.TransformPoint(-s * .042f, .001f, .004f), r * new Vector3(-s * .50f, .42f, .75f), p.up + r * Vector3.right * (-s * .15f), .001f, w, r * new Vector3(s, -1, 0)); } }
    // 패드를 바닥에 내려놓음
    IEnumerator Nwa()
    {
        if (dol != null) StopCoroutine(dol); dol = null; live = true; var a = pad.position; var ra = pad.rotation; Rest(); var e = pad.position; var re = pad.rotation; for (float x = 0; x < .35f; x += dt) { float u = Ease(x / .35f); pad.SetPositionAndRotation(Vector3.Lerp(a, e, u), Quaternion.Slerp(ra, re, u)); Jwi(son, pad, 1 - u * .3f); yield return null; }
        pad.SetPositionAndRotation(e, re); Snd("tok", .3f, .8f); if (son && son.act) son.act.reachW = son.act.reachW2 = 0; live = false; Cord_();
    }
    IEnumerator Oemgi(Vector3 to, float yaw, float s = .42f) { var a = T.position; var q = T.rotation; to.y = a.y; me.Go(Knee, 3); yield return Over(s, u => T.SetPositionAndRotation(Vector3.Lerp(a, to, Ease(u)), Quaternion.Slerp(q, Quaternion.Euler(0, yaw, 0), Ease(u)))); }

    // ── 화면 깨짐 ── 0.95초마다 잠깐 멀쩡해짐. 그때 때리면 낫고, 딴 때 때리면 딴 모양으로 깨짐
    void Kkae() { broken = true; flash = false; how = (how + 1) % 3; if (!buzz) { float n = 0; buzz = Loop(Sfx.New("화면 지직", .9f, (x, r) => { n += ((float)r.NextDouble() * 2 - 1 - n) * .5f; return .45f * n * (.6f + .4f * Mathf.Sign(Mathf.Sin(x * 6.2832f * 60))) + .20f * Mathf.Sign(Mathf.Sin(x * 6.2832f * 120)); })); buzz.minDistance = 2; } buzz.volume = .20f; buzz.Play(); if (tvs) Sfx.Bip(tvs, 90, 88, .22f, .2f); }
    void Nat() { broken = flash = false; if (buzz) buzz.Stop(); late = 0; if (tvs) { Sfx.Bip(tvs, 660, 660, .07f, .16f); Sfx.Bip(tvs, 990, 990, .12f, .16f); } }
    Vector3 Wit => con.TransformPoint(-.02f, .075f, .055f); int healed, missed;
    IEnumerator Gochi(System.Action tired = null)
    {
        Kkae(); me.Go(Bow, 3.4f); var up = Wit + Vector3.up * .15f - Vector3.right * .05f; float w = 0, s = 0; int cyc = 0; bool was = false, first = true; int need = Robot && Random.value > Iyagi.skill ? 2 : 1; bool wild = Robot && Random.value < .3f; var h0 = me.Palm; iy.Banter2(son ? "깨짐 " + son.who : "깨짐"); t.talk.Hint("Space", "때리기");
        while (broken)
        {
            yield return null; s += dt; w += dt; float ph = Mathf.Repeat(w, .95f); flash = ph > .64f; if (flash && !was) { cyc++; if (first && healed < 2) { iy.Banter2("지금"); first = false; } } was = flash; if (buzz) buzz.volume = flash ? 0 : .20f; float u = Mathf.Clamp01(s / .22f); me.reach = Vector3.Lerp(h0, up + Vector3.up * .008f * Mathf.Sin(s * 7), Ease(u)); me.reachW = Mathf.Max(me.reachW, u); if (!live && (late -= dt) <= 0) { late = 1 / 40f; Show(); }
            if (tired != null && s > 6.5f) { tired(); tired = null; }
            bool r_ = Robot && (wild ? s > .8f && !flash : flash && ph > .72f && cyc >= need); if (Iyagi.son) Iyagi.Move_(default, r_); bool hit = Robot && !Iyagi.son ? r_ : Pad.Click && s > .15f; if (!hit) continue; wild = false; bool good = flash; var lo = Wit; for (float x = 0; x < .06f; x += dt) { me.reach = Vector3.Lerp(up, lo, x * x / .0036f); yield return null; w += dt; good |= flash = Mathf.Repeat(w, .95f) > .64f; }
            me.reach = lo; Snd("teok", .6f, .8f); Snd("tok", .5f, .6f); me.Kick(1, -.6f); Dust(lo - Vector3.up * .06f, 3); StartCoroutine(Tteum()); if (good) { healed++; Nat(); } else { missed++; how = (how + 1) % 3; w = 0; was = false; iy.Banter2("헛침"); }
            for (float x = 0; x < .18f; x += dt) { me.reach = Vector3.Lerp(lo, up, Ease(x / .18f)); if (broken) { w += dt; if (!live && (late -= dt) <= 0) { late = 1 / 40f; Show(); } } yield return null; } h0 = up; s = Mathf.Max(s, .3f);
        }
        t.talk.Hint(); yield return Drop(.2f); me.Go(Knee, 3);
    }
    IEnumerator Tteum() { var c0 = con.localPosition; for (float x = 0; x < .22f; x += dt) { float u = x / .22f; con.localPosition = c0 + new Vector3(0, .010f * Mathf.Sin(u * 9.4f) * (1 - u), 0); con.localRotation = Front * Quaternion.Euler(3 * Mathf.Sin(u * 14) * (1 - u), 0, 0); yield return null; } con.localPosition = c0; con.localRotation = Front; }

    // ── 팩 찾아 꽂기 ── want가 -1이면 아무거나(합본만 빼고)
    IEnumerator Chatgi(int want_)
    {
        if (slot >= 0 && slot == want_ || want_ < 0 && slot >= 0 && slot != 4) yield break; if (power) yield return Switch(false); if (slot >= 0) { yield return Pull(); yield return Back_(); } bool wrong = Robot && want_ >= 0 && Random.value < .5f; Geim.want = Robot ? Mathf.Max(0, want_) : -1;
        while (true) { if (pick < 0) pick = 0; if (Robot) pick = want_ < 0 ? 1 : wrong ? (want_ + 1) % N : want_; wrong = false; yield return Choose(); if (pick < 0) continue; if (want_ < 0 ? pick != 4 : pick == want_) break; iy.Banter(want_ < 0 ? "팩 합본" : "팩 " + (son ? son.who : ""), want_ < 0 ? null : son); yield return Back_(); }
        Geim.want = -1; if (want_ < 0 || Dirt(pick) > .12f) yield return Blow(); yield return Push();
    }

    // ── 처음 틀기 ── 덕배가 때리는 때를 가르쳐 주고, 내가 한 판
    public IEnumerator Baeugi(Baeu deok)
    {
        tries = whack = healed = 0; son = null; t.cam.near = 1; me.Go(Knee, 3); Snd("teok", .2f, 1.2f); if (deok) deok.Go(new Vector3(1.02f, T_, 1.20f), 133); yield return Near_(C, .40f, .4f); yield return Chatgi(-1); if (deok) { deok.Body("구경"); deok.Look(Tv); deok.Pin(60); }
        force = 1; yield return Switch(true); force = -1; Got(); yield return Oemgi(Yeop, 29); var k = StartCoroutine(Kkamppak()); yield return iy.Part("배우기깨짐"); StopCoroutine(k); yield return Gochi(); yield return iy.Part("배우기나옴"); g.Demo(); yield return Sit_(); yield return Nae(40);
        me.hop = 0; Vector3 a = pad.position; var ra = pad.rotation; me.reachW2 = 0; Rest(); var e = pad.position; var re = pad.rotation; pad.SetPositionAndRotation(a, ra); me.Go(Bow, 3); yield return Over(.4f, u => { pad.SetPositionAndRotation(Vector3.Lerp(a, e, Ease(u)), Quaternion.Slerp(ra, re, u)); me.reach = pad.position + Vector3.up * .02f; }); Snd("tok", .3f, .8f); yield return Drop(.2f);
    }
    IEnumerator Kkamppak() { float w = 0; while (true) { yield return null; w += dt; flash = Mathf.Repeat(w, .95f) > .64f; if ((late -= dt) <= 0) { late = 1 / 40f; Show(); } } }
    // 내가 한 판. 목숨 하나. 오래 살면 옆에서 말을 걸 때까지만
    IEnumerator Nae(float max)
    {
        g.Play(); g.Once(); Sfx.Bip(tvs, 880, 1320, .14f, .2f); t.talk.Hint(Keys()); float s = 0, v = 0, jolt = 0, gap = 5;
        while (g.mode == Pan.Mode.Play && s < max)
        {
            yield return null; s += dt; gap -= dt; var i = Robot ? s < 16 ? g.Robot() : default : Read(); if (Iyagi.son) { Iyagi.Move_(i.move, i.a || i.ad, i.b || i.bd); i = Read(); } Tick(i); v += (-lift * 420 - v * 26) * dt; lift += v * dt; if (i.ad) { v += .34f; me.Kick(1, .16f); } tilt = Mathf.Lerp(tilt, i.move.x, 1 - Mathf.Exp(-12 * dt)); PadAt(out var p, out var r); pad.SetPositionAndRotation(p, r); Grip(); jolt = Mathf.MoveTowards(jolt, 0, dt * 4); me.hop = Mathf.Sin(jolt * Mathf.PI) * .03f;
            if (say == "아야") { jolt = 1; me.Kick(12, 60); if (gap < 2) { gap = 6; iy.Banter("배우기아야"); } } else if (gap < 0) { gap = 9; iy.Banter("배우기구경"); } say = null;
        }
        if (Iyagi.son) Iyagi.Key_(); t.talk.Hint(); for (float x = 0; x < .9f; x += dt) { Tick(default); Grip(); yield return null; }
    }

    // ── 손님 한 판 ──
    public IEnumerator Sonnim(Baeu b_, int want_)
    {
        son = b_; tries = whack = missed = 0; t.cam.near = 1; if ((son.transform.position - Jari).sqrMagnitude > .01f) son.Go(Jari, 56); me.Go(Knee, 3); yield return Near_(C, .40f, .4f); yield return Chatgi(want_); force = 0; if (!power) yield return Switch(true); else { g.Demo(); Got(); } force = -1; yield return Anchigi(); yield return Oemgi(Yeop, 29);
        dol = StartCoroutine(Dol(false)); hand = null; yield return W(.75f); if (g is PanHap) yield return Hap_(); else yield return Han(want_ == 3 ? 15 : 14, 3); yield return W(.5f); yield return Nwa(); son.Look((Baeu)null);
    }
    // 손님이 자리에 앉음
    IEnumerator Anchigi() { for (float x = 0; x < 4 && son.Going; x += dt) yield return null; if ((son.transform.position - Jari).sqrMagnitude > .02f) son.Put(Jari, 56, true); son.Turn(56); son.Body("밥"); son.Look(Tv); son.Pin(200); }
    // 하는 동안 몇 번 깨짐. end초가 지나면 손이 굳어서 저절로 죽음. 너무 오래 못 고치면 무효라고 처음부터
    IEnumerator Han(float end, int breaks)
    {
        float s = 0, next = R(2.4f, 3.4f); bool again = false; g.Play(); g.Once(); Sfx.Bip(tvs, 880, 1320, .14f, .2f); hand = () => s < end ? g.Robot() : default; float mal = R(3, 5);
        while (g.mode == Pan.Mode.Play)
        {
            yield return null; if (!broken) s += dt; if ((mal -= dt) < 0) { mal = R(5, 7); iy.Banter2("구경 " + son.who); }
            if (breaks > 0 && s > next && s < end - 1) { breaks--; yield return Gochi(() => { if (again) return; again = true; iy.Banter("무효 " + son.who, son); s = 0; }); if (again && s == 0) { g.Play(); g.Once(); s = .01f; } next = s + R(2.6f, 3.8f); mal = Mathf.Max(mal, 1.6f); } if (s > end + 6) g.Quit();
        }
        hand = null;
    }
    // 합본. 목록을 내려 가며 열어 보는데 자꾸 본 게 나옴
    IEnumerator Hap_()
    {
        var list = (PanHap)g; list.Play(); int first = -1, n = 0; bool ad = false; foreach (var (roll, play) in new[] { (1.3f, 3.6f), (1.2f, 3.0f), (2.6f, 2.8f) })
        {
            g = list; now = "합본"; list.open = null; float s = 0; hand = () => { var i = new Pan.In { ad = ad }; if (!ad && (s < roll || (n == 2) != (list.At % 4 == first))) i.move = new Vector2(0, -1); return i; }; while (s < roll + .4f || (n == 2) != (list.At % 4 == first) && n > 0 && s < roll + 2) { yield return null; s += dt; }
            ad = true; for (float x = 0; x < .5f && list.open == null; x += dt) yield return null; ad = false; string k = list.open ?? "콩콩"; int mod = list.openMod; if (n == 0) first = list.At % 4; now = k; var p = Pan.New(k, 40 + n * 7); p.mod = mod; g = p; Wire(); p.Play(); hand = () => p.Robot(); s = 0; bool broke = n != 1; while (s < play) { yield return null; if (!broken) s += dt; if (broke && s > 1.4f) { broke = false; yield return Gochi(); } } if (n == 2) iy.Banter("합본또"); n++;
        }
        for (float x = 0; x < 1.2f; x += dt) yield return null; g = list; now = "합본"; list.Play(); hand = null;
    }

    // ── 덕순이 ── 진짜 패드면 그냥 한 판. 안 꽂은 패드면 하는 척만 하고, 내가 뒤에서 외치는 대로 눌러 줌
    public IEnumerator Jinjja(Baeu b_)
    {
        son = b_; t.cam.near = 1; me.Go(Knee, 3); if (!power) { force = 0; yield return Near_(C, .42f, .3f); yield return Switch(true); force = -1; } yield return Anchigi(); Got(); yield return Oemgi(Yeop, 29, .3f); dol = StartCoroutine(Dol(false)); yield return W(.7f); float s = 0; g.Play(); g.Once(); hand = () => new Pan.In { move = new Vector2(1, 0), ad = Mathf.Repeat(s, 1.3f) < .02f, a = Mathf.Repeat(s, 1.3f) < .2f }; while (g.mode == Pan.Mode.Play && s < 11) { yield return null; s += dt; } if (g.mode == Pan.Mode.Play) g.Quit(); yield return W(.7f); yield return Nwa();
    }
    Transform pad2; LineRenderer cord2; Vector3 Kkeut_ => new Vector3(.70f, T_ + .006f, -.10f);
    void Pad2(Baeu o, float w) { var z = o.transform; var p = z.position + z.rotation * new Vector3(0, .27f + lift2, .24f); pad2.SetPositionAndRotation(p, z.rotation * Quaternion.Euler(-34 - lift2 * 260, 0, 0) * Quaternion.Euler(0, 180, 0)); Jwi(o, pad2, w); var a = pad2.TransformPoint(0, .008f, -.026f); var b_ = end2; for (int i = 0; i < 14; i++) { float u = i / 13f; var q = Vector3.Lerp(a, b_, u) + z.right * .10f * Mathf.Sin(u * 7) * u * (1 - u) * 2; q.y = Mathf.Max(T_ + .004f, Mathf.Lerp(a.y, b_.y, 1 - (1 - u) * (1 - u) * (1 - u))); cord2.SetPosition(i, q); } } float lift2, v2; Vector3 end2;
    public IEnumerator Gajja(Baeu soon)
    {
        son = null; if (!power) { force = 0; me.Go(Knee, 3); yield return Near_(C, .42f, .3f); yield return Switch(true); force = -1; } pad2 = Chu("gpad", transform); pad2.SetParent(null, true); cord2 = new GameObject("안 꽂은 줄").AddComponent<LineRenderer>(); cord2.transform.SetParent(pad2, false); cord2.useWorldSpace = true; cord2.positionCount = 14; cord2.widthMultiplier = .0046f; cord2.numCornerVertices = 2; cord2.sharedMaterial = cord.sharedMaterial; end2 = Kkeut_;
        soon.Put(Jari, 56, true); soon.Body("밥"); soon.Look(Tv); soon.Pin(200); lift2 = v2 = 0; float w = 0; var keep = soon.keep; soon.keep = (o, d) => { w = Mathf.MoveTowards(w, 1, d * 3); v2 += (-lift2 * 420 - v2 * 26) * d; lift2 += v2 * d; if (pad2) Pad2(o, w); };
        { pad.SetParent(null, true); Vector3 p0 = T.position, p1 = new Vector3(.46f, T.position.y, -.34f); var q0 = T.rotation; var q1 = Quaternion.Euler(0, 52, 0); Vector3 a = pad.position; var ra = pad.rotation; me.Go(Cross, 2.4f, .85f); lift = tilt = press = 0; Eye(.86f, -.16f, 1.10f, V(-1.56f, -.24f, .62f), 31); yield return Over(.55f, u => { T.SetPositionAndRotation(Vector3.Lerp(p0, p1, Ease(u)), Quaternion.Slerp(q0, q1, Ease(u))); PadAt(out var p, out var r); pad.SetPositionAndRotation(Vector3.Lerp(a, p, Ease(u)), Quaternion.Slerp(ra, r, Ease(u))); Grip(Ease(u)); Tick(default); }); }
        yield return iy.Part("덕순시작"); var kong = g as PanKong; g.Play(); if (kong != null) kong.To(1, false); Sfx.Bip(tvs, 880, 1320, .14f, .2f); t.talk.Hint("Space", "뛰기", "A", "뒤로", "D+Shift", "달리기"); string[] mal = { "뛴다", "뒤로", "가만", "달린다" }; int cmd = -1, last = -1, wrong = 0, n = 0; float next = 1.6f, ct = 0, got = 0, v = 0; bool bad = false, botBad = false;
        while (wrong < 3 && (n < 8 || cmd >= 0))
        {
            yield return null; var i = Read(); if (Robot) i = botBad || cmd < 0 || ct < .35f ? new Pan.In { move = new Vector2(cmd == 2 || cmd < 0 ? 0 : 0, 0) } : cmd == 0 ? new Pan.In { ad = got == 0, a = true } : cmd == 1 ? new Pan.In { move = Vector2.left } : cmd == 3 ? new Pan.In { move = Vector2.right, b = true } : default; if (g.mode != Pan.Mode.Play) { g.Play(); if (kong != null) kong.To(1, false); } Tick(i); v += (-lift * 420 - v * 26) * dt; lift += v * dt; if (i.ad) { v += .34f; me.Kick(1, .16f); } tilt = Mathf.Lerp(tilt, i.move.x, 1 - Mathf.Exp(-12 * dt)); PadAt(out var p, out var r); pad.SetPositionAndRotation(p, r); Grip(); say = null;
            if (cmd < 0) { if ((next -= dt) > 0) continue; do cmd = n == 0 ? 0 : Random.Range(0, 4); while (cmd == last); last = cmd; n++; ct = got = 0; bad = false; botBad = Robot && Random.value > .55f + Iyagi.skill * .4f; iy.Banter("덕순 " + mal[cmd], soon); if (cmd == 0) { v2 += .5f; soon.act?.Kick(1, .3f); } else if (cmd != 2) { v2 += .2f; } continue; }
            ct += dt; if (cmd == 0) got += i.ad ? 1 : 0; else if (cmd == 1) got += i.move.x < -.3f ? dt / .16f : 0; else if (cmd == 3) got += i.move.x > .3f && i.b ? dt / .16f : 0; else if (ct > .55f && (Mathf.Abs(i.move.x) > .3f || i.a) || cmd == 2 && botBad && ct > .7f) bad = true; if (cmd != 2 && got < 1 && ct < 1.35f) continue; if (cmd == 2 && !bad && ct < 1.45f) continue;
            bool ok = cmd == 2 ? !bad : got >= 1; if (!ok) { wrong++; soon.Look(end2 + Vector3.up * .25f); soon.Pin(1.3f); if (wrong < 3) iy.Banter("덕순이상", soon); } else if (n % 3 == 0) iy.Banter2("덕순구경"); cmd = -1; next = Mathf.Lerp(1.5f, .95f, n / 8f) + (ok ? 0 : .7f); if (!ok) StartCoroutine(DasiBwa(soon));
        }
        t.talk.Hint(); iy.Set("들통", wrong >= 3 ? 1 : 0); Iyagi.Note($"덕순이 {n}번, 틀림 {wrong}"); if (wrong >= 3) { soon.Look(end2); soon.Pin(3); var e0 = end2; for (float x = 0; x < .9f; x += dt) { end2 = Vector3.Lerp(e0, soon.transform.TransformPoint(.10f, .42f, .24f), Ease(x / .9f)); yield return null; } }
        { Vector3 a = pad.position; var ra = pad.rotation; Rest(); var e = pad.position; var re = pad.rotation; me.reachW2 = 0; for (float x = 0; x < .3f; x += dt) { float u = Ease(x / .3f); pad.SetPositionAndRotation(Vector3.Lerp(a, e, u), Quaternion.Slerp(ra, re, u)); me.reachW = 1 - u; yield return null; } }
    }
    IEnumerator DasiBwa(Baeu o) { yield return W(1.2f); if (o && live_) { o.Look(Tv); o.Pin(200); } } bool live_ => pad2;
    public void Chium() { if (pad2) Destroy(pad2.gameObject); pad2 = null; }      // 안 꽂은 패드를 치움

    // ── 남이 하고 있는 판을 바로 켬 ── 까만 화면에서 미리
    public void Kkoji(int k) { if (con == null) return; if (dol != null) StopCoroutine(dol); dol = null; live = false; if (power) Off_(); power = false; Lamp(); if (slot >= 0 && slot != k) Home(slot, 0); pack[k].SetParent(con, false); pack[k].localPosition = new Vector3(0, .073f, -.02f); pack[k].localRotation = Quaternion.identity; slot = pick = k; seat = 1; for (int i = 0; i < 5; i++) dust[k, i] = 0; Rest(); Cord_(); }
    public void Kyeo(Baeu b_, int k, int pan)
    {
        Kkoji(k); Chium(); power = true; Lamp(); if (!face) Screen_(); if (!face) return; face.enabled = glow.enabled = true; now = Kind[k]; g = Pan.New(now, 27); Wire(); g.Play(); son = b_; Pan_(pan); broken = flash = paused = false; dol = StartCoroutine(Dol(true));
    }
    // 2 앞쪽 판, 3 왕두더지 코앞, 4 왕두더지가 한 대 남음
    public void Pan_(int n) { if (son) { son.Put(Jari, 56, true); son.Body("밥"); son.act?.Snap(son.Anja(0)); son.Look(Tv); son.Pin(900); } if (g is PanKong q) { q.god = true; q.hp0 = n == 4 ? 1 : 3; q.To(n >= 3 ? 3 : Mathf.Max(1, n), n >= 3); hand = () => q.Jal(); } else hand = () => g.Robot(); }
    public void Meomchum_(bool on) { paused = on; if (!on && broken) Nat(); } public void Kkaeji() => Kkae(); public Vector3 Top => Wit;
    public IEnumerator Gidaryeo(string what) { var q = g as PanKong; for (float x = 0; q != null && x < 26; x += dt) { yield return null; if (what == "두더지" ? q.Bossed : what == "한대" ? q.Bossed && q.Left <= 1 : q.Dizzy && q.Left <= 1) break; } }
    public void Kkeuda() { if (dol != null) StopCoroutine(dol); dol = null; live = false; Off_(); Lamp(); if (buzz) buzz.Stop(); Rest(); Cord_(); if (son && son.act) { son.act.reachW = son.act.reachW2 = 0; son.Body(""); } paused = broken = false; }
}
