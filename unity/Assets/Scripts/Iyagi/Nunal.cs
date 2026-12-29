using UnityEngine;

// 눈에 보이는 것이 있는 칸. 천막이나 나뭇잎처럼 안 부딪히는 것까지 카메라가 알게 함. 칸은 Editor/Nun.cs가 장면마다 미리 적어 둠
public static class Nunal
{
    static string scene = ""; static byte[] bit; static float x0, y0, z0, c; static int nx, ny, nz;
    public static void Load(string s)
    {
        if (s == scene) return; scene = s; bit = null; var t = Resources.Load<TextAsset>("Baeu/nun" + s); if (!t) return; var b = t.bytes; if (b.Length < 28) return; x0 = System.BitConverter.ToSingle(b, 0); y0 = System.BitConverter.ToSingle(b, 4); z0 = System.BitConverter.ToSingle(b, 8); c = System.BitConverter.ToSingle(b, 12); nx = System.BitConverter.ToInt32(b, 16); ny = System.BitConverter.ToInt32(b, 20); nz = System.BitConverter.ToInt32(b, 24); bit = new byte[b.Length - 28]; System.Array.Copy(b, 28, bit, 0, bit.Length); Resources.UnloadAsset(t);
    }
    static bool At(int x, int y, int z) { if (x < 0 || y < 0 || z < 0 || x >= nx || y >= ny || z >= nz) return false; int i = (z * nx + x) * ny + y; return (bit[i >> 3] & 1 << (i & 7)) != 0; }
    public static bool Full(Vector3 p) => bit != null && At(Mathf.FloorToInt((p.x - x0) / c), Mathf.FloorToInt((p.y - y0) / c), Mathf.FloorToInt((p.z - z0) / c));
    // 이 자리 둘레에 뭐가 있나
    public static bool Near(Vector3 p, float r = .20f) { if (bit == null) return false; for (int i = 0; i < 27; i++) if (Full(p + new Vector3(i % 3 - 1, i / 3 % 3 - 1, i / 9 - 1) * r)) return true; return false; }
    // 여기서 이쪽으로 얼마나 갈 수 있나. 바로 옆은 안 봄
    public static float Far(Vector3 from, Vector3 way, float far) { if (bit == null) return far; int hit = 0; for (float t = .6f; t < far + .25f; t += c * .45f) if (Full(from + way * t)) { if (++hit > 1) return Mathf.Max(.6f, t - .42f); } else hit = 0; return far; }
    // 카메라(a)에서 얼굴(b)까지 사이에 뭐가 있나. 얼굴 바로 둘레는 안 봄
    public static bool Between(Vector3 a, Vector3 b, float skip = .34f) { if (bit == null) return false; var d = b - a; float n = d.magnitude; d /= Mathf.Max(.001f, n); int hit = 0; for (float t = .05f; t < n - skip; t += c * .45f) if (Full(a + d * t)) { if (++hit > 1) return true; } else hit = 0; return false; }
}
