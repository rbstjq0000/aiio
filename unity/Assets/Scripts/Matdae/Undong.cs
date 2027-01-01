using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 운동회 놀이가 같이 쓰는 것. 청군(나, 현우, 지혜, 덕순이, 민재)이랑 백군(덕배, 보라, 동수, 유나, 철민), 총소리 출발, 등수 도장, 트랙, 끝나고 줄 서기
// 판은 전부 운동장 한가운데라 자리 숫자가 블렌더(blender/un.py)랑 같음. x 오른쪽, z가 블렌더 y
public abstract class Undong : Ddwi
{
    public Vector2 gate; public Ajeossi sam; public Gwanjung gwan; public UnDay day; public Material paperMat, lunchMat, whiteMat, ropeMat, goalMat, thread; public FolkAnim[] guests;
    public static bool series; [System.NonSerialized] public float won = -1; [System.NonSerialized] public int place_;      // 순서대로 하는 중인지. won 1 이김 0 짐, place_ 달리기 등수(0이면 없음)
    protected static bool Blue(int id) => id == 0 || id == 2 || id == 3 || id == 6 || id == 7; protected static bool Blue(Kid k) => Blue(k.id); protected static readonly int[] Cheong = { 0, 2, 3, 6, 7 }, Baek = { 1, 4, 5, 8, 9 };
    protected override int Goal => series ? 1 : 2; protected override bool Once => series; protected override float Big => .88f;
    static Vector3 Flat3(Vector3 p) => new Vector3(p.x, 0, p.z); float Ang(Transform t) => Mathf.DeltaAngle(0, t.eulerAngles.y - stage.eulerAngles.y);
    protected override Vector3 Stand_(int w) => w == 1 ? Flat3(L(him.transform.position)) : series ? Flat3(L(me.transform.position)) : new Vector3(gate.x, 0, gate.y - .35f); protected override float Turn(int w) => w == 1 ? Ang(him.transform) : series ? Ang(me.transform) : 0;
    public override Vector3 Mark => W(new Vector3(gate.x, 1.05f, gate.y + .62f)); public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x - gate.x, p.z - gate.y + .2f).magnitude - .25f); }
    protected override Vector3 Behind => new Vector3(2.7f, 1.16f, -.20f); protected override Acting.Pose Rest => Acting.Stand;
    protected static Vector3 V3(Vector2 p, float y) => new Vector3(p.x, y, p.y);

    // 다른 운동회 놀이가 켜 둔 것까지 치움
    protected readonly List<GameObject> set_ = new List<GameObject>(); protected Transform Prop(string n, Vector3 at, float yaw = 0, Transform up = null) { var t = Part(n, at, null, up); t.localRotation = Quaternion.Euler(0, yaw, 0); set_.Add(t.gameObject); return t; }
    protected GameObject Keep_(GameObject g) { set_.Add(g); return g; }
    protected override IEnumerator Match() { won = -1; place_ = 0; if (samHome == Vector3.zero) { samHome = sam.transform.position; samTurn = sam.transform.rotation; } yield return base.Match(); won = score[0] > score[1] ? 1 : score[0] == score[1] ? .5f : 0; }
    Vector3 samHome; Quaternion samTurn; protected override void Wipe() { foreach (var g in set_) if (g) Destroy(g); set_.Clear(); gun = null; if (samHome != Vector3.zero) { sam.transform.SetPositionAndRotation(samHome, samTurn); sam.leftW = sam.rightW = sam.lookW = 0; sam.Face(0); } gwan.Calm(); hud.Cards(null); foreach (var k in kid) { k.f.Flush(0); Powder(k, 0); k.a.shrug = 0; k.f.sit = 0; } foreach (var f in guests) if (f && home_.TryGetValue(f, out var h)) { f.transform.SetPositionAndRotation(h.Item1, h.Item2); f.speed = f.dash = 0; f.grip[0].w = f.grip[1].w = 0; } base.Wipe(); }
    readonly Dictionary<FolkAnim, (Vector3, Quaternion)> home_ = new Dictionary<FolkAnim, (Vector3, Quaternion)>(); protected override void Set() { base.Set(); foreach (var f in guests) home_[f] = (f.transform.position, f.transform.rotation); }
    protected void Powder(Kid k, float v) => k.f.Powder(v);

    // ── 소리 ── 운동회에서만 나는 것
    protected static AudioClip Bang => Sfx.New("un탕", .9f, (t, r) => { float n = (float)r.NextDouble() * 2 - 1, e = n * Mathf.Exp(-t * 60) * .95f + n * Mathf.Exp(-t * 14) * .22f + Mathf.Sin(t * 520 * Mathf.Exp(-t * 9)) * Mathf.Exp(-t * 26) * .6f; if (t > .19f) e += n * Mathf.Exp(-(t - .19f) * 22) * .16f; if (t > .41f) e += n * Mathf.Exp(-(t - .41f) * 18) * .07f; return Mathf.Clamp(e, -1, 1); });
    internal protected static AudioClip Whistle => Sfx.New("un호각", .55f, (t, r) => { float a = Mathf.Clamp01(t * 60) * Mathf.Clamp01((.55f - t) * 18), tr = 1 + .035f * Mathf.Sign(Mathf.Sin(t * 2 * Mathf.PI * 34)); return (Mathf.Sin(t * 2 * Mathf.PI * 2350 * tr) * .30f + ((float)r.NextDouble() * 2 - 1) * .05f) * a; });
    protected static AudioClip Drum => Sfx.New("un큰북", .7f, (t, r) => Mathf.Sin(2 * Mathf.PI * (72 * t + 5.5f * (1 - Mathf.Exp(-t * 26)))) * Mathf.Exp(-t * 7.5f) * .85f + ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 90) * .30f);
    protected static AudioClip Clap(int i) => Sfx.Nae() is var jj && jj ? jj : Sfx.New("un짝" + i, .12f, (t, r) => { float n = (float)r.NextDouble() * 2 - 1; return n * (Mathf.Exp(-t * 90) + .5f * Mathf.Exp(-Mathf.Abs(t - .006f - .002f * i) * 300)) * .5f * Mathf.Sin(t * 2 * Mathf.PI * (900 + 140 * i)) * 1.6f; });
    protected void Play(AudioClip c, float v = 1, float p = 1) => Sfx.Play(ear, c, v, p);

    // ── 선생님이랑 출발 ──
    protected Transform gun; protected void Sam(params string[] s) { var t = Fresh(s); talk.Tell(sam.Head, t, false, true); Voice.Say(mouth1, t, .60f, .30f); }
    protected void SamAt(Vector2 at, Vector2 face) { sam.transform.SetPositionAndRotation(W(new Vector3(at.x, .441f, at.y)), Quaternion.LookRotation(stage.TransformDirection(F3(face)))); }
    void Gun(bool up) { var b = sam.transform; sam.right = b.TransformPoint(up ? new Vector3(.24f, 1.50f, .04f) : new Vector3(.27f, .46f, .10f)); sam.rightW = 1; }
    void GunAt() { if (!gun) return; Transform l = null; foreach (var t in sam.GetComponentsInChildren<Transform>()) if (t.name == "ArmLR") l = t; if (!l) return; var g = l.TransformPoint(sam.gripR); var d = (g - l.position).normalized; gun.position = g + d * .02f; gun.rotation = Quaternion.LookRotation(-d, sam.transform.forward); }
    // 출발 자세
    protected static readonly Acting.Pose SetGo = new Acting.Pose().Hip(0, -.115f, .06f, 30).Back(16, 0, 0, 12, 0, 0).Head(-22).Hand(.19f, .56f, .30f, -.20f, .66f, -.12f).Elbow(1.2f, 1.4f, .5f, .8f).Foot(.02f, 0, -.20f, -.02f, 0, .14f).Tip(34, 0, 6, -4);
    protected int fouls; protected virtual void Stay(float dt) { foreach (var k in kid) if (!k.set) Pose(k, dt); View(dt); }
    protected static bool Early => MouseHit || Down(UnityEngine.InputSystem.Key.W) || Down(UnityEngine.InputSystem.Key.Space) || Down(UnityEngine.InputSystem.Key.A) || Down(UnityEngine.InputSystem.Key.D);
    // 제자리에, 준비, 탕. 먼저 튀어나가면 한 번은 다시
    protected IEnumerator Ready(Vector2 at, Vector2 face, IEnumerable<Kid> run, bool strict = true)
    {
        SamAt(at, face); if (!gun) gun = Prop("gun", Vector3.zero); Gun(false); var R_ = run.ToArray(); fouls = 0; while (true)
        {
            phase = "제자리에"; Sam("제자리에"); foreach (var k in R_) { k.a.Go(Acting.Stand); k.m.v = Vector2.zero; } for (float t = 0; t < 1.05f; t += Time.deltaTime) { Stay_(); yield return null; }
            phase = "준비"; Sam("준비"); Gun(true); foreach (var k in R_) k.a.Go(SetGo, 3.4f); gwan.base_[0] = gwan.base_[1] = 0; float wait = R(.75f, 1.75f); bool foul = false; for (float t = 0; t < wait; t += Time.deltaTime) { Stay_(); if (strict && fouls == 0 && t > .2f && Early) { foul = true; break; } yield return null; }
            if (!foul) break; fouls++; phase = "부정 출발"; Play(Whistle, .5f); Sam("야, 아직이야!", "누가 벌써 나가!"); foreach (var k in R_) { k.a.Off(); if (k.id == 0) { k.a.Go(Acting.Shock, 4); k.a.Face(3); } else k.a.Face(2); } for (float t = 0; t < 1.6f; t += Time.deltaTime) { Stay_(); yield return null; } foreach (var k in R_) k.a.Face(0);
        }
        phase = "출발"; Play(Bang, .75f); Bang_(); cam.Shake(.25f); Rumble(.7f, .10f); foreach (var k in R_) { k.a.Off(); k.a.Face(6); } gwan.Up(0, .8f, 1.6f); gwan.Up(1, .8f, 1.6f); StartCoroutine(After(.9f, () => { sam.rightW = 0; }));
        void Stay_() { stroke = Pad.Stroke(); GunAt(); Stay(Time.deltaTime); }
    }
    void Bang_() { GunAt(); var p = L(gun.position + gun.rotation * Vector3.back * .20f); for (int i = 0; i < 3; i++) puffs.Spark(p, Vector3.up, 5); for (int i = 0; i < 9; i++) Smoke(p + Random.insideUnitSphere * .05f, Vector3.up * R(.3f, .9f) + Random.insideUnitSphere * .3f); }
    ParticleSystem fog; protected void Smoke(Vector3 p, Vector3 v, float size = .22f, float life = 1.1f, Color? c = null)
    {
        if (!fog) { var g = new GameObject("연기"); g.transform.SetParent(stage, false); fog = g.AddComponent<ParticleSystem>(); fog.Stop(); var m = fog.main; m.playOnAwake = false; m.loop = false; m.startSpeed = 0; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 600; m.gravityModifier = 0; var e = fog.emission; e.enabled = false; var s = fog.shape; s.enabled = false; var l = fog.limitVelocityOverLifetime; l.enabled = true; l.limit = 9; l.drag = 3; var q = fog.colorOverLifetime; q.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.5f, .4f), new GradientAlphaKey(0, 1) }); q.color = gr; var z = fog.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .4f, 1, 1.6f)); var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = puffMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        fog.Emit(new ParticleSystem.EmitParams { position = W(p), velocity = stage.TransformDirection(v), startColor = c ?? new Color(.92f, .92f, .92f, .34f), startSize = size, startLifetime = life }, 1);
    }

    // ── 색종이 ── 박이 터지거나 이겼을 때. 팔랑거리면서 떨어짐
    ParticleSystem paper; protected void Confetti(Vector3 p, int n, float wide = 1.6f)
    {
        if (!paper) { var g = new GameObject("색종이"); g.transform.SetParent(stage, false); paper = g.AddComponent<ParticleSystem>(); paper.Stop(); var m = paper.main; m.playOnAwake = false; m.loop = false; m.startSpeed = 0; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 1500; m.gravityModifier = .20f; m.startRotation3D = true; var e = paper.emission; e.enabled = false; var s = paper.shape; s.enabled = false; var l = paper.limitVelocityOverLifetime; l.enabled = true; l.limit = 9; l.drag = 1.5f; var o = paper.rotationOverLifetime; o.enabled = true; o.separateAxes = true; o.x = new ParticleSystem.MinMaxCurve(-7, 7); o.y = new ParticleSystem.MinMaxCurve(-5, 5); o.z = new ParticleSystem.MinMaxCurve(-3, 3); var no = paper.noise; no.enabled = true; no.strength = .35f; no.frequency = .8f; var c = paper.collision; c.enabled = true; c.type = ParticleSystemCollisionType.Planes; var pl = new GameObject("바닥").transform; pl.SetParent(stage, false); pl.localPosition = Vector3.up * .008f; c.SetPlane(0, pl); c.bounce = 0; c.dampen = 1; c.lifetimeLoss = 0; c.radiusScale = .1f; var r = g.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; var q = new Mesh(); q.vertices = new[] { new Vector3(-.5f, 0, -.32f), new Vector3(.5f, 0, -.32f), new Vector3(-.5f, 0, .32f), new Vector3(.5f, 0, .32f) }; q.triangles = new[] { 0, 2, 1, 1, 2, 3, 0, 1, 2, 1, 3, 2 }; q.normals = Enumerable.Repeat(Vector3.up, 4).ToArray(); r.mesh = q; r.sharedMaterial = Bits_; r.alignment = ParticleSystemRenderSpace.World; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        for (int i = 0; i < n; i++) { var v = Random.insideUnitSphere * wide; v.y = Mathf.Abs(v.y) * .9f + .3f; paper.Emit(new ParticleSystem.EmitParams { position = W(p + Random.insideUnitSphere * .25f), velocity = v, startColor = Wide_[Random.Range(0, Wide_.Length)], startSize = R(.035f, .065f), startLifetime = R(6, 9), rotation3D = Random.insideUnitSphere * 180 }, 1); }
    }
    static readonly Color[] Wide_ = { new Color(.90f, .22f, .20f), new Color(.98f, .80f, .18f), new Color(.20f, .48f, .90f), new Color(.20f, .68f, .36f), new Color(.98f, .55f, .68f), new Color(.98f, .97f, .92f) }; Material bits_; Material Bits_ { get { if (!bits_) { bits_ = new Material(puffMat); bits_.SetTexture("_BaseMap", null); } return bits_; } }

    // ── 트랙 ── s는 결승선(남쪽 곧은 길 가운데)에서 온 길이, off는 안쪽 금에서 바깥으로 나간 거리. 시계 반대 방향
    protected const float Half = 10, R0 = 5.6f, Lw = 1.15f; protected static float Lap => 4 * Half + 2 * Mathf.PI * (R0 + Lw * .5f);
    protected static Vector2 Track(float s, float off, out Vector2 way)
    {
        float r = R0 + off, rr = R0 + Lw * .5f, c = Mathf.PI * rr; s = Mathf.Repeat(s, Lap); if (s < Half) { way = Vector2.right; return new Vector2(s, -r); } s -= Half; if (s < c) { float a = -Mathf.PI / 2 + s / rr; way = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)); return new Vector2(Half + Mathf.Cos(a) * r, Mathf.Sin(a) * r); } s -= c; if (s < 2 * Half) { way = Vector2.left; return new Vector2(Half - s, r); } s -= 2 * Half; if (s < c) { float a = Mathf.PI / 2 + s / rr; way = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)); return new Vector2(-Half + Mathf.Cos(a) * r, Mathf.Sin(a) * r); } s -= c; way = Vector2.right; return new Vector2(-Half + s, -r);
    }
    protected static bool Curve(float s) { s = Mathf.Repeat(s, Lap); float c = Mathf.PI * (R0 + Lw * .5f); return s > Half && s < Half + c || s > 3 * Half + c && s < 3 * Half + 2 * c; }
    protected static float LaneY(int i) => -(R0 + (i + .5f) * Lw);      // 남쪽 곧은 길에서 i번째 줄
    // 결승 테이프. 가슴으로 끊고 지나가면 둘로 갈라져 날림
    protected Cord tape; readonly Vector3[] tp = new Vector3[24]; protected float torn; protected void Tape(float x, float z0, float z1, float dt, Vector2? cut = null) { if (tape == null) { tape = new Cord(stage, goalMat, 24, 6); set_.Add(tape.go); torn = 0; } if (cut != null && torn == 0) { torn = .001f; Snd("tak", .5f, .7f); } if (torn > 0) torn += dt; for (int i = 0; i < 24; i++) { float u = i / 23f, h = .82f - .05f * 4 * u * (1 - u), k = Mathf.Clamp01(torn * 1.6f) * Mathf.Sin(u * Mathf.PI); tp[i] = new Vector3(x + k * 1.3f + .03f * Mathf.Sin(u * 9 + Time.time * 5), Mathf.Max(.02f, h - k * .8f * torn), Mathf.Lerp(z0, z1, u)); } tape.Draw(tp, i => .012f); if (torn > 1.6f) tape.Hide(); }

    // ── 끝나고 ── 학교 보이게 두 줄. 이긴 편이 앞
    protected override Vector2 Yard => new Vector2(0, -1.5f);
    protected override IEnumerator Finale(bool win, string big, System.Func<Kid, bool> glad, string[] says)
    {
        phase = "끝남"; cam.roll = 0; Eye(false); son.Hide(); left.Hide(); hud.bigX = 0; hud.Tag(); var c = Yard; int n0 = 0, n1 = 0; foreach (var k in kid) { Settle(k); k.f.speed = 0; if (k.m.down) Up(k); bool f = glad(k); int q = f ? n0++ : n1++; if (k.id < 2) { } float x = (q % 2 == 0 ? -1 : 1) * ((q + 1) / 2) * .56f + (f ? 0 : .28f); k.m.Stand(c + new Vector2(x, f ? -.35f : .42f), -Mathf.PI / 2 + R(-.1f, .1f)); Pose(k, .1f); k.a.Off(); }
        if (samHome != Vector3.zero) sam.transform.SetPositionAndRotation(samHome, samTurn); sam.leftW = sam.rightW = 0; if (gun) gun.gameObject.SetActive(false); cam.To(new Vector3(c.x + .5f, 1.22f, c.y - 4.1f), new Vector3(c.x, 1.10f, c.y), 44, 0, .4f); cam.Cut(); hud.Big(big, 2.2f, win ? Gold : Pale); Snd(win ? "win" : "lose", .8f); int t = win == Blue(0) ? 0 : 1; gwan.Up(t, 1, 3.4f); if (win) Confetti(new Vector3(c.x, 2.6f, c.y - .6f), 110, 1.9f); Igijim(glad); yield return Kkeutmal(glad, says, .9f); yield return new WaitForSeconds(.2f);
    }
    // 우리 편이 이기면 우리 다섯이 좋아함
    protected IEnumerator Team(bool win, string big, string[] says) => Finale(win, big, k => Blue(k) == win, says);

    // ── 등수 도장 ── 선생님이 팔목 안쪽에 쿵 찍어 줌. 다음 놀이까지 남아 있음
    static readonly List<int> stamps = new List<int>(); public static int Books; protected static Mesh print_; readonly List<Transform> prints = new List<Transform>();
    Transform Print_(int rank) { var m = new Mesh(); float u = (rank - 1) * .25f, h = .5f; m.vertices = new[] { new Vector3(-h, 0, -h), new Vector3(h, 0, -h), new Vector3(-h, 0, h), new Vector3(h, 0, h) }; m.uv = new[] { new Vector2(u, .75f), new Vector2(u + .25f, .75f), new Vector2(u, 1), new Vector2(u + .25f, 1) }; m.triangles = new[] { 0, 2, 1, 1, 2, 3 }; m.normals = Enumerable.Repeat(Vector3.up, 4).ToArray(); var o = new GameObject("도장 " + rank); o.AddComponent<MeshFilter>().sharedMesh = m; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = paperMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return o.transform; }
    protected IEnumerator Stamp(int rank)
    {
        phase = "도장"; place_ = rank; if (rank > 3) yield break; Eye(false); cam.roll = 0; hud.Tag(); var at = new Vector2(1.2f, -3.4f); foreach (var k in kid) if (k.id != 0) { k.a.Off(); k.m.Stand(at + new Vector2(-2.4f - .5f * (k.id % 3), 1.2f + .45f * k.id), .2f); Pose(k, .1f); } Settle(My); My.a.Off(); My.m.Stand(at, 0); Pose(My, .1f); SamAt(at + new Vector2(.84f, -.02f), new Vector2(-1, .16f)); sam.look = My.a.Head.position; sam.lookW = 1; if (gun) gun.gameObject.SetActive(false); sam.Face(0);
        var wrist = W(new Vector3(at.x + .33f, .84f, at.y + .13f)); var rod = Put("도장", Stuff.One.Rod, Stuff.One.Plain(new Color32(196, 142, 84, 255), .3f), Vector3.zero); rod.localScale = new Vector3(.036f, .032f, .036f); set_.Add(rod.gameObject); var knob = Put("손잡이", Stuff.One.Ball, rod.GetComponent<Renderer>().sharedMaterial, Vector3.up * 1.2f, rod); knob.localScale = new Vector3(.9f, 1.0f, .9f); Transform arm = null, hand = null; foreach (var t in My.a.GetComponentsInChildren<Transform>()) if (t.name == "ArmLR") arm = t; else if (t.name == "HandR") hand = t;      /* 뼈 이름은 왼쪽 오른쪽이 거꾸로. reach2(왼손)가 R임 */
        cam.To(new Vector3(at.x + .30f, 1.36f, at.y + .80f), new Vector3(at.x + .33f, .92f, at.y + .04f), 40, 0, .1f); cam.Cut(); My.a.Go(Acting.Stand); My.a.See(wrist); My.a.Face(2); bool hit = false, press = false; float y = .18f, near_ = 0, low_ = 1; Vector3 aimAt_ = wrist; Transform sl = null; foreach (var t in sam.GetComponentsInChildren<Transform>()) if (t.name == "ArmLR") sl = t;
        // 팔은 LateUpdate에서 자리를 잡으니 도장도 그 뒤에 얹음
        var late = rod.gameObject.AddComponent<Late>(); late.go = () =>
        {
            Vector3 e = arm.position, hw = hand ? hand.position : wrist; var w3 = Vector3.Lerp(e, hw, .70f); var up = Vector3.ProjectOnPlane(Vector3.up + stage.TransformDirection(new Vector3(0, 0, 1.1f)), hw - e).normalized; var top = Vector3.ProjectOnPlane(Vector3.up + stage.TransformDirection(new Vector3(0, 0, .40f)), hw - e).normalized; var away = Vector3.ProjectOnPlane(sam.transform.position - w3, top).normalized; aimAt_ = w3 + (top * y + away * (y - .052f) * .75f); var grip_ = sl ? sl.TransformPoint(sam.gripR) - top * .035f : aimAt_; rod.position = sam.rightW > .5f && y < .3f ? Vector3.Lerp(aimAt_, grip_, Mathf.Clamp01(near_ * 4)) : aimAt_; rod.rotation = Quaternion.FromToRotation(Vector3.up, top); near_ += Time.deltaTime; low_ = Vector3.Dot(rod.position - w3, top);
            if (press) { press = false; var q = Print_(rank); var fore = (hw - e).normalized; q.position = w3 + up * .040f; q.rotation = Quaternion.LookRotation(Vector3.Cross(up, fore), up); q.localScale = Vector3.one * .056f; q.SetParent(arm, true); prints.Add(q); while (prints.Count > 1) { if (prints[0]) Destroy(prints[0].gameObject); prints.RemoveAt(0); } }
        };
        for (float t = 0; t < 2.9f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; My.a.reach2 = wrist; My.a.reachW2 = Mathf.SmoothStep(0, 1, t / .35f) * (t > 2.5f ? Mathf.Clamp01((2.9f - t) / .4f) : 1); y = t < .75f ? .18f : t < 1.0f ? Mathf.Lerp(.18f, .25f, Mathf.SmoothStep(0, 1, (t - .75f) / .25f)) : t < 1.07f ? Mathf.Lerp(.25f, .040f, (t - 1.0f) / .07f) : !hit ? .034f : t < 1.40f ? .052f : Mathf.Lerp(.052f, .22f, Mathf.SmoothStep(0, 1, (t - 1.40f) / .35f)); sam.left = sam.transform.TransformPoint(new Vector3(-.30f, .42f, -.16f)); sam.leftW = 1; sam.right = aimAt_ + rod.up * .035f; sam.rightW = t < 2.2f ? 1 : 0; if (t > 2.2f) rod.gameObject.SetActive(false);
            if (!hit && t > 1.07f && (low_ < .062f || t > 1.25f)) { hit = true; Snd("kung", .7f, 1.4f); Thud(.09f); cam.Punch(.4f); Rumble(.6f, .07f); press = true; stamps.Add(rank); Books += 4 - rank; My.a.Kick(0, -.2f); }
            foreach (var k in kid) Pose(k, dt); yield return null;
        }
        My.a.Off(); My.a.reachW2 = 0; My.a.lookW = 0; sam.lookW = sam.leftW = sam.rightW = 0;
    }
}
[DefaultExecutionOrder(58)] public class Late : MonoBehaviour { public System.Action go; void LateUpdate() => go?.Invoke(); }
