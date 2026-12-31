using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 샛별 슈퍼 앞 장면을 처음부터 다시 짜기. 메뉴는 막차 > 슈퍼 앞 다시 짜기
// 자리는 전부 블렌더 좌표(앞 -y, 위 +z)로 적고 P()가 유니티로 바꿔 줌
public static class BuildSuper
{
    const string ScenePath = "Assets/Scenes/Super.unity";
    internal static Vector3 P(float x, float y, float z = 0) => new Vector3(-x, z, -y);
    internal static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    // 이름, x, y, z, 돌린 각도, 부딪히기(0 없음, 1 상자)
    static readonly (string n, float x, float y, float z, float a, int hit)[] Put =
    {
        ("sgA", 0, 0, 0, 0, 0), ("sgF", 0, 0, 0, 0, 0), ("sgS", 0, 0, 0, 0, 0), ("sgI", 0, 0, 0, 0, 0), ("sgV", 0, 0, 0, 0, 0), ("sgT", 0, 0, 0, 0, 0), ("sgP", 0, 0, 0, 0, 0), ("sgW", 0, 0, 0, 0, 0), ("sgQ", 0, 0, 0, 0, 0),
        ("icebox", -2.85f, -.75f, 0, 0, 1), ("stand", -1.62f, -.42f, 0, 0, 1), ("bottles", 1.75f, -.42f, 0, 6, 1), ("arcade", 3.05f, -.55f, 0, 0, 1), ("stool", 2.52f, -1.36f, 0, 25, 1),
        ("pyeong", -.95f, -2.6f, 0, 2, 1), ("shelf", 0, 4.58f, 0, 0, 0), ("gabang", 2.12f, -2.02f, 0, 14, 1), ("daeya", 1.32f, -3.38f, 0, 0, 1), ("crate", AlkX, AlkY, 0, 0, 1),
        ("cemA", 0, 0, 0, 0, 0), ("cemB", 0, 0, 0, 0, 0), ("cemD", 0, 0, 0, 0, 0), ("cemE", 0, 0, 0, 0, 0), ("sgG0", 0, 0, 0, 0, 0), ("sgG1", 0, 0, 0, 0, 0), ("sgRd", 0, 0, 0, 0, 0), ("curb", 0, 0, 0, 0, 0),
    };

    public static void Run()
    {
        int code = 0;
        try { Build(); if (Shot.Arg("out", "") != "") Shot.TakeAll(Shot.Arg("out", ""), Shot.Arg("only", "")); }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    // 사람이랑 색, 하늘만 다시. 골목이랑 구운 빛은 그대로라 금방 끝남. -nofolk 1 이면 사람은 빼고 찍음
    public static void Retouch()
    {
        int code = 0;
        try
        {
            var scene = EditorSceneManager.OpenScene(ScenePath); AssetDatabase.Refresh(); BuildPlaces.Pack();
            var world = GameObject.Find("막힌 데").transform.parent;
            foreach (var n in new[] { "화면 색", "boy", "lady", "Main Camera", "사진 자리", "막힌 데", "기둥", "icebox", "arcade", "stool", "pyeong", "화면 글", "deok", "gabang", "daeya", "딱지판", "딱지 화면", "crate", "내 손", "알까기 자리", "흐림", "놀이 고르기", "서는 자리", "길목 새싹문구 앞", "길목 은하아파트", "길목 은하 PC방", "길목 은하오락실", "ajeo4", "ajeo2", "상가 물건", "먼지", "가게 불", "해" }) { var o = GameObject.Find(n); if (o) UnityEngine.Object.DestroyImmediate(o); }
            foreach (var p in Put.Where(p => p.n == "icebox" || p.n == "arcade" || p.n == "stool" || p.n == "pyeong" || p.n == "gabang" || p.n == "daeya" || p.n == "crate")) Place(p.n, P(p.x, p.y, p.z), -p.a, p.hit, world);
            Post(); Light(); Walls(world); Raise(); People(); Dust(); Things(); Shots(); Gilkkeut.Set("Super"); BuildPlaces.Loosen(); EditorSceneManager.SaveScene(scene); AssetDatabase.SaveAssets();
            if (Shot.Arg("nofolk", "0") == "1") foreach (var f in UnityEngine.Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) f.gameObject.SetActive(false);
            Shot.TakeAll(Shot.Arg("out", "Shots"), Shot.Arg("only", "all"));
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    static Material Sky()
    {
        const string path = "Assets/Settings/DuskSky.mat"; var sky = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!sky) { sky = new Material(Shader.Find("Makcha/DuskSky")); AssetDatabase.CreateAsset(sky, path); }
        sky.SetVector("_SunDir", new Vector4(.56f, .45f, .70f, 0)); sky.SetColor("_Top", new Color(.24f, .50f, .82f)); sky.SetColor("_Mid", new Color(.62f, .80f, .94f)); sky.SetColor("_Low", new Color(.94f, .90f, .80f)); sky.SetFloat("_Cloud", .7f); sky.SetFloat("_Exposure", 1.2f);
        EditorUtility.SetDirty(sky); RenderSettings.skybox = sky; RenderSettings.fogColor = new Color(.80f, .85f, .88f); return sky;
    }

    [MenuItem("막차/슈퍼 앞 다시 짜기")]
    public static void Build()
    {
        AssetDatabase.Refresh();
        Pipeline();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var world = new GameObject("골목").transform;
        foreach (var p in Put) Place(p.n, P(p.x, p.y, p.z), -p.a, p.hit, world);
        Far(world);
        Walls(world); Raise();
        var sun = Light();
        Post();
        People();
        Dust();
        Sound();
        Things(); BuildPlaces.Loosen();
        Shots();
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        if (Shot.Arg("gi", "1") != "0") Bounce();
        Reflection(); Gilkkeut.Set("Super");
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("[Build] 다 짬. 해 " + sun.name);
    }

    // ── 그리는 방식 ──
    internal static void Pipeline()
    {
        var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
        var s = new SerializedObject(a);
        void I(string n, int v) { var p = s.FindProperty(n); if (p != null) p.intValue = v; else Debug.LogWarning("없음 " + n); }
        void F(string n, float v) { var p = s.FindProperty(n); if (p != null) p.floatValue = v; else Debug.LogWarning("없음 " + n); }
        I("m_LightProbeSystem", 1); I("m_ProbeVolumeSHBands", 2); I("m_MSAA", 4); I("m_MainLightShadowmapResolution", 4096); F("m_ShadowDistance", 46); I("m_ShadowCascadeCount", 4);
        I("m_AdditionalLightsShadowmapResolution", 2048); F("m_ShadowDepthBias", .35f); F("m_ShadowNormalBias", .35f); I("m_SoftShadowQuality", 3);
        s.FindProperty("m_Cascade4Split").vector3Value = new Vector3(.14f, .30f, .58f);
        s.ApplyModifiedPropertiesWithoutUndo();
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath("Assets/Settings/PC_Renderer.asset"))
        {
            if (o == null || o.name != "ScreenSpaceAmbientOcclusion") continue;
            var r = new SerializedObject(o); var q = r.FindProperty("m_Settings");
            q.FindPropertyRelative("Intensity").floatValue = .9f; q.FindPropertyRelative("Radius").floatValue = .22f; q.FindPropertyRelative("DirectLightingStrength").floatValue = .18f;
            r.ApplyModifiedPropertiesWithoutUndo();
        }
        QualitySettings.renderPipeline = a; GraphicsSettings.defaultRenderPipeline = a;
        PlayerSettings.colorSpace = ColorSpace.Linear;
    }

    // ── 물건 ──
    internal static Material Mat(string n)
    {
        string d = "Assets/Art/" + n + "/", path = d + n + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Makcha/Lit")); AssetDatabase.CreateAsset(m, path); }
        Texture2D T(string s) => AssetDatabase.LoadAssetAtPath<Texture2D>(d + n + s + ".jpg");
        var ms = T("_M"); var nm = T("_N");
        m.SetTexture("_BaseMap", T("_C")); m.SetTexture("_BumpMap", nm); m.SetTexture("_MetallicGlossMap", ms); m.SetTexture("_OcclusionMap", ms);
        m.SetColor("_BaseColor", Color.white); m.SetFloat("_Smoothness", n == "backdrop" ? .5f : 1); m.SetFloat("_OcclusionStrength", n == "shop" ? .8f : .9f); m.SetFloat("_BumpScale", 1);
        CoreUtils.SetKeyword(m, "_NORMALMAP", nm); CoreUtils.SetKeyword(m, "_METALLICSPECGLOSSMAP", ms); CoreUtils.SetKeyword(m, "_OCCLUSIONMAP", ms);
        bool two = n == "mtree" || n == "neH" || n == "neQ" || n == "danF" || n == "mcurb" || n == "gyo_curt" || n == "grass" || n == "scallion" || n == "pots" || n == "backdrop" || n == "sgW" || n == "sgP" || n == "saW" || n == "saY" || n == "saF" || n == "saV" || n == "saP";
        m.SetFloat("_Cull", two ? 0 : 2); m.doubleSidedGI = two;
        if (n == "shop_glass" || n == "mun_glass" || n == "sgQ" || n == "saQ")
        {
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.One); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.SetFloat("_Cull", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.EnableKeyword("_ALPHAPREMULTIPLY_ON"); m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent; m.SetColor("_BaseColor", new Color(.75f, .82f, .80f, .16f)); m.SetShaderPassEnabled("ShadowCaster", false); m.SetFloat("_Smoothness", .95f);
            m.SetTexture("_MetallicGlossMap", null); m.DisableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Metallic", 0); if (n == "saQ") { m.SetFloat("_EnvironmentReflections", 0); m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF"); m.SetTexture("_BaseMap", null); m.SetColor("_BaseColor", new Color(.05f, .08f, .08f, .10f)); }
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    internal static GameObject Place(string n, Vector3 pos, float yaw, int hit, Transform parent)
    {
        var src = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/" + n + "/" + n + ".fbx");
        if (!src) throw new Exception("모델 없음: " + n);
        var holder = new GameObject(n).transform; holder.SetParent(parent, false);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(src); g.transform.SetParent(holder, false);
        var mat = ArtImport.IsFolk("Assets/Art/" + n + "/") ? Cartoon(n) : Mat(n);
        foreach (var r in g.GetComponentsInChildren<Renderer>())
        {
            r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray();
            r.shadowCastingMode = n == "shop_glass" || n == "mun_glass" || n == "sgQ" || n == "saQ" || n == "gyo_fl" || n == "gyo_out" || n.StartsWith("munW") || n == "munRd" || n.StartsWith("cem") || n.StartsWith("danG") || n == "jipG" || n == "ohG" || n == "pcG" || n.StartsWith("walk") || n.StartsWith("sgG") || n == "sgRd" || n == "road" ? ShadowCastingMode.Off : n == "shop_awning" || n == "sgW" || n == "sgA" || n == "mun_sign" || n == "munB" || n == "gyo" ? ShadowCastingMode.TwoSided : ShadowCastingMode.On;
            if (r is MeshRenderer mr) { GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | (n == "shop_glass" || n == "mun_glass" || n == "sgQ" || n == "saQ" ? 0 : StaticEditorFlags.ReflectionProbeStatic)); mr.receiveGI = ReceiveGI.LightProbes; }
        }
        if (hit == 1)
        {
            var b = g.GetComponentsInChildren<Renderer>()[0].bounds; foreach (var r in g.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
            var c = holder.gameObject.AddComponent<BoxCollider>(); c.center = b.center; c.size = Vector3.Scale(b.size, new Vector3(.94f, 1, .94f));
        }
        holder.SetPositionAndRotation(pos, Quaternion.Euler(0, yaw, 0));
        return holder.gameObject;
    }

    static void Far(Transform w)
    {
        void S(string n, Vector3 at, Vector3 size, string mat, string c, float sm) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); q.name = n; q.transform.SetParent(w); q.transform.position = at; q.transform.localScale = size; q.GetComponent<Renderer>().sharedMaterial = Simple("Assets/Settings/" + mat + ".mat", Hex(c), sm); UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); }
        S("먼 땅", P(0, -80, -.24f), new Vector3(300, .1f, 131), "SgFar", "#8c8778", .1f); S("뒤 땅", P(0, 75, -.10f), new Vector3(300, .1f, 130), "SgFar", "#8c8778", .1f); foreach (int s in new[] { -1, 1 }) { S("옆 땅", P(s * 84, 1, -.06f), new Vector3(136, .1f, 24), "SgSide", "#a39a8c", .1f); S("먼 길", P(s * 67, -10.9f, -.19f), new Vector3(100, .1f, 7.8f), "FarRoad", "#5c5954", .15f); }
        S("건너 보도", P(0, -15.9f, -.05f), new Vector3(200, .12f, 2.2f), "FarWalk", "#a39a8c", .1f); S("가운뎃줄", P(0, -10.9f, -.132f), new Vector3(200, .006f, .12f), "Line", "#d8a83a", .1f);
        void C(float x, float y, float a, string n) => Place("danC", P(x, y), a, 0, w).name = n; C(-9, -25.5f, 180, "105동"); C(31, -25.5f, 180, "106동"); C(-50, -25.5f, 180, "104동"); C(-36, 14, 0, "107동"); C(37, 14, 0, "108동"); C(0, 27, 0, "102동");
        foreach (var (x, y, a, k) in new[] { (-14.6f, -6.2f, 20f, .95f), (7.6f, -6.3f, 130f, .9f), (14.8f, -6.2f, 250f, 1f), (-18, -17.6f, 60f, 1.15f), (-8.5f, -17.8f, 200f, 1.1f), (1, -17.7f, 310f, 1.2f), (10.5f, -17.8f, 80f, 1.05f), (20, -17.6f, 170f, 1.15f), (-22, -1, 90f, 1.1f), (22, -1, 10f, 1.1f) }) Place("mtree", P(x, y), a, 0, w).transform.localScale = Vector3.one * k;
        foreach (var (n, x, a) in new[] { ("dcar1", -9.5f, 90f), ("dcar2", -3.2f, 92f), ("dcar0", 9.6f, 89f) }) Place(n, P(x, -13.6f, -.14f), a, 0, w).name = "차";
    }

    internal static Material Simple(string path, Color c, float sm)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Makcha/Lit")); AssetDatabase.CreateAsset(m, path); }
        m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", sm); EditorUtility.SetDirty(m); return m;
    }

    // 낮은 물건은 몸통 둥근 아래쪽이 모서리를 타고 넘어가서, 안 보이는 벽만 허리 높이까지 올림
    internal static void Raise()
    {
        foreach (var c in UnityEngine.Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
        {
            if (c.name == "막힌 데" || c.bounds.max.y < .17f && c.name != "daeya" || c.bounds.max.y > .81f || c.bounds.min.y > .3f) continue;
            c.gameObject.layer = Thin; float up = .8f - c.bounds.max.y; c.size += Vector3.up * up; c.center += Vector3.up * up / 2; EditorUtility.SetDirty(c);
        }
    }

    // ── 막힌 데 ── x0 x1 y0 y1 높이
    internal const int Thin = 8;
    static void Walls(Transform w)
    {
        var g = new GameObject("막힌 데"); g.transform.SetParent(w);
        void B(float x0, float x1, float y0, float y1, float z0, float z1) { var c = g.AddComponent<BoxCollider>(); c.center = P((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2); c.size = new Vector3(x1 - x0, z1 - z0, y1 - y0); }
        B(-40, 40, -7, 9, -1, 0); B(-40, 40, -30, -7, -1, -.14f);
        B(-16, 16, -.12f, 10, 2.66f, 8); foreach (var x in new[] { -11.9f, -7.9f, -3.9f, 3.9f }) B(x - .10f, x + .10f, 0, 5.4f, 0, 2.7f); foreach (var x in new[] { -11.9f, -7.9f, -3.9f, 3.9f, 6.9f, 11.9f }) B(x - .18f, x + .18f, -.10f, .16f, 0, 2.7f);
        // 슈퍼 안
        B(-3.9f, -.05f, 0, .26f, 0, 2.7f); B(1.2f, 3.9f, 0, .26f, 0, 2.7f); B(-3.9f, 3.9f, 4.30f, 5, 0, 2.7f); B(-1.88f, -1.22f, 1.22f, 3.18f, 0, 1.3f); B(.22f, .88f, 1.22f, 3.18f, 0, 1.3f); B(-3.8f, -2.26f, .82f, 1.48f, 0, 1.1f); B(3.05f, 3.8f, .72f, 2.58f, 0, 2.0f);
        // 비디오 가게 안
        B(-11.9f, -9.30f, 0, .22f, 0, 2.7f); B(-9.3f, -8, 0, .2f, 2.12f, 2.7f); B(-8.24f, -8, .1f, 1.3f, 0, 2.1f); B(-11.9f, -11.46f, .3f, 4.9f, 0, 2.3f); B(-8.36f, -7.9f, 1.42f, 4.8f, 0, 2.3f); B(-11.9f, -7.9f, 4.86f, 5.3f, 0, 2.7f); B(-9.36f, -7.9f, 3.92f, 4.56f, 0, 1.05f); B(-11.24f, -9.46f, 2.18f, 2.80f, 0, 1.06f);
        // 나머지 가게는 앞만. 계단실은 문턱까지
        B(-16, -12, 0, 5, 0, 2.7f); B(-7.9f, -3.9f, 0, 5, 0, 2.7f); B(3.9f, 6.9f, 1.12f, 5, 0, 2.7f); B(6.8f, 16, 0, 5, 0, 2.7f);
        B(-7.55f, -5.55f, -1.32f, -.1f, 0, .9f); B(-7.55f, -5.55f, -.6f, -.1f, .9f, 1.5f); B(-5.46f, -5.10f, -.88f, -.52f, 0, .54f); B(-5.02f, -4.42f, -.80f, -.30f, 0, 1.42f); B(-8.0f, -6.6f, -3.7f, -2.3f, 0, .74f); B(-11.56f, -11.14f, -.44f, -.08f, 0, 1.0f); B(-10.92f, -10.18f, -.62f, -.2f, 0, .9f); B(7.4f, 9.5f, -1.1f, -.3f, 0, .8f);
        B(-12.2f, -11.8f, -16, 2, 0, 5); B(11.7f, 12.1f, -16, 2, 0, 5); B(-14, 14, -14.6f, -14.2f, -1, 5); foreach (var x in new[] { -9.5f, -3.2f, 9.6f }) B(x - 2.3f, x + 2.3f, -14.5f, -12.7f, -.2f, 1.3f);
        // 가는 기둥은 몸만 막고 카메라는 그냥 지나감. 안 그러면 기둥 하나에 화면이 확 당겨짐
        var thin = new GameObject("기둥") { layer = Thin }; thin.transform.SetParent(w); var tc = thin.AddComponent<CapsuleCollider>(); tc.center = P(7.6f, -6.3f, 2); tc.radius = .16f; tc.height = 4;
    }

    // ── 빛 ──
    static readonly Vector3 SunFrom = new Vector3(.56f, .66f, .56f);   // 유니티 좌표. 앞 왼쪽 낮은 데

    static Light Light()
    {
        var s = new GameObject("해").AddComponent<Light>(); s.type = LightType.Directional; s.color = new Color(1f, .93f, .80f); s.intensity = 2.7f; s.shadows = LightShadows.Soft; s.shadowStrength = 1;
        s.lightmapBakeType = LightmapBakeType.Mixed; s.transform.rotation = Quaternion.LookRotation(-SunFrom); RenderSettings.sun = s;
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(.60f, .73f, .97f); RenderSettings.ambientEquatorColor = new Color(.80f, .78f, .74f); RenderSettings.ambientGroundColor = new Color(.48f, .43f, .35f);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = .0045f; Sky();
        var lamps = new GameObject("가게 불").transform;
        void T(float x, float y, float p, float r) { Lamp(lamps, P(x, y, 2.35f), p, r, false); lamps.GetChild(lamps.childCount - 1).GetComponent<Light>().color = new Color(.94f, .98f, 1); } T(-1.9f, 2.0f, 2.0f, 5); T(1.9f, 2.0f, 2.0f, 5); T(-9.9f, 1.6f, 1.5f, 4.4f); T(-9.6f, 3.7f, 1.3f, 3.6f); T(5.4f, .9f, 1.0f, 3.0f);
        return s;
    }

    internal static void Lamp(Transform p, Vector3 at, float power, float range, bool shadow)
    {
        var l = new GameObject("알전구").AddComponent<Light>(); l.transform.SetParent(p); l.transform.position = at; l.type = LightType.Point; l.color = new Color(1, .76f, .46f); l.intensity = power; l.range = range; l.shadows = shadow ? LightShadows.Soft : LightShadows.None; l.lightmapBakeType = LightmapBakeType.Mixed;
    }

    static void Post()
    {
        const string path = "Assets/Settings/DuskPost.asset"; AssetDatabase.DeleteAsset(path);
        var pr = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(pr, path);
        T Add<T>() where T : VolumeComponent { var c = pr.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, pr); return c; }
        var t = Add<Tonemapping>(); t.mode.Override(TonemappingMode.ACES);
        var b = Add<Bloom>(); b.threshold.Override(1.05f); b.intensity.Override(.42f); b.scatter.Override(.66f); b.tint.Override(new Color(1, .86f, .70f)); b.highQualityFiltering.Override(true);
        var c = Add<ColorAdjustments>(); c.postExposure.Override(.32f); c.contrast.Override(14); c.saturation.Override(5);
        var l = Add<LiftGammaGain>(); l.lift.Override(new Vector4(1, 1, 1.02f, -.006f)); l.gamma.Override(new Vector4(1, 1, 1, 0)); l.gain.Override(new Vector4(1, 1, 1, 0));
        var wb = Add<WhiteBalance>(); wb.temperature.Override(-3); wb.tint.Override(-3);
        var v = Add<Vignette>(); v.intensity.Override(.20f); v.smoothness.Override(.55f); v.color.Override(new Color(.10f, .06f, .08f));
        var g = Add<FilmGrain>(); g.type.Override(FilmGrainLookup.Thin2); g.intensity.Override(.12f);
        EditorUtility.SetDirty(pr); AssetDatabase.SaveAssets();
        var o = new GameObject("화면 색").AddComponent<Volume>(); o.isGlobal = true; o.sharedProfile = pr;
    }

    // 벽이랑 바닥에서 튕긴 빛을 미리 구워 둠. 그늘이 까맣게 죽지 않고 바닥 색이 올라옴
    static void Bounce() => Bounce("Super", ScenePath, P(0, -2.5f, 2.4f), new Vector3(26, 9, 18), .6f);
    internal static void Bounce(string n, string scene, Vector3 at, Vector3 size, float gap)
    {
        var v = new GameObject("튕긴 빛").AddComponent<ProbeVolume>(); v.mode = ProbeVolume.Mode.Local; v.transform.position = at; v.size = size;
        string path = $"Assets/Settings/{n}Bounce.asset"; var guid = AssetDatabase.AssetPathToGUID(scene);
        var set = AssetDatabase.LoadAssetAtPath<ProbeVolumeBakingSet>(path);
        if (!set) { set = ScriptableObject.CreateInstance<ProbeVolumeBakingSet>(); typeof(ProbeVolumeBakingSet).GetMethod("SetDefaults", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.Invoke(set, null); AssetDatabase.CreateAsset(set, path); }
        set.minDistanceBetweenProbes = gap; set.simplificationLevels = 2; Debug.Log("[Build] 장면 넣기 " + set.TryAddScene(guid)); EditorUtility.SetDirty(set);
        string lp = $"Assets/Settings/{n}Lighting.lighting"; var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(lp);
        if (!ls) { ls = new LightingSettings(); AssetDatabase.CreateAsset(ls, lp); }
        ls.bakedGI = true; ls.realtimeGI = false; ls.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU; ls.mixedBakeMode = MixedLightingMode.IndirectOnly; ls.directSampleCount = 32; ls.indirectSampleCount = 256; ls.environmentSampleCount = 128; bool room = n == "Gyo" || n == "Jip" || n == "Oh" || n == "Pc"; ls.maxBounces = room ? 5 : 3; ls.albedoBoost = 1.2f; ls.indirectScale = room ? 1.5f : 1.15f;
        Lightmapping.lightingSettings = ls; EditorUtility.SetDirty(ls); AssetDatabase.SaveAssets();
        var t = DateTime.Now; bool ok = Lightmapping.Bake(); Debug.Log("[Build] 튕긴 빛 " + ok + " " + (DateTime.Now - t).TotalSeconds.ToString("0") + "초");
    }

    static void Reflection() => Reflection("Super", P(0, -3.2f, 1.6f), new Vector3(40, 14, 30));
    internal static void Reflection(string n, Vector3 at, Vector3 size)
    {
        var p = new GameObject("비침").AddComponent<ReflectionProbe>(); p.transform.position = at; p.size = size; p.resolution = 256; p.mode = ReflectionProbeMode.Baked; p.hdr = true; p.boxProjection = false; p.intensity = .85f; p.farClipPlane = 120; string f = $"Assets/Settings/{n}Reflection.exr";
        bool ok = Lightmapping.BakeReflectionProbe(p, f); var tex = AssetDatabase.LoadAssetAtPath<Cubemap>(f); Debug.Log("[Build] 비침 " + ok + " " + tex);
        p.mode = ReflectionProbeMode.Custom; p.customBakedTexture = tex;
        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = tex;
    }

    // ── 사람 ──
    static void People()
    {
        var boy = Folk("boy", 1.80f, -4.05f, 14);
        var lady = Folk("lady", .30f, -1.30f, 14);
        lady.hold = true; lady.stoop = 5; lady.seed = 3.1f; lady.look = Bone(boy.transform, "Head"); lady.lookRange = 4.5f;
        boy.seed = 1.3f; boy.look = Bone(lady.transform, "Head"); boy.lookRange = 1.7f;
        Player(boy); var deok = Folk("deok", StageX + Ddak.Stand, StageY, 90); deok.seed = 5.2f; deok.wrist = new Vector3(.208f, .624f, .022f);
    }

    internal static Material Cartoon(string n)
    {
        string d = "Assets/Art/" + n + "/", path = d + n + ".mat"; var sh = Shader.Find("Makcha/Cartoon");
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m || m.shader != sh) { AssetDatabase.DeleteAsset(path); m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
        Texture2D T(string s) => AssetDatabase.LoadAssetAtPath<Texture2D>(d + n + s);
        var face = T("_F.png"); var shut = T("_B.png"); if (!face && n.StartsWith("ajeo")) { face = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/ajeo/ajeo_F.png"); shut = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/ajeo/ajeo_B.png"); }
        m.SetTexture("_BaseMap", T("_C.jpg")); m.SetTexture("_ShadeMap", T("_S.jpg")); m.SetTexture("_FaceMap", face); m.SetTexture("_BlinkMap", shut ? shut : face);
        m.SetFloat("_LineWidth", .0029f); m.SetFloat("_LinePixels", 1.6f); m.SetColor("_LitTint", LitTint); m.SetColor("_ShadeTint", ShadeTint);
        EditorUtility.SetDirty(m); return m;
    }

    // 해 질 무렵 빛깔. 노을이 닿은 데는 노랗게, 그늘은 푸르스름하게
    internal static readonly Color LitTint = new Color(1.02f, .95f, .87f), ShadeTint = new Color(1f, .95f, .96f);

    internal static Transform Bone(Transform r, string n) => r.GetComponentsInChildren<Transform>(true).First(t => t.name == n);

    internal static FolkAnim Folk(string n, float x, float y, float yaw)
    {
        var g = Place(n, P(x, y), yaw, 0, null); g.transform.GetChild(0).localRotation *= Quaternion.Euler(0, 180, 0); var a = g.AddComponent<FolkAnim>();
        foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { r.updateWhenOffscreen = true; r.quality = SkinQuality.Bone4; }
        if (n != "boy") { var c = g.AddComponent<CapsuleCollider>(); c.center = new Vector3(0, .7f, 0); c.height = 1.45f; c.radius = .26f; }
        return a;
    }

    internal static void Player(FolkAnim boy)
    {
        var cc = boy.gameObject.AddComponent<CharacterController>(); cc.height = 1.2f; cc.radius = .19f; cc.center = new Vector3(0, .62f, 0); cc.stepOffset = .17f; cc.skinWidth = .02f; cc.slopeLimit = 50;   // 보도블록 턱(.14)까지만 그냥 올라감
        var w = boy.gameObject.AddComponent<Walker>(); w.anim = boy;
        w.steps = new[] { AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/st_stone.wav") }.Where(c => c).ToArray();
        w.feet = boy.gameObject.AddComponent<AudioSource>(); w.feet.spatialBlend = 0; w.feet.playOnAwake = false;
        var cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); Eye(cam, 40);
        var f = cam.gameObject.AddComponent<FollowCam>(); f.target = boy.transform; f.walls = ~(1 << 2 | 1 << Thin); w.cam = cam.transform; boy.gameObject.layer = 2;
        cam.transform.SetPositionAndRotation(boy.transform.position + f.aim + Quaternion.Euler(f.pitch, f.yaw, 0) * Vector3.back * f.dist, Quaternion.Euler(f.pitch, f.yaw, 0));
    }

    internal static void Eye(Camera c, float fov)
    {
        c.fieldOfView = fov; c.nearClipPlane = .08f; c.farClipPlane = 520; c.allowHDR = true;
        var d = c.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; d.antialiasingQuality = AntialiasingQuality.High; d.dithering = true;
    }

    // ── 만질 수 있는 물건 ──
    static void Things()
    {
        var boy = GameObject.Find("boy"); var lady = GameObject.Find("lady").GetComponent<FolkAnim>(); var walk = boy.GetComponent<Walker>();
        Transform Of(string holder, string n) { var t = GameObject.Find(holder).GetComponentsInChildren<Transform>(true).First(q => q.name == n && q.parent.name != "골목"); foreach (var r in t.GetComponentsInChildren<Renderer>(true)) GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); return t; }

        var bench = GameObject.Find("pyeong").AddComponent<Bench>(); bench.word = "앉기"; bench.near = .62f;

        var box = GameObject.Find("icebox").AddComponent<IceBox>(); box.word = "열기"; box.near = .62f; box.lid = Of("icebox", "lid"); box.stick = Of("icebox", "stick");
        box.bars = Enumerable.Range(0, 3).Select(i => Of("icebox", "bar" + i)).ToArray(); box.pops = Enumerable.Range(0, 3).Select(i => Of("icebox", "pop" + i)).ToArray(); box.stick.gameObject.SetActive(false); foreach (var p in box.pops) p.gameObject.SetActive(false);
        var l = new GameObject("통 속 불").AddComponent<Light>(); l.transform.SetParent(box.transform, false); l.transform.localPosition = new Vector3(-.28f, 1.02f, .06f); l.type = LightType.Point; l.color = new Color(.82f, .93f, 1); l.range = 1.1f; l.intensity = 0; l.shadows = LightShadows.None; l.lightmapBakeType = LightmapBakeType.Realtime; box.glow = l;
        box.mist = Mist(box.transform);

        Directory.CreateDirectory("Assets/Ui"); var sheet = Ui("game", true); var back = Ui("game_bg", true); AssetDatabase.ImportAsset("Assets/Ui/game.txt");
        var cab = GameObject.Find("arcade").AddComponent<Cabinet>(); cab.word = "한 판 하기"; cab.near = .72f; cab.stick = Of("arcade", "stick"); cab.btn = Enumerable.Range(0, 3).Select(i => Of("arcade", "btn" + i)).ToArray(); cab.screen = Of("arcade", "screen").GetComponent<Renderer>(); cab.sheet = sheet; cab.back = back; cab.rects = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Ui/game.txt");
        const string cp = "Assets/Ui/Crt.mat"; var cm = AssetDatabase.LoadAssetAtPath<Material>(cp); if (!cm) { cm = new Material(Shader.Find("Makcha/Crt")); AssetDatabase.CreateAsset(cm, cp); } cab.screen.sharedMaterial = cm; cab.screen.shadowCastingMode = ShadowCastingMode.Off;
        var sp = cab.gameObject.AddComponent<AudioSource>(); sp.playOnAwake = false; sp.spatialBlend = .5f; sp.minDistance = 1.2f; sp.maxDistance = 9; sp.volume = .5f; cab.speaker = sp; cab.song = GameObject.Find("노래").GetComponent<AudioSource>();

        var talk = new GameObject("화면 글", typeof(RectTransform)).AddComponent<Talk>(); talk.bubble = Pic("bubble", 44); talk.key = Pic("key", 26); talk.tail = Pic("tail", 0); talk.font = Letters();
        var t = boy.AddComponent<Toucher>(); t.walk = walk; t.body = boy.GetComponent<FolkAnim>(); t.lady = lady; t.cam = Camera.main.GetComponent<FollowCam>(); t.talk = talk; t.things = new Thing[] { bench, box, cab, Board(t, cab.song), Stones(t, cab.song), BuildPlaces.Way(P(10.6f, -5.0f), "Mun", "슈퍼 쪽 길", "새싹문구 앞", "문방구 가기", P(11.4f, -5.0f)), BuildPlaces.Way(P(-10.6f, -5.0f), "Dan", "상가 쪽", "은하아파트", "단지로 가기", P(-11.4f, -5.0f)), BuildPlaces.Way(P(4.72f, .80f), "Pc", "PC방 문", "은하 PC방", "지하로 내려가기", null), BuildPlaces.Way(P(10.86f, -.12f), "Oh", "오락실 문", "은하오락실", "오락실 가기", null) }.Concat(BuildPlaces.Sang(null)).ToArray(); BuildPlaces.Pick(t, (P(StageX - .75f, StageY - .5f), 205, "딱지"), (P(AlkX - .72f, AlkY - .35f), 240, "알까기"), (P(9.8f, -5.0f), 270, "문방구 쪽 길"), (P(-9.8f, -5.0f), 90, "단지 쪽 길"), (P(4.72f, -.5f), 180, "PC방 앞"), (P(10.86f, -1.2f), 180, "오락실 앞")); t.ear = boy.AddComponent<AudioSource>(); t.ear.playOnAwake = false; t.ear.spatialBlend = 0;
    }

    // ── 딱지판 ── 이음매 없는 시멘트 한 칸 위
    const float StageX = 2.2f, StageY = -3.0f;
    public static readonly string[] Papers = { "cal", "milk", "test", "snack", "book", "king" };

    // 평상 앞 음료 상자. 엎어 놓고 바둑판을 폄
    const float AlkX = -.35f, AlkY = -4.95f;
    static Alkka Stones(Toucher t, AudioSource song)
    {
        var d = UnityEngine.Object.FindFirstObjectByType<Ddak>(); var g = new GameObject("알까기 자리"); g.transform.SetPositionAndRotation(P(AlkX, AlkY, .312f), Quaternion.Euler(0, 180, 0)); var a = g.AddComponent<Alkka>(); BuildPlaces.Hook(a, t, d.hud, d.cam, song, "알까기", d.me, d.him); a.home = false; a.stand = .48f; a.near = .8f; a.woodMat = Mat("baduk"); a.parts = BuildPlaces.Meshes("baduk"); a.marks = BuildPlaces.Icons("al", 2, i => (a.parts.First(m => m.name == "al" + i), a.woodMat, Quaternion.identity)); a.son = d.son = Fist(LitTint, ShadeTint); return a;
    }

    // 내 눈 시점에서만 보이는 큰 손
    internal static Son Fist(Color lit, Color shade)
    {
        var g = Place("son", Vector3.zero, 0, 0, null); g.name = "내 손"; g.transform.localScale = Vector3.one * .78f; var m = Cartoon("son"); m.SetFloat("_LineWidth", .0007f); m.SetFloat("_LinePixels", 2.4f); m.SetColor("_LitTint", lit); m.SetColor("_ShadeTint", shade); foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { r.updateWhenOffscreen = true; r.quality = SkinQuality.Bone4; } return g.AddComponent<Son>();
    }

    static Ddak Board(Toucher t, AudioSource song)
    {
        var g = new GameObject("딱지판"); g.transform.SetPositionAndRotation(P(StageX, StageY), Quaternion.Euler(0, 180, 0)); var d = g.AddComponent<Ddak>(); d.word = "딱지치기"; d.near = .85f; d.stage = g.transform; d.basin = GameObject.Find("daeya").transform; d.granny = Bone(t.lady.transform, "Head"); d.talk = t.talk; d.song = song; d.walkCam = t.cam;
        d.me = Act("boy"); d.him = Act("deok"); d.cardMat = Mat("ddakji");
        var fbx = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/ddakji/ddakji.fbx").OfType<Mesh>().ToArray(); d.shapes = Papers.Select(p => fbx.First(m => m.name.Contains("dk_" + p))).ToArray(); foreach (var m in d.shapes) Debug.Log($"[Build] 딱지 {m.name} {m.vertexCount} 가운데 {m.bounds.center * 1000} 크기 {m.bounds.size * 1000}");
        d.sheetMat = Simple("Assets/Settings/Sheet.mat", Color.white, .12f); d.sheetMat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/ddakji/fold_C.jpg"));
        d.ringMat = Glow("Assets/Fx/ring.mat", null); d.puffMat = Glow("Assets/Fx/puff.mat", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Fx/dot.png"));
        Measure(d, "골목", "cem");
        AudioSource A() { var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 0; return a; } d.ear = A(); d.mouth0 = A(); d.mouth1 = A();
        var hud = new GameObject("딱지 화면", typeof(RectTransform)).AddComponent<Hud>(); hud.icons = Icons(d); hud.paper = t.talk.bubble; hud.font = t.talk.font; d.hud = hud;
        Stage(d.cam = Lens(), g.transform); return d;
    }

    // 놀이 카메라. 뒤가 살짝 흐려짐. 한 장면에 놀이가 여럿이면 판만 바꿔 가며 씀
    internal static DdakCam Lens()
    {
        var cam = Camera.main.gameObject.AddComponent<DdakCam>(); cam.enabled = false; const string vp = "Assets/Settings/DdakBlur.asset"; var pr = AssetDatabase.LoadAssetAtPath<VolumeProfile>(vp);
        if (!pr) { pr = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(pr, vp); var dof = pr.Add<DepthOfField>(true); dof.name = "DepthOfField"; AssetDatabase.AddObjectToAsset(dof, pr); dof.mode.Override(DepthOfFieldMode.Bokeh); dof.focusDistance.Override(1.5f); dof.focalLength.Override(38); dof.aperture.Override(4.5f); dof.bladeCount.Override(6); EditorUtility.SetDirty(pr); }
        var vol = new GameObject("흐림").AddComponent<Volume>(); vol.isGlobal = true; vol.priority = 2; vol.weight = 0; vol.sharedProfile = pr; cam.blur = vol; return cam;
    }
    static void Stage(DdakCam c, Transform t) => c.stage = t;
    internal static Acting Act(string n) { var f = GameObject.Find(n).GetComponent<FolkAnim>(); var a = f.gameObject.AddComponent<Acting>(); a.folk = f; a.faces = new[] { "_F", "_B", "_F1", "_F2", "_F3", "_F4", "_F5" }.Select(s => AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/{n}/{n}{s}.png")).ToArray(); if (a.faces.Any(x => !x)) Debug.LogError("표정 없음 " + n); return a; }

    // 바닥 높낮이를 미리 재 둠
    internal static void Measure(Ddak d, string root, string tile)
    {
        var g = d.gameObject; var temp = UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).Where(m => m.transform.root.name == root && m.GetComponentsInParent<Transform>().Any(q => q.name.StartsWith(tile))).Select(m => { var c = m.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = m.sharedMesh; return c; }).ToArray(); Physics.SyncTransforms(); const int N = Ddak.Grid; var raw = new float[N * N]; int miss = 0;
        for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { var o = g.transform.TransformPoint(new Vector3((i / (N - 1f) * 2 - 1) * Ddak.Span, .5f, (j / (N - 1f) * 2 - 1) * Ddak.Span)); float y = -9; foreach (var h in Physics.RaycastAll(o, Vector3.down, 1)) if (h.collider is MeshCollider) y = Mathf.Max(y, h.point.y); if (y < -1) { miss++; y = 0; } raw[j * N + i] = y; }
        foreach (var c in temp) UnityEngine.Object.DestroyImmediate(c); d.floor = new float[N * N]; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float s = 0; int n = 0; for (int v = -1; v <= 1; v++) for (int u = -1; u <= 1; u++) { int a = i + u, b = j + v; if (a < 0 || b < 0 || a >= N || b >= N) continue; s += raw[b * N + a]; n++; } d.floor[j * N + i] = Mathf.Lerp(s / n, raw[j * N + i], .3f); } Debug.Log($"[Build] {g.name} 바닥 {raw.Min() * 1000:0.0}~{raw.Max() * 1000:0.0}mm, 못 잰 데 {miss}, 타일 {temp.Length}");
    }

    internal static Material Glow(string p, Texture2D t)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, p); }
        m.SetTexture("_BaseMap", t); m.SetColor("_BaseColor", Color.white); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.SetOverrideTag("RenderType", "Transparent"); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; EditorUtility.SetDirty(m); return m;
    }

    // 화면 위에 늘어놓을 딱지 그림을 모델에서 바로 찍음
    static Sprite[] Icons(Ddak d)
    {
        Directory.CreateDirectory("Assets/Ui/Ddak"); var far = new Vector3(500, 500, 500); var cam = new GameObject("아이콘").AddComponent<Camera>(); cam.orthographic = true; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear; cam.allowHDR = false; cam.nearClipPlane = .01f; cam.farClipPlane = 2; var ex = cam.GetUniversalAdditionalCameraData(); ex.renderPostProcessing = false; ex.renderShadows = false; var rt = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 }; cam.targetTexture = rt; var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetTexture("_BaseMap", d.cardMat.GetTexture("_BaseMap")); var tex = new Texture2D(256, 256, TextureFormat.RGBA32, false); bool fog = RenderSettings.fog; RenderSettings.fog = false;
        for (int i = 0; i < 6; i++)
        {
            var o = new GameObject("딱지"); o.transform.position = far; o.AddComponent<MeshFilter>().sharedMesh = d.shapes[i]; o.AddComponent<MeshRenderer>().sharedMaterial = m; cam.orthographicSize = Rule.Halves[i] * 1.12f; cam.transform.SetPositionAndRotation(far + Vector3.up, Quaternion.LookRotation(Vector3.down, Vector3.forward)); RenderPipeline.SubmitRenderRequest(cam, new RenderPipeline.StandardRequest { destination = rt }); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); tex.Apply(); File.WriteAllBytes($"Assets/Ui/Ddak/dk{i}.png", tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(o);
        }
        RenderSettings.fog = fog; RenderTexture.active = null; cam.targetTexture = null; UnityEngine.Object.DestroyImmediate(cam.gameObject); AssetDatabase.Refresh(); return Enumerable.Range(0, 6).Select(i => Pic("Ddak/dk" + i, 0)).ToArray();
    }

    internal static Texture2D Ui(string n, bool dots)
    {
        string p = "Assets/Ui/" + n + ".png"; AssetDatabase.ImportAsset(p); var i = (TextureImporter)AssetImporter.GetAtPath(p);
        if (i.isReadable != dots || i.mipmapEnabled || i.textureCompression != TextureImporterCompression.Uncompressed || i.npotScale != TextureImporterNPOTScale.None)
        { i.isReadable = dots; i.mipmapEnabled = false; i.textureCompression = TextureImporterCompression.Uncompressed; i.npotScale = TextureImporterNPOTScale.None; i.alphaIsTransparency = !dots; i.filterMode = dots ? FilterMode.Point : FilterMode.Bilinear; i.wrapMode = TextureWrapMode.Clamp; i.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
    }

    internal static Sprite Pic(string n, float edge)
    {
        Ui(n, false); string p = "Assets/Ui/" + n + ".png"; var i = (TextureImporter)AssetImporter.GetAtPath(p);
        if (i.textureType != TextureImporterType.Sprite || i.spriteImportMode != SpriteImportMode.Single || i.spriteBorder.x != edge) { i.textureType = TextureImporterType.Sprite; i.spriteImportMode = SpriteImportMode.Single; i.spriteBorder = Vector4.one * edge; i.mipmapEnabled = false; i.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Sprite>(p);
    }

    // 글꼴. 윈도우에 깔린 나눔고딕에서 스크립트에 나오는 글자만 구워 옴. 글꼴 파일은 저장소에 안 넣음. 대사를 고치면 알아서 다시 구움
    internal static TMPro.TMP_FontAsset Letters()
    {
        const string p = "Assets/Ui/Nanum.asset"; var set = new SortedSet<char>(Enumerable.Range(32, 95).Select(i => (char)i)) { '…', '“', '”', '·' };
        foreach (var f in Directory.GetFiles("Assets/Scripts", "*.cs").Concat(Directory.GetFiles("Assets/Scripts/Ddak", "*.cs")).Concat(Directory.GetFiles("Assets/Scripts/Matdae", "*.cs")).Concat(Directory.GetFiles("Assets/Scripts/Orak", "*.cs")).Concat(Directory.GetFiles("Assets/Scripts/Iyagi", "*.cs")).Concat(Directory.Exists("Assets/Resources/Iyagi") ? Directory.GetFiles("Assets/Resources/Iyagi", "*.txt") : new string[0]).Concat(Directory.GetFiles("Assets/Resources/Malssi", "*.txt", SearchOption.AllDirectories)).Append("Assets/Scripts/Ttwi/EolIyagi.cs").Append("Assets/Editor/BuildPlaces.cs")) foreach (var c in File.ReadAllText(f)) if (c >= '가' && c <= '힣') set.Add(c);
        var all = new string(set.ToArray()); var old = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(p); if (old && old.atlasTextures.Length == 1 && all.All(c => old.HasCharacter(c))) return old;
        TMPro.TMP_FontAsset a = null; bool ok = false; string miss = null; int size = 52;
        for (; size > 34; size -= 2) { a = TMPro.TMP_FontAsset.CreateFontAsset("C:/Windows/Fonts/NanumGothic.ttf", 0, size, 6, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 2048, 2048); a.isMultiAtlasTexturesEnabled = false; ok = a.TryAddCharacters(all, out miss); if (ok) break; }      // 한 장에 다 들어갈 때까지 글자를 줄임
        // 있던 것은 지우지 말고 속만 바꿈. 그래야 벌써 짜 둔 장면에서도 새 글자가 나옴
        if (old && old.atlasTextures.Length == 1 && old.material)
        {
            var tex = old.atlasTextures[0]; var mat = old.material; a.atlasPopulationMode = TMPro.AtlasPopulationMode.Static; EditorUtility.CopySerialized(a.atlasTextures[0], tex); tex.name = "Nanum Atlas"; EditorUtility.CopySerialized(a, old); old.name = "Nanum"; old.atlasTextures = new[] { tex }; old.material = mat; mat.SetTexture("_MainTex", tex); foreach (var k in new[] { "_GradientScale", "_TextureWidth", "_TextureHeight" }) mat.SetFloat(k, a.material.GetFloat(k)); mat.SetFloat("_FaceDilate", .22f); mat.SetFloat("_WeightNormal", 0); old.ReadFontAssetDefinition();
            EditorUtility.SetDirty(tex); EditorUtility.SetDirty(mat); EditorUtility.SetDirty(old); AssetDatabase.SaveAssets(); Debug.Log("[Build] 글꼴 제자리 " + all.Length + "자 크기 " + size + " " + ok + (string.IsNullOrEmpty(miss) ? "" : " 없음 " + miss)); return old;
        }
        AssetDatabase.DeleteAsset(p); a.name = "Nanum"; AssetDatabase.CreateAsset(a, p); a.atlasTexture.name = "Nanum Atlas"; a.material.name = "Nanum Material"; AssetDatabase.AddObjectToAsset(a.atlasTexture, a); AssetDatabase.AddObjectToAsset(a.material, a);
        a.atlasPopulationMode = TMPro.AtlasPopulationMode.Static; a.material.SetFloat("_FaceDilate", .22f); a.material.SetFloat("_WeightNormal", 0); EditorUtility.SetDirty(a); AssetDatabase.SaveAssets(); Debug.Log("[Build] 글꼴 " + all.Length + "자 크기 " + size + " " + a.atlasTextures.Length + "장 " + ok + (string.IsNullOrEmpty(miss) ? "" : " 없음 " + miss)); return AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(p);
    }

    // 통 열 때 나오는 찬 김. 위로 안 뜨고 가장자리로 흘러내림
    static ParticleSystem Mist(Transform box)
    {
        const string mp = "Assets/Fx/mist.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(mp); if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, mp); }
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Fx/dot.png")); m.SetColor("_BaseColor", new Color(.80f, .88f, .95f, .16f)); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; EditorUtility.SetDirty(m);
        var p = new GameObject("김").AddComponent<ParticleSystem>(); p.transform.SetParent(box, false); p.transform.localPosition = new Vector3(-.28f, .80f, 0);
        var a = p.main; a.playOnAwake = false; a.loop = true; a.duration = 2; a.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.6f); a.startSpeed = 0; a.startSize = new ParticleSystem.MinMaxCurve(.10f, .26f); a.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f); a.maxParticles = 160; a.simulationSpace = ParticleSystemSimulationSpace.World;
        var e = p.emission; e.rateOverTime = 26; e.SetBursts(new[] { new ParticleSystem.Burst(.12f, 26) }); var s = p.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(.42f, .05f, .46f);
        var v = p.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = new ParticleSystem.MinMaxCurve(-.05f, .05f); v.y = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .16f), new Keyframe(.4f, .02f), new Keyframe(1, -.14f)), new AnimationCurve(new Keyframe(0, .26f), new Keyframe(.4f, .05f), new Keyframe(1, -.08f))); v.z = new ParticleSystem.MinMaxCurve(.02f, .13f);
        v.x = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Constant(0, 1, -.05f), AnimationCurve.Constant(0, 1, .05f)); v.z = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Constant(0, 1, .02f), AnimationCurve.Constant(0, 1, .13f));
        var c = p.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .2f), new GradientAlphaKey(.6f, .6f), new GradientAlphaKey(0, 1) }); c.color = g;
        var z = p.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, .6f, 1, 1.5f)); var r = p.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; return p;
    }

    // ── 먼지 ──
    internal static void Dust()
    {
        Directory.CreateDirectory("Assets/Fx"); const string tp = "Assets/Fx/dot.png", mp = "Assets/Fx/dot.mat";
        if (!File.Exists(tp))
        {
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float q = new Vector2(x - 31.5f, y - 31.5f).magnitude / 31.5f; t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Pow(Mathf.Clamp01(1 - q), 1.8f))); }
            File.WriteAllBytes(tp, t.EncodeToPNG()); AssetDatabase.ImportAsset(tp); var ti = (TextureImporter)AssetImporter.GetAtPath(tp); ti.alphaIsTransparency = true; ti.SaveAndReimport();
        }
        var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
        if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(m, mp); }
        m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(tp)); m.SetColor("_BaseColor", new Color(1.9f, 1.35f, .85f, .55f)); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 2);
        m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.One); m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; EditorUtility.SetDirty(m);
        var p = new GameObject("먼지").AddComponent<ParticleSystem>(); p.transform.position = P(0, -3.4f, 1.7f);
        var a = p.main; a.startLifetime = new ParticleSystem.MinMaxCurve(8, 15); a.startSpeed = 0; a.startSize = new ParticleSystem.MinMaxCurve(.006f, .020f); a.maxParticles = 700; a.prewarm = true; a.loop = true; a.simulationSpace = ParticleSystemSimulationSpace.World;
        var e = p.emission; e.rateOverTime = 52; var s = p.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(15, 3.2f, 7.5f);
        var n = p.noise; n.enabled = true; n.strength = .09f; n.frequency = .35f; n.scrollSpeed = .12f; var v = p.velocityOverLifetime; v.enabled = true; v.x = new ParticleSystem.MinMaxCurve(-.05f, -.02f); v.y = new ParticleSystem.MinMaxCurve(-.012f, .016f); v.z = new ParticleSystem.MinMaxCurve(-.01f, .01f);
        var c = p.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .2f), new GradientAlphaKey(.8f, .7f), new GradientAlphaKey(0, 1) }); c.color = g;
        var r = p.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off;
    }

    internal static void Sound()
    {
        AudioSource A(string n, string clip, float v, bool loop) { var a = new GameObject(n).AddComponent<AudioSource>(); a.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/" + clip); a.volume = v; a.loop = loop; a.playOnAwake = loop; a.spatialBlend = 0; return a; }
        A("바람", "wind.wav", .10f, true); A("노래", "dusk.ogg", .55f, false).gameObject.AddComponent<SongLoop>();
        var b = A("새", "bird1.wav", .16f, false).gameObject.AddComponent<SongLoop>(); b.first = 5; b.gapMin = 7; b.gapMax = 19;
    }

    // ── 사진 찍는 자리 ──
    static void Shots()
    {
        var root = new GameObject("사진 자리").transform;
        void C(string n, Vector3 at, Vector3 look, float fov) { var c = new GameObject("Shot_" + n).AddComponent<Camera>(); c.transform.SetParent(root); c.transform.position = at; c.transform.LookAt(look); Eye(c, fov); c.gameObject.SetActive(false); }
        C("ref", P(5.3f, -9.0f, 8.0f), P(-.35f, -.95f, .85f), 37);
        C("street", P(2.9f, -8.1f, 1.45f), P(-.35f, -.6f, 1.42f), 44); C("sang", P(7.5f, -13.2f, 2.0f), P(-1.5f, 0, 3.0f), 74); C("sangl", P(-3.6f, -6.0f, 1.6f), P(-8.2f, -.3f, 1.5f), 66); C("sangr", P(4.2f, -6.0f, 1.6f), P(7.6f, 0, 1.7f), 66); C("sangv", P(-8.85f, .25f, 1.45f), P(-10.4f, 4.2f, 1.1f), 74); C("sangi", P(.6f, .35f, 1.45f), P(-1.4f, 4.2f, 1.0f), 74); C("sangt", P(5.4f, -1.8f, 1.4f), P(5.4f, 2.6f, .7f), 60); C("sango", P(-4, -2.5f, 1.5f), P(4, -20, 3.4f), 70); C("sangb", P(-6.4f, -2.9f, 1.45f), P(-6.2f, -.4f, .95f), 56);
        C("folk", P(.35f, -5.9f, 1.05f), P(.75f, -2.0f, .88f), 28);
        C("stand", P(-1.1f, -3.4f, 1.35f), P(-2.1f, -.3f, .82f), 38);
        C("door", P(1.5f, -3.6f, 1.35f), P(.2f, 1.5f, 1.25f), 46);
        C("roof", P(4.6f, -4.4f, 5.6f), P(.2f, 1.7f, 2.8f), 42);
        C("back", P(2.3f, -4.9f, 1.75f), P(1.2f, -2.6f, .85f), 36);
        C("ddak", P(2.2f, -5.45f, .95f), P(2.2f, -3.0f, .50f), 34);
        C("ddakup", P(1.84f, -4.08f, .78f), P(2.30f, -2.97f, .13f), 44);
        C("deok", P(1.75f, -4.6f, 1.0f), P(2.82f, -3.0f, .62f), 30);
        C("face", P(1.55f, -4.5f, 1.15f), P(1.33f, -3.1f, .98f), 28);
        C("lady", P(.45f, -3.0f, 1.3f), P(.28f, -1.2f, 1.08f), 32);
        C("play", P(1.35f, -3.15f, 1.05f) + Quaternion.Euler(17, 180, 0) * Vector3.back * 4.6f, P(1.35f, -3.15f, 1.05f), 40);
    }
}
