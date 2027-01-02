#if EOL
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// 사람끼리 줄줄이 붙어 다니기. 어깨동무(옆으로)랑 기차놀이(뒤로). 여덟까지 붙음
// 맨 처음 애가 이끌고, 나머지는 제 글쇠로 그쪽으로 잡아당김. 다 같은 쪽으로 밀면 빨라지고 딴 데로 끌면 느려짐
// 붙은 애 자리는 컴퓨터마다 제 화면에 보이는 앞사람한테 맞춰 세움. 편지로 온 자리를 그대로 쓰면 뒤로 갈수록 늦어서 손이 떨어짐
// 편지 37: 0 하자(종류), 1 내가 누구한테 붙었나(종류, 누구, 옆), 2 미는 쪽, 3 다 풀기, 4 폴짝
public partial class Iyagi
{
    public class JulI { public int k, ap, yeop; public float t, w, dol = float.NaN; public Vector3 v; public bool pul; }      // k 1 어깨동무, 2 기차. ap는 누구한테, yeop은 그 애 오른쪽(1)인지 왼쪽(-1)인지, w는 붙은 만큼
    public static readonly Dictionary<int, JulI> jul = new Dictionary<int, JulI>(); static readonly Dictionary<int, (Vector3 v, float t)> julMil = new Dictionary<int, (Vector3, float)>(); static readonly Dictionary<int, List<Vector3>> julGil = new Dictionary<int, List<Vector3>>();
    static int julNu = -1, julK; static float julT; const float JulYeop = .355f, JulDwi = .46f;
    static bool JulButeo(int id) => jul.TryGetValue(id, out var j) && !j.pul; static bool JulDal(int id) { foreach (var q in jul) if (!q.Value.pul && q.Value.ap == id) return true; return false; }
    static int JulMeori(int id) { for (int n = 0; n < 10 && JulButeo(id); n++) id = jul[id].ap; return id; } static bool JulGat(int a, int b) => JulMeori(a) == JulMeori(b);
    // 그 애가 낀 줄이 무엇인가. 0이면 혼자
    static int JulJong(int id) { if (JulButeo(id)) return jul[id].k; foreach (var q in jul.Values) if (!q.pul && q.ap == id) return q.k; return 0; }
    static bool JulNa => Jeonseon.Itda && jul.Count > 0 && JulJong(Jeonseon.Na) > 0; static bool JulTta => Jeonseon.Itda && JulButeo(Jeonseon.Na);      // 줄에 낌, 그 가운데 끌려가는 쪽
    static int JulSu(int id) { int m = JulMeori(id), n = 1; foreach (var q in jul) if (!q.Value.pul && JulMeori(q.Key) == m) n++; return n; }
    static Baeu JulMom_(int id) => id == Jeonseon.Na ? me : NamB(id);

    static void JulGeolgi()
    {
        jul.Clear(); julMil.Clear(); julGil.Clear(); julNu = -1; Jeonseon.Deutgi[37] = (from, r) =>
        {
            int k = r.ReadByte(); switch (k)
            {
                case 0: julNu = from; julK = r.ReadByte(); julT = 6; break;
                case 1: { int jong = r.ReadByte(), ap = r.ReadSByte(), y = r.ReadSByte(); if (jong == 0) { JulPul(from); break; } bool sae = !jul.TryGetValue(from, out var j); if (sae || j.pul || j.ap != ap) { j = new JulI(); jul[from] = j; julGil.Remove(ap); } j.k = jong; j.ap = ap; j.yeop = y; if (one && ap == Jeonseon.Na && JulTta && jul[Jeonseon.Na].ap == from && from < Jeonseon.Na) one.JulNoha(); break; }
                case 2: julMil[from] = (r.V3(), Time.realtimeSinceStartup); break;
                case 3: if (one && JulTta && JulMeori(Jeonseon.Na) == from) one.JulNoha(); break;
                case 4: if (one && JulNa && JulGat(from, Jeonseon.Na)) one.StartCoroutine(one.JulPoljjak(JulMeolli(from, Jeonseon.Na) * .07f)); break;
            }
        };
    }
    static void JulPul(int id) { if (jul.TryGetValue(id, out var j)) j.pul = true; julMil.Remove(id); }
    static int JulMeolli(int a, int b) { int D(int x) { int n = 0; for (; n < 10 && JulButeo(x); n++) x = jul[x].ap; return n; } return Mathf.Abs(D(a) - D(b)); }
    static void JulBonae(int k, System.Action<BinaryWriter> w = null, int to = -1) => Jeonseon.Bonae(37, q => { q.Write((byte)k); w?.Invoke(q); }, to);
    static void JulAllim(int to = -1) { if (jul.TryGetValue(Jeonseon.Na, out var j) && !j.pul) JulBonae(1, w => { w.Write((byte)j.k); w.Write((sbyte)j.ap); w.Write((sbyte)j.yeop); }, to); }

    // 하자고 부르기. 그쪽이 F를 누르면 와서 붙음
    System.Collections.IEnumerator JulHaja(Baeu b, int id, int k) { JulBonae(0, w => w.Write((byte)k), id); DnMalhae(me, Malssi.Get("나", k == 1 ? "어깨동무" : "기차", "Dongne")); if (me.jit) me.jit.Play("이리와"); yield return new WaitForSeconds(.7f); }
    // 그 애 줄 끝에 붙음. 어깨동무는 내가 선 쪽 끝
    void JulBut(int id, int k)
    {
        var b = NamB(id); if (!b || JulTta || JulGat(id, Jeonseon.Na)) return; if (Jikjeop) DnBom(false); int jong = JulJong(id); if (jong > 0) k = jong; if (k == 1 && JulDal(Jeonseon.Na)) JulHaesan(); int cur = id, y = b.transform.InverseTransformPoint(me.transform.position).x >= 0 ? 1 : -1;
        for (int n = 0; n < 9; n++) { int o = -1; foreach (var q in jul) if (!q.Value.pul && q.Value.ap == cur && (k == 2 || q.Value.yeop == y)) o = q.Key; if (o < 0 && k == 1 && JulButeo(cur) && jul[cur].yeop == -y) o = jul[cur].ap; if (o < 0 || o == Jeonseon.Na) break; cur = o; }
        DnSonbiugi(); dnGo = true; Lock(); DnKeys(); dnF = -1; me.cc.enabled = true; me.cc.minMoveDistance = 0; jul[Jeonseon.Na] = new JulI { k = k, ap = cur, yeop = y }; julGil.Remove(cur); julTeol = 0; JulAllim(); Sfx.Play(boy.ear, "tok", .24f, .9f); NamEol(2, 1.2f); if (k == 2) Sfx.Play(boy.ear, "step", .2f, 1.2f);
    }
    float julTeol, julBon, julKkok; Vector3 julBoT; bool julNam;
    public void JulNoha() { if (!JulTta) return; JulPul(Jeonseon.Na); JulBonae(1, w => { w.Write((byte)0); w.Write((sbyte)-1); w.Write((sbyte)0); }); JulSonNae(); if (me) { me.folk.speed = me.folk.dash = 0; me.folk.backward = false; Free(); } dnGo = false; }
    public void JulHaesan() { foreach (var q in jul) if (JulMeori(q.Key) == Jeonseon.Na) { JulBonae(3); break; } foreach (var q in new List<int>(jul.Keys)) if (jul[q].ap == Jeonseon.Na) jul[q].pul = true; JulSonNae(); }
    void JulSonNae() { if (!me) return; for (int i = 0; i < 2; i++) { var at = i == 0 ? me.act.reach : me.act.reach2; if ((i == 0 ? me.act.reachW : me.act.reachW2) > .5f) StartCoroutine(Geodum(me, i, at, .34f)); } julSon[0] = julSon[1] = 0; if (boy) { boy.walk.gati = Vector3.zero; boy.walk.dolM = 560; } }
    System.Collections.IEnumerator JulPoljjak(float neut) { if (neut > 0) yield return new WaitForSeconds(neut); if (!me || !JulNa) yield break; float h = .17f, T = 2 * Mathf.Sqrt(2 * h / 9); yield return Over_(T, u => { if (me) me.folk.hop = 4 * h * u * (1 - u); }); if (!me) yield break; me.folk.hop = 0; Sfx.Play(boy.ear, "step", .32f, 1.15f); }

    readonly float[] julSon = new float[2];
    // 매 장. 글쇠랑 손. 끌려가는 쪽은 여기서 다 하고, 이끄는 쪽은 평소처럼 걸음
    public void JulT_(float dt)
    {
        julT -= dt; if (!Jeonseon.Itda || !me || !boy) return; foreach (var q in new List<int>(jul.Keys)) { var j = jul[q]; if (!j.pul && (!JulMom_(q) || !JulMom_(j.ap))) { if (q == Jeonseon.Na) { JulNoha(); continue; } j.pul = true; } j.t += dt; j.w = Mathf.MoveTowards(j.w, j.pul ? 0 : 1, dt / (j.pul ? .28f : .5f)); if (j.pul && j.w <= 0) jul.Remove(q); }
        // 붙어 있는 동안 친구 몸은 안 부딪힘. 안 그러면 좁게 붙은 몸이 이끄는 애를 계속 밀어내서 날아감. 풀고도 몸이 떨어진 다음에 켬
        foreach (var n in nam.Values) { if (!n.b || !n.b.TryGetComponent<CapsuleCollider>(out var cp)) continue; bool gat = JulNa && JulGat(n.id, Jeonseon.Na); if (gat) cp.enabled = false; else if (!cp.enabled && Ground(n.b.transform.position - me.transform.position).magnitude > .47f) cp.enabled = true; }
        if (!JulNa) { if (julNam) { julNam = false; JulSonNae(); } return; } julNam = true; int na = Jeonseon.Na; if (JulTta)
        {
            var j = jul[na]; foreach (var q in jul) if (q.Key < na && !q.Value.pul && q.Value.ap == j.ap && (j.k == 2 || q.Value.yeop == j.yeop)) { j.ap = q.Key; j.t = 0; JulAllim(); break; }      // 둘이 한꺼번에 같은 자리에 붙으면 번호 큰 쪽이 그 뒤로
            if (!dnGo || game || namKkeun || TteHaneun || !free && !boy.walk.busy) { JulNoha(); return; } dnWi = true; DnKeys("F", j.k == 1 ? "어깨동무 풀기" : "손 놓기", "Space", "폴짝"); DnGamGori(0); if (!gamYeol && Pad.Jit) { JulNoha(); return; }
            var m = Pad.Move; var v = Quaternion.Euler(0, boy.cam.yaw, 0) * new Vector3(m.x, 0, m.y); if ((julBon -= dt) <= 0 && ((v - julBoT).sqrMagnitude > .02f || v.sqrMagnitude > .02f)) { julBon = .1f; julBoT = v; int mr = JulMeori(na); JulBonae(2, w => w.Sseu(v), mr); }
        }
        else
        {
            bool ttan = boy.walk.busy || dnGo || game || !free || TteHaneun || Jikjeop; julTeol = ttan ? julTeol + dt : 0; if (julTeol > .25f) { JulHaesan(); return; } var s = Vector3.zero; int k = JulJong(na); foreach (var q in julMil) if (JulMeori(q.Key) == na && Time.realtimeSinceStartup - q.Value.t < .5f) s += q.Value.v * (k == 1 ? .55f : .25f); boy.walk.gati = s; boy.walk.dolM = k == 1 ? Mathf.Lerp(230, 110, (JulSu(na) - 2) / 6f) : 210;
            // 서로 딴 데로 끌면 휘청
            var f = Pad.Move; var w_ = Quaternion.Euler(0, boy.cam.yaw, 0) * new Vector3(f.x, 0, f.y); if (s.magnitude > .3f && Vector3.Dot(s, w_) < -.15f && (julKkok -= dt) <= 0) { julKkok = .55f; Bump_(me, s.normalized, .45f); Sfx.Play(boy.ear, "sabak", .25f, .9f); }
        }
        if (Pad.Kb != null && Pad.Kb.spaceKey.wasPressedThisFrame && !gamYeol && me.folk.hop <= 0) { JulBonae(4); StartCoroutine(JulPoljjak(0)); } JulSonT(dt);
    }
    // 손. 어깨동무는 붙은 애가 목에 걸치고 받친 애는 등을 감쌈. 기차는 앞사람 어깨에 얹고, 맨 앞은 바퀴처럼 돌림
    void JulSonT(float dt)
    {
        int na = Jeonseon.Na; var si = new float[2]; var p = new Vector3[2]; bool deun = sonGong != null; if (JulTta)
        {
            var j = jul[na]; var b = JulMom_(j.ap); if (b) { if (j.k == 1) { int i = j.yeop > 0 ? 1 : 0; si[i] = 1; p[i] = Nae(b, -.055f * j.yeop, .915f, -.045f); Mohjim(me, i, .30f); } else for (int i = 0; i < 2; i++) { var q = b.transform.position + Vector3.up * .905f - b.transform.forward * .10f + b.transform.right * (.105f * Sd_(i)); var l = me.transform.InverseTransformPoint(q); l.x = Sd_(i) * Mathf.Clamp(l.x * Sd_(i), .035f, .20f); l.z = Mathf.Clamp(l.z, .17f, .34f); l.y = Mathf.Clamp(l.y, .62f, 1.02f); si[i] = 1; p[i] = me.transform.TransformPoint(l); Mohjim(me, i, .16f); } }
        }
        foreach (var q in jul) { if (q.Value.pul || q.Value.ap != na || q.Value.k != 1) continue; var b = JulMom_(q.Key); if (!b) continue; int i = q.Value.yeop > 0 ? 0 : 1; if (si[i] > 0 || i == 0 && deun) continue; si[i] = q.Value.w; p[i] = Nae(b, .01f * q.Value.yeop, .735f, -.115f); Mohjim(me, i, .25f); }
        if (!JulTta && JulJong(na) == 2 && !deun) { float v = me.folk.speed; julPh += v * dt * 1.9f; for (int i = 0; i < 2; i++) { float a = julPh * 3.1416f + i * Mathf.PI, o = Mathf.Clamp01(v * 1.4f); si[i] = o; p[i] = Nae(me, .235f * Sd_(i), .60f + .055f * Mathf.Sin(a), .13f + .10f * Mathf.Cos(a)); } }
        for (int i = 0; i < 2; i++) { if (si[i] <= 0 && julSon[i] <= 0) continue; julSon[i] = Mathf.MoveTowards(julSon[i], si[i], dt * 3.2f); if (si[i] <= 0) p[i] = i == 0 ? me.act.reach : me.act.reach2; Son1(me, i, Vector3.Lerp(Rest_(me, i), p[i], Ease_(julSon[i])), Mathf.Clamp01(julSon[i] * 1.8f)); if (julSon[i] <= 0) Mohjim(me, i, Momjit.Auto); }
    }
    float julPh, julLog;
    // 자리. 앞사람부터 차례로. 이 컴퓨터에 보이는 대로 맞춤
    public void JulJari(float dt)
    {
        if (jul.Count == 0 || !me) return; var l = new List<int>(jul.Keys); int D(int x) { int n = 0; for (; n < 10 && jul.TryGetValue(x, out var j); n++) x = j.ap; return n; } l.Sort((a, b) => D(a) - D(b)); foreach (int id in l)
        {
            var j = jul[id]; var b = JulMom_(id); var a = JulMom_(j.ap); if (!b || !a) continue; var A = a.transform; var B = b.transform; Vector3 to; Quaternion q;
            if (j.k == 1) { float ya = A.eulerAngles.y; j.dol = j.t <= dt * 1.5f || float.IsNaN(j.dol) ? ya : Mathf.LerpAngle(j.dol, ya, 1 - Mathf.Exp(-11 * dt)); float mid = Mathf.LerpAngle(j.dol, ya, .5f); to = A.position + Quaternion.Euler(0, mid, 0) * new Vector3(j.yeop * JulYeop, 0, -.015f); q = Quaternion.Euler(0, j.dol, 0); }
            else
            {
                if (!julGil.TryGetValue(j.ap, out var g)) { julGil[j.ap] = g = new List<Vector3>(); var d0 = Ground(A.position - B.position); if (d0.magnitude < .2f) d0 = A.forward; var s0 = A.position - d0.normalized * Mathf.Max(1.3f, d0.magnitude); for (float u = 0; u < 1; u += .04f) g.Add(Vector3.Lerp(s0, A.position, u)); } if (Ground(A.position - g[g.Count - 1]).magnitude > .035f) g.Add(A.position); while (g.Count > 90) g.RemoveAt(0);
                float nam_ = JulDwi; var c = A.position; to = c; for (int i = g.Count - 1; i >= 0; i--) { float s = Ground(g[i] - c).magnitude; if (s >= nam_) { to = Vector3.Lerp(c, g[i], nam_ / s); nam_ = 0; break; } nam_ -= s; c = g[i]; to = c; } var f = Ground(A.position - to); q = f.sqrMagnitude > .001f ? Quaternion.LookRotation(f) : B.rotation; q = Quaternion.Slerp(B.rotation, q, id == Jeonseon.Na ? 1 - Mathf.Exp(-12 * dt) : 1);
            }
            if (id != Jeonseon.Na) { float w = Ease_(j.w) * Mathf.Clamp01((1.3f - Ground(to - B.position).magnitude) * 4); to.y = Mathf.Lerp(B.position.y, to.y, .5f); B.SetPositionAndRotation(Vector3.Lerp(B.position, to, w), Quaternion.Slerp(B.rotation, q, w)); continue; }
            if (j.pul || !me.cc || !me.cc.enabled) continue; var d = Ground(to - B.position); float far = d.magnitude, top = j.t < .6f ? 3.2f : 6.5f; var mv = Vector3.ClampMagnitude(d, top * dt); var was = B.position; me.cc.Move(mv + Vector3.down * (2.5f * dt)); var go = Ground(B.position - was) / Mathf.Max(dt, 1e-4f); if (bot && Time.time > julLog) { julLog = Time.time + .5f; Note($"붙기 {j.ap} 멀기 {far:0.00} 갈 것 {mv.magnitude / dt:0.0} 간 것 {go.magnitude:0.0} 때 {dt:0.0000} 바닥 {me.cc.isGrounded} 켬 {me.cc.enabled} 앞 {A.position} 나 {B.position}"); } j.v = Vector3.Lerp(j.v, go, 1 - Mathf.Exp(-14 * dt)); B.rotation = Quaternion.RotateTowards(B.rotation, j.t < .45f && far > .25f ? Quaternion.LookRotation(d) : q, 620 * dt); me.folk.speed = j.v.magnitude < .12f ? 0 : j.v.magnitude; me.folk.backward = j.v.magnitude > .2f && Vector3.Dot(j.v, B.forward) < -.3f * j.v.magnitude;
            // 벽에 걸려서 멀어지면 손이 풀림
            if (Ground(to - B.position).magnitude > .62f && j.t > 1.4f) { if ((julTeol += dt) > .35f) { Note("줄 끊김 " + Ground(to - B.position).magnitude.ToString("0.00")); JulNoha(); return; } } else julTeol = 0;
        }
    }
}

#if MAKCHA_TEST
public partial class Iyagi
{
    // 시험(dongS=jul). 0이 1한테 어깨동무하자고 하고 나머지가 옆에 낌. 한 바퀴 돌고, 1이 거꾸로 끌어 보고, 폴짝. 풀고 나서 기차로 한 번 더
    System.Collections.IEnumerator JulSiheom()
    {
        for (float t = 0; t < 25 && nam.Values.Count(q => q.b) < 4; t += Time.deltaTime) yield return null; yield return new WaitForSeconds(2); int na = Jeonseon.Na; Note($"친구 {nam.Values.Count(q => q.b)}"); var c = Gil.Near(Guyeok == "Un" ? UnGeot.P(0, Here_, -6) : new Vector3(0, Here_, 2)); me.Put(na == 0 ? c : c + Quaternion.Euler(0, na * 360f / Mathf.Max(2, Jeonseon.Saram.Count + 1), 0) * Vector3.forward * 1.2f, na == 0 ? 0 : 180 + na * 360f / Mathf.Max(2, Jeonseon.Saram.Count + 1)); boy.cam.yaw = 0; boy.cam.Jump(); yield return new WaitForSeconds(1.5f); if (na == 1) StartCoroutine(JulJjik());
        for (int k = 1; k <= 2; k++)
        {
            if (na == 0) { var b = NamB(1); if (!b) { Note("친구 없음"); yield break; } dnGo = true; yield return JulHaja(b, 1, k); dnGo = false; } else if (na == 1) { for (float t = 0; t < 5 && julT <= 0; t += Time.deltaTime) yield return null; Note($"부름 {julNu} {julK}"); yield return new WaitForSeconds(.6f); JulBut(0, k); } else { yield return new WaitForSeconds(2.4f + na * .7f); JulBut(na == 3 ? 1 : 0, 1); }
            if (na == 0) yield return new WaitForSeconds(4.5f); else for (float t = 0; t < 4; t += Time.deltaTime) yield return null; Note($"줄 {JulJong(na)} 사람 {JulSu(na)} 머리 {JulMeori(na)}"); float mx = 0, su = 0, nn = 0, kk = 0;
            for (float t = 0; t < 15; t += Time.deltaTime)
            {
                if (na == 0) { boy.cam.yaw += Time.deltaTime * (t < 9 ? 34 : -50); var l = new List<UnityEngine.InputSystem.Key> { UnityEngine.InputSystem.Key.W }; if (t > 5 && t < 9) l.Add(UnityEngine.InputSystem.Key.LeftShift); IyTest.Keys(t < 13 ? l.ToArray() : new UnityEngine.InputSystem.Key[0]); } else if (na == 1) IyTest.Keys(t > 9.5f && t < 12 ? new[] { UnityEngine.InputSystem.Key.S } : new UnityEngine.InputSystem.Key[0]); if (na == 2 && t > 3 && t - Time.deltaTime <= 3) IyTest.Tap(UnityEngine.InputSystem.Key.Space);
                foreach (var q in jul) { var a = JulMom_(q.Key); var b = JulMom_(q.Value.ap); if (!a || !b || q.Value.pul) continue; float f = Ground(a.transform.position - b.transform.position).magnitude, want = q.Value.k == 1 ? JulYeop : JulDwi; f = Mathf.Abs(f - want); mx = Mathf.Max(mx, f); su += f; nn++; } if ((kk -= Time.deltaTime) <= 0) { kk = 3; Note($"빠르기 {me.folk.speed:0.0} 손 {me.act.reachW:0.0} {me.act.reachW2:0.0}"); } yield return null;
            }
            IyTest.Keys(); Note($"떨어진 것 제일 {mx * 100:0}cm 보통 {su / Mathf.Max(1, nn) * 100:0.0}cm"); if (na == 0) JulHaesan(); yield return new WaitForSeconds(2); Note($"푼 다음 줄 {JulJong(na)} free {free} dnGo {dnGo}");
        }
        Note("줄 끝");
    }
    System.Collections.IEnumerator JulJjik() { while (true) { var s = Vector3.zero; int n = 0; foreach (var q in nam.Values) if (q.b) { s += q.b.transform.position; n++; } s = (s + me.transform.position) / (n + 1); var h = NamB(0); if (h) { var e = s + Quaternion.Euler(0, h.transform.eulerAngles.y + 28, 0) * Vector3.forward * 3.1f + Vector3.up * 1.3f; boy.cam.shot = new Pose(e, Quaternion.LookRotation(s + Vector3.up * .6f - e)); boy.cam.shotFov = 42; boy.cam.shooting = true; } yield return null; } }
}
#endif

// 친구 몸을 세운(NamMom 92) 바로 다음에 줄 선 자리로 옮김
[DefaultExecutionOrder(93)] public class JulMom : MonoBehaviour
{
    void Update() { if (Iyagi.one) Iyagi.one.JulT_(Mathf.Min(.05f, Time.deltaTime)); }
    void LateUpdate() { if (Iyagi.one) Iyagi.one.JulJari(Mathf.Min(.05f, Time.deltaTime)); }
}
#endif
