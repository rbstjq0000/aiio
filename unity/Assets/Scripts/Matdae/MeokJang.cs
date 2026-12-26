using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 낙하산 병정이랑 무지개 용수철. 문방구 앞 상자에서 사서 주머니에서 꺼내 놂. 용수철을 계단에 내려보내는 건 ChDan의 Gyedan
public partial class Meok
{
    static readonly string[] Se = { "", "하나", "둘", "셋", "넷", "다섯", "여섯", "일곱", "여덟", "아홉", "열", "열하나", "열둘" }; bool eyed; static bool dared;
    static AudioClip Flap => Clip("낙하산 펴짐", .30f, (x, r) => Nz(r) * (Mathf.Exp(-x * 30) * .7f + Mathf.Exp(-x * 9) * .16f * (1 + Mathf.Sin(x * 190))));
    static AudioClip Wrap => Clip("실 감기", .11f, (x, r) => Nz(r) * Mathf.Sin(Mathf.Clamp01(x / .11f) * Mathf.PI) * .22f * (.6f + .4f * Mathf.Sin(x * 420)));

    // 하늘로 던진 것이랑 내가 한 화면에 들어오게. 뒤에서 올려다봄
    float eyeYaw; Quaternion eyeRot; void Eye(Vector3 p, bool cut = false)
    {
        var T = t.transform; var head = T.position + Vector3.up; var f = Quaternion.Euler(0, eyeYaw, 0) * Vector3.forward; var c = head - f * 2.35f + Vector3.up * .22f; if (Physics.Linecast(head, c, out var h, ~(1 << 2), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>()) c = h.point + (head - c).normalized * .18f;
        var a = (p - c).normalized; var q = (T.position + Vector3.up * .35f - c).normalized; var r = Quaternion.LookRotation(a + q); eyeRot = cut || !eyed ? r : Quaternion.Slerp(eyeRot, r, 1 - Mathf.Exp(-9 * dt)); float fov = Mathf.Clamp(Vector3.Angle(a, q) + 20, 42, 84); t.cam.shot = new Pose(c, eyeRot); t.cam.shotFov = eyed ? Mathf.Lerp(t.cam.shotFov, fov, 1 - Mathf.Exp(-8 * dt)) : fov; t.cam.shooting = true; t.talk.low = true; eyed = true; gaze = p;
    }
    void Uneye() { if (!eyed) return; eyed = false; gaze = null; t.cam.shooting = false; t.talk.low = false; }

    // ── 낙하산 병정 ── 실을 감아서 위로 던짐. 덜 감으면 올라가다 펴지고, 너무 감으면 땅에 닿을 때까지 안 펴짐. 펴지면 바람에 밀리는 걸 쫓아가서 받음
    IEnumerator Nakha()
    {
        step = "낙하산"; t.cam.snug = 1.95f; var root = Prop(null, null); root.localScale = Vector3.one; root.name = "낙하산 병정"; var man = Old("sold", root); man.localScale = Vector3.one * 2.2f; var can = Old("chute", root); var line = new LineRenderer[6]; for (int i = 0; i < 6; i++) { var l = Prop(null, null, root).gameObject.AddComponent<LineRenderer>(); l.sharedMaterial = St.Plain(new Color32(240, 238, 228, 255), .2f); l.widthMultiplier = .0022f; l.positionCount = 2; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; line[i] = l; }
        var band = new Transform[8]; for (int i = 0; i < 8; i++) { band[i] = Prop(St.Rod, St.Plain(new Color32(244, 242, 232, 255), .2f), root); band[i].localRotation = Quaternion.Euler(8 * (i % 3 - 1), i * 40, 7 * (i % 2 * 2 - 1)); band[i].localPosition = Vector3.up * (.030f + .0078f * i); }
        float lift = 1, wide_ = .35f, flat = 0, wind = 0, best_ = robot ? 0 : PlayerPrefs.GetFloat("추억낙하산", 0); int got = 0, throws = 0; var veil = Prop(St.Rod, null); veil.SetParent(null); var vm = new Material(St.filmMat); vm.SetColor("_BaseColor", new Color(.05f, .05f, .08f, .34f)); if (vm.HasProperty("_Smoothness")) vm.SetFloat("_Smoothness", 0); veil.GetComponent<MeshRenderer>().sharedMaterial = vm; veil.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; veil.localScale = Vector3.zero;
        void Look() { can.localPosition = Vector3.Lerp(new Vector3(0, Mathf.Lerp(.020f, .285f, lift), 0), new Vector3(.25f, .010f, .03f), flat); can.localScale = Vector3.Lerp(new Vector3(Mathf.Lerp(.60f, 3.1f, wide_), Mathf.Lerp(1.4f, 3.1f, Mathf.Max(wide_, lift * .8f)), Mathf.Lerp(.60f, 3.1f, wide_)), new Vector3(3.0f, .8f, 2.7f), flat); for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3; line[i].enabled = lift > .06f || flat > .1f; line[i].SetPosition(0, can.TransformPoint(new Vector3(Mathf.Cos(a) * .071f, 0, Mathf.Sin(a) * .071f))); line[i].SetPosition(1, root.TransformPoint(new Vector3(0, .090f, 0))); } for (int i = 0; i < 8; i++) { float k = Mathf.Clamp01(wind - i); band[i].localScale = new Vector3(.104f, .0017f, .104f) * k; } }
        Vector3 Top() => Loc(can.TransformPoint(new Vector3(0, .040f, 0))); var rest = new Vector3(.030f, .665f, .205f); Vector3 Man() => root.localPosition + new Vector3(.022f, .016f, -.014f); used = true; root.gameObject.SetActive(true);
        if (!t.cam.still) facing = t.cam.yaw + 180 - 38; Snd("rustle", .3f, 1.3f); yield return For(.42f, u => { float e = E(u); Set(root, Vector3.Lerp(Hip, rest, e), Quaternion.Euler(0, 160, 0)); root.localScale = Vector3.one * Mathf.Clamp01(u * 4); lift = e; Turn(); Look(); R(Man()); L(Vector3.Lerp(new Vector3(-.12f, .72f, .22f), Top(), e)); }); if (!dared && him && Near(6) && !robot) { dared = true; His("난 저번에 일곱까지 셌어.", "그거 높이 던져야 돼."); }
        while (true)
        {
            // 감기
            step = "감기"; wind = 0; flat = 0; float x = 0, turn_ = 0; bool fold = false, put = false; t.cam.near = 1; t.talk.Hint("왼쪽 단추 누르기", "실 감기", "G", "넣기"); int plan = robot ? new[] { 4, 9, 1, 5 }[throws % 4] : 0;
            while (true)
            {
                x += dt; Turn(); bool hold = robot ? wind < plan - .02f && x > .5f : Pad.Hit && x > .15f; if (hold && !fold) { fold = true; Snd("rustle", .35f, 1.1f); yield return For(.34f, u => { float e = E(u); lift = 1 - e; wide_ = .35f * (1 - e); Look(); Turn(); R(Man()); L(root.localPosition + new Vector3(-.040f, Mathf.Lerp(.36f, .065f, e), 0)); }); lift = wide_ = 0; continue; }
                if (hold && wind < 8.99f) { int w0 = (int)wind; wind += dt * 4.2f; turn_ += dt * 4.2f; if ((int)wind != w0) Snd(Wrap, .55f, 1 + .05f * w0); if (wind > 8.9f) { wind = 8.99f; } }
                float a = turn_ * 6.2832f; root.localPosition = Vector3.Lerp(root.localPosition, fold ? new Vector3(.0f, .77f, .235f) : rest, dt * 10); Look(); if (fold) { L(root.localPosition + new Vector3(-.036f, .014f, -.012f)); R(root.localPosition + new Vector3(.036f + .032f * Mathf.Cos(a), .066f, .034f * Mathf.Sin(a))); } else { R(Man()); L(Top()); }
                if (robot ? throws > 3 : Pad.Bag) { put = true; break; } if (fold && !hold && wind > .3f) break; yield return null;
            }
            if (put) break;
            // 던지기. 마우스를 위로 휙 올린 빠르기가 그대로 높이
            step = "던지기"; t.walk.busy = true; b.speed = 0; throws++; if (!t.cam.still) facing = t.cam.yaw; eyeYaw = facing; want[1] = 0; t.talk.Hint("마우스", "위로 휙 던지기", "왼쪽 단추 누르기", "더 감기"); float h = 0, vh = 0, vx = 0, v0 = 0; x = 0; float rv = Rn(6.4f, 8.8f); var low = new Vector3(.185f, .60f, .03f); var high = new Vector3(.12f, 1.155f, .12f); var from = root.localPosition; bool more = false;
            while (true)
            {
                x += dt; Turn(); Eye(W(new Vector3(0, 1.5f, 0))); var d = Pad.Stroke(); if (robot) d = x > .7f ? new Vector2(0, rv * dt * .1f) : Vector2.zero; else if (Pad.Move.y > .5f && x > .35f) d = new Vector2(0, 5.4f * dt * .1f); float h1 = Mathf.Clamp01(h + d.y * 10); vh = Mathf.Lerp(vh, (h1 - h) / Mathf.Max(dt, .002f), 1 - Mathf.Exp(-32 * dt)); vx = Mathf.Lerp(vx, d.x / Mathf.Max(dt, .002f), 1 - Mathf.Exp(-20 * dt)); h = h1; float e = Mathf.Min(1, x * 4); var at = Vector3.Lerp(low, high, h) + new Vector3(0, 0, .13f * Mathf.Sin(h * Mathf.PI)); root.localPosition = Vector3.Lerp(from, at, e) + Vector3.up * .01f; root.localRotation = Quaternion.Euler(0, 160, 0); Look(); R(Man()); b.crouch = Mathf.Lerp(b.crouch, .34f * (1 - h), dt * 12); b.lean = Mathf.Lerp(b.lean, 10 * (1 - h) - 8 * h, dt * 12);
                if (h > .80f && vh > 1.5f && x > .3f) { v0 = Mathf.Lerp(3.3f, 8.9f, Mathf.InverseLerp(1.5f, 9f, vh)); break; } if (!robot && x > .3f && h < .3f && Pad.Hit) { more = true; break; } yield return null;
            }
            if (more) { while (Pad.Hit) { int w0 = (int)wind; wind = Mathf.Min(8.99f, wind + dt * 4.2f); turn_ += dt * 4.2f; if ((int)wind != w0) Snd(Wrap, .55f, 1 + .05f * w0); float a = turn_ * 6.2832f; root.localPosition = Vector3.Lerp(root.localPosition, new Vector3(0, .77f, .235f), dt * 14); Look(); L(root.localPosition + new Vector3(-.036f, .014f, -.012f)); R(root.localPosition + new Vector3(.036f + .032f * Mathf.Cos(a), .066f, .034f * Mathf.Sin(a))); yield return null; } }
            if (more) { want[1] = 0; from = root.localPosition; h = vh = 0; x = 0; while (true) { x += dt; Eye(W(new Vector3(0, 1.5f, 0))); var d = Pad.Stroke(); float h1 = Mathf.Clamp01(h + d.y * 10); vh = Mathf.Lerp(vh, (h1 - h) / Mathf.Max(dt, .002f), 1 - Mathf.Exp(-32 * dt)); vx = Mathf.Lerp(vx, d.x / Mathf.Max(dt, .002f), 1 - Mathf.Exp(-20 * dt)); h = h1; var at = Vector3.Lerp(low, high, h) + new Vector3(0, 0, .13f * Mathf.Sin(h * Mathf.PI)); root.localPosition = Vector3.Lerp(from, at, Mathf.Min(1, x * 4)); Look(); R(Man()); b.crouch = Mathf.Lerp(b.crouch, .34f * (1 - h), dt * 12); if (h > .80f && vh > 1.5f && x > .3f) { v0 = Mathf.Lerp(3.3f, 8.9f, Mathf.InverseLerp(1.5f, 9f, vh)); break; } yield return null; } }
            // 날아감
            step = "날림"; bool bump = false; Snd("whoosh", .35f + v0 * .04f, .8f + v0 * .05f); root.SetParent(null, true); var p = root.position; var fw = Quaternion.Euler(0, eyeYaw, 0); var v = Vector3.up * v0 + fw * new Vector3(Mathf.Clamp(vx * 1.2f, -.8f, .8f), 0, .55f); bool room = Physics.Raycast(p, Vector3.up, 6, ~(1 << 2), QueryTriggerInteraction.Ignore) && Physics.Raycast(p + fw * Vector3.right, Vector3.up, 6, ~(1 << 2), QueryTriggerInteraction.Ignore); var wd = room ? Vector3.zero : Quaternion.Euler(0, Rn(0, 360), 0) * Vector3.forward * Rn(.25f, .85f); int n = Mathf.FloorToInt(wind + .3f); float un = (.10f + .165f * n) * Rn(.9f, 1.12f), tt = 0, spin = Rn(-1f, 1f), stuck = -1, floor = t.transform.position.y; bool dud = n > 5 && Random.value < (n - 5) * .13f, opened = false, early = false, caught = false, down = false; int sec = 0; Free(); t.talk.Hint("WASD", "밑으로 가서 받기"); b.lean = 0; float wind0 = wind; used = false;
            while (true)
            {
                tt += dt; h = Mathf.MoveTowards(h, 0, dt * 3); b.crouch = Mathf.MoveTowards(b.crouch, 0, dt * 2); if (!opened) wind = wind0 * Mathf.Clamp01(1 - tt / un * (dud ? .5f : 1)); if (!opened && !dud && tt > un) { opened = true; wind = 0; early = v.y > 2.6f; Snd(Flap, p, .8f, 1.1f); }
                if (opened) { lift = Mathf.MoveTowards(lift, 1, dt * 7); wide_ = Mathf.MoveTowards(wide_, 1, dt * 3.8f); } float o = wide_; v.y -= 9.8f * (1 - o) * dt; v = new Vector3(Mathf.Lerp(v.x, wd.x, 1 - Mathf.Exp(-1.5f * o * dt)), Mathf.Lerp(v.y, -.92f, 1 - Mathf.Exp(-6 * o * dt)), Mathf.Lerp(v.z, wd.z, 1 - Mathf.Exp(-1.5f * o * dt))); if (stuck >= 0) { stuck += dt; v = Vector3.zero; if (stuck > 1.5f) { var g = t.transform.position - p; g.y = 0; v = g.normalized * .9f; } }
                var s = v * dt; if (s.sqrMagnitude > 0 && Physics.Raycast(p, s, out var hit, s.magnitude + .03f, ~(1 << 2), QueryTriggerInteraction.Ignore) && hit.collider.transform != t.transform)
                {
                    var who = hit.collider.GetComponentInParent<Acting>(); if (who && who != me) { if (v.y < 0) { Tell(who, "어, 뭐야.", "아야."); who.Kick(6, -30); } v = Vector3.Reflect(v, hit.normal) * .3f; v.y = Mathf.Min(v.y, 0); s = Vector3.zero; p += hit.normal * .05f; }
                    else if (hit.normal.y > .5f) { if (hit.point.y > floor + 1.5f && stuck < 0) { stuck = 0; Say("어, 걸렸다.", "아 저기 걸렸네."); p = hit.point + Vector3.up * .02f; s = Vector3.zero; } else if (stuck < 0) { p = hit.point; down = true; } }
                    else { if (hit.normal.y < -.5f && v.y > 1) { Snd("tok", .5f, 1.3f); bump = true; Say("천장에 박았다.", "아, 부딪혔어."); } v = Vector3.Reflect(v, hit.normal) * .25f; s = Vector3.zero; }
                }
                if (stuck > 1.5f && !Physics.Raycast(p + Vector3.up * .05f, Vector3.down, .3f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { stuck = -1; v = new Vector3(v.x, -.5f, v.z); } if (down) break; p += s; float sw = 11 * o * Mathf.Sin(tt * 2.9f); root.SetPositionAndRotation(p, opened ? Quaternion.Euler(sw, tt * 60 * spin, sw * .6f * spin) : Quaternion.Euler(tt * 700, 30, tt * 260)); Look(); Eye(p + Vector3.up * .15f * lift);
                if ((int)tt > sec && stuck < 0) { sec = (int)tt; if (sec < Se.Length) t.Me(Se[sec] + "."); }
                if (Physics.Raycast(p, Vector3.down, out var gr, 14, ~(1 << 2), QueryTriggerInteraction.Ignore)) { float k = Mathf.InverseLerp(9, .5f, gr.distance); veil.SetPositionAndRotation(gr.point + Vector3.up * .008f, Quaternion.identity); veil.localScale = new Vector3(.44f, .0004f, .44f) * (.55f + .45f * k); }
                // 밑에 서 있으면 두 손을 내밈
                var q = p + Vector3.up * .02f - t.transform.position; float side_ = new Vector2(q.x, q.z).magnitude; if (robot && tt > un + .5f && opened && throws % 3 != 0) { var g = new Vector3(q.x, 0, q.z); t.transform.position += Vector3.ClampMagnitude(g, 2.4f * dt); if (g.magnitude > .1f) t.transform.rotation = Quaternion.LookRotation(g); b.speed = g.magnitude > .06f ? 2.4f : 0; }
                if (opened && v.y < 0 && side_ < 1.1f && q.y < 2.4f) { var l0 = Loc(p); Vector3 Arm(float sx) { var sh = new Vector3(sx * .112f, .872f, 0); return sh + Vector3.ClampMagnitude(l0 + new Vector3(sx * .035f, 0, 0) - sh, .29f); } R(Arm(1)); L(Arm(-1)); if (q.y < 1.22f && q.y > .45f && side_ < .40f) { caught = true; break; } } else { want[1] = 0; if (tt > .12f) want[0] = 0; }
                if (tt > 25) { down = true; break; } yield return null;
            }
            veil.localScale = Vector3.zero; b.speed = 0; float air = tt; last = $"낙하산 {n}번 감고 {v0:0.0}m/s, {air:0.0}초{(caught ? " 받음" : "")}{(dud ? " 안 펴짐" : early ? " 올라가다 펴짐" : "")}, 받은 것 {got + (caught ? 1 : 0)}"; bool rec = air > best_ + .15f && opened; if (rec) { if (best_ > 0 && !robot) PlayerPrefs.SetFloat("추억낙하산", air); else if (!robot) PlayerPrefs.SetFloat("추억낙하산", air); best_ = air; }
            if (caught)
            {
                step = "받음"; got++; t.walk.busy = true; Snd("tok", .5f, 1.5f); Snd("rustle", .4f, 1.2f); root.SetParent(t.transform, true); var a0 = root.localPosition; var q0 = root.localRotation; Smile(1.4f); Say(sec > 6 && rec ? Se[Mathf.Min(sec, 12)] + "까지 셌다!" : got == 1 ? "받았다!" : got == 2 ? "또 받았다!" : "나 잘 받지."); if (him && Near(7) && Random.value < .6f) t.StartCoroutine(Late(1.2f, Say_(him, sec > 6 ? "아, 나보다 오래 떴네." : "오.", "나도 던져 볼래."))); if (!t.cam.still) facing = t.cam.yaw + 180 - 38; yield return For(.55f, u => { float e = E(u); if (u > .3f) Uneye(); Turn(); Set(root, Vector3.Lerp(a0, rest, e), Quaternion.Slerp(q0, Quaternion.Euler(0, 160, 0), e)); wide_ = Mathf.Lerp(1, .35f, e); lift = 1; Look(); R(Man()); L(Top()); }); continue;
            }
            // 땅에 떨어짐
            step = "떨어짐"; Snd("tok", dud ? .6f : .3f, dud ? 1.1f : 1.6f); var fr = Quaternion.Euler(dud ? 86 : 0, root.eulerAngles.y, 0); var r0 = root.rotation; float l1 = lift, w1 = wide_; yield return For(.30f, u => { root.SetPositionAndRotation(p + Vector3.up * (dud ? .012f + .05f * Mathf.Sin(u * 3.1f) : 0), Quaternion.Slerp(r0, fr, u)); if (!dud && opened) { flat = E(u); lift = 1; } Look(); Eye(p); }); if (bump) { } else if (dud) Say("안 펴졌다.", "아, 엉켰네."); else if (!opened) Say("너무 감았나.", "안 펴지고 떨어졌어."); else if (early) Say("벌써 펴졌네.", "더 감을걸."); else if (rec && sec > 3) Say(Se[Mathf.Min(sec, 12)] + "까지 셌다!"); else Say("아, 놓쳤다.", "저쪽으로 날아갔네.");
            t.talk.Hint("E", "줍기", "G", "주워 넣기"); x = 0; bool end = false; while (true) { x += dt; Eye(p + Vector3.up * .3f); if (robot ? x > .9f : Pad.Use || Pad.Click || Pad.Bag) { end = !robot && !Pad.Use && !Pad.Click; break; } if ((p - t.transform.position).magnitude > 12) { end = true; break; } yield return null; }
            t.walk.busy = true; if (!t.cam.still) { var d = p - t.transform.position; d.y = 0; if (d.magnitude < .05f) d = t.transform.forward; yield return To_(p - d.normalized * .36f, Quaternion.LookRotation(d).eulerAngles.y); t.walk.busy = true; } me.Go(Acting.Pick); for (float u = 0; u < .42f; u += dt) { me.reach = Vector3.Lerp(me.Palm, p + Vector3.up * .05f, u / .42f); me.reachW = u / .42f; yield return null; } me.Off(); Snd("rustle", .3f, 1.3f); root.SetParent(t.transform, true); Uneye(); { var a = root.localPosition; var q = root.localRotation; float f0 = flat; if (!t.cam.still) facing = t.cam.yaw + 180 - 38; yield return For(.45f, u => { float e = E(u); Turn(); flat = f0 * (1 - e); lift = Mathf.Lerp(l1, 1, e); wide_ = Mathf.Lerp(w1, .35f, e); wind *= 1 - e; Set(root, Vector3.Lerp(a, rest, e), Quaternion.Slerp(q, Quaternion.Euler(0, 160, 0), e)); Look(); R(Man()); if (u > .4f) L(Top()); }); } if (end) break;
        }
        // 접어서 넣기
        t.talk.Hint(); Uneye(); Drop(veil); { var a = root.localPosition; float l = lift, w_ = wide_; want[1] = 0; yield return For(.4f, u => { float e = E(u); lift = l * (1 - e); wide_ = w_ * (1 - e); Set(root, Vector3.Lerp(a, Hip, e), root.localRotation); root.localScale = Vector3.one * (1 - Mathf.Clamp01(u * 4 - 3)); Look(); R(Man()); }); } Drop(root); yield return new WaitForSeconds(.3f);
    }

    // ── 무지개 용수철 ── 한 손을 들면 고리가 낮은 손으로 촤르르 넘어감. 너무 확확 흔들면 엉킴
    IEnumerator Yong()
    {
        step = "용수철"; t.cam.snug = 1.95f; if (!t.cam.still) facing = t.cam.yaw + 180 - 24; var y = new Yongsu(t.transform, 1.2f); made.Add(y.go); float tilt = 0, f = 1, x = 0, open = 0, wide_ = 0, risk = 0, gap = 9, snd = 0, best_ = robot ? 0 : PlayerPrefs.GetFloat("추억용수철", 0); int side = 1, run = 0, all = 0, top = 0; bool tangled = false; const int N = Yongsu.N;
        Vector3 Pa(int s) => new Vector3(s * Mathf.Lerp(.030f, Mathf.Lerp(.112f, .235f, wide_), open), .735f + .085f * s * tilt * open + .05f * wide_, .245f - .05f * wide_);
        void Show(float bend) { float c = Mathf.Lerp(2, Mathf.Lerp(11, 20, wide_), open), k = N - 3 - c; var a = Pa(-1) + Vector3.up * .030f; var e = Pa(1) + Vector3.up * .030f; float g = .30f * open; y.Pose(a, new Vector3(g, 1, 0).normalized, 1.5f + k * (1 - f), e, new Vector3(-g, 1, 0).normalized, 1.5f + k * f, Vector3.forward, .035f + .42f * (e - a).magnitude + bend, false); R(Pa(1)); L(Pa(-1)); }
        Snd("tagak", .25f, 1.6f); yield return For(.40f, u => { float e = E(u); open = 0; f = 1; Turn(); y.go.transform.localPosition = Vector3.Lerp(new Vector3(.12f, -.12f, -.14f), Vector3.zero, e); y.go.transform.localScale = Vector3.one * Mathf.Clamp01(u * 4); Show(0); R(Pa(1) + y.go.transform.localPosition); if (u < .5f) want[1] = 0; }); y.go.transform.localPosition = Vector3.zero; yield return For(.30f, u => { open = E(u); Show(0); Turn(); }); Free(); t.talk.Hint("마우스", "위아래로 넘기기", "오른쪽 단추 누르기", "쭉 늘리기", "G", "넣기");
        while (true)
        {
            x += dt; gap += dt; t.cam.near = b.speed > .3f ? 0 : 1; var d = Pad.Stroke(); if (robot) { float w = x > 7 && x < 8.4f ? 30 : 5.2f; float to = Mathf.Sin(x * w); d = new Vector2(tangled ? .030f * Mathf.Sin(x * 24) : 0, (to - tilt) * .1f); } bool pull = robot ? x > 4 && x < 6 : Pad.Dash && !(b.speed > .3f);
            if (tangled) { float s0 = y.tangle; if (Mathf.Abs(d.x) > .010f && Mathf.Sign(d.x) != side) { side = d.x > 0 ? 1 : -1; y.tangle -= .13f; Snd("tagak", .3f, Rn(1.3f, 1.8f)); } tilt = Mathf.Lerp(tilt, 0, dt * 6); f = Mathf.Lerp(f, .5f, dt * 4); Show(.012f * Mathf.Sin(x * 30) * Mathf.Min(1, Mathf.Abs(d.x) * 60)); if (y.tangle <= .02f) { y.tangle = 0; tangled = false; risk = 0; Say("풀렸다.", "휴."); t.talk.Hint("마우스", "위아래로 넘기기", "오른쪽 단추 누르기", "쭉 늘리기", "G", "넣기"); step = "용수철"; } if (robot ? x > 14 : Pad.Bag) break; yield return null; continue; }
            float t0 = tilt; tilt = Mathf.Clamp(tilt + d.y * 10, -1, 1); float vt = Mathf.Abs(tilt - t0) / Mathf.Max(dt, .003f); wide_ = Mathf.MoveTowards(wide_, pull ? 1 : 0, dt * 3.5f); float df = -tilt * (3.1f + 1.2f * wide_) * dt; float f0 = f; f = Mathf.Clamp01(f + df); float fl = Mathf.Abs(f - f0) / Mathf.Max(dt, .003f); snd = Mathf.Lerp(snd, fl, 1 - Mathf.Exp(-18 * dt)); Rattle(Mathf.Clamp01(snd * .22f), .85f + .10f * snd); Show(Mathf.Min(.05f, fl * .010f) + .004f * Mathf.Sin(x * 21) * snd * .3f);
            int at = f > .96f ? 1 : f < .04f ? -1 : 0; if (at != 0 && at != side) { side = at; if (gap > 1.5f) run = 0; gap = 0; run++; all++; Snd("tagak", .30f, at > 0 ? 1.5f : 1.35f); if (run == 1 && all == 1) Say("촤르르르."); if (run == 10) { Say("열 번!"); Smile(); } else if (run == 20) Say("스무 번!"); else if (run == 30) Say("서른 번!"); else if (run == 50) Say("오십 번! 팔 아파."); if (run > top) top = run; }
            risk = Mathf.Max(0, risk + (vt > 11 ? (vt - 11) * .09f * (1 + wide_) : -1.1f) * dt); last = $"용수철 {all}번 넘김, 안 끊기고 {top}번"; if (risk > .5f) { tangled = true; run = 0; y.tangle = 1; step = "엉킴"; Rattle(0); Snd("tagak", .7f, .8f); me.Face(4); Say("아, 엉켰다.", "망했다. 엉켰어."); yield return For(.7f, u => { tilt = Mathf.Lerp(tilt, 0, u); Show(0); }); me.Face(0); t.talk.Hint("마우스", "좌우로 흔들어 풀기", "G", "넣기"); }
            if (robot ? x > 14 : Pad.Bag) break; yield return null;
        }
        Rattle(0); if (top > best_ && top > 9) { if (!robot) PlayerPrefs.SetFloat("추억용수철", top); if (best_ > 0) Say(top + "번 안 끊겼다."); } t.talk.Hint(); float fe = f, te = tilt, tg = y.tangle; yield return For(.28f, u => { open = 1 - E(u); f = Mathf.Lerp(fe, 1, u); tilt = te * (1 - u); y.tangle = tg * (1 - u * .6f); Show(0); }); want[1] = 0; yield return For(.32f, u => { float e = E(u); y.go.transform.localPosition = Vector3.Lerp(Vector3.zero, new Vector3(.12f, -.14f, -.14f), e); y.go.transform.localScale = Vector3.one * (1 - Mathf.Clamp01(u * 4 - 3)); R(Pa(1) + y.go.transform.localPosition); }); Destroy(y.go); yield return new WaitForSeconds(.3f);
    }
    void Rattle(float v, float p = 1) { if (!loop) { loop = gameObject.AddComponent<AudioSource>(); loop.loop = true; loop.playOnAwake = false; } var c = Yongsu.Rat; if (loop.clip != c) { loop.clip = c; loop.volume = 0; } if (v > .004f && !loop.isPlaying) loop.Play(); loop.volume = v; loop.pitch = p; if (v <= .004f && loop.isPlaying) loop.Stop(); }
}

// 무지개 용수철 모양. 양 끝에 쌓인 고리랑 그 사이 휜 데를 화면마다 새로 그림
public class Yongsu
{
    public const int N = 34; const int Q = 26; readonly float R, Wd, Th; public readonly float H; public readonly GameObject go; readonly Mesh m; readonly Vector3[] v, n; public float tangle; readonly Vector3[] knot = new Vector3[N + 2]; static Material mat; static Mesh still; public static readonly Color32[] Tone = { new Color32(240, 58, 66, 255), new Color32(255, 138, 40, 255), new Color32(255, 222, 58, 255), new Color32(76, 196, 84, 255), new Color32(52, 140, 232, 255), new Color32(142, 74, 200, 255), new Color32(238, 82, 160, 255) };
    // 얇은 고리들이 부딪히는 소리
    public static AudioClip Rat => Sfx.New("용수철 촤르르", .8f, (x, r) => { float q = Mathf.Repeat(x, .0205f), k = Mathf.Floor(x / .0205f), f = 2300 + 700 * Mathf.Sin(k * 2.4f); return (((float)r.NextDouble() * 2 - 1) * .5f + Mathf.Sin(6.2832f * f * q)) * Mathf.Exp(-q * 330) * (.45f + .25f * Mathf.Sin(k * 1.7f)); });
    public static Material Mat { get { if (!mat) { var x = new Texture2D(128, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "무지개" }; for (int i = 0; i < 128; i++) { float u = i / 127f * (Tone.Length - 1); int k = Mathf.Min(Tone.Length - 2, (int)u); x.SetPixel(i, 0, Color.Lerp(Tone[k], Tone[k + 1], Mathf.SmoothStep(0, 1, u - k))); } x.Apply(); mat = new Material(Stuff.One.Plain(new Color32(255, 255, 255, 255), .78f)) { name = "무지개" }; mat.SetTexture("_BaseMap", x); } return mat; } }
    public static Mesh Still { get { if (!still) { var y = new Yongsu(null); y.Pose(Vector3.zero, Vector3.up, N, Vector3.zero, Vector3.up, 0, Vector3.right, 0, false); still = y.m; still.name = "용수철 접힘"; Object.Destroy(y.go); } return still; } }
    public Yongsu(Transform up, float g = 1)
    {
        R = .044f * g; H = .00200f * g; Wd = .0052f * g; Th = .00098f * g;
        go = new GameObject("무지개 용수철"); go.transform.SetParent(up, false); m = new Mesh { name = "용수철" }; m.MarkDynamic(); int c = N * Q + 1; v = new Vector3[c * 4]; n = new Vector3[c * 4]; var uv = new Vector2[c * 4]; var tr = new int[(c - 1) * 24]; int k = 0; for (int i = 0; i < c; i++) { for (int j = 0; j < 4; j++) uv[i * 4 + j] = new Vector2(i / (float)(c - 1), .5f); if (i == c - 1) break; for (int j = 0; j < 4; j++) { int a = i * 4 + j, b = i * 4 + (j + 1) % 4, d = a + 4, e = b + 4; tr[k++] = a; tr[k++] = b; tr[k++] = d; tr[k++] = b; tr[k++] = e; tr[k++] = d; } }
        m.vertices = v; m.uv = uv; m.triangles = tr; go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshRenderer>().sharedMaterial = Mat; for (int i = 0; i < knot.Length; i++) knot[i] = Random.insideUnitSphere;
    }
    // a에 na개, e에 ne개 쌓이고 나머지는 사이에 휨. side는 휘는 면에서 옆 방향. back이면 고리 순서를 거꾸로(넘어간 다음에도 색이 안 바뀌게)
    public void Pose(Vector3 a, Vector3 ua, float na, Vector3 e, Vector3 ue, float ne, Vector3 side, float bend, bool back)
    {
        var p0 = a + ua * H * na; var p3 = e + ue * H * ne; var p1 = p0 + ua * bend; var p2 = p3 + ue * bend; float mid = Mathf.Max(.001f, N - na - ne); int c = N * Q + 1; for (int i = 0; i < c; i++)
        {
            float s0 = i / (float)Q, s = back ? N - s0 : s0; Vector3 p, d; if (s <= na) { p = a + ua * H * s; d = ua; } else if (s >= N - ne) { p = e + ue * H * (N - s); d = -ue; } else { float u = (s - na) / mid, w = 1 - u; p = w * w * w * p0 + 3 * w * w * u * p1 + 3 * w * u * u * p2 + u * u * u * p3; d = 3 * w * w * (p1 - p0) + 6 * w * u * (p2 - p1) + 3 * u * u * (p3 - p2); d = d.sqrMagnitude < 1e-9f ? ua : d.normalized; } if (back) d = -d;
            if (tangle > 0) { int q = (int)s0; float w = s0 - q; var kn = Vector3.Lerp(knot[q], knot[q + 1], w) * tangle; d = (d + kn * 1.5f).normalized; p += kn * .020f; }
            var z = side - d * Vector3.Dot(side, d); z.Normalize(); var y = Vector3.Cross(d, z); float an = s0 * 6.2831853f; var r = Mathf.Cos(an) * z + Mathf.Sin(an) * y; int o = i * 4; v[o] = p + r * (R - Wd) - d * Th; v[o + 1] = p + r * R - d * Th; v[o + 2] = p + r * R + d * Th; v[o + 3] = p + r * (R - Wd) + d * Th; n[o] = (-r - d * .30f).normalized; n[o + 1] = (r - d * .30f).normalized; n[o + 2] = (r + d * .30f).normalized; n[o + 3] = (-r + d * .30f).normalized;
        }
        m.vertices = v; m.normals = n; m.RecalculateBounds();
    }
}
