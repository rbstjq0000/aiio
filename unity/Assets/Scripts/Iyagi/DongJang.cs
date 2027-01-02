#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 친구끼리 치는 작은 장난 모음
//   뛰다가 바닥에 둔 작은 장난감을 밟으면 미끄러져 엉덩방아. 걸으면 안 미끄러짐
//   남이 한 몸짓은 잠깐 동안 F로 따라 함(편지 82)
//   손 들고 있는 친구 곁을 뛰어가면서 F면 안 멈추고 짝(편지 34, 35)
//   내기에서 돈을 따면 잠깐 동안 Q로 개평을 뿌림. 먼저 줍는 사람이 임자(편지 83. 줍는 것은 병이랑 같은 표)
//   쪼그려 앉아 구경하다가 F로 놀래키기. 한 판에 한 번(편지 84)
public partial class Iyagi
{
    public static int jangBot; static readonly Dictionary<int, float> sonDa = new Dictionary<int, float>(); static int ttaraNu = -1, ttaraB; static float ttaraT;
    static void JangGeolgi()
    {
        Jeonseon.Deutgi[82] = (from, r) => { int b = r.ReadByte(); if (b > 7) return; ttaraNu = from; ttaraB = b; ttaraT = 4; };
        Jeonseon.Deutgi[83] = (from, r) =>
        {
            var s = r.ReadString(); int beon = r.ReadInt32(); var p0 = r.V3(); int n = Mathf.Min(r.ReadByte(), 5); var l = new List<Vector3>(); for (int i = 0; i < n; i++) l.Add(r.V3()); if (se != null && one) one.GaepDa(from, s, beon, p0, l);
        };
        Jeonseon.Deutgi[84] = (from, r) => { var b = NamB(from); if (!b || !one || namDae < 0) return; Pad.Nolla(.26f); Sfx.Play(one.boy.ear, "chak", .75f, 1.1f); if (me.jit) me.jit.Bump(Vector3.up, .8f); one.NamEol(3, 1.1f); };
        Jeonseon.Gasseo += id => { sonDa.Remove(id); if (ttaraNu == id) ttaraNu = -1; };
    }

    // ── 매 장 ──
    Vector3 jangP; float jangV, balbaT, jeotT, jeotSwi; void JangT(float dt)
    {
        if (!me || dt <= 0) return; ttaraT -= dt; balbaT -= dt; jeotT -= dt; jeotSwi -= dt; if (gaepT > 0 && !dnGo) gaepT -= dt; var p = me.transform.position; var d = Ground(p - jangP); jangP = p; float v = d.magnitude / dt; jangV = v > 12 ? 0 : Mathf.Lerp(jangV, v, 1 - Mathf.Exp(-14 * dt)); if (black || game) return;
        if (jangV > 2.3f && balbaT <= 0) JangBalba(p, d.normalized);
    }
    void JangBalba(Vector3 p, Vector3 f)
    {
        if (dnGo || !free || boy.jigeum || mol != null || JulNa || Jikjeop && (me.tt.tam != null || !me.tt.ground) || TteHaneun && (han.Na.sang != 0 && han.n != TteN.Uyu || han.n is TteN.Ieo or TteN.Oj or TteN.Chuk or TteN.Mu or TteN.Gun)) return;
        foreach (var o in gongDa)
        {
            if (o.deun || o.g == null || !o.g.b || o.won > 0 || o.g.V.magnitude > 1.2f) continue; var j = GongPan.Of(o.m.k); bool dung = j.r > .006f && j.r < .05f; if (!dung && !(o.m.k == -2 || Jageun(o) && j.box.y > .012f)) continue;
            var d = o.g.P - p; if (d.y < -.08f || d.y > .14f) continue; d.y = 0; if (d.magnitude > .17f + Ban(o) + .07f || Vector3.Dot(d, f) < -.04f) continue;
            balbaT = 4; MulNota(o); o.g.V = f * (dung ? 4.2f : 2.8f) + Vector3.Cross(Vector3.up, f) * Random.Range(-1f, 1f) + Vector3.up * .7f; o.chaT = 0; Sfx.Play(boy.ear, "sarak", .55f, 1.25f); Sfx.Play(o.ear, o.m.k == -2 ? "sabak" : "tok", .4f, 1.3f); if (bot) Note($"밟고 미끄러짐 {j.n} 빠르기 {jangV:0.0}"); StartCoroutine(JangMikkeul(f)); return;
        }
    }
    IEnumerator JangMikkeul(Vector3 f) { if (Jikjeop) DnBom(false); DnMalhae(me, Malssi.Get("나", "걸림", "Dongne"), 3); yield return DnBeolleong(f); }

    // ── 몸짓 따라 하기 ── 눌렀거나 표시를 띄웠으면 true
    bool TtaraF() { if (ttaraT <= 0 || gamDa.ContainsKey(me)) return false; var b = NamB(ttaraNu); if (!b || Ground(b.transform.position - me.transform.position).magnitude > 4) return false; DnKeys("F", "따라 하기"); dnF = -1; if (Pad.Jit || jangBot > 0) { ttaraT = 0; DnGam(me, 0, ttaraB); } return true; }

    // ── 지나가며 손뼉 ── 손 든 애 곁을 뛰어가면서. 안 멈추고 손만 뻗음
    bool JinaF()
    {
        if (jangV < 1.5f || dnGo) return false; Baeu o = null; float r = 1.5f; foreach (var q in sonDa) { if (q.Value < Time.time || jinaNu == q.Key && Time.time < jinaT) continue; var b = NamB(q.Key); if (!b) continue; var d = Ground(b.transform.position - me.transform.position); if (d.magnitude < r && Vector3.Dot(d, me.transform.forward) > -.3f) { r = d.magnitude; o = b; } }
        if (!o) return false; DnKeys("F", "손뼉"); dnF = -1; if (Pad.Jit || jangBot > 0 && r < 1.1f) StartCoroutine(JinaChigi(o)); return true;
    }
    int jinaNu = -1; float jinaT; IEnumerator JinaChigi(Baeu b)
    {
        int id = NamId(b); jinaNu = id; jinaT = Time.time + 2.5f; sonDa.Remove(id); Jeonseon.Bonae(35, w => w.Write((byte)1), id); bool oreun = Vector3.Dot(b.transform.position - me.transform.position, me.transform.right) > 0; int s = oreun ? 0 : 1; var a = Rest_(me, s); Vector3 Son() => b.folk.palm.position; bool jjak = false;
        for (float t = 0; t < .55f && b && me; t += Time.deltaTime) { var h = Son(); float w = Ease_(Mathf.Min(1, t / .14f)); var to = Vector3.MoveTowards(Nae(me, oreun ? .24f : -.24f, 1.0f, .10f), h, .30f); Son1(me, s, Vector3.Lerp(a, to, w), 1); Kkida.Jwi(me, s, .05f); var d = Ground(b.transform.position - me.transform.position); { var yo = d - me.transform.forward * Vector3.Dot(d, me.transform.forward); float mo = yo.magnitude - .60f; if (!jjak && mo > 0 && !Jikjeop && me.cc && me.cc.enabled) me.cc.Move(yo.normalized * Mathf.Min(mo, 1.6f * Time.deltaTime)); }      /* 손이 닿게 살짝 붙어서 지나감 */ if (!jjak && t > .10f && ((me.act.Palm - h).magnitude < .2f || Vector3.Dot(d, me.transform.forward) < .05f || t > .4f)) { jjak = true; if (bot) Note($"지나가며 짝. 손 사이 {(me.act.Palm - h).magnitude:0.00}"); Sfx.Play(boy.ear, "chak", .6f, 1.1f); NamEol(2, 1); t = Mathf.Max(t, .42f); } yield return null; }
        if (!me) yield break; a = Nae(me, oreun ? .22f : -.22f, .9f, .05f); yield return Over_(.16f, u => Son1(me, s, Vector3.Lerp(a, Rest_(me, s), u), 1 - u)); Son1(me, s, Rest_(me, s), 0);
    }
    float sonBatT = -9; static void JinaBatgi() { if (!one || !me) return; one.sonBatT = Time.time; Sfx.Play(one.boy.ear, "chak", .5f, 1.1f); if (me.jit) me.jit.Bump(-me.transform.forward, .35f); one.NamEol(2, 1); }

    // ── 개평 ── 딴 돈의 반까지, 백 원짜리 다섯 닢까지
    float gaepT; int gaepN; static int gaepBeon = 1; void GaepDwae(int ttan) { gaepN = Mathf.Clamp(ttan / 200, 0, 5); gaepT = gaepN > 0 && nam.Count > 0 ? 6 : 0; }
    bool GaepF() { if (gaepT <= 0 || sonGong != null || Purse.Won < gaepN * 100) return false; DnKeys("Q", "개평 뿌리기"); dnF = -1; if (!Pad.Again && jangBot == 0) return true; gaepT = 0; StartCoroutine(GaepPpuri(gaepN)); return true; }
    IEnumerator GaepPpuri(int n)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); Purse.Money(-n * 100); DnJeojang(); var f = me.transform.forward; DnMalhae(me, Malssi.Get("나", "개평", "Dongne"), 3); yield return Over_(.28f, u => Son1(me, 0, Vector3.Lerp(Rest_(me, 0), Nae(me, .17f, .62f, -.06f), Ease_(u)), u)); Sfx.Play(boy.ear, "coin", .5f); yield return Over_(.16f, u => Son1(me, 0, Vector3.Lerp(Nae(me, .17f, .62f, -.06f), Nae(me, .10f, 1.12f, .24f), u * u), 1)); Sfx.Play(boy.ear, "whoosh", .35f, 1.3f);
        var p0 = Nae(me, .10f, 1.14f, .28f); var l = new List<Vector3>(); for (int i = 0; i < n; i++) { var q = me.transform.position + f * 1.6f; for (int k = 0; k < 20; k++) { var a = Random.insideUnitCircle * 1.7f; var c = me.transform.position + f * 1.9f + new Vector3(a.x, 0, a.y); if (!Gil.Open(c) || l.Exists(z => Ground(z - c).magnitude < .4f)) continue; q = c; break; } float y = Gil.Floor(q, me.transform.position.y); q.y = y > -50 ? y : me.transform.position.y; l.Add(q); }
        int beon = ++gaepBeon * 8 + Mathf.Max(0, Jeonseon.Na); Jeonseon.Bonae(83, w => { w.Write(scene); w.Write(beon); w.Sseu(p0); w.Write((byte)l.Count); foreach (var q in l) w.Sseu(q); }); GaepDa(NaB, scene, beon, p0, l); yield return Over_(.3f, u => Son1(me, 0, Vector3.Lerp(Nae(me, .10f, 1.12f, .24f), Rest_(me, 0), Ease_(u)), 1 - u)); Son1(me, 0, Rest_(me, 0), 0); Free(); dnGo = false;
    }
    void GaepDa(int nu, string s, int beon, Vector3 p0, List<Vector3> l) { for (int i = 0; i < l.Count; i++) { int b = 100 + nu * 5 + i; var d = donDa.Find(q => q.s == s && q.i == b); if (d == null) donDa.Add(d = new Don1 { s = s, i = b }); DonChiwo(d); d.kind = 3; d.beon = Mathf.Max(d.beon + 1, beon * 4); d.id = nu; d.p = l[i]; d.t = 0; d.nal = s == scene ? p0 : (Vector3?)null; } }
    // 동전 한 닢. 날아와서 두 번 튀고 뱅그르르 돌다 누움. 가끔 반짝
    Transform GaepDong(Don1 d)
    {
        var t = DonMo.Dongjeon(DonWon(d)); t.name = "개평"; bool heul = d.kind == 2; var nal = d.nal; d.nal = null; var g = t.gameObject.AddComponent<AudioSource>(); g.spatialBlend = 1; g.maxDistance = 12; g.playOnAwake = false; StartCoroutine(Nal()); return t;
        IEnumerator Nal()
        {
            float dol = d.i * 71; if (nal is { } p0) { float T = .62f + d.i % 5 * .05f; for (float u = 0; u < T && t; u += Time.deltaTime) { float k = u / T; t.position = Vector3.Lerp(p0, d.p, k) + Vector3.up * (4 * .55f * k * (1 - k)); t.rotation = Quaternion.Euler(u * 1400, dol, 0); yield return null; }
                for (int b = 0; b < 2 && t; b++) { Bichum.Honja(() => Sfx.Play(g, "tin", .5f - b * .2f, 1.1f + b * .15f)); float h = .10f - b * .065f, S_ = .26f - b * .09f; for (float u = 0; u < S_ && t; u += Time.deltaTime) { float k = u / S_; t.position = d.p + Vector3.up * (4 * h * k * (1 - k) + .012f); t.rotation = Quaternion.Euler(u * 1100, dol, 20); yield return null; } }
                for (float u = 0; u < .7f && t; u += Time.deltaTime) { float k = u / .7f; t.position = d.p + Vector3.up * (.014f * (1 - k) + .003f); t.rotation = Quaternion.Euler(0, dol + u * 1500, 0) * Quaternion.Euler(88 * (1 - k) * (1 - k), 0, 0); yield return null; } }
            if (!t) yield break; t.SetPositionAndRotation(d.p + Vector3.up * .003f, Quaternion.Euler(0, dol, 0)); while (t) { if (heul) yield return new WaitForSeconds(Random.Range(1.2f, 4.2f)); if (t) yield return Banjjak(t, heul ? .62f : 1); if (!heul) yield return new WaitForSeconds(Random.Range(.25f, .9f)); }      /* 떨어진 동전은 잘 봐야 보이게 작게, 드문드문 */
        }
    }
    // 동전은 작아서 멀리서는 안 보이니 네 갈래로 반짝. 화면을 보고 섬
    static Material banMat; static Material BanMat { get { if (!banMat) { banMat = new Material(Stuff.One.puffMat); foreach (var n in new[] { "_BaseColor", "_Color", "_TintColor" }) if (banMat.HasProperty(n)) banMat.SetColor(n, new Color(7, 6.4f, 4.6f, 1)); } return banMat; } }
    static IEnumerator Banjjak(Transform t, float s = 1)
    {
        var g = new GameObject("개평"); g.transform.SetParent(t, false); var l = new LineRenderer[2]; for (int i = 0; i < 2; i++) { l[i] = new GameObject("개평").AddComponent<LineRenderer>(); l[i].transform.SetParent(g.transform, false); l[i].sharedMaterial = BanMat; l[i].useWorldSpace = true; l[i].positionCount = 3; l[i].widthCurve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(.5f, 1), new Keyframe(1, 0)); l[i].startColor = l[i].endColor = new Color(1, .98f, .86f, 1); l[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        for (float u = 0; u < 1 && t && one && one.boy; u += Time.deltaTime / .42f) { float k = Mathf.Sin(u * 3.14f); var c = t.position + Vector3.up * .03f; var ct = one.boy.cam.transform; c += (ct.position - c).normalized * .05f; float mk = Mathf.Clamp((ct.position - c).magnitude / 3.5f, .6f, 2) * s; for (int i = 0; i < 2; i++) { var d = (i == 0 ? ct.up * .17f : ct.right * .12f) * (k * mk); l[i].SetPosition(0, c - d); l[i].SetPosition(1, c); l[i].SetPosition(2, c + d); l[i].widthMultiplier = .042f * k * mk; } yield return null; }
        if (g) Destroy(g);
    }
    IEnumerator GaepJup(Don1 d)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); var g = d.mo; d.mo = null; int won = DonWon(d); var dp = d.p; DonGajyeo(d); var v = Ground(dp - me.transform.position); if (v.magnitude > .42f) { me.Go(dp - v.normalized * .34f, Yaw_(v), true); for (float t = 0; t < .8f && me.Going; t += Time.deltaTime) yield return null; me.Halt(); } if (v.sqrMagnitude > .001f) me.Turn(Yaw_(v)); me.act.Go(Acting.Pick, 4.2f); var a = me.act.Palm; var c = g ? g.position : dp; yield return Over_(.24f, u => Son1(me, 0, Vector3.Lerp(a, c + Vector3.up * .02f, Ease_(u)), Mathf.Min(1, u * 2.5f)));
        if (g) Destroy(g.gameObject); donNae = null; if (!donJim) { Purse.Money(won); DnJeojang(); Sfx.Play(boy.ear, "coin", .45f, won == 10 ? 1.3f : won == 500 ? .9f : 1.1f); if (won == 500) { NamEol(2, 1.6f); DnMalhae(me, Malssi.Get("나", "오백원", "Dongne")); } } me.act.Off(); yield return Over_(.22f, u => Son1(me, 0, Vector3.Lerp(c, Rest_(me, 0), Ease_(u)), 1 - u)); Son1(me, 0, Rest_(me, 0), 0); Free(); dnGo = false;
    }

#if MAKCHA_TEST
    // 두 창: 손 들고 있는 방장 곁을 손님이 뛰어 지나감, 방장이 떨군 탱탱볼을 손님이 밟음, 방장이 개평 뿌리고 손님이 주움, 방장 만세를 손님이 따라 함
    IEnumerator JangSiheom()
    {
        if (dongW == "mul") { yield return new WaitForSeconds(6); var o_ = NamB(NaB == 0 ? 1 : 0); if (NaB != 0) { me.Put(new Vector3(2, Here_, 0), 200); yield return new WaitForSeconds(1); eye.Fix(new Vector3(1.2f, Here_ + 1.0f, -3.2f), new Vector3(1.4f, Here_ + .65f, 0), 40); } if (NaB == 0 && o_) { me.Put(new Vector3(.9f, Here_, 0), 190); yield return new WaitForSeconds(1); StartCoroutine(UyuHeureum(me)); yield return new WaitForSeconds(2); foreach (var b_ in new[] { o_, me }) { var q_ = b_.transform.position + Vector3.up * .8f; Pungdeong.Tteojim(boy, q_, Vector3.up, new Color32(240, 90, 90, 255)); Meok.teojim?.Invoke(q_); yield return new WaitForSeconds(3); } } yield break; }
        yield return new WaitForSeconds(3); bool na = Jeonseon.Na == 0; var c = Guyeok == "Un" ? UnGeot.P(-2, Here_, 0) : me.transform.position; while (!NamB(na ? 1 : 0)) yield return null; var W = UnityEngine.InputSystem.Key.W; var Sh = UnityEngine.InputSystem.Key.LeftShift; StartCoroutine(DnJjik("장난", 60)); jangBot = 1;
        IEnumerator Ttwi(Vector3 a, Vector3 b, float sec) { me.Put(a, Yaw_(Ground(b - a))); boy.cam.yaw = Yaw_(Ground(b - a)); boy.cam.Jump(); yield return null; for (float t = 0; t < sec && !dnGo && Ground(b - me.transform.position).magnitude > .5f; t += Time.deltaTime) { IyTest.Keys(W, Sh); yield return null; } IyTest.Keys(); }
        if (na) { me.Put(c, 200); boy.cam.yaw = 20; boy.cam.Jump(); yield return new WaitForSeconds(5); dnGo = true; Lock(); yield return NamSonnaem(NamB(1), 1); Note("손 내림"); } else { while (!sonDa.ContainsKey(0)) yield return null; yield return new WaitForSeconds(.8f); yield return Ttwi(c + new Vector3(.6f, 0, -6), c + new Vector3(.6f, 0, 5), 4); yield return new WaitForSeconds(3); }
        yield return new WaitForSeconds(na ? 1 : 2); if (na) { DnDeulgi(8); yield return new WaitForSeconds(.6f); var o = sonGong; if (o != null) { o.t.position = c + new Vector3(.6f, .04f, 1); DnNoha(o, c + new Vector3(.6f, .04f, 1), Vector3.zero); } yield return new WaitForSeconds(6); } else { Gong1 tb = null; for (float t = 0; t < 12 && tb == null; t += Time.deltaTime) { tb = gongDa.Find(q => q.m.k == 8 && !q.deun && q.g != null); yield return null; } yield return new WaitForSeconds(1.2f); Note($"탱탱볼 {(tb?.g != null ? tb.g.P : default)}"); yield return Ttwi(c + new Vector3(.6f, 0, -4), c + new Vector3(.6f, 0, 5), 4); yield return new WaitForSeconds(3); }
        if (na) { me.Put(c, 0); boy.cam.yaw = 0; boy.cam.Jump(); yield return null; if (Purse.Won < 1000) Purse.Money(2000); GaepDwae(1000); Note($"개평 {gaepN} 돈 {Purse.Won}"); yield return new WaitForSeconds(7); Note($"뿌린 뒤 돈 {Purse.Won}"); } else { me.Put(c + new Vector3(.5f, 0, 4), 180); boy.cam.yaw = 180; boy.cam.Jump(); for (float t = 0; t < 15 && !donDa.Exists(q => q.kind == 3 && q.t <= 0); t += Time.deltaTime) yield return null; Note($"줍기 앞 돈 {Purse.Won}"); yield return new WaitForSeconds(1.3f); for (float t = 0; t < 7; t += Time.deltaTime) { Don1 d = donDa.Find(q => q.kind == 3 && q.t <= 0 && q.mo); if (d != null && !dnGo) { var v = Ground(d.p - me.transform.position); if (v.magnitude < .7f) donBot = true; else { boy.cam.yaw = Yaw_(v); IyTest.Keys(W); } } else IyTest.Keys(); yield return null; } IyTest.Keys(); Note($"주운 뒤 돈 {Purse.Won}"); }
        if (na) { yield return new WaitForSeconds(1.5f); DnGam(me, 0, (int)Gm.Manse); } else me.Put(c + new Vector3(-1.6f, 0, .6f), 90); yield return new WaitForSeconds(6); Note("장난 끝");
    }
#endif

    // ── 놀래키기 ── 앉은 채로 손뼉을 짝. 판에 앉은 둘 다 깜짝 놀라 손이 튐
    int nollaPan = -1; void NollaeGi(GuPan p) { nollaPan = p.jang; Jeonseon.Bonae(84, null, p.jang); Jeonseon.Bonae(84, null, p.foe); DnMalhae(me, Malssi.Get("나", "놀래키기", "Dongne"), 3); StartCoroutine(NollaJjak()); }
    IEnumerator NollaJjak() { yield return Over_(.12f, u => { Son1(me, 0, Nae(me, Mathf.Lerp(.24f, .02f, u * u), .62f, .24f), 1); Son1(me, 1, Nae(me, Mathf.Lerp(-.24f, -.02f, u * u), .62f, .24f), 1); }); Sfx.Play(boy.ear, "chak", .8f, 1.05f); if (me.jit) me.jit.Bump(me.transform.forward, .3f); yield return Over_(.3f, u => { for (int i = 0; i < 2; i++) Son1(me, i, Vector3.Lerp(Nae(me, i == 0 ? .02f : -.02f, .62f, .24f), Rest_(me, i), Ease_(u)), 1 - Ease_(u)); }); for (int i = 0; i < 2; i++) Son1(me, i, Rest_(me, i), 0); }
}
#endif
