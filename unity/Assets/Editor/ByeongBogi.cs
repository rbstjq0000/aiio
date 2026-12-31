using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// 보리차 유리병만 게임을 안 뽑고 사진으로. 빈 병을 까만 천에(진짜 병 사진이랑 대 보기) / 부엌에서 앞, 비스듬히, 기울여서
// 돌리기: ./shot.sh byeong <나갈파일.png>
public static class ByeongBogi
{
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    public static void Run() { int code = 0; try { Do(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    static void Do()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.62f, .60f, .55f); var sun = new GameObject("등").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = .9f; sun.transform.rotation = Quaternion.Euler(48, 32, 0);
        GameObject Pan(Vector3 at, Vector3 size, Color c, Transform up) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.transform.SetParent(up); g.transform.position = at; g.transform.localScale = size; var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", .2f); g.GetComponent<Renderer>().sharedMaterial = m; return g; }
        var ka = new GameObject("까만 천").transform; Pan(new Vector3(0, -.02f, 0), new Vector3(3, .04f, 3), new Color(.030f, .030f, .034f), ka); Pan(new Vector3(0, .5f, .30f), new Vector3(3, 1.2f, .02f), new Color(.030f, .030f, .034f), ka); var bu = new GameObject("부엌").transform; bu.gameObject.SetActive(false);
        Pan(new Vector3(0, -.02f, 0), new Vector3(3, .04f, 3), new Color(.70f, .72f, .72f), bu); for (int i = -8; i < 9; i++) for (int j = 0; j < 7; j++) Pan(new Vector3(i * .105f, .05f + j * .105f, .32f), new Vector3(.101f, .101f, .02f), new Color(.86f, .85f, .80f), bu); Pan(new Vector3(.13f, .06f, .18f), new Vector3(.07f, .12f, .07f), new Color(.75f, .16f, .12f), bu); Pan(new Vector3(-.15f, .04f, .20f), new Vector3(.12f, .08f, .07f), new Color(.20f, .42f, .62f), bu);
        var up = new GameObject("자리").transform; var b = Boribyeong.Make(up); var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.5f, .5f, .5f); cam.nearClipPlane = .02f; cam.GetUniversalAdditionalCameraData().requiresColorOption = CameraOverrideOption.On; var ld = b.GetType().GetMethod("LateUpdate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        const int W = 640, H = 800; var sheet = new Texture2D(W * 4, H, TextureFormat.RGB24, false); int n = 0; void Snap() { ld.Invoke(b, null); var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * n, 0); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); n++; }
        cam.fieldOfView = 34; cam.transform.position = new Vector3(0, .36f, -.50f); cam.transform.LookAt(new Vector3(0, .112f, 0)); up.rotation = Quaternion.Euler(0, 178, 0); b.cham = -.2f; Snap(); ka.gameObject.SetActive(false); bu.gameObject.SetActive(true);
        cam.transform.position = new Vector3(0, .22f, -.54f); cam.transform.LookAt(new Vector3(0, .125f, 0)); b.cham = .92f; Snap(); up.rotation = Quaternion.Euler(0, 214, 0); b.cham = .60f; Snap(); b.ttuk.gameObject.SetActive(false); up.SetPositionAndRotation(new Vector3(.09f, .08f, 0), Quaternion.Euler(0, 15, 62)); b.cham = .72f; Snap(); sheet.Apply(); File.WriteAllBytes(Arg("-out", "byeong.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 병 네 장");
    }
}
