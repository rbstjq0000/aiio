using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 그날 하늘. 2002년 5월, 6월 서울 날씨 기록(기상청 날씨달력)대로 맞춤. 저녁 빛(IyBit.cs) 위에 얹음
// 대본: @하늘 맑음|구름|흐림|젖음|이슬비|비|소나기|햇무리|무지개 [바뀌는 초], @천둥 [가까운 정도 0~1]. 한번 정하면 날이 바뀔 때까지 장면마다 그대로
public partial class Iyagi
{
    float gu, bi1, jeo, halo, muji, done_ = -1; Bibang bang; bool jeot; static readonly string[] TtangN = { "sgG", "neG", "sgRd", "munRd", "mcurb", "danG", "nolG", "geoG", "cem", "curb", "ohRoad", "앞길" };
    // 흐림, 비, 젖음, 햇무리, 무지개, 구름 양(장면에 있던 것의 몇 배), 뿌연 정도
    struct Ha { public float gu, bi, jeo, halo, bow, cl, haze; public Ha(float g, float b, float j, float h = 0, float r = 0, float c = 1, float z = 0) { gu = g; bi = b; jeo = j; halo = h; bow = r; cl = c; haze = z; } }
    static Ha Nal1(string n) => n switch { "구름조금" => new Ha(0, 0, 0), "더움" => new Ha(0, 0, 0, 0, 0, .45f, 1), "구름" => new Ha(.42f, 0, 0, 0, 0, 1.4f), "흐림" => new Ha(1, 0, 0), "젖음" => new Ha(1, 0, .9f), "이슬비" => new Ha(.92f, .20f, .55f), "비" => new Ha(1, .55f, 1), "소나기" => new Ha(1, 1, 1), "햇무리" => new Ha(0, 0, 0, 1, 0, .5f), "무지개" => new Ha(.86f, 0, .8f, 0, 1), _ => new Ha(0, 0, 0, 0, 0, .22f) };
    float cl_ = 1, haze_; void Ham(Ha h) { gu = h.gu; bi1 = h.bi; jeo = h.jeo; halo = h.halo; muji = h.bow; cl_ = h.cl; haze_ = h.haze; }
    static Ha Sai(Ha a, Ha b, float u) => new Ha(Mathf.Lerp(a.gu, b.gu, u), Mathf.Lerp(a.bi, b.bi, u), Mathf.Lerp(a.jeo, b.jeo, u), Mathf.Lerp(a.halo, b.halo, u), Mathf.Lerp(a.bow, b.bow, u), Mathf.Lerp(a.cl, b.cl, u), Mathf.Lerp(a.haze, b.haze, u));
    // @날 줄 끝에 적힌 날씨가 그날 하늘. 안 적혀 있으면 맑음
    void Nalssi(string r) { int i = r.IndexOf("요일"); var w = i < 0 ? "" : r.Substring(i + 2).Trim(); var["하늘"] = w switch { "" => "맑음", "비 조금" => "이슬비", "구름 조금" => "구름조금", "구름 많음" => "구름", _ => w }; }
    IEnumerator Haneul(string n, float sec)
    {
        var["하늘"] = n == "" ? "맑음" : n; if (black) { HaneulNow(); yield break; } if (sec <= 0 || scene == "Geori") yield break; var a = new Ha(gu, bi1, jeo, halo, muji, cl_, haze_); var b = Nal1(n); if (!nuk) NukMake();      // 초를 안 적으면 다음 장면부터
        for (float t = 0; t < sec; t += Time.deltaTime) { Ham(Sai(a, b, Mathf.SmoothStep(0, 1, t / sec))); Dasi(); yield return null; } Ham(b); Dasi();
    }
    // 장면이 열릴 때마다 부름
    void HaneulNow()
    {
        Ham(Nal1(var.TryGetValue("하늘", out var n) ? n : "구름조금")); jeot = false; Shader.SetGlobalFloat("_Flat", 0); if (gu + halo + muji <= 0 && !nuk)
        {
            var s = RenderSettings.skybox; if (scene != "Geori" && s && s.HasProperty("_Cloud") && (cl_ != 1 || haze_ > 0)) { var m = RenderSettings.skybox = new Material(s); m.SetFloat("_Cloud", Mathf.Clamp01(m.GetFloat("_Cloud") * cl_)); if (haze_ > 0) { m.SetColor("_Low", Color.Lerp(m.GetColor("_Low"), new Color(.93f, .92f, .89f), .6f * haze_)); m.SetColor("_Mid", Color.Lerp(m.GetColor("_Mid"), new Color(.80f, .86f, .92f), .5f * haze_)); RenderSettings.fogDensity *= 1 + 1.1f * haze_; } } return;
        }
        if (scene == "Geori") { GeoNal(); return; } if (!nuk) NukMake(); Dasi();
    }
    // 밤 큰길은 장면에 있던 빛 그대로 두고 구름이랑 비, 젖은 땅만 얹음
    void GeoNal()
    {
        var s = RenderSettings.skybox; if (s && s.HasProperty("_Over") && gu > 0) { var m = RenderSettings.skybox = new Material(s); m.SetFloat("_Over", gu * .9f); m.SetColor("_Top", new Color(.050f, .054f, .098f)); m.SetColor("_Mid", new Color(.092f, .088f, .142f)); m.SetColor("_Low", new Color(.215f, .160f, .185f)); }
        if (bi1 > 0) { Bangul(new Color(.78f, .80f, .92f, .42f)); BiSori(Mathf.Lerp(.06f, .30f, bi1)); } if (jeo > 0) Jeot(jeo * .8f); if (!nR) nR = FindAnyObjectByType<ReflectionProbe>(); if (jeo > .3f) StartCoroutine(Bichim());
    }
    void Bangul(Color c) { if (!bang) { bang = new GameObject("비").AddComponent<Bibang>(); left.Add(bang.gameObject); } bang.rate = 1500 * bi1; bang.lit = c; }
    void Dasi() { float k = Mathf.Max(0, nK); nK = -1; Jeonyeok(k); }

    // Jeonyeok 끝에서 부름. k는 저녁 정도
    void Heurin(float k)
    {
        float flat = Mathf.Clamp01(gu * .95f) * (1 - muji); Shader.SetGlobalFloat("_Flat", flat); if (nSky) { if (nCl < 0) nCl = nSky.GetFloat("_Cloud"); nSky.SetFloat("_Cloud", Mathf.Clamp01(nCl * cl_)); nSky.SetFloat("_Over", gu); nSky.SetFloat("_Halo", halo); nSky.SetFloat("_Bow", muji); } if (gu > 0)
        {
            Color T = L3(new Color(.50f, .54f, .60f), new Color(.23f, .25f, .33f), new Color(.020f, .025f, .048f), k), M = L3(new Color(.66f, .70f, .74f), new Color(.38f, .38f, .45f), new Color(.052f, .058f, .095f), k), L = L3(new Color(.76f, .78f, .80f), new Color(.52f, .47f, .48f), new Color(.150f, .125f, .140f), k);
            if (nSky) { nSky.SetColor("_Top", Color.Lerp(nSky.GetColor("_Top"), T, gu)); nSky.SetColor("_Mid", Color.Lerp(nSky.GetColor("_Mid"), M, gu)); nSky.SetColor("_Low", Color.Lerp(nSky.GetColor("_Low"), L, gu)); nSky.SetColor("_SunCol", nSky.GetColor("_SunCol") * (1 - gu)); }
            if (nSun) { nSun.intensity *= Mathf.Lerp(1, Nt("흐린해", inside ? .02f : .10f), gu); nSun.color = Color.Lerp(nSun.color, new Color(.86f, .92f, 1), gu); nSun.shadowStrength = Mathf.Lerp(nSun.shadowStrength, Nt("흐린그늘", .35f), gu); }
            var g = L3(new Color(.86f, .92f, 1.0f), new Color(.40f, .42f, .54f), new Color(.075f, .090f, .165f), k); RenderSettings.ambientSkyColor = Color.Lerp(RenderSettings.ambientSkyColor, g, gu); RenderSettings.ambientEquatorColor = Color.Lerp(RenderSettings.ambientEquatorColor, g * .86f, gu); RenderSettings.ambientGroundColor = Color.Lerp(RenderSettings.ambientGroundColor, g * .55f, gu);
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, L * .96f, gu); RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogDensity = Mathf.Lerp(anF, Mathf.Max(anF, Nt("흐린안개", inside ? .020f : .0085f) * (1 + bi1 * 1.1f)), gu);
            nPv.intensityMultiplier.Override(nPv.intensityMultiplier.value * Mathf.Lerp(1, Nt("흐린벽", inside ? .86f : 1.35f), gu * (1 - Mathf.Clamp01(k * 1.2f) * .5f))); nCa.colorFilter.Override(nCa.colorFilter.value * Color.Lerp(Color.white, new Color(.955f, .985f, 1.03f), gu)); nCa.postExposure.Override(nCa.postExposure.value + gu * Nt("흐린노출", 0)); nCa.saturation.Override(-12 * gu); if (inside) foreach (var (l, i) in nLamp) if (l) l.intensity *= Mathf.Lerp(1, 1.35f, gu * (1 - k));
            var d = Shader.GetGlobalVector("_Dark"); var s = Color.Lerp(Color.white, inside ? new Color(.93f, .95f, .98f) : new Color(.88f, .91f, .95f), gu); Shader.SetGlobalVector("_Dark", new Vector4(d.x * s.r, d.y * s.g, d.z * s.b, 1));
        }
        else if (nCa.saturation.overrideState) nCa.saturation.Override(0);
        if (muji > 0) Mujigae(); if (inside) { if (bi1 > 0 && scene != "Jip") BiSori(.16f * bi1 + .05f); else if (bi1 > 0) BiSori(.10f + .22f * bi1); else if (bi_) bi_.volume = 0; return; }
        // 바깥에만 빗방울이랑 젖은 땅
        if (bi1 > 0 || bang) Bangul(L3(new Color(.90f, .94f, 1, .50f), new Color(.70f, .74f, .86f, .42f), new Color(.46f, .50f, .62f, .36f), k)); if (bi1 > 0) BiSori(Mathf.Lerp(.10f, .46f, bi1)); else if (bi_) bi_.volume = 0; if (jeo > 0 || jeot) Jeot(jeo);
        if (Mathf.Abs(done_ - (gu * 10 + jeo + k * 100)) > .6f) { done_ = gu * 10 + jeo + k * 100; if (jeo > .3f) StartCoroutine(Bichim()); }
    }
    float anF = .0045f, nCl = -1;      // 장면에 있던 안개 짙기
    // 해 지기 한 시간 전, 해는 서쪽 부엌 뒤에 낮게. 무지개는 베란다에서 왼쪽
    static readonly Vector3 HaeW = new Vector3(.937f, .174f, -.304f);
    void Mujigae()
    {
        if (nSun) { nSun.transform.rotation = Quaternion.LookRotation(-HaeW); nSun.color = new Color(1, .72f, .42f); nSun.intensity = nI * Nt("개인해", 1.15f) * muji; nSun.shadowStrength = 1; } if (nSky) { nSky.SetVector("_SunDir", HaeW); nSky.SetVector("_BowDir", new Vector3(-HaeW.x, -HaeW.y, -HaeW.z)); nSky.SetColor("_Top", new Color(.33f, .41f, .54f)); nSky.SetColor("_Mid", new Color(.50f, .57f, .68f)); nSky.SetColor("_Low", new Color(.80f, .76f, .74f)); }
        var g = new Color(.90f, .91f, .98f); RenderSettings.ambientSkyColor = g; RenderSettings.ambientEquatorColor = new Color(.86f, .82f, .80f); RenderSettings.ambientGroundColor = new Color(.52f, .47f, .44f); RenderSettings.fogColor = new Color(.64f, .65f, .70f); RenderSettings.fogDensity = Nt("개인안개", .0105f); nPv.intensityMultiplier.Override(Nt("개인벽", 1.0f)); nCa.colorFilter.Override(new Color(1.02f, .995f, .975f)); nCa.postExposure.Override(Nt("개인노출", .10f)); nCa.saturation.Override(4); Shader.SetGlobalVector("_Dark", new Vector4(1, .955f, .90f, 1));
    }

    // ── 젖은 땅 ── 색이 짙어지고 번들거림. 군데군데 물이 고여서 더 비침
    static Texture2D gonmul; readonly List<(Material m, Color c, float n)> ttang = new List<(Material, Color, float)>();
    void Jeot(float w)
    {
        if (!jeot)
        {
            jeot = true; ttang.Clear(); if (!gonmul) { const int S = 256; gonmul = new Texture2D(S, S, TextureFormat.RGBA32, true, true) { name = "고인 물", wrapMode = TextureWrapMode.Repeat }; var p = new Color32[S * S]; for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float n = Mathf.PerlinNoise(x * .043f + 7, y * .043f + 3) * .62f + Mathf.PerlinNoise(x * .11f, y * .11f + 40) * .28f + Mathf.PerlinNoise(x * .31f + 9, y * .31f) * .10f; p[y * S + x] = new Color32(0, 0, 0, (byte)(255 * Mathf.Lerp(.60f, .95f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.50f, .62f, n))))); } gonmul.SetPixels32(p); gonmul.Apply(true, true); }
            foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { bool on = false; var t = r.transform; for (int i = 0; i < 3 && t && !on; i++, t = t.parent) foreach (var q in TtangN) if (t.name.StartsWith(q)) { on = true; break; } if (!on) continue; foreach (var m in r.materials) if (m.HasProperty("_BaseColor") && m.HasProperty("_Smoothness")) { ttang.Add((m, m.GetColor("_BaseColor"), m.HasProperty("_BumpScale") ? m.GetFloat("_BumpScale") : 1)); if (m.HasProperty("_MetallicGlossMap")) m.SetTexture("_MetallicGlossMap", gonmul); } } if (ttang.Count == 0) Note("젖을 땅 없음 " + scene);
        }
        foreach (var (m, c, n) in ttang) { float d = 1 - Nt("젖은색", .42f) * w; m.SetColor("_BaseColor", new Color(c.r * d, c.g * d, c.b * d * 1.03f, c.a)); m.SetFloat("_Smoothness", Mathf.Lerp(.15f, Nt("번들", .96f), w)); if (m.HasProperty("_BumpScale")) m.SetFloat("_BumpScale", n * Mathf.Lerp(1, .45f, w)); }
    }
    // 비치는 그림은 낮에 구워 둔 거라 지금 하늘로 다시 찍음
    IEnumerator Bichim() { yield return null; yield return null; if (!nR) yield break; QualitySettings.realtimeReflectionProbes = true; nR.mode = ReflectionProbeMode.Realtime; nR.refreshMode = ReflectionProbeRefreshMode.ViaScripting; nR.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing; nR.intensity = 1; nR.RenderProbe(); nBich = true; } bool nBich;

    // ── 빗방울 ── 카메라 앞쪽에만 뿌림. 천막이든 지붕이든 위에서 처음 걸리는 데까지만 내려오고 거기서 튐
    class Bibang : MonoBehaviour
    {
        public float rate; public Color lit; ParticleSystem drop, hit, ring; readonly Dictionary<int, float> top = new Dictionary<int, float>(); readonly List<(float at, Vector3 p)> fall = new List<(float, Vector3)>(); Camera cam; float owe;
        static ParticleSystem Make(string n, Transform up, Material m, ParticleSystemRenderMode mode, int max, float grav)
        {
            var o = new GameObject(n); o.SetActive(false); o.transform.SetParent(up, false); var p = o.AddComponent<ParticleSystem>(); var a = p.main; a.loop = false; a.playOnAwake = false; a.simulationSpace = ParticleSystemSimulationSpace.World; a.maxParticles = max; a.gravityModifier = grav; a.startSpeed = 0; var e = p.emission; e.enabled = false; var s = p.shape; s.enabled = false; var q = o.GetComponent<ParticleSystemRenderer>(); q.sharedMaterial = m; q.renderMode = mode; q.shadowCastingMode = ShadowCastingMode.Off; q.receiveShadows = false; q.maxParticleSize = .3f; if (mode == ParticleSystemRenderMode.Stretch) { q.velocityScale = .034f; q.lengthScale = 1; } o.SetActive(true); p.Play(); return p;
        }
        static Material mul; internal static Material Mul() { if (mul) return mul; mul = new Material(IyArt.One.puff) { name = "빗방울" }; mul.SetColor("_BaseColor", new Color(1, 1, 1, .8f)); return mul; }
        static Material rim; static Material Rim() { if (rim) return rim; const int S = 64; var t = new Texture2D(S, S, TextureFormat.RGBA32, true) { name = "물 동그라미" }; var p = new Color32[S * S]; for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float r = new Vector2(x - 31.5f, y - 31.5f).magnitude / 31.5f, a = Mathf.Exp(-Mathf.Pow((r - .80f) / .085f, 2)) + .4f * Mathf.Exp(-Mathf.Pow((r - .45f) / .07f, 2)); p[y * S + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(a))); } t.SetPixels32(p); t.Apply(true, true); rim = new Material(Mul()) { name = "물 동그라미" }; rim.mainTexture = t; if (rim.HasProperty("_BaseMap")) rim.SetTexture("_BaseMap", t); return rim; }
        void Awake()
        {
            drop = Make("빗줄기", transform, Mul(), ParticleSystemRenderMode.Stretch, 2400, 0); hit = Make("튐", transform, Mul(), ParticleSystemRenderMode.Stretch, 900, 1.4f); ring = Make("동그라미", transform, Rim(), ParticleSystemRenderMode.HorizontalBillboard, 700, 0); var c = ring.sizeOverLifetime; c.enabled = true; c.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .12f), new Keyframe(1, 1))); var f = ring.colorOverLifetime; f.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.55f, .4f), new GradientAlphaKey(0, 1) }); f.color = g;
        }
        float Top(float x, float z)
        {
            int ix = Mathf.FloorToInt(x * 4), iz = Mathf.FloorToInt(z * 4), k = ix * 8192 + iz; if (top.TryGetValue(k, out var y)) return y; float px = (ix + .5f) / 4, pz = (iz + .5f) / 4; y = -1; for (float h = 6.0f; h > .32f; h -= .2f) if (Nunal.Full(new Vector3(px, h, pz))) { y = h + .10f; break; }
            if (y < 0) { y = 0; var hs = Physics.RaycastAll(new Vector3(px, 3.0f, pz), Vector3.down, 6, Gil.Mask, QueryTriggerInteraction.Ignore); float best = -9; foreach (var h in hs) if (h.point.y > best && !(h.collider is CapsuleCollider or CharacterController)) best = h.point.y; if (best > -9) y = best; } return top[k] = y;
        }
        void LateUpdate()
        {
            if (!cam) cam = Camera.main; if (!cam) return; float dt = Time.deltaTime, now = Time.time; var ct = cam.transform; var fw = ct.forward; fw.y = 0; fw = fw.normalized; var c = ct.position + fw * 4.2f; owe += rate * dt; int n = Mathf.Min((int)owe, 90); owe = Mathf.Min(owe - n, 2); var e = new ParticleSystem.EmitParams();
            for (int i = 0; i < n; i++) { float r = 8.2f * Mathf.Sqrt(Random.value), a = Random.value * 6.2832f, x = c.x + Mathf.Cos(a) * r, z = c.z + Mathf.Sin(a) * r, t = Top(x, z), y0 = ct.position.y + Random.Range(2.4f, 5.2f), sp = Random.Range(7.4f, 9.4f), life = (y0 - t) / sp; if (life < .06f) continue; e.position = new Vector3(x - .6f * life, y0, z); e.velocity = new Vector3(.6f, -sp, 0); e.startLifetime = life; e.startSize = Random.Range(.008f, .017f); e.startColor = lit; drop.Emit(e, 1); if (fall.Count < 1500) fall.Add((now + life, new Vector3(x, t, z))); }
            for (int i = fall.Count - 1; i >= 0; i--)
            {
                if (fall[i].at > now) continue; var p = fall[i].p; fall[i] = fall[fall.Count - 1]; fall.RemoveAt(fall.Count - 1); var d = p - ct.position; if (d.sqrMagnitude > 90) continue; var col = lit; col.a *= .9f; for (int k = 0; k < 2; k++) { e.position = p + Vector3.up * .012f; e.velocity = new Vector3(Random.Range(-.7f, .7f), Random.Range(.7f, 1.5f), Random.Range(-.7f, .7f)); e.startLifetime = Random.Range(.09f, .17f); e.startSize = Random.Range(.007f, .012f); e.startColor = col; hit.Emit(e, 1); }
                if (p.y < 1.2f) { var c2 = lit; c2.a *= .62f; e.position = p + Vector3.up * .010f; e.velocity = Vector3.zero; e.startLifetime = Random.Range(.22f, .40f); e.startSize = Random.Range(.07f, .17f); e.startColor = c2; ring.Emit(e, 1); }
            }
        }
    }

    // ── 천둥 ── 번쩍하고 조금 있다가 우르릉. 가까울수록 빨리, 크게. 해를 잠깐 창밖 번개로 씀
    IEnumerator Cheondung(float k)
    {
        StartCoroutine(Beonjjeok(k)); yield return new WaitForSeconds(Mathf.Lerp(1.9f, .22f, k)); var s = ear; if (s) s.PlayOneShot(Ureureung(k > .5f), Mathf.Lerp(.35f, .85f, k));
    }
    static AudioClip Ureureung(bool near)
    {
        float a = 0, b = 0, c = 0; var burst = near ? new[] { (0f, 1.7f, 8f, 500f), (.10f, 1.2f, 6f, 300f), (.27f, 1.0f, 4.5f, 90f), (.75f, .62f, 1.5f, 9f), (1.6f, .55f, 1.2f, 6f), (2.7f, .34f, 1.1f, 5f) } : new[] { (0f, .5f, 1.4f, 5f), (.7f, .8f, 1.5f, 6f), (1.7f, .7f, 1.1f, 4f), (3.0f, .5f, 1.0f, 4f) };
        return Sfx.New(near ? "iy천둥앞" : "iy천둥뒤", 5.6f, (t, r) => { float w = (float)r.NextDouble() * 2 - 1, cut = near ? .045f + .40f * Mathf.Exp(-t * 7) : .032f, e = 0; a += (w - a) * cut; b += (a - b) * Mathf.Min(1, cut * 2.4f); c += (b - c) * .004f; foreach (var (at, g, d, up) in burst) { float x = t - at; if (x > 0) e += g * Mathf.Exp(-x * d) * Mathf.Min(1, x * up); } float o = (b - c) * e * (near ? 7.5f : 8.5f) * (.82f + .18f * Mathf.Sin(t * 37 + 3 * Mathf.Sin(t * 5))); return (float)System.Math.Tanh(o) * .86f * Mathf.Clamp01((5.6f - t) * 2); });
    }
    IEnumerator Beonjjeok(float k)
    {
        var s = RenderSettings.sun; if (!s) yield break; var (q, c, i, on, st) = (s.transform.rotation, s.color, s.intensity, s.enabled, s.shadowStrength); var sky = RenderSettings.skybox; float ex = sky && sky.HasProperty("_Exposure") ? sky.GetFloat("_Exposure") : 1; var dark = Shader.GetGlobalVector("_Dark"); s.enabled = true; s.color = new Color(.78f, .87f, 1); s.shadowStrength = 1; s.transform.rotation = Quaternion.LookRotation(-new Vector3(.30f, .46f, .84f)); float room = Bam.K > .3f ? 9 : 1, big = nI * Mathf.Lerp(.5f, 1.5f, k) * room;
        float flat = Shader.GetGlobalFloat("_Flat"); void On(float w) { Shader.SetGlobalFloat("_Flat", flat * (1 - w)); s.intensity = i + big * w; if (sky) sky.SetFloat("_Exposure", ex + 1.7f * w * Mathf.Lerp(.5f, 1, k)); Shader.SetGlobalVector("_Dark", Vector4.Lerp(dark, new Vector4(.88f, .96f, 1.14f, 1), w)); }
        foreach (var (w, sec) in new[] { (1f, .055f), (.12f, .05f), (.85f, .07f), (.35f, .04f), (.6f, .05f) }) { On(w); yield return new WaitForSeconds(sec); } for (float t = 0; t < .28f; t += Time.deltaTime) { On(.6f * (1 - t / .28f)); yield return null; } On(0); if (s) { s.transform.rotation = q; s.color = c; s.intensity = i; s.enabled = on; s.shadowStrength = st; }
    }

    // ── 우산 ── 왼손에 들고 씀. 살짝 흔들리고 뒤로 조금 기움
    void Usan(Baeu b)
    {
        if (b.jit) b.jit.hanson = true; var t = Jipo("us2", null); var late = new GameObject("쓴 우산").AddComponent<Late>(); left.Add(late.gameObject); Mohjim(b, 1, .9f); float sd = Random.Range(0, 9f), h = b.big ? 1.10f : .76f, wx = b.big ? -.330f : -.265f, wz = b.big ? .10f : .09f;      // 대가 얼굴 앞을 안 지나가게 옆으로 듦
        late.go = () => { if (!t || !b) { if (t) Destroy(t.gameObject); Destroy(late.gameObject); return; } var z = b.transform; var w = z.TransformPoint(wx, h, wz); Son1(b, 1, w, 1); var p = SonJari(b, 1, w); float s = Time.time + sd; t.SetPositionAndRotation(p, z.rotation * Quaternion.Euler(-7 + Mathf.Sin(s * 1.1f) * 1.6f, 0, -9 + Mathf.Sin(s * .8f) * 1.8f) * Quaternion.Euler(0, 25, 0)); };
    }
}
