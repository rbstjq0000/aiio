using System.Collections;
using UnityEngine;

// ── 철봉 ── 낮은 건 앞돌기, 가운데는 다리 걸고 거꾸로, 높은 건 오래 매달리기
public class Cheol : Ch
{
    protected override bool Wide => true;
    public float z; public int kind;
    protected override IEnumerator Do() { yield return kind == 0 ? Roll() : kind == 1 ? Flip() : Long(); }
    Vector3 Bar(float s) => transform.position + new Vector3(0, 0, -s);      // 바라보는 쪽(+x)에서 오른쪽이 -z
    static readonly Acting.Pose Prop = new Acting.Pose().Hip(0, 0, 0, 8).Back(3, 0, 0, 2, 0, 0).Head(-12).Foot(.01f, 0, -.05f, -.01f, 0, -.05f).Elbow(1.2f, 1.2f, 1.0f, 1.0f).Tip(30, 30), Curl = new Acting.Pose().Hip(0, 0, 0, 34).Back(24, 0, 0, 20, 0, 0).Head(16).Foot(.02f, .10f, -.17f, -.02f, .10f, -.17f).Elbow(1.8f, 1.8f, .8f, .8f).Tip(40, 40);
    // 손바닥이 봉을 덮어 쥐게. 엄지가 안쪽
    void Bong(float s) { for (int i = 0; i < 2; i++) Jwin.Jap(me, i, transform, transform.InverseTransformPoint(Bar(i == 0 ? s : -s)), Quaternion.Inverse(transform.rotation) * new Vector3(0, 0, i == 0 ? 1 : -1), .015f, false); }
    // 봉까지 팔이 닿을 때만 잡음. 어깨에서 멀면 놓음
    float Dat(float s) { float d = 0; for (int i = 0; i < 2; i++) d = Mathf.Max(d, (Bar(i == 0 ? s : -s) - T.TransformPoint(i == 0 ? .12f : -.12f, .87f, 0)).magnitude); return Mathf.Clamp01((.43f - d) * 11); }
    // 배를 걸치고 앞으로 돎. 머리가 밑을 지나 올라올 때 W로 몸을 말아야 이어짐. 너무 일찍 말면 못 올라옴
    IEnumerator Roll()
    {
        Goal("앞돌기", "바퀴", 2, 4, 7); me.Go(Acting.Coil, 5); yield return W(.2f); Snd("tin", .3f, .6f); var p0 = T.position; me.hop = .012f; float ball = 0;
        void Set(float a) { var r = Quaternion.AngleAxis(a, new Vector3(0, 0, -1)) * Quaternion.Euler(0, 90, 0); T.SetPositionAndRotation(transform.position - r * new Vector3(0, H + Mathf.Lerp(.085f, .10f, ball), Mathf.Lerp(.128f, .165f, ball)), r); Grab(Bar(.20f), Bar(-.20f)); Bong(.20f); }
        me.Go(Prop, 5); yield return Over(.3f, u => { Set(0); var q = T.position; T.position = Vector3.Lerp(p0, q, Ease(u)) - new Vector3(.10f * Mathf.Sin(u * Mathf.PI), 0, 0); }); t.talk.Hint("W", "올라올 때 몸 말기", "E", "내려오기"); float th = 0, om = 0, s = 0, tm = 0; int n = 0; float say = 0, grade = 0; bool was_ = false, spent = false; if (Robot) om = 1.2f;
        while (true)
        {
            yield return null; s += dt; tm += dt; say -= dt; float deg = Mathf.Repeat(th * Mathf.Rad2Deg, 360); bool key = Pad.Move.y > .3f || Pad.Hit; if (Robot) key = deg > 192 && deg < 330;
            if (key && !was_ && deg < 20 && Mathf.Abs(om) < .6f) om = 1.4f;      // 첫 바퀴는 앞으로 넘어가기만 하면 됨
            if (key && !was_ && deg > 120 && deg < 340 && !spent) { spent = true; grade = Mathf.Clamp01(1.25f - Mathf.Abs(deg - 205) / 60); om += 1.0f + 1.7f * grade; if (grade > .8f) Snd("whoosh", .5f, 1.35f); else Snd("sabak", .2f, 1.2f); } was_ = key; if (deg < 100) spent = false;
            ball = Mathf.MoveTowards(ball, deg > 20 && deg < 330 ? 1 : 0, dt * 5); float k = Mathf.Lerp(6.0f, 4.2f, ball); om += (k * Mathf.Sin(th) - .30f * om) * dt; if (deg < 6 && Mathf.Abs(om) < .5f) { om = 0; th = Mathf.Round(th / 6.2832f) * 6.2832f; }
            float t0 = th; th += Mathf.Clamp(om, -6, 8.5f) * dt; if (Mathf.Floor(th / 6.2832f) > Mathf.Floor(t0 / 6.2832f)) { n++; Snd(Squeak, .2f, .7f + n * .02f); if (say < 0) { say = 1.6f; if (n == 1) t.MeHan("나 이거 체육 시간에는 안 됐는데."); else if (n % 3 == 0) Say($"{n}바퀴!"); } } if (Mathf.Abs(om) > 1) tm = 0; me.Go(Acting.Pose.Mix(Prop, Curl, ball), 7); Set(th * Mathf.Rad2Deg);
            if (Mathf.Abs(Mathf.DeltaAngle(deg, 180)) < 30 && Mathf.Abs(om) < .5f && tm > 1.2f || Out(s, 9) && (Robot || deg < 40 || deg > 320 || Mathf.Abs(om) < 2)) break;
        }
        float d = Mathf.Repeat(th * Mathf.Rad2Deg, 360); if (d > 40 && d < 320) { var from = d; yield return Over(.4f, u => { ball = 1 - u; Set(Mathf.LerpAngle(from, from > 180 ? 360 : 0, Ease(u))); }); } Jwin.No(me); me.reachW = me.reachW2 = 0; T.rotation = Quaternion.Euler(0, 90, 0); yield return Land(stand, .35f); if (n == 0) Say("아까 밥 먹어서 그런가.", "오늘은 배 아파서 안 되겠다."); else Beat("앞돌기", n, false, "바퀴", 2, 4, 7); if (n >= 3) Dizz.On(t, 1 + n * .35f);
    }
    // 오금을 걸고 거꾸로. 화면도 같이 뒤집힘
    IEnumerator Flip()
    {
        me.Go(Acting.Coil, 4); yield return W(.2f); var p0 = T.position; Snd("hwik", .3f, 1.2f); float knee = .285f; void Set(float a, float k) { var r = Quaternion.AngleAxis(-a, new Vector3(0, 0, -1)) * Quaternion.Euler(0, 90, 0); var q = transform.position - r * new Vector3(0, knee, -.062f); T.SetPositionAndRotation(Vector3.Lerp(p0, q, k), r); }
        me.Go(Down_, 5); me.hop = .012f; yield return Over(.55f, u => { Set(180 * Ease(u), Ease(Mathf.Min(1, u * 1.6f))); Grab(Bar(.17f), Bar(-.17f), Dat(.17f)); Bong(.17f); }); Jwin.No(me); me.reachW = me.reachW2 = 0; Snd(Squeak, .3f, .6f); t.talk.Hint("W S", "흔들기", "E", "내려오기"); float s = 0, th = 0, om = .9f; bool a1 = false, a2 = false;
        while (true) { yield return null; s += dt; om += (-9 * Mathf.Sin(th) - .35f * om + Pad.Move.y * 1.8f) * dt; th += om * dt; Set(180 + th * Mathf.Rad2Deg, 1); me.Go(Down_, 4); M.Soft(.2f, .7f, 0); t.cam.roll = 180 * Ease(Mathf.Clamp01((s - .3f) / 1.4f)); if (!a1 && s > 1.8f) { a1 = true; t.MeHan("애들이 다 거꾸로 걸어 다녀."); } if (!a2 && s > 6) { a2 = true; t.MeHan("머리에 피 쏠려."); } if (Out(s, 7.5f)) break; }
        float r0 = t.cam.roll, th1 = th * Mathf.Rad2Deg; M.Stop(); yield return Over(.5f, u => { Set(Mathf.Lerp(180 + th1, 360, Ease(u)), 1); Grab(Bar(.17f), Bar(-.17f), Dat(.17f)); Bong(.17f); t.cam.roll = r0 * (1 - Ease(u)); }); Jwin.No(me); me.reachW = me.reachW2 = 0; T.rotation = Quaternion.Euler(0, 90, 0); yield return Land(stand, .5f); if (s > 5) Dizz.On(t, 1.6f);
    }
    static readonly Acting.Pose Down_ = new Acting.Pose().Hip(0, 0, 0, 0).Back(-4, 0, 0, -6, 0, 0).Head(-12).Hand(.16f, 1.22f, .10f, -.16f, 1.22f, .10f).Elbow(.4f, .4f, 0, 0).Foot(.01f, .26f, -.24f, -.01f, .26f, -.24f).Tip(20, 20);
    // 두 손으로 버티다가 힘 빠진 손을 잠깐씩 쉬게 함. 한 손일 땐 다른 손이 두 배로 힘듦
    IEnumerator Long()
    {
        Goal("매달리기", "초", 10, 18, 28); me.Go(Acting.Coil, 4); yield return W(.25f); me.hop = .012f; Snd("hwik", .3f); var p0 = T.position; float side = 0, sw = 0, sv = .8f, yaw = 0; var lift = new float[2];
        void Set(float k)
        {
            // 손이 봉에 걸린 채로 어깨가 그 밑에 오게. 한 손이면 그쪽 어깨로 옮겨 가면서 몸이 살짝 돎
            me.shrug = k; var r = Quaternion.Euler(0, 90 + yaw, 0) * Quaternion.Euler(-6 - sw, 0, side * 9); var sh = new Vector3(side * .112f, .917f, .010f); float w = Mathf.Lerp(.16f, .13f, Mathf.Abs(side)), y = Mathf.Sqrt(.340f * .340f - w * w); var at = Bar(side * .16f) + new Vector3(0, -.012f, 0); var q = at - r * (sh + new Vector3(0, y, w)); T.SetPositionAndRotation(Vector3.Lerp(p0, q, k), r); me.reach = Vector3.Lerp(Bar(.16f), T.TransformPoint(new Vector3(.27f, .60f, .06f)), Ease(lift[0])); me.reach2 = Vector3.Lerp(Bar(-.16f), T.TransformPoint(new Vector3(-.27f, .60f, .06f)), Ease(lift[1])); me.reachW = me.reachW2 = k;
        }
        me.Go(Dang, 6); yield return Over(.28f, u => Set(Ease(u))); Snd("tin", .3f, .8f); t.talk.Hint("A D", "한 손 쉬기", "E", "놓기"); var f = new float[2]; float s = 0; int told = 0; bool slip = false; var held = new[] { true, true };
        while (true)
        {
            yield return null; s += dt; float mv = Pad.Move.x; if (Robot) mv = f[0] > f[1] + .12f ? 1 : f[1] > f[0] + .12f ? -1 : side > .1f ? 1 : side < -.1f ? -1 : 0; float hard = .020f + s * .0026f;
            // D를 누르면 오른손을 쉼. 몸은 왼손 밑으로
            for (int i = 0; i < 2; i++) { bool rest = i == 0 ? mv > .4f : mv < -.4f; lift[i] = Mathf.MoveTowards(lift[i], rest ? 1 : 0, dt * 6); bool h = lift[i] < .1f; if (h != held[i]) { held[i] = h; Snd(h ? "tin" : "sabak", .14f, h ? 1.1f : 1.7f); if (h) sv += .3f; } } side = Mathf.MoveTowards(side, lift[1] > .3f ? 1 : lift[0] > .3f ? -1 : 0, dt * 5.5f); yaw = Mathf.MoveTowards(yaw, side * 16, dt * 70);
            for (int i = 0; i < 2; i++) { float load = !held[i] ? 0 : held[1 - i] ? 1 : 1.9f; f[i] = Mathf.Clamp01(f[i] + (load * load * hard - (load == 0 ? .11f : 0)) * dt * 2); }
            sv += (-26 * sw * .01f - .7f * sv + Pad.Move.y * 2) * dt; sw += sv * dt * 12; float bad = Mathf.Max(f[0], f[1]); me.shake = Mathf.Max(0, bad - .5f) * .03f; if (bad > .55f) sv += R(-1, 1) * (bad - .5f) * 1.2f; Set(1); me.Go(bad > .6f ? Dang2 : Dang, 3); M.Soft(0, .25f, .6f);
            if (s > (told + 1) * 5) { told++; var pal = ChNol.Pal(T.position, 25); var w = $"{told * 5}초"; if (told % 2 == 0 && pal) Tell(pal.folk, pal.name switch { "hyun" => w + ". 내가 세고 있어.", "eun" => "벌써 " + w + "야?", "bora" => "야, 나도 " + w + "는 해!", "dong" => "팔 안 아파……?", _ => w + "! 나도 매달릴래!" }); else Say(w + "!"); } if (bad > .75f && told > 0 && Random.value < dt * .4f) Say("으으으."); if (bad >= 1) { slip = true; break; } if (Out(s, 14, .6f)) break;
        }
        M.Stop(); me.shrug = 0; me.shake = 0; Snd("tin", .25f, .6f); me.reachW = me.reachW2 = 0; T.rotation = Quaternion.Euler(0, 90, 0); yield return Fall_(slip); Beat("매달리기", Mathf.Floor(s), false, "초", 10, 18, 28); if (slip) { me.Go(Acting.Show, 3); me.See(me.Palm); yield return W(1.0f); me.Off(); }
    }
    static readonly Acting.Pose Dang = new Acting.Pose().Hip(0, 0, 0, 4).Back(-2, 0, 0, -2, 0, 0).Head(-10).Hand(.16f, 1.2f, .16f, -.16f, 1.2f, .16f).Elbow(1, 1, .2f, .2f).Foot(.01f, .03f, .02f, -.01f, .05f, -.05f).Tip(34, 34), Dang2 = new Acting.Pose().Hip(0, 0, 0, 10).Back(4, 0, 0, 4, 0, 0).Head(6).Hand(.16f, 1.2f, .16f, -.16f, 1.2f, .16f).Elbow(1, 1, .2f, .2f).Foot(.01f, .12f, .08f, -.01f, .07f, -.03f).Tip(24, 30);
}

// ── 구름사다리 ── 앞뒤로 흔들리다가 다리가 앞으로 나갈 때 A랑 D를 번갈아. 박자가 맞을수록 빨라짐. 왼쪽 단추는 두 손 놓고 두 칸 뛰기(박자가 꼭 맞아야 잡힘)
public class Gureum : Ch
{
    protected override bool Wide => true;
    static Vector3 Rung(float i, int s) => V(7.6f + s * .13f, -.8f + i * .32f, 2.02f);
    static readonly Acting.Pose Fore_ = new Acting.Pose().Hip(0, 0, 0, -8).Back(-4, 0, 0, -4, 0, 0).Head(-24).Hand(.13f, 1.2f, .16f, -.13f, 1.2f, .16f).Elbow(1, 1, .2f, .2f).Foot(.01f, .14f, .22f, -.01f, .10f, .17f).Tip(14, 18), Aft = new Acting.Pose().Hip(0, 0, 0, 2).Back(-4, 0, 0, -6, 0, 0).Head(-24).Hand(.13f, 1.2f, .16f, -.13f, 1.2f, .16f).Elbow(1, 1, .2f, .2f).Foot(.01f, .06f, -.15f, -.01f, .10f, -.20f).Tip(44, 48);
    float[] at = new float[2]; float body, lean; int fly = -1; Vector3 flyAt; bool both;
    // 어깨를 손 아래 매닮. body는 칸 단위로 지금 어깨가 있는 데
    void Set(float k, Vector3 from, float roll = 0)
    {
        me.shrug = k; var r = Quaternion.Euler(0, 180, 0) * Quaternion.Euler(-11 - lean, 0, roll); float drop = 99; for (int i = 0; i < 2; i++) { if (i == fly || both) continue; float w = (at[i] - body) * .32f; drop = Mathf.Min(drop, Mathf.Sqrt(Mathf.Max(.02f, .342f * .342f - w * w))); } if (drop > 9) drop = .325f; else hung = drop; if (both) drop = hung + dip;
        var sh = Rung(body, 0) + Vector3.down * (drop + .012f); T.SetPositionAndRotation(Vector3.Lerp(from, sh - r * new Vector3(0, .917f, .010f), k), r); for (int i = 0; i < 2; i++) { var p = i == fly || both ? flyAt + new Vector3(i == 0 ? -.13f : .13f, 0, 0) : Rung(at[i], i == 0 ? 1 : -1); if (i == 0) me.reach = p; else me.reach2 = p; if (i == fly || both) Jwin.No(me, i); else Jwin.Jap(me, i, T, T.InverseTransformPoint(p), Quaternion.Inverse(r) * new Vector3(i == 0 ? 1 : -1, 0, 0), .015f, false); } me.reachW = me.reachW2 = k;
    }
    float hung = .33f, dip;
    protected override bool Walks => false; protected override IEnumerator Do()
    {
        // 끝에 사다리 살이 막고 있어서 옆으로 들어감
        { float sx = -T.position.x > 7.6f ? 1 : -1, y = -T.position.z; var l = new System.Collections.Generic.List<Vector3>(); if (Mathf.Abs(-T.position.x - 7.6f) < .7f) l.Add(V(7.6f + sx * .78f, Mathf.Min(y, -.9f))); l.Add(V(7.6f + sx * .78f, -.62f)); yield return t.Go(stand, 180, l.ToArray()); }
        Goal("구름사다리", "초", 14, 10, 7); T.rotation = Quaternion.Euler(0, 180, 0); me.Go(Acting.Coil, 5); yield return W(.2f); var p0 = T.position; me.hop = .012f; at = new float[] { 0, 0 }; body = .25f; lean = 0; fly = -1; both = false; me.Go(Aft, 6); Snd("hwik", .35f); yield return Over(.32f, u => Set(Ease(u), p0)); Snd("tin", .3f, .8f); t.talk.Hint("A D", "번갈아 잡기", "왼쪽 단추", "두 칸 뛰기", "E", "놓기");
        // ph는 흔들림. 0이면 뒤, .5면 다리가 제일 앞으로 나간 때
        float ph = .1f, per = .92f, s = 0, tired = 0, amp = 1; int next = 0, combo = 0, done = 0; bool one = false, fell = false, end = false, creak = false; float auto = 0; int trick = 0;
        while (!end)
        {
            yield return null; s += dt; tired += dt * .028f; ph += dt / per; if (ph >= 1) { ph -= 1; combo = 0; creak = false; } float c = -Mathf.Cos(ph * 6.2832f); if (c > .92f && !creak) { creak = true; Snd(Squeak, .16f, 1.25f); } lean = c * 8 * amp; float mid = (at[0] + at[1]) * .5f; body = Mathf.Lerp(body, mid + (at[0] == at[1] ? .16f : 0) * c, 1 - Mathf.Exp(-14 * dt)); me.Go(Acting.Pose.Mix(Aft, Fore_, .5f + .5f * c), 6); me.shake = Mathf.Max(0, tired - .5f) * .03f; Set(1, p0, 0); M.Soft(0, .2f, .35f);
            float mv = Pad.Move.x; int key = mv > .4f ? 0 : mv < -.4f ? 1 : -1; bool leap = Pad.Click; float off = Mathf.Abs(ph - .5f) * per; if (Robot && off < .06f && (auto -= dt) < 0) { auto = .1f; if (++trick % 4 == 0 && Mathf.Max(at[0], at[1]) < 7.5f) leap = true; else key = next; one = false; } if (key < 0) one = false;
            if (leap)
            {
                // 두 손을 같이 놓고 앞으로 휙. 다리가 앞으로 나갈 때가 아니면 손가락만 스침
                bool good = off < .13f; float a = Mathf.Min(at[0], at[1]), z0 = body, z1 = a + 2 + (at[0] == at[1] ? -.12f : .38f); var h0 = Rung((at[0] + at[1]) * .5f, 0); bool far = Mathf.Max(at[0], at[1]) + 2 > 10; if (far) { z1 = 10; } Snd("whoosh", .5f, 1.2f); both = true; float k = 0; var h1 = Rung(far ? 10 : a + 2, 0); me.Go(Fore_, 7); while (k < 1) { yield return null; s += dt; k = Mathf.Min(1, k + dt / .30f); body = Mathf.Lerp(z0, good ? z1 : Mathf.Lerp(z0, z1, .72f), k); dip = -.03f * Mathf.Sin(k * Mathf.PI) + .05f * k * k; lean = Mathf.Lerp(11, -6, k); flyAt = Vector3.Lerp(h0, good ? h1 : Vector3.Lerp(h0, h1, .84f), Ease(k)) + Vector3.down * .13f * Mathf.Sin(k * Mathf.PI); Set(1, p0); }
                dip = 0; if (!good) { both = false; Snd("sabak", .4f, 1.4f); fell = true; tired = 2; break; }
                both = false; at[0] = at[1] = far ? 10 : a + 2; Snd("tin", .4f, .75f + .03f * at[0]); Dust(Rung(at[0], 0), 3); combo += 2; done++; next = 0; per = Mathf.Max(.60f, per - .05f); ph = .72f; creak = false; amp = 1.25f; if (combo > 5) { combo = 0; t.MeHan("이거 누가 봐야 되는데."); }
            }
            else if (key >= 0 && !one)
            {
                one = true; if (key != next && at[0] != at[1]) { continue; } float q = Mathf.Clamp01(1.3f - off / .20f); float to = Mathf.Min(10, Mathf.Max(at[0], at[1]) + 1), len = Mathf.Lerp(.44f, .24f, q), k = 0, b0 = body, from = at[key], b1 = (to + at[1 - key]) * .5f, l0 = lean; fly = key; if (q < .3f) Snd("sabak", .25f, 1.5f);
                while (k < 1) { yield return null; s += dt; k = Mathf.Min(1, k + dt / len); body = Mathf.Lerp(b0, b1, Ease(k)); lean = Mathf.Lerp(l0, -7, Ease(k)); flyAt = Vector3.Lerp(Rung(from, 0), Rung(to, 0), Ease(k)) + Vector3.down * .10f * Mathf.Sin(k * Mathf.PI); me.Go(Acting.Pose.Mix(Aft, Fore_, .5f + .4f * Mathf.Sin(k * Mathf.PI)), 6); Set(1, p0, (key == 0 ? 6 : -6) * Mathf.Sin(k * Mathf.PI)); }
                fly = -1; at[key] = to; next = 1 - key; done++; Snd("tin", .18f + .14f * q, .75f + .03f * to); tired += .03f - .035f * q; if (q > .7f) { combo++; per = Mathf.Max(.58f, per - .035f); amp = Mathf.Min(1.3f, amp + .05f); } else { combo = 0; per = Mathf.Min(.95f, per + .05f); amp = .9f; } ph = .12f; creak = false; one = !Robot; if (combo == 6) t.MeHan("아, 손바닥 까졌나 봐.");
            }
            end = Mathf.Max(at[0], at[1]) >= 10; if (tired > 1) { fell = true; break; } if (Out(s, 30)) break;
        }
        M.Stop(); me.shrug = 0; me.shake = 0; Jwin.No(me); me.reachW = me.reachW2 = 0; fly = -1; both = false; T.rotation = Quaternion.Euler(0, 180, 0); yield return Fall_(fell);
        if (fell) Say(tired > 1.5f ? "아, 손가락은 닿았는데." : "아, 손에 땀 나서."); else if (end) { Beat("구름사다리", s, true, "초", 14, 10, 7); yield return W(.7f); me.Go(Acting.Show, 3); me.See(me.Palm); yield return W(1.0f); t.MeHan("이거 손 씻어도 냄새 안 없어지는데."); me.Off(); }
    }
}

// ── 늑목 ── W S로 오르내리고 A D로 옆으로. 꼭대기에서 뛰어내리면 발이 찌릿
public class Neul : Ch
{
    protected override bool Wide => true;
    public override float Far(Vector3 who) { float x = Mathf.Clamp(who.x, -10.2f, -4.6f); return Vector2.Distance(new Vector2(x, stand.z), new Vector2(who.x, who.z)); } public override Vector3 Mark => new Vector3(Mathf.Clamp(Chueok.boy.transform.position.x, -10.2f, -4.6f), 1.35f, V(0, 7.3f).z);
    static float Snap(float y) => .28f + .21f * Mathf.Clamp(Mathf.Round((y - .28f) / .21f), 0, 10);
    protected override bool Walks => false; protected override IEnumerator Do()
    {
        var a = new Vector3(Mathf.Clamp(T.position.x, -10.1f, -4.7f), 0, stand.z); yield return t.Go(a, 180); float x = a.x, h = 0, z = V(0, 7.17f).z, s = 0; int n = 0; bool jump = false, told = false; t.talk.Hint("W S", "오르내리기", "A D", "옆으로 가기", "왼쪽 단추", "뛰어내리기"); me.hop = .012f; h = .02f; float ph = 0;
        while (true)
        {
            yield return null; s += dt; var m = Pad.Move; if (Robot) m = new Vector2(s > 2.4f && s < 3.4f ? 1 : 0, s < 2.6f ? 1 : 0); h = Mathf.Clamp(h + m.y * .95f * dt, 0, 1.55f); x = Mathf.Clamp(x - m.x * .6f * dt, -10.2f, -4.6f); ph += (Mathf.Abs(m.y) * .95f + Mathf.Abs(m.x) * .6f) * dt; int k = (int)(ph / .21f); if (k != n) { n = k; Snd("tin", .18f, .8f + h * .12f); } float up = k % 2 == 0 ? 1 : -1; T.SetPositionAndRotation(new Vector3(x, h, z), Quaternion.Euler(0, 180, 0)); float ry = Snap(h + 1.02f + up * .09f), ly = Snap(h + 1.02f - up * .09f), fr = Snap(h + .14f - up * .08f) + .024f - h, fl = Snap(h + .14f + up * .08f) + .024f - h; float bz = V(0, 7.38f).z; Grab(new Vector3(x - .16f, ry, bz), new Vector3(x + .16f, ly, bz)); me.Go(new Acting.Pose().Hip(0, 0, -.02f, 4).Back(-2, 0, 0, -2, 0, 0).Head(-10).Foot(.04f, Mathf.Clamp(fr, 0, .34f), .12f, -.04f, Mathf.Clamp(fl, 0, .34f), .12f).Tip(10, 10).Elbow(1.2f, 1.2f, .3f, .3f), 6);
            if (h > 1.5f && !told) { told = true; t.MeHan("여기서 우리 집 베란다 보인다."); } if (h > .3f && (Pad.Click || Robot && s > 4.4f)) { jump = true; break; } if (h < .01f && m.y < -.2f || Out(s, 99)) break;
        }
        me.reachW = me.reachW2 = 0; var p = T.position; if (jump) { float top = p.y; Snd("hwik", .5f); T.rotation = Quaternion.Euler(0, 0, 0); me.Go(new Acting.Pose().Hip(0, 0, 0, 6).Hand(.34f, 1.0f, .04f, -.34f, 1.0f, .04f).Foot(.04f, .12f, .08f, -.04f, .14f, .02f).Tip(10, 16), 6); var v = new Vector3(0, 1.4f, 1.9f); while (p.y > 0 || v.y > 0) { yield return null; v.y -= 9.8f * dt; p += v * dt; p.y = Mathf.Max(0, p.y); T.position = p; } yield return Land(p, top > 1 ? 1 : .5f); if (top > 1.1f) { me.Go(Dip, 4); t.MeHan("아, 발바닥. 나 왜 뛰었지."); yield return Over(1.0f, u => T.position = p + new Vector3(Mathf.Sin(u * 90) * .008f * (1 - u), 0, 0)); me.Off(); } } else { yield return Over(.3f, u => T.position = Vector3.Lerp(p, new Vector3(x, 0, stand.z), Ease(u))); }
    }
}

// ── 타이어 ── 줄지어 묻힌 타이어를 말뚝박기하듯 넘음. 타이어 바로 앞에서 눌러야 함
public class Tire : Ch
{
    protected override bool Wide => true; public int dir; protected override IEnumerator Do()
    {
        float x0 = -stand.x, y = -stand.z, first = -transform.position.x; T.rotation = Quaternion.Euler(0, -90, 0); t.talk.Hint("왼쪽 단추", "뛰어넘기", "E", "그만"); float x = x0, v = 0, s = 0; int i = 0, good = 0; float lead = Random.Range(.05f, .16f);
        while (i < 4)
        {
            yield return null; s += dt; v = Mathf.MoveTowards(v, 2.3f + good * .22f, 5 * dt); x += v * dt; T.position = V(x, y); b.speed = v; b.dash = .4f; float tx = first + i * .82f, gap = tx - .16f - x; bool press = Pad.Click || Robot && gap < lead + .06f && !(dir != 0 && i == 2); if (Out(s, 99)) { b.speed = 0; T.position = V(x, y - .5f); yield break; }
            if (press && gap < .42f && gap > .0f)
            {
                bool nice = gap < .24f; b.speed = 0; b.dash = 0; me.Go(new Acting.Pose().Hip(0, .06f, .06f, 30).Back(14, 0, 0, 10, 0, 0).Head(-18).Foot(.20f, .26f, .10f, -.20f, .26f, .10f).Tip(10, 10, 30, -30), 9); me.hop = .012f; var top = V(tx, y, .45f); float xa = x, xb = tx + .40f; Snd("teok", .5f, .9f + good * .08f); yield return Over(.40f - good * .02f, u => { T.position = V(Mathf.Lerp(xa, xb, u), y, .30f * Mathf.Sin(u * Mathf.PI)); Grab(top + new Vector3(0, 0, -.07f), top + new Vector3(0, 0, .07f), u < .55f ? 1 : 0); }); me.reachW = me.reachW2 = 0; me.hop = 0; me.Off(); x = xb; i++; good = nice ? good + 1 : 0; Dust(T.position, 6); Snd("tok", .35f, .7f); lead = Random.Range(.05f, .16f);
            }
            else if (gap <= .0f) { b.speed = 0; b.dash = 0; T.position = V(tx - .34f, y); Snd("teok", .5f, .8f); var fw = T.forward; T.position += new Vector3(0, 0, .52f); yield return Tumble(fw * 1.5f + Vector3.up * .8f, true, "으악!", "어어!"); Say("아, 무릎.", "바지 안 찢어졌지?"); yield break; }
        }
        b.speed = 0; b.dash = 0; me.Go(Acting.Cheer, 4); Snd("tok", .5f, .6f); Dust(T.position, 14); if (good >= 4) t.MeHan("나 뜀틀은 못 넘는데 이건 되네."); yield return W(.7f); me.Off();
    }
}

// ── 토관 ── 기어 들어가서 소리 지르면 웅웅 울림
public class Togwan : Ch
{
    protected override bool Wide => true;
    static readonly Acting.Pose Crawl1 = new Acting.Pose().Hip(0, -.26f, -.16f, 72).Back(4, 0, 0, 2, 0, 0).Head(-52).Hand(.12f, .05f, .52f, -.12f, .05f, .34f).Elbow(.4f, .4f, .6f, .6f).Foot(.03f, .03f, -.34f, -.03f, .03f, -.20f).Tip(80, 80), Crawl2 = new Acting.Pose().Hip(0, -.26f, -.16f, 72).Back(4, 0, 0, 2, 0, 0).Head(-52).Hand(.12f, .05f, .34f, -.12f, .05f, .52f).Elbow(.4f, .4f, .6f, .6f).Foot(.03f, .03f, -.20f, -.03f, .03f, -.34f).Tip(80, 80), In = new Acting.Pose().Hip(0, -.40f, -.04f, 0).Back(18, 0, 0, 14, 0, 0).Head(-6).Hand(.12f, .24f, .26f, -.12f, .24f, .26f).Elbow(1.2f, 1.2f, .2f, .2f).Foot(.03f, .06f, .26f, -.03f, .06f, .26f).Tip(0, 0);
    protected override IEnumerator Do()
    {
        IEnumerator Crawl(float a, float c) { float k = 0, len = Mathf.Abs(c - a); int n = 0; me.Go(Crawl1, 4); yield return W(.25f); while (k < 1) { yield return null; k = Mathf.Min(1, k + dt * .85f / len); int q = (int)(k * len / .26f); if (q != n) { n = q; me.Go(q % 2 == 0 ? Crawl1 : Crawl2, 5); Snd("sabak", .25f, .8f); } float x = Mathf.Lerp(a, c, k); T.position = V(x, -4.25f, x > -6.3f && x < -3.9f ? .05f : 0); } }
        var home = t.cam.dist; yield return Crawl(-6.72f, -5.05f); me.Go(In, 4); float face = -90, s = 0; var side = V(-5.05f, -5.9f, .75f); t.cam.shot = new Pose(V(-6.95f, -4.75f, .62f), Quaternion.LookRotation(V(-5.0f, -4.22f, .52f) - V(-6.95f, -4.75f, .62f))); t.cam.shotFov = 46; t.cam.shooting = true; t.talk.low = true; yield return Over(.4f, u => T.rotation = Quaternion.Euler(0, Mathf.LerpAngle(-90, 60, Ease(u)), 0)); t.talk.Hint("왼쪽 단추", "소리 지르기", "E", "나가기"); int n2 = 0; float cd = 0, last = 0;
        while (true) { yield return null; s += dt; cd -= dt; if ((Pad.Click || Robot && s > .8f && n2 < 2) && cd <= 0) { cd = 1.5f; n2++; me.Kick(9, -3); float f = new[] { 330f, 392f, 294f }[n2 % 3]; Snd(Voice("울림" + n2 % 3, 2.6f, f, 0, .56f), .9f); StartCoroutine(Echo(new[] { "아아아!", "야아!", "우우우!" }[n2 % 3])); last = s; } if (n2 == 3 && s - last > 1.6f) { n2++; t.MeHan("이거 밖에서 다 들렸겠다."); } if (Out(s, 4.6f)) break; }
        t.cam.shooting = false; t.talk.low = false; yield return Over(.3f, u => T.rotation = Quaternion.Euler(0, Mathf.LerpAngle(60, -90, Ease(u)), 0)); yield return Crawl(-5.05f, -3.45f); me.Go(Acting.Stand, 4); yield return W(.3f); me.Off(); if (Random.value < .4f) t.MeHan("이 바지 엄마가 오늘 빨아 준 건데.");
    }
    IEnumerator Echo(string w) { t.talk.low = true; Say(w); yield return W(.55f); if (!mine) yield break; Say(w.TrimEnd('!') + "..."); yield return W(.6f); if (mine) Say(w.Substring(w.Length > 3 ? 1 : 0).TrimEnd('!') + "..."); }
}

// ── 흔들 말 ── 용수철 위에 얹힌 말. 앞뒤로 마구 흔듦
public class Mok : Ch
{
    protected override bool Wide => true;
    Transform horse, spring; Vector2 a, v; Vector3 c; const float Up = .235f;
    void Start() { c = transform.position; spring = Chu("sprs", transform); spring.localPosition = Vector3.down * .10f; spring.rotation = Quaternion.identity; horse = Chu("sprh", transform); transform.rotation = Quaternion.identity; Wall(c + Vector3.up * .4f, new Vector3(.36f, .8f, .9f)); Tilt(); }
    void Tilt() { var r = Quaternion.Euler(a.y, 0, -a.x); var top = c + new Vector3(a.x * .004f, .235f, a.y * .004f); horse.SetPositionAndRotation(top - r * Vector3.up * .0f, r); horse.position = c + r * new Vector3(0, Up, 0) + new Vector3(a.x, 0, a.y) * .0022f; spring.localRotation = Quaternion.Slerp(Quaternion.identity, r, .5f); }
    void Update() { if (mine) return; if (a.sqrMagnitude < .001f && v.sqrMagnitude < .01f) return; Step(Vector2.zero, .9f); }
    void Step(Vector2 f, float damp) { v += (f * 900 - a * 62 - v * damp) * dt; a += v * dt; if (a.magnitude > 34) { a = a.normalized * 34; v *= -.3f; } Tilt(); }
    protected override IEnumerator Do()
    {
        yield return t.Go(stand, 90); var p0 = T.position; Vector3 Seat() => horse.TransformPoint(new Vector3(0, .435f, .0f)); void On() { me.Go(Astride(.2f, .1f, -a.y * .5f).Foot(.085f, .178f, .045f, -.085f, .178f, .045f).Tip(4, 4, 20, -20), 7); Ride(Seat(), horse.rotation, 0); Grab(horse.TransformPoint(new Vector3(.13f, .545f, .245f)), horse.TransformPoint(new Vector3(-.13f, .545f, .245f))); }
        yield return Over(.4f, u => { On(); T.position = Vector3.Lerp(p0, T.position, Ease(u)) + Vector3.up * .15f * Mathf.Sin(u * Mathf.PI); T.rotation = Quaternion.Slerp(Quaternion.Euler(0, 90, 0), T.rotation, Ease(u)); }); Snd(Squeak, .4f, .6f); t.talk.Hint("W S", "흔들기", "E", "내리기"); float s = 0, big = 0; Vector2 mouse = Vector2.zero; bool told = false; float was = 0;
        while (true) { yield return null; s += dt; var d = Pad.Stroke() * 14; mouse = Vector2.ClampMagnitude(mouse * Mathf.Exp(-5 * dt) + d, 1); var f = Vector2.ClampMagnitude(Pad.Move + mouse, 1); if (Robot) f = new Vector2(.1f, Mathf.Sign(v.y + .01f)); Step(f, 1.6f); On(); if (was * v.y < 0 && Mathf.Abs(a.y) > 8) Snd(Squeak, Mathf.Clamp01(Mathf.Abs(a.y) / 45), .55f + Mathf.Abs(a.y) * .006f); was = v.y; big = Mathf.Max(big, a.magnitude); if (big > 32 && !told) { told = true; Say("이랴!", "으하하하!"); } if (Out(s, 6)) break; }
        me.reachW = me.reachW2 = 0; me.hop = 0; me.Off(); var q = T.position; var r0 = T.rotation; yield return Over(.4f, u => { T.position = Vector3.Lerp(q, stand, Ease(u)) + Vector3.up * .12f * Mathf.Sin(u * Mathf.PI); T.rotation = Quaternion.Slerp(r0, Quaternion.identity, Ease(u)); });
    }
}

// ── 수돗가 ── 꼭지 틀고 입 대고 마시기, 손가락으로 막아서 물 뿌리기
public class Sudo : Ch
{
    Transform body; readonly Transform[] tap = new Transform[2]; Transform jet; float open; AudioSource run; float fan; readonly LineRenderer[] bow = new LineRenderer[5];
    void Start() { var c = transform.position; transform.rotation = Quaternion.identity; body = Chu("sudo", transform); body.localScale = new Vector3(1, .92f, 1); for (int i = 0; i < 2; i++) { tap[i] = Chu("kok", transform); tap[i].localPosition = new Vector3(i == 0 ? -.32f : .32f, .655f, -.09f); } Wall(c + new Vector3(0, .43f, -.20f), new Vector3(1.34f, .9f, .22f)); Wall(c + new Vector3(0, .11f, .12f), new Vector3(1.40f, .24f, .62f)); jet = new GameObject("물줄기").transform; jet.SetParent(transform, false); jet.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Rod; var r = jet.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = Water_; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; jet.gameObject.SetActive(false); run = Loop(Ch.Water); }
    static Material wm; static Material Water_ { get { if (!wm) { wm = new Material(Stuff.One.filmMat); wm.SetColor("_BaseColor", new Color(.80f, .92f, 1, .42f)); } return wm; } } Vector3 Mouth_ => transform.TransformPoint(new Vector3(-.32f, .588f, .045f));
    void Update()
    {
        bool on = open > .02f; if (jet.gameObject.activeSelf != on) { jet.gameObject.SetActive(on); if (on) run.Play(); else run.Stop(); } if (!on) return; run.volume = open * .55f; run.pitch = 1 + fan * .5f; float top = Mouth_.y, bot = .10f, len = (top - bot) * (1 - fan); jet.position = Mouth_ - Vector3.up * len / 2 + new Vector3(Mathf.Sin(Time.time * 31), 0, Mathf.Sin(Time.time * 27)) * .0015f; jet.localScale = new Vector3(.013f * (.7f + .3f * open), len / 2, .013f * (.7f + .3f * open)); if (fan < .5f && Random.value < dt * 60) Spray(new Vector3(jet.position.x, bot + .01f, jet.position.z), Vector3.up * .9f, .5f, 1, .018f, .3f, new Color(.9f, .97f, 1, .8f), true);
    }
    protected override IEnumerator Do()
    {
        var a = V(12.05f, 8.86f); yield return t.Go(a, 180); var k = tap[0].position + Vector3.up * .03f; me.Go(Dip, 4); yield return Hand(k, .25f); Snd(Squeak, .3f, 1.4f); yield return Over(.4f, u => { tap[0].rotation = Quaternion.Euler(0, 200 * u, 0); me.reach = k + new Vector3(Mathf.Cos(u * 6) * .02f, 0, Mathf.Sin(u * 6) * .02f); open = u; }); yield return Drop(.2f); Shot(transform.position + new Vector3(-.15f, .78f, .25f), -1.7f, -1.15f, .42f, 44); t.talk.Hint("E", "마시기", "왼쪽 단추", "물 뿌리기", "Esc", "잠그기"); float s = 0, wet = 0; int drink = 0; Vector2 aim = Vector2.zero; bool rain = false, shot = false; var drinkP = new Acting.Pose().Hip(-.03f, -.16f, -.05f, 44).Back(20, 0, 6, 12, 0, 8).Head(-34, 0, 34).Hand(.18f, .62f, .30f, -.20f, .56f, .28f).Elbow(1, 1, .5f, .5f).Foot(.05f, 0, 0, -.05f, 0, .02f).Tip(0, 0, 12, -12);
        while (true)
        {
            yield return null; s += dt; bool cover = Pad.Hit || Robot && s > 3.2f && s < 7.5f; if ((Pad.Use || Robot && drink == 0 && s > .4f) && !cover) { drink++; me.Go(drinkP, 4); yield return W(.45f); fan = .15f; Snd("splash", .2f, 1.4f); for (int i = 0; i < 4; i++) { yield return W(.22f); Snd("jjuk", .30f, 1.2f); if (Random.value < .6f) Spray(Mouth_ + Vector3.down * .08f, Vector3.down * .3f, .5f, 4, .014f, .4f, new Color(.9f, .97f, 1, .8f), true); } fan = 0; me.Off(); yield return W(.2f); Say(drink == 1 ? new[] { "물에서 쇠 맛 나." } : new[] { "배에서 물 소리 난다.", "콧구멍으로 들어갔어." }); s = Mathf.Max(s, 2.4f); }
            fan = Mathf.MoveTowards(fan, cover ? 1 : 0, dt * 5); if (cover) { me.Go(Reach_, 4); me.reach = Mouth_ + Vector3.down * .01f; me.reachW = 1; aim = Vector2.ClampMagnitude(aim + Pad.Stroke() * 9 + Pad.Move * dt * 1.5f, 1); if (Robot) aim = new Vector2(Mathf.Sin(s * 1.4f) * .7f, .5f); wet += dt; var dir = Flat(new Vector2(aim.x * 2.4f, 0)) + new Vector3(0, 2.3f + aim.y * 1.4f, .5f); int n = (int)(dt * 420 + Random.value); for (int i = 0; i < n; i++) Spray(Mouth_, dir * R(.75f, 1.15f), .38f, 1, .026f, .9f, new Color(.93f, .98f, 1, .85f), true); if (Random.value < dt * 10) Spray(Mouth_ + dir * .16f, dir * .3f, .3f, 1, .22f, .5f, new Color(.95f, .98f, 1, .06f), false); if (wet > 2.2f && !rain) { rain = true; StartCoroutine(Rainbow(dir)); t.MeHan("어, 무지개! 야, 이것 좀 봐!"); } } else if (me.reachW > 0) { me.reachW = Mathf.MoveTowards(me.reachW, 0, dt * 5); if (me.reachW == 0) me.Off(); }
            if (s > .4f && Pad.Back || Robot && s > 8.5f) break; if (s > .4f && Pad.Move.sqrMagnitude > .3f && !cover && wet < .01f && s > 1.2f && Pad.Move.y < -.5f) break;
        }
        Unshot(); me.Go(Dip, 4); yield return Hand(k, .25f); Snd(Squeak, .3f, 1.2f); yield return Over(.35f, u => { tap[0].rotation = Quaternion.Euler(0, 200 * (1 - u), 0); open = 1 - u; }); open = 0; yield return Drop(.2f); me.Off(); if (wet > 3) t.MeHan("엄마한테 땀이라 그래야지."); for (int i = 0; i < 3; i++) { yield return W(.35f); Snd("tok", .12f, 2.2f); }
    }
    static readonly Acting.Pose Reach_ = new Acting.Pose().Hip(0, -.12f, -.02f, 38).Back(14, 0, 0, 10, 0, 0).Head(-24).Hand(.10f, .60f, .34f, -.20f, .50f, .22f).Elbow(1.2f, 1, .3f, .5f).Foot(.05f, 0, 0, -.05f, 0, .02f).Tip(0, 0, 12, -12);
    IEnumerator Rainbow(Vector3 dir)
    {
        var g = new GameObject("무지개").transform; var col = new[] { new Color(1, .25f, .2f), new Color(1, .75f, .2f), new Color(.35f, .95f, .4f), new Color(.3f, .6f, 1), new Color(.65f, .35f, 1) }; var ls = new LineRenderer[5]; var o = Mouth_ + new Vector3(0, .35f, .25f); var ax = Flat(Vector2.right); for (int i = 0; i < 5; i++) { var l = new GameObject("띠").AddComponent<LineRenderer>(); l.transform.SetParent(g); l.sharedMaterial = Stuff.One.puffMat; l.widthMultiplier = .055f; l.positionCount = 24; l.numCapVertices = 2; l.textureMode = LineTextureMode.Stretch; for (int j = 0; j < 24; j++) { float a = Mathf.PI * (.06f + .88f * j / 23f), r = .74f - i * .034f; l.SetPosition(j, o + ax * Mathf.Cos(a) * r + Vector3.up * (Mathf.Sin(a) * r - .35f)); } ls[i] = l; }
        float s = 0; float v = 0; while (s < 6 && (v > 0 || s < 1)) { yield return null; s += dt; v = Mathf.MoveTowards(v, fan > .5f ? .34f : 0, dt * .5f); for (int i = 0; i < 5; i++) { var c = col[i]; c.a = v; ls[i].startColor = ls[i].endColor = c; } } Destroy(g.gameObject);
    }
}

// ── 두꺼비집 ── 왼손 묻고 오른손으로 다짐. 손을 살살 빼면 굴이 남고, 확 빼면 무너짐
public class Dukkeobi : Ch
{
    Mesh g; MeshRenderer r; Vector3[] v; Vector2[] uv; const int N = 34; const float S = .58f; float h, dent, hole, ruin; Transform mouth; readonly float[] bump = new float[N * N];
    void Start()
    {
        transform.rotation = Quaternion.identity; g = new Mesh(); v = new Vector3[N * N]; uv = new Vector2[N * N]; var tr = new int[(N - 1) * (N - 1) * 6]; int k = 0; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { uv[j * N + i] = new Vector2(i, j) / (N - 1) * .55f; bump[j * N + i] = Mathf.PerlinNoise(i * .37f, j * .37f) * .5f + Random.value * .25f; if (i < N - 1 && j < N - 1) { int a = j * N + i; tr[k++] = a; tr[k++] = a + N; tr[k++] = a + 1; tr[k++] = a + 1; tr[k++] = a + N; tr[k++] = a + N + 1; } } Shape(); g.triangles = tr; g.uv = uv; g.colors = System.Array.ConvertAll(v, _ => new Color(.35f, .5f, .5f, 1)); var o = new GameObject("모래집"); o.transform.SetParent(transform, false); o.AddComponent<MeshFilter>().sharedMesh = g; r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = Stuff.One.sandMat; o.SetActive(false); g.RecalculateNormals(); g.RecalculateTangents();
        mouth = Lump(new Color32(52, 38, 26, 255), new Vector3(.115f, .10f, .05f), false, 0, transform); mouth.gameObject.SetActive(false);
    }
    // 앞(-z... 주인공 쪽)이 z+
    void Shape() { for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float x = (i / (N - 1f) - .5f) * S, z = (j / (N - 1f) - .5f) * S, q = new Vector2(x / .165f, z / .145f).magnitude, y = h * Mathf.Exp(-q * q * q * .9f); y -= y * dent * .10f * Mathf.Max(0, 1 - q); float lane = Mathf.Exp(-x * x / .0022f) * Mathf.Clamp01((z + .02f) / .12f); y = Mathf.Lerp(y, y * .25f + bump[j * N + i] * .012f, ruin * (.45f + .55f * lane)); y += (bump[j * N + i] - .3f) * .022f * Mathf.Clamp01(h * 12) * Mathf.Exp(-q * q * .35f); if (q > 1.35f) y -= .012f; v[j * N + i] = new Vector3(x, y - .004f, z); } g.vertices = v; g.RecalculateNormals(); g.RecalculateBounds(); }
    protected override IEnumerator Do()
    {
        h = .02f; dent = hole = ruin = 0; mouth.gameObject.SetActive(false); r.gameObject.SetActive(true); Shape(); yield return Squat_(transform.position, .37f); Shot(transform.position + Vector3.up * .22f - T.forward * .12f, 1.15f, .85f, .70f, 44); yield return W(.35f); var c = transform.position; Vector3 left = c + new Vector3(0, .02f, .10f), in0 = c + new Vector3(.0f, .025f, .03f); me.reach2 = left; yield return Over(.3f, u => { me.reach2 = Vector3.Lerp(left + Vector3.up * .15f, in0, Ease(u)); me.reachW2 = Ease(Mathf.Min(1, u * 2)); }); t.talk.Hint("왼쪽 단추", "모래 두드리기"); string[] song = { "두껍아 두껍아", "헌 집 줄게", "새 집 다오" }; float s = 0, cd = 0, auto = 0; int pat = 0; Vector3 rh = c + new Vector3(-.12f, .22f, .06f); me.reach = rh; me.reachW = 1;
        while (pat < 12)
        {
            yield return null; s += dt; cd -= dt; auto -= dt; if ((Pad.Click || Robot && auto < 0) && cd <= 0) { auto = .32f; cd = .2f; pat++; float a = R(0, 6.28f), d = R(.02f, .11f); var to = c + new Vector3(Mathf.Cos(a) * d, h * .9f + .015f, Mathf.Sin(a) * d); bool pour = pat <= 6; float h0 = h, h1 = pour ? h + .025f : h + .001f; if (pour) Spray(to + Vector3.up * .10f, Vector3.down * .4f, .12f, 30, .012f, .3f, new Color(.80f, .68f, .47f, 1), true); yield return Over(.08f, u => me.reach = Vector3.Lerp(rh, to, u)); Snd(pour ? "sarak" : "slap", pour ? .5f : .28f, pour ? .9f : .7f + pat * .02f); dent = 1; yield return Over(.1f, u => { h = Mathf.Lerp(h0, h1, u); dent = 1 - u; Shape(); }); yield return Over(.07f, u => me.reach = Vector3.Lerp(to, rh, u)); if (pat % 4 == 1 && pat / 4 < 3) Say(song[pat / 4]); } if (s > .5f && Pad.Back) { yield return End_(); yield break; }
        }
        t.talk.Hint("S", "살살 빼기", "마우스", "살살 당기기"); yield return W(.3f); t.MeHan("숨 참고 해야 돼."); float x = 0, v1 = 0, risk = 0; while (x < 1 && risk < 1) { yield return null; float pull = Mathf.Max(0, -Pad.Move.y) * .55f + Mathf.Max(0, Pull(me.reach2, Vector3.forward, .4f)) / .20f / Mathf.Max(dt, .004f); if (Robot) pull = .3f; v1 = Mathf.Lerp(v1, pull, 1 - Mathf.Exp(-9 * dt)); x += v1 * dt; risk = Mathf.MoveTowards(risk, v1 > .85f ? 1 : 0, dt * (v1 > .85f ? 3.0f : .9f)); me.reach2 = in0 + new Vector3(0, .012f * Mathf.Sin(x * 9), x * .20f) + Random.insideUnitSphere * .003f * risk; if (v1 > .1f && Random.value < dt * 24) Spray(c + new Vector3(R(-.05f, .05f), h * .6f, .12f), Vector3.zero, .15f, 2, .009f, .3f, new Color(.80f, .68f, .47f, 1), true); }
        if (risk >= 1) { Snd("sarak", .8f, .7f); Spray(c + Vector3.up * h * .7f, Vector3.down * .2f, .5f, 90, .014f, .5f, new Color(.80f, .68f, .47f, 1), true); yield return Over(.3f, u => { ruin = u; Shape(); }); Say("아, 두꺼비 깔렸다.", "모래가 너무 말랐나."); yield return W(.8f); } else { Snd("sabak", .3f, 1.2f); mouth.gameObject.SetActive(true); mouth.position = c + new Vector3(0, .038f, .125f); mouth.localRotation = Quaternion.Euler(-28, 0, 0); me.reachW2 = 0; Say("두꺼비야, 이제 들어와.", "여기 밟지 마. 두꺼비 집이야."); me.See(mouth.position); yield return W(1.3f); }
        yield return End_();
    }
    IEnumerator End_() { Unshot(); yield return Drop(.25f); Snd("clap", .25f, 1.2f); me.Off(); yield return W(.3f); word = "다시 짓기"; }
}
