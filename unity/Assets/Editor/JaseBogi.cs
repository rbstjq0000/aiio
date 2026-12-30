#if IYAGI || UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 이야기에 나오는 사람 자세만 얼른 보기. 게임을 안 뽑아도 됨. 돌리기: ./shot.sh jase <나갈파일.png>. 볼 것은 아래 줄에 적음
public static class JaseBogi
{
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    static void Do(object o, string m, params object[] a) => o.GetType().GetMethod(m, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance).Invoke(o, a);
    public static void Run()
    {
        // 모델:이름:자세
        var list = Arg("-only", "all") is var s && s != "all" ? s.Split(',') : new[] { "ajeo14:엄마:밥", "ajeo8:손님0:밥", "ajeo9:손님3:밥", "ajeo10:손님2:밥", "lady:손님1:밥", "boy:나:밥", "deok:덕배:밥" };
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.62f, .62f, .66f);
        var sun = new GameObject("해").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.3f; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(52, 150, 0);
        var gr = GameObject.CreatePrimitive(PrimitiveType.Plane); gr.transform.localScale = Vector3.one * 4; var gm = new Material(Shader.Find("Universal Render Pipeline/Lit")); gm.SetColor("_BaseColor", new Color(.72f, .66f, .50f)); gm.SetFloat("_Smoothness", .05f); gr.GetComponent<Renderer>().sharedMaterial = gm;
        int n = list.Length, W = 420, H = 420; var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.80f, .84f, .88f); cam.fieldOfView = 30; cam.nearClipPlane = .05f; var sheet = new Texture2D(W * n, H * 3, TextureFormat.RGB24, false);
        for (int i = 0; i < n; i++)
        {
            var q = list[i].Split(':'); var pre = Resources.Load<GameObject>("Baeu/" + q[0]); if (!pre) { Debug.LogError("없음 " + q[0]); continue; } var g = Object.Instantiate(pre, new Vector3(i * 6, 0, 0), Quaternion.identity); g.name = q[0]; var f = g.GetComponent<FolkAnim>(); if (!f) f = g.AddComponent<FolkAnim>(); f.Bind(); var a = g.GetComponent<Acting>(); if (a) Do(a, "Awake"); var b = Baeu.Wrap(g, q[1]);
            b.Body(q[2]); if (q.Length > 3) { b.knee = true; b.Body(""); b.Body(q[2]); } if (a && a.want > .5f) a.Snap(a.Now); if (b.body is "의자" or "계단" or "앉기" or "뻗고") f.sit = 1; f.Pose(3, 0); if (a) Do(a, "LateUpdate"); if (Arg("-scene", "") != "nohem") Otjarak.On(g).Geo();
            string at = ""; foreach (var t in g.GetComponentsInChildren<Transform>()) if (t.name is "Hips" or "LegUL" or "LegLL" or "FootL" or "LegUR" or "LegLR" or "FootR") at += $" {t.name} {(t.position - g.transform.position):F3}"; Debug.Log($"[Shot] {list[i]} tall {(a ? a.tall : 0)}{at}");
            if (Arg("-scene", "") == "bone") foreach (var m in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { var c = new int[m.bones.Length]; foreach (var w in m.sharedMesh.boneWeights) c[w.boneIndex0]++; Debug.Log($"[Shot] 살 {q[0]} {m.name} " + string.Join(" ", m.bones.Select((t, j) => (t ? t.name : "없음") + ":" + c[j]))); }
            float r = b.big || q[0].StartsWith("ajeo") || q[0] == "lady" ? 1.25f : 1; for (int k = 0; k < 3; k++)
            {
                var o = g.transform.position + Vector3.up * .40f * r; cam.transform.position = o + Quaternion.Euler(k == 2 ? 48 : 12, k == 0 ? 180 : k == 1 ? 115 : 160, 0) * new Vector3(0, 0, -2.3f * r); cam.transform.LookAt(o); if (Arg("-quick", "0") is var zo && zo.Length > 0 && zo != "0" && zo != "1") { cam.fieldOfView = 30 / float.Parse(zo); foreach (var t in g.GetComponentsInChildren<Transform>()) if (t.name == "Hips") cam.transform.LookAt(t.position + Vector3.up * .04f); }
                var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * i, H * (2 - k)); RenderTexture.active = null; cam.targetTexture = null; rt.Release();
            }
            g.SetActive(false);
        }
        sheet.Apply(); File.WriteAllBytes(Arg("-out", "jase.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 자세 " + n); EditorApplication.Exit(0);
    }
}
#endif
