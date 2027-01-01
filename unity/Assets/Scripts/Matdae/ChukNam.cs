using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 손가락 축구를 사람끼리. 공 셈은 방장이 하고 들어온 쪽은 받은 대로 그림(판은 반 바퀴 돌려서). 내 손가락은 늦지 않게 제 컴퓨터에서 바로 움직임
// 편지: 1 손가락 자리, 4 준비, 5 찼다, 6 쭉 뻗음, 20 판 모양(1초에 60번)
public partial class Chuk : IGugyeong
{
    bool namJun; float namT, namGan; Vector2 namTo; bool Kkok => nam != null && nam.geoul;
    void NamSae() { namT = namGan = 0; namJun = golSseum = false; namOn.Clear(); nam.heu.Clear(); nam.jagi = 1 / 60f; namTo = r.s[1].p; }
    void NamCha(Vector2 way, float se, bool ttui, float hw) { if (nam != null && Kkok) nam.Il(5, w => { nam.Jeom(w, r.s[0].p); nam.Jeom(w, way); w.Write(se); w.Write(ttui); w.Write(hw); }); } void NamPpeot(Vector2 way) { if (nam != null && Kkok) nam.Il(6, w => nam.Jeom(w, way)); }
    void NamBom()
    {
        if (nam == null) return; while (nam.il.Count > 0) { var (j, q) = nam.il.Peek(); if (j == 4) { if (namJun) break; nam.il.Dequeue(); namJun = true; } else if (j == 5) { nam.il.Dequeue(); var p = nam.Jeom(q); var way = nam.Jeom(q); float se = q.ReadSingle(); bool tt = q.ReadBoolean(); float hw = q.ReadSingle(); if (live) { if ((p - r.s[1].p).magnitude < .05f) r.s[1].p = p; if (r.Dat(1, .008f) && r.Cha(1, way, se, tt, hw, .008f)) dari[1].Cha(way, r.b); } } else if (j == 6) { nam.il.Dequeue(); var way = nam.Jeom(q); if (live) r.Ppeotgi(1, way); } else { nam.il.Dequeue(); nam.eogeut++; } }
    }
    void NamHaru(float dt)
    {
        var q = r.s[0]; nam.Son(Kkok ? q.p : q.p, q.balb ? 1 : 0, q.way.y, dt); if (!Kkok) { NamBom(); if (nam.bom) { namTo = nam.son; var h = r.s[1]; h.to = h.p + Vector2.ClampMagnitude(namTo - h.p, .07f); h.balb = nam.a > .5f; } return; } NamBom();
        namGan += dt; while (nam.heu.Count > 0) { float tt = nam.heu.Peek().t; if (tt > namGan + .001f && nam.heu.Count < 6) break; if (tt > namGan) namGan = tt; NamIlgi(nam.heu.Dequeue().r); if (r.gol >= 0) break; } if (r.gol < 0) b1 = Vector2.Lerp(b1, r.b, 1 - Mathf.Exp(-45 * dt)); else b1 = r.b; if ((b1 - r.b).magnitude > .05f) b1 = r.b;
    }
    void NamBonae()
    {
        if (Kkok || (namT -= Time.deltaTime) > 0 && r.gol < 0 && clock > 0) return; if (!live && r.gol < 0) return; namT = 1 / 60f; namGan += 1 / 60f; if (golSseum && r.gol >= 0) return; golSseum = r.gol >= 0; nam.Il(20, w => { w.Write(namGan); w.Write(clock); nam.Jeom(w, r.b); nam.Jeom(w, r.bv); w.Write(r.bh); w.Write((sbyte)r.mine); w.Write((sbyte)r.gol); foreach (var q in r.s) { nam.Jeom(w, q.p); nam.Jeom(w, q.v); nam.Jeom(w, q.way); w.Write(q.pp); w.Write(q.swim); w.Write(q.eol); w.Write(q.balb); } w.Write((byte)Mathf.Min(namOn.Count, 20)); for (int i = 0; i < namOn.Count && i < 20; i++) { var e = namOn[i]; w.Write((byte)e.k); w.Write((sbyte)e.w); nam.Jeom(w, e.at); w.Write(e.se); } }); namOn.Clear();
    }
    bool golSseum; readonly List<ChukRule.Ev> namOn = new List<ChukRule.Ev>();
    void NamIlgi(BinaryReader q)
    {
        sbyte B(sbyte v) => v < 0 ? v : (sbyte)(1 - v); clock = q.ReadSingle(); r.b = nam.Jeom(q); r.bv = nam.Jeom(q); r.bh = q.ReadSingle(); r.mine = B(q.ReadSByte()); int g = B(q.ReadSByte()); for (int k = 0; k < 2; k++) { var s = r.s[1 - k]; var p = nam.Jeom(q); var v = nam.Jeom(q); var way = nam.Jeom(q); float pp = q.ReadSingle(), sw = q.ReadSingle(), eo = q.ReadSingle(); bool ba = q.ReadBoolean(); if (k == 0) { s.p = p; s.v = v; s.way = way; s.pp = pp; s.swim = sw; s.balb = ba; s.eol = eo; } else { var o = p - s.p; s.p += o.magnitude > .035f ? o : o * .08f; if (eo > s.eol + .05f) { s.eol = eo; s.v = v; s.pp = 0; } } }
        for (int n = q.ReadByte(); n > 0; n--) { var e = new ChukRule.Ev { k = (ChukRule.Kind)q.ReadByte(), w = B(q.ReadSByte()), at = nam.Jeom(q), se = q.ReadSingle() }; if (e.k == ChukRule.Kind.Cha && e.w == 1 && e.se > .2f) dari[1].Cha(r.bv, r.b); if (e.w != 0 || e.k != ChukRule.Kind.Ppeot && (e.k != ChukRule.Kind.Cha || e.se <= .2f)) r.evs.Add(e); } r.gol = g;
    }

    public void Gwan(List<GwanJeom> l) { for (int i = 0; i < nori.Count; i++) if (nori[i] && nori[i].gameObject.activeSelf) l.Add(new GwanJeom { t = nori[i], kind = i, son = -1 }); }
    public GameObject GwanMal(int k) { var g = Instantiate(nori[k].gameObject); g.SetActive(true); return g; } public void GwanMat(GameObject g, Vector2 mo) { } public int GwanSu(int w) => score[w]; public float GwanBan => .95f;
}
