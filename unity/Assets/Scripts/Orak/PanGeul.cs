using System.Collections.Generic;
using UnityEngine;

// 오락기 화면에 찍는 5×7점 글자랑 순위표, 이름 넣기. 영어 글자랑 숫자만 있음
public abstract partial class Pan
{
    // 글자 하나에 두 자리씩 일곱 줄. 왼쪽 점이 16
    const string Geul_ = "A0E11111F111111 B1E11111E11111E C0E11101010110E D1E11111111111E E1F10101E10101F F1F10101E101010 G0E11101711110F H1111111F111111 I0E04040404040E J0702020202120C K11121418141211 L1010101010101F M111B1515111111 N11191513111111 O0E11111111110E P1E11111E101010 Q0E11111115120D R1E11111E141211 S0F10100E01011E T1F040404040404 U1111111111110E V11111111110A04 W11111115151B11 X11110A040A1111 Y11110A04040404 Z1F01020408101F 00E11131519110E 1040C040404040E 20E11010608101F 31F02040201110E 402060A121F0202 51F101E0101110E 60608101E11110E 71F010204080808 80E11110E11110E 90E11110F01020C .0000000000000C -0000001F000000 !04040404040004 <0204081F080402 _0000000000001F :000C0C000C0C00";
    static Dictionary<char, byte[]> geul; static byte[] Geul(char c) { if (geul == null) { geul = new Dictionary<char, byte[]>(); foreach (var s in Geul_.Split(' ')) { var b = new byte[7]; for (int i = 0; i < 7; i++) b[i] = System.Convert.ToByte(s.Substring(1 + i * 2, 2), 16); geul[s[0]] = b; } } return geul.TryGetValue(c, out var q) ? q : null; }
    public void Write(string s, int x, int y, Color32 c, int k = 1)
    {
        for (int pass = 0; pass < 2; pass++) { int X = x + (pass == 0 ? k : 0), Y = y + (pass == 0 ? k : 0); var col = pass == 0 ? Bk : c; foreach (var ch in s) { var b = Geul(ch); if (b != null) for (int j = 0; j < 7; j++) for (int i = 0; i < 5; i++) if ((b[j] >> (4 - i) & 1) != 0) Fill(X + i * k, Y + j * k, k, k, col); X += 6 * k; } }
    }
    public void WriteMid(string s, int y, Color32 c, int k = 1) => Write(s, (W - (s.Length * 6 - 1) * k) / 2, y, c, k);
    static readonly string[] Th = { "1ST", "2ND", "3RD", "4TH", "5TH" }; bool Blink => Mathf.Repeat(t, .5f) < .32f;
    public void Behind(float k = .22f) { Paint(); Dim(k); }

    // 순위표. me 줄은 깜빡임
    public void Board((string n, int s)[] b, int me = -1)
    {
        Behind(); WriteMid("RANKING", 14, Y_, 3); for (int i = 0; i < b.Length && i < 5; i++) { var c = i == me ? Blink ? Wh : Rd : i == 0 ? Y_ : Mix(Wh, C(110, 130, 190), i * .22f); int y = 52 + i * 26; Write(Th[i], 34, y, c, 2); Write(b[i].n, 98, y, c, 2); var s = b[i].s.ToString(); Write(s, 224 - s.Length * 12, y, c, 2); }
    }
    // 이름 세 글자. at은 고르고 있는 글자 자리(가로 열 개, 세로 세 줄)
    public const string Pick_ = "ABCDEFGHIJKLMNOPQRSTUVWXYZ.-!<";
    public void Entry(string n, int at, float left, int place, int score)
    {
        Behind(); WriteMid("ENTER YOUR NAME", 8, Y_, 2); WriteMid(Th[Mathf.Clamp(place, 0, 4)] + "  " + score, 28, Wh, 2); var tm = ((int)left).ToString(); Write(tm, W - 6 - tm.Length * 12, 28, left < 6 ? Rd : Wh, 2);
        for (int i = 0; i < 3; i++) { int x = 80 + i * 36; if (i < n.Length) Write(n[i].ToString(), x, 50, i == 0 ? Wh : Wh, 5); else if (i > n.Length || Blink) Fill(x, 81, 25, 4, i == n.Length ? Y_ : C(110, 130, 190)); }
        for (int i = 0; i < Pick_.Length; i++) { int x = 23 + i % 10 * 22, y = 104 + i / 10 * 26; if (i == at) { Fill(x - 5, y - 5, 20, 24, Blink ? Rd : C(150, 40, 40)); Frame(x - 6, y - 6, 22, 26, Y_); } Write(Pick_[i].ToString(), x, y, Wh, 2); }
    }
    // 기록 넘은 다음 잠깐
    public void Flash(string s) { if (Mathf.Repeat(t, .3f) < .2f) WriteMid(s, 60, Y_, 3); }
}
