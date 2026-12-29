using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static BuildSuper;

// 얼음땡 놀이터를 한 덩어리(Resources/Eol/Nori.prefab)로 짜기. ./shot.sh nori2 폴더 면 짜고 사진까지, ./shot.sh eol - 이면 켜 볼 파일 만들면서 같이 짬
// 자리는 유니티 좌표(x, z). 판은 가운데가 0이고 반쪽이 9 x 7.5. 막힌 자리는 EolMap.cs의 obs랑 맞출 것
public static class BuildEol
{
    public static void Run()
    {
        int code = 0; try { AssetDatabase.Refresh(); Nori(); var sc = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Nol.unity"); foreach (var g in sc.GetRootGameObjects()) if (g.name is not ("튕긴 빛" or "비침" or "해" or "화면 색")) Object.DestroyImmediate(g); var root = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Eol/Nori.prefab")); EolLight.Set(true); Pics(Shot.Arg("out", ".")); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code);
    }
    static void Pics(string dir)
    {
        System.IO.Directory.CreateDirectory(dir); var c = new GameObject("눈").AddComponent<Camera>(); c.allowHDR = true; var d = c.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); d.renderPostProcessing = true; d.antialiasing = UnityEngine.Rendering.Universal.AntialiasingMode.SubpixelMorphologicalAntiAliasing; c.farClipPlane = 400; c.nearClipPlane = .1f;
        foreach (var (n, at, to, fov) in new[] { ("a", new Vector3(-3, 3.6f, -11.5f), new Vector3(-.4f, .6f, 1), 52f), ("b", new Vector3(4.5f, 1.5f, -1.2f), new Vector3(7.2f, .4f, -5.2f), 55f), ("c", new Vector3(-3.6f, 1.5f, -4.8f), new Vector3(2.4f, 1.1f, 4), 58f), ("d", new Vector3(5.4f, 1.6f, 1.4f), new Vector3(5.2f, 1.0f, 8), 58f), ("e", new Vector3(3, 2.6f, 6.4f), new Vector3(-4.4f, .6f, -5.5f), 60f), ("f", new Vector3(0, 21, -2), new Vector3(0, 0, .3f), 58f), ("g", new Vector3(-1.2f, 1.2f, 4.3f), new Vector3(-2.4f, .25f, 6.8f), 50f), ("h", new Vector3(-5, 1.6f, -5.4f), new Vector3(-7.6f, .8f, 3), 60f) })
        {
            c.transform.position = at; c.transform.LookAt(to); c.fieldOfView = fov; var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 1 }; c.targetTexture = rt; c.Render(); c.Render(); RenderTexture.active = rt; var t = new Texture2D(1600, 900, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); t.Apply(); System.IO.File.WriteAllBytes($"{dir}/{n}.png", t.EncodeToPNG()); RenderTexture.active = null; c.targetTexture = null;
        }
        Debug.Log("[Shot] 놀이터 여덟 장");
    }

    public static void Nori()
    {
        var root = new GameObject("Nori"); Transform Under(string n) { var t = new GameObject(n).transform; t.SetParent(root.transform, false); return t; } var back = Under("배경"); var gi = Under("기구");
        GameObject Put(string n, Vector3 at, float yaw, Transform up, string name = null) { var g = Place(n, at, yaw, 0, up); foreach (var r in g.GetComponentsInChildren<Renderer>()) { GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); r.receiveShadows = true; if (n == "neG") r.shadowCastingMode = ShadowCastingMode.Off; } if (name != null) g.name = name; return g; }
        void Team(Vector3 o, float yaw, params string[] all) { foreach (var n in all) Put(n, o, yaw, back); }
        void Block(Vector3 mid, Vector3 size) { var g = new GameObject("막힘"); g.transform.SetParent(back, false); var b = g.AddComponent<BoxCollider>(); b.center = mid; b.size = size; }
        // 바닥. 고운 알갱이는 되풀이되는 결을 한 겹 더 깔아서
        Put("neG", new Vector3(0, -.008f, 0), 0, back); { var m = Mat("neG"); var dt = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/nori/sand_d.jpg"); m.SetTexture("_DetailAlbedoMap", dt); m.SetTextureScale("_DetailAlbedoMap", new Vector2(78, 67)); m.SetFloat("_DetailAlbedoMapScale", 1); m.EnableKeyword("_DETAIL_MULX2"); m.SetFloat("_BumpScale", 1.25f); EditorUtility.SetDirty(m); }
        foreach (var n in new[] { "neH", "neQ" }) { var m = Mat(n); m.SetFloat("_Cull", 0); m.doubleSidedGI = true; EditorUtility.SetDirty(m); }
        Put("neB", Vector3.zero, 0, back); Put("neH", Vector3.zero, 0, back); Put("neD", Vector3.zero, 0, back);
        // 북쪽 103동 현관, 서쪽이랑 남쪽은 베란다 쪽, 동쪽은 길 건너 상가. 남쪽 앞은 주차장
        Team(new Vector3(3, -.02f, 13.6f), 180, "danG0", "danG1", "danA", "danB", "neP", "neQ"); Team(new Vector3(-15.1f, -.035f, -9), 90, "danG0", "danG1", "danC", "neQ"); Team(new Vector3(5, -.02f, -23.2f), 0, "danG0", "danG1", "danG2", "danG3", "danC", "neQ"); Team(new Vector3(15.1f, -.03f, 2), -90, "danG0", "danG1", "neQ"); Put("nolD", new Vector3(12, -.06f, 0), 90, back); Put("danC", new Vector3(-24, 0, 44), 180, back); Put("danC", new Vector3(26, 0, 48), 180, back);
        foreach (var (n, i, z, a) in new[] { ("dcar0", 1, 6.9f, 0f), ("dcar1", 2, 6.7f, 180f), ("dcar2", 4, 6.9f, 0f), ("dcar1", 6, 6.8f, 0f), ("dcar0", 7, 6.8f, 180f) }) { float x = 5 + 18.8f - 2.4f * i; Put(n, new Vector3(x, -.02f, -23.2f + z), a + (i * 37 % 5 - 2), back); Block(new Vector3(x, .7f, -23.2f + z), new Vector3(1.7f, 1.4f, 4.2f)); }
        foreach (var (n, c) in new[] { ("dcar0", new Color(.66f, .68f, .72f)), ("dcar1", new Color(.86f, .84f, .80f)) }) { var m = Mat(n); m.SetColor("_BaseColor", c); EditorUtility.SetDirty(m); }      // Mat이 흰색으로 되돌려 놓음. 단지 장면이랑 같이 쓰는 재질이라 색을 맞춰 둠
        void Slab(string n, Vector3 at, Vector3 size, Material m) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); q.name = n; q.transform.SetParent(back, false); q.transform.position = at; q.transform.localScale = size; q.GetComponent<Renderer>().sharedMaterial = m; Object.DestroyImmediate(q.GetComponent<Collider>()); }
        Slab("먼 땅", new Vector3(0, -.13f, 0), new Vector3(300, .1f, 300), Simple("Assets/Settings/FarDay.mat", Hex("#8c8778"), .1f)); Slab("앞길", new Vector3(20.6f, -.10f, 0), new Vector3(11, .1f, 140), Simple("Assets/Settings/FarRoad.mat", Hex("#5c5954"), .15f)); Slab("가운뎃줄", new Vector3(20.6f, -.049f, 0), new Vector3(.12f, .004f, 140), Simple("Assets/Settings/Line.mat", Hex("#d8a83a"), .1f)); Slab("건너 보도", new Vector3(28, -.09f, 0), new Vector3(3.8f, .12f, 140), Simple("Assets/Settings/FarWalk.mat", Hex("#a39a8c"), .1f));
        Block(new Vector3(3, 7, 18.1f), new Vector3(36, 14, 9)); Block(new Vector3(-19.6f, 7, -9), new Vector3(9, 14, 36)); Block(new Vector3(5, 7, -27.7f), new Vector3(36, 14, 9)); Block(new Vector3(34.6f, 6, 0), new Vector3(9, 12, 90)); Block(new Vector3(0, -.5f, 0), new Vector3(120, 1, 120));
        // 기구. 이름이 obs 차례랑은 상관없고, 도는 것이랑 흔들리는 것은 EolMap.Live가 이름으로 찾음
        Put("neS", new Vector3(-1.6f, 0, 1.6f), 0, gi, "미끄럼틀"); Put("neJ", new Vector3(3, 0, 1.2f), 0, gi, "정글짐"); Put("neM", new Vector3(6, 0, -3.2f), 0, gi, "뺑뺑이"); Put("neC", new Vector3(-7, 0, -3.5f), 0, gi, "철봉"); Put("neE", new Vector3(-6.1f, 0, 2), 0, gi, "시소"); Put("neE", new Vector3(-4.9f, 0, 2), 180, gi, "시소"); Put("neW", new Vector3(5.4f, 0, 5.3f), 0, gi, "그네 틀"); Put("neT", new Vector3(.6f, 0, -4.6f), 0, gi, "타이어"); Put("neN", new Vector3(-2.2f, 0, 6.5f), 0, gi, "긴 의자"); Put("neN", new Vector3(8.3f, 0, 1.2f), 90, gi, "긴 의자");
        foreach (float x in new[] { 4.5f, 6.3f }) Put("geune", new Vector3(x, 2.21f, 5.3f), 0, gi, "그네");
        // 잎이 하늘을 비춰서 퍼렇게 뜨지 않게 따로 만든 재질
        const string lp = "Assets/Art/neH/namu.mat"; var leaf = AssetDatabase.LoadAssetAtPath<Material>(lp); if (!leaf) { leaf = new Material(Mat("mtree")); AssetDatabase.CreateAsset(leaf, lp); } leaf.CopyPropertiesFromMaterial(Mat("mtree")); leaf.SetFloat("_EnvironmentReflections", 0); leaf.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF"); leaf.SetFloat("_SpecularHighlights", 0); leaf.EnableKeyword("_SPECULARHIGHLIGHTS_OFF"); leaf.SetColor("_BaseColor", new Color(1, .98f, .80f)); EditorUtility.SetDirty(leaf);
        foreach (var (x, z, a, k) in new[] { (-7.6f, 6.1f, 20f, 1.0f), (8.1f, -6.6f, 130f, .95f), (-12.6f, -5.2f, 60f, 1.1f), (-12.4f, 2.6f, 250f, 1.05f), (13.0f, -3.2f, 200f, 1.05f), (12.8f, 4.0f, 310f, 1.0f), (13.1f, 11.2f, 90f, 1.15f), (-9.4f, 12.0f, 170f, .95f), (-13.0f, -19.6f, 35f, 1.1f), (18.5f, -20.4f, 280f, 1.1f) }) { var t = Put("mtree", new Vector3(x, 0, z), a, gi, "나무"); t.transform.localScale = Vector3.one * k; foreach (var r in t.GetComponentsInChildren<Renderer>()) r.sharedMaterial = leaf; }
        PrefabUtility.SaveAsPrefabAsset(root, "Assets/Resources/Eol/Nori.prefab"); Object.DestroyImmediate(root); AssetDatabase.SaveAssets(); Debug.Log("[Build] 얼음땡 놀이터 짬");
    }
}
