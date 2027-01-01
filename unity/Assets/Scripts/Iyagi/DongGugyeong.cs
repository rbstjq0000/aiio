using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 둘이 하는 놀이를 옆에서 구경하기. 몸은 관절이 통째로 오니(NamMom) 벌써 보이고, 여기서는 판에 놓인 것만 챙김. 걸어 다니며 아무 데서나 봄
// 하는 쪽 방장이 판에 놓인 것 자리를 1초에 스무 번 적어 보내고(편지 55), 보는 쪽은 같은 놀이 자리에 겉모습만 세움. 규칙은 안 돌림. 중간에 와도 그 순간부터 보임
// 놀이마다 IGugyeong만 채우면 됨. 구경꾼은 판에 안 들어가게 밀려나고, 하는 사람 눈을 가리면 Garim이 비쳐 보이게 함
public struct GwanJeom { public Transform t; public int kind; public sbyte son; public Vector2 mo; }      // son은 -1이면 판 위, 0이면 방장 손, 1이면 상대 손. mo는 물건마다 쓰는 숫자 둘(종이 휜 만큼 같은 것)
public interface IGugyeong { void Gwan(List<GwanJeom> l); GameObject GwanMal(int kind); void GwanMat(GameObject g, Vector2 mo); int GwanSu(int w); float GwanBan { get; } }

#if EOL
public partial class Iyagi
{
    class GuMul { public GameObject g; public int kind; public sbyte son = -9; public Vector3 p; public Quaternion q; public Vector2 mo, moN; public bool bo; }
    class GuPan { public int jang, foe, jari, naeWho = -1, naeDon; public bool yeol; public readonly Dictionary<int, (int who, int won)> geon = new Dictionary<int, (int, int)>(); public int Hap(int w) { int s = 0; foreach (var g in geon.Values) if (g.who == w) s += g.won; return s; } public readonly int[] su = new int[2]; public readonly Dictionary<int, GuMul> l = new Dictionary<int, GuMul>(); public float t; }
    static readonly Dictionary<int, GuPan> guDa = new Dictionary<int, GuPan>(); static readonly List<GwanJeom> guL = new List<GwanJeom>(); static readonly Dictionary<Transform, int> guBeon = new Dictionary<Transform, int>();
    Jari guNae; int guFoe; float guT;      // 내가 방장으로 하는 판

    static IGugyeong GuNol(Jari j) => j.d as IGugyeong; static Transform GuStage(Jari j) => j.d is Duel u ? u.stage : j.d is Ddak k ? k.stage : null;
    static void GuGeolgi()
    {
        void Ppae(int id) { var l = new List<int>(); foreach (var g in guDa) if (g.Key == id || g.Value.foe == id) l.Add(g.Key); foreach (int k in l) GuChiugi(k); } Jeonseon.Gasseo += Ppae; Jeonseon.Kkeunkim += () => { foreach (int k in new List<int>(guDa.Keys)) GuChiugi(k); };
        Jeonseon.Deutgi[55] = (from, r) =>
        {
            int ji = r.ReadSByte(), foe = r.ReadSByte(); if (ji < 0 || !one || one.namYeogi == "" || !nam.TryGetValue(from, out var n) || n.jangso != one.namYeogi || ji >= one.moimJari.Count) { GuChiugi(from); return; } if (foe == Jeonseon.Na) return;
            var j = one.moimJari[ji]; var d = GuNol(j); var st = GuStage(j); if (d == null || !st) return; if (j.d is Duel du && !du.sijak) { if (!guKkae.Contains(du)) { guKkae.Add(du); one.StartCoroutine(GuKkaeugi(du)); } return; } if (!guDa.TryGetValue(from, out var p) || p.jari != ji) { GuChiugi(from); guDa[from] = p = new GuPan { jang = from, jari = ji }; Note($"구경 시작 {j.x.name} {Time.time:0}"); } p.foe = foe; p.t = 0; p.su[0] = r.ReadInt16(); p.su[1] = r.ReadInt16(); foreach (var q in p.l.Values) q.bo = false;
            for (int c = r.ReadByte(); c > 0; c--)
            {
                int key = r.ReadInt16(), kind = r.ReadInt32(); sbyte son = r.ReadSByte(); var v = r.V3(); var qt = r.Qt(); var mo = new Vector2(r.ReadSingle(), r.ReadSingle()); if (p.l.TryGetValue(key, out var g) && g.kind != kind) { Destroy(g.g); p.l.Remove(key); g = null; } if (g == null) { p.l[key] = g = new GuMul { g = d.GwanMal(kind), kind = kind }; g.g.name = "구경 " + g.g.name; }
                if (g.son != son) { g.son = son; var b = son < 0 ? null : NamB(son == 0 ? from : foe); g.g.transform.SetParent(son < 0 || !b || !b.folk ? st : b.folk.palm, false); g.g.transform.localPosition = v; g.g.transform.localRotation = qt; g.mo = mo; } g.p = v; g.q = qt; g.moN = mo; g.bo = true;
            }
            var na = new List<int>(); foreach (var q in p.l) if (!q.Value.bo) { Destroy(q.Value.g); na.Add(q.Key); } foreach (int k in na) p.l.Remove(k);
        };
    }
    // 아직 한 번도 안 켠 놀이는 물건이 없음. 사람은 안 보이게 하고 잠깐 켰다 끔
    static readonly HashSet<Duel> guKkae = new HashSet<Duel>();
    static IEnumerator GuKkaeugi(Duel d) { var h = d.him ? d.him.gameObject : null; bool was = h && h.activeSelf; var l = new List<Renderer>(); if (h && !was) { foreach (var r in h.GetComponentsInChildren<Renderer>(true)) if (r.enabled) { r.enabled = false; l.Add(r); } h.SetActive(true); } d.enabled = true; for (int i = 0; i < 3 && d && !d.sijak; i++) yield return null; if (d && !d.Nollim) d.enabled = false; if (h && !was && !(d && d.Nollim)) h.SetActive(false); foreach (var r in l) if (r) r.enabled = true; }
    static void GuChiugi(int id) { if (!guDa.TryGetValue(id, out var p)) return; Note($"구경 치움 {id} {Time.time:0} {p.t:0.0}"); if (p.naeDon > 0) { Purse.Money(p.naeDon); p.naeDon = 0; if (Jeonseon.Itda) Jeonseon.Bonae(70, w => w.Write((byte)3), id); } foreach (var g in p.l.Values) if (g.g) Destroy(g.g); guDa.Remove(id); }

    // ── 구경꾼 걸기(편지 70) ── 0 나 여기 걸래(누구, 얼마까지), 1 지금 걸린 것, 2 끝(이긴 쪽), 3 빼 줘. 셈은 판을 연 쪽이 하고, 돈은 저마다 제 것만 움직임
    // 15초 지나 점수가 났거나 25초가 지나면 마감. 맞힌 애들끼리 건 만큼 나눠 가짐. 한쪽에만 걸렸거나 도중에 깨지면 도로 가져감
    const int GuMax = 300; static GuPan guJang; static int guSu0; static float guGT;
    static void GuGeonBonae() { var g = guJang; if (g == null || !MulBo_) return; Jeonseon.Bonae(70, w => { w.Write((byte)1); w.Write(g.yeol); w.Write((byte)g.geon.Count); foreach (var q in g.geon) { w.Write((sbyte)q.Key); w.Write((sbyte)q.Value.who); w.Write((short)q.Value.won); } }); }
    static void GuGeonGeolgi()
    {
        guJang = null; Jeonseon.Gasseo += id => { if (guJang != null && guJang.geon.Remove(id)) GuGeonBonae(); };
        Jeonseon.Deutgi[70] = (from, r) =>
        {
            byte k = r.ReadByte(); if (k == 0) { int who = r.ReadSByte(), won = r.ReadInt16(); if (guJang == null || !guJang.yeol || from == guJang.foe || won < 100 || won > GuMax) { GuGeonBonae(); return; } guJang.geon[from] = (who, won); GuGeonBonae(); return; }
            if (k == 3) { if (guJang != null && guJang.geon.Remove(from)) GuGeonBonae(); return; } guDa.TryGetValue(from, out var p); if (k == 1)
            {
                bool yeol = r.ReadBoolean(); var l = new Dictionary<int, (int, int)>(); for (int n = r.ReadByte(); n > 0; n--) { int id = r.ReadSByte(), w = r.ReadSByte(), won = r.ReadInt16(); l[id] = (w, won); } if (p == null) { if (l.ContainsKey(Jeonseon.Na)) Jeonseon.Bonae(70, w => w.Write((byte)3), from); return; }
                p.yeol = yeol; p.geon.Clear(); foreach (var q in l) p.geon[q.Key] = q.Value; int nae = l.TryGetValue(Jeonseon.Na, out var m) ? m.Item2 : 0; if (nae != p.naeDon) { Purse.Money(p.naeDon - nae); if (nae > p.naeDon && one && one.boy) Sfx.Play(one.boy.ear, "coin", .45f, 1.1f); p.naeDon = nae; p.naeWho = nae > 0 ? m.Item1 : -1; }
            }
            else if (k == 2 && p != null) GuSem(p, r.ReadSByte());
        };
    }
    static void GuSem(GuPan p, int igin)
    {
        p.yeol = false; if (p.naeDon <= 0) { p.geon.Clear(); return; } int a = p.Hap(0), b = p.Hap(1), on = p.naeDon; if (igin < 0 || a == 0 || b == 0) { Purse.Money(on); Note($"구경 걸기 도로 {on}"); } else if (p.naeWho == igin) { on = Mathf.RoundToInt((a + b) * (float)p.naeDon / (igin == 0 ? a : b) / 10) * 10; Purse.Money(on); Note($"구경 걸기 땀 {p.naeDon} -> {on}"); if (one && one.boy) { Sfx.Play(one.boy.ear, "coin", .7f); one.DnMalhae(me, Malssi.Get("나", "구경 땀", "Dongne")); if (me.jit) me.jit.Bump(Vector3.up, .35f); one.NamEol(2, 2); } } else { Note($"구경 걸기 잃음 {p.naeDon}"); if (one && one.boy) { one.DnMalhae(me, Malssi.Get("나", "구경 잃음", "Dongne")); one.NamEol(4, 2); } }
        p.naeDon = 0; p.naeWho = -1; p.geon.Clear();
    }
    void GuGeolgi_(GuPan p, int who) { if (!p.yeol || p.naeWho >= 0 && p.naeWho != who) return; int won = p.naeDon + 100; if (won > GuMax) return; if (Purse.Won < 100) { if (me.jit) me.jit.Play("뒤적", .8f); return; } Jeonseon.Bonae(70, w => { w.Write((byte)0); w.Write((sbyte)who); w.Write((short)won); }, p.jang); }

    void GuSijak(Jari j, int foe) { guNae = j; guFoe = foe; guBeon.Clear(); guT = 0; guJang = new GuPan { jang = Jeonseon.Na, foe = foe, yeol = true }; guSu0 = int.MinValue; GuGeonBonae(); }
    void GuKkeut(int igin = -1) { if (guNae == null) return; if (guJang != null) { Jeonseon.Bonae(70, w => { w.Write((byte)2); w.Write((sbyte)igin); }); guJang = null; } guNae = null; Jeonseon.Bonae(55, w => { w.Write((sbyte)-1); w.Write((sbyte)-1); }); }
    static readonly Dictionary<int, int> namJari = new Dictionary<int, int>();      // 마주 앉아 뭘 걸지 고르는 중인 자리. 아직 판이 안 떠서 guDa에는 없음
    bool GuMeonjeo(Jari j, int jang) { foreach (var q in namJari) if (q.Key < jang && q.Value < moimJari.Count && moimJari[q.Value] == j && NamB(q.Key)) return true; foreach (var p in guDa.Values) if (p.jari < moimJari.Count && moimJari[p.jari] == j) return true; return false; }      // 두 쌍이 한꺼번에 같은 자리를 잡으면 번호 작은 쪽
    bool GuBappa(Jari j) { foreach (var q in namJari) if (q.Key != namDae && q.Value < moimJari.Count && moimJari[q.Value] == j && NamB(q.Key)) return true; foreach (var p in guDa.Values) if (p.jari < moimJari.Count && moimJari[p.jari] == j) return true; return false; }      // 누가 벌써 하고 있는 자리

    static bool GuHana(int id) { foreach (var p in guDa.Values) if (p.jang == id || p.foe == id) return true; return false; }      // 놀이 중인 사람은 툭 못 침

    void GuT(float dt)
    {
        if (guNae != null && (guT -= dt) <= 0 && Jeonseon.Saram.Count > 1 && GuNol(guNae) is { } d)
        {
            guT = Mathf.Max(guT + .05f, 0); guL.Clear(); d.Gwan(guL); int sh = d.GwanSu(0) * 1000 + d.GwanSu(1); if (guSu0 == int.MinValue) guSu0 = sh; if (guJang != null) { guJang.t += .05f; if (guJang.yeol && (guJang.t > 25 || guJang.t > 15 && sh != guSu0)) { guJang.yeol = false; GuGeonBonae(); } else if ((guGT -= .05f) <= 0) { guGT = 1; GuGeonBonae(); } } int ji = moimJari.IndexOf(guNae); Jeonseon.Bonae(55, w => { w.Write((sbyte)ji); w.Write((sbyte)guFoe); w.Write((short)d.GwanSu(0)); w.Write((short)d.GwanSu(1)); w.Write((byte)guL.Count); foreach (var g in guL) { if (!guBeon.TryGetValue(g.t, out int k)) guBeon[g.t] = k = guBeon.Count; w.Write((short)k); w.Write(g.kind); w.Write(g.son); w.Sseu(g.t.localPosition); w.Sseu(g.t.localRotation); w.Write(g.mo.x); w.Write(g.mo.y); } });
        }
        List<int> na = null; foreach (var p in guDa.Values)
        {
            if ((p.t += dt) > 3 || p.jari >= moimJari.Count) { (na ??= new List<int>()).Add(p.jang); continue; } var j = moimJari[p.jari]; var n = GuNol(j); float k = 1 - Mathf.Exp(-dt * 22); foreach (var g in p.l.Values) { if (!g.g) continue; var t = g.g.transform; if ((t.localPosition - g.p).sqrMagnitude > .25f) t.localPosition = g.p; else t.localPosition = Vector3.Lerp(t.localPosition, g.p, k); t.localRotation = Quaternion.Slerp(t.localRotation, g.q, k); g.mo = Vector2.Lerp(g.mo, g.moN, k); n.GwanMat(g.g, g.mo); }
            for (int i = 0; i < 2; i++) { var b = NamB(i == 0 ? p.jang : p.foe); if (b) { int h = p.Hap(i); boy.talk.Pyo(b.Top + Vector3.up * .34f, p.su[i] + (i == 0 ? "" : " ") + (h > 0 ? $"   {h}원" : "")); } } GuMil(j, n, dt);
        }
        if (na != null) foreach (int i in na) GuChiugi(i);
    }
    // ── 쪼그려 앉아 구경하기 ── 카메라가 판을 가운데 두고 빙 돎. 마우스로 사방, 휠로 가까이. A랑 D로 돈을 걸고, 앞뒤 글쇠나 E면 일어남
    GuPan guBol; bool GuE(Vector3 p)
    {
        foreach (var g in guDa.Values) { if (g.jari >= moimJari.Count) continue; var j = moimJari[g.jari]; var c = GuStage(j).position; if (Ground(c - p).magnitude > GuNol(j).GwanBan + .9f) continue; dnWi = true; boy.talk.Mark(p + Vector3.up * 1.55f, "E", "앉아서 구경"); if (!Pad.Use && !guBot) return false; guBot = false; StartCoroutine(GuBogi(g, c)); return true; } return false;
    }
    bool guBot; public static int guS;
    IEnumerator GuBogi(GuPan p, Vector3 c)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); void Geulsoe() { string f = nollaPan == p.jang ? "한마디" : "놀래키기"; if (p.yeol) DnKeys("A D", "백 원 걸기", "F", f, "E", "일어나기"); else DnKeys("마우스", "둘러보기", "F", f, "E", "일어나기"); } Geulsoe(); bool gn = false; var cam = boy.cam; var t0 = cam.target; var aim = cam.aim; float dist = cam.dist, yaw = cam.yaw; var li = cam.distLimit; bool lo = cam.locked; var nun = new GameObject("구경 눈").transform; nun.position = c; cam.target = nun; cam.aim = new Vector3(0, .36f, 0); cam.distLimit = new Vector2(.8f, 4); cam.dist = 2.4f; cam.pitch = 32; cam.locked = false; me.Turn(Yaw_(Ground(c - me.transform.position))); yield return new WaitForSeconds(.15f); me.Body("쪼그림"); guBol = p; float mal = 0;
        for (float t = 0; dong && boy && guDa.ContainsValue(p) && !TteHaneun; t += Time.deltaTime) {
            me.Look(c); Garim.Bom(c + Vector3.up * .05f); mal -= Time.deltaTime; Geulsoe(); float ox = Pad.Move.x, oy = Pad.Move.y; if (t > .4f && (Pad.Use || Mathf.Abs(oy) > .4f || Pad.Back)) break;
            if (Mathf.Abs(ox) < .3f) gn = false; else if (!gn && t > .4f) { gn = true; var ja = NamB(p.jang); var fo = NamB(p.foe); if (ja && fo) GuGeolgi_(p, (boy.cam.transform.InverseTransformPoint(ja.Top).x < boy.cam.transform.InverseTransformPoint(fo.Top).x) == (ox < 0) ? 0 : 1); } if ((Pad.Jit || bot && t > 2) && mal <= 0) { mal = bot ? 8 : 1.1f; if (nollaPan != p.jang && t > 1) NollaeGi(p); else DnMalhae(me, Malssi.Get("나", "응원", "Dongne")); if (me.jit) me.jit.Bump(Vector3.up, .12f); } yield return null; }
        guBol = null; if (nun) Destroy(nun.gameObject); if (!boy || !me) yield break; cam.target = t0; cam.aim = aim; cam.distLimit = li; cam.dist = dist; cam.locked = lo; me.Rise(); DnKeys(); Free(); cam.yaw = Mathf.Abs(Mathf.DeltaAngle(cam.yaw, me.transform.eulerAngles.y)) < 1 ? yaw : cam.yaw; dnGo = false;
    }
    // 판 둘레에서 밀어냄
    void GuMil(Jari j, IGugyeong n, float dt)
    {
        if (!me || dnNolda || black || guBol != null) return; var c = GuStage(j).position; var d = me.transform.position - c; if (Mathf.Abs(d.y) > 1.2f) return; d.y = 0; float r = n.GwanBan - d.magnitude; if (r <= 0) return; if (d.sqrMagnitude < .0001f) d = Vector3.back; var v = d.normalized * Mathf.Min(r, 2.4f * dt + r * dt * 6); if (me.cc && me.cc.enabled) me.cc.Move(v); else me.transform.position += v;
    }
}
#endif
