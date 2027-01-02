#if EOL
using System.Collections;
using UnityEngine;

// 동네에서 큰 스티로폼 비행기(물건 51). 문방구 종이 뽑기 5등
//   왼쪽 단추를 누르면 귀 옆으로 들어 올리고, 누른 채 휙 밀면 그 빠르기로 날아감. 비스듬히 밀면 기울어서 나감. 보는 데가 높으면 위로
//   오른쪽 단추를 누르면 꼬리 날개를 손으로 꺾음. 위로 꺾으면 떠오르다 공중제비, 아래로 꺾으면 내리꽂기, 옆으로 비틀면 돌아서 옴
//   돌아오는 것은 왼쪽 단추를 누르고 있으면 받음. 나는 셈은 BiMom이고 벽이나 사람에 부딪히는 것은 공이랑 같은 판(GongPan)에서
// 꼬리 꺾은 만큼은 물건 편지(23, 24)의 hwi, ddeu에 실려 감. 들고 있는 동안 꺾은 것만 편지 98
public partial class Iyagi
{
    enum Gs { Deum, Ol, Nal, Kkeok }      // 들고 다님, 귀 옆에 들어 올림, 던지는 중, 꼬리 꺾기
    Gs gs; float gsT, gsOl, gsKk, gsP, gsSd, gsG; bool gsNul, gsGeu; int gsF; readonly Hwik gsHw = new Hwik(); Gong1 gsO;
#if MAKCHA_TEST
    public static float galBotP = -1, galBotS; public static bool galBotL, galBotR; public static Vector2 galBotK;      // 시험 손. 던질 세기, 옆, 들어 올리기, 꺾기
#endif
    void GalSon(Gong1 o, float dt)
    {
        gsF = Time.frameCount; var d = o.dl; if (gsO != o) { gsO = o; gs = Gs.Deum; } if (gs == Gs.Nal) return; bool l = Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.rightTrigger.isPressed, r = Pad.Ms != null && Pad.Ms.rightButton.isPressed || Pad.Gm != null && Pad.Gm.leftTrigger.isPressed; var m = l || r ? Pad.Stroke() : Vector2.zero;
#if MAKCHA_TEST
        if (bot) { l = galBotL; r = galBotR; m = galBotR ? galBotK * dt : Vector2.zero; if (galBotP >= 0) { gs = Gs.Nal; gsT = 0; gsP = galBotP; gsSd = galBotS; galBotP = -1; return; } }
#endif
        if (Pad.Noki) { GalShot(false); gs = Gs.Deum; StartCoroutine(DnNaeryeo(me, o, me.transform.forward, .2f)); return; } if (Pad.Bag && o.m.juin == "나") { GalShot(false); gs = Gs.Deum; DnNeoki(); return; }
        if (dnHint != "비행기") { dnHint = "비행기"; if (o.m.juin == "나") boy.talk.Hint("누른 채 휙", "날리기", "오른쪽 단추", "꼬리 꺾기", "Q", "내려놓기", "G", "넣기"); else boy.talk.Hint("누른 채 휙", "날리기", "오른쪽 단추", "꼬리 꺾기", "Q", "내려놓기"); }
        if (r && !l) { if (gs != Gs.Kkeok) { gs = Gs.Kkeok; gsT = 0; } float e0 = d.el; d.el = Mathf.Clamp(d.el + m.y / .055f, -2, 2); d.ru = Mathf.Clamp(d.ru + m.x / .065f, -2, 2); if (Mathf.Abs(d.el) < .12f && Mathf.Abs(m.y) < .002f) d.el = Mathf.MoveTowards(d.el, 0, dt); if (Mathf.Abs(d.ru) < .12f && Mathf.Abs(m.x) < .002f) d.ru = Mathf.MoveTowards(d.ru, 0, dt); gsG += (m.magnitude) / .05f; if (gsG > 1) { gsG = 0; Sfx.Play(boy.ear, "sarak", .12f, Random.Range(1.5f, 1.8f)); } return; }
        if (gs == Gs.Kkeok) { gs = Gs.Deum; if (MulBo_) { int id = o.m.id; float a = d.el, b = d.ru; Jeonseon.Bonae(98, w => { w.Write(id); w.Write(a); w.Write(b); }); } }
        if (!l) { if (gs == Gs.Ol) gs = Gs.Deum; gsNul = false; return; } if (!gsNul) { gsNul = true; gsHw.Clear(); } if (gs != Gs.Ol) { gs = Gs.Ol; gsT = 0; } if (gsHw.Step(m, Vector2.up, dt)) { gs = Gs.Nal; gsT = 0; gsP = gsHw.power; gsSd = gsHw.side; gsNul = false; }
    }
    // ── 자세(40) ──
    void GalJase(Gong1 o, Deul1 d, float dt)
    {
        if (gsF < Time.frameCount - 1 && gs != Gs.Nal) gs = Gs.Deum; gsT += dt; var T = me.transform; var w = boy.walk; var f = me.folk; float z = T.lossyScale.x; bool ol = gs is Gs.Ol or Gs.Nal; gsOl = Mathf.MoveTowards(gsOl, ol ? 1 : 0, dt * (ol ? 6.5f : 4)); gsKk = Mathf.MoveTowards(gsKk, gs == Gs.Kkeok ? 1 : 0, dt * 5); gyW = Mathf.MoveTowards(gyW, ol ? 1 : 0, dt * (ol ? 6 : 3)); gyMeol = 3.3f; gySide = .58f; gyUp = .06f; float yaw = boy.cam.yaw; w.gyeo = gyW > .05f; w.gyeoY = yaw; w.gyeoB = 26; w.gyeoD = 0; w.sokdo = gs == Gs.Kkeok ? 0 : ol ? .7f : 1; f.bitulW = Ease_(gyW); f.bitulH = Mathf.DeltaAngle(T.eulerAngles.y, yaw); f.bitul = Mathf.DeltaAngle(T.eulerAngles.y, yaw + Mathf.Lerp(34, -14, gs == Gs.Nal ? Mathf.InverseLerp(.07f, .19f, gsT) : 0)); f.bitulP = 0; GyeoCam(dt); GalShot(gs == Gs.Kkeok);
        var mid = (gyR.position + gyL.position) / 2; var bq = Quaternion.Euler(0, T.eulerAngles.y, 0); var yq = Quaternion.Euler(0, yaw, 0); float gak = GalGak();
        // 들고 다닐 땐 배 앞에 세워 안고, 꺾을 땐 눕혀서 꼬리가 오른손에 오게, 던질 땐 귀 옆에서 앞으로
        var p = mid + bq * new Vector3(.015f, -.235f, .225f) * z; var q = bq * Quaternion.Euler(-70, 0, 0); float ek = Ease_(gsKk), eo = Ease_(gsOl); if (ek > 0) { p = Vector3.Lerp(p, mid + bq * new Vector3(-.10f, -.105f, .235f) * z, ek); q = Quaternion.Slerp(q, bq * Quaternion.Euler(0, -90, 0) * Quaternion.Euler(0, 0, 68), ek); }
        if (eo > 0) { float a = gs == Gs.Nal ? gsT : 0, dw = Mathf.Sin(Mathf.Clamp01(a / .09f) * 1.571f), ap = Mathf.Clamp01((a - .08f) / .11f); ap *= ap; var h = new Vector3(Mathf.Lerp(.315f, .20f, ap), Mathf.Lerp(.235f, .20f, ap), Mathf.Lerp(.05f - .09f * dw, .33f, ap)) * z; p = Vector3.Lerp(p, mid + yq * h, eo); q = Quaternion.Slerp(q, yq * Quaternion.Euler(-gak, 0, Mathf.Lerp(-22, -gsSd * 30, ap)), eo); }
        if (d.ws < 1) { float u = Ease_(d.ws); p = Vector3.Lerp(d.sp + d.sq * -d.mid, p, u); q = Quaternion.Slerp(d.sq, q, u); } o.t.SetPositionAndRotation(p + q * d.mid, q); float g = Mathf.Clamp01(d.ws * 2); var ac = me.act; Vector3 W(float x, float y, float zz) => p + q * new Vector3(x, y, zz);
        // 안고 있을 땐 두 손이 날개 밑을 받치고, 꺾을 땐 왼손이 배, 오른손이 꼬리. 던질 땐 오른손이 배를 쥠
        var r0 = W(.120f, -.004f, -.055f); var l0 = W(-.120f, -.004f, -.055f); var tail = o.dl.b.Kkori; ac.reach = Vector3.Lerp(Vector3.Lerp(r0, tail, ek), W(0, -.022f, -.01f), eo); ac.reachW = g; ac.reach2 = Vector3.Lerp(l0, W(0, -.022f, .02f), ek); ac.reachW2 = g * (1 - eo); Momjit.Crisp(me, gs == Gs.Nal ? 1 : .3f); if (eo > .5f) Jwin.Jap(me, 0, o.t, -d.mid + new Vector3(0, -.012f, -.01f), Vector3.forward, .014f); else Jwin.No(me, 0); if (gs == Gs.Kkeok) Momjit.Nip(me);
        if (gs == Gs.Nal && gsT >= .19f) { var fw = yq * Quaternion.Euler(-gak, 0, 0) * Vector3.forward; float v = Mathf.Lerp(4.2f, 8.8f, gsP); var at = o.t.position; gs = Gs.Deum; gsOl = .6f; Momjit.Crisp(me, 0); Sfx.Play(me.ear, "whoosh", .20f + .12f * gsP, 1.05f); DnNoha(o, at, fw * v); o.nal = true; o.g.ddeu = d.el; o.g.hwi = d.ru; o.g.b.rotation = q; o.g.b.angularVelocity = Vector3.zero; MulNota(o); dnHint = ""; StartCoroutine(GalBoda(o)); }
    }
    // 보는 데가 높을수록 위로 던짐. 가만히 보면 살짝 위
    float GalGak() => Mathf.Clamp(7 - (boy.cam.pitch - 13) * .9f, -14, 38);
    bool gsShot; float gsY, gsPi; void GalShot(bool on)
    {
        if (!on) { if (gsShot) { gsShot = false; boy.cam.shooting = false; boy.cam.yaw = gsY; boy.cam.pitch = gsPi; } return; } if (!gsShot) { gsY = boy.cam.yaw; gsPi = boy.cam.pitch; } gsShot = true; var bq = Quaternion.Euler(0, me.transform.eulerAngles.y, 0); var c = me.transform.position + bq * new Vector3(.07f, .76f, .22f); var from = me.transform.position + bq * new Vector3(.50f, 1.36f, -.16f); boy.cam.shot = new Pose(from, Quaternion.LookRotation(c - from)); boy.cam.shotFov = 46; boy.cam.shooting = true; Garim.Bom(c);
    }
    // 날린 다음 고개로 쫓아감
    IEnumerator GalBoda(Gong1 o) { yield return new WaitForSeconds(.1f); for (float t = 0; t < 7 && o.g != null && !o.deun && o.nal && me; t += Time.deltaTime) yield return null; if (o.g != null && !o.deun && o.g.meom < .3f) { var v = o.g.V; if (v.magnitude > .5f) Sfx.Play(o.ear, "sabak", .22f, 1.3f); } }
    void GalPul() { if (boy) GalShot(false); gs = Gs.Deum; gsOl = gsKk = 0; if (me) { Momjit.Crisp(me, 0); Momjit.Nip(me, 0, false); } }
    // 매 장 끝. 꼬리 모양
    void GalGeurim(Gong1 o, Deul1 d, float dt) { if (!o.deun && o.g != null) { d.el = o.g.ddeu; d.ru = o.g.hwi; } d.b.kkori = Mathf.Lerp(d.b.kkori, d.el * 13, 1 - Mathf.Exp(-22 * dt)); d.b.biteul = Mathf.Lerp(d.b.biteul, d.ru * 9, 1 - Mathf.Exp(-22 * dt)); }
    // 머리에 콩
    void GalKong(Gong1 o, Vector3 d, float h, float s) { if (s < 1.6f) return; Sfx.Play(boy.ear, "tok", .4f, 1.2f); if (me.jit) me.jit.Bump(-d.normalized, h > .85f ? .5f : .3f); if (h > .8f) { NamEol(1, .5f); DnMalhae(me, Malssi.Get("나", "비행기맞음", "Dongne"), 3); } }
    static void GalGeolgi() { Jeonseon.Deutgi[98] = (from, r) => { int id = r.ReadInt32(); float a = r.ReadSingle(), b = r.ReadSingle(); var o = one ? one.gongDa.Find(x => x.m.id == id) : null; if (o?.dl?.b == null) return; o.dl.el = a; o.dl.ru = b; if (o.g != null) { o.g.ddeu = a; o.g.hwi = b; } }; }

#if MAKCHA_TEST
    // 비행기 시험. 0 들기, 꺾기, 던지기를 둘레에서, 1 평소 카메라로 여러 번 날리기(거리를 적음), 2 두 창: 방장이 손님 쪽으로
    IEnumerator GalSiheom()
    {
        yield return new WaitForSeconds(1.5f); if (Jikjeop) DnBom(false); int mode = dongW == "" ? 0 : int.Parse(dongW); void Bon(float y, float p = 8, float far = 1.9f) { var r = Quaternion.Euler(p, boy.cam.yaw + y, 0); var at = me.transform.position + Vector3.up * .82f; boy.cam.shot = new Pose(at + r * Vector3.back * far, r); boy.cam.shotFov = 44; boy.cam.shooting = true; }
        if (mode == 2 && NaB > 0) { Vector3 wp = default; float mx = 0, sm = 0; int sn = 0; for (float t = 0; t < 32; t += Time.deltaTime) { var g = gongDa.Find(x => x.dl?.b); if (g != null) { var gp = g.t.position; var e = gp - boy.cam.transform.position; boy.cam.yaw = Yaw_(Ground(e)); boy.cam.pitch = 8; if (!g.deun && Mathf.Repeat(t, .2f) < Time.deltaTime) Note($"친구 {t:0.0} {gp.x:0.0} {gp.y:0.00} {gp.z:0.0} V {(g.g != null ? g.g.V.magnitude : -1):0.0} 꼬리 {g.dl.el:0.0} 임자 {g.m.jansu} 땅 {g.g?.ttang}"); if (!g.deun && g.g != null && g.g.V.magnitude > 1) { float j = (gp - wp).magnitude - g.g.V.magnitude * Time.deltaTime; if (wp != default && j < 2) { mx = Mathf.Max(mx, j); sm += Mathf.Abs(j); sn++; } } wp = gp; } yield return null; } Note($"친구 창에서 튐 평균 {sm / Mathf.Max(1, sn) * 1000:0}mm 제일 {mx * 100:0}cm, 본 장 {sn}"); yield break; } DnDeulgi(DeulMo.Bi); yield return new WaitForSeconds(.6f);
        if (mode == 0) { foreach (float y in new[] { 180f, 120, 0 }) for (float t = 0; t < .7f; t += Time.deltaTime) { Bon(y); yield return null; } boy.cam.shooting = false; foreach (var k in new[] { new Vector2(0, .12f), new Vector2(0, -.2f), new Vector2(.2f, .08f) }) { galBotR = true; galBotK = k; yield return new WaitForSeconds(1); } galBotR = false; yield return new WaitForSeconds(.4f); Note($"꺾음 {sonGong.dl.el:0.0} {sonGong.dl.ru:0.0}"); sonGong.dl.el = sonGong.dl.ru = 0; galBotL = true; foreach (float y in new[] { 180f, 90, 0 }) for (float t = 0; t < .7f; t += Time.deltaTime) { Bon(y); yield return null; } galBotL = false; galBotP = .6f; for (float t = 0; t < 1; t += Time.deltaTime) { Bon(70, 6, 2.6f); yield return null; } boy.cam.shooting = false; yield return new WaitForSeconds(2); yield break; }
        var han = new[] { (.5f, 0f, 0f, 0f), (1f, 0f, 0f, 0f), (1f, 0f, 2f, 0f), (1f, .0f, .6f, 2f), (1f, .6f, .6f, -2f), (.6f, 0f, -2f, 0f) }; if (mode == 2) { Baeu b = null; for (float t = 0; t < 30 && !b; t += Time.deltaTime) { foreach (var n in nam.Values) if (n.b) b = n.b; yield return null; } yield return new WaitForSeconds(3); if (b) { boy.cam.yaw = Yaw_(Ground(b.transform.position - me.transform.position)); boy.cam.pitch = 12; } han = new[] { (.4f, 0f, 0f, 0f), (.8f, 0f, 0f, 0f), (1f, 0f, 2f, 0f) }; }
        foreach (var (pw, sd, el, ru) in han) { if (sonGong == null) { DnDeulgi(DeulMo.Bi); yield return new WaitForSeconds(.5f); } var o = sonGong; if (o == null) { Note("손에 없음"); yield break; } o.dl.el = el; o.dl.ru = ru; boy.cam.pitch = mode == 2 ? 13 : 8; galBotL = true; yield return new WaitForSeconds(.5f); var p0 = me.transform.position; galBotP = pw; galBotS = sd; yield return new WaitForSeconds(.3f); galBotL = false; float top = 0, far = 0, t0 = 0, nt = 0; bool dw = false; int je = 0; while (t0 < 9 && !(o.g == null || o.g.ttang && t0 > .5f)) { t0 += Time.deltaTime; top = Mathf.Max(top, o.g.P.y - p0.y); far = Mathf.Max(far, Ground(o.g.P - p0).magnitude); if (t0 > nt) { nt += .25f; var nv = o.g.V; var nf = o.g.b.rotation * Vector3.forward; Note($"  {t0:0.00} 높이 {o.g.P.y - Here_:0.00} 빠르기 {nv.magnitude:0.0} 내려감 {-nv.y:0.0} 코 {Mathf.Asin(nf.y) * 57.3f:0} 기울 {Mathf.Asin((o.g.b.rotation * Vector3.right).y) * 57.3f:0} 돎 {o.g.b.angularVelocity.magnitude:0.0}"); } bool g = (o.g.b.rotation * Vector3.up).y < -.3f; if (g && !dw) je++; dw = g; var e = o.g.P - boy.cam.transform.position; boy.cam.yaw = Mathf.MoveTowardsAngle(boy.cam.yaw, Yaw_(Ground(e)), 60 * Time.deltaTime); yield return null; } yield return new WaitForSeconds(.8f); if (o.g != null) Note($"세기 {pw} 꼬리 {el} 비틀기 {ru} 옆 {sd}: {t0:0.0}초 높이 {top:0.0} 제일 멀리 {far:0.0} 떨어진 데 {Ground(o.g.P - p0).magnitude:0.0} 공중제비 {je}"); if (o.g != null) { MulChiwo(o); } yield return new WaitForSeconds(.3f); }
    }
#endif
}
#endif
