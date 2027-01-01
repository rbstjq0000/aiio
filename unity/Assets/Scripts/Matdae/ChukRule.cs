using System.Collections.Generic;
using UnityEngine;

// 손가락 축구 규칙. 검지랑 중지가 두 다리. 책상 위를 걸어 다니며 뭉친 종이공을 차서 지우개 골대에 넣음. 둘이 한꺼번에 움직임
// 화면은 모름. 자리는 미터, x가 덕배 쪽. 0번이 왼쪽(나), 1번이 오른쪽. 옆줄은 30센티 자 둘, 골대 옆은 몽당연필
public class ChukRule
{
    public const float Hx = .150f, Hz = .118f, Gw = .036f, Pr = .010f, R = .0115f, Fr = .0145f, Step = 1 / 240f, Kkeut = .112f, Hwang = .046f;      // Kkeut 손이 갈 수 있는 끝, Hwang 골대 높이
    public const float Walk = .44f, Mol = .30f, Balb = .17f, Ppeot = 1.05f, PpT = .11f, Swim = .42f, Ddakkeum = .34f, Dah = .016f;      // 빠르기: 그냥, 공 몰 때, 밟고 끌 때, 쭉 뻗을 때. Dah는 발 앞 얼마까지 찰 수 있나
    public class Son_ { public Vector2 p, v, to, way; public float pp, swim, eol, nul; public bool balb, was; }      // to 가려는 데, way 보는 쪽, pp 뻗는 중, swim 쉬는 중, eol 얼얼함, nul 차고 나서
    public enum Kind { Cha, Byeok, Gidung, Bal, Ppae, Gol, Ttang, Balb, Ppeot }      // 차기, 자나 연필, 지우개, 발끼리, 공 뺏음, 골, 바닥에 튐, 밟음, 쭉 뻗음
    public struct Ev { public Kind k; public int w; public Vector2 at; public float se; }
    public readonly Son_[] s = { new Son_(), new Son_() }; public Vector2 b, bv; public float bh, bhv, hwi; public int mine = -1, majimak = -1, gol = -1; public float t, gaman, mineT; public readonly List<Ev> evs = new List<Ev>();      // mine 공 가진 사람, majimak 마지막에 만진 사람, gol 넣은 사람
    public readonly int[] chan = new int[2], ppae = new int[2];
    static float Ap(int w) => w == 0 ? 1 : -1;
    void E(Kind k, int w, Vector2 at, float se) => evs.Add(new Ev { k = k, w = w, at = at, se = se });
    // 첫 자리. who가 먼저 참
    public void Lay(int who)
    {
        for (int w = 0; w < 2; w++) { var q = s[w]; q.p = q.to = new Vector2(-Ap(w) * (w == who || who < 0 ? .050f : .085f), 0); q.v = Vector2.zero; q.way = new Vector2(Ap(w), 0); q.pp = q.swim = q.eol = q.nul = 0; q.balb = false; } b = who < 0 ? Vector2.zero : new Vector2(-Ap(who) * .012f, 0); bv = Vector2.zero; bh = bhv = hwi = 0; mine = -1; majimak = who; gol = -1; gaman = 0; evs.Clear();
    }
    public bool Dat(int w, float more = 0) => bh < .022f && (b - s[w].p).magnitude < Fr + R + Dah + more;
    // 차기. way는 마우스가 간 쪽, se는 0~1, ttui면 띄워서, hw는 휘는 만큼
    public bool Cha(int w, Vector2 way, float se, bool ttui, float hw = 0, float more = 0)
    {
        var q = s[w]; if (gol >= 0 || q.eol > 0 || q.nul > 0 || !Dat(w, more)) return false; way = way.sqrMagnitude < .0001f ? (b - q.p).normalized : way.normalized; se = Mathf.Clamp01(se); bv = way * (ttui ? .34f + .14f * se : .34f + .46f * se) + q.v * .12f; bhv = ttui ? .86f + .12f * se : 0; bh = ttui ? .004f : 0; hwi = ttui ? 0 : Mathf.Clamp(hw, -1, 1); q.nul = .22f; q.balb = false; mine = -1; majimak = w; gaman = 0; chan[w]++; E(Kind.Cha, w, b, ttui ? .5f : .3f + .7f * se); return true;
    }
    public bool Ppeotgi(int w, Vector2 way) { var q = s[w]; if (q.pp > 0 || q.swim > 0 || q.eol > 0 || gol >= 0) return false; if (way.sqrMagnitude < .0001f) way = b - q.p; q.way = way.normalized; q.pp = PpT; E(Kind.Ppeot, w, q.p, 1); return true; }

    public void Tick()
    {
        t += Step; gaman += Step; for (int w = 0; w < 2; w++) Geot(w); Bujit(); for (int w = 0; w < 2; w++) Gong(w); Gulleo(); mineT += Step; if (mine >= 0 && (!Dat(mine, .006f) || s[mine].eol > 0)) mine = -1;
    }
    // 남의 판을 받아 그릴 때. 내 손가락만 바로 움직이고 공은 가던 대로
    public void TickNae() { t += Step; Geot(0); if (gol >= 0) { Gulleo(); return; } b += bv * Step; }
    void Geot(int w)
    {
        var q = s[w]; q.swim = Mathf.Max(0, q.swim - Step); q.eol = Mathf.Max(0, q.eol - Step); q.nul = Mathf.Max(0, q.nul - Step); Vector2 want; if (q.pp > 0) { q.pp -= Step; want = q.way * Ppeot; q.v = want; if (q.pp <= 0) { q.swim = Swim; q.v *= .2f; } }
        else { float max = q.eol > 0 ? .10f : q.swim > 0 ? .20f : q.balb && mine == w ? Balb : mine == w ? Mol : Walk; var d = q.to - q.p; want = Vector2.ClampMagnitude(d * 26, max); q.v = Vector2.MoveTowards(q.v, want, Step * (q.eol > 0 ? 2.5f : 9)); if (q.v.magnitude > .05f) q.way = Vector2.Lerp(q.way, q.v.normalized, 1 - Mathf.Exp(-14 * Step)).normalized; }
        q.p += q.v * Step; Gadu(q, w);
    }
    static void Gadu(Son_ q, int w) { float a = Ap(w); q.p.y = Mathf.Clamp(q.p.y, -Hz + Fr, Hz - Fr); q.p.x = a > 0 ? Mathf.Clamp(q.p.x, -Hx + .004f, Kkeut) : Mathf.Clamp(q.p.x, -Kkeut, Hx - .004f); }
    // 발끼리. 쭉 뻗은 쪽이 이기고, 그냥 부딪히면 둘 다 조금 밀림
    void Bujit()
    {
        var d = s[1].p - s[0].p; float m = d.magnitude, gap = 2 * Fr - m; if (gap <= 0) return; d = m < 1e-5f ? Vector2.right : d / m; float u = Vector2.Dot(s[0].v - s[1].v, d); bool a = s[0].pp > 0, c = s[1].pp > 0; float k = a == c ? .5f : a ? .05f : .95f; s[0].p -= d * gap * k; s[1].p += d * gap * (1 - k); if (u > .25f) E(Kind.Bal, a == c ? -1 : a ? 0 : 1, (s[0].p + s[1].p) / 2, Mathf.Clamp01(u / 1.6f));
        for (int w = 0; w < 2; w++) { var q = s[w]; var o = s[1 - w]; float e = w == 0 ? 1 : -1; if (o.pp > 0 && q.pp <= 0) { if (q.eol <= 0) { q.eol = Ddakkeum; q.v = d * -e * .55f; } } else if (u > 0) q.v -= d * e * u * .6f; } if (a) { s[0].pp = 0; s[0].swim = Swim * .55f; } if (c) { s[1].pp = 0; s[1].swim = Swim * .55f; } Gadu(s[0], 0); Gadu(s[1], 1);
    }
    // 발이랑 공. 몸에 닿으면 밀리고, 앞에 두고 살살 가면 발에 붙어 옴. 확 꺾으면 떨어짐
    void Gong(int w)
    {
        if (gol >= 0) return; var q = s[w]; var o = s[1 - w]; var d = b - q.p; float m = d.magnitude; if (bh > .030f) return; d = m < 1e-5f ? q.way : d / m; float min = Fr + R * .8f; if (m < min)
        {
            b = q.p + d * min; float u = Vector2.Dot(bv - q.v, d); if (u < 0) { bv -= d * u * (1 + (q.pp > 0 ? .45f : u < -.5f ? .28f : .05f)); if (q.pp > 0) { q.pp = Mathf.Min(q.pp, .02f); if (mine == 1 - w || majimak == 1 - w && gaman < .5f) { E(Kind.Ppae, w, b, 1); ppae[w]++; } mine = -1; } else if (u < -.45f) E(Kind.Cha, w, b, .15f); hwi = 0; } majimak = w; gaman = 0;
        }
        bool dat = m < Fr + R + .008f && bh < .010f && q.eol <= 0 && q.nul <= 0 && q.pp <= 0; if (!dat) return; bool nam = mine == 1 - w; if (nam && mineT < .35f) return; if (nam && (b - o.p).magnitude < m + (o.balb ? .006f : 0)) return; if ((bv - q.v).magnitude > (q.balb ? 1.1f : .75f)) { if (q.balb) { bv *= .5f; } return; }
        if (mine != w) { if (nam) { E(Kind.Ppae, w, b, .5f); ppae[w]++; } mine = w; mineT = 0; } majimak = w; gaman = 0;
        // 붙어 오기. 밟았으면 발밑에, 아니면 가는 쪽 앞에 느슨하게
        var at = q.p + q.way * (q.balb ? Fr + R * .45f : Fr + R + .002f); var wv = q.v + (at - b) * (q.balb ? 22 : 9); bv = Vector2.Lerp(bv, wv, 1 - Mathf.Exp(-(q.balb ? 40 : 13) * Step)); if (q.balb && !q.was) E(Kind.Balb, w, b, 1); q.was = q.balb;
    }
    void Gulleo()
    {
        if (gol >= 0) { b += bv * Step; bv *= Mathf.Exp(-5 * Step); bh = Mathf.Max(0, bh + bhv * Step); bhv -= 9.8f * Step; if (bh <= 0) bhv = 0; return; }
        float v = bv.magnitude; if (bh > 0 || bhv > 0) { bh += bhv * Step; bhv -= 6.2f * Step; if (bh <= 0) { bh = 0; if (bhv < -.25f) { E(Kind.Ttang, -1, b, Mathf.Clamp01(-bhv)); bhv = -bhv * .34f; } else bhv = 0; } } else if (v > 0 && mine < 0) bv *= Mathf.Max(0, 1 - (.42f + .9f * v) * Step / v);
        if (hwi != 0 && v > .2f) { bv = Rot(bv, hwi * 95 * Step * Mathf.Clamp01(v)); hwi *= Mathf.Exp(-1.6f * Step); } b += bv * Step;
        if (Mathf.Abs(b.y) > Hz - R) { b.y = Mathf.Sign(b.y) * (Hz - R); if (bv.y * b.y > 0) { if (Mathf.Abs(bv.y) > .12f) E(Kind.Byeok, -1, b, Mathf.Clamp01(Mathf.Abs(bv.y))); bv.y *= -.62f; hwi = 0; } }
        for (int i = 0; i < 4; i++) { var c = Gidung(i); var d = b - c; float m = d.magnitude; if (m < Pr + R && m > 1e-5f && bh < .030f) { d /= m; b = c + d * (Pr + R); float u = Vector2.Dot(bv, d); if (u < 0) { bv -= d * u * 1.55f; if (u < -.12f) E(Kind.Gidung, -1, b, Mathf.Clamp01(-u)); } } }
        float ax = Mathf.Abs(b.x); if (ax > Hx - R && Mathf.Abs(b.y) >= Gw - R * .3f) { b.x = Mathf.Sign(b.x) * (Hx - R); if (bv.x * b.x > 0) { if (Mathf.Abs(bv.x) > .12f) E(Kind.Byeok, -1, b, Mathf.Clamp01(Mathf.Abs(bv.x))); bv.x *= -.58f; } } else if (ax > Hx + R * .6f) { if (bh > Hwang) { b.x = Mathf.Sign(b.x) * (Hx - R); bv.x *= -.4f; E(Kind.Gidung, -1, b, .6f); } else { gol = b.x > 0 ? 0 : 1; E(Kind.Gol, gol, b, Mathf.Clamp01(v)); } }
        // 아무도 못 닿는 데 오래 있으면 가운데로 슬슬
        if (gaman > 2.2f && bv.magnitude < .05f) bv += (new Vector2(0, 0) - b).normalized * .35f * Step * 4;
    }
    public static Vector2 Gidung(int i) => new Vector2(i < 2 ? -Hx : Hx, (i % 2 == 0 ? 1 : -1) * (Gw + Pr)); static Vector2 Rot(Vector2 a, float d) { float r = d * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r); return new Vector2(a.x * c - a.y * s, a.x * s + a.y * c); }
}

// 두는 머리. 사람이랑 똑같이 가려는 자리랑 단추만 내놓음. 조금 늦게 보고(neut), 손이 덜 정확함
public class ChukMind
{
    public Vector2 to, way; public float se; public bool balb, cha, ttui, ppeot; public readonly float sk; readonly System.Func<float> rnd; readonly int w; float t, next, shim, pick, side = 1; readonly Queue<(float t, Vector2 b, Vector2 v, Vector2 p, Vector2 pv, float h)> bon = new Queue<(float, Vector2, Vector2, Vector2, Vector2, float)>(); Vector2 gb, gv, gp, gpv; float gh;
    public ChukMind(int w, float sk, System.Func<float> rnd) { this.w = w; this.sk = Mathf.Clamp01(sk); this.rnd = rnd; }
    public void Step(ChukRule r, float dt)
    {
        float a = w == 0 ? 1 : -1; var me = r.s[w]; var he = r.s[1 - w]; t += dt; bon.Enqueue((t, r.b, r.bv, he.p, he.v, r.bh)); float neut = Mathf.Lerp(.30f, .11f, sk); while (bon.Count > 1 && t - bon.Peek().t > neut) { var q = bon.Dequeue(); gb = q.b; gv = q.v; gp = q.p; gpv = q.pv; gh = q.h; } if (r.mine == w) { gb = r.b; gv = r.bv; }
        cha = ttui = ppeot = false; var goal = new Vector2(a * ChukRule.Hx, 0); var mg = -goal; if ((next -= dt) <= 0) { next = Mathf.Lerp(.55f, .28f, rnd()); side = rnd() < .5f ? -1 : 1; pick = rnd(); } shim = Mathf.Max(0, shim - dt); bool mine = r.mine == w;
        var b = gb + gv * neut * .8f; b.y = Mathf.Clamp(b.y, -ChukRule.Hz + .012f, ChukRule.Hz - .012f); b.x = Mathf.Clamp(b.x, -ChukRule.Hx, ChukRule.Hx);
        if (mine)
        {
            // 어디로 찰지: 골대에서 상대 몸이랑 제일 먼 구석
            float d = Mathf.Abs(goal.x - r.b.x); float best = 0, by = 0; for (int k = -3; k <= 3; k++) { float y = k / 3f * (ChukRule.Gw - ChukRule.R * 1.1f); var g = new Vector2(goal.x, y); var u = (g - r.b).normalized; var q = gp - r.b; float al = Mathf.Clamp(Vector2.Dot(q, u), 0, (g - r.b).magnitude), off = (q - u * al).magnitude - ChukRule.Fr - ChukRule.R; off -= al * .18f; if (off > best || k == -3) { best = off; by = y; } }
            bool gakka = (gp - me.p).magnitude < .060f; balb = gakka && pick < .25f + .3f * sk && r.mineT < 1.2f; var open = new Vector2(goal.x, by); float eo = Mathf.Lerp(.55f, .09f, sk) * (rnd() + rnd() - 1); if (r.mineT > Mathf.Lerp(1.0f, .22f, sk) * (.6f + .8f * pick) && shim <= 0 && r.Dat(w) && (best > .004f && d < Mathf.Lerp(.15f, .22f, sk) || r.mineT > 2.2f || gakka && d < .12f)) { var u = (open - r.b).normalized; if (Vector2.Dot(u, (r.b - me.p).normalized) > -.1f) { way = new Vector2(u.x * Mathf.Cos(eo) - u.y * Mathf.Sin(eo), u.x * Mathf.Sin(eo) + u.y * Mathf.Cos(eo)); se = Mathf.Lerp(.45f, 1, sk * .7f + .3f * rnd()); cha = true; ttui = gakka && best < .006f && d is > .09f and < .20f && rnd() < .5f; shim = .25f; } }
            // 몰기: 골대 쪽으로 가되 상대 옆으로 비킴
            var go = (new Vector2(goal.x * .8f, by) - me.p).normalized; var hq = gp - me.p; if (hq.magnitude < .10f && hq.x * a > -.01f) { var n = new Vector2(-go.y, go.x) * side; go = (go * .35f + n).normalized; if (me.p.y * n.y > 0 && Mathf.Abs(me.p.y) > .08f) side = -side; } to = me.p + go * .05f; return;
        }
        balb = gv.magnitude < .5f; bool nae = (b - me.p).magnitude < (b - gp).magnitude * 1.05f + (r.mine == 1 - w ? -.05f : .01f); var behind = b - (goal - b).normalized * .020f;
        if (nae && r.mine != 1 - w || b.x * a < -.10f && r.mine != 1 - w) { to = Mathf.Abs(me.p.x - b.x) < .03f && (b.x - me.p.x) * a < 0 ? new Vector2(b.x - a * .03f, b.y + (me.p.y > b.y ? .03f : -.03f)) : behind; if (r.Dat(w) && b.x * a < -.05f && (gp - b).magnitude < .05f && shim <= 0) { way = new Vector2(a, side * .6f); se = .8f; cha = true; shim = .3f; } }
        else { var gd = (b - mg); float k = Mathf.Lerp(.5f, .80f, pick); var block = mg + gd * k; if (gd.magnitude < .15f) block = mg + gd.normalized * Mathf.Clamp(gd.magnitude - .045f, .022f, .075f); to = block; float dd = (b - me.p).magnitude; if (dd < .070f && shim <= 0 && rnd() < dt * Mathf.Lerp(1.5f, 5, sk)) { ppeot = true; way = b - me.p; shim = Mathf.Lerp(.9f, .5f, sk); } }
        if (gv.magnitude > .5f && gv.x * a < -.3f) { float u = (mg.x + a * .02f - gb.x) / gv.x; float y = gb.y + gv.y * u; if (Mathf.Abs(y) < .07f) { to = new Vector2(Mathf.Lerp(me.p.x, mg.x + a * .03f, .3f), Mathf.Clamp(y, -.05f, .05f)); } }
    }
}
