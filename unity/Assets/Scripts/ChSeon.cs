using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// ── 선생님 컴퓨터 ── 쉬는 시간에 몰래 하는 막대맨 결투(Orak/PanMak.cs). 복도 발소리랑 유리에 비친 그림자를 보고 Space로 타자 연습 창을 띄움
// 숨기고 있으면 안 들키지만 쉬는 시간이 줄어듦. 선생님이 들여다볼 땐 아무 글쇠나 두드려야 함. 들키면 칠판 앞에서 손 들고 벌서기
[DefaultExecutionOrder(60)]
public class Seonsaeng : Gige
{
    protected override bool Wide => true;
    const float Break = 105; static readonly Vector2 F = new Vector2(-.438f, -.899f), R_ = new Vector2(.899f, -.438f), Mo = new Vector2(2.12f, 3.01f); const float Top = .762f, DoorX = 4.30f, DoorY = 3.05f; static Vector3 B(Vector2 p, float z) => V(p.x, p.y, z); static Vector2 K => Mo + F * .335f; static Vector2 Ma => K + R_ * .285f; static Vector2 Se => K + F * .43f;
    Transform moni, keys, mouse, chair, door, hall; Renderer face; Texture2D tex; Light glow; AudioSource ps, foot, slide; AudioLowPassFilter muf; Ajeossi sam; PanMak g; string say; float late, keyT, open, look, lookT, idle, bored, sus; int hand; Vector2 nudge; bool caught, watch, seenOnce; Vector3 kp, kr; Pose shot;
    class Walk { public int kind; public float y, v, h, ph, wait = -1, x; public bool peek, gone; public int dir; } readonly List<Walk> walk = new List<Walk>(); float next; int came; static readonly Vector4[] at = new Vector4[4], by = new Vector4[4];
    static readonly float[] Mark_ = { 3500, 7500, 11500 };

    static AudioClip Slip => Sfx.New("슬리퍼 끄는 소리", .30f, (x, r) => { float n = Rnd(r); lo += (n - lo) * .10f; float a = Mathf.Exp(-x * 60) * .9f, q = x - .075f; return Sin(92 - 60 * x, x) * a * .5f + lo * a * 1.4f + (q > 0 ? n * .30f * Mathf.Exp(-q * 55) + lo * .5f * Mathf.Exp(-q * 16) : 0); }); static float lo;
    static AudioClip Patter => Sfx.New("애들 뛰는 발", .14f, (x, r) => { float n = Rnd(r); lo += (n - lo) * .16f; return (Sin(150 - 300 * x, x) * .5f + lo * .9f) * Mathf.Exp(-x * 42); }); static AudioClip Heel => Sfx.New("구두 소리", .12f, (x, r) => (Sin(820, x) * .30f + Sin(1430, x) * .14f + Rnd(r) * .30f * Mathf.Exp(-x * 260)) * Mathf.Exp(-x * 55));
    static AudioClip Clack => Sfx.New("자판 딸깍", .07f, (x, r) => Rnd(r) * (.34f * Mathf.Exp(-x * 260) + (x > .028f ? .16f * Mathf.Exp(-(x - .028f) * 220) : 0)) + Sin(310, x) * .10f * Mathf.Exp(-x * 90)); static AudioClip Dreu => Sfx.New("교실 문 드르륵", .55f, (x, r) => { float n = Rnd(r); lo += (n - lo) * .20f; float k = Mathf.Abs(Sin(17 + 9 * x, x)); return (lo * (.5f + .9f * k * k) + Sin(64, x) * .16f * k) * Mathf.Clamp01(x * 20) * Mathf.Clamp01((.50f - x) * 9) + (x > .47f ? Sin(120, x - .47f) * .6f * Mathf.Exp(-(x - .47f) * 60) : 0); });
    static AudioClip Bell => Sfx.New("쉬는 시간 종", 4.4f, (x, r) => { float s = 0; var n = new[] { 0f, -4, -2, -9 }; for (int i = 0; i < 8; i++) { float q = x - i * .52f; if (q < 0) continue; float hz = 659.3f * Mathf.Pow(2, (i < 4 ? n[i] : n[new[] { 3, 1, 2, 0 }[i - 4]]) / 12f); s += (Sin(hz, q) * .16f + Sin(hz * 2, q) * .05f + Sin(hz * 3.01f, q) * .02f) * Mathf.Exp(-q * 1.9f) * Mathf.Clamp01(q * 120); } return s; });

    void Start()
    {
        // 책상 위를 치우고 컴퓨터를 놓음
        var p0 = GameObject.Find("gyo_prop"); var mf = p0 ? p0.GetComponentInChildren<MeshFilter>() : null; if (mf) { var o = Stuff.Carve(mf, c => { float x = -c.x, y = -c.z; return c.y > .7625f && x > 1.70f && x < 2.78f && y > 2.44f && y < 3.26f && !(x < 1.96f && y > 2.88f); }); if (o != null && o[0]) o[0].gameObject.SetActive(false); }
        Transform Put(string n, Vector2 p, float z, float yaw = 0) { var q = Chu(n, transform); q.SetPositionAndRotation(B(p, z), Quaternion.LookRotation(B(F, 0)) * Quaternion.Euler(0, yaw, 0)); return q; } moni = Put("seonm", Mo, Top); keys = Put("seonk", K, Top); mouse = Put("seonj", Ma, Top + .005f); Put("seonp", Ma, Top + .0005f); var bd = Chu("seonb", transform); bd.SetPositionAndRotation(V(2.36f, 2.93f, 0), Quaternion.LookRotation(V(0, -1)) * Quaternion.Euler(0, -4, 0)); chair = Put("seonc", Se, 0, 14); kp = chair.position; kr = chair.eulerAngles; Wall(B(Se, .24f), new Vector3(.40f, .48f, .40f), chair.eulerAngles.y);
        Pan.Sheet(Stuff.One.pan, Stuff.One.panRects.text); tex = new Texture2D(Pan.W, Pan.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; var m = new Material(Stuff.One.star); m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", new Color(.98f, 1, 1)); face = Quad(m, V(0, -.1905f, .238f), .284f, .213f, moni, Id).GetComponent<Renderer>(); face.enabled = false;
        glow = new GameObject("모니터 빛").AddComponent<Light>(); glow.transform.position = B(Mo + F * .42f, Top + .30f); glow.type = LightType.Point; glow.range = 1.3f; glow.intensity = 0; glow.color = new Color(.80f, .90f, 1); glow.shadows = LightShadows.None; AudioSource Src(Vector3 p, float far) { var a = new GameObject("소리").AddComponent<AudioSource>(); a.transform.SetParent(transform); a.transform.position = p; a.playOnAwake = false; a.spatialBlend = 1; a.minDistance = .8f; a.maxDistance = far; a.rolloffMode = AudioRolloffMode.Linear; return a; } ps = Src(moni.position, 7); foot = Src(V(DoorX + .6f, 0, .1f), 9); muf = foot.gameObject.AddComponent<AudioLowPassFilter>(); muf.cutoffFrequency = 1200; slide = Src(V(DoorX, DoorY + .4f, 1), 12);
        // 앞문. 뒤쪽 짝만 떼어 열리게. 유리마다 그림자 비치는 막
        var g0 = GameObject.Find("gyo"); mf = g0 ? g0.GetComponentInChildren<MeshFilter>() : null; if (mf) { var o = Stuff.Carve(mf, c => { float x = -c.x - DoorX, y = -c.z - DoorY; return x > .074f && x < .128f && y > -.016f && y < .815f && c.y < 2.062f && c.y > .015f; }); if (o != null) door = o[0]; } var gm = new Material(Shader.Find("Makcha/Geurimja"));
        void Glass(float x, float y, float z, float w, float h, Transform up) { var q = Quad(gm, Vector3.zero, w, h, transform, Id); q.SetPositionAndRotation(V(x, y, z), Quaternion.Euler(0, 90, 0)); if (up) q.SetParent(up, true); } Glass(DoorX + .0285f, DoorY - .40f, 1.48f, .60f, .80f, null); Glass(DoorX + .0785f, DoorY + .40f, 1.48f, .60f, .80f, door); foreach (int s in new[] { -1, 1 }) Glass(DoorX + .072f, s * 1.08f, 1.95f, 1.86f, .72f, null); for (int i = 0; i < 4; i++) at[i] = by[i] = Vector4.zero; Shade_();
        // 문 너머 복도. 열릴 때만 보임
        hall = new GameObject("복도").transform; hall.SetParent(transform, false); hall.position = Vector3.zero; hall.rotation = Id; void Bx(float x, float y, float z, float w, float d, float h, Color32 c, float sm = .2f) => Box(V(x + DoorX - 3.7f, y, z), new Vector3(w, h, d), c, hall, Id, sm); Bx(5.05f, 3, -.03f, 2.2f, 7, .06f, new Color32(150, 104, 66, 255), .55f); Bx(5.05f, 3, 3.02f, 2.2f, 7, .06f, new Color32(214, 212, 202, 255)); Bx(6.16f, 3, .52f, .10f, 7, 1.04f, new Color32(148, 184, 160, 255)); Bx(6.16f, 3, 2.5f, .10f, 7, 1.1f, new Color32(228, 222, 206, 255)); for (int i = 0; i < 6; i++) Bx(6.14f, .4f + i * 1.05f, 1.5f, .08f, .10f, .95f, new Color32(172, 124, 74, 255)); var sky = new Material(Stuff.One.star); sky.SetTexture("_BaseMap", Texture2D.whiteTexture); sky.SetColor("_BaseColor", new Color(.94f, .97f, 1)); var w_ = Quad(sky, Vector3.zero, 7, .96f, hall, Id); w_.SetPositionAndRotation(V(DoorX + 2.47f, 3, 1.5f), Quaternion.Euler(0, 90, 0)); hall.gameObject.SetActive(false);
        sam = FindAnyObjectByType<Ajeossi>(FindObjectsInactive.Include); if (sam) sam.gameObject.SetActive(false); g = new PanMak(1); g.school = true;
    }

    // ── 복도 ── 0 담임(슬리퍼), 1 애들(뛰어감), 2 옆 반 선생님(구두. 안 들여다봄)
    void Come(int kind, bool peek, bool near = false) { var w = new Walk { kind = kind, peek = peek, h = kind == 1 ? R(1.22f, 1.38f) : kind == 0 ? 1.70f : 1.62f, x = R(.45f, .75f), ph = R(0, 1) }; w.dir = near ? -1 : 1; w.y = near ? 7.4f : -5.2f; w.v = kind == 1 ? R(2.6f, 3.3f) : kind == 0 ? R(.92f, 1.18f) : R(1.15f, 1.35f); walk.Add(w); }
    void Hall()
    {
        float e = 1 - g.bell / Break; if (!watch && walk.Count == 0 && (next -= dt) < 0) { next = Mathf.Lerp(5.5f, 2.6f, e) + R(0, 4.5f); float q = Random.value; if (came == 0) { Come(1, false); if (Random.value < .5f) Come(1, false); } else if (came == 1 || q < .52f) Come(0, true, came > 2 && Random.value < .35f); else if (q < .66f) Come(0, false); else if (q < .84f) Come(1, false, Random.value < .4f); else Come(2, false); came++; if (came > 2 && Random.value < .14f && next > 4) { fake = 1.6f; } }
        for (int i = walk.Count - 1; i >= 0; i--)
        {
            var w = walk[i]; float door_ = DoorY + .42f; if (w.wait < 0) { float o = w.y; w.y += w.v * w.dir * dt; float n = w.ph; w.ph += w.v * dt / (w.kind == 1 ? .62f : .56f); if ((int)n != (int)w.ph) Foot_(w); if (w.peek && (o - door_) * (w.y - door_) <= 0) { w.wait = 0; w.peek = false; } }
            else if (w.kind == 0) { w.wait += dt; if (w.wait > .42f && !watch && w.wait < 9) { watch = true; lookT = R(1.7f, 2.9f) + (came > 4 ? .6f : 0); look = 0; idle = sus = 0; StartCoroutine(Door(w)); w.wait = 9; } } if (w.y > 7.6f || w.y < -5.4f) walk.RemoveAt(i);
        }
        Shade_();
    }
    float fake = -1; void Foot_(Walk w) { foot.transform.position = V(DoorX + w.x, w.y, .1f); float near = Mathf.Clamp01(1 - Mathf.Abs(w.y - DoorY) / 7); muf.cutoffFrequency = Mathf.Lerp(650, open > .1f ? 6000 : 2100, near); Sfx.Play(foot, w.kind == 0 ? Slip : w.kind == 1 ? Patter : Heel, (w.kind == 1 ? .8f : 1.2f), R(.94f, 1.06f)); }
    void Shade_()
    {
        for (int i = 0; i < 4; i++) { at[i] = Vector4.zero; if (i >= walk.Count) continue; var w = walk[i]; if (w.y > 6 || w.y < -4) continue; float near = w.wait >= 0 ? .16f : w.x; at[i] = new Vector4(-w.y, w.h, .020f + near * .075f, Mathf.Lerp(.86f, .55f, near)); by[i] = new Vector4(w.wait >= 0 ? 0 : -Mathf.Abs(Mathf.Sin(w.ph * Mathf.PI)) * .030f, w.wait >= 0 ? .2f : -w.dir * .15f, w.kind == 1 ? .10f : .135f, 0); }
        Shader.SetGlobalVectorArray("_GeuAt", at); Shader.SetGlobalVectorArray("_GeuBy", by);
    }
    // 문을 열고 들여다봄. 그동안 타자 창이 떠 있고 손이 움직여야 넘어감
    IEnumerator Door(Walk w)
    {
        hall.gameObject.SetActive(true); Sfx.Play(slide, Dreu, 1, R(.95f, 1.05f)); if (sam) { sam.gameObject.SetActive(true); sam.Face(0); } float y1 = DoorY + .60f; void Sam(float k) { if (!sam) return; var p = V(DoorX + Mathf.Lerp(.62f, .30f, k), y1, .44f); var to = V(Se.x, Se.y) - p; to.y = 0; sam.transform.SetPositionAndRotation(p, Quaternion.LookRotation(to) * Quaternion.Euler(0, 10 * (1 - k), 0)); sam.look = B(Se, 1.0f); sam.lookW = 1; } Sam(0);
        yield return Over(.42f, u => { open = Ease(u); Panel(); Sam(open * .7f); }); w.y = 20; float s = 0; while (s < lookT && !caught) { yield return null; s += dt; Sam(Mathf.Min(1, .7f + s)); look = s; if (!g.hide) { sus += dt * 3.4f; } else if (idle > .75f) sus += dt * 1.1f; else sus = Mathf.Max(0, sus - dt * .5f); if (sam) sam.Face(sus > .25f ? 2 : 0); if (sus > .22f && bored <= 0) { bored = 3; Voice_(g.hide ? new[] { "타자 연습 하는 거 맞니?", "몇 타 나오니?" } : new[] { "거기 뭐 하니?" }); } if (sus > (g.hide ? 1.15f : 1)) caught = true; }
        if (caught) yield break; if (came > 1 && Random.value < .6f) Voice_("그래, 열심히 해라.", "밥은 먹었니?", "선생님 거 막 만지지 마라.", "선생님 금방 온다."); yield return W(.5f); Sfx.Play(slide, Dreu, .9f, .96f); yield return Over(.42f, u => { open = 1 - Ease(u); Panel(); Sam(open * .7f); }); open = 0; Panel(); if (sam) sam.gameObject.SetActive(false); hall.gameObject.SetActive(false); w.y = DoorY + .42f; w.wait = -1; w.dir = Random.value < .5f ? 1 : -1; watch = false; if (!g.hide || Random.value < .5f) { } if (!seenOnce) { seenOnce = true; Say("휴.", "나 방금 숨 안 쉬었다."); }
    }
    void Voice_(params string[] s) { if (sam) t.talk.Tell(sam.Head, s[Random.Range(0, s.Length)], false, true); }
    Vector3? dp; void Panel() { if (!door) return; dp ??= door.position; door.position = dp.Value + V(0, -.70f * open); }

    // ── 앉아서 하기 ──
    void Hands(float w, Pan.In i)
    {
        var l = b.grip[1]; var r = b.grip[0]; l.w = r.w = w; l.spread = r.spread = 1; l.ext = .085f; keyT = Mathf.MoveTowards(keyT, 0, dt * 9); float tap = keyT * keyT; Vector3 KeyAt(float x, float y, float up) => B(K + R_ * x - F * y, Top + .036f + up);
        if (g.hide) { l.at = KeyAt(-.115f + .02f * Mathf.Sin(hand * 2.1f), .005f + .012f * Mathf.Sin(hand * 1.3f), .012f * (hand % 2 == 0 ? 1 - tap : 1)); r.ext = .085f; r.at = KeyAt(.045f + .02f * Mathf.Sin(hand * 1.7f), .005f + .012f * Mathf.Sin(hand * 2.9f), .012f * (hand % 2 == 1 ? 1 - tap : 1)); mouse.position = Vector3.Lerp(mouse.position, B(Ma, Top + .005f), .2f); return; }
        nudge = Vector2.Lerp(nudge, Vector2.ClampMagnitude(nudge * .985f + i.d * .0016f, .035f), .8f); var m = B(Ma + R_ * nudge.x + F * nudge.y, Top + .005f); mouse.position = m; r.ext = .075f; r.at = m + Vector3.up * (.036f - .005f * (i.a ? 1 : 0)); l.at = KeyAt(-.150f + i.move.x * .018f, .010f + i.move.y * .012f, .006f * (1 - i.move.sqrMagnitude));
    }
    bool Any() { if (Left) return true; var k = Pad.Kb; if (k == null || Pad.mute || !k.anyKey.wasPressedThisFrame) return false; return !k.spaceKey.wasPressedThisFrame && !k.escapeKey.wasPressedThisFrame; }
    int bon; void Flip() { g.hide = !g.hide; Snd(Clack, .9f, .8f); hand = 0; keyT = 1; idle = 0; t.talk.Hint(g.hide ? new[] { "아무 글쇠", "타자 치는 척", "Space", "게임 하기", "Esc", "그만" } : bon++ == 0 ? new[] { "W A S D", "움직이기", "마우스", "주먹", "Space", "숨기기" } : new[] { "마우스", "주먹", "왼쪽 단추", "발차기", "Space", "숨기기" }); }
    void Show() { if ((late -= dt) > 0) return; late = 1 / 50f; g.Draw(); tex.SetPixels32(g.px); tex.Apply(false); }

    protected override IEnumerator Do()
    {
        t.cam.near = .8f; caught = watch = seenOnce = false; walk.Clear(); came = 0; next = 5; fake = -1; bored = 0; var from = T.position; var seat = B(Se, 0); seat.y = from.y; float yaw = Yaw_(B(-F, 0)); b.seat = .455f + .075f; Snd("creak", .2f, 1.2f); shot = new Pose(); var e = B(Mo + F * .56f - R_ * .07f, 1.150f); var to = e + (V(.809f, .588f) * Mathf.Cos(.16f) + Vector3.down * Mathf.Sin(.16f));
        yield return Over(.42f, u => { T.position = Vector3.Lerp(from, seat, Ease(u)); T.rotation = Quaternion.Slerp(T.rotation, Quaternion.Euler(0, yaw, 0), u); b.sit = Ease(Mathf.Clamp01(u * 1.25f)); b.hop = .05f * Mathf.Sin(u * Mathf.PI); }); b.hop = 0; Eye(e, to, 58); t.cam.Cut(); g = new PanMak(Random.Range(0, 9999)); g.school = true; g.Hard = hard; g.bip = (a, c, d, v) => Sfx.Bip(ps, a, c, d, v * .55f); g.feel = q => say = q;
        yield return Over(.3f, u => Hands(Ease(u), default)); Snd("tagak", .5f, 1.2f); face.enabled = true; glow.intensity = .07f; g.Play(); g.bell = Break; say = null; Say("선생님 교무실 갔지?", "빨리 한 판만.", "종 치기 전에 깨야지."); Goal("막대맨", "점", Mark_); bon = 0; g.hide = true; Flip(); float tm = 0, jolt = 0, talk = 4, ot = 0; var pal = GameObject.Find("deok"); var dk = pal ? pal.GetComponentInParent<FolkAnim>() ?? pal.GetComponentInChildren<FolkAnim>() : null; bool quit = false, rang = false; float bot = 0;
        while (!caught)
        {
            yield return null; tm += dt; talk -= dt; bored -= dt; idle += dt; var i = new Pan.In(); if (Robot) i = g.Robot(); else { float k = Pan.H / (Screen.height * .50f); var ms = Pad.Ms; var d = ms == null ? Vector2.zero : ms.delta.ReadValue(); if (Gp != null) d += Gp.rightStick.ReadValue() * 900 * dt; i.d = new Vector2(d.x, -d.y) * k * Pad.look; i.move = Pad.Move; i.ad = Left; i.a = LeftOn; } Hall();
            // 시험 손: 담임이 문 가까이 오면 숨김. 솜씨가 낮으면 늦음
            if (Robot) { bool near = watch || walk.Exists(w => w.kind != 1 && Mathf.Abs(w.y - DoorY) < 1.2f + 1.6f * Skill); if (Skill > .25f && near != g.hide) Flip(); if (g.hide && (bot -= dt) < 0) { bot = R(.10f, .22f); Tap(); } } else { if (Space) Flip(); else if (g.hide && Any()) Tap(); }
            if (fake > 0 && (fake -= dt) <= 0 && dk && !watch) { Tell(dk, "야, 온다!", "떴다!"); ot = 2.4f; } if (ot > 0 && (ot -= dt) <= 0 && dk && !watch) Tell(dk, "뻥인데. 쫄았냐?", "야, 너 얼굴 하얘졌다.");
            bool play = g.mode == Pan.Mode.Play; g.Step(dt, i); Hands(1, i); Show(); if (say != null) { if (say == "아야") { jolt = 1; me.Kick(12, 60); } else if (say == "좋음" && talk < 0) { Say("히히.", "어딜 도망가."); talk = 9; } else if (say == "종") rang = true; say = null; } jolt = Mathf.MoveTowards(jolt, 0, dt * 4); b.hop = Mathf.Sin(jolt * Mathf.PI) * .02f; b.lean = 8 + (watch ? 5 : 0);
            if (g.mode == Pan.Mode.Over) { if (play) { ot = 0; tm = 0; hard = g.Hard; if (rang) Sfx.Play(slide, Bell, .8f); if (g.won) Say("끝판 깼다!", "왕주먹 별것도 아니네."); else if (rang) Say("아, 거의 다 깼는데.", "종 왜 이렇게 빨리 쳐."); else Say("아, 발차기 눌렀는데.", "이거 자판이 이상해."); if (g.won || rang) t.talk.Hint("E", "일어나기"); else t.talk.Hint("E", "한 판 더", "Esc", "그만"); } if (!watch && (g.won || rang) && (tm > 2.4f || tm > .6f && Pad.Use)) break; if (!g.won && !rang && tm > .5f && (Pad.Use || Robot && tm > 1.2f)) { float bl = g.bell; g.Play(); g.bell = bl; g.hide = true; Flip(); } }
            if (Pad.Back && !watch || Robot && tm > 80) { quit = true; break; }
        }
        int sc = g.score; g.bip = (a, c, d, v) => { }; if (caught) { yield return Got(); yield break; } walk.Clear(); Shade_(); Snd("tagak", .5f, .9f); face.enabled = false; glow.intensity = 0; if (!quit) Beat("막대맨", sc, false, "점", Mark_); t.cam.shooting = t.talk.low = false; b.hop = 0; yield return Over(.25f, u => { b.grip[0].w = b.grip[1].w = 1 - Ease(u); }); yield return Up_(seat, from);
    }
    static float hard = .2f; void Tap() { g.Type(); idle = 0; hand++; keyT = 1; Snd(Clack, .42f, R(.9f, 1.15f)); }
    IEnumerator Up_(Vector3 seat, Vector3 to) { yield return Over(.4f, u => { T.position = Vector3.Lerp(seat, to, Ease(u)); b.sit = 1 - Ease(u); b.lean = 8 * (1 - u); }); }

    // 들킴. 선생님이 다 들어오고, 칠판 앞에서 무릎 꿇고 손 들기
    static readonly Acting.Pose Beol = new Acting.Pose().Hip(0, -.315f, -.05f, 2).Back(-2, 0, 0, -3, 0, 0).Head(12).Hand(.25f, 1.10f, .06f, -.25f, 1.10f, .06f).Elbow(.2f, .2f, .1f, .1f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78), Drup = new Acting.Pose().Hip(0, -.325f, -.05f, 8).Back(6, 0, 4, 6, 0, 4).Head(20, 0, 8).Hand(.27f, .76f, .10f, -.29f, .72f, .12f).Elbow(1.1f, 1.1f, .5f, .5f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78);
    IEnumerator Got()
    {
        t.talk.Hint(); me.Kick(1, 1.2f); Snd("teok", .6f, 1.4f); if (sam) sam.Face(3); Voice_("누가 선생님 컴퓨터 만지래?", "이 녀석이. 이리 나와.", "그게 타자 연습이니?"); b.hop = .05f; yield return Over(.25f, u => b.hop = .05f * (1 - u)); var h = B(Mo + F * .45f - R_ * .50f, 1.28f); Eye(h, V(DoorX, DoorY + .30f, 1.16f), 38); t.cam.Cut(); yield return W(1.7f);
        yield return Trip.Dark(true); face.enabled = false; glow.intensity = 0; g.hide = false; b.grip[0].w = b.grip[1].w = 0; b.sit = b.lean = b.hop = 0; walk.Clear(); Shade_(); open = 0; Panel(); hall.gameObject.SetActive(false); var p = V(.10f, 3.62f); p.y = T.position.y; T.SetPositionAndRotation(p, Quaternion.LookRotation(V(0, -1))); me.Go(Beol, 9); if (sam) { sam.gameObject.SetActive(true); sam.transform.SetPositionAndRotation(V(1.02f, 3.52f, .44f), Quaternion.LookRotation(V(-.55f, -1))); sam.look = p + Vector3.up * .9f; sam.Face(0); } Eye(V(-.62f, 1.40f, 1.05f), V(.46f, 3.6f, .97f), 45); t.cam.Cut(); yield return W(.35f); yield return Trip.Dark(false);
        float arm = 1, s = 0, scold = 0, say_ = 1.6f; int n = 0; t.talk.Hint("Space", "팔 올리기"); while (s < 9) { yield return null; s += dt; scold -= dt; say_ -= dt; arm = Mathf.Max(0, arm - dt * (.16f + .02f * s)); if (Space || Left || Robot && arm < .35f) { arm = Mathf.Min(1, arm + .34f); me.Kick(1, .3f); Snd("sabak", .25f, 1.3f); } me.Go(Acting.Pose.Mix(Drup, Beol, Mathf.SmoothStep(0, 1, arm)), 6); me.shake = arm < .5f ? .0016f * (1 - arm) : 0; if (arm < .25f && scold < 0) { scold = 3; n++; if (sam) sam.Face(3); Voice_("팔 내려간다.", "귀에 딱 붙여.", "똑바로 들어."); } else if (scold < 1.6f && sam) sam.Face(0); if (say_ < 0) { say_ = 3.4f; Say("아, 팔 빠진다.", "한 판밖에 안 했는데.", "덕배도 어제 했는데."); } }
        Sfx.Play(slide, Bell, .7f); if (sam) sam.Face(n == 0 ? 2 : 0); Voice_(n < 2 ? new[] { "됐다, 들어가 앉아." } : new[] { "다음엔 안 봐준다. 들어가." }); t.talk.Hint(); me.Go(Drup, 3); yield return W(1.3f); yield return Trip.Dark(true); me.Go(Acting.Stand, 9); var q = stand; q.y = p.y; T.position = q; if (sam) sam.gameObject.SetActive(false); t.cam.shooting = t.talk.low = false; yield return W(.3f); me.Off(); yield return Trip.Dark(false);
    }
}
