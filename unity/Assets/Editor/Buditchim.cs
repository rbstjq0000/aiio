using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 공이랑 장난감이 부딪히는 맵 모양(Resources/Buditchim/<장면>.asset). ./shot.sh buditchim - Mun,Super,Dan,Nori
// 보이는 모형을 그대로 모아서 8mm~3cm 칸으로 뭉뚱그림(세모가 많은 것일수록 성기게. 과자 진열대 같은 것). 평평한 땅은 막는 상자가 맡으니 뺌(이음매에서 공이 튀어서). 도는 것, 흔들리는 것, 풀, 사람도 뺌
public static class Buditchim
{
    const float Nopi = 3.4f; static readonly string[] Ppae = { "뺑뺑이", "그네", "시소", "나무", "풀", "neH", "먼 땅", "앞길", "하늘", "비눗방울" };
    public static void Run()
    {
        int code = 0; try { System.IO.Directory.CreateDirectory("Assets/Resources/Buditchim"); var only = Shot.Arg("only", "all"); foreach (var n in only == "all" ? new[] { "Mun", "Super", "Sangga", "Dan", "Un", "Nori", "Danji", "DanjiGi" } : only.Split(',')) Gupgi(n); AssetDatabase.SaveAssets(); } catch (System.Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }
    static void Gupgi(string n)
    {
        bool nori = n == "Nori"; if (nori) { EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Eol/Nori.prefab")); } else EditorSceneManager.OpenScene($"Assets/Scenes/{(n == "DanjiGi" ? "Danji" : n)}.unity"); if (n == "Un") { foreach (var u in new[] { "unT", "unB" }) { string q = $"Assets/Art/{u}/{u}.fbx"; if (AssetImporter.GetAtPath(q) is ModelImporter { isReadable: false }) AssetDatabase.ImportAsset(q, ImportAssetOptions.ForceUpdate); } BuildPlaces.Loosen(); EditorSceneManager.SaveOpenScenes(); UnGeot.Geodgi(); foreach (var ch in new[] { "꾸밈", "응원석", "순서표" }) { var cg = GameObject.Find(ch); if (cg) cg.SetActive(false); } }      // 동네에서는 운동회 물건을 치움(DongUn.cs)
        Physics.SyncTransforms();
        // 걸어 다니는 데. 길목이랑 사람 자리를 다 담고 조금 넉넉하게
        var teul = new Bounds(nori ? new Vector3(2.5f, 0, 1) : new Vector3(0, 0, 3), nori ? new Vector3(25, 9, 20) : new Vector3(20, 9, 18)); if (!nori) foreach (var r in Object.FindObjectsByType<Road>(FindObjectsSortMode.None)) if (r.gameObject.activeInHierarchy) teul.Encapsulate(new Bounds(r.transform.position, new Vector3(5, 5, 5))); if (n == "Sangga") { teul.Encapsulate(new Bounds(new Vector3(0, 0, 26.6f), new Vector3(32, 6, 25.5f))); teul.Encapsulate(new Bounds(new Vector3(-15, 0, -5), new Vector3(66, 6, 15))); } if (n.StartsWith("Danji")) teul = new Bounds(new Vector3(-1, 0, 19.3f), new Vector3(44.5f, 9, 53)); if (n == "Dan") teul.Encapsulate(new Bounds(new Vector3(-10, 0, 6), new Vector3(16, 6, 14)));
        var cheon = n == "Sangga" ? new Bounds(new Vector3(7.475f, 3.2f, 29.2f), new Vector3(.37f, 1.3f, 7.6f)) : default;      // 널어 둔 빨래. 몸도 공도 지나감
        var jari = new Dictionary<Vector3Int, int>(); var vs = new List<Vector3>(); var ts = new List<int>(); var seen = new HashSet<(int, int, int)>(); int all = 0, mo = 0; var keun = new List<(string, int)>();
        foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
        {
            var r = f.GetComponent<MeshRenderer>(); if (!f.sharedMesh || !r || !r.enabled || !f.gameObject.activeInHierarchy || !r.bounds.Intersects(teul) || r.bounds.min.y > Nopi || f.GetComponentInParent<FolkAnim>() || f.GetComponentInParent<Animator>() && f.GetComponentInParent<SkinnedMeshRenderer>()) continue; bool out_ = false; for (var t = f.transform; t; t = t.parent) if (Ppae.Contains(t.name) || t.GetComponent<Loose>()) out_ = true; if (n.StartsWith("Danji")) { bool gigu = false; for (var t = f.transform; t; t = t.parent) gigu |= t.name == "기구"; if (gigu != (n == "DanjiGi")) continue; } if (out_) continue;
            var ms = r.sharedMaterials; var m = f.sharedMesh; var v = m.vertices; var mt = f.transform.localToWorldMatrix; for (int i = 0; i < v.Length; i++) v[i] = mt.MultiplyPoint3x4(v[i]); int se = 0; for (int s = 0; s < m.subMeshCount; s++) if (m.GetTopology(s) == MeshTopology.Triangles) se += (int)m.GetIndexCount(s) / 3; float kan = se > 60000 ? .032f : se > 25000 ? .022f : se > 9000 ? .014f : .008f; int was = ts.Count; bool gi = mt.determinant < 0;
            for (int s = 0; s < m.subMeshCount; s++)
            {
                if (m.GetTopology(s) != MeshTopology.Triangles || s < ms.Length && ms[s] && (ms[s].renderQueue > 2450 || ms[s].IsKeywordEnabled("_ALPHATEST_ON"))) continue; var tr = m.GetTriangles(s); for (int i = 0; i < tr.Length; i += 3)
                {
                    Vector3 a = v[tr[i]], b = v[tr[i + (gi ? 2 : 1)]], c = v[tr[i + (gi ? 1 : 2)]]; all++; var mid = (a + b + c) / 3; if (Mathf.Min(a.y, Mathf.Min(b.y, c.y)) > Nopi || !teul.Contains(new Vector3(mid.x, 0, mid.z)) || Mathf.Max(a.y, Mathf.Max(b.y, c.y)) < .012f || cheon.Contains(mid)) continue; var nm = Vector3.Cross(b - a, c - a); if (nm.y > nm.magnitude * .985f && Ttang(mid)) continue;
                    Vector3 Snap(Vector3 p) => (Vector3)Vector3Int.RoundToInt(p / kan) * kan; int A = Jari(Snap(a)), B = Jari(Snap(b)), C = Jari(Snap(c)); if (A == B || B == C || A == C || !seen.Add(Cha(A, B, C))) continue; ts.Add(A); ts.Add(B); ts.Add(C);
                }
            }
            if (ts.Count > was) { mo++; keun.Add((f.name, (ts.Count - was) / 3)); }
        }
        int Jari(Vector3 p) { var k = Vector3Int.RoundToInt(p * 1000); if (!jari.TryGetValue(k, out int i)) { jari[k] = i = vs.Count; vs.Add((Vector3)k * .001f); } return i; }
        static (int, int, int) Cha(int a, int b, int c) => a < b && a < c ? (a, b, c) : b < c ? (b, c, a) : (c, a, b);
        // 막는 상자 윗면이랑 같은 높이면 땅
        static bool Ttang(Vector3 p) => Physics.Raycast(p + Vector3.up * .06f, Vector3.down, out var h, .10f, ~0, QueryTriggerInteraction.Ignore) && Mathf.Abs(h.point.y - p.y) < .035f && h.collider is BoxCollider;
        var g = new Mesh { name = n, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; g.SetVertices(vs); g.SetTriangles(ts, 0); g.RecalculateBounds(); string at = $"Assets/Resources/Buditchim/{n}.asset"; AssetDatabase.DeleteAsset(at); AssetDatabase.CreateAsset(g, at);
        Debug.Log($"[Build] 부딪힘 {n} 모형 {mo}, 세모 {all} -> {ts.Count / 3}, 점 {vs.Count}, 큰 것 {string.Join(", ", keun.OrderByDescending(q => q.Item2).Take(8).Select(q => q.Item1 + " " + q.Item2))}");
    }
}
