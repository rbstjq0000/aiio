using System.Collections;
using UnityEngine;

// 이야기에서 하는 오락 한 판. 0 나 혼자, 1 구경, 2 한 의자에 끼어 앉아 나는 손잡이 친구는 단추
public partial class Orak
{
    [System.NonSerialized] public int final, waves; int count = -1; public Vector3 Beside(float x, float y) { var p = At(x, y, 0); p.y = 0; return p; } public float Look_ => Yaw(0, 1);
    // 장면에서 이 기계를 하던 애를 일어나게 함. 이야기에서는 딴 데 서 있어야 해서
    public void Alone() { if (!player || player.name is not ("deok" or "hyun" or "eun" or "bora" or "dong" or "soon")) return; player.sit = player.lean = player.hop = 0; player.grip[0].w = player.grip[1].w = 0; player.look = null; player = null; if (mate && mate.name is "deok" or "hyun" or "eun" or "bora" or "dong" or "soon") mate = null; g?.Demo(); }
    void Sit2(FolkAnim b, float w, float x) { var p = At(x, -SeatY, 0); p.y = b.transform.position.y; b.transform.SetPositionAndRotation(p, Quaternion.Euler(0, Yaw(0, 1), 0)); b.seat = SeatZ + .075f; b.sit = w; }
    void Show2() { Show(); if (count < 0) return; g.Count(count); tex.SetPixels32(g.px); tex.Apply(false); }

    public IEnumerator Story(int mode, Baeu me, Baeu deok, Iyagi iy)
    {
        var t = iy.boy; boy = t; var b = t.body; float face = Yaw(0, 1); var seat = At(0, -SeatY, 0); seat.y = me.transform.position.y; var side = At(.62f, -.72f, 0); var by = g as PanByeol; final = 0; var ui = iy.ui; bool two = mode == 2; string say = null; g.feel = s => say = s;
        if (mode == 1) { yield return Deok(deok, me, iy, seat, face, side); yield break; }

        // 앉기. 둘이면 반씩 걸터앉음
        me.frozen = true; yield return t.Go(stand, face, this.by); var from = t.transform.position; float x0 = two ? -.155f : 0; var mine_ = At(x0, -SeatY, 0); mine_.y = from.y; b.seat = SeatZ + .075f; t.cam.near = .8f; Sfx.Play(t.ear, "creak", .16f, 1.3f); if (two) { deok.Go(At(.46f, -.98f, 0), face); while (deok.Going) yield return null; }
        yield return Over(.42f, u => { t.transform.position = Vector3.Lerp(from, mine_, Ease(u)); b.sit = Ease(Mathf.Clamp01(u * 1.25f)); b.hop = .05f * Mathf.Sin(u * Mathf.PI); }); b.hop = 0; if (two) { deok.frozen = true; var f2 = deok.transform.position; var to2 = At(.155f, -SeatY, 0); to2.y = f2.y; deok.folk.speed = 0; yield return Over(.40f, u => { deok.transform.SetPositionAndRotation(Vector3.Lerp(f2, to2, Ease(u)), Quaternion.Euler(0, face, 0)); deok.folk.seat = SeatZ + .075f; deok.folk.sit = Ease(Mathf.Clamp01(u * 1.25f)); }); }
        var shot = Shot; if (two) shot = new Pose(shot.position + Vector3.up * .06f, Quaternion.LookRotation(screen.bounds.center - transform.up * .045f - shot.position - Vector3.up * .06f)); t.cam.locked = true; t.cam.shot = shot; t.cam.shotFov = two ? 34 : 31; t.cam.shooting = t.talk.low = true; ui.low = 40; ui.aside = two ? null : me.head; t.Look(screen.bounds.center); if (two) { deok.Look(screen.bounds.center); deok.folk.look = b.look; deok.folk.lookRange = 9; deok.folk.lookTilt = 55; } mine = true; Show();
        yield return Over(.3f, u => { if (two) Hands2(b, deok.folk, Ease(u), default, .02f); else Hands(b, Ease(u), default, .02f); }); Purse.Money(-price); Sfx.Play(t.ear, "coin", .7f); yield return new WaitForSeconds(.4f); g.Play(); by.Begin(two); by.cap = 5; if (two) ui.Keys("W A S D", "피하기", "Space", "쏴!"); else ui.Keys("W A S D", "움직이기", "Space", "쏘기", "Q", "몰아 쏘기");
        float tm = 0, jolt = 0, chat = 7, off = 0, mash = 0, sulk = 0, bomb = -1, talk = 4; int nag = 0; float nagT = 0;
        while (g.mode == Pan.Mode.Play)
        {
            yield return null; float dt = Time.deltaTime; tm += dt; talk -= dt; var i = Iyagi.bot ? g.Robot() : Read(); if (tm > 9) ui.Keys();
            if (two)
            {
                bool yell = Iyagi.bot ? off > .6f && mash <= 0 && sulk <= 0 && Random.value < dt * 2 : Pad.Click; i.a = i.ad = i.bd = false; nagT -= dt; if (nagT < 0) nag = 0; off -= dt; mash -= dt; sulk -= dt; chat -= dt;
                if (yell && sulk <= 0) { nag++; nagT = 3; me.Say("쏴!", .22f); ui.Tell(me.head, "쏴!", 3, .55f); if (nag > 4) { sulk = 1.3f; mash = 0; off = 0; nag = 0; iy.Banter("오락 삐짐", deok); talk = 4; } else { mash = 1.5f; off = 0; if (chat < 2) chat = 3.5f; } }
                if (chat < 0 && sulk <= 0 && mash <= 0) { off = Random.Range(2.6f, 3.4f); chat = off + Random.Range(5f, 8f); iy.Banter("오락 딴소리", deok); talk = 4; }
                if (by.Full && bomb < 0) bomb = Random.Range(.3f, 1.4f); if (bomb >= 0 && (bomb -= dt) < 0) { bomb = -1; i.bd = true; if (talk < 0) { iy.Banter("오락 몰아쏘기", deok); talk = 5; } }
                i.a = sulk <= 0 && off <= 0; by.quick = mash > 0 ? .52f : 1; deok.folk.look = off > 0 || sulk > 0 ? me.head : b.look; Hands2(b, deok.folk, 1, i, dt, mash > 0);
            }
            else { Hands(b, 1, i, dt); if (talk < 0 && tm > 3) { talk = Random.Range(5f, 8f); iy.Banter("오락 구경", null); } }
            g.Step(dt, i); Show(); if (say == "아야") { jolt = 1; if (talk < 3) { iy.Banter(two ? "오락 둘이 맞음" : "오락 맞음", null); talk = 4; } } say = null; jolt = Mathf.MoveTowards(jolt, 0, dt * 4); b.hop = Mathf.Sin(jolt * Mathf.PI) * .03f; b.lean = 7 + 4 * Mathf.PerlinNoise(tm * .4f, 3); if (two) { deok.folk.hop = b.hop * .8f; deok.folk.lean = 7 + (mash > 0 ? 6 : 0); }
        }
        final = g.score; waves = by.Wave; ui.Keys(); if (two) { yield return Coin(t, me, deok, iy); count = -1; t.cam.shot = shot; t.cam.shotFov = 34; t.cam.Cut(); int s0 = Mathf.Max(300, final); final = s0; Rank_(new[] { ("AAA", s0 * 6 / 1000 * 100), ("AAA", s0 * 5 / 1000 * 100), ("AAA", s0 * 4 / 1000 * 100), ("AAA", s0 * 3 / 1000 * 100), ("AAA", s0 * 2 / 1000 * 100) }, false); deok.folk.look = b.look; yield return Ireum(iy, "이름말", (i, dt) => Hands2(b, deok.folk, 1, i, dt)); if (iy.Lab("이름넣음")) yield return iy.Part("이름넣음"); } else yield return new WaitForSeconds(1.5f);
        g.feel = s => { }; count = -1; ui.low = 0; ui.aside = null; yield return ui.Dark(true, .45f); while (iy.parting) yield return null; g.Demo(); mine = false; t.cam.shooting = t.talk.low = false; b.hop = b.lean = b.sit = 0; b.grip[0].w = b.grip[1].w = 0; t.Unlook(); if (two) { deok.folk.sit = deok.folk.lean = deok.folk.hop = 0; deok.folk.grip[0].w = deok.folk.grip[1].w = 0; deok.frozen = false; deok.folk.look = null; } me.frozen = false; me.Put(stand, face);
    }
    // 왼손은 내 손잡이, 단추는 덕배 오른손
    void Hands2(FolkAnim b, FolkAnim d, float w, Pan.In i, float dt, bool quick = false)
    {
        lean = Mathf.Lerp(lean, i.move.x, 1 - Mathf.Exp(-22 * dt)); push = Mathf.Lerp(push, i.move.y, 1 - Mathf.Exp(-22 * dt)); float hit = i.a ? .5f + .5f * Mathf.Sin(Time.time * (quick ? 62 : 30)) : 0; press = Mathf.MoveTowards(press, hit, dt * 26); if (i.bd) press2 = 1; press2 = Mathf.MoveTowards(press2, 0, dt * 7); stick.localRotation = Quaternion.Euler(-16 * push, 0, 16 * lean);
        for (int k = 0; k < btn.Length; k++) btn[k].localPosition = btn0[k] - Vector3.up * .007f * (k == 1 ? press : k == 2 ? press2 : 0); var l = b.grip[1]; l.w = w; l.spread = 1; l.ext = .055f; l.at = stick.position + stick.up * .082f; var r = d.grip[0]; r.w = w; r.spread = 1; r.ext = .085f; r.at = Vector3.Lerp(btn[1].position, btn[2].position, press2) + Vector3.up * (.024f * (1 - Mathf.Max(press, press2)) + .006f);
    }

    // 덕배가 하는 걸 구경. 몇 초 못 버팀
    IEnumerator Deok(Baeu deok, Baeu me, Iyagi iy, Vector3 seat, float face, Vector3 side)
    {
        var t = iy.boy; var by = (PanByeol)g; var ui = iy.ui; t.cam.locked = true; t.cam.shot = Shot; t.cam.shotFov = 31; t.cam.shooting = t.talk.low = true; ui.low = 40; ui.aside = deok.head; deok.frozen = true; mine = true; var f = deok.folk; me.Put(At(-.74f, -.86f, 0), face - 18); f.speed = 0; var p = At(0, -SeatY, 0); p.y = deok.transform.position.y; Sit(f, 1); t.cam.Cut(); t.Look(screen.bounds.center); f.look = t.body.look; f.lookRange = 9; f.lookTilt = 55; Hands(f, 1, default, .02f); Show(); yield return null; yield return ui.Dark(false, .3f); Purse.Money(0); Sfx.Play(t.ear, "coin", .7f); iy.Banter("덕배 오락 시작", deok); yield return new WaitForSeconds(.5f); g.Play(); by.Begin(false); by.lives_ = 0; float tm = 0; bool cry = false; string say = null; g.feel = s => say = s;
        while (g.mode == Pan.Mode.Play && tm < 16)
        {
            yield return null; float dt = Time.deltaTime; tm += dt; var i = g.Robot(); if (tm > 3.2f) { i.move = new Vector2(Mathf.Sin(tm * 7), Mathf.Cos(tm * 5) * .6f); } if (tm > 7.2f && !by.Dying) by.Hit(); g.Step(dt, i); Hands(f, 1, i, dt); Show(); if (say == "아야" && !cry) { cry = true; iy.Banter("덕배 오락 죽음", deok); } say = null; f.lean = 7 + 6 * Mathf.PerlinNoise(tm, 4); f.hop = cry ? 0 : .008f * Mathf.Abs(Mathf.Sin(tm * 6));
        }
        yield return new WaitForSeconds(1.0f); g.feel = s => { }; ui.low = 0; ui.aside = null; yield return ui.Dark(true, .3f); mine = false; g.Demo(); t.cam.shooting = t.talk.low = false; f.sit = f.lean = f.hop = 0; f.grip[0].w = f.grip[1].w = 0; f.look = null; t.Unlook(); deok.frozen = false; deok.Put(At(.34f, -1.02f, 0), face + 200); me.Put(At(-.52f, -1.10f, 0), face + 150);
    }

    // 이어 하려면 백 원. 열 셀 동안 여기저기 뒤짐. 나오는 건 십 원짜리뿐이고 기계가 도로 뱉음
    IEnumerator Coin(Toucher t, Baeu me, Baeu deok, Iyagi iy)
    {
        var ui = iy.ui; float left = 10.9f, busy = 0; int was = -1, tries = 0; var done = new bool[3]; t.cam.shot = new Pose(At(-.86f, -1.36f, 1.46f), Quaternion.LookRotation(At(.10f, -.12f, .92f) - At(-.86f, -1.36f, 1.46f))); t.cam.shotFov = 46; t.cam.Cut(); iy.Banter("이어하기", deok); var b = me.folk; string[] what = { "이어하기 주머니", "이어하기 구멍", "이어하기 바닥" }; var spot = new[] { At(-.27f, -.66f, .52f), At(-.02f, -.30f, .47f), At(-.40f, -.40f, .06f) }; int now = -1;
        void Row() { var l = new System.Collections.Generic.List<string>(); string[] n = { "주머니", "동전 나오는 데", "의자 밑" }; for (int i = 0; i < 3; i++) if (!done[i]) { l.Add((i + 1).ToString()); l.Add(n[i]); } ui.Keys(l.ToArray()); } Row();
        while (left > 0)
        {
            yield return null; float dt = Time.deltaTime; left -= dt * (tries >= 3 && busy <= 0 ? 3 : 1); int n = Mathf.Clamp((int)left, 0, 10); if (n != was) { was = n; count = n; Sfx.Bip(speaker, 500, 480, .10f, .25f); } Show2(); int key = -1; var kb = Pad.Kb; if (kb != null) for (int i = 0; i < 3; i++) if (kb[UnityEngine.InputSystem.Key.Digit1 + i].wasPressedThisFrame) key = i; if (Iyagi.bot && busy <= 0 && tries < 3) key = tries;
            if (key >= 0 && busy <= 0 && !done[key] && left > .5f) { done[key] = true; tries++; now = key; busy = 2.1f; Row(); Sfx.Play(t.ear, key == 1 ? "clack" : "rustle", .35f, 1.2f); }
            var gr = b.grip[0]; if (busy > 0) { busy -= dt; float k = Mathf.Clamp01((2.1f - busy) * 4) * Mathf.Clamp01(busy * 3); gr.w = k; gr.ext = .06f; gr.at = spot[now] + new Vector3(Mathf.Sin(Time.time * 17) * .02f, Mathf.Sin(Time.time * 13) * .015f, 0); b.lean = 7 + (now == 2 ? 42 : now == 1 ? 16 : 4) * k; if (busy < 1.15f && busy + dt >= 1.15f) { iy.Banter(what[now], me); if (now == 1) Sfx.Play(t.ear, "coin", .35f, 1.5f); } } else { gr.w = Mathf.MoveTowards(gr.w, 0, dt * 4); b.lean = Mathf.MoveTowards(b.lean, 7, dt * 60); }
            deok.folk.look = left < 4 ? screen.transform : me.head; deok.folk.lookRange = 9;
        }
        count = 0; Show2(); Sfx.Bip(speaker, 300, 80, .7f, .3f); ui.Keys(); b.grip[0].w = 0; yield return new WaitForSeconds(1.0f);
    }
}
