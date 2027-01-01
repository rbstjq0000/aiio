#if EOL && MAKCHA_TEST
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 시험: 여럿이 막 노는 판. 창마다 진짜 자판이랑 마우스 신호로 사람한테 붙고, 줍고, 던지고, 사고, 모으고, 장소를 옮겨 다님. 이상한 것을 로그에 "이상"으로 적고 5초마다 판을 적어 창끼리 견줌(unity/nanjang.py)
//   SARAM=6 ./duri.sh ... "-jeong 'Iyagi.dongS=nan;Iyagi.dongSi=Sangga;Iyagi.nanSsi=1'"
public partial class Iyagi
{
    static int nanSsi = 1; static string nanMan = "";      // 씨앗. nanMan은 이것만(saram gong mun gage gam tte jumeoni ttwi)
    static bool nanOn; static System.Random nr; static float nanGung; static string nanIl = ""; static readonly Dictionary<string, int> nanSe = new Dictionary<string, int>();
    void NanSijak() { if (nanOn) return; nanOn = true; nr = new System.Random(nanSsi * 977 + System.Diagnostics.Process.GetCurrentProcess().Id); var h = new GameObject("난장").AddComponent<NanMom>(); DontDestroyOnLoad(h.gameObject); h.StartCoroutine(NanGo()); h.StartCoroutine(NanBoda()); }
    static readonly Dictionary<string, string> nanN = new Dictionary<string, string> { { "saram", "딴 애한테 감" }, { "gong", "공이랑 물건" }, { "mun", "딴 데로 감" }, { "gage", "가게, 물건 만지기" }, { "gam", "몸짓" }, { "tte", "놀이 모으기" }, { "jumeoni", "주머니" }, { "ttwi", "뛰기" }, { "떼놀이", "여럿이 놀이" } };
    static readonly Dictionary<string, string> nanJ = new Dictionary<string, string> { { "Sangga", "거리" }, { "Nol", "놀이터" }, { "Dan", "단지" }, { "Un", "운동장" }, { "Gyo", "교실" }, { "Oh", "오락실" }, { "Pc", "PC방" } };
    static string NanMal() { if (!one) return ""; string j = nanJ.GetValueOrDefault(one.scene ?? "", one.scene); if (game) return j + " · 놀이 중"; if (one.boy && one.boy.jigeum) return j + " · 만지는 중"; return j + " · " + nanN.GetValueOrDefault(nanIl, "쉼"); }
    class NanMom : MonoBehaviour { }
    static float NR(float a, float b) => a + (float)nr.NextDouble() * (b - a); static bool NB(float p) => nr.NextDouble() < p;
    static void NanI(string w) { Cctv.Isang(w + " / " + NanMal()); nanSe.TryGetValue(w.Split(' ')[0], out int n); nanSe[w.Split(' ')[0]] = ++n; if (n < 12) Note("이상 " + w + " / 하던 것 " + nanIl); if (n < 4) IyTest.Pic("이상_" + w.Split(' ')[0]); }

    // ── 손 ──
    static IEnumerator NanTap(Key k, float sec = .06f) { IyTest.Keys(k); yield return new WaitForSecondsRealtime(sec); IyTest.Keys(); yield return null; }
    static IEnumerator NanNol(float sec) { for (float t = 0; t < sec; t += Time.unscaledDeltaTime) { IyTest.Mouse_(new Vector2(NR(-30, 30), NR(-30, 30)), NB(.5f)); yield return null; } IyTest.Mouse_(Vector2.zero, false); yield return null; }
    // at까지 걸어감. 못 가면 그만
    static IEnumerator NanGa(System.Func<Vector3?> at, float near, float most)
    {
        float t = 0, rT = 0, mT = 0; var mP = me ? me.transform.position : default; var road = new List<Vector3>(); while (t < most && one && me && one.free && !one.dnGo && !game && !one.black)
        {
            t += Time.deltaTime; var q = at(); if (q == null) break; var to = q.Value; var p = me.transform.position; { float y_ = Gil.Floor(to, p.y); to.y = y_ > -50 ? y_ : p.y; } if (Ground(to - p).magnitude < near) break; if ((rT -= Time.deltaTime) < 0) { rT = .4f; road = Gil.Find(p, to); } var next = to; foreach (var r in road) if (Ground(r - p).magnitude > .12f) { next = r; break; }
            var d = Ground(next - p).normalized; var f = Ground(Camera.main.transform.forward).normalized; float y = Vector3.Dot(d, f), x = Vector3.Dot(d, Vector3.Cross(Vector3.up, f)); var l = new List<Key>(); if (y > .38f) l.Add(Key.W); if (y < -.38f) l.Add(Key.S); if (x > .38f) l.Add(Key.D); if (x < -.38f) l.Add(Key.A); if (nanIl != "살금") l.Add(Key.LeftShift); if (NB(.004f)) l.Add(Key.Space); IyTest.Keys(l.ToArray()); yield return null; if (me) { if (one.boy.jigeum || Ground(me.transform.position - mP).magnitude > .25f) { mP = me.transform.position; mT = 0; } else if ((mT += Time.deltaTime) > 3) { Note($"이상 제자리 뛰기 {one.scene} {me.transform.position.x:0.0}/{me.transform.position.z:0.0} 갈 데 {to.x:0.0}/{to.z:0.0} {nanIl}"); yield break; } }
        }
        IyTest.Keys(); yield return null;
    }
    static IEnumerator NanGo()
    {
        yield return new WaitForSeconds(3 + NR(0, 2)); while (true)
        {
            yield return null; if (!one || !me || !dong) continue; bool nt = one.han != null && one.han.Na != null && one.han.dan > 0; bot = game || nt; if (nt && !game) { nanIl = "떼놀이"; yield return new WaitForSeconds(.2f); continue; } if (game) { nanGung += Time.deltaTime; if (nanGung > 45) { nanGung = 0; yield return NanTap(Key.Escape); } continue; } nanGung = 0;
            if (one.black || one.dnGo && one.free) { yield return new WaitForSeconds(.1f); continue; }
            // 고르는 창이 떴거나 뭘 만지는 중이면 아무거나 누름
            if (!one.free || Pocket.Open || Meok.one && Meok.one.Busy || one.boy.jigeum) { var ks = new[] { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.E, Key.Space, Key.W, Key.S, Key.A, Key.D, Key.Escape }; yield return NanTap(ks[nr.Next(ks.Length)], NR(.05f, .25f)); if (NB(.4f)) yield return NanNol(NR(.2f, .9f)); if (Meomchum_()) yield return NanTap(Key.Escape); continue; }
            string w = nanMan; if (one.han != null && one.han.dan == 0 && one.han.Na == null && NB(.6f)) w = "tte"; else if (w == "") { float r = NR(0, 1); w = r < .34f ? "saram" : r < .58f ? "gong" : r < .64f ? "mun" : r < .74f ? "gage" : r < .80f ? "gam" : r < .90f ? "tte" : r < .94f ? "jumeoni" : "ttwi"; } else if (w.Contains("_")) { var a = w.Split('_'); w = a[nr.Next(a.Length)]; } nanIl = w; nanSe.TryGetValue("·" + w, out int c); nanSe["·" + w] = c + 1; yield return NanHagi(w); IyTest.Keys(); IyTest.Mouse_(Vector2.zero, false); yield return null;
        }
    }
    static bool Meomchum_() => Meomchum.On;
    static IEnumerator NanHagi(string w)
    {
        var i = one; switch (w)
        {
            case "saram": { var l = nam.Values.Where(n => n.b).ToList(); if (l.Count == 0) yield break; var q = l[nr.Next(l.Count)]; yield return NanGa(() => q.b ? q.b.transform.position : (Vector3?)null, .95f, 9); if (!q.b) yield break; if (NB(.6f)) { int n = nr.Next(1, 4); for (int k = 0; k < n; k++) { yield return NanTap(Key.F); yield return new WaitForSeconds(NR(.1f, .7f)); } } else { yield return NanTap(Key.F, .6f); yield return new WaitForSeconds(.3f); } yield break; }
            case "gong": { if (i.sonGong == null) { var l = i.gongDa.Where(o => o.t && o.deun == null).ToList(); if (l.Count == 0) yield break; var o1 = l[nr.Next(l.Count)]; yield return NanGa(() => o1.t && o1.deun == null ? o1.t.position : (Vector3?)null, .55f, 9); if (NB(.7f)) { yield return NanTap(Key.E); yield return new WaitForSeconds(NR(.5f, 1.2f)); } } if (NB(.5f)) { var l = nam.Values.Where(n => n.b).ToList(); if (l.Count > 0) { var q = l[nr.Next(l.Count)]; yield return NanGa(() => q.b ? q.b.transform.position : (Vector3?)null, NR(1.5f, 4), 4); } }
                    // 누른 채 휙
                    var dir = new Vector2(NR(-.6f, .6f), NR(.3f, 1)).normalized; bool r = NB(.25f); int f = nr.Next(4, 12); for (int k = 0; k < f; k++) { IyTest.Mouse_(dir * NR(20, 90), !r, 0, r); yield return null; } IyTest.Mouse_(Vector2.zero, false); yield return new WaitForSeconds(NR(.3f, 1.2f)); yield break; }
            case "mun": { if (i.munDa.Count == 0) yield break; var m = i.munDa[nr.Next(i.munDa.Count)]; yield return NanGa(() => m.at, m.r * .6f, 25); if (Ground(me.transform.position - m.at).magnitude < m.r) { yield return NanTap(Key.E); yield return new WaitForSeconds(1.5f); } yield break; }
            case "gage": { var l = i.boy.things.Where(q => q && q.isActiveAndEnabled && !(q is Road)).ToList(); if (l.Count == 0) yield break; var q1 = l[nr.Next(l.Count)]; yield return NanGa(() => q1 ? q1.transform.position : (Vector3?)null, .8f, 15); yield return NanTap(Key.E); yield return new WaitForSeconds(.5f); yield break; }
            case "gam": { IyTest.Keys(Key.T); yield return new WaitForSeconds(.3f); for (int k = 0; k < 12; k++) { IyTest.Keys(Key.T); IyTest.Mouse_(new Vector2(NR(-60, 60), NR(-60, 60)), false); yield return null; } IyTest.Keys(); yield return new WaitForSeconds(NR(.3f, 2)); yield break; }
            case "tte": { var han = i.han; if (han != null && han.dan == 0) { if (han.Na != null) { yield return new WaitForSeconds(NR(1, 3)); yield break; } var hb = NamB(han.jang); if (!hb) yield break; yield return NanGa(() => hb ? hb.transform.position : (Vector3?)null, 1.6f, 20); yield return NanTap(Key.E); yield return new WaitForSeconds(.6f); yield break; } var l = i.moimJari.ToList(); if (l.Count == 0) yield break; var j = l[nr.Next(l.Count)]; yield return NanGa(() => j.at, .8f, 15); yield return NanTap(Key.E); yield return new WaitForSeconds(.8f); yield break; }
            case "jumeoni": yield return NanTap(Key.G); yield return new WaitForSeconds(.5f); yield break;
            case "ttwi": { var a = Quaternion.Euler(0, NR(0, 360), 0) * Vector3.forward; var to = Gil.Near(me.transform.position + a * NR(3, 9)); for (int k = 0; k < 3; k++) { yield return NanGa(() => to, .5f, 1.2f); IyTest.Keys(Key.W, Key.Space, Key.LeftShift); yield return new WaitForSeconds(.35f); IyTest.Keys(); } yield break; }
        }
    }

    // ── 지켜보기 ──
    static IEnumerator NanBoda()
    {
        float gut = 0, dnT0 = 0, fps = 0; int jang = 0, neurin = 0, tto = 0, dol = 0, sec0 = -1; GongPan g0 = null; var rec = new Dictionary<int, float>(); while (true)
        {
            yield return null; jang++; fps += Time.unscaledDeltaTime; if (jang % 20 == 0) Cctv.Ji(NanMal()); if (Time.unscaledDeltaTime > .25f) neurin++; if (!one || !me || one.boy == null) continue; var i = one;
            // 손을 쓸 수 있는 고리가 한참 안 돌면 굳은 것. 놀이 중이면 봐줌
            if (i.dnT != dnT0 || game || i.scene == "") { gut = 0; dnT0 = i.dnT; } else if ((gut += Time.unscaledDeltaTime) > 30) { gut = -60; NanI($"굳음 {i.scene} dnGo {i.dnGo} free {i.free} black {i.black} 만짐 {(i.boy.jigeum ? i.boy.jigeum.GetType().Name : "")} 주머니 {Pocket.Open} 먹기 {(Meok.one && Meok.one.Busy)} 얼림 {me.frozen} 기구 {me.Tago} 창 {i.ui.picked} 놀이 {i.dnNolda} 멈춤창 {Meomchum_()} 자리 {me.transform.position:0.0}"); }
            // 내가 화면에서 한참 사라지면 적음. 만지는 물건이 제 카메라를 쓰는 동안은 빼고
            var fc_ = i.boy.cam; if (fc_ && fc_.enabled && !fc_.shooting && !game && !i.black && !i.dnNolda && i.boy.jigeum == null)
            {
                var cm = fc_.GetComponent<Camera>(); var vh = cm.WorldToViewportPoint(me.head.position); bool eop = vh.z < .2f || vh.x < 0 || vh.x > 1 || vh.y < 0 || vh.y > 1; rec.TryGetValue(-9, out var s9); rec[-9] = eop ? s9 + Time.unscaledDeltaTime : 0;
                if (s9 > 1.2f) { rec[-9] = -15; NanI($"화면 밖 {i.scene} 머리 {vh.x:0.0}/{vh.y:0.0}/{vh.z:0.0} 자리 {me.transform.position:0.0} 카메라 {cm.transform.position:0.0} 숙임 {cm.transform.eulerAngles.x:0} 위아래 {fc_.pitch:0} 멀기 {fc_.dist:0.0} 찍는중 {fc_.shooting} 섞임 {fc_.Mix:0.0} 따라감 {(fc_.target ? fc_.target.name : "없음")} 높이 {fc_.aim.y:0.0} 몸짓 {nanIl} 굳 {i.dnGo}"); }
            }
            if (!game && !i.black && !i.dnGo && !i.dnNolda && MakTeul.TryGetValue(i.scene, out var da_)) { var pp = me.transform.position; bool an = false; foreach (var r in da_) if (pp.x > r.x && pp.x < r.y && pp.z > r.z && pp.z < r.w) an = true; if (!an && (!rec.TryGetValue(-8, out var t8) || Time.unscaledTime - t8 > 10)) { rec[-8] = Time.unscaledTime; NanI($"맵 밖에 섬 {i.scene} {pp:0.0}"); } }
            var p = me.transform.position; if (!game && !i.black && (p.y < i.Here_ - 1.5f || p.y > i.Here_ + 7)) { if (!rec.TryGetValue(-7, out var t7) || Time.unscaledTime - t7 > 10) { rec[-7] = Time.unscaledTime; NanI($"높이 {i.scene} {p:0.0}"); } }
            if (gpan != null) { if (gpan != g0) { g0 = gpan; tto = dol = 0; } if (gpan.tto > tto) { tto = gpan.tto; nanSe["뚫려서 되돌림"] = nanSe.TryGetValue("뚫려서 되돌림", out int a) ? a + 1 : 1; } if (gpan.dol > dol) { dol = gpan.dol; nanSe["나가서 되돌림"] = nanSe.TryGetValue("나가서 되돌림", out int a) ? a + 1 : 1; } foreach (var g in gpan.gong) { var v = g.V; bool na = float.IsNaN(g.P.x); if ((na || v.magnitude > 32 || g.P.y < -1.2f) && (!rec.TryGetValue(g.id, out var tg) || Time.unscaledTime - tg > 8)) { rec[g.id] = Time.unscaledTime; NanI($"물건 {g.j.n} {g.P:0.0} 빠르기 {v.magnitude:0}"); } } }
            foreach (var o in i.gongDa) if (o.deun != null && o.t && !game && Ground(o.t.position - o.deun.transform.position).magnitude > 1.3f && o.deun.isActiveAndEnabled) { int k = 10000 + o.m.id; rec.TryGetValue(k, out var s); rec[k] = s + Time.unscaledDeltaTime; if (rec[k] > 1.5f) { rec[k] = -20; NanI($"떨어져든것 {o.m.k} {(o.deun == me ? "나" : o.deun.name)} 사이 {Ground(o.t.position - o.deun.transform.position).magnitude:0.0}"); } }
            int sec = (int)(System.DateTime.Now.TimeOfDay.TotalSeconds / 5); if (sec == sec0) continue; sec0 = sec; if (se == null) continue;
            string mul = string.Join(",", se.mul.Where(m => m.jangso == i.scene).OrderBy(m => m.id).Select(m => $"{m.id}:{m.k}:{NamNum(m.juin)}:{NamNum(m.deun)}:{m.p.x:0.0}/{m.p.z:0.0}")), ga = string.Join(",", Enumerable.Range(0, Purse.Kinds).Where(k => Purse.Have(k) > 0).Select(k => $"{k}:{Purse.Have(k)}")), h = string.Join(",", hanDa.Values.OrderBy(q => q.jangso).Select(q => $"{q.jangso}:{q.n}:{q.dan}:{q.jang}:{q.g.Count}:{string.Join("-", q.jeom)}"));
            Note($"판 {sec} 나 {Jeonseon.Na} 장소 {i.scene} 돈 {Purse.Won} 자리 {p.x:0.0}/{p.z:0.0} 사람 {string.Join(",", nam.Values.OrderBy(n => n.id).Select(n => $"{n.id}:{n.jangso}:{(n.b ? $"{n.b.transform.position.x:0.0}/{n.b.transform.position.z:0.0}" : "-")}"))} 물건 {mul} 가방 {ga} 떼 {h} 장 {jang / Mathf.Max(.01f, fps):0} 느림 {neurin} 셈 {string.Join(",", nanSe.Select(q => q.Key + q.Value))}"); jang = 0; fps = 0;
        }
    }
}
#endif
