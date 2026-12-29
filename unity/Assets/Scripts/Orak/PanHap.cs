using UnityEngine;

// 「999 합본」. 게임이 999개라더니 열어 보면 네 개를 이름만 바꿔 놓은 팩. 고르면 open에 적히고, 켜는 건 ChJip의 게임기
public class PanHap : Pan
{
    public PanHap(int s) : base(s) { } public override int Title => 14; protected override string Coin => "press"; public override string[] Keys => new[] { "W S", "고르기", "Space", "시작" }; int at, top; float rep; public int At => at; public string open; public int openMod; static readonly string[] Kinds = { "콩콩", "서커스", "탱크", "오리" };
    protected override int[] Tune => t1; protected override float Beat => .17f; static readonly int[] t1 = { 60, 0, 67, 0, 64, 0, 67, 0, 62, 0, 69, 0, 65, 0, 69, 0 };
    protected override void Reset() { open = null; rep = 0; }
    protected override void Run(float dt, In i)
    {
        rep -= dt; int d = i.move.y > .4f ? -1 : i.move.y < -.4f ? 1 : i.move.x > .4f ? 8 : i.move.x < -.4f ? -8 : 0; if (d == 0) rep = 0; else if (rep <= 0) { rep = Mathf.Abs(d) > 1 ? .3f : .16f; at = (int)Mathf.Repeat(at + d, 999); bip(900, 900, .03f, .15f); } if (at < top) top = at; if (at > top + 7) top = at - 7; if (i.ad && mode == Mode.Play) { bip(700, 1400, .15f, .25f); open = Kinds[at % 4]; openMod = at / 4 % 4; }
    }
    float goT; protected override In Auto() { var i = new In(); goT += .017f; if (goT > .5f) { i.move.y = -1; if (goT > .52f) goT = 0; } if (mode == Mode.Play && t > 2 && Odds(.02f)) i.ad = true; return i; }
    protected override void Paint()
    {
        Fill(0, 0, W, H, C(16, 16, 70)); for (int k = 0; k < 40; k++) Dot((k * 67 + (int)(t * (6 + k % 5 * 4))) % W, k * 41 % H, k % 3 == 0 ? Y_ : C(150, 170, 255)); Mid("t14", 8); Frame(20, 50, 216, 124, C(90, 120, 250)); Frame(22, 52, 212, 120, C(90, 120, 250));
        for (int k = 0; k < 8; k++) { int n = top + k; if (n >= 999) break; int y = 57 + k * 14; if (n == at) { Fill(24, y - 1, 208, 13, C(60, 80, 200)); if (Mathf.Repeat(t, .5f) < .32f) Put("pick", 194, y, Y_); } Num(n + 1, 30, y + 1, n == at ? Y_ : C(170, 190, 255), 3); Put("h" + n % 16, 62, y, n == at ? Y_ : Wh); }
    }
}
