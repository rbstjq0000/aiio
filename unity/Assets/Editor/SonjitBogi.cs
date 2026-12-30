#if IYAGI || UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 말할 때 손짓이랑 버릇을 시간대로 늘어놓은 사진. 게임을 안 뽑아도 됨
// 돌리기: ./shot.sh sonjit <나갈파일.png> 이름:손짓[:각도[:칸 수]],…   이름이 @로 시작하면 그 이름으로 "말"을 하게 함(@덕배:글)
public static class SonjitBogi
{
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    public static void Run()
    {
        int code = 0; try { Do(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code);
    }
    static void Do()
    {
        var list = Arg("-only", "all").Split(','); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.62f, .62f, .66f);
        var sun = new GameObject("해").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.3f; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(52, 150, 0);
        var gr = GameObject.CreatePrimitive(PrimitiveType.Plane); gr.transform.localScale = Vector3.one * 4; var gm = new Material(Shader.Find("Universal Render Pipeline/Lit")); gm.SetColor("_BaseColor", new Color(.72f, .66f, .50f)); gm.SetFloat("_Smoothness", .05f); gr.GetComponent<Renderer>().sharedMaterial = gm;
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.80f, .84f, .88f); cam.fieldOfView = 26; cam.nearClipPlane = .05f; Momjit.Edit = true; FolkAnim.real = true; Random.InitState(7);
        int W = 210, H = 250, C = 10, n = list.Length, M = 8; Texture2D sheet = null;      // 여덟 줄에 한 장
 var all = new Dictionary<string, GameObject>(); const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        for (int r = 0; r < n; r++)
        {
            int R = Mathf.Min(M, n - r / M * M); if (r % M == 0) sheet = new Texture2D(W * C, H * R, TextureFormat.RGB24, false);
            var q = list[r].Split(':'); bool say = q[0].StartsWith("@"); string who = q[0].TrimStart('@'); float yaw = q.Length > 2 ? float.Parse(q[2]) : 28; var g = Object.Instantiate(Resources.Load<GameObject>("Baeu/" + Baeu.Model[who]), new Vector3(0, 0, 0), Quaternion.identity); var f = g.GetComponent<FolkAnim>(); f.Bind(); var a = g.GetComponent<Acting>(); if (a) typeof(Acting).GetMethod("Awake", F)?.Invoke(a, null);
            var b = Baeu.Wrap(g, who); var s = Sonjit.On(b); var m = g.GetComponent<Momjit>(); float T = 0, dt = 1 / 60f; void Step() { T += dt; f.Pose(T, dt); if (a) a.Step_(dt); s.Step(dt); if (m) m.Step(dt); } for (int i = 0; i < 40; i++) { Step(); s.Clear(); }
            var to = g.transform.position + new Vector3(.5f, .95f, 1.3f); float len; if (say) { len = q[1].Count(c => c >= '가' && c <= '힣') * .13f + .3f; s.Talk(q[1], len, to); len += .5f; } else { s.Play(q[1], 0, 0, q[1] is "너" ? to : null); len = (float)typeof(Sonjit).GetField(s.Busy ? "gT" : "pT", F).GetValue(s); if (q[1] is "끄덕" or "도리" or "갸웃") len = (float)typeof(Sonjit).GetField("nT", F).GetValue(s); len = Mathf.Min(len, 4) + .3f; } string did = s.Now; float big = b.big ? 1.32f : 1;
            for (int c = 0; c < C; c++)
            {
                float at = len * (c + .35f) / C; int k = Mathf.Max(1, Mathf.RoundToInt((c == 0 ? at : len / C) / dt)); for (int i = 0; i < k; i++) Step(); var o = g.transform.position + Vector3.up * .70f * big; cam.transform.position = o + Quaternion.Euler(5, 180 - yaw, 0) * new Vector3(0, 0, -3.35f * big); cam.transform.LookAt(o);
                // 한 장 안에서는 살이 뼈를 다시 안 따라가서 그 순간 모양을 떠서 찍음
                Otjarak.On(g).Geo(); var tmp = new List<Object>(); foreach (var k_ in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { var me = new Mesh(); k_.BakeMesh(me, true); var o_ = new GameObject("떠냄"); o_.transform.SetPositionAndRotation(k_.transform.position, k_.transform.rotation); o_.transform.localScale = k_.transform.lossyScale; o_.AddComponent<MeshFilter>().sharedMesh = me; var mr = o_.AddComponent<MeshRenderer>(); mr.sharedMaterials = k_.sharedMaterials; var pb = new MaterialPropertyBlock(); k_.GetPropertyBlock(pb); mr.SetPropertyBlock(pb); k_.forceRenderingOff = true; tmp.Add(o_); tmp.Add(me); }
                var rt = new RenderTexture(W, H, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render(); foreach (var x in tmp) Object.DestroyImmediate(x); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), W * c, H * (R - 1 - r % M)); RenderTexture.active = null; cam.targetTexture = null; rt.Release();
            }
            Debug.Log($"[Shot] {r + 1} {list[r]} -> {did} {len:F2}초"); Object.DestroyImmediate(g); if (r % M == R - 1) { sheet.Apply(); File.WriteAllBytes(Arg("-out", "sonjit.png").Replace(".png", $"{r / M + 1}.png"), sheet.EncodeToPNG()); }
        }
    }
}
#endif
