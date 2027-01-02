#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 떼 놀이 둘째 묶음. 숨바꼭질이랑 이어달리기. 틀은 DongTte.cs
// 숨바꼭질: 술래가 스물 세는 동안 숨음. 눈에 보이는 애를 짚으면 "찾았다!", 그다음은 집까지 달리기. 먼저 짚는 쪽이 이김. 안 들킨 애가 짚으면 잡힌 애들까지 풀림
//   술래는 집 둘레에 서 있지 못함. 못 찾겠으면 "꾀꼬리"를 불러서 숨은 애들이 손뼉을 치게 함(25초마다)
// 이어달리기: 운동장 트랙. 편마다 한 바퀴씩 돌고 바통을 넘김. Shift로 전력질주(숨을 씀), 남 뒤에 붙어 뛰면 숨이 참
// 부탁: 11 찾았다(a), 12 집 짚음, 13 꾀꼬리, 14 바통
public partial class Iyagi
{
    void TteButak2(Han h, Gi g, Gi b, int op)
    {
        if (h.n == TteN.Sum)
        {
            if (op == 11 && g.pyeon == 1 && b is { pyeon: 0, sang: 0 } && b.ban <= 0) TteBakkum(h, () => b.sang = 1);
            else if (op == 12 && g.pyeon == 1 && h.g.Exists(q => q.sang == 1)) TteBakkum(h, () => { foreach (var q in h.g) if (q.sang == 1) { q.sang = 2; g.jeom++; } SumDa(h); });
            else if (op == 12 && g.pyeon == 0 && g.sang is 0 or 1) TteBakkum(h, () => { if (g.sang == 0) foreach (var q in h.g) if (q.sang == 2) { q.sang = 0; q.ban = 5; g.jeom++; } g.sang = 4; SumDa(h); });
            else if (op == 13 && g.pyeon == 1) TteBakkum(h, () => h.mu = h.mu % 200 + 1);
        }
        else if (op == 14)
        {
            int w = g.pyeon, leg = h.jeom[w]; if (leg + 1 >= h.mu) return; var na = IeoNu(h, w, leg); var da = IeoNu(h, w, leg + 1); if (na == da || g != na && g != da) return; var x = NamBa(na.id); var y = NamBa(da.id); if (!x || !y || Ground(x.transform.position - y.transform.position).magnitude > 2.3f || ieoS[w] < (leg + 1) * IeoLap - 9) return;
            IeoJari(y.transform.position, out float s, out _); TteBakkum(h, () => h.jeom[w] = leg + 1); ieoS[w] = (leg + 1) * IeoLap + (s > IeoLap / 2 ? s - IeoLap : s); ieoW[w] = s;
        }
    }
    Baeu NamBa(int id) => id == NaB ? me : NamB(id);

    void Dallajim2(Han a, Han b, Gi na)
    {
        if (a == null) return; if (b.n == TteN.Sum && b.dan == 2 && a.dan == 2)
        {
            if (a.mu != b.mu) { Sfx.Play(boy.ear, "tak", .3f, 1.2f); sumJjak = .9f; StartCoroutine(SumJjak(b)); } foreach (var q in b.g) { var p = a.Of(q.id); var x = NamBa(q.id); if (p == null || !x || p.sang == q.sang) continue; if (q.sang == 1) { Sfx.Play(boy.ear, "slap", .5f, 1.1f); if (x == me) { ttePan?.Keuge("!"); if (me.jit) me.jit.Play("움찔"); } } if (q.sang == 4) { Sfx.Play(boy.ear, "ting", .5f); if (x == me) DnGam(me, 0, (int)Gm.Manse); } if (q.sang == 2 && x != me) Sfx.Play(boy.ear, "chak", .35f, .9f); if (q.sang == 0 && x == me) sumNagat = false; }
        }
        if (b.n == TteN.Ieo && b.dan == 2 && a.dan == 2) for (int w = 0; w < 2; w++) if (b.jeom[w] != a.jeom[w]) { Sfx.Play(boy.ear, "tok", .6f, 1.5f); ttePan?.Jeom(w); var x = IeoNu(b, w, b.jeom[w]); ieoBa[w] = 0; if (x != null && x.id == NaB && IeoNu(a, w, a.jeom[w]) != x) { ieoSum = 1; jichim = 0; if (me.jit) me.jit.Bump(me.transform.forward, .3f); } }
    }
    void Chiwo2() { foreach (var t in new[] { sumJip, ieoJul }) if (t) Destroy(t.gameObject); sumJip = ieoJul = null; for (int i = 0; i < 2; i++) if (batong[i]) { Destroy(batong[i].gameObject); batong[i] = null; } boy.walk.walkSpeed = 1.35f; boy.walk.runSpeed = tteRun0; ieoSum = 1; jichim = 0; sumJjak = 0; }

    // ── 매 장 ──
    void T2(Han h, float dt)
    {
        if (h.n == TteN.Sum)
        {
            if (Ground(me.transform.position - h.at).magnitude > 4) sumNagat = true;
            if (!sumJip) sumJip = TteDongG(h.at, .85f); boy.talk.Pyo(h.at + Vector3.up * 1.25f, "집"); foreach (var (g, b) in TteDa_()) { if (b == me) continue; if (g.sang == 1) boy.talk.Pyo(b.transform.position + Vector3.up * 1.72f, "들킴"); else if (g.sang == 2 && h.Na is { pyeon: 0, sang: 0 }) boy.talk.Pyo(b.transform.position + Vector3.up * 1.72f, "잡힘"); } if (sumJjak > 0) { sumJjak -= dt; if (h.Na is { pyeon: 1 }) foreach (var (g, b) in TteDa_()) if (g.pyeon == 0 && g.sang == 0) boy.talk.Pyo(b.transform.position + Vector3.up * 1.1f, "짝"); }
            boy.walk.walkSpeed = 1.35f; boy.walk.runSpeed = tteRun0 * (h.dan == 2 && h.Na is { pyeon: 1 } ? 1.05f : 1); return;
        }
        if (!ieoJul) ieoJul = IeoGeum(); var na = h.Na; if (h.dan == 2) IeoSem(h, dt); for (int w = 0; w < 2; w++) { var r = IeoNu(h, w, h.jeom[w]); var b = r == null ? null : NamBa(r.id); if (!b) continue; if (!batong[w]) batong[w] = Batong_(w); var t = batong[w]; ieoBa[w] += dt; if (b.folk && b.folk.palm) { var at = b.folk.palm.position; var q = Quaternion.LookRotation(b.transform.forward, Vector3.up) * Quaternion.Euler(62, 0, 0); if (ieoBa[w] < .15f) { t.position = Vector3.Lerp(t.position, at, ieoBa[w] / .15f); t.rotation = Quaternion.Slerp(t.rotation, q, .4f); } else t.SetPositionAndRotation(at, q); } }
        if (na == null) return; bool ttwi = h.dan == 2 && IeoNu(h, na.pyeon, h.jeom[na.pyeon]) == na; var da = h.jeom[na.pyeon] + 1 < h.mu ? IeoNu(h, na.pyeon, h.jeom[na.pyeon] + 1) : null; if (da != null && da != na && ttwi && NamBa(da.id) is { } db) boy.talk.Pyo(db.transform.position + Vector3.up * 1.72f, "다음"); if (!ttwi && IeoNu(h, na.pyeon, h.jeom[na.pyeon]) is { } rn && NamBa(rn.id) is { } rb && rb != me) boy.talk.Pyo(rb.transform.position + Vector3.up * 1.72f, "우리 편");
        // 숨. 있는 힘껏 뛰면 닳고, 남 바로 뒤에 붙으면 빨리 참
        if (ttwi)
        {
            bool dash = Pad.Kb != null && Pad.Kb.leftShiftKey.isPressed || Pad.Gm != null && Pad.Gm.leftStickButton.isPressed, dwi = false; foreach (var (g, b) in TteDa_()) { if (g.pyeon == na.pyeon) continue; var d = Ground(b.transform.position - me.transform.position); if (d.magnitude < 2.1f && Vector3.Angle(d, me.transform.forward) < 32) dwi = true; } jichim = Mathf.Max(0, jichim - dt); bool him = dash && ieoSum > 0 && jichim <= 0 && (Jikjeop ? me.tt.vel : boy.walk.vel).magnitude > 1; ieoSum = Mathf.Clamp01(ieoSum + dt * (him ? dwi ? -.085f : -.17f : dwi ? .20f : .055f)); if (him && ieoSum <= 0) { jichim = 2.2f; Sfx.Play(boy.ear, "whoosh", .3f, .7f); }
            float sp = jichim > 0 ? 2.5f : him ? 4.15f : 3.25f; if (ieoBa[na.pyeon] < 1.2f && h.jeom[na.pyeon] > 0) sp *= 1.12f; if (da != null && da != na && ieoS[na.pyeon] > (h.jeom[na.pyeon] + 1) * IeoLap + 7) { sp = 1.2f; boy.talk.Pyo(me.transform.position + Vector3.up * 1.72f, "바통!"); } /* 안 넘기고 지나치면 못 감 */ boy.walk.walkSpeed = boy.walk.runSpeed = sp; ttePan?.Sum_(ieoSum, jichim > 0);
        }
        else { boy.walk.walkSpeed = 1.6f; boy.walk.runSpeed = 3.4f; }
    }

    // ── 숨바꼭질 ──
    Transform sumJip; bool sumNagat; /* 집에서 한 번은 멀리 갔다 와야 짚을 수 있음 */ float sumCha, sumJjak, sumGung;
    void SumDa(Han h) { if (!h.g.Exists(q => q.pyeon == 0 && q.sang is 0 or 1)) SumPan_(h); }
    static void SumPan_(Han h) { int jap = 0, n = 0; foreach (var q in h.g) if (q.pyeon == 0) { n++; if (q.sang == 2) jap++; } TtePan(h, q => q.pyeon == 1 ? jap * 2 >= n : q.sang != 2); }
    IEnumerator SumJjak(Han h) { var l = new List<Baeu>(); foreach (var (g, b) in TteDa_()) if (g.pyeon == 0 && g.sang == 0) l.Add(b); foreach (var b in l) { Sfx.Play(b.ear, Sfx.Nae(), .9f, Random.Range(.95f, 1.1f)); yield return new WaitForSeconds(Random.Range(.03f, .12f)); } yield return new WaitForSeconds(.22f); foreach (var b in l) if (b) { Sfx.Play(b.ear, Sfx.Nae(), .8f, Random.Range(.95f, 1.1f)); yield return new WaitForSeconds(Random.Range(.03f, .1f)); } }
    // 눈에 보이나. 머리나 가슴 가운데 하나만 보여도 됨
    bool SumBoim(Baeu b) { var o = me.transform.position + Vector3.up * 1.12f; foreach (float y in new[] { 1.1f, .72f, .35f }) { var p = b.transform.position + Vector3.up * (b.head ? Mathf.Min(y, b.head.position.y - b.transform.position.y + .05f) : y); var d = p - o; bool mak = false; foreach (var q in Physics.RaycastAll(o, d.normalized, d.magnitude - .05f, ~(1 << 4), QueryTriggerInteraction.Ignore)) { var t = q.collider.transform; if (t.IsChildOf(b.transform) || t.IsChildOf(me.transform) || t.GetComponentInParent<FolkAnim>()) continue; mak = true; break; } if (!mak) return true; } return false; }
    Baeu SumNun(float gak) { Baeu o = null; var c = boy.cam.transform; foreach (var (g, b) in TteDa_()) { if (g.pyeon == 1 || g.sang != 0 || b == me) continue; var d = b.transform.position + Vector3.up * .7f - c.position; if (d.magnitude > 22) continue; float a = Vector3.Angle(d, c.forward); if (a < gak && SumBoim(b)) { gak = a; o = b; } } return o; }
    bool SumSon(Han h, Gi na, bool nul, float dt)
    {
        var d = Ground(me.transform.position - h.at); bool jip = d.magnitude < 1.25f; if (na.pyeon == 1)
        {
            sumCha -= dt; bool da = h.g.Exists(q => q.sang == 1); if (da && jip) { boy.talk.Mark(h.at + Vector3.up * .9f, "E", "짚기"); if (nul) { StartCoroutine(SumJipgi()); TteButak_(12); } DnKeys(Ks, "짚기"); return true; }
            // 집 앞에 서서 지키지는 못함. 누가 가까이 왔거나 들킨 애가 있으면 됨
            bool on = da; foreach (var (g, b) in TteDa_()) if (g.pyeon == 0 && g.sang == 0 && Ground(b.transform.position - h.at).magnitude < 7) on = true; if (!on && d.magnitude < 4.5f) { sumGung += dt; if (sumGung > 5) { var q = h.at + (d.magnitude < .1f ? me.transform.forward : d.normalized) * 4.5f; var m = Vector3.ClampMagnitude(Ground(q - me.transform.position), 2.2f * dt); if (me.cc && me.cc.enabled) me.cc.Move(m); else me.transform.position += m; } } else sumGung = 0;
            if (sumCha <= 0) DnKeys(Ks, "찾았다", "F", "꾀꼬리"); else DnKeys(Ks, "찾았다"); if (nul && tteCha <= 0) { tteCha = .7f; var b = SumNun(9); Son1(me, 0, Nae(me, .1f, 1.02f, .46f), 1); StartCoroutine(After(.45f, () => { if (me) Son1(me, 0, Rest_(me, 0), 0); })); if (b) { DnMalhae(me, "찾았다!", 3); TteButak_(11, NamId(b)); } else Sfx.Play(boy.ear, "tok", .3f, .7f); } if (Pad.Jit && sumCha <= 0) { sumCha = 25; DnMalhae(me, "못 찾겠다 꾀꼬리!", 3); TteButak_(13); } return true;
        }
        if (na.sang == 4) { DnKeys(); return true; } if (jip && sumNagat) { DnKeys(Ks, "짚기"); boy.talk.Mark(h.at + Vector3.up * .9f, "E", "짚기"); if (nul) { StartCoroutine(SumJipgi()); DnMalhae(me, "야도!", 3); TteButak_(12); } } else DnKeys(); return true;
    }
    IEnumerator SumJipgi() { if (Jikjeop) yield break; var p0 = Rest_(me, 0); for (float t = 0; t < .35f && me; t += Time.deltaTime) { float u = Mathf.Sin(Mathf.Min(1, t / .30f) * Mathf.PI); me.folk.lean = 26 * u; Son1(me, 0, Vector3.Lerp(p0, Nae(me, .05f, .42f, .42f), u), u); yield return null; } if (me) { me.folk.lean = 0; Son1(me, 0, Rest_(me, 0), 0); } }

    // ── 이어달리기 ── 트랙은 운동회 것 그대로. 가운데가 (0, 0)
    const float IeoHalf = 10, IeoR = 5.6f, IeoN = .575f; static float IeoLap => 4 * IeoHalf + 2 * Mathf.PI * (IeoR + IeoN); static readonly float[] ieoS = new float[2], ieoW = new float[2]; readonly float[] ieoBa = { 9, 9 }; readonly Transform[] batong = new Transform[2]; Transform ieoJul; float ieoSum = 1, jichim;
    static Gi IeoNu(Han h, int w, int leg) { var l = h.g.FindAll(q => q.pyeon == w); return l.Count == 0 ? null : l[leg % l.Count]; }
    static void IeoJun(Han h) { int a = h.g.FindAll(q => q.pyeon == 0).Count, b = h.g.Count - a; h.mu = Mathf.Max(2, a, b); ieoS[0] = ieoS[1] = ieoW[0] = ieoW[1] = 0; }
    // 트랙에서 온 길 s랑 안쪽 금에서 바깥으로 off
    /* 트랙은 옛 운동장 자리로 셈하고 드나들 때만 마을 자리로 바꿈 */ static void IeoJari(Vector3 p, out float s, out float off) { p = UnGeot.P(p.x, p.y, p.z); float rr = IeoR + IeoN, c = Mathf.PI * rr; if (p.x > IeoHalf) { var d = new Vector2(p.x - IeoHalf, p.z); off = d.magnitude - IeoR; s = IeoHalf + (Mathf.Atan2(d.y, d.x) + Mathf.PI / 2) * rr; } else if (p.x < -IeoHalf) { var d = new Vector2(p.x + IeoHalf, p.z); off = d.magnitude - IeoR; float a = Mathf.Atan2(d.y, d.x); if (a < 0) a += 2 * Mathf.PI; s = 3 * IeoHalf + c + (a - Mathf.PI / 2) * rr; } else if (p.z < 0) { off = -p.z - IeoR; s = p.x >= 0 ? p.x : IeoLap + p.x; } else { off = p.z - IeoR; s = IeoHalf + c + (IeoHalf - p.x); } }
    static Vector3 IeoAt(float s, float off, out Vector3 way) { var p = IeoAt_(s, off, out way); way = -way; return UnGeot.P(p.x, 0, p.z); }
    static Vector3 IeoAt_(float s, float off, out Vector3 way) { float rr = IeoR + IeoN, r = IeoR + off, c = Mathf.PI * rr; s = Mathf.Repeat(s, IeoLap); if (s < IeoHalf) { way = Vector3.right; return new Vector3(s, 0, -r); } s -= IeoHalf; if (s < c) { float a = -Mathf.PI / 2 + s / rr; way = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)); return new Vector3(IeoHalf + Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); } s -= c; if (s < 2 * IeoHalf) { way = Vector3.left; return new Vector3(IeoHalf - s, 0, r); } s -= 2 * IeoHalf; if (s < c) { float a = Mathf.PI / 2 + s / rr; way = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)); return new Vector3(-IeoHalf + Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r); } s -= c; way = Vector3.right; return new Vector3(-IeoHalf + s, 0, -r); }
    void IeoSeum(Han h, Gi na) { int i = h.g.FindAll(q => q.pyeon == na.pyeon).IndexOf(na); var p = i == 0 ? IeoAt(0, .55f + na.pyeon * 1.15f, out var w) : IeoAt(-2 - i * .2f, 3.3f + na.pyeon * .9f + (i - 1) * .1f, out w); if (i > 0) p -= w * (i - 1) * 1.1f; p.y = Here_; me.Put(Gil.Near(p), Yaw_(w)); ieoBa[0] = ieoBa[1] = 9; ieoS[0] = ieoS[1] = ieoW[0] = ieoW[1] = 0; ieoSum = 1; jichim = 0; }
    Transform IeoGeum() { var g = new GameObject("출발선"); var l = g.AddComponent<LineRenderer>(); l.sharedMaterial = Cm(new Color32(246, 243, 232, 255), .05f); l.useWorldSpace = true; l.alignment = LineAlignment.TransformZ; g.transform.rotation = Quaternion.Euler(90, 0, 0); l.widthMultiplier = .07f; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.positionCount = 2; for (int i = 0; i < 2; i++) { var p = IeoAt(.35f, i == 0 ? 0 : 2.6f, out _); float y = Gil.Floor(p + Vector3.up * Here_, Here_); p.y = (y > -50 ? y : Here_) + .014f; l.SetPosition(i, p); } return g.transform; }
    Transform Batong_(int w) { var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Destroy(g.GetComponent<Collider>()); g.name = "바통"; g.transform.localScale = new Vector3(.032f, .135f, .032f); g.GetComponent<MeshRenderer>().sharedMaterial = Cm(w == 0 ? new Color(.16f, .34f, .86f) : new Color(.95f, .94f, .90f), .3f); return g.transform; }
    // 장이 셈함. 편마다 지금 뛰는 애가 얼마나 왔나
    void IeoSem(Han h, float dt)
    {
        for (int w = 0; w < 2; w++) { var r = IeoNu(h, w, h.jeom[w]); var b = r == null ? null : NamBa(r.id); if (!b) continue; IeoJari(b.transform.position, out float s, out _); float d = Mathf.Repeat(s - ieoW[w] + IeoLap / 2, IeoLap) - IeoLap / 2; ieoW[w] = s; if (Mathf.Abs(d) < 12) ieoS[w] += d; if (!h.Jang || h.dan != 2) continue; int leg = h.jeom[w]; if (leg >= h.mu - 1 && ieoS[w] >= h.mu * IeoLap) { int ig = w; TteBakkum(h, () => TtePan(h, q => q.pyeon == ig)); return; } if (ieoS[w] >= (leg + 1) * IeoLap && leg + 1 < h.mu && IeoNu(h, w, leg + 1) == r) TteBakkum(h, () => h.jeom[w] = leg + 1); }
    }
    // 안쪽으로 질러가지 못함
    void IeoGadugi(Han h) { var p = me.transform.position; var na = h.Na; bool ttwi = h.dan == 2 && IeoNu(h, na.pyeon, h.jeom[na.pyeon]) == na; IeoJari(p, out float s, out float off); float lo = ttwi ? .12f : -2.5f, to = Mathf.Clamp(off, lo, 6.5f); if (Mathf.Abs(to - off) < .001f) return; var q = IeoAt(s, to, out _); var m = Ground(q - p); if (me.cc && me.cc.enabled) me.cc.Move(m); else me.transform.position += m; }
    bool IeoSon(Han h, Gi na, bool nul, float dt)
    {
        int w = na.pyeon, leg = h.jeom[w]; var r = IeoNu(h, w, leg); var da = leg + 1 < h.mu ? IeoNu(h, w, leg + 1) : null; if (da == null || da == r || na != r && na != da) { if (na == r) DnKeys("Shift", "전력질주"); else DnKeys(); return true; } var o = NamBa(na == r ? da.id : r.id); float d = o ? Ground(o.transform.position - me.transform.position).magnitude : 9; bool doe = d < 2.0f && (na == r ? ieoS[w] > (leg + 1) * IeoLap - 9 : true); if (na == r) { if (doe) DnKeys("Shift", "전력질주", Ks, "바통 주기"); else DnKeys("Shift", "전력질주"); } else DnKeys(Ks, "바통 받기");
        if (na == da && d < 4.5f && o) { Son1(me, 0, Nae(me, .16f, .78f, -.24f), 1); ieoNae = true; } else if (ieoNae && !(na == r && d < 2.2f && leg >= 0)) { ieoNae = false; Son1(me, 0, Rest_(me, 0), 0); } if (na == r && doe) { Son1(me, 0, Vector3.MoveTowards(Nae(me, .1f, .95f, .30f), o.transform.position + Vector3.up * .8f, .2f), 1); ieoNae = true; } if (nul && doe) { Sfx.Play(boy.ear, "tok", .3f, 1.2f); TteButak_(14); } return true;
    }
    bool ieoNae;

#if MAKCHA_TEST
    Vector3 b2At; float b2T; bool Bot2(Han h, Gi na)
    {
        void Ga(Vector3 to, bool ttwi = true) { var v = Ground(to - me.transform.position); if (Ground(me.transform.position - botP).magnitude > .4f) { botP = me.transform.position; botT = Time.time; } if (Time.time - botT > .5f) { botS = Random.Range(-1, 2) * 75 + 20; botST = Time.time + Random.Range(.5f, 1.3f); botT = Time.time; } boy.cam.yaw = Mathf.MoveTowardsAngle(boy.cam.yaw, Yaw_(v) + (Time.time < botST ? botS : 0), 500 * Time.deltaTime); if (v.magnitude < .35f) IyTest.Keys(); else if (ttwi) IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); else IyTest.Keys(UnityEngine.InputSystem.Key.W); }
        if (h.n == TteN.Ieo)
        {
            int w = na.pyeon; var r = IeoNu(h, w, h.jeom[w]); IeoJari(me.transform.position, out float s, out _); if (r == na) { Ga(IeoAt(s + 2.2f, .6f + w * .9f, out _), ieoSum > .25f || botD); botD = ieoSum > .25f || botD && ieoSum > .03f; return Random.value < .3f; } var da = h.jeom[w] + 1 < h.mu ? IeoNu(h, w, h.jeom[w] + 1) : null; if (da == na && NamBa(r.id) is { } rb && ieoS[w] > (h.jeom[w] + 1) * IeoLap - 7) { if (ieoS[w] > (h.jeom[w] + 1) * IeoLap - 4) Ga(IeoAt(s + 2, 1.5f, out _), false); else IyTest.Keys(); return Random.value < .3f; } Ga(IeoAt(-1, 2.6f + w * .5f, out _), false); return false;
        }
        if (na.pyeon == 1) { if (h.g.Exists(q => q.sang == 1)) { Ga(h.at); return Ground(me.transform.position - h.at).magnitude < 1.1f; } Baeu o = null; float rr = 99; foreach (var (g, b) in TteDa_()) if (g.pyeon == 0 && g.sang == 0) { float d = Ground(b.transform.position - me.transform.position).magnitude; if (d < rr) { rr = d; o = b; } } if (o) Ga(o.transform.position); return o && rr < 7 && Random.value < .1f; }
        if (na.sang == 1 || h.t < (tteSec > 0 ? tteSec : 180) * .55f) { Ga(h.at); return Ground(me.transform.position - h.at).magnitude < 1.1f; } if ((b2T -= Time.deltaTime) < 0) { b2T = 9; b2At = Gil.Near(h.at + Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * Random.Range(7f, 12f)); } Ga(b2At); return false;
    }
    bool botD;
#endif
}
#endif
