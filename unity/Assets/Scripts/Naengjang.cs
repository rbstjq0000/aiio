using System.Collections.Generic;
using UnityEngine;
using System.Collections;

// 주스 다 먹고 씻어서 보리차 담아 두는 1.5리터 유리병. 그때 병 사진에서 잰 비율: 넓적한 네모꼴, 지붕처럼 비스듬한 어깨, 짧고 굵은 목, 낮은 양철 뚜껑
// 원점은 바닥 가운데, 넓은 앞면이 z, 손가락 홈은 +x 쪽. 폭 11.8 두께 8.1 키 25.6cm. 옆모습(At)을 고치면 Yuribyeong.shader의 Pok도 같이 고칠 것
public class Boribyeong : MonoBehaviour
{
    public const float A = .059f, B = .0405f, Ip = .244f, Tt = .2435f; public float cham = .90f; public Transform ttuk; Material m; static Mesh byeong, cap; static readonly int My = Shader.PropertyToID("_Myeon");
    static (float a, float b, float n) At(float y)
    {
        float u = Mathf.Clamp01(y / .013f), k = Mathf.Lerp(.955f, 1, y / .15f); u = u * u * (3 - 2 * u) * .4f + (1 - (1 - u) * (1 - u)) * .6f; float a = Mathf.Lerp(.0500f, A, u) * k, b = Mathf.Lerp(.0330f, B, u) * k, n = Mathf.Lerp(3.6f, 4.4f, u);
        float t = Mathf.Clamp01((y - .156f) / .066f), f = t < .34f ? t * t / .4794f : t < .75f ? (t - .17f) / .705f : 1 - (1 - t) * (1 - t) / .3525f; return (Mathf.Lerp(a, .0245f, f), Mathf.Lerp(b, .0245f, f), Mathf.Lerp(n, 2, f));       // 어깨: 모서리만 둥글고 비스듬히 곧게 올라가다 목에서 다시 휨
    }
    static float S(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
    // 모서리 둥근 통. 반찬통, 칸막이도 이걸로 만듦
    public static Mesh Tong(IList<(float y, float a, float b, float n)> r, int seg, System.Func<Vector3, Vector3> tw = null, System.Func<Vector3, Vector2> uv = null)
    {
        int h = r.Count; var ww = new float[seg + 1]; { float na = 0, a0 = 0, b0 = 0; foreach (var q in r) if (q.a > a0) { a0 = q.a; b0 = q.b; na = q.n; } const int D = 1440; var len = new float[D + 1]; Vector2 P(int i) { float w = i * Mathf.PI * 2 / D, c = Mathf.Cos(w), s = Mathf.Sin(w), e = 2 / na; return new Vector2(a0 * Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), e), b0 * Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), e)); } for (int i = 1; i <= D; i++) len[i] = len[i - 1] + (P(i) - P(i - 1)).magnitude; for (int i = 0, k = 0; i <= seg; i++) { float g = len[D] * i / seg; while (k < D - 1 && len[k + 1] < g) k++; ww[i] = (k + Mathf.InverseLerp(len[k], len[k + 1], g)) * Mathf.PI * 2 / D; } }
        var v = new Vector3[(seg + 1) * h + 2]; var u2 = new Vector2[v.Length]; var t = new List<int>(); for (int j = 0; j < h; j++) for (int i = 0; i <= seg; i++) { float w = ww[i % seg], c = Mathf.Cos(w), s = Mathf.Sin(w), e = 2 / r[j].n; var p = new Vector3(r[j].a * Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), e), r[j].y, r[j].b * Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), e)); int k = j * (seg + 1) + i; v[k] = tw == null ? p : tw(p); u2[k] = uv == null ? Vector2.zero : uv(p); }
        int c0 = v.Length - 2, c1 = c0 + 1; v[c0] = Vector3.up * r[0].y; v[c1] = Vector3.up * r[h - 1].y; for (int j = 0; j + 1 < h; j++) for (int i = 0; i < seg; i++) { int a = j * (seg + 1) + i, b = a + seg + 1; t.AddRange(new[] { a, b, b + 1, a, b + 1, a + 1 }); } for (int i = 0; i < seg; i++) { int b = (h - 1) * (seg + 1) + i; t.AddRange(new[] { c0, i, i + 1, c1, b + 1, b }); }
        var m = new Mesh { vertices = v, uv = u2, triangles = t.ToArray() }; m.RecalculateNormals(); var n = m.normals; for (int j = 0; j < h; j++) { int a = j * (seg + 1), b = a + seg; n[a] = n[b] = (n[a] + n[b]).normalized; } m.normals = n; m.RecalculateBounds(); return m;
    }
    static void Mandeulgi()
    {
        var r = new List<(float, float, float, float)>(); void Add(float y, float da = 0) { var q = At(y); r.Add((y, q.a + da, q.b + da, q.n)); } for (int i = 0; i < 12; i++) Add(.013f * Mathf.Pow(i / 12f, 1.7f)); for (float y = .013f; y < .146f; y += .00135f) Add(y); for (float y = .146f; y < .222f; y += .0020f) Add(y);
        // 목에 두른 테, 주둥이, 속으로 말려 들어간 벽
        Add(.2235f); Add(.2250f, .0012f); Add(.2262f, .0022f); Add(.2285f, .0022f); Add(.2297f, .0012f); Add(.2310f); Add(.2415f); Add(.2432f, -.0004f); r.Add((Ip, .0232f, .0232f, 2)); r.Add((.2436f, .0218f, .0218f, 2)); r.Add((.2410f, .0212f, .0212f, 2)); r.Add((.2300f, .0212f, .0212f, 2));
        // 홈: 앞뒤 넓은 면의 오른쪽 절반에 네모 판이 파이고, 그 바깥 모서리에 손가락 걸리는 턱 넷
        float Pan(Vector3 p) => S(.0055f, .0085f, p.x) * S(.0475f, .0430f, p.x) * S(.0400f, .0435f, p.y) * S(.1290f, .1255f, p.y);
        float Teok(Vector3 p) { float u = (p.y - .0415f) / .0212f; if (u < 0 || u > 4) return 0; u -= Mathf.Floor(u); return S(.0400f, .0470f, p.x) * S(0, .30f, u) * S(1, .80f, u); }
        byeong = Tong(r, 240, p => { if (p.y > .145f || p.x < 0) return p; float k = Pan(p), q = Teok(p); if (Mathf.Abs(p.z) > .012f) p.z -= Mathf.Sign(p.z) * (k * .0068f + q * .0030f * S(.012f, .03f, Mathf.Abs(p.z))); p.x -= q * .0034f * S(.012f, .026f, Mathf.Abs(p.z)); return p; },
            p => new Vector2(Mathf.Abs(p.z) / B > Mathf.Abs(p.x) / A * .96f ? 1 : 0, (1 - Mathf.Clamp01(Pan(p) * 1.5f)) * (1 - .8f * Mathf.Clamp01(Teok(p))) * S(.012f, .022f, p.y) * S(.172f, .156f, p.y) * (.35f + .65f * Mathf.Max(S(.055f, .035f, p.y), S(.128f, .150f, p.y)))));
        // 낮고 매끈한 양철 뚜껑. 아래는 안으로 말리고 위는 테만 살짝 솟음
        cap = Tong(new[] { (.0006f, .0262f, .0262f, 2f), (0f, .0272f, .0272f, 2f), (.0005f, .0281f, .0281f, 2f), (.0014f, .0284f, .0284f, 2f), (.0023f, .0281f, .0281f, 2f), (.0028f, .0276f, .0276f, 2f), (.0100f, .0276f, .0276f, 2f), (.0114f, .0272f, .0272f, 2f), (.0122f, .0262f, .0262f, 2f), (.0123f, .0250f, .0250f, 2f), (.0117f, .0240f, .0240f, 2f), (.0115f, .0120f, .0120f, 2f), (.0115f, .0010f, .0010f, 2f) }, 96, null, null); { var v = cap.vertices; var u = new Vector2[v.Length]; for (int i = 0; i < v.Length; i++) { int row = i / 97, col = i % 97; bool side = row < 9 && i < 97 * 13; u[i] = side ? new Vector2(col / 96f * 2, Mathf.Lerp(.02f, .48f, v[i].y / .0122f)) : new Vector2(.5f + v[i].x / .0276f * .24f, .75f + v[i].z / .0276f * .24f); } cap.uv = u; cap.RecalculateTangents(); }
    }
    public static GameObject Mo(string n, Mesh m, Material a, Transform up, Vector3 at, Quaternion? r = null) { var g = new GameObject(n); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = a; g.transform.SetParent(up, false); g.transform.localPosition = at; g.transform.localRotation = r ?? Quaternion.identity; return g; }
    static Material yang; static Material Yangcheol() { if (yang) return yang; yang = new Material(Stuff.One.Plain(new Color32(255, 255, 255, 255), .62f)); var t = Resources.Load<Texture2D>("Baeu/양철뚜껑"); if (t) yang.SetTexture("_BaseMap", t); else yang.SetColor("_BaseColor", new Color(.92f, .90f, .84f)); return yang; }
    public static Boribyeong Make(Transform up, bool full = true)
    {
        if (!byeong) Mandeulgi(); var sh = Shader.Find("Makcha/Yuribyeong"); if (!sh) sh = Resources.Load<Shader>("Baeu/Yuribyeong"); var m = sh ? new Material(sh) : new Material(Stuff.One.Plain(new Color32(120, 62, 22, 255), .9f)); var g = Mo("보리차 유리병", byeong, m, up, Vector3.zero); var b = g.AddComponent<Boribyeong>(); b.m = m; if (!full) b.cham = .55f; b.ttuk = Mo("양철 뚜껑", cap, Yangcheol(), g.transform, new Vector3(0, Tt - .0105f, 0)).transform; b.LateUpdate(); return b;
    }
    // 물은 늘 반듯함. 기울인 병에서 제일 낮은 데랑 높은 데 사이를 든 만큼 채움
    void LateUpdate()
    {
        if (!m) return; float lo = 1e9f, hi = -1e9f; var T = transform; for (int i = 0; i < 8; i++) { float y = T.TransformPoint((i & 1) == 0 ? -A * .92f : A * .92f, (i & 4) == 0 ? .004f : .176f, (i & 2) == 0 ? -B * .9f : B * .9f).y; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); } m.SetVector(My, new Vector4(0, 1, 0, Mathf.LerpUnclamped(lo, hi, cham)));
    }
    // 앞면 왼쪽에 붙은 길쭉한 종이
    public void Ttakji(Material a) { if (transform.Find("딱지")) return; const float w = .036f, h = .086f; var g = new Mesh { vertices = new[] { new Vector3(-w / 2, 0, 0), new Vector3(w / 2, 0, 0), new Vector3(w / 2, h, 0), new Vector3(-w / 2, h, 0) }, uv = new[] { new Vector2(1, 0), new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; g.RecalculateNormals(); g.RecalculateTangents(); Mo("딱지", g, a, transform, new Vector3(-.0290f, .036f, B + .0004f)); }
    void OnDestroy() { if (m) Destroy(m); }
}

// 우리 집 냉장고 아래 칸. 통째로 구운 부엌에서 문짝만 떼어 내 진짜로 열리게 하고, 속을 채워 넣음
public class Naengjang : MonoBehaviour
{
    public static Naengjang one; public Transform mun; public Boribyeong byeong; Light bul; float gak; const float FX = 1.56f, Lo = .045f, Hi = 1.155f, ZL = -3.09f, ZR = -3.75f, In = .045f;
    public Vector3 Sonjabi => mun.TransformPoint(handle); Vector3 handle; public Vector3 Kan => mun.TransformPoint(kan); public Quaternion KanQ => mun.rotation * Quaternion.Euler(0, -90, 0); Vector3 kan;
    public static Naengjang Get()
    {
        if (one) return one; var old = GameObject.Find("jipC"); var f = old ? old.GetComponentInChildren<MeshFilter>() : null; if (!f) return null;
        // 앞판이랑 모서리, 손잡이, 급식표, 자석
        var o = Stuff.Carve(f, c => c.x < FX + .0262f && c.x > FX - .07f && c.z < ZL + .001f && c.z > ZR - .001f && c.y > Lo - .006f && c.y < Hi + .006f); if (o == null) return null; Debug.Log("[냉장고] 문짝 세모 " + o[0].GetComponent<MeshFilter>().sharedMesh.triangles.Length / 3);
        var g = new GameObject("냉장고 속"); one = g.AddComponent<Naengjang>(); one.Jjagi(o[0]); return one;
    }
    static Material Pl(byte r, byte g, byte b, float s = .4f) => Stuff.One.Plain(new Color32(r, g, b, 255), s);
    static Mesh Nemo(float w, float h, float d, float r = .006f) { float n = 2 + .9f * Mathf.Min(w, d) / Mathf.Max(r, .002f) * .5f; n = Mathf.Clamp(n, 4, 22); return Boribyeong.Tong(new[] { (0f, w / 2 - r, d / 2 - r, n), (r * .3f, w / 2 - r * .3f, d / 2 - r * .3f, n), (r, w / 2, d / 2, n), (h - r, w / 2, d / 2, n), (h - r * .3f, w / 2 - r * .3f, d / 2 - r * .3f, n), (h, w / 2 - r, d / 2 - r, n) }, 64); }
    static Mesh An(Vector3 a, Vector3 b)      // 안쪽만 보이는 상자. 앞(-x)은 뚫림
    {
        var v = new List<Vector3>(); var t = new List<int>(); void Q(Vector3 p, Vector3 q, Vector3 r, Vector3 s) { int k = v.Count; v.Add(p); v.Add(q); v.Add(r); v.Add(s); var n = Vector3.Cross(q - p, r - p); bool ok = Vector3.Dot(n, (a + b) / 2 - p) > 0; t.AddRange(ok ? new[] { k, k + 1, k + 2, k, k + 2, k + 3 } : new[] { k, k + 2, k + 1, k, k + 3, k + 2 }); }
        Vector3 P(int x, int y, int z) => new Vector3(x == 0 ? a.x : b.x, y == 0 ? a.y : b.y, z == 0 ? a.z : b.z); Q(P(1, 0, 0), P(1, 1, 0), P(1, 1, 1), P(1, 0, 1)); Q(P(0, 0, 0), P(1, 0, 0), P(1, 0, 1), P(0, 0, 1)); Q(P(0, 1, 0), P(1, 1, 0), P(1, 1, 1), P(0, 1, 1)); Q(P(0, 0, 0), P(1, 0, 0), P(1, 1, 0), P(0, 1, 0)); Q(P(0, 0, 1), P(1, 0, 1), P(1, 1, 1), P(0, 1, 1)); var m = new Mesh { vertices = v.ToArray(), triangles = t.ToArray() }; m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }
    void Jjagi(Transform pan)
    {
        var T = transform; var wh = Pl(238, 238, 230, .45f); float x0 = FX + In, x1 = FX + .565f, zl = ZL - .035f, zr = ZR + .035f, y0 = Lo + .06f, y1 = Hi - .035f, zc = (ZL + ZR) / 2; Boribyeong.Mo("속", An(new Vector3(x0, y0, zr), new Vector3(x1, y1, zl)), wh, T, Vector3.zero);
        // 테두리: 겉이랑 속 사이
        void Te(float za, float zb, float ya, float yb) { Boribyeong.Mo("테", Nemo(.03f, yb - ya, zb - za, .003f), Pl(206, 208, 200, .3f), T, new Vector3(x0 + .012f, ya, (za + zb) / 2)); } Te(zl, ZL - .004f, Lo, Hi); Te(ZR + .004f, zr, Lo, Hi); Te(ZR + .004f, ZL - .004f, Lo, y0); Te(ZR + .004f, ZL - .004f, y1, Hi);
        // 선반 둘이랑 채소 칸
        float sd = x1 - x0 - .135f, sx = x1 - sd / 2 - .004f; foreach (var y in new[] { .375f, .66f, .915f }) { var s = Boribyeong.Mo("선반", Nemo(sd, .010f, zl - zr - .006f, .003f), Pl(196, 212, 212, .85f), T, new Vector3(sx, y, zc)); Boribyeong.Mo("선반 앞", Nemo(.012f, .022f, zl - zr - .006f, .004f), wh, T, new Vector3(sx - sd / 2, y - .006f, zc)); } Boribyeong.Mo("채소 칸", Nemo(sd - .02f, .205f, zl - zr - .03f, .012f), Pl(176, 204, 190, .75f), T, new Vector3(sx, y0 + .01f, zc)); Boribyeong.Mo("채소 칸 손잡이", Nemo(.016f, .020f, .20f, .005f), wh, T, new Vector3(sx - sd / 2 + .004f, y0 + .15f, zc));
        void Ban(float x, float y, float z, float w, float h, float d, Material m, Material lid) { Boribyeong.Mo("반찬통", Nemo(d, h, w, .012f), m, T, new Vector3(x, y, z)); Boribyeong.Mo("뚜껑", Nemo(d + .010f, .016f, w + .010f, .006f), lid, T, new Vector3(x, y + h - .002f, z)); }
        // 김치통, 반찬통, 냄비째 넣은 국, 두부
        Ban(sx + .02f, .385f, zc + .13f, .24f, .17f, .27f, Pl(222, 120, 92, .5f), Pl(206, 44, 38, .5f)); Ban(sx + .02f, .385f, zc - .16f, .20f, .11f, .24f, Pl(226, 224, 210, .5f), Pl(64, 120, 176, .5f)); Ban(sx + .03f, .511f, zc - .16f, .17f, .07f, .20f, Pl(214, 226, 214, .5f), Pl(238, 178, 60, .5f));
        var po = Boribyeong.Tong(new[] { (0f, .088f, .088f, 2f), (.008f, .096f, .096f, 2f), (.085f, .098f, .098f, 2f), (.090f, .102f, .102f, 2f), (.094f, .098f, .098f, 2f), (.110f, .070f, .070f, 2f), (.116f, .014f, .014f, 2f), (.128f, .016f, .016f, 2f), (.136f, .013f, .013f, 2f) }, 48); Boribyeong.Mo("국 냄비", po, Pl(216, 180, 88, .75f), T, new Vector3(sx + .02f, .670f, zc + .15f)); Ban(sx + .02f, .670f, zc - .06f, .13f, .06f, .18f, Pl(232, 230, 220, .5f), Pl(92, 160, 96, .5f)); Ban(sx + .02f, .744f, zc - .06f, .12f, .05f, .17f, Pl(232, 230, 220, .5f), Pl(224, 90, 110, .5f));
        // 요구르트 다섯 개들이
        var yo = Boribyeong.Tong(new[] { (0f, .015f, .015f, 2f), (.002f, .0175f, .0175f, 2f), (.028f, .0175f, .0175f, 2f), (.036f, .0150f, .0150f, 2f), (.044f, .0172f, .0172f, 2f), (.066f, .0165f, .0165f, 2f), (.070f, .0150f, .0150f, 2f), (.0705f, .0140f, .0140f, 2f) }, 28); for (int i = 0; i < 5; i++) { var q = new Vector3(sx - .06f, .670f, zc - .165f - i * .0355f); Boribyeong.Mo("요구르트", yo, Pl(238, 206, 164, .55f), T, q); Boribyeong.Mo("은박", Boribyeong.Tong(new[] { (0f, .0158f, .0158f, 2f), (.0012f, .0158f, .0158f, 2f) }, 24), i % 2 == 0 ? Pl(210, 60, 48, .8f) : Pl(214, 62, 50, .8f), T, q + Vector3.up * .0702f); }
        Ban(sx + .02f, .925f, zc + .12f, .22f, .08f, .22f, Pl(226, 224, 210, .5f), Pl(206, 44, 38, .5f)); Ban(sx + .02f, .925f, zc - .15f, .18f, .06f, .20f, Pl(214, 226, 214, .5f), Pl(64, 120, 176, .5f));
        // ── 문짝 ── 경첩은 왼쪽(집 안에서 볼 때)
        mun = new GameObject("냉장고 문").transform; mun.SetParent(T, false); mun.position = new Vector3(FX + .022f, 0, ZL - .006f); pan.SetParent(mun, true); float dx = -.022f; Vector3 L(float x, float y, float z) => new Vector3(FX + x, y, z) - mun.position;
        var iw = Pl(240, 240, 233, .42f); float wz = ZL - ZR; Boribyeong.Mo("문 두께", Nemo(.030f, Hi - Lo - .012f, wz - .012f, .006f), Pl(216, 219, 212, .35f), mun, L(.026f, Lo + .006f, zc)); Boribyeong.Mo("고무 패킹", Nemo(.008f, Hi - Lo - .05f, wz - .05f, .003f), Pl(150, 152, 148, .2f), mun, L(.043f, Lo + .025f, zc)); Boribyeong.Mo("문 속", Nemo(.020f, Hi - Lo - .10f, wz - .10f, .006f), iw, mun, L(.050f, Lo + .05f, zc)); dx = .060f;
        void Seon(float y, float h, float d) { float w = wz - .11f; Boribyeong.Mo("칸 바닥", Nemo(d, .010f, w, .003f), iw, mun, L(dx + d / 2, y - .010f, zc)); Boribyeong.Mo("칸 앞", Nemo(.008f, h, w, .003f), Pl(222, 230, 226, .7f), mun, L(dx + d, y - .008f, zc)); foreach (var s in new[] { -1, 1 }) Boribyeong.Mo("칸 옆", Nemo(d, h, .008f, .003f), iw, mun, L(dx + d / 2, y - .008f, zc + s * (w / 2 - .004f))); }
        Seon(.16f, .10f, .105f); Seon(.55f, .075f, .100f); Seon(.955f, .05f, .075f); handle = L(-.028f, .96f, zc - .24f); kan = L(dx + .050f, .5505f, zc - .06f);
        // 달걀 칸, 아래 칸에 간장이랑 케첩, 병 하나 더
        var al = Boribyeong.Tong(new[] { (0f, .004f, .004f, 2f), (.003f, .012f, .012f, 2f), (.012f, .0200f, .0200f, 2f), (.022f, .0222f, .0222f, 2f), (.034f, .0195f, .0195f, 2f), (.046f, .0120f, .0120f, 2f), (.0515f, .0045f, .0045f, 2f), (.053f, .0010f, .0010f, 2f) }, 26); for (int i = 0; i < 8; i++) if (i != 3 && i != 6) Boribyeong.Mo("달걀", al, i % 3 == 0 ? Pl(222, 172, 132, .3f) : Pl(228, 182, 142, .3f), mun, L(dx + .038f, .957f, zc + .22f - i * .058f));
        var kj = Boribyeong.Tong(new[] { (0f, .030f, .030f, 2f), (.004f, .033f, .033f, 2f), (.13f, .033f, .033f, 2f), (.17f, .016f, .016f, 2f), (.20f, .014f, .014f, 2f), (.201f, .017f, .017f, 2f), (.222f, .017f, .017f, 2f), (.223f, .015f, .015f, 2f) }, 32); Boribyeong.Mo("간장", kj, Pl(44, 24, 18, .85f), mun, L(dx + .050f, .161f, zc + .16f)); Boribyeong.Mo("케첩", kj, Pl(196, 34, 28, .6f), mun, L(dx + .050f, .161f, zc + .07f)); Boribyeong.Mo("식초", kj, Pl(226, 214, 150, .8f), mun, L(dx + .050f, .161f, zc - .02f));
        var b2 = Boribyeong.Make(mun, false); b2.transform.localPosition = L(dx + .050f, .5505f, zc + .13f); b2.transform.localRotation = Quaternion.Euler(0, -90, 0); byeong = Boribyeong.Make(mun); Doro();
        bul = new GameObject("냉장고 불").AddComponent<Light>(); bul.transform.SetParent(T, false); bul.transform.position = new Vector3(x0 + .10f, y1 - .05f, zc); bul.type = LightType.Point; bul.range = 1.15f; bul.intensity = 0; bul.color = new Color(1, .93f, .76f); bul.shadows = LightShadows.None; bul.enabled = false; Yeol(0);
    }
    public void Doro() { byeong.transform.SetParent(mun, false); byeong.transform.localPosition = kan; byeong.transform.localRotation = Quaternion.Euler(0, -90, 0); byeong.ttuk.SetParent(byeong.transform, false); byeong.ttuk.localPosition = new Vector3(0, Boribyeong.Tt - .0105f, 0); byeong.ttuk.localRotation = Quaternion.identity; }
    public float Gak => gak; public void Yeol(float deg) { gak = deg; mun.localRotation = Quaternion.Euler(0, deg, 0); float k = Mathf.Clamp01(deg / 12); bul.enabled = k > 0; bul.intensity = .50f * k; }
    void OnDestroy() { if (one == this) one = null; }
}

public partial class Jit
{
    void Start() { if (kind == "fridge") Naengjang.Get(); }
    static readonly Vector3 NaA = new Vector3(1.10f, 0, -3.50f), NaB = new Vector3(.80f, 0, -3.54f), NaC = new Vector3(1.05f, 0, -3.50f);
    // 몇 걸음만 옮김. 발은 떼고, 몸은 보던 데를 보거나 yaw로 돎
    IEnumerator Omgim(Vector3 to, float s, float yaw1, System.Action<float> each = null) { var T = t.transform; var a = T.position; var q = T.rotation; var r = Quaternion.Euler(0, yaw1, 0); to.y = a.y; float v = (to - a).magnitude / s; yield return Over(s, u => { float e = Ease(u); T.SetPositionAndRotation(Vector3.Lerp(a, to, e), Quaternion.Slerp(q, r, e)); t.body.speed = v > .05f ? v * 1.4f * Mathf.Sin(u * Mathf.PI) : 0; each?.Invoke(u); }); t.body.speed = 0; }

    // ── 냉장고 ── 문 열고, 문짝 칸에서 유리병 꺼내, 뚜껑 돌려 따고 병째 마심. 누르고 있으면 기울임
    IEnumerator Boricha()
    {
        var na = Naengjang.Get(); if (!na) { yield return Hand(transform.position); yield return Drop(); yield break; } var T = t.transform; t.cam.near = 1; t.cam.shot = new Pose(new Vector3(-.10f, 1.22f, -3.93f), Quaternion.LookRotation(new Vector3(1.12f, .74f, -3.40f) - new Vector3(-.10f, 1.22f, -3.93f))); t.cam.shotFov = 44; t.cam.shooting = true;
        yield return Bikyeo();
        yield return Omgim(NaA, .3f, 90); t.Look(na.Sonjabi); var a = me.Palm; yield return Over(.26f, u => { me.reach = Vector3.Lerp(a, na.Sonjabi, Ease(u)); me.reachW = Ease(u); }); Snd("pusi", .45f, .7f);
        yield return Omgim(NaB, .55f, 82, u => { na.Yeol(48 * Ease(u)); me.reach = na.Sonjabi; }); t.Look(na.Kan); StartCoroutine(Over(.34f, u => na.Yeol(48 + 42 * Mathf.Sin(u * Mathf.PI / 2)))); yield return Drop(.18f);
        // 두 손으로 옆을 잡음. g는 병에서 잡은 높이, w0 w1은 오른손 왼손
        var by = na.byeong; Vector3 bp = na.Kan; var bq = na.KanQ; float w0 = 0, w1 = 0, g = .100f; bool deun = false; Vector3 cp = Vector3.zero; bool capSon = false; var ca = by.ttuk; Vector3 capAt = Vector3.zero;
        var dwi = JipSon.Dwi(() => { if (!by) return; if (deun) by.transform.SetPositionAndRotation(bp, bq); var bt = by.transform; Vector3 si = bt.right, fw = bt.forward; if (Vector3.Dot(si, T.right) < 0) { si = -si; } if (Vector3.Dot(fw, T.forward) < 0) fw = -fw; Vector3 At(float s, float y) => bt.position + si * s * Boribyeong.A + bt.up * y; JipSon.Daegi(me, 0, At(1, g), fw * .92f + bt.up * .30f - si * .25f, -si, .002f, w0, T.right * .9f - Vector3.up); if (!capSon) JipSon.Daegi(me, 1, At(-1, g - .025f), fw * .92f + bt.up * .30f + si * .25f, si, .002f, w1, -T.right * .9f - Vector3.up); else { JipSon.Daegi(me, 1, cp, T.forward * .55f + T.right * .75f - Vector3.up * .15f, -Vector3.up + T.right * .2f, .014f, w1, -T.right - Vector3.up * .3f); if (capAt == Vector3.one) ca.SetPositionAndRotation(JipSon.Jung(me, 1, .006f) - Vector3.up * .006f, Quaternion.identity); } });
        yield return Omgim(NaC, .42f, 12, u => { me.reach = Vector3.Lerp(T.TransformPoint(.14f, .56f, .12f), na.Kan + new Vector3(.05f, .10f, -.02f), Ease(u)); me.reach2 = Vector3.Lerp(T.TransformPoint(-.14f, .56f, .12f), na.Kan + new Vector3(-.05f, .10f, -.02f), Ease(u)); me.reachW = me.reachW2 = Ease(u); });
        yield return Over(.14f, u => w0 = w1 = Ease(u)); Snd("glass", .28f, .8f); by.transform.SetParent(null, true); bp = by.transform.position; bq = by.transform.rotation; if (Vector3.Dot(bq * Vector3.forward, T.forward) < 0) bq *= Quaternion.Euler(0, 180, 0); deun = true; void Son() { me.reach = bp + bq * new Vector3(.05f, g, -.03f); me.reach2 = bp + bq * new Vector3(-.05f, g, -.03f); me.reachW = me.reachW2 = 1; }
        // 들어 올려 가슴 앞으로, 돌아섬
        Vector3 Pum() => T.TransformPoint(0, .535f, .215f); var b0 = bp; var q0 = bq; yield return Over(.22f, u => { bp = b0 + Vector3.up * .11f * Ease(u); Son(); }); b0 = bp; var lp = T.InverseTransformPoint(bp); var lq = Quaternion.Inverse(T.rotation) * bq; yield return Omgim(new Vector3(.98f, 0, -3.50f), .55f, 236, u => { bp = Vector3.Lerp(T.TransformPoint(lp), Pum(), Ease(u)); bq = T.rotation * Quaternion.Slerp(lq, Quaternion.identity, Ease(u)); g = Mathf.Lerp(.100f, .130f, u); Son(); });
        // 왼손으로 뚜껑 돌려 따서 싱크대에 둠
        t.Look(bp + Vector3.up * .24f); Vector3 Cap() => bp + bq * new Vector3(0, .243f, 0); var l0 = JipSon.Ppyeo(me, "HandR").position; capSon = true; w1 = 1; cp = l0; yield return Over(.24f, u => { cp = Vector3.Lerp(l0, Cap(), Ease(u)); me.reach2 = cp; bp = Pum(); }); Snd("scrape", .22f, 1.7f); for (int i = 0; i < 2; i++) { yield return Over(.17f, u => { ca.localRotation = Quaternion.Euler(0, -110 * (i + u), 0); cp = Cap() + T.right * (.012f - .024f * u); }); if (i == 0) yield return Over(.08f, u => cp = Cap() + T.right * (-.012f + .024f * u) + Vector3.up * .008f); } Snd("tin", .22f, 1.6f);
        ca.SetParent(null, true); capAt = Vector3.one; var dn = new Vector3(1.10f, .8385f, -3.885f); var c0 = cp; yield return Over(.34f, u => { cp = Vector3.Lerp(c0, dn + Vector3.up * .03f, Ease(u)) + Vector3.up * .05f * Mathf.Sin(u * Mathf.PI); me.reach2 = cp; }); capAt = Vector3.zero; ca.SetPositionAndRotation(dn, Quaternion.Euler(180, 30, 0)); ca.position += Vector3.up * .0132f; Snd("tok", .3f, 1.6f); c0 = cp; w1 = 0; capSon = false; yield return Over(.26f, u => { w1 = Ease(u); me.reach2 = bp + bq * new Vector3(-.05f, g, -.03f); });
        // 누르고 있는 동안 기울어지고, 물이 주둥이까지 오면 넘어감
        float tip = 0, kk = 0, all = 0, s = 0, up = 0; t.talk.Hint("왼쪽 단추", "마시기", "E", "그만"); t.Look(T.position + T.forward * 2 + Vector3.up * 1.0f);
        while (true)
        {
            yield return null; s += dt; bool on = Pad.Ms != null && Pad.Ms.leftButton.isPressed || Meok.robot && s < 3.2f; tip = Mathf.MoveTowards(tip, on ? 1 : 0, dt * (on ? 2.0f : 2.8f)); up = Ease(tip); float deg = Mathf.Lerp(0, 66 + 42 * (1 - by.cham), up); bq = T.rotation * Quaternion.Euler(-deg, 0, 0); g = Mathf.Lerp(.130f, .160f, up); var ip = t.body.Mouth + T.rotation * new Vector3(0, -.006f, .012f); bp = Vector3.Lerp(Pum(), ip - bq * Vector3.up * Boribyeong.Ip, up); Son();
            if (tip > .97f && by.cham > .06f) { kk -= dt; by.cham -= dt * .055f; if (kk < 0) { kk = .34f; all += kk; Snd("dip", .42f, Random.Range(1.42f, 1.6f)); me.Kick(3, -40); } } else kk = .05f;
            if (tip < .02f && (Pad.Use || Pad.Back || Meok.robot && s > 3.4f) || Meok.robot && s > 6) break;
        }
        t.talk.Hint(); if (all > .3f) { Snd("hwik", .12f, .7f); t.MeHan(by.cham < .12f ? "다 마셨다. 누나 거 하나도 안 남았는데." : "엄마가 컵에 따라 마시랬는데."); yield return W(.7f); }
        // 뚜껑 닫고 도로 넣음
        capSon = true; c0 = JipSon.Ppyeo(me, "HandR").position; w1 = 1; yield return Over(.30f, u => { cp = Vector3.Lerp(c0, dn + Vector3.up * .03f, Ease(u)); me.reach2 = cp; }); capAt = Vector3.one; c0 = cp; yield return Over(.32f, u => { cp = Vector3.Lerp(c0, Cap(), Ease(u)) + Vector3.up * .05f * Mathf.Sin(u * Mathf.PI); me.reach2 = cp; }); capAt = Vector3.zero; ca.SetParent(by.transform, false); ca.localPosition = new Vector3(0, Boribyeong.Tt - .0105f, 0); yield return Over(.20f, u => { ca.localRotation = Quaternion.Euler(0, 120 * u, 0); cp = Cap() + T.right * (.024f * u - .012f); }); Snd("scrape", .20f, 1.9f); capSon = false; w1 = 0;
        t.Look(na.Kan); lp = new Vector3(0, .535f, .215f); yield return Omgim(NaC, .5f, 12, u => { w1 = Ease(Mathf.Min(1, u * 3)); g = Mathf.Lerp(.130f, .100f, u); bp = Vector3.Lerp(Pum(), na.Kan + Vector3.up * .11f, Ease(u)); bq = Quaternion.Slerp(T.rotation, na.KanQ * Quaternion.Euler(0, 180, 0), Ease(u)); Son(); }); b0 = bp; yield return Over(.2f, u => { bp = Vector3.Lerp(b0, na.Kan, Ease(u)); Son(); }); deun = false; na.Doro(); Snd("glass", .3f, .75f); if (by.cham < .12f) by.cham = .86f; yield return Over(.2f, u => { w0 = w1 = 1 - Ease(u); me.reachW = me.reachW2 = 1 - Ease(u); }); Destroy(dwi.gameObject);
        // 문은 손으로 밀어 닫음
        yield return Omgim(new Vector3(.86f, 0, -3.62f), .34f, 45); t.Look(na.Sonjabi); Vector3 Mil() => na.mun.TransformPoint(new Vector3(-.03f, .80f, -.52f)); a = me.Palm; yield return Over(.18f, u => { me.reach = Vector3.Lerp(a, Mil(), Ease(u)); me.reachW = Ease(u); }); yield return Omgim(new Vector3(1.02f, 0, -3.56f), .42f, 86, u => { na.Yeol(90 * (1 - u * u)); me.reach = Mil(); me.reachW = u < .7f ? 1 : 1 - (u - .7f) / .3f; }); na.Yeol(0); Snd("teok", .55f, .7f); me.Kick(3, 30); me.reachW = 0; yield return W(.25f);
    }

    // 냉장고 앞에서 설거지하던 어른은 문 여는 동안 한 걸음 비켜 섰다가, 내가 자리를 뜨면 도로 와서 하던 걸 함
    IEnumerator Bikyeo()
    {
        float gida = 0; int n = 0; foreach (var b in FindObjectsByType<Baeu>(FindObjectsSortMode.None))
        {
            var p = b.transform.position; if (b.mine || b.Flat || p.x < .30f || p.x > 1.55f || p.z > -2.70f) continue; b.StartCoroutine(Dora(b, p, b.transform.eulerAngles.y, b.body)); b.Body(""); b.Go(new Vector3(.02f - .45f * n++, p.y, -2.98f), 100); gida = 1.6f;
        }
        for (float s = 0; s < gida; s += dt) { bool ga = false; foreach (var b in FindObjectsByType<Baeu>(FindObjectsSortMode.None)) if (!b.mine && b.Going && b.transform.position.x > .30f) ga = true; if (s > .2f && !ga) break; yield return null; }
    }
    IEnumerator Dora(Baeu b, Vector3 p, float yaw, string body) { int beon = turn; float Meolli() { var d = t.transform.position - p; d.y = 0; return d.magnitude; } while (t && (turn == beon || Meolli() < .85f)) yield return null; yield return W(.3f); if (!b || b.Going || b.body != "") yield break; b.Go(p, yaw); for (float s = 0; s < 6 && b && b.Going; s += dt) yield return null; if (b && b.body == "") b.Body(body); }
}
