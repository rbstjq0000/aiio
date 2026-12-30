using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 손에서 손으로 건네기, 들고 다니기, 숨기기랑 뛰기
public partial class Iyagi
{
    // ── 소품 ── 손에 쥐는 데가 원점
    static Mesh jaru; static Mesh Jaru()      // 검정 비닐봉지. 목이 가늘고 아래는 든 것 모양대로 네모짐
    {
        if (jaru) return jaru; const int S = 30; var ring = new[] { (0f, .009f, .006f), (-.030f, .014f, .008f), (-.066f, .026f, .013f), (-.100f, .050f, .027f), (-.138f, .074f, .044f), (-.185f, .084f, .054f), (-.232f, .083f, .054f), (-.262f, .074f, .048f), (-.274f, .050f, .032f), (-.277f, 0f, 0f) }; var v = new List<Vector3>(); var t = new List<int>();
        for (int i = 0; i < ring.Length; i++) for (int k = 0; k <= S; k++) { var (y, rx, rz) = ring[i]; float a = k * Mathf.PI * 2 / S, c = Mathf.Cos(a), s = Mathf.Sin(a), n = i < 3 ? 2 : i > 5 ? 3.4f : 2.6f, r = Mathf.Pow(Mathf.Pow(Mathf.Abs(c), n) + Mathf.Pow(Mathf.Abs(s), n), -1 / n), fold = 1 + (i < 5 ? .13f : .035f) * Mathf.Sin(a * 7 + i * .5f) + .03f * Mathf.Sin(a * 3 + i * 1.7f); v.Add(new Vector3(c * rx * r * fold, y + (i > 2 && i < 8 ? .006f * Mathf.Sin(a * 4 + i) : 0), s * rz * r * fold)); if (i > 0 && k < S) { int q = (i - 1) * (S + 1) + k, w = q + S + 1; t.AddRange(new[] { q, q + 1, w, q + 1, w + 1, w }); } }
        jaru = new Mesh { name = "봉지", vertices = v.ToArray(), triangles = t.ToArray() }; jaru.RecalculateNormals(); jaru.RecalculateBounds(); return jaru;
    }
    Transform Sopum(string n)
    {
        var t = new GameObject(n).transform; left.Add(t.gameObject); switch (n)
        {
            case "오천원": case "천원": { var l = Leaf.Make(n, Pm(n, .1f), Pm(n, .1f), 8, 2, (u, v) => new Vector3(u * .142f - .010f, (.5f - v) * .070f, .009f * Mathf.Sin(u * 2.7f) + .003f * Mathf.Sin(v * 3.1f + u * 4))); Keep_(l.transform, t); l.Draw(); break; }
            case "봉지": Ob("봉지", Jaru(), Cm(new Color32(30, 30, 34, 255), .62f), Vector3.zero, Quaternion.identity, Vector3.one, t); foreach (int s in new[] { -1, 1 }) Ob("귀", Lathe(new[] { new Vector2(.004f, 0), new Vector2(.007f, .02f), new Vector2(.004f, .045f), new Vector2(0, .05f) }, 8), Cm(new Color32(30, 30, 34, 255), .62f), Vector3.zero, Quaternion.Euler(0, 0, s * 34), Vector3.one, t); break;
            case "동전": for (int i = 0; i < 4; i++) { var c = Ob("백 원", Stuff.One.Goods("c100"), Stuff.One.goodsMat, new Vector3(.012f * (i % 2 * 2 - 1), .002f * i, .010f * (i / 2 * 2 - 1)), Quaternion.Euler(0, i * 77, 0), Vector3.one, t); } break;
            case "오십원": case "백원": Ob(n, Stuff.One.Goods("c100"), Stuff.One.goodsMat, Vector3.zero, Quaternion.identity, Vector3.one * (n == "백원" ? 1 : .9f), t); break;
            case "요구르트": { var p = new[] { new Vector2(0, 0), new Vector2(.0165f, 0), new Vector2(.0185f, .003f), new Vector2(.0185f, .022f), new Vector2(.0160f, .028f), new Vector2(.0185f, .034f), new Vector2(.0185f, .050f), new Vector2(.0125f, .060f), new Vector2(.0135f, .066f), new Vector2(0, .066f) }; Ob("병", Lathe(p, 26), Cm(new Color32(236, 206, 168, 255), .45f), Vector3.zero, Quaternion.identity, Vector3.one, t); var l = Leaf.Make("글씨", Pm("요구르트", .4f), Pm("요구르트", .4f), 24, 1, (u, v) => { float a = u * Mathf.PI * 2; return new Vector3(Mathf.Sin(a) * .0189f, .0205f - v * .016f, -Mathf.Cos(a) * .0189f); }); Keep_(l.transform, t); l.Draw(); Ob("뚜껑", Lathe(new[] { new Vector2(.0142f, 0), new Vector2(.0142f, .0016f), new Vector2(0, .0018f) }, 22), Cm(new Color32(206, 60, 50, 255), .7f), new Vector3(0, .0655f, 0), Quaternion.identity, Vector3.one, t); break; }
            case "연고": { Ob("몸", Stuff.One.Rod, Cm(new Color32(238, 240, 240, 255), .5f), new Vector3(0, .012f, 0), Quaternion.identity, new Vector3(.021f, .030f, .013f), t); Box("접힌 끝", new Vector3(0, .046f, 0), new Vector3(.025f, .010f, .0035f), Cm(new Color32(238, 240, 240, 255), .5f), t); Box("띠", new Vector3(0, .016f, 0), new Vector3(.0214f, .016f, .0134f), Cm(new Color32(62, 134, 92, 255), .5f), t); Ob("뚜껑", Stuff.One.Rod, Cm(new Color32(62, 134, 92, 255), .5f), new Vector3(0, -.024f, 0), Quaternion.identity, new Vector3(.010f, .007f, .010f), t); break; }
            default: Note("소품 없음 " + n); break;
        } return t;
    }
    static void Son1(Baeu b, int i, Vector3 p, float w) { if (b.act) { if (i == 0) { b.act.reach = p; b.act.reachW = w; } else { b.act.reach2 = p; b.act.reachW2 = w; } b.act.grip++; } else if (b.folk) { var g = b.folk.grip[i]; g.w = w; g.at = p; g.spread = .8f; } }
    static Vector3 Jip_(Baeu b, int i, Vector3 no) { var m = b.GetComponentInChildren<Momjit>(); return m ? m.Pinch(i) : no; }
    static Vector3 SonJari(Baeu b, int i, Vector3 no) { var m = b.GetComponentInChildren<Momjit>(); return m ? m.Hand(i) : no; }
    static void Mohjim(Baeu b, int i, float k) { var m = b.GetComponentInChildren<Momjit>(); if (m) m.Want[i] = k; }
    static float Yaw_(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; static Vector3 Ground(Vector3 d) { d.y = 0; return d; }

    // ── 들고 다니기 ── 왼손에 들고 걸으면 흔들림
    Transform deun; string deunN = ""; void Deulgi(string who, string what)
    {
        if (deun) Destroy(deun.gameObject); deun = null; deunN = ""; var b = Find(who); if (!b) return; if (b == me) var["든것"] = what is "" or "없음" ? "" : what; if (b.jit) b.jit.hanson = b.who == "선생님" || what is not ("" or "없음"); if (what is "" or "없음") { Mohjim(b, 1, Momjit.Auto); return; } if (what == "우산") { var["든것"] = ""; Usan(b); return; } deunN = what; var t = deun = Sopum(what); Mohjim(b, 1, .86f); var late = new GameObject("든 것").AddComponent<Late>(); left.Add(late.gameObject); Vector3 was = b.transform.position, v0 = Vector3.zero; Vector2 a = default, v = default;
        late.go = () => { if (!t || !b) { Destroy(late.gameObject); return; } float dt = Mathf.Max(Time.deltaTime, 1e-4f); var p = SonJari(b, 1, b.transform.TransformPoint(-.18f, .55f, .02f)); var ve = (p - was) / dt; was = p; if (ve.sqrMagnitude > 60) ve = v0; var ac = b.transform.InverseTransformDirection((ve - v0) / dt); v0 = ve; int n = Mathf.CeilToInt(dt * 60); for (int i = 0; i < n; i++) { float h = dt / n; v += (new Vector2(Mathf.Clamp(ac.z, -14, 14), Mathf.Clamp(-ac.x, -14, 14)) * 26 - a * 62 - v * 4.6f) * h; a += v * h; } a = Vector2.ClampMagnitude(a, 34); t.SetPositionAndRotation(p, b.transform.rotation * Quaternion.Euler(a.x, 82, a.y)); };
    }

    // 바닥에 내려놓은 봉지. 조금 주저앉음
    Transform Naeryeo(Vector3 p) { var t = Sopum("봉지"); t.localScale = new Vector3(1.08f, .84f, 1.10f); t.SetPositionAndRotation(new Vector3(p.x, Here_ + .277f * .84f, p.z), Quaternion.Euler(4, 30, 5)); return t; }
    // 쪼그려서 옆에 놓음. 장면이 바뀌면 도로 들고 있음
    IEnumerator Naeryeonwa(Vector3 p)
    {
        if (deunN != "봉지") yield break; p.y = Here_; var act = me.act; var d = Ground(p - me.transform.position); if (d.magnitude > .5f) { me.Go(p - d.normalized * .34f, Yaw_(d)); for (float w = 0; w < 3 && me.Going; w += Time.deltaTime) yield return null; me.Halt(); d = Ground(p - me.transform.position); } me.Turn(Yaw_(d)); me.Look(p); yield return new WaitForSeconds(.2f); act.Go(Acting.Squat, 3, .85f); var a = me.transform.TransformPoint(-.18f, .55f, .02f); var b = p + Vector3.up * .235f; yield return Over_(.55f, u => Son1(me, 1, Vector3.Lerp(a, b, Ease_(u)), Ease_(Mathf.Clamp01(u * 2)))); var kept_ = var["든것"]; Deulgi("나", "없음"); var["든것"] = kept_; Naeryeo(p); Sfx.Play(me.ear, "rustle", .45f, .85f); yield return Over_(.30f, u => Son1(me, 1, b, 1 - Ease_(u))); act.Off(); me.Look((Baeu)null); yield return new WaitForSeconds(.25f);
    }

    // ── 건네기 ── 준 사람 손에서 받는 사람 손으로. 종이돈은 양 끝을 잡고, 봉지는 왼손으로 받아 그대로 들고 다님
    IEnumerator Geonne(string from, string to, string what)
    {
        var a = Find(from); var b = Find(to); if (!a || !b) { Note("건넬 사람 없음 " + from + " " + to); yield break; } bool bag = what == "봉지", fixA = a.who == "할머니", coin = what is "동전" or "오십원" or "백원"; float lo = coin ? .022f : .112f, li = coin ? .012f : .116f; if (a == me && deunN == what) Deulgi("나", "없음"); a.Halt(); b.Halt(); a.Rise(); var d = Ground(b.transform.position - a.transform.position); float far = a.big && b.big ? .86f : a.big || b.big ? .72f : .62f; if (d.magnitude > far + .10f) { var n = d.normalized; if (fixA) b.Go(a.transform.position + n * far, Yaw_(-n)); else a.Go(b.transform.position - n * far, Yaw_(n)); for (float t0 = 0; t0 < 4 && (a.Going || b.Going); t0 += Time.deltaTime) yield return null; d = Ground(b.transform.position - a.transform.position); }
        float y = Yaw_(d); if (!fixA) a.Turn(y); b.Turn(y + 180); a.Look(b); b.Look(a); yield return Wait(.28f, false); var item = Sopum(what); int hb = bag ? 1 : 0; Mohjim(a, 0, bag ? .8f : Momjit.Auto); if (!bag) { Momjit.Nip(a, 0); Momjit.Nip(b, 0); }
        var A = a.transform; var B = b.transform; Vector3 P0() => A.TransformPoint(.17f, a.big ? .84f : .56f, .13f); Vector3 Meet() => B.TransformPoint(bag ? -.06f : .05f, b.big ? .98f : .83f, .27f); float wa = 0, wb = 0; bool his = false; Vector3 X() => Ground(B.position - A.position).normalized; var late = new GameObject("건네는 것").AddComponent<Late>(); left.Add(late.gameObject);
        void Put() { if (!item) return; var x = X(); if (bag) { item.SetPositionAndRotation(his ? SonJari(b, 1, Meet()) : SonJari(a, 0, P0()), Quaternion.LookRotation(x) * Quaternion.Euler(0, 82, 0)); return; } var fw = (Vector3.down * .72f + Vector3.Cross(Vector3.up, x) * .4f).normalized; fw = Vector3.ProjectOnPlane(fw, x).normalized; item.SetPositionAndRotation(his ? Jip_(b, 0, Meet()) - x * li : Jip_(a, 0, P0()), Quaternion.LookRotation(fw, Vector3.Cross(fw, x))); } late.go = Put; if (bag) Sfx.Play(a.ear, "rustle", .4f, .9f);
        yield return Over_(.46f, u => { wa = Mathf.Clamp01(u * 2.4f); Son1(a, 0, Vector3.Lerp(P0(), Meet() - X() * (bag ? .02f : lo), Ease_(u)), wa); if (u > .45f) { wb = Mathf.InverseLerp(.45f, 1, u); Son1(b, hb, Meet(), Ease_(wb)); } }); yield return Over_(.16f, u => { Son1(a, 0, Meet() - X() * (bag ? .02f : lo), 1); Son1(b, hb, Meet(), 1); }); his = true; if (bag) Mohjim(b, 1, .86f); Sfx.Play(b.ear, coin ? "coin" : "rustle", bag ? .5f : .22f, bag ? .85f : 1.5f);
        // 준 손은 거두고, 받은 손은 가슴 앞에서 한 번 보고 주머니로
        Vector3 See() => B.TransformPoint(bag ? -.13f : .035f, b.big ? .95f : bag ? .70f : .80f, bag ? .18f : .23f); Vector3 Pocket() => B.TransformPoint(.135f, b.big ? .78f : .50f, .055f); yield return Over_(.34f, u => { Son1(a, 0, Vector3.Lerp(Meet() - X() * lo, P0(), Ease_(u)), 1 - Ease_(u)); Son1(b, hb, Vector3.Lerp(Meet(), See(), Ease_(u)), 1); }); Momjit.Nip(a, 0, false); Mohjim(a, 0, Momjit.Auto); Son1(a, 0, P0(), 0);
        if (bag) { yield return Over_(.30f, u => Son1(b, 1, See(), 1 - Ease_(u))); Destroy(late.gameObject); Destroy(item.gameObject); Deulgi(to, what); }
        else { yield return Over_(.34f, u => Son1(b, 0, See(), 1)); yield return Over_(.34f, u => Son1(b, 0, Vector3.Lerp(See(), Pocket(), Ease_(u)), 1)); Sfx.Play(b.ear, coin ? "coin" : "rustle", coin ? .12f : .20f, coin ? .9f : 1.7f); Destroy(late.gameObject); Destroy(item.gameObject); Momjit.Nip(b, 0, false); yield return Over_(.22f, u => Son1(b, 0, Pocket(), 1 - Ease_(u))); }
    }

    // ── 형들 ── 안 보는 동안 E를 누르고 있으면 주머니 돈이 하나씩 양말로 감. 그다음은 뛰기. 누르고 있는 만큼 높이 뛰고, 낮으면 다시 시키고, 주머니에 동전이 있으면 짤랑거림. 너무 높으면 양말 속 동전도 소리가 남
    void Jjal(AudioSource at, int n, float v) { for (int i = 0; i < Mathf.Min(n, 5); i++) StartCoroutine(After(i * Random.Range(.028f, .062f), () => Sfx.Play(at, "coin", v * Random.Range(.6f, 1), Random.Range(.92f, 1.35f)))); }
    static bool Nul_ => Pad.Kb != null && Pad.Kb.eKey.isPressed || Pad.Gm != null && Pad.Gm.buttonWest.isPressed;
    static Acting.Pose Ttwi_(float down, float up) => new Acting.Pose().Hip(0, -.130f * down, -.030f * down, 15 * down).Back(9 * down, 0, 0, 7 * down, 0, 0).Head(-13 * down).Hand(.155f + .06f * up, .585f - .03f * down + .12f * up, .03f - .10f * down + .05f * up, -.155f - .06f * up, .585f - .03f * down + .12f * up, .03f - .10f * down + .05f * up).Elbow(1.1f, 1.1f, .4f, .4f).Foot(.014f, 0, 0, -.014f, 0, 0).Tip(14 * up, 14 * up, 6, -6);
    static int Hap(List<int> l) { int s = 0; foreach (int x in l) s += x; return s; }
    IEnumerator Hyeongdeul()
    {
        var s = Find("작은형"); var g = Find("큰형"); if (!s || !g) { Note("형 없음"); yield break; } int won = (int)N("엄마돈"), coin = Mathf.Min((int)N("엄마동전"), won / 100), own = Purse.Won / 100 * 100; var jum = new List<int>(); var yang = new List<int>(); int rest = won - coin * 100; if (rest >= 5000) { jum.Add(5000); rest -= 5000; } while (rest >= 1000) { jum.Add(1000); rest -= 1000; } if (rest >= 500) { jum.Insert(0, 500); rest -= 500; } coin += (rest + own) / 100; for (int i = 0; i < coin; i++) jum.Insert(0, 100); int all = Hap(jum); void Say_(string l) { if (Lab(l)) StartCoroutine(Part(l)); }
        var act = me.act; var z = me.transform; float t = 0, play = 0; me.Halt(); me.frozen = false; var toHim = Ground((s.transform.position + g.transform.position) / 2 - z.position).normalized; Transform nohun = null; if (deunN == "봉지") { nohun = Naeryeo(z.position - toHim * .34f + Vector3.Cross(Vector3.up, toHim) * .10f); var keep_ = var["든것"]; Deulgi("나", "없음"); var["든것"] = keep_; } me.Turn(Yaw_(toHim)); me.Look(s); s.Look(me); g.Look(me); s.Turn(Yaw_(-toHim)); g.Turn(Yaw_(-toHim));

        // 숨기기. 옆에서 보는 화면. 고개를 돌리면 멈춰야 함
        var side = Vector3.Cross(Vector3.up, toHim); if (Vector3.Dot(side, Vector3.forward) < 0) side = -side; var mid = Vector3.Lerp(z.position, (s.transform.position + g.transform.position) / 2, .47f); eye.Fix(mid + side * 4.15f + Vector3.up * 1.06f - toHim * .35f, mid + Vector3.up * .80f, 39);
        var chip = ui.Chip("주머니 0,000원   양말 0,000원", 34, IyUi.Ink, out var word); chip.anchorMin = chip.anchorMax = Vector2.zero; void Don_() { word.text = $"<size=76%><color=#865c46>주머니</color></size> {Hap(jum):#,0}원   <size=76%><color=#865c46>양말</color></size> {Hap(yang):#,0}원"; chip.sizeDelta = new Vector2(word.preferredWidth + 62, 72); chip.anchoredPosition = new Vector2(46 + chip.sizeDelta.x / 2, 82); } Don_(); chip.gameObject.SetActive(jum.Count > 0);
        float turn = 1.5f, gaze = 0, stay = 0, low = 0, put = 0, late = Random.Range(.16f, .30f); bool see = false, caught = false, was = false; int call = 0; float len = jum.Count > 0 ? 13.5f : 5; if (jum.Count > 0) ui.Keys("E 누르고 있기", "양말에 숨기기"); Say_("형들부름"); yield return new WaitForSeconds(bot && fast ? .2f : 1.6f); s.Look(g); g.Look(s);
        while (t < len)
        {
            float dt = Time.deltaTime; t += dt; yield return null; if (!see && (turn -= dt) <= 0) { see = true; gaze = 0; stay = Random.Range(.85f, 1.45f); s.Look(me); if (Random.value < .5f) g.Look(me); s.act.Face(5); } if (see) { gaze += dt; if (gaze > .46f && low > .30f) { caught = true; break; } if (gaze > stay) { see = false; turn = Random.Range(1.25f, 2.5f); s.Look(g); g.Look(s); s.act.Face(0); late = Random.Range(.16f, .34f); } }
            if (son) E_(!(see && gaze > late) && jum.Count > 0); bool press = (gil ? !(see && gaze > late) : Nul_) && jum.Count > 0; if (press != was) { was = press; if (press) { act.Go(Acting.Squat, 3.4f, .8f); Sfx.Play(me.ear, "fold", .16f, 1.2f); } else act.Off(); } low = Mathf.MoveTowards(low, press ? 1 : 0, dt * 4.6f); if (press) { me.Look(z.TransformPoint(.05f, .1f, .2f)); act.reach = z.TransformPoint(.075f, .150f + .012f * Mathf.Sin(t * 22) * (low > .8f ? 1 : 0), .085f); act.reach2 = z.TransformPoint(-.02f, .170f, .115f); act.reachW = act.reachW2 = Ease_(low); act.grip++; } else { act.reachW = act.reachW2 = 0; me.Look(s); }
            if (press && low > .82f) { put += dt; if (put > .44f) { put = 0; int x = jum[0]; jum.RemoveAt(0); yang.Add(x); Don_(); Sfx.Play(me.ear, "rustle", .20f, 1.5f); if (x < 1000) Sfx.Play(me.ear, "coin", .10f, 1.5f); if (jum.Count == 0) { ui.Keys(); len = Mathf.Min(len, t + 2.2f); } } } else put = 0;
            if (call == 0 && t > 4.6f) { call++; Say_("재촉1"); } if (call == 1 && t > 8.6f) { call++; Say_("재촉2"); }
        }
        if (son) Key_(); ui.Keys(); act.Off(); act.reachW = act.reachW2 = 0; me.Look(s); s.Look(me); g.Look(me); s.act.Face(0); if (caught) { s.act.Face(5); yield return Part("들킴말"); } else yield return Part("다가감"); play += t; me.Turn(Yaw_(toHim));
        var p0 = z.position; s.Go(p0 + toHim * .98f - side * .46f, null); g.Go(p0 + toHim * 1.04f + side * .48f, null); for (float w = 0; w < 5 && (s.Going || g.Going); w += Time.deltaTime) yield return null; foreach (var h in new[] { s, g }) { h.Halt(); h.Turn(Yaw_(Ground(p0 - h.transform.position))); h.Look(me); }

        // 뛰기. 두 사람 사이로 보임
        eye.Fix(p0 + toHim * 2.30f + Vector3.up * 1.20f, p0 + Vector3.up * .72f, 41); act.Face(4); yield return Part("뛰어말"); int ok = 0, weak = 0, sus = 0, end = 0; bool Coin(List<int> l) => l.Exists(x => x < 1000); int Dongjeon(List<int> l) => l.FindAll(x => x < 1000).Count; me.frozen = true; float hold = 0; t = 0; bool tip = false; ui.Keys("Space 길게", "높이 뛰기");
        while (end == 0)
        {
            // 누르는 동안 움츠림
            hold = 0; float wait = 0, want = Mathf.Lerp(Random.Range(.10f, .42f), .25f, skill); while (true) { float dt = Time.deltaTime; yield return null; wait += dt; t += dt; if (son) Hand_(default, wait > .5f && hold < want); bool press = gil ? wait > .5f && hold < want : Pad.Hit; if (press && !Meomchum.On) { hold += dt; act.Go(Ttwi_(Mathf.Clamp01(hold / .46f), 0), 7, .8f); if (hold > .50f) break; } else if (hold > 0) break; else act.Go(Ttwi_(0, 0), 4, .8f); if (wait > 7 && !tip) { tip = true; Say_("더높이"); wait = 0; } }
            float high = Mathf.Lerp(.035f, .31f, Mathf.InverseLerp(.03f, .48f, hold)), v = Mathf.Sqrt(2 * 8.6f * high), y = 0; Sfx.Play(me.ear, "step", .4f, 1.3f); if (tip) tip = false; for (float a = 0; y >= 0 && a < 1; a += Time.deltaTime) { y = v * a - 4.3f * a * a; act.hop = Mathf.Max(0, y); act.Go(Ttwi_(.10f, Mathf.Clamp01(high * 5)), 9, .8f); yield return null; }
            act.hop = 0; act.Go(Ttwi_(.30f + high, 0), 8, .7f); eye.Bump(.010f + high * .04f); Sfx.Play(me.ear, "step", .55f + high, .82f); bool ring = Coin(jum) && high > .055f, faint = !ring && Coin(yang) && high > .215f; if (ring) Jjal(me.ear, Dongjeon(jum), .30f + high * 2.2f); else if (faint) Jjal(me.ear, Mathf.Min(2, Dongjeon(yang)), .16f); yield return new WaitForSeconds(.42f); act.Go(Ttwi_(0, 0), 4, .8f); t += .8f;
            if (ring) end = 1; else if (faint && ++sus >= 2) end = 2; else if (faint) { s.act.Go(Baeu.Jase_("숙임")); yield return Part("이상한소리"); s.act.Off(); ok++; } else if (high < .115f) { weak++; if (weak >= 4) end = jum.Count > 0 ? 3 : 4; else yield return Part(weak == 1 ? "더높이" : "더높이2"); } else { ok++; if (ok < 3) yield return Part(ok == 1 ? "또" : "또2"); }
            if (end == 0 && ok >= 3) end = jum.Count > 0 ? 3 : 4;
        }
        ui.Keys(); act.Off(); me.frozen = false; play += t; yield return new WaitForSeconds(.25f); int lost = 0;
        Set("걸린데", end); if (end == 1) yield return Part("걸림"); else if (end == 2) yield return Part("양말걸림"); else if (end == 3) yield return Part("지폐");
        if (end < 4)
        {
            // 손바닥에 올려 놓음
            var got = end == 2 ? "동전" : jum.Exists(x => x >= 1000) ? jum.Contains(5000) ? "오천원" : "천원" : "동전"; lost = Hap(jum) + (end == 2 ? Hap(yang) : 0); jum.Clear(); if (end == 2) yang.Clear(); var it = Sopum(got); Vector3 Out() => z.TransformPoint(.03f, .80f, .27f); void It() { var q = Jip_(me, 0, Out()); it.SetPositionAndRotation(q + Vector3.up * .012f, z.rotation * (got == "동전" ? Quaternion.identity : Quaternion.Euler(62, 0, 90))); } var la = new GameObject("내민 돈").AddComponent<Late>(); left.Add(la.gameObject); la.go = It; if (got != "동전") Momjit.Nip(me, 0);
            Jjal(me.ear, got == "동전" ? 3 : 1, .25f); me.Look(z.TransformPoint(0, .7f, .5f)); yield return Over_(.45f, u => Son1(me, 0, Vector3.Lerp(z.TransformPoint(.14f, .50f, .06f), Out(), Ease_(u)), Mathf.Clamp01(u * 3))); Don_(); yield return Part("뺏김전"); yield return Over_(.34f, u => { Son1(me, 0, Out(), 1); Son1(s, 0, Out() + toHim * .05f + Vector3.up * .03f, Ease_(u)); }); la.go = () => it.SetPositionAndRotation(Jip_(s, 0, Out()), z.rotation * Quaternion.Euler(62, 0, 90)); Sfx.Play(s.ear, got == "동전" ? "coin" : "rustle", .5f); yield return Over_(.40f, u => { Son1(me, 0, Out(), 1 - Ease_(u)); Son1(s, 0, Vector3.Lerp(Out(), s.transform.TransformPoint(.18f, .84f, .08f), Ease_(u)), 1); }); Destroy(la.gameObject); Destroy(it.gameObject); Momjit.Nip(me, 0, false); yield return Over_(.2f, u => Son1(s, 0, s.transform.TransformPoint(.18f, .84f, .08f), 1 - Ease_(u)));
            me.Look(s); yield return Part("뺏김말");
            // 가면서 머리를 쓱쓱
            float tb = 0; var hat = me.head; act.Face(4); yield return Over_(1.5f, u => { tb += Time.deltaTime; float w = Mathf.Clamp01(Mathf.Min(u * 4, (1 - u) * 5)), r = Mathf.Sin(tb * 13) * .035f; Son1(g, 0, me.Top + Vector3.up * .060f + side * r - toHim * .02f, Ease_(w)); act.Kick(14, Mathf.Cos(tb * 13) * 16 * w); act.Kick(1, -.10f * w * Mathf.Abs(Mathf.Sin(tb * 13))); }); Son1(g, 0, g.transform.TransformPoint(.2f, .8f, .1f), 0);
        }
        else yield return Part("없네");
        Destroy(chip.gameObject); int kept_ = Hap(yang) + Hap(jum); Set("뺏김", lost); Set("양말", Hap(yang)); Set("엄마동전", 0); Set("엄마돈", Mathf.Min(won, kept_)); int mineLeft = Mathf.Max(0, kept_ - won); if (mineLeft != Purse.Won) Purse.Money(mineLeft - Purse.Won); play_ += play; Debug.Log($"[이야기] 형들 {(end == 1 ? "주머니 동전" : end == 2 ? "양말 동전" : end == 3 ? "종이돈" : "안 걸림")}, 처음 {all}, 양말 {Hap(yang)}, 뺏김 {lost}, {play:0}초{(caught ? ", 숨기다 들킴" : "")}");
        // 가 버림
        var gone = z.position - toHim * .2f - side * 1.1f; s.Go(new Vector3(-10.86f, 0, .55f), null); yield return new WaitForSeconds(.35f); g.Go(new Vector3(-10.60f, 0, .75f), null); me.Look(s); yield return new WaitForSeconds(1.1f); eye.Fix(p0 + toHim * 2.1f + side * 1.9f + Vector3.up * .95f, p0 + Vector3.up * .74f - side * .3f, 38); yield return new WaitForSeconds(1.6f); Off(s); Off(g); Sfx.Play(ear, "clack", .2f, .7f); if (nohun) { Destroy(nohun.gameObject); Deulgi("나", "봉지"); Sfx.Play(me.ear, "rustle", .4f, .9f); } yield return Part("혼자말"); yield return Wait(.5f, true);
    }
}
