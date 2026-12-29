#if EOL
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 숨바꼭질 간단한 판(./shot.sh sum -). 상가 맵, 길 찾기, 카메라, 가위바위보는 얼음땡(EolPan) 것을 그대로 씀
// 술래가 마당 나무에 얼굴 대고 세는 동안 숨음 → 찾으면 이름 부르고 나무까지 달리기. 먼저 짚는 쪽이 이김("야도!")
// 재미는 여기: 몰래 가서 나무를 짚으면 잡힌 애들까지 다 풀림. 참고 기다릴수록 크게 벌지만 그만큼 술래가 가까워짐
// 처음 잡힌 애가 다음 술래. 네 번 하면 엄마가 부름. 숨은 데가 얼마나 안 보이는지는 맵을 깔 때 재 둠(Nooks)
// 시험: 얼음땡이랑 같음(-eol <폴더> -sec -skill -every). -be 0|1이면 내가 숨는 쪽만|술래만
public partial class EolPan
{
#if SUM
    const bool Sum = true;
#else
    const bool Sum = false;
#endif
    // 만지면서 맞출 숫자
    const float CountT = 12, CountMine = 9, RoundT = 75, After = 9, Touch_ = .92f; const int Rounds = 4;      // 세는 시간(남, 나), 한 번 하는 시간, 내가 끝난 뒤 기다리는 시간, 나무에 손 닿는 거리
    const float EyeH = 1.22f, Sight = 9, Wide_ = 68;      // 눈높이, 보이는 거리, 옆으로 보이는 각도
    float Seek => Mathf.Lerp(2.2f, 2.9f, lv); float RaceIt => Mathf.Lerp(3.6f, 4.4f, lv); float RaceKid(Kid k) => Mathf.Lerp(3.75f, 4.4f, lv) * (.80f + .22f * k.pace);

    enum H { Hid, Race, Safe, Out }
    class Sm { public Vector2 at; public float stuck; public H h; public float seen, nerve, giggle, show, stay, vis; public bool go, been; public Vector2 spot, back; public Renderer[] r; public int order; }
    readonly Dictionary<Kid, Sm> sm = new Dictionary<Kid, Sm>(); Vector2 tree = new Vector2(3.5f, -2.6f); readonly float[,] home_ = new float[G, G];
    readonly List<(Vector2 p, float cozy)> nooks = new List<(Vector2, float)>(); readonly Dictionary<int, float> checked_ = new Dictionary<int, float>();
    int round, goal = -1, outN; float cap, lookT, susT, shout, stuckT, scan, peek, peekK, beat, missT, hearT, goalT; Kid sus; Vector2 susAt, stuckAt; bool peekHit; int be = -1; Kid next; string line_ = "";
    LineRenderer mark;
    Sm S_(Kid k) { if (!sm.TryGetValue(k, out var s)) sm[k] = s = new Sm { r = k.t.GetComponentsInChildren<Renderer>(true).Where(r => r is SkinnedMeshRenderer or MeshRenderer).Where(r => r.enabled).ToArray() }; return s; }
    IEnumerable<Kid> Hiders => All.Where(k => k != it); bool InPlay(Kid k) => S_(k).h is H.Hid or H.Race;
    static readonly string[] Song = { "꼭꼭 숨어라", "머리카락 보일라", "꼭꼭 숨어라", "머리카락 보일라" };

    // ── 숨을 데 재기. 앉은 몸이 둘레에서 얼마나 안 보이나 ──
    static readonly RaycastHit[] rh = new RaycastHit[16];
    static bool Open(Vector3 a, Vector3 b) { var d = b - a; int n = Physics.RaycastNonAlloc(a, d.normalized, rh, d.magnitude, 1 << 2, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!(rh[i].collider is CharacterController)) return false; return true; }
    static float Body_(Vector3 eye, Vector3 at, bool low)      // 0 안 보임 ~ 1 다 보임
    {
        float h = low ? .80f : 1.28f, v = 0; var side = Vector3.Cross(Vector3.up, at - eye); side.y = 0; side = side.normalized * .17f; if (Open(eye, at + Vector3.up * (h - .05f))) v += .4f; if (Open(eye, at + Vector3.up * h * .55f)) v += .3f; if (Open(eye, at + Vector3.up * h * .62f + side)) v += .15f; if (Open(eye, at + Vector3.up * h * .62f - side)) v += .15f; return v;
    }
    Vector3 Up3(Vector2 p, float y = 0) => new Vector3(p.x, M.Lift(p) + y, p.y);
    float Exposed(Kid eye, Kid k) => Body_(eye.t.transform.position + Vector3.up * (eye.t.low ? .72f : EyeH), k.t.transform.position, k.t.low);
    void Nooks()
    {
        Physics.SyncTransforms(); Flood(tree); nooks.Clear(); var views = new List<Vector2>(); for (int i = 2; i < G; i += 4) for (int j = 2; j < G; j += 4) if (map[i, j] == 0 && home_[i, j] < 200) views.Add(At(i, j)); var all = new List<(Vector2 p, float c)>();
        for (int i = 1; i < G; i += 2) for (int j = 1; j < G; j += 2)
        {
            if (map[i, j] != 0 || home_[i, j] > 200) continue; var p = At(i, j); if ((p - tree).magnitude < 3.6f || home_[i, j] < 6) continue; var at = Up3(p); bool plain = false; for (int a = 0; a < 6 && !plain; a++) plain = Body_(Up3(tree + new Vector2(Mathf.Cos(a * 1.047f), Mathf.Sin(a * 1.047f)) * .7f, EyeH), at, true) > .1f; if (plain) continue; float sum = 0, seen = 0; foreach (var v in views) { float d = (v - p).magnitude; if (d > 8 || d < .8f) continue; float w = 1 / (1 + d * .25f); sum += w; seen += w * Body_(Up3(v, EyeH), at, true); } if (sum > 0) all.Add((p, 1 - seen / sum));
        }
        foreach (var q in all.OrderByDescending(q => q.c)) { if (map[Of(q.p).Item1, Of(q.p).Item2] == 0 && nooks.Count >= 46 || q.c < .55f) break; if (nooks.All(o => (o.p - q.p).magnitude > 1.5f)) nooks.Add(q); } log += $"\n숨을 데 {nooks.Count}군데, 제일 좋은 {(nooks.Count > 0 ? nooks[0].cozy : 0):0.00} 끝 {(nooks.Count > 0 ? nooks[nooks.Count - 1].cozy : 0):0.00} ";
    }
    void Flood(Vector2 to)      // 어디서든 나무까지 몇 미터
    {
        for (int i = 0; i < G; i++) for (int j = 0; j < G; j++) home_[i, j] = 1e9f; var s = Of(to); home_[s.Item1, s.Item2] = 0; q_.Clear(); q_.Enqueue(s);
        while (q_.Count > 0) { var (x, y) = q_.Dequeue(); for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) { int u = x + a, w = y + b; if (u < 0 || w < 0 || u >= G || w >= G || a == 0 && b == 0) continue; if (map[u, w] != 0 && home_[x, y] > .5f || !Foot(u, w, x, y, false) || home_[x, y] > .5f && Nick(x, y, u, w, false)) continue; float c = home_[x, y] + Cell * (a != 0 && b != 0 ? 1.414f : 1); if (c < home_[u, w] - .001f) { home_[u, w] = c; q_.Enqueue((u, w)); } } }
    }
    float Way_(Vector2 p) { var (i, j) = Of(p); float d = home_[i, j]; return d < 200 ? d : (p - tree).magnitude * 1.3f; }
    void Turn_(Kid k, Vector2 d, float by = 420) { if (d.sqrMagnitude < .001f) return; var t = k.t.transform; t.rotation = Quaternion.RotateTowards(t.rotation, Quaternion.LookRotation(new Vector3(d.x, 0, d.y)), by * Time.deltaTime); }

    // ── 한 번 하기. 세기 → 숨고 찾기 → 다음 술래 ──
    void SumAgain() { tries++; score = 0; round = 0; next = null; be = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-be") is var i && i > 0 ? int.Parse(System.Environment.GetCommandLineArgs()[i + 1]) : -1; log += $"\n#{tries} 세기 {lv:0.00} "; EolMap.faint = .45f; if (nooks.Count == 0) Nooks(); foreach (var k in All) { S_(k).h = H.Hid; k.t.low = false; Show(k, true); } Rps(); }
    void SumCount()
    {
        round++; if (be >= 0) it = be == 1 ? me : it == me ? kids[Random.Range(0, 5)] : it; st = St.Count; heat = 0; t = 0; outN = 0; cap = RoundT; goal = -1; sus = null; back_ = 0; susT = shout = scan = peek = peekK = missT = hearT = 0; peekHit = false; counted = -1; act = -1; stun = 0; breath = 1; me.t.tired = false; checked_.Clear(); left = it == me ? CountMine : CountT; fc.dist = 4.6f; fc.pitch = 22; tipOf = 0;
        int n = 0; foreach (var k in All) { var s = S_(k); s.h = H.Hid; s.seen = 0; s.go = false; s.nerve = Random.Range(8f, 34f); s.giggle = Random.Range(5f, 12f); s.order = 0; s.stay = 0; k.t.low = false; k.t.hold = k == it; k.turnT = 0; k.t.Around(k == it ? 14 : 11); Mood(k, k == it ? 1 : 0); if (round > 1) { float a = (200 + n++ * 28) * Mathf.Deg2Rad; var p = tree + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 1.7f; if (k != it) k.t.Put(Up3(p, .02f), k.t.transform.eulerAngles.y); } }
        it.t.Put(Up3(tree + new Vector2(0, -.58f), .02f), 0); it.t.hold = true; me.t.Around(100); if (it == me) { fc.yaw = 0; } fc.Jump(); Scatter(); Big(it == me ? "내가 술래!" : Name[it.id] + " 술래! 숨어!", it == me ? Red : Gold); log += $"\n {round}번째 술래 {Name[it.id]}: ";
    }
    // 애들마다 숨을 데 하나씩. 잘 숨는 애도 있고 뻔한 데 숨는 애도 있음
    void Scatter() { var used = new List<Vector2>(); foreach (var k in All.Where(k => k != it).OrderBy(_ => Random.value)) { var c = nooks.Where(q => used.All(u => (u - q.p).magnitude > 2.4f) && Way_(q.p) < (it == me ? 27 : 30) * k.pace).ToArray(); if (c.Length == 0) c = nooks.ToArray(); var o = c.OrderByDescending(q => q.cozy * (k == me ? skill : .5f) + Random.value * .9f - Way_(q.p) * .022f).First(); S_(k).spot = o.p; used.Add(o.p); } }

    void SumTick(float dt)
    {
        shout -= dt; missT -= dt; hearT -= dt; if (st == St.Count) Counting(dt);
        else if (st == St.Play)
        {
            if (Boot.Test && (int)(t / 4) != (int)((t + dt) / 4)) log += $"<{t:0} {it.P.x:0.0},{it.P.y:0.0} 목표 {(goal < 0 ? "없음" : nooks[goal].p.ToString("0.0"))} 뒤짐 {checked_.Count}{(sus == null ? "" : " 의심")}> ";
            t += dt; heat += dt; Breathe(dt); Looking(dt); TreeTouch(); if (it == me) MySeek(dt); Heart(dt);
            if (S_(me).h is H.Safe or H.Out && it != me) cap = Mathf.Min(cap, S_(me).stay + After); foreach (var k in All) if (InPlay(k)) S_(k).stay = t;
            if (!Hiders.Any(InPlay)) RoundEnd(false); else if (t >= cap && !Hiders.Any(k => S_(k).h == H.Race)) RoundEnd(true);
        }
        else if (st == St.Won) { left -= dt; if (left <= 0) { if (round >= Rounds) SumHome(); else { it = next; SumCount(); } } }
        else if (st == St.Over) { hold += Real.Dt; if (hold > .7f && (auto ? hold > 1.6f : Pad.Click || Pad.Use || Pad.Kb != null && Pad.Kb.rKey.wasPressedThisFrame)) SumAgain(); }
        // 쪼그려 앉기. 한 번 누르면 앉고 또 누르거나 뛰면 일어남
        if (!auto && me != it && st is St.Count or St.Play && Pad.Kb is { } kb) { if (kb.leftCtrlKey.wasPressedThisFrame || kb.cKey.wasPressedThisFrame || Pad.Gm != null && Pad.Gm.buttonEast.wasPressedThisFrame) me.t.low = !me.t.low; if (kb.leftShiftKey.isPressed && Pad.Move.sqrMagnitude > .1f || S_(me).h != H.Hid) me.t.low = false; } if (it == me && !auto) me.t.low = false;
        // 내가 술래면 내 눈에 안 보이는 애는 화면에도 안 나옴. 카메라가 담 너머를 보는 걸로 찾으면 반칙이라
        foreach (var k in kids) { var s = S_(k); bool see = it != me || st != St.Play && st != St.Count || s.h != H.Hid; if (!see) { s.vis = st == St.Count && peekK < .5f ? 0 : Exposed(me, k); if (s.vis > .12f) s.show = .5f; else s.show -= dt; see = s.show > 0; } Show(k, see); }
        fc.aim = new Vector3(0, Mathf.MoveTowards(fc.aim.y, me.t.low ? .55f : it == me ? 1.0f : .8f, dt * 1.6f), 0); foreach (var k in All) { k.t.mud = 1; M.Live(k.t.transform.position, k.t.vel, dt); } M.Move(dt); Apart(); Marks(); fc.near = M.Under(me.t.transform.position) >= 0 ? 1 : 0; fc.snug = it == me ? 2.6f : 3.1f; M.Veil(cam.transform.position, me.t.transform.position, dt);
    }
    void Show(Kid k, bool on) { var s = S_(k); if (s.been == !on) return; s.been = !on; foreach (var r in s.r) if (r) r.enabled = on; }

    void Counting(float dt)
    {
        float all = it == me ? CountMine : CountT, u = all - left; left -= dt; int n = u < all * .42f ? (int)(u / (all * .105f)) : 4 + Mathf.Clamp((int)((u - all * .42f) / (all * .058f)), 0, 9); if (n != counted) { counted = n; line_ = n < 4 ? Song[n] : Num[n - 4]; Say(it, line_, n < 4 ? 1.1f : .55f); }
        // 내가 술래면 실눈 뜨기. 나를 보고 있는 애가 있으면 걸려서 처음부터 다시 셈
        if (it == me) { bool want = auto ? false : Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.buttonWest.isPressed; peekK = Mathf.MoveTowards(peekK, want ? 1 : 0, dt * 5); if (peekK > .5f) { var w = kids.Where(k => (k.P - me.P).magnitude < 13 && !k.t.low && Exposed(k, me) > .3f).OrderBy(k => (k.P - me.P).magnitude).FirstOrDefault(); peek += w != null ? dt : -dt * .3f; peek = Mathf.Max(0, peek); if (peek > 1.1f && w != null) { peek = 0; left = CountMine; counted = -1; Turn_(w, me.P - w.P, 9999); Say(w, Pick("야! 눈 떴지!", "실눈 뜨지 마!", "다시 세! 봤잖아!"), 1.8f); Sfx.Play(ear, "ttak", .5f, 1.2f); ear.pitch = 1; Big("들켰다. 다시 세기", Red); Scatter(); foreach (var k in kids) k.t.low = false; log += "[실눈 걸림] "; return; } } }
        if (left > 0) return; peekK = 0; st = St.Play; t = 0; it.t.hold = false; Mood(it, 5); Say(it, Pick("찾는다!", "다 숨었지? 간다!"), 1.1f); scan = it == me ? 0 : 1.5f;
        // 나무 옆에 붙어 있다 바로 짚는 건 반칙
        foreach (var k in Hiders) if ((k.P - tree).magnitude < 3) { log += $"[옆 {k.P} 갈 데 {S_(k).spot} 길 {Path(k.P, S_(k).spot, false)} 묶임 {k.t.hold}{k.t.ice}] "; Say(it, k == me ? "옆에 붙기 없기!" : Name[k.id] + "! 옆에 붙기 없기!", 1.5f); Gone(k); }
    }

    // ── 보이나 ──
    void Looking(float dt)
    {
        if (scan > 0) scan -= dt; if (it == me) { foreach (var k in kids) { var s = S_(k); if (s.h != H.Hid) continue; float g = (k.P - me.P).magnitude; s.giggle -= dt; if (g > 6.5f) s.giggle = Mathf.Max(s.giggle, 1.5f); else if (s.giggle <= 0) { s.giggle = Random.Range(6f, 12f); Say(k, Pick("킥킥", "쉿!", "큭"), .9f); } } return; }
        var eye = it.t.transform; var f = new Vector2(eye.forward.x, eye.forward.z);
        foreach (var k in Hiders)
        {
            var s = S_(k); if (s.h != H.Hid) continue; var d = k.P - it.P; float g = d.magnitude, v = 0; float side = Vector2.Angle(f, d); float sp = k.t.vel.magnitude, far_ = sp > 2.9f ? 14 : Sight; if (g < far_ && (side < Wide_ || g < 1.1f)) v = Exposed(it, k); s.vis = v;
            if (v > .12f) { float r = v * Mathf.Lerp(3.4f, .42f, Mathf.Clamp01(g / far_)) * (sp > 2 ? 1.7f : k.t.low ? .75f : 1.1f) * Mathf.Lerp(1.2f, .8f, side / Wide_) * Mathf.Lerp(.75f, 1.25f, lv); s.seen += r * dt; if (s.seen > .30f && sus != k && shout <= 0 && (sus == null || S_(sus).seen < s.seen)) { sus = k; susT = 2.6f; susAt = k.P; Say(it, Pick("어?", "누구야?", "거기 누구?"), 1); lookT = .4f; if (k == me) Sfx.Play(ear, Dugeun, .5f); } if (sus == k) { susAt = k.P; susT = Mathf.Max(susT, 1.6f); } if (s.seen >= 1) Found(k); }
            else
            {
                s.seen = Mathf.Max(0, s.seen - dt * .30f);
                // 뛰면 소리가 남. 앉아서 걸으면 안 들림
                if (sp > 2.9f && g < (sp > 4 ? 6.5f : 4.5f) && hearT <= 0 && sus == null && shout <= 0) { hearT = 5; sus = k; susAt = k.P + Random.insideUnitCircle * .8f; susT = 3; lookT = .3f; Say(it, Pick("발소리 났는데", "거기 있지?"), 1); }
                if (s.giggle < 0 && k != me) { s.giggle = Random.Range(9f, 18f); if (g < 4 && Random.value < .5f) { Say(k, Pick("킥킥", "큭"), .8f); if (hearT <= 0 && sus == null) { hearT = 4; sus = k; susAt = k.P; susT = 3; lookT = .3f; } } } else s.giggle -= dt;
            }
        }
    }
    void Found(Kid k)
    {
        var s = S_(k); s.h = H.Race; s.seen = 1; k.t.low = false; k.t.hold = false; k.tapT = -1; k.safe = 0; Say(it, Name[k.id] == "나" ? "찾았다!" : Name[k.id] + " 찾았다!", 1.3f); it.tapT = 0; it.t.tapAt = k.Head; shout = it == me ? .30f : .62f; sus = null; Mood(k, 3); Sfx.Play(ear, Kkaek, k == me || it == me ? .55f : .3f); ear.pitch = 1; log += $"[{Name[k.id]} 들킴 {t:0}초 나무까지 {Way_(k.P):0.0}m 술래 {Way_(it.P):0.0}m] ";
        if (k == me) { Big("들켰다! 나무로 뛰어!", Red); StartCoroutine(Hit(.08f)); } else if (it == me) { Big("나무 먼저 짚기!", Gold); breath = Mathf.Min(1, breath + .3f); StartCoroutine(Hit(.05f)); } else if (Random.value < .5f) Say(k, Pick("아 들켰다!", "튀어!"), 1);
    }
    // ── 나무 짚기 ──
    bool AtTree(Kid k) => (k.P - tree).magnitude < Touch_ && k.t.transform.position.y < 1;
    void TreeTouch()
    {
        foreach (var k in Hiders) if (InPlay(k) && AtTree(k)) { Yado(k); return; }
        if (AtTree(it) && shout <= 0 && Hiders.Any(k => S_(k).h == H.Race)) { Slap(it); foreach (var k in Hiders.Where(k => S_(k).h == H.Race).ToArray()) { Say(it, Name[k.id] == "나" ? "야도! 너 죽었다!" : Name[k.id] + " 야도!", 1.3f); Gone(k); } scan = .9f; goal = -1; }
    }
    void Slap(Kid k) { k.tapT = 0; k.t.tapAt = Up3(tree, .95f); Sfx.Play(ear, Tak, k == me ? .9f : .5f); ear.pitch = 1; }
    void Gone(Kid k) { var s = S_(k); s.h = H.Out; s.order = ++outN; Mood(k, 4); log += $"[{Name[k.id]} 잡힘 {t:0}초] "; if (k == me) { Big("잡혔다", Red); Sfx.Play(ear, "ttak", .6f, .7f); ear.pitch = 1; caught++; } else if (it == me) { score++; Pop(k.Head, "+1", Gold, 1.3f); tagged++; Say(k, Pick("아 진짜!", "에이!", "아까비!"), 1.2f); } }
    void Yado(Kid k)
    {
        bool raced = S_(k).h == H.Race; S_(k).h = H.Safe; k.t.low = false; Slap(k); Say(k, "야도!", 1.3f); Mood(k, 2); var free = Hiders.Where(q => S_(q).h == H.Out).ToArray(); foreach (var q in free) { S_(q).h = H.Safe; Mood(q, 2); if (q != me) Say(q, Pick("살았다!", "앗싸!", "나이스!"), 1.4f); } log += $"[{Name[k.id]} 야도 {t:0}초 {(raced ? "뛰어서" : "몰래")} 풀림 {free.Length}] ";
        if (k == me) { int by = 2 + free.Length; score += by; saves++; Pop(me.Head + Vector3.up * .3f, "+" + by, Gold, 1.6f); Big(free.Length > 0 ? $"야도! {free.Length}명 살림" : "야도!", Gold); Sfx.Play(ear, "ting", .5f); StartCoroutine(Hit(.08f)); if (!raced) Say(it, Pick("언제 왔어?!", "아 뭐야!"), 1.4f); } else if (free.Contains(me)) Big(Name[k.id] + " 덕분에 살았다!", Gold); else if (it == me) { Big(Name[k.id] + " 야도!", Red); } if (it != me) { Mood(it, 4); }
    }
    void RoundEnd(bool time)
    {
        st = St.Won; left = 3.2f; sus = null; me.t.low = false; if (time) { Say(it, "못 찾겠다 꾀꼬리!", 2.8f); foreach (var k in Hiders.Where(InPlay)) { S_(k).h = H.Safe; k.t.low = false; Mood(k, 2); if (k == me) { score++; Pop(me.Head, "+1", Gold, 1.3f); Big("끝까지 안 들킴! +1", Gold); hidAll++; } else if (it == me) Say(k, Pick("나 여기 있었지롱!", "못 찾았대요!"), 2.4f); } }
        int n = Hiders.Count(k => S_(k).h == H.Out); if (it == me) { if (n == 5) { score += 3; Big("다 잡았다! +3", Gold); } else if (n == 0) Big("다 도망갔다", Red); else Big($"{n}명 잡음", Gold); Lv(outN >= 3 ? .05f : outN <= 1 ? -.06f : 0); } else Lv(S_(me).h == H.Out ? -.06f : .05f);
        next = Hiders.Where(k => S_(k).h == H.Out).OrderBy(k => S_(k).order).FirstOrDefault() ?? (again >= 1 ? kids.Append(me).Where(k => k != it).OrderBy(_ => Random.value).First() : it); again = next == it ? again + 1 : 0; log += $"[끝 {t:0}초 잡힌 애 {n} 나 {(it == me ? "술래" : S_(me).h.ToString())} {score}점] ";
    }
    int again, hidAll; float back_;
    void SumHome() { st = St.Over; hold = 0; foreach (var k in All) k.t.hold = true; newBest = score > best; if (newBest) { best = score; if (!Boot.Test) PlayerPrefs.SetInt("숨바꼭질최고", (int)best); } call = Name[Random.Range(1, 6)] + Pick("야, 밥 먹어!", "야! 들어와 밥 먹게!"); Big(call, Gold); Sfx.Play(ear, "ting", .5f); ear.pitch = 1; log += $"\n 모두 {score}점, 야도 {saves} 끝까지 {hidAll} 잡힘 {caught} 잡음 {tagged} 세기 {lv:0.00}"; saves = hidAll = caught = tagged = 0; }

    // ── 내가 술래. 보이는 애를 화면 가운데 두고 누르면 이름을 부름 ──
    void MySeek(float dt)
    {
        if (missT > 0 || !Press()) return; Kid top = null; float bestS = .30f; foreach (var k in kids) { var s = S_(k); if (s.h != H.Hid || Exposed(me, k) < .15f || (k.P - me.P).magnitude > 15) continue; var v = cam.WorldToViewportPoint(k.t.transform.position + Vector3.up * .6f); if (v.z < 0) continue; float a = new Vector2((v.x - .5f) * 1.5f, v.y - .5f).magnitude; if (a < bestS) { bestS = a; top = k; } }
        if (top != null) Found(top); else { missT = .8f; Say(me, Pick("거기 있지?", "나와라!", "없나?"), .8f); }
    }
    void Heart(float dt) { if (it == me || S_(me).h != H.Hid) return; float g = (it.P - me.P).magnitude, k = Mathf.Max(Mathf.Clamp01((7 - g) / 5.5f), S_(me).seen); if (k <= .02f) { beat = .1f; return; } beat -= dt; if (beat <= 0) { beat = Mathf.Lerp(1.05f, .42f, k); Sfx.Play(ear, Dugeun, Mathf.Lerp(.12f, .75f, k)); ear.pitch = 1; } }
    static float Nz(System.Random r) => (float)r.NextDouble() * 2 - 1;
    static AudioClip Dugeun => Sfx.New("sum_dugeun", .36f, (t, r) => { float x = 0; foreach (var (at, g) in new[] { (0f, .85f), (.15f, .6f) }) if (t >= at) { float u = t - at; x += g * Mathf.Sin(6.2832f * (62 * u - 60 * u * u)) * Mathf.Exp(-u * 24) * Mathf.Clamp01(u / .006f); } return x * .8f; });
    static AudioClip Tak => Sfx.New("sum_tak", .16f, (t, r) => Nz(r) * Mathf.Exp(-t * 95) * .6f + Mathf.Sin(6.2832f * 240 * t) * Mathf.Exp(-t * 42) * .45f + Mathf.Sin(6.2832f * 610 * t) * Mathf.Exp(-t * 80) * .2f);
    static AudioClip Kkaek => Sfx.New("sum_kkaek", .22f, (t, r) => (Mathf.Sin(6.2832f * (560 * t + 1500 * t * t)) * .35f + Mathf.Sin(6.2832f * (1120 * t + 3000 * t * t)) * .15f) * Mathf.Exp(-t * 14) * Mathf.Clamp01(t / .004f));

    // ── 애들 머리 ──
    (Vector2, bool, bool, bool) SumMind(Kid k) => st is St.Count or St.Play ? k == it ? st == St.Play ? SeekIt(k) : (Vector2.zero, false, false, false) : HideIt(k) : (Vector2.zero, false, false, false);
    (Vector2, bool, bool, bool) To_(Kid k, Vector2 to, float speed) { var p = Path(k.P, to, false) - k.P; return p.sqrMagnitude < .0004f ? (Vector2.zero, false, false, false) : Run_(p, speed); }
    (Vector2, bool, bool, bool) SeekIt(Kid k)
    {
        float dt = Time.deltaTime; var none = (Vector2.zero, false, false, false); if (shout > 0) return none; if (Hiders.Any(q => S_(q).h == H.Race)) return To_(k, tree + (k.P - tree).normalized * .6f, RaceIt);
        if (sus != null) { susT -= dt; if (S_(sus).h != H.Hid || susT <= 0) { if (susT <= 0 && S_(sus).h == H.Hid && Random.value < .6f) Say(k, Pick("아닌가?", "없네"), .9f); sus = null; goal = -1; lookT = 0; return none; } Turn_(k, susAt - k.P); lookT -= dt; if (lookT > 0) return none; return (susAt - k.P).magnitude < .7f ? none : To_(k, susAt, Seek * 1.1f); }
        if (scan > 0) { Turn_(k, new Vector2(Mathf.Sin(scan * 4.4f), Mathf.Cos(scan * 4.4f)), 520); return none; }
        if (back_ > 0) { back_ -= dt; Turn_(k, tree - k.P, 560); return none; }      // 가다가 한 번씩 나무 쪽을 돌아봄
        // 둘러보기. 가까운 데부터 뒤지다가 점점 멀리 감
        goalT += dt; stuckT += dt; if (stuckT > 1.4f) { if ((k.P - stuckAt).magnitude < .35f && goal >= 0) { if (Boot.Test) log += $"[걸림 {k.P} -> {nooks[goal].p} 길 {Path(k.P, nooks[goal].p, false)}] "; checked_[goal] = t; goal = -1; } stuckAt = k.P; stuckT = 0; }
        for (int i = 0; i < nooks.Count; i++) { var d = nooks[i].p - k.P; if (d.magnitude < 3.2f && !checked_.ContainsKey(i) && (Time.frameCount + i) % 6 == 0 && Body_(k.t.transform.position + Vector3.up * EyeH, Up3(nooks[i].p), true) > .4f && Vector2.Angle(d, new Vector2(k.t.transform.forward.x, k.t.transform.forward.z)) < 70) { checked_[i] = t; if (i == goal) lookT = .35f; } }
        if (goal >= 0 && checked_.ContainsKey(goal)) { lookT -= dt; if (lookT > 0) { Turn_(k, nooks[goal].p - k.P); return none; } goal = -1; }
        if (goal < 0 || goalT > 14) { if (it != me && Random.value < Mathf.Lerp(.25f, .6f, lv) && (k.P - tree).magnitude > 5) back_ = Mathf.Lerp(.9f, 1.2f, lv); float far_ = Mathf.Lerp(8, 5.5f, lv) + t * Mathf.Lerp(.30f, .20f, lv), top = 1e9f; goalT = 0; goal = -1; for (int i = 0; i < nooks.Count; i++) { if (checked_.TryGetValue(i, out float was) && t - was < 26) continue; float w = Way_(nooks[i].p), s = (nooks[i].p - k.P).magnitude * Random.Range(.6f, 1.5f) + Mathf.Max(0, w - far_) * 1.6f; if (s < top) { top = s; goal = i; } } if (goal < 0) { checked_.Clear(); return none; } if (Random.value < .16f) Say(k, Pick("어디 숨었지", "다 보인다!", "나와라!", "거기 있는 거 다 안다"), 1.1f); }
        if ((nooks[goal].p - k.P).magnitude < .5f) { checked_[goal] = t; lookT = .2f; return none; } return To_(k, nooks[goal].p, Seek);
    }
    (Vector2, bool, bool, bool) HideIt(Kid k)
    {
        float dt = Time.deltaTime; var none = (Vector2.zero, false, false, false); var s = S_(k); if (s.h == H.Race) { k.t.low = false; return To_(k, tree + (k.P - tree).normalized * .5f, RaceKid(k)); }
        if (s.h is H.Safe or H.Out) { k.t.low = false; int i = k.id; float a = (185 + i * 31) * Mathf.Deg2Rad; var p = tree + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 1.75f; if ((p - k.P).magnitude > .4f) return To_(k, p, 2.6f); Turn_(k, tree - k.P); return none; }
        if (st == St.Play && !s.go)      // 술래가 나무에서 멀어지면 몰래 나감
        {
            s.nerve -= dt; float mine = Way_(k.P) / RaceKid(k), his = Way_(it.P) / (it == me ? 4.3f : RaceIt); if (s.nerve < 0) { s.nerve = Random.Range(.6f, 1.6f); if (mine + Random.Range(.2f, 1.1f) < his && Exposed(it, k) < .05f && (k == me || !kids.Any(o => o != k && S_(o).go && InPlay(o)))) { s.go = true; s.back = k.P; }
                else if (k != me && Random.value < .22f && (it.P - k.P).magnitude > 5 && Exposed(it, k) < .05f) { float w = Way_(k.P); var c = nooks.Where(q => Way_(q.p) < w - 2.5f && (q.p - k.P).magnitude < 9 && (q.p - it.P).magnitude > 4.5f && All.All(o => o == k || (S_(o).spot - q.p).magnitude > 1.5f)).OrderBy(_ => Random.value).FirstOrDefault(); if (c.cozy > 0) { s.spot = c.p; s.nerve = Random.Range(4f, 9f); log += $"[{Name[k.id]} 옮김] "; } } }
        }
        if (s.go) { float mine = Way_(k.P) / RaceKid(k), his = Way_(it.P) / (it == me ? 4.6f : RaceIt); if (mine > his + .35f && (it.P - k.P).magnitude > 2 && mine > .8f) { s.go = false; s.spot = nooks.Where(q => (q.p - k.P).magnitude < 9).OrderBy(q => (q.p - k.P).magnitude - (q.p - it.P).magnitude * .4f).Select(q => q.p).DefaultIfEmpty(s.back).First(); s.nerve = Random.Range(3f, 8f); } else { k.t.low = false; return To_(k, tree + (k.P - tree).normalized * .5f, (it.P - k.P).magnitude < 7 && mine > 1.2f ? 2.4f : RaceKid(k)); } }
        float g = (s.spot - k.P).magnitude; s.stuck += dt; if (s.stuck > 1.5f) { if (g > .5f && (s.at - k.P).magnitude < .3f) { if (Boot.Test) log += $"[{Name[k.id]} 걸림 {k.P} -> {s.spot} 길 {Path(k.P, s.spot, false)}] "; s.spot = nooks.OrderBy(q => (q.p - k.P).magnitude + Random.value * 4).First().p; } s.stuck = 0; s.at = k.P; } if (g > .22f) { k.t.low = st == St.Play && g < 1.2f; return To_(k, s.spot, st == St.Count ? 3.2f * k.pace + .7f : 3.1f); } k.t.low = true; if (st == St.Play || left < 3) Turn_(k, (it != null ? it.P : tree) - k.P, 160); return none;
    }
    // 시험 손. 숨는 쪽은 자리에 앉았다가 술래가 멀면 짚으러 가고, 술래면 뒤지다가 보이는 애를 부름
    (Vector2, bool, bool, bool) SumBot()
    {
        var none = (Vector2.zero, false, false, false); if (it == null || st != St.Play && st != St.Count) return none; if (it != me) return HideIt(me); if (st == St.Count) return none;
        fc.yaw = Mathf.LerpAngle(fc.yaw, me.t.transform.eulerAngles.y, .10f); if (Time.frameCount % 12 == 0 && kids.Any(k => S_(k).h == H.Hid && Exposed(me, k) > .3f && (k.P - me.P).magnitude < 4 + 6 * skill && Vector2.Angle(k.P - me.P, new Vector2(me.t.transform.forward.x, me.t.transform.forward.z)) < 25)) pressed = true; return SeekIt(me);
    }

    // ── 화면 ──
    void Marks()
    {
        if (ring == null) Rings(); foreach (var r in ring) r.enabled = false; if (!mark) { var g = new GameObject("고리"); g.transform.rotation = Quaternion.Euler(90, 0, 0); mark = g.AddComponent<LineRenderer>(); mark.sharedMaterial = new Material(line); mark.alignment = LineAlignment.TransformZ; mark.widthMultiplier = .07f; mark.loop = true; mark.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mark.positionCount = 40; for (int i = 0; i < 40; i++) mark.SetPosition(i, new Vector3(tree.x + Mathf.Cos(i * .15708f) * Touch_, .03f, tree.y + Mathf.Sin(i * .15708f) * Touch_)); }
        bool hot = Hiders.Any(k => S_(k).h == H.Race); mark.enabled = st is St.Play; mark.sharedMaterial.SetColor("_BaseColor", hot ? Color.Lerp(Gold, Color.white, .5f + .5f * Mathf.Sin(Time.time * 14)) : new Color(1, 1, 1, 1)); if (breath < 1) Ring_(ring[0], me.t.transform.position, .36f, breath, me.t.tired ? Red : Color.white);
    }
    void Ring_(LineRenderer r, Vector3 c, float rad, float part, Color col) { int n = Mathf.CeilToInt(40 * part); r.enabled = n > 1; if (n < 2) return; r.positionCount = n + 1; r.sharedMaterial.SetColor("_BaseColor", col); for (int i = 0; i <= n; i++) { float a = i / 40f * 6.2832f + 1.57f; r.SetPosition(i, new Vector3(c.x + Mathf.Cos(a) * rad, c.y + .03f, c.z + Mathf.Sin(a) * rad)); } }
    void SumGui(float w, float h)
    {
        bool mine = it == me; var s = S_(me); void Black(Rect r, float a) { GUI.color = new Color(.02f, .015f, .01f, a); GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; }
        if (mine && st == St.Count) { float e = peekK * .13f; for (int i = 0; i < 6; i++) { float q = e * (1 - i * .10f), a = i == 5 ? 1 : .45f; float up = h * (.5f - e + e * .10f * (5 - i)), dn = h * (.5f + e - e * .10f * (5 - i)); Black(new Rect(0, 0, w, up), a); Black(new Rect(0, dn, w, h - dn), a); } Text(new Rect(0, h * .44f, w, h * .1f), line_, 40, Color.white); Text(new Rect(0, h * .87f, w, h * .05f), "왼쪽 단추 꾹  실눈 뜨기", 19, new Color(1, 1, 1, .8f)); if (peekK < .5f) foreach (var k in kids) if (k.say > 0) Edge(k.Head, k.word, Color.white, 20); }
        Rect At_(Vector3 p, float up) { var v = cam.WorldToScreenPoint(p); return v.z > 0 ? new Rect(v.x - 250, h - v.y - 40 - up * h / 720, 500, 40) : new Rect(-999, -999, 1, 1); }
        if (!(mine && st == St.Count && peekK < .5f)) foreach (var k in All) if (k.say > 0 && k.word != null && !(mine && k == me && st == St.Count) && !(k == me && Real.Now - bigAt < 1.3f)) { Text(At_(k.Head - Vector3.up * (k.t.low ? .5f : 0), k == it && !mine ? 10 : 0), k.word, k == me || k == it ? 26 : 23, k == it ? Red : Color.white); if (k != me) Edge(k.Head - Vector3.up * .4f, k.word, k == it ? Red : Color.white, 22); }
        if (st == St.Play && !mine && s.h == H.Hid && s.seen > .3f && s.vis > .1f) Text(At_(it.Head, 40), s.seen > .7f ? "?!" : "?", 40 + 20 * s.seen, Gold);
        if (st == St.Play && (s.h == H.Race && !mine || mine && Hiders.Any(k => S_(k).h == H.Race))) { Edge(Up3(tree, .9f), "나무", Gold, 34); Text(At_(Up3(tree, 1.9f), 0), "▼", 34 + 6 * Mathf.Sin(Time.time * 10), Gold); if (mine) foreach (var k in kids) if (S_(k).h == H.Race) Edge(k.Head, Name[k.id], Red, 24); } else if (st == St.Play && s.h == H.Hid) Edge(Up3(tree, .9f), "나무", new Color(1, 1, 1, .75f), 18);
        for (int i = pops.Count - 1; i >= 0; i--) { var p = pops[i]; float a = (Real.Now - p.born) / .9f; if (a >= 1) { pops.RemoveAt(i); continue; } var v = cam.WorldToScreenPoint(p.at + Vector3.up * (.34f + .5f * (1 - (1 - a) * (1 - a)))); if (v.z > 0) Text(new Rect(v.x - 200, Mathf.Max(h * .17f, h - v.y - 40), 400, 80), p.s, 34 * p.big * (1 + .5f * Mathf.Exp(-a * 18)), new Color(p.c.r, p.c.g, p.c.b, Mathf.Clamp01((1 - a) * 3))); }
        if (st is St.Play or St.Count or St.Won)
        {
            Text(new Rect(0, h * .03f, w, h * .09f), score.ToString(), 52, Color.white); Text(new Rect(0, h * .03f, w * .97f, h * .05f), $"{round} / {Rounds}", 20, new Color(1, 1, 1, .85f), TextAnchor.MiddleRight); if (best > 0) Text(new Rect(0, h * .075f, w * .97f, h * .05f), "최고 " + best, 17, new Color(1, 1, 1, .75f), TextAnchor.MiddleRight);
            if (st == St.Play) { int outs = Hiders.Count(k => S_(k).h == H.Out), in_ = Hiders.Count(InPlay); float to = Mathf.Max(0, cap - t); bool soon = to < 10; Text(new Rect(w * .03f, h * .03f, w * .3f, h * .07f), $"{(int)Mathf.Ceil(to) / 60}:{(int)Mathf.Ceil(to) % 60:00}", soon ? 34 : 26, soon ? Red : Color.white, TextAnchor.MiddleLeft); Text(new Rect(0, h * .115f, w, h * .05f), mine ? $"숨은 애 {in_}명" : s.h == H.Hid ? outs > 0 ? $"잡힌 애 {outs}명. 지금 짚으면 +{2 + outs}" : "나무를 짚으면 +2" : s.h == H.Out ? "누가 짚어 주면 살아남" : "", 20, mine ? Red : outs > 0 && s.h == H.Hid ? Gold : new Color(1, 1, 1, .85f)); }
            if (st == St.Count && !mine) Text(new Rect(w * .03f, h * .03f, w * .3f, h * .07f), Mathf.CeilToInt(left).ToString(), left < 4 ? 40 : 30, left < 4 ? Red : Color.white, TextAnchor.MiddleLeft); if (st == St.Won && left < 2.2f && round < Rounds && next != null) Text(new Rect(0, h * .78f, w, h * .07f), "다음 술래  " + Name[next.id], 30, Color.white);
        }
        float b = (Real.Now - bigAt) / 1.5f; if (b < 1) Text(new Rect(0, h * .19f, w, h * .14f), big, 50 * (1 + .4f * Mathf.Exp(-b * 16)), new Color(bigC.r, bigC.g, bigC.b, Mathf.Clamp01((1 - b) * 4)));
        if (st == St.Play || st == St.Count && !mine) { int now = mine ? 2 : 1; if (now != tipOf) { tipOf = now; tipAt = Real.Now; tips[now]++; } float a = tips[now] > 3 ? 0 : Mathf.Clamp01(10 - (Real.Now - tipAt)); if (a > 0) { Text(new Rect(0, h * .82f, w, h * .05f), mine ? "보이면 불러 놓고 나무 먼저 짚기" : "안 보이는 데 숨었다가 술래 몰래 나무 짚기", 23, new Color(1, 1, 1, a)); Text(new Rect(0, h * .87f, w, h * .05f), mine ? "왼쪽 단추  찾았다!      Shift  빨리 뛰기" : "Ctrl  쪼그려 앉기      Shift  빨리 뛰기(발소리 남)", 19, new Color(1, 1, 1, a)); } }
        if (st == St.Over && hold > .6f) { GUI.color = new Color(0, 0, 0, .45f); GUI.DrawTexture(new Rect(0, h * .56f, w, h * .42f), Texture2D.whiteTexture); GUI.color = Color.white; Text(new Rect(0, h * .57f, w, h * .07f), call, 26, Gold); Text(new Rect(0, h * .64f, w, h * .15f), score + "점", 72, newBest ? Gold : Color.white); Text(new Rect(0, h * .80f, w, h * .05f), newBest ? "최고 기록!" : "최고 " + best, 22, newBest ? Gold : new Color(1, 1, 1, .85f)); Text(new Rect(0, h * .88f, w, h * .05f), "아무 데나 누르면 한 판 더", 19, Color.white); }
    }
}
#endif
