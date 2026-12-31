using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 달고나. 문방구 옆 좌판. 아저씨가 쇠국자에 설탕을 녹이고 소다를 넣어 부풀린 다음, 쇠판에 탁 엎어 누르고 모양을 찍어서 건네줌
// 받은 달고나는 왼손에 들고 오른손 이쑤시개로 금을 콕콕 파서 바깥을 떼어 냄. 덕배보다 먼저 떼면 이기고, 뿌러뜨리면 짐. R로 몰래 침 바르기
public class Dalgo : Noli
{
    public Material candyMat, inkMat, steelMat, flame; public Ajeossi man; readonly Candy[] c = new Candy[2]; readonly Transform[] pivot = new Transform[2], pin = new Transform[2]; Transform ladle, chop, press; readonly Transform[] cut = new Transform[4]; Transform lump, tip_; Material lumpMat; Mesh grains; [HideInInspector] public Vector2 tip; Vector2 tip1, was1; float skill1 = .5f, dip, lick, tick, look, lookT, spin, peck, lift = 1; bool caught, eyes, made; int shape, warns, mal; public const float Him = -.64f;
    protected override string[] Hello => new[] { "야, 달고나 하자. 나 어제 우산 반까지 뗐다.", "아저씨, 여기 두 개요! 야, 빨리 앉아." }; protected override string[] Again => new[] { "또 뿌러뜨리려고?", "나 아까 손 떨려서 그런 거다. 다시 앉아." };
    protected override Vector3 Stand_(int w) => new Vector3(-.31f, 0, w * Him); protected override float Turn(int w) => 90; protected override Vector3 Fore(int w) => Vector3.right; protected override Acting.Pose Rest => Sit; protected override float Big => .78f; protected override Vector2 Bent => new Vector2(30, 34); protected override float Elbow => .9f;
    protected override Vector3[] Way(Vector3 from) => new[] { new Vector3(-.75f, 0, 0) }; protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(-.75f, 0, Him) };
    static readonly Acting.Pose Sit = new Acting.Pose().Hip(0, -.235f, -.02f, 20).Back(18, 0, 0, 14, 0, 0).Head(6).Hand(.06f, .50f, .28f, -.06f, .50f, .28f).Elbow(1.3f, 1.3f, .2f, .2f).Foot(.06f, 0, .08f, -.06f, 0, .08f).Tip(0, 0, 14, -14);
    static readonly Vector3 Fire_ = new Vector3(.23f, .094f, -.60f), Plate = new Vector3(.11f, .0055f, -.30f), Rest_ = new Vector3(.20f, .012f, -.12f); static readonly Quaternion Handle = Quaternion.LookRotation(new Vector3(1, 0, -.25f));      // 자루가 아저씨 쪽

    protected override void Set()
    {
        Jumeok();
        for (int w = 0; w < 2; w++) { pivot[w] = new GameObject("손에 든 달고나").transform; pivot[w].SetParent(stage, false); pin[w] = Part("pick", Vector3.zero); pin[w].gameObject.SetActive(false); }
        ladle = Part("ladle", Rest_); chop = Part("chop", Vector3.zero); press = Part("press", Vector3.zero); lumpMat = new Material(candyMat); lump = Put("녹은 설탕", Dome(), lumpMat, Vector3.zero); lump.gameObject.SetActive(false); for (int k = 0; k < 4; k++) cut[k] = Put("모양틀 " + Candy.Names[k], Candy.Cutter(k), steelMat, Vector3.zero); Tidy_();
        for (int i = 0; i < 14; i++) { var m = new Mesh(); float a = i * 2 * Mathf.PI / 14; var o = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var s = new Vector3(-o.z, 0, o.x); m.vertices = new[] { o * .026f - s * .0032f, o * .026f + s * .0032f, o * .036f + Vector3.up * .015f, o * .029f - s * .0016f, o * .029f + s * .0016f, o * .034f + Vector3.up * .009f }; m.colors = new[] { new Color(.3f, .5f, 1, .1f), new Color(.3f, .5f, 1, .1f), new Color(.2f, .4f, 1, .55f), new Color(.7f, .9f, 1, .8f), new Color(.7f, .9f, 1, .8f), new Color(.4f, .7f, 1, .3f) }; m.uv = new Vector2[6]; m.triangles = new[] { 0, 2, 1, 0, 1, 2, 3, 5, 4, 3, 4, 5 }; fire[i] = Put("불꽃", m, flame, new Vector3(.23f, .087f, -.60f)); fire[i].GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
    }
    // 아저씨 손 자리가 손목으로 잡혀 있어서(손 뼈가 생기기 전에 잰 것) 연장이 팔뚝에 걸림. 주먹 한가운데로 다시 잼
    void Jumeok() { if (!man) return; foreach (var s in new[] { "L", "R" }) { Transform l = null, h = null, a = null, b = null; foreach (var t in man.GetComponentsInChildren<Transform>(true)) { if (t.name == "ArmL" + s) l = t; if (t.name == "Hand" + s) h = t; if (t.name == "FinA" + s) a = t; if (t.name == "FinB" + s) b = t; } if (!l || !h || !a || !b) continue; var p = l.InverseTransformPoint((h.position + a.position * 2 + b.position) / 4); if (s == "L") man.gripL = p; else man.gripR = p; } }
    readonly Transform[] fire = new Transform[14]; protected override void Tick(float dt) { if (!fire[0]) return; for (int i = 0; i < 14; i++) fire[i].localScale = new Vector3(1, .75f + .45f * Mathf.PerlinNoise(Time.time * 11, i * 3.7f), 1); }
    void Tidy_() { ladle.localPosition = new Vector3(.23f, .094f, -.60f); ladle.localRotation = Handle; chop.localPosition = new Vector3(.23f, .012f, -.47f); chop.localRotation = Quaternion.Euler(0, 20, 90); press.localPosition = new Vector3(.26f, .001f, -.36f); press.localRotation = Quaternion.identity; for (int k = 0; k < 4; k++) { cut[k].localPosition = Mold(k); cut[k].localRotation = Quaternion.identity; } lump.gameObject.SetActive(false); if (man) { man.leftW = man.rightW = 0; man.lookW = 1; man.look = W(Plate); } }
    static Vector3 Mold(int k) => new Vector3(.075f, .001f, .135f - k * .078f);
    // 반구. 높이랑 너비는 크기로 맞춤
    static Mesh Dome() { const int A = 40, B = 10; var v = new List<Vector3>(); var u = new List<Vector2>(); var f = new List<int>(); for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { float a = i * 2 * Mathf.PI / A, r = 1 - j / (float)B, y = Mathf.Pow(1 - Mathf.Pow(r, 2.6f), .5f); v.Add(new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r)); u.Add(new Vector2(Mathf.Cos(a) * r * .48f + .5f, Mathf.Sin(a) * r * .48f + .5f)); if (i < A && j < B) { int k = j * (A + 1) + i; f.AddRange(new[] { k, k + A + 1, k + 1, k + 1, k + A + 1, k + A + 2 }); } } var m = new Mesh(); m.SetVertices(v); m.SetUVs(0, u); m.SetTriangles(f, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m; }

    // 든 달고나. 내 것은 눈앞에 비스듬히, 덕배 것은 배 앞에
    void Held_(int w, float dt) { float t = Time.time; if (w == 0) { pivot[0].localPosition = new Vector3(-.045f + .0012f * Mathf.Sin(t * 1.3f), .118f + .0016f * Mathf.Sin(t * 1.9f), 0); pivot[0].localRotation = Quaternion.Euler(0, 0, 40) * Quaternion.Euler(Mathf.Sin(t * 1.1f) * .7f, 0, Mathf.Sin(t * .9f) * .8f); } else { pivot[1].localPosition = new Vector3(-.085f, .150f + .002f * Mathf.Sin(t * 1.7f), Him); pivot[1].localRotation = Quaternion.Euler(0, 0, 34); } }
    Vector3 On(int w, Vector2 p, float y) => stage.InverseTransformPoint(pivot[w].TransformPoint(new Vector3(p.x, y, p.y)));
    protected override void Keep() { if (fp) return; Who(0); Who(1); for (int w = 0; w < 2; w++) Dot(pivot[w].position, .08f, .85f); }
    protected override void Side(float sec) => cam.To(new Vector3(.62f, .62f, .52f), new Vector3(-.22f, .20f, Him / 2), 44, sec);
    protected override void Idle() { if (man) { man.lookW = 1; man.look = W(new Vector3(.12f, 0, -.3f)) + Vector3.up * .02f * Mathf.Sin(Time.time); } }

    protected override IEnumerator Match()
    {
        Fresh(); phase = "모양"; me.Go(Sit); him.Go(Sit); shape = Random.Range(0, 4); Eye(true); son.Hide(); if (left) left.Hide(); cam.To(new Vector3(-.40f, .40f, -.04f), new Vector3(.62f, .60f, -.30f), 48, .5f, .1f); man.lookW = 1; man.look = me.Head.position; if (made) Man("또 왔냐? 오늘은 고만 떼라.", "이번엔 뭐 찍어 줄까?"); else Man("골라라. 우산은 아직 아무도 못 뗐다.", "어서 와라. 별 찍어 줄까, 하트 찍어 줄까?"); warns = mal = 0; yield return new WaitForSeconds(made ? .5f : 1.3f); talk.Hint("휠", "모양 고르기", "왼쪽 단추", "이걸로"); cam.To(new Vector3(-.27f, .36f, .01f), new Vector3(.10f, .03f, .005f), 46, .55f, .1f);
        yield return Pick(4, shape, .05f, (a, dt) => { for (int k = 0; k < 4; k++) { var p = Mold(k) + (k == a ? new Vector3(-.03f, .055f, 0) : Vector3.zero); cut[k].localPosition = Vector3.Lerp(cut[k].localPosition, p, 1 - Mathf.Exp(-14 * dt)); cut[k].localRotation = Quaternion.Slerp(cut[k].localRotation, k == a ? Quaternion.Euler(0, 0, 38) : Quaternion.identity, 1 - Mathf.Exp(-14 * dt)); } }, a => { shape = a; hud.Tag(Candy.Names[a]); Snd("ting", .2f, 1.6f + a * .1f); }); hud.Tag();
        yield return Make_(); met = true;
        phase = "준비"; talk.Hint("왼쪽 단추 꾹", "콕콕 파기", "R", "침 바르기"); hud.Big("시작!", .8f); Snd("ting", .6f); tip = c[0].line[0] * 1.15f; tip1 = c[1].line[0] * 1.15f; for (float x = 0; x < .5f; x += Time.deltaTime) { Hands(false, true, Time.deltaTime); Eyes_(); yield return null; }
        phase = "떼기"; bool armed = false; float t = 0, sp = 0, hisSp = 0; dip = 0; lookT = 3; tick = 0; int won = -2; float rest = 0; int hisAt = 0; bool hisRest = false; float hisLim = .6f;
        while (won < -1)
        {
            float dt = Time.deltaTime; t += dt; if (!Held) armed = true; bool push = armed && Held && lick <= 0; var m = Turned(Pad.Aim(dt)) * (2 * .205f * Mathf.Tan(Lens.fieldOfView * .5f * Mathf.Deg2Rad) / 1080 / .0004f) * (push ? .38f : .95f); tip += Vector2.ClampMagnitude(m, (push ? .14f : .9f) * dt);      // 꽂고 있을 때는 이쑤시개가 물려서 덜 감
            tip = Vector2.ClampMagnitude(tip, Candy.R * 1.1f); sp = Mathf.Lerp(sp, m.magnitude / Mathf.Max(.001f, dt), 1 - Mathf.Exp(-12 * dt));
            if (!c[0].broke) { int r = tip.magnitude < Candy.R ? c[0].Poke(tip, push, sp, dt) : c[0].Poke(tip, false, 0, dt); Hear(0, r, dt); }
            if (!c[1].broke && !c[1].Clean)
            {
                if (c[1].hurt > hisLim) { hisRest = true; hisLim = Random.Range(.42f, .72f) + (1 - skill1) * .30f * Random.value; } if (c[1].hurt < .10f) hisRest = false; for (int k = 0; k < Candy.N && c[1].deep[hisAt] >= .985f; k++) hisAt = (hisAt + 1) % Candy.N; var to = c[1].line[hisAt] + new Vector2(Mathf.PerlinNoise(t * 1.7f, 5) - .47f, Mathf.PerlinNoise(5, t * 1.7f) - .47f) * .0034f * (1.3f - skill1); was1 = tip1; tip1 = Vector2.MoveTowards(tip1, to, dt * (hisRest ? .004f : .010f)); hisSp = Mathf.Lerp(hisSp, (tip1 - was1).magnitude / Mathf.Max(.001f, dt), dt * 10); int q = c[1].Poke(tip1, !hisRest && t > .8f && (tip1 - to).magnitude < .004f, hisSp, dt); Hear(1, q, dt);
            }
            Peek(dt); Lick(dt); for (int w = 0; w < 2; w++) { c[w].Tick(dt); if (Time.frameCount % 2 == w) if (!c[w].broke) c[w].Draw(); } Hands(push, hisRest, dt); Eyes_(); if (c[0].hurt > .55f) cam.Shake(.008f * c[0].hurt);
            if (caught) won = 1; else if (c[0].Clean) won = 0; else if (c[1].Clean) won = 1; else if (c[0].broke) { if (c[1].broke) won = -1; else { rest += dt; if (rest > 1.4f) won = 1; } } yield return null;
        }
        last = $"{Candy.Names[shape]} 나 {c[0].Done * 100:0}%{(c[0].broke ? " 뿌러짐" : "")}, 덕배 {c[1].Done * 100:0}%{(c[1].broke ? " 뿌러짐" : "")}, {t:0}초"; talk.Hint(); phase = "보여 주기"; pin[0].gameObject.SetActive(false); show_ = true; if (c[0].Clean) { Snd("yay", .6f); man.look = me.Head.position; man.Face(2); Man("허, 그걸 뗐네. 자, 하나 더 가져가라.", "아저씨 남는 게 없다. 자, 하나 더."); for (float x = 0; x < 1.5f; x += Time.deltaTime) { Hands(false, true, Time.deltaTime); c[0].Tick(Time.deltaTime); c[1].Tick(Time.deltaTime); cam.Move(new Vector3(-.16f, .23f, 0), pivot[0].localPosition); yield return null; } }
        score[0] = won == 0 ? 1 : 0; score[1] = won == 1 ? 1 : 0; pin[1].gameObject.SetActive(false); him.reachW2 = 0; yield return Result(won, null, won >= 0 ? null : Malssi.Itda(foe, "비김", Nori_) ? Malssi.All(foe, "비김", Nori_) : new[] { "비겼네." }); skill1 = Mathf.Clamp(skill1 + (won == 0 ? .10f : -.10f), .15f, .95f); man.Face(0);
    }
    void Man(params string[] s) { var t = s[Random.Range(0, s.Length)]; talk.Tell(man.Head, t, false, true); Voice.Say(mouth1, t, .74f); }
    void Eyes_() { var eye = tip * .30f; cam.Move(On(0, new Vector2(-.012f + eye.x * .4f, eye.y), .205f), On(0, new Vector2(.002f + eye.x * .6f, eye.y), 0)); }

    // ── 아저씨가 만들기 ── 녹이고, 소다 넣어 부풀리고, 탁 엎고, 누르고, 찍고, 건네줌. 두 번째부터는 빨리, 누르고 있으면 더 빨리
    IEnumerator Make_()
    {
        phase = "만들기"; float fast = made ? 1.9f : 1, dt = 0; talk.Hint("왼쪽 단추 꾹", "빨리"); bool armed = false; float Step() { dt = Time.deltaTime * fast; if (!Held) armed = true; if (armed && Held) dt *= 3; return dt; } var sugar = new Color(2.1f, 2.6f, 4.2f); var amber = new Color(1.5f, .98f, .46f); var foam = new Color(1.75f, 1.62f, 1.35f);
        void Lump(Transform on, Vector3 at, float r, float h, Color k) { lump.gameObject.SetActive(true); if (lump.parent != on) lump.SetParent(on, false); lump.localPosition = at; lump.localRotation = Quaternion.identity; lump.localScale = new Vector3(r, h, r); lumpMat.SetColor("_BaseColor", k); } void Grip(Vector3 l, float lw, Vector3 r, float rw) { man.left = l; man.leftW = lw; man.right = r; man.rightW = rw; } Vector3 Knob() => ladle.TransformPoint(new Vector3(0, .112f, .205f));
        cam.To(new Vector3(.015f, .345f, -.36f), new Vector3(.245f, .120f, -.590f), 40, .55f / fast); for (int k = 0; k < 4; k++) if (k != shape) StartCoroutine(Glide(cut[k], Mold(k), Quaternion.identity, .3f)); StartCoroutine(Glide(cut[shape], new Vector3(.16f, .001f, -.17f), Quaternion.identity, .4f)); lumpMat.SetFloat("_Smoothness", .1f); float hiss = 0;
        for (float x = 0; x < 3.1f; x += Step())
        {
            float u = Mathf.SmoothStep(0, 1, Mathf.Clamp01((x - .5f) / 2.2f)); ladle.localPosition = Fire_ + new Vector3(.003f * Mathf.Sin(x * 5), .004f + .001f * Mathf.Sin(x * 9), .003f * Mathf.Cos(x * 5)); ladle.localRotation = Handle * Quaternion.Euler(0, 0, 2 * Mathf.Sin(x * 5)); Lump(ladle, new Vector3(0, .0012f, 0), Mathf.Lerp(.030f, .036f, u), Mathf.Lerp(.0135f, .0082f, u), u < .5f ? Color.Lerp(sugar, new Color(1.8f, 1.6f, 1.2f), u * 2) : Color.Lerp(new Color(1.8f, 1.6f, 1.2f), amber, u * 2 - 1)); lumpMat.SetFloat("_Smoothness", Mathf.Lerp(.1f, .86f, u));
            Stir(x * 8.5f, .020f, .008f); Grip(chop.TransformPoint(new Vector3(0, .165f, 0)), 1, Knob(), 1); man.look = lump.position; if ((hiss -= dt) < 0) { hiss = .28f; Snd("rustle", .10f + .10f * u, 1.7f); if (x > .3f) Snd("tok", .06f, 1.9f); } yield return null;
        }
        // 소다 한 꼬집
        Snd("soda", .4f); puffs.Spark(Fire_ + Vector3.up * .05f, Vector3.down * .05f, 5); bool wob = false;
        for (float x = 0; x < 2.0f; x += Step()) { float u = Mathf.SmoothStep(0, 1, Mathf.Clamp01((x - .15f) / 1.3f)); if (u > .1f && !wob) { wob = true; Snd("wob", .4f, 1.1f); } Lump(ladle, new Vector3(0, .0012f, 0), Mathf.Lerp(.036f, .0415f, u), Mathf.Lerp(.0082f, .031f, u) * (1 + .03f * Mathf.Sin(x * 17)), Color.Lerp(amber, foam, u)); lumpMat.SetFloat("_Smoothness", Mathf.Lerp(.86f, .30f, u)); Stir(x * 17, .020f, .012f + .012f * u); Grip(chop.TransformPoint(new Vector3(0, .165f, 0)), 1, Knob(), 1); yield return null; }
        // 쇠판에 탁
        cam.To(new Vector3(-.19f, .30f, -.20f), new Vector3(.12f, .03f, -.30f), 42, .45f / fast); StartCoroutine(Glide(chop, new Vector3(.23f, .012f, -.47f), Quaternion.Euler(0, 20, 90), .3f)); var over = Handle * Quaternion.Euler(-35, 0, 168); var eop = Plate + new Vector3(0, .050f, 0);      // 엎을 때 자루를 들어야 상을 안 뚫음
        for (float x = 0; x < .75f; x += Step()) { float u = Mathf.SmoothStep(0, 1, x / .62f), f = Mathf.SmoothStep(0, 1, (x - .34f) / .28f); ladle.localPosition = Vector3.Lerp(Fire_, eop, u) + Vector3.up * .07f * Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI); ladle.localRotation = Quaternion.Slerp(Handle, over, f); Grip(man.left, 0, Knob(), 1); man.look = W(Plate); yield return null; }
        Snd("ttak", .9f, .8f); Snd("tin", .4f, .7f); cam.Shake(.12f); Rumble(.4f, .08f); Lump(stage, Plate, .030f, .021f, foam);
        for (float x = 0; x < .5f; x += Step()) { float u = Mathf.SmoothStep(0, 1, x / .45f); ladle.localPosition = Vector3.Lerp(eop, Fire_, u) + Vector3.up * .08f * Mathf.Sin(u * Mathf.PI); ladle.localRotation = Quaternion.Slerp(over, Handle, u * 1.4f); float s = Mathf.Min(1, x / .3f); Lump(stage, Plate, .030f + .004f * s, .021f - .004f * s, foam); Grip(man.left, 0, u < .9f ? Knob() : press.TransformPoint(new Vector3(0, .062f, 0)), 1); yield return null; }
        // 누름판
        var from = press.localPosition; float now = .017f; bool hit = false; for (float x = 0; x < 1.35f; x += Step()) { float a = Mathf.SmoothStep(0, 1, x / .38f), d = Mathf.Clamp01((x - .38f) / .26f), up = Mathf.SmoothStep(0, 1, (x - .98f) / .3f); if (d > 0 && !hit) { hit = true; Snd("press", .8f, .75f); } now = Mathf.Lerp(.017f, Candy.Thick, d * (2 - d)); press.localPosition = Vector3.Lerp(Vector3.Lerp(from, Plate + Vector3.up * .05f, a) + Vector3.up * .05f * Mathf.Sin(a * Mathf.PI), Plate + Vector3.up * now, d) + Vector3.up * .07f * up; Lump(stage, Plate, Mathf.Lerp(.034f, Candy.R * 1.01f, d * (2 - d)), now, Color.Lerp(foam, Color.white, d)); Grip(man.left, 0, press.TransformPoint(new Vector3(0, .062f, 0)), 1); if (d > .9f && up <= 0) cam.Shake(.010f); yield return null; }
        StartCoroutine(Glide(press, new Vector3(.26f, .001f, -.36f), Quaternion.identity, .3f)); lump.gameObject.SetActive(false); pivot[0].localPosition = Plate; pivot[0].localRotation = Quaternion.identity; c[0] = new Candy(pivot[0], shape, candyMat, inkMat, Random.Range(1, 9999)); c[0].Mark(false);
        // 모양틀
        var q = cut[shape]; from = q.localPosition; var r0 = q.localRotation; hit = false; for (float x = 0; x < 1.15f; x += Step()) { float a = Mathf.SmoothStep(0, 1, x / .36f), d = Mathf.Clamp01((x - .40f) / .14f), up = Mathf.SmoothStep(0, 1, (x - .80f) / .3f); q.localPosition = Vector3.Lerp(from, Plate + Vector3.up * (.045f), a) + Vector3.up * .03f * Mathf.Sin(a * Mathf.PI) + Vector3.down * (.045f - .0022f) * d + Vector3.up * .06f * up; q.localRotation = Quaternion.Slerp(r0, Quaternion.identity, a); if (d >= 1 && !hit) { hit = true; Snd("clack", .8f, .8f); cam.Shake(.08f); Rumble(.5f, .07f); c[0].Mark(true); } Grip(man.left, 0, q.position + Vector3.up * .020f, 1); yield return null; }
        StartCoroutine(Glide(q, Mold(shape), Quaternion.identity, .35f)); Snd("ting", .3f, 1.3f);
        // 건네줌
        man.Face(2); man.look = me.Head.position; Man("자, 뜨겁다. 불어 가면서 해라.", "자, 아직 입에 넣지 마라. 덴다."); Vector3 a0 = Plate; c[1] = new Candy(pivot[1], shape, candyMat, inkMat, Random.Range(1, 9999)); c[1].Draw(); var held = new Vector3(-.045f, .118f, 0); var rot = Quaternion.Euler(0, 0, 40);
        for (float x = 0; x < 1.5f; x += Step() * .8f) { float u = Mathf.SmoothStep(0, 1, (x - .55f) / .8f); pivot[0].localPosition = Vector3.Lerp(a0, held, u) + Vector3.up * .06f * Mathf.Sin(u * Mathf.PI); pivot[0].localRotation = Quaternion.Slerp(Quaternion.identity, rot, u); Grip(man.left, 0, W(pivot[0].localPosition + new Vector3(.046f, .004f, -.012f)), u < .8f ? 1 : 0); Held_(1, 0); float v = Mathf.Sin(Mathf.Clamp01(x / 1.4f) * Mathf.PI); cam.Move(Vector3.Lerp(new Vector3(-.19f, .30f, -.20f), new Vector3(-.19f, .27f, 0), u) + new Vector3(-.10f, .06f, 0) * v, Vector3.Lerp(Vector3.Lerp(new Vector3(.12f, .03f, -.30f), held, u), new Vector3(.62f, .52f, -.28f), v * .8f)); if (u > .55f) Grab(1); yield return null; }
        Grip(man.left, 0, man.right, 0); man.Face(0); made = true; foreach (var p in pin) p.gameObject.SetActive(true); tip = c[0].line[0] * 1.15f; Snd("fold", .3f, .9f); talk.Hint();
    }
    void Stir(float a, float r, float y) { var at = ladle.localPosition + new Vector3(Mathf.Cos(a) * r, y - .006f, Mathf.Sin(a) * r); chop.localPosition = at; chop.localRotation = Quaternion.FromToRotation(Vector3.up, new Vector3(.52f, 1, .30f + .10f * Mathf.Sin(a)).normalized); }
    IEnumerator Glide(Transform o, Vector3 to, Quaternion q, float sec) { var a = o.localPosition; var b = o.localRotation; for (float x = 0; x < sec; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / sec); o.localPosition = Vector3.Lerp(a, to, u) + Vector3.up * .03f * Mathf.Sin(u * Mathf.PI); o.localRotation = Quaternion.Slerp(b, q, u); yield return null; } o.localPosition = to; o.localRotation = q; }

    void Hear(int w, int r, float dt)
    {
        float v = w == 0 ? 1 : .35f; if (r == 1 && (tick -= dt) < 0) { tick = Random.Range(.09f, .12f); Snd("click", .18f * v, Random.Range(1.7f, 2.3f)); if (w == 0) c[0].Crumb(tip); }
        if (r == 2) { Snd("geum", .5f * v); if (w == 0) { cam.Punch(.2f); Rumble(.3f, .06f); } } if (r == 3) { Snd("kkae", .9f * v); if (w == 0) { cam.Shake(.3f); Rumble(.8f, .2f); int k = Random.value < .4f ? 0 : 1; Malhae(k, k == 0 ? "뿌러짐" : "남뿌러짐", true); } else { int k = Random.value < .3f ? 0 : 1; Malhae(k, k == 1 ? "뿌러짐" : "남뿌러짐", true); him.Face(4); } }
    }
    // 덕배가 가끔 내 쪽을 봄. 볼 때 침 바르면 걸림
    void Peek(float dt) { if ((lookT -= dt) < 0) { eyes = !eyes && !c[1].broke || c[1].broke; lookT = eyes ? Random.Range(.9f, 1.7f) : Random.Range(2.5f, 5f); if (eyes) { Snd("creak", .15f, 1.6f); if (mal < 2 && !c[0].broke && !c[1].broke && Random.value < .5f) { float d = c[1].Done - c[0].Done; var when = d > .08f && c[1].Done > .5f ? "앞섬" : d < -.08f ? "처짐" : c[1].Done > .15f ? "나란히" : null; if (when != null && Malhae(1, when)) mal++; } } } look = Mathf.MoveTowards(look, eyes ? 1 : 0, dt * 5); him.See(Vector3.Lerp(pivot[1].position, me.Head.position, look), 1); }
    void Lick(float dt)
    {
        if (lick > 0) { lick -= dt; if (eyes && look > .7f && lick < .7f) { warns++; lick = 0; Snd("aww", .4f); if (warns > 1) { caught = true; Malhae(1, "또침", true); } else { Malhae(1, "침봄", true); c[0].wet = 0; } } else if (lick <= 0) { c[0].wet = 7; Snd("dip", .5f, 1.3f); Malhae(0, "안들킴", true); } }
        else if (Pad.Sneak && c[0].wet <= 0 && !c[0].broke) lick = 1.0f;
    }

    // ── 손 ── 왼손은 달고나를 받쳐 들고 엄지로 가장자리를 누름. 오른손은 이쑤시개를 엄지, 검지, 중지로 쥠. 손가락 끝은 Touch로 딱 맞춤
    static readonly Son.Pose Carry = new Son.Pose { i = new Vector3(24, 26, 14), m = new Vector3(26, 28, 16), r = new Vector3(30, 32, 18), p = new Vector3(38, 40, 22), t1 = new Vector3(10, 16, 14), t2 = new Vector3(14, -8, -10), t3 = new Vector3(0, -6, -10) }, Pen = new Son.Pose { i = new Vector3(44, 44, 22), m = new Vector3(52, 52, 28), r = new Vector3(64, 66, 36), p = new Vector3(68, 70, 38), t1 = new Vector3(14, 26, 20), t2 = new Vector3(16, -10, -16), t3 = new Vector3(0, -8, -16) };
    void Grab(float up)
    {
        if (!left) return; var p = pivot[0]; Vector3 P_(float x, float y, float z) => p.TransformPoint(new Vector3(x, y, z)); left.Palm(P_(-.012f, -.030f, .050f), p.TransformDirection(new Vector3(.30f, .10f, -.95f)), p.TransformDirection(new Vector3(-.10f, -.97f, .12f)), Carry);
        left.Touch(0, P_(.012f, -.0085f, .012f)); left.Touch(1, P_(-.003f, -.0085f, .006f)); left.Touch(2, P_(-.017f, -.0085f, .010f)); left.Touch(3, P_(-.028f, -.0085f, .021f)); var th = c[0] == null ? new Vector2(.012f, .034f) : c[0].Safe(new Vector2(.012f, .034f)); left.Touch(4, P_(th.x, Candy.Thick + .0005f, th.y));
    }
    void Hands(bool push, bool hisRest, float dt)
    {
        Held_(0, dt); Held_(1, dt); Grab(1); peck = push ? peck + dt * 9.5f : 0; float hit = push ? .5f + .5f * Mathf.Cos(peck * 2 * Mathf.PI) : 0; dip = Mathf.MoveTowards(dip, push ? 1 : 0, dt * 14); var shake = (Vector3)Random.insideUnitCircle * (.0003f * c[0].hurt); float y = Mathf.Lerp(.009f, Candy.Thick - .0014f + .0045f * (1 - hit), dip); lift = Mathf.MoveTowards(lift, lick > 0 ? 1 : 0, dt * 5);
        var ax = new Vector3(-.46f, .74f, -.50f).normalized; var at = pivot[0].TransformPoint(new Vector3(tip.x, y, tip.y) + shake) + (Vector3.up * .07f + stage.TransformDirection(Vector3.left) * .06f) * lift; var dir = pivot[0].TransformDirection(ax); pin[0].position = at; pin[0].rotation = Quaternion.FromToRotation(Vector3.up, dir);
        var hold = at + dir * .044f; var fore = pivot[0].TransformDirection(new Vector3(.56f, -.40f, .72f)).normalized; var back = Vector3.ProjectOnPlane(pivot[0].TransformDirection(new Vector3(-.10f, .95f, -.35f)), fore).normalized; float B = Big; if (show_) { son.Hide(); goto his; } son.Palm(hold - fore * .052f * B + back * .030f * B, fore, back, Pen); var side = Vector3.Cross(dir, fore).normalized; son.Touch(0, hold + dir * .004f + fore * .0016f - side * .0010f); son.Touch(4, hold - fore * .0016f); son.Touch(1, hold - dir * .008f + fore * .0022f - side * .0024f);
        his: var a = pivot[1].TransformPoint(new Vector3(tip1.x, (hisRest ? .010f : Candy.Thick - .001f + .003f * Mathf.Abs(Mathf.Sin(Time.time * 26))), tip1.y)); var d1 = pivot[1].TransformDirection(new Vector3(-.2f, .9f, -.4f).normalized); pin[1].position = a; pin[1].rotation = Quaternion.FromToRotation(Vector3.up, d1); him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 5); him.reach = a + d1 * .048f; him.reachW2 = Mathf.MoveTowards(him.reachW2, 1, dt * 5); him.reach2 = pivot[1].TransformPoint(new Vector3(-.006f, -.012f, .046f));
    }
    bool show_; void Fresh() { show_ = false; for (int w = 0; w < 2; w++) { c[w]?.Gone(); c[w] = null; } dip = lick = look = 0; lift = 0; eyes = caught = false; Tidy_(); foreach (var p in pin) p.gameObject.SetActive(false); }
    protected override void Wipe() { StopAllCoroutines(); Fresh(); hud.Tag(); him.reachW = him.reachW2 = 0; if (man) man.Face(0); }

    int at_; bool rest_; float lim_ = .6f, pt = 99; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        if (phase == "모양") { if (t > .5f && t < .53f) wheel = 120; press = t > 1.6f && Mathf.Repeat(t, .4f) < .1f; pt = 99; return; } if (phase != "떼기" || c[0] == null || c[0].broke) return; if (t < pt) { at_ = 0; rest_ = false; } pt = t; if (c[0].hurt > lim_ && skill > 0) { rest_ = true; lim_ = Mathf.Lerp(.98f, .62f, Mathf.Clamp01(skill + Bell() * .25f)); } if (c[0].hurt < .10f) rest_ = false;
        for (int k = 0; k < Candy.N && c[0].deep[at_] >= .985f; k++) at_ = (at_ + 1) % Candy.N; float w = Mathf.Lerp(.0050f, .0006f, skill); var to = c[0].line[at_] + new Vector2(Mathf.PerlinNoise(t * 2, 1) - .47f, Mathf.PerlinNoise(1, t * 2) - .47f) * w - tip; press = !rest_ && to.magnitude < .004f; mv = Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / (.0004f * .16f) * .25f, .011f / 60 / (.0004f * .16f) * Mathf.Lerp(1.5f, 1, skill)) * (Time.deltaTime * 60);
    }
}
