using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static BuildSuper;

// 문방구 앞이랑 교실 장면을 처음부터 다시 짜기. ./shot.sh mun 폴더, ./shot.sh gyo 폴더. 뒤에 -gi 0 을 붙이면 빛은 안 구움
// 자리는 블렌더 좌표(앞 -y, 위 +z). P()가 유니티로 바꿔 줌
public static class BuildPlaces
{
    public static void Mun() => Run("Mun", MakeMun);
    public static void Gyo() => Run("Gyo", MakeGyo);

    static void Run(string n, Action make)
    {
        int code = 0; try
        {
            string path = $"Assets/Scenes/{n}.unity"; bool quick = Shot.Arg("quick", "0") == "1";      // quick이면 구운 빛은 두고 사람이랑 놀이만 다시
            AssetDatabase.Refresh(); if (quick)
            {
                var sc = EditorSceneManager.OpenScene(path); foreach (var o in sc.GetRootGameObjects()) if (o.name != "골목" && o.name != "튕긴 빛" && o.name != "비침") UnityEngine.Object.DestroyImmediate(o); fresh = false; make(); EditorSceneManager.SaveScene(sc);
            }
            else
            {
                Pipeline(); var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); fresh = true; make(); Directory.CreateDirectory("Assets/Scenes"); EditorSceneManager.SaveScene(sc, path); if (Shot.Arg("gi", "1") != "0") bounce(); EditorSceneManager.SaveScene(sc, path);
            }
            AssetDatabase.SaveAssets(); Debug.Log("[Build] " + n + " 다 짬"); if (Shot.Arg("out", "-") != "-") Shot.TakeAll(Shot.Arg("out", ""), Shot.Arg("only", "all"));
        }
        catch (Exception e) { Debug.LogException(e); code = 1; }
        EditorApplication.Exit(code);
    }
    static bool fresh; static Action bounce;

    // ── 문방구 앞 ── 6월 맑은 오후, 학교 끝난 시간
    const float PaengX = -1.55f, PaengY = -2.75f, GomuX = 2.35f, GomuY = -2.55f, TrkX = 8.40f, TrkY = -2.05f, TrkZ = .2785f;
    static void MakeMun()
    {
        Transform w; if (fresh)
        {
            w = new GameObject("골목").transform; foreach (var n in new[] { "munA", "munB", "mun_sign", "mun_in", "mun_out", "mun_glass", "munL", "munR", "munS", "mcurb", "munW1", "munW2", "munW3", "munRd" }) Place(n, Vector3.zero, 0, 0, w);
            foreach (var (x, y, a, s) in new[] { (-6.1f, -3.75f, 20f, 1f), (6.2f, -3.75f, 200f, .94f), (-11.8f, -3.75f, 100f, 1.05f), (12.4f, -3.75f, 300f, 1f) }) Place("mtree", P(x, y), a, 0, w).transform.localScale = Vector3.one * s;
            var far = Simple("Assets/Settings/FarDay.mat", Hex("#8c8778"), .1f); Slab(w, "먼 땅", new Vector3(0, -.36f, 0), new Vector3(260, .1f, 260), far); foreach (int s in new[] { -1, 1 }) { Slab(w, "먼 길", P(s * 45, -7.8f, -.19f), new Vector3(60, .1f, 6.8f), Simple("Assets/Settings/FarRoad.mat", Hex("#3b3834"), .15f)); Slab(w, "먼 보도", P(s * 45, -2.1f, -.06f), new Vector3(60, .12f, 4.6f), Simple("Assets/Settings/FarWalk.mat", Hex("#a39a8c"), .1f)); }
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) { float h = 6.5f + (i * 37 + (s > 0 ? 3 : 0)) % 5; Slab(w, "먼 집", P(s * (16.2f + i * 8.3f), 3.6f, h / 2), new Vector3(7.6f, h, 7), Simple($"Assets/Settings/FarHouse{(i + (s > 0 ? 1 : 0)) % 4}.mat", Hex(new[] { "#b98f74", "#cfc3ac", "#9c6f5a", "#bcb8ae" }[(i + (s > 0 ? 1 : 0)) % 4]), .1f)); }
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 7; i++) { float h = 6 + i * 53 % 7; Slab(w, "먼 집", P(s * (62 + i * 31 % 9), -26 + i * 8.6f, h / 2), new Vector3(9, h, 8), Simple($"Assets/Settings/FarHouse{i % 4}.mat", Hex(new[] { "#b98f74", "#cfc3ac", "#9c6f5a", "#bcb8ae" }[i % 4]), .1f)); if (i < 5) Slab(w, "먼 집", P(s * (19 + i * 9), -20, 3 + i % 3), new Vector3(7.8f, 6 + i % 3 * 2, 8), Simple($"Assets/Settings/FarHouse{(i + 2) % 4}.mat", Hex(new[] { "#b98f74", "#cfc3ac", "#9c6f5a", "#bcb8ae" }[(i + 2) % 4]), .1f)); }
            bounce = () => { Bounce("Mun", "Assets/Scenes/Mun.unity", P(0, -3.4f, 2.6f), new Vector3(24, 8, 17), .75f); Reflection("Mun", P(0, -3.6f, 1.7f), new Vector3(44, 16, 30)); };
        }
        else w = GameObject.Find("골목").transform; var old = w.Find("막힌 데"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); old = w.Find("팽이판"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); old = w.Find("트랙"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); old = w.Find("기둥"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        var g = new GameObject("막힌 데"); g.transform.SetParent(w); void B(float x0, float x1, float y0, float y1, float z0, float z1) => Box(g, x0, x1, y0, y1, z0, z1);
        B(-40, 40, -4.4f, 9, -1, 0); B(-40, 40, -11.4f, -4.4f, -1, -.14f); B(-40, 40, -30, -11.4f, -1, 0); B(-4, 4, -.02f, 7, 0, 9); B(-12, -4, -.02f, 7, 0, 7); B(4, 12, -.02f, 7, 0, 7); B(-3.45f, -.62f, -.80f, 0, 0, .85f); B(.84f, 1.32f, -.56f, 0, 0, 1.25f); B(-14.2f, -13.8f, -13, 2, 0, 6); B(13.8f, 14.2f, -13, 2, 0, 6); B(-16, 16, -12.4f, -11.75f, 0, 4);
        var thin = new GameObject("기둥") { layer = Thin }; thin.transform.SetParent(w); foreach (var x in new[] { -6.1f, 6.2f, -11.8f, 12.4f }) { var c = thin.AddComponent<CapsuleCollider>(); c.center = P(x, -3.75f, 1.5f); c.radius = .22f; c.height = 3; }
        var pan = Place("pan", P(PaengX, PaengY, .004f), 0, 0, w); pan.name = "팽이판"; foreach (var r in pan.GetComponentsInChildren<Renderer>()) GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); Box(pan, 0, 0, 0, 0, 0, 0); var pc = pan.GetComponent<BoxCollider>(); pc.center = new Vector3(0, .4f, 0); pc.size = new Vector3(.44f, .8f, .44f); pan.layer = Thin;
        var trk = Place("track", P(TrkX, TrkY, TrkZ), 0, 0, w); trk.name = "트랙"; foreach (var r in trk.GetComponentsInChildren<Renderer>()) { GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); r.shadowCastingMode = ShadowCastingMode.TwoSided; } trk.layer = Thin; var tc = trk.AddComponent<BoxCollider>(); tc.center = new Vector3(0, .13f, -.085f); tc.size = new Vector3(3.3f, .8f, 1.64f);

        Day(new Vector3(.50f, .92f, .56f), new Color(1, .955f, .87f), 3.1f, new Color(.60f, .74f, .98f), new Color(.80f, .80f, .80f), new Color(.46f, .42f, .37f), new Color(.70f, .80f, .90f), .0042f); Look("Mun", .02f, 13, 10, 4, .16f, .26f);
        var lamps = new GameObject("가게 불").transform; foreach (var x in new[] { -2.2f, .9f }) White(lamps, P(x, 2.0f, 2.45f), 5.5f, 5.0f, x < 0);
        var boy = Folk("boy", .3f, -3.55f, 180); boy.seed = 1.3f; Player(boy); var deok = Folk("deok", PaengX + .60f, PaengY, 90); deok.seed = 5.2f; deok.wrist = new Vector3(.208f, .624f, .022f); DayFolk(boy, "boy", MunLit, MunShade); DayFolk(deok, "deok", MunLit, MunShade); boy.look = Bone(deok.transform, "Head"); boy.lookRange = 2.5f;
        Dust(); var pm = GameObject.Find("먼지").GetComponent<ParticleSystem>(); var em = pm.emission; em.rateOverTime = 14; Airs("cicada");
        var t = Basics(boy, out var hud, out var cam); var song = GameObject.Find("노래").GetComponent<AudioSource>();

        // 팽이
        var ps = new GameObject("팽이 자리"); ps.transform.SetPositionAndRotation(P(PaengX, PaengY, .004f), Quaternion.Euler(0, 180, 0)); var pg = ps.AddComponent<Paeng>(); Hook(pg, t, hud, cam, song, "팽이 싸움"); pg.stand = .60f; pg.pan = pan.transform; pg.topMat = Mat("paeng"); pg.yongMesh = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/yong/yong.fbx").OfType<Mesh>().First(); pg.hoModel = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/baekho/baekho.fbx"); pg.yongMat = Beast("yong", true); pg.hoMat = Beast("baekho", false); pg.stormMat = Paint("storm", "Makcha/Storm"); pg.beamMat = Paint("beam", "Makcha/Beam"); pg.parts = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/paeng/paeng.fbx").OfType<Mesh>().ToArray(); Debug.Log("[Build] 팽이 조각 " + string.Join(", ", pg.parts.Select(m => $"{m.name} {(m.bounds.center * 1000).ToString("0")} {(m.bounds.size * 1000).ToString("0")}")));
        // 고무 딱지
        var gs = new GameObject("고무 딱지판"); gs.transform.SetPositionAndRotation(P(GomuX, GomuY), Quaternion.Euler(0, 180, 0)); var d = gs.AddComponent<Ddak>(); d.rubber = true; d.word = "고무 딱지"; d.near = .85f; d.son = pg.son = BuildSuper.Fist(MunLit, MunShade); pg.left = BuildSuper.Fist(MunLit, MunShade); pg.left.name = "내 왼손"; pg.left.left = true; d.stage = gs.transform; d.talk = t.talk; d.song = song; d.walkCam = t.cam; d.me = pg.me; d.him = pg.him; d.hud = hud; d.cam = cam; d.ringMat = pg.ringMat; d.puffMat = pg.puffMat; d.cardMat = Jelly(); d.coinMat = Coin(); d.shellMat = Shell();
        var owner = new GameObject("문방구 아저씨"); owner.transform.position = P(.9f, .3f, 1.45f); d.granny = owner.transform; var mc = new GameObject("뽑기 앞"); mc.transform.SetPositionAndRotation(P(1.06f, -1.02f), Quaternion.Euler(0, 180, 0)); d.machine = mc.transform;
        var gm = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/gomu/gomu.fbx").OfType<Mesh>().ToArray(); var sheet = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/ddakji/ddakji.fbx").OfType<Mesh>().First(); d.shapes = Enumerable.Repeat(sheet, 6).Concat(new[] { "dino", "moon", "robo", "ghost", "frog", "king" }.Select(q => gm.First(m => m.name.Contains("gm_" + q)))).ToArray(); d.ear = Src(gs); d.mouth0 = Src(gs); d.mouth1 = Src(gs); Measure(d, "골목", "munW");
        hud.icons = Icons("gm", 6, i => (d.shapes[6 + i], null, Quaternion.identity)); hud.icons = new Sprite[6].Concat(hud.icons).ToArray(); var pi = Icons("lun", 2, i => (pg.parts.First(m => m.name == "rg" + i), pg.topMat, Quaternion.identity)); pg.marks = pi;
        // 미니카 트랙. 문방구 옆 문 닫은 가게 앞에 상자 받치고 판자 깔아 놓은 것
        var ms = new GameObject("미니카 자리"); ms.transform.SetPositionAndRotation(P(TrkX, TrkY, TrkZ), Quaternion.Euler(0, 180, 0)); var mi = ms.AddComponent<Mini>(); Hook(mi, t, hud, cam, song, "미니카 경주", pg.me, pg.him); mi.son = pg.son; mi.left = pg.left; mi.home = false; mi.carMat = Mat("mini"); mi.parts = Meshes("mini"); mi.marks = Icons("car", 3, i => (mi.parts.First(m => m.name == "car" + i), mi.carMat, Quaternion.identity));
        t.things = new Thing[] { pg, d, mi, Way(P(-12.6f, -2.4f), "Super", "문방구 쪽 길", "샛별 슈퍼 앞", "슈퍼 가기", P(-13.6f, -2.4f)), Way(P(0, -11.1f), "Gyo", "뒷문", "4학년 교실", "학교 들어가기", null) };
        Pick(t, (P(PaengX - .75f, PaengY - .45f), 205, "팽이"), (P(GomuX - .75f, GomuY - .5f), 205, "고무"), (P(TrkX - 2.05f, TrkY + .55f), 250, "미니카"), (P(-11.6f, -2.4f), 270, "슈퍼 쪽 길"), (P(0, -10.4f), 180, "학교 앞"));

        var root = new GameObject("사진 자리").transform; void C(string n, Vector3 at, Vector3 look, float fov) => Eyes(root, n, at, look, fov);
        C("mun", P(4.6f, -10.2f, 3.0f), P(-.4f, -.6f, 2.0f), 52); C("street", P(-6.5f, -4.0f, 1.5f), P(1.0f, -1.2f, 1.35f), 54); C("door", P(1.1f, -4.0f, 1.35f), P(.6f, 1, 1.15f), 50); C("school", P(2.2f, -1.6f, 1.7f), P(-1.0f, -14, 2.4f), 56); C("play", P(.3f, -3.55f, 1.05f) + Quaternion.Euler(17, 180, 0) * Vector3.back * 4.6f, P(.3f, -3.55f, 1.05f), 40); C("paeng", P(PaengX, PaengY - 2.4f, .95f), P(PaengX, PaengY, .45f), 34); C("pan", P(PaengX - .2f, PaengY - .8f, .6f), P(PaengX, PaengY, .03f), 38); C("track", P(TrkX - .2f, TrkY - 2.7f, 1.55f), P(TrkX, TrkY + .2f, .45f), 48); C("cars", P(TrkX - .2f, TrkY + .2f, .80f), P(TrkX + .15f, TrkY + .85f, .30f), 44); C("gacha", P(1.5f, -1.75f, 1.0f), P(1.0f, -.3f, .8f), 44);
    }

    // ── 4학년 교실 ── 점심시간. 창으로 해가 들어옴
    const float DeskX = .33f, DeskY = -.10f, DeskTop = .68f, JiuX = -1.72f; static readonly Vector3 GyoSun = new Vector3(.80f, .66f, .18f);
    static void MakeGyo()
    {
        Transform w; if (fresh)
        {
            w = new GameObject("골목").transform; foreach (var n in new[] { "gyo", "gyo_fl", "gyo_prop", "gyo_back", "gyo_curt", "gyo_out" }) Place(n, Vector3.zero, 0, 0, w); var q = new System.Random(5); float J(float k) => ((float)q.NextDouble() - .5f) * k;
            for (int r = 0; r < 5; r++) for (int c = 0; c < 6; c++)
            {
                float x = (c / 2 - 1) * 2.05f + (c % 2 == 0 ? -.33f : .33f), y = DeskY + (2 - r) * .98f; if (x > 1.2f && r == 0) continue; bool mine = r == 2 && (c == 3 || c == 1), front = r == 1 && (c == 3 || c == 1); if (mine) { Place("desk", P(x, y), 0, 0, w).name = "책상 나"; continue; }
                Place("desk", P(x + J(.03f), y + J(.03f) + (front ? .14f : 0)), J(3), 0, w); if (front) continue; float push = q.NextDouble() < .6 ? .16f : -.02f; Place("chair", P(x + J(.05f), y - .34f + push + J(.04f)), J(12), 0, w);
            }
            bounce = () => { Bounce("Gyo", "Assets/Scenes/Gyo.unity", P(0, 0, 1.52f), new Vector3(7.3f, 3.0f, 8.3f), .5f); Reflection("Gyo", P(0, -.6f, 1.6f), new Vector3(7.4f, 3.05f, 8.4f)); };
        }
        else w = GameObject.Find("골목").transform; foreach (var n in new[] { "막힌 데", "의자 나", "의자 덕배", "의자 나2", "의자 덕배2", "그늘" }) { var old = w.Find(n); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); }
        var g = new GameObject("막힌 데"); g.transform.SetParent(w); void B(float x0, float x1, float y0, float y1, float z0, float z1) => Box(g, x0, x1, y0, y1, z0, z1);
        B(-6, 6, -6, 6, -1, 0); B(-6, 6, -6, 6, 3.0f, 4); B(-4.5f, -3.45f, -5, 5, 0, 3.2f); B(3.68f, 4.5f, -5, 5, 0, 3.2f); B(-5, 5, 4.05f, 5, 0, 3.2f); B(-5, 5, -5, -3.80f, 0, 3.2f); B(1.3f, 2.7f, 2.5f, 3.2f, 0, .8f);
        var low = new GameObject("책상 막힘") { layer = Thin }; low.transform.SetParent(g.transform); for (int c = -1; c <= 1; c++) Box(low, c * 2.05f - .64f, c * 2.05f + .64f, DeskY - 2.55f, DeskY + (c == 1 ? 1.25f : 2.2f), 0, .9f);

        Day(GyoSun, new Color(1, .95f, .84f), 4.2f, new Color(.62f, .74f, .95f), new Color(.72f, .72f, .72f), new Color(.45f, .42f, .38f), new Color(.80f, .87f, .94f), .002f); Look("Gyo", .75f, 8, 4, 2, .22f, .55f);
        var lamps = new GameObject("형광등").transform; foreach (var x in new[] { -1.7f, 1.7f }) foreach (var y in new[] { -2.4f, 1.6f }) White(lamps, P(x, y, 2.05f), 1.3f, 5.0f, false);
        float stand = .42f; var boy = Folk("boy", 1.35f, -2.9f, 180); boy.seed = 1.3f; Player(boy); var deok = Folk("deok", DeskX, DeskY + stand, 0); deok.seed = 5.2f; deok.wrist = new Vector3(.208f, .624f, .022f); DayFolk(boy, "boy", GyoLit, GyoShade); DayFolk(deok, "deok", GyoLit, GyoShade); boy.look = Bone(deok.transform, "Head"); boy.lookRange = 2.5f; UnityEngine.Object.DestroyImmediate(deok.GetComponent<CapsuleCollider>());
        Dust(); var pm = GameObject.Find("먼지"); pm.transform.position = P(-1.6f, 0, 1.5f); var sh = pm.GetComponent<ParticleSystem>().shape; sh.scale = new Vector3(3.6f, 2.4f, 7); Airs("");
        var t = Basics(boy, out var hud, out var cam); t.cam.yawLimit = new Vector2(-9999, 9999); t.cam.dist = 3.0f; t.cam.distLimit = new Vector2(1.6f, 4.2f); t.cam.yaw = 180;

        var hs = new GameObject("학종이 자리"); hs.transform.SetPositionAndRotation(P(DeskX, DeskY, DeskTop), Quaternion.Euler(0, 90, 0)); var h = hs.AddComponent<Hak>(); Hook(h, t, hud, cam, GameObject.Find("노래").GetComponent<AudioSource>(), "학종이 따먹기"); h.stand = stand; h.near = 1.0f; h.chair0 = Chair(w, "의자 나", P(DeskX, DeskY - stand), 0); h.chair1 = Chair(w, "의자 덕배", P(DeskX, DeskY + stand), 180);
        h.printMat = Paper("Hak", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/hak/hak_C.jpg")); h.backMat = Paper("HakBack", null); hud.icons = HakIcon(); h.son = BuildSuper.Fist(GyoLit, GyoShade); h.left = BuildSuper.Fist(GyoLit, GyoShade); h.left.name = "내 왼손"; h.left.left = true;
        // 지우개 따먹기. 학종이 자리에서 통로 건너
        var js = new GameObject("지우개 자리"); js.transform.SetPositionAndRotation(P(JiuX, DeskY, DeskTop), Quaternion.Euler(0, 90, 0)); var ji = js.AddComponent<Jiu>(); Hook(ji, t, hud, cam, GameObject.Find("노래").GetComponent<AudioSource>(), "지우개 따먹기", h.me, h.him); ji.son = h.son; ji.home = false; ji.stand = stand; ji.near = 1.0f; ji.chair0 = Chair(w, "의자 나2", P(JiuX, DeskY - stand), 0); ji.chair1 = Chair(w, "의자 덕배2", P(JiuX, DeskY + stand), 180); ji.rubberMat = Mat("jiu"); ji.parts = Meshes("jiu"); ji.marks = Icons("jk", 6, i => (ji.parts.First(m => m.name == "jk" + i), ji.rubberMat, Quaternion.identity));
        var veil = GameObject.CreatePrimitive(PrimitiveType.Quad); veil.name = "그늘"; UnityEngine.Object.DestroyImmediate(veil.GetComponent<Collider>()); veil.transform.SetParent(w, false); veil.transform.SetPositionAndRotation(P(JiuX, DeskY + .06f, DeskTop) + GyoSun.normalized * 1.3f, Quaternion.LookRotation(-GyoSun)); veil.transform.localScale = new Vector3(1.7f, 1.1f, 1); veil.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;      // 지우개가 하얗게 날아가지 않게 커튼 친 것처럼 가림
        t.things = new Thing[] { h, ji, Way(P(3.45f, -3.05f, 0), "Mun", "학교 앞", "새싹문구 앞", "학교 끝! 문방구 가기", null) };
        Pick(t, (P(1.30f, -1.05f), 150, "학종이"), (P(-1.0f, -1.05f), 160, "지우개"), (P(2.9f, -2.9f), 135, "뒷문"));

        var root = new GameObject("사진 자리").transform; void C(string n, Vector3 at, Vector3 look, float fov) => Eyes(root, n, at, look, fov);
        C("gyo", P(3.3f, -3.4f, 1.75f), P(-1.0f, 2.2f, 1.05f), 66); C("back", P(-2.6f, 3.5f, 1.8f), P(1.0f, -3.0f, 1.1f), 66); C("window", P(2.6f, -.6f, 1.5f), P(-3.5f, .6f, 1.2f), 62); C("hak", P(DeskX + 1.55f, DeskY, 1.30f), P(DeskX, DeskY, .86f), 40); C("desk", P(DeskX + .75f, DeskY - .3f, 1.25f), P(DeskX, DeskY, .70f), 44); C("jiu", P(JiuX + 1.3f, DeskY, 1.45f), P(JiuX, DeskY, .74f), 40); C("rub", P(JiuX + .22f, DeskY, .98f), P(JiuX - .42f, DeskY, .68f), 40); C("board", P(0, -.8f, 1.5f), P(0, 4.2f, 1.5f), 60);
    }
    static Transform Chair(Transform w, string n, Vector3 at, float a) { var c = Place("chair", at, a, 0, w); c.name = n; foreach (var r in c.GetComponentsInChildren<Renderer>()) GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); return c.transform; }

    // ── 같이 쓰는 것 ──
    static readonly Color MunLit = new Color(1.0f, .97f, .92f), MunShade = new Color(.90f, .93f, 1.0f), GyoLit = new Color(1.02f, .97f, .90f), GyoShade = new Color(1.02f, .95f, .82f);
    static void DayFolk(FolkAnim f, string n, Color lit, Color shade) { string p = $"Assets/Art/{n}/{n}_{EditorSceneManager.GetActiveScene().name}{(lit == GyoLit ? "in" : "day")}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); var from = Cartoon(n); if (!m) { m = new Material(from); AssetDatabase.CreateAsset(m, p); } else m.CopyPropertiesFromMaterial(from); m.SetColor("_LitTint", lit); m.SetColor("_ShadeTint", shade); EditorUtility.SetDirty(m); foreach (var r in f.GetComponentsInChildren<Renderer>()) r.sharedMaterials = Enumerable.Repeat(m, r.sharedMaterials.Length).ToArray(); }
    static void Box(GameObject g, float x0, float x1, float y0, float y1, float z0, float z1) { var c = g.AddComponent<BoxCollider>(); c.center = P((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2); c.size = new Vector3(x1 - x0, z1 - z0, y1 - y0); }
    static void Slab(Transform w, string n, Vector3 at, Vector3 size, Material m) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); q.name = n; q.transform.SetParent(w); q.transform.position = at; q.transform.localScale = size; q.GetComponent<Renderer>().sharedMaterial = m; UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); }
    static Material Beast(string n, bool bend) { var m = Paint(n, "Makcha/Holo"); m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/{n}/{n}_C.jpg")); m.SetTexture("_ShadeMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/{n}/{n}_S.jpg")); m.SetFloat("_Bendy", bend ? 1 : 0); if (bend) m.EnableKeyword("_BEND"); else m.DisableKeyword("_BEND"); return m; }
    static Material Paint(string n, string shader) { string p = "Assets/Art/yong/" + n + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, p); } m.shader = Shader.Find(shader); EditorUtility.SetDirty(m); return m; }
    static AudioSource Src(GameObject g) { var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 0; return a; }
    static void White(Transform p, Vector3 at, float power, float range, bool shadow) { Lamp(p, at, power, range, shadow); p.GetChild(p.childCount - 1).GetComponent<Light>().color = new Color(.92f, .97f, 1); }
    static void Eyes(Transform root, string n, Vector3 at, Vector3 look, float fov) { var c = new GameObject("Shot_" + n).AddComponent<Camera>(); c.transform.SetParent(root); c.transform.position = at; c.transform.LookAt(look); Eye(c, fov); c.gameObject.SetActive(false); }
    static void Airs(string s) { Sound(); if (s == "") return; }

    static void Day(Vector3 from, Color sun, float power, Color sky, Color mid, Color ground, Color haze, float fog)
    {
        var s = new GameObject("해").AddComponent<Light>(); s.type = LightType.Directional; s.color = sun; s.intensity = power; s.shadows = LightShadows.Soft; s.lightmapBakeType = LightmapBakeType.Mixed; s.transform.rotation = Quaternion.LookRotation(-from); RenderSettings.sun = s;
        RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.ambientSkyColor = sky; RenderSettings.ambientEquatorColor = mid; RenderSettings.ambientGroundColor = ground; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = fog; RenderSettings.fogColor = haze;
        const string path = "Assets/Settings/DaySky.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (!m) { m = new Material(Shader.Find("Makcha/DuskSky")); AssetDatabase.CreateAsset(m, path); }
        m.SetVector("_SunDir", new Vector4(.50f, .92f, .56f, 0)); m.SetColor("_Top", new Color(.22f, .50f, .86f)); m.SetColor("_Mid", new Color(.55f, .77f, .95f)); m.SetColor("_Low", new Color(.84f, .92f, .97f)); m.SetFloat("_Cloud", .62f); m.SetFloat("_Exposure", 1.15f); EditorUtility.SetDirty(m); RenderSettings.skybox = m;
    }

    static void Look(string n, float exposure, float contrast, float sat, float warm, float vig, float bloom)
    {
        string path = $"Assets/Settings/{n}Post.asset"; AssetDatabase.DeleteAsset(path); var pr = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(pr, path); T Add<T>() where T : VolumeComponent { var c = pr.Add<T>(true); c.name = typeof(T).Name; AssetDatabase.AddObjectToAsset(c, pr); return c; }
        Add<Tonemapping>().mode.Override(TonemappingMode.ACES); var b = Add<Bloom>(); b.threshold.Override(1.1f); b.intensity.Override(bloom); b.scatter.Override(.64f); b.tint.Override(new Color(1, .95f, .86f)); b.highQualityFiltering.Override(true); var a = Add<ColorAdjustments>(); a.postExposure.Override(exposure); a.contrast.Override(contrast); a.saturation.Override(sat); var wb = Add<WhiteBalance>(); wb.temperature.Override(warm); wb.tint.Override(-2);
        var v = Add<Vignette>(); v.intensity.Override(vig); v.smoothness.Override(.55f); v.color.Override(new Color(.10f, .08f, .10f)); var g = Add<FilmGrain>(); g.type.Override(FilmGrainLookup.Thin2); g.intensity.Override(.10f); EditorUtility.SetDirty(pr); AssetDatabase.SaveAssets(); var o = new GameObject("화면 색").AddComponent<Volume>(); o.isGlobal = true; o.sharedProfile = pr;
    }

    // 말풍선, 만지기, 놀이 화면, 놀이 카메라
    static Toucher Basics(FolkAnim boy, out Hud hud, out DdakCam cam)
    {
        var talk = new GameObject("화면 글", typeof(RectTransform)).AddComponent<Talk>(); talk.bubble = BuildSuper.Pic("bubble", 44); talk.key = BuildSuper.Pic("key", 26); talk.tail = BuildSuper.Pic("tail", 0); talk.font = Letters(); var t = boy.gameObject.AddComponent<Toucher>(); t.walk = boy.GetComponent<Walker>(); t.body = boy; t.cam = Camera.main.GetComponent<FollowCam>(); t.talk = talk; t.ear = Src(boy.gameObject);
        hud = new GameObject("놀이 화면", typeof(RectTransform)).AddComponent<Hud>(); hud.paper = talk.bubble; hud.font = talk.font; cam = Lens(); return t;
    }
    internal static Mesh[] Meshes(string n) { var m = AssetDatabase.LoadAllAssetsAtPath($"Assets/Art/{n}/{n}.fbx").OfType<Mesh>().ToArray(); Debug.Log($"[Build] {n} 조각 " + string.Join(", ", m.Select(q => $"{q.name} {(q.bounds.min * 1000).ToString("0")}~{(q.bounds.max * 1000).ToString("0")}"))); return m; }
    internal static void Hook(Duel d, Toucher t, Hud hud, DdakCam cam, AudioSource song, string word, Acting me = null, Acting him = null)
    {
        d.word = word; d.near = .85f; d.stage = d.transform; d.talk = t.talk; d.song = song; d.walkCam = t.cam; d.hud = hud; d.cam = cam; d.me = me ? me : Act("boy"); d.him = him ? him : Act("deok"); d.ringMat = Glow("Assets/Fx/ring.mat", null); d.puffMat = Glow("Assets/Fx/puff.mat", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Fx/dot.png")); d.ear = Src(d.gameObject); d.mouth0 = Src(d.gameObject); d.mouth1 = Src(d.gameObject);
    }
    internal static Road Way(Vector3 at, string scene, string spot, string place, string word, Vector3? go) { var r = new GameObject("길목 " + place).AddComponent<Road>(); r.transform.position = at; r.scene = scene; r.spot = spot; r.place = place; r.word = word; r.near = 1.5f; if (go is Vector3 q) { var w = new GameObject("나갈 자리"); w.transform.SetParent(r.transform); w.transform.position = q; r.walk = w.transform; } return r; }

    internal static void Pick(Toucher t, params (Vector3 at, float yaw, string n)[] spots)
    {
        var m = new GameObject("놀이 고르기", typeof(RectTransform)); m.SetActive(false); var q = m.AddComponent<Menu>(); q.talk = t.talk; q.boy = t; q.cam = t.cam; q.ear = Src(m); q.paper = t.talk.bubble; q.key = t.talk.key; var s = new GameObject("서는 자리").transform; q.spots = spots.Select(p => { var o = new GameObject(p.n).transform; o.SetParent(s); o.SetPositionAndRotation(p.at + Vector3.up * .02f, Quaternion.Euler(0, p.yaw, 0)); return o; }).ToArray();
        Sprite Img(string n) => File.Exists($"Assets/Ui/Menu/{n}.png") ? BuildSuper.Pic("Menu/" + n, 0) : null; Menu.Item I(string n, string p, string sc, string sp, string img) => new Menu.Item { name = n, place = p, scene = sc, spot = sp, pic = Img(img) };
        q.items = new[] { I("딱지치기", "샛별 슈퍼 앞", "Super", "딱지", "ddak"), I("팽이 싸움", "새싹문구 앞", "Mun", "팽이", "paeng"), I("고무 딱지", "새싹문구 앞", "Mun", "고무", "gomu"), I("학종이 따먹기", "4학년 교실", "Gyo", "학종이", "hak"), I("미니카 경주", "새싹문구 앞", "Mun", "미니카", "mini"), I("지우개 따먹기", "4학년 교실", "Gyo", "지우개", "jiu"), I("알까기", "샛별 슈퍼 앞", "Super", "알까기", "alkka") }; m.SetActive(true);
    }

    // ── 재질 ──
    static Material Jelly()
    {
        var m = Simple("Assets/Art/gomu/gomu.mat", Color.white, .88f); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.One); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 1); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.EnableKeyword("_ALPHAPREMULTIPLY_ON"); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = 2900; m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; m.SetColor("_EmissionColor", Color.black); EditorUtility.SetDirty(m); return m;
    }
    static Material Shell() { var m = Simple("Assets/Settings/Shell.mat", Color.white, .74f); m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", (float)BlendMode.One); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.SetFloat("_Cull", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.EnableKeyword("_ALPHAPREMULTIPLY_ON"); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = 3000; EditorUtility.SetDirty(m); return m; }
    static Material Coin() { var m = Simple("Assets/Settings/Coin.mat", Hex("#c48a4e"), .62f); m.SetFloat("_Metallic", .9f); EditorUtility.SetDirty(m); return m; }
    static Material Paper(string n, Texture2D t) { var m = Simple($"Assets/Settings/{n}.mat", t ? Color.white : Hex("#f7f4ec"), .22f); m.SetTexture("_BaseMap", t); m.SetFloat("_Cull", 2); EditorUtility.SetDirty(m); return m; }

    // 화면 위에 늘어놓을 그림을 모델에서 바로 찍음
    internal static Sprite[] Icons(string n, int count, Func<int, (Mesh m, Material mat, Quaternion r)> get)
    {
        Directory.CreateDirectory("Assets/Ui/Matdae"); var far = new Vector3(500, 500, 500); var cam = new GameObject("아이콘").AddComponent<Camera>(); cam.orthographic = true; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear; cam.allowHDR = false; cam.nearClipPlane = .01f; cam.farClipPlane = 2; var ex = cam.GetUniversalAdditionalCameraData(); ex.renderPostProcessing = false; ex.renderShadows = false; var rt = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 }; cam.targetTexture = rt; var tex = new Texture2D(256, 256, TextureFormat.RGBA32, false); bool fog = RenderSettings.fog; RenderSettings.fog = false;
        for (int i = 0; i < count; i++)
        {
            var (mesh, mat, r) = get(i); var o = new GameObject("그림"); o.transform.SetPositionAndRotation(far - mesh.bounds.center, r); o.AddComponent<MeshFilter>().sharedMesh = mesh; Material m; if (mat) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetTexture("_BaseMap", mat.GetTexture("_BaseMap")); } else { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", new Color(.86f, .86f, .86f)); m.SetFloat("_Smoothness", .3f); m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.white * .22f); } o.AddComponent<MeshRenderer>().sharedMaterial = m;
            cam.orthographicSize = Mathf.Max(mesh.bounds.extents.x, mesh.bounds.extents.z) * 1.10f; cam.transform.SetPositionAndRotation(far + Vector3.up, Quaternion.LookRotation(Vector3.down, Vector3.forward)); RenderPipeline.SubmitRenderRequest(cam, new RenderPipeline.StandardRequest { destination = rt }); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 256, 256), 0, 0); tex.Apply(); File.WriteAllBytes($"Assets/Ui/Matdae/{n}{i}.png", tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(o);
        }
        RenderSettings.fog = fog; RenderTexture.active = null; cam.targetTexture = null; UnityEngine.Object.DestroyImmediate(cam.gameObject); AssetDatabase.Refresh(); return Enumerable.Range(0, count).Select(i => BuildSuper.Pic($"Matdae/{n}{i}", 0)).ToArray();
    }
    // 학종이 한 장. 무늬 그림에서 한 칸을 오려 씀
    static Sprite[] HakIcon()
    {
        Directory.CreateDirectory("Assets/Ui/Matdae"); var src = new Texture2D(2, 2); src.LoadImage(File.ReadAllBytes("Assets/Art/hak/hak_C.jpg")); const int S = 160; var t = new Texture2D(S, S, TextureFormat.RGBA32, false); for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { bool rim = x < 6 || y < 6 || x >= S - 6 || y >= S - 6; var c = rim ? Color.white : src.GetPixelBilinear((x + .5f) / S * .25f, .75f + (y + .5f) / S * .25f); c.a = 1; t.SetPixel(x, y, c); } File.WriteAllBytes("Assets/Ui/Matdae/hak.png", t.EncodeToPNG()); AssetDatabase.Refresh(); return new[] { BuildSuper.Pic("Matdae/hak", 0) };
    }
}
