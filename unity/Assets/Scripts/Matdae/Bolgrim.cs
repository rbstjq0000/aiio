using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 얼굴에 그림. 노점 누나가 밑그림만 떠 주면 내가 붓으로 덕배 볼을 칠함. 오래 대고 있으면 덕배가 간지러워서 고개를 홱 돌림. 그 전에 붓을 떼야 함
// 다음엔 덕배가 내 볼에 그림. 간지러워서 고개가 자꾸 돌아가는데 마우스로 버텨야 덜 엉망이 됨. 그린 건 자고 일어날 때까지 둘 다 달고 다님
public class Bolgrim : Noli
{
    public Acting nuna; public Mesh[] face; public Texture2D dot; static readonly Vector2 cheek = new Vector2(.192f, .330f); const int N = Chajang.N;
    protected override string[] Hello => new[] { "나 태극기 그려 줘. 멋있게.", "야 저기 얼굴에 그림 그려 준대!" }; protected override string[] Again => new[] { "이거 지우고 또 해. 침 묻히면 지워져.", "반대쪽 볼에도 해 줘." };
    protected override float Big => .80f; protected override Vector3 Stand_(int w) => w == 0 ? new Vector3(-.05f, 0, -.66f) : Vector3.zero; protected override float Turn(int w) => w == 0 ? 0 : 180; protected override Acting.Pose Rest => Acting.Stand; protected override void Keep() { }
    public override Vector3 Mark => W(new Vector3(0, 1.15f, 0)); public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x, p.z + .3f).magnitude - .7f); }

    static readonly Color32[] Ink = { new Color32(206, 28, 36, 255), new Color32(24, 62, 158, 255), new Color32(26, 24, 30, 255), new Color32(250, 248, 242, 255) }; static readonly string[] InkN = { "빨강", "파랑", "검정", "하양" }, What = { "태극", "세 줄", "축구공" };
    static AudioClip But => Sfx.New("붓 사악", .5f, (t, r) => ((float)r.NextDouble() * 2 - 1) * .22f * (.6f + .4f * Mathf.Sin(t * 88)) * (1 - .3f * Mathf.Sin(t * 12.566f))); static AudioClip Kkik => Sfx.New("붓 헹굼", .3f, (t, r) => (Mathf.Sin(6.2832f * (500 + 900 * t + 160 * Mathf.Sin(t * 70)) * t) * .25f + ((float)r.NextDouble() - .5f) * .2f) * Mathf.Exp(-t * 11));
    static readonly Son.Pose Pen = new Son.Pose { i = new Vector3(44, 44, 22), m = new Vector3(52, 52, 28), r = new Vector3(64, 66, 36), p = new Vector3(68, 70, 40), t1 = new Vector3(20, 10, 22), t2 = new Vector3(16, -14, -14), t3 = new Vector3(0, -12, -16) };

    // ── 볼 ── 머리뼈에 붙은 얼굴 판을 훑어서 붓이 닿은 자리를 찾음
    class Bol { public Transform head; public Vector3[] v, n; public Vector2[] uv; public int[] t; public Texture2D tex; public Color32[] px; public bool dirty; public byte[] want; public float scale, most; public Vector3[] pos; public bool[] has; public Vector3 c0, n0, ax, ay; }      // scale은 1미터가 그림에서 몇인지
    readonly Bol[] b = new Bol[2]; int what, ink, turn_; float load, touch, flinch, warn, limit, clock, tick; Vector3 cur; bool down, hit, bump; Vector2 uvWas; Vector3 at, norm; Transform but, look; float wipe; Vector2 off, offV, push_; readonly float[] got = new float[2]; float lift; Vector3 aimAt, nAim; bool live;
    Bol Make(int w) { var m = face[w]; var q = new Bol { v = m.vertices, n = m.normals, uv = m.uv, t = m.triangles, tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }, px = new Color32[N * N], want = new byte[N * N] }; q.head = Body(w).Head; float a = 0, c = 0; for (int i = 0; i < q.t.Length; i += 3) { int x = q.t[i], y = q.t[i + 1], z = q.t[i + 2]; if (((q.uv[x] + q.uv[y] + q.uv[z]) / 3 - cheek).magnitude > .09f) continue; var e = q.uv[y] - q.uv[x]; var f = q.uv[z] - q.uv[x]; a += Mathf.Abs(e.x * f.y - e.y * f.x); c += Vector3.Cross(q.head.TransformVector(q.v[y] - q.v[x]), q.head.TransformVector(q.v[z] - q.v[x])).magnitude; } q.scale = Mathf.Sqrt(a / Mathf.Max(c, 1e-9f)); Flat_(q); return q; }
    // 그림 칸마다 얼굴 어디인지 적어 둠. 그림판은 볼 옆에서 눌려 있어서 거리는 다 이걸로 잼
    static void Flat_(Bol q)
    {
        q.pos = new Vector3[N * N]; q.has = new bool[N * N]; var sc = q.head.lossyScale; for (int i = 0; i < q.t.Length; i += 3)
        {
            int A = q.t[i], B = q.t[i + 1], C = q.t[i + 2]; Vector2 a = q.uv[A] * N, b = q.uv[B] * N, c = q.uv[C] * N; float det = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y); if (Mathf.Abs(det) < 1e-6f || a.x < 2 || b.x < 2 || c.x < 2) continue; var pa = Vector3.Scale(q.v[A], sc); var pb = Vector3.Scale(q.v[B], sc); var pc = Vector3.Scale(q.v[C], sc); if (((a + b + c) / (3f * N) - cheek).magnitude < .10f) foreach (var (u, w, x, y) in new[] { (a, b, pa, pb), (b, c, pb, pc), (c, a, pc, pa) }) { float d = (y - x).magnitude; if (d > 1e-4f) q.most = Mathf.Max(q.most, (w - u).magnitude / N / d); }
            int x0 = Mathf.Max(0, (int)Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 1), x1 = Mathf.Min(N - 1, (int)Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + 1), y0 = Mathf.Max(0, (int)Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - 1), y1 = Mathf.Min(N - 1, (int)Mathf.Max(a.y, Mathf.Max(b.y, c.y)) + 1); for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float px = x + .5f - a.x, py = y + .5f - a.y, u = (px * (c.y - a.y) - (c.x - a.x) * py) / det, w = ((b.x - a.x) * py - px * (b.y - a.y)) / det; if (u < -.02f || w < -.02f || u + w > 1.02f) continue; int k = y * N + x; q.pos[k] = pa + (pb - pa) * u + (pc - pa) * w; q.has[k] = true; }
        }
        q.most = Mathf.Min(q.most, q.scale * 4); int At(Vector2 u) => (int)(u.y * N) * N + (int)(u.x * N); q.c0 = q.pos[At(cheek)]; float best = 9; for (int i = 0; i < q.v.Length; i++) { float d = (q.uv[i] - cheek).sqrMagnitude; if (d < best) { best = d; q.n0 = q.n[i].normalized; } } var up = q.head.InverseTransformDirection(Vector3.up); q.ax = Vector3.Cross(up, q.n0).normalized; if (Vector3.Dot(q.pos[At(cheek + new Vector2(.02f, 0))] - q.c0, q.ax) < 0) q.ax = -q.ax; q.ay = Vector3.ProjectOnPlane(up, q.n0).normalized;
    }
    // 볼 한가운데서 오른쪽 x, 위 y만큼 간 자리
    static Vector3 Spot(Bol q, Vector2 p) { var v = q.c0 + q.ax * p.x + q.ay * p.y; var s = q.head.lossyScale; return q.head.TransformPoint(new Vector3(v.x / s.x, v.y / s.y, v.z / s.z)); } static Vector3 Out_(Bol q) => q.head.TransformDirection(q.n0).normalized;
    static bool Ray_(Bol q, Vector3 o, Vector3 d, out Vector2 uv, out Vector3 p, out Vector3 n)
    {
        o = q.head.InverseTransformPoint(o); d = q.head.InverseTransformVector(d); float best = 1e9f; uv = Vector2.zero; p = n = Vector3.zero; for (int i = 0; i < q.t.Length; i += 3)
        {
            var a = q.v[q.t[i]]; var e1 = q.v[q.t[i + 1]] - a; var e2 = q.v[q.t[i + 2]] - a; var h = Vector3.Cross(d, e2); float k = Vector3.Dot(e1, h); if (Mathf.Abs(k) < 1e-12f) continue; float f = 1 / k; var s = o - a; float u = f * Vector3.Dot(s, h); if (u < 0 || u > 1) continue; var g = Vector3.Cross(s, e1); float w = f * Vector3.Dot(d, g); if (w < 0 || u + w > 1) continue; float t = f * Vector3.Dot(e2, g); if (t < 0 || t > best) continue; best = t; uv = q.uv[q.t[i]] * (1 - u - w) + q.uv[q.t[i + 1]] * u + q.uv[q.t[i + 2]] * w; p = a + e1 * u + e2 * w; n = q.n[q.t[i]] * (1 - u - w) + q.n[q.t[i + 1]] * u + q.n[q.t[i + 2]] * w;
        }
        if (best > 1e8f) return false; p = q.head.TransformPoint(p); n = q.head.TransformDirection(n).normalized; return true;
    }

    // 그릴 것. 볼 한가운데서 잰 자리(미터)마다 무슨 색인지. 0은 바깥
    const float Rad = .029f; static int Id(int w, Vector2 p)
    {
        if (w == 0) { if (p.magnitude > Rad) return 0; float a = .588f; var q = new Vector2(p.x * Mathf.Cos(a) - p.y * Mathf.Sin(a), p.x * Mathf.Sin(a) + p.y * Mathf.Cos(a)); float h = Rad / 2; if ((q - new Vector2(-h, 0)).magnitude < h) return 1; if ((q - new Vector2(h, 0)).magnitude < h) return 2; return q.y > 0 ? 1 : 2; }
        if (w == 1) { float a = -.42f; var q = new Vector2(p.x * Mathf.Cos(a) - p.y * Mathf.Sin(a), p.x * Mathf.Sin(a) + p.y * Mathf.Cos(a)); if (Mathf.Abs(q.x) > Rad * 1.05f || Mathf.Abs(q.y) > Rad * .72f) return 0; return q.y > Rad * .24f ? 1 : q.y > -Rad * .24f ? 4 : 2; }
        if (p.magnitude > Rad) return 0; for (int i = 0; i < 6; i++) { float a = i * 1.2566f + 1.5708f; var c = i == 5 ? Vector2.zero : new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Rad * .98f; var q = p - c; float r = q.magnitude, th = Mathf.Repeat(Mathf.Atan2(q.y, q.x) - 1.5708f + (i == 5 ? 0 : .628f), 1.2566f) - .6283f; if (r * Mathf.Cos(th) < Rad * (i == 5 ? .30f : .30f) * .81f) return 3; } return 4;
    }
    void Guide(Bol q) { for (int y = 1; y < N - 1; y++) for (int x = 1; x < N - 1; x++) { if (!q.has[y * N + x]) { q.want[y * N + x] = 0; continue; } var o = q.pos[y * N + x] - q.c0; if (o.magnitude > .06f) { q.want[y * N + x] = 0; continue; } var p = new Vector2(Vector3.Dot(o, q.ax), Vector3.Dot(o, q.ay)); int i = Id(what, p); q.want[y * N + x] = (byte)i; bool e = false; float s = .0007f; for (int k = 0; k < 4 && !e; k++) e = Id(what, p + new Vector2(k == 0 ? s : k == 1 ? -s : 0, k == 2 ? s : k == 3 ? -s : 0)) != i; if (e) q.px[y * N + x] = new Color32(70, 60, 66, 150); } q.dirty = true; }
    void Stamp(Bol q, Vector2 uv, float rad, int c, float k)
    {
        int j0 = Mathf.Clamp((int)(uv.y * N), 0, N - 1) * N + Mathf.Clamp((int)(uv.x * N), 0, N - 1); if (!q.has[j0]) return; var o3 = q.pos[j0]; float r = rad * q.most * N, soft = 1.5f / (q.scale * N); int x0 = Mathf.Max(0, (int)(uv.x * N - r - 1)), x1 = Mathf.Min(N - 1, (int)(uv.x * N + r + 1)), y0 = Mathf.Max(0, (int)(uv.y * N - r - 1)), y1 = Mathf.Min(N - 1, (int)(uv.y * N + r + 1)); for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { if (!q.has[y * N + x]) continue; float d = (q.pos[y * N + x] - o3).magnitude, a = Mathf.Clamp01((rad - d) / soft) * k * (.86f + .14f * Mathf.PerlinNoise(x * .22f, y * .22f)); if (a <= 0) continue; int i = y * N + x; var o = q.px[i]; float oa = o.a / 255f, na = a + oa * (1 - a); q.px[i] = na < .004f ? o : new Color32((byte)((Ink[c].r * a + o.r * oa * (1 - a)) / na), (byte)((Ink[c].g * a + o.g * oa * (1 - a)) / na), (byte)((Ink[c].b * a + o.b * oa * (1 - a)) / na), (byte)(na * 255)); } q.dirty = true;
    }
    void Line_(Bol q, Vector2 a, Vector2 c, float rad, int k, float w) { int J(Vector2 u) => Mathf.Clamp((int)(u.y * N), 0, N - 1) * N + Mathf.Clamp((int)(u.x * N), 0, N - 1); float d = (q.pos[J(a)] - q.pos[J(c)]).magnitude, s = rad * .35f; if (d > .08f) return; int n = Mathf.Max(1, Mathf.CeilToInt(d / s)); for (int i = 1; i <= n; i++) Stamp(q, Vector2.Lerp(a, c, i / (float)n), rad, k, w); }
    float Grade(Bol q, out float fill, out float mess) { int all = 0, ok = 0, bad = 0, outN = 0; for (int i = 0; i < q.px.Length; i++) { int w = q.want[i]; var c = q.px[i]; if (w == 0) { if (c.a > 170) outN++; continue; } all++; if (c.a < 110) continue; int near = 0; float bd = 1e9f; for (int k = 0; k < 4; k++) { float d = Mathf.Pow(c.r - Ink[k].r, 2) + Mathf.Pow(c.g - Ink[k].g, 2) + Mathf.Pow(c.b - Ink[k].b, 2); if (d < bd) { bd = d; near = k + 1; } } if (near == w) ok++; else bad++; } fill = ok / (float)all; mess = (outN + bad) / (float)all; return Mathf.Clamp01(fill * 1.06f - mess * .55f); }
    void Flush_(int w) { var q = b[w]; if (!q.dirty) return; q.dirty = false; q.tex.SetPixels32(q.px); q.tex.Apply(false); Body(w).folk.Paint(q.tex); }

    // ── 한 판 ──
    protected override IEnumerator Match()
    {
        phase = "앉음"; score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); b[0] = Make(0); b[1] = Make(1); live = false; off = offV = push_ = Vector2.zero; if (!but) { but = Part("but", Vector3.zero); look = new GameObject("볼 돌리기").transform; look.SetParent(stage, false); } but.gameObject.SetActive(false);
        if (Purse.Won < 500 && !Meok.robot) { cam.To(new Vector3(-1.15f, 1.25f, -1.5f), new Vector3(.1f, .8f, .5f), 50, 0); Nu("그림은 오백 원이야. 돈 모이면 또 와.", "오백 원. 둘이 합쳐도 없어?"); yield return new WaitForSeconds(1.8f); Say(1, "너 어제 용돈 받았잖아.", "내 돼지저금통 털까?"); yield return new WaitForSeconds(1.8f); done_ = true; yield break; }
        Purse.Money(-500); Snd("coin", .6f); yield return Sit(1); cam.To(new Vector3(-1.05f, 1.2f, -1.45f), new Vector3(.05f, .82f, .25f), 48, 0); Nu("뭐 그려 줄까?", "밑그림은 내가 해 줄게. 칠은 네가 해 봐."); float t = 0; while (true) { t += Time.deltaTime; if (K(Key.A)) { what = (what + 2) % 3; Snd("tok", .4f, 1.2f); } if (K(Key.D)) { what = (what + 1) % 3; Snd("tok", .4f, 1.3f); } hud.Cards(What, what); talk.Hint("A D", "그림 고르기", "E", "이걸로"); hud.Tag("얼굴에 그림", "볼에 그릴 것"); yield return null; if (t > .3f && (Pad.Use || Meok.robot)) break; }
        hud.Cards(null); talk.Hint(); Snd("press", .5f); Guide(b[1]); yield return Mine(); yield return His(); yield return Both();
    }
    bool done_; protected override bool Once => done_; static bool K(Key k) => Pad.Kb != null && Pad.Kb[k].wasPressedThisFrame;
    protected override void Wipe() { done_ = false; hud.Cards(null); hud.low = false; if (but) but.gameObject.SetActive(false); live = false; for (int w = 0; w < 2; w++) { var q = w == 0 ? me : him; if (!q || q.folk.sit < .3f) continue; var f = q.transform.forward * .40f; q.transform.position += f; var l = stage.InverseTransformVector(f); foot[w] += new Vector3(l.x, 0, l.z); }      // 앉은 채로 그만두면 의자 앞으로 나와서 섬
        foreach (var a in new[] { me, him }) { a.folk.sit = 0; a.folk.kick = 0; a.folk.look = null; a.folk.lookWide = 100; a.reachW = a.reachW2 = 0; } if (him) Momjit.Nip(him, 0, false); cam.clear = false; for (int w = 0; w < 2; w++) if (b[w] != null) { if (!Chajang.Drawn(w)) Body(w).folk.Paint(null); b[w] = null; } Chajang.Put(); if (nuna) { nuna.reachW = 0; nuna.Face(0); } }
    void Nu(params string[] s) { var q = Fresh(s); talk.Tell(nuna.Head, q); Voice.Say(mouth1, q, 1.28f); }
    // 걸상에 앉음. 앉은 사람은 볼을 이쪽으로 돌림
    IEnumerator Sit(int w) { var a = Body(w); a.Off(); a.folk.seat = .445f / a.folk.transform.localScale.x; for (float t = 0; t < .45f; t += Time.deltaTime) { a.folk.sit = Mathf.SmoothStep(0, 1, t / .45f); yield return null; } a.folk.sit = 1; Snd("press", .4f, .9f); }
    void Hold(int w, Vector2 o) { var f = Body(w).folk; f.lookWide = 180; f.lookRange = 30; var h = Body(w).Head.position; var T = Body(w).transform; float yaw = -38 + o.x * 57, pit = o.y * 57; look.position = h + T.rotation * (Quaternion.Euler(-pit, yaw, 0) * Vector3.forward) * 2; f.look = look; }

    // ── 내가 칠함 ──
    IEnumerator Mine()
    {
        phase = "칠하기"; Eye(true); cam.clear = true; cam.Cut(); live = true; ink = 0; load = 1; touch = warn = flinch = wipe = 0; limit = Random.Range(1.9f, 3.0f); clock = 45; tick = 0; for (float t = 0; t < .8f; t += Time.deltaTime) { Hold(1, Vector2.zero); if (t < .3f) { aimAt = Spot(b[1], Vector2.zero); nAim = Out_(b[1]); } else { aimAt = Vector3.Lerp(aimAt, Spot(b[1], Vector2.zero), Time.deltaTime * 12); nAim = Vector3.Slerp(nAim, Out_(b[1]), Time.deltaTime * 12); } yield return null; } aimAt = Spot(b[1], Vector2.zero); nAim = Out_(b[1]); cur = aimAt; down = hit = false; but.gameObject.SetActive(true); talk.Hint("왼쪽 단추", "칠하기", "1 2 3 4", "색 바꾸기", "E", "다 됐다"); hud.TagUp(true); Say(1, "간지러우면 말한다.", "눈은 찌르지 마."); float end = 0;
        while (clock > 0)
        {
            float dt = Time.deltaTime; clock -= dt; var kb = Pad.Kb; int was = ink; if (kb != null) for (int i = 0; i < 4; i++) if (kb[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) ink = i; float wh = Pad.Ms == null ? 0 : Pad.Ms.scroll.ReadValue().y; if (wh != 0) ink = (ink + (wh > 0 ? 3 : 1)) % 4; if (botInk >= 0) { ink = botInk; botInk = -1; } if (ink != was || kb != null && kb[Key.R].wasPressedThisFrame) { load = 1; lift = 1; Sfx.Play(ear, Kkik, .4f, Random.Range(.9f, 1.1f)); }
            hud.Cards(InkN, ink); hud.Tag($"{What[what]} 그리기", load < .12f ? "물감 다 씀. 색 번호 다시 누르기" : $"{Mathf.CeilToInt(clock)}초"); Tickle(dt); Hold(1, off + Vector2.up * .0f); yield return null; Brush(dt); Flush_(1); if (Pad.Use && clock < 42) break; if (Meok.robot && botDone) { end += dt; if (end > .3f) break; }
        }
        got[0] = Grade(b[1], out float fill, out float mess); live = false; hud.Cards(null); talk.Hint(); Hum(But, 0); but.gameObject.SetActive(false); son.Hide(); last = $"{What[what]} 칠함 {fill:0.00} 삐져나옴 {mess:0.00} 점수 {got[0]:0.00} 움찔 {jerks}"; hud.Tag(); Clean_(b[1]); Flush_(1); him.Face(0); off = Vector2.zero; for (float t = 0; t < 1.5f; t += Time.deltaTime) { Hold(1, Vector2.zero); yield return null; } string s = got[0] > .72f ? Fresh(new[] { "어? 진짜 똑같네. 너 미술 배웠니?", "누나보다 잘하는데?" }) : got[0] > .42f ? Fresh(new[] { "멀리서 보면 괜찮아.", "음, 뭔지는 알겠다." }) : Fresh(new[] { "이거… 새로 나온 국기야?", "괜찮아, 밤이라 안 보여." }); hud.Big(got[0] > .72f ? "똑같다!" : got[0] > .42f ? "그럴듯하다" : "뭉개졌다", 1.3f, got[0] > .42f ? Gold : Pale); Snd(got[0] > .42f ? "win" : "lose", .5f); Nu(s); for (float t = 0; t < 1.6f; t += Time.deltaTime) { Hold(1, Vector2.zero); yield return null; } Eye(false);
    }
    int jerks, botInk = -1; bool botDone;
    // 밑그림 선만 지움
    void Clean_(Bol q) { for (int i = 0; i < q.px.Length; i++) if (q.px[i].a > 0 && q.px[i].a <= 152 && q.px[i].r == 70) q.px[i] = new Color32(0, 0, 0, 0); q.dirty = true; }
    // 간지럼. 붓을 오래 대고 있으면 올라옴. 얼굴 찡그리면 곧 돌림
    void Tickle(float dt)
    {
        touch = down && hit ? touch + dt : Mathf.Max(0, touch - dt * 2.2f); if (warn > 0) { warn -= dt; him.shake = .5f; if (warn <= 0) { flinch = .55f; jerks++; push_ = new Vector2(Random.value < .5f ? -1 : 1, Random.Range(-.4f, .6f)); him.Face(2); Say(1, "으히히히!", "간지러워 간지러워!", "으악, 거기 간지러!", "푸하하, 그만!"); Snd("hwak", .4f, 1.2f); touch = 0; limit = Random.Range(1.7f, 2.9f); } else if (!down && warn < .28f) { warn = 0; him.shake = 0; him.Face(0); limit = Random.Range(2.0f, 3.2f); touch = .3f; } } else if (touch > limit) { warn = .55f; him.Face(6); Snd("sarak", .3f, 1.6f); }
        if (flinch > 0) { flinch -= dt; him.shake = 0; if (flinch <= 0) him.Face(0); } var to = flinch > 0 ? push_ * (.34f * Mathf.Sin(Mathf.Clamp01(flinch / .55f) * Mathf.PI)) : new Vector2(.012f * Mathf.Sin(Time.time * 1.3f), .008f * Mathf.Sin(Time.time * 1.9f)); off = Vector2.Lerp(off, to, 1 - Mathf.Exp(-22 * dt));
    }
    void Brush(float dt)
    {
        var c = Lens.transform; var N_ = (Lens.transform.position - aimAt).normalized; cur += Ttara.On(Lens, aimAt, -c.forward, Pad.Stroke()); var rel = cur - aimAt; rel = Vector3.ProjectOnPlane(rel, c.forward); if (rel.magnitude > .085f) rel = rel.normalized * .085f; cur = aimAt + rel; down = Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Fire; lift = Mathf.MoveTowards(lift, 0, dt * 4.5f); bool ray = Ray_(b[1], c.position, cur - c.position, out var uv, out var p, out var n); bool on2 = down && ray && lift < .3f; at = ray ? p : cur; norm = ray ? n : N_; float v = 0; if (on2) { v = hit ? (uv - uvWas).magnitude / b[1].scale / Mathf.Max(dt, 1e-4f) : 0; if (load > .02f) { float r = .0040f + .0010f * Mathf.Min(1, touch * .5f), a = Mathf.Clamp01(load * 3) * .92f; if (hit) Line_(b[1], uvWas, uv, r, ink, a); else { Stamp(b[1], uv, r, ink, a); Snd("tok", .12f, 1.9f); } load = Mathf.Max(0, load - dt * .11f - v * dt * .55f); } uvWas = uv; } hit = on2; Hum(But, on2 ? Mathf.Clamp01(v * 5) * .34f : 0, .9f + Mathf.Min(.4f, v * 1.2f));
        var tip = at + norm * (on2 ? -.001f : .012f) - c.forward * .10f * lift + c.right * .10f * lift - c.up * .05f * lift; var dir = (c.right * .50f - c.up * .42f - c.forward * .76f).normalized; if (on2) dir = (dir + c.right * Mathf.Clamp(v * .3f, -.1f, .1f)).normalized; Put_(but, tip, dir); var hold = tip + dir * .062f; var fore = (-c.right * .50f + c.up * .34f + c.forward * .80f).normalized; var back = Vector3.ProjectOnPlane(c.up * .80f + c.right * .52f - c.forward * .20f, fore).normalized; float B = Big; son.Palm(hold - fore * .052f * B + back * .030f * B, fore, back, Pen); var side = Vector3.Cross(dir, fore).normalized; son.Touch(0, hold + dir * .004f + fore * .0046f - side * .0010f); son.Touch(4, hold - fore * .0046f); son.Touch(1, hold - dir * .010f + fore * .0050f - side * .0024f);
    }
    static void Put_(Transform t, Vector3 tip, Vector3 dir) { t.rotation = Quaternion.FromToRotation(Vector3.up, -dir); t.position = tip + dir * .250f; }

    // ── 덕배가 그림 ── 붓은 제 길로 가는데 내 고개가 자꾸 돌아감. 마우스로 버티기
    IEnumerator His()
    {
        phase = "자리 바꿈"; yield return Trip.Dark(true, .25f); him.folk.sit = 0; him.folk.look = null; him.shake = 0; foot[0] = new Vector3(0, foot[0].y, 0); foot[1] = new Vector3(-.43f, foot[1].y, -.33f); me.transform.rotation = Quaternion.Euler(0, stage.eulerAngles.y + 180, 0); him.transform.rotation = Quaternion.Euler(0, stage.eulerAngles.y + 52, 0); me.folk.seat = .445f; me.folk.sit = 1; me.Off(); him.Go(Dakn); Hold(0, Vector2.zero); cam.To(new Vector3(.32f, 1.00f, -1.04f), new Vector3(-.15f, .90f, -.08f), 37, 0); yield return null; Guide(b[0]); Clean_(b[0]); for (int i = 0; i < b[0].px.Length; i++) b[0].px[i] = default; Flush_(0); yield return Trip.Dark(false, .25f);
        phase = "참기"; for (float x = 0; x < .8f; x += Time.deltaTime) { Hold(0, Vector2.zero); yield return null; } live = true; off = offV = Vector2.zero; but.gameObject.SetActive(true); talk.Hint("마우스", "고개 버티기"); Momjit.Nip(him); hud.Tag("덕배가 그리는 중", "간지러워도 가만있기"); Say(1, "움직이지 마. 나 미술 상 탄 적 있어.", "가만있어. 작품 나온다."); aimAt = Spot(b[0], Vector2.zero); var nn = Out_(b[0]); var ax = b[0].head.TransformDirection(b[0].ax); var ay = b[0].head.TransformDirection(b[0].ay); var path = Path_(); float sway = 0, said = 3, gust = 1, tilt = 0; Vector2 gustD = Vector2.right; me.Face(0); foreach (var (c, line) in path)
        {
            bool first = true; Vector2 w0 = Vector2.zero; for (int i = 0; i + 1 < line.Count; i++)
            {
                float len = (line[i + 1] - line[i]).magnitude, T = Mathf.Max(.012f, len / .20f); for (float x = 0; x < T; x += Time.deltaTime)
                {
                    float dt = Time.deltaTime; said -= dt; gust -= dt; if (gust < 0) { gust = Random.Range(.5f, 1.1f); float g = Random.value * 6.283f; gustD = new Vector2(Mathf.Cos(g), Mathf.Sin(g) * .7f); tilt = Random.Range(.9f, 2.1f); me.Face(tilt > 1.6f ? 6 : 2); } var st = Pad.Stroke(); offV += (gustD * tilt * .85f - offV * 1.6f + off * 1.4f) * dt; off += offV * dt + new Vector2(-st.x, st.y) * 1.15f; off = Vector2.ClampMagnitude(off, .42f); if (off.magnitude > .40f) offV *= .3f; Hold(0, off); sway = Mathf.Max(sway, off.magnitude); yield return null;
                    var p = Vector2.Lerp(line[i], line[i + 1], Mathf.Clamp01(x / T)); var world = aimAt + ax * p.x + ay * p.y; bool r = Ray_(b[0], world + nn * .10f, -nn, out var uv, out var hp, out var hn); if (r) { if (!first && (uv - w0).magnitude / b[0].scale < .05f) Line_(b[0], w0, uv, .0050f, c, .95f); else Stamp(b[0], uv, .0050f, c, .95f); first = false; w0 = uv; } Flush_(0); Hum(But, .22f, 1.1f); var tip = r ? hp : world; var dir = (nn * .40f + (him.transform.position + Vector3.up * .66f - tip).normalized * .75f).normalized; Put_(but, tip, dir); him.reach = tip + dir * .066f; him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 8); him.See(world, 1); me.shake = .2f + .4f * off.magnitude; if (said < 0) { said = 3.4f; if (off.magnitude > .16f) Say(1, "야 움직였잖아!", "아 삐져나갔어. 네 탓이야.", "가만있으라고!"); else Say(1, "오, 잘 되는데?", "혀 내밀고 해야 잘 그려져."); }
                }
            }
            for (float x = 0; x < .05f; x += Time.deltaTime) { Hold(0, off); yield return null; }
        }
        Hum(But, 0); live = false; me.shake = 0; me.Face(0); him.reachW = 0; Momjit.Nip(him, 0, false); but.gameObject.SetActive(false); talk.Hint(); got[1] = Grade(b[0], out float fill, out float mess); last = $"덕배가 그림: 칠함 {fill:0.00} 삐져나옴 {mess:0.00} 점수 {got[1]:0.00} 제일 많이 돌아간 {sway:0.00}"; for (float t = 0; t < .9f; t += Time.deltaTime) { off = Vector2.Lerp(off, Vector2.zero, Time.deltaTime * 5); Hold(0, off); yield return null; }
    }
    static readonly Acting.Pose Dakn = new Acting.Pose().Hip(0, -.05f, .02f, 9).Back(6, 0, 0, 5, 0, 0).Head(-6).Hand(.16f, .82f, .32f, -.17f, .60f, .10f).Elbow(1.2f, .8f, .5f, .5f).Foot(.05f, 0, .04f, -.05f, 0, -.04f).Tip(0, 4, 8, -10);
    // 칠하는 차례. 색마다 위에서 아래로 한 줄씩. 한 줄에서 색이 끊기면 토막마다 따로 그음
    List<(int, List<Vector2>)> Path_()
    {
        var o = new List<(int, List<Vector2>)>(); foreach (int c in what == 0 ? new[] { 1, 2 } : what == 1 ? new[] { 1, 2, 4 } : new[] { 4, 3 })
        {
            bool rev = false; for (float y = Rad - .0040f; y > -Rad + .002f; y -= .0062f, rev = !rev)
            {
                var run = new List<Vector2>(); float a = 9; for (float x = -Rad * 1.1f; x < Rad * 1.1f + .002f; x += .001f) { bool on = Id(what, new Vector2(x, y)) == c; if (on && a > 8) a = x; if (!on && a < 8) { if (x - a > .003f) run.Add(new Vector2(a, x - .001f)); a = 9; } }
                if (rev) run.Reverse(); foreach (var r in run) { float u = r.x, w = r.y; if (w - u > .009f) { u += .0042f; w -= .0042f; } else u = w = (u + w) / 2; o.Add((c - 1, new List<Vector2> { new Vector2(rev ? w : u, y), new Vector2((rev ? u : w) + .0002f, y) })); }
            }
        }
        return o;
    }

    // ── 나란히 ── 둘 다 잘 그려져야 이긴 것. 그림이 잘 나온 쪽이 주먹을 번쩍
    static readonly Acting.Pose Ja = new Acting.Pose().Hip(0, 0, 0, -2).Back(-3, 0, 0, -2, 0, 0).Head(-3).Hand(.27f, 1.10f, .06f, -.17f, .52f, .06f).Elbow(1.9f, 1.4f, 0, .4f).Foot(.05f, 0, .02f, -.05f, 0, 0).Tip(8, 4, 10, -10);
    IEnumerator Both()
    {
        phase = "나란히"; hud.Tag(); him.See(Vector3.zero, 0); me.See(Vector3.zero, 0); Chajang.Face(1, b[1].tex); Chajang.Face(0, b[0].tex); yield return Trip.Dark(true, .25f); me.folk.sit = him.folk.sit = 0; me.folk.look = him.folk.look = null; foot[0] = new Vector3(-.24f, foot[0].y, -.62f); foot[1] = new Vector3(.24f, foot[1].y, -.62f); me.transform.rotation = Quaternion.Euler(0, stage.eulerAngles.y + 172, 0); him.transform.rotation = Quaternion.Euler(0, stage.eulerAngles.y + 168, 0); me.Go(Acting.Stand); him.Go(Acting.Stand); cam.To(new Vector3(-.34f, 1.02f, -2.16f), new Vector3(-.02f, .93f, -.6f), 33, 0); yield return null; yield return Trip.Dark(false, .25f); bool d_ = got[0] > .55f, m_ = got[1] > .55f, both = d_ && m_; score[both ? 0 : 1] = 1; hud.Big(both ? "둘 다 잘됐다!" : d_ ? "덕배만 잘됐다" : m_ ? "나만 잘됐다" : "둘 다 망했다", 1.3f, both ? Gold : Pale); Snd(both ? "win" : "ting", .7f); me.Face(m_ ? 2 : 4); him.Face(d_ ? 2 : 4); me.Go(m_ ? Ja : Acting.Stand, 3); him.Go(d_ ? Ja : Acting.Stand, 3); him.hop = me.hop = 0; yield return new WaitForSeconds(1.6f); if (!m_) Say(0, "이게 뭐야! 멍든 거 같잖아.", "이거 언제 지워져?"); else Say(0, "오, 덕배 좀 하는데?", "거울 없어? 나도 볼래."); yield return new WaitForSeconds(1.7f); Say(1, !d_ ? new[] { "나 지금 이상하지. 솔직히 말해 봐.", "사람들이 왜 나 보고 웃어?" } : new[] { "세수 안 할 거야. 내일까지.", "이러고 학교 가야지." }); last = $"{bouts + 1}판 내 그림 {got[0]:0.00}, 덕배 그림 {got[1]:0.00}"; yield return new WaitForSeconds(1.8f);
    }

    protected override void Tick(float dt) { if (phase == "칠하기" && fp) { var n = (-stage.forward * .80f + stage.right * -.52f + Vector3.up * .12f).normalized; if (nAim != Vector3.zero) n = Vector3.Slerp(n, nAim, .55f); var c = aimAt == Vector3.zero ? him.Head.position : aimAt; if (aimAt != Vector3.zero) cam.To(L(c + n * .315f), L(c - Vector3.up * .006f), 37, 0); } }

    // ── 시험 손 ── 색마다 지그재그로 칠하고, 찡그리면 뗌
    float botAt; bool near_; int botLine; List<(int, List<Vector2>)> botPath; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; if (phase == "참기") { mv = Vector2.ClampMagnitude(new Vector2(off.x, -off.y) / 1.15f / .0004f * Mathf.Lerp(.02f, .22f, skill), 40); return; } if (phase != "칠하기" || !live) { botPath = null; botDone = false; return; } if (botPath == null) { botPath = Path_(); botLine = 0; botAt = 0; botInk = botPath[0].Item1; } if (botLine >= botPath.Count) { botDone = true; return; } var (c, l) = botPath[botLine]; if (ink != c || load < .15f) { botInk = c; return; } bool stop = warn > 0 && skill > .3f || flinch > 0 || lift > .2f; if (!stop && near_) botAt += Time.deltaTime * Mathf.Lerp(.10f, .15f, skill); float d = botAt; int i = 0; while (i + 1 < l.Count && d > (l[i + 1] - l[i]).magnitude) { d -= (l[i + 1] - l[i]).magnitude; i++; } if (i + 1 >= l.Count) { botLine++; botAt = 0; return; } var p = Vector2.Lerp(l[i], l[i + 1], d / Mathf.Max(1e-5f, (l[i + 1] - l[i]).magnitude)) + Random.insideUnitCircle * .006f * (1 - skill); var to = Lens.WorldToScreenPoint(Spot(b[1], p)); var now = Lens.WorldToScreenPoint(cur); mv = Vector2.ClampMagnitude(((Vector2)(to - now)) * (1080f / Screen.height) * .5f, 60); near_ = (to - now).magnitude < 16; press = !stop && (near_ || botAt > 0 && (to - now).magnitude < 30);
    }
}
