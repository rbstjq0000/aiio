using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 이야기에서 피시방 자리 하나를 여럿이 돌려 쓰기(앉기, 인터넷, 자판, 마우스, 물풍선에 훈수 두기). 용돈으로 사 먹기, 소독차 따라가기도 여기
// 화면 속 인터넷 그림이랑 애들 말은 저장소에 안 올리는 데(Resources/Iyagi)에 있음
public partial class Iyagi
{
    float K(string n, float d) => var.ContainsKey(n) ? N(n) : d;      // 카메라 자리 같은 숫자. 대본에서 @둠으로 바꿔 가며 맞춤
    Orak Pcd(float z = -1.38f) { Orak o = null; float d = .5f; foreach (var q in FindObjectsByType<Orak>(FindObjectsSortMode.None)) if (q.body == "pcd" && q.transform.position.x > 3) { float f = Mathf.Abs(q.transform.position.z - z); if (f < d) { d = f; o = q; } } if (!o) Note("컴퓨터 없음"); return o; }

    // ── 자리 ── 앉은 애 말고는 뒤랑 옆에 붙어 섬. 앉으러 간 애 자리는 덕배가 메움
    static readonly (string n, float x, float z, float yaw)[] Dwi = { ("보라", 2.80f, -1.86f, 80), ("동수", 2.18f, -1.78f, 80), ("현우", 1.80f, -1.30f, 90) };
    void Jarijapgi(Orak o, string who)
    {
        var b = Find(who); if (!b) { Note("앉을 사람 없음 " + who); return; } o.Anchi(null); bool hyeong = who == "작은형"; void P(string n, float x, float z, float yaw) { var q = Find(n); if (!q || q == b) return; q.frozen = false; q.follow = null; q.Body(""); q.Put(new Vector3(x, Here_, z), yaw); q.Look(o.Hwamyeon); q.mood0 = 0; q.Face(0); }
        foreach (var (n, x, z, y) in Dwi) P(n == who ? "덕배" : n, x, z, y); if (who == "나") P("덕배", 1.95f, -.70f, 100); else P("나", 1.95f, -.70f, 100); if (hyeong) P("덕배", 2.30f, -.30f, 110); b.follow = null; b.Body(""); b.Face(0); o.Anchi(b);
    }
    // 모니터 정면. 글씨가 읽히게 반듯하게 봄
    void HwaCam(Orak o, float f) { var d = (o.Pt(0, -1, 0) - o.Pt(0, 0, 0)).normalized; var c = o.Hwamyeon; var p = c + d * K("웹d", .575f) + Vector3.up * K("웹u", .045f); var l = c + Vector3.up * K("웹b", -.004f); eye.Fix(p, l, f); eye.Slide(p, l); foreach (var b in All) if (b && b.isActiveAndEnabled && b.head && (b.head.position - p).magnitude < .42f) eye.Garim(b); }
    IEnumerator Computer(string how, string who)
    {
        var o = Pcd(); if (!o) yield break; switch (how)
        {
            case "화면": HwaCam(o, K("웹각", 31)); break;
            case "비움": o.Anchi(null); break;
            case "잠김": o.Jamgeum(); break;
            case "손님": { var b = Find(who); var q = Pcd(who == "큰형" ? .50f : -.44f); if (q) q.Sonnim(b); break; }      // 옆자리에서 게임하는 사람
            case "일어남": foreach (var q in FindObjectsByType<Orak>(FindObjectsSortMode.None)) if (q.sonnim && q.sonnim.who == who) q.Sonnim(null); break;
            case "앉기":
                if (!free) Free(); eye.Toward(o.Mark); float t = 0; if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; me.Go(o.stand, null); }
                while (true) { t += Time.deltaTime; bool near = Ne(o.Far(me.transform.position) < .85f); if (near) { boy.talk.Mark(o.Mark, "E", "앉기"); if (Pad.Use || gil && t > 2 && !me.Going) break; } ui.Way(o.Mark, t > 5 && !near ? 1 : 0); if (gil && t > 25) { Note("컴퓨터까지 못 감"); break; } yield return null; }
                walkT += t; ui.Way(default, 0); Lock(); me.Halt(); ui.Task(""); yield return Fade(true, .25f); Jarijapgi(o, "나"); Sfx.Play(ear, "creak", .16f, 1.3f); break;
            default: Note("모르는 말 컴퓨터 " + how); break;
        }
    }
    IEnumerator Taja(string n) { var o = Pcd(); if (!o) yield break; float t = Time.realtimeSinceStartup; HwaCam(o, K("웹각", 31)); yield return new WaitForSeconds(.2f); yield return o.Chigi(n, ui); Set("타수", o.tasu); play_ += Time.realtimeSinceStartup - t; }
    IEnumerator Nureugi(string n) { var o = Pcd(); if (!o) yield break; float t = Time.realtimeSinceStartup; HwaCam(o, K("웹각", 31)); yield return o.Nureugi(n, ui); play_ += Time.realtimeSinceStartup - t; }

    // ── 물풍선 ── 내 차례면 내가 두고, 남이 앉았으면 옆에서 소리침. 애마다 듣는 법이 다름(PungAe)
    const float Kan = 1 / 60f; static readonly int[] Hyeongpan = { 9890, 9684, 9307 };      // 형이 두는 판. 씨앗이 같으면 늘 똑같이 흘러가서, 알맞게 끝나는 것만 골라 둠
    static readonly (Vector2 d, string s)[] Jjok = { (Vector2.up, "위!"), (Vector2.down, "아래!"), (Vector2.left, "왼쪽!"), (Vector2.right, "오른쪽!") }; static string Jjok_(Vector2 d) { foreach (var q in Jjok) if ((q.d - d).sqrMagnitude < .1f) return q.s; return "저기!"; }
    static Vector2 Neat(Vector2 m) => m.magnitude < .5f ? default : Mathf.Abs(m.x) > Mathf.Abs(m.y) ? new Vector2(Mathf.Sign(m.x), 0) : new Vector2(0, Mathf.Sign(m.y));
    Vector3 Yeop(Orak o, float x, float y) { var c = Camera.main; return c ? o.Hwamyeon + c.transform.right * x + c.transform.up * y : o.Hwamyeon; }      // 모니터 옆 자리. 말풍선이 화면을 안 가리게
    void Pmal(Orak o, Baeu b, string g, float x, float y, int kind = 0, string tag = "") { var s = Duel.Fresh(Said(g)); if (s == "" || !b) return; b.Say(s, .22f); ui.Tell(null, s, kind == 0 && s.EndsWith("!") && s.Length < 9 ? 3 : kind, Read(s) + .2f, tag, Yeop(o, x, y)); }

    IEnumerator Pung_(string who, bool again)
    {
        var o = Pcd(); var b = Find(who); if (!o || !b) { Note("물풍선 할 사람 없음 " + who); yield break; } float real = Time.realtimeSinceStartup; bool na = b == me, hyeong = who == "작은형"; if (!ui.Black) yield return Fade(true, .22f); ui.Hush(); Jarijapgi(o, who); foreach (var q in All) if (q && q != b && !q.frozen && !q.big) q.Look(o.Hwamyeon);
        int seed = hyeong ? Hyeongpan[(int)N("형판") % Hyeongpan.Length] : Random.Range(100, 99999); var id = var.TryGetValue("이름", out var nm) && nm != "" && nm != "0" ? nm : "DBK"; string feel = null;
        var g = new PanPung(seed) { ids = new[] { id, "LOVE", "KING99", "1004" }, sol = hyeong ? new[] { 0f, .05f, .30f, .05f } : new[] { 0f, .15f, .50f, .10f }, limit = hyeong ? 50 : 45, power = 2, wall = hyeong ? .30f : .5f, boost = hyeong ? 4 : 0, plain = true }; o.Pung(g, s => feel = s); var ae = na ? null : new PungAe(g, who switch { "덕배" => PungAe.Who.Deok, "현우" => PungAe.Who.Hyun, "동수" => PungAe.Who.Dong, "보라" => PungAe.Who.Bora, _ => PungAe.Who.Hyeong }, hyeong ? 7 : seed + 1);
        if (na) HwaCam(o, K("판각", 33)); else { var p = new Vector3(K("훈x", 2.12f), K("훈y", 1.56f), K("훈z", -.82f)); var l = o.Hwamyeon + new Vector3(K("훈a", 0), K("훈b", -.012f), K("훈c", .03f)); eye.Fix(p, l, K("훈각", 15)); eye.Slide(p, l); }
        ui.low = 40; if (na) ui.Keys("W A S D", "움직이기", "Space", "물풍선", "Q", "바늘"); else if (!hyeong) ui.Keys("W A S D", "어디로 가라고 하기", "Space", "놔!", "Q", "바늘!"); yield return Fade(false, .25f);
        float t = 0, acc = 0, botT = 1, chat = na && !again ? 2.4f : 3, out_ = 0, yell = 1.6f, gari = 6.5f, gariT = 0; Vector2 was = default; var pend = new Pan.In(); bool king = false, hush = false; int n = 0; Baeu mak = null; Vector3 home = default;
        void Oechi(PungAe.Cmd c, Vector2 d, string s) { n++; me.Face(6); me.Say(s, .24f); ui.Tell(null, s, 3, .5f, "", Yeop(o, K("내말x", .21f), K("내말y", -.10f))); if (hyeong) { if (!hush || n % 6 == 0) { hush = true; Pmal(o, b, "풍덩 형 조용", -.24f, -.02f); } } else ae.Hear(c, d); }
        while (true)
        {
            yield return null; float dt = Mathf.Min(Time.deltaTime, .05f); t += dt; chat -= dt; bool play = g.mode == Pan.Mode.Play; if (t > (na ? 8 : 10)) ui.Keys();
            // 내 손이나 내 입
            if (na) { if (son) { var q_ = play ? g.Mind(skill, dt) : default; Move_(q_.move, q_.a || q_.ad, false, q_.b || q_.bd); } if (!gil) { pend.move = Pad.Move; pend.a = Pad.Hit; pend.ad |= Pad.Click; pend.bd |= Pad.Again; } }
            else if (play)
            {
                if (bot) { if ((botT -= dt) < 0 && !hyeong) { botT = Random.Range(.5f, .75f); var f = g.Flee(); void Mal_(PungAe.Cmd c, Vector2 d, string s) { if (son) Move_(d, c == PungAe.Cmd.Put, false, c == PungAe.Cmd.Pin); else Oechi(c, d, s); } if (g.Trapped) Mal_(PungAe.Cmd.Pin, default, "바늘!"); else if (f != default) { if (who == "보라") f = -f; Mal_(PungAe.Cmd.Go, f, Jjok_(f)); } else if (who == "동수") { if (g.Good()) Mal_(PungAe.Cmd.Put, default, "놔!"); else if ((f = g.Toward()) != default) Mal_(PungAe.Cmd.Go, f, Jjok_(f)); } } else if (son && botT < .3f) Key_(); }
                if (!gil) { var d = Neat(Pad.Move); if (d != was && d != default) Oechi(PungAe.Cmd.Go, d, Jjok_(d)); was = d; if (Pad.Click) Oechi(PungAe.Cmd.Put, default, "놔!"); if (Pad.Again) Oechi(PungAe.Cmd.Pin, default, "바늘!"); }
            }
            acc += dt; while (acc >= Kan) { acc -= Kan; var i = !na ? ae.Step(Kan) : gil ? g.Mind(skill, Kan) : pend; o.Han(i, Kan); pend.ad = pend.bd = false; } o.Geurim();
            // 앉은 애 말
            if (ae != null && ae.say != null) { if (!hyeong) Pmal(o, b, $"풍덩 {who} {ae.say}", K("걔말x", -.24f), K("걔말y", -.02f)); if (ae.say is "갇힘" or "너 때문") b.Face(2); ae.say = null; }
            if (feel == "아야") { eye.Bump(.012f); foreach (var q in All) if (q && !q.big && q != b) q.Face(2); } feel = null;
            if (na && !again && play && chat < 0) { chat = Random.Range(3.2f, 5f); Banter("풍덩 구경"); } if (hyeong && play && chat < 0) { chat = Random.Range(2.6f, 3.6f); Banter(g.Foes > 1 ? "풍덩 형" : "풍덩 형 막판"); }
            if (!king && g.Gone(2)) { king = true; if (hyeong) { foreach (var q in All) if (q && !q.big && q != b) { q.Face(1); q.Do("만세", 1.3f); } Banter("풍덩 형 잡음"); chat = 3; } }
            // 다 같이 시킴. 제일 작은 소리만 맞음. 누가 머리를 들이밀면 E로 비키게 함
            if (na && again && play)
            {
                if ((yell -= dt) < 0)
                {
                    yell = Random.Range(2.1f, 3.0f); var ok = g.Flee(); if (ok == default) ok = g.Toward(); if (ok == default) ok = Vector2.up; int k = Random.Range(0, 3); var pos = new[] { new Vector2(-.23f, .06f), new Vector2(.23f, .07f), new Vector2(-.23f, -.07f) }; int j = 0; foreach (var w in new[] { "덕배", "보라", "현우" }) { var q = Find(w); Vector2 d; do d = Jjok[Random.Range(0, 4)].d; while (d == ok); if (q && q != mak && j != k) { q.Say(Jjok_(d), .22f); ui.Tell(null, Jjok_(d), 3, 1.1f, w, Yeop(o, pos[j].x, pos[j].y)); } j++; } var ds = Find("동수"); if (ds) { ds.Say(Jjok_(ok), .12f); ui.Tell(null, Jjok_(ok).TrimEnd('!') + "……", 2, 1.4f, "동수", Yeop(o, .23f, -.09f)); }
                }
                if (!mak && (gari -= dt) < 0) { mak = Find(var.TryGetValue("방해애", out var ba) && ba != "" ? ba : "덕배") ?? Find("덕배"); if (mak) { home = mak.transform.position; mak.frozen = false; mak.Go(o.Pt(K("막x", .40f), K("막y", -.60f), 0), o.Look_ + K("막돔", -14)); gariT = 0; } }
                if (mak) { gariT += dt; if (!mak.Going && mak.body == "") { mak.Body("숙임"); mak.Look(o.Hwamyeon); } if (gariT > .7f) { var hp = mak.head ? mak.head.position : mak.Top; boy.talk.Mark(hp + Vector3.up * .12f, "E", "비켜!"); if (son) E_(gariT > 2.4f && Mathf.Repeat(gariT, .5f) < .1f); if (Pad.Use || gil && gariT > 2.4f || gariT > 9) { if (gariT <= 9) { me.Say("비켜!", .26f); ui.Tell(null, "비켜!", 3, .7f, "", Yeop(o, 0, -.11f)); } mak.Body(""); mak.Go(home, 90); Pmal(o, mak, "풍덩 비킴", .23f, .06f, 0, mak.who); mak = null; gari = Random.Range(8f, 11f); } } }
            }
            if (!play && (out_ += dt) > (hyeong ? 1.9f : 1.4f)) break; if (t > 75) { Note("못 끝냄 물풍선 " + who); break; }
        }
        if (mak) { mak.Body(""); mak.Put(home, 90); } bool won = g.won; Set("이김", won ? 1 : 0); int tat = ae != null && !hyeong && ae.blame > 0 && !won ? 1 : 0; Set("탓", tat); if (tat > 0) { Set("방해", N("방해") + 1); if (!var.TryGetValue("방해애", out var bb) || bb == "") var["방해애"] = who; } if (na && g.Gone(2) && !g.Gone(0)) Set("킹", N("킹") + 1);
        o.Kkeun(); ui.Keys(); ui.Hush(.25f); ui.low = 0; play_ += Time.realtimeSinceStartup - real; Note($"풍덩 {who}{(again ? " 또" : "")} {t:0.0}초, {(won ? "이김" : "짐")}, 외침 {n}, 내 탓 {(ae != null ? ae.blame : 0)}, 킹 {king}, 남은 {g.Foes}");
    }
#if DEVELOPMENT_BUILD || MAKCHA_TEST
    void PungSkip(string who) { Set("이김", picks++ % 2); Set("탓", who is "덕배" or "동수" or "보라" ? picks % 2 : 0); if (N("탓") > 0) { Set("방해", N("방해") + 1); var["방해애"] = who; } if (who == "나" && N("이김") > 0) Set("킹", 1); play_ += 28; }
#endif

    // ── 용돈 쓰기 ── 닫아 둔 가게 물건을 몇 개만 도로 엶. 뭘 사면 옆에서 한 입만 달라고 함
    readonly List<Thing> every = new List<Thing>();
    IEnumerator Yeolgi(string r)
    {
        foreach (var w in r.Split('|')) { bool got = false; foreach (var t in every) if (t && t.word.Contains(w.Trim())) { got = true; if (!kept.Contains(t)) kept.Add(t); } if (!got) Note("열 물건 없음 " + w); } if (free) boy.things = kept.ToArray(); StartCoroutine(HanipMal(scene)); StartCoroutine(Bikigi(scene)); if (!bot || skipN) yield break;
        string bw = scene == "Un" ? "솜사탕" : scene == "Mun" ? "종이 뽑기" : "컵떡볶이"; var one_ = kept.Find(t => t && t.word.Contains(bw)); if (one_) { boy.GetComponent<CharacterController>().enabled = false; boy.walk.busy = true; me.Go(one_.Mark + new Vector3(0, 0, scene == "Un" ? -.9f : .9f), null); yield return Till(me); int had = Purse.Won; yield return boy.Run(one_); Note($"사 먹음 {one_.word} {had - Purse.Won}원"); yield return new WaitForSeconds(3); }
    }
    // 방금 산 데가 장난감 파는 데인지
    bool Jangnan() { Thing n = null; float d = 9; foreach (var t in kept) { if (!t) continue; float q = Ground(t.Mark - me.transform.position).magnitude; if (q < d) { d = q; n = t; } } if (n) foreach (var w in new[] { "돗자리", "뽑기", "콩알탄", "낙하산", "로보", "요요", "태엽", "말 타기", "축구" }) if (n.word.Contains(w)) return true; return false; }
    // 물건 쓰는 동안 카메라 앞에 선 애는 내 옆으로 비켜서 구경함
    IEnumerator Bikigi(string s)
    {
        var l = new List<(Baeu b, int slot)>(); while (scene == s && me)
        {
            yield return null; bool on = free && boy.walk.busy && boy.cam.shooting && !game; if (!on) { if (l.Count > 0) { foreach (var (b, k) in l) if (b && !b.follow) { b.Look((Baeu)null); b.Follow(me, k); } l.Clear(); } continue; } if (l.Count > 0) continue;
            int n = 0; foreach (var b in All) if (b && b.follow == me) l.Add((b, n++)); if (l.Count == 0) continue; var to = boy.cam.shot.position - me.transform.position; to.y = 0; to.Normalize(); var used = new List<Vector3>();
            foreach (var (b, _) in l) { b.Halt(); b.follow = null; Vector3 best = me.transform.position - to * .8f; float bd = 1e9f; foreach (float a in new[] { 95f, -95, 125, -125, 155, -155 }) foreach (float r in new[] { .72f, .95f }) { var p = me.transform.position + Quaternion.Euler(0, a, 0) * to * r; if (!Gil.Open(p) || used.Exists(q => (q - p).sqrMagnitude < .2f)) continue; float d = (p - b.transform.position).sqrMagnitude + Mathf.Abs(Mathf.Abs(a) - 95) * .01f; if (d < bd) { bd = d; best = p; } } used.Add(best); var f = me.transform.position + to * .3f - best; b.Go(best, Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg); b.Look(me); }
        }
    }
    static bool skipN =>
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        IyTest.skip;
#else
        false;
#endif
    IEnumerator HanipMal(string s) { int had = Purse.Won, n = 0; while (scene == s && me) { yield return null; if (Purse.Won < had && n < 3) { had = Purse.Won; n++; yield return new WaitForSeconds(2.0f); if (scene != s || !me || black || !free) continue; Banter(Jangnan() ? "상가 한번만" : "상가 한입"); yield return new WaitForSeconds(2.5f); } else had = Purse.Won; } }

    // ── 놓인 물건 집기 ── 걸어가서 집어 한 번 보고 주머니에
    Transform nohin; void Mulgeon(string what, Vector3 p, float yaw) { nohin = Sopum(what); nohin.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); }
    IEnumerator Jipgi(float x, float z, float yaw)
    {
        if (!nohin) { Note("집을 것 없음"); yield break; } me.Go(new Vector3(x, Here_, z), yaw); yield return Till(me); me.Turn(yaw); var t = nohin; var p = t.position; me.Look(p); yield return new WaitForSeconds(.25f); Momjit.Nip(me, 0); var M = me.transform; Vector3 P0() => M.TransformPoint(.17f, .60f, .10f); yield return Over_(.46f, u => Son1(me, 0, Vector3.Lerp(P0(), p + Vector3.up * .006f, Ease_(u)), Ease_(Mathf.Clamp01(u * 2.2f)))); yield return Over_(.14f, u => Son1(me, 0, p + Vector3.up * .006f, 1)); if (me.act.Lack[0] > .03f) Note($"집는 손 모자람 {me.act.Lack[0]:0.000}");
        var late = new GameObject("집은 것").AddComponent<Late>(); left.Add(late.gameObject); var q0 = t.rotation; float k = 0; late.go = () => { if (!t) return; k = Mathf.MoveTowards(k, 1, Time.deltaTime * 4); var fw = (Vector3.down * .5f + M.forward * .5f).normalized; t.SetPositionAndRotation(Vector3.Lerp(p, Jip_(me, 0, p), k), Quaternion.Slerp(q0, Quaternion.LookRotation(fw, M.forward) * Quaternion.Euler(0, 90, 0), k)); }; Sfx.Play(ear, "rustle", .24f, 1.6f);
        Vector3 See() => M.TransformPoint(.035f, .80f, .23f); Vector3 Pocket() => M.TransformPoint(.135f, .50f, .055f); yield return Over_(.40f, u => { Son1(me, 0, Vector3.Lerp(p, See(), Ease_(u)), 1); me.Look(See()); }); yield return Over_(.45f, u => Son1(me, 0, See(), 1)); yield return Over_(.34f, u => Son1(me, 0, Vector3.Lerp(See(), Pocket(), Ease_(u)), 1)); Sfx.Play(ear, "rustle", .20f, 1.7f); Destroy(late.gameObject); Destroy(t.gameObject); Momjit.Nip(me, 0, false); me.Look((Baeu)null); yield return Over_(.22f, u => Son1(me, 0, Pocket(), 1 - Ease_(u)));
    }

    // ── 소독차 ── 뒤를 따라 뜀. 끝나면 온통 하얘진 채로 넘김. 다음 @밝게에서 연기가 걷힘
    IEnumerator Sodokcha()
    {
        var s = FindAnyObjectByType<Sodok>(); if (!s) { Note("소독차 없음"); yield break; } float real = Time.realtimeSinceStartup; var l = All.FindAll(b => b && b != me && b.folk && !b.big); var st = new int[l.Count]; var sp = new float[l.Count]; var near = new float[l.Count]; s.Oge(K("소독앞", 11)); for (int i = 0; i < l.Count; i++) near[i] = s.Gakka(l[i].transform.position);
        Free(); boy.things = Eopseum; eye.Toward(s.Gil(s.S + 3, 0)); ui.Keys("W A S D", "움직이기", "Shift", "뛰기"); if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; me.frozen = true; } float t = 0, chat = 1.5f, with_ = 0, sp0 = 0, mine_ = s.Gakka(me.transform.position);
        void Run_(Baeu b, ref float v, float lag, float side, float dt) { var q = b.transform; float u = s.S - lag + .35f * Mathf.Sin(Time.time * 1.1f + lag * 3); var o = s.Gil(u, side + .25f * Mathf.Sin(Time.time * .9f + lag)); if (b != me) { var e = o - me.transform.position; e.y = 0; if (e.magnitude < .62f) o += (e.sqrMagnitude > .001f ? e.normalized : Vector3.right) * (.62f - e.magnitude); } var d = o - q.position; d.y = 0; float w = Mathf.Clamp(d.magnitude * 2.2f + (d.magnitude < 1 ? s.V * .75f : 0), 0, 3.7f); v = Mathf.MoveTowards(v, w, dt * 8); if (d.magnitude > .05f) { q.position += d.normalized * Mathf.Min(v * dt, d.magnitude); q.rotation = Quaternion.RotateTowards(q.rotation, Quaternion.LookRotation(d.magnitude < .5f ? s.Gil(u + .8f, side) - s.Gil(u - .2f, side) : d), 420 * dt); } b.folk.speed = v; b.folk.dash = Mathf.Clamp01(v - 1.6f); }
        while (s.Dala && s.S < s.Out - 1.2f && t < 60)
        {
            yield return null; float dt = Time.deltaTime; t += dt; chat -= dt; for (int i = 0; i < l.Count; i++) { var b = l[i]; if (st[i] == 0) { b.Look(s.transform.position + Vector3.up); b.Look(s.Cha + Vector3.up * 1.2f); if (s.S > near[i] + .8f + i * .5f) { st[i] = 1; b.Halt(); b.frozen = true; if (b.act) b.act.Off(); b.folk.look = null; } continue; } Run_(b, ref sp[i], 3.3f + i * 1.05f, i % 2 == 0 ? .55f : -.60f, dt); }
            if (gil && s.S > mine_ + .6f) Run_(me, ref sp0, 4.4f, 0, dt); if (son && s.S > mine_ + .6f) Aim(s.Gil(s.S - 4.4f, 0)); var far = me.transform.position - s.Cha; far.y = 0; if (far.magnitude < 9 && s.S > s.In) with_ += dt; ui.Way(s.Cha + Vector3.up * 1.4f, far.magnitude > 11 ? 1 : 0); if (t > 9) ui.Keys(); if (chat < 0 && s.S > near[0]) { chat = Random.Range(2.2f, 3.4f); Banter(s.S < s.In + 4 ? "소독차 옴" : "소독차 속"); }
        }
        ui.Way(default, 0); ui.Keys(); ui.Huin(true); yield return Fade(true, .7f); foreach (var b in l) { b.frozen = false; b.folk.speed = b.folk.dash = 0; } me.frozen = false; boy.body.speed = boy.body.dash = 0; s.Geotgi(); Lock(); Set("쫓음", with_); walkT += t / 1.3f; Note($"소독차 {t:0}초, 따라간 {with_:0}초"); yield return new WaitForSeconds(.35f);
    }
}
