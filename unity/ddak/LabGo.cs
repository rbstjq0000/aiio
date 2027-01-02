using System; using UnityEngine;
// 고무 딱지 한 번 치면 넘어가나. 가로는 제일 좋은 자리에서 벗어난 mm, 세로는 민 세기. ./ruleab.sh 나갈폴더 ddak/LabGo.cs Assets/Scripts/Ddak/Rule.cs -- 판수
static class Lab
{
    static void Main(string[] a)
    {
        int N = a.Length > 0 ? int.Parse(a[0]) : 30;
        foreach (float gap in new[] { .5f, .75f, 1f }) { Console.WriteLine($"벌어짐 {gap}"); foreach (float pw in new[] { .2f, .35f, .5f, .7f, .92f }) { string s = $"  세기 {pw:0.00}"; foreach (int mm in new[] { 0, 8, 16, 24, 32, 40 }) { int n = 0; float q = 0; var r = new System.Random(5); for (int i = 0; i < N; i++) { var ru = new Rule((uint)(i * 77 + 5), new[] { new Card(6 + r.Next(5)) }, new[] { new Card(6 + r.Next(5)) }); ru.Lay(1, 1); ru.gap = gap; float an = (float)r.NextDouble() * 6.28f; var h = ru.Guess(0, ru.Best + new Vector2(Mathf.Cos(an), Mathf.Sin(an)) * mm * .001f, Rule.Hold(pw)); if (h.flip) n++; q += h.q; } s += $"{100 * n / N,5}%({q / N:0.00})"; } Console.WriteLine(s); } }
    }
}
static class Pad { public static Vector2 Aim(float dt) => default; public static int Wheel => 0; }
// 유니티 안에서만 도는 회전 셈을 대신함. Rule.cs의 Quaternion을 Qn으로 바꿔 묶음(labgo.sh)
public struct Qn
{
    public float x, y, z, w; public Qn(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } public static Qn identity => new Qn(0, 0, 0, 1);
    public static Qn AngleAxis(float d, Vector3 a) { a = a.normalized; float h = d * Mathf.Deg2Rad / 2, s = Mathf.Sin(h); return new Qn(a.x * s, a.y * s, a.z * s, Mathf.Cos(h)); }
    public static Qn Euler(float x, float y, float z) => AngleAxis(y, Vector3.up) * AngleAxis(x, Vector3.right) * AngleAxis(z, Vector3.forward);
    public static Qn Inverse(Qn q) => new Qn(-q.x, -q.y, -q.z, q.w); public void Normalize() { float m = Mathf.Sqrt(x * x + y * y + z * z + w * w); x /= m; y /= m; z /= m; w /= m; }
    public static Qn operator *(Qn a, Qn b) => new Qn(a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y, a.w * b.y + a.y * b.w + a.z * b.x - a.x * b.z, a.w * b.z + a.z * b.w + a.x * b.y - a.y * b.x, a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
    public static Vector3 operator *(Qn q, Vector3 v) { var u = new Vector3(q.x, q.y, q.z); var t = 2 * Vector3.Cross(u, v); return v + q.w * t + Vector3.Cross(u, t); }
}
