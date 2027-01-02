#if EOL
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 놀이터 정글짐 꼭대기 대장, 혼자 하는 판. 규칙이랑 애들 머리는 KkokRule.cs, 매달리고 걷는 몸은 TamOl.cs랑 TamSon.cs 것
// 다섯이서 함. 네 귀퉁이에서 한꺼번에 올라가 꼭대기 한 자리를 뺏고 뺏김. 켜는 데는 Iyagi/IyJapgi.cs(nori가 "정글짐")
public partial class EolPan
{
    static bool Kk => nori == "정글짐"; static int kkSu = 5; static float kkGak = -999, kkMeol = 4.5f, kkWi = 17, kkBut, kkSonK; static int kkFilm; int kkKi; bool kkJapK;      // 몇이서, 카메라 쪽이랑 거리랑 높이(시험)
    KkokRule kr; readonly Dictionary<int, KkokMeori> km = new Dictionary<int, KkokMeori>(); Gigu.Wi[] kw; readonly int[] kkDan = new int[8]; readonly float[] kkPok = new float[8]; static float kkSonO = -1;
    static Vector2 KkC => KkokMeori.C; Kid KkNu(int id) => All.FirstOrDefault(k => k.id == id); bool KkTa(Kid k) => KkokMom.Ta(k.t, kw); bool KkCham(Kid k) => All.Any(x => x != k && KkTa(x));

    IEnumerator KkSijak()
    {
        if (siK > 0) { Real.Cap(siK); Application.targetFrameRate = -1; } tries++; score = 0; heat = t = 0; clock = 0; pops.Clear(); igim = false; deungsu = 0; neD = null; sunwi = null; Time.timeScale = 1; Iyagi.one.ui.high = 150; fc.enabled = true; it = null; kkJapK = false;
        // 덕배, 지혜, 동수는 늘 나오고 나머지는 판마다 바뀜
        var ot = kids.Where(k => k.id is 2 or 4).OrderBy(_ => Random.value).ToList(); while (kids.Count + 1 > kkSu && kids.Count > 1) { var x = ot.Count > 0 ? ot[0] : kids[kids.Count - 1]; if (ot.Count > 0) ot.RemoveAt(0); kids.Remove(x); x.t.gameObject.SetActive(false); }
        kw = KkokMom.Dan_(); kr = new KkokRule { Bal = (a, b) => { var z = KkNu(b.id).t; return KkokMom.Bal(KkNu(a.id).t.Nun, z.BalP(0), z.BalP(1)); } }; km.Clear(); int n = 0; foreach (var k in new[] { me }.Concat(kids.OrderBy(_ => Random.value)))
        {
            var p = KkC + KkokMeori.Q(KkokMeori.Ssijak(n++), KkokMeori.Ga(-1) + .35f); var d = KkC - p; d = Mathf.Abs(d.x) > Mathf.Abs(d.y) ? new Vector2(d.x, 0) : new Vector2(0, d.y); k.t.Put(new Vector3(p.x, .02f, p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); k.ice = false; k.safe = 0; k.word = null; k.say = 0; k.tapT = -1; k.t.hold = false; k.t.cover = 0; k.eol.Clear(); Mood(k, 0);
            kr.da.Add(new KkokRule.Saram { id = k.id, p = k.t.Nun }); km[k.id] = new KkokMeori(Random.Range(0, 99999), k == me ? skill : Mathf.Clamp01(Mathf.Lerp(.10f, .85f, lv) + (k.se.nun - .5f) * .4f), Mathf.Clamp01(k == me ? .6f : .5f + (k.se.geup - .5f) * .6f - (k.se.geop - .5f) * .6f)); k.t.son = k.t.dallim = true; kkDan[k.id] = -1;
        }
        kr.Sijak(); Ttwigi.maka = (a, w) => w == kw[KkokRule.Kkok] && All.Any(k => k.t != a && KkTa(k)); Ttwigi.milchi = KkMil; fc.yaw = kkGak > -900 ? kkGak : me.t.transform.eulerAngles.y + 14; fc.pitch = kkWi; fc.dist = kkMeol; nunAim = fc.aim; fc.Jump(); st = St.Count; JKa("Kkok"); if (kkKi++ < 2) { Iyagi.one.ui.Keys("왼쪽, 오른쪽 단추", "손 번갈아 짚기", "꾹", "발목 잡기"); annT = 14; } yield return null; yield return null; yield return Iyagi.one.ui.Dark(false, .4f); if (Boot.Test && kkFilm > 0) StartCoroutine(Film());
    }
    // 시험. 게임 속 시간으로 촘촘히 이어 찍기(kkBut 초부터 kkFilm 장)
    IEnumerator Film() { var ar = System.Environment.GetCommandLineArgs(); var dir = ar[System.Array.IndexOf(ar, "-iyagi") + 1]; Real.Cap(1 / 30f); for (float w = 0; w < kkBut; w += Time.deltaTime) yield return null; for (int i = 0, n = 0; n < kkFilm; i++) { yield return new WaitForEndOfFrame(); if (i % 2 == 0) { var x = ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, $"film_{n++:0000}.jpg"), x.EncodeToJPG(80)); Destroy(x); } yield return null; } }
    Vector3 KkMil(Ttwigi a, Vector3 p, Vector3 v) { foreach (var k in All) if (k.t != a && k.t.tam is Ttwigi.TamWi) KkokMom.Mil(p, k.t.Nun, a.transform.right, ref v); return v; }

    // ── 한 박자 ──
    void KkTick(float dt)
    {
        if (annT > 0 && (annT -= dt) <= 0) Iyagi.one.ui.Keys(); foreach (var k in All) { k.say -= dt; kkPok[k.id] = Mathf.MoveTowards(kkPok[k.id], 0, dt * (kkPok[k.id] < 0 ? 1.2f : 3)); }
#if MAKCHA_TEST
        if (kkSonK > 0) KkSonT();
#endif
        if (st is St.Count or St.Play)
        {
            foreach (var s in kr.da) { var k = KkNu(s.id); s.p = k.t.Nun; s.dan = kkDan[k.id] = KkokMom.Dan(k.t, kw, kkDan[k.id]); s.sonN = KkokMom.Tago(k.t) ? 1 : 0; }
            foreach (var s in kr.da.ToArray()) { var k = KkNu(s.id); bool orl = KkokMom.Orl(k.t, kw, KkCham(k), out var y); var u = k == me && (!auto || kkSonK > 0) ? KkNae() : kkNul.TryGetValue(k.id, out var q) ? q : default; kkNul.Remove(k.id); int o = kr.Na(s, u, orl, dt); if (o >= 0) KkokMom.Jip(k.t, o, s, y); }
            kr.Jeomsu(dt); if (kr.t > 0) { t = kr.t; if (st == St.Count) st = St.Play; } /* 처리하다가 새로 생기는 일(끌어내리고 바로 끝)도 있음 */ while (kr.il.Count > 0) { var il = kr.il.ToArray(); kr.il.Clear(); foreach (var e in il) KkIl(e); }
            foreach (var k in All)
            {
                var b = k.t; var s = kr.Of(k.id); float pp = k == me ? 1 : Mathf.Lerp(.92f, 1.0f, k.se.ppa); b.wiV = pp; b.mud = .70f * M.Mud(k.P) * pp; b.pant = Mathf.MoveTowards(b.pant, 0, dt * 3); var z = s.nu >= 0 ? KkNu(s.nu) : null; KkokMom.Ip(b, s, kr.Sene, z != null ? z.t.BalP(1 - s.nuB) : Vector3.zero); if (b.tam is Ttwigi.TamKkok q && s.daeT < 1.4f && !s.Japhim) q.Manse(.5f);
            }
            var na = kr.Of(me.id); if (na.Japhim != kkJapK) { kkJapK = na.Japhim; if (kkJapK) { bool oen = na.jap[0] >= 0 ^ KkDwi; Iyagi.one.ui.Keys("A D", "버티기", oen ? "왼쪽 단추" : "오른쪽 단추", "발 털기"); annT = 99; } else { Iyagi.one.ui.Keys(); annT = 0; } }
        }
        else if (st == St.Over) JDa(5.5f);
        foreach (var k in All) M.Live(k.t.transform.position, k.t.vel, dt); M.Move(dt); Apart(); KkCam(dt); M.Veil(cam.transform.position, me.t.Nun, dt); if (Boot.Test) KkSeom(dt);
    }
    float kkHeun; void KkCam(float dt) { fc.near = 0; kkHeun = Mathf.MoveTowards(kkHeun, 0, dt * 2.5f); fc.aim = nunAim + me.t.Nun - me.t.transform.position + Vector3.up * (.10f + .05f * kkHeun * Mathf.Sin(Time.time * 47)) + cam.transform.right * (.06f * kkHeun * Mathf.Sin(Time.time * 39)); }
    // 내 몸이 카메라를 보고 섰으면 왼쪽 오른쪽이 뒤집혀 보임. 늘 화면에서 본 쪽으로
    bool KkDwi => Vector3.Dot(cam.transform.right, me.t.transform.right) < -.05f;
    KkokRule.Nul KkNae()
    {
        var m = Pad.Ms; var g = Pad.Gm; var u = new KkokRule.Nul { c0 = m != null && m.leftButton.wasPressedThisFrame || g != null && g.leftShoulder.wasPressedThisFrame, h0 = m != null && m.leftButton.isPressed || g != null && g.leftShoulder.isPressed, c1 = m != null && m.rightButton.wasPressedThisFrame || g != null && g.rightShoulder.wasPressedThisFrame, h1 = m != null && m.rightButton.isPressed || g != null && g.rightShoulder.isPressed, gyun = Pad.Move.x };
        if (KkDwi && kr.Of(me.id) is { } s && (s.Japhim || s.dan == KkokRule.Kkok)) { u.gyun = -u.gyun; (u.c0, u.c1) = (u.c1, u.c0); (u.h0, u.h1) = (u.h1, u.h0); } return u;
    }

    // 한마디. 셋까지만 한꺼번에 떠들고, 같은 애가 같은 때 하는 말은 십몇 초에 한 번
    readonly Dictionary<string, float> kkMal = new Dictionary<string, float>(); bool KkMal(Kid k, string when, float sec) { if (k == me) return false; var z = k.id + when; if (kkMal.TryGetValue(z, out float t) && Mathf.Abs(clock - t) < 14 || All.Count(x => x != k && x.say > 0 && x.word != null) >= 2) return false; kkMal[z] = clock; return Hae(k, when, sec); }
    void KkIl(KkokRule.Il e)
    {
        var k = KkNu(e.id); float mn = k == null ? 0 : k == me ? 1 : Mathf.Clamp01(1.1f - (k.P - me.P).magnitude / 6) * .5f; void S(string n, float v, float p = 1) { if (v <= .01f) return; Sfx.Play(ear, n, v, p); ear.pitch = 1; } void C(AudioClip c, float v, float p = 1) { if (v <= .01f) return; Sfx.Play(ear, c, v, p); ear.pitch = 1; }
        switch (e.k)
        {
            case 0: C(Gigu.Tong(2 + Mathf.Min(10, e.wi)), .34f * mn); break; case 1: C(Gigu.Seuk, .55f * mn, 1.2f); S("sabak", .30f * mn, 1.3f); if (k == me) kkHeun = Mathf.Max(kkHeun, .35f); else if (Random.value < .3f) KkMal(k, "미끌", 1f); break;
            case 2: { var z = KkNu(e.wi); Il($"잡음 {Name[k.id]} → {Name[z.id]} 단 {kkDan[z.id]}"); bool na = k == me || z == me; S("ttak", na ? .6f : .25f * mn, .85f); if (z == me) { kkHeun = 1; caught++; } Mood(z, 1); Mood(k, 5); if (!na || z == me) if (Random.value < .5f) KkMal(k, "잡음", 1.0f); break; }
            case 3: Mood(k, 0); { var z = KkNu(e.wi); if (z != null) Mood(z, 0); } break;
            case 4: { var z = KkNu(e.wi); Il($"털음 {Name[k.id]} → {Name[z.id]}"); kr.Teollim(kr.Of(z.id)); k.t.BalTeol(1 - e.n); bool na = k == me || z == me; S("whoosh", na ? .5f : .2f, 1.3f); S("ttak", na ? .55f : .2f, 1.25f); if (na) StartCoroutine(Hit(.05f)); if (KkokMom.Tago(z.t)) KkokMom.Tteol(z.t, kr.Of(z.id)); Mood(z, 4); Mood(k, 2); if (k == me) dodged++; if (!KkMal(z, "털림", 1f) || Random.value < .3f) KkMal(k, "털음", 1f); break; }
            case 5: { var s = kr.Of(k.id); var by = e.wi >= 0 ? KkNu(e.wi) : null; bool wi = s.dan == KkokRule.Kkok; int p = kr.Ppaetgi(s, by != null ? kr.Of(by.id) : null, wi); Il($"떨어짐 {Name[k.id]} ← {(by == null ? "혼자" : Name[by.id])} 단 {s.dan} 뺏음 {p}"); KkokMom.Tteol(k.t, s); bool na = k == me || by == me; if (na) { StartCoroutine(Hit(wi ? .10f : .06f)); kkHeun = Mathf.Max(kkHeun, .6f); S("ttak", .6f, .7f); } Mood(k, 4); swaps++; if (by != null) { Mood(by, 2); if (by == me) tagged++; if (p > 0) { Pop(by.Head + Vector3.up * .3f, "+" + p, Gold, 1.4f); kkPok[by.id] = 1; kkPok[k.id] = -1; if (na) S("coin", .5f); } KkMal(by, wi ? "끌어내림" : "잡음", 1.1f); } StartCoroutine(Nachung(.9f, () => { if (st == St.Play) { KkMal(k, by == null ? "혼자떨어짐" : "떨어짐", 1.2f); Mood(k, 0); } })); break; }
            case 6: { kkPok[k.id] = Mathf.Max(kkPok[k.id], .6f); bool du = kr.Of(k.id).du; if (k == me) S("click", du ? .42f : .26f, (du ? 1.25f : 1) * (1 + e.n * .014f)); if (e.n == (int)KkokRule.Goal - 6 && k != me) KkMal(k, "거의", 1.3f); break; }
            case 7: if (k != me && Random.value < .6f) KkMal(k, "꼭대기", 1.3f); Mood(k, 2); break; case 11: C(Gigu.Seuk, .4f * mn, .8f); break;
            case 9: Say(kids[0], Num[e.n - 1], .8f); break; case 10: Say(kids[0], "땅!", .9f); S("ttak", .4f, 1.5f); break; case 8: KkKkeut(); break;
        }
    }

    // ── 애들 몸 ── 머리가 고른 자리를 글쇠로 바꾸고, 손 단추는 그대로 규칙에 넘김
    readonly Dictionary<int, KkokRule.Nul> kkNul = new Dictionary<int, KkokRule.Nul>();
    (Vector2, bool, bool, bool) KkMind(Kid k) { var none = (Vector2.zero, false, false, false); if (kr == null || st is not (St.Play or St.Count)) return none; var s = kr.Of(k.id); if (s == null) return none; var o = km[k.id].Hae(kr, s, Time.deltaTime); kkNul[k.id] = o.nul; var (d, run, down, jump) = KkokMom.Gal(k.t, o, kw, clock + k.id * .13f); return (F2(d), run, down, jump); }

    // ── 끝 ──
    void KkKkeut()
    {
        if (st == St.Over) return; st = St.Over; hold = 0; var l = kr.Sunwi(); sunwi = l.Select(s => KkNu(s.id)).ToList(); deungsu = sunwi.IndexOf(me) + 1; igim = deungsu == 1; neD = new int[4]; { int q = 0; foreach (var k in sunwi) { int i = System.Array.IndexOf(Ne, k.id); if (i >= 0) neD[i] = q++; } }
        foreach (var k in All) { KkokMom.Kkeun(k.t); k.t.hold = true; Mood(k, k == sunwi[0] ? 2 : 4); if (k == sunwi[0] && k.t.tam is Ttwigi.TamKkok q) q.Manse(6); } Iyagi.one.ui.Keys(); Time.timeScale = 1; Sfx.Play(ear, igim ? "win" : "lose", .5f); ear.pitch = 1; StartCoroutine(Kkeutmal(sunwi[0], true)); if (sunwi.Count > 1) StartCoroutine(KkJin(sunwi[sunwi.Count - 1])); Ttwigi.maka = null; Ttwigi.milchi = null;
        if (!fair) { lv = Mathf.Clamp01(lv + (deungsu == 1 ? .07f : deungsu >= sunwi.Count - 1 ? -.07f : 0)); if (!Boot.Test) PlayerPrefs.SetFloat(nori + "세기", lv); } Debug.Log($"[정글짐] {kr.t:0}초 나 {deungsu}등 {string.Join(" ", l.Select(s => $"{Name[s.id]} {s.Jeom}(끌어내림 {s.jab} 끌림 {s.jabH} 혼자 {s.tteol} 꼭대기 {s.dae:0}초)"))} 떨어짐 {swaps} 털음 {dodged} 세기 {lv:0.00}");
    }
    IEnumerator KkJin(Kid k) { yield return new RealWait(3.0f); if (k != me) Hae(k, "짐", 1.6f); }
    // 시험. 까닭 없이 서 있는 애
#if MAKCHA_TEST
    // 시험. 머리가 고른 것을 진짜 글쇠랑 마우스 단추로 누름(kkSonK = 1)
    void KkSonT()
    {
        if (me.t.bot != null) me.t.bot = null; var s = kr.Of(me.id); if (s == null || st is not (St.Play or St.Count)) { IyTest.Keys(); return; } var o = km[me.id].Hae(kr, s, Time.deltaTime); var u = o.nul; var (d, run, down, jump) = KkokMom.Gal(me.t, o, kw, clock); if (KkDwi && (s.Japhim || s.dan == KkokRule.Kkok)) { u.gyun = -u.gyun; (u.c0, u.c1) = (u.c1, u.c0); (u.h0, u.h1) = (u.h1, u.h0); }
        var l = new List<UnityEngine.InputSystem.Key>(); var q = Quaternion.Euler(0, -fc.yaw, 0) * d; float gx = s.Japhim || s.dan == KkokRule.Kkok ? u.gyun : q.x; if (gx > .38f) l.Add(UnityEngine.InputSystem.Key.D); if (gx < -.38f) l.Add(UnityEngine.InputSystem.Key.A); if (!s.Japhim && q.z > .38f) l.Add(UnityEngine.InputSystem.Key.W); if (!s.Japhim && q.z < -.38f) l.Add(UnityEngine.InputSystem.Key.S); if (run) l.Add(UnityEngine.InputSystem.Key.LeftShift); if (down) l.Add(UnityEngine.InputSystem.Key.LeftCtrl); if (jump) l.Add(UnityEngine.InputSystem.Key.Space); IyTest.Keys(l.ToArray()); IyTest.Mouse_(Vector2.zero, u.c0 || u.h0, 0, u.c1 || u.h1);
    }
#endif
    readonly float[] kkS_ = new float[8]; readonly Vector3[] kkAp = new Vector3[8]; void KkSeom(float dt) { if (st != St.Play) return; foreach (var k in All) { var s = kr.Of(k.id); bool bad = s.dan != KkokRule.Kkok && !k.t.hold && (k.t.Nun - kkAp[k.id]).magnitude < .1f * dt && !(s.dan == KkokRule.Kkok - 1 && kr.dae >= 0); kkAp[k.id] = k.t.Nun; float was = kkS_[k.id]; kkS_[k.id] = bad ? was + dt : 0; if (was < 2f && kkS_[k.id] >= 2f) Il($"[섬 {Name[k.id]} {k.t.Nun} 단 {s.dan} {k.t.tam?.GetType().Name} 손 {k.t.sonQ} 미끌 {s.mikk:0.0} 짚은 지 {s.sT:0.0} 드는 {k.t.sonD:0.00} {(k.t.tam as Ttwigi.TamOlla)?.Mal} 꼭대기 {kr.dae} {string.Join(" ", All.Where(KkTa).Select(x => Name[x.id] + x.t.tam.GetType().Name + (x.t.tam as Ttwigi.TamOlla)?.Mal + " 단" + kr.Of(x.id).dan + " 멈 " + kr.Of(x.id).mot + " 잡힘 " + kr.Of(x.id).Japhim + " 손 " + kr.Of(x.id).sT + " 미 " + kr.Of(x.id).mikk))}]"); } }

    // ── 화면 ── 점수는 머리 위에 숫자로만. 위 가운데는 내 점수
    void KkGui(float w, float h)
    {
        if (!cam || kr == null || Iyagi.one.ui.DarkNow > .6f) return; Rect Up(Kid k, float up) { var v = cam.WorldToScreenPoint(k.t.Nun + Vector3.up * 1.50f); return v.z > 0 ? new Rect(v.x - 250, h - v.y - 40 - up * h / 720, 500, 40) : new Rect(-999, -999, 1, 1); } var Ju = new Color(1, .62f, .2f);
        if (st is St.Play or St.Count)
        {
            foreach (var s in kr.da) { var k = KkNu(s.id); if (k == me || s.Jeom <= 0 && s.dan != KkokRule.Kkok || k.say > 0 && k.word != null) continue; bool wi = s.dan == KkokRule.Kkok; float po = kkPok[k.id]; Text(Up(k, 2), s.Jeom.ToString(), (s.du ? 34 : wi ? 28 : 21) * (1 + .5f * Mathf.Abs(po)), po < 0 ? Red : s.du ? Ju : wi ? Gold : new Color(1, 1, 1, .9f)); }
            var na = kr.Of(me.id); float pk = Mathf.Abs(kkPok[me.id]); Text(new Rect(0, h * .025f, w, h * .10f), na.Jeom.ToString(), 52 * (1 + .25f * pk), kkPok[me.id] < 0 ? Red : na.du ? Ju : na.dan == KkokRule.Kkok ? Gold : Color.white); float to = Mathf.Max(0, KkokRule.Len - kr.t); int n = Mathf.CeilToInt(to); if (to < 30) Text(new Rect(w * .03f, h * .03f, w * .3f, h * .07f), $"{n / 60}:{n % 60:00}", 26, to < 10 ? Red : Color.white, TextAnchor.MiddleLeft);
        }
        for (int i = pops.Count - 1; i >= 0; i--) { var p = pops[i]; float a_ = (Real.Now - p.born) / 1.0f; if (a_ >= 1) { pops.RemoveAt(i); continue; } var v = cam.WorldToScreenPoint(p.at + Vector3.up * (.34f + .5f * (1 - (1 - a_) * (1 - a_)))); if (v.z > 0) Text(new Rect(v.x - 200, Mathf.Max(h * .15f, h - v.y - 40), 400, 80), p.s, 34 * p.big * (1 + .5f * Mathf.Exp(-a_ * 18)), new Color(p.c.r, p.c.g, p.c.b, Mathf.Clamp01((1 - a_) * 3))); }
        if (st != St.Over || hold < 1.3f || sunwi == null) return; float a = Mathf.Clamp01((hold - 1.3f) * 4); GUI.color = new Color(0, 0, 0, .45f * a); GUI.DrawTexture(new Rect(0, h * .62f, w, h * .32f), Texture2D.whiteTexture); GUI.color = Color.white; Color C(Color c) => new Color(c.r, c.g, c.b, a);
        Text(new Rect(0, h * .63f, w, h * .15f), deungsu + "등", 66, C(igim ? Gold : Color.white)); for (int i = 0; i < sunwi.Count; i++) { var k = sunwi[i]; Text(new Rect(w * (.5f + (i - (sunwi.Count - 1) / 2f) * .15f) - 150, h * .81f, 300, h * .05f), $"{i + 1}  {Name[k.id]}  {kr.Of(k.id).Jeom}", 25, C(k == me ? Gold : Color.white)); }
    }
}
#endif
