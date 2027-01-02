using System.Collections.Generic;
using UnityEngine;

// 군대놀이 소리. 다 진짜 녹음(sori/gun, 받은 데는 docs/소리출처.md). 총소리는 한꺼번에 여러 군데서 나니 스피커를 열여섯 개 돌려 씀. 멀수록 작고 먹먹하게
public static class GunSori
{
    static readonly Dictionary<string, AudioClip[]> da = new Dictionary<string, AudioClip[]>(); static AudioSource[] so; static AudioLowPassFilter[] mak; static AudioSource buk; static Transform gwi; static int n; static Transform up; static int was = -1;
    static AudioClip Gae(string k) { if (!da.TryGetValue(k, out var l)) { var q = new List<AudioClip>(); var one = Resources.Load<AudioClip>("sori/gun/" + k); if (one) q.Add(one); for (int i = 0; i < 6; i++) { var c = Resources.Load<AudioClip>("sori/gun/" + k + "_" + i); if (c) q.Add(c); else break; } da[k] = l = q.ToArray(); } if (l.Length == 0) return null; int i_ = Random.Range(0, l.Length); if (l.Length > 2 && i_ == was) i_ = (i_ + 1) % l.Length; was = i_; return l[i_]; }
    public static void Yeol(Transform u) { up = u; so = new AudioSource[16]; mak = new AudioLowPassFilter[16]; var ga = Object.FindAnyObjectByType<AudioListener>(); gwi = ga ? ga.transform : null; for (int i = 0; i < 16; i++) { var g = new GameObject("총소리"); g.transform.SetParent(u, false); var a = so[i] = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.dopplerLevel = 0; a.rolloffMode = AudioRolloffMode.Linear; a.minDistance = 400; a.maxDistance = 401; mak[i] = g.AddComponent<AudioLowPassFilter>(); mak[i].enabled = false; }
        var b = new GameObject("북"); b.transform.SetParent(u, false); buk = b.AddComponent<AudioSource>(); buk.playOnAwake = false; buk.loop = true; buk.spatialBlend = 0; buk.priority = 10; buk.volume = 0; buk.clip = Gae("haengjin"); }
    // 판 내내 깔리는 행진 북. 동네 노래는 그동안 잦아듦. 크기랑 빠르기
    public static void Buk(float v, float pp, float dt) { SongLoop.jam = Mathf.MoveTowards(SongLoop.jam, v > 0 ? 0 : 1, dt * .8f); if (!buk || !buk.clip) return; buk.volume = Mathf.MoveTowards(buk.volume, v * Seoljeong.Norae, dt * .5f); buk.pitch = Mathf.MoveTowards(buk.pitch, pp, dt * .2f); if (buk.volume > 0 && !buk.isPlaying) buk.Play(); else if (buk.volume <= 0 && buk.isPlaying) buk.Stop(); }
    public static void Kkeut() { SongLoop.jam = 1; up = null; so = null; }
    // p가 없으면 내 귀에 바로. far는 들리는 데까지(m). meon은 전투기나 먼 포탄처럼 멀어도 그 크기 그대로
    public static AudioSource Na(string k, Vector3? p, float vol, float pitch = 1, float far = 60, bool meon = false)
    {
        if (!up || so == null) return null; float d = p.HasValue && gwi ? Vector3.Distance(p.Value, gwi.position) : 0; if (d > far && !meon) return null; var c = Gae(k); if (!c) return null; int j = n; for (int i = 0; i < 16; i++) { j = (n + i) % 16; if (!so[j].isPlaying) break; } n = (j + 1) % 16; var a = so[j]; a.Stop(); a.clip = c; a.volume = meon ? vol : vol / (1 + Mathf.Pow(d / 7.5f, 1.35f)); a.pitch = pitch * Random.Range(.96f, 1.04f); a.spatialBlend = p.HasValue ? .92f : 0; mak[j].enabled = d > 6 && !meon; if (d > 6 && !meon) mak[j].cutoffFrequency = Mathf.Lerp(15000, 1400, Mathf.Sqrt(Mathf.InverseLerp(6, 46, d))); if (p.HasValue) a.transform.position = p.Value; a.Play(); return a;
    }
}
