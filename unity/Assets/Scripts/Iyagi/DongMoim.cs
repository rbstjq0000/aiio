#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// "여기여기 붙어라". 놀이 자리에서 엄지를 내밀고 외치면 놀고 싶은 애들이 뛰어와 엄지를 잡고 쌓음. 애들끼리도 외치고, 내가 가서 붙어도 됨
// 둘이 하는 놀이는 그 자리에서 바로 함. 떼로 하는 놀이는 놀 준비가 된 장면을 새로 열고, 끝나면 하던 동네로 돌아옴
public partial class Iyagi
{
    class Jari { public Vector3 at; public string w; public Nori1 x; public Thing d; public bool tte; public int tn = -1; }      // tn은 이 자리에서만 하는 떼 놀이
    class Moim { public Jari j; public Nori1 x; public Baeu dae; public readonly List<Ae> ae = new List<Ae>(); public float t; public bool na, sijak; }      // dae는 엄지 내민 사람, na는 나도 붙었나
    readonly List<Jari> moimJari = new List<Jari>(); Moim dnMoim; float dnMoimT = 35;
    static string DnTteJang(string s) => s switch { "Danji" => "놀이터", "Sangga" => "문방구랑 상가", _ => "" };

    List<Nori1> DnTteDa() => NoriDa.FindAll(q => q.jang == DnTteJang(scene) && (scene == "Sangga" ? q.jong == 4 : q.pati || q.cls == "EolPan") && q.cls != "Ojing");

    void DnMoimJari()
    {
        moimJari.Clear(); dnMoimT = Random.Range(25f, 45f); var tj = DnTteJang(scene); if (tj != "" && dnAedeul) { var c = scene == "Danji" ? new Vector3(-1.2f, Here_, -5.2f) + EolMap.NolJa : scene == "Sangga" ? new Vector3(-15.2f, Here_, 5.5f) : me.transform.position + me.transform.forward * 3; moimJari.Add(new Jari { at = Gil.Near(c), w = "놀이할 사람 모으기", tte = true }); if (scene == "Danji") return; } if (!dnAedeul && new List<TteN>(TteJangso(scene)).Count > 0) moimJari.Add(new Jari { at = Gil.Near(scene == "Danji" ? new Vector3(-1.2f, Here_, -5.2f) + EolMap.NolJa : scene == "Sangga" ? new Vector3(-15.2f, Here_, 5.5f) : scene == "Un" ? new Vector3(0, Here_, -3.4f) : scene == "Pc" ? new Vector3(1, Here_, 2.4f) : scene == "Oh" ? new Vector3(-.4f, Here_, 2.2f) : scene == "Gyo" ? new Vector3(-1.4f, Here_, 5.1f) : new Vector3(1.5f, Here_, 4)), w = "여기여기 붙어라", tte = true }); if (!dnAedeul && scene == "Danji") moimJari.Add(new Jari { at = Gil.Near(new Vector3(1.5f, Here_, 4)), w = "여기여기 붙어라", tte = true }); if (!dnAedeul && scene == "Gyo" && Nol<global::Jiu>() is { } ju_) { var jp = ju_.stage.position; jp.y = Here_; moimJari.Add(new Jari { at = Gil.Near(jp), w = "지우개 따먹기 할 사람 모으기", tte = true, tn = (int)TteN.Jiu }); }
        foreach (var x in NoriDa)
        {
            if (!dnAedeul && !NamDoe(x) || x.jong != 2 || DnHap(x.sc) != scene || x.cls == "Bolgrim") continue; Thing d = x.cls == "Ddak" ? Nol<Ddak>(q => !q.rubber) : x.cls == "Gomu" ? Nol<Ddak>(q => q.rubber) : Nol<Duel>(q => q.GetType().Name == x.cls); if (!d) continue; var st = d is Duel u ? u.stage : ((Ddak)d).stage; if (!st) continue; var p = st.position; p.y = Here_; p = Gil.Near(p); while (moimJari.Exists(q => Ground(q.at - p).magnitude < 1.3f)) p = Gil.Near(p + Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * .8f); moimJari.Add(new Jari { at = p, w = x.name + " 할 사람 모으기", x = x, d = d });
        }
    }
    Jari DnMoimGakka(Vector3 p) { Jari j = null; float r = 1.15f; foreach (var q in moimJari) { if (GuBappa(q)) continue; float d = Ground(q.at - p).magnitude; if (d < r) { r = d; j = q; } } return j; }
    Vector3 DnEomjiJari(Moim m, int n) => Nae(m.dae, .10f, .66f + n * .062f, .34f);

    // ── 내가 외침 ──
    IEnumerator DnOechim(Jari j)
    {
        if (dnMoim != null) yield break; if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); var x = j.x; if (j.tte) { var all = DnTteDa(); int at = Random.Range(0, all.Count); if (bot) x = all.Find(q => q.name == dongW) ?? all[at]; else while (x == null) { var l = new List<string>(); for (int i = 0; i < 5 && i < all.Count; i++) l.Add(all[(at + i) % all.Count].name); l.Add("다른 놀이"); l.Add("그만"); yield return Gol(l.ToArray()); if (ui.picked < 0 || ui.picked == l.Count - 1) { Free(); dnGo = false; yield break; } if (ui.picked == l.Count - 2) at += 5; else x = all[(at + ui.picked) % all.Count]; } }
        var m = dnMoim = new Moim { j = j, x = x, dae = me, na = true }; me.Turn(boy.cam.yaw + 108); yield return new WaitForSeconds(.2f); DnMalhae(me, Malssi.Neo(Malssi.Get("나", "붙어라", "Dongne"), x.name), 3); yield return DnEomjiNaem(me, m, 0); int maks = x.jong == 4 ? 5 : 3; float jil = .55f;
        for (m.t = 0; m.t < 9 && dong; m.t += Time.deltaTime) { DnBureu(m, maks, jil); DnDanda(m); if (m.ae.Count >= maks && m.ae.TrueForAll(a => a.il == "모임" && a.jjotT > 0)) break; if (m.t > 4 && m.ae.Count >= (x.jong == 4 ? 2 : 1) && m.ae.TrueForAll(a => a.jjotT > 0)) break; if (m.t > 5 && m.ae.Count == 0) jil = 0; if (!bot && m.t > .6f && Pad.Use) { DnMoimPul(); Free(); dnGo = false; yield break; } boy.talk.Mark(j.at + Vector3.up * 1.6f, "E", "그만두기"); yield return null; }
        m.ae.RemoveAll(a => { if (a.b && a.jjotT > 0) return false; DnPul(a); return true; }); if (m.ae.Count == 0) { DnMalhae(me, Malssi.Get("나", "아무도", "Dongne")); DnMoimPul(); yield return new WaitForSeconds(1); Free(); dnGo = false; yield break; } yield return DnSijakHae(m);
    }
    IEnumerator DnEomjiNaem(Baeu b, Moim m, int n) { if (b.jit) b.jit.Clear(); Momjit.Eomji_(b, 0, 1); var p0 = Rest_(b, 0); yield return Over_(.3f, u => { if (b) Son1(b, 0, Vector3.Lerp(p0, DnEomjiJari(m, n), Ease_(u)), Mathf.Clamp01(u * 2)); }); if (b) Sfx.Play(b.ear, "tok", n == 0 ? .1f : .3f, 1 + .08f * n); }
    void DnDanda(Moim m) { if (!m.dae) return; void Ju(Baeu b) { if (b.jit) b.jit.Clear(); Momjit.Eomji_(b, 0, 1); } Ju(m.dae); Son1(m.dae, 0, DnEomjiJari(m, 0), 1); int n = 1; foreach (var a in m.ae) if (a.b && a.jjotT > 0) { Ju(a.b); Son1(a.b, 0, DnEomjiJari(m, n), 1); a.b.Look(m.dae); n++; } }
    // 놀고 싶은 애를 하나씩 부름. 급한 애가 먼저 옴
    float dnBuT; void DnBureu(Moim m, int maks, float jil)
    {
        if ((dnBuT -= Time.deltaTime) > 0 || m.ae.Count >= maks) return; dnBuT = Random.Range(.15f, .5f); Ae q = null; float best = 0; foreach (var a in ae) { if (!DnHanga(a) || a.b == m.dae || m.ae.Contains(a)) continue; float d = Ground(a.b.transform.position - m.j.at).magnitude; float s = (1.2f - d / 22) * (.4f + Seonggyeok.Of(a.s.who).geup); if (s > best) { best = s; q = a; } } if (q == null) return; q.il = "모임"; q.jjotT = 0; q.bappa = true; m.ae.Add(q); StartCoroutine(DnWaseo(q, m, m.ae.Count));
    }
    IEnumerator DnWaseo(Ae a, Moim m, int n)
    {
        a.b.Rise(); a.b.follow = null; a.b.Look(m.dae); float[] gak = m.dae == me ? new float[] { -62, -4, -112, 32, -34 } : new float[] { 66, -66, 108, -108, 28 }; var f = Quaternion.Euler(0, gak[(n - 1) % 5], 0) * m.dae.transform.forward; var to = Nae(m.dae, .10f, 0, .30f) + f * .41f; to.y = Here_; if (!Gil.Open(to)) to = Gil.Near(to); a.b.Go(to, Yaw_(Ground(m.dae.transform.position - to)), true); for (float t = 0; t < 9 && a.b && a.b.Going; t += Time.deltaTime) { if (dnMoim != m) yield break; yield return null; } if (!a.b || dnMoim != m) yield break; a.b.Halt(); if (Ground(a.b.transform.position - m.dae.transform.position).magnitude > 1.1f) { m.ae.Remove(a); DnPul(a); yield break; } DnMal(a, "붙음", 1); int k = 1; foreach (var q in m.ae) if (q != a && q.jjotT > 0) k++; yield return DnEomjiNaem(a.b, m, k); a.jjotT = 1;
    }
    void DnPul(Ae a) { if (!a.b) return; a.jjotT = 0; a.bappa = false; a.il = ""; a.t = Random.Range(.4f, 2); Momjit.Eomji_(a.b, 0, 0); Son1(a.b, 0, Rest_(a.b, 0), 0); a.b.Look((Baeu)null); a.b.Face(0); }
    void DnMoimPul() { var m = dnMoim; dnMoim = null; if (m == null) return; foreach (var a in m.ae) DnPul(a); if (m.dae) { Momjit.Eomji_(m.dae, 0, 0); Son1(m.dae, 0, Rest_(m.dae, 0), 0); var q = ae.Find(a => a.b == m.dae); if (q != null) DnPul(q); } }

    // ── 애가 외침 ── 딴 애들이 붙고, 나도 E로 붙을 수 있음. 내가 안 붙으면 저희끼리 놂
    void DnMoimT(float dt)
    {
        if (dnMoim != null) { var m = dnMoim; if (m.na) return; m.t += dt; if (!m.dae) { DnMoimPul(); return; } DnDanda(m); if (m.t > 1.2f && !m.sijak) { DnBureu(m, m.x.jong == 4 ? 4 : 1, .5f); boy.talk.Pyo(m.j.at + Vector3.up * 1.75f, m.x.name); } if (m.t > 16 && !m.sijak) { m.sijak = true; if (m.ae.Count == 0 || m.x.jong == 4 && m.ae.Count < 2) { DnMoimPul(); return; } StartCoroutine(DnJeohi(m)); } return; }
        if ((dnMoimT -= dt) > 0 || moimJari.Count == 0) return; dnMoimT = Random.Range(45f, 90f); var j = moimJari[Random.Range(0, moimJari.Count)]; Ae d = null; float best = 14; foreach (var a in ae) if (DnHanga(a) && !a.s.ttara) { float r = Ground(a.b.transform.position - j.at).magnitude * (1.4f - Seonggyeok.Of(a.s.who).geup); if (r < best) { best = r; d = a; } } if (d == null) return; var l = DnTteDa(); StartCoroutine(DnAeOechim(d, j, j.x ?? l[Random.Range(0, l.Count)]));
    }
    IEnumerator DnAeOechim(Ae a, Jari j, Nori1 x)
    {
        a.bappa = true; a.il = "모임"; a.b.Rise(); a.b.Go(j.at, Yaw_(Ground(me.transform.position - j.at)), true); for (float t = 0; t < 10 && a.b && a.b.Going; t += Time.deltaTime) yield return null; if (!a.b) yield break; if (dnMoim != null || dnGo) { DnPul(a); yield break; } a.b.Halt(); var m = dnMoim = new Moim { j = j, x = x, dae = a.b }; var s = Malssi.Neo(Malssi.Get(a.s.who, "붙어라", "Dongne"), x.name); if (s != "") DnMalhae(a.b, s, 3); yield return DnEomjiNaem(a.b, m, 0);
    }
    // 외치는 데 가까이 있으면 E로 붙음. 뭘 눌렀으면 true
    bool DnMoimE(Vector3 p) { var m = dnMoim; if (m == null || m.na || m.sijak || !m.dae || Ground(m.dae.transform.position - p).magnitude > 2) return false; boy.talk.Mark(m.dae.transform.position + Vector3.up * 1.62f, "E", m.x.name + " 붙기"); if (!Pad.Use) return false; StartCoroutine(DnNaButgi(m)); return true; }
    IEnumerator DnNaButgi(Moim m)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); m.na = true; if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); var f = Ground(me.transform.position - m.dae.transform.position); f = f.sqrMagnitude > .01f ? f.normalized : m.dae.transform.forward; m.dae.Turn(Yaw_(f)); me.Go(m.dae.transform.position + f * .60f, Yaw_(-f)); for (float t = 0; t < 2 && me.Going; t += Time.deltaTime) { DnDanda(m); yield return null; } me.Halt(); me.Look(m.dae); int n = 1; foreach (var a in m.ae) if (a.jjotT > 0) n++; Momjit.Eomji_(me, 0, 1); var p0 = Rest_(me, 0); yield return Over_(.3f, u => { DnDanda(m); Son1(me, 0, Vector3.Lerp(p0, DnEomjiJari(m, n), Ease_(u)), Mathf.Clamp01(u * 2)); }); Sfx.Play(boy.ear, "tok", .3f, 1.2f); int need = m.x.jong == 4 ? 2 : 0;
        for (float t = 0; t < 7; t += Time.deltaTime) { DnBureu(m, m.x.jong == 4 ? 4 : 2, .5f); DnDanda(m); Son1(me, 0, DnEomjiJari(m, n), 1); if (t > .7f && m.ae.Count >= need && m.ae.TrueForAll(a => a.jjotT > 0)) break; yield return null; } m.ae.RemoveAll(a => { if (a.b && a.jjotT > 0) return false; DnPul(a); return true; }); yield return DnSijakHae(m);
    }

    // ── 시작 ── 끝나면 용돈 조금. 진 사람이 내는 것도 아니고 그날 운으로 친 셈
    IEnumerator DnSijakHae(Moim m)
    {
        for (float t = 0; t < .5f; t += Time.deltaTime) { DnDanda(m); if (m.dae != me) Son1(me, 0, DnEomjiJari(m, m.ae.Count + 1), 1); yield return null; } float cy = boy.cam.yaw; var dae = m.dae; foreach (var b in All) if (b && b.jit && (b == me || m.ae.Exists(a => a.b == b) || b == dae)) b.Face(2); yield return new WaitForSeconds(.35f); var foe = dae != me ? dae : m.ae[0].b; string who = foe.who; Momjit.Eomji_(me, 0, 0); Son1(me, 0, Rest_(me, 0), 0); DnMoimPul(); dnEokkae = null; var x = m.x;
        foreach (var a in ae) if (a.b && a.b.Tago) { a.bappa = true; StartCoroutine(DnNaeri(a)); } if (x.jong == 2 && m.j.d) { yield return Fade(true, .3f); for (float t = 0; t < 2 && ae.Exists(a => a.b && a.b.Tago); t += Time.deltaTime) yield return null; foreach (var a in ae) { a.jjot = null; } dnNolda = true; if (x.cls == "Ddak") yield return Ddakji(who); else if (x.cls == "Gomu") { var d = (Ddak)m.j.d; int a = Random.Range(0, 4), b = (a + Random.Range(1, 4)) % 4; int P(int i) => i < 2 ? i + 6 : i + 7; d.mine_ = new Card(P(a), 0) { hue = Random.Range(0, 7) }; d.his_ = new Card(P(b), 0) { hue = Random.Range(0, 7) }; yield return Nol_(d, who); } else if (x.cls == "Paeng") yield return Paengi_(who); else yield return Nol_(m.j.d, who); dnNolda = false; if (!boy) yield break; DnSangdon(ae.Find(a => a.b && a.b.who == who)); foreach (var a in ae) if (!a.bappa) { a.il = ""; a.t = Random.Range(.5f, 3); } black = false; me.transform.rotation = Quaternion.Euler(0, cy, 0); Free(); boy.cam.yaw = cy; boy.cam.Jump(); dnGo = false; yield break; }
        // 떼로 하는 놀이. 장면을 새로 열어야 해서 동네를 적어 두고 다녀옴
        string yeogi = scene; dnMunAt = me.transform.position; yield return Fade(true, .3f); DnDamgi(); if (gpan != null) { gpan.Chiugi(); gpan = null; } ae.Clear(); gongDa.Clear(); dnDora = true; dnNolda = true; yield return Hanpan(x); dnNolda = false; if (N("이김") > 0) { Purse.Money(300); } gaS = yeogi; dnGo = false;
    }
    bool dnNolda, dnDora;
    void DnSangdon(Ae a) { bool i = N("이김") > 0; if (i) { Purse.Money(200); Sfx.Play(boy.ear, "coin", .5f); } if (a != null && N("비김") == 0) StartCoroutine(After(.5f, () => DnMal(a, i ? "졌다" : "이겼다", 1))); }
    // 저희끼리 놀기. 둘씩 마주 쪼그려 앉아서 한참 놂. 떼 놀이면 술래잡기를 함
    IEnumerator DnJeohi(Moim m)
    {
        var l = new List<Ae>(m.ae.FindAll(a => a.jjotT > 0)); var d = ae.Find(a => a.b == m.dae); if (d != null) l.Insert(0, d); foreach (var a in m.ae) if (!l.Contains(a)) DnPul(a); dnMoim = null; foreach (var a in l) { if (!a.b) continue; Momjit.Eomji_(a.b, 0, 0); Son1(a.b, 0, Rest_(a.b, 0), 0); a.jjotT = 0; a.b.Face(2); } yield return new WaitForSeconds(.6f); l.RemoveAll(a => !a.b); if (l.Count < 2) { foreach (var a in l) DnPul(a); yield break; }
        if (m.x.jong == 4) { foreach (var a in l) a.b.Face(0); int su = Random.Range(0, l.Count); for (int k = 0; k < 4 && dong; k++) { var s = l[su]; if (!s.b) break; int to = (su + Random.Range(1, l.Count)) % l.Count; if (!l[to].b) break; foreach (var a in l) if (a != s && a.b) { a.bappa = false; DnDomang(a, s.b); a.bappa = true; } float t = 0; for (; t < 9 && s.b && l[to].b; t += Time.deltaTime) { if (Time.frameCount % 16 == 0 || !s.b.Going) s.b.Go(l[to].b.transform.position, null, true); if (!l[to].b.Going) { l[to].bappa = false; DnDomang(l[to], s.b); l[to].bappa = true; } if (Ground(s.b.transform.position - l[to].b.transform.position).magnitude < .75f) break; yield return null; } if (!s.b || !l[to].b) break; s.b.Halt(); l[to].b.Halt(); yield return DnTuk(s.b, l[to].b, false); DnMal(l[to], "맞음", .6f); su = to; yield return new WaitForSeconds(.8f); } }
        else { var a = l[0]; var b = l[1]; var c = m.j.at; var x = a.b.transform.right * .42f; a.b.Go(Gil.Near(c - x), Yaw_(x)); b.b.Go(Gil.Near(c + x), Yaw_(-x)); for (float t = 0; t < 3 && a.b && b.b && (a.b.Going || b.b.Going); t += Time.deltaTime) yield return null; if (a.b && b.b) { a.b.Halt(); b.b.Halt(); a.b.Turn(Yaw_(Jjog(a.b, b.b))); b.b.Turn(Yaw_(Jjog(b.b, a.b))); a.b.Body("쪼그림"); b.b.Body("쪼그림"); a.b.Look(c + Vector3.up * .1f); b.b.Look(c + Vector3.up * .1f); for (int k = 0; k < 6 && a.b && b.b && dong; k++) { yield return new WaitForSeconds(Random.Range(2f, 4f)); var q = k % 2 == 0 ? a : b; if (!q.b) break; if (Random.value < .5f && q.b.jit) q.b.jit.Play(Random.value < .5f ? "가리킴" : "끄덕"); if (Random.value < .5f) { q.b.Face(Random.value < .5f ? 2 : 3); var f = q; StartCoroutine(After(1.4f, () => { if (f.b) f.b.Face(0); })); } } } }
        foreach (var a in l) if (a.b) { a.b.Rise(); DnPul(a); }
    }
}
#endif
