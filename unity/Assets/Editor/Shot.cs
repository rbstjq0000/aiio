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

    // 물건 만지는 자세를 하나씩 멈춰 놓고 찍기
    public static void Things()
    {
        int code = 0;
        try
        {
            string dir = Arg("out", "Shots"); Directory.CreateDirectory(dir); int n = 0;
            for (int i = 0; i < 3; i++) for (int k = 0; ; k++)
            {
                EditorSceneManager.OpenScene("Assets/Scenes/Super.unity", OpenSceneMode.Single); var t = UnityEngine.Object.FindAnyObjectByType<Toucher>(); var all = UnityEngine.Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None); foreach (var f in all) f.Bind();
                foreach (var th in t.things) if (PrefabUtility.IsAnyPrefabInstanceRoot(th.gameObject)) PrefabUtility.UnpackPrefabInstance(th.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);   // 안 풀면 하드를 손에 못 옮김
                var cam = t.cam.GetComponent<Camera>(); var was = cam.transform.position; if (!t.things[i].Still(t, k)) break;
                for (int q = 0; q < 2; q++) foreach (var f in all) f.Pose(1.2f, 0);
                if (t.Holding) foreach (var r in t.body.palm.GetComponentsInChildren<Renderer>()) Debug.Log($"[Shot] 손에 든 것 {r.name} 크기 {r.bounds.size} 자리 {r.bounds.center} 손 {t.body.palm.position} 배율 {t.body.palm.lossyScale.x} {r.transform.lossyScale.x} 입 {t.body.Mouth} 목표 {t.body.grip[0].at}");
                if (cam.transform.position == was) { var b = t.transform; cam.transform.position = b.position + b.forward * 1.9f + b.right * 1.0f + Vector3.up * 1.15f; cam.transform.LookAt(b.position + Vector3.up * .68f); cam.fieldOfView = 34; }
                foreach (var p in UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) if (p.name != "김" || k == 0) p.Simulate(p.name == "김" ? 1.6f : 14, true, true);
                Take(cam, Path.Combine(dir, t.things[i].name + k + ".png"), 1280, 720); n++;
            }
            Debug.Log("[Shot] 물건 " + n + "장");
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
