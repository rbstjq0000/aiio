#if EOL
using System.Linq;
using UnityEngine;

// 꼭대기 대장에서 몸이랑 규칙 사이. 몇 단에 있나(Dan), 손 짚을 벽이 있나(Orl), 규칙이 정한 것을 몸에 옮기기(Ip, Jip, Tteol), 머리가 고른 데로 가려면 뭘 눌러야 하나(Gal). 혼자 하는 판(KkokPan.cs)이랑 동네(Iyagi/DongKkok.cs)가 같이 씀
// 규칙에서는 0이 왼손, 몸에서는 0이 오른손이라 여기서 뒤집음
public static class KkokMom
{
    public static Gigu.Wi[] Dan_() => Gigu.wis.Where(w => w.ax > 0).OrderBy(w => w.o.y).ToArray();
    // 몸이 지금 몇 단에 있나. 벽을 타는 동안은 아래 단으로, 날아가는 동안은 떠난 단으로 침. bd는 땅 높이
    public static int Dan(Ttwigi t, Gigu.Wi[] kw, int ap, float bd = 0)
    {
        int I(Gigu.Wi w, int d = 0) { int i = System.Array.IndexOf(kw, w); return i < 0 ? KkokRule.Ttan : i - d; } float y = t.transform.position.y - bd; switch (t.tam) { case null: return t.ground || y < .15f ? y < .30f ? KkokRule.Ttang : KkokRule.Ttan : ap == KkokRule.Kkok ? 2 : ap; case Ttwigi.TamKkok: return KkokRule.Kkok; case Ttwigi.TamWi w: return I(w.w); case Ttwigi.TamByeok b: return I(b.y.wi, 1); case Ttwigi.TamOlla o: return I(o.w, o.back ? 0 : 1); default: return KkokRule.Ttan; }
    }
    // 남의 몸은 두 발 자리만 보고 어림. 벽을 반 넘게 올라야 윗단
    public static int Dan(Vector3 p, float bd = 0) { var q = new Vector2(p.x, p.z) - KkokMeori.C; float r = Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.y)), y = p.y - bd; if (r > KkokRule.Ban[0] + .5f) return y > .3f ? KkokRule.Ttan : KkokRule.Ttang; for (int i = KkokRule.Kkok; i >= 0; i--) if (y > KkokRule.Nopi[i] - .22f && r < KkokRule.Ban[i] + .25f) return i; return KkokRule.Ttang; }
    public static bool Ta(Ttwigi t, Gigu.Wi[] kw) => t.tam is Ttwigi.TamKkok || t.tam is Ttwigi.TamOlla o && !o.back && o.w == kw[KkokRule.Kkok];
    public static bool Tago(Ttwigi t) => t.tam is Ttwigi.TamByeok || t.tam is Ttwigi.TamOlla { back: false };
    // 앞에 누가 있으면 비집고 지나가느라 느려지고, 겹치면 서로 비킴
    public static void Mil(Vector3 a, Vector3 b, Vector3 right, ref Vector3 v) { var d = b - a; if (Mathf.Abs(d.y) > .2f) return; d.y = 0; float g = d.magnitude; if (g > .44f) return; if (g < .02f) { d = right; g = .02f; } else d /= g; float c = Vector3.Dot(v, d); if (c > 0) v -= d * c * .55f; if (g < .38f) v -= d * (.38f - g) * 5; }

    // 손 짚고 오를 데가 있나. 벽에 안 붙어 있으면 y에 코앞 벽. cham은 꼭대기에 누가 있나
    public static bool Orl(Ttwigi t, Gigu.Wi[] kw, bool cham, out Gigu.Byeok y)
    {
        y = null; if (t.hold) return false; switch (t.tam)
        {
            case Ttwigi.TamByeok b: return System.Array.IndexOf(kw, b.y.wi) is var i && i >= 0 && !(i == KkokRule.Kkok && cham); case Ttwigi.TamOlla o: return !o.back; case Ttwigi.TamWi w: { int l = System.Array.IndexOf(kw, w.w); if (w.Sitting || l < 0 || l >= KkokRule.Kkok || l + 1 == KkokRule.Kkok && cham) return false; y = Byeok(t.Nun, kw[l + 1], .66f); return y != null; } case null: if (!t.ground || t.transform.position.y > kw[0].o.y * .5f) return false; y = Byeok(t.Nun, kw[0], .80f); return y != null; default: return false;
        }
    }
    static Gigu.Byeok Byeok(Vector3 p, Gigu.Wi w, float meolli) { Gigu.Byeok b = null; float d = meolli + .2f; foreach (var x in Gigu.byeoks) { if (x.wi != w || x.sal != null) continue; float a = Vector3.Dot(p - x.o, x.n), e = Mathf.Max(0, Mathf.Abs(Vector3.Dot(p - x.o, x.R)) - x.half); if (a < -.08f || a > meolli || e > .30f) continue; float z = a + e; if (z < d) { d = z; b = x; } } return b; }
    public static void Jip(Ttwigi t, int son, KkokRule.Saram s, Gigu.Byeok y) { t.SonJip(1 - son, s.sD, y); }

    // 규칙이 정한 것을 몸에. bal은 잡은 애 발목 자리(안 잡았으면 안 씀)
    public static void Ip(Ttwigi t, KkokRule.Saram s, bool sene, Vector3 bal)
    {
        t.son = true; t.dallim = true; t.hold = sene || s.Japhim || s.nu >= 0 || s.mot > 0; t.sonMi = s.mikk; t.giu = s.gi * (s.dan == KkokRule.Kkok ? 1 : .9f); t.japS = s.nu >= 0 ? 1 - s.nuS : -1; t.japAt = bal + Vector3.up * .035f; bool geo = s.mot > .12f && s.mot < KkokRule.TteolT - .1f; t.down = geo && t.tam == null && t.ground; t.hwi = Mathf.MoveTowards(t.hwi, geo && t.tam != null ? 1 : 0, Time.deltaTime * 6);
        if (t.japS >= 0 && t.tam == null) { var d = bal - t.transform.position; d.y = 0; if (d.sqrMagnitude > .01f) t.transform.rotation = Quaternion.RotateTowards(t.transform.rotation, Quaternion.LookRotation(d), Time.deltaTime * 560); t.push = d.magnitude > .34f ? d.normalized * 1.2f : Vector3.zero; } else if (t.tam == null || t.push.sqrMagnitude > 0) t.push = Vector3.zero;
    }
    public static void Kkeun(Ttwigi t) { t.SonKkeun(); t.dallim = false; t.wiV = t.mud = 1; t.push = Vector3.zero; t.hwi = 0; t.hold = false; }
    // 끌려 떨어질 자리. 벽을 타던 중이면 그 밑 단, 서 있었으면 두 단 밑. 꼭대기에서는 기운 쪽으로
    public static void Tteol(Ttwigi t, KkokRule.Saram s, float bd = 0)
    {
        int b = Tago(t) ? s.dan : Mathf.Max(KkokRule.Ttang, s.dan - 2); if (b > KkokRule.Kkok) b = KkokRule.Ttang; var q = new Vector2(t.transform.position.x, t.transform.position.z) - KkokMeori.C; if (s.dan == KkokRule.Kkok || q.magnitude < .25f) { var r = t.transform.right * (s.gi >= 0 ? 1 : -1); q = new Vector2(r.x, r.z); } var o = KkokMeori.C + KkokMeori.Q(KkokMeori.U(q), KkokMeori.Ga(b)); t.hold = false; t.Tteoreo(new Vector3(o.x, bd + (b < 0 ? 0 : KkokRule.Nopi[b]), o.y)); Sfx.Play(t.GetComponent<AudioSource>(), "hwik", .5f, .85f);
    }
    // 두 발 가운데 손에서 가까운 발(규칙 번호: 0 왼발)
    public static int Bal(Vector3 na, Vector3 oreun, Vector3 oen) => (oen - na).sqrMagnitude < (oreun - na).sqrMagnitude ? 0 : 1;

    // 애들이랑 시험 손. 걸어갈 쪽이랑 글쇠(달리기, Ctrl, Space). 손 짚기랑 잡기는 머리가 낸 단추 그대로라 여기 없음
    public static (Vector3 d, bool run, bool down, bool jump) Gal(Ttwigi t, KkokMeori.Tteut o, Gigu.Wi[] kw, float sigan)
    {
        (Vector3, bool, bool, bool) N(Vector3 d = default, bool run = false, bool down = false, bool jump = false) => (d, run, down, jump); var p = t.Nun; var q = new Vector2(p.x, p.z) - KkokMeori.C; bool c = Mathf.Repeat(sigan, .30f) < .09f;
        // 네모 둘레를 따라 그 자리로
        Vector3 Dol(Vector2 to, float r0) { var w = to - KkokMeori.C; float u = KkokMeori.U(q), du = KkokMeori.DU(u, KkokMeori.U(w)), r = Mathf.Max(.3f, Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.y))); var g = (Mathf.Abs(du) * r > .35f ? KkokMeori.Q(u + Mathf.Sign(du) * Mathf.Min(Mathf.Abs(du), .42f / r), r0) : w) - q; return new Vector3(g.x, 0, g.y); }
        switch (t.tam)
        {
            case null: { if (!t.ground || o.gaman) return N(); var d = Dol(o.p, Mathf.Max(KkokMeori.Ga(-1), Mathf.Max(Mathf.Abs(o.p.x - KkokMeori.C.x), Mathf.Abs(o.p.y - KkokMeori.C.y)))); return d.magnitude < .10f ? N() : N(d.normalized, o.run); }
            case Ttwigi.TamWi w: { int l = System.Array.IndexOf(kw, w.w); if (l < 0) { w.w.Edge(p, out _, out var n0); return N(-n0, false, false, c); } if (w.Sitting) return N(Quaternion.Euler(0, sigan * 90, 0) * Vector3.forward); if (o.gaman) return N(); var d = Dol(o.p, KkokMeori.Ga(l)); return d.magnitude < .08f ? N() : N(d.normalized, o.run); }
            case Ttwigi.TamByeok b: return System.Array.IndexOf(kw, b.y.wi) < 0 ? N(default, false, false, c) : N(); case Ttwigi.TamOlla or Ttwigi.TamKkok: return N(); default: return N(default, false, c);
        }
    }
}
#endif
