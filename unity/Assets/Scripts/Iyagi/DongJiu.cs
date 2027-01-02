#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 떼 놀이: 지우개 따먹기. 교실 책상 하나에 둘에서 넷. 모은 애(장) 컴퓨터가 지우개를 굴리고(JiuJang) 판을 통째로 보냄. 나머지는 어디를 겨누고 언제 쳤는지만 보냄
// 판(Han)에서 mu는 앉은 사람 수, 저마다 jeom이 앉은 자리 번호. 편지: 87 판, 88 겨눈 쪽이랑 치기. 안 낀 애도 판을 그대로 받아 그려서 옆에 서서 구경함
public partial class Iyagi
{
    static JiuJang jiuJ; static JiuRule jiuR; static int jiuDan, jiuIgin; static float jiuNam, jiuBoT, jiuNaT = -9, jiuGyT; static readonly Vector2[] jiuGy = { Vector2.right, Vector2.left, Vector2.right, Vector2.left }; static JiuPan jiuPan; static global::Jiu jiuGu; static readonly List<JiuRule.Il> jiuIl = new List<JiuRule.Il>();      // jiuJ는 장만, jiuR은 다들 보는 판. jiuGu는 옆에서 보는 동안 책상을 차린 놀이
    static JiuRule JiuPan_ => jiuR ??= new JiuRule();
    static void JiuGeolgi()
    {
        Jeonseon.Deutgi[87] = (from, r) =>
        {
            var s = r.ReadString(); if (!hanDa.TryGetValue(s, out var h) || h.n != TteN.Jiu || h.jang != from || jiuJ != null) return; float was = JiuPan_.Panui(h.Na?.jeom ?? 9)?.swi ?? 0; jiuDan = r.ReadByte(); jiuNam = r.ReadSingle(); jiuIgin = r.ReadByte(); int na = h.Na?.jeom ?? -1; for (int i = 0; i < 4; i++) { var v = new Vector2(r.ReadSByte(), r.ReadSByte()) / 127f; if (i != na) jiuGy[i] = v; } JiuPan_.Ilgi(r); if (na >= 0 && Time.time - jiuNaT < .3f && JiuPan_.Panui(na) is { swi: <= 0 } x) { x.swi = was; }      // 내가 막 친 것은 장한테 갔다 오기 전에도 손이 빠져 있게
            for (int n = r.ReadByte(); n > 0; n--) { var e = new JiuRule.Il { k = r.ReadByte(), id = r.ReadByte(), wi = r.ReadSByte(), ju = r.ReadSByte(), him = r.ReadByte() / 255f, p = r.V3() }; if (e.id < JiuPan_.ji.Count && jiuPan && !(e.k is 5 or 6 && e.ju == na)) jiuPan.Nangi(e); } JiuBada_();
        };
        Jeonseon.Deutgi[88] = (from, r) => { var v = new Vector2(r.ReadSByte(), r.ReadSByte()) / 127f; int k = r.ReadByte(); if (jiuJ == null || !hanDa.TryGetValue("Gyo", out var h) || h.Of(from) is not { } g || v.sqrMagnitude < .1f) return; jiuGy[g.jeom] = v; if (k > 0) jiuJ.Chigi(g.jeom, v, k == 1); };
    }
    static void JiuBada_() { if (!jiuPan) return; jiuPan.meolli = jiuJ == null; jiuPan.dan = jiuDan; jiuPan.nam = jiuNam; jiuPan.igin = jiuIgin; for (int i = 0; i < 4; i++) jiuPan.gyeo[i] = jiuGy[i]; }
    static sbyte Jb(float v) => (sbyte)Mathf.Clamp(Mathf.RoundToInt(v * 127), -127, 127);
    static void JiuBonae(Han h)
    {
        jiuBoT = 1 / 30f; jiuDan = jiuJ.dan; jiuNam = jiuJ.nam; jiuIgin = jiuJ.igin; Jeonseon.Bonae(87, w => { w.Write(h.jangso); w.Write((byte)Mathf.Max(0, jiuJ.dan)); w.Write(jiuJ.nam); w.Write((byte)jiuJ.igin); foreach (var v in jiuGy) { w.Write(Jb(v.x)); w.Write(Jb(v.y)); } jiuJ.r.Sseugi(w); w.Write((byte)jiuIl.Count); foreach (var e in jiuIl) { w.Write(e.k); w.Write((byte)e.id); w.Write((sbyte)e.wi); w.Write((sbyte)e.ju); w.Write((byte)(e.him * 255)); w.Sseu(e.p); } }); jiuIl.Clear();
    }
    // ── 장이 하는 것 ── 놀던 중에 이어받았으면 받아 둔 판에서 그대로 굴림
    static void JiuHaru(Han h, float dt)
    {
        if (h.dan != 2) return; if (jiuJ == null) { bool ieo = h.muT > 1.5f && jiuR != null && jiuR.ji.Count > 0; if (!ieo) jiuR = null; jiuJ = new JiuJang(h.mu, (uint)Random.Range(1, int.MaxValue), null, JiuPan_); jiuJ.nangi = e => { jiuIl.Add(e); if (jiuPan) jiuPan.Nangi(e); }; if (ieo) { jiuJ.dan = 1; jiuJ.nam = jiuNam; if (bot) Note($"지우개 이어받음 {jiuNam:0}초"); } else { if (jiuPan) jiuPan.r = jiuJ.r; jiuJ.Sijak(); } }
        for (int s = 0; s < h.mu; s++) if (!h.g.Exists(q => q.jeom == s) && jiuJ.r.Myeot(s) > 0) jiuJ.r.Nagam(s); jiuJ.Tick(dt); if ((jiuBoT -= dt) <= 0 || jiuIl.Exists(e => e.k != 7)) JiuBonae(h); JiuBada_(); if (jiuJ.dan == 2) { int ig = jiuJ.igin; if (bot) Note($"지우개 끝 {string.Join(" ", h.g.ConvertAll(q => q.id + ":" + jiuJ.r.Myeot(q.jeom)))}"); TteBakkum(h, () => TtePan(h, q => (ig >> q.jeom & 1) != 0)); }
    }

    // ── 앉은 애 ──
    class JiuTong : global::Jiu.ITong
    {
        public Iyagi i; public int na, n; public string[] irum; public int Na => na; public int N => n; public string Irum(int s) => irum[s]; public JiuRule R => JiuPan_; public bool Kkeut => i.han is not { n: TteN.Jiu, dan: 1 or 2 } || i.han.Na == null;
        public void Pan(JiuPan p) { jiuPan = p; JiuBada_(); }
        public void Gyeo(Vector2 d) { jiuGy[na] = d; if (jiuJ != null || (jiuGyT -= Time.deltaTime) > 0) return; jiuGyT = .07f; Ssi(d, 0); }
        public void Chigi(Vector2 d, bool pok) { jiuGy[na] = d; if (jiuJ != null) { jiuJ.Chigi(na, d, pok); return; } Ssi(d, pok ? 1 : 2); if (R.Panui(na) is { } x) { x.swi = x.swiM = pok ? JiuRule.SwiP : JiuRule.SwiM_; jiuNaT = Time.time; if (jiuPan) jiuPan.Nangi(new JiuRule.Il { k = (byte)(pok ? 5 : 6), id = x.id, wi = -1, ju = na, p = x.p }); } }
        void Ssi(Vector2 d, int k) { if (i.han is { } h) Jeonseon.Bonae(88, w => { w.Write(Jb(d.x)); w.Write(Jb(d.y)); w.Write((byte)k); }, h.jang); }
    }
    IEnumerator JiuHagi(Han h)
    {
        var na = h.Na; var d = Nol<global::Jiu>(); if (na == null || !d) { Free(); dnGo = false; yield break; } JiuGuKkeut(); if (jiuJ == null) jiuR = null; var t = new JiuTong { i = this, na = na.jeom, n = h.mu, irum = new string[4] }; foreach (var q in h.g) t.irum[q.jeom] = q.id == NaB ? "나" : NamB(q.id) is { } b ? b.who : ""; global::Jiu.tong = t; d.Ready(); dnNolda = true; float cy = boy.cam.yaw; var gak = d.him; Renderer[] sum = null;
        // 마주 앉은 애는 진짜 사람 몸이 보이니, 장면에 들어 있던 애는 안 그림
        yield return Anjeon.Hae(Nol_(d, "", 1.15f, () => { sum = gak.GetComponentsInChildren<Renderer>(true); foreach (var r in sum) r.forceRenderingOff = true; foreach (var c in gak.GetComponentsInChildren<Collider>(true)) c.enabled = false; }));
        if (sum != null) foreach (var r in sum) if (r) r.forceRenderingOff = false; if (gak) { foreach (var c in gak.GetComponentsInChildren<Collider>(true)) c.enabled = true; gak.gameObject.SetActive(false); } jiuPan = null; global::Jiu.tong = null; dnNolda = false; if (!boy) yield break; if (han is { n: TteN.Jiu, dan: 2 } && han.Na != null) TteButak_(1);      // 도중에 일어섰으면 빠진 것
        black = false; me.transform.rotation = Quaternion.Euler(0, cy, 0); boy.cam.yaw = cy; boy.cam.Jump(); Free(); dnGo = false; if (han is { n: TteN.Jiu, dan: 3 } && !ttePan) ttePan = TtePan1.Yeolgi(this);
    }
    // ── 옆에서 보는 애 ── 책상이랑 지우개만 차려 줌
    void JiuT(Han h)
    {
        bool bo = h is { n: TteN.Jiu, dan: 2 or 3 } && h.Na == null && scene == h.jangso; if (!bo) { JiuGuKkeut(); return; } if (!jiuGu && jiuR != null && jiuR.n > 0) { jiuGu = Nol<global::Jiu>(); if (jiuGu) { jiuPan = jiuGu.Gugyeong(jiuR, h.mu); JiuBada_(); if (bot) { var s = jiuGu.stage; var p = Gil.Near(s.TransformPoint(new Vector3(.1f, 0, -1.15f))); me.Put(new Vector3(p.x, Here_, p.z), Yaw_(s.position - p)); eye.Free(Yaw_(s.position - p)); boy.cam.Jump(); } } }
    }
    static void JiuGuKkeut() { if (!jiuGu) return; if (jiuPan) Destroy(jiuPan.gameObject); jiuPan = null; jiuGu.GugyeongKkeut(); jiuGu = null; }
    void JiuDallajim(Han a, Han b)
    {
        if (b.dan == 1 && (a == null || a.dan == 0)) { jiuJ?.Chiwo(); jiuJ = null; jiuR = null; jiuDan = 0; } if (b.dan is 3 or 9 && a is { dan: 1 or 2 }) { int ig = 0; foreach (var q in b.g) if (q.igim) ig |= 1 << q.jeom; jiuIgin = ig; jiuDan = 2; JiuBada_(); jiuJ?.Chiwo(); jiuJ = null; } if (b.dan == 9) JiuGuKkeut();
    }
}
#endif
