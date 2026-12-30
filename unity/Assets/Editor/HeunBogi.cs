#if IYAGI || UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 흰머리 뽑기의 머리카락만 게임을 안 뽑고 사진으로. 그냥 / 한 올 둘레를 문지른 뒤 / 셋을 문지른 뒤 / 시간이 지난 뒤
// 돌리기: ./shot.sh heun <나갈파일.png> [씨앗]
public static class HeunBogi
{
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    public static void Run() { int code = 0; try { Do(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    static void Do()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.5f, .44f, .40f); int seed = int.TryParse(Arg("-only", "110"), out int sd) ? sd : 110;
        float tilt = 48 * Mathf.Deg2Rad; Vector3 cr = new Vector3(-Mathf.Cos(tilt), Mathf.Sin(tilt), 0), fw = new Vector3(Mathf.Sin(tilt), Mathf.Cos(tilt), 0), C = new Vector3(0, .262f, 0); var root = new GameObject("머리").transform; root.SetPositionAndRotation(C, Quaternion.LookRotation(fw, cr)); var hr = new Iyagi.Meori(root, 2600, 16, seed);
        var gr = GameObject.CreatePrimitive(PrimitiveType.Plane); gr.transform.position = Vector3.up * .11f; var gm = new Material(Shader.Find("Universal Render Pipeline/Lit")); gm.SetColor("_BaseColor", new Color(.32f, .06f, .09f)); gm.SetFloat("_Smoothness", .05f); gr.GetComponent<Renderer>().sharedMaterial = gm; var sun = new GameObject("등").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1; sun.transform.rotation = Quaternion.Euler(60, 30, 0);
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.3f, .24f, .12f); cam.fieldOfView = 41; cam.nearClipPlane = .02f; cam.transform.position = C + cr * .475f - fw * .006f; cam.transform.LookAt(C + cr * .12f + fw * .006f, Vector3.up);
        foreach (var m in new[] { hr.mat, hr.skin }) { m.SetColor("_Tv", new Color(.55f, .75f, 1) * .17f); m.SetVector("_TDir", new Vector3(2.2f, .6f, 0)); m.SetFloat("_Dan", 1); m.SetVector("_Son", new Vector4(0, -9, 0, .06f)); }
        const int W = 960, H = 540; var sheet = new Texture2D(W * 2, H * 2, TextureFormat.RGB24, false); int n = 0; void Snap() { var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * (n % 2), H * (1 - n / 2)); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); n++; }
        var o_ = new Vector2(.80f, .60f) * .0088f; void Mun(int w) { var c = hr.p[(hr.N + w) * Iyagi.Meori.K + (hr.jjal[hr.N + w] ? 7 : 5)]; float t = 0; for (int i = 0; i < 46; i++) { t += 1 / 60f; var q = c + new Vector2(Mathf.Sin(t * 17) * .016f, Mathf.Sin(t * 5) * .006f); hr.Step(q + o_, q - o_, .0095f, 1 / 60f); } }
        void Swi(float sec) { for (float t = 0; t < sec; t += 1 / 60f) hr.Step(new Vector2(8, 8), new Vector2(8, 8), 0, 1 / 60f); }
        Swi(.1f); Snap(); Mun(1); Swi(.6f); Snap(); Mun(4); Mun(6); Mun(3); Swi(.6f); Snap(); Swi(9); Snap(); sheet.Apply(); File.WriteAllBytes(Arg("-out", "heun.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 머리 네 장");
    }
}
#endif
