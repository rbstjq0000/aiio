using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// 켜 볼 수 있는 윈도우 파일로 뽑기. ./shot.sh game(보여 줄 것) 이나 ./shot.sh test(시험용)
public static class BuildGame
{
    public static void Run()
    {
        int code = 0;
        try
        {
            bool dev = Shot.Arg("dev", "0") == "1"; string to = Path.GetFullPath(dev ? "Builds/시험/Makcha.exe" : "Builds/막차/Makcha.exe");
            PlayerSettings.productName = "막차"; PlayerSettings.companyName = "Makcha"; PlayerSettings.SplashScreen.show = false; PlayerSettings.runInBackground = false; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false); PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { UnityEngine.Rendering.GraphicsDeviceType.Direct3D11 });
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Super", "Mun", "Gyo", "Nol", "Dan", "Jip", "Oh", "Pc" }.Select(s => $"Assets/Scenes/{s}.unity").ToArray(), locationPathName = to, target = BuildTarget.StandaloneWindows64, options = dev ? BuildOptions.Development : BuildOptions.CompressWithLz4HC });
            Debug.Log("[Game] " + r.summary.result + ", 틀린 것 " + r.summary.totalErrors + ", " + r.summary.totalTime.TotalSeconds.ToString("0") + "초, " + (r.summary.totalSize >> 20) + "MB -> " + to);
            if (r.summary.result != BuildResult.Succeeded) code = 1;
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }
}
