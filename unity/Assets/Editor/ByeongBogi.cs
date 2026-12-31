using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 보리차 유리병만 게임을 안 뽑고 사진으로. 앞 / 비스듬히 / 기울여서 / 거의 다 마신 것
// 돌리기: ./shot.sh byeong <나갈파일.png>
public static class ByeongBogi
{
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    public static void Run() { int code = 0; try { Do(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    static void Do()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.62f, .60f, .55f); var sun = new GameObject("등").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = .9f; sun.transform.rotation = Quaternion.Euler(48, 32, 0);
        void Pan(Vector3 at, Vector3 size, Color c) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.transform.position = at; g.transform.localScale = size; var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", .2f); g.GetComponent<Renderer>().sharedMaterial = m; }
        Pan(new Vector3(0, -.02f, 0), new Vector3(3, .04f, 3), new Color(.70f, .72f, .72f)); for (int i = -8; i < 9; i++) for (int j = 0; j < 7; j++) Pan(new Vector3(i * .105f, .05f + j * .105f, .32f), new Vector3(.101f, .101f, .02f), new Color(.86f, .85f, .80f));
        var up = new GameObject("자리").transform; var b = Boribyeong.Make(up); var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.5f, .5f, .5f); cam.fieldOfView = 34; cam.nearClipPlane = .02f; var ld = b.GetType().GetMethod("LateUpdate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        const int W = 480, H = 720; var sheet = new Texture2D(W * 4, H, TextureFormat.RGB24, false); int n = 0; void Snap() { ld.Invoke(b, null); var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * n, 0); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); n++; }
        cam.transform.position = new Vector3(0, .24f, -.56f); cam.transform.LookAt(new Vector3(0, .135f, 0)); up.rotation = Quaternion.Euler(0, 0, 0); Snap(); up.rotation = Quaternion.Euler(0, 38, 0); b.cham = .72f; Snap(); b.ttuk.gameObject.SetActive(false); up.SetPositionAndRotation(new Vector3(.09f, .08f, 0), Quaternion.Euler(0, 15, 62)); Snap(); up.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(0, -30, 0)); b.cham = .22f; Snap(); sheet.Apply(); File.WriteAllBytes(Arg("-out", "byeong.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 병 네 장");
    }
}
