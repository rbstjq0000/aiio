#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 군대놀이 매 장. 내 조작이랑 눈(카메라), 몸 자세, 혼자 켜는 판. 나머지는 DongGun.cs
public partial class Iyagi
{
    public static bool gunSam; public static float gunSamY = 130, gunSamP = 12, gunSamD; public static int gunJaG = -1, gunSamN;      // 시험. 3인칭으로 보기, 보는 쪽, 자세 못 박기
    public static int gunSonK;      // 시험. 1이면 진짜 자판이랑 마우스로
    void GunT(Han h, float dt)
    {
        Pad.bagMak = h.Na != null && h.dan is 1 or 2;
        if (h.Na == null || h.dan is 0 or 9) { if (gunUp && h.Na == null) GunChiwo(); return; } if (!gunUp) { if (h.dan == 3) return; GunChaerim(h); } foreach (var q in h.g) if (GunOf(q.id) == null) gunDa.Add(new Gun1 { id = q.id, pyeon = q.pyeon, bot = gunBot.ContainsKey(q.id) }); for (int i = gunDa.Count - 1; i >= 0; i--) if (h.Of(gunDa[i].id) == null) { var g = gunDa[i]; if (g.ba) Destroy(g.ba.gameObject); if (g.mo) Destroy(g.mo.gameObject); gunDa.RemoveAt(i); } foreach (var s in gunDa) GunJjak(s);
        var cam = boy.cam.GetComponent<Camera>(); gunHa.T(dt, h.dan == 2 ? 1 : 0, cam); gunBul.T(cam, dt); GunSori.Buk(h.dan == 2 && !gunKk ? h.t < 41 ? .52f : .34f : 0, h.t < 41 ? 1.14f : 1, dt); if (h.dan == 2 && !gunKk) { if (!gunMyeo) { gunMyeo = true; GunMal(GunNa, "시작", 1); gunHa.Pyeondae(3, true); } } else gunMyeo = false; if (h.dan == 2 && h.t < 41 && h.t + dt >= 41 && !gunKk) { gunHa.Pyeondae(4, true); } if (gunKk) { foreach (var s in gunDa) s.mo?.T(dt); return; }
        var na = GunNa; if (na == null || !na.b) return; if (!na.juk && !gunFp && !black && !gunSam && (h.dan == 2 || !eyeBusy)) GunNun(true); if (gunSam) { boy.cam.yaw = gunYaw + gunSamY; boy.cam.pitch = gunSamP; } if (h.dan == 2 && h.Jang) { GunJang(h, dt); if (h.dan != 2) return; }
        // 솔방울이랑 포탄
        gunSolA = Mathf.Max(0, gunSolA - dt); for (int i = gunSol.Count - 1; i >= 0; i--) { var (k, by) = gunSol[i]; k.Step(dt); k.Geurim(); if (k.t > GunRule.SolT && (by == NaB || gunBot.ContainsKey(by)) || k.t > GunRule.SolT + 1.5f) { var p = k.p; if (k.t3) Destroy(k.t3.gameObject); gunSol.RemoveAt(i); if (by == NaB) Jeonseon.Bonae(102, w => w.Sseu(p)); GunPung(p, by, 1); if (gunKk || h.dan != 2) return; } } for (int i = gunPo.Count - 1; i >= 0; i--) { var (p, t, k) = gunPo[i]; t += dt; gunPo[i] = (p, t, k); float u = t / GunRule.PoT; var at = p + new Vector3(22, 74, 9) * (1 - u); k.SetPositionAndRotation(at, Quaternion.LookRotation(new Vector3(-22, -74, -9))); gunBul.Geuneul(p, u); if (u >= 1) { Destroy(k.gameObject); gunPo.RemoveAt(i); GunPung(p, 255, 1.7f); if (gunKk || h.dan != 2) return; } }
        foreach (var s in gunDa)
        {
            s.mo?.T(dt); if (!s.b) continue; s.ssonT += dt; s.dolT += dt; s.jugT += s.juk ? dt : 0; bool nae = s.b == me || s.bot; if (!nae) { if (s.pyeon == na.pyeon) GunPyo(s, na); continue; } s.boho = Mathf.Max(0, s.boho - dt); s.yeol = Mathf.Max(0, s.yeol - dt * (s.ssonT > .16f ? 2.6f : .7f)); if (s.dolT > 5 && !s.juk) s.che = Mathf.Min(GunRule.Che, s.che + dt * 24);
            var f = s.b.folk; if (s.juk) { f.ko = "Death01"; f.koR = true; f.koU = Mathf.Min(s.jugT * 1.25f, 2.36f); f.koW = 1; f.koS = .07f; f.speed = 0; f.crouch = 0; f.eop = Mathf.MoveTowards(f.eop, 0, dt * 6); f.gide = 0; if (s.bot) s.b.Face(s.jugT is > 2.7f and < 3.5f ? 5 : 1); else if (s.b == me) me.Face(1); if (h.dan == 2 && s.jugT > GunRule.Nuwo) GunDasi(s); } else if (f.koR) { f.koW = Mathf.MoveTowards(f.koW, 0, dt * 4.5f); if (f.koW <= 0) { f.koR = false; f.ko = ""; } }
            if (s.jang >= 0 && !s.juk) { float was = s.jang; s.jang += dt / GunRule.Jang; if (was < .18f && s.jang >= .18f) GunSori.Na("ttok", s.b == me ? null : s.b.transform.position, .5f, 1, 20); if (was < .60f && s.jang >= .60f) GunSori.Na("cheolkeok", s.b == me ? null : s.b.transform.position, .55f, 1, 20); if (s.jang >= 1) { s.jang = -1; s.tan = GunRule.Tan; } } if (s.pyeon == na.pyeon && s != na) GunPyo(s, na);
        }
        if (h.dan == 2) foreach (var s in gunDa) if (s.ae != null && s.b && !s.juk) GunAeT(s, dt, h); else if (s.ae != null && s.juk && !s.ugim && s.bot && s.jugT is > .55f and < .8f && Random.value < dt * (s.who == "덕배" ? 40 : s.who is "보라" or "철민" ? 3 : 1.2f)) GunUgigi(s);
        if (h.dan == 1) foreach (var s in gunDa) if (s.bot) s.b.folk.speed = 0; GunJojak(h, na, dt); if (gunKk) return; GunSangtae(na, dt);
    }
    bool eyeBusy => !free && !dnGo;
    // 우리 편 이름. 쓰러졌으면 살려 달라고
    void GunPyo(Gun1 s, Gun1 na) { if (!s.b || !s.b.head) return; if (s.juk) { if (s.jugT > .9f) boy.talk.Pyo(s.b.transform.position + Vector3.up * .62f, GunI(s) + " 살리기"); } else boy.talk.Pyo(s.b.head.position + Vector3.up * .52f, GunI(s), true); }

    void GunJojak(Han h, Gun1 s, float dt)
    {
        var w = boy.walk; bool ok = h.dan == 2 && !black; var ms = Pad.Ms; var kb = Pad.Kb; var gm = Pad.Gm; bool L = false, LP = false, R = false, sh = false, kC = false, kZ = false, kR = false, kG = false, kGn = false, kF = false, kFP = false; float gi = 0; if (s.ae == null) { if (ms != null) { L = ms.leftButton.isPressed; LP = ms.leftButton.wasPressedThisFrame; R = ms.rightButton.isPressed; } if (kb != null) { sh = kb.leftShiftKey.isPressed; kC = kb.cKey.wasPressedThisFrame || kb.leftCtrlKey.wasPressedThisFrame; kZ = kb.zKey.wasPressedThisFrame; kR = kb.rKey.wasPressedThisFrame; kG = kb.gKey.isPressed; kGn = kb.gKey.wasPressedThisFrame; kF = kb.fKey.isPressed; kFP = kb.fKey.wasPressedThisFrame; gi = (kb.eKey.isPressed ? 1 : 0) - (kb.qKey.isPressed ? 1 : 0); if (kb.spaceKey.wasPressedThisFrame && s.ja > 0) { s.ja = 0; } } if (gm != null) { L |= gm.rightTrigger.isPressed; LP |= gm.rightTrigger.wasPressedThisFrame; R |= gm.leftTrigger.isPressed; sh |= gm.leftStickButton.isPressed; kC |= gm.buttonEast.wasPressedThisFrame; kR |= gm.buttonWest.wasPressedThisFrame; kG |= gm.rightShoulder.isPressed; kGn |= gm.rightShoulder.wasPressedThisFrame; kF |= gm.buttonNorth.isPressed; kFP |= gm.buttonNorth.wasPressedThisFrame; } }
        // 둘러보기. 확대한 만큼 천천히
        if (gunFp && s.ae == null && !black) { var l = Pad.Look(Real.Dt) * Mathf.Lerp(1, .72f, gunSon?.Gyeo ?? 0); gunYaw += l.x; gunPitch = Mathf.Clamp(gunPitch + l.y, -80, 78); gunTw = Mathf.Max(0, gunTw - Mathf.Max(0, l.y)); } s.yaw = gunYaw; s.pitch = gunPitch; boy.cam.yaw = gunYaw; if (gunFp) boy.cam.pitch = Mathf.Clamp(gunPitch, -26, 60);
        if (s.juk)
        {
            w.busy = true; if (s.jugT > .75f && gunFp) { GunNun(false); boy.cam.pitch = 26; } if (!s.ugim && s.jugT < GunRule.UgiT && ok) { boy.talk.Mark(boy.cam.transform.position + boy.cam.transform.forward * 2 - boy.cam.transform.up * .3f, "F", "안 맞았거든?"); if (kFP) { GunUgigi(s); return; } } DnKeys(); return;
        }
        if (!ok) { w.walkSpeed = w.runSpeed = 0; w.gyeo = true; w.gyeoY = gunYaw; s.gyeo = s.ttwi = false; return; } if (s.ae != null) return; w.busy = false;
        var mv = Pad.Move; bool gad = mv.magnitude > .2f; if (kC) s.ja = s.ja == 1 ? 0 : 1; if (kZ) s.ja = s.ja == 2 ? 0 : 2; s.ttwi = sh && gad && mv.y > .3f && !R && !L && s.deon <= 0; if (s.ttwi && s.ja > 0) s.ja = 0; s.gyeo = R && s.jang < 0 && s.deon <= 0 && s.ireu <= 0 && !s.ttwi;
        // 친구 살리기
        Gun1 nu = null; float nd = 1.45f; foreach (var t in gunDa) if (t != s && t.pyeon == s.pyeon && t.juk && t.b && t.jugT > .9f) { float d = Ground(t.b.transform.position - me.transform.position).magnitude; if (d < nd) { nd = d; nu = t; } } if (nu != null) { boy.talk.Mark(nu.b.transform.position + Vector3.up * .45f, "F", "살리기"); if (kF) { s.ireu += dt; s.gyeo = s.ttwi = false; if (s.ireu > GunRule.Ireu) { s.ireu = 0; int id = nu.id; Jeonseon.Bonae(104, q => q.Write((byte)id)); GunSallim(NaB, id); GunMal(s, "살림", 1); } } else s.ireu = 0; } else s.ireu = 0;
        float v = GunRule.Ppal(s.ttwi, s.ja == 1, s.ja == 2, s.gyeo) * (s.ireu > 0 ? .1f : 1); w.walkSpeed = w.runSpeed = v; w.sokdo = 1; w.gyeo = !s.ttwi; w.gyeoY = gunYaw; w.gyeoB = s.ja == 2 ? 0 : 30; w.gyeoD = 0;
        // 내다보기. Q E가 먼저고, 겨눴는데 코앞이 막혔으면 트인 쪽으로 알아서
        if (gi == 0 && s.gyeo && s.ja < 2) gi = GunNaeda(me.transform.position + Vector3.up * gunNun, gunYaw, gunPitch, s.gideTo); if (s.ttwi || s.ja == 2) gi = 0; s.gideTo = gi;
        // 장전, 솔방울
        if (s.jang < 0 && s.deon <= 0 && s.ireu <= 0) { if (kR && s.tan < GunRule.Tan || s.tan <= 0 && s.ssonT > .28f) { s.jang = 0; if (s.tan <= 0) GunMal(s, "장전", .4f); } else if (kGn && s.sol > 0) { s.deon = .01f; s.ttwi = false; } }
        if (s.deon > 0) { s.deon = s.deon < 1 ? Mathf.Min(1, s.deon + dt * 4.5f) : s.deon; if (s.deon >= 1 && (s.deon > 1 || !kG)) { float was = s.deon; s.deon += dt * 2.6f; if (was < 1.22f && s.deon >= 1.22f) { s.sol--; var q = Quaternion.Euler(gunPitch - 13, gunYaw, 0); var p = boy.cam.transform.position + q * new Vector3(-.10f, .02f, .34f); var vv = q * Vector3.forward * GunRule.SolV + me.transform.InverseTransformDirection(Vector3.zero) + w.vel * .6f; Jeonseon.Bonae(101, x => { x.Sseu(p); x.Sseu(vv); }); GunDeonjim(NaB, p, vv); GunSori.Na("hwik", null, .4f); GunMal(s, "솔방울", .8f); } if (s.deon >= 2) s.deon = 0; } }
        gunSsoL = L && !s.ttwi; if (LP && s.tan <= 0 && s.jang < 0) GunSori.Na("ttok", null, .4f, 1.4f); DnKeys("R", "장전", "G", "솔방울", "C", "앉기", "Z", "엎드리기", "Q E", "내다보기");
    }
    bool gunSsoL; int gunYeon;
    static float GunNaeda(Vector3 o, float yaw, float pitch, float was)
    {
        var q = Quaternion.Euler(pitch * .5f, yaw, 0); var f = q * Vector3.forward; var r = Quaternion.Euler(0, yaw, 0) * Vector3.right; if (!GunMap(o, f, 1.35f, out _)) return 0; float Teum(float k) { if (GunMap(o, r * k, GunRule.Gide + .14f, out _)) return 0; return GunMap(o + r * (k * GunRule.Gide), f, 9, out var h) ? h.distance : 9; } float a = Teum(1), b = Teum(-1); if (was > 0) a += 2; if (was < 0) b += 2; return Mathf.Max(a, b) < 2.4f ? 0 : a >= b ? 1 : -1;
    }

    // ── 자세(40) ── 어깨 사이에서 총 자리를 정하고 손이 따라감
    public void GunJase(float dt) { if (!gunUp || gunKk || dt <= 0) return; foreach (var s in gunDa) if (s.b && s.mo && (s.b == me || s.bot) && !(s.b == me && Jikjeop)) GunJase1(s, dt); }
    public static Vector3 gunHip = new Vector3(.118f, -.175f, .070f), gunEok = new Vector3(.072f, -.030f, .115f), gunEop = new Vector3(.050f, .030f, .190f);
    void GunJase1(Gun1 s, float dt)
    {
        var b = s.b; var f = b.folk; var a = b.act; var T = b.transform; if (s.juk) { s.w = 0; a.reachW = Mathf.MoveTowards(a.reachW, 0, dt * 9); a.reachW2 = Mathf.MoveTowards(a.reachW2, 0, dt * 9); Jwin.No(b); f.bitulW = Mathf.MoveTowards(f.bitulW, 0, dt * 6); return; }
        s.w = Mathf.MoveTowards(s.w, 1, dt * 4); s.gW = Mathf.MoveTowards(s.gW, s.ttwi ? 0 : 1, dt * 6); s.aW = Mathf.MoveTowards(s.aW, s.gyeo || s.ssonT < .5f ? 1 : 0, dt * 7); s.gide = Mathf.MoveTowards(s.gide, s.gideTo, dt * 5.5f); f.jjoR = true; f.crouch = Mathf.MoveTowards(f.crouch, s.ja == 1 ? .5f : 0, dt * 2.6f); f.eop = Mathf.MoveTowards(f.eop, s.ja == 2 ? 1 : 0, dt * 2.3f); f.gide = s.gide; float E = Ease_(s.gW), A = Ease_(s.aW), P = Ease_(f.eop), y = T.eulerAngles.y;
        f.bitulW = E * (1 - P) * s.w; f.bitulH = Mathf.DeltaAngle(y, s.yaw); f.bitul = Mathf.DeltaAngle(y, s.yaw + 52); f.bitulP = s.pitch * .5f; var mid = (s.eR.position + s.eL.position) / 2; var gq = Quaternion.LookRotation(Quaternion.Euler(s.pitch, s.yaw, 0) * Vector3.forward, Vector3.up + Quaternion.Euler(0, s.yaw, 0) * Vector3.right * .06f); var ya = Quaternion.Euler(0, s.yaw, 0); var o = Vector3.Lerp(Vector3.Lerp(gunHip, gunEok, A), gunEop, P); var pA = mid + ya * new Vector3(o.x, 0, 0) + Quaternion.Slerp(ya, gq, .75f) * new Vector3(0, o.y, o.z); float kick = Mathf.Clamp01(1 - s.ssonT / .09f); pA -= gq * Vector3.forward * (.022f * kick);
        // 뛸 땐 가슴 앞에 비껴 듦
        var cq = Quaternion.Euler(0, Yaw_(Vector3.Cross(Ground(s.eR.position - s.eL.position), Vector3.up)), 0); var qC = Quaternion.LookRotation(cq * Quaternion.Euler(-26, -62, 0) * Vector3.forward, Vector3.up + cq * Vector3.forward * .4f); var pC = mid + cq * new Vector3(.088f, -.205f, .150f); var q = Quaternion.Slerp(qC, gq, E); var p = Vector3.Lerp(pC, pA, E); if (s.jang >= 0) { float j = Ease_(Mathf.Clamp01(s.jang * 6)) * Ease_(Mathf.Clamp01((1 - s.jang) * 6)); q *= Quaternion.Euler(-16 * j, 0, 24 * j); p += cq * new Vector3(-.01f, -.03f, .02f) * j; }
        s.mo.t.SetPositionAndRotation(p, q); float g = Mathf.Clamp01(s.w * 2.5f); a.reach = p; a.reachW = g; Jwin.Jap(b, 0, s.mo.t, new Vector3(0, -.012f, -.004f), new Vector3(0, .96f, .28f), .018f); var L = s.mo.t.TransformPoint(GunMo.Oen); bool on = true; if (s.jang >= 0) { var tp = s.mo.t.TransformPoint(GunMo.Tanchang + Vector3.down * .05f); var hp = s.hips.position + cq * new Vector3(-.13f, .02f, .10f); float u = s.jang; L = u < .18f ? Vector3.Lerp(L, tp, Ease_(u / .18f)) : u < .38f ? Vector3.Lerp(tp, hp, Ease_((u - .18f) / .2f)) : u < .60f ? Vector3.Lerp(hp, tp, Ease_((u - .38f) / .22f)) : u < .8f ? tp : Vector3.Lerp(tp, L, Ease_((u - .8f) / .2f)); on = u > .97f; s.mo.tan.gameObject.SetActive(u < .18f || u > .58f); } else if (!s.mo.tan.gameObject.activeSelf) s.mo.tan.gameObject.SetActive(true);
        if (s.deon > 0) { on = false; var hd = b.head ? b.head.position : mid; var h0 = hd + ya * new Vector3(-.24f, .07f, -.07f); var h1 = hd + ya * new Vector3(-.13f, .06f, .36f); L = s.deon < 1 ? Vector3.Lerp(L, h0, Ease_(s.deon)) : s.deon < 1.3f ? Vector3.Lerp(h0, h1, Ease_((s.deon - 1) / .3f)) : Vector3.Lerp(h1, L, Ease_((s.deon - 1.3f) / .7f)); Momjit.Crisp(b, 1); } else if (s.ireu > 0) { on = false; L = mid + ya * new Vector3(-.06f, -.36f - .05f * Mathf.Abs(Mathf.Sin(s.ireu * 15)), .30f); } a.reach2 = L; a.reachW2 = g; if (on) Jwin.Jap(b, 1, s.mo.t, GunMo.Oen, Vector3.forward, .020f, false); else Jwin.No(b, 1);
    }

    // ── 몸이 다 끝난 다음(101) ── 카메라, 내 손, 쏘기
    public void GunKkeut(float dt)
    {
        if (!gunUp) return; foreach (var s in gunDa) if (s.b && s.ba) s.b.folk.Bagaji(s.ba.position, s.ba.up, s.ba.lossyScale.x * .1165f); foreach (var s in gunDa) if (s.b && s.mo && s.son && !s.mo.Nak) { if (s.b == me || s.bot) { s.nP = s.son.InverseTransformPoint(s.mo.t.position); s.nQ = Quaternion.Inverse(s.son.rotation) * s.mo.t.rotation; } else if (s.nOk) s.mo.t.SetPositionAndRotation(s.son.TransformPoint(s.nP), s.son.rotation * s.nQ); } var na = GunNa; var h = han; if (na == null || !na.b || h == null || gunKk) return; var cam = boy.cam.GetComponent<Camera>(); var ct = cam.transform; if (gunSam && gunSamD > 0) { var gs = gunSamN > 0 && GunOf(gunSamN) is { b: not null } x ? x : na; var gq = Quaternion.Euler(gunSamP, gs.yaw + gunSamY, 0); var gp = gs.b.transform.position + Vector3.up * (gs.juk || gs.ja == 2 ? .3f : gs.ja == 1 ? .55f : .78f); ct.SetPositionAndRotation(gp - gq * Vector3.forward * gunSamD, gq); cam.nearClipPlane = .05f; }
        float gy = gunSon?.Gyeo ?? 0; float v = boy.walk.busy && na.ae == null ? 0 : na.ae != null ? na.v.magnitude : boy.walk.vel.magnitude; if (gunFp)
        {
            boy.cam.enabled = false; float to = na.juk ? .20f : na.ja == 2 ? GunRule.NunE : na.ja == 1 ? GunRule.NunJ : GunRule.NunS; gunNun = na.juk ? Mathf.MoveTowards(gunNun, to, dt * Mathf.Lerp(1.2f, 4.5f, na.jugT * 2)) : Mathf.Lerp(gunNun, to, 1 - Mathf.Exp(-10 * dt)); gunGi = Mathf.MoveTowards(gunGi, na.gideTo, dt * 5.5f); float gk = Mathf.Sign(gunGi) * Ease_(Mathf.Abs(gunGi)); gunRoll = Mathf.Lerp(gunRoll, 0, 1 - Mathf.Exp(-7 * dt)); gunSH = Mathf.MoveTowards(gunSH, 0, dt * (1.2f + gunSH * 2.4f)); gunIT += v * dt; float bob = Mathf.Clamp01(v / 2.4f) * (1 - .8f * gy) * (na.ttwi ? 1.5f : .8f);
            var ro = Quaternion.Euler(gunPitch, gunYaw, 0); var ya = Quaternion.Euler(0, gunYaw, 0); var p = me.transform.position + Vector3.up * (gunNun - .03f * Mathf.Abs(gk)) + ya * new Vector3(GunRule.Gide * gk, 0, na.ja == 2 ? .20f : .05f); p += Vector3.up * (.014f * bob * Mathf.Sin(gunIT * 5.6f)) + ya * Vector3.right * (.009f * bob * Mathf.Sin(gunIT * 2.8f)); if (GunMap(me.transform.position + Vector3.up * gunNun, (p - me.transform.position - Vector3.up * gunNun).normalized, (p - me.transform.position - Vector3.up * gunNun).magnitude + .10f, out var hh)) p = Vector3.MoveTowards(p, me.transform.position + Vector3.up * gunNun, .10f + GunRule.Gide - Mathf.Min(hh.distance, GunRule.Gide)); float sh = gunSH * gunSH; ro *= Quaternion.Euler((Mathf.PerlinNoise(Time.time * 19, 0) - .5f) * 3.4f * sh, (Mathf.PerlinNoise(0, Time.time * 19) - .5f) * 3.4f * sh, (Mathf.PerlinNoise(7, Time.time * 15) - .5f) * 3 * sh - 7.5f * gk + gunRoll); if (na.juk) { float u = Ease_(Mathf.Clamp01(na.jugT / .6f)); ro *= Quaternion.Euler(-34 * u, 0, 38 * u); }
            ct.SetPositionAndRotation(p, ro); cam.fieldOfView = Mathf.Lerp(62 + (na.ttwi ? 4 : 0), 47, Ease_(gy)) * 1; if (!na.juk) { if (GunSon.gap != null) { na.gyeo = gunBonG; na.jang = gunBonJ; na.deon = gunBonD; na.ireu = gunBonI; na.ttwi = gunBonW; } gunSon.T(dt, gunYaw, gunPitch, v, na.gyeo, na.ttwi, na.ja > 0, na.jang, na.deon, na.ireu, 0); if (h.dan == 2) GunNaSso(na, v, dt, ct); } else gunSon.Bogi(false); if (!na.juk && gunMyeoB != gunFp) gunSon.Bogi(true); gunMyeoB = gunFp && !na.juk;
        }
        else gunMyeoB = false; float peo = GunRule.Peojim(na.gyeo, na.ja == 1, na.ja == 2, v, na.yeol); string n = na.juk && na.jugT > GunRule.UgiT + .3f ? Mathf.CeilToInt(Mathf.Max(.01f, GunRule.Nuwo - na.jugT)).ToString() : ""; gunHwa?.T(dt, gunFp && !na.juk && h.dan == 2, Mathf.Tan(peo * Mathf.Deg2Rad) / Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) * 540, Mathf.Max(gy, na.ttwi ? 1 : 0), na.tan, na.sol, na.juk ? .6f : Mathf.Clamp01(1 - na.che / 64), n, na.jang >= 0);
        // 쏘면 튄 만큼 반쯤 돌아옴
        if (gunTw > 0 && na.ssonT > .09f) { float k = Mathf.Min(gunTw, dt * (2 + gunTw * 7)); gunTw -= k; gunPitch += k; }
    }
    bool gunMyeoB;
    void GunNaSso(Gun1 s, float v, float dt, Transform ct)
    {
        bool nul = s.ae != null ? s.ae.sso : gunSsoL; if (!nul) { if (s.ssonT > .2f) gunYeon = 0; return; } if (s.ssonT < GunRule.Gan || s.jang >= 0 || s.deon > 0 || s.ireu > 0 || s.tan <= 0 || s.juk) return; s.tan--; float p = GunRule.Peojim(s.gyeo, s.ja == 1, s.ja == 2, v, s.yeol); if (gunYeon == 0 && v < .4f) p *= .35f; var r = Random.insideUnitCircle * p; var d = ct.rotation * Quaternion.Euler(r.y, r.x, 0) * Vector3.forward; GunSso(s, ct.position, d, gunSon.Chonggu); if (gunKk) return; var t = GunRule.Twim(gunYeon++, s.gyeo, s.ja > 0); gunPitch = Mathf.Max(-80, gunPitch - t.y); gunYaw += t.x; gunTw += t.y * .55f; s.yeol = Mathf.Min(1, s.yeol + .17f); gunSon.Ssom(s.gyeo); gunSH = Mathf.Max(gunSH, .16f);
    }

    // ── 혼자 켜기 ── 놀이 모음에서. 넷씩 나눠 컴퓨터 친구들이랑
    public static int gunSu = 8; static readonly string[] gunAedeul = { "덕배", "현우", "동수", "지혜", "덕순", "철민", "유나" };
    IEnumerator GunN()
    {
        NamBiugi(); DnSijak(); onS = ""; gaS = null; dnGal = "Dan"; yield return DnYeolgi("Maeul", ""); if (!boy) yield break; var g = StartCoroutine(DnGori()); gunBot.Clear(); foreach (var n in npcDa) if (n.b) { Off(n.b); n.b = null; } var h = new Han { jangso = "Danji", jang = NaB, n = TteN.Gun, at = GunGaun("Danji") }; h.g.Add(new Gi { id = NaB }); int su = Mathf.Clamp(gunSu, 2, 8), i = 0; for (; i < su - 1; i++) { int p = i % 2 == 0 ? 1 : 0; var (at, y) = GunJari(p, i / 2 + (p == 0 ? 1 : 0), true); Come(new[] { gunAedeul[i], F0(at.x), F0(at.z), F0(y) }); } yield return null; for (i = 0; i < su - 1; i++) { var b = Find(gunAedeul[i]); if (!b) { Note("군대놀이 사람 없음 " + gunAedeul[i]); continue; } gunBot[40 + i] = b; h.g.Add(new Gi { id = 40 + i }); b.Halt(); }
#if MAKCHA_TEST
        if (gunSonK == 1) StartCoroutine(GunSonSi()); if (gunBon != "") StartCoroutine(GunBonSi());
#endif
        yield return new WaitForSeconds(.3f); hanDa[h.jangso] = h; TteBakkum(h, () => { TteSijak(h); foreach (var q in h.g) q.pyeon = q.id == NaB ? 0 : (q.id - 40) % 2 == 0 ? 1 : 0; }); while (dong && han == h && h.dan != 9) yield return null; for (float t = 0; dnGo && t < 6; t += Time.deltaTime) yield return null; Set("이김", h.Na is { igim: true } ? 1 : 0); StopCoroutine(g); yield return Fade(true, .3f); GunChiwo(); gunBot.Clear(); DnDamgi(); DnKkeum(); Ttaro(true);
    }
#if MAKCHA_TEST
    // 시험. 글 한 줄이 자세 하나: 이름 hp=x/y/z lf=x/y/z gyeo=1 jang=.3 deon=.5. 내 눈, 왼쪽, 오른쪽, 밑에서 네 장씩 찍음. 열쇠는 GunMo.cs의 G(...)
    public static string gunBon = "";
    IEnumerator GunBonSi()
    {
        while (han == null || han.dan != 2 || GunNa?.b == null || !gunFp) yield return null; var s = GunNa; gunYaw = 180; gunPitch = 6; var F = System.Globalization.CultureInfo.InvariantCulture; var vc = new GameObject("옆 눈").AddComponent<Camera>(); vc.enabled = false; vc.fieldOfView = 30; vc.nearClipPlane = .02f; var rt = new RenderTexture(720, 540, 24); vc.targetTexture = rt; int n = 0; GunSon.gap = new Dictionary<string, Vector3>();
        string outB = gunBon + "_out"; System.IO.Directory.CreateDirectory(outB); foreach (var l in System.IO.File.ReadAllLines(gunBon)) { var w = l.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries); if (w.Length == 0 || w[0][0] == '#') continue; var d = new Dictionary<string, Vector3>(); for (int wi = 1; wi < w.Length; wi++) { var kv = w[wi].Split('='); var a = System.Array.ConvertAll(kv[1].Split('/'), x => float.Parse(x, F)); d[kv[0]] = new Vector3(a[0], a.Length > 1 ? a[1] : 0, a.Length > 2 ? a[2] : 0); } GunSon.gap = d; float V(string k, float o) => d.TryGetValue(k, out var v) ? v.x : o;
            for (float t = 0; t < .34f; t += Time.deltaTime) { s.che = 100; s.boho = 1; gunYaw = V("yaw", 180); gunPitch = V("pit", 6); gunBonG = V("gyeo", 0) > 0; gunBonJ = V("jang", -1); gunBonD = V("deon", 0); gunBonI = V("ireu", 0); gunBonW = V("ttwi", 0) > 0; yield return null; } yield return new WaitForEndOfFrame();
            string f = $"{outB}/bon_{n++:00}_{w[0]}"; var tx = ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes(f + "_0.jpg", tx.EncodeToJPG(92)); Destroy(tx); var g = gunSon.mo.t; var c = g.TransformPoint(0, .01f, .11f); int i = 1; foreach (var (o, u) in new[] { (new Vector3(-.52f, .10f, .02f), Vector3.up), (new Vector3(.52f, .08f, .02f), Vector3.up), (new Vector3(-.10f, -.50f, .10f), Vector3.forward) }) { vc.transform.position = c + g.rotation * o; vc.transform.rotation = Quaternion.LookRotation(c - vc.transform.position, g.rotation * u); vc.Render(); RenderTexture.active = rt; var t2 = new Texture2D(720, 540, TextureFormat.RGB24, false); t2.ReadPixels(new Rect(0, 0, 720, 540), 0, 0); t2.Apply(); RenderTexture.active = null; System.IO.File.WriteAllBytes($"{f}_{i++}.jpg", t2.EncodeToJPG(92)); Destroy(t2); }
            Note($"군대본 {w[0]} 손목 왼 {gunSon.l.wrist:0} 오 {gunSon.r.wrist:0}"); } Application.Quit();
    }
    static bool gunBonG, gunBonW; static float gunBonJ = -1, gunBonD, gunBonI;

    // 시험. 진짜 자판이랑 마우스로 하나씩 눌러 보고 그대로 됐나 적음
    IEnumerator GunSonSi()
    {
        while (han == null || han.dan != 2 || GunNa?.b == null) yield return null; var s = GunNa; Vector3 P() => me.transform.position; Vector3 p0; float y0;
        IEnumerator H(float t, Vector2 d, bool L, bool R, params UnityEngine.InputSystem.Key[] k) { for (float u = 0; u < t; u += Time.deltaTime) { s.che = 100; s.boho = 1; IyTest.Mouse_(d * Time.deltaTime, L, 0, R); IyTest.Keys(k); yield return null; } IyTest.Mouse_(Vector2.zero, false); IyTest.Keys(); yield return null; yield return null; }
        var W = UnityEngine.InputSystem.Key.W; var Z = Vector2.zero; yield return H(.4f, Z, false, false);
        p0 = P(); yield return H(1.2f, Z, false, false, W); Note($"군대손 걷기 {Ground(P() - p0).magnitude / 1.2f:0.00}"); p0 = P(); yield return H(1.2f, Z, false, false, W, UnityEngine.InputSystem.Key.LeftShift); Note($"군대손 질주 {Ground(P() - p0).magnitude / 1.2f:0.00}");
        yield return H(.05f, Z, false, false, UnityEngine.InputSystem.Key.C); p0 = P(); yield return H(1.2f, Z, false, false, W); Note($"군대손 앉기 {s.ja} {Ground(P() - p0).magnitude / 1.2f:0.00} 눈 {gunNun:0.00}"); yield return H(.05f, Z, false, false, UnityEngine.InputSystem.Key.C); yield return H(.3f, Z, false, false); Note($"군대손 일어섬 {s.ja}");
        yield return H(.05f, Z, false, false, UnityEngine.InputSystem.Key.Z); yield return H(.4f, Z, false, false); p0 = P(); yield return H(1.6f, Z, false, false, W); Note($"군대손 엎드리기 {s.ja} {Ground(P() - p0).magnitude / 1.6f:0.00} 눈 {gunNun:0.00}"); yield return H(.05f, Z, false, false, UnityEngine.InputSystem.Key.Space); yield return H(.5f, Z, false, false); Note($"군대손 일어섬 {s.ja}");
        y0 = gunYaw; yield return H(.8f, new Vector2(600, 0), false, false); Note($"군대손 오른쪽 {gunYaw - y0:0}"); y0 = gunPitch; yield return H(.4f, new Vector2(0, 300), false, false); Note($"군대손 위 {gunPitch - y0:0}"); yield return H(.4f, new Vector2(0, -300), false, false);
        int t0 = s.tan; y0 = gunPitch; yield return H(.5f, Z, false, true); Note($"군대손 겨눔 {gunSon?.Gyeo:0.00}"); yield return H(1.2f, Z, true, true); Note($"군대손 겨누고 쏨 {t0 - s.tan}발 들림 {gunPitch - y0:0.0}"); yield return H(.4f, Z, false, false); Note($"군대손 돌아옴 {gunPitch - y0:0.0}"); yield return H(.7f, Z, true, false); Note($"군대손 그냥 쏨 남은 {s.tan}");
        yield return H(.05f, Z, false, false, UnityEngine.InputSystem.Key.R); Note($"군대손 장전 {s.jang:0.00}"); yield return H(2.1f, Z, false, false); Note($"군대손 장전 끝 {s.tan}");
        yield return H(.7f, Z, false, false, UnityEngine.InputSystem.Key.G); Note($"군대손 솔방울 들고 있음 {s.deon:0.00}"); yield return H(.5f, Z, false, false); Note($"군대손 솔방울 남은 {s.sol}"); yield return H(2.4f, Z, false, false);
        yield return H(.6f, Z, false, false, UnityEngine.InputSystem.Key.E); Note($"군대손 오른쪽 내다보기 {gunGi:0.00}"); yield return H(.6f, Z, false, false, UnityEngine.InputSystem.Key.Q); Note($"군대손 왼쪽 {gunGi:0.00}"); yield return H(.5f, Z, false, false);
        // 쓰러지고 우기기, 그다음 다시 쓰러져서 살아나기
        var foe = gunDa.Find(q => q.pyeon != s.pyeon && q.b); GunJugeum(s, foe.id, 1, foe.b.transform.position); yield return null; yield return new WaitForSeconds(.3f); Note($"군대손 쓰러짐 {s.juk} 점수 {han.jeom[0]}:{han.jeom[1]}"); IyTest.Keys(UnityEngine.InputSystem.Key.F); yield return null; yield return null; IyTest.Keys(); yield return new WaitForSeconds(.3f); Note($"군대손 우김 {!s.juk} 체력 {s.che:0} 점수 {han.jeom[0]}:{han.jeom[1]}"); yield return new WaitForSeconds(.6f); GunJugeum(s, foe.id, 1, foe.b.transform.position); yield return new WaitForSeconds(GunRule.Nuwo + 1.2f); Note($"군대손 다시 {!s.juk} 1인칭 {gunFp} 점수 {han.jeom[0]}:{han.jeom[1]}"); Note("군대손 끝");
    }
#endif
    static string F0(float x) => x.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
}
[DefaultExecutionOrder(40)] public class GunAp : MonoBehaviour { void LateUpdate() { if (Iyagi.one) Iyagi.one.GunJase(Time.deltaTime); } }
[DefaultExecutionOrder(101)] public class GunDwi : MonoBehaviour { void LateUpdate() { if (Iyagi.one) Iyagi.one.GunKkeut(Time.deltaTime); } }
#endif
