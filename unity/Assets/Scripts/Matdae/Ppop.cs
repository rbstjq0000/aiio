using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Q = Ttwigi.TamNol;

// 백 원 뽑기. 까치발로 유리통에 얼굴을 붙이고 손잡이를 돌림
// 손짓은 하나. 누르면 손잡이를 쥐고, 마우스로 동그라미를 그린 만큼 그대로 돎. 30도마다 톱니에 걸려 뻑뻑하다가 툭 넘어가고, 그때마다 통이 덜컹하면서 속에 든 알이 뒤섞임. 거꾸로는 톱니에 딱 걸림
// 마지막 톱니에서 구멍에 제일 가까운 알이 떨어짐. 금색 알이 하나 들어 있어서 어디쯤 왔나 유리 너머로 보임. 나온 알도 같은 손짓으로 비틀어 깜
// 몸은 NolMom, 손짓 기준은 docs/손짓.md. 기계 넷 가운데 오른쪽 위 것을 씀(카메라가 오른쪽이라 옆 기계가 애한테 가려짐)
public class Ppop : Jari, ISiheom
{
    // ── 치수 ── 쓰는 통 하나 기준. 앞에 선 사람이 보는 대로 x 오른쪽, y 위, z 가게 쪽
    static readonly Vector3 Jul = new Vector3(.305f, 0, 0), Slot = new Vector3(.095f, 1.030f, -.006f), Hole = new Vector3(.125f, .866f, -.036f), Pivot = new Vector3(0, .985f, -.006f), Chuk = new Vector3(-.115f, 0, .14f);
    const float R = .0275f, X0 = -.088f, X1 = .168f, Z0 = .012f, Z1 = .170f, Y0 = 1.128f, Kan = 30; const int N = 24; static readonly Vector3 Gumeong = new Vector3(.112f, Y0, .052f), Pan = new Vector3(.04f, Y0, .091f);      // 유리통 속, 톱니 사이, 톱니 수, 알이 빠지는 구멍, 바닥에서 도는 판
    static readonly Color32[] Saek = { new Color32(255, 84, 110, 255), new Color32(255, 150, 40, 255), new Color32(60, 160, 240, 255), new Color32(70, 200, 110, 255), new Color32(170, 100, 230, 255), new Color32(255, 214, 40, 255) }; const int Geum = 5;
    public static float keu = 1.30f, sx = -.19f, sz = -.38f, sy = 34, ex = -.010f, ey = 1.135f, ez = -.110f, ehy = 63, up_ = .095f, dz_ = .040f, jwm = .28f, pn_ = .016f;      // 손잡이 크기, 선 자리랑 방향, 입 자리랑 고개, 까치발, 손바닥 자리랑 쥔 정도
    public static float cx = .78f, cy = 1.09f, cz = -.60f, tx = -.075f, ty = 1.140f, tz = -.12f, fv = 35, ox = .80f, oy = 1.08f, oz = -.70f, ux = -.12f, uy = 1.02f, uz = -.38f, fo = 38, gux = -.46f, guz = -.48f, guy = 52, gkx = -.475f, gkz = -.695f, gky = 66;      // 돌릴 때 화면, 깔 때 화면, 구경하는 애
    public static int han, aim = -1; public static FolkAnim gu; public static bool mak; public static string nawa = "";      // 이만큼 뽑으면 저절로 끝(0이면 그만할 때까지). gu는 옆에서 구경하는 애. aim은 시험 때 알에 든 것. mak은 시험 때 막 흔드는 손
    public static bool jeok; static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float Sn(float f, float x) => Mathf.Sin(6.2832f * f * x); static float Rn(System.Random r) => (float)r.NextDouble() * 2 - 1; static float Ex(float k, float x) => Mathf.Exp(-k * x); static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // ── 소리 ──
    static AudioClip Ttak => Sfx.New("뽑기 톱니", .13f, (x, r) => (Sn(1640, x) * .20f + Sn(2710, x) * .11f) * Ex(85, x) + Rn(r) * .5f * Ex(240, x) + Sn(210 - 240 * x, x) * .50f * Ex(40, x));
    static AudioClip Keok => Sfx.New("뽑기 거꾸로", .12f, (x, r) => Sn(148, x) * .55f * Ex(48, x) + Sn(930, x) * .2f * Ex(80, x) + Rn(r) * .3f * Ex(300, x));
    static AudioClip Deolkeok => Sfx.New("뽑기 덜컥", .55f, (x, r) => { float A(float q, float v) => q < 0 ? 0 : v * (Sn(96 - 60 * q, q) * .60f * Ex(15, q) + (Sn(610, q) * .16f + Sn(1190, q) * .12f + Sn(2230, q) * .07f) * Ex(16, q) + Rn(r) * .45f * Ex(95, q)); return .85f * (A(x, 1) + A(x - .085f, .7f)); });
    static AudioClip Dreuk => Sfx.New("뽑기 드르륵", 1, (x, r) => (Rn(r) * .45f + Sn(880, x) * .15f) * Ex(7, Mathf.Repeat(x * 46, 1)) * .7f);
    static AudioClip Jageul() { float a = 0, f = 1, t0 = 0; return Sfx.New("뽑기 자글자글", 2, (x, r) => { if (r.NextDouble() < 55 / 32000.0) { a = .3f + .6f * (float)r.NextDouble(); f = 900 + 1500 * (float)r.NextDouble(); t0 = x; } float q = x - t0; return a * (Sn(f, q) * .55f + Rn(r) * .2f * Ex(500, q)) * Ex(170, q); }); }
    static AudioClip Ttogeul => Sfx.New("뽑기 또르르", .46f, (x, r) => { float s = 0, a = 0, g = .078f; for (int i = 0; i < 11 && a <= x; i++) { float q = x - a; s += Mathf.Pow(.80f, i) * (Sn(1080 + 60 * (i % 3), q) * .42f + Sn(430, q) * .25f) * Ex(130, q); a += g; g *= .84f; } return s; });
    static AudioClip Ppudeuk => Sfx.New("뽑기 뿌득", .15f, (x, r) => { float p = 92 * x + 300 * x * x, q = Mathf.Repeat(p, 1); return (Sn(1850, x) * .34f + Sn(760, x) * .22f + Rn(r) * .18f) * Ex(5, q) * Mathf.Sin(Mathf.Clamp01(x / .15f) * Mathf.PI); });
    static AudioClip Ppok => Sfx.New("뽑기 뽁", .2f, (x, r) => Mathf.Sin(6.2832f * (250 * x + 4300 * x * x)) * .85f * Ex(24, x) * Mathf.Clamp01(x * 500) + Rn(r) * .5f * Ex(280, x) + Rn(r) * .07f * Ex(20, x));
    static AudioClip Tuk => Sfx.New("뽑기 받음", .1f, (x, r) => Sn(740, x) * .42f * Ex(68, x) + Sn(1480, x) * .2f * Ex(90, x) + Rn(r) * .22f * Ex(380, x));
    void Snd(AudioClip c, float v = 1, float p = 1) => Sfx.Play(t.ear, c, v, p); AudioSource gul, dre; AudioSource Dol_(AudioClip c) { var a = gameObject.AddComponent<AudioSource>(); a.clip = c; a.loop = true; a.playOnAwake = false; a.spatialBlend = 0; a.volume = 0; a.Play(); return a; }

    // ── 통 ──
    class Al { public Vector3 p, q, v; public Transform t; public int saek; }
    readonly List<Al> al = new List<Al>(); Transform tong, knob, pan; Vector3 mok; float panA, panTo; Chul rx, rz; float tagak, sodong; Vector3 G(float x, float y, float z) => W(Jul + V(x, y, z));

    void Awake() { knob = Part("knob"); knob.name += " 손금";      // 손금이 붙은 이름은 Sonmat이 안 건드림. 납작한 물건을 쥔 줄 알고 손바닥을 판 쪽으로 돌려서 손이 손잡이에서 떨어졌음
        knob.localPosition = Jul + V(0, .985f, -.030f); Knob(0); }
    void Knob(float d) => knob.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.back) * Quaternion.Euler(0, d, 0);
    protected override Vector3 Feet => new Vector3(.02f, 0, -.42f); public override Vector3 Mark => W(.15f, 1.62f, -.05f);
    static GameObject Jogak(Vector3 p, Vector3 s, float a, Mesh g, Material q, Transform up) { var o = new GameObject("조각"); o.transform.SetParent(up, false); o.transform.localPosition = p; o.transform.localRotation = Quaternion.Euler(0, a, 0); o.transform.localScale = s; o.AddComponent<MeshFilter>().sharedMesh = g; o.AddComponent<MeshRenderer>().sharedMaterial = q; return o; }
    static Mesh nemo; static Mesh Nemo { get { if (!nemo) { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); nemo = o.GetComponent<MeshFilter>().sharedMesh; Destroy(o); } return nemo; } }

    // 구워 둔 덩어리(mun_out)에서 기계만 떼어 덜컹거리게 하고, 붙박이 알이랑 손잡이는 뺌. 못 읽게 구운 메시라 화면 카드에서 도로 읽음
    void Chaeugi()
    {
        if (tong) { while (al.Count < 24) Neo(V(Random.Range(X0 + R, X1 - R), 1.39f, Random.Range(Z0 + R, Z1 - R)), al.Exists(a => a.saek == Geum) ? Random.Range(0, 5) : Geum); for (int i = 0; i < 120; i++) Al_(1 / 90f); return; }
        tong = new GameObject("통").transform; tong.SetParent(transform, false); tong.localPosition = Jul; bool ok; try { ok = Tteda("mun_out"); } catch (System.Exception e) { Debug.LogWarning("통 못 뗌 " + e.Message); ok = false; }
        knob.SetParent(tong, false); knob.localPosition = ok ? Pivot : V(0, .985f, -.030f); if (ok) knob.localScale = Vector3.one * keu; mok = knob.localPosition;
        pan = new GameObject("도는 판").transform; pan.SetParent(tong, false); pan.localPosition = Pan; var m = Stuff.One.Plain(new Color32(236, 232, 220, 255), .5f); Jogak(V(0, .002f, 0), V(.156f, .002f, .156f), 0, Stuff.One.Rod, m, pan); for (int i = 0; i < 3; i++) Jogak(Quaternion.Euler(0, i * 120, 0) * V(0, .012f, .039f), V(.007f, .022f, .078f), i * 120, Nemo, m, pan);
        var re = Stuff.One.Plain(new Color32(206, 44, 36, 255), .55f); Jogak(V(Hole.x, .826f, -.030f), V(.094f, .006f, .054f), 0, Nemo, re, tong); Jogak(V(Hole.x, .836f, -.056f), V(.094f, .022f, .005f), 0, Nemo, re, tong); foreach (int s in new[] { -1, 1 }) Jogak(V(Hole.x + s * .046f, .836f, -.030f), V(.005f, .022f, .054f), 0, Nemo, re, tong);      // 알 받는 턱
        var r = new System.Random(5); for (int i = 0; i < 24; i++) Neo(V(Mathf.Lerp(X0 + R, X1 - R, (float)r.NextDouble()), Y0 + R + (i / 9) * .056f + .01f * (float)r.NextDouble(), Mathf.Lerp(Z0 + R, Z1 - R, (float)r.NextDouble())), i == 21 ? Geum : i % 5); for (int i = 0; i < 240; i++) Al_(1 / 90f);
        gul = Dol_(Jageul()); dre = Dol_(Dreuk);
    }
    void Neo(Vector3 p, int saek)
    {
        var k = new GameObject("알").transform; var a = Part("half0", false, k); var b = Part("half1", false, k); b.localRotation = Quaternion.Euler(180, 0, 0); b.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(Saek[saek], saek == Geum ? .95f : .85f); a.GetComponent<Renderer>().sharedMaterial = saek == Geum ? b.GetComponent<Renderer>().sharedMaterial : Stuff.One.Plain(new Color32(232, 238, 244, 255), .78f); k.localScale = Vector3.one * (R / .0238f);
        k.SetParent(tong, false); k.localRotation = Random.rotationUniform; al.Add(new Al { p = p, q = p, saek = saek, t = k });
    }
    bool Tteda(string n)
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return false; bool any = false; foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            if (!r.enabled || !(r.name.StartsWith(n) || r.transform.parent && r.transform.parent.name.StartsWith(n))) continue; var f = r.GetComponent<MeshFilter>(); if (!f || !f.sharedMesh) continue; var src = f.sharedMesh; bool batch = r.isPartOfStaticBatch; int si = batch ? r.subMeshStartIndex : 0; var g = src.isReadable ? Instantiate(src) : Ilgi(src); var M = transform.worldToLocalMatrix * (batch ? Matrix4x4.identity : r.transform.localToWorldMatrix); var l = System.Array.ConvertAll(g.vertices, q => M.MultiplyPoint3x4(q)); int subs = r.sharedMaterials.Length; var keep = new List<int>[subs]; var mine = new List<int>[subs]; int got = 0;
            for (int s = 0; s < subs; s++) { keep[s] = new List<int>(); mine[s] = new List<int>(); var t = g.GetIndices(si + s); for (int i = 0; i < t.Length; i += 3) { var c = (l[t[i]] + l[t[i + 1]] + l[t[i + 2]]) / 3; if (Bae_(c - Jul)) continue; var w = Nae(c) ? mine[s] : keep[s]; if (w == mine[s]) got++; w.Add(t[i]); w.Add(t[i + 1]); w.Add(t[i + 2]); } }
            if (got == 0) { Destroy(g); continue; } var bit = new GameObject("빛 재는 데").transform; bit.SetParent(transform, true); bit.position = r.bounds.center;
            void Mk(List<int>[] w, Transform up, string name) { var h = Instantiate(g); h.name = name; h.subMeshCount = subs; for (int s = 0; s < subs; s++) h.SetIndices(w[s], MeshTopology.Triangles, s); h.RecalculateBounds(); var o = new GameObject(name); if (!batch) { o.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation); o.transform.localScale = r.transform.lossyScale; } o.transform.SetParent(up, true); o.layer = r.gameObject.layer; o.AddComponent<MeshFilter>().sharedMesh = h; var q = o.AddComponent<MeshRenderer>(); q.sharedMaterials = r.sharedMaterials; q.shadowCastingMode = r.shadowCastingMode; q.lightProbeUsage = r.lightProbeUsage; q.reflectionProbeUsage = r.reflectionProbeUsage; q.probeAnchor = r.probeAnchor ? r.probeAnchor : bit; q.lightmapIndex = r.lightmapIndex; q.lightmapScaleOffset = r.lightmapScaleOffset; }
            Mk(keep, null, r.name + " 나머지"); Mk(mine, tong, "뽑기 통"); r.enabled = false; Destroy(g); any = true;
        }
        return any;
    }
    static bool Bae_(Vector3 c) => c.x > -.092f && c.x < .172f && c.y > 1.1282f && c.y < 1.42f && c.z > .006f && c.z < .176f || c.z < -.0068f && c.z > -.05f && new Vector2(c.x, c.y - .985f).magnitude < .058f;      // 유리통 속에 박힌 알, 박힌 손잡이
    static bool Nae(Vector3 c) => c.x > -.17f && c.x < .54f && c.y > -.02f && c.y < 1.52f && c.z > -.07f && c.z < .40f;
    static Mesh Ilgi(Mesh m)
    {
        const MeshUpdateFlags F = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices; var o = new Mesh { name = m.name, indexFormat = m.indexFormat }; o.SetVertexBufferParams(m.vertexCount, m.GetVertexAttributes()); for (int s = 0; s < m.vertexBufferCount; s++) { using var b = m.GetVertexBuffer(s); var d = new byte[b.count * b.stride]; b.GetData(d); o.SetVertexBufferData(d, 0, 0, d.Length, s, F); }
        using var ib = m.GetIndexBuffer(); var e = new byte[ib.count * ib.stride]; ib.GetData(e); o.SetIndexBufferParams(ib.count, m.indexFormat); o.SetIndexBufferData(e, 0, 0, e.Length, F); o.subMeshCount = m.subMeshCount; for (int i = 0; i < m.subMeshCount; i++) o.SetSubMesh(i, m.GetSubMesh(i), F); return o;
    }

    // 알 구르기. 서로 밀어내기만 하는 공. 바닥 판이 도는 만큼 끌려다님
    void Al_(float dt)
    {
        if (dt <= 0) return; int n = Mathf.Clamp(Mathf.CeilToInt(dt / .0056f), 1, 8); float h = Mathf.Min(dt, .045f) / n, loud = 0, sum = 0; for (int s = 0; s < n; s++)
        {
            panA = Mathf.Lerp(panA, panTo, 1 - Mathf.Exp(-h * 24)); foreach (var a in al) { a.v.y -= 9.8f * h; a.q = a.p; a.p += a.v * h; }
            for (int k = 0; k < 4; k++)
            {
                for (int i = 0; i < al.Count; i++) for (int j = i + 1; j < al.Count; j++) { var d = al[j].p - al[i].p; float m = d.sqrMagnitude; if (m > 4 * R * R || m < 1e-9f) continue; m = Mathf.Sqrt(m); d *= (2 * R - m) * .5f / m; al[i].p -= d; al[j].p += d; }
                foreach (var a in al)
                {
                    if (a.p.y < Y0 + .040f) for (int f = 0; f < 3; f++) { var u = Quaternion.Euler(0, panA + f * 120, 0) * Vector3.forward; var c = a.p - Pan; c.y = 0; float x = Mathf.Clamp(Vector3.Dot(c, u), 0, .078f); var o = c - u * x; float m = o.magnitude, w = R * .92f; if (m < w && m > 1e-5f) a.p += o * ((w - m) / m); }
                    a.p = V(Mathf.Clamp(a.p.x, X0 + R, X1 - R), Mathf.Max(a.p.y, Y0 + R), Mathf.Clamp(a.p.z, Z0 + R, Z1 - R));
                }
            }
            foreach (var a in al) { var v = Vector3.ClampMagnitude((a.p - a.q) / h, 1.7f); float hit = (v - a.v).magnitude; if (hit > .20f) loud = Mathf.Max(loud, hit); bool on = a.p.y < Y0 + R + .001f; if (hit > .05f) v *= 1 - Mathf.Min(1, (on ? 7 : 4) * h); if (v.sqrMagnitude < .0004f) v = Vector3.zero; a.v = v; sum += v.magnitude; }
        }
        foreach (var a in al) { a.t.localPosition = a.p; var w = Vector3.Cross(Vector3.up, a.v); if (w.sqrMagnitude > 1e-5f) a.t.localRotation = Quaternion.AngleAxis(w.magnitude * dt / R * Mathf.Rad2Deg * .8f, w) * a.t.localRotation; }
        pan.localRotation = Quaternion.Euler(0, panA, 0); sodong = Mathf.Lerp(sodong, Mathf.InverseLerp(.02f, .55f, sum / n / 24), 1 - Mathf.Exp(-dt * 14)); tagak -= dt; if (loud > .24f && tagak < 0 && t) { tagak = Random.Range(.05f, .10f); Snd("tagak", Mathf.Clamp(loud * .22f, .04f, .26f), Random.Range(1.15f, 1.7f)); }
    }
    Al Gakkaun() { Al b = null; float m = 9; foreach (var a in al) { float d = (a.p - Gumeong - Vector3.up * R).magnitude; if (d < m) { m = d; b = a; } } return b; }

    // ── 손짓 ── 마우스가 간 만큼
    Vector2 gan; bool jwi, jwieot; float danT; string dan_ = ""; public string Dan => step;
    void Sonip()
    {
        if (dan_ != step) { dan_ = step; danT = 0; } danT += Time.deltaTime; if (!Robot || Iyagi.nori == this) { gan = Sonnol.Gan; jwi = Sonnol.Jwi; return; } var mv = Vector2.zero; jwi = false; Siheom(.6f, danT, ref mv, ref jwi); gan = mv / 1080;
    }
    public void Siheom(float skill, float s, ref Vector2 mv, ref bool press)
    {
        float d = Mathf.Max(.001f, Real.Dt); if (step == "돌리기" || step == "까기")
        {
            if (s < .25f) return; press = true; if (mak) { float q = Mathf.Floor(s * 11); mv = new Vector2(Mathf.PerlinNoise(q * 3.7f, .3f) - .5f, Mathf.PerlinNoise(.7f, q * 5.3f) - .5f) * (9000 * d); return; }
            float f = Mathf.Lerp(.75f, 1.5f, skill), a = s * f * 6.2832f, r = 58 + 9 * Mathf.Sin(s * 2.1f); mv = new Vector2(Mathf.Cos(a), -Mathf.Sin(a)) * (r * f * 6.2832f * d);
        }
        else if (step == "뽑았다") press = s > 2.0f && s < 2.1f;
    }

    // ── 돌리기 ── raw 손이 민 각도, geo 거꾸로 민 각도, go 고쳐 잡는 중, ro 손이 돈 각도(-90 손등이 위, 90 손바닥이 위), boi 보이는 각도
    Dolligi dol; float raw, mil, go, goT = .14f, geo, ro = -90, ddak, idle, sen, boi, pan0, jwT, himT, geoT, gimT; int tni, ban; Chul pr; bool geoM; static float Neut(float ph) => .52f * Mathf.Pow(Mathf.Clamp01(ph), 1.25f);      // 톱니에 걸린 동안은 손이 덜 감
    void Don(float a, float d_)
    {
        ddak -= d_; if (go > 0) { mil = Mathf.Min(mil + Mathf.Max(0, a), 45); a = 0; go += d_ / goT; if (go >= 1) { go = 0; ban++; a = mil; mil = 0; } }
        float ph = (raw - tni * Kan) / Kan, u = tni / (float)N; sen = 0; if (a > 0)
        {
            if (geo < 0) { float g = Mathf.Min(a, -geo); geo += g; a -= g; } float hard = Mathf.Lerp(.5f, 1.5f, u) * (tni == N - 1 ? 2.1f : 1), k = 1 / (1 + hard * S((ph - .15f) / .7f)); raw += a * k; sen = 1 - k; geoT = 0;
        }
        else if (a < 0) { float d = Mathf.Min(-a, raw - tni * Kan); raw -= d; a += d; float was = geo; geo = Mathf.Max(-90, geo + a); geoT += d_; if (was > -14 && geo <= -14 && ddak < 0) { ddak = .16f; Snd(Keok, .6f); pr.v += 260; Heun(-.35f); } if (geoT > .7f && !geoM) { geoM = true; if (gu) Mal("반대로 돌려야지."); else t.Me("반대로 돌려야 되나."); } }
        while (raw >= (tni + 1) * Kan && tni < N) { tni++; Ttuk(); if (tni % 6 == 0 && tni < N) { go = .001f; goT = Mathf.Lerp(.17f, .10f, Mathf.Clamp01(Mathf.Abs(dol.ppa) / 800)); mil = Mathf.Min(45, raw - tni * Kan); raw = tni * Kan; break; } }
        if (!jwi) raw = Mathf.MoveTowards(raw, tni * Kan, 160 * d_); ph = Mathf.Clamp01((raw - tni * Kan) / Kan); pr.To(0, 15, .32f, d_); boi = tni * Kan + Kan * Neut(ph) - 7 * (1 - Mathf.Exp(geo / 22)) + pr.x; panTo = (tni + .35f * Neut(ph)) * Kan * .45f + pan0; ro = go > 0 ? Mathf.Lerp(90, -90, S(go)) : -90 + boi - 180 * ban; Knob(boi); if (jeok) Debug.Log($"[돌] {danT:0.000} {a:0.0} {tni} {boi:0.0} {go:0.00} {geo:0.0}");
    }
    // 톱니 하나 넘어감
    void Ttuk()
    {
        float u = tni / (float)N; pr.x -= Kan * (1 - Neut(1)); pr.v = Mathf.Max(pr.v, 0); Snd(Ttak, .42f + .30f * u, .92f + .20f * u + Random.Range(-.03f, .03f)); Heun(.30f + .70f * u * u); mo.v += (tni % 2 == 0 ? 1 : -1) * (1.2f + 2.4f * u); Tteol(.10f + .22f * u, .05f); if (tni == 7 && card) card.Jal(); g5_.v -= 14 + 16 * u;
        foreach (var a in al) a.v += Random.insideUnitSphere * (.07f + .30f * u * u) + Vector3.up * (.04f + .34f * u * u);
    }
    void Heun(float k) { rx.v += 26 * k; rz.v += (Random.value < .5f ? -1 : 1) * 20 * k; shk = Mathf.Max(shk, .0035f * k); }
    IEnumerator Dollim(int n)
    {
        step = "돌리기"; raw = mil = go = geo = geoT = himT = 0; tni = ban = 0; pr.Put(0); ro = -90; idle = 0; dol = new Dolligi(.055f); pan0 = panTo; jwieot = false; hs = 1; gs = 0; float mT = 0; bool said = false, ht = false; while (tni < N)
        {
            float d_ = Time.deltaTime; Sonip(); if (jwi && !jwieot) Snd("tok", .25f, 1.6f); if (!jwi && jwieot) Snd("seuk", .12f, 1.4f); jwieot = jwi; mT = jwi ? 0 : mT + d_; if (ht != (mT > 1.3f && !card)) { ht = !ht; if (ht) t.talk.Hint("왼쪽 단추", "돌리기"); else t.talk.Hint(); } float a = jwi ? -dol.Step(gan, d_) : 0; idle = jwi && gan.sqrMagnitude < 1e-9f ? idle + d_ : 0; if (idle > .9f) a += 130 * d_; Don(a, d_); himT = tni >= N - 5 && jwi ? .3f : sen > .5f ? himT + d_ : Mathf.Max(0, himT - d_ * 2); if (tni >= N - 8) gs = 1; if (!said && gu && danT > .7f) { said = true; if (n % 2 == 0 || Random.value < .5f) Mal(n == 0 ? new[] { "나 저거 나왔었는데.", "나 아까 반지 나왔다." } : new[] { "금색 나와라.", "이번엔 뭐 나와?", "나도 백 원만 있으면." }); }
            if ((gimT -= d_) < 0 && jwi) { gimT = Random.Range(.8f, 1.1f); Ch.Spray(tong.TransformPoint(ex + .055f, ey + .022f, -.003f), Vector3.zero, .010f, 3, .06f, .9f, new Color(1, 1, 1, .40f), false); } Hana(); yield return null;
        }
        Meom(.07f); Tteol(.8f, .18f); Snd(Deolkeok, .95f); Heun(1.8f); foreach (var a in al) a.v += Random.insideUnitSphere * .35f + Vector3.up * Random.Range(.3f, .9f); jwi = false;
    }

    // ── 구경 ── 코를 유리에 박고 들여다봄. 통 안에서 보는 얼굴
    public static float ix = .000f, iy = 1.265f, iz = .165f, jx = .065f, jy = 1.180f, jz = -.06f, fi = 64, nx = -.062f, ny = 1.150f, nz = -.012f, gnx = .188f, gny = 1.158f; float deT; static float Ssok(float u) => u <= 0 ? -.21f : -.21f * Mathf.Exp(-10 * u) * Mathf.Cos(12 * u); public static bool deul = true; readonly List<Al> gamchum = new List<Al>();
    IEnumerator Deuryeo()
    {
        step = "구경"; hs = 0; gs = 0; var c = V(ix, iy, iz); var w = (V(jx, jy, jz) - c).normalized; foreach (var a in al) { var d = a.p - c; if (d.magnitude < .058f || Vector3.Angle(d, w) < 44 && a.p.y > Y0 + R * 1.4f) { a.t.gameObject.SetActive(false); gamchum.Add(a); } } m.Pyo("eo"); m.Eol(3); if (gm) { gm.t.bogi = null; gm.Pyo("eo"); gm.Put(G(gnx + .02f, 0, -.385f), Yaw - 5); gm.Jja((q, d_) => Mom0(q, d_, 1), (q, d_) => Son0(q, d_, 1), .2f); } var yu = new List<Renderer>(); foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.enabled && (r.name.StartsWith("mun_glass") || r.transform.parent && r.transform.parent.name.StartsWith("mun_glass"))) { r.enabled = false; yu.Add(r); } bool a0 = false, a1 = false; for (deT = -.24f; deT < 0; deT += Time.deltaTime) { Al_(Time.deltaTime); yield return null; } Hana(true); t.cam.Cut();
        for (float s = 0; s < 1.15f; s += Time.deltaTime) { deT = s; if (!a0) { a0 = true; Snd("seuk", .3f, 1.5f); } if (!a1 && gm && s > .16f) { a1 = true; Snd("seuk", .3f, 1.2f); } if (s > .34f && (gimT -= Time.deltaTime) < 0) { gimT = .22f; Ch.Spray(tong.TransformPoint(nx + .018f, ny + .018f, .004f), Vector3.zero, .012f, 3, .05f, .8f, new Color(1, 1, 1, .45f), false); if (gm) Ch.Spray(tong.TransformPoint(gnx - .055f, gny + .012f, .004f), Vector3.zero, .012f, 3, .05f, .8f, new Color(1, 1, 1, .45f), false); } if (s > .78f) { m.Pyo(null); m.Eol(2); } Hana(true); yield return null; }
        foreach (var a in gamchum) a.t.gameObject.SetActive(true); gamchum.Clear(); foreach (var r in yu) r.enabled = true; if (gm) { gm.Put(G(gux, 0, guz), Yaw + guy); gm.Jja(Gu_, GuSon, .01f); } m.Pyo(null); m.Eol(0); if (gm) gm.Pyo(null); step = "동전"; hs = 2; ds = 0; Dora(m, p0, V(sx, 0, sz), sy); m.Jja(Mom_, Son_, .22f); Hana(true); t.cam.Cut();
    }
    void Mom0(Q q, float dt, int who = 0)
    {
        float so = Ssok(deT - who * .16f), up = up_ * S(1 + so / .12f), y = q.Sec + who * .37f, w = Mathf.Sin(y * 5.5f); if (who == 0) cUp.Put(up); q.Eong(.010f * w, up * .97f - .012f + so * .95f, .02f + so * .2f); q.Deung(9, 2 * w, 2 * w); q.Gogae(-4, 6 * w, 5 * w); for (int i = 0; i < 2; i++) q.Kkachi(i, .035f, 0, up, 10); q.ip = TW((who == 0 ? nx : gnx) + .008f * w, (who == 0 ? ny : gny) + so, nz + .10f * Mathf.Min(0, so)); q.ipW = 1;
    }
    void Son0(Q q, float dt, int who = 0) { if (who == 0) Bakkum(q); var f = TD(0, 0, 1); for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; var at = TW((who == 0 ? nx : gnx) + .10f * s, 1.080f + .5f * Mathf.Min(0, Ssok(deT - who * .16f)), -.006f); if (who == 0) Dae(q, i, at, f, TD(-.15f * s, 1, 0), 0, q.To(.7f * s, -.75f, 0), dt); else q.Son(i, at, f, TD(-.15f * s, 1, 0), 0, q.To(.7f * s, -.75f, 0)); } }

    // ── 마무리 ── 몸이 다 놓인 다음. 유리에 눌린 코, 아래팔 비틀림 나누기
    class Pal_ { public Transform a, h; public Quaternion r; public Vector3 x; } readonly List<Pal_> pal = new List<Pal_>(); Late late; static readonly Vector4[] eA = new Vector4[14], eB = new Vector4[14];
    void Pal0()
    {
        pal.Clear(); var k = t.body.GetComponentInChildren<SkinnedMeshRenderer>(); var b = k.bones; var p = k.sharedMesh.bindposes; foreach (var c in new[] { "L", "R" }) { int i = System.Array.FindIndex(b, q => q && q.name == "ArmL" + c), j = System.Array.FindIndex(b, q => q && q.name == "Hand" + c); if (i < 0 || j < 0) continue; var w = p[i] * p[j].inverse; pal.Add(new Pal_ { a = b[i], h = b[j], r = w.rotation, x = w.GetPosition().normalized }); }
        if (!late) late = gameObject.AddComponent<Late>(); late.go = () => { Bitl(); Nulli(); };
    }
    // 손목에 몰린 비틀림을 아래팔이 반 나눠 가짐
    void Bitl() { foreach (var p in pal) { var h = p.h.rotation; var q = Quaternion.Inverse(p.a.rotation) * h * Quaternion.Inverse(p.r); float w = 2 * Mathf.Atan2(q.x * p.x.x + q.y * p.x.y + q.z * p.x.z, q.w) * Mathf.Rad2Deg; w = Mathf.DeltaAngle(0, w); p.a.rotation *= Quaternion.AngleAxis(w * .5f, p.x); p.h.rotation = h; } }
    void Nulli()
    {
        int n = 0; void P(NolMom w, float x, float y, float z, float rad) { var c = w.f.HeadBone.position + w.f.HeadTurn * V(x, y, z); float d = tong.InverseTransformPoint(c).z + .001f; if (d <= 0 || d > .06f) return; eA[n] = new Vector4(c.x, c.y, c.z, rad); eB[n++] = -tong.forward * d; } if (m && step != "") P(m, 0, .085f, .150f, .078f); if (gm && step == "구경") P(gm, 0, .085f, .150f, .078f); Shader.SetGlobalVectorArray("_EolAt", eA); Shader.SetGlobalVectorArray("_EolBy", eB); Shader.SetGlobalFloat("_EolN", n);
    }

    // ── 동전 ── 주머니에서 꺼내 구멍에
    Transform dong; float ds; IEnumerator Dongjeon(bool cheot)
    {
        step = "동전"; hs = 2; ds = 0; gs = 0; dong = Part("c100"); dong.localScale = Vector3.one * 1.4f; float T = cheot ? .50f : .66f; for (float s = 0; s < T; s += Time.deltaTime) { ds = s / T; Hana(); yield return null; }
        Destroy(dong.gameObject); dong = null; Purse.Money(-100); Dogam.Norida("뽑기 기계", () => t && t.walk.busy); Snd("coin", .6f, 1.1f); Heun(.25f); hs = 1; for (float s = 0; s < .12f; s += Time.deltaTime) { Hana(); yield return null; } Snd("tagak", .3f, .8f);
    }

    // ── 나옴 ── 통 속에서 쏙 빠져 턱으로 또르르
    Transform na, a_, b_; int saek_; bool jap; IEnumerator Naom()
    {
        step = "나옴"; if (al.Count < 4) Chaeugi(); var k = Gakkaun(); al.Remove(k); saek_ = k.saek; na = k.t; a_ = na.GetChild(0); b_ = na.GetChild(1); var p0 = k.p; m.Pyo("eo", .5f); m.Eol(3); if (gm) gm.Pyo("eo", .8f); gs = 2; Vector3 v = default, p = V(Hole.x + .012f, .880f, .030f); bool out_ = false; float r0 = 0; hs = 1; jap = false;
        for (float s = 0; s < .86f; s += Time.deltaTime)
        {
            float d_ = Time.deltaTime; if (s < .10f) na.localPosition = Vector3.Lerp(p0, Gumeong + Vector3.up * R, s / .10f); else if (s < .20f) na.localPosition = Gumeong + Vector3.up * Mathf.Lerp(R, -.05f, (s - .10f) / .10f);
            else if (s < .74f) { if (!out_) { out_ = true; v = V(-.10f, -.1f, -.62f); Snd(Ttogeul, .75f); } v.y -= 9.8f * d_; p += v * d_; if (p.y < .829f + R) { p.y = .829f + R; if (v.y < -.15f) Heun(.12f); v.y *= -.35f; } if (p.z < -.053f + R) { p.z = -.053f + R; if (v.z < -.08f) Snd(Tuk, .3f, .8f); v.z *= -.4f; } v.x += (Hole.x - p.x) * 90 * d_; v.x *= 1 - 3 * d_; v.z *= 1 - 3 * d_; r0 += v.x * d_ / R * Mathf.Rad2Deg; na.localPosition = p; na.localRotation = Quaternion.Euler(p.z * 900, 20, -r0); }
            else if (!jap) { jap = true; na.SetParent(null, true); Snd("tok", .3f, 1.3f); } if (s > .22f) hs = 3; Hana(); yield return null;
        }
        if (!jap) { jap = true; na.SetParent(null, true); }
    }

    // ── 까기 ── 두 손으로 쥐고 비틂. 꽉 낀 게 조금씩 돌다가 뽁
    float bi, biB, him, bring; int kki; Chul bt; IEnumerator Kkagi()
    {
        step = "까기"; hs = 4; gs = 3; bi = biB = bring = him = 0; kki = 0; bt.Put(0); dol = new Dolligi(.055f); naQ = na.rotation; naP = na.position; m.Pyo(null); m.Eol(0); jwieot = false; float mT = 0; bool ht = false; Dora(m, p0, V(-.15f, 0, -.42f), 97); if (gm) Dora(gm, p1, V(gkx, 0, gkz), gky); m.Jja(Mom2, Son2, .20f); while (bi < .999f)
        {
            float d_ = Time.deltaTime; Sonip(); bring = Mathf.Min(1, bring + d_ / .40f); mT = jwi ? 0 : mT + d_; if (ht != mT > 1.3f) { ht = !ht; if (ht) t.talk.Hint("왼쪽 단추", "비틀기"); else t.talk.Hint(); } if (bring >= 1 && jwi) { float g = Mathf.Abs(dol.Step(gan, d_)) / 360 + Mathf.Abs(gan.x) * .5f; if (gan.sqrMagnitude < 1e-9f) g = .35f * d_; biB += g * 1.15f / (1 + 1.1f * bi); him = Mathf.Lerp(him, g > 0 ? 1 : 0, 1 - Mathf.Exp(-d_ * 9)); } else him = Mathf.Lerp(him, 0, 1 - Mathf.Exp(-d_ * 5));
            if (biB > .2f) { biB = 0; kki++; bi += .2f; bt.v += 300; Snd(Ppudeuk, .8f, .9f + .10f * kki); shk = Mathf.Max(shk, .002f); Tteol(.15f, .05f); if (kki == 2) { m.Pyo("him"); if (gm) gm.Pyo("jip"); } } bt.To(0, 10, .35f, d_); Hana(); yield return null;
        }
        Meom(.05f); Snd(Ppok, .9f); Tteol(.4f, .10f); shk = .006f; yield return null;
    }
    Quaternion naQ; Vector3 naP;

    // ── 뽑았다 ── 속에 든 게 튀어 올랐다 반쪽에 떨어짐
    Transform gift; int mul; bool sae_, nak; Vector3 gp, gv; float gT; IEnumerator Ppopm()
    {
        step = "뽑았다"; hs = 5; nak = false; mul = Gora(); if (Purse.Have(mul) > 0) mul = Gora(); if (saek_ == Geum) { mul = 37; foreach (int q in new[] { 37, 35, 9, 10, 8 }) if (Purse.Have(q) == 0) { mul = q; break; } } if (aim >= 0) mul = aim; sae_ = Purse.Have(mul) == 0; gift = Seonmul(mul);  gift.SetParent(null, true); gp = C_(); gv = Vector3.up * 2.15f; gT = 0; Purse.Give(mul, 1); last = Purse.Names[mul] + " 나옴"; nawa += " " + Purse.Names[mul]; m.Pyo("eo", .7f); m.Eol(3); if (gm) gm.Pyo("eo", .8f); bool said = false; float nT = 0; kop.Put(V(-.055f, .845f, .235f));
        while (nT < 1.25f)
        {
            float d_ = Time.deltaTime; Sonip(); gT += d_; if (!nak) { gv.y -= 9.8f * d_; gp += gv * d_; var to = Keop(); gp.x = Mathf.Lerp(gp.x, to.x, d_ * 5); gp.z = Mathf.Lerp(gp.z, to.z, d_ * 5); if (gv.y < 0 && gp.y < to.y) { nak = true; Snd(Tuk, .55f); kop.v.y = -.9f; } gift.rotation *= Quaternion.Euler(500 * d_, 300 * d_, 0); }
            else
            {
                nT += d_; kop.To(sae_ ? V(-.085f, .985f, .250f) : V(-.045f, .79f, .225f), sae_ ? 2.6f : 1.6f, sae_ ? .5f : .8f, d_); gp = Keop(); gift.rotation = Quaternion.Slerp(gift.rotation, mul == 6 ? Quaternion.LookRotation(Vector3.up, t.cam.shot.position - gp) * Quaternion.Euler(0, 8 + 7 * Mathf.Sin(nT * 7), 0) : mul is 37 or 10 ? Quaternion.LookRotation(Vector3.ProjectOnPlane(gp - t.cam.shot.position, Vector3.up)) * Quaternion.Euler(-24, 38 + 9 * Mathf.Sin(nT * 2.4f), 0) : mul == 35 ? Quaternion.LookRotation(Vector3.up, t.cam.shot.position - gp) * Quaternion.Euler(0, 0, 10 * Mathf.Sin(nT * 5)) : m.t.transform.rotation * Quaternion.Euler(-60, 20 + 40 * nT, 0), d_ * 10);
                if (!said && nT > .12f) { said = true; m.Pyo(sae_ ? null : "ul"); m.Eol(sae_ ? 2 : 4); Snd(sae_ ? "yay" : "aww", .35f); gs = sae_ ? 4 : 5; if (gm) gm.Pyo(sae_ ? "eo" : "heh"); t.Me(sae_ ? mul switch { 8 => "탱탱볼이다!", 9 => "오 반지.", 10 => "개구리다!", 35 => "오 끈끈이다!", 37 => "야, 차 나왔다!", _ => "오 뿡뿡탄!" } : mul switch { 8 => "또 탱탱볼이야.", 9 => "반지 또 나왔네.", 10 => "또 개구리.", 35 => "끈끈이는 집에 많은데.", 37 => "차가 또 나왔네.", _ => "또 뿡뿡탄." }); }
            }
            gift.position = gp; Hana(); yield return null;
        }
    }
    // 알에 든 것. 알 속이 지름 53mm라 그 안에 진짜로 들어가는 것만(2026-12-31 사용자: "요요는 너무 사이즈가안맞잖아"). 요요, 태엽 병아리, 독수리는 안 들어가서 상자로 팖. 차는 뒤로차
    static readonly (int k, float w)[] Dun = { (8, .32f), (10, .24f), (35, .20f), (9, .14f), (37, .10f) }; public static readonly int[] Naol = { 8, 9, 10, 35, 37 }; public const float Alsok = R * 23.15f / 24;
    // 물건을 다 싸는 공의 반지름쯤(가운데서 제일 먼 꼭짓점). 알에 드나 재 볼 때
    public static float Ssaneun(Mesh g) { var v = g.vertices; var c = g.bounds.center; for (int i = 1; i <= 400; i++) { int f = 0; float m = 0; for (int j = 0; j < v.Length; j++) { float d = (v[j] - c).sqrMagnitude; if (d > m) { m = d; f = j; } } c += (v[f] - c) / (i + 1); } float r = 0; foreach (var p in v) r = Mathf.Max(r, (p - c).magnitude); return r; }
    static int Gora() { float z = Random.value; foreach (var (k, w) in Dun) if ((z -= w) < 0) return k; return 8; }
    Transform Seonmul(int k) { var g = new GameObject(Purse.Names[k]); g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = Meok.Look_(k, out var ms); g.AddComponent<MeshRenderer>().sharedMaterials = ms; return g.transform; }
    void Mal(params string[] s) { if (gm) t.talk.Tell(gu.HeadBone, Duel.Fresh(s), false, true); }

    // ── 몸 ──
    NolMom m; int hs, hsW = -1; float Yaw => transform.eulerAngles.y; Chul mo, cUp, cPu, cSw, cIp; Chul3 cFace, kop; readonly Vector3[] hp = new Vector3[2], hn = new Vector3[2], hz = new Vector3[2]; readonly float[] hg = new float[2], hk = { 400, 400 };
    Vector3 TW(float x, float y, float z) => tong.TransformPoint(V(x, y, z)); Vector3 TD(float x, float y, float z) => tong.TransformDirection(V(x, y, z)); Vector3 C_() => m.t.transform.TransformPoint(0, .815f, .215f); Vector3 Keop() => m.t.transform.TransformPoint(kop.x);
    // 폴짝 뛰어 자리랑 방향 바꾸기
    class Pol { public Vector3 a, b; public float ya, yb, t = 1; public float J => t < 1 ? 4 * t * (1 - t) : 0; } readonly Pol p0 = new Pol(), p1 = new Pol(); void Dora(NolMom w, Pol p, Vector3 to, float yaw) { p.a = w.t.transform.position; p.b = G(to.x, 0, to.z); p.b.y = p.a.y; p.ya = w.t.transform.eulerAngles.y; p.yb = Yaw + yaw; p.t = 0; }
    void Pol_(NolMom w, Pol p, float d_) { if (!w || p.t >= 1) return; p.t = Mathf.Min(1, p.t + d_ / .32f); w.t.transform.SetPositionAndRotation(Vector3.Lerp(p.a, p.b, S(p.t)), Quaternion.Euler(0, Mathf.LerpAngle(p.ya, p.yb, S(p.t)), 0)); if (p.t >= 1) Snd("tok", .20f, w == m ? .7f : .6f); }
    void Mom_(Q q, float dt)
    {
        float u = Mathf.Sin(ro * Mathf.Deg2Rad), on = hs == 1 && jwieot ? 1 : 0, pg = tni / (float)N, A = .55f + .75f * pg, up = cUp.To(hs == 3 ? 0 : up_, 3.2f, .7f, dt), sw = cSw.To(u * (.30f + .70f * on) * A, 3.4f, .5f, dt), pu = cPu.To(sen * on, 6, .5f, dt), k = mo.To(0, 6, .25f, dt), w = cIp.To(hs == 3 ? 0 : 1, 2.6f, .9f, dt), dd = himT > .2f ? Mathf.Sin(Time.time * 47) * .5f * on : 0;
        q.Eong(.022f * sw + .002f * k + .035f * (1 - w), up * .97f - .010f - .045f * (1 - w) - .012f * pu + .05f * p0.J, .02f + .03f * (1 - w)); q.Deung(13 + 5 * pu + 7 * (1 - w), -10 * sw, 5 * sw + k * .8f + dd * .4f); q.Gogae(Mathf.Lerp(20, -3, w), ehy - sy - 6 * sw, (6 - 4 * sw - k + dd) * w); for (int i = 0; i < 2; i++) q.Kkachi(i, .035f, i == 0 ? -.03f : .03f, Mathf.Max(0, up + .010f * Mathf.Sin(Time.time * 3 + i * 2) + (i == 0 ? .02f : -.02f) * sw + .05f * p0.J), 10);
        var f = cFace.To(V(ex + .006f * sw, ey, ez), 3, .7f, dt); q.ip = TW(f.x, f.y + .003f * k, f.z); q.ipW = Mathf.Clamp01(w); if (step == "돌리기") m.Pyo(on > 0 ? himT > .22f ? "him" : "jip" : null);
    }
    void Dae(Q q, int i, Vector3 at, Vector3 n, Vector3 z, float g, Vector3 el, float dt) { float s = 1 - Mathf.Exp(-hk[i] * dt); hk[i] = Mathf.Min(400, hk[i] + dt * 420); hp[i] = Vector3.Lerp(hp[i], at, s); hn[i] = Vector3.Slerp(hn[i], n, s); hz[i] = Vector3.Slerp(hz[i], z, s); hg[i] = Mathf.Lerp(hg[i], g, s); q.Son(i, hp[i], hn[i], hz[i], hg[i], el); }
    // 손바닥 한가운데에서 엄지랑 검지가 만나는 데까지(오른손)
    static Vector3 Jip(Vector3 n, Vector3 z) { n = Vector3.ProjectOnPlane(n, z).normalized; return z * .009f + n * .014f + Vector3.Cross(n, z) * .019f; }
    void Bakkum(Q q) { if (hsW == hs) return; if (hsW < 0) for (int i = 0; i < 2; i++) { hp[i] = q.Spot(Jase.Hand + 3 * i, Vector3.zero); hn[i] = Vector3.down; hz[i] = q.To(0, 0, 1); } hsW = hs; hk[0] = hk[1] = 14; }
    void Son_(Q q, float dt)
    {
        Bakkum(q); Vector3 f = TD(0, 0, 1), up = TD(0, 1, 0), rt = TD(1, 0, 0); if (hs == 1)
        {
            // 손잡이. 손이 도는 축이 아래팔이라 손목이 안 꺾임. 손등이 위일 때 팔꿈치를 들고, 손바닥이 위로 가면 팔꿈치가 옆구리로 내려옴
            float on = jwieot ? 1 : 0, li = go > 0 ? Mathf.Sin(go * Mathf.PI) : 0, r = (on > 0 ? ro : -62) * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r), h = (s + 1) / 2; var n = -rt * c + up * s; var ar = (f * .84f - rt * .50f * (1 - h) + up * .55f * h).normalized; var zz = (f * .72f + ar * .28f).normalized; var at = TW(mok.x, mok.y, mok.z - .012f * keu) - f * (dz_ + .035f * li + (1 - on) * .030f) - n * (pn_ + .010f * li); Vector3 S_ = q.Spot(Jase.ArmU, Vector3.zero), wr = at - n * .013f - zz * .046f, el = wr - ar * .15f - S_; if (hk[0] > 80) hk[0] = 400; Dae(q, 0, at, n, zz, Mathf.Lerp(.08f, jwm, on * (1 - li)), el, dt);
        }
        else if (hs == 2) { float u = S(ds / .62f), in_ = S((ds - .62f) / .38f); var c = Vector3.Lerp(q.Me.TransformPoint(.16f, .62f, .08f), TW(Slot.x, Slot.y, Slot.z - .034f), u) + f * (.040f * in_) + up * (.05f * Mathf.Sin(u * Mathf.PI)); var n = (-rt * .9f - up * .3f).normalized; var zz = (f + up * .2f).normalized; var of = Jip(n, zz) + zz * .027f; Dae(q, 0, c - of, n, zz, .34f, q.To(.8f, -.5f, -.3f), dt); if (dong) { dong.position = hp[0] + of; dong.rotation = Quaternion.LookRotation(up, rt); } }
        else { var b = jap || na && na.parent == null ? hp[0] : na ? na.position + (up * .55f - f).normalized * R : TW(Hole.x, Hole.y, -.1f); var n = (f - up * .55f).normalized; Dae(q, 0, b, n, (f * .55f + up).normalized, jap ? .55f : .15f, q.To(.75f, -.6f, -.3f), dt); if (jap && na) na.position = Vector3.Lerp(na.position, hp[0] + hn[0] * R, 1 - Mathf.Exp(-dt * 30)); }
        if (hs == 3) Dae(q, 1, TW(-.092f, .885f, -.004f), f, (up * .85f + rt * .5f).normalized, 0, q.To(-.8f, -.6f, 0), dt); else Dae(q, 1, TW(-.140f, 1.078f, -.006f), f, (up * .97f + rt * .15f).normalized, .05f, q.To(-.65f, -.75f, .05f), dt);
    }
    // 돌아서서 알을 까는 몸
    void Mom2(Q q, float dt)
    {
        float tw = cSw.To(hs == 4 ? him * Mathf.Sin(danT * 7) : 0, 4, .5f, dt), sq = cPu.To(hs == 4 ? .4f + .6f * him : 0, 4, .4f, dt), pop = hs == 5 ? Mathf.Exp(-gT * 5) : 0, joa = hs == 5 && nak && sae_ ? 1 : 0, sil = hs == 5 && nak && !sae_ ? 1 : 0, kk = cUp.To(sil, 2.4f, .6f, dt), h = joa > 0 ? Mathf.Abs(Mathf.Sin(Mathf.Clamp(gT - .55f, 0, .9f) / .9f * 6.2832f)) : 0, dd = him > .5f && bi > .3f ? Mathf.Sin(Time.time * 49) : 0;
        q.nul = .03f * pop; q.Eong(.014f * tw, .06f * p0.J - .035f * sq + .02f * pop + .07f * h - .035f * kk, -.01f); q.Deung(7 + 8 * sq - 12 * pop - 4 * h + 9 * kk, 10 * tw, 5 * tw + dd * .5f); q.Gogae((hs == 4 ? 15 : 2) + 12 * kk - 6 * h, 0, 4 * tw + 5 * h * joa + 7 * kk + dd * .7f); for (int i = 0; i < 2; i++) q.Bal(i, .04f, .06f * p0.J + .07f * h, i == 0 ? .02f : -.02f, 24 * p0.J + 26 * h, 14, .3f); m.t.bogi = hs == 5 && !nak ? gp : null;
    }
    void Son2(Q q, float dt)
    {
        Bakkum(q); var x = q.To(1, 0, 0); float e = S(bring), e1 = S((bring - .4f) / .6f), ph = Mathf.Clamp01(biB / .2f), tw = hs == 4 ? 46 * (ph * 2 - 1) * Mathf.Clamp01(bring * 6 - 5) + bt.x * .1f : 0, op = hs == 5 ? S(gT / .16f) : 0; var c = hs == 4 ? Vector3.Lerp(naP, C_(), e) + q.To(0, .05f * Mathf.Sin(e * Mathf.PI), 0) : C_();
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? 1 : -1, a = (tw * s - 38) * Mathf.Deg2Rad; Vector3 at, n, z; if (hs == 5) { at = i == 0 ? Vector3.Lerp(c + x * R, q.Me.TransformPoint(.19f, nak ? sae_ ? .76f : .66f : .90f, nak && !sae_ ? .10f : .14f), op) : Vector3.Lerp(c - x * R, Keop() - q.To(.02f, .03f, 0), op); n = i == 0 ? -x : Vector3.Slerp(x, Vector3.up, op * .9f); z = i == 0 ? q.To(0, nak ? -.1f : .8f, .7f) : q.To(.5f, 0, .85f); } else { at = c + x * s * R; n = -x * s; z = q.To(0, -Mathf.Sin(a), Mathf.Cos(a)); if (i == 1) at = Vector3.Lerp(q.Me.TransformPoint(-.15f, .80f, .15f), at, e1); }
            Dae(q, i, at, n, z, i == 1 && hs == 5 ? .25f : .34f, q.To(.95f * s, -.35f + .2f * Mathf.Sin(a) * s, -.15f), dt);
        }
        if (!na) return; if (hs == 4) { float gap = (.002f + .004f * bi) / na.localScale.x; na.position = hp[0] + hn[0] * R; na.rotation = Quaternion.Slerp(naQ, q.Me.rotation * Quaternion.Euler(0, 0, -90), e); a_.localPosition = Vector3.up * gap; b_.localPosition = -Vector3.up * gap; a_.localRotation = Quaternion.Euler(0, bi * 260 + ph * 40, 0); }
        else { a_.position = hp[0] + hn[0] * R; a_.rotation = q.Me.rotation * Quaternion.Euler(0, 0, -90 - 20 * op); b_.position = hp[1] + hn[1] * R * .8f; b_.rotation = Quaternion.FromToRotation(Vector3.up, -hn[1]) * q.Me.rotation; }
    }

    // ── 구경하는 애 ── 0 유리 너머 보기, 1 같이 힘주기, 2 턱 내려다보기, 3 까는 것 보기, 4 부러움, 5 킥킥
    NolMom gm; int gs; Chul g0, g1_, g2_, g3_, g4_, g5_; static readonly float[] GSu = { 8, 8, 19, 18, 24, 3 }, GGo = { -6, -4, 6, 0, -6, -6 }, GKk = { .055f, .070f, 0, .03f, .06f, 0 }, GX = { 0, 0, .02f, .02f, .03f, .01f }, GZ = { 0, .015f, .03f, .02f, .04f, -.02f };
    void Gu_(Q q, float dt)
    {
        float su = g0.To(GSu[gs], 2.6f, .6f, dt), go_ = g1_.To(GGo[gs], 2.6f, .6f, dt), kk = Mathf.Max(0, g2_.To(GKk[gs], 2.6f, .7f, dt)), x = g3_.To(GX[gs], 2.2f, .7f, dt), z = g4_.To(GZ[gs], 2.2f, .7f, dt), n_ = g5_.To(0, 5, .3f, dt), w = gs == 1 ? Mathf.Sin(Time.time * 43) : 0, h = gs == 5 ? Mathf.Abs(Mathf.Sin(Time.time * 13)) : 0, y = q.Sec * 1.1f;
        q.Eong(x + .012f * Mathf.Sin(y), kk * .95f - .012f - .018f * h + .05f * p1.J + .006f * n_, z); q.Deung(su + 5 * h, 6 * Mathf.Sin(ro * Mathf.Deg2Rad) * (gs == 1 ? 1 : 0), 3 * Mathf.Sin(y * .7f) + w * .6f); q.Gogae(go_ - 4 * h - 1.6f * n_, 0, 5 * Mathf.Sin(y * .9f) + w); for (int i = 0; i < 2; i++) q.Kkachi(i, .04f, i == 0 ? .03f : -.03f, kk + .05f * p1.J, 12);
        gm.t.bogi = gs is 0 or 1 ? TW(.03f, 1.20f, .06f) : gs == 2 ? TW(Hole.x, .86f, -.03f) : gs == 3 ? na ? na.position : C_() : gs == 4 ? Vector3.Lerp(gp, t.cam.shot.position, .30f) : m.Head;
    }
    void GuSon(Q q, float dt)
    {
        // 웃을 때는 배를 잡고, 턱을 내려다볼 때는 허벅지를 짚고, 나머지는 두 주먹을 가슴에
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? 1 : -1; if (gs == 5) q.Son(i, q.Spot(Jase.Spine, V(.05f * s, i == 0 ? .02f : .05f, .125f)), q.To(-.2f * s, 0, -1), q.To(-s, .1f, -.1f), .1f, q.To(.8f * s, -.4f, .1f));
            else if (gs == 2) q.Son(i, q.To(.12f * s, .52f, .17f) + q.Me.position, q.To(0, -.8f, -.5f), q.To(-.1f * s, -.5f, .8f), .2f, q.To(.9f * s, 0, -.2f)); else q.Son(i, q.Spot(Jase.Chest, V(.075f * s, gs < 2 ? .035f + .012f * g5_.x : .02f, .17f)), q.To(-.8f * s, 0, -.4f), q.To(-.2f * s, .9f, .3f), .8f, q.To(.8f * s, -.6f, 0));
        }
    }

    // ── 한 장 ──
    float meom, shk, tteT; Vector3 kp, kl; float kf; Sibeom card; void Meom(float s) => meom = Mathf.Max(meom, s); void Tteol(float k, float s) { if (Pad.Gm == null) return; Pad.Gm.SetMotorSpeeds(.5f * k, .9f * k); tteT = s; }
    void Hana(bool cut = false)
    {
        float d_ = Time.deltaTime; if (meom > 0) { meom -= Real.Dt; Time.timeScale = meom > 0 ? .02f : 1; } if (tteT > 0 && (tteT -= Real.Dt) <= 0) Pad.Gm?.SetMotorSpeeds(0, 0); Al_(d_); rx.To(0, 8.5f, .14f, d_); rz.To(0, 7.5f, .14f, d_); var q = Quaternion.Euler(Mathf.Clamp(rx.x, -1.3f, 1.3f), 0, Mathf.Clamp(rz.x, -1.1f, 1.1f)); tong.localRotation = q; tong.localPosition = Jul + Chuk - q * Chuk;
        Pol_(m, p0, d_); Pol_(gm, p1, d_);
        if (gul) { gul.volume = Mathf.Lerp(gul.volume, sodong * .42f, 1 - Mathf.Exp(-Real.Dt * 20)); gul.pitch = .9f + .3f * sodong; } if (dre) { float v = step == "돌리기" && jwieot ? Mathf.Clamp01(Mathf.Abs(dol.ppa) / 520) : 0; dre.volume = Mathf.Lerp(dre.volume, .16f * v, 1 - Mathf.Exp(-Real.Dt * 22)); dre.pitch = .75f + .5f * v; } Kamera(Real.Dt, cut);
    }
    void Kamera(float d_, bool cut)
    {
        float pg = step == "돌리기" ? S(tni / (float)N) : 0; Vector3 p, l; float f; if (hs == 0) { p = V(ix, iy, iz); l = V(jx, jy, jz); f = fi; } else if (hs >= 4) { p = V(ox, oy, oz); l = V(ux, uy, uz); f = fo; if (hs == 5) l.y += .025f; } else { p = V(cx, cy, cz); l = V(tx, ty, tz); f = fv - 2.5f * pg; if (step == "나옴") { l.y -= .105f; l.x += .03f; f = fv + 5; } } float k = cut ? 1 : 1 - Mathf.Exp(-5.5f * d_); kp = Vector3.Lerp(kp, p, k); kl = Vector3.Lerp(kl, l, k); kf = Mathf.Lerp(kf, f, k); shk = Mathf.Lerp(shk, 0, 1 - Mathf.Exp(-9 * d_)); var o = Random.insideUnitSphere * shk; var P = G(kp.x + o.x, kp.y + o.y, kp.z + o.z); t.cam.shot = new Pose(P, Quaternion.LookRotation(G(kl.x + o.y * .5f, kl.y + o.z * .5f, kl.z) - P)); t.cam.shotFov = kf; t.cam.shooting = true;
    }
    // 화면을 가리고 선 애는 노는 동안만 안 그림
    readonly List<Renderer> garim = new List<Renderer>(); void Garim() { var c = G(cx, 0, cz); foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) { var d = f.transform.position - c; d.y = 0; if (f == t.body || f == gu || d.magnitude > .62f) continue; foreach (var r in f.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; garim.Add(r); } } }

    public override IEnumerator Use(Toucher t)
    {
        this.t = t; if (t.Holding) { t.Me("손에 든 것부터 먹고."); yield break; } if (Purse.Won < 100) { t.Me("돈이 없네."); yield return new WaitForSeconds(1.2f); yield break; }
        yield return t.Go(deul ? G(nx - .01f, 0, -.385f) : G(sx, 0, sz), deul ? Yaw + 4 : Yaw + sy); Chaeugi(); Garim(); m = NolMom.On(t.body); Pal0(); hs = deul ? 0 : 2; hsW = -1; tni = 0; cUp.Put(0); cIp.Put(1); p0.t = p1.t = 1; geoM = false; cFace.Put(V(ex, ey - .05f, ez - .05f)); if (deul) m.Jja((q, d_) => Mom0(q, d_), (q, d_) => Son0(q, d_), .2f); else m.Jja(Mom_, Son_, .22f); if (gu) { gm = NolMom.On(gu); gm.Put(G(gux, 0, guz), Yaw + guy); gs = 0; gm.Jja(Gu_, GuSon, .2f); } else gm = null; Hud(true); Hana(true); t.cam.Cut(); t.talk.Hint(); int n = 0; if (deul) yield return Deuryeo();
        while (true)
        {
            yield return Dongjeon(n == 0); if (n == 0 && Sibeom.Cheoeum("뽑기")) card = Sibeom.Pyeo(t.talk, "뽑기", "손잡이 잡고", "빙글빙글", u => V(52 * Mathf.Cos(-u * 6.2832f), 52 * Mathf.Sin(-u * 6.2832f), 1), 2.2f, true);
            yield return Dollim(n); yield return Naom(); yield return Kkagi(); yield return Ppopm(); n++; bool more = Purse.Won >= 100 && (han <= 0 || n < han) && !(Robot && Iyagi.nori != this && n >= 3), again = false; if (gu) { if (sae_) Mal("오 나도 한 번 보자.", "나랑 바꿀래?", "좋겠다."); else Mal("한 번만 더 해 봐.", "또 그거네."); } if (more) { if (gu) t.talk.Hint("왼쪽 단추", "한 번 더", "E", "그만"); else t.talk.Hint("왼쪽 단추", "한 번 더", "G", PocketPan.Hal(mul), "E", "그만"); } else if (!gu) { t.talk.Hint("G", PocketPan.Hal(mul), "E", "그만"); if (Purse.Won < 100) t.Me("돈 다 썼다."); }
            bool nu = jwi; for (float s = 0; ; s += Time.deltaTime) { Sonip(); if (!jwi) nu = false; if (more && jwi && !nu && s > .05f) { again = true; break; } if (!gu && s > .2f && Pad.Bag) { Pocket.next = mul; break; } if (Pad.Use || Pad.Back || !more && s > (gu ? 1.1f : 3.5f) || Robot && Iyagi.nori != this && s > 1) break; Hana(); yield return null; } t.talk.Hint();
            if (na) Destroy(na.gameObject); if (gift) Destroy(gift.gameObject); na = gift = null; m.t.bogi = null; m.Pyo(null); m.Eol(0); if (gm) gm.Pyo(null); if (!again) { step = "끝"; m.Seo(.2f); if (gm) gm.Seo(.2f); for (float s = 0; s < .18f; s += Time.deltaTime) { Hana(); yield return null; } break; } hs = 2; cUp.Put(0); Dora(m, p0, V(sx, 0, sz), sy); if (gm) Dora(gm, p1, V(gux, 0, guz), guy); m.Jja(Mom_, Son_, .22f);
        }
        if (card) card.Chiwo(); Time.timeScale = 1; meom = 0; Pad.Gm?.SetMotorSpeeds(0, 0); if (gul) gul.volume = 0; if (dre) dre.volume = 0; if (gm) { gm.t.bogi = null; gm.Off(); gm = null; } m.t.bogi = null; m.Off(); Destroy(late); late = null; Shader.SetGlobalFloat("_EolN", 0); Knob(0); foreach (var r in garim) if (r) r.enabled = true; garim.Clear(); t.cam.shooting = false; t.cam.Cut(); yield return Down();
    }
}
