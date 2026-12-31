using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 낙하산 병정이랑 무지개 용수철. 문방구 앞 상자에서 사서 주머니에서 꺼내 놂. 용수철을 계단에 내려보내는 건 ChDan의 Gyedan
public partial class Meok
{
    // 놀다가 끊겼을 때도 몸이랑 카메라를 돌려놓음
    Sibeom kadeu_; bool nori_; void Uneye() { if (nori_) { nori_ = false; Sibeom.Da(); } if (kadeu_) kadeu_.Chiwo(); kadeu_ = null; if (Jangnan.one && Jangnan.one.t == t) Jangnan.one.Off(); }

    // ── 손짓 장난감 ── 몸이랑 손은 Jangnan이 맡음. 여기서는 주머니에서 꺼내 주고, 다 썼거나 G를 누르면 넣음
    IEnumerator Sonjit_(string n, string a, string c, System.Func<float, Vector3> gil, Jangnan.Nol nol, System.Func<bool> da = null)
    {
        step = n; Sibeom.jigeum = n; nori_ = true; Snd("rustle", .3f, 1.2f); want[0] = want[1] = 0; var j = Jangnan.On(t); j.robot = robot; j.skill = .8f; j.botG = robot; t.cam.near = 1; t.cam.snug = 2.7f; Free(); if (nol is Jangnan.NolKong) { j.sseo = _ => Purse.Kong_(-1); j.ttak = Nollaem; j.gyeot = () => Folks(t.transform.position, 2.8f, false).ConvertAll(x => x.transform); } if (nol is Jangnan.NolBang) { j.sseo = _ => Purse.Soap_(-1); j.mot = () => Purse.soap <= 0; } j.Baekkwo(nol);
        kadeu_ = !robot && Sibeom.Cheoeum(n) ? Sibeom.Pyeo(t.talk, n, a, c, gil, nol is Jangnan.NolBang ? 3.6f : 2) : null; t.talk.Hint("G", "넣기"); float x = 0, naga = 0; while (Jangnan.one == j)
        {
            yield return null; x += dt; b.speed = 0; last = j.last; step = nol.Dan; if (nol.haem && kadeu_) { kadeu_.Jal(); kadeu_ = null; } if (!robot && x > .3f && Pad.Bag) naga = Mathf.Max(naga, .01f); if (naga > 0) { naga += dt; if (nol.Swim || naga > 1.2f) break; } if (robot ? x > 14 && nol.Swim || x > 20 : da != null && da() && nol.Swim) break;
        }
        if (kadeu_) kadeu_.Chiwo(); kadeu_ = null; last = j.last; t.talk.Hint(); j.Off(); Snd("rustle", .3f, 1.3f); step = "넣기"; yield return new WaitForSeconds(.25f);
    }
    // 새 장난감들. 카드 글이랑 노는 법은 Jangnan.Pyo에 다 있음
    IEnumerator Sonjit_(int k) { var p = Jangnan.Pyo(k); return Sonjit_(p.n, p.a, p.b, p.gil, p.go()); }
    IEnumerator Nakha() => Sonjit_("낙하산 병정", "위로 휙", "밑에 가서 받기", Jangnan.GilWi, new Jangnan.NolByeong());
    IEnumerator Yong() => Sonjit_("무지개 용수철", "좌우로 기울이기", "다 넘어가면 뒤집기", Sibeom.Jwau, new Jangnan.NolYong());
}

// 무지개 용수철 모양. 양 끝에 쌓인 고리랑 그 사이 휜 데를 화면마다 새로 그림
public class Yongsu
{
    public const int N = 34; const int Q = 26; readonly float R, Wd, Th; public readonly float H; public readonly GameObject go; readonly Mesh m; readonly Vector3[] v, n; public float tangle; readonly Vector3[] knot = new Vector3[N + 2]; static Material mat; static Mesh still; public static readonly Color32[] Tone = { new Color32(240, 58, 66, 255), new Color32(255, 138, 40, 255), new Color32(255, 222, 58, 255), new Color32(76, 196, 84, 255), new Color32(52, 140, 232, 255), new Color32(142, 74, 200, 255), new Color32(238, 82, 160, 255) };
    // 얇은 고리들이 부딪히는 소리
    public static AudioClip Rat => Sfx.New("용수철 촤르르", .8f, (x, r) => { float q = Mathf.Repeat(x, .0205f), k = Mathf.Floor(x / .0205f), f = 2300 + 700 * Mathf.Sin(k * 2.4f); return (((float)r.NextDouble() * 2 - 1) * .5f + Mathf.Sin(6.2832f * f * q)) * Mathf.Exp(-q * 330) * (.45f + .25f * Mathf.Sin(k * 1.7f)); });
    public static Material Mat { get { if (!mat) { var x = new Texture2D(128, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "무지개" }; for (int i = 0; i < 128; i++) { float u = i / 127f * (Tone.Length - 1); int k = Mathf.Min(Tone.Length - 2, (int)u); x.SetPixel(i, 0, Color.Lerp(Tone[k], Tone[k + 1], Mathf.SmoothStep(0, 1, u - k))); } x.Apply(); mat = new Material(Stuff.One.Plain(new Color32(255, 255, 255, 255), .78f)) { name = "무지개" }; mat.SetTexture("_BaseMap", x); } return mat; } }
    public static Mesh Still { get { if (!still) { var y = new Yongsu(null); y.Pose(Vector3.zero, Vector3.up, N, Vector3.zero, Vector3.up, 0, Vector3.right, 0, false); still = y.m; still.name = "용수철 접힘"; Object.Destroy(y.go); } return still; } }
    // g는 크기, dk는 고리 두께. 멀리서 볼 땐 두껍게 해야 보임
    public Yongsu(Transform up, float g = 1, float dk = 1)
    {
        R = .044f * g; H = .00200f * g; Wd = .0052f * g * Mathf.Sqrt(dk); Th = .00098f * g * dk;
        go = new GameObject("무지개 용수철"); go.transform.SetParent(up, false); m = new Mesh { name = "용수철" }; m.MarkDynamic(); int c = N * Q + 1; v = new Vector3[c * 4]; n = new Vector3[c * 4]; var uv = new Vector2[c * 4]; var tr = new int[(c - 1) * 24]; int k = 0; for (int i = 0; i < c; i++) { for (int j = 0; j < 4; j++) uv[i * 4 + j] = new Vector2(i / (float)(c - 1), .5f); if (i == c - 1) break; for (int j = 0; j < 4; j++) { int a = i * 4 + j, b = i * 4 + (j + 1) % 4, d = a + 4, e = b + 4; tr[k++] = a; tr[k++] = d; tr[k++] = b; tr[k++] = b; tr[k++] = d; tr[k++] = e; } }
        m.vertices = v; m.uv = uv; m.triangles = tr; go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshRenderer>().sharedMaterial = Mat; for (int i = 0; i < knot.Length; i++) knot[i] = Random.insideUnitSphere;
    }
    // a에 na개, e에 ne개 쌓이고 나머지는 사이에 휨. side는 휘는 면에서 옆 방향. back이면 고리 순서를 거꾸로(넘어간 다음에도 색이 안 바뀌게)
    public void Pose(Vector3 a, Vector3 ua, float na, Vector3 e, Vector3 ue, float ne, Vector3 side, float bend, bool back)
    {
        var p0 = a + ua * H * na; var p3 = e + ue * H * ne; var p1 = p0 + ua * bend; var p2 = p3 + ue * bend; float mid = Mathf.Max(.001f, N - na - ne); int c = N * Q + 1; for (int i = 0; i < c; i++)
        {
            float s0 = i / (float)Q, s = back ? N - s0 : s0; Vector3 p, d; if (s <= na) { p = a + ua * H * s; d = ua; } else if (s >= N - ne) { p = e + ue * H * (N - s); d = -ue; } else { float u = (s - na) / mid, w = 1 - u; p = w * w * w * p0 + 3 * w * w * u * p1 + 3 * w * u * u * p2 + u * u * u * p3; d = 3 * w * w * (p1 - p0) + 6 * w * u * (p2 - p1) + 3 * u * u * (p3 - p2); d = d.sqrMagnitude < 1e-9f ? ua : d.normalized; } if (back) d = -d;
            if (tangle > 0) { int q = (int)s0; float w = s0 - q; var kn = Vector3.Lerp(knot[q], knot[q + 1], w) * tangle; d = (d + kn * 1.5f).normalized; p += kn * .020f; }
            var z = side - d * Vector3.Dot(side, d); z.Normalize(); var y = Vector3.Cross(d, z); float an = s0 * 6.2831853f; var r = Mathf.Cos(an) * z + Mathf.Sin(an) * y; int o = i * 4; v[o] = p + r * (R - Wd) - d * Th; v[o + 1] = p + r * R - d * Th; v[o + 2] = p + r * R + d * Th; v[o + 3] = p + r * (R - Wd) + d * Th; n[o] = (-r - d * .30f).normalized; n[o + 1] = (r - d * .30f).normalized; n[o + 2] = (r + d * .30f).normalized; n[o + 3] = (-r + d * .30f).normalized;
        }
        m.vertices = v; m.normals = n; m.RecalculateBounds();
    }
}
