using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 박 터뜨리기. 콩주머니를 주워서 우리 박에 던짐. 박 가운데 노란 이음매를 맞히면 크게 벌어짐. 박은 맞을 때마다 흔들리고 돌아서 자리를 옮겨 가며 던져야 함
// 마우스를 화면에 보이는 박 쪽으로 휙. 덕배가 우리 것 훔치러 오면 덕배 쪽으로 휙 던져서 맞힘
public class Bak : Undong
{
    public static float hard = .3f; const float H = 3.2f, Rad = .56f, Off = 4.6f, Cz = 1.2f; const int N = 26, Full = 100;
    protected override string[] Hello => new[] { "우리 박이 먼저 터진다. 풀칠 살살 했거든.", "콩주머니 몇 개까지 들 수 있어? 난 세 개." }; protected override string[] Again => new[] { "또 해. 이번엔 우리 박 앞에 햇빛 안 들어와.", "너네 박이 더 얇은 거 아냐? 바꿔서 해." };
    protected override int Goal => 1; protected override Vector3 Behind => new Vector3(2.75f, 1.10f, .06f);
    static readonly Acting.Pose Back1 = new Acting.Pose().Hip(.01f, -.10f, -.06f, -6, 26).Back(-6, 10, 0, -8, 12, 0).Head(-16, -14).Hand(.24f, .96f, -.16f, -.12f, .86f, .26f).Elbow(1.3f, .7f, .8f, .2f).Foot(.04f, 0, -.13f, -.03f, 0, .11f).Tip(8, 0, 26, -4), Up1 = new Acting.Pose().Hip(-.01f, -.01f, .07f, 6, -18).Back(-2, -8, 0, -4, -10, 0).Head(-26, 10).Hand(.10f, 1.20f, .22f, -.20f, .56f, -.04f).Elbow(.4f, 1.0f, .2f, .8f).Foot(.04f, 0, -.14f, -.05f, 0, .12f).Tip(36, 0, 10, 0);
    static AudioClip Kong => Sfx.New("콩주머니 툭", .22f, (t, r) => ((float)r.NextDouble() - .5f) * (.9f * Mathf.Exp(-t * 34) + .35f * Mathf.Exp(-t * 14)) * (.6f + .4f * Mathf.Sin(t * 900)) + Mathf.Sin(6.2832f * 105 * t) * .30f * Mathf.Exp(-t * 30)); static AudioClip Gourd => Sfx.New("박 퍽", .4f, (t, r) => Mathf.Sin(6.2832f * (150 * t - 90 * t * t)) * .7f * Mathf.Exp(-t * 15) + ((float)r.NextDouble() - .5f) * .7f * Mathf.Exp(-t * 40)); static AudioClip Split => Sfx.New("박 쩍", 1.1f, (t, r) => ((float)r.NextDouble() - .5f) * (1.3f * Mathf.Exp(-t * 18) + .55f * Mathf.Exp(-t * 3.4f) * (.4f + .6f * Mathf.PerlinNoise(t * 60, 2))) + Mathf.Sin(6.2832f * (90 * t - 24 * t * t)) * .5f * Mathf.Exp(-t * 6));

    class Bag { public Transform t; public Vector3 p, v; public int team, st, at = -1; public float spin, rest; public Kid by; public bool hit; }      // st 0 땅, 1 손, 2 날아감
    class Gourd_ { public Transform root; public Transform[] half = new Transform[2]; public Vector2 sway, swayV; public float yaw, yawV, hp = Full, open, openV, jolt; public Transform cloth; public float drop; public bool burst; public Vector3 At(Vector2 s) => new Vector3(0, H, 0); }
    readonly List<Bag> bags = new List<Bag>(); readonly Gourd_[] g = new Gourd_[2]; readonly float[] cool = new float[10], stoop = new float[10], stun = new float[10], think = new float[10]; readonly Vector2[] goal = new Vector2[10]; int won_ = -1, seam, thrown, hitN, stolen, hitDeok; float clock; bool live, steal; int loot; readonly Hwik hw = new Hwik(); float said;
    static Vector2 Pole(int t) => new Vector2(t == 0 ? -Off : Off, Cz); int Team_(Kid k) => Blue(k) ? 0 : 1; int Holds(Kid k) => bags.Count(b => b.by == k);

    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); phase = "모임"; talk.Hint(); Fresh_(); Build(); live = false; won_ = -1; seam = thrown = hitN = stolen = hitDeok = 0; clock = 0; steal = false; loot = 0; said = 4; hw.Clear(); for (int i = 0; i < 10; i++) { cool[i] = R(.2f, .8f); stoop[i] = stun[i] = 0; think[i] = 0; }
        foreach (var k in kid) { int t = Team_(k); int q = System.Array.IndexOf(t == 0 ? Cheong : Baek, k.id); float a = -Mathf.PI / 2 + (q - 2) * .62f; k.m.Stand(Pole(t) + Dir(a) * 2.75f, Mathf.Atan2(-Mathf.Sin(a), -Mathf.Cos(a))); k.skill = k.id == 0 ? .5f : t == 0 ? .34f : Mathf.Clamp01(.18f + hard + .05f * (q - 2)); Pose(k, .1f); goal[k.id] = k.m.p; }
        SamAt(new Vector2(0, 2.6f), Vector2.down); lookY = -Mathf.PI / 2; lookP = 0; cam.Cut(); Eye(true); hud.Tag("박 터뜨리기", "노란 줄을 맞히면 크게 벌어짐"); phase = "준비"; Sam("콩주머니 밟지 말고!"); for (float t = 0; t < 1.5f; t += Time.deltaTime) { Tick(true); yield return null; } Play(Whistle, .55f); Sam("시작!"); hud.Big("시작!", .6f, Gold); live = true; phase = "던지기"; gwan.Up(0, .8f, 2); gwan.Up(1, .8f, 2); gwan.clap[0] = gwan.clap[1] = .5f; Hints();
        while (won_ < 0) { clock += Time.deltaTime; Tick(false); if (g[0].burst) won_ = 0; else if (g[1].burst) won_ = 1; yield return null; }
        bool win = won_ == 0; score[won_] = 1; live = false; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {clock:0}초, 던짐 {thrown} 맞힘 {hitN} 노란 줄 {seam}, 남은 박 {g[0].hp:0}/{g[1].hp:0}, 뺏긴 것 {stolen} 덕배 맞힘 {hitDeok}"; yield return Burst(won_);
        yield return Team(win, win ? "우리 박이 먼저 터졌다!" : "백군 박이 먼저 터졌다", win ? new[] { "우리 박에 풀 너무 많이 발랐어. 누가 발랐어!", "점심시간이다! 됐어, 밥 먹어.", "아 한 대만 더 맞으면 됐는데." } : new[] { "내가 마지막에 맞힌 거야. 봤지?", "색종이 머리에 다 붙었다. 크크.", "너네 던지는 거 다 옆으로 가던데?" });
    }
    void Hints() => talk.Hint("Space", "콩주머니 줍기", "마우스", "박 쪽으로 휙", "WASD", "노란 줄 보이는 데로");

    void Build()
    {
        bags.Clear(); for (int t = 0; t < 2; t++)
        {
            var c = Pole(t); var o = new Gourd_(); g[t] = o; o.root = new GameObject("박").transform; o.root.SetParent(stage, false); set_.Add(o.root.gameObject); string A = t == 0 ? "bakA" : "bakB"; for (int i = 0; i < 2; i++) { o.half[i] = Part(A + i, Vector3.zero, null, o.root); } o.yaw = -90 + R(-30, 30); var line = Put("줄", Stuff.One.Rod, whiteMat, new Vector3(0, .16f, 0), o.root); line.localScale = new Vector3(.012f, .16f, .012f); var pole = Put("장대", Stuff.One.Rod, whiteMat, new Vector3(c.x + 1.15f, H * .5f + .18f, c.y)); pole.localScale = new Vector3(.075f, H * .5f + .18f, .075f); set_.Add(pole.gameObject); var bar = Put("가로대", Stuff.One.Rod, whiteMat, new Vector3(c.x + .55f, H + .33f, c.y)); bar.localScale = new Vector3(.045f, .66f, .045f); bar.localRotation = Quaternion.Euler(0, 0, 90); set_.Add(bar.gameObject);
            for (int i = 0; i < N; i++) { float a = i * 2.39996f, r = .55f + 1.55f * Mathf.Sqrt((i + .5f) / N); var p = c + Dir(a) * r + new Vector2(R(-.08f, .08f), R(-.08f, .08f)); var q = Prop(t == 0 ? "kongA" : "kongB", new Vector3(p.x, .034f, p.y), R(0, 360)); bags.Add(new Bag { t = q, p = new Vector3(p.x, .034f, p.y), team = t }); }
        }
    }

    // ── 박 ──
    Vector3 Core(int t) { var o = g[t]; return new Vector3(Pole(t).x + o.sway.x * .9f, H - .55f, Pole(t).y + o.sway.y * .9f); }
    void Swing(float dt)
    {
        for (int t = 0; t < 2; t++)
        {
            var o = g[t]; int n = Mathf.Max(1, Mathf.CeilToInt(dt / .01f)); float h = dt / n; for (int i = 0; i < n; i++) { o.swayV += (-o.sway * 11 - o.swayV * .55f) * h; o.sway += o.swayV * h; o.yawV *= Mathf.Exp(-.7f * h); o.yaw += o.yawV * h; float want = o.burst ? 78 : (1 - o.hp / Full) * 9; o.openV += ((want - o.open) * (o.burst ? 60 : 120) - o.openV * (o.burst ? 5 : 12)) * h; o.open += o.openV * h; } o.jolt = Mathf.MoveTowards(o.jolt, 0, dt * 5);
            var c = Pole(t); o.root.localPosition = new Vector3(c.x, H, c.y); var tilt = Quaternion.FromToRotation(Vector3.down, new Vector3(o.sway.x, -1, o.sway.y).normalized); o.root.localRotation = tilt * Quaternion.Euler(0, o.yaw, 0); for (int i = 0; i < 2; i++) { o.half[i].localRotation = Quaternion.Euler(0, 0, (i == 0 ? -1 : 1) * o.open); o.half[i].localScale = Vector3.one * (1 + .035f * o.jolt * Mathf.Sin(Time.time * 70)); }
            if (o.cloth) { o.drop = Mathf.MoveTowards(o.drop, 1, dt * 1.5f); float e = 1 - Mathf.Pow(1 - o.drop, 3); o.cloth.localScale = new Vector3(1.35f, 1.7f * e, 1); o.cloth.localPosition = new Vector3(c.x, H - .10f - .85f * e, c.y - .02f); o.cloth.localRotation = Quaternion.Euler(4 * Mathf.Sin(Time.time * 2.1f), 3 * Mathf.Sin(Time.time * 1.3f), 0); }
        }
    }
    // 이음매가 보는 쪽(d)에서 얼마나 정면인지. 1이면 노란 줄이 똑바로 보임
    float Face_(int t, Vector2 d) { float a = -(g[t].yaw) * Mathf.Deg2Rad; var f = new Vector2(Mathf.Sin(-a), Mathf.Cos(a)); return Mathf.Abs(Vector2.Dot(f, d.normalized)); }
    void Hit(Bag b, int t)
    {
        var o = g[t]; b.hit = true; var c = Core(t); var n = (b.p - c); var flat = new Vector2(n.x, n.z); var inn = new Vector2(b.v.x, b.v.z); var right = new Vector2(inn.y, -inn.x).normalized; float side = Vector2.Dot(flat, right) / Rad, face = Face_(t, inn); bool yel = Mathf.Abs(side) < .40f && face > .82f; float d = b.by == My ? yel ? 3.3f : .70f : (yel ? 2.1f : .62f) * (b.team == 1 ? Mathf.Lerp(1.0f, 1.5f, hard) : 1); if (b.team != t) d = 0; o.hp = Mathf.Max(0, o.hp - d); o.swayV += inn * .055f; o.yawV += side * -95 + R(-12, 12); o.jolt = 1; Sfx.Play(ear, Gourd, (b.by == My ? .8f : .34f) * Mathf.Clamp01(1.4f - (My.m.p - Pole(t)).magnitude / 11), yel ? .82f : R(1.0f, 1.2f));
        if (yel) Confetti(b.p, 7, .7f); else puffs.Spark(b.p, -b.v, 3); if (b.by == My) { hitN++; if (yel) { seam++; hud.bigX = 360; hud.Big("쩍!", .4f, Gold); Thud(.05f); cam.Punch(.35f); Rumble(.6f, .07f); } else { Rumble(.3f, .05f); cam.Shake(.05f); } } var nn = n.normalized; b.v = Vector3.Reflect(b.v, nn) * .22f + new Vector3(R(-.4f, .4f), -.2f, R(-.4f, .4f)); b.p = c + nn * (Rad + .05f); b.by = null;
        if (o.hp <= 0 && !o.burst && live) o.burst = true; else if (t == 0 && o.hp < 30 && said < 0) { said = 5; Shout(kid[3], "조금만 더!", "벌어졌어! 벌어졌어!"); } else if (t == 1 && o.hp < 30 && said < 0) { said = 5; Tell(Deok, "야 우리 거 터진다! 빨리빨리!", "거의 다 됐어!"); }
    }
    IEnumerator Burst(int w)
    {
        phase = "터짐"; talk.Hint(); Eye(false); son.Hide(); left.Hide(); cam.roll = 0; hud.Tag(); hud.bigX = 380; var c = Pole(w); Sfx.Play(ear, Split, 1); Sfx.Play(ear, Bang, .5f, .8f); Thud(.12f); cam.Shake(.5f); g[w].swayV += new Vector2(R(-1, 1), R(-1, 1)) * .5f; cam.To(new Vector3(c.x - .9f, 1.15f, c.y - 4.6f), new Vector3(c.x, 2.15f, c.y), 50, 0, .5f); cam.Cut(); var o = g[w]; o.cloth = Put("점심시간", Banner(), lunchMat, new Vector3(c.x, H, c.y)); set_.Add(o.cloth.gameObject); for (int i = 0; i < 4; i++) StartCoroutine(After(.05f + i * .16f, () => Confetti(new Vector3(c.x, H - .45f, c.y), 90, 1.5f))); hud.Big(w == 0 ? "터졌다!" : "백군 박 터졌다", 1.6f, w == 0 ? Gold : Pale); gwan.Up(w, 1, 4);
        foreach (var k in kid) { k.a.Off(); k.a.reachW = k.a.reachW2 = 0; k.f.crouch = 0; bool glad = Team_(k) == w; k.a.Face(glad ? 2 : 3); if (glad) { k.a.Go(Acting.Cheer, 3, .5f); StartCoroutine(Hop(k.a, 3)); } } for (float t = 0; t < 2.9f; t += Time.deltaTime) { float dt = Time.deltaTime; Swing(dt); Fly(dt); foreach (var k in kid) { k.want = Vector2.zero; k.m.v = Vector2.MoveTowards(k.m.v, Vector2.zero, 9 * dt); Aim(k.m, c - k.m.p, dt, 5); Pose(k, dt); } yield return null; }
    }
    static Mesh ban; static Mesh Banner() { if (ban) return ban; ban = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0) }, uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }, triangles = new[] { 0, 2, 1, 1, 2, 3 } }; ban.RecalculateNormals(); ban.RecalculateBounds(); return ban; }

    // ── 콩주머니 ──
    void Fly(float dt)
    {
        foreach (var b in bags)
        {
            if (b.st == 1) continue; if (b.st == 0) { b.rest += dt; continue; } int n = Mathf.Max(1, Mathf.CeilToInt(dt / .008f)); float h = dt / n; for (int i = 0; i < n && b.st == 2; i++)
            {
                b.v.y -= 9.8f * h; b.p += b.v * h; if (!b.hit) for (int t = 0; t < 2; t++) if (!g[t].burst && (b.p - Core(t)).magnitude < Rad + .045f) { Hit(b, t); break; }
                // 덕배든 누구든 맞음
                foreach (var k in kid) { if (k == b.by || stun[k.id] > 0) continue; var d = new Vector2(b.p.x, b.p.z) - k.m.p; float y = b.p.y - k.a.hop; if (d.sqrMagnitude > .026f || y > 1.32f * k.scale || y < .25f) continue; bool from = b.by == My && k == Deok; if (b.hit && b.v.magnitude < 1.2f) continue; b.v = new Vector3(d.x * 4, .8f, d.y * 4); Bonk(k, b.by, b.hit); b.hit = true; b.by = null; break; }
                if (b.p.y < .034f) { b.p.y = .034f; if (b.v.y < -1.2f) { Sfx.Play(ear, Kong, .22f * Mathf.Clamp01(1.3f - (My.m.p - new Vector2(b.p.x, b.p.z)).magnitude / 7), R(.9f, 1.2f)); puffs.Dust(new Vector2(b.p.x, b.p.z), .18f, 2); } b.v = new Vector3(b.v.x * .42f, -b.v.y * .14f, b.v.z * .42f); if (b.v.magnitude < .35f) { b.st = 0; b.rest = 0; b.by = null; b.hit = false; } }
            }
            b.t.localPosition = b.p; b.spin += dt * b.v.magnitude * 160; b.t.localRotation = b.st == 0 ? Quaternion.Euler(0, b.spin, 0) : Quaternion.Euler(b.spin, b.spin * .6f, 0);
        }
    }
    void Bonk(Kid k, Kid by, bool fell)
    {
        Sfx.Play(ear, Kong, .7f * Near(k), .9f); k.a.Kick(12, 90); k.a.Face(3); StartCoroutine(After(.6f, () => { if (live) k.a.Face(0); })); if (fell) { stun[k.id] = .22f; if (k == My) { cam.Shake(.12f); if (Random.value < .5f) Tell(My, "아야.", "머리에 떨어졌어."); } return; }
        stun[k.id] = k == My ? .5f : .9f; puffs.Dust(k.m.p, .5f, 5); if (by == My && !Blue(k)) { hitDeok++; Thud(.07f); hud.bigX = 340; hud.Big(k == Deok ? "덕배 맞음!" : "맞음!", .6f, Gold); cam.Punch(.3f); } if (k == Deok) { foreach (var q in bags.Where(q => q.by == Deok).ToArray()) Loose(q, k); steal = false; loot = 0; Tell(Deok, "야! 사람한테 던지면 반칙이지!", "아! 박에다 던지라고!", "선생님, 얘가 나한테 던져요!"); }
    }
    void Loose(Bag b, Kid k) { b.st = 2; b.hit = true; b.by = null; b.v = new Vector3(R(-1, 1), R(.8f, 1.5f), R(-1, 1)); }
    bool Pick(Kid k, float far, int team = -1)
    {
        if (stoop[k.id] > 0 || Holds(k) >= 3) return false; Bag b = null; float s = far; foreach (var q in bags) if (q.st == 0 && (team < 0 || q.team == team)) { float d = (new Vector2(q.p.x, q.p.z) - k.m.p).magnitude; if (d < s) { s = d; b = q; } } if (b == null) return false; stoop[k.id] = .26f; int n = Holds(k); b.st = 1; b.by = k; b.at = n; b.hit = false; k.a.reach = W(b.p); Snd("rustle", .22f * Near(k), 1.4f); return true;
    }
    // 품에 안은 것. 왼팔에 차곡차곡, 던질 것은 오른손에
    void Hold(Kid k, float dt)
    {
        int i = 0; var T = k.a.transform; bool any = false; foreach (var b in bags) { if (b.by != k || b.st != 1) continue; any = true; var at = i == 0 && stoop[k.id] <= 0 ? L(k.a.Palm) + new Vector3(0, .01f, 0) : L(T.position + T.rotation * new Vector3(-.075f + .045f * (i % 2), .60f + .050f * (i / 2) + .012f * i, .155f + .02f * (i % 2)) * k.scale); b.p = Vector3.Lerp(b.p, at, 1 - Mathf.Exp(-24 * dt)); b.t.localPosition = b.p; b.t.localRotation = Quaternion.Euler(20 * i, k.a.transform.eulerAngles.y + 40 * i, 12); i++; }
        if (any && k.a.want < .5f) { k.a.reach2 = T.position + T.rotation * new Vector3(-.03f, .57f, .19f) * k.scale; k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, i > 1 ? 1 : 0, dt * 7); } else k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 0, dt * 7);
        if (stoop[k.id] > 0) { stoop[k.id] -= dt; k.f.crouch = Mathf.Lerp(k.f.crouch, .62f, 1 - Mathf.Exp(-22 * dt)); k.a.reachW = Mathf.MoveTowards(k.a.reachW, 1, dt * 14); } else { k.f.crouch = Mathf.Lerp(k.f.crouch, 0, 1 - Mathf.Exp(-14 * dt)); k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 8); }
    }
    // aim은 노리는 자리, err는 옆으로 빗나가는 각도
    void Throw(Kid k, Vector3 aim, float err, float fast)
    {
        var b = bags.FirstOrDefault(q => q.by == k && q.st == 1); if (b == null || cool[k.id] > 0) return; cool[k.id] = k == My ? .20f : R(.45f, .8f); k.a.Go(Up1, 6.5f, .55f); StartCoroutine(After(.26f, () => k.a.Off())); if (k == My) thrown++; var from = new Vector3(k.m.p.x, 1.22f * k.scale, k.m.p.y) + F3(k.m.Fore) * .20f; var d = aim - from; float c = Mathf.Cos(err), s = Mathf.Sin(err); d = new Vector3(d.x * c - d.z * s, d.y, d.x * s + d.z * c); float flat = new Vector2(d.x, d.z).magnitude, tt = Mathf.Clamp(flat / fast, .26f, .9f); b.v = new Vector3(d.x / tt, d.y / tt + 4.9f * tt, d.z / tt); b.p = from; b.st = 2; b.hit = false; b.spin = R(0, 300); Snd("hwik", .35f * Near(k), R(.9f, 1.2f)); foreach (var q in bags) if (q.by == k && q.st == 1) q.at--;
    }

    // ── 한 장 ──
    void Tick(bool calm)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); said -= dt; for (int i = 0; i < 10; i++) { cool[i] -= dt; stun[i] -= dt; } if (!calm) Mine(dt); else { Turn_(); My.want = Vector2.zero; }
        foreach (var k in kid) { if (k != My) { if (calm) k.want = Vector2.zero; else Think(k, dt); } if (stoop[k.id] > 0 || stun[k.id] > 0) k.want = Vector2.zero; float sp = 1 - .09f * Holds(k); k.want *= sp; Drive(k, dt, 11); Around(k); if (k == My) { var to = Core(0); Aim(k.m, k.want.sqrMagnitude > .2f ? k.want : Ahead, dt, 12); } else if (k.want.sqrMagnitude > .2f) Aim(k.m, k.want, dt, 10); else Aim(k.m, Pole(Team_(k)) - k.m.p, dt, 9); k.f.lookWide = 120; k.f.lookTilt = 40; Hold(k, dt); Pose(k, dt); }
        Bump(.18f); Swing(dt); Fly(dt); float near = (My.m.p - Pole(0)).magnitude; close = Mathf.Lerp(close, 1, dt); View(dt, 0); if (!calm) hud.Tag($"우리 박 {Mathf.CeilToInt(g[0].hp)}, 백군 박 {Mathf.CeilToInt(g[1].hp)}", steal && Holds(Deok) > 0 ? "덕배가 우리 콩주머니 훔쳐 간다!" : Holds(My) == 0 ? "콩주머니 없음" : $"콩주머니 {Holds(My)}개");
    }
    void Around(Kid k) { for (int t = 0; t < 2; t++) { var c = Pole(t) + new Vector2(1.15f, 0); var d = k.m.p - c; float q = d.magnitude; if (q < .28f && q > 1e-3f) k.m.p = c + d / q * .28f; } }
    void Mine(float dt)
    {
        var to = Core(0); if (!MouseOn) Turn_(.8f); My.want = Keys(3.1f); if ((Down(Key.Space) || Down(Key.E)) && !Pick(My, .95f) && Holds(My) >= 3) Say(0, "다 못 들어."); if (Holds(My) == 0 && MouseHit && !Pick(My, .8f)) hw.Clear();
        // 화면에서 손부터 박까지가 휙 할 방향. 덕배가 더 가까운 방향이면 덕배한테
        var cm = cam.GetComponentInChildren<Camera>(); Vector2 Scr(Vector3 p) { var q = cm.WorldToScreenPoint(W(p)); return q.z > .1f ? new Vector2(q.x, q.y) / Screen.height : new Vector2(9, 9); } var h0 = Scr(new Vector3(My.m.p.x, 1.05f, My.m.p.y)); var dir = Scr(to) - h0; bool see = dir.magnitude < 3; if (!see) dir = Vector2.up; dir.Normalize(); if (Holds(My) == 0) { hw.Clear(); return; } var push = stroke; if (!hw.Step(push, stroke.sqrMagnitude > 1e-8f && Mathf.Abs(Vector2.Dot(stroke.normalized, dir)) < .35f && !hw.Going ? stroke.normalized : dir, Real.Dt)) return;
        var way = (dir + new Vector2(dir.y, -dir.x) * hw.side).normalized; Kid foe = null; float best = .93f; foreach (var k in kid) if (!Blue(k) && Gap(My, k) < 5) { var q = Scr(V3(k.m.p, .8f)) - h0; if (q.magnitude > 3) continue; float a = Vector2.Dot(q.normalized, way) + (k == Deok ? .02f : 0); if (a > best && a > Vector2.Dot(dir, way) + .02f) { best = a; foe = k; } }
        if (foe != null) { Aim(My.m, foe.m.p - My.m.p, 1, 99); Throw(My, V3(foe.m.p + foe.m.v * .25f, .85f), Bell() * .02f, 9); } else { Aim(My.m, new Vector2(to.x, to.z) - My.m.p, 1, 99); Throw(My, to + new Vector3(0, R(-.10f, .10f), 0), -hw.side * .34f, Mathf.Lerp(4.6f, 7.5f, hw.power)); } Rumble(.2f, .04f);
    }
    // ── 애들 머리 ──
    void Think(Kid k, float dt)
    {
        int t = Team_(k), id = k.id; var c = Pole(t); think[id] -= dt; k.want = Vector2.zero; if (stun[id] > 0) return; int n = Holds(k);
        if (k == Deok) { if (!steal && n == 0 && clock > 6 && Random.value < dt * (.05f + .10f * hard)) { steal = true; loot = 0; } if (steal) { if (loot < 2 && n < 3) { var b = bags.Where(q => q.st == 0 && q.team == 0).OrderBy(q => (new Vector2(q.p.x, q.p.z) - k.m.p).sqrMagnitude).FirstOrDefault(); if (b == null) { steal = false; return; } var p = new Vector2(b.p.x, b.p.z); if ((p - k.m.p).magnitude < .42f) { if (Pick(k, .6f, 0)) { loot++; if (loot == 1 && Near(k) > .4f) Tell(Deok, "이거 안 쓰는 거지?", "잠깐만 빌려 가는 거야!", "떨어진 건 임자 없거든?"); } } else k.want = Route(k.m.p, p) * 3.0f; } else if ((k.m.p - Pole(1)).magnitude > 2.0f) k.want = Route(k.m.p, Pole(1)) * 2.8f; else { foreach (var b in bags) if (b.by == k) { b.team = 1; stolen++; } steal = false; } return; } }
        int want = 1 + (id * 7 + Mathf.FloorToInt(clock / 5)) % 3; if (n == 0 || stoop[id] > -.05f && n < want && goal[id] == Vector2.zero) { goal[id] = Vector2.zero; var b = bags.Where(q => q.st == 0 && q.rest > .1f && q.team == t).OrderBy(q => (new Vector2(q.p.x, q.p.z) - k.m.p).sqrMagnitude + (kid.Any(o => o != k && (o.m.p - new Vector2(q.p.x, q.p.z)).sqrMagnitude < .12f) ? 2 : 0)).FirstOrDefault(); if (b == null) { if (n == 0) return; } else { var p = new Vector2(b.p.x, b.p.z); if ((p - k.m.p).magnitude < .40f) { Pick(k, .55f, t); if (Holds(k) >= want) think[id] = 0; } else k.want = (p - k.m.p).normalized * 2.6f; if (Holds(k) < want) return; } }
        if (goal[id] == Vector2.zero || think[id] < -3.5f) { float a = Random.value < .25f + .55f * k.skill ? Seam(t, k) : R(0, 6.28f); goal[id] = c + Dir(a) * R(1.35f, 2.0f); think[id] = R(.1f, .5f); } var d = goal[id] - k.m.p; if (d.magnitude > .22f && think[id] > -2.2f) { k.want = d.normalized * Mathf.Min(2.6f, .6f + d.magnitude * 3); return; } if (cool[id] > 0) return; Throw(k, Core(t), Bell() * Mathf.Lerp(.30f, .10f, k.skill), 5.2f); if (Holds(k) == 0) goal[id] = Vector2.zero;
    }
    float Seam(int t, Kid k) { var o = g[t]; float a = o.yaw * Mathf.Deg2Rad; var f = new Vector2(Mathf.Sin(a), Mathf.Cos(a)); if (Vector2.Dot(f, k.m.p - Pole(t)) < 0) f = -f; return Mathf.Atan2(f.y, f.x) + R(-.25f, .25f); }
    protected override void Wipe() { bags.Clear(); foreach (var k in kid) k.f.lookTilt = 24; base.Wipe(); }

    float rest_; bool swing; Vector2 sw; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; if (phase != "던지기") return; var c = Pole(0); int n = Holds(My); if (n < (skill > .6f ? 3 : 2) && (n == 0 || !swing)) { swing = false; var b = bags.Where(q => q.st == 0 && q.team == 0).OrderBy(q => (new Vector2(q.p.x, q.p.z) - My.m.p).sqrMagnitude).FirstOrDefault(); if (b != null) { var p = new Vector2(b.p.x, b.p.z); mv = LookTo(c - My.m.p, .1f) * .6f; if ((p - My.m.p).magnitude < .6f) { kSpace = Time.frameCount % 6 < 2; if (n == 0) return; } else { Press((p - My.m.p).normalized); return; } } }
        swing = true; var at = c + Dir(skill > .45f ? Seam(0, My) : Mathf.Atan2(My.m.p.y - c.y, My.m.p.x - c.x)) * 1.9f; if ((at - My.m.p).magnitude > .45f && skill > .45f && rest_ < 1.2f) { rest_ += Time.deltaTime; Press((at - My.m.p).normalized); mv = LookTo(c - My.m.p, .1f) * .6f; return; } var cm = cam.GetComponentInChildren<Camera>(); var s = cm.WorldToScreenPoint(W(Core(0))); var h = cm.WorldToScreenPoint(W(new Vector3(My.m.p.x, 1.05f, My.m.p.y))); if (s.z < .1f || Mathf.Abs(s.x / Screen.width - .5f) > .4f) { mv = LookTo(c - My.m.p, .1f); return; }
        rest_ += Time.deltaTime; float wait = Mathf.Lerp(1.9f, 1.3f, skill); if (rest_ < wait) { sw = ((Vector2)(s - h)).normalized; float e = Bell() * Mathf.Lerp(.38f, .08f, skill); sw = new Vector2(sw.x * Mathf.Cos(e) - sw.y * Mathf.Sin(e), sw.x * Mathf.Sin(e) + sw.y * Mathf.Cos(e)); if ((sw - ((Vector2)(s - h)).normalized).magnitude < 2 && Time.frameCount % 30 != 0) { } return; } mv = sw * Hwik.Speed(.6f) * Mathf.Max(.004f, Time.deltaTime) / .0004f; if (rest_ > wait + .10f) rest_ = wait - Mathf.Lerp(.7f, .32f, skill); if (n == 0) swing = false;
    }
}
