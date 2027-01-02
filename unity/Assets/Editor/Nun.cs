using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 천막, 나뭇잎, 간판처럼 부딪히지는 않는데 눈에는 보이는 것들. 장면마다 20센티 칸으로 나눠 뭐가 있는 칸을 적어 둠. 이야기 카메라가 그 속에 들어가거나 뒤에 숨지 않게 하려는 것
public static class Nun
{
    const float C = .2f, Y0 = .12f; const int NY = 30;
    static string Out(string s) => $"Assets/Resources/Baeu/nun{s}.bytes";
    public static void Ready(bool force = false)
    {
        foreach (var s in new[] { "Super", "Mun", "Gyo", "Nol", "Dan", "Jip", "Oh", "Pc", "Un", "Geori", "Sangga", "Danji" }) { var p = $"Assets/Scenes/{s}.unity"; if (!File.Exists(p) || !force && File.Exists(Out(s)) && File.GetLastWriteTimeUtc(Out(s)) > File.GetLastWriteTimeUtc(p)) continue; One(s, p); } { const string f = "Assets/Resources/Eol/Nori.prefab"; if (force || !File.Exists(Out("Nori")) || File.GetLastWriteTimeUtc(Out("Nori")) < File.GetLastWriteTimeUtc(f)) One("Nori", f); } AssetDatabase.Refresh();
    }
    // 이것만 돌리기. ./shot.sh nun -
    public static void Run() { int code = 0; try { Ready(true); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    static void One(string s, string path)
    {
        var b = new Bounds(); bool any = false; if (path.EndsWith(".prefab")) { EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path)); b = new Bounds(new Vector3(2.5f, 0, .5f), new Vector3(19, 0, 15)); any = true; } else EditorSceneManager.OpenScene(path, OpenSceneMode.Single); foreach (var t in Object.FindObjectsByType<Thing>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { var q = t.transform.position; if (!any) { b = new Bounds(q, Vector3.zero); any = true; } else b.Encapsulate(q); } b.Expand(14); if (s == "Danji") b = new Bounds(new Vector3(-1, 0, 19.5f), new Vector3(46, 0, 56)); if (s == "Sangga") b = new Bounds(new Vector3(-15.5f, 0, 13.2f), new Vector3(67, 0, 52.6f));
        float x0 = Mathf.Max(b.min.x, b.center.x - 34), z0 = Mathf.Max(b.min.z, b.center.z - 34); int nx = Mathf.Min(340, Mathf.CeilToInt(b.size.x / C)), nz = Mathf.Min(340, Mathf.CeilToInt(b.size.z / C)); var area = new float[nx * NY * nz]; long tri = 0;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            var mf = r.GetComponent<MeshFilter>(); if (!r.enabled || !mf || !mf.sharedMesh || r.GetComponentInParent<FolkAnim>() || r.GetComponentInParent<Ajeossi>()) continue; var rb = r.bounds; if (rb.max.x < x0 || rb.min.x > x0 + nx * C || rb.max.z < z0 || rb.min.z > z0 + nz * C || rb.max.y < Y0 || rb.min.y > Y0 + NY * C) continue;
            var ms = r.sharedMaterials; var m = r.localToWorldMatrix; using var da = MeshUtility.AcquireReadOnlyMeshData(mf.sharedMesh); var d = da[0]; if (d.vertexCount == 0 || !d.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Position)) continue; var v = new Unity.Collections.NativeArray<Vector3>(d.vertexCount, Unity.Collections.Allocator.Temp); d.GetVertices(v);
            for (int k = 0; k < d.subMeshCount; k++)
            {
                var mat = ms.Length == 0 ? null : ms[Mathf.Min(k, ms.Length - 1)]; if (mat && mat.renderQueue >= 2900) continue; int n = d.GetSubMesh(k).indexCount; var ix = new Unity.Collections.NativeArray<int>(n, Unity.Collections.Allocator.Temp); d.GetIndices(ix, k);
                for (int i = 0; i + 2 < n; i += 3)
                {
                    var p0 = m.MultiplyPoint3x4(v[ix[i]]); var p1 = m.MultiplyPoint3x4(v[ix[i + 1]]); var p2 = m.MultiplyPoint3x4(v[ix[i + 2]]); float lo = Mathf.Min(p0.y, Mathf.Min(p1.y, p2.y)), hi = Mathf.Max(p0.y, Mathf.Max(p1.y, p2.y)); if (hi < Y0 || lo > Y0 + NY * C) continue; if (Mathf.Max(p0.x, Mathf.Max(p1.x, p2.x)) < x0 || Mathf.Min(p0.x, Mathf.Min(p1.x, p2.x)) > x0 + nx * C || Mathf.Max(p0.z, Mathf.Max(p1.z, p2.z)) < z0 || Mathf.Min(p0.z, Mathf.Min(p1.z, p2.z)) > z0 + nz * C) continue;
                    float a = Vector3.Cross(p1 - p0, p2 - p0).magnitude * .5f; if (a < 1e-8f) continue; tri++; float len = Mathf.Max((p1 - p0).magnitude, Mathf.Max((p2 - p0).magnitude, (p2 - p1).magnitude)); int g = Mathf.Clamp(Mathf.CeilToInt(len / (C * .5f)), 1, 400); float each = a / (g * g);
                    for (int y = 0; y < g; y++) for (int x = 0; x < 2 * (g - y) - 1; x++) { float u, w; if (x % 2 == 0) { u = (x / 2 + .3333f) / g; w = (y + .3333f) / g; } else { u = (x / 2 + .6667f) / g; w = (y + .6667f) / g; } var q = p0 + (p1 - p0) * u + (p2 - p0) * w; int cx = (int)((q.x - x0) / C), cy = (int)((q.y - Y0) / C), cz = (int)((q.z - z0) / C); if (q.x < x0 || q.y < Y0 || q.z < z0 || cx >= nx || cy >= NY || cz >= nz) continue; area[(cz * nx + cx) * NY + cy] += each; }
                }
                ix.Dispose();
            }
            v.Dispose();
        }
        var bit = new byte[(area.Length + 7) / 8]; int on = 0; for (int i = 0; i < area.Length; i++) if (area[i] > .010f) { bit[i >> 3] |= (byte)(1 << (i & 7)); on++; } using (var f = new BinaryWriter(File.Create(Out(s)))) { f.Write(x0); f.Write(Y0); f.Write(z0); f.Write(C); f.Write(nx); f.Write(NY); f.Write(nz); f.Write(bit); } Debug.Log($"[Nun] {s} {nx}x{NY}x{nz} 칸 {on}, 세모 {tri / 1000}천");
    }
}
