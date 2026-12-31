using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 우리 집에 있는 추억 물건
public static class ChJip
{
    public static void Lay(Toucher t)
    {
        Jeonhwa.Lay("Jip", t); Ch.Put<Geim>("게임기 하기", Ch.V(-1.54f, -.30f), Ch.V(-1.06f, -.44f), .62f, .26f);
        Ch.Put<Seon>("선풍기", Ch.V(-1.10f, -1.95f), Ch.V(-.68f, -1.53f), .7f, .98f);
        { var so = Ch.Put<Seorap>("서랍 열기", Ch.V(4.735f, -.49f, .46f), Ch.V(4.20f, -.36f), .45f, .16f); so.transform.rotation = Quaternion.Euler(0, 90, 0); so.face = 270; }
        { var jo = Ch.Put<Jorip>("로보 만들기", Ch.V(4.86f, -1.06f, .7105f), Ch.V(4.45f, -1.27f), .45f, .20f); jo.transform.rotation = Quaternion.Euler(0, 90, 0); }
        Ch.Put<Nok>("라디오 틀기", Ch.V(4.93f, -.50f, .706f), Ch.V(4.42f, -.50f), .5f, .30f);
        Ch.Put<Byeol>("불 끄고 눕기", Ch.V(2.347f, -.14f, 1.15f), Ch.V(2.62f, -.17f), .5f, .16f);
        Ch.Put<Jangrong>("장롱 스티커", Ch.V(4.065f, .42f, .98f), Ch.V(3.92f, .02f), .5f, .30f);
        Ch.Put<Ibul>("이불 집 만들기", Ch.V(.62f, -1.42f, .92f), Ch.V(.98f, -.40f), .6f, .22f);
        Ch.Put<Deung>("아빠 등 밟기", Ch.V(Deung.X - .45f, Deung.Y, .30f), Ch.V(Deung.X - .30f, Deung.Y - .52f), .60f, .30f).face = 180;
        Ch.Put<Dungji>("빈 상자", Ch.V(2.0f, 3.05f), Ch.V(1.34f, 3.05f), .7f, .20f);
    }
}

// ── 게임팩 꽂는 게임기 ── 팩 고르고, 핀에 낀 먼지를 불고, 눌러 꽂고, 켬. 잘 안 꽂히거나 먼지가 남으면 화면이 깨져서 다시 불거나 때려야 나옴
// 화면 속 게임은 Scripts/Orak/Pan*.cs. 팩 그림은 blender/labels12.py
public partial class Geim : Ch      // 이야기에서 쓰는 나머지 반쪽은 Iyagi/GeimIyagi.cs
{
    static readonly string[] Kind = { "콩콩", "서커스", "탱크", "오리", "합본" }, Name = { "콩콩이 대모험", "불고리 서커스", "깡통 탱크", "오리 우체부", "999 합본" }; static readonly float[][] Mark_ = { new[] { 4500f, 11000, 20000 }, new[] { 6000f, 18000, 36000 }, new[] { 2500f, 6000, 12000 }, new[] { 9000f, 22000, 40000 } };
    const int N = 5; static readonly float[,] dust = new float[N, 5]; static int slot = -1; static bool made; static float seat = 1; public static int want = -1;
    Transform con, pad, box; readonly Transform[] pack = new Transform[N]; readonly Transform[] fluff = new Transform[5]; Transform led; LineRenderer cord; AudioSource tvs, puff; Jit tv; Renderer face; Light glow; Texture2D tex; Color32[] mess; Pan g; string now; int pick; bool power, broken; int how, tries, whack; float late, lift, tilt, press; string say;
    static readonly Dictionary<string, float> hard = new Dictionary<string, float>();
    Vector3 C => transform.position; Vector3 B => V(-1.53f, -.62f); Vector3 Slot => con.TransformPoint(0, .073f, -.02f);

    void Start()
    {
        if (!made) { made = true; for (int k = 0; k < N; k++) for (int i = 0; i < 5; i++) dust[k, i] = R(.25f, 1); }
        transform.rotation = Quaternion.identity; con = Chu("gam", transform); con.localRotation = Front; led = Lump(new Color32(60, 14, 12, 255), new Vector3(.007f, .004f, .007f), false, .8f, con); led.localPosition = new Vector3(0, .0515f, .074f); pad = Chu("gpad", transform); Rest(); Wall(C + Vector3.up * .05f, new Vector3(.19f, .10f, .25f));
        // 신발 상자에 꽂아 둔 팩들
        box = new GameObject("팩 상자").transform; box.SetPositionAndRotation(B, Front); void Side(Vector3 p, Vector3 s) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(q.GetComponent<Collider>()); q.transform.SetParent(box, false); q.transform.localPosition = p; q.transform.localScale = s; q.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(new Color32(196, 150, 98, 255), .12f); }
        Side(new Vector3(0, .002f, 0), new Vector3(.140f, .004f, .166f)); foreach (int s in new[] { -1, 1 }) { Side(new Vector3(s * .070f, .026f, 0), new Vector3(.004f, .052f, .170f)); Side(new Vector3(0, .026f, s * .083f), new Vector3(.140f, .052f, .004f)); } Wall(B + Vector3.up * .05f, new Vector3(.18f, .10f, .15f));
        for (int k = 0; k < N; k++) { pack[k] = Chu("pack", box); Label(pack[k], k); if (k == slot) { pack[k].SetParent(con, false); pack[k].localPosition = new Vector3(0, .073f, -.02f); } else Home(k, 0); }
        for (int i = 0; i < 5; i++) {
            // 솜털처럼 뭉친 먼지. 납작한 것 여러 개를 흩어 붙임
            fluff[i] = new GameObject("먼지").transform; fluff[i].SetParent(transform, false);
            for (int k = 0; k < 7; k++) { var q = Lump(k % 2 == 0 ? new Color32(158, 150, 138, 255) : new Color32(124, 117, 107, 255), new Vector3(R(.004f, .009f), R(.0015f, .003f), R(.003f, .006f)), false, 0, fluff[i]); q.localPosition = new Vector3(R(-.007f, .007f), R(-.001f, .003f), R(-.004f, .004f)); q.localRotation = Quaternion.Euler(R(-30, 30), R(0, 180), R(-30, 30)); }
            fluff[i].gameObject.SetActive(false);
        }
        cord = new GameObject("줄").AddComponent<LineRenderer>(); cord.transform.SetParent(transform, false); cord.useWorldSpace = true; cord.positionCount = 20; cord.widthMultiplier = .0046f; cord.numCornerVertices = 2; cord.sharedMaterial = Stuff.One.Plain(new Color32(40, 42, 50, 255), .3f); Cord_();
        puff = Loop(Sfx.New("팩 부는 소리", 1.2f, (x, r) => { w1 += (Rnd(r) - w1) * .30f; w2 += (w1 - w2) * .05f; return (w1 - w2) * .8f; })); foreach (var q in t0.things) if (q is Jit j && j.kind == "tv") tv = j;
    }
    static readonly Quaternion Front = Quaternion.Euler(0, -90, 0); static float w1, w2; Toucher t0 => Chueok.boy;
    void OnDestroy() { if (tex) Destroy(tex); }
    static Material labels; void Label(Transform p, int k)
    {
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "딱지"; q.transform.SetParent(p, false); q.transform.localPosition = new Vector3(0, .010f, .0094f); q.transform.localRotation = Quaternion.Euler(0, 180, 0); q.transform.localScale = new Vector3(.082f, .0496f, 1); var r = q.GetComponent<Renderer>(); if (!labels) { labels = new Material(Stuff.One.plainMat); labels.SetColor("_BaseColor", Color.white); labels.SetTexture("_BaseMap", Stuff.One.packs); labels.SetFloat("_Smoothness", .45f); }
        var m = new Material(labels); m.SetTextureScale("_BaseMap", new Vector2(1 / 3f, .484375f)); m.SetTextureOffset("_BaseMap", new Vector2(k % 3 / 3f, 1 - (k / 3 + 1) * .484375f)); r.sharedMaterial = m;
    }
    void Home(int k, float up) { pack[k].SetParent(box, false); pack[k].localPosition = new Vector3(0, .046f + up, .054f - k * .027f); pack[k].localRotation = Quaternion.Euler(-16 + up * 200, 0, 0); }
    void Rest() { padJ = false; pad.SetParent(transform, false); pad.position = C + new Vector3(-.24f, 0, -.10f); pad.rotation = Quaternion.Euler(0, 72, 0); }
    void Cord_()
    {
        var a = con.TransformPoint(.09f, .012f, .098f); var b_ = pad.TransformPoint(0, .008f, -.026f); float len = 1.05f, d = Vector3.Distance(a, b_); var side = Vector3.Cross(Vector3.up, (b_ - a).normalized) * Mathf.Max(0, len - d) * .35f; for (int i = 0; i < 20; i++) { float u = i / 19f; var p = Vector3.Lerp(a, b_, u) + side * Mathf.Sin(u * Mathf.PI) * Mathf.Cos(u * 5); float y = Mathf.Lerp(a.y, b_.y, u * u * u * u); p.y = Mathf.Max(.004f, y); cord.SetPosition(i, p); }
    }
    void LateUpdate() { if (mine || live) Cord_(); }

    // 카메라. 블렌더 좌표로 적음
    void Eye(float x, float y, float z, Vector3 at, float fov) { var p = V(x, y, z); t.cam.shot = new Pose(p, Quaternion.LookRotation(at - p)); t.cam.shotFov = fov; t.cam.shooting = true; t.talk.low = true; }
    IEnumerator Near_(Vector3 at, float gap, float s = .34f, float side = .13f) { var p0 = T.position; var q0 = T.rotation; var q1 = Quaternion.LookRotation(Vector3.right); var p1 = at - q1 * new Vector3(side, 0, gap); p1.y = p0.y; yield return Over(s, u => { T.SetPositionAndRotation(Vector3.Lerp(p0, p1, Ease(u)), Quaternion.Slerp(q0, q1, Ease(u))); }); }
    static readonly Acting.Pose Knee = new Acting.Pose().Hip(0, -.315f, -.05f, 10).Back(12, 0, 0, 10, 0, 0).Head(18).Hand(.13f, .42f, .20f, -.13f, .40f, .18f).Elbow(1.2f, 1.2f, .3f, .3f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78),
        Bow = new Acting.Pose().Hip(0, -.315f, .02f, 34).Back(18, 0, 0, 14, 0, 0).Head(-2).Hand(.12f, .22f, .34f, -.12f, .20f, .30f).Elbow(1.3f, 1.3f, .2f, .2f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78),
        Huff = new Acting.Pose().Hip(0, -.315f, -.05f, 4).Back(4, 0, 0, 4, 0, 0).Head(6).Hand(.10f, .48f, .24f, -.10f, .48f, .24f).Elbow(1.4f, 1.4f, .7f, .7f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78),
        Cross = new Acting.Pose().Hip(0, -.452f, 0, -4).Back(12, 0, 0, 12, 0, 0).Head(-14).Hand(.08f, .32f, .24f, -.08f, .32f, .24f).Elbow(1.3f, 1.3f, .4f, .4f).Foot(-.09f, .030f, .17f, .10f, .030f, .22f).Tip(24, 24, 66, -66);

    protected override IEnumerator Do()
    {
        if (story != null) { yield return story(this); yield break; } tries = whack = 0; t.cam.near = 1; me.Go(Knee, 3); Snd("teok", .2f, 1.2f); pick = slot >= 0 ? slot : want >= 0 ? want % N : pick; int step = slot < 0 ? 0 : 3; float t1 = 0; yield return Near_(C, .40f, .4f);
        while (step >= 0)
        {
            if (step == 0) { yield return Choose(); step = pick < 0 ? -1 : 1; if (pick < 0) pick = 0; }
            else if (step == 1) { yield return Blow(); step = 2; }
            else if (step == 2) { yield return Push(); step = 3; }
            else
            {
                Eye(-1.06f, .10f, .62f, C + Vector3.up * .06f, 30); if (Vector3.Distance(T.position, C) > .60f) yield return Near_(C, .40f); me.Go(Knee, 3); t.talk.Hint("E", "켜기", "Q", "팩 바꾸기", "Esc", "그만"); t1 = 0; int go = 0; while (go == 0) { yield return null; t1 += dt; if (Pad.Use || Robot && t1 > .5f) go = 1; else if (Pad.Again) go = 2; else if (Pad.Back) go = 3; }
                if (go == 3) break; if (go == 2) { yield return Pull(); yield return Back_(); step = 0; continue; } yield return Switch(true); int r = broken ? 0 : 1; while (r == 0) { yield return Fix(); r = fix; } if (r == 2) { step = 1; continue; } if (r == 3) break; yield return Sit_(); yield return Play_(); if (next == 2) { yield return Switch(false); yield return Pull(); yield return Back_(); step = 0; } else { yield return Switch(false); break; }
            }
        }
        t.talk.Hint(); Unshot(); yield return Drop(.2f); jwin = padJ = false; if (jip) Destroy(jip.gameObject); me.Go(Acting.Stand, 3); yield return W(.25f); var a = T.position; var e = stand; e.y = a.y; yield return Over(.3f, u => T.position = Vector3.Lerp(a, e, Ease(u))); me.Off();
    }

    // 팩이랑 패드를 진짜로 쥔 손. jb가 0이면 팩 위를 손바닥으로 덮고, 1이면 옆을 밑에서 받치고 엄지로 누름
    Late jip; bool jwin, padJ; float jb;
    void Jwigo() { jwin = true; if (!jip) jip = JipSon.Dwi(Jwi_); }
    void Jwi_()
    {
        if (!me) return; if (padJ && pad) { for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; JipSon.Daegi(me, i, pad.TransformPoint(-s * .042f, .001f, .004f), T.rotation * new Vector3(-s * .50f, .42f, .75f), pad.up + T.right * (-s * .15f), .001f, i == 0 ? me.reachW : me.reachW2, T.rotation * new Vector3(s, -1, 0)); } return; }
        if (!jwin || pick < 0 || !pack[pick]) return; var p = pack[pick]; var f = T.forward; var top = p.TransformPoint(0, .034f, 0);
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? 1 : -1, k = i == 0 ? jb : 1; var c = Vector3.Lerp(top, p.TransformPoint(-s * .040f, .004f, 0), k); var z = Vector3.Slerp(Vector3.ProjectOnPlane(f + T.up * .3f, p.up).normalized, (f * .94f - T.right * (s * .35f)).normalized, k); var n = Vector3.Slerp(-p.up, (p.forward * .72f - T.right * (s * .70f)).normalized, k);      // 밑에서 비스듬히 받침. 손바닥을 똑바로 뒤집으면 손목이 어느 쪽으로 돌지 몰라 손이 떨어져 나감
            JipSon.Daegi(me, i, c, z, n, Mathf.Lerp(.001f, .0085f, k), Mathf.Clamp01(i == 0 ? me.reachW : me.reachW2), T.rotation * new Vector3(s, -1, 0));
        }
    }

    // ① 상자에서 고르기. 고른 팩이 살짝 올라옴
    IEnumerator Choose()
    {
        t.talk.Hint(); Eye(-1.08f, -.26f, .70f, B + new Vector3(-.03f, .07f, 0), 24); me.Go(Bow, 3.4f); yield return Near_(B, .40f); float slide = 0, s = 0; int was = -1; me.reachW = 0;
        while (true)
        {
            yield return null; s += dt; slide += (Pad.Stroke().x + Pad.Stroke().y) * 15 + (Pad.Move.x + Pad.Move.y) * dt * 6; if (Mathf.Abs(slide) > 1) { pick = Mathf.Clamp(pick + (slide > 0 ? 1 : -1), 0, N - 1); slide = 0; } if (Robot && want < 0 && s > .5f && s < 1.3f) pick = (int)(s * 5) % N;
            if (pick != was) { was = pick; Snd("tok", .22f, 1.5f + pick * .08f); t.talk.Hint("E", Name[pick], "A D", "고르기", "Esc", "그만"); } for (int k = 0; k < N; k++) { float y = pack[k].localPosition.y - .046f; Home(k, Mathf.Lerp(y, k == pick ? .034f : 0, 1 - Mathf.Exp(-16 * dt))); }
            me.reach = Vector3.Lerp(me.reachW < .05f ? pack[pick].TransformPoint(-.05f, .05f, 0) : me.reach, pack[pick].TransformPoint(-.040f, .058f, .004f), 1 - Mathf.Exp(-14 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 5); if (Pad.Back) { yield return Over(.15f, u => { for (int k = 0; k < N; k++) Home(k, (pack[k].localPosition.y - .046f) * (1 - u)); }); pick = -1; yield return Drop(.15f); yield break; } if (Pad.Use || Pad.Click || Robot && s > (want < 0 ? 1.7f : .8f)) break;
        }
        for (int i = 0; i < N; i++) if (i != pick) Home(i, 0); Snd("sabak", .35f, 1.3f); var p = pack[pick]; Vector3 a = p.position, b_ = a + new Vector3(-.10f, .20f, 0); p.SetParent(null, true); jb = 0; Jwigo(); yield return Over(.26f, u => { p.position = Vector3.Lerp(a, b_, Ease(u)); me.reach = p.TransformPoint(-.02f, .052f, .006f); }); if (R(0, 1) < .35f && tries == 0 && story == null) t.MeHan(new[] { "이거 누나보다 잘해야 되는데.", "이거 불고리에서 맨날 죽는데.", "이거 덕배한테 언제 돌려주지.", "이거 하다가 엄마한테 뺏겼었는데.", "이거 진짜 구백구십구 개 다 있나." }[pick]);
    }

    // ② 불기. 팩을 입 앞에서 좌우로 움직여 핀에 낀 먼지를 날림. 숨이 차면 뗐다가 다시
    IEnumerator Blow()
    {
        var p = pack[pick]; Jwigo(); me.Go(Huff, 3.2f); t.talk.Hint(); { var hd = Quaternion.Euler(0, 180, 0); var m1 = T.position + Vector3.up * .665f + hd * Vector3.forward * .16f; Eye0(m1 + hd * new Vector3(.46f, .30f, .30f), m1 + hd * new Vector3(0, -.012f, .035f), 24); var from = p.position; var fr = p.rotation; float u0 = 0; yield return Turn_(180, () => { u0 = Mathf.Min(1, u0 + dt / .32f); p.SetPositionAndRotation(Vector3.Lerp(from, T.position + T.rotation * new Vector3(.03f, .56f, .30f), Ease(u0)), Quaternion.Slerp(fr, Quaternion.LookRotation(Vector3.up, T.forward), Ease(u0))); jb = Ease(Mathf.Min(1, u0 * 1.8f)); me.reach = p.TransformPoint(-.062f, .010f, -.008f); }); } var m0 = b.Mouth; Vector3 f = T.forward, r = T.right; m0.y = T.position.y + .665f; void Eye_() => Eye0(m0 + f * .30f + r * .46f + Vector3.up * .30f, m0 + f * .035f - Vector3.up * .012f, 24); Eye_(); Vector3 pa = p.position; var ra = p.rotation; var rb = Quaternion.LookRotation(Vector3.up + f * -.25f, f); float off = 0, air = 1, s = 0, spat = 0; bool on = false; int blows = 0;
        Vector3 At() => b.Mouth + f * .084f + r * off - Vector3.up * .004f; void Hands() { me.reach = p.TransformPoint(-.076f, .012f, -.014f); me.reach2 = p.TransformPoint(.076f, .012f, -.014f); } for (int i = 0; i < 5; i++) { fluff[i].SetParent(p, false); fluff[i].gameObject.SetActive(true); fluff[i].localPosition = new Vector3(-.042f + i * .021f, -.0360f, .0045f); Fluff(i); }
        yield return Over(.42f, u => { p.SetPositionAndRotation(Vector3.Lerp(pa, At(), Ease(u)), Quaternion.Slerp(ra, rb, Ease(u))); Hands(); me.reachW = 1; me.reachW2 = Ease(u); }); puff.volume = 0; puff.Play(); t.talk.Hint("왼쪽 단추", "불기", "마우스", "옮기기", "E", "꽂기");
        while (true)
        {
            yield return null; s += dt; m0 = Vector3.Lerp(m0, b.Mouth, 1 - Mathf.Exp(-3 * dt)); Eye_(); off = Mathf.Clamp(off + Vector3.Dot(Flat(Pad.Stroke()), r) * .55f + Vector3.Dot(Flat(Pad.Move), r) * dt * .10f, -.052f, .052f); if (Robot) off = Mathf.Lerp(-.05f, .05f, Mathf.PingPong(s * .55f, 1)); bool hit = Robot ? s % 1.5f < 1.05f && s > .3f : Pad.Hit; if (hit && !on && air > .3f) { on = true; blows++; me.Kick(12, 40); } if (!hit || air <= 0) on = false; air = Mathf.Clamp01(air + (on ? -.85f : 1.5f) * dt); float k = on ? Mathf.Clamp01(air * 2.2f) : 0; puff.volume = Mathf.Lerp(puff.volume, k * .55f, dt * 18); puff.pitch = 1.05f + .25f * k;
            me.shake = k * .002f; p.SetPositionAndRotation(At(), rb * Quaternion.Euler(0, 0, -off * 160)); Hands(); if (k > 0 && Random.value < dt * 34) Spray(b.Mouth + f * .02f, f * 1.1f, .10f, 1, .018f, .16f, new Color(1, 1, 1, .10f), false);
            for (int i = 0; i < 5; i++) { float d = Mathf.Abs(-(-.042f + i * .021f) - off); if (k <= 0 || dust[pick, i] <= 0 || d > .017f) continue; float w = dt * 2.6f * k * (1 - d / .022f); dust[pick, i] = Mathf.Max(0, dust[pick, i] - w); Fluff(i); if (Random.value < dt * 26) Spray(fluff[i].position, f * .5f + Vector3.up * .35f, .28f, 2, .012f, .7f, new Color(.62f, .59f, .53f, .8f), false); if (dust[pick, i] <= 0) { Snd("tok", .10f, 2.4f); Spray(fluff[i].position, f * .4f + Vector3.up * .4f, .4f, 7, .013f, .9f, new Color(.62f, .59f, .53f, .8f), false); if (spat == 0 && R(0, 1) < .3f) { spat = 1; if (story == null) t.MeHan("퉤, 입에 먼지 들어갔어."); } } }
            if (s > .4f && Pad.Use || Pad.Back || Robot && (Dirt(pick) < .02f || s > 9 || tries == 0 && s > 2.2f)) break;
        }
        puff.Stop(); foreach (var q in fluff) { q.gameObject.SetActive(false); q.SetParent(transform, false); } me.shake = 0; pa = p.position; ra = p.rotation; float u1 = 0; yield return Turn_(90, () => { u1 = Mathf.Min(1, u1 + dt / .32f); p.position = Vector3.Lerp(pa, T.position + T.rotation * new Vector3(.06f, .52f, .30f), Ease(u1)); me.reach = p.TransformPoint(-.052f, .010f, 0); me.reachW2 = Mathf.MoveTowards(me.reachW2, 0, dt * 5); }); me.reachW2 = 0;
    }
    void Eye0(Vector3 p, Vector3 at, float fov) { t.cam.shot = new Pose(p, Quaternion.LookRotation(at - p)); t.cam.shotFov = fov; t.cam.shooting = true; t.talk.low = true; }
    void Fluff(int i) { float k = dust[pick, i]; fluff[i].localScale = Vector3.one * (k > 0 ? .35f + .85f * Mathf.Sqrt(k) : 0); }
    static float Dirt(int k) { float s = 0; for (int i = 0; i < 5; i++) s += dust[k, i]; return s / 5; }
    IEnumerator Turn_(float yaw, System.Action each = null) { var a = T.rotation; var b_ = Quaternion.Euler(0, yaw, 0); yield return Over(.32f, u => { T.rotation = Quaternion.Slerp(a, b_, Ease(u)); T.position = new Vector3(T.position.x, T.position.y, T.position.z); each?.Invoke(); }); }

    // ③ 꽂기. 마우스를 아래로 밀면 손이 내려가고, 끝에서 뻑뻑함
    IEnumerator Push()
    {
        var p = pack[pick]; Jwigo(); Eye(-1.06f, .10f, .62f, C + Vector3.up * .06f, 27); me.Go(Bow, 3.2f); Vector3 pa = p.position; var ra = p.rotation; p.SetParent(null, true); var rb = con.rotation; Vector3 At(float d) => Slot + Vector3.up * (.085f * (1 - d)); void Hold_() { me.reach = p.TransformPoint(-.02f, .052f, .006f); me.reachW = 1; } var t0_ = T.position; var t1_ = C - Quaternion.LookRotation(Vector3.right) * new Vector3(.13f, 0, .40f); t1_.y = t0_.y;
        yield return Over(.38f, u => { T.position = Vector3.Lerp(t0_, t1_, Ease(u)); p.SetPositionAndRotation(Vector3.Lerp(pa, At(0), Ease(u)), Quaternion.Slerp(ra, rb, Ease(u))); jb = 1 - Ease(Mathf.Min(1, u * 1.3f)); Hold_(); }); float d = 0, s = 0; t.talk.Hint("마우스", "아래로 꾹"); bool hitch = false;
        while (d < 1) { yield return null; s += dt; float v = -Pad.Stroke().y * 9 - Pad.Move.y * dt * 1.6f; if (Robot) v = dt * 1.4f; if (d > .55f && v > 0) { v *= .42f; if (!hitch) { hitch = true; Snd("sabak", .3f, .9f); } } d = Mathf.Clamp(d + v, 0, 1); p.position = At(d) + con.right * (d > .55f && v > 0 ? .0012f * Mathf.Sin(s * 60) : 0); Hold_(); if (d > .7f && Pad.Use) break; }
        seat = d; if (d >= 1) { Snd("tagak", .7f, .8f); Snd("teok", .35f, 1.5f); me.Kick(1, -.5f); } p.SetParent(con, true); slot = pick; whack = 0; yield return W(.15f); yield return Drop(.2f); jwin = false;
    }
    IEnumerator Pull() { var p = pack[slot]; pick = slot; Eye(-1.06f, .10f, .62f, C + Vector3.up * .06f, 27); if (Vector3.Distance(T.position, C) > .60f) yield return Near_(C, .42f); me.Go(Bow, 3.4f); yield return Hand(p.TransformPoint(-.02f, .052f, .006f), .28f); p.SetParent(null, true); jb = 0; Jwigo(); Snd("tagak", .4f, 1.3f); var a = p.position; yield return Over(.22f, u => { p.position = a + Vector3.up * .16f * Ease(u) - Vector3.right * .06f * u; me.reach = p.TransformPoint(-.02f, .052f, .006f); }); slot = -1; }
    IEnumerator Back_() { var p = pack[pick]; yield return Near_(B, .40f); var a = p.position; var ra = p.rotation; Home(pick, .05f); var e = p.position; var re = p.rotation; p.SetParent(null, true); yield return Over(.25f, u => { p.SetPositionAndRotation(Vector3.Lerp(a, e, Ease(u)), Quaternion.Slerp(ra, re, u)); me.reach = p.TransformPoint(-.040f, .058f, .004f); }); jwin = false; Home(pick, 0); Snd("tok", .3f, 1.2f); }

    // ④ 켜기. 먼지가 남았거나 덜 꽂혔으면 깨진 화면
    IEnumerator Switch(bool on)
    {
        t.talk.Hint(); if (Vector3.Distance(T.position, C) > .60f) yield return Near_(C, .42f); me.Go(Bow, 3.4f); if (on) Eye(-.40f, -1.04f, .92f, V(-1.60f, -.46f, .60f), 46); yield return Hand(con.TransformPoint(-.070f, .062f, .066f), .26f); Snd("tagak", .6f, 1.1f); power = on; Lamp(); if (!on) { Off_(); yield return Drop(.2f); yield break; }
        if (!face) Screen_(); now = Kind[slot]; g = Pan.New(now, Random.Range(0, 9999)); Wire(); g.best = PlayerPrefs.GetInt(Key_, 0); if (hard.TryGetValue(now, out var h)) g.Hard = h; Begin();  tries++; float ok = Mathf.Clamp01(1.02f - Dirt(slot) * 1.15f - (1 - seat) * 1.5f); broken = force >= 0 ? force == 1 : Robot ? tries < 3 : Random.value > ok; how = Random.Range(0, 3); if (Robot) how = tries - 1; if (broken) for (int i = 0; i < 90; i++) g.Step(.03f, default);
        face.enabled = glow.enabled = true; float s = 0; while (s < .32f) { yield return null; s += dt; Noise(1 - s / .32f); } if (broken) { Sfx.Bip(tvs, 90, 88, .5f, .22f); Show(); Say(tries == 1 ? new[] { "아, 또 이러네. 어제는 됐는데.", "먼지 다 불었는데 왜 이래." } : new[] { "누나가 하면 한 번에 되던데.", "더 세게 불어야 되나.", "아, 만화 시작하기 전에 해야 되는데." }); } else { Show(); Sfx.Bip(tvs, 660, 660, .08f, .2f); Sfx.Bip(tvs, 990, 990, .16f, .2f); if (tries > 1) Say("어, 나온다. 이제 건드리면 안 돼.", "아, 진짜. 이제 나오네."); } yield return Drop(.2f);
    }
    void Begin() { if (g is PanHap) g.Play(); else g.Demo(); } int fix; void Lamp() { led.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(power ? new Color32(255, 60, 40, 255) : new Color32(60, 14, 12, 255), .8f); }
    void Off_() { if (face) face.enabled = glow.enabled = false; power = broken = false; g = null; if (tvs) Sfx.Bip(tvs, 300, 60, .12f, .12f); }
    // 깨진 화면. 껐다 켜기, 때리기, 다시 빼서 불기. fix 0 아직, 1 나옴, 2 다시 불기, 3 그만
    IEnumerator Fix()
    {
        me.Go(Knee, 3); t.talk.Hint("Q", "빼서 불기", "Space", "때리기", "Esc", "끄기"); float s = 0; fix = 0;
        while (true)
        {
            yield return null; s += dt; Tick(default); if (Pad.Again || Robot && s > 1.4f && whack > 1) { yield return Switch(false); yield return Pull(); fix = 2; yield break; } if (Pad.Back) { yield return Switch(false); fix = 3; yield break; }
            if (Pad.Use) { yield return Switch(false); yield return W(.15f); yield return Switch(true); fix = broken ? 0 : 1; yield break; }
            if (Pad.Click || Robot && s > .9f && whack < 2)
            {
                t.talk.Hint(); me.Go(Bow, 4); var top = con.TransformPoint(-.02f, .075f, .055f); yield return Hand(top + Vector3.up * .20f - Vector3.right * .05f, .16f); yield return Over(.07f, u => me.reach = Vector3.Lerp(top + Vector3.up * .20f - Vector3.right * .05f, top, u * u)); Snd("teok", .6f, .8f); Snd("tok", .5f, .6f); me.Kick(1, -.6f); whack++; var c0 = con.localPosition; Dust(top - Vector3.up * .06f, 4); how = (how + 1) % 3; if (!Robot && Random.value < (whack > 4 ? .08f : .24f)) { broken = false; Begin(); }
                yield return Over(.22f, u => { con.localPosition = c0 + new Vector3(0, .010f * Mathf.Sin(u * 9.4f) * (1 - u), 0); con.localRotation = Front * Quaternion.Euler(3 * Mathf.Sin(u * 14) * (1 - u), 0, 0); Noise(1 - u); }); con.localPosition = c0; con.localRotation = Front; Show(); yield return Drop(.18f); if (!broken) { Say("역시 안 되면 때려야 돼."); fix = 1; yield break; } if (whack == 3) Say("아, 엄마가 듣겠다."); yield break;
            }
        }
    }

    // ⑤ 뒤로 물러나 양반다리로 앉음. 패드를 두 손으로 쥠
    int next; IEnumerator Sit_()
    {
        t.talk.Hint(); me.Go(Bow, 3.4f); yield return Hand(pad.position + Vector3.up * .02f, .26f); pad.SetParent(null, true); Vector3 p0 = T.position, p1 = V(-.92f, -.02f); p1.y = p0.y; var q0 = T.rotation; var q1 = Quaternion.LookRotation(V(-1.7f, -.36f) - V(-.92f, -.02f)); Vector3 a = pad.position; var ra = pad.rotation; me.Go(Cross, 2.4f, .85f); Eye(.80f, -.44f, 1.02f, V(-1.68f, -.47f, .775f), 20); lift = tilt = press = 0;
        yield return Over(.6f, u => { T.SetPositionAndRotation(Vector3.Lerp(p0, p1, Ease(u)), Quaternion.Slerp(q0, q1, Ease(u))); PadAt(out var p, out var r); pad.SetPositionAndRotation(Vector3.Lerp(a, p, Ease(u)), Quaternion.Slerp(ra, r, Ease(u))); Grip(Ease(u)); Tick(default); }); Snd("teok", .22f, .9f);
    }
    void PadAt(out Vector3 p, out Quaternion r) { r = T.rotation * Quaternion.Euler(-34 - lift * 260, 0, -tilt * 16) * Quaternion.Euler(0, 180, 0); p = T.position + T.rotation * new Vector3(tilt * .012f, .30f + lift, .27f); }
    void Grip(float l = 1) { me.reach = pad.TransformPoint(-.060f, .000f, -.008f); me.reach2 = pad.TransformPoint(.060f, .000f, -.008f); me.reachW = 1; me.reachW2 = l; Jwigo(); jwin = false; padJ = true; }
    static readonly string[] Ouch = { "아, 나 분명히 눌렀는데.", "이거 패드가 이상한 거야.", "누나가 여기다 뭐 흘렸나 봐." }, Yes = { "이런 건 누가 좀 봐야 되는데.", "어, 방금 어떻게 했지?", "이거 덕배도 못 하던 건데." }, Lost = { "숙제는 이거 깨고 하면 되잖아.", "아, 거기서 왜 죽냐고.", "한 번만 더 하고 끈다." };
    string Key_ => (Debug.isDebugBuild ? "orak_test_" : "orak_") + now + (g != null && g.mod > 0 ? g.mod.ToString() : "");
    void Wire() { g.bip = (a, c, d, v) => Sfx.Bip(tvs, a, c, d, v * 1.25f); g.feel = q => say = q; }
    string[] Keys(params string[] tail) { var o = new List<string>(); for (int i = 0; i < g.Keys.Length; i++) o.Add(i % 2 == 0 ? Pad.Name(g.Keys[i]) : g.Keys[i]); o.AddRange(tail); return o.ToArray(); }
    static Pan.In Read() => new Pan.In { move = Pad.Move, a = Pad.Hit, ad = Pad.Click, b = Pad.Dash, bd = Pad.DashNow };
    IEnumerator Play_()
    {
        float s = 0, talk = 3, jolt = 0, v = 0, all = 0; bool told = false, open = false; next = 0; t.talk.Hint("E", "시작", "Q", "팩 바꾸기", "Esc", "끄기"); PanHap list = g as PanHap; if (list != null) { list.Play(); t.talk.Hint(Keys("Esc", "끄기")); }
        while (next == 0)
        {
            yield return null; s += dt; all += dt; talk -= dt; var i = Robot ? g.Robot() : Read(); if (g.mode == Pan.Mode.Demo) i = default; Tick(i); v += (-lift * 420 - v * 26) * dt; lift += v * dt; if (i.ad && g.mode == Pan.Mode.Play) { v += .34f; if (g is PanKong || g is PanSeo || g is PanOri) me.Kick(1, .16f); } tilt = Mathf.Lerp(tilt, i.move.x, 1 - Mathf.Exp(-12 * dt)); PadAt(out var p, out var r); pad.SetPositionAndRotation(p, r); Grip(); jolt = Mathf.MoveTowards(jolt, 0, dt * 4); me.hop = Mathf.Sin(jolt * Mathf.PI) * .03f;
            if (say != null) { if (say == "아야") { jolt = 1; me.Kick(12, 60); if (talk < 0) { Say(Ouch); talk = 7; } } else if (say == "좋음" && talk < 0) { Say(Yes); talk = 9; } say = null; }
            if (g.mode == Pan.Mode.Demo) { if (Pad.Use || Pad.Click || Robot && s > 2.2f) { g.Play(); Sfx.Bip(tvs, 880, 1320, .14f, .2f); s = 0; told = false; t.talk.Hint(Keys("Esc", "끄기")); if (list == null) Goal(now, "점", Mark_[System.Array.IndexOf(Kind, now)]); } }
            else if (g is PanHap h && h.open != null) { string k = h.open; int mod = h.openMod; h.open = null; now = k; g = Pan.New(k, Random.Range(0, 9999)); g.mod = mod; Wire(); g.best = PlayerPrefs.GetInt(Key_, 0); g.Play(); open = true; s = 0; told = false; t.talk.Hint(Keys("Esc", "목록")); if (mod > 0 && all > 4 && !joke) { joke = true; Say("어? 아까 그거잖아."); talk = 6; } }
            else if (g.mode == Pan.Mode.Over)
            {
                if (!told) { told = true; s = 0; hard[now] = g.Hard; if (g.record) { PlayerPrefs.SetInt(Key_, g.best); PlayerPrefs.Save(); } if (g.won) Say("누나, 나 이거 끝판 깼어!", "어, 이거 끝이 있는 거였어?"); else if (list != null || !Beat(now, g.score, false, "점", Mark_[System.Array.IndexOf(Kind, now)])) { if (list != null) Say(Lost); } t.talk.Hint("E", "한 판 더", "Q", "팩 바꾸기", "Esc", list != null ? "목록" : "끄기"); }
                if (s > .6f && (Pad.Use || Pad.Click)) { told = false; s = 0; g.Play(); t.talk.Hint(Keys("Esc", list != null ? "목록" : "끄기")); } else if (Robot && s > 1.8f) next = 3;
            }
            if (Pad.Back || Robot && all > Orak.Quit) { if (g.record && g.mode == Pan.Mode.Play && g.best > 0) PlayerPrefs.SetInt(Key_, g.best); if (open && !Robot) { open = false; g = list; now = "합본"; list.Play(); s = 0; t.talk.Hint(Keys("Esc", "끄기")); } else next = 3; } else if (Pad.Again && g.mode != Pan.Mode.Play) next = 2;
        }
        me.hop = 0; t.talk.Hint(); Vector3 a = pad.position; var ra = pad.rotation; me.reachW2 = 0; Rest(); var e = pad.position; var re = pad.rotation; me.Go(Bow, 3); yield return Near_(C, .42f, .5f); yield return Over(.2f, u => { pad.SetPositionAndRotation(Vector3.Lerp(a, e, Ease(u)), Quaternion.Slerp(ra, re, u)); me.reach = pad.position + Vector3.up * .02f; }); Snd("tok", .3f, .8f);
    }
    static bool joke;

    // ── 화면 ── TV 앞에 얇은 판을 하나 더 대고 거기에 찍음
    void Screen_()
    {
        if (!tv) return; Pan.Sheet(Stuff.One.pan, Stuff.One.panRects.text); var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "게임 화면"; q.transform.SetParent(tv.transform, false); q.transform.SetLocalPositionAndRotation(new Vector3(0, .30f, .0155f), Quaternion.Euler(0, 180, 0)); q.transform.localScale = new Vector3(.655f, .465f, 1); tex = new Texture2D(Pan.W, Pan.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; face = q.GetComponent<Renderer>(); face.material = tv.screen; face.material.SetTexture("_BaseMap", tex); face.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mess = new Color32[Pan.W * Pan.H];
        glow = new GameObject("화면 빛").AddComponent<Light>(); glow.transform.SetParent(tv.transform, false); glow.transform.localPosition = new Vector3(0, .3f, .45f); glow.type = LightType.Point; glow.range = 2.6f; glow.shadows = LightShadows.None; tvs = q.AddComponent<AudioSource>(); tvs.spatialBlend = .7f; tvs.minDistance = 1.2f; tvs.maxDistance = 8; tvs.rolloffMode = AudioRolloffMode.Linear;
    }
    void Tick(Pan.In i) { if (g == null) return; if (!broken) g.Step(dt, i); if ((late -= dt) > 0) return; late = 1 / 40f; Show(); }
    void Noise(float k) { for (int i = 0; i < mess.Length; i++) { byte c = (byte)(Random.Range(20, 200) * k); mess[i] = new Color32(c, c, c, 255); } Put_(mess); }
    void Put_(Color32[] c) { tex.SetPixels32(c); tex.Apply(false); int r = 0, gr = 0, bl = 0, n = 0; for (int i = 37; i < c.Length; i += 211) { r += c[i].r; gr += c[i].g; bl += c[i].b; n++; } glow.color = new Color(r / 255f / n, gr / 255f / n, bl / 255f / n) * 1.6f + new Color(.05f, .05f, .06f); glow.intensity = .75f / (1 + .9f * glow.color.maxColorComponent); }
    // 깨진 화면은 진짜 게임 그림을 여덟 점씩 뒤섞은 것. 가끔 줄이 바뀜
    void Show()
    {
        if (!face || g == null) return; g.Draw(); if (!broken || flash) { Put_(g.px); return; } int seed = (int)(Time.time * (how == 0 ? 5 : 2.5f)); const int W_ = Pan.W, H_ = Pan.H;
        for (int y = 0; y < H_; y++) for (int x = 0; x < W_; x++)
        {
            int a = x / 8, b_ = y / 8, h = (a * 7919 + b_ * 104729 + (b_ % 5 == seed % 5 ? seed : 0) * 31) & 0x7fff; Color32 c; if (how == 0) { int sx = (h % 32) * 8 + x % 8, sy = (h / 32 % 24) * 8 + y % 8; c = g.px[sy * W_ + sx]; if (h % 3 == 0) c = new Color32(c.b, c.r, c.g, 255); } else if (how == 1) { int k = (x / 4 * 37 + seed / 3) % 11; c = g.px[(y / 8 * 8 % H_) * W_ + (k * 23 + x % 4) % W_]; if (k < 4) c = new Color32((byte)(c.g / 2), c.b, c.r, 255); } else { bool on = seed % 2 == 0; c = on ? new Color32(120, 120, 124, 255) : new Color32(104, 104, 110, 255); if (h % 17 == 0) c = g.px[y * W_ + (x * 3 + seed * 40) % W_]; }
            mess[y * W_ + x] = c;
        }
        Put_(mess);
    }
}
