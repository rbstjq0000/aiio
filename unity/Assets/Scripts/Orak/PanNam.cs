using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 피시방에서 친구끼리 같은 게임을 할 때 쓰는 것. 방마다 한 사람(방장) 컴퓨터가 판을 돌리고(dori), 나머지는 제 것만 움직여서 보냄
// 방 만들고 들어가는 것은 Iyagi/PcBang.cs, 대기실 화면은 PanDaegi.cs
public class NamPyo { public int na, n; public bool dori; public string[] ireum; public byte[] saek, jong; }      // na 내 자리, jong 0 빈자리 1 사람 2 컴퓨터
public interface IPanNam
{
    void NamSijak(NamPyo p); void PanSseu(BinaryWriter w); void PanIlgi(BinaryReader r); void NaeSseu(BinaryWriter w); void NaeIlgi(int k, BinaryReader r); void Nagam(int k); bool NamKkeut { get; } int NamIgin { get; }      // Pan 판 전체(돌리는 쪽이 보냄), Nae 내 것만(돌리는 쪽에 보냄), Nagam 그 자리 사람이 나감, NamIgin 이긴 자리(-1 비김)
}

public abstract partial class Pan
{
    public virtual bool Dwiro() => false; public virtual void Kkeum() { } public virtual bool Anbakkum => false; public virtual bool Mukkim => false;      // Dwiro 그만 단추를 게임 안에서 썼으면 참, Kkeum 다른 것으로 넘어갈 때, Anbakkum 아래 안내를 바꿔야 하면 한 번 참, Mukkim 친구들이랑 하는 중이라 못 끊음
    public static readonly Color32[] Saekkal = { C(236, 70, 70), C(80, 120, 240), C(90, 190, 90), C(240, 190, 60), C(178, 96, 226), C(244, 132, 44), C(246, 136, 180), C(70, 200, 210) };
    // ── 아무 한글이나 찍기 ── 글자판은 blender/labels28.py
    const int Gc = 12, Gr = 14; static byte[] gpx; static int gpw, gph; static Dictionary<char, int> gat; static byte[] gne;
    static void Geulpan() { if (gat != null) return; gat = new Dictionary<char, int>(); gne = new byte[0]; var all = Resources.LoadAll<TextAsset>("Orak"); TextAsset png = null, txt = null; foreach (var q in all) if (q.name.StartsWith("geulja")) { var s = q.bytes; if (s.Length > 4 && s[0] == 0x89) png = q; else txt = q; } byte[] pb = png ? png.bytes : null; string ts = txt ? txt.text : null;
#if MAKCHA_TEST
        if (pb == null && File.Exists("C:/game/unity/Assets/Resources/Orak/geulja.bytes")) { pb = File.ReadAllBytes("C:/game/unity/Assets/Resources/Orak/geulja.bytes"); ts = File.ReadAllText("C:/game/unity/Assets/Resources/Orak/geulja.txt"); }
#endif
        if (pb == null || ts == null) return; var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(pb); var c = t.GetPixels32(); gpw = t.width; gph = t.height; gpx = new byte[c.Length]; for (int i = 0; i < c.Length; i++) gpx[i] = c[i].r; Object.Destroy(t); var l = ts.Replace("\r", "").Split('\n'); gne = new byte[l[0].Length]; for (int i = 0; i < l[0].Length; i++) { gat[l[0][i]] = i; char k = l[1][i]; gne[i] = (byte)(k <= '9' ? k - '0' : k - 'a' + 10); } }
    protected static int Neolbi(string s) { Geulpan(); int w = 0; foreach (var ch in s) w += gat.TryGetValue(ch, out int i) ? gne[i] : 6; return w; }
    protected static string Jareum(string s, int w) { string e = s.Length > 1 && char.IsDigit(s[s.Length - 1]) ? s.Substring(s.Length - 1) : ""; s = s.Substring(0, s.Length - e.Length); while (s.Length > 0 && Neolbi(s + e) > w) s = s.Substring(0, s.Length - 1); return s + e; }
    protected int Geulssi(string s, int x, int y, Color32 c, bool geurim = false)
    {
        if (geurim) Geulssi(s, x + 1, y + 1, Bk); Geulpan(); int jin = c.r + c.g + c.b < 330 ? 420 : 256; /* 밝은 바탕에 쓴 어두운 글씨는 화면이 번져서 가늘어 보이니 진하게 */ foreach (var ch in s) { if (!gat.TryGetValue(ch, out int g)) { x += 6; continue; } int gx = g % 64 * Gc, gy = g / 64 * Gr; for (int j = 0; j < Gr; j++) for (int i = 0; i < Gc; i++) { int a = gpx[(gph - 1 - gy - j) * gpw + gx + i]; if (a < 24) continue; a = a * jin >> 8; int X = x + i, Y = y + j; if ((uint)X >= W || (uint)Y >= H) continue; int o = (H - 1 - Y) * W + X; px[o] = a > 236 ? c : Color32.Lerp(px[o], c, a / 255f); } x += gne[g]; } return x;
    }
    // 하늘처럼 밝은 바탕 위의 글씨는 둘레를 다 둘러야 읽힘
    protected void Teduri(string s, int cx, int y, Color32 c) { int x = cx - Neolbi(s) / 2; var b = new Color32(22, 28, 46, 255); for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) if (u != 0 || v != 0) Geulssi(s, x + u, y + v, b); Geulssi(s, x, y, c); }
    protected void Gaun(string s, int cx, int y, Color32 c, bool geurim = false) => Geulssi(s, cx - Neolbi(s) / 2, y, c, geurim);
}
