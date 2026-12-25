using System.Collections.Generic;
using UnityEngine;

// 학종이 따먹기 규칙이랑 판정. 화면은 모름. 들어오는 건 (어떻게, 어디서, 몇 초 모아서)뿐이고 씨앗이 같으면 결과도 같음
// 반듯하게 쌓아 놓고 번갈아 손뼉 바람을 넣음. 뒤집혀서 흰 면이 나온 건 친 사람 것. 남은 건 다시 쌓음
public class HakRule
{
    public class Sheet { public int id, print; public Vector2 at; public float yaw; }
    // 한 장이 어떻게 날아갔는지. half는 반 바퀴를 몇 번 돌았는지(홀수면 뒤집힘)
    public class Move { public int id, half, level; public Vector2 from, to; public float yaw0, yaw1, high, sec, wait, axis, sway; public bool won => half % 2 == 1; public bool off; }
    public class Blow { public List<Move> moves = new List<Move>(); public int won, off; public float power, fit, q; public int way; }

    public const float Half = .025f, Desk = .27f, DeskZ = .17f, Thick = .00042f; public const int Bet = 6;      // 한 장이 5cm. 책상은 가로 54, 세로 34 안쪽
    public readonly List<Sheet> pile = new List<Sheet>(); public readonly int[] got = new int[2]; public int turn, blows, ender; public int Winner => got[0] != got[1] ? got[0] > got[1] ? 0 : 1 : ender;      // 똑같으면 마지막 장 넘긴 사람
     public float lift; uint seed;      // lift는 쌓인 종이가 살짝 휘어 들뜬 쪽(도)
    public HakRule(uint seed) { this.seed = seed == 0 ? 1 : seed; }
    float Rnd() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed & 0xffffff) / 16777216f; }
    float Rnd(float a, float b) => a + (b - a) * Rnd();

    public void Stack(IEnumerable<int> prints) { pile.Clear(); int k = 0; foreach (int p in prints) pile.Add(new Sheet { id = k++, print = p, yaw = Rnd(-4, 4), at = new Vector2(Rnd(-.0012f, .0012f), Rnd(-.0012f, .0012f)) }); lift = (int)(Rnd() * 3.99f) * 90; }
    public static Vector2 Dir(float deg) => new Vector2(Mathf.Sin(deg * Mathf.Deg2Rad), Mathf.Cos(deg * Mathf.Deg2Rad));
    // 바람은 들뜬 쪽 바로 옆에서 넣어야 밑으로 들어감. 책상 치기는 멀어도 되는 대신 덜 셈
    public Vector2 Best(int way) => Dir(lift) * (way == 0 ? .046f : .070f);
    public float Fit(Vector2 aim, int way) { float d = (aim - Best(way)).magnitude, s = way == 0 ? .027f : .046f; float f = Mathf.Exp(-(d / s) * (d / s)); return aim.magnitude < .026f ? f * .4f : f; }
    public static float Power(float sec) => Rule.Power(sec);
    public bool Over => pile.Count == 0;

    // way 0은 손뼉(한두 장을 확실하게), 1은 두 손으로 책상 치기(여러 장이 들썩이지만 도로 눕거나 책상 밖으로 나감)
    public Blow Play(int way, Vector2 aim, float sec)
    {
        var b = new Blow { way = way, power = Power(sec), fit = Fit(aim, way) }; b.q = Mathf.Pow(b.power, 1.2f) * (.14f + .86f * b.fit) + Rnd(-.02f, .02f); blows++; int n = pile.Count; var go = (Vector2.zero - aim).normalized; if (go == Vector2.zero) go = -Dir(lift); float left = way == 0 ? b.q * 2.45f : b.q * 3.1f;
        for (int k = 0; k < n; k++)
        {
            var s = pile[n - 1 - k]; float need = (way == 0 ? 1.00f : .92f) + (way == 0 ? .16f : .07f) * k + (Foil(s.print) ? .16f : 0) + Rnd(-.09f, .09f); bool up = left > need * .55f; if (!up && k > 0 && left < .22f) { b.moves.Add(new Move { id = s.id, level = k, from = s.at, to = s.at + go * Rnd(0, .004f), yaw0 = s.yaw, yaw1 = s.yaw + Rnd(-3, 3), sec = .12f, axis = lift }); continue; }
            float over = left - need; int half = over < 0 ? 0 : over > 1.75f && Rnd() < .35f ? 2 : 1; if (way == 1 && half == 1 && Rnd() < .22f) half = Rnd() < .5f ? 0 : 2; float e = Mathf.Clamp(left, .1f, 2.4f); left -= need * Rnd(.75f, 1.05f);
            var to = s.at + go * (.030f + .055f * e * Rnd(.5f, 1.2f)) + new Vector2(Rnd(-1, 1), Rnd(-1, 1)) * (.018f + .030f * e * (way == 1 ? 1.5f : 1)); if (half == 0) to = s.at + (to - s.at) * .55f; bool off = Mathf.Abs(to.x) > Desk + .01f || Mathf.Abs(to.y) > DeskZ + .01f;
            b.moves.Add(new Move { id = s.id, half = half, level = k, from = s.at, to = to, yaw0 = s.yaw, yaw1 = s.yaw + Rnd(-150, 150) * Mathf.Min(1, e), high = (half == 0 ? .016f + .02f * e : .035f + .050f * e) * Rnd(.8f, 1.25f), sec = (half == 0 ? .26f : .42f + .17f * half) + .13f * e * Rnd(.7f, 1.2f), wait = .012f * k, axis = Mathf.Atan2(go.x, go.y) * Mathf.Rad2Deg + Rnd(-28, 28), sway = Rnd(-1, 1), off = off });
        }
        // 책상 밖으로 나간 건 아무도 못 가짐. 주워서 다시 쌓음
        foreach (var m in b.moves) if (m.off) b.off++; else if (m.won) { b.won++; got[turn]++; ender = turn; pile.RemoveAll(s => s.id == m.id); }
        for (int k = 0; k < pile.Count; k++) { pile[k].at = new Vector2(Rnd(-.0012f, .0012f), Rnd(-.0012f, .0012f)); pile[k].yaw = Rnd(-4, 4); } lift = Mathf.Repeat(lift + 90 * (1 + (int)(Rnd() * 2.99f)), 360); turn = 1 - turn; return b;      // 넘겨도 못 넘겨도 한 번씩 돌아가며
    }
    public static bool Foil(int print) => print == 3 || print == 11 || print == 15;      // 은박은 뻣뻣하고 무거움
}
