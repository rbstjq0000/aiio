using UnityEngine;

// 애들 목소리. 글자마다 가운뎃소리(모음)에 맞는 울림을 만들어서 빠르게 웅얼거림. 녹음한 게 아니라 전부 계산으로 만든 소리
public static class Voice
{
    const int Rate = 32000;
    // ㅏㅐㅑㅒㅓㅔㅕㅖㅗㅘㅙㅚㅛㅜㅝㅞㅟㅠㅡㅢㅣ. 시작 울림 두 개, 끝 울림 두 개
    static readonly float[,] V = { { 860, 1450, 860, 1450 }, { 640, 2050, 640, 2050 }, { 380, 2500, 860, 1450 }, { 380, 2500, 640, 2050 }, { 680, 1120, 680, 1120 }, { 580, 2150, 580, 2150 }, { 380, 2500, 680, 1120 }, { 380, 2500, 580, 2150 }, { 480, 860, 480, 860 }, { 440, 820, 860, 1450 }, { 440, 820, 640, 2050 }, { 480, 1500, 540, 2000 }, { 380, 2400, 480, 860 },
        { 390, 800, 390, 800 }, { 390, 800, 680, 1120 }, { 390, 800, 580, 2150 }, { 390, 900, 350, 2450 }, { 360, 2400, 390, 800 }, { 420, 1450, 420, 1450 }, { 420, 1450, 350, 2500 }, { 340, 2650, 340, 2650 } };
    // 첫소리. 0 없음, 1 콧소리, 2 터지는 소리, 3 쓸리는 소리
    static readonly int[] C = { 2, 2, 1, 2, 2, 1, 1, 2, 2, 3, 3, 0, 2, 2, 2, 2, 2, 2, 3 };

    public static bool eopsi;      // 켜면 소리 없이 길이만. 이야기에서 웅얼거리는 소리가 싫다고 해서 뺌(2026-12-31 사용자)
    public static float Say(AudioSource a, string s, float high, float vol = .32f)
    {
        var syl = new System.Collections.Generic.List<int>(); foreach (var c in s) if (c >= '가' && c <= '힣') syl.Add(c - '가'); else if (c == ' ' || c == ',' || c == '.') syl.Add(-1); if (syl.Count == 0) return 0;
        bool ask = s.EndsWith("?"), yell = s.Contains("!"); float beat = yell ? .088f : .080f, total = 0; foreach (var c in syl) total += c < 0 ? .045f : beat; total += .09f;
        if (eopsi) return total; var d = new float[(int)(total * Rate)]; var r = new System.Random(s.GetHashCode()); float at = 0, ph = 0; var y = new float[3, 2]; float loud = 1e-4f;
        for (int n = 0; n < syl.Count; n++)
        {
            if (syl[n] < 0) { at += .045f; continue; }
            int lead = syl[n] / 588, vow = syl[n] % 588 / 28, tail = syl[n] % 28; bool last = n == syl.Count - 1; float len = beat + (last ? .08f : 0), f0 = 262 * high * Mathf.Lerp(1.07f, .90f, n / (float)syl.Count) * (1 + ((float)r.NextDouble() - .5f) * .13f) * (yell ? 1.16f : 1); int i0 = (int)(at * Rate), m = (int)(len * Rate); int kind = C[lead]; float breath = 0;
            for (int i = 0; i < m && i0 + i < d.Length; i++)
            {
                float t = i / (float)Rate, u = t / len, g = Mathf.SmoothStep(0, 1, Mathf.Clamp01(u * 2.6f)), rise = last && ask ? 1 + .38f * u * u : 1; ph += f0 * rise * (1 + .012f * Mathf.Sin(t * 38)) / Rate; float q = Mathf.Repeat(ph, 1), saw = q < .62f ? Mathf.Sin(q / .62f * Mathf.PI) * (1 - q * .4f) : -.35f * Mathf.Sin((q - .62f) / .38f * Mathf.PI), noise = (float)r.NextDouble() * 2 - 1;
                float on = kind == 2 ? Mathf.Clamp01((t - .012f) * 160) : kind == 3 ? Mathf.Clamp01((t - .026f) * 90) : kind == 1 ? .35f + .65f * Mathf.Clamp01((t - .012f) * 80) : Mathf.Clamp01(t * 130), off = Mathf.Clamp01((len - t) / (tail > 0 ? .030f : .016f)); breath += (noise - breath) * .5f;
                float x = saw * on * off + noise * .025f * on * off, o = 0; float f1 = Mathf.Lerp(V[vow, 0], V[vow, 2], g) * 1.10f, f2 = Mathf.Lerp(V[vow, 1], V[vow, 3], g) * 1.10f;
                for (int k = 0; k < 3; k++) { float fr = k == 0 ? f1 : k == 1 ? f2 : 3500, bw = k == 0 ? 95 : k == 1 ? 130 : 260, rr = Mathf.Exp(-Mathf.PI * bw / Rate), b1 = 2 * rr * Mathf.Cos(2 * Mathf.PI * fr / Rate), z = x * (1 - rr) + b1 * y[k, 0] - rr * rr * y[k, 1]; y[k, 1] = y[k, 0]; y[k, 0] = z; o += z * (k == 0 ? 1 : k == 1 ? .75f : .28f); }
                if (kind == 2) o += (noise - breath) * .16f * Mathf.Exp(-Mathf.Abs(t - .006f) * 420); if (kind == 3) o += (noise - breath) * .13f * Mathf.Exp(-Mathf.Pow((t - .016f) / .014f, 2));
                d[i0 + i] += o; loud = Mathf.Max(loud, Mathf.Abs(d[i0 + i]));
            }
            at += len;
        }
        for (int i = 0; i < d.Length; i++) d[i] = d[i] / loud * .8f; var clip = AudioClip.Create("말", d.Length, 1, Rate, false); clip.SetData(d, 0); a.pitch = 1; a.PlayOneShot(clip, vol * (yell ? 1.25f : 1)); Object.Destroy(clip, total + 1); return total;
    }
}
