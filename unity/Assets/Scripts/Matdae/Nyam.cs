using System.Collections.Generic;
using UnityEngine;

// 먹는 몸짓. 음식이 다가오면 고개가 마중 나가며 입을 벌리고, 물면 턱이 탁 닫히고, 볼에 넣고 식감대로 씹다가 꿀꺽 삼킴. 몸짓을 다 잡은 다음(55)에 고개랑 볼, 턱, 얼굴만 얹음
// 부르는 쪽은 넷이면 됨: Come(입에 갈 끝, 매 화면) → Bite(식감, 한입 크기) → 알아서 씹고 삼킴. 물고 당길 땐 tug를 0에서 1로 올리다가 Snap. 빨 땐 suck
[DefaultExecutionOrder(56)]
public class Nyam : MonoBehaviour
{
    // 식감. n 씹는 번수, beat 한 번 씹는 시간, jaw 턱 벌어지는 크기, hard 닿을 때 고개가 받는 힘, land 무는 소리, chew 씹는 소리, crumb 부스러기, after 삼킨 다음 얼굴(-1 없음)
    public class Sik { public int n = 5, crumb, after = -1; public float beat = .3f, jaw = .7f, hard = 1, vol = .5f, pitch = 1, roll; public string land = "와작", chew = "오독"; public Color tone = new Color(.95f, .76f, .36f); }
    public static readonly Sik Basak = new Sik { n = 5, beat = .185f, jaw = .62f, hard = 1.1f, vol = .62f, crumb = 7, land = "와작", chew = "바삭" };                                             // 과자. 빠르고 잘게
    public static readonly Sik Jjolgit = new Sik { n = 7, beat = .36f, jaw = 1.0f, hard = .8f, vol = .42f, land = "짭", chew = "짭", after = 8 };                                              // 쫀쫀이. 턱이 크게, 끈덕지게
    public static readonly Sik Tteok = new Sik { n = 6, beat = .33f, jaw = .85f, hard = .7f, vol = .45f, land = "짭", chew = "짭", after = 8, tone = new Color(.86f, .25f, .12f) };                // 떡. 볼이 제일 빵빵
    public static readonly Sik Eoreum = new Sik { n = 4, beat = .22f, jaw = .55f, hard = 1.5f, vol = .7f, crumb = 9, land = "아작", chew = "오독", after = 6, tone = new Color(.80f, .93f, 1, .9f) };  // 하드. 깨물고 이 시림
    public static readonly Sik Eoreum2 = new Sik { n = 4, beat = .22f, jaw = .55f, hard = 1.5f, vol = .7f, crumb = 9, land = "아작", chew = "오독", after = 8, tone = new Color(.80f, .93f, 1, .9f) };
    public static readonly Sik Cho = new Sik { n = 3, beat = .46f, jaw = .35f, hard = .4f, vol = .3f, land = "쪽", chew = "짭", after = 8 };                                                     // 초코. 녹여 먹음
    public static readonly Sik Myeon = new Sik { n = 5, beat = .27f, jaw = .6f, hard = .5f, vol = .4f, land = "짭", chew = "짭", after = 8 };                                                    // 면
    public static readonly Sik Satang = new Sik { n = 5, beat = .62f, jaw = .14f, hard = .3f, vol = .3f, land = "또각", chew = "또각", roll = 1 };                                                // 사탕. 볼에서 볼로 굴림
    public static readonly Sik Kkae = new Sik { n = 4, beat = .24f, jaw = .6f, hard = 1.5f, vol = .75f, crumb = 4, land = "와작", chew = "오독", after = 8 };                                     // 사탕 깨물기

    static readonly Texture2D[] face = new Texture2D[14]; string who; static readonly string[] Nm = { "a", "mul", "oL", "oR", "kkul", "kkul", null, null, "mat" };
    // 다른 애들은 먹는 얼굴이 따로 있음(faces.py nori). 없는 것은 원래 얼굴
    Texture2D Face(int i) { if (who != null) return i < Nm.Length && Nm[i] != null ? Geurim.Get("Eolgul/" + who + "_" + Nm[i]) : null; return face[i] ? face[i] : face[i] = Resources.Load<Texture2D>("Nyam/nyam_F" + i); }
    public int Eol => faced ? shown : -1;      // 지금 붙인 먹는 얼굴. -1이면 없음
    struct Coil { public float x, v; public float To(float want, float hz, float damp, float dt) { float w = hz * 6.2832f; int n = Mathf.Clamp(Mathf.CeilToInt(dt * w / .30f), 1, 40); float h = Mathf.Min(dt, .15f) / n; for (int i = 0; i < n; i++) { v += ((want - x) * w * w - v * 2 * damp * w) * h; x += v * h; } if (!(Mathf.Abs(x) < 1e4f)) { x = 0; v = 0; } return x; } }

    FolkAnim b; Acting me; Transform head, jaw; readonly Transform[] cheek = new Transform[2]; Vector3 jaw0; readonly Vector3[] cheek0 = new Vector3[2]; bool faced; AudioSource ear;
    Coil pit, yaw, rol, fwd, jawY, jawX; readonly Coil[] puff = new Coil[2]; int came = -9, side = 1, beats, shown = -1; Vector3 food; Sik sik; float gape, near, load, turn, swallow = -1, mood, sip, shiver, wide = 1, left; int moodFace = -1;
    [System.NonSerialized] public float tug, suck, blow; public bool Chewing => load > 0 || swallow >= 0; public bool Full => load > 1.25f; public float Load => load; public bool Quiet => !Chewing && moodFace < 0;

    public static Nyam Of(FolkAnim f) { if (!f) return null; var n = f.GetComponent<Nyam>(); if (n) return n; n = f.gameObject.AddComponent<Nyam>(); n.Bind(f); return n; }
    void Bind(FolkAnim f)
    {
        b = f; me = f.GetComponent<Acting>(); head = f.HeadBone; headAt = head ? head.localPosition : Vector3.zero; foreach (var t in f.GetComponentsInChildren<Transform>(true)) { if (t.name == "Jaw") jaw = t; else if (t.name == "CheekL") cheek[0] = t; else if (t.name == "CheekR") cheek[1] = t; } if (jaw) jaw0 = jaw.localPosition; for (int i = 0; i < 2; i++) if (cheek[i]) cheek0[i] = cheek[i].localPosition; faced = f.name == "boy" || jaw && f.GetComponentInParent<Toucher>(); if (!faced && Geurim.Get("Eolgul/" + f.name + "_a")) { faced = true; who = f.name; }
        ear = gameObject.AddComponent<AudioSource>(); ear.playOnAwake = false; ear.spatialBlend = 1; ear.minDistance = 2.5f; ear.maxDistance = 14; ear.rolloffMode = AudioRolloffMode.Linear;
    }

    // 입술 한가운데
    public Vector3 Lips => head.position + b.HeadTurn * new Vector3(0, .064f - .010f * jawY.x, .131f);
    public Vector3 Way => b.HeadTurn * Vector3.forward;
    // 매 화면. 입에 갈 끝이 지금 어디 있나. 가까워질수록 고개가 나가고 입이 벌어짐. big은 입 벌리는 크기
    public void Come(Vector3 at, float big = 1) { food = at; came = Time.frameCount; wide = big; }
    // 한입 물었음
    public void Bite(Sik k, float size = .7f) { sik = k; came = -9; gape = 0; if (load <= 0) { turn = -.35f; beats = 0; left = k.n; } else left = Mathf.Min(left + k.n * .6f, k.n * 1.6f); load = Mathf.Min(1.8f, load + size); swallow = -1; moodFace = -1; pit.v += 230 * k.hard; fwd.v += .10f; jawY.x = -.12f; jawY.v = 0; puff[side > 0 ? 0 : 1].v += 14; Snd(k.land, Mathf.Min(1, k.vol + .25f), Random.Range(.94f, 1.06f)); if (k.crumb > 0) Crumb(k, k.crumb, .7f); }
    // 물고 당기던 게 툭 끊어짐. 고개가 뒤로 튕김
    public void Snap(float k = 1) { tug = 0; pit.v -= 520 * k; fwd.v -= .55f * k; yaw.v += Random.Range(-120, 120) * k; Snd("툭", .5f, Random.Range(.9f, 1.15f)); }
    public void Look(int f, float sec) { moodFace = f; mood = sec; if (f == 6) { shiver = 1; Snd("쓰읍", .5f, 1); } else if (f == 7) Snd("하아", .5f, 1.1f); }
    public void Gulp(float vol = .5f) { Snd("꿀꺽", vol, Random.Range(.92f, 1.08f)); pit.v += 70; }
    public void Stop() { load = tug = suck = 0; swallow = -1; moodFace = -1; came = -9; }

    void Crumb(Sik k, int n, float v) { var p = Lips + Vector3.down * .012f; Ch.Spray(p, Way * .35f + Vector3.up * .25f * v, .38f * v, n, .0065f, .5f, k.tone, true); }
    // 여럿이 같이 먹으면 씹는 소리가 겹쳐서 지지직거림(2026-12-31 사용자). 이야기에서는 내 소리만 제대로 내고, 남들 것은 작게, 드문드문
    static float namT; bool Nam => Iyagi.one && Iyagi.me && Iyagi.me.act != me;
    void Snd(string n, float vol, float pitch) { if (Nam) { if (Mathf.Abs(Time.time - namT) < .55f) return; namT = Time.time; vol *= .30f; } else if (Iyagi.one) vol *= .55f; Sfx.nan?.Invoke("냠 " + n, vol); ear.pitch = pitch; ear.PlayOneShot(Sound(n), vol); }

    Vector3 headAt; bool odd;
    void LateUpdate()
    {
        float dt = Time.deltaTime; if (!head || dt <= 0) return; bool coming = came >= Time.frameCount - 1; float d = coming ? (food - Lips).magnitude : 9, n0 = coming ? Mathf.InverseLerp(.24f, .035f, d) : 0; near = Mathf.Lerp(near, n0, 1 - Mathf.Exp(-14 * dt)); float open = coming ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.18f, .62f, n0)) * wide : 0; gape = Mathf.MoveTowards(gape, open, dt * (open > gape ? 8 : 20));
        float pw = 11 * near * (1 - .45f * gape) - 7 * gape, yw = 0, rw = 0, fw = .030f * near, jy = gape, jx = 0; int f = -1; var pf = Vector2.zero; float hz = 3.4f, damp = .55f;
        if (coming) { var to = Quaternion.Inverse(b.HeadTurn) * (food - head.position); yw = Mathf.Clamp(Mathf.Atan2(to.x, Mathf.Max(.08f, to.z)) * Mathf.Rad2Deg, -22, 22) * near * .5f; }
        if (gape > .30f) f = 0;
        if (load > 0 && moodFace == 7) { float full = Mathf.Clamp(.38f + .62f * load, 0, 1.35f); pf[side > 0 ? 0 : 1] = full; f = 7; }
        else if (load > 0)
        {
            var k = sik; turn += dt / (k.beat * (load > 1.2f ? 1.25f : 1)); float u = Mathf.Clamp01(turn), lift = u < .44f ? Mathf.Sin(u / .44f * 1.571f) : u < .80f ? Mathf.Cos((u - .44f) / .36f * 1.571f) : 0, sq = Mathf.Exp(-Mathf.Max(0, turn < 0 ? 9 : u) * 7); if (turn < 0) lift = 0;
            if (turn >= 1)
            {
                turn = Random.Range(-.06f, .04f); beats++; left--; float went = load / Mathf.Max(1, left + 1); load -= went; Snd(k.chew, k.vol * Random.Range(.75f, 1.05f), k.pitch * Random.Range(.90f, 1.12f)); pit.v += 46 * k.hard; int i = side > 0 ? 0 : 1; puff[i].v += k.roll > 0 ? 0 : 9; if (k.crumb > 0 && beats < 4) Crumb(k, 2, .4f);
                if (k.roll > 0 || beats % 3 == 0 || Random.value < .12f) { side = -side; rol.v += side * 30; } if (left <= 0) { load = 0; swallow = 0; }
            }
            float full = Mathf.Clamp(.38f + .62f * load, 0, 1.35f); if (k.roll > 0) { float s = Mathf.Sin(Mathf.Clamp01(u) * 3.1416f); pf[side > 0 ? 0 : 1] = 1.05f; pf[side > 0 ? 1 : 0] = .25f * (1 - s); jx = side * .4f; } else { pf[side > 0 ? 0 : 1] = full * (1 + .20f * sq - .22f * lift); pf[side > 0 ? 1 : 0] = full * Mathf.Lerp(.30f, .95f, Mathf.InverseLerp(.8f, 1.5f, load)); jx = side * (.55f * Mathf.Sin(u * 6.2832f) + .25f); }
            jy = Mathf.Max(jy, lift * k.jaw * .52f); pw += -2.2f * lift * k.jaw + 1.5f; yw += side * 2.2f; rw += side * 3.2f; hz = 5; if (f < 0) f = side > 0 ? 2 : 3;
        }
        else if (swallow >= 0)
        {
            // 멈칫하고, 턱을 당기며 꿀꺽, 고개를 살짝 들며 숨
            float was = swallow; swallow += dt; f = f < 0 ? 5 : f; pw += swallow < .16f ? 2 : swallow < .30f ? 9 : -4; if (was < .17f && swallow >= .17f) Snd("꿀꺽", .5f, Random.Range(.92f, 1.08f)); if (swallow > .52f) { swallow = -1; if (sik.after >= 0) Look(sik.after, sik.after == 6 ? 1.0f : .9f); }
        }
        if (tug > 0) { f = 1; float s = Time.time * 31; pw = -13 * tug + 1.5f * Mathf.Sin(s * 1.3f) * tug; yw = 5 * tug * Mathf.Sin(s * .37f); rw = 6 * tug * Mathf.Sin(s * .29f + 1); fw = -.022f * tug; jy = 0; hz = 7; pf = Vector2.zero; }
        if (suck > 0) { f = 4; pf = Vector2.one * -.75f * suck; sip += dt; fw = .016f * suck; pw = 4 * suck; }
        if (blow > 0) pf = Vector2.Max(pf, Vector2.one * blow);      // 볼에 바람 넣고 참기
        if (moodFace >= 0)
        {
            mood -= dt; if (f < 0) f = moodFace; if (moodFace == 6) { shiver = Mathf.MoveTowards(shiver, 0, dt * 1.1f); yw += 5.5f * shiver * Mathf.Sin(Time.time * 52); pw -= 4; } else if (moodFace == 7) { pw -= 7; jy = .35f + .15f * Mathf.Sin(Time.time * 18); fw += .010f; } else if (moodFace >= 10) { pw -= 9; rw += 7 * Mathf.Sin(mood * 9); fw += .012f; } else if (moodFace == 8) { rw += 6 * Mathf.Sin(mood * 7); pw -= 3; } else if (moodFace == 9) { pw += 5; rw -= 7; yw += 2 * Mathf.Sin(Time.time * 40); } if (mood <= 0) moodFace = -1;
        }
        pit.To(pw, hz, damp, dt); yaw.To(yw, 3.6f, .6f, dt); rol.To(rw, 2.6f, .5f, dt); fwd.To(fw, 4, .6f, dt); jawY.To(jy, 11, .62f, dt); jawX.To(jx, 6, .6f, dt); for (int i = 0; i < 2; i++) puff[i].To(pf[i], 6.5f, .42f, dt);
        // 고개. 목은 살짝 늘어남
        var q = b.HeadTurn; var add = Quaternion.Euler(Mathf.Clamp(pit.x, -26, 26), Mathf.Clamp(yaw.x, -24, 24), Mathf.Clamp(rol.x, -14, 14)); head.localPosition = headAt; head.position += q * new Vector3(0, -.10f * Mathf.Abs(fwd.x), Mathf.Clamp(fwd.x, -.03f, .045f)); head.rotation = q * add * Quaternion.Inverse(q) * head.rotation; q = b.HeadTurn;
        if (!(head.position.sqrMagnitude < 1e9f)) { if (!odd) { odd = true; string c = ""; for (var x = head; x; x = x.parent) c += $"{x.name} {x.localPosition} {x.localRotation} {x.localScale}; "; Debug.LogError($"몸이 튐: speed {b.speed} dt {dt} pit {pit.x} fwd {fwd.x} | {c}"); } return; }
        if (jaw) { jaw.position = head.TransformPoint(jaw0) + q * new Vector3(.0062f * jawX.x, -.019f * Mathf.Clamp(jawY.x, -.3f, 1.2f), .0015f * jawX.x * jawX.x - .003f * jawY.x); }
        for (int i = 0; i < 2; i++) if (cheek[i]) { float s = i == 0 ? 1 : -1, p = Mathf.Clamp(puff[i].x, -1.1f, 1.7f); cheek[i].position = head.TransformPoint(cheek0[i]) + q * new Vector3(s * .0125f, -.0010f, .0105f) * p; cheek[i].localScale = Vector3.one * (1 + .16f * Mathf.Max(0, p)); }
        if (faced && f != shown) { shown = f; b.Over(f < 0 ? null : Face(f)); }
    }
    void OnDisable() { if (b) b.Over(null); shown = -1; }

    // ── 소리 ── 입안에서 나는 것이라 먹먹하고 가까움
    public static AudioClip Sori(string n) => Sound(n); static AudioClip Sound(string n)
    {
        if (Sfx.Jin(n) is var jn && jn) return jn;      // 진짜로 씹는 소리(sori/jin). 없는 것만 계산
        float lo = 0, lo2 = 0, amp = 0, ph = 0; float N(System.Random r) => (float)r.NextDouble() * 2 - 1; float Low(float x, float k) { lo += (x - lo) * k; return lo; } float Low2(float x, float k) { lo2 += (x - lo2) * k; return lo2; } float Bell(float t, float at, float w) => Mathf.Exp(-(t - at) * (t - at) / (w * w)); const float T = 6.2832f;
        switch (n)
        {
            case "와작": return Sfx.New("nyam" + n, .26f, (t, r) => { if (r.NextDouble() < .020 * Mathf.Exp(-t * 9)) amp = .5f + .5f * (float)r.NextDouble(); amp *= .965f; float x = N(r); return (x - Low(x, .30f)) * amp * .95f + Low2(x, .10f) * 1.7f * Mathf.Exp(-t * 34) + Mathf.Sin(T * (210 * t - 260 * t * t)) * .35f * Mathf.Exp(-t * 48); });
            case "바삭": return Sfx.New("nyam" + n, .13f, (t, r) => { if (r.NextDouble() < .016 * Mathf.Exp(-t * 16)) amp = .35f + .5f * (float)r.NextDouble(); amp *= .960f; float x = N(r); return (Low(x, .55f) - Low2(x, .10f)) * amp * 1.15f + Mathf.Sin(T * 150 * t) * .22f * Mathf.Exp(-t * 60); });
            case "오독": return Sfx.New("nyam" + n, .15f, (t, r) => { float x = N(r); float a = Mathf.Exp(-t * 60) + .7f * (t > .045f ? Mathf.Exp(-(t - .045f) * 75) : 0); return Low(x, .28f) * 1.7f * a + Mathf.Sin(T * 330 * t) * .30f * a + Mathf.Sin(T * 720 * t) * .10f * a; });
            case "아작": return Sfx.New("nyam" + n, .30f, (t, r) => { if (r.NextDouble() < .014 * Mathf.Exp(-t * 7)) amp = .5f + .5f * (float)r.NextDouble(); amp *= .945f; float x = N(r); return (x - Low(x, .5f)) * amp * .9f + (Mathf.Sin(T * 1900 * t) * .10f + Mathf.Sin(T * 2870 * t) * .06f) * Mathf.Exp(-t * 26) + Low2(x, .14f) * 1.8f * Mathf.Exp(-t * 40); });
            case "짭": return Sfx.New("nyam" + n, .17f, (t, r) => { float x = N(r), u = t / .17f; float open = Bell(t, .012f, .008f) + .8f * Bell(t, .105f, .022f); return (Low(x, .22f) - Low2(x, .04f)) * 1.9f * open + Mathf.Sin(T * (240 + 500 * u) * t) * .13f * Bell(t, .10f, .018f); });
            case "쪽": return Sfx.New("nyam" + n, .16f, (t, r) => { ph += (500 + 1500 * Mathf.Pow(t / .16f, 2)) / 44100f; return (N(r) - Low(N(r), .3f)) * .30f * Bell(t, .07f, .030f) + Mathf.Sin(T * ph) * .30f * Bell(t, .115f, .012f); });
            case "또각": return Sfx.New("nyam" + n, .07f, (t, r) => (Mathf.Sin(T * 2350 * t) * .30f + Mathf.Sin(T * 3920 * t) * .16f) * Mathf.Exp(-t * 120) + Low(N(r), .4f) * .5f * Mathf.Exp(-t * 200));
            case "꿀꺽": return Sfx.New("nyam" + n, .30f, (t, r) => { float a = Bell(t, .055f, .022f), c = Bell(t, .165f, .034f); ph += (170 + 120 * a + 210 * Mathf.Clamp01((t - .12f) * 9)) / 44100f; return Mathf.Sin(T * ph) * (.55f * a + .75f * c) + Low(N(r), .06f) * 1.2f * (a + c); });
            case "툭": return Sfx.New("nyam" + n, .09f, (t, r) => Low(N(r), .45f) * 1.4f * Mathf.Exp(-t * 130) + Mathf.Sin(T * (420 * t - 1500 * t * t)) * .5f * Mathf.Exp(-t * 60));
            case "쓰읍": return Sfx.New("nyam" + n, .50f, (t, r) => { float x = N(r), u = t / .50f; return (x - Low(x, .62f)) * .55f * Mathf.Sin(Mathf.Clamp01(u) * 3.1416f) * (.8f + .2f * Mathf.Sin(T * 23 * t)); });
            case "하아": return Sfx.New("nyam" + n, .60f, (t, r) => { float x = N(r), u = t / .60f; return (Low(x, .16f) - Low2(x, .03f)) * 1.1f * Mathf.Pow(Mathf.Sin(Mathf.Clamp01(u) * 3.1416f), 1.4f) * (.7f + .3f * Mathf.Sin(T * 5.2f * t)); });
        }
        return Sfx.Clip(n);
    }
}

// 베어 문 자국. 음식에 붙이면 문 자리마다 이빨 모양으로 파이고 속살이 보임. 물건은 줄이지 않고 셰이더가 도려냄
public class Ip
{
    static Shader sh; readonly Material[] mats; readonly Vector4[] at = new Vector4[32]; int n; readonly Transform t; readonly List<Renderer> rs = new List<Renderer>(); readonly List<Material> old = new List<Material>(); static readonly int At = Shader.PropertyToID("_Bites"), Num = Shader.PropertyToID("_Num");
    public Ip(Transform food, Color inside, float grain = .5f, float gloss = -1)
    {
        t = food; if (!sh) sh = Resources.Load<Shader>("Nyam/Bite"); var l = new List<Material>(); foreach (var r in food.GetComponentsInChildren<Renderer>(true)) { var o = r.sharedMaterial; rs.Add(r); old.Add(o); var m = new Material(sh); if (o.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", o.GetTexture("_BaseMap")); if (o.HasProperty("_BaseColor")) m.SetColor("_BaseColor", o.GetColor("_BaseColor")); m.SetFloat("_Gloss", gloss >= 0 ? gloss : o.HasProperty("_Smoothness") ? o.GetFloat("_Smoothness") : .4f); m.SetColor("_In", inside); m.SetFloat("_Grain", grain); r.sharedMaterial = m; l.Add(m); }
        mats = l.ToArray(); Push();
    }
    // at은 문 자리(세상), way는 이가 들어간 쪽, r은 한입 크기. 위아래 이가 만난 자리라 물결처럼 셋이 겹침
    public void Bite(Vector3 p, Vector3 way, Vector3 across, float r)
    {
        across = across.normalized; way = way.normalized; Put(p, r); for (int i = -1; i <= 1; i++) Put(p + across * r * .62f * i + way * r * (.42f - .16f * Mathf.Abs(i)), r * .56f);
    }
    void Put(Vector3 p, float r) { if (n >= 32) { for (int i = 1; i < 32; i++) at[i - 1] = at[i]; n = 31; } var q = t.InverseTransformPoint(p); at[n++] = new Vector4(q.x, q.y, q.z, r); Push(); }
    // 먹힌 자리를 통째로 다시 적음. xyz는 물건 안 자리, w는 크기(세상 미터)
    public void Geuri(IList<Vector4> p) { n = Mathf.Min(32, p.Count); for (int i = 0; i < n; i++) at[i] = p[i]; Push(); }
    // 재질에 적으면 한꺼번에 그릴 때 딴 음식이랑 자국이 섞여서, 그릴 것마다 따로 적음
    static MaterialPropertyBlock b; void Push() { b ??= new MaterialPropertyBlock(); foreach (var r in rs) if (r) { r.GetPropertyBlock(b); b.SetVectorArray(At, at); b.SetFloat(Num, n); r.SetPropertyBlock(b); } }
    // 다 먹었으면 원래 재질로
    public void Back() { for (int i = 0; i < rs.Count; i++) if (rs[i]) { rs[i].sharedMaterial = old[i]; rs[i].SetPropertyBlock(null); } foreach (var m in mats) if (m) Object.Destroy(m); }
}
