using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 놀이터 기구들. 뺑뺑이, 그네, 미끄럼틀, 시소, 철봉, 구름사다리, 늑목, 타이어, 토관, 스프링 목마, 수돗가, 두꺼비집. 풀이랑 벌레는 ChPul.cs
public static class ChNol
{
    static Vector3 V(float x, float y, float z = 0) => Ch.V(x, y, z);
    public static void Lay(Toucher t)
    {
        var f = Chueok.Find("nolA"); if (f)
        {
            bool Board(Vector3 p, float x, float a) { float dy = -p.z - .2f, dz = p.y - .59f; if (Mathf.Abs(-p.x - x) > .16f) return false; float u = Mathf.Cos(a) * dy + Mathf.Sin(a) * dz, w = -Mathf.Sin(a) * dy + Mathf.Cos(a) * dz; return Mathf.Abs(u) < 1.57f && w > -.027f && w < .26f; }
            var c = Stuff.Carve(f, p => { float x = -p.x - 3.6f, y = -p.z - 2.9f; return x * x + y * y < 1.3f && p.y > .10f; }, p => Board(p, -9.0f, .20f), p => Board(p, -8.2f, -.20f), p => Board(p, -7.4f, .20f));
            if (c != null) { var g = Ch.Put<Baeng>("뺑뺑이 돌리기", V(3.6f, 2.9f), V(3.6f, 1.56f), .55f, 1.25f); g.globe = Pivot(c[0], V(3.6f, 2.9f)); for (int i = 0; i < 3; i++) { float x = -9.0f + i * .8f; var s = Ch.Put<Siso>("시소 타기", V(x, 1.42f, .3f), V(x, 2.15f), .42f, .55f); s.board = Pivot(c[1 + i], V(x, .2f, .52f)); s.board.localScale = new Vector3(.72f, 1, 1); s.a0 = i == 1 ? -.2f : .2f; s.x = x; } }
        }
        foreach (int i in new[] { 0, 1 }) { var q = GameObject.Find("그네" + i); if (!q) continue; var p = q.transform.position; var g = Ch.Put<Geune>("그네 타기", new Vector3(p.x, .43f, p.z), new Vector3(p.x, 0, p.z + .34f), .6f, .5f); g.rope = q.transform; g.face = 0; }
        { var s = Ch.Put<Mikkeum>("미끄럼틀", V(-.8f, 7.25f, .9f), V(-.8f, 7.66f), .6f, .5f); s.up = false; s = Ch.Put<Mikkeum>("거꾸로 올라가기", V(-.8f, 3.5f, .3f), V(-.8f, 3.02f), .55f, .5f); s.up = true; }
        for (int i = 0; i < 3; i++) { float y = i == 0 ? -4.52f : -4.85f + i * 1.5f, z = new[] { .93f, 1.23f, 1.58f }[i]; var s = Ch.Put<Cheol>(new[] { "앞돌기", "거꾸로 매달리기", "오래 매달리기" }[i], V(-11.4f, y, z), V(-11.12f, y), .55f, .16f); s.z = z; s.kind = i; }
        Ch.Put<Gureum>("구름사다리", V(7.6f, -.64f, 1.3f), V(7.6f, -.62f), .95f, .3f); Ch.Put<Neul>("늑목 올라가기", V(7.4f, 7.4f, 1.1f), V(7.4f, 7.02f), .45f, .3f);
        Ch.Put<Tire>("타이어 넘기", V(-11.2f, -5.2f, .3f), V(-12.25f, -5.2f), .6f, .5f).dir = 1; var tr = Ch.Put<Tire>("타이어 넘기", V(5.95f, 4.7f, .3f), V(4.95f, 4.7f), .6f, .5f); tr.dir = 1; Ch.Put<Togwan>("토관 들어가기", V(-6.3f, -4.25f, .4f), V(-6.72f, -4.25f), .7f, .6f).face = -90;
        Ch.Put<Mok>("흔들 말", V(.65f, 9.0f), V(1.15f, 8.85f), .7f, .95f); Ch.Put<Sudo>("물 틀기", V(11.75f, 9.45f), V(11.75f, 8.78f), .75f, .95f).face = 180; Ch.Put<Dukkeobi>("두꺼비집 짓기", V(-3.0f, 5.9f), V(-3.0f, 5.45f), .6f, .3f).face = 180;
        // 풀이랑 벌레
        Pul.Lay("mind", V(2.4f, 9.35f), V(-12.3f, 6.9f), V(9.2f, 9.3f)); Pul.Lay("clov", V(-6.4f, 9.3f), V(12.3f, 1.6f)); Pul.Lay("salv", V(6.9f, 9.45f), V(-9.4f, 9.35f)); Pul.Lay("aca", V(-10.2f, 7.55f)); Pul.Lay("fox", V(12.4f, -1.4f), V(-12.4f, 1.5f)); Beolle.Lay("bug", V(-3.7f, -5.35f)); Beolle.Lay("ant", V(3.0f, 8.3f)); Beolle.Lay("mudang", V(7.6f, 9.5f));
        // 굴러다니는 것
        if (!Iyagi.one) { var ball = Loose.Make("고무공", Ball(new Color32(214, 64, 52, 255), .17f), V(-4.6f, 1.2f), .18f, true, .78f); ball.snd = "tong"; ball.kick = 1.25f; ball.force = 7; ball.two = true; Loose.Make("우유갑", Stuff.One.Make("milk"), V(1.9f, -6.9f), .06f).snd = "tagak"; }
    }
    public static Transform Ball(Color32 c, float d) { var g = new GameObject("공").transform; g.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Ball; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(c, .35f); g.localScale = Vector3.one * d; return g; }
    static Transform Pivot(Transform g, Vector3 at) { var p = new GameObject(g.name + " 축").transform; p.position = at; g.SetParent(p, true); return p; }
    // 가까이 있는 동네 친구
    public static Acting Pal(Vector3 at, float far, params int[] who) { var tte = Object.FindAnyObjectByType<Tte>(); if (!tte || tte.pals == null) return null; Acting best = null; float d = far; for (int i = 0; i < tte.pals.Length; i++) { if (who.Length > 0 && System.Array.IndexOf(who, i) < 0 || !tte.pals[i]) continue; float q = Vector3.Distance(tte.pals[i].transform.position, at); if (q < d) { d = q; best = tte.pals[i]; } } return best; }
    // 친구가 걸어감
    public static IEnumerator Stroll(Acting a, Vector3 to, float yaw, float v = 1.6f, float quit = 6)
    {
        var f = a.folk; float s = 0, sp = 0; to.y = 0; var T = a.transform; while ((to - T.position).magnitude > .05f && s < quit) { float dt = Time.deltaTime; s += dt; var d = to - T.position; d.y = 0; sp = Mathf.MoveTowards(sp, Mathf.Clamp(d.magnitude * 4, .3f, v), 6 * dt); T.position = Vector3.MoveTowards(new Vector3(T.position.x, 0, T.position.z), to, sp * dt); f.speed = sp; if (d.sqrMagnitude > .01f) T.rotation = Quaternion.RotateTowards(T.rotation, Quaternion.LookRotation(d), 520 * dt); yield return null; }
        T.position = to; f.speed = 0; for (float u = 0; u < .3f; u += Time.deltaTime) { T.rotation = Quaternion.RotateTowards(T.rotation, Quaternion.Euler(0, yaw, 0), 700 * Time.deltaTime); yield return null; } T.rotation = Quaternion.Euler(0, yaw, 0);
    }
}

// ── 뺑뺑이 ── 옆에서 밀고 뛰다가 올라탐. 매달려 몸을 당기면 빨라지고 내밀면 느려짐. 많이 돌면 내려서 비틀거림
public class Baeng : Ch
{
    protected override bool Wide => true;
    public Transform globe; float w, ang, tick, total; Acting pal; float palA; bool palOn; Vector3 palHome; float palYaw; const float R0 = 1.38f, R1 = 1.17f, Up = .535f, TAU = Mathf.PI * 2;
    public override float Far(Vector3 who) { var d = who - transform.position; d.y = 0; return Mathf.Abs(d.magnitude - R0); } public override Vector3 Mark { get { var d = Chueok.boy.transform.position - transform.position; d.y = 0; return transform.position + d.normalized * 1.0f + Vector3.up * 1.25f; } }
    protected override bool Walks => false; Vector3 On(float a, float r, float y) => transform.position + new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r); static float Yaw_(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
    void Update()
    {
        w *= Mathf.Exp(-(mine ? .15f : .55f) * dt); if (Mathf.Abs(w) < .02f && !mine) w = 0; ang += w * dt; if (globe) globe.rotation = Quaternion.Euler(0, -ang * Mathf.Rad2Deg, 0); tick += Mathf.Abs(w) * dt; if (tick > 2.6f) { tick = 0; if (Chueok.boy && w > .3f) Sfx.Play(Chueok.boy.ear, Squeak, Mathf.Clamp01(w * .10f), .62f + w * .05f); }
        if (palOn && pal) Rider(pal, palA + ang, .2f + .3f * Mathf.Sin(Time.time * .9f));
    }
    static readonly Acting.Pose In = new Acting.Pose().Hip(0, -.075f, .03f, 2).Back(2, 0, 0, 2, 0, 0).Head(-4).Foot(.05f, 0, .27f, -.05f, 0, .27f).Elbow(1.2f, 1.2f, .3f, .3f), Lean_ = new Acting.Pose().Hip(0, -.115f, -.03f, -12).Back(-4, 0, 0, -4, 0, 0).Head(8).Foot(.05f, 0, .27f, -.05f, 0, .27f).Elbow(.8f, .8f, .1f, .1f);
    void Rider(Acting a, float at, float ext) { a.hop = .012f; var p = On(at, R1, Up); var n = transform.position - p; n.y = 0; a.transform.SetPositionAndRotation(p, Quaternion.LookRotation(n)); a.Go(Acting.Pose.Mix(In, Lean_, ext), 5); a.reach = On(at, .925f, 1.40f); a.reach2 = On(at, 1.005f, 1.18f); a.reachW = a.reachW2 = 1; a.folk.speed = 0; Mulli.Of(a).Soft(.15f, .6f, 0); }
    float ribMe = 99; static float Rib(float a) => Mathf.Round(a / (TAU * .1f)) * TAU * .1f;      // 살 열 개. 제일 가까운 살
    IEnumerator Friend()
    {
        pal = ChNol.Pal(transform.position, 5, 1, 2, 3); if (!pal) yield break; palHome = pal.transform.position; palYaw = pal.transform.eulerAngles.y; var d = palHome - transform.position; float a = Mathf.Atan2(d.z, d.x); yield return ChNol.Stroll(pal, On(a, R0 + .1f, 0), Yaw_(-d), 2.4f); while (mine && w > 2.0f) yield return null; if (!mine) { pal = null; yield break; }
        palA = Mathf.Atan2(pal.transform.position.z - transform.position.z, pal.transform.position.x - transform.position.x) - ang; palA = Rib(palA); if (Mathf.Abs(Mathf.DeltaAngle(palA * Mathf.Rad2Deg, ribMe * Mathf.Rad2Deg)) < 40) palA = ribMe + TAU * .3f; var p0 = pal.transform.position; yield return Over(.25f, u => { pal.transform.position = Vector3.Lerp(p0, On(palA + ang, R1, Up), Ease(u)); }); palOn = true; bool cried = false; while (palOn) { yield return null; if (!cried && w > 3.7f) { cried = true; Tell(pal.folk, pal.name switch { "eun" => new[] { "야, 내 머리끈 날아간단 말이야!" }, "bora" => new[] { "뭐야, 이게 제일 빠른 거야?", "더 세게 돌려 봐!" }, _ => new[] { "나 토할 거 같은데……", "어…… 이거 언제 서?" } }); } if (w < .7f && (!mine || cried)) break; }
        palOn = false; var q = pal; Mulli.Of(q).Stop(); q.Off(); q.hop = 0; float b_ = palA + ang; yield return Over(.25f, u => q.transform.position = Vector3.Lerp(On(b_, R1, Up), On(b_, R0 + .15f, 0), Ease(u))); if (cried) Tell(q.folk, q.name switch { "eun" => new[] { "나 이러고 피아노 어떻게 가?" }, "bora" => new[] { "하나도 안 어지러워." }, _ => new[] { "떡볶이 괜히 먹었어……" } }); yield return ChNol.Stroll(q, palHome, palYaw, 1.3f); pal = null;
    }
    protected override IEnumerator Do()
    {
        var d0 = T.position - transform.position; float a = Mathf.Atan2(d0.z, d0.x), rad = d0.magnitude; yield return t.Go(On(a, R0, 0), Yaw_(new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)))); a -= ang; total = 0; float s = 0, kick = 0, ext = .5f, robot = 0; if (!pal) StartCoroutine(Friend()); t.talk.Hint("W", "밀기", "왼쪽 단추", "올라타기", "E", "그만"); bool ride = false; float hot = 0;
        while (true)
        {
            yield return null; s += dt; robot += dt; float A = a + ang; bool push = Pad.Move.y > .3f || Robot && !ride;
            if (!ride)
            {
                float v = w * R0; if (push) w += 3.0f * dt * Mathf.Clamp01(1 - v / 4.7f); else w *= Mathf.Exp(-1.6f * dt); T.position = On(A, R0, 0); T.rotation = Quaternion.Euler(0, Yaw_(new Vector3(-Mathf.Sin(A), 0, Mathf.Cos(A))), 0); b.speed = v; b.dash = Mathf.Clamp01((v - 2.6f) / 1.6f); b.lean = push ? 14 : 5; var l = b.grip[1]; l.w = Mathf.MoveTowards(l.w, 1, dt * 5); l.ext = .05f; l.at = On(A + .10f, 1.03f, 1.0f); var r = b.grip[0]; r.w = push ? Mathf.MoveTowards(r.w, 1, dt * 5) : 0; r.ext = .05f; r.at = On(A + .30f, 1.04f, 1.0f); if (v > 3 && Random.value < dt * 5) Dust(T.position, 3);
                if (Pad.Click || Robot && s > 3.6f) { ride = true; robot = 0; float a9 = a; ribMe = Rib(a); ribMe = a + Mathf.DeltaAngle(a * Mathf.Rad2Deg, ribMe * Mathf.Rad2Deg) * Mathf.Deg2Rad; if (palOn && Mathf.Abs(Mathf.DeltaAngle(palA * Mathf.Rad2Deg, ribMe * Mathf.Rad2Deg)) < 40) ribMe += TAU * .2f; b.speed = b.dash = b.lean = 0; b.grip[0].w = b.grip[1].w = 0; Snd("hwik", .4f, 1.2f); float k = 0; while (k < 1) { k += dt / .3f; a = Mathf.Lerp(a9, ribMe, Ease(k)); A = a + ang; T.position = On(A, Mathf.Lerp(R0, R1, k), Up * Ease(k) + .22f * Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI)); T.rotation = Quaternion.RotateTowards(T.rotation, Quaternion.LookRotation(new Vector3(-Mathf.Cos(A), 0, -Mathf.Sin(A))), 700 * dt); yield return null; } Snd("tin", .25f, .6f); t.talk.Hint("W S", "당기기 내밀기", "왼쪽 단추", "발 구르기", "E", "내리기"); }
                else if (Out(s, 99)) break;
            }
            else
            {
                float want = Mathf.Clamp01(.5f - Pad.Move.y * .5f); if (Robot) want = .5f + .5f * Mathf.Sin(robot * 1.3f); float e2 = Mathf.MoveTowards(ext, want, dt * 2.6f); w *= (.55f + .45f * ext) / (.55f + .45f * e2); ext = e2; Rider(me, A, ext); total += w * dt; kick -= dt; if ((Pad.Click || Robot && robot % 1.4f < dt) && kick <= 0 && w < 5.5f) { kick = .5f; w += .62f; Snd("sabak", .4f, .9f); Dust(On(A, R0, 0), 5); me.Kick(1, -1.1f); }
                if (w > 4.4f && hot < 1) { hot = 2; Say("우와아아!", "야, 이거 어떻게 세워!"); } t.talk.low = true; if (Out(robot, 7.5f)) break;
            }
        }
        if (ride)
        {
            float A = a + ang, v = w * R1; var tan = new Vector3(-Mathf.Sin(A), 0, Mathf.Cos(A)); var p = T.position; var vel = tan * v + (p - transform.position).normalized * .6f; vel.y = .8f; me.reachW = me.reachW2 = 0; bool fall = v > 2.9f; M.Stop(); me.Go(Dip, 6); if (fall) Snd("hwik", .6f, .8f);
            while (p.y > .001f || vel.y > 0) { yield return null; vel.y -= 9.8f * dt; p += vel * dt; p.y = Mathf.Max(0, p.y); Keep_(ref p); T.position = p; T.rotation = Quaternion.RotateTowards(T.rotation, Quaternion.LookRotation(new Vector3(vel.x, 0, vel.z) + tan * .01f), 700 * dt); }
            if (fall) { yield return Tumble(tan * v * .8f, false, "으악!", "어어!"); t.MeHan("아, 엉덩이. 방금 누가 봤나?"); var q = T.position; Keep_(ref q); T.position = q; } else yield return Land(p, .35f); me.Off();
        }
        float spun = total / TAU; if (spun > 2.5f) { Dizz.On(t, 1.2f + spun * .45f); if (spun > 4) { yield return W(.3f); t.MeHan("어, 나 내렸는데 왜 계속 돌지."); } } b.speed = 0;
    }
    static void Keep_(ref Vector3 p) { p.x = Mathf.Clamp(p.x, -12.4f, 12.4f); p.z = Mathf.Clamp(p.z, -9.2f, 9.2f); if (p.x < -4.0f - .9f && p.z < -4.2f && p.x > -9) { p.z = Mathf.Max(p.z, -4.2f); } }
}

// ── 그네 ── W S나 마우스를 앞뒤로 박자 맞춰 굴림. 서서 타기, 뛰어내리기, 신발 던지기, 가만히 있을 때 A D로 줄 감기
public class Geune : Ch
{
    protected override bool Wide => true;
    public Transform rope; float th, om, u, my, tw, tv; MeshFilter mf; Mesh soft; Vector3[] v0, n0, v1, n1; const float L = 1.84f; static Transform best; static float far;
    Vector3 P => rope.position; Quaternion Rot => Quaternion.Euler(-th * Mathf.Rad2Deg, 0, 0); Vector3 Seat_ => P + Rot * new Vector3(0, -1.905f, 0);
    void LateUpdate() { if (!rope) return; if (!mine) { om += (-5.2f * Mathf.Sin(th) - .5f * om) * dt; th += om * dt; tv += (-7 * tw - .5f * tv) * dt; tw += tv * dt; if (Mathf.Abs(tw) < .01f && Mathf.Abs(tv) < .01f) tw = tv = 0; } rope.rotation = Rot; Twist(); }
    float shown; void Twist()
    {
        if (Mathf.Abs(tw - shown) < .004f) return; shown = tw; if (!mf) { mf = rope.GetComponentInChildren<MeshFilter>(); if (!mf || !mf.sharedMesh.isReadable) { mf = null; return; } soft = Instantiate(mf.sharedMesh); v0 = soft.vertices; n0 = soft.normals; v1 = new Vector3[v0.Length]; n1 = new Vector3[v0.Length]; mf.sharedMesh = soft; }
        float half = Mathf.Abs(tw) / 6.283f; for (int i = 0; i < v0.Length; i++) { var p = v0[i]; float d = Mathf.Clamp01(-p.y / 1.70f), k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.05f, .95f, d)), a = tw * k, c = Mathf.Cos(a), s = Mathf.Sin(a), sq = 1 - Mathf.Clamp01(half * .9f) * .86f * Mathf.Sin(Mathf.Clamp01(d) * Mathf.PI); if (d >= .97f) sq = 1; float x = p.x * sq, z = p.z; v1[i] = new Vector3(x * c + z * s, p.y + half * .045f * d, -x * s + z * c); var n = n0[i]; n1[i] = new Vector3(n.x * c + n.z * s, n.y, -n.x * s + n.z * c); }
        soft.vertices = v1; soft.normals = n1; soft.RecalculateBounds();
    }
    static readonly Acting.Pose Low_ = new Acting.Pose().Hip(0, -.17f, -.04f, 18).Back(8, 0, 0, 6, 0, 0).Head(-8).Foot(.02f, 0, .02f, -.02f, 0, .02f).Elbow(.3f, .3f, 4, 4), Tall_ = new Acting.Pose().Hip(0, 0, .05f, -8).Back(-4, 0, 0, -4, 0, 0).Head(4).Foot(.02f, 0, 0, -.02f, 0, 0).Elbow(.3f, .3f, 4, 4);
    static Acting.Pose Fwd_(float u) { float e = Mathf.Max(0, u); return Sit(e * .95f, -7 - 5 * u).Foot(.01f, .26f + .16f * e, .26f + .15f * e, -.01f, .26f + .16f * e, .26f + .15f * e); }
    static Acting.Pose Arm_(Acting.Pose p) => p.Elbow(.35f, .35f, .25f, .25f);      // 팔꿈치는 아래로. 줄 안쪽에서 잡게
    // 안내는 셋까지. 높이 올라가면 뛰어내리기랑 신발 던지기로 바뀜
    bool nop; string[] Keys_ => !nop ? new[] { "W S", "구르기", "Q", stood ? "앉기" : "서서 타기", "E", "내리기" } : stood ? new[] { "왼쪽 단추", "뛰어내리기", "Q", "앉기", "E", "내리기" } : new[] { "왼쪽 단추", "뛰어내리기", "오른쪽 단추", "신발 던지기", "E", "내리기" };
    static int nth; float stK; bool stood; Transform shoe; Vector3 shoeV, shoeP; float shoeFar;
    protected override IEnumerator Do()
    {
        nth++; nop = false; stood = false; var up0 = T.position; Snd(Squeak, .3f, .8f); yield return Over(.4f, k => { me.Go(Arm_(Sit(.05f, -5)), 6); var s = Seat_ + new Vector3(0, .02f, -.035f); Ride(Vector3.Lerp(new Vector3(P.x, .50f, up0.z), s, Ease(k)), Quaternion.identity); Grab(Chain(1), Chain(-1), Ease(k)); }); t.talk.Hint(Keys_); float s0 = 0, tm = 0, last = 0, wind = 0; bool brake = false; stood = false; float st = 0; shoe = null; bool told = false; float turns = 0; t.cam.near = .35f;
        while (true)
        {
            yield return null; tm += dt; float amp = Mathf.Sqrt(om * om / 5.2f + th * th); my = Mathf.Clamp(my * Mathf.Exp(-2.2f * dt) + Pad.Stroke().y * 13, -1, 1); float in_ = Mathf.Clamp(Pad.Move.y + my, -1, 1); if (Robot && !brake) in_ = tm < 1 ? 1 : om > 0 ? 1 : -1; u = Mathf.MoveTowards(u, in_, dt * 5);
            // 줄 감기. 거의 섰을 때만
            float side = Pad.Move.x; if (Robot) side = tm > 11.5f && amp < .2f && tm < 14.5f ? 1 : 0; if (Mathf.Abs(side) > .3f && amp < .22f && Mathf.Abs(tw) < 25) { wind += dt; tv = 0; tw += side * dt * 7.5f; if ((int)(Mathf.Abs(tw) / 1.6f) != (int)(Mathf.Abs(tw - side * dt * 7.5f) / 1.6f)) { Snd("sabak", .3f, 1.1f); Dust(new Vector3(P.x, 0, P.z), 3); } } else { float a = -Mathf.Sign(tw) * 26 * Mathf.Clamp01(Mathf.Abs(tw) / 2) - 1.1f * tv; tv += a * dt; tw += tv * dt; if (tw == 0 || Mathf.Abs(tw) < .05f && Mathf.Abs(tv) < 1.2f) { tw = tv = 0; } turns += Mathf.Abs(tv) * dt; if (Mathf.Abs(tv) > 10 && !told) { told = true; Say("으아아아!"); } }
            float push = brake ? 0 : (stood ? .85f : .62f) * u * Mathf.Clamp01(1 - Mathf.Abs(th) / 1.32f) * (Mathf.Abs(tw) > .5f ? 0 : 1); float was = om; om += (-5.2f * Mathf.Sin(th) + push - (brake ? 2.6f : .055f) * om) * dt; th += om * dt; if (Mathf.Abs(th) > 1.36f) { th = Mathf.Sign(th) * 1.36f; om *= -.1f; }
            if (was * om < 0 && amp > .25f) Snd(Squeak, Mathf.Clamp01(amp * .5f), .75f + .1f * Mathf.Sign(om)); if (Mathf.Abs(om) > 1.2f && was != 0 && Mathf.Sign(th) != Mathf.Sign(th - om * dt)) Snd("whoosh", Mathf.Clamp01((Mathf.Abs(om) - 1) * .22f), .9f + om * .05f);
            st = stK = Mathf.MoveTowards(st, stood ? 1 : 0, dt * 3.2f); var rot = Rot * Quaternion.Euler(0, tw * Mathf.Rad2Deg, 0) * Quaternion.Euler(-u * (stood ? 6 : u > 0 ? 14 : 7), 0, 0); if (st < .5f) { me.Go(Arm_(brake ? Sit(0, -5).Foot(.01f, .26f, .26f, -.01f, .26f, .26f) : Fwd_(u)), 7); Ride(Seat_ + Rot * new Vector3(0, .02f + st * .5f, 0) - rot * Vector3.forward * .035f, rot); M.Soft(.12f, .55f, .12f); } else { me.Go(Acting.Pose.Mix(Tall_, Low_, .5f - .5f * u), 5); me.hop = .012f; M.Soft(.1f, .5f, 0); T.SetPositionAndRotation(Seat_ + rot * new Vector3(0, .02f - (1 - st) * .4f, -.02f), rot); } Grab(Chain(1), Chain(-1)); if (shoe) Fly_();
            if (!nop && !brake && amp > .6f) { nop = true; t.talk.Hint(Keys_); } if (amp > 1.05f && last < 1) { last = 2; t.MeHan("길 건너까지 다 보인다!"); }
            if (Pad.Again && Mathf.Abs(tw) < 1) { stood = !stood; Snd("creak", .3f, 1.3f); t.talk.Hint(Keys_); } if ((Pad.Undo || Robot && tm > 5 && tm < 8 && om > 1.2f && nth % 2 == 1) && !shoe && !stood && om > .6f) { shoe = Chu("shoe"); shoeP = b.transform.TransformPoint(new Vector3(.07f, .32f, .55f)); shoeV = Rot * new Vector3(0, 0, om * L) * 1.05f + new Vector3(R(-.3f, .3f), 2.7f, 2.2f); Snd("hwik", .6f, 1.2f); shoeFar = 0; }
            if ((Pad.Click || Robot && tm > 9 && nth % 2 == 0 && om > 1.6f && th > .1f) && om > .5f && !brake) { yield return Jump_(); goto done; } if (tm > .5f && (Pad.Use || Pad.Back) || Robot && tm > (turns > 6 ? 15 : 17)) brake = true; if (Robot && tm > 8 && tm < 11.5f && nth % 2 == 1) { om *= Mathf.Exp(-2.6f * dt); } if (brake && amp < .12f && Mathf.Abs(tv) < 2) break;
        }
        var from = Seat_; M.Stop(); me.Off(); me.hop = 0; me.reachW = me.reachW2 = 0; T.rotation = Quaternion.identity; yield return Over(.3f, k => T.position = Vector3.Lerp(new Vector3(from.x, 0, from.z), stand, Ease(k)));
    done: t.cam.near = 0; if (turns > 22) Dizz.On(t, 1 + turns * .035f); if (shoe) yield return Fetch(); yield return W(.1f);
    }
    Vector3 Chain(int s) { var q = rope.position + Rot * (Quaternion.Euler(0, tw * Mathf.Rad2Deg, 0) * new Vector3(s * .205f, -1.905f + Mathf.Lerp(.51f, .90f, stK), -.012f)); return q; }
    IEnumerator Jump_()
    {
        var p = T.position; var vel = Rot * new Vector3(0, 0, om * L) + new Vector3(0, .9f, .5f); float top = p.y; me.reachW = me.reachW2 = 0; me.Go(new Acting.Pose().Hip(0, 0, 0, 8).Back(2, 0, 0, 0, 0, 0).Hand(.32f, 1.05f, .05f, -.32f, 1.05f, .05f).Foot(.05f, .16f, .10f, -.05f, .12f, .02f).Tip(10, 20), 6); me.hop = .012f; M.Soft(.1f, .5f, .4f); Snd("whoosh", .5f, 1.2f); var q0 = T.rotation; float s = 0; om *= .5f; Say("간다!", "나 뛴다! 저리 가 봐!");
        // 앞에 시소가 있어서 거기까지는 안 가게 멀수록 눌러 줌. 땅에 닿기 바로 전에 눌러야 두 발로 섬
        float air = (vel.y + Mathf.Sqrt(Mathf.Max(0, vel.y * vel.y + 19.6f * Mathf.Max(0, p.y)))) / 9.8f, fly = p.z - P.z + vel.z * air; vel.z = (3.4f * (1 - Mathf.Exp(-fly / 2.4f)) - (p.z - P.z)) / Mathf.Max(.2f, air); float tap = -1; bool sure = Random.value < .6f; t.talk.Hint("왼쪽 단추", "착지");
        while (p.y > 0 || vel.y > 0) { yield return null; s += dt; float left = air - s; if (tap < 0 && s > .08f && (Pad.Click || Robot && sure && left < .12f)) { tap = left; me.Go(Dip, 5); Snd("hwik", .2f, 1.6f); } vel.y -= 9.8f * dt; p += vel * dt; p.y = Mathf.Max(0, p.y); T.position = p; T.rotation = Quaternion.Slerp(q0, Quaternion.identity, s * 3); if (shoe) Fly_(); }
        float d = p.z - P.z; bool easy = vel.y > -3.4f && vel.z < 2.2f, neat = tap >= 0 && tap < .22f, bad = !easy && !neat; t.talk.Hint(); if (bad) { yield return Tumble(new Vector3(vel.x, 0, vel.z * .8f), true, "으악!", "어어어!"); } else yield return Land(p, .7f); if (bad) Say("모래 때문에 미끄러진 건데.", "아, 거의 섰는데."); else { bool more = d > far; Beat("그네", Mathf.Round(d * 10) / 10, false, "미터", 1.8f, 2.3f, 2.7f); if (!more) goto end; far = d; if (!best) { best = Lump(new Color32(120, 92, 60, 255), new Vector3(.5f, .006f, .03f)); } best.position = new Vector3(P.x, .004f, p.z + .06f); me.Go(Acting.Pick, 3); me.reach = best.position; me.reachW = 1; Snd("sarak", .5f); yield return W(.45f); me.Off(); }
    end:;
    }
    void Fly_() { if (shoeV == Vector3.zero) return; shoeV.y -= 9.8f * dt; shoeP += shoeV * dt; shoe.Rotate(420 * dt, 160 * dt, 0); if (shoeP.y < .04f) { shoeP.y = .04f; Snd("teok", .4f, 1.3f); Dust(shoeP, 5); if (shoeV.magnitude < 2.5f) { shoeV = Vector3.zero; shoe.rotation = Quaternion.Euler(0, R(0, 360), 0); shoeP.y = .012f; } else { shoeV.y = Mathf.Abs(shoeV.y) * .35f; shoeV.x *= .5f; shoeV.z *= .5f; } } shoeP.x = Mathf.Clamp(shoeP.x, 5, 12); shoe.position = shoeP; shoeFar = shoeP.z - P.z; }
    // 한 발로 깽깽이해서 신발 주워 신기
    IEnumerator Fetch()
    {
        while (shoeV != Vector3.zero) { Fly_(); yield return null; } if (Record("신발", shoeFar)) Say("야, 내 신발 어디까지 갔는지 봤어?"); else Say("내 신발!", "저거 잃어버리면 엄마한테 죽는데."); b.fold[0] = 1; var to = shoeP; to.y = 0; var l = new List<Vector3>(); if (to.z < 1.7f && to.z > -2.2f || T.position.z < -2.2f && to.z > 1.5f) { if (to.x > 6.7f) { l.Add(V(-6.4f, -T.position.z - .3f)); l.Add(new Vector3(6.4f, 0, to.z)); } } var d = to - (l.Count > 0 ? l[l.Count - 1] : T.position); d.y = 0; float v = t.walk.walkSpeed; yield return t.Go(to - d.normalized * .22f, Quaternion.LookRotation(d).eulerAngles.y, l.ToArray()); me.Go(Acting.Pick, 3); yield return Hand(shoe.position, .3f); Snd("tok", .4f); Destroy(shoe.gameObject); shoe = null; b.fold[0] = 0; yield return W(.3f); me.Off(); 
    }
}

// ── 미끄럼틀 ── 앉아서, 배 깔고, 거꾸로 올라가기
public class Mikkeum : Ch
{
    protected override bool Wide => true;
    public bool up; static int rides; static float SS(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
    static float Z(float u) => 1.62f * (1 - SS(.02f, .90f, u)) + .24f * SS(.55f, 1, u); static Vector3 At_(float u) => V(-.8f, 6.4f - u * 2.9f, Z(u)); static float Slope(float u) => Mathf.Atan2(Z(u - .01f) - Z(u + .01f), .058f) * Mathf.Rad2Deg;
    // 미끄럼판을 따라 엎드린 몸. 볼록한 데에 배가 안 박히게 제일 높은 데를 재서 얹음. up이면 머리가 위쪽
    void Prone(float x, bool head)
    {
        float u0 = x - .16f, u1 = x + .16f; var a = At_(u0); var b_ = At_(u1); float q = Mathf.Atan2(a.y - b_.y, .32f * 2.9f), lift = 0; for (int i = -2; i <= 9; i++) { float k = i / 8f, u = Mathf.LerpUnclamped(u0, u1, k); lift = Mathf.Max(lift, ((u < 0 ? 1.645f : At_(u).y) - Mathf.LerpUnclamped(a.y, b_.y, k)) * Mathf.Cos(q)); } float d = q * Mathf.Rad2Deg; var r = head ? Quaternion.Euler(90 - d, 180, 0) : Quaternion.Euler(90 + d, 0, 0); T.SetPositionAndRotation((a + b_) * .5f + r * new Vector3(0, -.62f, -.115f - lift), r);
    }
    protected override IEnumerator Do()
    {
        if (up) { yield return Back_(); if (!top) yield break; }
        else { var a = T.position; float h = 0; int n = 0; me.hop = .012f; while (h < 1.64f) { yield return null; float v = Pad.Move.y < -.3f ? -1 : 1; h = Mathf.Max(0, h + v * 1.05f * dt); int k = (int)(h / .25f); if (k != n) { n = k; Snd("tin", .16f, .7f + k * .03f); } Rung_(h, k); T.position = new Vector3(a.x, h, V(0, 7.52f).z); if (h <= 0) break; } me.reachW = me.reachW2 = 0; me.Off(); me.hop = 0; if (h <= 0) yield break; Snd("tok", .3f, .7f); var c0 = T.position; b.speed = 1.3f; yield return Over(.55f, u => T.position = Vector3.Lerp(c0, V(-.8f, 6.86f, 1.645f), u)); b.speed = 0; }
        top = false; t.talk.Hint("왼쪽 단추", "앉아서 타기", "오른쪽 단추", "배 깔고 타기", "E", "뛰어내리기"); float s = 0; bool belly = false; Snd("tok", .3f, .7f); while (true) { yield return null; s += dt; if (Pad.Click || Robot && s > .7f) { belly = Robot && rides % 2 == 1; break; } if (Pad.Undo) { belly = true; break; } if (s > .3f && (Pad.Use || Pad.Back)) { yield return Leap(); yield break; } }
        t.talk.Hint("W S", "밀기 멈추기"); T.rotation = Quaternion.identity; var p0 = T.position; if (belly) { me.Go(Belly, 5); me.hop = .012f; Prone(.12f, false); var pe = T.position; var re = T.rotation; yield return Over(.5f, u => { T.position = Vector3.Lerp(p0, pe, Ease(u)) + Vector3.up * .16f * Mathf.Sin(u * Mathf.PI); T.rotation = Quaternion.Slerp(Quaternion.identity, re, Ease(u)); }); } else { yield return Over(.4f, u => { me.Go(Sit(.9f, -6), 6); Ride(Vector3.Lerp(p0 + Vector3.up * .5f, At_(.0f) + Vector3.up * .025f, Ease(u)), Quaternion.identity); }); }
        bool hot = !belly && Random.value < .5f && rides % 3 != 1; if (hot) { Say("앗 뜨거!", "으, 엉덩이 뜨거워!"); me.Kick(1, 1.2f); } rides++; var slide = Loop(Scrape_, 0); slide.Play(); float x = belly ? .12f : 0, v0 = .35f;
        while (x < 1) { yield return null; float sl = Slope(x) * Mathf.Deg2Rad, a = 9.8f * Mathf.Sin(sl) - (belly ? .16f : .24f) * 9.8f * Mathf.Cos(sl) - Mathf.Max(0, -Pad.Move.y) * 5 + Mathf.Max(0, Pad.Move.y) * 1.5f; v0 = Mathf.Max(.25f, v0 + a * dt); x += v0 * dt * Mathf.Cos(sl) / 2.9f; slide.volume = Mathf.Clamp01(v0 * .13f); slide.pitch = .7f + v0 * .12f; float q = Slope(Mathf.Min(x, .97f)); if (belly) { M.Soft(.05f, .5f, .2f); Prone(x, false); } else { var s0 = At_(x); var s1 = At_(x + .15f); float cq = Mathf.Max(Mathf.Atan2(s0.y - s1.y, .435f), Mathf.Atan2(s0.y - At_(x + .07f).y, .203f) - .16f) * Mathf.Rad2Deg; me.Go(Sit(.95f, -4 - cq * .75f).Back(2, 0, 0, 2, 0, 0).Foot(.02f, .47f, .40f, -.02f, .47f, .40f).Tip(-14, -14), 9); Ride(s0 + Vector3.up * .012f, Quaternion.Euler(cq, 0, 0)); if (hot) { me.reach = T.TransformPoint(new Vector3(.3f, .95f, .1f)); me.reach2 = T.TransformPoint(new Vector3(-.3f, .95f, .1f)); me.reachW = me.reachW2 = 1; } else Grab(At_(Mathf.Min(1, x + .02f)) + new Vector3(-.27f, .13f, 0), At_(Mathf.Min(1, x + .02f)) + new Vector3(.27f, .13f, 0)); } }
        slide.Stop(); Destroy(slide); me.reachW = me.reachW2 = 0; var e = V(-.8f, 3.5f - Mathf.Clamp(v0 * .16f, .25f, .75f)); if (belly) { var a = T.position; var r = T.rotation; M.Stop(); me.Go(Kneel, 5); yield return Over(.4f, u => { T.position = Vector3.Lerp(a, e, Ease(u)); T.rotation = Quaternion.Slerp(r, Quaternion.identity, Ease(u)); }); me.hop = 0; Dust(e, 14); t.MeHan("모래가 바지 속까지 들어갔어."); yield return W(.5f); } else if (v0 > 3.3f) { T.rotation = Quaternion.identity; me.hop = 0; M.Stop(); me.Go(Butt, 4, .4f); me.Kick(1, -1.6f); me.Kick(12, 160); T.position = e; Snd("kung", .4f, 1.6f); Dust(e, 18); yield return W(.7f); } else { T.rotation = Quaternion.identity; yield return Land(e, .4f); } me.Off(); yield return W(.2f);
    }
    static readonly Acting.Pose Belly = new Acting.Pose().Hip(0, 0, 0, 0).Back(-10, 0, 0, -12, 0, 0).Head(-38).Hand(.23f, 1.12f, .08f, -.23f, 1.12f, .08f).Elbow(.5f, .5f, 0, 0).Foot(.02f, .06f, -.06f, -.02f, .10f, -.10f).Tip(50, 50);
    // 계단. 손이랑 발을 진짜 발판 높이에 맞춤. 다 올라가면 옆 기둥을 잡음
    void Rung_(float h, int k)
    {
        float S(float y, int most) => .28f + .25f * Mathf.Clamp(Mathf.Round((y - .28f) / .25f), 0, most); float o = k % 2 == 0 ? .08f : -.08f, f0 = S(h + .06f - o, 5) + .02f - h, f1 = S(h + .06f + o, 5) + .02f - h; if (h > 1.45f) f0 = f1 = 1.645f - h; if (h < .12f) { if (k % 2 == 0) f1 = 0; else f0 = 0; }
        me.Go(new Acting.Pose().Hip(0, 0, .02f, 4).Back(0, 0, 0, 0, 0, 0).Head(-12).Foot(.03f, Mathf.Clamp(f0, 0, .30f), .13f, -.03f, Mathf.Clamp(f1, 0, .30f), .13f).Elbow(1.3f, 1.3f, .4f, .4f).Tip(0, 0), 6); float y0 = h + .95f; Vector3 G(int s) { float y = S(y0 + s * o, 5); return h > .72f ? V(-.8f - s * .40f, 7.29f, h + .98f + s * o * .8f) : V(-.8f - s * .15f, 7.27f, y + .01f); } Grab(G(1), G(-1));
    }
    static AudioClip Scrape_ => Sfx.New("미끄럼", 1, (t, r) => { float x = Rnd(r); lo += (x - lo) * .22f; lo2 += (lo - lo2) * .03f; return (lo - lo2) * .9f + Sin(310, t) * .03f; }); static float lo, lo2; bool top;
    IEnumerator Leap() { me.Go(Dip, 6); yield return W(.2f); var p = T.position; var v = new Vector3(-1.7f, 1.6f, 0); T.rotation = Quaternion.Euler(0, -90, 0); me.hop = .012f; Snd("hwik", .4f); while (p.y > 0 || v.y > 0) { yield return null; v.y -= 9.8f * dt; p += v * dt; p.y = Mathf.Max(0, p.y); T.position = p; } yield return Land(p, .9f); t.MeHan("으, 발바닥 찌릿해."); }
    // 신발 바닥으로 버티면서 기어오름. A랑 D를 번갈아. 쉬면 미끄러짐
    IEnumerator Back_()
    {
        Goal("미끄럼틀", "초", 9, 6, 4.5f); t.talk.Hint("A D", "번갈아 오르기", "E", "그만"); float x = .99f, v = 0, s = 0; int last = 0; float auto = 0; T.rotation = Quaternion.Euler(0, 180, 0); me.hop = .012f; bool held = false; int step = 0;
        while (true)
        {
            yield return null; s += dt; float m = Pad.Move.x; int k = m > .3f ? 1 : m < -.3f ? -1 : 0; if (Robot && (auto -= dt) < 0) { auto = .15f; k = -last == 0 ? 1 : -last; held = false; } if (k == 0) held = false; if (k != 0 && !held && k != last) { held = true; last = k; step++; v += .30f; Snd("teok", .22f, 1.5f); } else if (k != 0) held = true;
            float q = Slope(Mathf.Clamp(x, .03f, .97f)); v -= (Mathf.Sin(q * Mathf.Deg2Rad) * 2.1f + v * 2.2f) * dt; v = Mathf.Clamp(v, -2.2f, 1.1f); x -= v * dt / 2.9f; if (v < -.5f && Random.value < dt * 9) Snd("sabak", .25f, 1.3f); Up_(x, step); T.position = At_(Mathf.Clamp(x, 0, 1.02f)); Grab(At_(Mathf.Clamp(x - .13f - (step % 2 == 0 ? .04f : 0), 0, 1)) + new Vector3(.26f, .13f, 0), At_(Mathf.Clamp(x - .13f - (step % 2 == 0 ? 0 : .04f), 0, 1)) + new Vector3(-.26f, .13f, 0));
            if (x < .05f) { me.Off(); me.hop = 0; me.reachW = me.reachW2 = 0; var a = T.position; yield return Over(.35f, u => T.position = Vector3.Lerp(a, V(-.8f, 6.78f, 1.64f), Ease(u))); Beat("미끄럼틀", Mathf.Round(s * 10) / 10, true, "초", 9, 6, 4.5f); top = true; yield break; }
            if (x > 1.0f && s > .8f && v < -.2f || s > .4f && (Pad.Use || Pad.Back) || Robot && s > 14) { me.reachW = me.reachW2 = 0; T.rotation = Quaternion.Euler(0, 180, 0); if (x < .8f) { var sl = x; float w = .5f; me.Go(Belly, 6); var ps = T.position; var rs = T.rotation; Prone(Mathf.Max(.12f, sl), true); var pe = T.position; var re = T.rotation; yield return Over(.3f, u => T.SetPositionAndRotation(Vector3.Lerp(ps, pe, Ease(u)), Quaternion.Slerp(rs, re, Ease(u)))); Snd("sabak", .4f, .8f); while (sl < .93f) { yield return null; w += 4 * dt; sl += w * dt / 2.9f; Prone(Mathf.Max(.12f, sl), true); } var pz = T.position; var rz = T.rotation; me.Go(Kneel, 5); yield return Over(.35f, u => T.SetPositionAndRotation(Vector3.Lerp(pz, stand, Ease(u)), Quaternion.Slerp(rz, Quaternion.Euler(0, 180, 0), Ease(u)))); yield return W(.25f); } T.position = stand; me.hop = 0; me.Off(); t.MeHan("이거 신발 벗고 올라가야 되나."); yield break; }
        }
    }
    // 두 발을 비탈에 맞춰 디딤. 앞발은 위쪽, 뒷발은 아래쪽
    void Up_(float x, int step)
    {
        float y0 = At_(x).y; float F(float z) => At_(Mathf.Clamp(x - z / 2.9f, 0, 1.2f)).y - y0 + .012f; float f = .17f, r = -.10f, q = Slope(Mathf.Clamp(x, .03f, .97f)), up = .075f * (1 / Mathf.Cos(q * Mathf.Deg2Rad) - 1) + .006f; bool e = step % 2 == 0; float z0 = e ? f : r, z1 = e ? r : f;
        me.Go(new Acting.Pose().Hip(0, -.10f, .06f, 30).Back(12, 0, 0, 6, 0, 0).Head(-26).Foot(.02f, F(z0) + up, z0, -.02f, F(z1) + up, z1).Tip(-q, -q).Elbow(1, 1, .5f, .5f), 7);
    }
}

// ── 시소 ── 친구가 건너편에 탐. 바닥에 닿을 때 맞춰서 차면 친구가 튀어 오름. 말없이 내리면 친구가 쿵
public class Siso : Ch
{
    protected override bool Wide => true;
    public Transform board; public float a0, x; float ph, om; static bool taken; const float Lim = .182f; float back;
    void Start() { ph = Mathf.Sign(a0) * Lim; } void LateUpdate() { if (!board) return; if (!mine && back > 0) { back -= dt; om += (Mathf.Sign(a0) * 6 - om * .6f) * dt; ph += om * dt; if (Mathf.Abs(ph) > Lim) { ph = Mathf.Sign(ph) * Lim; om *= -.2f; } } board.rotation = Quaternion.Euler((ph - a0) * Mathf.Rad2Deg, 0, 0); }
    // 뒤쪽(y가 큰 쪽)이 나, 앞쪽이 친구. ph가 +면 내 쪽이 올라감. On_의 u는 가운데서 뒤로, w는 판에서 위로
    float Bar_(int s) => s * 1.18f + .054f * Mathf.Sign(a0); Vector3 On_(float u, float w) => V(x, .2f + Mathf.Cos(ph) * u - Mathf.Sin(ph) * w, .52f + Mathf.Sin(ph) * u + Mathf.Cos(ph) * w); Vector3 End(int s) => On_(Bar_(s) + s * .19f, .092f); Quaternion Tilt(int s) => Quaternion.Euler(s * ph * Mathf.Rad2Deg, s > 0 ? 0 : 180, 0);
    void Hold(Acting a, int s, float ext, float hop) { var seat = End(s) + Vector3.up * (.005f + hop); var rot = Tilt(s); a.hop = .012f; a.transform.SetPositionAndRotation(seat - rot * new Vector3(0, H - .095f, 0), rot); a.Go(Astride(-a.transform.position.y + .02f + ext, .19f, 4), 6); var g = On_(Bar_(s), .275f); a.reach = g + a.transform.right * .05f; a.reach2 = g - a.transform.right * .05f; a.reachW = a.reachW2 = 1; Mulli.Of(a).Soft(.12f, .6f, .5f); }
    protected override IEnumerator Do()
    {
        if (taken) yield break; taken = true; var pal = ChNol.Pal(T.position, 14, 0, 4, 1); if (!pal) { taken = false; yield break; } var home = pal.transform.position; float hy = pal.transform.eulerAngles.y; Tell(pal.folk, pal.name switch { "hyun" => new[] { "그거 원래 둘이 타야 되는 거야." }, "eun" => new[] { "나 피아노 가기 전에 한 번만 타자." }, _ => new[] { "나도 탈래!" } }); StartCoroutine(Come(pal)); yield return Over(.4f, u => { ph = Mathf.Lerp(Mathf.Sign(a0) * Lim, -Lim, Ease(u)); Snd_(u); }); yield return Climb(true); while (!here) { Hold(me, 1, 0, 0); yield return null; }
        t.talk.Hint("왼쪽 단추", "땅 차기", "E", "내리기"); ph = -Lim; om = 0; float s = 0, hopMe = 0, hopPal = 0, vMe = 0, vPal = 0, ground = 0, palAt = 0, tm = 0; int good = 0; bool cried = false; float cd = 0;
        while (true)
        {
            yield return null; s += dt; tm += dt; cd -= dt; bool low = ph <= -Lim + .004f, high = ph >= Lim - .004f; if (low) ground += dt; if (high) palAt += dt; om += (-om * .25f + (low ? 0 : 0) - .35f * Mathf.Sin(ph * 2)) * dt; om += (low || high ? 0 : -Mathf.Sign(om) * .05f) * dt;
            bool click = Pad.Click || Robot && low && ground > R(.02f, .3f); if (click && cd <= 0) { cd = .25f; if (ph < -Lim + .05f) { float q = Mathf.Clamp01(1 - ground / .35f); om = 1.25f + 1.15f * q; if (q > .6f) good++; else good = 0; Snd("teok", .4f + q * .4f, .8f); Dust(End(1) - Vector3.up * .3f, 5 + (int)(q * 10)); ground = 0; } } if (high && palAt > .10f + .18f * Mathf.PerlinNoise(tm, 0)) { om = -(1.35f + .5f * Random.value + good * .08f); palAt = 0; }
            ph += om * dt; if (ph < -Lim) { ph = -Lim; float v = -om; ground = 0; Snd("kung", Mathf.Clamp01(v * .16f), 1.6f); Snd(Squeak, .15f, .7f); if (v > 1.7f) { vMe = v * .55f; hopMe = .001f; } om = 0; } if (ph > Lim) { ph = Lim; float v = om; palAt = 0; Snd("kung", Mathf.Clamp01(v * .16f), 1.75f); Snd(Squeak, .15f, .8f); if (v > 1.9f) { vPal = v * .75f; hopPal = .001f; Dust(End(-1) - Vector3.up * .3f, 12); if (!cried || Random.value < .3f) { cried = true; Tell(pal.folk, pal.name switch { "hyun" => new[] { "그렇게 세게 차는 거 아닌데." }, "eun" => new[] { "나 엉덩이 아프단 말이야!" }, _ => new[] { "오빠, 더 높이!" } }); } } om = 0; }
            if (hopMe > 0) { vMe -= 9.8f * dt; hopMe = Mathf.Max(0, hopMe + vMe * dt); } if (hopPal > 0) { vPal -= 9.8f * dt; hopPal = Mathf.Max(0, hopPal + vPal * dt); } Hold(me, 1, 0, hopMe); Hold(pal, -1, 0, hopPal); if (good == 4) { good = 5; Say("더 높이 띄워 줄까?"); } if (Out(s, 9, .8f)) break;
        }
        // 내리기. 내가 아래일 때까지 기다렸다가 훌쩍
        t.talk.Hint(); float w8 = 0; while (ph > -Lim + .02f && w8 < 1.5f) { yield return null; w8 += dt; om = Mathf.Min(om, 0) - 5 * dt; ph = Mathf.Max(-Lim, ph + om * dt); Hold(me, 1, 0, 0); Hold(pal, -1, .1f, 0); } var up = Climb(false); while (up.MoveNext()) { Hold(pal, -1, .1f, 0); yield return null; } om = 0; bool hit = false; while (!hit) { yield return null; Fall(); } void Fall() { if (hit) return; om += 9 * dt; ph += om * dt; if (ph >= Lim) { ph = Lim; hit = true; om = 0; Snd("kung", .8f, 1.3f); Dust(End(-1) - Vector3.up * .3f, 26); } Hold(pal, -1, .3f, 0); }
        Tell(pal.folk, pal.name switch { "hyun" => new[] { "내린다고 말을 해야지. 나 혀 깨물었어." }, "eun" => new[] { "말도 안 하고 내리는 게 어딨어?" }, _ => new[] { "오빠 치사해! 나 다 이를 거야!" } }); Say("푸하하."); yield return W(.8f); back = 0; Mulli.Of(pal).Stop(); pal.Off(); pal.hop = 0; pal.transform.rotation = Quaternion.Euler(0, 180, 0); var pp = pal.transform.position; yield return Over(.3f, u => pal.transform.position = Vector3.Lerp(pp, V(x, -1.85f), Ease(u)) + Vector3.up * .15f * Mathf.Sin(u * Mathf.PI)); StartCoroutine(Go_(pal, home, hy)); back = 3;
        void Snd_(float u) { if (u == 1) Snd("kung", .3f, 1.6f); }
    }
    // 판을 다리 사이에 끼고 뒤에서 들어감. 나올 땐 거꾸로
    static readonly Acting.Pose Over_ = new Acting.Pose().Hip(0, -.01f, 0, 10).Back(6, 0, 0, 4, 0, 0).Head(8).Hand(.16f, .56f, .16f, -.16f, .56f, .16f).Elbow(1, 1, .5f, .5f).Foot(.125f, 0, 0, -.125f, 0, 0).Tip(0, 0, 14, -14);
    IEnumerator Climb(bool on)
    {
        var seat = End(1); var q = new Vector3(stand.x, 0, seat.z); float s = 0;
        if (on) { me.Go(Over_, 7); while (s < 1) { s = Mathf.Min(1, s + dt / .55f); me.hop = .012f; float w = s * 3, a = Mathf.Floor(w), f = Ease(w - a); T.SetPositionAndRotation(Vector3.Lerp(stand, q, Mathf.Min(1, (a + f) / 3)) + Vector3.up * .018f * Mathf.Sin((w - a) * Mathf.PI), Quaternion.identity); if ((int)a != (int)((s - dt / .55f) * 3)) Snd("sabak", .3f, 1); yield return null; } }
        s = 0; var low = T.position; var r0 = T.rotation; if (!on) { M.Stop(); me.Go(Over_, 7); }
        while (s < 1) { s = Mathf.Min(1, s + dt / .28f); if (on) { Hold(me, 1, 0, 0); var to = T.position; var r = T.rotation; me.reachW = me.reachW2 = s; T.SetPositionAndRotation(Vector3.Lerp(low, to, Ease(s)), Quaternion.Slerp(Quaternion.identity, r, Ease(s))); } else { me.hop = .012f; me.reachW = me.reachW2 = 1 - s; T.SetPositionAndRotation(Vector3.Lerp(low, q, Ease(s)), Quaternion.Slerp(r0, Quaternion.identity, Ease(s))); } yield return null; }
        if (on) yield break; s = 0; me.reachW = me.reachW2 = 0; while (s < 1) { s = Mathf.Min(1, s + dt / .4f); T.position = Vector3.Lerp(q, stand, Ease(s)); yield return null; } me.Off(); me.hop = 0;
    }
    bool here; IEnumerator Come(Acting pal) { here = false; bool left = pal.transform.position.x > -x * 1 - 0; yield return ChNol.Stroll(pal, V(-6.5f, -1.2f), 0, 2.9f); yield return ChNol.Stroll(pal, V(x, -1.85f), 180, 2.6f); var p = pal.transform.position; yield return Over(.4f, u => { Hold(pal, -1, .1f, 0); var to = pal.transform.position; pal.transform.position = Vector3.Lerp(p, to, Ease(u)) + Vector3.up * .22f * Mathf.Sin(u * Mathf.PI); }); here = true; while (mine && !t.talk) yield return null; float s = 0; while (s < .1f) { s += dt; Hold(pal, -1, .1f, 0); yield return null; } }
    IEnumerator Go_(Acting pal, Vector3 home, float hy) { yield return ChNol.Stroll(pal, V(-6.5f, -1.8f), 0, 1.5f); yield return ChNol.Stroll(pal, home, hy, 1.5f, 9); taken = false; }
}
