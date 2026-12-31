using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 기차놀이. 거리응원 나온 사람들 어깨를 잡고 줄줄이 붙음. 나, 덕배, 현우가 저마다 맨 앞에서 끌고 다님
// 혼자 있는 사람 옆을 지나가면 꼬리에 붙음. 남의 기차 옆구리를 머리로 가르면 거기서 끊어지고 넷까지 내 것, 나머지는 흩어져서 아무나 주움
// 빨리 뛰면 맨 뒤가 못 따라와서 떨어짐. 내 꼬리를 내가 밟아도 끊어짐
public class Gicha : Ddwi
{
    public static float hard = .3f; public Acting[] more; public Gwanjung gwan;
    protected override string[] Hello => new[] { "야, 기차 하자. 맨 앞은 나다.", "저 형들한테 물어봤는데 다 한대. 빨리 와." }; protected override string[] Again => new[] { "또 하자. 이번엔 저기 북까지 간다.", "아까는 뒤에 사람이 걸어가서 그래." };
    static readonly Vector2 Gate = new Vector2(-2.9f, -6.6f); protected override int Goal => 1; protected override Vector3 Stand_(int w) => new Vector3(Gate.x + (w == 0 ? 0 : .8f), 0, Gate.y); protected override float Turn(int w) => 180; public override Vector3 Mark => W(new Vector3(Gate.x, 1.45f, Gate.y));
    public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, (new Vector2(p.x, p.z) - Gate).magnitude - .9f); } protected override Vector2 Yard => new Vector2(-.8f, -9.4f); protected override Vector3 Behind => new Vector3(4.3f + .10f * Mathf.Min(8, tr.Count > 0 ? tr[0].cars.Count : 0), 1.45f, -.46f); protected override void Keep() { }

    const float X = 11.0f, Y0 = -24.2f, Y1 = .2f; class Car { public Acting a; public FolkAnim f; public Transform t; public Kid k; public float s, y, yaw, join = 1, need = 1, cool, hop, sp; public Vector2 p, from; public int tr = -1, id, gate = -1; public Vector3 home; public Quaternion turn; public AudioSource mouth; public float high; public bool said; }
    class Train { public Kid head; public readonly List<Vector2> path = new List<Vector2>(); public readonly List<Car> cars = new List<Car>(); public float v, yaw, dash, cool, choo, slip, think, turn, jam, veer, vt, truce, ran, spare, safe; public Vector2 spot; public int cuts, lost, most; public Car prey; public Train foe; public bool run; public Vector2 aim; }
    readonly List<Car> car = new List<Car>(); readonly List<Train> tr = new List<Train>(); float clock, sayT, cutT; bool live; int[] pair = { -1, -1 }; float gateT; 
    void Tag_() => hud.Tag($"나 {tr[0].cars.Count}   덕배 {tr[1].cars.Count}   현우 {tr[2].cars.Count}", clock > 0 ? $"{Mathf.CeilToInt(clock)}초" : null);
    // 붙은 사람 말. 이름 있는 애는 제 말로, 구경 나온 형이랑 누나는 놀이 파일의 형누나 말로
    bool Mal_(Car c, string when, bool sure = false) { if (c.k != null) return Malhae(c.k, when, sure); if (!sure && talk.Telling(false)) return false; var s = Malssi.Get("형누나", when, Nori_); if (s == "") return false; talk.Tell(c.a.Head, s); Voice.Say(c.mouth, s, c.high, .26f); return true; }
    static AudioClip Ppaang => Sfx.New("기차 빠앙", .7f, (t, r) => { float e = Mathf.Clamp01(t * 26) * Mathf.Clamp01((.7f - t) * 7), y = 0; foreach (float f in new[] { 311f, 392f, 466f }) for (int h = 1; h < 6; h++) y += Mathf.Sin(6.2832f * f * h * t + .02f * Mathf.Sin(40 * t)) / h; return y * .12f * e; }); static AudioClip Tung => Sfx.New("기차 퉁", .16f, (t, r) => Mathf.Sin(6.2832f * (150 - 260 * t) * t) * Mathf.Exp(-t * 26) * .8f); static AudioClip Chik => Sfx.New("기차 칙", .16f, (t, r) => ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 30) * .5f); static AudioClip Ttuk => Sfx.New("기차 뚝", .20f, (t, r) => Mathf.Sin(6.2832f * (420 - 900 * t) * t) * Mathf.Exp(-t * 26) * .8f + ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 90) * .5f);
    static readonly Acting.Pose Mael = new Acting.Pose().Hip(0, -.03f, .01f, 4).Back(3, 0, 0, 2, 0, 0).Head(-6).Hand(.12f, .84f, .34f, -.12f, .84f, .34f).Elbow(.8f, .8f, .5f, .5f).Foot(.03f, 0, .02f, -.03f, 0, 0).Tip(0, 0, 8, -8), Aptja = new Acting.Pose().Hip(0, -.03f, .02f, 6).Back(4, 0, 0, 3, 0, 0).Head(-8).Hand(.20f, .66f, .20f, -.20f, .66f, .20f).Elbow(1.3f, 1.3f, .4f, .4f).Foot(.03f, 0, .02f, -.03f, 0, 0).Tip(0, 0, 8, -8);

    protected override IEnumerator Rounds()
    {
        foreach (var k in kid) if (k.name == "덕순이") k.name = "덕순"; score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); Fresh_(); phase = "모임"; car.Clear(); tr.Clear(); clock = story ? 42 : 75; live = false; sayT = 2; cutT = 0; pair[0] = pair[1] = -1; gateT = 9; talk.Hint();
        foreach (var k in kid) { k.set = true; if (k.id > 2) car.Add(new Car { a = k.a, f = k.f, t = k.a.transform, k = k, s = k.scale, y = k.y, id = k.id, mouth = k.mouth, high = k.high }); } foreach (var a in more) { var m = a.GetComponent<AudioSource>(); if (!m) { m = a.gameObject.AddComponent<AudioSource>(); m.playOnAwake = false; } car.Add(new Car { a = a, f = a.folk, t = a.transform, s = a.transform.localScale.x, y = L(a.transform.position).y, id = 20 + car.Count, home = a.transform.position, turn = a.transform.rotation, mouth = m, high = .72f + .06f * (car.Count % 5) }); }
        var S = new[] { (new Vector2(-1.2f, -9.2f), 0f), (new Vector2(6.4f, -3.4f), 180f), (new Vector2(6.8f, -21.6f), 150f) }; for (int i = 0; i < 3; i++) { var T = new Train { head = kid[i], yaw = S[i].Item2 * Mathf.Deg2Rad, v = 0 }; kid[i].m.Stand(S[i].Item1, T.yaw); var back = -Dir(T.yaw); for (int q = 40; q >= 0; q--) T.path.Add(S[i].Item1 + back * q * .05f); tr.Add(T); kid[i].a.Go(Aptja); leg[i] = new Legs { dir = Dir(T.yaw) }; }
        // 흩어 놓기
        for (int i = 0; i < car.Count; i++) { var c = car[i]; for (int q = 0; q < 60; q++) { c.p = new Vector2(R(-X + .8f, X - .8f), R(Y0 + 1, Y1 - .8f)); if (Inside(c.p, .45f) || tr.Any(T => (T.head.m.p - c.p).magnitude < 2.0f) || car.Take(i).Any(o => (o.p - c.p).magnitude < 1.6f)) continue; break; } c.yaw = R(0, 6.28f); c.cool = 0; c.a.Off(); c.f.look = null; } foreach (var (i, n) in new[] { (0, 3), (1, 4), (2, 7) }) { var c = car.First(q => q.id == n); Attach(tr[i], c, true); }
        Eye(true); cam.Cut(); lookY = 0; lookP = 0; for (int i = 0; i < 3; i++) Body_(.02f); Tag_(); talk.Hint("마우스", "방향 틀기", "Shift", "빨리 뛰기", "S", "천천히 가기"); Malhae(Deok, "출발전", true); yield return Run(1.6f); for (int n = 3; n > 0; n--) { hud.Big(n.ToString(), .5f, Cream); Snd("tok", .5f, 1.1f); yield return Run(.62f); } hud.Big("출발!", .8f, Gold); Sfx.Play(ear, Ppaang, .5f); live = true; phase = "기차"; bool late = false;
        while (clock > 0) { float dt = Time.deltaTime; clock -= dt; stroke = Pad.Stroke(); if (!late && clock < 16) { late = true; Sfx.Play(ear, Ppaang, .4f, 1.12f); gwan?.Up(0, .5f, 2); gwan?.Up(1, .5f, 2); } Body_(dt); Tag_(); yield return null; }
        live = false; phase = "다 멈춤"; Play_(Ppaang, .5f); talk.Hint(); yield return Run(1.5f); int mine = tr[0].cars.Count, best = Mathf.Max(tr[1].cars.Count, tr[2].cars.Count); bool win = mine > best || mine == best && tr[0].cuts >= Mathf.Max(tr[1].cuts, tr[2].cuts); score[win ? 0 : 1] = 1; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {mine}:{tr[1].cars.Count}:{tr[2].cars.Count}, 끊음 {tr[0].cuts}/{tr[1].cuts}/{tr[2].cuts} 잃음 {tr[0].lost}/{tr[1].lost}/{tr[2].lost} 제일 길 때 {tr[0].most}"; Tag_(); foreach (var c in car.Where(c => c.k == null)) c.tr = -1; int top = tr[1].cars.Count >= tr[2].cars.Count ? 1 : 2; foreach (var c in car) { c.a.reachW = c.a.reachW2 = 0; if (c.k == null) Back_(c); }
        // 1등 기차에 붙어 있던 애들도 같이 좋아함
        int w = win ? 0 : top; yield return Finale(win, win ? "1등" : tr[1].cars.Count > mine && tr[2].cars.Count > mine ? "3등" : "2등", k => k.id == w || car.Any(c => c.k == k && c.tr == w), null);
    }
    protected override void Wipe() { foreach (var k in kid) { k.set = false; k.f.hop = 0; } foreach (var c in car) { c.a.reachW = c.a.reachW2 = 0; c.f.speed = c.f.hop = 0; if (c.k == null) Back_(c); } car.Clear(); tr.Clear(); hud.low = false; base.Wipe(); }
    void Back_(Car c) { Pul(c); c.a.Off(); c.a.Face(0); c.f.speed = c.f.dash = c.f.hop = 0; c.t.SetPositionAndRotation(c.home, c.turn); }
    void Play_(AudioClip c, float v) => Sfx.Play(ear, c, v); IEnumerator Run(float s) { for (float t = 0; t < s; t += Time.deltaTime) { stroke = Pad.Stroke(); Body_(Time.deltaTime); yield return null; } }

    // ── 줄 ── 뒷사람은 앞사람이 간 길을 그대로 밟음
    static Vector2 On_(List<Vector2> P, float d, out Vector2 dir) { dir = Vector2.right; for (int i = P.Count - 1; i > 0; i--) { var e = P[i] - P[i - 1]; float l = e.magnitude; if (l < 1e-5f) continue; dir = e / l; if (d <= l) return P[i] - dir * d; d -= l; } return P[0] - dir * d; }
    static float Gap_(float a, float b) => .235f * (a + b) + .02f; float Back(Train T, int i) { float d = 0, s = T.head.scale; for (int j = 0; j <= i; j++) { d += Gap_(s, T.cars[j].s); s = T.cars[j].s; } return d; }
    void Attach(Train T, Car c, bool now = false) { c.tr = tr.IndexOf(T); c.gate = -1; c.from = c.p; c.join = now ? 1 : 0; T.cars.Add(c); var at = On_(T.path, Back(T, T.cars.Count - 1), out _); c.need = .22f + Mathf.Min(1.1f, (at - c.p).magnitude / 4.6f); c.a.Go(Mael); c.a.Face(2); c.f.look = null; T.most = Mathf.Max(T.most, T.cars.Count); }
    static void Pul(Car c) { var m = c.a.GetComponentInChildren<Momjit>(); if (m) for (int i = 0; i < 2; i++) m.Want[i] = Momjit.Auto; }
    void Let_(Car c, float cool) { Pul(c); c.tr = -1; c.cool = cool; c.join = 1; c.sp = 0; c.a.Off(); c.a.Face(3); c.a.reachW = c.a.reachW2 = 0; }
    void Cut(Train B, int j, Train A)
    {
        var part = B.cars.Skip(j).ToList(); B.cars.RemoveRange(j, part.Count); B.lost += part.Count; A.cuts++; A.cool = .7f; B.cool = .5f; if (A != tr[0] && B != tr[0]) { A.cool = B.cool = 2.4f; A.truce = B.truce = 7; } else if (B == tr[0]) A.spare = Mathf.Lerp(9, 4, hard); B.safe = 3.2f; A.safe = Mathf.Max(A.safe, 1.4f); bool my = A == tr[0], mine = B == tr[0]; int all = part.Count, take = Mathf.Min(4, all); for (int q = 0; q < all; q++) { if (q < take) Attach(A, part[q]); else { Let_(part[q], .5f + .12f * (q - take)); StartCoroutine(Scat(part[q])); } } float near = my || mine ? 1 : Near(A.head); Sfx.Play(ear, Ttuk, .8f * near); Snd("press", .5f * near, .8f); puffs.Dust(A.head.m.p, .6f, 9); if (my) { Thud(.07f); Rumble(.7f, .15f); cam.Punch(.3f); } else if (mine) { Thud(.05f); Rumble(.5f, .2f); cam.Shake(.25f); } if ((my || mine) && Time.time > cutT && Malhae(my ? B.head : A.head, my ? "끊김" : "끊음", true)) cutT = Time.time + 6;
    }
    // 끊겨서 흩어지는 사람. 비틀비틀 몇 걸음 옆으로
    IEnumerator Scat(Car c) { var a = c.p; Vector2 to = a; for (int q = 0; q < 12; q++) { to = a + Dir(R(0, 6.28f)) * R(.5f, 1.2f); if (!Inside(to, .4f) && Fence(to) <= 0) break; } for (float t = 0; t < .5f && c.tr < 0 && c.gate < 0; t += Time.deltaTime) { c.p = Vector2.Lerp(a, to, Mathf.SmoothStep(0, 1, t / .5f)); yield return null; } }
    void Drop_(Train T, int from, float cool) { var part = T.cars.Skip(from).ToList(); T.cars.RemoveRange(from, part.Count); T.lost += part.Count; foreach (var c in part) Let_(c, cool); }

    void Body_(float dt)
    {
        sayT -= dt; if (tr[0].vt <= 0) Turn_(); float fast = clock < 16 ? 1.14f : 1; for (int i = 0; i < 3; i++) Head_(tr[i], i, dt, fast); Meet(dt);
        // 붙은 사람들
        foreach (var T in tr)
        {
            float d = 0, ps = T.head.scale; Transform pt = T.head.a.transform; for (int j = 0; j < T.cars.Count; j++)
            {
                var c = T.cars[j]; d += Gap_(ps, c.s); var to = On_(T.path, d, out var dir); if (c.join < 1) { c.join = Mathf.Min(1, c.join + dt / c.need); var was = c.p; float u = Mathf.SmoothStep(0, 1, c.join); c.p = Vector2.Lerp(c.from, to, u); var mv = c.p - was; if (mv.magnitude > .002f) dir = c.join < .8f ? mv.normalized : dir; c.sp = Mathf.Min(3.4f, mv.magnitude / Mathf.Max(dt, 1e-4f)); } else { c.p = to; c.sp = T.v; } Turn_(c, Mathf.Atan2(dir.y, dir.x), dt, 14); c.hop = live ? Mathf.Abs(Mathf.Sin(Time.time * 6.4f - j * .8f)) * .035f * Mathf.InverseLerp(.5f, 2.4f, T.v) : 0; Set_(c, dt);
                float w = Mathf.Clamp01((c.join - .72f) * 4); Eokkae(c, pt, ps, w); c.a.reachW = c.a.reachW2 = Mathf.MoveTowards(c.a.reachW, w, dt * 6); pt = c.t; ps = c.s;
            }
            float max = d + 2.5f; int cut = T.path.Count - Mathf.CeilToInt(max / .045f); if (cut > 40) T.path.RemoveRange(0, cut);
        }
        // 혼자 있는 사람들. 제자리에서 덩실덩실
        foreach (var c in car) { if (c.tr >= 0) continue; c.cool -= dt; c.sp = 0; c.hop = c.gate >= 0 ? 0 : Mathf.Abs(Mathf.Sin(Time.time * 4.1f + c.id * 1.7f)) * .05f * (c.id % 3 == 0 ? 1 : .3f); if (c.gate < 0) { var n = tr[0].head.m.p - c.p; if (n.magnitude < 4) Turn_(c, Mathf.Atan2(n.y, n.x), dt, 3); if (c.a.want < 1 && c.cool < -.3f) { c.a.Go(c.id % 3 == 0 ? Acting.Cheer : c.id % 3 == 1 ? Hold_ : Acting.Stand, 2.6f); c.a.Face(c.id % 2 == 0 ? 2 : 0); } } Set_(c, dt); }
        Arch(dt); var me_ = tr[0]; My.m.v = Dir(me_.yaw) * me_.v; View(dt, 0);
    }
    static readonly Acting.Pose Hold_ = new Acting.Pose().Hip(0, -.03f, 0, 2).Back(0, 0, 0, 0, 0, 0).Head(-6).Hand(.014f, .74f, .25f, -.014f, .74f, .25f).Elbow(1.5f, 1.5f, .4f, .4f).Foot(.04f, 0, .02f, -.04f, 0, 0).Tip(0, 0, 10, -10);
    // 앞사람 어깨에 손 얹기. 앞이 훨씬 크면 등에, 훨씬 작으면 머리 뒤에 얹음. 손목이 갈 자리라 손 길이만큼 뺌
    void Eokkae(Car c, Transform pt, float ps, float w)
    {
        float s = c.s, h = .905f * ps, z = .035f * ps + .065f * s, x = .105f * ps; if (h > .97f * s) { h = .97f * s; z = .115f * ps + .050f * s; } else if (h < .70f * s) { h = 1.17f * ps; z = .15f * ps + .060f * s; x = .085f * ps; }
        var p = pt.position + Vector3.up * h - pt.forward * z; // 줄이 휘어 앞사람이 옆으로 가 있어도 손은 제 가슴 앞을 안 벗어남
        Vector3 Ap(Vector3 q, float d) { var l = c.t.InverseTransformPoint(q); l.x = d * Mathf.Clamp(l.x * d, .035f, .20f); l.z = Mathf.Clamp(l.z, .17f, .34f); l.y = Mathf.Clamp(l.y, .62f, 1.02f); return c.t.TransformPoint(l); } c.a.reach = Ap(p + pt.right * x, 1); c.a.reach2 = Ap(p - pt.right * x, -1); var m = c.a.GetComponentInChildren<Momjit>(); if (m) for (int i = 0; i < 2; i++) m.Want[i] = w > .5f ? .16f : Momjit.Auto;
    }
    void Turn_(Car c, float a, float dt, float rate) => c.yaw += Mathf.Clamp(Mathf.DeltaAngle(c.yaw * Mathf.Rad2Deg, a * Mathf.Rad2Deg) * Mathf.Deg2Rad, -rate * dt, rate * dt);
    void Set_(Car c, float dt) { c.t.SetPositionAndRotation(W(new Vector3(c.p.x, c.y, c.p.y)), stage.rotation * Quaternion.Euler(0, 90 - c.yaw * Mathf.Rad2Deg, 0)); c.f.speed = c.sp; c.f.dash = Mathf.InverseLerp(2.2f, 3.2f, c.sp); c.f.hop = c.hop; if (c.k != null) { c.k.m.p = c.p; c.k.m.yaw = c.yaw; } }

    void Head_(Train T, int i, float dt, float fast)
    {
        var k = T.head; var m = k.m; bool dash = false, slow = false; float want = T.yaw; T.cool -= dt; T.safe -= dt; if (live) { if (i == 0) { want = -lookY; dash = On(Key.LeftShift) || Pad.Ms != null && Pad.Ms.rightButton.isPressed; slow = On(Key.S); if (On(Key.A)) lookY -= dt * 2.4f; if (On(Key.D)) lookY += dt * 2.4f; } else Think(T, i, dt, ref want, ref dash, ref slow); if (T.vt > 0) { T.vt -= dt; want = T.veer; slow = true; dash = false; if (i == 0) lookY += Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, -T.veer * Mathf.Rad2Deg) * Mathf.Deg2Rad * (1 - Mathf.Exp(-7 * dt)); } }
        float top = live ? (dash ? 4.05f : slow ? 1.7f : 2.75f) * fast * (i == 0 ? 1 : .86f + .17f * hard) : 0; T.v = Mathf.MoveTowards(T.v, top, dt * (top > T.v ? 4.5f : 6)); T.turn = Mathf.Clamp(Mathf.DeltaAngle(T.yaw * Mathf.Rad2Deg, want * Mathf.Rad2Deg) * Mathf.Deg2Rad * 9, -1, 1) * (dash ? 2.3f : slow ? 3.9f : 3.2f); T.yaw += T.turn * dt; var d = Dir(T.yaw); var p0 = m.p; m.v = d * T.v; m.p += m.v * dt; m.p.x = Mathf.Clamp(m.p.x, -X, X); m.p.y = Mathf.Clamp(m.p.y, Y0, Y1); var v0 = m.v; Block(m); m.yaw = T.yaw; m.lean = Vector2.zero; if (T.path.Count == 0 || (m.p - T.path[T.path.Count - 1]).magnitude > .045f) T.path.Add(m.p);
        k.a.transform.SetPositionAndRotation(W(new Vector3(m.p.x, k.y, m.p.y)), stage.rotation * Quaternion.Euler(0, 90 - T.yaw * Mathf.Rad2Deg, 0) * Quaternion.Euler(0, 0, T.turn * T.v * 1.5f)); k.f.speed = T.v; k.f.dash = Mathf.InverseLerp(2.4f, 3.6f, T.v); k.f.hop = 0; float ch = Time.time * 3.2f * Mathf.Max(.3f, T.v / 2.7f); k.a.reachW = k.a.reachW2 = live ? 1 : 0; var kt = k.a.transform; for (int h = 0; h < 2; h++) { float a = ch * 3.1416f + h * Mathf.PI; var q = kt.position + (kt.right * (h == 0 ? .235f : -.235f) + Vector3.up * (.60f + .055f * Mathf.Sin(a)) + kt.forward * (.13f + .10f * Mathf.Cos(a))) * k.scale; if (h == 0) k.a.reach = q; else k.a.reach2 = q; }      // 바퀴처럼 팔 돌리기
        T.choo += T.v * dt; if (T.choo > 1.35f) { T.choo = 0; Sfx.Play(ear, Chik, .28f * Near(k), dash ? 1.2f : 1); if (live && sayT < 0) { sayT = 2.6f; Shout(k, "칙칙!"); if (T.cars.Count > 0) { var c = T.cars[T.cars.Count - 1]; StartCoroutine(After(.35f, () => Voice.Say(c.mouth, "폭폭!", c.high, .22f * Near(k)))); } } }
        // 너무 빨리 뛰면 맨 뒤가 떨어짐
        if (dash && T.cars.Count > 1 && T.v > 3.4f) { T.slip += dt; if (T.slip > .95f) { T.slip = .15f; var c = T.cars[T.cars.Count - 1]; T.cars.RemoveAt(T.cars.Count - 1); T.lost++; Let_(c, 1.6f); c.a.Go(Flop, 3.4f, .62f); if (i == 0) { if (!Mal_(c, "놓침", true)) Voice.Say(c.mouth, "같이 가아!", c.high, .3f); Snd("kung", .4f); } } } else T.slip = Mathf.Max(0, T.slip - dt * .5f);
        // 막힌 데 박으면 퉁 하고 트인 쪽으로 돌아감. 그 자리에 박혀 있지 않게
        if (live) { T.jam += dt; T.ran += T.v * dt; if (T.vt > 0 || T.ran > 0 && T.jam > .24f && (m.p - T.spot).magnitude > T.ran * .45f) { T.jam = T.ran = 0; T.spot = m.p; } }
        if (T.jam > .24f && T.ran > .12f) { T.jam = T.ran = 0; T.spot = m.p; float best = -9; for (int q = 0; q < 24; q++) { float a = q / 24f * 6.2832f; var e = Dir(a); if (Inside(m.p + e * .45f, .20f) || Inside(m.p + e * .9f, .22f) || Inside(m.p + e * 1.4f, .22f) || Fence(m.p + e * 1.2f) > 0) continue; float s = Vector2.Dot(e, d) + .35f * Vector2.Dot(e, (new Vector2(0, -11) - m.p).normalized); if (s > best) { best = s; T.veer = a; } } T.vt = .55f; T.v *= .35f; k.a.Kick(1, -1.1f); Sfx.Play(ear, Tung, .5f * Near(k)); if (i == 0) { cam.Shake(.12f); Rumble(.4f, .08f); } }
        if (live && v0.magnitude > 2 && m.v.magnitude < v0.magnitude * .6f) { T.v *= Mathf.Exp(-6 * dt); }
    }
    static float Seg(Vector2 p, Vector2 a, Vector2 b) { var d = b - a; return (p - a - d * Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-5f, d.sqrMagnitude))).magnitude; }
    void Meet(float dt)
    {
        if (!live) return; foreach (var A in tr)
        {
            var h = A.head.m.p; var nose = h + Dir(A.yaw) * .20f; foreach (var c in car) { if (c.tr >= 0 || c.cool > 0 || c.gate >= 0) continue; if ((c.p - h).magnitude < (A == tr[0] ? 1.15f : .82f + .16f * hard)) { Attach(A, c); if (A == tr[0]) { Snd("ting", .4f, 1 + .05f * A.cars.Count); Rumble(.25f, .05f); if (!c.said && !talk.Telling(false) && (c.k != null || Random.value < .35f) && Mal_(c, "붙음")) c.said = true; else Voice.Say(c.mouth, Random.value < .5f ? "나도!" : "기차다!", c.high, .24f); } } }
            if (A.cool > 0) continue; foreach (var B in tr)
            {
                if (A != B && B.safe > 0) continue;
                int j0 = A == B ? 4 : 0; if (A != B && (B.head.m.p - h).magnitude < .56f && A.cool <= 0 && B.cool <= 0) { foreach (var q in new[] { A, B }) { q.cool = .9f; q.v *= .2f; if (q.cars.Count > 0) Drop_(q, q.cars.Count - 1, 1.2f); q.head.a.Kick(1, -1.5f); } var away = (h - B.head.m.p).normalized; A.head.m.p += away * .15f; B.head.m.p -= away * .15f; A.yaw = Mathf.Atan2(away.y, away.x) + .6f; B.yaw = A.yaw + Mathf.PI; if (A == tr[0] || B == tr[0]) { lookY = -tr[0].yaw; Snd("kung", .7f); cam.Shake(.3f); Rumble(.7f, .15f); Shout(A == tr[0] ? B.head : A.head, "아야!"); } break; }
                for (int j = j0; j < B.cars.Count; j++) { if (B.cars[j].join < 1) continue; var a = j == 0 ? B.head.m.p : B.cars[j - 1].p; var b = B.cars[j].p; float q = Mathf.Min(Seg(nose, a, b), Seg(h, a, b)); if (q > (A == B ? .20f : A == tr[0] ? .28f : .20f + .08f * hard)) continue; if (A == B) { int n = A.cars.Count - j; Drop_(A, j, 1.3f); A.cool = .6f; if (A == tr[0]) { Sfx.Play(ear, Ttuk, .8f, .8f); Rumble(.5f, .1f); } } else Cut(B, j, A); break; }
                if (A.cool > 0) break;
            }
        }
    }
    // 둘이 손 맞잡고 만든 굴. 밑으로 지나가면 둘 다 붙음
    void Arch(float dt)
    {
        if (!live) return; if (pair[0] >= 0) { var a = car[pair[0]]; var b = car[pair[1]]; if (a.gate < 0 || b.gate < 0) { foreach (var c in new[] { a, b }) if (c.gate >= 0) { c.gate = -1; Let_(c, .2f); } pair[0] = -1; gateT = R(4, 7); return; } var mid = (a.p + b.p) / 2; foreach (var (c, o) in new[] { (a, b), (b, a) }) { var n = o.p - c.p; Turn_(c, Mathf.Atan2(n.y, n.x), dt, 6); var top = (a.a.Head.position + b.a.Head.position) / 2 + Vector3.up * .07f; var sd = c.t.right * .07f - c.t.forward * .075f * c.s; c.a.reach = top + sd; c.a.reach2 = top - sd; c.a.reachW = c.a.reachW2 = Mathf.MoveTowards(c.a.reachW, 1, dt * 4); } foreach (var T in tr) if (Seg(T.head.m.p, a.p, b.p) < .26f && (T.head.m.p - mid).magnitude < .42f) { Attach(T, a); Attach(T, b); pair[0] = -1; gateT = R(5, 9); if (T == tr[0]) { Snd("win", .3f, 1.3f); Rumble(.4f, .1f); Sfx.Play(ear, Ppaang, .35f, 1.1f); } else if (T.head.id == 1 && Near(T.head) > .4f) Shout(Deok, "굴이다!"); break; } return; }
        if ((gateT -= dt) > 0) return; for (int i = 0; i < car.Count; i++) { var a = car[i]; if (a.k != null || a.tr >= 0 || a.cool > 0) continue; for (int j = i + 1; j < car.Count; j++) { var b = car[j]; if (b.k != null || b.tr >= 0 || b.cool > 0 || (a.p - b.p).magnitude > 4.5f) continue; var mid = (a.p + b.p) / 2; var d = (b.p - a.p).normalized * .50f; if (Inside(mid + d, .4f) || Inside(mid - d, .4f)) continue; pair[0] = i; pair[1] = j; foreach (var (c, q) in new[] { (a, mid - d), (b, mid + d) }) { c.gate = 1; c.a.Go(Mael); c.a.Face(2); StartCoroutine(Go_(c, q)); } return; } } gateT = 2;
    }
    IEnumerator Go_(Car c, Vector2 to) { var a = c.p; float s = (to - a).magnitude / 2.6f + .1f; for (float t = 0; t < s && c.gate >= 0; t += Time.deltaTime) { c.p = Vector2.Lerp(a, to, t / s); c.sp = 2.6f; yield return null; } }

    // 끊을 자리. 솜씨가 좋을수록 앞쪽을 노림
    int Aim_(Train B) => Mathf.Clamp(Mathf.RoundToInt(B.cars.Count * Mathf.Lerp(.74f, .42f, hard)), 0, B.cars.Count - 1);
    // ── 덕배랑 현우 머리 ── 덕배는 끊으러 다니고 현우는 혼자 있는 사람부터 주움
    void Think(Train T, int i, float dt, ref float want, ref bool dash, ref bool slow)
    {
        var k = T.head; var p = k.m.p; T.think -= dt; T.truce -= dt; T.spare -= dt; if (T.think < 0 || T.prey != null && T.prey.tr >= 0)
        {
            T.think = R(.35f, .7f) * (1.6f - hard); T.prey = null; T.foe = null; T.run = false; float best = -9; foreach (var c in car) { if (c.tr >= 0 || c.cool > .4f || c.gate >= 0) continue; float d = (c.p - p).magnitude, turn = Mathf.Abs(Mathf.DeltaAngle(T.yaw * Mathf.Rad2Deg, Mathf.Atan2(c.p.y - p.y, c.p.x - p.x) * Mathf.Rad2Deg)) / 180, s = 5 - d - turn * 2.6f + R(-1, 1) * (1 - hard); if (s > best) { best = s; T.prey = c; } }
            if (pair[0] >= 0) { var mid = (car[pair[0]].p + car[pair[1]].p) / 2; float s = 7.5f - (mid - p).magnitude; if (s > best) { best = s; T.prey = null; T.aim = mid; T.foe = null; T.run = true; } }
            foreach (var B in tr) { if (B == T || B.cars.Count < 2 || B.safe > .8f || T.truce > 0 && T != tr[0] && B != tr[0] || T.spare > 0 && B == tr[0]) continue; int j = Aim_(B); float d = (B.cars[j].p - p).magnitude; float s = (i == 1 ? 2.2f : .2f) + B.cars.Count * .75f - d * .8f + (T == tr[0] ? 1 : (hard - .35f) * 7) + R(-1.5f, 1.5f); if (B == tr[0] && hard < .25f) s -= 1.5f; if (s > best && d < 9) { best = s; T.foe = B; T.prey = null; T.run = false; } }
        }
        Vector2 to = T.prey != null ? T.prey.p : T.run ? T.aim : Vector2.zero + new Vector2(0, -10); if (T.foe != null && T.foe.cars.Count > 0) { var B = T.foe; int j = Aim_(B); float d = (B.cars[j].p - p).magnitude, lead = d / Mathf.Max(1, T.v); to = B.cars[j].p + Dir(B.cars[j].yaw) * B.v * Mathf.Min(.9f, lead) * .5f; dash = d < 3 && d > .6f && T.cars.Count < 6 && hard > .35f; } var w = to - p; if (w.magnitude < .1f) w = Dir(T.yaw);
        w = First(p, to, .25f) >= 0 ? Route(p, to) : w.normalized; var q = Steer(k, w, 0, null); float ow = Mathf.Atan2(q.y, q.x);
        // 제 꼬리는 피함
        for (int j = 4; j < T.cars.Count; j++) { var e = T.cars[j].p - p; if (e.magnitude < 1.5f && Vector2.Dot(e.normalized, Dir(T.yaw)) > .3f) { ow = T.yaw + (e.x * Mathf.Sin(T.yaw) - e.y * Mathf.Cos(T.yaw) > 0 ? 1 : -1) * 1.5f; break; } } want = ow;
    }
    protected override float Fence(Vector2 p) => Mathf.Abs(p.x) > X - .3f || p.y > Y1 - .2f || p.y < Y0 + .3f ? 3 : 0;

    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; press = false; if (!live) return; float h = hard; hard = skill; float want = tr[0].yaw; bool dash = false, slow = false; Think(tr[0], 1, Time.deltaTime, ref want, ref dash, ref slow); hard = h; mv = LookTo(Dir(want)) * Mathf.Clamp(Time.deltaTime * 60, 1, 4);
    }
}
