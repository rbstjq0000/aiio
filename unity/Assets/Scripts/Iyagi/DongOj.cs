#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네 오징어. 사람끼리 하는 떼 놀이(틀은 DongTte.cs). 금이랑 자리는 Ttwi/OjRule.cs의 셈을 그대로 씀
// 공격(pyeon 0)은 머리 동그라미에서 나와 한 발로 뜀. 허리를 옆으로 건너면 암행어사(두 발). 아래 문으로 들어가서 머리까지 올라가면 만세
// 수비(pyeon 1)는 오징어 안에서 두 발. 밀고 당겨서 금을 넘기면 죽음. 살짝 넘치면 휘청하고, 반대쪽 글쇠로 버티면 삶
// 몸은 저마다 제 컴퓨터가 움직임. 밀기, 당기기는 편지 56으로 맞은 사람한테 바로 가고, 얼마나 밀릴지는 맞은 쪽이 정함(버티고 있으면 덜 밀림)
// 부탁: 15 나 죽음, 16 만세, 17 암행어사
public partial class Iyagi
{
    enum Oi { Geot, Mil, Dang, Mille, Hwi, Jjak }      // 걷기, 미는 중, 당기는 중, 밀려남, 휘청, 비키기
    readonly OjRule.P ojK = new OjRule.P(); Oi oi; float ojT, ojRec, ojCool, ojDari = 1, ojHop, ojSon, ojBeo, ojDead; Vector2 ojP, ojV, ojDir, ojS, ojE; bool ojOne, ojJuk, ojOn, ojDang, ojDa; int ojHeori; NolMom ojM; Transform ojGeum; float ojYaw; int ojNu = -1;
    static readonly Vector3 OjX = Vector3.back, OjY = Vector3.right; Vector3 OjW(Vector2 p) => new Vector3(UnGeot.Ja.x, Here_, UnGeot.Ja.z) + OjX * p.x + OjY * (p.y - 5f); static Vector2 OjL(Vector3 w) { w -= UnGeot.Ja; return new Vector2(Vector3.Dot(w, OjX), Vector3.Dot(w, OjY) + 5f); }

    static void OjGeolgi() { Jeonseon.Deutgi[56] = (from, r) => { int k = r.ReadByte(); var d = new Vector2(r.ReadSingle(), r.ReadSingle()); if (one && one.han is { n: TteN.Oj, dan: 2 }) one.OjMajeum(from, k, d); }; }
    void OjSeum(Han h, Gi na)
    {
        int i = h.g.FindAll(q => q.pyeon == na.pyeon).IndexOf(na); bool atk = na.pyeon == 0; ojK.atk = atk; ojK.inn = ojK.up = false; ojK.p = atk ? OjRule.H + new[] { new Vector2(-.9f, .1f), new Vector2(.9f, .1f), new Vector2(0, .8f), new Vector2(0, -.7f) }[i % 4] : new[] { new Vector2(0, OjRule.Mid), new Vector2(.3f, 1.7f), new Vector2(-.3f, 7.4f), new Vector2(1.1f, 3.2f) }[i % 4]; ojP = ojK.p; ojV = Vector2.zero; oi = Oi.Geot; ojRec = ojCool = 0; ojDari = 1; ojHeori = 0; ojOne = ojJuk = false; ojOn = true; ojYaw = atk ? -90 : 90; me.Put(OjW(ojP), ojYaw); if (!ojGeum) ojGeum = OjGeum();
    }
    void OjChiwo() { if (ojM && ojM.on) ojM.Off(); ojM = null; if (ojOn && me && boy) { boy.walk.busy = false; me.folk.speed = 0; if (me.cc) me.cc.enabled = true; } ojOn = ojOne = false; if (ojGeum) Destroy(ojGeum.gameObject); ojGeum = null; }

    void OjButak(Han h, Gi g, int op)
    {
        if (op == 15 && g.sang == 0) TteBakkum(h, () => { g.sang = 2; var b = ojJuin.TryGetValue(g.id, out int j) ? h.Of(j) : null; if (b != null && b.pyeon != g.pyeon) b.jeom = Mathf.Min(99, b.jeom + 1); if (!h.g.Exists(q => q.pyeon == 0 && q.sang == 0)) OjPan_(h, 1); else if (!h.g.Exists(q => q.pyeon == 1 && q.sang == 0)) OjPan_(h, 0); });
        else if (op == 16 && g.pyeon == 0 && g.sang == 0) TteBakkum(h, () => { g.jeom += 10; OjPan_(h, 0); }); else if (op == 17 && g.pyeon == 0) TteBakkum(h, () => g.sang = g.sang == 0 ? 0 : g.sang);
    }
    // 한 번 끝. 두 번 먼저 이긴 편이 승리. 아니면 공격이랑 수비를 바꿔서 또
    static void OjPan_(Han h, int pyeon) { int tim = pyeon ^ (h.mu & 1); h.jeom[tim]++; if (h.jeom[tim] >= 2) { int m = h.mu & 1; TtePan(h, q => (q.pyeon ^ m) == tim); return; } h.mu++; foreach (var q in h.g) { q.pyeon ^= 1; q.sang = 0; } h.dan = 1; h.t = 4.6f; }
    static readonly Dictionary<int, int> ojJuin = new Dictionary<int, int>();
    void OjDallajim(Han a, Han b) { if (a == null) return; if (a.dan == 2 && b.dan == 1) { Sfx.Play(boy.ear, Undong.Whistle, .5f); for (int i = 0; i < 2; i++) if (a.jeom[i] != b.jeom[i]) ttePan?.Jeom(i); if (b.Na != null) StartCoroutine(OjDasi(b)); return; } if (b.dan < 2) return; foreach (var q in b.g) { var p = a.Of(q.id); var x = NamBa(q.id); if (p == null || !x || p.sang == q.sang || q.sang != 2) continue; Sfx.Play(boy.ear, "slap", .5f, .8f); if (x == me && !ojJuk) OjJuk(); } }

    IEnumerator OjDasi(Han h) { dnGo = true; if (ojM && ojM.on) ojM.Off(); me.folk.speed = 0; yield return new WaitForSeconds(1.1f); dnGo = false; if (han == null || han.dan != 1) yield break; yield return TteJunbi(han); }

    // ── 맞음 ── k는 0 밀기, 1 당기기. d는 밀리는 쪽
    void OjMajeum(int from, int k, Vector2 d)
    {
        if (ojJuk || !ojOn || oi == Oi.Jjak && ojT < .24f) return; var v = OjNuleum(); d.Normalize(); bool beo = Vector2.Dot(v, -d) > .35f; float s = OjRule.Slide * (ojOne ? 1.22f : 1) * (beo ? .62f : 1) * (k == 1 ? .95f : 1); ojNu = from; oi = Oi.Mille; ojT = 0; ojDir = d; ojS = ojP; ojDead = -1; ojBeo = 0; float far = s + .001f, r = far; for (float t = .05f; t < far; t += .05f) if (!OjRule.Ok(ojK, ojP + d * t)) { r = t; break; } float neom = s - r; if (r >= far - .002f) ojE = ojP + d * s; else if (neom <= OjRule.Save) { ojE = ojP + d * Mathf.Max(0, r - .04f); ojDead = 0; } else { ojE = ojP + d * (r + Mathf.Min(.5f, neom)); ojDead = 1; }
        Sfx.Play(boy.ear, k == 0 ? "slap" : "sabak", .5f, .95f); if (me.jit) me.jit.Bump(OjD(d), .8f); me.Face(3);
    }
    Vector3 OjD(Vector2 d) => OjX * d.x + OjY * d.y;
    Vector2 OjNuleum() { var m = Vector2.zero; var k = Pad.Kb; if (k != null) { if (k.wKey.isPressed) m.y += 1; if (k.sKey.isPressed) m.y -= 1; if (k.dKey.isPressed) m.x += 1; if (k.aKey.isPressed) m.x -= 1; } if (Pad.Gm != null) m += Pad.Gm.leftStick.ReadValue(); m = Vector2.ClampMagnitude(m, 1); var f = Ground(boy.cam.transform.forward).normalized; var w = f * m.y + Vector3.Cross(Vector3.up, f) * m.x; return new Vector2(Vector3.Dot(w, OjX), Vector3.Dot(w, OjY)); }
    void OjJuk() { ojJuk = true; ojOne = false; oi = Oi.Geot; NamEol(5, 2); DnMalhae(me, Malssi.Get("나", "오징어죽음", "Dongne"), 3); }

    // ── 매 장, 내 몸 ──
    bool OjSon(Han h, Gi na, float dt)
    {
        boy.walk.busy = true; if (ojJuk || na.sang == 2) { if (!ojJuk) OjJuk(); OjJukGeot(dt); DnKeys(); return true; }
        var v = OjNuleum(); ojRec = Mathf.Max(0, ojRec - dt); ojCool = Mathf.Max(0, ojCool - dt); ojT += dt; bool pyeonhan = OjRule.InH(ojP) || OjRule.InD(ojP); ojOne = ojK.atk && !ojK.up && !pyeonhan;
        switch (oi)
        {
            case Oi.Geot:
                float sp = ojOne ? 2.05f : ojK.atk ? 3.0f : 3.15f; if (ojRec > 0) sp *= .25f; ojV = Vector2.MoveTowards(ojV, v * sp, dt * (ojOne ? 9 : 16)); OjMove(ojV * dt); if (ojV.magnitude > .3f) ojYaw = Mathf.MoveTowardsAngle(ojYaw, Yaw_(OjD(ojV)), 640 * dt);
                bool l = Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame || Pad.Gm != null && Pad.Gm.rightTrigger.wasPressedThisFrame, r = Pad.Undo || Pad.Gm != null && Pad.Gm.leftTrigger.wasPressedThisFrame; if (ojBm > 0) { l = ojBm == 1; r = ojBm == 2; ojBm = 0; }
                if ((l || r) && ojRec <= 0) { oi = l ? Oi.Mil : Oi.Dang; ojT = 0; ojDa = false; var b = OjNoryeo(l ? 1.9f : 1.75f, 75); if (b) { ojDir = (OjL(b.transform.position) - ojP).normalized; ojYaw = Yaw_(OjD(ojDir)); } else ojDir = OjF(); Sfx.Play(boy.ear, "whoosh", .25f, l ? 1.25f : 1); }
                else if (Pad.Tap && ojCool <= 0 && v.magnitude > .3f) { oi = Oi.Jjak; ojT = 0; ojCool = 1.3f; ojDir = v.normalized; Sfx.Play(boy.ear, "sabak", .4f, 1.3f); }
                break;
            case Oi.Mil: case Oi.Dang:
                float T = oi == Oi.Mil ? .12f : .22f; if (ojT < T) OjMove(ojDir * (oi == Oi.Mil ? 2.6f : 1.4f) * dt); else if (!ojDa) { ojDa = true; var b = OjNoryeo(1.3f, 70); if (b) { var d = (OjL(b.transform.position) - ojP).normalized; if (oi == Oi.Dang) d = -d; int id = NamId(b); Jeonseon.Bonae(56, w => { w.Write((byte)(oi == Oi.Mil ? 0 : 1)); w.Write(d.x); w.Write(d.y); }, id); Jeonseon.Bonae(54, w => { w.Write(h.jangso); w.Write((byte)18); w.Write((byte)id); }, h.jang); if (h.Jang) ojJuin[id] = NaB; Sfx.Play(b.ear, "slap", .45f, 1.05f); ojRec = .28f; } else ojRec = .48f; } if (ojT > T + .14f) { oi = Oi.Geot; ojV = Vector2.zero; }
                break;
            case Oi.Mille:
                float u = Mathf.Clamp01(ojT / OjRule.SlideT); ojP = Vector2.Lerp(ojS, ojE, 1 - (1 - u) * (1 - u)); ojYaw = Mathf.MoveTowardsAngle(ojYaw, Yaw_(OjD(-ojDir)), 260 * dt); if (u >= 1) { ojV = Vector2.zero; if (ojDead > 0) { OjNaJuk(); break; } if (ojDead == 0) { oi = Oi.Hwi; ojT = 0; ojBeo = 0; Sfx.Play(boy.ear, "creak", .2f, 1.4f); } else { oi = Oi.Geot; ojRec = .12f; } me.Face(0); }
                break;
            case Oi.Hwi:
                if (Vector2.Dot(v, -ojDir) > .4f) ojBeo += dt; if (ojBeo > .26f) { oi = Oi.Geot; ojP -= ojDir * .12f; me.Face(0); } else if (ojT > OjRule.Teet) OjNaJuk();
                break;
            case Oi.Jjak: OjMove(ojDir * (OjRule.DodgeL / OjRule.DodgeT) * .8f * dt * (ojOne ? .75f : 1)); if (ojT > OjRule.DodgeT) { oi = Oi.Geot; ojV = ojDir * 1.5f; } break;
        }
        if (ojJuk) return true;
        // 허리 건너기, 문으로 들어가기, 만세
        if (ojK.atk)
        {
            if (!ojK.inn && OjRule.InW(ojP)) { if (ojHeori == 0) ojHeori = ojP.x < 0 ? -1 : 1; } else if (ojHeori != 0) { if (Mathf.Abs(ojP.x) >= OjRule.S && Mathf.Sign(ojP.x) != ojHeori && !ojK.up) { ojK.up = true; ojDari = 1; DnMalhae(me, "암행어사!", 3); Sfx.Play(boy.ear, "ting", .5f); } ojHeori = 0; }
            if (ojK.inn && OjRule.InD(ojP) && ojP.y < -.3f) ojK.inn = false; else if (!ojK.inn && OjRule.Mouth(ojP) && ojP.y > .05f) ojK.inn = true; if (ojK.inn && (ojP - OjRule.H).magnitude < OjRule.HR + .12f) { DnMalhae(me, "만세!", 3); TteButak_(16); ojK.inn = false; }
            if (ojOne) { ojDari -= dt / (OjRule.LegT + 6); if (ojDari <= 0) OjNaJuk(); } else if (pyeonhan) ojDari = Mathf.Min(1, ojDari + dt * .5f); ttePan?.Sum_(ojDari, ojDari < .25f);
        }
        if (Pad.Kb != null) DnKeys(Ks, "밀기", "오른쪽 단추", "당기기", "Space", "비키기"); OjGeurim(dt); return true;
    }
    int ojBm; void OjNaJuk() { OjJuk(); TteButak_(15); }
    Vector2 OjF() { var f = Quaternion.Euler(0, ojYaw, 0) * Vector3.forward; return new Vector2(Vector3.Dot(f, OjX), Vector3.Dot(f, OjY)); }
    Baeu OjNoryeo(float r, float gak) { Baeu o = null; foreach (var (g, b) in TteDa_()) { if (b == me || g.sang != 0 || g.pyeon == han.Na.pyeon) continue; var d = OjL(b.transform.position) - ojP; if (d.magnitude > r || Vector2.Angle(d, OjF()) > gak && d.magnitude > .5f) continue; r = d.magnitude; o = b; } return o; }
    // 걸어서는 금을 안 넘음. 비스듬하면 금을 따라 미끄러짐. 암행어사가 아니면 문으로 못 들어감
    bool OjDoe(Vector2 p) { if (!OjRule.Ok(ojK, p)) return false; if (ojK.atk && !ojK.up && OjRule.Mouth(p) && p.y > .05f) return false; return true; }
    void OjMove(Vector2 d) { if (d.sqrMagnitude < 1e-9f) return; foreach (float a in new[] { 0f, 20, -20, 40, -40, 60, -60, 78, -78 }) { float q = a * Mathf.Deg2Rad, c = Mathf.Cos(q), s = Mathf.Sin(q); var e = new Vector2(d.x * c - d.y * s, d.x * s + d.y * c) * c; var n = e.normalized * .07f; if (OjDoe(ojP + e + n) && OjDoe(ojP + e)) { ojP += e; break; } } foreach (var (g, b) in TteDa_()) { if (b == me || g.sang != 0) continue; var k = ojP - OjL(b.transform.position); float m = k.magnitude; if (m < .42f && m > .01f) { var e = k / m * (.42f - m) * .6f; if (OjDoe(ojP + e)) ojP += e; } } }
    void OjJukGeot(float dt) { if (ojM && ojM.on) ojM.Off(); var v = OjNuleum(); ojV = Vector2.MoveTowards(ojV, v * 2.4f, dt * 12); var p = ojP + ojV * dt; float ox = OjRule.WX - .6f; if (Mathf.Abs(ojP.x) < ox) { p = Vector2.MoveTowards(ojP, new Vector2(Mathf.Sign(ojP.x == 0 ? 1 : ojP.x) * (ox + .2f), ojP.y), dt * 3.2f); ojV = (p - ojP) / Mathf.Max(dt, .001f); } else p.x = Mathf.Sign(ojP.x) * Mathf.Clamp(Mathf.Abs(p.x), ox + .01f, ox + 2); p.y = Mathf.Clamp(p.y, OjRule.WY0 - 1, OjRule.WY1); ojP = p; if (ojV.magnitude > .3f) ojYaw = Mathf.MoveTowardsAngle(ojYaw, Yaw_(OjD(ojV)), 600 * dt); OjNoa(); me.folk.speed = ojV.magnitude; }
    void OjNoa() { var w = OjW(ojP); w.y = me.transform.position.y; if (me.cc && me.cc.enabled) me.cc.enabled = false; me.transform.SetPositionAndRotation(w, Quaternion.Euler(0, ojYaw, 0)); }

    // ── 몸짓 ── 두 발로 걸을 땐 평소 걸음, 나머지는 여기서 잡은 자세
    void OjGeurim(float dt)
    {
        OjNoa(); bool pose = ojOne || oi is Oi.Mille or Oi.Hwi or Oi.Jjak or Oi.Mil or Oi.Dang; me.folk.speed = pose ? 0 : ojV.magnitude; if (pose && (!ojM || !ojM.on)) { ojM = NolMom.On(me.folk); ojM.Jja(OjMom, null, .10f); } else if (!pose && ojM && ojM.on) ojM.Off();
        if (ojOne && oi == Oi.Geot && ojV.magnitude > .4f || ojHop > 0) { ojHop += dt / .34f; if (ojHop >= 1) { ojHop = ojOne && ojV.magnitude > .4f ? ojHop - 1 : 0; Sfx.Play(boy.ear, "step", .35f, Random.Range(.85f, 1.05f)); } }
    }
    float ojMw, ojRw, ojHw, ojDw, ojJw; void OjMom(Ttwigi.TamNol q, float dt)
    {
        float Ga(float k, bool on, float t) => Mathf.MoveTowards(k, on ? 1 : 0, dt / t); ojMw = Ga(ojMw, oi == Oi.Mil, .07f); ojDw = Ga(ojDw, oi == Oi.Dang, .10f); ojRw = Ga(ojRw, oi == Oi.Mille, .07f); ojHw = Ga(ojHw, oi == Oi.Hwi, .08f); ojJw = Ga(ojJw, oi == Oi.Jjak, .07f); float t = q.Sec, air = Mathf.Sin(Mathf.Clamp01(ojHop / .72f) * Mathf.PI), nul_ = ojHop > .72f ? Mathf.Sin((ojHop - .72f) / .28f * Mathf.PI) : ojHop == 0 ? .25f + .12f * Mathf.Sin(t * 5) : 0, run = Mathf.Clamp01(ojV.magnitude / 2.3f); var d = q.Me.InverseTransformDirection(OjD(ojDir)); d.y = 0; d = d.normalized; float w = Mathf.Sin(t * 19);
        var lean = new Vector2(d.z, -d.x) * (18 * ojRw + (12 + 6 * Mathf.Sin(t * 12)) * ojHw + 16 * ojJw);
        if (ojOne)
        {
            q.Eong(.012f, -.035f - .085f * nul_ + .17f * air, .03f * run + .04f * ojMw - .05f * ojDw); q.Deung(8 + 8 * run + 7 * nul_ + 14 * ojMw - 14 * ojDw + lean.x, 0, -3 + 3 * Mathf.Sin(t * 5.2f) * (1 - run) + lean.y); q.Gogae(-6 - 4 * air); q.Bal(0, .05f, .035f + .15f * air, .02f - .07f * run + .14f * run * air, 24 * air); q.Bal(1, .05f, .40f + .10f * air, -.30f, 70, 4, .4f);
            for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1, f = air * .5f - nul_ * .3f + .10f * Mathf.Sin(t * 5.2f) * s; q.Pal(i, new Vector3(.82f * s, -.34f + f, .08f), new Vector3(.52f * s, .30f + f * .8f, .42f)); }
        }
        else { q.Eong(d.x * .08f * (ojRw + ojJw), -.05f - .07f * Mathf.Max(ojMw, ojDw, ojRw, ojJw), d.z * .08f * (ojRw + ojJw) + .07f * ojMw - .07f * ojDw); q.Deung(6 + 18 * ojMw - 17 * ojDw + lean.x, 0, lean.y); q.Gogae(-4 - 8 * ojMw); q.Bal(0, .10f, .035f, .16f * ojMw + .20f * ojDw - d.z * .22f * ojRw, 0); q.Bal(1, .10f, .035f, -.24f * ojMw - .12f * ojDw + d.z * .24f * ojRw, 0); q.Pal2(.30f, -.9f, .1f, .1f, -.75f, .5f); }
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? 1 : -1; if (ojMw > 0) q.Pal(i, new Vector3(.20f * s, -.12f, 1), new Vector3(-.05f * s, .10f, 1), ojMw); if (ojDw > 0) { float u = Mathf.Clamp01((ojT - .08f) / .16f); q.Pal(i, Vector3.Lerp(new Vector3(.18f * s, -.15f, 1), new Vector3(.42f * s, -.55f, -.5f), u), Vector3.Lerp(new Vector3(-.05f * s, .05f, 1), new Vector3(-.1f * s, .12f, 1), u), ojDw); }
            if (ojRw > 0) q.Pal(i, new Vector3(.62f * s, .10f, 0) - d * .75f, new Vector3(.30f * s, .4f, 0) - d * .8f, ojRw); if (ojHw > 0) { float a = t * 17 + i * 2.4f; var v = new Vector3(.75f * s, .85f * Mathf.Sin(a), .7f * Mathf.Cos(a)); q.Pal(i, v, v + new Vector3(.2f * s, .25f, .1f), ojHw); }
        }
    }
    Transform OjGeum()
    {
        var root = new GameObject("오징어 금").transform; var mat = Cm(new Color32(104, 74, 48, 255), .25f); /* 주전자 물로 그은 금. 운동장 흰 줄이랑 안 헷갈리게 */ var rnd = new System.Random(4); void Jul(params Vector2[] c)
        {
            var g = new GameObject("금"); g.transform.SetParent(root); g.transform.rotation = Quaternion.Euler(90, 0, 0); var r = g.AddComponent<LineRenderer>(); r.sharedMaterial = mat; r.useWorldSpace = true; r.alignment = LineAlignment.TransformZ; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.numCornerVertices = 2; r.numCapVertices = 3; var l = new List<Vector3>(); float sd = (float)rnd.NextDouble() * 90; for (int i = 1; i < c.Length; i++) { int n = Mathf.Max(1, Mathf.CeilToInt((c[i] - c[i - 1]).magnitude / .2f)); for (int k = i == 1 ? 0 : 1; k <= n; k++) { var p = Vector2.Lerp(c[i - 1], c[i], k / (float)n); float s = l.Count * .37f + sd; var w = OjW(p + new Vector2(Mathf.PerlinNoise(s, 1) - .5f, Mathf.PerlinNoise(s, 7) - .5f) * .05f); float y = Gil.Floor(w, Here_); w.y = (y > -50 ? y : Here_) + .016f; l.Add(w); } }
            r.positionCount = l.Count; r.SetPositions(l.ToArray()); var wc = new AnimationCurve(); for (int i = 0; i <= 12; i++) wc.AddKey(i / 12f, .75f + (float)rnd.NextDouble() * .5f); r.widthCurve = wc; r.widthMultiplier = .12f;
        }
        Vector2[] Dong(Vector2 o, float r) { var a = new Vector2[49]; for (int i = 0; i < 49; i++) { float q = i / 48f * 6.2832f + 1.2f; a[i] = o + new Vector2(Mathf.Cos(q), Mathf.Sin(q)) * r; } return a; }
        float S = OjRule.S, Y1 = OjRule.Y1, Y2 = OjRule.Y2, B = OjRule.Base; Jul(new Vector2(-OjRule.Gate, 0), new Vector2(-S, 0), new Vector2(-S, Y1), new Vector2(S, Y1), new Vector2(S, 0), new Vector2(OjRule.Gate, 0)); Jul(new Vector2(-B, Y2), new Vector2(0, OjRule.Apex), new Vector2(B, Y2), new Vector2(-B, Y2)); Jul(Dong(OjRule.H, OjRule.HR)); Jul(Dong(OjRule.D, OjRule.DR)); return root;
    }
    void OjT(Han h) { foreach (var (g, b) in TteDa_()) if (b != me && g.sang == 0) boy.talk.Pyo(b.transform.position + Vector3.up * 1.72f, g.pyeon == 0 ? "공격" : "수비"); }

#if MAKCHA_TEST
    float ojBs, ojBx = 1; void OjBot(Han h, Gi na)
    {
        Vector2 to = ojP; Baeu o = null; float r = 99; foreach (var (g, b) in TteDa_()) if (b != me && g.pyeon != na.pyeon && g.sang == 0) { float d = (OjL(b.transform.position) - ojP).magnitude; if (d < r) { r = d; o = b; } } if (ojJuk) { IyTest.Keys(); return; }
        if (na.pyeon == 0) { if (ojK.inn) to = OjRule.H; else if (ojK.up) to = OjRule.InD(ojP) || Mathf.Abs(ojP.x) < .5f && ojP.y < 0 ? new Vector2(0, 1) : ojP.y > -.6f && Mathf.Abs(ojP.x) < 2.6f ? new Vector2(ojBx * 3, -1) : new Vector2(0, -1); else if (OjRule.InW(ojP)) to = new Vector2(-ojBx * 4, OjRule.Mid); else if (ojP.y > 6.4f) to = Mathf.Abs(ojP.x) < 4.2f ? new Vector2(ojBx * 5.5f, ojP.y - .5f) : new Vector2(ojBx * 4.4f, OjRule.Mid); else to = new Vector2(ojBx * 1.5f, OjRule.Mid); if (ojHeori != 0) ojBx = ojHeori; } else if (o) { var q = OjL(o.transform.position); to = new Vector2(Mathf.Clamp(q.x, -1.4f, 1.4f), q.y > 8 ? 5 : Mathf.Clamp(q.y, .8f, 6.5f)); }
        if (ojK.up && ojHeori == 0 && !ojK.inn) ojBx = ojP.x < 0 ? -1 : 1; if (oi == Oi.Hwi) to = Random.value < .8f ? ojP - ojDir : ojP; if (o && r < 1.25f && Random.value < .08f) ojBm = na.pyeon == 1 && OjL(o.transform.position) is var oq && !OjRule.InS(oq) && !OjRule.InT(oq) ? 2 : 1; var v = OjD(to - ojP); if (v.magnitude < .15f) { IyTest.Keys(); return; } boy.cam.yaw = Mathf.MoveTowardsAngle(boy.cam.yaw, Yaw_(v), 700 * Time.deltaTime); IyTest.Keys(UnityEngine.InputSystem.Key.W);
    }
#endif
}
#endif
