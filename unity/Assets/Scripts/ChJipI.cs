using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 이불 집. 말리려고 건조대에 널어 둔 솜이불 끝을 잡고 소파로 휙 던지면 굴이 됨. 세게 던지면 소파 등에 걸려 높고, 살살 던지면 낮고 깜깜함
// 속에서 손전등 켜기, 턱 밑에 대기, 손 그림자놀이, 밖에 내다보기
public class Ibul : Ch
{
    static bool up, once; Transform rack, torch; Light lamp, soft; Cheon c; GameObject wall; Collider block; bool live; readonly Transform[] shape = new Transform[4]; readonly Transform[,] part = new Transform[4, 2]; Material mat;
    static readonly Vector3 R0 = V(.62f, -1.42f), In = V(1.145f, -1.36f); const float Top = .92f;

    void Start()
    {
        rack = Chu("rack"); rack.SetPositionAndRotation(R0, Quaternion.Euler(0, 90, 0)); mat = new Material(Stuff.One.quilt); mat.EnableKeyword("_EMISSION"); c = new Cheon(36, 26, 2.50f, 1.80f, mat); void B(float x0, float x1, float y0, float y1, float z0, float z1, float k) { var a = V(x0, y0, z0); var b_ = V(x1, y1, z1); var h = (b_ - a) / 2; c.box.Add(((a + b_) / 2, new Vector3(Mathf.Abs(h.x), Mathf.Abs(h.y), Mathf.Abs(h.z)), k)); }
        B(.37f, .87f, -1.90f, -.94f, 0, Top, .10f); B(1.44f, 2.2f, -2.10f, -.30f, 0, .44f, .6f); B(1.95f, 2.3f, -2.12f, -.28f, 0, .84f, .7f); B(1.40f, 2.2f, -2.22f, -1.94f, 0, .595f, .5f); B(1.40f, 2.2f, -.46f, -.25f, 0, .595f, .5f); B(-2.2f, 2.3f, -2.7f, -2.38f, 0, 2.3f, .3f);
        // 처음엔 건조대에 반씩 걸쳐 놓음
        for (int i = 0; i < c.nu; i++) for (int j = 0; j < c.nv; j++)
        {
            float s = (i / (c.nu - 1f) - .5f) * c.lu, w = Row(j), x, z; if (!up) { float m = Mathf.Abs(s), k = Mathf.Min(m, .275f); x = .62f + (s < 0 ? 1 : -1) * (k + .004f * Mathf.Sin(j * 1.3f)); z = Top + .03f - Mathf.Max(0, m - .275f); }
            else { s = i * c.du; var e = High; float run = Mathf.Sqrt((e.x - .89f) * (e.x - .89f) + (e.y - .95f) * (e.y - .95f)); if (s < run) { x = Mathf.Lerp(e.x, .89f, s / run); z = Mathf.Lerp(e.y, .95f, s / run); } else if (s < run + .54f) { x = .89f - (s - run); z = .95f; } else { x = .345f; z = .95f - (s - run - .54f); } } c.p[c.At(i, j)] = c.q[c.At(i, j)] = V(x, w, Mathf.Max(.03f, z));
        }
        if (up) { Hook(1); Tight(); } for (int i = 0; i < 70; i++) c.Step(.03f, 1); c.Draw();
        torch = Chu("torch"); lamp = new GameObject("이불 속 손전등").AddComponent<Light>(); lamp.type = LightType.Spot; lamp.spotAngle = 58; lamp.innerSpotAngle = 30; lamp.range = 3; lamp.color = new Color(1, .91f, .74f); lamp.shadows = LightShadows.Soft; lamp.shadowNearPlane = .05f; lamp.shadowBias = .02f; lamp.shadowNormalBias = .1f; soft = new GameObject("이불에 비친 빛").AddComponent<Light>(); soft.type = LightType.Point; soft.range = 1.9f; soft.color = new Color(1, .84f, .66f); soft.shadows = LightShadows.None; Lit(false); torch.gameObject.SetActive(false);
        wall = new GameObject("건조대 막힘"); wall.transform.position = R0 + Vector3.up * .5f; var bc = wall.AddComponent<BoxCollider>(); bc.size = new Vector3(.62f, 1, 1.48f); block = bc; Puppets(); word = "이불 집 만들기"; near = .6f; Up(up);
    }
    // 다른 걸 할 때 통째로 치움(이야기)
    public void Away() { if (rack) rack.gameObject.SetActive(false); if (c != null) c.go.SetActive(false); if (wall) wall.SetActive(false); if (torch) torch.gameObject.SetActive(false); gameObject.SetActive(false); }
    public Transform Bare() { if (c != null) c.go.SetActive(false); if (torch) torch.gameObject.SetActive(false); gameObject.SetActive(false); return rack; }
    void Up(bool on) { up = on; var bc = (BoxCollider)block; if (on) { wall.transform.position = V(.92f, -1.42f, .5f); bc.size = new Vector3(1.06f, 1, 1.52f); word = "이불 집 들어가기"; stand = V(1.13f, -.36f); } else { stand = V(.98f, -.40f); } }
    // 이불 끝을 소파 등 뒤에 끼운 자리. 살살 던졌으면 앉는 데 걸림
    static bool tall = true; static Vector2 High => tall ? new Vector2(2.10f, .875f) : new Vector2(1.84f, .475f); float Row(int j) => -1.65f + (j / (c.nv - 1f) - .5f) * c.lv; void Hook(float k) { for (int j = 0; j < c.nv; j++) { var e = V(High.x, Row(j), High.y); if (Row(j) < -2.12f) e.y -= .05f; c.Pin(c.At(0, j), Vector3.Lerp(c.p[c.At(0, j)], e, k)); } } void Tight() { var (a, h, _) = c.box[0]; c.box[0] = (a, h, .96f); }
    void Lit(bool on) { lamp.enabled = soft.enabled = on; } float idle;
    void LateUpdate()
    {
        if (c == null) return; c.ball.Clear(); if (mine && T.position.z > 1.0f) { c.ball.Add((Head(b).position + Vector3.up * .125f, .178f)); c.ball.Add((T.TransformPoint(0, 0, 0) + (Head(b).position - T.position) * .72f, .125f)); } if (mine || live || c.still < .6f) { c.Step(dt); c.Draw(); }
    }

    static readonly Acting.Pose Lift = new Acting.Pose().Hip(0, -.02f, .02f, -4).Back(-6, 0, 0, -8, 0, 0).Head(-10).Hand(.17f, 1.14f, .10f, -.17f, 1.14f, .10f).Elbow(1.2f, 1.2f, 0, 0).Foot(.04f, 0, .05f, -.04f, 0, -.04f).Tip(0, 10, 8, -8),
        Fling = new Acting.Pose().Hip(0, -.05f, .10f, 26).Back(16, 0, 0, 12, 0, 0).Head(-20).Hand(.17f, .86f, .42f, -.17f, .86f, .42f).Elbow(.6f, .6f, .1f, .1f).Foot(.04f, 0, .12f, -.04f, .0f, -.14f).Tip(0, 34, 8, -8),
        Cross = new Acting.Pose().Hip(0, -.452f, 0, 2).Back(8, 0, 0, 8, 0, 0).Head(0).Hand(.12f, .34f, .22f, -.12f, .30f, .20f).Elbow(1.3f, 1.3f, .4f, .4f).Foot(-.09f, .030f, .17f, .10f, .030f, .22f).Tip(24, 24, 66, -66),
        Crawl = new Acting.Pose().Hip(0, -.30f, -.12f, 74).Back(0, 0, 0, -6, 0, 0).Head(-52).Hand(.13f, .045f, .44f, -.13f, .045f, .40f).Elbow(.6f, .6f, .5f, .5f).Foot(.03f, .035f, -.30f, -.03f, .035f, -.27f).Tip(80, 80);

    protected override IEnumerator Do() { live = true; if (!up) yield return Build(); else yield return Go_In(); yield return Inside(); yield return Leave(); live = false; }

    // ① 끝을 잡고 머리 위로 넘겨서 소파로 던짐
    int J0 => c.nv / 2; void Hold(Vector3 l, Vector3 r) { for (int j = J0 - 4; j <= J0 + 3; j++) { float u = (j - (J0 - 4)) / 7f; c.Pin(c.At(0, j), Vector3.LerpUnclamped(l, r, (u - .5f) * 1.5f + .5f)); } } Vector3 Edge(int s) => c.p[c.At(0, J0 + s * 2)];
    IEnumerator Build()
    {
        yield return t.Go(V(1.17f, -1.30f), 90, new[] { V(1.16f, -.62f) }); t.cam.near = 1; void Eye(Vector3 p, Vector3 at, float f) { t.cam.shot = new Pose(p, Quaternion.LookRotation(at - p)); t.cam.shotFov = f; t.cam.shooting = true; t.talk.low = true; } Eye(V(.10f, .72f, 1.62f), V(1.10f, -1.30f, .62f), 46); if (!once) Say("엄마가 널어 놓은 건데. 금방 치우면 되잖아."); me.Go(Acting.Squat, 3); yield return W(.35f);
        // 끝 잡기. 내 오른손이 +j 쪽인지 -j 쪽인지는 서 있는 방향으로
        Vector3 r0 = Edge(1), l0 = Edge(-1); bool flip = Vector3.Dot(r0 - l0, T.right) < 0; if (flip) (r0, l0) = (l0, r0); yield return Over(.3f, u => { me.reach = Vector3.Lerp(me.Palm, r0, Ease(u)); me.reach2 = Vector3.Lerp(T.TransformPoint(-.17f, .5f, .1f), l0, Ease(u)); me.reachW = me.reachW2 = Ease(u); }); Snd("sabak", .5f, .7f); void Hands(Vector3 r, Vector3 l) { me.reach = r; me.reach2 = l; bool f = Vector3.Dot(T.right, V(0, 1)) > 0; Hold(f ? l : r, f ? r : l); } Hands(r0, l0);
        // 머리 위로 들면서 소파 쪽으로 돌아섬
        me.Go(Lift, 2.4f); float y0 = T.eulerAngles.y; var rl = T.InverseTransformPoint(r0); var ll = T.InverseTransformPoint(l0); bool half = false; yield return Over(.95f, u => { float e = Ease(u); T.rotation = Quaternion.Euler(0, y0 + 180 * Ease(Mathf.Clamp01(u * 1.35f - .25f)), 0); var r = Vector3.Lerp(rl, new Vector3(.17f, 1.16f, .12f), Ease(Mathf.Min(1, u * 1.5f))); var l = Vector3.Lerp(ll, new Vector3(-.17f, 1.16f, .12f), Ease(Mathf.Min(1, u * 1.5f))); Hands(T.TransformPoint(r), T.TransformPoint(l)); if (u > .4f && !half) { half = true; Snd("flap", .6f, .7f); } });
        // 마우스를 앞으로 휙. 세기가 곧 던지는 힘
        t.talk.Hint("마우스", "소파로 휙"); float s = 0, pow = 0, lean = 0; var peak = 0f; while (true) { yield return null; s += dt; float v = Pad.Stroke().magnitude / Mathf.Max(dt, .004f); peak = Mathf.Max(peak * Mathf.Exp(-5 * dt), v); lean = Mathf.Lerp(lean, Mathf.Clamp01(v * .7f), dt * 8); if (Robot) { if (s > .7f) { pow = Weak ? .3f : .9f; break; } } else if (Pad.Click || Pad.Use) { pow = .7f; break; } else if (v > Hwik.Least) { float w = 0; while (w < .08f) { yield return null; w += dt; peak = Mathf.Max(peak, Pad.Stroke().magnitude / Mathf.Max(dt, .004f)); Hands(T.TransformPoint(.17f, 1.17f, .13f), T.TransformPoint(-.17f, 1.17f, .13f)); } pow = Mathf.InverseLerp(Hwik.Least * .8f, Hwik.Full, peak); break; } Hands(T.TransformPoint(.17f, 1.16f + .01f * Mathf.Sin(s * 5), .12f - .05f * lean), T.TransformPoint(-.17f, 1.16f + .01f * Mathf.Sin(s * 5), .12f - .05f * lean)); }
        t.talk.Hint(); bool high = pow > .42f; me.Go(Fling, 4.6f, .6f); Snd("hwik", .7f, .7f + pow * .3f); Vector3 a = me.reach, a2 = me.reach2; var side = V(0, .22f); var to = high ? V(2.06f, -1.42f, .90f) : V(1.64f, -1.42f, .47f); bool rightNorth = Vector3.Dot(T.right, V(0, 1)) > 0; var e1 = to + (rightNorth ? side : -side); var e2 = to - (rightNorth ? side : -side); float len = high ? .42f : .5f, arc = high ? .34f : .12f; bool let = false; yield return Over(len, u => { float k = u; var r = Vector3.Lerp(a, e1, k) + Vector3.up * arc * Mathf.Sin(k * Mathf.PI); var l = Vector3.Lerp(a2, e2, k) + Vector3.up * arc * Mathf.Sin(k * Mathf.PI); Hold(rightNorth ? l : r, rightNorth ? r : l); if (u < .30f) { me.reach = r; me.reach2 = l; } else if (!let) { let = true; me.reachW = me.reachW2 = 0; me.Go(Acting.Squat, 6.5f); } }); Snd("pusi", .6f, .6f); Snd("flap", .5f, .6f); Dust(to - Vector3.up * .1f, 14);
        tall = high; yield return Over(.22f, u => Hook(u * u)); Hook(1); Tight(); Say(high ? "이 정도면 덕배도 들어오겠는데." : "천장이 낮네. 기어서 들어가지 뭐."); yield return W(.45f); once = true; Up(true); yield return Seat();
    }
    static bool Weak => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-weak") >= 0;
    // 속에서 자리 잡고 앉음. 카메라도 굴 속으로
    IEnumerator Seat()
    {
        var p0 = T.position; var q0 = T.rotation; var e = In; e.y = p0.y; me.Go(Acting.Squat, 3); yield return Over(Mathf.Max(.35f, (e - p0).magnitude / .6f), u => T.SetPositionAndRotation(Vector3.Lerp(p0, e, Ease(u)), Quaternion.Slerp(q0, West, Ease(u)))); Snd("teok", .3f, .8f); me.Go(Cross, 3); InEye(); yield return Over(.5f, u => Bam.Set(Ease(u) * .86f, .36f, -1.1f)); mat.SetColor("_EmissionColor", new Color(.030f, .026f, .020f));
    }
    // 속에서는 건조대 쪽을 보고 앉음. 거기 늘어진 이불에 그림자가 비침
    static readonly Quaternion West = Quaternion.Euler(0, 90, 0), Out_ = Quaternion.Euler(0, 180, 0); void InEye() { var p = V(1.43f, -.60f, .52f); var at = V(.76f, -1.48f, .48f); t.cam.shot = new Pose(p, Quaternion.LookRotation(at - p)); t.cam.shotFov = 60; t.cam.shooting = true; t.talk.low = true; }

    // 기어 들어가기, 나오기
    IEnumerator Go_In()
    {
        t.cam.near = 1; Peek(); me.Go(Crawl, 3); yield return Over(.35f, u => T.rotation = Quaternion.Slerp(T.rotation, Quaternion.Euler(0, 0, 0), u)); yield return Creep(V(1.135f, -.40f), V(1.135f, -1.02f), 1.0f); Snd("sabak", .4f, .7f); InEye(); t.cam.Cut(); Bam.Set(.86f, .36f, -1.1f); mat.SetColor("_EmissionColor", new Color(.030f, .026f, .020f)); me.Go(Acting.Squat, 3); var a = T.position; var e = In; e.y = a.y; yield return Over(Mathf.Max(.5f, (e - a).magnitude / .6f), u => T.SetPositionAndRotation(Vector3.Lerp(a, e, Ease(u)), Quaternion.Euler(0, 90 * Ease(u), 0))); me.Go(Cross, 3); yield return W(.3f);
    }
    void Peek() { var p = V(.74f, .74f, .46f); var at = V(1.10f, -.62f, .43f); t.cam.shot = new Pose(p, Quaternion.LookRotation(at - p)); t.cam.shotFov = 44; t.cam.shooting = true; t.talk.low = true; }
    IEnumerator Creep(Vector3 a, Vector3 z, float sec) { a.y = z.y = stand.y = T.position.y; float n = 0; yield return Over(sec, u => { T.position = Vector3.Lerp(a, z, u); float w = u * sec * 9; me.reach = T.TransformPoint(.13f, .045f + .05f * Mathf.Max(0, Mathf.Sin(w)), .44f + .09f * Mathf.Cos(w)); me.reach2 = T.TransformPoint(-.13f, .045f + .05f * Mathf.Max(0, -Mathf.Sin(w)), .42f - .09f * Mathf.Cos(w)); me.reachW = me.reachW2 = Mathf.Min(1, Mathf.Min(u, 1 - u) * 8); if ((n += dt) > .34f) { n = 0; Snd("sabak", .22f, .8f); } }); me.reachW = me.reachW2 = 0; }
    IEnumerator Leave()
    {
        t.talk.Hint(); Lit(false); torch.gameObject.SetActive(false); Bam.Torch(Vector3.zero, Vector3.up, 0); foreach (var q in shape) q.gameObject.SetActive(false); me.Face(0); yield return Drop(.15f); me.Go(Crawl, 3); { var q = T.rotation; yield return Over(.25f, u => T.rotation = Quaternion.Slerp(q, Out_, u)); } Peek(); t.cam.Cut(); Bam.Set(0); mat.SetColor("_EmissionColor", Color.black); yield return Creep(V(1.135f, -1.05f), V(1.13f, -.24f), 1.15f); me.Go(Acting.Stand, 2.4f); yield return W(.4f); me.Off(); Unshot(); yield return W(.1f);
    }

    // ── 그림자놀이 ── 손 앞에 안 보이는 모양을 세워 두고 그림자만 떨어뜨림. 앞 조각이 입이나 날개
    static readonly string[] Pup = { "", "멍멍이", "새", "토끼" };
    void Puppets()
    {
        void Blob(Transform up_, float x, float y, float rx, float ry, float rot) { const int n = 18; var v = new Vector3[n]; var tr = new List<int>(); var q = Quaternion.Euler(0, 0, rot); for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n; v[i] = new Vector3(x, y, 0) + q * new Vector3(Mathf.Cos(a) * rx, Mathf.Sin(a) * ry, 0); if (i > 1) tr.AddRange(new[] { 0, i - 1, i, 0, i, i - 1 }); } var m = new Mesh { vertices = v, triangles = tr.ToArray() }; m.RecalculateNormals(); m.RecalculateBounds(); var g = new GameObject("그림자"); g.transform.SetParent(up_, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = Stuff.One.Plain(Color.black); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; }
        for (int k = 0; k < 4; k++) { shape[k] = new GameObject("그림자 " + Pup[k]).transform; for (int i = 0; i < 2; i++) { part[k, i] = new GameObject("조각").transform; part[k, i].SetParent(shape[k], false); } shape[k].gameObject.SetActive(false); }
        // 멍멍이: 머리, 주둥이, 귀 둘, 팔목 / 아래턱
        Blob(part[1, 0], 0, 0, .020f, .016f, 0); Blob(part[1, 0], .024f, .004f, .022f, .0075f, 4); Blob(part[1, 0], -.010f, .020f, .0055f, .013f, 14); Blob(part[1, 0], -.002f, .021f, .0050f, .011f, -10); Blob(part[1, 0], -.030f, -.010f, .026f, .011f, 20); part[1, 1].localPosition = new Vector3(.006f, -.007f, 0); Blob(part[1, 1], .017f, -.003f, .019f, .0055f, -8);
        // 새: 몸이랑 머리, 왼 날개 / 오른 날개
        Blob(part[2, 0], 0, 0, .008f, .013f, 0); Blob(part[2, 0], 0, .015f, .0060f, .0065f, 0); for (int s = -1; s <= 1; s += 2) { var w = s < 0 ? part[2, 0] : part[2, 1]; Blob(w, s * .022f, .004f, .022f, .0085f, s * 10); for (int i = 0; i < 4; i++) Blob(w, s * (.020f + i * .009f), -.004f + i * .002f, .0038f, .013f, s * (14 + i * 9)); }
        // 토끼: 머리, 귀 둘 / 앞발
        Blob(part[3, 0], 0, 0, .017f, .015f, 0); Blob(part[3, 0], -.008f, .027f, .0050f, .018f, 10); Blob(part[3, 0], .006f, .028f, .0050f, .018f, -12); Blob(part[3, 0], -.020f, -.016f, .022f, .013f, 30); part[3, 1].localPosition = new Vector3(.010f, -.010f, 0); Blob(part[3, 1], .010f, -.002f, .012f, .0050f, 0);
    }

    // ② 속에서 놀기
    IEnumerator Inside()
    {
        float s = 0, yaw = 0, pit = -14, hot = 0, mouth = 0, chin = 0, quiet = R(7, 11), mom = R(26, 40), flick = 0; bool on = false, ghost = false; int k = 0; bool said = false, hush = false; torch.gameObject.SetActive(true); torch.position = T.TransformPoint(.14f, .2f, .16f); yield return Hand(T.TransformPoint(.14f, .10f, .20f), .3f); var rest = me.reach; void Hints() { if (!on) t.talk.Hint("왼쪽 단추", "손전등", "W", "내다보기", "E", "나가기"); else if (ghost) t.talk.Hint("Q", "그만", "왼쪽 단추", "끄기", "E", "나가기"); else t.talk.Hint("A D", "그림자 바꾸기", k > 0 ? "Space" : "Q", k == 1 ? "멍멍" : k == 2 ? "날기" : k == 3 ? "깡충" : "귀신", "E", "나가기"); } Hints(); t.MeHan("여기 있으면 누나가 못 찾겠지."); bool free = true; int bot = 0;
        while (true)
        {
            yield return null; float d = Mathf.Min(dt, .05f); s += dt; hot += d; var m = Pad.Stroke(); if (!ghost) { yaw = Mathf.Clamp(yaw + m.x * 130, -62, 62); pit = Mathf.Clamp(pit - m.y * 110, -62, 14); } bool click = Pad.Click && !Pad.Fire, q = Pad.Again, w = Pad.Move.y > .5f && Pad.Move.x == 0, tap = Pad.Fire; int turn = 0; float mx = Pad.Move.x; if (Mathf.Abs(mx) < .2f) free = true; else if (free) { free = false; turn = mx > 0 ? 1 : -1; }
            if (Robot) { tap = k > 0 && s % .7f < .35f; if (s > .8f && bot == 0) { bot = 1; click = true; } if (s > 3 && bot == 1) { bot = 2; turn = 1; } if (s > 6 && bot == 2) { bot = 3; turn = 1; } if (s > 8.5f && bot == 3) { bot = 4; turn = 1; } if (s > 11 && bot == 4) { bot = 5; k = 0; Hints(); q = true; } if (s > 14 && bot == 5) { bot = 6; q = true; } if (s > 15 && bot == 6) { bot = 7; w = true; } if (bot < 5 && s > 1.5f) { yaw = 13 * Mathf.Sin(s * 1.1f); pit = -14 + 8 * Mathf.Sin(s * .8f); } }
            if (click) { on = !on; Snd("tagak", .6f, on ? 1.7f : 1.5f); if (on && !said) { said = true; Say("여기다 만화책도 갖다 놔야지."); } if (!on) { ghost = false; me.Face(0); } Hints(); } if (on && turn != 0 && !ghost) { shape[k].gameObject.SetActive(false); k = (k + turn + 4) % 4; if (k > 0) { shape[k].gameObject.SetActive(true); Snd("tok", .2f, 1.3f); Say(k == 1 ? "멍멍!" : k == 2 ? "푸드덕!" : "깡충깡충!"); } Hints(); }
            if (on && q && k == 0) { ghost = !ghost; if (ghost) { Snd(Voice("으흐", 1.5f, 190), .35f, .62f); Say("으흐흐흐. 내 다리 내놔."); } me.Face(ghost ? 5 : 0); Hints(); }
            chin = Mathf.MoveTowards(chin, ghost ? 1 : 0, d * 4); float e = Ease(chin); T.rotation = Quaternion.Euler(0, 90 + 112 * e, 0); mouth = Mathf.MoveTowards(mouth, tap && k > 0 ? 1 : 0, d * 9); flick = on ? 1 + .04f * Mathf.Sin(s * 23) * Mathf.PerlinNoise(s * 3, 0) : 0; var dir = T.rotation * Quaternion.Euler(pit, yaw, 0) * Vector3.forward; var hand = Vector3.Lerp(rest, T.TransformPoint(.07f + .05f * Mathf.Sin(yaw * Mathf.Deg2Rad), .36f - .001f * pit, .14f), on ? 1 : 0); var under = b.Mouth + T.forward * .045f - Vector3.up * .175f; hand = Vector3.Lerp(hand, under, e); var up2 = (b.Mouth + Vector3.up * .03f - under).normalized; dir = Vector3.Slerp(dir, up2, e);
            me.reach = Vector3.Lerp(me.reach, hand, 1 - Mathf.Exp(-11 * d)); me.reachW = 1; torch.position = me.reach + Vector3.up * .02f; torch.rotation = Quaternion.Slerp(torch.rotation, on || ghost ? Quaternion.LookRotation(dir, T.up) : Quaternion.LookRotation(T.right, T.up), 1 - Mathf.Exp(-14 * d)); var f = torch.forward; lamp.transform.SetPositionAndRotation(torch.position + f * .085f, torch.rotation); Lit(on); if (on) { lamp.intensity = .80f * flick * (1 - .55f * e); float far = Physics.Raycast(lamp.transform.position, f, out var hit, 1.6f, 1 << 30) ? hit.distance : .62f; soft.transform.position = lamp.transform.position + f * (k > 0 ? -.02f : .16f); soft.intensity = (k > 0 ? .012f : .05f) * flick * (1 - .4f * e); } mat.SetColor("_EmissionColor", new Color(.030f, .026f, .020f) * (on ? 1.6f : 1));
            if (on) { if (e > .3f) Bam.Torch(lamp.transform.position - Vector3.up * .02f, up2, 1.5f * e * flick, .2f); else Bam.Torch(soft.transform.position, Vector3.up, .42f * flick, -2); } else Bam.Torch(Vector3.zero, Vector3.up, 0);
            // 왼손이 손전등 앞에서 모양을 만듦
            float put = on && k > 0 ? 1 : 0; me.reachW2 = Mathf.MoveTowards(me.reachW2, put, d * 5); var show = lamp.transform.position + f * .105f; me.reach2 = show - T.right * .02f - Vector3.up * .055f; if (put > 0) { shape[k].SetPositionAndRotation(show, Quaternion.LookRotation(f, Vector3.up)); shape[k].localScale = new Vector3(-1, 1, 1); part[k, 1].localRotation = k == 1 ? Quaternion.Euler(0, 0, -30 * mouth) : k == 2 ? Quaternion.Euler(0, 62 * mouth, 0) : Quaternion.Euler(0, 0, 26 * mouth); part[k, 0].localRotation = k == 2 ? Quaternion.Euler(0, -30 * mouth, 0) : k == 3 ? Quaternion.Euler(0, 0, -8 * mouth) : Quaternion.identity; if (k == 3) shape[k].position += Vector3.up * .008f * mouth; } if (!ghost) me.See(show + f * .4f, on ? .8f : 0); else me.lookW = 0;
            // 덥고 숨 막힘, 엄마
            if ((quiet -= d) < 0 && !ghost) { quiet = R(10, 17); if (hot > 28) { Say("아, 더워. 그래도 나가기 싫은데.", "숨 막혀. 창문도 하나 만들걸."); if (!hush) { hush = true; } b.arms = 0; } else Say("오늘은 여기서 자면 안 되나.", "과자 갖고 들어올걸.", "들어올 때 암호 대라 그래야지.", "동수는 여기 못 들어오겠는데."); } if ((mom -= d) < 0) { mom = R(45, 70); t.talk.Tell(rack, Random.value < .5f ? "너 또 이불 끌어내렸니?" : "그 이불 아직 안 말랐어. 빨리 다시 널어 놔.", false, true); }
            if (w && s > .5f) { yield return Look(hot > 28); hot = 0; hush = false; Hints(); s = Mathf.Max(s, .6f); if (Robot) break; } if (s > .5f && (Pad.Use || Pad.Back) || Robot && s > 22) break;
        }
    }
    // 머리만 쏙 내밀고 밖을 봄
    IEnumerator Look(bool hot)
    {
        t.talk.Hint(); Lit(false); torch.gameObject.SetActive(false); foreach (var q in shape) q.gameObject.SetActive(false); Bam.Torch(Vector3.zero, Vector3.up, 0); me.lookW = 0; me.Face(0); yield return Drop(.15f); me.Go(Crawl, 3.2f); { var q = T.rotation; yield return Over(.2f, u => T.rotation = Quaternion.Slerp(q, Out_, u)); } Peek(); t.cam.Cut(); Bam.Set(0); mat.SetColor("_EmissionColor", Color.black); yield return Creep(V(1.135f, -1.10f), V(1.135f, -.80f), .5f); Snd("sabak", .3f, 1.1f); Say(hot ? "푸하, 시원하다." : "누나 아직 안 왔지?"); float s = 0; t.talk.Hint("S", "들어가기", "마우스", "두리번"); float y = 0; me.Face(hot ? 1 : 0); while (s < .4f || !(Pad.Move.y < -.4f || Pad.Use || Pad.Click || Pad.Back)) { yield return null; s += dt; if (Robot && s > 2.2f) break; y = Mathf.Clamp(y + Pad.Stroke().x * -140, -60, 60); if (Robot) y = 50 * Mathf.Sin(s * 3); me.See(b.Mouth + Quaternion.Euler(0, 180 + y, 0) * Vector3.forward * 1.5f); if (s > 1 && me.Mood == 1) me.Face(0); }
        t.talk.Hint(); me.lookW = 0; yield return Creep(V(1.135f, -.80f), V(1.135f, -1.10f), .45f); InEye(); t.cam.Cut(); Bam.Set(.86f, .36f, -1.1f); mat.SetColor("_EmissionColor", new Color(.030f, .026f, .020f)); me.Go(Cross, 3); var a = T.position; var e = In; e.y = a.y; yield return Over(.3f, u => T.SetPositionAndRotation(Vector3.Lerp(a, e, u), Quaternion.Slerp(Out_, West, u))); torch.gameObject.SetActive(true); yield return Hand(T.TransformPoint(.14f, .10f, .20f), .2f);
    }
}
