using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// 앉을 데 재기. 앉으라고 하면 그 자리 밑에 진짜 뭐가 있는지 위에서 한 번 내려다봄(사람은 빼고 물건만).
// 있으면 그 높이에 엉덩이를 맞추고, 조금 비껴 있으면 거기로 옮겨 앉고, 아무것도 없으면 허공에 앉지 않고 바닥에 앉음. 막은 상자가 아니라 그려진 모양으로 재니 보이는 것이랑 같음
public static class Anjal
{
    const int N = 64; const float Pok = .80f, Wi = 1.05f, Arae = .62f; static Camera eye; static RenderTexture d, f;
    // hip은 엉덩이 자리, badak은 발 디딘 높이. 다 재면 bwa(받치는 높이. 아무것도 없으면 0 근처, 못 쟀으면 -9)랑 옮길 만큼을 알려 줌. ap은 앉아서 볼 쪽
    public static void Jae(Vector3 hip, float badak, Vector3 ap, System.Action<float, Vector3> bwa)
    {
        if (!SystemInfo.supportsAsyncGPUReadback || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) { bwa(-9, default); return; }
        if (!eye) { eye = new GameObject("앉을 데 보는 눈").AddComponent<Camera>(); Object.DontDestroyOnLoad(eye.gameObject); eye.enabled = false; eye.orthographic = true; eye.orthographicSize = Pok; eye.aspect = 1; eye.nearClipPlane = 0; eye.farClipPlane = Wi + Arae; eye.cullingMask = ~(1 << 5); eye.clearFlags = CameraClearFlags.SolidColor; eye.allowMSAA = false; }
        if (!d) { d = new RenderTexture(N, N, 32, RenderTextureFormat.Depth); f = new RenderTexture(N, N, 0, RenderTextureFormat.RFloat); } eye.targetTexture = d;
        var off = new System.Collections.Generic.List<Renderer>(); foreach (var a in Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) if ((a.transform.position - hip).sqrMagnitude < 9) foreach (var r in a.GetComponentsInChildren<Renderer>()) if (!r.forceRenderingOff) { r.forceRenderingOff = true; off.Add(r); }
        eye.transform.SetPositionAndRotation(new Vector3(hip.x, badak + Wi, hip.z), Quaternion.Euler(90, 0, 0)); eye.Render(); Graphics.Blit(d, f); foreach (var r in off) r.forceRenderingOff = false;
        AsyncGPUReadback.Request(f, 0, TextureFormat.RFloat, q =>
        {
            if (q.hasError) { bwa(-9, default); return; } var v = q.GetData<float>().ToArray(); bool rz = SystemInfo.usesReversedZBuffer; for (int i = 0; i < v.Length; i++) { float z = rz ? 1 - v[i] : v[i]; v[i] = z > .999f ? -Arae : Wi - z * (Wi + Arae); }
            float h0 = Dul(v, 0, 0, .11f, out bool ok); if (!ok) { bwa(-9, default); return; } if (h0 > .16f) { bwa(h0, default); return; }
            float g = Dul(v, ap.x * .42f, ap.z * .42f, .07f, out ok); if (ok && Mathf.Abs(h0) < .10f && g < -.18f && g > -.56f) { bwa(h0 - g, new Vector3(0, g, 0)); return; }      // 의자 위에 올라서 있었음. 땅으로 내려서 앉힘
            // 바로 밑이 비었음. 65센티 안에서 제일 가까운 앉을 데. 앞에 다리 내릴 자리가 있어야 함
            float best = 9, bh = h0; Vector3 bd = default; for (float x = -.65f; x < .66f; x += .05f) for (float y = -.65f; y < .66f; y += .05f) { float m = x * x + y * y; if (m > .4225f || m >= best) continue; float h = Dul(v, x, y, .10f, out ok); if (!ok || h < .20f || h > .52f) continue; var p = new Vector2(x + ap.x * .34f, y + ap.z * .34f); if (p.magnitude < Pok - .08f && Dul(v, p.x, p.y, .06f, out ok) > h - .10f && ok) continue; best = m; bh = h; bd = new Vector3(x, 0, y); }
            bwa(bh, bd);
        });
    }

    // (x, y) 둘레 r 안의 높이. 책상처럼 .6보다 높은 것이 덮은 데는 빼고 봄
    static float Dul(float[] v, float x0, float y0, float r, out bool ok)
    {
        l.Clear(); int all = 0; float s = 2 * Pok / N; int R = Mathf.CeilToInt(r / s), cx = Mathf.FloorToInt((x0 + Pok) / s), cy = Mathf.FloorToInt((y0 + Pok) / s); for (int y = cy - R; y <= cy + R; y++) for (int x = cx - R; x <= cx + R; x++) { if (x < 0 || y < 0 || x >= N || y >= N) continue; float u = (x + .5f) * s - Pok - x0, w = (y + .5f) * s - Pok - y0; if (u * u + w * w > r * r) continue; all++; float h = v[y * N + x]; if (h < .60f) l.Add(h); }
        ok = l.Count >= all * .45f && all > 0; if (!ok) return -9; l.Sort(); return l[(int)(l.Count * .30f)];
    }
    static readonly System.Collections.Generic.List<float> l = new System.Collections.Generic.List<float>();
}
