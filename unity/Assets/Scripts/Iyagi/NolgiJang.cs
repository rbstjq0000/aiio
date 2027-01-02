using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 「놀이만 하기」의 장난감. 놀이터에서 주머니에 든 것 넷을 차례로 갖고 놂. 하나에 24초쯤, E로 바로 다음 것. 이기고 지는 건 없음
// 애들 넷은 저마다 놀다가 하나둘 쳐다보고 끼어듦. 장난감마다 하는 짓은 Jangnan 쪽에 있음
public partial class Iyagi
{
    static float jangCho = 24;
    IEnumerator JangN()
    {
        yield return Go("Nol", -4.2f, -2.6f, 180); foreach (var a in new[] { new[] { "덕배", "-5.40", "-2.20", "150" }, new[] { "동수", "-4.90", "-1.25", "170" }, new[] { "지혜", "-2.98", "-2.10", "205" }, new[] { "현우", "-2.15", "-1.55", "215" } }) Come(a);
        var sm = new GameObject("장난감 손").AddComponent<JangThing>(); nori = sm; eye.Free(); Duel.story = true; boy.walk.busy = boy.cam.still = true; ui.TongShow(0, false); boy.things = Eopseum; float t0 = Real.Now; bool ro = Meok.robot; Meok.robot = false; foreach (var b in All) if (b) { b.Halt(); b.Look((Baeu)null); b.frozen = true; if (b.act) { b.act.Off(); b.act.Face(0); } }
        var j = global::Jangnan.On(boy); sm.j = j; foreach (var n in new[] { "덕배", "지혜", "현우", "동수" }) { var b = Find(n); if (b) j.Bulleo(b.folk, n); } j.mal = (e, s, k) => { float v = Mathf.Max(Read(s), .7f) + .2f; var b = Find(e.who); if (b) v = Mathf.Max(v, b.Say(s, .22f)); ui.Tell(e.f.HeadBone, s, s.EndsWith("!") && s.Length < 9 ? 3 : 0, v); };
        j.teul = new Bounds(new Vector3(0, 0, 0), new Vector3(17.2f, 9, 14.3f)); boy.cam.yaw = 0; boy.cam.pitch = 5; boy.cam.near = 1; boy.cam.snug = 3.3f; boy.cam.Jump();
        var l = new List<(int k, string n, string a, string b, System.Func<float, Vector3> gil, System.Func<global::Jangnan.Nol> go)>
        {
            (20, "낙하산 병정", "위로 휙", "밑에 가서 받기", global::Jangnan.GilWi, () => new global::Jangnan.NolByeong()),
            (11, "콩알탄", "아래로 휙", "딴 데 볼 때 던지기", global::Jangnan.GilArae, () => new global::Jangnan.NolKong()),
            (12, "비눗방울", "살살 옆으로", "끝에서 톡 꺾기", global::Jangnan.GilYeop, () => new global::Jangnan.NolBang()),
            (21, "무지개 용수철", "좌우로 기울이기", "다 넘어가면 뒤집기", Sibeom.Jwau, () => new global::Jangnan.NolYong()),
        };
        foreach (int k in global::Jangnan.Sae_) { var p = global::Jangnan.Pyo(k); l.Add((k, p.n, p.a, p.b, p.gil, p.go)); } if (global::Jangnan.only > 46) { var p = global::Jangnan.Pyo(global::Jangnan.only); l.Add((global::Jangnan.only, p.n, p.a, p.b, p.gil, p.go)); }
        if (global::Jangnan.only >= 0) l.RemoveAll(x => x.k != global::Jangnan.only); game = true; bool first = true;
        foreach (var x in l)
        {
            var n = x.go(); Dogam.Jeok("물건", x.n); j.Baekkwo(n); Sibeom.jigeum = x.n; var ka = Sibeom.Cheoeum(x.n) ? Sibeom.Pyeo(boy.talk, x.n, x.a, x.b, x.gil, x.k == 12 ? 3.6f : 2) : null; yield return null; yield return null; if (first) { first = false; ui.Wipe(); black = false; yield return ui.Dark(false, .3f); } boy.talk.Hint("W A S D", "걷기", "E", x.k == l[l.Count - 1].k ? "그만" : "다음 장난감");
            float t = 0; while (true) { t += Time.deltaTime; if (n.haem && ka) { ka.Jal(); ka = null; } if (Pad.Use && t > .5f) break; if ((bot || global::Jangnan.only < 0) && (t > jangCho && n.Swim || t > jangCho + 7)) break;      /* 하나만 골라 켰으면 그만할 때까지 */
                yield return null; } if (ka) ka.Chiwo(); Note($"장난감 {x.n} {t:0}초 {j.last}");
        }
        boy.talk.Hint(); Sibeom.Da(); if (!ui.Black) yield return ui.Dark(true, .3f); black = true; ui.Hush(); game = false; nori = null; j.Off(); Destroy(sm.gameObject); Meok.robot = ro; Duel.story = false; Time.timeScale = 1; foreach (var b in All) if (b) b.frozen = false; boy.cam.near = 0; boy.cam.snug = 3.1f; boy.cam.still = false; play_ += Real.Now - t0; Note($"장난감 다 해서 {Real.Now - t0:0}초");
    }
}

#if MAKCHA_TEST
// 시험: 문방구 앞에서 진짜 글쇠랑 마우스로 주머니를 열어 골라 보고, Jangnan.only 물건을 꺼내 놀다가 G로 넣음(-pan 주머니 -jeong "Jangnan.only=8")
public partial class Iyagi
{
    // 문방구 앞 새 상자 둘에서 하나씩 사 보기(-pan 상자)
    IEnumerator SangjaN()
    {
        yield return Go("Mun", .6f, 3.4f, 180); int won = Purse.Won; Purse.Money(5000 - won); yield return new WaitForSeconds(.5f); ui.Wipe(); black = false; StartCoroutine(ui.Dark(false, .2f)); yield return new WaitForSeconds(.4f); IyTest.Pic("0앞");
        foreach (var s in FindObjectsByType<Sangja>(FindObjectsSortMode.None)) if (s.set >= 3) foreach (int k in s.set == 3 ? new[] { 34, 40 } : new[] { 36, 39 }) { Jeom.order = k; int h = Purse.Have(k); bool kkeut = false; IEnumerator C() { yield return Run_(s); kkeut = true; } StartCoroutine(C()); for (int i = 0; i < 16 && !kkeut; i++) { yield return new WaitForSeconds(.9f); IyTest.Pic("상자" + s.set + "_" + k); } while (!kkeut) yield return null; Note($"상자 {Purse.Names[k]} 삼 {Purse.Have(k) - h} 남은 돈 {Purse.Won}"); }
        Jeom.order = -1; Purse.Money(won - Purse.Won); ui.DarkCut(true); black = true;
    }
    IEnumerator JumeoniN()
    {
        IEnumerator N(float s) { yield return new WaitForSeconds(s); } IEnumerator Gl(UnityEngine.InputSystem.Key k) { IyTest.Keys(k); yield return null; yield return null; IyTest.Keys(); yield return N(.12f); } IEnumerator Kl(Vector2 p) { IyTest.Mouse_At(p, Vector2.one, false); yield return null; yield return null; IyTest.Mouse_At(p, Vector2.zero, true); yield return null; yield return null; IyTest.Mouse_At(p, Vector2.zero, false); yield return N(.15f); }
        yield return Go("Mun", 1.4f, 3.2f, 180); Free(); bool ro = Meok.robot; Meok.robot = false; foreach (int k in new[] { 0, 1, 5, 6, 8, 9, 10, 11, 12, 13, 14, 16, 20, 21, 22, 24, 27, 28, 30, 31, 33, 34, 35, 36, 37, 38, 39, 40 }) if (Purse.Have(k) == 0) Purse.Give(k, k == 8 ? 3 : 1); yield return N(.6f); ui.Wipe(); black = false; StartCoroutine(ui.Dark(false, .2f)); yield return N(.8f);
        yield return Gl(UnityEngine.InputSystem.Key.G); yield return N(.5f); IyTest.Pic("1열림"); int a0 = PocketPan.one ? PocketPan.one.Got : -9; yield return Gl(UnityEngine.InputSystem.Key.D); int a1 = PocketPan.one ? PocketPan.one.Got : -9; yield return Gl(UnityEngine.InputSystem.Key.S); int a2 = PocketPan.one ? PocketPan.one.Got : -9; yield return N(.4f); IyTest.Pic("2옮김"); yield return Gl(UnityEngine.InputSystem.Key.Tab); yield return N(.4f); IyTest.Pic("3먹을것"); int a3 = PocketPan.one ? PocketPan.one.Got : -9; yield return Gl(UnityEngine.InputSystem.Key.Tab); yield return N(.4f); IyTest.Pic("4입는것"); yield return Kl(PocketPan.one.Pyo_(0)); int w = global::Jangnan.only >= 0 ? global::Jangnan.only : 8; yield return Kl(PocketPan.one.Kan_(w)); int a4 = PocketPan.one ? PocketPan.one.Got : -9; yield return N(.5f); IyTest.Pic("5고름"); yield return Kl(PocketPan.one.Dan_); yield return N(.6f); bool pyeo = Meok.one.Busy && !PocketPan.one; Note($"주머니 {a0} D {a1} S {a2} 탭 {a3} 눌러서 {a4} 꺼냄 {pyeo}");
        for (int i = 0; i < 12 && Meok.one.Busy; i++) { if (global::Jangnan.one) { global::Jangnan.one.robot = i > 0; global::Jangnan.one.skill = .8f; } yield return N(1.2f); IyTest.Pic("6놀기"); } if (global::Jangnan.one) global::Jangnan.one.robot = false; yield return Gl(UnityEngine.InputSystem.Key.G); yield return N(1.6f); IyTest.Pic("7넣음"); Note($"G로 넣음 {!Meok.one.Busy} 걷기 {!boy.walk.busy} 마지막 {Meok.one.last}"); Meok.robot = ro; Lock(); ui.DarkCut(true); black = true;
    }
}
#endif

// 「놀이만 하기」에서 지금 하는 놀이 자리에 넣어 두는 것. 시험 손이 이걸 보고 마우스랑 글쇠를 움직임
public class JangThing : Thing, ISiheom
{
    public Jangnan j; public override Vector3 Mark => transform.position; public override float Far(Vector3 who) => 99; public override IEnumerator Use(Toucher t) { yield break; } public string Dan => j && j.nol != null ? j.nol.Dan : "";
    public void Siheom(float skill, float t, ref Vector2 mv, ref bool press)
    {
        if (!j || j.nol == null) return; Vector2 m = Vector2.zero, go = Vector2.zero; if (global::Jangnan.mak == 0) j.nol.Meori(skill, ref m, ref go); else m = Makson(); mv = m * 1080;
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        var k = new List<UnityEngine.InputSystem.Key>(); if (go.magnitude > .3f) { go.Normalize(); if (go.y > .38f) k.Add(UnityEngine.InputSystem.Key.W); if (go.y < -.38f) k.Add(UnityEngine.InputSystem.Key.S); if (go.x > .38f) k.Add(UnityEngine.InputSystem.Key.D); if (go.x < -.38f) k.Add(UnityEngine.InputSystem.Key.A); } IyTest.Keys(k.ToArray());
#endif
    }
    // 시험 때만. 1은 마구 흔드는 손, 2는 가만있는 손, 3은 박자만 맞춰 위아래 좌우로 흔드는 손, 4는 좌우로 파르르 흔드는 손
    float mt; Vector2 md; Vector2 Makson() { float dt = Time.deltaTime; if (global::Jangnan.mak == 1) { if ((mt -= dt) < 0) { mt = Random.Range(.04f, .11f); md = Random.insideUnitCircle.normalized * Random.Range(2f, 4.5f); } return md * dt; } mt += dt; if (global::Jangnan.mak == 4) return new Vector2(4.5f, .4f) * Mathf.Cos(mt * 31) * dt; return global::Jangnan.mak == 3 ? new Vector2(1.1f, 1.6f) * Mathf.Cos(mt * 7.5f) * dt : Vector2.zero; }
}
