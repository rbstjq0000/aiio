#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 애들이랑 서로 하는 짓. F를 톡 누르면 툭 치고, 꾹 누르면 고름(손뼉, 어깨동무, 같이 다니기, 주기)
public partial class Iyagi
{
    void DnDo(string s) { var e = Do(s); if (e != null) StartCoroutine(e); }
    float dnF = -1; Baeu dnEokkae; string dnKeys = "";
    Ae DnApae(float r) { Ae q = null; var p = me.transform.position; foreach (var a in ae) { if (!a.b || !a.b.isActiveAndEnabled || a.b.Tago || a.b.frozen || a.il == "모임") continue; var d = Ground(a.b.transform.position - p); float far = d.magnitude * (1 + Vector3.Angle(d, me.transform.forward) / 260); if (far < r) { r = far; q = a; } } return q; }
    void DnJitF(float dt)
    {
        if (GaepF()) return;
        if (JulNa) { DnKeys("F", JulJong(Jeonseon.Na) == 1 ? "어깨동무 풀기" : "기차 풀기", "Space", "폴짝"); if (Pad.Jit) JulHaesan(); dnF = -1; return; }
        if (dnEokkae) { DnKeys("F", "어깨동무 풀기"); if (Pad.Jit) { DnDo("어깨동무 나 끝"); dnEokkae = null; dnF = -1; } return; }
        if (NamJitF(dt)) return; var a = DnApae(1.35f); if (a == null || Jikjeop && me.tt.tam != null) { if (inTta) DnKeys("Shift", "발 맞춰 밀기", "Space", "뛰기", "R", "벗기"); else if (dnDamS != null && dnDamN < 8) DnKeys("Space", dnDamS); else DnKeys(); dnF = -1; return; } DnKeys("F", "툭 치기", "F 꾹", "고르기");
        if (Pad.Jit) dnF = 0; if (dnF < 0) return; if (Pad.JitNul) { dnF += dt; if (dnF < .38f) return; dnF = -1; StartCoroutine(DnGoreum(a)); return; } dnF = -1; StartCoroutine(DnNaTuk(a));
    }
    void DnKeys(params string[] k) { if (Jikjeop) return; var s = string.Join("|", k); if (s == dnKeys) return; dnKeys = s; ui.Keys(k); }
    // 툭. 그 애 성질대로 받아치거나, 쫓아오거나, 삐짐
    IEnumerator DnNaTuk(Ae a)
    {
        if (Jikjeop) DnBom(false); dnGo = true; StartCoroutine(DnYeopmoseup(a.b)); bool jjot = a.jjot == me; yield return DnTuk(me, a.b, false); dnGo = false; if (!a.b || a.bappa) yield break; if (jjot) { a.jjot = null; a.b.Halt(); } a.bappa = true; a.b.Halt(); a.b.Look(me); a.b.Face(3); bool ttara = a.s.ttara; float g = Seonggyeok.Of(a.s.who).geup; DnMal(a, "툭맞음", .9f); yield return new WaitForSeconds(.45f); if (!a.b) yield break; float r = Random.value; a.b.Face(0);
        if (!ttara && r < g * .7f) { a.bappa = false; DnJjotda(a, me, 9); yield break; } if (r < .75f && Ground(a.b.transform.position - me.transform.position).magnitude < .95f && free && !me.Tago) yield return DnTuk(a.b, me, r > .6f); else if (a.b.jit) a.b.jit.Play("움찔"); if (!a.b) yield break; a.bappa = false; a.il = ""; a.t = Random.Range(1f, 3);
    }
    // 둘이 옆모습으로 보이게 카메라를 옆으로 돌림
    IEnumerator DnYeopmoseup(Baeu b) { var c = boy.cam; float a = Yaw_(Ground(b.transform.position - me.transform.position)), y0 = c.yaw, r = Mathf.DeltaAngle(a, y0); if (Mathf.Abs(r) is > 50 and < 130) yield break; float to = y0 + Mathf.DeltaAngle(y0, a + (r >= 0 ? 68 : -68)); for (float t = 0; t < .55f; t += Time.deltaTime) { c.yaw = Mathf.LerpAngle(y0, to, Ease_(t / .55f)); yield return null; } }
    IEnumerator DnGakkai(Ae a) { StartCoroutine(DnYeopmoseup(a.b)); a.bappa = true; a.b.Halt(); a.b.follow = null; a.b.Rise(); a.b.Look(me); me.Look(a.b); yield return null; }
    IEnumerator DnGoreum(Ae a)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); yield return DnGakkai(a); bool ju = sonGong != null || DnJulgeo(out _); string tt = a.s.ttara ? "그만 따라와" : "같이 다니자"; var l = new List<string> { "손뼉", "어깨동무", tt }; if (ju) l.Add("이거 줄게"); l.Add("그만"); yield return Gol(l.ToArray()); var w = ui.picked >= 0 && ui.picked < l.Count ? l[ui.picked] : "그만";
        yield return DnHagi(a, w switch { "같이 다니자" or "그만 따라와" => "따라와", "이거 줄게" => "주기", _ => w });
    }
    // 끝나면 몸을 돌려줌
    IEnumerator DnHagi(Ae a, string w)
    {
        dnGo = true; if (a.b && w == "손뼉") { if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); yield return Do("손뼉 나 " + a.s.who) as IEnumerator; if (a.b) { a.b.Face(2); DnMal(a, "손뼉", .9f); } }
        else if (a.b && w == "어깨동무") { if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); float ey = me.transform.eulerAngles.y; float es = me.transform.InverseTransformPoint(a.b.transform.position).x >= 0 ? 1 : -1; var et = me.transform.position + me.transform.right * es * .36f; if (!Gil.Open(et)) et = me.transform.position - me.transform.right * es * .36f; a.b.Go(et, ey); for (float t = 0; t < 2.5f && a.b && a.b.Going; t += Time.deltaTime) yield return null; if (a.b) { a.b.Halt(); a.b.Turn(ey); } yield return new WaitForSeconds(.35f); DnDo("어깨동무 나 " + a.s.who); for (float t = 0; t < 5.6f && a.b && a.b.kkeul == null; t += Time.deltaTime) yield return null; if (a.b && a.b.kkeul != null) { dnEokkae = a.b; DnMal(a, "어깨동무", .9f); StartCoroutine(DnEokJae(a)); } else DnDo("어깨동무 나 끝"); }
        else if (a.b && w == "따라와") { bool on = !a.s.ttara; if (on) { yield return DnEojeot(me, "이리와"); DnMal(a, "따라감", 1); a.s.ttara = true; a.il = "따라"; a.t = 10; } else { a.s.ttara = false; a.b.follow = null; a.s.naga = Random.Range(60f, 150f); DnMal(a, "그만따라감", 1); a.il = ""; a.t = 2; } }
        else if (a.b && w == "주기") yield return DnJugi(a);
        me.Look((Baeu)null); if (a.b && w != "주기") { a.bappa = false; } if (free == false) Free(); dnGo = false;
    }
    IEnumerator DnEojeot(Baeu b, string s) { if (b.jit) b.jit.Play(s); yield return new WaitForSeconds(.7f); }
    // 어깨동무하고 다니는 동안. 놀이터 기구나 문 앞에서는 저절로 풀림
    IEnumerator DnEokJae(Ae a) { while (dnGo) yield return null; a.bappa = true; float kki = 0; while (a.b && dnEokkae == a.b && a.b.kkeul != null && !dnGo && kki < .22f) { kki = Gil.Open(a.b.transform.position) ? 0 : kki + Time.deltaTime; yield return null; } if (dnEokkae == a.b) dnEokkae = null; DnDo("어깨동무 나 끝"); yield return new WaitForSeconds(.5f); if (a.b) { a.bappa = false; a.il = ""; a.t = 1; } }

    // ── 주기 ── 손에 든 공이나 주머니에 든 것. 과자는 먹고, 장난감은 좀 갖고 놀다 돌려줌
    static bool DnJulgeo(out List<int> l) { l = new List<int>(); for (int k = 0; k < Purse.Kinds; k++) if (Purse.Have(k) > 0 && !(k is 9 or 22 or > 28 and < 33)) l.Add(k); return l.Count > 0; }
    IEnumerator DnJugi(Ae a)
    {
        int k = -9; Gong1 o = sonGong; if (o == null) { if (!DnJulgeo(out var l)) { a.bappa = false; yield break; } if (l.Count > 5) l.RemoveRange(5, l.Count - 5); if (l.Count == 1) k = l[0]; else { var s = l.ConvertAll(x => Purse.Names[x]); s.Add("그만"); if (dnBot > 0) ui.picked = dnBot++ % 2 == 1 ? 0 : 4; else yield return Gol(s.ToArray()); if (ui.picked < 0 || ui.picked >= l.Count) { a.bappa = false; yield break; } k = l[ui.picked]; } }
        var d = Ground(a.b.transform.position - me.transform.position); if (d.magnitude is > .74f or < .5f) { me.Go(a.b.transform.position - d.normalized * .62f, Yaw_(d)); for (float t = 0; t < 2 && me.Going; t += Time.deltaTime) yield return null; me.Halt(); d = Ground(a.b.transform.position - me.transform.position); } me.Turn(Yaw_(d)); a.b.Turn(Yaw_(-d)); yield return new WaitForSeconds(.3f); if (!a.b) yield break; Transform t_; bool du = false;
        if (o != null) { o.won = 1; t_ = o.t; du = Du(o); } else { t_ = new GameObject("주는 것").transform; t_.gameObject.AddComponent<MeshFilter>().sharedMesh = Meok.Look_(k, out var mt); t_.gameObject.AddComponent<MeshRenderer>().sharedMaterials = mt; left.Add(t_.gameObject); }
        Vector3 A() => o != null ? DnSonjari(me, du) : Nae(me, .14f, .66f, .16f); Vector3 M() => (Nae(me, .02f, .84f, .30f) + Nae(a.b, .02f, .84f, .30f)) / 2; Vector3 B() => o != null ? DnSonjari(a.b, du) : Nae(a.b, .10f, .76f, .22f); float h = o != null ? Ban(o) : .03f; void Jab(Baeu b, Vector3 p, float w) { var r = b.transform.right; Son1(b, 0, p + r * (du ? h * .9f : .02f) - b.transform.forward * .02f, w); if (du) Son1(b, 1, p - r * h * .9f - b.transform.forward * .02f, w); } if (o != null) foreach (var g in me.folk.grip) g.w = 0; if (k >= 0) Purse.Give(k, -1);
        yield return Over_(.42f, u => { if (!a.b) return; var p = Vector3.Lerp(A(), M(), Ease_(u)); t_.position = p; Jab(me, p, 1); Jab(a.b, p, Mathf.Clamp01(u * 2 - .9f)); }); if (!a.b) yield break; Sfx.Play(a.b.ear, o != null ? "tok" : "rustle", .25f, 1.2f); if (o != null) { DnNoha(o, t_.position, Vector3.zero); DnDeum(a.b, o); o.won = 1; }
        yield return Over_(.34f, u => { if (!a.b) return; var p = Vector3.Lerp(M(), B(), Ease_(u)); t_.position = p; Jab(a.b, p, 1); Jab(me, M(), 1 - Ease_(u)); }); Jab(me, M(), 0); if (!a.b) yield break; a.b.Face(2); DnMal(a, "받음", 1); if (o != null) { Jab(a.b, B(), 0); o.won = 0; o.ws = 1; a.b.Face(0); StartCoroutine(DnBadun(a, o)); yield break; } StartCoroutine(DnSseum(a, k, t_, B));
    }
    // 받은 것. 먹을 것은 그 자리에서 먹고, 장난감은 들고 있다가 돌려주러 옴
    IEnumerator DnSseum(Ae a, int k, Transform t, System.Func<Vector3> at)
    {
        bool meok = k < 8 || k is > 13 and < 20; for (float s = 0; s < (meok ? 5.5f : 3f) && a.b && t; s += Time.deltaTime) { float w = meok ? Mathf.Clamp01(Mathf.Sin(s * 2.4f) * 1.6f) : .3f * Mathf.Sin(s * 5); var p = Vector3.Lerp(at(), a.b.folk.Mouth + a.b.transform.forward * .05f - Vector3.up * .02f, meok ? Ease_(w) : 0) + (meok ? Vector3.zero : Vector3.up * .02f * w); t.position = p; Son1(a.b, 0, p + a.b.transform.right * .02f - a.b.transform.forward * .015f, 1); if (meok && w > .98f) { if ((int)(s * 2) % 2 == 0 && dnMeokT < Time.time) { dnMeokT = Time.time + .7f; Sfx.Play(a.b.ear, "바삭", .3f, Random.Range(.95f, 1.1f)); } } yield return null; } if (!a.b) yield break; Son1(a.b, 0, at(), 0); if (t) Destroy(t.gameObject);
        a.b.Face(0); if (!meok) { StartCoroutine(DnDollyeo(a, k)); } a.bappa = false; a.il = ""; a.t = 1; if (meok && Random.value < .3f && !a.s.ttara) { a.s.ttara = true; DnMal(a, "따라감", 1); }
    }
    float dnMeokT; int dnBot;      // 시험 손이 대신 고름
    // 빌려준 장난감은 이삼십 초 뒤에 돌아옴. 딴 데로 가 버렸으면 바로 주머니로
    IEnumerator DnDollyeo(Ae a, int k) { yield return new WaitForSeconds(Random.Range(18f, 30f)); if (!dong) { Purse.Give(k, 1); yield break; } if (a.b && !a.bappa && !a.b.Tago && Ground(a.b.transform.position - me.transform.position).magnitude < 14 && free) { a.bappa = true; a.b.Rise(); a.b.follow = null; a.b.Go(me.transform.position - Jjog(a.b, me) * .7f, null, true); for (float t = 0; t < 5 && a.b && a.b.Going; t += Time.deltaTime) yield return null; if (a.b) { a.b.Look(me); if (a.b.jit) a.b.jit.Play("내밀기"); DnMal(a, "돌려줌", 1); yield return new WaitForSeconds(.8f); if (a.b) { a.bappa = false; a.il = ""; a.t = 1; } } } Purse.Give(k, 1); if (boy) Sfx.Play(boy.ear, "rustle", .3f, 1.3f); }
}
#endif
