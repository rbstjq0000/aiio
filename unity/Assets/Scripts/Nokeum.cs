using System;
using System.IO;
using UnityEngine;

// 시험할 때 게임에서 나는 소리를 통째로 wav로 받아 적음. 몇 초에 무슨 소리가 났는지는 옆에 .txt로. 켤 때 -nokeum 파일자리. 소리 크기랑 찌그러지는지 볼 때 씀
// 아주 작게 줄여 놓고 받은 것을 도로 키움. 받은 다음 싹 지워서 스피커로는 하나도 안 나감(Joyong). -hamoff면 진짜 녹음 대신 계산한 소리로 돎(견줄 때)
public class Nokeum : MonoBehaviour
{
    static string path; FileStream f; byte[] buf = new byte[0]; long n; int rate, ch;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go() { if (!Boot.Test) return; var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-nokeum"); if (i < 0 || i + 1 >= a.Length) return; path = a[i + 1]; var g = new GameObject("녹음"); DontDestroyOnLoad(g); g.AddComponent<Nokeum>(); }
    void Awake() { Sfx.nan = (w, v) => { lock (this) if (rate > 0 && ch > 0) File.AppendAllText(path + ".txt", $"{n / 2f / ch / rate:0.00} {w} {v:0.00}\n"); }; rate = AudioSettings.outputSampleRate; f = File.Create(path); f.Write(new byte[44], 0, 44); }
    void LateUpdate() { AudioListener.volume = Boot.Low; foreach (var l in FindObjectsByType<AudioListener>(FindObjectsSortMode.None)) if (l.isActiveAndEnabled) { if (!l.TryGetComponent<Gwi>(out var w)) w = l.gameObject.AddComponent<Gwi>(); w.to = this; } }
    public void Take(float[] d, int c) { lock (this) { if (f == null) return; ch = c; if (buf.Length != d.Length * 2) buf = new byte[d.Length * 2]; for (int i = 0; i < d.Length; i++) { short s = (short)(Mathf.Clamp(d[i] / Boot.Low * .5f, -1, 1) * 32767); buf[i * 2] = (byte)s; buf[i * 2 + 1] = (byte)(s >> 8); } f.Write(buf, 0, buf.Length); n += buf.Length; } }      // 반으로 줄여 적음. 1을 넘어 찌그러지는 데도 보이게
    void OnDestroy() => Stop(); void OnApplicationQuit() => Stop();
    void Stop() { lock (this) { if (f == null) return; f.Position = 0; var w = new BinaryWriter(f); w.Write(0x46464952); w.Write((int)(36 + n)); w.Write(0x45564157); w.Write(0x20746D66); w.Write(16); w.Write((short)1); w.Write((short)ch); w.Write(rate); w.Write(rate * ch * 2); w.Write((short)(ch * 2)); w.Write((short)16); w.Write(0x61746164); w.Write((int)n); w.Dispose(); f = null; } }
}
// 다 섞인 소리가 스피커로 나가기 바로 앞. 받아 적고 나서 비움
public class Gwi : MonoBehaviour { [NonSerialized] public Nokeum to; void OnAudioFilterRead(float[] d, int c) { if (!ReferenceEquals(to, null)) to.Take(d, c); Array.Clear(d, 0, d.Length); } }
// 시험으로 켠 창은 무슨 시험이든 스피커로 소리를 안 냄(2027-01-01 사용자: "화이트노이즈랑 이상한 외계인소리". 녹음 시험 셋을 한꺼번에 돌릴 때 작게 새던 것)
[DefaultExecutionOrder(-1000)]
public class Joyong : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Go() { if (!Boot.Test) return; var g = new GameObject("조용히"); DontDestroyOnLoad(g); g.AddComponent<Joyong>().LateUpdate(); }
    void LateUpdate() { foreach (var l in FindObjectsByType<AudioListener>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (!l.GetComponent<Gwi>()) l.gameObject.AddComponent<Gwi>(); }
}
