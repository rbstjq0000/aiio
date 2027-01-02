using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 만들어 둔 놀이를 이야기 가운데에 끼우기. 장면에서 자고 있는 놀이를 깨워 한 판만 하고 다시 재움. 나랑 상대는 벌써 제자리에 서 있어서 걸어가는 게 안 보임
public partial class Iyagi
{
    public static Thing nori;      // 지금 하는 놀이. 시험 손이 봄
    static T Nol<T>(System.Predicate<T> ok = null) where T : Thing { foreach (var d in FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (ok == null || ok(d)) return d; return null; }

    IEnumerator Nol_(Thing d, string foe = "덕배", float crowd = 1.15f, System.Action ready = null)
    {
        if (!d) { Note("놀이 없음 " + file + ":" + pc); Set("이김", 0); yield break; } yield return Fade(true, .25f);
        var du = d as Duel; var dd = d as Ddak; var wonA = du ? du.him : dd.him; string wonF = du ? du.foe : ""; float wonH = du ? du.high : dd.high; var host = wonA.transform; var was = All.FindAll(b => b && b != me).ConvertAll(b => (b, p: b.transform.position, q: b.transform.rotation, b.body)); var p0 = me.transform.position; float y0 = me.transform.eulerAngles.y;
        foreach (var b in All) if (b) { b.Halt(); b.follow = null; b.Body(""); b.Look((Baeu)null); b.Do("", 0); if (b.act) { b.act.Off(); b.act.Face(0); } }
        var turn = born.TryGetValue(host, out var o) ? o.Item2 : host.rotation; if (!d.enabled) { if (o.Item1 != default) host.SetPositionAndRotation(o.Item1, turn); host.gameObject.SetActive(true); d.enabled = true; yield return null; yield return null; }
        var him = Find(foe); if (him && du) { du.With(him.act, foe); du.high = Baeu.Pitch(foe); } if (him && dd) { dd.With(him.act); dd.high = Baeu.Pitch(foe); } if (him && host != him.transform) { var h = was.Find(x => x.b && x.b.transform == host); if (h.b) { host.SetPositionAndRotation(h.p, h.q); h.b.act.Off(); } else host.gameObject.SetActive(false); }
        var seat = du ? du.Seat0 : dd.Seat0; var s0 = seat.position; float fy = Gil.Floor(new Vector3(s0.x, Here_, s0.z), Here_ - .35f); s0.y = fy > -50 ? fy : Here_; me.Put(s0, seat.rotation.eulerAngles.y, true); if (him) { him.Put(du ? du.Seat1 : o.Item1, du ? du.Yaw1 : turn.eulerAngles.y, true); him.frozen = true; } me.frozen = true;      // 앉는 자리는 의자나 책상 위가 아니라 그 밑 바닥을 잡음
        var stage = du ? du.stage : dd.stage; var hid = Crowd(stage, was.ConvertAll(x => x.b).FindAll(b => b != him && !b.big && !b.GetComponent("NamMom")), crowd); ready?.Invoke(); gongReady?.Invoke(stage); yield return Play_(d, () => du ? du.phase : dd.phase, () => du ? du.winner : dd.winner);
        foreach (var b in hid) if (b) b.gameObject.SetActive(true); if (him) { him.frozen = false; if (him.act) him.act.Off(); } me.frozen = false; me.Put(p0, y0, true); foreach (var (b, p, q, body) in was) if (b) { b.transform.SetPositionAndRotation(p, q); b.Look(me); b.Body(body); } if (him && !was.Exists(x => x.b && x.b.transform == host)) host.gameObject.SetActive(false); if (du) { du.Doro(wonA, wonF); du.high = wonH; } else { dd.Doro(wonA); dd.high = wonH; }      // 상대 몸은 곧 없어질 수 있어서 원래 애로 돌려놓음
        if (pan_) pan_.gameObject.SetActive(true); yield return Back_();
    }
    // 어두운 동안 시작하고, 자리를 다 잡으면 밝힘. 끝나면 끝 자세가 남아 있을 때 어둡게
    IEnumerator Play_(Thing d, System.Func<string> phase, System.Func<int> win)
    {
        nori = d; Dogam.Norida(d.GetType().Name, () => nori == d); eye.Free(); game = true; Duel.story = true; boy.walk.busy = boy.cam.still = true; ui.TongShow(0, false); float t0 = Real.Now; bool done = false; IEnumerator Go_() { yield return Anjeon.Hae(d.Use(boy)); done = true; } var c = StartCoroutine(Go_());
        for (float t = 0; t < 3 && phase() is "걸어감" or ""; t += Time.deltaTime) yield return null; yield return null; yield return null; ui.Wipe(); black = false; yield return ui.Dark(false, .3f); string ph = phase(); float gt = 2, mt = Random.Range(5f, 9f);
        while (!done) { if (gugyeong.Count > 0) { var now = phase(); if (now != ph) { ph = now; if (now is "점수" or "끝남") Hwanho(); } else if ((gt -= Time.deltaTime) < 0) { gt = Random.Range(1.6f, 4f); var b = gugyeong[Random.Range(0, gugyeong.Count)]; if (b && b.body == "") b.Do(Jit_(b, 0), 0); } if ((mt -= Time.deltaTime) < 0) { mt = 1; if (now is not ("쏘기" or "필살기" or "끝남") && !boy.talk.Telling(true) && !boy.talk.Telling(false)) { mt = Random.Range(8f, 14f); Hunsu(); } } } if (win() != -2 && !ui.Black) { yield return ui.Dark(true, .3f); black = true; } yield return null; } if (!ui.Black) yield return ui.Dark(true, .2f); black = true; int w = win(); Duel.story = false; game = false; nori = null; gugyeong.Clear(); d.enabled = false; Time.timeScale = 1; Set("이김", w == 0 ? 1 : 0); Set("비김", w == -1 ? 1 : 0); play_ += Real.Now - t0; Note($"놀이 {d.GetType().Name} {Real.Now - t0:0}초, {(w == 0 ? "이김" : w == 1 ? "짐" : w == -1 ? "비김" : "그만둠")}");
    }
    // 구경하는 애들. 볼 때 하는 짓이랑 점수가 났을 때 하는 짓이 애마다 다름. 가끔 한마디씩 거듦
    static readonly Dictionary<string, string[]> Gubo = new Dictionary<string, string[]> { { "덕배", new[] { "가리킴 휘저음 한손허리", "크게 주먹 가리킴" } }, { "현우", new[] { "안경 세기 뒷짐", "안경 끄덕 갸웃" } }, { "지혜", new[] { "머리넘김 세기 까닥", "콩콩 크게" } }, { "보라", new[] { "팔짱 까닥 가리킴", "주먹 발구르기" } }, { "동수", new[] { "배문질 하품 코", "머리긁 웃음" } }, { "덕순", new[] { "옷자락 까닥 발장난", "콩콩 발구르기 크게" } }, { "민재", new[] { "팔짱 목긁 뒷짐", "끄덕 턱짓" } }, { "유나", new[] { "웃음 배배 이마", "웃음 움찔" } }, { "철민", new[] { "주먹 발장난 콩콩", "크게 발구르기" } } };
    static string Jit_(Baeu b, int i) { var l = (Gubo.TryGetValue(b.who, out var g) ? g[i] : i == 0 ? "코 머리긁" : "주먹 움찔").Split(' '); return l[Random.Range(0, l.Length)]; }
    void Hunsu()
    {
#if EOL
        if (dong) return;      // 동네에서는 구경꾼이 저절로 말하지 않음
#endif
        var l = gugyeong.FindAll(b => b && Malssi.Itda(b.who, "구경")); if (l.Count == 0) return; var c = l[Random.Range(0, l.Count)]; var s = Malssi.Get(c.who, "구경"); boy.talk.Tell(c.head, s, false, true); if (c.ear) Voice.Say(c.ear, s, Baeu.Pitch(c.who), .20f); if (c.body == "") c.Do(Jit_(c, 0), 0); }
    // 점수가 나면 구경하던 애들도 저마다 좋아하거나 움찔함
    void Hwanho() { foreach (var b in gugyeong) { if (!b) continue; var c = b; float r = Random.value; StartCoroutine(After(Random.Range(.02f, .30f), () => { if (!c) return; c.Face(r < .6f ? 2 : 3); if (c.body == "") c.Do(r < .85f ? Jit_(c, 1) : "움찔", 0); })); StartCoroutine(After(1.7f, () => { if (c) c.Face(0); })); } }
    IEnumerator Back_() { Lock(); boy.cam.shooting = false; boy.cam.still = false; ui.TongShow(N("통"), var.ContainsKey("통")); yield return null; eye.Hold(); yield return Fade(false, .3f); }
    // 구경하는 애들. 뒤에 선 애는 둘 사이로 보이고, 앞쪽 애는 양옆에 쪼그려 앉음. 설 데가 없는 애는 잠깐 뺌
    static readonly (float x, float z, bool low)[] Gu = { (-.25f, .04f, false), (.27f, .12f, false), (1.10f, -.50f, true), (-1.14f, -.42f, true), (1.38f, .22f, false), (-1.40f, .26f, false), (.02f, .62f, false), (1.02f, .10f, false), (-1.02f, .14f, false), (.56f, .70f, false), (-.54f, .72f, false) }; readonly List<Baeu> gugyeong = new List<Baeu>();
    List<Baeu> Crowd(Transform stage, List<Baeu> l, float z)
    {
        var hid = new List<Baeu>(); var took = new List<Vector3>(); gugyeong.Clear(); foreach (var b in l) { bool ok = false; for (int k = 0; k < Gu.Length && !ok; k++) { var (x, dz, low) = Gu[k]; var p = stage.TransformPoint(new Vector3(x, 0, z + dz)); p.y = Here_; if (took.Exists(q => (q - p).sqrMagnitude < .22f) || !Gil.Open(p) || Gil.Floor(p, p.y) > Here_ + .25f) continue; var d = stage.position - p; b.Put(p, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); b.Body(low ? "구경" : ""); b.Look(stage.position + Vector3.up * (low ? .10f : .34f)); took.Add(p); gugyeong.Add(b); ok = true; } if (!ok) { b.gameObject.SetActive(false); hid.Add(b); } } return hid;
    }

    // 혼자 하는 것. 그 자리에서 바로 이어짐
    IEnumerator Run_(Thing d, System.Action ready = null)
    {
        if (!d) { Note("놀이 없음 " + file + ":" + pc); yield break; } me.Halt(); me.Look((Baeu)null); me.frozen = true; if (me.act) me.act.Off(); eye.Free(); game = true; nori = d; float t0 = Real.Now; d.enabled = true; ready?.Invoke(); Dogam.Norida(d.GetType().Name, () => nori == d); yield return boy.Run(d);
        me.frozen = false; nori = null; game = false; play_ += Real.Now - t0; Note($"놀이 {d.GetType().Name} {Real.Now - t0:0}초"); Lock(); boy.cam.shooting = boy.cam.still = false; yield return null; eye.Hold();
    }
    IEnumerator Deung_() { Deung.story = true; yield return Run_(FindAnyObjectByType<Deung>(FindObjectsInactive.Include)); Deung.story = false; Set("등값", Mathf.Clamp(Deung.got, 1, 4) * 100); }

    // 딱지. 종이는 대본에서 정한 것
    IEnumerator Ddakji(string foe = "덕배") { var d = Nol<Ddak>(x => !x.rubber); return Nol_(d, foe, 1.25f, () => { if (pan_) pan_.gameObject.SetActive(false); d.mine_ = new Card(0, 0, N("접기") > 0 ? 2 : 0); d.his_ = new Card(2); }); }
    // 팽이. 내 것이랑 상대 것은 대본이 정함(변수 내팽이, 상대팽이. 안 정하면 백호랑 청룡)
    IEnumerator Paengi_(string foe) { var d = Nol<Paeng>(); return Nol_(d, foe, 1.30f, () => { Paeng.mine = var.ContainsKey("내팽이") ? (int)N("내팽이") : 2; Paeng.his = var.ContainsKey("상대팽이") ? (int)N("상대팽이") : 0; Paeng.Goal = 2; }); }
}
