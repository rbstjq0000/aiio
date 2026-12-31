using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 방을 어둡게 함. k가 1이면 깜깜. 형광등, 해, 튕긴 빛, 비침, 창밖, 사람 색을 한꺼번에 줄임. 켜기 전 값은 적어 뒀다가 돌려놓음
public class Bam : MonoBehaviour
{
    static Bam one; public static float K { get; private set; } Volume v; ColorAdjustments ca; Light[] lamps; float[] was; float refl, sky0; Material sky; ReflectionProbe box; float box0; readonly System.Collections.Generic.List<(Material m, Color c)> glow = new System.Collections.Generic.List<(Material, Color)>(); static readonly int Ex = Shader.PropertyToID("_Exposure"), Em = Shader.PropertyToID("_EmissionColor");
    public static void Set(float k, float left = .10f, float stop = 0)      // left 사람이 얼마나 보이나, stop 화면을 몇 단계 더 어둡게
    {
        if (!one) { if (k <= 0) return; one = new GameObject("깜깜").AddComponent<Bam>(); one.Make(); } K = k = Mathf.Clamp01(k); one.v.weight = k; one.ca.postExposure.Override(stop); for (int i = 0; i < one.lamps.Length; i++) if (one.lamps[i]) one.lamps[i].intensity = one.was[i] * (1 - k);
        RenderSettings.reflectionIntensity = one.refl * Mathf.Lerp(1, .06f, k); if (one.box) one.box.intensity = one.box0 * Mathf.Lerp(1, .06f, k); if (one.sky) one.sky.SetFloat(Ex, one.sky0 * Mathf.Lerp(1, .05f, k)); foreach (var (m, c) in one.glow) m.SetColor(Em, c * Mathf.Lerp(1, .004f, k)); Shader.SetGlobalVector("_Dark", new Vector4(left * .72f, left * .88f, left * 1.35f, k)); if (k <= 0) Torch(Vector3.zero, Vector3.forward, 0);
    }
    // 사람 얼굴에 닿는 손전등 빛. cone은 -1이면 사방, 1에 가까우면 좁음
    public static void Torch(Vector3 p, Vector3 dir, float w, float cone = .8f) { Shader.SetGlobalVector("_Torch", new Vector4(p.x, p.y, p.z, w)); Shader.SetGlobalVector("_TorchDir", new Vector4(dir.x, dir.y, dir.z, cone)); }
    void Make()
    {
        v = gameObject.AddComponent<Volume>(); v.isGlobal = true; v.priority = 25; v.weight = 0; var pr = ScriptableObject.CreateInstance<VolumeProfile>(); v.profile = pr; pr.Add<ProbeVolumesOptions>().intensityMultiplier.Override(.045f); ca = pr.Add<ColorAdjustments>(); ca.colorFilter.Override(new Color(.86f, .93f, 1.10f)); ca.saturation.Override(-8);
        lamps = System.Array.FindAll(FindObjectsByType<Light>(FindObjectsSortMode.None), l => l.enabled || l.name == "알전구"); was = System.Array.ConvertAll(lamps, l => l.intensity); refl = RenderSettings.reflectionIntensity; box = FindAnyObjectByType<ReflectionProbe>(); if (box) box0 = box.intensity; if (RenderSettings.skybox) { sky = RenderSettings.skybox = new Material(RenderSettings.skybox); sky0 = sky.HasFloat(Ex) ? sky.GetFloat(Ex) : 1; }
        foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) if (ms[i] && ms[i] != Stuff.One.quilt && ms[i].IsKeywordEnabled("_EMISSION") && ms[i].HasColor(Em)) { var m = ms[i]; if (!glow.Exists(g => g.m == m)) glow.Add((m, m.GetColor(Em))); } }
    }
    void OnDestroy() { foreach (var (m, c) in glow) if (m) m.SetColor(Em, c); Shader.SetGlobalVector("_Dark", Vector4.zero); Shader.SetGlobalVector("_Torch", Vector4.zero); K = 0; }
}

// 화면을 잠깐 덮음. 자리를 옮기거나 불을 끌 때
public class Kkam : MonoBehaviour
{
    static UnityEngine.UI.Image dark; public static float A { set { if (!dark) { var c = new GameObject("덮개").AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 9; dark = new GameObject("어둠").AddComponent<UnityEngine.UI.Image>(); dark.transform.SetParent(c.transform, false); dark.raycastTarget = false; var r = dark.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; } dark.color = new Color(.05f, .05f, .09f, value); dark.enabled = value > 0; } }
}

// 소리에 선풍기 날개 지나가는 만큼 끊김을 넣음. 날개랑 같은 박자
public class Teol : MonoBehaviour { public volatile float hz, depth; double ph; float rate; void Awake() => rate = AudioSettings.outputSampleRate; void OnAudioFilterRead(float[] d, int ch) { float h = hz, k = depth; for (int i = 0; i < d.Length; i += ch) { ph += h / rate; if (ph > 1) ph -= 1; float s = .5f + .5f * Mathf.Sin((float)ph * 6.2831853f), g = 1 - k * (1 - s * s * (3 - 2 * s)); for (int c = 0; c < ch; c++) d[i + c] *= g; } } }

// 선풍기. 피아노 단추(정지, 미풍, 약풍, 강풍)를 누르고, 머리가 돌아가면 얼굴도 따라가며 "아~". 켜 두고 가도 돌고, 앞을 지나가면 머리카락이 날림
public class Seon : Ch
{
    Transform head, wing, disc, hair0; readonly Transform[] key = new Transform[4]; readonly Vector3[] keyAt = new Vector3[4]; int gear; bool turning; float spin, ang, yaw, way = 1, near, run; AudioSource hum, voice, talkv; Teol cut, cut2; bool said; Transform skull; FolkAnim boy; float blow, clock; readonly LineRenderer[] tape = new LineRenderer[2]; readonly Vector3[,] tp = new Vector3[2, 9], tv = new Vector3[2, 9];
    static readonly float[] Rps = { 0, 4.6f, 6.4f, 8.6f }; static readonly string[] Gear = { "정지", "미풍", "약풍", "강풍" }; Vector3 Hub => head.TransformPoint(0, 0, .05f); Vector3 Wind => head.forward;

    void Start()
    {
        var base_ = Chu("fanb", transform); var f = base_.GetComponent<MeshFilter>(); var full = f.sharedMesh; bool Key(Vector3 c, int i) => c.y > .0655f && c.z > .114f && c.z < .156f && Mathf.Abs(-c.x - (-.072f + i * .048f)) < .021f; f.sharedMesh = Stuff.Cut(full, c => { for (int i = 0; i < 4; i++) if (Key(c, i)) return false; return true; });
        for (int i = 0; i < 4; i++) { int k = i; key[i] = Chu("fanb", transform); key[i].name = "단추 " + Gear[i]; key[i].GetComponent<MeshFilter>().sharedMesh = Stuff.Cut(full, c => Key(c, k)); keyAt[i] = new Vector3(-(-.072f + i * .048f), .084f, .137f); }
        var neck = new GameObject("목").transform; neck.SetParent(transform, false); neck.localPosition = new Vector3(0, .72f, -.03f); head = Chu("fanh", neck); head.localPosition = new Vector3(0, 0, .06f); wing = Chu("fanw", head); wing.localPosition = new Vector3(0, 0, .012f);
        disc = Lump(new Color32(70, 140, 205, 255), new Vector3(.335f, .001f, .335f), true, .3f, head); disc.localRotation = Quaternion.Euler(90, 0, 0); disc.localPosition = new Vector3(0, 0, .012f); var m = new Material(Stuff.One.filmMat); m.SetColor("_BaseColor", new Color(.25f, .52f, .80f, .30f)); disc.GetComponent<Renderer>().sharedMaterial = m; disc.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        hum = Loop(Sfx.New("선풍기 바람", 2, (t, r) => { float x = Rnd(r); w1 += (x - w1) * .09f; w2 += (w1 - w2) * .02f; return (w1 - w2) * 1.1f * (.78f + .22f * Sin(19, t)) + Sin(120, t) * .05f + Sin(60, t) * .05f + Sin(240, t) * .015f; })); hum.minDistance = .9f; hum.maxDistance = 8; hum.Play();
        AudioSource Mouth(out Teol c) { var g = new GameObject("선풍기 목소리"); g.transform.SetParent(transform, false); g.transform.localPosition = new Vector3(0, .7f, .3f); var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = .3f; c = g.AddComponent<Teol>(); return a; }
        voice = Mouth(out cut); voice.clip = Voice("길게", 3, 296, 0, 0, true); voice.loop = true; voice.volume = 0; talkv = Mouth(out cut2);
        for (int i = 0; i < 2; i++) { var g = new GameObject("비닐 끈"); g.transform.SetParent(transform, false); var l = tape[i] = g.AddComponent<LineRenderer>(); l.positionCount = 9; l.widthMultiplier = .0045f; l.sharedMaterial = Stuff.One.Plain(i == 0 ? new Color32(232, 72, 72, 255) : new Color32(250, 246, 236, 255), .5f); l.numCornerVertices = 2; for (int j = 0; j < 9; j++) tp[i, j] = Knot(i) + Vector3.down * j * .021f; }
        Wall(transform.position + Vector3.up * .45f, new Vector3(.34f, .9f, .36f), transform.eulerAngles.y); boy = Chueok.boy.body; skull = Head(boy); near = .75f;
    }
    static float w1, w2; Vector3 Knot(int i) => head.TransformPoint(i == 0 ? -.10f : .07f, i == 0 ? -.115f : -.135f, .088f);

    void Update()
    {
        if (!head) return; float d = Mathf.Min(dt, .05f); clock += d; spin = Mathf.MoveTowards(spin, Rps[gear], d * (gear == 0 ? 1.5f : 4.2f)); ang = Mathf.Repeat(ang + spin * 360 * d, 360); wing.localRotation = Quaternion.Euler(0, 0, -ang); disc.gameObject.SetActive(spin > 2.2f); float k = spin / Rps[3]; hum.volume = Mathf.Pow(k, .8f) * .34f; hum.pitch = .66f + .42f * k;
        if (turning && gear > 0 && !hold) { yaw += way * 11.5f * d; if (Mathf.Abs(yaw) > 40) { yaw = 40 * Mathf.Sign(yaw); way = -way; } } head.parent.localRotation = Quaternion.Euler(0, yaw, 0); head.parent.localPosition = new Vector3(0, .72f + .0006f * k * Mathf.Sin(clock * 90), -.03f);
        for (int i = 0; i < 4; i++) { var p = key[i].localPosition; p.y = Mathf.MoveTowards(p.y, i == gear && i > 0 || press == i ? -.0085f : 0, d * .16f); key[i].localPosition = p; }
        // 바람이 머리에 닿는 만큼 머리카락이 날림
        var h = skull.position + skull.up * .1f; h = boy.Mouth + Vector3.up * .08f - boy.transform.forward * .06f; var q = h - Hub; float far = q.magnitude; blow = Mathf.Lerp(blow, k * Mathf.Exp(-Mathf.Pow(Vector3.Angle(q, Wind) / 21, 2)) * Mathf.Clamp01(1.9f - far * 1.05f), 1 - Mathf.Exp(-7 * d)); Shader.SetGlobalVector("_Wind", new Vector4(h.x, h.y, h.z, blow)); var w = Wind; Shader.SetGlobalVector("_WindDir", new Vector4(w.x, w.y, w.z, clock)); Strings(d, k);
    }
    void OnDestroy() => Shader.SetGlobalVector("_Wind", Vector4.zero);
    // 앞망에 묶어 둔 비닐 끈
    void Strings(float d, float k)
    {
        for (int i = 0; i < 2; i++)
        {
            tp[i, 0] = Knot(i); for (int j = 1; j < 9; j++) { float n = Mathf.PerlinNoise(clock * 7 + i * 5, j * .45f - clock * 4) - .5f, n2 = Mathf.PerlinNoise(j * .5f - clock * 5, clock * 6 + i * 9) - .5f; tv[i, j] += (Vector3.down * 6 + Wind * k * 34 + (head.up * n + head.right * n2) * k * 60) * d; tv[i, j] *= Mathf.Exp(-(3 + 4 * k) * d); tp[i, j] += tv[i, j] * d; }
            for (int n = 0; n < 4; n++) for (int j = 1; j < 9; j++) { var e = tp[i, j] - tp[i, j - 1]; tp[i, j] = tp[i, j - 1] + e.normalized * .021f; } for (int j = 0; j < 9; j++) { if (d > 0 && j > 0) tv[i, j] = Vector3.ClampMagnitude(tv[i, j], 2.4f); tape[i].SetPosition(j, tp[i, j]); }
        }
    }

    bool hold; int press = -1; float turn, breath = 1, lit, tone = 1;
    static readonly Acting.Pose Front = new Acting.Pose().Hip(0, -.315f, 0, 10).Back(6, 0, 0, 4, 0, 0).Head(-2).Hand(.14f, .30f, .12f, -.14f, .30f, .12f).Elbow(1.2f, 1.2f, .4f, .4f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78),
        Close = new Acting.Pose().Hip(0, -.315f, .06f, 19).Back(10, 0, 0, 6, 0, 0).Head(-10).Hand(.15f, .27f, .20f, -.15f, .27f, .20f).Elbow(1.2f, 1.2f, .4f, .4f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78),
        Down = new Acting.Pose().Hip(0, -.325f, .04f, 34).Back(18, 0, 0, 12, 0, 0).Head(-22).Hand(.10f, .20f, .32f, -.14f, .20f, .20f).Elbow(1.1f, 1.2f, .3f, .4f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78);
    Vector3 Spot(float a, float gap) => transform.TransformPoint(Quaternion.Euler(0, a, 0) * new Vector3(0, 0, gap) + new Vector3(0, 0, -.03f));
    void Move(float a, float gap, float k) { var p = Spot(a, gap); p.y = T.position.y; T.position = Vector3.Lerp(T.position, p, k); var c = transform.TransformPoint(0, 0, -.03f) - T.position; c.y = 0; T.rotation = Quaternion.Slerp(T.rotation, Quaternion.LookRotation(c), k); }
    void Eye(float k) { var c = transform.TransformPoint(0, .66f, .25f); var p = transform.TransformPoint(.98f, .86f, -.02f); var a = Quaternion.AngleAxis(turn * .35f, Vector3.up); t.cam.shot = new Pose(p, Quaternion.LookRotation(c + a * (transform.forward * .06f) - p)); t.cam.shotFov = Mathf.Lerp(44, 38, k); t.cam.shooting = true; t.talk.low = true; }

    IEnumerator Press(int g)
    {
        press = g; me.Go(Down, 3.4f); near = .74f; yield return Over(.2f, u => { Move(turn, .74f, u); Eye(0); }); var at = transform.TransformPoint(keyAt[g] + Vector3.up * .012f + Vector3.forward * .004f); yield return Hand(at + Vector3.up * .03f, .26f); yield return Over(.07f, u => me.reach = Vector3.Lerp(at + Vector3.up * .03f, at - Vector3.up * .008f, u)); Snd("tagak", .8f, .92f + g * .06f); Snd("tok", .25f, 1.6f); bool was = gear > 0; gear = g; if (g == 0 && was) Snd("click", .4f, .7f); yield return W(.08f); press = -1; yield return Drop(.18f); me.Go(Front, 3); Hints();
    }
    // 목 뒤 꼭지. 누르면 돌고 뽑으면 멈춤
    IEnumerator Knob() { me.Go(Front, 3); var at = head.TransformPoint(0, .075f, -.10f); yield return Hand(at + Vector3.up * .05f, .28f); yield return Over(.08f, u => me.reach = Vector3.Lerp(at + Vector3.up * .05f, at + Vector3.up * .02f, u)); Snd("tagak", .5f, turning ? 1.4f : 1.2f); turning = !turning; yield return Drop(.2f); if (turning && !told) { told = true; Goal("선풍기", "초", 5, 8, 12); } Hints(); }
    bool told; void Hints() { if (!said) t.talk.Hint("왼쪽 단추 꾹", "아~", "Space", "말하기", "Esc", "그만"); else t.talk.Hint("E", gear == 3 ? "끄기" : Gear[gear + 1], "Q", turning ? "고정" : "회전", "Esc", "그만"); }

    protected override IEnumerator Do()
    {
        me.Go(Front, 3); t.cam.near = 1; turn = yaw * .5f; yield return Over(.4f, u => { Move(turn, .68f, Ease(u)); Eye(0); }); breath = 1; tone = 1; Hints(); float s = 0, held = 0, lost = 0; bool on = false; voice.Play(); voice.volume = 0; if (gear == 0) yield return Press(1); int script = 0; float wait = 0;
        while (true)
        {
            yield return null; s += dt; var m = Pad.Stroke(); bool hit = Pad.Hit && !Pad.Fire; float side = Vector3.Dot(Flat(new Vector2(m.x, 0)), -transform.right); float mv = Vector3.Dot(Flat(Pad.Move), -transform.right);
            if (Robot) { turn = Mathf.Lerp(turn, yaw + 5 * Mathf.Sin(s * 2), 1 - Mathf.Exp(-6 * dt)); hit = s > 1 && s % 3.4f < 2.6f; tone = 1 + .22f * Mathf.Sin(s * 2.4f); wait += dt; } else { turn = Mathf.Clamp(turn - side * 260 - mv * 46 * dt, -52, 52); tone = Mathf.Clamp(tone + m.y * 1.6f, .72f, 1.55f); if (!hit) tone = Mathf.Lerp(tone, 1, 1 - Mathf.Exp(-2 * dt)); }
            // 얼굴이 바람 한가운데 있을수록 목소리가 잘게 끊김
            float off = Mathf.Abs(turn - yaw), k = spin / Rps[3], inside = Mathf.Exp(-off * off / 190) * Mathf.Clamp01(spin / 3); if (hit && breath > .12f && !on) { on = true; if (!said) { said = true; Hints(); Say("아~~~"); } me.Go(Close, 3.2f); } if (!hit || breath <= 0) { if (on) { on = false; me.Go(Front, 2.6f); if (breath <= 0) { Say("헥, 어지러워.", "헥, 덕배는 더 오래 하던데.", "헥, 한 번만 더 해야지."); b.arms = .1f; } if (held > 3 && turning) Beat("선풍기", held, false, "초", 5, 8, 12); held = 0; } }
            breath = Mathf.Clamp01(breath + (on ? -1 / 13f : .7f) * dt); near = Mathf.Lerp(near, (on ? .585f : .68f) + .07f * Mathf.Clamp01((off - 8) / 30), 1 - Mathf.Exp(-5 * dt)); Move(turn, near, 1 - Mathf.Exp(-13 * dt)); lit = Mathf.Lerp(lit, on ? 1 : 0, 1 - Mathf.Exp(-3 * dt)); Eye(lit);
            if (on && inside > .35f) { held += dt; lost = 0; } else if (on) { lost += dt; if (lost > .5f) { if (held > 3 && turning) Beat("선풍기", held, false, "초", 5, 8, 12); held = 0; } }
            voice.volume = Mathf.Lerp(voice.volume, on ? .42f * (.55f + .45f * Mathf.Min(1, breath * 4)) : 0, 1 - Mathf.Exp(-18 * dt)); voice.pitch = tone * (1 - .05f * (1 - breath)); cut.hz = cut2.hz = spin * 3; cut.depth = cut2.depth = .94f * inside; me.shake = on ? .001f + .002f * inside : 0; me.Face(on ? 2 : blow > .5f ? 1 : 0); b.lean = 0;
            if (Pad.Tap || Robot && script == 0 && s > 4.2f) { if (Robot) script = 1; yield return Chat(inside); Hints(); }
            if (Pad.Use || Robot && script == 1 && s > 7.5f) { if (Robot) script = 2; on = false; voice.volume = 0; me.Face(0); yield return Press((gear + 1) % 4); } else if (Pad.Again || Robot && script == 2 && s > 9) { if (Robot) script = 3; on = false; voice.volume = 0; me.Face(0); yield return Knob(); } if (s > .4f && Pad.Back || Robot && s > 19) break;
        }
        voice.Stop(); me.Face(0); me.shake = 0; t.talk.Hint(); Unshot(); me.Go(Acting.Stand, 2.8f); var a = T.position; var e = stand; e.y = a.y; yield return Over(.4f, u => T.position = Vector3.Lerp(a, e, Ease(u))); me.Off();
    }
    // 바람에 대고 말하기. 외계인 목소리가 됨
    IEnumerator Chat(float inside)
    {
        voice.volume = 0; me.Go(Close, 3.2f); var say = Next(); t.talk.Tell(Head(b), say, true); float len = global::Voice.Say(talkv, say, .92f, .75f), s = 0; while (s < len + .15f) { yield return null; s += dt; Move(turn, near = Mathf.Lerp(near, .585f + .07f * Mathf.Clamp01((Mathf.Abs(turn - yaw) - 8) / 30), .2f), 1 - Mathf.Exp(-13 * dt)); if (turning && Robot) turn = Mathf.Lerp(turn, yaw, .2f); cut2.depth = .94f * Mathf.Exp(-Mathf.Pow(turn - yaw, 2) / 190) * Mathf.Clamp01(spin / 3); me.Face(Mathf.Repeat(s, .22f) < .12f ? 2 : 0); Eye(1); } me.Face(0); me.Go(Front, 2.6f);
        string Next() { line = (line + 1) % Lines.Length; return Lines[line]; }
    }
    static int line = -1; static readonly string[] Lines = { "나는 외계인이다.", "지구인들은 들어라.", "숙제를 다 없애라.", "누나 방구쟁이.", "엄마 천 원만.", "내일 학교 가지 마라." };
}
