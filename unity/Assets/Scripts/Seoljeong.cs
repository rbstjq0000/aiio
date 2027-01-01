using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 설정에 든 것들. 화면, 소리, 조작, 글. 값은 PlayerPrefs "설정.이름"에 남고, 켤 때 한 번 다 맞춤. 그리는 건 Meomchum
// 새로 넣을 땐 아래 All에 한 줄만 더하면 창에 저절로 나옴
public static class Seoljeong
{
    public class Kan
    {
        public string tab, name, unit = ""; public float def, lo, hi; public string[] opts; public Action<float> put; public float v;
        public string Text => opts != null ? opts[Mathf.Clamp((int)v, 0, opts.Length - 1)] : unit == "배" ? v.ToString("0.0") : Mathf.RoundToInt(v * 100).ToString();
        // 막대에서의 자리. 속도는 반으로 줄이는 거랑 두 배로 늘리는 게 같은 거리
        public float U { get => unit == "배" ? Mathf.InverseLerp(Mathf.Log(lo), Mathf.Log(hi), Mathf.Log(v)) : Mathf.InverseLerp(lo, hi, v); set => Set(unit == "배" ? Mathf.Exp(Mathf.Lerp(Mathf.Log(lo), Mathf.Log(hi), value)) : Mathf.Lerp(lo, hi, value)); }
        public void Set(float x) { v = opts != null ? Mathf.Clamp(Mathf.Round(x), 0, opts.Length - 1) : Mathf.Clamp(x, lo, hi); put(v); if (!Boot.Test) PlayerPrefs.SetFloat("설정." + name, v); }
        public void Step(int d) => Set((v + d + opts.Length) % opts.Length);
    }
    public static readonly string[] Tabs = { "화면", "소리", "조작", "글" }; public static List<Kan> All;

    // 다른 데서 보는 값
    public static float mal = 1, geul = 1; public static bool nungi;      // 말 읽는 시간 몇 배, 말풍선 글씨 몇 배, 눌러야만 넘어감
    static float whole = 1, song = 1, sori = 1;
    // 노래는 듣는 귀(AudioListener) 크기를 안 따르게 켜 두고 여기 값을 직접 곱함. 그래야 효과음이랑 따로 맞춤
    public static float Norae => Boot.Test ? AudioListener.volume : whole * song;
    static void Gwi() { if (!Boot.Test) AudioListener.volume = whole * sori; }

    static List<Vector2Int> size; static int W, H; static bool full = true; static float baseShadow; static int baseMsaa; static float baseScale;
    static LiftGammaGain gam;

    public static void Jjagi()
    {
        if (All != null) return;
        size = new List<Vector2Int>(); foreach (var r in Screen.resolutions) { var v = new Vector2Int(r.width, r.height); if (r.width >= 1024 && r.height >= 576 && !size.Contains(v)) size.Add(v); }
        var now = new Vector2Int(Display.main.systemWidth, Display.main.systemHeight); if (!size.Contains(now)) size.Add(now); size.Sort((a, b) => a.x != b.x ? a.x - b.x : a.y - b.y);
        var rp = UniversalRenderPipeline.asset; if (rp) { baseShadow = rp.shadowDistance; baseMsaa = rp.msaaSampleCount; baseScale = rp.renderScale; }
        All = new List<Kan>
        {
            new Kan { tab = "화면", name = "화면 크기", opts = size.ConvertAll(s => s.x + " x " + s.y).ToArray(), def = size.IndexOf(now), put = v => { var s = size[(int)v]; W = s.x; H = s.y; Hwamyeon(); } },
            new Kan { tab = "화면", name = "창", opts = new[] { "전체 화면", "창으로" }, put = v => { full = v == 0; Hwamyeon(); } },
            new Kan { tab = "화면", name = "그림 품질", opts = new[] { "낮음", "보통", "높음" }, def = 2, put = v => { if (!rp || Boot.Test) return; rp.renderScale = baseScale * (v == 0 ? .67f : v == 1 ? .85f : 1); rp.shadowDistance = baseShadow * (v == 0 ? .55f : v == 1 ? .8f : 1); rp.msaaSampleCount = v == 0 ? 1 : baseMsaa; } },
            new Kan { tab = "화면", name = "초당 장수", opts = new[] { "모니터대로", "60", "30" }, put = v => { if (Boot.Test) return; QualitySettings.vSyncCount = v == 0 ? 1 : 0; Application.targetFrameRate = v == 1 ? 60 : v == 2 ? 30 : -1; } },
            new Kan { tab = "화면", name = "밝기", lo = .5f, hi = 1.5f, def = 1, put = Bakgi },
            new Kan { tab = "소리", name = "전체 소리", hi = 1, def = 1, put = v => { whole = v; Gwi(); } },
            new Kan { tab = "소리", name = "노래", hi = 1, def = 1, put = v => song = v },
            new Kan { tab = "소리", name = "효과음", hi = 1, def = 1, put = v => { sori = v; Gwi(); } },
            new Kan { tab = "조작", name = "둘러보기 속도", unit = "배", lo = .2f, hi = 3, def = 1, put = v => Pad.look = v },
            new Kan { tab = "조작", name = "손 속도", unit = "배", lo = .2f, hi = 3, def = 1, put = v => Pad.hand = v },
            new Kan { tab = "조작", name = "위아래 둘러보기", opts = new[] { "그대로", "거꾸로" }, put = v => Pad.flip = v == 1 },
            new Kan { tab = "글", name = "말 빠르기", opts = new[] { "느리게", "보통", "빠르게", "눌러서 넘기기" }, def = 1, put = v => { mal = v == 0 ? 1.45f : v == 2 ? .72f : 1; nungi = v == 3; } },
            new Kan { tab = "글", name = "조작 안내", opts = new[] { "알아서", "늘 보이기", "안 보이기" }, put = v => Geul.nul = (int)v },
            new Kan { tab = "글", name = "글씨 크기", opts = new[] { "보통", "크게", "아주 크게" }, put = v => geul = v == 0 ? 1 : v == 1 ? 1.2f : 1.4f },
        };
        foreach (var k in All) { float d = k.def; if (!Boot.Test && !PlayerPrefs.HasKey("설정." + k.name)) { var old = k.name == "둘러보기 속도" ? "둘러보기속도" : k.name == "손 속도" ? "손속도" : k.name == "전체 소리" ? "소리크기" : ""; if (old != "") d = PlayerPrefs.GetFloat(old, d); } else if (!Boot.Test) d = PlayerPrefs.GetFloat("설정." + k.name, d); k.v = k.opts != null ? Mathf.Clamp(Mathf.Round(d), 0, k.opts.Length - 1) : Mathf.Clamp(d, k.lo, k.hi); if (k.name == "화면 크기") { var s = size[(int)k.v]; W = s.x; H = s.y; } if (k.name == "창") full = k.v == 0; }
        bool bakkum = !Boot.Test && (PlayerPrefs.HasKey("설정.화면 크기") || PlayerPrefs.HasKey("설정.창")); foreach (var k in All) if (k.name is not ("화면 크기" or "창")) k.put(k.v); if (bakkum) Hwamyeon();
    }
    static void Hwamyeon() { if (Boot.Test) return; Screen.SetResolution(W, H, full ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed); }
    // 장면마다 있는 화면 색은 안 건드리고, 밝기만 맨 위에 하나 더 얹음
    static void Bakgi(float v)
    {
        if (!gam) { if (Mathf.Abs(v - 1) < .005f) return; var g = new GameObject("밝기"); UnityEngine.Object.DontDestroyOnLoad(g); var o = g.AddComponent<Volume>(); o.isGlobal = true; o.priority = 500; o.profile = ScriptableObject.CreateInstance<VolumeProfile>(); gam = o.profile.Add<LiftGammaGain>(); gam.gamma.overrideState = true; } gam.gamma.value = new Vector4(1, 1, 1, (v - 1) * .8f);
    }
    public static void Cheoeum(string tab) { foreach (var k in All) if (k.tab == tab) k.Set(k.def); }

    // 조작 보기에 나오는 글
    public static readonly string[] Geulsoe = { "W A S D|걷기", "Shift|뛰기", "마우스|둘러보기", "휠 누른 채|손 쓰다가 둘러보기", "E|말 걸기, 만지기", "Space|매달리기, 넘기", "Ctrl|놓기, 앉기", "왼쪽 단추|말 넘기기", "G|주머니", "Esc|그만, 멈춤" };
}
