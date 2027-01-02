using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 지옥탈출. 땅이 지옥. 술래는 눈을 감고 소리만 듣고 다님. 나머지는 놀이기구랑 종이 상자를 건너다님
// 술래가 "지옥탈출!" 외쳤을 때 땅에 있으면 걸림. 아무도 땅에 없으면 술래가 셋을 세야 해서 그 틈에 건너감. 돌멩이를 던져서 헛외치게 만들 수 있음
// 술래가 셀 때 건너면 1점, 듣고 있을 때 건너면 2점, 코앞을 지나가면 3점, 술래로 잡으면 3점. 덕배보다 먼저 열다섯 점
public class Jiok : Ddwi
{
    public static float hard = .3f; public static bool first; const float Limit = 60, Touch = .44f, CryT = .46f; const int Win = 15; public Material somun;
    protected override string[] Hello => new[] { "야, 상자 다 깔아 놨다. 지옥탈출 하자.", "지옥탈출 하자. 상자 슈퍼에서 얻어 왔다." }; protected override string[] Again => new[] { "야, 또 해. 상자 아직 안 찢어졌다.", "또 해. 아까 형들 떠들어서 하나도 안 들렸다." };
    class Isle { public Vector2 c, h, box; public float on, loud; public int kind; public string snd; }      // kind 0 타이어, 1 작은 타이어, 2 토관, 3 시소, 4 종이 상자. h는 설 수 있는 반 너비, box는 막힌 반 너비
    class Rol { public int at = -1, l1 = -1, l2 = -1, goal = -1, to = -1, pt; public float y, t = -1, sec, y0, y1, arc, stride, wait = 1, stun, safe, cool, giggle = 3, near = 9, grab = -1, gt, tick; public Vector2 a, b, way, ear, roam; public float earT = 9, shout = -1; public bool sneak, wHop, wCry, wGrab, wStone; }
    readonly List<Isle> isles = new List<Isle>(); readonly Rol[] ro = new Rol[7]; readonly float[] y0_ = new float[7]; Rol Of(Kid k) => ro[k.id]; Kid it; float left_, cry = -1; bool calm, wasGround; int stones, close_, swaps, tags, blank; readonly List<GameObject> cards = new List<GameObject>(); Vector2 lo, hi; bool dry;
    string Nm(Kid k) => k == My ? "나" : k.name; static AudioClip Teong => Sfx.New("지탈통", .5f, (t, r) => (Mathf.Sin(6.2832f * 138 * t) * .6f + Mathf.Sin(6.2832f * 311 * t) * .25f) * Mathf.Exp(-t * 9) + ((float)r.NextDouble() - .5f) * .5f * Mathf.Exp(-t * 80)); static AudioClip Gomu => Sfx.New("지탈고무", .18f, (t, r) => Mathf.Sin(6.2832f * (150 * t - 180 * t * t)) * .8f * Mathf.Exp(-t * 26) + ((float)r.NextDouble() - .5f) * .2f * Mathf.Exp(-t * 90));
    static AudioClip Ppi => Sfx.New("지탈삐걱", .42f, (t, r) => { float f = 620 + 240 * Mathf.Sin(t * 17), s = 0; for (int i = 1; i < 6; i++) s += Mathf.Sin(6.2832f * f * i * t + i) / i; return s * .16f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .42f)) * (.6f + .4f * Mathf.Sin(t * 210)); }); static AudioClip Dol => Sfx.New("지탈돌", .16f, (t, r) => (Mathf.Sin(6.2832f * 1750 * t) * .35f + Mathf.Sin(6.2832f * 2630 * t) * .2f) * Mathf.Exp(-t * 48) + ((float)r.NextDouble() - .5f) * .6f * Mathf.Exp(-t * 130));
    static AudioClip Geol => Sfx.New("지탈상자", .30f, (t, r) => ((float)r.NextDouble() - .5f) * (.7f * Mathf.Exp(-t * 16) + .5f * Mathf.Exp(-Mathf.Abs(t - .09f) * 50)) + Mathf.Sin(6.2832f * 95 * t) * .5f * Mathf.Exp(-t * 30));

    // ── 설 자리 ──
    void Lay()
    {
        if (isles.Count > 0) return; void I(float x, float y, float hx, float hy, float bx, float by, int kind, float on, float loud) { var p = L(Ch.V(x, y, 0)); isles.Add(new Isle { c = new Vector2(p.x, p.z), h = new Vector2(hx, hy), box = new Vector2(bx, by), kind = kind, on = on, loud = loud }); }
        I(-9.97f, -5.2f, 1.38f, .03f, 1.66f, .12f, 0, .50f, .30f); I(-1.9f, -9.2f, 3.1f, .03f, 3.2f, .10f, 1, .44f, .25f); I(-5.1f, -4.25f, 1.02f, .08f, 1.22f, .65f, 2, .86f, .85f); I(-8.2f, .2f, .84f, .04f, 1.2f, 1.7f, 3, .72f, 1); foreach (var (x, y, a) in new[] { (-1.2f, -1.1f, 12f), (-5.5f, 2.1f, -20f), (2.7f, -1.7f, 35f), (1.7f, -5.4f, -8f), (-8.6f, -8.1f, 24f), (-3.0f, -6.6f, -30f) }) { I(x, y, .30f, .30f, .1f, .1f, 4, .32f, .55f); Card(isles[^1].c, a); }
        var A = L(Ch.V(-12.5f, -9.75f, 0)); var B = L(Ch.V(4.4f, 3.1f, 0)); lo = new Vector2(Mathf.Min(A.x, B.x), Mathf.Min(A.z, B.z)); hi = new Vector2(Mathf.Max(A.x, B.x), Mathf.Max(A.z, B.z));
    }
    // 펼친 종이 상자. 접힌 금이랑 들린 날개, 가운데 누런 테이프
    void Card(Vector2 c, float yaw)
    {
        var o = new GameObject("상자"); o.transform.SetParent(stage, false); o.transform.localPosition = new Vector3(c.x, .006f, c.y); o.transform.localRotation = Quaternion.Euler(0, yaw, 0); var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>(); void Q(Vector3 a, Vector3 b, Vector3 q, Vector3 d) { var m = Vector3.Cross(b - a, d - a).normalized; if (m.y < 0) m = -m; for (int s = 0; s < 2; s++) { int k = v.Count; v.AddRange(new[] { a, b, q, d }); for (int i = 0; i < 4; i++) n.Add(s == 0 ? m : -m); bool up = Vector3.Cross(b - a, d - a).y > 0 == (s == 0); t.AddRange(up ? new[] { k, k + 1, k + 2, k, k + 2, k + 3 } : new[] { k, k + 2, k + 1, k, k + 3, k + 2 }); } }
        float w = .42f, h = .34f; Q(new Vector3(-w, .008f, -h), new Vector3(w, .008f, -h), new Vector3(w, .008f, h), new Vector3(-w, .008f, h)); foreach (int s in new[] { -1, 1 }) { float u = R(.02f, .07f), q = R(.01f, .05f); Q(new Vector3(-w + .02f, .008f, s * h), new Vector3(w - .02f, .008f, s * h), new Vector3(w - .03f, u, s * (h + .19f)), new Vector3(-w + .03f, u * .7f, s * (h + .19f))); Q(new Vector3(s * w, .008f, -h + .02f), new Vector3(s * w, .008f, h - .02f), new Vector3(s * (w + .17f), q, h - .03f), new Vector3(s * (w + .17f), q * 1.4f, -h + .03f)); }
        Mesh M() { var m = new Mesh(); m.SetVertices(v); m.SetNormals(n); m.SetTriangles(t, 0); m.RecalculateBounds(); return m; } o.AddComponent<MeshFilter>().sharedMesh = M(); o.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(new Color32(178, 134, 84, 255), .08f); v.Clear(); n.Clear(); t.Clear(); Q(new Vector3(-w, .0105f, -.03f), new Vector3(w, .0105f, -.03f), new Vector3(w, .0105f, .03f), new Vector3(-w, .0105f, .03f)); foreach (float x in new[] { -w, w }) Q(new Vector3(x - .004f, .0108f, -h), new Vector3(x + .004f, .0108f, -h), new Vector3(x + .004f, .0108f, h), new Vector3(x - .004f, .0108f, h)); var tape = new GameObject("테이프"); tape.transform.SetParent(o.transform, false); tape.AddComponent<MeshFilter>().sharedMesh = M(); tape.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(new Color32(150, 104, 56, 255), .5f); cards.Add(o);
    }
    static float Top(Isle s, Vector2 p) { float dx = p.x - s.c.x; switch (s.kind) { case 0: { float q = Mathf.Abs(Mathf.Repeat(dx + .41f + 1.23f, .82f) - .41f); return .03f + Mathf.Sqrt(Mathf.Max(.06f, .185f - q * q)); } case 1: { float q = Mathf.Abs(Mathf.Repeat(dx + .31f + 3.1f, .62f) - .31f); return .02f + Mathf.Sqrt(Mathf.Max(.028f, .084f - q * q)); } case 2: return 1.08f; case 3: return .60f; default: return .02f; } }
    static Vector2 Edge(Isle s, Vector2 p) => new Vector2(Mathf.Clamp(p.x, s.c.x - s.h.x, s.c.x + s.h.x), Mathf.Clamp(p.y, s.c.y - s.h.y, s.c.y + s.h.y)); static float Reach(Isle s, Vector2 p) => (Edge(s, p) - p).magnitude;
    // 올라가기 좋은 데
    Vector2 Door(Isle s, Vector2 p) { if (s.kind == 4) return s.c; var best = s.c; float b = 99; void T(Vector2 q) { float d = (q - p).magnitude + (Inside(q, .16f) ? 9 : 0) + (q.x < lo.x || q.x > hi.x || q.y < lo.y || q.y > hi.y ? 9 : 0); if (d < b) { b = d; best = q; } } foreach (int e in new[] { -1, 1 }) { T(new Vector2(s.c.x + e * (s.box.x + .26f), s.c.y)); if (s.kind != 3) T(new Vector2(Mathf.Clamp(p.x, s.c.x - s.h.x, s.c.x + s.h.x), s.c.y + e * (s.box.y + .26f))); } return best; }
    int Close(Vector2 p, float far) { int b = -1; float d = far; for (int i = 0; i < isles.Count; i++) { float q = Reach(isles[i], p) - isles[i].on; if (q < d) { d = q; b = i; } } return b; }

    protected override float Fence(Vector2 p) { float o = Mathf.Max(Mathf.Max(lo.x + .25f - p.x, p.x - hi.x + .25f), Mathf.Max(lo.y + .25f - p.y, p.y - hi.y + .25f)); return o > 0 ? 2.5f + o * 4 : o > -.7f ? (o + .7f) * .6f : 0; }
    protected override Vector2 Yard => new Vector2(.4f, .6f); protected override Vector3 Behind { get { var b = base.Behind; b.y += Of(My) == null ? 0 : Of(My).y * .85f; return b; } }
    protected override void Wipe() { Clean(); base.Wipe(); } void Clean() { for (int i = 0; i < kid.Count; i++) if (isles.Count > 0) kid[i].y = y0_[i]; foreach (var c in cards) if (c) c.SetActive(false); if (dark) dark.SetActive(false); foreach (var k in kid) if (ro[k.id] != null) ro[k.id].y = 0; }

    protected override IEnumerator Rounds()
    {
        for (int i = 0; i < 7; i++) { ro[i] = new Rol(); leg[i] = new Legs(); if (isles.Count == 0) y0_[i] = kid[i].y; } Lay(); foreach (var c in cards) c.SetActive(true); score[0] = score[1] = 0; Count(); lookY = lookP = 0; cam.Cut(); Eye(true); int n = 0; close_ = tags = blank = 0;
        while (score[0] < 2 && score[1] < 2) { n++; yield return Bout(n); } bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); Clean(); foreach (var c in cards) c.SetActive(true);
        yield return Finale(win, win ? "이겼다!" : "졌다", k => k == My ? win : k == Deok ? !win : win, null);
    }
    IEnumerator Bout(int n)
    {
        phase = "모임"; talk.Hint(); Fresh_(); for (int i = 0; i < 7; i++) { ro[i] = new Rol { giggle = R(2, 6), wait = R(.5f, 2) }; kid[i].y = y0_[i]; } it = null; cry = -1; stones = 3; swaps = 0; hud.Tag(); foreach (var k in kid) if (k != My) k.skill = Mathf.Clamp01(Skills[k.id] + (hard - .3f) * .6f); for (int i = 0; i < 14; i++) inn[i].w = 0; close = 1;
        yield return Gather(k => Yard + Dir(k.id / 7f * 6.2832f) * .78f, k => k.id / 7f * 360 + 180, 3.6f, 6); Tell(Deok, "안 내면 술래, 가위바위보!"); foreach (var k in kid) StartCoroutine(Pat(k, () => W(F3(Yard + (k.m.p - Yard) * .45f) + Vector3.up * .84f), 1)); for (float t = 0; t < 1.3f; t += Time.deltaTime) { float dt = Time.deltaTime; stroke = Pad.Stroke(); Turn_(); foreach (var k in kid) { k.m.v = Vector2.zero; Pose(k, dt); } View(dt); yield return null; }
        it = first ? My : kid[Random.Range(0, 7)]; if (it == My && !first && Random.value < .4f) it = kid[Random.Range(1, 7)]; hud.Big(it == My ? "내가 술래!" : $"{Malssi.I(it.name)} 술래!", 1.1f, it == My ? Pale : Gold); Malhae(it, "눈감음", true); Begin(4.2f); left_ = Limit; int won = -1; bool late = false; phase = "세기"; float T = 0;
        while (won < 0)
        {
            T += Time.deltaTime; calm = Of(it).stun > .5f && cry < 0; phase = T < 4.2f ? "세기" : it == My ? "술래" : "건너기"; if (T > 4.2f) left_ -= Time.deltaTime; Tick_(); int a = Of(My).pt, b = Of(Deok).pt; hud.Tag($"나 {a} : {b} {Deok.name}", $"{Mathf.CeilToInt(Mathf.Max(0, left_))}초" + (it == My ? "" : $", 돌 {stones}개"));
            if (left_ < 12 && !late) { late = true; if (it != Deok && it != My) Malhae(Deok, b > a ? "앞섬" : "뒤짐", true); } if (a >= Win || b >= Win) won = a >= Win ? 0 : 1; else if (left_ <= 0 && a != b) won = a > b ? 0 : 1; else if (left_ <= -15) won = it == My ? 1 : 0; yield return null;
        }
        score[won]++; Count(); last = $"{n}판 {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} 점수 {Of(My).pt}:{Of(Deok).pt} {T - 4.2f:0}초, 술래 바뀜 {swaps}, 헛외침 {blank}, 아슬 {close_}, 내가 잡음 {tags}"; phase = "쉼"; talk.Hint(); hud.Tag(); hud.Big($"{score[0]} 대 {score[1]}", 1.5f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f); foreach (var k in kid) k.a.Face(k == it ? 4 : 2); calm = true; Of(it).stun = 9; for (float t = 0; t < 1.6f; t += Time.deltaTime) { Tick_(true); yield return null; }
    }
    void Begin(float sec) { var r = Of(it); r.stun = sec; r.cool = 0; r.shout = -1; r.earT = 9; r.goal = -1; r.roam = Vector2.zero; it.a.Face(1); Hints(); int say = Mathf.Min(3, (int)(sec / .8f)); StartCoroutine(Count_(it, sec - say * .8f, say)); }
    IEnumerator Count_(Kid k, float wait, int n) { yield return new WaitForSeconds(Mathf.Max(0, wait)); string[] s = { "하나", "둘", "셋!" }; for (int i = 3 - n; i < 3 && it == k; i++) { Voice.Say(k.mouth, s[i], k.high, .3f * Mathf.Max(.4f, Near(k))); if (k != My) talk.Tell(k.a.Head, s[i], false, true); yield return new WaitForSeconds(.72f); } }
    void Hints() { Sibeom.Jjokji(hud, it == My ? "Jiok 술래" : "Jiok"); if (it == My) talk.Hint("W A S D", "더듬더듬 걷기", "왼쪽 단추", "지옥탈출!", "Space", "덥석 잡기"); else talk.Hint("Space", "뛰어 건너기", "오른쪽 단추 꾹", "살금살금 걷기", "왼쪽 단추", "돌멩이 던지기"); }

    // ── 소리 ── 술래가 나면 물결로 보이고, 애들이면 그쪽으로 감
    readonly Vector4[] atv = new Vector4[14], inn = new Vector4[14]; int pi; GameObject dark; float darkW; static readonly Vector3[] Hue = { new Vector3(1, .78f, .42f), new Vector3(1, .5f, .62f), new Vector3(.75f, .88f, 1), new Vector3(.55f, .95f, .8f) };
    void Noise(Vector2 p, float loud, int kind, Kid who = null)
    {
        var w = W(new Vector3(p.x, .25f, p.y)); atv[pi] = new Vector4(w.x, w.y, w.z, 0); var h = Hue[kind]; inn[pi] = new Vector4(h.x, h.y, h.z, 2 + 5.5f * loud); pi = (pi + 1) % 14; if (it == null || it == who) return; var r = Of(it); float d = (p - it.m.p).magnitude; if (d > 1.5f + 7 * loud) return; if (r.earT > .5f || d < (r.ear - it.m.p).magnitude + 1) { r.ear = p + Random.insideUnitCircle * d * .16f; r.earT = 0; }
        if (kind == 0 && r.shout < 0 && r.cool <= 0 && r.stun <= 0 && cry < 0 && Random.value < .22f + .35f * hard) r.shout = Mathf.Lerp(.60f, .22f, hard) + R(0, .25f);
    }
    void Dark(float dt)
    {
        if (!dark) { dark = new GameObject("눈 감음"); var m = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(.5f, -.5f), new Vector3(.5f, .5f), new Vector3(-.5f, .5f) }, triangles = new[] { 0, 2, 1, 0, 3, 2 }, bounds = new Bounds(Vector3.zero, Vector3.one * 500) }; dark.AddComponent<MeshFilter>().sharedMesh = m; var q = dark.AddComponent<MeshRenderer>(); q.sharedMaterial = somun; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        for (int i = 0; i < 14; i++) atv[i].w += dt; darkW = Mathf.MoveTowards(darkW, it == My && phase != "쉼" ? 1 : 0, dt * 2.2f); dark.SetActive(darkW > 0); dark.transform.position = cam.transform.position; if (darkW <= 0 || !somun) return; somun.SetFloat("_On", Mathf.SmoothStep(0, 1, darkW)); somun.SetVectorArray("_SomunAt", atv); somun.SetVectorArray("_SomunIn", inn); somun.SetVector("_SomunMe", W(F3(My.m.p)));
    }

    // ── 뛰기 ──
    void Hop_(Kid k, Vector2 b, int to)
    {
        var r = Of(k); if (r.t >= 0) return; r.t = 0; r.a = k.m.p; r.b = b; r.to = to; r.y0 = r.y; r.y1 = to < 0 ? 0 : Top(isles[to], b); float d = (b - r.a).magnitude; r.sec = .24f + .11f * d + .20f * Mathf.Max(0, r.y1 - r.y0); r.arc = .10f + .11f * d; if (r.at >= 0) { Noise(k.m.p, isles[r.at].loud * .35f, 3, k); r.near = 9; } r.at = -1; k.a.Kick(1, .5f); Snd("sarak", .3f * Near(k), 1.1f); if (k == My) Rumble(.2f, .04f);
    }
    void Land(Kid k)
    {
        var r = Of(k); r.t = -1; r.at = r.to; r.y = r.y1; r.gt = 0; if (r.at < 0) { Snd("sabak", .5f * Near(k), .9f); Noise(k.m.p, .55f, 0, k); puffs.Dust(k.m.p, .5f, 6); return; } var s = isles[r.at]; Sfx.Play(ear, s.kind < 2 ? Gomu : s.kind == 2 ? Teong : s.kind == 3 ? Ppi : Geol, .6f * Mathf.Max(.15f, Near(k)), R(.92f, 1.1f)); Noise(k.m.p, s.loud, 3, k); r.wait = Mathf.Lerp(3.2f, 1.2f, k == Deok ? hard + .2f : k.skill) + R(0, 1.2f); r.goal = -1; r.sneak = false;
        if (r.at == r.l1 || r.at == r.l2) return; bool start = r.l1 < 0; r.l2 = r.l1; r.l1 = r.at; if (start) return; if (phase == "세기") return; bool dare = r.near < 1.7f; int got = dare ? 3 : calm ? 1 : 2; r.pt += got; if (k == My) { if (dare) Malhae(My, "코앞"); Snd("ting", dare ? .6f : .35f, dare ? 1.2f : 1); if (dare) { close_++; cam.Punch(.3f); } } else if (it != My && Random.value < (k == Deok ? .3f : .18f)) Malhae(k, dare && k == Deok ? "코앞" : "건넘");      // 내가 눈 감았을 때는 말풍선으로 자리가 들키니 안 함
    }
    // 가려는 쪽에 있는 자리로. 멀면 땅으로 뜀
    void Leap(Kid k, Vector2 d, int want = -1)
    {
        var r = Of(k); if (r.t >= 0 || r.stun > 0 || k == it) return; if (d.sqrMagnitude < .01f) d = k.m.Fore; d.Normalize(); var p = k.m.p; int b = -1; float bs = -9; for (int i = 0; i < isles.Count; i++) { if (i == r.at || want >= 0 && i != want) continue; var e = Edge(isles[i], p) - p; float q = e.magnitude, dot = Vector2.Dot(e / Mathf.Max(.01f, q), d), far = r.at >= 0 ? 1.75f : isles[i].on + .75f; if (q > far || want < 0 && q > .3f && dot < .55f) continue; float s = dot - q * .3f; if (s > bs) { bs = s; b = i; } }
        if (b >= 0) { Hop_(k, Edge(isles[b], p), b); return; } if (r.at < 0) return; for (float f = .55f; f < 2.2f; f += .1f) { var q = p + d * f; if (!Inside(q, .20f) && Reach(isles[r.at], q) > .42f) { Hop_(k, q, -1); return; } }
    }
    void Stone(Kid k, Vector2 to) { StartCoroutine(Throw(k, to)); }
    IEnumerator Throw(Kid k, Vector2 to)
    {
        StartCoroutine(Pat(k, () => W(F3(k.m.p + (to - k.m.p).normalized * .3f) + Vector3.up * (1.05f + Of(k).y)), .3f)); Snd("whoosh", .35f * Near(k), 1.3f); yield return new WaitForSeconds(.12f); var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(g.GetComponent<Collider>()); g.transform.SetParent(stage, false); g.transform.localScale = new Vector3(.045f, .032f, .038f); g.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(new Color32(128, 122, 114, 255), .2f); var a = F3(k.m.p) + Vector3.up * (1 + Of(k).y); var d = (to - k.m.p).normalized; float T = .28f + .055f * (to - k.m.p).magnitude;
        for (int b = 0; b < 3; b++) { var e = F3(to) + Vector3.up * .02f; float h = b == 0 ? .7f : b == 1 ? .16f : .05f; for (float t = 0; t < T; t += Time.deltaTime) { float u = t / T; g.transform.localPosition = Vector3.Lerp(a, e, u) + Vector3.up * h * 4 * u * (1 - u); yield return null; } Sfx.Play(ear, Dol, .5f / (b + 1), R(.9f, 1.1f)); if (b < 2) Noise(to, b == 0 ? .8f : .5f, 0, null); puffs.Dust(to, .3f, 3); a = e; to += d * (.4f - .15f * b); T = .20f - .05f * b; } Destroy(g, 6);
    }

    // ── 외치기, 잡기 ──
    void Cry(Kid k) { var r = Of(k); if (cry >= 0 || r.stun > 0 || r.cool > 0 || r.grab >= 0) return; cry = 0; r.shout = -1; wasGround = Ground(My); Voice.Say(k.mouth, "지옥탈출!", k.high, .42f); talk.Tell(k.a.Head, "지옥……", k == My, true); }
    bool Ground(Kid k) { var r = Of(k); return k != it && r.at < 0 && r.t < 0 && r.safe <= 0; }
    void Judge()
    {
        cry = -1; var k = it; var r = Of(k); talk.Tell(k.a.Head, "탈출!", k == My, true); Noise(k.m.p, 1.5f, 2, k); cam.Shake(k == My ? .25f : .12f); var hit = kid.Where(Ground).OrderBy(q => Gap(q, k)).FirstOrDefault(); if (hit != null) { Swap(hit); return; }
        blank++; r.stun = 2.5f; r.cool = 2.6f; StartCoroutine(Count_(k, .5f, 3)); if (k != My && wasGround) { Of(My).pt++; close_++; Snd("ting", .45f, 1.1f); Rumble(.5f, .08f); cam.Punch(.4f); } if (k != My && Random.value < .4f) StartCoroutine(After(.7f, () => { var q = kid[Random.Range(1, 7)]; if (q != it) Malhae(q, "헛외침", true); }));
    }
    void Swap(Kid t, bool son_ = false)
    {
        var old = it; swaps++; if (old == My || old == Deok) Of(old).pt += 3; if (old == My) tags++; var o = Of(old); o.safe = 4; o.stun = 0; o.grab = -1; o.goal = -1; o.l1 = o.l2 = -1; o.sneak = false; old.a.Face(2); old.a.reachW = old.a.reachW2 = 0; it = t; var r = Of(t); if (r.at >= 0) { r.t = -1; var d = (Yard - t.m.p).normalized; Leap(t, d); r.safe = 0; } r.at = r.t >= 0 ? r.at : -1; r.sneak = false; t.a.Face(3); if (stones < 3) stones++; foreach (var k in kid) if (k != t) Of(k).safe = Mathf.Max(Of(k).safe, 3.2f); Snd("ttak", .6f, 1.1f); cam.Shake(.3f); Thud(.06f); if (old != t) { if (son_) Malhae(old, "덥석", true); else if (t == My || old == My) StartCoroutine(After(.6f, () => Malhae(old, "걸림", true))); } if (t == My) StartCoroutine(After(son_ ? .7f : 1.6f, () => { if (it == My) Malhae(My, "술래됨", true); })); hud.Big(t == My ? "내가 술래!" : $"{Malssi.I(t.name)} 술래!", 1, t == My ? Pale : Gold); Begin(3.4f);
    }
    void Grab(Kid k, Vector2 d) { var r = Of(k); if (r.grab >= 0 || r.stun > 0 || cry >= 0 || r.t >= 0) return; r.grab = 0; r.way = d.sqrMagnitude < .01f ? k.m.Fore : d.normalized; Snd("hwak", .5f * Near(k), 1.05f); if (k == My) Noise(k.m.p, .3f, 2, k); }

    // ── 한 박자 ──
    void Tick_(bool rest = false)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); Turn_(); if (cry >= 0) { cry += dt; if (cry > CryT) Judge(); }
        foreach (var k in kid)
        {
            var m = k.m; var r = Of(k); k.want = Vector2.zero; r.stun -= dt; r.safe -= dt; r.cool -= dt; r.earT += dt; r.giggle -= dt; bool seek = k == it; if (rest) { } else if (k == My) Mine(dt); else if (seek) { Hunt(k, dt); if (r.wCry) Cry(k); if (r.wGrab) Grab(k, r.ear - m.p); } else { Flee(k, dt); if (r.wStone) { r.wStone = false; Stone(k, k.m.p + Dir(R(0, 6.28f)) * R(3, 5)); } if (r.wHop) Leap(k, (r.goal >= 0 ? Door(isles[r.goal], m.p) : Yard) - m.p, r.at < 0 ? r.goal : Reach(isles[Mathf.Max(0, r.goal)], m.p) < 1.7f ? r.goal : -1); }
            if (r.t >= 0)
            {
                r.t += dt / r.sec; float u = Mathf.Clamp01(r.t), up = r.y1 > r.y0 ? 1 - (1 - u) * (1 - u) : u * u; m.p = Vector2.Lerp(r.a, r.b, u); m.v = (r.b - r.a) / r.sec; m.lean = m.leanV = Vector2.zero; r.y = Mathf.Lerp(r.y0, r.y1, up) + r.arc * 4 * u * (1 - u); float f = Mathf.Sin(u * Mathf.PI); k.f.fold[0] = .24f * f + (r.y1 - r.y0 > .5f ? .20f * f : 0); k.f.fold[1] = .14f * f; k.set = true; Aim(m, m.v, dt, 16);
                if (r.y1 - r.y0 > .6f) { var d = (r.b - r.a).normalized; var n = new Vector2(d.y, -d.x); k.a.reach = W(new Vector3(r.b.x - d.x * .2f + n.x * .16f, r.y1 + .02f, r.b.y - d.y * .2f + n.y * .16f)); k.a.reach2 = W(new Vector3(r.b.x - d.x * .2f - n.x * .16f, r.y1 + .02f, r.b.y - d.y * .2f - n.y * .16f)); k.a.reachW = k.a.reachW2 = Mathf.Clamp01(1.3f * Mathf.Sin(Mathf.Clamp01(u * 1.3f) * Mathf.PI)); } if (r.t >= 1) { k.set = false; k.f.fold[0] = k.f.fold[1] = 0; if (!seek) k.a.reachW = k.a.reachW2 = 0; Land(k); if (!seek && it != null) r.near = Mathf.Min(r.near, 9); }
            }
            else if (r.at >= 0) { var s = isles[r.at]; m.v = Vector2.ClampMagnitude(k.want, 1.4f); var q = Edge(s, m.p + m.v * dt); m.v = dt > 0 ? (q - m.p) / dt : m.v; m.p = Vector2.MoveTowards(m.p, q, dt * 2); m.lean = m.leanV = Vector2.zero; r.y = Mathf.Lerp(r.y, Top(s, m.p), 1 - Mathf.Exp(-16 * dt)); if (m.Speed > .4f) Aim(m, m.v, dt, 10); else Aim(m, it.m.p - m.p, dt, 3); Step_(k, dt, s.loud * .4f, 3); }
            else
            {
                r.y = Mathf.MoveTowards(r.y, 0, dt * 4); if (r.stun > 0 && seek || cry >= 0 && seek) k.want = Vector2.zero; if (r.grab >= 0) { r.grab += dt; m.v = r.way * 4.0f * (1 - .5f * r.grab / .24f); m.p += m.v * dt; Block(m); Aim(m, r.way, dt, 20); if (r.grab > .24f) { r.grab = -1; if (r.stun <= 0) { r.stun = k == My ? .55f : .75f; m.v *= .4f; } } } else { Drive(k, dt, seek ? 9 : 14); if (k == My) Face_(dt); else Aim(m, k.want, dt, 11); } m.p = new Vector2(Mathf.Clamp(m.p.x, lo.x, hi.x), Mathf.Clamp(m.p.y, lo.y, hi.y)); Step_(k, dt, seek ? .22f : r.sneak ? .05f : .62f, seek ? 2 : 0);
            }
            if (!seek && r.at < 0 && !calm) r.near = Mathf.Min(r.near, Gap(k, it)); k.y = y0_[k.id] + r.y; float cr = r.sneak && r.at < 0 ? .13f : 0; k.f.crouch = Mathf.MoveTowards(k.f.crouch, cr, dt); k.f.lean = Mathf.Lerp(k.f.lean, r.grab >= 0 ? 24 : r.sneak ? 10 : 0, 1 - Mathf.Exp(-12 * dt)); if (seek) Blind(k, dt); else Peer(k, it, dt, r.at >= 0); Pose(k, dt);
        }
        Bump(); foreach (var k in kid) if (Of(k).at >= 0) k.m.p = Edge(isles[Of(k).at], k.m.p); if (!rest && it != null && Of(it).stun <= 0 && cry < 0) foreach (var t in kid) if (t != it && Of(t).safe <= 0 && Gap(it, t) < Touch + (Of(it).grab >= 0 ? .20f : 0)) { Swap(t, true); break; }
        View(dt); Dark(dt);
    }
    void Step_(Kid k, float dt, float loud, int kind) { var r = Of(k); if (k.m.Speed < .5f) return; r.stride -= k.m.Speed * dt; if (r.stride > 0) return; r.stride = .62f; if (loud > .1f) Snd("sabak", .42f * loud * Mathf.Max(.2f, Near(k)), R(.85f, 1.1f)); if (loud > .1f) Noise(k.m.p, loud, kind, k); }
    // 눈 감은 술래. 두 손을 앞으로 뻗고 더듬더듬. 외칠 땐 손을 입에 모음
    void Blind(Kid k, float dt) { var r = Of(k); k.f.look = null; k.a.Face(r.grab >= 0 ? 5 : 1); var f = k.m.Fore; var n = new Vector2(f.y, -f.x); float s = Mathf.Sin(Time.time * 2.3f) * .09f, c = Mathf.Sin(Time.time * 1.7f + 1) * .09f, y = r.y; bool m = cry >= 0, w = r.stun > .6f && !m; Vector3 P(float z, float x, float h) => W(new Vector3(k.m.p.x + f.x * z + n.x * x, h + y, k.m.p.y + f.y * z + n.y * x)); k.a.reach = m ? P(.15f, .07f, .96f) : w ? P(.12f, .06f, 1.02f) : P(.40f, .13f + s, .86f + c); k.a.reach2 = m ? P(.15f, -.07f, .96f) : w ? P(.12f, -.06f, 1.02f) : P(.40f, -.13f + c, .84f + s); k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, 1, dt * 5); }

    protected override bool OreunDwi => false;
    void Mine(float dt)
    {
        var r = Of(My); var go = My.want; if (it == My) { My.want = Keys(2.0f); var d = My.want.sqrMagnitude > .1f ? My.want : Front; if (MouseHit) Cry(My); else if (Down(Key.Space)) Grab(My, d); return; }
        r.sneak = Pad.Ms != null && Pad.Ms.rightButton.isPressed || Pad.Gm != null && Pad.Gm.leftTrigger.isPressed; My.want = Keys(r.sneak ? 1.25f : 3.35f); var w = My.want.sqrMagnitude > .1f ? My.want : Front; if (Down(Key.Space)) Leap(My, w); else if (r.at < 0 && r.t < 0 && My.want.sqrMagnitude > .1f) { int i = Close(My.m.p, 0); if (i >= 0 && Vector2.Dot((isles[i].c - My.m.p).normalized, My.want.normalized) > .2f) Hop_(My, Edge(isles[i], My.m.p), i); }
        if (MouseHit && stones > 0 && r.t < 0) { stones--; Stone(My, My.m.p + (third ? Ahead : Front) * 5.2f); }
    }

    // ── 애들 머리 ──
    void Hunt(Kid k, float dt)
    {
        var r = Of(k); r.wCry = r.wGrab = false; if (r.stun > 0 || cry >= 0) return; if (r.shout >= 0) { r.shout -= dt; if (r.shout < 0) { r.wCry = true; return; } } r.tick -= dt; bool hot = r.earT < 3.2f; if (!hot && (r.roam == Vector2.zero || (r.roam - k.m.p).magnitude < .9f || r.tick < 0)) { r.tick = R(3, 5); var o = isles.OrderBy(s => (s.c - k.m.p).magnitude + R(0, 4)).Skip(1).First(); r.roam = Door(o, k.m.p); } var to = hot ? r.ear : r.roam; float d = (to - k.m.p).magnitude; if (d > .25f) k.want = Route(k.m.p, to) * Mathf.Lerp(1.5f, 2.3f, hard) * (hot ? 1 : .75f); if (k.m.Speed < .3f && hot && d > .8f && r.earT > 1) r.earT = 9; if (hot && d < 1.05f && r.earT < 1.4f) r.wGrab = true; else if (hot && d < .5f) r.earT = 9;
    }
    int Pick(Kid k) { var r = Of(k); int b = -1; float bs = -99; for (int i = 0; i < isles.Count; i++) { if (i == r.at || i == r.l1 || i == r.l2) continue; var s = isles[i]; float d = Reach(s, k.m.p); if (d > 7.5f) continue; int full = kid.Count(q => q != k && Of(q).at == i); if (full >= (s.kind == 4 ? 2 : 3)) continue; float v = -d * .5f + Mathf.Min(4, (s.c - it.m.p).magnitude) * .4f + R(0, 1.6f) - s.loud * .5f; if (v > bs) { bs = v; b = i; } } return b; }
    float ToWay(Vector2 a, Vector2 b, Vector2 p) { var d = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(.01f, d.sqrMagnitude)); return (a + d * t - p).magnitude; }
    void Flee(Kid k, float dt)
    {
        var r = Of(k); float sk = k.skill, d = Gap(k, it); r.wHop = false; if (r.t >= 0) return; if (r.giggle < 0) { r.giggle = R(3, 7); if (d < 3.4f && !calm && k != My && r.at >= 0 && Random.value < .8f - .4f * sk) { if (it != My) Shout(k, "킥킥", "풉", "히히"); else Voice.Say(k.mouth, "킥킥", k.high, .2f * Near(k)); Noise(k.m.p, .42f, 1, k); } }
        if (r.at >= 0)
        {
            r.wait -= dt; if (r.goal < 0 || r.goal == r.at) r.goal = Pick(k); if (r.goal < 0) return; var door = Door(isles[r.goal], k.m.p); bool scared = !calm && cry < 0 && d < 1.6f && Vector2.Dot(it.m.v, k.m.p - it.m.p) > .05f, open = ToWay(k.m.p, door, it.m.p) > 1.7f && d > 2; bool go = cry >= 0 ? false : scared ? Random.value < dt * (.6f + 3 * sk) : calm ? Of(it).stun > 1.2f && Random.value < dt * (1 + 3 * sk) : r.wait < 0 && open && Random.value < dt * 2.5f; if (r.wait < -5) { r.goal = -1; r.wait = 1; return; }
            if (go) { float far = Reach(isles[r.goal], k.m.p); r.wHop = true; r.sneak = !calm && !scared && far > 1.7f && Random.value < .15f + .55f * sk; if (k == Deok && !calm && !scared && far > 1.7f && Random.value < hard * .8f) r.wStone = true; }
        }
        else
        {
            r.gt += dt; if (r.goal < 0) { r.goal = r.gt > 6 || calm && Of(it).stun < 1.5f ? Close(k.m.p, 99) : Pick(k); if (r.goal < 0) r.goal = Close(k.m.p, 99); } if (r.gt > 7) { r.gt = 0; r.goal = Close(k.m.p, 99); } var s = isles[r.goal]; var door = Door(s, k.m.p); float e = Reach(s, k.m.p); if (cry >= 0 || d < 1.6f) r.sneak = false; var w = Route(k.m.p, door); if (d < 2.4f && !calm) w = Steer(k, w, .5f, new[] { it }); if ((door - k.m.p).magnitude < .5f) w = (door - k.m.p).normalized; k.want = w * (r.sneak ? 1.25f : 3.25f); if (e < s.on || cry >= 0 && e < s.on + .72f && Random.value < dt * (3 + 14 * sk)) r.wHop = true;
        }
    }

    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kR = kQ = kE = false; press = false; if (it == null || phase is not ("건너기" or "술래" or "세기")) return; var r = Of(My); float sk = My.skill, y = r.stun; My.skill = skill; float dt = Time.deltaTime;
        if (it == My) { if (r.stun > 0) { My.skill = sk; return; } bool gnd = kid.Any(k => Ground(k) && Gap(k, My) < 9); if (gnd) { if (r.shout < 0) r.shout = Mathf.Lerp(1.3f, .3f, skill); } r.shout -= dt; Hunt(My, 0); if (r.shout > -.05f && r.shout < 0 && cry < 0 && (gnd || skill < .4f)) press = Mathf.Repeat(t, .1f) < .05f; if (!gnd && r.shout < 0) r.shout = -1; if (r.wGrab) kSpace = Mathf.Repeat(t, .2f) < .1f; }
        else { Flee(My, dt); if (r.wHop) { var g = isles[Mathf.Max(0, r.goal)]; var d = (r.at >= 0 && Reach(g, My.m.p) > 1.7f ? Door(g, My.m.p) : Edge(g, My.m.p)) - My.m.p; My.want = d.normalized * 3; kSpace = true; } if (r.at >= 0 && !r.wHop) My.want = Vector2.zero; if (!calm && r.at >= 0 && r.wait < .3f && stones > 0 && Gap(My, it) < 6 && Random.value < dt * .5f * skill) press = true; }
        var want = My.want; My.want = Vector2.zero; My.skill = sk; if (want.magnitude > .2f) { mv = LookTo(want); Press(want.normalized); }
    }
}
