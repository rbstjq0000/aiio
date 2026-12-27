using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 슈퍼 과자. 봉지를 벌리고 하나씩 집어 먹음. 속에 스티커가 한 장. 다 먹으면 털어 넣고, 봉지를 불어서 터뜨리거나 접어 넣음
// 과자마다 하는 짓이 다름: 고깔은 손가락에 끼우고, 감자는 오리 입, 나머지는 던져서 입으로 받음
public partial class Meok
{
    static readonly string[] Sticker = { "쿵쾅이", "달멍이", "고철이", "흐물이", "개굴왕", "심통이", "먹물이", "땀돌이", "송이", "찌릿이", "꿀꿀이", "황금용" };
    static readonly string[][] Taste = { new[] { "고소하다.", "옥수수 맛." }, new[] { "짭짤하다.", "바삭바삭." }, new[] { "한 번에 세 개.", "초코 맛." }, new[] { "땅콩 진짜 들었네.", "딱딱해." }, new[] { "별이다 별.", "달다." }, new[] { "입에서 녹네.", "손 찐득해." } };
    static AudioClip Crunch => Clip("과자 바삭", .24f, (x, r) => { if (r.NextDouble() < .012 * Mathf.Exp(-x * 7)) cr = Nz(r) * 1.5f; cr *= .93f; cr2 += (Nz(r) * Mathf.Exp(-x * 16) - cr2) * .5f; return Mathf.Clamp(cr * .8f + cr2 * .5f, -1, 1); }); static float cr, cr2;
    static AudioClip Bbang => Clip("봉지 빵", .5f, (x, r) => { bb += (Nz(r) - bb) * .55f; return Mathf.Clamp((Nz(r) * Mathf.Exp(-x * 150) * 1.1f + bb * Mathf.Exp(-x * 30) * 1.2f + Mathf.Sin(6.2832f * (150 - 120 * x) * x) * Mathf.Exp(-x * 22) * .7f), -1, 1); }); static float bb;
    static AudioClip Quack => Clip("오리 꽥", .26f, (x, r) => { float f = 520 + 180 * Mathf.Sin(Mathf.Min(1, x * 9) * 3.1f) - 420 * x, p = Mathf.Repeat(f * x, 1); return ((p < .3f ? 1 : -.3f) * .28f + Mathf.Sin(6.2832f * f * 2.6f * x) * .14f) * Mathf.Clamp01(x * 60) * Mathf.Clamp01((.25f - x) * 14); });
    static string Is(string n, string tail) => n + ((n[n.Length - 1] - 0xAC00) % 28 > 0 ? "이" + tail : tail);      // 받침 있으면 "이"를 붙임

    // 과자 하나. 고깔, 감자, 공, 땅콩, 별, 쌀알 뭉치
    static readonly Mesh[] shape = new Mesh[6]; static readonly Color32[] tone = { new Color32(236, 178, 74, 255), new Color32(240, 206, 104, 255), new Color32(122, 66, 34, 255), new Color32(206, 146, 82, 255), new Color32(238, 184, 60, 255), new Color32(250, 240, 220, 255) };
    static Mesh Form(int k)
    {
        if (shape[k]) return shape[k]; var p = new List<Vector3>(); var tr = new List<int>(); void Two(int a, int b, int c) { tr.Add(a); tr.Add(b); tr.Add(c); }
        void Turn_(int n, int m, System.Func<float, float, Vector3> f) { int s = p.Count; for (int j = 0; j <= m; j++) for (int i = 0; i <= n; i++) p.Add(f(i / (float)n, j / (float)m)); for (int j = 0; j < m; j++) for (int i = 0; i < n; i++) { int a = s + j * (n + 1) + i; Two(a, a + 1, a + n + 1); Two(a + 1, a + n + 2, a + n + 1); } }
        const float P2 = 6.2831853f; if (k == 0) Turn_(16, 6, (u, v) => { float r = .0135f * v * (1 + .10f * Mathf.Sin(u * P2 * 2)), a = u * P2; return new Vector3(Mathf.Cos(a) * r, .017f - .036f * v + .0015f * Mathf.Sin(u * P2 * 3) * v, Mathf.Sin(a) * r); });
        else if (k == 1) Turn_(20, 5, (u, v) => { float a = u * P2, r = .026f * v * (1 + .05f * Mathf.Sin(a * 3)); float x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r * .84f; return new Vector3(x, 9 * x * x - 6 * z * z + .001f * Mathf.Sin(a * 5) * v, z); });
        else if (k == 4) { for (int s_ = 0; s_ < 2; s_++) { int s = p.Count; float y = s_ == 0 ? .005f : -.005f; p.Add(new Vector3(0, y * 1.5f, 0)); for (int i = 0; i < 10; i++) { float a = i * P2 / 10, r = i % 2 == 0 ? .018f : .009f; p.Add(new Vector3(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r)); } for (int i = 0; i < 10; i++) Two(s, s + 1 + i, s + 1 + (i + 1) % 10); } for (int i = 0; i < 10; i++) { int a = 1 + i, b_ = 1 + (i + 1) % 10; Two(a, b_, a + 11); Two(b_, b_ + 11, a + 11); } }
        else { void Orb(Vector3 c, Vector3 s, float rough) => Turn_(12, 8, (u, v) => { float a = u * P2, q = v * Mathf.PI, r = 1 + rough * Mathf.Sin(a * 4 + q * 5) * Mathf.Sin(q); return c + Vector3.Scale(s, new Vector3(Mathf.Cos(a) * Mathf.Sin(q), Mathf.Cos(q), Mathf.Sin(a) * Mathf.Sin(q))) * r; }); if (k == 2) Orb(Vector3.zero, Vector3.one * .0125f, .05f); if (k == 3) { Orb(new Vector3(0, 0, .0075f), new Vector3(.0098f, .0095f, .0115f), .06f); Orb(new Vector3(0, 0, -.0080f), new Vector3(.0110f, .0105f, .0120f), .06f); } if (k == 5) for (int i = 0; i < 9; i++) { var c = Quaternion.Euler(i * 77, i * 131, 0) * Vector3.forward * (i == 0 ? 0 : .0095f); Orb(c, new Vector3(.0052f, .0050f, .0076f), .05f); } }
        var m = new Mesh { name = "과자" + k }; m.SetVertices(p); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds();
        // 뒷면은 꼭짓점을 따로. 같이 쓰면 법선이 0이 돼서 하얗게 번짐
        var nv = m.normals; int c0 = p.Count, t0 = tr.Count; for (int i = 0; i < c0; i++) { if (!(nv[i].sqrMagnitude > .5f)) nv[i] = p[i].sqrMagnitude > 1e-9f ? p[i].normalized : Vector3.up; p.Add(p[i]); } for (int i = 0; i < t0; i += 3) { tr.Add(tr[i] + c0); tr.Add(tr[i + 2] + c0); tr.Add(tr[i + 1] + c0); } var both = new Vector3[c0 * 2]; for (int i = 0; i < c0; i++) { both[i] = nv[i]; both[c0 + i] = -nv[i]; } m.SetVertices(p); m.SetNormals(both); m.SetTriangles(tr, 0); return shape[k] = m;
    }
    Transform Bite_(int k) { var q = Prop(Form(k), St.Plain(tone[k], k == 2 ? .55f : .22f)); q.localScale = Vector3.one * 1.35f; return q; }

    IEnumerator Gwaja(int k)
    {
        step = "봉지"; var bag = new Bong(t.transform, k); made.Add(bag.t.gameObject); var T = bag.t; var c0 = new Vector3(0, .80f, .255f); var tilt = Quaternion.Euler(-12, 0, 0); bag.Shape();
        // 꺼내서 양손으로 위를 잡고 벌림
        Vector3 At(float x, float y, float z = 0) => T.localPosition + T.localRotation * Vector3.Scale(T.localScale, new Vector3(x, y, z)); Snd("rustle", .5f, .9f); yield return For(.36f, u => { Turn(); Set(T, Vector3.Lerp(new Vector3(.10f, .66f, .14f), c0, E(u)), Quaternion.Slerp(Quaternion.Euler(30, 40, 20), tilt, E(u))); T.localScale = Vector3.one * Mathf.Clamp01(.3f + u * 1.4f); R(At(.09f, .02f, 0)); L(At(-.09f, .02f, 0)); });
        yield return For(.24f, u => { Turn(); Set(T, c0, tilt); R(Vector3.Lerp(At(.09f, .02f), At(.035f, .110f, .012f), E(u))); L(Vector3.Lerp(At(-.09f, .02f), At(-.035f, .110f, .012f), E(u))); }); for (int i = 0; i < 2; i++) { Snd("rustle", .35f, 1.3f + i * .2f); yield return For(.13f, u => { float q = Mathf.Sin(u * Mathf.PI) * .008f; Turn(); R(At(.035f + q, .110f, .012f)); L(At(-.035f - q, .110f, .012f)); }); }
        used = true; Snd("rip", .7f, .9f); Snd(Crunch, .25f, .6f); yield return For(.20f, u => { bag.open = E(u); bag.Shape(); Set(T, c0 + Vector3.up * .010f * Mathf.Sin(u * 3.1f), tilt); R(At(.035f + .05f * E(u), .112f, .016f)); L(At(-.035f - .05f * E(u), .112f, .016f)); });
        var hold = new Vector3(-.065f, .775f, .235f); var lean = Quaternion.Euler(-16, 14, 4); yield return For(.26f, u => { Set(T, Vector3.Lerp(c0, hold, E(u)), Quaternion.Slerp(tilt, lean, E(u))); L(At(-.075f, -.045f, .012f)); R(Vector3.Lerp(At(.085f, .112f, .016f), new Vector3(.17f, .74f, .17f), E(u))); });
        step = "먹기"; Free(); const int Full = 12; int left = Full, found = -1, at = Random.Range(2, 6), turn = 0, combo = 0; float x = 0, idle = 0; void Bag() { Set(T, hold + Vector3.up * .002f * Mathf.Sin(Time.time * 2), lean); L(At(-.075f, -.045f, .012f)); } var rest = new Vector3(.165f, .74f, .17f); Vector3 Deep() => At(.010f, .085f - .05f * (1 - left / (float)Full), 0); Vector3 Lid() => At(.012f, .185f, 0); string play = k == 0 ? "손가락에 끼우기" : k == 1 ? "오리 입" : "던져서 받아 먹기";
        // 손을 봉지에 넣었다가 하나 집어 나옴
        IEnumerator Reach(System.Action<Vector3> hold_) { var a = now[0]; yield return For(.12f, u => { Bag(); R(Vector3.Lerp(a, Lid(), E(u))); }); Snd("rustle", .30f, Rn(.9f, 1.3f)); yield return For(.15f, u => { Bag(); R(Vector3.Lerp(Lid(), Deep() + Vector3.right * .008f * Mathf.Sin(u * 22), Mathf.Sin(u * Mathf.PI * .62f))); }); left--; bag.full = Mathf.Lerp(.30f, 1, left / (float)Full); bag.Shape(); var b1 = now[0]; yield return For(.12f, u => { Bag(); R(Vector3.Lerp(b1, Lid(), E(u))); hold_?.Invoke(now[0]); }); }
        Vector3 Tip(Vector3 h) => h + new Vector3(-.010f, .010f, .030f); IEnumerator Eat_(Transform q, bool loud = true) { var a = now[0]; yield return For(.20f, u => { Bag(); R(Vector3.Lerp(a, Lip + new Vector3(.014f, -.018f, .036f), E(u))); N.Come(World(Vector3.Lerp(now[0], Lip, u)), .8f); if (q) Set(q, Vector3.Lerp(Tip(now[0]), Lip + Vector3.forward * .002f, u * u), Quaternion.Euler(20, 30, 0)); }); Drop(q); N.Bite(Gwa(k), .48f); Snd(Crunch, .55f, k == 5 ? 1.35f : k == 3 ? .75f : Rn(.92f, 1.1f)); yield return For(.09f, u => { Bag(); }); }
        void Hints() => t.talk.Hint("왼쪽 단추", "먹기", "오른쪽 단추", play, "G", "그만 먹기"); Hints();
        while (left > 0)
        {
            x += dt; idle += dt; Bag(); R(Vector3.Lerp(hand[0], rest, dt * 10)); if (idle > 2 && b.speed > .3f) t.cam.near = 0; yield return null; bool eat = robot ? x > .12f && turn != 2 && turn != 8 : x > .02f && Pad.Hit && !Pad.Dash, fun = robot ? turn == 2 || turn == 8 : Pad.Undo; if (!robot && Pad.Bag) break; if (!eat && !fun) continue; turn++; idle = x = 0; if (!t.cam.still && Pad.Move.sqrMagnitude < .1f) t.cam.near = 1;
            if (found < 0 && left <= Full - at)
            {
                // 과자 대신 스티커가 잡힘
                step = "스티커"; found = Random.value < .035f ? 11 : Random.Range(0, 11); Transform card = null; yield return Reach(h => { if (!card) { card = Prop(St.basic[2], Ink_()); card.localScale = Vector3.one * .062f; Uv(card, new Rect((1024 + found % 4 * 256) / 2048f, 1 - (found / 4 + 1) * 256 / 2048f, .125f, .125f)); } Set(card, Tip(h) + Vector3.up * .02f, Quaternion.Euler(0, 180, 0)); }); left++; Say("어, 스티커."); facing = t.cam.yaw + 180 - 20; bool turnable = !t.cam.still; if (turnable) { t.walk.busy = true; b.speed = 0; } var a = now[0]; yield return For(.32f, u => { if (turnable) Turn(); Bag(); R(Vector3.Lerp(a, new Vector3(.10f, .93f, .27f), E(u))); Set(card, Tip(now[0]) + Vector3.up * .025f, Quaternion.Euler(0, 180, 0)); });
                bool fresh = Purse.Stick(found); string n = Sticker[found]; Snd(fresh ? "ting" : "tok", .6f, found == 11 ? 1.5f : 1.1f); if (found == 11) { Say("황금용! 황금용이다!"); Smile(2.4f); Snd("yay", .5f); if (him && Near(7)) t.StartCoroutine(Late(1.0f, Say_(him, "진짜? 나도 보여 줘!", "헐, 나랑 바꾸자."))); } else if (fresh) { Say(Is(n, "다!")); Smile(); } else Say("또 " + Is(n, "네."), Is(n, " 또 나왔네.")); yield return For(1.35f, u => { if (turnable) Turn(); Bag(); R(new Vector3(.10f, .93f + .004f * Mathf.Sin(u * 9), .27f)); Set(card, Tip(now[0]) + Vector3.up * .025f, Quaternion.Euler(4 * Mathf.Sin(u * 8), 180 + 14 * Mathf.Sin(u * 7), 0)); });
                var b2 = now[0]; yield return For(.3f, u => { Bag(); R(Vector3.Lerp(b2, new Vector3(.155f, .60f, .08f), E(u))); Set(card, Tip(now[0]), Quaternion.Euler(0, 180, 0)); card.localScale = Vector3.one * .062f * (1 - Mathf.Clamp01(u * 4 - 3)); }); Drop(card); if (fresh && Purse.Sticks > 1) Say($"이제 {Purse.Sticks}개다.", $"열두 개 다 모아야지. {Purse.Sticks}개."); if (turnable) t.walk.busy = false; last = $"스티커 {n}, 모은 것 {Purse.Sticks}"; step = "먹기"; continue;
            }
            if (eat) { Transform q = null; yield return Reach(h => { if (!q) q = Bite_(k); Set(q, Tip(h), Quaternion.Euler(20, 30, 0)); }); yield return Eat_(q); if (left == Full - 1) Say(Taste[k]); last = $"{Purse.Names[14 + k]} {Full - left}개 먹음"; continue; }
            t.talk.Hint(); if (k == 0) yield return Horn(); else if (k == 1) yield return Duck(); else yield return Catch(); step = "먹기"; Hints();
        }

        // 고깔을 손가락 다섯에 끼우고 하나씩 빼 먹음
        IEnumerator Horn()
        {
            step = "끼우기"; int n = Mathf.Min(5, left); var on = new List<Transform>(); var f = new[] { new Vector3(-.026f, -.004f, .012f), new Vector3(-.013f, .018f, .034f), new Vector3(.003f, .023f, .038f), new Vector3(.018f, .018f, .034f), new Vector3(.031f, .006f, .026f) }; var mid = new Vector3(.085f, .86f, .265f); void Fan() { for (int i = 0; i < on.Count; i++) if (on[i]) Set(on[i], now[0] + f[i] * 1.1f, Quaternion.FromToRotation(Vector3.up, new Vector3((i - 2) * .30f, 1, .35f))); } yield return Reach(null); left++;
            for (int i = 0; i < n; i++) { left--; var q = Bite_(0); on.Add(q); Snd("tok", .25f, 1.7f + i * .1f); yield return For(.13f, u => { Bag(); R(Vector3.Lerp(hand[0], mid, .3f)); Fan(); q.localScale = Vector3.one * 1.45f * E(u); }); } bag.full = Mathf.Lerp(.30f, 1, left / (float)Full); bag.Shape(); Say("마녀 손톱이다.", "크앙.", "봐라, 손톱 길지?"); Smile(1.6f); if (him && Near(2.5f)) t.StartCoroutine(Late(1.1f, Say_(him, "나도 하나만.", "야 하나만 줘 봐.")));
            yield return For(1.3f, u => { Bag(); R(mid + new Vector3(.035f * Mathf.Sin(u * 13), .07f + .02f * Mathf.Sin(u * 21), .02f)); Fan(); }); t.talk.Hint("왼쪽 단추", "하나씩 빼 먹기"); for (int i = 0; i < on.Count; i++) { float w = 0; while (!(robot ? w > .1f : w > .05f && Pad.Hit)) { w += dt; Bag(); R(Vector3.Lerp(hand[0], mid, dt * 8)); Fan(); yield return null; } var a = now[0]; var q = on[i]; yield return For(.16f, u => { Bag(); R(Vector3.Lerp(a, Lip + new Vector3(.022f - f[i].x, -.040f, .012f), E(u))); N.Come(World(Vector3.Lerp(now[0] + f[i], Lip, u)), .6f); Fan(); }); Drop(q); on[i] = null; N.Bite(Gwa(k), .40f); Snd(Crunch, .5f, 1 + i * .06f); yield return For(.10f, u => { Bag(); R(Mouth + new Vector3(.03f, -.045f, .05f)); Fan(); }); }
            last = "고깔 다섯 개 끼움"; t.talk.Hint();
        }
        // 감자 두 장을 입에 물고 꽥꽥
        IEnumerator Duck()
        {
            step = "오리"; int n = Mathf.Min(2, left); if (n < 2) yield break; Transform q1 = null, q2 = null; yield return Reach(h => { if (!q1) { q1 = Bite_(1); q2 = Bite_(1); left--; } Set(q1, Tip(h), Quaternion.Euler(10, 0, 0)); Set(q2, Tip(h) + Vector3.up * -.012f, Quaternion.Euler(190, 0, 0)); }); var a = now[0]; float gape = 0; void Beak() { var m = Mouth; Set(q1, m + new Vector3(0, .003f + .004f * gape, .024f), Quaternion.Euler(-6 - 20 * gape, 90, 0)); Set(q2, m + new Vector3(0, -.004f - .005f * gape, .024f), Quaternion.Euler(8 + 22 * gape, 90, 0)); q1.localRotation = Quaternion.Euler(-8 - 20 * gape, 0, 0) * Quaternion.Euler(0, 90, 0); q2.localRotation = Quaternion.Euler(8 + 22 * gape, 0, 0) * Quaternion.Euler(0, 90, 180); }
            yield return For(.22f, u => { Bag(); R(Vector3.Lerp(a, Mouth + new Vector3(.03f, -.03f, .05f), E(u))); if (u > .8f) Beak(); else { Set(q1, Tip(now[0]), q1.localRotation); Set(q2, Tip(now[0]) - Vector3.up * .012f, q2.localRotation); } }); int c = 0; float w = 0; t.talk.Hint("왼쪽 단추", "꽥꽥", "오른쪽 단추", "먹어 버리기"); bool him_ = false; while (true) { w += dt; Bag(); R(Vector3.Lerp(hand[0], rest, dt * 9)); gape = Mathf.MoveTowards(gape, 0, dt * 6); Beak(); if (robot ? w > .35f && c < 4 : Pad.Click) { w = 0; c++; gape = 1; Snd(Quack, .7f, Rn(.92f, 1.12f)); if (!him_ && him && Near(3.5f)) { him_ = true; t.StartCoroutine(Late(.7f, Say_(him, "크크 오리냐.", "야 나 뿜을 뻔했어."))); } } if (robot ? c >= 4 && w > .4f : Pad.Undo) break; yield return null; }
            yield return For(.10f, u => { Bag(); gape = 0; Beak(); q1.localPosition -= Vector3.forward * .02f * u; q2.localPosition -= Vector3.forward * .02f * u; }); Drop(q1); Drop(q2); N.Bite(Gwa(k), 1.1f); Snd(Crunch, .6f, .9f); left = Mathf.Max(0, left); last = $"꽥꽥 {c}번"; t.talk.Hint();
        }
        // 위로 던져서 입으로 받음. 입 앞에 왔을 때 눌러야 함. 높이 던질수록 어려움. 놓치면 주워 먹음
        IEnumerator Catch()
        {
            step = "던지기"; while (left > 0)
            {
                Transform q = null; yield return Reach(h => { if (!q) q = Bite_(k); Set(q, Tip(h), Quaternion.identity); }); float h_ = 0; var low = new Vector3(.055f, .80f, .29f); var a = now[0]; yield return For(.12f, u => { Bag(); R(Vector3.Lerp(a, low, E(u))); Set(q, Tip(now[0]), Quaternion.identity); }); t.talk.Hint("오른쪽 단추", "누르고 있다가 던지기"); float goal = Mathf.Min(1, .25f + combo * .16f); if (robot) goal = .5f; while (robot ? h_ < goal : Pad.Dash || h_ == 0) { h_ = Mathf.Min(1, h_ + dt * 1.25f + .0001f); Bag(); R(low - Vector3.up * .05f * h_); Set(q, Tip(now[0]), Quaternion.identity); yield return null; }
                t.talk.Hint("왼쪽 단추", "입으로 받기"); var from = Tip(now[0]); float up = Mathf.Lerp(2.3f, 4.1f, h_), dy = Mouth.y - from.y, len = (up + Mathf.Sqrt(up * up - 19.6f * dy)) / 9.8f, s = 0; Snd("hwik", .2f, 1.7f); bool got = false, tried = false; var gone = now[0]; float want_ = len + (robot ? Rn(-.10f, .10f) : 0); Vector3 P(float z) { var m = Mouth + new Vector3(0, .004f, .012f); return new Vector3(Mathf.Lerp(from.x, m.x, z / len), from.y + up * z - 4.9f * z * z, Mathf.Lerp(from.z, m.z, z / len)); } me.Face(0); while (s < len + .10f)
                { s += dt; Bag(); R(Vector3.Lerp(gone, rest, s / len)); Set(q, P(s), Quaternion.Euler(s * 700, s * 300, 0)); if (len - s < .35f) N.Come(World(Vector3.Lerp(Lip, P(s), .6f))); t.Look(W(P(Mathf.Min(s, len - .06f)) + Vector3.forward * .15f)); if (!tried && s > .12f && (robot ? s >= want_ : Pad.Click)) { tried = true; got = Mathf.Abs(s - len) < .085f; if (got) break; me.Face(2); } yield return null; }
                if (got) { Drop(q); combo++; N.Bite(Gwa(k), .5f); Snd("jjeok", .3f, 1.6f); Snd(Crunch, .5f, 1.05f); if (combo == 1) Say("받았다!"); else if (combo == 3) Say("세 개 다 받았다!"); else if (combo % 5 == 0) { Say($"{combo}개 다 받았어!"); Snd("yay", .4f); } last = $"입으로 {combo}번 잇달아 받음"; yield return For(.22f, u => { Bag(); R(rest); }); me.Face(0); }
                else
                {
                    // 이마 맞고 떨어짐
                    Snd("tok", .3f, 2); me.Face(1); combo = 0; q.SetParent(null, true); var p = q.position; var v = t.transform.forward * .75f + Vector3.up * .5f; while (true) { v += Vector3.down * 9.8f * dt; var d = v * dt; if (Physics.Raycast(p, d, out var hit, d.magnitude + .012f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { p = hit.point + hit.normal * .012f; if (v.magnitude < 1.4f || hit.normal.y < .5f) break; v = Vector3.Reflect(v, hit.normal) * .35f; Snd("tagak", .2f, 1.8f); d = v * dt; } p += d; if (p.y < -.3f) break; q.position = p; Bag(); yield return null; } me.Face(0); q.position = p; bool seat = t.cam.still || Vector3.Distance(p, t.transform.position) > 2.2f;
                    if (seat) { Say("아깝다."); Destroy(q.gameObject, 4); } else { Say("삼 초 안 지났다.", "흙 안 묻었다."); t.talk.Hint(); t.walk.busy = true; var d = p - t.transform.position; d.y = 0; b.speed = 0; if (d.magnitude > .5f) yield return To_(p - d.normalized * .40f, Quaternion.LookRotation(d).eulerAngles.y); else yield return Face(t.transform, Quaternion.LookRotation(d), .15f); pose = false; want[0] = 0; me.Go(Acting.Pick, 3.6f); for (float w = 0; w < .32f; w += dt) { Bag(); me.reach = Vector3.Lerp(me.Palm, p + Vector3.up * .03f, w / .32f); me.reachW = w / .32f; yield return null; } q.SetParent(t.transform, true); me.reachW = 0; me.Off(); yield return For(.30f, u => { Bag(); R(new Vector3(.12f, .85f, .22f)); Set(q, Tip(Loc(b.palm.position)), Quaternion.identity); }); Snd("blow", .25f, 1.4f); yield return Eat_(q); if (!t.cam.still) t.walk.busy = false; }
                }
                float z_ = 0; bool more = false; t.talk.Hint("오른쪽 단추", "또 던지기", "왼쪽 단추", "그냥 먹기"); while (z_ < (robot ? .2f : 2.2f)) { z_ += dt; Bag(); R(rest); t.Unlook(); if (robot && turn < 9 && combo < 3 && left > 5 || Pad.Undo) { more = true; break; } if (Pad.Click || Pad.Bag || Pad.Move.sqrMagnitude > .3f) break; yield return null; } if (!more) break;
            }
            t.talk.Hint();
        }

        // 부스러기 털어 넣기
        t.talk.Hint(); if (left <= 0)
        {
            step = "털기"; yield return For(.30f, u => { Set(T, Vector3.Lerp(hold, Mouth + new Vector3(0, .150f, .085f), E(u)), Quaternion.Slerp(lean, Quaternion.Euler(-148, 0, 0), E(u))); L(At(-.070f, -.05f)); R(At(.070f, -.05f)); }); t.Look(W(Mouth + new Vector3(0, .5f, .25f))); for (int i = 0; i < 3; i++) { Snd("rustle", .4f, 1.4f); yield return For(.13f, u => { Set(T, Mouth + new Vector3(0, .150f - .015f * Mathf.Sin(u * 3.1f), .085f), Quaternion.Euler(-148, 0, 0)); L(At(-.070f, -.05f)); R(At(.070f, -.05f)); }); Ch.Spray(W(Mouth + new Vector3(0, .02f, .02f)), Vector3.down * .2f, .10f, 5, .006f, .15f, tone[k], true); N.Come(World(Lip)); } N.Bite(Gwa(k), .9f); Snd(Crunch, .4f, 1.3f); t.Unlook(); bag.full = .28f; bag.Shape(); var a = T.localPosition; var q0 = T.localRotation; yield return For(.3f, u => { Set(T, Vector3.Lerp(a, C, E(u)), Quaternion.Slerp(q0, Quaternion.Euler(-8, 0, 0), E(u))); L(At(-.075f, .02f)); R(At(.075f, .02f)); });
            Say("벌써 없네.", "하나 더 사 올걸.", "손가락 빨아야지."); last = $"{Purse.Names[14 + k]} 다 먹음, 스티커 {(found < 0 ? "없음" : Sticker[found])}"; t.talk.Hint("왼쪽 단추", "봉지 불기", "G", "접어 넣기"); step = "빈 봉지"; float w = 0, air = 0; bool bang = false; while (true)
            {
                w += dt; bool blow = robot ? w > .3f : w > .15f && Pad.Hit; if (blow) { air = Mathf.Min(1, air + dt * .8f); } Loop("soom", blow && air < 1 ? .25f : 0, .8f + .4f * air); float near = blow ? 1 : air > 0 ? .5f : 0; bag.open = Mathf.Lerp(.75f, .12f, Mathf.Min(1, air * 2)); bag.full = Mathf.Lerp(.28f, 1.45f, air) + (blow ? .03f * Mathf.Sin(w * 30) : 0); bag.Shape(); var lip = Mouth + new Vector3(0, -.128f, .045f + .02f * air); Set(T, Vector3.Lerp(T.localPosition, near > .4f ? lip : C, Mathf.Min(1, dt * 12)), Quaternion.Slerp(T.localRotation, Quaternion.Euler(near > .4f ? -14 : -8, 0, 0), dt * 12)); L(At(-.045f, .095f, 0)); R(At(.045f, .095f, 0)); if (air >= 1) { bang = true; if (robot || !Pad.Hit) break; } else if (!blow && air > .55f && !robot) { bang = true; break; } if (!robot && Pad.Bag || w > 14) break; yield return null;
            }
            Loop("soom", 0); if (loop) loop.Stop(); t.talk.Hint(); if (bang)
            {
                step = "빵"; var a1 = T.localPosition; var hit = new Vector3(-.01f, .84f, .30f); yield return For(.20f, u => { bag.open = 0; bag.full = 1.45f * Mathf.Min(1, air + .3f); bag.Shape(); Set(T, Vector3.Lerp(a1, hit, E(u)), Quaternion.Slerp(T.localRotation, Quaternion.Euler(20, 0, 8), u)); L(At(-.03f, .105f)); R(Vector3.Lerp(now[0], new Vector3(.24f, .92f, .22f), u)); }); yield return For(.055f, u => { Set(T, hit, T.localRotation); L(At(-.03f, .105f)); R(Vector3.Lerp(new Vector3(.24f, .92f, .22f), At(.05f, 0, .02f), u)); }); Snd(Bbang, 1, Rn(.92f, 1.08f)); var q = W(hit); Ch.Spray(q, t.transform.forward * .4f, .5f, 8, .10f, .5f, new Color(1, 1, 1, .22f), false); b.lean = 8; bag.full = .10f; bag.crush = .7f; bag.Shape(); Startle(q, 2.8f); Smile(1.4f); Scold(q, new[] { "아이고 깜짝이야.", "이놈이 심장 떨어지게." }, new[] { "애 떨어질 뻔했다.", "아유 깜짝이야. 총소린 줄 알았네." }); last += ", 봉지 터뜨림"; yield return For(.5f, u => { b.lean = 8 * (1 - u); Set(T, hit - Vector3.up * .03f * E(u), T.localRotation); L(At(-.03f, .06f)); R(At(.04f, -.02f)); });
            }
            bag.crush = .8f; bag.full = .08f; bag.Shape(); yield return Stash(T, 0); want[1] = 0; yield return new WaitForSeconds(.4f); yield break;
        }
        // 먹다 만 것은 접어서 들고 있던 것만 버림
        Say("그만 먹을래."); bag.crush = .4f; bag.Shape(); yield return Stash(T, 0); want[1] = 0; last = $"{Purse.Names[14 + k]} 먹다 맒";
    }
    // 과자마다 씹는 맛이 다름. 고깔 바삭, 감자 파삭, 콘 와작, 새우 사각
    static readonly Nyam.Sik[] gwa = new Nyam.Sik[6]; static Nyam.Sik Gwa(int k) { if (gwa[k] == null) { var a = Nyam.Basak; gwa[k] = new Nyam.Sik { n = new[] { 5, 4, 6, 5, 7, 4 }[k], beat = new[] { .185f, .165f, .20f, .19f, .215f, .15f }[k], jaw = a.jaw, hard = new[] { 1.1f, .9f, 1.4f, 1, 1.5f, .8f }[k], vol = a.vol, pitch = new[] { 1.05f, 1.25f, .85f, 1, .80f, 1.35f }[k], crumb = a.crumb, land = a.land, chew = k == 2 || k == 4 ? "오독" : a.chew, tone = tone[k] }; } return gwa[k]; }
    IEnumerator Say_(Acting a, params string[] s) { Tell(a, s); yield break; }
    static Material ink; static Material Ink_() { if (!ink) { ink = new Material(Stuff.One.plainMat); ink.SetTexture("_BaseMap", Stuff.One.jang); ink.SetColor("_BaseColor", Color.white); ink.SetFloat("_Smoothness", .35f); ink.SetFloat("_Cull", 0); } return ink; }
    public static Material Paper => Ink_();
    // 네모판에 그림 한 칸만 보이게
    public static void Uv(Transform q, Rect r) { var f = q.GetComponent<MeshFilter>(); var m = Instantiate(f.sharedMesh); var uv = m.uv; for (int i = 0; i < uv.Length; i++) uv[i] = new Vector2(r.x + uv[i].x * r.width, r.y + uv[i].y * r.height); m.uv = uv; f.sharedMesh = m; }
}

// 과자 봉지. 앞뒤 비닐 두 장에 속은 은박. 부푼 정도, 벌어진 정도, 구겨진 정도로 모양을 바꿈. 그림 있는 앞이 +z
public class Bong
{
    public readonly Transform t; readonly Mesh m; readonly Vector3[] v; readonly int k; public float full = 1, open, crush; const int NX = 15, NY = 19; public const float Wide = .185f, Tall = .245f; static Material[] mats; static readonly Mesh[] still = new Mesh[6];
    public static Material[] Mats { get { if (mats == null || !mats[0]) { var a = new Material(Stuff.One.plainMat); a.SetTexture("_BaseMap", Stuff.One.bags); a.SetColor("_BaseColor", Color.white); a.SetFloat("_Smoothness", .62f); a.SetFloat("_Metallic", .12f); var b = new Material(Stuff.One.plainMat); b.SetColor("_BaseColor", new Color(.78f, .79f, .80f)); b.SetFloat("_Smoothness", .70f); b.SetFloat("_Metallic", .75f); mats = new[] { a, b }; } return mats; } }
    public static Mesh Still(int k) { if (!still[k]) { var b = new Bong(null, k); b.Shape(); still[k] = b.m; b.t.gameObject.SetActive(false); Object.Destroy(b.t.gameObject); } return still[k]; }
    public Bong(Transform up, int k)
    {
        this.k = k; t = new GameObject("과자 봉지").transform; t.SetParent(up, false); int n = NX * NY; v = new Vector3[n * 4]; var uv = new Vector2[n * 4]; for (int s = 0; s < 4; s++) for (int j = 0; j < NY; j++) for (int i = 0; i < NX; i++) { float a = i / (NX - 1f), b = j / (NY - 1f); uv[s * n + j * NX + i] = new Vector2((k % 3 + Mathf.Lerp(.004f, .996f, s % 2 == 0 ? 1 - a : a)) / 3, 1 - (k / 3 + 1 - Mathf.Lerp(.004f, .996f, b)) / 2); }
        List<int> Tri(int s, bool front) { var o = new List<int>(); for (int j = 0; j < NY - 1; j++) for (int i = 0; i < NX - 1; i++) { int a = s * n + j * NX + i, b = a + 1, c = a + NX, d = c + 1; if (front) o.AddRange(new[] { a, b, c, b, d, c }); else o.AddRange(new[] { a, c, b, b, c, d }); } return o; }
        m = new Mesh { name = "과자 봉지" }; m.MarkDynamic(); m.vertices = v; m.uv = uv; m.subMeshCount = 2; var outer = Tri(0, true); outer.AddRange(Tri(1, false)); var inner = Tri(2, false); inner.AddRange(Tri(3, true)); m.SetTriangles(outer, 0); m.SetTriangles(inner, 1); t.gameObject.AddComponent<MeshFilter>().sharedMesh = m; t.gameObject.AddComponent<MeshRenderer>().sharedMaterials = Mats;
    }
    public void Shape()
    {
        int n = NX * NY; for (int j = 0; j < NY; j++) for (int i = 0; i < NX; i++)
        {
            float a = i / (NX - 1f), b = j / (NY - 1f), side = Mathf.Pow(Mathf.Max(0, Mathf.Sin(a * Mathf.PI)), .60f), mid = Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.Clamp01((b - .05f) / .90f) * Mathf.PI)), .50f), top = open * Mathf.SmoothStep(0, 1, (b - .55f) / .45f), fat = .040f * side * Mathf.Max(mid * full * (1 - top * .3f), top * .95f), crimp = b < .06f || b > .94f ? .0011f * Mathf.Sin(a * 90) * (1 - top) : 0, wr = (Mathf.PerlinNoise(a * 7 + k * 3.1f, b * 8) - .5f) * .010f * side * mid * (1.2f - .5f * Mathf.Min(1, full));
            float x = (a - .5f) * Wide * (1 - .11f * Mathf.Min(1.3f, full) * mid - .10f * top), y = (b - .5f) * Tall * (1 - .05f * full * side), cx = 0, cy = 0, cz = 0; if (crush > 0) { cx = (Mathf.PerlinNoise(a * 5 + 3, b * 6 + 1) - .5f) * .10f * crush - x * .42f * crush; cy = (Mathf.PerlinNoise(a * 6 + 13, b * 5 + 7) - .5f) * .09f * crush - y * .50f * crush; cz = (Mathf.PerlinNoise(a * 7 + 23, b * 7 + 17) - .5f) * .11f * crush; }
            int q = j * NX + i; v[q] = new Vector3(x + cx, y + cy, fat + wr + crimp + .0006f + cz); v[n + q] = new Vector3(x + cx, y + cy, -fat - wr + crimp - .0006f + cz); v[2 * n + q] = new Vector3(x + cx, y + cy, fat + wr + crimp + .0001f + cz); v[3 * n + q] = new Vector3(x + cx, y + cy, -fat - wr + crimp - .0001f + cz);
        }
        m.vertices = v; m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
    }
}
