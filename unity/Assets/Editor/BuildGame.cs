using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// 켜 볼 수 있는 윈도우 파일로 뽑기. ./shot.sh game(보여 줄 것) 이나 ./shot.sh test(시험용), ./shot.sh film(영상 찍기용. 시험용이랑 같은데 구석에 Development Build 글씨가 없음)
public static class BuildGame
{
    public static void Run()
    {
        int code = 0;
        try
        {
            string kind = Shot.Arg("dev", "0"); bool dev = kind == "1", film = kind == "2"; string to = Path.GetFullPath(dev ? "Builds/시험/Makcha.exe" : film ? "Builds/찍기/Makcha.exe" : "Builds/막차/Makcha.exe");
            PlayerSettings.productName = "막차"; PlayerSettings.companyName = "Makcha"; PlayerSettings.SplashScreen.show = false; PlayerSettings.runInBackground = false; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false); PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { UnityEngine.Rendering.GraphicsDeviceType.Direct3D11 });
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Super", "Mun", "Gyo", "Nol", "Dan", "Jip", "Oh", "Pc", "Un", "Geori" }.Select(s => $"Assets/Scenes/{s}.unity").ToArray(), locationPathName = to, target = BuildTarget.StandaloneWindows64, extraScriptingDefines = film ? new[] { "MAKCHA_TEST" } : null, options = dev ? BuildOptions.Development : film ? BuildOptions.CompressWithLz4 : BuildOptions.CompressWithLz4HC });
            Debug.Log("[Game] " + r.summary.result + ", 틀린 것 " + r.summary.totalErrors + ", " + r.summary.totalTime.TotalSeconds.ToString("0") + "초, " + (r.summary.totalSize >> 20) + "MB -> " + to);
            if (r.summary.result != BuildResult.Succeeded) code = 1;
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    // 뛰기만 해 보는 판. ./shot.sh ttwi -
    public static void Ttwi() => One("뛰기", "Ttwi", "TTWI");

    // 얼음땡 회색 판. ./shot.sh eol -
    public static void Oj() => Eol_("오징어", "Ojing", "EOL", "OJ");      // 오징어. ./shot.sh oj -
    public static void Sum() => Eol_("숨바꼭질", "Sumbakkok", "EOL", "SUM");      // 숨바꼭질. ./shot.sh sum -
    public static void Eol() => Eol_("얼음땡", "Eoreum", "EOL");
    public static void Nolda() { Marks(); if (Shot.Arg("quick", "0") != "1") BuildEol.Nori(); One("놀이터", "Nolda", "EOL", "NOL"); }      // 놀이터에서 그냥 놀기. ./shot.sh nolda - (앞에 QUICK=1이면 놀이터는 새로 안 짬)
    // 이야기. 장면 열 개에 얼음땡까지. ./shot.sh iyagi - (시험도 이 파일로 됨)
    public static void Iyagi() { if (!Ready_()) return; Build_(new[] { "Super", "Mun", "Gyo", "Nol", "Dan", "Jip", "Oh", "Pc", "Un", "Geori", "Sangga", "Danji" }, "이야기", "Iyagi", "EOL", "IYAGI", "MAKCHA_TEST"); }
    static bool Ready_() { try { Marks(); BuildEol.Nori(); BuildEol.Sang(); BuildIyagi.Ready(); Nun.Ready(); return true; } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return false; } }
    static void Eol_(string name, string exe, params string[] marks) { Marks(); BuildEol.Nori(); BuildEol.Sang(); One(name, exe, marks); }
    static void Marks()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Eol")) AssetDatabase.CreateFolder("Assets/Resources", "Eol");
        foreach (var (n, sh) in new[] { ("box", "Universal Render Pipeline/Lit"), ("line", "Universal Render Pipeline/Unlit") }) if (!AssetDatabase.LoadAssetAtPath<Material>($"Assets/Resources/Eol/{n}.mat")) AssetDatabase.CreateAsset(new Material(Shader.Find(sh)), $"Assets/Resources/Eol/{n}.mat");
        // 나를 가리는 상자를 비쳐 보이게 하는 것
        if (!AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Eol/see.mat")) { var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", 10); m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", 10); m.SetFloat("_ZWrite", 0); m.SetOverrideTag("RenderType", "Transparent"); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; AssetDatabase.CreateAsset(m, "Assets/Resources/Eol/see.mat"); }
    }

    // 팽이만. ./shot.sh paeng - (시험도 이 파일로 됨)
    public static void Paeng() => One_("Mun", "팽이", "Paengi", "PAENG", "MAKCHA_TEST");

    static void One(string name, string exe, params string[] mark) => One_("Nol", name, exe, mark);
    static void One_(string scene, string name, string exe, params string[] mark) => Build_(new[] { scene }, name, exe, mark);
    static void Build_(string[] scene, string name, string exe, params string[] mark)
    {
        int code = 1; try
        {
            string was = PlayerSettings.productName, to = Path.GetFullPath($"Builds/{name}/{exe}.exe"); PlayerSettings.productName = name; PlayerSettings.SplashScreen.show = false;
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = scene.Select(s => $"Assets/Scenes/{s}.unity").ToArray(), locationPathName = to, target = BuildTarget.StandaloneWindows64, extraScriptingDefines = mark, options = BuildOptions.CompressWithLz4 }); PlayerSettings.productName = was; AssetDatabase.SaveAssets();
            Debug.Log("[Game] " + r.summary.result + ", 틀린 것 " + r.summary.totalErrors + ", " + r.summary.totalTime.TotalSeconds.ToString("0") + "초 -> " + to); if (r.summary.result == BuildResult.Succeeded) code = 0;
        }
        catch (Exception e) { Debug.LogException(e); }
        EditorApplication.Exit(code);
    }
}
