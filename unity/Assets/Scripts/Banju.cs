using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// 발판 기계랑 동전 노래방에서 나오는 곡. 가락이랑 화음을 적어 두고 계산으로 연주함. 옛 작곡가 곡이랑 민요, 새로 지은 만화 노래뿐
// 가락 글자는 Norae랑 같음: a~g 음, ' 한 옥타브 위, , 아래, # 반음 위, . 끌기, - 쉬기. | 는 마디. 한 마디를 글자 수만큼 똑같이 나눔
public static class Banju
{
    public class Note { public float at, len, hz; public int n; public string w; public bool sp; }      // w는 노랫말 한 글자. ~면 앞 글자를 끔. sp면 뒤를 띄움
    public class Song { public string name, tune, chord, word = ""; public float bpm; public int beats = 4, key, star; public bool guide; public List<Note> notes; public float bar, len; public int bars; Task<float[]> job; AudioClip clip;
        public void Read()
        {
            if (notes != null) return; notes = new List<Note>(); bar = 60 / bpm * beats; var q = tune.Split('|'); bars = q.Length; len = bars * bar + 1.2f; var ws = word.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries); int wi = 0;
            for (int b = 0; b < q.Length; b++)
            {
                var s = q[b]; int slots = 0; foreach (char c in s) if (c != '\'' && c != ',' && c != '#') slots++; float step = bar / slots; int k = 0; Note cur = b > 0 && notes.Count > 0 && s[0] == '.' ? notes[notes.Count - 1] : null;
                for (int i = 0; i < s.Length; i++) { char c = s[i]; if (c == '.') { if (cur != null) cur.len += step; k++; } else if (c == '-') { cur = null; k++; } else { int n = Of(c); while (i + 1 < s.Length && (s[i + 1] == '\'' || s[i + 1] == ',' || s[i + 1] == '#')) { i++; n += s[i] == '\'' ? 12 : s[i] == ',' ? -12 : 1; } n += key; cur = new Note { at = b * bar + k * step, len = step, n = n, hz = Hz(n), w = wi < ws.Length ? ws[wi++] : "" }; if (cur.w.EndsWith("/")) { cur.sp = true; cur.w = cur.w.TrimEnd('/'); } notes.Add(cur); k++; } }
            }
        }
        public void Warm() { Read(); if (job == null && !clip) job = Task.Run(() => Play(this)); }
        public AudioClip Clip { get { if (clip) return clip; Warm(); var d = job.Result; clip = AudioClip.Create("반주 " + name, d.Length, 1, Rate, false); clip.SetData(d, 0); job = null; return clip; } } public bool Ready => clip || job != null && job.IsCompleted;
    }
    const int Rate = 24000; static int Of(char c) => c switch { 'c' => 60, 'd' => 62, 'e' => 64, 'f' => 65, 'g' => 67, 'a' => 69, _ => 71 }; public static float Hz(float m) => 440 * Mathf.Pow(2, (m - 69) / 12);

    // 발판. 오펜바흐 캉캉(1858), 모차르트 터키 행진곡(1784), 베토벤 엘리제를 위하여(1810)
    public static readonly Song[] Step = {
        new Song { name = "캉캉", bpm = 128, star = 1, chord = "C G|C C|C C|G G|C C|C C|C C|G G|C C|G G|G G|C C|G G|C C|C C|C C|G G|C C",
            tune = "--------|--------|c'...d'f'e'd'|g'.g'.g'a'e'f'|d'.d'.d'f'e'd'|c'c''b'a'g'f'e'd'|c'...d'f'e'd'|g'.g'.g'a'e'f'|d'.d'.d'f'e'd'|c'g'd'e'c'...|g'.d'.g'.d'.|e'.f'.g'...|g'.d'.g'.d'.|e'.d'.c'...|c'...d'f'e'd'|g'.g'.g'a'e'f'|d'.d'.d'f'e'd'|c'g'd'e'c'..." },
        new Song { name = "터키 행진곡", bpm = 126, star = 2, chord = "Am Am|Am Am|Am Am|Am Am|Em Em|Em Em|Am Am|Am Am|Em Em|Em Em|C C|G G|C C|G G|Am Am|E E|Am Am|E E|Am Am|Am Am|Em B|E E",
            tune = "----------------|------------bag#a|c'...d'c'bc'e'...f'e'd#'e'|b'a'g#'a'b'a'g#'a'c''...a'.c''.|b'.a'.g'.a'.b'.a'.g'.a'.|b'.a'.g'.f#'.e'.......|c'...d'c'bc'e'...f'e'd#'e'|b'a'g#'a'b'a'g#'a'c''...a'.c''.|b'.a'.g'.a'.b'.a'.g'.a'.|b'.a'.g'.f#'.e'...e'.f'.|g'...g'...a'g'f'e'd'...|........e'...f'...|g'...g'...a'g'f'e'd'...|........c'...d'...|e'...e'...f'e'd'c'b...|........c'...d'...|e'...e'...f'e'd'c'b...|............bag#a|c'...d'c'bc'e'...f'e'd#'e'|b'a'g#'a'b'a'g#'a'c''...a'.c''.|b'.a'.g'.a'.b'.a'.g'.f#'.|e'..............." },
        new Song { name = "엘리제", bpm = 150, star = 3, chord = "Am Am|Am Am|Am Am|Am Am|E E|Am Am|Am Am|Am Am|E E|Am Am|C C|G G|Am Am|E E|Am Am|Am Am|E E|Am Am|C C|G G|Am Am|E E|Am Am|Am Am|E E|Am Am",
            tune = "--------|--------|e'd#'e'd#'e'bd'c'|a..ceab.|b..eg#bc'.|c'..eabc'.|e'd#'e'd#'e'bd'c'|a..ceab.|b..ec'ba.|a...-bc'd'|e'..gf'e'd'.|d'..fe'd'c'.|c'..ed'c'b.|b.ee'ee'e'.|e'd#'e'd#'e'bd'c'|a..ceab.|b..eg#bc'.|c'...-bc'd'|e'..gf'e'd'.|d'..fe'd'c'.|c'..ed'c'b.|b.ee'ee'e'.|e'd#'e'd#'e'bd'c'|a..ceab.|b..ec'ba.|a......." } };

    // 노래방. 왕로봇은 문방구에서 파는 그 로봇 만화 노래(새로 지음), 생일 축하(1893), 아리랑
    public static readonly Song[] Sing = {
        new Song { name = "왕로봇 주제가", bpm = 126, guide = true, chord = "Am Am|G E|Am Am|G G|C C|E E|Am Am|G G|F E|Am Am|F F|G G|Am Am|Am Am|Dm Dm|Am Am|E E|E E|Am Am|Am Am",
            tune = "--------|--------|a.ac'....|b.bd'....|e'..d'c'...|--------|a.ac'....|b.bd'....|c'..ba...|--------|f.fa.c'.a|g.gb.d'..|c'.c'ba.b.|c'..e'....|f'.f'e'.d'..|e'.e'c'....|d'..c'b...|c'..b.g#..|a.......|--------",
            word = "달 려 라/ 달 려 라/ 왕 로 봇/ 날 아 라/ 날 아 라/ 왕 로 봇/ 주 먹 을/ 쥐 고/ 하 나/ 둘/ 셋/ 악 당 은/ 물 러 가 라/ 우 리/ 동 네/ 지 켜 라/ 왕 로 봇/ 나 가 신 다" },
        new Song { name = "생일 축하 노래", bpm = 104, beats = 3, guide = true, chord = "C C C|G G G|C C C|G G G|G G G|C C C|C C C|F F F|C G G|C C C",
            tune = "------|----gg|a.g.c'.|b.b.gg|a.g.d'.|c'.c'.gg|g'.e'.c'.|b.a.f'f'|e'.c'.d'.|c'.c'...",
            word = "생 일/ 축 하 합 니 다/ 생 일/ 축 하 합 니 다/ 사 랑 하 는/ 덕 배 의/ 생 일/ 축 하 합 니 다" },
        new Song { name = "아리랑", bpm = 84, beats = 3, key = 4, guide = true, chord = "F F F|C C C|F F F|F F F|F F Dm|C C C|F F F|F Dm C|F F F|F F F|F F F|F F C|F F Dm|C C C|F F F|F Dm C|F F F|F F F",
            tune = "------|------|c..dcd|f..gfg|a.gafd|c..dcd|f..gfg|agfdcd|f..gf.|f.....|c'...c'.|c'.a.g.|a.gafd|c..dcd|f..gfg|agfdcd|f..gf.|f.....",
            word = "아 리 랑 ~/ 아 리 랑 ~/ 아 라 ~ 리 ~ 요 ~ ~ ~/ 아 리 랑 ~/ 고 ~ 개 ~ 로 ~/ 넘 어 간 다/ 나 를/ 버 리 고/ 가 시 ~ 는 ~/ 님 은 ~ ~/ 십 리 도 ~/ 못 ~ 가 ~ 서 ~/ 발 병/ 난 다" } };

    static float[] Play(Song s)
    {
        int n = (int)(s.len * Rate); var o = new float[n]; var r = new System.Random(s.name.Length * 7 + 3); var ch = s.chord.Split('|'); float beat = 60 / s.bpm; bool waltz = s.beats == 3, soft = waltz;
        // kind 0 가락(네모 둘을 살짝 어긋나게), 1 짧게 끊는 화음, 2 베이스, 3 길게 까는 풍금, 4 종소리(노래방 길잡이)
        void Add(float at, float len, float f, int kind, float vol)
        {
            int i0 = (int)(at * Rate), m = (int)((len + .25f) * Rate); float p = 0, p2 = 0, lo = 0, l2 = 0; for (int i = 0; i < m && i0 + i < n; i++)
            {
                float t = i / (float)Rate; p += f / Rate; p -= (int)p; p2 += f * 1.006f / Rate; p2 -= (int)p2; float rel = t > len ? Mathf.Exp(-(t - len) * 40) : 1, e, x;
                switch (kind)
                {
                    case 0: e = Mathf.Clamp01(t * 220) * (.45f + .55f * Mathf.Exp(-t * 7)); x = (p < .5f ? 1 : -1) * .5f + (p2 < .3f ? 1 : -.43f) * .4f; lo += (x - lo) * (.24f + .30f * Mathf.Exp(-t * 14)); x = lo; break;
                    case 1: e = Mathf.Clamp01(t * 260) * Mathf.Exp(-t * 13); x = (p * 2 - 1) * .6f + (p2 * 2 - 1) * .4f; lo += (x - lo) * (.12f + .30f * Mathf.Exp(-t * 30)); x = lo; break;
                    case 2: e = Mathf.Clamp01(t * 200) * (.5f + .5f * Mathf.Exp(-t * 6)); x = Mathf.Sin(p * 6.2832f) + .32f * (p * 2 - 1); lo += (x - lo) * .22f; x = lo; break;
                    case 3: e = Mathf.Clamp01(t * 14); x = Mathf.Sin(p * 6.2832f) + .4f * Mathf.Sin(p * 12.566f) + .18f * Mathf.Sin(p2 * 18.85f); x *= .6f; break;
                    default: e = Mathf.Clamp01(t * 260) * (.35f + .65f * Mathf.Exp(-t * 5)); x = Mathf.Sin(p * 6.2832f + 1.3f * Mathf.Exp(-t * 9) * Mathf.Sin(p * 12.566f)); break;
                }
                l2 += (x - l2) * .7f; o[i0 + i] += l2 * e * rel * vol; if (rel < .004f) break;
            }
        }
        void Drum(float at, int kind, float vol)
        {
            int i0 = (int)(at * Rate), m = (int)((kind == 0 ? .22f : kind == 1 ? .20f : kind == 3 ? .26f : .06f) * Rate); float ph = 0, h = 0, l = 0; for (int i = 0; i < m && i0 + i < n; i++)
            {
                float t = i / (float)Rate, w = (float)r.NextDouble() * 2 - 1; h += (w - h) * .45f; float x; if (kind == 0) { ph += (48 + 130 * Mathf.Exp(-t * 46)) / Rate; x = Mathf.Sin(ph * 6.2832f) * Mathf.Exp(-t * 13) + (w - h) * Mathf.Exp(-t * 260) * .3f; } else if (kind == 1) { l += (h - l) * .10f; float c = Mathf.Exp(-t * 26) + (t < .03f ? .5f * Mathf.Exp(-Mathf.Repeat(t, .010f) * 300) : 0); x = (h - l) * c * 1.1f; } else x = (w - h) * Mathf.Exp(-t * (kind == 3 ? 15 : 95)); o[i0 + i] += x * vol;
            }
        }
        for (int b = 0; b < s.bars; b++)
        {
            float at = b * s.bar; var c = ch[b % ch.Length].Split(' '); bool fill = b % 4 == 3, last = b == s.bars - 1, hot = b >= s.bars / 2; int Root(int q, out int[] tri) { var z = c[q * c.Length / s.beats]; int k = Of(char.ToLower(z[0])) + s.key; k = k > 65 ? k - 12 : k; int th = z.EndsWith("m") ? 3 : 4; tri = new[] { k, k + th, k + 7 }; return k; }
            for (int q = 0; q < s.beats; q++)
            {
                float x = at + q * beat; int k = Root(q, out var tri); if (last && q > 0) continue;
                if (waltz) { if (q == 0) { Add(x, beat * .9f, Hz(k - 12), 2, .30f); Drum(x, 0, .30f); foreach (int z in tri) Add(x, beat * s.beats * .98f, Hz(z), 3, .040f); } else { foreach (int z in tri) Add(x, beat * .35f, Hz(z + 12), 1, .055f); Drum(x, 1, .10f); } Drum(x + beat / 2, 2, .06f); Add(x + beat / 2, beat * .4f, Hz(tri[(q + 1) % 3] + 12), 4, .045f); }
                else
                {
                    bool dance = !s.guide; if (dance || q % 2 == 0) Drum(x, 0, .62f); if (q % 2 == 1) Drum(x, 1, .34f); Drum(x + beat / 2, dance ? 3 : 2, .13f); Drum(x + beat / 4, 2, .05f); Drum(x + beat * .75f, 2, .07f);
                    if (dance) { Add(x + beat / 2, beat * .40f, Hz(k - 12), 2, .34f); if (hot) Add(x + beat * .75f, beat * .2f, Hz(k), 2, .20f); if (b > 0) foreach (int z in tri) Add(x + beat / 2, beat * .2f, Hz(z + 12), 1, .070f); if (hot) for (int i = 0; i < 4; i++) Add(x + i * beat / 4, beat * .2f, Hz(tri[(q * 4 + i) % 3] + 24), 1, .030f); }
                    else { Add(x, beat * .45f, Hz(k - 12), 2, .30f); Add(x + beat / 2, beat * .4f, Hz(q % 2 == 1 ? k - 5 : k - 12), 2, .22f); foreach (int z in tri) { Add(x + beat / 2, beat * .25f, Hz(z + 12), 1, .060f); if (q == 0) Add(x, s.bar * .96f, Hz(z), 3, .026f); } }
                    if (fill && q == s.beats - 1) for (int i = 1; i < 4; i++) Drum(x + i * beat / 4, 1, .14f + .05f * i);
                }
            }
            if (b == 0 && s.guide) for (int q = 0; q < s.beats; q++) Drum(at + q * beat, 1, .2f);
        }
        foreach (var q in s.notes) { if (s.guide) Add(q.at, q.len * .94f, q.hz * 2, 4, .085f); else { Add(q.at, q.len * .9f, q.hz, 0, .20f); if (q.at > s.len * .5f) Add(q.at, q.len * .9f, q.hz * .5f, 0, .07f); } } if (s.guide && !waltz) { var a = s.notes[0].n; for (int i = 0; i < 8; i++) Add(s.bar + i * beat / 2, beat * .4f, Hz(a + new[] { 0, 0, 3, 0, 5, 3, 7, 7 }[i] + 12), 0, .13f); }
        float e1 = 0; for (int i = 0; i < n; i++) { float x = o[i] * .95f; e1 += (x - e1) * .82f; o[i] = (float)System.Math.Tanh(e1) * .8f; } return o;
    }
}
