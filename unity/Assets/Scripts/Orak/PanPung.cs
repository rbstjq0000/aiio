using System.Collections.Generic;
using UnityEngine;

// 「풍덩」. 피시방에서 넷이 하는 물풍선. 친구끼리는 여덟까지(PanPungNam.cs). 물에 갇히면 5초 안에 못 나오면 끝. 갇힌 애를 건드리면 바로 끝
public partial class PanPung : Pan, IPanNam
{
    public PanPung(int s) : base(s) { } public override int Title => 4; public override string[] Keys => new[] { "WASD", "움직이기", "Space", "물풍선", "Q", "바늘" }; protected override float Beat => .14f; float hard = .2f; public override float Hard { get => hard; set => hard = value; }
    protected override int[] Tune => tune_; static readonly int[] tune_ = { 67, 0, 72, 0, 76, 72, 74, 0, 71, 0, 67, 0, 69, 0, 72, 0, 65, 0, 69, 0, 72, 69, 71, 0, 67, 71, 74, 0, 79, 0, 74, 0 };
    const int Gw = 13, Gh = 11, T = 16; const int OX = 4, OY = 10; // 칸 크기 16
    class Kid { public float x, y, v = 52, trap = -1, step, bot, thinkT; public int bombs = 1, len = 1, needle = 1, dir, id; public bool dead, eop, adR, bdR; public float tx, ty; public Color32 c; public List<Vector2Int> way = new List<Vector2Int>(); public Vector2Int to; } class Bomb { public int x, y, len; public float t; public Kid by; }
    readonly int[,] map = new int[Gw, Gh], item = new int[Gw, Gh]; readonly float[,] wet = new float[Gw, Gh]; readonly List<Kid> kids = new List<Kid>(); readonly List<Bomb> bombs = new List<Bomb>(); float clock, endT; NamPyo nam; int na, mapV = 1; readonly HashSet<(Kid, Bomb)> on = new HashSet<(Kid, Bomb)>();

    protected override void Reset()
    {
        bits.Clear(); bombs.Clear(); kids.Clear(); on.Clear(); clock = limit; endT = 0; mapV++; if (nam != null) { NamPan(); return; } System.Array.Clear(item, 0, item.Length); System.Array.Clear(wet, 0, wet.Length);
        for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) { bool corner = (x < 3 || x > Gw - 4) && (y < 3 || y > Gh - 4) && Mathf.Min(x, Gw - 1 - x) + Mathf.Min(y, Gh - 1 - y) < 3; map[x, y] = corner ? 0 : x % 2 == 1 && y % 2 == 1 ? 1 : Odds(wall) ? 2 + rnd.Next(2) : 0; }
        var st = new[] { (0, Gh - 1), (Gw - 1, 0), (0, 0), (Gw - 1, Gh - 1) }; var cs = new[] { C(236, 70, 70), C(80, 120, 240), C(90, 190, 90), C(240, 190, 60) }; for (int i = 0; i < 4; i++) kids.Add(new Kid { x = (st[i].Item1 + .5f) * T, y = (st[i].Item2 + .5f) * T, id = i, c = cs[i], thinkT = R(.3f, 1.2f), bombs = power, len = power, v = 45 + 7 * power }); if (boost > 0) { kids[0].bombs += boost; kids[0].len += boost; kids[0].v += 9 * boost; }
    }
    Vector2Int Cell(Kid k) => new Vector2Int(Mathf.Clamp((int)(k.x / T), 0, Gw - 1), Mathf.Clamp((int)(k.y / T), 0, Gh - 1)); bool In_(int x, int y) => x >= 0 && y >= 0 && x < Gw && y < Gh; Bomb At(int x, int y) => bombs.Find(b => b.x == x && b.y == y);
    bool Open(int x, int y) => In_(x, y) && map[x, y] == 0 && At(x, y) == null; static readonly Vector2Int[] D4 = { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 0), new Vector2Int(-1, 0) };
    // 물이 닿을 칸과 남은 시간
    float[,] Danger(Bomb extra = null) { var d = new float[Gw, Gh]; for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) d[x, y] = wet[x, y] > 0 ? 0 : 9; void One(Bomb b) { float left = Mathf.Max(.05f, 2.4f - b.t); foreach (var c in Reach(b.x, b.y, b.len)) d[c.x, c.y] = Mathf.Min(d[c.x, c.y], left); } foreach (var b in bombs) One(b); if (extra != null) One(extra); return d; }
    List<Vector2Int> Reach(int x, int y, int len) { var l = new List<Vector2Int> { new Vector2Int(x, y) }; foreach (var d in D4) for (int i = 1; i <= len; i++) { int a = x + d.x * i, b = y + d.y * i; if (!In_(a, b) || map[a, b] == 1) break; l.Add(new Vector2Int(a, b)); if (map[a, b] > 1) break; } return l; }
    // 갈 수 있는 데 중에 점수가 제일 좋은 칸까지 길
    List<Vector2Int> Path(Vector2Int s, float v, float[,] dan, System.Func<Vector2Int, int, float> good)
    {
        var from = new Dictionary<Vector2Int, Vector2Int> { [s] = s }; var far = new Dictionary<Vector2Int, int> { [s] = 0 }; var l = new List<Vector2Int> { s }; float best = -1e9f; var to = s;
        for (int i = 0; i < l.Count; i++) { var c = l[i]; float g = good(c, far[c]); if (g > best) { best = g; to = c; } foreach (var d in D4) { var n = c + d; if (from.ContainsKey(n) || !Open(n.x, n.y)) continue; float when = (far[c] + 1) * T / v, bad = dan[n.x, n.y]; if (bad < 9 && when > bad - .35f && when < bad + .7f || bad <= 0) continue; from[n] = c; far[n] = far[c] + 1; l.Add(n); } }
        var p = new List<Vector2Int>(); while (to != s) { p.Insert(0, to); to = from[to]; } return best < -1e8f ? new List<Vector2Int>() : p;
    }
    In Brain(Kid k, float dt, float hard)
    {
        var i = new In(); var c = Cell(k); if (k.trap >= 0) { i.bd = k.needle > 0 && k.trap > 1.2f && Odds(dt * (.4f + hard)); return i; } var dan = Danger(); k.thinkT -= dt; bool hot = dan[c.x, c.y] < 9;
        if (k.way.Count == 0 && (k.thinkT < 0 || hot && k.thinkT < -.0f) || hot && k.thinkT < 0) { k.thinkT = Mathf.Lerp(.55f, .12f, hard) * R(.6f, 1.4f); k.way = Path(c, k.v, dan, (q, f) => { if (dan[q.x, q.y] < 9) return -1000 - f; float g = -f * 1.2f; if (item[q.x, q.y] > 0) g += 14; foreach (var d in D4) if (In_(q.x + d.x, q.y + d.y) && map[q.x + d.x, q.y + d.y] > 1) g += 5; foreach (var o in kids) if (o != k && !o.dead) { float m = (Cell(o) - q).sqrMagnitude; if (o.trap >= 0) g += Mathf.Max(0, 30 - m * 2); else g += Mathf.Max(0, 9 - m) * (.3f + hard); } return g + R(0, 3); });
            if (!hot && bombs.FindAll(b => b.by == k).Count < k.bombs && k.way.Count < 2) { bool worth = false; foreach (var q in Reach(c.x, c.y, k.len)) { if (map[q.x, q.y] > 1) worth = true; foreach (var o in kids) if (o != k && !o.dead && o.trap < 0 && Cell(o) == q) worth = true; } if (worth) { var d2 = Danger(new Bomb { x = c.x, y = c.y, len = k.len }); var w = Path(c, k.v, dan, (q, f) => d2[q.x, q.y] < 9 ? -1e9f : -f); if (w.Count > 0 || Odds((1 - hard) * .06f)) { i.ad = true; k.way = w; k.thinkT = .5f; } } } }
        if (k.way.Count > 0) { var n = k.way[0]; if (!Open(n.x, n.y)) { k.way.Clear(); return i; } var g = new Vector2((n.x + .5f) * T - k.x, (n.y + .5f) * T - k.y); if (g.magnitude < 1.6f) { k.x = (n.x + .5f) * T; k.y = (n.y + .5f) * T; k.way.RemoveAt(0); } else i.move = Mathf.Abs(g.x) > Mathf.Abs(g.y) ? new Vector2(Mathf.Sign(g.x), 0) : new Vector2(0, -Mathf.Sign(g.y)); } return i;
    }
    protected override In Auto() => kids[na].dead ? default : Brain(kids[na], .02f, nam != null ? .6f : hard);
    bool Hit(Kid k, float x, float y) { foreach (var (a, b) in new[] { (-5f, -5f), (5f, -5f), (-5f, 5f), (5f, 5f) }) { float px_ = x + a, py = y + b; if (px_ < 0 || py < 0 || px_ >= Gw * T || py >= Gh * T) return true; int cx = (int)(px_ / T), cy = (int)(py / T); if (map[cx, cy] > 0) return true; var m = At(cx, cy); if (m != null && !on.Contains((k, m))) return true; } return false; }

    // ── 이야기에서 여럿이 돌아가며 할 때 ── 이름이랑 솜씨를 정해 주고, 앉은 애가 지금 어떤지 밖에서 물어봄. 쪽은 화면대로(위가 +)
    public string[] ids; public float[] sol; public float limit = 120, wall = .66f; public int power = 1, boost; public bool Trapped => kids[na].trap >= 0 && !kids[na].dead; public float TrapT => kids[0].trap; public bool Needle => kids[0].needle > 0; public bool Gone(int i) => kids[i].dead; public float Clock => clock; public Vector2 Pos => new Vector2(kids[0].x, -kids[0].y); public int Foes { get { int n = 0; for (int i = 1; i < kids.Count; i++) if (!kids[i].dead) n++; return n; } }
    // 내 칸에 물이 닿기까지 남은 초. 9면 괜찮음
    public float Hot { get { var c = Cell(kids[0]); return Danger()[c.x, c.y]; } }
    public bool Can(Vector2 d) { var c = Cell(kids[0]); return Open(c.x + Mathf.RoundToInt(d.x), c.y - Mathf.RoundToInt(d.y)); }
    public bool Mid { get { var k = kids[0]; return Mathf.Abs(k.x % T - 8) < 2.6f && Mathf.Abs(k.y % T - 8) < 2.6f; } }
    public In Mind(float k, float dt) => Brain(kids[0], dt, k); public void Forget() { kids[0].way.Clear(); kids[0].thinkT = .25f; }
    // 물을 피하려면 어느 쪽. 안 피해도 되거나 갈 데가 없으면 0
    public Vector2 Flee() { var d = Danger(); var c = Cell(kids[0]); if (d[c.x, c.y] >= 9) return default; var w = Path(c, kids[0].v, d, (q, f) => d[q.x, q.y] < 9 ? -1e9f : -f); if (w.Count == 0) return default; var n = w[0] - c; return new Vector2(n.x, -n.y); }
    // 제일 가까운 상대나 물건 쪽. 훈수 둘 때 아무 데나 부르지 않게
    public Vector2 Toward() { var d = Danger(); var c = Cell(kids[0]); var w = Path(c, kids[0].v, d, (q, f) => { if (d[q.x, q.y] < 9) return -1e9f; float g = -f * 1.4f; if (item[q.x, q.y] > 0) g += 14; foreach (var e in D4) if (In_(q.x + e.x, q.y + e.y) && map[q.x + e.x, q.y + e.y] > 1) g += 5; foreach (var o in kids) if (o.id > 0 && !o.dead) g += Mathf.Max(0, (o.trap >= 0 ? 30 : 8) - (Cell(o) - q).sqrMagnitude); return g; }); if (w.Count == 0) return default; var n = w[0] - c; return new Vector2(n.x, -n.y); }
    // 여기 놓으면 뭐가 터지고 피할 데도 있나
    public bool Good() { var c = Cell(kids[0]); var k = kids[0]; if (At(c.x, c.y) != null || bombs.FindAll(b => b.by == k).Count >= k.bombs || Hot < 9) return false; bool worth = false; foreach (var q in Reach(c.x, c.y, k.len)) { if (map[q.x, q.y] > 1) worth = true; foreach (var o in kids) if (o.id > 0 && !o.dead && Cell(o) == q) worth = true; } if (!worth) return false; var d = Danger(new Bomb { x = c.x, y = c.y, len = k.len }); return Path(c, k.v, d, (q, f) => d[q.x, q.y] < 9 ? -1e9f : -f).Count > 0; }

    protected override void Run(float dt, In i)
    {
        if (nam != null && !nam.dori) { NamRun(dt, i); return; } Bits(dt, 60); clock -= dt; if (nam != null) NamTeo(dt); for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) wet[x, y] -= dt;
        foreach (var k in kids)
        {
            if (k.dead) continue; var u = k.id == na ? i : nam != null ? nam.jong[k.id] == 1 ? NamU(k) : Brain(k, dt, .45f) : Brain(k, dt, sol != null ? sol[k.id] : hard); if (k.trap >= 0) { k.trap += dt; k.x += Mathf.Sin(t * 3 + k.id) * 3 * dt; if (u.bd && k.needle > 0) { k.needle--; k.trap = -1; Il(4, k.id, 0); continue; } bool gone = k.trap > 5; int by = -1; foreach (var o in kids) if (o != k && !o.dead && o.trap < 0 && Mathf.Abs(o.x - k.x) < 9 && Mathf.Abs(o.y - k.y) < 9) { gone = true; by = o.id; if (o.id == na) { score += 500; Pop(OX + k.x, OY + k.y - 8, 500); } } if (gone) { k.dead = true; Il(5, k.id, by); } continue; }
            Umjik(k, u.move, dt); var c = Cell(k);
            if (u.ad && At(c.x, c.y) == null && bombs.FindAll(b => b.by == k).Count < k.bombs) { var b = new Bomb { x = c.x, y = c.y, len = k.len, by = k }; bombs.Add(b); foreach (var o in kids) if (Mathf.Abs((c.x + .5f) * T - o.x) < 13 && Mathf.Abs((c.y + .5f) * T - o.y) < 13) on.Add((o, b)); Il(7, k.id, 0); }
            int it = item[c.x, c.y]; if (it > 0) { item[c.x, c.y] = 0; mapV++; if (it == 1) k.bombs = Mathf.Min(6, k.bombs + 1); else if (it == 2) k.len = Mathf.Min(7, k.len + 1); else k.v = Mathf.Min(96, k.v + 9); if (k.id == na) score += 50; Il(6, k.id, it); }
            if (wet[c.x, c.y] > 0) { k.trap = 0; k.way.Clear(); Il(3, k.id, 0); }
        }
        for (int n = bombs.Count - 1; n >= 0; n--) { if (n >= bombs.Count) continue; bombs[n].t += dt; if (bombs[n].t > 2.4f) Boom(bombs[n]); }
        int alive = 0; foreach (var k in kids) if (!k.dead) alive++; if (nam != null) { if (alive <= 1 || clock <= 0) { endT += dt; if (endT > 1.2f && !NamKkeut) { NamIgin = alive == 1 ? kids.FindIndex(q => !q.dead) : -1; NamKkeut = true; Il(8, 0, 0); } } return; } if (kids[0].dead && mode == Mode.Play) { endT += dt; if (endT > 1.0f) { hard = Mathf.Max(.05f, hard - .08f); End(false); } } else if (alive <= 1 || clock <= 0) { endT += dt; if (endT > 1.2f) { if (alive <= 1 && !kids[0].dead) { score += 2000 + (int)clock * 10; hard = Mathf.Min(1, hard + .15f); End(true); } else End(false); } }
    }
    // 한 걸음. 모서리에 걸리면 살짝 비켜 줌
    void Umjik(Kid k, Vector2 m, float dt)
    {
            if (Mathf.Abs(m.x) > Mathf.Abs(m.y)) m.y = 0; else m.x = 0; if (m.sqrMagnitude > .1f)
            {
                k.step += dt * k.v * .12f; k.dir = m.y < 0 ? 0 : m.y > 0 ? 1 : m.x > 0 ? 2 : 3; float s = k.v * dt, nx = k.x + Mathf.Sign(m.x) * (m.x != 0 ? s : 0), ny = k.y - Mathf.Sign(m.y) * (m.y != 0 ? s : 0);
                if (!Hit(k, nx, ny)) { k.x = nx; k.y = ny; } else { float cx = ((int)(k.x / T) + .5f) * T, cy = ((int)(k.y / T) + .5f) * T; if (m.x != 0) { float q = Mathf.MoveTowards(k.y, cy, s); if (!Hit(k, k.x, q)) k.y = q; } else { float q = Mathf.MoveTowards(k.x, cx, s); if (!Hit(k, q, k.y)) k.x = q; } }
            }
            on.RemoveWhere(p => p.Item1 == k && (Mathf.Abs((p.Item2.x + .5f) * T - k.x) > 12.5f || Mathf.Abs((p.Item2.y + .5f) * T - k.y) > 12.5f || !bombs.Contains(p.Item2)));
    }
    void Boom(Bomb b)
    {
        if (!bombs.Remove(b)) return; mapV++; Il(1, b.x, b.y); foreach (var c in Reach(b.x, b.y, b.len)) { wet[c.x, c.y] = .42f; item[c.x, c.y] = 0; if (map[c.x, c.y] > 1) { map[c.x, c.y] = 0; wet[c.x, c.y] = 0; Il(2, c.x, c.y); if (Odds(.38f)) item[c.x, c.y] = 1 + rnd.Next(3); if (b.by != null && b.by.id == na) score += 10; } var o = At(c.x, c.y); if (o != null) Boom(o); }
    }
    void Bubble(float x, float y, float r) { Disc(x, y, r, C(70, 150, 240)); Disc(x, y, r - 1.4f, C(130, 206, 255)); Disc(x - r * .35f, y - r * .4f, r * .26f, Wh); }
    void Face(Kid k)
    {
        float x = OX + k.x, y = OY + k.y - 4, b = Mathf.Abs(Mathf.Sin(k.step * 3.14f)) * 1.5f; int f = k.dir; for (int i = -5; i <= 5; i++) Dot((int)x + i, OY + (int)k.y + 7, C(50, 110, 60)); float w = Mathf.Sin(k.step * 6.28f) * 2; Fill(x - 4, y + 6 + Mathf.Max(0, w) * .5f, 3, 4, Bk); Fill(x + 1, y + 6 + Mathf.Max(0, -w) * .5f, 3, 4, Bk); Fill(x - 5, y + 1 - b, 10, 7, k.c); Disc(x - 5, y + 4 - b - w * .4f, 1.6f, Sk); Disc(x + 5, y + 4 - b + w * .4f, 1.6f, Sk);
        Disc(x, y - 4 - b, 6.6f, Sk); Disc(x, y - 6 - b, 6.4f, k.c); Fill(x - 6, y - 4 - b, 13, 2, Mix(k.c, Bk, .35f)); if (f != 1) { Fill(x - 5, y - 2 - b, 11, 4, Sk); int e = f == 2 ? 2 : f == 3 ? -2 : 0; if (f != 3) Fill(x + 2 + e, y - 2 - b, 2, 3, Bk); if (f != 2) Fill(x - 3 + e, y - 2 - b, 2, 3, Bk); if (f == 2) Fill(x + 0 + e, y - 2 - b, 1, 3, Bk); }
    }
    protected override void Paint()
    {
        Fill(0, 0, W, H, C(40, 84, 170)); int s = shake > 0 ? (int)(t * 60) % 3 - 1 : 0; for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) Fill(OX + x * T, OY + y * T, T, T, (x + y & 1) == 0 ? C(130, 212, 110) : C(116, 200, 98));
        for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++)
        {
            int X = OX + x * T + s, Y = OY + y * T; if (wet[x, y] > 0) { float g = wet[x, y] / .42f; Fill(X + (1 - g) * 5, Y + (1 - g) * 5, T - (1 - g) * 10, T - (1 - g) * 10, C(90, 180, 255)); Fill(X + 4, Y + 4, 8 * g, 8 * g, C(210, 240, 255)); }
            if (item[x, y] > 0) { float b = Mathf.Sin(t * 5 + x) * 1.2f; Fill(X + 2, Y + 2 + b, 12, 12, Wh); if (item[x, y] == 1) Bubble(X + 8, Y + 8 + b, 4.5f); else if (item[x, y] == 2) { Fill(X + 6, Y + 4 + b, 4, 8, C(60, 130, 240)); Fill(X + 5, Y + 6 + b, 6, 4, C(120, 200, 255)); } else { Fill(X + 4, Y + 7 + b, 8, 4, Rd); Fill(X + 4, Y + 4 + b, 4, 4, Rd); } }
            int m = map[x, y]; if (m == 1) { Fill(X, Y - 3, T, T + 3, C(120, 126, 146)); Fill(X + 1, Y - 3, T - 2, 11, C(176, 184, 204)); Fill(X + 3, Y - 1, T - 8, 2, Wh); } else if (m > 1) { var c = m == 2 ? C(222, 150, 80) : C(232, 104, 84); Fill(X, Y - 2, T, T + 2, Mix(c, Bk, .4f)); Fill(X + 1, Y - 2, T - 2, 9, Mix(c, Wh, .25f)); Fill(X + 1, Y + 7, T - 2, 8, c); Fill(X + 7, Y - 2, 2, T + 1, Mix(c, Bk, .2f)); }
        }
        foreach (var b in bombs) Bubble(OX + (b.x + .5f) * T, OY + (b.y + .5f) * T, 6.6f + Mathf.Sin(b.t * (5 + b.t * 4)) * .9f); var l = new List<Kid>(kids); l.Sort((a, b) => a.y.CompareTo(b.y)); foreach (var k in l) if (!k.dead) { Face(k); if (k.id == na && nam != null) { float ay = OY + k.y - 24 + Mathf.Sin(t * 6) * 1.5f; for (int a = 0; a < 4; a++) Fill(OX + k.x - 3 + a, ay + a, 7 - a * 2, 1, Y_); } if (k.trap >= 0 && (k.trap < 3.4f || t % .2f < .13f)) { float x = OX + k.x, y = OY + k.y - 3; for (int a = 0; a < 40; a++) { float q = a * .157f; Dot((int)(x + Mathf.Cos(q) * 11), (int)(y + Mathf.Sin(q) * 11), C(210, 240, 255)); Dot((int)(x + Mathf.Cos(q) * 10), (int)(y + Mathf.Sin(q) * 10), C(110, 190, 255)); } Fill(x - 6, y - 7, 3, 2, Wh); } }
        DrawBits(); int S_ = OX + Gw * T + 3; Fill(S_, OY, W - S_ - 3, 176, C(26, 58, 126)); Num(Mathf.Max(0, (int)clock), S_ + 8, OY + 6, clock < 15 ? Rd : Wh, 3); if (nam != null) { NamPyosi(S_); return; } string[] nm = { "me", "deok", "hyun", "com" }; for (int i = 0; i < 4; i++) { var k = kids[i]; int y = OY + 26 + i * 26; Fill(S_ + 2, y, 36, 22, k.dead ? C(50, 56, 76) : C(50, 96, 186)); if (ids != null) { Write(ids[i], S_ + 3, y + 2, k.dead ? C(120, 124, 140) : Wh); Disc(S_ + 9, y + 15, 4.4f, k.dead ? C(90, 90, 100) : k.c); if (k.dead) { Line(S_ + 16, y + 12, S_ + 34, y + 18, .5f, C(150, 90, 90)); } else if (k.trap >= 0) Bubble(S_ + 26, y + 15, 4); continue; } Disc(S_ + 9, y + 11, 5, k.dead ? C(90, 90, 100) : k.c); Put(nm[i], S_ + 16, y + 5, k.dead ? C(120, 124, 140) : Wh); } { var k = kids[0]; Bubble(S_ + 9, OY + 142, 4); Num(k.bombs, S_ + 18, OY + 137, Wh); Fill(S_ + 6, OY + 153, 6, 8, C(120, 200, 255)); Num(k.len, S_ + 18, OY + 152, Wh); Line(S_ + 5, OY + 172, S_ + 13, OY + 166, .5f, Wh); Num(k.needle, S_ + 18, OY + 164, Wh); }
    }
}
