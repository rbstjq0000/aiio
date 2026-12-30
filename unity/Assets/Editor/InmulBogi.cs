#if IYAGI || UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// 사람 하나씩 크게 찍기. 뒤가 비치는 그림이라 성격표나 메뉴 카드에 바로 얹음. 게임을 안 뽑아도 됨
// 돌리기: ./shot.sh inmul <나갈폴더> 이름:손짓:표정:각도:때(0~1),…   표정은 Resources/Eolgul 이름(heh, him, ul …). 비우면 제 얼굴. 여섯째 칸에 전신이라고 적으면 발까지. 이름 대신 모델 이름(ajeo14)도 됨
public static class InmulBogi
{
    static string Arg(string k, string d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    public static void Run() { int code = 0; try { Do(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    static void Do()
    {
        var list = Arg("-only", "all").Split(','); string dir = Arg("-out", "."); Directory.CreateDirectory(dir); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.64f, .64f, .68f);
        var sun = new GameObject("해").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.3f; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(48, 155, 0);
        var cam = new GameObject("눈").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0, 0, 0, 0); cam.fieldOfView = 22; cam.nearClipPlane = .05f; cam.allowHDR = false; Momjit.Edit = true; FolkAnim.real = true; Random.InitState(7); const int W = 520, H = 620; const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        for (int r = 0; r < list.Length; r++)
        {
            var q = list[r].Split(':'); string who = q[0], jit = q.Length > 1 ? q[1] : "", pyo = q.Length > 2 ? q[2] : ""; float yaw = q.Length > 3 && q[3] != "" ? float.Parse(q[3]) : 20, at = q.Length > 4 ? float.Parse(q[4]) : .5f; string model = Baeu.Model.TryGetValue(who, out var mo) ? mo : who; bool jeon = q.Length > 5 && q[5] == "전신";
            var g = Object.Instantiate(Resources.Load<GameObject>("Baeu/" + model), Vector3.zero, Quaternion.identity); var f = g.GetComponent<FolkAnim>(); f.Bind(); var a = g.GetComponent<Acting>(); if (a) typeof(Acting).GetMethod("Awake", F)?.Invoke(a, null); if (pyo != "") f.Over(Resources.Load<Texture2D>("Eolgul/" + model + "_" + pyo));
            var b = Baeu.Wrap(g, who); var s = Sonjit.On(b); var m = g.GetComponent<Momjit>(); float T = 0, dt = 1 / 60f; void Step() { T += dt; f.Pose(T, dt); if (a) a.Step_(dt); s.Step(dt); if (m) m.Step(dt); } for (int i = 0; i < 40; i++) { Step(); s.Clear(); }
            float len = .5f; if (jit != "") { s.Play(jit, 0, 0, jit is "너" ? new Vector3(.5f, .95f, 1.3f) : null); len = (float)typeof(Sonjit).GetField(s.Busy ? "gT" : "pT", F).GetValue(s); if (jit is "끄덕" or "도리" or "갸웃") len = (float)typeof(Sonjit).GetField("nT", F).GetValue(s); } for (int i = 0, k = Mathf.Max(1, Mathf.RoundToInt(len * at / dt)); i < k; i++) Step();
            float big = b.big || model.StartsWith("ajeo") ? 1.32f : 1; if (q.Length > 5 && q[5] == "얼굴") big *= .62f; var o = Vector3.up * (q.Length > 5 && q[5] == "얼굴" ? 1.52f : (jeon ? .70f : .885f) * big); cam.transform.position = o + Quaternion.Euler(4, 180 - yaw, 0) * new Vector3(0, 0, (jeon ? -4.05f : -2.75f) * big); cam.transform.LookAt(o);
            Otjarak.On(g).Geo(); var tmp = new List<Object>(); foreach (var k_ in g.GetComponentsInChildren<SkinnedMeshRenderer>()) { var me = new Mesh(); k_.BakeMesh(me, true); var o_ = new GameObject("떠냄"); o_.transform.SetPositionAndRotation(k_.transform.position, k_.transform.rotation); o_.transform.localScale = k_.transform.lossyScale; o_.AddComponent<MeshFilter>().sharedMesh = me; var mr = o_.AddComponent<MeshRenderer>(); mr.sharedMaterials = k_.sharedMaterials; var pb = new MaterialPropertyBlock(); k_.GetPropertyBlock(pb); mr.SetPropertyBlock(pb); k_.forceRenderingOff = true; tmp.Add(o_); tmp.Add(me); }
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32) { antiAliasing = 8 }; cam.targetTexture = rt; cam.Render(); foreach (var x in tmp) Object.DestroyImmediate(x); RenderTexture.active = rt; var t = new Texture2D(W, H, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); RenderTexture.active = null; cam.targetTexture = null; rt.Release();
            File.WriteAllBytes(Path.Combine(dir, $"{r:00}_{who}_{jit}_{pyo}.png"), t.EncodeToPNG()); Debug.Log($"[Shot] {r} {list[r]} {len:F2}초"); Object.DestroyImmediate(g);
        }
    }
}
#endif
