using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 애들끼리 몸으로 하는 짓. 손은 늘 상대 몸에 닿고, 맞거나 밀린 애는 그쪽으로 흔들림. 이름 뒤에 ~를 붙이면 안 기다리고 바로 다음 줄로 감
// @툭 덕배 나 [번]   @등짝 덕배 나   @밀기 보라 지혜   @끌기 보라 지혜 x z [방향]   @조르기 덕순 덕배 초   @어깨동무 덕배 나, @어깨동무 덕배 끝   @손뼉 나 덕배   @귓속말 보라 나   @폴짝 덕순 [번]
// @놀아 지혜 그네 [몇째] [단] [북남동서. 보는 쪽]   @내려 지혜 [뛰어] [x z 방향]   @그네밀기 덕배 지혜, @같이타 덕배 지혜(마주 보고 올라섬), 끝낼 땐 @내려
// 그네는 단으로 타는 법을 정함: 0 앉아서, 1 서서, 2 줄 꼬기
public partial class Iyagi
{
    static float Keun(Baeu b) => b.big ? 1.36f : 1; static Vector3 Nae(Baeu b, float x, float y, float z) => b.transform.position + b.transform.rotation * (new Vector3(x, y, z) * Keun(b));      // 몸에서 본 자리. 숫자는 애들 키 기준
    static Vector3 Rest_(Baeu b, int i) => Nae(b, i == 0 ? .17f : -.17f, .58f, .06f); static Vector3 Eok(Baeu b, int i) => Nae(b, i == 0 ? .112f : -.112f, .872f, 0); static float Sd_(int i) => i == 0 ? 1 : -1;
    // 저쪽에서 볼 때 몸통 겉
    static Vector3 Sal(Baeu b, Vector3 from, float h) { var d = Quaternion.Inverse(b.transform.rotation) * Ground(from - b.transform.position); d.Normalize(); float s = 1 / Mathf.Sqrt(d.x * d.x / (.155f * .155f) + d.z * d.z / (.105f * .105f)); return Nae(b, d.x * s, h, d.z * s); }
    static int Son_(Baeu a, Vector3 to) { int i = a.transform.InverseTransformPoint(to).x > -.02f ? 0 : 1; if (a.jit && a.jit.hanson && i == 1 || a.Holds(i)) i = 1 - i; return i; }
    static Vector3 Jjog(Baeu a, Baeu b) { var d = Ground(b.transform.position - a.transform.position); return d.sqrMagnitude > .0001f ? d.normalized : a.transform.forward; }
    static void Bump_(Baeu b, Vector3 d, float k) { if (b.jit) b.jit.Bump(d, k); }

    // 하는 도중에 놀이가 시작되거나 장면이 바뀌어 한쪽이 치워지면 거기서 그만두고, 남은 애는 손을 내림
    IEnumerator Gati(IEnumerator e, Baeu a, Baeu b)
    {
        var st = new Stack<IEnumerator>(); st.Push(e);
        while (st.Count > 0)
        {
            if (!a || !b) { if (!(a is null)) butgi.RemoveWhere(s => s.EndsWith(a.who)); foreach (var q in new[] { a, b }) if (q) { q.kkeul = null; q.Halt(); for (int i = 0; i < 2; i++) StartCoroutine(Geodum(q, i, Rest_(q, i), .1f)); } yield break; }
            var t = st.Peek(); if (!t.MoveNext()) st.Pop(); else if (t.Current is IEnumerator n) st.Push(n); else yield return t.Current;
        }
    }

    // 손 닿는 데까지 다가가서 마주 봄
    IEnumerator Dagaga(Baeu a, Baeu b, float gap, bool run = false)
    {
        if (a.jit) a.jit.Clear(); a.Rise(); gap *= (Keun(a) + Keun(b)) / 2; var d = Ground(b.transform.position - a.transform.position); var n = Jjog(a, b); a.Look(b);
        if (d.magnitude > gap + .07f) { a.Go(b.transform.position - n * gap, Yaw_(n), run); for (float t = 0; t < 3.5f && a.Going; t += Time.deltaTime) yield return null; a.Halt(); a.Look(b); } else if (d.magnitude < gap - .07f) a.Millim(-n, gap - d.magnitude, .30f);
        a.Turn(Yaw_(Jjog(a, b))); for (float t = 0; t < .4f && Vector3.Angle(a.transform.forward, Jjog(a, b)) > 22; t += Time.deltaTime) yield return null;
    }
    // 손 내리기. 말은 안 기다림
    IEnumerator Geodum(Baeu a, int i, Vector3 from, float sec = .30f) { var o = a.transform.InverseTransformPoint(from); yield return Over_(sec, u => { if (a) Son1(a, i, Vector3.Lerp(a.transform.TransformPoint(o), Rest_(a, i), Ease_(u)), 1 - Ease_(Mathf.Clamp01(u * 1.15f))); }); if (!a) yield break; Son1(a, i, Rest_(a, i), 0); Mohjim(a, i, Momjit.Auto); Momjit.Crisp(a, 0); }

    // 손등으로 툭. 팔이나 어깨
    IEnumerator Tuk(Baeu a, Baeu b, int n, float k, float h = .875f, bool run = false)
    {
        yield return Dagaga(a, b, .42f, run); int i = Son_(a, b.transform.position); float s = Sd_(i); Momjit.Crisp(a, .7f); Mohjim(a, i, .10f); Vector3 Up() => Nae(a, .16f * s, k > .6f ? 1.06f : .97f, k > .6f ? .06f : .16f); Vector3 Hit() => Sal(b, a.transform.position, h); var at = Up();
        yield return Over_(k > .6f ? .24f : .19f, u => Son1(a, i, Vector3.Lerp(Rest_(a, i), Up(), Ease_(u)), Mathf.Clamp01(u * 1.8f)));
        for (int j = 0; j < n; j++)
        {
            a.Millim(Jjog(a, b), .05f, .16f); yield return Over_(.07f, u => Son1(a, i, Vector3.Lerp(Up(), Hit(), u * u), 1)); Bump_(b, Jjog(a, b), k); Bump_(a, Jjog(a, b), k * .35f); Sfx.Play(b.ear, k > .6f ? "chak" : "tok", k > .6f ? .34f : .20f, Random.Range(.95f, 1.1f)); if (k > .6f) { b.Millim(Jjog(a, b), .10f, .25f); if (b.jit) b.jit.Play("움찔"); }
            if (j == 0) StartCoroutine(After(.12f, () => { if (b && a && !b.pinned) b.Look(a); })); var back = Vector3.Lerp(Hit(), Up(), .55f); at = back; yield return Over_(.10f, u => Son1(a, i, Vector3.Lerp(Hit(), back, Ease_(u)), 1)); if (j < n - 1) yield return Over_(.07f, u => Son1(a, i, Vector3.Lerp(back, Up(), u), 1));
        }
        StartCoroutine(Geodum(a, i, at));
    }
    // 두 손으로 가슴을 밈. 밀린 애는 한 발 물러섬
    IEnumerator Milgi(Baeu a, Baeu b, float m)
    {
        yield return Dagaga(a, b, .46f); Momjit.Crisp(a, .7f); for (int i = 0; i < 2; i++) Mohjim(a, i, .06f); Vector3 Mo(int i) => Nae(a, .075f * Sd_(i), .80f, .145f); Vector3 Dat(int i) => Sal(b, a.transform.position + a.transform.right * (.22f * Sd_(i)), .800f); void Two(System.Func<int, Vector3> f, float w) { for (int i = 0; i < 2; i++) Son1(a, i, f(i), w); }
        yield return Over_(.19f, u => Two(i => Vector3.Lerp(Rest_(a, i), Mo(i), Ease_(u)), Mathf.Clamp01(u * 1.8f))); var n = Jjog(a, b); a.Millim(n, .09f, .24f); yield return Over_(.09f, u => Two(i => Vector3.Lerp(Mo(i), Dat(i), u * u), 1)); Bump_(b, n, 1.5f); Bump_(a, n, .6f); b.Millim(n, m, .38f); Sfx.Play(b.ear, "tok", .36f, .75f); if (!b.pinned) b.Look(a);
        var end = new[] { Dat(0) + n * .03f, Dat(1) + n * .03f }; yield return Over_(.13f, u => Two(i => end[i], 1)); for (int i = 0; i < 2; i++) StartCoroutine(Geodum(a, i, end[i], .34f));
    }
    // 손목을 잡고 끌고 감. 끌리는 애는 처음에 버티다가 따라감
    IEnumerator Kkeulgi(Baeu a, Baeu b, Vector3 to, float? yaw, bool run)
    {
        if (b.jit) b.jit.Clear(); b.Rise(); b.Halt(); yield return Dagaga(a, b, .44f); int ia = Son_(a, b.transform.position), ib = Son_(b, a.transform.position); Momjit.Crisp(a, .5f); Vector3 Son() => (Eok(a, ia) + Eok(b, ib)) / 2 + Vector3.down * .175f; void Jab(Vector3 p, float w) { var x = Jjog(a, b); Son1(a, ia, p - x * .012f, 1); Son1(b, ib, p + x * .035f, w); }
        yield return Over_(.22f, u => Son1(a, ia, Vector3.Lerp(Rest_(a, ia), Rest_(b, ib), Ease_(u)), Mathf.Clamp01(u * 1.8f))); Mohjim(a, ia, .86f); Sfx.Play(b.ear, "chak", .12f, 1.2f); yield return Over_(.18f, u => Jab(Vector3.Lerp(Rest_(b, ib), Son(), Ease_(u)), Mathf.Clamp01(u * 2)));
        Bump_(b, -Jjog(b, a), .7f); Bump_(a, Jjog(a, b), .4f); if (!b.pinned) b.Look(a); a.Go(to, yaw, run); a.Look((Baeu)null); Vector3 v = Vector3.zero; float side = Vector3.Dot(b.transform.position - a.transform.position, Quaternion.Euler(0, Yaw_(Ground(to - a.transform.position)), 0) * Vector3.right) > 0 ? .16f : -.16f, age = 0;
        b.kkeul = dt => { if (!a) return; age += dt; var f = a.transform.forward; var g = a.transform.position - f * .46f + a.transform.right * side; var p = Vector3.SmoothDamp(b.transform.position, g, ref v, age < .5f ? .30f : .13f, 4, dt); Natal(b, p, v, Jjog(b, a), dt); };
        for (float t = 0; t < 14 && a.Going; t += Time.deltaTime) { Jab(Son(), 1); yield return null; } var e = Son(); b.kkeul = null; StartCoroutine(Geodum(a, ia, e)); StartCoroutine(Geodum(b, ib, e, .36f)); b.Halt();
    }
    // 남이 정해 준 자리로 걸음
    static void Natal(Baeu b, Vector3 p, Vector3 v, Vector3 face, float dt) { v.y = 0; float y = Gil.Floor(p, b.transform.position.y); p.y = y > -50 ? Mathf.MoveTowards(b.transform.position.y, y, dt * 2) : b.transform.position.y; b.transform.position = p; face = Ground(face); if (face.sqrMagnitude > .01f) b.transform.rotation = Quaternion.RotateTowards(b.transform.rotation, Quaternion.LookRotation(face), 260 * dt); b.folk.speed = v.magnitude; b.folk.backward = v.magnitude > .15f && Vector3.Dot(v, b.transform.forward) < -.3f * v.magnitude; }

    // 오래 붙어 있는 짓은 여기 적어 두고 "끝"이면 풂
    readonly HashSet<string> butgi = new HashSet<string>(); bool Buteo(string k, Baeu a) => a && butgi.Contains(k + a.who); IEnumerator Tteeo(string k, string who) { butgi.Remove(k + who); yield return null; }

    // 팔을 잡고 흔들면서 조름
    IEnumerator Joreugi(Baeu a, Baeu b, float sec)
    {
        butgi.Add("조르기" + a.who); yield return Dagaga(a, b, .40f); int ib = Son_(b, a.transform.position); Vector3 P0() => Nae(b, .175f * Sd_(ib), .655f, .13f); for (int i = 0; i < 2; i++) Mohjim(a, i, .80f); void Jab(Vector3 p, float wa, float wb) { var r = Vector3.Cross(Vector3.up, Jjog(a, b)); for (int i = 0; i < 2; i++) Son1(a, i, p + r * (.030f * Sd_(i)) - Jjog(a, b) * .02f + Vector3.up * (.022f * i), wa); Son1(b, ib, p, wb); }
        yield return Over_(.24f, u => { for (int i = 0; i < 2; i++) Son1(a, i, Vector3.Lerp(Rest_(a, i), Rest_(b, ib), Ease_(u)), Mathf.Clamp01(u * 1.8f)); }); yield return Over_(.16f, u => Jab(Vector3.Lerp(Rest_(b, ib), P0(), Ease_(u)), 1, Mathf.Clamp01(u * 2))); Vector3 now = P0(); float t = 0, was = 0;
        while (t < sec && Buteo("조르기", a) && b && !a.Going && !b.Going) { t += Time.deltaTime; float w = Mathf.Sin(t * 11.5f) * Mathf.Clamp01(t * 3) * (.75f + .25f * Mathf.Sin(t * 2.3f)); now = P0() + Vector3.Cross(Vector3.up, Jjog(a, b)) * (.050f * w) + Vector3.up * (.012f * Mathf.Abs(w)); Jab(now, 1, 1); if (Mathf.Sign(w) != Mathf.Sign(was)) { var r = Vector3.Cross(Vector3.up, Jjog(a, b)) * Mathf.Sign(w); Bump_(a, r, .16f); Bump_(b, r, .22f); } was = w; yield return null; }
        butgi.Remove("조르기" + a.who); for (int i = 0; i < 2; i++) StartCoroutine(Geodum(a, i, now)); if (b) StartCoroutine(Geodum(b, ib, now));
    }
    // 나란히 서서 목에 팔을 걸침. 걸어가면 같이 감
    IEnumerator Eokkae(Baeu a, Baeu b)
    {
        if (a.jit) a.jit.Clear(); if (b.jit) b.jit.Clear(); a.Rise(); b.Rise(); butgi.Add("어깨동무" + a.who); float s = b.transform.InverseTransformPoint(a.transform.position).x >= 0 ? 1 : -1, w0 = .355f * (Keun(a) + Keun(b)) / 2; var to = b.transform.position + b.transform.right * (s * w0) - b.transform.forward * .02f; if (Ground(to - a.transform.position).magnitude > .10f) { a.Go(to, b.transform.eulerAngles.y); for (float t = 0; t < 3.5f && a.Going; t += Time.deltaTime) yield return null; a.Halt(); }
        a.Turn(b.transform.eulerAngles.y); for (float t = 0; t < .5f && Mathf.Abs(Mathf.DeltaAngle(a.transform.eulerAngles.y, b.transform.eulerAngles.y)) > 12; t += Time.deltaTime) yield return null; int i = s > 0 ? 1 : 0; Momjit.Crisp(a, .5f); Mohjim(a, i, .30f); Vector3 Mok() => Nae(b, -.055f * s, .915f, -.045f); Vector3 Mid() => Nae(a, .25f * Sd_(i), 1.02f, -.09f);
        yield return Over_(.34f, u => Son1(a, i, Bez(Rest_(a, i), Mid(), Mok(), Ease_(u)), Mathf.Clamp01(u * 1.8f))); Bump_(b, -b.transform.right * s, .35f); Bump_(a, b.transform.forward, .2f); Sfx.Play(b.ear, "tok", .22f, .8f); Vector3 v = Vector3.zero;
        b.kkeul = dt => { if (!a) return; var g = a.transform.position - a.transform.right * (s * w0) + a.transform.forward * .02f; if (!a.Going && Ground(g - b.transform.position).magnitude < .06f) { b.folk.speed = Mathf.MoveTowards(b.folk.speed, 0, dt * 6); v = Vector3.zero; return; } var p = Vector3.SmoothDamp(b.transform.position, g, ref v, .10f, 5, dt); Natal(b, p, v, a.transform.forward, dt); };
        while (Buteo("어깨동무", a) && a && b) { Son1(a, i, Mok(), 1); yield return null; } if (b) b.kkeul = null; if (a) StartCoroutine(Geodum(a, i, b ? Mok() : Mid(), .36f)); if (b) b.Halt();
    }
    static Vector3 Bez(Vector3 a, Vector3 m, Vector3 b, float u) => Vector3.Lerp(Vector3.Lerp(a, m, u), Vector3.Lerp(m, b, u), u);

    // 손바닥 마주치기
    IEnumerator Sonppyeok(Baeu a, Baeu b)
    {
        b.Turn(Yaw_(Jjog(b, a))); b.Look(a); yield return Dagaga(a, b, .52f); int i = a.Holds(0) ? 1 : 0, j = b.Holds(0) ? 1 : 0; Vector3 M() => (Nae(a, .05f, 1.02f, .26f) + Nae(b, .05f, 1.02f, .26f)) / 2; foreach (var q in new[] { a, b }) Momjit.Crisp(q, .7f); Mohjim(a, i, .02f); Mohjim(b, j, .02f); var x = Jjog(a, b);
        yield return Over_(.22f, u => { Son1(a, i, Vector3.Lerp(Rest_(a, i), Nae(a, .17f * Sd_(i), 1.04f, .10f), Ease_(u)), Mathf.Clamp01(u * 1.8f)); Son1(b, j, Vector3.Lerp(Rest_(b, j), Nae(b, .17f * Sd_(j), 1.04f, .10f), Ease_(Mathf.Clamp01(u * 1.3f - .3f))), Mathf.Clamp01(u * 1.8f - .3f)); }); yield return Over_(.08f, u => { Son1(a, i, Vector3.Lerp(Nae(a, .17f * Sd_(i), 1.04f, .10f), M() - x * .02f, u * u), 1); Son1(b, j, Vector3.Lerp(Nae(b, .17f * Sd_(j), 1.04f, .10f), M() + x * .02f, u * u), 1); });
        Sfx.Play(ear, "clap", .40f, 1.05f); Bump_(a, -x, .3f); Bump_(b, x, .3f); var m = M(); yield return Over_(.10f, u => { Son1(a, i, m - x * (.02f + .05f * u), 1); Son1(b, j, m + x * (.02f + .05f * u), 1); }); StartCoroutine(Geodum(a, i, m)); StartCoroutine(Geodum(b, j, m));
    }
    IEnumerator Gwitsok(Baeu a, Baeu b) { float s = b.transform.InverseTransformPoint(a.transform.position).x >= 0 ? 1 : -1; var to = b.transform.position + b.transform.rotation * new Vector3(.31f * s, 0, .20f); if (a.jit) a.jit.Clear(); a.Rise(); a.Go(to, Yaw_(Ground(b.transform.position - to))); for (float t = 0; t < 3.5f && a.Going; t += Time.deltaTime) yield return null; a.Halt(); a.Turn(Yaw_(Jjog(a, b))); a.Look(b); yield return new WaitForSeconds(.15f); if (a.jit) a.jit.Play("비밀", 3); if (b.jit) b.jit.Play("갸웃", 1.8f, s > 0 ? 1 : 0); }
    // 제자리에서 뜀. 자리를 주면 거기로 뛰어감
    IEnumerator Poljjak(Baeu b, int n, float high = .15f) { if (b.jit) b.jit.Clear(); for (int j = 0; j < n; j++) { float T = 2 * Mathf.Sqrt(2 * high / 9.0f); yield return Over_(T, u => { if (b) b.folk.hop = 4 * high * u * (1 - u); }); if (!b) yield break; b.folk.hop = 0; Sfx.Play(b.ear, "step", .32f, 1.15f); Bump_(b, b.transform.forward, .10f); yield return new WaitForSeconds(Random.Range(.10f, .22f)); } }

    // ── 기구에서 놀기 ── 다 노는 채로 말도 함. 화면이 캄캄하면 벌써 올라가 있음
    void Olla(Baeu b)
    {
        if (b.tt) return; var g = b.gameObject; foreach (var s in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { var bs = s.bones; var bp = s.sharedMesh.bindposes; var w = s.transform.localToWorldMatrix; var l = new List<int>(); for (int i = 0; i < bs.Length; i++) if (bs[i]) l.Add(i); int Deep(Transform t) { int n = 0; while (t && t != g.transform) { t = t.parent; n++; } return n; } l.Sort((x, y) => Deep(bs[x]).CompareTo(Deep(bs[y]))); foreach (int i in l) { var m = w * bp[i].inverse; bs[i].SetPositionAndRotation(m.GetPosition(), m.rotation); } }      // 뼈를 처음 자세로 돌려 놓고 잼
        if (!g.TryGetComponent<CharacterController>(out var c)) { c = g.AddComponent<CharacterController>(); var o = boy.GetComponent<CharacterController>(); c.height = o.height; c.radius = o.radius; c.center = o.center; c.stepOffset = o.stepOffset; c.skinWidth = o.skinWidth; c.slopeLimit = o.slopeLimit; } c.enabled = false; foreach (var q in g.GetComponentsInChildren<Collider>()) if (q != c) q.enabled = false; g.layer = 2; b.tt = g.AddComponent<Ttwigi>(); b.tt.mom = true; b.tt.Around(9); b.tt.enabled = false;
    }
    IEnumerator Nora(Baeu b, string what, int k, string jjok, int dan, float len)
    {
        if (!Gigu.Any) { Note("기구 없음"); yield break; } if (NolAe.All.Count == 0) NolAe.Jja(); var l = NolAe.All.FindAll(i => i.n == what && (jjok == "" || i.jjok == jjok)); if (l.Count == 0) { Note("놀거리 없음 " + what); yield break; } var il = l[k % l.Count]; bool dark = black; var ae = b.nol; var tmp = new NolAe(null, null, null) { }; NolAe.aes.Remove(tmp); var at = il.at(tmp); at.y = Here_; float yaw = il.yaw(tmp); if (b.jit) b.jit.Clear(); b.follow = null;
        if (!dark && Ground(at - b.transform.position).magnitude > .06f) { b.Go(at, yaw); for (float t = 0; t < 9 && b.Going; t += Time.deltaTime) yield return null; b.Halt(); b.Turn(yaw); for (float t = 0; t < .4f && Mathf.Abs(Mathf.DeltaAngle(b.transform.eulerAngles.y, yaw)) > 8; t += Time.deltaTime) yield return null; } else b.Put(at, yaw);
        b.Rise(); if (b.act) b.act.Off(); foreach (var g in b.folk.grip) g.w = 0; if (b.act) { b.act.reachW = b.act.reachW2 = 0; } yield return null; Olla(b); b.tt.Kyeogi(); if (ae == null) { ae = b.nol = new NolAe(b.tt, (p, q) => q, null); b.tt.bot = ae.Bot; } ae.sal = true; ae.Sijak(il, len > 0 ? len : 1e6f, dan, what == "그네" ? .2f + .3f * (k & 1) : .35f); if (dark) b.tt.Ppalli(what switch { "정글짐" => 3.4f + 2.6f * dan, "위에 앉기" => 6.4f, "그네" => 7 + k * .8f, "같이 타기" => 1.8f, _ => 2.2f });
    }
    IEnumerator Naeryeowa(Baeu b, bool jump, Vector3? to, float yaw)
    {
        if (!b.Tago) yield break; b.nol.naeri = jump ? 2 : 1; for (float t = 0; t < 9 && (b.tt.tam != null || !b.tt.ground) && !black; t += Time.deltaTime) yield return null; if (jump) yield return new WaitForSeconds(.14f); if (!b) yield break; b.nol.naeri = 0; b.nol.Drop(0); b.tt.Kkeugi(); b.folk.hold = false; var p = b.transform.position; float y = Gil.Floor(p, Here_); p.y = y > -50 ? y : Here_; b.transform.position = p; b.Halt(); if (to is Vector3 g) { g.y = Here_; if (black) b.Put(g, yaw); else b.Go(g, yaw); }
    }
    IEnumerator Dul(string k, string[] a)
    {
        bool pass = k.EndsWith("~"); k = k.TrimEnd('~'); string A(int n) => n < a.Length ? a[n] : ""; Baeu p = Find(A(0)), q = Find(A(1)); if (!p) { Note(k + " 없음 " + A(0)); return null; } if (A(1) == "끝") return k is "그네밀기" or "같이타" ? Naeryeowa(p, false, null, 0) : Tteeo(k, p.who); IEnumerator e = null;
        switch (k)
        {
            case "놀아": { int i = 0, d = 0; string j = ""; bool first = true; for (int n = 2; n < a.Length; n++) if (Num(a[n])) { if (first) i = (int)F(a[n]); else d = (int)F(a[n]); first = false; } else j = a[n]; StartCoroutine(Gati(Nora(p, A(1).Replace('_', ' '), i, j, d, 0), p, p)); return null; }
            case "내려": { bool j = A(1) == "뛰어"; int n = j ? 2 : 1; e = Naeryeowa(p, j, a.Length > n + 1 ? new Vector3(F(A(n)), 0, F(A(n + 1))) : null, F(A(n + 2))); break; }
            case "폴짝": e = Poljjak(p, Mathf.Max(1, (int)F(A(1)))); break;
            default:
                if (!q) { Note(k + " 없음 " + A(1)); return null; } if (k is not ("그네밀기" or "같이타") && (p.Tago || q.Tago)) return null;
                switch (k) { case "툭": e = Tuk(p, q, Mathf.Max(1, (int)F(A(2))), .34f); break; case "등짝": e = Tuk(p, q, 1, .95f, .80f, true); break; case "밀기": e = Milgi(p, q, .20f); break; case "끌기": e = Kkeulgi(p, q, new Vector3(F(A(2)), Here_, F(A(3))), a.Length > 4 && Num(A(4)) ? F(A(4)) : null, A(4) == "뜀" || A(5) == "뜀"); break; case "조르기": StartCoroutine(Gati(Joreugi(p, q, A(2) == "" ? 60 : F(A(2))), p, q)); return null; case "어깨동무": StartCoroutine(Gati(Eokkae(p, q), p, q)); return null; case "손뼉": e = Sonppyeok(p, q); break; case "귓속말": e = Gwitsok(p, q); break; case "그네밀기": case "같이타": if (q.tt?.tam is not Ttwigi.TamGeune gq) { Note(k + " 그네 안 탐 " + A(1)); return null; } StartCoroutine(Gati(Nora(p, k == "같이타" ? "같이 타기" : "그네 밀기", Gigu.geunes.IndexOf(gq.g), k == "같이타" == gq.s > 0 ? "남" : "북", 0, 0), p, q)); return null; }
                break;
        }
        if (e != null) e = Gati(e, p, q ? q : p); if (e != null && pass) { StartCoroutine(e); return null; } return e;
    }
}
