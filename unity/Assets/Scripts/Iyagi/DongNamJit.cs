#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 사람끼리 하는 짓. F를 톡 누르면 툭 치고, 꾹 누르면 손뼉이랑 주기를 고름. 몸은 저마다 제 컴퓨터에서 움직이니 여기서는 내 몸만 움직이고 나머지는 편지로
// 편지: 32 툭 침, 34 손뼉 치자, 35 그래, 36 손에 든 것 줌, 38 주머니 것 줌
public partial class Iyagi
{
    static void JitGeolgi()
    {
        Jeonseon.Deutgi[57] = (from, r) => { var p = r.V3(); if (one && NamB(from)) one.MulMajeum(p, from); }; Jeonseon.Deutgi[58] = (from, r) => { var p = r.V3(); var v = r.V3(); int c = r.ReadByte(); if (one && one.boy && NamB(from)) Meok.NamPung(one.boy, p, v, c); };
        Jeonseon.Deutgi[32] = (from, r) => { var b = NamB(from); float s = r.ReadByte() / 20f; if (b && one && me) one.NamMajeum(b, s); };
        Jeonseon.Deutgi[34] = (from, r) => { if (r.ReadByte() == 1) sonDa[from] = Time.time + 9; else sonDa.Remove(from); };      // 누가 손 들고 있나
        Jeonseon.Deutgi[35] = (from, r) => { if (r.ReadByte() == 1) { JinaBatgi(); return; } var b = NamB(from); if (b && one && !one.dnGo && one.free && !one.boy.jigeum && Ground(b.transform.position - me.transform.position).magnitude < 1.8f) one.StartCoroutine(one.NamSonppyeok(b, false)); };
        Jeonseon.Deutgi[36] = (from, r) => { var m = MulOf(r.ReadInt32()); var b = NamB(from); if (m == null || !b || !one || one.sonGong != null || one.dnGo || !one.free || one.boy.jigeum || game) return; var o = one.gongDa.Find(q => q.m == m); if (o == null) return; if (m.juin == NamI(from)) m.juin = "나"; one.DnDeum(me, o); MulDa(m); DnJeojang(); me.Look(b); Sfx.Play(one.boy.ear, "tok", .25f, 1.2f); one.NamEol(2, 1.2f); };
        Jeonseon.Deutgi[38] = (from, r) => { int k = r.ReadByte(); if (k >= Purse.Kinds) return; Purse.Give(k, 1); var b = NamB(from); if (!one || !b) return; me.Look(b); Sfx.Play(one.boy.ear, "rustle", .35f, 1.2f); one.NamEol(2, 1.2f); };
    }
    // ── 물풍선 ── 터진 데 가까이 있던 사람은 흠뻑. 물이 한참 뚝뚝 떨어짐
    static void MulpungGeolgi() { Meok.teojim = p => { Jeonseon.Bonae(57, w => w.Sseu(p)); if (one) one.MulMajeum(p, NaB); }; Meok.deonjim = (p, v, c) => Jeonseon.Bonae(58, w => { w.Sseu(p); w.Sseu(v); w.Write((byte)c); }); }
    void MulMajeum(Vector3 p, int nu)
    {
        if (!me) return; var l = new List<Baeu> { me }; foreach (var n in nam.Values) if (n.b) l.Add(n.b); foreach (var b in l) { var d = b.transform.position + Vector3.up * .6f - p; if (d.magnitude > 1.15f) continue; StartCoroutine(Ttukttuk(b)); { var mut = UyuMut.Of(b.folk); mut.mul = 1; mut.ssit = true; } if (b != me) continue; if (jeotSwi <= 0) { jeotT = 1.4f; jeotSwi = 4; }      /* 놀다가 맞으면 잠깐 허우적거림 */ JjokTeol(); if (me.jit) { me.jit.Bump(Ground(d).sqrMagnitude > .001f ? Ground(d).normalized : me.transform.forward, 1.1f); me.jit.Play("움찔"); } NamEol(3, 1.6f); DnMalhae(me, Malssi.Get("나", nu == NaB ? "제물맞음" : "물맞음", "Dongne"), 3); }
    }
    IEnumerator Ttukttuk(Baeu b) { for (float t = 0; t < 9 && b; t += .16f) { if (Random.value < 1 - t / 10) { var o = b.transform.position + Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * .13f + Vector3.up * Random.Range(.45f, 1.15f); Ch.Spray(o, Vector3.down * .4f, .05f, 2, .011f, .5f, new Color(.84f, .94f, 1, .9f), true); } yield return new WaitForSeconds(.16f); } }
    void NamEol(int i, float sec) { me.Face(i); StartCoroutine(After(sec, () => { if (me) { me.Face(0); me.Look((Baeu)null); } })); }
    // 맞으면 휘청. 손에 든 것은 떨어져 굴러감. 물건 주인은 안 바뀌니 먼저 줍는 애가 들고 튀어도 끝나면 돌아옴. 한번 떨군 다음 2.5초는 또 안 떨어짐(연달아 치기 막기)
    float tteolT;
    void NamMajeum(Baeu b, float ppa)
    {
        if (ppa > 2 && JulTta) JulNoha(); bool se_ = ppa > 2; var d = Jjog(b, me); SimKkwang(d, se_ ? .30f : .17f); Bump_(me, d, se_ ? 1.2f : .55f); bool ban = !dnGo && free && !Jikjeop && !boy.jigeum;
        if (ban && sonGong != null && !SimJung && sonGong.won <= 0 && Time.time > tteolT) { tteolT = Time.time + 2.5f; var o = sonGong; DnNoha(o, o.t.position + d * .05f, d * (1.1f + ppa * .45f) + Vector3.up * 1.5f); o.chaT = 0; Sfx.Play(o.ear, "tok", .4f, 1.2f); }
        if (ban && se_) StartCoroutine(Millida(d, (.10f + ppa * .09f) * (TteHaneun && han.n == TteN.Mu && Pad.Move.y < -.3f ? .4f : 1)));      /* 밀릴 때 뒤로 버티면 덜 밀림 */ if (me.jit && ban) me.jit.Play("움찔"); me.Look(b); Sfx.Play(boy.ear, se_ ? "slap" : "tok", se_ ? .4f : .26f, 1); NamEol(3, .9f);
    }
    IEnumerator Millida(Vector3 d, float far) { for (float t = 0; t < .26f && me && me.cc && me.cc.enabled && !dnGo; t += Time.deltaTime) { float u = 1 - t / .26f; me.cc.Move(d * far * 2 * u / .26f * Time.deltaTime); yield return null; } }

    Baeu NamApae(float r) { Baeu q = null; var p = me.transform.position; foreach (var n in nam.Values) { if (!n.b || GuHana(n.id) || Mathf.Abs(n.b.transform.position.y - p.y) > .9f) continue; var d = Ground(n.b.transform.position - p); float far = d.magnitude * (1 + Vector3.Angle(d, me.transform.forward) / 260); if (far < r) { r = far; q = n.b; } } return q; }
    // 옆에 사람이 있으면 true
    bool NamJitF(float dt)
    {
        if (nam.Count == 0 || Jikjeop && me.tt.tam != null) return false; if (JinaF()) return true; var b = NamApae(1.35f); if ((!b || NamId(b) == ttaraNu) && TtaraF()) return true; if (!b) return false; int id = NamId(b);
        if (sonDa.TryGetValue(id, out float st_) && st_ > Time.time) { DnKeys("F", "손뼉"); if (Pad.Jit) { sonDa.Remove(id); Jeonseon.Bonae(35, w => w.Write((byte)0), id); StartCoroutine(NamSonppyeok(b, true)); } dnF = -1; return true; } if (julT > 0 && julNu == id) { DnKeys("F", julK == 1 ? "어깨동무" : "기차 타기"); if (Pad.Jit) { julT = 0; JulBut(id, julK); } dnF = -1; return true; } bakkuT -= dt; if (bakkuT > 0 && bakkuNu == id) { DnKeys("F", "바꾸기 보기"); if (Pad.Jit || bot) { bakkuT = 0; StartCoroutine(BakkuBatgi(b, id)); } dnF = -1; return true; } if (hwaDa.ContainsKey(id)) { DnKeys("F", "툭 치기"); dnF = -1; if (Pad.Jit) StartCoroutine(NamTuk(b)); return true; }      // 오락하는 사람은 손이 바쁨
        { int jo = JulJong(id); if (jo > 0) { DnKeys("F", jo == 1 ? "어깨동무" : "기차 타기"); if (Pad.Jit) JulBut(id, jo); dnF = -1; return true; } }
        DnKeys("F", "툭 치기", "F 꾹", "고르기");
        if (Pad.Jit) dnF = 0; if (dnF < 0) return true; if (Pad.JitNul) { dnF += dt; if (dnF < .38f) return true; dnF = -1; StartCoroutine(NamGoreum(b)); return true; } dnF = -1; StartCoroutine(NamTuk(b)); return true;
    }
    IEnumerator NamTuk(Baeu b) { if (Jikjeop) DnBom(false); dnGo = true; StartCoroutine(DnYeopmoseup(b)); yield return DnTuk(me, b, false); dnGo = false; }
    IEnumerator NamGoreum(Baeu b)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); int id = NamId(b); me.Look(b); StartCoroutine(DnYeopmoseup(b)); var l = new List<string> { "손뼉", "어깨동무", "기차놀이" }; if (sonGong != null || DnJulgeo(out _)) l.Add("이거 줄게"); l.Add("바꾸기"); if (jjok.TryGetValue(id, out var jb)) { if (jb.o) l.Add("쪽지 떼 주기"); } else if (JjokDwi(b)) l.Add("등에 쪽지 붙이기"); l.Add("그만"); yield return Gol(l.ToArray()); var w = ui.picked >= 0 && ui.picked < l.Count ? l[ui.picked] : "그만";
        if (b && w == "손뼉") { yield return NamSonnaem(b, id); yield break; }
        if (b && w is "어깨동무" or "기차놀이") yield return JulHaja(b, id, w == "어깨동무" ? 1 : 2); if (b && w == "이거 줄게") yield return NamJugi(b, id); if (b && w == "바꾸기") yield return BakkuHaja(b, id); if (b && w == "등에 쪽지 붙이기") yield return JjokButigi(b, id); if (b && w == "쪽지 떼 주기") yield return JjokTtegi(b, id); me.Look((Baeu)null); Free(); dnGo = false;
    }
    IEnumerator NamSonnaem(Baeu b, int id)      // 손 들고 기다림. 걸으면 그만둠. 뛰어 지나가며 치고 가는 애가 있으면 조금 더 듦
    {
        Jeonseon.Bonae(34, w => w.Write((byte)1)); me.Turn(Yaw_(Jjog(me, b))); yield return Over_(.25f, u => { Son1(me, 0, Vector3.Lerp(Rest_(me, 0), Nae(me, .20f, 1.13f, .10f), Ease_(u)), u); SonPyeo_(u); }); Free(); dnGo = false; sonBatT = -9; for (float t = 0; t < 8 && !dnGo && Pad.Move.magnitude < .3f; t += Time.deltaTime) { float ss = Time.time - sonBatT; if (ss < .05f) { t = Mathf.Min(t, 5); Jeonseon.Bonae(34, w => w.Write((byte)1)); } Baeu ga = null; float gr = 3; foreach (var n in nam.Values) if (n.b) { float gf = Ground(n.b.transform.position - me.transform.position).magnitude; if (gf < gr) { gr = gf; ga = n.b; } } if (ga && gr > .2f) me.transform.rotation = Quaternion.RotateTowards(me.transform.rotation, Quaternion.LookRotation(Jjog(me, ga)), 420 * Time.deltaTime); float gk = ga ? Mathf.Clamp01((1.5f - gr) * 2) : 0;      /* 다가오는 애를 보면서 손을 그쪽으로 내밂 */ Son1(me, 0, Nae(me, Mathf.Lerp(.20f, .11f, gk), Mathf.Lerp(1.13f, 1.08f, gk), Mathf.Lerp(.10f, .21f, gk) - .16f * Mathf.Clamp01(1 - ss / .3f)), 1); SonPyeo_(1); yield return null; } Jeonseon.Bonae(34, w => w.Write((byte)0)); if (!dnGo) { Son1(me, 0, Rest_(me, 0), 0); me.Look((Baeu)null); }
    }
    void SonPyeo_(float w) { Kkida.Jwi(me, 0, .05f); if (w > .5f) Kkida.Bada(me, 0, me.transform.forward); }      // 손바닥을 펴서 앞으로
    Vector3 NamJung(Baeu b) => (me.transform.position + b.transform.position) / 2 + Vector3.up * 1.0f;
    IEnumerator NamDagaga(Baeu b, float far) { var d = Ground(b.transform.position - me.transform.position); if (Mathf.Abs(d.magnitude - far) > .10f) { me.Go(b.transform.position - d.normalized * far, Yaw_(d)); for (float t = 0; t < 1.5f && me.Going; t += Time.deltaTime) yield return null; me.Halt(); } if (b) me.Turn(Yaw_(Jjog(me, b))); }
    IEnumerator NamSonppyeok(Baeu b, bool naga)
    {
        if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); me.Look(b); float t0 = Real.Now; StartCoroutine(DnYeopmoseup(b)); if (naga) yield return NamDagaga(b, .62f); else me.Turn(Yaw_(Jjog(me, b))); while (Real.Now - t0 < .75f) { if (!naga) Son1(me, 0, Nae(me, .20f, 1.13f, .10f), 1); SonPyeo_(naga ? 0 : 1); yield return null; }
        yield return Over_(.22f, u => { if (b) Son1(me, 0, Vector3.Lerp(naga ? Rest_(me, 0) : Nae(me, .20f, 1.13f, .10f), Nae(me, .13f, 1.08f, .06f), Ease_(u)), 1); SonPyeo_(1); }); yield return Over_(.10f, u => { if (b) Son1(me, 0, Vector3.Lerp(Nae(me, .13f, 1.08f, .06f), NamJung(b) - me.transform.forward * .02f, u * u), 1); SonPyeo_(1); }); if (b) { Sfx.Play(boy.ear, "chak", .5f, 1.05f); Bump_(me, -me.transform.forward, .3f); NamEol(2, 1.3f); var at = NamJung(b); yield return new WaitForSeconds(.09f); yield return Over_(.28f, u => Son1(me, 0, Vector3.Lerp(at, Rest_(me, 0), Ease_(u)), 1 - Ease_(u))); } Son1(me, 0, Rest_(me, 0), 0); Free(); dnGo = false;
    }
    IEnumerator NamJugi(Baeu b, int id)
    {
        int k = -1; if (sonGong == null) { if (!DnJulgeo(out var l)) yield break; if (l.Count > 5) l.RemoveRange(5, l.Count - 5); var s = l.ConvertAll(x => Purse.Names[x]); s.Add("그만"); yield return Gol(s.ToArray()); if (ui.picked < 0 || ui.picked >= l.Count || !b) yield break; k = l[ui.picked]; if (GongPan.Doe(k)) { DnDeulgi(k); k = -1; yield return new WaitForSeconds(.3f); } } if (!b) yield break; yield return NamDagaga(b, .66f); var o = sonGong;
        yield return Over_(.34f, u => { if (!b) return; var p = Vector3.Lerp(Nae(me, .10f, .72f, .24f), NamJung(b) - Vector3.up * .22f, Ease_(u)); if (o != null && sonGong == o) { o.won = 1; o.t.position = p; DnJapgi(me, o, p, 1); } else Son1(me, 0, p, u); }); if (!b) { if (o != null) o.won = 0; yield break; }
        if (o != null) { int mi = o.m.id; Jeonseon.Bonae(36, w => w.Write(mi), id); for (float t = 0; t < 1.2f && sonGong == o; t += Time.deltaTime) yield return null; o.won = 0; if (sonGong != o) { Sfx.Play(boy.ear, "tok", .25f, 1.2f); DnJeojang(); } } else if (k >= 0 && Purse.Have(k) > 0) { Purse.Give(k, -1); Jeonseon.Bonae(38, w => w.Write((byte)k), id); Sfx.Play(boy.ear, "rustle", .3f, 1.2f); } Son1(me, 0, Rest_(me, 0), 0); yield return new WaitForSeconds(.2f);
    }
}
#endif
