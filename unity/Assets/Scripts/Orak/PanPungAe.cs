using UnityEngine;

// 물풍선 하는 애. 옆에서 시키는 말을 듣는 법이 애마다 다름. 화면이랑 떼어 둠
// 덕배: 조금 늦게 들음. 너무 떠들면 안 들음. 현우: 왜냐고 묻고, 한 번 더 말해야 감. 설명하느라 서 있음. 동수: 시키는 대로만 함. 보라: 거꾸로 감
public class PungAe
{
    public enum Who { Deok, Hyun, Dong, Bora, Hyeong } public enum Cmd { None, Go, Put, Pin }
    public readonly PanPung g; public readonly Who who; readonly System.Random rnd; public string say; public int blame, heard; public float deaf, talk;      // say 이번에 할 말(묶음 이름). 밖에서 읽고 비움. blame 내 말 듣다가 물에 갇힌 수
    float tm, panic, walk, wait, next = 5, askT, putT, fault, stuck, idle, oh; Vector2 dir, was, jit; Cmd cmd, asked; Vector2 cmdD, askedD; bool hot, caught, pin, flee; int loud; float loudT;
    public PungAe(PanPung g, Who who, int seed) { this.g = g; this.who = who; rnd = new System.Random(seed); next = R(3.5f, 6); }
    float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); void Say(string s) { if (say == null) say = s; }
    float Skill => who switch { Who.Deok => .30f, Who.Hyun => .45f, Who.Bora => .62f, Who.Hyeong => 1, _ => 0 };

    // 옆에서 소리침
    public void Hear(Cmd c, Vector2 d = default)
    {
        heard++; loud++; loudT = 2.6f; if (deaf > 0) return;
        switch (who)
        {
            case Who.Deok: if (loud > 6) { deaf = R(1.6f, 2.2f); cmd = Cmd.None; walk = 0; Say("삐짐"); return; } Take(c, d, .24f); if (heard % 3 == 1) Say("알아"); break;
            case Who.Hyun: if (askT > 0 && asked == c && (c != Cmd.Go || askedD == d)) { askT = 0; talk = 0; Take(c, d, .08f); if (c == Cmd.Pin) Say("바늘 씀"); return; } asked = c; askedD = d; askT = 2.2f; walk = 0; if (talk < .7f) talk = .7f; Say(c == Cmd.Pin ? "바늘 아낌" : c == Cmd.Put ? "여기를 왜" : "왜"); break;
            case Who.Dong: Take(c, d, .22f); break;
            case Who.Bora: if (c == Cmd.Go) Take(c, -d, .05f); else if (c == Cmd.Put) putT = 2.4f; else { pin = false; wait = 0; oh = Mathf.Max(oh, 1.5f); } if (heard % 2 == 1) Say(c == Cmd.Pin ? "쓸 거야" : "시끄러"); break;
        }
    }
    void Take(Cmd c, Vector2 d, float late) { cmd = c; cmdD = d; wait = late; }

    public Pan.In Step(float dt)
    {
        tm += dt; panic -= dt; talk -= dt; askT -= dt; putT -= dt; deaf -= dt; fault -= dt; oh -= dt; if ((loudT -= dt) < 0) loud = 0; var i = new Pan.In(); if (who == Who.Hyeong) return g.Mind(1, dt); bool put = false;
        if (cmd != Cmd.None && (wait -= dt) <= 0) { if (cmd == Cmd.Go) { dir = cmdD; walk = who == Who.Dong ? 9 : who == Who.Bora ? .75f : 1.1f; g.Forget(); panic = 0; stuck = 0; flee = g.Hot < 9; if (!flee && who == Who.Deok) walk = .55f; if (who != Who.Dong || g.Hot < 9) fault = walk > 2 ? 1.4f : walk + .5f; } else if (cmd == Cmd.Put) put = true; else pin = true; cmd = Cmd.None; }
        if (g.Trapped)
        {
            if (!caught) { caught = true; if (fault > 0) { blame++; Say("너 때문"); } else Say("갇힘"); oh = who == Who.Deok ? R(3.4f, 4.6f) : who == Who.Bora ? R(1.4f, 2.4f) : 9; walk = 0; } if (g.Needle && (pin || oh <= 0)) { i.bd = true; pin = false; caught = false; panic = 0; Say("나옴"); } return i;
        }
        caught = false; pin = false; float h = g.Hot; bool now = h < 9; if (now && !hot) { panic = who == Who.Deok ? R(1.5f, 2.7f) : who == Who.Bora ? R(.9f, 1.9f) : who == Who.Hyun ? R(.2f, 1.0f) : 9; if (walk <= 0 && who != Who.Hyun) Say("어디로"); } hot = now;
        if (walk > 0)
        {
            walk -= dt; i.move = dir; stuck = (g.Pos - was).sqrMagnitude < dt * dt * 90 ? stuck + dt : 0; was = g.Pos; if (stuck > .14f) walk = 0; if (flee && !now && who != Who.Dong && g.Mid) walk = 0; if (put) i.ad = true; return i;
        }
        if (put) { i.ad = true; return i; } was = g.Pos;
        if (who == Who.Dong) { if (now) { if ((idle += dt) > 1.1f) { idle = 0; Say("어디로"); } } else if ((idle += dt) > 4.5f) { idle = 0; Say("뭐 해"); } return i; }
        if (who == Who.Hyun) { if (talk > 0) return i; if ((next -= dt) < 0) { next = R(4.5f, 7); talk = R(2.0f, 3.0f); Say("설명"); return i; } }
        if (now && panic > 0) { if (Mathf.Repeat(tm, .26f) < dt) jit = jit == Vector2.right ? Vector2.left : Vector2.right; i.move = jit; return i; }
        i = g.Mind(Skill, dt); if (putT > 0) i.ad = false; return i;
    }
}
