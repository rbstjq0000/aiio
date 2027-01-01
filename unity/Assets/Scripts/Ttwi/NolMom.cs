using System.Collections.Generic;
using UnityEngine;

// 놀이하는 몸. 얼음땡에서 쓰는 몸(Ttwigi)을 딴 놀이가 빌려 씀
// 뛰고 걷는 건 사람이 만든 동작 그대로. 손으로 뭘 하는 동안은 놀이가 장마다 자세를 짜 줌(jja)
// 입이나 손이 닿을 자리를 주면 몸이 거기에 딱 맞고, 자세가 바뀌는 사이는 알아서 이어짐. 손놀림이 간 만큼 몸이 가게 하려고 만든 것
public partial class Ttwigi
{
    public class TamNol : Tam
    {
        public System.Action<TamNol, float> jja, mat; public Jase a; public Vector3 ip; public float ipW;      // jja는 자세, mat은 뼈를 놓은 다음 손발 댈 자리. ip는 입이 가 있을 자리(세상)
        public float Dari0 => t.L; public Transform Me => T; public float Sec => age;
        public override void Tick(In i, float dt) { }
        public override void Pose(Jase p, float dt) { a = p; nul = 0; ipW = 0; jja?.Invoke(this, dt); }
        public override void Mat(float dt)
        {
            if (ipW > 0) { var d = ip - Ip; float m = d.magnitude; if (m > .16f) d *= .16f / m; t.b[0].t.position += d * ipW; } mat?.Invoke(this, dt);
        }
        // 지금 입이 있는 자리
        public Vector3 Ip { get { var h = t.b[3].t; return h.position + h.rotation * Quaternion.Inverse(t.b[3].rest) * new Vector3(0, .062f, .131f); } }
        // 뼈에 붙은 자리. bone은 Jase.Hips 같은 것, off는 그 뼈에서 몸 기준으로 떨어진 만큼
        public Vector3 Spot(int bone, Vector3 off) { var h = t.b[bone].t; return h.position + h.rotation * Quaternion.Inverse(t.b[bone].rest) * off; }
        public Vector3 Mureup(int i) => T.TransformPoint(t.mureup[i]);      // 무릎. 다리는 손보다 나중에 놓으니 바로 앞 장 것
        public Quaternion Turn(int bone) => t.b[bone].t.rotation * Quaternion.Inverse(t.b[bone].rest); public Vector3 To(float x, float y, float z) => T.rotation * new Vector3(x, y, z);

        // ── 자세 짜는 도구 ── 다 몸 기준. x 자기 오른쪽, y 위, z 앞. 각도는 앞으로 숙이면 x가 +, 자기 왼쪽으로 기울면 z가 +
        public void Eong(float x, float y, float z) => a.hip = new Vector3(x, y, z) / t.L;                      // 엉덩이를 옮김(미터)
        public void Deung(float p, float y = 0, float r = 0, float low = .30f, float mid = .65f) { for (int i = 0; i < 3; i++) { float k = i == 0 ? low : i == 1 ? mid : 1; a.q[i] = Quaternion.Euler(p * k, y * k, r * k); } }      // 등. 아래부터 나눠서 굽음
        public void Gogae(float p, float y = 0, float r = 0) => a.q[3] = Quaternion.Euler(p, y, r);
        public void Pal(int i, Vector3 up, Vector3 fore, float k = 1) => t.Arm(a, i, up.normalized, fore.normalized, k, k);      // 위팔이랑 아래팔이 뻗은 쪽
        public void Pal2(float ux, float uy, float uz, float fx, float fy, float fz, float k = 1) { for (int i = 0; i < 2; i++) { float s = Sd(i); Pal(i, new Vector3(ux * s, uy, uz), new Vector3(fx * s, fy, fz), k); } }
        // 발. 서 있을 때 자리에서 옮긴 만큼(미터). toe는 발끝 내린 각도, out_은 발끝이 바깥을 보는 각도
        public void Bal(int i, float x, float y, float z, float toe = 0, float out_ = 11, float knee = .2f) { float s = Sd(i); a.ankle[i] = new Vector3(x * s, y, z) / t.L; a.q[Jase.Foot + i] = Quaternion.Euler(toe, out_ * s, 0); a.pole[i] = new Vector3(knee * s, 0, 1).normalized; }
        // 까치발. 앞꿈치는 그 자리에 두고 뒤꿈치를 듦. up은 뒤꿈치가 들린 높이(미터)
        public void Kkachi(int i, float x, float z, float up, float out_ = 8) { float s = Sd(i), ay = t.ankleRest[i].y, r = Mathf.Clamp(up / .115f, 0, 1.05f), c = Mathf.Cos(r), n = Mathf.Sin(r); var toe = new Vector3(0, -ay, .088f); var q = new Vector3(0, toe.y * c - toe.z * n, toe.z * c + toe.y * n); a.ankle[i] = new Vector3(x * s, toe.y - q.y, z + toe.z - q.z) / t.L; a.q[Jase.Foot + i] = Quaternion.Euler(r * Mathf.Rad2Deg, out_ * s, 0); a.pole[i] = new Vector3(.2f * s, 0, 1).normalized; }
        // 정해 둔 동작에서 꺼내 옴. u는 0~1(도는 동작)이나 몇 번째 장. deung은 어른 등 펴기
        public void Dongjak_(string n, float u, bool jang = false, float k = 1, float deung = .6f) { var d = global::Dongjak.Get(n); if (jang) d.At(u, t.t0); else d.Loop(u, t.t0); Straight(t.t0, deung * .5f, deung); a.To(t.t0, k); }

        // ── 손발 대기 ── at은 손바닥 한가운데가 닿을 자리, na는 손바닥이 보는 쪽, son은 손가락이 뻗은 쪽(다 세상 기준). jwi는 쥔 만큼
        public void Son(int i, Vector3 at, Vector3 na, Vector3 son, float jwi = 0, Vector3? elbow = null, float rad = 0, int bb = -1) { var h = H(i); h.bb = bb; h.bar = Vector3.zero; h.lay = 0; h.palm = na; h.flat = son; h.hold = jwi; h.rad = rad; h.pole = elbow ?? Vector3.zero; h.Set(at); if (jwi <= 0) h.grip = 0; }
        // 막대를 쥠. bar는 막대가 뻗은 쪽
        public void Bong(int i, Vector3 at, Vector3 bar, Vector3 na, float rad = .017f, Vector3? elbow = null) { var h = H(i); h.bb = -1; h.bar = bar; h.lay = 0; h.palm = na; h.flat = Vector3.zero; h.hold = 1; h.rad = rad; h.pole = elbow ?? Vector3.zero; h.Set(at); }
        public void Nwa(int i) => H(i).Off(); public void Nwa() { Nwa(0); Nwa(1); }
        public void Dideum(int i, Vector3 at, Quaternion foot, bool toe = false) { var f = F(i); f.foot = foot; f.toe = toe; f.pole = Vector3.zero; f.Set(at); } public void Tte(int i) => F(i).Off();
        // 뒷짐. 한 손이 다른 손목을 잡음
        public void Dwitjim(float low = 0)
        {
            var c = Turn(Jase.Spine); Vector3 B(float x, float y, float z) => c * new Vector3(x, y, z); var o = Spot(Jase.Spine, new Vector3(0, -.028f - low, -.128f)); Son(1, o + B(.012f, .012f, 0), B(0, .1f, -1), B(1, -.32f, .10f), .35f, B(-1, -.25f, -.45f)); Son(0, o + B(-.004f, -.012f, -.030f), B(0, .1f, 1), B(-1, -.30f, .06f), .85f, B(1, -.25f, -.45f));
        }
        public override void Begin() { foreach (var l in new[] { H(0), H(1), F(0), F(1) }) { l.bar = l.flat = l.pole = Vector3.zero; l.lay = 0; l.speed = 11; } }
    }
}

// 출렁이는 값. hz는 빠르기, damp는 멎는 정도(1이면 안 지나침). 손은 마우스에 바로 붙이고 몸통이랑 머리만 이걸로 늦게
public struct Chul { public float x, v; public float To(float to, float hz, float damp, float dt) { float o = hz * 6.2832f; int n = Mathf.Clamp(Mathf.CeilToInt(dt * o / .25f), 1, 40); float h = Mathf.Min(dt, .1f) / n; for (int i = 0; i < n; i++) { v += ((to - x) * o * o - 2 * damp * o * v) * h; x += v * h; } return x; } public void Put(float to) { x = to; v = 0; } }
public struct Chul3 { public Vector3 x, v; public Vector3 To(Vector3 to, float hz, float damp, float dt) { float o = hz * 6.2832f; int n = Mathf.Clamp(Mathf.CeilToInt(dt * o / .25f), 1, 40); float h = Mathf.Min(dt, .1f) / n; for (int i = 0; i < n; i++) { v += ((to - x) * o * o - 2 * damp * o * v) * h; x += v * h; } return x; } public void Put(Vector3 to) { x = to; v = Vector3.zero; } }

[DefaultExecutionOrder(57)]
public class NolMom : MonoBehaviour
{
    public FolkAnim f; public Acting a; public Ttwigi t; public Nyam nyam; public Ttwigi.TamNol nol; public bool on; public string who; CharacterController cc; bool ccWas; Texture2D face, shown; float faceT; bool any;
    public Vector3 Lips => nyam.Lips; public Vector3 Head => f.HeadBone.position + Vector3.up * .11f;

    // 몸 갈아타기. 장면에 서 있던 사람 그대로 씀. 끝나면 Off
    public static NolMom On(FolkAnim f)
    {
        var m = f.GetComponent<NolMom>(); if (!m) { m = f.gameObject.AddComponent<NolMom>(); m.Bind(f); } if (m.on) return m; m.on = true; m.enabled = true; m.cc = f.GetComponent<CharacterController>(); m.ccWas = m.cc && m.cc.enabled; f.speed = f.dash = f.crouch = f.hop = f.lean = f.arms = 0; f.fold[0] = f.fold[1] = 0; foreach (var g in f.grip) g.w = 0; if (m.a) { m.a.Off(); m.a.reachW = m.a.reachW2 = 0; } f.hold = true; m.t.Kyeogi(); m.t.bot = () => default; m.nol = null; m.Seo(); return m;
    }
    void Bind(FolkAnim g)
    {
        f = g; a = f.GetComponent<Acting>(); who = Moseup.Ireum_(f.gameObject); nyam = Nyam.Of(f); t = f.GetComponent<Ttwigi>(); if (t) return;
        foreach (var s in f.GetComponentsInChildren<SkinnedMeshRenderer>())      // 뼈를 처음 자세로 돌려 놓고 잼
        {
            var bs = s.bones; var bp = s.sharedMesh.bindposes; var w = s.transform.localToWorldMatrix; var l = new List<int>(); for (int i = 0; i < bs.Length; i++) if (bs[i]) l.Add(i); int Deep(Transform x) { int n = 0; while (x && x != f.transform) { x = x.parent; n++; } return n; } l.Sort((x, y) => Deep(bs[x]).CompareTo(Deep(bs[y]))); foreach (int i in l) { var q = w * bp[i].inverse; bs[i].SetPositionAndRotation(q.GetPosition(), q.rotation); }
        }
        if (!f.TryGetComponent<CharacterController>(out var c)) { c = f.gameObject.AddComponent<CharacterController>(); c.height = 1.24f; c.radius = .17f; c.center = new Vector3(0, .64f, 0); c.stepOffset = .22f; c.skinWidth = .02f; c.enabled = false; } bool was = c.enabled; c.enabled = false; foreach (var q in f.GetComponentsInChildren<Collider>()) if (q != c) q.enabled = false; f.gameObject.layer = 2;
        t = f.gameObject.AddComponent<Ttwigi>(); t.mom = true; t.Around(9); t.enabled = false; c.enabled = was;
    }
    public void Off() { if (!on) return; on = false; Pyo(null); if (shown) { f.Over(null); shown = null; } nyam.Stop(); if (t) { t.bogi = null; t.Kkeugi(); } if (cc) cc.enabled = ccWas; f.hold = false; enabled = false; nol = null; }

    // 자세를 장마다 짬. 앞 자세가 붙잡고 있던 손발은 놓음(안 놓으면 몸만 돌고 주먹은 허공에 남음). ieo는 앞 자세에서 이어지는 시간
    public void Jja(System.Action<Ttwigi.TamNol, float> jja, System.Action<Ttwigi.TamNol, float> mat = null, float ieo = .26f) { if (nol != null && t.tam == nol) { t.Ieo(ieo); nol.jja = jja; nol.mat = mat; nol.age = 0; t.Notja(); } else { nol = new Ttwigi.TamNol { jja = jja, mat = mat }; t.Ta(nol); t.Ieo(ieo); } }
    // 그냥 서 있기
    public void Seo(float ieo = .26f) => Jja((q, dt) => { }, null, ieo);
    // 뛰거나 걷기. 어디로(세상 x, z), 질주, 걷기, 점프를 장마다 돌려줌
    public void Ttwi(System.Func<(Vector2, bool, bool, bool)> how, Vector3 v = default) { t.bot = how; if (t.tam != null) t.Naeri(v, true); nol = null; }
    public void Put(Vector3 at, float yaw) { t.Put(at, yaw); if (nol != null) { var n = nol; nol = null; Jja(n.jja, n.mat, .01f); } }

    // 놀이 얼굴(Resources/Eolgul). 앙다뭄, 아야, 헥헥, 혀빼꼼… 없으면 원래 얼굴 그대로. sec을 주면 그만큼만
    public void Pyo(string n, float sec = 0) { face = n == null ? null : Geurim.Get("Eolgul/" + who + "_" + n); faceT = sec > 0 ? sec : 1e9f; }
    AudioSource ear_; public AudioSource Ear { get { if (!ear_) { ear_ = gameObject.AddComponent<AudioSource>(); ear_.playOnAwake = false; ear_.spatialBlend = .7f; ear_.minDistance = 2; ear_.maxDistance = 20; ear_.rolloffMode = AudioRolloffMode.Linear; } return ear_; } }
    // 원래 얼굴 일곱(0 보통 1 눈 감음 2 함박웃음 3 깜짝 4 시무룩 5 노려봄 6 기합)
    public void Eol(int i) { if (a) a.Face(i); }
    void LateUpdate() { if ((faceT -= Time.deltaTime) < 0) face = null; if (nyam.Eol >= 0) { shown = null; return; } if (face != shown) { shown = face; f.Over(face); } }      // 먹는 얼굴이 먼저. 그게 걷히면 다시 붙임
}

// 그림 꺼내기. 시험 때 -geurim 폴더를 주면 거기 있는 png를 먼저 봄. 다시 안 뽑고도 그림을 바꿔 보려고
public static class Geurim
{
    static readonly Dictionary<string, Texture2D> all = new Dictionary<string, Texture2D>(); static string dir;
    // 시험할 때 그림이랑 글을 새로 안 뽑고 바로 읽는 폴더(-geurim). 없으면 null
    public static string Dir { get { if (dir == null) { var ar = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(ar, "-geurim"); dir = i > 0 && i + 1 < ar.Length ? ar[i + 1] : ""; } return dir == "" ? null : dir; } }
    public static Texture2D Get(string n)
    {
        if (all.TryGetValue(n, out var t)) return t;
#if MAKCHA_TEST || DEVELOPMENT_BUILD
        if (dir == null) { var ar = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(ar, "-geurim"); dir = i > 0 && i + 1 < ar.Length ? ar[i + 1] : ""; }
        if (dir != "") { var p = System.IO.Path.Combine(dir, n + ".png"); if (System.IO.File.Exists(p)) { t = new Texture2D(2, 2, TextureFormat.RGBA32, true, false) { wrapMode = TextureWrapMode.Clamp, name = n }; t.LoadImage(System.IO.File.ReadAllBytes(p)); return all[n] = t; } }
#endif
        return all[n] = Resources.Load<Texture2D>(n);
    }
}
