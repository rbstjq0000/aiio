using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 콩알대포를 친구끼리. 여덟까지 차례로 쏨. 제 차례에는 제 컴퓨터가 움직이고 쏘는 것만 방장한테 보냄. 날아가고 터지는 셈은 방장 컴퓨터
// 사람이 많으면 더 아프고 더 크게 터짐. 두 바퀴 돌면 물이 차올라서 낮은 데 있으면 잠김
public partial class PanDae
{
    public bool NamKkeut { get; private set; } public int NamIgin { get; private set; } = -1; NamPyo nam; int na, turnN, ssoN = -1, bakwi; bool ssotda, wasD; float seaTo = 236, kkeutT; string kkeutS; readonly List<(byte k, short a, short b)> il = new List<(byte, short, short)>();
    int Su { get { int n = 0; foreach (var q in tk) if (!q.eop) n++; return n; } } int Namatda { get { int n = 0; foreach (var q in tk) if (!q.eop && q.hp > 0) n++; return n; } } float NamCho => Su > 2 ? 12 : 15; float Apeum => nam == null ? 1 : Mathf.Lerp(1, 2.2f, (Su - 2) / 6f); float Ban => nam == null ? 17 : 17 + (Su - 2) * .8f;
    public void NamSijak(NamPyo p) { nam = p; na = p.na; wasD = p.dori; NamKkeut = false; NamIgin = -1; il.Clear(); turnN = bakwi = 0; ssoN = -1; seaTo = 236; }
    void NamPan()
    {
        tk = new Tank[8]; int n = 0; foreach (var j in nam.jong) if (j > 0) n++; var jari = new List<int>(); for (int i = 0; i < n; i++) jari.Insert(rnd.Next(i + 1), i); int s = 0;
        for (int i = 0; i < 8; i++) { var q = tk[i] = new Tank { id = i, c = Saekkal[nam.saek[i] & 7], err = R(24, 46) }; if (nam.jong[i] == 0) { q.eop = true; q.hp = q.show = 0; q.x = -99; continue; } q.x = 36 + (VW - 72) * (jari[s++] + .5f) / n + R(-5, 5); q.dir = q.x < VW / 2 ? 1 : -1; q.y = 90; while (q.y < VH - 2 && !Solid((int)q.x, (int)q.y + 1)) q.y++; } shots = 0; camX = VW / 2 - W / 2; who = rnd.Next(8); who = Daeum(who); bakwi = 0; if (nam.dori) Turn(who); else { phase = 0; clock = NamCho; }
    }
    int Daeum(int w) { if (nam == null) return 1 - w; for (int k = 1; k < 9; k++) { int j = (w + k) % 8; if (!tk[j].eop && tk[j].hp > 0) { if (j <= w) Hanbakwi(); return j; } } return w; }
    void Hanbakwi() { if (++bakwi >= 2) seaTo = Mathf.Max(92, bakwi == 2 ? 196 : seaTo - 12); }
    Tank Gyeonyang(int w) { Tank o = null; float b = 1e9f; foreach (var q in tk) { if (q.eop || q.hp <= 0 || q.id == w) continue; float d = Mathf.Abs(q.x - tk[w].x) * R(.5f, 1.5f); if (d < b) { b = d; o = q; } } return o ?? tk[w]; }
    void NamTeo(float dt)
    {
        if (!wasD) { wasD = true; if (phase == 1) { phase = 2; wait = 0; } thought = charging = false; } Sea = Mathf.MoveTowards(Sea, seaTo, dt * 16); if (NamKkeut || Namatda > 1) { kkeutT = 0; return; } if ((kkeutT += dt) < 1) return; NamIgin = -1; foreach (var q in tk) if (!q.eop && q.hp > 0) NamIgin = q.id; phase = 3; NamKkeut = true; Il(7, NamIgin, 0);
    }
    // 남의 컴퓨터가 판을 돌릴 때
    void NamRun(float dt, In i)
    {
        Bits(dt, 90); Sea = Mathf.MoveTowards(Sea, seaTo, dt * 16); foreach (var q in tk) { q.show = Mathf.MoveTowards(q.show, q.hp, dt * 40); q.hurt -= dt; } var me = tk[who]; clock -= dt;
        if (phase == 1) { vx += wind * 26 * dt; vy += G * dt; sx += vx * dt; sy += vy * dt; if (Mathf.Repeat(t, .04f) < dt) bits.Add(new Bit { x = sx, y = sy, life = .35f, c = C(230, 230, 230) }); } Ttara(phase == 1 ? sx : me.x, phase == 1 ? sy : me.y, me, dt);
        var na_ = tk[na]; if (Nae) { if (!Solid((int)na_.x, (int)na_.y + 1) && !Solid((int)na_.x - 3, (int)na_.y + 1) && !Solid((int)na_.x + 3, (int)na_.y + 1)) { na_.vy += G * 1.4f * dt; na_.y += na_.vy * dt; for (int k = 0; k < 6 && Solid((int)na_.x, (int)na_.y); k++) na_.y--; } else na_.vy = 0; int j = Jojun(na_, i, dt); if (j == 1) { na_.last = pow; ssoN = turnN; ssotda = true; } else if (j == 2) ssoN = turnN; }
    }
    bool Nae => who == na && phase == 0 && ssoN != turnN && tk[na].hp > 0 && !NamKkeut;
    void Ttara(float tx, float ty, Tank me, float dt) { camX = Mathf.Lerp(camX, Mathf.Clamp(tx + (phase == 0 ? me.dir * 40 : 0) - W / 2, 0, VW - W), 1 - Mathf.Exp(-6 * dt)); camY = Mathf.Lerp(camY, Mathf.Clamp(ty - 105, -200, VH - 168), 1 - Mathf.Exp(-6 * dt)); }
    void Il(byte k, int a, int b) { if (nam != null) il.Add((k, (short)a, (short)b)); Hyogwa(k, a, b); }
    void Hyogwa(int j, int a, int b)
    {
        if (j == 1) { bip(260, 60, .2f, .3f); Burst(a, b, 10, C(255, 220, 120), 50); }
        else if (j == 2) { float r = Ban; int R_ = (int)r + 2; for (int y = -R_; y <= R_; y++) for (int x = -R_; x <= R_; x++) { float d = x * x + y * y; int X = a + x, Y = b + y; if (d < r * r) Set(X, Y, 0); else if (d < (r + 1.6f) * (r + 1.6f) && Solid(X, Y)) Set(X, Y, 3); } shake = .3f; bip(140, 40, .35f, .35f); Burst(a, b, 34, C(255, 180, 60), 110); Burst(a, b, 20, C(120, 84, 50), 80); }
        else if (j == 3) { var q = tk[a]; q.hurt = .5f; Pop(q.x, q.y - 22, b); if (a != na) { if (nam == null || who == na) { score += b * 20; if (b > 24) { Pop(q.x, q.y - 36, "direct"); feel("좋음"); } } } else feel("아야"); }
        else if (j == 4) { var q = tk[a]; if (b == 1) { Pop(q.x, Sea - 40, "fall"); for (int k = 0; k < 20; k++) bits.Add(new Bit { x = q.x + R(-8, 8), y = Sea, vx = R(-30, 30), vy = R(-90, -30), life = .8f, c = C(180, 220, 255) }); } else if (nam != null) { Pop(q.x, q.y - 34, "ko"); Burst(q.x, q.y - 5, 30, q.c, 90); } bip(700, 100, .5f, .3f); if (nam != null && a == na) feel("죽음"); }
        else if (j == 5) { if (a == na) bip(660, 990, .16f, .22f); else bip(440, 500, .08f, .1f); }
        else if (j == 6) { if (b > Sea && a > 0 && a < VW) for (int k = 0; k < 14; k++) bits.Add(new Bit { x = a + R(-4, 4), y = Sea, vx = R(-20, 20), vy = R(-80, -20), life = .7f, c = C(180, 220, 255) }); Pop(Mathf.Clamp(a, camX + 20, camX + W - 20), Mathf.Min(b, Sea) - 20, "miss"); }
        else if (j == 7) { kkeutS = a < 0 ? "비겼다" : nam.ireum[a] + " 승리"; if (a == na) bip(520, 1040, .4f, .3f); else bip(400, 200, .4f, .22f); feel(a == na ? "이김" : "끝"); }
    }
    static short Q(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v * 32), short.MinValue, short.MaxValue);
    public void PanSseu(BinaryWriter w)
    {
        w.Write(NamKkeut); w.Write((sbyte)NamIgin); w.Write((short)turnN); w.Write((byte)who); w.Write((byte)phase); w.Write(Q(clock)); w.Write(wind); w.Write((byte)((dbl ? 1 : 0) | (charging ? 2 : 0))); w.Write((short)seaTo); w.Write((byte)(pow * 255)); foreach (var q in tk) { if (q.eop) continue; w.Write(Q(q.x)); w.Write(Q(q.y)); w.Write((byte)q.ang); w.Write((byte)((q.dir > 0 ? 1 : 0) | q.two << 1)); w.Write((byte)q.hp); w.Write((byte)Mathf.Max(0, q.fuel)); }
        if (phase == 1) { w.Write(Q(sx)); w.Write(Q(sy)); w.Write(vx); w.Write(vy); } w.Write((byte)Mathf.Min(255, il.Count)); for (int i = 0; i < il.Count && i < 255; i++) { w.Write(il[i].k); w.Write(il[i].a); w.Write(il[i].b); } il.Clear();
    }
    public void PanIlgi(BinaryReader r)
    {
        bool kk = r.ReadBoolean(); int ig = r.ReadSByte(), tn = r.ReadInt16(), wh = r.ReadByte(), ph = r.ReadByte(); float ck = r.ReadInt16() / 32f, wi = r.ReadSingle(); byte f = r.ReadByte(); seaTo = r.ReadInt16(); float pw = r.ReadByte() / 255f; if (tn != turnN) { turnN = tn; who = wh; pow = 0; dan = true; charging = dbl = thought = second = false; wait = 0; foreach (var q in tk) q.vy = 0; } phase = ph; clock = ck; wind = wi; bool nae = Nae; if (!nae && who != na) { dbl = (f & 1) != 0; pow = pw; }
        foreach (var q in tk) { if (q.eop) continue; float x = r.ReadInt16() / 32f, y = r.ReadInt16() / 32f; byte a = r.ReadByte(), d = r.ReadByte(), h = r.ReadByte(), fu = r.ReadByte(); q.hp = h; if (q.id == na && nae) continue; q.x = x; q.y = y; q.two = d >> 1; if (q.id != na) { q.ang = a; q.dir = (d & 1) != 0 ? 1 : -1; } q.fuel = q.id == na && who == na ? q.fuel : fu; }
        if (phase == 1) { sx = r.ReadInt16() / 32f; sy = r.ReadInt16() / 32f; vx = r.ReadSingle(); vy = r.ReadSingle(); } NamIgin = ig; int n = r.ReadByte(); for (int i = 0; i < n; i++) { int j = r.ReadByte(), a = r.ReadInt16(), b = r.ReadInt16(); if (j == 5 && a == na) tk[na].fuel = 40; Hyogwa(j, a, b); } if (kk) phase = 3; NamKkeut = kk;
    }
    public void NaeSseu(BinaryWriter w) { var q = tk[na]; w.Write((short)turnN); w.Write(Q(q.x)); w.Write(Q(q.y)); w.Write((byte)q.ang); w.Write((byte)((q.dir > 0 ? 1 : 0) | (dbl ? 2 : 0) | (ssotda ? 4 : 0) | (ssoN == turnN && !ssotda ? 8 : 0))); w.Write(ssotda ? q.last : pow); w.Write((byte)Mathf.Max(0, q.fuel)); ssotda = false; }
    public void NaeIlgi(int i, BinaryReader r)
    {
        int tn = r.ReadInt16(); float x = r.ReadInt16() / 32f, y = r.ReadInt16() / 32f; byte a = r.ReadByte(), f = r.ReadByte(); float p = r.ReadSingle(); byte fu = r.ReadByte(); if (i < 0 || i >= tk.Length || tk[i].eop || tk[i].hp <= 0) return; var q = tk[i]; if (i != who || tn != turnN || phase != 0) return; q.ang = a; q.dir = (f & 1) != 0 ? 1 : -1; if (x > 2 && x < VW - 2) { q.x = x; q.y = y; } q.fuel = fu; dbl = (f & 2) != 0 && q.two > 0; pow = p; charging = p > 0; if ((f & 4) != 0) { q.last = Mathf.Clamp01(p); if (dbl) q.two--; Fire(); } else if ((f & 8) != 0 && clock < .5f) Turn(Daeum(who));
    }
    public void Nagam(int i) { var q = tk[i]; if (q.eop || q.hp <= 0) return; q.hp = 0; if (!nam.dori) return; Il(4, i, 0); if (who == i && phase == 0 && Namatda > 1) Turn(Daeum(i)); }
    void NamPyosi(int cx, int cy)
    {
        foreach (var q in tk) { if (q.eop || q.hp <= 0) continue; string s = Jareum(nam.ireum[q.id], 60); float x = q.x - cx, y = q.y - cy; if (x < -30 || x > W + 30) continue; Teduri(s, (int)x, (int)y - 33, q.id == na ? Y_ : Wh); if (q.id == who && phase == 0) { float ay = y - 41 + Mathf.Sin(t * 6) * 1.5f; for (int a = 0; a < 4; a++) Fill(x - 3 + a, ay + a, 7 - a * 2, 1, Rd); } }
        Fill(0, 168, W, 24, C(52, 58, 84)); Fill(0, 168, W, 1, C(150, 160, 190)); if (phase != 3) { string s = who == na ? "내 차례" : Jareum(nam.ireum[who], 60) + " 차례"; int w = Neolbi(s) + 8; Fill(3, 3, w, 15, C(30, 40, 70)); Geulssi(s, 7, 4, who == na ? Y_ : Wh); }
        if (NamKkeut && kkeutS != null) { int w = Neolbi(kkeutS) + 24, x = W / 2 - w / 2; Fill(x, 66, w, 30, C(24, 40, 96)); Frame(x, 66, w, 30, Y_); Gaun(kkeutS, W / 2, 74, NamIgin == na ? Y_ : Wh, true); }
    }
}
