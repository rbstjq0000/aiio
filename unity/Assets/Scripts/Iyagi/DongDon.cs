#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네에서 돈 버는 일. 빈 병 줍기, 떨어진 동전 줍기, 심부름. 다 짧고 운이 섞임
//   병이랑 동전은 모두가 같은 것을 봄. 누가 가져가면 없어지고 한참 뒤에 딴 데 또 생김(편지 49)
//   심부름은 들고 가는 것이 흔들림. 갑자기 뛰거나 꺾으면 미끄러지고, 남이 툭 치면 더 크게 흔들림. 쏟으면 모두한테 보임(편지 50번대는 축구라 48)
public partial class Iyagi
{
    class Don1 { public string s; public int i, kind, beon, id; public Vector3 p; public Vector3? nal; public float t; public Transform mo; }      // kind 0 소주병, 1 맥주병, 2 떨어진 동전, 3 개평. t는 다시 나올 때까지 남은 초
    static readonly List<Don1> donDa = new List<Don1>(); static readonly Dictionary<string, (int byeong, int don)> DonMyeot = new Dictionary<string, (int, int)> { { "Maeul", (6, 6) } };
    static void DonGeolgi()
    {
        Jeonseon.Deutgi[49] = (from, r) => { var s = r.ReadString(); int i = r.ReadByte(), k = r.ReadByte(), beon = r.ReadInt32(); var p = r.V3(); float t = r.ReadSingle(); if (se == null) return; var d = donDa.Find(q => q.s == s && q.i == i); if (d == null) donDa.Add(d = new Don1 { s = s, i = i, beon = -1 }); if (beon < d.beon || beon == d.beon && from >= d.id) return; if (d == donNae && beon == d.beon) donJim = true; d.kind = k; d.beon = beon; d.id = from; d.p = p; d.t = t; DonChiwo(d); };
        Jeonseon.Deutgi[48] = (from, r) => { int k = r.ReadSByte(); var p = r.V3(); var v = r.V3(); if (one && dong && NamB(from)) one.SimSsot(k, p, v); };
        Jeonseon.Wasseo += id => { if (Jeonseon.Bang && dong) foreach (var d in donDa) DonAl(d, id); };
    }
    static Don1 donNae; static bool donJim;      // 내가 지금 줍는 것. 둘이 거의 같이 눌렀는데 번호가 밀리면 donJim
    static void DonAl(Don1 d, int to = -1) { if (MulBo_) Jeonseon.Bonae(49, w => { w.Write(d.s); w.Write((byte)d.i); w.Write((byte)d.kind); w.Write(d.beon); w.Sseu(d.p); w.Write(d.t); }, to); }
    static void DonChiwo(Don1 d) { if (d.mo) Destroy(d.mo.gameObject); d.mo = null; }
    // 동전이 떨어져 있을 만한 데. 거꾸로 매달리는 철봉 밑, 그네, 구름사다리, 공중전화랑 기계 앞
    List<(Vector3 p, float x, float z)> donGot; List<(Vector3 p, float x, float z)> DonGot()
    {
        if (donGot != null) return donGot; donGot = new List<(Vector3, float, float)>(); void N(Vector3 p, float x, float z) => donGot.Add((p, x, z));
        if (scene == "Maeul") { var o = EolMap.NolJa; foreach (float z in new[] { -2.1f, -3.5f, -4.9f }) N(o + new Vector3(-7, 0, z), .45f, .5f); N(o + new Vector3(6.125f, 0, .7f), .3f, 1.2f); N(o + new Vector3(.525f, 0, 4.725f), 1, .35f); foreach (float x in new[] { 20.05f, 18.55f, 17.05f }) N(UnGeot.P(x, 0, -14.6f), .5f, .45f); N(UnGeot.P(13.65f, 0, -14.1f), .8f, .3f); foreach (var g in Gigu.geunes) N(Ground(g.at), .45f, .6f); }
        foreach (var t in FindObjectsByType<Thing>(FindObjectsSortMode.None)) if (t is Ppop or Jeonhwa or Dolju or Mokma or Bench) N(Ground(t.transform.position), .8f, .8f); return donGot;
    }
    bool DonBin(Vector3 p, float r) { foreach (var d in donDa) if (d.s == scene && d.t <= 0 && Ground(d.p - p).magnitude < r) return false; return true; }
    bool DonBadak(ref Vector3 p) { if (!Matmap.Raycast(p + Vector3.up * .7f, Vector3.down, out var h, 2, ~0, QueryTriggerInteraction.Ignore) || Mathf.Abs(h.point.y - p.y) > .25f) return false; p.y = h.point.y; return true; }
    // 병은 벽 밑이나 구석에, 동전은 위에 적은 데에
    Vector3 DonJari(int kind)
    {
        Vector3 q = default; if (kind == 2) { var l = DonGot(); for (int n = 0; n < 120 && l.Count > 0; n++) { var (c, x, z) = l[Random.Range(0, l.Count)]; var p = c + new Vector3(Random.Range(-x, x), 0, Random.Range(-z, z)); if (!Gil.Open(p)) continue; q = p; if (DonBin(p, 2.5f) && DonBadak(ref p)) return p; } return q; }
        for (int n = 0; n < 160; n++)
        {
            bool ma = scene == "Maeul", un = ma && Random.value < .2f, dan = ma && Random.value < .45f; var p = un ? UnGeot.P(Random.Range(-27f, 27f), 0, Random.Range(-19f, 15f)) : dan ? DanP(Random.Range(-19f, 19f), 0, Random.Range(1f, 44f)) : Random.value < .3f ? new Vector3(Random.Range(-14f, 14f), 0, Random.Range(3f, 34f)) : new Vector3(Random.Range(-42f, 12f), 0, Random.Range(-1f, 7f)); if (!Gil.Open(p)) continue; q = p; bool mak = false; for (int a = 0; a < 8; a++) mak |= !Gil.Open(p + Quaternion.Euler(0, a * 45, 0) * Vector3.forward * .75f);
            if (!mak || !DonBin(p, 6)) continue; bool ap = false; foreach (var m in munDa) ap |= Ground(m.at - p).magnitude < 1.8f; if (!ap && DonBadak(ref p)) return p;
        } return q;
    }
    static int DonWon(Don1 d) { if (d.kind != 2) return 100; int h = (d.beon * 7919 + d.i * 104729 + 13) % 100; return h < 24 ? 10 : h < 50 ? 50 : h < 94 ? 100 : 500; }
    void DonYeolgi() { if (!DonMyeot.TryGetValue(scene, out var n)) return; if (!donDa.Exists(d => d.s == scene)) for (int i = 0; i < n.byeong + n.don; i++) { int k = i < n.byeong ? Random.value < .6f ? 0 : 1 : 2; var d = new Don1 { s = scene, i = i, kind = k, id = Mathf.Max(0, Jeonseon.Na), p = DonJari(k) }; donDa.Add(d); DonAl(d); } }
    void DonGajyeo(Don1 d) { donNae = d; donJim = false; d.beon++; d.id = Mathf.Max(0, Jeonseon.Na); d.t = d.kind == 3 ? 1e7f : d.kind == 2 ? Random.Range(100f, 200f) : Random.Range(70f, 130f); if (d.kind == 3) { DonAl(d); return; } if (d.kind < 2) d.kind = Random.value < .6f ? 0 : 1; d.p = DonJari(d.kind); DonAl(d); }
    void DonT(float dt) { foreach (var d in donDa) { if (d.t > 0) { d.t -= dt; continue; } if (d.s != scene || d.mo) continue; d.mo = d.kind >= 2 ? GaepDong(d) : DonByeong(d); } SimT(dt); }
    Transform DonByeong(Don1 d) { var t = DonMo.Goods_(d.kind == 0 ? "soju" : "beer"); t.name = "빈 병"; bool nup = (d.i + d.beon) % 2 == 0; t.SetPositionAndRotation(d.p + Vector3.up * (nup ? .032f : 0), Quaternion.Euler(nup ? 90 : 0, d.i * 77 + d.beon * 40, 0)); return t; }

    // 걸어 다니다 앞에 있으면 E. 눌렀으면 true. wi는 표시가 떴나
    bool DonE(Vector3 at, out bool wi)
    {
        wi = false; if (sonGong != null || dnMoim != null || TteHaneun) return false; Don1 o = null; float r = .8f; foreach (var d in donDa) { if (!d.mo || d.s != scene || d.t > 0) continue; float f = Ground(d.p - at).magnitude; if (f < r && Mathf.Abs(d.p.y - at.y) < .8f) { r = f; o = d; } } if (o == null) return false; wi = true; boy.talk.Mark(o.p + Vector3.up * (o.kind >= 2 ? .22f : .42f), "E", o.kind >= 2 ? "줍기" : "빈 병 줍기"); if (!Pad.Use && !donBot) return false; donBot = false; StartCoroutine(o.kind >= 2 ? GaepJup(o) : DonJupgi(o)); return true;
    }
    bool donBot;
    IEnumerator DonJupgi(Don1 d)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); var g = d.mo; d.mo = null; int kind = d.kind; DonGajyeo(d); var to = g.position; var v = Ground(to - me.transform.position); if (v.magnitude > .42f) { me.Go(to - v.normalized * .36f, Yaw_(v)); for (float t = 0; t < 1.2f && me.Going; t += Time.deltaTime) yield return null; me.Halt(); } me.Turn(Yaw_(v)); me.act.Go(Acting.Pick, 3.2f); float mok = kind == 0 ? .175f : .205f; var a = me.act.Palm; yield return Over_(.34f, u => Son1(me, 0, Vector3.Lerp(a, g.position + g.up * mok, Ease_(u)), Mathf.Min(1, u * 2))); Sfx.Play(boy.ear, "glass", .5f, .7f);
        var q0 = g.rotation; var p0 = g.position; me.act.Off(); yield return Over_(.5f, u => { var s = Nae(me, .15f, .58f, .16f); Son1(me, 0, Vector3.Lerp(p0 + q0 * Vector3.up * mok, s, Ease_(u)), 1); var q1 = Quaternion.AngleAxis(9 * Mathf.Sin(u * 6) * (1 - u), me.transform.right) * me.transform.rotation; g.rotation = Quaternion.Slerp(q0, q1, Ease_(Mathf.Min(1, u * 2))); g.position = (me.act.reach) - g.up * mok; }); yield return new WaitForSeconds(.15f); Destroy(g.gameObject); donNae = null; if (donJim) { Son1(me, 0, Rest_(me, 0), 0); Free(); dnGo = false; yield break; } Purse.Bottle(kind); DnJeojang(); Son1(me, 0, Rest_(me, 0), 0); if (Purse.Bottles == 1) DnMalhae(me, Malssi.Get("나", "병주움", "Dongne")); Free(); dnGo = false;
    }

    // ── 심부름 ── 슈퍼 할머니가 들려 보내는 것. 달고나 아저씨한테 갖다주면 돈을 줌
    public const int Dubu = -3, Gyeran = -4, Bori = -5; static float simSwim; static int simN; class Nae1 { public Transform t; public Vector2 o, v; public Vector3 p0; public bool na; } readonly List<Nae1> simM = new List<Nae1>(); Vector3 simP, simV, simA; float simT, simMul, simHeun; Transform simBada, simMulM; bool simKkeut; public static bool SimDa(int k) => k <= Dubu && k >= Bori;
    static string SimI(int k) => k == Dubu ? "두부" : k == Gyeran ? "계란" : "보리차";
    bool SimJung => sonGong != null && SimDa(sonGong.m.k);
    void SimNota() { if (scene != "Maeul" || !boy.lady) return; var o = new GameObject("심부름").AddComponent<Simbureum>(); o.transform.position = boy.lady.transform.position; o.word = "심부름 하기"; o.near = .6f; o.i = this; kept.Add(o); foreach (var a in FindObjectsByType<Ajeossi>(FindObjectsSortMode.None)) if (a.name == "ajeo" && (!simBada || a.transform.position.x < simBada.position.x)) simBada = a.transform; if (simBada) Note($"심부름 할머니 {boy.lady.transform.position} 아저씨 {simBada.position} 앞 {Gil.Near(simBada.position)}"); }
    public class Simbureum : Thing
    {
        public Iyagi i; public override Vector3 Mark => transform.position + Vector3.up * 1.62f; public override float Far(Vector3 who) { if (!i || Purse.Bottles > 0 || i.sonGong != null || i.TteHaneun || Time.time < simSwim || !i.simBada) return 99; var d = who - transform.position; d.y = 0; return Mathf.Max(0, d.magnitude - .95f) + .04f; }
        public override IEnumerator Use(Toucher t)
        {
            var d = t.transform.position - transform.position; d.y = 0; yield return t.Go(transform.position + d.normalized * .95f, Quaternion.LookRotation(-d).eulerAngles.y); int k = Dubu - simN++ % 3; var b = All.Find(q => q && q.folk == t.lady); t.Lady(true, Malssi.Get("할머니", SimI(k), "Dongne")); yield return new WaitForSeconds(.5f); var m = se.Neoki(k, i.scene, i.SimJari(me), "나"); m.deun = "나"; i.DnNoki(m); var o = i.sonGong; if (o == null) yield break; o.won = 1; MulDa(m); var p0 = t.lady.transform.position + Vector3.up * .95f - d.normalized * -.28f; Sfx.Play(t.ear, "tok", .3f, .8f); for (float x = 0; x < .55f; x += Time.deltaTime) { o.t.position = Vector3.Lerp(p0, i.SimJari(me), Mathf.SmoothStep(0, 1, x / .55f)); i.DnJapgi(me, o, o.t.position, Mathf.Clamp01(x * 2.5f)); yield return null; } o.won = 0; i.SimSijak(); yield return new WaitForSeconds(.9f);
        }
    }
    void SimSijak() { simM.Clear(); simMulM = null; foreach (Transform c in sonGong.t.GetChild(0)) { if (c.name == "내용물") simM.Add(new Nae1 { t = c, p0 = c.localPosition }); if (c.name == "물") simMulM = c; } simP = me.transform.position; simV = simA = Vector3.zero; simT = 0; simMul = 1; simHeun = simMax = 0; simKkeut = false; }
    // 누가 쳤을 때
    void SimKkwang(Vector3 d, float s) { if (!SimJung || simKkeut) return; var q = Quaternion.Inverse(sonGong.t.rotation) * d.normalized; foreach (var n in simM) n.v += new Vector2(q.x, q.z) * s * Random.Range(.8f, 1.2f); simHeun += s * 1.5f; }
    // 쟁반은 오른쪽으로 내밀어 들고, 카메라도 오른쪽 어깨 위로 넘어와서 담긴 게 보임
    Vector3 SimJari(Baeu b) => Nae(b, .175f, .74f, .26f); float simCam, simDist; static readonly Vector3 SimAim = new Vector3(0, 1.05f, 0);
    void SimCam(float dt)
    {
        bool on = SimJung && !simKkeut; var c = boy.cam; if (!on && simCam <= 0) return; if (on && simCam <= 0) simDist = c.dist; float a = simCam; simCam = Mathf.MoveTowards(simCam, on ? 1 : 0, dt * 1.6f); float u = Ease_(simCam); if (on && a < 1) { c.pitch = Mathf.Lerp(c.pitch, 23, 1 - Mathf.Exp(-5 * dt)); c.dist = Mathf.Lerp(c.dist, 2.35f, 1 - Mathf.Exp(-5 * dt)); } if (!on) c.dist = Mathf.Lerp(c.dist, simDist, 1 - Mathf.Exp(-5 * dt)); c.aim = SimAim + Quaternion.Euler(0, c.yaw, 0) * new Vector3(.44f, .16f, 0) * u;
    }
    void SimT(float dt)
    {
        SimCam(dt);
        if (!SimJung || simKkeut || dt <= 0) return; var o = sonGong; if (o.won > 0) return; simT += dt; var v = (me.transform.position - simP) / dt; simP = me.transform.position; if (v.magnitude > 8) return; v.y = 0; simA = (v - simV) / .30f; simV += (v - simV) * (1 - Mathf.Exp(-dt / .30f)); var q = Quaternion.Inverse(o.t.rotation); var l = q * simA; var mi = Vector2.ClampMagnitude(-new Vector2(l.x, l.z), 16); simMax = Mathf.Max(simMax, mi.magnitude); float geot = me.folk.speed; int k = o.m.k, n = Mathf.Max(1, Mathf.CeilToInt(dt * 200)); float h = dt / n;
        if (simBada) { boy.talk.Pyo(simBada.position + Vector3.up * 1.95f, "달고나 아저씨"); var d0 = Ground(simBada.position - me.transform.position); if (d0.magnitude < 2.1f && Bin && !dnGo) { StartCoroutine(SimJugi()); return; } }
        if (k == Bori)      // 물은 그릇 안에서 출렁. 가장자리를 넘은 만큼 쏟김
        {
            float want = mi.magnitude * .030f + Mathf.Max(0, geot - 1.5f) * .05f; simHeun = Mathf.MoveTowards(simHeun, want, dt * (want > simHeun ? 1.4f : .30f)); float neom = simHeun - (.16f + .30f * (1 - simMul)); if (neom > 0) { simMul = Mathf.Max(0, simMul - neom * dt * 1.1f); if ((simSo -= dt) < 0) { simSo = .22f; SimSsot_(-9, o.t.position + o.t.rotation * new Vector3(mi.x, 0, mi.y).normalized * .09f, simV + Vector3.up * .6f); Sfx.Play(boy.ear, "jjuk", .3f, 1.4f); } }
            if (simMulM) { var ti = new Vector3(mi.y, 0, -mi.x) * 2.2f + new Vector3(Mathf.Sin(Time.time * 11), 0, Mathf.Cos(Time.time * 9)) * simHeun * 26; simMulM.localRotation = Quaternion.Slerp(simMulM.localRotation, Quaternion.Euler(Vector3.ClampMagnitude(ti, 17)), 1 - Mathf.Exp(-12 * dt)); simMulM.localPosition = new Vector3(0, Mathf.Lerp(-.018f, .018f, simMul), 0); simMulM.localScale = new Vector3(Mathf.Lerp(.5f, 1, simMul), 1, Mathf.Lerp(.5f, 1, simMul)); } if (simMul < .12f) StartCoroutine(SimMang()); return;
        }
        float R = k == Dubu ? .062f : .078f; foreach (var x in simM)
        {
            if (x.na) continue; for (int j = 0; j < n; j++) { if (k == Dubu) { float him = mi.magnitude - 6.5f; if (him > 0) x.v += mi.normalized * (him * .35f * h); else if (x.v.magnitude < .004f) { x.v = Vector2.zero; x.o = Vector2.MoveTowards(x.o, Vector2.zero, geot < .2f ? .035f * h : .009f * h); } x.v = Vector2.MoveTowards(x.v, Vector2.zero, .30f * h); } else { x.v += (mi * .16f - x.o * 34 - x.v * 2.6f) * h; x.v += Random.insideUnitCircle * geot * .020f * Mathf.Sqrt(h); foreach (var y in simM) { if (y == x || y.na) continue; var e = (x.p0.XZ() + x.o) - (y.p0.XZ() + y.o); float d = e.magnitude; if (d < .046f && d > .0001f) { var u = e / d; x.o += u * (.046f - d) * .5f; y.o -= u * (.046f - d) * .5f; float vn = Vector2.Dot(x.v - y.v, u); if (vn < 0) { x.v -= u * vn * .9f; y.v += u * vn * .9f; if (vn < -.10f && simSo <= 0) { simSo = .1f; Sfx.Play(boy.ear, "clack", Mathf.Clamp01(-vn) * .5f, 1.9f); } } } } } x.o += x.v * h; }
            var at = x.p0.XZ() + x.o; if (at.magnitude > R) { x.na = true; var w = o.t.TransformPoint(new Vector3(at.x, .02f, at.y)); x.t.gameObject.SetActive(false); SimSsot_(k, w, simV + o.t.rotation * new Vector3(x.v.x, .4f, x.v.y)); me.Face(3); if (me.jit) me.jit.Play("움찔"); } else { x.t.localPosition = new Vector3(at.x, x.p0.y + (k == Gyeran ? at.sqrMagnitude * 2.2f : 0), at.y); if (k == Gyeran) x.t.localRotation = Quaternion.Euler(at.y * 1900, x.p0.x * 900, -at.x * 1900); }
        } simSo -= dt; if (simM.TrueForAll(x => x.na)) StartCoroutine(SimMang());
    }
    float simSo, simMax; float SimNameum => sonGong == null ? 0 : sonGong.m.k == Bori ? simMul : simM.Count == 0 ? 0 : simM.FindAll(x => !x.na).Count / (float)simM.Count;
    void SimChiwo() { var o = sonGong; if (o == null) return; int id = o.m.id; if (MulBo_) Jeonseon.Bonae(21, w => w.Write(id)); MulEops(id); }
    IEnumerator SimMang() { simKkeut = true; simSwim = Time.time + 25; dnGo = true; Lock(); DnKeys(); me.Face(4); yield return new WaitForSeconds(.5f); DnMalhae(me, Malssi.Get("나", "쏟음", "Dongne")); me.act.Go(Acting.Sulk, 2.4f); yield return new WaitForSeconds(1.6f); Note($"심부름 쏟음 {simT:0.0}초 쏠림 {simMax:0.0}"); SimChiwo(); me.act.Off(); me.Face(0); Free(); dnGo = false; }
    IEnumerator SimJugi()
    {
        simKkeut = true; dnGo = true; Lock(); DnKeys(); var o = sonGong; float na = SimNameum; var d = Ground(simBada.position - me.transform.position); me.Turn(Yaw_(d)); yield return new WaitForSeconds(.25f); o.won = 1; var p0 = o.t.position; var p1 = Vector3.Lerp(p0, simBada.position + Vector3.up * p0.y, .32f); p1.y = p0.y + .12f; yield return Over_(.4f, u => { o.t.position = Vector3.Lerp(p0, p1, Ease_(u)); DnJapgi(me, o, o.t.position, 1); });
        int won = o.m.k == Gyeran ? Mathf.RoundToInt(na * 4) * 80 : Mathf.Max(50, Mathf.RoundToInt(na * 30) * 10); if (simT < 22 && na > .9f) won += 100; Sfx.Play(boy.ear, "tok", .3f, .9f); SimChiwo(); string ttae = na > .9f ? "받음" : "모자람"; Transform mr = null; foreach (var t in simBada.GetComponentsInChildren<Transform>()) if (t.name == "Head") mr = t; boy.talk.Tell(mr ? mr : simBada, Malssi.Neo(Malssi.Get("아저씨", ttae, "Dongne"), won.ToString()));
        yield return new WaitForSeconds(.8f); var c = DonMo.Goods_("c100"); c.localScale = Vector3.one * 1.3f; var a = simBada.position + d.normalized * -.30f + Vector3.up * 1.0f; var b = Nae(me, .08f, .80f, .24f); yield return Over_(.4f, u => { c.position = Vector3.Lerp(a, b, u) + Vector3.up * .08f * Mathf.Sin(u * 3.14f); Son1(me, 0, Vector3.Lerp(Rest_(me, 0), b, Mathf.Min(1, u * 1.6f)), 1); }); Destroy(c.gameObject); Sfx.Play(boy.ear, "coin", .5f); Purse.Money(won); DnJeojang(); me.Face(won >= 300 ? 2 : 1); simSwim = Time.time + 40; Note($"심부름 {na:0.00} {simT:0.0}초 {won}원 쏠림 {simMax:0.0} 돈 {Purse.Won}"); yield return Over_(.25f, u => Son1(me, 0, Vector3.Lerp(b, Nae(me, .15f, .42f, .04f), u), 1 - u * .5f)); Son1(me, 0, Rest_(me, 0), 0); yield return new WaitForSeconds(.5f); me.Face(0); Free(); dnGo = false;
    }
    void SimSsot_(int k, Vector3 p, Vector3 v) { SimSsot(k, p, v); if (MulBo_) Jeonseon.Bonae(48, w => { w.Write((sbyte)k); w.Sseu(p); w.Sseu(v); }); }
    void SimSsot(int k, Vector3 p, Vector3 v) { StartCoroutine(Ssot(k, p, v)); }
    // 쏟긴 것. 떨어져서 터지고 잠깐 남았다 사라짐
    IEnumerator Ssot(int k, Vector3 p, Vector3 v)
    {
        float y = p.y - .7f; if (Matmap.Raycast(p, Vector3.down, out var h, 3, 1, QueryTriggerInteraction.Ignore)) y = h.point.y; var all = new List<Transform>(); if (k == -9) { var l = new List<(Transform t, Vector3 v)>(); for (int i = 0; i < 4; i++) { var b = Dong("방울", Stuff.One.Ball, Stuff.One.Plain(BoriC, .85f), p, Vector3.one * Random.Range(.008f, .016f)); l.Add((b, v + Random.insideUnitSphere * .35f)); } for (float t = 0; t < 1; t += Time.deltaTime) { bool da = true; for (int i = 0; i < l.Count; i++) { var (b, w) = l[i]; if (b.position.y <= y + .002f) { b.localScale = new Vector3(.05f, .002f, .05f); b.position = new Vector3(b.position.x, y + .002f, b.position.z); continue; } da = false; w.y -= 9.8f * Time.deltaTime; b.position += w * Time.deltaTime; l[i] = (b, w); } if (da) break; yield return null; } foreach (var (b, _) in l) all.Add(b); }
        else
        {
            var m = k == Dubu ? Dong("두부", SimMo.Ne(.0f), Stuff.One.Plain(DubuC, .35f), p, SimMo.DubuK) : Dong("알", Stuff.One.Ball, Stuff.One.Plain(AlC, .4f), p, SimMo.AlK); for (float t = 0; t < 1.2f && m.position.y > y + .012f; t += Time.deltaTime) { v.y -= 9.8f * Time.deltaTime; m.position += v * Time.deltaTime; m.Rotate(260 * Time.deltaTime, 0, 90 * Time.deltaTime); yield return null; } var g = new Vector3(m.position.x, y, m.position.z); Destroy(m.gameObject); var bb = NamApae(9); Sfx.Play(boy.ear, k == Dubu ? "jjeok" : "clack", .6f, k == Dubu ? .8f : 1.3f);
            if (k == Dubu) for (int i = 0; i < 9; i++) { var o = Random.insideUnitCircle * .075f; var b = Dong("두부", SimMo.Ne(i), Stuff.One.Plain(DubuC, .35f), g + new Vector3(o.x, .006f, o.y), new Vector3(Random.Range(.020f, .046f), Random.Range(.010f, .020f), Random.Range(.020f, .040f))); b.rotation = Quaternion.Euler(Random.Range(-14, 14), Random.Range(0, 360), Random.Range(-14, 14)); all.Add(b); }
            else { var w = Dong("흰자", Stuff.One.Ball, Stuff.One.Plain(new Color32(236, 232, 210, 255), .9f), g + Vector3.up * .001f, new Vector3(.13f, .006f, .11f)); var n = Dong("노른자", Stuff.One.Ball, Stuff.One.Plain(new Color32(244, 170, 40, 255), .9f), g + Vector3.up * .005f, new Vector3(.042f, .020f, .042f)); all.Add(w); all.Add(n); for (int i = 0; i < 5; i++) { var o = Random.insideUnitCircle * .08f; var b = Dong("껍데기", Stuff.One.Ball, Stuff.One.Plain(AlC, .4f), g + new Vector3(o.x, .004f, o.y), new Vector3(.020f, .006f, .014f)); b.rotation = Quaternion.Euler(Random.Range(-30, 30), Random.Range(0, 360), 0); all.Add(b); } }
        }
        yield return new WaitForSeconds(12); var s0 = all.ConvertAll(t => t ? t.localScale : Vector3.zero); for (float t = 0; t < 1; t += Time.deltaTime) { for (int i = 0; i < all.Count; i++) if (all[i]) all[i].localScale = s0[i] * (1 - t); yield return null; } foreach (var t in all) if (t) Destroy(t.gameObject);
    }
    static readonly Color32 DubuC = new Color32(247, 240, 222, 255), AlC = new Color32(206, 150, 108, 255), BoriC = new Color32(150, 88, 36, 255), SteinC = new Color32(190, 196, 202, 255);
    static Transform Dong(string n, Mesh m, Material mt, Vector3 p, Vector3 s, Transform up = null) { var g = new GameObject(n); g.transform.SetParent(up, false); g.transform.localPosition = p; g.transform.localScale = s; g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mt; return g.transform; }
    // 쟁반이나 대접에 담긴 것
    static Transform SimMul_(int k)
    {
        var up = new GameObject(SimI(k)).transform; var st = Stuff.One.Plain(SteinC, .82f); if (k == Bori) { Dong("대접", SimMo.Daejeop, Stuff.One.Plain(new Color32(236, 236, 228, 255), .8f), Vector3.zero, Vector3.one, up); Dong("물", SimMo.Won, Stuff.One.Plain(BoriC, .95f), new Vector3(0, .018f, 0), Vector3.one, up); } else Dong("쟁반", SimMo.Jaengban, st, Vector3.zero, Vector3.one, up);
        if (k == Dubu) Dong("내용물", SimMo.Ne(0), Stuff.One.Plain(DubuC, .35f), new Vector3(0, .029f, 0), SimMo.DubuK, up); if (k == Gyeran) foreach (var (x, z) in new[] { (.028f, .026f), (-.029f, .027f), (.027f, -.028f), (-.028f, -.027f) }) Dong("내용물", Stuff.One.Ball, Stuff.One.Plain(AlC, .4f), new Vector3(x, .025f, z), SimMo.AlK, up); return up;
    }
}
static class SimMo
{
    public static readonly Vector3 DubuK = new Vector3(.092f, .050f, .072f), AlK = new Vector3(.042f, .042f, .055f); static Mesh jb, dj, wo; static readonly Dictionary<int, Mesh> ne = new Dictionary<int, Mesh>(); public static Vector2 XZ(this Vector3 v) => new Vector2(v.x, v.z);
    public static Mesh Jaengban => jb ? jb : jb = Dol((0, 0), (.088f, 0), (.108f, .013f), (.113f, .014f), (.113f, .011f), (.090f, -.003f), (0, -.003f)); public static Mesh Daejeop => dj ? dj : dj = Dol((0, -.026f), (.050f, -.024f), (.082f, .002f), (.096f, .032f), (.100f, .033f), (.100f, .029f), (.085f, -.004f), (.052f, -.032f), (.038f, -.033f), (.036f, -.040f), (0, -.040f)); public static Mesh Won => wo ? wo : wo = Dol((0, 0), (.092f, 0));
    // 옆모습을 한 바퀴 돌린 것. 꺾인 데는 점을 따로 둬서 모서리가 섬
    static Mesh Dol(params (float r, float y)[] l) { const int N = 40; var v = new List<Vector3>(); var t = new List<int>(); for (int j = 0; j + 1 < l.Length; j++) { int b = v.Count; for (int i = 0; i <= N; i++) { float a = i * 2 * Mathf.PI / N; var d = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); v.Add(d * l[j].r + Vector3.up * l[j].y); v.Add(d * l[j + 1].r + Vector3.up * l[j + 1].y); } for (int i = 0; i < N; i++) { int q = b + i * 2; t.AddRange(new[] { q, q + 1, q + 3, q, q + 3, q + 2 }); } } var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.SetUVs(0, v.ConvertAll(x => new Vector2(x.x, x.z))); m.RecalculateNormals(); m.RecalculateBounds(); return m; }
    // 모서리 둥근 네모. 씨앗이 0이 아니면 뜯긴 것처럼 울퉁불퉁
    public static Mesh Ne(float ssi) { int s = (int)ssi; if (ne.TryGetValue(s, out var m) && m) return m; const int N = 8; var v = new List<Vector3>(); var t = new List<int>(); foreach (var d in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back }) { var a = new Vector3(d.y, d.z, d.x); var b = Vector3.Cross(d, a); int o = v.Count; for (int y = 0; y <= N; y++) for (int x = 0; x <= N; x++) { var p = d + a * (x * 2f / N - 1) + b * (y * 2f / N - 1); var c = new Vector3(Mathf.Clamp(p.x, -.88f, .88f), Mathf.Clamp(p.y, -.88f, .88f), Mathf.Clamp(p.z, -.88f, .88f)); p = c + (p - c).normalized * .12f; if (s > 0) p *= 1 + .22f * (Mathf.PerlinNoise(p.x * 1.7f + s * 9, p.z * 1.7f + p.y) - .5f); v.Add(p * .5f); } for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { int q = o + y * (N + 1) + x; t.AddRange(new[] { q, q + 1, q + N + 2, q, q + N + 2, q + N + 1 }); } } m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.SetUVs(0, v.ConvertAll(x => new Vector2(x.x, x.z))); m.RecalculateNormals(); m.RecalculateBounds(); return ne[s] = m; }
}

// 빈 병이랑 동전 모양
public static class DonMo
{
    public static Transform Goods_(string n) { var g = new GameObject(n); g.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Goods(n); g.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.goodsMat; return g.transform; }
    public static Transform Dongjeon(int won) { var t = Goods_(won >= 500 ? "c500" : "c100"); var b = t.GetComponent<MeshFilter>().sharedMesh.bounds.size; float d = won == 500 ? .0265f : won == 100 ? .024f : won == 50 ? .0216f : .0229f; t.localScale = Vector3.one * (d * 1.25f / Mathf.Max(b.x, .001f)); if (won == 10) { var r = t.GetComponent<MeshRenderer>(); r.sharedMaterial = new Material(r.sharedMaterial); r.sharedMaterial.SetColor("_BaseColor", new Color(.86f, .52f, .26f)); } return t; }
}
#endif
#if EOL && MAKCHA_TEST && IYAGI
public partial class Iyagi
{
    // dongW: byeong 병, dong 동전(dongjeon이면 동전 자리마다 사진), sim 심부름(simG면 뛰어서)
    IEnumerator DonGaja(Vector3 p, float r, bool ttwi = false) { if (Jikjeop) DnBom(false); var l = Gil.Find(me.transform.position, p); float T = Time.time, ut = T, us = 0, ust = 0; var up = me.transform.position; int i = 0; bool deul = sonGong != null; while (dong && Ground(p - me.transform.position).magnitude > r && Time.time - T < 45) { var q = l != null && i < l.Count ? l[i] : p; if (Ground(q - me.transform.position).magnitude < .35f) { i++; if (l == null || i >= l.Count) q = p; } boy.cam.yaw = Mathf.MoveTowardsAngle(boy.cam.yaw, Yaw_(q - me.transform.position) + (Time.time < ust ? us : 0), 150 * Time.deltaTime); if (Ground(me.transform.position - up).magnitude > .3f) { up = me.transform.position; ut = Time.time; } if (Time.time - ut > .8f) { us = Random.value < .5f ? 80 : -80; ust = Time.time + .8f; ut = Time.time; } if (deul && sonGong == null) break; if (ttwi) IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); else IyTest.Keys(UnityEngine.InputSystem.Key.W); yield return null; if (sonGong == null && ttwi && T + 2 < Time.time && simKkeut) break; } IyTest.Keys(); yield return new WaitForSeconds(.2f); }
    IEnumerator DonSiheom()
    {
        yield return new WaitForSeconds(1); if (dongW == "mok") foreach (var q in kept) if (q) Note($"[물] {q.GetType().Name} {q.word} {q.transform.position.x:0.0} {q.transform.position.y:0.0} {q.transform.position.z:0.0}"); Note("자리 " + string.Join(" ", donDa.FindAll(d => d.s == scene).ConvertAll(d => d.kind + ":" + d.p.x.ToString("0.0") + "," + d.p.z.ToString("0.0"))));
        foreach (var w in dongW.Split('_'))
        {
            if (w == "dongjeon") { var l = new List<Vector3>(); foreach (var g in DonGot()) { int n = 0; Vector3 s = default; for (int i = 0; i < 60; i++) { var p = g.p + new Vector3(Random.Range(-g.x, g.x), 0, Random.Range(-g.z, g.z)); if (Gil.Open(p) && DonBadak(ref p)) { n++; s = p; } } Note($"[동전 자리] {g.p:0.0} {n}/60 높이 {s.y:0.00}"); if (n > 0) l.Add(s); } foreach (var d in donDa) if (d.kind == 2) l.Insert(0, d.p); foreach (var p in l) { if (Jikjeop) DnBom(false); var q = Gil.Near(p + new Vector3(.9f, 0, -1.3f)); me.Put(q, Yaw_(Ground(p - q))); boy.cam.yaw = Yaw_(Ground(p - q)); boy.cam.pitch = 24; boy.cam.Jump(); yield return new WaitForSeconds(2); } continue; }
            if (w is "byeong" or "dong") { var d = donDa.Find(q => q.s == scene && q.mo && (q.kind == 2) == (w == "dong")); if (d == null) { Note("없음 " + w); continue; } if (Jikjeop) DnBom(false); me.Put(Gil.Near(d.p + Vector3.back * .7f), 0); boy.cam.Jump(); yield return new WaitForSeconds(.6f); donBot = true; yield return new WaitForSeconds(.3f); while (dnGo) yield return null; Note($"{w} 병 {Purse.Bottles} 돈 {Purse.Won}"); yield return new WaitForSeconds(.5f); }
            else { while (Purse.Bottles > 0) Purse.Sell(); simSwim = 0; simN = w.EndsWith("1") ? 1 : w.EndsWith("2") ? 2 : 0; var s = kept.Find(q => q is Simbureum) as Simbureum; if (s == null) { Note("심부름 없음"); continue; } me.Put(Gil.Near(boy.lady.transform.position + Vector3.forward * 1.1f), 180); boy.cam.Jump(); yield return new WaitForSeconds(.4f); Lock(); yield return s.Use(boy); Free(); if (!SimJung) { Note("안 들림"); continue; } { var q = Quaternion.Euler(18, me.transform.eulerAngles.y + 150, 0); var b = me.transform.position + Vector3.up * .72f; boy.cam.shot = new Pose(b + q * Vector3.back * 1.1f, q); boy.cam.shotFov = 40; boy.cam.shooting = true; yield return new WaitForSeconds(1.2f); boy.cam.shooting = false; } yield return DonGaja(simBada.position, 1.9f, w.StartsWith("simG")); while (dnGo) yield return null; yield return new WaitForSeconds(1.5f); }
        }
    }
    IEnumerator BakkuSiheom() { Lock(); var p = new Vector3(-19.5f, Here_, 5.4f); me.Put(Gil.Near(p + (Jeonseon.Bang ? Vector3.zero : Vector3.right * .8f)), Jeonseon.Bang ? 90 : 270); boy.cam.yaw = 20; boy.cam.Jump(); Purse.Money(1000); Purse.Give(Jeonseon.Bang ? 20 : 34, 2); Free(); if (!Jeonseon.Bang) yield break; Baeu b = null; for (float t = 0; t < 30 && !(b = NamApae(1.35f)); t += Time.deltaTime) yield return null; yield return new WaitForSeconds(2); if (!b) { Note("아무도 없음"); yield break; } dnGo = true; Lock(); yield return BakkuHaja(b, NamId(b)); Free(); dnGo = false; }
}
#endif
