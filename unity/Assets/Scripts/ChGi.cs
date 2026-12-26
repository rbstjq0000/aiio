using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// 오락실이랑 PC방에 있는 추억. 기계 모양은 blender/gi.py, 글씨판은 labels17.py(gige.png)
public static class ChOh
{
    public static void Lay(Toucher t)
    {
        Ch.Put<Dudeoji>("두더지 잡기", Ch.V(2.93f, -.62f), Ch.V(2.42f, -.62f), .62f, 1.34f);
        Ch.Put<Balpan>("콩콩 스텝 하기", Ch.V(-2.45f, 3.0f), Ch.V(-1.56f, 1.72f), .62f, 1.45f);
        Ch.Put<Noraebang>("동전 노래방", Ch.V(1.60f, 3.02f), Ch.V(1.42f, 2.02f), .58f, 1.72f);
        Ch.Put<Seutiker>("스티커 사진 찍기", Ch.V(-1.58f, -3.33f), Ch.V(-1.58f, -1.98f), .62f, 1.55f);
        Ch.Put<Japanki>("자판기", Ch.V(1.50f, -3.45f), Ch.V(1.50f, -2.74f), .60f, 1.32f);
    }
    public static void Pc(Toucher t)
    {
        Ch.Put<Mausu>("마우스 닦기", Ch.V(-.38f, .88f), Ch.V(-1.48f, .88f), .62f, 1.02f);
        Ch.Put<Keomna>("컵라면 고르기", Ch.V(3.62f, -.45f), Ch.V(2.90f, -.45f), .62f, 1.16f);
    }
}

// 기계 바탕. 글씨판 붙이기, 큰 숫자, 글쇠
public abstract class Gige : Gage
{
    protected static readonly Quaternion Id = Quaternion.identity; static Material lit, glow; static float Arg(string k, float d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length && float.TryParse(a[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : d; } protected static float Skill => Arg("-skill", .7f);
    protected Vector3 A(float x, float y, float z = 0) => transform.TransformPoint(V(x, y, z));      // 기계에서 본 블렌더 자리
    static Material Ink(bool on) { if (on) { if (!glow) { glow = new Material(Stuff.One.star); glow.SetTexture("_BaseMap", Stuff.One.gige); glow.SetColor("_BaseColor", new Color(1.02f, 1, .96f)); } return glow; } if (!lit) { lit = new Material(Stuff.One.plainMat); lit.SetTexture("_BaseMap", Stuff.One.gige); lit.SetColor("_BaseColor", Color.white); lit.SetFloat("_Smoothness", .35f); } return lit; }
    // gige.png 한 칸을 네모에 붙임. 보이는 쪽이 +z. on이면 뒤에서 불을 켠 판
    protected static Transform Pane(Rect px, Vector3 p, float w, float h, Transform up, Quaternion r, bool on = false) { var q = new GameObject("판").transform; q.SetParent(up, false); q.localPosition = p; q.localRotation = r * Quaternion.Euler(0, 180, 0); q.localScale = new Vector3(w, h, 1); q.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; var m = q.gameObject.AddComponent<MeshRenderer>(); m.sharedMaterial = Ink(on); if (on) m.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; Meok.Uv(q, new Rect(px.x / 4096, 1 - (px.y + px.height) / 2048, px.width / 4096, px.height / 2048)); return q; }
    protected static Transform Quad(Material m, Vector3 p, float w, float h, Transform up, Quaternion r) { var q = new GameObject("화면").transform; q.SetParent(up, false); q.localPosition = p; q.localRotation = r * Quaternion.Euler(0, 180, 0); q.localScale = new Vector3(w, h, 1); q.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; var k = q.gameObject.AddComponent<MeshRenderer>(); k.sharedMaterial = m; k.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return q; }
    protected static TextMeshPro Txt(string s, Vector3 p, float size, Color c, Transform up, Quaternion r, float w = 1) { var x = new GameObject("글씨").AddComponent<TextMeshPro>(); x.font = Chueok.boy.talk.font; x.text = s; x.fontSize = size; x.color = c; x.alignment = TextAlignmentOptions.Center; x.textWrappingMode = TextWrappingModes.NoWrap; x.rectTransform.sizeDelta = new Vector2(w, .2f); x.transform.SetParent(up, false); x.transform.localPosition = p; x.transform.localRotation = r * Quaternion.Euler(0, 180, 0); return x; }
    protected static Color Hot(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, c.a);
    protected static bool Key_(params Key[] ks) { var k = Keyboard.current; if (k == null) return false; foreach (var q in ks) if (k[q].wasPressedThisFrame) return true; return false; } protected static bool Held(Key q) => Keyboard.current != null && Keyboard.current[q].isPressed; protected static Gamepad Gp => Gamepad.current;
    protected static bool Left { get { var m = Mouse.current; return m != null && m.leftButton.wasPressedThisFrame || Gp != null && Gp.buttonSouth.wasPressedThisFrame; } } protected static bool LeftOn { get { var m = Mouse.current; return m != null && m.leftButton.isPressed || Gp != null && Gp.buttonSouth.isPressed; } } protected static bool Right_ { get { var m = Mouse.current; return m != null && m.rightButton.wasPressedThisFrame || Gp != null && Gp.buttonNorth.wasPressedThisFrame; } }
    protected static bool Space => Key_(Key.Space) || Gp != null && Gp.rightShoulder.wasPressedThisFrame;
    protected void Eye(Vector3 e, Vector3 at, float fov) { t.cam.shot = new Pose(e, Quaternion.LookRotation(at - e)); t.cam.shotFov = fov; t.cam.shooting = true; t.talk.low = true; }
    protected bool Poor(int won, params string[] s) { if (Purse.Won >= won) return false; Snd("tin", .2f, .7f); Say(s); return true; }
    protected IEnumerator Step_(Vector3 p, float yaw, float sec) { var a = T.position; p.y = a.y; var q = T.rotation; b.speed = (p - a).magnitude / sec; yield return Over(sec, u => { T.position = Vector3.Lerp(a, p, u); T.rotation = Quaternion.Slerp(q, Quaternion.Euler(0, yaw, 0), Ease(u)); }); b.speed = 0; }
    protected static float Yaw_(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
    protected static float Sq(float f, float t) => Mathf.Repeat(f * t, 1) < .5f ? 1 : -1;
    protected static AudioClip Beep(int k) => Sfx.New("기계 삑" + k, .09f, (x, r) => Sq(440 * Mathf.Pow(2, k / 12f), x) * .14f * Mathf.Exp(-x * 26));
}

// ── 두더지 잡기 ── 마우스가 방망이. 누르면 내려침. 스페이스는 왼 주먹(제일 오래 나와 있는 놈을 침. 자꾸 쓰면 아픔). 안전모 쓴 놈은 두 대
[DefaultExecutionOrder(60)]
public class Dudeoji : Gige
{
    protected override bool Wide => true;
    class Mole { public Transform t, hat; public Vector2 at; public float up, s, stay, hit, wob; public int st, hp; public bool helm; }      // st 0 숨음 1 올라옴 2 나와 있음 3 맞음 4 들어감
    readonly Mole[] m = new Mole[5]; Transform ham, shade; TextMeshPro num, left; AudioSource bg; float swing, sp, sore, punch; Vector3 aim; bool held; int hits, combo; Vector3 fist; Mole fm;
    static float Top(float y) => .605f + y * .1786f; static readonly Color Lit = new Color(1.6f, .42f, .18f), Dim = new Color(.55f, .14f, .08f);
    static AudioClip Ppyong => Sfx.New("두더지 뿅", .17f, (x, r) => { float f = 760 + 1500 * Mathf.Sin(Mathf.Clamp01(x / .17f) * 2.6f); return (Mathf.Repeat(f * x * .5f, 1) * 2 - 1) * .10f * Mathf.Exp(-x * 12) + Sin(f, x) * .20f * Mathf.Exp(-x * 9) * Mathf.Clamp01(x * 200) + Rnd(r) * .3f * Mathf.Exp(-x * 120); });
    static AudioClip Kkang => Sfx.New("안전모 깡", .20f, (x, r) => (Sin(1240, x) * .3f + Sin(1987, x) * .2f + Sin(3120, x) * .1f) * Mathf.Exp(-x * 26) + Rnd(r) * .25f * Mathf.Exp(-x * 150));
    static AudioClip Puk => Sfx.New("두더지 헛침", .12f, (x, r) => (Sin(130 - 300 * x, x) * .5f + Rnd(r) * .14f) * Mathf.Exp(-x * 34)); static AudioClip Up_ => Sfx.New("두더지 쏙", .10f, (x, r) => Sin(320 + 2600 * x, x) * .16f * Mathf.Sin(Mathf.Clamp01(x / .10f) * Mathf.PI)); static AudioClip Nya => Sfx.New("두더지 메롱", .26f, (x, r) => Sq(520 - 240 * Mathf.Floor(x / .13f), x) * .07f * Mathf.Clamp01((.26f - x) * 20));
    static AudioClip Tune => Sfx.New("두더지 노래", 3.2f, (x, r) => { int i = (int)(x / .2f) % 16; int n = new[] { 0, 4, 7, 4, 0, 4, 7, 12, 5, 9, 12, 9, 7, 5, 4, 2 }[i]; float q = Mathf.Repeat(x, .2f); return Sq(330 * Mathf.Pow(2, n / 12f), q) * .055f * Mathf.Exp(-q * 9) + (i % 2 == 0 ? Sin(82.5f * (i / 8 == 0 ? 1 : 1.335f), q) * .20f * Mathf.Exp(-q * 12) : Rnd(r) * .05f * Mathf.Exp(-q * 60)); });

    void Start()
    {
        Chu("dudu", transform); Wall(A(0, .02f, .45f), new Vector3(.86f, .9f, .66f), transform.eulerAngles.y); Wall(A(0, .29f, 1.0f), new Vector3(.86f, .6f, .16f), transform.eulerAngles.y); var tilt = Quaternion.Euler(-5.7f, 0, 0); Pane(new Rect(0, 0, 1024, 704), V(0, .2215f, .925f), .80f, .55f, transform, tilt, true); Pane(new Rect(0, 704, 1024, 384), V(0, -.2812f, .365f), .78f, .292f, transform, Id);
        num = Txt("00", V(-.075f, .2145f, .876f), 1.35f, Dim, transform, tilt, .3f); left = Txt("40", V(.105f, .2145f, .876f), .85f, Dim, transform, tilt, .3f); for (int i = 0; i < 5; i++) { var at = new[] { new Vector2(-.25f, .115f), new Vector2(0, .115f), new Vector2(.25f, .115f), new Vector2(-.125f, -.085f), new Vector2(.125f, -.085f) }[i]; m[i] = new Mole { at = at, t = Chu("dumo", transform) }; m[i].hat = Chu("duhat", m[i].t); m[i].hat.localPosition = new Vector3(0, .143f, 0); Put_(m[i]); }
        ham = Chu("duham", transform); Rest(); shade = Lump(new Color32(10, 20, 8, 255), new Vector3(.10f, .0006f, .10f), true, 0, transform); shade.gameObject.SetActive(false); bg = Loop(Tune);
    }
    void Rest() { ham.SetParent(transform, false); ham.localPosition = V(-.37f, -.34f, .525f); ham.localRotation = Quaternion.LookRotation(V(0, 0, 1), V(1, 0, .06f)) ; }
    void Put_(Mole q) { float s = q.st == 3 ? 1 - .42f * Mathf.Sin(Mathf.Clamp01(q.hit) * Mathf.PI) : 1; q.t.gameObject.SetActive(q.up > .02f); q.t.localPosition = V(q.at.x, q.at.y, Top(q.at.y) - .205f + .185f * q.up); q.t.localRotation = Quaternion.Euler(0, 9 * Mathf.Sin(q.wob * 17) * (q.st == 2 ? 1 : 0), 7 * Mathf.Sin(q.wob * 23) * (q.st == 2 ? .6f : 0)); q.t.localScale = new Vector3(1 + (1 - s) * .5f, s, 1 + (1 - s) * .5f); q.hat.gameObject.SetActive(q.helm); }
    void Rise(Mole q, float stay, bool helm) { q.st = 1; q.s = 0; q.stay = stay; q.helm = helm; q.hp = helm ? 2 : 1; q.wob = R(0, 9); q.hit = 0; Snd(Up_, .5f, R(.9f, 1.25f)); }

    bool Smack(Mole q, bool byFist)
    {
        if (q.helm) { q.helm = false; q.hp--; q.s = 0; q.stay += .25f; Snd(Kkang, .8f, R(.95f, 1.05f)); Spray(q.t.position + Vector3.up * .2f, Vector3.up * .6f, .5f, 6, .02f, .3f, new Color(1, .95f, .6f, 1), false); var h = Chu("duhat"); h.SetPositionAndRotation(q.hat.position, q.hat.rotation); StartCoroutine(Fly(h, byFist)); if (byFist) { sore = 1.4f; Say("아야!", "으, 딱딱해."); } return true; }
        q.st = 3; q.hit = 0; hits++; combo++; Snd(Ppyong, .9f, 1 + Mathf.Min(combo, 14) * .025f); var p = q.t.position + Vector3.up * .19f; for (int i = 0; i < 6; i++) { float a = i * 1.047f; Spray(p, new Vector3(Mathf.Cos(a), .7f, Mathf.Sin(a)) * .55f, .05f, 1, .028f, .32f, new Color(1, .86f, .25f, 1), false); } return true;
    }
    IEnumerator Fly(Transform h, bool l) { var v = transform.TransformDirection(V(l ? .7f : R(-.9f, .9f), .2f, 1.9f)); for (float x = 0; x < .8f; x += dt) { v.y -= 9.8f * dt; h.position += v * dt; h.Rotate(500 * dt, 300 * dt, 0); if (h.position.y < .03f) break; yield return null; } if (h) Destroy(h.gameObject); }
    // 방망이는 진짜 손바닥 자리에서 뻗음. 그래야 손이랑 안 떨어짐
    void LateUpdate() { if (!held) return; var p = me.Palm; var d = aim - p; if (d.sqrMagnitude < 1e-4f) return; d.Normalize(); var side = Vector3.Cross(Vector3.up, d); if (side.sqrMagnitude < .01f) side = T.right; ham.SetPositionAndRotation(p, Quaternion.LookRotation(Vector3.Cross(side, d).normalized, d)); }

    protected override IEnumerator Do()
    {
        if (Poor(100, "백 원 없네.", "아, 백 원.")) { yield return W(.9f); yield break; } Hud(true); yield return Step_(A(0, -.475f), Yaw_(-transform.forward), .25f); Eye(A(1.0f, -.70f, 1.82f), A(-.01f, -.05f, .76f), 42); yield return Coins(100, A(.206f, -.30f, .28f), 0); yield return Over(.15f, u => Loose_(0));
        // 방망이 집기
        me.Go(Lean_(0), 3.4f); var g0 = ham.position; yield return Over(.30f, u => { me.reach2 = Vector3.Lerp(me.reach2, g0, 1); me.reachW2 = Ease(u); }); held = true; Snd("tok", .3f, 1.5f); ham.SetParent(null, true); hits = combo = 0; swing = sp = sore = punch = 0; cur = new Vector2(0, 0); foreach (var q in m) { q.st = 0; q.up = 0; q.helm = false; } num.color = left.color = Lit; bg.volume = .55f; bg.pitch = 1; bg.Play(); t.talk.Hint("마우스", "겨누기", "왼쪽 단추", "내려치기", "Space", "왼 주먹"); Goal("두더지", "마리", 30, 42, 54); shade.gameObject.SetActive(true);
        const float Len = 40; float s = -1.2f, next = 0, tired = 0; int misses = 0, late = 0; bool rush = false; float robT = 0; Mole robM = null; float skill = Skill; for (int i = 3; i > 0; i--) { Snd(Beep(0), .8f); left.text = i.ToString(); num.text = "00"; float w = 0; while (w < .4f) { w += dt; Hands(false); yield return null; } } Snd(Beep(12), 1); s = 0;
        while (s < Len)
        {
            yield return null; s += dt; float k = s / Len; if (s > Len - 10 && !rush) { rush = true; bg.pitch = 1.28f; Say("으아, 막 나온다!", "몰려온다!"); }
            if ((next -= dt) < 0) { int n = rush && Random.value < .55f || k > .4f && Random.value < .22f ? 2 : 1; for (int i = 0; i < n; i++) { var l = System.Array.FindAll(m, q => q.st == 0 && q.up < .05f); if (l.Length > 0) Rise(l[Random.Range(0, l.Length)], Mathf.Lerp(1.05f, .52f, k) * R(.85f, 1.2f), k > .2f && Random.value < .20f); } next = (rush ? .52f : Mathf.Lerp(.95f, .60f, k)) * R(.8f, 1.2f); }
            foreach (var q in m)
            {
                q.s += dt; q.wob += dt; if (q.st == 1) { q.up = Mathf.Min(1, q.up + dt * 9); if (q.up >= 1) { q.st = 2; q.s = 0; } } else if (q.st == 2) { if (q.s > q.stay) { q.st = 4; late++; if (late % 4 == 1) Snd(Nya, .6f); } } else if (q.st == 3) { q.hit += dt * 5; if (q.hit > .55f) q.up = Mathf.Max(0, q.up - dt * 9); if (q.up <= 0) q.st = 0; } else if (q.st == 4) { q.up = Mathf.Max(0, q.up - dt * 6); if (q.up <= 0) { q.st = 0; combo = 0; } } Put_(q);
            }
            // 손
            bool click = Left, sp_ = Space; if (Robot) { click = sp_ = false; robT -= dt; if (robM == null || robM.st is 0 or 3 or 4) { robM = null; foreach (var q in m) if (q.st is 1 or 2 && (robM == null || q.s > robM.s)) robM = q; robT = Mathf.Lerp(.42f, .12f, skill) * R(.7f, 1.3f); } if (robM != null) { cur = Vector2.MoveTowards(cur, robM.at, Mathf.Lerp(.7f, 1.9f, skill) * dt); if (robT < 0 && (cur - robM.at).magnitude < .03f && swing <= 0) { click = true; robT = .12f; } } if (skill > .8f && sore <= 0 && tired < .5f && System.Array.FindAll(m, q => q.st == 2 && !q.helm).Length > 1) sp_ = true; } else { var d = Flat(Pad.Aim(dt) * 1.75f + Pad.Move * .5f * dt); cur = new Vector2(Mathf.Clamp(cur.x + Vector3.Dot(d, T.right), -.34f, .34f), Mathf.Clamp(cur.y + Vector3.Dot(d, T.forward), -.20f, .22f)); }
            tired = Mathf.Max(0, tired - .22f * dt); sore = Mathf.Max(0, sore - dt);
            if (click && swing <= .15f) { swing = 1; Snd("whoosh", .22f, 1.7f); sp = 0; } if (swing > 0) { float was = sp; sp += dt; if (was < .065f && sp >= .065f) { Mole best = null; float bd = .112f; foreach (var q in m) { float d = (q.at - cur).magnitude; if (d < bd && q.up > .35f && q.st is 1 or 2 && d < bd) { bd = d; best = q; } } t.cam.roll = best != null ? R(-.5f, .5f) : 0; if (best != null) Smack(best, false); else { Snd(Puk, .7f); combo = 0; misses++; } } swing = sp < .22f ? 1 - Mathf.Clamp01((sp - .10f) / .12f) * .86f : 0; }
            if (sp_ && punch <= 0 && sore <= 0) { fm = null; foreach (var q in m) if (q.st == 2 && (fm == null || q.s / q.stay > fm.s / fm.stay)) fm = q; if (fm == null) foreach (var q in m) if (q.st == 1) fm = q; punch = 1; fist = fm != null ? A(fm.at.x, fm.at.y, Top(fm.at.y) + .15f) : A(-.125f, -.085f, Top(-.085f) + .02f); }
            if (punch > 0) { float was = punch; punch -= dt * 5.5f; if (was > .55f && punch <= .55f) { if (fm != null && fm.st is 1 or 2 && fm != null) { Smack(fm, true); tired += .34f; Snd("teok", .4f, 1.2f); } else { Snd(Puk, .6f, 1.2f); combo = 0; } if (tired > 1 && sore <= 0) { sore = 2.2f; tired = .4f; Say("아, 손 아파."); } } }
            num.text = hits.ToString("00"); left.text = Mathf.CeilToInt(Len - s).ToString(); Hands(true); if (combo > 0 && combo % 10 == 0 && num.fontSize < 1.4f) { num.fontSize = 1.9f; } num.fontSize = Mathf.Lerp(num.fontSize, 1.35f, dt * 6); if (Pad.Back) break;
        }
        bool done = s >= Len; bg.Stop(); t.cam.roll = 0; Snd(Beep(done ? 7 : -5), 1); foreach (var q in m) { q.st = 4; } yield return Over(.4f, u => { foreach (var q in m) { q.up = Mathf.Max(0, q.up - dt * 5); q.t.localPosition = V(q.at.x, q.at.y, Top(q.at.y) - .205f + .185f * q.up); q.t.gameObject.SetActive(q.up > .02f); } Hands(true); }); shade.gameObject.SetActive(false); for (int i = 0; i < 3 && done; i++) { num.enabled = false; yield return W(.12f); num.enabled = true; Snd(Beep(12 + i * 4), .8f); yield return W(.16f); }
        if (done) { Beat("두더지", hits, false, "마리", 30, 42, 54); me.Face(hits > 30 ? 2 : 0); } var r0 = ham.position; held = false; yield return Over(.25f, u => { var to = transform.TransformPoint(V(-.37f, -.34f, .525f)); ham.position = Vector3.Lerp(r0, to, Ease(u)); me.reach = ham.position; me.reachW = 1; me.reachW2 *= .8f; }); Rest(); Snd("tok", .3f, 1.3f); num.color = left.color = Dim; yield return Drop(.2f); me.Face(0); me.Go(Acting.Stand, 3); Hud(false); yield return W(.6f); me.Off(); foreach (var q in m) { q.st = 0; q.up = 0; q.helm = false; Put_(q); }
    }
    static Acting.Pose Lean_(float k) => new Acting.Pose().Hip(0, -.02f, .01f + .03f * k, 13 + 9 * k).Back(11 + 5 * k, 0, 0, 8 + 4 * k, 0, 0).Head(2).Hand(.17f, .90f, .22f, -.16f, .72f, .22f).Elbow(1.1f, 1.2f, .5f, .3f).Foot(.04f, 0, .01f, -.04f, 0, -.04f).Tip(0, 0, 10, -10);
    void Hands(bool on)
    {
        float y = cur.y, down = swing > 0 ? sp < .065f ? sp / .065f : 1 - Mathf.Clamp01((sp - .10f) / .12f) : 0; me.Go(Lean_(Mathf.InverseLerp(-.2f, .2f, y) * .8f + down * .35f), 4.2f); var head = new Vector3(cur.x, y, Mathf.Lerp(Top(y) + .34f, Top(y) + .165f, down)); var palm = new Vector3(cur.x * .62f + .055f, Mathf.Lerp(-.235f, -.155f, down) + y * .42f, Mathf.Lerp(.86f, .84f, down)); if (down <= 0) head.y -= .05f; aim = A(head.x, head.y, head.z); me.reach = A(palm.x, palm.y, palm.z); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 6);
        var rest = A(-.30f, -.285f, .635f); var l = rest; if (punch > 0) { float u = 1 - punch; l = u < .45f ? Vector3.Lerp(rest, fist + Vector3.up * .10f, Ease(u / .3f)) : Vector3.Lerp(fist, rest, Ease((u - .5f) / .5f)); if (u > .3f && u < .5f) l = fist; } else if (sore > 0) l = rest + new Vector3(Mathf.Sin(Time.time * 45) * .015f, .12f, 0); me.reach2 = Vector3.Lerp(me.reach2, l, 1 - Mathf.Exp(-34 * dt)); me.reachW2 = 1; me.See(A(cur.x * .6f, y * .5f, .75f)); me.Face(sore > 0 ? 4 : on && down > .3f ? 6 : 0); shade.localPosition = V(cur.x, cur.y, Top(cur.y) + .006f); shade.localRotation = Quaternion.Euler(10.1f, 0, 0); 
    }
}

// ── 돌주먹 ── 뒤로 물러났다가 W로 달려가서, 마우스를 뒤로 뺐다가 앞으로 휙. 스페이스로 뛰면 공 한가운데가 맞음. 오른쪽 단추는 날라차기(크게 나오는데 어긋나면 엉덩방아)
public class Dolju : Gige
{
    protected override bool Wide => true;
    Transform ball; TextMeshPro num, best; readonly Transform[] lamp = new Transform[10]; float drop, th, om, shownAt; AudioSource mo; static readonly Color On_ = new Color(1.7f, .30f, .12f), Dim = new Color(.4f, .08f, .05f); static readonly Color32 Off_ = new Color32(74, 40, 30, 255), Hot_ = new Color32(255, 214, 70, 255); const float Hy = -.15f, Hz = 1.365f, Start_ = -2.65f;
    static AudioClip Kwang => Sfx.New("돌주먹 쾅", .55f, (x, r) => { float f = 58 + 150 * Mathf.Exp(-x * 42); return Mathf.Clamp(Sin(f, x) * 1.0f * Mathf.Exp(-x * 9) + Rnd(r) * .75f * Mathf.Exp(-x * 55) + Sin(311, x) * .14f * Mathf.Exp(-x * 11) + Sin(733, x) * .07f * Mathf.Exp(-x * 9) * (1 + Sin(23, x)), -.95f, .95f); });
    static AudioClip Rattle => Sfx.New("돌주먹 덜컹", .5f, (x, r) => (Sin(196, x) * .3f + Sin(523, x) * .16f + Sin(871, x) * .08f) * Mathf.Exp(-x * 7) * (.5f + .5f * Mathf.Exp(-Mathf.Repeat(x, .072f) * 60)) + Rnd(r) * .10f * Mathf.Exp(-Mathf.Repeat(x, .072f) * 110) * Mathf.Exp(-x * 5)); static AudioClip Chain => Sfx.New("돌주먹 공 내려옴", .4f, (x, r) => (Rnd(r) * .22f + Sin(1430, x) * .1f) * Mathf.Exp(-Mathf.Repeat(x, .05f) * 90) * (x < .34f ? 1 : 0) + (x > .34f ? Sin(220, x - .34f) * .4f * Mathf.Exp(-(x - .34f) * 40) : 0));
    void Start()
    {
        Chu("punm", transform); ball = Chu("punb", transform); float y = transform.eulerAngles.y; Wall(A(0, .22f, 1.0f), new Vector3(.68f, 2.0f, .40f), y); Pane(new Rect(1024, 0, 704, 1024), V(0, -.2915f, 1.68f), .42f, .61f, transform, Id, true); Pane(new Rect(1024, 1024, 704, 640), V(0, .0485f, .43f), .62f, .565f, transform, Id); num = Txt("000", V(0, -.2945f, 1.766f), 1.35f, Dim, transform, Id, .4f); best = Txt("", V(0, -.2945f, 1.603f), .72f, Dim, transform, Id, .4f);
        for (int i = 0; i < 10; i++) { lamp[i] = Lump(Off_, new Vector3(.034f, .034f, .02f), false, .6f, transform); lamp[i].localPosition = V(i % 2 == 0 ? -.262f : .262f, -.292f, 1.44f + i / 2 * .105f); } drop = 1; Hang_(); mo = Loop(Sfx.New("돌주먹 숫자", .06f, (x, r) => Sq(880, x) * .06f * Mathf.Exp(-x * 30))); mo.maxDistance = 9; Best_();
    }
    void Best_() { float v = PlayerPrefs.GetFloat("추억펀치", 0); if (Purse.memo) v = 0; best.text = Mathf.Max(v, 412).ToString("000"); }
    void Hang_() { ball.localPosition = V(0, Hy, Hz + .46f * drop); ball.localRotation = Quaternion.Euler(-th, 0, 0); }      // th가 +면 뒤로 밀림
    void Swing() { if (drop > .01f) return; int n = Mathf.CeilToInt(dt / .004f); for (int i = 0; i < n; i++) { float h = dt / n; om += (-90 * th - (3.0f + 5 * Mathf.Abs(th) / 30) * om) * h; th += om * h; if (th > 15) { th = 15; if (om > 60) Snd("teok", Mathf.Min(1, om / 900), .6f); om *= -.45f; } } Hang_(); }
    void Lamps(float k) { for (int i = 0; i < 10; i++) lamp[i].GetComponent<Renderer>().sharedMaterial = k * 10 > i + .5f ? Bulb : Stuff.One.Plain(Off_, .6f); } static Material bulb; static Material Bulb { get { if (!bulb) { bulb = new Material(Stuff.One.star); bulb.SetTexture("_BaseMap", null); bulb.SetColor("_BaseColor", new Color(2.0f, 1.45f, .35f)); } return bulb; } }

    static readonly Acting.Pose Run = new Acting.Pose().Hip(0, -.04f, .02f, 15, 14).Back(5, 8, 0, 3, 8, 0).Head(-10).Hand(.20f, .74f, -.10f, -.12f, .80f, .20f).Elbow(1.2f, 1, .8f, .2f),
        Smash = new Acting.Pose().Hip(-.02f, .02f, .06f, 20, -34, 3).Back(8, -14, 0, 5, -14, 2).Head(-8).Hand(-.03f, 1.02f, .34f, -.26f, .70f, -.16f).Elbow(.4f, 1.3f, .1f, .9f).Foot(.04f, .08f, -.22f, -.03f, .05f, .16f).Tip(40, 0, 4, 0),
        Kick_ = new Acting.Pose().Hip(0, .04f, 0, -26, 30).Back(16, -10, 0, 14, -8, 0).Head(6).Hand(.26f, .80f, .02f, -.22f, .86f, .16f).Elbow(1.4f, 1.4f, .4f, .4f).Foot(-.05f, .66f, .42f, -.02f, .16f, -.08f).Tip(-30, 30);
    // 두 발을 번갈아 내딛는 달리기. 온몸 자세를 쓰는 동안 발만 돌림
    static Acting.Pose Running(float ph, float k, float cock) { float a = Mathf.Sin(ph), c = Mathf.Cos(ph); var p = Acting.Pose.Mix(Run, Acting.Wind2, cock * .8f); p.v[27] = .02f; p.v[28] = Mathf.Max(0, -c) * .16f * k; p.v[29] = a * .20f * k; p.v[30] = -.02f; p.v[31] = Mathf.Max(0, c) * .16f * k; p.v[32] = -a * .20f * k; p.v[33] = -a * 22 * k; p.v[34] = a * 22 * k; p.v[1] = -.03f + Mathf.Abs(c) * .03f * k; return p; }

    protected override IEnumerator Do()
    {
        if (Poor(100, "백 원 없네.", "백 원만 있었어도.")) { yield return W(.9f); yield break; } Hud(true); var F = -transform.forward; float face = Yaw_(F); Vector3 cam(float p) => A(1.75f, -3.35f + .25f * (p - Start_), 1.52f); void Cam(float p, float shakeK = 0) { var e = cam(p) + Random.insideUnitSphere * shakeK; Eye(e, A(.05f, Mathf.Lerp(p, -.3f, .55f), 1.02f), 42); } int tries = 0; bool up = true;
        while (true)
        {
            // 동전, 공 내려오기
            yield return Step_(A(.10f, -.40f), face, tries == 0 ? .35f : .01f); Cam(-1); if (up) { yield return Coins(100, A(.17f, .03f, .62f), 0); yield return Over(.12f, u => Loose_(0)); num.color = best.color = On_; num.text = "000"; Lamps(0); Snd(Chain, .7f); yield return Over(.4f, u => { drop = 1 - Ease(u); Hang_(); }); om = 40; up = false; } float p = -.40f; yield return Over(.95f, u => { float q = Mathf.Lerp(p, Start_, u); T.position = Fl(q); T.rotation = Quaternion.Euler(0, face + (u < .9f ? 180 : 180 * (1 - (u - .9f) * 10)), 0); b.speed = 2.3f; Swing(); Cam(Mathf.Lerp(-1, Start_, u)); }); b.speed = 0; T.rotation = Quaternion.Euler(0, face, 0);
            t.talk.Hint("W", "달리기", "마우스 뒤로, 앞으로", "휘두르기", "Space", "뛰기", "오른쪽 단추", "날라차기"); Goal("펀치", "점", 480, 680, 860); p = Start_; float v = 0, ph = 0, cock = 0, fv = 0, hop = 0, hv = 0, sw = -1, pw = 0, s = 0; bool kick = false, hit = false, whiff = false, quit = false; int score = 0; float skill = Skill; bool rk = Robot && skill > .9f; float rAt = .42f + (1 - skill) * R(-.22f, .22f); if (tries == 0) Say("좋아.", "비켜 봐.");
            while (true)
            {
                yield return null; s += dt; Swing(); bool run = Held(Key.W) || Pad.Move.y > .4f, jump = Space, right = Right_; float d = Vector3.Dot(Flat(Pad.Stroke()), F); float gap = Hy - p; if (Robot) { run = s > .5f; cock = sw < 0 ? Mathf.Min(1, cock + dt * 2 * run.GetHashCode()) : cock; jump = gap < rAt + .42f && hop <= 0 && v > 1; d = 0; if (!rk && gap < rAt + .22f && sw < 0) { d = .02f * (.6f + .5f * skill); fv = 1.2f * skill; } right = rk && gap < .78f + (rAt - .42f); }
                fv = Mathf.Lerp(fv, d / Mathf.Max(dt, .001f), 1 - Mathf.Exp(-40 * dt)); if (sw < 0) { cock = Mathf.Clamp01(cock - d * 9); v = Mathf.MoveTowards(v, run ? 2.9f : 0, (run ? 5.2f : 7) * dt); } ph += (5 + v * 4.2f) * dt * (v > .1f ? 1 : 0);
                if (jump && hop <= 0 && sw < 0) { hv = 1.95f; hop = .001f; Snd("sabak", .4f, 1.3f); } if (hop > 0) { hv -= 9.8f * dt; hop += hv * dt; if (hop <= 0) { hop = 0; Snd("tok", .3f, .8f); } }
                if (sw < 0 && right && v > .8f) { kick = true; sw = 0; pw = 1; hv = Mathf.Max(hv, 1.7f); hop = Mathf.Max(hop, .001f); Say("이얏!", "받아라!"); } else if (sw < 0 && (cock > .15f && fv > .32f || Left)) { sw = 0; pw = Mathf.Clamp01(.35f + .65f * Mathf.InverseLerp(.32f, 1.15f, fv)) * Mathf.Lerp(.45f, 1, cock); if (Left) pw = .5f * Mathf.Lerp(.6f, 1, cock); Snd("whoosh", .5f, .9f + pw * .3f); }
                p = Mathf.Min(p + v * dt, kick ? -.42f : -.40f); T.position = Fl(p); me.hop = Mathf.Max(hop, .0f);
                if (sw >= 0)
                {
                    float was = sw; sw += dt; me.Go(kick ? Kick_ : Smash, 7, .7f); float at = kick ? .14f : .075f; if (!kick) { me.reach = ball.TransformPoint(new Vector3(0, -.26f, .10f)); me.reachW = Mathf.Clamp01(sw / .06f) * (gap < .62f ? 1 : 0); me.Face(6); } if (was < at && sw >= at)
                    {
                        float ideal = kick ? .56f : .42f, off = Mathf.Abs(gap - ideal), room = kick ? .10f : .08f; if (off > (kick ? .15f : .24f)) { whiff = true; Snd("hwik", .6f, .8f); break; } float acc = off < room ? 1 : Mathf.Lerp(.92f, .5f, (off - room) / .16f); score = Mathf.Clamp(Mathf.RoundToInt(999 * (.22f + .36f * pw + .24f * Mathf.Clamp01(v / 2.8f) + .18f * Mathf.Clamp01(me.hop / .12f)) * acc * (kick ? 1.16f : 1) * R(.96f, 1.03f)), 40, 999); hit = true; break;
                    }
                }
                else { me.Go(Running(ph, Mathf.Clamp01(v / 1.4f), cock), 6, .8f); me.reachW = 0; me.See(ball.position + Vector3.down * .2f); me.Face(5); if (p >= -.401f && v > 1.2f) { v = 0; whiff = true; Snd("kung", .5f, 1.2f); Say("악!", "아야!"); break; } if (p >= -.401f) v = 0; }
                Cam(p); if (Pad.Back || Robot && s > 8) { quit = true; break; } if (v > .5f && Mathf.Floor(ph / Mathf.PI) != Mathf.Floor((ph - (5 + v * 4.2f) * dt) / Mathf.PI)) Snd("tok", .16f, 1.2f);
            }
            if (quit) break;
            if (hit)
            {
                float k = score / 999f; om = 420 + 900 * k; Snd(Kwang, .55f + .45f * k, 1.15f - .3f * k); Snd(Rattle, .25f + .6f * k); Dust(ball.position + Vector3.down * .3f, (int)(6 + 18 * k)); Spray(ball.position + Vector3.down * .22f - F * .12f, -F * .5f, .9f, 10, .035f, .3f, new Color(1, .93f, .6f, 1), false); float hold = 0; Time.timeScale = .06f; while (hold < .05f + .09f * k) { hold += Real.Dt; Cam(p, .012f * k); yield return null; } Time.timeScale = 1;
                float x = 0; var pose = kick ? Kick_ : Smash; while (x < .34f) { x += dt; Swing(); hv -= 9.8f * dt; hop = Mathf.Max(0, hop + hv * dt); me.hop = hop; p = Mathf.Lerp(p, -.52f, dt * 5); T.position = Fl(p); if (!kick) me.reach = ball.TransformPoint(new Vector3(0, -.26f, .10f)); me.reachW = Mathf.Clamp01(1 - x * 5) * (kick ? 0 : 1); me.Go(x < .16f ? pose : Dip, 5); Cam(p, .02f * k * (1 - x / .34f)); yield return null; } me.hop = 0; me.Go(Acting.Stand, 3); if (kick) { var door = new GameObject("아저씨 목소리").transform; door.position = A(.95f, .35f, 1.5f); t.talk.Tell(door, Random.value < .5f ? "야! 발로 차지 말랬지!" : "누구야! 발로 찬 놈!", false, true); Destroy(door.gameObject, 5); }
                // 숫자가 올라감
                float shown = 0, tick = 0; while (shown < score) { yield return null; Swing(); float left = 1 - shown / score; shown = Mathf.Min(score, shown + (90 + 620 * left) * dt); tick -= dt; if (tick < 0) { tick = .05f + .06f * (1 - left); Snd(Beep((int)(shown / 999 * 24) - 4), .7f); } num.text = ((int)shown).ToString("000"); Lamps(shown / 999); Cam(p); me.See(num.transform.position); }
                num.text = score.ToString("000"); for (int i = 0; i < 4; i++) { num.enabled = i % 2 == 1; Swing(); yield return W(.09f); } num.enabled = true; if (score >= 900) for (int i = 0; i < 6; i++) { Snd(Beep(i % 2 == 0 ? 12 : 17), 1); Lamps(i % 2); yield return W(.12f); } Lamps(score / 999f); me.Face(score >= 680 ? 2 : score < 300 ? 4 : 0); if (score >= 680) me.Go(Acting.Cheer, 3); bool w = Beat("펀치", score, false, "점", 480, 680, 860); Best_(); yield return W(1.3f); if (score < 300 && !w) Say("아, 잘못 때렸어.", "에이, 살살 쳤네.");
            }
            else if (whiff) { if (kick) yield return Tumble(F * .6f, false, "으악!", "어어!"); else { me.reachW = 0; me.Go(Acting.Low, 4); yield return W(.35f); Say("어, 안 맞았어.", "아, 헛쳤다."); me.Go(Acting.Stand, 2.6f); me.hop = 0; yield return W(.5f); } }
            me.Face(0); me.reachW = 0; tries++; if (whiff) { me.Off(); }
            t.talk.Hint("E", hit ? "한 번 더 100원" : "다시", "Esc", "그만하기"); float wait = 0; bool more = false; while (true) { yield return null; wait += dt; Swing(); if (Pad.Use || Pad.Click) { more = true; break; } if (Pad.Back || Pad.Move.sqrMagnitude > .3f && wait > .4f || Robot && wait > .6f) break; }
            if (more && hit && Purse.Won < 100) { Say("백 원이 없네.", "돈 다 썼다."); yield return W(.8f); more = false; } if (!more) break; t.talk.Hint(); if (hit) { up = true; yield return Over(.25f, u => { drop = Ease(u); th *= .8f; Hang_(); }); }
        }
        Time.timeScale = 1; me.Face(0); me.hop = 0; me.Go(Acting.Stand, 3); yield return Over(.4f, u => { drop = Mathf.Max(drop, Ease(u)); th *= .8f; Hang_(); }); num.color = best.color = Dim; Lamps(0); Hud(false); me.Off(); Vector3 Fl(float q) { var w = A(0, q); w.y = q > -.70f ? .092f * Mathf.InverseLerp(-.72f, -.58f, q) : 0; return w; }
    }
}
