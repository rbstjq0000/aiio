using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 동네에서 굴러다니는 것(공, 우유갑, 깡통)이 맵이랑 사람한테 부딪히는 판. 장면 물리랑 따로 떼어 둬서 길 찾기나 카메라는 모름
// 맵은 Resources/Buditchim/<장면>이 있으면 그 모양 그대로, 없으면 장면에 있는 막는 상자를 베낌. 사람은 걷는 대로 따라다니는 기둥이라 공을 밀고 막기만 함
public class GongPan
{
    public const float H = 1f / 120;
    // 이름, 반지름(상자면 0), 상자 크기, 무게, 튐, 구를 때 느려지는 정도
    public class Jong { public string n; public float r, kg, twim, neurim; public Vector3 box, mid; public int ga; public bool rc, bi; }      // ga는 스스로 가는 것. 1 뒤로차, 2 태엽 병아리, 3 개구리. mid는 모형 한가운데
    public static readonly Dictionary<int, Jong> Da = new Dictionary<int, Jong>
    {
        { -1, new Jong { n = "고무공", r = .085f, kg = .18f, twim = .74f, neurim = 1.0f } }, { 33, new Jong { n = "축구공", r = .105f, kg = .43f, twim = .62f, neurim = 1.1f } },
        { 8, new Jong { n = "탱탱볼", r = .0135f, kg = .011f, twim = .88f, neurim = .7f } }, { -3, new Jong { n = "두부", box = new Vector3(.2f, .03f, .2f), kg = .3f, twim = .1f } }, { -4, new Jong { n = "계란", box = new Vector3(.2f, .03f, .2f), kg = .3f, twim = .1f } }, { -5, new Jong { n = "보리차", box = new Vector3(.18f, .07f, .18f), kg = .4f, twim = .1f } }, { -2, new Jong { n = "우유갑", box = new Vector3(.057f, .122f, .056f), kg = .06f, twim = .18f } }, { 46, new Jong { n = "무선 조종차", box = RcMom.Keugi, kg = 2, twim = .2f, rc = true } },
        { 47, new Jong { n = "변신 로봇", box = new Vector3(.104f, .060f, .206f), mid = new Vector3(0, .030f, 0), kg = .55f, twim = .15f, ga = 4 } }, { 48, new Jong { n = "변신 로봇", box = new Vector3(.126f, .286f, .088f), mid = new Vector3(0, -.001f, -.020f), kg = .55f, twim = .12f } }, { 49, new Jong { n = "펌프 물총", box = new Vector3(.090f, .250f, .575f), mid = new Vector3(0, .074f, .137f), kg = .9f, twim = .12f } }, { 50, new Jong { n = "번쩍 칼", box = new Vector3(.170f, .034f, .262f), mid = new Vector3(0, 0, -.016f), kg = .24f, twim = .2f } }, { 51, new Jong { n = "스티로폼 비행기", box = new Vector3(.780f, .080f, .660f), mid = new Vector3(0, .020f, -.062f), kg = .11f, twim = .1f, bi = true } }
    };
    // 내려놓을 수 있는 장난감. 크기는 모형에서 재고 무게랑 튐은 어림. 너무 얇은 것은 뚫으니 8mm까지만
    static readonly Dictionary<int, (float kg, float twim, int ga)> Sangja_ = new Dictionary<int, (float, float, int)> { { 10, (.004f, .15f, 3) }, { 13, (.05f, .12f, 0) }, { 20, (.006f, .1f, 0) }, { 21, (.10f, .05f, 0) }, { 22, (.04f, .15f, 0) }, { 23, (.05f, .1f, 0) }, { 24, (.05f, .1f, 0) }, { 25, (.05f, .1f, 0) }, { 26, (.05f, .1f, 0) }, { 27, (.06f, .15f, 0) }, { 28, (.01f, .1f, 0) }, { 34, (.05f, .2f, 0) }, { 35, (.006f, 0, 0) }, { 36, (.012f, .1f, 2) }, { 37, (.012f, .25f, 1) }, { 38, (.05f, .4f, 0) }, { 39, (.02f, .1f, 0) }, { 40, (.12f, .1f, 0) } };
    public static bool Doe(int k) => Da.ContainsKey(k) || Sangja_.ContainsKey(k);
    public static Jong Of(int k)
    {
        if (Da.TryGetValue(k, out var j)) return j; var (kg, tw, ga) = Sangja_[k]; var b = Meok.Look_(k, out _).bounds; float m = .008f; return Da[k] = new Jong { n = Purse.Names[k], kg = kg, twim = tw, ga = ga, mid = b.center, box = new Vector3(Mathf.Max(m, b.size.x), Mathf.Max(m, b.size.y), Mathf.Max(m, b.size.z)) };
    }
    public class Gong { public RcMom rc; public Quaternion eotQ = Quaternion.identity; public int id; public Jong j; public Rigidbody b; public Transform t; public bool ttang; public float meom, sori; internal Vector3 p0, p1, v0; internal Quaternion q0, q1; public Vector3 swim, eot; public float him, gt, gabT, galT, hwi, ddeu; public bool motga, bital; internal Collider c; internal PhysicsMaterial mt; internal Transform an; internal float anT; public Vector3 F => Vector3.ProjectOnPlane(q1 * Vector3.forward, Vector3.up).normalized; public Vector3 V { get => b ? b.linearVelocity : Vector3.zero; set { if (!b) return; b.WakeUp(); b.linearVelocity = value; v0 = value; meom = 0; } } public Vector3 P => p1; public bool Keun => j.r > .05f || j.rc; public float Nopi => j.rc ? .105f : j.r > 0 ? j.r : c ? c.bounds.extents.y : j.box.y / 2; }
    class Sa { public Transform t; public Rigidbody b; public Collider c; public bool on; }
    public readonly List<Gong> gong = new List<Gong>(); readonly List<Sa> sa = new List<Sa>(); public int tto, dol;      // 시험에서 봄. 벽을 뚫어서 되돌린 번수, 못 가는 데서 되돌아온 번수
    public readonly List<(Gong g, float kk, Vector3 p, Vector3 v)> bak = new List<(Gong, float, Vector3, Vector3)>();      // 이번 장에 부딪힌 것. 세기, 자리, 부딪히기 바로 앞 빠르기
    public System.Action<Gong, float> kung; public System.Func<Vector3, bool> gal;      // gal은 걸어서 갈 수 있는 자리인가
    Scene s; PhysicsScene ps; float nam; Bounds teul; bool moreae; Vector3 mw; static int beon; readonly PhysicsMaterial mak = new PhysicsMaterial { bounciness = .25f, dynamicFriction = .5f, staticFriction = .5f }, ttang_ = new PhysicsMaterial { bounciness = 1, dynamicFriction = .6f, staticFriction = .6f };      // 튐은 곱하기로 섞음. 바닥이 1이라 공 값이 그대로 나고 사람 다리는 덜 튐

    // 맵 모양은 처음 쓸 때 셈하는 데 몇 초 걸려서 딴 줄기에서 미리 해 둠. 한번 하면 켜져 있는 동안 그대로
    static readonly Dictionary<string, Mesh> mo = new Dictionary<string, Mesh>(); static readonly Dictionary<string, System.Threading.Tasks.Task> gup = new Dictionary<string, System.Threading.Tasks.Task>();
    static Mesh Mo(string map) { if (!mo.TryGetValue(map, out var m) || !m) mo[map] = m = Resources.Load<Mesh>("Buditchim/" + map); return m; }
    static string[] Mos(string map) => map == "Maeul" ? new[] { "Maeul", "MaeulGi" } : new[] { map };      // 놀이터 기구가 따로(몸은 기구를 안 쓰고 공만 씀)
    public static void Miri(string map) { foreach (var q in Mos(map)) Miri1(q); }
    static void Miri1(string map) { if (gup.ContainsKey(map)) return; var m = Mo(map); if (!m) return; var id = m.GetEntityId(); gup[map] = System.Threading.Tasks.Task.Run(() => { float a = System.Environment.TickCount; Physics.BakeMesh(id, false); gupT = (System.Environment.TickCount - a) / 1000; }); }
    public static bool Miri_(string map) => System.Array.TrueForAll(Mos(map), q => !gup.TryGetValue(q, out var t) || t.IsCompleted); public static float gupT;
    public static GongPan Make(string map)
    {
        var o = new GongPan(); o.s = SceneManager.CreateScene("공판" + beon++, new CreateSceneParameters(LocalPhysicsMode.Physics3D)); o.ps = o.s.GetPhysicsScene(); var das = new List<Mesh>(); foreach (var n in Mos(map)) { var m = Mo(n); if (!m) continue; das.Add(m); if (gup.TryGetValue(n, out var il)) il.Wait(); } var mesh = das.Count > 0 ? das[0] : null; bool first = true; o.moreae = map is "Nori" or "Maeul"; o.mw = map == "Maeul" ? new Vector3(47, 0, 26.8f) : Vector3.zero;      /* EolMap.NolJa */
        foreach (var m in das) { var g = o.New("맵"); var q = g.AddComponent<MeshCollider>(); q.sharedMesh = m; q.sharedMaterial = o.ttang_; q.contactOffset = .002f; }
        foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
        {
            if (!c.enabled || c.isTrigger || c.name == "맵 밖" || c is CharacterController || c is MeshCollider || c.gameObject.scene == o.s || c.GetComponentInParent<FolkAnim>() || c.attachedRigidbody) continue; if (das.Exists(m => Mosam(m, c.bounds))) continue;
            var g = o.New(c.name); g.transform.SetPositionAndRotation(c.transform.position, c.transform.rotation); g.transform.localScale = c.transform.lossyScale; if (c is BoxCollider b) { var q = g.AddComponent<BoxCollider>(); q.center = b.center; q.size = b.size; } else if (c is CapsuleCollider k) { var q = g.AddComponent<CapsuleCollider>(); q.center = k.center; q.radius = k.radius; q.height = k.height; q.direction = k.direction; } else if (c is SphereCollider p) { var q = g.AddComponent<SphereCollider>(); q.center = p.center; q.radius = p.radius; } else { Object.Destroy(g); continue; } { var q = g.GetComponent<Collider>(); q.sharedMaterial = o.ttang_; q.contactOffset = .002f; }
            if (first) { o.teul = c.bounds; first = false; } else o.teul.Encapsulate(c.bounds);
        }
        // 노는 자리. 놀이터 바닥 상자는 60미터 밖까지 있어서 그걸로 재면 나간 공을 못 찾음
        if (map == "Nori") o.teul = new Bounds(new Vector3(2.5f, 3, -.6f), new Vector3(25.5f, 14, 23.4f)); else if (mesh) { if (first) o.teul = mesh.bounds; else o.teul.Encapsulate(mesh.bounds); } Matmap.ps = o.ps; Matmap.on = true; return o;
    }
    // 진짜 모양이 있는 자리에서는 어림잡은 상자를 버림. 바닥이랑 큰 벽은 그대로
    static readonly Dictionary<Mesh, HashSet<Vector3Int>> kan = new Dictionary<Mesh, HashSet<Vector3Int>>();
    static bool Mosam(Mesh m, Bounds b)
    {
        if (b.size.y < .1f || b.size.x > 7 || b.size.z > 7 || b.max.y < .12f || b.size.x > 1.5f && b.size.z > 1.5f && b.max.y < .35f) return false; if (!kan.TryGetValue(m, out var h)) { kan[m] = h = new HashSet<Vector3Int>(); foreach (var p in m.vertices) h.Add(Vector3Int.FloorToInt(p / .25f)); }
        int n = 0; var a = Vector3Int.FloorToInt(b.min / .25f); var z = Vector3Int.FloorToInt(b.max / .25f); for (int x = a.x; x <= z.x; x++) for (int y = Mathf.Max(0, a.y); y <= z.y; y++) for (int w = a.z; w <= z.z; w++) if (h.Contains(new Vector3Int(x, y, w))) n++; return n >= 4;
    }
    GameObject New(string n) { var g = new GameObject(n); SceneManager.MoveGameObjectToScene(g, s); return g; }
    public Gong Neoki(int id, int k, Vector3 p, Vector3 v, Quaternion q, Transform look)
    {
        var j = Da[k]; var g = New(j.n); g.layer = 4; g.transform.SetPositionAndRotation(p, q); Collider c; if (j.r > 0) { var o = g.AddComponent<SphereCollider>(); o.radius = j.r; c = o; } else if (j.bi) { var o = g.AddComponent<BoxCollider>(); o.size = new Vector3(.03f, .07f, .64f); c = o; } else { var o = g.AddComponent<BoxCollider>(); o.size = j.rc ? new Vector3(.16f, .09f, .37f) : j.box; if (j.rc) o.center = new Vector3(0, -.015f, 0); c = o; }
        c.contactOffset = Mathf.Min(.003f, j.r > 0 ? j.r * .15f : .002f); var mt = new PhysicsMaterial { bounciness = j.twim, dynamicFriction = j.ga is 1 or 2 or 4 ? .05f : .55f, staticFriction = j.ga is 1 or 2 or 4 ? .05f : .6f, bounceCombine = PhysicsMaterialCombine.Multiply, frictionCombine = j.ga is 1 or 2 or 4 ? PhysicsMaterialCombine.Minimum : PhysicsMaterialCombine.Average }; c.sharedMaterial = mt; if (j.bi) foreach (var (at, si) in new[] { (new Vector3(0, .015f, .055f), new Vector3(.74f, .02f, .12f)), (new Vector3(0, .005f, -.26f), new Vector3(.26f, .015f, .07f)) }) { var o = g.AddComponent<BoxCollider>(); o.size = si; o.center = at; o.contactOffset = .002f; o.sharedMaterial = mt; }
        var b = g.AddComponent<Rigidbody>(); b.mass = j.kg; b.maxAngularVelocity = 1000; b.maxDepenetrationVelocity = 2; if (j.ga > 0) { b.centerOfMass = Vector3.down * j.box.y * .3f; b.inertiaTensor = j.box.sqrMagnitude * j.kg / 6 * Vector3.one; } b.linearDamping = .06f; b.angularDamping = j.r > 0 ? .15f : 1.2f; b.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; b.solverIterations = 12; b.sleepThreshold = .001f; b.interpolation = RigidbodyInterpolation.None;
        var r = new Gong { id = id, j = j, b = b, t = look, p0 = p, p1 = p, q0 = q, q1 = q, swim = p, c = c, mt = mt }; if (j.rc) { r.rc = new RcMom(); RcMom.Jja(g, b, mt); } if (j.bi) { b.linearDamping = 0; b.angularDamping = .05f; } r.V = v; gong.Add(r); return r;
    }
    public void Ppaegi(Gong g) { if (g == null) return; gong.Remove(g); if (g.b) Object.Destroy(g.b.gameObject); }
    public void Saram(Transform t) { if (!t || sa.Exists(q => q.t == t)) return; var g = New("사람"); g.layer = 4; g.transform.position = t.position; var c = g.AddComponent<CapsuleCollider>(); c.radius = .17f; c.height = 1.42f; c.center = Vector3.up * .54f; c.sharedMaterial = mak; c.contactOffset = .002f;      // 밑은 땅속으로. 둥근 밑이 땅에 닿으면 작은 공이 그 틈에 끼어 박힘
        var b = g.AddComponent<Rigidbody>(); b.isKinematic = true; b.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative; sa.Add(new Sa { t = t, b = b, c = c, on = true }); }
    // 방금 차거나 던진 사람 다리에 제 공이 안 걸리게
    public void Tong(Gong g, Transform t, float sec = .3f) { var q = sa.Find(o => o.t == t); if (q == null || g == null || !g.c || !q.b.gameObject.activeSelf) return; if (g.an && g.an != t) { var w = sa.Find(o => o.t == g.an); if (w != null) Musi(g, w.c, false); } Musi(g, q.c, true); g.an = t; g.anT = sec; }
    static void Musi(Gong g, Collider c, bool on) { if (g.rc == null && !g.j.bi) Physics.IgnoreCollision(g.c, c, on); else foreach (var q in g.b.GetComponents<Collider>()) Physics.IgnoreCollision(q, c, on); }

    public void Step(float dt)
    {
        bak.Clear(); nam += Mathf.Min(dt, .34f); int n = Mathf.FloorToInt(nam / H); nam -= n * H; if (n == 0) return;      // 걷기도 .33초까지 따라가니 공도 그만큼. 덜 따라가면 느린 창에서 공만 느려짐
        float jang = n * H;
        // 걸어온 것이 아니라 자리를 옮긴 사람(앉기, 내리기)은 쓸고 가지 않음
        for (int i = sa.Count - 1; i >= 0; i--) { var q = sa[i]; bool on = q.t && q.t.gameObject.activeInHierarchy; if (!q.t) { Object.Destroy(q.b.gameObject); sa.RemoveAt(i); continue; } if (on != q.on) { q.on = on; q.b.gameObject.SetActive(on); q.b.position = q.t.position; } if (on && (q.b.position - q.t.position).magnitude > 7 * jang + .05f) q.b.position = q.t.position; }
        foreach (var g in gong) { if (g.anT > 0 && (g.anT -= jang) <= 0 && g.an) { var q = sa.Find(o => o.t == g.an); if (q != null && g.c) Musi(g, q.c, false); g.an = null; } if (g.meom > .4f && (g.galT -= jang) <= 0) { g.galT = .5f; g.motga = gal != null && !gal(g.p1); if (!g.motga && g.ttang) g.swim = g.p1; } if (g.motga && g.meom > 2.5f && (g.gabT += jang) > 1.5f) { g.gabT = 0; bool wi = g.p1.y > g.swim.y + 1.6f && g.p1.y < g.swim.y + 4.6f; if (g.meom > (wi ? 75 : 9) || !wi && !Boyeo(g.p1)) Dora(g); /* 천막이나 지붕에 얹힌 것은 1분 남짓 둠. 밑에서 딴 걸 던져 맞혀 떨어뜨릴 수 있게 */ } }
        for (int k = 0; k < n; k++)
        {
            foreach (var q in sa) if (q.on) q.b.MovePosition(Vector3.Lerp(q.b.position, q.t.position, 1f / (n - k)));
            foreach (var g in gong) { g.p0 = g.b.position; g.q0 = g.b.rotation; g.v0 = g.b.linearVelocity; if (g.rc != null) g.rc.Step(ps, g.b, H, Moraenga(g.p0)); if (g.j.ga > 0 && g.him > 0 || g.j.ga == 4 && !g.b.IsSleeping()) Ga(g); if (g.j.bi) { if (!g.ttang && !g.b.IsSleeping()) { Vector3 bv = g.b.linearVelocity, bw = g.b.angularVelocity; BiMom.Step(ref bv, g.b.rotation, ref bw, g.ddeu, g.hwi, H); g.b.linearVelocity = bv; g.b.angularVelocity = bw; } } else if ((g.hwi != 0 || g.ddeu != 0) && !g.ttang) { var hv = Vector3.ProjectOnPlane(g.b.linearVelocity, Vector3.up).normalized; g.b.linearVelocity += (Vector3.Cross(Vector3.up, hv) * g.hwi + Vector3.up * g.ddeu) * H; } } ps.Simulate(H);
            foreach (var g in gong)
            {
                if (g.b.IsSleeping()) { g.p0 = g.p1; g.q0 = g.q1; g.meom += H; continue; }
                g.p1 = g.b.position; g.q1 = g.b.rotation; var v = g.b.linearVelocity; float kk = (v - g.v0 - Physics.gravity * H).magnitude; g.sori -= H; if (kk > .9f && bak.Count < 64) bak.Add((g, kk, g.p1, g.v0)); if (kk > .7f && g.sori <= 0) { g.sori = .07f; kung?.Invoke(g, kk); }
                // 한 걸음에 벽을 뚫었으면 벽 앞으로 도로
                var d = g.p1 - g.p0; float far = d.magnitude; if (far > .02f && ps.Raycast(g.p0, d / far, out var w, far) && !w.rigidbody) { tto++; g.p1 = g.b.position = w.point + w.normal * (g.Nopi + .001f); g.b.linearVelocity = v = Vector3.Reflect(v, w.normal) * .3f; }
                g.ttang = ps.Raycast(g.p1, Vector3.down, out var h, g.Nopi + .025f); if (g.ttang && h.rigidbody) g.ttang = h.rigidbody != g.b && h.rigidbody.isKinematic == false;
                // 네모난 것도 미끄럼틀이나 천막처럼 가파른 데서는 안 멈추고 미끄러져 내려옴
                if (g.j.r <= 0 && g.rc == null && g.j.ga is not (1 or 2 or 4)) { bool bi = ps.Raycast(g.p1, Vector3.down, out var hb, g.j.box.magnitude * .7f + .03f) && !hb.rigidbody && hb.normal.y < .94f; if (bi != g.bital) { g.bital = bi; g.mt.dynamicFriction = bi ? .08f : .55f; g.mt.staticFriction = bi ? .08f : .6f; g.mt.frictionCombine = bi ? PhysicsMaterialCombine.Minimum : PhysicsMaterialCombine.Average; } }
                bool mo = g.p1.y < g.Nopi + .06f && Moraenga(g.p1); g.mt.bounciness = g.j.twim * (mo ? .4f : 1);
                if (g.ttang && g.j.r > 0) { var f = Vector3.ProjectOnPlane(v, h.normal); float m = f.magnitude, ne = g.j.neurim * (mo ? 4 : 1); if (m > .001f) { float u = Mathf.Max(0, m - ne * H) / m; g.b.linearVelocity = v - f * (1 - u); g.b.angularVelocity *= u; } if (m < .06f && Mathf.Abs(v.y) < .06f && 1 - h.normal.y < .008f) { g.b.linearVelocity = g.b.angularVelocity = Vector3.zero; g.b.Sleep(); } }
                g.meom = v.sqrMagnitude < .02f ? g.meom + H : 0; if (g.p1.y < teul.min.y - 1 || g.p1.y < g.swim.y - 5 || g.p1.x < teul.min.x || g.p1.x > teul.max.x || g.p1.z < teul.min.z || g.p1.z > teul.max.z) Dora(g);
            }
        }
    }
    bool Moraenga(Vector3 p) { p -= mw; return moreae && p.y < .2f && (Mathf.Abs(p.x - .6f) < 4.35f && Mathf.Abs(p.z - 1.2f) < 3.15f || Mathf.Abs(p.x - 10.4f) < 3 && Mathf.Abs(p.z - 1.6f) < 3); }
    void Dora(Gong g)
    {
        // 돌아갈 자리까지 밖이면 끝없이 되돌림. 안쪽으로 당겨 둠
        dol++; var s = g.swim; s.x = Mathf.Clamp(s.x, teul.min.x + .4f, teul.max.x - .4f); s.z = Mathf.Clamp(s.z, teul.min.z + .4f, teul.max.z - .4f); if (s != g.swim && ps.Raycast(new Vector3(s.x, s.y + 2, s.z), Vector3.down, out var h, 12)) s.y = h.point.y + g.Nopi; g.swim = s;
        g.p0 = g.p1 = g.b.position = g.swim + Vector3.up * .1f; g.V = Vector3.zero; g.motga = false; g.him = 0; }
    static bool Boyeo(Vector3 p) { var c = Camera.main; if (!c) return false; var q = c.WorldToViewportPoint(p); return q.z > 0 && q.x > -.05f && q.x < 1.05f && q.y > -.05f && q.y < 1.05f; }
    // 스스로 가는 것. him은 감긴 만큼(0~1), gt는 놓은 다음 흐른 시간. 바퀴나 발이 땅에 닿아 있을 때만 밂
    // 손으로 밀어 굴리는 차. 바퀴가 바닥에 닿아 있으면 앞뒤로만 구르고 옆으로는 안 밀림. 뒤집히면 바닥에 긁혀서 섬
    void Gulleo(Gong g)
    {
        var up = g.b.rotation * Vector3.up; bool ba = up.y > .7f && g.ttang; float mu = ba ? .05f : .5f; if (g.mt.dynamicFriction != mu) { g.mt.dynamicFriction = g.mt.staticFriction = mu; g.mt.frictionCombine = ba ? PhysicsMaterialCombine.Minimum : PhysicsMaterialCombine.Average; } if (!ba) return;
        var v = g.b.linearVelocity; var f = Vector3.ProjectOnPlane(g.b.rotation * Vector3.forward, Vector3.up).normalized; var r = Vector3.Cross(Vector3.up, f); float a = Vector3.Dot(v, f), y = Vector3.Dot(v, r); if (g.him > 0) { a = 1.2f + 4.4f * g.him; g.him = 0; g.b.WakeUp(); } bool mo = Moraenga(g.p0); a = Mathf.MoveTowards(a, 0, ((mo ? 5 : .55f) + .16f * Mathf.Abs(a)) * H); var w = g.b.angularVelocity; w.y *= Mathf.Exp(-9 * H); g.b.angularVelocity = w; g.b.linearVelocity = f * a + r * y * Mathf.Exp(-16 * H) + Vector3.up * v.y;
    }
    void Ga(Gong g)
    {
        if (g.j.ga == 4) { Gulleo(g); return; } g.gt += H; g.b.WakeUp(); g.meom = 0; var up = g.b.rotation * Vector3.up; if (!g.ttang && g.gt > .1f || up.y < .6f) { if (up.y < .6f) g.him = Mathf.Max(0, g.him - H * .5f); return; } var f = Vector3.ProjectOnPlane(g.b.rotation * Vector3.forward, Vector3.up).normalized; var v = g.b.linearVelocity; float a = Vector3.Dot(v, f), y = Vector3.Dot(v, Vector3.Cross(Vector3.up, f));
        if (g.j.ga == 1) { a += (11.5f * g.him - (2.1f + .3f * a * a) * Mathf.Sign(a)) * H; g.him = Mathf.Max(0, g.him - H * .85f); if (g.him < .05f && a < .05f) { g.him = 0; a = 0; } }
        else if (g.j.ga == 2) { a = Mathf.MoveTowards(a, .086f, 2 * H); g.him = Mathf.Max(0, g.him - H / 13); if (g.him <= 0) a = 0; g.b.angularVelocity = new Vector3(0, .25f * Mathf.Sin(g.gt * .7f + g.id), 3.2f * Mathf.Cos(g.gt * 26) * .35f); }
        else { g.b.linearVelocity = f * Mathf.Lerp(.5f, 1.2f, g.him) + Vector3.up * Mathf.Lerp(1.0f, 1.7f, g.him); g.him = 0; return; }
        g.b.linearVelocity = f * a + Vector3.Cross(Vector3.up, f) * y * Mathf.Exp(-14 * H) + Vector3.up * v.y;
    }
    // 남이 굴리는 것은 편지가 올 때마다 셈한 자리가 조금씩 옮겨짐. 그만큼(eot)은 눈에 안 띄게 서서히 지움
    public void Olgim(Gong g, Vector3 p) { var d = p - g.b.position; g.b.position = p; g.p0 += d; g.p1 += d; g.eot -= d; if (g.eot.sqrMagnitude > 2.6f) g.eot = Vector3.zero; }
    public void Geurim() { float u = Mathf.Clamp01(nam / H), e = Mathf.Exp(-14 * Time.deltaTime); foreach (var g in gong) if (g.t) { if (g.rc != null || g.j.bi) g.eotQ = Quaternion.Slerp(Quaternion.identity, g.eotQ, e); g.t.SetPositionAndRotation(Vector3.Lerp(g.p0, g.p1, u) + (g.eot *= e), g.eotQ * Quaternion.Slerp(g.q0, g.q1, u)); } }
    public void OlgimQ(Gong g, Quaternion q) { g.eotQ = g.eotQ * g.b.rotation * Quaternion.Inverse(q); g.b.rotation = g.q0 = g.q1 = q; }
    // 그 자리까지 막힌 데가 없나
    public bool Teum(Vector3 a, Vector3 b) { var d = b - a; return !ps.Raycast(a, d.normalized, out var h, d.magnitude) || h.rigidbody; }
    public void Chiugi() { Matmap.on = false; gong.Clear(); sa.Clear(); if (s.IsValid() && s.isLoaded) SceneManager.UnloadSceneAsync(s); }
}

// 혼자 갖고 노는 장난감(Jang*)이 부딪힐 것을 볼 때 쓰는 것. 동네에서는 공이 구르는 판의 진짜 모양(미끄럼틀, 턱, 진열대)을, 다른 데서는 장면 것을 봄. 그 판의 사람이랑 물건은 켜 4번이라 안 걸림
public static class Matmap
{
    public static PhysicsScene ps; public static bool on; static PhysicsScene P => on && ps.IsValid() ? ps : Physics.defaultPhysicsScene;
    public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit h, float far, int mask, QueryTriggerInteraction q) => P.Raycast(o, d, out h, far, mask, q);
    public static bool Raycast(Vector3 o, Vector3 d, float far, int mask, QueryTriggerInteraction q) => P.Raycast(o, d, far, mask, q);
    public static bool Linecast(Vector3 a, Vector3 b, out RaycastHit h, int mask, QueryTriggerInteraction q) { var d = b - a; return P.Raycast(a, d.normalized, out h, d.magnitude, mask, q); }
    public static bool Linecast(Vector3 a, Vector3 b, int mask, QueryTriggerInteraction q) => Linecast(a, b, out _, mask, q);
    public static int SphereCastNonAlloc(Vector3 o, float r, Vector3 d, RaycastHit[] hit, float far, int mask, QueryTriggerInteraction q) => P.SphereCast(o, r, d, hit, far, mask, q);
    public static int OverlapSphereNonAlloc(Vector3 o, float r, Collider[] c, int mask, QueryTriggerInteraction q) => P.OverlapSphere(o, r, c, mask, q);
}
