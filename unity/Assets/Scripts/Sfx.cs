using System.Collections.Generic;
using UnityEngine;

// 짧은 소리. 놀이마다 뽑아 둔 소리(Audio/Resources/sori/놀이/이름_번호.wav)가 있으면 그걸 쓰고, 없으면 그때 만들어 씀.
// 마음에 안 드는 소리는 파일만 지우면 예전 소리로 돌아감. 뽑는 법은 unity/sori/hyo.py
public static class Sfx
{
    const int Rate = 32000; static readonly Dictionary<string, AudioClip> made = new Dictionary<string, AudioClip>();

    static float ppigeok = -1;
    public static void Play(AudioSource a, string name, float vol = 1, float pitch = 1)
    {
        if (!a || !a.isActiveAndEnabled) return; if (name == "creak") { if (Time.unscaledTime - ppigeok < .15f) return; ppigeok = Time.unscaledTime; }      // 그네를 미리 흔들어 놓을 때 삐걱 소리가 한꺼번에 나던 것
        var c = name == "clap" ? Nae() : name == "coin" ? Jin(name) : null; if (!c) c = Take(Who(a), name); if (!c) c = Jin(name); if (!c && (!made.TryGetValue(name, out c) || !c)) made[name] = c = Make(name);
        heard?.Invoke(Who(a), name, c.name); nan?.Invoke(name, vol); a.pitch = pitch; a.PlayOneShot(c, vol); nae?.Invoke(a, name, vol, pitch);
    }
    public static System.Action<AudioSource, string, float, float> nae;      // 동네에서 친구한테도 들리게(DongBi)
    public static System.Action<string, string, string> heard;      // 시험 때만. 놀이, 부른 이름, 진짜로 난 소리

    public static AudioClip Clip(string name) { var f = Take("all", name); heard?.Invoke("all", name, f ? f.name : "계산"); if (f) return f; if (!made.TryGetValue(name, out var c) || !c) made[name] = c = Make(name); return c; }      // 계속 틀어 둘 때

    // 뽑아 둔 소리. 놀이 하나 것을 처음 쓸 때 한꺼번에 불러 둠
    class Kit { public readonly List<AudioClip> all = new List<AudioClip>(); public int last = -1; }
    static readonly Dictionary<string, Dictionary<string, Kit>> kits = new Dictionary<string, Dictionary<string, Kit>>(); static readonly Dictionary<AudioSource, string> who = new Dictionary<AudioSource, string>();
    static Dictionary<string, Kit> Kits(string game)
    {
        if (kits.TryGetValue(game, out var d)) return d;
        kits[game] = d = new Dictionary<string, Kit>();
        foreach (var c in Resources.LoadAll<AudioClip>("sori/" + game)) { int i = c.name.LastIndexOf('_'); if (i < 1) continue; var n = c.name.Substring(0, i); if (!d.TryGetValue(n, out var k)) d[n] = k = new Kit(); k.all.Add(c); }
        return d;
    }
    // 어느 놀이가 부르는지. 소리 나는 데가 놀이 물건에 붙어 있어서 거기 달린 클래스 이름으로 앎. 고무 딱지만 따로
    static string Who(AudioSource a)
    {
        if (!who.TryGetValue(a, out var g)) { g = ""; foreach (var m in a.GetComponents<MonoBehaviour>()) if (m && Kits(m.GetType().Name).Count > 0) { g = m.GetType().Name; break; } who[a] = g; }
        return g == "Ddak" && a.TryGetComponent<Ddak>(out var d) && d.rubber ? "Gomu" : g;
    }
    // 진짜로 녹음한 것(sori/jin). 놀이마다 따로 만든 소리가 없으면 계산한 것보다 이걸 먼저 씀. 받은 데는 docs/소리출처.md
    static readonly Dictionary<string, string> gat = new Dictionary<string, string> { { "hwik", "whoosh" }, { "chal", "slap" }, { "flap", "sarak" }, { "tagak", "tok" } };
    public static AudioClip Jin(string n) { if (Boot.Test && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-hamoff") > 0) return null; return Take("jin", gat.TryGetValue(n, out var g) ? g : n); }
    static AudioClip Take(string game, string name)      // 바로 앞에 난 것은 빼고 고름
    {
        if (game == "" || !Kits(game).TryGetValue(name, out var k)) return null;
        int n = k.all.Count, i = n < 2 ? 0 : k.last < 0 ? Random.Range(0, n) : (k.last + Random.Range(1, n)) % n; k.last = i; return k.all[i];
    }

    // 오락기 삑삑 소리. f에서 g로 미끄러짐
    public static void Bip(AudioSource a, float f, float g, float sec, float vol)
    {
        if (!a) return;
        var k = $"b{f:0}-{g:0}-{sec:0.00}";
        if (!made.TryGetValue(k, out var c) || !c)
        {
            float p = 0; made[k] = c = Fill(k, sec, (t, r) => { float u = t / sec; p += f * Mathf.Pow(g / f, u) / Rate; return (Mathf.Repeat(p, 1) < .5f ? .5f : -.5f) * Mathf.Pow(1 - u, 1.4f); });
        }
        a.pitch = 1; a.PlayOneShot(c, vol);
    }

    // 진짜로 녹음한 사람들 소리(Audio/Resources/ham). 골, 와아0, 와아1, 짝0~3. 없으면 null이니 계산한 것을 대신 틀 것
    static readonly Dictionary<string, AudioClip> ham = new Dictionary<string, AudioClip>(); public static AudioClip Ham(string n) { if (Boot.Test && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-hamoff") > 0) return null; if (!ham.TryGetValue(n, out var c) || !c) ham[n] = c = Resources.Load<AudioClip>("ham/" + n); return c; }
    public static AudioClip Jjak() => Ham("짝" + Random.Range(0, 6));      // 여럿이 한 번 짝
    public static AudioClip Nae(int i = -1) => Ham("내짝" + (i < 0 ? Random.Range(0, 5) : i % 5));      // 혼자 한 번 짝. 진짜 녹음
    public static AudioClip Geureut() => Ham("그릇" + Random.Range(0, 6));

    // 물건마다 제 소리를 그 자리에서 만들 때
    public static AudioClip New(string n, float sec, System.Func<float, System.Random, float> f) { if (!made.TryGetValue(n, out var c) || !c) made[n] = c = Fill(n, sec, f); return c; }
    public static System.Action<string, float> nan;      // 시험 때만. 난 소리 이름이랑 크기
    public static void Play(AudioSource a, AudioClip c, float vol = 1, float pitch = 1) { if (!a || !a.isActiveAndEnabled) return; nan?.Invoke(c ? c.name : "없음", vol); a.pitch = pitch; a.PlayOneShot(c, vol); }

    static AudioClip Fill(string n, float sec, System.Func<float, System.Random, float> f)
    {
        var d = new float[(int)(sec * Rate)]; var r = new System.Random(n.GetHashCode()); for (int i = 0; i < d.Length; i++) d[i] = Mathf.Clamp(f(i / (float)Rate, r), -1, 1);
        var c = AudioClip.Create(n, d.Length, 1, Rate, false); c.SetData(d, 0); return c;
    }

    static AudioClip Make(string n)
    {
        float lo = 0, lo2 = 0, amp = 0, ph = 0; float Noise(System.Random r) => (float)r.NextDouble() * 2 - 1;
        float Low(float x, float k) { lo += (x - lo) * k; return lo; }
        switch (n)
        {
            case "seal": return Fill(n, .42f, (t, r) => Low(Noise(r), .22f) * 1.3f * Mathf.Exp(-Mathf.Abs(t - .05f) * 30) + Mathf.Sin(t * 2 * Mathf.PI * (120 - 90 * t)) * .5f * Mathf.Exp(-t * 16) + Noise(r) * .05f * Mathf.Exp(-t * 6));            // 고무가 쩍 떨어짐
            case "shut": return Fill(n, .4f, (t, r) => Mathf.Sin(t * 2 * Mathf.PI * (82 - 60 * t)) * .95f * Mathf.Exp(-t * 15) + Low(Noise(r), .3f) * .9f * Mathf.Exp(-t * 50));
            case "rustle": return Fill(n, .6f, (t, r) => { if (r.NextDouble() < .006) amp = .3f + .7f * (float)r.NextDouble(); amp *= .9965f; float x = Noise(r), h = x - Low(x, .5f); return h * amp * .8f * Mathf.Sin(Mathf.Clamp01(t / .6f) * Mathf.PI); });   // 봉지 뜯기
            case "bite": return Fill(n, .22f, (t, r) => { if (r.NextDouble() < .012) amp = (float)r.NextDouble(); amp *= .985f; return Low(Noise(r), .55f) * amp * 1.5f * Mathf.Exp(-t * 9); });
            case "creak": return Fill(n, .38f, (t, r) => { ph += (190 - 90 * t + 30 * Mathf.Sin(t * 40)) / Rate; float s = Mathf.Repeat(ph, 1) * 2 - 1; return Low(s, .16f) * .55f * (.4f + .6f * Mathf.Abs(Mathf.Sin(t * 62))) * Mathf.Sin(Mathf.Clamp01(t / .38f) * Mathf.PI) + Mathf.Sin(t * 2 * Mathf.PI * 95) * .5f * Mathf.Exp(-t * 28); });   // 널빤지 삐걱
            case "coin": return Fill(n, .5f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 2350) + Mathf.Sin(t * 2 * Mathf.PI * 3710) * .6f) * .28f * Mathf.Exp(-t * 14) + (t > .13f ? (Mathf.Sin(t * 2 * Mathf.PI * 2790) + Mathf.Sin(t * 2 * Mathf.PI * 4300) * .5f) * .26f * Mathf.Exp(-(t - .13f) * 13) : 0));
            case "click": return Fill(n, .05f, (t, r) => (Low(Noise(r), .6f) * .8f + Mathf.Sin(t * 2 * Mathf.PI * 900) * .3f) * Mathf.Exp(-t * 110));
            // 놀이에서 쓰는 소리
            // 끈끈이 손: 쩍 붙기, 쭈욱 떨어지기, 늘어나기(이어 틀기), 착 받기, 휙
            case "jjeok": return Fill(n, .34f, (t, r) => { float w = Noise(r); ph += (62 + 40 * Mathf.Sin(t * 47)) / Rate; float b = Mathf.Exp(-Mathf.Repeat(ph, 1) * 7); return w * .9f * Mathf.Exp(-t * 210) + Low(w, .34f) * 1.9f * Mathf.Exp(-t * 58) + Mathf.Sin(6.2832f * (185 * t - 210 * t * t)) * .75f * Mathf.Exp(-t * 24) + lo * b * 1.1f * Mathf.Exp(-t * 11) * Mathf.Clamp01(t * 40); });
            case "jjuk": return Fill(n, .17f, (t, r) => { float u = t / .17f; ph += (70 + 330 * u * u) / Rate; float k = Mathf.Repeat(ph, 1); return ((Low(Noise(r), .5f) * 1.5f + Mathf.Sin(6.2832f * k * 3) * .5f) * Mathf.Exp(-k * 5) * (.35f + .65f * u) + (u > .86f ? Noise(r) * .8f * Mathf.Exp(-(u - .86f) * 40) : 0)) * Mathf.Clamp01(t * 300) * Mathf.Clamp01((1 - u) * 9); });
            case "stretch": return Fill(n, 1, (t, r) => { float k = Mathf.Repeat(t * 44 + .16f * Mathf.Sin(6.2832f * t * 3), 1), a = .6f + .4f * Mathf.Sin(6.2832f * t * 7); return (Mathf.Sin(6.2832f * k * 9) * .5f + Low(Noise(r), .4f) * .9f) * Mathf.Exp(-k * 6.5f) * Mathf.Clamp01(k * 30) * a * .8f; });
            case "chak": return Fill(n, .22f, (t, r) => { float w = Noise(r); return w * .7f * Mathf.Exp(-t * 160) + Low(w, .55f) * 1.7f * Mathf.Exp(-t * 62) + Mathf.Sin(6.2832f * (260 * t - 320 * t * t)) * .7f * Mathf.Exp(-t * 34) + Mathf.Sin(6.2832f * 940 * t) * .18f * Mathf.Exp(-t * 60); });
            case "hwik": return Fill(n, .20f, (t, r) => { float u = t / .20f, w = Noise(r); lo += (w - lo) * (.10f + .35f * Mathf.Sin(u * Mathf.PI)); lo2 += (lo - lo2) * .06f; return (lo - lo2) * 1.9f * Mathf.Pow(Mathf.Sin(u * Mathf.PI), 2.2f); });
            case "slap": return Fill(n, .26f, (t, r) => (Low(Noise(r), .45f) * 1.5f * Mathf.Exp(-t * 42) + Mathf.Sin(t * 2 * Mathf.PI * (170 - 260 * t)) * .8f * Mathf.Exp(-t * 26)) + Noise(r) * .35f * Mathf.Exp(-t * 130));
            case "glass": return Fill(n, .22f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 3120) + Mathf.Sin(t * 2 * Mathf.PI * 5230) * .55f + Mathf.Sin(t * 2 * Mathf.PI * 7410) * .25f) * .42f * Mathf.Exp(-t * 34) + Noise(r) * .3f * Mathf.Exp(-t * 240));
            case "wood": return Fill(n, .18f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 640) + Mathf.Sin(t * 2 * Mathf.PI * 1130) * .45f) * .55f * Mathf.Exp(-t * 48) + Low(Noise(r), .4f) * .5f * Mathf.Exp(-t * 120));
            case "clack": return Fill(n, .16f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 1480) + Mathf.Sin(t * 2 * Mathf.PI * 2350) * .6f) * .5f * Mathf.Exp(-t * 60) + Noise(r) * .5f * Mathf.Exp(-t * 170));
            case "flick": return Fill(n, .12f, (t, r) => Mathf.Sin(t * 2 * Mathf.PI * (420 + 900 * t)) * .5f * Mathf.Exp(-t * 46) + Noise(r) * .35f * Mathf.Exp(-t * 110));
            case "splash": return Fill(n, .55f, (t, r) => { float x = Noise(r); return (x - Low(x, .12f)) * .6f * Mathf.Exp(-t * 9) * Mathf.Clamp01(t * 60) + Mathf.Sin(t * 2 * Mathf.PI * (300 + 500 * t)) * .35f * Mathf.Exp(-t * 18); });
            case "whoosh": return Fill(n, .34f, (t, r) => { float u = t / .34f; float x = Low(Noise(r), .10f + .28f * Mathf.Sin(u * Mathf.PI)); return x * 1.5f * Mathf.Sin(u * Mathf.PI); });
            case "cannon": return Fill(n, .5f, (t, r) => Mathf.Sin(t * 2 * Mathf.PI * (150 - 160 * t)) * .9f * Mathf.Exp(-t * 11) + Low(Noise(r), .35f) * .9f * Mathf.Exp(-t * 24));
            case "boom": return Fill(n, .8f, (t, r) => Low(Noise(r), .16f) * 2.1f * Mathf.Exp(-t * 6.5f) + Mathf.Sin(t * 2 * Mathf.PI * (74 - 40 * t)) * .8f * Mathf.Exp(-t * 7));
            case "kick": return Fill(n, .24f, (t, r) => Mathf.Sin(t * 2 * Mathf.PI * (210 - 480 * t)) * .95f * Mathf.Exp(-t * 20) + Low(Noise(r), .5f) * .7f * Mathf.Exp(-t * 80));
            case "tin": return Fill(n, .6f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 910) + Mathf.Sin(t * 2 * Mathf.PI * 1570) * .7f + Mathf.Sin(t * 2 * Mathf.PI * 2680) * .5f) * .36f * Mathf.Exp(-t * 9) * (.7f + .3f * Mathf.Sin(t * 90)) + Noise(r) * .6f * Mathf.Exp(-t * 90));
            case "yay": return Fill(n, .75f, (t, r) => { int k = Mathf.Min(3, (int)(t / .11f)); float f = new[] { 523f, 659, 784, 1047 }[k], u = t - k * .11f; ph += f / Rate; return (Mathf.Repeat(ph, 1) < .5f ? .28f : -.28f) * Mathf.Exp(-u * (k == 3 ? 5 : 9)); });
            case "aww": return Fill(n, .7f, (t, r) => { int k = Mathf.Min(2, (int)(t / .18f)); float f = new[] { 392f, 330, 247 }[k], u = t - k * .18f; ph += f / Rate; return (Mathf.Repeat(ph, 1) < .5f ? .24f : -.24f) * Mathf.Exp(-u * (k == 2 ? 5 : 8)); });
            // 딱지치기. 딱 하는 소리는 종이가 바닥을 때린 소리, 바닥이 울린 소리, 골목 벽에 부딪혀 돌아온 소리를 겹침
            case "ttak": case "ttakbig":
            {
                bool big = n == "ttakbig"; float sec = big ? .85f : .45f; var d = new float[(int)(sec * Rate)]; var q = new System.Random(5); float a1 = 0, a2 = 0;
                for (int i = 0; i < d.Length; i++)
                {
                    float t = i / (float)Rate, x = Noise(q); a1 += (x - a1) * .62f; a2 += (x - a2) * .09f; float hi = a1 - a2;
                    d[i] = hi * 1.25f * Mathf.Exp(-t * 95) * Mathf.Clamp01(t * 9000) + (Mathf.Sin(t * 6.2832f * 1240) * .30f + Mathf.Sin(t * 6.2832f * 1930) * .16f) * Mathf.Exp(-t * 120) + Mathf.Sin(6.2832f * (175 * t - 210 * t * t)) * (big ? .95f : .55f) * Mathf.Exp(-t * 24) + hi * .20f * Mathf.Exp(-t * 26);
                }
                foreach (var (back, k) in big ? new[] { (.061f, .30f), (.118f, .20f), (.197f, .12f), (.283f, .07f) } : new[] { (.061f, .12f), (.118f, .06f) }) { int s = (int)(back * Rate); float w = 0; for (int i = d.Length - 1; i >= s; i--) { d[i] += d[i - s] * k; } for (int i = s; i < d.Length; i++) { w += (d[i] - w) * .75f; d[i] = w; } }
                float top = 1e-4f; foreach (var v in d) top = Mathf.Max(top, Mathf.Abs(v)); for (int i = 0; i < d.Length; i++) d[i] *= .95f / top; var c = AudioClip.Create(n, d.Length, 1, Rate, false); c.SetData(d, 0); return c;
            }
            // 문방구 물건 소리. ppi(사탕 피리), soom(부는 숨), pusi(바람 샘), pusi2(봉지 부푸는 거품), ppung(터질 때 뿡), ppyak(병아리)
            case "ppi": return Fill(n, 1, (t, r) => { float b = Noise(r); lo += (b - lo) * .5f; return Mathf.Sin(6.2832f * 1400 * t) * .55f + Mathf.Sin(6.2832f * 2800 * t) * .10f + (b - lo) * .16f; });
            case "soom": return Fill(n, 1, (t, r) => { float x = Noise(r); lo += (x - lo) * .22f; lo2 += (lo - lo2) * .05f; return (lo - lo2) * 1.5f * (.85f + .15f * Mathf.Sin(6.2832f * t * 5)); });
            case "pusi": return Fill(n, .55f, (t, r) => { float x = Noise(r); lo += (x - lo) * .35f; return (x - lo) * .8f * Mathf.Clamp01(t * 90) * Mathf.Exp(-t * 5); });
            case "pusi2": return Fill(n, 1, (t, r) => { if (r.NextDouble() < .010) amp = (float)r.NextDouble(); amp *= .985f; float x = Noise(r); lo += (x - lo) * .5f; return (x - lo) * (.25f + amp * .9f); });
            case "ppung": return Fill(n, .75f, (t, r) => { float u = t / .75f; ph += (118 - 46 * u + 26 * Mathf.Sin(6.2832f * t * 7)) / Rate; float k = Mathf.Repeat(ph, 1); lo += (Noise(r) - lo) * .3f; float s = (k < .32f ? 1 : -.35f) * Mathf.Exp(-k * 2.2f); lo2 += (s - lo2) * .30f; return (lo2 * .95f + lo * .5f * Mathf.Exp(-k * 5)) * Mathf.Clamp01(t * 70) * Mathf.Pow(1 - u, .7f); });
            case "ppyak": return Fill(n, .13f, (t, r) => { float u = t / .13f; ph += (3300 + 1500 * Mathf.Sin(Mathf.Clamp01(u * 1.3f) * Mathf.PI)) / Rate; return (Mathf.Sin(6.2832f * ph) * .6f + Mathf.Sin(12.566f * ph) * .14f) * Mathf.Sin(Mathf.Pow(u, .7f) * Mathf.PI); });
            case "boing": return Fill(n, .16f, (t, r) => Mathf.Sin(t * 2 * Mathf.PI * (240 + 900 * t)) * .7f * Mathf.Exp(-t * 30) + Low(Noise(r), .3f) * .5f * Mathf.Exp(-t * 90));      // 고무가 튐
            case "pop": return Fill(n, .13f, (t, r) => Mathf.Sin(t * 2 * Mathf.PI * (520 + 2600 * t)) * .75f * Mathf.Exp(-t * 34) + Noise(r) * .4f * Mathf.Exp(-t * 260));     // 뽑기 알 까는 소리
            case "rail": return Fill(n, 1f, (t, r) => { float w = Mathf.Sin(t * 2 * Mathf.PI * 118) * .32f + Mathf.Sin(t * 2 * Mathf.PI * 236) * .20f + Mathf.Sin(t * 2 * Mathf.PI * 472) * .10f; return (w + Low(Noise(r), .3f) * .35f) * (.8f + .2f * Mathf.Sin(t * 2 * Mathf.PI * 14)); });      // 집게 옮기는 모터. 1초가 딱 맞물림
            case "crank": return Fill(n, .62f, (t, r) => { float k = Mathf.Repeat(t, .088f); return (Low(Noise(r), .5f) * 1.1f + Mathf.Sin(t * 2 * Mathf.PI * 720) * .35f) * Mathf.Exp(-k * 95) * Mathf.Clamp01((.60f - t) * 12); });
            case "zip": return Fill(n, .30f, (t, r) => { float u = t / .30f, f = 90 + 420 * Mathf.Sin(Mathf.Clamp01(u * 1.15f) * Mathf.PI); ph += f / Rate; float k = Mathf.Repeat(ph, 1); return (Low(Noise(r), .7f) * 1.2f + (k < .4f ? .5f : -.3f)) * Mathf.Exp(-k * 4.5f) * .9f * Mathf.Clamp01((1 - u) * 6) * Mathf.Clamp01(t * 200); });   // 톱니 줄 뽑는 소리
            case "roar": return Fill(n, 1.15f, (t, r) => { float u = t / 1.15f, f = (62 + 46 * Mathf.Sin(Mathf.Clamp01(u * 1.4f) * Mathf.PI)) * (1 + .05f * Mathf.Sin(t * 170)); ph += f / Rate; float k = Mathf.Repeat(ph, 1), k2 = Mathf.Repeat(ph * 1.503f, 1); return Mathf.Clamp(((k * 2 - 1) * .55f + (k2 * 2 - 1) * .38f + Low(Noise(r), .16f) * 1.7f) * (.70f + .30f * Mathf.Sin(t * 2 * Mathf.PI * 27)) * 1.3f, -.85f, .85f) * Mathf.Clamp01(t * 14) * Mathf.Pow(1 - u, .8f); });      // 용이 우는 소리
            case "thunder": return Fill(n, .90f, (t, r) => Low(Noise(r), .035f + .35f * Mathf.Exp(-t * 22)) * 2.6f * (Mathf.Exp(-t * 4.2f) + .5f * Mathf.Exp(-Mathf.Abs(t - .22f) * 14)) * Mathf.Clamp01(t * 400));
            case "clang": return Fill(n, .55f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 2140) * .5f + Mathf.Sin(t * 2 * Mathf.PI * 3370) * .42f + Mathf.Sin(t * 2 * Mathf.PI * 5210) * .3f) * Mathf.Exp(-t * 15) * .7f + Noise(r) * .8f * Mathf.Exp(-t * 170) + Mathf.Sin(t * 2 * Mathf.PI * (260 - 300 * t)) * .55f * Mathf.Exp(-t * 34));   // 팽이끼리
            case "scrape": return Fill(n, .30f, (t, r) => { float x = Noise(r); return (x - Low(x, .3f)) * .7f * Mathf.Sin(Mathf.Clamp01(t / .30f) * Mathf.PI) * (.6f + .4f * Mathf.Sin(t * 420)); });
            case "wob": return Fill(n, .9f, (t, r) => { float f = 9 + 16 * t, k = Mathf.Repeat(t * f, 1); return (Low(Noise(r), .35f) * .9f + Mathf.Sin(t * 2 * Mathf.PI * 1250) * .25f) * Mathf.Exp(-k * 16) * (1 - t / .9f); });      // 넘어져서 달그락
            case "clap": if (Ham("내짝1") is var jj && jj) return jj; return Fill(n, .30f, (t, r) => { float x = Noise(r), b = Low(x, .28f); return (x - b) * 1.0f * Mathf.Exp(-t * 85) + b * 1.7f * Mathf.Exp(-t * 48) + (t > .031f ? (x - b) * .22f * Mathf.Exp(-(t - .031f) * 40) : 0); });   // 짝
            case "desk": return Fill(n, .42f, (t, r) => Mathf.Sin(t * 2 * Mathf.PI * (150 - 90 * t)) * .8f * Mathf.Exp(-t * 17) + Mathf.Sin(t * 2 * Mathf.PI * 330) * .30f * Mathf.Exp(-t * 26) + Low(Noise(r), .4f) * 1.1f * Mathf.Exp(-t * 60));     // 책상 탕
            case "blow": return Fill(n, .5f, (t, r) => { float u = t / .5f; float x = Noise(r); return (x - Low(x, .10f)) * .55f * Mathf.Sin(u * Mathf.PI); });
            case "gust": return Fill(n, .40f, (t, r) => { float u = t / .40f; return Low(Noise(r), .05f + .22f * Mathf.Exp(-u * 5)) * 2.0f * Mathf.Exp(-u * 4.2f) * Mathf.Clamp01(t * 90); });
            case "flap": return Fill(n, .55f, (t, r) => { float x = Noise(r), h = x - Low(x, .18f), beat = Mathf.Pow(Mathf.Max(0, Mathf.Sin(t * 2 * Mathf.PI * (15 - 9 * t))), 3); return h * .55f * beat * Mathf.Clamp01((.55f - t) * 5); });
            case "sarak": return Fill(n, .26f, (t, r) => { float u = t / .26f, x = Noise(r); lo += (x - lo) * (.18f + .4f * Mathf.Sin(u * Mathf.PI)); lo2 += (lo - lo2) * .12f; return (lo - lo2) * 1.1f * Mathf.Sin(u * Mathf.PI) * (.75f + .25f * Mathf.Sin(t * 520)); });      // 종이가 바람을 가름
            case "tagak": return Fill(n, .16f, (t, r) => { float x = Noise(r), h = x - Low(x, .35f); return h * .9f * Mathf.Exp(-t * 120) + (t > .045f ? h * .5f * Mathf.Exp(-(t - .045f) * 90) : 0) + Mathf.Sin(6.2832f * t * 610) * .16f * Mathf.Exp(-t * 60); });      // 종이 코가 땅에 닿음
            case "sabak": return Fill(n, .13f, (t, r) => { float w = Noise(r); lo += (w - lo) * .42f; lo2 += (lo - lo2) * .10f; return (lo - lo2) * 1.5f * Mathf.Exp(-t * 34) * Mathf.Clamp01(t * 260) + Low(w, .07f) * 1.6f * Mathf.Exp(-t * 60); });      // 모래 밟는 발
            case "chik": return Fill(n, .30f, (t, r) => { float w = Noise(r); lo += (w - lo) * .5f; lo2 += (lo - lo2) * .16f; return (lo - lo2) * 1.2f * Mathf.Clamp01(t * 60) * Mathf.Exp(-t * 9); });      // 모래에 미끄러지며 멈춤
            case "chal": return Fill(n, .20f, (t, r) => { float w = Noise(r); lo += (w - lo) * .62f; return lo * 2.0f * Mathf.Exp(-t * 85) + Low(w, .20f) * 1.4f * Mathf.Exp(-t * 34) + Mathf.Sin(6.2832f * t * (190 - 240 * t)) * .55f * Mathf.Exp(-t * 30); });      // 등짝을 손바닥으로
            case "simjang": return Fill(n, .42f, (t, r) => { float a = Mathf.Exp(-t * 26) * Mathf.Clamp01(t * 90), b = t > .15f ? Mathf.Exp(-(t - .15f) * 24) * Mathf.Clamp01((t - .15f) * 90) : 0; return Mathf.Sin(6.2832f * t * 52) * a * 1.1f + Mathf.Sin(6.2832f * t * 44) * b * .8f; });      // 두근
            case "hwak": return Fill(n, .24f, (t, r) => { float u = t / .24f, w = Noise(r); lo += (w - lo) * (.10f + .30f * Mathf.Sin(u * Mathf.PI)); lo2 += (lo - lo2) * .08f; return (lo - lo2) * 1.9f * Mathf.Pow(Mathf.Sin(u * Mathf.PI), 2); });      // 휙 돌아봄, 밀치기
            case "kung": return Fill(n, .32f, (t, r) => { ph += (62 + 90 * Mathf.Exp(-t * 36)) / Rate; return Mathf.Sin(6.2832f * ph) * .95f * Mathf.Exp(-t * 17) + Low(Noise(r), .26f) * 1.6f * Mathf.Exp(-t * 30); });      // 모래에 엉덩방아
            case "ppeong": return Fill(n, .34f, (t, r) => { ph += (74 + 150 * Mathf.Exp(-t * 34)) / Rate; float w = Noise(r); return Mathf.Sin(6.2832f * ph) * 1.0f * Mathf.Exp(-t * 15) * Mathf.Clamp01(t * 900) + Mathf.Sin(6.2832f * t * 382) * .22f * Mathf.Exp(-t * 30) + Low(w, .38f) * 1.5f * Mathf.Exp(-t * 95); });      // 가죽 공을 발등으로
            case "tong": return Fill(n, .26f, (t, r) => { ph += (96 + 70 * Mathf.Exp(-t * 40)) / Rate; return Mathf.Sin(6.2832f * ph) * .8f * Mathf.Exp(-t * 20) + Mathf.Sin(6.2832f * t * 455) * .10f * Mathf.Exp(-t * 26) + Low(Noise(r), .22f) * 1.0f * Mathf.Exp(-t * 60); });      // 공이 흙바닥에 튐
            case "teok": return Fill(n, .24f, (t, r) => { float w = Noise(r); ph += (128 - 170 * t) / Rate; return Low(w, .50f) * 1.7f * Mathf.Exp(-t * 78) + Mathf.Sin(6.2832f * ph) * .75f * Mathf.Exp(-t * 32) + (t > .035f ? Low(w, .3f) * .6f * Mathf.Exp(-(t - .035f) * 55) : 0); });      // 두 손에 척 잡힘
            case "ppeok": return Fill(n, .26f, (t, r) => { ph += (168 - 300 * t) / Rate; return Mathf.Sin(6.2832f * ph) * .9f * Mathf.Exp(-t * 26) + Low(Noise(r), .44f) * 1.4f * Mathf.Exp(-t * 70); });      // 손바닥이나 몸에 맞고 튕김
            case "tok": return Fill(n, .14f, (t, r) => (Low(Noise(r), .42f) * 1.2f * Mathf.Exp(-t * 90) + Mathf.Sin(t * 2 * Mathf.PI * (260 - 500 * t)) * .5f * Mathf.Exp(-t * 48)));
            case "fold": return Fill(n, .17f, (t, r) => { float x = Noise(r), h = x - Low(x, .30f); return h * (.35f * Mathf.Exp(-t * 26) + .85f * Mathf.Exp(-Mathf.Abs(t - .085f) * 130)); });
            case "press": return Fill(n, .24f, (t, r) => Mathf.Sin(t * 2 * Mathf.PI * (120 - 160 * t)) * .9f * Mathf.Exp(-t * 22) + (Noise(r) - Low(Noise(r), .4f)) * .30f * Mathf.Exp(-t * 34));
            case "rip": return Fill(n, .36f, (t, r) => { if (r.NextDouble() < .05) amp = .4f + .6f * (float)r.NextDouble(); amp *= .996f; float x = Noise(r); return (x - Low(x, .4f)) * amp * .9f * Mathf.Sin(Mathf.Clamp01(t / .36f) * Mathf.PI); });
            case "dip": return Fill(n, .5f, (t, r) => { ph += (340 + 520 * Mathf.Repeat(t * 7, 1)) / Rate; float x = Noise(r); return Mathf.Sin(ph * 6.2832f) * .30f * Mathf.Exp(-Mathf.Repeat(t * 7, 1) * 5) + (x - Low(x, .10f)) * .22f * Mathf.Exp(-t * 7); });
            case "ting": return Fill(n, .5f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 2093) * .5f + Mathf.Sin(t * 2 * Mathf.PI * 3136) * .35f + Mathf.Sin(t * 2 * Mathf.PI * 5274) * .12f) * .42f * Mathf.Exp(-t * 11) * Mathf.Clamp01(t * 400));
            case "pull": return Fill(n, .9f, (t, r) => { float u = t / .9f; ph += (150 + 190 * u) / Rate; return (Low(Noise(r), .06f + .10f * u) * 1.1f + Mathf.Sin(ph * 6.2832f) * .10f) * u * Mathf.Clamp01((.9f - t) * 25); });
            case "win": return Fill(n, 1.5f, (t, r) => { int k = Mathf.Min(5, (int)(t / .115f)); float f = new[] { 392f, 523.3f, 659.3f, 784, 659.3f, 1046.5f }[k], u = t - k * .115f; return (Mathf.Sin(u * 6.2832f * f) * .5f + Mathf.Sin(u * 6.2832f * f * 2) * .22f + Mathf.Sin(u * 6.2832f * f * 3.01f) * .10f) * .55f * Mathf.Exp(-u * (k == 5 ? 3.2f : 9)) * Mathf.Clamp01(u * 300); });
            case "lose": return Fill(n, 1.3f, (t, r) => { int k = Mathf.Min(3, (int)(t / .20f)); float f = new[] { 440f, 392, 349.2f, 293.7f }[k], u = t - k * .20f; return (Mathf.Sin(u * 6.2832f * f) * .5f + Mathf.Sin(u * 6.2832f * f * 2) * .18f) * .55f * Mathf.Exp(-u * (k == 3 ? 3 : 7)) * Mathf.Clamp01(u * 300); });
            default: return Fill(n, .16f, (t, r) => Low(Noise(r), .12f) * 1.6f * Mathf.Exp(-t * 30));                                                       // 발 디딤, 옷 스침
        }
    }
}
