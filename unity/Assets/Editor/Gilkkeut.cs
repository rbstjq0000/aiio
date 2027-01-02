using System; using System.Collections.Generic; using System.Linq; using System.Text; using UnityEngine.Rendering; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine;
// 길 끝. 바깥 장면마다 가는 곳을 진짜로 세움(단지 정문, 문방구, 놀이터 입구…). 장면은 다시 안 짜고 그 위에 얹기만 함. ./shot.sh gilkkeut 폴더
public static partial class Gilkkeut
{
    const int Mak = 4;      // 몸만 막고 카메라는 지나가는 켜. 맵 끝에 섰을 때 카메라가 등에 붙지 않게
    static readonly string[] All = { "Super", "Mun", "Nol", "Dan", "Un", "Geori" };
    public static void Run()
    {
        int code = 0; try
        {
            var o = Shot.Arg("out", "-"); var only = Shot.Arg("only", "all"); foreach (var n in only == "all" ? All : only.Split(',')) { var sc = EditorSceneManager.OpenScene($"Assets/Scenes/{n}.unity"); Set(n); EditorSceneManager.SaveScene(sc); Debug.Log("[Build] 길끝 " + n); if (o != "-") Sajin(n, o); }
            AssetDatabase.SaveAssets();
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }
    // 가는 자리마다 서서 본 사진
    static void Sajin(string n, string o)
    {
        System.IO.Directory.CreateDirectory(o); foreach (var f in UnityEngine.Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) { f.Bind(); f.Pose(1.2f, 0); } var c = new GameObject("눈").AddComponent<Camera>(); var ex = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(c); ex.renderPostProcessing = true; c.fieldOfView = 50; c.nearClipPlane = .1f; c.farClipPlane = 400; int i = 0; for (int k = 0; k < 3; k++) Jjik(c, $"{o}/_.png", 96, 54);
        foreach (var r in UnityEngine.Object.FindObjectsByType<Road>(FindObjectsSortMode.None).OrderBy(q => q.scene)) { if (!r.walk) continue; var d = r.walk.position - r.transform.position; d.y = 0; d.Normalize(); foreach (var (b, h, t) in new[] { (4.2f, 2.2f, "가까이"), (11f, 2.4f, "멀리") }) { c.transform.SetPositionAndRotation(r.transform.position - d * b + Vector3.up * h, Quaternion.LookRotation(d + Vector3.down * .03f)); Jjik(c, $"{o}/{n}_{++i}_{r.scene}_{t}.png", 960, 540); } }
        c.orthographic = true; c.orthographicSize = 34; ex.renderPostProcessing = false; c.transform.SetPositionAndRotation(new Vector3(0, 60, 0), Quaternion.Euler(90, 180, 0)); c.farClipPlane = 100; Jjik(c, $"{o}/{n}_위.png", 1280, 720); UnityEngine.Object.DestroyImmediate(c.gameObject);
    }

    // ── 도구 ── 자리는 유니티 자리. 묶음 안 자리는 그 장소 장면에서의 자리 그대로라, 옮기고 돌리기만 하면 됨
    static Transform root, old_; static GameObject mak;
    static Transform Mu(string n) { var t = new GameObject(n).transform; t.SetParent(root, false); return t; }
    static void Dugi(Transform t, float x, float z, float yaw) => t.SetPositionAndRotation(new Vector3(x, 0, z), Quaternion.Euler(0, yaw, 0));
    static GameObject Put(Transform t, string n, float x = 0, float z = 0, float yaw = 0, float s = 1) { var o = BuildSuper.Place(n, new Vector3(x, 0, z), yaw, 0, t); o.transform.localScale = Vector3.one * s; return Gabyeop(o); }
    // 빛은 구운 것 대신 둘레 빛을 받음. 한 덩어리로 묶지 않아서 파일이 안 커짐
    static GameObject Gabyeop(GameObject o) { foreach (var r in o.GetComponentsInChildren<Renderer>()) { GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); r.lightProbeUsage = LightProbeUsage.BlendProbes; if (r is MeshRenderer m) m.receiveGI = ReceiveGI.LightProbes; } return o; }
    static void Puts(Transform t, params string[] ns) { foreach (var n in ns) Put(t, n); }

    // 모델에서 한 조각만 떼어 냄. 자리는 블렌더 자리(x, y, z)로 고름
    static readonly Dictionary<string, Mesh> jo = new Dictionary<string, Mesh>();
    static GameObject Jogak(Transform t, string n, string name, Func<Vector3, bool> want, float x = 0, float z = 0, float yaw = 0, Vector3 pivot = default, (float a, float b)[] gumeong = null, Func<Vector3, bool> gumeongE = null)
    {
        var src = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Art/{n}/{n}.fbx"); var f = src.GetComponentInChildren<MeshFilter>(); string p = $"Assets/Art/gil/{n}_{name}.asset"; if (!jo.TryGetValue(p, out var mesh) || !mesh)
        {
            var o0 = BuildSuper.Place(n, Vector3.zero, 0, 0, null); var tr = o0.GetComponentInChildren<MeshFilter>().transform.localToWorldMatrix; UnityEngine.Object.DestroyImmediate(o0); using var arr = MeshUtility.AcquireReadOnlyMeshData(f.sharedMesh); var d = arr[0]; int N = d.vertexCount; var v = new Unity.Collections.NativeArray<Vector3>(N, Unity.Collections.Allocator.Temp); var nn = new Unity.Collections.NativeArray<Vector3>(N, Unity.Collections.Allocator.Temp); var tt = new Unity.Collections.NativeArray<Vector4>(N, Unity.Collections.Allocator.Temp); var uv = new Unity.Collections.NativeArray<Vector2>(N, Unity.Collections.Allocator.Temp); d.GetVertices(v); d.GetNormals(nn); if (d.HasVertexAttribute(VertexAttribute.Tangent)) d.GetTangents(tt); d.GetUVs(0, uv);
            var V = new List<Vector3>(); var Nn = new List<Vector3>(); var T = new List<Vector4>(); var U = new List<Vector2>(); var F = new List<int>(); var map = new Dictionary<int, int>(); for (int s = 0; s < d.subMeshCount; s++) { var ix = new Unity.Collections.NativeArray<int>(d.GetSubMesh(s).indexCount, Unity.Collections.Allocator.Temp); d.GetIndices(ix, s); for (int i = 0; i + 2 < ix.Length; i += 3) { var c = tr.MultiplyPoint3x4((v[ix[i]] + v[ix[i + 1]] + v[ix[i + 2]]) / 3); var bc = new Vector3(-c.x, -c.z, c.y); if (!want(bc)) continue;
                // 길게 이어진 난간 같은 것은 구멍 자리에서 세모를 잘라 냄
                if (gumeong != null && gumeongE(bc))
                {
                    (Vector3 p, Vector3 n, Vector4 t, Vector2 u) Pt(int q) { var tv = tr.MultiplyVector(tt[q]).normalized; return (tr.MultiplyPoint3x4(v[q]), tr.MultiplyVector(nn[q]).normalized, new Vector4(tv.x, tv.y, tv.z, tt[q].w), uv[q]); }
                    var po = new List<List<(Vector3 p, Vector3 n, Vector4 t, Vector2 u)>> { new List<(Vector3, Vector3, Vector4, Vector2)> { Pt(ix[i]), Pt(ix[i + 1]), Pt(ix[i + 2]) } };
                    List<(Vector3 p, Vector3 n, Vector4 t, Vector2 u)> Ban(List<(Vector3 p, Vector3 n, Vector4 t, Vector2 u)> g_, float at, int sd) { var o_ = new List<(Vector3 p, Vector3 n, Vector4 t, Vector2 u)>(); for (int k = 0; k < g_.Count; k++) { var a = g_[k]; var b = g_[(k + 1) % g_.Count]; float da = (-a.p.x - at) * sd, db = (-b.p.x - at) * sd; if (da >= 0) o_.Add(a); if (da * db < 0) { float e = da / (da - db); o_.Add((Vector3.Lerp(a.p, b.p, e), Vector3.Lerp(a.n, b.n, e).normalized, Vector4.Lerp(a.t, b.t, e), Vector2.Lerp(a.u, b.u, e))); } } return o_; }
                    foreach (var (ga, gb) in gumeong) { var nx = new List<List<(Vector3 p, Vector3 n, Vector4 t, Vector2 u)>>(); foreach (var g_ in po) foreach (var h_ in new[] { Ban(g_, ga, -1), Ban(g_, gb, 1) }) if (h_.Count > 2) nx.Add(h_); po = nx; }
                    foreach (var g_ in po) { int b0 = V.Count; foreach (var q in g_) { V.Add(q.p - pivot); Nn.Add(q.n); T.Add(q.t); U.Add(q.u); } for (int k = 1; k + 1 < g_.Count; k++) { F.Add(b0); F.Add(b0 + k); F.Add(b0 + k + 1); } } continue;
                }
                for (int k = 0; k < 3; k++) { int q = ix[i + k]; if (!map.TryGetValue(q, out int to)) { map[q] = to = V.Count; V.Add(tr.MultiplyPoint3x4(v[q]) - pivot); Nn.Add(tr.MultiplyVector(nn[q]).normalized); var tv = tr.MultiplyVector(tt[q]).normalized; T.Add(new Vector4(tv.x, tv.y, tv.z, tt[q].w)); U.Add(uv[q]); } F.Add(to); } } }
            if (F.Count == 0) throw new Exception("빈 조각 " + p); System.IO.Directory.CreateDirectory("Assets/Art/gil"); mesh = AssetDatabase.LoadAssetAtPath<Mesh>(p); bool fresh = !mesh; if (fresh) mesh = new Mesh(); mesh.Clear(); mesh.name = n + "_" + name; if (V.Count > 65000) mesh.indexFormat = IndexFormat.UInt32; mesh.SetVertices(V); mesh.SetNormals(Nn); mesh.SetTangents(T); mesh.SetUVs(0, U); mesh.SetTriangles(F, 0); mesh.RecalculateBounds(); MeshUtility.SetMeshCompression(mesh, V.Count > 40000 ? ModelImporterMeshCompression.Medium : ModelImporterMeshCompression.Off); mesh.UploadMeshData(false); if (fresh) AssetDatabase.CreateAsset(mesh, p); else EditorUtility.SetDirty(mesh); jo[p] = mesh; Debug.Log($"[Build] 조각 {n}_{name} 꼭짓점 {V.Count}");
        }
        var g = new GameObject(n + " " + name); g.transform.SetParent(t, false); g.transform.localPosition = new Vector3(x, 0, z); g.transform.localRotation = Quaternion.Euler(0, yaw, 0); g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterial = BuildSuper.Mat(n); return Gabyeop(g);
    }
    static Material Saek(string n, string hex, float s = .1f) => BuildSuper.Simple("Assets/Settings/" + n + ".mat", BuildSuper.Hex(hex), s);
    // 보도블록이랑 아스팔트는 상가 앞 것을 이어 깖. 그림이 끊기지 않게 자리로 무늬를 맞춤
    static Material Muni(string n, string src) { var m = Saek(n, "#ffffff", .08f); m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/{src}/{src}_C.jpg")); var nm = BuildSuper.Mat(src).GetTexture("_BumpMap"); if (nm) { m.SetTexture("_BumpMap", nm); m.EnableKeyword("_NORMALMAP"); } EditorUtility.SetDirty(m); return m; }
    static void Pan(string n, float x0, float x1, float z0, float z1, float top, Material m)
    {
        if (m.name is "GilBodo" or "GilDol" or "GilSem" or "GilUn")
        {
            // 그림이 되풀이되지 않는 재질이라 그림 한 장 크기로 잘라서 깖
            bool gil = m.name == "GilDol", sem = m.name == "GilSem", z_ = z1 - z0 > x1 - x0; float L = m.name == "GilUn" ? 999 : gil ? 34 : sem ? 8 : 17, W = m.name == "GilUn" ? 999 : sem ? 4.2f : gil ? (z_ ? x1 - x0 : z1 - z0) : 3, l0 = z_ ? z0 : x0, l1 = z_ ? z1 : x1, w0 = z_ ? x0 : z0, w1 = z_ ? x1 : z1; var V = new List<Vector3>(); var U = new List<Vector2>(); var F = new List<int>();
            for (float a = l0; a < l1 - .01f; a += L) for (float b = w0; b < w1 - .01f; b += W) { float a1 = Mathf.Min(a + L, l1), b1 = Mathf.Min(b + W, w1); int k = V.Count; void C(float u, float v) { V.Add(z_ ? new Vector3(v, top, u) : new Vector3(u, top, v)); U.Add(new Vector2(.002f + .996f * (u - a) / Mathf.Min(L, L > 900 ? l1 - l0 : L), .004f + .992f * (v - b) / (W > 900 ? w1 - w0 : W))); } C(a, b); C(a, b1); C(a1, b1); C(a1, b); F.AddRange(z_ ? new[] { k, k + 2, k + 1, k, k + 3, k + 2 } : new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
            var me = new Mesh { name = n }; me.SetVertices(V); me.SetUVs(0, U); me.SetNormals(V.ConvertAll(_ => Vector3.up)); me.SetTriangles(F, 0); me.RecalculateTangents(); me.RecalculateBounds();
            var o = new GameObject(n); o.transform.SetParent(root, false); o.AddComponent<MeshFilter>().sharedMesh = me; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; Gabyeop(o); return;
        }
        Pan_(n, x0, x1, z0, z1, top, m);
    }
    static void Pan_(string n, float x0, float x1, float z0, float z1, float top, Material m) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); q.name = n; q.transform.SetParent(root, false); q.transform.position = new Vector3((x0 + x1) / 2, top - .05f, (z0 + z1) / 2); q.transform.localScale = new Vector3(x1 - x0, .1f, z1 - z0); q.GetComponent<Renderer>().sharedMaterial = m; UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); Gabyeop(q); }
    static Material Bodo => Muni("GilBodo", "sgG0"); static Material Dol => Muni("GilDol", "sgRd"); static Material Sem => Muni("GilSem", "cemA"); static Material Un_ => Muni("GilUn", "unG");
    // 길이 끝나는 데를 막아선 동. 찻길이 허허벌판으로 안 빠지게
    static void Makdong(float x, float z, float yaw) { Put(root, "danC", x, z, yaw); } static Material Hin => Saek("GilHin", "#dcd8cc", .15f);
    // 횡단보도. alongX면 x 쪽으로 건넘
    static void Hoeng(float x0, float x1, float z0, float z1, float top, bool alongX) { if (alongX) for (float z = z0; z + .45f <= z1; z += .9f) Pan("횡단보도", x0, x1, z, z + .45f, top, Hin); else for (float x = x0; x + .45f <= x1; x += .9f) Pan("횡단보도", x, x + .45f, z0, z1, top, Hin); }
    static void Beok(float x0, float x1, float z0, float z1, float h, bool cam) { var g = cam ? root.gameObject : mak; var c = g.AddComponent<BoxCollider>(); c.center = new Vector3((x0 + x1) / 2, h / 2, (z0 + z1) / 2); c.size = new Vector3(x1 - x0, h, z1 - z0); }
    // 세운 건물에 카메라가 안 들어가게
    static void Makgi(GameObject o) { var b = o.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); Beok(b.min.x, b.max.x, b.min.z, b.max.z, b.max.y, true); }
    // 원래 있던 맵 끝 벽을 떼어 냄(자리가 맞는 것만)
    static void Tteo(Func<Bounds, bool> want, int n) { int k = 0; foreach (var c in GameObject.Find("막힌 데").GetComponents<BoxCollider>()) { var b = new Bounds(c.transform.TransformPoint(c.center), c.size); if (want(b)) { c.enabled = false; k++; } } if (k != n) throw new Exception($"맵 끝 벽 {k}개 뗌. {n}개여야 함"); }
    static bool Ga(float a, float b) => Mathf.Abs(a - b) < .12f;
    static void Ppae(string n, Func<Bounds, bool> want) { foreach (var t in old_.Cast<Transform>().Where(t => t.name == n).ToArray()) { var rs = t.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); if (want(b)) UnityEngine.Object.DestroyImmediate(t.gameObject); } }
    static void Gil(string scene, float x, float z, float gx, float gz, string word, float near = 1.6f) { foreach (var r in UnityEngine.Object.FindObjectsByType<Road>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (r.scene == scene) { r.transform.position = new Vector3(x, r.transform.position.y, z); r.word = word; r.near = near; if (!r.walk) { r.walk = new GameObject("나갈 자리").transform; r.walk.SetParent(r.transform); } r.walk.position = new Vector3(gx, r.transform.position.y, gz); EditorUtility.SetDirty(r); return; } throw new Exception("길목 없음 " + scene); }

    // ── 묶음 ──
    static Transform Mungu(float x, float z, float yaw, bool yeop = true) { var t = Mu("문방구"); Puts(t, "munA", "munB", "mun_sign", "mun_in", "mun_out", "mun_glass"); if (yeop) Puts(t, "munL", "munR"); Dugi(t, x, z, yaw); foreach (Transform q in t) if (q.name is "munB" or "munL" or "munR") Makgi(q.gameObject); return t; }
    static Transform Sangga(float x, float z, float yaw) { var t = Mu("은하상가"); Puts(t, "sgA", "sgF", "sgS", "sgI", "sgV", "sgT", "sgP", "sgW", "sgQ", "stand", "shelf", "cemA", "cemB", "cemD", "cemE", "sgG0", "sgG1"); Dugi(t, x, z, yaw); Makgi(t.Find("sgF").gameObject); return t; }
    static Transform Norito(float x, float z, float yaw) { var t = Mu("은하 놀이터"); Puts(t, "nolG", "nolA", "nolB", "nolE"); Put(t, "jgl", -2.25f, -6.6f); foreach (float g in new[] { -.925f, .925f }) Put(t, "geune", 7 - g, -5.6f).transform.localPosition += Vector3.up * 2.27f; foreach (var (a, b, r, s) in new[] { (10.6f, -8.2f, 20f, 1.1f), (-10.9f, -4.4f, 200f, 1f), (-2.2f, -11.9f, 40f, 1.2f) }) Put(t, "mtree", a, b, r, s); Dugi(t, x, z, yaw); return t; }
    // 단지 정문. 가운데가 (0, 0)이고 +z 쪽이 밖. 폭은 6.6미터. 이름판은 밖을 봄
    static bool Gidung(Vector3 c, float y) => c.x > 20.05f && c.x < 21.2f && Mathf.Abs(c.y - y) < .62f && c.z < 3; static bool Ireum(Vector3 c) => c.x > 19.9f && c.x < 20.16f && Mathf.Abs(c.y + 4.2f) < .4f;
    static Transform Jeongmun(float x, float z, float yaw)
    {
        var t = Mu("은하아파트 정문"); var a = new Vector3(-20.6f, 0, 4.2f); Jogak(t, "danD", "기둥", c => Gidung(c, -4.2f) && c.x < 21.2f || Ireum(c), 3.3f, 0, -90, a); Jogak(t, "danD", "기둥", c => true, -3.3f, 0, -90, a);
        Jogak(t, "danE", "경비실", c => c.x > 12.9f && c.x < 16.9f && c.y < -15.5f && c.y > -18.4f, -4.9f, -2.6f, 0, new Vector3(-15.4f, 0, 16.9f)); Dugi(t, x, z, yaw); return t;
    }
    static void Damjang(Transform t, float x, float z, float yaw, int n) { for (int i = 0; i < n; i++) Jogak(t, "danD", "담", c => c.x > 20.4f && c.x < 20.8f && c.y < -14.6f && c.y > -20.45f && c.z < 1.6f, x + i * 5.8f * Mathf.Cos(yaw * Mathf.Deg2Rad), z - i * 5.8f * Mathf.Sin(yaw * Mathf.Deg2Rad), yaw + 90, new Vector3(-20.6f, 0, 17.5f)); }
    static Transform Dong(float x, float z, float yaw) { var t = Mu("103동"); Puts(t, "danA", "danB", "danG0", "danG1"); Jogak(t, "danD", "동글씨", c => Mathf.Abs(c.x) < 18.3f && c.y > -5.5f && c.y < 9 && c.z > 6); Jogak(t, "danF", "앞풀", c => c.y > -3); Dugi(t, x, z, yaw); Makgi(t.Find("danB").gameObject); return t; }
    static Transform Jiha(float x, float z, float yaw) { var t = Mu("지하철역"); Jogak(t, "geoT", "역", c => c.x > 13.2f && c.x < 16.6f && c.y > -23.7f && c.y < -17.4f && (c.y < -18.2f || c.x > 13.5f), 0, 0, 0, new Vector3(-14.9f, 0, 20.5f)); { var q = Jogak(t, "geoL", "역이름", c => c.x > 13.4f && c.x < 16.4f && c.y > -18.4f && c.y < -17.4f && c.z < 3.2f, 0, 0, 0, new Vector3(-14.9f, 0, 20.5f)); q.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Settings/GeoL.mat"); q.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off; } {
            // 땅에 구멍을 못 내니 내려가는 계단은 바닥에 그림으로 깖
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "계단 그림"; UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); q.transform.SetParent(t, false); q.transform.localPosition = new Vector3(0, .035f, .1f); q.transform.localRotation = Quaternion.Euler(90, 0, 0); q.transform.localScale = new Vector3(2.34f, 4.9f, 1); var gm = AssetDatabase.LoadAssetAtPath<Material>("Assets/Settings/GilGyedan.mat"); if (!gm) { gm = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(gm, "Assets/Settings/GilGyedan.mat"); } gm.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Settings/GilGyedan.png")); gm.SetColor("_BaseColor", new Color(.8f, .8f, .8f)); q.GetComponent<Renderer>().sharedMaterial = gm; q.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        } Dugi(t, x, z, yaw); return t; }

    // ── 장면마다 ──
    internal static void Set(string n)
    {
        old_ = GameObject.Find("골목").transform; var was = GameObject.Find("길끝"); if (was) UnityEngine.Object.DestroyImmediate(was); root = new GameObject("길끝").transform; mak = new GameObject("맵 끝") { layer = Mak }; mak.transform.SetParent(root, false); foreach (var c in GameObject.Find("막힌 데").GetComponents<BoxCollider>()) c.enabled = true;      // 뗀 벽은 꺼 두기만 해서 다시 돌려도 됨
        switch (n) { case "Super": Super(); break; case "Mun": Mun(); break; case "Nol": Nol(); break; case "Dan": Dan(); break; case "Un": Un(); break; case "Geori": break; }
        // 울타리나 안 보이는 벽은 몸만 막음
        foreach (var c in GameObject.Find("막힌 데").GetComponents<BoxCollider>().Where(q => q.enabled).ToArray()) { var b = new Bounds(c.transform.TransformPoint(c.center), c.size); bool ka = n switch { "Super" => b.center.z > 14 && b.size.x > 20, "Mun" => b.center.z > 11.7f && b.size.x > 20, "Nol" => b.size.y == 3 && (b.size.x > 20 || b.size.z > 20), "Dan" => b.size.y == 3 && (b.size.x < 1.2f || b.size.z < 3 && b.size.x > 40), "Un" => b.size.y == 3 && (b.size.x > 40 || b.size.z > 30), "Geori" => b.size.y == 3 && b.size.x > 30, _ => false }; if (!ka || b.size.y > 10) continue; Beok(b.min.x, b.max.x, b.min.z, b.max.z, b.max.y, false); c.enabled = false; }
    }
    static void Super()
    {
        // 동쪽 끝은 단지 정문, 서쪽 끝은 문방구
        Tteo(b => (Ga(b.center.x, 12) || Ga(b.center.x, -11.9f)) && b.size.z > 10, 2); foreach (int s in new[] { -1, 1 }) { Beok(s * 17.6f - .2f, s * 17.6f + .2f, -2, 16, 5, false); Beok(Mathf.Min(s * 16, s * 18), Mathf.Max(s * 16, s * 18), -3, .3f, 3, false); }
        Ppae("mtree", b => b.center.x > 10 && b.center.x < 25 && b.center.z < 9 || b.center.x < -11 && b.center.z < 9); Ppae("107동", b => true);
        foreach (int s in new[] { -1, 1 }) { Put(root, s > 0 ? "cemA" : "cemB", s * 13); Put(root, s > 0 ? "sgG0" : "sgG1", s * 17); }
        Jeongmun(20.6f, 3.9f, -90); Dong(50, -2.4f, 0); Pan("단지 길", 21, 75, 1.9f, 7, .012f, Dol); Ppae("먼 길", b => true); Ppae("옆 땅", b => true); Pan("찻길", 17, 80, 7, 14.8f, -.145f, Dol); Pan("찻길", -80, -17, 7, 14.8f, -.145f, Dol); Pan_("옆 땅", 16, 152, -13, 7.1f, -.03f, Saek("SgSide", "#a39a8c")); Pan_("옆 땅", -152, -16, -13, 7.1f, -.03f, Saek("SgSide", "#a39a8c")); Makdong(84, 10, -90); Makdong(-84, 10, 90); Makdong(30, -34, 0); Makdong(-34, -34, 0); var d = Mu("담"); Damjang(d, 23.6f, 7.4f, 0, 7);
        foreach (var (c, x, a) in new[] { ("dcar1", 33f, 88f), ("dcar0", 40f, 92f), ("dcar2", 47f, 91f) }) Put(root, c, x, 5.6f, a); Put(root, "mtree", 26, -4.5f, 40, 1.05f); Put(root, "mtree", 30, 9.2f, 200, 1.1f);
        Mungu(-21.4f, 3.4f, 90, false); Pan("보도", -21.6f, -17, -8, 7, -.012f, Bodo); { var t = Mu("옆집"); Puts(t, "munL"); Dugi(t, -21.4f, 3.4f, 90); Makgi(t.gameObject); }
        Gil("Dan", 16.2f, 4.0f, 18.6f, 3.9f, "은하아파트로 이동하기", 2.2f); Gil("Mun", -16.0f, 3.6f, -18.4f, 3.4f, "새싹문구로 이동하기", 2.2f);
    }
    static void Mun()
    {
        Tteo(b => Ga(Mathf.Abs(b.center.x), 14) && b.size.z > 10, 2); foreach (int s in new[] { -1, 1 }) { Beok(s * 15.6f - .2f, s * 15.6f + .2f, -4, 13, 5, false); Beok(Mathf.Min(s * 12, s * 16), Mathf.Max(s * 12, s * 16), -4, -.2f, 3, false); }
        foreach (var t in old_.Cast<Transform>().Where(t => t.name == "먼 건물").ToArray()) { var b = t.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); if (b.size.x > 60) t.position += new Vector3(b.center.x > 0 ? 44.5f - b.min.x : -44.5f - b.max.x, 0, 0); }
        Ppae("mtree", b => Mathf.Abs(b.center.x) > 11); foreach (var c in GameObject.Find("기둥").GetComponents<CapsuleCollider>()) if (Mathf.Abs(c.center.x) > 11) UnityEngine.Object.DestroyImmediate(c); Ppae("먼 길", b => true); Ppae("먼 보도", b => true); Pan("찻길", 15, 80, 4.4f, 11.2f, -.145f, Dol); Pan("찻길", -80, -15, 4.4f, 11.2f, -.145f, Dol); Makdong(84, 8, -90); Makdong(-84, 8, 90);
        Norito(-29, -10.9f, 90); Pan("보도", -17.2f, -15, -26, 4.4f, .0f, Bodo); Sangga(23.5f, -12.4f, -75); Pan("보도", 15, 40, -30, 4.4f, -.02f, Bodo); Pan("보도", -80, -17.2f, 3.6f, 4.4f, -.01f, Bodo); Put(root, "mtree", 19.5f, 3.2f, 120, .9f); Put(root, "mtree", -45.5f, 2, 20, 1.1f); Put(root, "mtree", -46, -8, 200, 1.2f);
        Gil("Nol", -13.9f, 2.2f, -16.4f, 2.0f, "은하 놀이터로 이동하기", 2); Gil("Super", 13.9f, 2.2f, 16.6f, 1.6f, "은하상가로 이동하기", 2);
    }
    static void Nol()
    {
        Tteo(b => Ga(b.center.z, 10.35f) && b.size.x > 20, 1); Beok(-14, 14, 14.0f, 14.4f, 3, false); foreach (int s in new[] { -1, 1 }) Beok(s * 13.5f - .5f, s * 13.5f + .5f, 10, 14.4f, 3, false);
        Ppae("nolD", b => true); Ppae("앞길", b => true); Pan("보도", -40, 40, 12, 14.2f, .02f, Bodo); Pan("찻길", -90, 90, 14.2f, 22f, -.04f, Dol); Pan("건너 보도", -40, 40, 22f, 24.8f, .02f, Bodo); Hoeng(-13.6f, -9.7f, 14.7f, 21.5f, -.03f, false); Hoeng(9.8f, 13.7f, 14.7f, 21.5f, -.03f, false);
        Mungu(-11.6f, 24.6f, 180); { var t = Mu("옆 가게"); Jogak(t, "nolD", "왼쪽", c => c.x > 21, 0, 0); Jogak(t, "nolD", "오른쪽", c => c.x < -29, 0, 0); t.position = new Vector3(0, 0, 10.7f); }
        Jeongmun(11.7f, 24.4f, 180); Dong(17.4f, 54.6f, -90); Pan("단지 길", 7.5f, 14, 24.8f, 80, .0f, Dol); Makdong(6, 86, 180); { var t = Mu("담"); Damjang(t, 18.4f, 24.4f, 0, 3); Damjang(t, 5.2f, 24.4f, 0, 1); } Put(root, "mtree", 4.4f, 27.6f, 80, 1); Put(root, "mtree", 27, 27.6f, 180, 1.1f); Put(root, "dcar0", 10, 33, 2);
        Gil("Mun", -11.6f, 13.0f, -11.6f, 15.6f, "새싹문구로 이동하기", 1.9f); Gil("Dan", 11.7f, 13.0f, 11.7f, 15.6f, "은하아파트로 이동하기", 1.9f);
    }
    static void Dan()
    {
        // 정문을 나서면 바로 길 건너가 상가, 오른쪽 길 건너가 놀이터, 왼쪽 끝이 지하철역
        Tteo(b => Ga(b.center.x, -21.05f) && b.size.z > 9 && b.size.z < 11, 1); Beok(-23.0f, -22.7f, -9, 28, 3, false); Beok(-23, -20, 27, 27.4f, 3, false); Beok(-23, -20, -7.3f, -6.9f, 3, false); Beok(-20.8f, -20.3f, -8, 0, 3, false); Beok(-20.8f, -20.3f, 20.8f, 28, 3, false);
        Ppae("길 건너 상가", b => true); Ppae("mtree", b => b.center.x < -20.5f); foreach (float z in new[] { -3.2f, -9.0f }) { var t = Mu("담"); Damjang(t, -20.6f, z, 90, 1); } { var t = Mu("담"); Damjang(t, -20.6f, 23.6f, 90, 2); }
        Sangga(-37.6f, 4, 90); Norito(-43, 37, 90); Pan("건너 보도", -37.6f, -30.2f, -60, -12, -.01f, Bodo); Pan("건너 보도", -31.2f, -30.2f, -12.2f, 70, -.01f, Bodo); Hoeng(-29.9f, -22.9f, 6.9f, 11.0f, .0f, true); Hoeng(-29.9f, -22.9f, 21.6f, 25.6f, .0f, true); { var t = Mu("옆 가게"); Jogak(t, "nolD", "왼쪽", c => c.x > 21, 0, 0); t.SetPositionAndRotation(new Vector3(-23.7f, 0, 8), Quaternion.Euler(0, -90, 0)); }
        Ppae("먼 땅", b => true); Ppae("앞길 보도", b => true); { const float x0 = -23.05f, x1 = -20.55f, z0 = -11.6f, z1 = -6.4f; var far = Saek("FarDay", "#8c8778"); Pan("먼 땅", -150, x0, -150, 150, -.05f, far); Pan("먼 땅", x1, 150, -150, 150, -.05f, far); Pan("먼 땅", x0, x1, -150, z0, -.05f, far); Pan("먼 땅", x0, x1, z1, 150, -.05f, far); Pan("앞길 보도", -22.8f, -20.8f, -70, z0, .0f, Bodo); Pan("앞길 보도", -22.8f, -20.8f, z1, 70, .0f, Bodo); } Ppae("앞길", b => true); Ppae("가운뎃줄", b => true); Pan("찻길", -30.2f, -22.8f, -75, 75, -.02f, Dol); Makdong(-24, 80, 180); Makdong(-24, -80, 0);
        Jiha(-21.8f, -9.0f, 180); Put(root, "mtree", -31.6f, 20.4f, 30, 1); Put(root, "mtree", -19.2f, 25, 170, 1);
        Gil("Super", -21.7f, 9.0f, -24.2f, 9.0f, "은하상가로 이동하기", 1.9f); Gil("Nol", -21.7f, 23.4f, -24.2f, 23.6f, "은하 놀이터로 이동하기", 1.9f); Gil("Geori", -21.7f, -5.4f, -21.8f, -7.4f, "지하철 타고 큰길로 이동하기", 1.9f);
    }
    static void Un()
    {
        foreach (var t in old_.Cast<Transform>().Where(t => t.name == "먼 건물").ToArray()) { var b = t.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); if (b.size.x > 60) t.position += new Vector3(b.center.x > 0 ? -9 - b.min.x : -36 - b.max.x, 0, 0); }
        Mungu(-22.2f, 27.4f, 180); Hoeng(-24.4f, -20, 19.9f, 26.6f, .0f, false); Pan("건너 보도", -110, 110, 26.7f, 28, .02f, Bodo); Ppae("앞길", b => true); Ppae("가운뎃줄", b => true); Pan("찻길", -90, 90, 19.7f, 26.7f, -.012f, Dol); Makdong(94, 22, -90); Makdong(-94, 22, 90);
        Gil("Mun", -22.2f, 15.0f, -22.2f, 17.4f, "새싹문구로 이동하기", 1.9f);
    }

    static void Jjik(Camera c, string p, int w = 1600, int h = 900) { var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); c.targetTexture = rt; c.Render(); RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); System.IO.File.WriteAllBytes(p, t.EncodeToPNG()); RenderTexture.active = null; c.targetTexture = null; UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(t); }

    // 얼음땡 놀이터(이야기에서도 씀). 프리팹 위에 얹음
    public static void Eol()
    {
        const string p = "Assets/Resources/Eol/Nori.prefab"; var o = Shot.Arg("out", "Logs"); System.IO.Directory.CreateDirectory(o); EditorSceneManager.OpenScene("Assets/Scenes/Nol.unity"); foreach (var g in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) if (g.name is "골목" or "길끝") g.SetActive(false);
        // 길 건너에 진짜 은하상가. 빌라는 그 옆으로
        { var k = PrefabUtility.LoadPrefabContents(p); foreach (var t in k.GetComponentsInChildren<Transform>(true).Where(t => t.name is "nolD" or "길끝").ToArray()) if (t) UnityEngine.Object.DestroyImmediate(t.gameObject); root = new GameObject("길끝").transform; root.SetParent(k.transform, false); mak = root.gameObject; Sangga(42, -13, -90); { var t = Mu("옆 가게"); Jogak(t, "nolD", "가운데", c => c.x > 2.6f); Dugi(t, 17, 2, 90); } foreach (var b in root.GetComponents<BoxCollider>()) UnityEngine.Object.DestroyImmediate(b); PrefabUtility.SaveAsPrefabAsset(k, p); PrefabUtility.UnloadPrefabContents(k); }
        var q = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(p)); var c = new GameObject("눈").AddComponent<Camera>(); UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(c).renderPostProcessing = true; c.fieldOfView = 60; c.farClipPlane = 400; for (int k = 0; k < 3; k++) Jjik(c, o + "/_.png", 96, 54);
        foreach (var (n, a, y) in new[] { ("남", new Vector3(-4.5f, 2.2f, -4), 180f), ("동", new Vector3(4, 2.2f, 0), 90f), ("서", new Vector3(-4, 2.2f, 0), 270f), ("남동", new Vector3(0, 2.2f, -3), 135f), ("북", new Vector3(0, 2.2f, 2), 0f) }) { c.transform.SetPositionAndRotation(a, Quaternion.Euler(2, y, 0)); Jjik(c, $"{o}/nori_{n}.png", 960, 540); }
        c.orthographic = true; c.orthographicSize = 34; c.transform.SetPositionAndRotation(new Vector3(0, 60, 0), Quaternion.Euler(90, 180, 0)); Jjik(c, o + "/nori_위.png", 1280, 720); EditorApplication.Exit(0);
    }
    // 위에서 본 그림이랑 모델마다 놓인 자리
    public static void Wi()
    {
        var o = Shot.Arg("out", "Logs"); System.IO.Directory.CreateDirectory(o); var s = new StringBuilder(); foreach (var n in Shot.Arg("only", "Super,Mun,Nol,Dan,Geori,Un").Split(','))
        {
            EditorSceneManager.OpenScene($"Assets/Scenes/{n}.unity"); s.AppendLine("## " + n); var w = GameObject.Find("골목"); if (w) foreach (Transform t in w.transform) { var rs = t.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); var m = t.GetComponentInChildren<MeshFilter>(); s.AppendLine($"{t.name} [{(m && m.sharedMesh ? System.IO.Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(m.sharedMesh)) : "")}] {b.min.x:0.0}~{b.max.x:0.0} , {b.min.z:0.0}~{b.max.z:0.0} 높이 {b.min.y:0.0}~{b.max.y:0.0}"); }
            var c = new GameObject("위").AddComponent<Camera>(); c.orthographic = true; c.orthographicSize = 27; c.transform.SetPositionAndRotation(new Vector3(0, 45, 0), Quaternion.Euler(90, 180, 0)); c.farClipPlane = 100; c.nearClipPlane = .1f; Jjik(c, $"{o}/{n}.png");
        }
        System.IO.File.WriteAllText(o + "/jari.txt", s.ToString()); EditorApplication.Exit(0);
    }
}
