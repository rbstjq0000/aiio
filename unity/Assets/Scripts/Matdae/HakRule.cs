using System.Collections.Generic;
using UnityEngine;

// 학종이 따먹기 규칙. 화면은 모름. 씨앗이 같으면 결과도 같음(한 번 치는 데에는 운이 없음)
//   흩어 놓고 시작해서 다시 안 쌓음. 떨어진 자리랑 겹친 모양이 그대로 다음 판이 됨
//   손뼉 바람은 손이 보는 쪽(ddeg)으로 나감. 들린 귀로 바람이 들어가면 뒤집히고, 아니면 밀려나면서 맞은 쪽 귀가 들림. 딴 종이 위에 올라타면 활짝 들림
//   흰 면이 나온 것은 친 사람 것. 한 번씩 번갈아
public class HakRule
{
    public class Sheet { public int id, print, lvl; public Vector2 at; public float yaw, lift, gap; public bool gone; }      // lift는 들린 귀가 있는 쪽(판 기준 도), gap은 벌어진 만큼
    public class Move { public int id, lvl0, lvl1; public bool won; public Vector2 from, to; public float yaw0, yaw1, high, sec, wait, ddeg, lift0, lift1, gap0, gap1; }
    public class Blow { public List<Move> moves = new List<Move>(); public int won; public Vector2 at; public float ddeg; }
    public const float Half = .025f, Desk = .235f, DeskZ = .140f, Gak = 82; public const int Bet = 6, Max = 26;
    public readonly List<Sheet> all = new List<Sheet>(); public readonly int[] got = new int[2]; public int turn, blows, ender; int lvl; public int Winner => got[0] != got[1] ? got[0] > got[1] ? 0 : 1 : ender; public bool Over => blows >= Max || Nam == 0 || got[0] > Bet || got[1] > Bet; public int Nam { get { int n = 0; foreach (var s in all) if (!s.gone) n++; return n; } }
    uint seed; public HakRule(uint seed) { this.seed = seed == 0 ? 1 : seed; } float Rnd() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed & 0xffffff) / 16777216f; } float Rnd(float a, float b) => a + (b - a) * Rnd();
    public static Vector2 Dir(float deg) => new Vector2(Mathf.Sin(deg * Mathf.Deg2Rad), Mathf.Cos(deg * Mathf.Deg2Rad)); public static float Deg(Vector2 v) => Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg;
    public static float Ap(int w) => w == 0 ? 90 : -90;      // 앉은 데서 앞(판 x)이 보이는 각도. 손목은 여기서 Gak까지만 돌아감
    public static bool Foil(int print) => print == 3 || print == 11 || print == 15;      // 은박은 뻣뻣함

    // 책상을 탕 쳐서 흩어 놓기
    public void Kkalgi(IList<int> prints)
    {
        all.Clear(); for (int k = 0; k < prints.Count; k++)
        {
            var s = new Sheet { id = k, print = prints[k], yaw = Rnd(-60, 60), lvl = ++lvl }; float best = -9; for (int t = 0; t < 14; t++) { var p = new Vector2(Rnd(-.165f, .165f), Rnd(-.105f, .105f)); float m = .07f; foreach (var o in all) m = Mathf.Min(m, (o.at - p).magnitude); if (m > best && (m < .034f || m > .052f || t > 9)) { best = m; s.at = p; } }
            s.lift = Rnd(0, 360); s.gap = Foil(s.print) ? Rnd(.15f, .4f) : Rnd(.25f, 1); all.Add(s); Olla(s);
        }
    }
    // 딴 종이 위에 걸쳤으면 그쪽 귀가 들림
    void Olla(Sheet s) { Sheet u = null; float d = .046f; foreach (var o in all) if (o != s && !o.gone && o.lvl < s.lvl) { float m = (o.at - s.at).magnitude; if (m < d && m > .010f) { d = m; u = o; } } if (u == null) return; s.lift = Deg(u.at - s.at); s.gap = Mathf.Max(s.gap, .85f); }

    // 바람이 그 종이의 들린 귀에 얼마나 닿나(0~1)
    public static float Param(Vector2 at, Vector2 d, Vector2 p) { var v = p - at; float a = Vector2.Dot(v, d), b = Vector2.Dot(v, new Vector2(d.y, -d.x)); if (a < -.012f || a > .28f) return 0; float w = .027f + a * .20f; return Mathf.Exp(-(b / w) * (b / w)) * Mathf.Clamp01(1.15f - a / .30f); }
    public static float Himi(Sheet s, Vector2 at, Vector2 d, float k = 1) { var l = Dir(s.lift); return k * Param(at, d, s.at + l * Half * .8f) * (.18f + .82f * s.gap) * Mathf.Clamp01(-Vector2.Dot(d, l) * 1.8f - .45f); }
    public static float Pil(Sheet s) => Foil(s.print) ? .46f : .34f;

    // 치면 어떻게 되나. 판은 안 바꿈. k는 세기(손을 덜 벌리고 치면 약함)
    public Blow Bogi(Vector2 at, float ddeg, float k = 1)
    {
        var b = new Blow { at = at, ddeg = ddeg }; var d = Dir(ddeg); var q = new List<(float a, Sheet s)>(); foreach (var s in all) if (!s.gone) { float a = Vector2.Dot(s.at - at, d); if (Param(at, d, s.at) > .12f || Himi(s, at, d) > .12f) q.Add((a, s)); } q.Sort((x, y) => x.a != y.a ? x.a.CompareTo(y.a) : x.s.id.CompareTo(y.s.id));
        foreach (var (a, s) in q)
        {
            float w = k * Param(at, d, s.at), h = Himi(s, at, d, k); bool won = h > Pil(s); var m = new Move { id = s.id, won = won, from = s.at, lvl0 = s.lvl, yaw0 = s.yaw, lift0 = s.lift, gap0 = s.gap, ddeg = ddeg, wait = Mathf.Max(0, a) * .55f }; float side = Mathf.Sign(Vector2.Dot(s.at - at, new Vector2(d.y, -d.x)) + .0001f);
            if (won) { b.won++; k *= .95f; m.to = s.at + d * (.055f + .045f * h); m.yaw1 = s.yaw + side * 50 * (1 - w); m.high = .055f + .05f * h; m.sec = .50f + .12f * h; m.gap1 = 0; }
            else { if (w < .12f) continue; float g = .016f + .050f * w; m.to = s.at + d * g; float tol = Mathf.DeltaAngle(s.lift, ddeg + 180); m.yaw1 = s.yaw + side * 34 * w; m.lift1 = s.gap > .6f && Mathf.Abs(tol) < 100 ? s.lift + side * 34 * w : ddeg + 180 - side * 12; m.gap1 = Mathf.Clamp01(Mathf.Max(s.gap * .8f, .28f) + .24f * w); m.high = .010f + .014f * w; m.sec = .24f + .10f * w; }
            m.to = new Vector2(Mathf.Clamp(m.to.x, -Desk, Desk), Mathf.Clamp(m.to.y, -DeskZ, DeskZ)); b.moves.Add(m);
        }
        return b;
    }
    public Blow Play(Vector2 at, float ddeg, float k = 1) { var b = Bogi(at, ddeg, k); Chigi(b); turn = 1 - turn; return b; }
    // 훅 불기. 제일 벌어진 한 장만 넘어감
    public Blow Bul(int w) { Sheet t = null; foreach (var s in all) if (!s.gone && (t == null || s.gap > t.gap)) t = s; var d = -Dir(t.lift); var b = new Blow { at = t.at - d * .05f, ddeg = Deg(d) }; b.moves.Add(new Move { id = t.id, won = true, from = t.at, to = t.at + d * .05f, lvl0 = t.lvl, yaw0 = t.yaw, yaw1 = t.yaw + 20, lift0 = t.lift, gap0 = t.gap, high = .05f, sec = .5f, ddeg = b.ddeg }); b.won = 1; Chigi(b); turn = 1 - turn; return b; }
    void Chigi(Blow b, bool geudaero = false) { blows++; foreach (var m in b.moves) { var s = all[m.id]; s.at = m.to; s.yaw = m.yaw1; if (m.won) { s.gone = true; got[turn]++; ender = turn; continue; } s.lift = m.lift1; s.gap = m.gap1; } foreach (var m in b.moves) if (!m.won) { var s = all[m.id]; s.lvl = m.lvl1 = ++lvl; if (geudaero) continue; Olla(s); m.lift1 = s.lift; m.gap1 = s.gap; } }
    // 벌칙. 딴 것 중에 두 장을 저쪽에
    public int Beol(int w) { int n = Mathf.Min(2, got[w]); got[w] -= n; got[1 - w] += n; return n; }

    // 사람끼리 할 때. 들어온 쪽은 판을 반 바퀴 돌려 놓고 시작하고, 저쪽이 친 것은 보내 준 결과를 그대로 씀
    public void Dwijip() { foreach (var s in all) { s.at = -s.at; s.yaw += 180; s.lift += 180; } }
    public void Batgi(Blow b) { Chigi(b, true); turn = 1 - turn; }

    // 머리. 솜씨가 좋으면 여러 군데를 견줘 보고, 바로 다음에 저쪽이 먹을 것도 봄
    public (Vector2 at, float ddeg) Goreum(float sol, System.Random r, int w, bool gip = true)
    {
        float ap = Ap(w); (Vector2, float) best = (new Vector2(w == 0 ? -.12f : .12f, 0), ap); float bv = -99; int n = 2 + (int)(90 * sol * sol); float R(float a, float b) => a + (b - a) * (float)r.NextDouble();
        for (int i = 0; i < n; i++)
        {
            Sheet s = null; for (int t = 0; t < 12; t++) { s = all[r.Next(all.Count)]; if (!s.gone && Mathf.Abs(Mathf.DeltaAngle(s.lift + 180, ap)) < Gak + 20) break; } if (s.gone) continue; float deg = s.lift + 180 + R(-45, 45); deg = ap + Mathf.Clamp(Mathf.DeltaAngle(ap, deg), -Gak, Gak); var at = s.at - Dir(deg) * R(.030f, .13f) + new Vector2(R(-.02f, .02f), R(-.02f, .02f)); var b = Bogi(at, deg); float v = b.won + R(0, .6f) * (1 - sol); foreach (var m in b.moves) if (!m.won && sol > .5f && gip) { float c = Mathf.Abs(Mathf.DeltaAngle(m.lift1 + 180, ap)); v += (c < 90 ? .10f : -.10f) * m.gap1; } if (v > bv) { bv = v; best = (at, deg); }
        }
        return best;
    }
}
