#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네에서 공차기. 공에 다가가면 저절로 발에 붙고 그대로 몰고 다님. 뛰면서 확 꺾으면 공이 빠져나감
//   톡 패스(보는 쪽 사람한테), 누른 채 휙 슛(휘게 그으면 공도 휨), 오른쪽 단추 띄우기, 공이 없을 땐 발 뻗어 뺏기, 뜬 공에 Space 헤딩
//   기술은 글쇠 셋 누르고 휙: S S W 독수리, A A D(D D A) 바나나, A D A 지렁이, W W W 대포. 차기 전에 뜸을 들여서 그사이에 뺏길 수 있음
// 편지: 50 골, 51 기술 슛(꼬리랑 외침), 52 발 걸림
public partial class Iyagi
{
    Gong1 mol; float molT, molP, molD, chSik, chJung, chMuT; Vector3 molF; bool chNul; float chNulT; readonly Hwik chHw = new Hwik(); readonly List<(float t, Vector2 d)> chGil = new List<(float, Vector2)>(); readonly List<(float t, char k)> chKey = new List<(float, char)>(); string chHint = ""; int chGi; float chGiT;
    class Gisul { public string n, oe, k, k2; public Color s; public int i; }
    static readonly Gisul[] Gisul_ = { null,
        new Gisul { i = 1, n = "독수리 슛", oe = "독수리~ 슛!", k = "SSW", s = new Color(1f, .74f, .22f) }, new Gisul { i = 2, n = "바나나 슛", oe = "바나나~ 슛!", k = "AAD", k2 = "DDA", s = new Color(1f, .93f, .30f) },
        new Gisul { i = 3, n = "지렁이 슛", oe = "지렁이~ 슛!", k = "ADA", k2 = "DAD", s = new Color(1f, .56f, .62f) }, new Gisul { i = 4, n = "대포 슛", oe = "대포~ 슛!", k = "WWW", s = new Color(1f, .42f, .20f) } };
    float chCamT, chNeol; int chJjok = 1;      // 바나나가 휘는 쪽

    bool ChMu(Gong1 o) => o != null && o.g != null && o.g.b && !o.deun && Du(o);
    Gong1 ChGakka(float r, float h = .55f) { Gong1 o = null; var p = me.transform.position; foreach (var q in gongDa) { if (!ChMu(q) || ChHaneun && !TteHaneun && q == ChHanGong()) continue; var d = q.g.P - p; if (d.y > h || d.y < -.3f) continue; d.y = 0; if (d.magnitude < r) { r = d.magnitude; o = q; } } return o; }
    Baeu ChJuin(Gong1 o) { var b = NamB(o.m.jansu); return b && Ground(b.transform.position - o.g.P).magnitude < .75f ? b : null; }

    // 공을 몰 땐 앞이랑 옆을 더 보여 줌. 벽 앞이라 카메라가 바짝 붙었으면 내가 화면 밖으로 밀려나니 그만큼 도로 가운데로
    void ChKam(FollowCam c, float e, float dt)
    {
        if (gyCam) return;      // 물총을 겨눈 동안은 그쪽이 카메라를 봄
        var h = me.transform.position + Vector3.up * 1.2f; var o = Quaternion.Euler(0, c.yaw, 0) * new Vector3(.50f, 0, .55f); float L = o.magnitude, to = 1, far = Mathf.Min(3.2f, c.dist); if (e > 0) { to = Mathf.Clamp01((c.Jari(h, o / L, L + .1f) - .1f) / L); var back = Quaternion.Euler(c.pitch, c.yaw, 0) * Vector3.back; h.y += .07f; while (to > .05f && c.Jari(h + o * to, back, far) < far - .05f) to -= .2f; to = Mathf.Max(0, to); }
        chNeol = Mathf.MoveTowards(chNeol, to, dt * (to < chNeol ? 5 : 1.2f)); e *= Mathf.SmoothStep(0, 1, chNeol); c.aim = new Vector3(0, 1.05f + .22f * e, 0) + o * e;
    }
    // 매 장. 공을 몰거나 뺏는 중이면 true라서 줍기랑 던지기 글씨가 안 뜸
    bool ChukGori(float dt)
    {
        ChKeys(); { var c = boy.cam; chCamT = Mathf.MoveTowards(chCamT, mol != null ? 1 : 0, dt * (mol != null ? 1.6f : .8f)); float e = Mathf.SmoothStep(0, 1, chCamT); ChKam(c, e, dt); if (chCamT > 0) c.pitch = Mathf.Max(c.pitch, Mathf.Lerp(c.pitch, 21, e * .08f)); } chSik -= dt; chMuT -= dt; var p = me.transform.position; var v = boy.walk.vel;
        if (sonGong != null || !Bin) { ChNoa(); return false; }
        if (mol == null)
        {
            var o = ChGakka(.62f); if (o != null && chSik <= 0 && (!MulBo_ || o.m.jansu == Jeonseon.Na || ChJuin(o) == null))
            {
                var d = Ground(o.g.P - p); float vv = o.g.V.magnitude; bool ga = Vector3.Dot(v, d) > .12f * d.magnitude || vv > .6f && Vector3.Dot(o.g.V, d) < 0; if (ga && vv < 9.5f) ChBut(o, vv);
            }
        }
        if (mol != null) { if (!ChMu(mol) || MulBo_ && mol.m.jansu != Jeonseon.Na) { bool ppae = ChMu(mol); ChNoa(); chSik = .5f; if (ppae && me.jit) me.jit.Bump(-me.transform.forward, .35f); } else ChMolgi(dt, v); }
        return ChSon(dt);
    }
    void ChBut(Gong1 o, float vv) { mol = o; molT = 0; molP = 0; molF = v_(o.g.P - me.transform.position); o.g.hwi = o.g.ddeu = 0; o.nal = false; ChKkori(o, 0); if (vv > 2.2f) { Sfx.Play(o.ear, "tok", .25f + .03f * vv, .9f); if (vv > 6.5f && me.jit) me.jit.Bump(Ground(o.g.V).normalized, .25f); } MulNota(o); }
    Vector3 v_(Vector3 d) { d = Ground(d); return d.sqrMagnitude > .0001f ? d.normalized : me.transform.forward; }
    void ChNoa() { if (mol == null) return; mol = null; if (chHint != "") { chHint = ""; boy.talk.Hint(); } }

    // 몰기. 발이 닿을 때마다 앞으로 톡 밀렸다가 따라잡힘. 뛰면 멀리 밀려서 꺾을 때 놓치기 쉬움
    void ChMolgi(float dt, Vector3 v)
    {
        molT += dt; var p = me.transform.position; float s = v.magnitude; bool ttwi = s > 1.9f; if (s > .25f) molF = Vector3.RotateTowards(molF, v.normalized, (ttwi ? 7 : 12) * dt, 1); else molF = Vector3.RotateTowards(molF, me.transform.forward, 5 * dt, 1);
        float was = molP; molP += dt * (s < .25f ? 0 : ttwi ? 2.5f : 2.1f); if (s > .25f && Mathf.Floor(molP) > Mathf.Floor(was)) { Sfx.Play(mol.ear, "tok", ttwi ? .16f : .08f, 1.05f + .1f * Random.value); if (me.folk) chMuT = .16f; }
        float u = molP - Mathf.Floor(molP); float keo = s < .25f ? 0 : (ttwi ? .34f : .13f) * 4 * u * (1 - u); float R = Ban(mol); var to = p + molF * (.17f + R + keo) + Vector3.Cross(Vector3.up, molF) * .05f; var d = Ground(to - mol.g.P); float far = Ground(mol.g.P - p).magnitude; if (far > 1.05f || mol.g.P.y > p.y + .7f) { ChNoa(); chSik = .12f; return; }
        var gv = mol.g.V; var want = v + d * (ttwi ? 9 : 13); var ga = Vector3.ClampMagnitude(Ground(want - gv), (ttwi ? 17 : 26) * dt); gv += ga; mol.g.V = gv; if (mol.g.ttang) mol.g.b.angularVelocity = Vector3.Cross(Vector3.up, Ground(gv)) / R;
        if (me.folk) me.folk.fold[0] = chMuT > 0 ? .14f * Mathf.Sin((1 - chMuT / .16f) * 3.14f) : 0;
    }

    // ── 글쇠 셋 ──
    void ChKeys()
    {
        var k = Pad.Kb; if (k != null) { void N(UnityEngine.InputSystem.Controls.KeyControl a, UnityEngine.InputSystem.Controls.KeyControl b, char c) { if (a.wasPressedThisFrame || b.wasPressedThisFrame) ChKey(c); } N(k.wKey, k.upArrowKey, 'W'); N(k.sKey, k.downArrowKey, 'S'); N(k.aKey, k.leftArrowKey, 'A'); N(k.dKey, k.rightArrowKey, 'D'); } if (chGi > 0 && (chGiT -= Time.deltaTime) <= 0) chGi = 0;
    }
    void ChKey(char c)
    {
        chKey.Add((Time.time, c)); if (chKey.Count > 3) chKey.RemoveAt(0); if (chKey.Count < 3 || chKey[2].t - chKey[0].t > .85f) return; var s = "" + chKey[0].k + chKey[1].k + chKey[2].k; for (int i = 1; i < Gisul_.Length; i++) if (Gisul_[i].k == s || Gisul_[i].k2 == s) { chGi = i; chGiT = 1.3f; chJjok = s[2] == 'D' ? 1 : -1; if (mol != null) Sfx.Play(boy.ear, "tick", .3f, 1.3f); }
    }

    bool ChSon(float dt)
    {
        var ms = Pad.Ms; var gm = Pad.Gm; bool nul = ms != null && ms.leftButton.isPressed || gm != null && gm.rightTrigger.isPressed, oreun = ms != null && ms.rightButton.wasPressedThisFrame || gm != null && gm.leftTrigger.wasPressedThisFrame, tti = Pad.Kb != null && Pad.Kb.spaceKey.wasPressedThisFrame || gm != null && gm.buttonNorth.wasPressedThisFrame;
#if MAKCHA_TEST
        if (chSi != null) { var q = chSi; chSi = null; if (q.w == 'H') tti = true; else if (q.w == 'L' || q.w == 'T') oreun = true; else if (mol != null) { ChSijak(mol, q.w == 'P' ? 0 : q.pw, q.w == 'P', q.side, q.hw); return true; } }
#endif
        // 뜬 공 헤딩
        if (mol == null && tti) { foreach (var q in gongDa) if (ChMu(q)) { var d = q.g.P - me.transform.position; float fy = d.y; d.y = 0; if (d.magnitude < 1.05f && fy > .75f && fy < 2.5f && (q.chan != me || q.chaT > .25f)) { StartCoroutine(ChHeading(q)); return true; } } }
        if (mol == null) { chNul = false; if (oreun && chSik <= 0 && ChGakka(2.1f) is var n && n != null && (v_(n.g.P - me.transform.position) is var nd && Vector3.Angle(nd, me.transform.forward) < 75)) { StartCoroutine(ChBal(n)); return true; } return false; }
        ChAnnae(); if (Pad.Use && !(ChHaneun && TteHaneun)) { var q = mol; ChNoa(); StartCoroutine(DnJup(me, q)); return true; }
        if (oreun) { ChSijak(mol, .42f, false, 0, 0, true); return true; }
        if (nul) { if (!chNul) { chNul = true; chNulT = 0; chHw.Clear(); chGil.Clear(); } chNulT += dt; var st_ = Pad.Stroke(); chGil.Add((Time.time, st_)); while (chGil.Count > 0 && Time.time - chGil[0].t > .22f) chGil.RemoveAt(0); if (chNulT > 0 && chHw.Step(st_, Vector2.up, dt)) { float pw = chHw.power, sd = chHw.side; chNulT = -9; ChSijak(mol, pw, false, sd, ChHwim()); } return true; }
        if (chNul) { chNul = false; if (chNulT > 0 && chNulT < .25f) ChSijak(mol, 0, true, 0, 0); } return true;
    }
    // 그은 길이 휜 만큼. 앞 반이랑 뒤 반 방향 차이
    float ChHwim() { Vector2 a = default, b = default; int n = chGil.Count; float al = 0, l = 0; foreach (var q in chGil) al += q.d.magnitude; foreach (var q in chGil) { l += q.d.magnitude; if (l < al * .5f) a += q.d; else b += q.d; } if (a.magnitude < .02f || b.magnitude < .02f) return 0; float g = Vector2.SignedAngle(b, a); return Mathf.Abs(g) < 14 ? 0 : Mathf.Clamp(g / 55, -1, 1); }
    void ChAnnae()
    {
        string h = chGi > 0 ? Gisul_[chGi].n : "몰기"; if (h == chHint) return; chHint = h; dnHint = ""; if (chGi > 0) boy.talk.Hint("누른 채 휙", h); else boy.talk.Hint("톡", "패스", "누른 채 휙", "슛", "오른쪽 단추", "띄우기");
    }

    // ── 차기 ──
    Baeu ChPaeJari(Vector3 f, float gak)
    {
        Baeu best = null; float s = 1e9f; var p = me.transform.position; foreach (var b in All) { if (!b || b == me || b.big || !b.isActiveAndEnabled) continue; if (TteHaneun && han.n == TteN.Chuk && han.Of(NamId(b))?.pyeon != han.Na.pyeon) continue; var d = Ground(b.transform.position - p); float a = Vector3.Angle(d, f); if (d.magnitude is < 1 or > 16 || a > gak) continue; float q = d.magnitude + a * .12f; if (q < s) { s = q; best = b; } } return best;
    }
    void ChSijak(Gong1 o, float pw, bool pae, float side, float hwim, bool ttui = false)
    {
        int gi = pae || ttui ? 0 : chGi; chGi = 0; var f = Quaternion.Euler(0, boy.cam.yaw + side * 32, 0) * Vector3.forward; Vector3 v; float hwi = 0;
        if (pae || ttui)
        {
            var b = ChPaeJari(Quaternion.Euler(0, boy.cam.yaw, 0) * Vector3.forward, 38); var to = b ? b.transform.position + b.transform.forward * .35f * Mathf.Min(1, b.folk ? b.folk.speed : 0) : me.transform.position + f * (ttui ? 6 : 4.5f); var d = Ground(to - o.g.P); float L = d.magnitude; if (pae) v = d.normalized * Mathf.Sqrt(2 * GongPan.Of(o.m.k).neurim * L + 5.5f); else { float T = Mathf.Clamp(.55f + L * .055f, .6f, 1.25f); v = new Vector3(d.x / T, 4.9f * T + .6f / T, d.z / T); }
            if (b && b.jit) b.Look(me);
        }
        else if (gi == 0)
        {
            // 골대가 대충 보이는 쪽이면 조금 골대 쪽으로
            var g = ChGolJjok(o.g.P, f); if (g.HasValue) { float a = Vector3.SignedAngle(f, Ground(g.Value - o.g.P), Vector3.up); f = Quaternion.Euler(0, Mathf.Clamp(a, -9, 9) * .6f, 0) * f; }
            float up = 4 + 20 * pw * pw, sp = Mathf.Lerp(5.5f, 15.5f, pw); if (hwim != 0) { hwi = hwim * (5 + 5 * pw); f = Quaternion.Euler(0, -hwim * 17, 0) * f; up += 3; } v = (f * Mathf.Cos(up * .01745f) + Vector3.up * Mathf.Sin(up * .01745f)) * sp;
        }
        else v = f;
        ChNoa(); chSik = .55f; chNul = false; if (gi > 0) StartCoroutine(ChGisulCha(o, f, gi)); else StartCoroutine(ChCha(o, v, hwi));
    }
    Vector3? ChGolJjok(Vector3 p, Vector3 f) { Vector3? r = null; float s = 32; foreach (var g in gol) { var d = Ground(g.c - p); float a = Vector3.Angle(d, f); if (d.magnitude < 20 && a < s && Vector3.Dot(d, g.n) < 0) { s = a; r = g.c + Vector3.up * .6f; } } return r; }
    IEnumerator ChCha(Gong1 o, Vector3 v, float hwi) { yield return DnChaneun(me, o, v, q => { q.g.hwi = hwi; q.g.ddeu = 0; if (v.magnitude > 9) ChKkori(q, hwi != 0 ? 6 : 5); q.nal = v.y > 1.4f; }); }

    // 기술 슛. 공을 밟고 뒤로 물러났다가 외치면서 참
    IEnumerator ChGisulCha(Gong1 o, Vector3 f, int gi)
    {
        var G = Gisul_[gi]; dnGo = true; boy.walk.busy = true; me.folk.speed = 0; o.g.V = Vector3.zero; if (MulBo_) { int id = o.m.id; Jeonseon.Bonae(51, w => { w.Write(id); w.Write((byte)gi); }); } DnMalhae(me, G.oe, 3); ChGimo(me, f, gi); me.act.Go(ChDwi, 5.5f); var p0 = me.transform.position; var q1 = Quaternion.LookRotation(f); bool na = true;
        float T = gi == 4 ? .52f : .44f; for (float t = 0; t < T; t += Time.deltaTime) { float u = t / T; me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, q1, 600 * Time.deltaTime); if (!ChMu(o) || MulBo_ && o.m.jansu != Jeonseon.Na || Ground(o.g.P - me.transform.position).magnitude > 1.2f) { na = false; break; } o.g.V = Vector3.zero; var to = o.g.P - f * (.17f + Ban(o) + .36f * Mathf.Sin(Mathf.Min(1, u * 1.15f) * 3.14f)); to.y = p0.y; if (me.cc && me.cc.enabled) me.cc.Move(Vector3.ClampMagnitude(to - me.transform.position, 3 * Time.deltaTime)); else me.transform.position = to; yield return null; if (!me) yield break; }
        if (na)
        {
            o.g.b.WakeUp(); Vector3 v; var gj = ChGolJjok(o.g.P, f); if (gj.HasValue) f = Vector3.RotateTowards(f, v_(gj.Value - o.g.P), .16f, 0); var r = Vector3.Cross(Vector3.up, f); float far = gj.HasValue ? Mathf.Clamp(Ground(gj.Value - o.g.P).magnitude, 5, 15) : 10; o.g.hwi = o.g.ddeu = 0;
            if (gi == 1) { float T1 = .62f + far * .028f; v = f * far / T1 + Vector3.up * 8.2f; StartCoroutine(ChDok(o, T1)); }
            else if (gi == 2) { float s = 12.5f, T2 = far / s, a = 15; v = Quaternion.Euler(0, -chJjok * Mathf.Atan(a * T2 / 2 / s) * 57.3f, 0) * f * s + Vector3.up * (4.9f * T2 + .9f); o.g.hwi = chJjok * a; }
            else if (gi == 3) { v = f * 9.6f + Vector3.up * 2.4f; StartCoroutine(ChJi(o)); }
            else v = f * 21 + Vector3.up * 1.7f;
            o.g.V = v; gpan.Tong(o.g, me.transform); o.chan = me; o.chaT = 0; o.nal = true; ChKkori(o, gi); Sfx.Play(o.ear, "teok", 1, gi == 4 ? .72f : .9f); Sfx.Play(boy.ear, "whoosh", .4f, gi == 4 ? .8f : 1.1f); MulNota(o); ChHeun(.05f + (gi == 4 ? .05f : 0));
            me.folk.fold[0] = 0; me.folk.lean = 0; me.act.Go(ChAp, 16); for (float t = 0; t < .42f; t += Time.deltaTime) { yield return null; if (!me) yield break; }
            if (gi == 4) yield return ChNeom(me, -f); else me.act.Off();      // 너무 세게 차서 엉덩방아
        }
        else { me.act.Off(); if (MulBo_) { int id = o.m.id; Jeonseon.Bonae(51, w => { w.Write(id); w.Write((byte)0); }); } } me.folk.fold[0] = 0; me.folk.lean = 0; boy.walk.busy = false; dnGo = false;
    }
    static readonly Acting.Pose ChDwi = new Acting.Pose().Hip(0, -.05f, -.06f, 12, -24).Back(4, -12, 0, 2, -14, 0).Hand(.34f, .78f, -.20f, -.26f, .96f, .26f).Foot(.07f, .30f, -.42f, -.07f, 0, .08f).Tip(38, 0), ChAp = new Acting.Pose().Hip(0, .02f, .05f, -14, 22).Back(-4, 12, 0, 4, 14, 0).Hand(.28f, .92f, .24f, -.36f, .80f, -.18f).Foot(.03f, .50f, .50f, -.07f, 0, -.04f).Tip(-24, 12);
    // 독수리는 높이 떴다가 날개를 접고 내리꽂힘
    IEnumerator ChDok(Gong1 o, float T) { var g = o.g; for (float t = 0; t < T + .3f && o.g == g && g != null && g.b; t += Time.deltaTime) { if (t > .15f && g.ttang) break; g.ddeu = t < T * .42f ? 2 : t < T * .62f ? 3 : -34; if (t > T * .62f && g.hwi == 0) { g.hwi = .001f; Sfx.Play(o.ear, "whoosh", .5f, 1.5f); MulNota(o); } yield return null; } if (g != null) g.ddeu = g.hwi = 0; }
    // 지렁이는 좌우로 꿈틀꿈틀
    IEnumerator ChJi(Gong1 o) { var g = o.g; for (float t = 0; t < 1.6f && o.g == g && g != null && g.b; t += Time.deltaTime) { if (t > .2f && g.ttang && g.V.magnitude < 4) break; g.hwi = Mathf.Cos(t * 15) * 62; g.ddeu = 4.5f * Mathf.Clamp01(1 - t * 1.4f); yield return null; } if (g != null) g.ddeu = g.hwi = 0; }
    void ChHeun(float k) { StartCoroutine(H()); IEnumerator H() { var c = boy.cam; for (float t = 0; t < .14f; t += Real.Dt) { float u = 1 - t / .14f; c.yaw += Mathf.Sin(t * 120) * k * 9 * u * Real.Dt * 60 * .1f; yield return null; } } }

    // 엉덩방아. 뒤로 벌렁 앉았다 일어남
    IEnumerator ChNeom(Baeu b, Vector3 d)
    {
        b.act.Go(new Acting.Pose().Hip(0, -.36f, -.10f, -22, 0).Back(8, 0, 0, 12, 0, 0).Hand(.26f, .12f, -.28f, -.26f, .12f, -.28f).Foot(.10f, .04f, .34f, -.10f, .10f, .30f).Tip(-20, 0, -26, 0), 5.5f); if (b.transform) Sfx.Play(b.ear, "kung", .28f, 1.3f); b.Face(3); for (float t = 0; t < .22f; t += Time.deltaTime) { if (b.cc && b.cc.enabled) b.cc.Move(d * 1.4f * Time.deltaTime); yield return null; if (!b) yield break; } yield return new WaitForSeconds(.55f); if (!b) yield break; b.act.Off(); b.Face(0); yield return new WaitForSeconds(.25f);
    }

    // 발 뻗어 뺏기. 공에 닿으면 내 발 앞으로 오고, 못 닿으면 잠깐 빔
    IEnumerator ChBal(Gong1 o)
    {
        dnGo = true; boy.walk.busy = true; me.folk.speed = 0; var f = v_(o.g.P - me.transform.position); Sfx.Play(boy.ear, "sabak", .35f, .9f); bool da = false; me.folk.lean = -8; var juin = ChJuin(o);
        for (float t = 0; t < .26f; t += Time.deltaTime) { float u = t / .26f; me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(f), 800 * Time.deltaTime); me.folk.fold[0] = -.34f * Mathf.Sin(u * 1.57f); if (me.cc && me.cc.enabled) me.cc.Move(f * 3.4f * (1 - u * .5f) * Time.deltaTime); if (!da && ChMu(o) && u > .25f) { var d = Ground(o.g.P - me.transform.position - f * .34f); if (d.magnitude < .36f && o.g.P.y < me.transform.position.y + .5f) { da = true; break; } } yield return null; if (!me) yield break; }
        if (da) { Sfx.Play(o.ear, "tok", .5f, .85f); o.g.V = f * 1.2f; chSik = 0; ChBut(o, 0); if (juin && NamId(juin) is var ni && ni >= 0) Jeonseon.Bonae(52, null, ni); }
        for (float t = 0; t < (da ? .12f : .42f); t += Time.deltaTime) { float u = t / (da ? .12f : .42f); me.folk.fold[0] = -.34f * (1 - u); me.folk.lean = -8 * (1 - u); yield return null; if (!me) yield break; } me.folk.fold[0] = 0; me.folk.lean = 0; boy.walk.busy = false; dnGo = false; if (!da) chSik = .25f;
    }
    IEnumerator ChHeading(Gong1 o)
    {
        dnGo = true; boy.walk.busy = true; me.folk.speed = 0; var f = Quaternion.Euler(0, boy.cam.yaw, 0) * Vector3.forward; var gj = ChGolJjok(o.g.P, f); float p0 = me.transform.position.y, h = Mathf.Clamp(o.g.P.y - p0 - 1.28f, .06f, .42f); bool da = false; Sfx.Play(boy.ear, "step", .3f, 1.1f);
        for (float t = 0; t < .46f; t += Time.deltaTime) { float u = t / .46f; me.folk.hop = h * 4 * u * (1 - u); me.folk.lean = u < .45f ? -12 * u / .45f : Mathf.Lerp(16, 0, (u - .45f) / .55f); me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(f), 700 * Time.deltaTime); if (!da && ChMu(o) && u > .12f) { var mr = me.head.position + Vector3.up * .22f; var d = o.g.P - mr; if (d.magnitude < .46f) { da = true; var to = gj ?? o.g.P + f * 7; var g = Ground(to - o.g.P); float T = Mathf.Clamp(g.magnitude / 8.5f, .3f, 1.3f); o.g.hwi = o.g.ddeu = 0; o.g.V = new Vector3(g.x / T, Mathf.Clamp((.5f - (o.g.P.y - p0)) / T + 4.9f * T, -3, 5), g.z / T); o.chan = me; o.chaT = 0; o.nal = true; gpan.Tong(o.g, me.transform); Sfx.Play(o.ear, "teok", .6f, 1.15f); MulNota(o); t = Mathf.Max(t, .2f); } } yield return null; if (!me) yield break; }
        me.folk.hop = 0; me.folk.lean = 0; boy.walk.busy = false; dnGo = false; chSik = .2f;
    }

    // ── 꼬리 ── 세게 찬 공 뒤에 바람이 남음. 독수리는 양 날개로 둘
    readonly Dictionary<Gong1, TrailRenderer[]> chKk = new Dictionary<Gong1, TrailRenderer[]>(); static Material chKm;
    void ChKkori(Gong1 o, int gi)
    {
        if (!chKk.TryGetValue(o, out var l)) { if (gi == 0) return; if (!chKm) chKm = new Material(Stuff.One.puffMat) { mainTexture = null }; l = new TrailRenderer[2]; for (int i = 0; i < 2; i++) { var g = new GameObject("공 꼬리"); g.transform.SetParent(o.t, false); var t = l[i] = g.AddComponent<TrailRenderer>(); t.sharedMaterial = chKm; t.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; t.minVertexDistance = .05f; t.numCapVertices = 3; t.emitting = false; } chKk[o] = l; }
        var c = gi is > 0 and < 5 ? Gisul_[gi].s : Color.white; for (int i = 0; i < 2; i++) { var t = l[i]; if (!t) continue; bool on = gi > 0 && (i == 0 || gi == 1); t.emitting = on; if (!on) continue; t.Clear(); float a = gi >= 5 ? .55f : 1; t.startColor = new Color(c.r, c.g, c.b, a); t.endColor = new Color(c.r, c.g, c.b, 0); t.time = gi >= 5 ? .26f : .60f; t.widthCurve = AnimationCurve.EaseInOut(0, gi >= 5 ? .13f : gi == 1 ? .22f : .30f, 1, .01f); }
        o.chKk = gi;
    }
    void ChKkoriT(Gong1 o) { if (o.chKk == 0 || !chKk.TryGetValue(o, out var l)) return; if (o.g == null || o.chaT > .15f && (o.g.V.magnitude < 3.2f || o.g.ttang && o.chaT > .5f && o.g.V.magnitude < 6)) { ChKkori(o, 0); return; } if (o.chKk != 1) { l[0].transform.position = o.t.position; return; } var v = o.g.V; var r = v_(Vector3.Cross(Vector3.up, v)); bool jeop = v.y < -2; float w = jeop ? .16f : .48f + .10f * Mathf.Sin(Time.time * 17), h = jeop ? .02f : .12f * Mathf.Sin(Time.time * 17); for (int i = 0; i < 2; i++) l[i].transform.position = o.t.position + r * (i == 0 ? w : -w) + Vector3.up * h; }
    // 기술 외칠 때 발밑 먼지
    void ChGimo(Baeu b, Vector3 f, int gi) { if (gi == 4) Sfx.Play(b.ear, "sabak", .5f, .7f); else Sfx.Play(b.ear, "sabak", .3f, 1); }

    static void ChGeolgi()
    {
        Jeonseon.Deutgi[50] = (from, r) => { int i = r.ReadByte(), nu = r.ReadSByte(); one?.ChGol(i, nu); };
        Jeonseon.Deutgi[51] = (from, r) => { var m = MulOf(r.ReadInt32()); int gi = r.ReadByte(); var o = one ? one.gongDa.Find(q => q.m == m) : null; if (o != null) { o.chGi = gi; } };
        Jeonseon.Deutgi[52] = (from, r) => { var i = one; if (!i || !me || i.dnGo) return; if (i.mol != null) { i.ChNoa(); i.chSik = .7f; } if (me.jit) { me.jit.Bump(-me.transform.forward, .8f); if (!i.Jikjeop) me.jit.Play("움찔"); } i.NamEol(3, .8f); };
    }

    // ── 골대 ── 가운데 c, 안쪽(운동장 쪽)을 보는 n
    class Gol1 { public Vector3 c, n, r; public float w = 3, h = 1.9f, d = 1.0f; public Mesh net; public Vector3[] v0, v1; public float chul, ga; public Vector3 pok; public bool sen; } readonly List<Gol1> gol = new List<Gol1>();
    void ChGoldae(Vector3 c, Vector3 n)
    {
        var g = new Gol1 { c = c, n = n.normalized }; g.r = Vector3.Cross(Vector3.up, g.n); gol.Add(g); var up = new GameObject("골대").transform; var soe = Cm(new Color32(236, 233, 222, 255), .35f); var nok = Cm(new Color32(160, 152, 138, 255), .3f); float W = g.w / 2;
        void Pa(Vector3 a, Vector3 b, float r, Material m, bool mak) { var q = GameObject.CreatePrimitive(PrimitiveType.Cylinder); q.name = "골대 쇠"; q.transform.SetParent(up); q.transform.position = (a + b) / 2; q.transform.up = b - a; q.transform.localScale = new Vector3(r * 2, (b - a).magnitude / 2, r * 2); q.GetComponent<Renderer>().sharedMaterial = m; var k = q.GetComponent<Collider>(); if (!mak) { k.enabled = false; Destroy(k); } }
        Vector3 J(float x, float y, float z) => c + g.r * x + Vector3.up * y - g.n * z; Pa(J(-W, 0, 0), J(-W, g.h, 0), .045f, soe, true); Pa(J(W, 0, 0), J(W, g.h, 0), .045f, soe, true); Pa(J(-W - .045f, g.h, 0), J(W + .045f, g.h, 0), .045f, soe, true); foreach (int s in new[] { -1, 1 }) { Pa(J(s * W, g.h, 0), J(s * W, g.h, .45f), .022f, nok, false); Pa(J(s * W, g.h, .45f), J(s * W, .02f, g.d), .022f, nok, false); Pa(J(s * W, .03f, 0), J(s * W, .03f, g.d), .022f, nok, false); } Pa(J(-W, .03f, g.d), J(W, .03f, g.d), .022f, nok, false);
        // 그물 뒤랑 옆을 막음. 켜 4번이라 카메라는 지나감
        void Mak(Vector3 p, Vector3 s) { var q = new GameObject("그물 막이"); q.layer = 4; q.transform.SetParent(up); q.transform.SetPositionAndRotation(p, Quaternion.LookRotation(g.n)); q.AddComponent<BoxCollider>().size = s; } Mak(J(0, 1, g.d + .1f), new Vector3(g.w + .2f, 2, .2f)); foreach (int s in new[] { -1, 1 }) Mak(J(s * (W + .03f), .95f, g.d / 2 + .05f), new Vector3(.06f, 1.9f, g.d)); Mak(J(0, g.h + .04f, .25f), new Vector3(g.w, .06f, .45f));
        // 그물. 뒤(위에서 아래로 비스듬히)랑 양옆
        const int N = 24, M = 15; var v = new List<Vector3>(); var t = new List<int>(); Vector3 Dwi(float u, float w) { float y = 1 - w; float z = w < .2f ? Mathf.Lerp(0, .45f, w / .2f) : Mathf.Lerp(.45f, g.d, (w - .2f) / .8f); float yy = w < .2f ? g.h : Mathf.Lerp(g.h, .03f, (w - .2f) / .8f); return J(Mathf.Lerp(-W, W, u), yy - .05f * Mathf.Sin(u * 3.14f) * Mathf.Sin(w * 3.14f), z); } Vector3 Yeo(int s, float u, float w) { float yy = Mathf.Lerp(g.h, .03f, w), z1 = Mathf.Lerp(.45f, g.d, w); return J(s * W, yy, u * z1); }
        void Kkeun(System.Func<float, Vector3> q, int n, Vector3 pyeon) { int b0 = v.Count; for (int i = 0; i <= n; i++) { v.Add(q(i / (float)n) - pyeon * .0035f); v.Add(q(i / (float)n) + pyeon * .0035f); } for (int i = 0; i < n; i++) { int a = b0 + i * 2; t.AddRange(new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3, a, a + 2, a + 1, a + 2, a + 3, a + 1 }); } }
        for (int i = 0; i <= N; i++) { float u = i / (float)N; Kkeun(w => Dwi(u, w), M, g.r); } for (int j = 0; j <= M; j++) { float w = j / (float)M; Kkeun(u => Dwi(u, w), N, w < .2f ? g.n : Vector3.up); } foreach (int s in new[] { -1, 1 }) { for (int i = 0; i <= 6; i++) { float u = i / 6f; Kkeun(w => Yeo(s, u, w), 10, g.n); } for (int j = 0; j <= 12; j++) { float w = j / 12f; Kkeun(u => Yeo(s, u, w), 4, Vector3.up); } }
        g.v0 = v.ToArray(); g.v1 = v.ToArray(); g.net = new Mesh { name = "그물" }; g.net.SetVertices(v); g.net.SetTriangles(t, 0); var nn = new Vector3[v.Count]; for (int i = 0; i < nn.Length; i++) nn[i] = (g.n + Vector3.up).normalized; g.net.normals = nn; g.net.RecalculateBounds(); var ng = new GameObject("그물"); ng.transform.SetParent(up); ng.AddComponent<MeshFilter>().sharedMesh = g.net; var nr = ng.AddComponent<MeshRenderer>(); nr.sharedMaterial = Cm(new Color32(226, 224, 214, 255), .1f); nr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    void ChGolT(float dt)
    {
        foreach (var g in gol)
        {
            g.ga = Mathf.Max(0, g.ga - dt); foreach (var o in gongDa)
            {
                if (!ChMu(o)) continue; var d = o.g.P - g.c; float z = -Vector3.Dot(d, g.n), x = Vector3.Dot(d, g.r), y = d.y; if (z < 0 || z > g.d + .3f || Mathf.Abs(x) > g.w / 2 + .05f || y > g.h) { if (o.golE == g && z < -.4f) o.golE = null; continue; }
                var v = o.g.V; float na = -Vector3.Dot(v, g.n); if (z > .30f && na > 1) { g.pok = o.g.P; if (na * .035f > g.chul) { g.chul = Mathf.Min(.42f, na * .035f); Sfx.Play(o.ear, "sarak", .5f, 1.1f); } o.g.V = v * Mathf.Exp(-14 * dt); o.g.hwi = o.g.ddeu = 0; }
                if (z > Ban(o) && o.golE == null && !(ChHaneun && o != ChHanGong())) { o.golE = g; if (!MulBo_ || o.m.jansu == Jeonseon.Na) { int i = gol.IndexOf(g), nu = o.chan == null ? -1 : o.chan == me ? Mathf.Max(0, Jeonseon.Na) : NamId(o.chan); if (MulBo_) Jeonseon.Bonae(50, w => { w.Write((byte)i); w.Write((sbyte)nu); }); ChGol(i, nu); } }
            }
            if (g.chul <= 0 && !g.sen) continue; g.sen = g.chul > 0; g.chul = Mathf.Max(0, g.chul - dt * .55f); float k = g.chul * (1 + .25f * Mathf.Sin(Time.time * 26)); for (int i = 0; i < g.v0.Length; i++) { var a = g.v0[i]; float z = -Vector3.Dot(a - g.c, g.n); float w = Mathf.Exp(-(a - g.pok).sqrMagnitude * 2.6f) * Mathf.Clamp01(z * 2.2f); g.v1[i] = a - g.n * k * w; } g.net.vertices = g.v1;
        }
    }
    void ChGol(int i, int nu)
    {
        if (i < 0 || i >= gol.Count) return; var b = nu == Mathf.Max(0, Jeonseon.Na) ? me : NamB(nu); Sfx.Play(boy.ear, Sfx.Ham("애들" + Random.Range(0, 2)), .8f); Note($"골 {i} {nu}"); if (b == me && !dnGo && !Jikjeop) { DnMalhae(me, Malssi.Get("나", "골", "Dongne"), 3); DnGam(me, 0, (int)Gm.Manse); NamEol(2, 2.5f); } ChPanGol(i, nu);
    }
#if MAKCHA_TEST
    IEnumerator ChSiheom()
    {
        if (Jikjeop) DnBom(false); var o = gongDa.Find(q => q.m.k == 33) ?? gongDa[0]; StartCoroutine(DnJjik("축구", 4)); string[] l = dongW != "" ? dongW.Split('_') : new[] { "moldal", "chagi", "hwim", "g1", "g2", "g3", "g4", "pae", "tti", "heading" };
        foreach (var w in l)
        {
            Note($"[축구] {w}"); while (dnGo) yield return null; me.Put(new Vector3(w == "moldal" ? 8 : -4.5f, Here_, w == "moldal" ? 3 : 2.2f), 270); boy.cam.yaw = Yaw_(new Vector3(-12.6f, 0, 0) - me.transform.position); boy.cam.Jump(); o.golE = null; o.g.b.position = me.transform.position + Quaternion.Euler(0, boy.cam.yaw, 0) * Vector3.forward * .55f + Vector3.up * .15f; o.g.V = Vector3.zero; o.g.hwi = o.g.ddeu = 0; chSik = 0; yield return new WaitForSeconds(.2f); IyTest.Keys(UnityEngine.InputSystem.Key.W); for (float t = 0; t < (w == "moldal" ? 1.2f : .7f); t += Time.deltaTime) { yield return null; if (mol != null && w != "moldal") break; }
            if (w == "moldal") { IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); yield return new WaitForSeconds(1.2f); boy.cam.yaw += 60; yield return new WaitForSeconds(1); boy.cam.yaw -= 120; yield return new WaitForSeconds(1); Note($"[축구] 꺾은 뒤 공 {(mol != null ? "붙음" : "놓침")}"); IyTest.Keys(); yield return new WaitForSeconds(.5f); continue; }
            IyTest.Keys(); yield return new WaitForSeconds(.35f); Note($"[축구] 공 {(mol != null ? "붙음" : "없음")}"); if (w[0] == 'g') { foreach (char c in Gisul_[w[1] - '0'].k) { IyTest.Keys(c == 'S' ? UnityEngine.InputSystem.Key.S : c == 'A' ? UnityEngine.InputSystem.Key.A : c == 'D' ? UnityEngine.InputSystem.Key.D : UnityEngine.InputSystem.Key.W); yield return new WaitForSeconds(.07f); IyTest.Keys(); yield return new WaitForSeconds(.07f); } Note($"[축구] 커맨드 {w[1]} -> {chGi} {(mol != null ? "붙음" : "놓침")}"); } chSi = w switch { "hwim" => new ChSi { w = 'S', pw = .7f, hw = .9f, side = .1f }, "pae" => new ChSi { w = 'P' }, "tti" => new ChSi { w = 'T' }, "heading" => null, _ => new ChSi { w = 'S', pw = .8f } };
            if (w == "heading") { ChNoa(); chSik = 1; o.g.b.position = me.transform.position + me.transform.forward * 1.2f + Vector3.up * .3f; o.g.V = Vector3.up * 5.6f - me.transform.forward * .9f; for (float t = 0; t < 1.6f && !(o.g.V.y < 0 && o.g.P.y < 1.75f); t += Time.deltaTime) yield return null; chSi = new ChSi { w = 'H' }; }
            if (w == "tti") { yield return null; yield return null; if (mol != null) ChSijak(mol, .42f, false, 0, 0, true); }
            float hi = 0; Vector3 p0 = o.g.P; float mx = 0; for (float t = 0; t < 2.4f; t += Time.deltaTime) { hi = Mathf.Max(hi, o.g.P.y); mx = Mathf.Max(mx, o.g.V.magnitude); yield return null; } Note($"[축구] {w} 높이 {hi:0.00} 빠르기 {mx:0.0} 끝 {o.g.P} 골 {(o.golE != null ? "들어감" : "아님")}");
        }
        Note("[축구] 끝");
    }
    class ChSi { public char w; public float pw, side, hw; } ChSi chSi;
#endif
}
#endif
