using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 도감에 붙일 물건을 그림 한 장으로 찍음. 장면에 아무것도 안 놓고, 카메라도 안 쓰고, 셰이더 하나로 바로 그림. 그래서 어느 장면에서 열어도 똑같이 나옴
public class DogamMul
{
    class Jo { public Mesh g; public int sub; public MaterialPropertyBlock b; public Matrix4x4 m; }
    readonly List<Jo> jo = new List<Jo>(); Bounds box; bool any; Quaternion gibon = Quaternion.identity; public float yaw0 = 24, pit0 = 14; static Material mat; static readonly Dictionary<string, DogamMul> made = new Dictionary<string, DogamMul>();
    static readonly int Map = Shader.PropertyToID("_BaseMap"), Col = Shader.PropertyToID("_BaseColor"), Sm = Shader.PropertyToID("_Smooth"), Me = Shader.PropertyToID("_Metal"), M_ = Shader.PropertyToID("_DgM"), V_ = Shader.PropertyToID("_DgV"), P_ = Shader.PropertyToID("_DgP");

    public static DogamMul Of(string key) { if (!made.TryGetValue(key, out var d)) made[key] = d = new DogamMul(key); return d; }
    // 물건마다 앞이 보이게 돌려 두는 각도(먼저 세우고), 처음 보여 줄 때 옆이랑 위에서 보는 각도
    static readonly Dictionary<string, (Vector3 r, float z, float y, float p)> Gak = new Dictionary<string, (Vector3, float, float, float)>
    {
        { "개구리", (new Vector3(0, 150, 0), 0, 24, 30) }, { "콩알탄", (new Vector3(-90, 0, 0), 180, 24, 14) },
    };

    DogamMul(string key)
    {
        var s = Stuff.One; var A = DogamArt.One; Color32 C(byte r, byte g, byte b) => new Color32(r, g, b, 255); Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        switch (key)
        {
            case "컵떡볶이": Tong(Jit.Cup(.040f, .029f, .085f), C(238, 232, 220), Vector3.zero, Vector3.one, .3f); Tong(s.Rod, C(196, 44, 16), V(0, .068f, 0), V(.070f, .002f, .070f), .9f); for (int i = 0; i < 8; i++) { float q = i * 1.9f; Tong(s.Rod, C(222, 78, 40), V(Mathf.Cos(q) * .018f, .074f + i * .0022f, Mathf.Sin(q) * .018f), V(.017f, .021f, .017f), .85f, Quaternion.Euler(74 - i * 5, i * 71, 0)); } Tong(s.Rod, C(222, 190, 134), V(.012f, .115f, 0), V(.0026f, .045f, .0026f), .3f, Quaternion.Euler(8, 0, -16)); pit0 = 30; break;
            case "떡꼬치": Tong(s.Rod, C(222, 190, 134), Vector3.zero, V(.005f, .12f, .005f), .3f); for (int i = 0; i < 6; i++) Tong(s.Rod, i % 2 == 0 ? C(196, 44, 16) : C(208, 60, 24), V(0, -.022f + i * .024f, 0), V(.021f, .0115f, .021f), .9f, Quaternion.Euler(0, 0, 90)); gibon = Quaternion.Euler(0, 0, -28); yaw0 = 8; break;
            case "슬러시": Tong(Jit.Cup(.042f, .031f, .10f), C(236, 242, 246), Vector3.zero, Vector3.one, .5f); Tong(s.Ball, C(70, 178, 212), V(0, .098f, 0), V(.080f, .034f, .080f), .7f); for (int i = 0; i < 9; i++) { float q = i * 2.4f, r = .004f + .0032f * i; Tong(s.Ball, i % 2 == 0 ? C(120, 208, 232) : C(58, 164, 204), V(Mathf.Cos(q) * r, .115f - r * r * 9, Mathf.Sin(q) * r), Vector3.one * .012f, .8f); } Tong(s.Rod, C(232, 72, 92), V(.014f, .130f, .004f), V(.006f, .055f, .006f), .6f, Quaternion.Euler(6, 0, -14)); pit0 = 20; break;
            case "솜사탕": Chu("chop", V(0, 0, 0), 1); { var g = s.Chu("som", out var m); Deo(g, 0, m, Matrix4x4.TRS(V(0, .05f, 0), Quaternion.identity, Vector3.one * 1.1f), new Color(1, .70f, .80f)); } gibon = Quaternion.Euler(0, 0, 180); break;
            case "번데기": Chu("kokk", Vector3.zero, 1); Tong(s.Rod, C(96, 58, 30), V(0, .078f, 0), V(.052f, .0012f, .052f), .95f); for (int i = 0; i < 13; i++) { float q = i * 2.4f, r = .003f + .0017f * i; var g = s.Chu("bund", out var m); Deo(g, 0, m, Matrix4x4.TRS(V(Mathf.Cos(q) * r, .087f + .0036f * (i % 4), Mathf.Sin(q) * r), Quaternion.Euler(i * 23 % 60 - 30, i * 67, i * 31 % 50 - 25), Vector3.one * 1.15f)); } pit0 = 32; break;
            case "눈꽃바": case "수박얼음": case "딸기구름": if (A) Deo(A.pop[key == "눈꽃바" ? 0 : key == "수박얼음" ? 1 : 2], 0, A.popMat, Matrix4x4.identity); break;
            case "놀이:Ddak": if (A) Deo(A.ddak, 0, A.ddakMat, Matrix4x4.identity); break;
            case "놀이:Paeng": if (A) foreach (var n in new[] { "bs", "dk", "rg" }) { var p = Paengi.Of(2); string w = n + (n == "bs" ? p.tip : n == "dk" ? p.disk : p.ring); var g = System.Array.Find(A.top, x => x && x.name == w); if (g) Deo(g, 0, A.topMat, Matrix4x4.identity); } pit0 = 38; break;
            default:
                if (int.TryParse(key, out int st)) { Dongeul(st); yaw0 = -14; pit0 = 6; break; }
                int k = key == "변신 로봇" ? 48 : System.Array.IndexOf(Purse.Names, key); if (k < 0) break; var me = Meok.Look_(k, out var ms); for (int i = 0; i < me.subMeshCount && i < ms.Length; i++) Deo(me, i, ms[i], Matrix4x4.identity); break;
        }
        var e = box.size; if (gibon == Quaternion.identity && e.y < e.z * .6f && e.y < e.x * .6f) gibon = Quaternion.Euler(-90, 0, 0);      // 납작하게 누운 것은 세워서 앞을 보게
        if (Gak.TryGetValue(key, out var ga)) { gibon = Quaternion.Euler(0, 0, ga.z) * Quaternion.Euler(ga.r); yaw0 = ga.y; pit0 = ga.p; }
    }
    void Chu(string n, Vector3 at, float k) { var g = Stuff.One.Chu(n, out var m); Deo(g, 0, m, Matrix4x4.TRS(at, Quaternion.identity, Vector3.one * k)); }
    void Tong(Mesh g, Color32 c, Vector3 at, Vector3 size, float sm, Quaternion? r = null) { var b = new MaterialPropertyBlock(); b.SetTexture(Map, Texture2D.whiteTexture); b.SetVector("_BaseMap_ST", new Vector4(1, 1, 0, 0)); b.SetColor(Col, c); b.SetFloat(Sm, sm); b.SetFloat(Me, 0); Neo(g, 0, b, Matrix4x4.TRS(at, r ?? Quaternion.identity, size)); }
    void Deo(Mesh g, int sub, Material m, Matrix4x4 at, Color? c = null)
    {
        if (!g || !m) return; var b = new MaterialPropertyBlock(); var t = m.HasProperty(Map) ? m.GetTexture(Map) : null; b.SetTexture(Map, t ? t : Texture2D.whiteTexture); var o = m.HasProperty(Map) ? m.GetTextureOffset(Map) : Vector2.zero; var q = m.HasProperty(Map) ? m.GetTextureScale(Map) : Vector2.one; b.SetVector("_BaseMap_ST", new Vector4(q.x, q.y, o.x, o.y)); b.SetColor(Col, c ?? (m.HasProperty(Col) ? m.GetColor(Col) : Color.white)); b.SetFloat(Sm, m.HasProperty("_Smoothness") ? Mathf.Min(.8f, m.GetFloat("_Smoothness")) : .4f); b.SetFloat(Me, m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : 0); Neo(g, sub, b, at);
    }
    void Neo(Mesh g, int sub, MaterialPropertyBlock b, Matrix4x4 m)
    {
        jo.Add(new Jo { g = g, sub = sub, b = b, m = m }); var e = g.bounds; for (int i = 0; i < 8; i++) { var p = m.MultiplyPoint3x4(e.center + Vector3.Scale(e.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1))); if (!any) { box = new Bounds(p, Vector3.zero); any = true; } else box.Encapsulate(p); }
    }
    // 과자에서 나온 동그란 스티커. 앞은 그림, 뒤는 누런 종이
    static readonly Mesh[] dong = new Mesh[12];
    void Dongeul(int k)
    {
        if (!dong[k])
        {
            const int N = 60; var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var a = new List<int>(); var b = new List<int>(); var c = new Vector2((1024 + k % 4 * 256 + 128) / 2048f, 1 - (k / 4 * 256 + 128) / 2048f);
            for (int s = 0; s < 2; s++) { float z = s == 0 ? -.012f : .012f; int o = v.Count; var w = new Vector3(0, 0, s == 0 ? -1 : 1); v.Add(new Vector3(0, 0, z)); n.Add(w); uv.Add(c); for (int i = 0; i <= N; i++) { float q = i * Mathf.PI * 2 / N; v.Add(new Vector3(Mathf.Cos(q), Mathf.Sin(q), z)); n.Add(w); uv.Add(c + new Vector2(Mathf.Cos(q), Mathf.Sin(q)) * (.485f * 256 / 2048f)); if (i < N) (s == 0 ? a : b).AddRange(new[] { o, o + i + 1, o + i + 2 }); } }
            var m = new Mesh { name = "스티커 " + k }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.subMeshCount = 2; m.SetTriangles(a, 0); m.SetTriangles(b, 1); m.RecalculateBounds(); dong[k] = m;
        }
        var x = new MaterialPropertyBlock(); x.SetTexture(Map, Stuff.One.jang); x.SetVector("_BaseMap_ST", new Vector4(1, 1, 0, 0)); x.SetColor(Col, Color.white); x.SetFloat(Sm, .55f); x.SetFloat(Me, 0); Neo(dong[k], 0, x, Matrix4x4.identity); var y = new MaterialPropertyBlock(); y.SetTexture(Map, Texture2D.whiteTexture); y.SetVector("_BaseMap_ST", new Vector4(1, 1, 0, 0)); y.SetColor(Col, new Color32(226, 214, 184, 255)); y.SetFloat(Sm, .1f); y.SetFloat(Me, 0); Neo(dong[k], 1, y, Matrix4x4.identity);
    }

    // yaw, pit만큼 돌려서 rt에 찍음. tight면 그 각도에서 꽉 차게(목록), 아니면 어떻게 돌려도 안 잘리게(크게 보기)
    public void Jjik(RenderTexture rt, float yaw, float pit, bool tight, float keugi = .80f)
    {
        if (!mat) mat = new Material(Resources.Load<Shader>("Dogam/Mul")); var r = Quaternion.Euler(-pit, 0, 0) * Quaternion.Euler(0, yaw, 0) * gibon; float asp = rt.width / (float)rt.height, fov = 22, far = 1 / Mathf.Tan(fov * .5f * Mathf.Deg2Rad), k; var off = Vector3.zero; if (tight) { var lo = Vector3.one * 9; var hi = -lo; for (int i = 0; i < 8; i++) { var p = r * Vector3.Scale(box.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); } k = keugi / Mathf.Max(1e-5f, Mathf.Max((hi.x - lo.x) / 2 / asp, (hi.y - lo.y) / 2)); } else k = keugi / Mathf.Max(1e-5f, box.extents.magnitude);
        float d = far + 1; k *= d / far * (tight ? .94f : .98f); var w = Matrix4x4.TRS(off, r, Vector3.one * k) * Matrix4x4.Translate(-box.center); var v = Matrix4x4.Scale(new Vector3(1, 1, -1)) * Matrix4x4.Translate(new Vector3(0, 0, d)); var c = new CommandBuffer { name = "도감" }; c.SetRenderTarget(rt); c.ClearRenderTarget(true, true, Color.clear); c.SetGlobalMatrix(V_, v); c.SetGlobalMatrix(P_, GL.GetGPUProjectionMatrix(Matrix4x4.Perspective(fov, asp, .05f, 30), true)); foreach (var j in jo) { j.b.SetMatrix(M_, w * j.m); c.DrawMesh(j.g, Matrix4x4.identity, mat, j.sub, 0, j.b); } Graphics.ExecuteCommandBuffer(c); c.Release();
    }
}
