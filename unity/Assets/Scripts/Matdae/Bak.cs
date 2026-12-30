using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 박 터뜨리기. 청군 다섯이랑 백군 다섯이 저마다 제 박에 콩주머니를 던짐. 먼저 터뜨리면 이김. 박은 가로대에 줄로 매단 그네라 좌우로 흔들림
// 손짓은 하나, 위로 휙. 마우스가 곧 던지는 팔이라 천천히 올리면 들어 보이기만 하고, 빠르게 지나가면 그 순간 손에서 나감. 세기로 거리를 맞추는 건 없음
// 박이 멀어질 때 맞으면 밀려서 더 크게 흔들리고, 이쪽으로 올 때 맞으면 정면으로 부딪혀 벌어짐. 벌어지는 크기는 그때 박 빠르기만큼이고, 세게 칠수록 흔들림이 죽음. 때를 놓쳐 치면 빠르기랑 상관없이 죽음
// 한 번 더 밀까, 지금 칠까를 고르는 놀이. 애들 넷이 나를 따라 던져서 때가 맞으면 다섯 개가 퍼버벅 맞고, 틀리면 다 같이 헛던짐
// 박이 작게 흔들리는데 내가 들고만 있으면 친구 하나가 멀어질 때 던져서 키워 줌. 그래서 카드 말대로 돌아올 때만 쳐도 이김(작게 열몇 번). 직접 더 밀어서 치면 크게 서너 번이라 더 빨리 이김
// 얼마나 남았나는 벌어진 틈이랑 삐져나온 색종이, 갈라진 금으로만 보임. 몸은 NolMom, 손짓 기준은 docs/손짓.md
public class Bak : Undong
{
    public static float hard = .18f; protected override int Goal => 1;
    protected override string[] Hello => new[] { "우리가 먼저 터뜨린다.", "진 팀이 콩주머니 다 줍기." }; protected override string[] Again => new[] { "또 해. 이번엔 우리가 이겨.", "너네 박이 더 얇은 거 아냐? 바꿔서 해." };
    // 시험 때만 만지는 것. gojeong이면 hard가 안 바뀜, mak 1이면 마구 흔드는 손, 2면 가만있는 손, 3이면 천천히 올렸다 내리기만 하는 손, 4면 카드 말만 듣고 돌아올 때만 던지는 손, 6이면 am초 안에서 아무 때나 던지는 손, bang은 덕배가 우리 박에 던지는 횟수(-1이면 알아서), dam은 처음부터 벌어져 있기, bit는 크게 흔들릴 때 시험 손이 이만큼 틀림, 나머지는 카메라(c는 판, s는 지혜가 해 보일 때)랑 지혜가 나와서 던지는 자리
    public static bool gojeong; public static int mak, bang = -1; public static float am = .6f, cx = -.10f, cy = .90f, cz = -.55f, cp = 16.8f, cf = 53.4f, dam, bit, sp = 14, sf = 49.5f, ax = -.36f, az = 1.62f;
    const float Keu = .65f, Ban = .52f * Keu, Ki = .60f * Keu, W0 = 3.2f, Nara = .26f, Julgi = .45f, Most = 2.9f, Dat = .44f, Mil = .56f, Mil2 = .10f, Mil3 = 1.06f, Jal_ = .75f, Jun = .24f;      // 박 크기(배, 옆 반, 위아래 반), 흔들리는 빠르기(한 번 오가는 데 2초쯤), 콩주머니 나는 시간, 줍는 시간, 제일 빠른 박, 가운데서 이만큼 벗어나면 안 닿음, 내가 미는 만큼, 뒤따라 미는 만큼, 친구가 혼자 밀어 주는 만큼, 제일 빠를 때의 이만큼이면 때가 맞은 것, 친구가 팔을 젖히는 시간
    const float Hwi_ = 1.7f, Pal_ = .22f;      // 1초에 화면 높이의 이만큼이면 휙, 마우스가 이만큼 가면 팔이 다 올라감
    static readonly Vector3 G = new Vector3(0, -9.8f, 0);

    static AudioClip Kong => Sfx.New("콩주머니 툭", .22f, (t, r) => ((float)r.NextDouble() - .5f) * (.9f * Mathf.Exp(-t * 34) + .35f * Mathf.Exp(-t * 14)) * (.6f + .4f * Mathf.Sin(t * 900)) + Mathf.Sin(6.2832f * 105 * t) * .30f * Mathf.Exp(-t * 30));
    static AudioClip Gourd => Sfx.New("박 퍽", .4f, (t, r) => Mathf.Sin(6.2832f * (150 * t - 90 * t * t)) * .7f * Mathf.Exp(-t * 15) + ((float)r.NextDouble() - .5f) * .7f * Mathf.Exp(-t * 40));
    static AudioClip Split => Sfx.New("박 쩍", 1.1f, (t, r) => ((float)r.NextDouble() - .5f) * (1.3f * Mathf.Exp(-t * 18) + .55f * Mathf.Exp(-t * 3.4f) * (.4f + .6f * Mathf.PerlinNoise(t * 60, 2))) + Mathf.Sin(6.2832f * (90 * t - 24 * t * t)) * .5f * Mathf.Exp(-t * 6));

    // 박 하나. 반쪽 0이 화면 오른쪽. th는 흔들린 각도(+가 던지는 애들한테서 멀어지는 쪽), om은 그 빠르기, d는 터질 때까지 온 만큼(1이면 터짐). s는 멀어지는 쪽이 화면 오른쪽이면 1
    class Bak_
    {
        public int w, mu = -1; public float s, L, th, om, jug, jugK, d, open = 1, openV, ddak, drop; public bool kka, teo; public Vector3 piv; public Transform geune, root, sok, jong, cheon; public readonly Transform[] half = new Transform[2]; public readonly List<(Transform t, float at)> geum = new List<(Transform, float)>(); public readonly List<Transform> kkeun = new List<Transform>(); public Chul lag, sq, yaw;
        public Vector3 Gau => piv + new Vector3(s * L * Mathf.Sin(th), -L * Mathf.Cos(th), 0); public float Keun => Mathf.Sqrt(om * om + 2 * W0 * W0 * (1 - Mathf.Cos(th)));      // Keun은 지금 흔들림이면 한가운데를 지날 때 얼마나 빠른가
    }
    // 애 하나. chin은 내가 안 던져도 혼자 박을 밀어 주러 던지는 중. dan 0 콩주머니 들고 기다림, 1 던지는 중(t가 0일 때 손에서 나감), 2 줍는 중. dw는 대장을 따라 던지는 데 걸리는 시간, u는 팔이 간 만큼(0 허리 옆, .55 귀 뒤, 1 놓는 데, 1.7 반대쪽 무릎)
    class Eun
    {
        public Kid k; public NolMom m; public int i, w, jit, dan, mu, giMu; public Bak_ o, to; public Vector2 at; public Vector3 nun; public float yaw, dw, t, rel, ap, heul, no = 9, noTo, pyo, u, u0, y, nara, hop, dol, dolV, gi, next, goal, err, heot, aya; public bool plan, ddan, mae, chin; public Kongju bag; public Chul bu, hx, kkung, nul; public Transform son, f1, f2;
    }
    // 콩주머니. st 0 바닥, 1 손, 2 날아감, 3 떨어짐, 4 누구 머리로
    class Kongju { public Transform t; public int w, st, mu; public Vector3 p, v, sp; public float T; public Eun by, who; public Bak_ o; public bool mat, chin; }
    readonly Bak_[] bak = new Bak_[2]; readonly List<Eun> all = new List<Eun>(); readonly List<Kongju> kong = new List<Kongju>(); Eun Na, Dae, bo; float boT, boM, clock, sayIn, bangIn, bangT, tongIn, gman, chT, amT; bool live, yeon, jal, jageun; readonly int[] heotMu = new int[2]; readonly float[] heotS = new float[2]; int iga = -1, muN, bangN, jnChin, nDeon, nMil, nKka, nHeot, nChin, nBang; Sibeom card; readonly Queue<(float dt, Vector2 d)> hw = new Queue<(float, Vector2)>(); Vector3 cl;

    // 서는 자리. 화면 앞 왼쪽이 나, 그 뒤로 우리 편 넷. 오른쪽 안쪽이 백군이고 백군 박은 그 오른쪽. 던지는 버릇(jit) 0 어깨 위로, 1 두 손으로, 2 밑에서 위로, 3 폴짝
    static readonly (int id, float x, float z, int jit, float dw)[] Seon = { (0, -.92f, 1.45f, 0, 0), (3, -.55f, 2.45f, 2, .09f), (2, -1.90f, 2.55f, 0, .16f), (6, -.15f, 3.15f, 3, .23f), (7, -1.20f, 3.10f, 0, .30f), (1, 1.02f, 3.45f, 0, 0), (4, 1.75f, 4.20f, 2, .10f), (8, .98f, 4.90f, 0, .17f), (9, 2.62f, 4.90f, 3, .24f), (5, 1.78f, 5.40f, 1, .32f) };

    protected override IEnumerator Rounds()
    {
        yield return Charigi(); if (Sibeom.Cheoeum("박")) yield return Yeonseup();
        phase = "준비"; hud.Tag("박 터뜨리기", "먼저 터지면 이김"); Sam("콩주머니 밟지 말고!"); for (float t = 0; t < 1.2f; t += Time.deltaTime) { Hana(Time.deltaTime, false); yield return null; }
        for (float t = 0, w = R(.3f, .8f); t < w; t += Time.deltaTime) { Hana(Time.deltaTime, false); yield return null; }
        phase = "던지기"; live = true; gman = 0; nDeon = nMil = nKka = nHeot = nChin = nBang = jnChin = 0; jageun = false; chT = 1.2f; bangT = -9; bak[0].d = bak[1].d = dam; Sam("시작!"); Play(Whistle, .5f); hud.Tag(); gwan.Up(0, .6f, 1.4f); gwan.Up(1, .6f, 1.4f); bangN = bang >= 0 ? bang : story ? 1 : hard > .75f ? 2 : hard > .4f ? 1 : 0; bangIn = R(5.5f, 7.5f); Dae.next = R(.5f, .9f);
        while (iga < 0 && clock < 90) { float dt = Time.deltaTime; clock += dt; Hana(dt, true); yield return null; }
        yield return Kkeut();
    }

    // ── 차리기 ──
    IEnumerator Charigi()
    {
        phase = "모임"; score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); hud.Tag(); talk.Hint(); Fresh_(); all.Clear(); kong.Clear(); haen.Clear(); hw.Clear(); clock = 0; live = yeon = jal = false; bo = null; iga = -1; sayIn = 1.2f; nDeon = nMil = nKka = nHeot = 0; tongIn = 2; gman = 0; Buri.quiet = true; Eye(false); son.Hide(); left.Hide(); float y0 = stage.eulerAngles.y;
        bak[0] = Bak__(0, new Vector3(.12f, 2.47f, 1.25f), 1, new Vector3(.62f, 0, 3.35f)); bak[1] = Bak__(1, new Vector3(2.20f, 2.58f, 3.20f), 1, new Vector3(3.15f, 0, 5.0f));
        for (int i = 0; i < Seon.Length; i++)
        {
            var s = Seon[i]; var k = kid[s.id]; var e = new Eun { k = k, i = i, w = i < 5 ? 0 : 1, jit = s.jit, dw = s.dw, at = new Vector2(s.x, s.z) }; e.o = e.to = bak[e.w]; e.yaw = Bom(e, e.at); var d = new Vector2(Mathf.Sin(e.yaw * Mathf.Deg2Rad), Mathf.Cos(e.yaw * Mathf.Deg2Rad)); all.Add(e); e.nun = new Vector3(0, -.25f, i == 0 ? -.34f : i > 4 ? -.60f : 0);
            k.set = true; k.m.Stand(e.at, Mathf.Atan2(d.y, d.x)); e.m = NolMom.On(k.f); e.m.Put(W(new Vector3(s.x, k.y, s.z)), y0 + e.yaw); if (k.id == 0) Na = e; if (k.id == 1) Dae = e; foreach (var t in k.f.GetComponentsInChildren<Transform>()) if (t.name == "HandL") e.son = t; else if (t.name == "FinAL") e.f1 = t; else if (t.name == "FinBL") e.f2 = t;      // 뼈 이름은 왼쪽 오른쪽이 거꾸로
        }
        yield return null; yield return null; foreach (var e in all) { var q = e; e.m.Jja((n, dt) => Mom_(q, n, dt)); }
        for (int w = 0; w < 2; w++) for (int j = 0; j < 14; j++) { var b = new Kongju { w = w, t = Prop(w == 0 ? "kongA" : "kongB", Vector3.zero, R(0, 360)) }; b.t.localScale = Vector3.one * 1.45f; kong.Add(b); if (j < 5) { var e = all[w * 5 + j]; e.bag = b; b.st = 1; b.by = e; } else { var c = all[w * 5 + j % 5]; b.p = new Vector3(c.at.x + R(-.6f, .6f), .02f, c.at.y + R(-.6f, .6f)); b.t.localPosition = b.p; } }
        var late = Keep_(new GameObject("박 손")).AddComponent<Late>(); late.go = Jwigi; SamAt(new Vector2(.45f, 6.9f), new Vector2(.05f, -1)); sam.lookW = 1; Hana(.016f, false); Shot(0, true);
    }
    // 거기 서서 박을 볼 때 몸이 보는 쪽. 얼굴이 보이게 화면 쪽으로 조금 돌림
    static float Bom(Eun e, Vector2 at) { var d = (new Vector2(e.o.piv.x, e.o.piv.z) - at).normalized + new Vector2(0, -.40f); return Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; }
    // 박이랑 장대. 가로대는 뒤로 뻗어서 얼굴을 안 가림
    Bak_ Bak__(int w, Vector3 piv, float s, Vector3 jang)
    {
        var o = new Bak_ { w = w, piv = piv, s = s, L = .71f }; string A = w == 0 ? "bakA" : "bakB"; float top = piv.y + .06f; Transform Rod(string n, Vector3 a, Vector3 b, float r) { var t = Put(n, Stuff.One.Rod, whiteMat, (a + b) * .5f); t.localRotation = Quaternion.FromToRotation(Vector3.up, b - a); t.localScale = new Vector3(r, (b - a).magnitude * .5f, r); set_.Add(t.gameObject); return t; }
        Rod("장대", jang, new Vector3(jang.x, top + .05f, jang.z), .075f); Rod("가로대", new Vector3(jang.x, top, jang.z), new Vector3(piv.x, top, piv.z) + (new Vector3(piv.x, 0, piv.z) - new Vector3(jang.x, 0, jang.z)).normalized * .08f, .045f);
        o.geune = Put("박 그네", null, null, piv); set_.Add(o.geune.gameObject); float jul = o.L - Ki; var j = Put("줄", Stuff.One.Rod, whiteMat, new Vector3(0, -jul * .5f + .03f, 0), o.geune); j.localScale = new Vector3(.014f, jul * .5f + .03f, .014f); o.root = Put("박", null, null, new Vector3(0, -jul, 0), o.geune); o.root.localScale = Vector3.one * Keu; for (int i = 0; i < 2; i++) o.half[i] = Part(A + i, Vector3.zero, null, o.root);
        // 갈라진 금. 두 쪽에 넷씩, 벌어질수록 하나씩 늘어남
        var meok = Stuff.One.Plain(w == 0 ? new Color32(16, 24, 52, 255) : new Color32(78, 54, 34, 255), .1f); for (int i = 0; i < 4; i++) for (int h = 0; h < 2; h++) { var g = Put("금", Geum(h, i, w), meok, Vector3.zero, o.half[h]); g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.gameObject.SetActive(false); o.geum.Add((g, .05f + .20f * i + .09f * h)); }
        // 속에 꽉 찬 색종이. 틈으로 보임. 밑으로는 띠가 삐져나옴
        o.sok = Put("박 속", null, null, Vector3.zero, o.root); var kong_ = Put("속", Stuff.One.Ball, Stuff.One.Plain(new Color32(58, 40, 44, 255), .1f), new Vector3(0, -.60f, 0), o.sok); kong_.localScale = new Vector3(.84f, 1.00f, .84f); var jg = Put("색종이", Sok, null, new Vector3(0, -.60f, 0), o.sok); o.jong = jg; jg.GetComponent<Renderer>().sharedMaterials = Saek.Select(c => Stuff.One.Plain(c, .2f)).ToArray();
        for (int i = 0; i < 7; i++) { var q = Put("띠", Jong, Stuff.One.Plain(Saek[(i * 2 + 1) % Saek.Length], .2f), new Vector3(R(-.02f, .02f), -1.12f, Mathf.Lerp(-.26f, .10f, i / 6f)), o.root); q.gameObject.SetActive(false); o.kkeun.Add(q); }
        return o;
    }
    static readonly Color32[] Saek = { new Color32(232, 66, 58, 255), new Color32(252, 206, 52, 255), new Color32(64, 134, 232, 255), new Color32(70, 180, 96, 255), new Color32(250, 146, 178, 255), new Color32(250, 246, 234, 255) };
    // 앞뒤가 다 보이는 종이 한 장. 위쪽 가운데가 원점
    static Mesh jong; static Mesh Jong { get { if (jong) return jong; var v = new List<Vector3>(); var n = new List<Vector3>(); foreach (int s in new[] { -1, 1 }) { v.AddRange(new[] { new Vector3(-.5f, -1, 0), new Vector3(.5f, -1, 0), new Vector3(-.5f, 0, 0), new Vector3(.5f, 0, 0) }); for (int i = 0; i < 4; i++) n.Add(new Vector3(0, 0, s)); } jong = new Mesh { name = "색종이" }; jong.SetVertices(v); jong.SetNormals(n); jong.triangles = new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6 }; jong.RecalculateBounds(); return jong; } }
    // 속에 든 색종이 한 뭉치. 색마다 한 겹
    static Mesh sok; static Mesh Sok { get { if (sok) return sok; var r = new System.Random(7); float N(float a, float b) => a + (b - a) * (float)r.NextDouble(); var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>[Saek.Length]; for (int i = 0; i < t.Length; i++) t[i] = new List<int>(); for (int i = 0; i < 300; i++) { float f = N(.25f, 3.1f), x = N(-.30f, .30f), rr = .475f * Mathf.Sin(f), z = Mathf.Sqrt(Mathf.Max(0, rr * rr - x * x)) * (i % 4 == 0 ? 1 : -1); if (rr < Mathf.Abs(x)) continue; var p = new Vector3(x, .555f * Mathf.Cos(f), z); var up = new Vector3(p.x / .23f, p.y / .31f, p.z / .23f).normalized; var q = Quaternion.LookRotation(up, Random_(r)) * Quaternion.Euler(N(-38, 38), N(-38, 38), 0); float w = N(.040f, .062f), h = N(.050f, .085f); foreach (int s in new[] { 1, -1 }) { int k = v.Count; v.Add(p + q * new Vector3(-w, -h, 0)); v.Add(p + q * new Vector3(w, -h, 0)); v.Add(p + q * new Vector3(-w, h, 0)); v.Add(p + q * new Vector3(w, h, 0)); for (int j = 0; j < 4; j++) n.Add(q * Vector3.forward * s); t[i % t.Length].AddRange(s > 0 ? new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2 } : new[] { k, k + 2, k + 1, k + 1, k + 2, k + 3 }); } } sok = new Mesh { name = "박 속 색종이" }; sok.SetVertices(v); sok.SetNormals(n); sok.subMeshCount = t.Length; for (int i = 0; i < t.Length; i++) sok.SetTriangles(t[i], i); sok.RecalculateBounds(); return sok; } }
    static Vector3 Random_(System.Random r) => new Vector3((float)r.NextDouble() - .5f, (float)r.NextDouble() - .5f, (float)r.NextDouble() - .5f).normalized;
    // 박 겉면을 따라가는 금(크기는 blender/un.py). h는 어느 쪽, i가 클수록 아래
    static Mesh Geum(int h, int i, int w)
    {
        var r = new System.Random(i * 31 + h * 7 + w * 101 + 3); float N() => (float)r.NextDouble(); int sd = h == 0 ? 1 : -1, n = 9; float f = (58 + 27 * i + 16 * N()) * Mathf.Deg2Rad, a = .02f, da = (.62f + .55f * N()) / n; Vector3 D(float f_, float a_) => new Vector3(sd * Mathf.Sin(f_) * Mathf.Sin(a_), Mathf.Cos(f_), -Mathf.Sin(f_) * Mathf.Cos(a_)); Vector3 P(Vector3 d) => new Vector3(d.x * .527f, -.60f + d.y * .607f, d.z * .527f);
        var p = new List<Vector3>(); var nn = new List<Vector3>(); for (int j = 0; j <= n; j++) { var d = D(f, a); p.Add(P(d)); nn.Add(d); f += (N() - .5f) * .34f; a += da * (.6f + .8f * N()); } var v = new List<Vector3>(); var no = new List<Vector3>(); var t = new List<int>();
        for (int j = 0; j <= n; j++) { var q = (p[Mathf.Min(n, j + 1)] - p[Mathf.Max(0, j - 1)]).normalized; var side = Vector3.Cross(q, nn[j]).normalized * (.024f * (1 - j / (float)n) * (.65f + .7f * N()) + .0025f); v.Add(p[j] - side); v.Add(p[j] + side); no.Add(nn[j]); no.Add(nn[j]); if (j > 0) { int k = j * 2; t.AddRange(new[] { k - 2, k - 1, k, k - 1, k + 1, k, k, k - 1, k - 2, k, k + 1, k - 1 }); } }
        var m = new Mesh { name = "금" }; m.SetVertices(v); m.SetNormals(no); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
    }
    protected override void Wipe() { if (card) card.Chiwo(); foreach (var e in all) { if (e.m) e.m.Off(); e.k.set = false; } all.Clear(); kong.Clear(); bo = null; bak[0] = bak[1] = null; Buri.quiet = false; cam.keep.Clear(); hud.bigX = 0; pace = 1; neurim = 0; base.Wipe(); }

    // ── 연습 ── 우리 박이 혼자 살살 흔들리고, 이쪽으로 올 때 한 번 맞히면 시작. 못 맞혀도 16초 뒤엔 시작하고 카드만 남음. 이야기에서는 지혜가 먼저 한 번 해 보임
    IEnumerator Yeonseup()
    {
        phase = "연습"; yeon = true; jal = false; bak[0].th = .45f; card = Sibeom.Pyeo(hud, "박", "박이 이쪽으로 올 때", "위로 휙", Kadeu, 2, true); if (story) yield return Boyeo(all[1]); for (float t = 0; !jal && t < 16; t += Time.deltaTime) { Hana(Time.deltaTime, true); yield return null; }
        if (jal) card.Jal(); for (float t = 0; t < 1.1f; t += Time.deltaTime) { Hana(Time.deltaTime, true); yield return null; } yeon = false;
    }
    // 내 옆으로 나와서, 박이 갔다가 돌아오는 때에 맞춰 던짐. 카드 속 마우스는 그 애 팔이랑 같이 올라감. 쩍 하면 폴짝 뛰고 뒤로 물러남. 다 해서 3초쯤
    IEnumerator Boyeo(Eun e)
    {
        const float rel = .40f; bo = e; boT = 0; boM = -1; e.ap = 1; Shot(0, true); card.Nugu(e.k.name + " 먼저"); int mu = -9; bool said = false; while (boT < 7 && boM < .56f)
        {
            float dt = Time.deltaTime; boT += dt; if (!said && boT > .22f) { said = true; Mal(e, true, "올 때 던져, 올 때!"); } if (mu < 0 && boT > 1.1f && e.dan == 0 && Ttae(bak[0], false) <= rel + Nara) Deonjim(e, rel, mu = ++muN, bak[0], Nara);
            card.Mat(Mathf.Min(1, e.u)); Hana(dt, false); if (boM >= 0) boM += dt; else if (mu > 0 && bak[0].mu == mu) boM = 0; yield return null;
        }
        bo = null; card.Nugu("내 차례", true);
    }

    // 카드 속 마우스. 진짜 박에 맞춰서 휙 올라감. 펴는 동안에는 화살표를 그리려고 길만 물어봄. 해 보일 때는 u가 그 애 팔이 올라간 만큼
    Vector3 Kadeu(float u)
    {
        if (!card) return new Vector3(0, u < .2f ? -46 : u < .32f ? Mathf.Lerp(-46, 50, S((u - .2f) / .12f)) : u < .45f ? 50 : Mathf.Lerp(50, -46, (u - .45f) / .55f), 0); if (bak[0] == null) return Vector3.zero; if (bo != null) return new Vector3(0, Mathf.Lerp(-46, 50, u), 0); float T = Ttae(bak[0], false), lead = Nara + .10f; return new Vector3(0, T < lead ? Mathf.Lerp(-46, 50, S((lead - T) / .13f)) : Mathf.Lerp(-46, 50, S((T - 1.15f) / .7f)), 0);
    }

    // ── 한 장 ──
    void Hana(float dt, bool go)
    {
        bool hwi = Hwi(out float gan); if (dt <= 0) return; sayIn -= dt; Neurim(dt); Na.y = Mathf.Clamp(Na.y + gan, -.02f, Pal_ * 1.06f); foreach (var o in bak) Heundeul_(o, dt); if (go) { Naega(hwi); if (live) { Chingu(dt); Daeban(dt); } } foreach (var e in all) Umjik(e, dt); foreach (var b in kong) Nalgi(b, dt); foreach (var o in bak) Geuri(o, dt); sam.look = W(bak[clock % 9 < 5 ? 0 : 1].Gau); Shot(dt);
    }
    // 위로 휙. 방금 .055초 동안 위로 간 빠르기로 봄. 박이 오른쪽 위에 있으니 그쪽으로 비스듬한 것도 받아 줌
    bool Hwi(out float gan)
    {
        var d = Sonnol.Gan; gan = d.y; hw.Enqueue((Real.Dt, d)); float w = 0; var s = Vector2.zero; foreach (var q in hw) w += q.dt; while (hw.Count > 1 && w - hw.Peek().dt > .040f) w -= hw.Dequeue().dt; foreach (var q in hw) s += q.d; return s.y > .045f && s.y / Mathf.Max(w, .028f) > Hwi_ && s.x > -s.y && s.x < s.y * 3;
    }
    void Naega(bool hwi)
    {
        if (iga >= 0) return; gman += Time.deltaTime; if (gman > 5 && live) { gman = 0; Mal(all[2], false, "야, 뭐 해. 던져!"); } if (Na.dan == 0 && (hwi || Na.mae)) { Na.mae = false; hw.Clear(); Deonjim(Na, .034f, ++muN, Na.o, Nara); Ttara(Na); nDeon++; gman = 0; } else if (hwi && Na.dan == 2 && Na.t > Julgi - .14f) Na.mae = true;
    }
    void Deonjim(Eun e, float rel, int mu, Bak_ to, float nara) { e.chin = false; e.dan = 1; e.rel = rel; e.t = -rel; e.u0 = Mathf.Min(e.u, .9f); e.mu = mu; e.to = to; e.nara = nara; e.m.Pyo("him", rel + .24f); }
    // 대장이 던지면 같은 편도 바로 따라 던짐. 줍고 있는 애는 제때 다 주워야 끼고, 못 하면 못 던짐. 그래서 마구 던지면 힘이 없음. 막 밀어 주려던 친구도 내가 던지면 따라 던지는 걸로 바뀜
    void Ttara(Eun d) { if (d == Na) foreach (var e in all) if (e.chin && e.dan == 1 && e.t < 0) { e.chin = false; e.mu = d.mu; if (e.t < -.20f) { e.rel *= -.20f / e.t; e.t = -.20f; } } foreach (var e in all) if (e.w == d.w && e != d) { float rel = d.rel + e.dw * R(.85f, 1.15f); if (e.dan == 0) Deonjim(e, rel, d.mu, d.o, Nara + R(-.02f, .03f)); else if (e.dan == 2 && Julgi - e.t < rel - .04f) { e.gi = rel; e.giMu = d.mu; } } }

    // 친구가 밀어 줌. 박이 작게 흔들리고 내가 콩주머니를 들고만 있으면, 박이 멀어지면서 지나갈 때 하나가 던짐. 내가 작게 치고 난 다음엔 현우가 먼저. 때를 놓치거나 헛던지면 다들 나를 보느라 한동안 안 던짐
    static readonly int[] HyeonF = { 2, 1, 4, 3 }, JiF = { 1, 2, 4, 3 }; const string Deo = "더 밀고 치자.";
    void Chingu(float dt)
    {
        chT -= dt; var o = bak[0]; float big = o.Keun; if (iga >= 0 || chT > 0 || big > 1 || Na.dan != 0 || Na.t < .13f || big > .12f && Ttae(o, true) > Jun + Nara - .08f) return; bool mal = jageun && !haen.Contains(Deo); Eun c = null; foreach (int i in jnChin == 2 && !mal ? JiF : HyeonF) if (all[i].dan == 0 && all[i].bag != null) { c = all[i]; break; } if (c == null) return;
        Deonjim(c, Jun, ++muN, o, Nara); c.chin = true; jnChin = c.i; nChin++; chT = 1.2f; if (mal && c.i == 2) { if (sayIn < 2.4f) sayIn = 0; Mal(c, false, Deo); }
    }

    void Umjik(Eun e, float dt)
    {
        e.t += dt; e.aya -= dt; e.pyo -= dt; if (e.dan == 0 && e.pyo < 0 && e.aya < 0 && !e.ddan && e.o.Keun > 1.9f && !e.o.teo && e.i % 5 < 3) { e.m.Pyo("jip", .7f); e.pyo = .65f; } if (e.dan == 0)
        {
            if (e == Na) e.u = Mathf.Clamp01(e.y / Pal_); else { var d = e.w == 0 ? Na : Dae; float to = e == Dae ? .10f + .30f * Mathf.Max(0, Mathf.Sin(Time.time * 2.1f)) * .4f : .06f + .86f * (d.dan == 0 && bo == null ? d.u : 0); e.u = Mathf.Lerp(e.u, to, 1 - Mathf.Exp(-dt / (.05f + e.dw * .5f))); }
        }
        else if (e.dan == 1)
        {
            if (e.t < 0) { float x = 1 + e.t / e.rel; e.u = e.rel < .06f ? Mathf.Lerp(e.u0, 1, x) : x < .6f ? Mathf.Lerp(e.u0, .50f, S(x / .6f)) : Mathf.Lerp(.50f, 1, (x - .6f) / .4f); } else { if (e.bag != null) Nwa(e); e.u = (1 + .70f * (1 - (1 - Mathf.Clamp01(e.t / .15f)) * (1 - Mathf.Clamp01(e.t / .15f)))) * (e.ap > 0 ? S((e.ap - .45f) / .5f) : 1); }
            float a = Mathf.Clamp01((e.t + .07f) / .32f); e.hop = (e.jit == 3 ? .17f : e == Na ? .035f : .02f) * 4 * a * (1 - a); if (e == bo && boM > .05f) { a = Mathf.Clamp01((boM - .05f) / .36f); e.hop = .13f * 4 * a * (1 - a); } if (e.ap <= 0 && e.t > .16f && (a >= 1 || e.jit != 3)) { e.dan = 2; e.t = 0; e.u0 = e.u; }
        }
        else { e.hop = Mathf.MoveTowards(e.hop, 0, dt * 1.6f); e.u = Mathf.Lerp(e.u0, 0, S((e.t - .06f) / .17f)); if (e == Na) e.y = 0; if (e.t > .19f && e.bag == null) Jup(e); if (e.bag == null) e.t = Mathf.Min(e.t, Julgi - .02f); e.gi -= dt; if (e.t >= Julgi) { e.dan = 0; e.t = 0; e.u = 0; if (e.gi > 0 && e.bag != null) Deonjim(e, e.gi, e.giMu, e.o, Nara + R(-.02f, .03f)); e.gi = 0; } }
        // 앞에 나와서 해 보인 애가 제자리로 물러남. 다 가면 콩주머니를 주움
        if (e.ap > 0) { if (e != bo && (e.ap -= dt / .72f) <= 0) { e.ap = 0; e.dan = 2; e.t = 0; e.u0 = e.u; } float r = S(e.ap); var ap = new Vector2(ax, az); var p = Vector2.Lerp(e.at, ap, r); e.m.transform.SetPositionAndRotation(W(new Vector3(p.x, e.k.y, p.y)), Quaternion.Euler(0, stage.eulerAngles.y + Mathf.LerpAngle(e.yaw, Bom(e, ap), r), 0)); }
        // 덕배가 우리 박을 노릴 때는 몸을 돌림
        e.dolV = Mathf.MoveTowards(e.dol, e.ddan ? 1 : 0, dt * 3.6f) - e.dol; e.dol += e.dolV; if (e.dol > 0 || e.dolV != 0) { var d = new Vector2(bak[0].piv.x, bak[0].piv.z) - e.at; e.m.transform.rotation = Quaternion.Euler(0, stage.eulerAngles.y + Mathf.LerpAngle(e.yaw, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, S(e.dol)), 0); } e.heul -= dt; float no0 = e.no; e.no += dt; bool no = e.no > 0 && e.no < e.noTo; if (no && no0 <= 0) { e.m.Pyo("meong", e.noTo); e.pyo = e.noTo; } bool si = bo != null ? bo.dan == 0 && e.w == 0 && (e != bo || boT < 1.15f) : e.ap > 0; e.m.t.bogi = si && bo != null && e != bo ? bo.m.Head : no || si ? Na.m.Head : W((e.ddan || e.heul > 0 ? bak[0] : e.o).Gau + e.nun);      // 박보다 조금 앞을 봄. 그래야 얼굴이 보임
    }
    // 이번 걸로 터지겠다 싶으면 날아가는 동안만 느리게 감
    float neurim; void Neurim(float dt) { neurim = iga >= 0 ? 0 : neurim - dt; pace = Mathf.MoveTowards(pace, neurim > 0 ? .34f : 1, Real.Dt * (neurim > 0 ? 9 : 5)); }
    static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }

    // ── 콩주머니 ──
    void Jup(Eun e) { Kongju best = null; float q = 9; foreach (var b in kong) { if (b.w != e.w || b.st != 0 && !(b.st == 3 && b.p.y < .3f)) continue; float d = (new Vector2(b.p.x, b.p.z) - e.at).magnitude; if (d < q) { q = d; best = b; } } if (best == null) return; e.bag = best; best.st = 1; best.by = e; if (e == Na) Snd("sabak", .10f, 1.5f); }
    // 손에 쥔 것. 뼈가 다 놓인 다음에 손바닥에 붙임
    void Jwigi() { foreach (var e in all) { if (e.bag == null || !e.son) continue; var z = (e.f1.position - e.son.position).normalized; var n = Vector3.ProjectOnPlane(e.f2.position - e.f1.position, z).normalized; float k = e.k.scale; e.bag.t.SetPositionAndRotation(e.son.position + z * .058f * k + n * .040f * k, Quaternion.LookRotation(z, -n)); } }
    void Nwa(Eun e)
    {
        var b = e.bag; e.bag = null; b.st = 2; b.by = e; b.chin = e.chin; b.mu = e.mu; b.o = e.to; b.T = e.nara; b.p = b.t.localPosition; b.sp = Random.insideUnitSphere * 700; float th = b.o.th, om = b.o.om; Ap(ref th, ref om, Jul_(b.o), b.T); float x = b.o.L * Mathf.Sin(th); b.mat = e.ddan || Mathf.Abs(x) < Dat; bool dae = e == Na || e == Dae; if (dae && !b.mat) { heotMu[e.w] = e.mu; heotS[e.w] = Mathf.Sign(x); } else if (!dae && heotMu[e.w] == e.mu) b.mat = false; if (b.mat && !e.ddan && !yeon && (e == Na || e == Dae) && om < -.30f && b.o.d + Beol(b.o, om) * .85f >= 1) neurim = b.T + .22f; if (e == Na || e == Dae || e == bo || e.chin) Snd("hwik", e == Dae && !e.ddan ? .10f : .34f, R(1.05f, 1.2f)); if (b.mat) return;
        // 한가운데로 던졌는데 박은 저 끝에 가 있음. 대장이 헛던지면 따라 던진 애들도 다 헛던짐. 내 것은 가끔 백군 머리로 감
        if (e == Na && !yeon && R(0, 1) < .6f) { b.st = 4; b.who = all[5 + Random.Range(0, 3)]; b.T = .62f; b.v = (L(b.who.m.Head) + Vector3.up * .2f - b.p - .5f * b.T * b.T * G) / b.T; } else { var to = b.o.piv + new Vector3(-b.o.s * heotS[e.w] * R(.02f, .26f), -b.o.L + R(-.26f, 0), Ban + R(.05f, .25f)); b.v = (to - b.p - .5f * b.T * b.T * G) / b.T; } if (e == Na) { nHeot++; chT = Mathf.Max(chT, 2.5f); if (!yeon) Heot(); }
    }
    public static float bk = .34f, bp = 2.8f, mt = 22, mk = .12f; float Beol(Bak_ o, float q) => bk * Mathf.Pow(Mathf.Abs(q) / 2.4f, bp) * (o.w == 0 ? 1 : 1 + Mathf.Max(0, clock - mt) * mk);      // 박 빠르기만큼 벌어짐. 작게 여러 번보다 크게 한 번이 나음. 백군 박은 22초부터 점점 물러져서, 구경만 해도 판이 안 늘어짐
    static float Jul_(Bak_ o) => o.jug > 0 ? o.jugK : .10f;
    void Nalgi(Kongju b, float dt)
    {
        if (b.st < 2) return; if (b.st == 2 && b.mat)
        {
            float th = b.o.th, om = b.o.om; Ap(ref th, ref om, Jul_(b.o), Mathf.Max(0, b.T)); var c = b.o.piv + new Vector3(b.o.s * b.o.L * Mathf.Sin(th), -b.o.L * Mathf.Cos(th), 0); var d = b.by.w != b.o.w ? new Vector3(b.o.s * .88f, 0, -.48f) : (new Vector3(b.by.at.x, 1.15f, b.by.at.y) - c).normalized; float h = b.by.i * 1.7f; var to = c + new Vector3(d.x * Ban, (d.y + .16f * Mathf.Sin(h * 2.3f)) * Ki, (d.z + .22f * Mathf.Cos(h)) * Ban) * .96f; if (b.T <= dt) { b.p = to; Matda(b.o, b); } else { b.v = (to - b.p - .5f * b.T * b.T * G) / b.T; b.p += b.v * dt + .5f * dt * dt * G; b.v += G * dt; b.T -= dt; }
        }
        else
        {
            b.v += G * dt; b.p += b.v * dt; b.T -= dt; if (b.st == 4) { var to = b.who.m.Head + Vector3.up * .20f; to = L(to); if (b.T > .02f) b.v = (to - b.p - .5f * b.T * b.T * G) / b.T; else { Kkung(b.who); b.st = 3; b.v = new Vector3(R(-.7f, .7f), 1.5f, R(-.6f, .1f)); } }
            if (b.p.y < .025f) { b.p.y = .025f; if (b.v.y < -1.2f) { Sfx.Play(b.by.m.Ear, Kong, .10f, R(.8f, 1.1f)); b.v = new Vector3(b.v.x * .4f, -b.v.y * .18f, b.v.z * .4f); b.sp *= .3f; } else { b.st = 0; b.v = Vector3.zero; } }
        }
        b.t.localPosition = b.p; if (b.st != 0) b.t.localRotation = Quaternion.Euler(b.sp * dt) * b.t.localRotation; else b.t.localRotation = Quaternion.Euler(0, b.t.localEulerAngles.y, 0);
    }
    // 머리에 통
    void Kkung(Eun e) { e.kkung.v += 9; e.aya = .8f; e.m.Pyo("aya", .7f); Sfx.Play(e.m.Ear, "tok", .5f, .8f); Sfx.Play(e.m.Ear, Kong, .4f, 1.3f); if (e == Na) cam.Shake(.08f); Mal(e, true, "아야.", "아 누구야.", "아, 내 머리."); }

    // ── 박 ──
    static void Ap(ref float th, ref float om, float c, float T) { int n = Mathf.Clamp(Mathf.CeilToInt(T / .005f), 1, 300); float h = T / n; for (int i = 0; i < n; i++) { om += (-W0 * W0 * Mathf.Sin(th) - c * om) * h; th += om * h; } }
    void Heundeul_(Bak_ o, float dt)
    {
        if (o.teo) o.jug = 1; if (!live && !yeon) { o.jug = .1f; o.jugK = 3; } float om0 = o.om; Ap(ref o.th, ref o.om, Jul_(o), dt); if (!o.teo && om0 > 0 != o.om > 0 && o.Keun > 1.5f) Snd("creak", (o.w == 0 ? .07f : .025f) * o.Keun / Most, R(.85f, 1.05f)); if (o.jug > 0 && ((o.jug -= dt) <= 0 || !o.teo && live && o.Keun < .30f)) o.jug = 0; if (yeon && o.w == 0 && o.jug <= 0 && o.Keun < 1.75f) o.om += Mathf.Sign(o.om) * dt * (o.Keun < 1.1f ? 3 : 1.4f);      // 연습 때는 혼자 살살 흔들림
        if (o.w == 0 && !o.teo) { float v = Mathf.Abs(o.om) / Most; Hum(Whoosh, v * v * .30f, .75f + .55f * v); }
    }
    static AudioClip hung; static AudioClip Whoosh { get { if (hung) return hung; float a = 0, b = 0; return hung = Sfx.New("박 후웅", 3f, (t, r) => { a += ((float)r.NextDouble() - .5f - a) * .06f; b += (a - b) * .06f; return b * 11 * Mathf.Clamp01(t * 30) * Mathf.Clamp01((3 - t) * 30); }); } }
    void Matda(Bak_ o, Kongju b)
    {
        float v = o.om, big = o.Keun, ear_ = o.w == 0 ? 1 : .32f; bool na = b.by == Na, first = b.mu != o.mu, nam = b.by.w != o.w; var at = b.p; b.st = 3; b.T = 9; b.v = new Vector3(bo != null ? R(.05f, .25f) : (nam ? 1 : -1) * o.s * R(.5f, 1.3f), R(.2f, 1.1f), bo != null ? R(-.9f, -.5f) : R(-.9f, -.1f)); b.sp *= .6f; o.sq.v -= 1.1f; o.yaw.v += R(-70, 70); Play(Gourd, .30f * ear_, R(.95f, 1.2f)); Play(Kong, .45f * ear_, R(.9f, 1.15f)); if (o.teo) return;
        if (b.chin) { if (v > -.30f) { o.om = Mathf.Min(Mathf.Max(v, 0) + Mil3, Most); o.jug = 0; o.sq.v -= .9f; o.openV += 10; Play(Gourd, .35f, .80f); Thud(.03f); Rumble(.25f, .05f); cam.Shake(.08f); } return; }      // 친구가 밀어 준 것
        if (nam) { nBang++; bangT = clock; o.om *= .22f; o.jug = .4f; o.jugK = 8; o.mu = b.mu; o.kka = false; cam.Shake(.12f); Play(Gourd, .5f, .8f); return; }
        if (first)
        {
            if (na && big > .5f && Mathf.Abs(v) < big * Jal_ && clock > bangT + 1.2f) chT = Mathf.Max(chT, 2.2f); o.mu = b.mu; bool jak = big < (yeon ? .85f : .40f); o.kka = v < -.30f && !jak; if (o.kka)      // 살살 흔들릴 때는 언제 맞아도 그냥 밀림
            {
                // 정면으로 부딪힘. 작게 흔들릴 때 제대로 맞으면 다 안 죽고 조금은 이쪽으로 마저 옴
                float q = -v, k = Mathf.Clamp01((q - .5f) / 2.3f), nm = yeon || q < big * Jal_ ? .10f : Mathf.Lerp(.40f, .10f, (q - 1.4f) / .8f), yak = Mathf.Clamp01((q - .25f) / .75f); o.ddak = yeon ? 0 : Beol(o, q); o.d += o.ddak * .5f; if (nm > .15f) o.om = -q * nm; else { o.om = q * .10f; o.jug = .25f + .45f * Mathf.Clamp01(big - q); o.jugK = 7; } o.openV += (130 + 330 * k) * yak; Play(Split, (.18f + .62f * k) * yak * ear_, 1.35f - .35f * k); if (o.w == 0) { nKka++; Thud(.04f + .05f * k); Rumble(.4f + .5f * k, .09f); cam.Shake(.12f + .24f * k); cam.Punch(.25f + .35f * k); gwan.Up(0, .3f + .6f * k, 1.1f + k); if (q > .85f) { if (yeon) jal = bo == null; else if (card && !card.Kkeut) card.Jal(); } if (k > .45f && !Dae.ddan) { Dae.heul = Dae.pyo = .9f; Dae.m.Pyo(o.d > .6f ? "ul" : "eo", .9f); } }
                if (k > .1f) Confetti(o.Gau + new Vector3(0, -Ki * .9f, -.05f), (int)(4 + 14 * k), .7f); foreach (var e in all) if (e.w == o.w) { if (k > .35f) { e.k.a.Face(2); e.nul.v += .5f * k; } else e.k.a.Face(0); } if (!yeon) Kka_(o, q, big, k);
            }
            else { o.ddak = 0; o.om = Mathf.Min((jak ? Mathf.Max(v, 0) : v) + Mil, Most); o.openV += 26; if (o.w == 0) { nMil++; Thud(.022f); Rumble(.25f, .05f); cam.Shake(.05f); } }
        }
        else if (o.kka) { o.d += o.ddak * .125f; o.openV += (40 + 60 * Mathf.Clamp01(o.ddak * 3)) * (yeon ? 1 : Mathf.Clamp01(o.ddak * 40)); if (o.w == 0) cam.Shake(.05f); if (o.ddak > .10f && clock > tongIn && R(0, 1) < .34f) { tongIn = clock + R(3.5f, 6); b.st = 4; b.who = Meori_(o.w, b.by); b.T = .55f; b.v = Vector3.up * 2; } }
        else if (v > 0) o.om = Mathf.Max(v, Mathf.Min(v + Mil2, Most));
        gwan.base_[o.w] = .45f * o.d; if (o.d >= 1 && !yeon) Teojim(o);
    }
    Eun Meori_(int w, Eun by) { Eun e; do e = all[w * 5 + Random.Range(0, 5)]; while (e == by && Random.value < .7f); return e; }
    void Teojim(Bak_ o)
    {
        o.teo = true; o.openV = 620; o.sok.gameObject.SetActive(false); if (iga < 0) iga = o.w; float k = o.w == 0 ? 1 : .6f; Play(Split, k); Play(Bang, .5f * k, .8f); Thud(o.w == 0 ? .12f : .06f); cam.Shake(o.w == 0 ? .5f : .25f); var p = o.Gau + new Vector3(0, -.12f, -.06f); Confetti(p, 150, 2.1f); Confetti(p, 60, 1.2f); for (int i = 0; i < 3; i++) StartCoroutine(After(.12f + i * .20f, () => Confetti(p + new Vector3(0, .15f, 0), 55, 1.3f))); gwan.Up(o.w, 1, 4); o.cheon = Put("점심시간", Banner(), lunchMat, p); set_.Add(o.cheon.gameObject); o.cheon.localScale = Vector3.zero;
    }
    static Mesh ban; static Mesh Banner() { if (ban) return ban; ban = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0) }, uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }, triangles = new[] { 0, 2, 1, 1, 2, 3 } }; ban.RecalculateNormals(); ban.RecalculateBounds(); return ban; }
    void Geuri(Bak_ o, float dt)
    {
        float want = o.teo ? 80 : 1.2f + 12.5f * Mathf.Min(1, o.d); int n = Mathf.Clamp(Mathf.CeilToInt(dt / .004f), 1, 30); float h = Mathf.Min(dt, .1f) / n; for (int i = 0; i < n; i++) { o.openV += ((want - o.open) * (o.teo ? 60 : 130) - o.openV * (o.teo ? 5 : 8)) * h; o.open += o.openV * h; if (o.open < 1) { o.open = 1; o.openV = Mathf.Abs(o.openV) * .25f; } }
        o.geune.localRotation = Quaternion.Euler(0, 0, o.s * o.th * Mathf.Rad2Deg); float sq = o.sq.To(0, 6, .25f, dt); o.root.localRotation = Quaternion.Euler(0, o.yaw.To(0, .9f, .3f, dt), o.s * o.lag.To(-o.om * 3.4f, 2.4f, .30f, dt)); o.root.localScale = Keu * new Vector3(1 + sq, 1 - sq, 1 + sq); for (int i = 0; i < 2; i++) o.half[i].localRotation = Quaternion.Euler(0, 0, (i == 0 ? 1 : -1) * o.open); o.jong.localScale = Vector3.one * (.86f + .15f * Mathf.Clamp01(o.open / 9 - .2f));
        if (o.d > .45f && !o.teo && Random.value < dt * 9 * (o.d - .4f)) Confetti(o.Gau + new Vector3(R(-.05f, .05f), -Ki * .95f, 0), 1, .25f);
        foreach (var (t, at) in o.geum) if (!t.gameObject.activeSelf && o.d > at) t.gameObject.SetActive(true); for (int i = 0; i < o.kkeun.Count; i++) { var t = o.kkeun[i]; float l = Mathf.Clamp01((o.d - .06f * i) * 1.6f) * (.26f + .10f * (i % 3)); if (l < .02f || o.teo) { t.gameObject.SetActive(false); continue; } t.gameObject.SetActive(true); t.localScale = new Vector3(.055f, l, 1); t.rotation = stage.rotation * Quaternion.Euler(0, 24 * Mathf.Sin(i * 2.1f), o.s * (-o.om * 9 + 6 * Mathf.Sin(Time.time * 3 + i))); }
        if (o.cheon) { o.drop = Mathf.MoveTowards(o.drop, 1, dt * 1.7f); float e = 1 - Mathf.Pow(1 - o.drop, 3); var top = o.piv + new Vector3(0, -(o.L - Ki) - .20f, -.22f); o.cheon.localScale = new Vector3(.60f, .98f * e, 1); o.cheon.localPosition = top + new Vector3(0, -.49f * e, 0); o.cheon.localRotation = Quaternion.Euler(3 * Mathf.Sin(Time.time * 2.3f) * (1.4f - e), 0, 1.6f * Mathf.Sin(Time.time * 1.7f)); }
    }

    // ── 말 ── 한 말은 그 판에서 또 안 함
    readonly HashSet<string> haen = new HashSet<string>(); void Mal(Eun e, bool now, params string[] s) { if (sayIn > 0 && !now) return; s = s.Where(x => !haen.Contains(x)).ToArray(); if (s.Length == 0) return; var w = s[Random.Range(0, s.Length)]; haen.Add(w); sayIn = R(3.2f, 5); Tell(e.k, w); }
    // 헛던지면 애들 넷이 하나씩 나를 멍하니 봄. 그러다 하나가 한마디
    void Bwa() { Na.m.Pyo("eo", 1.1f); Na.pyo = 1.1f; for (int i = 1; i < 5; i++) { all[i].no = -R(.12f, .42f); all[i].noTo = R(1.0f, 1.4f); } }
    void Heot() { StartCoroutine(After(.34f, () => { if (iga < 0) Bwa(); })); StartCoroutine(After(.85f, () => { if (iga < 0) Mal(all[Random.Range(1, 5)], false, "야 지금 던지면 어떡해!", "아직 아니야!", "나도 따라 던졌잖아.", "박이 없는데 왜 던져."); })); }
    // 치고 나서. q는 그때 박 빠르기, big은 한가운데서 칠 때 빠르기
    void Kka_(Bak_ o, float q, float big, float k)
    {
        if (o.w == 1) { if (o.d + o.ddak * .5f > .7f && sayIn < 0) Mal(Dae, false, "우리 거 다 벌어졌다!", "한 번만 더 해!"); return; } bool neut = big > .5f && q < big * Jal_ && clock > bangT + 1.2f; float da = o.ddak, d = o.d + da * .5f; jageun = q < 1.7f; if (d >= 1) return; int j = Random.Range(1, 5); StartCoroutine(After(.35f, () => { if (iga >= 0) return; if (neut) { Bwa(); StartCoroutine(After(.5f, () => Mal(all[j], false, "야 지금 던지면 어떡해!", "아직 아니야!", "나도 따라 던졌잖아."))); } else if (d + da * 1.2f >= 1) { if (bak[1].d < .5f && R(0, 1) < .5f) Mal(Dae, false, "우리 박 왜 안 터져!"); else Mal(all[2], false, "한 번만 더!"); } else if (k > .55f || d > .5f && d - da <= .5f) Mal(all[j], false, "우와!", "찢어졌다!"); }));
    }

    // ── 덕배네 ── 우리가 앞서면 한 판에 한 번(이야기 말고 많이 어려우면 두 번) 우리 박에 던짐. 거의 다 터졌을 땐 안 함. 돌아보고 웃는 게 먼저 보이니, 그 틈에 치면 민 게 안 아까움. 우리가 밀어서 박이 저쪽으로 크게 가는 걸 마주 맞혀서, 가다가 툭 멎음
    void Daeban(float dt)
    {
        if (iga >= 0) return; float s = Mathf.Lerp(.02f, 1, hard); bangIn -= dt; if (Dae.ddan) { if (Dae.dan == 0 && Dae.dol >= 1 && (Dae.next -= dt) < 0 && (Dae.next < -2.5f || Mathf.Abs(Ttae(bak[0], true) - .40f) < .04f && (bak[0].Keun > 1.1f || all.Any(e => e.chin && e.dan == 1) || kong.Any(b => b.chin && b.st == 2)))) { Deonjim(Dae, .20f, ++muN, bak[0], .42f); StartCoroutine(After(.62f, () => Mal(all[2], true, "야, 저거 우리 거!", "너네 박 저거잖아!"))); } if (Dae.dan == 2) { Dae.ddan = false; Dae.next = .5f; Dae.plan = false; } return; }
        if (bangN > 0 && bangIn < 0 && Dae.dan == 0 && Dae.bag != null && bak[0].Keun > 1 && bak[0].d < .75f && bak[0].d - bak[1].d > .10f) { bangN--; bangIn = R(7, 11); Dae.ddan = true; Dae.next = .70f; Dae.m.Pyo("heh", 1.6f); Mal(all[1], true, "덕배가 이쪽 봐!", "쟤 왜 이쪽 봐?"); return; }
        float mom = Mathf.Lerp(.23f, .15f, hard); if (Meori(Dae, s, Nara + mom, dt)) { Dae.plan = false; Dae.next = R(0, .55f) * (1 - s); Deonjim(Dae, mom, ++muN, Dae.o, Nara); Ttara(Dae); }
    }
    // 때 고르기. 덕배도 시험 손도 이걸로. lead는 마음먹고 나서 콩주머니가 닿을 때까지
    bool Meori(Eun e, float s, float lead, float dt)
    {
        var o = e.o; if (e.dan != 0 || e.bag == null || (e.next -= dt) > 0) return false; if (!e.plan) { e.plan = true; e.goal = Mathf.Lerp(1.2f, 2.70f, s) + Bell() * .30f; e.err = Bell() * Mathf.Lerp(.20f, .028f, s); e.heot = R(0, 1) < Mathf.Lerp(.22f, 0, s) ? 1 : 0; }
        float big = o.Keun; if (big < .12f) return true; bool kka = big > e.goal || o.d + Beol(o, big) * .92f >= 1; if (e.heot > 0) kka = !kka; float T = Ttae(o, !kka), at = lead + e.err; return T <= at && T > at - .07f;
    }
    // 박이 다음에 한가운데를 지날 때까지. away면 멀어지면서 지날 때
    static float Ttae(Bak_ o, bool away) { float th = o.th, om = o.om, c = Jul_(o); for (float t = 0; t < 2.6f; t += .01f) { float a = th; om += (-W0 * W0 * Mathf.Sin(th) - c * om) * .01f; th += om * .01f; if (a <= 0 != th <= 0 && om > 0 == away) return t; } return 9; }

    // ── 몸 ── 팔은 마우스 자리에 바로 가 있고, 몸통이랑 다리는 조금 늦게 따라오면서 출렁임
    // u, 오른 위팔 셋, 아래팔 셋, 왼 위팔 셋, 아래팔 셋, 숙임, 돌림, 기울임, 엉덩이 위아래, 앞뒤, 뒷발 뒤꿈치, 앞발 뒤꿈치
    static readonly float[][][] Gil_ = {
        new[] {      // 어깨 위로. 팔꿈치를 옆으로 벌리고, 놓은 다음엔 바깥으로 돌아 내려와서 팔뚝이 얼굴 앞을 안 지나감
            new[] { 0f, .38f, -.90f, -.20f, .06f, -.36f, .93f, -.30f, -.92f, .10f, .10f, -.42f, .90f, 8, 8, 0, -.030f, 0, 0, 0 },
            new[] { .28f, .66f, -.52f, -.54f, .44f, -.50f, -.74f, -.34f, -.42f, .84f, .02f, .14f, .99f, 2, 22, 3, -.065f, -.024f, 0, 0 },
            new[] { .55f, .86f, .10f, -.50f, .42f, .76f, -.50f, -.26f, .32f, .91f, -.04f, .58f, .81f, -12, 30, 9, -.072f, -.048f, 0, .02f },
            new[] { .80f, .80f, .50f, -.34f, .40f, .86f, -.32f, -.42f, .12f, .90f, -.10f, .36f, .93f, -6, 12, 12, -.004f, -.006f, .05f, .02f },
            new[] { 1f, .84f, .52f, .12f, .38f, .84f, .38f, -.55f, -.30f, .78f, -.10f, -.08f, .99f, 7, -8, 8, .042f, .040f, .10f, .06f },
            new[] { 1.15f, .72f, -.50f, .48f, .50f, .05f, .86f, -.62f, -.52f, .25f, -.20f, -.24f, .95f, 15, -16, 5, .024f, .058f, .108f, .03f },
            new[] { 1.35f, .30f, -.35f, .89f, -.05f, -.35f, .94f, -.66f, -.70f, -.25f, -.28f, -.38f, .88f, 24, -24, 2, 0, .075f, .112f, 0 },
            new[] { 1.70f, -.06f, -.62f, .78f, -.48f, -.72f, .50f, -.55f, -.80f, -.22f, -.20f, -.45f, .87f, 31, -28, -3, -.045f, .065f, .112f, 0 } },
        new[] {      // 두 손으로 머리 뒤에서
            new[] { 0f, .20f, -.93f, .30f, -.30f, -.40f, .86f, -.20f, -.93f, .30f, .30f, -.40f, .86f, 10, 0, 0, -.030f, 0, 0, 0 },
            new[] { .28f, .30f, -.28f, .91f, -.22f, .46f, .86f, -.30f, -.28f, .91f, .22f, .46f, .86f, 5, 0, 0, -.060f, -.020f, 0, 0 },
            new[] { .55f, .42f, .80f, .42f, -.24f, .60f, -.76f, -.42f, .80f, .42f, .24f, .60f, -.76f, -14, 0, 0, -.085f, -.050f, 0, 0 },
            new[] { .80f, .36f, .92f, .15f, -.20f, .86f, -.47f, -.36f, .92f, .15f, .20f, .86f, -.47f, -11, 0, 0, -.030f, -.030f, .03f, .03f },
            new[] { 1f, .28f, .84f, .46f, -.12f, .80f, .58f, -.28f, .84f, .46f, .12f, .80f, .58f, 6, 0, 0, .034f, .030f, .09f, .09f },
            new[] { 1.35f, .20f, .10f, .97f, -.08f, -.15f, .98f, -.20f, .10f, .97f, .08f, -.15f, .98f, 28, 0, 0, -.010f, .070f, .06f, .06f },
            new[] { 1.70f, .20f, -.66f, .72f, -.10f, -.80f, .60f, -.20f, -.66f, .72f, .10f, -.80f, .60f, 36, 0, 0, -.060f, .060f, .03f, .03f } },
        new[] {      // 밑에서 위로 휙. 팔이 얼굴 앞 말고 옆으로 올라감
            new[] { 0f, .30f, -.84f, -.44f, .14f, -.88f, -.44f, -.30f, -.60f, .74f, 0, .10f, .99f, 15, 12, 0, -.055f, -.010f, 0, 0 },
            new[] { .28f, .38f, -.91f, -.14f, .24f, -.95f, .12f, -.32f, -.80f, .50f, -.05f, -.40f, .91f, 13, 8, 0, -.080f, 0, 0, 0 },
            new[] { .55f, .72f, -.56f, .42f, .56f, -.22f, .80f, -.36f, -.90f, .10f, -.10f, -.60f, .79f, 8, 2, 2, -.060f, .020f, 0, 0 },
            new[] { .80f, .92f, .02f, .38f, .58f, .76f, .28f, -.40f, -.89f, -.10f, -.11f, -.66f, .74f, 0, -6, 5, -.010f, .030f, .04f, .04f },
            new[] { 1f, .90f, .42f, .14f, .40f, .91f, .04f, -.42f, -.88f, -.20f, -.12f, -.70f, .70f, -6, -10, 7, .050f, .035f, .10f, .10f },
            new[] { 1.35f, .80f, .60f, .04f, .30f, .95f, -.05f, -.50f, -.84f, -.20f, -.15f, -.75f, .64f, -11, -12, 7, .055f, .020f, .112f, .112f },
            new[] { 1.70f, .79f, .61f, 0, .26f, .96f, -.10f, -.50f, -.84f, -.20f, -.15f, -.75f, .64f, -9, -10, 6, .020f, .010f, .06f, .06f } } };
    readonly float[] pa = new float[20], po = new float[20];
    static void Gil(int jit, float u, float[] o)
    {
        var g = Gil_[jit % 3]; int n = g.Length, i = 0; u = Mathf.Clamp(u, 0, 1.7f); while (i < n - 2 && u > g[i + 1][0]) i++; var a = g[Mathf.Max(0, i - 1)]; var b = g[i]; var c = g[i + 1]; var d = g[Mathf.Min(n - 1, i + 2)]; float w = c[0] - b[0], t = (u - b[0]) / w, t2 = t * t, t3 = t2 * t;
        for (int k = 1; k < 20; k++) { float m0 = (c[k] - a[k]) / (c[0] - a[0]) * w, m1 = (d[k] - b[k]) / (d[0] - b[0]) * w; o[k] = (2 * t3 - 3 * t2 + 1) * b[k] + (t3 - 2 * t2 + t) * m0 + (3 * t2 - 2 * t3) * c[k] + (t3 - t2) * m1; }
    }
    void Mom_(Eun e, Ttwigi.TamNol q, float dt)
    {
        Gil(e.jit, e.u, pa); Gil(e.jit, e.bu.To(e.u, 4.6f, .50f, dt), po); float jp = e.dan == 2 ? S(e.t / .16f) * (1 - S((e.t - .24f) / (Julgi - .24f))) : 0, t = Time.time + e.i * 1.37f, kk = e.kkung.To(0, 4.5f, .30f, dt) * .12f, sway = Mathf.Sin(t * 4.1f), dol = Mathf.Abs(e.dolV) > 0 ? 1 : 0; float M(float a, float b) => Mathf.Lerp(a, b, jp); Vector3 V(int j, float x, float y, float z) => Vector3.Lerp(new Vector3(pa[j], pa[j + 1], pa[j + 2]), new Vector3(x, y, z), jp);
        float hx = e.hx.To(.012f * sway - (jp > 0 ? .02f : 0), 3, .6f, dt); q.nul = Mathf.Clamp(e.nul.To(0, 5, .35f, dt), -.07f, .07f) * (e.dan == 1 ? 1 : 1); q.Eong(hx, M(po[16], -.215f) + e.hop + .006f * Mathf.Sin(t * 8.2f) - .30f * kk - (e.ap > 0 && e.ap < 1 ? .035f * Mathf.Sin(e.ap * Mathf.PI) : 0), M(po[17], -.085f)); q.Deung(M(po[13], 54) + 40 * kk, M(po[14], 12), M(po[15], 3) + 1.5f * sway, .34f, .70f); q.Gogae(M(-3, 4) + 70 * kk, 0, po[15] * .5f + 2 * sway);
        q.Pal(0, V(1, .14f, -.95f, .28f), V(4, .02f, -.97f, .24f)); q.Pal(1, V(7, -.34f, -.70f, .63f), V(10, .02f, -.86f, .50f)); float bh = M(po[18], .035f), fh = M(po[19], 0); if (dol > 0) { bh = .06f * Mathf.Max(0, Mathf.Sin(t * 19)); fh = .06f * Mathf.Max(0, -Mathf.Sin(t * 19)); }
        bool na = e.jit != 1; if (e.ap > 0 && e.ap < 1) Chong(e, q, bh, fh); else if (e.hop > .012f) { q.Bal(0, .055f, e.hop, na ? -.09f : 0, 30); q.Bal(1, .055f, e.hop, na ? .09f : .02f, 26); } else { q.Kkachi(0, .055f, na ? -.09f : 0, bh, 14); q.Kkachi(1, .055f, na ? .09f : .02f, fh, 6); }
    }

    // 뒤로 물러나는 발. 오른발, 왼발, 오른발, 왼발. 든 발만 옮겨 가고 디딘 발은 그 자리
    void Chong(Eun e, Ttwigi.TamNol q, float bh, float fh)
    {
        float u = 1 - e.ap, r = S(u); var w = Quaternion.Inverse(e.m.transform.rotation) * stage.TransformVector(new Vector3(ax - e.at.x, 0, az - e.at.y)); for (int i = 0; i < 2; i++)
        {
            float a = Mathf.Clamp01((u - (i == 0 ? 0 : .25f)) / .28f), b = Mathf.Clamp01((u - (i == 0 ? .50f : .74f)) / .26f), k = i == 0 ? .40f : .72f, f = S(a) * k + S(b) * (1 - k), h = .065f * (Mathf.Sin(a * Mathf.PI) + Mathf.Sin(b * Mathf.PI)), up = i == 0 ? bh : fh; var d = w * (r - f); float x = .055f + (i == 0 ? d.x : -d.x), z = d.z + (e.jit == 1 ? .02f * i : i == 0 ? -.09f : .09f); if (h > .002f) q.Bal(i, x, h + .77f * up, z, Mathf.Max(498 * up, 200 * h), i == 0 ? 14 : 6); else q.Kkachi(i, x, z, up, i == 0 ? 14 : 6);
        }
    }

    // ── 카메라 ── 낮은 데서 올려다봄. 던져도 안 돌아감. 제일 크게 흔들려도 박 꼭대기가 안 잘리는 각도. 지혜가 해 보일 때만 조금 당겨 봄
    void Shot(float dt, bool cut = false)
    {
        bool si = bo != null; var p = new Vector3(cx, cy, cz); var l = p + new Vector3(0, 2 * Mathf.Tan((si ? sp : cp) * Mathf.Deg2Rad), 2); cam.clear = true; if (cut) cl = l; Glide(p, l, si ? sf : cf, yeon ? .5f : .3f, cut);
    }

    // ── 끝 ──
    IEnumerator Kkeut()
    {
        live = false; phase = "터짐"; pace = 1; neurim = 0; talk.Hush(); if (card) card.Chiwo(); gwan.base_[0] = gwan.base_[1] = 0; bool win = iga == 0; score[win ? 0 : 1] = 1; last = $"{bouts + 1}판 {(win ? "이김" : iga < 0 ? "시간 다 됨" : "짐")} {clock:0.0}초, 던짐 {nDeon} 밀기 {nMil} 치기 {nKka} 헛던짐 {nHeot} 친구 {nChin} 방해 {nBang}, 우리 박 {bak[0].d:0.00} 백군 박 {bak[1].d:0.00}, 세기 {hard:0.00}"; if (!gojeong) hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); talk.Hint();
        foreach (var e in all) { bool up = e.w == iga; e.m.t.bogi = null; e.k.a.Face(up ? 2 : 3); } float T = 0; bool said = false, posed = false; while (T < 3.4f)
        {
            float dt = Time.deltaTime; T += dt; foreach (var o in bak) { Heundeul_(o, dt); Geuri(o, dt); } foreach (var b in kong) Nalgi(b, dt); if (!posed) foreach (var e in all) Umjik(e, dt); if (!posed && T > .22f) { posed = true; foreach (var e in all) { bool up = e.w == iga; if (e.bag != null) { e.bag.st = 3; e.bag.p = e.bag.t.localPosition; e.bag.v = new Vector3(R(-.3f, .3f), up ? 2.2f : .2f, -.3f); e.bag = null; } if (up) { e.m.Manse(e.i * .13f, e.jit == 3 ? .22f : .16f); e.k.a.Face(2); } else { e.m.Simuruk(e.i * .5f); e.k.a.Face(4); if (e == Na || e == Dae) e.m.Pyo("ul", 9); } } hud.bigX = -600; hud.Big(win ? "청군 승!" : iga == 1 ? "백군 승!" : "비겼다", 2.2f, win ? Gold : Pale); Snd(win ? "win" : "lose", .8f); }
            if (!said && T > 1.3f) { said = true; if (win) { Mal(all[1], true, "내가 터뜨린 거야.", "색종이 먹었어.", "밥 먹자!", "나 김밥 싸 왔어."); } else if (iga == 1) Mal(Dae, true, "거봐, 우리가 이기지.", "우리 먼저 밥 먹는다!"); } Shot(dt); yield return null;
        }
        foreach (var e in all) { e.m.Off(); e.k.set = false; } Buri.quiet = false; hud.bigX = 0;
    }

    // ── 시험 손 ── 덕배랑 같은 머리로 때를 고르고, 마우스를 위로 휙 올렸다가 천천히 내림
    float hwT = 9; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kE = false; if (all.Count == 0 || bo != null || phase != "던지기" && phase != "연습") return; float dt = Mathf.Max(.001f, Time.deltaTime); if (phase == "연습" && t < 2.2f) return; hwT += dt;
        if (mak == 2) return; if (mak == 3) { mv.y = (Mathf.Repeat(t, 5) < 2.5f ? .10f : -.10f) * 1080 * dt; return; } if (mak == 1) { mv.y = Mathf.Sin(Time.time * 18) > 0 ? 3.2f * 1080 * dt : -3.2f * 1080 * dt; return; }
        if (mak == 6 && phase != "연습") { if (Na.dan != 0) amT = R(0, am); else if ((amT -= dt) < 0 && hwT > .5f) hwT = 0; if (hwT < .10f) mv = new Vector2(R(-.2f, .5f), 2.7f) * (1080 * dt); else if (hwT < .5f) mv = new Vector2(-.05f, -.5f) * (1080 * dt); return; }
        if (mak == 4 && !Na.plan) { Na.plan = true; Na.goal = Na.heot = 0; Na.err = Bell() * Mathf.Lerp(.20f, .028f, skill); }
        if (hwT > .12f && Meori(Na, phase == "연습" ? .9f : skill, Nara + .085f + (bak[0].Keun > 2 ? bit : 0), dt)) { hwT = 0; Na.plan = false; Na.next = R(0, .5f) * (1 - skill); } if (hwT < .10f) mv = new Vector2(R(-.2f, .5f), 2.7f) * (1080 * dt); else if (hwT < .5f) mv = new Vector2(-.05f, -.5f) * (1080 * dt);
    }
}
