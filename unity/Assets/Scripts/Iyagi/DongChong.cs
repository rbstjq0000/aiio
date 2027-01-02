#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네에서 펌프 물총(물건 49). 문방구 종이 뽑기 3등
//   왼쪽 단추를 누르고 있으면 화면 한가운데로 쏨. 오른쪽 단추를 누른 채 마우스를 당겼다 밀면 왼손이 펌프를 그대로 당겼다 밂. 바람이 찰수록 멀리 나가고 쏘면 줄어듦
//   안 쏠 땐 가슴 앞에 비껴 들고 다님. 물은 수돗가나 대야에서 채움. 바닥에 놓인 것은 아무나 주워서 쏠 수 있음
// 물이 누구한테 맞았나는 쏘는 쪽 화면에서 재고 알림. 편지 66 물 맞음, 94 물총(펌프, 바람, 물, 쏘는 중)
// 물총, 칼, 비행기는 손에 든 자리를 몸이 아니라 오른손 뼈에서 재서 보냄. 그래야 친구 화면에서 손이랑 물건이 안 떨어짐
public partial class Iyagi
{
    class Deul1 { public ChongMo c; public Muljul j; public KalMo k; public Kal1 ks; public BiMo b; public Transform son; public Baeu nu; public Vector3 mid, rp, sp; public Quaternion rq, sq; public bool rok, on, dang; public float ws, pumpTo, el, ru; }
    static Transform Ppyeo_(Baeu b, string n) { foreach (var t in b.GetComponentsInChildren<Transform>(true)) if (t.name == n) return t; return b.transform; }
    Deul1 DeulJunbi(Gong1 o, Transform t, Vector3 mid)
    {
        var d = new Deul1 { mid = mid, c = t.GetComponent<ChongMo>(), k = t.GetComponent<KalMo>(), b = t.GetComponent<BiMo>() }; if (d.c) { d.j = d.c.gameObject.AddComponent<Muljul>(); d.j.ch = d.c; d.c.mul = o.m.juin == "나" && chMul >= 0 ? chMul : .9f; } if (!deulG) { deulG = new GameObject("드는 것 자리"); deulG.AddComponent<DeulAp>(); deulG.AddComponent<DeulDwi>(); } return d;
    }
    static GameObject deulG; static float chMul = -1;      // chMul은 주머니에 넣을 때 남아 있던 물
    float gyW, gyNam, gyMeol = 2.5f, gySide = .52f, gyUp, gyYeop = .38f, chDist, chSiT, chSoT, chSoG, mulEolT, chTt; Quaternion gyQ = Quaternion.identity; bool gyOn, gyCam, chBang, chPeom, chJida; int chF; Baeu gyB; Transform gyR, gyL;
    readonly Dictionary<Baeu, (float amt, bool eol, Vector3 v)> chMat = new Dictionary<Baeu, (float, bool, Vector3)>();
#if MAKCHA_TEST
    public static bool chBotL, chBotR; public static float chBotY;
#endif

    static void DeulGeolgi()
    {
        KalGeolgi(); GalGeolgi();
        Jeonseon.Deutgi[66] = (from, r) => { var b = NamB(r.ReadSByte()); float a = r.ReadByte() / 200f; bool e = r.ReadBoolean(); var v = r.V3(); if (one && b && !one.black) one.MulJeok(b, a, e, v, from); };
        Jeonseon.Deutgi[94] = (from, r) =>
        {
            int id = r.ReadInt32(); float p = r.ReadByte() / 255f, j = r.ReadByte() / 255f, m = r.ReadByte() / 255f; bool on = r.ReadBoolean(); MulMukhim(() => { var o = one ? one.gongDa.Find(x => x.m.id == id) : null; if (o == null || o.dl?.c == null || o.deun == me) return; var c = o.dl.c; if (p > .9f && o.dl.pumpTo <= .9f) Sfx.Play(o.ear, "mulpumd", .22f, 1); if (p < .1f && o.dl.pumpTo >= .1f) Sfx.Play(o.ear, "mulpump", .26f, .95f + .25f * j); o.dl.pumpTo = p; c.jug = j; c.mul = m; o.dl.on = on; });
        };
    }

    // ── 누르는 것 ──
    void DeulSon(float dt) { var o = sonGong; if (o.dl.c) ChSon(o, dt); else if (o.dl.k) KalSon(o, dt); else if (o.dl.b) GalSon(o, dt); }
    void ChSon(Gong1 o, float dt)
    {
        var c = o.dl.c; chF = Time.frameCount; bool l = Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.rightTrigger.isPressed, r = Pad.Ms != null && Pad.Ms.rightButton.isPressed || Pad.Gm != null && Pad.Gm.leftTrigger.isPressed; float dy = r ? Pad.Stroke().y : 0;
#if MAKCHA_TEST
        if (bot) { l = chBotL; r = chBotR; dy = chBotY * dt; }
#endif
        if (Pad.Noki) { StartCoroutine(DnNaeryeo(me, o, me.transform.forward, .2f)); return; } if (Pad.Bag && o.m.juin == "나") { DnNeoki(); return; } if (dnHint != "물총") { dnHint = "물총"; if (o.m.juin == "나") boy.talk.Hint("왼쪽 단추", "쏘기", "오른쪽 당겼다 밀기", "펌프", "Q", "내려놓기", "G", "넣기"); else boy.talk.Hint("왼쪽 단추", "쏘기", "오른쪽 당겼다 밀기", "펌프", "Q", "내려놓기"); }
        chPeom = r; chBang = l && !r; if (chBang) gyNam = .7f; if (!r) return;
        // 펌프. 바람이 찰수록 뻑뻑해서 더 밀어야 함. 끝까지 당겼다가 끝까지 밀어야 한 번
        c.pump = Mathf.Clamp01(c.pump - dy / (.040f * (1 + 1.1f * Mathf.InverseLerp(.55f, 1, c.jug)))); if (!o.dl.dang && c.pump > .92f) { o.dl.dang = true; Sfx.Play(boy.ear, "mulpumd", .34f, Random.Range(.95f, 1.05f)); } else if (o.dl.dang && c.pump < .08f) { o.dl.dang = false; if (c.mul > .02f) c.jug = Mathf.Min(1, c.jug + .11f); Sfx.Play(boy.ear, "mulpump", .40f, .94f + .28f * c.jug); }
    }
    // 수돗가나 대야 곁에서 물 채우기
    readonly List<Vector3> mulJari = new List<Vector3>(); static Material mulM;
    // 놀이터는 수돗가, 상가는 가게 앞 대야. 운동장엔 학교 문 옆에 물 받아 둔 빨간 고무 대야를 놓음
    void MulJariYeolgi()
    {
        mulJari.Clear(); foreach (var s in FindObjectsByType<Sudo>(FindObjectsSortMode.None)) mulJari.Add(s.transform.TransformPoint(new Vector3(-.32f, .20f, .06f))); foreach (var t in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (t.name == "daeya" && t.gameObject.activeInHierarchy) { var b = t.bounds; mulJari.Add(new Vector3(b.center.x, b.min.y + b.size.y * .5f, b.center.z)); }
        if (scene == "Maeul" ? mulJari.Exists(w_ => w_.x < 20) : mulJari.Count > 0 || scene != "Un") return; var q = munDa.Find(m => m.sc == "Gyo") ?? munDa.Find(m => m.sc != "?"); if (q == null) return; var d = Ground(q.at - q.jip); if (d.magnitude < .3f) d = Vector3.forward; d.Normalize(); var y = Vector3.Cross(Vector3.up, d); bool Bin_(Vector3 p) { for (int i = 0; i < 8; i++) if (!Gil.Open(p + Quaternion.Euler(0, i * 45, 0) * Vector3.forward * .45f)) return false; return Gil.Open(p); }
        foreach (float a in new[] { 1.5f, -1.5f, 2.1f, -2.1f, 2.8f, -2.8f, 3.6f, -3.6f }) foreach (float e in new[] { -.4f, 0, .5f, 1 }) { var p = Gil.Near(q.at + y * a + d * e); if (!Bin_(p)) continue; Daeya(p); return; } Note("대야 놓을 데 없음");
    }
    void Daeya(Vector3 p)
    {
        Vector2 V(float a, float b) => new Vector2(a, b); var r = new GameObject("고무 대야").transform; UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(r.gameObject, me.gameObject.scene); r.position = p; Ob("대야", Lathe(new[] { V(.205f, 0), V(.212f, .010f), V(.250f, .150f), V(.262f, .156f), V(.268f, .166f), V(.262f, .176f), V(.250f, .176f), V(.240f, .164f), V(.202f, .018f), V(0, .018f) }, 48), Cm(new Color32(168, 44, 38, 255), .38f), Vector3.zero, Quaternion.identity, Vector3.one, r); if (!mulM) { mulM = new Material(Stuff.One.filmMat); mulM.SetColor("_BaseColor", new Color(.62f, .80f, .88f, .42f)); } Ob("물", Lathe(new[] { V(.232f, 0), V(0, 0) }, 48), mulM, Vector3.up * .128f, Quaternion.identity, Vector3.one, r); var c = r.gameObject.AddComponent<BoxCollider>(); c.size = new Vector3(.44f, .17f, .44f); c.center = Vector3.up * .085f; mulJari.Add(p + Vector3.up * .10f);
    }
    bool ChMulE(Vector3 at)
    {
        var c = sonGong?.dl?.c; if (!c || c.mul > .97f) return false; foreach (var p in mulJari) { if (Ground(p - at).magnitude > 1.15f || Mathf.Abs(p.y - at.y) > 1.2f) continue; boy.talk.Mark(p + Vector3.up * .34f, "E", "물 채우기"); if (Pad.Use) StartCoroutine(ChChaeugi(p)); return true; } return false;
    }
    IEnumerator ChChaeugi(Vector3 p)
    {
        var o = sonGong; var c = o.dl.c; dnGo = true; boy.walk.busy = true; me.folk.speed = 0; var d = Ground(p - me.transform.position); if (d.magnitude > .05f) me.transform.rotation = Quaternion.LookRotation(d); o.won = 1; me.act.Go(Acting.Pick, 3); var a = o.t.position; var q0 = o.t.rotation; var q1 = me.transform.rotation * Quaternion.Euler(8, 0, 0); var to = p + Vector3.up * .22f - me.transform.forward * .12f; yield return Over_(.4f, u => { u = Ease_(u); o.t.SetPositionAndRotation(Vector3.Lerp(a, to, u), Quaternion.Slerp(q0, q1, u)); DnJapgi(me, o, o.t.position, 1); });
        Sfx.Play(boy.ear, "muljul", .42f, .72f); float m0 = c.mul; yield return Over_(Mathf.Lerp(2.1f, .5f, m0), u => { c.mul = Mathf.Lerp(m0, 1, u); o.t.position = to + Vector3.up * .004f * Mathf.Sin(u * 40); DnJapgi(me, o, o.t.position, 1); if (Random.value < Time.deltaTime * 9) Ch.Spray(to + Vector3.up * .05f, Vector3.up * .5f, .5f, 2, .012f, .4f, new Color(.84f, .94f, 1, .85f), true); }); c.mul = 1; Sfx.Play(boy.ear, "tagak", .35f, 1.1f);
        foreach (var g in me.folk.grip) g.w = 0; o.won = 0; o.dl.ws = 0; o.dl.sp = o.t.position; o.dl.sq = o.t.rotation; me.act.Off(); yield return new WaitForSeconds(.15f); boy.walk.busy = false; dnGo = false;
    }

    // ── 매 장, 팔보다 먼저(40) ── 물총을 어깨에서 재서 놓고 두 손 자리를 알려 줌
    public void DeulJase(float dt)
    {
        KalAeJase(dt);
        var o = sonGong; var d = o?.dl; bool ok = dong && me && boy && d != null && o.won <= 0 && !game && !black && o.deun == me && me.isActiveAndEnabled && !Jikjeop; if (!ok) { DeulPul(); return; } if (gyB != me || !gyR) { gyB = me; gyR = Ppyeo_(me, "ArmUL"); gyL = Ppyeo_(me, "ArmUR"); } if (chF < Time.frameCount - 1) chBang = chPeom = false; gyNam -= dt;
        if (!gyOn) { gyOn = true; d.sp = o.t.position; d.sq = o.t.rotation; d.ws = 0; } bool meom = dnGo || boy.walk.busy; if (meom) { if (!chJida) { chJida = true; me.act.reachW = me.act.reachW2 = 0; Jwin.No(me); } GyeoKkeut(dt); return; } if (chJida) { chJida = false; d.sp = o.t.position; d.sq = o.t.rotation; d.ws = 0; }
        d.ws = Mathf.MoveTowards(d.ws, 1, dt * 4.5f); if (d.c) ChJase(o, d, dt); else if (d.k) KalJase(KalOf(me), dt); else if (d.b) GalJase(o, d, dt);
    }
    void GyeoKkeut(float dt) { gyW = Mathf.MoveTowards(gyW, 0, dt * 5); boy.walk.gyeo = false; boy.walk.sokdo = 1; me.folk.bitulW = gyW; GyeoCam(dt); }
    void DeulPul() { if (!gyOn) return; gyOn = chJida = chBang = chPeom = false; gyW = gyNam = 0; if (boy) { boy.walk.gyeo = false; boy.walk.sokdo = 1; GyeoCam(0); } if (!me) return; KalPul(); GalPul(); me.folk.bitulW = 0; me.act.reachW = me.act.reachW2 = 0; Jwin.No(me); }
    // 겨눌 땐 카메라가 오른쪽 어깨 너머로 다가감
    void GyeoCam(float dt) { var c = boy.cam; float e = Ease_(gyW); if (e <= 0) { if (gyCam) { gyCam = false; c.aim = new Vector3(0, 1.05f, 0); c.dist = chDist; } return; } if (!gyCam) { gyCam = true; chDist = c.dist; } var ri = Quaternion.Euler(0, c.yaw, 0) * Vector3.right; gyYeop = Mathf.MoveTowards(gyYeop, Mathf.Max(0, c.Jari(me.transform.position + Vector3.up * 1.12f, ri, gySide) - .14f), dt * 2f); c.aim = new Vector3(0, 1.05f + (.07f + gyUp) * e, 0) + ri * (gyYeop * e); c.dist = Mathf.Lerp(chDist, Mathf.Min(chDist, gyMeol), e); }
    void ChJase(Gong1 o, Deul1 d, float dt)
    {
        var c = d.c; var T = me.transform; var f = me.folk; var w = boy.walk; bool gy = gyNam > 0 && !chPeom; gyW = Mathf.MoveTowards(gyW, gy ? 1 : 0, dt * (gy ? 7 : 3.2f)); float E = Ease_(gyW); float yaw = boy.cam.yaw; Pose ct = boy.cam.Mix > .02f ? new Pose(T.position + Vector3.up * 1.1f - Quaternion.Euler(boy.cam.pitch, yaw, 0) * new Vector3(-.36f, 0, 2.5f), Quaternion.Euler(boy.cam.pitch, yaw, 0)) : new Pose(boy.cam.transform.position, boy.cam.transform.rotation); gyMeol = 2.5f; gySide = .52f; gyUp = 0; w.gyeo = gyW > .05f; w.gyeoY = yaw; w.gyeoB = 30; w.gyeoD = 0; w.sokdo = chPeom ? .72f : .92f; f.bitulW = E; f.bitulH = Mathf.DeltaAngle(T.eulerAngles.y, yaw); f.bitul = Mathf.DeltaAngle(T.eulerAngles.y, yaw + 56); GyeoCam(dt);
        // 화면 한가운데가 가리키는 데로 물이 떨어지게 총구를 그만큼 들어 줌
        var fw = ct.forward; var from = ct.position + fw * (Mathf.Max(0, Vector3.Dot(T.position + Vector3.up - ct.position, fw)) + .45f); var at = from + fw * 11; if (Physics.Raycast(from, fw, out var h, 14, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !h.collider.transform.IsChildOf(T)) at = h.point; var dd = at - c.Chonggu; float x = Mathf.Max(.4f, Ground(dd).magnitude), v = Muljul.Ppareugi(Mathf.Max(c.jug, .05f)) * .96f, disc = v * v * v * v - 9.8f * (9.8f * x * x + 2 * dd.y * v * v), gak = disc >= 0 ? Mathf.Atan((v * v - Mathf.Sqrt(disc)) / (9.8f * x)) * Mathf.Rad2Deg : 45, pit = -Mathf.DeltaAngle(0, ct.rotation.eulerAngles.x); gak = Mathf.Clamp(Mathf.Min(gak, pit + 24), -62, 62);
        var qA = Quaternion.LookRotation(Quaternion.Euler(-gak, Yaw_(Ground(dd)), 0) * Vector3.forward, Vector3.up + ct.right * .10f); gyQ = gyW < .02f ? qA : Quaternion.Slerp(gyQ, qA, 1 - Mathf.Exp(-22 * dt)); f.bitulP = -gak * .35f; var mid = (gyR.position + gyL.position) / 2; var ya = Quaternion.Euler(0, gyQ.eulerAngles.y, 0); var pA = mid + ya * new Vector3(.125f, -.185f, .045f) + gyQ * Vector3.forward * .01f; if (chBang && d.on) pA += Random.insideUnitSphere * .0014f;
        var cq = Quaternion.Euler(0, gyR == null ? 0 : Yaw_(Vector3.Cross(Ground(gyR.position - gyL.position), Vector3.up)), 0); float un = chPeom ? 1 : 0; chTt = Mathf.Lerp(chTt, un, 1 - Mathf.Exp(-9 * dt)); var df = cq * Quaternion.Euler(Mathf.Lerp(-24, -12, chTt), Mathf.Lerp(-64, -52, chTt), 0) * Vector3.forward; var qC = Quaternion.LookRotation(df, Vector3.up + cq * Vector3.forward * .45f); var pC = mid + cq * new Vector3(Mathf.Lerp(.085f, .075f, chTt), -.20f, .165f);
        var q = Quaternion.Slerp(qC, gyQ, E); var p = Vector3.Lerp(pC, pA, E); if (d.ws < 1) { float u = Ease_(d.ws); q = Quaternion.Slerp(d.sq, q, u); p = Vector3.Lerp(d.sp + d.sq * -d.mid, p, u); } o.t.SetPositionAndRotation(p + q * d.mid, q); float g = Mathf.Clamp01(d.ws * 2); var a = me.act; a.reach = p; a.reachW = g; a.reach2 = c.Pump; a.reachW2 = g; Jwin.Jap(me, 0, o.t, -d.mid + new Vector3(0, -.006f, -.002f), new Vector3(0, .97f, .22f), .017f); Jwin.Jap(me, 1, o.t, -d.mid + new Vector3(0, .012f, .189f - ChongMo.Gil * c.pump), Vector3.forward, .020f, false);
        // 바람이랑 물
        d.on = chBang && gyW > .8f && c.mul > 0; c.dang = Mathf.MoveTowards(c.dang, chBang ? 1 : 0, dt * 12); if (d.on) { c.jug = Mathf.Max(0, c.jug - (.055f + .085f * c.jug) * dt); c.mul = Mathf.Max(0, c.mul - (.35f + .65f * c.jug) * dt / 26); } else if (c.mul <= 0) c.jug = Mathf.MoveTowards(c.jug, 0, dt * .8f); if (!chPeom && !d.dang) c.pump = Mathf.MoveTowards(c.pump, 0, dt * 3);
    }

    // ── 매 장, 몸이 다 끝난 다음(100) ──
    public void DeulKkeut(float dt)
    {
        if (!dong || se == null) return; foreach (var o in gongDa)
        {
            var d = o.dl; if (d == null || !o.t) continue; var b = o.deun; if (b && o.won <= 0) { if (d.nu != b) { d.nu = b; d.son = Ppyeo_(b, "HandL"); d.rok = false; } if (b == me) { if (chJida && d.rok) o.t.SetPositionAndRotation(d.son.TransformPoint(d.rp), d.son.rotation * d.rq); else { d.rp = d.son.InverseTransformPoint(o.t.position); d.rq = Quaternion.Inverse(d.son.rotation) * o.t.rotation; d.rok = d.ws >= 1; } } else if (o.namP.HasValue) o.t.SetPositionAndRotation(d.son.TransformPoint(o.namP.Value), d.son.rotation * o.namQ); } else if (!b) { d.nu = null; d.on = false; }
            if (d.k) KalGeurim(o, d, dt); if (d.b) GalGeurim(o, d, dt);
            if (d.c) { if (b && b != me) d.c.pump = Mathf.MoveTowards(d.c.pump, d.pumpTo, dt * 7); d.j.on = d.on && b && o.won <= 0; d.j.saram = b == me ? ChMajeum : null; if (b == me) chSae = o; d.j.T(dt); }
        }
        mulEolT -= dt; chSoT -= dt; if (chMat.Count > 0 && (chSiT -= dt) <= 0) { chSiT = .1f; foreach (var (b, q) in chMat) if (b) { int id = b == me ? Jeonseon.Na : NamId(b); MulJeok(b, q.amt, q.eol, q.v, NaB); if (id >= 0 && MulBo_) Jeonseon.Bonae(66, w => { w.Write((sbyte)id); w.Write((byte)Mathf.Min(255, Mathf.RoundToInt(q.amt * 200))); w.Write(q.eol); w.Sseu(q.v); }); } chMat.Clear(); }
        if (sonGong?.dl?.c is { } c && MulBo_ && (chSoG -= dt) <= 0) { chSoG = 1 / 15f; int id = sonGong.m.id; bool on = sonGong.dl.on; byte B(float x) => (byte)Mathf.RoundToInt(Mathf.Clamp01(x) * 255); Jeonseon.Bonae(94, w => { w.Write(id); w.Write(B(c.pump)); w.Write(B(c.jug)); w.Write(B(c.mul)); w.Write(on); }); }
    }
    Gong1 chSae;
    // 방울 하나가 누구 몸이나 물건에 닿았나
    bool ChMajeum(Vector3 a, Vector3 b, Vector3 v)
    {
        for (int i = 1; i <= 3; i++)
        {
            var c = Vector3.Lerp(a, b, i / 3f); foreach (var s in All) { if (!s || s == me || !s.isActiveAndEnabled) continue; var d = c - s.transform.position; if (d.y < .02f || d.y > 1.38f * Keun(s)) continue; float y = d.y; d.y = 0; if (d.magnitude > (y > .98f ? .175f : .15f)) continue; chMat.TryGetValue(s, out var q); q.amt += 1 / 72f; q.eol |= y > 1.0f && Vector3.Dot(s.transform.forward, v.normalized) < -.3f; q.v = v; chMat[s] = q; if (chSoT <= 0) { chSoT = .13f; Sfx.Play(s.ear, "splash", .16f, Random.Range(1.3f, 1.6f)); } return true; }
            foreach (var o in gongDa) { if (o == chSae || o.deun || o.g == null || !o.g.b || (o.g.P - c).sqrMagnitude > Mathf.Pow(Ban(o) + .05f, 2)) continue; if (MulBo_ && o.m.jansu != Jeonseon.Na && o.jabT <= 0) { MulNota(o); o.jabT = .7f; } o.g.b.WakeUp(); o.g.V += v * (.0035f / Mathf.Max(.03f, GongPan.Of(o.m.k).kg)); return true; }
        }
        return false;
    }
    // 물 맞은 몸. 일 초 남짓 맞으면 흠뻑. 얼굴에 맞으면 눈을 감고 움찔(사 초에 한 번)
    void MulJeok(Baeu b, float amt, bool eol, Vector3 v, int nu)
    {
        var u = UyuMut.Of(b.folk); float was = u.mul; u.mul = Mathf.Min(1, was + amt); u.ssit = true; bool da = was < 1 && u.mul >= 1; if (da) StartCoroutine(Ttukttuk(b)); if (b != me) { if (b.jit && NamId(b) < 0) b.jit.Bump(Ground(v).normalized, .12f); return; } var n = Ground(v).normalized; if (me.jit) me.jit.Bump(n, .14f);
        if (eol && mulEolT <= 0) { mulEolT = 4; NamEol(1, .8f); if (!dnGo && me.jit && sonGong == null) me.jit.Play("움찔"); } if (!da) return; JjokTeol(); Sfx.Play(boy.ear, "splash", .5f, .9f); if (!eol) NamEol(3, 1.2f); DnMalhae(me, Malssi.Get("나", "물맞음", "Dongne"), 3);
    }

    // 놀이 모음에서 하나만 켰을 때. 칼은 덕배랑 붙고, 물총은 깡통이랑 공을 놓아두고, 비행기는 빈 운동장. 주머니에 넣으면 끝
    IEnumerator DeulN(int k)
    {
        NamBiugi(); DnSijak(); onS = ""; gaS = null; yield return DnYeolgi("Un", ""); if (!boy) yield break; var g = StartCoroutine(DnGori()); yield return new WaitForSeconds(.8f); Purse.Give(k, 1); DnDeulgi(k); var at = me.transform.position; var f = Quaternion.Euler(0, boy.cam.yaw, 0) * Vector3.forward; var r = Vector3.Cross(Vector3.up, f); Gong1 na = sonGong;
        if (k == DeulMo.Kal) { var p = at + f * 2.4f; Come(new[] { "덕배", $"{p.x:0.00}", $"{p.z:0.00}", $"{Yaw_(-f):0}" }); yield return null; var b = Find("덕배"); if (b) KalDeulligi(b); }
        if (k == DeulMo.Chong) for (int i = 0; i < 5; i++) { var p = Gil.Near(at + f * (3.2f + i % 2 * 1.3f) + r * (i - 2) * 1.1f); DnNoki(se.Neoki(i % 2 == 0 ? 33 : 8, scene, p + Vector3.up * .2f, "")); }
        for (float t = 0; na != null && gongDa.Contains(na) && dong; t += Time.deltaTime) { if (bot) { if (t > 16) break; if (k == DeulMo.Kal && t % 2 < Time.deltaTime) BotKal((int)(t / 2) % 3); } yield return null; } yield return new WaitForSeconds(.3f); kalAe.Clear(); StopCoroutine(g); yield return Fade(true, .3f); DnDamgi(); DnKkeum(); Ttaro(true);
    }
    static void BotKal(int d)
    {
#if MAKCHA_TEST
        kalBotB = d;
#endif
    }
#if MAKCHA_TEST
    // 물총 시험. 혼자 들고 여러 쪽에서 찍기. 두 창이면 방장이 손님을 쏨
    IEnumerator DeulSiheom()
    {
        yield return new WaitForSeconds(1.5f); if (Jikjeop) DnBom(false); int na = NaB; if (na > 0) { for (float t = 0; t < 30; t += Time.deltaTime) { IyTest.Keys(t % 6 < 2 ? UnityEngine.InputSystem.Key.A : UnityEngine.InputSystem.Key.LeftAlt); boy.cam.yaw = t * 20; if (Mathf.Repeat(t, 2) < Time.deltaTime) Note($"젖음 {(me.folk.GetComponent<UyuMut>() ? me.folk.GetComponent<UyuMut>().mul : 0):0.00}"); yield return null; } IyTest.Keys(); yield break; }
        DnDeulgi(DeulMo.Chong); yield return new WaitForSeconds(.6f); var o = sonGong; var c = o.dl.c; c.jug = .2f; void Bon(float y, float p = 8, float far = 1.5f) { var r = Quaternion.Euler(p, me.transform.eulerAngles.y + y, 0); var at = me.transform.position + Vector3.up * .78f; boy.cam.shot = new Pose(at + r * Vector3.back * far, r); boy.cam.shotFov = 42; boy.cam.shooting = true; }
        float cy = boy.cam.yaw; var ks = new[] { UnityEngine.InputSystem.Key.LeftAlt, UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.D, UnityEngine.InputSystem.Key.S, UnityEngine.InputSystem.Key.A }; int mode = dongW == "" ? 0 : int.Parse(dongW);
        if (mode == 0) { foreach (float y in new[] { 180f }) for (float t = 0; t < .5f; t += Time.deltaTime) { Bon(y); yield return null; } chBotR = true; for (float t = 0; t < 4; t += Time.deltaTime) { chBotY = Mathf.Repeat(t, .5f) < .25f ? -.24f : .24f; Bon(t < 2 ? 150 : 230); yield return null; } chBotR = false; Note($"펌프 다음 바람 {c.jug:0.00}"); c.jug = 1; chBotL = true; foreach (float y in new[] { 180f, 140, 220, 90, 270, 0 }) for (float t = 0; t < .9f; t += Time.deltaTime) { Bon(y); yield return null; } chBotL = false; boy.cam.shooting = false; }
        if (mode == 1) { c.jug = 1; chBotL = true; c.mul = 1; for (int i = 0; i < ks.Length; i++) for (float t = 0; t < 1.8f; t += Time.deltaTime) { c.jug = 1; if (i > 0) IyTest.Keys(ks[i]); Bon(t < .9f ? 180 : 90, 10, 2); yield return null; } IyTest.Keys(); chBotL = false; boy.cam.shooting = false; }
        if (mode == 2) { c.jug = 1; for (float t = 0; t < 12; t += Time.deltaTime) { chBotL = t > 1 && t % 4 < 3; boy.cam.pitch = Mathf.Lerp(20, -12, t / 12); boy.cam.yaw = cy + t * 12; yield return null; } chBotL = false; }
        if (mode == 4) { foreach (var p in mulJari) Note($"물 {p}"); if (mulJari.Count == 0) { Note("물 없음"); yield break; } var mp = mulJari[0]; var wd = Gil.Near(mp + Ground(me.transform.position - mp).normalized * .7f); c.mul = .1f; me.Put(wd, Yaw_(Ground(mp - wd))); boy.cam.yaw = Yaw_(Ground(mp - wd)) + 40; yield return new WaitForSeconds(1); StartCoroutine(ChChaeugi(mp)); yield return new WaitForSeconds(3.2f); Note($"채움 {c.mul:0.00}"); c.mul = .4f; DnNeoki(); yield return new WaitForSeconds(1); DnDeulgi(DeulMo.Chong); yield return new WaitForSeconds(.5f); Note($"넣었다 꺼냄 {sonGong.dl.c.mul:0.00}"); StartCoroutine(DnBeolleong(me.transform.forward)); yield return new WaitForSeconds(2.5f); o = gongDa.Find(x => x.dl?.c); Note($"떨굼 {(o.deun ? "손에 있음" : "바닥")} {Ground(o.t.position - me.transform.position).magnitude:0.00}m"); if (o.g != null) { me.Put(Gil.Near(o.g.P - me.transform.forward * .5f), me.transform.eulerAngles.y); yield return DnJup(me, o); yield return new WaitForSeconds(.8f); Note($"주움 {sonGong == o}"); } yield return new WaitForSeconds(1); if (sonGong == null) yield break; c = sonGong.dl.c; }
        if (mode == 3) { Baeu b = null; for (float t = 0; t < 30; t += Time.deltaTime) { b = null; foreach (var n in nam.Values) if (n.b) b = n.b; if (b) { var d = b.transform.position + Vector3.up * .8f - boy.cam.transform.position; boy.cam.yaw = Yaw_(Ground(d)) + 3; boy.cam.pitch = Mathf.Atan2(-d.y, Ground(d).magnitude) * Mathf.Rad2Deg; chBotL = t % 6 > 2; chBotR = t % 6 < 1.9f; chBotY = Mathf.Repeat(t, .5f) < .25f ? -.24f : .24f; } yield return null; } chBotL = chBotR = false; }
        yield return new WaitForSeconds(1); Note($"물총 끝 바람 {c.jug:0.00} 물 {c.mul:0.00}"); yield return DnNaeryeo(me, o, me.transform.forward, .2f); yield return new WaitForSeconds(2); Note($"내려놓음 {o.t.position.y - Here_:0.000} 위쪽 {(o.t.rotation * Vector3.up).y:0.00}");
    }
#endif
}
// 드는 것의 손 자리. 40번에 물건을 놓으면 팔(Acting 50, Jwin 60)이 따라가고, 100번에 다 끝난 자리를 적거나 친구 손에 붙임
[DefaultExecutionOrder(40)] public class DeulAp : MonoBehaviour { void LateUpdate() { if (Iyagi.one) Iyagi.one.DeulJase(Mathf.Min(Time.deltaTime, .05f)); } }
[DefaultExecutionOrder(100)] public class DeulDwi : MonoBehaviour { void LateUpdate() { if (Iyagi.one) Iyagi.one.DeulKkeut(Mathf.Min(Time.deltaTime, .05f)); } }
#endif
