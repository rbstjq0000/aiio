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
        if (Arg("-out", "").Contains("robo")) { Robo(); return; }
        var o = RcMo.Make(); var j = RcMo.Jojonggi(null); j.t.position = new Vector3(0, 0, 3); j.an.localScale = new Vector3(1, .3f, 1); j.mak[0].localRotation = Quaternion.Euler(20, 0, 0);
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.62f, .72f, .82f); cam.nearClipPlane = .02f; cam.fieldOfView = 34; const int W = 900, H = 640; var sheet = new Texture2D(W * 2, H * 2, TextureFormat.RGB24, false);
        void Snap(int n, Vector3 at, Vector3 bol) { cam.transform.position = at; cam.transform.LookAt(bol); var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * (n % 2), H * (1 - n / 2)); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); }
        Snap(0, new Vector3(-.42f, .26f, .62f), Vector3.zero); Snap(1, new Vector3(.36f, .30f, -.72f), Vector3.zero); Snap(2, new Vector3(.80f, .04f, 0), Vector3.zero); Snap(3, new Vector3(0, .32f, 2.68f), new Vector3(0, 0, 3.02f)); sheet.Apply(); File.WriteAllBytes(Arg("-out", "rc.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 조종차 네 장");
    }

    // 변신 로봇. 차, 로봇 앞뒤, 마디마다 반쯤 간 것까지 열두 장
    static void Robo()
    {
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.62f, .72f, .82f); cam.nearClipPlane = .02f; cam.fieldOfView = 32; const int W = 560, H = 560; var sheet = new Texture2D(W * 4, H * 3, TextureFormat.RGB24, false); int n = 0;
        void Snap(bool seun, float yaw, float pit, float far, params float[] s)
        {
            var o = RoboMo.Make(); for (int i = 0; i < s.Length; i++) o.s[i] = s[i]; o.kalJari = s.Length > 11 && s[11] > .5f ? 2 : 0; o.Maj(); var t = o.transform; if (seun) { t.rotation = RoboMo.Seum; t.position = Vector3.up * (RoboMo.Ki - .105f); } else t.position = Vector3.up * -.105f; var at = new Vector3(0, seun ? .04f : -.07f, 0); cam.transform.position = at + Quaternion.Euler(-pit, yaw, 0) * Vector3.forward * far; cam.transform.LookAt(at);
            var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * (n % 4), H * (2 - n / 4)); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(o.gameObject); n++;
        }
        Snap(false, 35, 22, .52f); Snap(false, 215, 20, .52f); Snap(true, 14, 8, .62f, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 78); Snap(true, 200, 10, .62f, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 78, 0, -40);
        Snap(false, -40, 24, .6f, 1, .6f); Snap(true, 9, 10, .66f, 1, 1, 1, .5f); Snap(true, 9, 10, .7f, 1, 1, 1, 1, .7f); Snap(true, 9, 10, .7f, 1, 1, 1, 1, 1, .4f); Snap(true, 161, 10, .66f, 1, 1, 1, 1, 1, 1, .6f); Snap(true, 9, 10, .66f, 1, 1, 1, 1, 1, 1, 1, .5f); Snap(true, 9, 10, .6f, 1, 1, 1, 1, 1, 1, 1, 1, 1, .5f, .2f); Snap(true, 9, 4, .36f, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 78);
        sheet.Apply(); File.WriteAllBytes(Arg("-out", "robo.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 변신 로봇 열두 장");
    }
}
