#if EOL
using System.Collections.Generic;
using UnityEngine;

// 얼음땡 하는 곳들. 상자로만 세운 것이라 자리랑 크기만 여기서 고치면 됨
// 공터는 뻥 뚫림, 놀이터는 가운데 모래에서 발이 느려짐, 주차장은 넓고 차 사이로 빙빙 돎, 교실은 좁고 책상 줄뿐
public partial class EolMap
{
    public enum K { Box, Low, Car, Van, Slide, Jungle, Tree, Tires, Seesaw, Desk, Table, Sand, Round, Wall, Shelf, Cart, Booth, Tank }
    public string name, pre; public float hx, hz, ease = 1; public Vector2 meet; public float around = 1.5f; public (K k, float x, float z, float w, float d, float h)[] obs; public Color floor, wall;      // hx, hz는 판 반쪽. ease는 술래 빠르기에 곱함. meet는 가위바위보 하는 자리
    public static readonly EolMap[] All =
    {
        new EolMap { name = "공터", hx = 7, hz = 7, meet = new Vector2(.6f, -2.1f), floor = new Color(.56f, .55f, .53f), wall = new Color(.42f, .43f, .45f), obs = new[] { (K.Box, -2.6f, 2.2f, 2.4f, 1.3f, 1.1f), (K.Box, 3.1f, -2.4f, 1.3f, 2.4f, 1.1f), (K.Low, 2.4f, 2.6f, 3.0f, .34f, .36f), (K.Low, -3.2f, -1.8f, .34f, 3.0f, .36f), (K.Low, -.6f, -4.3f, 2.6f, .34f, .36f), (K.Box, .2f, .1f, .9f, .9f, 1.0f) } },
        // 놀이터만 진짜 모양을 입힌 것(Resources/Eol/Nori.prefab, 짜는 건 Editor/BuildEol.cs). 여기 obs는 막히는 자리만
        new EolMap { name = "놀이터", pre = "Eol/Nori", mid = new Vector2(2.5f, 1), hx = 11.5f, hz = 8.5f, meet = new Vector2(-3, -4.3f), floor = new Color(.60f, .54f, .46f), wall = new Color(.40f, .47f, .40f), obs = new[] { (K.Sand, .6f, 1.2f, 8.7f, 6.3f, 0), (K.Slide, -1.6f, 1.6f, 1.2f, 4.1f, 1.7f), (K.Sand, 10.4f, 1.6f, 6, 6, 0), (K.Jungle, 10.4f, 1.6f, 3.42f, 3.42f, 1.8f), (K.Round, 6f, -3.2f, 2.28f, 2.28f, .95f), (K.Box, -7f, -3.5f, .22f, 4.3f, 1.3f), (K.Seesaw, -6.1f, 2f, .34f, 3.0f, .42f), (K.Seesaw, -4.9f, 2f, .34f, 3.0f, .42f), (K.Box, 3.56f, 5.3f, .22f, 1.9f, 1.9f), (K.Box, 7.24f, 5.3f, .22f, 1.9f, 1.9f), (K.Tires, .6f, -4.6f, 3.6f, .30f, .38f), (K.Low, -2.2f, 6.5f, 1.7f, .5f, .43f), (K.Low, 13.35f, -1.2f, .44f, 1.7f, .43f), (K.Tree, -7.6f, 6.1f, .44f, .44f, 2.6f), (K.Tree, 13.2f, -6.6f, .44f, .44f, 2.6f), (K.Box, 13.3f, 9f, .56f, .56f, .85f), (K.Box, 6.125f, -.875f, .70f, .10f, 1.7f), (K.Box, 6.125f, 2.275f, .70f, .10f, 1.7f), (K.Round, -1.225f, 4.725f, .10f, .10f, 2.6f), (K.Round, -.525f, 4.725f, .06f, .06f, 2.6f), (K.Round, .175f, 4.725f, .06f, .06f, 2.6f), (K.Round, .875f, 4.725f, .06f, .06f, 2.6f), (K.Round, 1.575f, 4.725f, .06f, .06f, 2.6f), (K.Round, 2.275f, 4.725f, .10f, .10f, 2.6f) } },
        Sang(),      // 넓은 상가. EolSang.cs
        new EolMap { name = "주차장", hx = 9, hz = 7.5f, meet = new Vector2(-.6f, -4.5f), floor = new Color(.40f, .41f, .43f), wall = new Color(.55f, .54f, .50f), obs = new[] { (K.Car, -6.3f, 4.6f, 1.6f, 3.8f, 1.35f), (K.Car, -3.6f, 4.6f, 1.6f, 3.8f, 1.35f), (K.Car, -.9f, 4.6f, 1.6f, 3.8f, 1.35f), (K.Car, 4.5f, 4.6f, 1.6f, 3.8f, 1.35f), (K.Car, 7.2f, 4.6f, 1.6f, 3.8f, 1.35f), (K.Car, -7.0f, -4.6f, 1.6f, 3.8f, 1.35f), (K.Car, -4.3f, -4.6f, 1.6f, 3.8f, 1.35f), (K.Car, 2.9f, -4.6f, 1.6f, 3.8f, 1.35f), (K.Car, 5.6f, -4.6f, 1.6f, 3.8f, 1.35f), (K.Van, 4.4f, 0, 3.8f, 1.6f, 1.7f), (K.Low, -2.8f, .2f, 3.2f, .34f, .36f) } },
        new EolMap { name = "교실", hx = 5.4f, hz = 4.6f, ease = .97f, meet = new Vector2(-.2f, 3.0f), around = 1.2f, floor = new Color(.58f, .46f, .33f), wall = new Color(.62f, .66f, .58f), obs = new[] { (K.Desk, -3f, -3.1f, 1.2f, .75f, .66f), (K.Desk, 0f, -3.1f, 1.2f, .75f, .66f), (K.Desk, 3f, -3.1f, 1.2f, .75f, .66f), (K.Desk, -3f, -1.2f, 1.2f, .75f, .66f), (K.Desk, 0f, -1.2f, 1.2f, .75f, .66f), (K.Desk, 3f, -1.2f, 1.2f, .75f, .66f), (K.Desk, -3f, 0.7f, 1.2f, .75f, .66f), (K.Desk, 0f, 0.7f, 1.2f, .75f, .66f), (K.Desk, 3f, 0.7f, 1.2f, .75f, .66f), (K.Table, 3.4f, 3.1f, 1.1f, .6f, .9f) } },
#if IYAGI
        Geo(),       // 문방구랑 상가를 이은 거리. EolGeori.cs
#endif
#if OJ
        new EolMap { name = "운동장", hx = 7.6f, hz = 10.2f, around = 1.6f, floor = new Color(.70f, .60f, .47f), wall = new Color(.50f, .48f, .44f), obs = new (K, float, float, float, float, float)[0] },      // 오징어. 맨 흙바닥
#endif
    };

    // ── 세우기 ──
    public class Thing { public Bounds b; public Renderer[] r; public Material[] was, see; public float fade, low = .22f, now = .22f; public bool thin; public int roof = -1; }
    public readonly List<Thing> things = new List<Thing>(); public GameObject root; Material box, see; static readonly Color[] Paint = { new Color(.74f, .76f, .78f), new Color(.86f, .85f, .80f), new Color(.30f, .38f, .52f), new Color(.56f, .24f, .22f), new Color(.24f, .26f, .28f), new Color(.38f, .48f, .42f) };
    public void Raise(Material box, Material see)
    {
        this.box = box; this.see = see; things.Clear(); root = new GameObject(name); EolLight.Set(jang == "" && (pre != null || name == "운동장")); if (pre != null) { Real_(); return; } var line = Color.Lerp(floor, Color.black, .13f);
        Cube(new Vector3(0, -.54f, 0), new Vector3(120, 1, 120), Color.Lerp(floor, new Color(.30f, .33f, .36f), .62f)); Cube(new Vector3(0, -.5f, 0), new Vector3(hx * 2 + .4f, 1, hz * 2 + .4f), floor, true); if (name != "운동장") for (float x = -Mathf.Floor(hx / 2) * 2; x <= hx; x += 2) Cube(new Vector3(x, .002f, 0), new Vector3(.03f, .004f, hz * 2), line); if (name != "운동장") for (float z = -Mathf.Floor(hz / 2) * 2; z <= hz; z += 2) Cube(new Vector3(0, .002f, z), new Vector3(hx * 2, .004f, .03f), line);
        foreach (var (x, z, w, d) in new[] { (0f, hz + .1f, hx * 2 + .4f, .2f), (0f, -hz - .1f, hx * 2 + .4f, .2f), (hx + .1f, 0f, .2f, hz * 2 + .4f), (-hx - .1f, 0f, .2f, hz * 2 + .4f) }) { Cube(new Vector3(x, .3f, z), new Vector3(w, .6f, d), wall, true); var g = new GameObject("막힘") { layer = 2 }; g.transform.SetParent(root.transform); g.transform.position = new Vector3(x, 2, z); g.AddComponent<BoxCollider>().size = new Vector3(w, 4, d); }
        words.Clear(); if (plats.Length > 0) Yard(); int n = 0; foreach (var o in obs) One(o.k, new Vector3(o.x, Lift(new Vector2(o.x, o.z)), o.z), o.w, o.d, o.h, n++);
        if (name == "주차장") foreach (float s in new[] { 1f, -1f }) for (int i = 0; i < 7; i++) Cube(new Vector3((s > 0 ? -7.65f : -8.35f) + i * 2.7f, .004f, 4.6f * s), new Vector3(.08f, .004f, 4.2f), new Color(.80f, .80f, .76f));
        if (name == "교실") { var g = Cube(new Vector3(-.2f, 1.35f, hz + .16f), new Vector3(4.4f, 1.2f, .08f), new Color(.16f, .30f, .24f)); var q = g.GetComponent<Renderer>(); things.Add(new Thing { b = q.bounds, r = new[] { q }, was = new[] { q.sharedMaterial } }); Cube(new Vector3(-.2f, .72f, hz + .06f), new Vector3(4.4f, .05f, .12f), new Color(.70f, .60f, .42f)); }
    }
    // 진짜 모양을 입힌 곳. 모양은 통째로 불러오고 막히는 자리만 obs로 세움

    void Real_()
    {
        var g = jang != "" ? GameObject.Find("학원 상가") : null; if (!g) { g = Object.Instantiate(Resources.Load<GameObject>(pre), root.transform); g.name = "모양"; } Gigu.Clear(); if (name == "놀이터") Gigu.Nori(g.transform);
        words.Clear(); if (plats.Length > 0) Steps(); Thing Of(List<Renderer> q) { var b = q[0].bounds; foreach (var r in q) b.Encapsulate(r.bounds); var t = new Thing { b = b, r = q.ToArray(), was = q.ConvertAll(r => r.sharedMaterial).ToArray(), low = .16f }; things.Add(t); return t; }
        // 벽은 토막마다(붙은 종이도 같이), 물건은 하나마다, 지붕은 건물마다 따로 비쳐 보임
        if (g.transform.Find("벽") is Transform wl) { var sets = new Dictionary<string, List<Renderer>>(); foreach (var r in wl.GetComponentsInChildren<Renderer>()) { string n = r.name; n = n.StartsWith("p_f_") ? n.Substring(2) : n.StartsWith("p_") ? "w" + n.Substring(1) : n; if (!sets.TryGetValue(n, out var q)) sets[n] = q = new List<Renderer>(); q.Add(r); } foreach (var (n, q) in sets) { var t = Of(q); var b = t.b; b.SetMinMax(b.min, new Vector3(b.max.x, Mathf.Min(b.max.y, 2.7f), b.max.z)); t.b = b; } }
        if (g.transform.Find("물건") is Transform mg) foreach (Transform c in mg) { var q = new List<Renderer>(c.GetComponentsInChildren<Renderer>()); if (q.Count > 0) { var t = Of(q); if (t.b.size.y < .5f) things.Remove(t); } }
        for (int i = 0; i < 2; i++) if (g.transform.Find("지붕" + i) is Transform rf) { var t = Of(new List<Renderer>(rf.GetComponentsInChildren<Renderer>())); t.roof = i; t.low = .10f; t.b = i == 0 ? new Bounds(new Vector3(-3, 5.7f, 5.85f), new Vector3(14.3f, 7f, 8.7f)) : new Bounds(new Vector3(-11.25f, 3.1f, -8), new Vector3(5.8f, 1f, 5.6f)); var tb = t.b; tb.center += new Vector3(mil.x, 0, mil.y); t.b = tb; }
        foreach (Transform t in g.transform.Find("기구")) if (t.name is "미끄럼틀" or "나무")
        {
            var rs = t.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var q in rs) b.Encapsulate(q.bounds); if (t.name == "나무") b = new Bounds(new Vector3(b.center.x, (b.max.y + 2.2f) / 2, b.center.z), new Vector3(b.size.x * .8f, b.max.y - 2.2f, b.size.z * .8f));
            things.Add(new Thing { b = b, r = rs, was = System.Array.ConvertAll(rs, x => x.sharedMaterial), low = t.name == "나무" ? .04f : .26f });
        }
        foreach (var (x, z, w, d) in new[] { (0f, hz + .1f, hx * 2 + .4f, .2f), (0f, -hz - .1f, hx * 2 + .4f, .2f), (hx + .1f, 0f, .2f, hz * 2 + .4f), (-hx - .1f, 0f, .2f, hz * 2 + .4f) }) Wall(new Vector3(x + mid.x, 2, z + mid.y), new Vector3(w, 4, d));
        foreach (var o in obs) if (o.h > 0) { if (o.k == K.Round) { var c = new GameObject("막힘") { layer = 2 }; c.transform.SetParent(root.transform); c.transform.position = new Vector3(o.x, .5f, o.z); var q = c.AddComponent<CapsuleCollider>(); q.radius = o.w / 2; q.height = 5; } else if (o.k == K.Jungle && Gigu.wis.Count > 0) { foreach (var (w, h) in new[] { (3.40f, .90f), (2.44f, 1.80f), (1.48f, 2.25f), (.52f, 2.70f) }) Wall(new Vector3(o.x, h / 2, o.z), new Vector3(w, h, w)); } else Wall(new Vector3(o.x, o.h / 2, o.z), new Vector3(o.w, o.h, o.d), Ireum(o.k, o.h)); } Ttwigi.dam = dam;
    }
    public bool dam; public static bool Yalba(float w, float d, float h) => h <= 1 && Mathf.Min(w, d) <= .62f; public static string Ireum(K k, float h) => k is K.Car or K.Van ? "차" : k is K.Shelf or K.Table or K.Cart || k == K.Box && h > 1.15f ? "물건" : "막힘";      // dam이면 담 넘고 올라가기가 됨. 이름은 TamDam이 봄
    void Wall(Vector3 at, Vector3 size, string n = "막힘") { var g = new GameObject(n) { layer = 2 }; g.transform.SetParent(root.transform); g.transform.position = at; g.AddComponent<BoxCollider>().size = size; }
    // 뺑뺑이는 옆을 스치면 돌고, 그네는 지나가면 흔들림. 놀이에는 아무 영향 없음
    public void Live(Vector3 p, Vector3 v, float dt)
    {
        foreach (var b in Gigu.baengs) { if (b.by || b.on.Count > 0 || b.namMil) continue; var d = p - b.at; d.y = 0; if (d.magnitude < 1.62f && d.magnitude > .1f) { float way = Vector3.Dot(Vector3.Cross(Vector3.up, d.normalized), v); b.w = Mathf.MoveTowards(b.w, way * .84f, Mathf.Abs(way) * 1.05f * dt); } }
        foreach (var g in Gigu.geunes) { if (g.who || g.nam >= 0 || g.Seat.y - p.y > 1.12f) continue; var d = p - g.at; d.y = 0; if (Mathf.Abs(d.x) < .42f && Mathf.Abs(d.z - 1.8f * Mathf.Sin(g.th)) < .36f) g.om += Mathf.Clamp(v.z * .9f - g.om, -26 * dt, 26 * dt); }
    }
    public void Move(float dt) => Gigu.Tick(dt);
    GameObject Cube(Vector3 at, Vector3 size, Color c, bool solid = false, PrimitiveType p = PrimitiveType.Cube, Transform up = null)
    {
        var g = GameObject.CreatePrimitive(p); if (!solid) { var q = g.GetComponent<Collider>(); q.enabled = false; Object.Destroy(q); } g.transform.SetParent(up ? up : root.transform, false); g.transform.localPosition = at; g.transform.localScale = size; var m = new Material(box); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", .05f); g.GetComponent<Renderer>().sharedMaterial = m; return g;
    }
    void One(K k, Vector3 at, float w, float d, float h, int n)
    {
        if (k == K.Sand) { Cube(at + Vector3.up * .006f, new Vector3(w, .012f, d), new Color(.80f, .70f, .50f)); return; }
        var g = new GameObject(k.ToString()) { layer = 2 }; g.transform.SetParent(root.transform); g.transform.position = at; var c = g.AddComponent<BoxCollider>(); c.center = Vector3.up * h / 2; c.size = new Vector3(w, h, d); var t = g.transform;      // 카메라가 걸려 얼굴에 달라붙지 않게 2번 켜
        GameObject B(float x, float y, float z, float a, float b, float e, Color q) => Cube(new Vector3(x, y, z), new Vector3(a, b, e), q, false, PrimitiveType.Cube, t); GameObject R(float x, float y, float z, float r, float len, Color q, Vector3 turn) { var o = Cube(new Vector3(x, y, z), new Vector3(r * 2, len / 2, r * 2), q, false, PrimitiveType.Cylinder, t); o.transform.localRotation = Quaternion.Euler(turn); return o; }
        var wood = new Color(.80f, .72f, .52f); var red = new Color(.78f, .30f, .24f); var blue = new Color(.28f, .46f, .70f); var yel = new Color(.88f, .72f, .26f); var dark = new Color(.17f, .17f, .18f);
        switch (k)
        {
            case K.Box: B(0, h / 2, 0, w, h, d, new Color(.66f, .68f, .71f)); break;
            case K.Wall: B(0, h / 2, 0, w, h, d, new Color(.80f, .75f, .67f)); B(0, .45f, 0, w + .01f, .9f, d + .01f, new Color(.52f, .60f, .56f)); break;
            case K.Shelf: B(0, h / 2, 0, w * .9f, h, d * .9f, new Color(.48f, .36f, .26f)); for (int i = 0; i < 4; i++) { B(0, .06f + i * h / 4, 0, w, .05f, d, wood); int m = Mathf.Max(2, (int)(Mathf.Max(w, d) / .22f)); for (int j = 0; j < m; j++) { float s = ((j + .5f) / m - .5f) * .92f; bool side = d > w; B(side ? 0 : s * w, .06f + i * h / 4 + .15f, side ? s * d : 0, side ? w * .98f : w / m * .8f, .24f, side ? d / m * .8f : d * .98f, Color.Lerp(new[] { red, blue, yel, new Color(.35f, .58f, .40f) }[(i * 3 + j * 5 + n) % 4], Color.white, .25f)); } } break;
            case K.Cart: B(0, h / 2, 0, w, h, d, new Color(.72f, .74f, .76f)); B(0, h + .03f, 0, w + .1f, .06f, d + .1f, wood); foreach (float x in new[] { -1f, 1f }) foreach (float z in new[] { -1f, 1f }) R(x * w * .49f, 1.05f, z * d * .55f, .025f, 2.1f, dark, Vector3.zero); for (int i = 0; i < 6; i++) B(((i + .5f) / 6 - .5f) * (w + .3f), 2.12f, 0, (w + .3f) / 6, .05f, d + .5f, i % 2 == 0 ? new Color(.84f, .34f, .26f) : new Color(.93f, .91f, .86f)); break;
            case K.Booth: { var q = new Color(.30f, .50f, .66f); B(0, h - .08f, 0, w, .16f, d, q); B(0, .05f, 0, w, .10f, d, q); foreach (float x in new[] { -1f, 1f }) foreach (float z in new[] { -1f, 1f }) B(x * (w / 2 - .03f), h / 2, z * (d / 2 - .03f), .06f, h, .06f, q); B(0, 1.15f, d * .34f, .32f, .5f, .16f, new Color(.80f, .82f, .80f)); B(0, .6f, d * .47f, w * .9f, 1.0f, .02f, q); break; }
            case K.Tank: R(0, h / 2, 0, w / 2, h, new Color(.90f, .76f, .22f), Vector3.zero); R(0, h + .04f, 0, w * .2f, .10f, dark, Vector3.zero); break;
            case K.Low: B(0, h / 2, 0, w, h, d, wood); break;
            case K.Car: { var q = Paint[n % Paint.Length]; float s = n % 2 == 0 ? 1 : -1; B(0, .50f, 0, w, .54f, d, q); B(0, 1.05f, -.15f * s, w * .86f, .58f, d * .52f, Color.Lerp(q, dark, .72f)); B(0, 1.33f, -.15f * s, w * .82f, .05f, d * .46f, q); foreach (float x in new[] { -1f, 1f }) foreach (float z in new[] { -1f, 1f }) R(x * (w / 2 - .10f), .29f, z * d * .31f, .29f, .22f, dark, new Vector3(0, 0, 90)); break; }
            case K.Van: { var q = new Color(.86f, .86f, .84f); B(0, .95f, 0, w, 1.35f, d, q); B(w * .06f, 1.22f, 0, w * .82f, .44f, d + .02f, dark); foreach (float x in new[] { -1f, 1f }) foreach (float z in new[] { -1f, 1f }) R(x * w * .32f, .29f, z * (d / 2 - .10f), .29f, .22f, dark, new Vector3(90, 0, 0)); break; }
            case K.Slide: { float l = d / 2; B(0, h - .04f, l - .45f, w, .08f, .9f, red); foreach (float x in new[] { -1f, 1f }) { foreach (float z in new[] { l - .06f, l - .84f }) R(x * (w / 2 - .05f), h * .68f, z, .045f, h * 1.36f, blue, Vector3.zero); } float run = d - .9f; var s = B(0, h / 2, -.45f, w * .7f, .05f, Mathf.Sqrt(run * run + h * h), new Color(.76f, .78f, .80f)); s.transform.localRotation = Quaternion.Euler(-Mathf.Atan2(h, run) * Mathf.Rad2Deg, 0, 0); foreach (float x in new[] { -1f, 1f }) { var e = B(x * w * .38f, h / 2 + .08f, -.45f, .05f, .16f, Mathf.Sqrt(run * run + h * h), red); e.transform.localRotation = s.transform.localRotation; } for (int i = 1; i < 5; i++) B(0, h * i / 5, l + .02f, w * .8f, .05f, .06f, yel); break; }
            case K.Jungle: { int m = 3; for (int i = 0; i <= m; i++) for (int j = 0; j <= m; j++) { float x = (i / (float)m - .5f) * w, z = (j / (float)m - .5f) * d, y = h * (j + 1) / (m + 1f); R(x, h / 2, z, .025f, h, blue, Vector3.zero); R(0, y, x * d / w, .022f, w, yel, new Vector3(0, 0, 90)); R(x, y, 0, .022f, d, red, new Vector3(90, 0, 0)); } break; }
            case K.Tree: R(0, h / 2, 0, w * .36f, h, new Color(.44f, .34f, .26f), Vector3.zero); foreach (var (x, y, z, r) in new[] { (0f, h, 0f, 2.0f), (.6f, h + .5f, .2f, 1.5f), (-.5f, h + .6f, -.3f, 1.5f) }) Cube(new Vector3(x, y, z), Vector3.one * r, new Color(.40f, .55f, .32f), false, PrimitiveType.Sphere, t); break;
            case K.Tires: for (int i = 0; i < 6; i++) R((i + .5f) / 6 * w - w / 2, .06f, 0, .32f, .20f, i % 2 == 0 ? dark : new[] { red, yel, blue }[i / 2], new Vector3(90, 0, 0)); break;
            case K.Seesaw: { var p = B(0, h * .72f, 0, w * .8f, .07f, d, yel); p.transform.localRotation = Quaternion.Euler(7, 0, 0); B(0, h * .36f, 0, w, h * .72f, .3f, blue); foreach (float z in new[] { -1f, 1f }) R(0, h * .72f + .14f - z * .13f, z * d * .38f, .02f, w * .9f, dark, new Vector3(0, 0, 90)); break; }
            case K.Desk: { t.localRotation = Quaternion.Euler(0, 180, 0); var metal = new Color(.36f, .44f, .40f); B(0, h - .03f, -.14f, w, .05f, .46f, wood); B(0, h - .11f, -.14f, w * .94f, .10f, .40f, metal); foreach (float x in new[] { -.94f, -.04f, .04f, .94f }) B(x * w / 2, h / 2 - .06f, -.14f, .04f, h - .12f, .40f, metal); foreach (float x in new[] { -.25f, .25f }) { B(x * w, .36f, .20f, w * .33f, .04f, .32f, wood); B(x * w, .58f, .35f, w * .33f, .20f, .03f, wood); foreach (float a in new[] { -1f, 1f }) B(x * w + a * w * .14f, .29f, .35f, .03f, .58f, .03f, metal); foreach (float a in new[] { -1f, 1f }) B(x * w + a * w * .14f, .17f, .07f, .03f, .34f, .03f, metal); } break; }
            case K.Table: B(0, h / 2, 0, w, h, d, new Color(.62f, .46f, .30f)); B(0, h + .02f, 0, w + .1f, .05f, d + .1f, wood); break;
        }
        var th = new Thing { b = new Bounds(at + Vector3.up * h / 2, new Vector3(w, h, d)), r = g.GetComponentsInChildren<Renderer>(), thin = k == K.Jungle }; if (k == K.Tree) th.b = new Bounds(at + Vector3.up * 2.9f, new Vector3(3.2f, 2.6f, 2.8f)); if (k == K.Tree) th.low = .07f; if (h > .5f) { th.was = System.Array.ConvertAll(th.r, x => x.sharedMaterial); things.Add(th); }
    }
    // 나를 가리는 것은 비쳐 보이게
    public static float faint = 1;      // 숨바꼭질은 물건 뒤에 붙어 있을 때가 많아서 더 옅게
    public void Veil(Vector3 eye, Vector3 me, float dt)
    {
        int at = Under(me);
        foreach (var t in things)
        {
            bool hide = false; if (!t.thin) foreach (float y in new[] { .25f, .8f, 1.25f }) { var to = me + Vector3.up * y - eye; if (t.b.IntersectRay(new Ray(eye, to.normalized), out float d) && d < to.magnitude - .15f) hide = true; } if (!hide && !t.thin && t.roof < 0 && pre != null) { var n = t.b; n.Expand(1.1f); hide = n.Contains(eye); } t.now = t.low * faint; if (t.roof >= 0 && t.roof == at) { hide = eye.y > (at == 0 ? 2.50f : 2.45f); t.now = 0; } float was = t.fade; t.fade = Mathf.MoveTowards(t.fade, hide ? 1 : 0, dt * 7); if (t.roof >= 0) foreach (var r in t.r) r.enabled = t.fade < 1 || t.now > 0; if (t.fade == was) continue;
            if (t.see == null) t.see = System.Array.ConvertAll(t.was, m => { var s = new Material(see); var q = m.GetColor("_BaseColor"); if (pre != null) q *= new Color(.62f, .62f, .58f, 1); s.SetColor("_BaseColor", q); if (m.HasProperty("_BaseMap")) s.SetTexture("_BaseMap", m.GetTexture("_BaseMap")); return s; });
            for (int i = 0; i < t.r.Length; i++) { t.r[i].sharedMaterial = t.fade > 0 ? t.see[i] : t.was[i]; if (t.fade > 0) { var c = t.see[i].GetColor("_BaseColor"); c.a = Mathf.Lerp(1, t.now, t.fade); t.see[i].SetColor("_BaseColor", c); } }
        }
        foreach (var (w, on) in words) { var c = w.color; c.a = Mathf.Lerp(1, .15f, on.fade); w.color = c; }
    }
    public void Drop() { if (root && Gigu.Any) Gigu.Clear(); if (root) { root.SetActive(false); Object.Destroy(root); } things.Clear(); }
    public float Mud(Vector2 p) { foreach (var o in obs) if (o.k == K.Sand && (pre == null || Mathf.Pow(Mathf.Abs(p.x - o.x) / o.w * 2, 3.2f) + Mathf.Pow(Mathf.Abs(p.y - o.z) / o.d * 2, 3.2f) < 1) && Mathf.Abs(p.x - o.x) < o.w / 2 && Mathf.Abs(p.y - o.z) < o.d / 2) return .72f; return 1; }
}
#endif
