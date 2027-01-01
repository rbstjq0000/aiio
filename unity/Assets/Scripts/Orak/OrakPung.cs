using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 이야기에서 피시방 자리 하나. 여럿이 돌아가며 앉고, 모니터에 인터넷 그림을 띄우고, 자판을 치고, 눌러 보고, 물풍선을 함
// 그림은 Resources/Iyagi/웹에 있고 저장소에는 안 올림
public partial class Orak
{
    const int Bw = 512, Bh = 384; Texture2D big; Color32[] bigPx, bigBase; Vector2 arrow = new Vector2(300, 236); Baeu anj; Pan.In keep_; Transform gaze; bool web, typing; float tapL, tapR; int taps;
    [System.NonSerialized] public float tasu; [System.NonSerialized] public Vector2 lean_;      // tasu 분당 타수, lean_ 앉은 애 몸이 기운 것(앞, 들썩)
    public Vector3 Pt(float x, float y, float z) => At(x, y, z); public Vector3 Hwamyeon => screen.bounds.center; public Pose Nae => Shot; public Baeu Anjeun => anj;

    // 앉히기. 비우면 일어나게 함
    public void Anchi(Baeu b)
    {
        if (anj && anj != b) { var f = anj.folk; f.sit = f.lean = f.hop = 0; f.grip[0].w = f.grip[1].w = 0; f.look = null; anj.frozen = false; } anj = b; mine = b; keep_ = default; lean_ = default; typing = false; if (!b) { Jamgeum(false); return; }
        if (!gaze) { gaze = new GameObject("화면 눈길").transform; gaze.position = screen.bounds.center; } b.Halt(); b.follow = null; b.frozen = true; b.folk.speed = 0; if (b.act) b.act.Off(); Geudae();
    }
    // 옆자리에 앉아 제 게임을 하는 사람. 비우면 일어나게 함
    [System.NonSerialized] public Baeu sonnim;
    public void Sonnim(Baeu b) { if (sonnim && sonnim != b) { var f = sonnim.folk; f.sit = f.lean = f.hop = 0; f.grip[0].w = f.grip[1].w = 0; f.look = null; sonnim.frozen = false; } sonnim = b; player = b ? b.folk : null; if (b) { b.Halt(); b.follow = null; b.frozen = true; b.folk.speed = 0; if (b.act) b.act.Off(); g.Play(); g.t = 5; Sit(b.folk, 1); } else g.Demo(); }
    // 앉아 있는 동안. 누가 말하면 그쪽을 봄
    void Geudae()
    {
        if (!anj) return; var f = anj.folk; Sit(f, 1); f.lean = 7 + lean_.x; f.hop = lean_.y; Baeu say = null; if (web || g == ba) foreach (var b in Iyagi.All) if (b && b != anj && b.Saying && b.head) say = b; f.look = say ? say.head : gaze; f.lookRange = 9; f.lookTilt = 55; float dt = Time.deltaTime; tapL = Mathf.MoveTowards(tapL, 0, dt * 9); tapR = Mathf.MoveTowards(tapR, 0, dt * 9);
        if (!typing) { if (web) keep_.m = arrow * .5f; Hands(f, 1, keep_, dt); return; }
        var l = f.grip[1]; var r = f.grip[0]; l.w = r.w = 1; l.spread = r.spread = 1; l.ext = r.ext = .085f; l.at = At(-.13f + .02f * Mathf.Sin(taps * 2.1f), -.225f, .750f + .014f * (1 - tapL)); r.at = At(.05f + .02f * Mathf.Sin(taps * 1.7f), -.230f, .750f + .014f * (1 - tapR));
    }

    // ── 모니터 ──
    static readonly Vector4 PcTile = new Vector4(1.02f, 1.085f, -.010f, -.006f);      // 모니터 윗줄이 테두리에 가려서 조금 줄여 넣음
    void Wear(bool b) { var m = new MaterialPropertyBlock(); m.SetTexture(Map, b ? big : tex); m.SetVector(Tiling, PcTile); m.SetFloat("_Gain", .68f); screen.SetPropertyBlock(m); }
    static readonly Dictionary<string, (Color32[] px, int w, int h)> jang = new Dictionary<string, (Color32[], int, int)>(); static Dictionary<string, int[]> jari;
    static (Color32[] px, int w, int h) Jang(string n) { if (jang.TryGetValue(n, out var q)) return q; var a = Resources.Load<TextAsset>("Iyagi/웹/" + n); var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); if (a) t.LoadImage(a.bytes); else Iyagi.Note("화면 없음 " + n); q = (t.GetPixels32(), t.width, t.height); Destroy(t); return jang[n] = q; }
    static int[] Jari(string n)
    {
        if (jari == null) { jari = new Dictionary<string, int[]>(); var a = Resources.Load<TextAsset>("Iyagi/웹/웹"); if (a) foreach (var r in a.text.Replace("\r", "").Split('\n')) { var p = r.Trim().Split(' '); if (p.Length < 6) continue; var v = new int[p.Length - 2]; for (int i = 2; i < p.Length; i++) v[i - 2] = int.Parse(p[i]); jari[p[0] + p[1]] = v; } } if (jari.TryGetValue(n, out var o)) return o; Iyagi.Note("화면 자리 없음 " + n); return new[] { 10, 10, 40, 20, 1 };
    }
    // 하얀 화면이 어두운 방에서 번져서 글씨가 안 읽힘. 조금 낮춰서 띄움
    public static float dim = .62f; static Color32 Dim(Color32 c) => new Color32((byte)(c.r * dim), (byte)(c.g * dim), (byte)(c.b * dim), 255);
    public void Web(string n)
    {
        if (!big) { big = new Texture2D(Bw, Bh, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; bigPx = new Color32[Bw * Bh]; bigBase = new Color32[Bw * Bh]; }
        var q = Jang(n); if (q.w != Bw || q.h != Bh) { Iyagi.Note("화면 크기 다름 없음 " + n); return; } for (int i = 0; i < bigBase.Length; i++) bigBase[i] = Dim(q.px[i]); var k = new Color32(4, 4, 6, 255); for (int i = 0; i < Bw; i++) bigBase[i] = bigBase[Bw + i] = bigBase[(Bh - 1) * Bw + i] = k; for (int i = 0; i < Bh; i++) bigBase[i * Bw] = bigBase[i * Bw + 1] = bigBase[i * Bw + Bw - 1] = bigBase[i * Bw + Bw - 2] = k; g = ba; web = true; Bigdraw(true, false); Wear(true);
    }
    static readonly string[] Hwasal = { "X", "XX", "X.X", "X..X", "X...X", "X....X", "X.....X", "X......X", "X.......X", "X........X", "X.....XXXXX", "X..X..X", "X.X X..X", "XX  X..X", "X    X..X", "     X..X", "      XX" }, Songarak = { "     XX", "    X..X", "    X..X", "    X..X", "    X..XXX", "    X..X..XXX", " XX X..X..X..X", "X..XX..X..X..XX", "X...X.......X.X", " X............X", "  X...........X", "  X..........X", "   X.........X", "   X........X", "    XXXXXXXXX" };
    void Bigdraw(bool cursor, bool hand, int[] box = null)
    {
        System.Array.Copy(bigBase, bigPx, bigPx.Length); void P(int x, int y, Color32 c) { if ((uint)x < Bw && (uint)y < Bh) bigPx[(Bh - 1 - y) * Bw + x] = c; } if (box != null) { var red = new Color32(230, 50, 40, 255); for (int i = -4; i <= box[2] + 4; i++) for (int k = 0; k < 2; k++) { P(box[0] + i, box[1] - 4 + k, red); P(box[0] + i, box[1] + box[3] + 3 + k, red); } for (int i = -4; i <= box[3] + 4; i++) for (int k = 0; k < 2; k++) { P(box[0] - 4 + k, box[1] + i, red); P(box[0] + box[2] + 3 + k, box[1] + i, red); } }
        if (cursor) { var s = hand ? Songarak : Hwasal; int ox = (int)arrow.x - (hand ? 6 : 0), oy = (int)arrow.y; for (int y = 0; y < s.Length; y++) for (int x = 0; x < s[y].Length; x++) if (s[y][x] != ' ') P(ox + x, oy + y, s[y][x] == 'X' ? new Color32(10, 10, 14, 255) : new Color32(255, 255, 255, 255)); } big.SetPixels32(bigPx); big.Apply(false);
    }

    static AudioClip Tak => Sfx.New("자판 탁", .06f, (t, r) => ((float)r.NextDouble() * 2 - 1) * (Mathf.Exp(-t * 190) * .5f + Mathf.Exp(-Mathf.Abs(t - .022f) * 420) * .22f) + Mathf.Sin(t * 6.2832f * 310) * Mathf.Exp(-t * 90) * .22f); static AudioClip Ttalkkak => Sfx.New("마우스 딸깍", .09f, (t, r) => ((float)r.NextDouble() * 2 - 1) * (Mathf.Exp(-t * 520) * .55f + (t > .055f ? Mathf.Exp(-(t - .055f) * 620) * .38f : 0)) + Mathf.Sin(t * 6.2832f * 2100) * Mathf.Exp(-t * 300) * .14f);
    static bool Duduri(Key k) => k is not (Key.Escape or Key.Tab or Key.LeftAlt or Key.RightAlt or Key.LeftMeta or Key.RightMeta or Key.PrintScreen);

    // 자판 치기. 아무 글쇠나 두드리면 한 자씩 찍힘. 다 치면 분당 타수
    public IEnumerator Chigi(string n, IyUi ui)
    {
        var q = Jari("타자" + n); var s = Jang("타자_" + n); int step = 0, all = q[4]; float t0 = 0, acc = 0, idle = 0; typing = true; ui.Keys("아무 글쇠나", "치기"); yield return null;
        void Row() { for (int y = 0; y < q[3]; y++) { int sy = (step - 1) * q[3] + y; for (int x = 0; x < q[2]; x++) { int a = (s.h - 1 - sy) * s.w + x, b = (Bh - 1 - (q[1] + y)) * Bw + q[0] + x; if ((uint)a < s.px.Length && (uint)b < bigBase.Length) bigBase[b] = Dim(s.px[a]); } } Bigdraw(false, false); }
        while (step < all)
        {
            yield return null; float dt = Time.deltaTime; int hit = 0; idle += dt; if (Iyagi.bot) { acc += dt * Random.Range(4f, 9f); if (acc > 1) { acc -= 1; hit = 1; } } else { var kb = Pad.Kb; if (kb != null) foreach (var k in kb.allKeys) if (k != null && k.wasPressedThisFrame && Duduri(k.keyCode)) hit++; if (Pad.Gm != null && Pad.Gm.buttonSouth.wasPressedThisFrame) hit++; } if (step > 0) t0 += dt; if (idle > 5 && idle - dt <= 5) ui.Keys("아무 글쇠나", "치기");
            for (; hit > 0 && step < all; hit--) { step++; taps++; idle = 0; if (taps % 2 == 0) tapL = 1; else tapR = 1; Sfx.Play(speaker, Tak, Random.Range(.35f, .55f), Random.Range(.88f, 1.12f)); Row(); if (step == 3) ui.Keys(); }
        }
        ui.Keys(); tasu = Mathf.Clamp(Mathf.Round((all - 1) / Mathf.Max(.2f, t0) * 6) * 10, 20, 950); for (float t = 0; t < .35f; t += Time.deltaTime) yield return null; for (float t = 0; t < 1.2f && Pad.Kb != null && Pad.Kb.anyKey.isPressed; t += Time.deltaTime) yield return null; typing = false;
    }
    // 마우스로 그 자리를 눌러야 넘어감. 한참 못 찾으면 빨간 네모
    public IEnumerator Nureugi(string n, IyUi ui)
    {
        var r = Jari("자리" + n); float t = 0, hold = 0; ui.Keys("마우스", "옮기기", "왼쪽 단추", "누르기"); yield return null;
        while (true)
        {
            float dt = Time.deltaTime; t += dt; bool press = false; var c = new Vector2(r[0] + r[2] * .55f, r[1] + r[3] * .5f); if (Iyagi.bot) { arrow = Vector2.MoveTowards(arrow, c, 380 * dt); if ((arrow - c).sqrMagnitude < 4) press = (hold += dt) > .3f; }
            else { var m = Pad.Ms; if (m != null) { var d = m.delta.ReadValue(); arrow += new Vector2(d.x, -d.y) * (Bh / (Screen.height * .62f)); press = m.leftButton.wasPressedThisFrame; } var p = Pad.Gm; if (p != null) { var d = p.leftStick.ReadValue(); arrow += new Vector2(d.x, -d.y) * 320 * dt; press |= p.buttonSouth.wasPressedThisFrame; } }
            arrow = new Vector2(Mathf.Clamp(arrow.x, 4, Bw - 6), Mathf.Clamp(arrow.y, 4, Bh - 6)); bool on = arrow.x >= r[0] && arrow.x <= r[0] + r[2] && arrow.y >= r[1] && arrow.y <= r[1] + r[3]; Bigdraw(true, on, t > 8 && !on && t % .8f < .5f ? r : null); keep_.a = keep_.ho = press; if (press) { Sfx.Play(speaker, Ttalkkak, .5f); if (on) break; } yield return null;
        }
        ui.Keys(); keep_.a = keep_.ho = false; for (float s = 0; s < .28f; s += Time.deltaTime) yield return null;
    }

    // ── 물풍선 ──
    public void Pung(PanPung p, System.Action<string> feel) { web = typing = false; g = p; Wire(p); p.feel = feel; Wear(false); p.Play(); Show(); }
    public void Han(Pan.In i, float dt) { keep_ = i; if (i.ad) keep_.a = true; g.Step(dt, i); } public void Geurim() => Show();
    public void Kkeun() { if (g != null) g.feel = s => { }; keep_ = default; }
    // 시간이 다 됨
    public void Jamgeum(bool sound = true) { if (ba == null) return; web = typing = false; g = ba; ba.locked = true; ba.Play(); Wear(false); Show(); if (sound) Sfx.Bip(speaker, 400, 200, .4f, .25f); }
}
