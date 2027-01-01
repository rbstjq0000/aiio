#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// 피시방에서 친구끼리(2027-01-01 사용자: "pc방 안에서도 방 만들기 준비완료 방장은 시작 이런거 만들고 슈퍼방장 강퇴 강퇴반사"). 방 표는 동네 방장이 쥐고 있고, 판은 그 방 방장 컴퓨터가 돌림
// 강퇴랑 상점은 물풍선(풍덩)에만 있음(2027-01-02 사용자가 정함). 콩알대포는 방 만들기, 준비, 시작만
// 강퇴반사랑 슈퍼방장은 그때 물풍선 게임에서 진짜 팔던 물건. 강퇴반사가 있으면 쫓아내려던 방장이 쫓겨나고, 슈퍼방장은 그걸 무시함
// 편지 71: 방장이 모두한테(0 방 표, 1 방 안에 뜨는 글, 2 내 물건 수, 3 쫓겨남). 72: 부탁. 73: 판 전체(방 방장이 방 안 사람들한테). 74: 내 것(방 방장한테)
public class PcJa { public int id = -1; public byte saek, igim; public bool jun; }      // id -1 빈자리, -2 컴퓨터, -3 막음
public class PcB { public int no, jang, don, ssi; public byte je, game, pan; public sbyte igin = -2; public bool jung; public readonly PcJa[] ja = new PcJa[8]; public readonly Dictionary<int, float> kkik = new Dictionary<int, float>(); public PcB() { for (int i = 0; i < 8; i++) ja[i] = new PcJa { saek = (byte)i }; } public int Jari(int id) => System.Array.FindIndex(ja, j => j.id == id); public int Saram => ja.Count(j => j.id >= 0); public int Su => ja.Count(j => j.id != -1 && j.id != -3); }
public partial class Iyagi
{
    public static readonly List<PcB> pcDa = new List<PcB>(); public static readonly List<(string s, int k)> pcGeul = new List<(string, int)>(); public static int pcBansa, pcSupe; static readonly Dictionary<int, int[]> pcMul = new Dictionary<int, int[]>(); static int pcNo; public static string pcAlrim;
    public static readonly string[] PcGame = { "풍덩", "대포" }, PcJe = { "빨리 와", "초보만", "고수만", "아무나", "지면 떡볶이", "강퇴 안 함", "매너 겜", "딱 한 판만" }, PcMal = { "하이루", "빨리 준비", "ㅋㅋㅋ", "즐", "한 판 더" }; public static bool PcKkikDoe(int game) => game == 0; public static readonly int[] PcDon = { 0, 100, 300, 500 }, PcGap = { 200, 500 };
    public static bool PcDoe(string game) => dong && PcGame.Contains(game); public static int PcNa => NaB; public static PcB PcNae => pcDa.Find(b => b.Jari(NaB) >= 0); public static string PcI(int id) => id == -2 ? "컴퓨터" : HaruI(id); public static void PcMalhae(string s) { if (me) one?.DnMalhae(me, s, 3); }
    static void PcSaero() { pcDa.Clear(); pcGeul.Clear(); pcMul.Clear(); pcBansa = pcSupe = pcNo = 0; pcAlrim = null; }
    static void PcGeolgi()
    {
        Jeonseon.Wasseo += id => { if (Jeonseon.Bang) PcPyoBonae(id); }; Jeonseon.Gasseo += id => { if (Jeonseon.Bang) { PcNagam(id, "나감"); pcMul.Remove(id); PcPyoBonae(); } };
        Jeonseon.Kkeunkim += () => PcSaero(); Jeonseon.Jangdoem += () => { foreach (var b in pcDa) pcNo = Mathf.Max(pcNo, b.no); PcPyoBonae(); };
        Jeonseon.Deutgi[71] = (from, r) =>
        {
            int k = r.ReadByte(); if (k == 0) PcPyoIlgi(r); else if (k == 1) { int no = r.ReadInt16(); string s = r.ReadString(); int q = r.ReadByte(); if (PcNae?.no == no) PcSseum(s, q); } else if (k == 2) { pcBansa = r.ReadByte(); pcSupe = r.ReadByte(); } else if (k == 3) PcJjot(r.ReadString());
        };
        Jeonseon.Deutgi[72] = (from, r) => { int op = r.ReadByte(), a = r.ReadInt32(), b = r.ReadInt32(); if (Jeonseon.Bang) PcHae(from, op, a, b); };
        Jeonseon.Deutgi[73] = (from, r) => { var b = PcNae; int no = r.ReadInt16(); byte pan = r.ReadByte(); if (b != null && b.no == no && b.pan == pan && from == b.jang) PanDaegi.Ssugi?.PanWatda(r); }; Jeonseon.Deutgi[74] = (from, r) => { var b = PcNae; int no = r.ReadInt16(); byte pan = r.ReadByte(); if (b != null && b.no == no && b.pan == pan && b.jang == NaB) PanDaegi.Ssugi?.NaeWatda(b.Jari(from), r); };
    }
    static void PcPyoBonae(int to = -1)
    {
        if (!Jeonseon.Itda) return; Jeonseon.Bonae(71, w => { w.Write((byte)0); w.Write((byte)pcDa.Count); foreach (var b in pcDa) { w.Write((short)b.no); w.Write((sbyte)b.jang); w.Write((short)b.don); w.Write(b.ssi); w.Write(b.je); w.Write(b.game); w.Write(b.pan); w.Write(b.igin); w.Write(b.jung); foreach (var j in b.ja) { w.Write((sbyte)j.id); w.Write(j.saek); w.Write(j.igim); w.Write(j.jun); } } }, to);
    }
    static void PcPyoIlgi(BinaryReader r)
    {
        int old = PcNae?.no ?? -1; pcDa.Clear(); int n = r.ReadByte(); for (int i = 0; i < n; i++) { var b = new PcB { no = r.ReadInt16(), jang = r.ReadSByte(), don = r.ReadInt16(), ssi = r.ReadInt32(), je = r.ReadByte(), game = r.ReadByte(), pan = r.ReadByte(), igin = r.ReadSByte(), jung = r.ReadBoolean() }; foreach (var j in b.ja) { j.id = r.ReadSByte(); j.saek = r.ReadByte(); j.igim = r.ReadByte(); j.jun = r.ReadBoolean(); } pcDa.Add(b); } if ((PcNae?.no ?? -1) != old) pcGeul.Clear();
    }
    static void PcSseum(string s, int k) { pcGeul.Add((s, k)); if (pcGeul.Count > 40) pcGeul.RemoveAt(0); }
    static void PcAllim(PcB b, string s, int k = 0) { if (PcNae == b) PcSseum(s, k); if (Jeonseon.Itda) Jeonseon.Bonae(71, w => { w.Write((byte)1); w.Write((short)b.no); w.Write(s); w.Write((byte)k); }); }
    static void PcJjot(string nuga) { if (nuga == "\u0001") { pcAlrim = "강퇴당한 방입니다"; return; } pcAlrim = nuga == "" ? "강퇴당했습니다" : nuga + " 강퇴반사! 내가 강퇴당했습니다"; pcGeul.Clear(); if (one && me) { PcMalhae(Malssi.Get("나", nuga == "" ? "강퇴당함" : "반사당함", "Dongne")); one.NamEol(3, 1.5f); } }
    static void PcMulBonae(int id) { var m = PcM(id); if (id == NaB) { pcBansa = m[0]; pcSupe = m[1]; } else Jeonseon.Bonae(71, w => { w.Write((byte)2); w.Write((byte)m[0]); w.Write((byte)m[1]); }, id); } static int[] PcM(int id) { if (!pcMul.TryGetValue(id, out var m)) pcMul[id] = m = new int[2]; return m; }
    // 부탁. 0 만들기(게임, 제목), 1 들어가기(번호), 2 나가기, 3 준비, 4 시작, 5 강퇴(자리), 6 빈자리 바꾸기(자리), 7 색, 8 내기 돈, 9 제목, 10 사기(무엇), 11 말(무엇), 12 판 끝(이긴 자리)
    public static void PcButak(int op, int a = 0, int b = 0) { if (!Jeonseon.Itda || Jeonseon.Bang) PcHae(NaB, op, a, b); else Jeonseon.Bonae(72, w => { w.Write((byte)op); w.Write(a); w.Write(b); }, Jeonseon.Jang); }
    static void PcNagam(int id, string mal)
    {
        foreach (var b in pcDa.ToArray()) { int j = b.Jari(id); if (j < 0) continue; b.ja[j].id = -1; b.ja[j].jun = false; b.ja[j].igim = 0; if (b.Saram == 0) { pcDa.Remove(b); continue; } if (mal != "") PcAllim(b, PcI(id) + " " + mal); if (b.jang == id) { b.jang = b.ja.First(q => q.id >= 0).id; b.ja[b.Jari(b.jang)].jun = false; PcAllim(b, "방장 " + PcI(b.jang), 1); } }
    }
    static void PcHae(int from, int op, int a, int c)
    {
        var b = pcDa.Find(q => q.Jari(from) >= 0); int na = b?.Jari(from) ?? -1; bool jang = b != null && b.jang == from;
        if (op == 0) { PcNagam(from, "나감"); b = new PcB { no = ++pcNo, game = (byte)Mathf.Clamp(a, 0, PcGame.Length - 1), je = (byte)(c % PcJe.Length), jang = from }; b.ja[0].id = from; pcDa.Add(b); if (from == NaB) pcGeul.Clear(); }
        else if (op == 1) { b = pcDa.Find(q => q.no == a); if (b == null || b.jung || b.Jari(from) >= 0) return; if (b.kkik.TryGetValue(from, out var tk) && Time.unscaledTime < tk) { if (from == NaB) PcJjot("\u0001"); else Jeonseon.Bonae(71, w => { w.Write((byte)3); w.Write("\u0001"); }, from); return; } int j = System.Array.FindIndex(b.ja, q => q.id == -1); if (j < 0) return; PcNagam(from, "나감"); b.ja[j].id = from; b.ja[j].jun = false; b.ja[j].igim = 0; if (from == NaB) pcGeul.Clear(); PcPyoBonae(); PcAllim(b, PcI(from) + " 들어옴"); }
        else if (op == 2) PcNagam(from, "나감");
        else if (b == null) { if (op != 10) return; }
        else if (op == 3) { if (jang || b.jung) return; b.ja[na].jun = !b.ja[na].jun; }
        else if (op == 4) { if (!jang || b.jung) return; if (b.ja.Any(q => q.id >= 0 && q.id != b.jang && !q.jun)) return; if (b.Su < 2) { int n = 0; foreach (var q in b.ja) if (q.id == -1 && n++ < 3) q.id = -2; } b.jung = true; b.pan++; b.igin = -2; b.ssi = Random.Range(1, 1 << 30); }
        else if (op == 5) PcKkik(b, from, a);
        else if (op == 6) { if (!jang || b.jung || a < 0 || a > 7 || b.ja[a].id >= 0) return; b.ja[a].id = b.ja[a].id == -1 ? -2 : b.ja[a].id == -2 ? -3 : -1; b.ja[a].igim = 0; }
        else if (op == 7) { if (b.jung) return; for (int k = 1; k < 8; k++) { int s = (b.ja[na].saek + k) % 8; int o = System.Array.FindIndex(b.ja, q => q.saek == s); if (b.ja[o].id != -1 && b.ja[o].id != -3) continue; b.ja[o].saek = b.ja[na].saek; b.ja[na].saek = (byte)s; break; } }
        else if (op == 8) { if (!jang || b.jung) return; b.don = PcDon[(System.Array.IndexOf(PcDon, b.don) + 1) % PcDon.Length]; foreach (var q in b.ja) q.jun = false; }
        else if (op == 9) { if (jang) b.je = (byte)((b.je + 1) % PcJe.Length); }
        else if (op == 11) PcAllim(b, PcI(from) + ": " + PcMal[Mathf.Clamp(a, 0, PcMal.Length - 1)], 2);
        else if (op == 12) { if (!jang || !b.jung || c != b.pan) return; b.jung = false; b.igin = (sbyte)a; foreach (var q in b.ja) q.jun = false; if (a >= 0 && a < 8) { b.ja[a].igim++; PcAllim(b, PcI(b.ja[a].id) + " 승리", 1); } else PcAllim(b, "비김", 1); }
        if (op == 10) { PcM(from)[Mathf.Clamp(a, 0, 1)]++; PcMulBonae(from); return; } PcPyoBonae();
    }
    // 강퇴. 쫓겨날 애한테 강퇴반사가 있으면 방장이 대신 쫓겨나고 그 애가 방장이 됨. 방장한테 슈퍼방장이 있으면 그것도 안 통함
    static void PcKkik(PcB b, int from, int a)
    {
        if (!PcKkikDoe(b.game) || b.jang != from || b.jung || a < 0 || a > 7) return; int dae = b.ja[a].id; if (dae == from || dae < 0) return; var md = PcM(dae); var mj = PcM(from); int na = dae; string nuga = "";
        if (md[0] > 0 && mj[1] > 0) { mj[1]--; PcMulBonae(from); PcAllim(b, PcI(from) + " 슈퍼방장!", 3); PcAllim(b, PcI(dae) + " 강퇴당함", 3); } else if (md[0] > 0) { md[0]--; PcMulBonae(dae); PcAllim(b, PcI(dae) + " 강퇴반사!", 3); PcAllim(b, PcI(from) + " 강퇴당함", 3); na = from; nuga = PcI(dae); } else PcAllim(b, PcI(dae) + " 강퇴당함", 3);
        b.kkik[na] = Time.unscaledTime + 20; PcNagam(na, ""); if (na == from) { int j = b.Jari(dae); if (b.jang != dae) { b.jang = dae; b.ja[j].jun = false; } } if (na == from) { if (dae == NaB) PcMalhae(Malssi.Get("나", "반사성공", "Dongne")); } if (na == NaB) PcJjot(nuga); else Jeonseon.Bonae(71, w => { w.Write((byte)3); w.Write(nuga); }, na);
    }
    public static void PcPan(byte jong, PcB b, System.Action<BinaryWriter> f, int to) => Jeonseon.Bonae(jong, w => { w.Write((short)b.no); w.Write(b.pan); f(w); }, to);
    // 시험(dongS=pcb). 창마다 다른 자리에 앉아서 방 만들고 들어가고 준비하고 시작. dongW에 reflect면 강퇴반사, super면 슈퍼방장까지
    public static int pcbN = 2, pcbPan = 2; public static string PcbW => dongW; IEnumerator PcSiheom()
    {
        yield return new WaitForSeconds(2 + Mathf.Max(0, Jeonseon.Na) * .5f); Meok.robot = true; Orak.Quit = 1e9f; PanBa.next = pcbG; StartCoroutine(PcMeoriBogi()); if (pcbNaga > 0) StartCoroutine(PcNagaBogi()); var l = every.OfType<Orak>().Where(o => o.body == "pcd" && !o.player).OrderBy(o => (o.transform.position - Ch.V(-.38f, .4f)).sqrMagnitude).ToList(); Note($"빈 컴퓨터 {l.Count}"); Purse.Money(3000); var q = l[Mathf.Max(0, Jeonseon.Na) % l.Count]; dnGo = true; me.Put(Gil.Near(q.stand), 0); yield return new WaitForSeconds(.5f); yield return boy.Run(q); Note($"일어남 돈 {Purse.Won}"); dnGo = false;
    }
    /* 시험. 앉아서 하는데 누구 머리가 카메라 코앞에 오면 적음 */ IEnumerator PcMeoriBogi() { float w = 0; while (true) { yield return new WaitForEndOfFrame(); if ((w -= Time.deltaTime) > 0 || !boy.cam || !boy.cam.shooting) continue; var c = Camera.main.transform; foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) { if (!f.HeadBone) continue; var h = f.HeadBone.position + Vector3.up * .12f; float d = (h - c.position).magnitude, z = Vector3.Dot(h - c.position, c.forward); if (d < .42f && z > -.10f) { w = .5f; Note($"머리 {f.name} 나 {f == me.folk} 거리 {d:0.00} 앞 {z:0.00} 숙임 {f.lean:0} 몸 {me.act.name} 말 {f.transform.InverseTransformPoint(h):0.00}"); } } } }
    /* 시험. 방을 맡은 애가 판 도중에 그만두면 다음 애가 이어서 돌리나 */ public static float pcbNaga; IEnumerator PcNagaBogi() { while (!(PcNae is { } b && b.jung && b.jang == NaB)) yield return null; yield return new WaitForSeconds(pcbNaga); Note("방장이 나감"); PcButak(2); yield return new WaitForSeconds(1); foreach (var b in pcDa) Note($"방 {b.no} 방장 {b.jang} 하는 중 {b.jung} 사람 {b.Saram}"); }
    public static int pcbG;
}
#endif
