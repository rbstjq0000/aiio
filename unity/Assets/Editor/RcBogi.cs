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
        if (Arg("-out", "").Contains("robo")) { Robo(); return; } if (Arg("-out", "").Contains("deul")) { Deul(); return; } if (Arg("-out", "").Contains("sangpum")) { Sangpum(); return; }
        var o = RcMo.Make(); var j = RcMo.Jojonggi(null); j.t.position = new Vector3(0, 0, 3); j.an.localScale = new Vector3(1, .3f, 1); j.mak[0].localRotation = Quaternion.Euler(20, 0, 0);
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.62f, .72f, .82f); cam.nearClipPlane = .02f; cam.fieldOfView = 34; const int W = 900, H = 640; var sheet = new Texture2D(W * 2, H * 2, TextureFormat.RGB24, false);
        void Snap(int n, Vector3 at, Vector3 bol) { cam.transform.position = at; cam.transform.LookAt(bol); var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * (n % 2), H * (1 - n / 2)); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); }
        Snap(0, new Vector3(-.42f, .26f, .62f), Vector3.zero); Snap(1, new Vector3(.36f, .30f, -.72f), Vector3.zero); Snap(2, new Vector3(.80f, .04f, 0), Vector3.zero); Snap(3, new Vector3(0, .32f, 2.68f), new Vector3(0, 0, 3.02f)); sheet.Apply(); File.WriteAllBytes(Arg("-out", "rc.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 조종차 네 장");
    }

    // 3~5등 셋. 물총 두 장, 칼 켠 것 끈 것 접은 것, 비행기 둘, 주머니 그림에 쓸 덩어리
    static void Deul()
    {
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.62f, .72f, .82f); cam.nearClipPlane = .02f; cam.fieldOfView = 34; const int W = 800, H = 560; var sheet = new Texture2D(W * 3, H * 3, TextureFormat.RGB24, false); int n = 0;
        void Snap(Transform t, float yaw, float pit, float far, Vector3 bol) { cam.transform.position = bol + Quaternion.Euler(-pit, yaw, 0) * Vector3.forward * far; cam.transform.LookAt(bol); var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * (n % 3), H * (2 - n / 3)); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(t.gameObject); n++; }
        ChongMo C(float mul, float jug, float pump) { var o = ChongMo.Make(); o.mul = mul; o.jug = jug; o.pump = pump; o.Maj(); return o; } KalMo K(float p, float b) { var o = KalMo.Make(); o.pyeo = p; o.bul = b; o.Maj(); return o; } var gm = new Vector3(0, .07f, .13f);
        Snap(C(.85f, 1, 0).transform, 62, 14, .95f, gm); Snap(C(.4f, .2f, 1).transform, -120, 16, .95f, gm); Snap(C(.6f, .5f, .5f).transform, 20, 6, .62f, new Vector3(0, .10f, .2f)); var km = new Vector3(0, 0, .28f);
        Snap(K(1, 1).transform, 50, 40, 1.15f, km); Snap(K(1, 0).transform, 50, 40, 1.15f, km); Snap(K(0, 0).transform, 40, 40, .55f, Vector3.zero); Snap(BiMo.Make().transform, 40, 30, 1.25f, new Vector3(0, .03f, -.05f)); Snap(BiMo.Make().transform, 140, 18, 1.25f, new Vector3(0, .03f, -.05f));
        var g = new GameObject("덩어리"); g.AddComponent<MeshFilter>().sharedMesh = Meok.Look_(DeulMo.Chong, out var mt); g.AddComponent<MeshRenderer>().sharedMaterials = mt; Snap(g.transform, 62, 14, .95f, gm); sheet.Apply(); File.WriteAllBytes(Arg("-out", "deul.png"), sheet.EncodeToPNG()); Debug.Log("[Shot] 3~5등 아홉 장");
    }
    // 뽑기판에 찍을 1~5등 그림. 검은 바탕, 흰 바탕으로 두 번 찍어서 가장자리까지 깨끗하게 오려 냄. blender/img/sang0~4.png
    static void Sangpum()
    {
        foreach (var c in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) c.enabled = false;
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.nearClipPlane = .02f; cam.fieldOfView = 26; cam.GetUniversalAdditionalCameraData().renderPostProcessing = false; var l = new GameObject("옆등").AddComponent<Light>(); l.type = LightType.Directional; l.intensity = .7f; l.transform.rotation = Quaternion.Euler(20, 140, 0); const int N = 512;
        var da = new (int k, Quaternion q, float yaw, float pit)[] { (46, Quaternion.identity, 38, 20), (48, Quaternion.identity, 16, 6), (DeulMo.Chong, Quaternion.identity, 74, 10), (DeulMo.Kal, Quaternion.Euler(0, 0, 0), 90, 4), (DeulMo.Bi, Quaternion.identity, 36, 32) };
        for (int i = 0; i < 5; i++)
        {
            var g = new GameObject("상품"); var h = Meok.Look_(da[i].k, out var mt); Transform A(Quaternion q) { var t = new GameObject("하나").transform; t.SetParent(g.transform, false); t.localRotation = q; t.gameObject.AddComponent<MeshFilter>().sharedMesh = h; t.gameObject.AddComponent<MeshRenderer>().sharedMaterials = mt; return t; }
            if (da[i].k == DeulMo.Kal) { A(Quaternion.Euler(-42, 0, 0)).localPosition = new Vector3(0, 0, -.20f); A(Quaternion.Euler(-138, 0, 0)).localPosition = new Vector3(.03f, 0, .20f); } else A(da[i].q);
            var bd = new Bounds(); bool f = true; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (f) bd = r.bounds; else bd.Encapsulate(r.bounds); f = false; } Debug.Log($"[상품] {da[i].k} 크기 {h.bounds.size * 100:0.0} 가운데 {h.bounds.center * 100:0.0} 둘레 {bd.size * 100:0.0}");
            var o = Quaternion.Euler(-da[i].pit, da[i].yaw, 0) * Vector3.forward; cam.transform.position = bd.center + o * (bd.extents.magnitude / Mathf.Sin(13 * Mathf.Deg2Rad) * .96f); cam.transform.LookAt(bd.center); var px = new Color[2][];
            for (int w = 0; w < 2; w++) { cam.backgroundColor = w == 0 ? Color.black : Color.white; var rt = new RenderTexture(N, N, 24, RenderTextureFormat.ARGB32) { antiAliasing = 8 }; cam.targetTexture = rt; cam.Render(); cam.Render(); RenderTexture.active = rt; var t = new Texture2D(N, N, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, N, N), 0, 0); t.Apply(); px[w] = t.GetPixels(); RenderTexture.active = null; cam.targetTexture = null; rt.Release(); }
            var z = new Texture2D(N, N, TextureFormat.RGBA32, false); var c = new Color[N * N]; for (int j = 0; j < c.Length; j++) { var a = px[0][j]; var b = px[1][j]; float al = Mathf.Clamp01(1 - ((b.r - a.r) + (b.g - a.g) + (b.b - a.b)) / 3); c[j] = al < .004f ? Color.clear : new Color(a.r / al, a.g / al, a.b / al, al); } z.SetPixels(c); z.Apply(); File.WriteAllBytes($"blender/img/sang{i}.png", z.EncodeToPNG()); Object.DestroyImmediate(g);
        }
        var tab = new Texture2D(8, 8); File.WriteAllBytes(Arg("-out", "sangpum.png"), tab.EncodeToPNG()); Debug.Log("[Shot] 뽑기 상품 다섯");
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
