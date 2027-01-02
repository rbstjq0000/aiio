using System.Collections.Generic;
using UnityEngine;

// 「깡통 탱크」. 집 게임팩. 케이크를 노리고 오는 개미 탱크를 막음. 벽돌은 쏘면 깎이고, 쇠는 별 셋이라야 뚫림
public class PanTaeng : Pan
{
    public PanTaeng(int s) : base(s) { } public override int Title => 12; protected override string Coin => "press"; public override string[] Keys => new[] { "WASD", "가기", "Space", "쏘기" }; protected override float Beat => .15f;
    protected override int[] Tune => card > 0 || lose > 0 ? null : t1; protected override int[] Low => b1; static readonly int[] t1 = { 67, 0, 67, 67, 72, 0, 71, 0, 69, 0, 67, 0, 64, 0, 0, 0, 65, 0, 65, 65, 69, 0, 67, 0, 65, 0, 64, 0, 62, 0, 0, 0 }, b1 = { 48, 0, 43, 0, 48, 0, 43, 0, 45, 0, 40, 0, 48, 0, 43, 0, 41, 0, 48, 0, 41, 0, 48, 0, 43, 0, 47, 0, 43, 0, 38, 0 };
    const int N = 26, M = 22, S = 8, OX = 4, OY = 10; readonly int[,] map = new int[N, M];      // 0 빈 데 1 벽돌 2 쇠 3 물 4 풀숲
    class Tank { public float x, y, wait, think, spawn, shield, slide, step; public int dir, kind, hp = 1; public bool gift; } class Shell { public float x, y; public int dir; public bool mine, big, dead; public Tank by; public float v; }
    readonly List<Tank> foes = new List<Tank>(); readonly List<Shell> shells = new List<Shell>(); Tank me; int stage, lives, star, left, item; float card, lose, next, stop, wall, win_, ix, iy, it; bool cake; static readonly int[] Dx = { 0, 1, 0, -1 }, Dy = { -1, 0, 1, 0 };

    public override void Once() => lives = 0;
    protected override void Reset() { stage = 1; lives = mod == 2 ? 9 : 2; star = mod == 2 ? 3 : 0; score = 0; Set(); if (mode == Mode.Demo) card = 0; }
    void Set()
    {
        foes.Clear(); shells.Clear(); bits.Clear(); System.Array.Clear(map, 0, map.Length); left = 10 + stage * 2 + (mod == 1 ? 4 : 0); lose = win_ = stop = wall = 0; item = 0; cake = true; next = .6f; card = 1.5f; int kind = rnd.Next(3);
        // 좌우가 똑같은 판. 두 칸(16점)씩 채움
        for (int a = 0; a < 7; a++) for (int b = 1; b < 10; b++) { if (b > 8 && a > 4) continue; int v = kind == 0 ? (a % 2 == 1 ? 1 : 0) : kind == 1 ? (b % 2 == 0 && Odds(.75f) ? 1 : Odds(.12f) ? 1 : 0) : Odds(.46f) ? 1 : 0; if (v == 1 && Odds(.10f + stage * .02f)) v = 2; else if (v == 0 && Odds(.10f)) v = 4; else if (v == 0 && b > 2 && b < 7 && a > 0 && Odds(.06f)) v = 3; if (kind == 0 && b == 5) v = 0; Put_(a, b, v); Put_(12 - a, b, v); }
        Put_(6, 3, 1); Put_(6, 7, 2); Put_(5, 7, 1); Put_(7, 7, 1); for (int a = 11; a < 15; a++) for (int b = 19; b < 22; b++) if (a == 11 || a == 14 || b == 19) map[a, b] = 1; for (int a = 12; a < 14; a++) for (int b = 20; b < 22; b++) map[a, b] = 0; foreach (int a in new[] { 0, 12, 24 }) for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) map[a + i, j] = 0; for (int i = 8; i < 11; i++) for (int j = 20; j < 22; j++) map[i, j] = 0; Me();
    }
    void Put_(int a, int b, int v) { for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) map[a * 2 + i, b * 2 + j] = v; }
    void Me() { me = new Tank { x = 9 * S, y = 21 * S, dir = 0, spawn = .8f, shield = 3.5f }; }
    bool Free(Tank k, float x, float y) { if (x < 8 || y < 8 || x > N * S - 8 || y > M * S - 8) return false; for (int a = (int)((x - 6.5f) / S); a <= (int)((x + 6.4f) / S); a++) for (int b = (int)((y - 6.5f) / S); b <= (int)((y + 6.4f) / S); b++) { int v = map[Mathf.Clamp(a, 0, N - 1), Mathf.Clamp(b, 0, M - 1)]; if (v > 0 && v < 4) return false; } if (cake && Mathf.Abs(x - 13 * S) < 14 && y > 20 * S - 6) return false; foreach (var o in foes) if (o != k && o.spawn <= 0 && Mathf.Abs(o.x - x) < 14 && Mathf.Abs(o.y - y) < 14 && (Mathf.Abs(o.x - x) + Mathf.Abs(o.y - y) < Mathf.Abs(o.x - k.x) + Mathf.Abs(o.y - k.y))) return false; return k == me || me.spawn > 0 || Mathf.Abs(me.x - x) > 14 || Mathf.Abs(me.y - y) > 14 || Mathf.Abs(me.x - x) + Mathf.Abs(me.y - y) >= Mathf.Abs(me.x - k.x) + Mathf.Abs(me.y - k.y); }
    // 방향을 바꿀 땐 반 칸 줄에 맞춰 줘서 좁은 길에도 쏙 들어감
    bool Drive(Tank k, int d, float v, float dt) { if (k.dir != d) { if ((d & 1) != (k.dir & 1)) { if ((d & 1) == 0) k.x = Mathf.Round(k.x / S) * S; else k.y = Mathf.Round(k.y / S) * S; } k.dir = d; } float nx = k.x + Dx[d] * v * dt, ny = k.y + Dy[d] * v * dt; k.step += v * dt; if (!Free(k, nx, ny)) return false; k.x = nx; k.y = ny; return true; }
    void Fire(Tank k, float v, bool big) { shells.Add(new Shell { x = k.x + Dx[k.dir] * 8, y = k.y + Dy[k.dir] * 8, dir = k.dir, mine = k == me, by = k, v = v, big = big }); if (k == me) bip(700, 260, .07f, .2f); else bip(300, 180, .05f, .05f); }

    protected override void Run(float dt, In i)
    {
        Bits(dt); if (card > 0) { card -= dt; return; } stop -= dt; if (wall > 0 && (wall -= dt) <= 0) Fort(1); if (lose > 0) { lose += dt; if (lose > 2) { End(false); return; } i = new In(); } if (win_ > 0 && lose <= 0) { win_ += dt; if (win_ > 1.8f) { stage++; if (stage > 5) { score += 10000; End(true); return; } Set(); return; } }
        // 나
        if (me.spawn > 0) me.spawn -= dt; else if (lose <= 0)
        {
            me.shield -= dt; me.wait -= dt; var m = i.move; int d = Mathf.Abs(m.x) > Mathf.Abs(m.y) ? m.x > .3f ? 1 : m.x < -.3f ? 3 : -1 : m.y > .3f ? 0 : m.y < -.3f ? 2 : -1; if (d >= 0) { Drive(me, d, 52, dt); if ((eng -= dt) < 0) { eng = .09f; bip(70, 74, .06f, .05f); } }
            int max = star >= 2 ? 2 : 1; if ((i.ad || i.a) && me.wait <= 0 && shells.FindAll(s => s.mine).Count < max) { Fire(me, star >= 1 ? 210 : 150, star >= 3); me.wait = i.ad ? .10f : .24f; }
            if (item > 0 && Mathf.Abs(me.x - ix) < 13 && Mathf.Abs(me.y - iy) < 13) { score += 500; Pop(OX + ix, OY + iy - 8, 500); bip(500, 1400, .3f, .28f); feel("좋음"); if (item == 1) star = Mathf.Min(3, star + 1); else if (item == 2) stop = 7; else if (item == 3) { Fort(2); wall = 14; } else if (item == 4) { foreach (var f in new List<Tank>(foes)) if (f.spawn <= 0) Boom(f, false); } else { lives++; Pop(OX + ix, OY + iy - 18, "lifeup"); } item = 0; }
        }
        if (item > 0 && (it -= dt) < 0) item = 0;
        // 개미 탱크. 셋씩, 판이 갈수록 넷
        if ((next -= dt) < 0 && left > 0 && foes.Count < (stage > 2 ? 4 : 3) && lose <= 0) { next = 2.4f - stage * .2f; left--; int k = Odds(.24f) ? 1 : Odds(.12f + stage * .05f) ? 2 : 0; foes.Add(new Tank { x = new[] { 1, 13, 25 }[rnd.Next(3)] * S, y = 8, dir = 2, spawn = 1, kind = k, hp = k == 2 ? 3 : 1, gift = left % 4 == 2, think = 0 }); }
        foreach (var f in foes)
        {
            if (f.spawn > 0) { f.spawn -= dt; continue; } if (stop > 0) continue; f.wait -= dt; f.think -= dt; if (!Drive(f, f.dir, (f.kind == 1 ? 54 : f.kind == 2 ? 26 : 32) + stage, dt) || f.think < 0) { f.think = R(.5f, 1.8f); float cx = 13 * S - f.x, cy = 21 * S - f.y; float z = R(0, 1); float to = .10f + stage * .07f; int d = z < to ? (Mathf.Abs(cy) > Mathf.Abs(cx) ? 2 : cx > 0 ? 1 : 3) : z < to + .20f ? (Mathf.Abs(me.x - f.x) > Mathf.Abs(me.y - f.y) ? me.x > f.x ? 1 : 3 : me.y > f.y ? 2 : 0) : rnd.Next(4); if (d != f.dir) { if ((d & 1) != (f.dir & 1)) { if ((d & 1) == 0) f.x = Mathf.Round(f.x / S) * S; else f.y = Mathf.Round(f.y / S) * S; } f.dir = d; } }
            if (f.wait < 0 && !shells.Exists(s => s.by == f)) { f.wait = R(.9f, 2.4f) - stage * .12f; Fire(f, f.kind == 1 ? 130 : 105, false); }
        }
        foreach (var s in shells)
        {
            for (int q = 0; q < 2 && !s.dead; q++)
            {
                s.x += Dx[s.dir] * s.v * dt / 2; s.y += Dy[s.dir] * s.v * dt / 2; if (s.x < 2 || s.y < 2 || s.x > N * S - 2 || s.y > M * S - 2) { s.dead = true; Burst(OX + s.x, OY + s.y, 4, Wh, 40); if (s.mine) bip(140, 90, .04f, .12f); break; }
                bool hit = false; for (int k = -1; k <= 1; k++) { int a = (int)((s.x + (Dx[s.dir] == 0 ? k * 5 : 0)) / S), b = (int)((s.y + (Dy[s.dir] == 0 ? k * 5 : 0)) / S); if (a < 0 || b < 0 || a >= N || b >= M) continue; int v = map[a, b]; if (v == 1 || v == 2) { hit = true; if (v == 1 || s.big) { map[a, b] = 0; if (s.big) { int a2 = a + Dx[s.dir], b2 = b + Dy[s.dir]; if (a2 >= 0 && b2 >= 0 && a2 < N && b2 < M && map[a2, b2] == 1) map[a2, b2] = 0; } Burst(OX + a * S + 4, OY + b * S + 4, 4, v == 1 ? C(210, 110, 60) : C(200, 210, 224), 50); } } } if (hit) { s.dead = true; if (s.mine) bip(180, 70, .07f, .2f); break; }
                if (cake && Mathf.Abs(s.x - 13 * S) < 8 && s.y > 20 * S) { cake = false; s.dead = true; lose = .01f; shake = .5f; for (int k = 0; k < 3; k++) Burst(OX + 13 * S, OY + 21 * S, 16, k == 0 ? Wh : k == 1 ? C(255, 150, 190) : Rd, 110); bip(300, 40, 1, .4f); feel("아야"); break; }
                if (s.mine) { foreach (var f in foes) if (f.spawn <= 0 && Mathf.Abs(f.x - s.x) < 8 && Mathf.Abs(f.y - s.y) < 8) { s.dead = true; if (--f.hp > 0) { bip(900, 700, .08f, .2f); Burst(OX + s.x, OY + s.y, 5, Wh, 50); } else Boom(f, true); break; } }
                else if (me.spawn <= 0 && lose <= 0 && Mathf.Abs(me.x - s.x) < 8 && Mathf.Abs(me.y - s.y) < 8) { s.dead = true; if (me.shield > 0) bip(1200, 1100, .05f, .1f); else { Burst(OX + me.x, OY + me.y, 26, C(255, 190, 80), 110); shake = .25f; bip(200, 40, .5f, .38f); feel("아야"); star = mod == 2 ? 3 : 0; if (--lives < 0) lose = .01f; Me(); if (lives < 0) me.spawn = 99; } }
            }
            if (!s.dead) foreach (var o in shells) if (!o.dead && o.mine != s.mine && Mathf.Abs(o.x - s.x) < 5 && Mathf.Abs(o.y - s.y) < 5) { o.dead = s.dead = true; Burst(OX + s.x, OY + s.y, 6, Y_, 50); bip(1000, 500, .05f, .15f); }
        }
        shells.RemoveAll(s => s.dead); foes.RemoveAll(f => f.hp <= 0); if (left == 0 && foes.Count == 0 && win_ == 0 && lose == 0) { win_ = .01f; score += 1000; foreach (var h in new[] { 784f, 988, 1175 }) bip(h, h, .4f, .2f); feel("좋음"); }
    }
    float eng; void Fort(int v) { for (int a = 11; a < 15; a++) for (int b = 19; b < 22; b++) if (a == 11 || a == 14 || b == 19) map[a, b] = v; }
    void Boom(Tank f, bool pts) { f.hp = 0; int n = f.kind == 0 ? 100 : f.kind == 1 ? 200 : 400; if (pts) { score += n; Pop(OX + f.x, OY + f.y - 6, n); } Burst(OX + f.x, OY + f.y, 20, C(255, 180, 70), 90); Burst(OX + f.x, OY + f.y, 8, C(60, 40, 40), 60); bip(160, 45, .28f, .3f); shake = .08f; if (f.gift && item == 0) { item = 1 + rnd.Next(5); it = 11; int go = 0; do { ix = R(16, N * S - 16); iy = R(24, M * S - 30); } while (go++ < 20 && !Free(me, Mathf.Round(ix / S) * S, Mathf.Round(iy / S) * S)); ix = Mathf.Round(ix / S) * S; iy = Mathf.Round(iy / S) * S; } }
    // 혼자 둘 때. 케이크에 제일 가까운 놈부터, 같은 줄에 서서 쏨. 케이크 쪽으로는 안 쏨
    int go_ = 0; float goT; bool Bare(float x, float y, float x2, float y2) { float n = Mathf.Max(Mathf.Abs(x2 - x), Mathf.Abs(y2 - y)); for (float s = 0; s < n; s += 4) { int a = (int)((x + (x2 - x) * s / n) / S), b = (int)((y + (y2 - y) * s / n) / S); if (a >= 0 && b >= 0 && a < N && b < M && map[a, b] == 2) return false; } return true; }
    protected override In Auto()
    {
        var i = new In(); if (me == null || card > 0 || me.spawn > 0) return i; goT -= .017f; foreach (var s in shells) if (!s.mine) { float dx = me.x - s.x, dy = me.y - s.y; bool v = Dx[s.dir] == 0; if ((v ? Mathf.Abs(dx) < 7 && dy * Dy[s.dir] > 0 && dy * Dy[s.dir] < 60 : Mathf.Abs(dy) < 7 && dx * Dx[s.dir] > 0 && dx * Dx[s.dir] < 60)) { go_ = (s.dir + 2) % 4; i.move = new Vector2(Dx[go_], -Dy[go_]); i.ad = true; return i; } }
        Tank best = null; float bd = 1e9f; foreach (var f in foes) if (f.spawn <= 0) { float d = (Mathf.Abs(f.x - 13 * S) + Mathf.Abs(f.y - 21 * S)) * 1.4f + Mathf.Abs(f.x - me.x) + Mathf.Abs(f.y - me.y); if (d < bd) { bd = d; best = f; } } int dir = go_; bool aim = false;
        if (best != null) { float dx = best.x - me.x, dy = best.y - me.y; if (Mathf.Abs(dx) < 6 && Bare(me.x, me.y, best.x, best.y)) { dir = dy > 0 ? 2 : 0; aim = true; } else if (Mathf.Abs(dy) < 6 && Bare(me.x, me.y, best.x, best.y)) { dir = dx > 0 ? 1 : 3; aim = true; } else if (goT < 0 || Stuck()) { goT = R(.3f, .8f); dir = Odds(.62f) == Mathf.Abs(dx) < Mathf.Abs(dy) ? dx > 0 ? 1 : 3 : dy > 0 ? 2 : 0; if (Stuck() && Odds(.5f)) dir = rnd.Next(4); } }
        else if (item > 0) dir = Mathf.Abs(ix - me.x) > 6 ? ix > me.x ? 1 : 3 : iy > me.y ? 2 : 0; else if (goT < 0) { goT = .8f; dir = me.y < 17 * S ? 2 : me.x < 7 * S ? 1 : me.x > 19 * S ? 3 : 0; }
        bool Danger(int q) => q == 2 && Mathf.Abs(me.x - 13 * S) < 22 || q == 1 && me.x < 13 * S && me.y > 17.5f * S || q == 3 && me.x > 13 * S && me.y > 17.5f * S; bool shoot = !Danger(dir) || aim && dir == 2 && best.y < 17 * S || aim && dir != 2 && Mathf.Abs(best.x - me.x) < Mathf.Abs(13 * S - me.x) - 12; if (Danger(dir) && !aim && me.y > 18 * S) dir = 0; go_ = dir; i.move = new Vector2(Dx[dir], -Dy[dir]); i.ad = shoot && (aim || Stuck() || Odds(.03f)); return i;
    }
    float sx, sy; int stay; bool Stuck() { if (Mathf.Abs(me.x - sx) + Mathf.Abs(me.y - sy) < .3f) stay++; else stay = 0; sx = me.x; sy = me.y; return stay > 8; }

    // ── 그림 ──
    void Draw(Tank k, bool mine)
    {
        float X = OX + k.x, Y = OY + k.y; if (k.spawn > 0) { if (k.spawn > 50) return; float r = 3 + Mathf.PingPong(t * 24, 6); Fill(X - r, Y - 1, r * 2, 2, Wh); Fill(X - 1, Y - r, 2, r * 2, Wh); return; } Color32 c = mine ? C(240, 196, 70) : k.kind == 0 ? C(200, 90, 76) : k.kind == 1 ? C(110, 170, 220) : k.hp == 3 ? C(90, 150, 90) : k.hp == 2 ? C(170, 170, 90) : C(190, 190, 200); if (!mine && k.gift && t % .3f < .15f) c = C(255, 120, 200); var dk = Mix(c, Bk, .5f); var lt = Mix(c, Wh, .45f); bool h = (k.dir & 1) == 1; int st = (int)k.step & 3;
        for (int q = -1; q <= 1; q += 2) for (int j = -7; j < 7; j++) { var o = ((j + st) & 3) < 2 ? Bk : dk; if (h) Fill(X + j, Y + (q < 0 ? -7 : 4), 1, 3, o); else Fill(X + (q < 0 ? -7 : 4), Y + j, 3, 1, o); } if (h) Fill(X - 6, Y - 4, 12, 8, c); else Fill(X - 4, Y - 6, 8, 12, c); Disc(X - .5f, Y - .5f, 3.4f, lt); Disc(X - .5f, Y - .5f, 2, c); Line(X - .5f + Dx[k.dir] * 3, Y - .5f + Dy[k.dir] * 3, X - .5f + Dx[k.dir] * 8, Y - .5f + Dy[k.dir] * 8, 1, lt);
        if (!mine) { float bx = X - Dx[k.dir] * 4, by = Y - Dy[k.dir] * 4; foreach (int s in new[] { -1, 1 }) Line(bx, by, bx - Dx[k.dir] * 4 + (h ? 0 : s * 3), by - Dy[k.dir] * 4 + (h ? s * 3 : 0), .5f, Bk); } if (mine && k.shield > 0 && t % .12f < .06f) Frame(X - 9, Y - 9, 18, 18, Wh);
    }
    protected override void Paint()
    {
        if (card > 0 && mode != Mode.Demo) { Fill(0, 0, W, H, C(110, 116, 126)); Num(stage, 108, 84, Bk, 0, 2); Put("panr", 132, 88, Bk); return; } int s = shake > 0 ? rnd.Next(-2, 3) : 0; Fill(0, 0, W, H, C(110, 116, 126)); Fill(OX, OY, N * S, M * S, C(20, 18, 24));
        for (int a = 0; a < N; a++) for (int b = 0; b < M; b++) { int v = map[a, b], X = OX + a * S + s, Y = OY + b * S; if (v == 1) { Fill(X, Y, S, S, C(100, 48, 30)); Fill(X, Y, S - 1, 3, C(204, 100, 56)); Fill(X + ((b & 1) == 0 ? 3 : 0), Y, 1, 3, C(100, 48, 30)); Fill(X, Y + 4, S - 1, 3, C(186, 86, 48)); Fill(X + ((b & 1) == 0 ? 0 : 5), Y + 4, 1, 3, C(100, 48, 30)); } else if (v == 2) { Fill(X, Y, S, S, C(150, 158, 170)); Fill(X + 1, Y + 1, S - 3, S - 3, C(226, 232, 240)); Fill(X + 3, Y + 3, 3, 3, C(180, 188, 200)); } else if (v == 3) { Fill(X, Y, S, S, C(40, 90, 200)); int w = (int)(t * 4 + a + b) & 3; Fill(X + w, Y + 2, 3, 1, C(130, 180, 250)); Fill(X + 7 - w, Y + 6, 2, 1, C(130, 180, 250)); } }
        { float X = OX + 13 * S, Y = OY + 21 * S; if (cake) { Fill(X - 7, Y - 1, 14, 8, C(246, 214, 160)); Fill(X - 7, Y + 2, 14, 1, C(255, 130, 170)); Fill(X - 7, Y - 3, 14, 3, Wh); for (int k = 0; k < 3; k++) Fill(X - 6 + k * 5, Y, 2, 1 + k % 2, Wh); Disc(X, Y - 5, 2, Rd); Dot((int)X, (int)Y - 8, C(80, 170, 80)); } else { Fill(X - 7, Y + 3, 14, 4, C(200, 160, 110)); Fill(X - 4, Y + 1, 6, 2, Wh); Disc(X + 5, Y + 4, 2, Rd); } }
        if (me != null && lose <= 0 || me != null && cake == false) Draw(me, true); foreach (var f in foes) Draw(f, false); foreach (var q in shells) { Fill(OX + q.x - 1, OY + q.y - 1, 3, 3, q.big ? Y_ : Wh); } for (int a = 0; a < N; a++) for (int b = 0; b < M; b++) if (map[a, b] == 4) { int X = OX + a * S + s, Y = OY + b * S; Fill(X, Y, S, S, C(46, 120, 52)); for (int k = 0; k < 5; k++) Fill(X + (k * 3 + a * 2) % 8, Y + (k * 5 + b * 3) % 8, 2, 1, k % 2 == 0 ? C(110, 190, 80) : C(24, 80, 36)); }
        if (item > 0 && (it > 3 || t % .3f < .18f)) { float X = OX + ix, Y = OY + iy; Fill(X - 8, Y - 8, 16, 16, C(40, 60, 130)); Frame(X - 8, Y - 8, 16, 16, Wh); if (item == 1) { for (int k = 0; k < 5; k++) { float a = k * 1.2566f - 1.5708f; Line(X, Y, X + Mathf.Cos(a) * 5, Y + Mathf.Sin(a) * 5, 1.2f, Y_); } } else if (item == 2) { Disc(X, Y, 5, Wh); Line(X, Y, X, Y - 4, .5f, Bk); Line(X, Y, X + 3, Y, .5f, Bk); } else if (item == 3) { Line(X - 4, Y + 4, X + 2, Y - 2, 1, C(170, 110, 60)); Disc(X + 3, Y - 3, 2.4f, C(210, 216, 226)); } else if (item == 4) { Disc(X, Y + 1, 4, Bk); Line(X + 2, Y - 3, X + 5, Y - 6, .5f, Y_); Dot((int)X + 5, (int)Y - 6, Rd); } else { Fill(X - 4, Y - 1, 8, 5, Y_); Line(X, Y, X, Y - 5, 1, Y_); } }
        DrawBits(); if (!cake && lose > .4f) Mid("cakeno", 84); int SX = OX + N * S + 6; for (int k = 0; k < left; k++) { int X = SX + k % 3 * 10, Y = OY + 4 + k / 3 * 9; Disc(X + 3, Y + 3, 2.4f, C(60, 30, 30)); Fill(X, Y + 1, 1, 5, Bk); Fill(X + 6, Y + 1, 1, 5, Bk); } Fill(SX, 106, 12, 8, C(240, 196, 70)); Num(Mathf.Max(0, lives), SX + 18, 104, Bk); Num(stage, SX, 126, Bk); Put("panr", SX + 12, 126, Bk); for (int k = 0; k < 3; k++) Disc(SX + 4 + k * 10, 150, 3, k < star ? Y_ : C(80, 86, 96)); if (mode != Mode.Demo) Num(score, SX - 2, 166, Bk, 0);
    }
}
