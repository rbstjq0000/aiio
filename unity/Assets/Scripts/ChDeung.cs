using System.Collections;
using UnityEngine;

// ── 아빠 등 밟기 ── 백까지 세는 동안. W A S D로 아픈 데를 찾고, 마우스로 중심을 잡고, 아빠가 숨을 내쉴 때 꾹 누름
// 숨 들이쉴 때까지 누르고 있으면 아파함. 옆구리는 간지럼. 시원하게 푼 자리마다 백 원, 하루에 한 번만. 모델은 blender/ajeo.py의 ajeo6(서 있는 채로 만든 것을 여기서 눕힘)
public class Deung : Ch
{
    public static bool story, hush; public static int got;      // 이야기에서는 빨리 세고 돈은 대본이 줌
    public const float X = .35f, Y = 1.82f; const float Up = .137f; static float Beat_ => story ? .44f : .60f; Ajeossi dad; Transform chest, spine, head, hips; Quaternion[] r0; Vector3 c0, h0; Vector3 O, Ax, Rt; bool on, called; float breath, bt, squash, pain, giggle, mumble, at, side, roll, rv, press; int mood; AudioSource air_;
    static readonly float[,] Back = { { .24f, .150f }, { .30f, .166f }, { .34f, .166f }, { .40f, .156f }, { .48f, .138f }, { .58f, .124f }, { .70f, .126f }, { .80f, .130f }, { .88f, .122f }, { .945f, .104f } };
    static AudioClip Crack => Sfx.New("뼈 뚜둑", .34f, (t, r) => { float s = 0; foreach (var (a, f, v) in new[] { (.0f, 1150f, .8f), (.055f, 880f, 1f), (.125f, 1320f, .7f), (.150f, 960f, .9f) }) { float q = t - a; if (q > 0) s += v * Mathf.Exp(-q * 210) * (Mathf.Sin(6.2832f * f * q) * .7f + ((float)r.NextDouble() - .5f) * .8f) + v * .35f * Mathf.Exp(-q * 70) * Mathf.Sin(6.2832f * 190 * q); } return s * .8f; });
    static AudioClip Sigh => Sfx.New("아빠 숨", 1.3f, (t, r) => { float x = (float)r.NextDouble() * 2 - 1; s1 += (x - s1) * .10f; s2 += (s1 - s2) * .10f; return s2 * 1.9f * Mathf.Sin(Mathf.Clamp01(t / 1.3f) * Mathf.PI) * (1 - .4f * t); }); static float s1, s2;
    static AudioClip Groan(int k) => Voice("아빠" + k, k == 0 ? .75f : .95f, k == 0 ? 118 : 104);
    static float Hi(float s) { for (int i = 1; i < 10; i++) if (s < Back[i, 0] || i == 9) return Mathf.Lerp(Back[i - 1, 1], Back[i, 1], Mathf.InverseLerp(Back[i - 1, 0], Back[i, 0], s)); return .12f; }
    Vector3 On(float s, float x) { float h = Hi(s) * Mathf.Pow(Mathf.Max(.05f, 1 - Mathf.Pow(Mathf.Min(1, Mathf.Abs(x) / .178f), 2.35f)), 1 / 2.35f); return O + Ax * s + Rt * x + Vector3.up * (h + .010f * breath - .014f * squash); }

    void Start()
    {
        foreach (var a in FindObjectsByType<Ajeossi>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (a.name == "아빠") dad = a; if (!dad) { Debug.LogWarning("아빠가 없음"); off = true; return; } dad.enabled = false; O = V(X, Y, Up); Ax = V(-1, 0); Rt = V(0, 1); dad.transform.SetPositionAndRotation(O, Quaternion.LookRotation(Vector3.down, Ax)); Transform F(string n) { foreach (var q in dad.GetComponentsInChildren<Transform>(true)) if (q.name == n) return q; return null; } chest = F("Chest"); spine = F("Spine"); head = F("Head"); hips = F("Hips"); r0 = new[] { chest.localRotation, spine.localRotation, head.localRotation, hips.localRotation }; c0 = chest.localPosition; h0 = head.localPosition;
        Wall(O + Ax * .42f + Vector3.up * .0f, new Vector3(1.72f, .26f, .36f)); air_ = Loop(Sigh); air_.loop = false; air_.transform.position = transform.position; bt = R(0, 3);
    }
    // 숨. 들이쉬면 등이 올라오고 내쉬면 내려감. Out_이면 내쉬는 중
    const float Cyc = 2.7f, In = 1.15f; bool Out_ => bt > In && bt < Cyc - .12f; bool Suck => bt < In - .10f;
    void Update()
    {
        if (!dad || off) return; float was = bt; bt = (bt + dt * (giggle > 0 ? 2.2f : 1)) % Cyc; breath = bt < In ? Mathf.SmoothStep(0, 1, bt / In) : 1 - Mathf.SmoothStep(0, 1, (bt - In) / (Cyc - In)); if (was < In && bt >= In && (on || (T_ - O).sqrMagnitude < 6)) { air_.volume = on ? .55f : .12f; air_.pitch = R(.94f, 1.05f); air_.Play(); } pain = Mathf.MoveTowards(pain, 0, dt * 1.6f); giggle = Mathf.MoveTowards(giggle, 0, dt); dad.Face(pain > .15f ? 2 : giggle > .1f ? 3 : mood);
        if (!on && !called && !hush && Chueok.boy && !Chueok.boy.walk.busy && (T_ - transform.position).sqrMagnitude < 2.6f) { called = true; Talk_("등 좀 밟아 봐라.", "아들, 와서 등 좀 밟아."); }
    }
    Vector3 T_ => Chueok.boy.transform.position; void Talk_(params string[] s) => Chueok.boy.talk.Tell(head, s[Random.Range(0, s.Length)], false, true);
    void LateUpdate()
    {
        if (!dad || off) return; spine.localRotation = r0[1]; chest.localRotation = r0[0]; head.localRotation = r0[2]; hips.localRotation = r0[3]; chest.localPosition = c0; head.localPosition = h0; float w = giggle > 0 ? Mathf.Sin(Time.time * 23) * 5 * Mathf.Min(1, giggle * 2) : 0; hips.rotation = Quaternion.AngleAxis(w * .8f, Ax) * hips.rotation; spine.rotation = Quaternion.AngleAxis(-w * .6f, Ax) * spine.rotation; chest.position += Vector3.up * (.010f * breath - .012f * squash); chest.rotation = Quaternion.AngleAxis(w + (pain > 0 ? -7 * pain : 0), Rt) * chest.rotation;
        // 얼굴은 이쪽으로 돌려 뺨을 베개에 댐
        float a = 76 + 5 * Mathf.Sin(Time.time * .37f); if (Vector3.Dot(Quaternion.AngleAxis(a, Ax) * Vector3.down, -Rt) < 0) a = -a; head.rotation = Quaternion.AngleAxis(a, Ax) * Quaternion.AngleAxis(pain * 9 + squash * 3, Rt) * head.rotation; head.position += Vector3.up * .014f;
    }

    static Acting.Pose Bal(float roll, float ph, float go, float press) { float l = Mathf.Max(0, Mathf.Sin(ph)) * go, r = Mathf.Max(0, -Mathf.Sin(ph)) * go, q = Mathf.Abs(roll); return new Acting.Pose().Hip(-roll * .03f, -.05f - .075f * press - .02f * go, -.01f, 6 + 9 * press, 0, -roll * 5).Back(4 + 6 * press, 0, -roll * 6, 3 + 5 * press, 0, -roll * 7).Head(13, 0, -roll * 8).Hand(.30f - .05f * press, .70f + .34f * roll + .08f * q - .10f * press, .04f, -.30f + .05f * press, .70f - .34f * roll + .08f * q - .10f * press, .04f).Elbow(.5f, .5f, .5f, .5f).Foot(.005f, .055f * l, .02f * Mathf.Cos(ph) * go, -.005f, .055f * r, -.02f * Mathf.Cos(ph) * go).Tip(18 * l, 18 * r, 8, -8); }
    float ph, go; void Put_() { T.position = On(at, side) + Vector3.down * .004f; T.rotation = Quaternion.LookRotation(Ax) * Quaternion.Euler(0, 0, -roll * 17); me.hop = .012f; me.Go(Bal(roll, ph, go, press), 6, .75f); }
    // 발치 뒤에서 봄. 그래야 W가 화면 위(머리 쪽), D가 화면 오른쪽이라 아빠 말이랑 맞음
    void Cam() { var a = O + Ax * .62f + Vector3.up * .60f; var e = a - Ax * 1.46f - Rt * .80f; e.y = 1.46f; t.cam.shot = new Pose(e, Quaternion.LookRotation(a - e)); t.cam.shotFov = 53; t.cam.shooting = true; t.talk.low = true; }
    IEnumerator Climb_(bool first) { var a = T.position; at = .46f; side = 0; roll = rv = press = 0; ph = go = 0; me.Go(Acting.Squat, 5); yield return W(.18f); var q0 = T.rotation; me.hop = .012f; me.Go(Bal(0, 0, 0, 0), 5); yield return Over(.34f, u => { var p = Vector3.Lerp(a, On(at, side), Ease(u)); p.y += .16f * Mathf.Sin(u * Mathf.PI); T.position = p; T.rotation = Quaternion.Slerp(q0, Quaternion.LookRotation(Ax), Ease(u)); }); squash = 1; pain = first ? .5f : 0; me.Kick(1, -.7f); Snd("teok", .35f, .6f); Snd(Groan(0), .30f); Put_(); }

    static string Num(int n) => n == 100 ? "백!" : new[] { "", "십", "이십", "삼십", "사십", "오십", "육십", "칠십", "팔십", "구십" }[n / 10] + "!";
    static string Day => System.DateTime.Now.ToString("yyyyMMdd") + "." + Nal.Now; static string paid = "";
    protected override IEnumerator Do()
    {
        called = on = true; Cam(); mood = 0; Talk_("백까지만 세."); yield return W(.7f); yield return Climb_(true); t.talk.Hint("W A S D", "자리 옮기기", "마우스 좌우", "중심 잡기", "왼쪽 단추", "내쉴 때 꾹");
        float s = 0, relief = 0, tellT = 1.1f, inHold = 0, ds = 0, warm = 0, offT = 0; int done = 0, falls = 0, told = 0, hot = -1; bool locked = false; var sp = Spot(-1); float seed = R(0, 50), rb = 0; int bad = 0;
        while (true)
        {
            yield return null; s += dt; int cnt = Mathf.Min(100, (int)(s / Beat_)); if (cnt / 10 > told) { told = cnt / 10; Say(Num(told * 10)); } if (cnt >= 100 || s > 1.5f && (Pad.Use || Pad.Back)) break; var mv = Pad.Move; float ms = Pad.Stroke().x; bool hit = Pad.Hit; var d = sp - new Vector2(at, side); float far = d.magnitude;
            if (Robot) { rb += dt; ms = Mathf.Clamp(-(roll * 1.0f + rv * .35f), -1, 1) * dt * .9f; mv = far > .022f && press < .1f ? new Vector2(Mathf.Clamp(d.y * 30, -1, 1), Mathf.Clamp(d.x * 30, -1, 1)) : Vector2.zero; hit = far < .035f && (Out_ && bt > In + .12f && bt < Cyc - .30f); }
            // 중심. 가만두면 점점 기울고, 마우스 간 쪽으로 몸이 감
            float wob = .55f * Mathf.Sin(s * 1.9f + seed) + .35f * Mathf.Sin(s * 3.7f + seed * 2) + side * 5; float hard_ = (.55f + .5f * Mathf.Clamp01(s / 45)) * (1 + .7f * press + .5f * go); if (giggle > 0) wob += Mathf.Sin(s * 21) * 5 * giggle; int n = Mathf.Clamp(Mathf.CeilToInt(dt / .008f), 1, 16); float h = dt / n; for (int i = 0; i < n; i++) { rv += (3.4f * roll + wob * hard_) * h; rv *= Mathf.Exp(-1.5f * h); roll += rv * h + ms / n * 5.5f; rv += ms / n * 9; }
            // 옮겨 가기
            bool walk = mv.sqrMagnitude > .05f && press < .3f; go = Mathf.MoveTowards(go, walk ? 1 : 0, dt * 6); if (go > .01f) { float p0 = ph; ph += dt * 10.5f; if (Mathf.Floor(p0 / Mathf.PI) != Mathf.Floor(ph / Mathf.PI) && go > .5f) { Snd("sabak", .14f, R(.7f, .9f)); rv += R(-.22f, .22f); squash = Mathf.Max(squash, .45f); } at = Mathf.Clamp(at + mv.y * .17f * dt * go, .30f, .88f); side = Mathf.Clamp(side + mv.x * .11f * dt * go, -.105f, .105f); offT = 0; }
            // 꾹
            if (!hit) { locked = false; inHold = 0; } press = Mathf.MoveTowards(press, hit && !locked ? 1 : 0, dt * 7); squash = Mathf.MoveTowards(squash, press, dt * 5); mood = press > .5f && far < .06f && Out_ ? 1 : 0; float good = Mathf.InverseLerp(.075f, .028f, far);
            if (press > .6f && !locked)
            {
                if (Mathf.Abs(side) > .078f && at > .42f && at < .72f) { giggle = 1.1f; locked = true; Talk_("야, 거긴 간지러!", "하지 마, 간지러!"); Snd("aww", .2f, .8f); }
                else if (Suck) { inHold += dt; if (inHold > .22f) { pain = 1; locked = true; bad++; relief = Mathf.Max(0, relief - .25f); rv += (Random.value < .5f ? -1 : 1) * .9f; Snd(Groan(0), .4f, 1.12f); Talk_("윽! 숨 좀 쉬자.", "아야야, 뼈 부러져.", "윽, 지금 말고."); tellT = 1.4f; } }
                else if (Out_) { if (good > 0) { relief += dt * good * (done < 2 ? 1.15f : .72f); warm += dt; if (warm > .5f && relief < .9f) { warm = -1.1f; Snd(Groan(1), .32f, R(.95f, 1.05f)); } } else { ds += dt; if (ds > .7f) { ds = -1.5f; Talk_("거긴 안 아퍼.", "거기 말고."); } } }
            }
            if (relief >= 1) { relief = 0; warm = 0; done++; Snd(Crack, .75f, R(.94f, 1.06f)); Snd(Groan(1), .42f); Thud_(.06f); mood = 1; Talk_(done switch { 1 => "어우, 시원하다.", 2 => "으어, 거기였네.", 3 => "아이고, 좋다.", 4 => "우리 아들 잘하네.", _ => new[] { "으어어.", "거기도 뭉쳤네.", "야, 시원하다.", "어이구, 됐다." }[done % 4] }); sp = Spot(at); hot = -1; tellT = 1.5f; }
            // 말로 알려 줌. 가까우면 가깝다고
            tellT -= dt; if (tellT <= 0 && press < .3f) { d = sp - new Vector2(at, side); far = d.magnitude; int k = far < .040f ? 0 : Mathf.Abs(d.x) > Mathf.Abs(d.y) * .9f + .01f ? d.x > 0 ? 1 : 2 : d.y > 0 ? 3 : 4; if (k != hot || k == 0 && offT > 2.6f) { Talk_(k == 0 ? hot == 0 ? new[] { "거기 꾹 눌러.", "뒤꿈치로 꾹." } : new[] { "어, 거기.", "거기다." } : k == 1 ? new[] { "좀 위에.", "더 위에. 날갯죽지." } : k == 2 ? new[] { "좀 밑에.", "밑으로. 허리." } : k == 3 ? new[] { "오른쪽으로 조금.", "그 옆에. 오른쪽." } : new[] { "왼쪽으로 조금.", "그 옆에. 왼쪽." }); hot = k; offT = 0; tellT = .9f; } else tellT = .25f; } offT += dt; Put_();
            if (Mathf.Abs(roll) > 1) { falls++; float w = Mathf.Sign(roll); t.talk.Hint(); squash = 0; press = 0; T.rotation = Quaternion.LookRotation(Ax); me.hop = 0; yield return Tumble(Rt * w * 1.35f + Vector3.up * .5f, false, "으악!", "어어어!"); Talk_(falls == 1 ? "괜찮냐? 양말 벗고 올라와." : "조심 좀 해라."); s += 1.0f; var side_ = O + Ax * .30f - Rt * .52f * -w; side_.y = 0; yield return t.Go(side_, Quaternion.LookRotation(-Rt * w).eulerAngles.y); me.Off(); yield return Climb_(false); hot = -1; tellT = .7f; t.talk.Hint("W A S D", "자리 옮기기", "마우스 좌우", "중심 잡기", "왼쪽 단추", "내쉴 때 꾹"); }
        }
        // 내려와서 받기
        t.talk.Hint(); press = 0; squash = 0; me.hop = .012f; var a0 = T.position; var q0 = T.rotation; var b0 = O + Ax * .62f - Rt * .50f; b0.y = 0; var qb = Quaternion.LookRotation(Rt); me.Go(Acting.Stand, 5); yield return Over(.36f, u => { var p = Vector3.Lerp(a0, b0, Ease(u)); p.y += .12f * Mathf.Sin(u * Mathf.PI); T.position = p; T.rotation = Quaternion.Slerp(q0, qb, Ease(u)); }); me.hop = 0; me.Kick(1, -.9f); Snd("teok", .3f, .8f); yield return W(.25f); me.Off(); mood = done > 0 ? 1 : 0; last = $"등 밟기 {done}군데, 떨어짐 {falls}, 아야 {bad}, {s:0}초"; Debug.Log("[아빠] " + last); got = done;
        if (story) { Talk_(done == 0 ? "그냥 서 있었지, 너." : "어우, 시원하다."); yield return W(1.4f); } else if (done == 0) Talk_("그냥 서 있었지, 너."); else if (paid == Day || !Purse.memo && PlayerPrefs.GetString("아빠용돈", "") == Day) Talk_("시원하다. 돈은 아까 줬다.", "어우, 좋다. 돈은 내일.");
        else
        {
            int won = Mathf.Min(5, done) * 100; paid = Day; if (!Purse.memo) PlayerPrefs.SetString("아빠용돈", Day); Talk_($"옛다, {Han(won)} 원.", $"자, {Han(won)} 원. 과자 사 먹어."); yield return W(.5f); var c = O + Ax * 1.02f - Rt * .30f; c.y = .02f; var coin = Lump(new Color32(206, 208, 206, 255), new Vector3(.026f, .0015f, .026f), true, .9f); coin.position = c; Snd("tin", .35f, 1.3f); me.Go(Acting.Squat, 3.4f); me.See(c); yield return Hand(c + Vector3.up * .02f, .4f); coin.SetParent(b.palm, true); Snd("ting", .4f); yield return W(.12f); me.Go(Acting.Stand, 3); yield return Drop(.3f); Destroy(coin.gameObject); Purse.Money(won); me.Off(); Say(won >= 300 ? "앗싸!" : "애걔, 더 밟을걸.");
        }
        yield return W(.7f); on = false; mood = 0; T.position = new Vector3(T.position.x, 0, T.position.z); Unshot();
    }
    static string Han(int w) => new[] { "", "백", "이백", "삼백", "사백", "오백" }[w / 100]; public static string last = ""; void Thud_(float s) { me.Kick(1, -.4f); }
    static Vector2 Spot(float not) { for (int i = 0; i < 40; i++) { var q = new Vector2(R(.36f, .84f), R(.022f, .066f) * (Random.value < .5f ? -1 : 1)); if (not < 0 ? Mathf.Abs(q.x - .46f) > .14f : Mathf.Abs(q.x - not) > .16f) return q; } return new Vector2(.7f, .05f); }
}
