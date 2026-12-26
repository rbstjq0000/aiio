using UnityEngine;

// 어느 장면에서나 꺼내 쓰는 조각 모음. Resources에 하나 있음. 만드는 건 BuildPlaces.Pack()
public class Stuff : ScriptableObject
{
    public Mesh[] goods, bird, basic; public Material goodsMat, birdMat, filmMat, plainMat, puffMat; static Stuff one;
    public static Stuff One => one ? one : one = Resources.Load<Stuff>("Stuff");
    public Mesh Goods(string n) => System.Array.Find(goods, m => m.name == n); public Mesh Bird(string n) => System.Array.Find(bird, m => m.name == n);
    public Mesh Ball => basic[0]; public Mesh Rod => basic[1];      // 지름 1짜리 공, 지름 1 높이 2짜리 통
    static readonly System.Collections.Generic.Dictionary<Color32, Material> tint = new System.Collections.Generic.Dictionary<Color32, Material>();
    public Material Plain(Color32 c, float smooth = .6f) { if (!tint.TryGetValue(c, out var m) || !m) { tint[c] = m = new Material(plainMat); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); } return m; }

    // 조각 가르기. keep이 참인 세모만 남김
    public static Mesh Cut(Mesh g, System.Func<Vector3, bool> keep) { var v = g.vertices; var t = g.triangles; var o = new System.Collections.Generic.List<int>(); for (int i = 0; i < t.Length; i += 3) if (keep((v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3)) { o.Add(t[i]); o.Add(t[i + 1]); o.Add(t[i + 2]); } var m = Instantiate(g); m.triangles = o.ToArray(); m.RecalculateBounds(); return m; }
}
