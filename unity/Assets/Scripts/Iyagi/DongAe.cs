#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네 애들. 저마다 돌아다니고, 저희끼리 장난치고, 기구 타고, 공 차고, 내가 꺼낸 장난감을 구경하러 오고, 때 되면 딴 데로 감
// 급한 정도랑 눈치는 Seonggyeok 표. bappa면 딴 코루틴이 몸을 쓰는 중이라 여기서 안 건드림
public partial class Iyagi
{
    class Ae { public DongSesang.Saram s; public Baeu b; public string il = "", was = ""; public string malS; public float t, jil = 1, malT; public bool bappa; public Gong1 gong; public Baeu jjot; public float jjotT, gilT; public int gu; }
    readonly List<Ae> ae = new List<Ae>(); float dnMalT, dnGilT, dnDeulT = 8, dnGuT; static readonly string[] DnBeo = { "발구르기", "기지개", "콩콩", "머리긁", "발장난", "뒷짐" };

    void DnSeum(DongSesang.Saram s, Vector3 p, float yaw) { Come(new[] { s.who, p.x.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), p.z.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), yaw.ToString("0") }); var b = Find(s.who); if (!b) return; ae.Add(new Ae { s = s, b = b, t = Random.Range(.2f, 3) }); gpan.Saram(b.transform); if (s.ttara) b.Follow(me, ae.Count % 3); }
    // 말. 나랑 가까울 때만, 같은 애가 너무 자주 안 하게. must가 1이면 꼭
    bool DnMal(Ae a, string ttae, float must = 0, string nugu = null, int kind = 0)
    {
        if (!a.b || !me || Ground(a.b.transform.position - me.transform.position).magnitude > 9 || must < 1 && (a.malT > 0 || dnMalT > 0 || Random.value > Mathf.Max(must, .35f))) return false; var s = Malssi.Neo(Malssi.Get(a.s.who, ttae, "Dongne"), nugu); if (s == "" || s == a.malS && must < 1) return false; a.malS = s; a.malT = Random.Range(9f, 18f); dnMalT = 2.2f; DnMalhae(a.b, s, kind); return true;
    }
    void DnMalhae(Baeu b, string s, int kind = 0) { if (string.IsNullOrEmpty(s)) return; if (b == me && MulBo_) Jeonseon.Bonae(31, w => { w.Write(s); w.Write((byte)kind); }); b.Say(s, .22f); ui.Tell(b.head, s, kind, Read(s) + .5f, ""); }

    void DnAe(float dt)
    {
        dnMalT -= dt; dnGilT -= dt; if (game) return; DnGugyeong(dt); DnDeureo(dt);
        for (int i = ae.Count - 1; i >= 0; i--)
        {
            var a = ae[i]; if (!a.b) { ae.RemoveAt(i); continue; } a.malT -= dt; a.jil = Mathf.Min(1, a.jil + dt * .018f); bool bil = ChDan.taken.Contains(a.b.act); if (bil != a.b.frozen && !a.bappa) { a.b.frozen = bil; if (!bil) { a.b.Halt(); a.il = ""; a.t = 1; } } if (bil || a.bappa) continue;
            if (a.jjot) { DnJjot(a, dt); continue; } if (a.b.kkeul != null) continue; a.t -= dt; if (!a.s.ttara && !a.b.Tago && a.il != "모임" && (a.s.naga -= dt) <= 0 && a.il != "나가기") { DnNagagi(a); continue; }
            if (a.s.ttara) { if (!a.b.follow && !a.b.Tago) a.b.Follow(me, i % 3); if (a.t < 0) { a.t = Random.Range(9f, 20f); DnMal(a, "따라옴"); } continue; }
            switch (a.il)
            {
                case "나가기": if (!a.b.Going || a.t < 0) { a.s.jangso = a.was; a.s.naga = Random.Range(60f, 150f); a.s.ilt = false; Off(a.b); ae.RemoveAt(i); } continue;
                case "걷기": if (a.b.Going && a.t > -12) continue; a.b.Halt(); a.il = ""; a.t = Random.Range(.5f, 3.5f); if (Random.value < .4f && a.b.jit) a.b.jit.Play(DnBeo[Random.Range(0, DnBeo.Length)]); continue;
                case "기구": if (a.t < 0) { a.bappa = true; StartCoroutine(DnNaeri(a)); } continue;
                case "모임": continue;
            }
            if (a.t > 0) continue; if (a.b.body != "") a.b.Body(""); DnGoreugi(a);
        }
    }
    IEnumerator DnNaeri(Ae a) { yield return Naeryeowa(a.b, false, null, 0); if (!a.b) yield break; a.bappa = false; a.il = ""; a.t = Random.Range(.3f, 2); }
    // 다음에 뭐 할까
    void DnGoreugi(Ae a)
    {
        var g = Seonggyeok.Of(a.s.who); float w1 = 1.1f, w2 = .9f, w3 = scene == "Maeul" ? 1.5f + g.ppa : 0, w4 = .5f, w5 = Mathf.Max(0, g.geup - .25f) * 1.1f, w6 = .35f; if (a.was == "둘이") w2 = .1f; if (a.was == "기구") w3 *= .3f; if (Ground(a.b.transform.position - me.transform.position).magnitude > 7 || me.act.reachW > 0) w5 = 0; float r = Random.value * (w1 + w2 + w3 + w4 + w5 + w6);
        if ((r -= w1) < 0) { if (dnGilT > 0) return; dnGilT = .12f; a.il = a.was = "걷기"; a.t = 14; a.b.pace = Random.Range(.85f, 1.05f); a.b.Look((Baeu)null); a.b.Go(DnBinJari(11), Random.Range(0, 360), Random.value < g.ppa * .5f); return; }
        if ((r -= w2) < 0) { Ae q = null; float best = 6; foreach (var o in ae) if (o != a && DnHanga(o) && !o.s.ttara && o.il != "기구") { float d = Ground(o.b.transform.position - a.b.transform.position).magnitude; if (d < best) { best = d; q = o; } } if (q != null) { StartCoroutine(DnDuriseo(a, q)); return; } a.t = 1; return; }
        if ((r -= w3) < 0) { a.il = a.was = "기구"; a.t = Random.Range(18f, 40f); StartCoroutine(Nolja(a.b)); return; }
        if ((r -= w4) < 0) { a.was = "구경"; a.t = Random.Range(2f, 5f); a.b.Look(me); if (a.b.jit) a.b.jit.Play("갸웃"); DnMal(a, "딴소리"); return; }
        if ((r -= w5) < 0) { StartCoroutine(DnJangnan(a, me)); return; }
        a.was = "쪼그림"; a.t = Random.Range(4f, 9f); a.b.Body("쪼그림"); a.b.Look(a.b.transform.position + a.b.transform.forward * .4f);
    }
    // 둘이 붙어서 장난. 치면 받아치기도 하고 쫓아가기도 함
    IEnumerator DnDuriseo(Ae a, Ae q)
    {
        a.bappa = q.bappa = true; q.b.Halt(); q.b.follow = null; if (q.b.body != "") q.b.Body(""); q.b.Look(a.b); a.was = q.was = "둘이"; float g = Seonggyeok.Of(a.s.who).geup, r = Random.value; string w = r < .25f + .35f * g ? "툭" : r < .65f ? "손뼉" : r < .85f ? "귓속말" : "등짝"; var e = Do($"{w} {a.s.who} {q.s.who}") as IEnumerator; if (e != null) yield return e; if (!a.b || !q.b) { a.bappa = q.bappa = false; yield break; }
        if (w is "툭" or "등짝") { DnMal(q, "맞음", .5f); q.b.Face(3); float hu = Seonggyeok.Of(q.s.who).geup; yield return new WaitForSeconds(.5f); if (a.b && q.b && Random.value < hu) { if (Random.value < .5f) { a.bappa = q.bappa = false; DnJjotda(q, a.b, 8); DnDomang(a, q.b); yield break; } e = Do($"툭 {q.s.who} {a.s.who}") as IEnumerator; if (e != null) yield return e; } } else { if (a.b) a.b.Face(2); if (q.b) q.b.Face(2); yield return new WaitForSeconds(1.4f); }
        if (a.b) a.b.Face(0); if (q.b) q.b.Face(0); a.bappa = q.bappa = false; a.il = q.il = ""; a.t = Random.Range(.5f, 3); q.t = Random.Range(1f, 4);
    }
    // 나한테 와서 툭 치고 튐. 잡아서 갚아 줄 수 있음(F)
    IEnumerator DnJangnan(Ae a, Baeu b)
    {
        a.bappa = true; a.was = "장난"; a.b.Look(b); for (float t = 0; t < 5 && a.b; t += Time.deltaTime) { if (dnGo || !free || me.Tago || global::Bikyeo.Guseok) { a.bappa = false; a.il = ""; a.t = 2; yield break; } float d = Ground(b.transform.position - a.b.transform.position).magnitude; if (d < .8f) break; if (!a.b.Going || Ground(a.b.Goal - b.transform.position).magnitude > .9f) a.b.Go(b.transform.position - Jjog(a.b, b) * .55f, null, true); yield return null; } if (!a.b) yield break; a.b.Halt();
        if (Ground(b.transform.position - a.b.transform.position).magnitude < 1.0f && !b.Tago) { bool deung = Seonggyeok.Of(a.s.who).him > .5f; yield return DnTuk(a.b, b, deung); if (a.b) { DnMal(a, "치고튐", .45f); a.bappa = false; DnDomang(a, b); yield break; } } if (a.b) { a.bappa = false; a.il = ""; a.t = 2; }
    }
    // 서로 걸어가는 중에도 되는 짧은 툭. 손을 뻗어 치고 바로 거둠
    IEnumerator DnTuk(Baeu a, Baeu b, bool ssege)
    {
        int i = Son_(a, b.transform.position); float s = Sd_(i); Momjit.Crisp(a, .7f); Mohjim(a, i, .10f); Vector3 Up() => Nae(a, .17f * s, ssege ? 1.06f : .98f, .10f); Vector3 Hit() => Sal(b, a.transform.position, ssege ? .84f : .875f); bool na = a == me; float ppa = 0; if (na) { ppa = boy.walk.vel.magnitude; if (ppa < 2) ppa = 0; else ssege = true; boy.walk.busy = true; a.folk.speed = 0; }      // 뛰어오면서 치면 어깨로 밀치기
        yield return Over_(.13f, u => { if (!a || !b) return; a.transform.rotation = Quaternion.RotateTowards(a.transform.rotation, Quaternion.LookRotation(Jjog(a, b)), 720 * Time.deltaTime); if (ppa > 0 && a.cc && a.cc.enabled && Ground(b.transform.position - a.transform.position).magnitude > .50f) { a.cc.Move(Jjog(a, b) * ppa * .8f * Time.deltaTime); a.folk.speed = ppa * .7f; } Son1(a, i, Vector3.Lerp(Rest_(a, i), Up(), Ease_(u)), Mathf.Clamp01(u * 2)); }); yield return Over_(.07f, u => { if (a && b) Son1(a, i, Vector3.Lerp(Up(), Hit(), u * u), 1); }); if (!a || !b) { if (na) boy.walk.busy = false; yield break; }
        float far = Ground(b.transform.position - a.transform.position).magnitude; if (far < .85f) { if (!b.GetComponent<NamMom>()) Bump_(b, Jjog(a, b), ssege ? 1.1f : .55f); if (NamId(b) is var ni && ni >= 0 && ni != Jeonseon.Na) { if (na) { Jeonseon.Bonae(32, w => w.Write((byte)Mathf.Clamp(ppa * 20, 0, 255)), ni); a.folk.speed = 0; if (ppa > 0) Bump_(a, -Jjog(a, b), .6f); } } else if (!b.mine) { b.Millim(Jjog(a, b), ssege ? .16f : .06f, .25f); if (b.jit) b.jit.Play("움찔"); } Sfx.Play(b.ear, ssege ? "slap" : "tok", ssege ? .34f : .26f, Random.Range(.95f, 1.1f)); } var at = Hit(); StartCoroutine(Geodum(a, i, at)); yield return new WaitForSeconds(.10f); if (na) boy.walk.busy = false;
    }

    // ── 쫓고 도망가기 ──
    void DnJjotda(Ae a, Baeu b, float sec) { if (!a.b || a.b.Tago || !b) return; a.b.follow = null; a.b.Rise(); a.jjot = b; a.jjotT = sec; a.gilT = 0; DnMal(a, "쫓기", .8f); }
    void DnDomang(Ae a, Baeu b) { if (!a.b || a.b.Tago) return; a.il = "걷기"; a.t = 6; var d = -Jjog(a.b, b); var c = a.b.transform.position; Vector3 best = c; float s = -9; for (int i = 0; i < 10; i++) { var p = c + Quaternion.Euler(0, Random.Range(-75f, 75f), 0) * d * Random.Range(3.5f, 6.5f); if (!Gil.Open(p)) continue; float q = Ground(p - b.transform.position).magnitude; if (q > s) { s = q; best = p; } } a.b.Look((Baeu)null); a.b.Go(s < 0 ? DnBinJari(9) : best, null, true); }
    void DnJjot(Ae a, float dt)
    {
        var b = a.jjot; a.jjotT -= dt; a.gilT -= dt; if (!b || !b.isActiveAndEnabled || b.Tago || a.jjotT < 0 || b == me && !free) { a.jjot = null; a.b.Halt(); a.il = ""; a.t = 1; if (a.jjotT < 0) DnMal(a, "도망", .6f); return; } float d = Ground(b.transform.position - a.b.transform.position).magnitude; a.b.Look(b);
        if (d < .72f) { a.jjot = null; a.b.Halt(); a.bappa = true; StartCoroutine(DnJabatda(a, b)); return; } if (a.gilT < 0) { a.gilT = .28f; a.b.Go(b.transform.position + b.transform.forward * b.folk.speed * .25f, null, true); }
    }
    IEnumerator DnJabatda(Ae a, Baeu b) { yield return DnTuk(a.b, b, true); DnMal(a, "잡음", .8f); yield return new WaitForSeconds(.6f); if (!a.b) yield break; a.bappa = false; a.il = ""; a.t = Random.Range(1f, 3); }

    // ── 구경하러 오기 ── 내가 장난감을 꺼내 놀면 가까운 애 둘이 와서 봄
    void DnGugyeong(float dt)
    {
        bool nol = Meok.one && Meok.one.Busy; if ((dnGuT -= dt) > 0) return; dnGuT = .6f; int n = 0; foreach (var a in ae) if (a.gu > 0) { if (!nol || !a.b) { a.gu = 0; if (a.b && !a.bappa) { a.b.Look((Baeu)null); if (a.il == "구경") { a.il = ""; a.t = Random.Range(.3f, 1.5f); } } } else n++; } if (!nol || n > 1) return;
        Ae q = null; float best = 8; foreach (var a in ae) if (a.gu == 0 && DnHanga(a) && !a.s.ttara) { float d = Ground(a.b.transform.position - me.transform.position).magnitude * (1.5f - Seonggyeok.Of(a.s.who).nun); if (d < best) { best = d; q = a; } } if (q == null) return; q.gu = 1; q.il = "구경"; q.t = 60; var f = me.transform.forward; Vector3 to = me.transform.position; for (int i = 0; i < 6; i++) { to = me.transform.position + Quaternion.Euler(0, (n == 0 ? 1 : -1) * (55 + i * 18), 0) * f * 1.25f; if (Gil.Open(to)) break; } q.b.Rise(); q.b.Go(to, Yaw_(me.transform.position - to), best > 3); q.b.Look(me); StartCoroutine(After(2.2f, () => { if (q.b && q.gu > 0) DnMal(q, "구경", .9f); }));
    }
    // ── 오고 가기 ── 화면 한가운데서 생기거나 사라지지 않게 늘 길목으로
    void DnNagagi(Ae a) { var l = munDa.FindAll(q => q.sc == "?" || System.Array.IndexOf(DongSesang.Yeop(scene), q.sc) >= 0); if (l.Count == 0 || ae.Count < 3) { a.s.naga = Random.Range(20f, 60f); return; } var m = l[Random.Range(0, l.Count)]; a.b.Rise(); a.b.follow = null; a.b.Look((Baeu)null); a.il = "나가기"; a.was = m.sc == "?" ? DongSesang.Dareun(scene) : m.sc; a.t = 25; a.b.Go(m.jip, null); DnMal(a, "감", .7f); }
    void DnDeureo(float dt)
    {
        // 딴 데서 여기로 온 애는 길목에서 걸어 들어옴. 여기가 휑하면 빨리 옴
        if ((dnDeulT -= dt) > 0) return; dnDeulT = Random.Range(2f, 5f); if (munDa.Count == 0) return; if (DongSesang.Yeop(scene).Length > 0 && ae.Count < 4) { var l = se.saram.FindAll(q => q.jangso != scene && !q.ttara); if (l.Count > 0) l[Random.Range(0, l.Count)].jangso = scene; }
        foreach (var s in se.saram) { if (s.jangso != scene || ae.Exists(a => a.s == s)) continue; var l = munDa.FindAll(q => q.sc == "?" || System.Array.IndexOf(DongSesang.Yeop(scene), q.sc) >= 0); if (l.Count == 0) return; var m = l[Random.Range(0, l.Count)]; var p = Gil.Near(m.jip); s.naga = Random.Range(70f, 170f); DnSeum(s, p, Yaw_(Ground(m.at - m.jip))); var a_ = ae[ae.Count - 1]; a_.il = "걷기"; a_.t = 14; a_.b.Go(DnBinJari(8), null, Random.value < .4f); return; }
    }
}
#endif
