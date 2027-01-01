#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 칠판 같이 쓰기. 누가 그은 토막이 모두한테 가서 똑같이 그려짐(그리는 것은 Matdae/Chilpan.cs). 늦게 들어온 애한테는 방장이 여태 그린 것을 다 보냄
// 편지 68: 0 방금 그은 것들, 1 여태 그린 것, 2 의자 자리
public partial class Iyagi
{
    static readonly List<Geut> chilHam = new List<Geut>(); static float chilBT, soreumT;
    static void GeutSseu(System.IO.BinaryWriter w, Geut g) { w.Write(g.mo); w.Write(g.sae); w.Write(g.him); w.Write(g.hae); w.Write(g.x0); w.Write(g.y0); w.Write(g.x1); w.Write(g.y1); }
    static Geut GeutIlgi(System.IO.BinaryReader r) => new Geut { mo = r.ReadByte(), sae = r.ReadByte(), him = r.ReadByte(), hae = r.ReadByte(), x0 = r.ReadUInt16(), y0 = r.ReadUInt16(), x1 = r.ReadUInt16(), y1 = r.ReadUInt16() };
    static void ChilGeolgi()
    {
        Jeonseon.Wasseo += id => { if (!Jeonseon.Bang) return; var j = BunpilPan.jeok; for (int k = 0; k < j.Count; k += 4000) { int a = k, n = Mathf.Min(4000, j.Count - k); Jeonseon.Bonae(68, w => { w.Write((byte)1); w.Write((ushort)n); for (int i = 0; i < n; i++) GeutSseu(w, j[a + i]); }, id); } Jeonseon.Bonae(68, w => { w.Write((byte)2); w.Write(Chilpan.uija); }, id); };
        Jeonseon.Gasseo += id => { if (BunpilJwi.nam.TryGetValue(id, out var b)) { if (b) Destroy(b.gameObject); BunpilJwi.nam.Remove(id); } };
        Jeonseon.Deutgi[68] = (from, r) =>
        {
            int mo = r.ReadByte(); if (mo == 2) { float x = r.ReadSingle(); if (Chilpan.one) Chilpan.one.Uija(x); else Chilpan.uija = x; return; }
            int n = r.ReadUInt16(); var b = mo == 0 && one && Chilpan.one && NamB(from) ? ChilNam(from) : null; for (int i = 0; i < n; i++) { var g = GeutIlgi(r); BunpilPan.Neotgi(g); if (b) b.Watda(g, null); if (g.mo == 3 && b) one.ChilSoreum(NamB(from)); }
        };
    }
    static BunpilJwi ChilNam(int id) { if (BunpilJwi.nam.TryGetValue(id, out var b) && b) return b; return BunpilJwi.nam[id] = BunpilJwi.New(Chilpan.one.transform); }
    static void ChilSaero() { BunpilPan.Biugi(); Chilpan.uija = -1.25f; Chilpan.meok = 0; Chilpan.bonae = null; Chilpan.uijaBonae = null; Chilpan.kkiik = null; chilHam.Clear(); }
    void ChilT(float dt)
    {
        if (Chilpan.bonae == null) { Chilpan.bonae = g => { if (Jeonseon.Itda) chilHam.Add(g); }; Chilpan.uijaBonae = x => Jeonseon.Bonae(68, w => { w.Write((byte)2); w.Write(x); }); Chilpan.kkiik = () => one?.ChilSoreum(null); Chilpan.uijaWi = () => { foreach (var n in nam.Values) if (n.b && n.b.transform.position.y > Here_ + .25f && Ground(n.b.transform.position - Ch.V(Chilpan.uija, 3.9f)).magnitude < .5f) return true; return false; }; }
        soreumT -= dt; if (chilHam.Count == 0 || (chilBT -= dt) > 0) return; chilBT = .05f; var l = chilHam.ToArray(); chilHam.Clear(); Jeonseon.Bonae(68, w => { w.Write((byte)0); w.Write((ushort)l.Length); foreach (var g in l) GeutSseu(w, g); });
    }
    // 끼익 소리. 가까이 있는 애들은 다 움찔
    void ChilSoreum(Baeu b) { if (!me || soreumT > 0 || b && Ground(b.transform.position - me.transform.position).magnitude > 6) return; soreumT = 4; if (b && me.jit && free && !dnGo) me.jit.Play("움찔"); NamEol(3, 1.2f); if (Random.value < .5f) DnMalhae(me, Malssi.Get("나", b ? "끼익남" : "끼익", "Dongne"), 3); }
    // 시험(dongW=son). 진짜 마우스처럼 움직여서 글씨 쓰기. 바보라고 쓰고, 빨리 동그라미 치고, 오른쪽으로 길게 물결
    IEnumerator ChilSon()
    {
        yield return new WaitForSeconds(1.6f); var x = new Vector2(0, 0); float gap = 0; IEnumerator Ga(Vector2 to, bool nul, float v) { while ((to - x).magnitude > .5f) { var n = Vector2.MoveTowards(x, to, v * Time.unscaledDeltaTime); var q = new Vector2(Mathf.Round(n.x), Mathf.Round(n.y)); IyTest.Mouse_(q - x, nul); x = q; gap += Time.unscaledDeltaTime; yield return null; if ((to - q).magnitude < 1.5f) break; } IyTest.Mouse_(Vector2.zero, nul); yield return null; }
        IEnumerator Seon(float v, params float[] p) { yield return Ga(new Vector2(p[0], p[1]), false, 900); for (int i = 2; i < p.Length; i += 2) yield return Ga(new Vector2(p[i], p[i + 1]), true, v); IyTest.Mouse_(Vector2.zero, false); yield return null; yield return null; }
        yield return Seon(500, -60, 60, -60, -10); yield return Seon(500, -20, 60, -20, -10, -60, -10); yield return Seon(500, -60, 25, -20, 25); yield return Seon(600, 5, 65, 5, -20); yield return Seon(400, 5, 25, 25, 25);
        yield return Seon(500, 60, 60, 60, 20); yield return Seon(500, 105, 60, 105, 20, 60, 20); yield return Seon(500, 60, 40, 105, 40); yield return Seon(400, 82, 20, 82, -5); yield return Seon(600, 45, -5, 120, -5);
        yield return Ga(new Vector2(210, 30), false, 900); var c = x - new Vector2(40, 0); for (float a = 0; a < 12.6f; a += 14 * Time.unscaledDeltaTime) { var q = c + new Vector2(Mathf.Round(Mathf.Cos(a) * 40), Mathf.Round(Mathf.Sin(a) * 40)); IyTest.Mouse_(q - x, true); x = q; yield return null; } IyTest.Mouse_(Vector2.zero, false); yield return null;
        yield return Ga(new Vector2(-60, -60), false, 900); for (float u = 0; u < 1; u += Time.unscaledDeltaTime / 1.6f) { var q = new Vector2(Mathf.Round(-60 + 420 * u), Mathf.Round(-60 + 18 * Mathf.Sin(u * 50))); IyTest.Mouse_(q - x, true); x = q; yield return null; } IyTest.Mouse_(Vector2.zero, false); yield return new WaitForSeconds(1); IyTest.Keys(Key.D); for (float u = 0; u < 1; u += Time.unscaledDeltaTime / 1.3f) { IyTest.Mouse_(new Vector2(0, Mathf.Round(6 * Mathf.Sin(u * 60))), true); yield return null; } IyTest.Keys(); IyTest.Mouse_(Vector2.zero, false); yield return new WaitForSeconds(3);
        IyTest.Mouse_(Vector2.zero, false, 0, true); yield return null; for (float u = 0; u < 1; u += Time.unscaledDeltaTime / .9f) { IyTest.Mouse_(new Vector2(Mathf.Round(-420 * Time.unscaledDeltaTime / .9f), 0), false, 0, true); yield return null; } IyTest.Mouse_(Vector2.zero, false); yield return new WaitForSeconds(2.5f); yield return IyTest.Tap(Key.E); Note("손으로 그리기 끝");
    }
    // 시험(dongS=chil). 창마다 자리를 달리해서 같이 그림. dongW가 wi면 의자 위
    IEnumerator ChilSiheom()
    {
        yield return new WaitForSeconds(2.5f + Mathf.Max(0, Jeonseon.Na) * .8f); Meok.robot = true; Chilpan q = null; foreach (var x in every) if (x is Chilpan c) q = c; if (!q) { Note("칠판 없음"); yield break; } float bx = dongW == "wi" ? Chilpan.uija : Jeonseon.Na <= 0 ? -.55f : Jeonseon.Na == 1 ? .55f : -1.7f; dnGo = true; me.Put(Ch.V(bx, 3.3f) + Vector3.up * Here_, 180); boy.cam.yaw = 180; boy.cam.Jump(); yield return new WaitForSeconds(.5f); Note($"어깨 {me.act.Eokkae(0).y - me.transform.position.y:0.00} 팔 {me.act.Pal:0.00}"); Note($"칠판 시작 {q.Far(me.transform.position):0.00} {q.word} 적힌 것 {BunpilPan.jeok.Count}"); if (dongW == "son") { Meok.robot = false; StartCoroutine(ChilSon()); } yield return boy.Run(q); int h = 17; foreach (var g in BunpilPan.jeok) h += g.x0 * 7 + g.y1 * 3 + g.mo; Note($"칠판 끝 적힌 것 {BunpilPan.jeok.Count} 맞추기 {h} 걷기 {free}"); dnGo = false; yield return new WaitForSeconds(6); h = 17; foreach (var g in BunpilPan.jeok) h += g.x0 * 7 + g.y1 * 3 + g.mo; long su = 0; if (BunpilPan.px != null) foreach (var p in BunpilPan.px) su += p.a; Note($"칠판 다시 {BunpilPan.jeok.Count} 맞추기 {h} 묻은 것 {su / 255}");
    }
}
#endif
