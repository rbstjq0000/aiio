#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 떼 놀이: 놀이터 정글짐 잡기. 둘부터 여덟까지. 꼭대기 한 자리에 버틴 만큼 점수, 술래가 코앞이면 두 배, 꼭대기 애를 잡으면 5점을 가져옴. 땅은 3초까지
// 숫자는 Ttwi/KkokRule.cs, 몸은 Ttwi/KkokMom.cs, 혼자 하는 판은 Ttwi/KkokPan.cs. 판(Han)에서 mu는 꼭대기에 있는 애(KkNo면 빔), Gi.jeom이 점수
// 셈은 장이 함. 저마다 제가 몇 단에 있나만 알려 주고(편지 54의 12번), 잡은 것은 잡은 쪽 화면대로(2번. 꼭대기에서 잡았으면 100을 더함)
public partial class Iyagi
{
    const int KkNo = 255; const float KkBd = 0; /* 놀이터 땅 높이. 내가 선 높이를 쓰면 매달렸을 때 틀림 */ static readonly Dictionary<int, int> kkDa = new Dictionary<int, int>(); static readonly Dictionary<int, float> kkTt = new Dictionary<int, float>(); static float kkJ; static int kkJn = KkNo; static readonly Vector3 KkC = new Vector3(3, 0, 1.2f);
    bool KkHaneun => han is { n: TteN.Kkok, dan: 1 or 2 } h && h.Na != null; static Baeu KkB(int id) => id == NaB ? me : NamB(id); static readonly Dictionary<Baeu, (Transform, Transform)> kkBal = new Dictionary<Baeu, (Transform, Transform)>();
    // 발밑 자리. 매달린 몸은 몸통 자리가 발밑이 아니라서 남의 것은 두 발 뼈로 잼
    static Vector3 KkP(Baeu b)
    {
        if (b == me && one.Jikjeop) return me.tt.Nun; if (!kkBal.TryGetValue(b, out var f) || !f.Item1) { f = default; foreach (var t in b.GetComponentsInChildren<Transform>()) { if (t.name == "FootL") f.Item1 = t; if (t.name == "FootR") f.Item2 = t; } kkBal[b] = f; } return f.Item1 && f.Item2 ? (f.Item1.position + f.Item2.position) / 2 + Vector3.down * .06f : b.transform.position;
    }
    string KkSu(Han h) => h.n == TteN.Kkok && h.dan == 2 && h.Na is { } na ? h.t < 20 ? $"{na.jeom}  0:{Mathf.CeilToInt(h.t):00}" : na.jeom.ToString() : null;
    static int KkDeung(Han h, Gi g) { int n = 1; foreach (var q in h.g) if (q.jeom > g.jeom) n++; return n; }

    // ── 장이 셈하는 것 ──
    static void KkButak(Han h, Gi g, int op, int a)
    {
        if (op == 12) { int d = a - 1; if (!kkDa.TryGetValue(g.id, out int w) || w != d) kkDa[g.id] = d; return; } if (op != 2 || g.pyeon != 1 || g.ban > 0) return;
        bool wi = a >= 100; var b = h.Of(a % 100); if (b == null || b.pyeon == 1 || b.ban > 0) return; TteBakkum(h, () => KkBakkum(h, b, g, wi || h.mu == b.id));
    }
    static void KkBakkum(Han h, Gi s, Gi by, bool wi)
    {
        var o = h.g.Find(q => q.pyeon == 1); int n = by != null && wi ? Mathf.Min(s.jeom, (int)KkokRule.Ppaet) : 0; if (by != null) { s.jeom -= n; by.jeom += n; } if (bot) Note($"꼭 {h.t:0} 술래 {(by == null ? "땅" : by.id.ToString())} → {s.id} 뺏음 {n} 점수 {string.Join(" ", h.g.ConvertAll(q => q.id + ":" + q.jeom))}"); if (o != null) { o.pyeon = 0; o.ban = KkokRule.BohoT; } s.pyeon = 1; s.ban = KkokRule.BakT; kkTt.Clear(); if (h.mu == s.id) h.mu = KkNo; if (by != null && by.jeom >= KkokRule.Goal) KkPan(h);
    }
    static void KkPan(Han h) { int m = 0; foreach (var q in h.g) m = Mathf.Max(m, q.jeom); TtePan(h, q => q.jeom == m); }
    static void KkJang(Han h, float dt)
    {
        int D(int id) => kkDa.TryGetValue(id, out int d) ? d : KkokRule.Ttan; int w = h.mu; if (h.Of(w) is not { pyeon: 0 } || D(w) != KkokRule.Kkok) { w = KkNo; foreach (var q in h.g) if (q.pyeon == 0 && D(q.id) == KkokRule.Kkok) { w = q.id; break; } } if (w != h.mu) { TteBakkum(h, () => h.mu = w); return; }
        if (w != kkJn) { kkJn = w; kkJ = 0; } if (w != KkNo) { kkJ += dt * (KkKoap(h, w) ? 2 : 1); if (kkJ >= 1) { kkJ -= 1; TteBakkum(h, () => { if (++h.Of(w).jeom >= KkokRule.Goal) KkPan(h); }); return; } }
        foreach (var q in h.g) { if (q.pyeon == 1 || D(q.id) != KkokRule.Ttang) { kkTt[q.id] = 0; continue; } float t = kkTt[q.id] = (kkTt.TryGetValue(q.id, out float v) ? v : 0) + dt; if (t > KkokRule.TtangT + .2f) { TteBakkum(h, () => KkBakkum(h, q, null, false)); return; } }      // .2초는 편지 오가는 동안
    }
    // 술래가 코앞인가
    static bool KkKoap(Han h, int id) { var a = KkB(id); var s = h.g.Find(q => q.pyeon == 1); var b = s != null ? KkB(s.id) : null; return a && b && KkokRule.Dah(KkP(a), KkP(b), KkokRule.Koap); }

    // ── 시작 ── 정글짐 둘레에 빙 둘러서고 술래는 저만치서 등 돌림
    void KkSeum(Han h, Gi na)
    {
        float[] us = { 6, 7.3f, 4.6f, .6f, 3.2f, 2, 5.3f }; int i = 0; foreach (var q in h.g) { if (q == na) break; if (q.pyeon == 0) i++; } bool su = na.pyeon == 1; var p = su ? KkokMeori.Q(5.35f, 3.1f) : KkokMeori.Q(us[i % 7], 2.1f); var d = su ? p : -p; me.Put(new Vector3(KkC.x + p.x, KkBd, KkC.z + p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); ttePan.Yeokhal(su ? "술래" : "", na.pyeon); kkTtang = 0; kkDeop = -1; kkHwi = kkSe = 0; kkBoho.Clear(); kkPok.Clear();
    }

    // ── 매 장 ── 내 몸이랑 머리 위 점수
    bool kkOn; Gigu.Wi[] kkW; int kkNae = -1, kkAl = -9; float kkAlT, kkDeop = -1, kkHwi, kkSe, kkTtang, kkYaw, kkNul, kkMilT, kkTok; readonly Dictionary<int, float> kkBoho = new Dictionary<int, float>(), kkPok = new Dictionary<int, float>();
    void KkMom() { if (!Jikjeop && !dnGo && Bin) DnBom(true); }      // 판이 도는 동안은 늘 매달리는 몸
    void KkT(Han h, float dt)
    {
        var na = h.Na; foreach (var q in h.g) { float v = kkPok.TryGetValue(q.id, out float o) ? o : 0; kkPok[q.id] = Mathf.MoveTowards(v, 0, dt * (v < 0 ? 1.2f : 3)); }
        if (h.dan is 1 or 2 || h.dan == 3 && (h.beol == 255 || h.t > 10.4f)) foreach (var (g, b) in TteDa_())
            {
                var mt = b.head ? b.head.position + Vector3.up * .62f : b.transform.position + Vector3.up * 1.98f; float po = kkPok[g.id]; bool ko = h.dan == 2 && h.mu == g.id && KkKoap(h, g.id); var c = po < 0 ? KkPpal : h.mu == g.id && h.dan == 2 ? ko ? KkJu : KkNo_ : Geul.Cream; if (b == me) { if (h.dan == 2 && na.pyeon == 0 && kkTtang > .6f) boy.talk.Su("꼭" + g.id, mt + Vector3.down * .2f, Mathf.Max(1, Mathf.CeilToInt(KkokRule.TtangT - kkTtang)).ToString(), KkPpal, 1.5f); continue; }
                string s = h.dan == 3 || g.pyeon == 0 ? g.jeom > 0 || h.mu == g.id ? g.jeom.ToString() : "" : g.jeom > 0 ? "술래 " + g.jeom : "술래"; if (g.pyeon == 1 && h.dan < 3) c = KkPpal; if (s != "") boy.talk.Su("꼭" + g.id, mt, s, c, (ko ? 1.3f : 1) * (1 + .5f * Mathf.Abs(po)));
            }
        if (h.dan is not (1 or 2) || na == null) { KkPul(h.dan == 3); return; } if (!kkOn) { kkOn = true; kkAl = -9; kkW = KkokMom.Dan_(); Ttwigi.maka = (a, w) => w == kkW[2] && KkCham(); Ttwigi.milchi = (a, p, v) => { if (a != me.tt) return v; foreach (var (_, b) in TteDa_()) if (b != me) KkokMom.Mil(p, KkP(b), a.transform.right, ref v); return v; }; }
        bool su = na.pyeon == 1; kkSe = Mathf.Max(0, kkSe - dt); kkHwi = Mathf.Max(0, kkHwi - dt); kkNul -= dt; kkNae = Jikjeop ? KkokMom.Dan(me.tt, kkW, kkNae, KkBd) : KkokMom.Dan(me.transform.position, KkBd);
        if (h.dan == 2 && (kkNae != kkAl || (kkAlT -= dt) < 0)) { kkAl = kkNae; kkAlT = .5f; TteButak_(12, kkNae + 1); } float wt = kkTtang; kkTtang = h.dan == 2 && !su && kkNae == -1 ? kkTtang + dt : 0; if ((int)kkTtang > (int)wt && kkTtang < 3) Sfx.Play(boy.ear, "tok", .4f, 1 + (int)kkTtang * .12f);
        if (h.dan == 2 && h.mu == NaB && KkKoap(h, NaB)) { if ((kkTok -= dt) < 0) { kkTok = .5f; Sfx.Play(boy.ear, "tok", .22f, 1.5f); } } else kkTok = 0; if (!Jikjeop) return; var t = me.tt;
        // 손 뻗기
        float de = kkDeop; if (kkDeop >= 0) { kkDeop += dt; if (kkDeop >= KkokRule.DeopA) { var z = KkAp(h, KkokRule.DeopR, KkokRule.Yeop, kkYaw); if (z) { int id = NamId(z); bool wi = h.mu == id || KkokMom.Dan(KkP(z), KkBd) == KkokRule.Kkok; kkDeop = -1; Sfx.Play(boy.ear, "ttak", .7f, .85f); kkBoho[id] = Time.time + .6f; TteButak_(2, id + (wi ? 100 : 0)); } else if (kkDeop >= KkokRule.DeopB) { kkDeop = -1; kkHwi = KkokRule.HwiT; } } }
        t.dallim = true; t.wiV = su ? 1.04f : 1; t.mud = .66f * (su ? 1.06f : 1); t.hold = su && (h.dan == 1 || kkSe > 0 || kkHwi > 0); t.lunge = Mathf.MoveTowards(t.lunge, de >= 0 ? 1 : 0, dt * (de >= 0 ? 13 : 6)); t.push = de >= 0 && de < .24f && t.tam is not Ttwigi.TamByeok ? Quaternion.Euler(0, kkYaw, 0) * Vector3.forward * 1.7f : Vector3.zero; t.hwi = Mathf.MoveTowards(t.hwi, su && kkHwi > .15f ? 1 : 0, dt * 6);
        // 꼭대기에 둘이 올라섰으면 늦게 온 쪽이 밀려서 뛰어내림
        kkMilT = kkNae == 2 && h.mu != KkNo && h.mu != NaB && t.tam is Ttwigi.TamKkok && KkCham() ? kkMilT + dt : 0; if (kkMilT > .35f) { kkMilT = 0; t.mijjik = 1; Sfx.Play(boy.ear, "sabak", .5f, .9f); } if (h.mu == NaB && t.tam is Ttwigi.TamKkok k && KkKoap(h, NaB)) k.Manse(.9f);
    }
    static readonly Color KkPpal = new Color32(255, 92, 70, 255), KkNo_ = new Color32(255, 214, 72, 255), KkJu = new Color32(255, 158, 51, 255);
    bool KkCham() { foreach (var (_, b) in TteDa_()) if (b != me && KkokMom.Dan(KkP(b), KkBd) == KkokRule.Kkok) return true; return false; }
    void KkPul(bool kkeut) { if (!kkOn) return; kkOn = false; Ttwigi.maka = null; Ttwigi.milchi = null; if (!me || !me.tt) return; var t = me.tt; t.dallim = false; t.wiV = t.mud = 1; t.push = Vector3.zero; t.lunge = t.hwi = 0; t.hold = kkeut && Jikjeop; }
    // 손 앞에 있는 애. 꼭 닿아야 하면 cos로 막고, 겨눌 땐 보는 쪽이랑 가는 쪽을 봄
    Baeu KkAp(Han h, float r, float cs, float yaw) { var f = Quaternion.Euler(0, yaw, 0) * Vector3.forward; var p = KkP(me); Baeu o = null; float top = -9; foreach (var (g, b) in TteDa_()) { if (b == me || g.pyeon == 1 || kkBoho.TryGetValue(g.id, out float bt) && bt > Time.time || !KkokRule.Dah(KkP(b), p, r)) continue; var d = Ground(KkP(b) - p); float l = d.magnitude, c = l > .15f ? Vector3.Dot(d / l, f) : 1; if (c < cs) continue; if (c * .5f - l > top) { top = c * .5f - l; o = b; } } return o; }
    bool KkSon(Han h, Gi na, bool nul)
    {
        if (na.pyeon == 0) { DnKeys("Space", "올라가기, 뛰어내리기", "Ctrl", "내려가기"); return true; } DnKeys(Ks, "손 뻗어 잡기", "Space", "올라가기"); if (nul) kkNul = .3f; if (kkNul <= 0 || kkSe > 0 || kkHwi > 0 || kkDeop >= 0 || !Jikjeop) return true;
        kkNul = 0; kkYaw = boy.cam.yaw; var z = KkAp(h, 1.5f, .2f, kkYaw); var v = Ground(me.tt.vel); if (!z && v.magnitude > .5f) z = KkAp(h, 1.5f, .2f, Yaw_(v)); if (!z) z = KkAp(h, .6f, -1, kkYaw); if (z) kkYaw = Yaw_(KkP(z) - KkP(me)); else if (v.magnitude > .5f) kkYaw = Yaw_(v); kkDeop = 0; Sfx.Play(boy.ear, "whoosh", .4f, 1.15f); return true;
    }

    // ── 바뀐 것 ──
    void KkDallajim(Han a, Han b)
    {
        if (a == null || a.dan != 2 || b.dan is not (2 or 3)) return; var o = a.g.Find(q => q.pyeon == 1);
        foreach (var q in b.g)
        {
            var p = a.Of(q.id); var x = KkB(q.id); if (p == null || !x) continue; if (q.jeom > p.jeom) { kkPok[q.id] = Mathf.Max(.6f, q.jeom - p.jeom > 2 ? 1 : 0); if (x == me) { if (q.jeom - p.jeom > 2) Sfx.Play(boy.ear, "coin", .6f); else Sfx.Play(boy.ear, "click", .32f, 1 + q.jeom * .018f); } } else if (q.jeom < p.jeom) { kkPok[q.id] = -1; if (x == me) Sfx.Play(boy.ear, "coin", .4f, .8f); }
            if (p.pyeon != 0 || q.pyeon != 1 || b.dan == 3) continue; bool ppae = q.jeom < p.jeom; if (o != null) kkBoho[o.id] = Time.time + KkokRule.BohoT; if (x != me) Bichum.Honja(() => Sfx.Play(x.ear, "ttak", .6f, .9f)); if (o != null && o.id == NaB) { NamEol(2, 1.4f); DnMalhae(me, Malssi.Get("나", ppae ? "꼭대기잡음" : "잡음", "Dongne"), 3); }
            if (x != me) continue; kkSe = KkokRule.BakT; kkDeop = -1; kkHwi = kkTtang = 0; kkNul = 0; NamEol(3, 1.3f); Kkwang(.10f); ttePan?.Yeokhal("술래", 1); StartCoroutine(After(.7f, () => { if (me && KkHaneun) DnMalhae(me, Malssi.Get("나", ppae ? "꼭대기잡힘" : "잡힘", "Dongne"), 3); }));
        }
    }
    // 잡힌 순간 화면이 쿵
    void Kkwang(float s) { StartCoroutine(G()); IEnumerator G() { var c = boy.cam; for (float t = 0; t < .22f && c; t += Time.deltaTime) { c.pitch += Mathf.Sin(t * 70) * s * 12 * (1 - t / .22f); yield return null; } } }

    // ── 끝 ── 매달린 애는 그 자리에서. 땅에 있으면 다른 놀이랑 똑같이
    IEnumerator KkKkeut(Han h, Gi na)
    {
        tteMeom = false; dnGo = true; if (bot) TteBotMeom(); ttePan?.Kkeut(h, na); ttePan?.Yeokhal("", 0); int n = h.g.FindAll(q => q.igim).Count; bool bi = n == h.g.Count; var t = me.tt; t.hold = true; if (t.tam is Ttwigi.TamKkok k && na.igim) k.Manse(4); me.Face(bi ? 0 : na.igim ? 2 : 4); if (!bi && na.igim) { haruIgim++; DnMalhae(me, Malssi.Get("나", "떼이김", "Dongne"), 3); if (h.won > 0) { Sfx.Play(boy.ear, "coin", .6f); GaepDwae(h.don / n - h.won); } }
        for (float s = 0; s < (h.beol < 255 ? 2.1f : 3.2f) && me; s += Time.deltaTime) { t.hold = true; yield return null; } if (!me) yield break; me.Face(0); t.hold = false;
    }

#if MAKCHA_TEST
    // 시험 손. 혼자 하는 판 애들이랑 같은 머리가 진짜 글쇠를 누름
    Vector3 kkBotP; float kkBotT; KkokRule kkR; KkokMeori kkM; float kkSulT; int kkSulW = -1; bool KkBot(Han h, Gi na)
    {
        if (!Jikjeop) { IyTest.Keys(); return false; } if (kkR == null || kkR.da.Count != h.g.Count) { kkR = new KkokRule(); foreach (var q in h.g) kkR.da.Add(new KkokRule.Saram { id = q.id }); } kkM ??= new KkokMeori(NaB * 77 + 1, Mathf.Clamp01(skill), .35f + .15f * (NaB % 4));
        foreach (var s in kkR.da) { var g = h.Of(s.id); var b = KkB(s.id); if (g == null || !b) continue; if (g.pyeon == 1) { if (kkSulW != s.id) { kkSulW = s.id; kkSulT = Time.time; } kkR.sul = s.id; } s.p = KkP(b) - Vector3.up * KkBd; s.dan = s.id == NaB ? kkNae : KkokMom.Dan(KkP(b), KkBd); s.jeom = g.jeom; s.boho = kkBoho.TryGetValue(s.id, out float bt) ? Mathf.Max(0, bt - Time.time) : 0; s.ttang = s.id == NaB ? kkTtang : 0; s.yaw = b.transform.eulerAngles.y; }
        kkR.dae = h.mu == KkNo ? -1 : h.mu; kkR.se = h.dan == 1 ? h.t : na.pyeon == 1 ? kkSe : Mathf.Max(0, KkokRule.BakT - (Time.time - kkSulT)); kkR.hwi = na.pyeon == 1 ? kkHwi : 0; kkR.deop = na.pyeon == 1 ? kkDeop : -1; var me_ = kkR.Of(NaB); var o = na.pyeon == 1 ? kkM.Sul_(kkR, me_, Time.deltaTime) : kkM.Ae(kkR, me_, Time.deltaTime);
        var (d, run, down, jump) = KkokMom.Gal(me.tt, o, kkW, Time.time + NaB * .13f, KkCham(), null); var l = new List<UnityEngine.InputSystem.Key>(); if (d.magnitude > .05f) { boy.cam.yaw = Yaw_(d); l.Add(UnityEngine.InputSystem.Key.W); } if (run) l.Add(UnityEngine.InputSystem.Key.LeftShift); if (down) l.Add(UnityEngine.InputSystem.Key.LeftCtrl); if (jump) l.Add(UnityEngine.InputSystem.Key.Space); IyTest.Keys(l.ToArray()); if ((kkBotP - me.tt.Nun).magnitude > .1f) { kkBotP = me.tt.Nun; kkBotT = Time.time; } else if (Time.time - kkBotT > 1.5f && na.pyeon == 1 && h.dan == 2) { kkBotT = Time.time; Note($"꼭 술래 섬 {me.tt.Nun} 단 {kkNae} {me.tt.tam?.GetType().Name} 노림 {kkM.Prey} {(KkB(kkM.Prey) ? KkP(KkB(kkM.Prey)).ToString() : "")} 뜻 단 {o.dan} 가만 {o.gaman} 손 {o.deop} 멈칫 {kkSe:0.0} {kkHwi:0.0} {kkDeop:0.0} 프레임 {1 / Mathf.Max(.001f, Time.deltaTime):0}"); } return o.deop;
    }
#endif
}
#endif
