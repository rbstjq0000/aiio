using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 추억의 물건이랑 놀이기구 바탕. 장면에 미리 안 넣어 두고, 장면이 열릴 때 Chueok.Set이 놓음. 자리는 블렌더 좌표(V가 바꿔 줌)
// 하나 더 만들려면: Ch를 물려받아 Do()를 쓰고, 장면별 놓는 함수(ChNol.Lay 같은 것)에서 Put<T>()
public abstract class Ch : Thing
{
    public Vector3 stand; public float high = .4f, face = 999; public Vector3[] via = new Vector3[0]; public bool off;
    protected Toucher t; protected Acting me; protected FolkAnim b; protected bool mine; protected static float dt => Time.deltaTime; protected static bool Robot => Meok.robot; protected Transform T => t.transform; protected float H = .5f;
    public static Vector3 V(float x, float y, float z = 0) => new Vector3(-x, z, -y);
    public float Face { get { if (face < 900) return face; var d = transform.position - stand; return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; } }
    public override Vector3 Mark => transform.position + Vector3.up * high;
    public override float Far(Vector3 who) { if (off) return 99; var d = who - stand; d.y = 0; return d.magnitude; }
    public static A Put<A>(string word, Vector3 at, Vector3 stand, float near = .75f, float high = .4f) where A : Ch { var o = new GameObject(word).AddComponent<A>(); o.transform.position = at; var d = stand - at; d.y = 0; if (d.sqrMagnitude > 1e-4f) o.transform.rotation = Quaternion.LookRotation(d); o.word = word; o.stand = stand; o.near = near; o.high = high; Chueok.list.Add(o); return o; }

    protected virtual bool Walks => true; protected virtual bool Wide => false; protected abstract IEnumerator Do();      // Wide면 카메라가 기구에 안 걸림
    public override IEnumerator Use(Toucher t)
    {
        this.t = t; b = t.body; me = Pocket.one && Pocket.one.me ? Pocket.one.me : t.GetComponent<Acting>(); var back = me.Keep(); mine = true; t.cam.ghost = t.cam.tilt = Wide; if (Walks) yield return t.Go(stand, Face, via); if (H == .5f) foreach (var q in b.GetComponentsInChildren<Transform>()) if (q.name == "Hips") H = Mathf.Clamp(q.position.y - T.position.y, .4f, .7f);
        yield return Do(); mine = false; t.cam.ghost = t.cam.tilt = false; if (me.GetComponent<Mulli>()) M.Stop(); me.shrug = 0; t.talk.Hint(); back(); me.hop = 0; me.quick = 4; me.shake = 0; b.arms = b.crouch = b.dash = b.sit = b.kick = b.lean = 0; b.fold[0] = b.fold[1] = 0; b.still = false; b.grip[0].w = b.grip[1].w = 0; t.cam.shooting = false; t.talk.low = false; if (t.cam.roll != 0 && !Dizz.On_) t.cam.roll = 0; Upright();
    }
    protected Mulli M => Mulli.Of(me);
    protected void Upright() { T.rotation = Quaternion.Euler(0, T.eulerAngles.y, 0); }

    // ── 자주 쓰는 짓 ──
    protected void Say(params string[] s) => t.Me(s); protected void Snd(string n, float v = 1, float p = 1) { if (t) Sfx.Play(t.ear, n, v, p); } protected void Snd(AudioClip c, float v = 1, float p = 1) { if (t) Sfx.Play(t.ear, c, v, p); } protected static WaitForSeconds W(float s) => new WaitForSeconds(s); protected static float R(float a, float b) => UnityEngine.Random.Range(a, b);
    // 손이랑 얼굴이 같이 보이게 옆에서 봄. side는 오른쪽(+) 왼쪽(-) 거리. 그쪽이 막혀 있으면 반대쪽
    protected void Shot(Vector3 at, float side, float front, float up, float fov)
    {
        Vector3 P(float s) => at + T.right * side * s + T.forward * front + Vector3.up * up; bool Clear(Vector3 p) => !Physics.Linecast(at, p, ~(1 << 2), QueryTriggerInteraction.Ignore); var q = P(1); if (!Clear(q) && Clear(P(-1))) q = P(-1); t.cam.shot = new Pose(q, Quaternion.LookRotation(at - q)); t.cam.shotFov = fov; t.cam.shooting = true; t.talk.low = true;
    }
    // 바닥에 있는 걸 만지려고 바짝 다가가 무릎 꿇고 엎드림
    protected IEnumerator Squat_(Vector3 at, float gap) { var p0 = T.position; var p1 = at - T.forward * gap; p1.y = p0.y; b.speed = .8f; yield return Over(.22f, u => T.position = Vector3.Lerp(p0, p1, u)); b.speed = 0; me.Go(Stoop, 4); }
    static readonly Acting.Pose Stoop = new Acting.Pose().Hip(0, -.315f, .02f, 34).Back(18, 0, 0, 14, 0, 0).Head(-6).Hand(.12f, .22f, .34f, -.10f, .16f, .34f).Elbow(1.3f, 1.3f, .2f, .2f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78);
    protected void Unshot() { t.cam.shooting = false; t.talk.low = false; }
    // 마우스 움직임을 지금 화면에서 본 대로 바닥 방향으로 바꿔 줌
    protected Vector3 Flat(Vector2 d) { var c = t.cam.shooting ? t.cam.shot.rotation : t.cam.transform.rotation; var r = c * Vector3.right; r.y = 0; var f = c * Vector3.forward; f.y = 0; return r.normalized * d.x + f.normalized * d.y; }
    // 손이 at에 있을 때, 면 n을 따라 얼마나 가야 화면에서 마우스 간 만큼인지. 만지는 놀이는 다 이걸로 손을 움직임(Ttara 참고)
    protected Vector3 Drag(Vector3 at, Vector3 n, float gain = 1) { var c = t.cam; bool s = c.shooting; return Ttara.On(s ? c.shot.position : c.transform.position, s ? c.shot.rotation : c.transform.rotation, s ? c.shotFov : 60, at, n, Pad.Stroke(), gain); }
    protected float Pull(Vector3 at, Vector3 dir, float gain = 1) { var c = t.cam; bool s = c.shooting; return Ttara.Along(s ? c.shot.position : c.transform.position, s ? c.shot.rotation : c.transform.rotation, s ? c.shotFov : 60, at, dir, Pad.Stroke(), gain); }
    protected static Vector2 Two_(Vector3 d, Vector3 ax, Vector3 ay) => new Vector2(Vector3.Dot(d, ax), Vector3.Dot(d, ay));
    protected IEnumerator Spin(float deg, float s = .35f) { float a = T.eulerAngles.y; yield return Over(s, u => T.rotation = Quaternion.Euler(0, a + deg * Ease(u), 0)); }
    protected IEnumerator Hand(Vector3 at, float s = .3f) { var a = me.Palm; yield return Over(s, u => { me.reach = Vector3.Lerp(a, at, Ease(u)); me.reachW = Ease(Mathf.Min(1, u * 2)); }); }
    protected IEnumerator Drop(float s = .25f) { float k = me.reachW, k2 = me.reachW2; yield return Over(s, u => { me.reachW = k * (1 - Ease(u)); me.reachW2 = k2 * (1 - Ease(u)); }); }
    protected void Grab(Vector3 r, Vector3 l, float w = 1) { me.reach = r; me.reach2 = l; me.reachW = me.reachW2 = w; }
    protected bool Out(float s, float robot, float least = .4f) => s > least && (Pad.Use || Pad.Back) || Robot && s > robot;
    protected IEnumerator Until(float least = .4f, Action each = null) { float s = 0; bool free = false; while (true) { yield return null; s += dt; each?.Invoke(); free |= Pad.Move.sqrMagnitude < .1f; if (s > least && (Pad.Use || Pad.Back || free && Pad.Move.sqrMagnitude > .3f) || Robot && s > least + 1.6f) yield break; } }
    protected static Transform Chu(string n, Transform up = null, float k = 1) => Stuff.One.Make(n, up, k);
    protected static Transform Lump(Color32 c, Vector3 size, bool rod = false, float smooth = .4f, Transform up = null) { var g = new GameObject("덩이").transform; g.SetParent(up, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = rod ? Stuff.One.Rod : Stuff.One.Ball; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(c, smooth); g.localScale = size; return g; }
    protected static void Wall(Vector3 at, Vector3 size, float yaw = 0) { var g = new GameObject("막힘"); g.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0)); g.AddComponent<BoxCollider>().size = size; }
    protected AudioSource Loop(AudioClip c, float vol = 0) { var a = gameObject.AddComponent<AudioSource>(); a.clip = c; a.loop = true; a.volume = vol; a.spatialBlend = .8f; a.minDistance = 1.2f; a.maxDistance = 14; a.rolloffMode = AudioRolloffMode.Linear; a.playOnAwake = false; return a; }
    protected static Transform Head(FolkAnim f) { foreach (var q in f.GetComponentsInChildren<Transform>()) if (q.name == "Head") return q; return f.transform; }
    protected void Tell(FolkAnim f, params string[] s) => t.talk.Tell(Head(f), s[UnityEngine.Random.Range(0, s.Length)], false, true);
    // 손에 든 것. 손바닥에 붙여 줌
    protected void Stick(Transform q, Vector3 at, Quaternion turn) { q.SetParent(b.palm, false); q.localPosition = at; q.localRotation = turn; }

    // 앉아서 타는 것. ext가 1이면 다리를 앞으로 쭉, -1이면 접음. seat 자리에 엉덩이가 얹히게 몸을 옮김
    protected static Acting.Pose Sit(float ext, float back = -4, float lean = 0) { float y = ext > 0 ? .26f + .17f * ext : .26f, z = ext > 0 ? .22f + .19f * ext : .22f + .17f * ext; return new Acting.Pose().Hip(0, 0, 0, back, 0, lean).Back(-back * .3f, 0, 0, -back * .3f, 0, 0).Hand(.14f, .60f, .16f, -.14f, .60f, .16f).Elbow(1, 1, .3f, .3f).Foot(.01f, y, z, -.01f, y, z).Tip(ext * 10, ext * 10); }
    protected void Ride(Vector3 seat, Quaternion rot, float hip = 0) { me.hop = .012f; T.SetPositionAndRotation(seat - rot * new Vector3(0, H + hip - .095f, 0), rot); M.Soft(.12f, .55f, .3f); }
    // 판이나 말에 걸터앉음. 다리는 양옆으로 벌어지고, 땅이 닿으면 딛고 안 닿으면 늘어뜨림. up은 발을 든 높이
    protected static Acting.Pose Astride(float up, float wide = .14f, float back = 0) { float y = Mathf.Clamp(up, .17f, .27f), k = Mathf.InverseLerp(.32f, .05f, up); return new Acting.Pose().Hip(0, 0, 0, back).Back(-back * .3f + 2, 0, 0, -back * .3f + 2, 0, 0).Hand(.10f, .62f, .2f, -.10f, .62f, .2f).Elbow(1.2f, 1.2f, .5f, .5f).Foot(wide, y, .11f, -wide, y, .11f).Tip(6 + 26 * k, 6 + 26 * k, 48, -48); }
    protected static readonly Acting.Pose Hang = new Acting.Pose().Hip(0, 0, 0, 0).Back(-2, 0, 0, -2, 0, 0).Head(-14).Hand(.13f, 1.26f, .02f, -.13f, 1.26f, .02f).Elbow(.4f, .4f, 0, 0).Foot(.01f, .02f, .03f, -.01f, .03f, -.02f).Tip(34, 34),
        Kneel = new Acting.Pose().Hip(0, -.315f, -.05f, 14).Back(12, 0, 0, 10, 0, 0).Head(6).Hand(.10f, .26f, .26f, -.10f, .26f, .26f).Elbow(1.2f, 1.2f, .3f, .3f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78),
        Butt = new Acting.Pose().Hip(0, -.40f, 0, -14).Back(8, 0, 0, 10, 0, 0).Head(8).Hand(.20f, .10f, -.16f, -.20f, .10f, -.16f).Elbow(1, 1, .6f, .6f).Foot(.05f, .02f, .34f, -.05f, .02f, .30f).Tip(-14, -14, 14, -14),
        Dip = new Acting.Pose().Hip(0, -.17f, -.06f, 24).Back(12, 0, 0, 8, 0, 0).Head(-8).Hand(.24f, .52f, .10f, -.24f, .52f, .10f).Foot(.04f, 0, .03f, -.04f, 0, .02f).Tip(0, 0, 12, -12);
    // 땅에 내려서기. 세게 떨어지면 무릎이 굽음
    protected IEnumerator Land(Vector3 to, float hard = .4f) { M.Stop(); me.shrug = 0; T.position = to; me.hop = 0; me.Go(hard > .75f ? Acting.Squat : Dip, 3.1f, .42f); me.Kick(1, -1.1f - 1.7f * hard); me.Kick(3, 60 * hard); me.Kick(6, 70 * hard); me.Kick(12, 130 * hard); Snd("tok", .35f + hard * .4f, .6f); Dust(to, (int)(6 + hard * 14)); yield return W(.20f + .32f * hard); me.Go(Acting.Stand, 1.9f, .5f); yield return W(.16f + .1f * hard); me.Off(); }
    // 매달린 데서 손 놓고 떨어지기. to가 있으면 거기로 휙 뛰어내림
    protected IEnumerator Fall_(bool hard, Vector3? to = null)
    {
        var p = T.position; var q0 = T.rotation; float vy = to == null ? 0 : 1.3f, y0 = p.y, s = 0; var g = to ?? new Vector3(p.x, 0, p.z); float len = (vy + Mathf.Sqrt(vy * vy + 19.6f * Mathf.Max(.01f, p.y))) / 9.8f; var a = p; me.Go(hard ? Butt : Dip, 4); me.hop = .012f; while (p.y > 0) { yield return null; s += dt; float k = Mathf.Min(1, s / len); p = Vector3.Lerp(a, g, k); p.y = Mathf.Max(0, y0 + vy * s - 4.9f * s * s); T.position = p; T.rotation = Quaternion.Slerp(q0, Quaternion.Euler(0, q0.eulerAngles.y, 0), k * 2); }
        if (hard) yield return Tumble(Vector3.zero, false, "으악!", "아야."); else yield return Land(p, Mathf.Clamp01(y0 * .8f));
    }
    static readonly Acting.Pose Four = new Acting.Pose().Hip(0, -.27f, -.12f, 70).Back(2, 0, 0, -4, 0, 0).Head(-20).Hand(.15f, .045f, .47f, -.15f, .045f, .43f).Elbow(.6f, .6f, .5f, .5f).Foot(.03f, .035f, -.30f, -.03f, .035f, -.27f).Tip(80, 80),
        Knee1 = new Acting.Pose().Hip(.01f, -.255f, -.05f, 30).Back(14, 0, 0, 10, 0, 0).Head(-14).Hand(.12f, .34f, .24f, -.15f, .16f, .30f).Elbow(1.1f, .9f, .3f, .3f).Foot(.03f, 0, .16f, -.03f, .035f, -.24f).Tip(0, 74, 8, 0),
        Side1 = new Acting.Pose().Hip(.06f, -.33f, -.06f, 22, 14, -8).Back(12, -4, 4, 10, -6, 4).Head(-4).Hand(.32f, .05f, .02f, -.05f, .34f, .26f).Elbow(.5f, 1.1f, .6f, .2f).Foot(.02f, 0, .12f, -.05f, 0, .16f).Tip(4, 0, 16, -10),
        Pat = new Acting.Pose().Hip(0, -.09f, -.09f, 40).Back(20, 0, 0, 12, 0, 0).Head(-6).Hand(.10f, .30f, .15f, -.10f, .34f, .13f).Elbow(1, 1, .2f, .2f).Foot(.03f, 0, .01f, -.03f, 0, .03f).Tip(0, 0, 8, -8);
    // 앞으로 엎어지거나(face) 엉덩방아 찧음. v는 넘어질 때 빠르기. 그다음 손 짚고 무릎 세우고 일어나서 털기
    protected IEnumerator Tumble(Vector3 v, bool face, params string[] cry)
    {
        M.Stop(); me.reachW = me.reachW2 = 0; me.shrug = 0; me.hop = .012f; var p = T.position; var way = new Vector3(v.x, 0, v.z); if (way.sqrMagnitude > .2f) T.rotation = Quaternion.LookRotation(way); else T.rotation = Quaternion.Euler(0, T.eulerAngles.y, 0); Say(cry); Snd("hwik", .5f, .9f); me.Go(face ? Dive : Butt, 3.4f, .8f); float air = 0, vy = v.y;
        while (p.y > 0 || vy > 0 || air < .26f) { yield return null; air += dt; vy -= 9.8f * dt; p += way * dt; p.y = Mathf.Max(0, p.y + vy * dt); T.position = p; } p.y = 0; T.position = p; Snd("kung", .5f, face ? 1.3f : 1.55f); Dust(p + T.forward * (face ? .3f : 0), 20); me.Go(face ? Lying : Butt, 5, .6f); me.Kick(1, face ? 1.0f : 1.3f); me.Kick(12, face ? -90 : 130); float q = way.magnitude * .6f; var d = way.normalized;
        while (q > .05f) { yield return null; q = Mathf.MoveTowards(q, 0, dt * 5.5f); p += d * q * dt; T.position = p; if (UnityEngine.Random.value < dt * 16) Dust(p + T.forward * .25f, 2); } yield return W(R(.30f, .5f));
        if (face) { me.Go(Four, 2.1f, .85f); yield return W(.38f); me.Go(Knee1, 2.1f, .85f); yield return W(.38f); } else { me.Go(Side1, 2.1f, .85f); yield return W(.40f); } me.hop = 0; Snd("sabak", .2f, .8f); me.Go(Acting.Stand, 1.7f, .85f); yield return W(.42f);
        me.Go(Pat, 2.6f, .8f); yield return W(.24f); for (int i = 0; i < 2; i++) { me.Kick(16, -1.2f); me.Kick(19, -1.2f); Snd("teok", .16f, 1.7f + i * .1f); Dust(T.position + T.forward * .1f + Vector3.up * .25f, 3); yield return W(.17f); } me.Go(Acting.Stand, 2.4f, .8f); yield return W(.2f); me.Off();
    }
    static readonly Acting.Pose Dive = new Acting.Pose().Hip(0, -.16f, .06f, 58).Back(8, 0, 0, 4, 0, 0).Head(-34).Hand(.20f, .62f, .62f, -.20f, .56f, .60f).Elbow(1, 1, .3f, .3f).Foot(.03f, .14f, -.36f, -.03f, .24f, -.30f).Tip(70, 70),
        Lying = new Acting.Pose().Hip(0, -.445f, 0, 86).Back(-4, 0, 0, -8, 0, 0).Head(-26, 24).Hand(.24f, .045f, .58f, -.22f, .045f, .52f).Elbow(1.4f, 1.4f, .1f, .1f).Foot(.05f, .03f, -.50f, -.05f, .05f, -.47f).Tip(88, 88);
    static float Ground(Vector3 p) { p.y = 1.1f; return Physics.Raycast(p, Vector3.down, out var h, 2, ~(1 << 2), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>() ? h.point.y : 0; }

    // ── 동네 애들 기록 ── 넘으면 다음 애 차례. small이면 작을수록 잘한 것(시간)
    static readonly string[] Who = { "지혜", "현우", "동수" }; static readonly Dictionary<string, float> rank = new Dictionary<string, float>();
    int Rank(string k) => Purse.memo ? (int)(rank.TryGetValue(k, out var v) ? v : 0) : PlayerPrefs.GetInt("동네" + k, 0);
    static readonly HashSet<string> heard = new HashSet<string>(); protected void Goal(string k, string unit, params float[] v) { int i = Rank(k); if (i < v.Length && heard.Add(k + i)) Say($"{Who[i]}는 {v[i]:0.#}{unit} 했댔지.", $"{Who[i]} {v[i]:0.#}{unit}, 내가 이긴다."); }
    protected bool Beat(string k, float mine, bool small, string unit, params float[] v)
    {
        int i = Rank(k); bool win = i < v.Length && (small ? mine < v[i] : mine > v[i]); if (win) { if (Purse.memo) rank[k] = i + 1; else PlayerPrefs.SetInt("동네" + k, i + 1); Snd("win", .4f); Say($"{mine:0.#}{unit}! {Who[i]} 꺼 깼다!"); var pal = ChNol.Pal(T.position, 14); if (pal) StartCoroutine(Wow(pal)); } else if (Record(k, small ? 100 - mine : mine)) Say($"{mine:0.#}{unit}!"); else Say($"{mine:0.#}{unit}."); return win;
    }
    IEnumerator Wow(Acting a) { yield return W(.9f); var s = Malssi.Get(a.name switch { "deok" => "덕배", "hyun" => "현우", "eun" => "지혜", "bora" => "보라", "dong" => "동수", "soon" => "덕순", "min" => "민재", "yun" => "유나", "chul" => "철민", _ => "" }, "남잘함"); if (s != "") Tell(a.folk, s); }
    protected static void Dust(Vector3 p, int n = 8) => Spray(p + Vector3.up * .03f, Vector3.up * .22f, .50f, n, .085f, .6f, new Color(.80f, .67f, .46f, .26f), false);
    protected static Vector3 Floor(Vector3 p) { p.y = Mathf.Min(Ground(p), .06f); return p; }

    // 알갱이. fall이면 물방울처럼 떨어지고 아니면 연기처럼 떠 있음
    static readonly ParticleSystem[] air = new ParticleSystem[2];
    public static System.Action<Vector3, Vector3, float, int, float, float, Color, bool> ppurim;      // 동네에서 친구한테도 보이게(DongBi)
    public static void Spray(Vector3 p, Vector3 v, float spread, int n, float size, float life, Color c, bool fall)
    {
        ppurim?.Invoke(p, v, spread, n, size, life, c, fall);
        int k = fall ? 1 : 0; if (!air[k]) { var g = new GameObject(fall ? "튀는 것" : "떠 있는 것").AddComponent<ParticleSystem>(); g.Stop(); var m = g.main; m.playOnAwake = false; m.loop = false; m.maxParticles = 3000; m.simulationSpace = ParticleSystemSimulationSpace.World; m.gravityModifier = fall ? 1 : -.02f; var e = g.emission; e.enabled = false; var sh = g.shape; sh.enabled = false; var o = g.colorOverLifetime; o.enabled = true; var q = new Gradient(); q.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(fall ? .9f : .5f, .6f), new GradientAlphaKey(0, 1) }); o.color = q; if (!fall) { var z = g.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .5f, 1, 2f)); } var pr = g.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = Stuff.One.puffMat; if (fall) { pr.renderMode = ParticleSystemRenderMode.Stretch; pr.lengthScale = 1.1f; pr.velocityScale = .035f; } air[k] = g; }
        for (int i = 0; i < n; i++) air[k].Emit(new ParticleSystem.EmitParams { position = p, velocity = v + UnityEngine.Random.insideUnitSphere * spread, startSize = size * R(.6f, 1.3f), startLifetime = life * R(.7f, 1.2f), startColor = c }, 1);
    }

    // 기록. 이번이 제일 좋으면 참
    protected static float Best(string k) => PlayerPrefs.GetFloat("추억" + k, 0); static readonly Dictionary<string, float> memo = new Dictionary<string, float>();
    protected static bool Record(string k, float v) { if (Purse.memo) { memo.TryGetValue(k, out float o); if (v <= o) return false; memo[k] = v; return o > 0; } float was = Best(k); if (v <= was) return false; PlayerPrefs.SetFloat("추억" + k, v); return was > 0; }

    // ── 소리 ──
    static float Saw(float f, float t) => Mathf.Repeat(f * t, 1) * 2 - 1; protected static float Sin(float f, float t) => Mathf.Sin(6.2831853f * f * t); protected static float Rnd(System.Random r) => (float)r.NextDouble() * 2 - 1;
    public static AudioClip Squeak => Sfx.New("쇠삐걱", .34f, (t, r) => { float f = 520 + 260 * Mathf.Sin(t * 9.2f), e = Mathf.Sin(Mathf.Clamp01(t / .34f) * Mathf.PI); return (Mathf.Sin(6.2832f * f * t + 2.5f * Mathf.Sin(6.2832f * f * .5f * t)) * .22f + Sin(1850, t) * .05f) * e * (.6f + .4f * Mathf.Sin(t * 170)); });
    // 애 목소리로 길게 "아". flap이 있으면 선풍기 날개에 잘린 것처럼 떨리고, ring이 있으면 관 속처럼 울림
    public static AudioClip Voice(string n, float sec, float f0, float flap = 0, float ring = 0, bool loop = false)
    {
        double a1 = 0, a2 = 0, b1 = 0, b2 = 0, c1 = 0, c2 = 0; const float rate = 32000; var line = new float[4200]; int at = 0; float ph = 0; float Res(float x, float f, float bw, ref double y1, ref double y2) { double q = Math.Exp(-Math.PI * bw / rate), k = 2 * q * Math.Cos(2 * Math.PI * f / rate), y = x * (1 - q) + k * y1 - q * q * y2; y2 = y1; y1 = y; return (float)y; }
        return Sfx.New("목소리" + n, sec, (t, r) => { float wob = 1 + .012f * Mathf.Sin(t * 34) + (loop ? 0 : -.06f * t / sec); ph += f0 * wob / rate; float g = Mathf.Repeat(ph, 1), src = (g < .42f ? Mathf.Sin(g / .42f * Mathf.PI) : 0) - .27f + Rnd(r) * .03f; float y = Res(src, 980, 110, ref a1, ref a2) * 9 + Res(src, 1520, 130, ref b1, ref b2) * 7 + Res(src, 3300, 260, ref c1, ref c2) * 4; float e = loop ? 1 : Mathf.Clamp01(t * 22) * Mathf.Clamp01((sec * (ring > 0 ? .35f : 1) - t) * 9); if (flap > 0) e *= .35f + .65f * Mathf.Pow(.5f + .5f * Sin(flap, t), 1.6f); y *= e * .34f; if (ring > 0) { float w = y + line[at] * ring; line[at] = w; at = (at + 1) % line.Length; y = w; } return Mathf.Clamp(y, -.9f, .9f); });
    }
    public static AudioClip Water => Sfx.New("물 틂", 1.6f, (t, r) => { float x = Rnd(r); wl += (x - wl) * .34f; wl2 += (wl - wl2) * .06f; return (wl - wl2) * .7f + Sin(420 + 160 * Mathf.Sin(t * 27) + 90 * Mathf.Sin(t * 61), t) * .05f; }); static float wl, wl2;
}

// 장면이 열리면 물건을 놓고, 만질 수 있는 것 목록에 더함
public static class Chueok
{
    public static readonly List<Thing> list = new List<Thing>(); public static Toucher boy;
    public static List<Thing> Set(string scene, Toucher t)
    {
        list.Clear(); boy = t; if (!t.gameObject.GetComponent<Bump>()) t.gameObject.AddComponent<Bump>().t = t; KongalBell.On(t); if (Stuff.One.chua == null || Stuff.One.chua.Length == 0) return list;
        FollowCam.gari.Clear(); if (scene == "Pc") FollowCam.gari.Add(new Bounds(Ch.V(-.64f, -3.65f, 1), new Vector3(.16f, 2, 1.1f))); if (scene == "Mun") FollowCam.gari.Add(new Bounds(Ch.V(.05f, -1.02f, 1.55f), new Vector3(7.3f, 1.35f, .20f))); try { switch (scene) { case "Nol": ChNol.Lay(t); break; case "Gyo": ChGyo.Lay(t); break; case "Jip": ChJip.Lay(t); break; case "Dan": ChDan.O = Vector3.zero; ChDan.Lay(t); break; case "Super": ChSang.Lay(t); break; case "Mun": ChSang.Mun(t); break; case "Maeul": ChSang.Geori(t); ChDan.Maeul(t); ChUn.Maeul(t); break; case "Oh": ChOh.Lay(t); break; case "Un": ChUn.Lay(t); break; case "Geori": ChGeo.Lay(t); break; case "Pc": ChOh.Pc(t); break; } } catch (Exception e) { Debug.LogException(e); }
        return new List<Thing>(list);
    }
    public static MeshFilter Find(string n) { foreach (var f in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)) if (f.sharedMesh && (f.name == n || f.sharedMesh.name == n)) return f; Debug.LogWarning("장면에 없음: " + n); return null; }
}

// 어지러움. 화면이 기울고 똑바로 못 걸음
public class Dizz : MonoBehaviour
{
    static Dizz one; float left, all; Toucher t; public static bool On_ => one && one.left > 0;
    public static void On(Toucher t, float sec) { if (!one) one = t.gameObject.AddComponent<Dizz>(); one.t = t; one.left = one.all = Mathf.Clamp(sec, 0, 7); }
    void Update()
    {
        if (left <= 0) return; left -= Time.deltaTime; float k = Mathf.Clamp01(left / Mathf.Max(1.5f, all * .7f)) * Mathf.Clamp01(all / 3), s = Time.time; t.cam.roll = k * 11 * Mathf.Sin(s * 1.9f); t.walk.drift = k * .95f * new Vector2(Mathf.Sin(s * 1.5f + 1), Mathf.Cos(s * 1.1f)); if (!t.walk.busy) { t.body.arms = k * .55f; t.body.lean = k * 7 * Mathf.Sin(s * 2.3f); } if (left <= 0) { t.cam.roll = 0; t.walk.drift = Vector2.zero; if (!t.walk.busy) t.body.arms = t.body.lean = 0; }
    }
}
