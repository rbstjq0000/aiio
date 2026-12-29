using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static BuildSuper;

// 새싹초 운동장. 2002년 봄 운동회 날. ./shot.sh un 폴더. 모델은 blender/un.py, 체육복은 un_ot.py, 그림은 labels20.py
public static partial class BuildPlaces
{
    public static void Un() => Run("Un", MakeUn);
    static readonly string[] Ban = { "boy", "deok", "hyun", "eun", "bora", "dong", "soon", "min", "yun", "chul" };      // 열 명. 번호가 놀이에서 쓰는 번호랑 같음
    static bool Cheong(int i) => i == 0 || i == 2 || i == 3 || i == 6 || i == 7;

    static void MakeUn()
    {
        Transform w; if (fresh)
        {
            w = new GameObject("골목").transform; foreach (var n in new[] { "unG", "unA", "unB", "unT", "unS" }) Place(n, Vector3.zero, 0, 0, w);
            Slab(w, "먼 땅", new Vector3(0, -.12f, 0), new Vector3(320, .1f, 320), Simple("Assets/Settings/FarDay.mat", Hex("#8c8778"), .1f)); Slab(w, "앞길 보도", P(0, -18.6f, -.03f), new Vector3(220, .08f, 2.4f), Simple("Assets/Settings/FarWalk.mat", Hex("#a39a8c"), .1f)); Slab(w, "앞길", P(0, -23.2f, -.05f), new Vector3(220, .08f, 7.0f), Simple("Assets/Settings/FarRoad.mat", Hex("#5c5954"), .15f)); Slab(w, "가운뎃줄", P(0, -23.2f, -.008f), new Vector3(220, .004f, .12f), Simple("Assets/Settings/Line.mat", Hex("#d8a83a"), .1f));
            foreach (var (x, y, a, s) in new[] { (-27.4f, -9.6f, 20f, 1.15f), (-27.6f, 9.4f, 130f, 1.2f), (-27.2f, 16.6f, 250f, 1.1f), (27.5f, 11.4f, 60f, 1.2f), (28.2f, -7.4f, 200f, 1.1f), (27.4f, 17.4f, 310f, 1.1f), (-20.6f, -17.6f, 80f, 1.2f), (-12.0f, -17.8f, 170f, 1.1f), (-3.4f, -17.7f, 40f, 1.2f), (5.6f, -17.8f, 280f, 1.15f), (14.2f, -17.7f, 10f, 1.1f) }) Place("mtree", P(x, y), a, 0, w).transform.localScale = Vector3.one * s;
            bounce = () => { Bounce("Un", "Assets/Scenes/Un.unity", P(0, 1, 2.6f), new Vector3(58, 6, 40), 2.2f); Reflection("Un", P(0, 0, 2.6f), new Vector3(110, 50, 110)); };
        }
        else w = GameObject.Find("골목").transform; { var old = w.Find("막힌 데"); if (old) UnityEngine.Object.DestroyImmediate(old.gameObject); }
        Town(w, new[] { ("nolD", 0f, -13f, -27.2f, 0, -1), ("nolD", 0f, 15f, -27.2f, 0, -1), ("danC", 0f, -34f, -44f, 0, -1), ("danC", 0f, 20f, -46f, 0, -1), ("danC", 90f, 37f, 0f, 1, 0), ("danC", -90f, -37f, -2f, -1, 0), ("danC", 0f, -30f, 44f, 0, 1), ("danC", 0f, 26f, 46f, 0, 1) });
        var g = new GameObject("막힌 데"); g.transform.SetParent(w); void B(float x0, float x1, float y0, float y1, float z0, float z1) => Box(g, x0, x1, y0, y1, z0, z1);
        B(-60, 60, -60, 60, -1, 0); B(-30, 30, 20.0f, 21, 0, 3); B(-30, -29.0f, -17, 21, 0, 3); B(29.0f, 30, -17, 21, 0, 3); B(-30, 30, -17.2f, -16.2f, 0, 3); B(-17.5f, 17.5f, -16.3f, -12.3f, 0, .8f); B(-3.3f, 3.3f, 13.7f, 17.2f, 0, 1.4f); B(-9.4f, -5.3f, 13.5f, 15.0f, 0, .8f); B(5.3f, 9.4f, 13.5f, 15.0f, 0, .8f); B(13.1f, 16.1f, 13.5f, 17.5f, 0, 2.4f); B(-20.9f, -16.2f, 14.5f, 14.7f, 0, 1.9f); B(-14.7f, -12.6f, 14.7f, 14.9f, 0, 2.5f);
        foreach (int s in new[] { -1, 1 }) { B(s * 11.2f - .1f, s * 11.2f + .1f, 13.3f, 13.5f, 0, 3); B(s * 9 - .4f, s * 9 + .4f, -11.7f, -10.9f, 0, 1.1f); }
        foreach (var (x, y) in new[] { (-22.6f, -5.2f), (-22.9f, -.4f), (-22.4f, 4.4f), (22.8f, -4.4f), (22.5f, .6f), (22.9f, 5.6f) }) B(x - 1.3f, x + 1.3f, y - .95f, y + .95f, 0, .32f);
        B(24.75f, 26.2f, -14.78f, -13.86f, 0, 1.2f); B(25.0f, 25.45f, -13.81f, -13.51f, 0, .23f); B(26.72f, 28.62f, -14.68f, -13.98f, 0, 1.2f); B(25.7f, 26.3f, -15.4f, -14.8f, 0, 1.6f); B(26.6f, 27.7f, -15.4f, -14.75f, 0, 1.6f); B(19.1f, 19.66f, -15.42f, -15.04f, 0, .8f); B(18.4f, 19.05f, -15.75f, -15.15f, 0, 1.2f); B(24.28f, 24.56f, -14.1f, -13.82f, 0, .42f); B(28.72f, 29.0f, -14.06f, -13.78f, 0, .42f);

        Day(new Vector3(.46f, .86f, .40f), new Color(1, .96f, .88f), 3.2f, new Color(.60f, .74f, .98f), new Color(.84f, .82f, .78f), new Color(.58f, .50f, .39f), new Color(.76f, .84f, .92f), .0032f); Look("Un", -.04f, 12, 11, 3, .15f, .24f);
        { var gm = Mat("unG"); gm.SetColor("_BaseColor", new Color(.80f, .765f, .70f)); EditorUtility.SetDirty(gm); }
        // 애들 열 명. 흰 체육복에 머리띠. 청군은 파랑, 백군은 하양
        var at = new[] { (0f, 11.0f, 0f), (.62f, 12.5f, 350f), (-.62f, 12.8f, 12f), (-2.6f, 11.85f, 20f), (4.0f, 12.7f, 340f), (4.9f, 12.4f, 40f), (-4.5f, 12.3f, 60f), (-5.2f, 12.9f, 30f), (5.6f, 12.9f, 330f), (6.4f, 12.3f, 290f) }; var F = new FolkAnim[10];
        for (int i = 0; i < 10; i++) { var (x, y, a) = at[i]; var f = F[i] = Folk(Ban[i], x, y, a); f.seed = 1.3f + i * 3.9f; if (i == 1) f.wrist = new Vector3(.208f, .624f, .022f); if (i == 6) f.transform.localScale = Vector3.one * .84f; if (i == 5) f.transform.localScale = Vector3.one * 1.06f; Gym(f, Ban[i]); Tti(f, Cheong(i)); }
        var boy = F[0]; Player(boy); Dust(); var em = GameObject.Find("먼지").GetComponent<ParticleSystem>().emission; em.rateOverTime = 14; Airs(""); var t = Basics(boy, out var hud, out var cam); t.cam.yawLimit = new Vector2(-9999, 9999); t.cam.yaw = 0; var song = GameObject.Find("노래").GetComponent<AudioSource>(); for (int i = 1; i < 10; i++) { F[i].look = Bone(boy.transform, "Head"); F[i].lookRange = 3; }
        var A = Ban.Select(Act).ToArray(); var me = A[0]; var him = A[1]; var pals = A.Skip(2).ToArray(); var son = Fist(MunLit, MunShade); var lef = Fist(MunLit, MunShade); lef.name = "내 왼손"; lef.left = true;

        // 어른들. 담임 선생님은 총 들고, 나머지는 돗자리 옆에
        var men = new GameObject("어른들").transform; Ajeossi sam; { inLit = MunLit; inShade = MunShade; var d = Man_("ajeo5", P(-1.4f, 9.4f), 0, null, false, men); sam = d.man; UnityEngine.Object.DestroyImmediate(d); sam.name = "선생님"; sam.transform.SetParent(men); sam.transform.position = P(-1.3f, 9.6f, .445f); sam.faces = new[] { "F", "B", "F1", "F2" }.Select(x => AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/ajeo5/ajeo5_{x}.png")).ToArray(); }
        FolkAnim Eo(string n, float x, float y, float a) { var f = Folk(n, x, y, a); if (n != "lady") { var c = f.transform.GetChild(0); c.localPosition += Vector3.up * .445f; f.wrist = new Vector3(.258f, .885f, .030f); } else { f.hold = true; } f.name = n; f.seed = x; DayFolk(f, n, MunLit, MunShade); f.look = Bone(boy.transform, "Head"); f.lookRange = 6; f.transform.SetParent(men); return f; }
        var guests = new[] { Eo("ajeo7", -20.6f, -4.6f, 90), Eo("ajeo8", 20.7f, 1.2f, 270), Eo("lady", -20.5f, 3.6f, 90) }; Act_("ajeo7"); Act_("ajeo8");
        // 교문 옆 장사 셋. 솜사탕 아저씨, 슬러시랑 번데기 아주머니, 장난감 돗자리 아저씨
        Ajeossi Jang(string n, string name, float x, float y, float a, float up) { inLit = MunLit; inShade = MunShade; var d = Man_(n, P(x, y), a, null, false, men); var m = d.man; UnityEngine.Object.DestroyImmediate(d); m.name = name; m.transform.SetParent(men); m.transform.position = P(x, y, up); m.faces = new[] { "F", "B", "F1", "F2" }.Select(q => AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/{n}/{n}_{q}.png")).ToArray(); return m; }
        var somA = Jang("ajeo9", "솜사탕 아저씨", 26.02f, -14.98f, 172, .445f); var sluA = Jang("ajeo10", "슬러시 아주머니", 27.24f, -14.98f, 180, .445f); Jang("ajeo", "장난감 아저씨", 18.70f, -15.42f, 180, 0);
        var jSom = Do("som", "솜사탕", P(25.22f, -14.3f, 1.045f), P(25.22f, -13.22f), .55f, .55f); jSom.cook = somA; jSom.bin = P(24.42f, -13.96f, .42f); var jSlu = Do("slush", "슬러시", P(28.1f, -14.095f, 1.05f), P(28.1f, -13.66f), .42f, .42f); jSlu.bin = P(28.86f, -13.92f, .42f); var jBun = Do("bun", "번데기", P(27.18f, -14.3f, 1.03f), P(27.24f, -13.62f), .42f, .36f); jBun.cook = sluA; jBun.pan = P(27.18f, -14.3f, 1.03f); jBun.bin = jSlu.bin; foreach (var q in new[] { jSom, jSlu, jBun }) q.transform.SetParent(men);

        // 만국기, 응원석, 점수판, 순서표
        var deco = new GameObject("꾸밈").transform; Manguk(deco); var gw = new GameObject("응원석").AddComponent<Gwanjung>(); Gwan(gw, F); var jb = Board(deco); Placards(deco);
        var day = new GameObject("순서표").AddComponent<UnDay>(); day.transform.SetPositionAndRotation(P(2.75f, 12.9f), Quaternion.identity); day.word = "운동회 순서대로"; day.near = 1.0f; Easel(day.transform); day.board = jb; day.sam = sam; day.gwan = gw;

        // 놀이 열 가지. 판은 전부 운동장 한가운데 기준이라 자리 숫자가 블렌더랑 같음. 말 거는 데는 준비물 놓인 자리
        var sheet = Print("un"); var paper = Clear("UnPaper", 0, false); paper.SetTexture("_BaseMap", sheet); EditorUtility.SetDirty(paper); var lunch = Paper("UnLunch", Print("un_lunch")); var white = Simple("Assets/Settings/UnWhite.mat", Hex("#f4f1e8"), .1f); var rope = Rope(); var chab = new[] { "Assets/Ui/Matdae/chab0.png", "Assets/Ui/Matdae/chab1.png" }.Select(s => AssetDatabase.LoadAssetAtPath<Sprite>(s)).ToArray(); var games = new List<Undong>();
        T E<T>(string n, int slot, string word) where T : Undong
        {
            var q = Add<T>(n + " 자리", P(0, 0, .004f), 180, word, t, hud, cam, song, me, him, son, "unP"); q.left = lef; q.near = 1.0f; q.pals = pals; q.names = new[] { "현우", "지혜", "보라", "동수", "덕순이", "민재", "유나", "철민" }; q.marks = chab; q.gate = Slot(slot); q.sam = sam; q.gwan = gw; q.day = day; q.paperMat = paper; q.lunchMat = lunch; q.whiteMat = white; q.ropeMat = rope; q.guests = guests; q.goalMat = Simple("Assets/Settings/UnTape.mat", Hex("#d8433a"), .3f); q.thread = Simple("Assets/Settings/UnThread.mat", Hex("#e9e2d2"), .2f); games.Add(q); return q;
        }
        E<Juldari>("줄다리기", 0, "줄다리기"); E<Keungong>("큰공", 1, "큰 공 굴리기"); E<Igak>("이인삼각", 2, "이인삼각"); E<Gwaja>("과자", 3, "과자 따먹기"); E<Bak>("박", 4, "박 터뜨리기"); E<Jangae>("장애물", 5, "장애물 달리기"); E<Sonnim>("손님", 6, "손님 찾기"); E<Gima>("기마전", 7, "기마전"); E<Eungwon>("응원", 8, "응원 겨루기"); E<Ieo>("이어달리기", 9, "이어달리기"); day.games = games.ToArray(); Gear(deco, rope);
        var L = new List<Thing> { day, Way(P(22.2f, -14.4f), "Mun", "운동장 쪽", "새싹문구 앞", "문방구 가기", P(22.2f, -15.6f)), Way(P(0, 19.2f), "Gyo", "뒷문", "4학년 교실", "교실 들어가기", null), jSom, jSlu, jBun }; L.AddRange(games); t.things = L.ToArray();
        Pick(t, games.Select((q, i) => (P(q.gate.x, q.gate.y - .75f), 180f, new[] { "줄다리기", "큰 공", "이인삼각", "과자", "박", "장애물", "손님", "기마전", "응원", "이어달리기" }[i])).Concat(new[] { (P(2.75f, 11.9f), 180f, "순서표"), (P(22.0f, -13.4f), 180f, "교문"), (P(26.4f, -12.9f), 0f, "노점"), (P(18.75f, -13.3f), 0f, "장난감 돗자리") }).ToArray());
        var root = new GameObject("사진 자리").transform; void C(string n, Vector3 a, Vector3 look, float fov) => Eyes(root, n, a, look, fov);
        C("un", P(-13.5f, -10.6f, 3.4f), P(4, 9, 2.6f), 62); C("unb", P(9, 9.5f, 2.0f), P(-6, -13, 1.2f), 62); C("unc", P(1.2f, 7.4f, 1.5f), P(-.8f, 13.6f, 1.3f), 58); C("und", P(-6.4f, 9.0f, 1.15f), P(-3.4f, 12.8f, .95f), 40); C("unk", P(2.6f, 8.6f, 1.15f), P(4.6f, 12.7f, .95f), 44); C("ung", P(0, 5.4f, 1.6f), P(0, 11.4f, .4f), 70); C("uns", P(24.6f, -10.9f, 1.55f), P(26.5f, -14.6f, .95f), 50); C("unv", P(17.5f, -12.4f, 1.35f), P(18.95f, -14.8f, .45f), 48);
    }
    internal static Vector2 Slot(int i) => new Vector2(-11.7f + i * 2.6f, 10.9f);      // 준비물 자리. 트랙 바깥, 천막 앞
    static void Act_(string n) { var f = GameObject.Find(n).GetComponent<FolkAnim>(); var a = f.gameObject.AddComponent<Acting>(); a.folk = f; var q = new[] { "F", "B", "F1", "F2" }.Select(x => AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/{n}/{n}_{x}.png")).ToArray(); a.faces = new[] { q[0], q[1], q[2], q[3], q[0], q[0], q[3] }; }

    // ── 체육복이랑 머리띠 ──
    static void Gym(FolkAnim f, string n)
    {
        DayFolk(f, n, MunLit, MunShade); var m = f.GetComponentInChildren<Renderer>().sharedMaterial; foreach (var (s, slot) in new[] { ("C", "_BaseMap"), ("S", "_ShadeMap") }) { string p = $"Assets/Art/{n}_un/{n}_un_{s}.jpg", q = $"Assets/Art/{n}/{n}_{s}.jpg"; var i1 = (TextureImporter)AssetImporter.GetAtPath(p); var i0 = (TextureImporter)AssetImporter.GetAtPath(q); if (i1.maxTextureSize != i0.maxTextureSize) { i1.maxTextureSize = i0.maxTextureSize; i1.SaveAndReimport(); } m.SetTexture(slot, AssetDatabase.LoadAssetAtPath<Texture2D>(p)); } EditorUtility.SetDirty(m);
    }
    static Material TtiMat(bool blue)
    {
        string p = blue ? "Assets/Settings/TtiB.mat" : "Assets/Settings/TtiW.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Makcha/Cartoon")); AssetDatabase.CreateAsset(m, p); } var wt = Print("white"); m.SetTexture("_BaseMap", wt); m.SetTexture("_ShadeMap", wt); m.SetColor("_LitTint", (blue ? Hex("#2c66cf") : Hex("#fbf8f0")).linear); m.SetColor("_ShadeTint", (blue ? Hex("#1c3f94") : Hex("#c3bccb")).linear); m.SetFloat("_LineWidth", .0022f); m.SetFloat("_LinePixels", 1.2f); EditorUtility.SetDirty(m); return m;
    }
    // 머리 둘레를 재서 두른 띠. 이마는 높고 뒤통수는 낮게, 뒤에 매듭이랑 꼬리 둘
    static Mesh TtiMesh(FolkAnim f, Transform head)
    {
        var s = f.GetComponentInChildren<SkinnedMeshRenderer>(); int b = Array.FindIndex(s.bones, q => q == head); var bp = s.sharedMesh.bindposes[b]; var v = s.sharedMesh.vertices; var bw = s.sharedMesh.boneWeights; var L = new List<Vector3>(); for (int i = 0; i < v.Length; i++) if (bw[i].boneIndex0 == b && bw[i].weight0 > .7f) L.Add(f.transform.InverseTransformPoint(head.TransformPoint(bp.MultiplyPoint3x4(v[i]))));
        float bot = f.transform.InverseTransformPoint(head.position).y; var ys = L.Select(q => q.y).OrderBy(q => q).ToArray(); float top = ys[(int)(ys.Length * .985f)], mid = Mathf.Lerp(bot, top, .60f), z0 = 0; { var sl = L.Where(q => Mathf.Abs(q.y - mid) < .03f && Mathf.Abs(q.x) < .05f).ToArray(); z0 = (sl.Min(q => q.z) + sl.Max(q => q.z)) / 2; if (sl.Max(q => q.z) - z0 > .17f) z0 = sl.Max(q => q.z) - .145f; }
        const int N = 56; var r = new float[N]; float Y(float a) => mid + .030f * Mathf.Cos(a) - .006f; foreach (var q in L) { float a = Mathf.Atan2(q.x, q.z - z0); if (Mathf.Abs(q.y - Y(a)) > .017f) continue; int k = Mathf.RoundToInt(a / (2 * Mathf.PI) * N); k = (k % N + N) % N; float d = new Vector2(q.x, q.z - z0).magnitude; r[k] = Mathf.Max(r[k], d); }
        for (int it = 0; it < 6; it++) for (int k = 0; k < N; k++) if (r[k] <= 0) { float p = r[(k + N - 1) % N], q = r[(k + 1) % N]; r[k] = p > 0 && q > 0 ? (p + q) / 2 : Mathf.Max(p, q); } float med = r.OrderBy(q => q).ElementAt(N / 2); for (int k = 0; k < N; k++) r[k] = Mathf.Clamp(r[k], med * .84f, med * 1.13f);
        for (int it = 0; it < 3; it++) { var o = (float[])r.Clone(); for (int k = 0; k < N; k++) r[k] = Mathf.Max(o[k] * .985f, (o[(k + N - 1) % N] + 2 * o[k] + o[(k + 1) % N]) / 4); }
        var P_ = new List<Vector3>(); var N_ = new List<Vector3>(); var T_ = new List<int>(); void Ring(System.Func<int, float, Vector3> at, int n, int m, bool loop) { int b0 = P_.Count; for (int i = 0; i < n; i++) for (int j = 0; j < m; j++) P_.Add(at(i, j / (float)(m - 1))); for (int i = 0; i < n - (loop ? 0 : 1); i++) for (int j = 0; j < m - 1; j++) { int a = b0 + i * m + j, c = b0 + (i + 1) % n * m + j; T_.AddRange(new[] { a, a + 1, c, a + 1, c + 1, c }); } }
        Ring((k, u) => { float a = k / (float)N * 2 * Mathf.PI, h = Mathf.Lerp(.0155f, -.0155f, Mathf.Clamp01((u - .18f) / .64f)), rr = r[k] + (u < .1f || u > .9f ? -.012f : .0055f); return new Vector3(Mathf.Sin(a) * rr, Y(a) + h, z0 + Mathf.Cos(a) * rr); }, N, 6, true);
        var kn = new Vector3(0, Y(Mathf.PI), z0 - r[N / 2] - .008f); Ring((i, u) => { float a = i / 10f * 2 * Mathf.PI, q = Mathf.Sin(u * Mathf.PI); return kn + new Vector3(Mathf.Cos(a) * q * .019f, Mathf.Sin(a) * q * .016f, Mathf.Cos(u * Mathf.PI) * -.013f); }, 10, 6, true);
        foreach (int sd in new[] { -1, 1 }) foreach (int face in new[] { 0, 1 }) Ring((i, u) => { float q = i / 6f; var c = kn + new Vector3(sd * (.012f + .034f * q), -.012f - .098f * q, -.004f - .012f * Mathf.Sin(q * 2.4f) - .010f * q); float wd = .010f + .004f * q; return c + new Vector3((u - .5f) * 2 * wd, sd * (u - .5f) * .006f, 0) + Vector3.back * (face == 0 ? .0008f : -.0008f) + Vector3.right * 0; }, 7, 2, false);
        var me = new Mesh { name = "머리띠" }; me.SetVertices(P_); me.SetTriangles(T_, 0); me.RecalculateNormals(); var nn = me.normals; var ctr = new Vector3(0, mid, z0); for (int i = 0; i < N * 6; i++) if (Vector3.Dot(nn[i], P_[i] - ctr) < 0) nn[i] = -nn[i]; var t2 = me.triangles; for (int i = 0; i < t2.Length; i += 3) { int a = t2[i]; if (a >= N * 6 + 60) continue; var fn = Vector3.Cross(P_[t2[i + 1]] - P_[a], P_[t2[i + 2]] - P_[a]); var from = a < N * 6 ? ctr : kn; var o = P_[a] - from; if (Vector3.Dot(fn, o) < 0) (t2[i + 1], t2[i + 2]) = (t2[i + 2], t2[i + 1]); } me.triangles = t2; for (int i = N * 6; i < N * 6 + 60; i++) nn[i] = (P_[i] - kn).normalized;
        me.vertices = P_.Select(q => head.InverseTransformPoint(f.transform.TransformPoint(q))).ToArray(); me.normals = nn.Select(q => head.InverseTransformDirection(f.transform.TransformDirection(q))).ToArray(); me.uv = P_.Select(_ => new Vector2(.5f, .5f)).ToArray(); me.uv2 = new Vector2[P_.Count]; me.uv3 = P_.Select(_ => new Vector2(.7f, .30f)).ToArray(); me.RecalculateBounds(); return me;
    }
    static void Tti(FolkAnim f, bool blue)
    {
        var h = Bone(f.transform, "Head"); string p = $"Assets/Art/{f.name}_un/{f.name}_tti.asset"; var m = TtiMesh(f, h); AssetDatabase.DeleteAsset(p); AssetDatabase.CreateAsset(m, p); var o = new GameObject("머리띠"); o.transform.SetParent(h, false); o.AddComponent<MeshFilter>().sharedMesh = m; o.AddComponent<MeshRenderer>().sharedMaterial = TtiMat(blue);
    }

    // ── 만국기 ── 학교 옥상에서 스탠드 뒤 기둥까지 줄 아홉
    static Material Flag(string n, Texture2D t, Color c) { string p = $"Assets/Settings/{n}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Shader.Find("Makcha/Manguk")); AssetDatabase.CreateAsset(m, p); } m.SetTexture("_BaseMap", t); m.SetColor("_Tint", c); EditorUtility.SetDirty(m); return m; }
    static void Manguk(Transform up)
    {
        var rng = new System.Random(5); float R() => (float)rng.NextDouble(); var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var k = new List<Vector3>(); var tr = new List<int>(); var v2 = new List<Vector3>(); var n2 = new List<Vector3>(); var k2 = new List<Vector3>(); var t2 = new List<int>(); int fl = 0; var pole = Simple("Assets/Settings/UnPole.mat", Hex("#e6e3da"), .35f);
        for (int li = 0; li < 9; li++)
        {
            float x = -26 + li * 6.5f; Vector3 a = P(x * .62f, 21.5f, 13.4f), b = P(x, -16.35f, 5.3f); if (li != 8) { var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder); UnityEngine.Object.DestroyImmediate(c.GetComponent<Collider>()); c.name = "만국기 기둥"; c.transform.SetParent(up); c.transform.position = P(x, -16.35f, 2.7f); c.transform.localScale = new Vector3(.07f, 2.7f, .07f); c.GetComponent<Renderer>().sharedMaterial = pole; } else b = P(25.4f, -16.2f, 5.0f);
            float len = (b - a).magnitude; int seg = 60; Vector3 At(float u) => Vector3.Lerp(a, b, u) + Vector3.down * (1.9f + R() * 0) * 4 * u * (1 - u); float Sag(float u) => 4 * u * (1 - u);
            for (int i = 0; i <= seg; i++) { var p = At(i / (float)seg); int q = v2.Count; var d = (b - a).normalized; var s = Vector3.Cross(Vector3.up, d).normalized; v2.Add(p + Vector3.up * .007f); v2.Add(p - Vector3.up * .007f + s * .006f); v2.Add(p - Vector3.up * .007f - s * .006f); for (int j = 0; j < 3; j++) { n2.Add(j == 0 ? Vector3.up : j == 1 ? s : -s); k2.Add(new Vector3(0, 0, Sag(i / (float)seg))); } if (i > 0) for (int j = 0; j < 3; j++) { int e = q - 3 + j, e2 = q - 3 + (j + 1) % 3; t2.AddRange(new[] { e, e2, e + 3, e2, e2 + 3, e + 3 }); } }
            int cnt = (int)(len / .66f); for (int i = 1; i < cnt; i++)
            {
                float u0 = i / (float)cnt, u1 = u0 + .47f / len; var p0 = At(u0); var p1 = At(u1); var along = (p1 - p0).normalized; var nm = Vector3.Cross(along, Vector3.up).normalized; float sd = R(), tilt = (R() - .5f) * .18f; int cell = fl++ * 7 % 16; if (R() < .10f) cell = 0; int b0 = v.Count;
                for (int r = 0; r <= 5; r++) for (int c = 0; c <= 4; c++) { float cu = c / 4f, ru = r / 5f; v.Add(Vector3.Lerp(p0, p1, cu) + Vector3.down * (.02f + ru * .315f) + along * tilt * ru * .2f); n.Add(nm); uv.Add(new Vector2((cell % 4 + .004f + .992f * cu) / 4, 1 - (cell / 4 + .004f + .992f * ru) * .24963f)); k.Add(new Vector3(ru, sd, Sag(Mathf.Lerp(u0, u1, cu)))); }
                for (int r = 0; r < 5; r++) for (int c = 0; c < 4; c++) { int e = b0 + r * 5 + c; tr.AddRange(new[] { e, e + 1, e + 5, e + 1, e + 6, e + 5 }); }
            }
        }
        void Out(string nm, List<Vector3> p, List<Vector3> q, List<Vector2> u, List<Vector3> kk, List<int> ti, Material m) { var me = new Mesh { name = nm, indexFormat = IndexFormat.UInt32 }; me.SetVertices(p); me.SetNormals(q); if (u != null) me.SetUVs(0, u); else me.SetUVs(0, new Vector2[p.Count]); me.SetUVs(1, kk); me.SetTriangles(ti, 0); me.RecalculateBounds(); var bb = me.bounds; bb.Expand(1); me.bounds = bb; me.UploadMeshData(false); string f = $"Assets/Settings/{nm}.asset"; AssetDatabase.DeleteAsset(f); MeshUtility.SetMeshCompression(me, ModelImporterMeshCompression.Medium); AssetDatabase.CreateAsset(me, f); var o = new GameObject(nm); o.transform.SetParent(up); o.AddComponent<MeshFilter>().sharedMesh = me; o.AddComponent<MeshRenderer>().sharedMaterial = m; }
        Out("Manguk", v, n, uv, k, tr, Flag("Manguk_", Print("un_flags"), Color.white)); Out("MangukJul", v2, n2, null, k2, t2, Flag("MangukJul_", Print("white"), new Color(.85f, .82f, .74f))); Debug.Log("[Build] 만국기 " + fl);
    }

    // ── 응원석 ── 애들 열 명을 가볍게 줄여서 앉은 것, 만세, 손뼉 세 모양을 파일에 적어 둠. 도는 중에 Gwanjung이 이걸로 이백 명쯤 앉힘
    static void Gwan(Gwanjung gw, FolkAnim[] F)
    {
        string path = "Assets/Resources/Un/gwan.bytes"; Directory.CreateDirectory("Assets/Resources/Un"); gw.mats = new Material[10]; gw.tti = new Material[2]; for (int i = 0; i < 2; i++) { string p = $"Assets/Settings/TtiCrowd{i}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(TtiMat(i == 0)); AssetDatabase.CreateAsset(m, p); } m.CopyPropertiesFromMaterial(TtiMat(i == 0)); m.SetFloat("_Crowd", 1); m.EnableKeyword("_CROWD"); EditorUtility.SetDirty(m); gw.tti[i] = m; }
        for (int i = 0; i < 10; i++) { string p = $"Assets/Art/{Ban[i]}_un/{Ban[i]}_crowd.mat"; var from = F[i].GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(from); AssetDatabase.CreateAsset(m, p); } m.CopyPropertiesFromMaterial(from); m.SetFloat("_Crowd", 1); m.EnableKeyword("_CROWD"); m.SetFloat("_LinePixels", 1.1f); EditorUtility.SetDirty(m); gw.mats[i] = m; }
        gw.data = Crowd(path, false, 5200, 2600, 1300);
    }
    // stand면 서 있는 사람(거리응원), 아니면 앉은 사람. want는 가까운 것부터 먼 것까지 세모 수
    static TextAsset Crowd(string path, bool stand, params int[] wants)
    {
        if (File.Exists(path) && Ban.All(n => File.GetLastWriteTimeUtc($"Assets/Art/{n}/{n}.fbx") < File.GetLastWriteTimeUtc(path))) return AssetDatabase.LoadAssetAtPath<TextAsset>(path); Directory.CreateDirectory(Path.GetDirectoryName(path));
        using (var o = new BinaryWriter(File.Create(path)))
        {
            void H(params float[] a) { foreach (var x in a) o.Write(Mathf.FloatToHalf(x)); } o.Write(10);
            for (int i = 0; i < 10; i++)
            {
                var f = Folk(Ban[i], 0, 0, 0); f.name = Ban[i]; f.seed = 0; if (i == 1) f.wrist = new Vector3(.208f, .624f, .022f); var hb = Bone(f.transform, "Head"); var tm = TtiMesh(f, hb); var tp = tm.vertices; var tn = tm.normals; f.Bind(); var r = f.GetComponentInChildren<SkinnedMeshRenderer>(); var pos = new Vector3[3][]; var tti = new Vector3[3][]; Vector3[] nm = null, tnm = null; float s = i == 6 ? .84f : i == 5 ? 1.06f : 1;
                for (int k = 0; k < 3; k++)
                {
                    f.sit = stand || k == 1 ? 0 : 1; f.seat = .385f / s; f.speed = 0; f.kick = 0; void G(int h, float x, float y, float z, float sp) { f.grip[h].w = 1; f.grip[h].spread = sp; f.grip[h].at = f.transform.TransformPoint(new Vector3(h == 0 ? x : -x, y, z)); } if (stand && k != 1) { if (k == 0) { G(0, .155f, .50f, .13f, 1.0f); G(1, .150f, .52f, .15f, 1.0f); } else { G(0, .012f, .86f, .27f, 1.5f); G(1, .012f, .86f, .27f, 1.5f); } } else if (k == 0) { G(0, .10f, .50f, .27f, 1.0f); G(1, .10f, .50f, .27f, 1.0f); } else if (k == 1) { G(0, .20f, 1.24f, .05f, 1.6f); G(1, .20f, 1.24f, .05f, 1.6f); } else { G(0, .012f, .70f, .25f, 1.5f); G(1, .012f, .70f, .25f, 1.5f); }
                    f.Pose(0, 0); var b = new Mesh(); r.BakeMesh(b, true); pos[k] = b.vertices.Select(q => f.transform.InverseTransformPoint(r.transform.TransformPoint(q))).ToArray(); if (k == 0) nm = b.normals.Select(q => f.transform.InverseTransformDirection(r.transform.TransformDirection(q))).ToArray(); tti[k] = tp.Select(q => f.transform.InverseTransformPoint(hb.TransformPoint(q))).ToArray(); if (k == 0) tnm = tn.Select(q => f.transform.InverseTransformDirection(hb.TransformDirection(q))).ToArray();
                }
                var src = r.sharedMesh; var uv = src.uv; var fc = src.uv2; var ol = src.uv3; var lm = UnityEngine.Object.Instantiate(src); lm.vertices = pos[0]; lm.normals = nm; MeshLodUtility.GenerateMeshLods(lm, 9); int lc = lm.lodCount; var sizes = Enumerable.Range(0, lc).Select(l => (int)lm.GetLod(0, l).indexCount / 3).ToArray(); Debug.Log($"[Build] 응원석 {Ban[i]} 단계 {string.Join(" ", sizes)}"); o.Write(s); o.Write(i);
                var fw = new Vector3(0, 0, stand ? .40f : 0); foreach (int want in wants)
                {
                    int l = Enumerable.Range(0, lc).OrderBy(q => Mathf.Abs(Mathf.Log(sizes[q] / (float)want))).First(); var ix = lm.GetIndices(0, l, true); var map = new Dictionary<int, int>(); var use = new List<int>(); var ti = new int[ix.Length]; for (int q = 0; q < ix.Length; q++) { if (!map.TryGetValue(ix[q], out int z)) { map[ix[q]] = z = use.Count; use.Add(ix[q]); } ti[q] = z; }
                    o.Write(use.Count); foreach (int q in use) { var a = pos[0][q]; var u = pos[1][q] - a - fw; var c = pos[2][q] - a; var n = nm[q]; H(a.x, a.y, a.z, u.x, u.y, u.z, c.x, c.y, c.z, n.x, n.y, n.z, uv[q].x, uv[q].y, fc[q].x, fc[q].y, ol[q].x, ol[q].y); } o.Write(ti.Length); foreach (int q in ti) o.Write((ushort)q);
                }
                o.Write(tp.Length); for (int q = 0; q < tp.Length; q++) { var a = tti[0][q]; var u = tti[1][q] - a - fw; var c = tti[2][q] - a; var n = tnm[q]; H(a.x, a.y, a.z, u.x, u.y, u.z, c.x, c.y, c.z, n.x, n.y, n.z, .5f, .5f, 0, 0, .7f, .3f); } var tt = tm.triangles; o.Write(tt.Length); foreach (int q in tt) o.Write((ushort)q);
                UnityEngine.Object.DestroyImmediate(f.gameObject);
            }
        }
        AssetDatabase.ImportAsset(path); Debug.Log("[Build] 응원석 파일 " + new FileInfo(path).Length / 1024 + "KB"); return AssetDatabase.LoadAssetAtPath<TextAsset>(path);
    }

    // ── 점수판, 순서표, 도화지 ──
    static Jeomsu Board(Transform up)
    {
        var o = new GameObject("점수 숫자"); o.transform.SetParent(up); var j = o.AddComponent<Jeomsu>(); var t = Print("un_digit"); Material M(string n, Color c) { var m = Clear(n, 0, false); m.SetTexture("_BaseMap", t); m.SetColor("_BaseColor", c); EditorUtility.SetDirty(m); return m; } var a = M("UnDigitB", new Color(.95f, .95f, .92f)); var b = M("UnDigitW", new Color(.10f, .11f, .17f)); j.cell = new MeshRenderer[6]; for (int i = 0; i < 6; i++) { var q = new GameObject("숫자" + i); q.transform.SetParent(o.transform); q.transform.position = P(14.6f + (i < 3 ? -.593f : .593f) + (i % 3 - 1) * .285f, 13.545f, 3.09f); q.transform.rotation = Quaternion.LookRotation(P(0, 1)); q.AddComponent<MeshFilter>(); j.cell[i] = q.AddComponent<MeshRenderer>(); j.cell[i].sharedMaterial = i < 3 ? a : b; j.cell[i].shadowCastingMode = ShadowCastingMode.Off; } return j;
    }
    static GameObject Card_(Transform up, string n, Vector3 at, Vector3 face, float w, float h, Material m, Rect uv)      // face 쪽에서 똑바로 보이는 종이
    {
        var o = new GameObject(n); o.transform.SetParent(up); o.transform.SetPositionAndRotation(at, Quaternion.LookRotation(-face)); var q = new Mesh { name = n }; q.vertices = new[] { new Vector3(-w / 2, -h / 2), new Vector3(w / 2, -h / 2), new Vector3(-w / 2, h / 2), new Vector3(w / 2, h / 2) }; q.uv = new[] { new Vector2(uv.xMin, uv.yMin), new Vector2(uv.xMax, uv.yMin), new Vector2(uv.xMin, uv.yMax), new Vector2(uv.xMax, uv.yMax) }; q.triangles = new[] { 0, 2, 1, 1, 2, 3 }; q.RecalculateNormals(); q.RecalculateTangents(); o.AddComponent<MeshFilter>().sharedMesh = q; o.AddComponent<MeshRenderer>().sharedMaterial = m; return o;
    }
    static void Easel(Transform up)
    {
        var wd = Simple("Assets/Settings/UnWood.mat", Hex("#a87843"), .3f); void S(Vector3 a, Vector3 b, float r) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>()); q.name = "다리"; q.transform.SetParent(up); q.transform.position = (a + b) / 2; q.transform.rotation = Quaternion.LookRotation(b - a, Vector3.forward); q.transform.localScale = new Vector3(r, r, (b - a).magnitude); q.GetComponent<Renderer>().sharedMaterial = wd; }
        Vector3 Q(float x, float y, float z) => up.position + P(x, y, z); S(Q(-.40f, -.06f, 0), Q(-.30f, .08f, 1.72f), .035f); S(Q(.40f, -.06f, 0), Q(.30f, .08f, 1.72f), .035f); S(Q(0, .62f, 0), Q(0, .10f, 1.66f), .035f); S(Q(-.44f, -.03f, .52f), Q(.44f, -.03f, .52f), .045f); var bd = GameObject.CreatePrimitive(PrimitiveType.Cube); UnityEngine.Object.DestroyImmediate(bd.GetComponent<Collider>()); bd.name = "판"; bd.transform.SetParent(up); var nm = P(0, -1, .082f).normalized; bd.transform.position = Q(0, .012f, 1.09f); bd.transform.rotation = Quaternion.LookRotation(nm); bd.transform.localScale = new Vector3(.80f, 1.10f, .022f); bd.GetComponent<Renderer>().sharedMaterial = wd; Card_(up, "순서", bd.transform.position + nm * .0125f, nm, .76f, 1.06f, Paper("UnOrder", Print("un_order")), new Rect(0, 0, 1, 1));
        { var c = up.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, .8f, -.2f); c.size = new Vector3(.8f, 1.6f, .7f); }
    }
    static void Placards(Transform up)
    {
        var m = Paper("UnPlac", Print("un")); foreach (int s in new[] { -1, 1 }) { float y0 = s < 0 ? 520 : 884; Card_(up, s < 0 ? "청군이겨라" : "백군이겨라", P(s * 9.2f, -16.02f, 2.55f), P(0, 1), 4.1f, 1.44f, m, new Rect(1024 / 2048f, 1 - (y0 + 358) / 2048f, 1022 / 2048f, 356 / 2048f)); }
    }
    static Material Rope() { var m = Simple("Assets/Settings/UnRope.mat", Hex("#d9bd86"), .12f); return m; }
    // 준비물. 놀이마다 자리 앞에 놓여 있음
    static void Gear(Transform up, Material rope)
    {
        var ms = Meshes("unP"); var mat = Mat("unP"); void G(string n, float x, float y, float z, float a = 0, float rx = 0, float rz = 0, float k = 1) { var o = new GameObject(n); o.transform.SetParent(up); o.transform.SetPositionAndRotation(P(x, y, z), Quaternion.Euler(0, 180 + a, 0) * Quaternion.Euler(rx, 0, rz)); o.transform.localScale = Vector3.one * k; o.AddComponent<MeshFilter>().sharedMesh = ms.First(q => q.name == n); o.AddComponent<MeshRenderer>().sharedMaterial = mat; }
        var S = Enumerable.Range(0, 10).Select(Slot).ToArray(); float Y = .62f;
        { var v = new List<Vector3>(); var tr = new List<int>(); int n = 220; for (int i = 0; i < n; i++) { float u = i / (float)(n - 1), a = u * 2 * Mathf.PI * 5.5f, r = .20f + .16f * Mathf.Repeat(u * 2.75f, 1), h = .035f + .055f * Mathf.Floor(u * 2.75f); var c = P(S[0].x + Mathf.Cos(a) * r, S[0].y + Y + Mathf.Sin(a) * r, h); var rd = P(Mathf.Cos(a), Mathf.Sin(a)); for (int j = 0; j < 8; j++) { float b = j / 8f * 2 * Mathf.PI; v.Add(c + (rd * Mathf.Cos(b) + Vector3.up * Mathf.Sin(b)) * (.027f + .004f * Mathf.Cos(b * 3 + a * 14))); } if (i > 0) for (int j = 0; j < 8; j++) { int e = (i - 1) * 8 + j, e2 = (i - 1) * 8 + (j + 1) % 8; tr.AddRange(new[] { e, e2, e + 8, e2, e2 + 8, e + 8 }); } } var me = new Mesh { name = "감아 둔 줄" }; me.SetVertices(v); me.SetTriangles(tr, 0); me.RecalculateNormals(); var o = new GameObject("감아 둔 줄"); o.transform.SetParent(up); o.AddComponent<MeshFilter>().sharedMesh = me; var m2 = new Material(rope); m2.SetFloat("_Cull", 0); AssetDatabase.DeleteAsset("Assets/Settings/UnRope2.mat"); AssetDatabase.CreateAsset(m2, "Assets/Settings/UnRope2.mat"); o.AddComponent<MeshRenderer>().sharedMaterial = m2; }
        G("gongA", S[1].x, S[1].y + 1.05f, .82f, 30); G("batonB", S[2].x - .1f, S[2].y + Y, .03f, 20, 0, 90); { var bd = Simple("Assets/Settings/UnBand.mat", Hex("#e0473c"), .15f); for (int i = 0; i < 3; i++) Slab(up, "발 묶는 끈", P(S[2].x + .12f * i, S[2].y + Y + .1f * (i % 2), .006f + .004f * i), new Vector3(.62f, .006f, .05f), bd); }
        G("flour", S[3].x, S[3].y + Y, .0f); G("gwa0", S[3].x + .42f, S[3].y + Y - .1f, .10f, 40, 90); G("gwa2", S[3].x + .44f, S[3].y + Y + .18f, .11f, 10); { var rng = new System.Random(3); for (int i = 0; i < 14; i++) G(i % 2 == 0 ? "kongA" : "kongB", S[4].x + (float)(rng.NextDouble() - .5) * .7f, S[4].y + Y + (float)(rng.NextDouble() - .5) * .5f, .035f + (i > 9 ? .05f : 0), i * 47); }
        G("hurdle", S[5].x, S[5].y + Y + .1f, 0); G("sack", S[5].x + .75f, S[5].y + Y + .15f, 0, 20); { var ye = Simple("Assets/Settings/UnNote.mat", Hex("#f3e07c"), .1f); for (int i = 0; i < 6; i++) Slab(up, "쪽지", P(S[6].x + (i % 3 - 1) * .20f, S[6].y + Y + (i / 3) * .17f, .005f + i * .001f), new Vector3(.13f, .003f, .09f), ye); }
        G("capA", S[7].x - .2f, S[7].y + Y, .03f, 160); G("capB", S[7].x + .2f, S[7].y + Y + .1f, .03f, 200); G("pomA", S[8].x - .2f, S[8].y + Y, .11f); G("pomA", S[8].x + .12f, S[8].y + Y + .1f, .11f, 80); G("pomB", S[8].x + .42f, S[8].y + Y - .02f, .11f, 40); G("batonA", S[9].x - .1f, S[9].y + Y, .02f, 30, 0, 90); G("batonB", S[9].x + .2f, S[9].y + Y + .08f, .02f, 110, 0, 90); G("cone", S[9].x + .7f, S[9].y + Y + .1f, 0);
    }
}
