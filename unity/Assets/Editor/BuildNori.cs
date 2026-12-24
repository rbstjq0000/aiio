using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 놀이 서른다섯 개만 모은 판 짜기. ./shot.sh nori(보여 줄 것) 이나 ./shot.sh noritest(시험용)
public static class BuildNori
{
    const string Scene = "Assets/Scenes/Nori.unity";

    public static void Run()
    {
        int code = 0;
        try
        {
            Make(); bool dev = Shot.Arg("dev", "0") == "1"; string to = Path.GetFullPath(dev ? "Builds/놀이시험/Nori.exe" : "Builds/놀이/Nori.exe");
            string was = PlayerSettings.productName; PlayerSettings.productName = "놀이 서른다섯 개"; PlayerSettings.companyName = "Makcha"; PlayerSettings.SplashScreen.show = false; PlayerSettings.runInBackground = false; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false); PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = to, target = BuildTarget.StandaloneWindows64, options = dev ? BuildOptions.Development : BuildOptions.CompressWithLz4HC }); PlayerSettings.productName = was;
            Debug.Log("[Game] " + r.summary.result + ", 틀린 것 " + r.summary.totalErrors + ", " + r.summary.totalTime.TotalSeconds.ToString("0") + "초, " + (r.summary.totalSize >> 20) + "MB -> " + to); if (r.summary.result != BuildResult.Succeeded) code = 1;
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    static void Make()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); Directory.CreateDirectory("Assets/Ui/Nori");
        var sun = new GameObject("해").AddComponent<Light>(); sun.type = LightType.Directional; sun.color = new Color(1, .95f, .84f); sun.intensity = 1.12f; sun.shadows = LightShadows.Soft; sun.shadowStrength = .62f; sun.transform.rotation = Quaternion.Euler(52, -34, 0);
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = new Color(.72f, .80f, .92f); RenderSettings.ambientEquatorColor = new Color(.66f, .64f, .62f); RenderSettings.ambientGroundColor = new Color(.46f, .40f, .34f); RenderSettings.fog = false; RenderSettings.skybox = null; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
        var cam = new GameObject("카메라") { tag = "MainCamera" }.AddComponent<Camera>(); cam.gameObject.AddComponent<AudioListener>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.75f, .88f, .92f); cam.nearClipPlane = .05f; cam.farClipPlane = 260; var ex = cam.gameObject.AddComponent<UniversalAdditionalCameraData>(); ex.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; ex.renderPostProcessing = false;
        var talk = new GameObject("화면 글", typeof(RectTransform)).AddComponent<Talk>(); talk.bubble = Pic("bubble", 44); talk.key = Pic("key", 26); talk.tail = Pic("tail", 0); talk.font = Letters();
        var n = new GameObject("놀이판").AddComponent<Nori>(); n.cam = cam; n.sun = sun; n.talk = talk; n.font = talk.font; n.paper = talk.bubble; n.lit = Mat("lit", "Universal Render Pipeline/Lit", false); n.glow = Mat("glow", "Universal Render Pipeline/Unlit", false); n.glass = Mat("glass", "Universal Render Pipeline/Unlit", true);
        n.ear = n.gameObject.AddComponent<AudioSource>(); n.ear.playOnAwake = false; n.ear.spatialBlend = 0; n.sheet = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Ui/game.png"); n.back = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Ui/game_bg.png"); n.rects = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Ui/game.txt");
        const string th = "Assets/Ui/Nori/thumbs.png"; if (File.Exists(th)) { AssetDatabase.ImportAsset(th); var i = (TextureImporter)AssetImporter.GetAtPath(th); if (i.maxTextureSize != 4096 || i.mipmapEnabled) { i.maxTextureSize = 4096; i.mipmapEnabled = false; i.npotScale = TextureImporterNPOTScale.None; i.SaveAndReimport(); } n.thumbs = AssetDatabase.LoadAssetAtPath<Texture2D>(th); }
        EditorSceneManager.SaveScene(scene, Scene); AssetDatabase.SaveAssets();
    }

    static Sprite Pic(string s, float edge) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Ui/" + s + ".png");

    static Material Mat(string s, string shader, bool clear)
    {
        string p = "Assets/Ui/Nori/" + s + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, p); }
        if (s == "lit") { m.SetFloat("_Smoothness", .22f); m.SetFloat("_EnvironmentReflections", 0); m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF"); }
        if (clear) { m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = 3000; } EditorUtility.SetDirty(m); return m;
    }

    // 놀이에 나오는 글자만 따로 구움. 슈퍼 쪽 글꼴은 안 건드림
    static TMPro.TMP_FontAsset Letters()
    {
        const string p = "Assets/Ui/Nori/NoriFont.asset"; var set = new SortedSet<char>(Enumerable.Range(32, 95).Select(i => (char)i)); foreach (var f in Directory.GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories)) foreach (var c in File.ReadAllText(f)) if (c >= '가' && c <= '힣') set.Add(c);
        var all = new string(set.ToArray()); var old = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(p); if (old && all.All(c => old.HasCharacter(c))) return old;
        AssetDatabase.DeleteAsset(p); var a = TMPro.TMP_FontAsset.CreateFontAsset("C:/Windows/Fonts/NanumGothic.ttf", 0, 58, 8, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 2048, 2048); bool ok = a.TryAddCharacters(all, out var miss); a.name = "NoriFont"; AssetDatabase.CreateAsset(a, p); a.atlasTexture.name = "Nori Atlas"; a.material.name = "Nori Material"; AssetDatabase.AddObjectToAsset(a.atlasTexture, a); AssetDatabase.AddObjectToAsset(a.material, a);
        a.atlasPopulationMode = TMPro.AtlasPopulationMode.Static; a.material.SetFloat("_FaceDilate", .2f); EditorUtility.SetDirty(a); AssetDatabase.SaveAssets(); Debug.Log("[Build] 글꼴 " + all.Length + "자 " + ok + (string.IsNullOrEmpty(miss) ? "" : " 없음 " + miss)); return AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(p);
    }
}
