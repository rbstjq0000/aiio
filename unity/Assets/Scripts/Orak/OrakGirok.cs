using System.Collections;
using UnityEngine;

// 이야기에서 하는 기록 깨기. 죽으면 열을 세고, 백 원을 더 넣으면 하던 데서 점수째로 이어짐. 넣을 동전이 없으면 세는 동안 뛰어가서 바꿔 와야 함. 순위표랑 이름 넣기도 여기. 대사는 대본에 있고 여기는 라벨만 부름
public partial class Orak
{
    // ── 순위표 ──
    public (string n, int s)[] rank; [System.NonSerialized] public string named = ""; bool boardOn; int mark = -1;
    public void Rank_((string n, int s)[] r, bool on) { rank = r; boardOn = on; mark = -1; if (r != null && r.Length > 0) g.best = r[0].s; if (!mine && r != null) Show(); }
    int Place_(int s) { int i = 0; while (i < rank.Length && rank[i].s >= s) i++; return i; }
    void Put_(string n, int s) { int i = Place_(s); mark = i < rank.Length ? i : -1; if (mark < 0) return; for (int k = rank.Length - 1; k > i; k--) rank[k] = rank[k - 1]; rank[i] = (n, s); }
    void Show_(System.Action draw) { draw(); Blit(); } public Pose View => Shot; public Pose Side_ => new Pose(At(-.86f, -1.36f, 1.46f), Quaternion.LookRotation(At(.10f, -.12f, .92f) - At(-.86f, -1.36f, 1.46f)));

    // 이름 세 글자. 손잡이로 고르고 단추로 넣음. 시간이 다 되면 남은 칸은 A
    IEnumerator Ireum(Iyagi iy, string talk, System.Action<Pan.In, float> hold)
    {
        var ui = iy.ui; string n = ""; int at = 0, place = Place_(final); float left = 30.9f, held = 0, wait = .6f, bt = 0; bool run = false; var pick = "DBK"; ui.Keys("W A S D", "고르기", "Space", "넣기"); if (iy.Lab(talk)) iy.StartCoroutine(iy.Part(talk));
        while (n.Length < 3 && left > 0)
        {
            yield return null; float dt = Time.deltaTime; left -= dt; wait -= dt; held -= dt; g.t += dt; var m = Pad.Move; bool ok = wait < 0 && Pad.Click; int dx = 0, dy = 0; if (Iyagi.bot) { m = default; ok = false; if ((bt += dt) > .30f) { bt = 0; int to = Pan.Pick_.IndexOf(pick[n.Length]), ax = to % 10 - at % 10, ay = to / 10 - at / 10; if (ax != 0) dx = System.Math.Sign(ax); else if (ay != 0) dy = System.Math.Sign(ay); else ok = true; m = new Vector2(dx, -dy); } }
            else if (m.sqrMagnitude > .3f) { if (held <= 0) { held = run ? .13f : .30f; run = true; if (Mathf.Abs(m.x) > Mathf.Abs(m.y)) dx = m.x > 0 ? 1 : -1; else dy = m.y > 0 ? -1 : 1; } } else { held = 0; run = false; }
            if (dx != 0 || dy != 0) { at = (at / 10 + dy + 3) % 3 * 10 + (at % 10 + dx + 10) % 10; Sfx.Bip(speaker, 620, 640, .03f, .14f); }
            if (ok) { char c = Pan.Pick_[at]; if (c != '<') { n += c; Sfx.Bip(speaker, 880, 1320, .09f, .28f); } else if (n.Length > 0) { n = n.Substring(0, n.Length - 1); Sfx.Bip(speaker, 500, 300, .08f, .22f); } }
            hold(new Pan.In { move = m, a = ok || Pad.Hit && !Iyagi.bot }, dt); Show_(() => g.Entry(n, at, left, place, final));
        }
        ui.Keys(); named = n.PadRight(3, 'A'); Put_(named, final); Sfx.Bip(speaker, 660, 1760, .5f, .3f); for (float t = 0; t < 2.6f; t += Time.deltaTime) { g.t += Time.deltaTime; hold(default, Time.deltaTime); Show_(() => g.Board(rank, mark)); yield return null; } boardOn = true;
    }

    // ── 기록 깨기 ──
    public class Don { public int bill, pile, used; public bool record, gone; }      // bill 안 바꾼 돈, pile 바꿔서 기계에 올려 둔 백 원짜리 몇 개, used 그중 몇 개 넣었나
    static readonly string[] Sen = { "영", "일", "이", "삼", "사", "오", "육", "칠", "팔", "구", "십" }; Transform[] ssat;
    void Ssat(int n) { if (ssat == null || !ssat[0]) { ssat = new Transform[10]; for (int i = 0; i < 10; i++) { var c = ssat[i] = new GameObject("백 원").transform; c.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Goods("c100"); c.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.goodsMat; var rt = (At(1, 0, 0) - At(0, 0, 0)).normalized; c.SetPositionAndRotation(btn[2].position + rt * (.070f + (i > 4 ? .031f : 0)) + new Vector3(.001f * (i * 7 % 3 - 1), .0021f * (i % 5) + .002f, .001f * (i * 5 % 3 - 1)), Quaternion.Euler(0, i * 77, 0)); c.localScale = Vector3.one * 1.12f; } } for (int i = 0; i < 10; i++) ssat[i].gameObject.SetActive(i < n); }

    public IEnumerator Girok(Baeu me, Baeu deok, Iyagi iy, Don d)
    {
        var t = iy.boy; boy = t; var b = t.body; float face = Yaw(0, 1); var by = (PanByeol)g; var ui = iy.ui; string say = null; g.feel = s => say = s; int top = rank[0].s, coins = 0, trips = 0; float day = 0, left = 0; bool fresh = true, beat = false, away = false, ticking = false, asked = false; final = 0; bool Here() => deok && !d.gone; var ap = iy.Find("오락실") is { } aj ? aj.transform.position : new Vector3(-2.02f, 0, 2.80f); int most = Iyagi.bot && iy.var.ContainsKey("봇동전") ? (int)iy.N("봇동전") : 9;
        var chip = ui.Chip("엄마 돈 5,000원", 36, IyUi.Ink, out var word); chip.anchorMin = chip.anchorMax = chip.pivot = new Vector2(1, 1); chip.anchoredPosition = new Vector2(-34, -188); chip.gameObject.SetActive(false); void Don_() { word.text = $"<size=74%><color=#865c46>엄마 돈</color></size>  {d.bill + d.pile * 100:#,0}원"; chip.sizeDelta = new Vector2(word.preferredWidth + 62, 74); } Don_();
        var tick = ui.Chip("10", 60, IyUi.Red, out var tw); tick.anchorMin = tick.anchorMax = new Vector2(.5f, 1); tick.anchoredPosition = new Vector2(0, -84); tick.gameObject.SetActive(false);
        void Say_(string l) { if (iy.Lab(l)) iy.StartCoroutine(iy.Part(l)); }

        // 앉고 일어나기. 일어나 있는 동안은 등 뒤에서 보고 마음대로 뜀
        IEnumerator Anja(bool first)
        {
            iy.Lock(); me.Halt(); me.frozen = true; b.speed = 0; if (first) yield return t.Go(stand, face, this.by); var from = t.transform.position; var turn = t.transform.rotation; var seat = At(0, -SeatY, 0); seat.y = from.y; b.seat = SeatZ + .075f; t.cam.near = .8f; Sfx.Play(t.ear, "creak", .16f, 1.3f); yield return Over(first ? .42f : .30f, u => { t.transform.SetPositionAndRotation(Vector3.Lerp(from, seat, Ease(u)), Quaternion.Slerp(turn, Quaternion.Euler(0, face, 0), Ease(u))); b.sit = Ease(Mathf.Clamp01(u * 1.25f)); b.hop = .05f * Mathf.Sin(u * Mathf.PI); }); b.hop = 0; Iyagi.game = true; View_(false, !first); t.Look(screen.bounds.center); mine = true;
        }
        void View_(bool side, bool cut = true) { t.cam.locked = true; t.cam.shot = side ? Side_ : Shot; t.cam.shotFov = side ? 46 : 31; t.cam.shooting = t.talk.low = true; ui.low = 40; ui.aside = side ? null : me.head; if (cut) t.cam.Cut(); }
        IEnumerator Ireona() { var seat = t.transform.position; var to = stand; to.y = seat.y; b.grip[0].w = b.grip[1].w = 0; t.cam.shooting = t.talk.low = false; t.cam.locked = false; ui.low = 0; ui.aside = null; yield return Over(.24f, u => { t.transform.position = Vector3.Lerp(seat, to, Ease(u)); b.sit = 1 - Ease(u); b.lean = 7 * (1 - u); }); b.sit = b.lean = 0; t.Unlook(); me.frozen = false; Iyagi.game = false; }
        void Loose(Vector3 to) { iy.Free(); t.things = new Thing[0]; iy.eye.Toward(to); if (Iyagi.gil) { t.walk.busy = true; t.GetComponent<CharacterController>().enabled = false; me.Go(to, null, true); } }
        static float Flat(Vector3 a, Vector3 c) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(c.x, c.z));

        // 열 세기. 뛰는 동안에도 줄고, 덕배가 있으면 화면을 보고 외쳐 줌
        IEnumerator Sem()
        {
            int was = -1; while (ticking && left > 0) { yield return null; left -= Time.deltaTime / (away ? 1.80f : 1.15f); int n = Mathf.Clamp((int)left, 0, 10); if (n != was) { was = n; count = n; Sfx.Bip(speaker, 500, 480, .10f, away ? .34f : .25f); tw.text = n.ToString(); if (away && n is > 0 and < 10 && Here()) { var s = Sen[n] + "!"; ui.Tell(deok.head, s, 3, .9f); deok.Say(s, .30f); deok.Look(me); } } tick.gameObject.SetActive(ticking && away && !Here()); Show2(); }
            tick.gameObject.SetActive(false); if (left <= 0) { count = 0; Show2(); Sfx.Bip(speaker, 300, 80, .7f, .3f); fresh = true; if (away) Say_(Here() ? "늦음" : "혼자늦음"); }
        }

        // 동전 하나. 주머니 돈이 먼저, 없으면 쌓아 둔 것
        IEnumerator Neo()
        {
            ticking = false; bool own = d.pile <= 0; var gr = b.grip[0]; var slot = At(-.02f, -.30f, .47f); var pick = own ? At(-.27f, -.66f, .52f) : btn[2].position + (At(1, 0, 0) - At(0, 0, 0)).normalized * .075f + Vector3.up * .03f; var home = btn[1].position + Vector3.up * .03f; gr.ext = .06f; ui.Keys(); yield return Over(.17f, u => { gr.w = 1; gr.at = Vector3.Lerp(home, pick, Ease(u)); b.lean = 7 + 6 * u; }); if (own) Purse.Money(-price); else { d.pile--; d.used++; Ssat(d.pile); Sfx.Play(t.ear, "click", .25f, 1.6f); } Don_(); yield return Over(.20f, u => { gr.at = Vector3.Lerp(pick, slot, Ease(u)); b.lean = 13 + 5 * u; }); ticking = false; Sfx.Play(t.ear, "coin", .7f, Random.Range(.95f, 1.05f)); yield return Over(.14f, u => { gr.at = Vector3.Lerp(slot, home, Ease(u)); b.lean = 18 - 11 * u; }); coins++;
            if (!own) { chip.gameObject.SetActive(true); iy.Jeonyeok(Mathf.Clamp01(Mathf.Max((d.used - 1) / 11f, (day - 60) / 300f))); if (!d.gone && deok && (d.used >= 5 || day > 170)) { d.gone = true; Say_("덕배감"); } else Say_("엄마" + d.used); } else Say_("판" + coins);
        }

        // 죽을 때까지
        IEnumerator Panjeon()
        {
            if (fresh) { g.Play(); by.Begin(false); g.best = top; } else by.On_(); if (coins > 9) by.Help(); fresh = false; count = -1; View_(false); float tm = 0, jolt = 0, talk = 6, flash = 0; say = null; if (coins == 1) ui.Keys("W A S D", "움직이기", "Space", "쏘기", "Q", "몰아 쏘기");
            while (g.mode == Pan.Mode.Play)
            {
                yield return null; float dt = Time.deltaTime; tm += dt; day += dt; talk -= dt; flash -= dt; var i = Iyagi.bot ? g.Robot() : Read(); if (tm > 8) ui.Keys(); Hands(b, 1, i, dt); g.Step(dt, i); Show_(() => { g.Draw(); if (flash > 0) g.Flash("NEW RECORD"); });
                if (say == "아야") { jolt = 1; if (Here() && !iy.parting && talk < 3) { iy.Banter("기록 맞음", deok); talk = 5; } } say = null; if (!beat && g.score > top) { beat = true; flash = 2.6f; Sfx.Bip(speaker, 660, 1980, .6f, .34f); Say_(Here() ? "깼다" : "혼자깸"); talk = 9; }
                if (talk < 0 && tm > 3 && Here() && !iy.parting) { talk = Random.Range(6f, 10f); iy.Banter(beat ? "기록 깬뒤" : "기록 구경", deok); } jolt = Mathf.MoveTowards(jolt, 0, dt * 4); b.hop = Mathf.Sin(jolt * Mathf.PI) * .03f; b.lean = 7 + 5 * Mathf.PerlinNoise(day * .4f, 3);
            }
            final = g.score; b.hop = 0;
        }

        // 백 원짜리로 바꾸러 뛰어갔다 옴
        IEnumerator Bakkwo()
        {
            away = true; ui.Keys(); chip.gameObject.SetActive(true); yield return Ireona(); ui.Keys("W A S D", "움직이기", "Shift", "뛰기"); Loose(new Vector3(-1.10f, 0, 2.46f)); float tt = 0; while (true) { yield return null; tt += Time.deltaTime; float far = Flat(me.transform.position, ap); bool near = far < 1.42f; ui.Way(ap + Vector3.up * 1.45f, near ? 0 : 1); if (near) { t.talk.Mark(ap + Vector3.up * 1.50f, "E", "천 원 바꾸기"); if (Pad.Use || Iyagi.gil && (!me.Going || tt > 9)) break; } if (Iyagi.bot && tt > 25) { Iyagi.Note("아저씨한테 못 감"); break; } }
            ui.Way(default, 0); ui.Keys(); iy.Lock(); me.Halt(); var q = ap - me.transform.position; me.Turn(Mathf.Atan2(q.x, q.z) * Mathf.Rad2Deg); trips++; if (trips > 1) { for (int k = 1; k < 4; k++) { if (k > 1) { float w = 0; while (true) { yield return null; w += Time.deltaTime; t.talk.Mark(ap + Vector3.up * 1.50f, "E", "부르기"); if (w > .28f && Pad.Use || Iyagi.bot && w > .7f) break; } } t.talk.Hint(); Say_("부름" + k); iy.jolK -= .22f; } float w1 = 0; while (iy.parting && w1 < .8f) { w1 += Time.deltaTime; yield return null; } iy.jolTo = 0; } int get = Mathf.Min(10, d.bill / 100); d.bill -= get * 100; iy.Set("나머지", d.bill); iy.Set("바꾼돈", get * 100); var l = "바꿈" + Mathf.Min(trips, 3); if (iy.Lab(l)) yield return iy.Part(l); Sfx.Play(t.ear, "coin", .6f, .9f); iy.eye.End(); day += 4;
            iy.jolTo = trips > 0 ? 1 : 0; Loose(stand); tt = 0; while (true) { yield return null; tt += Time.deltaTime; bool near = Far(me.transform.position) < .95f; ui.Way(Mark, near ? 0 : 1); if (near) { t.talk.Mark(Mark, "E", "앉기"); if (Pad.Use || Iyagi.gil && (!me.Going || tt > 9)) break; } if (Iyagi.bot && tt > 25) { Iyagi.Note("오락기로 못 돌아옴"); break; } }
            ui.Way(default, 0); yield return Anja(false); away = false; d.pile += get; Ssat(d.pile); Don_();
        }

        // ── 차례 ──
        if (deok) deok.Go(At(.52f, -.74f, 0), face - 16); yield return Anja(true); if (deok) { deok.Look(screen.bounds.center); deok.Pin(999); } Show(); yield return Over(.3f, u => Hands(b, Ease(u), default, .02f)); if (Purse.Won < price) Purse.Money(price - Purse.Won); yield return Neo();
        while (true)
        {
            yield return Panjeon(); if (beat) break; yield return new WaitForSeconds(.5f); if (d.used >= 24 || day > 420) { Say_("문닫음"); yield return new WaitForSeconds(1.6f); break; }
            left = 10.9f; ticking = true; away = false; View_(true); count = 10; iy.StartCoroutine(Sem()); float w = 0; int act = 0; string row = "";
            if (deok && !d.gone) deok.Look(me);
            while (act == 0)
            {
                yield return null; w += Time.deltaTime; bool own = Purse.Won >= price, can = own || d.pile > 0, more = !can && d.bill >= 100, end = left <= 0; if (end) Show2(); if (!can && !asked) { asked = true; Say_("돈없음"); } var r = $"{can}{more}{end}"; if (r != row) { row = r; if (can) ui.Keys("E", end ? "백 원 넣고 처음부터" : "백 원 더 넣기", "Q", "그만하기"); else if (more) ui.Keys("E", "돈 바꿔 오기", "Q", "그만하기"); else ui.Keys("Q", "그만하기"); }
                b.lean = Mathf.MoveTowards(b.lean, 7, Time.deltaTime * 60); if (w > .4f && Pad.Use || Iyagi.bot && w > (more ? 3.5f : 1.1f) && d.used < most && (can || more)) act = can ? 1 : more ? 2 : 0; if (w > 1 && Pad.Again && !Iyagi.bot || Iyagi.bot && w > 5) act = 3;
            }
            if (act == 3) break; if (act == 2) { yield return Bakkwo(); if (left > 0) View_(true); } yield return Neo();
        }
        ticking = false; ui.Keys(); count = -1; while (iy.parting && !beat) yield return null; if (beat) { d.record = true; View_(false); yield return Ireum(iy, Here() ? "이름말" : "", (i, dt) => Hands(b, 1, i, dt)); }
        g.feel = s => { }; ui.low = 0; ui.aside = null; yield return ui.Dark(true, .45f); while (iy.parting) yield return null; Destroy(chip.gameObject); Destroy(tick.gameObject); g.Demo(); mine = false; t.cam.shooting = t.talk.low = false; b.hop = b.lean = b.sit = 0; b.grip[0].w = b.grip[1].w = 0; t.Unlook(); me.frozen = false; if (Here()) { me.Put(At(-.44f, -1.08f, 0), face + 112); deok.Put(At(.42f, -1.02f, 0), face - 112); } else me.Put(stand, face);
    }
}
