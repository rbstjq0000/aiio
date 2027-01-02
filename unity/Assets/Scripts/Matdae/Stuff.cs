using UnityEngine;

// 어느 장면에서나 꺼내 쓰는 조각 모음. Resources에 하나 있음. 만드는 건 BuildPlaces.Pack()
public class Stuff : ScriptableObject
{
    public Mesh[] goods, bird, basic, chua, chub, chuc, chud, chue, chuf, chug, nolx, gyox, jorip, unq, geoq, jeonx, jna, jnb, jnc, rcx, rbx, dlx, gnx; public Material jnaMat, jnbMat, jncMat, rcxMat, rbxMat, dlxMat, gnxMat, chuaMat, chubMat, chucMat, chudMat, chueMat, chufMat, chugMat, nolxMat, gyoxMat, joripMat, unqMat, geoqMat, jeonxMat, teulMat, fluff, sandMat, quilt, star; public Material goodsMat, birdMat, filmMat, plainMat, puffMat, bubMat; public Texture2D packs, pan, jang, bags, jipb, yagwang, sinmun, gige, teul, jorp; public TextAsset panRects; static Stuff one;
    public static Stuff One => one ? one : one = Resources.Load<Stuff>("Stuff");
    public Mesh Goods(string n) => System.Array.Find(goods, m => m.name == n); public Mesh Bird(string n) => System.Array.Find(bird, m => m.name == n);
    public Mesh Ball => basic[0]; public Mesh Rod => basic[1];      // 지름 1짜리 공, 지름 1 높이 2짜리 통
    static readonly System.Collections.Generic.Dictionary<Color32, Material> tint = new System.Collections.Generic.Dictionary<Color32, Material>();
    public Material Plain(Color32 c, float smooth = .6f) { if (!tint.TryGetValue(c, out var m) || !m) { tint[c] = m = new Material(plainMat); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); } return m; }

    // 추억 물건(blender/chu.py). 이름만 대면 어느 묶음인지 찾아서 하나 만듦
    public Mesh Chu(string n, out Material m) { foreach (var (l, q) in new[] { (chua, chuaMat), (chub, chubMat), (chuc, chucMat), (chud, chudMat), (chue, chueMat), (chuf, chufMat), (chug, chugMat), (nolx, nolxMat), (gyox, gyoxMat), (jorip, joripMat), (unq, unqMat), (geoq, geoqMat), (jeonx, jeonxMat), (jna, jnaMat), (jnb, jnbMat), (jnc, jncMat), (rcx, rcxMat), (rbx, rbxMat), (dlx, dlxMat), (gnx, gnxMat) }) if (l != null) { var g = System.Array.Find(l, x => x.name == n); if (g) { m = q; return g; } } m = null; Debug.LogError("추억 물건 없음: " + n); return null; }
    public Transform Make(string n, Transform up = null, float k = 1) { var g = new GameObject(n); g.transform.SetParent(up, false); g.transform.localScale = Vector3.one * k; g.AddComponent<MeshFilter>().sharedMesh = Chu(n, out var m); g.AddComponent<MeshRenderer>().sharedMaterial = m; return g.transform; }

    // 구워 둔 큰 덩어리에서 want가 고른 세모만 떼어 따로 움직이는 조각으로 만듦. 구운 빛은 그대로 따라감
    public static Transform[] Carve(MeshFilter f, params System.Func<Vector3, bool>[] want) => Carve(f, want.Length, (i, c) => { for (int j = 0; j < want.Length; j++) if (want[j](c)) return j; return -1; });
    // which(세모 번호, 한가운데)가 몇 번째 조각인지 정함. 안 떼면 -1
    public static Transform[] Carve(MeshFilter f, int count, System.Func<int, Vector3, int> which)
    {
        var src = f.sharedMesh; if (!src || !src.isReadable) { Debug.LogError("못 떼어 냄: " + f.name); return null; } var v = src.vertices; var n = src.normals; var tg = src.tangents; var uv = src.uv; var uv2 = src.uv2; var t = src.triangles; var rest = new System.Collections.Generic.List<int>(t.Length); var pick = new System.Collections.Generic.List<int>[count]; for (int i = 0; i < count; i++) pick[i] = new System.Collections.Generic.List<int>(); var m = f.transform.localToWorldMatrix; var w = new Vector3[v.Length]; for (int i = 0; i < v.Length; i++) w[i] = m.MultiplyPoint3x4(v[i]);
        for (int i = 0; i < t.Length; i += 3) { var c = (w[t[i]] + w[t[i + 1]] + w[t[i + 2]]) / 3; int k = which(i, c); var l = k < 0 ? rest : pick[k]; l.Add(t[i]); l.Add(t[i + 1]); l.Add(t[i + 2]); }
        var body = Instantiate(src); body.SetTriangles(rest, 0); f.sharedMesh = body; var o = new Transform[count]; var r0 = f.GetComponent<MeshRenderer>();
        for (int j = 0; j < count; j++)
        {
            var map = new System.Collections.Generic.Dictionary<int, int>(); var id = new System.Collections.Generic.List<int>(); var tr = new int[pick[j].Count]; for (int i = 0; i < tr.Length; i++) { int q = pick[j][i]; if (!map.TryGetValue(q, out int z)) { map[q] = z = id.Count; id.Add(q); } tr[i] = z; }
            var g = new Mesh { indexFormat = id.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; g.vertices = id.ConvertAll(q => v[q]).ToArray(); g.normals = id.ConvertAll(q => n[q]).ToArray(); if (tg.Length > 0) g.tangents = id.ConvertAll(q => tg[q]).ToArray(); g.uv = id.ConvertAll(q => uv[q]).ToArray(); if (uv2.Length > 0) g.uv2 = id.ConvertAll(q => uv2[q]).ToArray(); g.triangles = tr; g.RecalculateBounds();
            var x = new GameObject(f.name + " 조각" + j); x.transform.SetPositionAndRotation(f.transform.position, f.transform.rotation); x.transform.localScale = f.transform.lossyScale; x.AddComponent<MeshFilter>().sharedMesh = g; var r = x.AddComponent<MeshRenderer>(); r.sharedMaterials = r0.sharedMaterials; r.lightmapIndex = r0.lightmapIndex; r.lightmapScaleOffset = r0.lightmapScaleOffset; r.shadowCastingMode = r0.shadowCastingMode; o[j] = x.transform;
        }
        return o;
    }

    // 조각 가르기. keep이 참인 세모만 남김
    public static Mesh Cut(Mesh g, System.Func<Vector3, bool> keep) { var v = g.vertices; var t = g.triangles; var o = new System.Collections.Generic.List<int>(); for (int i = 0; i < t.Length; i += 3) if (keep((v[t[i]] + v[t[i + 1]] + v[t[i + 2]]) / 3)) { o.Add(t[i]); o.Add(t[i + 1]); o.Add(t[i + 2]); } var m = Instantiate(g); m.triangles = o.ToArray(); m.RecalculateBounds(); return m; }
}
