#if EOL
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 편 나누기(2027-01-02 사용자: "데덴찌로 편가르기 아니면 알아서 편 고를지 아니면 대표둘이서 가위바위보해서 한명씩 고를지", "깍두기 미리 빼놓을지도 설정가능하게", "팀고를때 초상화로 표현하라는뜻")
//   모은 사람이 시작을 누르면 "어떻게 편 나눌까?"가 뜸. 얼굴을 누르면 그 애가 깍두기 자리로 빠짐. 한번 정한 편은 판이 끝날 때까지 그대로
//   데덴찌는 반반이 될 때까지 되풀이. 깍두기는 편이 다 나뉜 다음 가고 싶은 편으로 감. 돈은 안 걸고, 잡히거나 죽어도 안 쳐줌
//   셈은 모은 사람이 하고(PyJang) 나머지는 고른 것만 보냄(편지 54의 19~21). 얼굴은 꾸민 몸을 그대로 찍은 것(EolJjik)

// ── 얼굴 찍기 ── 몸을 딴 층으로 잠깐 옮겨서 그 애만 찍음. 뒤는 비어 있음
public static class EolJjik
{
    const int Cheung = 30; static Camera cam; static Light hae; static readonly Dictionary<Mesh, Quaternion> gibon = new Dictionary<Mesh, Quaternion>();
    // 가만히 섰을 때 머리뼈가 돌아가 있는 만큼. 이걸 빼면 얼굴이 보는 쪽이 나옴
    public static Quaternion Bon(Baeu b) { var r = b.GetComponentInChildren<SkinnedMeshRenderer>(true); if (!r || !r.sharedMesh || !b.head) return Quaternion.identity; if (gibon.TryGetValue(r.sharedMesh, out var q)) return q; int i = System.Array.IndexOf(r.bones, b.head); q = i < 0 ? Quaternion.identity : Quaternion.Inverse(b.transform.rotation) * r.transform.rotation * r.sharedMesh.bindposes[i].inverse.rotation; return gibon[r.sharedMesh] = q; }
    public static Quaternion Bwa(Baeu b) => b.head.rotation * Quaternion.Inverse(Bon(b));
    public static void Jjik(Baeu b, RenderTexture rt, float yaw = 0, float wi = .135f, float meol = 1.5f, float hwa = 18.6f)
    {
        if (!b || !b.head || !rt || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return; if (!cam) { cam = new GameObject("얼굴 사진기").AddComponent<Camera>(); Object.DontDestroyOnLoad(cam.gameObject); cam.enabled = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear; cam.cullingMask = 1 << Cheung; cam.nearClipPlane = .05f; cam.farClipPlane = 4; cam.allowHDR = false; var d = cam.GetUniversalAdditionalCameraData(); d.renderPostProcessing = false; d.renderShadows = false; d.antialiasing = AntialiasingMode.None; }
        if (!hae) foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional && l.isActiveAndEnabled) { hae = l; break; }
        var rs = b.GetComponentsInChildren<Renderer>(); var was = new int[rs.Length]; for (int i = 0; i < rs.Length; i++) { was[i] = rs[i].gameObject.layer; rs[i].gameObject.layer = Cheung; }
        var q = Quaternion.Euler(0, (Bwa(b) * Vector3.forward is var f && new Vector2(f.x, f.z).sqrMagnitude > .01f ? Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg : b.transform.eulerAngles.y) + yaw, 0); var c = b.head.position + Vector3.up * wi; cam.transform.SetPositionAndRotation(c + q * new Vector3(0, .04f, meol), q * Quaternion.Euler(1.5f, 180, 0)); cam.fieldOfView = hwa; cam.aspect = rt.width / (float)rt.height; cam.targetTexture = rt;
        var h0 = hae ? hae.transform.rotation : default; if (hae) hae.transform.rotation = Quaternion.LookRotation(q * new Vector3(-.45f, -.55f, -1)); bool fog = RenderSettings.fog; RenderSettings.fog = false;
        try { cam.Render(); } finally { RenderSettings.fog = fog; if (hae) hae.transform.rotation = h0; for (int i = 0; i < rs.Length; i++) if (rs[i]) rs[i].gameObject.layer = was[i]; cam.targetTexture = null; }
    }
}

public partial class Iyagi
{
    // ga 어떻게(1 데덴찌, 2 각자, 3 대표), gaD 어디까지(0 고르는 중, 1 데덴찌 펴 보임, 2 가위바위보, 3 펴 보임, 4 뽑기, 5 깍두기, 6 다 나뉨)
    static bool PyN(TteN n) => n is TteN.Chuk or TteN.Ieo or TteN.Oj or TteN.Gun or TteN.Gyeong; static string PyI(TteN n, int w) => n == TteN.Gun ? w == 0 ? "파랑" : "빨강" : n == TteN.Gyeong ? w == 0 ? "도둑" : "경찰" : w == 0 ? "청군" : "백군";
    static float PyGil(Han h) => h.gaD switch { 0 when h.ga == 1 => 2.5f / (1 + .10f * Mathf.Min(h.gaN, 6)), 1 => 1.5f, 2 => 2.6f, 3 => 1.5f, 4 => 9, 5 => 6, 6 => 1.7f, _ => 25 };
    static List<Gi> PyAe(Han h, System.Func<Gi, bool> f = null) => h.g.FindAll(q => q.id != h.kd && (f == null || f(q)));
    static void PySijak(Han h, int ga, int kd) { TteBakkum(h, () => { h.kd = (byte)(kd < 0 ? 255 : kd); if (ga < 1 || ga > 3) { TteSijak(h); return; } h.ga = (byte)ga; h.gaN = 0; h.gaT = 0; h.gaD = (byte)(ga == 3 ? 2 : 0); foreach (var q in h.g) { q.pyeon = 2; q.son = 0; } if (ga == 3) { var l = PyAe(h); h.dp[0] = (byte)l[0].id; h.dp[1] = (byte)l[1].id; } }); }      // 대표는 모은 사람이랑 제일 먼저 붙은 애
    static float pyMae;      // 각자 고르기: 다 고른 채로 지난 초
    static void PyJang(Han h, float dt)
    {
        h.gaT += dt; int n = PyAe(h).Count; if (n < 2) { if (h.g.Count < Mathf.Max(2, TteOf(h.n).min)) { TteBakkum(h, () => h.dan = 9); return; } PySijak(h, h.ga, -1); return; }      /* 누가 나가서 깍두기를 둘 수 없으면 처음부터 */ float L = PyGil(h);
        if (h.ga == 3 && h.gaD < 5) for (int i = 0; i < 2; i++) if (h.Of(h.dp[i]) == null) { int k = i; TteBakkum(h, () => { var l = PyAe(h, q => q.id != h.dp[1 - k] && q.pyeon == 2); if (l.Count == 0) { h.gaD = 6; h.gaT = 0; PyChae(h); return; } h.dp[k] = (byte)l[0].id; if (h.gaD == 4) l[0].pyeon = k; }); return; }
        switch (h.gaD)
        {
            case 0 when h.ga == 1: if (h.gaT > L) TteBakkum(h, () => { foreach (var q in PyAe(h)) if (q.son == 0) q.son = (byte)Random.Range(1, 3); h.gaD = 1; h.gaT = 0; }); break;
            case 1: if (h.gaT > L) { int a = PyAe(h, q => q.son == 1).Count; if (Mathf.Abs(n - 2 * a) <= n % 2) TteBakkum(h, () => { foreach (var q in PyAe(h)) q.pyeon = q.son == 1 ? 0 : 1; PyDaeum(h); }); else TteBakkum(h, () => { h.gaN = (byte)Mathf.Min(250, h.gaN + 1); h.gaD = 0; h.gaT = 0; foreach (var q in h.g) q.son = 0; }); } break;
            case 0: { bool da = PyAe(h, q => q.pyeon == 2).Count == 0 && PyAe(h, q => q.pyeon == 0).Count > 0 && PyAe(h, q => q.pyeon == 1).Count > 0; pyMae = da ? pyMae + dt : 0; if (pyMae > 2.2f || h.gaT > L) { pyMae = 0; TteBakkum(h, () => { PyChae(h); PyDaeum(h); }); } break; }
            case 2: if (h.gaT > L) TteBakkum(h, () => { for (int i = 0; i < 2; i++) { var q = h.Of(h.dp[i]); if (q.son == 0) q.son = (byte)Random.Range(1, 4); } h.gaD = 3; h.gaT = 0; }); break;
            case 3: if (h.gaT > L) TteBakkum(h, () => { int a = h.Of(h.dp[0]).son, b = h.Of(h.dp[1]).son; h.gaT = 0; foreach (var q in h.g) q.son = 0; if (a == b) { h.gaD = 2; h.gaN++; return; } h.gaC = (byte)((a - b + 3) % 3 == 1 ? 0 : 1); h.Of(h.dp[0]).pyeon = 0; h.Of(h.dp[1]).pyeon = 1; h.gaD = 4; if (PyAe(h, q => q.pyeon == 2).Count == 0) PyDaeum(h); }); break;      // 1 가위, 2 바위, 3 보
            case 4: if (h.gaT > L) { var l = PyAe(h, q => q.pyeon == 2); if (l.Count > 0) PyPpop(h, l[Random.Range(0, l.Count)].id); } break;
            case 5: if (h.gaT > L) TteBakkum(h, () => { var k = h.Of(h.kd); if (k != null && k.pyeon == 2) k.pyeon = PyJeok(h); h.gaD = 6; h.gaT = 0; }); break;
            case 6: if (h.gaT > L) TteBakkum(h, () => { PyChae(h); if (h.Of(h.kd) is { pyeon: 2 } k) k.pyeon = PyJeok(h); TteSijak(h, true); }); break;
        }
    }
    // 그쪽에 아직 살아 있는 애가 있나. 깍두기는 안 쳐줌(편에 깍두기뿐이면 쳐줌)
    static bool PySal(Han h, int w) => h.g.Exists(q => q.pyeon == w && q.sang == 0 && (!h.Kk(q.id) || h.g.TrueForAll(x => x.pyeon != w || h.Kk(x.id))));
    static int PyJeok(Han h) { int a = PyAe(h, q => q.pyeon == 0).Count, b = PyAe(h, q => q.pyeon == 1).Count; return a == b ? Random.Range(0, 2) : a < b ? 0 : 1; }
    static void PyChae(Han h) { foreach (var q in PyAe(h, q => q.pyeon == 2)) q.pyeon = PyJeok(h); for (int w = 0; w < 2; w++) if (PyAe(h, q => q.pyeon == w).Count == 0) { var l = PyAe(h); l[Random.Range(0, l.Count)].pyeon = w; } }      // 안 고른 애는 적은 쪽으로. 한쪽이 비면 하나 옮김
    static void PyDaeum(Han h) { h.gaT = 0; h.gaD = (byte)(h.Of(h.kd) != null ? 5 : 6); }
    static void PyPpop(Han h, int id) { TteBakkum(h, () => { var g = h.Of(id); if (g == null || g.pyeon != 2 || id == h.kd) return; g.pyeon = h.gaC; h.gaC ^= 1; h.gaT = 0; var l = PyAe(h, q => q.pyeon == 2); if (l.Count == 1) { l[0].pyeon = h.gaC; l.Clear(); } if (l.Count == 0) PyDaeum(h); }); }      // 마지막 한 애는 물어볼 것 없이 감
    // 부탁: 19 손 냄, 20 편 고름(2는 가운데), 21 뽑음
    static void PyButak(Han h, Gi g, int op, int a)
    {
        if (h.dan != 0 || h.ga == 0) return; bool dp = g.id == h.dp[0] || g.id == h.dp[1];
        if (op == 19 && g.id != h.kd && (h.ga == 1 && h.gaD == 0 && a is 1 or 2 || h.gaD == 2 && dp && a is > 0 and < 4)) g.son = (byte)a;      // 펴 보일 때까지는 아무한테도 안 알림
        else if (op == 20 && a < 3 && (h.ga == 2 && h.gaD == 0 && g.id != h.kd || h.gaD == 5 && g.id == h.kd && a < 2)) { if (g.pyeon == a) return; pyMae = 0; TteBakkum(h, () => { g.pyeon = a; if (h.gaD == 5) h.gaT = Mathf.Max(h.gaT, PyGil(h) - 1.1f); }); }
        else if (op == 21 && h.gaD == 4 && g.id == h.dp[h.gaC]) PyPpop(h, a);
    }

    // ── 내 몸 ── 둥글게 모여 서서 가운데로 손을 내밂
    PyeonPan pyPan; bool pyHam; public static float pyBoS, pyNaga; public static int pyBot, pyBotK = -1;      // 시험: 어떻게 나눌지(0이면 아무렇게나), 깍두기로 빼 둘 애(몇째)
    IEnumerator PyHagi(Han h0)
    {
        if (pyHam) yield break; pyHam = true; bool jang = h0.Jang; if (!jang) { if (Meok.one && Meok.one.Busy) Meok.one.Stop(); for (float w = 0; boy && (boy.jigeum || ui.Goreuneun || dnGo) && w < 4; w += Time.deltaTime) { Pad.geuman = boy.jigeum && (int)(w * 6) % 2 == 0; if (ui.Goreuneun) ui.Dadda(); if (w > 1.8f && donNae != null) donJim = true; yield return null; } Pad.geuman = false; }
        bool Ing() => dong && boy && han is { dan: 0, ga: > 0 } x && x.Na != null; if (!Ing()) { pyHam = false; yield break; }
        if (Jikjeop) DnBom(false); ChNoa(); dnGo = true; Lock(); DnKeys(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); var c = Gil.Near(h0.at); var h = han; int i = h.g.FindIndex(q => q.id == NaB), n = h.g.Count; float R = .50f + .055f * n, a = i * 360f / n; var d = Quaternion.Euler(0, a, 0) * Vector3.forward; me.Put(Gil.Near(c + d * R), a + 180); var cd = Quaternion.Euler(0, a + 24, 0) * Vector3.forward; eye.Fix(c + cd * (R + 1.9f) + Vector3.up * 1.75f, c + Vector3.up * .62f, 40); pyPan?.Kkamppak(); float bt = 0, son = 0; int pick = 0; var p = me.act.Palm;
        while (Ing())
        {
            h = han; var na = h.Na; bt += Time.deltaTime; bool nae = na.id != h.kd && (h.ga == 1 && h.gaD < 2 || h.ga == 3 && h.gaD is 2 or 3 && (na.id == h.dp[0] || na.id == h.dp[1])); son = Mathf.MoveTowards(son, nae ? 1 : 0, Time.deltaTime * 5); float g = h.gaD is 1 or 3 ? 0 : Mathf.Abs(Mathf.Sin(h.gaT * 7.5f)); p = Vector3.Lerp(p, c + d * .13f + Vector3.up * (.76f + .11f * g), 1 - Mathf.Exp(-18 * Time.deltaTime)); Son1(me, 0, p, son);
            if (bot && (bt > .5f)) { bt = Random.Range(-.3f, .2f); pick = Random.Range(0, 3); if (h.gaD is 0 && h.ga == 1) TteButak_(19, 1 + pick % 2); else if (h.gaD == 2) TteButak_(19, 1 + pick); else if (h.gaD == 0 && na.pyeon == 2 || h.gaD == 5 && na.id == h.kd && na.pyeon == 2) TteButak_(20, pick % 2); else if (h.gaD == 4 && na.id == h.dp[h.gaC]) { var l = PyAe(h, q => q.pyeon == 2); if (l.Count > 0) TteButak_(21, l[pick % l.Count].id); } }
            yield return null;
        }
        pyHam = false; if (!boy) yield break; Son1(me, 0, Rest_(me, 0), 0); if (han is { dan: 1 } k && k.Na != null) { if (!k.Jang) dnGo = false; yield break; }      // 시작했으면 TteJunbi가 이어서 함
        Free(); dnGo = false;
    }
    void PyT(Han h, float dt)
    {
        bool on = h is { dan: 0, ga: > 0 } && h.Na != null; if (bot && on && pyNaga > 0 && NaB == tteNagaN && (pyNaga -= dt) <= 0) { Note("편 나누다 빠짐 " + h.gaD); if (tteKkeo > 0) Jeonseon.Kkeunki(); else TteButak_(1); return; } if (on && !pyHam) StartCoroutine(PyHagi(h)); if (on && !pyPan) pyPan = PyeonPan.Yeolgi(this); if (!on && pyPan && !pyPan.goreugi) { pyPan.Datgi(); pyPan = null; } if (on && !h.Jang) h.gaT += dt; if (pyPan) pyPan.Dol(h, dt);
    }
    // 모은 사람이 시작을 눌렀을 때. 고르면 (어떻게, 깍두기), 그만두면 어떻게가 -1
    IEnumerator PyGoreugi(Han h, System.Action<int, int> kkeut)
    {
        if (bot && pyBoS <= 0) { kkeut(pyBot, pyBotK >= 0 && pyBotK < h.g.Count && h.g.Count > 2 ? h.g[pyBotK].id : -1); yield break; } var p = pyPan = PyeonPan.Yeolgi(this); p.goreugi = true; p.kkD = -1; if (bot) StartCoroutine(After(pyBoS, () => { if (!p) return; p.eotteo = pyBot; p.kkD = pyBotK >= 0 && pyBotK < h.g.Count ? h.g[pyBotK].id : -1; StartCoroutine(After(1.2f, () => p.goreugi = false)); })); while (dong && boy && han == h && h.dan == 0 && p && p.goreugi) yield return null; if (!p) { kkeut(-1, -1); yield break; } p.goreugi = false; if (p.eotteo < 1 || p.eotteo > 3) { p.Datgi(); pyPan = null; } kkeut(p.eotteo, p.kkD);
    }

#if MAKCHA_TEST
    // 시험 dongS=pyson: 손 모양이랑 애들 얼굴을 뒤가 빈 그림으로 뽑음(Resources/Pyeon은 이걸 blender/pyeon.py가 다듬은 것)
    IEnumerator PySon()
    {
        yield return new WaitForSeconds(2); var o = me.transform.position + Vector3.up * 30; var eo = new GameObject("손 눈").transform; eo.position = o + Vector3.back * 1; var s = GunSon.Keunson(null, false); var was = Son.eye; Son.eye = eo; s.side = 180; s.lift = 180; s.body = new Vector3(0, -.6f, .9f); var c = new GameObject("손 사진기").AddComponent<Camera>(); c.enabled = false; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.clear; c.cullingMask = 1 << 30; c.nearClipPlane = .05f; c.farClipPlane = 4; c.allowHDR = false; c.fieldOfView = 11; var rt = new RenderTexture(768, 768, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 8 }; foreach (var t in s.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 30; if (s.Bichin) foreach (var t in s.Bichin.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 30;
        var K = new Vector3(70, 90, 48); var fl = Son.Flat; var gawi = new Son.Pose { mo = 0, i = new Vector3(2, 4, 2), m = new Vector3(2, 4, 2), r = K, p = K, t1 = new Vector3(20, 6, 26), t2 = new Vector3(24, -26, -42), t3 = new Vector3(0, -24, -36) }; var bo = new Son.Pose { mo = 0, i = fl.i, m = fl.m, r = fl.r, p = fl.p, t1 = fl.t1, t2 = fl.t2, t3 = fl.t3 }; var poi = new Son.Pose { mo = 0, i = new Vector3(4, 6, 3), m = K, r = K, p = K, t1 = new Vector3(6, 2, 10), t2 = new Vector3(10, -16, -30), t3 = new Vector3(0, -14, -24) };
        foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) l.transform.rotation = Quaternion.LookRotation(new Vector3(.35f, -.35f, 1)); foreach (var (n, p, f, b) in new[] { ("badak", bo, Vector3.up, Vector3.forward), ("deung", bo, Vector3.up, Vector3.back), ("gawi", gawi, Vector3.up, Vector3.back), ("bawi", Son.Fist, Vector3.up, Vector3.back), ("garik", poi, Vector3.up, Vector3.back), ("gawi2", gawi, Vector3.up, Vector3.forward), ("bawi2", Son.Fist, Vector3.up, Vector3.forward), ("garik2", poi, Vector3.up, Vector3.forward) }) { for (int i = 0; i < 3; i++) { s.Palm(o, f, b, p); yield return null; } s.Palm(o, f, b, p); c.transform.SetPositionAndRotation(o + Vector3.back * 1.1f + Vector3.up * .01f, Quaternion.identity); PyJeojang(c, rt, n); }
        Son.eye = was; foreach (var (n, k) in new[] { ("boy", 2), ("deok", 2), ("eun", 2), ("hyun", 6), ("bora", 0), ("dong", 3), ("min", 2), ("soon", 2) }) { var b = Spawn(n, "얼굴 " + n); b.Put(me.transform.position + me.transform.forward * 2, 30); b.Face(k); for (int i = 0; i < 4; i++) yield return null; EolJjik.Jjik(b, rt); PyGeu(rt, "eol_" + n); Off(b); Destroy(b.gameObject); }
        Note("손 그림 끝");
    }
    public static string pyGot = "."; void PyJeojang(Camera c, RenderTexture rt, string n) { c.targetTexture = rt; c.Render(); PyGeu(rt, n); } void PyGeu(RenderTexture rt, string n) { var a = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(rt.width, rt.height, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); RenderTexture.active = a; System.IO.File.WriteAllBytes(pyGot + "/py_" + n + ".png", t.EncodeToPNG()); Destroy(t); }
#endif

    // ── 화면 ──
    class PyeonPan : MonoBehaviour
    {
        static readonly Color Ink = new Color32(51, 34, 31, 255), Hin = new Color32(255, 248, 232, 255), Cheong = new Color32(66, 120, 222, 255), Ppal = new Color32(226, 86, 66, 255), Nol = new Color32(255, 214, 92, 255), Haneul = new Color32(104, 190, 250, 255), Gyul = new Color32(255, 150, 62, 255);
        static readonly Color[] Ba = { new Color32(255, 226, 150, 255), new Color32(178, 224, 246, 255), new Color32(255, 196, 206, 255), new Color32(196, 232, 178, 255), new Color32(222, 204, 246, 255), new Color32(255, 208, 168, 255), new Color32(182, 232, 222, 255), new Color32(242, 236, 176, 255) };
        class Tok { public int id; public RectTransform r, mom; public RawImage im, son; public Image tt, ba; public TextMeshProUGUI w; public RenderTexture x; public Vector2 p, v, to; public float k = 1, kv, kTo = 1, sonK; public bool sonB; }
        Iyagi i; TMP_FontAsset font; Sprite key; CanvasGroup cg; float show, t; bool na_; readonly List<Tok> tok = new List<Tok>(); int dol; RectTransform kkJa, ja0, ja1; Image z0, z1; TextMeshProUGUI zw0, zw1, je, kkW; Image beon; float beonT = 9, jeT = 9; readonly RectTransform[] dan = new RectTransform[4]; readonly RawImage[] danG = new RawImage[4]; readonly TextMeshProUGUI[] danW = new TextMeshProUGUI[4]; readonly float[] danK = new float[4]; Gorum go; string kku = ""; int wasN = -1, wasD = -1, naeN; int[] hand;
        public bool goreugi; public int eotteo = -1, kkD = -1; RectTransform root;
        static Sprite won, teu; static Sprite Won { get { if (won) return won; const int N = 128; var x = new Texture2D(N, N, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave }; for (int b = 0; b < N; b++) for (int a = 0; a < N; a++) x.SetPixel(a, b, new Color(1, 1, 1, Mathf.Clamp01(N / 2f - 1 - new Vector2(a + .5f - N / 2f, b + .5f - N / 2f).magnitude))); x.Apply(); return won = Sprite.Create(x, new Rect(0, 0, N, N), new Vector2(.5f, .5f)); } }
        // 점선 동그라미. 깍두기 자리
        static Sprite Teu { get { if (teu) return teu; const int N = 192; var x = new Texture2D(N, N, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave }; for (int b = 0; b < N; b++) for (int a = 0; a < N; a++) { var q = new Vector2(a + .5f - N / 2f, b + .5f - N / 2f); float r = q.magnitude, e = Mathf.Clamp01(4.5f - Mathf.Abs(r - N / 2f + 7)), s = Mathf.Repeat(Mathf.Atan2(q.y, q.x) / 6.2832f * 14, 1); x.SetPixel(a, b, new Color(1, 1, 1, Mathf.Max(e * Mathf.Clamp01((.62f - s) * 20) * Mathf.Clamp01(s * 20), r < N / 2f - 10 ? .16f : 0))); } x.Apply(); return teu = Sprite.Create(x, new Rect(0, 0, N, N), new Vector2(.5f, .5f)); } }

        public static PyeonPan Yeolgi(Iyagi i)
        {
            var o = new GameObject("편 나누기"); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 31; var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; var p = o.AddComponent<PyeonPan>(); p.i = i; p.font = i.boyTalk.font; p.key = i.boyTalk.key; p.root = (RectTransform)o.transform; p.Jja(); i.boyTalk.Hint(); Meomchum.Lock(false); Meomchum.maus = false; return p;
        }
        bool dat; public void Datgi() { if (dat) return; dat = true; Meomchum.Lock(true); Meomchum.maus = true; } void OnDestroy() { if (!dat) { Meomchum.Lock(true); Meomchum.maus = true; } foreach (var q in tok) if (q.x) { q.x.Release(); Destroy(q.x); } }
        void Update() { if (!dat) return; show -= Time.deltaTime * 5; cg.alpha = Mathf.Clamp01(show); if (show <= 0) Destroy(gameObject); }
        RectTransform Ja(string n, Transform u, Vector2 p, Vector2 s) { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(u, false); r.sizeDelta = s; r.anchoredPosition = p; return r; }
        Image Im(string n, Transform u, Vector2 p, Vector2 s, Color c, Sprite sp = null) { var q = Ja(n, u, p, s).gameObject.AddComponent<Image>(); q.sprite = sp ? sp : key; if (!sp) { q.type = Image.Type.Sliced; q.pixelsPerUnitMultiplier = .62f; } q.color = c; q.raycastTarget = false; return q; }
        RawImage Geu(string n, Transform u, Vector2 p, Vector2 s) { var q = Ja(n, u, p, s).gameObject.AddComponent<RawImage>(); q.texture = n == "" ? null : Geurim.Get("Pyeon/" + n); q.raycastTarget = false; return q; }
        TextMeshProUGUI Wd(string s, float size, Transform u, Vector2 p, float w, Color? c = null) { var q = Ja("글", u, p, new Vector2(w, size * 1.5f)).gameObject.AddComponent<TextMeshProUGUI>(); q.font = font; q.fontSize = size; q.text = s; q.raycastTarget = false; q.textWrappingMode = TextWrappingModes.NoWrap; q.alignment = TextAlignmentOptions.Center; if (c is { } k) q.color = k; else Geul.Hin(q); return q; }
        void Jja()
        {
            cg = gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; var eo = Im("어둠", transform, Vector2.zero, new Vector2(5000, 2400), new Color(.13f, .09f, .13f, .86f), Won); eo.sprite = null;
            z0 = Im("왼쪽 편", transform, new Vector2(-706, -20), new Vector2(440, 860), Cheong); z1 = Im("오른쪽 편", transform, new Vector2(706, -20), new Vector2(440, 860), Ppal); zw0 = Wd("", 62, z0.transform, new Vector2(0, 366), 420); zw1 = Wd("", 62, z1.transform, new Vector2(0, 366), 420);
            kkJa = Im("깍두기 자리", transform, new Vector2(0, -330), new Vector2(168, 168), Hin, Teu).rectTransform; kkW = Wd("깍두기", 30, kkJa, new Vector2(0, -106), 300); for (int k = 0; k < 4; k++) { dan[k] = Im("단추", transform, new Vector2(-495 + 330 * k, -60), new Vector2(300, 220), Hin).rectTransform; danG[k] = Geu("", dan[k], new Vector2(0, 26), new Vector2(190, 130)); danW[k] = Wd("", 34, dan[k], new Vector2(0, -72), 300, Ink); }
            je = Wd("", 78, transform, new Vector2(0, 424), 1600); beon = Im("번쩍", transform, Vector2.zero, new Vector2(5000, 2400), new Color(1, 1, 1, 0), Won); beon.sprite = null; go = new Gorum(root);
        }
        public void Kkamppak() { beonT = 0; }
        void Je(string s) { if (je.text == s) return; je.text = s; jeT = 0; }
        Tok Of(int id) => tok.Find(q => q.id == id);
        void Matchugi(Han h)
        {
            for (int a = tok.Count - 1; a >= 0; a--) if (h.Of(tok[a].id) == null) { var q = tok[a]; if (q.x) { q.x.Release(); Destroy(q.x); } Destroy(q.r.gameObject); tok.RemoveAt(a); } foreach (var g in h.g) if (Of(g.id) == null)
            {
                var q = new Tok { id = g.id, r = Ja("얼굴", transform, new Vector2(0, 700), new Vector2(150, 150)) }; q.p = q.to = new Vector2(0, 700); q.mom = Ja("몸", q.r, Vector2.zero, new Vector2(150, 150)); q.tt = Im("테두리", q.mom, Vector2.zero, new Vector2(164, 164), Ink, Won); q.ba = Im("바탕", q.mom, Vector2.zero, new Vector2(150, 150), Ba[g.id % Ba.Length], Won); q.ba.gameObject.AddComponent<Mask>(); q.im = Geu("", q.ba.transform, Vector2.zero, new Vector2(150, 150)); q.x = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; q.im.texture = q.x; q.im.enabled = false;
                q.w = Wd(HaruI_(g.id), 28, q.r, new Vector2(0, -96), 260); q.son = Geu("", q.mom, new Vector2(70, -34), new Vector2(118, 118)); q.son.enabled = false; tok.Add(q);
            }
        }
        // 편 안에서 몇째 자리. 두 줄로 차곡차곡
        static Vector2 JaE(int w, int k, int n) { float x = w == 0 ? -706 : 706; int yeol = n > 3 ? 2 : 1; float g = yeol == 1 ? 236 : 218; int jul = (n + yeol - 1) / yeol, a = k % yeol, b = k / yeol; return new Vector2(x + (yeol == 2 ? (k == n - 1 && n % 2 == 1 ? 0 : a * 206 - 103) : 0), (jul - 1) * g * .5f - b * g - 56); }
        void Danchu(int k, string g, string w, Vector2 p, Vector2 s, bool on) { dan[k].gameObject.SetActive(on); if (!on) return; if (danG[k].name != g) { danG[k].name = g; danG[k].texture = Geurim.Get("Pyeon/" + g); danG[k].color = Color.white; } danW[k].text = w; dan[k].sizeDelta = s; dan[k].anchoredPosition = p; danW[k].rectTransform.anchoredPosition = new Vector2(0, -s.y * .5f + 36); danG[k].rectTransform.anchoredPosition = new Vector2(0, 22); danG[k].rectTransform.sizeDelta = Vector2.one * (s.y - 84) * new Vector2(g is "deden" or "gakja" or "daepyo" or "amu" ? 1.5f : 1, 1); }
        void Goljul(string s, System.Action a) { if (kku == s) return; kku = s; go.k.Clear(); go.at = 0; a(); foreach (var q in danK) { } }      // 고를 것이 바뀌었을 때만 새로 담음
        void Kan(RectTransform r, Vector2 half, System.Action<bool> f = null) => go.k.Add(new Gorum.Kan { r = r, half = half, tto = (b, d) => f?.Invoke(b) });
        void KanD(int k) => Kan(dan[k], dan[k].sizeDelta * .5f, b => { danK[k] = Mathf.MoveTowards(danK[k], b ? 1 : 0, Time.deltaTime * 9); dan[k].localScale = Vector3.one * (1 + .10f * danK[k]); dan[k].GetComponent<Image>().color = Color.Lerp(Hin, Nol, danK[k]); });
        void KanT(Tok q, float k = 1.16f) => Kan(q.r, new Vector2(84, 92), b => { q.kTo = b ? k : 1; if (b) q.tt.color = Nol; });

        public void Dol(Han h, float dt)
        {
            if (dat || h == null) return; dt = Mathf.Min(dt, .05f); show = Mathf.Min(1, show + dt * 5); cg.alpha = show; t += dt; Matchugi(h); int nid = NaB; var na = h.Na; int n = h.g.Count; bool zo_ = !goreugi && h.n is not (TteN.Gun or TteN.Gyeong); float K = n <= 4 ? 1.34f : n <= 6 ? 1.18f : 1; foreach (var q in tok) { q.kTo = 1; q.tt.color = Ink; q.w.text = (!goreugi && q.id == h.kd ? "깍두기 " : "") + HaruI_(q.id); q.w.color = zo_ && q.p.x > 500 ? Ink : Geul.Cream; }
            bool zo = !goreugi; z0.gameObject.SetActive(zo); z1.gameObject.SetActive(zo); if (zo) { zw0.text = PyI(h.n, 0); zw1.text = PyI(h.n, 1); bool pp = h.n is TteN.Gun or TteN.Gyeong; z1.color = pp ? Ppal : new Color32(240, 234, 218, 255); zw1.color = pp ? Geul.Cream : Ink; } int kd = goreugi ? kkD : h.kd == 255 ? -1 : h.kd; bool kj = goreugi && n > 2 || kd >= 0 && h.gaD < 5; kkJa.gameObject.SetActive(kj); kkJa.anchoredPosition = goreugi ? new Vector2(0, -330) : h.ga == 1 && h.gaD < 2 ? new Vector2(0, 104) : h.gaD is 2 or 3 ? new Vector2(0, -190) : new Vector2(0, -392); kkW.enabled = goreugi; kkW.rectTransform.anchoredPosition = new Vector2(0, kd < 0 ? -106 : 108);
            var mid = new List<Tok>(); foreach (var g in h.g) { var q = Of(g.id); if (g.id == kd) { q.to = goreugi || h.gaD < 5 ? kkJa.anchoredPosition : g.pyeon < 2 ? default : new Vector2(0, 30); if (goreugi || h.gaD < 5 || g.pyeon == 2) continue; } if (!goreugi && g.pyeon < 2) continue; mid.Add(q); }
            if (!goreugi) for (int w = 0; w < 2; w++) { var l = h.g.FindAll(q => q.pyeon == w && (q.id != kd || h.gaD >= 5)); if (h.ga == 3) l.Sort((a, b) => (b.id == h.dp[w] ? 1 : 0) - (a.id == h.dp[w] ? 1 : 0)); for (int k = 0; k < l.Count; k++) Of(l[k].id).to = JaE(w, k, l.Count); }
            if (goreugi) { for (int k = 0; k < mid.Count; k++) mid[k].to = new Vector2((k - (mid.Count - 1) * .5f) * Mathf.Min(210, 1500f / Mathf.Max(1, mid.Count)), 236); GoreugiT(h, mid, kd, n); }
            else if (h.ga == 1 && h.gaD < 2) { int at = mid.FindIndex(q => q.id == nid); for (int k = 0; k < mid.Count; k++) { float a = (k - Mathf.Max(0, at)) * 6.2832f / mid.Count; mid[k].to = new Vector2(Mathf.Sin(a) * 330, (kd >= 0 ? 92 : 84) - Mathf.Cos(a) * (kd >= 0 ? 232 : 206)); } DedenT(h, mid, na); }
            else { int yeol = mid.Count > 4 ? 3 : Mathf.Max(1, mid.Count), jul = (mid.Count + yeol - 1) / yeol; if (h.gaD is 2 or 3) { var l = mid.FindAll(q => q.id != h.dp[0] && q.id != h.dp[1]); for (int k = 0; k < l.Count; k++) l[k].to = new Vector2((k - (l.Count - 1) * .5f) * 156, 282); for (int w = 0; w < 2; w++) if (Of(h.dp[w]) is { } q) { q.to = new Vector2(w == 0 ? -240 : 240, 6); q.kTo = 1.7f; } } else for (int k = 0; k < mid.Count; k++) mid[k].to = new Vector2((k % yeol - (Mathf.Min(yeol, mid.Count - k / yeol * yeol) - 1) * .5f) * 226, ((jul - 1) * .5f - k / yeol) * 232 + 50); if (h.gaD is 2 or 3) GbbT(h, na); else if (h.gaD == 4) PpopT(h, mid, na); else if (h.gaD == 6) KkeutT(h, na); else GakjaT(h, na); }
            if (!goreugi) { wasD = h.gaD; wasN = h.gaN; } foreach (var q in tok) if (!(goreugi && n > 6) && q.id != kd) q.kTo *= Mathf.Abs(q.to.x) > 600 ? h.g.FindAll(x => x.pyeon == (q.to.x < 0 ? 0 : 1)).Count > 3 ? 1.1f : 1.26f : h.gaD is 2 or 3 && !goreugi ? 1 : K; else if (!goreugi && h.gaD > 4 && Mathf.Abs(q.to.x) > 600) q.kTo *= 1.1f; Umjigim(h, dt);
        }
        void Son(Tok q, string s) { bool on = s != ""; if (on && q.son.name != s) { q.son.name = s; q.son.texture = Geurim.Get("Pyeon/" + s); } q.son.enabled = on; }
        void Umjigim(Han h, float dt)
        {
            // 용수철처럼 날아가서 통 튐. 빠를수록 가는 쪽으로 늘어남
            foreach (var q in tok) { for (int s = 0; s < 3; s++) { float e = dt / 3; q.v += ((q.to - q.p) * 150 - q.v * 15) * e; q.p += q.v * e; q.kv += ((q.kTo - q.k) * 260 - q.kv * 15) * e; q.k += q.kv * e; } float b = q.v.magnitude, na = Mathf.Min(.30f, b / 5200); q.r.anchoredPosition = q.p; q.r.localScale = Vector3.one * q.k; float gak = b > 60 ? Mathf.Atan2(q.v.y, q.v.x) * Mathf.Rad2Deg - 90 : 0; q.mom.localScale = new Vector3(1 - na * .6f * Mathf.Abs(Mathf.Cos(gak * Mathf.Deg2Rad)) + na * .6f * Mathf.Abs(Mathf.Sin(gak * Mathf.Deg2Rad)), 1 + na * .8f * Mathf.Abs(Mathf.Cos(gak * Mathf.Deg2Rad)) - na * .5f * Mathf.Abs(Mathf.Sin(gak * Mathf.Deg2Rad)), 1); q.mom.localRotation = Quaternion.Euler(0, 0, Mathf.Clamp(-q.v.x * .012f, -16, 16) + 2.2f * Mathf.Sin(t * 2.3f + q.id * 1.7f)); q.sonK = Mathf.MoveTowards(q.sonK, 0, dt * 4); float sk = 1 + .7f * q.sonK * q.sonK; q.son.rectTransform.localScale = new Vector3(q.sonB ? -sk : sk, sk, 1); }
            if (tok.Count > 0) { for (int k = 0; k < (t < .3f ? tok.Count : 1); k++) { var q = tok[dol++ % tok.Count]; var b = q.id == NaB ? me : NamB(q.id); if (b) { EolJjik.Jjik(b, q.x); q.im.enabled = true; } } }
            jeT += dt; float u = Mathf.Clamp01(jeT / .16f); je.rectTransform.localScale = Vector3.one * Mathf.LerpUnclamped(1.55f, 1, 1 - Mathf.Pow(1 - u, 3)) * (1 + .03f * Mathf.Sin(t * 5)); je.rectTransform.localRotation = Quaternion.Euler(0, 0, 1.6f * Mathf.Sin(t * 2.1f)); beonT += dt; beon.color = new Color(1, 1, 1, .55f * Mathf.Clamp01(1 - beonT * 5));
        }
        void Sori(string s, float v = .4f, float p = 1) => Sfx.Play(i.boy.ear, s, v, p);

        // 어떻게 나눌지 고르기(모은 사람만)
        void GoreugiT(Han h, List<Tok> mid, int kd, int n)
        {
            Je("어떻게 편 나눌까?"); var l = new[] { ("deden", "데덴찌"), ("gakja", "각자 고르기"), ("daepyo", "대표가 뽑기"), ("amu", "아무렇게나") }; for (int k = 0; k < 4; k++) Danchu(k, l[k].Item1, l[k].Item2, new Vector2(-495 + 330 * k, -40), new Vector2(300, 236), true); foreach (var q in tok) Son(q, "");
            Goljul("고르기" + n, () => { for (int k = 0; k < 4; k++) KanD(k); if (n > 2) foreach (var q in tok) KanT(q); }); int at = go.Dol(Time.deltaTime); if (at == -2) { eotteo = -1; goreugi = false; Datgi(); i.pyPan = null; return; } if (at < 0) return; if (at < 4) { eotteo = at == 3 ? 0 : at + 1; Sori("tok", .5f, 1.2f); goreugi = false; kku = ""; return; } var p = tok[at - 4]; kkD = kkD == p.id ? -1 : p.id; Sori("shut", .35f, 1.2f);
        }
        // 데덴찌. 외치는 동안 손이 팔랑팔랑 뒤집히고, 찌! 하면 멈춤
        void DedenT(Han h, List<Tok> mid, Gi na)
        {
            float u = h.gaT / PyGil(h); bool pyeo = h.gaD == 1; string s = pyeo ? "찌!" : u < .30f ? "엎어라~" : u < .62f ? "뒤집어라~" : "데덴~"; if (je.text != s) { Sori(pyeo ? "teok" : "tok", pyeo ? .8f : .3f, pyeo ? 1 : 1 + u * .3f); if (pyeo) beonT = .06f; } Je(s); bool nado = na.id != h.kd; if (wasD != h.gaD && !pyeo) naeN = 0;
            foreach (var q in mid) { var g = h.Of(q.id); if (pyeo) { Son(q, g.son == 1 ? "badak" : "deung"); if (wasD == 0) { q.sonK = 1; q.kv += 5; } } else if (q.id == NaB && naeN > 0) Son(q, naeN == 1 ? "badak" : "deung"); else Son(q, (int)(t * (u > .62f ? 13 : 5) + q.id) % 2 == 0 ? "badak" : "deung"); if (q.id == NaB) q.kTo = 1.14f; if (pyeo || q.id == NaB && naeN > 0) q.tt.color = (pyeo ? g.son : naeN) == 1 ? Haneul : Gyul; }
            Danchu(0, "badak", "손바닥", new Vector2(-170, -408), new Vector2(210, 210), nado && !pyeo); Danchu(1, "deung", "손등", new Vector2(170, -408), new Vector2(210, 210), nado && !pyeo); Danchu(2, "", "", default, default, false); Danchu(3, "", "", default, default, false); if (!nado || pyeo) return; Goljul("데덴찌" + h.gaN, () => { KanD(0); KanD(1); }); int a0 = go.at; go.dwiro = false; int d = go.Dol(Time.deltaTime); if (d >= 0 || go.at != a0 || Pad.Nulleot(Key.A) || Pad.Nulleot(Key.D)) { int k = go.at + 1; if (k != naeN) { naeN = k; Sori("tak", .25f, 1.1f + k * .1f); i.TteButak_(19, k); } }
        }
        // 가위바위보. 대표 둘만 냄
        static readonly string[] Gbb = { "", "gawi", "bawi", "badak" };
        void GbbT(Han h, Gi na)
        {
            bool pyeo = h.gaD == 3; float u = h.gaT / PyGil(h); string s = pyeo ? "보!" : u < .45f ? "가위~" : "바위~"; if (je.text != s) { Sori(pyeo ? "teok" : "tok", pyeo ? .8f : .3f, 1); if (pyeo) beonT = .06f; } Je(s); bool nado = na.id == h.dp[0] || na.id == h.dp[1]; if (wasD != h.gaD && !pyeo) naeN = 0; foreach (var q in tok) { int w = q.id == h.dp[0] ? 0 : q.id == h.dp[1] ? 1 : -1; if (w < 0) { Son(q, ""); continue; } q.son.rectTransform.anchoredPosition = new Vector2(w == 0 ? 88 : -88, -34); Son(q, pyeo ? Gbb[Mathf.Clamp(h.Of(q.id).son, 1, 3)] : q.id == NaB && naeN > 0 ? Gbb[naeN] : "bawi"); q.sonB = w == 1; if (pyeo && wasD == 2) { q.sonK = 1; q.kv += 5; } if (!pyeo) q.to.y += 26 * Mathf.Abs(Mathf.Sin(h.gaT * 5)); }
            for (int k = 0; k < 3; k++) Danchu(k, Gbb[k + 1], new[] { "가위", "바위", "보" }[k], new Vector2(-250 + 250 * k, -408), new Vector2(210, 210), nado && !pyeo); Danchu(3, "", "", default, default, false); if (!nado || pyeo) return; Goljul("가위바위보" + h.gaN, () => { for (int k = 0; k < 3; k++) KanD(k); }); int a0 = go.at; go.dwiro = false; int d = go.Dol(Time.deltaTime); if (d >= 0 || go.at != a0 || naeN == 0 && h.gaT > .8f) { int k = go.at + 1; if (k != naeN) { naeN = k; Sori("tak", .25f, 1.2f); i.TteButak_(19, k); } }
        }
        void Eopda() { for (int k = 0; k < 4; k++) Danchu(k, "", "", default, default, false); foreach (var q in tok) Son(q, ""); }
        // 대표가 번갈아 한 명씩
        void PpopT(Han h, List<Tok> mid, Gi na)
        {
            Eopda(); bool nae = na.id == h.dp[h.gaC]; Je(HaruI_(h.dp[h.gaC])); var c = Of(h.dp[h.gaC]); if (c != null) { c.kTo = 1.12f + .07f * Mathf.Sin(t * 7); c.tt.color = Nol; Son(c, "garik"); c.sonB = h.gaC == 1; c.son.rectTransform.anchoredPosition = new Vector2((h.gaC == 0 ? 92 : -92) + 10 * Mathf.Sin(t * 9) * (h.gaC == 0 ? 1 : -1), -6); } foreach (var q in tok) if (q != c) q.sonB = false; foreach (var q in tok) if (q != c) q.son.rectTransform.anchoredPosition = new Vector2(70, -34); if (!nae) { kku = ""; return; }
            Goljul("뽑기" + mid.Count, () => { foreach (var q in mid) KanT(q, 1.28f); }); go.dwiro = false; int d = go.Dol(Time.deltaTime); if (d >= 0 && d < mid.Count && h.gaT > .3f) { Sori("tok", .5f, 1.2f); i.TteButak_(21, mid[d].id); }
        }
        // 각자 가고 싶은 편으로. 깍두기가 편 고를 때도 이것
        void GakjaT(Han h, Gi na)
        {
            bool kk = h.gaD == 5, nae = kk ? na.id == h.kd : na.id != h.kd; Eopda(); bool da = !kk && h.g.TrueForAll(q => q.id == h.kd || q.pyeon < 2); Je(kk ? "깍두기는 어느 편?" : da ? "간다!" : "어느 편?"); if (kk && Of(h.kd) is { } q0) q0.kTo = q0.to.x == 0 ? 1.5f : 1; if (!nae) return; Danchu(0, "oen", "A", new Vector2(-220, -400), new Vector2(170, 170), true); Danchu(1, "oreun", "D", new Vector2(220, -400), new Vector2(170, 170), true); danG[0].color = z0.color; danG[1].color = z1.color;
            Goljul("각자" + h.gaD, () => { KanD(0); KanD(1); Kan(z0.rectTransform, new Vector2(220, 430)); Kan(z1.rectTransform, new Vector2(220, 430)); }); go.dwiro = false; int d = go.Dol(Time.deltaTime), g = d >= 0 ? d % 2 : -1; if (Pad.Nulleot(Key.A)) g = 0; if (Pad.Nulleot(Key.D)) g = 1; if (!kk && Pad.Nulleot(Key.S)) g = 2; if (g >= 0 && g != na.pyeon) { Sori("shut", .35f, 1.1f); i.TteButak_(20, g); }
        }
        void KkeutT(Han h, Gi na) { Eopda(); if (wasD != 6) { Sfx.Ham("애들" + Random.Range(0, 2)); Sori("teok", .7f); beonT = .05f; foreach (var q in tok) q.kv += 4; } Je(PyI(h.n, na.pyeon)); }
    }
}
#endif
