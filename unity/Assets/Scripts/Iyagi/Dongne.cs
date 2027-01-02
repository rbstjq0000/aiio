#if EOL
using System.Collections;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

// 돌아다니는 동네(2027-01-01 사용자: 골라서 하는 게 아니라 맵을 마음대로 돌아다니고, 장난감도 사고 꺼내 놀고, "여기여기 붙어라"로 모여서 노는 GTA나 마크 서버처럼)
// 장소는 장면을 오가고, 누가 어디 있고 뭐가 어디 떨어져 있나는 장면 밖(DongSesang)에 적어 둬서 다시 와도 그대로임. 온라인이 붙으면 이 표를 주고받으면 됨
// 애들은 DongAe, 공이랑 던지고 차는 것은 DongGong, 서로 치고 주고받는 것은 DongJit, 모여서 노는 것은 DongMoim. 말은 Resources/Malssi/놀이/Dongne.txt
public class DongSesang
{
    public class Saram { public string who, jangso, il = ""; public float naga; public bool ttara; public Vector3 p; public bool ilt; }      // naga는 딴 데로 갈 때까지 남은 초, ttara는 나를 따라다님
    public class Mul { public int id, k, jansu, beon; public string jangso, juin = "", deun = ""; public Vector3 p; public Quaternion q = Quaternion.identity; }      // k는 주머니 번호(-1 고무공, -2 우유갑). juin이 "나"면 내 것. jansu는 지금 굴리는 사람, beon은 임자가 바뀐 차례(DongNamMul)
    public readonly List<Saram> saram = new List<Saram>(); public readonly List<Mul> mul = new List<Mul>(); public float si; int id; public int won;
    public Mul Neoki(int k, string s, Vector3 p, string juin = "") { var m = new Mul { id = (Mathf.Max(0, Jeonseon.Na) + 1) * 100000 + ++id, jansu = Mathf.Max(0, Jeonseon.Na), k = k, jangso = s, p = p, juin = juin }; mul.Add(m); return m; }
    static readonly Dictionary<string, string[]> Gil = new Dictionary<string, string[]> { { "Maeul", new[] { "Gyo" } }, { "Gyo", new[] { "Maeul" } }, { "Oh", new[] { "Maeul" } }, { "Pc", new[] { "Maeul" } } };      // 문방구, 은하상가, 아파트 마당, 놀이터, 학교 운동장이 다 한 맵(Maeul). 그 안에서 어느 쪽인지는 Guyeok
    public void Seda(int b) { if (b / 100000 == Mathf.Max(0, Jeonseon.Na) + 1) id = Mathf.Max(id, b % 100000); }      // 내 번호를 전에 쓰던 사람이 만든 것이랑 안 겹치게
    public static string[] Yeop(string s) => Gil.TryGetValue(s, out var l) ? l : new string[0]; public static string Dareun(string s) { var l = Yeop(s); return l.Length == 0 ? "Maeul" : l[Random.Range(0, l.Length)]; }
    public int Myeot(string s) { int n = 0; foreach (var q in saram) if (q.jangso == s) n++; return n; }
    // 안 보이는 데 있는 애들도 저희끼리 오감. 와서 보면 자리가 바뀌어 있음
    public void Heureum(float dt, string yeogi) { si += dt; foreach (var q in saram) if (!q.ttara && q.jangso != yeogi && (q.naga -= dt) <= 0) { var to = Dareun(q.jangso); q.naga = Random.Range(50f, 130f); if (to != yeogi || Myeot(yeogi) < 7) { q.jangso = to; q.ilt = false; } } }
}

public partial class Iyagi
{
    static DongSesang se; public static bool dong; static string dongW = "", dongS = "", dongSi = "Sangga"; static GongPan gpan; static float bt0; string gaS, onS; float dnT; bool dnGo, dnWi; Vector3 dnMunAt;      /* dnWi는 이번 장에 E 표시를 띄웠나. 그러면 옆 기계는 E를 안 받음 */
#if MAKCHA_TEST
    public static int geolJu;      // 시험에서 걸기를 외치는 창
#endif
    static string DnHap(string s) => s is "Mun" or "Super" or "Sangga" or "Nol" or "Dan" or "Danji" or "Un" ? "Maeul" : s;
    // 한 맵에서 지금 상가 쪽("Sangga")인지 단지 쪽("Danji")인지 학교 안("Un")인지. 사이 찻길 한가운데에서 왔다 갔다 하지 않게 2미터씩 물림
    string guyS = ""; string Guyeok { get { if (scene != "Maeul") return scene; var p = me ? me.transform.position : Vector3.zero; return guyS = UnGeot.An(p, guyS == "Un" ? -.2f : 1.4f) ? "Un" : p.x > (guyS == "Danji" ? 21 : 25) ? "Danji" : "Sangga"; } } static string GuAt(string s, Vector3 p) => s != "Maeul" ? s : UnGeot.An(p, .6f) ? "Un" : p.x > 23 ? "Danji" : "Sangga";
    static Vector3 DanP(float x, float y, float z) => new Vector3(x, y, z) + ChDan.DanJa;      // 단지를 따로 짤 때 쓰던 자리를 이 맵 자리로
    static string dnGal = "";      // 처음 들어갈 때 어디에 서나("Nol" 놀이터, "Dan" 아파트 마당, "Un" 운동장, 나머지는 문방구 앞)
    static string DnSi() { dnGal = dongSi; return DnHap(dongSi); }
    // 단지 맵에서 놀이터 안인가
    static bool NolAn(Vector3 p, float e = 0) { var m = EolMap.All[1]; p -= EolMap.NolJa; return Mathf.Abs(p.x - m.mid.x) < m.hx + e && Mathf.Abs(p.z - m.mid.y) < m.hz + e; }
    class Mun1 { public string sc, n, w, gal = ""; public Vector3 at, mun, jip; public float r; }      // at 누르는 자리, mun 이름표, jip 걸어 나가는 끝
    readonly List<Mun1> munDa = new List<Mun1>(); static readonly Dictionary<string, string> Got1 = new Dictionary<string, string> { { "Sangga", "은하상가" }, { "Mun", "새싹문구" }, { "Super", "은하상가" }, { "Dan", "은하아파트" }, { "Danji", "은하아파트" }, { "Nol", "은하 놀이터" }, { "Oh", "은하오락실" }, { "Pc", "은하 PC방" }, { "Gyo", "교실" }, { "Jip", "우리 집" }, { "Un", "운동장" }, { "Geori", "큰길" } };

    IEnumerator DongneGo()
    {
        Geuneul(false); yield return DwiNaga(); yield return NamItgi(); if (!Jeonseon.Itda) { yield return NamWae(); Jeonseon.Kkeunki(); yield break; } DnSijak(); string s = DnSi(); onS = ""; pyoji = false; Meomchum.maus = false;
        while (dong) { yield return DnYeolgi(s, onS); if (!boy) break; yield return DnGori(); if (!dong) break; if (namKkeun) { DnDamgi(); yield return NamWae(); break; } DnDamgi(); if (npcBak != null) { NamOlmgim(""); yield return NpcBak(); gaS = s; if (!dong) break; continue; } onS = s; s = gaS; }
        yield return Fade(true, .3f); DnDamgi(); DnKkeum(); pyoji = true;
    }
    static void DnSijak()
    {
        Ttaro(true); if (bot && dongS is not ("haru" or "npc")) { var m = PlayerPrefs.GetString(DnKi("물건"), ""); if (m != "") Purse.Pulgi(m); Purse.Money(PlayerPrefs.GetInt(DnKi("돈"), 3000) - Purse.Won); } else Purse.Money(HaruDon - Purse.Won); HaruSijak(); Purse.Changed += DnJeojang; dong = Pocket.dongne = true; Meok.garo = DnGaro; MulpungGeolgi(); GiguGeolgi(); Pocket.deulgi = DnDeulgi; bt0 = Physics.bounceThreshold; Physics.bounceThreshold = .2f; IyNorae.Kkeum(); NolTeo.gaman = false;
        NamSijak(); Note($"전선 번호 {Jeonseon.Na} {Jeonseon.Wae}"); if (dnAedeul) foreach (var (who, s) in new[] { ("덕배", "Maeul"), ("동수", "Maeul"), ("민재", "Maeul"), ("철민", "Maeul"), ("보라", "Maeul"), ("현우", "Maeul"), ("지혜", "Maeul"), ("덕순", "Maeul") }) se.saram.Add(new DongSesang.Saram { who = who, jangso = s, naga = Random.Range(60f, 170f) });
        if (Jeonseon.Itda && !Jeonseon.Bang) return;      // 맨 처음 깔린 것은 방장이 보내 줌
        se.Neoki(-1, "Maeul", new Vector3(-21.5f, .3f, 5.6f)); se.Neoki(-2, "Maeul", new Vector3(-27.5f, .3f, 5.8f)); se.Neoki(-1, "Maeul", new Vector3(3.2f, .3f, 20.5f)); se.Neoki(33, "Maeul", new Vector3(-1.5f, .3f, -3.8f) + EolMap.NolJa); se.Neoki(33, "Maeul", UnGeot.P(0, .3f, 0)); se.Neoki(-1, "Maeul", UnGeot.P(5, .3f, -7.5f)); se.Neoki(-1, "Maeul", DanP(-13, .3f, 7)); se.Neoki(-1, "Maeul", new Vector3(5.5f, .3f, 5.5f)); se.Neoki(-2, "Maeul", new Vector3(-5, .3f, 6)); se.Neoki(-2, "Maeul", new Vector3(3.6f, .3f, -4.6f) + EolMap.NolJa);
    }
    static string DnKi(string s) => (bot ? "시험동네" : "동네") + (Jeonseon.Na > 0 ? Jeonseon.Na + "." : ".") + s;
    // 바닥에 두거나 손에 든 내 것도 주머니에 든 것으로 쳐서 적음. 창을 그냥 닫아도 안 없어짐
    static bool dnJeok; static void DnJeojang() { if (!dong || dnJeok || se == null) return; dnJeok = true; PlayerPrefs.SetInt(DnKi("돈"), Purse.Won); var s = Purse.Mukgi(); int c = s.IndexOf('/'); var l = s.Substring(c + 1).Split(','); foreach (var m in se.mul) if (m.juin == "나" && m.k >= 0 && m.k < l.Length) l[m.k] = (int.Parse(l[m.k]) + 1).ToString(); PlayerPrefs.SetString(DnKi("물건"), s.Substring(0, c + 1) + string.Join(",", l)); dnJeok = false; }
#if MAKCHA_TEST
    public static void NoteB(string s) => Note(s); public static void NagaB() { DnKkeum(); Application.Quit(); }
#endif
    static void DnKkeum() { Gil.mom = false; if (!dong) return; ChilSaero(); PpopKkeum(); Meok.teojim = null; Meok.deonjim = null; foreach (var h in new List<Han>(hanDa.Values)) if (h.Jang) TteButak(h, NaB, 1, 0); else if (h.Na != null) one?.TteButak_(1); hanDa.Clear(); DnJeojang(); NamKkeum(); dong = Pocket.dongne = false; GiguKkeum(); Purse.Changed -= DnJeojang; Meok.garo = null; Pocket.deulgi = null; Physics.bounceThreshold = bt0; if (gpan != null) { gpan.Chiugi(); gpan = null; } se = null; Ttaro(false); }

    // ── 장소 열기 ── from에서 왔으면 그쪽 길목에서 걸어 들어온 데 섬
    IEnumerator DnYeolgi(string s, string from)
    {
        if (s == "Un") { s = "Maeul"; dnGal = "Un"; } float t0 = Real.Now; dnHere = null; NamOlmgim(""); if (gpan != null) { gpan.Chiugi(); gpan = null; } ae.Clear(); gongDa.Clear(); dnMoim = null; sonGong = null; dnBo = null; dnHint = dnKeys = ""; dnEokkae = null; dnNolda = false; string gal = dnGal; dnGal = ""; guyS = ""; GongPan.Miri(s); Gigu.Clear(); NolAe.All.Clear(); NolAe.aes.Clear(); yield return Go(s, 0, s == "Maeul" ? 5 : 2, 0); if (!boy) yield break; dnHere = me.transform.position.y; if (s == "Maeul") { NolTeo.Danji(); EolMap.Madang(); Gigu.Geori(); Gil.Forget(); yield return null; }
        munDa.Clear(); { var seen = new HashSet<string>(); foreach (var q in every) if (q is Road r && r && r.scene != "Geori" && Got1.ContainsKey(r.scene) && seen.Add(r.scene)) munDa.Add(new Mun1 { sc = DnHap(r.scene), gal = r.scene, n = Got1[r.scene], w = Got1[r.scene] + (r.scene is "Oh" or "Pc" or "Gyo" or "Jip" ? "에 들어가기" : Bat_(Got1[r.scene]) ? "으로 이동하기" : "로 이동하기"), at = r.transform.position, mun = r.Mun, jip = r.walk ? r.walk.position : r.transform.position, r = r.near }); }
        if (s == "Gyo") foreach (var q in munDa) { q.n = "운동장"; q.w = "교실에서 나가기"; }
        ChChiugi(); if (s == "Maeul") UnJunbi(); MakNota(s);      /* 벽이랑 물건 막이부터 세워야 들어와서 설 자리를 제대로 고름 */
        var on = munDa.Find(q => q.sc == from) ?? (munDa.Count > 0 ? munDa[0] : null); if (dnDora) { dnDora = false; me.Put(Gil.Near(dnMunAt), 0); boy.cam.Jump(); } else if (from == "") {
            bool ma = s == "Maeul", nol = ma && gal == "Nol", dan = ma && gal is "Dan" or "Danji", un = ma && gal == "Un"; float ny = nol || un ? 0 : ma && !dan ? 62 : 180;      /* 줄은 뒤쪽으로 섬 */ me.Put(Jarinae(nol ? DanP(-7, Here_, 25.2f) : dan ? DanP(0, Here_, 3.4f) : un ? UnGeot.P(0, Here_, 3.4f) : ma ? new Vector3(-19.5f, Here_, 5.4f) : s == "Gyo" ? new Vector3(0, Here_, 1.2f) : new Vector3(0, Here_, 3.4f), nol ? 0 : un ? 180 : ma && !dan ? 242 : 0, Mathf.Max(0, Jeonseon.Na)), ny); if (nol || un) boy.cam.yaw = ny; boy.cam.Jump(); } else if (on != null) { var d = Ground(on.at - on.jip); if (d.magnitude < .3f) d = Ground(new Vector3(0, 0, 3) - on.at); d.Normalize(); var p = on.at + d * 1.1f; if (s == "Maeul" && from == "Gyo") { p = UnGeot.P(-4.6f, 0, -18.2f); d = Quaternion.Euler(0, 150, 0) * Vector3.forward; }      /* 문 앞은 조회대 뒷벽이라 옆으로 나와서 섬 */ p.y = on.at.y + .1f; p = Jarinae(p, Yaw_(d), Mathf.Max(0, Jeonseon.Na)); me.Put(p, Yaw_(d)); boy.cam.yaw = Yaw_(d); boy.cam.Jump(); }
        // 사는 데, 기계, 탈것은 다 열어 둠. 놀이는 붙어라로만 시작하고, 길목이랑 전화는 여기서 따로 함
        kept.Clear(); foreach (var t in every) if (t && !(t is Road) && !(t is Duel) && !(t is Ddak) && !(t is Dongmu) && !(t is Jeonhwa) && !(t is Loose)) kept.Add(t); Sodok.hush = false; if (s != "Geori") Jeonyeok(Mathf.Min(.5f, .12f + se.si / 1500));
        float t1 = Real.Now; while (!GongPan.Miri_(s)) yield return null; if (!boy) { dnHere = null; yield break; } float t2 = Real.Now; gpan = GongPan.Make(s); foreach (var y in DongSesang.Yeop(s)) GongPan.Miri(y); Note($"맵 모양 셈 {GongPan.gupT:0.0}초, 기다림 {t2 - t1:0.0}초, 놓기 {Real.Now - t2:0.0}초"); gpan.kung = DnKung; gpan.gal = p => { if (p.y > Here_ + 2.1f) return false; /* 지붕 위도 바닥으로 쳐서 거기 얹힌 공이 영영 안 내려왔음 */ var q = Gil.Near(p); return Ground(q - p).magnitude < .6f && Mathf.Abs(q.y - p.y) < 1.2f; }; gpan.Saram(me.transform); foreach (var m in se.mul) if (m.jangso == s) DnNoki(m); if (s == "Maeul") DnGiguJari();
        int n = 0; foreach (var q in se.saram) if (q.jangso == s) { var p = q.ttara ? me.transform.position + me.transform.right * (n % 2 == 0 ? .8f : -.8f) - me.transform.forward * .3f : q.ilt ? q.p : DnBinJari(s == "Maeul" ? 15 : 9); n++; DnSeum(q, Gil.Near(p), Random.Range(0, 360)); }
        foreach (var g in every) if (g is Loose l && l) Destroy(l.gameObject); ChilJja(); NpcSeugi(); DnMoimJari(); DonYeolgi(); MulJariYeolgi(); SimNota(); DnNorae(s); dnHere = null; ui.Wipe(); black = false; Free(); dnGo = false; gaS = null; dnT = 0; dnGigu = false; NamOlmgim(s); yield return Fade(false, .4f); Note($"동네 {s} 여는 데 {Real.Now - t0:0.0}초, 애들 {ae.Count}, 물건 {gongDa.Count}, 놀이 자리 {moimJari.Count}, 길목 {munDa.Count}");
    }
    static bool Bat_(string n) { char c = n[n.Length - 1]; int b = c >= 0xAC00 && c <= 0xD7A3 ? (c - 0xAC00) % 28 : 0; return b != 0 && b != 8; }
    void DnNorae(string s) { }
    // 나가기 전에 자리랑 물건을 적어 둠. 나를 따라다니던 애는 같이 감
    void TteNaga() { if (han is { dan: 0 } h && h.Na != null && !h.Jang) TteButak_(1); }      // 끼기만 하고 딴 걸 하러 감
    void DnDamgi() { if (se == null) return; if (han?.Na != null) TteButak_(1); foreach (var a in ae) if (a.b) { a.s.p = a.b.transform.position; a.s.ilt = true; if (a.s.ttara && gaS != null) a.s.jangso = gaS; } foreach (var o in gongDa) { if (o.t) o.m.q = o.t.rotation; o.m.p = o.deun ? o.deun.transform.position + o.deun.transform.forward * .35f + Vector3.up * .3f : o.g != null ? o.g.P : o.m.p; if (o.deun == me && me && gaS != null) o.m.jangso = gaS; o.m.deun = o.deun ? o.deun.who : ""; } }
    Vector3 DnBinJari(float r) { var c = me.transform.position; for (int i = 0; i < 24; i++) { var q = Random.insideUnitCircle * r; var p = new Vector3(c.x + q.x, Here_, c.z + q.y); if (Guyeok == "Danji" && i % 2 == 0) p = new Vector3(Random.Range(-7.5f, 12.5f), Here_, Random.Range(-6.2f, 8.2f)) + EolMap.NolJa; if (!Gil.Open(p) || (p - c).magnitude < 1.2f) continue; bool full = false; foreach (var b in All) if (b && (b.transform.position - p).sqrMagnitude < .8f) full = true; if (!full) return p; } return Gil.Near(c + me.transform.forward * 2); }

    // ── 한 장소에서 노는 고리 ──
    IEnumerator DnGori()
    {
#if MAKCHA_TEST
        if (dongS != "") StartCoroutine(DnSiheom());
#endif
        while (dong && gaS == null)
        {
            yield return null; if (namKkeun && !dnNolda && !game) yield break; if (dnGo || dnNolda) continue; if (!me || !boy) yield break; if (game || !free) continue; float dt = Time.deltaTime; dnWi = false; dnT += dt; ui.keysAt = new Vector2(0, boy.talk.AnnaeOn ? 124 : 40); boy.talk.mit = 214; NamBikigi(dt); if (DnGamGori(dt)) continue; if (rcO != null) { if (!Jikjeop) Ne(true); DnKeys(); continue; } if (JulNa || inTta) { } else if (GunHaneun) { if (Jikjeop) DnBom(false); continue; } else if (scene == "Maeul") DnMom(dt); else if (Ttwigi.dam) DnDam(dt); if (Jikjeop) me.tt.ppa = TteHaneun ? new Vector2(boy.walk.walkSpeed, boy.walk.runSpeed) : null; var at = me.transform.position; if (Jikjeop) NolSon(dt); DonT(dt); if (TteSon(dt)) continue; if (SimJung) { if (!Jikjeop) Ne(true); DnKeys(); DnSon(dt, null); continue; }
            foreach (var q in munDa) boy.talk.Pyo(q.mun, q.sc == "?" ? "밖으로" : q.n);
            if (Pocket.Open || Meok.one && Meok.one.Busy) { dnKeys = "?"; dnF = -1; continue; }      // 장난감 갖고 노는 중
            bool bin = Jikjeop ? me.tt.tam == null && me.tt.ground : Bin, wi = false; Mun1 mun = null; foreach (var q in munDa) if (Ground(at - q.at).magnitude < q.r && Mathf.Abs(at.y - q.at.y) < 1.5f) mun = q;
            if (bin && (TteMoE(at) || !dnWi && ChilE(at) || !dnWi && hwaDa.Count > 0 && HwaE(at))) continue; if (bin && !dnWi && sonGong == null && !TteHaneun && RcE(at)) { if (!Jikjeop) Ne(true); continue; } if (bin && !dnWi && ChMulE(at)) { if (!Jikjeop) Ne(true); DnKeys(); DnSon(dt, null); continue; } if (bin && !dnWi && NpcE(at)) { if (!Jikjeop) Ne(true); DnKeys(); continue; } if (bin && !dnWi && sonGong == null && guDa.Count > 0 && GuE(at)) continue; bool dw = false; if (bin && !dnWi && DonE(at, out dw)) continue; if (bin && ChukGori(dt)) { if (!Jikjeop) Ne(true); DnKeys(); continue; } var o = bin && sonGong == null ? DnGakka(.75f) : null; var j = bin && sonGong == null && dnMoim == null ? DnMoimGakka(at) : null; if (ChHaneun && (TteHaneun || o == ChHanGong())) { o = null; if (TteHaneun) { j = null; mun = null; } } if (dnWi) { o = null; j = null; mun = null; } wi = dnWi || dw || o != null || mun != null || j != null || dnMoim != null; if (!Jikjeop) Ne(wi); if (!bin) { if (Jikjeop) GiguF(dt); continue; }
            if (Jikjeop && Pad.Bag && Purse.All > 0) { yield return DnJumeoni(); continue; }
            if (bin && !dnWi && sonGong == null && namOechim.Count > 0 && NamMoimE(at)) continue; if (dnWi && !wi && !Jikjeop) Ne(true); if (dnMoim != null) { if (DnMoimE(at)) continue; }
            else if (mun != null) { boy.talk.Mark(at + Vector3.up * 1.55f, "E", mun.w); if (Pad.Use) { yield return DnNagam(mun); continue; } }
            else if (o != null) { boy.talk.Mark(o.g.P + Vector3.up * .28f, "E", "줍기"); if (Pad.Use) { StartCoroutine(DnJup(me, o)); continue; } }
            else if (j != null) { boy.talk.Mark(j.at + Vector3.up * 1.15f, "E", j.w); if (Pad.Use) { StartCoroutine(dnAedeul ? DnOechim(j) : j.tte ? TteModugi(j) : NamOechim(j)); continue; } }
            DnSon(dt, o); if (TteHaneun && han.Na.sang != 3) DnKeys(); else if (!dnGo) DnJitF(dt);
        }
    }
    void LateUpdate() { if (!dong || gpan == null || se == null) return; float dt = Time.deltaTime; if (boy && boy.jigeum) DnKeys(); JangT(dt); InraT(dt); if (!black) { SeoT(dt); TteT(dt); HaruT(dt); JjokT(dt); ChilT(dt); } PpopT(); HwaT_(dt); if (!black && !dnNolda) { se.Heureum(dt, scene); DnAe(dt); DnMoimT(dt); } DnGong(dt); GuT(dt); GiT(dt); }
    IEnumerator DnNagam(Mun1 q)
    {
        dnGo = true; string to = q.sc; dnGal = q.gal;
        if (Jikjeop) DnBom(false); DnMoimPul(); Lock(); me.Go(q.jip, null); foreach (var a in ae) if (a.s.ttara && a.b) { if (a.b.Tago) continue; a.b.Go(q.jip - me.transform.right * .5f, null, true); } Sfx.Play(boy.ear, "step", .2f); yield return new WaitForSeconds(.45f); yield return Fade(true, .3f); me.Halt(); gaS = to; dnGo = false;
    }
    // ── 놀이터에서 몸 바꾸기 ── 기구 가까이 가면 매달리는 몸, 공이 옆에 있거나 뭘 들면 평소 몸
    bool dnGigu; readonly List<Vector3> giguJari = new List<Vector3>(); float dnBomT;
    void DnGiguJari() { giguJari.Clear(); if (NolAe.All.Count == 0) NolAe.Jja(); var tmp = new NolAe(null, null, null); NolAe.aes.Remove(tmp); foreach (var i in NolAe.All) if (i.n is not ("구경" or "담 넘기")) try { giguJari.Add(i.at(tmp)); } catch (System.Exception) { } }
    void DnMom(float dt)
    {
        var p = me.transform.position; float d = 99; foreach (var q in giguJari) d = Mathf.Min(d, Ground(q - p).magnitude); bool gong = sonGong != null || DnGakka(1.5f) != null; dnBomT -= dt;
        if (!Jikjeop) { if (d < 1.5f && !gong && Bin && dnBomT < 0) DnBom(true); else { dnBomT += dt; DnDam(dt); } return; }
        if (gong) { if (me.tt.tam == null && me.tt.ground && dnBomT < 0) DnBom(false); } else if (d > 2.6f) { dnBomT += dt; DnDam(dt); } else dnDamL = 0;      // 기구에서 멀어지면 거리에서처럼. 담이나 울타리는 아무 데서나 넘음
    }
    // 거리에서는 Space를 누르면 뛰거나 담을 넘는 몸으로 바꾸고, 땅에 내려서면 바로 되돌림
    float dnDamT, dnDamL; string dnDamS; int dnDamN;
    void DnDam(float dt)
    {
        var k = Pad.Kb; bool nu = k != null && k.spaceKey.wasPressedThisFrame || dnDamSi; dnDamSi = false; dnBomT -= dt;
        if (!Jikjeop)
        {
            dnDamL = 0; var v = boy.walk.vel; bool da = Bin && sonGong == null && !boy.walk.busy; if ((dnDamT -= dt) <= 0) { dnDamT = .12f; dnDamS = da ? Ttwigi.DamBol(me.transform, v) : null; }
            if (nu && da) { if (dnDamS != null) dnDamN++; dnDamS = null; DnBom(true); if (Jikjeop) { me.tt.vel = v; me.tt.mijjik = 1; } } return;
        }
        float y = Gil.Floor(me.transform.position, Here_); bool nat = me.tt.tam == null && me.tt.ground && (y < -50 || me.transform.position.y - y < .15f); dnDamL = nat && (k == null || !k.spaceKey.isPressed) ? dnDamL + dt : 0; if (me.tt.bot == null && (dnDamL > .7f || nat && sonGong != null)) { var v = me.tt.vel; DnBom(false); boy.walk.vel = v; }
    }
    bool dnDamSi;
#if MAKCHA_TEST
    IEnumerator DnJjik(string n, int step) { var ar = System.Environment.GetCommandLineArgs(); var dir = ar[System.Array.IndexOf(ar, "-iyagi") + 1]; Real.Cap(1 / 30f); for (int i = 0, k = 0; ; i++) { yield return new WaitForEndOfFrame(); if (i % step == 0) { var x = ScreenCapture.CaptureScreenshotAsTexture(); if (x && x.width > 8) System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, $"{n}_{k++:000}.png"), x.EncodeToPNG()); if (x) Destroy(x); } yield return null; } }
#endif
    void DnBom(bool on) { if (on == Jikjeop) return; dnBomT = .8f; Jikjeop_(on); ui.Keys(); if (!on) { boy.GetComponent<CharacterController>().enabled = true; boy.walk.busy = false; me.folk.hold = false; only = false; boy.things = kept.ToArray(); if (me.act) me.act.Off(); } }
    IEnumerator DnJumeoni() { DnBom(false); yield return null; Pocket.yeolgi = true; for (float t = 0; t < .5f && !Pocket.Open && !Meok.one.Busy; t += Time.deltaTime) yield return null; Pocket.yeolgi = false; dnBomT = 2; }
#if MAKCHA_TEST
    // 시험: -gpan 동네 -jeong "Iyagi.dongS=gil|ae|gong|jit|moim;Iyagi.dongSi=Nol"
    IEnumerator DongneN() { yield return NamItgi(); if (!Jeonseon.Itda) { yield return NamWae(); yield break; } DnSijak(); string s = DnSi(); onS = ""; int n = 0; while (dong) { yield return DnYeolgi(s, onS); Note($"장소 {s} 사람 {string.Join(",", nam.Values.Where(q => q.b).Select(q => q.id))} 물건 {gongDa.Count}"); yield return DnGori(); DnDamgi(); if (namKkeun) { yield return NamWae(); break; } if (npcBak != null) { NamOlmgim(""); yield return NpcBak(); gaS = s; continue; } onS = s; s = gaS; if (dongS == "gil" && ++n >= 8) break; } DnKkeum(); }
    static float geolEsc; IEnumerator GeolEsc_() { while (!game) yield return null; yield return new WaitForSeconds(geolEsc); Note("Esc 누름"); IyTest.Keys(UnityEngine.InputSystem.Key.Escape); yield return new WaitForSecondsRealtime(.15f); IyTest.Keys(); }      // 둘 다 켜면 같이 그만두기, 한쪽만 켜면 혼자 그만두기
    IEnumerator DnSiheom()
    {
        yield return new WaitForSeconds(1); if (dongS == "gil") { yield return new WaitForSeconds(2.5f); var q = munDa.Find(m => m.sc == dongW) ?? munDa[Random.Range(0, munDa.Count)]; yield return DnNagam(q); yield break; }
        // 얼마나 빨리 그리나. 장소를 격자로 서 보고 사방을 봄. 한 장에 몇 ms인지(가운데 값, 제일 느린 데)
        if (dongS == "fps")
        {
            bool jjikS = !Application.isBatchMode && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-fpsjjik") > 0; Application.targetFrameRate = -1; QualitySettings.vSyncCount = 0; Free(); yield return new WaitForSeconds(1); var da = new List<(float ms, Vector3 p, float y)>(); string[] q0 = dongW.Split('_');
            foreach (var q in q0) { var z = q.Split('/'); var p = new Vector3(float.Parse(z[0]), Here_, float.Parse(z[1])); for (int k = 0; k < 8; k++) { me.Put(p, k * 45); boy.cam.yaw = k * 45; boy.cam.Jump(); for (int i = 0; i < 6; i++) yield return null; float t0 = Time.realtimeSinceStartup; for (int i = 0; i < 24; i++) yield return null; if (jjikS) yield return new WaitForSeconds(1); da.Add(((Time.realtimeSinceStartup - t0) / 24 * 1000, p, k * 45)); } }
            da.Sort((x, y) => x.ms.CompareTo(y.ms)); Note($"빠르기 {scene} {Screen.width}x{Screen.height} 가운데 {da[da.Count / 2].ms:0.0}ms 느린 열에 하나 {da[da.Count * 9 / 10].ms:0.0}ms"); for (int i = 1; i < 6; i++) Note($"느린 데 {da[^i].ms:0.0}ms {da[^i].p} 쪽 {da[^i].y}"); Application.Quit(); yield break;
        }
        if (dongS == "gigu") { yield return GiguSiheom(); yield break; } if (dongS == "nan") { NanSijak(); yield break; } if (dongS == "ttul") { yield return TtulSiheom(); yield break; } if (dongS == "rc") { yield return RcSiheom(); yield break; } if (dongS == "chong") { yield return DeulSiheom(); yield break; } if (dongS == "kal") { yield return KalSiheom(); yield break; } if (dongS == "gal") { yield return GalSiheom(); yield break; } if (dongS == "inra") { yield return InraSiheom(); yield break; } if (dongS == "jang") { yield return JangSiheom(); yield break; } if (dongS == "jul") { yield return JulSiheom(); yield break; } if (dongS == "ttabo") { yield return TtaboSiheom(); yield break; } if (dongS == "jase") { yield return JaseSiheom(); yield break; } if (dongS == "bel") { yield return BelSiheom(); yield break; } if (dongS == "bi") { yield return BiSiheom(); yield break; } if (dongS == "gi") { yield return GiSiheom(); yield break; } if (dongS == "jongi") { yield return JongiSiheom(); yield break; } if (dongS == "chil") { yield return ChilSiheom(); yield break; } if (dongS == "pcb") { yield return PcSiheom(); yield break; } if (dongS == "ae") { yield break; } if (dongS is "haru" or "npc" or "hwa" or "kki" or "orbo") { yield return HaruSiheom(); yield break; } if (dongS == "gam") { yield return DnGamSiheom(); yield break; }
        // 물리만 재기. 놀이터면 미끄럼틀 위에 놓아 보고, 그다음 탱탱볼 200개를 사방으로 쏨. 끝으로 장난감을 하나씩 내려놓음
        if (dongS == "wi")
        {
            if (Jikjeop) DnBom(false); yield return new WaitForSeconds(1); var l = new List<Gong1>(); for (int i = 0; i < 26; i++) { var p = me.transform.position + Quaternion.Euler(0, Random.Range(0, 360f), 0) * Vector3.forward * Random.Range(2, 13f) + Vector3.up * 7; var m = se.Neoki(i % 3 == 0 ? -2 : -1, scene, p, ""); var o = DnNoki(m); gpan.Ppaegi(o.g); o.g = gpan.Neoki(m.id, m.k, p, Vector3.zero, Quaternion.identity, o.t); o.g.swim = me.transform.position; l.Add(o); yield return new WaitForSeconds(.1f); }
            yield return new WaitForSeconds(14); int n = 0; Gong1 w_ = null; foreach (var o in l) if (o.wi) { n++; w_ ??= o; Note($"얹힘 {o.g.j.n} {o.t.position:0.0} 못감 {o.g.motga} 멈춤 {o.g.meom:0}"); } Note($"얹힌 것 {n}/{l.Count} 나 {me.transform.position:0.0} 되돌림 {gpan.dol} 높이 {string.Join(" ", l.ConvertAll(o => $"{o.t.position.y:0.0}/{o.g.meom:0}"))}"); if (w_ != null) { var q = w_.t.position; var s_ = Gil.Near(new Vector3(q.x, Here_, q.z) + (me.transform.position - q).XZ_() * 2.6f); me.Put(s_, Yaw_(Ground(q - s_))); boy.cam.yaw = Yaw_(Ground(q - s_)); boy.cam.Jump(); for (int k = 0; k < 7 && w_.wi; k++) { yield return new WaitForSeconds(1.2f); IyTest.Pic("얹힘"); var m = se.Neoki(-1, scene, s_ + Vector3.up * 1.4f, ""); var o = DnNoki(m); gpan.Ppaegi(o.g); var d = q - (s_ + Vector3.up * 1.4f); float T = .55f; o.g = gpan.Neoki(m.id, -1, s_ + Vector3.up * 1.4f, d / T + Vector3.up * 4.9f * T, Quaternion.identity, o.t); } Note($"맞힌 다음 얹힘 {w_.wi} {w_.t.position:0.0}"); } yield break;
        }
        if (dongS == "mul" || dongS == "noh")
        {
            if (Jikjeop) DnBom(false); boy.walk.busy = true; if (dongS == "mul") { if (dongSi == "Nol") { var no = EolMap.NolJa; boy.cam.yaw = 60; me.Put(new Vector3(-3.6f, Here_, .2f) + no, 60); foreach (int k in new[] { -1, 8, 33, -2, 37 }) { var m = se.Neoki(k, scene, new Vector3(-1.32f, Here_ + 1.95f, 2.1f) + no, ""); var o = DnNoki(m); gpan.Ppaegi(o.g); o.g = gpan.Neoki(m.id, k, new Vector3(-1.6f + .275f * (k == 8 || k == 37 ? -1 : 1), Here_ + 1.98f, 2.06f) + no, new Vector3(0, 0, -.5f), Quaternion.identity, o.t); float hi = 9; for (float t = 0; t < 3.6f; t += Time.deltaTime) { hi = Mathf.Min(hi, o.g.P.y); yield return null; } Note($"미끄럼틀 {o.g.j.n}: 끝 자리 {o.g.P.x:0.00} {o.g.P.y:0.00} {o.g.P.z:0.00}"); se.mul.Remove(m); gpan.Ppaegi(o.g); gongDa.Remove(o); Destroy(o.t.gameObject); } }
            float r0 = Real.Now; var l = new List<GongPan.Gong>(); for (int i = 0; i < 200; i++) { var v = Quaternion.Euler(Random.Range(-60f, 10f), Random.Range(0, 360f), 0) * Vector3.forward * 14; l.Add(gpan.Neoki(900 + i, 8, me.transform.position + Vector3.up * 1.6f + v * .02f, v, Quaternion.identity, null)); } gpan.tto = gpan.dol = 0; for (int i = 0; i < 90; i++) { gpan.Step(.1f); if (i % 10 == 0) yield return null; } int jam = 0, bak = 0; foreach (var g in l) { if (g.b.IsSleeping()) jam++; if (g.motga) bak++; } Note($"탱탱볼 200개 9초: 뚫을 뻔 {gpan.tto}, 되돌림 {gpan.dol}, 잠듦 {jam}, 못 가는 데 {bak}, 셈하는 데 {Real.Now - r0:0.0}초"); foreach (var g in l) gpan.Ppaegi(g); } boy.walk.busy = false;
            foreach (int k in dongW != "" ? System.Array.ConvertAll(dongW.Split('_'), int.Parse) : new[] { 37, 36, 10, 20, 34, 40, 8 }) { Purse.Give(k, 1); DnDeulgi(k); yield return new WaitForSeconds(.5f); var o_ = sonGong; yield return DnNaeryeo(me, sonGong, me.transform.forward, .8f); yield return new WaitForSeconds(k is 37 or 36 or 10 ? 3 : k is 47 or 48 ? 1.6f : .8f); if (k is 47 or 48) { var q = o_.t.position; Note($"내려놓음 {k} {q.y - Here_:0.000} 위쪽 {o_.t.up.y:0.00} 간 거리 {Ground(q - me.transform.position).magnitude:0.00}"); eye.Fix(q + new Vector3(.55f, .42f, -.75f), q + Vector3.up * .02f, 40); yield return new WaitForSeconds(.8f); { var p_ = q + me.transform.right * 1.3f + Vector3.up * .22f; var m_ = se.Neoki(-1, scene, p_, ""); var g_ = DnNoki(m_); gpan.Ppaegi(g_.g); g_.g = gpan.Neoki(m_.id, -1, p_, -me.transform.right * 5, Quaternion.identity, g_.t); } yield return new WaitForSeconds(1.6f); Note($"맞은 다음 위쪽 {o_.t.up.y:0.00} {(o_.t.position - q).magnitude:0.00}m"); eye.Free(me.transform.eulerAngles.y); me.Put(Gil.Near(me.transform.position + me.transform.right * 1.2f), me.transform.eulerAngles.y); } if (k == 10 || k == 20) { me.Put(Gil.Near(me.transform.position + me.transform.right * .6f), me.transform.eulerAngles.y); } } yield break;
        }
        // 주머니에서 꺼내 혼자 놀기. 놀이터면 미끄럼틀 옆에서
        if (dongS == "kko") { Lock(); if (dongSi == "Nol") { boy.cam.yaw = 90; me.Put(new Vector3(-2.35f, Here_, -.6f) + EolMap.NolJa, 90); } Free(); foreach (var w in dongW.Split('_')) { int k = int.Parse(w); Purse.Give(k, 1); Pocket.next = k; Note("꺼냄 " + Purse.Names[k]); yield return DnJumeoni(); for (float t = 0; t < 14 && Meok.one && Meok.one.Busy; t += Time.deltaTime) yield return null; } yield break; }
        if (dongS == "dam")      // 담 넘고 오르기. dongW는 자리 번호
        {
            dnBomT = 99; var J = new (Vector3 p, float yaw, bool dal, string n)[] { (new Vector3(.9f, 0, 16.6f), 180, true, "난간"), (new Vector3(5.5f, 0, 13.0f), 0, false, "난간 천천히"), (new Vector3(.95f, 0, 5.2f), 180, false, "평상"), (new Vector3(-12.5f, 0, 31.4f), 270, false, "상자 구십"), (new Vector3(-8.2f, 0, 37.0f), 0, false, "상자 백십"), (new Vector3(7.0f, 0, 31.3f), 90, true, "장독대"), (new Vector3(-2.8f, 0, 24.2f), 180, true, "낮은 것"), (new Vector3(.9f, 0, 29.35f), 180, true, "마당 상자") };
            for (int i = 0; i < J.Length; i++)
            {
                if (dongW != "" && System.Array.IndexOf(dongW.Split('_'), i.ToString()) < 0) continue; var q = J[i]; var f = Quaternion.Euler(0, q.yaw, 0) * Vector3.forward; if (Jikjeop) DnBom(false); var at = q.p; at.y = Gil.Floor(q.p, Here_); if (at.y < -50) at.y = 0; me.Put(at, q.yaw); boy.cam.yaw = q.yaw + 68; boy.cam.pitch = 12; yield return new WaitForSeconds(.4f); Note($"담 {q.n} 시작 {me.transform.position}"); DnBom(true); var jj = StartCoroutine(DnJjik($"dam{i}", 2)); float c = 0; string mwo = null; bool wi = false; me.tt.bot = () => { c += Time.deltaTime; bool no = false; if (!wi && me.tt.tam == null && me.tt.ground && c > .25f && Ttwigi.DamBol(me.transform, me.tt.vel) is { } s) { no = wi = true; mwo = s; } var l = Vector3.ProjectOnPlane(boy.cam.transform.forward, Vector3.up).normalized; var d = new Vector2(Vector3.Dot(f, Vector3.Cross(Vector3.up, l)), Vector3.Dot(f, l)); return (c > 3.4f || wi && me.tt.tam == null && c > 2.6f ? Vector2.zero : d * (q.dal ? 1 : .45f), false, false, no); };
                float hi = -9; for (float t = 0; t < 3; t += Time.deltaTime) { hi = Mathf.Max(hi, me.transform.position.y); yield return null; } me.tt.bot = null; StopCoroutine(jj); Real.Cap(0); Note($"담 {q.n}: {mwo ?? "없음"} 높이 {hi:0.00} 끝 {me.transform.position} 팔 모자람 {me.tt.lack[0]:0.00} {me.tt.lack[1]:0.00}");
            }
            if (Jikjeop) DnBom(false); dnBomT = 0; var w_ = dongW.Split('_');
            if (System.Array.IndexOf(w_, "na") >= 0)      // 걸어가다 Space. 넘은 다음 평소 몸으로 돌아오나
            {
                me.Put(new Vector3(.9f, 0, 15.2f), 180); boy.cam.yaw = 250; boy.walk.busy = false; yield return new WaitForSeconds(.8f); Note($"Space 글 {dnKeys}"); var jj = StartCoroutine(DnJjik("na", 3)); yield return new WaitForSeconds(.3f); dnDamSi = true; yield return new WaitForSeconds(.1f); Note($"몸 {Jikjeop} {me.tt.tam}"); yield return new WaitForSeconds(2.4f); StopCoroutine(jj); Real.Cap(0); Note($"되돌아옴 {!Jikjeop} 자리 {me.transform.position} 걷기 {!boy.walk.busy} {boy.GetComponent<CharacterController>().enabled}");
            }
            if (System.Array.IndexOf(w_, "ae") >= 0)      // 애들이 저 혼자 넘나
            {
                me.Put(new Vector3(3.2f, 0, 17.6f), 250); boy.cam.yaw = 235; boy.cam.pitch = 14; var a = ae.Find(q => q.b && !q.b.Tago); a.il = "기구"; a.t = 60; a.bappa = false; a.b.Put(new Vector3(0, 0, 18), 180); yield return Nolja(a.b); a.b.nol.pin = "담 넘기"; a.b.nol.Drop(.1f); var jj = StartCoroutine(DnJjik("ae", 4)); string was = ""; for (float t = 0; t < 9; t += Time.deltaTime) { var s = a.b && a.b.tt.tam != null ? a.b.tt.tam.GetType().Name : ""; if (s != was) { was = s; if (s != "") Note($"{a.s.who} {s} {a.b.transform.position}"); } yield return null; } StopCoroutine(jj); Real.Cap(0); Note($"{a.s.who} 끝 {a.b.transform.position}");
            }
            yield break;
        }
        if (dongS == "geol" && geolEsc > 0) StartCoroutine(GeolEsc_());
        if (dongS == "geol") { for (float t = 0; t < 8 && !MulBo_; t += Time.deltaTime) yield return null; if (guS > 0 && Jeonseon.Na >= 2 + geolJu) dongS = "gugyeong"; }      // 셋째부터는 구경하면서 돈을 검
        if (dongS == "geol")      // 둘이 붙어서 걸고 딱지. 방장이 외치고 손님이 붙음
        {
            while (nam.Count == 0 || !NamB(Jeonseon.Na == geolJu ? geolJu + 1 : geolJu)) yield return null; yield return new WaitForSeconds(2); foreach (int k in new[] { 8, 37, 34, 10, 21, 9 }) if (Purse.Have(k) == 0) Purse.Give(k, 2); if (Purse.Won < 1000) Purse.Money(1000); Note($"걸기 전 돈 {Purse.Won} 물건 {Purse.All}"); var j = moimJari.Find(q => q.x != null && q.x.cls == (dongW == "" ? "Ddak" : dongW)); if (j == null) { Note("자리 없음"); yield break; } if (Jeonseon.Na == geolJu) { me.Put(Gil.Near(j.at + Vector3.right * .4f), 0); yield return new WaitForSeconds(1); yield return NamOechim(j); } else { while (namOechim.Count == 0) yield return null; var hb = NamB(geolJu).transform.position; var gp = Gil.Near(j.at + new Vector3(1.6f, 0, -1)); for (int k = 0; k < 24; k++) { var q = hb + Quaternion.Euler(0, 120 + k * 15, 0) * Vector3.forward * (k < 12 ? 1.5f : 1.0f); q.y = hb.y; if (!global::Gil.Open(q)) continue; gp = q; break; } me.Put(gp, 300); boy.cam.yaw = 300; yield return new WaitForSeconds(1.5f); namBut = true; yield return new WaitForSeconds(2); while (namDae >= 0) yield return null; } Note($"건 다음 돈 {Purse.Won} 물건 {Purse.All} 걷기 {free}"); yield return new WaitForSeconds(5); Application.Quit(); yield break;
        }
        if (dongS == "gugyeong")      // 셋째 사람. 둘이 딱지 치는 데를 빙 돌면서 구경
        {
            while (guDa.Count == 0) yield return null; var p = guDa.Values.First(); var c = GuStage(moimJari[p.jari]).position; if (Jikjeop) DnBom(false); for (float t = 0; dong && guDa.Count > 0; t += Time.deltaTime) { float a = t * .16f + 2.2f; var q = c + new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * .6f; q.y = Here_; if (t < .1f) me.Put(Gil.Near(q), 0); if (t > 4 && !dnGo) guBot = true; if (!dnGo) { boy.cam.yaw = Yaw_(Ground(c - me.transform.position)); boy.cam.pitch = 24; } else { boy.cam.yaw += 14 * Time.deltaTime; var g = guDa.Values.FirstOrDefault(); if (g != null) { bool gi = g.yeol && t > 6 && g.naeDon < 100 * (Jeonseon.Na - 1) && t % .8f < .2f; if (gi) IyTest.Keys(Jeonseon.Na % 2 == 0 ? UnityEngine.InputSystem.Key.A : UnityEngine.InputSystem.Key.D); else IyTest.Keys(); if ((int)(t * 60) % 180 == 0) Note($"걸기 열림 {g.yeol} 나 {g.naeWho}:{g.naeDon} 모두 {g.Hap(0)}:{g.Hap(1)} 점수 {g.su[0]}:{g.su[1]} 돈 {Purse.Won}"); } } yield return null; } IyTest.Keys(); yield return new WaitForSeconds(2); Note($"구경 끝 {Time.time:0} 돈 {Purse.Won}"); yield break;
        }
        if (dongS == "jjok")      // 두 창: 손님이 방장 등에 몰래 쪽지를 붙이고, 방장은 좀 걷다가 엉덩이춤. 그다음은 방장이 돌아봐서 들킴, 떼 주기
        {
            bool b0 = Jeonseon.Bang; int dae = b0 ? 1 : 0; while (!NamB(dae)) yield return null; var c0 = Guyeok == "Un" ? UnGeot.P(6, 0, 4) : Gil.Near(new Vector3(-14, 0, -2)); Lock(); me.Put(Gil.Near(c0 + new Vector3(b0 ? -1.2f : .5f, 0, 0)), 270); boy.cam.yaw = b0 ? 120 : 312; boy.cam.pitch = 10; Free(); yield return new WaitForSeconds(2);
            for (int n = 0; n < 3; n++)
            {
                if (b0) { while (!jjok.ContainsKey(0) && n != 1) yield return null; Note($"등에 붙음 {n}"); if (n == 1) { while (Ground(NamB(1).transform.position - me.transform.position).magnitude > .7f) yield return null; yield return new WaitForSeconds(1.3f); for (float t = 0; t < 1; t += Time.deltaTime) { me.transform.rotation = Quaternion.Euler(0, Mathf.Lerp(270, 90, t * 3), 0); yield return null; } yield return new WaitForSeconds(5); me.Put(me.transform.position, 270); continue; } yield return new WaitForSeconds(3); if (n == 0) { IyTest.Keys(UnityEngine.InputSystem.Key.W); yield return new WaitForSeconds(1.2f); IyTest.Keys(); yield return new WaitForSeconds(1); DnGam(me, 0, (int)Gm.Ssil); yield return new WaitForSeconds(5); } }
                else { var b = NamB(dae); dnGo = true; Lock(); botGol = n == 0 ? 1 : n == 1 ? 0 : 1; yield return new WaitForSeconds(1); yield return JjokButigi(b, dae); Note($"붙이기 {n} {jjok.ContainsKey(dae)}"); Free(); dnGo = false; yield return new WaitForSeconds(n == 2 ? 3 : 9); if (n == 2) { dnGo = true; Lock(); yield return JjokTtegi(b, dae); Free(); dnGo = false; yield return new WaitForSeconds(3); } }
            }
            yield break;
        }
        if (dongS == "milchi")      // 두 창: 방장은 물건을 들고 서 있고, 손님이 뛰어와서 F. 세 번 되풀이(1 공, 2 뒤로차, 3 서서 톡)
        {
            bool b0 = Jeonseon.Bang; int dae = b0 ? 1 : 0; while (!NamB(dae)) yield return null; var c0 = Guyeok == "Un" ? UnGeot.P(6, 0, 4) : Gil.Near(new Vector3(-14, 0, -2)); Lock(); me.Put(Gil.Near(c0 + new Vector3(b0 ? -2.2f : 2.6f, 0, 0)), b0 ? 200 : 270); boy.cam.yaw = b0 ? 150 : 270; boy.cam.pitch = 14; Free(); yield return new WaitForSeconds(2);
            for (int n = 0; n < 3; n++)
            {
                if (b0) { if (sonGong == null) DnDeulgi(n == 1 ? 37 : 8); while (sonGong != null) yield return null; Note($"떨굼 {n} 자리 {me.transform.position:0.00}"); yield return new WaitForSeconds(.5f); Note($"밀린 다음 {me.transform.position:0.00}"); yield return new WaitForSeconds(4); if (n == 2) yield break; }
                else
                {
                    while (!gongDa.Exists(q => q.deun == NamB(dae))) yield return null; yield return new WaitForSeconds(1); var b = NamB(dae); if (n == 2) { yield return NamDagaga(b, .8f); Free(); } for (float t = 0; t < 6 && Ground(b.transform.position - me.transform.position).magnitude > 1.15f; t += Time.deltaTime) { boy.cam.yaw = Yaw_(Ground(b.transform.position - me.transform.position)); IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); yield return null; }
                    Note($"빠르기 {boy.walk.vel.magnitude:0.0} 멀기 {Ground(b.transform.position - me.transform.position).magnitude:0.00}"); IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift, UnityEngine.InputSystem.Key.F); yield return null; yield return null; IyTest.Keys(); yield return new WaitForSeconds(2); var o = gongDa.Find(q => q.m.juin == NamI(dae)); if (o != null) { Note($"굴러간 데 {o.t.position:0.00}"); } yield return new WaitForSeconds(.5f); Lock(); me.Put(Gil.Near(c0 + new Vector3(2.6f, 0, 0)), 270); Free(); yield return new WaitForSeconds(1);
                }
            }
            yield break;
        }
        if (dongS == "dul")      // 두 창에서 같이: 던지기, 툭, 손뼉, 주기, 장소 옮기기
        {
            bool b0 = Jeonseon.Bang; int dae = b0 ? 1 : 0; if (onS != "") { yield return new WaitForSeconds(6); Note($"옮긴 다음 사람 {nam.Values.Count(q => q.b)} 든 것 {(sonGong != null ? sonGong.m.k : -9)}"); yield break; } while (!NamB(dae)) yield return null; var c0 = Gil.Near(new Vector3(-14, 0, -2)); float Si() => (float)(System.DateTime.UtcNow.TimeOfDay.TotalSeconds % 1e5); void Da(string w) { var g = se.mul.FindAll(q => q.jangso == scene); g.Sort((a, b) => a.id - b.id); Note($"{w} {Si():0.0} " + string.Join(" / ", g.Select(q => { var o = gongDa.Find(x => x.m == q); return $"{q.id}:{q.k} {(o != null ? o.t.position : q.p):0.00} {q.deun}"; }))); }
            Lock(); me.Put(Gil.Near(c0 + new Vector3(b0 ? -1.6f : 1.6f, 0, 0)), b0 ? 90 : 270); boy.cam.yaw = b0 ? 60 : 300; Free(); yield return new WaitForSeconds(2); Da("처음");
            if (b0) { DnDeulgi(8); yield return new WaitForSeconds(1.5f); var o = sonGong; yield return DnDeonjim(me, o, new Vector3(2.2f, 2.6f, .2f)); yield return new WaitForSeconds(5); Da("던진 뒤"); dnF = -1; var b = NamB(1); yield return NamDagaga(b, .8f); Free(); yield return NamTuk(b); Free(); yield return new WaitForSeconds(3); DnDeulgi(37); yield return new WaitForSeconds(.5f); dnGo = true; Lock(); yield return NamJugi(b, 1); Free(); dnGo = false; yield return new WaitForSeconds(1); Da("준 뒤"); while (!sonDa.ContainsKey(1)) yield return null; yield return new WaitForSeconds(.5f); sonDa.Clear(); Jeonseon.Bonae(35, w => w.Write((byte)0), 1); yield return NamSonppyeok(b, true); Da("손뼉 뒤"); yield return new WaitForSeconds(7); gaS = "Gyo"; yield return Fade(true, .3f); }
            else { while (sonGong == null) yield return null; yield return new WaitForSeconds(2); Da("받은 뒤"); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); var b = NamB(0); me.Look(b); yield return NamSonnaem(b, 0); while (dnGo) yield return null; Da("손뼉 뒤"); yield return new WaitForSeconds(1); DnDeulgi(8); yield return new WaitForSeconds(1); gaS = "Gyo"; yield return Fade(true, .3f); }
            yield break;
        }
        if (dongS == "gong") { while (dong) { var o = gongDa.Find(q => !q.deun && q.g.Keun) ?? gongDa.Find(q => !q.deun); if (o == null) { yield return null; continue; } if (Jikjeop) DnBom(false); boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; var a = ae.Find(q => q.b && !q.b.Tago); var to = a != null ? a.b.transform.position : Vector3.zero; for (float t = 0; t < 9 && o.g != null && Ground(o.g.P - me.transform.position).magnitude > .55f; t += Time.deltaTime) { if (!me.Going) me.Go(o.g.P - Ground(to - o.g.P).normalized * .4f, null, true); yield return null; if (o.deun) break; } me.Halt(); boy.GetComponent<CharacterController>().enabled = true; boy.walk.busy = false; if (o.deun) { yield return new WaitForSeconds(1); continue; } bool deon = Random.value < .4f; boy.cam.yaw = Yaw_(Ground(to - me.transform.position)); if (deon) { yield return DnJup(me, o); yield return new WaitForSeconds(.6f); yield return DnDeonjim(me, o, DnPo(DnSonjari(me), to + Vector3.up * .8f, 1)); } else yield return DnChaneun(me, o, Quaternion.Euler(0, boy.cam.yaw, 0) * Vector3.forward * Random.Range(4f, 9f) + Vector3.up * Random.Range(.5f, 3)); yield return new WaitForSeconds(Random.Range(2.5f, 5)); } }
        if (dongS == "jit") { dnBot = 1; foreach (var w in (dongW == "" ? "툭 손뼉 어깨동무 따라와 주기" : dongW).Split('_', ' ')) { var a = ae.Find(q => q.b && !q.b.Tago && !q.bappa); if (a == null) { yield return new WaitForSeconds(1); continue; } if (Jikjeop) DnBom(false); Lock(); yield return DnGakkai(a); if (w == "툭") { yield return DnNaTuk(a); Free(); } else yield return DnHagi(a, w); if (w == "어깨동무") { yield return null; yield return null; var ap = me.transform.forward; if (!Gil.Open(me.transform.position + ap * 2)) ap = -ap; for (float t = 0; t < 7; t += Time.deltaTime) { boy.walk.busy = true; if (!me.Going) me.Go(me.transform.position + ap * 1.5f, null); yield return null; } } yield return new WaitForSeconds(3); } }
        if (dongS == "chuk") { yield return ChSiheom(); yield break; } if (dongS == "tte") { yield return TteSiheom(); yield break; } if (dongS == "don") { yield return DonSiheom(); yield break; } if (dongS == "bakku") { yield return BakkuSiheom(); yield break; }
        if (dongS == "ppop")      // 걸어가서 E로 뽑기 기계. 진짜 자판처럼 누름
        {
            var p = Nol<Ppop>(); if (!p) { Note("뽑기 기계 없음"); yield break; } Purse.memo = true; if (Purse.Won < 1000) Purse.Money(1000); Ppop.han = 3; Ppop.nawa = ""; int w0 = Purse.Won; if (Jikjeop) DnBom(false); me.Put(Gil.Near(p.Mark - p.transform.forward * .5f - p.transform.right * .15f), p.transform.eulerAngles.y); yield return new WaitForSeconds(1.2f);
            for (float t = 0; t < .1f; t += Time.deltaTime) { IyTest.Keys(UnityEngine.InputSystem.Key.E); yield return null; } IyTest.Keys(); yield return new WaitForSeconds(.5f); Note($"뽑기 시작 {boy.walk.busy} 단계 {((ISiheom)p).Dan} 선 자리 {me.transform.position}"); for (float t = 0; t < 90 && boy.walk.busy; t += Time.deltaTime) yield return null; Ppop.han = 0; Note($"뽑기 끝 {!boy.walk.busy} 나온 것 {Ppop.nawa} 쓴 돈 {w0 - Purse.Won} 걷기 {free}");
        }
        if (dongS == "moim") { yield return new WaitForSeconds(1); if (moimJari.Count > 0) { var j = moimJari[dongW != "" ? 0 : Random.Range(0, moimJari.Count)]; me.Put(Gil.Near(j.at + Vector3.right * .4f), 0); yield return null; yield return DnOechim(j); } }
    }
#endif
}
#else
public partial class Iyagi { System.Collections.IEnumerator DongneGo() { yield break; } static void DnKkeum() { } }
#endif
