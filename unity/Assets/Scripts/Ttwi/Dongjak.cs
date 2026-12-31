using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// 사람이 만든 동작을 읽어서 자세로 꺼내 줌. 동작은 blender/dongjak.py가 Resources/dongjak.txt에 적어 둔 것
// 자세 하나는 "처음 자세에서 뼈마다 얼마나 돌았나"(몸 기준)랑 발목 자리. 길이는 다리 길이를 1로 본 값
public class Jase
{
    public const int N = 12, Hips = 0, Spine = 1, Chest = 2, Head = 3, ArmU = 4, ArmL = 5, Hand = 6, Side = 3, Foot = 10;      // 팔은 ArmU + Side * i
    public Vector3 hip; public readonly Quaternion[] q = new Quaternion[N]; public readonly Vector3[] ankle = new Vector3[2], pole = new Vector3[2];
    public Jase() { for (int i = 0; i < N; i++) q[i] = Quaternion.identity; pole[0] = pole[1] = Vector3.forward; }
    public Jase Set(Jase a) { hip = a.hip; for (int i = 0; i < N; i++) q[i] = a.q[i]; for (int i = 0; i < 2; i++) { ankle[i] = a.ankle[i]; pole[i] = a.pole[i]; } return this; }
    public void To(Jase b, float k)
    {
        if (k <= 0) return; if (k >= 1) { Set(b); return; }
        hip = Vector3.Lerp(hip, b.hip, k); for (int i = 0; i < N; i++) q[i] = Quaternion.Slerp(q[i], b.q[i], k); for (int i = 0; i < 2; i++) { ankle[i] = Vector3.Lerp(ankle[i], b.ankle[i], k); pole[i] = Vector3.Slerp(pole[i], b.pole[i], k); }
    }
    static Quaternion M(Quaternion a) => new Quaternion(a.x, -a.y, -a.z, a.w); static Vector3 M(Vector3 v) => new Vector3(-v.x, v.y, v.z);
    // 왼쪽 오른쪽 뒤집은 것
    public Jase Flip(Jase a) { hip = M(a.hip); for (int i = 0; i < 4; i++) q[i] = M(a.q[i]); for (int i = 0; i < 3; i++) { q[4 + i] = M(a.q[7 + i]); q[7 + i] = M(a.q[4 + i]); } for (int i = 0; i < 2; i++) { q[Foot + i] = M(a.q[Foot + 1 - i]); ankle[i] = M(a.ankle[1 - i]); pole[i] = M(a.pole[1 - i]); } return this; }
}

public class Dongjak
{
    public float time, pace; Jase[] f; public int Jang => f.Length - 1;      // 한 번 도는 시간, 제자리에서 뛰는 원래 빠르기(다리 길이/초)
    static Dictionary<string, Dongjak> all;
    static string Geul()
    {
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-dongjak"); if (i > 0) return System.IO.File.ReadAllText(a[i + 1]);      // 다시 안 뽑고 새 동작을 볼 때
#endif
        return Resources.Load<TextAsset>("dongjak").text;
    }
    public static Dongjak Get(string n)
    {
        if (all == null)
        {
            all = new Dictionary<string, Dongjak>(); var L = Geul().Split('\n'); int i = 0; float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
            while (i < L.Length && L[i].Length > 1)
            {
                var h = L[i++].Split(' '); int k = int.Parse(h[1]); var d = new Dongjak { time = F(h[2]), pace = F(h[3]), f = new Jase[k] };
                for (int j = 0; j < k; j++)
                {
                    var c = L[i++].Split(' '); var p = d.f[j] = new Jase(); int a = 0; Vector3 V() { a += 3; return new Vector3(F(c[a - 3]), F(c[a - 2]), F(c[a - 1])); }
                    p.hip = V(); for (int b = 0; b < Jase.N; b++) { p.q[b] = new Quaternion(F(c[a]), F(c[a + 1]), F(c[a + 2]), F(c[a + 3])).normalized; a += 4; } for (int s = 0; s < 2; s++) { p.ankle[s] = V(); p.pole[s] = V().normalized; }
                }
                all[h[0]] = d;
            }
        }
        return all.TryGetValue(n, out var q) ? q : null;
    }
    public Jase Loop(float u, Jase to) => At(Mathf.Repeat(u, 1) * (f.Length - 1), to);
    // n번째 장. 사이는 이어 줌
    public Jase At(float n, Jase to) { n = Mathf.Clamp(n, 0, f.Length - 1); int i = Mathf.Min((int)n, f.Length - 2); to.Set(f[i]).To(f[i + 1], n - i); return to; }
}
