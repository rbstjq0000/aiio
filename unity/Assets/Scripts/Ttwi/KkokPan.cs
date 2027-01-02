#if EOL
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 놀이터 정글짐 잡기, 혼자 하는 판. 규칙이랑 애들 머리는 KkokRule.cs, 매달리고 걷는 몸은 TamOl.cs 것
// 다섯이서 함. 술래가 셋 세는 동안 다 올라가고, 꼭대기 한 자리를 번갈아 차지함. 켜는 데는 Iyagi/IyJapgi.cs(nori가 "정글짐")
public partial class EolPan
{
    static bool Kk => nori == "정글짐"; static int kkSu = 5, kkSul = -1; static float kkGak; static int kkFilm; readonly int[] kkKi = new int[2];      // 몇이서, 처음 술래(시험)
    KkokRule kr; readonly Dictionary<int, KkokMeori> km = new Dictionary<int, KkokMeori>(); Gigu.Wi[] kw; readonly int[] kkDan = new int[8]; readonly float[] kkYaw = new float[8], kkPok = new float[8]; float kkSonT; readonly List<Kid> kkS = new List<Kid>();
    static Vector2 KkC => KkokMeori.C; Kid KkNu(int id) => All.FirstOrDefault(k => k.id == id); bool KkTa(Kid k) => KkokMom.Ta(k.t, kw);

    IEnumerator KkSijak()
    {
        if (siK > 0) { Real.Cap(siK); Application.targetFrameRate = -1; } tries++; score = 0; heat = t = 0; clock = 0; pops.Clear(); igim = false; deungsu = 0; neD = null; sunwi = null; Time.timeScale = 1; Iyagi.one.ui.high = 150; fc.enabled = true;
        // 덕배, 지혜, 동수는 늘 나오고 나머지는 판마다 바뀜
        var ot = kids.Where(k => k.id is 2 or 4).OrderBy(_ => Random.value).ToList(); while (kids.Count + 1 > kkSu && kids.Count > 1) { var x = ot.Count > 0 ? ot[0] : kids[kids.Count - 1]; if (ot.Count > 0) ot.RemoveAt(0); kids.Remove(x); x.t.gameObject.SetActive(false); }
        kw = KkokMom.Dan_(); var su = kkSul >= 0 ? KkNu(kkSul) : kids[Random.Range(0, kids.Count)]; if (su == null) su = kids[0]; kr = new KkokRule(); km.Clear();
        // 나는 남쪽 앞. 애들은 둘레에 섬
        int n = 0; float[] us = { 6, 7.3f, 4.6f, .6f, 3.2f, 2, 5.3f }; foreach (var k in new[] { me }.Concat(kids.Where(k => k != su))) { var p = KkC + KkokMeori.Q(us[n], 2.0f + (n == 0 ? .1f : Random.Range(0, .3f))); var d = KkC - p; Put(k, p, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); n++; } { var p = KkC + KkokMeori.Q(5.35f, 3.1f); var d = p - KkC; Put(su, p, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); }
        foreach (var k in All) { kr.da.Add(new KkokRule.Saram { id = k.id, p = k.t.Nun }); km[k.id] = new KkokMeori(Random.Range(0, 99999), k == me ? skill : Mathf.Clamp01(Mathf.Lerp(.10f, .80f, lv) + (k.se.nun - .5f) * .4f), Mathf.Clamp01(k == me ? .6f : .5f + (k.se.geup - .5f) * .6f - (k.se.geop - .5f) * .6f)); k.t.dallim = true; kkDan[k.id] = -1; } it = su; kr.Sijak(su.id);
        Ttwigi.maka = (a, w) => w == kw[2] && All.Any(k => k.t != a && KkTa(k)); Ttwigi.milchi = KkMil; fc.yaw = kkGak; fc.pitch = 21; fc.dist = 5.0f; nunAim = fc.aim; fc.Jump(); st = St.Count; Mood(su, 1); KkKa(); yield return null; yield return null; yield return Iyagi.one.ui.Dark(false, .4f); if (Boot.Test && kkFilm > 0) StartCoroutine(Film());
        void Put(Kid k, Vector2 p, float yaw) { k.t.Put(new Vector3(p.x, .02f, p.y), yaw); k.ice = false; k.safe = 0; k.word = null; k.say = 0; k.tapT = -1; k.t.hold = false; k.t.cover = 0; k.eol.Clear(); Mood(k, 0); }
    }
    // 시험. 게임 속 시간으로 촘촘히 이어 찍기(kkFilm 장)
    IEnumerator Film() { var ar = System.Environment.GetCommandLineArgs(); var dir = ar[System.Array.IndexOf(ar, "-iyagi") + 1]; Real.Cap(1 / 30f); for (int i = 0, n = 0; n < kkFilm; i++) { yield return new WaitForEndOfFrame(); if (i % 2 == 0) { var x = ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes(System.IO.Path.Combine(dir, $"film_{n++:0000}.jpg"), x.EncodeToJPG(80)); Destroy(x); } yield return null; } }
    void KkKa() { bool sul = it == me; JKa(sul ? "Kkok 술래" : "Kkok"); var ui = Iyagi.one.ui; if (kkKi[sul ? 1 : 0]++ > 1) return; if (sul) ui.Keys("왼쪽 단추", "손 뻗어 잡기", "Space", "올라가기"); else ui.Keys("Space", "올라가기, 뛰어내리기", "Ctrl", "내려가기"); annT = 9; }

    int KkDan(Kid k) => kkDan[k.id] = KkokMom.Dan(k.t, kw, kkDan[k.id]);
    Vector3 KkMil(Ttwigi a, Vector3 p, Vector3 v) { foreach (var k in All) if (k.t != a && k.t.tam is Ttwigi.TamWi) KkokMom.Mil(p, k.t.Nun, a.transform.right, ref v); return v; }

    // ── 한 박자 ──
    void KkTick(float dt)
    {
        if (annT > 0 && (annT -= dt) <= 0) Iyagi.one.ui.Keys(); foreach (var k in All) { k.say -= dt; kkPok[k.id] = Mathf.MoveTowards(kkPok[k.id], 0, dt * (kkPok[k.id] < 0 ? 1.2f : 3)); }
        if (st is St.Count or St.Play)
        {
            foreach (var s in kr.da) { var k = KkNu(s.id); s.p = k.t.Nun; s.dan = KkDan(k); s.yaw = kr.deop >= 0 && s.id == kr.sul ? kkYaw[k.id] : k.t.transform.eulerAngles.y; }
            if (it == me) { if (Press()) kkSonT = .3f; else kkSonT -= dt; if (kkSonT > 0 && kr.deop < 0 && kr.hwi <= 0 && !kr.Sene) { kkSonT = 0; KkSon(me, null); } } else Press(); kr.Gada(dt); if (kr.t > 0) { t = kr.t; if (st == St.Count) st = St.Play; } foreach (var e in kr.il.ToArray()) KkIl(e); kr.il.Clear();
            foreach (var k in All)
            {
                bool su = k == it; var b = k.t; float pp = k == me ? 1 : Mathf.Lerp(.90f, 1.0f, k.se.ppa) * Mathf.Lerp(.93f, 1, lv); b.wiV = pp * (su ? 1.04f : 1); b.mud = .70f * M.Mud(k.P) * pp * (su ? 1.06f : 1); b.hold = su && (kr.Sene || kr.hwi > 0) || b.ice; b.cover = Mathf.MoveTowards(b.cover, su && kr.cheo && b.tam == null ? 1 : 0, dt * 6);
                float de = su ? kr.deop : -1; b.lunge = Mathf.MoveTowards(b.lunge, de >= 0 ? 1 : 0, dt * (de >= 0 ? 13 : 6)); b.push = de >= 0 && de < .24f && b.tam is not Ttwigi.TamByeok ? Quaternion.Euler(0, kkYaw[k.id], 0) * Vector3.forward * 1.7f : Vector3.zero; b.hwi = Mathf.MoveTowards(b.hwi, su && kr.hwi > .15f ? 1 : 0, dt * 6); b.pant = Mathf.MoveTowards(b.pant, 0, dt * 3); if (b.tam is Ttwigi.TamKkok q && kr.Of(k.id).koap) q.Manse(.9f);
            }
        }
        else if (st == St.Over) JDa(5.5f);
        foreach (var k in All) M.Live(k.t.transform.position, k.t.vel, dt); M.Move(dt); Apart(); KkCam(dt); M.Veil(cam.transform.position, me.t.Nun, dt); if (Boot.Test) KkSeom(dt);
    }
    void KkCam(float dt) { fc.near = 0; fc.aim = nunAim + me.t.Nun - me.t.transform.position + Vector3.up * .10f; }

    // 손 뻗기. 내가 할 땐 보는 쪽(마우스)으로, 그쪽에 애가 있으면 걔한테 맞춰 줌
    void KkSon(Kid k, float? yaw)
    {
        if (kr.deop >= 0 || kr.hwi > 0 || kr.Sene) return; float y = yaw ?? fc.yaw; if (yaw == null) { var f = Quaternion.Euler(0, fc.yaw, 0) * Vector3.forward; var mv = F2(k.t.vel); KkokRule.Saram z = null; float top = -9; foreach (var s in kr.da) { if (s.id == k.id || s.boho > 0) continue; var d = s.P - F2(k.t.Nun); float l = d.magnitude; if (l > 1.5f || Mathf.Abs(s.p.y - k.t.Nun.y) > KkokRule.Nop) continue; float c = Mathf.Max(Vector2.Dot(d / Mathf.Max(.01f, l), F2(f)), mv.magnitude > .5f ? Vector2.Dot(d / Mathf.Max(.01f, l), mv.normalized) : -1); if (c < .2f && l > .5f) continue; if (c - l > top) { top = c - l; z = s; } } if (z != null) { var d = z.P - F2(k.t.Nun); y = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; } }
        kkYaw[k.id] = y; kr.Deopseok(); kr.Of(k.id).yaw = y;
    }

    void KkIl(KkokRule.Il e)
    {
        var k = KkNu(e.id); float mn = k == null ? 0 : k == me ? 1 : Mathf.Clamp01(1.2f - (k.P - me.P).magnitude / 7); void S(string n, float v, float p = 1) { Sfx.Play(ear, n, v, p); ear.pitch = 1; }
        switch (e.k)
        {
            case 0: case 1: { var by = e.k == 0 ? KkNu(e.wi) : null; Il($"술래 {(by == null ? "땅" : Name[by.id])} → {Name[k.id]} {(e.n > 0 ? "뺏음 " + e.n : "")} 단 {kkDan[k.id]}"); var o = it; it = k; if (o != null && o != k) { o.t.hold = false; o.t.push = Vector3.zero; Mood(o, 2); } Mood(k, 4); S("ttak", .7f, .85f); StartCoroutine(Hit(e.n > 0 ? .11f : .07f)); if (by != null) { kkPok[by.id] = e.n > 0 ? 1 : 0; if (e.n > 0) { Pop(by.Head + Vector3.up * .3f, "+" + e.n, Gold, 1.4f); kkPok[k.id] = -1; S("coin", .5f); } if (!Hae(by, e.n > 0 ? "꼭대기잡음" : "잡음", 1.1f)) { } StartCoroutine(Nachung(.9f, () => { if (it == k) Hae(k, "잡힘", 1.2f); })); } else Hae(k, "땅", 1.2f); swaps++; if (k == me) { caught++; KkKa(); } else if (o == me) { tagged++; KkKa(); } break; }
            case 2: { kkPok[k.id] = Mathf.Max(kkPok[k.id], .6f); bool ko = kr.Of(k.id).koap; if (k == me) S("click", ko ? .42f : .26f, (ko ? 1.25f : 1) * (1 + e.n * .018f)); if (e.n == 15 && k != me) Hae(k, "거의", 1.3f); break; }
            case 3: if (k != me && Random.value < .5f) Hae(k, "꼭대기", 1.3f); Mood(k, 2); break; case 10: if (k != null && k != it) Mood(k, 0); break;
            case 4: S("whoosh", .45f * Mathf.Max(.3f, mn), 1.15f); break; case 5: { Il("헛손질 " + Name[k.id]); var z = kr.da.Where(s => s.id != k.id).OrderBy(s => (s.p - k.t.Nun).sqrMagnitude).First(); if (z.id == me.id) dodged++; if (Random.value < .5f) Hae(k, "놓침", .9f); break; }
            case 6: Say(k, Num[e.n - 1], .8f); break; case 7: if (st == St.Count) { Mood(k, 5); Hae(k, "간다", .9f); } break; case 9: if (k == me) S("tok", .4f, 1 + e.n * .12f); break; case 8: KkKkeut(); break;
        }
    }

    // ── 애들 몸 ── 머리가 고른 단이랑 자리를 글쇠로 바꿈
    (Vector2, bool, bool, bool) KkMind(Kid k)
    {
        var none = (Vector2.zero, false, false, false); if (kr == null || st is not (St.Play or St.Count)) return none; var s = kr.Of(k.id); if (s == null) return none; bool su = k == it; var m = km[k.id]; float dt = Time.deltaTime; if (su && kr.Sene) { m.Sul_(kr, s, dt); return none; } var o = su ? m.Sul_(kr, s, dt) : m.Ae(kr, s, dt);
        if (o.deop) { if (k != me || auto) KkSon(k, o.yaw); } return KkGal(k, o);
    }
    (Vector2, bool, bool, bool) KkGal(Kid k, KkokMeori.Tteut o) { var (d, run, down, jump) = KkokMom.Gal(k.t, o, kw, clock + k.id * .13f, All.Any(x => x != k && KkTa(x)), (a, b) => Path(a, b, false)); return (F2(d), run, down, jump); }

    // ── 끝 ──
    void KkKkeut()
    {
        if (st == St.Over) return; st = St.Over; hold = 0; var l = kr.Sunwi(); sunwi = l.Select(s => KkNu(s.id)).ToList(); deungsu = sunwi.IndexOf(me) + 1; igim = deungsu == 1; neD = new int[4]; { int q = 0; foreach (var k in sunwi) { int i = System.Array.IndexOf(Ne, k.id); if (i >= 0) neD[i] = q++; } }
        foreach (var k in All) { k.t.hold = true; k.t.push = Vector3.zero; k.t.wind = k.t.lunge = k.t.hwi = 0; Mood(k, k == sunwi[0] ? 2 : 4); if (k == sunwi[0] && k.t.tam is Ttwigi.TamKkok q) q.Manse(6); } Iyagi.one.ui.Keys(); Time.timeScale = 1; Sfx.Play(ear, igim ? "win" : "lose", .5f); ear.pitch = 1; StartCoroutine(Kkeutmal(sunwi[0], true)); if (sunwi.Count > 1) StartCoroutine(KkJin(sunwi[sunwi.Count - 1])); Ttwigi.maka = null; Ttwigi.milchi = null;
        if (!fair) { lv = Mathf.Clamp01(lv + (deungsu == 1 ? .07f : deungsu >= sunwi.Count - 1 ? -.07f : 0)); if (!Boot.Test) PlayerPrefs.SetFloat(nori + "세기", lv); } Debug.Log($"[정글짐] {kr.t:0}초 나 {deungsu}등 {string.Join(" ", l.Select(s => $"{Name[s.id]} {s.Jeom}(잡음 {s.jab} 잡힘 {s.jabH} 꼭대기 {s.dae:0}초)"))} 바뀜 {kr.bakkwim} 피함 {dodged} 세기 {lv:0.00}");
    }
    IEnumerator KkJin(Kid k) { yield return new RealWait(3.0f); if (k != me) Hae(k, "짐", 1.6f); }
    // 시험. 술래가 까닭 없이 서 있거나, 애가 어디 낀 것
    readonly float[] kkS_ = new float[8]; void KkSeom(float dt) { if (st != St.Play) return; foreach (var k in All) { bool bad = k == it ? !kr.Sene && kr.hwi <= 0 && (k.t.Nun - kkAp[k.id]).magnitude < .1f * dt : kkDan[k.id] == -1 && k.t.ground && (k.t.Nun - kkAp[k.id]).magnitude < .1f * dt; kkAp[k.id] = k.t.Nun; float was = kkS_[k.id]; kkS_[k.id] = bad ? was + dt : 0; if (was < 1.3f && kkS_[k.id] >= 1.3f) { int pr = km[k.id].Prey; Il($"[섬 {Name[k.id]} {(k == it ? "술래" : "")} {k.t.Nun} 단 {kkDan[k.id]} {k.t.tam?.GetType().Name} 노림 {(pr >= 0 && KkNu(pr) != null ? Name[pr] + KkNu(pr).t.Nun + " 단 " + kkDan[pr] : "없음")}]"); } } } readonly Vector3[] kkAp = new Vector3[8];

    float po_(Kid k) => kkPok[k.id];
    // ── 화면 ── 점수는 머리 위에 숫자로만. 위 가운데는 내 점수
    void KkGui(float w, float h)
    {
        if (!cam || kr == null || Iyagi.one.ui.DarkNow > .6f) return; Rect Up(Kid k, float up) { var v = cam.WorldToScreenPoint(k.t.Nun + Vector3.up * 1.50f); return v.z > 0 ? new Rect(v.x - 250, h - v.y - 40 - up * h / 720, 500, 40) : new Rect(-999, -999, 1, 1); }
        if (st is St.Play or St.Count)
        {
            foreach (var s in kr.da.OrderBy(s => s.id == me.id)) { var k = KkNu(s.id); bool su = k == it, il = po_(k) < 0; float po = Mathf.Abs(kkPok[k.id]), mal = k.say > 0 && k.word != null ? 44 : 0; if (k == me) { if (!su && s.dan == -1 && !kr.cheo && s.ttang > .6f) Text(Up(k, 4), Mathf.CeilToInt(KkokRule.TtangT - s.ttang).ToString(), 46, Red); continue; } if (su) Text(Up(k, 24 + mal), "술래", 27, Red); if (!kr.cheo && (s.Jeom > 0 || s.dan == 2)) Text(Up(k, 2 + mal * (su ? 1 : 0) - (mal > 0 && !su ? 999 : 0)), s.Jeom.ToString(), (s.koap ? 34 : s.dan == 2 ? 28 : 21) * (1 + .5f * po), il ? Red : s.dan == 2 ? s.koap ? new Color(1, .62f, .2f) : Gold : su ? Red : new Color(1, 1, 1, .9f)); if (!su && s.dan == -1 && !kr.cheo && s.ttang > .6f) Text(Up(k, 30), Mathf.CeilToInt(KkokRule.TtangT - s.ttang).ToString(), 26, Red); }
            if (it != me) Edge(it.t.Nun + Vector3.up * .8f, "술래", Red, 26); var na = kr.Of(me.id); float pk = Mathf.Abs(kkPok[me.id]); if (it == me) Text(new Rect(0, h * .112f, w, h * .05f), "술래", 30, Red); Text(new Rect(0, h * .025f, w, h * .10f), na.Jeom.ToString(), 52 * (1 + .25f * pk), kkPok[me.id] < 0 ? Red : na.koap ? new Color(1, .62f, .2f) : na.dan == 2 && it != me ? Gold : Color.white); float to = Mathf.Max(0, KkokRule.Len - kr.t); int n = Mathf.CeilToInt(to); if (to < 30) Text(new Rect(w * .03f, h * .03f, w * .3f, h * .07f), $"{n / 60}:{n % 60:00}", 26, to < 10 ? Red : Color.white, TextAnchor.MiddleLeft);
        }
        for (int i = pops.Count - 1; i >= 0; i--) { var p = pops[i]; float a_ = (Real.Now - p.born) / 1.0f; if (a_ >= 1) { pops.RemoveAt(i); continue; } var v = cam.WorldToScreenPoint(p.at + Vector3.up * (.34f + .5f * (1 - (1 - a_) * (1 - a_)))); if (v.z > 0) Text(new Rect(v.x - 200, Mathf.Max(h * .15f, h - v.y - 40), 400, 80), p.s, 34 * p.big * (1 + .5f * Mathf.Exp(-a_ * 18)), new Color(p.c.r, p.c.g, p.c.b, Mathf.Clamp01((1 - a_) * 3))); }
        if (st != St.Over || hold < 1.3f || sunwi == null) return; float a = Mathf.Clamp01((hold - 1.3f) * 4); GUI.color = new Color(0, 0, 0, .45f * a); GUI.DrawTexture(new Rect(0, h * .62f, w, h * .32f), Texture2D.whiteTexture); GUI.color = Color.white; Color C(Color c) => new Color(c.r, c.g, c.b, a);
        Text(new Rect(0, h * .63f, w, h * .15f), deungsu + "등", 66, C(igim ? Gold : Color.white)); for (int i = 0; i < sunwi.Count; i++) { var k = sunwi[i]; Text(new Rect(w * (.5f + (i - (sunwi.Count - 1) / 2f) * .15f) - 150, h * .81f, 300, h * .05f), $"{i + 1}  {Name[k.id]}  {kr.Of(k.id).Jeom}", 25, C(k == me ? Gold : Color.white)); }
    }
}
#endif
