#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine;
using UnityEngine.SceneManagement;

// 얼음땡 회색 판(./shot.sh eol -). 여섯이서 함. 규칙은 사용자가 적어 준 것(2026-12-29)
// 가위바위보로 술래 → 열 세기 → 얼음 하면 못 치고, 남이 땡 해 줘야 풀림. 얼기 전에 잡히거나 얼음인데 움직이면 술래가 바뀜. 술래 빼고 다 얼면 술래가 이김
// 재미는 이쪽에서 얹은 것: 땡을 이어 가면 1, 2, 3, 4, 5점. 내가 얼면 다시 1점부터(덮치는 순간에 딱 맞춰 얼면 안 끊김). 술래가 되면 하나 잡아 넘기거나 다 얼려서 5점. 남이 술래일 때 다 얼면 이어 가던 것만 끊기고 새 술래를 뽑음
// 한 판은 2분. 엄마가 밥 먹으라고 부르면(교실은 종 치면) 끝. 다 얼면 끝나는 걸로 했더니 못할수록 판이 안 끝났음
// 시험: -eol <폴더> [-sec 초 -skill 0~1 -every 장]
[DefaultExecutionOrder(5)]
public partial class EolPan : MonoBehaviour
{
    // 만지면서 맞출 숫자
    const float Len = 120, Ramp = 100, Jumps = 40;      // 한 판 초, 다 빨라지는 데 걸리는 초, 술래가 담을 넘기 시작하는 초
    // 술래 세기 lv 0~1. 내가 자꾸 잡히면 내려가고 오래 버티면 올라감. 앞 숫자가 0일 때, 뒤가 1일 때
    float lv = .3f; bool fixed_; public static bool fair;      // fair를 켜면 술래 세기가 누구한테나 똑같음(나중에 여럿이 붙을 때). 끄면 내 솜씨 따라 바뀜
    float Slow => Mathf.Lerp(3.05f, 3.60f, lv); float Fast => Mathf.Lerp(4.1f, 4.95f, lv); float WindT => Mathf.Lerp(.46f, .33f, lv); float LungeV => Mathf.Lerp(7.3f, 8.3f, lv); void Lv(float by) { if (!fixed_) lv = Mathf.Clamp01(lv + by); if (!Boot.Test && !fixed_) PlayerPrefs.SetFloat(Sum ? "숨바꼭질세기" : "얼음땡세기", lv); }
    const float LungeT = .40f, MissT = .85f, Reach = 1.75f, Catch = .55f, Lead = .18f;      // 덮침, 헛손질 뒤 비는 시간, 덮치기 시작하는 거리, 손 닿는 거리, 가던 쪽을 내다보는 초. "!"를 보고 꺾으면 피하고 가던 대로 가면 잡힘
    const float Breath = 2.1f, Rest = 3.4f, Tag = .98f;      // 질주 숨, 다시 차는 시간, 땡 닿는 거리

    class Kid { public readonly Jb j = new Jb(); public float neom; public Transform head; public AudioSource ear; public Eoleum eol; public int id; public float run, squirm, near_ = -1, kind; public bool let; public Kid save; public string n; public Ttwigi t; public Texture2D[] face; public int mood = -1; public bool ice; public float safe, since, tapT = -1, say, react, pace, turnT; public string word; public Seong se; public float yak = 5, yakT; public Vector2 go, home; public Vector2 P => new Vector2(t.transform.position.x, t.transform.position.z); public Vector3 Head => t.transform.position + Vector3.up * 1.42f; }
    Kid me; readonly List<Kid> kids = new List<Kid>(); Camera cam; FollowCam fc; AudioSource ear; Material box, line, see;
    enum St { None, Rps, Count, Play, Won, Over } St st; float t, clock, left, breath = 1, stun, act = -1, pick, best, hold; int score, chain, saves, perfect, tries, dodged; Vector2 way; Kid prey; bool lunged;
    readonly List<(Vector3 at, string s, Color c, float born, float big)> pops = new List<(Vector3, string, Color, float, float)>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Go() => SceneManager.sceneLoaded += (s, _) => { if (Lone || story) new GameObject("얼음땡").AddComponent<EolPan>().Build(s); };

    // ── 판 짜기 ──
    void Build(Scene sc)
    {
        Boot.Clean = true; cam = Camera.main; var names = new[] { "boy", "deok", "hyun", "eun", "bora", "dong" }; var who = names.Select(GameObject.Find).ToArray(); var step = who[0].GetComponent<Walker>().steps.FirstOrDefault(); var steps = who[0].GetComponent<CharacterController>();
        foreach (var w in who) w.transform.SetParent(null); foreach (var g in sc.GetRootGameObjects()) { if (who.Contains(g) || g == cam.gameObject || g == gameObject || g.name is "튕긴 빛" or "비침" || Namgim(g) || g.GetComponent<Light>() || g.GetComponent<UnityEngine.Rendering.Volume>()) continue; g.SetActive(false); Destroy(g); }
        foreach (var m in cam.GetComponents<MonoBehaviour>()) if (m is DdakCam) { m.enabled = false; Destroy(m); }
        box = Resources.Load<Material>("Eol/box"); line = Resources.Load<Material>("Eol/line"); var see = Resources.Load<Material>("Eol/see"); this.see = see; ear = gameObject.AddComponent<AudioSource>(); ear.spatialBlend = 0;
        for (int i = 0; i < who.Length; i++)
        {
            var g = who[i]; var a = g.GetComponent<Acting>(); var se = Seonggyeok.Of(Name[i]); var k = new Kid { id = i, se = se, run = i == 0 ? 1 : Mathf.Lerp(.87f, 1.02f, se.ppa), n = names[i], face = a ? a.faces : null, pace = i == 0 ? 1 : Mathf.Lerp(.75f, .93f, se.ppa) }; foreach (var m in g.GetComponents<MonoBehaviour>()) { m.enabled = false; Destroy(m); } foreach (var c in g.GetComponentsInChildren<Collider>()) if (!(c is CharacterController)) c.enabled = false;
            if (!g.TryGetComponent<CharacterController>(out var cc)) { cc = g.AddComponent<CharacterController>(); cc.height = steps.height; cc.radius = steps.radius; cc.center = steps.center; cc.stepOffset = steps.stepOffset; cc.skinWidth = steps.skinWidth; cc.slopeLimit = steps.slopeLimit; }
            foreach (var c in g.GetComponentsInChildren<Transform>(true)) c.gameObject.layer = 2; k.t = g.AddComponent<Ttwigi>(); k.t.step = step; if (i > 0) k.t.Around(6);
            k.eol = Eoleum.Make(g.transform); if (i == 0) { me = k; k.t.cam = cam.transform; } else { kids.Add(k); k.t.bot = () => Mind(k); }
        }
        var cs = All.Select(k => k.t.GetComponent<CharacterController>()).ToArray(); foreach (var a in cs) foreach (var b in cs) if (a != b) Physics.IgnoreCollision(a, b);
        cam.fieldOfView = 50; fc = cam.GetComponent<FollowCam>(); fc.enabled = true; fc.target = me.t.transform; fc.aim = new Vector3(0, .75f, 0); fc.yaw = 0; fc.pitch = 29; fc.dist = 5.7f; fc.pitchLimit = new Vector2(-38, 80); fc.walls = ~(1 << 2);
        lv = fair ? .5f : PlayerPrefs.GetFloat(Sum ? "숨바꼭질세기" : "얼음땡세기", .3f); fixed_ = fair; place = PlayerPrefs.GetInt("얼음땡자리", 0) % EolMap.All.Length; if (!Boot.Test && !System.Environment.CommandLine.Contains("-dolla") && PlayerPrefs.GetInt("얼음땡새맵", 0) < 2) { PlayerPrefs.SetInt("얼음땡새맵", 2); place = 2; }      // 새로 입힌 데부터 한 번 보여 줌
        var ar = System.Environment.GetCommandLineArgs(); int o = System.Array.IndexOf(ar, "-eol"); float A(string n, float d) { int i = System.Array.IndexOf(ar, n); return i > 0 ? float.Parse(ar[i + 1], System.Globalization.CultureInfo.InvariantCulture) : d; }
        if (o > 0) { best = 0; lv = A("-lv", .3f); fixed_ = System.Array.IndexOf(ar, "-fix") > 0; place = (int)A("-map", 0); stay = A("-map", -1) >= 0; skill = A("-skill", .6f); auto = true; me.t.bot = Bot; me.t.cam = null; StartCoroutine(Film(ar[o + 1], A("-sec", 40), (int)A("-every", 6))); } { int q = System.Array.IndexOf(ar, "-dolla"); if (q > 0) StartCoroutine(Dolla(ar[q + 1])); q = System.Array.IndexOf(ar, "-fps"); if (q > 0) { place = (int)A("-map", 0); stay = auto = true; me.t.bot = Bot; me.t.cam = null; StartCoroutine(Fps(ar[q + 1])); } } if (Sum) { place = 2; stay = true; } if (Nol) { place = 1; stay = true; } if (Oj) { place = EolMap.All.Length - 1; stay = true; } if (story) IySet(); Lay(place); StartCoroutine(First());
    }
    // 시점 재기. 보통으로 켠 채 마우스를 가짜로 밀어 보고 카메라가 돈 만큼 적음
    // 한 장 그리는 데 몇 ms 드나. -fps 파일 -map 번호
    IEnumerator Fps(string to)
    {
        yield return new WaitForSecondsRealtime(9); QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; var t = new List<float>(); float s = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup < s + 22) { yield return null; t.Add(Time.unscaledDeltaTime * 1000); }
        t.RemoveRange(0, 5); t.Sort(); File.WriteAllText(to, $"맵 {place} {Screen.width}x{Screen.height} 장 {t.Count} 보통 {t[t.Count / 2]:0.0}ms 느린 1% {t[t.Count * 99 / 100]:0.0}ms 제일 느린 {t[t.Count - 1]:0.0}ms 그림 {UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576}MB\n"); Application.Quit();
    }
    IEnumerator Dolla(string to)
    {
        var m = InputSystem.AddDevice<Mouse>("가짜"); m.MakeCurrent(); string s = ""; for (int i = 0; i < 4; i++)
        {
            yield return new WaitForSeconds(1.2f); if (i == 3) { while (st != St.Play) yield return null; if (it == me) it = kids[0]; Ice(me); yield return new WaitForSeconds(.5f); } float y0 = fc.yaw, p0 = fc.pitch; for (int k = 0; k < 60; k++) { InputSystem.QueueStateEvent(m, new MouseState { delta = new Vector2(i == 3 ? 0 : 40, i == 3 ? 12 : 0) }); yield return null; }
            yield return null; s += $"{i} {st} 잠김 {Cursor.lockState} 앞창 {Application.isFocused} 손 {Pad.Busy} 옆 {fc.yaw - y0:0} 위 {fc.pitch - p0:0} 얼음 {me.ice}\n";
        }
        File.WriteAllText(to, s); Application.Quit();
    }
    // 장면 것을 그대로 쓰는 거리에서 안 치울 것
    static bool Namgim(GameObject g) => jangmyeon == "Maeul" && g.name is "골목" or "골목2" or "골목3" or "길끝" or "길끝2" or "학교" or "놀이터 모양" or "학원 상가" or "ProbeVolumePerSceneData";
    IEnumerator First()
    {
        yield return null; var mine = All.Select(k => k.t.transform).Append(cam.transform).Append(transform).Append(M.root.transform).ToArray();      // 장면이 켜지면서 따로 생긴 물건도 치움
        foreach (var x in FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (x.name is not ("고리" or "얼음덩어리") && !Namgim(x.transform.root.gameObject) && !mine.Any(m => x.transform.IsChildOf(m))) { if (Boot.Test) log += $"[치움] {x.transform.root.name}/{x.name}\n"; x.enabled = false; }
        Again();
    }

    // ── 하는 곳. 판이 끝날 때마다 다음 곳으로 감. 가위바위보 할 때 Tab이면 다른 데 ──
    EolMap M => EolMap.All[place]; int place; bool stay; const float Cell = .35f; const int G = 116; static Vector2 Mid; public static Transform NaT => na_ && na_.isActiveAndEnabled && na_.me?.t ? na_.me.t.transform : null; static EolPan na_; readonly byte[,] map = new byte[G, G]; readonly float[,] lift = new float[G, G]; readonly bool[,] rub = new bool[G, G];      // map 0 빈 데, 1 넘는 데, 2 막힌 데. lift는 바닥 높이, rub는 높은 데 바로 밑이라 몸이 쓸리는 데
    string Slot => "얼음땡최고" + (M.name switch { "공터" => "", "놀이터" => "1", "주차장" => "2", "교실" => "3", _ => M.name });      // 차례가 바뀌어도 기록은 그대로
    void Lay(int to)
    { na_ = this;
        foreach (var m in EolMap.All) m.Drop(); place = (to + EolMap.All.Length) % EolMap.All.Length; M.Raise(box, see); Mid = M.mid; best = Boot.Test ? 0 : PlayerPrefs.GetInt(Sum ? "숨바꼭질최고" : Slot, 0); if (!Boot.Test && !Sum && !Oj) PlayerPrefs.SetInt("얼음땡자리", place);
        for (int i = 0; i < G; i++) for (int j = 0; j < G; j++) { var c = At(i, j); map[i, j] = (byte)(M.An(c, .25f) ? 0 : 2); foreach (var q in M.obs) if (q.k == EolMap.K.Round ? (c - new Vector2(q.x, q.z)).magnitude < q.w / 2 + .27f : q.h > 0 && Mathf.Abs(c.x - q.x) < q.w / 2 + .27f && Mathf.Abs(c.y - q.z) < q.d / 2 + .27f) map[i, j] = (byte)Mathf.Max(map[i, j], q.h < .5f || M.dam && EolMap.Yalba(q.w, q.d, q.h) && EolMap.Ireum(q.k, q.h) == "막힘" ? 1 : 2); lift[i, j] = M.plats.Length > 0 || M.pits.Length > 0 ? M.Lift(c) : 0; rid[i, j] = Ramp_(i, j); rub[i, j] = false; }
        if (M.plats.Length > 0) for (int i = 1; i < G - 1; i++) for (int j = 1; j < G - 1; j++) for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) if (Mathf.Abs(lift[i + a, j + b] - lift[i, j]) > .42f) rub[i, j] = true;
    }
    // 이 칸에서 저 칸으로 발이 닿나. 계단만큼은 걸어 오르고, 1.2미터까지는 뛰어내림
    int Ramp_(int i, int j) { var c = At(i, j); for (int k = 0; k < M.ramps.Length; k++) { var q = M.ramps[k]; if (Mathf.Abs(c.x - q.x) < q.w / 2 && Mathf.Abs(c.y - q.z) < q.d / 2) return k; } return -1; }
    readonly int[,] rid = new int[G, G];
    // 비스듬히 갈 때 막힌 모서리를 스치면 몸이 걸림
    bool Nick(int x, int y, int u, int w, bool over) { if (x == u || y == w) return false; int k = over ? 1 : 0; return map[x, w] > k || map[u, y] > k; }
    bool Foot(int x, int y, int u, int w, bool over) { if (x != u && rid[x, y] != rid[u, w] && lift[u, w] > lift[x, y] + .02f) return false; float d = lift[u, w] - lift[x, y]; return d < (over ? .52f : .25f) && d > -1.2f; }
    static Vector2 At(int i, int j) => Mid + new Vector2((i - G / 2 + .5f) * Cell, (j - G / 2 + .5f) * Cell); static (int, int) Of(Vector2 p) => (Mathf.Clamp((int)((p.x - Mid.x) / Cell + G / 2), 0, G - 1), Mathf.Clamp((int)((p.y - Mid.y) / Cell + G / 2), 0, G - 1));
    bool Clear(Vector2 a, Vector2 b, bool over = false) { int n = Mathf.CeilToInt((b - a).magnitude / .15f), k = over ? 1 : 0; var (x0, y0) = Of(a); bool inside = map[x0, y0] > k; for (int i = 1; i <= n; i++) { var (x, y) = Of(Vector2.Lerp(a, b, i / (float)n)); if (!Foot(x0, y0, x, y, over)) return false; x0 = x; y0 = y; bool no = map[x, y] > k; if (no && (!inside || i > 3)) return false; if (!no) inside = false; } return !inside; }

    // 길. 가려는 데서부터 물 번지듯 재고, 가까운 쪽으로 몇 칸 따라간 데를 봄
    readonly float[,] far = new float[G, G]; readonly Queue<(int, int)> q_ = new Queue<(int, int)>();
    Vector2 Path(Vector2 from, Vector2 to, bool over)
    {
        if (Clear(from, to, over)) return to; for (int i = 0; i < G; i++) for (int j = 0; j < G; j++) far[i, j] = 1e9f; var s = Of(to); far[s.Item1, s.Item2] = 0; bool free = map[s.Item1, s.Item2] <= (over ? 1 : 0); q_.Clear(); q_.Enqueue(s); var (fx, fy) = Of(from);
        while (q_.Count > 0) { var (x, y) = q_.Dequeue(); if (far[x, y] > far[fx, fy] + 4) break; for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) { int u = x + a, w = y + b; if (u < 0 || w < 0 || u >= G || w >= G || a == 0 && b == 0) continue; int m = map[u, w]; if (m == 2 || m == 1 && !over) if (free || far[x, y] > 1.2f) continue; if (!Foot(u, w, x, y, over) || (free || far[x, y] > 1.2f) && Nick(x, y, u, w, over)) continue; float c = far[x, y] + (a != 0 && b != 0 ? 1.414f : 1) + (m == 1 ? 1.5f : 0) + (rub[u, w] ? 1.5f : 0); if (c < far[u, w] - .001f) { far[u, w] = c; q_.Enqueue((u, w)); } } }
        var (i0, j0) = Of(from); if (far[i0, j0] > 1e8f) { float near = 1e9f; int si = i0, sj = j0; for (int a = -3; a < 4; a++) for (int b = -3; b < 4; b++) { int u = si + a, w = sj + b; if (u < 0 || w < 0 || u >= G || w >= G || far[u, w] > 1e8f) continue; float e = (At(u, w) - from).sqrMagnitude; if (e < near) { near = e; i0 = u; j0 = w; } } if (near < 1e8f) return At(i0, j0); } var best_ = to; for (int n = 0; n < 9; n++) { int bi = i0, bj = j0; for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) { int u = i0 + a, w = j0 + b; if (u >= 0 && w >= 0 && u < G && w < G && far[u, w] < far[bi, bj] && Foot(i0, j0, u, w, over) && !Nick(i0, j0, u, w, over)) { bi = u; bj = w; } } if (bi == i0 && bj == j0) break; i0 = bi; j0 = bj; var c = At(i0, j0); if (n > 1 && !Clear(from, c, over)) break; best_ = c; } return best_;
    }

    // ── 한 판. 가위바위보 → 열 세기 → 얼음땡. 술래 빼고 다 얼면 끝 ──
    static readonly string[] Hand = { "가위!", "바위!", "보!" }, Num = { "하나", "둘", "셋", "넷", "다섯", "여섯", "일곱", "여덟", "아홉", "열!" }, Name = { "나", "덕배", "현우", "지혜", "보라", "동수" };
    IEnumerable<Kid> All => kids.Append(me); IEnumerable<Kid> Free => All.Where(k => k != it && !k.ice && !k.j.Ppaem);
    void Again() { if (Nol) { NolAgain(); return; } if (Kk) { StartCoroutine(KkSijak()); return; } if (Dora) { StartCoroutine(JSijak()); return; } if (story) { StartCoroutine(IyBegin()); return; } if (Oj) { OjAgain(); return; } if (Sum) { SumAgain(); return; } tries++; score = 0; heat = 0; if (tries > 1 && !stay) Lay(place + 1); log += $"\n#{tries} {M.name} 세기 {lv:0.00} "; Rps(); }
    void Rps()
    {
        st = St.Rps; itSum += meIt; meIt = 0; left = 4; clock = 0; chain = 0; breath = 1; stun = 0; act = -1; prey = ban = it = null; myHand = -1; shown = 0; pops.Clear(); Time.timeScale = 1; rival = kids[Oj ? 0 : Random.Range(0, kids.Count)]; var rest = kids.Where(k => k != rival).OrderBy(_ => Random.value).ToArray();
        void Put(Kid k, Vector2 p, float yaw) { k.t.Put(new Vector3(p.x, .02f, p.y), yaw); k.ice = false; k.safe = 0; k.word = null; k.say = 0; k.turnT = 0; k.go = p; k.tapT = -1; k.t.hold = true; k.t.cover = 0; k.eol.Clear(); Mood(k, 0); }
        var o = Gd ? gam : M.meet; float ar = M.around; Put(me, o + new Vector2(0, -.65f), 0); Put(rival, o + new Vector2(0, .55f), 180); for (int i = 0; i < 4; i++) { float a = (i < 2 ? 150 + i * 35 : -5 + (i - 2) * 35) * Mathf.Deg2Rad; var p = o + new Vector2(Mathf.Cos(a) * ar, Mathf.Sin(a) * ar * .87f); Put(rest[i], p, Mathf.Atan2(o.x - p.x, o.y - p.y) * Mathf.Rad2Deg); } Say(rival, Gd ? "엎어라 뒤집어라!" : Oj ? "이긴 편이 공격! 가위바위보!" : "안 내면 술래, 가위바위보!", Gd ? 1.8f : 4); fc.yaw = 32; fc.pitch = 16; if (!wide && fc.dist > 3.5f) farther = fc.dist; wide = false; fc.dist = 3.4f; fc.Jump();
    }
    void Throw(int h)
    {
        myHand = h; int his = Random.Range(0, 3); shown = 1.05f; foreach (var k in new[] { me, rival }) { k.tapT = 0; k.t.tapAt = (k == me ? rival : me).t.transform.position + Vector3.up * .85f; } Sfx.Play(ear, "hwak", .3f); Say(rival, Hand[his], 1); if (h < 0) { it = me; Say(rival, Oj ? "안 냈으니까 졌지!" : "안 냈으니까 술래!", 1.2f); return; } Say(me, Hand[h], 1); if (h == his) Pop((me.Head + rival.Head) / 2, "비김", Color.white, 1.2f); else it = (h - his + 3) % 3 == 1 ? rival : me;
    }
    void Count_() { if (Oj) { OjCount(); return; } if (Sum) { SumCount(); return; } st = St.Count; left = M.count; counted = -1; var spots = new List<Vector2>(); foreach (var k in All) { k.t.hold = k == it; k.turnT = 0; if (k == it || k == me) continue; var top = k.P; float far_ = -1; for (int i = 0; i < 24; i++) { var p = M.mid + new Vector2(Random.Range(-1f, 1f) * (M.hx - .7f), Random.Range(-1f, 1f) * (M.hz - .7f)); var (x, y) = Of(p); if (map[x, y] > 0) continue; float s = Mathf.Min((p - it.P).magnitude, M.hz * .67f); foreach (var q in spots) s = Mathf.Min(s, (q - p).magnitude * 1.3f); if (s > far_) { far_ = s; top = p; } } spots.Add(top); k.home = top; } Mood(it, 1); Big(it == me ? "내가 술래" : Name[it.id] + " 술래", it == me ? Red : Gold); fc.dist = farther; fc.pitch = 29; if (Jab) { JAnnae(); JKa(it == me ? "EolSul 술래" : "EolSul"); } } float farther = 5.7f, tilt = 29; bool wide;

    void Update()
    {
        float dt = Time.deltaTime; clock += dt; if (me == null) return; if (Kk) { if (st != St.None) KkTick(dt); return; }
        foreach (var k in All) { k.safe -= dt; k.say -= dt; k.since += dt; if (k.tapT >= 0) { k.tapT += dt; k.t.tap = k.tapT < .08f ? k.tapT / .08f : 1 - Mathf.Clamp01((k.tapT - .20f) / .16f); if (k.tapT > .38f) { k.tapT = -1; k.t.tap = 0; } } k.t.cover = Mathf.MoveTowards(k.t.cover, st == St.Count && (k == it || k.j.cop) ? 1 : 0, dt * 6); if (k != it && !k.j.cop || k == me && (Gd ? k.j.act : act) < 0) { k.t.wind = Mathf.MoveTowards(k.t.wind, 0, dt * 10); k.t.lunge = Mathf.MoveTowards(k.t.lunge, 0, dt * 6); } if (k != me && k != it) k.t.pant = Mathf.MoveTowards(k.t.pant, 0, dt * 3); }
        if (Nol && st != St.None) { NolTick(dt); return; } if (Jab && (Gd || st is St.Play or St.Over)) { if (st != St.None) JTick(dt); return; } if (Oj && st is not (St.None or St.Rps)) { OjTick(dt); return; } if (Sum && st is not (St.None or St.Rps)) { SumTick(dt); return; }
        if (st == St.Rps)
        {
            if (shown > 0) { shown -= dt; if (shown <= 0) { if (it != null) Count_(); else { left = 4; myHand = -1; Say(rival, "다시, 가위바위보!", 4); } } }
            else { left -= dt; if (!Sum && !Oj && !auto && !story && Pad.Kb != null && Pad.Kb.tabKey.wasPressedThisFrame && myHand < 0 && score == 0 && heat == 0) { Lay(place + 1); Rps(); return; } int h = auto ? (clock > .3f ? Random.Range(0, 3) : -1) : Key_(); if (h >= 0) Throw(h); else if (left <= 0) Throw(-1); }
        }
        else if (st == St.Count) { left -= dt; int n = Mathf.Clamp((int)((M.count - left) / (M.count / 10.3f)), 0, 9); if (n != counted) { counted = n; Say(it, Num[n], .5f); } if (left <= 0) { st = St.Play; t = 0; Mood(it, 5); it.t.hold = false; Hae(it, "간다", .9f); } }
        else if (st == St.Play)
        {
            t += dt; if (!intro) heat += dt; Breathe(dt); bool press = Press() && !intro; if (it == me) MyHand(press, dt); else if (press) Ice(me); if (!intro) { if (me.ice) Squirm(dt); Touch(); } banT -= dt; if (banT <= 0) ban = null;
            foreach (var k in kids) if (k.ice && !k.eol.Busy && k.since > 9 && Random.value < dt * .035f) { Moved(k); break; } if (!intro) Bureum_(dt);      // 오래 얼어 있으면 못 참고 움직이는 애가 나옴
            if (geori && it != null) it.j.sul += dt; if (story && !geori) { if (!intro) IyTick(dt); } else if (heat >= Len) Home(); else if (!Free.Any() && All.All(k => !k.eol.Busy)) Ended();
            if (it != me && !me.ice) { calm += dt; if (calm > 25) { calm = 0; Lv(.02f); } }
        }
        else if (st == St.Won) { left -= dt; if (left < 1.5f && !broke) { broke = true; foreach (var k in All) if (k.ice) { k.ice = false; var q = k; ear.PlayOneShot(Eoleum.Split, .3f); k.eol.Crack(k.t.transform.position + Vector3.up * .9f, () => { q.t.ice = false; Mood(q, 4); ear.PlayOneShot(Eoleum.Broke, .4f); }); } } if (left <= 0) Rps(); }
        else if (geori) JDa(4.5f);
        else if (!story) { hold += Real.Dt; if (hold > .7f && (auto ? hold > 1.6f : Pad.Click || Pad.Use || Pad.Kb != null && Pad.Kb.rKey.wasPressedThisFrame)) Again(); }
        // 얼어 있는 동안은 뒤로 빠져서 누가 오는지 보임
        if (st == St.Play || st == St.Over) { if (me.ice && !wide) { wide = true; farther = fc.dist; } if (wide && (!me.ice || me.since < 1)) { float to = me.ice ? Mathf.Max(farther, 8.2f) : farther; fc.dist = Mathf.MoveTowards(fc.dist, to, dt * (me.ice ? 7 : 14)); if (!me.ice && Mathf.Abs(fc.dist - to) < .01f) wide = false; } } else wide = false;
        if (Boot.Test && M.plats.Length > 0) foreach (var k in All) { if (k.t.transform.position.y > 1.9f) high_ += dt; if (k.P.x > -10 && k.P.x < 4 && k.P.y > 3 && k.P.y < 10) inA += dt; } foreach (var k in All) { k.t.mud = M.Mud(k.P); if (!k.ice) M.Live(k.t.transform.position, k.t.vel, dt); } M.Move(dt); if (Boot.Test && st == St.Play) Seom(dt); if (Boot.Test && st == St.Play && it != me) { quiet += dt; if (act >= 0 || stun > 0) quiet = 0; if (quiet > 6) { quiet = 0; string g_ = $"[술래 조용 {t:0.0}초 {Name[it.id]} {it.P} 빠르기 {it.t.vel.magnitude:0.0} 노림 {(prey == null ? "없음" : Name[prey.id] + prey.P)} 길 {(prey == null ? it.P : Path(it.P, prey.P, false))} 칸 {map[Of(it.P).Item1, Of(it.P).Item2]}{(prey == null ? 0 : map[Of(prey.P).Item1, Of(prey.P).Item2])} 높이 {it.t.transform.position.y:0.00} 빠를 것 {Pace:0.0} lv {lv:0.00} 한 놈만 {tailT:0.0} 질주 {burst:0.0}] "; log += g_; Il(g_); } } Apart(); Rings(); Eoleum.Fly(dt, M.plats.Length > 0 ? M.Lift : null);
        if (it == me && st == St.Play) { meIt += dt; if (meIt > 20) { meIt -= 20; Lv(-.05f); } } { fc.near = M.Under(me.t.transform.position) >= 0 ? 1 : 0; fc.snug = 3.3f; M.Veil(cam.transform.position, me.t.transform.position, dt); }
    }
    int Key_() { var k = Pad.Kb; var g = Pad.Gm; if (k != null) { if (k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame) return 0; if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) return 1; if (k.digit3Key.wasPressedThisFrame || k.numpad3Key.wasPressedThisFrame) return 2; } if (g != null) { if (g.buttonWest.wasPressedThisFrame) return 0; if (g.buttonNorth.wasPressedThisFrame) return 1; if (g.buttonEast.wasPressedThisFrame) return 2; } return -1; }
    // 시험. 술래나 쫓기는 애가 까닭 없이 서 있으면 적음
    [System.Diagnostics.Conditional("MAKCHA_TEST")] void Il(string s) { if (story) Debug.Log($"[얼음땡] {t:0.0} {s}"); }
    readonly float[] seom = new float[8]; void Seom(float dt)
    {
        void Note(string s) { log += s; if (story) Debug.Log("[얼음땡] " + s); }
        foreach (var k in All) { if (k == me) continue; bool bad = k.t.vel.magnitude < .3f && !k.ice && !k.t.ice && (k == it ? stun <= 0 : stun <= 0 && it != null && (k.P - it.P).magnitude < 2.4f && k.safe < 0); ref float w = ref seom[k.id]; float was = w; w = bad ? w + dt : 0; float lim = k == it ? 1.2f : .8f; if (was <= lim && w > lim) Note($"\n[{(k == it ? "술래" : "애")} 섬 {t:0.0}초 {Name[k.id]} {k.P} hold {k.t.hold} act {act:0.0} 노림 {(prey == null ? "없음" : Name[prey.id] + prey.P)} 술래 {Name[it.id]}{it.P} ban {(ban == null ? "" : Name[ban.id])} 안 언 애 {Free.Count()} 칸 {map[Of(k.P).Item1, Of(k.P).Item2]} 처음 {intro}] "); if (was > lim && w == 0) Note($"[{Name[k.id]} {was:0.0}초 섰다 움직임] "); }
    }
    // 서로 몸으로 길을 막지 않음. 겹치면 친구가 비키고, 술래는 나랑 언 애를 비켜 감. 나는 언 애한테만 막힘
    void Apart()
    {
        var all = kids.OrderBy(k => k == it).Append(me).ToArray(); for (int i = 0; i < all.Length; i++) for (int j = i + 1; j < all.Length; j++)
        {
            var a = all[i]; var b = all[j]; if (a.ice && b.ice || a.t.tam != null || b.t.tam != null) continue; if (a.ice) (a, b) = (b, a); var d = a.P - b.P; float g = d.magnitude, room = b.ice ? .74f : .48f; if (g > room) continue; if (g < .01f) d = Vector2.right; var v = d.normalized * Mathf.Min(room - g, 3.5f * Time.deltaTime); a.t.GetComponent<CharacterController>().Move(new Vector3(v.x, 0, v.y));
        }
    }
    bool pressed; bool Press() { if (auto) { bool p = pressed; pressed = false; return p; } var m = Pad.Ms; var g = Pad.Gm; var k = Pad.Kb; return m != null && m.leftButton.wasPressedThisFrame || k != null && k.eKey.wasPressedThisFrame || g != null && g.buttonWest.wasPressedThisFrame; }
    void Breathe(float dt)
    {
        bool dash = me.t.vel.magnitude > 3.7f && me.t.ground && act < 0 | it != me; breath = Mathf.Clamp01(breath + (dash ? -dt / Breath : dt / Rest)); if (breath <= 0 && !me.t.tired) { me.t.tired = true; Say(me, "헉, 헉", 1.1f); } if (breath > .45f) me.t.tired = false; me.t.pant = Mathf.MoveTowards(me.t.pant, me.t.tired ? 1 : 0, dt * 3);
    }

    // ── 얼음, 땡, 술래 바뀌기 ──
    void Ice(Kid k)
    {
        if (k.ice || k == it || k.t.ice || st != St.Play || k.t.Tada && k.t.transform.position.y > .95f) return; k.ice = k.t.ice = true; k.since = 0; k.squirm = 0; k.let = false; k.eol.Freeze(); Mood(k, 3); Say(k, "얼음!", .9f); Il("얼음 " + Name[k.id]); ear.pitch = 1; ear.PlayOneShot(Eoleum.Froze, k == me ? .8f : .4f); if (k != me) return;
        // 덮치는 순간에 딱 맞추면 안 끊김
        float d = (it.P - me.P).magnitude; if (prey == me && act >= 0 && d < 2.1f) { perfect++; stun = 1.15f; act = -1; Hae(it, "얼음늦음", 1.1f); StartCoroutine(Hit(.07f)); } else if (chain > 0) { chain = 0; Pop(me.Head, "끊김", new Color(.75f, .82f, .9f), 1); }
    }
    void Thaw(Kid k, Kid by)
    {
        Il($"땡 {Name[by.id]} → {Name[k.id]}"); k.ice = false; k.safe = 1.1f; k.turnT = 0; by.tapT = 0;      // 금이 다 번질 때까지는 아직 못 움직임
        by.t.tapAt = k.t.transform.position + Vector3.up * .95f; Say(by, "땡!", .7f); float loud = by == me || k == me ? 1 : .6f; ear.pitch = 1; ear.PlayOneShot(Eoleum.Split, .75f * loud);
        k.eol.Crack(k.t.transform.position + (by.t.transform.position - k.t.transform.position).normalized * .55f + Vector3.up * .95f, () => { k.t.ice = false; Mood(k, 2); ear.PlayOneShot(Eoleum.Broke, .8f * loud); if (loud == 1) StartCoroutine(Hit(.045f)); });
        if (by == me) { chain = Mathf.Min(chain + 1, 5); score += chain; saves++; Lv(.003f); Sfx.Play(ear, Eoreum.Ttaeng, .40f, new[] { 1, 1.122f, 1.26f, 1.335f, 1.498f }[chain - 1]); ear.pitch = 1; Pop(k.Head + Vector3.up * .45f, "+" + chain, Gold, 1 + chain * .14f); breath = Mathf.Min(1, breath + .25f); if (Random.value < .6f) Hae(k, "살아남", 1); }
    }
    void Touch() { foreach (var k in All) if (k.ice && k.since > .35f) { var by = Free.Where(q => !q.t.ice && (q.P - k.P).magnitude < Tag && Mathf.Abs(q.t.transform.position.y - k.t.transform.position.y) < .9f && (q == me || k == me || q.save == k)).FirstOrDefault(); if (by != null) { Thaw(k, by); by.save = null; break; } } }
    // 얼음인데 움직이면 술래. 얼 때 누르고 있던 글쇠는 한 번 뗄 때까지 봐줌
    void Squirm(float dt)
    {
        bool push = auto ? skill < .5f && me.since > 2.5f : Pad.Move.sqrMagnitude > .1f || Pad.Fire; if (!push) me.let = true; bool bad = push && (me.let || me.since > 1.6f) && me.since > .35f; if (bad && me.squirm <= 0) ear.PlayOneShot(Eoleum.Split, .3f); me.squirm = Mathf.Clamp01(me.squirm + (bad ? dt / .45f : -dt)); if (!me.eol.Busy) me.eol.Strain(me.squirm); if (me.squirm >= 1) Moved(me);
    }
    void Moved(Kid k) { if (k.eol.Busy) return; k.ice = false; k.squirm = 0; if (k == me) Hae(it, "움직임", 1.3f); else Say(it, Name[k.id] + " 움직였다!", 1.3f); ear.PlayOneShot(Eoleum.Split, .6f); var was = it; k.eol.Crack(k.t.transform.position + Vector3.up * .9f, () => { k.t.ice = false; ear.PlayOneShot(Eoleum.Broke, .7f); if (st == St.Play && it == was) Swap(k, was); }); }
    void Swap(Kid k, Kid by)
    {
        if (Gd) { Jaba(k, by); return; } Il($"술래 {Name[by.id]} → {Name[k.id]}"); swaps++; han = by; act = -1; stun = 1.25f; prey = null; pick = 0; it = k; ban = by; banT = Jab ? 5 : 3.5f; by.safe = 2; by.turnT = 0; by.t.wind = by.t.lunge = 0; k.save = null; Sfx.Play(ear, "ttak", .7f, .8f); ear.pitch = 1; Mood(k, 5); Mood(by, 2); if (k == me) { chain = 0; Mood(me, 4); } StartCoroutine(Hit(.09f)); Big(k == me ? "내가 술래" : Name[k.id] + " 술래", k == me ? Red : Gold); fresh = 0; itSum += meIt; meIt = 0;
    }
    void Caught(Kid k) { var by = it; Hae(by, "잡음", 1.2f); Swap(k, by); if (k != me && by != me) return; if (k == me) { caught++; calm = 0; Lv(-.05f); } else { tagged++; if (meIt < 8) Lv(.02f); } }
    void Ended()
    {
        st = St.Won; left = 2.6f; broke = false; if (it == me) { score += All10; Big("+" + All10, Gold); Mood(me, 2); wins++; log += $"[다 얼림 {t:0}초] "; Sfx.Play(ear, "ting", .5f); return; }
        lost++; chain = 0; Lv(-.05f); Hae(it, "다얼림", 2.5f); Mood(it, 2); log += $"[다 얼어붙음 {t:0}초] ";
    }
    // 2분이 다 됨
    void Home()
    {
        st = St.Over; hold = 0; act = -1; prey = null; foreach (var k in All) { k.t.hold = true; k.t.push = Vector3.zero; k.t.wind = k.t.lunge = 0; } newBest = score > best; if (geori) GeoriKkeut(); if (newBest) { best = score; if (!Boot.Test) PlayerPrefs.SetInt(Slot, (int)best); } itSum += it == me ? meIt : 0; meIt = 0; call = M.name == "교실" ? "종 쳤다!" : Name[Random.Range(1, 6)] + Pick("야, 밥 먹어!", "야! 들어와 밥 먹게!"); Big(call, Gold); if (M.name == "교실" && Sfx.Jin("jong") is { } jo && jo) Sfx.Play(ear, jo, .5f); else Sfx.Play(ear, "ting", .5f);
        log += $"{score}점, 땡 {saves} 딱 {perfect} 피함 {dodged} 잡힘 {caught} 잡음 {tagged} 다얼림 {wins} 다얼어붙음 {lost} 내가술래 {itSum:0}초 나덮침 {aimed} 옥상 {high_:0}초 안 {inA:0}초"; saves = perfect = dodged = caught = tagged = wins = swaps = lost = aimed = 0; itSum = 0;
    }
    string call = ""; int lost;
    Kid tail, dull; float tailT, dullT, burst = -9, quiet, meIt, itSum, calm; int aimed; const int All10 = 5; bool newBest, broke, auto; string log = ""; float heat, banT, shown, fresh, bigAt = -9; Kid it, ban, rival; int myHand, counted, swaps, caught, tagged, wins; string big = ""; Color bigC; static readonly Color Gold = new Color(1, .86f, .3f), Red = new Color(1, .35f, .25f), Cold = new Color(.55f, .88f, 1);
    void Big(string s, Color c) { big = s; bigC = c; bigAt = Real.Now; }
    IEnumerator Hit(float s) { Time.timeScale = .06f; yield return new RealWait(s); Time.timeScale = 1; }

    // ── 내가 술래. 왼쪽 단추로 몸을 날려 침. 앞에 있는 애 쪽으로 조금 맞춰 줌 ──
    void MyHand(bool press, float dt)
    {
        if (stun > 0) { stun -= dt; me.t.hold = stun > 0; return; } me.t.hold = false;
        if (act < 0) { if (!press) return; act = 0; var f = new Vector2(me.t.transform.forward.x, me.t.transform.forward.z); var v = new Vector2(me.t.vel.x, me.t.vel.z); if (v.magnitude > .5f) f = v.normalized; var q = Free.Where(k => k != ban && (k.P - me.P).magnitude < 2.6f && Vector2.Dot((k.P - me.P).normalized, f) > .5f).OrderBy(k => (k.P - me.P).magnitude).FirstOrDefault(); way = q != null ? (q.P + new Vector2(q.t.vel.x, q.t.vel.z) * .12f - me.P).normalized : f; Sfx.Play(ear, "hwak", .5f); ear.pitch = 1; }
        act += dt; me.t.lunge = Mathf.MoveTowards(me.t.lunge, 1, dt * 14); me.t.push = new Vector3(way.x, 0, way.y) * 6.6f; foreach (var k in Free) if (k != ban && !k.t.ice && (!Gd || k.safe <= 0) && (k.P - me.P).magnitude < .62f) { me.t.push = Vector3.zero; Caught(k); return; }
        if (act > .30f) { act = -1; stun = .42f; me.t.push = Vector3.zero; me.t.hold = true; }
    }

    // ── 술래 머리 ──
    float Pace => (Mathf.Lerp(Slow, Fast, heat / Ramp) + Mathf.Max(0, heat - Ramp) * .006f + Joim) * it.run * M.ease; (Vector2, bool, bool, bool) Run_(Vector2 v, float speed, bool jump = false) => (v.normalized * (speed / 4.9f), true, false, jump); float hop;
    (Vector2, bool, bool, bool) Mind(Kid k) => Kk ? KkMind(k) : Jab ? JMind(k) : Oj ? (Vector2.zero, false, false, false) : Sum ? SumMind(k) : st == St.Play || st == St.Count && k != it ? k == it ? Chase() : Flee(k) : (Vector2.zero, false, false, false);
    (Vector2, bool, bool, bool) Chase()
    {
        float dt = Time.deltaTime; var none = (Vector2.zero, false, false, false); hop -= dt; var a = it.t;
        if (stun > 0) { stun -= dt; a.lunge = Mathf.MoveTowards(a.lunge, 0, dt * 4); a.wind = Mathf.MoveTowards(a.wind, 0, dt * 8); a.pant = Mathf.MoveTowards(a.pant, stun > .1f ? .8f : 0, dt * 5); return none; } a.pant = Mathf.MoveTowards(a.pant, 0, dt * 5);
        pick -= dt; if (act < 0 && (pick <= 0 || prey == null || prey.ice))      // 가까운 애부터. 내가 줄줄이 풀고 있으면 나를 더 노림
        { pick = .6f; prey = Free.Where(k => k != ban && k.safe < .3f && (k != dull || dullT <= 0)).OrderBy(k => (k.P - it.P).magnitude - (k == prey ? .9f : 0) - (k == me ? chain * .55f : 0) - (it.se.geup > .8f && it.se.nun > .3f ? (1 - k.pace) * 9 : 0) - (k == han && !Jab ? 2.4f * (1 - it.se.geop) : 0) + (Jab ? (k == han ? 2.5f : 0) + k.j.sul * .08f : 0)).FirstOrDefault(); }
        if (prey == null) { if (dullT > 0 && dull != null && !dull.ice) dullT = 0; return Jiki(dt); } var d = prey.P - it.P; bool over = heat > Jumps || M.dam; if (prey.t.Tada && act < 0) { var q = Wi(dt); if (q != null) return q.Value; } else wiT = 0;
        // 뒤만 졸졸 따라 도는 걸 막음. 좀 쫓았으면 확 질주하고, 그래도 안 되면 딴 애한테 감
        dullT -= dt; burst -= dt; if (prey != tail) { tail = prey; tailT = 0; } else if (act < 0) tailT += dt * (d.magnitude < 5 ? 1 : .5f); if (tailT > 3 && burst < -4.5f && d.magnitude < 3.6f) { burst = 1.3f; Hae(it, "쫓기", .8f); } if (tailT > Mathf.Lerp(6, 10.5f, it.se.geup) && act < 0) { dull = prey; dullT = 5; tail = prey = null; pick = 0; Hae(it, "포기", 1); return none; }
        if (act >= 0)
        {
            act += dt; float WindT = Wind_; if (act < WindT) { a.wind = act / WindT; way = (prey.P + new Vector2(prey.t.vel.x, prey.t.vel.z) * (Lead * Mathf.Lerp(.75f, 1.25f, it.se.nun)) - it.P).normalized; return Run_(d, Pace * .85f); }
            a.wind = Mathf.MoveTowards(a.wind, 0, dt * 12); a.lunge = Mathf.MoveTowards(a.lunge, 1, dt * 14); if (!lunged) { lunged = true; Sfx.Play(ear, "hwak", .4f); ear.pitch = 1; }
            if (act < WindT + LungeT) { if (d.magnitude < Catch && Mathf.Abs(prey.t.transform.position.y - a.transform.position.y) < (prey.t.Tada ? 1.28f : prey.t.ground ? .95f : .42f) && !prey.ice) { Caught(prey); return none; } return Run_(way, LungeV, prey.t.Tada && prey.t.transform.position.y > .9f && act < WindT + .10f); }
            Il($"헛손질 {Name[it.id]} ↛ {Name[prey.id]}"); act = -1; stun = prey.ice ? .5f : MissT * Mathf.Lerp(1.2f, .85f, it.se.ppa); if (prey == me && !me.ice) { dodged++; Lv(.006f); breath = Mathf.Min(1, breath + .2f); Hae(it, "놓침", .9f); } prey = null; return none;
        }
        if (d.magnitude < Reach + Mathf.Lerp(-.18f, .26f, it.se.geup) && (prey.t.Tada || Clear(it.P, prey.P, true) || d.magnitude < 1.2f && Dah(it, prey)) && prey.safe < .2f) { act = 0; tailT = 0; burst = Mathf.Min(burst, 0); lunged = false; if (prey == me) aimed++; prey.react = Random.value < Heot(Mathf.Lerp(.26f, .06f, prey.se.nun)) ? 9 : Random.Range(.35f, 1.15f) - (prey.se.geop - .45f) * .5f; }      // 가끔 얼음을 못 외치는 애가 있음
        var to = Path(it.P, prey.P, over) - it.P; if (over && hop <= 0 && a.ground && !Clear(it.P, it.P + to.normalized * .62f)) hop = .5f; return Run_(to, Pace + (burst > 0 ? 1.5f : burst > -1.2f ? -.5f : 0), hop > .15f);
    }

    // 기구에 올라가서 손이 안 닿는 애. 밑에서 내려오라고 하고 다섯을 셈. 그래도 안 내려오면 그 애가 술래
    float wiT; int wiN; static readonly string[] Dasot = { "하나!", "둘!", "셋!", "넷!", "다섯!" };
    (Vector2, bool, bool, bool)? Wi(float dt)
    {
        float y = prey.t.transform.position.y, g = (prey.P - it.P).magnitude; bool top = y > (Gigu.sals.Count > 0 && (prey.P - F2(Gigu.sals[0].At(4.5f))).magnitude < 1.9f ? 1.80f : 1.05f); if (!top || prey.ice) { wiT = 0; return null; } if (g > 3.4f && wiT <= 0) return null; tailT = 0; var o = it.P - prey.P; if (o.magnitude < .1f) o = Vector2.up;
        wiT += dt; if (wiT - dt <= 0) { wiN = -1; Hae(it, "기구위", 1.5f); } int n = Mathf.FloorToInt((wiT - 1.7f) / .85f); if (n > wiN && n < 5) { wiN = n; Say(it, Dasot[n], .7f); } if (n >= 5) { wiT = 0; var k = prey; var by = it; Say(by, k == me ? "니가 술래!" : Name[k.id] + " 술래!", 1.2f); if (k.t.tam != null) k.t.Naeri(Vector3.zero); Swap(k, by); return (Vector2.zero, false, false, false); }
        // 도망갈 틈을 주고 한 발 떨어져서 서성거림
        var to = prey.P + (Vector2)(Quaternion.Euler(0, 0, Mathf.Sin(clock * .9f) * 40) * o.normalized) * 2.5f; if (map[Of(to).Item1, Of(to).Item2] > 0) to = it.P; return (to - it.P).magnitude < .25f ? (Vector2.zero, false, false, false) : Run_(Path(it.P, to, false) - it.P, 1.7f);
    }
    static Vector2 F2(Vector3 v) => new Vector2(v.x, v.z); float Wind_ => WindT * (it == null ? 1 : Mathf.Lerp(1.10f, .92f, it.se.geup));
    // 구석에 바짝 붙어서 길 찾기로는 막힌 칸이어도, 둘 사이에 벽이 없으면 손이 닿음
    static bool Dah(Kid a, Kid b) { var p = a.t.transform.position + Vector3.up * .6f; var d = b.t.transform.position + Vector3.up * .6f - p; foreach (var h in Physics.RaycastAll(p, d, d.magnitude, ~0, QueryTriggerInteraction.Ignore)) if (h.collider is not CharacterController) return false; return true; }

    // 쫓을 애가 없을 때(다 얼었거나, 방금 술래였던 애만 남았을 때). 서 있지 않고 언 애 앞을 왔다 갔다 하면서 누가 풀러 오나 지킴
    Vector2 jk; float jkT;
    (Vector2, bool, bool, bool) Jiki(float dt)
    {
        jkT -= dt; if (jkT <= 0 || (jk - it.P).magnitude < .3f)
        {
            jkT = Random.Range(.8f, 1.6f); var r = Free.OrderBy(k => (k.P - it.P).magnitude).FirstOrDefault(); var f = All.Where(k => k != it && k.ice).OrderBy(k => ((r ?? it).P - k.P).magnitude).FirstOrDefault(); Vector2 o; float a, far_;
            if (intro) { o = it.P - me.P; a = Random.Range(-34f, 34f); far_ = 4.3f; f = me; } else { o = f != null && r != null ? r.P - f.P : it.P; a = Random.Range(-75f, 75f); far_ = 1.55f; }      // 첫 장면에서는 나를 풀어 줄 때까지 저만치서 맴돎
            if (o.magnitude < .1f) o = Vector2.up; float c = Mathf.Cos(a * Mathf.Deg2Rad), s = Mathf.Sin(a * Mathf.Deg2Rad); o = o.normalized; jk = (f ?? it).P + new Vector2(o.x * c - o.y * s, o.x * s + o.y * c) * far_; if (map[Of(jk).Item1, Of(jk).Item2] > 0) jk = M.Hide(); if (intro && (jk - me.P).magnitude < 3.6f) jk = it.P;
        }
        return (jk - it.P).magnitude < .3f ? (Vector2.zero, false, false, false) : Run_(Path(it.P, jk, false) - it.P, 2.1f);
    }

    // ── 도망치는 애들. 가까이 오면 튀고, 코앞이면 얼음. 틈이 나면 언 애를 풀어 주러 감 ──
    (Vector2, bool, bool, bool) Flee(Kid k)
    {
        var none = (Vector2.zero, false, false, false); if (k.ice) return none; float dt = Time.deltaTime; var d = k.P - it.P; float g = d.magnitude; bool mine = it == me; if (mine && k.near_ < 0 && g < Mathf.Min(2.5f, M.hz * .38f)) k.near_ = Random.value < Heot(Mathf.Lerp(.20f, .06f, lv)) ? 9 : Random.Range(.02f, Mathf.Lerp(.42f, .25f, lv)); if (g > 3.2f) k.near_ = -1;
        if (st == St.Play && k.safe < 0 && k != ban) { if (!mine && prey == k && act > k.react * Wind_ || !mine && g < .75f && stun <= 0 || !mine && prey == k && k.se.geop > .8f && g < 2.1f && Random.value < dt * 1.6f) { Ice(k); return none; } if (mine && k.near_ >= 0 && stun <= 0) { if (g < 1.3f || !kids.Any(o => o != k && !o.ice && (o.P - me.P).magnitude < g)) if (act >= 0 || g < 1.1f || Vector2.Dot(new Vector2(me.t.vel.x, me.t.vel.z), d / g) > 1.6f) k.near_ -= dt; if (k.near_ < 0) { Ice(k); return none; } } }
        // 풀어 주러 가기. 내가 얼었으면 하나는 꼭 옴. 내가 술래일 땐 서로 더 잘 풀어 줌
        if (k.save != null && (!k.save.ice || g < 1.9f)) k.save = null; k.kind -= dt; if (k.save == null && k.kind < 0 && g > 2.6f) { k.kind = mine ? Random.Range(.3f, .9f) : Random.Range(.8f, 1.8f); var f = All.Where(q => q.ice && q.since > .8f && ((q.P - it.P).magnitude > Mathf.Lerp(1.6f, 3.0f, k.se.geop) || q.since > 4)).OrderBy(q => (q.P - k.P).magnitude).FirstOrDefault(q => kids.Count(o => o.save == q) < (story && q == me ? 2 : 1)); if (f != null && (f == me || Random.value < (mine ? .85f : Mathf.Lerp(.04f, .24f, k.se.som)))) k.save = f; }
        if (k.save != null) { if (k.save == me && k.say < -2) Hae(k, "구하러", .8f); return Run_(Path(k.P, k.save.P, false) - k.P, story && k.save == me ? 3.7f : 3.1f); }
        float fast = Mathf.Lerp(1, 1.14f, heat / Ramp); k.turnT -= dt; if (st == St.Count) return (k.home - k.P).magnitude < .35f ? none : Run_(Path(k.P, k.home, false) - k.P, 3.2f * k.pace + .3f);
        // 덕배랑 보라는 저를 안 쫓으면 그 자리에서 폴짝거리며 약을 올림. 그러다 진짜로 쫓김
        if (k.yakT > 0) { k.yakT -= dt; if (prey == k && g < 2.8f) k.yakT = 0; if (k.yakT > 0) return (-d.normalized * (k.yakT > .85f ? .12f : 0), false, false, k.t.ground && k.yakT < .8f && k.yakT > .25f); k.yak = Random.Range(7f, 13f); } else if (k.yak > 0) k.yak -= dt; else if (st == St.Play && !intro && prey != k && g > 3.1f && g < 7 && k.se.geop < .35f) { k.yakT = 1.05f; Hae(k, "약올림", 1); if (it != me && act < 0 && Random.value < .5f) { prey = k; pick = 1.6f; } }
        if (g < Mathf.Lerp(3.5f, 5.0f, k.se.geop))
        {
            if (k.turnT <= 0) { k.turnT = .16f; float top = -99; for (int i = 0; i < 16; i++) { float a = i * 22.5f * Mathf.Deg2Rad; var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); float s = 0; if (!Clear(k.P, k.P + v * .7f)) { if (!M.dam || !Clear(k.P, k.P + v * 1.1f, true)) continue; s -= .25f; } else if (!Clear(k.P, k.P + v * 1.7f)) s -= 1.2f; var e = k.P + v * 1.6f; s += (e - it.P).magnitude * 1.3f - .12f * e.magnitude + Vector2.Dot(v, k.go) * .5f; foreach (var o in kids) if (o != k && o != it) s -= Mathf.Clamp01((2.6f - (o.P - e).magnitude) / 1.6f) * 1.5f; if (s > top) { top = s; k.home = v; } } k.go = k.home; } k.neom -= dt; if (M.dam && k.neom <= 0 && k.t.ground && !Clear(k.P, k.P + k.go * .62f) && Clear(k.P, k.P + k.go * 1.1f, true)) k.neom = .5f; Mood(k, g < 3 ? 3 : 0); return Run_(k.go, 3.2f * k.pace * fast, k.neom > .15f);
        }
        Mood(k, 0); if (k.turnT <= 0) { k.turnT = Random.Range(1.2f, 3f); k.home = Random.value < .35f ? k.P : M.Hide(); if (map[Of(k.home).Item1, Of(k.home).Item2] > 0) k.home = k.P; } if ((k.home - k.P).magnitude < .4f) return none; return Run_(Path(k.P, k.home, false) - k.P, 1.9f);
    }

    // ── 화면 ──
    void Mood(Kid k, int m) { if (k.mood == m || k.face == null) return; k.mood = m; k.t.Face(k.face[m], m == 0 || m == 4 ? k.face[1] : null); }
    // 성격표대로 말함(Resources/Malssi/놀이/EolPan.txt). han은 나를 술래로 만든 애. 보라랑 덕배는 그 애부터 잡으러 감
    Kid han; bool Hae(Kid k, string when, float sec) { var s = Malssi.Get(Name[k.id], Gd && when == "쫓기" ? "도둑쫓기" : when, Kk ? "Kkok" : Gd ? "EolGyeong" : Jab ? "EolSul" : "EolPan"); if (s == "") return false; Say(k, s, Mathf.Max(sec, .55f + s.Length * .07f)); return true; }
    // 얼어 있는 애가 가끔 풀어 달라고 부름
    float burT = 5; void Bureum_(float dt) { burT -= dt; if (burT > 0) return; var l = kids.Where(k => k.ice && !k.eol.Busy && k.since > 3 && k.say < 0).ToArray(); if (l.Length == 0) { burT = 1; return; } burT = Random.Range(4f, 7f); Hae(l[Random.Range(0, l.Length)], "언채로", 1.2f); }
    static string Pick(params string[] s) => s[Random.Range(0, s.Length)]; void Say(Kid k, string s, float sec) { k.word = s; k.say = sec; if (story) IySay(k, s, sec); } void Pop(Vector3 at, string s, Color c, float big) => pops.Add((at + Vector3.up * .2f, s, c, Real.Now, big));
    float high_, inA;
    LineRenderer[] ring; void Rings()
    {
        if (ring == null) { ring = new LineRenderer[2]; for (int i = 0; i < 2; i++) { var g = new GameObject("고리"); g.transform.rotation = Quaternion.Euler(90, 0, 0); var r = ring[i] = g.AddComponent<LineRenderer>(); r.sharedMaterial = new Material(line); r.alignment = LineAlignment.TransformZ; r.widthMultiplier = i == 0 ? .05f : .06f; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; } }
        void Draw(LineRenderer r, Vector3 c, float rad, float part, Color col) { c.y = M.Lift(new Vector2(c.x, c.z)) is var y0 && c.y > y0 - .3f ? y0 : 0; int n = Mathf.CeilToInt(40 * part); r.enabled = n > 1; if (n < 2) return; r.positionCount = n + 1; r.sharedMaterial.SetColor("_BaseColor", col); for (int i = 0; i <= n; i++) { float a = i / 40f * 6.2832f + 1.57f; r.SetPosition(i, new Vector3(c.x + Mathf.Cos(a) * rad, Mathf.Max(c.y, M.plats.Length > 0 && M.Lift(new Vector2(c.x + Mathf.Cos(a) * rad, c.z + Mathf.Sin(a) * rad)) is var y1 && y1 < c.y + .4f ? y1 : 0) + .03f, c.z + Mathf.Sin(a) * rad)); } }
        Draw(ring[0], me.t.transform.position, .36f, breath >= 1 || me.ice ? 0 : breath, me.t.tired ? new Color(.95f, .3f, .2f) : Color.white); if (it != null) Draw(ring[1], it.t.transform.position, .46f, 1, new Color(.92f, .18f, .12f)); else ring[1].enabled = false;
    }

    GUIStyle g0; static Font font; void Text(Rect r, string s, float size, Color c, TextAnchor a = TextAnchor.MiddleCenter)
    {
        if (g0 == null) { if (!font) font = story && IyArt.One.ttf ? IyArt.One.ttf : Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic Bold", "Malgun Gothic" }, 40); g0 = new GUIStyle(GUI.skin.label) { font = font, fontStyle = FontStyle.Bold, wordWrap = false, clipping = TextClipping.Overflow }; } g0.fontSize = Mathf.Max(8, (int)(size * Screen.height / 720)); g0.alignment = a; float o = Mathf.Max(1, g0.fontSize / 16f);
        g0.normal.textColor = new Color(.08f, .06f, .05f, c.a * .85f); for (int i = 0; i < 8; i++) { float q = i * .785f; GUI.Label(new Rect(r.x + Mathf.Cos(q) * o, r.y + Mathf.Sin(q) * o, r.width, r.height), s, g0); } g0.normal.textColor = c; GUI.Label(r, s, g0);
    }
    // 화면 밖에 있으면 가장자리에 화살표
    void Edge(Vector3 at, string s, Color c, float size)
    {
        var v = cam.WorldToViewportPoint(at); if (v.z > 0 && v.x > .02f && v.x < .98f && v.y > .02f && v.y < .98f) return; var d = new Vector2(v.x - .5f, v.y - .5f); if (v.z < 0) d = -d; d.Normalize(); float w = Screen.width, h = Screen.height, k = Mathf.Min(.46f * w / Mathf.Max(.001f, Mathf.Abs(d.x)), .43f * h / Mathf.Max(.001f, Mathf.Abs(d.y))); var p = new Vector2(w / 2 + d.x * k, h / 2 - d.y * k); if (Jab) p.y = Mathf.Clamp(p.y, h * .22f, h * .83f);      // 시계랑 단추 안내를 안 덮게
        var m = GUI.matrix; GUIUtility.RotateAroundPivot(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, p); Text(new Rect(p.x - 100, p.y - 50, 200, 100), "▲", size, c); GUI.matrix = m; Text(new Rect(p.x - d.x * size * 1.3f - 100, p.y + d.y * size * 1.3f - 50, 200, 100), s, size * .7f, c);
    }
    readonly List<Rect> placed = new List<Rect>();
    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || me == null) return; float w = Screen.width, h = Screen.height; if (Kk) { KkGui(w, h); return; } if (Jab) { JGui(w, h); return; } if (geori && Iyagi.one.ui.DarkNow > .6f) return; if (story && !geori) { IyGui(w, h); return; } Rect Up(Kid k, float up) { var v = cam.WorldToScreenPoint(k.Head); return v.z > 0 ? new Rect(v.x - 250, h - v.y - 40 - up * h / 720, 500, 40) : new Rect(-999, -999, 1, 1); }
        if (Nol) { NolGui(w, h); return; } if (Oj && st is not (St.None or St.Rps)) { OjGui(w, h); return; } if (Sum && st is not (St.None or St.Rps)) { SumGui(w, h); return; }
        placed.Clear(); Rect Free_(Rect a, string word, float size) { float u = h / 720, wide = word.Length * size * u * .95f; var b = new Rect(a.center.x - wide / 2, a.y, wide, size * 1.35f * u); for (int i = 0; i < 6; i++) { int j = placed.FindIndex(q => q.Overlaps(b)); if (j < 0) break; b.y = placed[j].y - b.height - 1; } b.y = Mathf.Max(b.y, h * .165f); placed.Add(b); a.y = b.y; a.height = b.height; return a; }
        if (!story) foreach (var k in All.OrderBy(k => k != me)) if (k.say > 0 && k.word != null) Text(Free_(Up(k, k == it && k != me ? 34 : k.ice ? 14 : 0), k.word, 26), k.word, k == me || k == it ? 26 : 23, k == it ? Red : k.ice ? Cold : Color.white);
        if (st == St.Play && it != me && act >= 0 && act < WindT + .08f) Text(Up(it, 30), "!", prey == me ? 58 : 34, Red); if (st == St.Play) foreach (var k in kids) if (k.ice && it != me && k.say <= 0 && k.since > 1.5f && Mathf.Repeat(k.since + k.id * 5, 3.2f) < 1.1f) Text(Up(k, 14), Pick2(k), 19, Cold);
        if (st == St.Play || st == St.Count) { if (it != me) { Edge(it.t.transform.position + Vector3.up * .6f, "술래", Red, prey == me ? 34 : 24); foreach (var k in kids) if (k.ice) Edge(k.t.transform.position + Vector3.up * .6f, "땡", Cold, 20); } else foreach (var k in Free.OrderBy(k => (k.P - me.P).magnitude).Take(2)) Edge(k.t.transform.position + Vector3.up * .6f, Name[k.id], Color.white, 22); }
        for (int i = pops.Count - 1; i >= 0; i--) { var p = pops[i]; float a = (Real.Now - p.born) / .9f; if (a >= 1) { pops.RemoveAt(i); continue; } var v = cam.WorldToScreenPoint(p.at + Vector3.up * (.34f + .5f * (1 - (1 - a) * (1 - a)))); if (v.z > 0) Text(new Rect(v.x - 200, Mathf.Max(h * .17f, h - v.y - 40), 400, 80), p.s, 34 * p.big * (1 + .5f * Mathf.Exp(-a * 18)), new Color(p.c.r, p.c.g, p.c.b, Mathf.Clamp01((1 - a) * 3))); }
        if (st != St.Over && st != St.Rps)
        {
            Text(new Rect(0, h * .03f, w, h * .09f), score.ToString(), 52, Color.white); if (best > 0) Text(new Rect(0, h * .03f, w * .97f, h * .05f), "최고 " + best, 18, new Color(1, 1, 1, .8f), TextAnchor.MiddleRight);
            if (st == St.Play) { bool mine = it == me; Text(new Rect(0, h * .115f, w, h * .05f), mine ? $"안 언 애 {Free.Count()}명" : me.ice ? "움직이면 술래" : "다음 땡 +" + Mathf.Min(chain + 1, 5), 20, mine ? Red : me.ice ? Cold : chain > 0 ? Gold : new Color(1, 1, 1, .8f)); }
        }
        if (st is St.Play or St.Count or St.Won) { float to = Mathf.Max(0, Len - heat); int n = Mathf.CeilToInt(to); bool soon = to < 10; Text(new Rect(w * .03f, h * .03f, w * .3f, h * .07f), $"{n / 60}:{n % 60:00}", soon ? 34 + 8 * Mathf.Repeat(to, 1) : 26, soon ? Red : Color.white, TextAnchor.MiddleLeft); }
        float b = (Real.Now - bigAt) / 1.3f; if (b < 1) Text(new Rect(0, h * .24f, w, h * .16f), big, 54 * (1 + .4f * Mathf.Exp(-b * 16)), new Color(bigC.r, bigC.g, bigC.b, Mathf.Clamp01((1 - b) * 4)));
        if (st == St.Rps) { Text(new Rect(0, h * .05f, w, h * .09f), Oj ? "오징어" : Sum ? "숨바꼭질" : geori ? "얼음땡" : M.name, 40, Color.white); if (best > 0) Text(new Rect(0, h * .13f, w, h * .05f), "최고 " + best, 20, Gold); if (!Sum && !Oj && !story && heat == 0 && score == 0) Text(new Rect(0, h * .91f, w, h * .05f), "Tab  다른 데서 하기", 18, new Color(1, 1, 1, .85f)); }
        if (st == St.Rps && shown <= 0) Text(new Rect(0, h * .84f, w, h * .06f), "1  가위        2  바위        3  보", 30, Color.white);
        if (st == St.Play || st == St.Count) { bool mine = it == me; int now = mine ? 2 : me.ice ? 3 : 1; if (now != tipOf) { tipOf = now; tipAt = Real.Now; tips[now]++; } float a = tips[now] > 2 ? 0 : Mathf.Clamp01(7 - (Real.Now - tipAt)); if (a > 0) { string s1 = now == 1 ? "얼어 있는 친구한테 닿으면 땡" : now == 2 ? "하나 잡으면 술래가 넘어감. 다 얼리면 +" + All10 : "친구가 땡 해 줄 때까지 꼼짝 마", s2 = now == 1 ? "왼쪽 단추  얼음!      Shift  빨리 뛰기      Space  " + (Gigu.Any ? "넘기, 매달리기" : "낮은 담 넘기") : now == 2 ? "왼쪽 단추  덮쳐서 잡기      Shift  빨리 뛰기" : ""; Text(new Rect(0, h * .82f, w, h * .05f), s1, 23, new Color(1, 1, 1, a)); Text(new Rect(0, h * .87f, w, h * .05f), s2, 19, new Color(1, 1, 1, a)); } }
        if (st == St.Over && hold > .6f) { GUI.color = new Color(0, 0, 0, .45f); GUI.DrawTexture(new Rect(0, h * .56f, w, h * .42f), Texture2D.whiteTexture); GUI.color = Color.white; Text(new Rect(0, h * .57f, w, h * .07f), call, 26, Gold); Text(new Rect(0, h * .64f, w, h * .15f), score + "점", 72, newBest ? Gold : Color.white); Text(new Rect(0, h * .80f, w, h * .05f), newBest ? "최고 기록!" : "최고 " + best, 22, newBest ? Gold : new Color(1, 1, 1, .85f)); if (!story) Text(new Rect(0, h * .88f, w, h * .05f), stay || EolMap.All.Length < 2 ? "아무 데나 누르면 한 판 더" : $"아무 데나 누르면 {EolMap.All[(place + 1) % EolMap.All.Length].name}에서 한 판 더", 19, Color.white); }
    }
    int tipOf; float tipAt; readonly int[] tips = new int[4]; static string Pick2(Kid k) => k.id % 2 == 0 ? "땡!" : "나 땡!";

    // ── 시험 손. 언 애한테 가되 술래가 가까우면 비켜 가고, 덮치려 하면 솜씨만큼 꺾거나 얼음. 술래면 가까운 애를 덮침 ──
    float skill, botT; Vector2 botD; bool dodge, iced;
    NolAe ol; static string olN; (Vector2, bool, bool, bool)? Ol() { if (olN == null) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-wi"); olN = i > 0 ? a[i + 1] : ""; } if (olN == "" || !Gigu.Any || it == me || st != St.Play) return null; if (ol == null || !NolAe.aes.Contains(ol)) { NolAe.Jja(); ol = new NolAe(me.t, (p, q) => Path(p, q, false), null) { pin = olN }; } return ol.Bot(); }      // 시험. -wi 놀거리 이름이면 기구에 올라가서 버팀
    (Vector2, bool, bool, bool) Bot()
    {
        { var q = Ol(); if (q != null) return q.Value; }
        var none = (Vector2.zero, false, false, false); if (Oj) return none; if (Kk) return KkMind(me); if (Jab) return JBot(); if (Sum) return SumBot(); if (it == null || st != St.Play && st != St.Count || me.ice) return none; float dt = Time.deltaTime; botT -= dt;
        if (it == me) { var q = Free.Where(k => k != ban).OrderBy(k => (k.P - me.P).magnitude).FirstOrDefault(); if (q == null) return none; float r = (q.P - me.P).magnitude; if (r < Mathf.Lerp(1.2f, 1.9f, skill) && act < 0 && stun <= 0) pressed = true; return (Path(me.P, q.P, false) is var o && (o - me.P).sqrMagnitude > .01f ? (o - me.P).normalized : Vector2.zero, r < 4, false, false); }
        var d = me.P - it.P; float g = d.magnitude; if (act < 0 || prey != me) { dodge = Random.value < skill; iced = Random.value < .5f; }
        if (prey == me && act > WindT + Mathf.Lerp(.10f, .0f, skill) && dodge) { if (iced && Free.Count() > 1) pressed = true; var side = Vector2.Perpendicular(d.normalized); if (Vector2.Dot(side, new Vector2(me.t.vel.x, me.t.vel.z)) > 0) side = -side; if (!Clear(me.P, me.P + side)) side = -side; botD = side; return (botD, true, false, false); }
        if (botT <= 0) { botT = .12f; var f = kids.Where(k => k.ice).OrderBy(k => (k.P - me.P).magnitude + Mathf.Max(0, 3 - (k.P - it.P).magnitude) * 2).FirstOrDefault(); var want = f != null ? (Path(me.P, f.P, false) - me.P).normalized : (g < 4.5f ? d.normalized : Vector2.zero); float top = -99; var bestD = Vector2.zero; for (int i = 0; i < 16; i++) { float a = i * 22.5f * Mathf.Deg2Rad; var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); if (!Clear(me.P, me.P + v * .7f)) continue; float s = Vector2.Dot(v, want) * 1.1f + Vector2.Dot(v, d.normalized) * Mathf.Clamp01((3.2f - g) / 1.6f) * (stun > 0 ? .3f : 1.6f); if (!Clear(me.P, me.P + v * 1.6f)) s -= .4f; if (s > top) { top = s; bestD = v; } } botD = want == Vector2.zero ? want : bestD; }
        return (botD, g < Mathf.Lerp(1.4f, 2.6f, skill) && breath > .1f, false, false);
    }
    IEnumerator Film(string dir, float sec, int every)
    {
        bool close = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-close") > 0; float filmed = 0, thaw = 0; Directory.CreateDirectory(dir); Real.Cap(1 / 60f); Application.targetFrameRate = -1; foreach (var c in new[] { Eoleum.Froze, Eoleum.Split, Eoleum.Broke }) { var q = new float[c.samples * c.channels]; c.GetData(q, 0); log += $"[소리] {c.name} 제일 큰 {q.Max(x => Mathf.Abs(x)):0.00} 평균 {Mathf.Sqrt(q.Average(x => x * x)):0.000} 넘침 {q.Count(x => Mathf.Abs(x) > .99f)}\n"; } if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-hands") > 0) StartCoroutine(Hands()); bool win = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-win") > 0; int n = 0; float s0 = 0; while (s0 < sec) { if (Application.isBatchMode) yield return null; else yield return new WaitForEndOfFrame(); s0 += 1 / 60f; if ((int)(s0 * 60) % 600 == 0) Save(); if (win && it != null) { if (st == St.Count) it = me; else if (st == St.Play && it == me && wins == 0) { act = -1; stun = 1; foreach (var k in kids) Ice(k); } } thaw = All.Any(k => k.eol.Busy) ? .8f : kids.Any(k => k.ice && k.since < .3f) ? .25f : thaw - 1 / 60f; filmed = prey == me && act >= 0 ? .9f : filmed - 1 / 60f; if (n == 200 && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-top") > 0) { fc.enabled = false; cam.transform.SetPositionAndRotation(new Vector3(0, M.hz * 2.5f, -M.hz * .9f), Quaternion.Euler(70, 0, 0)); foreach (var x in M.things) x.b = new Bounds(Vector3.up * 500, Vector3.one); } fc.yaw = Mathf.LerpAngle(fc.yaw, me.t.vel.magnitude > 1 ? Mathf.Atan2(me.t.vel.x, me.t.vel.z) * Mathf.Rad2Deg : fc.yaw, .02f); if (every > 0 && n % every == 0 && (!close || prey == me && act >= 0 || filmed > 0 || thaw > 0)) { var tex = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes($"{dir}/e_{n / every:0000}.jpg", tex.EncodeToJPG(86)); Destroy(tex); } n++; }
        Save(); Application.Quit(); void Save() => File.WriteAllText(dir + "/log.txt", log + $"\n[끝] {st} {t:0.0}초 {score}점\n");
    }
    // 진짜 자판이랑 마우스로 해 보기. 가위바위보 1~3, 화면 방향대로 W A S D, Shift, Space, 왼쪽 단추. 뭘 누르는지는 시험 손이 고름
    IEnumerator Hands()
    {
        Application.runInBackground = true; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; var kb = InputSystem.AddDevice<Keyboard>(); var ms = InputSystem.AddDevice<Mouse>(); auto = false; me.t.bot = null; me.t.cam = cam.transform; bool was = false;
        while (true)
        {
            var ks = new KeyboardState(); var m = new MouseState(); bool tick = Time.frameCount % 20 < 3; if (st == St.Rps) { if (tick) ks.Set(Key.Digit1 + Random.Range(0, 3), true); } else if (st == St.Over) { if (tick) m = m.WithButton(MouseButton.Left); }
            else if (Oj) OjHands(ref ks, ref m); else { pressed = false; var (v, run, _, _) = Bot(); if (pressed && !was) m = m.WithButton(MouseButton.Left); was = pressed; pressed = false; var f = new Vector2(cam.transform.forward.x, cam.transform.forward.z).normalized; float y = Vector2.Dot(v, f), x = Vector2.Dot(v, new Vector2(f.y, -f.x)); ks.Set(Key.W, y > .38f); ks.Set(Key.S, y < -.38f); ks.Set(Key.D, x > .38f); ks.Set(Key.A, x < -.38f); ks.Set(Key.LeftShift, run); ks.Set(Key.Space, Time.frameCount % 240 < 4); }
            if (Sum && st == St.Count && it == me && left < 6 && left > 2.5f) m = m.WithButton(MouseButton.Left);
            InputSystem.QueueStateEvent(kb, ks); InputSystem.QueueStateEvent(ms, m); yield return null;
        }
    }
}
#endif
