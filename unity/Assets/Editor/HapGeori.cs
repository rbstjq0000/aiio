using System; using System.Collections.Generic; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.SceneManagement;
// 은하상가, 문방구, 학원 상가 마당을 한 거리로 이은 장면(Assets/Scenes/Sangga.unity). 돌아다니는 동네랑 술래잡기가 씀. ./shot.sh hap - (앞에 GI=0이면 빛은 안 굽고 짜기만), 사진은 ./shot.sh hap 폴더 sajin
// 은하상가가 제자리(0, 0)고 문방구는 서쪽, 학원 상가 마당은 길 건너. 두 장면을 불러와 합치기만 하니 상가나 문방구를 고쳤으면 이것도 다시 돌릴 것
public static partial class Gilkkeut
{
    public static Vector3 MunJari => ChSang.MunJari; public static readonly Vector3 Madang = new Vector3(0, 0, 26.8f);      // EolGeori.cs의 Madang_랑 같아야 함
    const string HapPath = "Assets/Scenes/Sangga.unity"; const float Gyeong = -17.5f;      // 두 가게 줄이 맞닿는 자리
    public static void Hap()
    {
        int code = 0; try
        {
            if (Shot.Arg("only", "all") == "sajin") { EditorSceneManager.OpenScene(HapPath); HapSajin(Shot.Arg("out", "")); EditorApplication.Exit(0); return; }      // 짜 둔 것을 찍기만
            AssetDatabase.Refresh(); var sc = EditorSceneManager.OpenScene("Assets/Scenes/Super.unity"); EditorSceneManager.SaveScene(sc, HapPath, true); sc = EditorSceneManager.OpenScene(HapPath); foreach (var n in new[] { "튕긴 빛", "비침", "ProbeVolumePerSceneData", "길끝", "길목 새싹문구 앞", "사진 자리" }) { var g = Ppuri(sc, n); if (g) UnityEngine.Object.DestroyImmediate(g); }
            old_ = Ppuri(sc, "골목").transform; Hapchi(sc, "Mun", MunJari, n => !MunPpae.Contains(n)); Hapchi(sc, "Nol", Vector3.zero, n => n is "hyun" or "bora"); Kkeunki(); Jitgi(); Butigi(sc);
            foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { var f = GameObjectUtility.GetStaticEditorFlags(r.gameObject) & ~StaticEditorFlags.BatchingStatic; if (!r.GetComponentInParent<Canvas>()) GameObjectUtility.SetStaticEditorFlags(r.gameObject, f); }      // 묶어 두면 파일에 모양이 한 벌 더 들어가서 4GB를 넘음
            EditorSceneManager.SaveScene(sc, HapPath);
            if (Shot.Arg("gi", "1") != "0") { var gi = new List<GameObject>(); foreach (var r in Ppuri(sc, "학원 상가").GetComponentsInChildren<MeshRenderer>()) { GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic); r.receiveGI = ReceiveGI.LightProbes; gi.Add(r.gameObject); } EditorSceneManager.SaveScene(sc, HapPath); BuildSuper.Bounce("Sangga", HapPath, new Vector3(-15, 3, 13), new Vector3(68, 8, 54), .9f); BuildSuper.Reflection("Sangga", new Vector3(-6, 1.8f, 11), new Vector3(90, 16, 70)); foreach (var g in gi) if (g) GameObjectUtility.SetStaticEditorFlags(g, 0); }
            EditorSceneManager.SaveScene(sc, HapPath); AssetDatabase.SaveAssets(); Debug.Log("[Build] 거리 다 짬");
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }
    static readonly HashSet<string> MunPpae = new HashSet<string> { "boy", "deok", "노래", "새", "바람", "화면 색", "흐림", "Main Camera", "화면 글", "튕긴 빛", "비침", "ProbeVolumePerSceneData", "놀이 고르기", "해", "먼지", "내 손", "사진 자리", "서는 자리", "길목 은하상가", "길끝" };
    static GameObject Ppuri(Scene s, string n) => s.GetRootGameObjects().FirstOrDefault(g => g.name == n);

    // 장면 하나를 불러와 옮겨 심음. 주인공이나 카메라처럼 하나만 있어야 하는 것은 빼고, 그걸 가리키던 칸은 이쪽 것으로 이어 줌
    static void Hapchi(Scene to, string n, Vector3 off, Func<string, bool> want)
    {
        var s = EditorSceneManager.OpenScene($"Assets/Scenes/{n}.unity", OpenSceneMode.Additive); var all = s.GetRootGameObjects(); var keep = all.Where(g => want(g.name)).ToArray(); var drop = new HashSet<GameObject>(all.Except(keep)); int it = 0; var no = new HashSet<string>();
        foreach (var c in keep.SelectMany(g => g.GetComponentsInChildren<Component>(true))) { if (!c || c is Transform) continue; var so = new SerializedObject(c); var p = so.GetIterator(); bool ch = false; while (p.Next(true)) { if (p.propertyType != SerializedPropertyType.ObjectReference || p.name is "m_GameObject" or "m_PrefabInstance" or "m_CorrespondingSourceObject" or "m_PrefabAsset") continue; var v = p.objectReferenceValue; var g = v is GameObject a ? a : v is Component b ? b.gameObject : null; if (!g || g.scene != s || !drop.Contains(g.transform.root.gameObject)) continue; var w = Jjak(to, v, g); if (!w) no.Add($"{c.GetType().Name}.{p.propertyPath} -> {g.transform.root.name}/{g.name} {v.GetType().Name}"); p.objectReferenceValue = w; ch = true; it++; } if (ch) so.ApplyModifiedPropertiesWithoutUndo(); }
        // 만질 것 목록은 이쪽 주인공한테 더함
        var t0 = to.GetRootGameObjects().Select(g => g.GetComponentInChildren<Toucher>(true)).First(q => q); var t1 = all.Select(g => g.GetComponentInChildren<Toucher>(true)).FirstOrDefault(q => q); if (t1) t0.things = t0.things.Concat(t1.things).Where(q => q && (q.gameObject.scene == to || keep.Contains(q.transform.root.gameObject)) && !(q is Road r && r.scene is "Mun" or "Super")).Distinct().ToArray(); EditorUtility.SetDirty(t0);
        foreach (var g in keep) { bool ui = g.GetComponent<Canvas>(); SceneManager.MoveGameObjectToScene(g, to); if (!ui) g.transform.position += off; foreach (var j in g.GetComponentsInChildren<Jit>(true)) JitOlgim(j, off); if (g.name is "골목") g.name = n == "Danji" ? "골목3" : n == "Un" ? "골목4" : "골목2"; if (n == "Danji" && g.name is "길끝") g.name = "길끝2"; } EditorSceneManager.CloseScene(s, true); SceneManager.SetActiveScene(to); Debug.Log($"[Build] {n}에서 {keep.Length}개 옮김, 이은 칸 {it}, 짝 없음 {no.Count} {string.Join(" / ", no.Take(12))}");
    }
    static UnityEngine.Object Jjak(Scene to, UnityEngine.Object v, GameObject g)
    {
        var way = new List<string>(); for (var t = g.transform; t.parent; t = t.parent) way.Insert(0, t.name); var r = Ppuri(to, g.transform.root.name); if (!r) return null; var q = r.transform; foreach (var n in way) { q = q.Cast<Transform>().FirstOrDefault(k => k.name == n); if (!q) return null; } return v is GameObject ? q.gameObject : q.GetComponent(v.GetType());
    }

    // 바닥이랑 벽이 서로 남의 자리까지 뻗은 것을 맞닿는 데서 자름
    static void Kkeunki()
    {
        foreach (var g in new[] { "골목", "골목2" }) foreach (var c in GameObject.Find(g).transform.Find("막힌 데").GetComponents<BoxCollider>())
        {
            var o = c.transform.position; var b = new Bounds(c.center + o, c.size); if (!c.enabled) { UnityEngine.Object.DestroyImmediate(c); continue; } float x0 = b.min.x, x1 = b.max.x, z0 = b.min.z, z1 = b.max.z; if (g == "골목") { x0 = Mathf.Max(x0, Gyeong); z1 = Mathf.Min(z1, 14.8f); } else { x1 = Mathf.Min(x1, Gyeong); if (Ga(z0, -4.4f)) z0 = -3.55f; }
            if (g == "골목" && z0 > 12 && z1 - z0 < 2.2f) { float d = Chaga((x0 + x1) / 2); x0 += d; x1 += d; }      // 길가에 세운 차
            if (x1 - x0 < .05f || z1 - z0 < .05f) { UnityEngine.Object.DestroyImmediate(c); continue; } c.center = new Vector3((x0 + x1) / 2, b.center.y, (z0 + z1) / 2) - o; c.size = new Vector3(x1 - x0, b.size.y, z1 - z0);
        }
        var m = GameObject.Find("골목2").transform; foreach (var t in m.Cast<Transform>().ToArray()) { var rs = t.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue; var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); if (t.name == "먼 땅" || t.name == "먼 건물" && b.center.x > -40) UnityEngine.Object.DestroyImmediate(t.gameObject); } m.Find("막힌 데").name = "막힌 데2"; m.Find("기둥").name = "기둥2";
        foreach (Transform q in old_) if (q.name == "차") q.position += Vector3.right * Chaga(q.position.x);
        Ppae("105동", b => true); Ppae("106동", b => true); Ppae("건너 보도", b => true); Ppae("가운뎃줄", b => true); Ppae("mtree", b => b.center.z > 14 && b.center.x < 17); 
    }

    // 마당으로 드나드는 데를 막던 차를 비킴
    static float Chaga(float x) => x > 7 ? 5.4f : x > 0 ? -5.6f : -1.1f;

    // ── 둘레 ── 동쪽 끝은 단지, 서쪽 끝은 놀이터
    static void Jitgi()
    {
        root = new GameObject("길끝").transform; mak = new GameObject("맵 끝") { layer = Mak }; mak.transform.SetParent(root, false);
        Beok(17.4f, 17.8f, -12.6f, 16, 5, false); Beok(-49, -48.6f, -12.6f, 16, 5, false); Beok(-49, 18, -12.7f, -12.2f, 3, false); Beok(-50, 19, -13, -6.3f, 0, true); { var b = root.GetComponents<BoxCollider>().Last(); b.center = new Vector3(-15.5f, -.5f, -9.6f); b.size = new Vector3(69, 1, 7); }
        // 가게 뒷골목. 문방구 뒤로 한 바퀴, 은하상가 뒤로 한 바퀴
        Pan("뒷골목", -48, 21, -12.3f, -3.4f, -.004f, Sem); Pan("뒷골목", -21.8f, -16, -3.4f, 2.4f, -.004f, Sem); Pan("뒷골목", -18, -13, -.2f, 4, -.006f, Sem); Pan("뒷골목", -48, -44.6f, -3.4f, 2.4f, -.004f, Sem); Pan("뒷골목", 16, 21, -3.4f, -.1f, -.006f, Sem); Pan("이음 보도", -18, -17, 4, 7, -.001f, Bodo); Pan("이음 길", -18, -17, 7, 14.8f, -.147f, Dol);
        { var d = Mu("뒷담"); Damjang(d, -18.5f, -12.45f, 0, 7); Damjang(d, 17.75f, -9.1f, -90, 2); Put(d, "dcar2", -26.5f, -10.6f, 90); Put(d, "dcar0", 7.5f, -11.3f, 91, .96f); } Beok(-28.9f, -24.1f, -11.55f, -9.65f, 1.35f, false); Beok(5.2f, 9.8f, -12.2f, -10.4f, 1.35f, false);
        Put(root, "cemA", 13); Put(root, "sgG0", 17); Jeongmun(20.6f, 3.9f, -90); Dong(50, -2.4f, 0); Pan("단지 길", 21, 75, 1.9f, 7, .012f, Dol); Pan("찻길", 17, 80, 7, 14.8f, -.145f, Dol); Pan_("옆 땅", 16, 152, -13, 7.1f, -.03f, Saek("SgSide", "#a39a8c")); Makdong(84, 10, -90); Makdong(30, -34, 0); { var d = Mu("담"); Damjang(d, 23.6f, 7.4f, 0, 7); } foreach (var (c, x, a) in new[] { ("dcar1", 33f, 88f), ("dcar0", 40f, 92f), ("dcar2", 47f, 91f) }) Put(root, c, x, 5.6f, a); Put(root, "mtree", 26, -4.5f, 40, 1.05f);
        Norito(-62, -8.3f, 90); Pan("보도", -50.2f, -48, -23.4f, 7, .0f, Bodo); Pan("찻길", -113, -48, 7, 13.8f, -.145f, Dol); Pan("보도", -113, -50.2f, 6.2f, 7, -.01f, Bodo); Makdong(-117, 10.6f, 90); Put(root, "mtree", -78.5f, 4.6f, 20, 1.1f); Put(root, "mtree", -79, -5.4f, 200, 1.2f);
        Pan("학교 운동장", -47.2f, -18.3f, 16.2f, 37.5f, .03f, Un_); Pan("가운뎃줄", -48, 80, 10.84f, 10.96f, -.128f, Saek("Line", "#d8a83a"));
    }
    // ── 길 건너 학원 상가 마당 ── 얼음땡에서 쓰던 것에서 그쪽 길이랑 맞은편 상가를 걷어 냄. 막히는 자리는 켤 때 EolMap이 세움
    static void Butigi(Scene sc)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Eol/Sang.prefab"), sc); PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); g.name = "학원 상가"; foreach (var t in g.transform.Find("배경").Cast<Transform>().ToArray()) { var p = t.position; bool out_ = t.name.StartsWith("sg") || t.name is "먼 땅" or "먼 길" or "가운뎃줄" or "막힘" or "차" || t.name == "길가" && p.x < 0 || p.x < -15.5f && p.x > -22 && Mathf.Abs(p.z - 3) < .2f || t.name == "saC" && (p.z < -10 || p.x < -20); if (out_) UnityEngine.Object.DestroyImmediate(t.gameObject); }
        // 길가에 너무 붙어 선 동쪽 아파트를 뒤로 물림. 찻길이 단지까지 트임
        foreach (Transform t in g.transform.Find("배경")) if (t.name is "danG0" or "danG1" or "neQ" || t.name == "saC" && t.position.x > 20 && t.position.z < 10) t.position += Vector3.forward * 11.5f;
        // 난간에 드나드는 데 둘
        { var f = g.transform.Find("배경").Cast<Transform>().First(t => t.name == "saF"); var nn = Jogak(f.parent, "saF", "난간", c => !(c.y < -12.05f && c.y > -12.35f && c.z > .05f && (c.x > -7.63f && c.x < -5.82f || c.x > 1.79f && c.x < 3.59f)), 0, 0, 180); nn.GetComponent<Renderer>().sharedMaterials = f.GetComponentInChildren<Renderer>().sharedMaterials; UnityEngine.Object.DestroyImmediate(f.gameObject); }
        // 은하상가 뒤는 모형이 뚫려 있어서 벽이랑 뒷문을 붙임
        { var w = Mu("상가 뒷벽"); void Be(string n, float x, float y, float z, float a, float b, float c, Material m) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); q.name = n; q.transform.SetParent(w, false); q.transform.localPosition = new Vector3(x, y, z); q.transform.localScale = new Vector3(a, b, c); q.GetComponent<Renderer>().sharedMaterial = m; UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); Gabyeop(q); } var byeok = Saek("SgDwiByeok", "#cfc3a6"); var tti = Saek("SgDwiTti", "#8d8470"); var teul = Saek("SgDwiTeul", "#5c5b57", .3f); var mun = Saek("SgDwiMun", "#4f6f66", .35f); var mun2 = Saek("SgDwiMun2", "#7c5a44", .25f); var yuri = Saek("SgDwiYuri", "#39464c", .6f);
            Be("벽", 0, 1.46f, -5.6f, 32, 2.92f, 9, byeok); Be("띠", 0, .22f, -10.11f, 32.02f, .44f, .03f, tti); Be("처마", 0, 2.94f, -10.16f, 32.2f, .10f, .16f, tti); foreach (var (x, k) in new[] { (-13.4f, 0), (-9.2f, 1), (-1.4f, 0), (2.9f, 1), (10.6f, 0), (14.2f, 1) }) { Be("문틀", x, 1.05f, -10.11f, 1.02f, 2.10f, .05f, teul); Be("뒷문", x, 1.02f, -10.13f, .88f, 2.0f, .05f, k == 0 ? mun : mun2); Be("손잡이", x + .34f, 1.0f, -10.17f, .05f, .12f, .04f, teul); Be("차양", x, 2.25f, -10.36f, 1.3f, .05f, .5f, tti); } foreach (float x in new[] { -11.3f, -5.6f, .8f, 6.6f, 12.4f }) { Be("창틀", x, 1.95f, -10.11f, 1.24f, .64f, .05f, teul); Be("창", x, 1.95f, -10.13f, 1.14f, .54f, .04f, yuri); for (int i = -4; i <= 4; i++) Be("창살", x + i * .13f, 1.95f, -10.19f, .016f, .62f, .016f, teul); } foreach (float x in new[] { -15.7f, -7.4f, 4.7f, 15.7f }) Be("물받이", x, 1.5f, -10.18f, .09f, 3, .09f, tti); }
        // 뒷골목 살림
        { var mg = g.transform.Find("물건"); var d = new GameObject("뒷골목 살림").transform; d.SetParent(root, false); void Do(string n, float mx, float mz, float x, float z, float yaw) { var s = mg.GetComponentsInChildren<Transform>().FirstOrDefault(q => q.name == n); if (!s) { Debug.LogWarning("[Build] 살림 없음 " + n); return; } var o = UnityEngine.Object.Instantiate(s.gameObject, d); o.name = n; var k = new GameObject(n).transform; k.SetParent(d, false); k.position = new Vector3(mx, 0, mz); o.transform.SetPositionAndRotation(s.position, s.rotation); o.transform.SetParent(k, true); k.SetPositionAndRotation(new Vector3(x, 0, z), Quaternion.Euler(0, yaw, 0)); var b = o.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); Beok(b.min.x, b.max.x, b.min.z, b.max.z, Mathf.Max(.5f, b.max.y), false); } Do("y_bin", -8.2f, 11.7f, -12.6f, -11.7f, 0); Do("y_bin", -8.2f, 11.7f, -38.5f, -4.05f, 180); Do("y_gas", .4f, 10.3f, -2.5f, -10.55f, 180); Do("y_gas", .4f, 10.3f, -31.5f, -3.95f, 180); Do("y_bike", -13.9f, 4.6f, -20.9f, -1.4f, 180); }
        foreach (var t in g.transform.Find("기구").Cast<Transform>().ToArray()) if (t.position.z < -13 || t.position.x < -16) UnityEngine.Object.DestroyImmediate(t.gameObject);
        g.transform.position = Madang; Beok(-60, 60, 6.95f, 14.85f, 0, true); { var c = root.GetComponents<BoxCollider>().Last(); c.center = new Vector3(0, -.645f, 10.9f); c.size = new Vector3(120, 1, 7.9f); } Beok(-60, 40, 14.8f, 60, 0, true); var b = root.GetComponents<BoxCollider>().Last(); b.center = new Vector3(-10, -.5f, 37.4f); b.size = new Vector3(100, 1, 45.2f);
        Pan_("마당 둘레", -60, 60, 14.8f, 60, -.05f, Saek("SgSide", "#a39a8c"));
    }
    // 뭐가 어디 놓였나
    static void HapJari(string o)
    {
        var s = new System.Text.StringBuilder(); foreach (var g in new[] { "골목", "골목2", "길끝", "학원 상가/배경", "학원 상가/기구" }) { var w = GameObject.Find(g); if (!w) continue; s.AppendLine("## " + g); foreach (Transform t in w.transform) { var rs = t.GetComponentsInChildren<Renderer>(); if (rs.Length > 0) { var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); s.AppendLine($"{t.name} {b.min.x:0.0}~{b.max.x:0.0} , {b.min.z:0.0}~{b.max.z:0.0} 높이 {b.min.y:0.0}~{b.max.y:0.0}"); } } foreach (var c in w.GetComponentsInChildren<BoxCollider>()) s.AppendLine($"  [{c.name}] {c.bounds.min.x:0.0}~{c.bounds.max.x:0.0} , {c.bounds.min.z:0.0}~{c.bounds.max.z:0.0} 높이 {c.bounds.min.y:0.0}~{c.bounds.max.y:0.0}"); }
        System.IO.File.WriteAllText(o + "/jari.txt", s.ToString());
    }
    static void HapSajin(string o)
    {
        System.IO.Directory.CreateDirectory(o); HapJari(o); foreach (var f in UnityEngine.Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) { f.Bind(); f.Pose(1.2f, 0); } var c = new GameObject("눈").AddComponent<Camera>(); var ex = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(c); ex.renderPostProcessing = true; c.fieldOfView = 55; c.nearClipPlane = .1f; c.farClipPlane = 400; for (int k = 0; k < 3; k++) Jjik(c, $"{o}/_.png", 96, 54);
        foreach (var (n, at, to) in new[] { ("a_길가운데", new Vector3(-16, 2.2f, 5), new Vector3(8, 1.5f, 22)), ("m_상가뒷벽", new Vector3(-16, 1.8f, -11.8f), new Vector3(-8, 1.2f, -10.2f)), ("b_문방구에서", new Vector3(-36, 2, 6), new Vector3(-8, 1.6f, 14)), ("c_마당에서상가", new Vector3(3, 2.2f, 24), new Vector3(-4, 2, 0)), ("d_마당에서문방구", new Vector3(-6, 2.2f, 20), new Vector3(-32, 1.8f, 4)), ("e_상가에서마당", new Vector3(2, 2, 3.5f), new Vector3(-3, 2.4f, 30)), ("f_사이", new Vector3(-17.5f, 2, 9), new Vector3(-17.5f, 1.6f, -4)), ("g_서쪽끝", new Vector3(-38, 2.2f, 5), new Vector3(-55, 1.5f, 3)), ("h_동쪽끝", new Vector3(6, 2.2f, 5), new Vector3(24, 1.5f, 4)), ("i_하늘", new Vector3(-44, 26, -14), new Vector3(-8, 0, 16)), ("j_뒷골목", new Vector3(-19, 2.2f, -5), new Vector3(-36, 1f, -9)), ("k_상가뒤", new Vector3(-15, 2.2f, -11.4f), new Vector3(12, 1f, -10.8f)), ("l_난간", new Vector3(-3, 2.2f, 8), new Vector3(1, .8f, 18)) }) { c.transform.position = at; c.transform.LookAt(to); Jjik(c, $"{o}/{n}.png", 960, 540); }
        c.orthographic = true; c.orthographicSize = 30; ex.renderPostProcessing = false; c.transform.SetPositionAndRotation(new Vector3(-15, 60, 14), Quaternion.Euler(90, 0, 0)); c.farClipPlane = 100; Jjik(c, $"{o}/z_위.png", 1600, 900); UnityEngine.Object.DestroyImmediate(c.gameObject);
    }
}
