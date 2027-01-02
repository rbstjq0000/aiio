#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네에서 인라인 신고 돌아다니기. 단지에서 신으면 벗을 때까지 바깥 어디서나 탐
//   가고 싶은 쪽으로 누르면 번갈아 밀고, Shift를 발이 다 밀린 때에 맞춰 누르면 세게 밀려서 더 빨라짐. 때가 안 맞으면 헛발
//   반대쪽을 누르면 뒤꿈치로 멈춤. 흙바닥에서는 잘 안 나감
//   빨리 가다가 벽에 박으면 넘어지고, 친구랑 박으면 둘 다 넘어짐(편지 85 신었나, 86 박음)
// 몸 움직임은 시합 때 것(ChInra.cs)을 같이 씀
public partial class Iyagi
{
    static bool inraNa, inraBo; static readonly HashSet<int> inraDa = new HashSet<int>(); Inra.Skater inS; readonly Acting.Pose Seoseo = new Acting.Pose().Back(4, 0, 0, 3, 0, 0).Head(-4).Hand(.24f, .50f, .06f, -.24f, .50f, .06f).Elbow(.6f, .6f, .6f, .6f).Foot(.055f, 0, .03f, -.055f, 0, -.03f).Tip(0, 0, 14, -14); float inSeo, inFall, inKkin, inTte, inKung, inGong, inSori; bool inTta; int inBak; float inH0; Vector3 inC0; AudioSource inEar;
    public static void InraSin() { inraNa = true; if (one) { one.inS = null; one.inTte = 0; } }
    static void InraGeolgi()
    {
        Jeonseon.Deutgi[85] = (from, r) => { if (r.ReadByte() == 1) inraDa.Add(from); else inraDa.Remove(from); };
        Jeonseon.Deutgi[86] = (from, r) => { var b = NamB(from); float v = r.ReadByte() / 20f; if (b && one && me) one.InraMajeum(b, v); };
        Jeonseon.Gasseo += id => inraDa.Remove(id); Jeonseon.Wasseo += id => { if (inraBo) Jeonseon.Bonae(85, w => w.Write((byte)1), id); };
    }
    // 신은 것이 보이는 때. 놀이를 하거나 어디 앉거나 안에 들어가면 벗은 것으로 침
    bool InraBoim => inraNa && dong && me && boy && scene == "Maeul" && inraNa && !Jikjeop && !JulNa && !TteHaneun && !game && !boy.jigeum && gaS == null && !Pocket.Open && !(Meok.one && Meok.one.Busy);
    bool InraDoe => InraBoim && free && !dnGo && !black && !SimJung && !boy.walk.busy && me.cc && me.cc.enabled;

    // ── 매 장 ── 신은 것 보이기랑 발에 붙이기
    void InraT(float dt)
    {
        if (!boy || !me) return; if (boy.walk.tada == null) boy.walk.tada = InraTada; bool bo = InraBoim; if (bo != inraBo) { inraBo = bo; Jeonseon.Bonae(85, w => w.Write((byte)(bo ? 1 : 0))); if (!bo) InraNaeryeo(); }
        Sin_(me, bo); foreach (var n in nam.Values) if (n.b) Sin_(n.b, inraDa.Contains(n.id)); inKung -= dt;
        if (inEar) { float v = inTta && inS != null ? inS.v : 0; inSori = Mathf.Lerp(inSori, inFall > -1.5f && inGong > .05f ? 0 : Mathf.Clamp01(v / 5), 1 - Mathf.Exp(-10 * dt)); inEar.volume = inSori * .9f * (Morae ? .5f : 1); inEar.pitch = .75f + v * .07f; }
        if (!bo) return; if (Pad.Kb != null && !Pad.mute && Pad.Kb.rKey.wasPressedThisFrame && InraDoe) StartCoroutine(InraBeot());
    }
    bool Morae => scene == "Maeul" && me && (NolAn(me.transform.position) || UnGeot.An(me.transform.position, .8f));
    static void Sin_(Baeu b, bool on)
    {
        var s = b.GetComponent<InraBal>(); if (!s) { if (!on) return; s = b.gameObject.AddComponent<InraBal>(); s.b = b; } s.on = on;
    }
    [DefaultExecutionOrder(98)] class InraBal : MonoBehaviour
    {
        public Baeu b; public bool on; Transform[] sk;
        void LateUpdate() { if (on && (sk == null || !sk[0])) { Jae(); sk = Inra.Shoes(b.act, .80f); foreach (var g in sk) foreach (var q in g.GetComponentsInChildren<Transform>(true)) if (q != g) q.name = "인라인"; } if (sk == null || !sk[0]) return; foreach (var g in sk) if (g.gameObject.activeSelf != on) g.gameObject.SetActive(on); if (on) Inra.Wear(b.act, sk, .80f); }
        // 똑바로 섰을 때 발이 어느 쪽을 보나. 신는 동작을 안 본 친구 것도 맞아야 해서 모델이 처음 묶인 자세에서 읽음
        void Jae()
        {
            foreach (var m in b.GetComponentsInChildren<SkinnedMeshRenderer>()) { var o = m.bones; var d = m.sharedMesh ? m.sharedMesh.bindposes : null; if (d == null) continue; int n = 0; for (int i = 0; i < o.Length && i < d.Length; i++) if (o[i] && (o[i].name == "FootR" || o[i].name == "FootL")) { Inra.rest_[o[i].name == "FootR" ? 0 : 1] = Quaternion.Inverse(b.transform.rotation) * m.transform.rotation * d[i].inverse.rotation; n++; } if (n == 2) return; }
        }
        void OnDestroy() { if (sk != null) foreach (var g in sk) if (g) Destroy(g.gameObject); }
    }
    IEnumerator InraBeot()
    {
        dnGo = true; boy.walk.busy = true; InraNaeryeo(); me.act.Go(Acting.Squat, 4, .5f); DnKeys(); yield return new WaitForSeconds(.4f); for (int i = 0; i < 2; i++) { Sfx.Play(boy.ear, "tagak", .5f, 1.2f); yield return new WaitForSeconds(.22f); } inraNa = false; me.act.Off(); yield return new WaitForSeconds(.3f); boy.walk.busy = false; dnGo = false;
    }

    // ── 타기 ── Walker가 걷기 대신 부름. 타는 중이면 true
    void InraNaeryeo() { if (!inTta) return; inTta = false; if (inEar) inEar.Stop(); if (me && me.cc) { me.cc.height = inH0; me.cc.center = inC0; } if (me && !dnGo) me.act.Off(); if (boy) boy.walk.vel = Vector3.zero; }
    bool InraTada()
    {
        if (!InraDoe) { InraNaeryeo(); return false; } float dt = Time.deltaTime; if (dt <= 0) return true; var cc = me.cc; var T = me.transform; var k = inS ??= new Inra.Skater { a = me.act, yaw = T.eulerAngles.y, last = 1 }; k.a = me.act;
        if (!inTta) { inTta = true; k.yaw = T.eulerAngles.y; k.v = Mathf.Min(k.v, boy.walk.vel.magnitude + .5f); k.st = k.lean = k.brake = k.jolt = k.y = k.vy = 0; k.push = 9; inFall = -1; inGong = 0; inH0 = cc.height; inC0 = cc.center; cc.height = inH0 + .062f; cc.center = inC0 - Vector3.up * .031f; me.folk.speed = 0; if (!inEar) { inEar = boy.gameObject.AddComponent<AudioSource>(); inEar.playOnAwake = false; inEar.loop = true; inEar.spatialBlend = 0; } inEar.clip = Inra.Gureum; inEar.volume = 0; inEar.Play(); }
        var m = Pad.Move; var f = Vector3.ProjectOnPlane(boy.cam.transform.forward, Vector3.up).normalized; var want = f * m.y + Vector3.Cross(Vector3.up, f) * m.x; bool nu = want.magnitude > .2f; float d = nu ? Mathf.DeltaAngle(k.yaw, Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg) : 0;
        bool ddang = cc.isGrounded || inGong < .06f, brake = nu && Mathf.Abs(d) > 125 && k.v > .9f; k.brake = Mathf.MoveTowards(k.brake, brake && ddang ? 1 : 0, dt * 7); if (k.brake > .3f && k.v > 1.4f && inBak != Mathf.FloorToInt(Time.time / .35f)) { inBak = Mathf.FloorToInt(Time.time / .35f); Sfx.Play(boy.ear, "sabak", .32f, 1.35f); }
        // 돌기. 빠를수록 크게 돎
        k.st = Mathf.Lerp(k.st, nu && !brake ? Mathf.Clamp(d / 26, -1, 1) : 0, 1 - Mathf.Exp(-10 * dt)); float dol = k.st * Mathf.Lerp(330, 105, Mathf.InverseLerp(.4f, 5, k.v)) * dt * (ddang ? 1 : .25f); k.yaw += nu && !brake ? Mathf.Clamp(dol, -Mathf.Abs(d), Mathf.Abs(d)) : dol * .3f; k.lean = Mathf.Lerp(k.lean, k.st * Mathf.Clamp(k.v * 5, 0, 24), 1 - Mathf.Exp(-7 * dt));
        // 밀기
        bool sh = Pad.Kb != null && !Pad.mute && (Pad.Kb.leftShiftKey.wasPressedThisFrame || Pad.Kb.rightShiftKey.wasPressedThisFrame) || Pad.Gm != null && Pad.Gm.buttonSouth.wasPressedThisFrame || inBot == 2 && k.push is > .8f and < 2, shN = Pad.Kb != null && Pad.Kb.shiftKey.isPressed; inTte -= dt;
        if (ddang && nu && !brake && Mathf.Abs(d) < 100) { if (sh && inTte <= 0) { if (k.push is > .56f and < 1.5f || k.push > 3) { Inra.Push_(k, -k.last, 1); Sfx.Play(boy.ear, "sarak", .5f, .8f + k.v * .05f); } else { inTte = .35f; k.v *= .90f; k.jolt = .6f; Sfx.Play(boy.ear, "tok", .25f, .8f); } } else if (k.push >= (k.v < .5f ? .6f : 1.12f)) { Inra.Push_(k, -k.last, shN ? .62f : .42f); Sfx.Play(boy.ear, "sarak", .22f, 1); } }
        float v0 = k.v; Inra.Roll_(k, Morae ? 3.2f : 1); if (Morae) k.v = Mathf.Max(0, k.v - .5f * dt);
        if (ddang && Pad.Kb != null && !Pad.mute && Pad.Kb.spaceKey.wasPressedThisFrame || ddang && inBot == 3) { inBot = 1; inFall = 3.1f; inGong = .07f; Sfx.Play(boy.ear, "hwik", .35f, 1.3f); } else if (cc.isGrounded && inFall <= 0) { if (inGong > .18f) { k.jolt = 1; Sfx.Play(boy.ear, "step", .5f, .8f); } inGong = 0; inFall = -1.5f; } else { inFall -= 9.8f * dt; inGong += dt; } k.y = inGong > .1f ? .02f : 0;
        var was = T.position; var dir = Quaternion.Euler(0, k.yaw, 0) * Vector3.forward; T.rotation = Quaternion.Euler(0, k.yaw, 0); cc.Move((dir * k.v + Vector3.up * inFall) * dt); float real = Ground(T.position - was).magnitude / dt; boy.walk.vel = dir * k.v; inSeo = k.v < .35f && !nu && k.y <= 0 ? inSeo + dt : 0; if (inSeo > .25f) me.act.Go(Seoseo.Hip(.012f * Mathf.Sin(Time.time * 1.7f), -.03f, -.01f, 5, 0, 2 * Mathf.Sin(Time.time * 1.7f)), 4, .8f); else me.act.Go(Inra.Pose_(k), 15, .9f);      /* 멈추면 일어서서 살짝 흔들거림 */
        // 친구랑 박음
        if (k.v > 2.2f && inKung <= 0) foreach (var n in nam.Values) { if (!n.b) continue; var q = n.b.transform.position - T.position; if (Mathf.Abs(q.y) > .8f) continue; q = Ground(q); if (q.magnitude > .60f || Vector3.Dot(q.normalized, dir) < .55f) continue; inKung = 1.5f; byte s = (byte)Mathf.Clamp(k.v * 20, 0, 255); Jeonseon.Bonae(86, w => w.Write(s), n.id); if (bot) Note($"인라인 친구랑 박음 {k.v:0.0}"); if (k.v > 3.4f) InraKung(-dir); else { k.v *= .3f; k.jolt = 1; Sfx.Play(boy.ear, "tok", .5f, .7f); } return true; }
        // 벽
        if (v0 > .8f && real < v0 * .42f) { if (v0 > 3.3f && inKung <= 0) { if (bot) Note($"인라인 벽에 박음 {v0:0.0} {T.position}"); inKung = 1; InraKung(-dir); } else { if (k.jolt < .1f) Sfx.Play(boy.ear, "tok", .35f, .7f); k.v = Mathf.Min(k.v, real + .3f); k.jolt = Mathf.Max(k.jolt, .5f); } } else if (v0 > .8f && real < k.v * .9f) k.v = Mathf.MoveTowards(k.v, real, 9 * dt);      /* 아주 느릴 땐 한 장에 간 것이 너무 작아 0으로 나오니 안 봄 */
        if (nu && real < .1f) { if ((inKkin += dt) > 1.2f) { inKkin = -1.5f; if (Kkim.Ppaegi(cc, null, "인라인", out var ppa)) { cc.enabled = false; T.position = ppa; cc.enabled = true; } } } else inKkin = Mathf.Min(0, inKkin + dt);
        return true;
    }
    void InraKung(Vector3 d) { inS.v = 0; InraNaeryeo(); Sfx.Play(boy.ear, "kung", .5f); if (me.jit) me.jit.Bump(d, 1.2f); DnMalhae(me, Malssi.Get("나", "박음", "Dongne"), 3); StartCoroutine(DnBeolleong(d * 1.4f)); }
    // 친구가 타고 와서 박음
    void InraMajeum(Baeu b, float v)
    {
        var d = Jjog(b, me); inKung = 1.5f; Sfx.Play(boy.ear, "slap", .5f, .8f); if (me.jit) me.jit.Bump(d, 1.2f); NamEol(3, 1); if (dnGo || !free || Jikjeop || boy.jigeum || black) return; if (v > 3.4f) { InraNaeryeo(); if (inS != null) inS.v = 0; DnMalhae(me, Malssi.Get("나", "박힘", "Dongne"), 3); StartCoroutine(DnBeolleong(d * (1 + v * .3f))); } else StartCoroutine(Millida(d, .2f + v * .1f));
    }
    public static IEnumerable<Transform> Modu() { if (me) yield return me.transform; foreach (var n in nam.Values) if (n.b) yield return n.b.transform; }
    public static int inBot;
#if MAKCHA_TEST
    // 시험: dongS=inra;dongSi=Dan. 0번은 신고 달리다가 벽이랑 친구한테 박고, 1번은 서서 봄
    IEnumerator InraSiheom()
    {
        yield return new WaitForSeconds(2); InraSin(); bool na = NaB == 0; bool dan = dongSi is "Dan" or "Nol"; if (dan) me.Put(ChDan.V(na ? -2 : 9, -12.7f), 270); yield return new WaitForSeconds(1); if (!na) { for (float t = 0; t < 40; t += Time.deltaTime) yield return null; yield break; }
        boy.cam.pitch = 14; IEnumerator Ta(float yaw, float sec, int b) { boy.cam.yaw = yaw; inBot = b; float mx = 0; for (float t = 0; t < sec; t += Time.deltaTime) { IyTest.Keys(UnityEngine.InputSystem.Key.W); mx = Mathf.Max(mx, inS?.v ?? 0); yield return null; } IyTest.Keys(); Note($"인라인 쪽 {yaw} 제일 빠름 {mx:0.0} 자리 {me.transform.position} 탐 {inTta}"); }
        if (!dan) { foreach (float y in new[] { 0f, 90, 180, 270, 45, 225, 135, 315 }) yield return Ta(y, 3, 2); inBot = 0; Note("인라인 끝"); yield break; }
        yield return Ta(270, 2.6f, 1); yield return Ta(90, 3.4f, 1); inBot = 3; yield return Ta(90, 1.2f, 3); yield return Ta(200, 1.5f, 1); yield return Ta(20, 2, 1); me.Put(ChDan.V(-2, -12.7f), 270); inBot = 0; yield return new WaitForSeconds(1);
        foreach (var n in nam.Values) if (n.b) { for (float t = 0; t < 6; t += Time.deltaTime) { var q = Ground(n.b.transform.position - me.transform.position); if (dnGo) break; boy.cam.yaw = Yaw_(q); inBot = 2; IyTest.Keys(UnityEngine.InputSystem.Key.W); yield return null; } IyTest.Keys(); break; } yield return new WaitForSeconds(2.5f); inBot = 0; yield return InraBeot(); Note("인라인 끝");
    }
#endif
}
#endif
