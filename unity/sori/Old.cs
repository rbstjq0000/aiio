// 지금 게임에 든 효과음을 유니티 없이 그대로 뽑음. Sfx.cs를 고치지 않고 흉내만 낸 유니티 위에서 돌림
using System; using System.IO; using System.Text.RegularExpressions; using UnityEngine;
namespace UnityEngine
{
    public class Object { public static implicit operator bool(Object o) => o != null; public static void Destroy(Object o, float t = 0) { } }
    // 뽑아 둔 소리 흉내. dir이 비면 하나도 없는 셈이라 예전 소리가 나옴
    public static class Resources { public static string dir = ""; public static int loads; public static T[] LoadAll<T>(string p) where T : Object { loads++; var q = Path.Combine(dir, p); if (dir == "" || !Directory.Exists(q)) return new T[0]; var l = new System.Collections.Generic.List<T>(); foreach (var f in Directory.GetFiles(q, "*.wav")) l.Add((T)(Object)new AudioClip { name = Path.GetFileNameWithoutExtension(f), path = p }); return l.ToArray(); } }
    public class MonoBehaviour : Object { }
    public class AudioClip : Object { public string name = "", path = "계산"; public float[] d; public int rate; public static AudioClip Create(string n, int len, int ch, int rate, bool s) => new AudioClip { d = new float[len], rate = rate }; public bool SetData(float[] x, int at) { Array.Copy(x, 0, d, at, x.Length); return true; } }
    public class AudioSource : Object { public float pitch = 1; public AudioClip last; public MonoBehaviour on; public T[] GetComponents<T>() where T : Object => on == null ? new T[0] : new[] { (T)(Object)on }; public bool TryGetComponent<T>(out T c) where T : Object { c = on as T; return c != null; } public void PlayOneShot(AudioClip c, float v = 1) { last = c; } }
    public static class Random { static System.Random r = new System.Random(7); public static float value => (float)r.NextDouble(); public static float Range(float a, float b) => a + (b - a) * value; public static int Range(int a, int b) => r.Next(a, b); }
    public static class Mathf
    {
        public const float PI = (float)Math.PI; public static float Sin(float x) => (float)Math.Sin(x); public static float Cos(float x) => (float)Math.Cos(x); public static float Exp(float x) => (float)Math.Exp(x); public static float Pow(float a, float b) => (float)Math.Pow(a, b); public static float Abs(float x) => Math.Abs(x);
        public static float Max(float a, float b) => Math.Max(a, b); public static float Min(float a, float b) => Math.Min(a, b); public static int Min(int a, int b) => Math.Min(a, b); public static int Max(int a, int b) => Math.Max(a, b);
        public static float Clamp(float x, float a, float b) => x < a ? a : x > b ? b : x; public static float Clamp01(float x) => Clamp(x, 0, 1); public static float Repeat(float t, float l) => Clamp(t - (float)Math.Floor(t / l) * l, 0, l); public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t);
        public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); t = t * t * (3 - 2 * t); return b * t + a * (1 - t); }
    }
}
public class Ddak : MonoBehaviour { public bool rubber; } public class Jiu : MonoBehaviour { } public class Hak : MonoBehaviour { }
static class Old
{
    static void Wav(string p, float[] d, int rate) { using (var w = new BinaryWriter(File.Create(p))) { int n = d.Length * 2; w.Write(new[] { 'R', 'I', 'F', 'F' }); w.Write(36 + n); w.Write("WAVEfmt ".ToCharArray()); w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(rate); w.Write(rate * 2); w.Write((short)2); w.Write((short)16); w.Write("data".ToCharArray()); w.Write(n); foreach (var x in d) w.Write((short)(Mathf.Clamp(x, -1, 1) * 32767)); } }
    // 놀이마다 제 소리를 고르는지:  Old.exe -pick <Assets/Audio/Resources>
    static void Pick(string dir)
    {
        Resources.dir = dir; int bad = 0; void See(MonoBehaviour on, string name, string want)
        {
            var s = new AudioSource { on = on }; string was = ""; int same = 0, n = 0; var kinds = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < 60; i++) { Sfx.Play(s, name); var k = s.last.path + "/" + s.last.name; if (k == was) same++; was = k; kinds.Add(k); if (s.last.path == want) n++; }
            bool ok = n == 60 && (want == "계산" || kinds.Count == 1 || same == 0); if (!ok) bad++; Console.WriteLine($"{(ok ? "맞음" : "틀림")} {on?.GetType().Name ?? "주인공"} {name}: {want} {kinds.Count}가지, 연달아 같은 것 {same}");
        }
        var d = new Ddak(); See(d, "ttak", "sori/Ddak"); d.rubber = true; See(d, "ttak", "sori/Gomu"); See(d, "boing", "sori/Gomu"); See(new Jiu(), "press", "sori/Jiu"); See(new Jiu(), "win", "계산"); See(new Hak(), "tok", "계산"); See(null, "tok", "계산");
        bool all = Sfx.Clip("stretch").path == "sori/all" && Sfx.Clip("spin").path == "sori/all" && Sfx.Clip("soom").path == "계산"; if (!all) bad++; Console.WriteLine((all ? "맞음" : "틀림") + " 이어 틀기"); Console.WriteLine($"폴더 읽은 횟수 {Resources.loads}, 틀린 것 {bad}"); Environment.Exit(bad);
    }
    static void Main(string[] a)
    {
        if (a[0] == "-pick") { Pick(a[1]); return; }
        var src = File.ReadAllText(a[0]); Directory.CreateDirectory(a[1]); int n = 0;
        foreach (Match m in Regex.Matches(src, "case \"(\\w+)\":")) { var c = Sfx.Clip(m.Groups[1].Value); Wav(Path.Combine(a[1], m.Groups[1].Value + ".wav"), c.d, c.rate); n++; }
        { var c = Sfx.Clip("step"); Wav(Path.Combine(a[1], "step.wav"), c.d, c.rate); }
        var s = new AudioSource(); foreach (var (k, t, hi) in new[] { ("v_me", "야, 한 판만 더!", 1.10f), ("v_deok", "아 됐고, 내가 언제?", .94f) }) { Voice.Say(s, t, hi); Wav(Path.Combine(a[1], k + ".wav"), s.last.d, s.last.rate); }
        Sfx.Bip(s, 660, 990, .18f, .2f); Wav(Path.Combine(a[1], "bip.wav"), s.last.d, s.last.rate);
        Console.WriteLine(n + "개 뽑음");
    }
}
