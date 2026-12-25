using System.Collections.Generic;
using UnityEngine;

// 공책 RPG 규칙. 화면이랑 떼어 둠. 씨앗이 같으면 결과도 같음. u는 오른쪽, v는 위
// 연필을 튕기면 선이 그어지고, 선에 걸린 괴물이 다치고, 선이 멈춘 데로 내가 옮겨 감. 돌에는 튕기고 종이 밖으로 나가면 하트가 깎임
public class RpgRule
{
    public const float U = .160f, V = .092f, Top = .100f, Me = .012f; public const int Rooms = 5, King = 4;
    public static readonly string[] Name = { "지우개똥", "샤프박쥐", "뼈다귀", "식판대왕", "마왕" }; public static readonly float[] Size = { .0190f, .0190f, .0210f, .0255f, .0340f }, Reach = { .046f, .076f, .062f, .048f, .074f }, Slip = { 21, 34, 16, 13, 14 }; static readonly int[] Life = { 1, 1, 2, 3, 8 };
    public class Mon { public int kind, hp, max; public Vector2 p; public bool dead; public float R => Size[kind]; }
    public struct Hit { public Mon m; public int dmg, at; public bool core, dead; }
    public class Line { public List<Vector2> p = new List<Vector2>(); public List<Hit> hits = new List<Hit>(); public List<int> knock = new List<int>(); public bool off, me, shield; public int heart = -1; public Mon by; }
    public readonly List<Mon> mons = new List<Mon>(); public readonly List<(Vector2 p, float r)> rocks = new List<(Vector2, float)>(); public Vector2 me; public Vector2? heart; public int hp = 4, cap = 4, cut = 1, shield, room, turns; public float len = .185f; readonly System.Random q; float F(float a, float b) => a + (b - a) * (float)q.NextDouble(); float Bell() => F(-1, 1) * .5f + F(-1, 1) * .5f;
    public RpgRule(int seed) { q = new System.Random(seed); } public bool Clear => mons.TrueForAll(m => m.dead); public bool Dead => hp <= 0;
    static readonly int[][] Cast = { new[] { 0, 0 }, new[] { 1, 0, 1 }, new[] { 2, 1, 2 }, new[] { 3, 2, 0 }, new[] { 4, 0 } };
    public void Room(int n)
    {
        if (n > 0) hp = Mathf.Min(cap, hp + 1); room = n; turns = 0; mons.Clear(); rocks.Clear(); heart = null; me = new Vector2(F(-.05f, .05f), -.074f); bool Free(Vector2 p, float r) { if ((p - me).magnitude < r + .055f) return false; foreach (var m in mons) if ((m.p - p).magnitude < m.R + r + .012f) return false; foreach (var (a, b) in rocks) if ((a - p).magnitude < b + r + .010f) return false; return true; }
        Vector2 Spot(float r, float lo) { Vector2 p = default; for (int i = 0; i < 200; i++) { p = new Vector2(F(-U + r + .012f, U - r - .012f), F(lo, V - r - .012f)); if (Free(p, r)) break; } return p; }
        foreach (int k in Cast[n]) mons.Add(new Mon { kind = k, hp = Life[k], max = Life[k], p = k == King ? new Vector2(0, .048f) : Spot(Size[k], -.01f) }); int st = n == 0 ? 1 : n == King ? 2 : q.Next(2, 4); for (int i = 0; i < st; i++) { float r = F(.013f, .019f); rocks.Add((Spot(r, -.05f), r)); } if (n == 2 || n == King) heart = Spot(.010f, -.05f);
    }
    // 선 하나. 돌에 튕기고 가장자리에서 멈춤
    Line March(Vector2 at, Vector2 dir, float far, bool mine, Mon by)
    {
        var l = new Line { by = by, me = !mine }; const float S = .0015f; float body = mine ? .0035f : by.R * .35f; l.p.Add(at); var done = new HashSet<Mon>(); dir.Normalize();
        for (float x = 0; x < far; x += S)
        {
            var to = at + dir * S; foreach (var (c, r) in rocks) if ((to - c).magnitude < r + body && Vector2.Dot(to - c, dir) < 0) { dir = Vector2.Reflect(dir, (to - c).normalized); l.knock.Add(l.p.Count); to = at + dir * S; far -= .010f; } at = to; l.p.Add(at);
            if (Mathf.Abs(at.x) > U || at.y > V || at.y < -V) { l.off = true; break; }
            if (mine) { foreach (var m in mons) if (!m.dead && !done.Contains(m) && (m.p - at).magnitude < m.R + .002f) { float near = Mathf.Abs((m.p - at).x * dir.y - (m.p - at).y * dir.x); done.Add(m); bool core = near < m.R * .36f; l.hits.Add(new Hit { m = m, at = l.p.Count - 1, core = core, dmg = core ? cut * 2 : cut }); } if (heart is Vector2 h && (h - at).magnitude < .012f && l.heart < 0) l.heart = l.p.Count - 1; }
            else if ((me - at).magnitude < Me + .003f) { l.hits.Add(new Hit { at = l.p.Count - 1, dmg = 1 }); break; }
        }
        return l;
    }
    public Line Try(Vector2 dir, float pow) => March(me, dir, len * Mathf.Clamp(pow, .08f, 1), true, null);
    public Line Mine(Vector2 dir, float pow)
    {
        var l = Try(dir, pow); for (int i = 0; i < l.hits.Count; i++) { var h = l.hits[i]; h.m.hp -= h.dmg; h.dead = h.m.dead = h.m.hp <= 0; l.hits[i] = h; } if (l.heart >= 0) { heart = null; hp = Mathf.Min(cap, hp + 1); } int e = l.p.Count - 1; if (l.off) { hp--; e = Mathf.Max(0, e - 9); }
        while (e > 0 && !Open(l.p[e])) e--; me = l.p[e]; turns++; return l;
    }
    bool Open(Vector2 p) { if (Mathf.Abs(p.x) > U - Me || Mathf.Abs(p.y) > V - Me) return false; foreach (var m in mons) if (!m.dead && (m.p - p).magnitude < m.R + Me) return false; return true; }
    // 괴물 차례. 마왕은 세 번마다 졸개를 부르고, 반 넘게 깎이면 두 번씩 그음
    public bool Calls(Mon m) => m.kind == King && turns % 3 == 0 && mons.FindAll(o => !o.dead).Count < 3;
    public Mon Call(Mon k) { for (int i = 0; i < 80; i++) { var p = k.p + new Vector2(F(-.09f, .09f), F(-.07f, .02f)); bool ok = Mathf.Abs(p.x) < U - .02f && Mathf.Abs(p.y) < V - .02f && (p - me).magnitude > .035f && (p - k.p).magnitude > .046f; foreach (var (c, r) in rocks) ok &= (c - p).magnitude > r + .018f; if (!ok) continue; var m = new Mon { kind = 0, hp = 1, max = 1, p = p }; mons.Add(m); return m; } return null; }
    public int Moves(Mon m) => m.kind == King && m.hp * 2 <= m.max ? 2 : 1;
    public Line His(Mon m)
    {
        var d = me - m.p; float a = Bell() * Slip[m.kind] * 1.6f * Mathf.Deg2Rad; d = new Vector2(d.x * Mathf.Cos(a) - d.y * Mathf.Sin(a), d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a)); var l = March(m.p, d, Reach[m.kind] * F(.8f, 1.15f), false, m); if (l.hits.Count > 0) { if (shield > 0) { shield--; l.shield = true; } else hp--; }
        int e = l.p.Count - 1; bool Ok(Vector2 p) { if (Mathf.Abs(p.x) > U - m.R || Mathf.Abs(p.y) > V - m.R || (p - me).magnitude < m.R + Me + .004f) return false; foreach (var o in mons) if (o != m && !o.dead && (o.p - p).magnitude < o.R + m.R) return false; foreach (var (c, r) in rocks) if ((c - p).magnitude < r + m.R * .8f) return false; return true; } while (e > 0 && !Ok(l.p[e])) e--; if (e > 0) m.p = l.p[e]; return l;
    }
    // 잘 두는 손. 여러 쪽으로 그어 보고 고름. careful이 낮으면 대충 봄
    public (Vector2 d, float pow) Best(float careful)
    {
        float top = -99; (Vector2, float) b = (Vector2.up, .5f); int n = (int)Mathf.Lerp(14, 72, careful); for (int i = 0; i < n; i++) for (int k = 1; k <= 5; k++) { float a = i * 2 * Mathf.PI / n; var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); var l = Try(d, k / 5f); float s = l.off ? -9 : 0; foreach (var h in l.hits) s += Mathf.Min(h.m.hp, h.dmg) * 3 + (h.dmg >= h.m.hp ? 3 : 0); if (l.heart >= 0) s += hp < cap ? 5 : 0; var e = l.p[l.p.Count - 1]; foreach (var m in mons) if (!m.dead) { float g = (m.p - e).magnitude; bool die = l.hits.Exists(h => h.m == m && h.dmg >= m.hp); if (!die) s -= careful * Mathf.Clamp01((Reach[m.kind] * 1.1f + .012f - g) / .03f) * 2.2f + g * 4; } s -= .4f * Mathf.Clamp01((Mathf.Abs(e.x) - U + .025f) / .02f) + .4f * Mathf.Clamp01((Mathf.Abs(e.y) - V + .025f) / .02f); if (s > top) { top = s; b = (d, k / 5f); } } return b;
    }
}
