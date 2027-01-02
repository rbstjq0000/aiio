using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 끈끈이 낚아채기. 교실 책상에 마주 앉아 가운데 툭 떨어진 걸 둘이 동시에 노림. 다섯 개 먼저
// 마우스가 곧 손: 뒤로 당겼다 휙, 딱 멈추면 채찍처럼 세게 붙음. 팽팽할 때 확 채면 물건이 날아오고, 손을 대고 눌러서 받음
// 둘 다 붙으면 줄다리기. 코 푼 휴지는 낚으면 하나 깎임. 키보드: A D 몸 기울이기, Space 줄 감기, R 침 바르기
public class Kkeun : Noli
{
    public Material[] gelMat; public Transform chair0, chair1; Vector3 c0; [HideInInspector] public KkeunRule rule; const int Wad = 5; const float Zoom = 1.25f;
    static readonly string[] Kind = { "coin", "candy", "note", "ring", "dice", "wad" }, Name_ = { "동전", "사탕", "쪽지", "반지", "주사위", "코 푼 휴지" }; Transform[] pool; MaterialPropertyBlock mb; readonly Vector3[] show = new Vector3[KkeunRule.Rope + 1];
    public enum Do { Ready, Fly, Pull, Catch }
    // 한 사람 몫. 자리는 다 자기 쪽에서 본 것
    public class Side_
    {
        public int w; public KkeunRule rule; public Do at; public Vector3 g, g0; public Vector2 move, sp, sum; public readonly Queue<(float t, Vector2 d)> trail = new Queue<(float, Vector2)>(); public bool grip, was, jerked; public float peak, swing, deep, kick, jam, lick, t, clean = 1, squash, fat, reel;
        public Mesh m; public Vector3[] v, n, ov, on; public Transform o; public MeshRenderer r; public Cord cord; public float dir; public int[] at3; public float[] w3; public Vector3[] o3, n3; public string feel = "";
        public Do seen; public float bt, react, err, pow, snap, slip, press, late; public bool brave, plan, wind;      // 두는 손
    }
    [HideInInspector] public readonly Side_[] s = new Side_[2]; readonly List<KkeunRule.Item> items = new List<KkeunRule.Item>(); KkeunRule.Item it; Transform see; float landed, lean, leanTo, spin; int took, brainFor, round; bool live, duoWas; Vector3 chase; float chaseT; float duoAt; AudioSource gum;
    public int snags, catches, tugs; readonly List<(Transform t, Vector3 to)> prize = new List<(Transform, Vector3)>(); static readonly Vector3 Hand = new Vector3(KkeunRule.Base.x, KkeunRule.Base.y, -.05f), Grab = new Vector3(-.262f, .120f, 0);

    protected override string[] Hello => new[] { "야, 나 끈끈이 샀다. 이거 천장에도 붙어.", "야, 끈끈이 손 하나 남은 거 내가 샀다. 부럽냐?" }; protected override string[] Again => new[] { "내 거 물에 씻어 왔다. 다시 해.", "야, 니 거 먼지부터 떼고 와." }; protected override Acting.Pose Rest => Hak.Idle_; protected override int Goal => 5; protected override float Big => .80f;
    protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(stand + .02f, 0, -.55f) };
    static Vector3 S(int w, Vector3 p) => w == 0 ? p : new Vector3(-p.x, p.y, -p.z);

    protected override void Set()
    {
        mb = new MaterialPropertyBlock(); c0 = chair0 ? chair0.localPosition : Vector3.zero; pool = new Transform[Kind.Length]; for (int k = 0; k < Kind.Length; k++) { pool[k] = Part(Kind[k], Vector3.zero); pool[k].localScale = Vector3.one * Zoom; pool[k].gameObject.SetActive(false); }
        for (int w = 0; w < 2; w++) { var a = Shape("kk" + w); var e = new Side_ { w = w, ov = a.vertices, on = a.normals, m = Instantiate(a) }; e.v = new Vector3[e.ov.Length]; e.n = new Vector3[e.ov.Length]; e.m.MarkDynamic(); e.m.bounds = new Bounds(Vector3.zero, Vector3.one * 8); e.o = Put("끈끈이" + w, e.m, partMat, Vector3.zero); e.r = e.o.GetComponent<MeshRenderer>(); e.dir = a.bounds.max.z > -a.bounds.min.z ? 1 : -1; e.cord = new Cord(stage, gelMat[w], KkeunRule.Rope + 1); e.o.gameObject.SetActive(false); Skin(e); s[w] = e; }
    }
    protected override void Side(float sec) => cam.To(new Vector3(-.05f, .62f, 1.6f), new Vector3(0, .24f, 0), 42, sec);      // 창가 벽 반대쪽에서
    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    void Look(float sec, float close = 0) => cam.To(Vector3.Lerp(new Vector3(-.545f, .440f, .050f + leanTo * .16f), new Vector3(-.560f, .440f, .060f + leanTo * .16f), close), new Vector3(Mathf.Lerp(-.075f, chase.x * .6f - .070f, close), close * chase.y * .8f, leanTo * .03f), Mathf.Lerp(38, 36, close), sec, .1f);

    // ── 그리기 ── 살을 가까운 점 셋에 매달아서 휘고 늘어나고 가늘어지게 함
    static readonly int[] From = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 8, 10, 10, 12, 12, 14, 14, 16, 16 }, Next = { 2, 4, 5, 7, 8, 10, 12, 14, 9, 9, 11, 11, 13, 13, 15, 15, 17, 17 };
    static void Skin(Side_ e)
    {
        const int H = KkeunRule.Hand; var R = KkeunRule.Rest; int c = e.ov.Length; e.at3 = new int[c * 3]; e.w3 = new float[c * 3]; e.o3 = new Vector3[c * 3]; e.n3 = new Vector3[c * 3]; var d2 = new float[H];
        for (int j = 0; j < c; j++)
        {
            var o = e.ov[j]; var q = new Vector2(o.x * e.dir, o.z * e.dir); var r = e.on[j]; var rn = new Vector2(r.x * e.dir, r.z * e.dir); for (int i = 0; i < H; i++) d2[i] = (R[i] - q).sqrMagnitude; float sum = 0;
            for (int k = 0; k < 3; k++) { int b = 0; for (int i = 1; i < H; i++) if (d2[i] < d2[b]) b = i; float w = 1 / Mathf.Pow(d2[b] + 4e-6f, 1.6f); d2[b] = 9; var f = (R[Next[b]] - R[From[b]]).normalized; var s = new Vector2(f.y, -f.x); var u = q - R[b]; int z = j * 3 + k; e.at3[z] = b; e.w3[z] = w; sum += w; e.o3[z] = new Vector3(Vector2.Dot(u, s), o.y - KkeunRule.Skin, Vector2.Dot(u, f)); e.n3[z] = new Vector3(Vector2.Dot(rn, s), r.y, Vector2.Dot(rn, f)); }
            for (int k = 0; k < 3; k++) e.w3[j * 3 + k] /= sum;
        }
    }
    readonly Vector3[] bp = new Vector3[KkeunRule.Hand], bt = new Vector3[KkeunRule.Hand], bn = new Vector3[KkeunRule.Hand], bs = new Vector3[KkeunRule.Hand]; readonly float[] thin = new float[KkeunRule.Rope + 1];
    void Paint(Side_ e)
    {
        var rule = e.rule; const int H = KkeunRule.Hand, L = KkeunRule.Rope; var side = S(e.w, rule.Sd); for (int i = 0; i < H; i++) bp[i] = S(e.w, rule.p[L + i]);
        e.fat = Mathf.Lerp(e.fat, e.squash, 1 - Mathf.Exp(-30 * Time.deltaTime)); e.squash = Mathf.MoveTowards(e.squash, rule.Stuck ? .22f : 0, Time.deltaTime * 4); float hy = 1.25f - e.fat * .70f, wx = 1 + e.fat * .20f;
        for (int i = 0; i < H; i++) { var d = bp[Next[i]] - bp[From[i]]; float l = d.magnitude, st = Mathf.Clamp(l / (KkeunRule.Rest[Next[i]] - KkeunRule.Rest[From[i]]).magnitude, .6f, 4), th = 1 / Mathf.Sqrt(st); d /= Mathf.Max(l, 1e-6f); var n = Vector3.Cross(d, side); n = n.sqrMagnitude > 1e-6f ? n.normalized : S(e.w, rule.Up); bt[i] = d * st; bn[i] = n * (hy * th); bs[i] = Vector3.Cross(n, d) * (wx * th); }
        for (int j = 0; j < e.ov.Length; j++) { var q = Vector3.zero; var nn = Vector3.zero; for (int k = 0; k < 3; k++) { int z = j * 3 + k, b = e.at3[z]; float w = e.w3[z]; var o = e.o3[z]; q += (bp[b] + bs[b] * o.x + bn[b] * o.y + bt[b] * o.z) * w; var r = e.n3[z]; nn += (bs[b] * r.x + bn[b] * r.y + bt[b] * r.z) * w; } e.v[j] = q; e.n[j] = nn; }
        e.m.vertices = e.v; e.m.normals = e.n; e.o.gameObject.SetActive(true); for (int i = 0; i <= L; i++) { show[i] = S(e.w, rule.p[i]); float a = i == 0 ? 1 : (rule.p[i] - rule.p[i - 1]).magnitude / KkeunRule.Seg; thin[i] = .0014f / Mathf.Sqrt(Mathf.Clamp(a, .7f, 7)); }
        e.cord.Draw(show, i => (i > 0 && i < L ? (thin[i] + thin[i + 1]) * .5f : i == 0 ? .0018f : thin[i]) + (i > L - 4 ? .0006f * (i - L + 4) : 0));
        mb.SetColor("_BaseColor", Color.Lerp(Color.white, new Color(.62f, .58f, .52f), (1 - e.clean) * 1.3f)); e.r.SetPropertyBlock(mb);
        if (e.w == 0) { float rt = Mathf.Clamp01((rule.Ratio - .45f) / .6f) * (e.at == Do.Pull ? 1 : 0); son.Put(W(e.g + (Vector3)Random.insideUnitCircle * (.0016f * rt * rt)), stage.TransformDirection(Vector3.right), e.at == Do.Catch && !e.grip ? Son.Cup : Son.Pinch, -22, 24, Son.Pinch); }
        else { him.reachW = Mathf.MoveTowards(him.reachW, 1, Time.deltaTime * 6); him.reach = W(S(1, e.g)) + Vector3.up * .015f; }
    }
    void Thing(float dt)
    {
        if (see && it != null && it.state == 1) { see.localPosition = it.p; var e = s[0].rule.held == it ? s[0] : s[1]; var up = it.p.y < .003f || s[0].rule.held == it && s[1].rule.held == it ? Vector3.up : S(e.w, e.rule.Up); if (up.y < 0 && it.p.y < .02f) up = Vector3.up; see.localRotation = Quaternion.Slerp(see.localRotation, Quaternion.FromToRotation(see.localRotation * Vector3.up, up) * see.localRotation, 1 - Mathf.Exp(-18 * dt)); spin = 0; } else if (see && it != null && it.state != 3) { see.localPosition = it.p; bool air = it.state == 5 || it.state == 2 && it.p.y > .004f; if (air) { spin = Mathf.MoveTowards(spin, 620, dt * 4000); see.localRotation = Quaternion.AngleAxis(spin * dt, new Vector3(.4f, .5f, .8f).normalized) * see.localRotation; } else { spin = 0; see.localRotation = Quaternion.Slerp(see.localRotation, Quaternion.Euler(0, see.localEulerAngles.y, 0), 1 - Mathf.Exp(-22 * dt)); } }
        foreach (var q in prize) { q.t.localPosition = Vector3.Lerp(q.t.localPosition, q.to, 1 - Mathf.Exp(-12 * dt)); q.t.localRotation = Quaternion.Slerp(q.t.localRotation, Quaternion.identity, 1 - Mathf.Exp(-12 * dt)); }
    }
    void Gum(float dt) { if (!gum) { gum = gameObject.AddComponent<AudioSource>(); gum.clip = Sfx.Clip("stretch"); gum.loop = true; gum.spatialBlend = 0; gum.volume = 0; } var e = s[0]; float r = Mathf.Clamp01(e.rule.Ratio), v = r > .12f && e.at == Do.Pull ? .10f + .42f * r * r : 0; gum.volume = Mathf.MoveTowards(gum.volume, v, dt * 6); gum.pitch = Mathf.Lerp(.65f, 1.9f, r); if (gum.volume > 0 && !gum.isPlaying) gum.Play(); else if (gum.volume <= 0 && gum.isPlaying) gum.Stop(); }
    float eolT; IEnumerator Freeze(float sec, float slow = .04f) { pace = slow; eolT = Real.Now + sec; yield return new RealWait(sec); pace = 1; }

    // ── 손 ──
    public const float Lo = .25f, Hi = 1.6f;
    // 덕배 솜씨 0~1. 처음엔 만만하게 시작해서 이기면 세지고 지면 확 약해짐. 한 판 안에서도 앞서면 봐주고 뒤지면 정신 차림
    public static float hard = .10f; float Now => Mathf.Clamp01(hard + .05f * (score[0] - score[1]));
    // 손이 화면에서 마우스 간 쪽으로 마우스 간 만큼 감. 카메라가 돌아가 있거나 비스듬해도 같게
    Camera lens; Vector2 ax, ay; const float Gain = 1.05f;
    void Axes()
    {
        if (!lens) lens = cam.GetComponentInChildren<Camera>(); if (!lens) lens = Camera.main; var c = lens.transform; var v = W(s[0].g) - c.position; var up = stage.up; float k = 2 * Mathf.Clamp(Vector3.Dot(v, c.forward), .28f, .6f) * Mathf.Tan(lens.fieldOfView * Mathf.Deg2Rad * .5f) / 1080 * Gain, fall = Mathf.Min(Vector3.Dot(v, up), -.45f * v.magnitude);
        Vector2 Flat(Vector3 d) { d *= k; d -= v * (Vector3.Dot(d, up) / fall); d = stage.InverseTransformVector(d); return new Vector2(d.x, d.z); } ax = Flat(c.right); ay = Flat(c.up);
    }
    void Read(Side_ e, float dt)
    {
        e.was = e.grip; Vector2 a; if (e.w == 0) { a = Pad.Stroke(); e.grip = Held; if (Pad.Tap && e.at == Do.Pull) e.wind = true; } else { var mv = Vector2.zero; bool pr = false; float wh = 0; brainFor = 1; e.late = Mathf.Lerp(.85f, 0, Now); Brain(Mathf.Lerp(.15f, .95f, Now), 0, ref mv, ref pr, ref wh); brainFor = 0; a = mv * .0004f * (dt * 60); e.grip = pr; }
        if (e.w == 0) { Axes(); a /= .0004f; e.move = ax * a.x + ay * a.y; } else e.move = Turned(a); e.trail.Enqueue((Time.time, e.move)); while (e.trail.Count > 0 && Time.time - e.trail.Peek().t > .06f) e.trail.Dequeue(); var u = Vector2.zero; float w = 0; foreach (var q in e.trail) if (Time.time - q.t < .026f) { u += q.d; w += dt; } e.sp = u / Mathf.Max(w, .012f); e.jam -= dt; e.t += dt;
    }
    void To(Side_ e, Do at) { e.at = at; e.t = 0; e.deep = e.swing = 0; e.jerked = false; if (at == Do.Ready) e.rule.Ready(); if (e.w == 0) Tip(); }
    void Tip() { var e = s[0]; if (!live) { talk.Hint(); return; } if (e.at == Do.Ready) { if (e.clean < .6f) talk.Hint("마우스", "앞으로 던지기", "R", "침 바르기"); else talk.Hint("마우스", "앞으로 던지기"); } else if (e.at == Do.Pull) talk.Hint("마우스", "뒤로 채기"); else if (e.at == Do.Catch) talk.Hint("마우스", "좌우로 받기"); else talk.Hint(); }

    void Act(Side_ e, float dt)
    {
        ref var g = ref e.g; var m = e.move; bool mine = e.w == 0; switch (e.at)
        {
            case Do.Ready:
                if (e.lick <= 0 && e.clean < .8f && (mine ? Pad.Sneak : !live && e.clean < .55f)) { e.lick = .7f; Snd("dip", .4f, 1.5f); if (mine) Malhae(1, "침", true); else Malhae(1, "제침"); }
                if (e.lick > 0) { e.lick -= dt; e.clean = Mathf.MoveTowards(e.clean, 1, dt * 1.1f); g = Vector3.Lerp(g, new Vector3(-.27f, .19f, 0), 1 - Mathf.Exp(-9 * dt)); return; }
                if (mine) { Roam(e, dt); if (it == null || it.state >= 3 || !live) { e.swing = 0; return; } } else { g.z = Mathf.Clamp(g.z + m.y, -.14f, .12f); g.y = Mathf.Lerp(g.y, Hand.y + .05f * Mathf.Clamp01((Hand.x - g.x) / .08f), 1 - Mathf.Exp(-18 * dt)); }
                if (!mine && !e.grip) { e.deep = e.swing = 0; g.x = Mathf.Lerp(g.x, Hand.x, 1 - Mathf.Exp(-12 * dt)); return; }
                if (!mine) { g.x = Mathf.Clamp(g.x + m.x, -.310f, -.145f); e.deep = Mathf.Max(e.deep, Hand.x - g.x); if (e.deep < .018f) return; }
                // 휘두르는 동안 손은 마우스 그대로. 빠르기가 꺾이는 순간 놓임
                if (e.swing <= 0) { if (e.sp.x < (mine ? Toss : Lo) || mine && e.sp.x < Mathf.Abs(e.sp.y) * .8f) return; e.swing = 1e-4f; e.peak = 0; e.sum = Vector2.zero; } e.swing += dt; e.sum += m; e.peak = Mathf.Max(e.peak, e.sp.x); bool stop = e.sp.x < e.peak * .62f; if (!stop && e.swing < (mine ? .07f : .11f) && (mine || g.x < -.150f)) return;
                float pw = mine ? Mathf.InverseLerp(Toss * .9f, 3.2f, e.peak) : Mathf.InverseLerp(Lo, Hi, e.peak), side = mine ? Mathf.Clamp(e.sum.y / Mathf.Max(.001f, e.sum.x), -1, 1) : Mathf.Clamp(e.sum.y / Mathf.Max(.001f, e.sum.x) * .7f, -.5f, .5f); e.rule.crisp = stop ? Mathf.Clamp01(1.15f - Mathf.Max(0, e.sp.x) / e.peak) : .15f; if (mine) e.rule.crisp = Mathf.Max(e.rule.crisp, .35f + .5f * pw); e.feel = $"휘두름 {e.peak:0.00} 멈춤 {e.rule.crisp:0.0}"; Snd("hwik", (mine ? .28f : .18f) + .42f * pw, .85f + .55f * pw); var to = Reach(e, side, pw); e.rule.Launch(to.x, to.y); if (!mine) him.Kick(1, -.5f); To(e, Do.Fly); return;
            case Do.Fly: if (mine) { g.x = Mathf.Clamp(g.x + m.x, Back, Front); if (g.x > -.200f) g.x = Mathf.Lerp(g.x, -.200f, 1 - Mathf.Exp(-9 * dt)); g.z = Mathf.Clamp(g.z + m.y, -.16f, .14f); } else { g.x = Mathf.Lerp(g.x, -.215f, 1 - Mathf.Exp(-9 * dt)); g.z = Mathf.Clamp(g.z + m.y * .4f, -.14f, .10f); } g.y = Mathf.Lerp(g.y, .085f, 1 - Mathf.Exp(-14 * dt)); if (e.rule.Stuck || e.rule.held != null) To(e, Do.Pull); else if (e.t > .55f) To(e, Do.Ready); return;
            case Do.Pull:
                float rr = Mathf.Clamp01(e.rule.Ratio); if (e.wind) { e.wind = false; if (e.rule.Wind()) { Snd("jjuk", mine ? .22f : .12f, 1.5f); e.kick += .12f; } }
                if (e.jerked && e.sp.x > (mine ? -.70f : -.3f)) e.jerked = false; if (!e.jerked && e.t > .08f && e.sp.x < (mine ? -1.0f : -.85f) && e.rule.held != null && (!e.rule.duo || Time.time - duoAt > .30f)) { e.jerked = true; Yank(e); if (e.at != Do.Pull) return; }
                float heavy = m.x < 0 ? mine ? Jjon.Heavy(1.5f * rr * rr + (e.rule.duo ? .5f : 0)) : 1 - .62f * rr : 1; e.kick *= Mathf.Exp(-13 * dt); g.x = Mathf.Clamp(g.x + m.x * heavy - e.kick * (mine ? .4f : 1) * dt, mine ? Back : -.330f, -.17f); g.z = Mathf.Clamp(g.z + m.y * (mine ? 1 : 1 - .4f * rr), -.18f, .18f); g.y = Mathf.Lerp(g.y, e.rule.duo ? .070f : Mathf.Lerp(.080f, .170f, Mathf.InverseLerp(-.20f, mine ? Back : -.330f, g.x)), 1 - Mathf.Exp(-14 * dt));
                if (e.rule.duo && it.p.x * (mine ? 1 : -1) < -.100f) { s[1 - e.w].rule.Lose(); e.rule.duo = false; }
                if (e.rule.held != null && !e.rule.duo && it.p.x * (mine ? 1 : -1) < -.140f) { e.rule.Free(); took = e.w; return; } if (!e.rule.Stuck && e.rule.held == null && e.t > .10f) To(e, Do.Ready); return;
            case Do.Catch:
                g.x = Mathf.Lerp(g.x, Grab.x, 1 - Mathf.Exp(-(mine ? 7 : 16) * dt)); g.y = Mathf.Lerp(g.y, Grab.y, 1 - Mathf.Exp(-16 * dt)); g.z = Mathf.Clamp(g.z + m.y * (mine ? 1 : 1.3f), -.22f, .22f); if (it.state != 5) { To(e, Do.Ready); return; } var d = S(e.w, it.p) - g; d.y *= .7f;
                if (mine ? d.magnitude < .070f : e.grip && !e.was && e.jam <= 0) { if (mine || d.magnitude < .062f) { catches++; took = e.w; Snd("chak", .95f); if (mine) Rumble(.9f, .10f); cam.Punch(1); cam.Shake(.14f); StartCoroutine(Freeze(.07f)); e.feel += " 받음"; } else { e.jam = .16f; Snd("hwik", .2f, 1.5f); } } return;
        }
    }
    // 내 손. 판 위 어디든 마우스 그대로
    const float Back = -.310f, Front = -.145f, Toss = 1.02f;      // 화면으로 치면 1초에 2,600칸. 그냥 옮기는 건 안 던져짐
    void Roam(Side_ e, float dt) { ref var g = ref e.g; g.x = Mathf.Clamp(g.x + e.move.x, Back, Front); g.z = Mathf.Clamp(g.z + e.move.y, -.16f, .14f); g.y = Mathf.Lerp(g.y, Hand.y + .05f * Mathf.Clamp01((Hand.x - g.x) / .08f), 1 - Mathf.Exp(-18 * dt)); }
    // 내 건 휘두른 쪽만 맞으면 됨(세기는 붙는 힘). 덕배 건 휘두른 세기가 곧 떨어지는 자리. 손이 어디 있든 같게. 코앞까지 간 건 살짝 당겨 줌(둘 다 똑같이)
    const float Short = -.11f, Far = .15f; public float missBy;
    Vector2 Reach(Side_ e, float side, float pw)
    {
        float x = Mathf.Lerp(Short, Far, pw), len = x - e.g.x, z = e.g.z + side * len; missBy = -1; if (e.w == 0 && it != null && it.state < 3) { var q = S(0, it.p); if (it.state == 2) q += new Vector3(it.v.x, 0, it.v.z) * .1f; float off = q.z - (e.g.z + side * (q.x - e.g.x)), near = Mathf.InverseLerp(.095f, .050f, Mathf.Abs(off)); x = Mathf.Lerp(x, q.x, near); z = e.g.z + side * (x - e.g.x) + off * near * .75f; missBy = Mathf.Abs(off); z = Mathf.Clamp(z, -.20f, .20f); } else if (it != null && it.state < 3) { var q = S(e.w, it.p); var d = new Vector2(q.x - x, q.z - z); missBy = d.magnitude; float help = .75f * Mathf.InverseLerp(.050f, .022f, d.magnitude); x += d.x * help; z += d.y * help; } e.feel += $" 빗나감 {missBy * 1000:0}mm"; return new Vector2(x, z);
    }
    // 확 채기
    void Yank(Side_ e)
    {
        var o = s[1 - e.w]; bool duo = e.rule.duo; float r = e.rule.Ratio; var to = new Vector3(Grab.x, Grab.y + .01f, e.g.z); int k = duo ? e.rule.Snatch(o.rule, to, Bell(), e.w == 0) : e.rule.Jerk(to, Bell(), e.w == 0); if (k == 3) return; e.feel = $"챔 {r:0.00}{(duo ? " 둘이" : "")} -> {k}"; if (e.w == 0) Rumble(.5f, .07f);
        if (k == 0) { Snd("jjuk", .35f, .7f); cam.Shake(.04f); return; } if (k == 2) return; snags++; it.by = e.w; Snd("jjuk", .8f, .9f); Snd("hwik", .7f, 1.2f); cam.Punch(1.2f); cam.Shake(.2f); StartCoroutine(Snap()); To(e, Do.Catch);
    }
    IEnumerator Snap() { pace = .04f; yield return new RealWait(.06f); pace = .55f; while (it != null && it.state == 5 && took < 0) yield return null; if (pace > .5f) pace = 1; }

    // 내 손은 줄이 당기는 만큼 끌려가 있다가, 떨어지면 툭 튕겨 돌아옴
    readonly Jjon jj = new Jjon(150, 7.5f, .30f, .045f); Vector3 Pulled(float dt) { var e = s[0]; bool on = e.at == Do.Pull; float r = Mathf.Clamp(e.rule.Ratio, 0, 1.4f); jj.Step(on ? (e.rule.Center - e.g).normalized * (r * r * 9) : Vector3.zero, dt); return jj.off; }
    float acc; void Run(float dt)
    {
        s[0].g += Pulled(dt);
        var a = new[] { s[0].g0, s[1].g0 }; var drops = new[] { s[0].rule.drops, s[1].rule.drops }; var pops = new[] { s[0].rule.pops, s[1].rule.pops }; var had = new[] { s[0].rule.held, s[1].rule.held }; foreach (var e in s) { e.rule.hit = 0; e.rule.clean = e.clean; }
        acc += Mathf.Min(dt, .05f); int n = (int)(acc / KkeunRule.Dt); acc -= n * KkeunRule.Dt; for (int i = 0; i < n; i++) { bool duo = s[0].rule.held != null && s[1].rule.held != null; s[0].rule.duo = s[1].rule.duo = duo; foreach (var e in s) e.rule.Step(Vector3.Lerp(a[e.w], e.g, (i + 1f) / n)); KkeunRule.Loose(items); }
        foreach (var e in s)
        {
            if (n > 0) e.g0 = e.g; int w = e.w; float v = w == 0 ? 1 : .65f; var r = e.rule; if (r.hit > .25f && e.at == Do.Fly)
            {
                float h = Mathf.Clamp01(r.hit / 2.2f) * .6f + .4f * r.crisp; e.squash = 1; Snd("jjeok", (.45f + .5f * h) * v, Random.Range(.94f, 1.06f) * (1.18f - .25f * h) * (w == 0 ? 1 : 1.12f)); e.clean = Mathf.Max(.35f, e.clean * .90f); cam.Punch((.4f + 1.1f * h) * v); cam.Shake((.05f + .16f * h) * v); var q = S(w, r.Center); puffs.Dust(new Vector2(q.x, q.z), .03f + .03f * h, 3 + (int)(5 * h));
                if (r.held == null && r.Jolt(r.Center, h) > 0) Snd("clack", .16f + .2f * h, 1.7f); if (w == 0) { Rumble(.35f + .5f * h, .08f); StartCoroutine(Freeze(.03f + .04f * h)); }
            }
            if (r.pops > pops[w]) { Snd("jjuk", (.28f + .15f * r.peels) * v, Random.Range(.92f, 1.08f) + .16f * r.peels); if (w == 0) Rumble(.2f, .04f); if (e.at == Do.Pull) e.kick += .10f; } if (had[w] == null && r.held != null) Snd("tok", .45f * v, 1.6f); if (r.drops > drops[w]) { Snd("jjuk", .7f * v, .8f); e.kick += .9f; if (w == 0) { Rumble(.7f, .10f); cam.Shake(.10f); } }
        }
        bool two = s[0].rule.held != null && s[1].rule.held != null; if (two && !duoWas) { tugs++; duoAt = Time.time; chase = it.p; Look(.25f, 1); Malhae(Random.value < .35f ? 0 : 1, "줄다리기", true); StartCoroutine(Freeze(.22f, .35f)); } if (!two && duoWas) Look(.35f); duoWas = two;
    }
    void Tick()
    {
        float dt = Time.deltaTime; if (it != null && landed < 0 && it.state == 0) landed = Time.time; foreach (var e in s) { Read(e, dt); if (took < 0) Act(e, dt); else if (e.w == 0) Roam(e, dt); else e.g = Vector3.Lerp(e.g, Hand, 1 - Mathf.Exp(-7 * dt)); }
        float to = -Mathf.Round(Pad.Move.x); if (to != leanTo) { leanTo = to; Look(.28f, duoWas ? 1 : 0); Snd("fold", .14f, .8f); } lean = Mathf.MoveTowards(lean, leanTo, dt * 5); cam.Near(Mathf.Clamp01(s[0].rule.Ratio) * .5f * (s[0].at == Do.Pull ? 1 : 0)); if (duoWas && it != null && (chaseT -= dt) < 0) { chaseT = .12f; chase = it.p; Look(.18f, 1); } if (it != null && it.state == 2 && it.v.y > .25f && it.p.y < .006f) Snd("clack", .22f, 1.9f); Run(dt); Gum(dt); foreach (var e in s) Paint(e); s[0].g -= jj.off; Thing(dt);
    }

    protected override IEnumerator Match()
    {
        phase = "앉기"; var w0 = foot[0]; if (Mathf.Abs(w0.z) > .05f) { cam.To(new Vector3(.02f, .62f, 1.45f), new Vector3(0, .20f, 0), 42, .9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); if (chair0) chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); if (chair0) chair0.localPosition = c0; Snd("press", .4f); }
        me.Go(Hak.Idle_); him.Go(Hak.Idle_); foreach (var q in prize) Destroy(q.t.gameObject); prize.Clear(); round = 0; foreach (var e in s) { e.clean = 1; e.lick = 0; e.rule = new KkeunRule { sg = e.w == 0 ? 1 : -1 }; e.g = e.g0 = Hand; e.rule.Hang(e.g); To(e, Do.Ready); } rule = s[0].rule; it = null; took = -1; duoWas = live = false; Eye(true); leanTo = lean = 0; Look(.5f);
        Malhae(1, "준비", true); met = true; for (float x = 0; x < 1.3f; x += Time.deltaTime) { Tick(); yield return null; }
        while (score[0] < Goal && score[1] < Goal) yield return Round();
        int w = score[0] >= Goal ? 0 : 1; Off(); StartCoroutine(Let(him)); yield return Result(w, null, null); hard = Mathf.Clamp(hard + (w == 0 ? .15f : -.20f), 0, 1);
    }
    // 하나 따고 나서 하는 말. 딴 애가 자랑하거나 뺏긴 애가 억울해함. 물건마다 할 말이 있으면 그것부터
    void Ttam(int w, int kind)
    {
        if (kind != Wad && Random.value < .3f) return; int who = Random.value < .28f ? 0 : 1; bool got = who == w; if (kind == Wad) { Malhae(who, got ? "휴지" : "휴지놀림", true); return; }
        if (Random.value < .6f && Malhae(who, (got ? "가짐" : "뺏김") + Name_[kind], true)) return; Malhae(who, got ? "잘함" : "남잘함", true);
    }
    IEnumerator Round()
    {
        // 덕배가 가운데로 툭 던짐. 언제 던질지는 그때그때
        phase = "기다림"; round++; live = true; took = -1; items.Clear(); it = null; duoWas = false; foreach (var e in s) { e.rule.items.Clear(); if (e.rule.held != null) e.rule.Free(); e.plan = false; if (e.at != Do.Ready) To(e, Do.Ready); } Tip(); float wait = Random.Range(.4f, 1.3f); for (float x = 0; x < wait || s[0].lick > 0; x += Time.deltaTime) { Tick(); yield return null; }
        int kind = round > 2 && Random.value < .20f ? Wad : Random.value < .6f ? 0 : Random.Range(1, Wad); it = new KkeunRule.Item { kind = kind, p = new Vector3(.20f, .20f, -.10f), state = 2 }; var goal = new Vector3(Random.Range(-.035f, .035f), 0, Random.Range(-.075f, .055f)); const float T = .42f; it.v = (goal * .9f - it.p) / T + Vector3.up * .5f * KkeunRule.Grav * T; items.Add(it); foreach (var e in s) e.rule.items.Add(it); landed = -1; see = pool[kind]; see.gameObject.SetActive(true); see.localRotation = Random.rotation; Snd("hwik", .22f, 1.3f);
        phase = kind == Wad ? "휴지" : "낚기"; string was = ""; float t = 0; bool kko = kind != Wad; for (; took < 0 && it.state != 4 && t < (kind == Wad && it.state != 1 && it.state != 5 ? 3.0f : 14); t += Time.deltaTime) { Tick(); var q = duoWas ? "줄다리기" : it.state == 5 ? "받기" : kind == Wad ? "휴지" : "낚기"; if (q != was) { was = q; phase = q; } if (!kko && t > .9f && it.state != 1 && it.state != 5) { kko = true; Malhae(1, "꼬심"); } yield return null; }
        while (Real.Now < eolT) yield return null; pace = 1; live = false; talk.Hint(); if (took >= 0)
        {
            int w = took; it.state = 3; foreach (var e in s) e.rule.Free(); var o = Instantiate(see.gameObject, stage).transform; o.localPosition = see.localPosition; o.localRotation = see.localRotation; see.gameObject.SetActive(false); if (kind == Wad) { score[w] = Mathf.Max(0, score[w] - 1); Destroy(o.gameObject, .9f); Snd("aww", .5f); him.Face(w == 0 ? 2 : 4); }
            else { int n = score[w]++; prize.Add((o, new Vector3((w == 0 ? -1 : 1) * .150f, 0, (w == 0 ? 1 : -1) * (.215f - n * .036f)))); Snd(w == 0 ? "ting" : "aww", w == 0 ? .6f : .35f, 1.1f); him.Face(w == 0 ? 4 : 2); } hud.Big($"{score[0]} 대 {score[1]}", .8f, (kind == Wad) == (w == 1) ? Gold : Pale); if (score[w] < Goal) Ttam(w, kind); Count(); last = $"{(w == 0 ? "나" : "덕배")} {Name_[kind]} {score[0]}:{score[1]} {t:0.0}초 [{s[w].feel}]";
        }
        else { duoWas = false; items.Clear(); foreach (var e in s) { e.rule.items.Clear(); e.rule.Free(); } see.gameObject.SetActive(false); if (kind == Wad && it.state != 4) { Malhae(1, "안속음"); last = "휴지 아무도 안 건드림"; } else { Snd("tok", .4f, .9f); last = $"떨어짐 {t:0.0}초 [{s[0].feel} / {s[1].feel}]"; } }
        phase = "숨 고르기"; for (float x = 0; x < .55f; x += Time.deltaTime) { took = Mathf.Max(took, 0); Tick(); yield return null; } him.Face(0);
    }
    void Off() { foreach (var e in s) { if (e == null) continue; e.o.gameObject.SetActive(false); e.cord.Hide(); } if (see) see.gameObject.SetActive(false); son.Hide(); hud.Tag(); live = false; talk.Hint(); if (gum) gum.Stop(); cam.Near(0); }
    protected override void Wipe() { StopAllCoroutines(); pace = 1; Off(); foreach (var q in prize) if (q.t) Destroy(q.t.gameObject); prize.Clear(); rule = null; if (chair0) chair0.localPosition = c0; him.reachW = 0; }

    // ── 두는 손 ── 덕배도 시험도 같이 씀
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel) { Think(skill, ref mv, ref press); if (brainFor != 0 || mv == Vector2.zero) return; Axes(); var d = Turned(mv) * .0004f; float det = ax.x * ay.y - ax.y * ay.x; mv = new Vector2(d.x * ay.y - d.y * ay.x, ax.x * d.y - ax.y * d.x) / det; }
    void Think(float skill, ref Vector2 mv, ref bool press)
    {
        var e = s[brainFor]; if (e == null || e.rule == null) return; float dt = Time.deltaTime, k = brainFor == 0 ? dt * 60 : 1; const float px = 1 / .0004f / 60; if (e.seen != e.at) { e.seen = e.at; e.bt = 0; e.press = 0; if (e.at == Do.Pull) { e.react = Random.value; e.brave = Random.value < Mathf.Lerp(.30f, .85f, skill); e.snap = .82f + Bell() * Mathf.Lerp(.32f, .07f, skill); } if (e.at == Do.Catch) e.slip = Bell() * Mathf.Lerp(.06f, .012f, skill); if (e.at == Do.Ready) e.plan = false; } e.bt += dt;
        var q = it == null ? Vector3.zero : S(brainFor, it.p); switch (e.at)
        {
            case Do.Ready:
                if (it == null || it.state >= 3 || !live) { press = live; if (press && e.g.x > Hand.x - .05f) mv = new Vector2(0, -.20f * px) * k; return; }
                if (!e.plan) { e.plan = true; e.react = (Mathf.Lerp(.75f, .20f, skill) + e.late) * Random.Range(.8f, 1.3f); e.err = Bell() * Mathf.Lerp(.026f, .004f, skill); e.pow = Bell() * Mathf.Lerp(.16f, .02f, skill); if (it.kind == Wad && Random.value < Mathf.Lerp(.35f, .92f, skill)) e.react = 99; }
                press = true; if (it.state == 2) { if (e.g.x > Hand.x - .05f) mv = new Vector2(0, -.25f * px) * k; return; } e.react -= dt; float dz = q.z + e.err - e.g.z; if (e.press == 0) { mv = Px(new Vector2(e.g.x > Hand.x - .035f && brainFor != 0 ? -.01f : 0, dz), .22f, 34); if (e.react < 0 && (brainFor == 0 ? Mathf.Abs(dz) < .015f : Mathf.Abs(dz) < .006f && e.g.x < Hand.x - .02f)) e.press = e.bt; return; }
                float u = e.bt - e.press; if (u < .07f) mv = brainFor == 0 ? new Vector2(0, (1.7f + 4 * e.pow) * px) * k : new Vector2(0, Mathf.Lerp(Lo, Hi, Mathf.Clamp01(Mathf.InverseLerp(Short, Far, q.x) + e.pow)) * px) * k; else if (u > .3f) e.press = 0; return;
            case Do.Pull: if (e.bt < .12f) return; float r = e.rule.Ratio; if (e.rule.held == null) { mv = new Vector2(0, -.7f * px) * k; return; } if (e.rule.duo && Time.time - duoAt < .35f + e.react * .5f + Mathf.Lerp(.5f, .1f, skill) + e.late * .7f) { if (r < .9f) mv = new Vector2(0, -.35f * px) * k; return; } if (brainFor == 0 && Mathf.Repeat(e.bt, .55f) < .12f && r > .3f) { mv = new Vector2(0, -2.4f * px) * k; return; } if (brainFor != 0 && (e.brave || e.rule.duo) && !e.jerked && r > e.snap - (e.rule.duo ? .09f * (Time.time - duoAt) : 0)) { mv = new Vector2(0, -1.7f * px) * k; return; } if (e.jerked && brainFor != 0) return; if (r > Mathf.Lerp(1.5f, .95f, skill)) return; mv = new Vector2(0, -Mathf.Lerp(.65f, .32f, skill) * px) * k; return;
            case Do.Catch: mv = Px(new Vector2(0, q.z + e.slip - e.g.z), .3f, 45); press = (q - e.g).magnitude < .056f; return;
        }
    }
}
