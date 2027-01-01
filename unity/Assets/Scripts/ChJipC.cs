using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 병아리 집. 문방구에서 사 온 병아리를 현관 옆 라면 상자에서 키움. 엎드려서 들여다보고, 마우스가 곧 오른손
// 전구를 올리고 내려서 따뜻하게(추우면 밑에서 떨고, 더우면 구석에 가서 입을 벌림), 좁쌀, 물, 신문지. 다 맞으면 잠듦
// 잠든 걸 보고 나갔다 오면 하루가 지나 있고, 며칠 지나면 몸이 바뀜. 이야기에 날짜가 붙으면 Pass를 그걸로 바꿀 것
public class Dungji : Ch
{
    // ── 껐다 켜도 남는 것 ──
    static bool loaded, home, cared, met; static int day; static float water, belly = .3f, bulb = .235f; static double since; static readonly List<Vector3> dung = new List<Vector3>();
    static double Now => (DateTime.UtcNow - new DateTime(2020, 1, 1)).TotalSeconds; const float Pass = 150;
    static void Load() { if (loaded) return; loaded = true; if (Purse.memo) return; home = PlayerPrefs.GetInt("병집", 0) == 1; day = PlayerPrefs.GetInt("병집날", 0); cared = PlayerPrefs.GetInt("병집잠", 0) == 1; met = PlayerPrefs.GetInt("병집엄마", 0) == 1; water = PlayerPrefs.GetFloat("병집물", 0); belly = PlayerPrefs.GetFloat("병집밥", .3f); bulb = PlayerPrefs.GetFloat("병집전구", .235f); double.TryParse(PlayerPrefs.GetString("병집때", "0"), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out since); int n = PlayerPrefs.GetInt("병집똥", 0); for (int i = 0; i < Mathf.Min(n, 9); i++) dung.Add(Drop_()); }
    static void Save() { if (Purse.memo) return; PlayerPrefs.SetInt("병집", home ? 1 : 0); PlayerPrefs.SetInt("병집날", day); PlayerPrefs.SetInt("병집잠", cared ? 1 : 0); PlayerPrefs.SetInt("병집엄마", met ? 1 : 0); PlayerPrefs.SetFloat("병집물", water); PlayerPrefs.SetFloat("병집밥", belly); PlayerPrefs.SetFloat("병집전구", bulb); PlayerPrefs.SetString("병집때", since.ToString("0", System.Globalization.CultureInfo.InvariantCulture)); PlayerPrefs.SetInt("병집똥", dung.Count); PlayerPrefs.Save(); }
    static Vector3 Drop_() => new Vector3(UnityEngine.Random.Range(-.19f, .19f), UnityEngine.Random.Range(-.12f, .13f), UnityEngine.Random.value * 360);
    public static bool Home { get { Load(); return home; } } public static int Age { get { Load(); return day < 2 ? 0 : day < 4 ? 1 : day < 6 ? 2 : 3; } } public static void Out(bool on) { Load(); if (home != on) return; home = !on; Save(); }
    // 놀이 모음에서 켤 때. 벌써 집에 와 있고 며칠째인지만 정함
    public static void Nol(int d) { Load(); home = true; day = d; cared = met = false; belly = .3f; water = 0; dung.Clear(); for (int i = 0; i < 3; i++) dung.Add(Drop_()); }
    // 이야기에서 쓰는 것. 산 지 며칠 됐는지는 이야기가 정함
    static bool story; public static void Story(int d, int hue, bool in_) { loaded = story = true; day = Mathf.Max(0, d) * 2 / 5; home = in_; cared = false; met = true; water = d <= 0 ? 0 : .5f; belly = d <= 0 ? .30f : .75f; bulb = d <= 0 ? .235f : Mid[Mathf.Min(2, Age)]; since = Now; dung.Clear(); for (int i = 0; i < Mathf.Min(3, d); i++) dung.Add(Drop_()); Purse.chick = hue; } float nap;
    public static bool walk;      // 시험: 돌보다 말고 꺼냄
    public static void Test(int d, int hue, bool out_) { loaded = true; day = d; home = !out_; cared = false; met = !out_; water = .1f; belly = .25f; bulb = d > 5 ? .32f : .26f; since = Now; dung.Clear(); if (!out_) for (int i = 0; i < 4; i++) dung.Add(Drop_()); Purse.chick = hue; }

    // ── 상자 ── 앞(+z)이 낮고 뒤가 높음. 안쪽은 x 스물넷, z 열여덟 센티씩. 북쪽이 +x라 엎드린 애한테 오른쪽은 -x
    Vector3 At(float x, float y, float z) => transform.TransformPoint(new Vector3(x, y, z)); Vector3 L(Vector3 p) => transform.InverseTransformPoint(p); const float BX = .10f, Fl = .0095f, Rim = .060f, Tip = .952f; static readonly Vector3 Dish = new Vector3(-.180f, Fl, .100f), Bag = new Vector3(-.300f, 0, .385f), Pack = new Vector3(-.290f, 0, .230f), Bin = new Vector3(-.27f, 0, .53f), Pile = new Vector3(-.42f, 0, .03f);
    Chick q; AudioSource ear, pour, slide; Transform sock, glass, feed, pack, bin, wat, mom, pinchT; LineRenderer cord, stream; Light glow; Material glassM; readonly List<(Transform t, Vector3 p)> spots = new List<(Transform, Vector3)>(); readonly List<(Transform t, Vector2 p)> seed = new List<(Transform, Vector2)>(), wet = new List<(Transform, Vector2)>(); bool grew;
    Vector2 swing, swingV; float clock, thirst = .8f, think, poo = 14, scare; bool covered;

    void Start()
    {
        Load(); near = .7f; if (home && Purse.chick >= 0 && Now - since > Pass) { int was = Age; if (cared) { day++; belly = .25f; } else belly = 0; grew = Age != was; water *= cared ? .3f : 0; for (int i = cared ? 4 : 6; i > 0 && dung.Count < 9; i--) dung.Add(Drop_()); cared = false; since = Now; Save(); }
        // 원래 있던 빈 상자는 치움
        var old = GameObject.Find("jipC"); var mf = old ? old.GetComponentInChildren<MeshFilter>() : null; if (mf) { var o = Stuff.Carve(mf, c => { float x = -c.x - 1.93f, y = -c.z - 3.14f; return Mathf.Abs(x) < .235f && Mathf.Abs(y) < .275f && c.y < .27f && (y < .17f || c.y > .065f); }); if (o != null) Destroy(o[0].gameObject); }
        Chu("rbox", transform); Wall(At(0, .11f, 0), new Vector3(.48f, .22f, .36f), transform.eulerAngles.y); Transform In(string n, Vector3 p, float yaw = 0, float k = 1) { var x = Chu(n, transform, k); x.localPosition = p; x.localRotation = Quaternion.Euler(0, yaw, 0); return x; }
        In("dish", Dish); feed = In("feed", Bag, -78); bin = In("pbag", Bin, 30); pack = In("milko", Pack, 90, 1.12f); wat = Lump(new Color32(150, 192, 214, 255), new Vector3(.086f, .0006f, .086f), true, .96f, transform);
        // 접어 둔 신문지 더미
        for (int i = 0; i < 6; i++) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Destroy(g.GetComponent<Collider>()); g.SetParent(transform, false); g.localScale = new Vector3(.22f, .0045f, .165f); g.localPosition = Pile + new Vector3(R(-.006f, .006f), .003f + i * .005f, R(-.006f, .006f)); g.localRotation = Quaternion.Euler(0, R(-5, 5), 0); g.GetComponent<Renderer>().sharedMaterial = Print; }
        // 신발장 위에 자를 걸치고 책으로 눌러 둠. 자 끝에서 전구가 내려옴
        In("ruler", new Vector3(.155f, Tip - .004f, 0)); void Book(Vector3 p, Vector3 s, Color32 c, float yaw) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Destroy(g.GetComponent<Collider>()); g.SetParent(transform, false); g.localScale = s; g.localPosition = p; g.localRotation = Quaternion.Euler(0, yaw, 0); g.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(c, .35f); }
        foreach (var (y, h, c, a) in new[] { (Tip, .034f, new Color32(52, 104, 168, 255), 8f), (Tip + .036f, .026f, new Color32(196, 68, 52, 255), -5f) }) { Book(new Vector3(.475f, y + h * .5f, .01f), new Vector3(.19f, h, .255f), c, a); Book(new Vector3(.471f, y + h * .5f, .01f), new Vector3(.19f, h * .84f, .249f), new Color32(236, 228, 208, 255), a); }
        sock = In("sock", Vector3.zero); sock.localScale = Vector3.one * .82f; glass = Chu("glass", sock); glassM = new Material(Stuff.One.star); glassM.SetColor("_BaseColor", new Color(2.6f, 1.95f, 1.05f)); glass.GetComponent<Renderer>().sharedMaterial = glassM; glass.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; sock.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        glow = new GameObject("병아리 전구").AddComponent<Light>(); glow.transform.SetParent(sock, false); glow.transform.localPosition = new Vector3(0, .075f, 0); glow.type = LightType.Point; glow.color = new Color(1, .72f, .40f); glow.range = .85f; glow.shadows = LightShadows.Soft; glow.shadowNearPlane = .05f; glow.shadowBias = .02f; glow.shadowNormalBias = .2f;
        LineRenderer Line(string n, float w, Color32 c, float sm) { var g = new GameObject(n); g.transform.SetParent(transform, false); var l = g.AddComponent<LineRenderer>(); l.widthMultiplier = w; l.sharedMaterial = Stuff.One.Plain(c, sm); l.numCornerVertices = 3; l.numCapVertices = 2; l.useWorldSpace = true; return l; } cord = Line("전깃줄", .0055f, new Color32(226, 220, 204, 255), .4f); stream = Line("물줄기", .0055f, new Color32(176, 212, 228, 255), .95f); stream.enabled = false;
        Sheet(); foreach (var p in dung) Spot(p); mom = new GameObject("부엌 엄마").transform; mom.position = V(-.6f, 3.9f, 1.3f); ear = Loop(null); ear.loop = false; ear.volume = 1; ear.maxDistance = 7; float n1 = 0, n2 = 0; pour = Loop(Sfx.New("물 따르기", 1.4f, (t, r) => { float x = Rnd(r); n1 += (x - n1) * .30f; n2 += (n1 - n2) * .10f; return (n1 - n2) * .5f + Sin(620 + 240 * Mathf.Sin(t * 31) + 120 * Mathf.Sin(t * 53), t) * .10f * (.5f + .5f * Mathf.Sin(t * 44.9f)); })); float s1 = 0; slide = Loop(Sfx.New("신문지 끌기", 1.2f, (t, r) => { float x = Rnd(r); s1 += (x - s1) * .55f; return (x - s1) * (.35f + .65f * Mathf.Pow(Mathf.Abs(Mathf.Sin(t * 37) * Mathf.Sin(t * 11.3f)), 2)) * .55f; })); pour.Play(); slide.Play();
        if (home && Purse.chick >= 0) { Make(new Vector3(R(-.08f, .08f), Fl, R(-.06f, .06f))); if (Age == 3) StartCoroutine(Dawn()); } Word();
    }
    void Word() => word = Purse.chick < 0 ? "빈 상자" : home ? Age == 3 ? "닭 보기" : "병아리 보기" : Age == 3 ? "닭 넣기" : "병아리 넣기";
    static Material print; static Material Print { get { if (!print) { print = new Material(Stuff.One.plainMat); print.SetTexture("_BaseMap", Stuff.One.sinmun); print.SetFloat("_Smoothness", .08f); } return print; } }
    void Make(Vector3 p) { q = new Chick(transform, Purse.chick, ear, Age) { p = p, yaw = R(-60, 60) }; q.fence = g => { float k = .012f * q.Size; g.z = Mathf.Clamp(g.z, -.160f + k, .155f - k); g.x = Mathf.Clamp(g.x, -.215f + k + .05f * Mathf.InverseLerp(.03f, -.13f, g.z), .215f - k); var o = g - Dish; o.y = 0; float r = .048f + .014f * q.Size; if (o.magnitude < r) g = Dish + (o.sqrMagnitude < 1e-6f ? Vector3.right : o.normalized) * r; g.y = Fl; return g; }; q.onSip = () => { water = Mathf.Max(0, water - .035f); thirst -= .38f; Snd(Jjok, .28f, 1.6f / Mathf.Sqrt(q.Size)); }; q.Volume(.10f); }
    static AudioClip Jjok => Sfx.New("물 쪽", .05f, (t, r) => Mathf.Sin(6.2832f * (900 + 9000 * t) * t) * Mathf.Exp(-t * 70) * .5f); static AudioClip Ppuk => Sfx.New("뿍", .12f, (t, r) => (Mathf.Sin(6.2832f * (170 - 500 * t) * t) > .2f ? .5f : -.4f) * Mathf.Exp(-t * 24) * (.6f + .4f * Rnd(r))); static AudioClip Sarr => Sfx.New("좁쌀", .16f, (t, r) => r.NextDouble() < .03 ? Rnd(r) * Mathf.Exp(-t * 12) : Rnd(r) * .04f * Mathf.Exp(-t * 20));
    IEnumerator Dawn() { yield return W(2.6f); if (q == null || mine) yield break; q.Volume(.30f); q.Crow(); yield return W(2.4f); q.Volume(.10f); Chueok.boy.talk.Tell(mom, grew ? "저거 지금 닭 소리 아니니?" : new[] { "너 저 닭 좀 조용히 안 시킬래?", "아랫집에서 또 올라오겠다. 가서 좀 봐." }[UnityEngine.Random.Range(0, 2)], false, true); }

    // ── 신문지 ── 끌려 나가고(pull), 위에서 떨어지고(air), 뭉쳐짐(crush). 병아리가 밑에 깔리면 볼록해짐
    const int NX = 22, NZ = 18; const float SX = .44f, SZ = .33f; Mesh sheet; Transform sheetT; readonly Vector3[] sv = new Vector3[(NX + 1) * (NZ + 1) * 2], hash = new Vector3[(NX + 1) * (NZ + 1)]; float pull, air = -1, open_ = 1, crush; Vector3 off, ball; bool stirred = true;
    void Sheet()
    {
        int n = (NX + 1) * (NZ + 1); var uv = new Vector2[n * 2]; var tr = new List<int>(); for (int j = 0; j <= NZ; j++) for (int i = 0; i <= NX; i++) { int k = j * (NX + 1) + i; uv[k] = uv[k + n] = new Vector2(1 - i / (float)NX, 1 - j / (float)NZ); { float a0 = i / (float)NX * 7.4f, a1 = j / (float)NZ * 3.1416f; hash[k] = new Vector3(Mathf.Cos(a0) * Mathf.Sin(a1), Mathf.Cos(a1), Mathf.Sin(a0) * Mathf.Sin(a1)) * (.72f + .55f * Mathf.PerlinNoise(i * .7f + 5, j * .7f)); } if (i < NX && j < NZ) { int a = k, b = k + 1, c = k + NX + 1, e = c + 1; tr.AddRange(new[] { a, c, b, b, c, e, a + n, b + n, c + n, b + n, e + n, c + n }); } }
        sheet = new Mesh { name = "신문지" }; sheet.MarkDynamic(); Bend(); sheet.uv = uv; sheet.triangles = tr.ToArray(); sheet.RecalculateNormals(); sheet.RecalculateBounds(); sheetT = new GameObject("깔린 신문지").transform; sheetT.SetParent(transform, false); sheetT.gameObject.AddComponent<MeshFilter>().sharedMesh = sheet; sheetT.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Print;
    }
    static readonly Vector3 Way_ = new Vector3(0, .50f, .866f);
    Vector3 On(float x, float z)
    {
        float wr = .0010f * (Mathf.PerlinNoise(x * 26 + 3, z * 26 + 9) + .6f * Mathf.PerlinNoise(x * 60, z * 60)); if (air >= 0) { float w = Mathf.Min(air, .12f); return new Vector3(x * open_, .0075f + wr + air + w * (.20f * Mathf.Sin(x * 13 + clock * 11) + .30f * z / SZ * Mathf.Sin(clock * 8)), z * Mathf.Lerp(.6f, 1, open_)) + off; }
        float b = 0; if (covered) { float ex = x - q.p.x, ez = z - q.p.z, g = .026f * Mathf.Sqrt(q.Size); b = q.Tall * .92f * Mathf.Exp(-(ex * ex + ez * ez) / (2 * g * g)); } float edge = Mathf.Max(0, Mathf.Max(Mathf.Abs(x) - .20f, Mathf.Abs(z) - .15f)); if (pull <= 0) return new Vector3(x, .0070f + wr + b + edge * edge * 26, z);
        float u = z + pull; if (u < .150f) return new Vector3(x, .0070f + wr, u); u -= .150f; if (u < .054f) { float e = u / .054f; return new Vector3(x, .007f + .054f * e, .150f + .032f * e * e * (3 - 2 * e)); } return new Vector3(x, .061f, .182f) + Way_ * (u - .054f) + Vector3.up * .010f * Mathf.Sin(x * 17 + pull * 30) * Mathf.Min(1, (u - .054f) * 9);
    }
    void Bend()
    {
        int n = hash.Length; for (int j = 0; j <= NZ; j++) for (int i = 0; i <= NX; i++) { int k = j * (NX + 1) + i; var p = On((i / (float)NX - .5f) * SX, (j / (float)NZ - .5f) * SZ); if (crush > 0) { float e = Ease(Mathf.Clamp01(crush * 1.25f - .25f * Mathf.PerlinNoise(i * .21f, j * .21f))); p = Vector3.Lerp(p, ball + hash[k] * .034f, e) + hash[(k * 7 + 3) % n] * .030f * e * (1 - e); } sv[k] = p; sv[k + n] = p - Vector3.up * .0004f; } sheet.vertices = sv; if (sheet.vertexCount > 0 && sheet.triangles.Length > 0) { sheet.RecalculateNormals(); sheet.RecalculateBounds(); }
        foreach (var (t, p) in spots) Lay(t, p.x, p.y, .0012f); foreach (var (t, p) in seed) if (p.x < 9) Lay(t, p.x, p.y, .0014f); foreach (var (t, p) in wet) Lay(t, p.x, p.y, .0006f);
    }
    void Lay(Transform t, float x, float z, float up) { if (!t) return; var p = On(x, z); t.localPosition = p + Vector3.up * up; if (pull > 0) { var e = On(x, z + .012f) - p; if (e.sqrMagnitude > 1e-9f) t.localRotation = Quaternion.LookRotation(e, Vector3.up); } }
    // 똥은 까만 데에 하얀 게 얹힘
    void Spot(Vector3 p) { var g = new GameObject("똥").transform; g.SetParent(transform, false); float k = .8f + .25f * (q == null ? Age : q.age); var a = Lump(new Color32(74, 70, 44, 255), new Vector3(.013f, .0045f, .010f) * k, false, .35f, g); var b_ = Lump(new Color32(238, 236, 226, 255), new Vector3(.0075f, .0042f, .0065f) * k, false, .35f, g); b_.localPosition = new Vector3(.002f, .0017f, .001f) * k; g.localRotation = Quaternion.Euler(0, p.z, 0); spots.Add((g, p)); Lay(g, p.x, p.y, .0012f); }
    void Clear() { foreach (var (t, _) in spots) if (t) Destroy(t.gameObject); foreach (var (t, _) in seed) if (t) Destroy(t.gameObject); foreach (var (t, _) in wet) if (t) Destroy(t.gameObject); spots.Clear(); seed.Clear(); wet.Clear(); dung.Clear(); }

    // ── 따뜻한가 ── 1을 넘으면 춥고 -1보다 작으면 더움. 클수록 전구가 멀어야 하고, 날마다 조금씩 다름
    static readonly float[] Mid = { .138f, .185f, .245f }, Wide = { .022f, .027f, .036f }, Sky = { 0, -.012f, .010f, -.008f, .014f, -.014f }; float Warm => q == null || q.age > 2 ? 0 : (bulb - Mid[q.age] - Sky[day % 6]) / Wide[q.age]; Vector3 Lamp => new Vector3(swing.x - .11f, bulb + .0428f, swing.y - .01f);

    void Update()
    {
        float d = Mathf.Min(dt, .05f); clock += d; if (q != null && q.age > 2 && !holdBulb) bulb = Mathf.MoveTowards(bulb, .32f, d * .2f); if (!sock || !(mine || q != null || home)) { if (sock) Hang(d); return; } Hang(d); wat.gameObject.SetActive(water > .03f); wat.localPosition = Dish + new Vector3(0, .0048f + .0082f * water, 0);
        if (q != null) { if (!q.lifted) Brain(d); q.Tick(d); if (covered || stirred) { Bend(); stirred = covered; } }
        pour.volume = Mathf.MoveTowards(pour.volume, flow, d * 3); slide.volume = Mathf.MoveTowards(slide.volume, drag, d * 5);
    }
    float flow, drag;
    void Hang(float d)
    {
        if (!holdBulb) { swingV += (-swing * 26 - swingV * .9f) * d; swing += swingV * d; } var p = Lamp; sock.localPosition = p; sock.localRotation = Quaternion.FromToRotation(Vector3.up, new Vector3(-.11f, Tip + .01f, -.01f) - p); bool lit = q != null || holdBulb; glow.enabled = lit; { float gd = q == null ? 1 : (glow.transform.position - q.Crown).magnitude / .17f; glow.intensity = Mathf.MoveTowards(glow.intensity, .13f * Mathf.Min(1, gd * gd), d * .4f); } glassM.SetColor("_BaseColor", lit ? new Color(1.75f, 1.32f, .72f) : new Color(.55f, .53f, .48f));
        var top = sock.TransformPoint(0, .076f, 0); float slack = Mathf.Clamp01((bulb - .05f) / .5f); cord.positionCount = 9; var tip = At(-.112f, Tip + .008f, -.01f); cord.SetPosition(0, top); cord.SetPosition(1, Vector3.Lerp(top, tip, .5f)); cord.SetPosition(2, tip); cord.SetPosition(3, At(-.085f, Tip + .009f, -.012f)); cord.SetPosition(4, At(.20f, Tip + .010f - .02f * slack, -.05f - .10f * slack)); cord.SetPosition(5, At(.34f, Tip + .006f, -.150f)); cord.SetPosition(6, At(.355f, Tip - .03f, -.182f)); cord.SetPosition(7, At(.36f, .60f, -.186f)); cord.SetPosition(8, At(.36f, .30f, -.186f));
    }

    // ── 병아리 마음 ──
    Vector2? palm; float palmT; bool aboard; float peckHair = 9;
    void Brain(float d)
    {
        float f = Warm, K = q.Size; q.cold = Mathf.MoveTowards(q.cold, f > 1 ? Mathf.Clamp01(.45f + (f - 1) * .5f) : 0, d * .7f); q.hot = Mathf.MoveTowards(q.hot, f < -1 ? Mathf.Clamp01(.45f + (-1 - f) * .5f) : 0, d * .7f); q.calm = Mathf.MoveTowards(q.calm, 1, d * .16f); belly = Mathf.Max(0, belly - d * .0016f); thirst = Mathf.Min(1, thirst + d * .010f); scare -= d;
        if (covered) { q.root.gameObject.SetActive(false); q.wild = false; if (!q.Busy) { if (q.p.z > .145f - .022f * q.Size) { covered = false; stirred = true; q.root.gameObject.SetActive(true); q.Flap(); q.Peep(1.2f, 1.4f); q.yaw = 0; Say("야, 깔린 줄 알았잖아.", "너 거기 있었어?"); } else q.To(new Vector3(q.p.x * .9f, Fl, .150f), .11f); } return; }
        // 똥
        if (mine && (poo -= d) < 0 && !q.Busy && !q.Eating && !q.Sipping && q.sleepy < .3f) { poo = R(16, 30); if (dung.Count < 9) { var b = q.p - Quaternion.Euler(0, q.yaw, 0) * Vector3.forward * .034f * K; var p = new Vector3(Mathf.Clamp(b.x, -.20f, .20f), Mathf.Clamp(b.z, -.15f, .15f), R(0, 360)); dung.Add(p); Spot(p); Snd(Ppuk, .22f, 1.5f / Mathf.Sqrt(K)); q.Flap(.4f); if (dung.Count < 4) t.MeHan("아, 저거 내가 치워야 되는데."); } }
        bool calmHand = palm.HasValue && palmT > .7f && scare < 0; if (q.Eating || q.Sipping || q.Crowing || q.Busy && scare > 0) return; think -= d;
        // 손바닥에 올라옴. 큰 놈은 쪼기만 함
        if (calmHand) { var h = new Vector3(palm.Value.x, Fl, palm.Value.y); q.sit = false; q.sleepy = Mathf.MoveTowards(q.sleepy, 0, d * 2); var o = q.p - h; o.y = 0; var away = h - new Vector3(BX - .112f, 0, LieZ - .24f); away.y = 0; bool wrong = Vector3.Dot(o.normalized, away.normalized) < .2f; if (wrong) o = away.normalized * Mathf.Max(o.magnitude, .001f); if (q.age < 2) { q.wild = false; if (o.magnitude > .030f) q.To(h + o.normalized * .02f, .13f + .05f * K); else { aboard = true; q.lifted = true; q.Flap(.5f); q.Peep(1.05f); } } else if (wrong || o.magnitude > Reach + .01f + .008f * K) q.To(h + o.normalized * Reach, .24f); else if (think < 0) { think = 1.6f; q.yaw = Mathf.Atan2(-o.x, -o.z) * Mathf.Rad2Deg; q.Eat(); StartCoroutine(Ouch(.3f, "아야, 그거 내 손이야.", "야, 손가락 먹지 마.", "아야. 너 부리 왜 이렇게 세.")); } return; }
        // 좁쌀
        if (belly < 1 && seed.Count > 0) { int n = -1; float b = 9; for (int i = 0; i < seed.Count; i++) if (seed[i].p.x < 9) { float m = (new Vector2(q.p.x, q.p.z) - seed[i].p).sqrMagnitude; if (m < b) { b = m; n = i; } } if (n >= 0) { q.sit = false; q.wild = false; q.sleepy = 0; var g = new Vector3(seed[n].p.x, Fl, seed[n].p.y); var o = q.p - g; o.y = 0; if (o.magnitude > Reach + .016f || o.magnitude < Reach - .022f) { q.To(g + o.normalized * Reach, .17f + .07f * K); if ((q.fence(g + o.normalized * Reach) - q.p).magnitude < .010f * K) Peck(g, n); } else Peck(g, n); return; } }
        // 물
        if (thirst > .45f && water > .10f && f < 2.2f) { q.wild = false; q.sit = false; q.sleepy = 0; var o = q.p - Dish; o.y = 0; var g = q.fence(Dish + (o.normalized + new Vector3(.25f, 0, 0)).normalized * (Reach + .026f)); if (o.magnitude > Reach + .040f && (g - q.p).magnitude > .011f * K) q.To(g, .16f + .06f * K); else { q.yaw = Mathf.Atan2(-o.x, -o.z) * Mathf.Rad2Deg; q.Sip(); if (!sawSip && mine) { sawSip = true; StartCoroutine(Later(.9f, "현우 말대로 진짜 하늘 보고 마시네.")); } } return; }
        // 춥거나 더움
        if (f > 1) { q.wild = false; q.sleepy = 0; var c = new Vector3(Lamp.x, Fl, Lamp.z); if ((q.fence(c) - q.p).magnitude > .018f) { q.sit = false; q.To(c, .16f + .05f * K); } else q.sit = true; return; }
        if (f < -1) { q.wild = false; q.sit = false; q.sleepy = 0; var c = new Vector3(.18f, Fl, -.12f); if ((q.fence(c) - q.p).magnitude > .02f) q.To(c, .18f + .05f * K); return; }
        // 배부르고 따뜻하면 졺
        bool good = belly > .8f && thirst < .6f && dung.Count + wet.Count < 6 && q.calm > .5f && scare < 0; if (good) { q.wild = false; if (!q.sit) { var c = new Vector3(Lamp.x + .03f, Fl, Lamp.z + .03f); if ((q.fence(c) - q.p).magnitude > .03f) { q.To(c, .10f + .03f * K); return; } q.sit = true; } q.sleepy = Mathf.MoveTowards(q.sleepy, 1, d * .20f); if (q.sleepy > .95f && !cared) { cared = true; if (day == 0) since = Now; Save(); if (mine) Say("쉿, 누나 들어오면 깨는데.", "나도 여기서 같이 잘까."); } return; }
        q.sleepy = Mathf.MoveTowards(q.sleepy, 0, d); q.sit = false; q.wild = true;
        // 다 큰 놈은 엎드린 애 머리를 쪼아 봄
        if (q.age == 3 && lying && (peckHair -= d) < 0) { if (q.p.z < .10f) q.To(new Vector3(.02f, Fl, .145f), .22f); else { peckHair = R(12, 20); q.yaw = 0; q.Eat(); StartCoroutine(Ouch(.25f, "아야! 머리카락은 왜 뽑아.", "야, 그거 좁쌀 아니야!")); } }
    }
    bool sawSip, lying; float Reach => .036f * Mathf.Pow(q.Size, .92f);
    void Peck(Vector3 g, int n) { var o = g - q.p; if (o.sqrMagnitude > 1e-6f) q.yaw = Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg; q.Eat(); StartCoroutine(Gone(seed[n].p)); }
    IEnumerator Gone(Vector2 at) { yield return W(.32f); int c = 0; float r = .013f + .006f * q.Size; for (int i = seed.Count - 1; i >= 0 && c < 7; i--) if (seed[i].p.x < 9 && (seed[i].p - at).magnitude < r) { Destroy(seed[i].t.gameObject); seed.RemoveAt(i); c++; belly = Mathf.Min(1, belly + .021f); thirst = Mathf.Min(1, thirst + .006f); } if (belly >= 1 && mine) t.MeHan("야, 너 배가 옆으로 나왔어."); }
    IEnumerator Ouch(float s, params string[] w) { yield return W(s); if (!mine) yield break; me.Face(3); me.Kick(12, -60); Say(w); yield return W(.7f); me.Face(0); }
    IEnumerator Later(float s, params string[] w) { yield return W(s); if (mine) Say(w); }

    // ── 엎드려서 보기 ──
    static Acting.Pose Belly(float k) => new Acting.Pose().Hip(0, -.44f, 0, 80).Back(-14, 0, 0, -18, 0, 0).Head(-30).Hand(.13f, .12f, .46f, -.07f, .034f, .41f).Elbow(1.2f, 1.6f, .3f, .2f).Foot(.02f, .24f + .10f * k, -.40f, -.02f, .24f - .10f * k, -.40f).Tip(70, 70);
    static readonly Acting.Pose LieA = Belly(1), LieB = Belly(-1), Bow = new Acting.Pose().Hip(0, -.315f, .02f, 42).Back(20, 0, 0, 16, 0, 0).Head(-14).Hand(.14f, .20f, .36f, -.14f, .20f, .36f).Elbow(1.2f, 1.2f, .3f, .3f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78);
    float LieZ => .52f + .025f * Mathf.Max(0, (q == null ? 0 : q.age) - 1); float legs; bool legUp;
    void Swing(float d) { if ((legs -= d) < 0) { legs = R(.55f, 1.1f); legUp = !legUp; me.Go(legUp ? LieA : LieB, 1.5f, .8f); } }
    void Cam(float k = 0) { var p = At(-.55f, .47f + .02f * k, -.13f + .03f * k); var a = At(-.02f, .135f + .05f * k, .085f + .03f * k); t.cam.shot = new Pose(p, Quaternion.LookRotation(a - p)); t.cam.shotFov = 43 - 8 * k; t.cam.shooting = true; t.talk.low = true; }
    IEnumerator Slide_(float z, float s) { var a = T.position; var b_ = At(BX, 0, z); b_.y = a.y; yield return Over(s, u => T.position = Vector3.Lerp(a, b_, Ease(u))); }
    IEnumerator Lie() { me.Go(Kneel, 3.4f); yield return W(.32f); me.Go(Bow, 2.8f); Cam(); yield return Slide_(.66f, .35f); lying = true; me.Go(LieA, 2.2f, .9f); Snd("sabak", .3f, .7f); yield return Slide_(LieZ, .5f); legs = .8f; }
    IEnumerator Rise() { lying = false; float a = me.reachW, b2 = me.reachW2; me.Go(Bow, 2.6f); var p = T.position; var g = At(BX, 0, .70f); g.y = p.y; yield return Over(.45f, u => { T.position = Vector3.Lerp(p, g, Ease(u)); me.reachW = a * (1 - u); me.reachW2 = b2 * (1 - u); }); me.lookW = 0; me.Go(Kneel, 3); Unshot(); yield return W(.28f); me.Go(Acting.Stand, 2.6f); yield return W(.32f); me.Off(); yield return W(.3f); }

    protected override IEnumerator Do()
    {
        if (Purse.chick < 0) { me.Go(Acting.Squat); yield return W(.5f); Say("문방구에 병아리 있던데.", "여기 병아리 넣으면 딱 맞겠는데.", "엄마가 이 상자 버린다 그랬는데."); yield return Until(1.2f); me.Off(); yield return W(.3f); yield break; }
        if (!home) yield return PutIn(); else { q.Volume(.22f); yield return Lie(); if (grew) { grew = false; Say(Age == 1 ? "어, 너 날개 났네?" : Age == 2 ? "너 털이 왜 이렇게 삐죽거려." : "야, 너 언제 닭 됐어!"); } }
        yield return Look(); if (q != null) q.Volume(.10f); Save(); Word();
    }
    IEnumerator PutIn()
    {
        var old = Pet.Take(out var at); me.Go(Kneel, 3.4f); if ((at - T.position).magnitude > 1.6f || old == null) at = T.position + T.right * .35f; if (old == null) old = new Chick(null, Purse.chick, ear, Age) { p = at }; old.root.SetParent(null, true); old.lifted = true; old.wild = false; Vector3 Lap() => T.TransformPoint(0, .46f, .28f); void Carry(Vector3 p, float d) { old.p = p; old.yaw = Mathf.LerpAngle(old.yaw, T.eulerAngles.y + 160, d * 7); old.Tick(d); var h = p - Vector3.up * .012f; float w = .020f + .012f * old.Size; Grab(h + T.right * w, h - T.right * w, Mathf.MoveTowards(me.reachW, 1, d * 5)); me.See(p); }
        yield return Over(.55f, u => { var p = Vector3.Lerp(at, Lap(), Ease(u)); p.y += .10f * Mathf.Sin(u * Mathf.PI); Carry(p, dt); }); old.Peep(1.05f); yield return Over(.5f, u => Carry(Lap(), dt)); me.Go(Bow, 2.8f); Cam(); var z0 = T.position; var z1 = At(BX, 0, .60f); z1.y = z0.y; var a = Lap(); var g = At(.02f, Fl + .01f, .06f); yield return Over(.8f, u => { T.position = Vector3.Lerp(z0, z1, Ease(u)); var p = Vector3.Lerp(a, g, Ease(u)); p.y += .10f * Mathf.Sin(u * Mathf.PI); Carry(p, dt); }); float yaw = old.yaw - transform.eulerAngles.y; Destroy(old.root.gameObject); home = true; since = Now; Make(L(g)); q.p.y = Fl; q.yaw = yaw; q.Volume(.22f); q.Peep(1.1f); thirst = .8f; Save(); yield return Drop(.2f);
        if (!met) { met = true; StartCoroutine(Scold()); } lying = true; me.Go(LieA, 2.2f, .9f); yield return Slide_(LieZ, .5f); legs = .8f;
    }
    IEnumerator Scold() { yield return W(1.2f); t.talk.Tell(mom, "너 방에서 삐약삐약하는 거 뭐니?", false, true); yield return W(2.4f); Say("어…… 병아리. 오백 원밖에 안 해."); yield return W(2.6f); t.talk.Tell(mom, "됐고, 똥은 니가 다 치워.", false, true); }

    int hot_; bool holdBulb; Vector3 hand; float spoke;
    // 손이 지나갈 높이. 상자 벽 위로는 넘어가고 안에서는 낮게
    float High(float x, float z) { float lip = Mathf.Lerp(.05f, .22f, Mathf.InverseLerp(.18f, -.18f, z)), wall = Mathf.Min(Mathf.Abs(Mathf.Abs(x) - .24f), Mathf.Abs(z - .18f) + (Mathf.Abs(x) > .24f ? 1 : 0)), low = x < -.24f ? .13f : .085f; return Mathf.Lerp(Mathf.Max(low, (Mathf.Abs(x) - .24f) * (Mathf.Abs(x) - .24f) < .003f ? lip + .05f : .10f), low, Mathf.SmoothStep(0, 1, wall / .06f)); }
    void Hints(int tool) { if (tool == 1) t.talk.Hint("왼쪽 단추 꾹", "좁쌀 뿌리기", "Q", "도로 넣기"); else if (tool == 2) t.talk.Hint("왼쪽 단추 꾹", "기울이기", "Q", "내려놓기"); else if (q.age < 2) t.talk.Hint("왼쪽 단추 꾹", "손바닥 대기", "Q", "꺼내기", "E", "일어나기"); else t.talk.Hint("왼쪽 단추", "잡기", "Q", "꺼내기", "E", "일어나기"); }

    IEnumerator Look()
    {
        int tool = 0, bot = 0; float s = 0, bs = 0, pinch = 0, tilt = 0, still = 0, drop = 0, close = 0, gone = 0; var cur = new Vector2(-.08f, .12f); hand = At(-.10f, .10f, .20f); palm = null; aboard = false; Hints(0); spoke = 4; var cam = t.cam.GetComponent<Camera>(); poo = R(9, 16); string asked = "";
        while (true)
        {
            yield return null; float d = Mathf.Min(dt, .05f); s += d; Swing(d); float vh = 2 * (cam.transform.position - hand).magnitude * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad); var raw = Pad.Stroke() * (vh / 1080 / Ttara.Px) + Pad.Move * .30f * d; var g = transform.InverseTransformDirection(Flat(raw)); var m = new Vector2(g.x, g.z); float up = raw.y; bool hit = Pad.Hit, click = Pad.Click, again = Pad.Again, leave = s > .5f && (Pad.Use || Pad.Back);
            if (Robot) { bs += d; (m, up, hit, click, again, leave) = Bot(ref bot, ref bs, cur, tool, pinch, d); if (walk && s > 2.5f) again = true; }
            Vector2 See_(Vector3 w) { var q_ = cam.WorldToViewportPoint(w); return new Vector2(q_.x, q_.y); } Vector2 Cur() => See_(At(cur.x, .06f, cur.y)); if (s < .04f + d) sc = Cur(); float v = 0;
            // 화면에서 마우스 간 만큼 손이 감. 그 자리를 상자 바닥에 비춰서 짚고, 팔이 닿는 데까지만
            if (holdBulb) sc = See_(sock.TransformPoint(0, .04f, 0)); else if (aboard) { sc = See_(hand); v = m.magnitude / Mathf.Max(.004f, d); }
            else
            {
                var hs = See_(hand); if (Robot) { if (m != default) sc = See_(At(cur.x + m.x, .06f, cur.y + m.y)); } else sc += new Vector2(raw.x / cam.aspect, raw.y) / vh; var far_ = sc - hs; far_.x *= cam.aspect; far_ = Vector2.ClampMagnitude(far_, .30f); sc = hs + new Vector2(far_.x / cam.aspect, far_.y);
                var ray = cam.ViewportPointToRay(sc); var o0 = L(ray.origin); var d0 = transform.InverseTransformDirection(ray.direction); float u0 = d0.y < -.05f ? (.06f - o0.y) / d0.y : 3; var w0 = o0 + d0 * u0; var was = cur; cur = new Vector2(Mathf.Clamp(w0.x, -.34f, .19f), Mathf.Clamp(w0.z, -.13f, .40f)); var sh = new Vector2(BX - .112f, LieZ - .24f); var o = cur - sh; if (o.magnitude > .33f) cur = sh + o.normalized * .33f; v = (cur - was).magnitude / Mathf.Max(.004f, d);
            }
            // 짚은 것: 1 전구, 2 좁쌀, 3 우유팩, 4 신문지 끝
            int over = 0; Vector3 at = default; if (tool == 0 && !holdBulb && !aboard && !(palm.HasValue)) { float best = .085f; void Try(int k, Vector3 w, float r) { var a = sc; var b_ = cam.WorldToViewportPoint(w); float e = new Vector2((a.x - b_.x) * cam.aspect, a.y - b_.y).magnitude / r; if (e < best) { best = e; over = k; at = w; } } Try(1, sock.TransformPoint(0, .02f, 0), q.age > 2 ? .01f : 1.1f); Try(2, At(Bag.x, .10f, Bag.z), 1.1f); Try(3, At(Pack.x, .09f, Pack.z), 1); Try(4, At(cur.x, .02f, .160f), cur.y > .11f && Mathf.Abs(cur.x) < .20f && dung.Count + wet.Count > 2 ? .8f : .01f); }
            if (over > 0) { t.talk.Mark(at + Vector3.up * .05f, over == 1 ? "왼쪽 단추 꾹" : "왼쪽 단추", over == 1 ? "전구 움직이기" : over == 2 ? "좁쌀 집기" : over == 3 ? "물 주기" : "신문지 갈기"); }
            float y = High(cur.x, cur.y); Vector3 want = At(cur.x, y, cur.y); if (over > 0) want = Vector3.Lerp(want, over == 1 ? sock.TransformPoint(0, .055f, .02f) : at, .75f);

            if (over == 1 && hit) { holdBulb = true; Snd("tok", .12f, 1.8f); } if (holdBulb) { if (!hit) { holdBulb = false; swingV = new Vector2(m.x, m.y) / Mathf.Max(.01f, d) * .3f; Snd("tok", .08f, 1.5f); } else { float b0 = bulb; bulb = Mathf.Clamp(bulb + up * 1.15f, .062f, .33f); swing.x = Mathf.Clamp(swing.x + m.x * .5f, -.05f, .05f); if (Mathf.Abs(bulb - b0) > .0006f && (gone += Mathf.Abs(bulb - b0)) > .012f) { gone = 0; Snd("creak", .05f, 2.4f); } } want = sock.TransformPoint(.0f, .055f, .012f); }
            if (over == 2 && click) { yield return Reach_(At(Bag.x, .085f, Bag.z), .22f); Snd(Sarr, .6f, .8f); yield return Reach_(At(Bag.x + .03f, .15f, Bag.z), .18f); tool = 1; pinch = 1; Hints(1); cur = new Vector2(-.18f, .20f); sc = Cur(); continue; }
            if (over == 3 && click) { yield return Reach_(At(Pack.x, .055f, Pack.z), .22f); Snd("tok", .12f, 1.2f); tool = 2; tilt = 0; Hints(2); cur = new Vector2(Pack.x + .02f, Pack.z); sc = Cur(); }
            if (over == 4 && click) { yield return Paper(); Hints(0); hand = me.reach; sc = See_(hand); continue; }

            if (tool == 1) { want = At(cur.x, Mathf.Max(.135f, y) + .006f * Mathf.Sin(s * 26) * (hit ? 1 : 0), cur.y); if (hit && Mathf.Abs(cur.x) < .235f && cur.y < .175f) { pinch -= d * .42f; if ((drop -= d) < 0) { drop = .030f; Seed(hand - Vector3.up * .035f); if (UnityEngine.Random.value < .35f) Snd(Sarr, .4f, R(.9f, 1.3f)); } } if (pinch <= 0 || again) { tool = 0; Hints(0); again = false; } }
            if (tool == 2)
            {
                tilt = Mathf.MoveTowards(tilt, hit ? 112 : 0, d * (hit ? 105 : 240)); want = At(cur.x, Mathf.Max(.125f, y + .02f) + tilt * .0004f, cur.y); pack.SetPositionAndRotation(hand - transform.up * .050f, transform.rotation * Quaternion.Euler(0, 90, 0) * Quaternion.Euler(tilt, 0, 0)); pack.position += hand - pack.TransformPoint(0, .050f, -.02f); Pour(tilt, d); if (again) { tilt = 0; Pour(0, d); yield return Reach_(At(Pack.x, .055f, Pack.z), .25f, () => pack.SetPositionAndRotation(Vector3.Lerp(pack.position, At(Pack.x, 0, Pack.z), .3f), Quaternion.Slerp(pack.rotation, transform.rotation * Quaternion.Euler(0, 90, 0), .3f))); pack.localPosition = Pack; pack.localRotation = Quaternion.Euler(0, 90, 0); Snd("tok", .12f, 1.1f); tool = 0; Hints(0); again = false; }
            }
            else Pour(0, d);

            // 손바닥 대고 기다리기. 올라오면 들어 올림
            bool can = tool == 0 && !holdBulb && over == 0 && Mathf.Abs(cur.x) < .20f && cur.y < .15f; if (hit && (can || palm.HasValue) && !holdBulb && tool == 0) { if (!palm.HasValue) { palm = cur; palmT = 0; lift = 0; } if (!aboard) { palm = cur; palmT = v < .12f ? palmT + d : 0; want = At(cur.x, Fl + .014f, cur.y); } }
            else if (palm.HasValue) { if (aboard) { lift = Mathf.MoveTowards(lift, 0, d * .5f); if (lift < .005f) { aboard = false; palm = null; q.lifted = false; q.sit = false; q.p = q.fence(L(hand) + new Vector3(.03f, 0, -.02f)); q.Flap(.6f); q.To(q.p + new Vector3(R(-.05f, .05f), 0, -.06f), .15f); q.calm = .8f; } } else palm = null; }
            if (aboard)
            {
                if (hit) { lift = Mathf.Clamp(lift + up * 1.1f, 0, .22f); cur += new Vector2(m.x, 0); cur.x = Mathf.Clamp(cur.x, -.18f, .06f); if (v > 1.9f && s - spoke > 1) { q.Flap(); q.Peep(1.25f); } } want = At(Mathf.Lerp(cur.x, -.07f, Mathf.Min(1, lift * 5)), Fl + .014f + lift, Mathf.Lerp(cur.y, .10f, Mathf.Min(1, lift * 5))); { var arm = L(hand) - new Vector3(BX - .112f, .24f, LieZ - .24f); arm.y = 0; q.p = Vector3.Lerp(q.p, L(hand) + Vector3.up * .012f + arm.normalized * .034f, 1 - Mathf.Exp(-22 * d)); } q.yaw = Mathf.LerpAngle(q.yaw, lift > .06f ? -62 : q.yaw, d * 4); q.gaze = Mathf.MoveTowards(q.gaze, lift > .08f ? .45f : 0, d * 2); q.joy = Mathf.MoveTowards(q.joy, lift > .1f && v < .2f ? 1 : 0, d * .35f); if (lift > .12f && asked != "간지") { asked = "간지"; Say("야, 간지러워. 가만있어 봐.", "너 발이 되게 따뜻하네."); me.Face(2); } if ((poo -= d) < 0 && lift > .05f) { poo = 40; Snd(Ppuk, .3f, 1.4f); q.Flap(.5f); me.Face(3); Say("으악, 손에 쌌어!"); StartCoroutine(Face_(1.4f)); }
            }
            else { q.gaze = Mathf.MoveTowards(q.gaze, tool == 1 && !hit ? .4f : 0, d * 2); lift = 0; }

            // 쓰다듬기, 놀래기
            var c = L(q.Crown); float far = new Vector2(c.x - cur.x, c.z - cur.y).magnitude, K = q.Size; if (!aboard && !palm.HasValue && tool == 0 && !holdBulb && over == 0) { if (far < .030f + .012f * K) { want = q.Crown + Vector3.up * .020f; if (v > .02f && v < 1.0f) { q.joy = Mathf.MoveTowards(q.joy, 1, d * 1.3f); q.sit = q.joy > .5f; q.Peep_(d); still = 0; if (q.joy > .95f && asked != "보들") { asked = "보들"; Say("너 여기 만져 주면 졸려?"); } } } } if (!aboard) q.joy = Mathf.MoveTowards(q.joy, 0, d * .35f); if (v > 1.25f && far < .11f + .02f * K && scare < -.5f && !aboard && !covered && !q.Eating) { scare = .9f; palm = null; q.sit = false; q.sleepy = 0; q.Fright(new Vector3(cur.x, 0, cur.y), 1); if (UnityEngine.Random.value < .5f) Say("야, 안 잡아. 이리 와.", "야, 나야. 왜 도망가."); }

            hand = Vector3.Lerp(hand, want, 1 - Mathf.Exp(-(holdBulb ? 30 : 17) * d)); me.reach = hand; me.reachW = Mathf.MoveTowards(me.reachW, 1, d * 4); me.shrug = Mathf.Clamp01(((hand - At(BX - .112f, .24f, LieZ - .24f)).magnitude - .28f) / .06f); me.See(covered ? At(q.p.x, .05f, q.p.z) : q.Crown, .9f); close = Mathf.MoveTowards(close, aboard && lift > .08f ? 1 : 0, d * 1.2f); Cam(Ease(close)); Chatter(d);
            if (again && !aboard) { yield return TakeOut(); yield break; } if (leave && tool > 0) { if (tool == 2) { pack.localPosition = Pack; pack.localRotation = Quaternion.Euler(0, 90, 0); Pour(0, d); } tool = 0; Hints(0); if (!Robot) continue; } if (leave) break; if (story && cared && tool == 0 && !hit && !aboard && (nap += d) > 3) break;
        }
        holdBulb = false; palm = null; if (aboard) { aboard = false; q.lifted = false; q.p = q.fence(L(hand)); } q.gaze = q.joy = 0; flow = 0; stream.enabled = false; t.talk.Hint(); yield return Rise();
    }
    float lift; Vector2 sc; IEnumerator Face_(float s) { yield return W(s); me.Face(0); }
    IEnumerator Reach_(Vector3 to, float s, Action each = null) { var a = hand; yield return Over(s, u => { hand = Vector3.Lerp(a, to, Ease(u)); me.reach = hand; each?.Invoke(); }); }
    // 보이는 대로 한마디. 뭘 하라고 시키지는 않음
    void Chatter(float d)
    {
        if ((spoke -= d) > 0) return; spoke = R(9, 14); if (covered || q.sleepy > .5f) return; if (q.cold > .4f) Say("너 추워?", "왜 전구 밑에서 안 나와."); else if (q.hot > .4f) Say("너 더워서 입 벌리고 있는 거야?", "왜 또 구석으로 가."); else if (belly < .3f && seed.Count == 0) Say("야, 그거 신문지야.", "아까 밥을 너무 조금 줬나."); else if (water < .1f) Say("물을 언제 다 마셨어."); else if (dung.Count > 5) Say("엄마가 보기 전에 이거 치워야 되는데.", "으, 누나가 냄새난다고 또 이르겠다."); else spoke = 3;
    }

    // 좁쌀 한 알
    void Seed(Vector3 w) { if (seed.Count > 110) return; var t_ = Lump(UnityEngine.Random.value < .5f ? new Color32(236, 196, 92, 255) : new Color32(216, 168, 74, 255), Vector3.one * R(.0034f, .0044f), false, .3f, transform); int id = seed.Count; seed.Add((t_, new Vector2(99, 0))); StartCoroutine(Fall(t_, L(w))); }
    IEnumerator Fall(Transform g, Vector3 p) { var v = new Vector3(R(-.10f, .10f), 0, R(-.10f, .10f)); while (g && p.y > Fl) { v.y -= 7 * dt; p += v * dt; g.localPosition = p; yield return null; } if (!g) yield break; p.x = Mathf.Clamp(p.x, -.225f, .225f); p.z = Mathf.Clamp(p.z, -.165f, .165f); int i = seed.FindIndex(x => x.t == g); if (i < 0) yield break; var o = new Vector2(p.x - Dish.x, p.z - Dish.z); if (o.magnitude < .046f) { seed.RemoveAt(i); Destroy(g.gameObject); yield break; } seed[i] = (g, new Vector2(p.x, p.z)); Lay(g, p.x, p.z, .0014f); }

    // 우유팩에서 물이 나와 떨어짐. 그릇을 넘기거나 빗나가면 신문지가 젖고, 병아리한테 떨어지면 난리 남
    float splash; Vector2 land; void Pour(float tilt, float d)
    {
        float k = Mathf.Clamp01((tilt - 62) / 38); stream.enabled = k > 0; flow = k * .30f; if (k <= 0) return; var a = pack.TransformPoint(0, .100f, .026f); var v = transform.TransformDirection(new Vector3(.18f + .12f * k, -.15f, 0)); float y1 = At(0, Fl, 0).y, h = a.y - y1, t1 = (v.y + Mathf.Sqrt(v.y * v.y + 19.6f * Mathf.Max(.01f, h))) / 9.8f; stream.positionCount = 9; stream.widthMultiplier = .0030f + .0042f * k; for (int i = 0; i < 9; i++) { float u = t1 * i / 8; stream.SetPosition(i, a + v * u + Vector3.down * 4.9f * u * u + transform.forward * .0008f * Mathf.Sin(clock * 60 + i * 2)); }
        var p = L(a + v * t1); land = new Vector2(p.x, p.z); var o = new Vector2(p.x - Dish.x, p.z - Dish.z); bool dish = o.magnitude < .046f; if (dish) { water += d * .55f * k;  if (water > 1) { water = 1; Wet(new Vector2(Dish.x + R(-.07f, .07f), Dish.z + R(-.07f, .07f)), d); } } else if (Mathf.Abs(p.x) < .235f && Mathf.Abs(p.z) < .175f) Wet(new Vector2(p.x, p.z), d); if ((splash -= d) < 0) { splash = .05f; Spray(At(p.x, dish ? .016f : Fl, p.z), Vector3.up * .32f, .16f, 2, .006f, .22f, new Color(.80f, .91f, .97f, .8f), true); }
        if (scare < 0 && (new Vector2(q.p.x, q.p.z) - new Vector2(p.x, p.z)).magnitude < .032f * Mathf.Sqrt(q.Size) + .010f) { scare = 1.2f; q.sit = false; q.sleepy = 0; q.Fright(p, 1.4f); q.cold = 1; Say("야, 미안. 거기 있는 줄 몰랐어.", "얘 감기 걸리는 거 아니야?"); }
    }
    float wetT; void Wet(Vector2 p, float d) { if ((wetT -= d) > 0) return; wetT = .16f; if (wet.Count > 9) return; var m = Lump(new Color32(142, 136, 120, 255), new Vector3(R(.035f, .06f), .0003f, R(.035f, .06f)), true, .5f, transform); p.x = Mathf.Clamp(p.x + R(-.012f, .012f), -.19f, .19f); p.y = Mathf.Clamp(p.y + R(-.012f, .012f), -.13f, .13f); wet.Add((m, p)); Lay(m, p.x, p.y, .0006f); if (wet.Count == 3) Say("아, 신문지 또 갈아야 되잖아."); }

    // ── 신문지 갈기 ── 앞 끝을 두 손으로 잡고 몸 쪽으로 당겨 빼서 뭉쳐 버리고, 새 걸 펴서 떨어뜨림
    IEnumerator Paper()
    {
        t.talk.Hint("마우스", "몸 쪽으로 당기기"); lying = false; palm = null; q.wild = false; q.sit = false; me.Go(Bow, 2.8f); var h0 = me.reach; me.reach2 = me.reach + T.right * -.2f; yield return Over(.5f, u => { T.position = Vector3.Lerp(T.position, At(BX, T.position.y - transform.position.y, .62f), u * .3f); Two(u, h0); }); Snd("rustle", .35f, 1.2f); float v = 0, hop = 0, s = 0; stirred = true; pull = .001f;
        while (pull < .350f)
        {
            yield return null; float d = Mathf.Min(dt, .05f); s += d; float g = Robot ? .34f * d : Pull(me.reach, transform.forward) + transform.InverseTransformDirection(Flat(Pad.Move * .35f * d)).z; v = Mathf.Lerp(v, Mathf.Clamp(g / Mathf.Max(.004f, d), -.1f, 1.3f), 1 - Mathf.Exp(-14 * d)); float p0 = pull; pull = Mathf.Clamp(pull + v * d, .001f, .36f); drag = Mathf.Clamp01(v * 1.6f) * .40f; float dp = pull - p0;
            // 병아리는 신문지에 실려 오다가 폴짝 뛰어 뒤로 감
            hop -= d; if (!q.Busy || q.p.z > .10f) { q.p.z += dp; if (q.p.z > .105f && hop < 0) { hop = .5f; q.Flap(); q.Peep(1.2f); q.p.z = .10f; q.To(new Vector3(q.p.x + R(-.06f, .06f), Fl, -.10f), .5f); if (s > .4f && spoke < 6) { spoke = 12; Say("야, 발 좀 들어 봐.", "잠깐만 저쪽에 가 있어."); } } } if (v > .9f && scare < -1) { scare = .8f; q.Flap(); } Two(1, h0); Bend(); me.See(At(0, .05f, .1f));
        }
        drag = 0; Snd("rustle", .6f, .9f); var e = On(0, SZ * .5f); foreach (var l in new[] { seed, wet }) for (int i = 0; i < l.Count; i++) if (l[i].t) l[i].t.gameObject.SetActive(false); foreach (var (t_, _) in spots) t_.gameObject.SetActive(false); Vector3 mid = L(T.TransformPoint(0, .40f, .30f));
        yield return Over(.60f, u => { crush = u; ball = Vector3.Lerp(e, mid, Ease(u)); var w = At(ball.x, ball.y, ball.z); float r = Mathf.Lerp(.13f, .034f, Ease(u)); me.reach = w + T.right * r; me.reach2 = w - T.right * r; Bend(); if (UnityEngine.Random.value < d_ * 9) Snd("rustle", .35f, R(.9f, 1.4f)); }); Snd("fold", .4f, .8f); crush = 1.4f; var to = new Vector3(Bin.x, .15f, Bin.z);
        yield return Over(.42f, u => { ball = Vector3.Lerp(mid, to, Ease(u)); ball.y += .10f * Mathf.Sin(u * Mathf.PI); me.reach = At(ball.x, ball.y + .02f, ball.z); me.reachW2 = 1 - u; Bend(); }); Snd("rustle", .4f, .7f); bin.localScale = Vector3.one * Mathf.Min(1.25f, bin.localScale.x + .06f); Clear(); crush = 0; pull = 0;
        // 새 신문지
        me.reachW2 = 0; var pile = Pile + Vector3.up * .05f; sheetT.gameObject.SetActive(false); var tz = T.position; var ta = At(-.10f, 0, .57f); ta.y = tz.y; yield return Over(.4f, u => { T.position = Vector3.Lerp(tz, ta, Ease(u)); me.reach = Vector3.Lerp(At(to.x, to.y, to.z), At(pile.x + .09f, .04f, pile.z + .09f), Ease(u)); }); sheetT.gameObject.SetActive(true); Snd("sarak", .5f, .9f); var hold = new Vector3(0, .15f, .235f); var from = pile - new Vector3(0, .0075f, 0); var r2 = T.TransformPoint(-.1f, .3f, .2f);
        yield return Over(.55f, u => { T.position = Vector3.Lerp(ta, tz, Ease(u)); air = .001f; open_ = Mathf.Lerp(.42f, 1, Ease(Mathf.Clamp01(u * 1.5f - .5f))); off = Vector3.Lerp(from, hold, Ease(u)) + Vector3.up * .06f * Mathf.Sin(u * Mathf.PI); Bend(); me.reach = sheetT.TransformPoint(On(-.16f * Mathf.Lerp(1, .9f, u), .155f)); me.reach2 = Vector3.Lerp(r2, sheetT.TransformPoint(On(.15f, .155f)), Ease(u)); me.reachW2 = Ease(Mathf.Clamp01(u * 1.6f)); }); Snd("sarak", .4f, 1.2f); q.To(q.p, 0); bool under = q.age < 3 && (UnityEngine.Random.value < .75f || Robot); var ra = me.reach; var rb = me.reach2; if (!under) q.To(new Vector3(q.p.x, Fl, -.14f), .5f);
        // 전구 밑으로 밀어 넣은 다음 놓음
        { float up0 = off.y, up1 = Mathf.Min(up0, Mathf.Max(q.Tall + .012f, q.age > 2 ? .2f : bulb - .045f)), z0 = off.z; yield return Over(.40f, u => { float e = Ease(u); off = new Vector3(0, Mathf.Lerp(up0, up1, Mathf.Min(1, e * 1.6f)), Mathf.Lerp(z0, .02f, e)); air = .001f; Bend(); me.reach = sheetT.TransformPoint(On(-.15f, .155f)); me.reach2 = sheetT.TransformPoint(On(.15f, .155f)); }); }
        float fall = 0, vy = 0; air = off.y; off.y = 0; while (air > 0) { yield return null; float d = Mathf.Min(dt, .05f); fall += d; vy = Mathf.Min(vy + 5 * d, .75f); air -= vy * d; off = Vector3.Lerp(off, Vector3.zero, 1 - Mathf.Exp(-12 * d)); if (air > 0) Bend(); me.reachW = Mathf.MoveTowards(me.reachW, 0, d * 2.4f); me.reachW2 = Mathf.MoveTowards(me.reachW2, 0, d * 2.4f); } air = -1; off = Vector3.zero; open_ = 1; Snd("flap", .25f, 1.5f); if (under) { covered = true; q.p.z = Mathf.Min(q.p.z, .02f); q.p.y = Fl; q.Peep(1.1f, 1.2f); Say("어, 얘 어디 갔어?"); } stirred = true; Bend(); Save(); yield return W(.25f); lying = true; me.Go(LieA, 2.2f, .9f); me.reach = At(-.08f, .12f, .20f); yield return Slide_(LieZ, .45f); legs = .7f;
    }
    float d_ => Mathf.Min(dt, .05f);
    void Two(float u, Vector3 h0) { var a = sheetT.TransformPoint(On(-.13f, SZ * .5f)); var b_ = sheetT.TransformPoint(On(.12f, SZ * .5f)); me.reach = Vector3.Lerp(h0, a, Ease(u)); me.reach2 = Vector3.Lerp(h0 - T.right * .22f, b_, Ease(u)); me.reachW = 1; me.reachW2 = u; }

    // 꺼내서 방에 풀어 놓음. 어디든 따라다님
    IEnumerator TakeOut()
    {
        t.talk.Hint(); holdBulb = false; palm = null; lying = false; q.sit = false; q.sleepy = 0; q.wild = false; me.Go(Bow, 2.8f); var a = me.reach; var z0 = T.position; var z1 = At(BX, 0, .62f); z1.y = z0.y; yield return Over(.45f, u => { T.position = Vector3.Lerp(z0, z1, Ease(u)); var c = At(q.p.x, .04f, q.p.z); me.reach = Vector3.Lerp(a, c + T.right * .03f, Ease(u)); me.reach2 = c - T.right * .03f; me.reachW2 = u; }); q.lifted = true; q.Peep(1.1f); q.root.SetParent(null, true); q.p = q.root.position; q.fence = null; var p0 = q.p; float w = .020f + .012f * q.Size; void Carry(Vector3 p) { q.p = p; var h = p - Vector3.up * .012f; Grab(h + T.right * w, h - T.right * w); me.See(p); } Vector3 Lap() => T.TransformPoint(0, .44f, .28f);
        yield return Over(.55f, u => { var p = Vector3.Lerp(p0, Lap(), Ease(u)); p.y += .08f * Mathf.Sin(u * Mathf.PI); Carry(p); }); Say("누나 오기 전에 빨리 놀자.", "똥 싸면 안 된다. 알았지?"); Unshot(); me.Go(Kneel, 3); var g = T.TransformPoint(.26f, .012f, .16f); var l0 = Lap(); yield return Over(.5f, u => { var p = Vector3.Lerp(l0, g, Ease(u)); Carry(p); }); int hue = q.hue; Destroy(q.root.gameObject); q = null; Pet.Call(hue, t, g); home = false; Save(); Word(); yield return Drop(.25f); me.lookW = 0; me.Go(Acting.Stand, 2.6f); yield return W(.3f); me.Off(); yield return W(.3f);
    }

    // ── 시험 손 ── 전구 맞추기, 좁쌀, 물, 신문지, 손바닥, 쓰다듬기, 재우기
    float botWait; (Vector2, float, bool, bool, bool, bool) Bot(ref int k, ref float s, Vector2 cur, int tool, float pinch, float d)
    {
        Vector2 Go(float x, float z, float v = .55f) => Vector2.ClampMagnitude(new Vector2(x, z) - cur, v * d); bool At_(float x, float z) => (cur - new Vector2(x, z)).magnitude < .012f; (Vector2, float, bool, bool, bool, bool) r = default; void Next(ref int kk, ref float ss) { kk++; ss = 0; }
        switch (k)
        {
            case 0: if (q.age > 2) { k = 2; s = 0; break; } { var c = t.cam.GetComponent<Camera>(); var b_ = c.WorldToViewportPoint(sock.TransformPoint(0, .02f, 0)); sc = Vector2.MoveTowards(sc, b_, .5f * d); if ((sc - (Vector2)b_).magnitude < .01f && s > .8f || s > 4) Next(ref k, ref s); } break;
            case 1: r.Item3 = true; r.Item2 = s < 2.6f ? 0 : -Mathf.Clamp(Warm, -1, 1) * .07f * d; if (s > 2.6f && Mathf.Abs(Warm) < .25f || s > 9) { r.Item3 = false; Next(ref k, ref s); } break;
            case 2: r.Item1 = Go(Bag.x, Bag.z); if (s > 1 && At_(Bag.x, Bag.z)) { r.Item4 = true; Next(ref k, ref s); } if (s > 4) Next(ref k, ref s); break;
            case 3: r.Item1 = Go(-.02f + .05f * Mathf.Sin(s * 2), .03f + .03f * Mathf.Cos(s * 2.6f)); r.Item3 = s > .8f; if (tool == 0 && s > .5f || s > 6) Next(ref k, ref s); break;
            case 4: r.Item1 = Go(Pack.x, Pack.z); if (s > .6f && At_(Pack.x, Pack.z)) { r.Item4 = true; Next(ref k, ref s); } if (s > 4) Next(ref k, ref s); break;
            case 5: r.Item1 = stream.enabled ? Vector2.ClampMagnitude(new Vector2(Dish.x, Dish.z) - land, .25f * d) : Go(Dish.x - .10f, Dish.z + .02f, .4f); r.Item3 = s > .9f && water < .72f; if (s > .9f && water >= .72f || s > 7) { r.Item5 = tool > 0; Next(ref k, ref s); } break;
            case 6: if (dung.Count + wet.Count < 3) { k = 8; s = 0; break; } r.Item1 = Go(.0f, .150f); if (s > .8f && At_(0, .150f)) { r.Item4 = true; Next(ref k, ref s); } if (s > 4) Next(ref k, ref s); break;
            case 7: r.Item1 = Go(-.10f, .12f); if (s > .8f && !covered) Next(ref k, ref s); break;
            case 8: r.Item1 = s < 3.5f ? Go(-.02f, .085f, .3f) : default; r.Item3 = s > 3.6f; r.Item2 = aboard && s > 4 && lift < .16f ? .13f * d : 0; if (aboard) botWait += d; if (botWait > 4 || s > 14) { botWait = 0; Next(ref k, ref s); } break;
            case 9: { var c = L(q.Crown); r.Item1 = Go(c.x + .012f * Mathf.Sin(s * 9), c.z + .008f * Mathf.Cos(s * 7), .30f); if (aboard) s = 0; if (s > 3) Next(ref k, ref s); } break;
            case 10: r.Item1 = Go(-.16f, .19f, .3f); if (cared && q.sleepy > .95f && s > 2 || s > 26) { Debug.Log($"[병아리] 재움 {cared}, 밥 {belly:0.00}, 물 {water:0.00}, 목마름 {thirst:0.00}, 따뜻 {Warm:0.00}, 똥 {dung.Count}, 젖음 {wet.Count}, 날 {day}, 나이 {q.age}"); Next(ref k, ref s); } break;
            default: r.Item6 = s > .6f; break;
        }
        return r;
    }
}
