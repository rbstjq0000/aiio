using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// 라디오에서 나오는 노래. 가락, 화음, 북을 여기 적어 두고 계산으로 연주함. 셋 다 새로 지은 것
// 가락 글자: a~g 음, ' 한 옥타브 위, , 아래, # 반음 위, . 끌기, - 쉬기. 한 글자가 여덟 토막 중 하나, | 는 마디
public static class Norae
{
    public const int Count = 3, Rate = 22050; static readonly Task<float[]>[] job = new Task<float[]>[Count]; static readonly AudioClip[] made = new AudioClip[Count];
    static readonly float[] Bpm = { 122, 78, 138 }; static readonly string[] Chord = { "Am F C G", "C G Am F", "Am Dm E Am" };
    static readonly string[] Tune = {
        "--------|--------|a.c'.ba.e|f.a.gf.c|e.g.c'.bg|b...d'...|a.c'.ba.e|f.a.c'.ba|g.e.g.c'.|b.....--|e'.e'd'c'.a.|c'.c'ba.f.|g.c'.e'.d'c'|d'...b...|e'.e'd'c'.a.|f'.e'c'a.c'.|e'.d'.c'.g.|a.......",
        "--------|--------|e..g..e.|d..g..b.|c'..b..a.|a..g..f.|e..g..c'.|b..a..g.|c'.d'.e'..c'|c'...a...|g'..e'..d'.|c'.......",
        "--------|--------|a.ac'.a.-|d'.d'f'.d'.-|e'.d'b.g#.-|a.b.c'.--|a.ac'.e'.-|f'.e'd'.a.-|b.c'd'.b.g#|a.....--|e'e'.c'e'.a'.|f'f'.d'f'.a.|g#.b.e'.d'b|c'.b.a...|e'e'.c'e'.a'.|f'.e'.d'.c'.|b.g#.b.d'.|a......." };
    static float Bar(int k) => 240 / Bpm[k]; static int Bars(int k) => Tune[k].Split('|').Length; public static float Len(int k) => Bar(k) * Bars(k) + .8f; public static float Intro(int k) => Bar(k) * 2;
    public static void Warm() { for (int k = 0; k < Count; k++) if (job[k] == null) { int q = k; job[k] = Task.Run(() => Play(q)); } }
    public static AudioClip Clip(int k) { if (made[k]) return made[k]; Warm(); var d = job[k].Result; made[k] = AudioClip.Create("라디오 노래" + k, d.Length, 1, Rate, false); made[k].SetData(d, 0); return made[k]; }

    static float Hz(float m) => 440 * Mathf.Pow(2, (m - 69) / 12); static int Note(char c) => c switch { 'c' => 60, 'd' => 62, 'e' => 64, 'f' => 65, 'g' => 67, 'a' => 69, _ => 71 };
    static float[] Play(int k)
    {
        float bar = Bar(k), step = bar / 8; int n = (int)(Len(k) * Rate); var o = new float[n]; var r = new System.Random(k * 7 + 3); var bars = Tune[k].Split('|'); var ch = Chord[k].Split(' ');
        // f 높이, kind 0 네모(가락) 1 톱니(뜯기) 2 둥근 것(베이스) 3 풍금
        void Add(float at, float len, float f, int kind, float vol)
        {
            int i0 = (int)(at * Rate), m = (int)((len + .12f) * Rate); float ph = 0, low = 0; for (int i = 0; i < m && i0 + i < n; i++)
            {
                float t = i / (float)Rate, vib = kind == 0 && t > .18f ? 1 + .009f * Mathf.Sin((t - .18f) * 36) : 1; ph += f * vib / Rate; ph -= Mathf.Floor(ph); float e = Mathf.Clamp01(t * (kind == 3 ? 12 : 160)) * Mathf.Clamp01((len - t) / .05f + (kind == 1 ? .4f : 0)) * (kind == 1 ? Mathf.Exp(-t * 7) : kind == 2 ? Mathf.Exp(-t * 2.2f) : kind == 0 ? .72f + .28f * Mathf.Exp(-t * 6) : 1); if (t > len + .05f && kind != 1) break;
                float x = kind == 0 ? (ph < .36f ? 1 : -.56f) : kind == 1 ? ph * 2 - 1 : kind == 2 ? Mathf.Sin(ph * 6.2832f) + .35f * Mathf.Sin(ph * 12.566f) : Mathf.Sin(ph * 6.2832f) + .5f * Mathf.Sin(ph * 12.566f) + .25f * Mathf.Sin(ph * 25.13f); low += (x - low) * (kind == 0 ? .42f : kind == 1 ? .30f : .8f); o[i0 + i] += low * e * vol;
            }
        }
        void Drum(float at, int kind, float vol) { int i0 = (int)(at * Rate), m = (int)((kind == 0 ? .16f : kind == 1 ? .17f : .05f) * Rate); float ph = 0, h = 0; for (int i = 0; i < m && i0 + i < n; i++) { float t = i / (float)Rate, w = (float)r.NextDouble() * 2 - 1; h += (w - h) * .5f; if (kind == 0) { ph += (46 + 120 * Mathf.Exp(-t * 42)) / Rate; o[i0 + i] += Mathf.Sin(ph * 6.2832f) * Mathf.Exp(-t * 17) * vol; } else if (kind == 1) o[i0 + i] += (h * .8f + Mathf.Sin(t * 1200) * .3f) * Mathf.Exp(-t * 22) * vol; else o[i0 + i] += (w - h) * Mathf.Exp(-t * 80) * vol; } }
        for (int b = 0; b < bars.Length; b++)
        {
            float at = b * bar; var c = ch[b % ch.Length]; int root = Note(char.ToLower(c[0])) - 12; bool minor = c.EndsWith("m"); int third = minor ? 3 : 4; var tri = new[] { root + 12, root + 12 + third, root + 19 }; bool soft = k == 1, hot = b >= 10;
            if (soft) { foreach (int q in tri) Add(at, bar * .96f, Hz(q), 3, .060f); for (int i = 0; i < 8; i++) Add(at + i * step, step, Hz(tri[i % 3 == 2 ? 2 : i % 3] + (i > 3 ? 12 : 0)), 1, .085f); Add(at, bar * .7f, Hz(root - 12), 2, .24f); Add(at + bar * .75f, bar * .2f, Hz(root - 5), 2, .16f); Drum(at, 0, .42f); Drum(at + bar / 2, 1, .26f); for (int i = 0; i < 8; i++) Drum(at + i * step, 2, .07f); }
            else { for (int i = 0; i < 16; i++) Add(at + i * step / 2, step / 2, Hz(tri[(i * 2 + (i >> 2)) % 3] + (hot && i % 4 == 2 ? 12 : 0)), 1, hot ? .085f : .065f); for (int i = 0; i < 8; i++) Add(at + i * step, step * .8f, Hz(root - 12 + (k == 2 ? (i % 2 == 1 ? 12 : i % 4 == 2 ? -5 : 0) : i % 4 == 3 ? 12 : 0)), 2, .21f); for (int i = 0; i < 4; i++) { Drum(at + i * bar / 4, 0, .62f); Drum(at + i * bar / 4 + step, 2, .14f); if (i % 2 == 1) Drum(at + i * bar / 4, 1, .36f); } if (b % 4 == 3) for (int i = 0; i < 4; i++) Drum(at + bar * .75f + i * step / 2, 1, .16f + .05f * i); }
            // 가락. 뒷부분은 아래에 하나 더 겹침
            var s = bars[b]; int slot = 0; float cur = -1, from = 0; int held = 0; void Off() { if (cur > 0) { Add(from, held * step * .95f, Hz(cur), 0, soft ? .13f : .15f); if (hot && !soft) Add(from, held * step * .95f, Hz(cur - 12), 0, .05f); } cur = -1; held = 0; }
            for (int i = 0; i < s.Length && slot < 8; i++) { char q = s[i]; if (q == '.') { if (cur > 0) held++; slot++; } else if (q == '-') { Off(); slot++; } else { Off(); cur = Note(q); while (i + 1 < s.Length && (s[i + 1] == '\'' || s[i + 1] == ',' || s[i + 1] == '#')) { i++; cur += s[i] == '\'' ? 12 : s[i] == ',' ? -12 : 1; } from = at + slot * step; held = 1; slot++; } } Off();
        }
        // 작은 스피커 소리. 아주 낮은 것이랑 아주 높은 것이 없음
        float lp = 0, hp = 0, top = .01f; for (int i = 0; i < n; i++) { lp += (o[i] - lp) * .62f; hp += (lp - hp) * .035f; o[i] = lp - hp * .82f; top = Mathf.Max(top, Mathf.Abs(o[i])); } for (int i = 0; i < n; i++) { float x = o[i] / top * 1.5f; o[i] = x / (1 + Mathf.Abs(x) * .55f) * .8f; } return o;
    }
}
