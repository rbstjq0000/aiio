#if EOL
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 피시방 게임 대기실. 방 목록, 방 안, 상점, 그리고 시작하면 그 게임(nori)을 안에서 돌림. 방 표는 Iyagi/PcBang.cs
public class PanDaegi : Pan
{
    public static PanDaegi Ssugi; readonly int game; Pan nori; IPanNam nn; NamPyo np; byte npPan; float bonT, kkT, botT, msT; Vector2 m; bool cl, sangjeom, was; int bangNo = -1; string tip = "";
    public PanDaegi(int s, string g) : base(s) { game = Mathf.Max(0, System.Array.IndexOf(Iyagi.PcGame, g)); } public override int Title => 4; public override bool Mouse => nori == null; public override string[] Keys => nori != null ? nori.Keys : Iyagi.PcNae != null ? new[] { "마우스", "고르기", "1~5", "말하기" } : new[] { "마우스", "고르기" }; public override bool Mukkim => nori != null;
    protected override void Reset() { Ssugi = this; nori = null; sangjeom = false; Iyagi.pcAlrim = null; } int stV = -1, stO = -1; public override bool Anbakkum { get { stV = nori != null ? 2 : Iyagi.PcNae != null ? 1 : 0; bool b = stV != stO; stO = stV; return b; } }
    public override bool Dwiro() { if (sangjeom) { sangjeom = false; return true; } if (Iyagi.pcAlrim != null) { Iyagi.pcAlrim = null; return true; } if (Iyagi.PcNae != null) { Iyagi.PcButak(2); nori = null; return true; } return false; }
    public override void Kkeum() { if (Iyagi.PcNae != null) Iyagi.PcButak(2); nori = null; if (Ssugi == this) Ssugi = null; }
    protected override In Auto() { if (nori != null) return nori.Robot(); Bot(); return new In { m = m }; }

    protected override void Run(float dt, In i)
    {
        Ssugi = this; m = i.m; cl |= i.cl; var b = Iyagi.PcNae; if (b != null && b.game != game) { Iyagi.PcButak(2); b = null; }
        if (b != null && b.jung && (nori == null || npPan != b.pan)) Sijak(b); if (nori != null && (b == null || !b.jung)) Kkeut(b);
        if (nori == null) { if (b != null && Pad.Kb != null && !Pad.geuman) for (int k = 0; k < Iyagi.PcMal.Length; k++) if (Pad.Kb[(UnityEngine.InputSystem.Key)((int)UnityEngine.InputSystem.Key.Digit1 + k)].wasPressedThisFrame && msT <= 0) { msT = .6f; Iyagi.PcButak(11, k); Sori(1); } msT -= dt; return; }
        np.dori = b.jang == Iyagi.PcNa; for (int k = 0; k < 8; k++) if (np.jong[k] == 1 && b.ja[k].id < 0) { np.jong[k] = 2; nn.Nagam(k); } nori.Step(dt, i); shake = nori.shake;
#if MAKCHA_TEST
        if ((sihT -= dt) < 0) { sihT = 4; object F(string f) => nori.GetType().GetField(f, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)?.GetValue(nori); Iyagi.Note($"피시방 판 {System.DateTime.Now:mm:ss} 돌림 {np.dori} 방장 {b.jang} 시계 {F("clock")} 차례 {F("turnN")} 끝 {nn.NamKkeut} 이긴 {nn.NamIgin} 사람 {string.Join("", np.jong)}"); }
#endif
        if (np.dori && nn.NamKkeut) { if ((kkT += dt) > 3.2f) { kkT = -99; Iyagi.PcButak(12, nn.NamIgin, b.pan); } } if ((bonT -= dt) > 0) return; bonT = np.dori ? .04f : .03f;
        if (np.dori) { byte[] d = null; foreach (var j in b.ja) if (j.id >= 0 && j.id != Iyagi.PcNa) { if (d == null) { var s = new MemoryStream(); nn.PanSseu(new BinaryWriter(s)); d = s.ToArray(); } Iyagi.PcPan(73, b, w => w.Write(d), j.id); } } else Iyagi.PcPan(74, b, nn.NaeSseu, b.jang);
    }
    public void PanWatda(BinaryReader r) { if (nn != null && nori != null && !np.dori) nn.PanIlgi(r); } public void NaeWatda(int k, BinaryReader r) { if (nn != null && nori != null && np.dori && k >= 0) nn.NaeIlgi(k, r); }
    void Sijak(PcB b)
    {
        npPan = b.pan; np = new NamPyo { na = b.Jari(Iyagi.PcNa), n = b.Su, dori = b.jang == Iyagi.PcNa, ireum = new string[8], saek = new byte[8], jong = new byte[8] }; for (int k = 0; k < 8; k++) { np.ireum[k] = Iyagi.PcI(b.ja[k].id); np.saek[k] = b.ja[k].saek; np.jong[k] = (byte)(b.ja[k].id >= 0 ? 1 : b.ja[k].id == -2 ? 2 : 0); }
        nori = New(Iyagi.PcGame[b.game], b.ssi); nn = (IPanNam)nori; nn.NamSijak(np); nori.bip = (x, y, z, w) => bip(x, y, z, w); nori.feel = Neukkim; nori.Play(); kkT = 0; bonT = 0; geonDon = b.don; if (b.don > 0) Purse.Money(-b.don); moin = b.Saram * b.don; bip(520, 1040, .3f, .25f); Iyagi.Note($"피시방 판 시작 {b.no} 자리 {np.na} 사람 {b.Saram} 모두 {b.Su} 돌림 {np.dori}");
    }
    float malT, sihT; void Neukkim(string s) { string k = s == "이김" ? "피시방이김" : s == "아야" && nn is PanPung p ? p.Trapped ? "피시방갇힘" : "피시방짐" : s == "죽음" ? "피시방짐" : ""; if (k != "" && (s == "이김" || Time.time > malT && Random.value < .6f)) { malT = Time.time + 4; Iyagi.PcMalhae(Malssi.Get("나", k, "Dongne")); } }
    int geonDon, moin; void Kkeut(PcB b) { if (b != null && moin > 0) { if (b.igin >= 0 && b.ja[b.igin].id == Iyagi.PcNa) Purse.Money(moin); else if (b.igin == -1) Purse.Money(geonDon); } Iyagi.Note($"피시방 판 끝 이긴 자리 {(b != null ? b.igin : -9)} 돈 {Purse.Won}"); nori = null; nn = null; cl = false; }
    void Sori(int k) { if (k == 0) bip(1800, 1600, .015f, .12f); else if (k == 1) bip(900, 1300, .06f, .14f); else bip(300, 260, .1f, .14f); }

    // ── 그리기 ── 단추는 그리면서 바로 눌렸나 봄
    static readonly Color32 Nam_ = C(24, 62, 140), Pa = C(54, 112, 214), Yeon = C(206, 226, 250), Hoe = C(150, 160, 180), Geom = C(24, 30, 48), Cho = C(70, 176, 90), Ju = C(244, 150, 50);
    bool Deul(float x, float y, float w, float h) => m.x >= x && m.y >= y && m.x < x + w && m.y < y + h;
    bool Danchu(int x, int y, int w, int h, string s, Color32 c, bool doe = true) { bool on = doe && Deul(x, y, w, h); var q = doe ? on ? Mix(c, Wh, .25f) : c : C(128, 136, 152); Fill(x, y, w, h, Mix(q, Bk, .45f)); Fill(x + 1, y + 1, w - 2, h - 2, q); Fill(x + 1, y + 1, w - 2, h / 3, Mix(q, Wh, .3f)); if (s != "") Gaun(s, x + w / 2, y + (h - 13) / 2, doe ? Wh : C(206, 210, 220), true); if (on && cl) { cl = false; Sori(1); return true; } return false; }
    void Ae(float x, float y, Color32 c, float b) { Fill(x - 7, y + 13, 15, 2, C(150, 176, 214)); Fill(x - 5, y + 9, 4, 5, Bk); Fill(x + 2, y + 9, 4, 5, Bk); Fill(x - 7, y + 1 - b, 15, 10, c); Disc(x - 8, y + 5 - b, 2.2f, Sk); Disc(x + 8, y + 5 - b, 2.2f, Sk); Disc(x, y - 6 - b, 9.5f, Sk); Disc(x, y - 9 - b, 9.2f, c); Fill(x - 9, y - 6 - b, 19, 3, Mix(c, Bk, .35f)); Fill(x - 8, y - 3 - b, 17, 5, Sk); Fill(x - 4, y - 3 - b, 2, 4, Bk); Fill(x + 3, y - 3 - b, 2, 4, Bk); }
    static string Won(int v) => v.ToString("#,0") + "원";
    protected override void Paint()
    {
        if (nori != null) { nori.Draw(); System.Array.Copy(nori.px, px, px.Length); cl = false; return; }
        var b = Iyagi.PcNae; bool dat = Iyagi.pcAlrim != null || sangjeom, c0 = cl; if (dat) cl = false; tip = ""; Grad(0, H, C(120, 176, 240), C(196, 224, 250)); for (int k = 0; k < 7; k++) { float x = (k * 43 + t * (5 + k)) % 280 - 12, y = H - Mathf.Repeat(t * (9 + k * 2) + k * 31, 210); Disc(x, y, 4 + k % 3 * 2, C(150, 200, 250)); } Fill(0, 0, W, 17, Nam_); Fill(0, 16, W, 1, Pa); if (b == null) Mok(); else Bang(b);
        if (dat) { cl = c0; Dim(.55f); if (Iyagi.pcAlrim != null) Alrim(); else Sangjeom(); } cl = false; Arrow(m);
    }
    void Mok()
    {
        Geulssi(Iyagi.PcGame[game] == "대포" ? "콩알대포 대기실" : "풍덩 대기실", 6, 2, Wh, true); var w_ = Won(Purse.Won); Geulssi(w_, W - 6 - Neolbi(w_), 2, Y_, true); Fill(6, 22, 244, 128, Nam_); Fill(7, 23, 242, 126, Wh); int y = 24, n = 0;
        foreach (var b in Iyagi.pcDa) { if (b.game != game || n++ > 5) continue; bool on = !b.jung && b.Su < 8 && Deul(7, y, 242, 20); Fill(8, y, 240, 20, on ? Yeon : n % 2 == 0 ? C(238, 244, 252) : Wh); Geulssi(b.no.ToString("000"), 12, y + 3, Hoe); Geulssi(Iyagi.PcJe[b.je], 38, y + 3, Geom); if (b.don > 0) Geulssi(b.don + "원", 122, y + 3, Ju); Geulssi(b.Su + "/8", 170, y + 3, Geom); Geulssi(b.jung ? "게임중" : "대기중", 204, y + 3, b.jung ? C(220, 70, 60) : Cho); if (on && cl) { cl = false; Sori(1); if (b.don > Purse.Won) Iyagi.pcAlrim = "돈이 모자랍니다"; else Iyagi.PcButak(1, b.no); } y += 21; }
        if (n == 0) Gaun("열린 방이 없습니다", W / 2, 80, Hoe); if (Danchu(6, 156, 84, 28, "방 만들기", Ju)) Iyagi.PcButak(0, game, rnd.Next(8)); if (Iyagi.PcKkikDoe(game) && Danchu(96, 156, 70, 28, "상점", Cho)) sangjeom = true; Geulssi("별명", 176, 156, Nam_); Geulssi(Iyagi.PcI(Iyagi.PcNa), 176, 170, Geom);
    }
    void Bang(PcB b)
    {
        bool jang = b.jang == Iyagi.PcNa; int na = b.Jari(Iyagi.PcNa); Geulssi(b.no.ToString("000"), 6, 2, C(150, 190, 250)); if (jang && Deul(30, 0, 120, 16) && cl) { cl = false; Sori(1); Iyagi.PcButak(9); } Geulssi(Iyagi.PcJe[b.je], 32, 2, jang && Deul(30, 0, 120, 16) ? Y_ : Wh, true); var w_ = Won(Purse.Won); Geulssi(w_, W - 6 - Neolbi(w_), 2, Y_, true);
        for (int k = 0; k < 8; k++)
        {
            var j = b.ja[k]; int x = 5 + k % 4 * 62, y = 20 + k / 4 * 53; bool on = Deul(x, y, 60, 51); Fill(x, y, 60, 51, j.id == Iyagi.PcNa ? Ju : Nam_); Fill(x + 1, y + 1, 58, 49, j.id == -3 ? C(120, 130, 150) : j.id == -1 ? C(168, 192, 226) : C(232, 239, 249)); var c = Saekkal[j.saek];
            if (j.id == -3) { Line(x + 20, y + 15, x + 40, y + 35, 1.4f, Hoe); Line(x + 40, y + 15, x + 20, y + 35, 1.4f, Hoe); } else if (j.id == -1) Gaun(jang && on ? "컴퓨터" : "빈자리", x + 30, y + 18, C(110, 136, 176));
            else { bool jb = j.jun || j.id == -2; Ae(x + 30, y + 21, c, jb ? Mathf.Abs(Mathf.Sin(t * 6 + k)) * 2 : 0); Gaun(Jareum(Iyagi.PcI(j.id), 58), x + 30, y + 36, Geom); if (j.id == b.jang) Pyo(x + 2, y + 2, "방장", Ju); else if (jb) Pyo(x + 2, y + 2, "준비", Cho); if (j.igim > 0) { var s = j.igim.ToString(); Geulssi(s, x + 56 - Neolbi(s), y + 24, C(214, 150, 20)); } if (jang && j.id >= 0 && j.id != b.jang && Iyagi.PcKkikDoe(game)) { bool xo = Deul(x + 46, y + 2, 12, 12); Fill(x + 46, y + 2, 12, 12, xo ? Rd : C(190, 120, 120)); Line(x + 49, y + 5, x + 54, y + 10, .6f, Wh); Line(x + 54, y + 5, x + 49, y + 10, .6f, Wh); if (xo) tip = "강퇴"; if (xo && cl) { cl = false; Sori(2); Iyagi.PcButak(5, k); } } }
            if (on && cl && jang && j.id < 0) { cl = false; Sori(1); Iyagi.PcButak(6, k); } if (on && cl && j.id == Iyagi.PcNa) { cl = false; Sori(1); Iyagi.PcButak(7); }
        }
        Fill(5, 128, 166, 60, Nam_); Fill(6, 129, 164, 58, C(16, 30, 72)); var g = Iyagi.pcGeul; for (int k = 0; k < 4; k++) { int q = g.Count - 4 + k; if (q < 0) continue; var (s, c) = g[q]; Geulssi(Jareum(s, 160), 9, 130 + k * 14, c == 1 ? Y_ : c == 2 ? Wh : c == 3 ? C(255, 130, 120) : C(150, 184, 236)); }
        bool da = true; foreach (var j in b.ja) if (j.id >= 0 && j.id != b.jang && !j.jun) da = false; bool don = Purse.Won >= b.don; if (jang) { if (Danchu(176, 128, 75, 22, "시작", Ju, da) && da) { if (don) Iyagi.PcButak(4); else Iyagi.pcAlrim = "돈이 모자랍니다"; } } else if (Danchu(176, 128, 75, 22, b.ja[na].jun ? "준비 취소" : "준비", b.ja[na].jun ? Hoe : Cho)) { if (don || b.ja[na].jun) Iyagi.PcButak(3); else Iyagi.pcAlrim = "돈이 모자랍니다"; }
        if (Danchu(176, 152, 75, 17, b.don > 0 ? "내기 " + b.don + "원" : "내기 없음", Pa, jang)) Iyagi.PcButak(8); if (Danchu(176, 171, 75, 17, "나가기", C(120, 130, 156))) Iyagi.PcButak(2); if (tip != "") { int w = Neolbi(tip) + 6; float x = Mathf.Min(m.x + 8, W - w - 2); Fill(x, m.y + 10, w, 15, Bk); Geulssi(tip, (int)x + 3, (int)m.y + 11, Wh); }
    }
    void Pyo(int x, int y, string s, Color32 c) { int w = Neolbi(s) + 2; Fill(x, y, w, 13, c); Geulssi(s, x + 1, y, Wh); }
    void Alrim() { string s = Iyagi.pcAlrim; int cut = Neolbi(s) > 170 ? s.IndexOf('!') + 1 : 0; Fill(38, 62, 180, 68, Nam_); Fill(39, 63, 178, 66, C(232, 238, 248)); Fill(39, 63, 178, 12, Pa); if (cut > 0) { Gaun(s.Substring(0, cut), W / 2, 78, C(214, 50, 40)); Gaun(s.Substring(cut + 1), W / 2, 92, Geom); } else Gaun(s, W / 2, 84, Geom); if (Danchu(100, 109, 56, 17, "확인", Ju)) Iyagi.pcAlrim = null; }
    void Sangjeom()
    {
        Fill(22, 26, 212, 142, Nam_); Fill(23, 27, 210, 140, C(232, 238, 248)); Fill(23, 27, 210, 15, Pa); Geulssi("상점", 29, 28, Wh, true); var w_ = Won(Purse.Won); Geulssi(w_, 228 - Neolbi(w_), 28, Y_, true); string[] n = { "강퇴반사", "슈퍼방장" }, s = { "쫓아낸 방장이 쫓겨남", "강퇴반사도 쫓아냄" }; for (int k = 0; k < 2; k++) { int y = 46 + k * 48, su = k == 0 ? Iyagi.pcBansa : Iyagi.pcSupe; Fill(28, y, 200, 44, Wh); Fill(31, y + 4, 36, 36, k == 0 ? C(255, 226, 150) : C(210, 224, 255)); Geurim(k, 49, y + 22); Geulssi(n[k] + (su > 0 ? "  " + su + "개" : ""), 73, y + 4, k == 0 ? C(206, 90, 20) : C(40, 80, 200)); Geulssi(Jareum(s[k], 150), 73, y + 16, Hoe); Geulssi(Iyagi.PcGap[k] + "원", 73, y + 29, Geom); if (Danchu(180, y + 26, 44, 16, "사기", Cho, Purse.Won >= Iyagi.PcGap[k])) { Purse.Money(-Iyagi.PcGap[k]); Iyagi.PcButak(10, k); } }
        if (Danchu(100, 146, 56, 17, "닫기", C(120, 130, 156))) sangjeom = false;
    }
    void Geurim(int k, float x, float y) { if (k == 0) { Disc(x, y, 13, C(226, 120, 30)); Disc(x, y, 11, C(250, 190, 70)); for (int i = -6; i < 5; i++) Fill(x + i, y - 4, 1, 3, Wh); for (int i = 0; i < 5; i++) Fill(x - 7 + i, y - 2.5f - i, 1, 1 + i * 2, Wh); for (int i = -4; i < 7; i++) Fill(x + i, y + 4, 1, 3, Wh); for (int i = 0; i < 5; i++) Fill(x + 7 - i, y + 5.5f - i, 1, 1 + i * 2, Wh); } else { Fill(x - 11, y + 4, 23, 7, C(230, 180, 40)); for (int i = 0; i < 3; i++) { float cx = x - 10 + i * 10.5f; for (int j = 0; j < 14; j++) Fill(cx - (13 - j) * .36f, y - 9 + j + (i == 1 ? -3 : 0), 1 + (13 - j) * .0f + j * .0f + (j) * .55f, 1, C(250, 206, 60)); Disc(cx, y - 11 + (i == 1 ? -3 : 0), 2.2f, Rd); } Fill(x - 11, y + 4, 23, 2, C(255, 232, 130)); } }

    // 시험할 때. 방이 있으면 들어가고 없으면 만듦. 다 모이면 시작
    int botP; void Bot()
    {
        if ((botT -= Time.deltaTime) > 0) return; botT = 1.1f; var b = Iyagi.PcNae; int na = Iyagi.PcNa; if (Iyagi.pcAlrim != null) { Iyagi.Note("알림 " + Iyagi.pcAlrim); Iyagi.pcAlrim = null; return; } string w = Iyagi.PcbW;
        if (b == null) { if (na == 1 && w != "" && Iyagi.pcBansa == 0 && botP == 0) { botP = 1; Iyagi.PcButak(10, 0); return; } if (na == 0 && w.Contains("super") && botP == 0) { botP = 1; Iyagi.PcButak(10, 1); return; } var q = Iyagi.pcDa.Find(x => x.game == game && !x.jung && x.Su < 8); if (q != null) Iyagi.PcButak(1, q.no); else if (na == 0 || botP > 20) Iyagi.PcButak(0, game, 4); else if (na > 0) botP += 10; return; }
        if (b.jang != na) { if (!b.ja[b.Jari(na)].jun) Iyagi.PcButak(3); else if (rnd.Next(3) == 0) Iyagi.PcButak(11, rnd.Next(5)); return; } if (w != "" && botP < 5 && b.Saram >= 2) { botP = 9; int k = b.Jari(1); if (k >= 0) { Iyagi.Note("강퇴 누름"); Iyagi.PcButak(5, k); return; } }
        bool da = true; foreach (var j in b.ja) if (j.id >= 0 && j.id != na && !j.jun) da = false; if (da && b.Saram >= Iyagi.pcbN) Iyagi.PcButak(4);
    }
}
#endif
