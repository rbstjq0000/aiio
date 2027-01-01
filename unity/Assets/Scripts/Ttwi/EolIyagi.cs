#if EOL
using System.Collections;
using System.Linq;
using UnityEngine;

// 얼음땡을 이야기 첫 판으로 쓸 때. 얼음 속에서 시작. 1분 남짓이면 누가 불러서 끝
// 판이랑 규칙은 EolPan 그대로고 점수, 시간, 가위바위보만 안 나옴. 말은 이야기 말풍선으로
public partial class EolPan
{
#if IYAGI
    const bool Lone = false;
#else
    const bool Lone = true;
#endif
    public static bool story, done; bool intro, ending; const float IyLen = 66;

    void IySet() { if (Dora) JSet(); else { place = second ? 2 : 1; best = 0; lv = second ? .15f : .08f; fixed_ = true; } stay = true; done = false; if (Iyagi.bot) { auto = true; skill = Iyagi.skill; me.t.bot = Bot; me.t.cam = null; } foreach (var k in All) { k.head = k.t.GetComponentsInChildren<Transform>().First(q => q.name == "Head"); k.ear = k.t.gameObject.AddComponent<AudioSource>(); k.ear.spatialBlend = .3f; k.ear.minDistance = 4; k.ear.dopplerLevel = 0; } }
    static readonly float[] High = { 1.10f, .94f, 1.02f, 1.22f, 1.16f, .82f };
    void IySay(Kid k, string s, float sec) { bool loud = s.EndsWith("!") && s.Length < 5; Iyagi.one.ui.Tell(k.head, s, loud ? 3 : 0, sec); Voice.Say(k.ear, s, High[k.id], loud ? .30f : .20f); }

    // ── 두 번째 ── 상가에서 해 질 무렵에. 밥 먹으라고 부를 때 술래인 사람이 다 한 권씩 냄. 중간에 딴 일로 부르는 소리가 섞여서 들어 봐야 앎. 다 얼리면 술래가 받음
    public static bool second, all_; public static string first = "덕배", last = ""; float iyEnd; int calls; static readonly Vector3 Apt = new Vector3(4, 9, 22);
    (Kid, string) Nugu(string s) { int i = s.IndexOf(": "); if (i < 0) return (null, s); int k = System.Array.IndexOf(Name, s.Substring(0, i)); return (k == 0 ? me : k > 0 ? kids[k - 1] : null, s.Substring(i + 2)); }
    void Eomma(string s) { Iyagi.one.ui.Tell(null, s, 3, 2.0f, "", Apt); Voice.Say(ear, s, .80f, .24f); }
    IEnumerator IyBegin2()
    {
        tries++; score = 0; heat = 0; t = 0; clock = 0; chain = 0; breath = 1; stun = 0; act = -1; prey = null; pops.Clear(); Time.timeScale = 1; intro = true; st = St.None; ban = null; banT = 0; shown = 0; calls = 0; iyEnd = Random.Range(68f, 86f); int f = System.Array.IndexOf(Name, first); it = f > 0 ? kids[f - 1] : me; var o = M.meet; var ring = All.Where(k => k != me).ToArray();
        void Put(Kid k, Vector2 p) { k.t.Put(new Vector3(p.x, .02f, p.y), Mathf.Atan2(o.x - p.x, o.y - p.y) * Mathf.Rad2Deg); k.ice = false; k.safe = 0; k.word = null; k.say = 0; k.turnT = 0; k.go = k.home = p; k.tapT = -1; k.t.hold = true; k.t.cover = 0; k.eol.Clear(); Mood(k, 0); }
        Put(me, o + new Vector2(0, -1.1f)); for (int i = 0; i < ring.Length; i++) { float a = (-30 + i * 60) * Mathf.Deg2Rad; Put(ring[i], o + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 1.25f); } var ui = Iyagi.one.ui; yield return null; Iyagi.one.Jeonyeok(.38f); fc.enabled = true; fc.yaw = 24; fc.pitch = 17; fc.dist = 4.3f; fc.Jump(); yield return null; yield return null; yield return ui.Dark(false, .5f);
        foreach (var s in Iyagi.Said(it == me ? "상가 시작나" : "상가 시작")) { var (k, w) = Nugu(s); float sec = Iyagi.Read(w); if (k != null) { Say(k, w, sec); k.t.tapAt = me.Head; } for (float e = 0; e < sec + .12f && !(e > .25f && (Pad.Click || Pad.Use)); e += Time.deltaTime) yield return null; } intro = false; Count_(); Big(Name[it.id] + (it == me ? "부터 술래" : " 술래"), it == me ? Red : Gold); ui.Keys("W A S D", "움직이기", "Shift", "빨리 뛰기", "왼쪽 단추", it == me ? "덮쳐서 잡기" : "얼음!"); taughtT = -4;
    }
    IEnumerator Bureum(int i) { var q = Iyagi.Said("상가 부름" + (i + 1)); Eomma(q[0]); yield return new WaitForSeconds(1.5f); for (int k = 1; k < q.Length; k++) { if (ending) yield break; var (w, s) = Nugu(q[k]); if (w != null) Say(w, s, 1.4f); yield return new WaitForSeconds(1.2f); } }
    IEnumerator IyEnd2()
    {
        var ui = Iyagi.one.ui; ui.Keys(); all_ = !Free.Any(); var it_ = it; last = Name[it_.id]; if (all_) { Say(it_, "다 얼렸다!", 1.7f); Mood(it_, 2); } else Eomma(Iyagi.Said("상가 끝")[0]); Time.timeScale = .25f; yield return new RealWait(.55f); Time.timeScale = 1;
        st = St.None; act = -1; prey = null; foreach (var k in All) { k.t.hold = true; k.t.push = Vector3.zero; k.t.wind = k.t.lunge = 0; if (k != it_) Mood(k, 2); } if (!all_) Mood(it_, it_ == me ? 3 : 4); Big("술래 " + last, it_ == me ? Red : Gold); Sfx.Play(ear, "ttakbig", .5f); float y0 = fc.yaw, d0 = fc.dist, p0 = fc.pitch; if (it_ != me) fc.target = it_.t.transform; for (float e = 0; e < 1.7f; e += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, e / .5f); fc.dist = Mathf.Lerp(d0, 2.6f, u); fc.pitch = Mathf.Lerp(p0, 10, u); yield return null; } done = true;
    }

    IEnumerator IyBegin()
    {
        if (second) { yield return IyBegin2(); yield break; }
        tries++; score = 0; heat = 0; t = 0; clock = 0; chain = 0; breath = 1; stun = 0; act = -1; prey = null; pops.Clear(); Time.timeScale = 1; intro = true; st = St.Play; var deok = kids[0]; it = kids[4]; ban = deok; banT = 99; shown = 0;
        void Put(Kid k, float x, float z, float yaw) { k.t.Put(new Vector3(x, .02f, z), yaw); k.ice = false; k.safe = 0; k.word = null; k.say = 0; k.turnT = 0; k.go = k.home = new Vector2(x, z); k.tapT = -1; k.t.hold = false; k.t.cover = 0; k.eol.Clear(); Mood(k, 0); }
        Put(me, -3.4f, -5.6f, 8); Put(deok, -.4f, 5.2f, 200); Put(it, -5.6f, -.2f, 90); Put(kids[3], -3.6f, -.6f, 90); Put(kids[2], 1.4f, -2.6f, 270); Put(kids[1], 5.2f, 2.4f, 250); Mood(it, 5);
        me.ice = me.t.ice = true; me.since = 9; me.eol.Freeze(); Mood(me, 3); var mine = me.t.GetComponentsInChildren<Renderer>().Concat(me.eol.GetComponents<Renderer>()).ToArray(); yield return null; foreach (var r in mine) r.enabled = false; var pal = deok.t.bot; fc.enabled = false; var ui = Iyagi.one.ui; var muff = cam.gameObject.AddComponent<AudioLowPassFilter>(); muff.cutoffFrequency = 700; ui.Ice(1, 0); float t0 = 0; bool come = false; var stand = me.P + new Vector2(.10f, .92f); cam.fieldOfView = 58;
        deok.t.bot = () => { if (!come) return (Vector2.zero, false, false, false); var d = stand - deok.P; return d.magnitude < .16f ? (Vector2.zero, false, false, false) : ((d.magnitude > 1.4f ? Path(deok.P, stand, false) - deok.P : d).normalized * Mathf.Clamp01(d.magnitude * 1.2f + .25f), d.magnitude > 1.2f, false, false); };
        void Look() { t0 += Time.deltaTime; var h = new Vector3(me.P.x, 1.13f, me.P.y); var to = come && deok.P.y < 2 ? new Vector3(deok.P.x, 1.10f, deok.P.y) : new Vector3(me.P.x + 1.0f, .95f, me.P.y + 6); look_ = t0 < .02f ? to : Vector3.Lerp(look_, to, 1 - Mathf.Exp(-2.6f * Time.deltaTime)); cam.transform.SetPositionAndRotation(h + new Vector3(Mathf.Sin(t0 * 1.3f) * .006f, Mathf.Sin(t0 * 2.1f) * .006f, .02f), Quaternion.LookRotation(look_ - h)); }
        eyes = Look; yield return null; yield return Iyagi.one.Open_(.55f); while (t0 < 1.5f) yield return null; come = true; for (float w = 0; w < 6 && (deok.P - stand).magnitude > .25f; w += Time.deltaTime) yield return null; Mood(deok, 3); var q = Iyagi.Said("얼음땡 시작"); Say(deok, q[0], 1.7f); yield return new WaitForSeconds(1.55f);
        deok.tapT = 0; deok.t.tapAt = new Vector3(me.P.x, 1.02f, me.P.y); Say(deok, "땡!", .8f); yield return new WaitForSeconds(.08f); ear.PlayOneShot(Eoleum.Split, .8f); ui.Ice(1, 1); yield return new WaitForSeconds(.12f); ui.Ice(1, 2); yield return new WaitForSeconds(.14f); ui.Ice(1, 3); yield return new WaitForSeconds(.10f);
        ear.PlayOneShot(Eoleum.Broke, .9f); Destroy(muff); ui.Ice(0, 3); foreach (var r in mine) r.enabled = true; bool shut = false; me.eol.Crack(new Vector3(deok.P.x, .95f, deok.P.y), () => { me.t.ice = false; shut = true; Mood(me, 2); }); yield return new WaitForSeconds(.05f);
        eyes = null; cam.fieldOfView = 50; fc.enabled = true; fc.yaw = 24; fc.pitch = 19; fc.dist = 4.4f; fc.Jump(); while (!shut) yield return null; me.ice = false; me.safe = 1.5f; StartCoroutine(Hit(.05f)); yield return new WaitForSeconds(.35f); Mood(deok, 0); Say(deok, q[1], 1.5f); deok.t.bot = pal; deok.go = deok.home = new Vector2(3, -1.5f); deok.turnT = .2f; ban = null; prey = null; pick = 0; intro = false; me.since = 0; ui.Keys("W A S D", "움직이기", "Shift", "빨리 뛰기", "마우스", "둘러보기");
    }
    Vector3 look_; System.Action eyes; int taught; float taughtT, motJab, joyong, daEol; Kid itJeon;
    // 이야기 첫 판에서 애들이 얼음을 제때 못 외치는 정도. 술래가 오래 안 바뀔수록 커짐
    float Heot(float def) => story && !second ? Mathf.Lerp(def, .80f, it == me ? Mathf.InverseLerp(2, 9, motJab) : Mathf.InverseLerp(5, 17, motJab)) : def;
    void LateUpdate() { eyes?.Invoke(); }

    // 처음 겪는 일마다 글쇠를 한 번씩만 알려 줌
    void IyTick(float dt)
    {
        // 첫 판은 심심할 틈이 없게. 술래가 오래 못 잡거나 한참 조용하면 빨라지고, 애들도 얼음을 놓침
        if (it != itJeon) { itJeon = it; motJab = 0; } motJab += dt; joyong = act >= 0 || stun > 0 ? 0 : joyong + dt; if (!second) lv = it == me ? .08f : Mathf.Max(Mathf.Lerp(.14f, .80f, Mathf.InverseLerp(6, 20, motJab)), Mathf.Lerp(.14f, .95f, Mathf.InverseLerp(3, 9, joyong)));
        // 너무 일찍 다 얼어 버리면 제일 급한 애가 못 참고 움직여서 술래가 됨
        if (!second && !ending && heat < 46 && !Free.Any() && All.All(k => !k.eol.Busy)) { daEol += dt; if (daEol > 1.5f) { daEol = -9; var k = kids.Where(q => q != it && q.ice).OrderByDescending(q => q.se.geup + Random.value * .2f).First(); Say(k, k.id == 4 ? "아, 못 참겠다!" : "아, 다리 저려!", 1.0f); Moved(k); } } else if (Free.Any()) daEol = 0;
        var ui = Iyagi.one.ui; taughtT += dt; void Teach(int bit, params string[] s) { if ((taught & bit) != 0) return; taught |= bit; taughtT = 0; ui.Keys(s); } if (taughtT > 7) ui.Keys();
        if (it == me) Teach(1, "왼쪽 단추", "덮쳐서 잡기"); else if (me.ice) Teach(2, "", "친구가 땡 해 줄 때까지 꼼짝 말기"); else if ((it.P - me.P).magnitude < 3.4f && heat > 3) Teach(4, "왼쪽 단추", "얼음!"); else if (kids.Any(k => k.ice) && heat > 9) Teach(8, "", "얼음 된 친구한테 가서 땡!");
        if (second) { Iyagi.one.Jeonyeok(Mathf.Lerp(.38f, .60f, heat / 80)); if (calls < 2 && !ending && heat > (calls == 0 ? 23 : 45)) StartCoroutine(Bureum(calls++)); if (!ending && (heat > iyEnd || heat > 12 && !Free.Any() && All.All(k => !k.eol.Busy))) { ending = true; StartCoroutine(IyEnd2()); } return; }
        if (!ending && (heat > IyLen || heat > 46 && !Free.Any() && All.All(k => !k.eol.Busy))) { ending = true; StartCoroutine(IyEnd()); }
    }
    IEnumerator IyEnd()
    {
        var ui = Iyagi.one.ui; ui.Keys(); var eun = kids[2]; bool all = !Free.Any(); if (all && it != me) { Say(it, Iyagi.Said("얼음땡 다얼음")[0], 1.6f); Mood(it, 2); yield return new WaitForSeconds(1.7f); } var q = Iyagi.Said("얼음땡 끝"); var o = new Vector3(6, 8, 26); st = St.None; act = -1; prey = null; foreach (var k in All) { k.t.hold = true; k.t.push = Vector3.zero; k.t.wind = k.t.lunge = 0; Mood(k, 0); }
        ui.Tell(null, q[0], 3, 2.0f, "", o); Voice.Say(ear, q[0], .82f, .20f); yield return new WaitForSeconds(1.7f); Mood(eun, 3); Say(eun, q[1], 1.3f); yield return new WaitForSeconds(1.5f); done = true;
    }

    void IyGui(float w, float h)
    {
        if (it == null || me == null || !cam) return;
        Rect Up(Kid k, float up) { var v = cam.WorldToScreenPoint(k.Head); return v.z > 0 ? new Rect(v.x - 250, h - v.y - 40 - up * h / 720, 500, 40) : new Rect(-999, -999, 1, 1); } if (intro || ending && !second) return;
        if (st == St.Play && it != me && act >= 0 && act < WindT + .08f) Text(Up(it, 30), "!", prey == me ? 58 : 34, Red);
        if (it != me) { Edge(it.t.transform.position + Vector3.up * .6f, "술래", Red, prey == me ? 34 : 24); foreach (var k in kids) if (k.ice) Edge(k.t.transform.position + Vector3.up * .6f, "땡", Cold, 20); } else foreach (var k in Free.OrderBy(k => (k.P - me.P).magnitude).Take(2)) Edge(k.t.transform.position + Vector3.up * .6f, Name[k.id], Color.white, 22);
        float b = (Real.Now - bigAt) / 1.3f; if (b < 1) Text(new Rect(0, h * .20f, w, h * .16f), big, 50 * (1 + .4f * Mathf.Exp(-b * 16)), new Color(bigC.r, bigC.g, bigC.b, Mathf.Clamp01((1 - b) * 4)));
    }
}
#endif
