using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 떼로 뛰는 놀이의 바탕. 나, 덕배, 동네 친구들이 다 같은 몸(Mom)으로 뛰고, 나는 내 눈으로 봄
// 마우스는 고개랑 손, 얼음일 땐 균형. WASD는 발
public abstract class Tte : Noli
{
    public Acting[] pals; public string[] names; protected override bool Free => phase != "" && phase != "걸어감";
    public class Kid { public Acting a; public FolkAnim f; public string name; public Mom m = new Mom(); public Mom.Nerve nerve = new Mom.Nerve(); public float skill, high, scale, y, clock, hopAt = 1; public Vector2 want, help; public int id, step; public Vector3 home; public Quaternion turn; public AudioSource mouth; public bool set; public float fell, skid, slowPass = 1; public Vector2 vWas, acc; public Pass pass = new Pass(); public bool Busy => pass.t >= 0; }
    public class Pass { public float t = -1, sec, high; public Vector2 from, to; public bool low, clean; public int hops, wall; }      // 넘기랑 빠져나가기. clean은 달리던 채로 딱 맞춰 넘은 것
    protected readonly List<Kid> kid = new List<Kid>(); protected Kid My => kid[0]; protected Kid Deok => kid[1];
    protected static readonly float[] High = { 1.10f, .94f, 1.04f, 1.26f, 1.20f, .84f, 1.42f, 1.0f, 1.30f, .90f };      // 나, 덕배, 현우, 지혜, 보라, 동수, 덕순, 민재, 유나, 철민

    protected static readonly float[] Skills = { .5f, .55f, .30f, .68f, .55f, .62f, .15f, .5f, .6f, .4f };
    protected override void Set()
    {
        for (int i = 0; i < 2 + pals.Length; i++) { var a = i == 0 ? me : i == 1 ? him : pals[i - 2]; var k = new Kid { a = a, f = a.folk, id = i, name = i == 0 ? "나" : i == 1 ? "덕배" : names[i - 2] == "덕순이" ? "덕순" : names[i - 2], high = High[i], scale = a.transform.localScale.x, home = a.transform.position, turn = a.transform.rotation, y = L(a.transform.position).y, skill = Skills[i] }; if (i > 1) { k.mouth = gameObject.AddComponent<AudioSource>(); k.mouth.playOnAwake = false; } else k.mouth = i == 0 ? mouth0 : mouth1; kid.Add(k); }
        foreach (var w in GameObject.Find("막힌 데").GetComponents<BoxCollider>()) { var b = w.bounds; if (b.max.y < .3f || b.size.x > 100) continue; var c = L(b.center); var r = stage.InverseTransformVector(b.extents); walls.Add(new Vector4(c.x, c.z, Mathf.Abs(r.x), Mathf.Abs(r.z))); tall.Add(b.max.y); }
    }
    protected readonly List<Vector4> walls = new List<Vector4>(); protected readonly List<float> tall = new List<float>();      // 가운데 x, z, 반 너비 둘

    // ── 몸 ──
    protected virtual float Girth => .21f;
    protected void Block(Mom m) { foreach (var w in walls) { float dx = m.p.x - w.x, dz = m.p.y - w.y, ox = w.z + Girth - Mathf.Abs(dx), oz = w.w + Girth - Mathf.Abs(dz); if (ox <= 0 || oz <= 0) continue; if (ox < oz) { float s = Mathf.Sign(dx); m.p.x += s * ox; if (m.v.x * s < 0) m.v.x *= -.1f; } else { float s = Mathf.Sign(dz); m.p.y += s * oz; if (m.v.y * s < 0) m.v.y *= -.1f; } } }
    protected bool See(Vector2 a, Vector2 b, float low = .9f) { for (int i = 0; i < walls.Count; i++) { if (tall[i] < low) continue; var w = walls[i]; float t0 = 0, t1 = 1; var d = b - a; bool Cut(float o, float q, float c, float r) { if (Mathf.Abs(q) < 1e-5f) return Mathf.Abs(o - c) < r; float x = (c - r - o) / q, y = (c + r - o) / q; if (x > y) (x, y) = (y, x); t0 = Mathf.Max(t0, x); t1 = Mathf.Min(t1, y); return t0 < t1; } if (Cut(a.x, d.x, w.x, w.z) && Cut(a.y, d.y, w.y, w.w)) return false; } return true; }
    // 애들끼리는 겹치지 않고 살짝 밀림
    protected void Bump(float r = .19f) { for (int i = 0; i < kid.Count; i++) for (int j = i + 1; j < kid.Count; j++) { var a = kid[i].m; var b = kid[j].m; if (kid[i].set || kid[j].set || kid[i].Busy || kid[j].Busy) continue; var d = b.p - a.p; float q = d.magnitude, o = r * 2 - q; if (o <= 0 || q < 1e-4f) continue; d /= q; a.p -= d * o * .5f; b.p += d * o * .5f; float s = Vector2.Dot(a.v - b.v, d); if (s > 0) { a.v -= d * s * .45f; b.v += d * s * .45f; } } }

    protected void Pose(Kid k, float dt, bool frozen = false)
    {
        var m = k.m; var t = k.a.transform; float lx = m.lean.x, lz = m.lean.y; k.f.still = frozen; k.f.speed = frozen ? 0 : m.one ? 0 : m.Speed; k.f.dash = m.one ? 0 : Mathf.InverseLerp(1.9f, 2.7f, m.Speed); k.f.arms = Mathf.MoveTowards(k.f.arms, frozen || m.one ? Mathf.Clamp01(m.Tilt * 1.5f + m.leanV.magnitude * .5f) : 0, dt * 4);
        k.fell = Mathf.MoveTowards(k.fell, m.down ? 1 : 0, dt * (m.down ? 5 : 2)); var q = stage.rotation * Quaternion.Euler(0, 90 - m.yaw * Mathf.Rad2Deg, 0); var ax = stage.TransformDirection(new Vector3(lz, 0, -lx)); float ang = Mathf.Min(ax.magnitude * (third ? 105 : 62), third ? 34 : 24) * (1 - k.fell); if (dt > 0) { k.acc = Vector2.Lerp(k.acc, frozen || m.one || m.down ? Vector2.zero : Vector2.ClampMagnitude((m.v - k.vWas) / dt, 15), 1 - Mathf.Exp(-9 * dt)); k.vWas = m.v; } var lead = stage.TransformDirection(new Vector3(k.acc.y, 0, -k.acc.x)); q = Quaternion.AngleAxis(lead.magnitude * 1.25f, lead.sqrMagnitude > 1e-6f ? lead.normalized : Vector3.up) * q;
        t.SetPositionAndRotation(W(new Vector3(m.p.x, k.y, m.p.y)), Quaternion.AngleAxis(ang, ax.sqrMagnitude > 1e-8f ? ax.normalized : Vector3.up) * q);
        if (m.down && k.a.want < 1) { k.a.Go(Flop, 3.4f, .62f); k.a.Face(2); Snd("kung", .5f * Near(k)); puffs.Dust(m.p, 1, 10); }
    }
    // ── 막힌 것 넘기, 빠져나가기 ── 타이어나 시소는 뛰어넘고, 토관, 뺑뺑이, 미끄럼틀 밑은 숙여서 지나감. 달리던 채로 알맞게 떨어져서 누르면 안 느려짐
    protected int First(Vector2 a, Vector2 b, float g, int skip = -1)
    {
        int best = -1; float bt = 1; var d = b - a; for (int i = 0; i < walls.Count; i++) { if (i == skip) continue; var w = walls[i]; float t0 = 0, t1 = 1; bool Cut(float o, float q, float c, float r) { if (Mathf.Abs(q) < 1e-5f) return Mathf.Abs(o - c) < r; float x = (c - r - o) / q, y = (c + r - o) / q; if (x > y) (x, y) = (y, x); t0 = Mathf.Max(t0, x); t1 = Mathf.Min(t1, y); return t0 < t1; } if (Cut(a.x, d.x, w.x, w.z + g) && Cut(a.y, d.y, w.y, w.w + g) && t0 < bt) { bt = t0; best = i; } } return best;
    }
    protected bool Inside(Vector2 p, float g) { foreach (var w in walls) if (Mathf.Abs(p.x - w.x) < w.z + g && Mathf.Abs(p.y - w.y) < w.w + g) return true; return false; }
    protected bool CanPass(Vector2 p, Vector2 dir, out Pass ps, float far = .80f)
    {
        ps = null; float bg = 9; for (int i = 0; i < walls.Count; i++)
        {
            var w = walls[i]; if (w.z > 5 || w.w > 5) continue; float dx = p.x - w.x, dy = p.y - w.y, ox = Mathf.Abs(dx) - w.z, oy = Mathf.Abs(dy) - w.w; bool alongX = ox > oy; float gap = alongX ? ox : oy; if (gap > far || gap > bg || Mathf.Min(ox, oy) > .12f) continue; float thick = 2 * (alongX ? w.z : w.w); if (thick > 2.6f || thick < .2f || Mathf.Max(w.z, w.w) < .4f) continue; bool low = tall[i] < .85f; if (!low && tall[i] < 1.3f && alongX != w.z > w.w) continue;
            var n = alongX ? new Vector2(-Mathf.Sign(dx), 0) : new Vector2(0, -Mathf.Sign(dy)); if (Vector2.Dot(dir, n) < .45f) continue; float side = Mathf.Clamp(alongX ? dy : dx, -(alongX ? w.w : w.z) + .15f, (alongX ? w.w : w.z) - .15f); if (!low && tall[i] < 1.3f) side = 0; var to = alongX ? new Vector2(w.x + n.x * (w.z + .30f), w.y + side) : new Vector2(w.x + side, w.y + n.y * (w.w + .30f)); if (Inside(to, .18f)) continue; bg = gap; float len = (to - p).magnitude; ps = new Pass { from = p, to = to, low = low, high = low ? tall[i] * .62f + .12f : 0, hops = low ? Mathf.Max(1, Mathf.RoundToInt((thick + .3f) / 1.0f)) : 0, wall = i, clean = gap > .16f, sec = len };
        }
        return ps != null;
    }
    protected bool Leap_(Kid k, Vector2 dir) { if (k.Busy || k.m.down || !CanPass(k.m.p, dir, out var ps)) return false; float s = k.m.Speed; ps.clean &= s > 2.7f; float len = ps.sec; ps.sec = (ps.low ? len / (ps.clean ? Mathf.Max(3.5f, s) : 2.2f) : len / (ps.clean ? 2.9f : 2.0f)) * k.slowPass + (ps.clean ? .03f : .13f); ps.t = 0; k.pass = ps; Snd(ps.low ? "hwak" : "sarak", .5f * Near(k), ps.low ? .8f : .9f); if (ps.low) puffs.Dust(k.m.p, .4f, 5); if (k.id == 0) Rumble(.3f, .06f); return true; }
    bool Passing(Kid k, float dt)
    {
        var s = k.pass; if (s.t < 0) return false; s.t += dt / s.sec; float u = Mathf.Clamp01(s.t); var d = s.to - s.from; k.m.p = Vector2.Lerp(s.from, s.to, u); k.m.v = d / s.sec; k.m.lean = k.m.leanV = Vector2.zero; Aim(k.m, d, dt, 18);
        if (s.low) { float a = Mathf.Abs(Mathf.Sin(u * s.hops * Mathf.PI)); k.f.hop = a * s.high; k.f.fold[0] = a * .85f; k.f.fold[1] = a * .55f; var w = walls[s.wall]; if (s.hops == 1) { k.a.reach = W(new Vector3((s.from.x + s.to.x) / 2, tall[s.wall], (s.from.y + s.to.y) / 2)) + stage.TransformDirection(F3(new Vector2(d.y, -d.x).normalized)) * .22f; k.a.reachW = Mathf.Sin(u * Mathf.PI); } }
        else { k.f.crouch = Mathf.Lerp(k.f.crouch, .42f, 1 - Mathf.Exp(-16 * dt)); }
        if (s.t >= 1) { s.t = -1; k.f.hop = 0; k.f.fold[0] = k.f.fold[1] = 0; k.a.reachW = 0; if (s.low) { Snd("step", .6f * Near(k), .8f); puffs.Dust(k.m.p, .5f, 7); if (k.id == 0) cam.Shake(.10f); } if (!s.clean) k.m.v *= .55f; }
        return true;
    }
    // 발로 뛰기. 달리다 확 돌면 발을 박고 미끄러졌다가 튀어 나감
    protected void Drive(Kid k, float dt, float push)
    {
        if (Passing(k, dt)) return; var m = k.m; float s = m.Speed; k.skid -= dt; if (s > 2.8f && k.want.sqrMagnitude > 1 && Vector2.Dot(k.want.normalized, m.v / s) < -.2f && k.skid < -.35f) { k.skid = .13f; Snd("sabak", .55f * Near(k), .8f); puffs.Dust(m.p + m.v * .06f, .55f, 7); }
        m.push = k.skid > -.2f && k.skid < 0 ? push * 1.35f : push; m.grip = push * 1.2f; m.Step(dt, k.skid > 0 ? Vector2.zero : k.want, Vector2.zero); m.lean *= Mathf.Exp(-5 * dt); if (m.down) Up(k); Block(m);
    }
    // 돌아가는 길. 막은 것의 모서리 가운데 덜 도는 쪽으로. side를 주면 그쪽으로만 돎
    protected Vector2 Route(Vector2 p, Vector2 to, int side = 0)
    {
        int w = First(p, to, .14f); var d = to - p; if (w < 0) return d.sqrMagnitude < 1e-4f ? Vector2.zero : d.normalized; var q = walls[w]; float best = 99; var at = to; for (int i = 0; i < 4; i++) { var c = new Vector2(q.x + (i % 2 == 0 ? 1 : -1) * (q.z + .40f), q.y + (i < 2 ? 1 : -1) * (q.w + .40f)); var e = c - p; if (e.magnitude < .16f || First(p, c, .14f) == w || Inside(c, .10f)) continue; float s = d.x * e.y - d.y * e.x, cost = e.magnitude + (to - c).magnitude + (First(c, to, .14f) == w ? 1.2f : 0) + (side != 0 && s * side < 0 ? 5 : 0); if (cost < best) { best = cost; at = c; } } return (at - p).normalized;
    }

    // 엉덩방아
    protected static readonly Acting.Pose Flop = new Acting.Pose().Hip(0, -.44f, -.10f, -16).Back(10, 0, 0, 12, 0, 0).Head(-6).Hand(.26f, .10f, -.16f, -.26f, .10f, -.16f).Elbow(.6f, .6f, .9f, .9f).Foot(.07f, .02f, .30f, -.07f, .02f, .30f).Tip(-18, -18, 14, -14);
    protected static readonly Acting.Pose Hide_ = new Acting.Pose().Hip(0, -.035f, .03f, 9).Back(8, 0, 0, 9, 0, 0).Head(12).Hand(.075f, .985f, .235f, -.075f, .985f, .235f).Elbow(1.8f, 1.8f, .2f, .2f).Foot(.03f, 0, -.03f, -.03f, 0, .03f).Tip(0, 0, 8, -8);      // 나무에 팔 대고 눈 가림
    protected float Near(Kid k) => k.id == 0 ? 1 : Mathf.Clamp01(1.25f - (k.m.p - My.m.p).magnitude / 11);
    protected void Up(Kid k) { k.m.down = false; k.m.lean = k.m.leanV = Vector2.zero; k.a.Off(); k.a.Face(0); }

    // 모래에 그은 금. 가운데는 파이고 양옆으로 모래가 밀림
    public Material grooveMat, ridgeMat;
    protected Mesh Strip(Vector2[] P, float off, float w, float y, int seed) { var v = new List<Vector3>(); var t = new List<int>(); float s = 0; for (int i = 0; i < P.Length; i++) { var d = (P[Mathf.Min(i + 1, P.Length - 1)] - P[Mathf.Max(i - 1, 0)]).normalized; var n = new Vector2(-d.y, d.x); if (i > 0) s += (P[i] - P[i - 1]).magnitude; float j = Mathf.PerlinNoise(s * 2.3f, seed) - .5f, ww = w * (.75f + .5f * Mathf.PerlinNoise(s * 5, seed + 9)); var c = P[i] + n * (off + j * .035f); v.Add(new Vector3(c.x - n.x * ww, y, c.y - n.y * ww)); v.Add(new Vector3(c.x + n.x * ww, y, c.y + n.y * ww)); if (i > 0) { int k = i * 2; t.AddRange(new[] { k - 2, k - 1, k, k - 1, k + 1, k, k, k - 1, k - 2, k, k + 1, k - 1 }); } } var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.SetNormals(v.Select(_ => Vector3.up).ToList()); return m; }
    protected static Vector2[] Fine(Vector2[] p) { var o = new List<Vector2>(); for (int i = 0; i + 1 < p.Length; i++) { int n = Mathf.Max(1, Mathf.CeilToInt((p[i + 1] - p[i]).magnitude / .10f)); for (int k = 0; k < n; k++) o.Add(Vector2.Lerp(p[i], p[i + 1], k / (float)n)); } o.Add(p[p.Length - 1]); return o.ToArray(); }
    protected MeshFilter Groove(GameObject o, Vector2[] P, int k, int seed) { var mf = o.AddComponent<MeshFilter>(); mf.sharedMesh = Strip(P, k == 0 ? 0 : k == 1 ? .040f : -.040f, k == 0 ? .030f : .014f, k == 0 ? .006f : .010f, seed * 7 + k); var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = k == 0 ? grooveMat : ridgeMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return mf; }
    protected readonly List<GameObject> marks_ = new List<GameObject>(); protected void Scratch(params Vector2[] p) { var P = Fine(p); for (int k = 0; k < 3; k++) { var o = new GameObject("금"); o.transform.SetParent(stage, false); Groove(o, P, k, marks_.Count); marks_.Add(o); } }
    // 놀이터를 넓게 쓰니까 다른 놀이 물건은 잠깐 치움
    readonly List<GameObject> away = new List<GameObject>(); void Tidy(bool on) { if (on) foreach (var n in FindObjectsByType<Noli>(FindObjectsSortMode.None)) { if (n != this && !(n is Tte)) { n.gameObject.SetActive(false); away.Add(n.gameObject); } } else { foreach (var g in away) if (g) g.SetActive(true); away.Clear(); } }

    // ── 말 ── 말풍선은 한꺼번에 하나. 소리는 겹쳐도 됨
    protected void Tell(Kid k, params string[] s) { var t = Fresh(s); talk.Tell(k.a.Head, t, k.id == 0, true); Voice.Say(k.mouth, t, k.high, .32f * Mathf.Max(.35f, Near(k))); }
    // 성격표대로(Malssi). Malhae는 말풍선, Oechyeo는 소리만. 할 말이 없거나 방금 누가 말했으면 안 함. sure면 꼭 함
    float malT_; protected bool Malhae(Kid k, string when, bool sure = false, string nugu = null) { if (!sure && Real.Now < malT_) return false; var t = Malssi.Neo(Malssi.Get(k.name, when, Nori_), nugu); if (t == "") return false; malT_ = Real.Now + 1.6f + t.Length * .05f; Tell(k, t); return true; } protected void Oechyeo(Kid k, string when) { var t = Malssi.Get(k.name, when, Nori_); if (t != "") Shout(k, t); }
    // 끝나고. 애마다 제 몸짓으로 좋아하거나 시무룩하고, 이긴 쪽에서 하나 진 쪽에서 하나 말함. says는 이 놀이에서만 하는 덕배 말
    protected void Igijim(System.Func<Kid, bool> glad) { foreach (var k in kid) { bool up = glad(k); k.set = true; k.a.Off(); k.a.Face(up ? 2 : 4); NolSeong.Kkeut(k.a, up, k.id * .23f); } }
    protected virtual bool Ttwin(Kid k) => true;      // 구경만 한 애는 이겼다 졌다 말을 안 함
    protected IEnumerator Kkeutmal(System.Func<Kid, bool> glad, string[] says, float first = .8f)
    {
        yield return new WaitForSeconds(first); for (int i = 0; i < 2; i++) { Kid who = null; float hi = 0; foreach (var k in kid) { if (glad(k) != (i == 0) || !Ttwin(k)) continue; float r = Random.value * (k == Deok ? 1.6f : k == My ? story ? -1 : .8f : 1); if (r > hi) { hi = r; who = k; } } if (who == null) continue; var l = new List<string>(Malssi.All(who.name, i == 0 ? "이김" : "짐", Nori_)); if (who == Deok && says != null) l.AddRange(says); if (l.Count == 0) continue; Tell(who, l.ToArray()); yield return new WaitForSeconds(1.45f); }
    }
    protected void Shout(Kid k, params string[] s) => Voice.Say(k.mouth, s[Random.Range(0, s.Length)], k.high, .30f * Mathf.Max(.3f, Near(k)));

    // 쇠 골대(blender/nol.py). 카메라가 골대 뒤로 가면 가로대가 화면을 자르니 그 앞에서 멈춤
    static readonly Vector3[] Goal_ = { new Vector3(-11.6f, 0, 3.1f), new Vector3(-11.6f, 2, 3.1f), new Vector3(-11.6f, 2, 6.1f), new Vector3(-11.6f, 0, 6.1f) };
    bool Bar(Vector3 p) { if (gameObject.scene.name != "Nol") return false; p = W(p); for (int i = 0; i < 3; i++) { var a = Goal_[i]; var d = Goal_[i + 1] - a; if ((p - a - d * Mathf.Clamp01(Vector3.Dot(p - a, d) / d.sqrMagnitude)).magnitude < .30f) return true; } return false; }

    // ── 등 뒤 시점 ── 바짝 붙어서 따라감. 내 발, 바닥 금, 뒤쫓는 애가 다 보임. V로 내 눈이랑 바꿈
    public static bool third = true; bool shown; Vector2 side_; float fovNow = 66; float far_ = 2, lift_; Vector3 camP, camD; readonly int[] used = { -9, -9 }; protected float close = 1; protected readonly List<Vector3> posts = new List<Vector3>();      // close는 얼마나 바짝. 1이 보통
    protected virtual float Shoulder_ => .26f;      // 카메라가 어깨 옆으로 비킨 만큼
    protected virtual Vector3 Behind => new Vector3(2.05f, 1.02f, -.20f);      // 떨어진 만큼, 보는 높이, 내려다보는 각도
    protected Vector3 AimFrom => third ? camP : EyeAt; protected Vector3 AimDir => third ? camD : Sight; protected Vector2 Front => third ? My.m.Fore : Ahead;
    protected new void Eye(bool on)
    {
        if (!on) { son.ghost = left.ghost = null; foreach (var k in kid) Veil(k, false); base.Eye(false); return; } base.Eye(true); shown = third; if (!third) { son.ghost = left.ghost = null; foreach (var k in kid) Veil(k, false); return; }
        foreach (var r in me.GetComponentsInChildren<SkinnedMeshRenderer>()) r.enabled = true; cam.GetComponent<Camera>().nearClipPlane = .06f; son.Hide(); left.Hide(); son.ghost = p => Ghost(0, p); left.ghost = p => Ghost(1, p); far_ = 2; cam.Cut();
    }
    void Swap() { third = !third; fp = false; Eye(true); }
    void Ghost(int i, Vector3 p) { used[i] = Time.frameCount; p -= Vector3.up * .14f; if (i == 0) { My.a.reach = p; My.a.reachW = Mathf.MoveTowards(My.a.reachW, 1, Time.deltaTime * 14); } else { My.a.reach2 = p; My.a.reachW2 = Mathf.MoveTowards(My.a.reachW2, 1, Time.deltaTime * 14); } }
    readonly Dictionary<int, Renderer[]> skins = new Dictionary<int, Renderer[]>(); readonly bool[] veiled = new bool[12]; void Veil(Kid k, bool h) { if (veiled[k.id] == h) return; veiled[k.id] = h; if (!skins.TryGetValue(k.id, out var s)) skins[k.id] = s = k.a.GetComponentsInChildren<Renderer>(true); foreach (var r in s) if (r) r.forceRenderingOff = h; }
    void Chase_(float fov)
    {
        float dt = Time.deltaTime; var m = My.m; var b = Behind; for (int i = 0; i < 2; i++) if (used[i] >= 0 && Time.frameCount - used[i] > 1) { float w = Mathf.MoveTowards(i == 0 ? My.a.reachW : My.a.reachW2, 0, dt * 7); if (i == 0) My.a.reachW = w; else My.a.reachW2 = w; if (w <= 0) used[i] = -9; }
        fovNow = Mathf.Lerp(fovNow, fov, 1 - Mathf.Exp(-9 * dt)); fov = fovNow; float pit = Mathf.Clamp(b.z + lookP * .75f, -1.05f, .35f), want = b.x * close * wide * (1 + My.f.dash * .10f); Peek(dt); wideNow = Mathf.Lerp(wideNow, wide, 1 - Mathf.Exp(-3 * dt)); want *= wideNow / wide; var ah = Spin_(Ahead); var ri = Spin_(Right_); var dir = F3(ah) * Mathf.Cos(pit) + Vector3.up * Mathf.Sin(pit); lift_ = Mathf.Lerp(lift_, My.f.crouch * .6f + (m.down ? .35f : 0), 1 - Mathf.Exp(-8 * dt)); side_ = Vector2.Lerp(side_, m.p, 1 - Mathf.Exp(-22 * dt)); if ((side_ - m.p).magnitude > 1.2f) side_ = m.p;
        var piv = new Vector3(side_.x, b.y - lift_ + My.a.hop * .35f, side_.y) + F3(ri) * Shoulder_ * Mathf.Min(1, close); float free = want; for (float d = .3f; d < want; d += .08f) { var p = piv - dir * d; bool hit = p.y < .12f; for (int i = 0; i < walls.Count && !hit; i++) { var w = walls[i]; if (tall[i] > 1.3f && w.z < 5 && w.w < 5) continue; hit = (w.z > 5 || w.w > 5 ? 1.0f : tall[i]) > p.y - .05f && Mathf.Abs(p.x - w.x) < w.z + .10f && Mathf.Abs(p.z - w.y) < w.w + .10f; } foreach (var o in posts) hit |= new Vector2(p.x - o.x, p.z - o.y).magnitude < o.z; hit |= Bar(p); if (hit) { free = d - .08f; break; } }
        far_ = Mathf.Lerp(far_, Mathf.Max(.45f, free), 1 - Mathf.Exp(-(free < far_ ? 20 : 4) * dt)); camP = piv - dir * far_; camD = dir; cam.roll = Mathf.Lerp(cam.roll, -Vector2.Dot(m.v, Right_) * .45f, 1 - Mathf.Exp(-8 * dt)); cam.clear = true; cam.To(camP, camP + dir * 3, fov - 6 + My.f.dash * 6, 0, .12f);
        Veil(My, far_ < (veiled[0] ? .85f : .70f)); foreach (var k in kid) if (k.id > 0) { var d = new Vector3(k.m.p.x, .85f, k.m.p.y) - camP; float z = Vector3.Dot(d, dir), o = (d - dir * z).magnitude; Veil(k, z > -.3f && z < (veiled[k.id] ? .98f : .85f) && o < 1.1f && z < far_ - .25f); }
    }
    // Q나 오른쪽 단추를 누르고 있는 동안만 뒤를 봄. 발은 그대로 앞으로 뜀
    protected virtual bool OreunDwi => true;
    float peek, wideNow = 1; protected float wide = 1; protected bool Behind_ => peek > 1.6f; void Peek(float dt) { var kb = Pad.Kb; var ms = Pad.Ms; bool b = kb != null && kb.qKey.isPressed || OreunDwi && ms != null && ms.rightButton.isPressed; peek = Mathf.MoveTowards(peek, b ? Mathf.PI : 0, dt * 16); }
    Vector2 Spin_(Vector2 d) { float c = Mathf.Cos(peek), s = Mathf.Sin(peek); return new Vector2(d.x * c - d.y * s, d.x * s + d.y * c); }
    // 내 몸이 보는 쪽. 등 뒤 시점에서는 가는 쪽으로 몸을 돌림
    protected void Face_(float dt, bool lockOn = false) { if (!third) { My.m.yaw = -lookY; return; } var k = My.want; Aim(My.m, !lockOn && k.sqrMagnitude > .2f ? k : lockOn || Pad.Hit ? Ahead : Vector2.zero, dt, 13); }

    // ── 내 눈 ── look은 고개(옆, 위아래). 뛰면 출렁이고 기울면 화면도 같이 기움
    protected float lookY, lookP; protected Vector2 stroke; float bob, bobV, pant; protected float heart; protected virtual float Tall => 1.12f;
    protected void Turn_(float k = 1) { lookY += stroke.x * 2.6f * k; lookP = Mathf.Clamp(lookP + stroke.y * 2.2f * k, -1.0f, .8f); }      // 왼손 좌표라 오른쪽이 +
    protected Vector2 Ahead => new Vector2(Mathf.Cos(lookY), -Mathf.Sin(lookY)); protected Vector2 Right_ => new Vector2(-Mathf.Sin(lookY), -Mathf.Cos(lookY));
    protected Vector3 EyeAt { get { var m = My.m; float ph = My.f.phase, r = My.f.dash; return new Vector3(m.p.x + m.lean.x * .9f, Tall - (m.down ? .62f * My.fell : 0) - My.f.crouch * .5f + Mathf.Sin(ph * 2) * (.010f + .022f * r) * Mathf.Min(1, m.Speed / 1.5f) + My.a.hop * .8f, m.p.y + m.lean.y * .9f) + F3(Right_) * Mathf.Sin(ph) * .012f * Mathf.Min(1, m.Speed); } }
    protected static Vector3 F3(Vector2 d) => new Vector3(d.x, 0, d.y); protected static Vector2 F2(Vector3 d) => new Vector2(d.x, d.z);
    protected Vector3 Sight => F3(Ahead) * Mathf.Cos(lookP) + Vector3.up * Mathf.Sin(lookP);
    protected void MyEye(float fov = 66)
    {
        var kb = Pad.Kb; if (kb != null && kb.vKey.wasPressedThisFrame) Swap(); if (shown != third) { fp = false; Eye(true); } if (third) { Chase_(fov); return; } var m = My.m; float side = Vector2.Dot(m.lean, Right_), fore = Vector2.Dot(m.lean, Ahead); cam.roll = Mathf.Lerp(cam.roll, -side * 95 - Vector2.Dot(m.v, Right_) * .8f, 1 - Mathf.Exp(-14 * Time.deltaTime)); cam.clear = true; var e = EyeAt; var s = F3(Ahead) * Mathf.Cos(lookP - fore * 1.3f) + Vector3.up * Mathf.Sin(lookP - fore * 1.3f); cam.To(e, e + s * 2, fov + My.f.dash * 5, 0, .15f);
    }
    // 뛸 때 두 손이 번갈아 나옴. 얼음이면 벌려서 버팀
    protected void Hands(float dt, bool frozen, float reach = 0)
    {
        if (third) { if (reach > .5f) son.Palm(W(EyeAt + F3(Front) * .42f - Vector3.up * .10f), Vector3.up, Vector3.up, Son.Flat); return; }
        var e = EyeAt; var f = F3(Ahead); var r = F3(Right_); float ph = My.f.phase, go = Mathf.Clamp01(My.m.Speed / 2.4f) * (frozen ? 0 : 1); bob = Mathf.SmoothDamp(bob, frozen ? 1 : 0, ref bobV, .10f); var up = Vector3.up;
        if (go < .12f && bob < .05f && reach < .01f) { son.Hide(); left.Hide(); return; } float tilt = Vector2.Dot(My.m.lean, Right_) / Mom.Fall;
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? 1 : -1, w = Mathf.Cos(ph) * s; var h = i == 0 ? son : left; var run = e + f * (.34f + .13f * w) + r * s * (.17f - .05f * Mathf.Max(0, w)) - up * (.33f - .13f * Mathf.Max(0, w) + .22f * (1 - go)); var bal = e + f * .36f + r * s * (.30f + .02f * tilt) - up * (.20f - .16f * tilt * s) + new Vector3(Mathf.PerlinNoise(Time.time * 9, i) - .5f, Mathf.PerlinNoise(i, Time.time * 9) - .5f, 0) * .025f; var at = Vector3.Lerp(run, bal, bob); float q = i == 0 ? reach : 0; at = Vector3.Lerp(at, e + f * .50f + r * .05f - up * .13f, q);
            var fing = Vector3.Lerp((f + up * (.5f + .7f * Mathf.Max(0, w)) - r * s * .15f).normalized, (f * .8f + r * s * .75f + up * .1f).normalized, bob); var back = Vector3.Lerp((r * s + up * .2f).normalized, up, bob); fing = Vector3.Slerp(fing, (f + up * .35f).normalized, q); back = Vector3.Slerp(back, up, q); h.Palm(W(at), stage.TransformDirection(fing), stage.TransformDirection(back), Son.Pose.Mix(Son.Fist, Son.Flat, Mathf.Max(bob, q)));
        }
    }
    [System.NonSerialized] public bool kW, kA, kS, kD, kSpace, kR, kQ, kE;      // 시험 손이 누를 자판
    protected void Press(Vector2 to) { float x = Vector2.Dot(to, Right_), y = Vector2.Dot(to, Ahead); kW = y > .25f; kS = y < -.25f; kD = x > .25f; kA = x < -.25f; }
    protected bool Swipe(float fast = 1.1f) => stroke.magnitude / Mathf.Max(Time.deltaTime, .004f) > fast;      // 마우스를 휙
    protected Vector2 Keys(float fast) { var k = Pad.Move; return Vector2.ClampMagnitude(Ahead * k.y + Right_ * k.x * .85f, 1) * fast; }
    protected void Pant(float dt) { heart -= dt; }
    protected override void Keep() { }
    protected override void Wipe() { son.ghost = left.ghost = null; foreach (var k in kid) Veil(k, false); close = wide = 1; peek = 0; Tidy(false); foreach (var g in marks_) if (g) Destroy(g); marks_.Clear(); cam.roll = 0; cam.clear = false; son.Hide(); left.Hide(); foreach (var k in kid) { k.f.still = false; k.f.dash = k.f.arms = k.f.crouch = k.f.speed = 0; k.f.fold[0] = k.f.fold[1] = 0; k.f.look = null; k.f.lookWide = 100; k.f.hop = k.f.lean = 0; k.pass.t = -1; k.a.hop = 0; k.m.Stand(k.m.p, k.m.yaw); k.a.Off(); k.a.Face(0); if (k.id > 0) { k.a.transform.SetPositionAndRotation(k.home, k.turn); } else { var p = W(new Vector3(k.m.p.x, k.y, k.m.p.y)); k.a.transform.SetPositionAndRotation(p, Quaternion.Euler(0, k.a.transform.eulerAngles.y, 0)); } } foot[1] = L(Deok.home); }
    protected override IEnumerator Match() { Tidy(false); Tidy(true); foreach (var k in kid) { var p = L(k.a.transform.position); k.m.Stand(new Vector2(p.x, p.z), YawOf(k.a.transform)); k.a.Off(); k.fell = 0; } yield return Rounds(); }
    protected abstract IEnumerator Rounds();
    protected float YawOf(Transform t) { var d = stage.InverseTransformDirection(t.forward); return Mathf.Atan2(d.z, d.x); }
    protected static void Aim(Mom m, Vector2 d, float dt, float rate = 9) { if (d.sqrMagnitude > .01f) m.yaw += Mathf.Clamp(Mathf.DeltaAngle(m.yaw * Mathf.Rad2Deg, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad, -rate * dt, rate * dt); }
    protected static Vector2 Go(Mom m, Vector2 to, float top, float slow = .5f) { var d = to - m.p; float q = d.magnitude; return q < .04f ? Vector2.zero : d / q * Mathf.Min(top, q / slow * 1.4f + .15f); }

    // 다 같이 어디로 모이기
    protected IEnumerator Gather(System.Func<Kid, Vector2> spot, System.Func<Kid, float> yaw, float top = 3.2f, float max = 7)
    {
        for (float t = 0; t < max; t += Time.deltaTime) { float dt = Time.deltaTime; bool all = true; stroke = Pad.Stroke(); foreach (var k in kid) { var to = spot(k); bool near = (to - k.m.p).magnitude < .10f; if (!near) all = false; k.m.Step(dt, near ? Vector2.zero : Go(k.m, to, top * (.85f + .05f * k.id)), Vector2.zero); k.m.lean *= .8f; k.m.leanV *= .8f; if (near) { float d = Mathf.DeltaAngle(k.m.yaw * Mathf.Rad2Deg, yaw(k)); k.m.yaw += Mathf.Clamp(d, -500 * dt, 500 * dt) * Mathf.Deg2Rad; if (Mathf.Abs(d) > 4) all = false; } else Aim(k.m, k.m.v, dt); Block(k.m); Pose(k, dt); } Bump(.16f); After_(dt); if (all) break; yield return null; }
    }
    protected virtual void After_(float dt) { }
}
