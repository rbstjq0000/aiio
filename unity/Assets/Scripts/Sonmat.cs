using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 손이랑 물건을 진짜 모양대로 맞댐. 손 자리는 놀이마다 따로 잡지만(백 군데 넘음) 마지막에는 다 여기를 거침
// 납작한 것(종이, 상자)은 가장자리를 엄지랑 나머지 손가락 사이에 끼워 잡음
// 손이 물건에 박혔으면 손등이나 팔 쪽으로 물러나고, 쥔 물건이 떠 있으면 다가감. 손가락은 펴진 데서부터 오므려 처음 닿는 데서 멈춤. 제 몸에 파묻힌 손도 빼냄
// 재는 막은 따로 만든 물리 칸에 두어서 게임 안의 부딪힘에는 안 낌
[DefaultExecutionOrder(95)]
public class Sonmat : MonoBehaviour
{
#if MAKCHA_TEST || DEVELOPMENT_BUILD
    public static float Ms, MsMax, msS; public static int MsN, msF;
#endif
    public static bool kkeo = false; public const float Mul = .076f, Da = .035f, Pil = .0012f;      // 물러나는 만큼, 다가가는 만큼, 살이 눌리는 만큼

    // ── 손 하나 ──
    public class Son
    {
        public int i; public Transform u, l, h, ia, ib, fa, fb, th; public Quaternion rh, ria, rib, rfa, rfb, rth; public Vector3 z, side, palm, ax, thx; public float ti, tf, s, cur = -1, idx = -1, thb = -1; public float nap, mk; public Quaternion nr = Quaternion.identity; public Vector3 pus, bi, bid;
        public Vector3 N => h.rotation * Quaternion.Inverse(rh) * palm; public readonly List<Mulgeon> near = new List<Mulgeon>();
    }
    [System.NonSerialized] public readonly Son[] son = new Son[2]; FolkAnim folk; Transform[] bone; Quaternion[] rest; Vector3[] at; float[] rr;

    public static void On(FolkAnim f)
    {
#if MAKCHA_TEST || DEVELOPMENT_BUILD
        if (Application.isPlaying) { Sonjae.Cheot(); Gwanjae.Cheot(); }
#endif
        Momgwan.On(f); if (!Application.isPlaying || f.GetComponent<Sonmat>()) return; var m = f.gameObject.AddComponent<Sonmat>(); if (!m.Init(f)) Destroy(m);
    }
    bool Init(FolkAnim f)
    {
        folk = f; var inv = Quaternion.Inverse(transform.rotation); var all = GetComponentsInChildren<Transform>(true); Transform G(string n) { foreach (var x in all) if (x.name == n) return x; return null; } float sc = transform.lossyScale.x;
        for (int i = 0; i < 2; i++)
        {
            var q = i == 0 ? "L" : "R"; var a = son[i] = new Son { i = i, u = G("ArmU" + q), l = G("ArmL" + q), h = G("Hand" + q), ia = G("IdxA" + q), ib = G("IdxB" + q), fa = G("FinA" + q), fb = G("FinB" + q), th = G("Thumb" + q) }; if (!a.h || !a.fb || !a.th || !a.u) return false;
            a.rh = inv * a.h.rotation; a.ria = inv * a.ia.rotation; a.rib = inv * a.ib.rotation; a.rfa = inv * a.fa.rotation; a.rfb = inv * a.fb.rotation; a.rth = inv * a.th.rotation; Vector3 D(Transform x, Transform y) => inv * (y.position - x.position);
            var mid = (a.ia.position + a.fa.position * 3) / 4; a.z = (inv * (mid - a.h.position)).normalized; a.side = Vector3.ProjectOnPlane(D(a.fa, a.ia), a.z).normalized; a.palm = Vector3.Cross(a.side, a.z); if (Vector3.Dot(D(a.fa, a.fb), a.palm) < 0) a.palm = -a.palm; a.ax = Vector3.Cross(a.z, a.palm); a.thx = Vector3.Cross(a.side, a.palm); float An(Vector3 v) => Mathf.Atan2(Vector3.Dot(v, a.palm), Vector3.Dot(v, a.z)) * Mathf.Rad2Deg * 1.7f / .7f; a.ti = An(D(a.ia, a.ib)); a.tf = An(D(a.fa, a.fb)); a.s = D(a.ia, a.ib).magnitude / .0187f / sc;
        }
        folk.Ppyeo(out bone, out rest, out at); return true;
    }

    // ── 물건 ── 손에 들 만한 크기만. 모양이 자꾸 바뀌는 것(줄, 천)은 뺌
    public class Mulgeon { public Transform t; public Mesh m; public Transform root; public MeshCollider c; public Renderer r; public Vector3 b0; public bool soft, ppyeo; public float rad; public readonly List<Jwi> jwi = new List<Jwi>(); public bool Jwin(Transform h) { foreach (var x in jwi) if (x.h == h) return x.on; return false; } }
    public class Jwi { public Transform h; public Vector3 was, wasL; public float t; public int f; public bool on; }      // 손마다 따로 셈. 두 손으로 든 것도 있어서
    static readonly List<Mulgeon> all = new List<Mulgeon>(); static readonly Dictionary<Transform, Mulgeon> by = new Dictionary<Transform, Mulgeon>(); static readonly Dictionary<(Mesh, Vector3), MeshCollider> mak = new Dictionary<(Mesh, Vector3), MeshCollider>(); static float chatT = -9; static Scene kan; static CapsuleCollider tong; static SphereCollider gong;
    static readonly string[] Ppae = { "반지", "장갑", "그림자", "먼지", "냄새", "파티클", "말풍선", "손금", "시험", "감은 실", "pom" }; public static readonly HashSet<string> motIk = new HashSet<string>();
    public static IReadOnlyList<Mulgeon> All => all;
    static void Kan() { if (kan.IsValid()) return; kan = SceneManager.CreateScene("손맞춤", new CreateSceneParameters(LocalPhysicsMode.Physics3D)); T1<CapsuleCollider>(out tong); tong.direction = 2; T1<SphereCollider>(out gong); }
    static void T1<T>(out T c) where T : Collider { var g = new GameObject("재는 것"); SceneManager.MoveGameObjectToScene(g, kan); c = g.AddComponent<T>(); }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Cheoeum() { all.Clear(); by.Clear(); mak.Clear(); chatT = -9; }

    // 장면에 있는 작은 물건 모으기. 0.3초마다
    public static void Chatgi(bool now = false)
    {
        if (!now && Time.unscaledTime - chatT < .3f) return; chatT = Time.unscaledTime; all.RemoveAll(q => { if (q.t && q.r) return false; by.Remove(q.t); return true; });
        foreach (var f in FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
        {
            var t = f.transform; if (by.ContainsKey(t)) continue; var m = f.sharedMesh; if (!m || !f.TryGetComponent<Renderer>(out var r) || r.isPartOfStaticBatch) continue; var e = r.bounds.size; float d = e.magnitude; if (d > .75f || d < .006f) continue; if (System.Array.Exists(Ppae, s => t.name.Contains(s))) continue; var fo = t.GetComponentInParent<FolkAnim>(true); 
            if (!m.isReadable) { motIk.Add(m.name); continue; } var q = new Mulgeon { t = t, m = m, r = r, b0 = m.bounds.size, ppyeo = fo, rad = d * .5f }; if (fo && !Sonkkeut(t)) continue; q.root = Ppuri(t); by[t] = q; all.Add(q);
        }
    }
    static bool Sonkkeut(Transform t) { for (; t; t = t.parent) { if (t.name.StartsWith("Hand") || t.name == "Palm") return true; if (t.name.StartsWith("Arm") || t.name.StartsWith("Head")) return false; } return false; }
    static Transform Ppuri(Transform t) { while (t.parent && !t.parent.name.StartsWith("Hand") && t.parent.name != "Palm" && !t.parent.name.StartsWith("Arm") && t.parent.childCount < 12 && !t.parent.GetComponent<FolkAnim>()) t = t.parent; return t; }
    public static bool Junbi(Mulgeon q)
    {
        if (q.soft || !q.t || !q.r.enabled || !q.t.gameObject.activeInHierarchy) return false; if ((q.m.bounds.size - q.b0).sqrMagnitude > 1e-8f) { q.soft = true; return false; } if (q.c) return true; Kan(); var sc = q.t.lossyScale; var k = (q.m, new Vector3(Mathf.Round(sc.x * 500) / 500, Mathf.Round(sc.y * 500) / 500, Mathf.Round(sc.z * 500) / 500));
        if (!mak.TryGetValue(k, out var c) || !c) { if (q.m.triangles.Length < 9 || q.m.triangles.Length > 60000) { q.soft = true; return false; } T1(out c); c.transform.localScale = sc; c.sharedMesh = q.m; mak[k] = c; } q.c = c; return true;
    }

    // 통 하나가 물건에 얼마나 박혔나. 안 닿으면 0
    static float Bak(Vector3 a, Vector3 b, float r, Mulgeon q, out Vector3 dir)
    {
        var d = b - a; float l = d.magnitude; dir = default; if (((a + b) * .5f - q.r.bounds.center).magnitude > q.rad + l * .5f + r + .03f) return 0; tong.radius = r; tong.height = l + 2 * r; var rot = l > 1e-5f ? Quaternion.LookRotation(d) : Quaternion.identity;
        return Physics.ComputePenetration(tong, (a + b) * .5f, rot, q.c, q.t.position, q.t.rotation, out dir, out float dist) ? dist : 0;
    }
    static bool Dat(Vector3 a, Vector3 b, float r, List<Mulgeon> l) { foreach (var q in l) if (Bak(a, b, r, q, out _) > 0 || Sok((a + b) * .5f, q)) return true; return false; }
    // 점이 통째로 물건 속에 들었나. 사방 여섯 군데 바깥에서 쏘아 봐서 다 막히면 속. 그릇이나 고리 안쪽은 트인 데가 있어서 속이 아님
    static bool Sok(Vector3 p, Mulgeon q) { if (!q.r.bounds.Contains(p)) return false; var o = Quaternion.Inverse(q.t.rotation) * (p - q.t.position); float L = q.rad * 2.2f + .02f; for (int k = 0; k < 6; k++) { var d = k < 2 ? Vector3.right : k < 4 ? Vector3.up : Vector3.forward; if ((k & 1) == 1) d = -d; if (!q.c.Raycast(new Ray(o + d * L, -d), out _, L)) return false; } return true; }

    // 손바닥 통
    bool Badak(Son a, Vector3 off, List<Mulgeon> l) { var z = a.h.rotation * Quaternion.Inverse(a.rh) * a.z; float s = a.s * transform.lossyScale.x; var w = a.h.position + off; return Dat(w - z * .008f * s, w + z * .038f * s, .0198f * s - Pil, l); }
    static float B(float x) => x < .27f ? Mathf.LerpUnclamped(-22, 0, x / .27f) : Mathf.LerpUnclamped(0, 60, (x - .27f) / .73f); static float T(float x) => x < .27f ? Mathf.LerpUnclamped(-34, 0, x / .27f) : Mathf.LerpUnclamped(0, 74, (x - .27f) / .73f);
    void Geom(Son a, bool idx, float c)      // 손가락을 c만큼 쥔 모양으로
    {
        var hq = a.h.rotation * Quaternion.Inverse(a.rh); if (idx) { a.ia.rotation = hq * Quaternion.AngleAxis(B(c), a.ax) * a.ria; a.ib.rotation = hq * Quaternion.AngleAxis(B(c) + T(c), a.ax) * a.rib; } else { a.fa.rotation = hq * Quaternion.AngleAxis(B(c), a.ax) * a.rfa; a.fb.rotation = hq * Quaternion.AngleAxis(B(c) + T(c), a.ax) * a.rfb; }
    }
    static float Jaen(Son a, Transform k, Quaternion r) { var hq = a.h.rotation * Quaternion.Inverse(a.rh); (Quaternion.Inverse(hq) * k.rotation * Quaternion.Inverse(r)).ToAngleAxis(out float d, out var x); if (d > 180) d -= 360; if (Vector3.Dot(x, a.ax) < 0) d = -d; return d < 0 ? .27f * Mathf.Clamp01(1 + d / 22) : .27f + .73f * Mathf.Clamp(d / 60, 0, 1.4f); }
    bool Garak(Son a, bool idx, List<Mulgeon> l)      // 지금 모양의 손가락이 물건에 닿나
    {
        float s = a.s * transform.lossyScale.x, r = .0088f * s - Pil; var hq = a.h.rotation * Quaternion.Inverse(a.rh); Transform A = idx ? a.ia : a.fa, C = idx ? a.ib : a.fb; Vector3 p = A.position, m = C.position; var d0 = Quaternion.AngleAxis(idx ? a.ti : a.tf, a.ax) * a.z; var e = m + C.rotation * Quaternion.Inverse(idx ? a.rib : a.rfb) * d0 * (.0195f * s); var o = hq * a.side * (.0125f * s);
        p += (m - p) * .45f; if (Dat(p, m, r, l) || Dat(m, e, r * .95f, l)) return true; return !idx && (Dat(m + o, e + o, r * .95f, l) || Dat(m - o, e - o, r * .95f, l) || Dat(p + o, m + o, r, l) || Dat(p - o, m - o, r, l));
    }
    bool Eomji(Son a, float d, List<Mulgeon> l) { float s = a.s * transform.lossyScale.x, r = .0085f * s - Pil; Vector3 v1 = (a.side * .75f + a.z * .65f + a.palm * .25f) * .022f, v2 = (a.side * .35f + a.z * .9f + a.palm * .35f) * .021f; var R = a.h.rotation * Quaternion.Inverse(a.rh) * Quaternion.AngleAxis(d, a.thx); var m = a.th.position + R * v1 * s; return Dat(m, m + R * v2 * s, r, l); }
    static readonly Mulgeon[] none = new Mulgeon[0]; static readonly List<Mulgeon> tmp = new List<Mulgeon>();
    // 편 데서부터 오므려 처음 닿는 데. 안 닿으면 -1, 다 펴도 닿으면 0
    float Oda(Son a, bool idx, float to) { float lo = 0; Geom(a, idx, 0); if (Garak(a, idx, a.near)) return 0; for (float c = .11f; c < to + .10f; c += .11f) { float x = Mathf.Min(c, to); Geom(a, idx, x); if (Garak(a, idx, a.near)) { float hi = x; for (int k = 0; k < 4; k++) { float md = (lo + hi) / 2; Geom(a, idx, md); if (Garak(a, idx, a.near)) hi = md; else lo = md; } return lo; } lo = x; } return -1; }

    void LateUpdate()
    {
        if (kkeo || Time.deltaTime <= 0) return; var cam = Camera.main; if (cam && (cam.transform.position - transform.position).sqrMagnitude > 90) return; 
#if MAKCHA_TEST || DEVELOPMENT_BUILD
        long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
#endif
        SonmatAp.Jaseh(this); Chatgi(); float dt = Mathf.Min(Time.deltaTime, .06f); foreach (var a in son) Hana(a, dt); Mom(dt);
#if MAKCHA_TEST || DEVELOPMENT_BUILD
        if (Time.frameCount != msF) { if (msF > 60) { Ms += msS; MsN++; MsMax = Mathf.Max(MsMax, msS); } msF = Time.frameCount; msS = 0; } msS += (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
#endif
    }
    void Hana(Son a, float dt)
    {
        a.near.Clear(); var P = a.h.position + a.h.rotation * Quaternion.Inverse(a.rh) * a.z * (.04f * a.s); foreach (var q in all) { if (!q.t || q.soft) continue; float d = (q.r.bounds.center - P).magnitude; if (d > q.rad + .10f) continue; if (Junbi(q)) a.near.Add(q); }
        bool jwin = false; foreach (var q in a.near) jwin |= Jwim(q, a, dt); if (a.near.Count == 0) { a.bi = Vector3.MoveTowards(a.bi, default, dt * .25f); if (a.bi.sqrMagnitude > 1e-7f) Omgim(a, a.bi); a.nap = a.mk = 0; a.pus = default; a.cur = a.idx = a.thb = -1; return; }
        Mulgeon buteo = null; foreach (var q in a.near) if (q.ppyeo && q.t.IsChildOf(a.l)) buteo = q; float c0 = Jaen(a, a.fa, a.rfa), i0 = Jaen(a, a.ia, a.ria); bool point = i0 < .2f && c0 > .6f; float sc = a.s * transform.lossyScale.x; var hq0 = Quaternion.Inverse(a.h.rotation * Quaternion.Inverse(a.rh)) * a.th.rotation;
        // 납작한 것: 손바닥이 넓은 면을 보게 돌리고, 손을 가장자리까지 물림
        var np = Napjak(a, out var nx, out var ex); bool nap = np != null; a.nap = Mathf.MoveTowards(a.nap, nap ? 1 : 0, dt * 7); if (nap) { var r = Quaternion.FromToRotation(a.N, nx); r.ToAngleAxis(out float g, out var ax); if (g > 180) { g = 360 - g; ax = -ax; } a.nr = Quaternion.AngleAxis(Mathf.Min(g, 80), ax); }
        if (a.nap > .001f && buteo == null) a.h.rotation = Quaternion.Slerp(Quaternion.identity, a.nr, a.nap * a.nap * (3 - 2 * a.nap)) * a.h.rotation; { float g = 0; if (nap) { var z = a.h.rotation * Quaternion.Inverse(a.rh) * a.z; float half = 0; for (int k = 0; k < 3; k++) half += Mathf.Abs(Vector3.Dot(np.t.TransformVector(k == 0 ? new Vector3(ex.x, 0, 0) : k == 1 ? new Vector3(0, ex.y, 0) : new Vector3(0, 0, ex.z)), z)); g = Mathf.Clamp(Vector3.Dot(np.t.TransformPoint(np.m.bounds.center) - a.h.position, z) - half - .034f * sc, -.095f, 0); } a.mk = Mathf.Lerp(a.mk, g, 1 - Mathf.Exp(-22 * dt)); if (Mathf.Abs(a.mk) > .0005f) { var z = a.h.rotation * Quaternion.Inverse(a.rh) * a.z; if (buteo != null) SonmatAp.Milgi(buteo.root, -z * a.mk); else Omgim(a, z * a.mk); } }
        var n = a.N; float c1 = nap ? .24f : 0;
        // 놓인 물건을 짚거나 집을 때 손끝이 파고들면 그만큼 도로 나옴
        { Vector3 pu = default; if (!jwin) { for (int k = 0; k < 3; k++) { var e = Pa(a, pu, out float d); if (d <= .0004f) break; pu += e * Mathf.Min(d, .02f); } pu = Vector3.ClampMagnitude(pu, .034f); } a.pus = Vector3.Lerp(a.pus, pu, 1 - Mathf.Exp(-(pu.sqrMagnitude > a.pus.sqrMagnitude ? 50 : 16) * dt)); if (a.pus.sqrMagnitude > 1e-7f) Omgim(a, a.pus); }
        // 박혔으면 제일 덜 움직이고 빠지는 쪽으로. 손등 쪽이나 온 길로 도로 빠지는 게 먼저
        var za = a.h.rotation * Quaternion.Inverse(a.rh) * a.z; var si = a.h.rotation * Quaternion.Inverse(a.rh) * a.side;
        bool Mak(Vector3 o) { if (Badak(a, o, a.near)) return true; var w = a.h.position; a.h.position = w + o; bool y = !nap && Eomji(a, -30, a.near); if (!y && (nap || jwin)) y = Garak(a, false, a.near) || Garak(a, true, a.near); a.h.position = w; return y; }
        Geom(a, true, jwin ? c1 : i0); Geom(a, false, jwin ? c1 : c0); Vector3 to = default; if (Mak(default))
        {
            float best = 1e9f; void Ga(Vector3 d, float cost) { if (Vector3.Dot(d, a.bid) > .9f) cost *= .72f; for (float x = .005f; x <= Mul && x * cost < best; x += .005f) if (!Mak(d * x)) { best = x * cost; to = d * x; break; } }
            Ga(-n, 1); Ga((-n - za).normalized, 1.05f); Ga(-za, 1.15f); Ga(si, 1.5f); Ga(-si, 1.5f); Ga((-n + si).normalized, 1.25f); Ga((-n - si).normalized, 1.25f); if (best > 1e8f) to = -n * Mul; a.bid = to.normalized;
        }
        else { a.bid = default; if (jwin && !Mak(n * .003f)) { float g = -1; for (float x = .004f; x <= Da; x += .004f) if (Mak(n * x)) { g = x - .003f; break; } if (g > 0) { if (nap) to = n * g; else { float k = Oda(a, false, 1), k2 = Oda(a, true, 1); if (k < 0 && k2 < 0) to = n * g; } } } }
        a.bi = Vector3.Lerp(a.bi, to, 1 - Mathf.Exp(-(to.sqrMagnitude > a.bi.sqrMagnitude ? 45 : 14) * dt)); if (a.bi.sqrMagnitude > 1e-7f) { if (buteo != null) SonmatAp.Milgi(buteo.root, -a.bi); else Omgim(a, a.bi); }
        // 손가락: 펴진 데서부터 처음 닿는 데까지만
        float F(bool ix, float now, ref float s) { float k = -1; if (jwin && !(ix && point)) k = Oda(a, ix, 1); else { Geom(a, ix, now); if (Garak(a, ix, a.near)) { k = now; for (float d = .08f; d < 1; d += .08f) { bool ok = false; foreach (float x in new[] { now - d, now + d }) { if (x < 0 || x > 1.1f) continue; Geom(a, ix, x); if (!Garak(a, ix, a.near)) { k = x; ok = true; break; } } if (ok) break; } } } if (nap) k = Mathf.Max(k, .20f); float want = k < 0 ? now : k; if (s < 0) s = now; s = Mathf.Lerp(s, want, 1 - Mathf.Exp(-(want < s ? 60 : 22) * dt)); Geom(a, ix, s); return s; }
        F(false, c0, ref a.cur); F(true, i0, ref a.idx); var th0 = a.h.rotation * Quaternion.Inverse(a.rh) * hq0;
        // 엄지
        { var hq = a.h.rotation * Quaternion.Inverse(a.rh); (Quaternion.Inverse(hq) * th0 * Quaternion.Inverse(a.rth)).ToAngleAxis(out float d0, out var x0); if (d0 > 180) d0 -= 360; if (Vector3.Dot(x0, a.thx) < 0) d0 = -d0; float want = d0, last = 1e9f; for (float d = nap ? 88 : -34; nap ? d >= -10 : d <= (jwin ? 46 : Mathf.Max(-34, d0)); d += nap ? -7 : 8) { if (Eomji(a, d, a.near)) { last = nap ? d + 5 : d - 6; break; } } if (last < 1e8f) want = jwin || nap ? last : Mathf.Min(d0, last); if (a.thb < -90 || a.thb == -1) a.thb = d0; a.thb = Mathf.Lerp(a.thb, want, 1 - Mathf.Exp(-40 * dt)); a.th.rotation = hq * Quaternion.AngleAxis(a.thb, a.thx) * a.rth; }
    }

    // 쥔 것 가운데 납작한 것. 나란히 받친 것(손바닥이 위)은 빼고. nx는 손바닥이 볼 쪽, ex는 반 크기(물건 기준)
    Mulgeon Napjak(Son a, out Vector3 nx, out Vector3 ex)
    {
        nx = ex = default; Mulgeon best = null; float big = 0; foreach (var q in a.near) { if (!(q.ppyeo ? q.t.IsChildOf(a.l) : q.Jwin(a.h))) continue; float v = q.rad; if (v > big) { big = v; best = q; } } if (best == null) return null; ex = best.m.bounds.extents; var sc = best.t.lossyScale; var w = new Vector3(Mathf.Abs(ex.x * sc.x), Mathf.Abs(ex.y * sc.y), Mathf.Abs(ex.z * sc.z)); int k = w.x <= w.y && w.x <= w.z ? 0 : w.y <= w.z ? 1 : 2; float t = w[k], m = Mathf.Min(w[(k + 1) % 3], w[(k + 2) % 3]); if (m < .013f || t * 2.3f > m) return null;
        nx = best.t.rotation * (k == 0 ? Vector3.right : k == 1 ? Vector3.up : Vector3.forward); if (Vector3.Dot(nx, a.N) < 0) nx = -nx; return nx.y > .8f ? null : best;
    }
    // 손끝(검지, 나머지, 엄지)이 놓인 물건에 박힌 쪽이랑 깊이
    Vector3 Pa(Son a, Vector3 off, out float deep)
    {
        deep = 0; Vector3 e = default; float s = a.s * transform.lossyScale.x, r = .0085f * s - Pil; for (int k = 0; k < 2; k++) { Transform A = k == 0 ? a.ia : a.fa, C = k == 0 ? a.ib : a.fb; Vector3 p = A.position + off, m = C.position + off, t = m + C.rotation * Quaternion.Inverse(k == 0 ? a.rib : a.rfb) * Quaternion.AngleAxis(k == 0 ? a.ti : a.tf, a.ax) * a.z * (.0195f * s); foreach (var q in a.near) { Vector3 back = (a.l.position - a.h.position).normalized; void G(Vector3 u, Vector3 v, ref float dp) { float d = Bak(u, v, r, q, out var x); { var l = Quaternion.Inverse(q.t.rotation) * (v + back * .08f - q.t.position); var ld = Quaternion.Inverse(q.t.rotation) * -back; if (q.c.Raycast(new Ray(l, ld), out var h, .08f + r) && Vector3.Dot(h.normal, -ld) > .2f) { float dd = .08f + r - h.distance; if (dd > d) { d = dd; x = back; } } } if (d <= 0) return; if (Vector3.Dot(x, back) < -.25f) { x = -x; d = 2 * r - d; } if (d > dp) { dp = d; e = x; } } G(m, t, ref deep); G(p, m, ref deep); } } return e;
    }

    // 손에 쥔 물건인가. 손이랑 같이 움직이면 쥔 것, 손만 움직이면 놓인 것
    static bool Jwim(Mulgeon q, Son a, float dt)
    {
        if (q.ppyeo) return q.t.IsChildOf(a.l); Jwi w = null; foreach (var x in q.jwi) if (x.h == a.h) w = x; var L = Quaternion.Inverse(a.h.rotation) * (q.t.position - a.h.position); if (w == null) q.jwi.Add(w = new Jwi { h = a.h, f = -9 }); if (w.f < Time.frameCount - 2) { w.was = q.t.position; w.wasL = L; w.t = 0; w.on = false; w.f = Time.frameCount; return false; }
        float vw = (q.t.position - w.was).magnitude / dt, vl = (L - w.wasL).magnitude / dt; w.was = q.t.position; w.wasL = L; w.f = Time.frameCount; if (vw > .05f && vl < vw * .45f) w.t = Mathf.Min(.2f, w.t + dt); else if (vl > .10f && vw < vl * .5f) w.t = Mathf.Max(-.1f, w.t - dt * 2); w.on = w.t > .05f; return w.on;
    }

    // 손목을 옮기고 팔을 다시 접음. 손이 보는 쪽은 그대로
    static void Omgim(Son a, Vector3 d)
    {
        var hr = a.h.rotation; Vector3 S = a.u.position, E = a.l.position, W = a.h.position, C = W + d; float U = (E - S).magnitude, F = (W - E).magnitude; var t = C - S; float m = Mathf.Clamp(t.magnitude, Mathf.Abs(U - F) + .01f, (U + F) * .998f); var td = t.normalized; var pp = Vector3.ProjectOnPlane(E - S, td); if (pp.sqrMagnitude < 1e-8f) return; pp.Normalize(); float c = Mathf.Clamp((U * U + m * m - F * F) / (2 * U * m), -1, 1); var el = S + td * (U * c) + pp * (U * Mathf.Sqrt(1 - c * c));
        a.u.rotation = Quaternion.FromToRotation(E - S, el - S) * a.u.rotation; a.l.rotation = Quaternion.FromToRotation(a.h.position - a.l.position, S + td * m - a.l.position) * a.l.rotation; a.h.rotation = hr;
    }

    // ── 제 몸 ── 손이 배나 머리에 파묻혔으면 밖으로
    public static readonly (int b, Vector3 a, Vector3 c, float r)[] Tong_ = { (3, new Vector3(0, 1.10f, -.006f), new Vector3(0, 1.11f, -.006f), .130f), (2, new Vector3(-.045f, .80f, 0), new Vector3(.045f, .80f, 0), .084f), (1, new Vector3(-.04f, .68f, 0), new Vector3(.04f, .68f, 0), .095f), (0, new Vector3(-.045f, .55f, 0), new Vector3(.045f, .55f, 0), .088f) };
    readonly Vector3[] mil = new Vector3[2];
    void Mom(float dt)
    {
        if (bone == null || bone.Length < 4) return; for (int i = 0; i < 2; i++)
        {
            var a = son[i]; float sc = transform.lossyScale.x; var r = a.h.rotation * Quaternion.Inverse(a.rh); var p = a.h.position + r * a.z * (.040f * a.s * sc) ; Vector3 to = default; foreach (var q in Tong_)
            {
                if (q.b == 3 && at.Length > 3 && Mathf.Abs(at[3].y - .98f) > .3f) continue; var bq = bone[q.b].rotation * Quaternion.Inverse(rest[q.b]); var o = bone[q.b].position; Vector3 x = o + bq * (q.a - at[q.b]) * sc, y = o + bq * (q.c - at[q.b]) * sc; var d = y - x; float k = d.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(p + to - x, d) / d.sqrMagnitude) : 0; var v = p + to - (x + d * k); float l = v.magnitude, over = (q.r + .006f) * sc - l; if (over > 0 && l > .01f) to += v / l * Mathf.Min(over, .06f);
            }
            mil[i] = Vector3.Lerp(mil[i], to, 1 - Mathf.Exp(-(to.sqrMagnitude > mil[i].sqrMagnitude ? 40 : 14) * dt)); if (mil[i].sqrMagnitude > 1e-7f) Omgim(a, mil[i]);
        }
    }
}

// 손에 붙어 있는 물건은 손 대신 물건을 옮김. 다음 장이 시작되면 도로 제자리에 두어서 자꾸 밀려나지 않게
[DefaultExecutionOrder(-1000)]
public class SonmatAp : MonoBehaviour
{
    static SonmatAp one; readonly List<(Transform t, Vector3 was, Vector3 put)> l = new List<(Transform, Vector3, Vector3)>();
    public static void Milgi(Transform t, Vector3 d) { if (!one) { one = new GameObject("손맞춤 제자리").AddComponent<SonmatAp>(); DontDestroyOnLoad(one.gameObject); } var w = t.localPosition; t.position += d; one.l.Add((t, w, t.localPosition)); }
    // 손을 고치기 전 자세를 적어 뒀다가 다음 장 처음에 되돌림. 놀이 코드가 고친 손 자리를 보고 물건을 또 옮기면 둘이 서로 밀려서
    readonly List<(Transform t, Quaternion was)> j = new List<(Transform, Quaternion)>();
    public static void Jaseh(Sonmat m) { if (!one) { one = new GameObject("손맞춤 제자리").AddComponent<SonmatAp>(); DontDestroyOnLoad(one.gameObject); } foreach (var a in m.son) { one.J(a.u); one.J(a.l); one.J(a.h); one.J(a.ia); one.J(a.ib); one.J(a.fa); one.J(a.fb); one.J(a.th); } }
    public static void Jaseh(Transform[] l, Transform palm) { Itda(); foreach (var t in l) one.J(t); if (palm) one.pa.Add((palm, palm.localPosition, palm.localRotation)); } readonly List<(Transform t, Vector3 p, Quaternion q)> pa = new List<(Transform, Vector3, Quaternion)>();
    static void Itda() { if (!one) { one = new GameObject("손맞춤 제자리").AddComponent<SonmatAp>(); DontDestroyOnLoad(one.gameObject); } }
    void J(Transform t) => j.Add((t, t.localRotation));
    static readonly List<System.Action> dw = new List<System.Action>(); public static void Dwitda(System.Action a) { Itda(); dw.Add(a); }      // 이번 장에만 바꿔 둔 값을 다음 장 처음에 되돌림
    void Doro() { for (int i = j.Count - 1; i >= 0; i--) if (j[i].t) j[i].t.localRotation = j[i].was; j.Clear(); foreach (var q in pa) if (q.t) { q.t.localPosition = q.p; q.t.localRotation = q.q; } pa.Clear(); }
    void Update() { Doro(); foreach (var a in dw) a(); dw.Clear(); for (int i = l.Count - 1; i >= 0; i--) { var q = l[i]; if (q.t && q.t.localPosition == q.put) q.t.localPosition = q.was; } l.Clear(); }
}
