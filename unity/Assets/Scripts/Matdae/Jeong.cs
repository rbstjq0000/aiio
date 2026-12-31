using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 정글짐 잡기. 땅 밟으면 안 되고 정글짐에서만 도망 다님. 끝날 때 술래인 애가 짐
// 누르고 있으면 한 칸씩 안전하게 감. 손이 봉을 착 잡는 순간에 맞춰 톡톡 누르면 점점 빨라짐. 막 누르면 미끄러짐
// 술래는 팔을 뻗어서 잡음(헛손질하면 매달려서 빈틈). 도망은 Space로 두 칸을 훌쩍. 술래가 팔 뻗는 순간에 뛰면 술래가 더 오래 매달림
public class Jeong : Ddwi
{
    public static float hard = .3f; const float Limit = 40, Half = 1.0f, Cell = .5f, Reach_ = 1.02f, Bar = .0165f; static readonly float[] Z = { .28f, .72f, 1.16f, 1.60f, 2.04f }; const int Rows = 3, Top = 48, All = 64, Who_ = 5;
    protected override string[] Hello => new[] { "야, 너 정글짐 꼭대기까지 몇 초 걸리냐?", "정글짐 잡기 하자. 나 여기서 잡힌 적 없다." }; protected override string[] Again => new[] { "손에서 쇠 냄새 난다. 한 판 더 해.", "야, 또 해. 이번엔 내가 밑에서 시작한다." };
    class G { public int at, from; public float t = 1, sec = .3f, arc; public int beat, miss; public float stun, safe, grab = -1, cool, wait, side = 1, think, banT, slip, step; public Kid ban, prey; public bool it, armed; public Vector3 pull; public Vector3[] h = new Vector3[2], h0 = new Vector3[2]; public float[] hw = { 1, 1 }; public float yaw; public int face; public bool Idle => t >= 1 && stun <= 0 && grab < 0; public Vector3 lunge, mil; public int pal; }
    readonly G[] gs = new G[7]; G Of(Kid k) => gs[k.id]; G Me_ => gs[0]; Kid it; float left_; bool live; readonly int[] dist = new int[All]; int swaps, reached, hopped; float gapSum; int gapN; int close_, tags, best, slips; List<int>[] near; Vector3[] spot; Quaternion[] turn; float camA, camOff, camP; int botDir = -1; bool botHop, botGrab; float botTap;
    IEnumerable<Kid> Play => kid.Take(6).Where(k => k.id != 4); static readonly int[] Ids = { 0, 1, 2, 3, 5 }; string Nm(Kid k) => k == My ? "나" : k.name;
    static AudioClip Ting(int l) => Sfx.New("정글짐 " + l, .30f, (t, r) => { float f = 420 * Mathf.Pow(2, l / 6f), s = 0; float[] q = { 1, 2.76f, 5.40f }; for (int i = 0; i < 3; i++) s += Mathf.Sin(6.2832f * f * q[i] * t) * Mathf.Exp(-t * (16 + 13 * i)) / (1 + i * 1.3f); return s * .34f + ((float)r.NextDouble() - .5f) * .75f * Mathf.Exp(-t * 120) + Mathf.Sin(6.2832f * 170 * t) * .35f * Mathf.Exp(-t * 60); });
    static AudioClip Slip => Sfx.New("정글짐 미끌", .34f, (t, r) => Mathf.Sin(6.2832f * (900 * t - 700 * t * t)) * .16f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .34f)) + ((float)r.NextDouble() - .5f) * .55f * Mathf.Exp(-Mathf.Abs(t - .06f) * 26));

    // ── 자리 ── 0~47은 바깥 네 면(한 면에 네 칸, 세 층), 48~63은 꼭대기
    static int Id(int r, int l) => ((r % 16) + 16) % 16 + l * 16; static bool IsTop(int n) => n >= Top; static int Lv(int n) => IsTop(n) ? 3 : n / 16;
    void Lay()
    {
        if (near != null) return; near = new List<int>[All]; spot = new Vector3[All]; turn = new Quaternion[All]; for (int n = 0; n < All; n++)
        {
            near[n] = new List<int>(); if (IsTop(n)) { int i = (n - Top) % 4, j = (n - Top) / 4; spot[n] = new Vector3(-.75f + i * Cell, Z[4] + Bar, -.75f + j * Cell); turn[n] = Quaternion.identity; continue; }
            int r = n % 16, f = r / 4; var o = Dir(f * Mathf.PI / 2); var t = Turn90(o); var p = o * (Half + .125f) + t * ((r % 4 - 1.5f) * Cell); spot[n] = new Vector3(p.x, Z[n / 16] + Bar, p.y); turn[n] = Quaternion.LookRotation(F3(-o));
        }
        void Link(int a, int b) { if (!near[a].Contains(b)) near[a].Add(b); if (!near[b].Contains(a)) near[b].Add(a); }
        for (int l = 0; l < Rows; l++) for (int r = 0; r < 16; r++) { Link(Id(r, l), Id(r + 1, l)); if (l > 0) Link(Id(r, l), Id(r, l - 1)); } for (int r = 0; r < 16; r++) { int b = 0; float d = 9; for (int n = Top; n < All; n++) { float q = (spot[n] - spot[Id(r, 2)]).sqrMagnitude; if (q < d) { d = q; b = n; } } Link(Id(r, 2), b); } for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) { int n = Top + i + j * 4; if (i < 3) Link(n, n + 1); if (j < 3) Link(n, n + 4); }
    }
    // 두 손이 잡는 데. 0이 오른손
    Vector3 Grip(int n, int s, float yaw) { var q = IsTop(n) ? Quaternion.Euler(0, yaw, 0) : turn[n]; float o = (s == 0 ? 1 : -1) * (IsTop(n) ? .13f : .15f); if (IsTop(n)) return spot[n] + q * new Vector3(o, Bar, Cell / 2 - .01f); return new Vector3(spot[n].x, Z[n / 16 + 2] + Bar * .6f, spot[n].z) + q * new Vector3(o, 0, .125f - Bar); }
    static Acting.Pose Hang(float hip, float back, float foot, float up) => new Acting.Pose().Hip(0, hip, -.095f, 1).Back(back, 0, 0, back, 0, 0).Head(-6).Hand(.15f, .86f, .16f, -.15f, .86f, .16f).Elbow(1.5f, 1.5f, .1f, .1f).Foot(.045f, up, foot, -.045f, 0, foot).Tip(6, 0, 12, -12);
    static readonly Acting.Pose Climb = Hang(-.03f, 1, .055f, 0), Step1 = Hang(-.045f, 3, .055f, .20f), Slack = new Acting.Pose().Hip(0, -.075f, -.10f, -9, 14).Back(-4, 6, 0, -6, 8, 0).Head(-8).Hand(.34f, .62f, -.10f, -.15f, .86f, .16f).Elbow(1.6f, 1, .6f, .1f).Foot(.03f, .14f, -.10f, -.045f, 0, .055f).Tip(34, 4, 16, -10), Perch = new Acting.Pose().Hip(0, -.245f, -.075f, 16).Back(36, 0, 0, 27, 0, 0).Head(-40).Hand(.13f, .06f, .24f, -.13f, .06f, .24f).Elbow(.8f, .8f, .1f, .1f).Foot(.140f, 0, .0f, -.140f, 0, .0f).Tip(0, 0, 10, -10), SlackL = Geoul(Slack);
    // 왼손으로 뻗었다 놓쳤을 때. 자세를 거울에 비춤
    static Acting.Pose Geoul(Acting.Pose a) { var b = new Acting.Pose(); for (int i = 0; i < b.v.Length; i++) { int j = i is >= 15 and < 18 or >= 27 and < 30 ? i + 3 : i is >= 18 and < 21 or >= 30 and < 33 ? i - 3 : i is 21 or 23 or 25 or 33 or 35 ? i + 1 : i is 22 or 24 or 26 or 34 or 36 ? i - 1 : i; b.v[i] = a.v[j] * (i is 0 or 4 or 5 or 7 or 8 or 10 or 11 or 13 or 14 or 15 or 18 or 27 or 30 or 35 or 36 ? -1 : 1); } return b; }
    // 위아래로 붙은 애들은 봉을 따라 옆으로 비켜 섬. 그리는 자리만 옮기고 칸은 그대로
    void Bikyeo(Kid k, float dt)
    {
        var g = Of(k); float w = 0; if (!IsTop(g.at)) { var tg = turn[g.at] * Vector3.right; foreach (var q in Play) { var o = Of(q); if (q == k || IsTop(o.at)) continue; var d = spot[g.at] - spot[o.at]; float x = Vector3.Dot(d, tg); d -= o.mil; if (Mathf.Abs(d.y) > .95f) continue; d.y = 0; float n = .37f - d.magnitude; if (n > 0) w += (Mathf.Abs(x) < .02f ? k.id < q.id ? -1 : 1 : Mathf.Sign(x)) * n; } g.mil = Vector3.MoveTowards(g.mil, tg * Mathf.Clamp(w, -.16f, .16f), dt * 1.2f); } else g.mil = Vector3.MoveTowards(g.mil, Vector3.zero, dt * 1.4f);
    }
    Vector3 Bon(Kid k) => L(k.a.transform.position) - Of(k).mil;
    static void Son_(Kid k, int i, Vector3 at, float w) { if (i == 0) { k.a.reach = at; k.a.reachW = w; } else { k.a.reach2 = at; k.a.reachW2 = w; } }

    protected override Vector2 Yard => new Vector2(-2.6f, -2.2f);
    protected override IEnumerator Rounds()
    {
        Lay(); for (int i = 0; i < 7; i++) { gs[i] = new G(); leg[i] = new Legs(); } score[0] = score[1] = 0; Count(); swaps = reached = hopped = close_ = tags = best = slips = 0; int n = 0; Kid next = null; while (score[0] < 2 && score[1] < 2) { n++; yield return Bout(n, next); next = it; } bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); foreach (var k in kid) { k.a.reachW = k.a.reachW2 = k.a.shrug = 0; k.a.quick = 4; }
        yield return Finale(win, win ? "이겼다!" : "졌다", k => k == My == win || k != My && k != Deok, null);
    }
    IEnumerator Bout(int n, Kid who)
    {
        phase = "모임"; talk.Hint(); Fresh_(); live = false; Eye(false); int[] at = { Id(1, 0), Id(6, 0), Id(10, 0), Id(14, 0), 0, Id(3, 1) }; for (int i = 0; i < 7; i++) { gs[i] = new G { side = Random.value < .5f ? 1 : -1 }; if (i > 0) kid[i].skill = Mathf.Clamp01(Skills[i] * .5f + hard * .75f); } it = null; hud.Tag();
        Vector2 Under(Kid k) { if (k.id == 4) return new Vector2(-2.1f, -2.3f); if (k.id == 6) return new Vector2(-2.6f, -1.8f); int q = k.id == 5 ? Id(3, 0) : at[k.id]; var o = F2(turn[q] * Vector3.back); return F2(spot[q]) + o * .24f; } float Way_(Kid k) { if (k.id is 4 or 6) return 45; var o = turn[k.id == 5 ? Id(3, 0) : at[k.id]] * Vector3.forward; return Mathf.Atan2(o.z, o.x) * Mathf.Rad2Deg; }
        camA = Mathf.Atan2(spot[at[0]].z, spot[at[0]].x); camOff = 0; camP = .30f; Cam(true); for (float t = 0; t < 6; t += Time.deltaTime) { float dt = Time.deltaTime; bool all = true; foreach (var k in kid) { var to = Under(k); var d = to - k.m.p; bool ok = d.magnitude < .10f; if (!ok) { all = false; k.want = Route(k.m.p, to) * Mathf.Min(3.4f, d.magnitude * 3 + .4f); Drive(k, dt, 12); Aim(k.m, k.m.v, dt); } else { k.m.v = Vector2.zero; float y = Mathf.DeltaAngle(k.m.yaw * Mathf.Rad2Deg, Way_(k)); k.m.yaw += Mathf.Clamp(y, -500 * dt, 500 * dt) * Mathf.Deg2Rad; if (Mathf.Abs(y) > 4) all = false; } Pose(k, dt); } stroke = Pad.Stroke(); Cam(false); if (all) break; yield return null; }
        // 올라타기
        foreach (var k in Play) { var g = Of(k); g.at = g.from = at[k.id]; g.yaw = turn[g.at].eulerAngles.y; k.a.Go(Climb, 4, .7f); k.a.quick = 7; StartCoroutine(On_(k, .08f * k.id)); } for (float t = 0; t < .95f; t += Time.deltaTime) { stroke = Pad.Stroke(); Cam(false); yield return null; }
        if (who == null) { who = kid[Ids[Random.Range(1, 5)]]; } it = who; foreach (var k in Play) Of(k).it = k == it; Of(it).stun = 1.6f; hud.Big(it == My ? "내가 술래!" : $"{Malssi.I(it.name)} 술래!", 1.1f, it == My ? Pale : Gold); Malhae(it, "첫술래", true); Hints(); left_ = Limit; live = true; Map(); int won = -1; bool late = false;
        while (won < 0) { phase = it == My ? "술래" : "도망"; left_ -= Time.deltaTime; if (Of(it).prey != null) { gapSum += dist[Of(Of(it).prey).at]; gapN++; } Tick_(); hud.Tag(it == My ? "내가 술래" : it.name + " 술래", $"{Mathf.CeilToInt(Mathf.Max(0, left_))}초"); if (left_ < 10 && !late) { late = true; Malhae(kid[Random.value < .5f ? 4 : 6], "마지막", true); } if (left_ <= 0) won = it == My ? 1 : 0; yield return null; }
        live = false; score[won]++; Count(); last = $"{n}판 {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} 술래 {Nm(it)}, 바뀜 {swaps}/{reached}, 훌쩍 {hopped}, 틈 {gapSum / Mathf.Max(1, gapN):0.0}, 내가 잡음 {tags}, 아슬 {close_}, 박자 {best}, 미끌 {slips}"; phase = "쉼"; talk.Hint(); hud.Tag(); hud.Big($"{score[0]} 대 {score[1]}", 1.4f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f); foreach (var k in Play) k.a.Face(k == it ? 4 : 2); Malhae(it, "끝까지술래", true); if (it == My) StartCoroutine(After(.6f, () => Malhae(kid[Ids[Random.Range(1, 5)]], "놀림", true))); for (float t = 0; t < 1.6f; t += Time.deltaTime) { Tick_(true); yield return null; }
        // 내려오기
        foreach (var k in Play) StartCoroutine(Off_(k)); for (float t = 0; t < .75f; t += Time.deltaTime) { stroke = Pad.Stroke(); Cam(false); yield return null; }
    }
    void Hints() { if (it == My) talk.Hint("W A S D", "톡톡 건너가기", "왼쪽 단추", "팔 뻗어 잡기"); else talk.Hint("W A S D", "톡톡 건너가기", "Space", "두 칸 뛰기"); }
    IEnumerator On_(Kid k, float wait) { yield return new WaitForSeconds(wait); var g = Of(k); var p0 = L(k.a.transform.position); var q0 = Quaternion.Inverse(stage.rotation) * k.a.transform.rotation; for (int i = 0; i < 2; i++) g.h[i] = Grip(g.at, i, g.yaw); for (float t = 0; t < .5f; t += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, t / .5f); k.a.transform.SetPositionAndRotation(W(Vector3.Lerp(p0, spot[g.at], u)), stage.rotation * Quaternion.Slerp(q0, turn[g.at], u)); k.a.reach = W(g.h[0]); k.a.reach2 = W(g.h[1]); k.a.reachW = k.a.reachW2 = Mathf.Clamp01(u * 2); k.a.shrug = .6f * u; yield return null; } Sfx.Play(ear, Ting(Lv(g.at)), .4f * Near_(k)); Place_(k); }
    IEnumerator Off_(Kid k) { var g = Of(k); var p0 = L(k.a.transform.position); int n = IsTop(g.at) ? near[g.at].Where(x => !IsTop(x)).DefaultIfEmpty(Id(1, 0)).First() : g.at; var o = turn[n] * Vector3.back; var p1 = new Vector3(spot[n].x, k.y, spot[n].z) + o * .34f; var q0 = Quaternion.Inverse(stage.rotation) * k.a.transform.rotation; k.a.Go(Acting.Coil, 5, .7f); for (float t = 0; t < .5f; t += Time.deltaTime) { float u = t / .5f; var p = Vector3.Lerp(p0, p1, u); p.y = Mathf.Lerp(p0.y, p1.y, u * u); k.a.transform.SetPositionAndRotation(W(p), stage.rotation * Quaternion.Slerp(q0, turn[n], u * 2)); k.a.reachW = k.a.reachW2 = Mathf.Clamp01(1 - u * 5); k.a.shrug = .6f * (1 - u); yield return null; } k.m.Stand(F2(p1), Mathf.Atan2(-o.z, -o.x)); k.a.reachW = k.a.reachW2 = k.a.shrug = 0; k.a.transform.position = W(p1); Snd("kung", .3f * Near(k), 1.3f); puffs.Dust(k.m.p, .6f, 6); k.a.Off(); k.a.quick = 4; }
    float Near_(Kid k) => k == My ? 1 : Mathf.Clamp01(1.15f - (Of(k).at < 0 ? 9 : (L(k.a.transform.position) - L(My.a.transform.position)).magnitude) / 3.6f);

    // ── 옮겨 가기 ──
    bool Taken(int n, Kid me_) => Play.Any(k => k != me_ && Of(k).at == n);
    bool Go_(Kid k, int to, float sec, float arc = 0) { var g = Of(k); if (Taken(to, k)) return false; g.from = g.at; g.at = to; g.t = 0; g.sec = sec; g.arc = arc; g.miss = 0; g.step = 0; for (int i = 0; i < 2; i++) g.h0[i] = g.h[i]; if (IsTop(to)) { var d = spot[to] - spot[g.from]; if (IsTop(g.from) || true) g.yaw = Mathf.Round(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg / 90) * 90; } else g.yaw = turn[to].eulerAngles.y; bool up = Mathf.Abs(spot[to].y - spot[g.from].y) > .1f; k.a.Go(IsTop(g.from) ? Perch : up ? Step1 : Climb, 5.5f, .72f); k.a.Kick(1, -.5f); if (arc > 0) { Snd("hwak", .4f * Near_(k), 1.2f); k.a.Kick(1, -.9f); } if (k == it) Map(); return true; }
    void Place_(Kid k)
    {
        var g = Of(k); float u = g.t; var p0 = spot[g.from]; var p1 = spot[g.at]; float e = Mathf.SmoothStep(0, 1, u); var p = Vector3.Lerp(p0, p1, e); if (IsTop(g.from) != IsTop(g.at)) { float e1 = Mathf.SmoothStep(0, 1, u / .75f), e2 = Mathf.SmoothStep(0, 1, (u - .25f) / .75f); bool ol = IsTop(g.at); p = Vector3.Lerp(p0, p1, ol ? e2 : e1); p.y = Mathf.Lerp(p0.y, p1.y, ol ? e1 : e2); }      // 꼭대기로는 먼저 올라서고 들어감. 내려올 땐 먼저 나옴 bool corner = !IsTop(g.from) && !IsTop(g.at) && turn[g.from] != turn[g.at]; if (corner) { var o = new Vector3(p.x, 0, p.z).normalized; p += o * .26f * Mathf.Sin(e * Mathf.PI); } else if (IsTop(g.from) != IsTop(g.at)) { var side = IsTop(g.at) ? g.from : g.at; p += turn[side] * Vector3.back * .14f * Mathf.Sin(e * Mathf.PI) + Vector3.up * .06f * Mathf.Sin(e * Mathf.PI); } if (g.arc > 0) p += (IsTop(g.at) && IsTop(g.from) ? Vector3.up : -(turn[IsTop(g.at) ? g.from : g.at] * Vector3.forward)) * g.arc * Mathf.Sin(e * Mathf.PI);
        g.pull = Vector3.Lerp(g.pull, Vector3.zero, 1 - Mathf.Exp(-9 * Time.deltaTime)); Bikyeo(k, Time.deltaTime); p += g.pull + g.mil; k.a.shrug = .6f; float yaw0 = k.a.transform.eulerAngles.y; var q = stage.rotation * Quaternion.Euler(0, g.yaw, 0); k.a.transform.SetPositionAndRotation(W(p), Quaternion.Slerp(k.a.transform.rotation, q, 1 - Mathf.Exp(-(u < 1 ? 16 : 26) * Time.deltaTime))); k.m.p = F2(p); k.m.yaw = Mathf.Atan2(L(k.a.transform.position + k.a.transform.forward).z - p.z, L(k.a.transform.position + k.a.transform.forward).x - p.x);
        // 가는 쪽 손이 먼저, 다른 손이 뒤에. 손은 살짝 떴다가 봉을 잡음
        var dir = Quaternion.Inverse(Quaternion.Euler(0, g.yaw, 0)) * (p1 - p0); int lead = dir.x >= 0 ? 0 : 1; for (int i = 0; i < 2; i++) { var to = Grip(g.at, i, g.yaw) + g.mil; bool wi = IsTop(g.at) || IsTop(g.from); float a = wi ? (IsTop(g.at) ? .28f : .10f) + (i == lead ? 0 : .10f) : i == lead ? 0 : .30f, w = Mathf.Clamp01((u - a) / .60f), s = Mathf.SmoothStep(0, 1, w); if (g.arc > 0) { w = Mathf.Clamp01((u - .08f) / .88f); s = Mathf.SmoothStep(0, 1, w); } g.h[i] = Vector3.Lerp(g.h0[i], to, u >= 1 ? 1 : s) + (u < 1 ? (wi ? Vector3.up : (p - new Vector3(0, p.y, 0)).normalized) * Mathf.Max(.05f, g.arc) * Mathf.Sin(w * Mathf.PI) : Vector3.zero); }
        bool slack = g.slip > 0 || g.stun > .1f && g.it == false && g.slip > 0; for (int i = 0; i < 2; i++) { g.hw[i] = Mathf.MoveTowards(g.hw[i], slack && g.grab < 0 && i == g.pal && !IsTop(g.at) ? 0 : 1, Time.deltaTime * 9); if (g.grab < 0 || i != g.pal) Son_(k, i, W(g.h[i]), g.hw[i]); } k.f.still = false; k.f.speed = 0;
    }
    void Fall_(Kid k, float sec, bool slip = true) { var g = Of(k); g.stun = Mathf.Max(g.stun, sec); g.slip = sec; g.beat = 0; g.pull = Vector3.down * .10f; if (slip) g.pal = 0; k.a.Go(IsTop(g.at) ? Perch : g.pal == 0 ? Slack : SlackL, 5, .5f); k.a.Face(3); if (slip) Sfx.Play(ear, Slip, .6f * Near_(k)); if (k == My) { slips++; cam.Shake(.2f); Rumble(.5f, .1f); } }

    void Tick_(bool rest = false)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); foreach (var k in Play)
        {
            var g = Of(k); float s0 = g.stun, t0 = g.t; g.stun -= dt; g.safe -= dt; g.cool -= dt; g.wait -= dt; g.banT -= dt; leg[k.id].wind = Mathf.Min(1, leg[k.id].wind + dt * .16f); if (g.slip > 0) { g.slip -= dt; if (g.slip <= 0) { k.a.Go(IsTop(g.at) ? Perch : Climb, 4, .7f); k.a.Face(0); } }
            if (g.t < 1) { g.t = Mathf.Min(1, g.t + dt / g.sec); if (IsTop(g.at) != IsTop(g.from) && g.t > .22f && t0 <= .22f) k.a.Go(IsTop(g.at) ? Perch : Climb, 6.5f, .8f); if (g.t > .42f && g.step == 0) { g.step = 1; Sfx.Play(ear, Ting(Lv(g.at) + Mathf.Min(4, g.beat)), .34f * Near_(k), R(.98f, 1.02f)); } if (g.t >= 1) { g.from = g.at; k.a.Go(IsTop(g.at) ? Perch : Climb, 4.5f, .7f); if (g.arc > 0) { k.a.Kick(1, -1.1f); Sfx.Play(ear, Ting(Lv(g.at)), .6f * Near_(k), .8f); if (k == My) { cam.Shake(.12f); Rumble(.3f, .05f); } } } }
            if (g.grab >= 0) Lunge(k, dt); Place_(k); if (!rest) { if (k == My) Mine(dt); else Think(k, dt); } var c = g.it ? g.prey ?? My : it; k.f.lookWide = 180; k.f.lookRange = 14; k.f.look = c != null && c != k ? c.a.Head : null;
        }
        foreach (var k in kid) if (k.id is 4 or 6) { k.m.v = Vector2.zero; k.f.lookWide = 180; k.f.lookRange = 14; k.f.look = it?.a.Head; Pose(k, dt); } if (!rest && live && Random.value < dt * .10f) Malhae(kid[Random.value < .5f ? 4 : 6], "구경"); Cam(false);
    }

    // ── 잡기 ── 웅크렸다가 팔을 쭉. 못 잡으면 그대로 매달림
    void Grab_(Kid k, Vector3 d) { var g = Of(k); if (g.cool > 0 || g.stun > 0 || g.grab >= 0) return; g.grab = 0; reached++; g.lunge = d.normalized; g.pal = Vector3.Dot(Quaternion.Euler(0, g.yaw, 0) * Vector3.right, g.lunge) > -.15f ? 0 : 1; g.cool = .9f; g.armed = true; g.beat = 0; k.a.Face(6); k.a.Kick(1, .4f); if (k == My) Snd("press", .3f, 1.4f); }
    void Lunge(Kid k, float dt)
    {
        var g = Of(k); const float Up = .20f, Out = .13f; g.grab += dt; int pi = g.pal; var by = Quaternion.Euler(0, g.yaw, 0); var sh = L(k.a.transform.position) + by * new Vector3(pi == 0 ? .11f : -.11f, IsTop(g.at) ? .34f : .70f, IsTop(g.at) ? .12f : -.06f); var bak = by * Vector3.back; if (g.grab < Up) { float u = g.grab / Up; Son_(k, pi, W(Vector3.Lerp(g.h[pi], sh + g.lunge * .05f + bak * .13f + by * new Vector3(pi == 0 ? .06f : -.06f, .07f, 0), Mathf.SmoothStep(0, 1, u))), 1); g.pull = -g.lunge * .05f * u; return; }
        float w = Mathf.Clamp01((g.grab - Up) / Out); Son_(k, pi, W(sh + g.lunge * Mathf.Lerp(.05f, .40f, w) + bak * Mathf.Lerp(.13f, .05f, w)), 1); g.pull = g.lunge * .20f * w; if (w > 0 && g.armed && w < 1)
        {
            if (g.grab - dt < Up) Snd("hwak", .5f * Near_(k), 1); foreach (var q in Play) { if (q == k || Of(q).safe > 0 || g.ban == q && g.banT > 0) continue; var c = Bon(q) - Bon(k); float along = Vector3.Dot(c, g.lunge); if (c.magnitude < Reach_ && along > c.magnitude * .55f) { g.armed = false; Caught(q, k); return; } }
        }
        if (w >= 1 && g.grab > Up + Out + .05f)
        {
            bool near_ = g.armed && Play.Any(q => q != k && Of(q).arc > 0 && Of(q).t < 1.0f && (spot[Of(q).from] - spot[g.at]).magnitude < .95f); g.grab = -1; for (int i = 0; i < 2; i++) g.h0[i] = i != pi ? g.h[i] : L(pi == 0 ? k.a.reach : k.a.reach2); if (g.armed) { Fall_(k, near_ ? .95f : .55f, false); if (Random.value < .5f) Malhae(k, "헛손질"); Snd("sarak", .4f * Near_(k)); if (near_ && Of(My).arc > 0 && it != My && (spot[Me_.from] - spot[g.at]).magnitude < .95f) { close_++; Thud(.05f); leg[0].wind = 1; Me_.beat = 3; } } else k.a.Face(0); g.armed = false;
        }
    }
    void Caught(Kid t, Kid by)
    {
        var o = Of(by); var g = Of(t); swaps++; o.it = false; o.safe = 1.6f; o.stun = .25f; o.grab = -1; g.it = true; g.stun = 1.25f; g.safe = 0; g.grab = -1; g.ban = by; g.banT = 3.2f; g.beat = 0; g.prey = null; it = t; Map(); if (left_ < 5) left_ = 5; Snd("ttak", .7f * Mathf.Max(Near_(t), Near_(by)), .95f); Sfx.Play(ear, Ting(0), .5f, .7f); t.a.Kick(3, 120); g.pull = o.lunge * .12f; by.a.Face(2); t.a.Face(3); StartCoroutine(After(.9f, () => { if (by.a.Mood == 2) by.a.Face(0); if (t.a.Mood == 3) t.a.Face(0); })); puffs.Spark(L(t.a.transform.position) + Vector3.up * .8f, Vector3.up, 6);
        hud.Big(t == My ? "내가 술래!" : $"{Malssi.I(t.name)} 술래!", .9f, t == My ? Pale : Gold); if (t == My || by == My) { cam.Shake(.35f); Rumble(.8f, .12f); Thud(.08f); } if (by == My) tags++; bool dul = t == My || by == My, meon = dul || Random.value < .5f; if (meon) Malhae(by, "잡음", dul); if (dul || !meon) StartCoroutine(After(dul ? .8f : .3f, () => { if (it == t && live) Malhae(t, "술래됨", dul); })); Hints();      // 남끼리면 둘 중 하나만 말함
    }

    // ── 길 재기 ── 술래한테서 몇 칸인지
    void Map() { for (int i = 0; i < All; i++) dist[i] = 99; if (it == null) return; var q = new Queue<int>(); q.Enqueue(Of(it).at); dist[Of(it).at] = 0; while (q.Count > 0) { int n = q.Dequeue(); foreach (int m in near[n]) if (dist[m] > dist[n] + 1) { dist[m] = dist[n] + 1; q.Enqueue(m); } } }
    int Path(int from, int to, Kid k) { var back = new int[All]; for (int i = 0; i < All; i++) back[i] = -1; var q = new Queue<int>(); q.Enqueue(to); back[to] = to; while (q.Count > 0) { int n = q.Dequeue(); if (n == from) return back[n]; foreach (int m in near[n]) if (back[m] < 0 && (m == from || !Taken(m, k) || Play.Any(x => Of(x).at == m && x == Of(k).prey))) { back[m] = n; q.Enqueue(m); } } return -1; }

    // ── 내 손 ── 누른 쪽에 제일 가까운 칸으로. 카메라에서 본 방향
    int Toward(int n, Vector2 k, int far = 1)
    {
        var r = stage.InverseTransformDirection(cam.transform.right); var f = stage.InverseTransformDirection(cam.transform.forward); f.y = 0; f.Normalize(); var want = r * k.x + (Vector3.up * 1.0f + f * .9f) * k.y; int b = -1; float s = .45f; foreach (int m in near[n]) { float q = Vector3.Dot((spot[m] - spot[n]).normalized, want.normalized); if (q > s) { s = q; b = m; } } if (far < 2 || b < 0) return b; int c = -1; s = .45f; var d0 = (spot[b] - spot[n]).normalized; foreach (int m in near[b]) { if (m == n) continue; float q = Vector3.Dot((spot[m] - spot[b]).normalized, (want.normalized + d0 * .4f).normalized); if (q > s) { s = q; c = m; } } return c < 0 ? b : c;
    }
    void Mine(float dt)
    {
        var g = Me_; var kb = Pad.Kb; var w = leg[0]; bool tap = false; if (kb != null) foreach (var x in new[] { Key.W, Key.A, Key.S, Key.D, Key.UpArrow, Key.LeftArrow, Key.DownArrow, Key.RightArrow }) tap |= kb[x].wasPressedThisFrame; var mv = Pad.Move; if (g.stun > 0 || g.grab >= 0) { return; }
        if (tap && g.t < .60f && g.t > .06f && g.arc == 0) { g.miss++; if (g.miss >= 2) { Fall_(My, .45f); Malhae(My, "미끄러짐"); return; } } bool beat = tap && (g.t >= .60f && g.t < 1 || g.t >= 1 && g.wait > -.12f); if (beat && g.t < 1) { queued = true; } if (g.t < 1) { g.wait = 0; return; }
        if (it == My && MouseHit) { Vector3 d; var q = Play.Where(x => x != My && Of(x).safe <= 0 && !(g.ban == x && g.banT > 0)).OrderBy(x => (L(x.a.transform.position) - L(My.a.transform.position)).sqrMagnitude).FirstOrDefault(); d = q != null ? L(q.a.transform.position) - L(My.a.transform.position) : Vector3.zero; if (q == null || d.magnitude > 1.5f) { int n_ = mv.sqrMagnitude > .1f ? Toward(g.at, mv) : -1; d = n_ >= 0 ? spot[n_] - spot[g.at] : My.a.transform.right; } Grab_(My, d); return; }
        if (it != My && Down(Key.Space) && w.wind > .30f) { int to = mv.sqrMagnitude > .1f ? Toward(g.at, mv, 2) : -1; if (to >= 0) { bool ok = !Taken(to, My); if (!ok) { to = Toward(g.at, mv); } if (to >= 0 && Go_(My, to, .32f, .20f)) { w.wind -= .30f; g.beat = 0; queued = false; return; } } }
        if (mv.sqrMagnitude > .1f || queued && lastMv.sqrMagnitude > .1f) { int to = Toward(g.at, mv.sqrMagnitude > .1f ? mv : lastMv); if (to < 0) { queued = false; return; } bool on = queued || beat; g.beat = on ? Mathf.Min(4, g.beat + 1) : tap ? g.beat : 0; best = Mathf.Max(best, g.beat); queued = false; if (Go_(My, to, g.it ? .225f - .020f * g.beat : .29f - .026f * g.beat)) { g.wait = 0; if (on && g.beat > 1) Rumble(.15f, .03f); } } if (mv.sqrMagnitude > .1f) lastMv = mv; else if (g.wait < -.3f) g.beat = 0;
    }
    bool queued; Vector2 lastMv;

    // ── 애들 머리 ──
    void Think(Kid k, float dt)
    {
        var g = Of(k); if (!g.Idle || g.wait > 0) return; if (Plan(k, k.skill, out int to, out bool hop, out var grab)) { if (grab != Vector3.zero) { Grab_(k, grab); return; } if (to >= 0) { float s = Mathf.Lerp(.36f, .235f, Mathf.Clamp01(k.skill * .7f + hard * .4f)) * (g.it ? .76f : 1.04f); if (Go_(k, to, hop ? .32f : s, hop ? .20f : 0)) { if (hop) hopped++; if (hop) leg[k.id].wind -= .3f; g.wait = Random.value < Mathf.Lerp(.35f, .05f, k.skill) ? R(.05f, .22f) : 0; } else g.wait = .12f; } }
    }
    bool Plan(Kid k, float sk, out int to, out bool hop, out Vector3 grab)
    {
        to = -1; hop = false; grab = Vector3.zero; var g = Of(k); if (g.it)
        {
            g.think -= Time.deltaTime; if (g.prey == null || g.think < 0 || Of(g.prey).safe > .2f || g.ban == g.prey && g.banT > 0) { g.think = R(.5f, 1.4f); g.prey = Play.Where(q => q != k && !(g.ban == q && g.banT > 0)).OrderBy(q => dist[Of(q).at] + (q == My ? -hard : 0) + R(0, 1.2f) + (Of(q).safe > .2f ? 4 : 0)).FirstOrDefault(); } if (g.prey == null) return false; var d = L(g.prey.a.transform.position) - L(k.a.transform.position); var ahead = spot[Of(g.prey).at] - spot[g.at]; if (Mathf.Max(d.magnitude, ahead.magnitude) < Reach_ - .20f && g.cool <= 0) { if (Random.value < Mathf.Lerp(.05f, .22f, sk)) grab = (d + ahead).normalized; return grab != Vector3.zero || Random.value < .02f; }
            to = Path(g.at, Of(g.prey).at, k); if (to == Of(g.prey).at) to = -1; return true;
        }
        int now = dist[g.at]; var q_ = Of(it); bool calm = q_.stun > .6f; if (now > 5 || calm && now > 2) { if (Random.value < .985f) return false; to = near[g.at][Random.Range(0, near[g.at].Count)]; if (dist[to] < 5) to = -1; return true; }
        if (q_.grab >= 0 && q_.armed && now <= 2 && leg[k.id].wind > .3f && Random.value < Mathf.Lerp(.04f, .35f, sk)) { hop = true; float b2 = -9; foreach (int a in near[g.at]) foreach (int b in near[a]) { if (b == g.at || Taken(b, k)) continue; float s = dist[b] + R(0, .6f) + (spot[b] - spot[g.at]).magnitude; if (s > b2) { b2 = s; to = b; } } return true; }
        float best_ = -99; foreach (int a in near[g.at]) { if (Taken(a, k)) continue; float s = dist[a] * 1.0f + R(0, Mathf.Lerp(1.6f, .3f, sk)) + (a == g.from ? -.4f : 0) + near[a].Count * .12f; int deep = 0; foreach (int b in near[a]) deep = Mathf.Max(deep, dist[b]); s += deep * .5f + ((IsTop(a) ? 0 : (a % 16 - g.at % 16 + 24) % 16 - 8) * g.side > 0 ? .3f : 0); if (s > best_) { best_ = s; to = a; } } if (to >= 0 && dist[to] < now && now > 2) to = -1; if (now <= 2 && leg[k.id].wind > .75f && Random.value < .02f + .10f * sk) { foreach (int b in near[to < 0 ? g.at : to]) if (b != g.at && !Taken(b, k) && dist[b] > now + 1) { to = b; hop = true; break; } } return true;
    }

    // ── 카메라 ── 정글짐을 가운데 두고 내 쪽에서 봄. 마우스로 사방을 둘러봄
    void Cam(bool cut)
    {
        float dt = Mathf.Max(1e-4f, Time.deltaTime); var g = Me_; var p = L(My.a.transform.position); bool top = live && IsTop(g.at); float a = Mathf.Atan2(p.z, p.x); if (!top || cut) camA += Mathf.DeltaAngle(camA * Mathf.Rad2Deg, a * Mathf.Rad2Deg) * Mathf.Deg2Rad * (cut ? 1 : 1 - Mathf.Exp(-4.5f * dt)); camOff -= stroke.x * 2.6f; camOff = Mathf.Repeat(camOff + Mathf.PI, Mathf.PI * 2) - Mathf.PI; camP = Mathf.Clamp(camP - stroke.y * 1.8f, -.05f, 1.15f); still_ = stroke.sqrMagnitude > 1e-6f ? 0 : still_ + dt; if (still_ > .9f && g != null && g.t < 1) { camOff = Mathf.Lerp(camOff, 0, 1 - Mathf.Exp(-1.6f * dt)); camP = Mathf.Lerp(camP, .30f, 1 - Mathf.Exp(-1.0f * dt)); }
        var look = new Vector3(p.x * .72f, Mathf.Max(.75f, p.y + .62f), p.z * .72f); float ang = camA + camOff, pit = camP + (top ? .30f : 0); Vector3 At(float d, float q) => look + new Vector3(Mathf.Cos(ang) * Mathf.Cos(q), Mathf.Sin(q), Mathf.Sin(ang) * Mathf.Cos(q)) * d; bool Hit(Vector3 c) { for (int i = 0; i < walls.Count; i++) { var w = walls[i]; if (Mathf.Abs(w.x) < .3f && Mathf.Abs(w.y) < .3f) continue; if (c.y < (w.z > 5 || w.w > 5 ? 1.2f : tall[i]) + .12f && Mathf.Abs(c.x - w.x) < w.z + .16f && Mathf.Abs(c.z - w.y) < w.w + .16f) return true; } return false; }
        float D = 2.75f; var at = At(D, pit); for (int i = 0; i < 9 && (Hit(at) || Hit(Vector3.Lerp(look, at, .75f))); i++) { pit = Mathf.Min(1.2f, pit + .13f); at = At(D - i * .06f, pit); } cam.clear = false; Glide(at, look, 50, .22f, cut);
    }
    protected override void Keep() { }

    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; if (!live || Me_.stun > 0) return; var g = Me_; bool ready = g.t >= 1 && g.grab < 0; if (ready && g.wait <= -.01f && Time.time > botTap) { botDir = -1; botHop = botGrab = false; float w = leg[0].wind; if (Plan(My, skill, out int to, out bool hop, out var gr)) { botDir = to; botHop = hop; botGrab = gr != Vector3.zero; } botTap = Time.time + Mathf.Lerp(.16f, .02f, skill); }
        press = botGrab && Mathf.Repeat(t, .12f) < .06f; if (botDir < 0 || botDir == g.at) return; var d = (spot[botDir] - spot[g.at]).normalized; var r = stage.InverseTransformDirection(cam.transform.right); var f = stage.InverseTransformDirection(cam.transform.forward); f.y = 0; f.Normalize(); float x = Vector3.Dot(d, r), y = Vector3.Dot(d, (Vector3.up + f * .9f).normalized); if (Mathf.Abs(x) > Mathf.Abs(y)) { kD = x > 0; kA = x < 0; } else { kW = y > 0; kS = y < 0; } kSpace = botHop && Mathf.Repeat(t, .1f) < .05f; if (skill > .7f && !botHop && g.t < 1 && g.t < .7f) kW = kA = kS = kD = false;
    }
    protected override void Wipe() { live = false; foreach (var k in kid) { k.a.quick = 4; k.a.reachW = k.a.reachW2 = k.a.shrug = 0; if (k == My && k.a.transform.position.y > W(Vector3.zero).y + .1f) { var o = k.m.p.normalized; k.m.p = o * 1.75f; } } base.Wipe(); }
}
