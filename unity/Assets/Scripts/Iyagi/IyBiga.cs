using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 비 오는 날 집. 비, 현관문이랑 구멍, 신발 벗고 들어오기, 집 게임기 손님. 정전부터는 IyJeong.cs
// 명령은 Biga 하나로 들어옴(IyNori 끝에서 넘김). 자리는 집 장면 유니티 좌표
public partial class Iyagi
{
    IEnumerator Biga(string k, string[] a, string r)
    {
        known = true; string A(int n) => n < a.Length ? a[n] : ""; float X(int n) => F(A(n)); bool off = A(0) == "끝";
        switch (k)
        {
            case "비": if (!gat) Bi(A(0) == "" ? 1 : X(0)); return null; case "비소리": BiSori(.55f); return null; case "현관": if (!gat) Hyeongwan(a); return null;
            case "뒹굴": if (off) DwinggulEnd(); else dwing = StartCoroutine(Dwinggul()); return null; case "마시기": return Masigi(A(0) == "꿀꺽"); case "티비": return Tibi(A(0));
            case "문앞": return Munap(); case "밖": Bakk(A(0), A(1), A(2), A(3)); return null; case "구멍": if (off) { GumeongEnd(); eye.End(); } else Gumeong(A(0)); return null; case "기다려": return Araebogi(X(1));
            case "문열기": return Munyeolgi(A(0)); case "문닫기": return Mundatgi(); case "들어와": case "들어와~": Deureo(a, k == "들어와"); return null; case "나가": return Nagada(Find(A(0))); case "나가~": { var b = Find(A(0)); if (b) StartCoroutine(Nagada(b)); return null; }
            case "게임기" when IyTest_: if (A(0) == "덕순") Set("들통", picks++ % 2); play_ += A(0) switch { "배우기" => 60, "손님" => 45, "덕순진짜" => 14, "덕순" => 35, _ => 0 }; if (A(0) is "배우기" or "손님" or "덕순진짜" or "덕순" or "기다려" or "툭") return null; return Geimgi(a);
            case "게임기": return Geimgi(a); case "컷티비": eye.Fix(new Vector3(-.80f, 1.02f, .44f), new Vector3(1.68f, .775f, .47f), 24); return null;
            case "가리켜": return Garikyeo(Find(A(0)), new Vector3(X(1), X(2), X(3))); case "신남": case "만세": if (off) SinnamEnd(k); else Sinnam(k, a); return null; case "웃음참기": StartCoroutine(Useum()); return null;
        }
        return Jeong(k, a);
    }

    // ── 비 ── k는 바깥이 얼마나 밝은가. 1이면 비 오는 낮, .6이면 저녁
    void Bi(float k)
    {
        kept.RemoveAll(t => t is Geim); if (!nuk) NukMake(); nK = -1; float Kk(float a) => Mathf.Lerp(.30f, 1, k) * a; if (nSun) { nSun.intensity = nI * Nt("비해", 0) * k; nSun.color = new Color(.80f, .88f, .97f); }
        if (nSky) { nSky.SetColor("_Top", new Color(.47f, .51f, .57f) * Kk(1)); nSky.SetColor("_Mid", new Color(.62f, .66f, .70f) * Kk(1)); nSky.SetColor("_Low", new Color(.70f, .72f, .74f) * Kk(1)); nSky.SetColor("_SunCol", Color.black); nSky.SetFloat("_Exposure", nEx * Nt("비하늘", .80f)); }
        var g = new Color(.52f, .56f, .62f) * Kk(1); RenderSettings.ambientSkyColor = Color.Lerp(nA, g, .75f); RenderSettings.ambientEquatorColor = Color.Lerp(nB, g * .86f, .75f); RenderSettings.ambientGroundColor = Color.Lerp(nD, g * .62f, .75f); RenderSettings.fogColor = new Color(.64f, .68f, .72f) * Kk(1) * Nt("비안개빛", 1); RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = Nt("비안개", .042f); RenderSettings.reflectionIntensity = nRefl * .70f * Kk(1); if (nR) nR.intensity = nBox * .70f * Kk(1);
        nPv.intensityMultiplier.Override(Nt("비벽", .62f) * Mathf.Lerp(.72f, 1, k)); nCa.colorFilter.Override(Color.Lerp(new Color(1.02f, .985f, .93f), new Color(.945f, .975f, 1.02f), k)); nCa.postExposure.Override(Nt("비노출", .04f)); foreach (var (l, i) in nLamp) if (l) l.intensity = i * Nt("비등", 1.45f) * Mathf.Lerp(1.4f, 1, k);
        Shader.SetGlobalFloat("_Flat", .85f); Shader.SetGlobalVector("_Dark", new Vector4(Mathf.Lerp(.95f, .90f, k), Mathf.Lerp(.91f, .925f, k), Mathf.Lerp(.86f, .965f, k), 1)); Bitjul(nuk.transform, new Vector3(0, 4.6f, 4.9f), new Vector3(7.5f, .1f, 2.4f), 420 * Mathf.Lerp(.5f, 1, k)); BiSori(.34f);
    }
    void Bitjul(Transform up, Vector3 c, Vector3 size, float rate)
    {
        var o = new GameObject("빗줄기"); o.SetActive(false); o.transform.SetParent(up, false); o.transform.position = c; var p = o.AddComponent<ParticleSystem>(); var m = p.main; m.loop = true; m.prewarm = true; m.startSpeed = 0; m.startLifetime = .72f; m.startSize = new ParticleSystem.MinMaxCurve(.010f * Nt("빗발", 1), .020f * Nt("빗발", 1)); m.startColor = new Color(.92f, .95f, 1, Nt("빗빛", .55f)); m.maxParticles = 1200; m.simulationSpace = ParticleSystemSimulationSpace.World;
        var e = p.emission; e.rateOverTime = rate; var s = p.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = size; var v = p.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = .5f; v.y = -8.6f; v.z = 0; var q = o.GetComponent<ParticleSystemRenderer>(); q.sharedMaterial = Bibang.Mul(); q.renderMode = ParticleSystemRenderMode.Stretch; q.velocityScale = .036f; q.lengthScale = 1; q.shadowCastingMode = ShadowCastingMode.Off; q.maxParticleSize = .2f; o.SetActive(true); p.Play();
    }
    AudioSource Garak(string n, AudioClip c, float v) { var a = new GameObject(n).AddComponent<AudioSource>(); left.Add(a.gameObject); a.clip = c; a.loop = true; a.volume = v; a.spatialBlend = 0; a.Play(); return a; }
    AudioSource bi_; void BiSori(float v)
    {
        if (Sfx.Ham("비") is var jin && jin) v = Mathf.Min(1, v * 1.5f); if (bi_) { bi_.volume = v; return; } if (jin) { bi_ = Garak("빗소리", jin, v); return; } float a = 0, b = 0, hp = 0; var drop = new List<(float t, float f, float g)>(); var q = new System.Random(4); for (int i = 0; i < 150; i++) drop.Add(((float)q.NextDouble() * 5.8f, 700 + (float)q.NextDouble() * 1900, .02f + .06f * (float)q.NextDouble() * (float)q.NextDouble())); drop.Sort((x, y) => x.t.CompareTo(y.t)); int at_ = 0;
        bi_ = Garak("빗소리", Sfx.New("iy비", 6, (t, r) => { float w = (float)r.NextDouble() * 2 - 1; a += (w - a) * .22f; b += (a - b) * .5f; hp += (b - hp) * .02f; float o = (b - hp) * .42f * (1 + .12f * Mathf.Sin(t * 1.0472f * 2)); while (at_ < drop.Count && drop[at_].t < t - .06f) at_++; for (int i = at_; i < drop.Count && drop[i].t <= t; i++) { float x = t - drop[i].t; o += Mathf.Sin(x * 6.2832f * drop[i].f * (1 + x * 6)) * drop[i].g * .25f * Mathf.Exp(-x * 90); } return o * Mathf.Clamp01(t * 40) * Mathf.Clamp01((6 - t) * 40); }), v);
    }

    // ── 현관 ── 문을 떼어 내서 진짜로 열리게. 문밖 계단참, 두꺼비집, 신발. 이름을 준 애들 신발은 벌써 놓여 있음
    Transform mun, hyeon, dukk, dukl; float munA; const float MunZ = -4.44f; static readonly Vector3 Gumeo = new Vector3(-1.57f, 1.42f, -4.50f), DukZ = new Vector3(-.80f, 1.58f, -4.325f);
    static readonly Dictionary<string, (string n, float x, float z, float yaw)> Sinj = new Dictionary<string, (string, float, float, float)> { { "덕배", ("sn5", -1.30f, -3.36f, 14) }, { "보라", ("sn1", -1.68f, -3.34f, -22) }, { "동수", ("sn6", -1.26f, -3.72f, 38) }, { "현우", ("sn3", -1.76f, -3.66f, 6) }, { "우비", ("sn0", -1.50f, -3.54f, -12) }, { "덕순", ("sn4", -1.50f, -3.92f, 24) }, { "지혜", ("sn2", -1.30f, -4.05f, -8) } };
    readonly Dictionary<string, Transform> sin = new Dictionary<string, Transform>();
    static GameObject mulP; Transform Jipo(string n, Transform up)
    {
        var g = new GameObject(n).transform; if (up) g.SetParent(up, false); else left.Add(g.gameObject); if (!mulP) mulP = Resources.Load<GameObject>("Baeu/jipox"); var from = n == "us2" ? Resources.Load<GameObject>("Baeu/jipou") : mulP; if (from) foreach (var q in from.GetComponentsInChildren<MeshFilter>(true)) if (q.name == n || from != mulP) { var m = new GameObject("모양"); m.transform.SetParent(g, false); m.transform.localRotation = q.transform.rotation; m.transform.localScale = q.transform.lossyScale; m.AddComponent<MeshFilter>().sharedMesh = q.sharedMesh; m.AddComponent<MeshRenderer>().sharedMaterial = q.GetComponent<MeshRenderer>().sharedMaterial; return g; }
        Note("물건 없음 " + n); return g;
    }
    void Hyeongwan(string[] who)
    {
        var ib = FindAnyObjectByType<Ibul>(); if (ib) ib.Away(); munA = 0; sin.Clear(); ipjang = 0; gum = null; var house = GameObject.Find("jipC"); var f = house ? house.GetComponentInChildren<MeshFilter>() : null; if (!f) { Note("현관문 없음"); return; }
        bool Pan(Vector3 c) => Mathf.Abs(c.x + 1.57f) < .433f && c.y is > -.03f and < 2.03f && c.z is > -4.475f and < -4.345f && !(c.y < .80f && c.z > -4.362f); var t = Stuff.Carve(f, Pan); if (t == null) { Note("현관문 못 뗌, 없음"); return; } mun = new GameObject("현관문").transform; left.Add(mun.gameObject); mun.position = new Vector3(-1.14f, 0, MunZ); t[0].SetParent(mun, true);
        var h = Resources.Load<GameObject>("Baeu/jipoh"); if (h) { hyeon = Instantiate(h).transform; left.Add(hyeon.gameObject); hyeon.SetPositionAndRotation(Vector3.zero, Quaternion.identity); var l = new GameObject("계단 등").AddComponent<Light>(); l.transform.SetParent(hyeon, false); l.transform.position = new Vector3(-1.75f, 2.15f, -5.55f); l.type = LightType.Point; l.range = 5.5f; l.intensity = Nt("계단등", 2.6f); l.color = new Color(.90f, .95f, 1); l.shadows = LightShadows.None; } else Note("계단참 없음");
        dukk = Jipo("dukk", null); dukk.position = DukZ; dukl = Jipo("dukl", dukk); dukl.localPosition = new Vector3(.085f, .030f, .035f); var lid = Jipo("dukd", dukk); lid.localPosition = Vector3.zero;
        for (int i = 0; i < 2; i++) { var u = Jipo("us" + i, null); u.SetPositionAndRotation(new Vector3(-1.20f - .10f * i, -.055f, -4.20f + .05f * i), Quaternion.Euler(-9 + 4 * i, 200 + 60 * i, 6)); u.gameObject.SetActive(System.Array.IndexOf(who, "동수") >= 0); usan[i] = u; }
        foreach (var n in who) Sin(n, true); Sangchi();
    }
    // 밥상 위 그릇을 치움. 하루 종일 집에 있는 날이라
    void Sangchi() { var o = GameObject.Find("jipB"); var f = o ? o.GetComponentInChildren<MeshFilter>() : null; if (!f) { Note("밥상 없음"); return; } var t = Stuff.Carve(f, c => c.x is > -.18f and < .88f && c.z is > -.985f and < -.255f && c.y is > .3068f and < .46f); if (t != null) foreach (var q in t) { left.Add(q.gameObject); q.gameObject.SetActive(false); } }
    readonly Transform[] usan = new Transform[2];
    void Sin(string who, bool on)
    {
        if (!Sinj.TryGetValue(who, out var s)) return; if (sin.TryGetValue(who, out var o) && o) { o.gameObject.SetActive(on); return; } if (!on) return; var t = new GameObject("신발 " + who).transform; left.Add(t.gameObject); t.SetPositionAndRotation(new Vector3(s.x, -.058f, s.z), Quaternion.Euler(0, s.yaw, 0)); sin[who] = t; int h = 0; foreach (char c in who) h += c;
        for (int i = 0; i < 2; i++) { var q = Jipo(s.n, t); q.localPosition = new Vector3(i == 0 ? -.045f : .047f, 0, (h * 7 % 5 - 2) * .012f * (i * 2 - 1)); q.localRotation = Quaternion.Euler(0, (h * (3 + i) % 23 - 11) * 1.1f, 0); q.localScale = new Vector3(i == 0 ? 1 : -1, 1, 1); }
    }
    static void Sinbeot(Baeu b, bool shoes) { if (!shoes) Yangmal(b); else if (b.who == "덕배") Seulli(b, true); else b.folk.Wear(b.folk.Lit, b.folk.Dim); }

    IEnumerator Mundol(float to, float sec) { float a = munA; for (float t = 0; t < sec && mun; t += Time.deltaTime) { munA = Mathf.Lerp(a, to, Ease_(t / sec)); mun.rotation = Quaternion.Euler(0, -munA, 0); yield return null; } munA = to; if (mun) mun.rotation = Quaternion.Euler(0, -to, 0); }
    // 막힌 데(문턱, 계단참)를 지나갈 때. 정해 둔 점을 따라 곧장 걸음
    IEnumerator Georeo(Baeu b, float v, params Vector3[] p)
    {
        foreach (var q in p) while (b)
            {
                float dt = Time.deltaTime; var z = b.transform; var d = Ground(q - z.position); float m = d.magnitude, s = v * dt; if (m > .02f) z.rotation = Quaternion.RotateTowards(z.rotation, Quaternion.Euler(0, Yaw_(d), 0), 560 * dt); b.folk.speed = Mathf.MoveTowards(b.folk.speed, v, dt * 9);
                if (m <= s) { z.position = q; break; } var n = z.position + d / m * s; n.y = Mathf.Lerp(z.position.y, q.y, s / m); z.position = n; yield return null;
            }
    }
    static readonly Vector3 An = new Vector3(-1.45f, 0, -2.86f), Teok = new Vector3(-1.55f, -.06f, -4.28f), Kkeut = new Vector3(-1.62f, -.08f, -5.05f), Sonj = new Vector3(-1.90f, .98f, -4.36f), Seo = new Vector3(-1.64f, -.06f, -4.06f); static readonly Vector3 Bikyeo = new Vector3(-.98f, 0, -2.62f);
    Vector3 Bal(string n) => Sinj.TryGetValue(n, out var s) ? new Vector3(Mathf.Lerp(s.x, -1.5f, .4f), -.06f, s.z - .08f) : new Vector3(-1.5f, -.06f, -3.8f);

    // 점에서 줄까지. 문 앞에 바짝 붙어도 잡히게 자리 하나 말고 줄로 잼
    static float Jul_(Vector3 p, Vector3 a, Vector3 b) { p.y = a.y = b.y = 0; var d = b - a; return (p - a - d * Mathf.Clamp01(Vector3.Dot(p - a, d) / Mathf.Max(1e-4f, d.sqrMagnitude))).magnitude; }
    // 현관까지 걸어가서 E. 그다음 문에 붙어 섬
    IEnumerator Munap()
    {
        var stand = new Vector3(-1.50f, Here_, -2.95f); var mark = new Vector3(-1.57f, 1.30f, -4.2f); if (!free) Free(); eye.Toward(stand); float t = 0; if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; me.Go(stand, null); }
        while (true) { t += Time.deltaTime; bool near = Ne(Jul_(me.transform.position, stand, mark) < .78f); if (near) { boy.talk.Mark(mark, "E", "현관문"); if (Pad.Use || gil && t > 1 && !me.Going) break; } ui.Way(mark, t > 4 && !near ? 1 : 0); if (gil && t > 25) { Note("못 감 현관"); me.Put(stand, 180); break; } yield return null; }
        walkT += t; ui.Way(default, 0); Lock(); me.Halt(); ui.Task(""); eye.Fix(new Vector3(-.66f, 1.50f, -2.42f), new Vector3(-1.56f, .98f, -4.30f), 46); me.frozen = true; var bu = me.transform.position; yield return Georeo(me, 1.35f, bu.z < -3.10f ? bu : new Vector3(-1.52f, 0, -3.02f), new Vector3(-1.57f, -.06f, -4.02f)); me.folk.speed = 0; me.frozen = false; me.Put(new Vector3(-1.57f, -.06f, -4.02f), 180, true); me.Look(Gumeo + Vector3.forward * .1f); me.Pin(30);
    }
    // 문밖에 세움. 화분이면 앞집 화분을 밟고 섬
    Transform hwabun; void Bakk(string n, string x, string z, string how)
    {
        var b = Find(n); if (!b) { Come(how == "외출" ? new[] { n, x, z, "0", "외출" } : new[] { n, x, z, "0" }); b = Find(n); if (!b) return; } bool up = how == "화분"; b.frozen = false; b.Body(""); b.Put(new Vector3(F(x), up ? .335f : -.08f, F(z)), 0, true); if (!b.big) Sinbeot(b, true); b.Look(Gumeo + Vector3.back * .02f); b.Pin(90); if (b.act) { b.act.hop = 0; if (up) b.act.Snap(Kka); }
        if (up || hwabun)
        {
            if (!hwabun) { hwabun = new GameObject("앞집 화분").transform; left.Add(hwabun.gameObject); var hk = Cm(new Color32(150, 78, 48, 255), .35f); Ob("통", Lathe(new[] { new Vector2(.120f, 0), new Vector2(.150f, .012f), new Vector2(.186f, .350f), new Vector2(.204f, .352f), new Vector2(.206f, .412f), new Vector2(.190f, .414f), new Vector2(.184f, .372f), new Vector2(0, .370f) }, 34), hk, Vector3.zero, Quaternion.identity, Vector3.one, hwabun); Ob("흙", Stuff.One.Rod, Cm(new Color32(62, 46, 34, 255), .05f), new Vector3(0, .368f, 0), Quaternion.identity, new Vector3(.366f, .006f, .366f), hwabun); for (int i = 0; i < 7; i++) { float w = i * 51 + 10; var l = Leaf.Make("잎", Cm(new Color32(66, 112, 52, 255), .35f), Cm(new Color32(66, 112, 52, 255), .35f), 4, 10, (u, v) => { float s = Mathf.Sin(Mathf.PI * Mathf.Pow(v, .7f)) * .026f; return new Vector3((u - .5f) * 2 * s, .20f * v - .16f * v * v * v, .05f + .17f * v * v + Mathf.Abs(u - .5f) * .012f); }); Keep_(l.transform, hwabun); l.transform.localPosition = new Vector3(0, .37f, 0); l.transform.localRotation = Quaternion.Euler(0, w, 0); l.Draw(); } }
            hwabun.position = up ? new Vector3(F(x), -.08f, F(z) - .06f) : new Vector3(-2.18f, -.08f, -4.86f);
        }
    }
    static readonly Acting.Pose Kka = new Acting.Pose().Hip(0, .030f, .035f, 6).Back(2, 0, 0, 0, 0, 0).Head(-4).Hand(.14f, .92f, .16f, -.14f, .92f, .16f).Elbow(1.4f, 1.4f, .3f, .3f).Foot(.01f, 0, 0, -.01f, 0, 0).Tip(26, 26, 6, -6);

    // ── 구멍 ── 문밖에 달린 볼록 유리로 내다봄. 동그란 것만 보이고 가장자리가 휨. 마우스로 조금씩 둘러봄
    GameObject gum; float gumY, gumP, gumNear; bool gumLow; static Texture2D gumT;
    void Gumeong(string how)
    {
        if (gum) GumeongEnd(); gum = new GameObject("구멍"); left.Add(gum); var root = gum.AddComponent<RectTransform>(); root.SetParent(ui.root, false); IyUi.Fill(root); root.SetAsFirstSibling();
        if (!gumT) { const int n = 512; gumT = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float d = new Vector2(x - n / 2 + .5f, y - n / 2 + .5f).magnitude / (n / 2); float a = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.80f, .955f, d)) * .85f + .15f * Mathf.Pow(Mathf.Clamp01(d), 5); if (d > .955f) a = 1; float g = d is > .955f and < .985f ? Mathf.Clamp01(1 - Mathf.Abs(d - .968f) * 90) * .42f : 0; byte c = (byte)(g * 255); px[y * n + x] = new Color32(c, c, (byte)(g * 235), (byte)(a * 255)); } gumT.SetPixels32(px); gumT.Apply(); }
        var ri = new GameObject("동그라미").AddComponent<RawImage>(); ri.texture = gumT; ri.raycastTarget = false; var q = ri.rectTransform; q.SetParent(root, false); q.anchorMin = q.anchorMax = new Vector2(.5f, .5f); q.sizeDelta = new Vector2(1090, 1090); foreach (int s in new[] { -1, 1 }) { var b = new GameObject("검정").AddComponent<Image>(); b.color = Color.black; b.raycastTarget = false; var w = b.rectTransform; w.SetParent(root, false); w.anchorMin = w.anchorMax = new Vector2(.5f, .5f); w.sizeDelta = new Vector2(1400, 1400); w.anchoredPosition = new Vector2(s * (545 + 698), 0); }
        var v = new GameObject("볼록 유리").AddComponent<Volume>(); v.transform.SetParent(root, false); v.isGlobal = true; v.priority = 30; var pr = ScriptableObject.CreateInstance<VolumeProfile>(); v.profile = pr; var ld = pr.Add<LensDistortion>(); ld.intensity.Override(-.62f); ld.scale.Override(.94f); var ca = pr.Add<ColorAdjustments>(); ca.postExposure.Override(Nt("구멍노출", .25f)); ca.saturation.Override(-14); ca.colorFilter.Override(new Color(.97f, 1, 1.02f));
        gumY = 0; gumP = how == "아래" ? 4 : how == "눈" ? 0 : 17; gumLow = false; var c0 = boy.cam.GetComponent<Camera>(); gumNear = c0.nearClipPlane; c0.nearClipPlane = .015f; GumBwa(); if (how != "눈") ui.Keys("마우스", "둘러보기"); StartCoroutine(GumDol(gum)); if (how == "눈") Kkambak(Find("보라")); Sfx.Play(ear, "tick", .12f, .7f);
    }
    Vector3 GumMal { get { var c = boy.cam.transform; return c.position + c.forward * .6f - c.up * .30f; } }      // 구멍 볼 때 내가 소리 지르는 자리
    void GumBwa() { var p = Gumeo + Vector3.back * .035f; var d = Quaternion.Euler(gumP, 180 + gumY, 0) * Vector3.forward; if (eye.Fixed) eye.Slide(p, p + d); else eye.Fix(p, p + d, Nt("구멍화각", 98)); }
    IEnumerator GumDol(GameObject mine_) { eye.Fix(Gumeo + Vector3.back * .035f, Gumeo + Vector3.back, Nt("구멍화각", 98)); while (gum && gum == mine_) { var d = Pad.Look(Time.deltaTime); gumY = Mathf.Clamp(gumY + d.x * .55f, -34, 34); gumP = Mathf.Clamp(gumP + d.y * .55f, -16, 66); gumLow |= gumP > 44; GumBwa(); yield return null; } }
    void GumeongEnd() { if (!gum) return; Destroy(gum); gum = null; ui.Keys(); if (boy) boy.cam.GetComponent<Camera>().nearClipPlane = gumNear; }
    // 구멍에 눈을 딱 대고 있음
    void Kkambak(Baeu b) { if (!b || !b.head) return; var e = Gumeo + Vector3.back * .085f; var nun = b.head.position + b.transform.forward * Nt("눈앞", .105f) + Vector3.up * Nt("눈위", .060f) + b.transform.right * Nt("눈옆", .045f); b.transform.position += e - nun; b.frozen = true; }
    // 아래를 내려다볼 때까지. 오래 안 보면 저절로
    IEnumerator Araebogi(float sec) { for (float t = 0; gum && !gumLow && t < sec; t += Time.deltaTime) { if (gil && t > 1.4f) gumP += Time.deltaTime * 60; if (son && t > 1.4f) Hand_(new Vector2(0, -14)); yield return null; } while (gum && gumP < 50) { gumP += Time.deltaTime * 85; yield return null; } }

    // ── 문 열기 ── 비우면 내가, 이름을 주면 그 사람이(어른은 밖에서 열쇠로)
    IEnumerator Munyeolgi(string who)
    {
        GumeongEnd(); if (!mun) yield break; var wide = (new Vector3(-.62f, 1.56f, -1.98f), new Vector3(-1.56f, .84f, -4.40f));
        if (who == "") { eye.Fix(wide.Item1, wide.Item2, 47); if (free) Lock(); me.frozen = true; yield return Georeo(me, 1.2f, Seo); me.folk.speed = 0; me.transform.rotation = Quaternion.Euler(0, 180, 0); yield return Yeolda(me, .42f); foreach (var b in All) if (b && b.frozen && b != me) b.frozen = false; yield return Georeo(me, 1.35f, new Vector3(-1.36f, -.06f, -3.30f), new Vector3(-1.20f, 0, -2.86f), Bikyeo); me.folk.speed = 0; me.frozen = false; me.Put(Bikyeo, 222); yield break; }
        var o = Find(who); if (!o) yield break; if (o.big) { Sfx.Play(ear, "click", .5f, .7f); yield return Wait(.25f, false); Sfx.Play(ear, "creak", .30f, .9f); StartCoroutine(Mundol(86, .8f)); Son1(o, 0, new Vector3(-1.86f, .95f, -4.62f), 1); yield return Wait(.62f, false); Empty(o); o.frozen = true; yield return Georeo(o, 1.1f, new Vector3(-1.60f, -.08f, -4.86f)); o.folk.speed = 0; o.frozen = false; o.Put(new Vector3(-1.60f, -.08f, -4.86f), 0, true); yield break; }
        o.Body(""); o.frozen = true; yield return Georeo(o, 1.3f, Bal(o.who)); o.folk.speed = 0; Sin(o.who, false); Sinbeot(o, true); Sfx.Play(ear, "rustle", .3f, 1.2f); yield return Wait(.3f, false); yield return Georeo(o, 1.3f, Seo); o.folk.speed = 0; yield return Yeolda(o, .40f);
    }
    IEnumerator Yeolda(Baeu b, float sec) { var a = b.transform.TransformPoint(.16f, .55f, .10f); yield return Over_(.26f, u => Son1(b, 0, Vector3.Lerp(a, Sonj, Ease_(u)), Ease_(u))); Sfx.Play(ear, "click", .5f, .75f); yield return Over_(.12f, u => Son1(b, 0, Sonj, 1)); Sfx.Play(ear, "creak", .28f, 1); StartCoroutine(Mundol(84, sec + .25f)); yield return Over_(sec * .6f, u => Son1(b, 0, Sonj + new Vector3(.02f, 0, -.16f) * u, 1 - u * .5f)); Empty(b); }
    IEnumerator Mundatgi() { if (!mun || munA < 5) yield break; for (float t = 0; t < 9 && ins.Exists(b => b && b.transform.position.z < -3.86f); t += Time.deltaTime) yield return null; StartCoroutine(After(.34f, () => { Sfx.Play(ear, "kung", .34f, 1.25f); Sfx.Play(ear, "click", .34f, .8f); })); yield return Mundol(0, .42f); }

    // ── 들어오기, 나가기 ── 문이 좁아서 하나씩
    float ipjang; void Deureo(string[] a, bool wait) { var b = Find(a[0]); if (!b) return; ins.Add(b); if (wait) pending.Add(b); StartCoroutine(Deureowa(b, new Vector3(F(a[1]), 0, F(a[2])), a.Length > 3 ? F(a[3]) : (float?)null)); }
    IEnumerator Deureowa(Baeu b, Vector3 to, float? yaw)
    {
        float t0 = Mathf.Max(Time.time, ipjang); ipjang = t0 + .92f; while (Time.time < t0) yield return null; if (!b) yield break; if (b.act) b.act.Off(); b.frozen = true; b.Look((Baeu)null); yield return Georeo(b, 1.35f, Kkeut, Teok, Bal(b.who)); if (!b) yield break; b.folk.speed = 0;
        if (b.act) { b.act.Kick(3, 60); b.act.Kick(1, -.25f); } yield return new WaitForSeconds(.10f); Sin(b.who, true); Sinbeot(b, false); Sfx.Play(ear, "tok", .22f, .8f); if (b.who == "동수") foreach (var u in usan) if (u) u.gameObject.SetActive(true); yield return new WaitForSeconds(.12f); yield return Georeo(b, 1.35f, An); if (!b) yield break; b.folk.speed = 0; b.frozen = false; b.Go(to, yaw); ins.Remove(b);
    }
    IEnumerator Nagada(Baeu b)
    {
        if (!b) yield break; bool shut = munA < 10, in_ = b.transform.position.z > -3.1f; if (in_) { b.Go(An, 180); for (float t = 0; t < 8 && b && b.Going; t += Time.deltaTime) yield return null; } if (!b) yield break; if (b.act) b.act.Off(); b.frozen = true; if (in_) { yield return Georeo(b, 1.3f, Bal(b.who)); b.folk.speed = 0; Sin(b.who, false); Sinbeot(b, true); Sfx.Play(ear, "rustle", .3f, 1.2f); yield return new WaitForSeconds(.25f); }
        if (shut) { yield return Georeo(b, 1.3f, Seo); b.folk.speed = 0; yield return Yeolda(b, .36f); } yield return Georeo(b, 1.45f, Teok, Kkeut, new Vector3(-2.05f, -.08f, -5.75f)); Off(b); yield return Mundatgi();
    }

    // ── 뒹굴기 ── 말이 도는 동안에도 A, D로 구름
    Coroutine dwing; IEnumerator Dwinggul()
    {
        var z = me.transform; float x = z.position.x, z0 = z.position.z, y0 = Here_, ang = 0, v = 0, turned = 0, bt = 0, thud = 0; var hd = Vector3.forward; me.frozen = true; boy.body.still = true; me.act.Off(); boy.body.look = null; ui.Keys("A D", "뒹굴기");
        while (true)
        {
            float dt = Time.deltaTime, m = Pad.Move.x; if (bot) { bt += dt; float u = Mathf.Repeat(bt, 6.4f), k = u < 1.7f ? 1 : u is > 3f and < 4.8f ? -1 : 0; if (son) Move_(new Vector2(k, 0)); else m = k; } v = Mathf.MoveTowards(v, m * 330, dt * 1100); if (Mathf.Abs(m) < .1f) v += (Mathf.Round(ang / 360) * 360 - ang) * dt * 9; float d = v * dt, n = Mathf.Clamp(x + d * Mathf.Deg2Rad * .125f, -1.30f, .50f); thud -= dt;
            if (Mathf.Abs(n - x) < Mathf.Abs(d) * .0004f && Mathf.Abs(d) > .5f) { v *= -.2f; if (thud < 0) { thud = .5f; Sfx.Play(ear, "tok", .35f, .7f); } } else { ang += d; turned += Mathf.Abs(d); } x = n; if (turned > 360) { turned -= 360; Set("뒹군", N("뒹군") + 1); Sfx.Play(ear, "flap", .16f, .6f); }
            float side = Mathf.Abs(Mathf.Sin(ang * Mathf.Deg2Rad)); z.SetPositionAndRotation(new Vector3(x, y0 + .105f + .050f * side, z0 - .62f), Quaternion.AngleAxis(-ang, hd) * Quaternion.LookRotation(Vector3.up, hd)); boy.body.speed = 0; boy.body.say = Mathf.MoveTowards(boy.body.say, me.Saying ? 1 : 0, dt * 6); yield return null;
        }
    }
    void DwinggulEnd() { if (dwing != null) StopCoroutine(dwing); dwing = null; if (son) Key_(); ui.Keys(); boy.body.still = false; me.frozen = false; me.Put(new Vector3(me.transform.position.x, 0, .30f), 180); }

    // ── 냉장고 ── 오렌지 주스병에 보리차
    // 문 열고 문짝 칸에서 꺼내 가슴 앞에 듦. 꿀꺽이면 병째 마시고 도로 넣음. 병이랑 냉장고 속은 Naengjang.cs
    Boribyeong byeong; Late byeongL; Vector3 byP; Quaternion byQ; float byG, byW, byT; IEnumerator Masigi(bool gulp)
    {
        var z = me.transform; var na = Naengjang.Get(); if (!na) { Note("냉장고 없음"); yield break; } if (!gulp)
        {
            me.Go(new Vector3(1.10f, Here_, -3.50f), 90); yield return Till(me); me.Turn(90); eye.Fix(new Vector3(-.10f, 1.22f, -3.93f), new Vector3(1.12f, .76f, -3.40f), 42); me.Look(na.Sonjabi); me.Pin(20); me.frozen = true; var h0 = z.TransformPoint(.15f, .56f, .1f); yield return Over_(.28f, u => Son1(me, 0, Vector3.Lerp(h0, na.Sonjabi, Ease_(u)), Ease_(u))); Sfx.Play(ear, "pusi", .4f, .7f);
            yield return Omgim_(new Vector3(.80f, 0, -3.54f), .55f, 82, u => { na.Yeol(48 * Ease_(u)); Son1(me, 0, na.Sonjabi, 1); }); StartCoroutine(Over_(.34f, u => na.Yeol(48 + 42 * Mathf.Sin(u * Mathf.PI / 2)))); me.Look(na.Kan); me.Pin(20); yield return Over_(.16f, u => Son1(me, 0, na.Sonjabi, 1 - u));
            byeong = na.byeong; byeong.Ttakji(Pm("주스딱지", .25f)); byG = .100f; byW = 0; byP = na.Kan; bool deun = false; yield return Omgim_(new Vector3(1.05f, 0, -3.50f), .42f, 12, u => { for (int i = 0; i < 2; i++) Son1(me, i, Vector3.Lerp(z.TransformPoint(i == 0 ? .14f : -.14f, .56f, .12f), na.Kan + new Vector3(i == 0 ? .05f : -.05f, .10f, -.02f), Ease_(u)), Ease_(u)); });
            byQ = na.KanQ * Quaternion.Euler(0, Vector3.Dot(na.KanQ * Vector3.forward, z.forward) < 0 ? 180 : 0, 0); byeongL = new GameObject("든 병").AddComponent<Late>(); left.Add(byeongL.gameObject);
            byeongL.go = () => { if (!byeong || !me) return; if (deun) byeong.transform.SetPositionAndRotation(byP, byQ); var c = deun ? byQ : byQ; for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; Vector3 si = c * Vector3.right * s, up = c * Vector3.up; JipSon.Daegi(me.act, i, byP + si * Boribyeong.A + up * (byG - (i == 0 ? 0 : .025f)), c * Vector3.forward * .92f + up * .30f - si * .25f, -si, .002f, byW, z.right * s * .9f - Vector3.up); } };
            yield return Over_(.14f, u => byW = Ease_(u)); Sfx.Play(ear, "glass", .28f, .8f); byeong.transform.SetParent(null, true); deun = true; var p0 = byP; yield return Over_(.22f, u => { byP = p0 + Vector3.up * .11f * Ease_(u); BySon(); }); var lp = z.InverseTransformPoint(byP); var lq = Quaternion.Inverse(z.rotation) * byQ;
            yield return Omgim_(new Vector3(.98f, 0, -3.50f), .55f, 236, u => { byP = Vector3.Lerp(z.TransformPoint(lp), z.TransformPoint(0, .535f, .215f), Ease_(u)); byQ = z.rotation * Quaternion.Slerp(lq, Quaternion.identity, Ease_(u)); byG = .100f + .030f * u; BySon(); }); me.Look(byP + Vector3.up * .15f); me.Pin(20); yield break;
        }
        if (!byeong || !byeongL) yield break; Vector3 Pum() => z.TransformPoint(0, .535f, .215f); byeong.ttuk.gameObject.SetActive(false); Sfx.Play(ear, "scrape", .2f, 1.7f); yield return Wait(.16f, false); Sfx.Play(ear, "tin", .2f, 1.6f); me.Look(z.position + z.forward * 2 + Vector3.up); me.Pin(20);
        void Giul(float k) { byT = k; float e = Ease_(k); byQ = z.rotation * Quaternion.Euler(-Mathf.Lerp(0, 66 + 42 * (1 - byeong.cham), e), 0, 0); byG = Mathf.Lerp(.130f, .160f, e); var ip = me.folk.Mouth + z.rotation * new Vector3(0, -.006f, .012f); byP = Vector3.Lerp(Pum(), ip - byQ * Vector3.up * Boribyeong.Ip, e); BySon(); }
        yield return Over_(.5f, Giul); for (int i = 0; i < 3; i++) { Sfx.Play(ear, "dip", .34f, 1.5f + i * .05f); yield return Over_(.30f, u => { byeong.cham -= Time.deltaTime * .055f; Giul(1); }); } yield return Over_(.36f, u => Giul(1 - u)); StartCoroutine(After(1.7f, () => StartCoroutine(Dollyeo(na)))); yield return Wait(.2f, false);
    }
    void BySon() { var c = byQ; Son1(me, 0, byP + c * new Vector3(.05f, byG, -.03f), 1); Son1(me, 1, byP + c * new Vector3(-.05f, byG, -.03f), 1); }
    IEnumerator Omgim_(Vector3 to, float s, float yaw, System.Action<float> each) { var z = me.transform; var a = z.position; var q = z.rotation; var r = Quaternion.Euler(0, yaw, 0); to.y = a.y; float v = (to - a).magnitude / s; yield return Over_(s, u => { float e = Ease_(u); z.SetPositionAndRotation(Vector3.Lerp(a, to, e), Quaternion.Slerp(q, r, e)); me.folk.speed = v > .05f ? v * 1.4f * Mathf.Sin(u * Mathf.PI) : 0; each(u); }); me.folk.speed = 0; }
    // 도로 넣고 문 닫기. 벌써 돌아다니는 중이면 몸은 안 붙잡음
    IEnumerator Dollyeo(Naengjang na)
    {
        if (!byeong) yield break; var z = me.transform; byeong.ttuk.gameObject.SetActive(true); if (!free) { yield return Omgim_(new Vector3(1.05f, 0, -3.50f), .5f, 12, u => { byP = Vector3.Lerp(z.TransformPoint(0, .535f, .215f), na.Kan + Vector3.up * .08f, Ease_(u)); byQ = Quaternion.Slerp(z.rotation, na.KanQ * Quaternion.Euler(0, 180, 0), Ease_(u)); byG = .130f - .030f * u; BySon(); }); var p0 = byP; yield return Over_(.18f, u => { byP = Vector3.Lerp(p0, na.Kan, Ease_(u)); BySon(); }); Sfx.Play(ear, "glass", .3f, .75f); }
        if (byeongL) Destroy(byeongL.gameObject); na.Doro(); byeong = null; Empty(me); if (!free) { yield return Omgim_(new Vector3(.86f, 0, -3.60f), .3f, 60, _ => { }); } me.frozen = false; float g0 = na.Gak; yield return Over_(.36f, u => na.Yeol(g0 * (1 - u * u))); Sfx.Play(ear, "teok", .5f, .7f);
    }

    // ── 텔레비전 ── 그림 한 장짜리 화면. 축구도 이 판에 나옴(IyJeong.cs)
    Transform tvT; Renderer tvR; Light tvL; void TvPan()
    {
        if (tvR) return; Jit j = null; foreach (var q in FindObjectsByType<Jit>(FindObjectsSortMode.None)) if (q.kind == "tv") j = q; if (!j) { Note("텔레비전 없음"); return; } tvT = j.transform; var m = new Material(j.screen); var p = Pan_("이야기 화면", m, Vector3.zero, Quaternion.identity, .655f, .465f, tvT); p.localPosition = new Vector3(0, .30f, .0155f); p.localRotation = Quaternion.Euler(0, 180, 0); left.Add(p.gameObject); tvR = p.GetComponentInChildren<Renderer>();
        tvL = new GameObject("이야기 화면 빛").AddComponent<Light>(); left.Add(tvL.gameObject); tvL.transform.SetParent(tvT, false); tvL.transform.localPosition = new Vector3(0, .3f, .45f); tvL.type = LightType.Point; tvL.range = 2.6f; tvL.intensity = .9f; tvL.color = new Color(.75f, .90f, .80f); tvL.shadows = LightShadows.None; tvR.enabled = tvL.enabled = false;
    }
    int tvN; IEnumerator Tibi(string how)
    {
        TvPan(); if (!tvR) yield break; var knob = tvT.position + tvT.rotation * new Vector3(.24f, .045f, .03f); if (how == "켜기") { tvN = 0; me.Go(new Vector3(1.27f, Here_, .46f), 90); yield return Till(me); me.Turn(90); eye.Fix(new Vector3(.18f, 1.36f, -.42f), new Vector3(1.55f, .72f, .52f), 40); } var h0 = me.transform.TransformPoint(.15f, .55f, .1f); Momjit.Poke(me.act); yield return Over_(.22f, u => Son1(me, 0, Vector3.Lerp(h0, knob, Ease_(u)), Ease_(u))); Sfx.Play(ear, "tagak", .55f);
        if (how == "끄기") { tvR.enabled = tvL.enabled = false; } else { tvR.enabled = tvL.enabled = true; tvR.material.SetTexture("_BaseMap", Gr(new[] { "골프1", "골프2", "바둑" }[Mathf.Min(2, tvN++)])); } yield return Over_(.22f, u => Son1(me, 0, knob, 1 - Ease_(u))); Empty(me); me.Look(tvT.position + Vector3.up * .3f); me.Pin(5); if (how != "끄기") yield return Wait(.35f, false);
    }

    // ── 게임기 ── GeimIyagi.cs를 부름
    IEnumerator Geimgi(string[] a)
    {
        string A(int n) => n < a.Length ? a[n] : ""; var g = FindAnyObjectByType<Geim>(); if (!g) { Note("게임기 없음"); return null; } IEnumerator Do_(System.Func<Geim, IEnumerator> f) { Geim.story = f; me.Body(""); yield return Run_(g); Geim.story = null; }
        switch (A(0))
        {
            case "배우기": { var b = Find(A(1)); return Do_(q => q.Baeugi(b)); } case "손님": { var b = Find(A(1)); return b ? Do_(q => q.Sonnim(b, Geim.Beon(A(2)))) : null; } case "덕순진짜": { var b = Find("덕순"); return Do_(q => q.Jinjja(b)); } case "덕순": { var b = Find("덕순"); return Do_(q => q.Gajja(b)); }
            case "꽂기": g.Kkoji(Geim.Beon(A(1))); return null; case "켜": g.Kyeo(Find(A(1)), Geim.Beon(A(2)), (int)F(A(3))); return null; case "판": g.Pan_((int)F(A(1))); return null; case "툭": return Tuk(g); case "고침": g.Meomchum_(false); return null; case "멈춤": g.Meomchum_(true); return null; case "기다려": return g.Gidaryeo(A(1));
        }
        Note("모르는 말 게임기 " + A(0)); return null;
    }
    // 지나가는 척 게임기를 툭
    IEnumerator Tuk(Geim g) { var at_ = new Vector3(1.28f, Here_, -.04f); me.Go(at_, 38); yield return Till(me); me.Turn(38); me.act.Go(Acting.Squat, 3, .85f); yield return Wait(.3f, false); var h = me.transform.TransformPoint(.12f, .40f, .24f); yield return Over_(.24f, u => Son1(me, 0, Vector3.Lerp(h, g.Top + Vector3.up * .10f, Ease_(u)), Ease_(u))); yield return Over_(.07f, u => Son1(me, 0, g.Top + Vector3.up * .10f * (1 - u), 1)); Sfx.Play(ear, "tok", .4f, .7f); g.Kkaeji(); yield return Over_(.24f, u => Son1(me, 0, Vector3.Lerp(g.Top, h, Ease_(u)), 1 - Ease_(u))); Empty(me); me.act.Off(); me.Body("구경"); }
    IEnumerator Garikyeo(Baeu b, Vector3 p) { if (!b || !b.act) yield break; var z = b.transform; b.Look(p); b.Pin(4); b.Turn(Yaw_(Ground(p - z.position))); yield return Wait(.25f, false); var s = z.TransformPoint(.13f, .84f * b.tall / 1.32f, .02f); var a = z.TransformPoint(.13f, .52f, .12f); var e = s + (p - s).normalized * .40f; Momjit.Poke(b.act); yield return Over_(.30f, u => Son1(b, 0, Vector3.Lerp(a, e, Ease_(u)), Ease_(u))); yield return Over_(.70f, u => Son1(b, 0, e, 1)); yield return Over_(.30f, u => Son1(b, 0, Vector3.Lerp(e, a, Ease_(u)), 1 - Ease_(u))); Empty(b); }

    // ── 신남, 만세 ── 두 팔 들고 방방. 만세는 밥상에 앉아 있던 애들이라 끝나면 도로 앉음
    readonly List<(Baeu b, string was, float s)> sinn = new List<(Baeu, string, float)>(); Late sinnL; void Sinnam(string k, string[] a)
    {
        foreach (var n in a) { var b = Find(n); if (!b || !b.act || sinn.Exists(q => q.b == b)) continue; string was = b.body; b.Body(""); b.act.Go(Acting.Cheer, 3.4f, .55f); b.Face(b.mine ? 2 : 6); sinn.Add((b, was, Random.Range(0, 6.28f))); } if (!sinnL) { sinnL = new GameObject("방방").AddComponent<Late>(); left.Add(sinnL.gameObject); sinnL.go = () => { foreach (var (b, _, s) in sinn) if (b && b.act) { float u = Mathf.Abs(Mathf.Sin(Time.time * (b.big ? 5.4f : 6.6f) + s)); b.act.hop = u * u * (b.big ? .03f : .075f); } }; }
    }
    void SinnamEnd(string k) { foreach (var (b, was, _) in sinn) if (b && b.act) { b.act.hop = 0; b.act.Off(); b.Face(0); if (was != "") b.Body(was); } sinn.Clear(); if (sinnL) Destroy(sinnL.gameObject); sinnL = null; }
    // 두 손으로 입을 막고 어깨를 들썩임
    IEnumerator Useum()
    {
        var l = All.FindAll(b => b && b.act && b.isActiveAndEnabled && !b.big && !b.frozen); foreach (var b in l) b.Face(1); for (float t = 0; t < 3.4f; t += Time.deltaTime) { float w = Mathf.Clamp01(t * 3) * Mathf.Clamp01((3.4f - t) * 3); for (int i = 0; i < l.Count; i++) { var b = l[i]; if (!b || !b.act) continue; var m = b.folk.Mouth; var z = b.transform; float s = Mathf.Sin(t * 23 + i * 2); b.act.reach = m + z.forward * .035f + z.right * .030f + Vector3.up * .004f * s; b.act.reach2 = m + z.forward * .040f - z.right * .030f + Vector3.up * .004f * s; b.act.reachW = b.act.reachW2 = b == me && l.Count > 4 && t < .5f ? w * .5f : w; b.act.grip++; b.act.shake = .012f * w; if (Random.value < Time.deltaTime * 4) b.act.Kick(6, 26); } yield return null; }
        foreach (var b in l) if (b && b.act) { b.act.shake = 0; Empty(b); b.Face(0); }
    }
}
