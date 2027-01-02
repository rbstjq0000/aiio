using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// 뽑기 상품 모형만 게임을 안 뽑고 사진으로. 조각 모음(Stuff)도 새로 묶음
// 돌리기: ./shot.sh rcbogi <나갈파일.png>
public static class RcBogi
{
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    public static void Run() { int code = 0; try { Do(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    static void Do()
    {
        AssetDatabase.Refresh(); BuildPlaces.Pack(); AssetDatabase.SaveAssets(); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.60f, .62f, .66f); var sun = new GameObject("등").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.5f; sun.color = new Color(1, .95f, .86f); sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(44, 32, 0);
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.transform.position = new Vector3(0, -.125f, 0); g.transform.localScale = new Vector3(8, .04f, 8); var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", new Color(.50f, .47f, .42f)); m.SetFloat("_Smoothness", .1f); g.GetComponent<Renderer>().sharedMaterial = m;
        var o = RcMo.Make(); var j = RcMo.Jojonggi(null); j.t.position = new Vector3(0, 0, 3); j.an.localScale = new Vector3(1, .3f, 1); j.mak[0].localRotation = Quaternion.Euler(20, 0, 0);
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.62f, .72f, .82f); cam.nearClipPlane = .02f; cam.fieldOfView = 34; const int W = 900, H = 640; var sheet = new Texture2D(W * 2, H * 2, TextureFormat.RGB24, false);
        void Snap(int n, Vector3 at, Vector3 bol) { cam.transform.position = at; cam.transform.LookAt(bol); var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * (n % 2), H * (1 - n / 2)); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); }
        Snap(0, new Vector3(-.42f, .26f, .62f), Vector3.zero); Snap(1, new Vector3(.36f, .30f, -.72f), Vector3.zero); Snap(2, new Vector3(.80f, .04f, 0), Vector3.zero); Snap(3, new Vector3(0, .32f, 2.68f), new Vector3(0, 0, 3.02f)); sheet.Apply(); File.WriteAllBytes(Arg("-out", "rc.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 조종차 네 장");
    }
}
