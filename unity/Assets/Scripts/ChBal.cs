using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// ── 콩콩 스텝 ── 발판 다섯 칸 춤 기계. 화살표가 위로 올라와 과녁에 겹칠 때 그 칸을 밟음. 글쇠 자리가 발판 자리 그대로(Q E 위, S 가운데, Z C 아래)
// 화살표가 뚝 끊기는 데서 스페이스로 한 바퀴 돌면 크게 벌고, 늦게 돌면 다음 것을 놓침. 구경하는 애들이 뒤로 모임
public class Balpan : Gige
{
    protected override bool Wide => true;
    class Step { public float at; public int pad; public int st; public float gone; }      // st 0 아직 1 밟음 2 놓침
    static readonly Vector2[] Pad_ = { new Vector2(-.42f, -.95f), new Vector2(-.42f, -.13f), new Vector2(0, -.54f), new Vector2(.42f, -.13f), new Vector2(.42f, -.95f) }; const float Up_ = .20f; const int W_ = 256, H_ = 200;
    readonly Transform[] pad = new Transform[5]; readonly Vector3[] pad0 = new Vector3[5]; readonly float[] down = new float[5], flash = new float[5]; Texture2D tex; readonly Color32[] px = new Color32[W_ * H_]; Transform scr; TextMeshPro word, sub, mid; AudioSource mu; readonly List<Step> steps = new List<Step>(); readonly List<Vector2> gaps = new List<Vector2>();
    readonly Vector2[] foot = new Vector2[2], from = new Vector2[2], to = new Vector2[2]; readonly float[] ft = { 1, 1 }; Vector2 root; float spin, hop, beat, life, life2, pop, popT; int last; float now;
    static readonly Color32[] Col = { new Color32(70, 140, 255, 255), new Color32(255, 80, 96, 255), new Color32(255, 214, 60, 255), new Color32(255, 80, 96, 255), new Color32(70, 140, 255, 255) };
    static AudioClip Stomp => Sfx.New("발판 쿵", .13f, (x, r) => (Sin(92 - 220 * x, x) * .65f + Rnd(r) * .28f * Mathf.Exp(-x * 90)) * Mathf.Exp(-x * 30)); static AudioClip Clap_ => Sfx.New("발판 박수", .10f, (x, r) => Rnd(r) * (Mathf.Exp(-Mathf.Repeat(x, .012f) * 260) * (x < .03f ? 1 : 0) * .4f + Mathf.Exp(-x * 45) * .34f)); static AudioClip Sweep => Sfx.New("발판 휙", .4f, (x, r) => Sin(400 + 2600 * x * x * 6, x) * .13f * Mathf.Sin(Mathf.Clamp01(x / .4f) * Mathf.PI));

    void Start()
    {
        var g = GameObject.Find("발판 기계"); if (!g) { off = true; Debug.LogWarning("발판 기계 없음"); return; } transform.rotation = Quaternion.identity; foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (r.name.StartsWith("pad")) { int i = r.name[3] - '0'; pad[i] = r.transform; pad0[i] = r.transform.localPosition; } if (r.name == "screen") r.enabled = false; }
        tex = new Texture2D(W_, H_, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; var m = new Material(Stuff.One.star); m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", new Color(1.25f, 1.25f, 1.25f)); var q = Quaternion.Euler(-5.7f, 0, 0); scr = Quad(m, V(0, .200f, 1.52f), .72f, .56f, transform, q); word = Txt("", V(0, .192f, 1.52f), 1.1f, Color.white, transform, q, .7f); sub = Txt("", V(0, .185f, 1.425f), .55f, Color.white, transform, q, .7f); mid = Txt("", V(0, .199f, 1.61f), .62f, Color.white, transform, q, .7f); mu = Loop(null); mu.loop = false; mu.maxDistance = 16; mu.spatialBlend = .5f; foreach (var s in Banju.Step) s.Read(); Paint(); 
    }
    float idle; void Update()
    {
        if (mine || off) return; var d = t ? T.position : Chueok.boy.transform.position; if ((d - transform.position).sqrMagnitude > 60) return; idle += dt; now = idle; if (Time.frameCount % 4 == 0) { steps.Clear(); Paint(); word.text = Mathf.Repeat(idle, 1.4f) < .9f ? "300원" : ""; mid.text = "콩콩 스텝"; mid.color = Color.white; }
    }

    // ── 화면 ──
    void Rect_(int x0, int y0, int w, int h, Color32 c) { for (int y = Mathf.Max(0, y0); y < Mathf.Min(H_, y0 + h); y++) for (int x = Mathf.Max(0, x0); x < Mathf.Min(W_, x0 + w); x++) px[y * W_ + x] = c; }
    static Color32 Mix_(Color32 a, Color32 b, float k) => Color32.Lerp(a, b, k);
    // 화살표 하나. y는 위에서부터. k 밝기, hollow면 테두리만
    void Arrow(int lane, float yc, float k, bool hollow, float grow = 1)
    {
        int cx = 34 + lane * 47, S = (int)(17 * grow), cy = H_ - (int)yc; if (cy < -20 || cy > H_ + 20) return; var c = Col[lane]; for (int y = -S; y <= S; y++) for (int x = -S; x <= S; x++)
        {
            int X = cx + x, Y = cy + y; if (X < 0 || Y < 0 || X >= W_ || Y >= H_) continue; float u = (x + S) / (2f * S), v = (y + S) / (2f * S); if (lane >= 3) u = 1 - u; if (lane is 1 or 3) v = 1 - v; float e;      // u, v 0,0이 화살 끝
            if (lane == 2) { float a = Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)) / (float)S; e = .92f - a; } else { float L1 = Mathf.Min(.36f - u, Mathf.Min(.94f - v, Mathf.Min(u, v) - .03f)), L2 = Mathf.Min(.36f - v, Mathf.Min(.94f - u, Mathf.Min(u, v) - .03f)), L3 = Mathf.Min(.20f - Mathf.Abs(u - v) * .72f, Mathf.Min(u + v - .2f, 1.72f - u - v)); e = Mathf.Max(L1, Mathf.Max(L2, L3)); }
            if (e < 0) continue; Color32 o; if (e < .055f) o = hollow ? Mix_(c, new Color32(255, 255, 255, 255), .5f * k) : new Color32(255, 255, 255, 255); else if (hollow) { if (k <= .05f) o = Mix_(px[Y * W_ + X], new Color32(0, 0, 0, 255), .35f); else o = Mix_(new Color32(20, 16, 40, 255), c, k); } else o = Mix_(c, new Color32(255, 255, 255, 255), .30f * Mathf.Clamp01(1 - v * 1.2f) + (e > .14f ? .12f : 0)); px[Y * W_ + X] = Mix_(new Color32(0, 0, 0, 255), o, hollow ? 1 : k);
        }
    }
    float Speed => 92; void Paint()
    {
        float b = Mathf.Repeat(now / beat_, 1), pulse = Mathf.Exp(-b * 5); for (int y = 0; y < H_; y++) { float v = y / (float)H_; for (int x = 0; x < W_; x++) { int g = ((x + (int)(now * 26)) / 32 + (y + (int)(now * 14)) / 32) & 1; float w = .5f + .5f * Mathf.Sin(now * .7f + v * 3 + x * .012f); px[y * W_ + x] = new Color32((byte)(26 + 44 * w * v + 26 * pulse * (1 - v) + g * 9), (byte)(12 + 16 * (1 - w) + g * 7), (byte)(56 + 74 * v + 30 * pulse + g * 12), 255); } }
        for (int i = 0; i < 5; i++) { Rect_(14 + i * 47, 0, 40, H_, default); } for (int y = 0; y < H_; y++) for (int i = 0; i < 5; i++) for (int x = 14 + i * 47; x < 54 + i * 47; x++) { int g = ((x + (int)(now * 26)) / 32 + (y + (int)(now * 14)) / 32) & 1; px[y * W_ + x] = new Color32((byte)(12 + g * 5 + 12 * flash[i]), (byte)(8 + g * 4 + 12 * flash[i]), (byte)(32 + g * 8 + 20 * flash[i]), 255); }
        for (int i = 0; i < 5; i++) Arrow(i, 40, Mathf.Max(flash[i], .18f * pulse), true, 1 + .16f * flash[i]);
        if (mine) { foreach (var g in gaps) { float y0 = 40 + (g.x - now) * Speed, y1 = 40 + (g.y - now) * Speed; if (y1 < 0 || y0 > H_) continue; for (int y = (int)Mathf.Max(y0, 0); y < Mathf.Min(y1, H_ - 1); y++) for (int x = 14; x < 242; x++) if (((x + y - (int)(now * 60)) & 31) < 9) { int q = (H_ - 1 - y) * W_ + x; px[q] = Mix_(px[q], new Color32(120, 255, 190, 255), .42f); } } }
        for (int i = steps.Count - 1; i >= 0; i--) { var s = steps[i]; if (s.st == 1) continue; float y = 40 + (s.at - now) * Speed; if (y < -20 || y > H_ + 20) continue; Arrow(s.pad, y, s.st == 2 ? .35f : 1, false); }
        Rect_(28, H_ - 13, 200, 8, new Color32(20, 10, 30, 255)); int n = (int)(196 * life2); for (int x = 0; x < n; x++) { var c = x < 50 ? new Color32(255, 70, 60, 255) : x < 120 ? new Color32(255, 200, 50, 255) : new Color32(90, 230, 120, 255); for (int y = 0; y < 5; y++) px[(H_ - 12 + y) * W_ + 30 + x] = Mix_(c, new Color32(255, 255, 255, 255), y == 4 ? .5f : pulse * .2f); }
        tex.SetPixels32(px); tex.Apply(false);
    }
    float beat_ = .5f;

    // ── 채보 ── 가락이 나오는 박자에만 놓고, 왼발 오른발이 번갈아 가게
    void Chart(Banju.Song s)
    {
        steps.Clear(); gaps.Clear(); var r = new System.Random(s.name.Length * 31 + 7); float bt = 60 / s.bpm; beat_ = bt; int unit = s.star == 1 ? 1 : 2; var hits = new HashSet<int>(); foreach (var q in s.notes) hits.Add(Mathf.RoundToInt(q.at / bt * 2)); int L = s.bars * s.beats * 2, foot_ = 0, prev = 2, back = -1; for (int i = s.beats * 2; i < L; i++)
        {
            int bar = i / (s.beats * 2), pos = i % (s.beats * 2); bool gap = bar % 8 == 7 && pos >= s.beats; if (gap) { if (pos == s.beats) gaps.Add(new Vector2(i * bt / 2 - bt * .15f, (i + s.beats) * bt / 2 - bt * .35f)); continue; } bool on = i % 2 == 0; if (!hits.Contains(i) && !(on && s.star > 1 && pos == 0)) continue; if (!on && (unit == 1 || s.star == 2 && r.Next(100) < 55 || s.star == 3 && r.Next(100) < 30)) continue;
            if (s.star > 1 && on && pos == 0 && bar % 2 == 0 && bar > 4) { bool a = r.Next(2) == 0; steps.Add(new Step { at = i * bt / 2, pad = a ? 0 : 1 }); steps.Add(new Step { at = i * bt / 2, pad = a ? 4 : 3 }); prev = -1; continue; }
            int[] set = foot_ == 0 ? new[] { 0, 1, 2 } : new[] { 2, 3, 4 }; int k; int guard = 0; do k = set[r.Next(3)]; while ((k == prev || k == back && r.Next(3) > 0) && guard++ < 12); steps.Add(new Step { at = i * bt / 2, pad = k }); back = prev; prev = k; foot_ ^= 1;
        }
    }

    // ── 몸 ── 두 발을 진짜 발판 자리에 두고, 몸은 그 가운데로
    void Tread(int k, bool both = false)
    {
        int f = k < 2 ? 1 : k > 2 ? 0 : both ? 0 : 1 - last; from[f] = foot[f]; to[f] = Pad_[k] + new Vector2(k == 2 ? (f == 0 ? .05f : -.05f) : 0, 0); ft[f] = 0; last = f; down[k] = 1; flash[k] = 1; Snd(Stomp, .5f, R(.94f, 1.08f)); if (!both) { var o = to[1 - f]; if ((o - to[f]).magnitude > .95f) { from[1 - f] = foot[1 - f]; to[1 - f] = Vector2.Lerp(o, to[f], .35f); ft[1 - f] = 0; } }
    }
    float arms;
    void Body()
    {
        for (int i = 0; i < 2; i++) { ft[i] = Mathf.Min(1, ft[i] + dt / .095f); foot[i] = Vector2.Lerp(from[i], to[i], Ease(ft[i])); } var c = (foot[0] + foot[1]) / 2; root = Vector2.Lerp(root, c, 1 - Mathf.Exp(-17 * dt)); float bp = Mathf.Repeat(now / beat_, 1), bob = Mathf.Abs(Mathf.Sin(now / beat_ * Mathf.PI)); float a0 = spin > 0 ? 360 * Ease(1 - spin) : 0; var w = A(root.x, root.y, Up_ + .01f); T.SetPositionAndRotation(w, Quaternion.Euler(0, 180 + a0, 0)); me.hop = .012f + hop;
        var p = new Acting.Pose(); float far = 0; for (int i = 0; i < 2; i++) { var a = me.Ankle(i); var l = new Vector2(foot[i].x - root.x, foot[i].y - root.y); if (spin > 0) l = new Vector2(i == 0 ? .06f : -.06f, 0); float x = l.x - a.x, z = l.y - a.z; far = Mathf.Max(far, Mathf.Sqrt(x * x + z * z)); int f = 27 + i * 3; p.v[f] = x; p.v[f + 1] = .07f * Mathf.Sin(ft[i] * Mathf.PI) + (spin > 0 ? .03f : 0); p.v[f + 2] = z; p.v[35 + i] = i == 0 ? 12 : -12; p.v[33 + i] = ft[i] < 1 ? 10 : 0; }
        float dip = -.012f - Mathf.Min(.17f, .5f - Mathf.Sqrt(Mathf.Max(.09f, .25f - far * far))) - .022f * bob, tw = (foot[0].y - foot[1].y) * 34, sway = Mathf.Sin(now / beat_ * Mathf.PI); p.v[0] = .012f * sway; p.v[1] = dip; p.v[3] = 6 + far * 14; p.v[4] = tw; p.v[5] = -3 * sway; p.v[6] = 3; p.v[7] = -tw * .5f; p.v[9] = 2; p.v[10] = -tw * .5f + 7 * sway; p.v[11] = 3 * sway; p.v[12] = -4 - far * 8; bool wide = far > .33f;
        // 손은 앉은 만큼 같이 내려감. 안 그러면 팔이 다 펴져서 팔꿈치가 뒤로 꺾임
        float hy = dip * .9f, wd = arms = Mathf.MoveTowards(arms, wide || spin > 0 ? 1 : 0, dt * 5); wd = Ease(wd); p.Hand(Mathf.Lerp(.19f, .27f, wd), Mathf.Lerp(.66f + .05f * sway, .73f, wd) + hy, Mathf.Lerp(.15f + .04f * sway, .11f, wd), -Mathf.Lerp(.19f, .27f, wd), Mathf.Lerp(.66f - .05f * sway, .73f, wd) + hy, Mathf.Lerp(.15f - .04f * sway, .11f, wd)); p.Elbow(.9f, .9f, .4f, .4f); me.Go(p, 11, .85f); for (int i = 0; i < 5; i++) { down[i] = Mathf.MoveTowards(down[i], 0, dt * 7); if (pad[i]) pad[i].localPosition = pad0[i] - Vector3.up * .010f * down[i]; flash[i] = Mathf.MoveTowards(flash[i], 0, dt * 4.5f); } if (pop > 0) { pop -= dt; word.fontSize = 1.02f + .42f * Mathf.Clamp01(pop * 5 - 1.2f); if (pop <= 0) word.text = ""; }
    }
    void Judge(string s, Color c) { word.text = s; word.color = Hot(c, 1.5f); pop = .42f; }
    static bool Press(int k) => k switch { 0 => Key_(Key.Z, Key.Numpad1), 1 => Key_(Key.Q, Key.Numpad7), 2 => Key_(Key.S, Key.Numpad5), 3 => Key_(Key.E, Key.Numpad9), _ => Key_(Key.C, Key.Numpad3) } || Gp != null && (k switch { 0 => Gp.leftTrigger.wasPressedThisFrame, 1 => Gp.leftShoulder.wasPressedThisFrame, 2 => Gp.buttonSouth.wasPressedThisFrame, 3 => Gp.rightShoulder.wasPressedThisFrame, _ => Gp.rightTrigger.wasPressedThisFrame });

    // 구경 온 애들. 박자에 맞춰 까딱이고, 잘하면 손뼉
    readonly List<Acting> fans = new List<Acting>(); float hype; IEnumerator Fan(Acting a, Vector3 at)
    {
        fans.Add(a); ChDan.taken.Add(a); var home = a.transform.position; float hy = a.transform.eulerAngles.y; home.y = 0; var look = a.folk.look; float yaw = Yaw_(A(0, -.6f) - at); yield return ChNol.Stroll(a, at, yaw, 1.7f, 8); a.folk.look = null; float clap = 0; int k = Random.Range(0, 9);
        while (mine) { a.See(T.position + Vector3.up * 1.0f); if (hype > .55f) { clap = Mathf.Repeat(now / beat_, 1); float o = .03f + .10f * Mathf.Abs(Mathf.Cos(clap * Mathf.PI)); a.Go(new Acting.Pose().Hip(0, -.02f - .02f * Mathf.Sin(clap * Mathf.PI), 0, 4).Back(2, 0, 0, 2, 0, 0).Hand(o, .86f, .20f, -o, .86f, .20f).Elbow(1.4f, 1.4f, .3f, .3f), 6); a.Face(2); } else { float s = Mathf.Sin((now / beat_ + k) * Mathf.PI); a.Go(new Acting.Pose().Hip(.01f * s, -.015f - .012f * Mathf.Abs(s), 0, 4, 0, 2 * s).Back(3, 0, 0, 3, 0, 0).Head(3 * s), 5); a.Face(0); } yield return null; }
        a.Face(0); a.lookW = 0; a.Off(); a.folk.look = look; yield return ChNol.Stroll(a, home, hy, 1.4f, 9); ChDan.taken.Remove(a); fans.Remove(a);
    }

    static int pick;
    protected override IEnumerator Do()
    {
        if (Poor(300, "삼백 원이나 해.", "밟기만 하는 건데 왜 이렇게 비싸.")) { yield return W(1); yield break; } Hud(true); yield return Step_(A(.86f, -.55f), Yaw_(A(0, .3f) - A(.86f, -.55f)), .7f); Eye(A(.95f, -2.95f, 1.92f), A(.10f, -.12f, .98f), 46);
        // 올라가서 고르기
        now = 0; beat_ = .5f; life2 = 0; gaps.Clear(); steps.Clear(); root = new Vector2(.30f, -.54f); foot[0] = to[0] = from[0] = new Vector2(.05f, -.54f); foot[1] = to[1] = from[1] = new Vector2(-.05f, -.54f); ft[0] = ft[1] = 1; spin = hop = 0; last = 0; me.Go(Dip, 5); var a0 = T.position; var r0 = T.rotation; yield return Over(.34f, u => { T.position = Vector3.Lerp(a0, A(0, -.54f, Up_ + .01f), Ease(u)) + Vector3.up * .12f * Mathf.Sin(u * Mathf.PI); T.rotation = Quaternion.Slerp(r0, Quaternion.Euler(0, 180, 0), Ease(u)); }); root = new Vector2(0, -.54f); Snd(Stomp, .6f, .8f);
        t.talk.Hint("Q E", "고르기", "S", "이걸로", "Esc", "그만"); int shown = -1; float s = 0; bool go = false; word.text = ""; AudioClip prev = null; for (int i = 0; i < 3; i++) Banju.Step[i].Warm(); while (true)
        {
            yield return null; s += dt; now += dt; beat_ = 60 / Banju.Step[pick].bpm; life2 = 0; Body(); Paint(); int mv = 0; if (Press(1) || Press(0)) { mv = -1; Tread(1); } if (Press(3) || Press(4)) { mv = 1; Tread(3); } if (Key_(Key.A, Key.LeftArrow)) mv = -1; if (Key_(Key.D, Key.RightArrow)) mv = 1; if (mv != 0) { pick = (pick + mv + 3) % 3; Snd(Beep(5), .7f); }
            if (Robot && s < .1f) pick = Mathf.Clamp((int)(Skill * 3), 0, 2); if (shown != pick) { shown = pick; prev = null; mu.Stop(); var q = Banju.Step[pick]; mid.text = "<  " + q.name + "  >"; mid.color = Hot(new Color(1, .95f, .7f), 1.4f); sub.text = q.star == 1 ? "쉬움" : q.star == 2 ? "보통" : "어려움"; sub.color = Hot(q.star == 1 ? new Color(.5f, 1, .6f) : q.star == 2 ? new Color(1, .85f, .4f) : new Color(1, .45f, .45f), 1.3f); }
            if (prev == null && Banju.Step[pick].Ready) { prev = Banju.Step[pick].Clip; mu.clip = prev; mu.time = Banju.Step[pick].bar * 2; mu.volume = .35f; mu.pitch = 1; mu.Play(); }
            if (Press(2) || Left || Robot && s > 1.6f && Banju.Step[pick].Ready) { Tread(2); go = true; break; } if (Pad.Back) break;
        }
        mu.Stop(); if (go)
        {
            var song = Banju.Step[pick]; Purse.Money(-300); Snd("coin", .7f); Snd(Beep(12), 1); mid.text = sub.text = ""; while (!song.Ready) yield return null; Chart(song); mu.clip = song.Clip; mu.volume = .85f; mu.time = 0; life = life2 = .5f; now = -1.4f; float acc = 0, full = 0, err = Mathf.Lerp(.11f, .022f, Skill), rs = 0; int combo = 0, top = 0, perf = 0, good = 0, miss = 0, spun = 0; foreach (var q in steps) q.st = 0; int gi = 0; bool started = false, dead = false, cheer = false; float idleT = 0, warned = 0; var plan = new Dictionary<Step, float>(); if (Robot) foreach (var q in steps) plan[q] = q.at + (R(-1, 1) + R(-1, 1)) * err;
            t.talk.Hint("Q E S Z C", "발판 밟기", "Space", "한 바퀴 돌기", "Esc", "그만"); Goal("콩콩스텝", "점", 550, 750, 900); full = steps.Count; var d1 = ChDan.Kid("deok"); var d2 = ChDan.Kid("bora"); if (d1 && !ChDan.taken.Contains(d1)) StartCoroutine(Fan(d1, A(.86f, -1.78f))); if (d2 && !ChDan.taken.Contains(d2)) StartCoroutine(Fan(d2, A(1.22f, -1.28f))); hype = 0;
            while (now < song.len - .9f && !dead)
            {
                yield return null; float want = now + dt; if (!started && want >= 0) { started = true; mu.time = 0; mu.Play(); want = 0; } if (started && mu.isPlaying && Time.captureDeltaTime <= 0) { float e = mu.time - want; want += Mathf.Abs(e) > .12f ? e : e * Mathf.Min(1, dt * 4); } now = want;
                bool turn = Space; if (Robot) { turn = gi < gaps.Count && now > gaps[gi].x + .08f && spin <= 0 && Skill > .6f; } while (gi < gaps.Count && now > gaps[gi].y) gi++;
                if (turn && spin <= 0) { spin = 1; Snd(Sweep, .8f); bool ok = false; foreach (var g in gaps) if (now > g.x - .12f && now < g.y - .28f) ok = true; if (ok) { spun++; acc += 1.5f; life = Mathf.Min(1, life + .12f); Judge("한 바퀴!", new Color(.5f, 1, .75f)); hype = 1; if (spun == 1) { Say("어, 어지러워."); if (d1 && fans.Contains(d1)) StartCoroutine(After(.7f, () => Tell(d1.folk, "나는 두 바퀴도 도는데.", "야, 이따 나 그거 가르쳐 줘라."))); } } }
                if (spin > 0) { spin = Mathf.Max(0, spin - dt / .46f); hop = .12f * Mathf.Sin(spin * Mathf.PI); if (spin <= 0) { hop = 0; Snd(Stomp, .7f, .85f); foot[0] = to[0] = from[0] = root + new Vector2(.06f, 0); foot[1] = to[1] = from[1] = root - new Vector2(.06f, 0); } }
                for (int k = 0; k < 5; k++)
                {
                    bool pr = Press(k) && spin <= 0; if (Robot && spin <= 0) foreach (var q in steps) if (q.st == 0 && q.pad == k && plan[q] <= now && now < q.at + .2f) { pr = R(0, 1) < .985f; break; } if (!pr) continue; idleT = 0; Step hit = null; foreach (var q in steps) if (q.st == 0 && q.pad == k && Mathf.Abs(q.at - now) < .16f) { hit = q; break; } bool both = false; if (hit != null) foreach (var q in steps) if (q != hit && Mathf.Abs(q.at - hit.at) < .01f) both = true; Tread(k, both);
                    if (hit == null) { life = Mathf.Max(0, life - .012f); continue; } hit.st = 1; float e = Mathf.Abs(hit.at - now); combo++; top = Mathf.Max(top, combo); if (e < .07f) { perf++; acc += 1; life = Mathf.Min(1, life + .022f); Judge("완벽", new Color(1, .93f, .4f)); } else { good++; acc += .55f; life = Mathf.Min(1, life + .008f); Judge("좋음", new Color(.5f, .9f, 1)); } sub.text = combo > 3 ? combo + "번 연속" : ""; sub.color = Color.white; if (combo == 30 || combo == 70) { hype = 1; if (d2 && fans.Contains(d2)) Tell(d2.folk, "뭐야, 왜 안 틀려.", "야, 다음은 나야."); }
                }
                foreach (var q in steps) if (q.st == 0 && now > q.at + .16f) { q.st = 2; miss++; if (combo > 12) { hype = 0; if (warned <= 0 && d1 && fans.Contains(d1)) { warned = 9; Tell(d1.folk, "내가 하면 거기 안 틀린다.", "거봐, 거기 어렵다 그랬잖아."); } } combo = 0; sub.text = ""; life -= .045f; Judge("놓침", new Color(1, .45f, .5f)); } warned -= dt; hype = Mathf.MoveTowards(hype, combo > 20 ? .7f : .2f, dt * .15f);
                life2 = Mathf.Lerp(life2, Mathf.Clamp01(life), dt * 9); if (life <= 0 && now > 12) dead = true; life = Mathf.Max(0, life); if (life > 0) idleT += dt; Body(); Paint(); if (Pad.Back) { dead = true; miss = -1; }
            }
            float sum = Mathf.Min(1000, acc / Mathf.Max(1, full) * 1000); if (dead) { yield return Over(.5f, u => { mu.pitch = 1 - .8f * u; mu.volume = .85f * (1 - u); Body(); }); mu.Stop(); steps.Clear(); word.text = miss < 0 ? "" : "끝!"; word.color = Hot(new Color(1, .4f, .4f), 1.5f); word.fontSize = 1.5f; if (miss >= 0) { Say("아, 벌써 끝났어?", "아, 내 삼백 원."); me.Face(4); } yield return W(1.1f); }
            else { mu.Stop(); steps.Clear(); gaps.Clear(); word.text = ((int)sum).ToString(); word.color = Hot(new Color(1, .93f, .4f), 1.5f); word.fontSize = 2.0f; mid.text = song.name; sub.text = "최고 " + top + "번 연속"; Paint(); foot[0] = to[0] = new Vector2(.07f, -.54f); foot[1] = to[1] = new Vector2(-.07f, -.54f); hype = sum > 700 ? 1 : .3f; me.Face(sum > 550 ? 2 : 0); me.Go(sum > 550 ? Acting.Cheer : Pant_, 3); for (int i = 0; i < 4; i++) { Snd(Beep(new[] { 0, 4, 7, 12 }[i]), .9f); yield return W(.1f); } Beat("콩콩스텝", (int)sum, false, "점", 550, 750, 900); if (perf + good > 40) Debug.Log($"발판 {song.name} {(int)sum}점 완벽 {perf} 좋음 {good} 놓침 {miss} 돌기 {spun} 연속 {top} 화살 {full}"); yield return W(1.5f); me.Go(Pant_, 3); if (sum > 400) Say("아, 숨차.", "이거 체육보다 힘들어."); yield return W(1.1f); }
        }
        // 내려오기
        mu.Stop(); me.Face(0); steps.Clear(); gaps.Clear(); word.text = sub.text = mid.text = ""; me.hop = 0; me.Go(Dip, 5); var b0 = T.position; yield return Over(.38f, u => { T.position = Vector3.Lerp(b0, new Vector3(A(.92f, -.75f).x, 0, A(.92f, -.75f).z), Ease(u)) + Vector3.up * .10f * Mathf.Sin(u * Mathf.PI); T.rotation = Quaternion.Slerp(Quaternion.Euler(0, 180, 0), Quaternion.Euler(0, -90, 0), Ease(u)); }); Snd("tok", .4f, .8f); me.Go(Acting.Stand, 3); for (int i = 0; i < 5; i++) if (pad[i]) pad[i].localPosition = pad0[i]; Hud(false); yield return W(.2f); me.Off(); yield return Step_(stand, 0, .55f);
    }
    IEnumerator After(float s, System.Action f) { yield return W(s); if (mine) f(); }
    static readonly Acting.Pose Pant_ = new Acting.Pose().Hip(0, -.09f, -.05f, 30).Back(16, 0, 0, 10, 0, 0).Head(-12).Hand(.10f, .40f, .14f, -.10f, .40f, .14f).Elbow(1.3f, 1.3f).Foot(.03f, 0, .02f, -.03f, 0, .02f).Tip(0, 0, 10, -10);
}
