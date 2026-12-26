using System.Collections;
using UnityEngine;

// 승부차기. 책가방 두 개가 골대. 다섯 번씩 번갈아 차고, 비기면 한 번씩 더
// 등 뒤에서 봄(V로 내 눈). 찰 때: 내 발이 마우스를 따라감. 공을 훑고 지나가면 간 쪽으로 차짐. 빠를수록 세고, 옆을 스치면 휘고, 왼쪽 단추를 누른 채 차면 뜸
// 막을 때: 두 손이 마우스를 따라감. 손이 끝까지 가면 몸도 따라 날아감
public class Cha : Noli
{
    public ChaRule rule = new ChaRule(); [HideInInspector] public Vector2 foot_, footV; [HideInInspector] public Vector3 hand; Vector3 handV; Transform ball, shoe, shin, thigh; float lunge, lungeV; readonly Transform[] bags = new Transform[2]; readonly Vector2[] tip = new Vector2[2], tipV = new Vector2[2]; float rest, acc, body, bodyV, lean, duck, duckV, hisZ, hisVz, hisGoal, hisUp, hisReact, hisLean, dust, spinA; int turn, shot; bool kicked, saved, held, chase; public static float hard = .15f; Quaternion roll = Quaternion.identity; readonly int[] shots = new int[2]; Vector3 aimAt; float bt, react, err; bool fake;
    const float KeepX = ChaRule.Goal - .30f, Eye_ = 1.06f; const int Five = 5;
    protected override string[] Hello => new[] { "승부차기 하자. 가방 놓을게.", "내가 골키퍼 먼저 한다." }; protected override string[] Again => new[] { "또 막아 주지.", "나 신발 끈 묶고." }; protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => Five; protected override float Big => 1.05f;
    protected override Vector3 Stand_(int w) => w == 0 ? new Vector3(-1.1f, 0, .12f) : new Vector3(ChaRule.Goal, 0, 0); public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x + .6f, p.z).magnitude - .5f); }
    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    protected override void Side(float sec) => cam.To(new Vector3(1.6f, .95f, -2.6f), new Vector3(1.6f, .55f, 0), 42, sec);
    protected override void Set() { ball = Part("ball", new Vector3(0, ChaRule.R, 0)); shoe = Part("shoe", Vector3.zero); shin = Part("shin", Vector3.zero); thigh = Part("thigh", Vector3.zero); Leg(false); foreach (int k in new[] { -1, 1 }) { var b = Part(k < 0 ? "bag0" : "bag1", new Vector3(ChaRule.Goal, 0, k * (ChaRule.Half + ChaRule.Bag))); b.localRotation = Quaternion.Euler(0, 90 + k * 14, 0); bags[k < 0 ? 0 : 1] = b; } }
    void Leg(bool on) { foreach (var p in new[] { shoe, shin, thigh }) p.gameObject.SetActive(on); }
    Vector3 KickEye => behind ? new Vector3(-2.40f + lunge * .6f, 1.30f, -.80f) : new Vector3(-1.62f + lunge, .92f, -.03f);
    Vector3 KickSee => behind ? kicked ? new Vector3(ChaRule.Goal, .60f, Mathf.Clamp(rule.p.z, -1.4f, 1.4f) * .5f) : new Vector3(1.5f, .38f, -.02f) : kicked ? new Vector3(ChaRule.Goal, .62f, Mathf.Clamp(rule.p.z, -1.4f, 1.4f) * .5f) : KickEye + new Vector3(1, -.315f, .012f) * 2; void LookKick(float s) => cam.To(KickEye, KickSee, behind ? 46 : 55, s, .1f);
    Vector3 KeepEye => behind ? new Vector3(ChaRule.Goal + 2.0f, 2.0f, body * .30f) : new Vector3(ChaRule.Goal + .22f, duck, body); Vector3 KeepSee => behind ? new Vector3(ChaRule.Goal - 2.2f, .40f, body * .20f) : KeepEye + new Vector3(-1, -.21f, -body * .10f) * 2; void LookKeep(float s) => cam.To(KeepEye, KeepSee, behind ? 50 : 60, s, .1f);

    // ── 내 발 ──
    void Foot(float dt)
    {
        Floor(new Vector3(foot_.x, .05f, foot_.y), 1.5f, out var ax, out var ay); var a = Pad.Stroke() / .0004f; var m = ax * a.x + ay * a.y; var to = foot_ + m; to.x = Mathf.Clamp(to.x, -.72f, .42f); to.y = Mathf.Clamp(to.y, -.50f, .50f); footV = Vector2.Lerp(footV, m / Mathf.Max(dt, .004f), 1 - Mathf.Exp(-dt / .012f));
        // 한 장 사이에 공을 지나쳐도 놓치지 않게 잘게 나눠서 봄
        if (!kicked && turn == 0) { int n = Mathf.Clamp(Mathf.CeilToInt((to - foot_).magnitude / .02f), 1, 60); for (int i = 1; i <= n; i++) { var q = Vector2.Lerp(foot_, to, i / (float)n); var o = -q; if (o.magnitude > ChaRule.R + .055f) continue; var fv = m / Mathf.Max(dt, .004f); if (fv.magnitude < footV.magnitude) fv = footV; if (Vector2.Dot(fv, o) <= 0 || fv.x < .4f) { to = q; to -= o.normalized * (ChaRule.R + .056f - o.magnitude); break; } Boot(o, fv); break; } }
        foot_ = to; lunge = Mathf.SmoothDamp(lunge, .45f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.45f, .10f, foot_.x)), ref lungeV, .06f); if (kicked && !chase) { chase = true; cam.To(KickEye, KickSee, behind ? 40 : 36, .42f, .1f); } if (Turned_) { Behind(rear); LookKick(0); cam.Cut(); } cam.Move(KickEye, KickSee); if (behind) Leg3(); else Shoe();
    }
    // 신발은 마우스 자리에, 무릎이랑 허벅지는 엉덩이까지 이어지게 접음
    void Shoe()
    {
        Leg(true); float back = Mathf.InverseLerp(-.40f, -.80f, foot_.x), fwd = Mathf.InverseLerp(.06f, .42f, foot_.x); var ank = new Vector3(foot_.x - .03f, .078f + .20f * back * back + .34f * fwd * fwd, foot_.y); float yaw = Mathf.Clamp(foot_.y * 45, -28, 28); var q = Quaternion.Euler(0, 90 - yaw, 0) * Quaternion.Euler(40 * back - 48 * fwd, 0, 0); shoe.localRotation = q * Quaternion.Euler(0, 180, 0); shoe.localPosition = ank - q * new Vector3(0, .068f, -.012f);
        var hip = KickEye + new Vector3(.16f, -.30f, -.10f + foot_.y * .25f); var d = hip - ank; const float A = .300f, B = .345f; float l = d.magnitude, k = Mathf.Max(1, l / (A + B) * 1.004f), a = A * k, b = B * k; float ca = Mathf.Clamp((a * a + l * l - b * b) / (2 * a * l), -1, 1); var n = d / l; var fore = Vector3.ProjectOnPlane(new Vector3(1, .15f, 0), n).normalized; var knee = ank + n * (a * ca) + fore * (a * Mathf.Sqrt(1 - ca * ca));
        void Bone(Transform o, Vector3 p, Vector3 to, float s) { var y = (to - p).normalized; o.localPosition = p; o.localRotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(new Vector3(1, .3f, 0), y).normalized, y) * Quaternion.Euler(0, 180, 0); o.localScale = new Vector3(1, s, 1); } Bone(shin, ank, knee, k); Bone(thigh, knee, hip, k);
    }
    // 등 뒤에서 볼 때. 몸이 공 옆으로 따라 들어가고 오른발이 마우스 자리에 감. 팔은 발이랑 반대로
    void Leg3()
    {
        Leg(false); rest = kicked ? rest + Time.deltaTime : 0; if (rest > .42f) { me.quick = 4; me.Go(Acting.Stand, 5); me.See(W(rule.p)); return; }      // 차고 나면 발을 내려놓고 공을 봄
        float back_ = Mathf.InverseLerp(-.40f, -.80f, foot_.x), fwd = Mathf.InverseLerp(.06f, .42f, foot_.x), bx = -.44f + lunge * 1.05f, bz = .12f + foot_.y * .35f, f = foot_.x - bx, sw = Mathf.Clamp(f * 2, -1, 1); foot[0] = new Vector3(bx, foot[0].y, bz); me.quick = 40;
        me.Go(new Acting.Pose().Hip(0, -.05f, 0, 6 - 10 * sw, -10 * sw).Back(6 - 7 * sw, 8 * sw, 0, 4 - 5 * sw, 8 * sw, 0).Hand(.26f + .04f * sw, .66f + .05f * fwd, .04f - .24f * sw, -.30f, .70f + .14f * Mathf.Max(0, sw), .06f + .24f * sw).Elbow(1.0f, 1.0f).Foot(Mathf.Clamp(bz - foot_.y - .10f, -.22f, .30f), .075f + .20f * back_ * back_ + .30f * fwd * fwd, f, 0, 0, .02f).Tip(48 * back_ - 34 * fwd, 0), 9, 1); me.See(W(kicked ? rule.p : new Vector3(1.0f, .45f, -.05f)));
    }
    void Boot(Vector2 o, Vector2 fv) { kicked = true; talk.Hush(); rule.Kick(o, fv, Held); float k = Mathf.InverseLerp(4, 16, rule.v.magnitude); Snd("ppeong", .55f + .45f * k, 1.12f - .22f * k); Rumble(.4f + .6f * k, .12f); cam.Shake(.08f + .22f * k); cam.Punch(.6f + k); puffs.Dust(Vector2.zero, .10f + .10f * k, 5 + (int)(8 * k)); StartCoroutine(Freeze(.03f + .05f * k)); last = $"참 {rule.v.magnitude:0.0}m/s"; }
    IEnumerator Freeze(float s) { pace = .05f; yield return new WaitForSecondsRealtime(s); pace = 1; }

    // ── 내 손 ── 두 손을 나란히. 골대 앞 판 위에서 마우스 그대로
    void Hands(float dt)
    {
        var c = cam.transform; var cm = cam.GetComponent<Camera>(); if (Turned_) { Behind(rear); LookKeep(0); cam.Cut(); } float k = behind ? 2 * Mathf.Max(1, Vector3.Dot(W(hand) - c.position, c.forward)) * Mathf.Tan(cm.fieldOfView * Mathf.Deg2Rad * .5f) / 1080 * .80f : 2 * .62f * Mathf.Tan(cm.fieldOfView * Mathf.Deg2Rad * .5f) / 1080 * 1.7f; var a = Pad.Stroke() / .0004f; var m = stage.InverseTransformVector(c.right * a.x + c.up * a.y) * k; var was = hand; hand += new Vector3(0, m.y, m.z) * 1.35f; hand.x = KeepX; hand.y = Mathf.Clamp(hand.y, .12f, 1.42f); hand.z = Mathf.Clamp(hand.z, -1.25f, 1.25f); handV = Vector3.Lerp(handV, (hand - was) / Mathf.Max(dt, .004f), 1 - Mathf.Exp(-dt / .03f));
        float want = hand.z * .68f; body = Mathf.SmoothDamp(body, want, ref bodyV, .07f); lean = Mathf.Lerp(lean, Mathf.Clamp(hand.z - body, -1, 1), 1 - Mathf.Exp(-12 * dt)); duck = Mathf.SmoothDamp(duck, .62f + .48f * hand.y - .06f * Mathf.Abs(lean), ref duckV, .08f); cam.Move(KeepEye, KeepSee); foot[0] = new Vector3(ChaRule.Goal, foot[0].y, body);
        if (behind) { float dive = Mathf.InverseLerp(.22f, .42f, Mathf.Abs(lean)) * Mathf.Sign(lean); me.hop = Mathf.Abs(dive) * .12f; me.transform.rotation = Quaternion.AngleAxis(dive * 40, stage.TransformDirection(Vector3.right)) * Quaternion.Euler(0, stage.eulerAngles.y - 90, 0); float low = Mathf.InverseLerp(.55f, .15f, hand.y); me.Go(new Acting.Pose().Hip(0, -.07f - .16f * low, -.02f, 12 + 14 * low).Back(8 + 8 * low, 0, 0, 6 + 6 * low, 0, 0).Head(-14 - 8 * low).Hand(.28f, .62f, .20f, -.28f, .62f, .20f).Foot(.05f, 0, 0, -.05f, 0, 0), 6, .9f); me.See(W(rule.p)); }
        var up = stage.TransformDirection(new Vector3(0, 1, lean * .7f).normalized); var back = stage.TransformDirection(Vector3.right); son.Palm(W(hand + new Vector3(0, 0, .085f)), up, back, Son.Flat); left.Palm(W(hand - new Vector3(0, 0, .085f)), up, back, Son.Flat);
    }
    // ── 덕배 ── 골키퍼일 때는 공을 보고 나서 조금 늦게 몸을 던짐
    void Goalie(float dt)
    {
        float lv = Mathf.Clamp01(hard + .06f * (score[0] - score[1])); if (rule.live && !rule.passed) { hisReact -= dt; if (hisReact < 0 && rule.Guess(ChaRule.Goal - .1f, out _, out var at)) { hisGoal = Mathf.Clamp(at.z + err, -1.25f, 1.25f); hisUp = Mathf.Clamp(at.y, .1f, 1.3f); } } float top = Mathf.Lerp(1.15f, 3.3f, lv), d = hisGoal - hisZ; hisVz = Mathf.MoveTowards(hisVz, Mathf.Clamp(d * 9, -top, top), 16 * dt); hisZ += hisVz * dt; hisLean = Mathf.Lerp(hisLean, Mathf.Clamp(hisVz / 3.2f, -1, 1), 1 - Mathf.Exp(-10 * dt));
        foot[1] = new Vector3(ChaRule.Goal, foot[1].y, hisZ); him.hop = Mathf.Abs(hisLean) * .16f; var c = new Vector3(ChaRule.Goal - .16f, hisUp, hisZ + Mathf.Clamp(hisGoal - hisZ, -.29f, .29f)); him.reachW = him.reachW2 = Mathf.MoveTowards(him.reachW, rule.live && hisReact < 0 ? 1 : 0, dt * 9); him.reach = W(c + Vector3.back * .08f); him.reach2 = W(c + Vector3.forward * .08f); him.See(ball.position);
        roll = Quaternion.AngleAxis(hisLean * (rule.live ? 54 : 16), stage.TransformDirection(Vector3.right)); him.transform.rotation = roll * Quaternion.Euler(0, stage.eulerAngles.y - 90, 0);
    }
    void Sim(float dt)
    {
        acc += Mathf.Min(dt, .05f); rule.knock = 0; bool b0 = rule.bag; while (acc >= ChaRule.Dt)
        {
            acc -= ChaRule.Dt; if (held) continue; rule.Step(ChaRule.Dt); if (!rule.live || rule.passed || saved && rule.v.x * (turn == 0 ? 1 : 1) < 0) continue;
            if (turn == 0) { var c = new Vector3(ChaRule.Goal - .16f, hisUp, hisZ + Mathf.Clamp(hisGoal - hisZ, -.29f, .29f)); float w = him.reachW; if (rule.Hit(c, .115f * w + .01f, new Vector3(-.6f, 0, hisVz), .30f) || rule.Hit(new Vector3(ChaRule.Goal, .45f, hisZ), .15f, new Vector3(0, 0, hisVz), .25f) || rule.Hit(new Vector3(ChaRule.Goal, .85f, hisZ), .15f, new Vector3(0, 0, hisVz), .25f) || rule.Hit(new Vector3(ChaRule.Goal, .16f, hisZ), .12f, new Vector3(0, 0, hisVz), .25f)) Save(false); }
            else { float s = rule.v.magnitude, d = new Vector2(rule.p.y - hand.y, rule.p.z - hand.z).magnitude; if (Mathf.Abs(rule.p.x - KeepX) < .12f && d < .085f + 1.1f / Mathf.Max(s, 6)) { held = true; Save(true); } else if (rule.Hit(hand + Vector3.forward * .085f, .085f, handV * .3f, .35f) || rule.Hit(hand - Vector3.forward * .085f, .085f, handV * .3f, .35f) || rule.Hit(new Vector3(ChaRule.Goal, .55f, body), .14f, Vector3.zero, .25f)) Save(false); }
        }
        if (held) { rule.p = Vector3.Lerp(rule.p, hand + Vector3.left * .10f, 1 - Mathf.Exp(-30 * dt)); rule.v = Vector3.zero; }
        for (int i = 0; i < 2; i++) { var s = i == 0 ? -1 : 1; if (rule.bag && !b0 && Mathf.Sign(rule.p.z) == s) tipV[i] = new Vector2(Mathf.Min(rule.knock, 9) * 38, 0); tipV[i] += (-tip[i] * 260 - tipV[i] * 13) * dt; tip[i] += tipV[i] * dt; bags[i].localRotation = Quaternion.AngleAxis(-tip[i].x, Vector3.forward) * Quaternion.Euler(0, 90 + s * 14, 0); }
        if (rule.bag && !b0) { Snd("press", .8f, .6f); cam.Shake(.12f); hud.Big("가방 맞았다!", .7f, Cream); } if (rule.knock > .8f) { Snd("tong", Mathf.Min(.7f, rule.knock * .09f), Random.Range(.95f, 1.05f)); if (rule.p.y < ChaRule.R + .03f) puffs.Dust(new Vector2(rule.p.x, rule.p.z), .06f, 3); }
        ball.localPosition = rule.p; var h = new Vector3(rule.v.x, 0, rule.v.z); if (!held && h.magnitude > .05f) ball.localRotation = Quaternion.AngleAxis(h.magnitude / ChaRule.R * Mathf.Rad2Deg * dt * .6f, Vector3.Cross(Vector3.up, h.normalized)) * Quaternion.AngleAxis(rule.w.y * Mathf.Rad2Deg * dt * .5f, Vector3.up) * ball.localRotation;
    }
    void Save(bool grab) { if (!saved) { saved = true; Snd(grab ? "teok" : "ppeok", 1); cam.Shake(.20f); cam.Punch(1.2f); if (turn == 1) Rumble(1, .15f); StartCoroutine(Freeze(.09f)); } }

    protected override IEnumerator Match()
    {
        Eye(true); Behind(rear); shots[0] = shots[1] = 0; shot = 0; Say(1, met ? "다섯 번씩. 가방 넘으면 노골이다." : "가방 사이가 골대다. 높으면 무효."); met = true;
        while (true) { turn = shot % 2; yield return One(); shots[turn]++; shot++; int l0 = Mathf.Max(0, Five - shots[0]), l1 = Mathf.Max(0, Five - shots[1]); bool even = shots[0] == shots[1]; if (shots[0] <= Five && shots[1] <= Five ? score[0] > score[1] + l1 || score[1] > score[0] + l0 : even && score[0] != score[1]) break; if (even && shots[0] == Five && score[0] == score[1]) { hud.Big("한 번씩 더!", 1, Gold); yield return new WaitForSeconds(.8f); } }
        int w = score[0] > score[1] ? 0 : 1; Off(); Behind(false); me.Go(Acting.Stand); foot[0] = new Vector3(1.1f, foot[0].y, 0); foot[1] = new Vector3(2.1f, foot[1].y, 0); me.transform.rotation = Quaternion.Euler(0, stage.eulerAngles.y + 90, 0); him.transform.rotation = Quaternion.Euler(0, stage.eulerAngles.y - 90, 0); yield return Result(w, null, w == 0 ? new[] { "공이 이상하게 휘었어.", "아, 반대로 뛰었어." } : new[] { "손에 맞고 나갔다!", "발등으로 차야지, 발등." }); hard = Mathf.Clamp(hard + (w == 0 ? .15f : -.2f), 0, 1);
    }
    IEnumerator One()
    {
        me.hop = 0; me.reachW = me.reachW2 = 0; rule.Put(); acc = 0; kicked = saved = held = chase = false; bt = 0; float lv = Mathf.Clamp01(hard + .06f * (score[0] - score[1])); react = -1; ball.localRotation = Random.rotation; me.transform.rotation = Quaternion.Euler(0, stage.eulerAngles.y + (turn == 0 ? 90 : -90), 0); float t;
        if (turn == 0)
        {
            phase = "차기"; son.Hide(); left.Hide(); foot[0] = behind ? new Vector3(-.44f, foot[0].y, .15f) : Stand_(0); foot_ = new Vector2(-.36f, .10f); lunge = lungeV = 0; footV = Vector2.zero; hisZ = hisVz = hisLean = 0; hisGoal = 0; hisUp = .62f; hisReact = Mathf.Lerp(.35f, .13f, lv) * Random.Range(.85f, 1.25f); err = Bell() * Mathf.Lerp(.30f, .07f, lv); him.Go(Ready); him.Face(5); LookKick(0); cam.Cut(); hud.Tag($"{shots[0] + 1}번째"); talk.Hint("앞으로 휙", "차기", "왼쪽 단추", "띄우기"); if (shots[0] > 0 && Random.value < .4f) Say(1, "왼쪽으로 찰 거지?", "다 보인다.", "빨리 차!", "어디로 찰지 다 보여.");
            float sway = Random.value * 9; for (t = 0; !kicked; t += Time.deltaTime) { hisGoal = Mathf.Sin((Time.time + sway) * 2.1f) * .22f; Goalie(Time.deltaTime); Foot(Time.deltaTime); Sim(Time.deltaTime); yield return null; } talk.Hint(); hisGoal = hisZ; phase = "날아감";
        }
        else
        {
            phase = "막기"; Leg(false); him.reachW = him.reachW2 = 0; body = bodyV = lean = duckV = 0; duck = .95f; hand = new Vector3(KeepX, .70f, 0); handV = Vector3.zero; him.hop = 0; him.Go(Acting.Stand); him.Face(5); LookKeep(0); cam.Cut(); hud.Tag("막기"); talk.Hint("마우스", "손 뻗어 막기"); var away = Quaternion.Euler(0, stage.eulerAngles.y + 90, 0); him.transform.rotation = away;
            float side = Random.value < .5f ? -1 : 1, z = side * Random.Range(.35f, Mathf.Lerp(.88f, 1.05f, lv)), y = Random.value < .45f ? Random.Range(.6f, 1.05f) : .14f; fake = Random.value < Mathf.Lerp(0, .45f, lv); float run = side * .35f; Vector3 A = new Vector3(-1.5f, foot[1].y, -run), B = new Vector3(-.26f, foot[1].y, -.10f); foot[1] = A; aimAt = new Vector3(ChaRule.Goal, y, z); float wait = Random.Range(.7f, 1.5f);
            // 차기 전에 찰 쪽을 힐끔 봄. 세지면 일부러 딴 데를 봄
            for (t = 0; t < wait; t += Time.deltaTime) { him.See(W(t > wait * .35f && t < wait * .8f ? new Vector3(ChaRule.Goal, .3f, fake ? -z : z) : rule.p)); Hands(Time.deltaTime); Sim(Time.deltaTime); yield return null; }
            float sec = .62f; for (t = 0; t < sec; t += Time.deltaTime) { float u = t / sec; foot[1] = Vector3.Lerp(A, B, u * u * (3 - 2 * u) * .5f + u * .5f); him.folk.speed = 2.0f; him.hop = Mathf.Abs(Mathf.Sin(u * Mathf.PI * 2)) * .05f; him.See(W(rule.p)); if (u > .62f) him.Go(Swing0, 7); Hands(Time.deltaTime); Sim(Time.deltaTime); yield return null; }
            him.folk.speed = 0; him.hop = 0; him.Go(Swing1, 9, .8f); him.Face(6); float s = Mathf.Lerp(8.4f, 14.5f, lv) * Random.Range(.92f, 1.08f), T = ChaRule.Goal / s; rule.v = new Vector3(s, (y - ChaRule.R + .5f * 9.81f * T * T) / T, z / T); if (y < .2f) rule.v.y = Mathf.Min(rule.v.y, 1.4f); rule.w = new Vector3(0, Bell() * Mathf.Lerp(5, 26, lv), 0); rule.v.z -= rule.w.y * .010f * s * T; rule.live = true; kicked = true; Snd("ppeong", .8f, .95f); puffs.Dust(Vector2.zero, .14f, 9); cam.Shake(.05f); phase = "날아옴"; talk.Hint();
        }
        bool called = false; float end = 0; for (t = 0; t < 4 && end < 1.5f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; if (turn == 0) { Goalie(dt); Foot(dt); if (rule.live && t < .5f) pace = Mathf.Approximately(pace, 1) && rule.p.x > ChaRule.Goal - 1.6f && !rule.passed && !saved ? .45f : rule.passed || saved ? 1 : pace; } else { Hands(dt); him.See(ball.position); } Sim(dt);
            if (!called && (rule.passed || held || saved && (rule.v.x < .2f || rule.age > 1.4f) || rule.live && (rule.age > 2.6f || rule.v.magnitude < .15f && rule.age > .3f || Mathf.Abs(rule.p.z) > 4))) { called = true; pace = 1; int c = held ? 0 : rule.Call(); Verdict(c); if (c == 2) { yield return new WaitForSeconds(1.3f); yield return One(); yield break; } } if (called) end += dt; yield return null;
        }
        pace = 1; if (!called) Verdict(rule.Call() == 1 ? 1 : 0); him.reachW = him.reachW2 = 0; him.hop = 0; roll = Quaternion.identity; him.Go(Acting.Stand);
    }
    static readonly Acting.Pose Ready = new Acting.Pose().Hip(0, -.07f, -.02f, 12).Back(8, 0, 0, 6, 0, 0).Head(-14).Hand(.32f, .60f, .20f, -.32f, .60f, .20f).Foot(.05f, 0, 0, -.05f, 0, 0), Swing0 = new Acting.Pose().Foot(0, .22f, -.26f, 0, 0, 0).Back(6, 0, 0, 4, 0, 0), Swing1 = new Acting.Pose().Foot(0, .30f, .34f, 0, 0, 0).Back(-8, 0, 0, -4, 0, 0);
    void Later(string[] s) => StartCoroutine(After(.75f, () => Say(1, s)));
    void Verdict(int c)
    {
        bool mine = turn == 0; if (c == 2) { hud.Big("높았나?", 1, Cream); Say(1, mine ? "높았어, 무효. 다시 차." : "아 들어갔잖아! 다시 찬다."); return; }
        if (c == 1) { score[turn]++; Count(); hud.Big(mine ? "골!" : "먹혔다", 1, mine ? Gold : Pale); Snd(mine ? "win" : "aww", .6f); him.Face(mine ? 4 : 2); Later(mine ? new[] { "아, 손 스쳤는데!", "모래 튀었어, 모래.", "그걸 거기로 차냐." } : new[] { "봤냐?", "골이다, 골!", "구석 들어갔다!" }); }
        else { bool high = rule.passed && Mathf.Abs(rule.over) < ChaRule.Half && !saved; hud.Big(held ? "잡았다!" : saved ? (mine ? "막혔다" : "막았다!") : high ? "너무 높다" : "빗나갔다", 1, mine ? Pale : Gold); Snd(mine ? "aww" : "ting", .55f); him.Face(mine ? 2 : 4); Later(mine ? saved ? new[] { "하나도 안 아파.", "거기로 올 줄 알았지." } : new[] { "어디다 차는 거야.", "공 네가 주워 와." } : new[] { "살살 찬 거야.", "아, 삐끗했다." }); }
        last = $"{(mine ? "나" : "덕배")} {(c == 1 ? "골" : held ? "잡힘" : saved ? "막힘" : "빗나감")} {score[0]}:{score[1]} [옆 {rule.over:0.00} 높이 {rule.height:0.00} {rule.age:0.00}초]";
    }
    void Off() { pace = 1; if (shoe) Leg(false); son.Hide(); left.Hide(); hud.Tag(); talk.Hint(); him.hop = 0; him.reachW = him.reachW2 = 0; me.hop = 0; me.quick = 4; }
    protected override void Wipe() { StopAllCoroutines(); Off(); Behind(false); rule.Put(); ball.localPosition = rule.p; foot[1] = new Vector3(ChaRule.Goal, foot[1].y, 0); him.transform.SetPositionAndRotation(W(foot[1]), Quaternion.Euler(0, stage.eulerAngles.y - 90, 0)); foot[0] = Stand_(0); me.transform.position = W(foot[0]); }

    // ── 시험하는 손 ── 바라는 움직임(판 위 미터)을 마우스로 거꾸로
    public override void Brain(float skill, float _, ref Vector2 mv, ref bool press, ref float wheel)
    {
        float dt = Time.deltaTime; bt += dt; if (phase == "차기" && !kicked)
        {
            if (react < 0) { react = Mathf.Lerp(1.0f, .5f, skill); float s = Random.value < .5f ? -1 : 1; aimAt = new Vector3(5, 0, s * Random.Range(.5f, .95f) + Bell() * Mathf.Lerp(.55f, .08f, skill)); } var dir = new Vector2(aimAt.x, aimAt.z).normalized; Vector2 d; var back = -dir * .52f; if (bt < react) d = Vector2.ClampMagnitude(back - foot_, 1.6f * dt); else d = dir * (Mathf.Lerp(6, 11, skill) * dt); Floor(new Vector3(foot_.x, .05f, foot_.y), 1.5f, out var ax, out var ay); float det = ax.x * ay.y - ax.y * ay.x; mv = new Vector2(d.x * ay.y - d.y * ay.x, ax.x * d.y - ax.y * d.x) / det;
        }
        else if (phase == "날아옴" && rule.age > Mathf.Lerp(.42f, .22f, skill) && !saved && rule.Guess(KeepX, out var _1, out var at)) { if (react < 0) { react = 1; err = Bell() * Mathf.Lerp(.24f, .04f, skill); } var d = at + Vector3.forward * err - hand; float k = Mathf.Lerp(40, 75, skill); mv = Vector2.ClampMagnitude(new Vector2(d.z, d.y) * 900, k * 60 * dt); }
    }
}
