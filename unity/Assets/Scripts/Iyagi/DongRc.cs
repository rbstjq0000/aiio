#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mul = DongSesang.Mul;

// 동네에서 무선 조종차. 문방구 종이 뽑기 1등(물건 46)
//   주머니에서 꺼내면 바닥에 놓고 바로 조종함. W S 앞뒤, A D 꺾기, Shift 빨리, Space 미끄러지기(뒤집혔으면 폴짝), V 보는 자리, E 그만
//   세워 둔 차는 누구나 조종할 수 있음. 남이 몰고 있는 차는 들어 올릴 수 있고(바퀴만 헛돎. 5초면 놓침), 뒤집힌 차는 아무나 세워 줌
//   달리는 애 발에 박으면 그 애가 엉덩방아를 찧고, 서 있던 애는 폴짝 뜀
// 차는 공이랑 같은 판(GongPan)에서 구르고 조종하는 사람 컴퓨터가 굴림. 편지 90 차 자리랑 누른 것, 91 누가 조종하나, 92 세워 줌, 93 네 발에 박음(모는 쪽 화면에서 박은 것이 맞음. 달아나는 애는 편지가 늦은 만큼 앞서 있어서, 맞은 쪽에서만 재면 뒤에서는 영영 못 박음)
public partial class Iyagi
{
    public const int Rc = 46; static readonly Dictionary<int, int> rcJu = new Dictionary<int, int>(); Gong1 rcO; RcMo.Jogi rcJ; bool rcV; float rcDw, rcGa, rcGy, rcT, rcYaw, rcYv, rcPv, rcPy, rcFov, rcFv, rcMaj, rcDeul, rcAn, rcGi; static int RcJu(Mul m) => m != null && rcJu.TryGetValue(m.id, out int j) ? j : -1;
    static RcMo RcMoOf(Gong1 o) => o != null && o.t ? o.t.GetComponentInChildren<RcMo>() : null;
    static void RcGeolgi()
    {
        Jeonseon.Deutgi[90] = (from, r) =>
        {
            int id = r.ReadInt32(), bn = r.ReadInt32(); bool deul = r.ReadBoolean(); float gas = r.ReadSByte() / 100f, jo = r.ReadSByte() / 100f; byte f = r.ReadByte(); var p = deul ? default : r.V3(); var q = deul ? default : r.Qt(); var v = deul ? default : r.V3(); var av = deul ? default : r.V3();
            MulMukhim(() =>
            {
                var m = MulOf(id); var o = one ? one.gongDa.Find(x => x.m == m) : null; var mo = RcMoOf(o); if (mo) { mo.gas = gas; mo.jo = jo; mo.teo = (f & 1) > 0; } if (deul || m == null || !MulMatna(m, from, bn)) return; m.jansu = from; m.beon = bn; m.p = p; m.q = q; if (m.deun != "") { m.deun = ""; one?.MulNoham(m, from, v, 0, false, 0, 0); } if (o == null || o.g == null || o.g.rc == null || !o.g.b) return;
                var g = o.g; gpan.Olgim(g, p); gpan.OlgimQ(g, q); g.V = v; g.b.angularVelocity = av; g.rc.gas = gas; g.rc.jo = jo; g.rc.teo = (f & 1) > 0; g.rc.mikkl = (f & 2) > 0;
            });
        };
        Jeonseon.Deutgi[91] = (from, r) => { int id = r.ReadInt32(); if (r.ReadBoolean()) { rcJu[id] = from; if (one && one.rcO != null && one.rcO.m.id == id) one.RcKkeut(false); } else if (rcJu.TryGetValue(id, out int j) && j == from) rcJu.Remove(id); };
        Jeonseon.Deutgi[92] = (from, r) => { int id = r.ReadInt32(); MulMukhim(() => { var o = one ? one.gongDa.Find(x => x.m.id == id) : null; if (o != null && o.g != null && o.m.jansu == Jeonseon.Na) one.RcSeum(o); }); };
        Jeonseon.Deutgi[93] = (from, r) => { var v = r.V3(); if (one && me && !one.black) one.RcMajeum(v, false); };
        Jeonseon.Gasseo += id => { foreach (int k in new List<int>(rcJu.Keys)) if (rcJu[k] == id) rcJu.Remove(k); }; Jeonseon.Wasseo += id => { if (one && one.rcO != null) { int k = one.rcO.m.id; Jeonseon.Bonae(91, w => { w.Write(k); w.Write(true); }, id); } };
    }
    // 차 자리 보내기. 공 편지(24) 대신. 들려 있으면 누른 것만
    void RcBonae(Gong1 o)
    {
        var m = o.m; var mo = RcMoOf(o); bool deul = o.g == null; if (!mo) return; var rc = deul ? null : o.g.rc; sbyte S(float x) => (sbyte)Mathf.RoundToInt(Mathf.Clamp(x, -1, 1) * 100); if (!deul) { m.p = o.g.P; m.q = o.g.b.rotation; }
        Jeonseon.Bonae(90, w => { w.Write(m.id); w.Write(m.beon); w.Write(deul); w.Write(S(mo.gas)); w.Write(S(mo.jo)); w.Write((byte)((mo.teo ? 1 : 0) | (rc != null && rc.mikkl ? 2 : 0))); if (deul) return; w.Sseu(m.p); w.Sseu(m.q); w.Sseu(o.g.V); w.Sseu(o.g.b.angularVelocity); });
    }

    // ── 곁에 섰을 때 ──
    bool RcE(Vector3 at)
    {
        Gong1 o = null; float best = .95f; foreach (var q in gongDa) { if (q.m.k != Rc || q.deun || q.g == null) continue; var d = q.g.P - at; if (Mathf.Abs(d.y) > 1.1f) continue; d.y = 0; if (d.magnitude < best) { best = d.magnitude; o = q; } } if (o == null) return false; int ju = RcJu(o.m); bool nam = ju >= 0 && ju != Jeonseon.Na, dwi = o.g.rc.dwi > .4f, nae = o.m.juin == "나"; if (nam && !dwi && o.g.V.magnitude > 2.2f) return false;
        boy.talk.Mark(o.t.position + Vector3.up * .30f, "E", dwi ? "세우기" : nam ? "들기" : "조종하기"); if (dwi || nam) DnKeys(); else if (nae) DnKeys("F", "들기", "G", "넣기"); else DnKeys("F", "들기");
        if (Pad.Use) { if (dwi) StartCoroutine(RcSeugi(o)); else if (nam) StartCoroutine(DnJup(me, o)); else RcSijak(o); return true; } if (!dwi && !nam && Pad.Jit) { StartCoroutine(DnJup(me, o)); return true; } if (nae && !nam && Pad.Bag) StartCoroutine(RcNeoki(o)); return true;
    }
    IEnumerator RcNeoki(Gong1 o) { yield return DnJup(me, o); if (sonGong == o) { yield return new WaitForSeconds(.1f); DnNeoki(); } }
    // 뒤집힌 차 세우기. 쪼그려 한 손으로 뒤집음
    IEnumerator RcSeugi(Gong1 o)
    {
        if (Jikjeop) DnBom(false); dnGo = true; boy.walk.busy = true; me.folk.speed = 0; var d = Ground(o.t.position - me.transform.position); if (d.magnitude > .05f) me.transform.rotation = Quaternion.LookRotation(d); me.act.Go(Acting.Pick, 3.6f); var a = me.act.Palm; var gr = me.folk.grip[0]; yield return Over_(.30f, u => { gr.w = Mathf.Min(1, u * 2); gr.ext = .05f; gr.spread = .8f; gr.at = Vector3.Lerp(a, o.t.position + Vector3.up * .05f, Ease_(u)); });
        if (o.g != null && o.g.rc.dwi > 0) { if (o.m.jansu == Mathf.Max(0, Jeonseon.Na)) RcSeum(o); else { int id = o.m.id; Jeonseon.Bonae(92, w => w.Write(id), o.m.jansu); } Sfx.Play(boy.ear, "tagak", .5f, .9f); } yield return Over_(.22f, u => { gr.at = o.t ? o.t.position + Vector3.up * .08f : gr.at; gr.w = 1 - u; }); gr.w = 0; me.act.Off(); yield return new WaitForSeconds(.12f); boy.walk.busy = false; dnGo = false;
    }
    void RcSeum(Gong1 o) { var g = o.g; var f = Ground(g.b.rotation * Vector3.forward); if (f.magnitude < .1f) f = Vector3.forward; var q = Quaternion.LookRotation(f.normalized); g.b.position += Vector3.up * .05f; gpan.OlgimQ(g, q); g.V = Vector3.up * .4f; g.b.angularVelocity = Vector3.zero; g.rc.dwi = 0; }

    // 놀이 모음에서 하나만 켰을 때. 아무도 없는 운동장에 공 몇 개 놓고 몰기. 그만두면 끝
    IEnumerator RcN()
    {
        NamBiugi(); DnSijak(); onS = ""; gaS = null; yield return DnYeolgi("Un", ""); if (!boy) yield break; var g = StartCoroutine(DnGori()); yield return new WaitForSeconds(.8f); Purse.Give(Rc, 1); { var at = me.transform.position; var f = Quaternion.Euler(0, boy.cam.yaw, 0) * Vector3.forward; var r = Vector3.Cross(Vector3.up, f); int[] ks = { 33, -2, -2, -2, 33, -1 }; for (int i = 0; i < ks.Length; i++) { var p = Gil.Near(at + f * (4.2f + i % 3 * 1.6f) + r * (i - 2.5f) * 1.5f); DnNoki(se.Neoki(ks[i], scene, p + Vector3.up * .2f, "")); } } RcKkeonae(); for (float t = 0; t < 8 && rcO == null; t += Time.deltaTime) yield return null;
        for (float t = 0; rcO != null; t += Time.deltaTime) { if (bot) { if (t > 20) { rcBot = null; RcKkeut(); } else { Gong1 m = null; float b = 99; foreach (var q in gongDa) if (q != rcO && q.t) { float d = Ground(q.t.position - rcO.t.position).magnitude; if (d < b && d > .5f) { b = d; m = q; } } float a = m != null ? Vector3.SignedAngle(Ground(rcO.t.forward), Ground(m.t.position - rcO.t.position), Vector3.up) : 0; rcBot = new Vector3(Mathf.Clamp(a / 30, -1, 1), 1); } } yield return null; } yield return new WaitForSeconds(.5f); StopCoroutine(g); yield return Fade(true, .3f); DnDamgi(); DnKkeum(); Ttaro(true);
    }

    // ── 꺼내서 놓고 조종하기 ──
    static float rcKkY; static bool RcKkeonae() { if (one && (one.rcO != null || one.dnGo)) return true; rcKkY = one && one.boy ? one.boy.cam.yaw : 0; if (one && one.sonGong != null) DnSonbiugi(); if (!DnDeulgi(Rc)) return false; one.StartCoroutine(one.RcNoko()); return true; }
    IEnumerator RcNoko() { var o = sonGong; var bo = Quaternion.Euler(0, rcKkY, 0) * Vector3.forward; if (o == null || o.m.k != Rc) yield break; if (Jikjeop) DnBom(false); yield return new WaitForSeconds(.35f); while (Pocket.Open) yield return null; if (sonGong != o) yield break; yield return DnNaeryeo(me, o, bo, 0); if (o.g != null && !o.deun) RcSijak(o); }
    void RcSijak(Gong1 o)
    {
        if (o.g == null || o.deun || rcO != null) return; if (Jikjeop) DnBom(false); rcO = o; rcT = 0; rcV = false; int id = o.m.id; rcJu[id] = Mathf.Max(0, Jeonseon.Na); MulNota(o); if (MulBo_) Jeonseon.Bonae(91, w => { w.Write(id); w.Write(true); }); boy.walk.busy = true; me.folk.speed = 0; rcYaw = rcGy = o.t.eulerAngles.y; rcGa = Ground(o.t.position - me.transform.position).magnitude > 1.1f ? 1 : 0; rcDw = rcYv = rcPv = rcFv = 0; rcPy = o.t.position.y; rcFov = 58; rcAn = 0; rcJ = RcMo.Jojonggi(me.transform); rcJ.an.localScale = new Vector3(1, .17f, 1); rcGi = 0; Sfx.Play(boy.ear, "tagak", .5f, 1.5f);
        boy.talk.Hint("W A S D", "몰기", "Shift", "빨리", "Space", "미끄러지기", "V", "보는 자리", "E", "그만"); Dogam.Norida(Purse.Names[Rc], () => rcO != null);
    }
    void RcKkeut(bool al = true)
    {
        var o = rcO; if (o == null) return; rcO = null; int id = o.m.id; if (o.g != null && o.g.rc != null) { o.g.rc.gas = o.g.rc.jo = 0; o.g.rc.mikkl = o.g.rc.teo = false; } var mo = RcMoOf(o); if (mo) mo.gas = mo.jo = 0; if (al) { rcJu.Remove(id); if (MulBo_) { if (o.g != null) RcBonae(o); Jeonseon.Bonae(91, w => { w.Write(id); w.Write(false); }); } } if (rcJ != null && rcJ.t) Destroy(rcJ.t.gameObject); rcJ = null; if (!me) return; foreach (var g in me.folk.grip) g.w = 0; boy.cam.shooting = false; boy.talk.Hint(); dnHint = ""; me.Look((Baeu)null); if (!dnGo) { boy.walk.busy = false; me.act.Off(); } if (o.t) { boy.cam.yaw = Yaw_(Ground(o.t.position - me.transform.position)); boy.cam.Jump(); }
    }
    Pose rcDp; public static Vector3? rcBot; public static bool rcBotT, rcBotS;      // 시험 손. x 꺾기, y 가스

    // ── 매 장 ── 누른 것을 차에 넘김. 공 판이 돌기 전에 부름
    void RcT(float dt)
    {
        rcMaj -= dt; foreach (var q in gongDa) if (q.m.k == Rc) { var w = RcMoOf(q); if (w) w.rc = q.g?.rc; } RcDeulgo(dt); var o = rcO; if (o == null) return; if (!o.t || !gongDa.Contains(o) || black || game || Jikjeop || gaS != null || boy.jigeum || sonGong != null) { RcKkeut(); return; }
        rcT += dt; boy.walk.busy = true; me.folk.speed = 0; if (o.g != null && o.m.jansu != Mathf.Max(0, Jeonseon.Na)) MulNota(o);      // 들었다 놓은 차는 도로 내가 굴림
        bool doe = free && !dnGo; var mv = doe ? rcBot is Vector3 z ? new Vector2(z.x, z.y) : Pad.Move : Vector2.zero; bool tp = doe && (rcBot != null ? rcBotT : Pad.Dash), sp = doe && (rcBot != null ? rcBotS : Pad.Fire); var p = me.transform.position; var d = Ground(o.t.position - p); float far = d.magnitude; if (far > 34 || far > 28 && Mathf.PerlinNoise(Time.time * 7, 3) < (far - 28) / 6) mv = Vector2.zero;      // 멀어지면 뚝뚝 끊김
        var mo = RcMoOf(o); if (mo) { mo.gas = mv.y; mo.jo = mv.x; mo.teo = tp; } if (o.g != null && o.g.rc != null) { var c = o.g.rc; c.gas = Mathf.Abs(mv.y) < .12f ? 0 : mv.y; c.jo = Mathf.Abs(mv.x) < .12f ? 0 : mv.x; c.teo = tp; if (c.dwi > .25f) { c.mikkl = false; if (doe && (Pad.Tap || rcBotS)) c.ttwi = true; } else c.mikkl = sp; RcGong(o); RcNamBak(o, dt); }
        // 몸. 차 쪽으로 돌아서고 두 손으로 조종기를 듦. 꺾는 쪽으로 몸도 조금 기욺
        if (!dnGo) { if (far > .6f) { float a = Mathf.DeltaAngle(me.transform.eulerAngles.y, Yaw_(d)); if (Mathf.Abs(a) > 38) rcGi = 1; if (Mathf.Abs(a) < 4) rcGi = 0; if (rcGi > 0) me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(d), 240 * dt); } me.Look(o.t.position); }
        if (rcJ != null && rcJ.t) { float e = Ease_(Mathf.Clamp01(rcT / .35f)); rcAn = Mathf.Clamp01((rcT - .25f) / .7f); rcJ.an.localScale = new Vector3(1, Mathf.Lerp(.17f, .90f, Mathf.Ceil(rcAn * 7) / 7), 1); rcJ.t.localPosition = new Vector3(0, Mathf.Lerp(.56f, .69f, e), Mathf.Lerp(.16f, .215f, e)); rcJ.t.localRotation = Quaternion.Euler(-16 + 3 * mv.y, 0, -5 * mv.x); rcJ.Nu(mv.y, mv.x, dt); for (int i = 0; i < 2; i++) { var g = me.folk.grip[i]; g.w = e; g.ext = .035f; g.spread = .55f; g.at = rcJ.t.TransformPoint(new Vector3(i == 0 ? .082f : -.082f, -.004f, -.012f)); } }
        if (doe && rcT > .5f) { if (Pad.Use) { RcKkeut(); return; } if (Pad.Kb != null && Pad.Kb.vKey.wasPressedThisFrame) { rcV = !rcV; boy.cam.Cut(); } }
    }
    // 내가 모는 차에 닿은 공은 내가 굴림. 안 그러면 차로 밀어도 공이 도로 돌아옴
    void RcGong(Gong1 o) { if (!MulBo_) return; foreach (var q in gongDa) if (q != o && q.g != null && !q.deun && q.m.jansu != Jeonseon.Na && q.jabT <= 0 && RcJu(q.m) < 0 && (q.g.P - o.g.P).magnitude < .32f + q.g.Nopi) { MulNota(q); q.jabT = .7f; } }
    // 내 화면에서 친구 발에 박았으면 그 애한테 알려 줌
    void RcNamBak(Gong1 o, float dt) { rcNb -= dt; if (!MulBo_ || rcNb > 0) return; var v = Ground(o.g.V); rcWas = Vector3.Lerp(rcWas, v, 1 - Mathf.Exp(-12 * dt)); if (rcWas.magnitude < 1.5f) return; foreach (var n in nam.Values) { if (!n.b) continue; var d = n.b.transform.position - o.g.P; if (Mathf.Abs(d.y) > .5f) continue; d.y = 0; if (d.magnitude > .45f || Vector3.Dot(d.normalized, rcWas.normalized) < .5f) continue; rcNb = 2.5f; var w0 = rcWas; Jeonseon.Bonae(93, w => w.Sseu(w0), n.id); break; } }
    float rcNb; Vector3 rcWas;
    // 남이 모는 차를 내가 들고 있음. 손에서 부르르 떨다가 5초면 놓침
    void RcDeulgo(float dt) { var s = sonGong; if (s == null || s.m.k != Rc || RcJu(s.m) < 0) { rcDeul = 0; return; } rcDeul += dt; var mo = RcMoOf(s); if (mo && mo.Hoe > 1) s.t.position += Random.insideUnitSphere * .006f; if (rcDeul > 5 && !dnGo && s.won <= 0) { rcDeul = 0; DnNoha(s, me.transform.position + me.transform.forward * .42f + Vector3.up * .3f, me.transform.forward * .5f); } }

    // ── 보는 자리 ── 차 뒤에서 따라감. V면 내 어깨 너머로 봄
    void RcCam(float dt)
    {
        var o = rcO; if (o == null || !o.t || black || dt <= 0) return; var p = o.t.position; var rc = o.g?.rc; var up = o.t.up; float sp = rc != null ? Mathf.Abs(rc.jeon) : 0; rcPy = Mathf.SmoothDamp(rcPy, p.y, ref rcPv, .10f); if (Mathf.Abs(rcPy - p.y) > .6f) rcPy = p.y; if (up.y > .3f && o.g != null) rcYaw = Mathf.SmoothDampAngle(rcYaw, o.t.eulerAngles.y, ref rcYv, .17f); Garim.Bom(p + Vector3.up * .05f); Pose s; float fov;
        // 막 놓았을 땐 차가 내 발치라 뒤에서 보면 내 몸이 가림. 어깨 너머로 보다가 차가 나가면 차 뒤로 옮겨 붙음
        float gd = Ground(p - me.transform.position).magnitude; rcGa = Mathf.Max(rcGa, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.1f, 2.6f, gd)));
        if (!rcV) { float far = Mathf.Lerp(1.05f, 1.35f, sp / 6); var q = Quaternion.Euler(17, rcYaw, 0); var c = new Vector3(p.x, rcPy, p.z) + Vector3.up * .20f; if (Physics.SphereCast(c, .07f, q * Vector3.back, out var h, far, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>()) far = Mathf.Max(.35f, h.distance); s = new Pose(c + q * Vector3.back * far, q); fov = Mathf.Lerp(58, 72, sp / 6.6f);
            if (o.g == null && gd > .1f) rcGy = Mathf.MoveTowardsAngle(rcGy, Yaw_(Ground(p - me.transform.position)), 260 * dt); if (rcGa < 1) { var f = Quaternion.Euler(0, rcGy, 0); var e = me.transform.position + f * new Vector3(.46f, 1.34f, -.62f); var r = Quaternion.LookRotation(p + f * Vector3.forward * .55f - e); s = new Pose(Vector3.Lerp(e, s.position, rcGa), Quaternion.Slerp(r, s.rotation, rcGa)); fov = Mathf.Lerp(50, fov, rcGa); } }
        else { var e = me.transform.position + Vector3.up * 1.18f; var d = p - e; var g = Ground(d).normalized; var side = Vector3.Cross(Vector3.up, g); var c = e + side * .50f + Vector3.up * .34f; float far = .80f; if (Physics.SphereCast(c, .08f, -g, out var h, far, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>()) far = Mathf.Max(.2f, h.distance); c -= g * far; var l = p - c; s = new Pose(c, Quaternion.LookRotation(l - Vector3.up * .05f)); fov = Mathf.Clamp(2 * Mathf.Atan(1.35f / l.magnitude) * Mathf.Rad2Deg, 17, 52); }
        // 친구가 차를 들어 올렸으면 그 애를 앞에서 봄. 차가 내려오면 도로 차 뒤로
        rcDw = Mathf.MoveTowards(rcDw, o.g == null && o.deun && o.deun != me ? 1 : 0, dt * 3.2f);
        if (rcDw > 0) { var b = o.deun; if (b && b != me) { var at = b.transform.position + Vector3.up * .82f; var f = Quaternion.Euler(0, b.transform.eulerAngles.y + 24, 0) * Vector3.forward; float far = 1.75f; if (Physics.SphereCast(at, .08f, f, out var h, far, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>()) far = Mathf.Max(.8f, h.distance); rcDp = new Pose(at + f * far + Vector3.up * .22f, Quaternion.LookRotation(-f * far - Vector3.up * .22f)); } float e = Ease_(rcDw); s = new Pose(Vector3.Lerp(s.position, rcDp.position, e), Quaternion.Slerp(s.rotation, rcDp.rotation, e)); fov = Mathf.Lerp(fov, 46, e); }
        { var hp = me.transform.position + Vector3.up * 1.12f; var d = s.position - hp; if (d.magnitude < .58f) { d.y *= .4f; s.position = hp + (d.sqrMagnitude > .0004f ? d.normalized : -me.transform.forward) * .58f; } }      /* 뒤로 옮겨 붙는 길에 내 머리 속을 지나가지 않게 */
        if (rcJ != null && rcJ.t) { var c = me.transform.position + Vector3.up * .75f; var l = p - s.position; float u = Mathf.Clamp01(Vector3.Dot(c - s.position, l) / l.sqrMagnitude); rcJ.t.gameObject.SetActive(rcV || rcGa < 1 || (c - s.position - l * u).magnitude > .42f); }      /* 내 몸이 비쳐 보일 땐 조종기만 떠 있지 않게 */ rcFov = Mathf.SmoothDamp(rcFov, fov, ref rcFv, .25f); boy.cam.shot = s; boy.cam.shotFov = rcFov; boy.cam.shooting = true;
    }

    // ── 차에 치임 ──
    void RcBak(Gong1 o, Vector3 at, Vector3 v)
    {
        if (rcMaj > 0 || o == rcO && rcT < 1) return; var d = at - me.transform.position; float h = d.y; d.y = 0; v.y = 0; float s = v.magnitude; if (s < 1.5f || h < -.1f || h > .6f || d.magnitude > .17f + .26f || Vector3.Dot(v, d) > 0) return; RcMajeum(v, o == rcO);
    }
    void RcMajeum(Vector3 v, bool nae)
    {
        v.y = 0; float s = v.magnitude; if (rcMaj > 0 || s < .1f) return; rcMaj = nae ? 2 : 5; var mil = v / s; bool ttwi = boy.walk.vel.magnitude > 1.7f || inTta; Sfx.Play(boy.ear, "tok", .6f, .8f); if (bot) Note($"차에 치임 {s:0.0} 뛰던 중 {ttwi}");
        if (dnGo || !free || Jikjeop || nae) { if (me.jit) me.jit.Bump(mil, .5f); return; } if (Random.value < .7f) DnMalhae(me, Malssi.Get("나", "차치임", "Dongne"), 3); if (ttwi) { if (inTta) InraNaeryeo(); StartCoroutine(DnBeolleong(mil)); } else StartCoroutine(RcPok(mil));
    }
    IEnumerator RcPok(Vector3 mil) { NamEol(3, .8f); var f = me.folk; yield return Over_(.34f, u => { f.hop = .17f * Mathf.Sin(u * 3.1416f); f.fold[0] = f.fold[1] = .20f * Mathf.Sin(u * 3.1416f); }); f.hop = 0; f.fold[0] = f.fold[1] = 0; Sfx.Play(boy.ear, "step", .4f); }

#if MAKCHA_TEST
    // 시험: dongS=rc. dongW=jae면 셈만 재고(그림 없이), mol이면 꺼내서 몰아 봄, 비우면 둘이서(0번이 몰고 1번이 뛰다가 치이고 들어 올림)
    IEnumerator RcSiheom()
    {
        yield return new WaitForSeconds(2); if (Jikjeop) DnBom(false); var c0 = me.transform.position;
        if (dongW == "jae")
        {
            float H = 1 / 60f; GongPan.Gong N(Vector3 p, Quaternion q) { var g = gpan.Neoki(9000, Rc, p, Vector3.zero, q, null); return g; } void Dol(float sec, System.Action f = null) { for (float t = 0; t < sec; t += H) { gpan.Step(H); f?.Invoke(); } } var f0 = me.transform.forward; var Q = Quaternion.LookRotation(f0); var b = Gil.Near(c0 + f0 * 2); b.y = Gil.Floor(b, Here_);
            { var g = N(b + Vector3.up * .5f, Q); float mx = 0, mt = 0, t = 0; Dol(3, () => { t += H; if (g.V.magnitude > .05f) mt = t; mx = Mathf.Max(mx, g.P.y - b.y); }); Note($"떨어뜨림 멎음 {mt:0.00}초 높이 {g.P.y - b.y:0.000} 기욺 {(g.b.rotation * Vector3.up).y:0.000} 잠 {g.b.IsSleeping()} 눌림 {g.rc.ba[0].c:0.0000} {g.rc.ba[2].c:0.0000}"); gpan.Ppaegi(g); yield return null; yield return null; }
            foreach (bool te in new[] { false, true }) { var g = N(b + Vector3.up * .12f, Q); Dol(.6f); g.rc.gas = 1; g.rc.teo = te; float t = 0, v5 = 0, mi = 9; Dol(2.2f, () => { t += H; if (v5 == 0 && g.rc.jeon > 3) v5 = t; mi = Mathf.Min(mi, (g.b.rotation * Vector3.up).y); }); float v = g.rc.jeon; var p = g.P; g.rc.gas = 0; Dol(.02f); float s = 0; t = 0; while (g.V.magnitude > .2f && t < 5) { Dol(H); t += H; } s = (g.P - p).magnitude; Note($"곧장 터보{te} 빠르기 {v:0.00} 3까지 {v5:0.00}초 놓고 섬 {t:0.00}초 {s:0.00}m 제일 기욺 {mi:0.00} 간 것 {(g.P - b).magnitude:0.0}"); gpan.Ppaegi(g); yield return null; yield return null; }
            foreach (float ga in new[] { .45f, 1f }) foreach (bool te in new[] { false, true }) foreach (bool mk in new[] { false, true }) { var g = N(b + Vector3.up * .12f, Q); Dol(.5f); g.rc.gas = ga; g.rc.teo = te; Dol(1.2f); g.rc.jo = 1; g.rc.mikkl = mk; float mi = 9, ya = 0, was = g.b.rotation.eulerAngles.y, sl = 0; Dol(.4f); var l = new List<Vector3>(); Dol(2, () => { l.Add(g.P); mi = Mathf.Min(mi, (g.b.rotation * Vector3.up).y); float y = g.b.rotation.eulerAngles.y; ya += Mathf.Abs(Mathf.DeltaAngle(was, y)); was = y; var v = Quaternion.Inverse(g.b.rotation) * g.V; sl = Mathf.Max(sl, Mathf.Abs(Mathf.Atan2(v.x, Mathf.Max(.1f, v.z))) * Mathf.Rad2Deg); }); float gi = 0; for (int i = 1; i < l.Count; i++) gi += (l[i] - l[i - 1]).magnitude; Note($"꺾기 가스 {ga} 터보 {te} 미끄 {mk}: 반지름 {gi / (ya * Mathf.Deg2Rad + .001f):0.00} 빠르기 {gi / 2:0.0} 제일 기욺 {mi:0.00} 미끄럼각 {sl:0} 바퀴 {ya / 360:0.0}"); gpan.Ppaegi(g); yield return null; yield return null; }
            { int dw = 0, kk = 0; for (int i = 0; i < 24; i++) { var q = Quaternion.Euler(0, i * 15, 0); var g = N(b + Vector3.up * .12f, q); Dol(.4f); g.rc.gas = 1; g.rc.teo = i % 2 == 0; float seo = 0; bool dwi = false; Dol(5, () => { if (g.V.magnitude < .15f) seo += H; else seo = 0; dwi |= g.rc.Dwijip; }); g.rc.gas = -1; var p = g.P; Dol(1); if (dwi) dw++; else if ((g.P - p).magnitude < .25f) { kk++; Note($"낌? {g.P - b} 쪽 {i * 15}"); } gpan.Ppaegi(g); yield return null; yield return null; } Note($"벽에 박기 24번 뒤집힘 {dw} 뒤로 못 나옴 {kk} 뚫어서 되돌림 {gpan.tto} 밖 {gpan.dol}"); }
            { var g = N(b + Vector3.up * .3f, Q * Quaternion.Euler(0, 0, 175)); Dol(2); Note($"뒤집어 놓음 {g.rc.dwi:0.0}초 위쪽 {(g.b.rotation * Vector3.up).y:0.00}"); int n = 0, ok = 0; for (; n < 20; n++) { g.b.rotation = Q * Quaternion.Euler(0, 0, 175); g.b.position = b + Vector3.up * .15f; g.b.WakeUp(); g.V = Vector3.zero; g.b.angularVelocity = Vector3.zero; Dol(1.5f); if (n < 6) Note($"뜀 앞 {g.rc.dwi:0.00} 위쪽 {(g.b.rotation * Vector3.up).y:0.00} 높이 {g.P.y - b.y:0.00} 잠 {g.b.IsSleeping()}"); g.rc.ttwi = true; if (n < 6) { float hi = 0; for (int i = 0; i < 5; i++) { Dol(.1f); hi = g.P.y - b.y; Note($"  {i * .1f + .1f:0.0} 위쪽 {(g.b.rotation * Vector3.up).y:0.00} 높이 {hi:0.00}"); } Dol(1.3f); } else Dol(1.8f); if ((g.b.rotation * Vector3.up).y > .8f) ok++; } Note($"폴짝으로 섬 {ok}/{n}"); gpan.Ppaegi(g); yield return null; yield return null; }
            Note("무선차 재기 끝"); Application.Quit(); yield break;
        }
        bool na = NaB == 0; if (na) { if (dongW == "mol") boy.cam.yaw = 90; yield return new WaitForSeconds(.5f); if (Purse.Have(Rc) == 0) Purse.Give(Rc, 1); Pocket.next = Rc; yield return DnJumeoni(); for (float t = 0; t < 8 && rcO == null; t += Time.deltaTime) yield return null; Note($"조종 {rcO != null}"); yield return new WaitForSeconds(1.2f); }
        if (dongW == "mol")
        {
            foreach (var (x, y, te, sp, sec) in new[] { (0f, 1f, false, false, 1.6f), (1, 1, false, false, 1.2f), (0, 1, true, false, 1.3f), (-1, 1, true, true, 1.1f), (0, -1, false, false, 1.2f), (.6f, 1, false, false, 2f) }) { rcBot = new Vector3(x, y); rcBotT = te; rcBotS = sp; yield return new WaitForSeconds(sec); if (rcO?.g?.rc != null) Note($"몰기 {x} {y} 빠르기 {rcO.g.rc.jeon:0.0} 자리 {rcO.g.P} 뒤집힘 {rcO.g.rc.dwi:0.0}"); }
            rcV = true; boy.cam.Cut(); for (int i = 0; i < 4; i++) { rcBot = new Vector3(i % 2 == 0 ? .5f : -.5f, 1); rcBotT = rcBotS = false; yield return new WaitForSeconds(1.2f); } rcBot = null; RcKkeut(); Note($"그만 걷기 {free} 바쁨 {boy.walk.busy}"); yield return new WaitForSeconds(1.5f); yield break;
        }
        if (na) { for (float t = 0; t < 40; t += Time.deltaTime) { Baeu b = null; foreach (var n in nam.Values) if (n.b) b = n.b; if (b && rcO != null) { var d = Ground(b.transform.position - rcO.t.position); float a = Mathf.DeltaAngle(rcO.t.eulerAngles.y, Yaw_(d)); rcBot = new Vector3(Mathf.Clamp(a / 25, -1, 1), t < 30 ? 1 : 0); rcBotT = Mathf.Abs(a) < 14; rcBotS = rcO.g != null && rcO.g.rc.dwi > .5f; } yield return null; } rcBot = null; RcKkeut(); Note("무선차 끝"); yield break; }
        for (float t = 0; t < 14; t += Time.deltaTime) { boy.cam.yaw = Mathf.Repeat(t * 70, 360); IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); yield return null; } IyTest.Keys(); yield return new WaitForSeconds(6);
        for (float t = 0; t < 14; t += Time.deltaTime) { var o = gongDa.Find(q => q.m.k == Rc); if (o != null && !o.deun && o.g != null && !dnGo && Ground(o.g.P - me.transform.position).magnitude < .8f) { Note("남이 모는 차 들기"); yield return DnJup(me, o); Note($"들었나 {sonGong == o}"); yield return new WaitForSeconds(6.5f); Note($"놓침 {sonGong == null}"); break; } yield return null; }
    }
#endif
}
#endif
