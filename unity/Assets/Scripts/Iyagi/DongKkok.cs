#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 떼 놀이: 놀이터 정글짐 꼭대기 대장. 둘부터 여덟까지. 술래 없이 누구나 서로 발목을 잡아 끌어내리고, 꼭대기 한 자리에 버틴 만큼 점수
// 숫자랑 규칙은 Ttwi/KkokRule.cs, 몸은 Ttwi/KkokMom.cs랑 TamSon.cs, 혼자 하는 판은 Ttwi/KkokPan.cs. 판(Han)에서 mu는 꼭대기에 있는 애(KkNo면 빔), Gi.jeom이 점수
// 제 몸에 걸리는 것(손 짚기, 균형, 떨어짐)은 저마다 셈하고 잡기, 놓기, 털기, 떨어짐을 편지 89로 다 같이 나눔. 점수는 장이 셈함. 몇 단에 있나는 편지 54의 12번
public partial class Iyagi
{
    const int KkNo = 255; const float KkBd = 0; /* 놀이터 땅 높이. 내가 선 높이를 쓰면 매달렸을 때 틀림 */ static readonly Dictionary<int, int> kkDa = new Dictionary<int, int>(); static float kkJ; static int kkJn = KkNo; static Vector3 KkC => KkokRule.Jari;
    static KkokRule kkR; bool KkHaneun => han is { n: TteN.Kkok, dan: 1 or 2 } h && h.Na != null; static Baeu KkB(int id) => id == NaB ? me : NamB(id); static readonly Dictionary<Baeu, (Transform, Transform)> kkBal = new Dictionary<Baeu, (Transform, Transform)>();
    static (Transform, Transform) KkBal(Baeu b) { if (!kkBal.TryGetValue(b, out var f) || !f.Item1) { f = default; foreach (var t in b.GetComponentsInChildren<Transform>()) { if (t.name == "FootL") f.Item1 = t; if (t.name == "FootR") f.Item2 = t; } kkBal[b] = f; } return f; }
    // 발목 자리. 0이 오른발
    static Vector3 KkBalP(Baeu b, int i) { if (!b) return Vector3.zero; if (b == me && one.Jikjeop) return me.tt.BalP(i); var f = KkBal(b); var t = i == 0 ? f.Item1 : f.Item2; return t ? t.position : b.transform.position; }
    // 발밑 자리. 매달린 몸은 몸통 자리가 발밑이 아니라서 남의 것은 두 발 뼈로 잼
    static Vector3 KkP(Baeu b) { if (b == me && one.Jikjeop) return me.tt.Nun; var f = KkBal(b); return f.Item1 && f.Item2 ? (f.Item1.position + f.Item2.position) / 2 + Vector3.down * .06f : b.transform.position; }
    string KkSu(Han h) => h.n == TteN.Kkok && h.dan == 2 && h.Na is { } na ? h.t < 20 ? $"{na.jeom}  0:{Mathf.CeilToInt(h.t):00}" : na.jeom.ToString() : null;
    static int KkDeung(Han h, Gi g) { int n = 1; foreach (var q in h.g) if (q.jeom > g.jeom) n++; return n; }

    // ── 편지 ── 1 잡음(a 누구를, b 발 + 내 손 * 2), 2 놓음(a), 3 털어 냄(a 누구를, b 발), 4 떨어짐(a 끌어내린 애. 없으면 255, b는 1이면 꼭대기에서), 5 안 잡힘(a)
    static void KkGeolgi() { Jeonseon.Deutgi[89] = (from, r) => { int op = r.ReadByte(), a = r.ReadByte(), b = r.ReadByte(); if (one && one.han is { n: TteN.Kkok, dan: 2 }) one.KkBada(from, op, a, b); }; }
    void KkAlrim(int op, int a, int b = 0) { Jeonseon.Bonae(89, w => { w.Write((byte)op); w.Write((byte)a); w.Write((byte)b); }); if (op == 4) KkJeom(NaB, a, b == 1); }
    void KkBada(int from, int op, int a, int b)
    {
        var s = kkR?.Of(from); var z = kkR?.Of(a); if (op == 4) KkJeom(from, a, b == 1); if (s == null) return; var x = KkB(from);
        switch (op)
        {
            case 1: { if (z == null) return; int ba = b & 1; if (a == NaB && (z.boho > 0 || z.mot > 0 || z.dan == KkokRule.Ttang || z.jap[ba] >= 0 || z.nu == from)) { KkAlrim(5, from); return; } s.nu = a; s.nuS = b >> 1; s.nuB = ba; KkokRule.Jap(s, z, ba); if (a == NaB) { Sfx.Play(boy.ear, "ttak", .6f, .85f); Kkwang(.07f); NamEol(1, .8f); } else if (x) Bichum.Honja(() => Sfx.Play(x.ear, "ttak", .4f, .9f)); break; }
            case 2: s.nu = -1; if (z != null) for (int i = 0; i < 2; i++) if (z.jap[i] == from) { z.jap[i] = -1; if (!z.Japhim) z.boho = Mathf.Max(z.boho, KkokRule.BohoT * .6f); } break;
            case 3: s.jap[b & 1] = -1; if (!s.Japhim) s.boho = KkokRule.BohoT; if (z == null) break; if (a == NaB) { kkR.Teollim(z); Sfx.Play(boy.ear, "ttak", .55f, 1.25f); Kkwang(.05f); NamEol(4, 1.2f); if (Jikjeop && KkokMom.Tago(me.tt)) KkokMom.Tteol(me.tt, z, KkBd); } else z.nu = -1; break;
            case 4: { bool wi = b == 1; int nu = a; kkR.Tteol(s); if (x) Bichum.Honja(() => Sfx.Play(x.ear, "hwik", .4f, .85f)); if (nu == NaB) { Sfx.Play(boy.ear, "ttak", .6f, .7f); NamEol(2, 1.4f); DnMalhae(me, Malssi.Get("나", wi ? "꼭대기잡음" : "발목내림", "Dongne"), 3); } break; }
            case 5: if (a == NaB && s.jap[0] != NaB && s.jap[1] != NaB || a != NaB) break; for (int i = 0; i < 2; i++) if (s.jap[i] == a) s.jap[i] = -1; if (z != null) { z.nu = -1; z.swi = .3f; } break;
        }
    }

    // ── 장이 셈하는 것 ──
    static void KkButak(Han h, Gi g, int op, int a) { if (op == 12) kkDa[g.id] = a - 1; }
    static void KkJeom(int id, int by, bool wi)
    {
        if (!one || one.han is not { n: TteN.Kkok, dan: 2, Jang: true } h || h.Of(id) is not { } s) return; var b = h.Of(by); int n = b != null && wi ? Mathf.Min(s.jeom, (int)KkokRule.Ppaet) : 0; if (bot) Note($"꼭 {h.t:0} 떨어짐 {id} ← {by} {(wi ? "꼭대기" : "")} 뺏음 {n} 점수 {string.Join(" ", h.g.ConvertAll(q => q.id + ":" + q.jeom))}"); kkDa[id] = KkokRule.Ttang; if (n == 0 && h.mu != id) return; TteBakkum(h, () => { if (h.mu == id) h.mu = KkNo; s.jeom -= n; if (b != null) b.jeom += n; if (b != null && b.jeom >= KkokRule.Goal) KkPan(h); });
    }
    static void KkPan(Han h) { int m = 0; foreach (var q in h.g) m = Mathf.Max(m, q.jeom); TtePan(h, q => q.jeom == m); }
    static void KkJang(Han h, float dt)
    {
        int D(int id) => kkDa.TryGetValue(id, out int d) ? d : KkokRule.Ttan; int w = h.mu; if (h.Of(w) == null || D(w) != KkokRule.Kkok) { w = KkNo; foreach (var q in h.g) if (D(q.id) == KkokRule.Kkok) { w = q.id; break; } } if (w != h.mu) { TteBakkum(h, () => h.mu = w); return; }
        if (w != kkJn) { kkJn = w; kkJ = 0; } if (w == KkNo) return; kkJ += dt * (KkDu(w) ? 2 : 1); if (kkJ >= 1) { kkJ -= 1; TteBakkum(h, () => { if (++h.Of(w).jeom >= KkokRule.Goal) KkPan(h); }); }
    }
    static bool KkDu(int id) => kkR?.Of(id) is { Japhim: true };      // 누가 매달려 있으면 두 배

    // ── 시작 ── 네 귀퉁이부터, 다섯째부터는 그 사이
    void KkSeum(Han h, Gi na)
    {
        int i = Mathf.Max(0, h.g.IndexOf(na)); var p = KkokMeori.Q(KkokMeori.Ssijak(i), KkokMeori.Ga(-1) + .35f); var d = Mathf.Abs(p.x) > Mathf.Abs(p.y) ? new Vector2(-p.x, 0) : new Vector2(0, -p.y); me.Put(new Vector3(KkC.x + p.x, KkBd, KkC.z + p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); ttePan.Yeokhal("", 0); kkPok.Clear(); kkR = null;
    }

    // ── 매 장 ── 내 몸이랑 머리 위 점수
    bool kkOn; Gigu.Wi[] kkW; int kkNae = -1, kkAl = -9; float kkAlT, kkMilT; readonly Dictionary<int, float> kkPok = new Dictionary<int, float>(), kkEot = new Dictionary<int, float>();
    void KkMom() { if (!Jikjeop && !dnGo && Bin) DnBom(true); }      // 판이 도는 동안은 늘 매달리는 몸
    void KkT(Han h, float dt)
    {
        var na = h.Na; foreach (var q in h.g) { float v = kkPok.TryGetValue(q.id, out float o) ? o : 0; kkPok[q.id] = Mathf.MoveTowards(v, 0, dt * (v < 0 ? 1.2f : 3)); }
        if (h.dan is 1 or 2 || h.dan == 3 && (h.beol == 255 || h.t > 10.4f)) foreach (var (g, b) in TteDa_())
            {
                bool wi = h.mu == g.id && h.dan == 2, du = wi && KkDu(g.id); if (b == me || g.jeom <= 0 && !wi) continue; var mt = b.head ? b.head.position + Vector3.up * .62f : b.transform.position + Vector3.up * 1.98f; float po = kkPok[g.id]; boy.talk.Su("꼭" + g.id, mt, g.jeom.ToString(), po < 0 ? KkPpal : wi ? du ? KkJu : KkNo_ : Geul.Cream, (du ? 1.3f : 1) * (1 + .5f * Mathf.Abs(po)));
            }
        if (h.dan is not (1 or 2) || na == null) { KkPul(h.dan == 3); return; } if (!kkOn) { kkOn = true; kkAl = -9; kkW = KkokMom.Dan_(); kkEot.Clear(); kkR = null; Ttwigi.maka = (a, w) => w == kkW[KkokRule.Kkok] && KkCham(); Ttwigi.milchi = (a, p, v) => { if (a != me.tt) return v; foreach (var (_, b) in TteDa_()) if (b != me) KkokMom.Mil(p, KkP(b), a.transform.right, ref v); return v; }; }
        kkR ??= new KkokRule { Bal = (a, b) => KkokMom.Bal(KkP(KkB(a.id)), KkBalP(KkB(b.id), 0), KkBalP(KkB(b.id), 1)) }; kkR.da.RemoveAll(s => h.Of(s.id) == null); foreach (var q in h.g) if (kkR.Of(q.id) == null) kkR.da.Add(new KkokRule.Saram { id = q.id }); kkR.se = h.dan == 1 ? 1 : 0; kkR.t += dt;
        kkNae = Jikjeop ? KkokMom.Dan(me.tt, kkW, kkNae, KkBd) : KkokMom.Dan(me.transform.position, KkBd);
        foreach (var s in kkR.da)
        {
            var b = KkB(s.id); s.jeom = h.Of(s.id).jeom; if (!b) { s.dan = KkokRule.Ttang; continue; } s.p = KkP(b); s.dan = s.id == NaB ? kkNae : KkokMom.Dan(s.p, KkBd); if (s.id == NaB) s.sonN = Jikjeop && KkokMom.Tago(me.tt) ? 1 : 0; else { s.boho = Mathf.Max(0, s.boho - dt); s.mot = Mathf.Max(0, s.mot - dt); s.japT += dt; }
            // 잡았다는 편지랑 놓았다는 편지가 어긋난 것은 반 초 뒤에 풂
            bool eot = false; for (int i = 0; i < 2; i++) if (s.jap[i] >= 0 && kkR.Of(s.jap[i])?.nu != s.id) eot = true; if (s.id != NaB && s.nu >= 0 && (kkR.Of(s.nu) is not { } z || z.jap[0] != s.id && z.jap[1] != s.id)) eot = true; float e = kkEot[s.id] = eot ? (kkEot.TryGetValue(s.id, out float w) ? w : 0) + dt : 0; if (e > .5f) { kkEot[s.id] = 0; for (int i = 0; i < 2; i++) if (s.jap[i] >= 0 && kkR.Of(s.jap[i])?.nu != s.id) s.jap[i] = -1; if (s.id != NaB && s.nu >= 0) s.nu = -1; }
        }
        if (h.dan == 2 && (kkNae != kkAl || (kkAlT -= dt) < 0)) { kkAl = kkNae; kkAlT = .5f; TteButak_(12, kkNae + 1); } if (!Jikjeop) return; var t = me.tt; var n = kkR.Of(NaB); if (n == null) return;
        bool orl = KkokMom.Orl(t, kkW, KkCham(), out var y); int son = kkR.Na(n, h.dan == 2 && !dnGo ? KkNul() : default, orl, dt); if (son >= 0) KkokMom.Jip(t, son, n, y); foreach (var e in kkR.il.ToArray()) KkIl(e, n); kkR.il.Clear();
        t.wiV = 1; t.mud = .66f; KkokMom.Ip(t, n, h.dan == 1, n.nu >= 0 ? KkBalP(KkB(n.nu), 1 - n.nuB) : Vector3.zero); if (t.tam is Ttwigi.TamKkok k && n.daeT < 1.4f && !n.Japhim) k.Manse(.5f);
        // 꼭대기에 둘이 올라섰으면 늦게 온 쪽이 밀려서 뛰어내림
        kkMilT = kkNae == KkokRule.Kkok && h.mu != KkNo && h.mu != NaB && t.tam is Ttwigi.TamKkok && KkCham() ? kkMilT + dt : 0; if (kkMilT > .35f) { kkMilT = 0; t.hold = false; t.mijjik = 1; Sfx.Play(boy.ear, "sabak", .5f, .9f); }
    }
    static readonly Color KkPpal = new Color32(255, 92, 70, 255), KkNo_ = new Color32(255, 214, 72, 255), KkJu = new Color32(255, 158, 51, 255);
    bool KkCham() { foreach (var (_, b) in TteDa_()) if (b != me && KkokMom.Dan(KkP(b), KkBd) == KkokRule.Kkok) return true; return false; }
    void KkPul(bool kkeut) { if (!kkOn) return; kkOn = false; Ttwigi.maka = null; Ttwigi.milchi = null; if (!me || !me.tt) return; KkokMom.Kkeun(me.tt); me.tt.hold = kkeut && Jikjeop; }

    // 내 손. 몸이 카메라를 보고 섰으면 왼쪽 오른쪽이 뒤집혀 보이니 화면에서 본 쪽으로
    bool KkDwi => !bot && Vector3.Dot(boy.cam.transform.right, me.transform.right) < -.05f;
    KkokRule.Nul KkNul()
    {
#if MAKCHA_TEST
        if (bot) { var q = kkBotN; kkBotN = default; return q; }
#endif
        var m = Pad.Ms; var g = Pad.Gm; var u = new KkokRule.Nul { c0 = m != null && m.leftButton.wasPressedThisFrame || g != null && g.leftShoulder.wasPressedThisFrame, h0 = m != null && m.leftButton.isPressed || g != null && g.leftShoulder.isPressed, c1 = m != null && m.rightButton.wasPressedThisFrame || g != null && g.rightShoulder.wasPressedThisFrame, h1 = m != null && m.rightButton.isPressed || g != null && g.rightShoulder.isPressed, gyun = Pad.Move.x };
        if (KkDwi && kkR.Of(NaB) is { } s && (s.Japhim || s.dan == KkokRule.Kkok)) { u.gyun = -u.gyun; (u.c0, u.c1) = (u.c1, u.c0); (u.h0, u.h1) = (u.h1, u.h0); } return u;
    }
    bool KkSon(Han h, Gi na, bool nul)
    {
        DnKeys(); return true;      // 안내 줄은 놀이터 몸이 띄우는 자리에(IyDora.cs)
    }
    string[] KkAn() { var s = kkR?.Of(NaB); return s == null || s.mot > 0 ? new string[0] : s.Japhim ? new[] { "A D", "버티기", s.jap[0] >= 0 ^ KkDwi ? "왼쪽 단추" : "오른쪽 단추", "발 털기" } : s.dan == KkokRule.Kkok ? new[] { "A D", "균형 잡기", "Space", "뛰어내리기" } : new[] { "왼쪽, 오른쪽 단추", "손 번갈아 짚기", "꾹", "발목 잡기" }; }
    // 내 몸에 생긴 일
    void KkIl(KkokRule.Il e, KkokRule.Saram n)
    {
        void C(AudioClip c, float v, float p = 1) { Sfx.Play(boy.ear, c, v, p); boy.ear.pitch = 1; }
        switch (e.k)
        {
            case 0: C(Gigu.Tong(2 + Mathf.Min(10, e.wi)), .34f); break; case 1: C(Gigu.Seuk, .55f, 1.2f); Sfx.Play(boy.ear, "sabak", .3f, 1.3f); Kkwang(.03f); break; case 11: C(Gigu.Seuk, .4f, .8f); break;
            case 2: KkAlrim(1, e.wi, n.nuB + n.nuS * 2); Sfx.Play(boy.ear, "ttak", .6f, .85f); NamEol(5, .8f); break; case 3: KkAlrim(2, e.wi); break;
            case 4: { KkAlrim(3, e.wi, e.n); var z = kkR.Of(e.wi); if (z != null) z.nu = -1; me.tt.BalTeol(1 - e.n); Sfx.Play(boy.ear, "whoosh", .5f, 1.3f); Sfx.Play(boy.ear, "ttak", .5f, 1.25f); NamEol(2, 1.2f); break; }
            case 5: { bool wi = n.dan == KkokRule.Kkok; KkAlrim(4, e.wi < 0 ? 255 : e.wi, wi ? 1 : 0); KkokMom.Tteol(me.tt, n, KkBd); Kkwang(.10f); Sfx.Play(boy.ear, "ttak", .6f, .7f); NamEol(3, 1.5f); bool by = e.wi >= 0; StartCoroutine(After(.9f, () => { if (me && KkHaneun) DnMalhae(me, Malssi.Get("나", !by ? "혼자떨어짐" : wi ? "꼭대기잡힘" : "발목떨어짐", "Dongne"), 3); })); break; }
        }
    }

    // ── 바뀐 것 ── 점수 오르내린 것만
    void KkDallajim(Han a, Han b)
    {
        if (a == null || a.dan != 2 || b.dan is not (2 or 3)) return; foreach (var q in b.g)
        {
            var p = a.Of(q.id); var x = KkB(q.id); if (p == null || !x) continue; if (q.jeom > p.jeom) { kkPok[q.id] = Mathf.Max(.6f, q.jeom - p.jeom > 2 ? 1 : 0); if (x == me) { if (q.jeom - p.jeom > 2) Sfx.Play(boy.ear, "coin", .6f); else Sfx.Play(boy.ear, "click", KkDu(NaB) ? .42f : .30f, (KkDu(NaB) ? 1.25f : 1) * (1 + q.jeom * .014f)); } } else if (q.jeom < p.jeom) { kkPok[q.id] = -1; if (x == me) Sfx.Play(boy.ear, "coin", .4f, .8f); }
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
    // 시험 손. 혼자 하는 판 애들이랑 같은 머리가 진짜 글쇠를 누름. 손 짚기랑 잡기는 단추로
    KkokMeori kkM; KkokRule.Nul kkBotN; Vector3 kkBotP; float kkBotT; bool KkBot(Han h, Gi na)
    {
        if (!Jikjeop || kkR?.Of(NaB) is not { } s) { IyTest.Keys(); return false; } kkM ??= new KkokMeori(NaB * 77 + 1, Mathf.Clamp01(skill), .35f + .15f * (NaB % 4)); var o = kkM.Hae(kkR, s, Time.deltaTime); kkBotN = o.nul;
        var (d, run, down, jump) = KkokMom.Gal(me.tt, o, kkW, Time.time + NaB * .13f); var l = new List<UnityEngine.InputSystem.Key>(); if (d.magnitude > .05f) { boy.cam.yaw = Yaw_(d); l.Add(UnityEngine.InputSystem.Key.W); } if (run) l.Add(UnityEngine.InputSystem.Key.LeftShift); if (down) l.Add(UnityEngine.InputSystem.Key.LeftCtrl); if (jump) l.Add(UnityEngine.InputSystem.Key.Space); IyTest.Keys(l.ToArray());
        if ((kkBotP - me.tt.Nun).magnitude > .1f || me.tt.hold || kkNae == KkokRule.Kkok) { kkBotP = me.tt.Nun; kkBotT = Time.time; } else if (Time.time - kkBotT > 3 && h.dan == 2) { kkBotT = Time.time; Note($"꼭 섬 {me.tt.Nun} 단 {kkNae} {me.tt.tam?.GetType().Name} 짚은 지 {s.sT:0.0} 미끌 {s.mikk:0.0} 꼭대기 {h.mu} 프레임 {1 / Mathf.Max(.001f, Time.deltaTime):0} {string.Join(" ", kkR.da.ConvertAll(q => $"{q.id}:단{q.dan}({q.p.x:0.00},{q.p.y:0.00},{q.p.z:0.00}) 잡{q.nu} 발{q.jap[0]}/{q.jap[1]} 봐{q.boho:0.0} 멈{q.mot:0.0}"))} 쉼 {s.swi:0.0} 손 {me.tt.sonQ} 갈 데 {KkokMom.Orl(me.tt, kkW, KkCham(), out _)}"); } return false;
    }
#endif
}
#endif
