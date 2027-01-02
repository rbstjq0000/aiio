using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 돌아다니기. 장면을 열어 두고 마음대로 놀다가, 가고 싶을 때 걸어서 다음 장소로 감
//   @말거리 이름 라벨|라벨     가까이 가서 E. 누를 때마다 다음 라벨
//   @길 x z 거리 라벨 글       그 앞에서 E를 누르면 돌아다니기가 끝나고 그 라벨로. 맨 처음 적은 길이 이야기 길
//   @가까이 x z 거리 라벨      지나가면 한 번
//   @놀자 이름…                놀이터에서 그 애들끼리 기구를 타고 놂
//   @돌아다녀                  위에 적은 것들로 시작. 라벨 안에서 @나가기 라벨이면 바로 끝
public partial class Iyagi
{
    class Geori { public string who; public string[] l; public int n; } class Gilmok { public Vector3 p; public float r; public string l, w, n; } class Gyeot { public Vector3 p; public float r; public string l; }
    readonly List<Geori> geori = new List<Geori>(); readonly List<Gilmok> gilmok = new List<Gilmok>(); readonly List<Gyeot> gyeot = new List<Gyeot>(); string naga = ""; bool dora; static readonly HashSet<string> gabon = new HashSet<string>();
    public bool Jik => Jikjeop; public bool Dora => dora; bool Jikjeop => me && me.Tago && me.nol == null;      // 놀이터에서 내 몸을 놀이터 몸놀림으로 움직이는 중

    // "상가로 이동하기"에서 이름만
    static string Ireum_(string w) => System.Text.RegularExpressions.Regex.Replace(w, "(으로|로) 이동하기$|에? 들어가기$", "");
    void DoraBiu() { geori.Clear(); gilmok.Clear(); gyeot.Clear(); naga = ""; dora = false; jukT = 0; }
    bool DoraDo(string k, string[] a, string r, out IEnumerator e)
    {
        e = null; switch (k)
        {
            case "말거리": { var q = geori.Find(g => g.who == a[0]); if (q == null) geori.Add(q = new Geori { who = a[0] }); q.l = r.Substring(a[0].Length).Trim().Split('|'); q.n = 0; return true; }
            case "길": { int i = r.IndexOf(a[3], System.StringComparison.Ordinal) + a[3].Length; var w = r.Substring(i).Trim(); int sl = w.IndexOf('/'); gilmok.Add(new Gilmok { p = new Vector3(F(a[0]), Here_, F(a[1])), r = F(a[2]), l = a[3], w = sl > 0 ? w.Substring(sl + 1) : w, n = sl > 0 ? w.Substring(0, sl) : Ireum_(w) }); return true; }
            case "가까이": gyeot.Add(new Gyeot { p = new Vector3(F(a[0]), Here_, F(a[1])), r = F(a[2]), l = a[3] }); return true;
            case "놀자": foreach (var n in a) { var b = Find(n); if (b) StartCoroutine(Nolja(b)); } return true;
            case "나가기": naga = r; return true;
            case "돌아다녀": e = Doradanyeo(); return true;
        }
        return false;
    }

    IEnumerator Doradanyeo()
    {
        if (naga != "") naga = ""; dora = true; Free(); if (gilmok.Count > 0 && Ground(gilmok[0].p - me.transform.position).magnitude > 4) eye.Toward(gilmok[0].p); float t = 0, still = 0; Vector3 was = me.transform.position; bool nol = scene == "Nol" && !gil; if (nol) { yield return null; Jikjeop_(true); } int bi = -1;
#if MAKCHA_TEST
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-mulgeon") > 0) foreach (var q in every) if (q) Note($"물건 {scene} {(kept.Contains(q) ? "열림" : "닫힘")} {q.word} ({q.GetType().Name}) {q.Mark.x:0.0} {q.Mark.z:0.0}");
#endif
        while (naga == "")
        {
            yield return null; if (!me) yield break; float dt = Time.deltaTime; t += dt; if (nol) NolSon(dt); var at = me.transform.position; still = Ground(at - was).magnitude < .02f ? still + dt : 0; was = at; bool bin = nol ? me.tt.tam == null && me.tt.ground : Bin;
            foreach (var q in gyeot) if (q.l != "" && Ground(at - q.p).magnitude < q.r) { var l = q.l; q.l = ""; yield return Part(l); if (naga != "") break; } if (naga != "") break;
            if (gil) { yield return DoraBot(++bi); if (t > 240) { Note("돌아다니기 안 끝남"); naga = gilmok.Count > 0 ? gilmok[0].l : ""; if (naga == "") yield break; } continue; }
#if MAKCHA_TEST
            if (bot) { var g0 = gilmok.Count > 0 ? gilmok[0].p : at; foreach (var q in geori) if (q.n < q.l.Length && Find(q.who) is { } b0 && b0.transform.position.y < .3f) { g0 = b0.transform.position; break; } if (me.tt == null || me.tt.tam == null) Aim(g0); }
#endif
            Geori who = null; float best = 1.5f; foreach (var q in geori) { if (q.n >= q.l.Length) continue; var b = Find(q.who); if (!b || !b.isActiveAndEnabled) continue; var d = b.transform.position - at; float far = Ground(d).magnitude + Mathf.Abs(d.y) * .3f; if (far < best) { best = far; who = q; } }
            Gilmok go = null; foreach (var q in gilmok) if (Ground(at - q.p).magnitude < q.r && (who == null || best > .9f)) { go = q; who = null; }
            if (!nol) Ne(who != null || go != null); if (!bin) continue; if (gabangS >= 0 && nol && Jikjeop) { if (Purse.Have(gabangS) == 0) Purse.Give(gabangS, 1); Pocket.next = gabangS; } if (nol && Jikjeop && (Pad.Bag || gabangS >= 0) && Purse.All > 0) { gabangS = -1; yield return NolJumeoni(); still = 0; continue; }
            foreach (var q in gilmok) boy.talk.Pyo(q.p + (q.p.z < -9 && nol ? Vector3.back * 1.6f : Vector3.zero) + Vector3.up * 2.6f, q.n);
            if (go != null) { boy.talk.Mark(at + Vector3.up * 1.55f, "E", go.w); if (Pad.Use) naga = go.l; }
            else if (who != null) { var b = Find(who.who); boy.talk.Mark(b.Top + Vector3.up * .30f, "E", "말 걸기"); if (Pad.Use) { if (!nol) Ne(false); yield return Malgeolgi(b, who.l[who.n++]); } }
            // 한참 못 찾고 있으면 이야기 길을 알려 줌
            if (gilmok.Count > 0) { bool lost = t > 75 || still > 25; ui.Way(gilmok[0].p + Vector3.up * .9f, lost && go == null ? .8f : 0); }
        }
        ui.Way(default, 0); walkT += t; ui.Task(""); ui.Keys(); if (Jikjeop) Jikjeop_(false); if (!nol) Ne(false); Lock(); me.Halt(); var l_ = naga; DoraBiu(); Jump(l_);
    }
    // 놀이터에서 주머니 꺼내기. 매달리는 몸을 잠깐 내려놓고 평소 몸으로 돌아와서 꺼냄. 다 놀면 도로 올라탐
    public static int gabangS = -1; /* 시험할 때 G 대신 꺼낼 번호 */ IEnumerator NolJumeoni()
    {
        ui.Keys(); Jikjeop_(false); yield return null; boy.things = Eopseum; boy.GetComponent<CharacterController>().enabled = true; boy.walk.busy = false; Pocket.yeolgi = true; for (float t = 0; t < .5f && !Pocket.Open && !Meok.one.Busy; t += Time.deltaTime) yield return null; Pocket.yeolgi = false; while (me && (Pocket.Open || Meok.one && Meok.one.Busy)) yield return null; if (!me) yield break; yield return null; Jikjeop_(true);
    }
    IEnumerator Malgeolgi(Baeu b, string l)
    {
        var d = Ground(b.transform.position - me.transform.position); if (!b.Tago && b.body == "") b.Turn(Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg); b.Look(me); me.Look(b); if (!Jikjeop) StartCoroutine(Boigi(b)); yield return Part(l); if (me) me.Look((Baeu)null);
    }
    // 말 거는데 상대가 화면 밖이면 내 등 너머로 보이게 살살 돌림. 마우스를 움직이면 바로 그만둠
    IEnumerator Boigi(Baeu b)
    {
        var c = boy.cam.GetComponent<Camera>(); var v = c.WorldToViewportPoint(b.Top); if (v.z > .8f && v.x > .16f && v.x < .84f && v.y > .15f && v.y < .92f) yield break; var d = Ground(b.transform.position - me.transform.position); float to = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, off = Mathf.DeltaAngle(to, boy.cam.yaw) >= 0 ? 32 : -32, sp = 0, sp2 = 0; to += off;
        for (float t = 0; t < 1.1f && b && me && free; t += Time.deltaTime) { if (!bot && Pad.Ms is { } m && m.delta.ReadValue().sqrMagnitude > 9) yield break; boy.cam.yaw = Mathf.SmoothDampAngle(boy.cam.yaw, to, ref sp, .24f); boy.cam.pitch = Mathf.SmoothDamp(boy.cam.pitch, 12, ref sp2, .24f); yield return null; }
    }
    // 시험: 말거리를 다 듣고 나감. -yeop이면 안 가 본 옆길부터
    IEnumerator DoraBot(int n)
    {
        IEnumerator Ga(Vector3 p, float r) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; me.Go(p, null, true); for (float t = 0; t < 30 && Ground(me.transform.position - p).magnitude > r; t += Time.deltaTime) { if (!me.Going) me.Go(p, null, true); yield return null; if (!me) yield break; } if (Ground(me.transform.position - p).magnitude > r) Note($"못 감 돌아다니기 {file}:{label} {p} 지금 {me.transform.position}"); me.Halt(); }
        foreach (var q in geori) if (q.n < q.l.Length) { var b = Find(q.who); if (!b) { q.n = 99; continue; } if (!b.Tago) yield return Ga(b.transform.position, 1.4f); yield return Malgeolgi(b, q.l[q.n++]); yield break; }
        foreach (var q in gyeot) if (q.l != "") { yield return Ga(q.p, q.r * .9f); yield break; }
        if (gilmok.Count == 0) yield break; var g = gilmok[0]; if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-yeop") > 0) foreach (var q in gilmok) if (gabon.Add(file + label + q.l)) { g = q; if (q != gilmok[0]) break; g = gilmok[0]; } yield return Ga(g.p, g.r); naga = g.l;
    }

#if EOL
    // ── 놀이터에서 내 몸으로 매달리고 타기 ── Ttwi/의 몸놀림을 그대로 씀
    Vector3 aim0; float jukT; string tipWas = ""; readonly Dictionary<string, float> tipBom = new Dictionary<string, float>();
    void Jikjeop_(bool on)
    {
        if (on) { me.Rise(); if (me.jit) me.jit.Clear(); if (me.act) { me.act.Off(); me.act.reachW = me.act.reachW2 = 0; } foreach (var g in me.folk.grip) g.w = 0; Olla(me); boy.walk.busy = true; me.tt.bot = null; me.tt.hold = false; me.tt.cam = boy.cam.transform; if (boy.walk.steps.Length > 0) me.tt.step = boy.walk.steps[0]; me.tt.Kyeogi(); aim0 = boy.cam.aim;
#if MAKCHA_TEST
            { var ar = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(ar, "-mae"); if (i > 0) { if (NolAe.All.Count == 0) NolAe.Jja(); var ae = new NolAe(me.tt, (p, q) => q, null) { pin = ar[i + 1] }; me.tt.bot = () => { if (jukT > 22 && me.tt.tam == null) { ae.Drop(99); NolAe.aes.Remove(ae); me.tt.bot = null; return default; } var q = ae.Bot(); if (me.tt.cam) { var c = Vector3.ProjectOnPlane(me.tt.cam.forward, Vector3.up).normalized; q.Item1 = new Vector2(q.Item1.x * c.z - q.Item1.y * c.x, q.Item1.x * c.x + q.Item1.y * c.z); } return q; }; } }      // 시험: 앞 22초는 그 기구만 탐
#endif
        }
        else { boy.cam.aim = aim0; boy.cam.roll = 0; me.tt.Kkeugi(); me.folk.hold = false; var p = me.transform.position; float y = Gil.Floor(p, Here_); if (y > -50) p.y = y; me.transform.position = p; }
    }
#if EOL
    bool GiguMi => giguNu && Time.time - giguB < .1f;
#else
    bool GiguMi => false;
#endif
    void NolSon(float dt)
    {
        boy.cam.aim = aim0 + me.tt.Nun - me.transform.position; float e = me.tt.eoji * me.tt.eoji; jukT += dt; boy.cam.roll = Mathf.Lerp(boy.cam.roll, e <= 0 ? 0 : Mathf.Sin(jukT * 3.1f) * 5 * e, 1 - Mathf.Exp(-6 * dt)); if (!free) return;
        string[] k = me.tt.tam switch
        {
            null => me.tt.Mwo is { } m ? new[] { "Space", m } : new string[0], Ttwigi.TamGureum => new[] { "W", "건너기", "Space", "위로", "Ctrl", "놓기" }, Ttwigi.TamWi w => w.Sitting ? new[] { "Ctrl", "내려가기" } : GiguMi ? new[] { "F", "밀기", "Ctrl", "앉기", "Space", "뛰기" } : new[] { "Ctrl", "앉기", "Space", "뛰기" }, Ttwigi.TamKkok when GiguMi => new[] { "F", "밀기", "Space", "뛰어내리기" }, Ttwigi.TamKkok => new[] { "W A S D", "내려가기", "Space", "뛰어내리기" }, Ttwigi.TamByeok => new[] { "W S", "오르내리기", "A D", "옆으로", "Space", "뛰어내리기" },
            Ttwigi.TamBar => new[] { "W S", "흔들기", "A D", "옆으로", "Space", "앞으로 뛰기" }, Ttwigi.TamBong => new[] { "W", "오르기", "A D", "돌기", "Ctrl", "미끄러지기" }, Ttwigi.TamMilgi => new[] { "W", "밀기", "Shift", "세게", "Space", "올라타기", "Ctrl", "놓기" }, Ttwigi.TamTagi => new[] { "W", "가운데로", "S", "끝으로", "Space", "뛰어내리기" },
            Ttwigi.TamGeune q => q.Dol ? new[] { "W", "다리 뻗기", "Space", "내리기" } : new[] { "W S", "구르기", "Shift", "서서 타기", "A D", "줄 꼬기", "Space", "뛰어내리기" }, Ttwigi.TamDul => new[] { "W S", "구르기", "Space", "내리기" }, Ttwigi.TamEop => new[] { "W S", "발로 차기", "Space", "내리기" }, Ttwigi.TamDeung => new[] { "W", "세게 밀기", "Ctrl", "그만" }, _ => new string[0]
        };
        var s = string.Join("|", k); if (s != "") { tipBom.TryGetValue(s, out float seen); tipBom[s] = seen + dt; if (seen > 14) { s = ""; k = new string[0]; } } if (s != tipWas) { tipWas = s; ui.Keys(k); }
    }
    IEnumerator Nolja(Baeu b)
    {
        if (!Gigu.Any && Gigu.dams.Count == 0) yield break; if (NolAe.All.Count == 0) NolAe.Jja(); b.follow = null; if (!b.Tago) { b.Halt(); b.Rise(); if (b.jit) b.jit.Clear(); if (b.act) { b.act.Off(); b.act.reachW = b.act.reachW2 = 0; } foreach (var g in b.folk.grip) g.w = 0; yield return null; Olla(b); b.tt.Kyeogi(); }
        if (b.nol == null) { b.nol = new NolAe(b.tt, null, null); b.tt.bot = b.nol.Bot; } var ae = b.nol; float next = 0; Vector2 to = default; ae.gil = (p, q) => { if (Time.time < next && (to - p).sqrMagnitude > .06f) return to; next = Time.time + .35f; var l = Gil.Find(new Vector3(p.x, Here_, p.y), new Vector3(q.x, Here_, q.y)); to = q; if (l != null) foreach (var v in l) { var u = new Vector2(v.x, v.z); if ((u - p).sqrMagnitude > .09f) { to = u; break; } } return to; };
        ae.mal = s => { if (b && !parting && Ground(b.transform.position - me.transform.position).magnitude < 7) b_Mal(b, s); }; ae.sal = false; ae.Drop(Random.Range(1.5f, 4)); ae.len = 0;
    }
    void b_Mal(Baeu b, string s) { if (!cheot) b_Mal_(b, s); } void b_Mal_(Baeu b, string s) => ui.Tell(b.head ? b.head : b.transform, s, 0, Read(s) + .3f, "");
#else
    float jukT; void Jikjeop_(bool on) { } void NolSon(float dt) { } IEnumerator Nolja(Baeu b) { yield break; }
#endif
}
