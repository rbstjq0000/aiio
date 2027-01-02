#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// 갖고 노는 것을 친구 화면에도 비추기. 장난감, 과자, 기계에서 나온 것, 움직인 뚜껑까지 놀이마다 따로 할 것 없이 한꺼번에
// 뭔가 하는 동안 내 둘레를 훑어서, 새로 생긴 물건은 통째로(모양, 재질, 자리), 맵에 원래 있던 물건은 제자리에서 움직인 것만 보냄. 몸이랑 같은 때를 적어서 손이랑 안 어긋남
// 편지: 76 지금 보이는 것 다, 77 모양이랑 재질(0 모르는 것 묻기, 1 모양, 2 재질, 3 바뀐 점 자리), 78 소리, 79 튀는 것, 80 그네랑 뺑뺑이(DongGi.cs)
public static class Bichum
{
    const int Maks = 70; public const float Sai = 1 / 15f; static readonly HashSet<string> An = new HashSet<string> { "굴러다니는 것", "젖은 자국", "남의 물건", "남의 물풍선", "쪽지", "머리띠", "동그라미", "출발선", "순위 칠판", "전선", "그네", "dol", "101호 문", "우유 폭탄", "우유 자국", "개평", "인라인", "지우개 판", "겨눈 데", "FootR", "FootL", "군대놀이", "바가지", "꾸민 것" };      // 벌써 따로 보내는 것
    public static readonly HashSet<Renderer> namGa = new HashSet<Renderer>();      // 친구가 움직이는 중인 맵 물건. 도로 보내지 않게
    class Won { public int key; public Transform t; public Vector3 p, s; public Quaternion q; public bool bo; }
    class Na_ { public int key; public Renderer r; public MeshFilter f; public LineRenderer l; public Transform t; }
    // 맵에 원래 있던 것. 이름이랑 자리로 번호를 매겨서 두 컴퓨터가 같은 번호를 씀
    static readonly Dictionary<Renderer, Won> won = new Dictionary<Renderer, Won>(); static readonly Dictionary<int, Renderer> byKey = new Dictionary<int, Renderer>();
    static readonly HashSet<Renderer> itdeon = new HashSet<Renderer>(), ppaen = new HashSet<Renderer>(); static readonly HashSet<GameObject> ppuri = new HashSet<GameObject>(); static readonly List<Transform> saePpuri = new List<Transform>(); static readonly List<GameObject> gr = new List<GameObject>(); static readonly List<Renderer> rs = new List<Renderer>();
    static readonly Dictionary<Renderer, Na_> na = new Dictionary<Renderer, Na_>(); static readonly List<Na_> bol = new List<Na_>(); static readonly Dictionary<Mesh, int> moI = new Dictionary<Mesh, int>(); static readonly Dictionary<int, Mesh> moD = new Dictionary<int, Mesh>(); static readonly Dictionary<Material, int> jaeI = new Dictionary<Material, int>(); static readonly Dictionary<int, Material> jaeD = new Dictionary<int, Material>(); static readonly Dictionary<int, int> hae = new Dictionary<int, int>();
    static int beon; static bool hane, bin = true; static float hulT; static readonly List<Vector3> v3 = new List<Vector3>(), n3 = new List<Vector3>(); static readonly List<Material> ms = new List<Material>(); public static string jae = "";
    // 장소를 열 때 벌써 있던 모양이랑 그림은 친구 컴퓨터에도 똑같이 있어서 이름만 보냄. 그 뒤에 만든 것은 통째로
    static readonly HashSet<Object> panDa = new HashSet<Object>(); static bool Jjin(Object o) => panDa.Contains(o) || o is Mesh m && !m.isReadable || o is Texture t && !t.isReadable && t is Texture2D; static int Keun(Mesh m) => Mathf.RoundToInt(m.bounds.size.sqrMagnitude * 4000) ^ m.vertexCount << 8;
    static int Hash(string s, Vector3 p) { uint h = 2166136261; foreach (char c in s) h = (h ^ c) * 16777619; h = (h ^ (uint)Mathf.RoundToInt(p.x * 40)) * 16777619; h = (h ^ (uint)Mathf.RoundToInt(p.y * 40)) * 16777619; h = (h ^ (uint)Mathf.RoundToInt(p.z * 40)) * 16777619; return (int)(h & 0x7fffffff) | 1; }
    static bool Bo(Renderer r) => r.enabled && !r.forceRenderingOff && r.gameObject.activeInHierarchy;

    public static void Geolgi()
    {
        Jeonseon.Deutgi[76] = (from, r) => { var g = Of(from); if (g) g.Bada(r); };
        Jeonseon.Deutgi[77] = (from, r) =>
        {
            byte k = r.ReadByte(); if (k > 0) { var g = Of(from); if (g) g.Jeongui(k, r); return; }
            for (int n = r.ReadByte(); n > 0; n--) { byte j = r.ReadByte(); int id = r.ReadInt32(); if (j == 1 || j == 4) { if (moD.TryGetValue(id, out var m) && m) MoBonae(id, m, from, j == 4); } else if (jaeD.TryGetValue(id, out var q) && q) JaeBonae(id, q, from); }
        };
        Jeonseon.Deutgi[78] = (from, r) => { var s = r.ReadString(); float v = r.ReadByte() / 200f, p = r.ReadByte() / 80f; var b = Iyagi.NamB(from); if (b && b.ear) { bateun = true; try { Sfx.Play(b.ear, s, v, p); } finally { bateun = false; } } };
        Jeonseon.Deutgi[79] = (from, r) => { var p = r.V3(); var v = r.V3(); float sp = r.ReadSingle(); int n = r.ReadByte(); float z = r.ReadSingle(), l = r.ReadSingle(); var c = (Color)new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte()); bool f = r.ReadBoolean(); if (Iyagi.NamB(from)) { bateun = true; try { Ch.Spray(p, v, sp, n, z, l, c, f); } finally { bateun = false; } } };
        Sfx.nae = (a, s, v, p) => { if (!hane || bateun || !Jeonseon.Itda || Jeonseon.Saram.Count == 0 || !Iyagi.me || v < .02f || (a.transform.position - Iyagi.me.transform.position).sqrMagnitude > 20 && a != Iyagi.one.boy.ear) return; float t = Time.unscaledTime; if (t - soriT > 1) { soriT = t; soriN = 0; } if (++soriN > 14) return; Jeonseon.Bonae(78, w => { w.Write(s); w.Write((byte)Mathf.Clamp(v * 200, 0, 255)); w.Write((byte)Mathf.Clamp(p * 80, 0, 255)); }); };
        Ch.ppurim = (p, v, sp, n, z, l, c, f) => { if (!hane || bateun || !Jeonseon.Itda || Jeonseon.Saram.Count == 0) return; float t = Time.unscaledTime; if (t - ppuT > 1) { ppuT = t; ppuN = 0; } if (++ppuN > 24) return; var q = (Color32)c; Jeonseon.Bonae(79, w => { w.Sseu(p); w.Sseu(v); w.Write(sp); w.Write((byte)Mathf.Min(n, 255)); w.Write(z); w.Write(l); w.Write(q.r); w.Write(q.g); w.Write(q.b); w.Write(q.a); w.Write(f); }); };
    }
    /* 모든 창에서 저마다 내는 소리랑 튀는 것. 친구한테 또 안 보냄 */ public static void Honja(System.Action f) { bool w = bateun; bateun = true; try { f(); } finally { bateun = w; } }
    static bool bateun; static float soriT, ppuT; static int soriN, ppuN;      // bateun은 남의 것을 틀어 주는 중. 도로 보내지 않게
    static NamGeot Of(int id) { var b = Iyagi.NamB(id); if (!b || b == Iyagi.me) return null; var g = b.GetComponent<NamGeot>(); if (!g) { g = b.gameObject.AddComponent<NamGeot>(); g.Sijak(id, b); } return g; }

    // 장소가 다 열렸을 때 한 번. 떠날 땐 빈 것으로
    public static void Jangso(bool on)
    {
        won.Clear(); byKey.Clear(); itdeon.Clear(); ppaen.Clear(); ppuri.Clear(); saePpuri.Clear(); na.Clear(); moI.Clear(); moD.Clear(); jaeI.Clear(); jaeD.Clear(); hae.Clear(); panDa.Clear(); namGa.Clear(); moN = null; hane = false; bin = true; if (!on) return;
        float t0 = Time.realtimeSinceStartup; var geop = new HashSet<int>(); foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            itdeon.Add(r); if (r.isPartOfStaticBatch) continue; var t = r.transform; int k = Hash(r.name, t.position); if (byKey.ContainsKey(k)) geop.Add(k); byKey[k] = r; won[r] = new Won { key = k, t = t, p = t.position, q = t.rotation, s = t.lossyScale, bo = Bo(r) };
        }
        foreach (var m in Resources.FindObjectsOfTypeAll<Mesh>()) panDa.Add(m); foreach (var m in Resources.FindObjectsOfTypeAll<Texture2D>()) panDa.Add(m);
        foreach (int k in geop) byKey.Remove(k); foreach (var w in won.Values) if (geop.Contains(w.key)) w.key = 0;
        Iyagi.Note($"비추기 맵 물건 {itdeon.Count} 움직일 수 있는 것 {won.Count} 겹친 이름 {geop.Count} {(Time.realtimeSinceStartup - t0) * 1000:0}ms");
    }
    // 이 물건은 안 보내도 되나. 딴 사람 것, 벌써 따로 보내는 것, 내 눈에만 보이는 큰 손
    static bool Ppael(Renderer r) { if (ppaen.Contains(r)) return true; for (var t = r.transform; t; t = t.parent) if (An.Contains(t.name) || t.name.StartsWith("구경 ") || t.GetComponent<Camera>() || t.GetComponent<Son>() || t.GetComponent<Canvas>() || t != Iyagi.me.transform && t.GetComponent<FolkAnim>()) { ppaen.Add(r); return true; } return false; }
    static void Sijak() { itdeon.Clear(); foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (Bo(r)) itdeon.Add(r); ppuri.Clear(); saePpuri.Clear(); SceneManager.GetActiveScene().GetRootGameObjects(gr); foreach (var g in gr) ppuri.Add(g); na.Clear(); hulT = 0; }
    static void Deo(Renderer r) { if (!r || na.ContainsKey(r) || r is not (MeshRenderer or LineRenderer) || itdeon.Contains(r) || Ppael(r)) return; na[r] = new Na_ { r = r, t = r.transform, l = r as LineRenderer, f = r.GetComponent<MeshFilter>(), key = ++beon }; }
    static void Deo(Transform t) { t.GetComponentsInChildren(false, rs); foreach (var r in rs) Deo(r); }

    // 몸 편지를 보낸 바로 다음. si는 그 편지에 적은 때
    static float t_; public static void Bonaegi(float si, bool ha, Transform[] ppyeo)
    {
        if (ha != hane) { hane = ha; if (ha) Sijak(); } if (!ha) { if (bin) return; bin = true; na.Clear(); foreach (var m in new List<Mesh>(moI.Keys)) if (!m) moI.Remove(m); Jeonseon.Bonae(76, w => { w.Write(si); w.Write((byte)0); }); return; }
        if ((t_ -= 1 / 30f) > 0) return; t_ = Sai; var me = Iyagi.me.transform; hulT -= Sai; if (hulT <= 0) { hulT = .4f; foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) Deo(r); }
        SceneManager.GetActiveScene().GetRootGameObjects(gr); foreach (var g in gr) if (ppuri.Add(g)) saePpuri.Add(g.transform); for (int i = saePpuri.Count - 1; i >= 0; i--) if (saePpuri[i]) Deo(saePpuri[i]); else saePpuri.RemoveAt(i); Deo(me); var ji = Iyagi.one.boy.jigeum; if (ji) Deo(ji.transform);
        bol.Clear(); List<Renderer> eop = null; foreach (var q in na) { if (!q.Key) { (eop ??= new List<Renderer>()).Add(q.Key); continue; } if (Bo(q.Key) && bol.Count < Maks && (q.Value.t.position - me.position).sqrMagnitude < 900) bol.Add(q.Value); } if (eop != null) foreach (var r in eop) na.Remove(r);
        var mv = new List<(Won w, bool sum)>(); foreach (var q in won) { var w = q.Value; if (w.key == 0 || !w.bo || !w.t || namGa.Contains(q.Key)) continue; var p = w.t.position; if ((p - me.position).sqrMagnitude > 20 && (w.p - me.position).sqrMagnitude > 20) continue; bool bo = Bo(q.Key); if (bo && (p - w.p).sqrMagnitude < 4e-6f && Quaternion.Angle(w.t.rotation, w.q) < .4f && (w.t.lossyScale - w.s).sqrMagnitude < 1e-5f) continue; if (Ppael(q.Key)) continue; if (mv.Count < Maks) mv.Add((w, !bo)); }
        bin = false; MoBol(); jae = $"새것 {bol.Count} 옮긴 것 {mv.Count}";
        Jeonseon.Bonae(76, w =>
        {
            w.Write(si); w.Write((byte)(bol.Count + mv.Count)); foreach (var q in bol)
            {
                w.Write(q.key); if (q.l) { w.Write((byte)1); w.Write(Jae(q.l.sharedMaterial)); w.Write(q.l.startWidth * q.l.widthMultiplier); w.Write(q.l.endWidth * q.l.widthMultiplier); Saek(w, q.l.startColor); Saek(w, q.l.endColor); int n = Mathf.Min(q.l.positionCount, 80); w.Write((byte)n); for (int i = 0; i < n; i++) { var p = q.l.GetPosition(i); w.Sseu(q.l.useWorldSpace ? p : q.t.TransformPoint(p)); } continue; }
                w.Write((byte)0); w.Write(q.f && q.f.sharedMesh ? Mo(q.f.sharedMesh) : 0); q.r.GetSharedMaterials(ms); w.Write((byte)ms.Count); foreach (var m in ms) w.Write(m ? Jae(m) : 0); int bu = -2; Transform up = null; if (q.t.IsChildOf(me)) { bu = -1; up = me; for (var t = q.t.parent; t && t != me; t = t.parent) { int i = System.Array.IndexOf(ppyeo, t); if (i >= 0) { bu = i; up = t; break; } } }
                w.Write((sbyte)bu); Jari(w, up, q.t);
            }
            foreach (var (o, sum) in mv) { w.Write(o.key); w.Write((byte)(sum ? 3 : 2)); if (!sum) Jari(w, null, o.t); }
        });
    }
    static void Jari(BinaryWriter w, Transform up, Transform t) { var s = t.lossyScale; if (up) { var k = up.lossyScale; w.Sseu(up.InverseTransformPoint(t.position)); w.Sseu(Quaternion.Inverse(up.rotation) * t.rotation); s = new Vector3(s.x / k.x, s.y / k.y, s.z / k.z); } else { w.Sseu(t.position); w.Sseu(t.rotation); } w.Write(Mathf.FloatToHalf(s.x)); w.Write(Mathf.FloatToHalf(s.y)); w.Write(Mathf.FloatToHalf(s.z)); }
    static void Saek(BinaryWriter w, Color c) { var q = (Color32)c; w.Write(q.r); w.Write(q.g); w.Write(q.b); w.Write(q.a); }
    static int Mo(Mesh m) { if (!moI.TryGetValue(m, out int i)) { moI[m] = i = ++beon; moD[i] = m; } return i; } static int Jae(Material m) { if (!m) return 0; if (!jaeI.TryGetValue(m, out int i)) { jaeI[m] = i = ++beon; jaeD[i] = m; } return i; }

    // 모양이나 재질이 바뀐 것만 다시 보냄(늘어나는 용수철, 쭈그러지는 봉지, 흐려지는 색)
    static void MoBol()
    {
        foreach (var q in bol)
        {
            if (q.f && q.f.sharedMesh is { } m && m && !Jjin(m) && m.isReadable && m.vertexCount < 9000) { int id = Mo(m); m.GetVertices(v3); int h = v3.Count; for (int i = 0; i < v3.Count; i += v3.Count > 800 ? 3 : 1) h = h * 31 + v3[i].GetHashCode(); if (hae.TryGetValue(id, out int o) && o != h) { m.GetNormals(n3); Jeonseon.Bonae(77, w => { w.Write((byte)3); w.Write(id); Jeom(w, v3, n3); }); } hae[id] = h; }
            q.r.GetSharedMaterials(ms); foreach (var j in ms) { if (!j) continue; int id = Jae(j), h = j.ComputeCRC(); if (hae.TryGetValue(id, out int o) && o != h) JaeBonae(id, j, -1); hae[id] = h; }
        }
    }
    // 점 자리는 통 안에서 몇 번째 눈금인지로 줄여 보냄
    static void Jeom(BinaryWriter w, List<Vector3> v, List<Vector3> n)
    {
        Vector3 a = v.Count > 0 ? v[0] : default, b = a; foreach (var p in v) { a = Vector3.Min(a, p); b = Vector3.Max(b, p); } var d = b - a; w.Sseu(a); w.Sseu(d); w.Write(v.Count); ushort U(float x, float o, float l) => (ushort)(l <= 0 ? 0 : Mathf.Clamp(Mathf.RoundToInt((x - o) / l * 65535), 0, 65535)); foreach (var p in v) { w.Write(U(p.x, a.x, d.x)); w.Write(U(p.y, a.y, d.y)); w.Write(U(p.z, a.z, d.z)); }
        bool nn = n.Count == v.Count; w.Write(nn); if (nn) foreach (var p in n) { w.Write((sbyte)Mathf.Clamp(p.x * 127, -127, 127)); w.Write((sbyte)Mathf.Clamp(p.y * 127, -127, 127)); w.Write((sbyte)Mathf.Clamp(p.z * 127, -127, 127)); }
    }
    public static (Vector3[] v, Vector3[] n) JeomIlgi(BinaryReader r) { var a = r.V3(); var d = r.V3(); int c = r.ReadInt32(); var v = new Vector3[c]; for (int i = 0; i < c; i++) v[i] = new Vector3(a.x + d.x * r.ReadUInt16() / 65535f, a.y + d.y * r.ReadUInt16() / 65535f, a.z + d.z * r.ReadUInt16() / 65535f); Vector3[] n = null; if (r.ReadBoolean()) { n = new Vector3[c]; for (int i = 0; i < c; i++) n[i] = new Vector3(r.ReadSByte() / 127f, r.ReadSByte() / 127f, r.ReadSByte() / 127f); } return (v, n); }
    static void MoBonae(int id, Mesh m, int to, bool tong)
    {
        bool jjin = Jjin(m) && !tong; if (!jjin && (!m.isReadable || m.vertexCount > 40000)) { Iyagi.Note($"비추기 못 보내는 모양 {m.name} 점 {m.vertexCount} 읽기 {m.isReadable}"); return; }
        Jeonseon.Bonae(77, w =>
        {
            w.Write((byte)1); w.Write(id); w.Write(m.name); w.Write(Keun(m)); w.Write(!jjin); if (jjin) return; m.GetVertices(v3); m.GetNormals(n3); Jeom(w, v3, n3); var uv = m.uv; w.Write(uv.Length == v3.Count); if (uv.Length == v3.Count) foreach (var q in uv) { w.Write(Mathf.FloatToHalf(q.x)); w.Write(Mathf.FloatToHalf(q.y)); } var co = m.colors32; w.Write(co.Length == v3.Count); if (co.Length == v3.Count) foreach (var q in co) { w.Write(q.r); w.Write(q.g); w.Write(q.b); w.Write(q.a); }
            w.Write((byte)m.subMeshCount); for (int s = 0; s < m.subMeshCount; s++) { var t = m.GetTopology(s) == MeshTopology.Triangles ? m.GetTriangles(s) : new int[0]; w.Write(t.Length); foreach (int i in t) if (v3.Count > 65000) w.Write(i); else w.Write((ushort)i); }
        }, to);
    }
    static void JaeBonae(int id, Material m, int to)
    {
        Jeonseon.Bonae(77, w =>
        {
            w.Write((byte)2); w.Write(id); w.Write(m.name); w.Write(m.shader.name); w.Write(m.renderQueue); w.Write(string.Join(" ", m.shaderKeywords)); var s = m.shader; int n = s.GetPropertyCount(); w.Write((short)n); for (int i = 0; i < n; i++)
            {
                int p = s.GetPropertyNameId(i); var ty = s.GetPropertyType(i); w.Write((byte)ty); w.Write(s.GetPropertyName(i)); switch (ty) { case UnityEngine.Rendering.ShaderPropertyType.Color: case UnityEngine.Rendering.ShaderPropertyType.Vector: var v = m.GetVector(p); w.Write(v.x); w.Write(v.y); w.Write(v.z); w.Write(v.w); break; case UnityEngine.Rendering.ShaderPropertyType.Int: w.Write(m.GetInteger(p)); break; case UnityEngine.Rendering.ShaderPropertyType.Texture: Geurim(w, m, p); break; default: w.Write(m.GetFloat(p)); break; }
            }
        }, to);
    }
    static void Geurim(BinaryWriter w, Material m, int p)
    {
        var t = m.GetTexture(p); var o = m.GetTextureOffset(p); var k = m.GetTextureScale(p); w.Write(o.x); w.Write(o.y); w.Write(k.x); w.Write(k.y); if (!t) { w.Write((byte)0); return; } if (Jjin(t) || t is Cubemap) { w.Write((byte)1); w.Write(t.name); w.Write(t.width); return; }
        if (t is Texture2D d && d.isReadable && d.width * d.height <= 1024 * 1024) { var b = d.EncodeToPNG(); if (b != null && b.Length < 700000) { w.Write((byte)2); w.Write((byte)d.wrapMode); w.Write((byte)d.filterMode); w.Write(b.Length); w.Write(b); return; } } w.Write((byte)3);
    }
    // 이름으로 찾기. 두 컴퓨터가 같은 게임이라 파일에서 읽은 것은 이름이랑 크기면 됨
    static Dictionary<(string, int), Mesh> moN; static Dictionary<(string, int), Texture> geuN; static float chatT = -99;
    static void Moeugi() { if (moN != null && Time.unscaledTime - chatT < 3) return; chatT = Time.unscaledTime; moN = new Dictionary<(string, int), Mesh>(); foreach (var m in Resources.FindObjectsOfTypeAll<Mesh>()) { var k = (m.name, Keun(m)); moN[k] = moN.ContainsKey(k) && !Gateun(moN[k], m) ? null : m; } geuN = new Dictionary<(string, int), Texture>(); foreach (var m in Resources.FindObjectsOfTypeAll<Texture>()) geuN[(m.name, m.width)] = m; }
    static bool Gateun(Mesh a, Mesh b) => a && b && a.vertexCount == b.vertexCount && a.subMeshCount == b.subMeshCount && (!a.isReadable || !b.isReadable || a.vertexCount == 0 || a.vertices[a.vertexCount / 2] == b.vertices[b.vertexCount / 2]);
    public static Mesh MoChat(string n, int v) { if (moN == null || !moN.TryGetValue((n, v), out var m) || !m) { Moeugi(); moN.TryGetValue((n, v), out m); } return m; } public static Texture GeuChat(string n, int v) { if (geuN == null || !geuN.TryGetValue((n, v), out var m) || !m) { Moeugi(); geuN.TryGetValue((n, v), out m); } return m; }
    public static Renderer Maep(int key, out Vector3 p, out Quaternion q, out Vector3 s) { p = s = default; q = default; if (!byKey.TryGetValue(key, out var r) || !r || !won.TryGetValue(r, out var w)) return null; p = w.p; q = w.q; s = w.s; return r; }
    public static bool NaeGeot(Renderer r) => hane && won.TryGetValue(r, out var w) && Iyagi.one && Iyagi.one.boy.jigeum && (w.t.position - Iyagi.me.transform.position).sqrMagnitude < 2.2f;      // 나도 지금 이 기계를 만지는 중
}

// 친구가 갖고 노는 것을 이 화면에 세움. 몸(NamMom)이랑 같은 시계로 .1초 늦게 따라감
[DefaultExecutionOrder(94)] public class NamGeot : MonoBehaviour
{
    struct Ttae { public float t; public Vector3 p, s; public Quaternion q; public Vector3[] l; }
    class Geot { public int key, mo = -1, bu = -2; public byte jong; public int[] jae; public GameObject g; public MeshFilter f; public MeshRenderer r; public LineRenderer l; public Renderer maep; public Vector3 wp, ws; public Quaternion wq; public readonly List<Ttae> st = new List<Ttae>(); public float kkeut = -1; public int bon; public bool doem, kkeum; public float w0, w1; public Color32 c0, c1; }
    class Mo { public Mesh m; public bool nae; public readonly List<(float t, Vector3[] v, Vector3[] n)> st = new List<(float, Vector3[], Vector3[])>(); }
    readonly Dictionary<int, Geot> da = new Dictionary<int, Geot>(); readonly Dictionary<int, Mo> mo = new Dictionary<int, Mo>(); readonly Dictionary<int, Material> jae = new Dictionary<int, Material>(); readonly HashSet<int> jaeNae = new HashSet<int>(); readonly Dictionary<(byte, int), float> mut = new Dictionary<(byte, int), float>(); Transform root; int id, hoe; Baeu b; NamMom nm; float ttae; public int Su => da.Count; public string Ireum() { var l = new List<string>(); foreach (var g in da.Values) l.Add(g.jong == 1 ? "줄" + (g.l ? "" : "(없음)") : g.jong >= 2 ? "맵 " + (g.maep ? g.maep.name : "?") : g.g ? g.g.name : "(아직 " + (mo.ContainsKey(g.mo) ? "재질" : "모양") + ")"); return string.Join(", ", l); }
    public void Sijak(int i, Baeu q) { id = i; b = q; nm = b.GetComponent<NamMom>(); root = new GameObject("남의 물건").transform; }
    void OnDestroy() { Biugi(); if (root) Destroy(root.gameObject); }
    void Biugi() { foreach (var g in new List<Geot>(da.Values)) Ppaegi(g); da.Clear(); foreach (var m in mo.Values) if (m.nae && m.m) Destroy(m.m); mo.Clear(); foreach (int j in jaeNae) if (jae.TryGetValue(j, out var m) && m) Destroy(m); jaeNae.Clear(); jae.Clear(); mut.Clear(); }
    void Ppaegi(Geot g) { if (g.g) Destroy(g.g); if (g.maep) { Bichum.namGa.Remove(g.maep); if (g.jong == 3) g.maep.enabled = true; else if (g.doem) { var t = g.maep.transform; t.SetPositionAndRotation(g.wp, g.wq); Keugi(t, g.ws); } } da.Remove(g.key); }
    static void Keugi(Transform t, Vector3 s) { var k = t.parent ? t.parent.lossyScale : Vector3.one; t.localScale = new Vector3(s.x / (k.x == 0 ? 1 : k.x), s.y / (k.y == 0 ? 1 : k.y), s.z / (k.z == 0 ? 1 : k.z)); }

    public void Bada(BinaryReader r)
    {
        ttae = nm ? nm.Ttae(r.ReadSingle()) : r.ReadSingle(); hoe++; for (int n = r.ReadByte(); n > 0; n--)
        {
            int key = r.ReadInt32(); byte jong = r.ReadByte(); if (!da.TryGetValue(key, out var g) || g.jong != jong) { if (g != null) Ppaegi(g); da[key] = g = new Geot { key = key, jong = jong }; } g.bon = hoe; g.kkeut = -1; var s = new Ttae { t = ttae };
            if (jong == 1) { int j = r.ReadInt32(); if (g.jae == null || g.jae[0] != j) g.jae = new[] { j }; g.w0 = r.ReadSingle(); g.w1 = r.ReadSingle(); g.c0 = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte()); g.c1 = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte()); s.l = new Vector3[r.ReadByte()]; for (int i = 0; i < s.l.Length; i++) s.l[i] = r.V3(); Mutgi(2, j); }
            else if (jong == 0) { int m = r.ReadInt32(); var a = new int[r.ReadByte()]; for (int i = 0; i < a.Length; i++) { a[i] = r.ReadInt32(); Mutgi(2, a[i]); } int bu = r.ReadSByte(); if (m != g.mo || bu != g.bu || g.jae == null || !Gat(a, g.jae)) { g.mo = m; if (bu != g.bu) g.st.Clear(); g.bu = bu; g.jae = a; g.kkeum = true; } Mutgi(1, m); Jari(r, ref s); }
            else { if (!g.maep) g.maep = Bichum.Maep(key, out g.wp, out g.wq, out g.ws); if (jong == 2) Jari(r, ref s); }
            g.st.Add(s); if (g.st.Count > 12) g.st.RemoveAt(0);
        }
        foreach (var g in da.Values) if (g.bon != hoe && g.kkeut < 0) g.kkeut = ttae; Mureo();
    }
    static bool Gat(int[] a, int[] b) { if (a.Length != b.Length) return false; for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false; return true; }
    static void Jari(BinaryReader r, ref Ttae s) { s.p = r.V3(); s.q = r.Qt(); s.s = new Vector3(Mathf.HalfToFloat(r.ReadUInt16()), Mathf.HalfToFloat(r.ReadUInt16()), Mathf.HalfToFloat(r.ReadUInt16())); }
    void Mutgi(byte j, int i) { if (i == 0 || (j == 1 ? mo.ContainsKey(i) : jae.ContainsKey(i)) || mut.ContainsKey((j, i)) || mut.ContainsKey((4, i))) return; mut[(j, i)] = -9; }
    void Mureo() { if (mut.Count == 0) return; float t = Time.unscaledTime; var l = new List<(byte, int)>(); foreach (var q in mut) if (t - q.Value > .7f && l.Count < 60) l.Add(q.Key); if (l.Count == 0) return; foreach (var q in l) mut[q] = t; Jeonseon.Bonae(77, w => { w.Write((byte)0); w.Write((byte)l.Count); foreach (var (j, i) in l) { w.Write(j); w.Write(i); } }, id); }

    // 모양이랑 재질이 옴
    public void Jeongui(byte k, BinaryReader r)
    {
        int i = r.ReadInt32(); if (k == 3) { if (!mo.TryGetValue(i, out var q)) return; var (v, n) = Bichum.JeomIlgi(r); q.st.Add((ttae, v, n)); if (q.st.Count > 8) q.st.RemoveAt(0); return; }
        var ireum = r.ReadString(); if (k == 1)
        {
            int c = r.ReadInt32(); if (!r.ReadBoolean()) { var m = Bichum.MoChat(ireum, c); mut.Remove((1, i)); if (!m) { mut[(4, i)] = -9; return; } mo[i] = new Mo { m = m }; return; }
            mut.Remove((1, i)); mut.Remove((4, i)); var (v, n) = Bichum.JeomIlgi(r); var g = new Mesh { name = ireum, indexFormat = v.Length > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; g.vertices = v; if (n != null) g.normals = n; if (r.ReadBoolean()) { var uv = new Vector2[v.Length]; for (int j = 0; j < uv.Length; j++) uv[j] = new Vector2(Mathf.HalfToFloat(r.ReadUInt16()), Mathf.HalfToFloat(r.ReadUInt16())); g.uv = uv; } if (r.ReadBoolean()) { var co = new Color32[v.Length]; for (int j = 0; j < co.Length; j++) co[j] = new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), r.ReadByte()); g.colors32 = co; }
            g.subMeshCount = r.ReadByte(); for (int s = 0; s < g.subMeshCount; s++) { var t = new int[r.ReadInt32()]; for (int j = 0; j < t.Length; j++) t[j] = v.Length > 65000 ? r.ReadInt32() : r.ReadUInt16(); g.SetTriangles(t, s); } if (n == null) g.RecalculateNormals(); g.RecalculateBounds(); mo[i] = new Mo { m = g, nae = true }; return;
        }
        var sh = r.ReadString(); mut.Remove((2, i));
        int q_ = r.ReadInt32(); var kw = r.ReadString(); jae.TryGetValue(i, out var x); if (!x || !jaeNae.Contains(i)) { var f = Shader.Find(sh); if (!f) { Iyagi.Note($"비추기 모르는 셰이더 {sh}"); return; } jae[i] = x = new Material(f) { name = ireum }; jaeNae.Add(i); } x.renderQueue = q_; x.shaderKeywords = kw == "" ? new string[0] : kw.Split(' ');
        for (int n = r.ReadInt16(); n > 0; n--) { var ty = (UnityEngine.Rendering.ShaderPropertyType)r.ReadByte(); var p = r.ReadString(); switch (ty) { case UnityEngine.Rendering.ShaderPropertyType.Color: case UnityEngine.Rendering.ShaderPropertyType.Vector: x.SetVector(p, new Vector4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle())); break; case UnityEngine.Rendering.ShaderPropertyType.Int: x.SetInteger(p, r.ReadInt32()); break; case UnityEngine.Rendering.ShaderPropertyType.Texture: Geurim(r, x, p); break; default: x.SetFloat(p, r.ReadSingle()); break; } }
    }
    static void Geurim(BinaryReader r, Material x, string p)
    {
        x.SetTextureOffset(p, new Vector2(r.ReadSingle(), r.ReadSingle())); x.SetTextureScale(p, new Vector2(r.ReadSingle(), r.ReadSingle())); byte k = r.ReadByte(); if (k == 1) { var t = Bichum.GeuChat(r.ReadString(), r.ReadInt32()); if (t) x.SetTexture(p, t); } else if (k == 2) { var wr = (TextureWrapMode)r.ReadByte(); var fi = (FilterMode)r.ReadByte(); var b = r.ReadBytes(r.ReadInt32()); var t = x.GetTexture(p) as Texture2D; if (!t) t = new Texture2D(2, 2); t.LoadImage(b); t.wrapMode = wr; t.filterMode = fi; x.SetTexture(p, t); }
    }

    void LateUpdate()
    {
        if (!root) return; float now = Time.realtimeSinceStartup - NamMom.Neut; foreach (var m in mo.Values)
        {
            if (m.st.Count == 0 || !m.m) continue; while (m.st.Count > 2 && m.st[1].t <= now) m.st.RemoveAt(0); var (t0, v0, n0) = m.st[0]; if (m.st.Count < 2) { if (now >= t0) { Neoki(m.m, v0, n0); m.st.Clear(); } continue; } var (t1, v1, n1) = m.st[1]; float u = Mathf.Clamp01((now - t0) / Mathf.Max(.001f, t1 - t0)); if (now < t0) continue; if (v0.Length != v1.Length) { Neoki(m.m, v1, n1); continue; } tmp.Clear(); for (int i = 0; i < v0.Length; i++) tmp.Add(Vector3.Lerp(v0[i], v1[i], u)); if (tmp.Count == m.m.vertexCount) { m.m.SetVertices(tmp); if (n1 != null) m.m.normals = n1; m.m.RecalculateBounds(); }
        }
        List<Geot> na = null; foreach (var g in da.Values)
        {
            if (g.kkeut > 0 && now >= g.kkeut) { (na ??= new List<Geot>()).Add(g); continue; } if (g.st.Count == 0) continue; while (g.st.Count > 2 && g.st[1].t <= now) g.st.RemoveAt(0); var a = g.st[0]; if (!g.doem && now < a.t) continue; var c = g.st.Count > 1 ? g.st[1] : a; float u = g.st.Count > 1 ? Mathf.Clamp01((now - a.t) / Mathf.Max(.001f, c.t - a.t)) : 0; if (g.jong != 1 && (c.p - a.p).sqrMagnitude > 2.2f) u = u < .5f ? 0 : 1;
            if (g.jong >= 2) { if (!g.maep || Bichum.NaeGeot(g.maep)) continue; g.doem = true; Bichum.namGa.Add(g.maep); if (g.jong == 3) { g.maep.enabled = false; continue; } var t = g.maep.transform; t.SetPositionAndRotation(Vector3.Lerp(a.p, c.p, u), Quaternion.Slerp(a.q, c.q, u)); Keugi(t, Vector3.Lerp(a.s, c.s, u)); continue; }
            if (g.jong == 1)
            {
                if (!jae.TryGetValue(g.jae[0], out var m)) continue; if (!g.g) { g.g = new GameObject("남의 줄"); g.g.transform.SetParent(root, false); g.l = g.g.AddComponent<LineRenderer>(); g.l.useWorldSpace = true; g.l.numCapVertices = 2; g.l.numCornerVertices = 2; } g.doem = true; g.l.sharedMaterial = m; g.l.startWidth = g.w0; g.l.endWidth = g.w1; g.l.startColor = g.c0; g.l.endColor = g.c1; var l = a.l; if (c.l.Length == a.l.Length && u > 0) { l = new Vector3[a.l.Length]; for (int i = 0; i < l.Length; i++) l[i] = Vector3.Lerp(a.l[i], c.l[i], u); } g.l.positionCount = l.Length; g.l.SetPositions(l); continue;
            }
            if (!g.g || g.kkeum) { if (!mo.TryGetValue(g.mo, out var m) || !m.m) continue; var mt = new Material[g.jae.Length]; bool ok = true; for (int i = 0; i < mt.Length; i++) if (g.jae[i] != 0 && !jae.TryGetValue(g.jae[i], out mt[i])) ok = false; if (!ok) continue; if (!g.g) { g.g = new GameObject("남의 " + m.m.name); g.f = g.g.AddComponent<MeshFilter>(); g.r = g.g.AddComponent<MeshRenderer>(); } g.g.transform.SetParent(g.bu == -2 ? root : g.bu == -1 ? transform : nm.Ppyeo_(g.bu) ?? transform, false); g.f.sharedMesh = m.m; g.r.sharedMaterials = mt; g.kkeum = false; }
            g.doem = true; var x = g.g.transform; x.localPosition = Vector3.Lerp(a.p, c.p, u); x.localRotation = Quaternion.Slerp(a.q, c.q, u); x.localScale = Vector3.Lerp(a.s, c.s, u);
        }
        if (na != null) { foreach (var g in na) Ppaegi(g); if (da.Count == 0) Biugi(); }
    }
    static readonly List<Vector3> tmp = new List<Vector3>(); static void Neoki(Mesh m, Vector3[] v, Vector3[] n) { if (v.Length != m.vertexCount) return; m.vertices = v; if (n != null) m.normals = n; m.RecalculateBounds(); }
}

public partial class Iyagi
{
    // 지금 뭔가 하는 중인가. 사람끼리 마주 앉은 놀이는 판을 따로 보내니(DongGugyeong) 빼고
    /* 사람끼리 마주 앉은 놀이는 판을 따로 보내니 여기서 또 비추면 딱지가 두 벌이 됨(까맣게 깔리던 것) */ public static bool BiHane => one && one.boy && me && !one.black && dong && Duel.nam == null && Ddak.nam == null && (one.boy.jigeum || Meok.one && Meok.one.Busy || global::Jangnan.one || one.dnGo || one.dnNolda || game || one.Jikjeop && me.tt.tam != null);
#if MAKCHA_TEST
    // 시험(dongS=bi). 창마다 차례로 주머니 물건을 꺼내 놀고(dongW=34_36_0), 나머지는 앞에 서서 봄. 보는 쪽 로그에 몇 개가 보이나 적음
    IEnumerator BiSiheom()
    {
        yield return new WaitForSeconds(2.5f); Meok.robot = true; Purse.memo = true; bool na = Jeonseon.Na == 0; var c = scene == "Maeul" ? new Vector3(-16, Here_, 5.5f) : Gil.Near(new Vector3(0, Here_, 2)); var g = na ? c : c + new Vector3(Jeonseon.Na % 2 == 0 ? -.8f : .8f, 0, 1.7f); me.Put(Gil.Near(g), na ? 0 : Yaw_(Ground(c - g))); boy.cam.yaw = na ? 200 : 160; boy.cam.Jump(); yield return new WaitForSeconds(2);
        if (na) { foreach (var w in dongW.Split('_')) { int k = int.Parse(w); Purse.Give(k, 1); Pocket.next = k; Note("꺼냄 " + Purse.Names[k]); yield return DnJumeoni(); float mx = 0; for (float t = 0; t < 13 && Meok.one && Meok.one.Busy; t += Time.deltaTime) { if ((mx -= Time.deltaTime) <= 0) { mx = 4; Note($"비추기 {Bichum.jae}"); } yield return null; } if (Meok.one && Meok.one.Busy) Meok.one.Stop(); yield return new WaitForSeconds(1); } Note("비추기 끝"); yield break; }
        for (float t = 0; t < 200; t += 1) { var b = NamB(0); var q = b ? b.GetComponent<NamGeot>() : null; if (q && q.Su > 0) Note($"보이는 것 {q.Su}: {q.Ireum()}"); if (b) { me.Look(b); var e = b.transform.position + Quaternion.Euler(0, b.transform.eulerAngles.y + 24, 0) * Vector3.forward * 1.9f + Vector3.up * 1.15f; boy.cam.shot = new Pose(e, Quaternion.LookRotation(b.transform.position + Vector3.up * .78f - e)); boy.cam.shotFov = 42; boy.cam.shooting = true; } yield return new WaitForSeconds(1); }
    }
#endif
}
#endif
