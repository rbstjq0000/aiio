using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// 지우개 따먹기 규칙. 둘에서 넷까지 한 책상에서, 차례 없이 아무 때나 튕김. 세기는 없고 어느 쪽에서 누르나만 고름
// 폴짝: 늘 같은 거리를 뛰어서 남의 지우개에 올라탐. 치고 나면 손을 다시 얹을 때까지 1초 남짓 못 움직여서, 헛치면 그때 당함. 밀기: 짧게 밀어 떼어 놓거나 책상 밖으로 떨굼. 손이 금방 돌아옴
// 처음엔 차례로 하다가, 셋에 다 같이 튕기는 것도 해 봤는데 둘 다 잘하나 못하나 비슷했음
// 물리는 따로 떼어 둔 장면에서 굴림. 작은 물건은 물리가 못 미더워서 열 배로 키움. 떠 있는 동안을 눈으로 보고 피할 수 있게 떨어지는 힘은 좀 약하게
public class JiuRule : System.IDisposable
{
    public const int Kinds = 6, Geum = 3, Sijak = 3; const float K = 10; public const float Dt = 1 / 120f, Hx = .20f, Hz = .30f;      // Geum 금 몇 개면 뺏기나, Sijak 처음에 몇 개씩. Hx, Hz는 책상 반 폭(x는 마주 앉은 쪽, z는 옆)
    public static float G = 52, Pok_ = .100f, Mil_ = .075f, nop = .046f, SwiP = 1.20f, SwiM_ = .70f, Jeong = .10f, Boho = 1.1f;      // 폴짝, 밀기로 가는 길이, 폴짝 높이, 치고 나서 손이 돌아오는 초, 내려앉고 나서 따지기까지, 새로 놓은 것을 봐주는 초
    public static readonly Vector3[] Size = { new Vector3(.070f, .0155f, .036f), new Vector3(.052f, .0115f, .023f), new Vector3(.044f, .0100f, .034f), new Vector3(.060f, .0070f, .026f), new Vector3(.030f, .0120f, .022f), new Vector3(.050f, .0105f, .019f) };
    public static readonly string[] Names = { "왕지우개", "말랑 지우개", "딸기 냄새 지우개", "날쌘 지우개", "쓰다 만 토막", "연필 볼펜 지우개" };
    static readonly float[] Grip = { .70f, .86f, .76f, .68f, .82f, .96f }, Spring = { .01f, .03f, .02f, .01f, .03f, .01f }, Light = { .88f, 1.00f, .97f, 1.06f, 1.10f, 1.00f };

    public class Ji { public int id, ju, jong, geum, sang, daen = -1; public bool ttwim, mot; public float swi, swiM = 1, bo, daenT, jeong, chiT = -9; public Vector2 chiD; public Vector3 p; public Quaternion q = Quaternion.identity; public Vector2 P => new Vector2(p.x, p.z); internal Rigidbody rb; internal BoxCollider col; internal Vector3 was; }      // ju 임자(-1이면 없어짐, Gaun이면 가운데 걸어 둔 것), sang 0 필통 1 책상 위 2 떨어지는 중, swi 손이 돌아올 때까지, bo 봐주는 초, daen 마지막으로 건드린 애, ttwim 뛰어서 아직 안 따진 것, mot 그게 폴짝이었나
    public struct Il { public byte k; public int id, wi, ju; public float him; public Vector3 p; }      // k 0 올라타서 뺏음, 1 금만, 2 금이 차서 뺏음, 3 떨어져서 뺏김, 4 제풀에 떨어져 없어짐, 5 폴짝, 6 밀기, 7 부딪힘(wi가 0보다 작으면 책상), 8 새로 놓음. id 당한 것, wi 위에 있는 것, ju 새 임자

    public readonly List<Ji> ji = new List<Ji>(); public readonly List<Il> il = new List<Il>(); public int n, namat; public float t; float gaT; public static float GaSec = 5; public const int Gaun = -2; Scene scene; PhysicsScene phys; bool yeol; readonly List<Object> junk = new List<Object>(); uint seed; float nam;
    public JiuRule(uint seed = 1) => this.seed = seed == 0 ? 1 : seed; static int beon;
    void Yeolgi() { if (yeol) return; yeol = true; scene = SceneManager.CreateScene("지우개 물리 " + seed + " " + Time.frameCount + " " + ++beon, new CreateSceneParameters(LocalPhysicsMode.Physics3D)); phys = scene.GetPhysicsScene(); Box("책상", new Vector3(0, -.011f, 0), new Vector3(Hx * 2, .022f, Hz * 2), .40f, .05f); Box("바닥", new Vector3(0, -.68f - .05f, 0), new Vector3(3, .1f, 3), .5f, .2f); }      // 물리 장면은 진짜로 굴릴 때만 엶. 받은 자리만 그리는 쪽은 안 엶
    public void Dispose() { foreach (var o in junk) if (o) Object.DestroyImmediate(o); junk.Clear(); if (yeol && scene.isLoaded) SceneManager.UnloadSceneAsync(scene); yeol = false; }
    float Rnd() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed & 0xffffff) / 16777216f; }
    BoxCollider Box(string n, Vector3 at, Vector3 size, float grip, float spring)
    {
        var g = new GameObject(n) { hideFlags = HideFlags.DontSave }; SceneManager.MoveGameObjectToScene(g, scene); g.transform.position = at * K; var b = g.AddComponent<BoxCollider>(); b.size = size * K; var m = new PhysicsMaterial { dynamicFriction = grip, staticFriction = grip * 1.15f, bounciness = spring, frictionCombine = PhysicsMaterialCombine.Average, bounceCombine = PhysicsMaterialCombine.Average }; b.sharedMaterial = m; junk.Add(g); junk.Add(m); return b;
    }
    void Mom(Ji x) { if (x.rb) return; Yeolgi(); x.col = Box("지우개", x.p, Size[x.jong], Grip[x.jong], Spring[x.jong]); x.col.transform.rotation = x.q; x.col.contactOffset = .004f; var b = x.rb = x.col.gameObject.AddComponent<Rigidbody>(); var s = Size[x.jong]; b.useGravity = false; b.mass = s.x * s.y * s.z * 1.4e5f; b.linearDamping = 0; b.angularDamping = .15f; b.maxAngularVelocity = 60; b.sleepThreshold = 0; b.solverIterations = 12; b.solverVelocityIterations = 6; b.collisionDetectionMode = CollisionDetectionMode.Continuous; x.was = Vector3.zero; }
    void Ppae(Ji x) { if (!x.rb) return; junk.Remove(x.rb.gameObject); junk.Remove(x.col.sharedMaterial); Object.DestroyImmediate(x.col.sharedMaterial); Object.DestroyImmediate(x.rb.gameObject); x.rb = null; x.col = null; }

    // ── 자리 ── 둘이면 마주, 셋 넷이면 둘씩 마주. 처음 앉은 애랑 둘째가 늘 마주 봄
    public static float Yeop(int s, int n) => n <= 2 ? 0 : s switch { 0 => -.26f, 1 => .26f, 2 => .26f, _ => -.26f }; public static int Jjok(int s) => s % 2 == 0 ? -1 : 1;
    public static Vector2 Jip(int s, int n) => new Vector2(Jjok(s) * (n <= 2 ? .110f : .125f), Yeop(s, n) * .64f);
    public void Nanum(int n) { this.n = n; ji.Clear(); t = 0; for (int s = 0; s < n; s++) { var l = new List<int>(); for (int k = 0; k < Kinds; k++) l.Add(k); for (int i = 0; i < Sijak; i++) { int j = (int)(Rnd() * l.Count); ji.Add(new Ji { id = ji.Count, ju = s, jong = l[j] }); l.RemoveAt(j); } } for (int s = 0; s < n; s++) Naenoki(s); namat = n + 2; gaT = 0; }
    // 저마다 하나씩 걸어 둔 것을 가운데 하나씩 놓음. 먼저 올라타는 애 것. 가만히 기다리기만 하는 판이 안 되게
    void GaunNoki()
    {
        if (namat <= 0 || (gaT -= Dt) > 0 || ji.Exists(j => j.ju == Gaun)) return; namat--; gaT = GaSec; var x = new Ji { id = ji.Count, ju = Gaun, jong = (int)(Rnd() * Kinds), sang = 1, bo = .7f }; float best = -9; for (int k = 0; k < 10; k++) { var c = new Vector2((Rnd() - .5f) * .16f, (Rnd() - .5f) * .26f); float a = 9, b = 0; foreach (var o in ji) if (o.sang == 1) { float l = (o.P - c).magnitude; a = Mathf.Min(a, l); b = Mathf.Max(b, l); } if (a < .05f) a -= 1; float w = a - (b - a) * .3f; if (w > best) { best = w; x.p = new Vector3(c.x, Size[x.jong].y / 2, c.y); } } x.q = Quaternion.Euler(0, Rnd() * 360, 0); ji.Add(x); il.Add(new Il { k = 8, id = x.id, wi = -1, ju = Gaun, p = x.p });
    }
    public Ji Panui(int s) { foreach (var j in ji) if (j.ju == s && j.sang == 1) return j; return null; }
    public int Myeot(int s) { int c = 0; foreach (var j in ji) if (j.ju == s) c++; return c; }
    public int San { get { int c = 0; for (int s = 0; s < n; s++) if (Myeot(s) > 0) c++; return c; } }
    // 필통에서 꺼내 제 앞에 놓음. 남의 것이랑 겹치면 옆으로. 놓고 나서 잠깐은 못 땀
    public Ji Naenoki(int s)
    {
        if (s < 0 || ji.Exists(j => j.ju == s && j.sang != 0)) return null; var x = ji.Find(j => j.ju == s && j.sang == 0); if (x == null) return null; x.sang = 1; x.geum = 0; x.daen = -1; x.ttwim = false; x.bo = Boho; x.swi = x.swiM = .55f; var h = Jip(s, n); float best = -1; for (int k = 0; k < 9; k++) { var c = new Vector2(h.x + Jjok(s) * .02f * (k / 3), Mathf.Clamp(h.y + (k % 3 - 1) * .07f + (Rnd() - .5f) * .02f, -Hz + .05f, Hz - .05f)); float d = 9; foreach (var o in ji) if (o != x && o.sang == 1) d = Mathf.Min(d, (o.P - c).magnitude); if (k == 1) d += .02f; d = Mathf.Min(d, .15f); if (d > best + .001f) { best = d; x.p = new Vector3(c.x, Size[x.jong].y / 2, c.y); } } x.q = Quaternion.Euler(0, (Rnd() - .5f) * 40, 0); il.Add(new Il { k = 8, id = x.id, wi = -1, ju = s, p = x.p }); return x;
    }

    // ── 치기 ── d는 가는 쪽. 손이 아직 안 돌아왔으면 못 침
    public static float Banji(Ji x, Vector2 d) { var s = Size[x.jong] / 2; var f = new Vector3(d.x, 0, d.y); return Mathf.Abs(Vector3.Dot(x.q * Vector3.right, f)) * s.x + Mathf.Abs(Vector3.Dot(x.q * Vector3.up, f)) * s.y + Mathf.Abs(Vector3.Dot(x.q * Vector3.forward, f)) * s.z; }      // 그쪽으로 반 길이
    public static float Gajang(Ji x, Vector2 d) { var s = Size[x.jong] / 2; var f = new Vector3(d.x, 0, d.y); float a = Mathf.Abs(Vector3.Dot(x.q * Vector3.right, f)), b = Mathf.Abs(Vector3.Dot(x.q * Vector3.forward, f)), c = Mathf.Abs(Vector3.Dot(x.q * Vector3.up, f)); return Mathf.Min(a > .01f ? s.x / a : 9, b > .01f ? s.z / b : 9, c > .01f ? s.y / c : 9); }      // 가운데서 그쪽 가장자리까지
    public static float Meori(Ji x, bool pok) => (pok ? Pok_ : Mil_) * Light[x.jong]; public static float Tteun => 2 * Mathf.Sqrt(2 * nop * K / G);      // 떠 있는 초
    public bool Chigi(int s, Vector2 d, bool pok)
    {
        var x = Panui(s); if (x == null || x.swi > 0 || d.sqrMagnitude < 1e-8f) return false; Mom(x); d.Normalize(); var f = new Vector3(d.x, 0, d.y); float l = Meori(x, pok), g = Dt * .5f; x.chiT = t; x.chiD = d;
        if (pok) { float T = Tteun, v = l * K / T; x.rb.linearVelocity = f * v + Vector3.up * (G * T / 2); x.rb.angularVelocity = Vector3.Cross(Vector3.up, f) * .4f; }
        else { float mu = (Grip[x.jong] + .40f) / 2; x.rb.linearVelocity = f * Mathf.Sqrt(2 * mu * G * l * K) + Vector3.up * .2f; x.rb.angularVelocity = Vector3.zero; }
        x.swi = x.swiM = pok ? SwiP : SwiM_; x.ttwim = true; x.mot = pok; x.jeong = 0; x.bo = 0; il.Add(new Il { k = (byte)(pok ? 5 : 6), id = x.id, wi = -1, ju = s, p = x.p }); return true;
    }

    // ── 시간 가기 ──
    public void Gada(float dt) { nam = Mathf.Min(nam + dt, .1f); while (nam >= Dt) { nam -= Dt; Han_(); } }
    void Han_()
    {
        t += Dt; GaunNoki(); foreach (var x in ji) { if (x.swi > 0) x.swi = Mathf.Max(0, x.swi - Dt); if (x.sang == 1) { Mom(x); if (x.bo > 0) x.bo -= Dt; } if (x.rb) { x.was = x.rb.linearVelocity; x.rb.AddForce(Vector3.down * G, ForceMode.Acceleration); } } if (!yeol) return; phys.Simulate(Dt); var po = Vector3.down * G * Dt;
        foreach (var x in ji) if (x.rb)
            {
                x.p = x.rb.position / K; x.q = x.rb.rotation; var v = x.rb.linearVelocity; float h = (v - x.was - po).magnitude; if (h > .7f) { Ji o = null; float near = .088f; foreach (var y in ji) if (y != x && y.rb && (y.rb.linearVelocity - y.was - po).magnitude > .25f) { float d = (x.rb.position - y.rb.position).magnitude / K; if (d < near) { near = d; o = y; } } if (o != null) { bool na = o.chiT > x.chiT; if (na) { x.daen = o.ju; x.daenT = t; } } if (h > 1.6f && (o == null || x.id < o.id)) il.Add(new Il { k = 7, id = x.id, wi = o == null ? -1 : o.id, ju = -1, him = Mathf.Clamp01(h / 12), p = x.p }); }
                x.jeong = v.sqrMagnitude < .10f && x.rb.angularVelocity.sqrMagnitude < .6f ? x.jeong + Dt : 0; if (x.sang == 1 && x.p.y < -.05f) x.sang = 2;
            }
        for (int i = 0; i < ji.Count; i++) { var x = ji[i]; if (x.sang == 1 && x.ttwim && t - x.chiT > .08f && x.jeong > Jeong) { x.ttwim = false; if (x.mot) Ollatam(x); Nupigi(x); } else if (x.sang == 2 && x.p.y < -.55f) Tteoreojim(x); }
    }
    // 뛰어서 내려앉은 것이 남의 것 위에 있나. 책상에 안 닿고 다 올라탔으면 바로 뺏고, 걸치기만 했으면 금 하나
    void Ollatam(Ji x)
    {
        var s = Size[x.jong] * K / 2; if (!phys.BoxCast(x.rb.position + Vector3.up * .03f, s * .94f, Vector3.down, out var q, x.rb.rotation, .085f) || q.normal.y < .5f) return; var o = ji.Find(y => y.col == q.collider); if (o == null || o == x || o.ju == x.ju || o.sang != 1 || o.bo > 0) return;
        float low = 9; for (int i = 0; i < 8; i++) low = Mathf.Min(low, (x.rb.position + x.rb.rotation * new Vector3((i & 1) == 0 ? -s.x : s.x, (i & 2) == 0 ? -s.y : s.y, (i & 4) == 0 ? -s.z : s.z)).y); bool wan = low > Size[o.jong].y * K * .24f; if (!wan && ++o.geum < Geum) { il.Add(new Il { k = 1, id = o.id, wi = x.id, ju = o.ju, p = o.p }); return; } Ppaeteum(o, x.ju, (byte)(wan ? 0 : 2), x.id);
    }
    void Ppaeteum(Ji o, int ju, byte k, int wi) { il.Add(new Il { k = k, id = o.id, wi = wi, ju = ju, p = o.p }); int was = o.ju; if (was == Gaun) gaT = GaSec; Ppae(o); o.ju = ju; o.sang = 0; o.geum = 0; o.ttwim = false; o.swi = 0; if (was >= 0) Naenoki(was); if (ju >= 0) Naenoki(ju); }
    void Tteoreojim(Ji x) { bool nam_ = x.daen >= 0 && x.daen != x.ju && t - x.daenT < 4 && ji.Exists(j => j.ju == x.daen); Ppaeteum(x, nam_ ? x.daen : -1, (byte)(nam_ ? 3 : 4), -1); }
    // 모로 선 채 굳었으면 눕혀 줌
    void Nupigi(Ji x) { if (!x.rb || Mathf.Abs((x.q * Vector3.up).y) > .5f) return; var f = x.q * Vector3.right; f.y = 0; if (f.sqrMagnitude < .1f) f = x.q * Vector3.forward; x.q = Quaternion.LookRotation(Vector3.Cross(f.normalized, Vector3.up), Vector3.up); x.rb.rotation = x.q; x.rb.position += Vector3.up * .05f; }
    public void Nagam(int s) { foreach (var x in ji) if (x.ju == s) { Ppae(x); x.ju = -1; x.sang = 0; } }      // 나간 애 것은 치움

    // ── 통째로 적기 ── 친구 컴퓨터로 보내거나, 굴리던 애가 나가면 이어받을 때
    static short Sz(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v * 20000), -32767, 32767); static sbyte Qz(float v) => (sbyte)Mathf.Clamp(Mathf.RoundToInt(v * 127), -127, 127);
    public void Sseugi(BinaryWriter w) { w.Write((byte)n); w.Write(t); w.Write((byte)namat); w.Write(gaT); w.Write((byte)ji.Count); foreach (var x in ji) { w.Write((sbyte)x.ju); w.Write((byte)(x.jong | x.sang << 4)); w.Write((byte)x.geum); if (x.sang == 0) continue; w.Write((byte)Mathf.Clamp(x.swi * 100, 0, 255)); w.Write((byte)Mathf.Clamp(x.swiM * 100, 1, 255)); w.Write((byte)Mathf.Clamp(x.bo * 100, 0, 255)); w.Write((sbyte)x.daen); w.Write(Sz(x.p.x)); w.Write(Sz(x.p.y)); w.Write(Sz(x.p.z)); w.Write(Qz(x.q.x)); w.Write(Qz(x.q.y)); w.Write(Qz(x.q.z)); w.Write(Qz(x.q.w)); } }
    public void Ilgi(BinaryReader r) { n = r.ReadByte(); t = r.ReadSingle(); namat = r.ReadByte(); gaT = r.ReadSingle(); int c = r.ReadByte(); while (ji.Count > c) ji.RemoveAt(ji.Count - 1); for (int i = 0; i < c; i++) { if (ji.Count <= i) ji.Add(new Ji { id = i }); var x = ji[i]; x.ju = r.ReadSByte(); int b = r.ReadByte(); x.jong = b & 15; x.sang = b >> 4; x.geum = r.ReadByte(); if (x.sang == 0) continue; x.swi = r.ReadByte() / 100f; x.swiM = r.ReadByte() / 100f; x.bo = r.ReadByte() / 100f; x.daen = r.ReadSByte(); x.p = new Vector3(r.ReadInt16() / 20000f, r.ReadInt16() / 20000f, r.ReadInt16() / 20000f); x.q = new Quaternion(r.ReadSByte(), r.ReadSByte(), r.ReadSByte(), r.ReadSByte()).normalized; } }
}

// 컴퓨터 애들 머리. 사람이랑 똑같이 어느 쪽으로 뭘 칠지만 내놓음. 판은 눈 깜짝할 만큼 늦게 봄
// 잘하는 애는 남이 헛치고 손이 비었을 때 덮치고, 닿을 만한 데 있으면 먼저 비킴. 못하는 애는 닿겠다 싶으면 그냥 뜀
public class JiuMeori
{
    public float sil = .5f, geup = .5f, nun = .5f; public int baek; readonly System.Random g; public JiuMeori(int ssi) => g = new System.Random(ssi); float R() => (float)g.NextDouble(); float Bell() => (R() + R() + R() - 1.5f) / .87f;      // sil 솜씨, geup 급함, nun 눈치. baek은 시험용(1 아무렇게나, 2 늘 밀기만)
    struct Bon { public float t; public Vector2[] p; public float[] swi, bo; public int[] geum; public Vector2 ga; } readonly Queue<Bon> bon = new Queue<Bon>(); Bon nu; float bT, sT, chamT = 1.2f; public Vector2 gyeo; public int mok = -1;      // gyeo 지금 겨누는 쪽(보이기만)
    static float Ga(Vector2 p) => Mathf.Min(JiuRule.Hx - Mathf.Abs(p.x), JiuRule.Hz - Mathf.Abs(p.y));
    public bool Haru(JiuRule r, int na, float dt, out Vector2 d, out bool pok)
    {
        d = gyeo; pok = true; if ((bT -= dt) <= 0) { bT = .04f; var b = new Bon { t = r.t, p = new Vector2[r.n], swi = new float[r.n], bo = new float[r.n], geum = new int[r.n] }; for (int s = 0; s < r.n; s++) { var x = r.Panui(s); b.p[s] = x == null ? new Vector2(9, 9) : x.P; b.swi[s] = x == null ? 9 : x.swi; b.bo[s] = x == null ? 9 : x.bo; b.geum[s] = x == null ? 0 : x.geum; } var gg = r.ji.Find(j => j.ju == JiuRule.Gaun && j.sang == 1); b.ga = gg == null ? new Vector2(9, 9) : gg.P; bon.Enqueue(b); } float neut = Mathf.Lerp(.42f, .20f, sil); while (bon.Count > 0 && bon.Peek().t <= r.t - neut) nu = bon.Dequeue();
        var me = r.Panui(na); if (me == null || nu.p == null) return false; chamT -= dt; if ((sT -= dt) > 0) return false; sT = .07f; if (me.swi > 0) { chamT = Mathf.Max(chamT, Mathf.Lerp(.7f, .05f, geup) * R()); return false; }
        if (baek > 0) { if (R() > .10f) return false; float a = R() * 6.283f; d = gyeo = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); pok = baek == 1; return true; }
        float lp = JiuRule.Meori(me, true), lm = JiuRule.Meori(me, false); var m = me.P; float best = .0f; Vector2 bd = default; bool bp = true; int bw = -1; float wi = 0; Vector2 wd = default; var ga = nu.ga;
        bool It(int s) => s != na && nu.p[s].x < 5; for (int s = 0; s < r.n; s++) if (It(s)) { float l = (nu.p[s] - m).magnitude; if (nu.swi[s] < .15f + neut && l < .135f && l > .05f) { wi += 1 - Mathf.Abs(l - .10f) / .045f * .6f; wd += (m - nu.p[s]) / l; } }      // 닿을 데에 손이 안 빈 애가 있으면 위험
        // 여기 서면 얼마나 좋나: 다음에 덮칠 것이 딱 닿는 데 있으면 좋고, 남이 나한테 딱 닿으면 나쁨
        float Jari(Vector2 to, float swi) { float e = Ga(to), c = -(e < .010f ? 1.6f : e < .025f ? .5f : e < .045f ? .12f : 0), g = 0; for (int s = 0; s < r.n; s++) if (It(s)) { float l = (to - nu.p[s]).magnitude; if (nu.swi[s] < swi) c -= .30f * nun * (1 + .3f * me.geum) * Mathf.Exp(-Mathf.Pow((l - .10f) / .018f, 2)); g = Mathf.Max(g, .20f * Mathf.Exp(-Mathf.Pow((l - lp) / .030f, 2)) + .10f * Mathf.Exp(-Mathf.Max(0, l - lp) / .10f)); } if (ga.x < 5) { float l = (to - ga).magnitude; g = Mathf.Max(g, .42f * Mathf.Exp(-Mathf.Pow((l - lp) / .030f, 2)) + .20f * Mathf.Exp(-Mathf.Max(0, l - lp) / .10f)); } return c + g; }
        float jigeum = Jari(m, 1); void Bo(Vector2 v, bool p, float deo, int who) { var to = m + v * (p ? lp : lm); float c = deo + (Jari(to, p ? JiuRule.SwiP : JiuRule.SwiM_) - jigeum) * (who >= 0 ? .45f : 1); if (c > best) { best = c; bd = v; bp = p; bw = who; } }
        for (int s = -1; s < r.n; s++) { bool gg = s < 0; if (gg ? ga.x > 5 : !It(s)) continue; var at = gg ? ga : nu.p[s]; var v = at - m; float l = v.magnitude; if (l < .012f) continue; v /= l; float bin = gg ? .8f : Mathf.Clamp01((nu.swi[s] - neut - .30f) / .25f), al = gg ? 1 : 1 + .25f * nu.geum[s] + .05f * Mathf.Max(0, r.Myeot(s) - JiuRule.Sijak), mat = Mathf.Exp(-Mathf.Pow((l - lp) / .017f, 2)); if (gg || nu.bo[s] < .45f) Bo(v, true, mat * al * Mathf.Lerp(Mathf.Lerp(.62f, .20f, nun), 1.1f, bin) + (chamT < 0 ? .15f * mat : 0), gg ? 9 : s);
            if (!gg && l < lm + .055f && l > .02f) { var e = at + v * .045f; Bo(v, false, Ga(e) < 0 ? .95f * al : .06f, s); } }
        for (int i = 0; i < 12; i++) { float a = i * .5236f + R() * .4f; var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); float deo = wi * nun * .30f * (wd.sqrMagnitude > .001f ? .6f + .4f * Vector2.Dot(v, wd.normalized) : 1); Bo(v, true, deo - .06f, -1); Bo(v, false, deo, -1); }
        if (best > .02f) gyeo = bd; mok = bw; float mun = Mathf.Max(.03f, Mathf.Lerp(.12f, .24f, 1 - geup) + Mathf.Min(0, chamT) * .12f); if (best < mun || R() > Mathf.Lerp(.35f, .85f, sil)) return false; d = Quaternion.Euler(0, 0, Bell() * Mathf.Lerp(13, 3, sil)) * bd; pok = bp; chamT = Mathf.Lerp(1.6f, .3f, geup) * (.5f + R()); return true;
    }
}

#if MAKCHA_TEST
// 켜 볼 파일을 창 없이 -jiulab 판수 나갈파일로 켜면 컴퓨터끼리 붙여서 숫자만 적음. 진짜 판(JiuJang)을 빨리 돌림. 숫자 바꾸기는 pok=.1 swi=1.2 같은 것
public static class JiuLab      // IyTest가 켜질 때 부름
{
    public static void Gada()
    {
        var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-jiulab"); if (i < 0) return; int N = int.Parse(a[i + 1]); var inv = System.Globalization.CultureInfo.InvariantCulture; foreach (var q in a) { var e = q.Split('='); if (e.Length < 2) continue; float v() => float.Parse(e[1], inv); if (e[0] == "pok") JiuRule.Pok_ = v(); if (e[0] == "nop") JiuRule.nop = v(); if (e[0] == "G") JiuRule.G = v(); if (e[0] == "swi") JiuRule.SwiP = v(); if (e[0] == "swim") JiuRule.SwiM_ = v(); } var b = new System.Text.StringBuilder(); var wa = System.Diagnostics.Stopwatch.StartNew();
        // 가만있는 것 위로 뛰었을 때 얼마나 올라타나(빗나간 cm마다)
        { var rd = new System.Random(4); b.Append($"뜬 초 {JiuRule.Tteun:0.00}. 가만있는 것에: "); foreach (float o in new[] { 0f, .01f, .02f, .03f, .04f }) { int full = 0, part = 0, M = 40; float ttae = 0; for (int k = 0; k < M; k++) { var r = new JiuRule((uint)(k + 3)) { n = 2 }; int p = rd.Next(6), q = rd.Next(6); float an = (float)rd.NextDouble() * 6.283f; var d = new Vector2(Mathf.Cos(an), Mathf.Sin(an)); var x = new JiuRule.Ji { id = 0, ju = 0, jong = p, sang = 1, p = new Vector3(0, JiuRule.Size[p].y / 2, 0), q = Quaternion.Euler(0, rd.Next(360), 0) }; r.ji.Add(x); var to = d * JiuRule.Meori(x, true) + new Vector2(-d.y, d.x) * o; r.ji.Add(new JiuRule.Ji { id = 1, ju = 1, jong = q, sang = 1, p = new Vector3(to.x, JiuRule.Size[q].y / 2, to.y), q = Quaternion.Euler(0, rd.Next(360), 0) }); r.Gada(.05f); r.Chigi(0, d, true); for (int c = 0; c < 20; c++) r.Gada(.05f); foreach (var e in r.il) { if (e.k == 0) { full++; ttae += r.t; } else if (e.k == 1) part++; } r.Dispose(); } b.Append($"{o * 100:0}cm 올라탐 {full * 100 / M}% 걸침 {part * 100 / M}% | "); } b.AppendLine(); }
        // 솜씨 낮음 0, 가운데 1, 높음 2, 아무 데나 3, 밀기만 4. 앉는 자리는 돌아가며
        foreach (var (name, k) in new[] { ("넷 낮음/가운데/높음/아무데나", new[] { 0, 1, 2, 3 }), ("넷 높음셋 밀기만", new[] { 2, 2, 2, 4 }), ("넷 낮음셋 높음하나", new[] { 0, 0, 0, 2 }), ("셋 낮음/가운데/높음", new[] { 0, 1, 2 }), ("둘 높음/낮음", new[] { 2, 0 }), ("둘 높음/높음", new[] { 2, 2 }) })
        {
            int n = k.Length; var win = new float[n]; int ppae = 0, geum = 0, tteo = 0, jepul = 0, chi = 0, mil = 0, pan = 0, kkeut = 0; float sec = 0; double st = wa.Elapsed.TotalSeconds;
            for (int g = 0; g < N && wa.Elapsed.TotalSeconds < 54 && wa.Elapsed.TotalSeconds - st < 11; g++)
            {
                int rot = g % n; int T_(int s) => k[(s + rot) % n]; var m = new JiuMeori[n]; for (int s = 0; s < n; s++) { int t = T_(s); m[s] = new JiuMeori(g * 31 + s) { sil = t == 0 ? .1f : t == 1 ? .5f : .95f, nun = t == 0 ? .1f : t == 1 ? .5f : .95f, geup = t == 0 ? .8f : t == 1 ? .5f : .3f, baek = t > 2 ? t - 2 : 0 }; } var j = new JiuJang(n, (uint)(g * 77 + 5), m); j.nangi = e => { if (e.k is 0 or 2) ppae++; else if (e.k == 1) geum++; else if (e.k == 3) tteo++; else if (e.k == 4) jepul++; else if (e.k == 5) chi++; else if (e.k == 6) mil++; }; j.Sijak(); for (int c = 0; c < 9000 && j.dan != 2; c++) { j.Tick(.025f); sec += .025f; }
                pan++; if (j.r.San <= 1) kkeut++; int top = 0, tn = 0; for (int s = 0; s < n; s++) top = Mathf.Max(top, j.r.Myeot(s)); for (int s = 0; s < n; s++) if (j.r.Myeot(s) == top) tn++; for (int s = 0; s < n; s++) if (j.r.Myeot(s) == top) win[(s + rot) % n] += 1f / tn; j.Chiwo();
            }
            if (pan > 0) b.AppendLine($"{name} {pan}판: 이김 {string.Join(" ", System.Array.ConvertAll(win, q => $"{q * 100 / pan:0}%"))} | 한 판에 뺏기 {ppae / (float)pan:0.0} 금 {geum / (float)pan:0.0} 밀려 떨어짐 {tteo / (float)pan:0.0} 제풀에 {jepul / (float)pan:0.0} | 폴짝 {chi / (float)pan:0} 밀기 {mil / (float)pan:0} | {sec / pan:0}초 혼자 남음 {kkeut * 100 / pan}%");
        }
        Debug.Log("[지우개]\n" + b); System.IO.File.WriteAllText(a[i + 2], b.ToString()); Application.Quit(); System.Diagnostics.Process.GetCurrentProcess().Kill();
    }
}
#endif
