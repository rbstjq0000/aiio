using System; using System.Collections.Generic; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.SceneManagement;
// 바깥을 하나로 이은 장면(Assets/Scenes/Maeul.unity). 상가 거리(Sangga) 동쪽에 단지랑 놀이터(Danji)를 붙임. 돌아다니는 동네에서만 씀. 이야기는 옛 장면 그대로
// ./shot.sh maeul - (앞에 GI=0이면 빛은 안 굽고 짜기만), 사진은 ./shot.sh maeul 폴더 sajin. 상가, 문방구, 단지, 놀이터 가운데 하나를 고쳤으면 hap이나 danji부터 돌리고 이것, 그다음 buditchim - Maeul,MaeulGi, nun -
// 상가가 제자리(0, 0)고 단지는 ChDan.DanJa만큼 옮겨 앉음. 사이 찻길은 단지 앞길 그대로고, 상가 앞 찻길이 거기 와서 닿음
public static partial class Gilkkeut
{
    const string MaPath = "Assets/Scenes/Maeul.unity"; static Vector3 DanJa => ChDan.DanJa; static float DanX(float x) => x + DanJa.x; static float DanZ(float z) => z + DanJa.z;
    static readonly HashSet<string> DanPpae = new HashSet<string> { "boy", "deok", "dong", "bora", "eun", "hyun", "노래", "새", "바람", "화면 색", "흐림", "Main Camera", "화면 글", "튕긴 빛", "비침", "ProbeVolumePerSceneData", "놀이 고르기", "해", "먼지", "내 손", "사진 자리", "서는 자리", "길목 은하상가", "길목 큰길 네거리" };
    public static void Maeul()
    {
        int code = 0; try
        {
            if (Shot.Arg("only", "all") == "jeok") { EditorSceneManager.OpenScene(MaPath); Jeok(); EditorApplication.Exit(0); return; }
            if (Shot.Arg("only", "all") == "sajin") { EditorSceneManager.OpenScene(MaPath); MaSajin(Shot.Arg("out", "")); EditorApplication.Exit(0); return; }
            AssetDatabase.Refresh(); var sc = EditorSceneManager.OpenScene(HapPath); EditorSceneManager.SaveScene(sc, MaPath, true); sc = EditorSceneManager.OpenScene(MaPath); foreach (var n in new[] { "튕긴 빛", "비침", "ProbeVolumePerSceneData", "길목 은하아파트", "길목 은하 놀이터", "사진 자리" }) { var g = Ppuri(sc, n); if (g) UnityEngine.Object.DestroyImmediate(g); else Debug.LogWarning("[Build] 뺄 것 없음 " + n); }
            Hapchi(sc, "Danji", DanJa, n => !DanPpae.Contains(n)); MaJitgi(sc); Hakgyo(sc);
            var t0 = sc.GetRootGameObjects().Select(g => g.GetComponentInChildren<Toucher>(true)).First(q => q); t0.things = t0.things.Where(q => q).ToArray(); EditorUtility.SetDirty(t0);
            foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { var f = GameObjectUtility.GetStaticEditorFlags(r.gameObject) & ~StaticEditorFlags.BatchingStatic; if (!r.GetComponentInParent<Canvas>()) GameObjectUtility.SetStaticEditorFlags(r.gameObject, f); }
            EditorSceneManager.SaveScene(sc, MaPath);
            if (Shot.Arg("gi", "1") != "0")
            {
                var gi = new List<GameObject>(); foreach (var nm in new[] { "놀이터 모양", "길끝", "길끝2", "학원 상가", "학교" }) foreach (var r in Ppuri(sc, nm).GetComponentsInChildren<MeshRenderer>()) { if (r.transform.parent && r.transform.parent.name is "그네" or "dol") continue; GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic); r.receiveGI = ReceiveGI.LightProbes; gi.Add(r.gameObject); }
                EditorSceneManager.SaveScene(sc, MaPath); BuildSuper.Bounce("Maeul", MaPath, new Vector3(-3, 3, 22), new Vector3(150, 8, 72), 1.1f); BuildSuper.Reflection("Maeul", new Vector3(-6, 1.8f, 11), new Vector3(90, 16, 70)); foreach (var g in gi) if (g) GameObjectUtility.SetStaticEditorFlags(g, 0);
            }
            EditorSceneManager.SaveScene(sc, MaPath); AssetDatabase.SaveAssets(); Debug.Log("[Build] 마을 다 짬");
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }

    static Bounds Keugi(Transform t) { var rs = t.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return new Bounds(t.position, Vector3.zero); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }
    // 묶음 바로 밑에서 이름이랑 자리로 골라 뺌. 몇 개인지 어긋나면 멈춤
    static void Jiwo(Transform p, string n, Func<Bounds, bool> want, int k) { int i = 0; foreach (var t in p.Cast<Transform>().Where(t => t.name == n).ToArray()) if (want(Keugi(t))) { UnityEngine.Object.DestroyImmediate(t.gameObject); i++; } if (i != k) throw new Exception($"{p.name} 밑 {n} {i}개 뺌. {k}개여야 함"); }
    // 바닥 상자를 네모 안으로 자름
    static void Jareugi(BoxCollider c, float x0, float x1, float z0 = -999, float z1 = 999) { var o = c.transform.position; var b = new Bounds(c.center + o, c.size); float a0 = Mathf.Max(b.min.x, x0), a1 = Mathf.Min(b.max.x, x1), c0 = Mathf.Max(b.min.z, z0), c1 = Mathf.Min(b.max.z, z1); c.center = new Vector3((a0 + a1) / 2, b.center.y, (c0 + c1) / 2) - o; c.size = new Vector3(a1 - a0, b.size.y, c1 - c0); }

    static void MaJitgi(Scene sc)
    {
        var g1 = Ppuri(sc, "골목").transform; var g3 = Ppuri(sc, "골목3").transform; root = Ppuri(sc, "길끝").transform; mak = root.Find("맵 끝").gameObject; var dr = Ppuri(sc, "길끝2").transform; var dm = dr.Find("맵 끝").gameObject; var hs = Ppuri(sc, "학원 상가").transform; var hb = hs.Find("배경"); old_ = g1;
        float R0 = DanX(-30.2f), R1 = DanX(-22.8f), S0 = 17.6f;      // 찻길이랑 그 서쪽 보도
        // ── 상가 쪽 ── 동쪽 끝에 세웠던 것을 걷음
        Jiwo(root, "은하아파트 정문", b => true, 1); Jiwo(root, "103동", b => true, 1); Jiwo(root, "단지 길", b => true, 1); Jiwo(root, "옆 땅", b => true, 1); Jiwo(root, "담", b => true, 1); foreach (var n in new[] { "dcar0", "dcar1", "dcar2" }) Jiwo(root, n, b => b.center.x > 28, 1); Jiwo(root, "danC", b => b.center.x > 20, 2); Jiwo(root, "mtree", b => b.center.x > 18, 1); Jiwo(root, "cemA", b => true, 1); Jiwo(root, "sgG0", b => true, 1); Jiwo(root, "찻길", b => b.center.x > 20, 1); Jiwo(root, "가운뎃줄", b => true, 1); Jiwo(root, "뒷골목", b => b.max.x > 20, 2); Jiwo(root, "마당 둘레", b => true, 1);
        Jiwo(g1, "104동", b => true, 1); Jiwo(g1, "뒤 땅", b => true, 1); foreach (var n in new[] { "danG0", "danG1", "neQ" }) Jiwo(hb, n, b => b.min.x > 15, 1); Jiwo(hb, "saC", b => b.max.x > 25, 2); Jiwo(hb, "길가", b => b.center.x > 15, 1); Jiwo(hb, "뒷길", b => true, 1); Jiwo(hb, "pole", b => b.center.x > 15, 1);
        // 서쪽 끝. 놀이터가 단지로 갔으니 그 자리는 옆 동
        Jiwo(root, "은하 놀이터", b => true, 1); Jiwo(root, "mtree", b => b.center.x < -70, 2); Makdong(-69.5f, -7.5f, 180); { var d = Mu("담"); Damjang(d, -50.4f, -6.2f, -90, 2); Damjang(d, -50.4f, -17.8f, -90, 2); } foreach (var (x, z, a, s) in new[] { (-53.4f, 3.2f, 40f, 1f), (-58.5f, 3.6f, 200f, .95f) }) Put(root, "mtree", x, z, a, s); Pan("옆 마당", -90, -50.3f, -24, 6.2f, -.02f, Sem);
        // 바닥
        Pan("뒷골목", -48, S0, -12.3f, -3.4f, -.004f, Sem); Pan("뒷골목", 16, S0, -3.4f, -.1f, -.006f, Sem); Pan("앞마당", 13, S0, -.2f, 4, -.001f, Sem); Pan("이음 보도", 17, S0, 4, 7, -.001f, Bodo); Pan("서쪽 보도", S0, R0, -75, 7, -.002f, Bodo); Pan("서쪽 보도", S0, R0, 14.8f, 70, -.002f, Bodo); Pan("마당 옆", 16.6f, S0, 14.8f, 60, -.01f, Sem); Pan("가운뎃줄", -48, 17, 10.84f, 10.96f, -.128f, Saek("Line", "#d8a83a"));
        // 상가 앞 찻길은 끝 2미터 남짓이 살짝 올라가서 단지 앞길에 닿음
        { var q = GameObject.CreatePrimitive(PrimitiveType.Quad); UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); q.name = "이음 비탈"; q.transform.SetParent(root, false); var me = new Mesh { name = "이음 비탈" }; float a = 16.98f, b = R0 + .02f; me.SetVertices(new[] { new Vector3(a, -.1445f, 7), new Vector3(a, -.1445f, 14.8f), new Vector3(b, -.0195f, 14.8f), new Vector3(b, -.0195f, 7) }); me.SetUVs(0, new[] { new Vector2(.02f, .004f), new Vector2(.02f, .996f), new Vector2(.09f, .996f), new Vector2(.09f, .004f) }); me.SetNormals(Enumerable.Repeat(Vector3.up, 4).ToArray()); me.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0); me.RecalculateTangents(); me.RecalculateBounds(); q.GetComponent<MeshFilter>().sharedMesh = me; q.GetComponent<Renderer>().sharedMaterial = Dol; Gabyeop(q);
            var k = new GameObject("비탈"); k.transform.SetParent(root, false); var d = new Vector3(b - a, .125f, 0); k.transform.SetPositionAndRotation(new Vector3((a + b) / 2, -.0825f, 10.9f), Quaternion.LookRotation(d)); var c = k.AddComponent<BoxCollider>(); c.size = new Vector3(7.8f, .2f, d.magnitude + .05f); c.center = Vector3.down * .1f; }
        // 둘레 보도 모서리
        var dol = Saek("MaYeon", "#b9b4a6"); foreach (var (z0, z1) in new[] { (-75f, 7f), (14.8f, 70f) }) { Gak("연석", R0 - .14f, R0, z0, z1, .012f, .2f, dol); } Gak("연석", 17, R0, 6.86f, 7, .012f, .2f, dol); Gak("연석", 16.6f, R0, 14.8f, 14.94f, .012f, .2f, dol);
        // 땅 밑. 찻길보다 낮게
        var far = Saek("FarDay", "#8c8778"); Pan_("먼 땅", -150, S0 + .2f, -140, -10, -.06f, far); Pan_("마당 둘레", -60, S0 + .2f, 14.8f, 60, -.05f, Saek("SgSide", "#a39a8c")); Pan_("먼 땅", -150, R1, 60, 150, -.06f, far);
        // 마당 뒤 빌라는 길에 걸리는 데를 자르고 벽을 댐. 길 건너까지 늘어졌던 전깃줄도
        Gak("빌라 옆벽", 16.7f, 16.95f, 42.9f, 52.2f, 11.6f, 11.6f, Saek("SgDwiByeok", "#cfc3a6")); Gara_(hb, "saF", "마을", new[] { (-7.63f, -5.82f), (1.79f, 3.59f) }, c => c.y < -12.05f && c.y > -12.35f && c.z > .05f, c => !(c.z > 3.2f && c.x > 5.35f));
        // ── 단지 쪽 ── 길 건너에 세웠던 것을 걷음
        foreach (var n in new[] { "먼 동", "먼 동 2" }) Jiwo(g3, n, b => true, 1); Jiwo(dr, "은하상가", b => true, 1); Jiwo(dr, "옆 가게", b => true, 1); Jiwo(dr, "건너 보도", b => true, 2); Jiwo(dr, "횡단보도", b => true, 5); Jiwo(dr, "danC", b => b.center.x < DanX(-34), 2); Jiwo(dr, "먼 땅", b => true, 4); Jiwo(dr, "mtree", b => b.center.x < DanX(-28), 1);
        { float h0 = DanX(-23.05f), h1 = DanX(-20.55f); Pan("먼 땅", h1, 190, -150, 150, -.055f, far); Pan("먼 땅", h0, h1, -150, DanZ(-11.6f), -.055f, far); Pan("먼 땅", h0, h1, DanZ(-6.4f), 150, -.055f, far); Pan("먼 땅", S0, h0, -150, 7, -.07f, far); Pan("먼 땅", R0, h0, 7, 14.8f, -.07f, far); Pan("먼 땅", S0, h0, 14.8f, 150, -.07f, far); }
        Hoeng(R0 + .3f, R1 - .3f, 1.9f, 6.0f, .0f, true); Pan("멈춤선", 16.2f, 16.5f, 7.2f, 10.7f, -.143f, Hin);
        // ── 막힌 데 ── 바닥은 서로 안 겹치게, 벽은 이어지는 데를 틈
        foreach (var c in g1.Find("막힌 데").GetComponents<BoxCollider>()) if (Keun(c)) Jareugi(c, -17.5f, R0); foreach (var c in root.GetComponents<BoxCollider>()) if (c.center.y < 0) Jareugi(c, -60, c.center.z > 7 && c.center.z < 14 ? 17 : R0); foreach (var c in g3.Find("막힌 데").GetComponents<BoxCollider>()) if (Keun(c)) Jareugi(c, R0, 130);
        Ppopgi_(root.gameObject, b => b.min.x > 28 && b.size.y > 10, 1); Ppopgi_(mak, b => Ga(b.min.x, 17.4f) && b.size.z > 20, 1); Ppopgi_(dm, b => b.max.x < DanX(-22.5f) && b.size.z > 30, 1); Ppopgi_(dm, b => Ga(b.min.x, DanX(-23)) && b.size.z < 1, 2); Ppopgi_(dr.gameObject, b => b.max.x < DanX(-30), 1);
        // 길 양쪽 끝이랑 마당 동쪽
        Beok(S0, DanX(-20.3f), -12.6f, -12.2f, 3, false); Beok(S0 - .6f, DanX(-20.3f), 40.3f, 40.7f, 3, false); Beok(17.4f, 17.7f, -12.6f, -6.2f, 3, false);
        foreach (var (x, z, a, s) in new[] { (18.35f, -3.4f, 70f, .95f), (18.4f, 30.5f, 250f, 1f), (18.35f, 50f, 130f, 1.05f), (18.3f, -20f, 10f, 1f) }) Namu(x, z, a, s); foreach (var (x, z) in new[] { (18.5f, 1.2f), (18.5f, 24.2f) }) { Jogak(root, "danD", "가로등", c => Mathf.Abs(c.x - 4.4f) < .5f && Mathf.Abs(c.y + 14.6f) < .34f && (c.z > 3.4f || Mathf.Abs(c.x - 4.4f) < .15f), x, z, 0, new Vector3(-4.4f, 0, 14.6f)); Gidung_(x, z, .13f, 3.9f); }
    }
    static bool Keun(BoxCollider c) => c.size.y > .9f && c.center.y + c.size.y / 2 < .05f && c.size.x > 20;
    static void Ppopgi_(GameObject g, Func<Bounds, bool> want, int k) { int i = 0; var o = g.transform.position; foreach (var c in g.GetComponents<BoxCollider>()) if (want(new Bounds(c.center + o, c.size))) { UnityEngine.Object.DestroyImmediate(c); i++; } if (i != k) throw new Exception($"{g.name} 벽 {i}개 뗌. {k}개여야 함"); }
    static void Gak(string n, float x0, float x1, float z0, float z1, float top, float h, Material m) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); q.name = n; q.transform.SetParent(root, false); q.transform.position = new Vector3((x0 + x1) / 2, top - h / 2, (z0 + z1) / 2); q.transform.localScale = new Vector3(x1 - x0, h, z1 - z0); q.GetComponent<Renderer>().sharedMaterial = m; UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); Gabyeop(q); }
    // 마당 배경 하나를 잘라 낸 것으로 갈아 끼움. 선 자리랑 방향은 그대로
    static void Gara_(Transform p, string n, string name, (float, float)[] gu, Func<Vector3, bool> guE, Func<Vector3, bool> want) { var w = p.Cast<Transform>().First(t => t.name.StartsWith(n)); var m = w.GetComponentInChildren<Renderer>().sharedMaterials; var o = Jogak(p, n, name, want, gumeong: gu, gumeongE: guE); o.transform.SetPositionAndRotation(w.position, w.rotation); o.GetComponent<Renderer>().sharedMaterials = m; UnityEngine.Object.DestroyImmediate(w.gameObject); o.name = n; }
    static void MaSajin(string o)
    {
        System.IO.Directory.CreateDirectory(o); foreach (var f in UnityEngine.Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) { f.Bind(); f.Pose(1.2f, 0); } var c = new GameObject("눈").AddComponent<Camera>(); var ex = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(c); ex.renderPostProcessing = true; c.fieldOfView = 58; c.nearClipPlane = .1f; c.farClipPlane = 400; for (int k = 0; k < 3; k++) Jjik(c, $"{o}/_.png", 96, 54); float D(float x) => DanX(x);
        foreach (var (n, at, to) in new[] { ("a_상가에서정문", new Vector3(8, 2.2f, 5), new Vector3(28, 1.4f, 4)), ("b_건널목", new Vector3(16.5f, 2.2f, 5.6f), new Vector3(30, 1.2f, 3.6f)), ("c_찻길에서", new Vector3(4, 2.2f, 11), new Vector3(26, 1.4f, 11)), ("d_정문에서상가", new Vector3(D(-19), 2.2f, 4.4f), new Vector3(10, 1.4f, 5)), ("e_길북쪽", new Vector3(23, 2.4f, 6), new Vector3(22.4f, 1.6f, 34)), ("f_길남쪽", new Vector3(23, 2.4f, 14), new Vector3(22.6f, 1.4f, -14)), ("g_길북쪽끝", new Vector3(24, 2.4f, 27), new Vector3(20, 1.8f, 48)), ("h_마당에서길", new Vector3(6, 2.2f, 22), new Vector3(24, 1.6f, 24)), ("i_서쪽끝", new Vector3(-36, 2.2f, 5), new Vector3(-58, 1.5f, 2)), ("j_단지마당", new Vector3(D(-2), 2.2f, 1), new Vector3(D(-20), 1.4f, 8)), ("k_놀이터에서", new Vector3(D(4), 2.4f, 33), new Vector3(D(-28), 2, 20)), ("l_하늘", new Vector3(8, 34, -24), new Vector3(20, 0, 14)), ("m_하늘서", new Vector3(-30, 30, 2), new Vector3(20, 0, 16)), ("n_교문", new Vector3(-30.5f, 2.0f, 5.6f), new Vector3(-26, 1.6f, 22)), ("o_운동장", new Vector3(-26, 2.2f, 21), new Vector3(-52, 1.8f, 48)), ("p_스탠드", new Vector3(-47, 2.2f, 50), new Vector3(-44, 1, 20)), ("q_서쪽", new Vector3(-30, 2.2f, 38), new Vector3(-80, 3, 36)), ("r_동쪽", new Vector3(-62, 2.2f, 36), new Vector3(-10, 3, 38)), ("s_노점", new Vector3(-26, 1.9f, 11), new Vector3(-29.5f, .9f, 17)), ("t_길서쪽", new Vector3(-20, 2.2f, 12), new Vector3(-70, 1.5f, 14)), ("u_학원에서", new Vector3(-8, 2.2f, 24), new Vector3(-34, 2, 32)), ("v_하늘학교", new Vector3(-20, 32, 2), new Vector3(-48, 0, 36)), ("w_매트", new Vector3(-22, 1.9f, 12.6f), new Vector3(-21.8f, .5f, 17)) }) { c.transform.position = at; c.transform.LookAt(to); Jjik(c, $"{o}/{n}.png", 960, 540); }
        c.orthographic = true; c.orthographicSize = 46; ex.renderPostProcessing = false; c.transform.SetPositionAndRotation(new Vector3(-4, 60, 24), Quaternion.Euler(90, 0, 0)); c.farClipPlane = 100; Jjik(c, $"{o}/z_위.png", 1920, 1080); UnityEngine.Object.DestroyImmediate(c.gameObject);
    }
}
public static partial class Gilkkeut
{
    // 묶음 바로 밑에 뭐가 어디 있나 적기. ./shot.sh maeul - jeok
    static void Jeok() { foreach (var g in SceneManager.GetActiveScene().GetRootGameObjects()) { if (!(g.name.StartsWith("골목") || g.name.StartsWith("길끝") || g.name is "학원 상가" or "학교")) continue; void L(Transform t, string n) { foreach (Transform c in t) { if (c.name is "배경" or "건물" or "노점") { L(c, n + "/" + c.name); continue; } var b = Keugi(c); if (b.size == Vector3.zero) continue; Debug.Log($"[Jeok] {n} {c.name} x {b.min.x:0.0}~{b.max.x:0.0} y {b.min.y:0.00}~{b.max.y:0.0} z {b.min.z:0.0}~{b.max.z:0.0}"); } } L(g.transform, g.name); } }
}
