using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 화면 가리는 것 치우기. 카메라랑 봐야 할 사람 사이에 낀 배경은 점점이 비우고(Gari.hlsl), 사이에 낀 사람이랑 코앞에 온 사람은 통째로 비쳐 보이게 함
// 장면마다 따로 넣을 것 없이 저절로 붙음. 걸을 때, 이야기할 때, 놀이할 때가 다 여기를 거침. 손만 보이는 내 눈 시점이랑 물건을 코앞에서 보는 자리는 안 건드림
public class Garim : MonoBehaviour
{
    static readonly int Gari_ = Shader.PropertyToID("_Gari"), GariN_ = Shader.PropertyToID("_GariN"); static Garim one; public static bool kkeo;
    class Sa { public FolkAnim f; public Renderer r; public Collider c; public float ga, want; public bool ju; }
    readonly List<Sa> all = new List<Sa>(); readonly List<(Vector3 p, float r)> bol = new List<(Vector3, float)>(); readonly Vector4[] arr = new Vector4[8]; float nextFind, was; Camera cam; FollowCam fc; DdakCam dc; Duel[] duel = { };
#if IYAGI
    readonly List<Baeu> bae = new List<Baeu>();
#endif
    public static float gari, kojap, sec;      // 시험할 때 보는 것. 사람이 화면을 가리던 초, 카메라가 등에 붙어 있던 초, 잰 초

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Kyeogi() { if (one) return; one = new GameObject("화면 치우기").AddComponent<Garim>(); DontDestroyOnLoad(one.gameObject); }
    void OnEnable() => RenderPipelineManager.beginCameraRendering += Jeon; void OnDisable() { RenderPipelineManager.beginCameraRendering -= Jeon; Shader.SetGlobalVector(GariN_, Vector4.zero); }

#if MAKCHA_TEST || DEVELOPMENT_BUILD
    void OnApplicationQuit() => Debug.Log($"[화면] 잰 {sec:0}초, 사람이 비킨 {gari:0.0}초, 등에 붙은 {kojap:0.0}초");
#endif
    public static IEnumerable<FolkAnim> Saram() { if (!one) yield break; foreach (var s in one.all) if (s.f && s.f.isActiveAndEnabled) yield return s.f; }      // 지금 장면에 있는 사람들
    void Chat()
    {
        nextFind = Real.Now + .6f; var l = FindObjectsByType<FolkAnim>(FindObjectsSortMode.None); for (int i = all.Count - 1; i >= 0; i--) if (!all[i].f) all.RemoveAt(i); foreach (var f in l) { if (all.Exists(a => a.f == f)) continue; all.Add(new Sa { f = f, r = f.GetComponentInChildren<SkinnedMeshRenderer>() }); }
        duel = FindObjectsByType<Duel>(FindObjectsSortMode.None); cam = Camera.main; if (cam && cam.clearFlags == CameraClearFlags.Skybox && UnityEngine.SceneManagement.SceneManager.GetActiveScene().name is ("Pc" or "Oh")) { cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.010f, .012f, .020f); }      // 창 없는 지하랑 오락실은 벽을 비우면 환한 하늘이 허옇게 새어 나왔음
        fc = cam ? cam.GetComponent<FollowCam>() : null; dc = cam ? cam.GetComponent<DdakCam>() : null;
    }
    static float Ground(Vector3 a, Vector3 b) { a.y = b.y = 0; return (a - b).magnitude; }
    // 두 토막 사이 거리. b0~b1이 몸, a0~a1이 눈길. u는 눈길에서 얼마나 간 데인가(0~1)
    static readonly List<Vector3> bomP = new List<Vector3>(); static int bomF = -9; public static void Bom(Vector3 p) { if (bomF != Time.frameCount) bomP.Clear(); bomP.Add(p); bomF = Time.frameCount; }      // 이번 장에 꼭 보여야 하는 자리. 여러 번 부르면 다 지킴
    static float Sai(Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1, out float u)
    {
        float best = 9; u = 0; for (int i = 0; i <= 5; i++) { var p = Vector3.Lerp(b0, b1, i / 5f); var d = a1 - a0; float t = Mathf.Clamp01(Vector3.Dot(p - a0, d) / d.sqrMagnitude), m = (a0 + d * t - p).magnitude; if (m < best) { best = m; u = t; } } return best;
    }

    void Jeon(ScriptableRenderContext _, Camera c)
    {
        if (Time.frameCount == was) { if (c != cam) Shader.SetGlobalVector(GariN_, Vector4.zero); return; } if (Real.Now >= nextFind || !cam) Chat(); if (c != cam) { Shader.SetGlobalVector(GariN_, Vector4.zero); return; }
        was = Time.frameCount; float dt = Mathf.Min(Real.Dt, .1f); bol.Clear(); foreach (var s in all) { s.want = 0; s.ju = false; } var eye = cam.transform.position; float kot = 0, nat = -999; bool nun = cam.nearClipPlane < .03f; int mode = 0;
        if (!kkeo && !nun)
        {
#if IYAGI
            if (Iyagi.one && Iyagi.one.eye && Iyagi.one.eye.Shooting) { mode = 1; bae.Clear(); Iyagi.one.eye.Boryeo(bae); foreach (var b in bae) { if (bol.Count < 6 && b.isActiveAndEnabled) bol.Add((b.Top - Vector3.up * .12f, .26f)); foreach (var s in all) if (s.f == b.folk) s.ju = true; } }
            else
#endif
            if (fc && fc.enabled) { if (fc.Mix < .35f && fc.target) { mode = 2; kot = .5f; var t = fc.target.position; float tall = Mathf.Max(.5f, fc.aim.y); bol.Add((t + Vector3.up * tall, .50f)); bol.Add((t + Vector3.up * tall * .55f, .40f)); foreach (var s in all) if (s.f && s.f.transform == fc.target) { s.ju = true; if (s.f.HeadBone) nat = Mathf.Min(t.y + .76f, s.f.HeadBone.position.y - .20f); } } }      // 책상이나 걸상처럼 다리만 가리는 것은 안 비움. 상판에 구멍이 나서 탄 자국처럼 보임
            else if (dc && dc.enabled && dc.keep.Count > 0) { mode = 3; for (int i = 0; i < dc.keep.Count && bol.Count < 8; i++) bol.Add((dc.keep[i], .20f)); }
#if EOL
            else if (EolPan.NaT is { } na && na) { mode = 4; kot = .45f; bol.Add((na.position + Vector3.up * 1.12f, .42f)); bol.Add((na.position + Vector3.up * .60f, .36f)); }      // 얼음땡, 술래잡기
#endif
            // 떼로 뛰는 놀이처럼 따로 안 적어 둔 놀이는 주인공을 잡음
            else if (dc && dc.enabled) foreach (var d in duel) if (d && d.Nollim && d.cam == dc && d.me) { mode = 4; kot = .45f; foreach (var s in all) if (s.f && s.f.gameObject == d.me.gameObject) { s.ju = true; var h = s.f.HeadBone.position + Vector3.up * .06f; bol.Add((h, .30f)); bol.Add((Vector3.Lerp(d.me.transform.position, h, .55f), .24f)); } break; }
        }
        float dt_ = dt * 5; bool ga = false; bool bo = Time.frameCount - bomF <= 1;
        foreach (var s in all)
        {
            if (!s.f || !s.f.isActiveAndEnabled || !s.r || !s.r.enabled) { if (s.ga > 0 && s.f) s.f.Bichim(s.ga = 0); continue; }
            if (mode > 0)
            {
                var h = s.f.HeadBone ? s.f.HeadBone.position : s.f.transform.position + Vector3.up * 1.1f; var foot = s.f.transform.position + Vector3.up * .25f; if (foot.y > h.y - .2f) foot = h - Vector3.up * .2f; float n = 9; for (int i = 0; i <= 5; i++) n = Mathf.Min(n, (Vector3.Lerp(foot, h, i / 5f) - eye).magnitude);
                if (s.ju && (mode == 2 || mode == 4)) { s.want = Mathf.InverseLerp(.62f, .34f, n) * .85f; }
                else
                {
                    // 놀이에서는 꼭 나와야 하는 자리가 자기 몸인 사람도 있음. 그 자리는 빼고 딴 자리만 봄
                    foreach (var (p, r) in bol) { if (mode == 3 && Ground(p, h) < .34f && p.y < h.y + .3f || mode == 1 && s.ju) continue; float m = Sai(eye, p, foot, h + Vector3.up * .06f, out float u); float left = (1 - u) * (p - eye).magnitude; if (left > (mode == 4 ? .85f : .42f) && u > .02f) s.want = Mathf.Max(s.want, Mathf.InverseLerp(.27f, .17f, m) * (mode == 1 ? .5f : mode >= 3 ? .62f : .80f)); }
                    if (!(mode == 1 && s.ju)) s.want = Mathf.Max(s.want, Mathf.InverseLerp(mode == 3 ? .52f : .80f, mode == 3 ? .30f : .50f, n));
                }
            }
            // 손끝으로 그리는 자리가 제 머리나 어깨에 가리면 몸이 비켜 줌(칠판)
            if (bo) { var h = s.f.HeadBone ? s.f.HeadBone.position + Vector3.up * .07f : s.f.transform.position + Vector3.up * 1.1f; foreach (var bp in bomP) { float m = Sai(eye, bp, s.f.transform.position + Vector3.up * .55f, h, out float u); if (u > .02f && u < .985f) s.want = Mathf.Max(s.want, Mathf.InverseLerp(.26f, .15f, m) * .78f); } }
            float g = Mathf.MoveTowards(s.ga, s.want, dt_); if (g != s.ga) s.f.Bichim(s.ga = g); if (s.ga > .4f && !s.ju) ga = true;
        }
        for (int i = 0; i < bol.Count; i++) arr[i] = new Vector4(bol[i].p.x, bol[i].p.y, bol[i].p.z, bol[i].r); Shader.SetGlobalVectorArray(Gari_, arr); Shader.SetGlobalVector(GariN_, new Vector4(bol.Count, kot, nat, 0));
        if (mode > 0) { sec += dt; if (ga) gari += dt; if (mode == 2 && fc.target && (eye - fc.target.position - fc.aim).magnitude < 1.05f) kojap += dt; }
    }
}
