using System.Collections.Generic;
using UnityEngine;

// 짧은 소리. 파일 없이 그때 만들어 씀
public static class Sfx
{
    const int Rate = 32000; static readonly Dictionary<string, AudioClip> made = new Dictionary<string, AudioClip>();

    public static void Play(AudioSource a, string name, float vol = 1, float pitch = 1)
    {
        if (!a) return;
        if (!made.TryGetValue(name, out var c) || !c) made[name] = c = Make(name);
        a.pitch = pitch; a.PlayOneShot(c, vol);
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
            default: return Fill(n, .16f, (t, r) => Low(Noise(r), .12f) * 1.6f * Mathf.Exp(-t * 30));                                                       // 발 디딤, 옷 스침
        }
    }
}
