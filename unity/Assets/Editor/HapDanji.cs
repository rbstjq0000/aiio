using System; using System.Collections.Generic; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.SceneManagement;
// 은하아파트 단지랑 놀이터를 한 맵으로 이은 장면(Assets/Scenes/Danji.unity). 돌아다니는 동네에서만 씀. 이야기는 옛 Dan, Nol 그대로
// ./shot.sh danji - (앞에 GI=0이면 빛은 안 굽고 짜기만), 사진은 ./shot.sh danji 폴더 sajin. 단지나 놀이터를 고쳤으면 이것도 다시 돌리고 buditchim - Danji랑 nun -도
// 단지가 제자리(0, 0)고, 마주 보던 105동을 뒤로 물린 자리에 놀이터가 들어앉음. 뒤쪽 생울타리 두 군데랑 서쪽 길가가 트여서 빙 돌 수 있음
public static partial class Gilkkeut
{
    const string DanjiPath = "Assets/Scenes/Danji.unity"; static readonly Vector3 NolJari = new Vector3(-2.5f, 0, 31.9f);      /* EolGeori.cs의 NolJa랑 같아야 함 */ const float Dwi = 47.5f;      // 물러난 105동 앞줄
    public static void Danji()
    {
        int code = 0; try
        {
            if (Shot.Arg("only", "all") == "sajin") { EditorSceneManager.OpenScene(DanjiPath); DanjiSajin(Shot.Arg("out", "")); EditorApplication.Exit(0); return; }
            AssetDatabase.Refresh(); var sc = EditorSceneManager.OpenScene("Assets/Scenes/Dan.unity"); EditorSceneManager.SaveScene(sc, DanjiPath, true); sc = EditorSceneManager.OpenScene(DanjiPath); foreach (var n in new[] { "튕긴 빛", "비침", "ProbeVolumePerSceneData", "길끝", "길목 은하 놀이터", "사진 자리" }) { var g = Ppuri(sc, n); if (g) UnityEngine.Object.DestroyImmediate(g); }
            old_ = Ppuri(sc, "골목").transform; var t0 = sc.GetRootGameObjects().Select(g => g.GetComponentInChildren<Toucher>(true)).First(q => q); t0.things = t0.things.Where(q => q).ToArray(); EditorUtility.SetDirty(t0);
            DanjiJitgi(); DanjiNol(sc);
            foreach (var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { var f = GameObjectUtility.GetStaticEditorFlags(r.gameObject) & ~StaticEditorFlags.BatchingStatic; if (!r.GetComponentInParent<Canvas>()) GameObjectUtility.SetStaticEditorFlags(r.gameObject, f); }
            EditorSceneManager.SaveScene(sc, DanjiPath);
            if (Shot.Arg("gi", "1") != "0")
            {
                var gi = new List<GameObject>(); foreach (var nm in new[] { "놀이터 모양", "길끝" }) foreach (var r in Ppuri(sc, nm).GetComponentsInChildren<MeshRenderer>()) { if (r.transform.parent && r.transform.parent.name is "그네" or "dol") continue; GameObjectUtility.SetStaticEditorFlags(r.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic); r.receiveGI = ReceiveGI.LightProbes; gi.Add(r.gameObject); }
                EditorSceneManager.SaveScene(sc, DanjiPath); BuildSuper.Bounce("Danji", DanjiPath, new Vector3(0, 3, 20), new Vector3(46, 8, 58), 1.2f); BuildSuper.Reflection("Danji", new Vector3(0, 2.2f, 14), new Vector3(96, 40, 120)); foreach (var g in gi) if (g) GameObjectUtility.SetStaticEditorFlags(g, 0);
            }
            EditorSceneManager.SaveScene(sc, DanjiPath); AssetDatabase.SaveAssets(); Debug.Log("[Build] 단지랑 놀이터 다 짬");
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }
    // 생울타리 튼 데(유니티 x). 서쪽은 놀이터 문이랑 똑바로 이어짐
    static readonly (float a, float b)[] Teum = { (-8.3f, -5.7f), (6.7f, 9.5f) };
    static bool Tteun(float x) => Teum.Any(q => x > q.a && x < q.b);
    // 옮겨 심을 자리에 있던 것에서 조각을 갈아 끼움
    static void Gara(string n, string name, Func<Vector3, bool> want, (float, float)[] gu = null, Func<Vector3, bool> guE = null) { var w = old_.Cast<Transform>().First(t => t.name == n); var o = Jogak(old_, n, name, want, gumeong: gu, gumeongE: guE); o.GetComponent<Renderer>().sharedMaterials = w.GetComponentInChildren<Renderer>().sharedMaterials; GameObjectUtility.SetStaticEditorFlags(o, StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic); UnityEngine.Object.DestroyImmediate(w.gameObject); o.name = n; }
    static void DanjiJitgi()
    {
        root = new GameObject("길끝").transform; mak = new GameObject("맵 끝") { layer = Mak }; mak.transform.SetParent(root, false);
        // 단지 뒤를 막던 벽은 떼고, 생울타리는 튼 데만 남기고 막음
        Tteo(b => Ga(b.min.z, 18.5f) && b.size.x > 40, 1); Tteo(b => Ga(b.max.x, -20.4f) && Ga(b.max.z, 21), 1); foreach (var (a, b) in new[] { (-20.4f, Teum[0].a), (Teum[0].b, Teum[1].a), (Teum[1].b, 20.4f) }) Sangja("막힌 데", a, b, 18.55f, 19.5f, .95f);
        // 105동을 뒤로 물리고, 벽에 붙은 동 번호도 따라감
        foreach (var t in old_.Cast<Transform>().Where(t => t.name == "105동").ToArray()) UnityEngine.Object.DestroyImmediate(t.gameObject); bool Beonho(Vector3 c) => c.z > 5 && c.y < -20; Gara("danD", "번호뺌", c => !Beonho(c)); Gara("danF", "튼울타리", c => true, System.Array.ConvertAll(Teum, q => (-q.b, -q.a)), c => c.y < -18.1f);
        { var t = Mu("105동"); Put(t, "danC").name = "danC"; Puts(t, "danG0", "danG1", "neQ"); Dugi(t, 0, Dwi, 180); foreach (Transform q in t) q.localPosition += Vector3.up * (q.name == "danC" ? -.01f : -.005f); Makgi(t.Find("danC").gameObject); Jogak(Mu("105동 번호"), "danD", "105번호", Beonho, 0, Dwi - 21); }
        // 둘레. 동쪽은 107동이 이어지고 서쪽은 담이 이어짐. 단지 뒷길로 나가는 데는 트임
        { var t = Mu("담"); Damjang(t, 20.6f, 23.5f, 90, 1); Damjang(t, 20.6f, 46.7f, 90, 4); Damjang(t, -20.6f, 49, 90, 5); foreach (float z in new[] { -3.2f, -9.0f }) Damjang(t, -20.6f, z, 90, 1); } Makdong(24.6f, 50, -90);
        Beok(-23, -22.7f, -9, 28, 3, false); Beok(-23, -20, 27, 27.4f, 3, false); Beok(-23, -20, -7.3f, -6.9f, 3, false); Beok(-20.8f, -20.3f, -8, 0, 3, false); Beok(-20.9f, -20.3f, 0, 4.6f, 3, false); Beok(-20.9f, -20.3f, 13.6f, 20.3f, 3, false); Beok(-20.9f, -20.3f, 23, 48, 3, false); Beok(20.3f, 21, -1, 48, 3, false); Beok(-21, 21, 45.3f, 46, 3, false);
        // 바닥. 단지 마당에 깐 것을 뒤로 이어 깖
        { var t = Mu("뒷마당"); for (int i = 0; i < 3; i++) { Put(t, "danG2", 0, 14.9f + 9.6f * i); Put(t, "danG3", 0, 14.9f + 9.6f * i); } t.position = Vector3.down * .014f; foreach (Transform q in t) foreach (var r in q.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off; }
        Pan("뒷길 보도", -20.3f, 13.2f, 20.45f, 22.75f, -.004f, Bodo);
        // 튼 자리 끝은 둥근 덤불로 마무름
        foreach (var (a, b) in Teum) foreach (var (x, k) in new[] { (a - .22f, 0), (b + .22f, 1) }) for (int i = 0; i < 2; i++) { var q = Jogak(root, "neH", "덤불", c => c.y > 8.2f && c.x > .30f && c.x < .98f, x + (k == 0 ? -.42f : .42f) * i, 19 + (i == 0 ? .06f : -.10f), k * 130 + i * 70 + x * 20, new Vector3(-.64f, 0, -8.54f)); q.transform.localScale = new Vector3(1.55f, 1.62f - i * .1f, 1.55f); q.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.On; }
        // 105동 앞 차 대는 데. 금 사이에 하나씩
        Pan("주차장", -20.3f, -13.2f, 22.75f, 43.1f, -.006f, Sem);
        for (int i = 0; i <= 6; i++) Pan("주차 금", -20.2f, -15.6f, 25.1f + i * 2.5f, 25.2f + i * 2.5f, .0f, Hin); foreach (var (c, i, a) in new[] { ("dcar1", 0, 90f), ("dcar0", 1, 271f), ("dcar2", 3, 89f), ("dcar1", 4, 269f), ("dcar0", 5, 91f) }) { float z = 26.4f + i * 2.5f; Put(root, c, -17.9f, z, a); Cha(-20.1f, -15.7f, z - .88f, z + .88f, c == "dcar2" ? 1.9f : 1.4f); }
        foreach (var (c, x, z, a) in new[] { ("dcar0", 16.35f, 36.1f, 1f), ("dcar2", 18.75f, 31.2f, 181f), ("dcar1", 18.75f, 26.6f, -2f) }) { Put(root, c, x, z, a); Cha(x - .9f, x + .9f, z - 2.2f, z + 2.2f, c == "dcar2" ? 1.9f : 1.4f); }
        // 나무, 가로등
        foreach (var (x, z, a, s) in new[] { (21.7f, 24.0f, 60f, 1.1f), (21.8f, 33.6f, 200f, 1.15f), (21.7f, 42.0f, 310f, 1.0f), (-14.5f, 24.0f, 20f, .95f), (-14.6f, 41.6f, 140f, 1.1f), (-22.0f, 30.5f, 80f, 1f), (-31.6f, 20.4f, 30f, 1f) }) Namu(x, z, a, s); foreach (var (x, z) in new[] { (-10.6f, 20.0f), (12.6f, 20.0f), (14.9f, 34.6f), (-14.2f, 33.0f) }) { Jogak(root, "danD", "가로등", c => Mathf.Abs(c.x - 4.4f) < .5f && Mathf.Abs(c.y + 14.6f) < .34f && (c.z > 3.4f || Mathf.Abs(c.x - 4.4f) < .15f), x, z, 0, new Vector3(-4.4f, 0, 14.6f)); Gidung_(x, z, .13f, 3.9f); }
        // 길 건너. 놀이터가 이쪽으로 왔으니 그 자리는 옆 동
        Ppae("길 건너 상가", b => true); Ppae("mtree", b => b.center.x < -20.5f); Sangga(-37.6f, 4, 90); Makdong(-43.5f, 40, 90); Makdong(-62, 86, 180); Pan("건너 보도", -37.6f, -30.2f, -60, -12, -.01f, Bodo); Pan("건너 보도", -31.2f, -30.2f, -12.2f, 70, -.01f, Bodo); Hoeng(-29.9f, -22.9f, 6.9f, 11.0f, .0f, true); { var t = Mu("옆 가게"); Jogak(t, "nolD", "왼쪽", c => c.x > 21, 0, 0); t.SetPositionAndRotation(new Vector3(-23.7f, 0, 8), Quaternion.Euler(0, -90, 0)); }
        Ppae("먼 땅", b => true); Ppae("앞길 보도", b => true); { const float x0 = -23.05f, x1 = -20.55f, z0 = -11.6f, z1 = -6.4f; var far = Saek("FarDay", "#8c8778"); Pan("먼 땅", -150, x0, -150, 150, -.05f, far); Pan("먼 땅", x1, 150, -150, 150, -.05f, far); Pan("먼 땅", x0, x1, -150, z0, -.05f, far); Pan("먼 땅", x0, x1, z1, 150, -.05f, far); Pan("앞길 보도", -22.8f, -20.3f, -70, z0, .0f, Bodo); Pan("앞길 보도", -22.8f, -20.3f, z1, 70, .0f, Bodo); } Ppae("앞길", b => true); Ppae("가운뎃줄", b => true); Pan("찻길", -30.2f, -22.8f, -75, 75, -.02f, Dol); Makdong(-24, 80, 180); Makdong(-24, -80, 0);
        Jiha(-21.8f, -9.0f, 180);
    }
    static void Cha(float x0, float x1, float z0, float z1, float h) => Sangja("차", x0, x1, z0, z1, h, 0);
    static void Sangja(string n, float x0, float x1, float z0, float z1, float h, int ly = Mak) { var g = new GameObject(n) { layer = ly }; g.transform.SetParent(root, false); var c = g.AddComponent<BoxCollider>(); c.center = new Vector3((x0 + x1) / 2, h / 2, (z0 + z1) / 2); c.size = new Vector3(x1 - x0, h, z1 - z0); }
    static void Gidung_(float x, float z, float r, float h) { var g = new GameObject("기둥") { layer = Mak }; g.transform.SetParent(root, false); g.transform.position = new Vector3(x, h / 2, z); var c = g.AddComponent<CapsuleCollider>(); c.radius = r; c.height = h; }
    static void Namu(float x, float z, float a, float s) { var o = Put(root, "mtree", x, z, a, s); var leaf = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/neH/namu.mat"); if (leaf) foreach (var r in o.GetComponentsInChildren<Renderer>()) r.sharedMaterial = leaf; Gidung_(x, z, .2f * s, 2.6f); }
    // 놀이터. 얼음땡에서 쓰던 것에서 둘레에 세웠던 건물이랑 길을 걷어 냄. 막히는 자리는 켤 때 EolMap이 세움
    static void DanjiNol(Scene sc)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Eol/Nori.prefab"), sc); PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction); g.name = "놀이터 모양"; foreach (var t in g.transform.Cast<Transform>().ToArray()) if (t.name is not ("배경" or "기구")) UnityEngine.Object.DestroyImmediate(t.gameObject);
        foreach (var t in g.transform.Find("배경").Cast<Transform>().ToArray()) if (t.name is not ("neG" or "neB" or "neH" or "neD")) UnityEngine.Object.DestroyImmediate(t.gameObject); foreach (var t in g.transform.Find("기구").Cast<Transform>().ToArray()) if (t.name == "나무" && (t.position.x < -9 || t.position.x > 14 || t.position.z < -8 || t.position.z > 9.6f)) UnityEngine.Object.DestroyImmediate(t.gameObject);
        foreach (var c in g.GetComponentsInChildren<Collider>()) UnityEngine.Object.DestroyImmediate(c);
        // 105동 쪽으로 뒷문. 울타리는 기둥 사이 한 칸, 회양목은 네 포기
        { var bg = g.transform.Find("배경"); void Kkeut(string n, string name, (float, float)[] gu, Func<Vector3, bool> e, Func<Vector3, bool> want) { var w = bg.Find(n); var m = w.GetComponentInChildren<Renderer>().sharedMaterials; var o = Jogak(bg, n, name, want, gumeong: gu, gumeongE: e); o.GetComponent<Renderer>().sharedMaterials = m; UnityEngine.Object.DestroyImmediate(w.gameObject); o.name = n; } Kkeut("neB", "뒷문", new[] { (-10.513f, -8.790f) }, c => c.y < -9.75f && c.y > -10.1f && c.z > .16f, c => true); Kkeut("neH", "뒷문", null, null, c => !(c.y < -10.0f && c.y > -11.2f && c.x > -10.80f && c.x < -8.587f)); }
        g.transform.position = NolJari;
    }
    static void DanjiSajin(string o)
    {
        System.IO.Directory.CreateDirectory(o); foreach (var f in UnityEngine.Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) { f.Bind(); f.Pose(1.2f, 0); } var c = new GameObject("눈").AddComponent<Camera>(); var ex = UnityEngine.Rendering.Universal.CameraExtensions.GetUniversalAdditionalCameraData(c); ex.renderPostProcessing = true; c.fieldOfView = 58; c.nearClipPlane = .1f; c.farClipPlane = 400; for (int k = 0; k < 3; k++) Jjik(c, $"{o}/_.png", 96, 54);
        foreach (var (n, at, to) in new[] { ("a_마당에서뒤", new Vector3(-2, 2.2f, 6), new Vector3(-6, 1.4f, 24)), ("b_트인데", new Vector3(-7, 2, 14), new Vector3(-7, 1.2f, 26)), ("c_놀이터문", new Vector3(-7, 2.2f, 21), new Vector3(-3, 1.2f, 32)), ("d_놀이터안", new Vector3(-9, 2.2f, 27), new Vector3(8, 1.2f, 36)), ("e_놀이터에서단지", new Vector3(4, 2.4f, 38), new Vector3(-2, 2, 10)), ("f_뒷길동", new Vector3(-16, 2, 21.6f), new Vector3(10, 1.4f, 21.6f)), ("g_뒷길서", new Vector3(8, 2, 21.6f), new Vector3(-22, 1.4f, 21.6f)), ("h_주차", new Vector3(-13.6f, 2.2f, 42), new Vector3(-17, 1, 26)), ("i_동쪽", new Vector3(15, 2.2f, 22), new Vector3(17, 1.2f, 42)), ("m_뒷문", new Vector3(7.2f, 2, 46.5f), new Vector3(6.6f, .8f, 36)), ("j_길가", new Vector3(-21.6f, 2.2f, 16), new Vector3(-21.2f, 1.6f, 40)), ("k_하늘", new Vector3(-26, 26, -8), new Vector3(2, 0, 26)), ("l_정문에서", new Vector3(-21.6f, 2.2f, 9), new Vector3(8, 1.6f, 18)) }) { c.transform.position = at; c.transform.LookAt(to); Jjik(c, $"{o}/{n}.png", 960, 540); }
        c.orthographic = true; c.orthographicSize = 30; ex.renderPostProcessing = false; c.transform.SetPositionAndRotation(new Vector3(-2, 60, 20), Quaternion.Euler(90, 0, 0)); c.farClipPlane = 100; Jjik(c, $"{o}/z_위.png", 1600, 900); UnityEngine.Object.DestroyImmediate(c.gameObject);
    }
}
