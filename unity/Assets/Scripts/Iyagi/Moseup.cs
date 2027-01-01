using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 꾸미기. 얼굴(몸 열 가지), 머리 색, 윗옷 색이랑 무늬, 바지 색. 겉모습만 바뀌고 잘하고 못하는 건 똑같음(2027-01-01 사용자: "외형 커마, 옷 바지는 멀티용")
// 옷 자리 그림은 Resources/Ot/이름_M, 무늬는 이름_P(blender/ot_mask.py). 칠은 Cartoon.shader의 _Ot
// 내 몸은 뼈는 그대로 두고 살(메시)이랑 얼굴만 갈아 끼움. 그래서 놀이 자세가 하나도 안 바뀜
public class Moseup
{
    public static readonly string[] Mo = { "boy", "deok", "hyun", "eun", "bora", "dong", "soon", "min", "yun", "chul" }; static readonly float[] Meori = { .233f, .181f, .177f, .257f, .149f, .125f, .189f, .152f, .173f, .146f };      // 머리 그림의 평균 밝기
    public static readonly (string n, Color c)[] Saek = { ("하양", C(246, 242, 232)), ("까망", C(52, 48, 54)), ("빨강", C(206, 44, 44)), ("남색", C(42, 62, 120)), ("하늘", C(120, 176, 220)), ("노랑", C(244, 200, 64)), ("초록", C(58, 132, 78)), ("주황", C(238, 130, 46)), ("분홍", C(240, 150, 176)), ("회색", C(150, 148, 152)), ("보라", C(128, 96, 180)), ("밤색", C(122, 78, 50)) },
        Baji = { ("청바지", C(88, 124, 170)), ("남색", C(44, 58, 100)), ("까망", C(54, 50, 56)), ("베이지", C(206, 180, 136)), ("카키", C(112, 112, 74)), ("회색", C(146, 146, 150)), ("하양", C(238, 232, 220)), ("빨강", C(186, 48, 46)) },
        Meorisaek = { ("까망", C(46, 38, 42)), ("짙은 밤색", C(74, 48, 38)), ("밤색", C(116, 74, 48)), ("갈색 염색", C(160, 104, 58)), ("노란 염색", C(206, 158, 84)), ("빨간 염색", C(150, 54, 44)) };
    public static readonly string[] Munui = { "민무늬", "가로줄", "굵은 줄", "별" };
    static Color C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);
    public static readonly string[] Byeolmyeong = { "번개", "딱지왕", "왕눈이", "까불이", "뽀글이", "먹보", "장군", "호빵", "땅콩", "꺽다리", "까치", "방울이", "깜콩", "개구리", "멸치", "곰탱이", "참새", "떡볶이", "삐약이", "왕구슬" };
    public int by; public string Byeol => Byeolmyeong[Mathf.Clamp(by, 0, Byeolmyeong.Length - 1)]; public int mo, meori = -1, ot = -1, mu, muC = 1, baji = -1;      // -1이면 원래 그 애 것 그대로

    public static Moseup Nae { get { if (nae == null) { var s = Boot.Test ? "" : PlayerPrefs.GetString("모습", ""); if (s == "" && !Boot.Test || Boot.Test && amu) { nae = Amugeona(); if (!Boot.Test) nae.Jeojang(); } else nae = Ilgi(sihP != "" ? sihP : s); } return nae; } } static Moseup nae; public static bool amu; public static string sihP = "";      // 시험. 아무거나, 정해 주기
    public void Jeojang() { nae = this; PlayerPrefs.SetString("모습", ToString()); PlayerPrefs.Save(); }
    public override string ToString() => $"{mo},{meori},{ot},{mu},{muC},{baji},{by}";
    public static Moseup Ilgi(string s) { var m = new Moseup(); var a = (s ?? "").Split(','); if (a.Length < 6) return m; int N(int i, int lo, int hi) => int.TryParse(a[i], out int v) ? Mathf.Clamp(v, lo, hi) : lo; m.mo = N(0, 0, Mo.Length - 1); m.meori = N(1, -1, Meorisaek.Length - 1); m.ot = N(2, -1, Saek.Length - 1); m.mu = N(3, 0, Munui.Length - 1); m.muC = N(4, 0, Saek.Length - 1); m.baji = N(5, -1, Baji.Length - 1); if (a.Length > 6) m.by = N(6, 0, Byeolmyeong.Length - 1); return m; }
    public static Moseup Amugeona() => new Moseup { mo = Random.Range(0, Mo.Length), meori = Random.value < .5f ? -1 : Random.Range(0, Meorisaek.Length), ot = Random.Range(0, Saek.Length), mu = Random.Range(0, Munui.Length), muC = Random.Range(0, Saek.Length), baji = Random.Range(0, Baji.Length), by = Random.Range(0, Byeolmyeong.Length) };
    public string Model => Mo[mo];

    // ── 칠하기 ──
    static readonly Dictionary<string, Texture2D> geu = new Dictionary<string, Texture2D>(); static Texture2D Geu(string n) { if (!geu.TryGetValue(n, out var t) || !t) geu[n] = t = Resources.Load<Texture2D>("Ot/" + n); return t; }
    public void Chil(GameObject g)
    {
        var m = Geu(Model + "_M"); var p = Geu(Model + "_P"); foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { var l = r.sharedMaterials; for (int i = 0; i < l.Length; i++) { if (!l[i] || !l[i].HasProperty("_OtM")) continue; var q = l[i] = new Material(l[i]); q.SetTexture("_OtM", m ? m : Texture2D.blackTexture); q.SetTexture("_OtP", p ? p : Texture2D.blackTexture); q.SetColor("_OtA", A(ot, Saek)); q.SetColor("_OtB", new Color(Saek[muC].c.r, Saek[muC].c.g, Saek[muC].c.b, mu)); q.SetColor("_OtC", A(baji, Baji)); q.SetColor("_OtH", A(meori, Meorisaek)); q.SetFloat("_OtHb", Meori[mo]); } r.sharedMaterials = l; }
    }
    // 내 눈 시점에 나오는 큰 팔. 소매 빛깔만 윗옷을 따라감. 원래 옷이면 그 애 소매 빛깔
    static readonly Color[] Somae = { C(48, 84, 144), C(184, 37, 45), C(63, 127, 92), C(245, 201, 68), C(245, 238, 228), C(232, 118, 47), C(121, 192, 224), C(143, 199, 216), C(251, 243, 224), C(111, 173, 98) };
    public void Pal(Son s) { if (!s) return; var m = Geurim.Get("Ot/son_M"); if (!m) return; var c = ot < 0 ? Somae[mo] : Saek[ot].c; c.a = 1; foreach (var g in new[] { s.transform, s.Bichin }) if (g) foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { var l = r.sharedMaterials; for (int i = 0; i < l.Length; i++) if (l[i] && l[i].HasProperty("_OtM") && l[i].name.StartsWith("son")) { l[i] = new Material(l[i]); l[i].SetTexture("_OtM", m); l[i].SetTexture("_OtP", Texture2D.blackTexture); l[i].SetColor("_OtA", c); l[i].SetColor("_OtB", Color.clear); l[i].SetColor("_OtC", Color.clear); l[i].SetColor("_OtH", Color.clear); } r.sharedMaterials = l; } }
    static Color A(int i, (string n, Color c)[] l) { if (i < 0) return new Color(0, 0, 0, 0); var c = l[i].c; c.a = 1; return c; }

    // ── 내 몸에 입기 ── 뼈는 이름으로 이음. 없는 뼈(땋은 머리 같은 것)는 새로 달아 줌
    public void Ipgi(GameObject g)
    {
        var s = g.GetComponentInChildren<SkinnedMeshRenderer>(true); var pre = Resources.Load<GameObject>("Baeu/" + Model); if (!s || !pre) return; var o = pre.GetComponentInChildren<SkinnedMeshRenderer>(true); var ppyeo = new Dictionary<string, Transform>(); foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (!ppyeo.ContainsKey(t.name)) ppyeo[t.name] = t;
        Transform Ppyeo(Transform t) { if (!t) return null; if (ppyeo.TryGetValue(t.name, out var q)) return q; var up = Ppyeo(t.parent); if (!up) return s.rootBone; q = new GameObject(t.name).transform; q.SetParent(up, false); q.localPosition = t.localPosition; q.localRotation = t.localRotation; q.localScale = t.localScale; ppyeo[t.name] = q; return q; }
        if (s.sharedMesh != o.sharedMesh) { s.bones = System.Array.ConvertAll(o.bones, Ppyeo); s.sharedMesh = o.sharedMesh; var a = s.sharedMaterials; var b = o.sharedMaterials; var l = new Material[b.Length]; for (int i = 0; i < l.Length; i++) { l[i] = new Material(b[i]); var k = a[Mathf.Min(i, a.Length - 1)]; if (k) foreach (var c in new[] { "_LitTint", "_ShadeTint", "_FaceShade" }) if (l[i].HasProperty(c) && k.HasProperty(c)) l[i].SetColor(c, k.GetColor(c)); } s.sharedMaterials = l; }
        // 운동장 몸은 체육복이라 평소 옷 그림으로
        else { var a = s.sharedMaterials; var b = o.sharedMaterials; for (int i = 0; i < a.Length && i < b.Length; i++) if (a[i] && b[i] && a[i].HasProperty("_BaseMap") && a[i].GetTexture("_BaseMap") != b[i].GetTexture("_BaseMap")) { a[i] = new Material(a[i]); foreach (var c in new[] { "_BaseMap", "_ShadeMap" }) if (a[i].HasProperty(c)) a[i].SetTexture(c, b[i].GetTexture(c)); } s.sharedMaterials = a; }
        Chil(g); var f = g.GetComponent<FolkAnim>(); var ma = o.sharedMaterial; if (f) { f.Over(null); f.Mood((Texture2D)ma.GetTexture("_FaceMap"), (Texture2D)ma.GetTexture("_BlinkMap")); } var ac = g.GetComponent<Acting>(); var pa = pre.GetComponent<Acting>(); if (ac && pa && pa.faces != null && pa.faces.Length > 0) ac.faces = pa.faces; if (g.TryGetComponent<Otjarak>(out var oj)) oj.Dasi(); Ireum[g] = Model;
    }
    public static readonly Dictionary<GameObject, string> Ireum = new Dictionary<GameObject, string>(); public static string Ireum_(GameObject g) => Ireum.TryGetValue(g, out var s) ? s : g.name;      // 갈아입은 몸이 누구 얼굴인가
}

public partial class Iyagi
{
    // ── 꾸미는 화면 ── 놀이터 한쪽에 세워 놓고 고름. 고른 줄에서 누르면 다음 것, A D로 앞뒤
    public static bool kkumiS;      // 시험. 켜자마자 꾸미기
    bool kkumi; Vector3 kkumiAt = new Vector3(3.7f, 0, 3.1f);
    System.Collections.IEnumerator Kkumigi()
    {
        yield return ui.Dark(true, .25f); var m = Moseup.Ilgi(Moseup.Nae.ToString()); Baeu b = null; float yaw = 0; kkumi = true; if (!cheot) { while (dwiC) yield return null; } kkumiAt.y = Here_; void Seugi() { if (b) { Off(b); Destroy(b.gameObject); } b = Spawn(m.Model, "모습"); if (!b) return; b.Put(kkumiAt, yaw); m.Chil(b.gameObject); } Seugi(); StartCoroutine(ui.Dark(false, .4f)); int at = 0; float yv = 14;
        string S(int i, (string n, Color c)[] l) => i < 0 ? "원래대로" : l[i].n; while (true)
        {
            chaAt = at; chaD = 0; chaYeop = true; chaTo = _ => { if (!b) return; yaw += yv * Real.Dt; if (Pad.Ms != null && Pad.Ms.rightButton.isPressed) { yaw -= Pad.Ms.delta.ReadValue().x * .5f; } b.transform.rotation = Quaternion.Euler(0, 190 + 24 * Mathf.Sin(yaw * .05f) + (Pad.Ms != null && Pad.Ms.rightButton.isPressed ? yaw : 0), 0); };
            if (Boot.Test && !son) { StartCoroutine(After(1.5f, () => golla = 99)); }
            yield return Charim("꾸미기", "별명   " + m.Byeol, "얼굴   " + (m.mo + 1), "머리   " + S(m.meori, Moseup.Meorisaek), "윗옷   " + S(m.ot, Moseup.Saek), "무늬   " + Moseup.Munui[m.mu], "무늬 색   " + Moseup.Saek[m.muC].n, "바지   " + S(m.baji, Moseup.Baji), "아무거나", "이대로 하기"); chaYeop = false; chaTo = null; if (golla is 8 or -2) break; at = golla; int d = chaD == 0 ? 1 : chaD; int G(int v, int lo, int n) { v += d; return v >= n ? lo : v < lo ? n - 1 : v; }
            string mo0 = m.Model; switch (golla - 1) { case -1: m.by = G(m.by, 0, Moseup.Byeolmyeong.Length); break; case 0: m.mo = G(m.mo, 0, Moseup.Mo.Length); break; case 1: m.meori = G(m.meori, -1, Moseup.Meorisaek.Length); break; case 2: m.ot = G(m.ot, -1, Moseup.Saek.Length); break; case 3: m.mu = G(m.mu, 0, Moseup.Munui.Length); if (m.mu > 0 && m.ot < 0) m.ot = 0; break; case 4: m.muC = G(m.muC, 0, Moseup.Saek.Length); break; case 5: m.baji = G(m.baji, -1, Moseup.Baji.Length); break; case 6: { int b0 = m.by; m = Moseup.Amugeona(); m.by = b0; break; } }
            if (m.Model != mo0) Seugi(); else if (b) m.Chil(b.gameObject);
        }
        if (golla != -2) m.Jeojang(); yield return ui.Dark(true, .25f); if (b) { Off(b); Destroy(b.gameObject); } kkumi = false; chaAt = 0; yield return null; StartCoroutine(ui.Dark(false, .4f));
    }
}
