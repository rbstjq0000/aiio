using UnityEngine;

// 피시방 바탕화면. 그림을 두 번 누르면 켜짐. 시간이 다 되면 잠김
public class PanBa : Pan
{
    public PanBa(int s) : base(s) { } public override int Title => 4; public override string[] Keys => new[] { "마우스", "두 번 눌러서 켜기" }; protected override int[] Tune => null; public override bool Mouse => true;
    public static readonly string[] Kinds = { "풍덩", "대포", "전선", "퀴즈", "옛골", "특공" }; public string open; public float left = 1800; public bool locked; int pick = -1, load = -1; float loadT, twice, msg = 6; int msgN; Vector2 m = new Vector2(128, 90); public static int next;
    protected override void Reset() { open = null; load = pick = -1; loadT = 0; } protected override In Auto() => default;
    Vector2 Spot(int i) => i < 6 ? new Vector2(76 + i % 3 * 62, 34 + i / 3 * 56) : new Vector2(22, 22 + (i - 6) * 44);
    public In Hand() { var i = new In { m = m }; if (load >= 0) return i; var to = Spot(next % 6); i.m = Vector2.MoveTowards(m, to, 4); if ((m - to).magnitude < 1 && Mathf.Repeat(t, .25f) < .02f) i.cl = true; return i; }
    protected override void Run(float dt, In i)
    {
        if (locked) return; if (mode == Mode.Demo) return; m = i.m; msg -= dt; twice -= dt; if (msg < -4) { msg = R(14, 26); msgN = rnd.Next(3); bip(1100, 1500, .12f, .1f); }
        if (load >= 0) { if ((loadT += dt) > .9f && open == null) open = Kinds[load]; return; }
        if (i.move.sqrMagnitude > .3f) { if (twice < 0) { int p = pick < 0 ? 0 : pick; p = Mathf.Clamp(p + Mathf.RoundToInt(i.move.x) - Mathf.RoundToInt(i.move.y) * 3, 0, 5); pick = p; twice = .2f; } } if (i.ad && !i.cl && pick >= 0 && pick < 6) { load = pick; bip(700, 900, .06f, .15f); }
        if (i.cl) { int hit = -1; for (int k = 0; k < 8; k++) { var s = Spot(k); if (Mathf.Abs(m.x - s.x) < 22 && m.y > s.y - 15 && m.y < s.y + 30) hit = k; } bip(1800, 1600, .015f, .12f); if (hit >= 0 && hit == pick && twice > 0) { if (hit < 6) load = hit; else bip(300, 300, .1f, .12f); } pick = hit; twice = .5f; }
    }
    void Icon(int k, float x, float y)
    {
        if (k == 0) { Disc(x, y, 11, C(40, 110, 220)); Disc(x, y, 9.5f, C(130, 206, 255)); Disc(x - 3, y - 4, 2.6f, Wh); } else if (k == 1) { Disc(x - 1, y + 4, 8, C(230, 150, 50)); Fill(x - 10, y + 7, 20, 5, C(90, 60, 40)); Line(x, y, x + 9, y - 9, 2, C(150, 80, 30)); } else if (k == 2) { Fill(x - 11, y - 11, 22, 22, C(16, 20, 50)); Disc(x + 2, y + 3, 6, C(90, 120, 210)); Line(x - 9, y + 6, x + 10, y - 4, .5f, C(230, 200, 140)); Dot((int)x - 7, (int)y - 7, Wh); Dot((int)x + 6, (int)y - 8, Wh); }
        else if (k == 3) { Fill(x - 11, y - 10, 11, 20, C(60, 120, 230)); Fill(x, y - 10, 11, 20, C(230, 80, 70)); Disc(x - 5.5f, y, 3.6f, Wh); Disc(x - 5.5f, y, 1.8f, C(60, 120, 230)); Line(x + 3, y - 3, x + 8, y + 3, .9f, Wh); Line(x + 8, y - 3, x + 3, y + 3, .9f, Wh); } else if (k == 4) { Fill(x - 11, y - 11, 22, 22, C(110, 170, 80)); Fill(x - 7, y - 1, 14, 9, C(170, 110, 60)); for (int j = 0; j < 8; j++) Fill(x - 1 - j, y - 9 + j, 2 + j * 2, 1, C(120, 60, 40)); Fill(x - 2, y + 2, 4, 6, C(70, 40, 24)); }
        else if (k == 5) { Disc(x, y, 11, C(40, 46, 34)); Disc(x, y, 9.4f, C(150, 160, 110)); Fill(x - 11, y, 23, 1, Bk); Fill(x, y - 11, 1, 23, Bk); Disc(x, y, 2, Rd); } else if (k == 6) { Fill(x - 9, y - 6, 18, 14, C(240, 210, 110)); Fill(x - 9, y - 9, 8, 4, C(224, 186, 80)); } else { Fill(x - 6, y - 6, 12, 14, C(200, 210, 220)); Fill(x - 8, y - 8, 16, 3, C(160, 170, 184)); }
    }
    static readonly string[] Names = { "i4", "i5", "i6", "i7", "i8", "i9", "mydoc", "bin" };
    protected override void Paint()
    {
        if (locked) { Fill(0, 0, W, H, C(16, 40, 110)); Fill(38, 60, 180, 66, C(214, 210, 200)); Fill(38, 60, 180, 14, C(20, 60, 160)); Mid("lock0", 84, W / 2, Bk); Mid("lock1", 104, W / 2, Bk); return; }
        Grad(0, 122, C(70, 130, 220), C(190, 222, 246)); Disc(196, 30, 9, Wh); Disc(208, 26, 12, Wh); Disc(221, 31, 8, Wh); Disc(120, 15, 5, Wh); Disc(128, 13, 7, Wh); for (int x = 0; x < W; x++) { float h = 128 + 13 * Mathf.Sin(x * .018f + 1.2f); Fill(x, h - 14, 1, H, C(120, 186, 80)); Fill(x, h + 9 + 9 * Mathf.Sin(x * .026f), 1, H, C(92, 164, 60)); }
        for (int k = 0; k < 8; k++) { var s = Spot(k); Icon(k, s.x, s.y); int w = Wide(Names[k]); if (k == pick) Fill(s.x - w / 2 - 2, s.y + 15, w + 4, 14, C(30, 70, 190)); Put(Names[k], (int)s.x - w / 2 + 1, (int)s.y + 17, Bk); Put(Names[k], (int)s.x - w / 2, (int)s.y + 16); }
        Fill(0, 176, W, 16, C(38, 92, 214)); Fill(0, 176, W, 1, C(120, 160, 240)); Fill(0, 177, 40, 15, C(60, 160, 70)); Put("start", 9, 179); int mi = Mathf.FloorToInt(left / 60); Fill(150, 177, 106, 15, C(28, 130, 224)); Put("leftt", 156, 179); Num(mi, 212, 179, mi < 5 ? Y_ : Wh); Put("min", 212 + (mi > 9 ? 18 : 10), 179);
        if (msg < 0 && load < 0) { float up = Mathf.Min(1, Mathf.Min(-msg, msg + 4) * 5); int y = 176 - (int)(34 * up); Fill(140, y, 114, 34, C(246, 240, 210)); Frame(140, y, 114, 34, C(120, 110, 80)); Fill(141, y + 1, 112, 12, C(230, 170, 60)); if (up > .95f) { Put("msgr", 145, y + 2); Put("msg" + msgN, 146, y + 17, Bk); } }
        if (load >= 0) { Fill(68, 70, 120, 44, C(214, 210, 200)); Frame(68, 70, 120, 44, C(90, 90, 90)); Fill(69, 71, 118, 11, C(20, 60, 160)); Put("load", 76, 86, Bk); Fill(76, 100, 104, 8, Wh); for (int k = 0; k < 10 * loadT / .9f; k++) Fill(77 + k * 10.3f, 101, 9, 6, C(20, 60, 160)); } Arrow(m);
    }
}
