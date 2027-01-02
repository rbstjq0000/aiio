#if EOL
using System.Linq;
using UnityEngine;

// 정글짐 잡기에서 몸이랑 규칙 사이. 몸이 몇 단에 있나(Dan), 머리가 고른 데로 가려면 뭘 눌러야 하나(Gal). 혼자 하는 판(KkokPan.cs)이랑 동네(Iyagi/DongKkok.cs)가 같이 씀
public static class KkokMom
{
    public static Gigu.Wi[] Dan_() => Gigu.wis.Where(w => w.ax > 0).OrderBy(w => w.o.y).ToArray();
    // 몸이 지금 몇 단에 있나. 날아가는 동안은 떠난 단으로 침. bd는 땅 높이
    public static int Dan(Ttwigi t, Gigu.Wi[] kw, int ap, float bd = 0)
    {
        int I(Gigu.Wi w) => System.Array.IndexOf(kw, w); float y = t.transform.position.y - bd; switch (t.tam) { case null: if (t.ground || y < .15f) return y < .30f ? -1 : KkokRule.Ttan; return ap == 2 ? 1 : ap; case Ttwigi.TamKkok: return 2; case Ttwigi.TamWi w: { int i = I(w.w); return i < 0 ? KkokRule.Ttan : i; } case Ttwigi.TamByeok b: { int i = I(b.y.wi); return i < 0 ? KkokRule.Ttan : Mathf.Min(i, 1); } case Ttwigi.TamOlla o: { int i = I(o.w); return i < 0 ? KkokRule.Ttan : Mathf.Min(i, 1); } default: return KkokRule.Ttan; }
    }
    // 남의 몸은 자리만 보고 어림
    public static int Dan(Vector3 p, float bd = 0) { var q = new Vector2(p.x, p.z) - KkokMeori.C; float r = Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.y)), y = p.y - bd; return y < .24f && r > 1.3f ? -1 : r > 1.75f ? y > .3f ? KkokRule.Ttan : -1 : y > 2.06f && r < .5f ? 2 : y > 1.15f ? 1 : 0; }
    public static bool Ta(Ttwigi t, Gigu.Wi[] kw) => t.tam is Ttwigi.TamKkok || t.tam is Ttwigi.TamOlla o && !o.back && o.w == kw[2];
    // 앞에 누가 있으면 비집고 지나가느라 느려지고, 겹치면 서로 비킴
    public static void Mil(Vector3 a, Vector3 b, Vector3 right, ref Vector3 v) { var d = b - a; if (Mathf.Abs(d.y) > .2f) return; d.y = 0; float g = d.magnitude; if (g > .44f) return; if (g < .02f) { d = right; g = .02f; } else d /= g; float c = Vector3.Dot(v, d); if (c > 0) v -= d * c * .55f; if (g < .38f) v -= d * (.38f - g) * 5; }

    // 애들이랑 시험 손. 갈 쪽이랑 글쇠(달리기, Ctrl, Space). cham은 꼭대기가 찼나, gil은 땅에서 길 찾기(없으면 정글짐 둘레로)
    public static (Vector3 d, bool run, bool down, bool jump) Gal(Ttwigi t, KkokMeori.Tteut o, Gigu.Wi[] kw, float sigan, bool cham, System.Func<Vector2, Vector2, Vector2> gil)
    {
        (Vector3, bool, bool, bool) N(Vector3 d = default, bool run = false, bool down = false, bool jump = false) => (d, run, down, jump); Vector2 F2(Vector3 v) => new Vector2(v.x, v.z); Vector3 V(Vector2 v) => new Vector3(v.x, 0, v.y); var p = t.Nun; var q = F2(p) - KkokMeori.C; bool c = Mathf.Repeat(sigan, .30f) < .09f; int I(Gigu.Wi w) => System.Array.IndexOf(kw, w);
        // 네모 둘레를 따라 그 자리로
        Vector3 Dol(Vector2 to, float r0) { var w = to - KkokMeori.C; float u = KkokMeori.U(q), du = KkokMeori.DU(u, KkokMeori.U(w)), r = Mathf.Max(.3f, Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.y))); var g = Mathf.Abs(du) * r > .35f ? KkokMeori.Q(u + Mathf.Sign(du) * Mathf.Min(Mathf.Abs(du), .42f / r), r0) : w; return V(g - q); }
        Gigu.Byeok Byeok(int lv) { Gigu.Byeok b = null; float d = 9; foreach (var x in Gigu.byeoks) { if (x.wi != kw[lv] || x.sal != null) continue; float a = Vector3.Dot(p - x.o, x.n), e = Mathf.Max(0, Mathf.Abs(Vector3.Dot(p - x.o, x.R)) - x.half); float z = Mathf.Abs(a) + e * 1.5f + (a < -.05f ? 5 : 0); if (z < d) { d = z; b = x; } } return b; }
        switch (t.tam)
        {
            case null:
                if (!t.ground) return N(); if (!o.gaman && o.dan >= 0)
                {
                    var b = Byeok(0); float a = Vector3.Dot(p - b.o, b.n), x = Vector3.Dot(p - b.o, b.R); if (a < .56f && a > .03f && Mathf.Abs(x) < b.half + .15f) return N(-b.n * .5f, true, false, c); var at = b.o + b.n * .36f + b.R * Mathf.Clamp(x, -b.half + .1f, b.half - .1f); var d = gil != null ? V(gil(F2(p), F2(at))) - p : at - p; d.y = 0; return N(d.normalized, true);
                }
                if (o.gaman) return N(); { var d = Dol(o.p, Mathf.Max(1.65f, (o.p - KkokMeori.C).magnitude * .8f)); return d.magnitude < .12f ? N() : N(d.normalized, o.run); }
            case Ttwigi.TamWi w:
                {
                    int L = I(w.w); if (L < 0) { w.w.Edge(p, out _, out var n0); return N(-n0, false, false, c); } if (w.Sitting) return N(Quaternion.Euler(0, sigan * 90, 0) * Vector3.forward); if (o.gaman) return N();
                    if (o.dan > L) { var b = Byeok(L + 1); float x = Vector3.Dot(p - b.o, b.R); return Mathf.Abs(x) > b.half + .10f ? N((-b.R * Mathf.Sign(x) - b.n * .2f).normalized, true) : N(-b.n, true); }
                    if (o.dan < L) { float far = w.w.Edge(p, out _, out var n); return o.ttwieo ? N(-n, true, false, c && w.age > .12f) : N(-n, false, far < .30f && c); }
                    var d = Dol(o.p, KkokMeori.Ga(L)); return d.magnitude < .10f ? N() : N(d.normalized, o.run);
                }
            case Ttwigi.TamByeok b: { int L = I(b.y.wi); if (L < 0) return N(default, false, false, c); bool up = o.dan >= L && !(L == 2 && cham); return up ? N(-b.y.n, true) : o.ttwieo && b.age > .15f ? N(default, false, false, c) : N(b.y.n, true); }
            case Ttwigi.TamOlla: return N(default, true); case Ttwigi.TamKkok k: { if (o.gaman || o.dan == 2) return N(); var d = V(o.p - KkokMeori.C); if (d.magnitude < .1f) d = k.Fw; d.Normalize(); return o.ttwieo ? N(d, true, false, c) : N(d); } default: return N(default, false, c);
        }
    }
}
#endif
