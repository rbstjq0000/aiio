#if EOL
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// 동네 한 판은 하루(2027-01-01 사용자: "매일매일 이어지는것보단 그냥 합방 놀이용으로"). 다 같이 천 원으로 시작해서 해가 지면 끝. 끝나면 거리 칠판 앞에 모여 순위를 봄. 돈이랑 물건은 다음 판으로 안 넘어가고 꾸민 모습만 남음
// 칠판에는 돈, 이긴 판, 공책 RPG 어디까지 갔나가 늘 적혀 있음. 남은 시간은 방장이 셈함
// 편지: 59 남은 시간(방장), 61 내 성적(3초마다)
// 동네 애들은 저마다 내기를 하나씩 맡음. 덕배는 공책 RPG 주인. 돌아다니지 않고 제자리에만 있음
public partial class Iyagi
{
    public static float haruLen = 2400, haruT; static int haruDan, haruIgim, haruGong; class HaruP { public int won, igim, gong; public string n = ""; } static readonly Dictionary<int, HaruP> haruP = new Dictionary<int, HaruP>(); float haruNal, haruSi; static bool haruKkeutna; TextMeshProUGUI haruW;
    const int HaruDon = 1000; static bool HaruJang => Jeonseon.Na <= 0;
    static void HaruGeolgi()
    {
        Jeonseon.Deutgi[59] = (from, r) => { float t = r.ReadSingle(), l = r.ReadSingle(); int d = r.ReadByte(); if (from != 0) return; int was = haruDan; haruT = t; haruLen = l; haruDan = d; if (one) one.HaruBakkwim(was); };
        Jeonseon.Deutgi[61] = (from, r) => haruP[from] = new HaruP { won = r.ReadInt32(), igim = r.ReadByte(), gong = r.ReadByte(), n = r.ReadString() }; Jeonseon.Gasseo += id => haruP.Remove(id); Jeonseon.Wasseo += id => { if (HaruJang && dong) HaruAl(id); };
    }
    static void HaruAl(int to = -1) => Jeonseon.Bonae(59, w => { w.Write(haruT); w.Write(haruLen); w.Write((byte)haruDan); }, to);
    static void HaruSijak() { haruP.Clear(); haruIgim = haruGong = 0; haruKkeutna = false; npcDon.Clear(); haruLen = haruLen_; haruT = haruLen; haruDan = haruLen > 0 ? 1 : 0; }
    static string HaruI(int id) => id == NaB ? Moseup.Nae.Byeol : nam.TryGetValue(id, out var n) && n.mos != null ? n.mos.Byeol : "손님" + id;

    void HaruT(float dt)
    {
        haruP[NaB] = new HaruP { won = Purse.Won, igim = Mathf.Min(255, haruIgim), gong = haruGong, n = Moseup.Nae.Byeol }; if ((haruNal -= dt) < 0) { haruNal = 3; var p = haruP[NaB]; Jeonseon.Bonae(61, w => { w.Write(p.won); w.Write((byte)p.igim); w.Write((byte)p.gong); w.Write(p.n); }); if (HaruJang) HaruAl(); HaruHaneul(); ChilSseugi(false); }
        if (haruDan == 1) { haruT = Mathf.Max(0, haruT - dt); if (haruT <= 0 && HaruJang) { haruDan = 2; HaruAl(); HaruBakkwim(1); } }
        if (!haruW) { haruW = ui.Word("", ui.root, 34, new Color(1, .96f, .86f), TextAlignmentOptions.Left); var r = haruW.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(34, -24); r.sizeDelta = new Vector2(420, 60); haruW.fontMaterial.EnableKeyword("OUTLINE_ON"); haruW.outlineWidth = .2f; haruW.outlineColor = new Color32(51, 34, 31, 255); } int s = Mathf.CeilToInt(haruT); haruW.text = haruDan == 1 && !game ? $"해 질 때까지 {s / 60}:{s % 60:00}" : ""; haruW.color = s <= 60 ? new Color(1, .62f, .48f) : new Color(1, .96f, .86f);
        if (haruDan == 1 && s != (int)haruSi && s is 300 or 60) { Sfx.Play(boy.ear, "ting", .5f, .8f); DnMalhae(me, s == 60 ? "야, 이제 곧 해 진다." : "해 지려고 한다.", 3); } haruSi = s;
        // 머리 위 별명. 숨바꼭질을 하는 동안은 안 보임
        if (han is not { n: TteN.Sum, dan: 1 or 2 } && !game) foreach (var n in nam.Values) if (n.b && Ground(n.b.transform.position - me.transform.position).magnitude < 14) boy.talk.Pyo(n.b.Top + Vector3.up * .22f, HaruI(n.id));
    }
    void HaruHaneul() { if (haruDan == 0 || haruLen <= 0 || game || scene is "Gyo" or "Oh" or "Pc" or "Geori") return; float u = 1 - haruT / haruLen; Jeonyeok(haruDan == 2 ? .49f : Mathf.Lerp(.10f, .47f, u * u)); }
    void HaruBakkwim(int was) { if (haruDan == 2 && was != 2 && !haruKkeutna) { haruKkeutna = true; StartCoroutine(HaruKkeut()); } else if (haruDan == 1 && was == 2) HaruSaero(); }
    // 새 하루. 돈이랑 물건을 처음으로
    void HaruSaero() { HaruSijak(); for (int k = 0; k < Purse.Kinds; k++) Purse.Give(k, -Purse.Have(k)); foreach (var m in se.mul) if (m.juin == "나") m.juin = ""; Purse.Money(HaruDon - Purse.Won); DnJeojang(); Sfx.Play(boy.ear, Undong.Whistle, .4f); DnMalhae(me, "또 놀자!", 3); HaruHaneul(); ChilSseugi(true); }

    // ── 끝 ── 하던 것을 마치면 거리 칠판 앞으로. 꼴찌부터 한 줄씩 적히고 일등은 만세
    IEnumerator HaruKkeut()
    {
        foreach (var h in new List<Han>(hanDa.Values)) if (h.Jang && h.dan < 3) TteButak(h, NaB, 1, 0); DnMalhae(me, "아, 밥 먹으러 오래.", 3); Sfx.Play(boy.ear, "ting", .5f, .7f); yield return new WaitForSeconds(2.2f); while (dong && (dnGo || dnNolda || game || !free)) yield return null; if (!dong) yield break; if (scene != "Sangga") { dnGo = true; yield return Fade(true, .3f); gaS = "Sangga"; dnGo = false; while (dong && namYeogi != "Sangga") yield return null; if (!dong) yield break; yield return new WaitForSeconds(.5f); }
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); yield return Fade(true, .3f); int i = 0; foreach (var id in haruP.Keys) { if (id < NaB) i++; } var f = Quaternion.Euler(0, ChilYaw, 0) * Vector3.forward; var o = Vector3.Cross(Vector3.up, f); me.Put(Gil.Near(ChilJari + f * (1.9f + i / 4 * .6f) + o * ((i % 4 - 1.5f) * .62f)), ChilYaw + 180); eye.Free(ChilYaw + 180); boy.cam.yaw = ChilYaw + 180; boy.cam.pitch = 8; boy.cam.Jump(); ChilBiugi("오늘 끝"); yield return Fade(false, .3f); eye.Free(ChilYaw + 180); yield return new WaitForSeconds(1.2f); for (float t = 0; t < 14 && dong; t += Time.deltaTime) { bool da = true; foreach (var n_ in nam.Values) da &= n_.jangso == "Sangga"; if (da) break; yield return null; } yield return new WaitForSeconds(1);      // 다 올 때까지
        var l = new List<KeyValuePair<int, HaruP>>(haruP); l.Sort((a, b) => b.Value.won.CompareTo(a.Value.won)); int n = Mathf.Min(l.Count, 8); for (int k = n - 1; k >= 0 && haruDan == 2; k--) { ChilJul(k, $"{k + 1}등  {l[k].Value.n}", $"{l[k].Value.won}원"); Sfx.Play(boy.ear, "tok", .5f, 1.5f); yield return new WaitForSeconds(.35f); Sfx.Play(boy.ear, "sabak", .35f, 1.6f); yield return new WaitForSeconds(k == 0 ? .3f : k == 1 ? 1.5f : .7f); }
        bool na = l.Count > 0 && l[0].Key == NaB; if (na) { NamEol(2, 5); if (me.jit) me.jit.Play("만세", 3); Sfx.Play(boy.ear, "win", .5f); } else if (l.Count > 0 && NamB(l[0].Key) is { } wb) { me.Look(wb); Sfx.Play(boy.ear, Sfx.Jjak(), .6f); } yield return new WaitForSeconds(HaruJang ? 7 : 5); me.Look((Baeu)null);
        if (HaruJang) { int p = 0; if (!bot) { yield return Gol("한 판 더", "그냥 돌아다니기"); p = ui.picked; } haruDan = p == 0 ? 1 : 0; haruT = haruLen; HaruAl(); if (p == 0) HaruSaero(); else { haruKkeutna = false; ChilSseugi(true); } } Free(); dnGo = false;
    }

    // ── 칠판 ── 거리 한가운데. 초록 칠판에 분필 글씨. 순위가 바뀐 줄만 지우고 다시 씀
    public static Vector3 ChilAt = new Vector3(-17.6f, 0, 7.0f); public static float ChilYaw = 180; Vector3 ChilJari => new Vector3(ChilAt.x, Here_, ChilAt.z); Transform chil; readonly List<(TextMeshPro a, TextMeshPro b)> chilJ = new List<(TextMeshPro, TextMeshPro)>(); TextMeshPro chilT; readonly TextMeshPro[] chilH = new TextMeshPro[3], chilS = new TextMeshPro[3]; readonly string[] chilM = new string[3];
    static readonly Color Bunpil = new Color(.93f, .94f, .88f), BunpilN = new Color(.98f, .86f, .48f), BunpilB = new Color(.98f, .70f, .66f);
    void ChilJja()
    {
        if (chil || scene != "Sangga") return; chil = new GameObject("순위 칠판").transform; chil.SetPositionAndRotation(ChilJari, Quaternion.Euler(0, ChilYaw, 0)); var box = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); Transform B(Vector3 p, Vector3 s, Color32 c, float sm = .2f) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.transform.SetParent(chil, false); g.transform.localPosition = p; g.transform.localScale = s; g.GetComponent<MeshRenderer>().sharedMaterial = Cm(c, sm); return g.transform; }
        const float W = 2.3f, H = 1.16f, Y = 1.18f; B(new Vector3(0, Y, 0), new Vector3(W, H, .03f), new Color32(44, 78, 62, 255), .12f); var na = new Color32(150, 106, 66, 255); foreach (int s in new[] { -1, 1 }) { B(new Vector3(s * (W / 2 + .03f), Y, 0), new Vector3(.06f, H + .12f, .055f), na); B(new Vector3(0, Y + s * (H / 2 + .03f), 0), new Vector3(W, .06f, .055f), na); B(new Vector3(s * (W / 2 - .12f), .32f, -.02f), new Vector3(.06f, .66f, .06f), na); B(new Vector3(s * (W / 2 - .12f), .05f, 0), new Vector3(.07f, .05f, .62f), na); } B(new Vector3(0, Y - H / 2 - .005f, .06f), new Vector3(W * .9f, .02f, .08f), na); B(new Vector3(-.5f, Y - H / 2 + .017f, .06f), new Vector3(.13f, .035f, .05f), new Color32(70, 92, 150, 255)); for (int i = 0; i < 4; i++) B(new Vector3(.2f + i * .09f, Y - H / 2 + .011f, .06f), new Vector3(.055f, .011f, .011f), i == 2 ? new Color32(246, 190, 180, 255) : new Color32(246, 244, 236, 255));
        TextMeshPro T(Vector3 p, float w, float size, Color c, TextAlignmentOptions al) { var x = new GameObject("분필 글씨").AddComponent<TextMeshPro>(); x.transform.SetParent(chil, false); x.transform.localPosition = p + Vector3.forward * .0175f; x.transform.localRotation = Quaternion.Euler(0, 180, Random.Range(-.6f, .6f)); x.font = boy.talk.font; x.fontSize = size; x.color = c; x.alignment = al; x.rectTransform.sizeDelta = new Vector2(w, .2f); x.textWrappingMode = TextWrappingModes.NoWrap; x.overflowMode = TextOverflowModes.Ellipsis; return x; }
        chilT = T(new Vector3(0, Y + .46f, 0), 2, 1.5f, BunpilN, TextAlignmentOptions.Center); chilT.fontSize = 2.1f; chilT.overflowMode = TextOverflowModes.Overflow; for (int i = 0; i < 3; i++) { float x = .76f - i * .76f; chilH[i] = T(new Vector3(x, Y + .25f, 0), .72f, 1.45f, BunpilB, TextAlignmentOptions.Center); chilS[i] = T(new Vector3(x, Y - .14f, 0), .76f, 1.22f, Bunpil, TextAlignmentOptions.Center); chilS[i].rectTransform.sizeDelta = new Vector2(.74f, .66f); chilS[i].overflowMode = TextOverflowModes.Overflow; } chilJ.Clear(); for (int i = 0; i < 8; i++) { float y = Y + .26f - i * .102f; chilJ.Add((T(new Vector3(.32f, y, 0), 1.3f, 1.35f, i == 0 ? BunpilN : Bunpil, TextAlignmentOptions.Left), T(new Vector3(-.62f, y, 0), .8f, 1.35f, i == 0 ? BunpilN : Bunpil, TextAlignmentOptions.Right))); } for (int i = 0; i < 3; i++) chilM[i] = null; Gil.Forget(); ChilSseugi(true);
    }
    void ChilBiugi(string t) { if (!chil) return; chilT.text = t; for (int i = 0; i < 3; i++) { chilH[i].text = chilS[i].text = ""; chilM[i] = null; } foreach (var (a, b) in chilJ) a.text = b.text = ""; }
    void ChilJul(int i, string a, string b) { if (!chil || i >= chilJ.Count) return; chilJ[i].a.text = a; chilJ[i].b.text = b; StartCoroutine(ChilNaom(chilJ[i].a)); StartCoroutine(ChilNaom(chilJ[i].b)); }
    void ChilSseugi(bool da)
    {
        if (!chil || haruDan == 2) return; if (da) { ChilBiugi("오늘 순위"); chilH[0].text = "돈"; chilH[1].text = "이긴 판"; chilH[2].text = "공책 RPG"; } for (int i = 0; i < 3; i++) { int k = i; var l = new List<HaruP>(haruP.Values); int V(HaruP p) => k == 0 ? p.won : k == 1 ? p.igim : p.gong; l.RemoveAll(p => k > 0 && V(p) == 0); l.Sort((a, b) => V(b).CompareTo(V(a))); var s = new System.Text.StringBuilder(); for (int j = 0; j < 4 && j < l.Count; j++) s.Append(j + 1).Append(". ").Append(l[j].n).Append(" ").Append(V(l[j])).Append(k == 0 ? "원" : k == 1 ? "판" : "장").Append('\n'); var t = s.Length == 0 ? "아직 없음" : s.ToString(); if (t == chilM[i]) continue; chilM[i] = t; chilS[i].text = t; StartCoroutine(ChilNaom(chilS[i])); }
    }
    // 왼쪽부터 한 글자씩 써짐
    IEnumerator ChilNaom(TextMeshPro t) { t.ForceMeshUpdate(); int n = t.textInfo.characterCount; for (float k = 0; k < n && t; k += Time.deltaTime * 46) { t.maxVisibleCharacters = (int)k; yield return null; } if (t) t.maxVisibleCharacters = 9999; }

    // ── 내기 주인 ──
    class Npc { public string s, who, cls, w, mal; public Baeu b; public Duel d; public Vector3 at; public Vector3? ja; public float yaw; } static readonly Npc[] npcDa = { new Npc { s = "Gyo", who = "덕배", cls = "Gongchaek", w = "공책 RPG" }, new Npc { s = "Gyo", who = "지혜", cls = "Gong", w = "공기 내기" }, new Npc { s = "Gyo", who = "현우", cls = "Kadeu", w = "카드 내기" }, new Npc { s = "Sangga", who = "동수", cls = "Mini", w = "미니카 내기" }, new Npc { s = "Nol", who = "민재", cls = "Cha", w = "승부차기 내기", ja = new Vector3(-3.1f, 0, -3.1f), yaw = 160 }, new Npc { s = "Nol", who = "보라", cls = "Bi", w = "비행기 내기", ja = new Vector3(2.9f, 0, -4.7f), yaw = 220 }, new Npc { s = "Un", who = "민재", cls = "Cha", w = "승부차기 내기", ja = new Vector3(-3.4f, 0, 11.2f), yaw = 180 } };
    static Npc npcBak; static int npcGeon;      // 이 장소에 그 놀이가 없어서 놀이 장면으로 갔다 옴
    IEnumerator NpcBak() { var n = npcBak; npcBak = null; if (gpan != null) { gpan.Chiugi(); gpan = null; } gongDa.Clear(); NolTeo.gaman = true; Set("이김", 0); Set("비김", 0); yield return AmuN("Nol", n.cls, n.who); NolTeo.gaman = false; if (!ui.Black) yield return Fade(true, .3f); black = true; NpcSem(n, npcGeon); }
    void NpcSem(Npc n, int geon) { if (N("이김") > 0) { Purse.Money(geon * 2); npcDon[n.who] = NpcDon(n) - geon; haruIgim++; } else if (N("비김") > 0) Purse.Money(geon); else npcDon[n.who] = NpcDon(n) + geon; Note($"내기 {n.who} {n.cls} {(N("이김") > 0 ? "땀" : "잃음")} 돈 {Purse.Won}"); DnJeojang(); }
    static readonly Dictionary<string, int> npcDon = new Dictionary<string, int>(); const int RogGap = 300; static int NpcDon(Npc n) => npcDon.TryGetValue(n.who, out int d) ? d : 3000;
    void NpcSeugi() { foreach (var n in npcDa) { n.b = null; n.d = null; if (n.s != scene || dnAedeul) continue; n.d = n.ja == null ? Nol<Duel>(q => q.GetType().Name == n.cls) : null; if (n.ja == null && (!n.d || !n.d.stage)) continue; var p = n.ja ?? n.d.stage.TransformPoint(new Vector3(n.d.stand, 0, 0)); p.y = Here_; Come(new[] { n.who, p.x.ToString(System.Globalization.CultureInfo.InvariantCulture), p.z.ToString(System.Globalization.CultureInfo.InvariantCulture), "0" }); n.b = Find(n.who); if (!n.b) continue; NpcJari(n); } }
    void NpcJari(Npc n) { if (n.ja is Vector3 ja) { ja.y = Here_; n.b.Put(Gil.Near(ja), n.yaw); n.b.frozen = false; n.at = n.b.transform.position; n.b.Face(0); return; } var st = n.d.stage; var p = st.TransformPoint(new Vector3(n.d.stand, 0, 0)); p.y = Here_; bool chaek = scene == "Gyo" && n.cls == "Gongchaek"; float y = st.eulerAngles.y - 90; if (chaek) { n.b.Put(p, y, true); n.b.Body("의자"); } else { p = Gil.Near(p); n.b.Put(p, y); n.b.Body(""); } n.b.frozen = false; n.at = n.b.transform.position; n.b.Face(0); }
    bool NpcE(Vector3 at)
    {
        foreach (var n in npcDa) { if (n.s != scene || !n.b || !n.d && n.ja == null) continue; var d = Ground(n.at - at); if (d.magnitude > 9) continue; boy.talk.Pyo(n.b.Top + Vector3.up * .24f, n.w); if (d.magnitude > 1.45f || sonGong != null || dnMoim != null || TteHaneun) { if (n.b.see == me) n.b.Look((Baeu)null); continue; } n.b.Look(me); boy.talk.Mark(n.b.Top + Vector3.up * .05f, "E", n.cls == "Gongchaek" ? $"{RogGap}원 내고 하기" : n.w); if (Pad.Use || npcBot) { npcBot = false; StartCoroutine(NpcHagi(n)); } return true; } return false;
    }
#if MAKCHA_TEST
    // 시험. haru는 하루를 끝까지(haruLen_), npc는 dongW에 적은 애한테 내기
    IEnumerator HaruSiheom() { yield return new WaitForSeconds(3); if (dongS == "hwa") { StartCoroutine(DnJjik("구경", 200)); while (dong) { yield return new WaitForSeconds(1); if (hwaNu < 0 && !dnGo) foreach (var q in hwaDa) if (NamB(q.Key) is { } hb) { me.Put(Gil.Near(hb.transform.position - hb.transform.forward * 1.6f), 0); guBot = true; } } yield break; } if (dongS == "haru") { StartCoroutine(DnJjik("하루", 200)); yield break; } if (dongW.Contains("/")) { foreach (var q in dongW.Split('_')) { var w = System.Array.ConvertAll(q.Split('/'), F); me.Put(new Vector3(w[0], Here_, w[1]), w[2]); boy.cam.yaw = w[2]; boy.cam.Jump(); yield return new WaitForSeconds(5); } yield break; } foreach (var n in npcDa) if (n.s == scene && n.who == dongW && n.b) { me.Put(Gil.Near(n.at + (n.ja != null ? Vector3.back : (n.d.stage.position - n.at).XZ_()) * 1.15f), 0); yield return new WaitForSeconds(1); npcBot = true; } }
#endif
    bool npcBot; IEnumerator NpcHagi(Npc n)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); me.Look(n.b); bool rp = n.cls == "Gongchaek"; int geon = rp ? RogGap : 0; if (!rp) { if (NpcDon(n) < 100) { DnMalhae(n.b, Malssi.Get(n.who, "돈없음", "Dongne"), 3); yield return new WaitForSeconds(1.5f); me.Look((Baeu)null); Free(); dnGo = false; yield break; } if (bot) geon = 100; else { yield return Gol("100원 걸기", "300원 걸기", "500원 걸기", "그만"); geon = ui.picked switch { 0 => 100, 1 => 300, 2 => 500, _ => 0 }; geon = Mathf.Min(geon, NpcDon(n)); } } if (geon <= 0 || Purse.Won < geon) { if (geon > 0) { DnMalhae(n.b, Malssi.Get(n.who, "돈모자람", "Dongne"), 3); Sfx.Play(boy.ear, "tok", .4f, .8f); yield return new WaitForSeconds(1.2f); } me.Look((Baeu)null); Free(); dnGo = false; yield break; }
        Purse.Money(-geon); DnJeojang(); Sfx.Play(boy.ear, "coin", .6f); if (n.ja != null) { npcBak = n; npcGeon = geon; yield return Fade(true, .3f); dnGo = false; gaS = scene; yield break; } float cy = boy.cam.yaw; dnNolda = true; n.b.Body(""); global::Gongchaek.rog = rp; global::Gongchaek.rogDon = global::Gongchaek.rogJang = 0; yield return Nol_(n.d, n.who); global::Gongchaek.rog = false; dnNolda = false; black = false; if (!boy) yield break; bool ig = N("이김") > 0; if (rp) { int g = global::Gongchaek.rogDon; haruGong = Mathf.Max(haruGong, global::Gongchaek.rogJang); if (g > 0) { Purse.Money(g); haruIgim++; } if (g > 0 && global::Gongchaek.rogJang >= 3) { int k = new[] { 8, 10, 34, 36, 37, 39, 40, 42 }[Random.Range(0, 8)]; Purse.Give(k, 1); DnMalhae(me, Purse.Names[k] + "도 받음!", 3); } } else NpcSem(n, geon);
        Note($"내기 {n.who} {n.cls} {(rp ? global::Gongchaek.rogJang + "장 " + global::Gongchaek.rogDon + "원" : ig ? "땀" : "잃음")} 돈 {Purse.Won}"); if (N("이김") > 0) Sfx.Play(boy.ear, "coin", .7f); DnJeojang(); if (n.b) NpcJari(n); me.transform.rotation = Quaternion.Euler(0, cy, 0); boy.cam.yaw = cy; boy.cam.Jump(); me.Look((Baeu)null); Free(); dnGo = false;
    }
}
static class HaruDo { public static Vector3 XZ_(this Vector3 v) { v.y = 0; return v.sqrMagnitude < .0001f ? Vector3.forward : v.normalized; } }
#endif
