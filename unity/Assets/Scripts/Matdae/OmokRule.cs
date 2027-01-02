using System.Collections.Generic;
using UnityEngine;

// 오목 규칙이랑 두는 머리. 13줄. 다섯이 이어지면 끝(여섯도 됨). 삼삼은 됨. 화면은 모름
public class OmokRule
{
    public const int N = 13; public readonly int[] c = new int[N * N]; public readonly List<int> line = new List<int>(); public int count; static readonly int[] DX = { 1, 0, 1, 1 }, DY = { 0, 1, 1, -1 };      // 0 빈 데, 1 나, 2 덕배
    public int At(int x, int y) => x < 0 || y < 0 || x >= N || y >= N ? 3 : c[y * N + x]; public void Clear() { System.Array.Clear(c, 0, c.Length); line.Clear(); count = 0; }
    public void Put(int i, int who) { c[i] = who; count++; } public void Take(int i) { if (c[i] != 0) { c[i] = 0; count--; } }
    // 그 자리에서 이어진 다섯을 line에 담음
    public bool Five(int i) { int x = i % N, y = i / N, w = c[i]; if (w == 0) return false; for (int d = 0; d < 4; d++) { line.Clear(); int a = x, b = y; while (At(a - DX[d], b - DY[d]) == w) { a -= DX[d]; b -= DY[d]; } while (At(a, b) == w) { line.Add(b * N + a); a += DX[d]; b += DY[d]; } if (line.Count >= 5) return true; } line.Clear(); return false; }
    // 여기 두면 그 줄이 뭐가 되나. 5 다섯, 4 열린 사, 3 막힌 사, 2 열린 삼, 1 막힌 삼이랑 열린 이
    int Kind(int x, int y, int d, int w, out float v)
    {
        int a1 = 0, a2 = 0, b1 = 0, b2 = 0; while (At(x + DX[d] * (a1 + 1), y + DY[d] * (a1 + 1)) == w) a1++; while (At(x - DX[d] * (a2 + 1), y - DY[d] * (a2 + 1)) == w) a2++; int s = 1 + a1 + a2; bool o1 = At(x + DX[d] * (a1 + 1), y + DY[d] * (a1 + 1)) == 0, o2 = At(x - DX[d] * (a2 + 1), y - DY[d] * (a2 + 1)) == 0;
        if (o1) while (At(x + DX[d] * (a1 + 2 + b1), y + DY[d] * (a1 + 2 + b1)) == w) b1++; if (o2) while (At(x - DX[d] * (a2 + 2 + b2), y - DY[d] * (a2 + 2 + b2)) == w) b2++; bool f1 = o1 && b1 == 0 && At(x + DX[d] * (a1 + 2), y + DY[d] * (a1 + 2)) == 0, f2 = o2 && b2 == 0 && At(x - DX[d] * (a2 + 2), y - DY[d] * (a2 + 2)) == 0; int g = s + Mathf.Max(b1, b2);
        v = 0; if (s >= 5) { v = 100000; return 5; } if (s == 4 && o1 && o2) { v = 12000; return 4; } if (s == 4 && (o1 || o2) || g >= 4) { v = 2600; return 3; } if (s == 3 && o1 && o2 && (f1 || f2)) { v = 1500; return 2; } if (g == 3 && o1 && o2 && (b1 > 0 ? At(x + DX[d] * (a1 + 2 + b1), y + DY[d] * (a1 + 2 + b1)) == 0 : At(x - DX[d] * (a2 + 2 + b2), y - DY[d] * (a2 + 2 + b2)) == 0)) { v = 1250; return 2; } if (g == 3 && (o1 || o2)) { v = 170; return 1; } if (s == 2 && o1 && o2) { v = f1 && f2 ? 130 : 70; return 1; } if (g == 2 && o1 && o2) { v = 80; return 1; } v = (o1 ? 8 : 0) + (o2 ? 8 : 0); return 0;
    }
    public float Worth(int i, int w, out int best) { int x = i % N, y = i / N; float s = 0; best = 0; int three = 0, four = 0; for (int d = 0; d < 4; d++) { int k = Kind(x, y, d, w, out float v); s += v; best = Mathf.Max(best, k); if (k == 2) three++; if (k == 3) four++; } if (four >= 2 || four == 1 && three >= 1) { s += 9000; best = Mathf.Max(best, 4); } else if (three >= 2) s += 5200; return s; }
    // 제일 나은 자리. blind는 상대 것을 못 볼 때가 있는 정도, loose는 아무 데나 두는 정도
    public int Think(int w, float blind, float loose, System.Func<float> rnd, int skip = -1)
    {
        int best = -1; float top = -1; if (count == 0) return N * (N / 2) + N / 2; bool miss = rnd() < blind; for (int i = 0; i < N * N; i++)
        {
            if (c[i] != 0 || i == skip) continue; int x = i % N, y = i / N; bool by = false; for (int a = -2; a <= 2 && !by; a++) for (int b = -2; b <= 2; b++) { int q = At(x + a, y + b); if (q == 1 || q == 2) { by = true; break; } } if (!by) continue; float mine = Worth(i, w, out int k0), his = Worth(i, 3 - w, out int k1); if (k1 == 5) his = miss && rnd() < .22f ? 60 : 60000; else if (miss && k1 >= 2) his *= .04f; else if (k1 >= 4) his *= .55f; float s = mine * 1.08f + his * .86f; s *= 1 + (rnd() - .5f) * loose; s -= (Mathf.Abs(x - N / 2) + Mathf.Abs(y - N / 2)) * .6f; if (s > top) { top = s; best = i; }
        }
        if (best < 0) for (int i = 0; i < N * N; i++) if (c[i] == 0 && i != skip) return i;      // 쓸 만한 데가 없으면 빈칸 아무 데나
        return best;
    }
}
