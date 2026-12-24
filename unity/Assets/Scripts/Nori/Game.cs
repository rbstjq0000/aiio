using System;
using System.Collections.Generic;
using UnityEngine;
using V2 = UnityEngine.Vector2;
using V3 = UnityEngine.Vector3;

// 한 화면에 누른 것. aim은 땅에 비친 마우스 자리, wall은 서 있는 벽(z가 wallZ인 데)에 비친 자리, ptr은 화면 자리(0~1)
public struct In { public V2 move, ptr; public V3 aim, wall; public bool hold, down, up, l, r, u, d; }

// 놀이 하나. Make에서 물건을 놓고 Tick에서 움직임. Bot은 시험할 때 사람 대신 누르는 손
public abstract class Game
{
    public Nori n; public Transform root; public System.Random rnd; public float t, plane, wallZ = 6; public bool over, win; public string why = ""; public int score;
    public abstract void Make(); public abstract void Tick(float dt, In i); public abstract In Bot(float dt);

    protected void End(bool w, string s) { if (over) return; over = true; win = w; why = s; }
    protected float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
    protected float N(float s) => s * (R(-1, 1) + R(-1, 1) + R(-1, 1)) * .8f;     // 가운데가 많은 어긋남
    protected bool Luck(float p) => rnd.NextDouble() < p;
    protected T Any<T>(params T[] a) => a[rnd.Next(a.Length)];
    protected static V3 V(V2 p, float y = 0) => new V3(p.x, y, p.y);
    protected static V2 XZ(V3 p) => new V2(p.x, p.z);
    protected static V2 Turn(V2 v, float deg) { float a = deg * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a); return new V2(v.x * c - v.y * s, v.x * s + v.y * c); }
    protected static float Yaw(V2 v) => Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg;
    public static Color C(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    protected static readonly Color Red = C("#d8452f"), Blue = C("#2f6fb8"), Yellow = C("#f2b02c"), Green = C("#4f9a5b"), White = C("#f6f1e4"), Dark = C("#3a3230"), Skin = C("#f0bf98"), Wood = C("#b98a58"), Pink = C("#e88fa8"), Sky = C("#8fc6dc"), Hair = C("#2b211d");

    // ── 소리랑 재미 ──
    protected void Snd(string s, float v = .7f, float p = 1) { if (!n.fast) Sfx.Play(n.ear, s, v, p); }
    protected void Bip(float f, float g, float sec, float v = .2f) { if (!n.fast) Sfx.Bip(n.ear, f, g, sec, v); }
    protected void Shake(float s) { if (!n.fast) n.shake = Mathf.Max(n.shake, s); }
    protected void Pop(string s, V3 at, Color? c = null) => n.Pop(s, at, c ?? Color.white);
    protected void Say(Kid k, params string[] s) { if (!n.fast && k != null) n.talk.Tell(k.say, Any(s)); }
    protected void Cam(V3 eye, V3 look, float fov = 40) { n.eye = eye; n.look = look; n.fov = fov; }
    class Bit { public Transform o; public V3 v; public float t, life, s; }
    readonly List<Bit> bits = new List<Bit>();
    protected void Puff(V3 p, Color c, int k = 8, float speed = 2, float size = .12f, float life = .5f) { if (n.fast) return; for (int i = 0; i < k; i++) { var v = UnityEngine.Random.onUnitSphere * speed; v.y = Mathf.Abs(v.y); float s = size * UnityEngine.Random.Range(.5f, 1.2f); bits.Add(new Bit { o = Ball(p, s, c), v = v, life = life * UnityEngine.Random.Range(.6f, 1.2f), s = s }); } }
    public void Fly(float dt) { for (int i = bits.Count - 1; i >= 0; i--) { var b = bits[i]; b.t += dt; b.v.y -= 6 * dt; b.o.position += b.v * dt; b.o.localScale = V3.one * b.s * Mathf.Clamp01(2 * (1 - b.t / b.life)); if (b.t > b.life) { UnityEngine.Object.Destroy(b.o.gameObject); bits.RemoveAt(i); } } }

    // ── 물건 ──
    static Mesh ball, disc; static readonly Dictionary<string, Mesh> made = new Dictionary<string, Mesh>();
    protected Transform Thing(Mesh m, Color c, Transform par, int kind = 0) { var g = new GameObject("것", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(par ? par : root, false); g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = n.Mat(c, kind); if (kind > 0) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return g.transform; }
    public Transform Empty(V3 p, Transform par = null) { var g = new GameObject("묶음").transform; g.SetParent(par ? par : root, false); g.localPosition = p; return g; }
    protected void Tint(Transform o, Color c, int kind = 0) => o.GetComponent<MeshRenderer>().sharedMaterial = n.Mat(c, kind);
    public Transform Ball(V3 p, float d, Color c, Transform par = null, int kind = 0) { if (!ball) { var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); ball = g.GetComponent<MeshFilter>().sharedMesh; UnityEngine.Object.DestroyImmediate(g); } var o = Thing(ball, c, par, kind); o.localPosition = p; o.localScale = V3.one * d; return o; }
    public Transform Box(V3 p, V3 s, Color c, float round = .04f, Transform par = null, int kind = 0) { var o = Thing(Rounded(s, Mathf.Min(round, Mathf.Min(s.x, Mathf.Min(s.y, s.z)) * .49f)), c, par, kind); o.localPosition = p; return o; }
    public Transform Cyl(V3 p, float d, float h, Color c, Transform par = null, int kind = 0) { float b = Mathf.Min(.04f, Mathf.Min(h, d) * .2f), r = d / 2; var o = Thing(Lathe(28, 0, -h / 2, r - b, -h / 2, r, -h / 2 + b, r, h / 2 - b, r - b, h / 2, 0, h / 2), c, par, kind); o.localPosition = p; return o; }
    protected Transform Rod(V3 a, V3 b, float d, Color c, Transform par = null, int kind = 0) { var o = Cyl((a + b) / 2, d, 1, c, par, kind); Span(o, a, b); return o; }
    protected static void Span(Transform o, V3 a, V3 b) { o.localPosition = (a + b) / 2; var v = b - a; o.localScale = new V3(1, Mathf.Max(v.magnitude, .001f), 1); if (v.sqrMagnitude > 1e-6f) o.localRotation = Quaternion.FromToRotation(V3.up, v); }
    protected Transform Ring(V3 p, float d, float w, Color c, Transform par = null) { float r = d / 2; var o = Thing(Lathe(48, r + w / 2, 0, r - w / 2, 0), c, par, 2); o.localPosition = p; return o; }
    protected Transform Spot(V3 p, float d, Color c, Transform par = null) { if (!disc) disc = Lathe(40, .5f, 0, 0, 0); var o = Thing(disc, c, par, 2); o.localPosition = p; o.localScale = V3.one * d; return o; }

    // 세계에 놓는 글자. h는 글자 높이
    protected Transform Letter(string s, V3 p, float h, Color c, float tilt = 0, Transform par = null) { if (n.fast) return Empty(p, par); var w = new GameObject("글자").AddComponent<TMPro.TextMeshPro>(); w.transform.SetParent(par ? par : root, false); w.transform.localPosition = p; w.transform.localRotation = Quaternion.Euler(tilt, 0, 0); w.font = n.font; w.fontSize = h * 10; w.color = c; w.text = s; w.alignment = TMPro.TextAlignmentOptions.Center; w.textWrappingMode = TMPro.TextWrappingModes.NoWrap; return w.transform; }

    // 돌려 깎은 모양. 반지름, 높이 순서로 적음
    public static Mesh Lathe(int seg, params float[] q)
    {
        string k = "l" + seg + string.Join(",", q); if (made.TryGetValue(k, out var m) && m) return m;
        var v = new List<V3>(); var f = new List<int>(); int rows = q.Length / 2;
        for (int j = 0; j + 1 < rows; j++) { int b = v.Count; for (int e = 0; e < 2; e++) for (int i = 0; i <= seg; i++) { float a = i * 2 * Mathf.PI / seg; v.Add(new V3(Mathf.Cos(a) * q[(j + e) * 2], q[(j + e) * 2 + 1], Mathf.Sin(a) * q[(j + e) * 2])); } for (int i = 0; i < seg; i++) { int a0 = b + i, a1 = a0 + 1, b0 = a0 + seg + 1, b1 = b0 + 1; f.AddRange(new[] { a0, b0, a1, a1, b0, b1 }); } }
        return made[k] = Mk(v, f);
    }

    // 모서리 둥글린 상자
    public static Mesh Rounded(V3 s, float r)
    {
        string k = $"b{s.x:0.###},{s.y:0.###},{s.z:0.###},{r:0.###}"; if (made.TryGetValue(k, out var m) && m) return m;
        var v = new List<V3>(); var f = new List<int>(); var nn = new List<V3>(); var h = s / 2; float[] g = { -1, -.924f, -.707f, -.383f, 0, 0, .383f, .707f, .924f, 1 }; const int G = 10;
        for (int ax = 0; ax < 3; ax++) for (int sg = -1; sg <= 1; sg += 2)
        {
            int b = v.Count, u = (ax + 1) % 3, w = (ax + 2) % 3;
            for (int j = 0; j < G; j++) for (int i = 0; i < G; i++)
            {
                V3 c = V3.zero, d = V3.zero; float du = Mathf.Tan(g[i] * Mathf.PI / 4 * .999f), dw = Mathf.Tan(g[j] * Mathf.PI / 4 * .999f); d[ax] = sg; d[u] = du; d[w] = dw; d.Normalize(); c[ax] = sg * (h[ax] - r); c[u] = (i < 5 ? -1 : 1) * (h[u] - r); c[w] = (j < 5 ? -1 : 1) * (h[w] - r); v.Add(c + d * r); nn.Add(d);
            }
            for (int j = 0; j < G - 1; j++) for (int i = 0; i < G - 1; i++) { int a = b + j * G + i; if (sg > 0) f.AddRange(new[] { a, a + 1, a + G, a + 1, a + G + 1, a + G }); else f.AddRange(new[] { a, a + G, a + 1, a + 1, a + G, a + G + 1 }); }
        }
        m = new Mesh { name = k }; m.SetVertices(v); m.SetNormals(nn); m.SetTriangles(f, 0); m.RecalculateBounds(); return made[k] = m;
    }
    protected static Mesh Mk(List<V3> v, List<int> f) { var m = new Mesh(); m.SetVertices(v); m.SetTriangles(f, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m; }

    // ── 바닥 ── 놀이마다 자리만 알아볼 만큼
    protected void Yard(string kind, float w = 60)
    {
        Color g = kind == "골목" ? C("#b9b2a6") : kind == "흙" ? C("#cdb081") : kind == "모래" ? C("#dcc79c") : kind == "풀" ? C("#9dbb6a") : kind == "교실" ? C("#c99a63") : kind == "시장" ? C("#a7a39d") : C("#8f97a6");
        Box(new V3(0, -.5f, 0), new V3(w, 1, w), g, .01f); var dark = Color.Lerp(g, Color.black, .13f); n.cam.backgroundColor = kind == "교실" ? C("#e8dcc0") : kind == "시내" ? C("#3b4468") : C("#bfe0ea");
        if (kind == "골목" || kind == "시장") for (int i = -6; i <= 6; i++) { Box(new V3(i * 3.1f, .001f, 0), new V3(.03f, .012f, w), dark, .003f); Box(new V3(0, .001f, i * 3.1f), new V3(w, .012f, .03f), dark, .003f); }
        else if (kind == "교실") for (int i = -14; i <= 14; i++) Box(new V3(i * .9f, .001f, 0), new V3(.025f, .012f, w), dark, .003f);
        else for (int i = 0; i < 110; i++) { float s = R(.04f, .13f); var o = Ball(new V3(R(-w, w) * .25f, 0, R(-w, w) * .25f), s, Color.Lerp(dark, g, R(0, .7f))); o.localScale = kind == "풀" ? new V3(s * .4f, s * 2.4f, s * .4f) : new V3(s, s * .4f, s); }
    }
    protected Transform Tree(V2 p, float s = 1) { var o = Empty(V(p)); Cyl(new V3(0, .5f, 0), .22f, 1, C("#8a6242"), o); Ball(new V3(0, 1.55f, 0), 1.35f, C("#5f8f4c"), o); Ball(new V3(.38f, 1.25f, .1f), .9f, C("#6f9f55"), o); Ball(new V3(-.36f, 1.35f, -.1f), .95f, C("#69994f"), o); o.localScale = V3.one * s; return o; }

    // ── 힘 모으기 ── 누르는 동안 바늘이 오르내리고 떼면 true
    protected float ch, bw = .5f, bt; protected bool chOn;
    protected bool Charge(In i, float dt, float sec, float lo, float hi, out float v)
    {
        if (i.down) { chOn = true; ch = 0; }
        v = Mathf.PingPong(ch, 1); n.Gauge(v, lo, hi); if (!chOn) return false; if (i.up) { chOn = false; ch = 0; return true; } ch += dt / sec; return false;
    }
    protected In BotCharge(In i, float dt, Func<float> want) { if (chOn) i.hold = ch < bt; else if ((bw -= dt) < 0) { bt = want(); bw = R(.3f, .8f); i.hold = true; } return i; }

    // ── 당겼다 놓기 ── 어디서든 누르고 뒤로 당기면 반대쪽으로 나감. 세기는 0~1
    protected bool drag; protected V2 d0; Transform[] dots; V2 bv; float bp;
    protected bool Pull(In i, V2 from, float max, out V2 shot, float len = 2, float y = .05f, float dot = .12f)
    {
        var a = XZ(i.aim); if (i.down) { drag = true; d0 = a; } shot = drag ? V2.ClampMagnitude((d0 - a) / max, 1) : V2.zero;
        if (!n.fast) { if (dots == null) { dots = new Transform[9]; for (int k = 0; k < 9; k++) dots[k] = Spot(V3.zero, dot * (1 - k * .06f), new Color(1, .95f, .8f, .95f)); } for (int k = 0; k < 9; k++) { dots[k].gameObject.SetActive(drag && shot.magnitude > .08f && !i.up); dots[k].position = V(from + shot * len * (k + 1) / 9f, y); } }
        if (drag && i.up) { drag = false; return shot.magnitude > .08f; } return false;
    }
    protected In BotPull(In i, float dt, float max, Func<V2> want) { if (!drag) { if ((bw -= dt) < 0) { bv = want(); bp = 0; bw = R(.3f, .7f); i.hold = true; } } else { bp += dt / .3f; i.aim = V(-bv * max * Mathf.Min(bp, 1)); i.hold = bp < 1.2f; } return i; }
}

// 아이. 회색 뼈대용이라 둥근 몸에 팔다리만 붙임. 앞은 +z
public class Kid
{
    public readonly Transform r, head, say; readonly Transform body, hip; public readonly Transform[] arm = new Transform[2], leg = new Transform[2]; public V2 p; public float yaw, y, ph, size, tilt; float amp;
    public Kid(Game g, V2 at, Color shirt, Color hair, float s = 1, bool long_ = false)
    {
        size = s; p = at; r = g.Empty(new V3(at.x, 0, at.y)); r.localScale = V3.one * s; var pants = Color.Lerp(shirt, new Color(.18f, .2f, .3f), .75f); body = g.Empty(V3.zero, r); hip = g.Empty(new V3(0, .34f, 0), body);
        for (int k = 0; k < 2; k++) { float q = k == 0 ? -1 : 1; leg[k] = g.Empty(new V3(q * .085f, .34f, 0), body); g.Box(new V3(0, -.13f, 0), new V3(.13f, .30f, .13f), pants, .06f, leg[k]); g.Box(new V3(0, -.30f, .03f), new V3(.13f, .09f, .20f), new Color(.95f, .93f, .88f), .04f, leg[k]); arm[k] = g.Empty(new V3(q * .20f, .32f, 0), hip); g.Box(new V3(q * .02f, -.12f, 0), new V3(.10f, .30f, .11f), shirt, .05f, arm[k]); g.Ball(new V3(q * .02f, -.29f, 0), .11f, Game.C("#f0bf98"), arm[k]); }
        g.Box(new V3(0, .18f, 0), new V3(.36f, .42f, .26f), shirt, .12f, hip); head = g.Empty(new V3(0, .60f, 0), hip); g.Ball(V3.zero, .42f, Game.C("#f0bf98"), head); var h = g.Ball(new V3(0, .045f, -.03f), .455f, hair, head); h.localScale = new V3(.46f, .44f, .44f); if (long_) g.Box(new V3(0, -.10f, -.15f), new V3(.38f, .36f, .16f), hair, .07f, head);
        // 앞머리 아래로 얼굴이 보이게 살색을 한 겹 앞에 둠
        var f = g.Ball(new V3(0, -.035f, .045f), .40f, Game.C("#f3c6a1"), head); f.localScale = new V3(.385f, .33f, .37f); for (int k = -1; k <= 1; k += 2) g.Ball(new V3(k * .075f, -.03f, .222f), .045f, Game.C("#2a1f1c"), head); g.Box(new V3(0, -.10f, .213f), new V3(.05f, .016f, .02f), Game.C("#b5543f"), .006f, head);
        say = g.Empty(new V3(0, 1.22f - .47f / s, 0), r); Put();
    }
    public void Put() { r.position = new V3(p.x, y, p.y); r.rotation = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(0, 0, tilt); }
    // v만큼 걸음. 멈추면 숨만 쉼
    public void Walk(V2 v, float dt, bool move = true)
    {
        float s = v.magnitude; if (move) p += v * dt; if (s > .05f) yaw = Mathf.MoveTowardsAngle(yaw, Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg, 720 * dt); amp = Mathf.MoveTowards(amp, Mathf.Clamp01(s / 2), dt * 6); ph += dt * (4 + s * 3.2f); float a = Mathf.Sin(ph) * 42 * amp;
        leg[0].localRotation = Quaternion.Euler(a, 0, 0); leg[1].localRotation = Quaternion.Euler(-a, 0, 0); arm[0].localRotation = Quaternion.Euler(-a, 0, -8); arm[1].localRotation = Quaternion.Euler(a, 0, 8); body.localPosition = V3.up * (Mathf.Abs(Mathf.Cos(ph)) * .05f * amp + Mathf.Sin(ph * .5f) * .006f); Put();
    }
    public void Pose(float armL, float armR, float legL = 0, float legR = 0, float bend = 0) { arm[0].localRotation = Quaternion.Euler(armL, 0, -10); arm[1].localRotation = Quaternion.Euler(armR, 0, 10); leg[0].localRotation = Quaternion.Euler(legL, 0, 0); leg[1].localRotation = Quaternion.Euler(legR, 0, 0); hip.localRotation = Quaternion.Euler(bend, 0, 0); Put(); }
    // 다리 벌려 올라타기
    public void Ride(float lean) { for (int k = 0; k < 2; k++) { leg[k].localRotation = Quaternion.Euler(-20, 0, k == 0 ? -58 : 58); arm[k].localRotation = Quaternion.Euler(-62, 0, 0); } hip.localRotation = Quaternion.Euler(lean, 0, 0); }
    public void Face(V2 to) { var d = to - p; if (d.sqrMagnitude > .001f) yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; }
}
