using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 풍덩을 친구끼리. 방장 컴퓨터가 물풍선, 갇힘, 물건을 다 셈하고 나머지는 제 몸만 움직임. 그래서 내 몸은 하나도 안 늦음
// 끝날 때가 되면(25초) 하늘에서도 물풍선이 떨어져서 숨어만 있을 수 없음
public partial class PanPung
{
    public bool NamKkeut { get; private set; } public int NamIgin { get; private set; } = -1; readonly List<(byte k, byte a, sbyte b)> il = new List<(byte, byte, sbyte)>(); int bonV, bonN; float tteoT; bool adC, bdC; string kkeutS; float kkeutT;
    static readonly (int x, int y)[] Ja8 = { (0, Gh - 1), (Gw - 1, 0), (0, 0), (Gw - 1, Gh - 1), (6, 0), (6, Gh - 1), (0, 5), (Gw - 1, 5) };
    public void NamSijak(NamPyo p) { nam = p; na = p.na; NamKkeut = false; NamIgin = -1; il.Clear(); kkeutT = 0; }
    void NamPan()
    {
        int sa = 0; foreach (var j in nam.jong) if (j > 0) sa++; for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) { bool bin = false; for (int i = 0; i < 8; i++) { var q = Ja8[i]; if ((i < 4 || sa > 4) && Mathf.Abs(q.x - x) + Mathf.Abs(q.y - y) < (i < 4 ? 3 : 2)) bin = true; } map[x, y] = bin ? 0 : x % 2 == 1 && y % 2 == 1 ? 1 : Odds(wall) ? 2 + rnd.Next(2) : 0; }
        int n = 0; for (int i = 0; i < 8; i++) { var k = new Kid { id = i, c = Saekkal[nam.saek[i] & 7], thinkT = R(.3f, 1.2f), v = 52, bombs = 1, len = 1 }; if (nam.jong[i] == 0) { k.dead = k.eop = true; k.x = k.y = -40; } else { var q = Ja8[n++]; k.x = (q.x + .5f) * T; k.y = (q.y + .5f) * T; } k.tx = k.x; k.ty = k.y; kids.Add(k); }
    }
    In NamU(Kid k) { var u = new In { ad = k.adR, bd = k.bdR }; k.adR = k.bdR = false; return u; }
    void NamTeo(float dt)
    {
        foreach (var k in kids) if (nam.jong[k.id] == 1 && k.id != na && !k.dead && k.trap < 0) { float m = Mathf.Abs(k.tx - k.x) + Mathf.Abs(k.ty - k.y); k.step += Mathf.Min(m, k.v * dt * 1.5f) * .12f; k.x = k.tx; k.y = k.ty; }
        if (clock > 25 || clock <= 0 || NamKkeut || (tteoT -= dt) > 0) return; tteoT = Mathf.Lerp(.22f, .8f, clock / 25); for (int n = 0; n < 12; n++) { int x = rnd.Next(Gw), y = rnd.Next(Gh); if (!Open(x, y)) continue; var b = new Bomb { x = x, y = y, len = 2, t = .5f }; bombs.Add(b); foreach (var o in kids) if (!o.dead && Mathf.Abs((x + .5f) * T - o.x) < 13 && Mathf.Abs((y + .5f) * T - o.y) < 13) on.Add((o, b)); Il(7, 9, 0); break; }
    }
    // 남의 컴퓨터가 판을 돌릴 때. 나만 움직이고 나머지는 온 대로 따라감
    void NamRun(float dt, In i)
    {
        Bits(dt, 60); clock -= dt; for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) wet[x, y] -= dt; foreach (var b in bombs) b.t = Mathf.Min(2.4f, b.t + dt);
        foreach (var k in kids) { if (k.dead) continue; if (k.trap >= 0) { k.trap += dt; k.x = Mathf.Lerp(k.x, k.tx, dt * 12); k.y = Mathf.Lerp(k.y, k.ty, dt * 12); continue; } if (k.id == na) { Umjik(k, i.move, dt); continue; } var g = new Vector2(k.tx - k.x, k.ty - k.y); float m = Mathf.Min(g.magnitude, Mathf.Max(k.v * 1.25f * dt, g.magnitude * dt * 9)); if (g.magnitude > 24) { k.x = k.tx; k.y = k.ty; } else if (m > .001f) { g = g.normalized * m; k.x += g.x; k.y += g.y; k.step += m * .12f; } }
        var me = kids[na]; if (me.dead) return; if (i.ad && me.trap < 0) adC = true; if (i.bd && me.trap >= 0) bdC = true;
    }
    void Il(byte k, int a, int b) { if (nam != null) il.Add((k, (byte)a, (sbyte)b)); Hyogwa(k, a, b); }
    // 소리랑 물 튀는 것
    void Hyogwa(int j, int a, int b)
    {
        if (j == 1) { bip(160, 60, .22f, .22f); shake = .08f; return; } if (j == 2) { Burst(OX + (a + .5f) * T, OY + (b + .5f) * T, 7, C(200, 140, 80), 60); return; } if (j == 7) { bip(300, 500, .07f, a == na ? .2f : .07f); return; } if (j == 8) { kkeutS = NamIgin < 0 ? "비겼다" : nam.ireum[NamIgin] + " 승리"; kkeutT = t; if (NamIgin == na) bip(520, 1040, .4f, .3f); else bip(400, 200, .4f, .22f); feel(NamIgin == na ? "이김" : "끝"); return; }
        if (a >= kids.Count) return; var k = kids[a]; float x = OX + k.x, y = OY + k.y;
        if (j == 3) { bip(500, 250, .2f, .25f); if (a == na) feel("아야"); } else if (j == 4) { Pop(x, y - 10, "free"); bip(900, 1800, .12f, .25f); Burst(x, y, 16, C(150, 220, 255), 80); if (a == na) feel("좋음"); } else if (j == 5) { Burst(x, y, 30, C(130, 210, 255), 110); bip(900, 80, .4f, .3f); if (a == na) feel("아야"); else if (b == na) feel("좋음"); if (nam != null && b >= 0 && b < kids.Count) Pop(x, y - 12, "ko"); } else if (j == 6 && a == na) bip(800, 1300, .1f, .2f);
    }
    static short Q(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v * 32), short.MinValue, short.MaxValue);
    public void PanSseu(BinaryWriter w)
    {
        w.Write(NamKkeut); w.Write((sbyte)NamIgin); w.Write((short)(clock * 50)); foreach (var k in kids) { if (k.eop) continue; w.Write((byte)(k.dead ? 255 : k.dir)); if (k.dead) continue; w.Write(Q(k.x)); w.Write(Q(k.y)); w.Write((byte)(k.trap < 0 ? 255 : Mathf.Min(254, k.trap * 40))); w.Write((byte)(k.bombs | k.len << 4)); w.Write((byte)k.v); w.Write((byte)k.needle); }
        w.Write((byte)bombs.Count); foreach (var b in bombs) { w.Write((byte)(b.x | b.y << 4)); w.Write((byte)(b.len | (b.by == null ? 15 : b.by.id) << 4)); w.Write((byte)(b.t * 100)); } int n = 0; foreach (var q in wet) if (q > 0) n++; w.Write((byte)n); for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) if (wet[x, y] > 0) { w.Write((byte)(x | y << 4)); w.Write((byte)(wet[x, y] * 500)); }
        bool da = bonV != mapV || ++bonN % 25 == 0; bonV = mapV; w.Write(da); if (da) for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) w.Write((byte)(map[x, y] | item[x, y] << 4)); w.Write((byte)Mathf.Min(255, il.Count)); for (int i = 0; i < il.Count && i < 255; i++) { w.Write(il[i].k); w.Write(il[i].a); w.Write(il[i].b); } il.Clear();
    }
    public void PanIlgi(BinaryReader r)
    {
        bool kk = r.ReadBoolean(); int ig = r.ReadSByte(); clock = r.ReadInt16() / 50f; foreach (var k in kids)
        {
            if (k.eop) continue; byte d = r.ReadByte(); if (d == 255) { k.dead = true; continue; } k.tx = r.ReadInt16() / 32f; k.ty = r.ReadInt16() / 32f; byte tr = r.ReadByte(), bl = r.ReadByte(); k.v = r.ReadByte(); k.needle = r.ReadByte(); k.bombs = bl & 15; k.len = bl >> 4; if (k.id != na) k.dir = d; if (tr == 255) k.trap = -1; else if (k.trap < 0) { k.trap = tr / 40f; k.way.Clear(); } else k.trap = tr / 40f;
        }
        int n = r.ReadByte(); var old = new List<Bomb>(bombs); bombs.Clear(); for (int i = 0; i < n; i++) { byte p = r.ReadByte(), q = r.ReadByte(); float bt = r.ReadByte() / 100f; int x = p & 15, y = p >> 4, by = q >> 4; var b = old.Find(o => o.x == x && o.y == y); if (b == null) { b = new Bomb { x = x, y = y, by = by < 8 ? kids[by] : null }; foreach (var o in kids) if (!o.dead && Mathf.Abs((x + .5f) * T - o.x) < 13 && Mathf.Abs((y + .5f) * T - o.y) < 13) on.Add((o, b)); } b.len = q & 15; b.t = bt; bombs.Add(b); }
        System.Array.Clear(wet, 0, wet.Length); n = r.ReadByte(); for (int i = 0; i < n; i++) { byte p = r.ReadByte(); wet[p & 15, p >> 4] = r.ReadByte() / 500f; } if (r.ReadBoolean()) for (int x = 0; x < Gw; x++) for (int y = 0; y < Gh; y++) { byte q = r.ReadByte(); map[x, y] = q & 15; item[x, y] = q >> 4; } NamIgin = ig; n = r.ReadByte(); for (int i = 0; i < n; i++) { int j = r.ReadByte(), a = r.ReadByte(), b = r.ReadSByte(); Hyogwa(j, a, b); } NamKkeut = kk;
    }
    public void NaeSseu(BinaryWriter w) { var k = kids[na]; w.Write(Q(k.x)); w.Write(Q(k.y)); w.Write((byte)k.dir); w.Write((byte)((adC ? 1 : 0) | (bdC ? 2 : 0))); adC = bdC = false; }
    public void NaeIlgi(int i, BinaryReader r) { float x = r.ReadInt16() / 32f, y = r.ReadInt16() / 32f; byte d = r.ReadByte(), f = r.ReadByte(); if (i < 0 || i >= kids.Count) return; var k = kids[i]; if (k.dead) return; if (k.trap < 0) { k.tx = x; k.ty = y; k.dir = d & 3; if ((f & 1) != 0) { k.x = x; k.y = y; k.adR = true; } } else { k.tx = k.x; k.ty = k.y; } if ((f & 2) != 0) k.bdR = true; }
    public void Nagam(int i) { if (i < 0 || i >= kids.Count || kids[i].dead) return; if (nam.dori) { kids[i].dead = true; Il(5, i, -1); } else kids[i].dead = true; }
    // 오른쪽 사람 칸이랑 끝난 글
    void NamPyosi(int s)
    {
        int y = OY + 22; foreach (var k in kids) { if (k.eop) continue; Fill(s + 1, y, 36, 15, k.dead ? C(46, 52, 74) : k.id == na ? C(70, 124, 220) : C(44, 84, 168)); if (k.dead) Geulssi(Jareum(nam.ireum[k.id], 36), s + 2, y + 1, C(112, 118, 140)); else { Fill(s + 1, y, 2, 15, k.c); Geulssi(Jareum(nam.ireum[k.id], 34), s + 4, y + 1, k.trap >= 0 && t % .3f < .15f ? C(150, 220, 255) : Wh); } y += 16; }
        var me = kids[na]; if (!me.dead) { Bubble(s + 6, OY + 159, 3.4f); Num(me.bombs, s + 11, OY + 154, Wh); Fill(s + 20, OY + 156, 4, 7, C(120, 200, 255)); Num(me.len, s + 26, OY + 154, Wh); Line(s + 4, OY + 172, s + 10, OY + 167, .5f, Wh); Num(me.needle, s + 13, OY + 166, Wh); }
        if (NamKkeut && kkeutS != null) { int w = Neolbi(kkeutS) + 24, x = (OX + Gw * T / 2) - w / 2; Fill(x, 78, w, 30, C(24, 40, 96)); Frame(x, 78, w, 30, Y_); Gaun(kkeutS, x + w / 2, 86, NamIgin == na ? Y_ : Wh, true); }
    }
}
