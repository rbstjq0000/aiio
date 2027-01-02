using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 이야기에 쓰는 사람 틀이랑 그림 모음을 만듦. Resources/Baeu 안에 사람 하나가 프리팹 하나, art.asset에 말풍선이랑 글꼴
// 장면은 안 건드림. 이야기 파일을 뽑을 때(./shot.sh iyagi -) 늘 먼저 돎
public static class BuildIyagi
{
    const string To = "Assets/Resources/Baeu/";
    static Texture2D T(string p) => AssetDatabase.LoadAssetAtPath<Texture2D>(p);

    public static void Ready()
    {
        Directory.CreateDirectory(To); AssetDatabase.ImportAsset("Assets/Resources/Iyagi", ImportAssetOptions.ImportRecursive); foreach (var n in new[] { "ajeo11", "ajeo12", "ajeo13", "ajeo14", "ajeo15", "ajeo16", "ajeo17", "boy_gin", "bora_ti", "dong_ti", "eun_ti", "ajeo12_ti", "boy_ti", "deok_ti", "ajeo18", "ajeo19", "jun", "jipox", "jipoh", "jipou", "deok_yang", "jna", "jnb", "jnc", "rcx", "rbx", "dlx", "gnx" }) AssetDatabase.ImportAsset("Assets/Art/" + n, ImportAssetOptions.ImportRecursive); BuildSuper.Letters(); BuildPlaces.Pack();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); yang.Clear();
        foreach (var n in new[] { "boy", "deok", "hyun", "eun", "bora", "dong", "soon", "lady", "min", "yun", "chul", "jun" }) Kid(n); foreach (var (n, face) in new[] { ("ajeo5", "ajeo5"), ("ajeo7", "ajeo7"), ("ajeo8", "ajeo8"), ("ajeo9", "ajeo9"), ("ajeo10", "ajeo10"), ("ajeo11", "ajeo11"), ("ajeo12", "ajeo11"), ("ajeo13", "ajeo7"), ("ajeo14", "ajeo11"), ("ajeo15", "ajeo11"), ("ajeo16", "ajeo16"), ("ajeo17", "ajeo17"), ("ajeo18", "ajeo11"), ("ajeo19", "ajeo7") }) Big(n, face); Anj("ajeo3", "ajeo"); foreach (var n in new[] { "jipox", "jipoh", "jipou" }) Mul(n);
        KeunSon(); Art(); Dogamjaryo(); AssetDatabase.SaveAssets(); Debug.Log("[Build] 이야기 사람 " + Directory.GetFiles(To, "*.prefab").Length);
    }
    // 내 눈으로 볼 때 쓰는 큰 손. 장면에 안 놓인 데(단지)에서 꺼내 씀(Matdae/GunSon.cs). 꺼 둔 채로 넣어서 왼손인지 정한 다음 켬
    static void KeunSon()
    {
        var s = BuildSuper.Fist(BuildSuper.LitTint, BuildSuper.ShadeTint); var rs = s.GetComponentsInChildren<SkinnedMeshRenderer>(true); const string p = To + "keunson.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(rs[0].sharedMaterial); AssetDatabase.CreateAsset(m, p); } else m.CopyPropertiesFromMaterial(rs[0].sharedMaterial); foreach (var r in rs) { r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; } s.gameObject.SetActive(false); s.gameObject.name = "keunson"; Save(s.gameObject, "keunson");
    }
    static void Save(GameObject g, string n) { PrefabUtility.SaveAsPrefabAsset(g, To + n + ".prefab"); Object.DestroyImmediate(g); }

    static readonly List<Texture2D> yang = new List<Texture2D>();      // 집에 놀러 온 애들은 신발을 벗음
    static void Kid(string n)
    {
        var f = BuildSuper.Folk(n, 0, 0, 0); f.name = n; f.seed = n.Sum(c => c) % 17 + .3f; if (n == "deok") f.wrist = new Vector3(.208f, .624f, .022f); if (n == "soon") f.transform.localScale = Vector3.one * .84f; if (n == "dong") f.transform.localScale = Vector3.one * 1.06f; if (n == "lady") f.hold = true; else BuildSuper.Act(n); f.transform.position = Vector3.zero; if (n is "deok" or "hyun" or "eun" or "bora" or "dong" or "soon" or "jun") yang.AddRange(BuildPlaces.Sock(n, f, .118f)); Save(f.gameObject, n);
    }
    // 이야기에서만 꺼내 놓는 물건. 조각은 이름으로 골라 씀
    static void Mul(string n) { var g = BuildSuper.Place(n, Vector3.zero, 0, 0, null); foreach (var t in g.GetComponentsInChildren<Transform>(true)) GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0); g.name = n; Save(g, n); }
    // 선 어른. 몸 가운데가 원점이라 발이 바닥에 닿게 올림. 표정이 넷뿐인 사람은 있는 걸로 나눠 씀
    static void Big(string n, string face)
    {
        var f = BuildSuper.Folk(n, 0, 0, 0); f.name = n; f.seed = n.Sum(c => c) % 13 + .7f; f.wrist = n == "ajeo16" ? new Vector3(.175f, .772f, .026f) : n == "ajeo17" ? new Vector3(.239f, .837f, .028f) : n is "ajeo11" or "ajeo12" or "ajeo14" or "ajeo15" or "ajeo18" ? new Vector3(.232f, .885f, .030f) : new Vector3(.258f, .885f, .030f); f.transform.GetChild(0).localPosition += Vector3.up * .445f; var c = f.GetComponent<CapsuleCollider>(); if (c) { c.center = new Vector3(0, .86f, 0); c.height = 1.7f; c.radius = .28f; }
        Texture2D F(string s) => T($"Assets/Art/{face}/{face}_{s}.png"); var a = f.gameObject.AddComponent<Acting>(); a.folk = f; a.tall = 1.45f; a.faces = new[] { "F", "B", "F1", "F2", "F3", "F4", "F5" }.Select(s => F(s) ? F(s) : s == "F5" && F("F4") ? F("F4") : s == "F5" && F("F1") && !F("F3") ? F("F1") : F("F")).ToArray(); if (!a.faces[0]) Debug.LogError("표정 없음 " + n);
        foreach (var r in f.GetComponentsInChildren<Renderer>()) foreach (var m in r.sharedMaterials) if (m && m.HasProperty("_FaceMap")) { m.SetTexture("_FaceMap", a.faces[0]); m.SetTexture("_BlinkMap", a.faces[1]); EditorUtility.SetDirty(m); } f.transform.position = Vector3.zero; Save(f.gameObject, n);
    }

    // 앉은 채로 만든 어른. 걸음도 없고 팔이랑 고개만 움직임
    static void Anj(string n, string face)
    {
        var f = BuildSuper.Folk(n, 0, 0, 0); var g = f.gameObject; g.name = n; Object.DestroyImmediate(f); foreach (var c in g.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c); var m = g.AddComponent<Ajeossi>(); m.gripL = BuildPlaces.Fist_(g, "ArmLL"); m.gripR = BuildPlaces.Fist_(g, "ArmLR"); m.faces = new[] { "F", "B", "F1", "F2" }.Select(s => T($"Assets/Art/{face}/{face}_{s}.png")).ToArray(); if (m.faces.Any(x => !x)) Debug.LogError("표정 없음 " + n); g.transform.position = Vector3.zero; Save(g, n);
    }

    // 도감에 띄울 모델. 장면 안에만 있는 하드는 막대까지 한 덩어리로 묶어 둠
    static void Dogamjaryo()
    {
        AssetDatabase.ImportAsset("Assets/Resources/Dogam", ImportAssetOptions.ImportRecursive); foreach (var n in new[] { "종합장", "견출지", "테이프", "도장", "주머니", "천표", "값표" }) Jang($"Assets/Resources/Dogam/{n}.png"); { var i = (TextureImporter)AssetImporter.GetAtPath("Assets/Resources/Dogam/글자.png"); if (!i.mipmapEnabled || i.maxTextureSize != 8192) { i.mipmapEnabled = true; i.maxTextureSize = 8192; i.npotScale = TextureImporterNPOTScale.None; i.alphaIsTransparency = true; i.wrapMode = TextureWrapMode.Clamp; i.textureCompression = TextureImporterCompression.CompressedHQ; i.SaveAndReimport(); } } const string p = "Assets/Resources/Dogam/mul.asset"; var a = AssetDatabase.LoadAssetAtPath<DogamArt>(p); if (!a) { a = ScriptableObject.CreateInstance<DogamArt>(); AssetDatabase.CreateAsset(a, p); } foreach (var o in AssetDatabase.LoadAllAssetsAtPath(p)) if (o is Mesh) Object.DestroyImmediate(o, true);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/icebox/icebox.fbx")); var ms = g.GetComponentsInChildren<MeshFilter>(true); a.pop = new Mesh[3]; for (int i = 0; i < 3; i++) { var c = new[] { "pop" + i, "stick" }.Select(n => ms.First(x => x.name == n)).Select(x => new CombineInstance { mesh = x.sharedMesh, transform = Matrix4x4.identity }).ToArray(); var m = new Mesh { name = "하드" + i }; m.CombineMeshes(c); m.RecalculateBounds(); AssetDatabase.AddObjectToAsset(m, a); a.pop[i] = m; Debug.Log($"[Build] 도감 하드 {i} {string.Join(" / ", c.Select(x => x.mesh.bounds.ToString("0.000")))}"); } Object.DestroyImmediate(g);
        a.top = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/paeng/paeng.fbx").OfType<Mesh>().ToArray(); a.ddak = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/ddakji/ddakji.fbx").OfType<Mesh>().First(x => x.name.Contains("dk_" + BuildSuper.Papers[0])); a.popMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/icebox/icebox.mat"); a.topMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/paeng/paeng.mat"); a.ddakMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/ddakji/ddakji.mat"); if (!a.popMat || !a.topMat || !a.ddakMat || !a.ddak || a.top.Length == 0) Debug.LogError("도감 모델 빠짐"); EditorUtility.SetDirty(a);
    }
    static void Art()
    {
        const string p = To + "art.asset"; var a = AssetDatabase.LoadAssetAtPath<IyArt>(p); if (!a) { a = ScriptableObject.CreateInstance<IyArt>(); AssetDatabase.CreateAsset(a, p); }
        a.bubble = BuildSuper.Pic("bubble", 44); a.key = BuildSuper.Pic("key", 26); a.tail = BuildSuper.Pic("tail", 0); a.font = BuildSuper.Letters(); const string ttf = "Assets/Resources/Iyagi/NanumGothic.ttf"; if (!File.Exists(ttf)) { File.Copy("C:/Windows/Fonts/NanumGothic.ttf", ttf); AssetDatabase.ImportAsset(ttf); } a.ttf = AssetDatabase.LoadAssetAtPath<Font>(ttf);
        a.plain = Mat("plain", "Universal Render Pipeline/Lit"); a.puff = AssetDatabase.LoadAssetAtPath<Material>("Assets/Fx/dot.mat");
        var ice = new List<Texture2D>(); for (int i = 0; i < 4; i++) { string q = $"Assets/Resources/Baeu/eol{i}.png"; if (!File.Exists(q)) continue; Flat(q); ice.Add(T(q)); } a.ice = ice.ToArray(); foreach (var f in Directory.Exists("Assets/Resources/Iyagi/그림") ? Directory.GetFiles("Assets/Resources/Iyagi/그림", "*.png") : new string[0]) { var q = f.Replace('\\', '/'); if (Path.GetFileName(q).StartsWith("일기") || Path.GetFileName(q).StartsWith("빨강") || Path.GetFileName(q).StartsWith("장사") || Path.GetFileName(q).StartsWith("현우") || new[] { "책상", "공책", "숫자", "표지", "덧글11" }.Contains(Path.GetFileNameWithoutExtension(q))) Flat(q); else if (Hyung.Any(n => Path.GetFileName(q).StartsWith(n))) Huk(q); else if (Chaek.Any(n => Path.GetFileName(q).StartsWith(n))) Jang(q); else Solid(q); }
        a.ti = new[] { "bora", "dong", "eun", "ajeo12" }.SelectMany(n => new[] { "C.jpg", "S.jpg", "M.png" }.Select(s => T($"Assets/Art/{n}_ti/{n}_ti_{s}"))).ToArray(); a.geo = new[] { T("Assets/Art/boy_geo/boy_geo_C.jpg"), T("Assets/Art/boy_geo/boy_geo_S.jpg"), T("Assets/Art/boy_ti/boy_ti_M.png"), T("Assets/Art/deok_ti/deok_ti_M.png") }; if (a.ti.Concat(a.geo).Any(x => !x)) Debug.LogError("티 그림 없음");
        a.yang = yang.ToArray(); a.ban = new[] { "min", "yun", "chul" }.SelectMany(n => new[] { "C", "S" }.Select(s => T($"Assets/Art/{n}_un/{n}_un_{s}.jpg"))).ToArray(); if (a.ban.Any(x => !x)) Debug.LogError("체육복 그림 없음");
        var gin = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/boy_gin/boy_gin.fbx"); var gs = gin ? gin.GetComponentInChildren<SkinnedMeshRenderer>() : null; if (gs) { a.gin = gs.sharedMesh; a.ginBone = gs.bones.Select(b => b.name).ToArray(); a.ginMap = new[] { T("Assets/Art/boy_gin/boy_gin_C.jpg"), T("Assets/Art/boy_gin/boy_gin_S.jpg") }; } else Debug.LogError("긴 바지 없음"); var dya = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/deok_yang/deok_yang.fbx"); var ds = dya ? dya.GetComponentInChildren<SkinnedMeshRenderer>() : null; if (ds) { a.dyang = ds.sharedMesh; a.dyangBone = ds.bones.Select(b => b.name).ToArray(); a.dyangMap = new[] { T("Assets/Art/deok_yang/deok_yang_C.jpg"), T("Assets/Art/deok_yang/deok_yang_S.jpg") }; } else Debug.LogError("덕배 양말 없음"); Things(a); EditorUtility.SetDirty(a);
    }
    // 이야기에서 손에 드는 것. 재질을 파일로 만들어 둬야 켜 볼 파일에서도 비쳐 보이고 오려져 보임
    static void Things(IyArt a)
    {
        Mat("code", "Universal Render Pipeline/Unlit"); a.cut = Mat("cut", "Universal Render Pipeline/Lit"); a.cut.SetFloat("_AlphaClip", 1); a.cut.SetFloat("_Cutoff", .5f); a.cut.EnableKeyword("_ALPHATEST_ON"); a.cut.renderQueue = 2450; a.cut.SetFloat("_Smoothness", .1f); EditorUtility.SetDirty(a.cut);
        a.tape = Mat("tape", "Universal Render Pipeline/Lit"); var t = a.tape; t.SetFloat("_Surface", 1); t.SetFloat("_Blend", 0); t.SetFloat("_ZWrite", 0); t.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); t.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); t.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); t.SetOverrideTag("RenderType", "Transparent"); t.renderQueue = 3000; t.SetColor("_BaseColor", new Color(.90f, .82f, .62f, .52f)); t.SetFloat("_Smoothness", .82f); EditorUtility.SetDirty(t);
        a.sheet = AssetDatabase.LoadAssetAtPath<Material>("Assets/Settings/Sheet.mat"); a.card = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/ddakji/ddakji.mat"); var m = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/ddakji/ddakji.fbx").OfType<Mesh>().ToArray(); a.shapes = BuildSuper.Papers.Select(p => m.First(x => x.name.Contains("dk_" + p))).ToArray(); if (!a.sheet || !a.card) Debug.LogError("딱지 재질 없음");
    }
    // 화면 가득 까는 그림이랑 책장. 읽을 일이 없어서 메모리에 한 벌만. 흑백은 드러나는 차례를 적은 것이라 뭉개지 않게 압축 안 함
    static readonly string[] Chaek = { "자국", "옛", "깨끗", "상자", "상_", "햇빛", "얼음칸", "먼지", "조각2", "딱지2", "도장", "잎", "세월", "테두리", "손끝", "점" }, Hyung = { "차례", "되감", "색칠", "가지그늘" };
    static void Jang(string p) { AssetDatabase.ImportAsset(p); var i = (TextureImporter)AssetImporter.GetAtPath(p); if (!i.isReadable && !i.mipmapEnabled && i.npotScale == TextureImporterNPOTScale.None && i.textureCompression == TextureImporterCompression.CompressedHQ && i.maxTextureSize == 4096) return; i.isReadable = false; i.mipmapEnabled = false; i.npotScale = TextureImporterNPOTScale.None; i.alphaIsTransparency = true; i.wrapMode = TextureWrapMode.Clamp; i.maxTextureSize = 4096; i.textureCompression = TextureImporterCompression.CompressedHQ; i.SaveAndReimport(); }
    static void Huk(string p) { AssetDatabase.ImportAsset(p); var i = (TextureImporter)AssetImporter.GetAtPath(p); if (i.textureType == TextureImporterType.SingleChannel && i.textureCompression == TextureImporterCompression.Uncompressed) return; i.textureType = TextureImporterType.SingleChannel; var s = new TextureImporterSettings(); i.ReadTextureSettings(s); s.singleChannelComponent = TextureImporterSingleChannelComponent.Red; s.sRGBTexture = false; s.mipmapEnabled = false; s.npotScale = TextureImporterNPOTScale.None; s.wrapMode = TextureWrapMode.Clamp; s.readable = false; i.SetTextureSettings(s); i.textureCompression = TextureImporterCompression.Uncompressed; i.maxTextureSize = 4096; i.SaveAndReimport(); }
    // 물건에 바르는 그림. 멀리서 자글거리지 않게
    static void Solid(string p) { AssetDatabase.ImportAsset(p); var i = (TextureImporter)AssetImporter.GetAtPath(p); if (i.mipmapEnabled && i.anisoLevel == 8) return; i.isReadable = false; i.mipmapEnabled = true; i.anisoLevel = 8; i.alphaIsTransparency = true; i.wrapMode = TextureWrapMode.Clamp; i.maxTextureSize = 2048; i.textureCompression = TextureImporterCompression.CompressedHQ; i.SaveAndReimport(); }
    static Material Mat(string n, string sh) { string p = To + n + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find(sh)); AssetDatabase.CreateAsset(m, p); } return m; }
    // 화면에 그대로 붙이는 그림. 글씨 자리를 재야 해서 읽을 수 있게
    static void Flat(string p)
    {
        AssetDatabase.ImportAsset(p); var i = (TextureImporter)AssetImporter.GetAtPath(p); if (i.isReadable && !i.mipmapEnabled && i.npotScale == TextureImporterNPOTScale.None && i.textureCompression == TextureImporterCompression.CompressedHQ) return; i.isReadable = true; i.mipmapEnabled = false; i.npotScale = TextureImporterNPOTScale.None; i.alphaIsTransparency = true; i.wrapMode = TextureWrapMode.Clamp; i.maxTextureSize = 4096; i.textureCompression = TextureImporterCompression.CompressedHQ; i.SaveAndReimport();
    }
}
