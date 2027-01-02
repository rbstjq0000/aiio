using System.Collections.Generic;
using UnityEngine;

// 새 장난감 아홉(2026-12-31). 번호마다 이름, 카드 두 줄, 손짓 길, 노는 법. 대결 없이 혼자 갖고 노는 것이라 이기고 지는 게 없음
// 물건 모양도 여기. 조각 여럿인 것은 조립한 채로 한 덩이로 묶어서 주머니랑 도감, 뽑기에서 같이 씀
public partial class Jangnan
{
    public static readonly int[] Sae_ = { 8, 10, 34, 35, 36, 37, 38, 39, 40 };
    public static (string n, string a, string b, System.Func<float, Vector3> gil, System.Func<Nol> go) Pyo(int k) => k switch
    {
        8 => ("탱탱볼", "아래로 휙", "튀어 오르면 손 대서 받기", GilArae, () => new NolTang()),
        10 => ("개구리", "꽁무니를 꾹 누르고 끌기", "떼면 폴짝", Sibeom.Kkeulgi, () => new NolGae()),
        34 => ("요요", "아래로 휙", "다 풀리면 위로 톡", GilArae, () => new NolYoyo()),
        35 => ("끈끈이 손", "앞으로 휙", "붙으면 당겨서 떼기", GilWi, () => new NolKkeun()),
        36 => ("태엽 병아리", "태엽을 돌돌", "놓으면 걸음", Sibeom.Dolli, () => new NolTaeyeop()),
        37 => ("뒤로차", "꾹 누르고 뒤로", "놓으면 앞으로", Sibeom.Kkeulgi, () => new NolCha()),
        38 => ("딱딱이", "위아래로 까딱까딱", "소리에 맞춰", WiArae, () => new NolTtak()),
        39 => ("중심 독수리", "손끝을 살살 옮기기", "손끝에 오래 세우기", Sibeom.Jwau, () => new NolDok()),
        47 => ("변신 로봇", "꼼지락대는 쪽으로 밀기", "딱 붙으면 다음", Sabang, () => new NolRobo(false)),
        48 => ("변신 로봇", "꼼지락대는 쪽으로 밀기", "딱 붙으면 다음", Sabang, () => new NolRobo(true)),
        _ => ("물 고리 게임기", "단추를 꾹", "기울여서 막대에 걸기", Sibeom.Jwau2, () => new NolMul()),
    };
    public static readonly System.Func<float, Vector3> WiArae = u => new Vector3(0, 44 * Mathf.Sin(u * 12.566f), 0);

    // 가운데서 위, 오른쪽, 아래, 왼쪽으로 한 번씩
    public static readonly System.Func<float, Vector3> Sabang = u => { float x = u * 4; int i = Mathf.Min(3, (int)x); x -= i; float k = 48 * S(x < .5f ? x * 2.4f : (1 - x) * 2.4f); return i switch { 0 => new Vector3(0, k, 0), 1 => new Vector3(k, 0, 0), 2 => new Vector3(0, -k, 0), _ => new Vector3(-k, 0, 0) }; };

    // ── 물건 모양 ── at은 조각 자리. col을 주면 하얗게 구운 조각에 색을 입힘
    static readonly Dictionary<int, (Mesh g, Material[] m)> moyang = new Dictionary<int, (Mesh, Material[])>();
    public static Mesh Moyang(int k, out Material[] m)
    {
        if (moyang.TryGetValue(k, out var o) && o.g) { m = o.m; return o.g; }
        var l = new List<(string n, Matrix4x4 at, Color32? c)>(); void A(string n, float x = 0, float y = 0, float z = 0, Quaternion? r = null, Color32? c = null, float s = 1, float t = 0) => l.Add((n, Matrix4x4.TRS(new Vector3(x, y, z), r ?? Quaternion.identity, t > 0 ? new Vector3(s * t, s, s * t) : Vector3.one * s), c));
        Jorip_(k, A); var ci = new List<CombineInstance>(); var ms = new List<Material>(); foreach (var q in l) { if (q.n == "jul") { ci.Add(new CombineInstance { mesh = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx"), transform = q.at }); ms.Add(St.Plain(q.c.Value, .3f)); continue; } var g = St.Chu(q.n, out var mt); if (!g) continue; if (q.c is Color32 c) mt = Saek(mt, c); ci.Add(new CombineInstance { mesh = g, transform = q.at }); ms.Add(mt); }
        var x = new Mesh { name = "모양 " + k, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; x.CombineMeshes(ci.ToArray(), false, true); x.RecalculateBounds(); moyang[k] = (x, m = ms.ToArray()); return x;
    }
    static readonly Dictionary<(Material, Color32), Material> saek = new Dictionary<(Material, Color32), Material>();
    public static Material Saek(Material m, Color32 c) { if (!saek.TryGetValue((m, c), out var q) || !q) { saek[(m, c)] = q = new Material(m); q.SetColor("_BaseColor", c); } return q; }
    public const float ChaKi = .70f;      // 뽑기 알에 드는 크기. 길이 38mm
    delegate void Neo(string n, float x = 0, float y = 0, float z = 0, Quaternion? r = null, Color32? c = null, float s = 1, float t = 0);
    static void Jorip_(int k, Neo A)
    {
        // 줄 토막. "jul"은 유니티에 든 통이라 높이가 2
        void Jul(Vector3 a, Vector3 b, float r, Color32 c) => A("jul", (a.x + b.x) / 2, (a.y + b.y) / 2, (a.z + b.z) / 2, Quaternion.FromToRotation(Vector3.up, b - a), c, (b - a).magnitude / 2, r / (b - a).magnitude * 4);
        Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        switch (k)
        {
            case 8: A("ttb0"); break;
            case 10: A("gga0"); A("ggt", 0, .0017f, .0142f, c: new Color32(108, 200, 26, 255)); break;
            case 34: A("yo0"); break;
            case 35: A("kks0"); A("kkg", 0, .001f, -.022f); Jul(V(0, .002f, -.001f), V(0, .002f, -.023f), .0009f, new Color32(96, 214, 70, 255)); break;
            case 36: A("tbm", 0, .0065f); A("tbf0", .0092f, .0065f); A("tbf1", -.0092f, .0065f); A("tbk", .0162f, .0141f, .003f); break;
            case 37: { const float s = ChaKi; A("tca0", 0, .0065f * s, s: s); foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) A("tcw", i * .0119f * s, .0065f * s, j * .0145f * s, s: s); break; }
            case 38: A("tkh"); foreach (int i in new[] { -1, 1 }) { A(i < 0 ? "tkb0" : "tkb1", i * .0174f, -.052f); Jul(V(i * .0035f, 0, 0), V(i * .0174f, -.0535f, 0), .0008f, new Color32(236, 232, 220, 255)); } break;
            case 39: A("dsm"); break;
            default: A("mgo"); A("mgb", .022f, -.054f, -.0015f); A("mgr", 0, -.006f, .0092f, c: new Color32(240, 90, 160, 255)); A("mgr", .001f, -.0035f, .0090f, c: new Color32(250, 210, 40, 255)); A("mgr", -.019f, -.020f, .0092f, c: new Color32(70, 190, 90, 255)); break;
        }
    }
}
