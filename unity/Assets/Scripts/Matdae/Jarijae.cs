#if MAKCHA_TEST || DEVELOPMENT_BUILD
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// 시험용(Gwanjae.cs의 나머지 반쪽). 사람을 뺀 물건만 위에서 내려다본 높이를 재서 허공에 앉은 것, 물건 속에 든 몸, 뜬 발을 찾음. 막은 상자가 아니라 그려진 모양으로 재니 진짜 보이는 것이랑 같음
public partial class Gwanjae
{
    const int NJ = 32; const float Pok = .20f, Wi = 1.15f, Arae = .35f; Camera jc; RenderTexture jd, jf; int jn, jBusy; readonly HashSet<Renderer> gyeop = new HashSet<Renderer>(); float jGy;
    struct Jari { public Momgwan m; public Vector3 p, hip, fl, fr, v; public float head, rest, yaw, dt, sc; public Vector3 kl, kr; public string who; }
    readonly Dictionary<Momgwan, (Vector3 p, float t)> jw = new Dictionary<Momgwan, (Vector3, float)>();
    void Jarida(Camera mc)
    {
        if (!jc) { jc = new GameObject("자리 재는 눈").AddComponent<Camera>(); DontDestroyOnLoad(jc.gameObject); jc.enabled = false; jc.orthographic = true; jc.orthographicSize = Pok; jc.aspect = 1; jc.nearClipPlane = 0; jc.farClipPlane = Wi + Arae; jc.cullingMask = ~(1 << 31 | 1 << 5); jc.clearFlags = CameraClearFlags.SolidColor; jc.allowMSAA = false; jd = new RenderTexture(NJ, NJ, 32, RenderTextureFormat.Depth); jf = new RenderTexture(NJ, NJ, 0, RenderTextureFormat.RFloat); jc.targetTexture = jd; }
        jGy -= Real.Dt; if (jGy <= 0) { jGy = .4f; foreach (var m in all) if (m) foreach (var r in m.GetComponentsInChildren<Renderer>(true)) if (r.gameObject.layer != 31 && !r.GetComponent<Collider>()) r.gameObject.layer = 31; }
        if (all.Count == 0 || jBusy > 2) return; for (int q = 0; q < all.Count; q++)
        {
            var m = all[jn++ % all.Count]; if (!m || !m.isActiveAndEnabled || (m.transform.position - mc.transform.position).sqrMagnitude > 64) continue; var see = mc.WorldToViewportPoint(m.b[0].position); if (see.z < .1f || see.x < -.05f || see.x > 1.05f || see.y < -.2f || see.y > 1.2f || m.transform.up.y < .8f) continue;
            var p = m.transform.position; float dt = .1f; Vector3 v = default; if (jw.TryGetValue(m, out var o)) { dt = Mathf.Clamp(Time.time - o.t, .01f, .4f); v = (p - o.p) / Mathf.Max(.01f, Time.time - o.t); } jw[m] = (p, Time.time); var hp = m.b[0].position; float sc = m.transform.lossyScale.x;
            var j = new Jari { m = m, p = p, hip = hp, head = m.b[3].position.y - hp.y, fl = m.b[8].position, fr = m.b[9].position, kl = m.b[6].position, kr = m.b[7].position, v = v, dt = dt, rest = m.folk.HipRest * sc, sc = sc }; jc.transform.SetPositionAndRotation(new Vector3(hp.x, p.y + Wi, hp.z), Quaternion.Euler(90, 0, 0)); jc.Render(); Graphics.Blit(jd, jf); jBusy++; AsyncGPUReadback.Request(jf, 0, TextureFormat.RFloat, r => { jBusy--; if (!r.hasError && j.m) Bwa(j, r.GetData<float>().ToArray()); }); return;
        }
    }
    readonly float[] jh = new float[NJ * NJ]; readonly Dictionary<Momgwan, int> jstreak = new Dictionary<Momgwan, int>();
    void Bwa(Jari j, float[] d)
    {
        bool rz = SystemInfo.usesReversedZBuffer; int full = 0, body = 0, nb = 0; float bTop = -9; var sit = new List<float>(); float step = 2 * Pok / NJ;
        for (int y = 0; y < NJ; y++) for (int x = 0; x < NJ; x++)
        {
            float z = d[y * NJ + x]; if (rz) z = 1 - z; float h = Wi - z * (Wi + Arae), u = (x + .5f) * step - Pok, w = (y + .5f) * step - Pok, r = Mathf.Sqrt(u * u + w * w); if (z < .999f) full++; if (r < .075f) { nb++; if (h > .15f && z < .999f) { body++; bTop = Mathf.Max(bTop, h); } } if (r < .11f) sit.Add(z > .999f ? -Arae : h);
        }
        if (full < 20) return; sit.Sort(); float under = sit[(int)(sit.Count * .72f)], hip = j.hip.y - j.p.y, bot = hip - .075f * j.rest / .58f; var ft = (j.fl + j.fr) / 2; float back = new Vector2(ft.x - j.hip.x, ft.z - j.hip.z).magnitude, near = Mathf.Min(new Vector2(j.fl.x - j.hip.x, j.fl.z - j.hip.z).magnitude, new Vector2(j.fr.x - j.hip.x, j.fr.z - j.hip.z).magnitude), foot = Mathf.Min(j.fl.y, j.fr.y) - j.p.y; bool low = hip < j.rest * .80f; string b = ""; if (Iyagi.one) foreach (var q in Iyagi.All) if (q && q.folk == j.m.folk) b = q.body + q.doing; if (b == "" && j.m.TryGetComponent<Acting>(out var a) && a.w > .3f) b = "자세"; string mv = j.v.magnitude > .25f ? " 움직임" : "";
        if (j.m && j.head < .22f) return; bool kneel = Mathf.Min(j.kl.y, j.kr.y) - j.p.y - Mathf.Max(0, under) < .13f, air = low && !kneel && near > .175f * j.rest / .58f && bot - under > .06f && j.v.magnitude < .3f; int n0 = jstreak.TryGetValue(j.m, out var sk) ? sk : 0; jstreak[j.m] = air ? n0 + 1 : 0;
        if (air && n0 > 2) Neo(j.m, $"허공 앉기 {b}", (bot - under) * 100, j.m.b[0], new Vector3(bot, under, near), j.dt);
        else if (low && !air && under - bot > .05f && under < hip + .25f) Neo(j.m, $"엉덩이 파묻힘 {b}", (under - bot) * 100, j.m.b[0], new Vector3(bot, under, near), j.dt);
        else if (!low && body > nb * .6f && bTop > .18f) Neo(j.m, $"물건 속 {b}{mv}", bTop * 100, j.m.b[0], new Vector3(bTop, hip, 0), j.dt);
    }
}
#endif
