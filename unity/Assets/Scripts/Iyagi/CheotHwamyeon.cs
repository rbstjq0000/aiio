using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 첫 화면(2027-01-01 사용자: "메인화면 더 감성있게"). 해 질 녘 놀이터에서 애들이 놀고 있고, 가만두면 어두워지면서 아파트 창에 불이 하나씩 켜지고 애들이 한 명씩 집에 감. 다 가면 다시 저녁부터
// 차림표는 멀티플레이가 맨 앞. 놀이랑 장난감은 처음부터 다 열려 있음(NoriPan.cs). 파티는 PatiPan.cs
public partial class Iyagi
{
    // ── 고르기 ── 글이든 카드든 마우스를 올리거나 W A S D로 옮겨 다님
    public class Gorum
    {
        public class Kan { public RectTransform r; public Vector2 half; public bool on = true; public System.Action<bool, float> tto; }      // tto 골라졌나, 지난 시간
        public readonly List<Kan> k = new List<Kan>(); public int at; public System.Action<int> bakkwim; Vector2 was = new Vector2(-9, -9); float held = .2f, wait; readonly RectTransform root; public bool dwiro = true;
        public Gorum(RectTransform root) { this.root = root; Vector2 p = default; if (Pad.Ms != null) p = Pad.Ms.position.ReadValue(); was = p; }
        Vector2 P(int i) => root.InverseTransformPoint(k[i].r.position);
        void Ga(int i) { if (i == at || i < 0) return; at = i; bakkwim?.Invoke(i); }
        // 누른 것 번호. 아직이면 -1, 뒤로면 -2
        public int Dol(float dt)
        {
            wait += dt; int pick = -1; bool wi = false; var m = Pad.Ms;
            if (m != null) { var p = m.position.ReadValue(); bool umjik = (p - was).sqrMagnitude > 4; if (RectTransformUtility.ScreenPointToLocalPointInRectangle(root, p, null, out var l)) for (int i = 0; i < k.Count; i++) { if (!k[i].on || !k[i].r) continue; var d = l - P(i); if (Mathf.Abs(d.x) < k[i].half.x && Mathf.Abs(d.y) < k[i].half.y) { if (umjik) Ga(i); wi |= i == at; } } if (umjik) was = p; if (wait > .25f && wi && m.leftButton.wasPressedThisFrame) pick = at; }
            var v = Pad.Move; if (v.magnitude > .5f) { if (held <= 0) { Ga(Yeop(Mathf.Abs(v.x) > Mathf.Abs(v.y) ? new Vector2(Mathf.Sign(v.x), 0) : new Vector2(0, Mathf.Sign(v.y)))); held = .20f; } else held -= dt; } else held = 0;
            var kb = Pad.Kb; if (kb != null) { for (int i = 0; i < k.Count && i < 9; i++) if (k[i].on && kb[Key.Digit1 + i].wasPressedThisFrame) { Ga(i); pick = i; } if (wait > .25f && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) pick = at; } if (wait > .25f && Pad.Use) pick = at; if (Pad.Gm != null && Pad.Gm.buttonSouth.wasPressedThisFrame && wait > .25f) pick = at;
            for (int i = 0; i < k.Count; i++) k[i].tto?.Invoke(i == at, dt); if (pick < 0 && dwiro && wait > .15f && Pad.Back) return -2; return pick >= 0 && k[pick].on ? pick : -1;
        }
        // 그쪽으로 제일 가까운 칸
        int Yeop(Vector2 d) { int b = -1; float best = 1e9f; var o = P(at); for (int i = 0; i < k.Count; i++) { if (i == at || !k[i].on) continue; var q = P(i) - o; float al = Vector2.Dot(q, d), si = (q - d * al).magnitude; if (al < 8) continue; float s = al + si * 2.2f; if (s < best) { best = s; b = i; } } return b; }
    }

    // ── 글로 된 차림표 ── 왼쪽에 세로로. 고른 것만 밝고 밑에 크레파스 줄
    static readonly Color Bamsaek = new Color(.07f, .04f, .06f, 1), Heuin = new Color(1, .965f, .88f), Norang = new Color(1, .84f, .40f);
    class Cha { public RectTransform r; public TextMeshProUGUI w, g; public RectTransform jul; public bool on; public float seon, wide; }
    int golla; RectTransform chaR;
    (RectTransform r, TextMeshProUGUI w, TextMeshProUGUI g) Geul_(string s, Transform up, Vector2 at, float size, Color c, TextAlignmentOptions al = TextAlignmentOptions.Left)
    {
        var r = new GameObject(s, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(up, false); r.anchoredPosition = at; r.sizeDelta = Vector2.zero; TextMeshProUGUI W(Vector2 o, Color k) { var w = ui.Word(s, r, size, k, al); w.rectTransform.pivot = new Vector2(al == TextAlignmentOptions.Left ? 0 : .5f, .5f); w.rectTransform.sizeDelta = new Vector2(900, size * 1.5f); w.rectTransform.anchoredPosition = o; return w; }
        var g = W(new Vector2(2.5f, -3.5f), new Color(Bamsaek.r, Bamsaek.g, Bamsaek.b, .75f)); return (r, W(Vector2.zero, c), g);
    }
    // 아직 못 여는 것은 "글|까닭"
    public static float haruLen_ = 0;      // 동네 하루 길이(초). 0이면 안 끝남. 사용자가 길이 고르는 건 필요 없다고 해서 시험에서만 씀
    int chaAt, chaD; bool chaYeop; System.Action<float> chaTo;      // 꾸미기: 처음에 골라져 있을 줄, 옆으로 간 쪽, 옆 글쇠를 보나, 매 장 할 일
    IEnumerator Charim(string head, params string[] s)
    {
        if (chaR) Destroy(chaR.gameObject); chaR = new GameObject("차림표", typeof(RectTransform)).GetComponent<RectTransform>(); chaR.SetParent(ui.root, false); chaR.anchorMin = chaR.anchorMax = new Vector2(0, .5f); chaR.anchoredPosition = new Vector2(150, 0); var cg = chaR.gameObject.AddComponent<CanvasGroup>(); cg.alpha = 0; if (!chaYeop) { var gn = new GameObject("그늘").AddComponent<RawImage>(); gn.transform.SetParent(chaR, false); gn.texture = Geul.Geuneul; gn.raycastTarget = false; gn.color = new Color(1, 1, 1, .74f); var gr = gn.rectTransform; gr.pivot = new Vector2(0, .5f); gr.sizeDelta = new Vector2(980, 2400); gr.anchoredPosition = new Vector2(-150, 0); } float size = 54, gap = 86, top = (s.Length - 1) * gap / 2 - 70; var go = new Gorum(ui.root); var l = new List<Cha>();
        if (head != "") Geul_(head, chaR, new Vector2(0, top + 116), 34, new Color(1, .90f, .74f, .85f));
        for (int i = 0; i < s.Length; i++)
        {
            var q = s[i].Split('|'); var (r, w, g) = Geul_(q[0], chaR, new Vector2(0, top - i * gap), size, Heuin); float wide = w.GetPreferredValues(q[0]).x; var c = new Cha { r = r, w = w, g = g, on = q.Length < 2, wide = wide }; if (!c.on) { var n = Geul_(q[1], r, new Vector2(wide + 24, -4), 30, new Color(1, .90f, .74f, .7f)); }
            c.jul = ui.Pic("줄", null, r); c.jul.pivot = new Vector2(0, .5f); c.jul.anchoredPosition = new Vector2(-2, -size * .62f); c.jul.localRotation = Quaternion.Euler(0, 0, .7f); c.jul.GetComponent<Image>().color = Norang; c.jul.sizeDelta = new Vector2(0, 7); l.Add(c); var o = new Vector2(0, top - i * gap);
            go.k.Add(new Gorum.Kan { r = r, half = new Vector2(420, gap / 2 - 2), on = c.on, tto = (y, dt) => { c.seon = Mathf.MoveTowards(c.seon, y ? 1 : 0, dt * 7); float e = 1 - (1 - c.seon) * (1 - c.seon); r.anchoredPosition = o + Vector2.right * 20 * e; w.color = c.on ? Color.Lerp(new Color(Heuin.r, Heuin.g, Heuin.b, .86f), new Color(1, 1, .96f), e) : new Color(Heuin.r, Heuin.g, Heuin.b, .38f); w.fontStyle = y ? FontStyles.Bold : 0; c.jul.sizeDelta = new Vector2((wide + 6) * e, 7); } });
        }
        if (chaYeop) go.at = Mathf.Clamp(chaAt, 0, s.Length - 1); go.bakkwim = _ => Sfx.Play(ear, "fold", .22f, 1.35f); float t = 0; golla = -1; while (true) { float dt = Real.Dt; t += dt; if (golla == 99) { golla = 7; break; } cg.alpha = chaYeop ? 1 : Mathf.Clamp01(t * 4); Meomchum.maus = true; int p = go.Dol(dt); chaTo?.Invoke(dt); if (chaYeop && p == -1 && Pad.Kb != null) { bool wen = Pad.Kb.aKey.wasPressedThisFrame || Pad.Kb.leftArrowKey.wasPressedThisFrame, oreun = Pad.Kb.dKey.wasPressedThisFrame || Pad.Kb.rightArrowKey.wasPressedThisFrame; if ((wen || oreun) && go.at < s.Length - 1) { chaD = wen ? -1 : 1; golla = go.at; Sfx.Play(ear, "flap", .3f, 1.2f); break; } } if (p == -2) { golla = -2; break; } if (p >= 0) { golla = p; Sfx.Play(ear, "flap", .4f, 1.1f); break; } yield return null; }
        cg.alpha = 0; Destroy(chaR.gameObject); chaR = null; yield return null;
    }

    // ── 뒤에 깔리는 놀이터 ──
    bool cheot; public bool Cheot => cheot; Coroutine haeC; RectTransform gyeong; AudioSource bamS; readonly List<(Material m, float at)> chang = new List<(Material, float)>(); readonly HashSet<Baeu> ganda = new HashSet<Baeu>();
    bool dwiC; IEnumerator Dwipan()
    {
        dwiC = true;         IyNorae.Kkeum(); ui.DarkCut(true); black = true; game = false; free = false; var.Clear(); file = ""; NolTeo.gaman = false; yield return Go("Nol", .2f, -3.2f, 0); if (!boy) { dwiC = false; yield break; } cheot = true; Boot.Clean = IyUi.EolClean = true; Lock(); ui.Keys(); ui.TongShow(0, false); ui.Task(""); eye.Free(); boy.cam.enabled = false; Garim.kkeo = true; NolBul(); Moyeo(true); IyNorae.Teul("hammock", .85f);
        if (!bamS) { bamS = Src(); bamS.clip = Resources.Load<AudioClip>("jari/밤"); bamS.loop = true; bamS.volume = 0; if (bamS.clip) bamS.Play(); } haeC = StartCoroutine(Haejim()); yield return null; yield return null; black = false; StartCoroutine(ui.Dark(false, 1.6f)); dwiC = false;
    }
    void DwiKkeut() { if (!cheot) return; cheot = false; if (haeC != null) StopCoroutine(haeC); haeC = null; if (bamS) { Destroy(bamS); bamS = null; } Garim.kkeo = false; if (boy) boy.cam.enabled = true; Boot.Clean = IyUi.EolClean = false; ganda.Clear(); chang.Clear(); }
    // 애들 부르기. 지혜랑 보라는 그네부터
    void Moyeo(bool first)
    {
        foreach (var a in new[] { "지혜 4.5 4.0 180", "보라 6.3 4.0 180", "동수 1.6 -.6 20", "덕배 2.4 2.6 50", "현우 6.6 -1.2 200", "덕순 -1.2 -1.6 30" }) Come(a.Split(' ')); if (!first) { me.gameObject.SetActive(true); Enlist(me); me.Put(new Vector3(.2f, Here_, -3.2f), 0); } ganda.Clear();
        Do("놀아 지혜 그네 0 남"); Do("놀아 보라 그네 1 1 남"); foreach (var n in new[] { "동수", "덕배", "현우", "덕순", "나" }) { var b = Find(n); if (b) StartCoroutine(Nolja(b)); }
    }
    // 하나씩 집에. 놀던 데서 내려와서 남쪽 왼편 문으로 걸어 나감
    IEnumerator Jipe(Baeu b)
    {
        if (!b) yield break; if (b.Tago) yield return Naeryeo_(b); if (!b || !cheot) yield break; b.Go(new Vector3(-4.5f, Here_, -7.5f)); for (float t = 0; t < 26 && b && b.Going; t += Time.deltaTime) yield return null; if (!b || !cheot) yield break; b.Go(new Vector3(-9.5f, Here_, -9.4f)); for (float t = 0; t < 7 && b && b.Going; t += Time.deltaTime) yield return null; if (!b || !cheot) yield break; if (b == me) { All.Remove(b); b.gameObject.SetActive(false); } else Off(b);
    }
#if EOL
    IEnumerator Naeryeo_(Baeu b) => Naeryeowa(b, false, null, 0);
#else
    IEnumerator Naeryeo_(Baeu b) { yield break; }
#endif
    static readonly string[] Chalye = { "덕순", "현우", "보라", "동수", "지혜", "덕배", "나" };
    IEnumerator Haejim()
    {
        const float Gil_ = 150; int beon = 0; var cam = boy.cam.GetComponent<Camera>(); while (true)
        {
            for (float t = beon++ == 0 ? cheotT : 0; t < Gil_; t += Time.deltaTime * cheotV)
            {
                float k = Mathf.Lerp(.34f, .70f, Mathf.SmoothStep(0, 1, (t - 6) / 100)); Jeonyeok(k); foreach (var (m, a) in chang) if (m) { float o = Mathf.Clamp01((k - a) / .012f); m.SetColor("_BaseColor", new Color(1.12f, .74f, .30f) * o); } if (bamS) bamS.volume = .5f * Mathf.InverseLerp(.56f, .69f, k); for (int i = 0; i < Chalye.Length; i++) if (t > 62 + i * 9.5f) { var b = Find(Chalye[i]); if (b && ganda.Add(b)) StartCoroutine(Jipe(b)); }
                Hwamyeon(cam, t); yield return null;
            }
            yield return ui.Dark(true, 2.6f); foreach (var b in new List<Baeu>(All)) if (b && b != me) Off(b); yield return null; Jeonyeok(.3f); Moyeo(false); for (int i = 0; i < 3; i++) yield return null; Hwamyeon(cam, 0); StartCoroutine(ui.Dark(false, 1.8f));
        }
    }
    // 카메라. 아주 천천히 옆으로 흐름. 시험에서 -jeong "Iyagi.keotE=..."으로 바꿔 봄
    static float cheotT, cheotV = 1; static string keotE = "";      // 시험. 몇 초부터, 몇 배로, 카메라 자리
    void Hwamyeon(Camera c, float t)
    {
        if (kkumi) { var (o, l0, f0) = KkumiCam(); c.transform.SetPositionAndRotation(o, Quaternion.LookRotation(l0 - o)); c.fieldOfView = f0; return; }
        var a = keotE != "" ? System.Array.ConvertAll(keotE.Split('/'), F) : new[] { 7.05f, 1.15f, 2.15f, 4.45f, 2.6f, 9, 62 }; float u = Mathf.Sin(t * .035f); var p = new Vector3(a[0] - .30f * u, a[1] + .10f * u, a[2]); var to = new Vector3(a[3] - .12f * u, a[4], a[5]); c.transform.SetPositionAndRotation(p, Quaternion.LookRotation(to - p)); c.fieldOfView = a[6];
    }
    // 놀이터를 둘러싼 집들 창. 자리는 blender/danji.py, 세운 데는 BuildEol.Nori랑 같은 숫자. 묶음마다 켜지는 때가 달라서 하나씩 들어옴
    void NolBul()
    {
        chang.Clear(); const int N = 26; var v = new List<Vector3>[N]; var t = new List<int>[N]; for (int i = 0; i < N; i++) { v[i] = new List<Vector3>(); t[i] = new List<int>(); } var r = new System.Random(11);
        void Q(Vector3 o, float yaw, float x, float y, float z, float w, float h) { int g = r.Next(N), k = v[g].Count; var q = Quaternion.Euler(0, yaw, 0); foreach (var (a, b) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) v[g].Add(o + q * new Vector3(x + a * w / 2, y + b * h / 2, z)); t[g].AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3, k, k + 2, k + 1, k, k + 3, k + 2 }); }
        void Beran(Vector3 o, float yaw) { for (int i = 0; i < 4; i++) for (int f = 0; f < 5; f++) { float X = -18 + 9 * (i + .5f), m = i % 2 == 1 ? -1 : 1, z = .45f + f * 2.7f; if (r.NextDouble() < .55) Q(o, yaw, X - m * 1.35f, z + 1.78f, 1.092f, 5.0f, 1.42f); if (r.NextDouble() < .35) Q(o, yaw, X + m * 3.05f, z + 1.40f, .090f, 2.0f, 1.45f); } }
        var no = new Vector3(3, -.02f, 15.6f); foreach (float X in new[] { -9f, 9f }) for (int f = 0; f < 5; f++) { float z = .45f + f * 2.7f; foreach (int s in new[] { -1, 1 }) { if (r.NextDouble() < .5) Q(no, 180, X + s * 3.0f, z + 1.65f, .090f, 1.40f, .95f); if (r.NextDouble() < .5) Q(no, 180, X + s * 6.3f, z + 1.45f, .090f, 1.90f, 1.35f); } if (f < 4) Q(no, 180, X, z + 3.54f, .205f, 1.45f, 1.05f); }
        Beran(new Vector3(-15.1f, -.035f, -9), 90); Beran(new Vector3(5, -.02f, -23.2f), 0); Beran(new Vector3(-24, 0, 44), 180); Beran(new Vector3(26, 0, 48), 180);
        if (!nuk) Jeonyeok(.34f); foreach (var (x, z) in new[] { (7.2f, 10.7f), (-9.9f, -5.0f), (14.9f, -3.6f), (6, 14.0f) }) Deung1(new Vector3(x, 3.7f, z), z > 13 ? 4 : 12, 11, new Color(1, .78f, .48f));      // 울타리 밖 가로등
        var src = Resources.Load<Material>("Baeu/code"); for (int i = 0; i < N; i++) { if (v[i].Count == 0) continue; var m = new Material(src); m.SetColor("_BaseColor", Color.black); chang.Add((m, Mathf.Lerp(.47f, .695f, (i + .5f) / N))); var g = new Mesh { name = "켜진 창" }; g.SetVertices(v[i]); g.SetTriangles(t[i], 0); g.RecalculateBounds(); var o = Ob("켜진 창", g, m, Vector3.zero, Quaternion.identity, Vector3.one, null); left.Add(((Component)o).gameObject); }
    }

    // ── 첫 화면 ──
    RawImage geuneul;
    void Geuneul(bool on) { if (geuneul) Destroy(geuneul.gameObject); geuneul = null; if (!on) return; var t = new Texture2D(64, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int i = 0; i < 64; i++) { float u = i / 63f; t.SetPixel(i, 0, new Color(.06f, .035f, .06f, .62f * (1 - u) * (1 - u))); } t.Apply(); geuneul = Raw_("그늘", t, ui.root, Vector2.zero, Vector2.zero); var r = geuneul.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(.62f, 1); r.offsetMin = r.offsetMax = Vector2.zero; }
    IEnumerator Cover()
    {
        while (true)
        {
            pyoji = true; Meomchum.maus = true; if (!cheot && !dwiC) StartCoroutine(Dwipan()); Geuneul(true); if (kkumiS) { while (!cheot) yield return null; yield return new WaitForSeconds(1); kkumiS = false; yield return Kkumigi(); continue; }
            yield return Charim("", "멀티플레이", "꾸미기", "놀이 모음", "싱글플레이", "도감", "설정", "만든 사람들", "나가기"); int q = golla; if (q == -2) continue; if (q == 1) { Geuneul(false); yield return Kkumigi(); continue; } if (q > 1) q--; if (q == 1) { yield return NoriPan_(); continue; } if (q > 1) q--;
            if (q == 5) { Application.Quit(); yield break; } if (q is 2 or 3) { Meomchum.Show(q == 2 ? "도감" : "설정"); yield return null; while (Meomchum.On) yield return null; continue; } if (q == 4) { yield return Mandeun(); continue; }
            if (q == 0)
            {
                yield return Charim("멀티플레이", "동네", "파티", "친구 초대|준비 중", "뒤로"); if (golla is 3 or -2) continue; if (golla == 0) { if (KkumiAnhaebom) { Geuneul(false); yield return Kkumigi(); } yield return DongneGo(); continue; }
                yield return Charim("파티", "세 판", "다섯 판", "여덟 판", "뒤로"); if (golla is 3 or -2) continue; yield return Pati(new[] { 3, 5, 8 }[golla]); continue;
            }
            if (q == 1)
            {
                var l = new List<string>(); if (Saved) l.Add("이어하기"); l.Add("새로 시작"); if (Jeojang.Isseum) l.Add("불러오기"); l.Add("날 고르기"); l.Add("뒤로"); yield return Charim("싱글플레이", l.ToArray()); if (golla < 0 || golla == l.Count - 1) continue; var w = l[golla]; string from = "01", set = "";
                if (w == "불러오기") { Meomchum.Show(w); yield return null; while (Meomchum.On) yield return null; continue; }
                if (w == "날 고르기")
                {
                    var d = Nal_(); l.Clear(); foreach (var x in d) { var m = x.day.Split(' ')[0]; if (!l.Contains(m)) l.Add(m); } l.Add("뒤로"); yield return Charim(w, l.ToArray()); if (golla < 0 || golla >= l.Count - 1) continue;
                    var dal = l[golla] + " "; d = d.FindAll(x => x.day.StartsWith(dal)); l = d.ConvertAll(x => x.day); l.Add("뒤로"); yield return Gol(l.ToArray()); if (ui.picked >= d.Count) continue; from = d[ui.picked].f; set = d[ui.picked].set;
                }
                if (w != "이어하기" && Saved) { yield return Charim("하던 데는 지워짐", "그만두기", "새로 시작"); if (golla != 1) continue; }
                Sfx.Play(ear, "flap", .5f, .8f); Geuneul(false); yield return DwiNaga(); pyoji = false; Meomchum.maus = false; if (w == "이어하기") { var (f, a) = Restore(); yield return Run(f, a); } else { var.Clear(); foreach (var x in set.Split(';')) { int i = x.IndexOf('='); if (i > 0) var[x.Substring(0, i)] = x.Substring(i + 1); } Purse.Biugi(); Purse.Money(200 - Purse.Won); yield return Run(from, ""); } yield break;
            }
        }
    }
    // 곡이랑 소리, 동작, 글꼴을 만든 사람들. 글은 Resources/Malssi/만든사람들.txt
    IEnumerator Mandeun()
    {
        var t = Resources.Load<TextAsset>("Malssi/만든사람들"); var g = new GameObject("만든 사람들", typeof(RectTransform)).AddComponent<CanvasGroup>(); g.transform.SetParent(ui.root, false); var d = ui.Pic("어둠", null, g.transform); d.GetComponent<Image>().color = new Color(.05f, .03f, .05f, .78f); IyUi.Fill((RectTransform)g.transform); IyUi.Fill(d); g.alpha = 0; var r = new GameObject("글", typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(g.transform, false); float y = 0; foreach (var q in (t ? t.text : "").Replace("\r", "").Split('\n')) { if (q.StartsWith("#")) continue; if (q == "") { y -= 34; continue; } bool h = q[0] == '='; var (_, w, _) = Geul_(h ? q.Substring(1).Trim() : q, r, new Vector2(0, y), h ? 34 : 38, h ? Norang : Heuin, TextAlignmentOptions.Center); y -= h ? 56 : 58; }
        float top = -y; yield return null; for (float s = 0; ; s += Real.Dt) { Meomchum.maus = true; g.alpha = Mathf.Clamp01(s * 3); r.anchoredPosition = new Vector2(0, -560 + s * 74); if (s > .3f && (Pad.Click || Pad.Use || Pad.Back) || s * 74 > top + 1160) break; yield return null; } Destroy(g.gameObject); yield return null;
    }
}
