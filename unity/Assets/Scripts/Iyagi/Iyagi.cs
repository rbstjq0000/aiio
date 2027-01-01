using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

// 이야기 돌리기. 대본(Resources/Iyagi/01.txt…)을 한 줄씩 읽어서 사람을 세우고 말하게 하고 놀이를 붙임. 쓰는 법은 docs/이야기틀.md
// 이야기 글은 여기에 안 적음. 켜지는 건 IYAGI로 뽑은 파일이거나 -iyagi를 붙였을 때만
public partial class Iyagi : MonoBehaviour
{
    public static Iyagi one; public static bool game; public static Baeu me; public static readonly List<Baeu> All = new List<Baeu>(); public static bool bot, fast; public static float skill = .6f; public static bool son; public static bool gil => bot && !son; public static Vector3 aim; public static int aimF; public static void Aim(Vector3 p)
    {
#if MAKCHA_TEST
        p = GutTest.ga ?? p;
#endif
        aim = p; aimF = Time.frameCount;
    } public bool can_; public bool Mine => free; public bool Manjim => free && !gil && boy && boy.walk.busy && !Jikjeop;      // son은 시험이라도 걷기, E, 고르기를 진짜 자판으로. aim은 지금 갈 데, can_은 눌러서 말을 넘길 수 있을 때. bot은 시험(저절로 넘기고 걷고 둠)
    public IyUi ui; public IyCam eye; public Toucher boy; public string scene = "", file = "", label = ""; public readonly Dictionary<string, string> var = new Dictionary<string, string>(); readonly Dictionary<string, Vector3> voice = new Dictionary<string, Vector3>(); readonly Dictionary<string, int> met = new Dictionary<string, int>();
    string[] lines = new string[0]; readonly Dictionary<string, int> at = new Dictionary<string, int>(); readonly Stack<int> back = new Stack<int>(); int pc; public string Where_ => scene; public string Where => $"{file}:{pc}"; bool free, quiet_, black; AudioSource ear, mouth; readonly List<Baeu> pending = new List<Baeu>(); Baeu last, before;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        bool on = false;
#if IYAGI
        on = true;
#endif
        foreach (var a in System.Environment.GetCommandLineArgs()) on |= a == "-iyagi";
#if MAKCHA_TEST || DEVELOPMENT_BUILD
        foreach (var a in System.Environment.GetCommandLineArgs()) if (a == "-matdae" || a == "-ddaktest" || a == "-walktest") on = false;      // 장소, 놀이만 시험할 땐 이야기를 안 켬
#endif
        if (!on || !Resources.Load<TextAsset>("Iyagi/01")) return; one = new GameObject("이야기").AddComponent<Iyagi>(); DontDestroyOnLoad(one.gameObject); FolkAnim.real = true;
    }

    void Awake() { ui = IyUi.Make(transform); eye = gameObject.AddComponent<IyCam>(); gameObject.AddComponent<IyJjik>(); Voice.eopsi = true; ear = Src(); mouth = Src(); ui.DarkCut(true); black = true; FollowCam.thin = Nunal.Far; FollowCam.tight = p => Nunal.Near(p, .26f); }
    AudioSource Src() { var a = gameObject.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 0; return a; }
    IEnumerator Start()
    {
        yield return null; yield return null;
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        if (IyTest.On && ieo) { ieo = false; var (f0, a0) = Restore(); yield return Run(f0, a0); yield break; }
        if (IyTest.On) { yield return IyTest.Run(this); yield break; }
#endif
        if (ieo) { ieo = false; var (f, a) = Restore(); yield return Run(f, a); file = ""; }
        while (true) { yield return Cover(); file = ""; }
    }

    // ── 대본 ──
    static string Daebon(string f)
    {
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        if (bot && IyTest.Text(f) is string s) return s;
#endif
        var t = Resources.Load<TextAsset>("Iyagi/" + f); return t ? t.text : null;
    }
    public bool Load(string f) { var t = Daebon(f); if (t == null) { Note("대본 없음 " + f); return false; } file = f; lines = t.Replace("\r", "").Split('\n'); at.Clear(); for (int i = 0; i < lines.Length; i++) { lines[i] = lines[i].Trim(); if (lines[i].StartsWith("==")) at[lines[i].Substring(2).Trim()] = i; } if (!System.Array.Exists(lines, x => x.StartsWith("@노래 "))) IyNorae.Kkeum(); return true; }      // 노래를 안 적은 날은 장소마다 나오던 대로
    public IEnumerator Run(string f, string l, string until = null)
    {
        if (!Load(f)) yield break; pc = l != "" && at.TryGetValue(l, out int i) ? i : 0; back.Clear(); over = false; fresh = true; for (int j = pc - 1; j >= 0; j--) if (lines[j].StartsWith("@노래 ")) { Do(lines[j].Substring(1)); break; }      // 도중부터 하면 그때 나오던 노래부터
        while (!over && pc < lines.Length)
        {
            var s = lines[pc++]; if (s == "" || s[0] == '#' || s[0] == '|') continue; if (s.StartsWith("==")) { label = s.Substring(2).Trim(); Saw(label); if (label == until || file + ":" + label == until) yield break; continue; }
            if (s[0] == '@') { var c = s.Substring(1); if (!c.StartsWith("걸어") && pending.Count > 0) yield return Arrive(); var e = Do(c); if (e != null) yield return e; } else { if (pending.Count > 0) yield return Arrive(); yield return Speak(s); }
        }
    }
    bool over; IEnumerator Arrive() { for (float t = 0; t < 12; t += Time.deltaTime) { bool go = false; foreach (var b in pending) go |= b && b.isActiveAndEnabled && (b.Going || ins.Contains(b)); if (!go) break; yield return null; } pending.Clear(); }
    void Jump(string l) { if (at.TryGetValue(l, out int i)) { pc = i + 1; Saw(l); } else Note("라벨 없음 " + l); }
    // 시험이 지나간 토막을 적어 둠. 한 번도 안 지나간 데를 찾으려고
    void Saw(string l)
    {
#if MAKCHA_TEST
        if (bot) IyTest.Saw(file + ":" + l);
#endif
    }
    // 놀이가 도는 중에 대본 한 토막을 빌려 씀. 다음 "=="나 "@되돌아"에서 끝나고, 보던 자리는 그대로 둠. 단추로 말을 못 넘김(놀이 단추랑 겹쳐서)
    [System.NonSerialized] public bool parting; public bool Lab(string l) => !string.IsNullOrEmpty(l) && at.ContainsKey(l);
    public IEnumerator Part(string l)
    {
        while (parting) yield return null; if (!Lab(l)) yield break; parting = true; Saw(l); int keep = pc; pc = at[l] + 1; while (pc < lines.Length)
        {
            var s = lines[pc++]; if (s == "" || s[0] == '#' || s[0] == '|') continue; if (s.StartsWith("==") || s.StartsWith("@되돌아")) break; var e = s[0] == '@' ? Do(s.Substring(1)) : Speak(s); if (e != null) yield return e;
        }
        pc = keep; parting = false;
    }
    public static int odd; public static void Note(string s) { if (s.StartsWith("모르는") || s.Contains("없음") || s.StartsWith("못 ")) odd++; Debug.Log("[이야기] " + s); }

    public float N(string k) => var.TryGetValue(k, out var v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out float f) ? f : 0; public void Set(string k, float v) => var[k] = v.ToString(CultureInfo.InvariantCulture);
    static float F(string s) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float f) ? f : 0; static bool Num(string s) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
    string Fill(string s) { int i; while ((i = s.IndexOf('{')) >= 0) { int j = s.IndexOf('}', i); if (j < 0) break; var k = s.Substring(i + 1, j - i - 1); s = s.Substring(0, i) + (k.StartsWith("값:") ? Won_((int)N(k.Substring(2))) : k.StartsWith("수:") ? Su_((int)N(k.Substring(2))) : k.StartsWith("한:") ? Won_((int)N(k.Substring(2))).Replace(" 원", "").Replace("원", "").Trim() : float.TryParse(var.TryGetValue(k, out var v) ? v : "0", NumberStyles.Float, CultureInfo.InvariantCulture, out float f) && !(v != null && v.Length > 0 && char.IsLetter(v[0])) ? ((int)f).ToString("#,0") : v) + s.Substring(j + 1); } return s; }
    static string Raw(string s) => s.Replace(",", "");

    // ── 말 ──
    static readonly Dictionary<string, string> Title = new Dictionary<string, string> { { "문구점", "문방구 아저씨" }, { "오락실", "오락실 아저씨" }, { "병아리아저씨", "병아리 아저씨" }, { "보라엄마", "보라 엄마" }, { "동수엄마", "동수 엄마" }, { "덕배엄마", "덕배 엄마" }, { "덕배밖", "덕배" }, { "엄마티", "엄마" }, { "할머니", "슈퍼 할머니" }, { "밖에서", "" }, { "작은형", "형" }, { "큰형", "큰 형" }, { "사장님", "피시방 사장님" }, { "삼촌", "동수 삼촌" }, { "아줌마", "아래층 아줌마" }, { "우비", "" } };
    static string Name(string n) => Title.TryGetValue(n, out var t) ? t : n.EndsWith("밖") ? n.Substring(0, n.Length - 1) : n;
    static int Mood(string s) => s switch { "보통" => 0, "눈감음" => 1, "웃음" => 2, "깜짝" => 3, "시무룩" => 4, "노려봄" => 5, "기합" => 6, _ => -1 };
    public Baeu Find(string n) { if (n == "나") return me; foreach (var b in All) if (b && b.who == n) return b; if (n == "엄마") return Find("엄마티"); return null; }
    public static float Read(string s) => (.85f + s.Length * .082f) * Seoljeong.mal;

    IEnumerator Speak(string s)
    {
        int i = s.IndexOf(": "); if (i < 0 && s.EndsWith(":")) i = s.Length - 1; if (i < 0) { Note("못 읽음 " + s); yield break; } var head = s.Substring(0, i); var words = Fill(s.Substring(Mathf.Min(s.Length, i + 2))); bool phone = head.EndsWith("~전화"); if (phone) head = head.Substring(0, head.Length - 3); string how = ""; int p = head.IndexOf('('); if (p > 0) { int q = head.IndexOf(')'); how = head.Substring(p + 1, q - p - 1); head = head.Substring(0, p) + head.Substring(q + 1); }
        bool pass = head.EndsWith("~"), alone = head.EndsWith("*"); head = head.TrimEnd('~', '*'); next = Peek(); yield return Talk_(head, words, how, pass, alone, phone); next = "";
    }
    // 바로 다음에 말할 사람. 말하는 애는 그 사람을 보고 말함
    string next = ""; Vector3? heard; string Peek()
    {
        for (int i = pc; i < lines.Length && i < pc + 5; i++) { var s = lines[i]; if (s == "" || s[0] is '#' or '|') continue; if (s[0] == '@') { foreach (var q in new[] { "@어둡게", "@장면", "@고르기", "@가 ", "@저장", "@만약" }) if (s.StartsWith(q)) return ""; continue; } if (s.StartsWith("==")) break; int k = s.IndexOf(": "); if (k < 0) break; var h = s.Substring(0, k); if (h.EndsWith("~전화")) break; int p = h.IndexOf('('); if (p > 0) h = h.Substring(0, p); return h.TrimEnd('~', '*'); } return "";
    }
    public IEnumerator Talk_(string n, string s, string how = "", bool pass = false, bool alone = false, bool phone = false)
    {
        float sec = Read(s), high = Baeu.Pitch(n); said++; lineT += sec; malT = Time.unscaledTime + sec + 1.2f; IyJjik.Mal(n, s);
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        if (bot) IyTest.Line(this, n, s);
#endif
        if (desk) { yield return Deskmal(n, s); yield break; } if (n == "나" && N("어른") > 0) high = .72f;
        if (black) { ui.Line(Name(n), s, sec + .25f); float v0 = Voice.Say(mouth, s, high, n == "밖에서" ? .05f : .16f); yield return Nungi(Mathf.Max(sec, v0 + .15f)); yield break; }
        var b = phone ? null : Find(n); int kind = phone ? 4 : alone ? 1 : quiet_ ? 2 : how.Contains("기합") && s.Length < 26 || s.EndsWith("!") && s.Length <= 9 ? 3 : 0; met.TryGetValue(n, out int m); met[n] = m + 1; string tag = phone ? Name(n) : b ? m < 2 && n != "나" && !alone ? Name(n) : "" : Name(n);
        if (b)
        {
            int mood = -1; string pose = ""; foreach (var q in how.Split(',')) { var w = q.Trim(); if (w == "") continue; int k = Mood(w); if (k >= 0) mood = k; else pose = w; } if (!alone || mood >= 0) b.Face(mood >= 0 ? mood : b.mood0); if (pose != "") b.Do(pose, sec + .35f);
            if (b.jit) b.jit.soft = quiet_; float v = alone ? 0 : b.Say(s, quiet_ ? .10f : kind == 3 ? .30f : .22f); if (!free || !pass) { sec = Mathf.Max(sec, v + .15f); } if (last != b) { before = last; last = b; } Watch(b, alone); if (!alone) Deutgi(b, s, Mathf.Max(v, .4f)); if (!alone && !free) eye.Line(b); if (gum && b == me) { if (kind == 3) ui.Tell(null, s, 3, sec + .12f, tag, GumMal); else ui.Tell(b.head, s, 1, sec + .12f, tag); } else ui.Tell(b.head ? b.head : b.transform, s, kind, sec + .12f, tag);
        }
        else { var o = voice.TryGetValue(n, out var vp) ? vp : me ? me.Top : Vector3.zero; if (!phone && voice.ContainsKey(n)) heard = o; var v = phone ? Voice.Say(mouth, s, high, .12f) : Voice.Say(mouth, s, high, .15f); sec = Mathf.Max(sec, v + .15f); if (phone) ui.Tell(null, s, 4, sec + .12f, tag, (tong ? tong : me).Top); else { ui.Tell(null, s, kind, sec + .12f, tag, o); foreach (var x in All) if (x && x.body == "" && !x.Going && (o - x.transform.position).sqrMagnitude < 90) x.Look(o); } }
        if (pass) { yield return Wait(.12f, false); passed = Time.unscaledTime + sec; yield break; } yield return Nungi(sec);
    }
    Baeu tong; [System.NonSerialized] public int said; [System.NonSerialized] public float lineT; float passed; public bool Malhaneun => said > 0 && Time.unscaledTime < malT; float malT;
    // 말하는 사람을 봄. 많이 돌아서 있으면 몸도 조금 돌림
    void Watch(Baeu s, bool alone)
    {
        if (alone) return; foreach (var b in All)
        {
            if (!b || b == s || !b.isActiveAndEnabled || b.pinned) continue; if ((b.transform.position - s.transform.position).sqrMagnitude > 64) continue; b.Look(s); if (free || b.Going || b.follow || b.body != "") continue; var d = s.transform.position - b.transform.position; d.y = 0; if (d.sqrMagnitude < .04f) continue; float a = Vector3.SignedAngle(b.transform.forward, d, Vector3.up); if (Mathf.Abs(a) > 74) b.Turn(b.transform.eulerAngles.y + a - Mathf.Sign(a) * 32);
        }
        if (s.pinned) { heard = null; return; } var nb = next != "" && next != s.who ? Find(next) : null; Vector3? vo = !nb && next != "" && voice.TryGetValue(next, out var vp) ? vp : heard; heard = null;
        if (!(nb && nb != s && nb.isActiveAndEnabled) && vo is Vector3 o) { s.Look(o); if (!free && !s.Going && !s.follow && s.body == "") { var d = o - s.transform.position; d.y = 0; float a = Vector3.SignedAngle(s.transform.forward, d, Vector3.up); if (d.sqrMagnitude > .04f && Mathf.Abs(a) > 50) s.Turn(s.transform.eulerAngles.y + a - Mathf.Sign(a) * 18); } return; }
        var to = nb && nb != s && nb.isActiveAndEnabled ? nb : before && before != s && before.isActiveAndEnabled ? before : s != me ? me : null; if (to) { s.Look(to); if (!free && !s.Going && !s.follow && s.body == "") { var d = to.transform.position - s.transform.position; d.y = 0; float a = Vector3.SignedAngle(s.transform.forward, d, Vector3.up); if (d.sqrMagnitude > .04f && Mathf.Abs(a) > 66) s.Turn(s.transform.eulerAngles.y + a - Mathf.Sign(a) * 26); } }
    }
    // 말하는 애는 듣는 애 쪽으로 손짓하고, 듣는 애들은 조금 있다가 끄덕임. 걸으면서면 앞장선 애가 가끔 뒤돌아 걸음
    void Deutgi(Baeu s, string w, float sec)
    {
        if (s.jit) s.jit.To(s.see ? s.see.Top : s.spot); var p = s.transform.position; foreach (var b in All) if (b && b != s && b.jit && b.see == s && b.isActiveAndEnabled && (b.transform.position - p).sqrMagnitude < 30) b.jit.Hear(w, sec, p);
        if (s.Going) { if (s.lead && free && me && (me.transform.position - p).magnitude < 4 && Random.value < .45f) s.Dwiro(Mathf.Clamp(sec, .9f, 2.2f)); } else if (!free && s.see && w.EndsWith("!") && (s.see.transform.position - p).magnitude > 1.0f && Random.value < .6f) s.Beodit(.16f);
    }
    // 다 읽을 때까지. 단추나 E로 넘김
    IEnumerator Nungi(float sec) { if (!Seoljeong.nungi || bot || parting && game) { yield return Wait(sec, true); yield break; } var w = Wait(600, true); while (w.MoveNext()) { ui.Butjap(); malT = Time.unscaledTime + .5f; yield return null; } }      // 눌러야 넘어가게 맞췄으면 누를 때까지 그대로
    IEnumerator Wait(float sec, bool skip) { float t = 0; if (bot && fast) sec = Mathf.Min(sec, .30f); can_ = skip; while (t < sec) { t += Real.Dt; if (skip && t > .22f && !Meomchum.On && !(game && parting) && (Pad.Click || Pad.Use)) { ui.Hush(.05f); break; } yield return null; } can_ = false; }

    // ── 명령 ──
    IEnumerator Do(string c)
    {
        int i = c.IndexOf(' '); string k = i < 0 ? c : c.Substring(0, i), r = i < 0 ? "" : c.Substring(i + 1).Trim(); var a = r == "" ? new string[0] : r.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries); string A(int n) => n < a.Length ? a[n] : ""; Vector3 P(int n) => new Vector3(F(A(n)), Here_, F(A(n + 1)));
        switch (k)
        {
            case "검정": case "어둠": ui.DarkCut(true); black = true; Lock(); return null;
            case "글": return Slate(r);
            case "어둡게": return Fade(true, a.Length > 0 ? F(a[0]) : .45f);
            case "이어서": return Ieoseo(A(0) == "잠깐");
            case "밝게": gat = false; return Fade(false, a.Length > 0 ? F(a[0]) : .5f);
            case "쉬어": return Wait(F(A(0)), false);
            case "날": Nalssi(r); ui.Date(r); dated = Time.unscaledTime; return null;
            case "노래": IyNorae.Teul(A(0), a.Length > 1 ? F(a[1]) : 1); return null;
            case "소리": Sori(r); return null;
            case "저장": Save(r); return null;
            case "장면": if (pan && how_ != "뒤") PanOff(); if (gat) { me.Body(""); if (free) Lock(); me.frozen = false; me.Put(P(1), F(A(3))); return null; } return Go(A(0), F(A(1)), F(A(2)), F(A(3)));
            case "애": Come(a); return null;
            case "빼": case "빼~": { var b = Find(A(0)); if (b) { if (k == "빼") Off(b); else b.gone = true; } return null; }
            case "할머니": { var g = GameObject.Find("lady"); if (g) Enlist(Baeu.Wrap(g, "할머니")); return null; }
            case "목소리": voice[A(0)] = new Vector3(F(A(1)), F(A(2)), F(A(3))); return null;
            case "걸어": case "걸어~": { var b = Find(A(0)); if (b) { float? y = Num(A(3)) ? F(A(3)) : (float?)null; b.follow = null; b.lead = false; b.Go(P(1), y, A(3) == "뜀" || A(4) == "뜀"); if (k == "걸어") pending.Add(b); } return null; }
            case "멈춰": { var b = Find(A(0)); if (b) { b.Halt(); b.follow = null; } return null; }
            case "도착": return Num(A(0)) ? Reach(P(0), F(A(2)), false) : Till(Find(A(0)));
            case "가기": return Reach(P(0), F(A(2)), true);
            case "돌아": { var b = Find(A(0)); if (b) { if (Num(A(1))) b.Turn(F(A(1))); else { var o = Find(A(1)); if (o) { var d = o.transform.position - b.transform.position; b.Turn(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); b.Look(o); } } } return null; }
            case "봐": { var b = Find(A(0)); if (b) { if (A(1) == "아래") b.Look(b.transform.position + b.transform.forward * .7f); else if (A(1) == "하늘") b.Look(halo > 0 && RenderSettings.sun ? b.Top - RenderSettings.sun.transform.forward * 9 : b.Top + b.transform.forward * 2.4f + Vector3.up * 2.2f); else if (Num(A(1))) b.Look(new Vector3(F(A(1)), F(A(2)), F(A(3)))); else b.Look(Find(A(1))); b.Pin(); } return null; }
            case "몸": { if (black) momed = Time.time; var b = Find(A(0)); if (b) { if (Num(A(2))) { b.Put(P(2), F(A(4))); } if (A(1) is "의자" or "필기") Anchi(b, A(1) == "필기"); b.Body(A(1) == "서기" ? "" : A(1)); Mom(b, A(1)); } return null; }
            case "풀어": if (r != "") { var u = Find(r); if (u) { u.Halt(); u.Rise(); if (u.act) u.act.Off(); } return null; } Free(); return null;      // 이름을 적으면 그 애만 자세를 풂
            case "잡아": return Jabeum();
            case "앞장": { var b = Find(A(0)); if (b) { b.Lead(P(1), A(3) == "뜀"); goal = P(1); leader = b; if (free) eye.Toward(goal); } return null; }
            case "따라": for (int n = 0; n < a.Length; n++) { var b = Find(a[n]); if (b) b.Follow(me, n); } return null;
            case "할일": ui.Task(r); return null;
            case "안내": if (r == "") ui.Keys(); else ui.Keys(r.Split('|')); return null;
            case "말걸기": return Meet(Find(A(0)));
            case "컷": Cut(a); return null;
            case "컷끝": eye.End(); return null;
            case "작게": quiet_ = r != "끝"; return null;
            case "고르기": return Choose(r.Split('|'));
            case "만약": If(A(0), A(1)); return null;
            case "가": Jump(r); return null;
            case "되돌아": if (back.Count > 0) pc = back.Pop(); return null;
            case "둠": var[A(0)] = Raw(Fill(A(1))); return null;
            case "돈통": { int now = (int)N("통"), n = (int)F(Raw(Fill(A(0).TrimStart('=')))); now = A(0).StartsWith("+") || A(0).StartsWith("-") ? now + n : n; bool cut = !var.ContainsKey("통"); if (!A(0).StartsWith("=")) { int d = now - (int)N("통"); if (d > 0) Set("번돈", N("번돈") + d); else if (d < 0) Set("쓴돈", N("쓴돈") - d); } Set("통", now); ui.Tong(now, cut); return null; }
            case "돈": Purse.Money((int)F(Raw(Fill(A(0))))); return null;
            case "일기": return Ilgi((int)F(A(0)));
            case "다음": return Next(A(0));
            case "끝": return End_();
            case "되감기": return null;
        }
        if (DoraDo(k, a, r, out var de)) return de; var e = Nori(k, a, r); if (e == null && !known) Note($"모르는 말 {file}:{pc} @{c}"); known = false; return e;
    }
    // 같은 자리에서 이어지는 토막. 이어서 하던 참이면 장면을 다시 안 엶. 그냥 "이어서"는 @밝게까지 통째로 건너뛰고, "잠깐"은 까맣게 했다가 사람만 다시 세움
    bool fresh, gat; readonly List<Baeu> ins = new List<Baeu>();      // fresh 저장한 데서 막 시작함, gat 장면은 두고 사람만 다시 세우는 중, ins 문으로 들어오는 중인 애들
    IEnumerator Ieoseo(bool cut)
    {
        if (fresh || !boy) yield break; if (!cut && !black) { while (pc < lines.Length && !lines[pc].StartsWith("@밝게") && !lines[pc].StartsWith("==")) pc++; if (pc < lines.Length && lines[pc].StartsWith("@밝게")) pc++; yield break; }
        if (!black) yield return Fade(true, .25f); gat = true;
    }
    bool known; Vector3 goal; Baeu leader; float? dnHere; float Here_ => dnHere ?? (me ? me.transform.position.y : 0);      // dnHere는 동네 장소를 여는 동안만. 계단에 선 채로 들어오면 자리들이 다 계단 높이로 잡히던 것
   

    IEnumerator Slate(string s) { ui.Line("", s, 2.6f, true); yield return Wait(2.6f, true); }
    float dated = -9, momed = -9; IEnumerator Fade(bool on, float sec)      // momed: 까만 동안 시킨 자세가 다 잡힌 다음에 밝아짐
    {
        if (on) { yield return new RealWait(Mathf.Max(0, Mathf.Min(1.2f, passed - Time.unscaledTime))); ui.Hush(.1f); yield return ui.Dark(true, bot && fast ? .1f : sec); black = true; ui.Task(""); ui.Keys(); if (boy) boy.talk.Hint(); }
        else { while (Time.unscaledTime - dated < (bot && fast ? .4f : 1.9f) || Time.time - momed < .55f) yield return null; if (ui.Melt() && !(bot && fast)) yield return new RealWait(.34f); black = false; if (!free) eye.Hold(); yield return null; yield return ui.Dark(false, bot && fast ? .1f : sec); ui.Huin(false); }
    }
    void If(string e, string l)
    {
        int i = e.IndexOfAny(new[] { '=', '>', '<' }); if (i < 0) { Note("못 읽음 만약 " + e); return; } float v = N(e.Substring(0, i)), w = F(e.Substring(i + 1)); bool y = e[i] == '=' ? Mathf.Abs(v - w) < .001f : e[i] == '>' ? v > w : v < w; if (y) Jump(l);
    }
    IEnumerator Choose(string[] s) { Set("고름", 0); yield return ui.Pick(s, gil ? () => picks++ % s.Length : (System.Func<int>)null); Set("고름", ui.picked); } public int picks;
    void Cut(string[] a)
    {
        if (a.Length >= 7 && Num(a[0])) { eye.ttak = a.Length > 7 && a[7] == "딱"; eye.Fix(new Vector3(F(a[0]), F(a[1]), F(a[2])), new Vector3(F(a[3]), F(a[4]), F(a[5])), F(a[6])); return; } if (a.Length == 0) return; if (a[0] == "뒤") { eye.Back(); return; } if (a[0] == "해" && RenderSettings.sun) { var d = -RenderSettings.sun.transform.forward; var g = Ground(d).normalized; float al = Mathf.Asin(d.y) - .12f; var p = a.Length > 3 ? new Vector3(F(a[1]), F(a[2]), F(a[3])) : me.transform.position - g * 1.2f + Vector3.up * .8f; eye.Fix(p, p + (g * Mathf.Cos(al) + Vector3.up * Mathf.Sin(al)) * 10, 62); return; } if (a.Length == 1 && var.TryGetValue("컷" + a[0], out var cut)) { Cut(cut.Split('/')); return; }      // @둠 컷이름 x/y/z/x/y/z/화각
        var l = new List<Baeu>(); foreach (var n in a) if (n is not ("둘" or "셋")) { var b = Find(n); if (b) l.Add(b); } if (l.Count == 1) eye.One(l[0]); else if (l.Count > 1) eye.Of(l.ToArray());
    }

    // ── 장면 열기 ──
    int Nalsu => file == "10" ? 6 : file == "11" ? 5 : file == "12" ? 7 : file == "13" ? 5 : (int)F(file);      // 10은 여섯째 날이랑 일곱째 날 사이, 11이랑 13은 다섯째랑 여섯째 사이, 12는 일곱째랑 여덟째 사이
    IEnumerator Go(string s, float x, float z, float yaw)
    {
        if (!ui.Black) yield return Fade(true, .4f); black = true; ui.Hush(); game = false; voice.Clear(); quiet_ = false; free = false; leader = null; last = before = null; pending.Clear(); eye.Free(); Leave(); foreach (var b in All) if (b && b.spawned) Destroy(b.gameObject); All.Clear(); me = null; Trip.at = ""; Time.timeScale = 1;
        Deung.hush = Sodok.hush = true; if (s == "Jip" && N("병아리") > 0) Dungji.Story(Nalsu - 4, PipHue, true); yield return SceneManager.LoadSceneAsync(s); scene = s; Nunal.Load(s == "Nol" ? "Nori" : s); if (s == "Nol") NolTeo.Kkiugi(); yield return null; boy = FindAnyObjectByType<Toucher>(); Gil.Forget(); if (!boy) { Note("주인공 없음 " + s); yield break; }
        foreach (var m in FindObjectsByType<Menu>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { m.enabled = false; m.GetComponent<Canvas>().enabled = false; } Buri.quiet = true; me = Enlist(Baeu.Wrap(boy.gameObject, "나")); if (Pocket.dongne) { Moseup.Nae.Ipgi(me.gameObject); foreach (var h in FindObjectsByType<Son>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Moseup.Nae.Pal(h); }
        foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (f != boy.body && f.name is "deok" or "hyun" or "eun" or "bora" or "dong" or "soon") f.gameObject.SetActive(false);
        foreach (var o in FindObjectsByType<Orak>(FindObjectsSortMode.None)) o.Alone(); foreach (var o in FindObjectsByType<Anja>(FindObjectsInactive.Include, FindObjectsSortMode.None)) o.Alone(); if (s == "Jip") Appa(false); if (s is "Mun" or "Sangga") ByeongSang(false); if (s == "Gyo") Nalja(); foreach (var r in FindObjectsByType<ParticleSystemRenderer>(FindObjectsSortMode.None)) if (r.name == "먼지") r.maxParticleSize = .005f; tong = null;
        DoraBiu(); Dogam.Jeok("장소", Got.TryGetValue(s, out var gt) ? gt : ""); Shut(); Lock(); me.Put(new Vector3(x, boy.transform.position.y, z), yaw); boy.body.look = null; eye.Bind(boy.cam); boy.cam.yaw = yaw; boy.cam.pitch = 14; boy.cam.Jump(); gwon = null; his_.Clear(); ui.Gwon(0, false); ui.TongShow(N("통"), var.ContainsKey("통")); Dress(); Dalryeok(); deun = null; deunN = ""; if (var.TryGetValue("든것", out var de) && de != "") Deulgi("나", de); HaneulNow(); for (int i = 0; i < 3; i++) yield return null; fresh = gat = false; ins.Clear();
    }
    // 아무거나 다 만지면 이야기가 꼬이니, 혼자 잠깐 하고 끝나는 것만 열어 둠. 돈 드는 건 대본의 @열기로만
    readonly List<Thing> kept = new List<Thing>(); void Shut() { kept.Clear(); every.Clear(); every.AddRange(boy.things); foreach (var t in boy.things) if (t && Ok_(t)) kept.Add(t); boy.things = kept.ToArray(); only = false; }
    static bool Ok_(Thing t) => t is Bench or Bottle or Baeng or Geune or Mikkeum or Cheol or Gureum or Neul or Tire or Togwan or Mok or Sudo or Pul or Beolle or Seon or BukCh or Bbang or Sseu || t is Jit && System.Array.Exists(Jamkkan, w => t.word.Contains(w));
    static readonly string[] Jamkkan = { "효자손", "손 씻기", "급식표", "시간표", "상장", "가족사진", "키 재기", "보리차", "초인종", "우편함", "사방치기", "알림 보기", "벽보", "칠판 보기", "포스터", "차림표", "대여료" };

    Baeu Enlist(Baeu b) { if (!All.Contains(b)) All.Add(b); return b; }
    public static void Off(Baeu b) { if (!b) return; All.Remove(b); if (b.spawned) Destroy(b.gameObject); else b.gameObject.SetActive(false); }
    // 문방구 앞 상자. 부른 날만 있음
    void ByeongSang(bool on) { var b = FindAnyObjectByType<Byeong>(FindObjectsInactive.Include); if (!b) return; b.gameObject.SetActive(on); foreach (var c in Physics.OverlapBox(b.transform.position + Vector3.up * .13f, new Vector3(.1f, .1f, .1f))) if (c.bounds.size.x < .9f && c.bounds.size.y < .5f && !c.GetComponentInParent<Byeong>()) sangC = c; if (sangC) sangC.enabled = on; Gil.Forget(); } Collider sangC;
    // 거실에 엎드린 아빠. 부른 날만 있음
    void Appa(bool on) { foreach (var q in FindObjectsByType<Ajeossi>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (q.name == "아빠" && !q.GetComponent<Baeu>()) q.gameObject.SetActive(on); var d = FindAnyObjectByType<Deung>(FindObjectsInactive.Include); if (d) d.gameObject.SetActive(on); Gil.Forget(); }
    void Come(string[] a)
    {
        string n = a[0], mark = ""; var v = new List<float>(); for (int i = 1; i < a.Length; i++) if (Num(a[i])) v.Add(F(a[i])); else mark = a[i]; if (mark == "없음") { var o = Find(n); if (o) Off(o); foreach (var q in FindObjectsByType<Ajeossi>(FindObjectsSortMode.None)) if (q.name == n) q.gameObject.SetActive(false); return; }
        var b = Find(n); if (!b)
        {
            GameObject g = null; string model = Baeu.Model.TryGetValue(n, out var md) ? md : ""; bool kid = model is "deok" or "hyun" or "eun" or "bora" or "dong" or "soon"; if (kid) foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (f.name == model) g = f.gameObject;
            if (!kid && mark == "" && v.Count == 0) foreach (var q in FindObjectsByType<Ajeossi>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (q.name == n) g = q.gameObject;      // 엎드린 아빠처럼 장면에 원래 있는 어른
            if (n == "아빠" && scene is "Un" or "Geori" or "Dan") model = "ajeo7"; if (n == "엄마") model = scene == "Un" ? "ajeo14" : scene is "Jip" ? "ajeo11" : "ajeo15"; if (mark == "외출") model = n == "엄마" ? "ajeo18" : "ajeo19"; if (g) { if (n == "아빠" && scene == "Jip") Appa(true); g.SetActive(true); b = Baeu.Wrap(g, n); } else { if (n == "아빠" || n == "선생님") foreach (var q in FindObjectsByType<Ajeossi>(FindObjectsSortMode.None)) if (q.name == n) q.gameObject.SetActive(false); b = Spawn(model, n); if (!b) return; }
        }
        Enlist(b); b.gone = false; b.follow = null; b.Body(""); if (v.Count >= 3) { b.Put(new Vector3(v[0], Here_, v[1]), v[2]); Biki(b); } if (mark is "밥상" or "앉음") { b.Body(mark == "밥상" ? "앉기" : "의자"); } b.Face(0); if (reds) Ip(b); if (scene == "Jip") Yangmal(b);
    }
    // 집에서는 양말만
    // 덕배는 맨발에 슬리퍼라 그림만 바꿔서는 안 되고 발 모양째로 바꿈
    static void Seulli(Baeu b, bool on)
    {
        var a = IyArt.One; var sk = b.folk.GetComponentInChildren<SkinnedMeshRenderer>(); if (!sk || !a.dyang) return; if (!b.mesh0) { b.mesh0 = sk.sharedMesh; b.bone0 = sk.bones; }
        if (on) { sk.sharedMesh = b.mesh0; sk.bones = b.bone0; b.folk.Wear(b.folk.Lit, b.folk.Dim); return; }
        var all = new Dictionary<string, Transform>(); foreach (var t in b.GetComponentsInChildren<Transform>(true)) if (!all.ContainsKey(t.name)) all[t.name] = t; var l = new Transform[a.dyangBone.Length]; for (int i = 0; i < l.Length; i++) if (!all.TryGetValue(a.dyangBone[i], out l[i])) l[i] = Bone_(a.dyang, a.dyangBone, i, all); sk.sharedMesh = a.dyang; sk.bones = l; b.folk.Wear(a.dyangMap[0], a.dyangMap[1]);
    }
    // 덕배 몸은 볼이랑 턱 뼈가 없던 때 구운 것이라 머리 밑에 만들어 붙임
    static Transform Bone_(Mesh m, string[] names, int i, Dictionary<string, Transform> all)
    {
        int h = System.Array.IndexOf(names, "Head"); if (h < 0 || !all.TryGetValue("Head", out var head)) { Note("뼈 없음 " + names[i]); return null; } var bp = m.bindposes; var q = bp[h] * bp[i].inverse; var t = new GameObject(names[i]).transform; t.SetParent(head, false); t.localPosition = q.GetPosition(); t.localRotation = q.rotation; t.localScale = q.lossyScale; return all[names[i]] = t;
    }
    static void Yangmal(Baeu b) { if (b.who == "덕배") { Seulli(b, false); return; } int k = b.who switch { "덕배" => 0, "현우" => 2, "지혜" => 4, "보라" => 6, "동수" => 8, "덕순" => 10, "우비" => 12, _ => -1 }; var ya = IyArt.One.yang; if (k >= 0 && ya != null && ya.Length > k + 1) b.folk.Wear(ya[k], ya[k + 1]); }
    // 그 자리에 서 있던 장면 사람은 비킴
    void Biki(Baeu b) { foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) if (f != boy.body && f.gameObject != b.gameObject && !All.Exists(o => o && o.folk == f) && (f.transform.position - b.transform.position).sqrMagnitude < .36f) f.gameObject.SetActive(false); }
    public static Baeu Spawn(string model, string n)
    {
        var p = Resources.Load<GameObject>("Baeu/" + model); if (!p) { Note("사람 없음 " + model); return null; } var g = Instantiate(p); g.name = model; var b = Baeu.Wrap(g, n); b.spawned = true; Tint(g); return b;
    }
    // 장면마다 빛깔이 다르니 주인공 것을 옮겨 입힘
    static void Tint(GameObject g)
    {
        var s = one.boy.body.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial; foreach (var r in g.GetComponentsInChildren<Renderer>()) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) if (m[i] && m[i].HasProperty("_LitTint")) { m[i] = new Material(m[i]); foreach (var k in new[] { "_LitTint", "_ShadeTint", "_FaceShade" }) if (s.HasProperty(k)) m[i].SetColor(k, s.GetColor(k)); } r.sharedMaterials = m; }
    }

    // ── 몸을 맡기고 돌려받기 ──
    // 갈 데나 말 걸 사람이 가까우면 딴 물건은 E로 안 잡히게 함. 물건을 만지는 중이면 아직 아님
    bool only; static readonly Thing[] Eopseum = new Thing[0]; bool Bin => gil || !boy.walk.busy;
    bool Ne(bool near, bool around = false) { around |= near; if (around != only && !gil) { only = around; boy.things = around ? Eopseum : kept.ToArray(); } return near && Bin; }
    public void Lock() { if (!boy) { free = false; var t = FindAnyObjectByType<Toucher>(); if (t) t.walk.busy = true; return; }      // 아직 장면을 안 열었을 때. 뒤에 깔린 장면이 E를 받아 가면 안 됨
        if (Meok.one && Meok.one.Busy) Meok.one.Stop(); if (Loose.held) Loose.held.Fall(); free = false; boy.walk.busy = true; if (Jikjeop) me.tt.hold = true; else boy.GetComponent<CharacterController>().enabled = false; boy.talk.Hint(); ui.Keys(); }
    public void Free() { if (!boy) return; bool was = free; free = true; if (Jikjeop) { me.tt.hold = false; me.Look((Baeu)null); eye.Free(me.transform.eulerAngles.y); return; } me.Halt(); me.Look((Baeu)null); me.Rise(); var act = me.act; if (act) act.Off(); boy.GetComponent<CharacterController>().enabled = true; boy.walk.busy = false; boy.things = kept.ToArray(); only = false;
#if EOL
        if (dong && !eye.Shooting) { boy.cam.locked = boy.cam.shooting = boy.cam.still = false; return; }      // 동네에서는 둘러보던 쪽을 그대로 둠. 툭 치거나 손뼉 칠 때마다 등 뒤로 휙 돌아가던 것
#endif
        if (!was || eye.Shooting) eye.Free(me.transform.eulerAngles.y); }

    // 내가 거기까지 갈 때까지
    IEnumerator Reach(Vector3 to, float r, bool mark)
    {
        if (!free) Free(); if (mark) eye.Toward(to); goal = to; float t = 0; Set("먼저", 0); if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; me.Go(to, null, leader && leader.lead); }
        while (true)
        {
            var d = me.transform.position - to; d.y = 0; if (d.magnitude < r && Bin) break; t += Time.deltaTime; if (mark && !gil) boy.talk.Mark(to + Vector3.up * 1.25f, "", "여기"); ui.Way(to + Vector3.up * .9f, t > 6 || mark ? 1 : 0); if (gil && t > 40) { Note($"못 감 {file}:{pc} {to} 지금 {me.transform.position}"); me.Put(to, 0); break; } if (gil && !me.Going) me.Go(to, null, true); yield return null;
        }
        ui.Way(default, 0); walkT += t; if (leader && leader.lead && leader.Going) Set("먼저", 1); if (gil) { me.Halt(); } ui.Task("");
    }
    [System.NonSerialized] public float walkT;
    IEnumerator Till(Baeu b) { for (float t = 0; t < 14 && b && (b.Going || ins.Contains(b)); t += Time.deltaTime) yield return null; }
    IEnumerator Meet(Baeu b)
    {
        if (!b) yield break; if (!free) Free(); eye.Toward(b.transform.position); float t = 0; if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; me.Go(b.transform.position + b.transform.forward * -.75f, null); }
        while (true) { var d = b.transform.position - me.transform.position; d.y = 0; t += Time.deltaTime; bool near = Ne(d.magnitude < 1.45f, d.magnitude < 2.4f); if (near) { boy.talk.Mark(b.Top + Vector3.up * .30f, "E", "말 걸기"); if (Pad.Use || gil && t > 1) break; } ui.Way(b.Top, t > 6 && !near ? 1 : 0); if (gil && t > 25) { Note("못 만남 " + b.who); break; } yield return null; }
        ui.Way(default, 0); walkT += t; Lock(); var q = b.transform.position - me.transform.position; me.Halt(); me.Turn(Mathf.Atan2(q.x, q.z) * Mathf.Rad2Deg); me.Look(b); eye.Hold(); ui.Task("");
    }

    // ── 저장 ──
    void Save(string l)
    {
        string f = file; int i = l.IndexOf(':'); if (i > 0) { f = l.Substring(0, i); l = l.Substring(i + 1); } Purse_ = Purse.Won; var s = new System.Text.StringBuilder(); foreach (var q in var) s.Append(q.Key).Append('=').Append(q.Value).Append(';'); PlayerPrefs.SetString(Ki("자리"), f + ":" + l); PlayerPrefs.SetString(Ki("변수"), s.ToString()); PlayerPrefs.SetInt(Ki("용돈"), Purse_); PlayerPrefs.SetString(Ki("물건"), Purse.Mukgi()); PlayerPrefs.Save();
    }
    static string Ki(string s) => (bot ? "시험이야기." : "이야기.") + s;      // 시험은 딴 이름으로 저장해서 하던 데를 안 건드림
    int Purse_; public static bool Saved => PlayerPrefs.GetString(Ki("자리"), "") != "";
    public (string, string) Restore() { var.Clear(); foreach (var q in PlayerPrefs.GetString(Ki("변수"), "").Split(';')) { int i = q.IndexOf('='); if (i > 0) var[q.Substring(0, i)] = q.Substring(i + 1); } Purse.Pulgi(PlayerPrefs.GetString(Ki("물건"), "")); Purse.Money(PlayerPrefs.GetInt(Ki("용돈"), 200) - Purse.Won); var s = PlayerPrefs.GetString(Ki("자리"), "01:").Split(':'); return (s[0], s.Length > 1 ? s[1] : ""); }
    IEnumerator Next(string f) { over = false; Load(f); pc = 0; label = ""; yield break; }

    // 물건을 만지는 중에 이야기가 이어질 차례면 손을 떼게 하고, 몸이 돌아온 다음에 잡음
    IEnumerator Jabeum() { for (float t = 0; free && !gil && !Jikjeop && boy && boy.walk.busy && t < 20; t += Time.deltaTime) { Pad.geuman = t > .15f && (int)(t * 6) % 2 == 0; yield return null; } Pad.geuman = false; Lock(); eye.Hold(); }
    void Update() { if (boy && !free && !game && !boy.walk.busy) { boy.walk.busy = true; if (!Jikjeop) boy.GetComponent<CharacterController>().enabled = false; } if (gwon && boy) { bool on = !(Manjim && boy.cam.shooting); if (gwon.gameObject.activeSelf != on) gwon.gameObject.SetActive(on); } for (int i = All.Count - 1; i >= 0; i--) { var b = All[i]; if (!b) { All.RemoveAt(i); continue; } if (b.gone && !b.Going) { Off(b); } } }
}
