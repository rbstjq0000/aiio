using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// 창 없이 사진 찍기.
// Unity.exe -batchmode -projectPath unity -executeMethod Shot.Run -scene Assets/Scenes/Super.unity -out 어디 -logFile 로그
// 장면 안에서 이름이 "Shot_"으로 시작하는 카메라마다 한 장. 하나도 없으면 메인 카메라
public static class Shot
{
    public static string Arg(string key, string def)
    {
        var a = Environment.GetCommandLineArgs();
        for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-" + key) return a[i + 1];
        return def;
    }

    public static void Run()
    {
        int code = 0;
        try
        {
            var scene = Arg("scene", "Assets/Scenes/Super.unity");
            EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
            TakeAll(Arg("out", "Shots"), Arg("only", ""));
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    public static void TakeAll(string dir, string only)
    {
        Directory.CreateDirectory(dir);
        int n = 0;
        // 멈춘 장면이라 사람 자세랑 먼지를 직접 흘려 줌
        foreach (var f in UnityEngine.Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) { f.Bind(); f.Pose(1.2f, 0); }
        foreach (var p in UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) p.Simulate(14, true, true);
        foreach (var cam in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!cam.name.StartsWith("Shot_")) continue;
            var name = cam.name.Substring(5);
            if (only != "" && only != "all" && Array.IndexOf(only.Split(','), name) < 0) continue;
            Take(cam, Path.Combine(dir, name + ".png"), 1600, 900);
            n++;
        }
        if (n == 0 && Camera.main != null) { Take(Camera.main, Path.Combine(dir, "main.png"), 1600, 900); n = 1; }
        Debug.Log("[Shot] " + n + "장 찍음 -> " + Path.GetFullPath(dir));
    }

    // 걸음을 여덟 칸으로 나눠 옆에서 찍기. 윗줄 걷기 한 바퀴, 아랫줄 투스텝 반 바퀴
    public static void Gait()
    {
        int code = 0;
        try
        {
            // 한 번 그릴 때 한 자세밖에 안 나와서 여덟 명을 나란히 세움
            EditorSceneManager.OpenScene("Assets/Scenes/Super.unity", OpenSceneMode.Single); var w = UnityEngine.Object.FindAnyObjectByType<Walker>(); var cam = Camera.main; cam.orthographic = true; cam.orthographicSize = .88f; w.runSpeed = 2.9f;
            string dir = Arg("out", "Shots"); Directory.CreateDirectory(dir);
            for (int r = 0; r < 2; r++) for (int i = 0; i < 8; i++)
            {
                var g = UnityEngine.Object.Instantiate(w.gameObject, new Vector3(r * 9 - 8.1f + i * .88f, 0, 6), Quaternion.Euler(0, 90, 0)); var f = g.GetComponent<FolkAnim>(); f.Bind(); f.look = null;
                f.speed = r == 0 ? w.walkSpeed : w.runSpeed; f.phase = i / 8f * (2 - r) * Mathf.PI; f.Pose(1, 0);
            }
            w.gameObject.SetActive(false);
            for (int r = 0; r < 2; r++) { cam.transform.SetPositionAndRotation(new Vector3(r * 9 - 5.02f, .74f, 12), Quaternion.Euler(0, 180, 0)); Take(cam, Path.Combine(dir, "g" + r + ".png"), 1900, 450); }
            Debug.Log("[Shot] 걸음 두 줄");
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    static void Take(Camera cam, string path, int w, int h)
    {
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 1 };
        rt.Create();
        var was = cam.enabled; var go = cam.gameObject.activeSelf;
        cam.gameObject.SetActive(true); cam.enabled = true;
        var req = new RenderPipeline.StandardRequest { destination = rt };
        // 그림자랑 빛 모으기가 자리 잡게 몇 번 돌리고 마지막 걸 씀
        for (int i = 0; i < 4; i++)
        {
            if (RenderPipeline.SupportsRenderRequest(cam, req)) RenderPipeline.SubmitRenderRequest(cam, req);
            else { cam.targetTexture = rt; cam.Render(); cam.targetTexture = null; }
        }
        var old = RenderTexture.active; RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
        RenderTexture.active = old;
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex); rt.Release();
        cam.enabled = was; cam.gameObject.SetActive(go);
    }
}
