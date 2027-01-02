using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// 놀이 고르기. 만든 놀이랑 기계, 장난감이 처음부터 다 열려 있음(2027-01-01 사용자: 멀티에서 모든 게임이랑 장난감을 다 해 보기)
// 운동회랑 거리응원은 멀티에서 뺌(2027-01-01 사용자). 이야기에서만 씀
// 새 놀이를 만들면 Noli_ 표에 한 줄, 카드 그림은 Resources/Pati/<그림>.jpg(360x240)
public partial class Iyagi
{
    // jong 1 혼자, 2 둘이, 4 여럿. ka는 하는 법 표(하는법.txt) 이름. 비우면 클래스 이름
    public class Nori1 { public string jang, name, img, cls, sc, ka; public int jong, mul = -1; public bool pati; }
    static List<Nori1> noriDa; static List<Nori1> NoriDa
    {
        get
        {
            if (noriDa != null) return noriDa; noriDa = new List<Nori1>(); void N(string jang, string sc, int jong, string cls, string img, string name, bool pati = true, string ka = "") => noriDa.Add(new Nori1 { jang = jang, sc = sc, jong = jong, cls = cls, img = img, name = name, pati = pati, ka = ka == "" ? cls : ka });
            const string A = "놀이터", C = "교실", D = "문방구랑 상가", F = "오락실", G = "장난감";
            N(A, "Nol", 4, "EolPan", "eoreum", "얼음땡", false); N(A, "Nol", 4, "Mugunghwa", "mugung", "무궁화 꽃이 피었습니다"); N(A, "Nol", 4, "Gyeong", "gyeong", "경찰과 도둑"); N(A, "Nol", 4, "Pigu", "pigu", "피구"); N(A, "Nol", 4, "Multong", "multong", "물총 싸움"); N(A, "Nol", 4, "Jiok", "jiok", "지옥탈출"); N(A, "Nol", 4, "Kkok", "jeong", "꼭대기 대장"); N(A, "Danji", 4, "Gun", "gun", "군대놀이", false); N(A, "Nol", 4, "Sugeon", "sugeon", "수건돌리기"); N(A, "Nol", 4, "Malttuk", "malttuk", "말뚝박기"); N(A, "Nol", 4, "Jul", "jul", "긴 줄넘기"); N(A, "Nol", 4, "Ojing", "ojing", "오징어 놀이"); N(A, "Nol", 4, "Kkeut", "kkeut", "세 글자 끝말잇기");
            N(A, "Nol", 4, "Dak", "dak", "닭싸움"); N(A, "Nol", 2, "Cha", "cha", "승부차기"); N(A, "Nol", 4, "Myeong", "myeong", "명장면 따라 하기"); N(A, "Nol", 2, "Bi", "bi", "종이비행기"); N(A, "Nol", 2, "Yoyo", "yoyo", "요요"); N(A, "Nol", 2, "Morae", "morae", "모래 뺏기");
            N(C, "Gyo", 2, "Hak", "hak", "학종이 따먹기"); N(C, "Gyo", 2, "Jiu", "jiu", "지우개 따먹기"); N(C, "Gyo", 2, "Gong", "gonggi", "공기놀이"); N(C, "Gyo", 2, "Kkeun", "kkeun", "끈끈이 손"); N(C, "Gyo", 2, "Kadeu", "kadeu", "카드 대결"); N(C, "Gyo", 2, "Omok", "omok", "공책 오목"); N(C, "Gyo", 2, "Chuk", "chuk", "손가락 축구"); N(C, "Gyo", 2, "Ssal", "ssal", "쌀보리"); N(C, "Gyo", 2, "Milchi", "milchi", "손바닥 밀치기"); N(C, "Gyo", 2, "Uteum", "uteum", "웃음 참기"); N(C, "Gyo", 1, "Gongchaek", "gongchaek", "공책 RPG", false);
            N(D, "Super", 2, "Ddak", "ddak", "딱지치기", true, "딱지"); N(D, "Mun", 2, "Gomu", "gomu", "고무 딱지", true, "고무 딱지"); N(D, "Mun", 2, "Paeng", "paeng", "팽이 싸움"); N(D, "Mun", 2, "Mini", "mini", "미니카 경주"); N(D, "Super", 2, "Alkka", "alkka", "알까기"); N(D, "Mun", 2, "Dalgo", "dalgona", "달고나 떼기"); N(D, "Mun", 1, "Muk", "muk", "묵찌빠 기계", false); N(D, "Mun", 1, "Ppop", "ppop", "뽑기 기계", false, "뽑기"); N(D, "Super", 1, "Dolju", "dolju", "주먹 기계", false); N(D, "Super", 4, "EolSul", "eolsul", "술래잡기"); N(D, "Super", 4, "EolGyeong", "eolgyeong", "경찰과 도둑"); N(D, "Super", 4, "EolGeori", "eolgeori", "얼음땡", false);
            N(F, "Oh", 1, "별똥대", "byeol", "별똥대", false, "PanByeol"); N(F, "Oh", 1, "주먹", "jumeok", "무쇠주먹", false, "PanJu"); N(F, "Oh", 1, "방울", "bangul", "통통방울", false, "PanBang"); N(F, "Oh", 1, "질주", "jilju", "번개질주", false, "PanCha"); N(F, "Oh", 1, "Dudeoji", "dudeoji", "두더지 잡기", false); N(F, "Oh", 1, "Balpan", "balpan", "콩콩 스텝", false); N(F, "Oh", 1, "Noraebang", "norae", "노래방", false); N(F, "Oh", 1, "Inhyung", "inhyung", "인형 뽑기", false); N(F, "Jip", 1, "Geim", "geim", "집 게임기", false);
            N(G, "Dan", 1, "Bangbang", "bangbang", "방방", false); N(G, "Dan", 1, "Kikbo", "kikbo", "킥보드", false); N(G, "Dan", 1, "Inra", "inra", "인라인", false); N(G, "Jip", 1, "Deung", "deung", "아빠 등 밟기", false, "등");
            var l = new List<int> { 20, 11, 12, 21 }; l.AddRange(global::Jangnan.Sae_); foreach (int k in l) noriDa.Add(new Nori1 { jang = G, name = Purse.Names[k], img = "", cls = "", sc = "Nol", ka = Purse.Names[k], jong = 1, mul = k });
            // 기계나 놀이가 아니어도 만지고 노는 것들. 하나씩 따로 켜 볼 수 있게
            const string H = "우리 집", I = "PC방", J = "군것질"; void K(string jang, string sc, string cls, string name) => noriDa.Add(new Nori1 { jang = jang, sc = sc, jong = 1, cls = cls, img = "g_" + cls.ToLower(), name = name, ka = cls });
            K(F, "Oh", "Seutiker", "스티커 사진"); K(F, "Oh", "Japanki", "자판기"); K(F, "Super", "Cabinet", "방구차 대작전"); K(D, "Mun", "Mokma", "백 원 말타기"); K(D, "Mun", "Ppopgi", "종이 뽑기판"); K(C, "Gyo", "Punggeum", "풍금"); K(C, "Gyo", "Seonsaeng", "선생님 컴퓨터"); K(G, "Dan", "Gyedan", "용수철 계단"); K(G, "Dan", "Sodok", "소독차"); K(G, "Dan", "Jeonhwa", "공중전화");
            K(H, "Jip", "Heun", "흰머리 뽑기"); K(H, "Jip", "Jorip", "로보 조립"); K(H, "Jip", "Dungji", "병아리"); K(H, "Jip", "Byeol", "야광별 붙이기"); K(H, "Jip", "Ibul", "이불 집"); K(H, "Jip", "Nok", "라디오 녹음"); K(H, "Jip", "Jangrong", "장롱 스티커"); K(H, "Jip", "Seorap", "책상 서랍"); K(I, "Pc", "Mausu", "마우스 닦기"); K(I, "Pc", "Keomna", "컵라면");
            noriDa.Add(new Nori1 { jang = G, name = Purse.Names[46], img = "", cls = "Rc", sc = "Un", ka = Purse.Names[46], jong = 1, mul = 46 });
            noriDa.Add(new Nori1 { jang = G, name = Purse.Names[47], img = "", cls = "", sc = "Nol", ka = Purse.Names[47], jong = 1, mul = 47 });
            foreach (int k in new[] { DeulMo.Chong, DeulMo.Kal, DeulMo.Bi }) noriDa.Add(new Nori1 { jang = G, name = Purse.Names[k], img = "", cls = "Deul", sc = "Un", ka = Purse.Names[k], jong = 1, mul = k });
            foreach (int k in new[] { 22, 13, 27, 28, 41, 42, 43 }) noriDa.Add(new Nori1 { jang = G, name = Purse.Names[k], img = "", cls = "Meok", sc = "Mun", ka = "", jong = 1, mul = k }); foreach (int k in new[] { 0, 1, 2, 3, 4, 5, 6, 7, 14, 15, 16, 17, 18, 19, 44, 45 }) noriDa.Add(new Nori1 { jang = J, name = Purse.Names[k], img = "", cls = "Meok", sc = "Mun", ka = "", jong = 1, mul = k });
            return noriDa;
        }
    }

    static void Geori_()
    {
#if EOL
        if (Application.CanStreamedLevelBeLoaded("Sangga")) { EolPan.goteo = "거리"; EolPan.jangmyeon = "Sangga"; }      // 잡기 놀이 셋은 문방구랑 상가를 이은 거리에서
#endif
    }

    // ── 한 판 ── 장면을 열고 놀고 까맣게. 이긴 것은 변수 이김, 비김, 등수
    static int geonneo;      // 시험. 놀이는 건너뛰고 점수판이랑 시상만
    IEnumerator Hanpan(Nori1 x, string foe = "")
    {
        if (x.jong == 4) foe = ""; ui.DarkCut(true); black = true; Set("이김", 0); Set("비김", 0); Set("등수", 0); IyNorae.Kkeum(); Meomchum.maus = false;
#if MAKCHA_TEST
        if (geonneo > 0) { Set("이김", Random.Range(0, 2)); if (x.sc == "Un") Set("등수", Random.Range(1, 5)); yield break; }
#endif
        global::Gongchaek.da = x.cls == "Gongchaek" && !pati;      // 파티 말고는 레벨이랑 상점까지 있는 긴 판
        if (x.cls == "Meok") yield return MeokN(x); else if (x.cls == "Heun") { yield return Go("Jip", -1.55f, -1.15f, 40); Jeonyeok(.9f); Come(new[] { "엄마", "0", "0", "90" }); yield return null; HeunJunbi(); yield return null; StartCoroutine(HeunBalge()); yield return Huinmeori(); }
        else if (x.cls == "Gun")
        {
#if EOL
            yield return GunN();
#else
            yield break;
#endif
        }
        else if (x.cls == "Rc")
        {
#if EOL
            yield return RcN();
#else
            yield break;
#endif
        }
        else if (x.cls == "Deul")
        {
#if EOL
            yield return DeulN(x.mul);
#else
            yield break;
#endif
        }
        else if (x.mul >= 0) { global::Jangnan.only = x.mul; yield return JangN(); global::Jangnan.only = -1; }
        else if (x.cls == "EolPan") { yield return Eol_("놀이터"); Set("이김", N("덕배술래")); }
        else if (x.cls is "EolSul" or "EolGyeong" or "EolGeori") { Geori_(); yield return Japgi_(x.cls == "EolSul" ? "술래잡기" : x.cls == "EolGyeong" ? "경도" : ""); if (x.cls == "EolGyeong") Set("등수", 0); }
        else if (x.cls == "Kkok")
        {
#if EOL
            EolPan.goteo = "놀이터"; EolPan.jangmyeon = "Nol"; yield return Japgi_("정글짐");
#else
            yield break;
#endif
        }
        else if (x.cls == "Ddak") { yield return Go("Super", -2.6f, 3.7f, 150); if (foe != "" && foe != "덕배") Come(new[] { foe, "-1.4", "3.4", "210" }); yield return Ddakji(foe == "" ? "덕배" : foe); }
        else if (x.cls == "Gomu") { yield return Go("Mun", 0, 2, 180); var d = Nol<Ddak>(q => q.rubber); if (d) { int a = Random.Range(0, 4), b = (a + Random.Range(1, 4)) % 4; int P(int i) => i < 2 ? i + 6 : i + 7; int hu = Random.Range(0, 7); Card C(int i, int h) => new Card(P(i % 4), 0) { hue = h % 7 }; d.mine_ = C(a, hu); d.his_ = C(b, hu + 1); /* 석 장씩. 여섯 장이 모양이나 빛깔이 다 다르게 */ d.mineD = new[] { C(a, hu), C(a + 1, hu + 2), C(a + 2, hu + 4) }; d.hisD = new[] { C(b, hu + 1), C(b + 1, hu + 3), C(b + 2, hu + 5) }; } yield return Nol_(d, foe == "" ? "덕배" : foe); }
        else if (x.cls == "Jiu") yield return JiuN(foe); else if (x.cls == "Ppop") yield return PpopN(); else if (x.cls == "Deung") yield return DeungN();
        else if (x.sc == "Un") yield return Undong_(x.cls);
        else if (x.jong == 1 && x.cls is not ("Gongchaek" or "Muk")) yield return Gigye(x);
        else { NolTeo.gaman = x.sc == "Nol"; yield return AmuN(x.sc, x.cls, foe == "덕배" ? "" : foe); NolTeo.gaman = false; }
        if (!ui.Black) yield return Fade(true, .3f); black = true; Undong.series = global::Gongchaek.da = false;
    }
    IEnumerator HeunBalge() { while (!me || !me.frozen) yield return null; yield return null; ui.Wipe(); black = false; yield return ui.Dark(false, .3f); }
    // 주머니에서 꺼내는 것. 문방구 앞에서 꺼내 먹거나 갖고 놂
    IEnumerator MeokN(Nori1 x)
    {
        yield return Go("Mun", 1.4f, 3.2f, 180); Free(); if (Purse.Have(x.mul) == 0) Purse.Give(x.mul, 1); yield return null; ui.Wipe(); black = false; StartCoroutine(ui.Dark(false, .3f)); Meok.robot = bot; Pocket.next = x.mul; for (float t = 0; t < 2 && !Meok.one.Busy; t += Time.deltaTime) yield return null; while (boy && Meok.one && Meok.one.Busy) yield return null; yield return new WaitForSeconds(.5f); Meok.robot = false; Lock();
    }
    // 기계나 탈것. 그 앞에 세워 놓고 바로 시작
    IEnumerator Gigye(Nori1 x)
    {
        if (x.cls == "Jorip") for (int i = 0; i < 4; i++) { if (Purse.Have(23 + i) == 0) Purse.Give(23 + i, 1); } if (x.cls == "Dungji") { Purse.Chick(Random.Range(0, 5)); Dungji.Nol(Random.Range(0, 8)); } if (x.cls == "Jangrong") for (int i = 0; i < 12; i++) Purse.stick[i] = Mathf.Max(Purse.stick[i], Random.Range(0, 3));
        yield return Go(x.sc, 0, 0, 0); foreach (var (q, o) in born) if (q && !q.gameObject.activeSelf && q.name is "hyun" or "eun" or "bora" or "dong" or "deok" or "soon") { q.SetPositionAndRotation(o.Item1, o.Item2); q.gameObject.SetActive(true); }      // 거기서 노는 애들. 인라인은 지혜, 방방은 현우
        Thing d = null; foreach (var q in FindObjectsByType<Thing>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) if (q is Orak o ? o.kind == x.cls && !o.player : q.GetType().Name == x.cls && !(q is Jeonhwa { home: true })) { d = q; break; }
        if (!d) { Note("기계 없음 " + x.name); yield break; } var m = d.Mark; float best = 1e9f; var at = me.transform.position; for (float a = -1.6f; a <= 1.61f; a += .16f) for (float b = -1.6f; b <= 1.61f; b += .16f) { var p = new Vector3(m.x + a, Here_, m.z + b); if (!Gil.Open(p)) continue; float f = d.Far(p); if (f < best) { best = f; at = p; } }
        var to = m - at; me.Put(at, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); boy.cam.yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; boy.cam.Jump(); yield return null; yield return null; ui.Wipe(); black = false; StartCoroutine(ui.Dark(false, .35f)); Meok.robot = bot; yield return Run_(d); Meok.robot = false;
    }

    // 파티나 놀이 고르기를 하는 동안은 용돈이랑 물건을 따로 씀. 끝나면 싱글 것 그대로 돌아옴
    static string meokMul; static int meokDon; static bool meokMemo;
    static void Ttaro(bool on)
    {
        if (on == (meokMul != null)) return; if (on) { meokMul = Purse.Mukgi(); meokDon = Purse.Won; meokMemo = Purse.memo; Purse.memo = true; Purse.Biugi(); Purse.Money(1000 - Purse.Won); } else { Purse.Pulgi(meokMul); Purse.Money(meokDon - Purse.Won); Purse.memo = meokMemo; meokMul = null; }
    }
    // 이야기를 새로 켤 때(멈춤 창의 "첫 화면", 불러오기). 하다 만 것 치우기
    public static void CheotKkeum() {
#if EOL
        DnKkeum(); EolPan.NoriKkeum();
#endif
        Ttaro(false); NolTeo.gaman = Undong.series = global::Gongchaek.da = false; Sonnim.mom = null; Meomchum.maus = false; Garim.kkeo = false; Meok.robot = false; global::Jangnan.only = -1; }

    // ── 카드 ──
    static Texture2D Kageu(Nori1 x) => x.img == "" ? null : Resources.Load<Texture2D>("Pati/" + x.img); readonly List<RenderTexture> kaRt = new List<RenderTexture>();
    static readonly Color Jongi = new Color32(252, 247, 236, 255), Meok_ = new Color32(56, 42, 40, 255);
    // 사진 한 장. 하얀 종이 테두리에 이름
    RectTransform Kadeu1(Nori1 x, Transform up, Vector2 at, float k, float gi, out TextMeshProUGUI w)
    {
        var r = new GameObject(x.name, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(up, false); r.anchoredPosition = at; r.localRotation = Quaternion.Euler(0, 0, gi); r.localScale = Vector3.one * k; RectTransform P(string n, Color c, Vector2 a, Vector2 s) { var q = ui.Pic(n, null, r); q.GetComponent<Image>().color = c; q.anchoredPosition = a; q.sizeDelta = s; return q; }
        P("그림자", new Color(0, 0, 0, .28f), new Vector2(4, -8), new Vector2(250, 206)); P("종이", Jongi, Vector2.zero, new Vector2(250, 206)); var t = (Texture)Kageu(x);
        if (x.mul >= 0) { P("바탕", new Color32(236, 226, 204, 255), new Vector2(0, 17), new Vector2(234, 156)); var rt = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; kaRt.Add(rt); var m = DogamMul.Of(x.name); m.Jjik(rt, m.yaw0, m.pit0, true); Raw_("그림", rt, r, new Vector2(0, 17), new Vector2(150, 150)).material = Seutikeo; }
        else if (t) Raw_("그림", t, r, new Vector2(0, 17), new Vector2(234, 156)); else P("바탕", new Color32(196, 184, 160, 255), new Vector2(0, 17), new Vector2(234, 156));
        w = ui.Word(x.name, r, 25, Meok_); w.rectTransform.sizeDelta = new Vector2(236, 40); w.rectTransform.anchoredPosition = new Vector2(0, -82); w.enableAutoSizing = true; w.fontSizeMin = 15; w.fontSizeMax = 25; if (!pati && PlayerPrefs.GetInt("해봄." + x.jang + x.name, 0) > 0) { var dj = Raw_("해 봄", Resources.Load<Texture2D>("Dogam/도장"), r, new Vector2(92, 66), new Vector2(66, 66)); dj.transform.localRotation = Quaternion.Euler(0, 0, 11); } return r;
    }
    static Material seutikeo; static Material Seutikeo => seutikeo ? seutikeo : seutikeo = new Material(Resources.Load<Shader>("Dogam/Seutikeo"));
    void KaChiwo() { foreach (var q in kaRt) { q.Release(); Destroy(q); } kaRt.Clear(); }

    static int kaJang, kaAt;      // 마지막에 보던 장이랑 카드
    Nori1 golNori; readonly List<string> jangDa = new List<string>();
    IEnumerator KadeuPan()
    {
        golNori = null; jangDa.Clear(); foreach (var x in NoriDa) if (!jangDa.Contains(x.jang)) jangDa.Add(x.jang); var pan = new GameObject("놀이 고르기", typeof(RectTransform)); var cg = pan.AddComponent<CanvasGroup>(); pan.transform.SetParent(ui.root, false); IyUi.Fill((RectTransform)pan.transform); var d = ui.Pic("어둠", null, pan.transform); d.GetComponent<Image>().color = new Color(.05f, .03f, .06f, .66f); IyUi.Fill(d); float t = 0; bool dasi = true;
        while (dasi)
        {
            dasi = false; var r = new GameObject("장", typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(pan.transform, false); var go = new Gorum(ui.root); var l = NoriDa.FindAll(x => x.jang == jangDa[kaJang]); int T = jangDa.Count; float tx = -880; Meomchum.maus = true;
            for (int i = 0; i < T; i++) { int n = i; var (q, w, g) = Geul_(jangDa[i], r, new Vector2(tx, 456), 37, Heuin); float wide = w.GetPreferredValues(jangDa[i]).x; bool na = i == kaJang; if (na) { var j = ui.Pic("줄", null, q); j.GetComponent<Image>().color = Norang; j.pivot = new Vector2(0, .5f); j.anchoredPosition = new Vector2(-2, -27); j.sizeDelta = new Vector2(wide + 6, 6); } var box = new GameObject("칸", typeof(RectTransform)).GetComponent<RectTransform>(); box.SetParent(q, false); box.anchoredPosition = new Vector2(wide / 2, 0); go.k.Add(new Gorum.Kan { r = box, half = new Vector2(wide / 2 + 18, 34), tto = (y, dt) => w.color = na ? new Color(1, 1, .96f) : y ? Norang : new Color(Heuin.r, Heuin.g, Heuin.b, .62f) }); tx += wide + 50; }
            const int Yeol = 6; int jul = (l.Count - 1) / Yeol + 1; float gx = 278, gy = 236, top = jul == 1 ? 120 : jul == 2 ? 200 : 278; for (int i = 0; i < l.Count; i++) { float gi = Mathf.Sin(i * 12.9f + kaJang) * 1.7f; var c = Kadeu1(l[i], r, new Vector2((i % Yeol - (Yeol - 1) / 2f) * gx, top - i / Yeol * gy), 1, gi, out var w); float s = 0; go.k.Add(new Gorum.Kan { r = c, half = new Vector2(130, 110), tto = (y, dt) => { float to = y ? 1 : 0; s = Mathf.Lerp(s, to, 1 - Mathf.Exp(-dt * 16)); c.localScale = Vector3.one * (1 + .11f * s); c.localRotation = Quaternion.Euler(0, 0, gi * (1 - s) + (y ? Mathf.Sin(Real.Now * 5) * .5f : 0)); if (y && c.GetSiblingIndex() != r.childCount - 1) c.SetAsLastSibling(); } }); }
            var (_, a1, a2) = Geul_("", r, new Vector2(-780, -470), 34, Heuin); var (_, b1, b2) = Geul_("", r, new Vector2(780, -470), 30, new Color(1, .90f, .74f, .8f)); b1.alignment = b2.alignment = TextAlignmentOptions.Right; b1.rectTransform.pivot = b2.rectTransform.pivot = new Vector2(1, .5f);
            void Geul(int i) { string s = ""; if (i >= T) { var x = l[i - T]; var p = Sibeom.Pyo(x.ka); if (p != null) s = p[0] + "  " + p[1]; b1.text = b2.text = x.jong == 1 ? "혼자" : x.jong == 2 ? "둘이" : "여럿이"; } else b1.text = b2.text = ""; a1.text = a2.text = s; }
            go.at = Mathf.Clamp(T + kaAt, T, T + l.Count - 1); Geul(go.at); go.bakkwim = i => { if (i >= T) kaAt = i - T; Geul(i); Sfx.Play(ear, "fold", .22f, 1.35f); };
            while (true)
            {
                float dt = Real.Dt; t += dt; cg.alpha = Mathf.Clamp01(t * 4); int p = go.Dol(dt), jang = -1; var kb = Pad.Kb; if (kb != null) { if (kb.qKey.wasPressedThisFrame) jang = (kaJang + T - 1) % T; if (kb.tabKey.wasPressedThisFrame) jang = (kaJang + 1) % T; } if (Mathf.Abs(Pad.Wheel) > .1f) jang = (kaJang + (Pad.Wheel < 0 ? 1 : T - 1)) % T; if (p >= 0 && p < T) jang = p;
                if (jang >= 0 && jang != kaJang) { kaJang = jang; kaAt = 0; dasi = true; Sfx.Play(ear, "flap", .35f, 1.2f); break; } if (p == -2) break; if (p >= T) { golNori = l[p - T]; Sfx.Play(ear, "flap", .5f, .95f); break; } yield return null;
            }
            Destroy(r.gameObject); KaChiwo(); if (dasi) yield return null;
        }
        Destroy(pan); yield return null;
    }
    IEnumerator NoriPan_()
    {
        while (true)
        {
            Geuneul(false); yield return KadeuPan(); if (golNori == null) yield break; var x = golNori; yield return DwiNaga(); Ttaro(true);
            while (true) { pyoji = false; Purse.Money(5000 - Purse.Won); yield return Hanpan(x); Lock(); pyoji = true; if (!bot) { PlayerPrefs.SetInt("해봄." + x.jang + x.name, 1); PlayerPrefs.Save(); } yield return Charim(x.name, "또 하기", "다음 놀이", "목록", "첫 화면"); if (golla == 1) { int i = NoriDa.IndexOf(x) + 1; x = NoriDa[i % NoriDa.Count]; var l = NoriDa.FindAll(q => q.jang == x.jang); kaJang = jangDa.IndexOf(x.jang); kaAt = l.IndexOf(x); } else if (golla != 0) break; }
            Ttaro(false); if (golla != 2) yield break;
        }
    }
    // 뒤에 깔린 놀이터에서 나옴. 아직 여는 중이면 다 열릴 때까지 기다림
    IEnumerator DwiNaga() { yield return ui.Dark(true, .35f); black = true; while (dwiC) yield return null; DwiKkeut(); ui.DarkCut(true); }
}
