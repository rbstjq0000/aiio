#if EOL
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 동네에 들어온 다른 사람들. 몸은 상대 컴퓨터에서 관절 각도가 통째로 오니 여기서는 그대로 따라 하기만 함(NamMom). 그래서 새 동작을 만들어도 여기는 손댈 것 없음
// 편지 종류: 10 자리랑 몸, 11 어느 장소에 있나(들어온 사람한테도 보냄). 물건은 20번대, 걸기는 40번대, 놀이는 60번대
public partial class Iyagi
{
    public class Nam { public int id; public string jangso = ""; public Baeu b; public NamMom m; public string[] ppyeo; public Moseup mos; public float sai = 9, kungT, mil; }      // ppyeo는 그 사람 몸 관절 이름 차례
    public static readonly SortedDictionary<int, Nam> nam = new SortedDictionary<int, Nam>(); public static Baeu NamB(int id) => id < 0 ? null : id == Jeonseon.Na ? me : nam.TryGetValue(id, out var n) ? n.b : null; public static int NamId(Baeu b) { if (b == me) return Jeonseon.Na; foreach (var n in nam.Values) if (n.b == b) return n.id; return -1; }
    public static bool dnAedeul;      // 컴퓨터가 움직이는 애들도 나오게(2027-01-01 사용자: 봇 없이 사람만). 시험은 -jeong "Iyagi.dnAedeul=true"
    public static readonly string[] Mo = { "boy", "deok", "bora", "hyun", "eun", "dong", "soon", "min" }; static bool namGeol; static NamBonaeM namBo;

    // 전선을 잇기 전에 받을 데부터 걸어 둠. 첫 편지가 먼저 와서 놓치는 일이 있음
    static void NamBiugi()
    {
        if (one && !one.GetComponent<Meoribi>()) one.gameObject.AddComponent<Meoribi>(); ChilSaero(); PcSaero(); PpopSaero(); JulGeolgi(); nam.Clear(); jjok.Clear(); mulMuk.Clear(); donDa.Clear(); namJari.Clear(); namOechim.Clear(); guDa.Clear(); namKkeun = false; namDae = namButeo = -1; namNoli = null; namNolK = false; se = new DongSesang(); if (!namGeol) { namGeol = true; MulGeolgi(); ChGeolgi(); TteGeolgi(); GeolGeolgi(); GuGeolgi(); HaruGeolgi(); HwaGeolgi(); DonGeolgi(); JitGeolgi(); JangGeolgi(); InraGeolgi(); JjokGeolgi(); ChilGeolgi(); PcGeolgi(); PpopGeolgi(); Bichum.Geolgi(); GiGeolgi(); BelGeolgi(); BeolGeolgi(); GuGeonGeolgi(); RcGeolgi(); DeulGeolgi(); Jeonseon.Wasseo += id => JulAllim(id); Jeonseon.Wasseo += id => { NamDa(id); one?.NamJangso(id); }; Jeonseon.Gasseo += id => { if (nam.TryGetValue(id, out var n)) { Tteona(n); nam.Remove(id); } jjok.Remove(id); }; Jeonseon.Kkeunkim += () => { foreach (var n in nam.Values) NamPpaegi(n); nam.Clear(); haruP.Clear(); namKkeun = true; }; Jeonseon.Deutgi[10] = (from, r) => { if (nam.TryGetValue(from, out var n) && n.m) n.m.Bada(r); }; Jeonseon.Deutgi[11] = (from, r) => { var n = NamDa(from); n.jangso = r.ReadString(); Jeonseon.Jari(from, GotBeon(n.jangso)); n.ppyeo = r.ReadString().Split('|'); var ms = r.ReadString(); if (n.mos == null || n.mos.ToString() != ms) { n.mos = Moseup.Ilgi(ms); NamPpaegi(n); } one?.NamMat(n); }; }
    }
    static System.Collections.IEnumerator NamItgi()
    {
        NamBiugi();
        yield return Jeonseon.Deureoga();
    }
    static void NamSijak()
    {
        namYuk = Application.runInBackground; Application.runInBackground = true; foreach (int id in Jeonseon.Saram) NamDa(id); if (!namBo) { var g = new GameObject("전선"); DontDestroyOnLoad(g); namBo = g.AddComponent<NamBonaeM>(); g.AddComponent<JulMom>(); }
    }
    // 사람끼리 몸이 겹치면 살살 비켜남. 저마다 제 몸만 비키니 둘이 반씩 물러나는 셈
    void NamBikigi(float dt)
    {
        var p = me.transform.position; var v = Vector3.zero; bool mot = boy.jigeum || me.Tago && (!Jikjeop || me.tt.tam != null); foreach (var n in nam.Values)
        {
            if (!n.b || jul.Count > 0 && JulGat(n.id, Jeonseon.Na)) { n.sai = 9; continue; } var d = p - n.b.transform.position; if (Mathf.Abs(d.y) > .9f) { n.sai = 9; continue; } d.y = 0; float f = d.magnitude, ppal = n.sai < 2 ? (n.sai - f) / Mathf.Max(.001f, dt) : 0; n.sai = f; n.kungT -= dt; bool eol = EolIn(n.id); float gap = eol ? .74f : .40f; if (f >= gap) { if (f > gap + .08f) n.mil = 0; continue; } var u = f < .02f ? Quaternion.Euler(0, Jeonseon.Na * 77, 0) * Vector3.forward : d / f;
            // 좁은 데서 길을 막고 선 애는 잠깐 밀면 지나가짐. 안 그러면 구석에 갇힘
            bool min = Pad.Move.sqrMagnitude > .1f; n.mil = Mathf.Clamp(n.mil + (min ? dt : -2 * dt), 0, eol ? 2.6f : 1.1f); if (min && n.mil > (eol ? 2.2f : .7f)) continue;
            v += u * (gap - f + 7 * Mathf.Max(0, gap - .08f - f)); if (mot || eol) continue;
            // 뛰어와서 부딪히면 그쪽으로는 더 못 가고 옆으로만 미끄러짐. 세게 부딪히면 서로 휘청
            float ga = -Vector3.Dot(boy.walk.vel, u); if (f < .34f && ga > 0) boy.walk.vel += u * ga; if (Mathf.Max(ppal, ga) > 2.7f && n.kungT <= 0) { n.kungT = 1.3f; if (me.jit) me.jit.Bump(u, .55f); Sfx.Play(boy.ear, "slap", .22f, .62f); }
        }
        if (v == Vector3.zero || mot) return; v = Vector3.ClampMagnitude(v * 9, 4.6f) * dt; if (me.cc && me.cc.enabled) me.cc.Move(v); else if (Gil.Open(p + v)) me.transform.position = p + v;
    }
    // 방이 없어졌거나 못 들어갔으면 까닭을 보여 주고 첫 화면으로
    static bool namKkeun; static byte GotBeon(string s) { if (s == "") return 0; int h = 7; foreach (char c in s) h = h * 31 + c; return (byte)(1 + (h & 0x7fffffff) % 250); }
    System.Collections.IEnumerator NamWae() { var w = Jeonseon.Wae == "" ? "방이 없어짐" : Jeonseon.Wae; var (r, t, _) = Geul_(w, ui.root, Vector2.zero, 52, Heuin, TMPro.TextAlignmentOptions.Center); Geul.Hin(t); Note("전선 끊김 " + w); for (float s = 0; s < 3.5f && !(s > .6f && (Pad.Click || Pad.Use || Pad.Back)); s += Time.unscaledDeltaTime) yield return null; if (r) Destroy(r.gameObject); }
    static string MoOf(int id) => Mo[(id == 0 ? Mathf.Max(0, Jeonseon.Na) : id) % Mo.Length];      // 나는 늘 boy라서 방장은 내 번호 몸으로 보임. 몸 고르기가 생기면 없앨 것
    static bool namYuk; static void NamKkeum() { Application.runInBackground = namYuk; mulMuk.Clear(); Jeonseon.Kkeunki(); foreach (var n in nam.Values) NamPpaegi(n); nam.Clear(); if (namBo) { Destroy(namBo.gameObject); namBo = null; } }
    static Nam NamDa(int id) { if (!nam.TryGetValue(id, out var n)) nam[id] = n = new Nam { id = id }; return n; }
    // 지금 나랑 마주 앉은 몸은 놀이가 들고 있어서 바로 못 없앰. 판이 끝나면 치움
    static Baeu namNoli; static bool namNolK; static void NamNoliKkeut() { var b = namNoli; namNoli = null; if (!namNolK) return; namNolK = false; if (!b) return; Off(b); if (b) Destroy(b.gameObject); }
    static void NamPpaegi(Nam n) { if (n.b && n.b == namNoli) { namNolK = true; n.b = null; n.m = null; return; } if (n.b) { Off(n.b); if (n.b) Destroy(n.b.gameObject); } n.b = null; n.m = null; }
    // 딴 데로 가거나 나간 친구는 뿅 없어지지 않고 가까운 길목 쪽으로 뛰어감. 다 가거나 화면에서 벗어나면 치움
    static void Tteona(Nam n)
    {
        var b = n.b; if (!one || !dong || one.black || game || !b || b == namNoli || !n.m || !b.gameObject.activeInHierarchy || one.munDa.Count == 0) { NamPpaegi(n); return; } n.b = null; n.m = null; one.StartCoroutine(one.Tteona_(b));
    }
    System.Collections.IEnumerator Tteona_(Baeu b)
    {
        var m = b.GetComponent<NamMom>(); m.Nolgi(true); if (b.act) b.act.Off(); foreach (var g in b.folk.grip) g.w = 0; var p = b.transform.position; Mun1 j = null; foreach (var q in munDa) if (j == null || Ground(q.at - p).sqrMagnitude < Ground(j.at - p).sqrMagnitude) j = q; yield return null; if (!b) yield break; b.Go(Ground(j.at - p).magnitude < 1.5f ? j.jip : j.at, null, true); float t = 0; bool bo = true;
        while (b && t < 5 && (b.Going || t < .5f) && (bo || t < 1)) { t += Time.deltaTime; yield return null; if (!b) yield break; var c = Camera.main; var v = c ? c.WorldToViewportPoint(b.transform.position + Vector3.up * .7f) : Vector3.zero; bo = v.z > 0 && v.x > -.08f && v.x < 1.08f && v.y > -.1f && v.y < 1.1f && v.z < 26; }
        if (!b) yield break; if (bo && Ground(j.at - b.transform.position).magnitude > 1.6f) { var q = b.transform.position; for (int k = 0; k < 3; k++) Ch.Spray(q + Vector3.up * (.2f + k * .35f), Vector3.up * .2f, .5f, 5, .16f, .5f, new Color(.93f, .89f, .80f, .6f), false); } Note($"떠남 {t:0.0}초 {b.transform.position:0.0} 길목 {j.n}"); Off(b); if (b) Destroy(b.gameObject);
    }
    string namYeogi = "";      // 지금 다 열린 장소. 여는 중이면 빈칸
    void NamJangso(int to = -1) { if (namBo) namBo.Dasi(); if (me && Jeonseon.Itda) Jeonseon.Bonae(11, w => { w.Write(namYeogi); w.Write(string.Join("|", NamMom.Ireum(me))); w.Write(Moseup.Nae.ToString()); }, to); if (Jeonseon.Itda && jjok.TryGetValue(Jeonseon.Na, out var jq)) JjokBonae(Jeonseon.Na, jq.geul, to); }
    // 장소를 떠날 때 "", 다 열었을 때 그 이름
    void NamOlmgim(string s) { if (s == "" && se != null) foreach (var m in se.mul) if (m.deun == "나") { var j = m.jangso; m.jangso = ""; MulDa(m); m.jangso = j; }      /* 들고 가는 것은 몸보다 먼저 치우게 */ namYeogi = s; Bichum.Jangso(s != ""); if (s == "") foreach (var n in nam.Values) { n.b = null; n.m = null; } Jeonseon.Jari(Jeonseon.Na, GotBeon(s)); NamJangso(); if (s == "") return; foreach (var n in nam.Values) NamMat(n); foreach (var m in se.mul.ToArray()) { if (m.deun == "나") MulDa(m); MulMat(m); } }
    void NamMat(Nam n)
    {
        bool itda = dong && namYeogi != "" && n.jangso == namYeogi; if (!itda) { Tteona(n); return; } if (n.b) return;
        n.b = Spawn("boy", "손님" + n.id); /* 뼈는 다 주인공 것. 저마다 제 뼈를 쓰면 팔 길이가 달라서 손에 든 것이 떨어져 보임 */ if (!n.b) return; if (!n.b.GetComponent<CapsuleCollider>()) { var cp = n.b.gameObject.AddComponent<CapsuleCollider>(); cp.center = new Vector3(0, .7f, 0); cp.height = 1.45f; cp.radius = .26f; } var nm = n.mos ?? new Moseup(); nm.Ipgi(n.b.gameObject); Enlist(n.b); n.b.frozen = true; n.m = n.b.gameObject.AddComponent<NamMom>(); n.m.Sijak(n.b, n.ppyeo, nm.Model); if (gpan != null) gpan.Saram(n.b.transform); Note($"손님 {n.id} 들어옴 {n.jangso}"); foreach (var m in se.mul.ToArray()) if (m.deun == "손님" + n.id) MulMat(m);
    }
}

// 남의 몸. 온 자세 둘 사이를 부드럽게 이음. .1초 늦게 따라감
[DefaultExecutionOrder(92)] public class NamMom : MonoBehaviour
{
    class Jang { public float t, si; public Vector3 p; public float yaw, ppa; public byte pyo; public string eol; public Vector3[] mp; public Quaternion[] q; }
    readonly List<Jang> l = new List<Jang>(); Transform[] ppyeo; Vector3[] swi; Baeu b; double cha; bool cheo = true; public const float Neut = .10f; public float Ppa { get; private set; }
    // 보낼 관절. 이름 차례로 늘어놓아서 두 컴퓨터가 같은 차례를 씀. 맨 위(몸통)만 자리까지 보냄
    public static Transform[] Ppyeo(Baeu b) { var l = new SortedDictionary<string, Transform>(System.StringComparer.Ordinal); foreach (var s in b.GetComponentsInChildren<SkinnedMeshRenderer>(true)) foreach (var x in s.bones) for (var t = x; t && t != b.transform; t = t.parent) l[t.name] = t; var a = new Transform[l.Count]; l.Values.CopyTo(a, 0); return a; }
    public static string[] Ireum(Baeu b) => System.Array.ConvertAll(Ppyeo(b), t => t.name);
    // 관절이 원래 있는 자리. 여기서 얼마나 옮겨졌나만 보냄(엉덩이 높이, 으쓱한 어깨). 몸마다 키가 조금씩 달라서 자리를 통째로 보내면 안 맞음
    // 전에는 맨 위 두 마디만 자리를 보내서 엉덩이 높이가 안 넘어갔음. 친구가 앉거나 쪼그리면 그만큼 떠 보이던 까닭
    public static Vector3[] Swim(Transform[] a, params string[] mo) { var d = new Dictionary<string, Vector3>(); foreach (var m in mo) { var g = m == null ? null : Resources.Load<GameObject>("Baeu/" + m); if (g) foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t != g.transform && !d.ContainsKey(t.name)) d[t.name] = t.localPosition; } return System.Array.ConvertAll(a, t => !t ? default : t.name != "Tuft" && d.TryGetValue(t.name, out var p) ? p : t.localPosition); }      // 묶은 머리 자리는 저마다 제 것
    string eol = "", mo; readonly List<MonoBehaviour> kkeun = new List<MonoBehaviour>();
    // 같이 놀 땐 이 컴퓨터가 그 몸을 움직임(on). 끝나면 도로 따라 하기
    public void Nolgi(bool on) { if (on) { foreach (var m in kkeun) if (m) m.enabled = true; kkeun.Clear(); enabled = false; if (b.folk) b.folk.Over(null); eol = ""; b.frozen = false; } else { Kkeum(); enabled = true; l.Clear(); cheo = true; b.frozen = true; } }
    void Kkeum() { foreach (var m in GetComponents<MonoBehaviour>()) if (m.enabled && !(m is Baeu or NamMom or Otjarak)) { m.enabled = false; kkeun.Add(m); } if (b.cc) b.cc.enabled = false; }
    public void Sijak(Baeu b_, string[] n, string ot = null) { b = b_; mo = b.gameObject.name; Kkeum(); if (b.cc) b.cc.enabled = false; var da = new Dictionary<string, Transform>(); foreach (var t in Ppyeo(b)) da[t.name] = t; ppyeo = System.Array.ConvertAll(n, s => da.TryGetValue(s, out var t) ? t : null); swi = Swim(ppyeo, mo.Replace("(Clone)", ""), ot); }

    public float Ttae(float si) => (float)(si + cha); public Transform Ppyeo_(int i) => ppyeo != null && i < ppyeo.Length ? ppyeo[i] : null;      // 친구가 적은 때를 이 컴퓨터 때로
    public void Bada(BinaryReader r)
    {
        var j = new Jang { si = r.ReadSingle(), p = r.V3(), yaw = r.ReadSingle(), ppa = r.ReadSingle(), pyo = r.ReadByte(), eol = r.ReadString() }; int n = r.ReadByte(); j.q = new Quaternion[n]; j.mp = new Vector3[n]; for (int i = 0; i < n; i++) { bool mi = r.ReadBoolean(); if (mi) j.mp[i] = r.V3(); j.q[i] = r.Qt(); }
        double d = Time.realtimeSinceStartupAsDouble - j.si; if (cheo || System.Math.Abs(d - cha) > 1) cha = d; else cha += (d - cha) * (d < cha ? .3 : .02); j.t = (float)(j.si + cha); if (cheo) { cheo = false; transform.SetPositionAndRotation(j.p, Quaternion.Euler(0, j.yaw, 0)); } l.Add(j); while (l.Count > 40) l.RemoveAt(0);
    }
    // 발소리. 발이 들렸다가 땅에 닿는 순간
    readonly Transform[] bal = new Transform[2]; readonly float[] balY = { 9, 9 }; readonly bool[] balU = new bool[2]; AudioClip[] balS;
    void Bal() { if (balS == null) { balS = Iyagi.one && Iyagi.one.boy && Iyagi.one.boy.walk ? Iyagi.one.boy.walk.steps : null; for (int i = 0; i < ppyeo.Length; i++) if (ppyeo[i]) { if (ppyeo[i].name == "FootL") bal[0] = ppyeo[i]; if (ppyeo[i].name == "FootR") bal[1] = ppyeo[i]; } } if (balS == null || balS.Length == 0) return; for (int i = 0; i < 2; i++) { if (!bal[i]) continue; float y = bal[i].position.y - transform.position.y; balY[i] = Mathf.Min(balY[i] + Time.deltaTime * .02f, y); if (y > balY[i] + .035f) balU[i] = true; else if (balU[i] && y < balY[i] + .014f) { balU[i] = false; if (Ppa > .5f && b.ear) Sfx.Play(b.ear, balS[Random.Range(0, balS.Length)], .16f + .05f * Mathf.Min(Ppa, 4), Random.Range(.92f, 1.1f)); } } }
    void LateUpdate()
    {
        if (l.Count == 0 || ppyeo == null) return; float t = Time.realtimeSinceStartup - Neut; while (l.Count > 2 && l[1].t <= t) l.RemoveAt(0); var a = l[0]; var c = l.Count > 1 ? l[1] : a; float u = c == a ? 0 : Mathf.Clamp01((t - a.t) / Mathf.Max(.001f, c.t - a.t)); if ((c.p - a.p).sqrMagnitude > 4) u = u < .5f ? 0 : 1;
        transform.SetPositionAndRotation(Vector3.Lerp(a.p, c.p, u), Quaternion.Euler(0, Mathf.LerpAngle(a.yaw, c.yaw, u), 0)); Ppa = Mathf.Lerp(a.ppa, c.ppa, u); Bal(); int n = Mathf.Min(ppyeo.Length, Mathf.Min(a.q.Length, c.q.Length));
        for (int i = 0; i < n; i++) { var x = ppyeo[i]; if (!x) continue; x.localPosition = swi[i] + Vector3.Lerp(a.mp[i], c.mp[i], u); x.localRotation = Quaternion.Slerp(a.q[i], c.q[i], u); } if (b && b.act && b.act.Mood != c.pyo) b.act.Face(c.pyo); if (b && eol != c.eol) { eol = c.eol; b.folk.Over(eol == "" ? null : eol[0] == '#' ? b.act.faces[int.Parse(eol.Substring(1))] : Geurim.Get("Eolgul/" + Baeu.Model.GetValueOrDefault(b.who, mo) + "_" + eol)); }
    }
}

// 내 몸을 1초에 서른 번 보냄. 자세가 다 잡힌 맨 끝에 적음. 온 편지도 여기서 돌림
[DefaultExecutionOrder(-900)] public class NamBonaeM : MonoBehaviour
{
    public static System.Func<Pose, Pose> bakkum;      // 둘이 마주 앉는 놀이에서 내 화면 자리를 진짜 자리로(DongGeol)
    static string Eol(Baeu b) { var o = b.folk ? b.folk.Deopin : null; if (!o) return ""; if (b.act) { int i = System.Array.IndexOf(b.act.faces, o); if (i >= 0) return "#" + i; } var n = o.name; return n.Substring(n.LastIndexOf('_') + 1); }
    float t; Baeu na; Transform[] ppyeo; Vector3[] swi; public void Dasi() => na = null; /* 몸을 갈아입으면 관절 차례가 바뀜 */ void Awake() { StartCoroutine(Kkeut()); }
    void Update() { Jeonseon.Doligi(); Iyagi.MulPulgi(); Siheom(); }
#if MAKCHA_TEST
    // 방장 넘기기 시험: 방장이 된 지 jangT초가 지나고 번호가 jangKkaji보다 작으면 나감. jangKill이면 창을 그냥 죽임
    public static float jangT; public static int jangKkaji, jangKill; float jt; bool was, itneun; int jangWas = -2; void Siheom()
    {
        if (jangWas != Jeonseon.Jang || itneun != Jeonseon.Itneun) { jangWas = Jeonseon.Jang; itneun = Jeonseon.Itneun; Iyagi.NoteB($"[전선] 때 {System.DateTime.Now:mm:ss.fff} 방장 {jangWas} 나 {Jeonseon.Na} 잇는 중 {itneun} 사람 {string.Join(",", Jeonseon.Saram)}"); }
        if (jangT <= 0 || !Jeonseon.Bang || Jeonseon.Na >= jangKkaji || Jeonseon.Saram.Count == 0) return; if ((jt += Time.unscaledDeltaTime) < jangT) return; jangT = 0; Iyagi.NoteB($"[전선] 나감 {System.DateTime.Now:mm:ss.fff}"); if (jangKill > 0) System.Diagnostics.Process.GetCurrentProcess().Kill(); else Iyagi.NagaB();
    }
#else
    void Siheom() { }
#endif
    System.Collections.IEnumerator Kkeut()
    {
        var w8 = new WaitForEndOfFrame(); while (true)
        {
            yield return w8; if (!Jeonseon.Itda || Jeonseon.Saram.Count == 0 || !Iyagi.me || (t -= Time.unscaledDeltaTime) > 0) continue; t = Mathf.Max(t + 1 / 30f, 0); var b = Iyagi.me; if (na != b || ppyeo == null) { na = b; ppyeo = NamMom.Ppyeo(b); swi = NamMom.Swim(ppyeo, "boy", Moseup.Nae?.Model); }
            float si = Time.realtimeSinceStartup; Jeonseon.Bonae(10, w => { w.Write(si); var at = new Pose(b.transform.position, b.transform.rotation); if (bakkum != null) at = bakkum(at); w.Sseu(at.position); w.Write(at.rotation.eulerAngles.y); w.Write(b.folk ? b.folk.speed : 0); w.Write((byte)(b.act ? Mathf.Clamp(b.act.Mood, 0, 255) : 0)); w.Write(Eol(b)); w.Write((byte)ppyeo.Length); for (int i = 0; i < ppyeo.Length; i++) { var om = ppyeo[i].localPosition - swi[i]; bool mi = om.sqrMagnitude > 1e-6f && ppyeo[i].name != "Tuft"; w.Write(mi); if (mi) w.Sseu(om); w.Sseu(ppyeo[i].localRotation); } }); try { Bichum.Bonaegi(si, Iyagi.BiHane, ppyeo); } catch (System.Exception e) { Debug.LogException(e); }
        }
    }
}
#endif
