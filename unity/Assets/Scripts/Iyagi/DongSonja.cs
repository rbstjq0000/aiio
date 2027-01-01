#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 잡힌 애들이 손 잡고 한 줄로 늘어서는 것. 무궁화 꽃은 술래 손부터 새끼손가락을 걸고, 경찰과 도둑은 첫째가 동그라미 안에 발을 대고
// 저마다 제 몸만 움직임. 앞 애한테서 손 닿는 데까지만 갈 수 있으니 줄이 길수록 구하러 오는 애한테 가까이 뻗을 수 있음
// 무궁화 꽃: 줄은 아무 데나 끊을 수 있고, 끊은 데부터 바깥쪽 애들만 풀림. 끊기면 다들 튀고 술래가 일곱 초 안에 하나를 잡으면 그 애가, 못 잡으면 술래가 짐
public partial class Iyagi
{
    const float SonjaGa = .60f, MuTwi = 7; int sonjaA = -1, sonjaB = -1; float muMilT; bool muBaz;
    static byte SonjaCha(Han h) { int m = 0; foreach (var q in h.g) if (q.sang == 2) m = Mathf.Max(m, q.cha); return (byte)Mathf.Min(250, m + 1); }
    static List<Gi> SonjaL(Han h) { var l = h.g.FindAll(q => q.sang == 2); l.Sort((a, b) => a.cha != b.cha ? a.cha - b.cha : a.id - b.id); return l; }
    static Baeu SonjaM(Gi g) => g == null ? null : g.id == NaB ? me : NamB(g.id);
    static Baeu MuSul(Han h) => SonjaM(h.g.Find(q => q.pyeon == 1));
    static Vector3 SonjaJung(Baeu a, Baeu b) => (a.transform.position + b.transform.position) / 2 + Vector3.up * .61f;
    static bool SonjaItda(Baeu a, Baeu b) => a && b && Ground(a.transform.position - b.transform.position).magnitude < .98f;

    // 옆 애 둘이랑 손 잡기. 둘 다 있으면 왼쪽에 있는 애를 왼손으로
    void SonjaSon(Baeu a, Baeu b, bool ap = false)
    {
        if (!SonjaItda(me, a)) a = null; if (!SonjaItda(me, b)) b = null; if (!a) { a = b; b = null; } float X(Baeu q) => me.transform.InverseTransformPoint(q.transform.position).x; int ia = -1, ib = -1;
        if (a && b) { ia = X(a) > X(b) ? 0 : 1; ib = 1 - ia; } else if (a) { float x = X(a); ia = sonjaA >= 0 && Mathf.Abs(x) < .12f ? sonjaA : x > 0 ? 0 : 1; }
        for (int i = 0; i < 2; i++) { var q = i == ia ? a : i == ib ? b : null; if (q) { Son1(me, i, SonjaJung(me, q), 1); Kkida.Jwi(me, i, .55f); } else if (i == sonjaA || i == sonjaB) Son1(me, i, Rest_(me, i), 0); } sonjaA = ia; sonjaB = ib;
    }
    void SonjaNoki() { if (!me) return; if (sonjaA >= 0) Son1(me, sonjaA, Rest_(me, sonjaA), 0); if (sonjaB >= 0) Son1(me, sonjaB, Rest_(me, sonjaB), 0); sonjaA = sonjaB = -1; }

    // 잡혀 있는 동안 매 장
    void Sonja(Han h, float dt)
    {
        var l = SonjaL(h); int k = l.FindIndex(q => q.id == NaB); if (k < 0) return; var ap = k > 0 ? SonjaM(l[k - 1]) : h.n == TteN.Mu ? MuSul(h) : null; var dwi = k + 1 < l.Count ? SonjaM(l[k + 1]) : null; var c = ap ? ap.transform.position : h.at; float r = ap ? SonjaGa : 1.1f; var d = Ground(me.transform.position - c);
        if (d.magnitude > r) { var v = Vector3.ClampMagnitude(Ground(c + d.normalized * r - me.transform.position), 3.4f * dt); if (me.cc && me.cc.enabled) me.cc.Move(v); else me.transform.position += v; if (!Jikjeop && v.magnitude > .9f * dt) me.folk.speed = Mathf.Max(me.folk.speed, Mathf.Min(2, v.magnitude / Mathf.Max(.001f, dt))); }
        if (!Jikjeop && Pad.Move.magnitude < .1f && ap && SonjaItda(me, ap)) { var n = Vector3.Cross(Vector3.up, d).normalized; var bak = h.n == TteN.Mu ? MuF_(h) : Ground(me.transform.position - h.at); if (Vector3.Dot(n, bak) < 0) n = -n; if (n.sqrMagnitude > .1f) me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(n), 190 * dt); }      // 가만히 있으면 옆으로 나란히
        SonjaSon(ap, dwi);
    }
    // 걸리면 술래한테 걸어가서 줄 끝에 붙음
    IEnumerator SonjaGagi(Han h0)
    {
        for (float t = 0; t < 4.5f && dong && han is { n: TteN.Mu, dan: 2 } h && h.Na is { sang: 2 }; t += Time.deltaTime)
        {
            var l = SonjaL(h); int k = l.FindIndex(q => q.id == NaB); var s = MuSul(h); var ap = k > 0 ? SonjaM(l[k - 1]) : s; if (!ap || !s) break; var f = MuF_(h); var o = Vector3.Cross(Vector3.up, f); var a = ap.transform.position; Vector3 dir;
            if (k == 0) dir = o * (Vector3.Dot(me.transform.position - a, o) < 0 ? -1 : 1) + f * .35f; else { dir = Ground(a - (k > 1 && SonjaM(l[k - 2]) is { } q ? q.transform.position : s.transform.position)); if (dir.magnitude < .2f) dir = o; dir = dir.normalized + f * .12f; } var p = Gil.Near(a + dir.normalized * SonjaGa * .92f); if (Ground(p - me.transform.position).magnitude < .22f || SonjaItda(me, ap) && t > 2.5f) break; if (!me.Going || Time.frameCount % 20 == 0) me.Go(p, null, true); yield return null;
        }
        if (me) me.Halt();
    }

    // ── 끊기 ── 나한테 제일 가까운 고리. 줄이 없으면 술래 등
    bool MuGori(Han h, out int i, out Vector3 at)
    {
        i = -1; at = default; var s = MuSul(h); if (!s) return false; var l = SonjaL(h); var p = me.transform.position; float r = .86f; if (l.Count == 0 || !SonjaItda(s, SonjaM(l[0]))) { if (Ground(s.transform.position - p).magnitude > .98f) return false; i = 0; at = s.transform.position + Vector3.up * .78f - s.transform.forward * .06f; if (l.Count == 0) return true; r = .7f; }
        var ap = s; for (int k = 0; k < l.Count; k++) { var b = SonjaM(l[k]); if (!b) continue; if (SonjaItda(ap, b)) { var m = SonjaJung(ap, b); float d = Ground(m - p).magnitude; if (d < r) { r = d; i = k; at = m; } } ap = b; } return i >= 0;
    }
    IEnumerator MuKkeun(int i, Vector3 at)
    {
        muBaz = true; dnGo = true; boy.walk.busy = true; me.folk.speed = 0; int s = me.transform.InverseTransformPoint(at).x < -.05f ? 1 : 0; var up = at + Vector3.up * .42f - me.transform.forward * .10f; var d = Ground(at - me.transform.position); Kkida.Jwi(me, s, .02f);
        yield return Over_(.15f, u => { if (!me) return; if (d.sqrMagnitude > .01f) me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(d), 800 * Time.deltaTime); Kkida.Jwi(me, s, .02f); Son1(me, s, Vector3.Lerp(Rest_(me, s), up, Ease_(u)), 1); }); yield return Over_(.07f, u => { if (!me) return; Kkida.Jwi(me, s, .02f); Son1(me, s, Vector3.Lerp(up, at - Vector3.up * .05f, u * u), 1); });
        if (me) { TteButak_(8, i); Sfx.Play(boy.ear, "chak", .6f, 1.15f); DnMalhae(me, Malssi.Get("나", "끊음", "Dongne"), 3); } muBaz = false; dnGo = false; boy.walk.busy = false; yield return Over_(.16f, u => { if (me) Son1(me, s, Vector3.Lerp(at - Vector3.up * .05f, Rest_(me, s), u), 1 - u); });
    }

    // ── 앞 애 밀기 ── 미는 애도 한 걸음 나가니 술래가 볼 때 밀면 둘 다 걸림
    Baeu MuApae(Han h) { Baeu q = null; float r = .98f; foreach (var (g, b) in TteDa_()) { if (b == me || g.pyeon == 1 || g.sang != 0) continue; var d = Ground(b.transform.position - me.transform.position); if (d.magnitude > r || Vector3.Angle(d, me.transform.forward) > 62) continue; r = d.magnitude; q = b; } return q; }
    IEnumerator MuMilgi(Baeu b)
    {
        muBaz = true; muMilT = 1.5f; dnGo = true; boy.walk.busy = true; me.folk.speed = 0; var d = v_(b.transform.position - me.transform.position); for (int i = 0; i < 2; i++) Kkida.Bada(me, i, Vector3.forward);
        Vector3 J(int i, float z) => Nae(me, i == 0 ? .11f : -.11f, .84f, z); bool da = false; for (float t = 0; t < .34f && me; t += Time.deltaTime) { float u = t / .34f, z = u < .35f ? Mathf.Lerp(.12f, .10f, u / .35f) : Mathf.Lerp(.10f, .40f, Ease_((u - .35f) / .25f)); for (int i = 0; i < 2; i++) { Kkida.Jwi(me, i, .04f); Kkida.Bada(me, i, Vector3.forward); Son1(me, i, J(i, z), Mathf.Min(1, u * 5)); } me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(d), 700 * Time.deltaTime); if (u > .35f) { me.folk.speed = .9f; if (me.cc && me.cc.enabled) me.cc.Move((d * .20f / .22f + Vector3.down) * Time.deltaTime); } if (u > .55f && !da) { da = true; if (b && Ground(b.transform.position - me.transform.position).magnitude < 1.05f) { int id = NamId(b); if (id >= 0) Jeonseon.Bonae(32, w => w.Write((byte)44), id); Sfx.Play(boy.ear, "tak", .35f, .8f); } } yield return null; }
        if (me) me.folk.speed = 0; muBaz = false; dnGo = false; boy.walk.busy = false; yield return Over_(.18f, u => { if (me && !muBaz) for (int i = 0; i < 2; i++) Son1(me, i, Vector3.Lerp(J(i, .40f), Rest_(me, i), u), 1 - u); });
    }
}
#endif
