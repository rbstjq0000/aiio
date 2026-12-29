using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static BuildSuper;

// 2002년 6월 밤 큰길 거리응원. ./shot.sh geo 폴더. 모델은 blender/geo.py, 붉은 티는 geo_ot.py, 그림은 labels21.py. 북쪽(+y) 끝이 전광판
public static partial class BuildPlaces
{
    public static void Geo() => Run("Geori", MakeGeo);
    internal static readonly Color BamLit = new Color(1.0f, .95f, .97f), BamShade = new Color(.58f, .50f, .60f);

    static void MakeGeo()
    {
        Transform w; if (fresh)
        {
            w = new GameObject("골목").transform; foreach (var n in new[] { "geoG", "geoW", "geoA", "geoB", "geoC", "geoS", "geoT" }) Place(n, Vector3.zero, 0, 0, w); Slab(w, "먼 땅", new Vector3(0, -.14f, 0), new Vector3(260, .1f, 260), Simple("Assets/Settings/FarNight.mat", Hex("#3b3836"), .1f));
            foreach (float y in new[] { -26f, -14f, -2f, 10f, 22f }) foreach (int s in new[] { -1, 1 }) Bul(w, P(s * 11.4f, y, 5.7f), 26, 19, new Color(1, .74f, .44f)); foreach (var (x, y, z, p) in new[] { (9.4f, -9.2f, 2.1f, 2.4f), (10.2f, -6.8f, 2.1f, 2.0f), (-9.4f, -5.6f, 2.1f, 2.4f), (-6.6f, -13.3f, 2.1f, 2.4f), (-9.0f, -12.6f, 2.1f, 2.0f), (14.9f, -20.5f, 2.6f, 3f), (-15.6f, -17.6f, 2.2f, 1.6f) }) Bul(w, P(x, y, z), p, 6, new Color(1, .84f, .60f));
            bounce = () => { Bounce("Geori", "Assets/Scenes/Geori.unity", P(0, 4, 3.2f), new Vector3(36, 8, 70), 2.0f); Reflection("Geori", P(0, 0, 3.4f), new Vector3(60, 40, 90)); };
        }
        else w = GameObject.Find("골목").transform; { var old = w.Find("막힌 데"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); var ol = w.Find("빛나는 것"); if (ol) UnityEngine.Object.DestroyImmediate(ol.gameObject); }
        { var o = new GameObject("빛나는 것").transform; o.SetParent(w); Place("geoL", Vector3.zero, 0, 0, o); var m = Lit_("GeoL", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/geoL/geoL_C.jpg"), 1.7f); foreach (var r in o.GetComponentsInChildren<Renderer>()) { r.sharedMaterials = r.sharedMaterials.Select(_ => m).ToArray(); r.shadowCastingMode = ShadowCastingMode.Off; GameObjectUtility.SetStaticEditorFlags(r.gameObject, 0); } }
        var g = new GameObject("막힌 데"); g.transform.SetParent(w); void B(float x0, float x1, float y0, float y1, float z0, float z1) => Box(g, x0, x1, y0, y1, z0, z1); void C2(float x, float y, float rx, float ry, float z) => B(x - rx, x + rx, y - ry, y + ry, 0, z);
        B(-60, 60, -60, 60, -1, 0); foreach (int s in new[] { -1, 1 }) { B(s * 18.2f - 1.2f, s * 18.2f + 1.2f, -40, 40, 0, 4); B(s * 14.5f - 2.55f, s * 14.5f + 2.5f, -40, 40, 0, .14f); B(Mathf.Min(s * 1.12f, s * 11.6f), Mathf.Max(s * 1.12f, s * 11.6f), .95f, 27.6f, 0, 1.5f); foreach (float y in new[] { -26f, -14f, -2f, 10f, 22f }) C2(s * 12.75f, y, .10f, .10f, 3); foreach (float y in new[] { -20f, -8f, 4f, 16f }) C2(s * 13, y, .18f, .18f, 3); }
        B(-20, 20, 27.4f, 28.4f, 0, 3); B(-20, 20, -26.2f, -25.6f, 0, 3); C2(9.4f, -9.2f, .95f, .50f, 1.4f); C2(10.3f, -6.6f, .80f, .70f, 1.4f); C2(-9.4f, -5.4f, .75f, .50f, 1.1f); C2(-6.6f, -13.2f, .95f, .50f, 1.2f); C2(-9.0f, -12.6f, .85f, .60f, 1.2f); C2(2.6f, -17.4f, 1.15f, 2.3f, 1.6f); C2(14.9f, -21.4f, 1.3f, 1.5f, 1.3f); B(-16.13f, -16.04f, -18.1f, -17.1f, 0, 2.2f); B(-16.1f, -15.1f, -17.60f, -17.1f, 0, 2.2f);

        Day(new Vector3(.16f, .60f, -.78f), new Color(.74f, .82f, 1), .62f, new Color(.24f, .26f, .46f), new Color(.38f, .29f, .33f), new Color(.17f, .13f, .13f), new Color(.17f, .13f, .20f), .010f); Look("Geori", .52f, 10, 10, 2, .20f, .62f);
        { const string p = "Assets/Settings/NightSky.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Makcha/DuskSky")); AssetDatabase.CreateAsset(m, p); } m.SetVector("_SunDir", new Vector4(.2f, -.3f, -.9f, 0)); m.SetColor("_Top", new Color(.020f, .026f, .075f)); m.SetColor("_Mid", new Color(.075f, .065f, .135f)); m.SetColor("_Low", new Color(.26f, .17f, .20f)); m.SetColor("_SunCol", new Color(.20f, .12f, .12f)); m.SetFloat("_Cloud", .05f); m.SetFloat("_Exposure", 1); EditorUtility.SetDirty(m); RenderSettings.skybox = m; }

        // 애들. 붉은 티로 갈아입음. 덕배는 원래 붉은 티
        var at = new[] { (0f, -4.6f, 180f), (.95f, -3.2f, 180f), (-1.3f, -2.7f, 176f), (2.0f, -2.5f, 190f), (3.1f, -3.0f, 170f), (-2.4f, -3.3f, 185f), (-3.4f, -2.5f, 172f), (4.2f, -2.4f, 186f), (-4.6f, -3.0f, 178f), (5.3f, -3.3f, 184f) }; var F = new FolkAnim[10]; inLit = BamLit; inShade = BamShade;
        for (int i = 0; i < 10; i++) { var (x, y, a) = at[i]; var f = F[i] = Folk(Ban[i], x, y, a); f.seed = 1.3f + i * 3.9f; if (i == 1) f.wrist = new Vector3(.208f, .624f, .022f); if (i == 6) f.transform.localScale = Vector3.one * .84f; if (i == 5) f.transform.localScale = Vector3.one * 1.06f; Bulg(f, Ban[i]); }
        var boy = F[0]; Player(boy); Dust(); var em = GameObject.Find("먼지").GetComponent<ParticleSystem>().emission; em.rateOverTime = 6; Hush(); var t = Basics(boy, out var hud, out var cam); t.cam.yawLimit = new Vector2(-9999, 9999); t.cam.yaw = 180; var song = GameObject.Find("노래").GetComponent<AudioSource>(); for (int i = 1; i < 10; i++) { F[i].look = Bone(boy.transform, "Head"); F[i].lookRange = 2.2f; }
        var A = Ban.Select(Act).ToArray(); var me = A[0]; var him = A[1]; var pals = A.Skip(2).ToArray(); var son = Fist(BamLit, BamShade); var lef = Fist(BamLit, BamShade); lef.name = "내 왼손"; lef.left = true;

        // 어른들이랑 형 누나들
        var men = new GameObject("어른들").transform; Ajeossi Jang(string n, string name, float x, float y, float a, float up) { var d = Man_(n, P(x, y), a, null, false, men); var m = d.man; UnityEngine.Object.DestroyImmediate(d); m.name = name; m.transform.SetParent(men); m.transform.position = P(x, y, up); m.faces = new[] { "F", "B", "F1", "F2" }.Select(q => AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/{n}/{n}_{q}.png")).ToArray(); return m; }
        var duA = Jang("ajeo9", "두건 아저씨", 9.72f, -8.32f, 17, .445f); var beA = Jang("ajeo10", "번데기 아주머니", -6.76f, -12.38f, -10, .445f);
        FolkAnim Hyung(string n, string name, float x, float y, float a, float s) { var f = Folk(n, x, y, a); f.name = n; f.seed = x * 1.7f + y; f.transform.localScale = Vector3.one * s; Bulg(f, n); f.look = Bone(boy.transform, "Head"); f.lookRange = 2.6f; f.transform.SetParent(men); f.name = name; return f; }
        Acting Mom_(FolkAnim f, string n) { var a = f.gameObject.AddComponent<Acting>(); a.folk = f; var q = new[] { "F", "B", "F1", "F2" }.Select(x => AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/{n}/{n}_{x}.png")).ToArray(); a.faces = new[] { q[0], q[1], q[2], q[3], q[0], q[0], q[3] }; return a; }
        var nuna = Hyung("yun", "그림 누나", -8.36f, -5.98f, 62, 1.27f); var buk = Hyung("chul", "북 치는 형", 2.75f, -16.4f, 180, 1.30f); buk.transform.position = P(2.636f, -17.10f, .915f); buk.transform.rotation = Quaternion.Euler(0, 186.9f, 0); Mom_(buk, "chul"); var hyA = Mom_(Hyung("min", "모르는 형", 5.2f, -10.6f, 200, 1.32f), "min"); Hyung("hyun", "두건 쓴 형", 7.4f, -7.0f, 100, 1.30f);

        // 전광판이랑 사람들
        var deco = new GameObject("꾸밈").transform; var jw = new GameObject("전광판").AddComponent<Jeongwang>(); { const string p = "Assets/Settings/GeoLed.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Makcha/Led")); AssetDatabase.CreateAsset(m, p); } m.SetVector("_Res", new Vector4(Jeongwang.W, Jeongwang.H)); m.SetFloat("_Bright", 2.0f); EditorUtility.SetDirty(m); var q = Card_(jw.transform, "화면", P(0, 30.98f, 9.6f), P(0, -1), 15.4f, 8.66f, m, new Rect(0, 0, 1, 1)); jw.face = q.GetComponent<Renderer>(); jw.face.shadowCastingMode = ShadowCastingMode.Off; }
        { string p = "Assets/Resources/Geo/led.png"; AssetDatabase.ImportAsset(p); AssetDatabase.ImportAsset("Assets/Resources/Geo/led.txt"); var i = (TextureImporter)AssetImporter.GetAtPath(p); if (!i.isReadable || i.mipmapEnabled || i.npotScale != TextureImporterNPOTScale.None) { i.isReadable = true; i.mipmapEnabled = false; i.npotScale = TextureImporterNPOTScale.None; i.textureCompression = TextureImporterCompression.Uncompressed; i.SaveAndReimport(); } jw.sheet = AssetDatabase.LoadAssetAtPath<Texture2D>(p); jw.rects = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/Geo/led.txt"); }
        { var l = new GameObject("전광판 빛").AddComponent<Light>(); l.transform.SetParent(jw.transform); l.transform.position = P(0, 29.6f, 10.4f); l.transform.rotation = Quaternion.LookRotation(P(0, -1, -.36f)); l.type = LightType.Spot; l.spotAngle = 118; l.innerSpotAngle = 60; l.range = 46; l.intensity = 190; l.color = new Color(.6f, .8f, .7f); l.shadows = LightShadows.None; jw.glow = l; }
        var gw = new GameObject("인파").AddComponent<Gwanjung>(); gw.lay = 1; gw.data = Crowd("Assets/Resources/Geo/gwan.bytes", true, 3600, 1600, 620); gw.mats = new Material[10]; gw.tti = new Material[2];
        for (int i = 0; i < 10; i++) { string p = $"Assets/Settings/Geo_{Ban[i]}.mat"; var from = F[i].GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(from); AssetDatabase.CreateAsset(m, p); } m.CopyPropertiesFromMaterial(from); m.SetFloat("_Crowd", 1); m.EnableKeyword("_CROWD"); m.SetFloat("_LinePixels", 1.0f); EditorUtility.SetDirty(m); gw.mats[i] = m; }
        for (int i = 0; i < 2; i++) { string p = $"Assets/Settings/GeoTti{i}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(TtiMat(false)); AssetDatabase.CreateAsset(m, p); } m.CopyPropertiesFromMaterial(TtiMat(false)); var c = i == 0 ? Hex("#d8262c") : Hex("#f4efe6"); m.SetColor("_LitTint", (c * .9f).linear); m.SetColor("_ShadeTint", (new Color(c.r * .52f, c.g * .46f, c.b * .62f)).linear); m.SetFloat("_Crowd", 1); m.EnableKeyword("_CROWD"); EditorUtility.SetDirty(m); gw.tti[i] = m; }
        { const string p = "Assets/Settings/GeoGi.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(gw.mats[0]); AssetDatabase.CreateAsset(m, p); } m.CopyPropertiesFromMaterial(gw.mats[0]); var fl = Geop("geo_flag"); m.SetTexture("_BaseMap", fl); m.SetTexture("_ShadeMap", fl); m.SetFloat("_LineWidth", 0); m.SetFloat("_Cull", 0); EditorUtility.SetDirty(m); gw.gi = m; }

        T E<T>(string n, Vector3 at, string word) where T : Tte { var q = Add<T>(n + " 자리", at, 180, word, t, hud, cam, song, me, him, son, "geoQ"); q.left = lef; q.near = 1.0f; q.pals = pals; q.names = new[] { "현우", "지혜", "보라", "동수", "덕순이", "민재", "유나", "철민" }; return q; }
        var hs = E<Hamseong>("응원", P(0, 0, .004f), "거리응원"); hs.jw = jw; hs.gwan = gw; hs.hyung = hyA;
        // 기차에 붙을 사람들. 평소엔 찻길 뒤쪽에 띄엄띄엄 서 있음
        var seen = new[] { ("eun", -3.4f, -8.8f, 150f, 1.24f), ("dong", 4.6f, -6.2f, 200f, 1.28f), ("bora", 6.2f, -13.6f, 170f, 1.22f), ("hyun", -1.8f, -13.4f, 190f, 1.30f), ("chul", -5.2f, -18.8f, 160f, 1.31f), ("yun", 6.6f, -21.4f, 200f, 1.25f), ("min", -9.6f, -20.6f, 140f, 1.32f), ("soon", 9.6f, -14.4f, 210f, 1.12f), ("dong", -10.2f, -9.4f, 130f, 1.29f), ("eun", 3.6f, -10.6f, 175f, 1.21f), ("chul", 10.2f, -2.8f, 215f, 1.27f), ("yun", -6.2f, -2.6f, 176f, 1.23f) };
        var gi = E<Gicha>("기차", P(0, 0, .004f), "기차놀이"); gi.gwan = gw; gi.more = seen.Select((q, i) => Mom_(Hyung(q.Item1, "기차 손님" + i, q.Item2, q.Item3, q.Item4, q.Item5), q.Item1)).ToArray();
        // 얼굴 그림. 노점 앞 걸상
        DressMats(); Dress(F[0], "boy"); Dress(F[1], "deok"); var bg = Add<Bolgrim>("얼굴 그림 자리", P(-9.215f, -6.343f, .004f), 160, "얼굴에 그림", t, hud, cam, song, me, him, son, "geoQ"); bg.near = .9f; bg.left = lef; bg.nuna = Mom_(nuna, "yun"); bg.face = new[] { "boy", "deok" }.Select(q => AssetDatabase.LoadAssetAtPath<Mesh>(RG + q + "_face.asset")).ToArray();
        var L = new List<Thing> { hs, gi, bg, Way(P(14.9f, -19.4f), "Dan", "지하철 쪽", "은하아파트 단지", "집에 가기", P(14.9f, -20.6f)) }; t.things = L.ToArray(); Pick(t, (P(0, -3.6f), 180f, "거리응원"), (P(-2.9f, -8.2f), 180f, "기차놀이"), (P(-8.7f, -7.5f), 165f, "얼굴 그림"), (P(14.2f, -17.6f), 0f, "지하철역"));
        var root = new GameObject("사진 자리").transform; void C(string n, Vector3 a, Vector3 look, float fov) => Eyes(root, n, a, look, fov);
        C("geo", P(-2.2f, -9.4f, 2.3f), P(.6f, 20, 5.6f), 62); C("geob", P(0, 26.5f, 6.2f), P(0, -4, .6f), 66); C("geoc", P(.4f, -.6f, 1.35f), P(-.2f, -8, .8f), 62); C("geod", P(4.8f, -12.2f, 1.6f), P(9.6f, -8.4f, 1.0f), 56); C("geoe", P(-5.0f, -9.4f, 1.6f), P(-9.4f, -5.6f, .9f), 54); C("geof", P(-3.6f, -16.6f, 1.7f), P(-8.0f, -12.8f, .9f), 56); C("geog", P(7.4f, -21.6f, 1.8f), P(2.2f, -16.6f, 1.2f), 58); C("geoh", P(9.2f, -17.6f, 1.7f), P(15.2f, -20.8f, 1.2f), 56); C("geoi", P(0, -23.6f, 2.0f), P(0, 20, 6.5f), 70);
    }
    static Texture2D Geop(string n) { string q = "Assets/Ui/" + n + ".png"; if (!File.Exists(q) || File.GetLastWriteTimeUtc("blender/img/" + n + ".png") > File.GetLastWriteTimeUtc(q)) File.Copy("blender/img/" + n + ".png", q, true); return Print(n); }
    // 스스로 빛나는 그림
    static Material Lit_(string n, Texture2D t, float k) { string p = $"Assets/Settings/{n}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, p); } m.SetTexture("_BaseMap", t); m.SetColor("_BaseColor", new Color(k, k, k)); EditorUtility.SetDirty(m); return m; }
    static void Bul(Transform w, Vector3 at, float power, float range, Color c) { var l = new GameObject("가로등 빛").AddComponent<Light>(); l.transform.SetParent(w); l.transform.position = at; l.type = LightType.Point; l.color = c; l.intensity = power; l.range = range; l.shadows = LightShadows.None; l.lightmapBakeType = LightmapBakeType.Mixed; }
    static void Bulg(FolkAnim f, string n)
    {
        DayFolk(f, n, BamLit, BamShade); if (n == "deok" || !File.Exists($"Assets/Art/{n}_geo/{n}_geo_C.jpg")) return; var m = f.GetComponentInChildren<Renderer>().sharedMaterial; foreach (var (s, slot) in new[] { ("C", "_BaseMap"), ("S", "_ShadeMap") }) { string p = $"Assets/Art/{n}_geo/{n}_geo_{s}.jpg", q = $"Assets/Art/{n}/{n}_{s}.jpg"; var i1 = (TextureImporter)AssetImporter.GetAtPath(p); var i0 = (TextureImporter)AssetImporter.GetAtPath(q); if (i1.maxTextureSize != i0.maxTextureSize) { i1.maxTextureSize = i0.maxTextureSize; i1.SaveAndReimport(); } m.SetTexture(slot, AssetDatabase.LoadAssetAtPath<Texture2D>(p)); } EditorUtility.SetDirty(m);
    }
}
