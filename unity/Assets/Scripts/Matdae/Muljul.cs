#if EOL
using System.Collections.Generic;
using UnityEngine;

// 물총에서 나가는 물. 방울마다 날아가는 것을 셈해서 이어진 데까지는 굵은 줄로, 흩어진 다음은 튀는 방울로 그림
// 쏘는 사람 화면이든 친구 화면이든 총구랑 바람만 같으면 똑같이 나옴. 누가 맞았나는 쏘는 쪽에서만 보고(saram) 알림
public class Muljul : MonoBehaviour
{
    struct N { public Vector3 p, v; public float t; public bool ieo, bu; }      // ieo 앞 방울이랑 이어짐, bu 벌써 흩어짐
    public ChongMo ch; public bool on; public System.Func<Vector3, Vector3, Vector3, bool> saram;      // 방울이 지나간 데(앞, 뒤)랑 빠르기. 몸에 맞았으면 참
    readonly List<N> l = new List<N>(160); readonly LineRenderer[] jul = new LineRenderer[3]; AudioSource so; float acc, kkeun, sw; Vector3 was; bool wasOn; int tik; static Material mt; static readonly Color Bang = new Color(.84f, .93f, 1, .82f);
    public static float Ppareugi(float jug) => 3 + 11 * Mathf.Sqrt(Mathf.Clamp01(jug));

    void Awake()
    {
        if (!mt) { mt = new Material(Resources.Load<Shader>("Baeu/Muljulgi")); mt.SetColor("_Mul", new Color(1.12f, 1.24f, 1.36f)); } for (int i = 0; i < jul.Length; i++) { var r = jul[i] = new GameObject("물줄기").AddComponent<LineRenderer>(); r.transform.SetParent(transform, false); r.sharedMaterial = mt; r.useWorldSpace = true; r.textureMode = LineTextureMode.Tile; r.numCornerVertices = 2; r.numCapVertices = 2; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.widthCurve = new AnimationCurve(new Keyframe(0, .013f), new Keyframe(.2f, .030f), new Keyframe(1, .085f)); var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, .6f), new GradientAlphaKey(.35f, 1) }); r.colorGradient = g; r.positionCount = 0; }
        so = gameObject.AddComponent<AudioSource>(); so.loop = true; so.playOnAwake = false; so.spatialBlend = .8f; so.minDistance = 1.5f; so.maxDistance = 22; so.volume = 0; so.clip = Sfx.Jin("muljul");
    }
    void OnDisable() { l.Clear(); foreach (var r in jul) if (r) r.positionCount = 0; if (so) so.Stop(); wasOn = false; }
    static readonly Vector3[] pt = new Vector3[130];

    // 총이 다 제자리에 온 다음에 부름
    public void T(float dt)
    {
        if (!ch || dt <= 0) return; var m = ch.Chonggu; bool go = on && ch.jug > .012f; if (!wasOn) was = m; float sp = Ppareugi(ch.jug); sw = Mathf.MoveTowards(sw, go ? 1 : 0, dt * (go ? 14 : 9)); if (so.clip) { if (go && !so.isPlaying) { so.time = Random.Range(0, so.clip.length * .8f); so.Play(); } so.volume = sw * (.10f + .24f * ch.jug) * Seoljeong_; so.pitch = .86f + .26f * ch.jug; if (sw <= 0 && so.isPlaying) so.Stop(); }
        if (go && !wasOn) Sfx.Play(so, "mulppu", .30f, .95f + .2f * ch.jug);
        for (int i = l.Count - 1; i >= 0; i--) { var n = l[i]; if (!Nala(ref n, dt)) { if (i + 1 < l.Count) { var q = l[i + 1]; q.ieo = false; l[i + 1] = q; } l.RemoveAt(i); } else l[i] = n; }
        if (go)
        {
            var mv = Vector3.ClampMagnitude((m - was) / dt, 6) * .5f; acc += dt * 60; int k = Mathf.Min(6, (int)acc); acc -= (int)acc; for (int i = 0; i < k; i++) { float u = (i + 1f) / k; var f = transform.forward; float w = (Time.time + u * dt) * 4; f = Quaternion.AngleAxis(Mathf.PerlinNoise(w, 3) * 2.2f - 1.1f + Random.Range(-.10f, .10f), transform.up) * Quaternion.AngleAxis(Mathf.PerlinNoise(7, w) * 2.0f - 1.0f, transform.right) * f; var n = new N { v = f * sp * Random.Range(.995f, 1.005f) + mv, ieo = (wasOn || i > 0) && l.Count > 0 }; float back = (1 - u) * dt; n.p = Vector3.Lerp(was, m, u); if (Nala(ref n, back)) l.Add(n); }
        }
        wasOn = go; was = m; Geurigi(m, go);
    }
    static float Seoljeong_ => 1;
    bool Nala(ref N n, float dt)
    {
        if (dt <= 0) return true; n.t += dt; if (n.t > 2.2f) return false; var a = n.p; n.v.y -= 9.8f * dt; n.v *= 1 - .30f * dt; n.p += n.v * dt; tik++; if (saram != null && saram(a, n.p, n.v)) { Twida(Vector3.Lerp(a, n.p, .5f), -n.v.normalized, n.v, 2); return false; }
        var d = n.p - a; float far = d.magnitude; if (far > 1e-4f && Physics.Raycast(a, d / far, out var h, far, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>()) { Twida(h.point, h.normal, n.v, tik % 2 == 0 ? 2 : 1); if (tik % 2 == 0) Jeojeun.Nota(h.point, h.normal, Random.Range(.10f, .20f)); return false; }
        if (n.p.y < -30) return false; n.bu |= n.t > .34f; if (n.bu && tik % 2 == 0) { var q = n; Bichum.Honja(() => Ch.Spray(q.p, q.v, .5f, 1, .034f, .26f, Bang, true)); } return true;
    }
    static void Twida(Vector3 p, Vector3 nr, Vector3 v, int n) { if (n <= 0) return; var r = Vector3.Reflect(v, nr) * .16f + nr * .7f; Bichum.Honja(() => Ch.Spray(p + nr * .02f, r + Vector3.up * .5f, 1.1f, n, .028f, .38f, Bang, true)); }
    // 이어진 데까지 줄로. 셋까지(끊었다 다시 쏘면 앞 줄기가 아직 날아가는 중)
    void Geurigi(Vector3 m, bool go)
    {
        int j = 0, c = 0; if (go) pt[c++] = m; for (int i = l.Count - 1; i >= 0 && j < jul.Length; i--) { var n = l[i]; bool meon = n.t > .52f; if (!meon && c < pt.Length) pt[c++] = n.p; if (meon || !n.ieo || i == 0) { Juda(j++, c); c = 0; if (meon) break; } } if (c > 0 && j < jul.Length) Juda(j++, c); for (; j < jul.Length; j++) jul[j].positionCount = 0;
    }
    void Juda(int j, int c) { var r = jul[j]; if (c < 2) { r.positionCount = 0; return; } r.positionCount = c; for (int i = 0; i < c; i++) r.SetPosition(i, i == 0 || i == c - 1 ? pt[i] : pt[i] * .5f + (pt[i - 1] + pt[i + 1]) * .25f); }
}

// 물이 튄 자국. 벽이든 땅이든 백육십 군데까지. 스물 몇 초에 마름
public class Jeojeun : MonoBehaviour
{
    const int Maks = 160; const float Gil = 26; struct J { public Vector3 p, n; public float s, t, r; } static Jeojeun one; readonly J[] j = new J[Maks]; int na; Mesh g; readonly Vector3[] v = new Vector3[Maks * 4]; readonly Color[] c = new Color[Maks * 4]; float cha; bool sae; static Material mt;
    public static void Nota(Vector3 p, Vector3 n, float s)
    {
        if (!one) { one = new GameObject("젖은 자국").AddComponent<Jeojeun>(); } var o = one; int k = -1; for (int i = 0; i < Maks; i++) if (o.j[i].s > 0 && (o.j[i].p - p).sqrMagnitude < .0121f && Vector3.Dot(o.j[i].n, n) > .8f) { k = i; break; }
        if (k >= 0) { o.j[k].t = Mathf.Max(0, o.j[k].t - 3); o.j[k].s = Mathf.Min(.42f, o.j[k].s + .012f); } else { k = o.na = (o.na + 1) % Maks; o.j[k] = new J { p = p, n = n, s = s, r = Random.value }; } o.Jari(k); o.sae = true;
    }
    public static void Jiugi() { if (one) Destroy(one.gameObject); one = null; }
    void Awake()
    {
        if (!mt) mt = new Material(Resources.Load<Shader>("Baeu/Jeojeun")); g = new Mesh { name = "젖은 자국" }; g.MarkDynamic(); var uv = new Vector2[Maks * 4]; var t = new int[Maks * 6]; for (int i = 0; i < Maks; i++) { uv[i * 4 + 1].x = uv[i * 4 + 2].x = uv[i * 4 + 2].y = uv[i * 4 + 3].y = 1; int a = i * 4, b = i * 6; t[b] = a; t[b + 1] = a + 1; t[b + 2] = a + 2; t[b + 3] = a; t[b + 4] = a + 2; t[b + 5] = a + 3; }
        g.vertices = v; g.uv = uv; g.colors = c; g.triangles = t; g.bounds = new Bounds(Vector3.zero, Vector3.one * 600); gameObject.AddComponent<MeshFilter>().sharedMesh = g; var r = gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = mt; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
    }
    void OnDestroy() => Destroy(g);
    void Jari(int i) { var q = j[i]; var x = Vector3.Cross(q.n, Mathf.Abs(q.n.y) > .7f ? Vector3.forward : Vector3.up).normalized; var y = Vector3.Cross(q.n, x); x *= q.s; y *= q.s; var p = q.p + q.n * .006f; v[i * 4] = p - x - y; v[i * 4 + 1] = p + x - y; v[i * 4 + 2] = p + x + y; v[i * 4 + 3] = p - x + y; }
    void Update()
    {
        float dt = Time.deltaTime; bool it = false; for (int i = 0; i < Maks; i++) if (j[i].s > 0) { j[i].t += dt; it = true; if (j[i].t > Gil) { j[i].s = 0; sae = true; } } cha -= dt; if (!sae && (!it || cha > 0)) return; cha = .2f; sae = false;
        for (int i = 0; i < Maks; i++) { var k = new Color(j[i].r, 0, 0, j[i].s > 0 ? Mathf.Clamp01(1 - j[i].t / Gil) * Mathf.Clamp01(.5f + j[i].t * 3) : 0); c[i * 4] = c[i * 4 + 1] = c[i * 4 + 2] = c[i * 4 + 3] = k; } g.vertices = v; g.colors = c; g.bounds = new Bounds(Vector3.zero, Vector3.one * 600);
    }
}
#endif
