using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

// 말하고 들을 때 하는 몸짓. 말 절반은 고개랑 몸만 움직이고, 손은 할 말에 맞을 때만 한쪽씩 들었다 내림. 안 쓸 때는 발로 땅 파기, 뒷짐 같은 제 버릇
// 위팔이 먼저 가고 아래팔이 조금 늦게 오고 끝에서 살짝 지나침. 손끝은 뒤에 도는 Momjit이 마무리. 빌드 없이 보기는 ./shot.sh sonjit <나갈파일.png> [이름,이름]
[DefaultExecutionOrder(53)]
public class Sonjit : MonoBehaviour
{
    class Arm { public Transform U, L, H; public Vector3 u, f, vu, vf, tu, tf, palm, hp, ep; public float want, cur, hz, pw, lift, lw, firm, off, len, len2; public bool point, on; }
    readonly Arm[] a = { new Arm(), new Arm() }; Transform[] t; Quaternion[] r; Vector3[] at; FolkAnim folk; Acting act; Momjit mom; [System.NonSerialized] public Baeu b; float k = 1, seed; bool ready;

    // 지금 하는 것. g 손짓, p 버릇, n 고갯짓
    string g = "", p = "", n = ""; float gt, gT, pt, pT, nt, nT; int gs, ps, ns; Vector3? aim; [System.NonSerialized] public int mood; public string Now => g != "" ? g : p; public bool Busy => g != "";
    Vector3 bo, hd, hp, ti, bo_, vb, hd_, vh, hp_, vp, ti_, vt; readonly Vector3[] an = new Vector3[2], tp = new Vector3[2], an_ = new Vector3[2], va = new Vector3[2], tp_ = new Vector3[2], vq = new Vector3[2]; float dig, hop;

    public static Sonjit On(Baeu b) { var s = b.GetComponent<Sonjit>(); if (!s) s = b.gameObject.AddComponent<Sonjit>(); s.b = b; s.Init(); return s; }
    void Init()
    {
        if (ready) return; folk = GetComponent<FolkAnim>(); if (!folk) return; act = GetComponent<Acting>(); mom = GetComponentInChildren<Momjit>(); folk.Ppyeo(out t, out r, out at); k = at[4].y / .872f; seed = Mathf.Repeat(Mathf.Abs(name.GetHashCode()) * .00013f, 50);
        for (int i = 0; i < 2; i++) { var m = a[i]; m.U = t[4 + 2 * i]; m.L = t[5 + 2 * i]; m.H = null; foreach (var x in m.L.GetComponentsInChildren<Transform>(true)) if (x.name == (i == 0 ? "HandL" : "HandR")) m.H = x; if (m.H) { m.len = (m.L.position - m.U.position).magnitude; m.len2 = (m.H.position - m.L.position).magnitude + .032f * k; } } ready = true; rest = Random.Range(.6f, 3f); hanson = b && b.who == "선생님";      // 출석부가 왼팔에 붙어 있음
   
    }

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z); static float Sin(float x) => Mathf.Sin(x * 6.2832f); static float Ss(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }
    static float En(float t, float T, float i, float o) => Ss(t / i) * Ss((T - t) / o);
    static void Sp(ref Vector3 x, ref Vector3 v, Vector3 to, float hz, float d, float dt) { float o = hz * 6.2832f; int c = Mathf.CeilToInt(dt * o / .25f); float h = dt / Mathf.Max(1, c); for (int i = 0; i < c; i++) { v += ((to - x) * o * o - 2 * d * o * v) * h; x += v * h; } }

    // ── 팔 ── 위팔이랑 아래팔이 갈 쪽을 줌(가슴 기준. 바깥이 +x). cur는 손 쥔 정도, hz는 빠르기
    Quaternion C, Ci; Quaternion Fr(int i) => t[i].rotation * Quaternion.Inverse(r[i]);
    void A(int i, Vector3 u, Vector3 f, float cur = -1, float hz = 2.8f) { if (i == 1) { u.x = -u.x; f.x = -f.x; } Raw(i, u, f, cur, hz); }
    void Raw(int i, Vector3 u, Vector3 f, float cur, float hz) { var m = a[i]; m.tu = u.normalized; m.tf = f.normalized; m.want = 1; m.cur = cur; m.hz = hz; m.firm = 1; }
    void P(int i, Vector3 n, float w = 1) { if (i == 1) n.x = -n.x; a[i].palm = n; a[i].pw = w; }
    // 손을 어디 갖다 댐. pole은 팔꿈치가 나갈 쪽
    void R(int i, Vector3 w, Vector3 pole, float cur = -1, float hz = 2.8f)
    {
        var m = a[i]; if (i == 1) pole.x = -pole.x; var d = Ci * (w - m.U.position); float D = Mathf.Clamp(d.magnitude, Mathf.Abs(m.len - m.len2) + .02f, (m.len + m.len2) * .995f); d.Normalize(); pole = Vector3.ProjectOnPlane(pole, d).normalized; float c = Mathf.Clamp((m.len * m.len + D * D - m.len2 * m.len2) / (2 * m.len * D), -1, 1); var e = d * (m.len * c) + pole * (m.len * Mathf.Sqrt(1 - c * c)); Raw(i, e, d * D - e, cur, hz);
    }
    // 몸에 붙은 자리. 처음 자세에서 잰 애들 자리를 그 뼈가 움직인 만큼 옮김. 0 골반, 1 허리, 2 가슴
    Vector3 On_(int j, int i, float x, float y, float z) => t[j].position + Fr(j) * (V(i == 0 ? x : -x, y, z) * k - at[j]); Vector3 Meori(int i, float x, float y, float z) => t[3].position + Fr(3) * (V(i == 0 ? x : -x, y, z) * k); Vector3 Ip(int i, float x, float y, float z) => folk.Mouth + Fr(3) * (V(i == 0 ? x : -x, y, z) * k);
    // 다른 쪽 손이 바로 앞 장에 있던 자리. 지금 뼈는 아직 팔을 내린 채라 이걸로 봄
    Vector3 Was(int i) => t[2].position + C * a[i].hp; Vector3 Pal(int i) => t[2].position + C * a[i].ep;
    Vector3 To(Vector3 w, int i) { var d = Ci * (w - a[i].U.position); return d.normalized; }

    // ── 손짓 ── t 지난 초, T 다 하는 초, s 쓰는 손(0 오른손)
    static readonly Dictionary<string, float> Len = new Dictionary<string, float> { { "손사래", 1.15f }, { "으쓱", 1.15f }, { "한손으쓱", 1.05f }, { "가리킴", 1.35f }, { "너", 1.0f }, { "나", 1.05f }, { "가자", .95f }, { "이리와", 1.35f }, { "주먹", 1.05f }, { "콩콩", .95f }, { "발구르기", 1.0f }, { "설명", 1.9f }, { "두손설명", 2.2f }, { "세기", 1.9f }, { "웃음", 1.6f }, { "움찔", .6f }, { "한숨", 1.7f }, { "턱짓", .75f }, { "크게", 1.25f }, { "머리긁", 1.6f }, { "코", .95f }, { "안경", .95f }, { "휘저음", .85f }, { "귀찮", .8f }, { "내밀기", 1.3f }, { "귀막", 1.6f }, { "이마", 1.3f }, { "비밀", 1.6f } };
    static readonly HashSet<string> NoArm = new HashSet<string> { "콩콩", "한숨", "턱짓", "발구르기" };
    public static bool Has(string s) => Len.ContainsKey(s) || Beo.ContainsKey(s) || s is "끄덕" or "도리" or "갸웃";
    void Jit(string q, float t, float T, int s)
    {
        float sd = s == 0 ? 1 : -1, e = En(t, T, .16f, .26f), left = T - t; int o = 1 - s;
        switch (q)
        {
            // 아니야. 손바닥을 앞으로 하고 흔듦
            case "손사래": { float w = Sin((t - .14f) * 2.6f); if (left > .16f) { A(s, V(.32f, -.80f, .50f), V(.05f + .42f * w, .86f, .44f), .04f, 4.6f); P(s, V(0, 0, 1)); } hd.y += 8 * sd * Sin(t * 1.8f) * e; bo.x -= 3 * e; hd.z += 3 * sd * e; break; }
            case "휘저음": { if (t < .22f) A(s, V(.30f, -.78f, .55f), V(-.30f, .55f, .78f), .1f, 4.2f); else if (left > .22f) A(s, V(.62f, -.68f, .40f), V(.80f, .10f, .58f), .05f, 4.6f); hd.y -= 6 * sd * e; bo.y += 6 * sd * e; break; }
            case "귀찮": { if (left > .3f) A(s, V(.34f, -.80f, .50f), t < .2f ? V(.05f, .70f, .70f) : V(.30f, -.25f, .92f), .1f, 5); P(s, V(0, -1, .3f), .6f); hd.y -= 12 * sd * e; hd.x += 4 * e; break; }
            // 어깨를 올리고 손바닥을 위로
            case "으쓱": case "한손으쓱": { for (int i = 0; i < 2; i++) { if (q == "한손으쓱" && i != s) continue; if (left > .18f) { A(i, V(.24f, -.94f, .24f), V(.72f, .30f, .62f), .08f, 3.4f); P(i, V(.2f, 1, 0)); } a[i].lift = .020f * e; } hd.z += 9 * sd * e; hd.x -= 2 * e; bo.x -= 2.5f * e; break; }
            case "가리킴": { var w = aim ?? transform.position + transform.forward * 4 + Vector3.up * .9f; var d = To(w, s); float jab = t < .2f ? -.12f : 0; if (left > .22f) Raw(s, d * .85f + V(.10f * sd, -.34f + jab, 0), d + V(0, jab, 0), .95f, 3.6f); a[s].point = true; var y = Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -50, 50); bo.y += y * .22f * e; bo.x += 3 * e; hd.x -= 2 * e; break; }
            // 손가락으로 콕콕
            case "너": { var w = aim ?? transform.position + transform.forward * 1.2f + Vector3.up * .9f * k; var d = To(w, s); float up = Sin(t * 2.6f - .2f); if (left > .20f) Raw(s, V(.26f * sd, -.84f, .48f), d + V(0, .16f + .20f * up, 0), .95f, 4.4f); a[s].point = true; hd.x += 3 * up * e; bo.x += 4 * e; break; }
            case "나": { if (left > .24f) { float pat = .012f * Mathf.Max(0, Sin(t * 2.4f)); R(s, On_(2, s, .012f, .775f, .125f + pat), V(1.1f, -.8f, .1f), .12f, 3.4f); } hd.x -= 4 * e; bo.x -= 3 * e; break; }
            // 뒤에서 앞으로 크게. 몸도 그쪽으로
            case "가자": { if (t < .20f) A(s, V(.30f, -.90f, -.34f), V(.10f, -.95f, .30f), .5f, 4); else if (left > .28f) A(s, V(.34f, -.52f, .78f), V(.12f, .22f, .97f), .10f, 4.2f); bo.y += (t < .20f ? 9 : -10) * sd * e; hp.z += .03f * e; ti.x += 3 * e; break; }
            case "이리와": { float w = Ss(.5f + .9f * Sin(t * 2.2f)); if (left > .20f) A(s, V(.28f, -.46f, .84f), V(.06f, .42f - .78f * w, .90f), .02f + .72f * w, 4.6f); P(s, V(0, -1, 0)); hd.x += 5 * w * e; bo.x += 2 * e; break; }
            case "주먹": { float w = Sin(t * 2.7f); if (left > .20f) A(s, V(.34f, -.88f, .34f), V(.02f, .62f + .34f * w, .72f), .98f, 5); hd.x -= 4 * w * e; bo.x += (3 + 2 * w) * e; break; }
            // 신나서 제자리에서 콩콩
            case "콩콩": { float w = Mathf.Abs(Mathf.Sin(t / .30f * Mathf.PI)); if (t < .90f) hop = .055f * w; for (int i = 0; i < 2; i++) if (left > .15f) A(i, V(.52f, -.82f, .08f + .10f * w), V(.30f, -.42f + .30f * w, .82f), .9f, 5); hp.y -= .05f * (1 - w) * e; break; }
            case "발구르기": { int i = Mathf.FloorToInt(t / .26f); float u = Mathf.Repeat(t, .26f) / .26f; if (i < 3) { an[i % 2 == 0 ? s : o].y += .24f * Mathf.Sin(Mathf.Clamp01(u * 1.25f) * Mathf.PI); hp.y -= .03f * Mathf.Clamp01(u * 4 - 3); } for (int j = 0; j < 2; j++) if (left > .2f) A(j, V(.34f, -.92f, -.06f), V(.22f, -.80f, .54f), 1, 4); bo.x += 5 * e; hd.x -= 3 * e; break; }
            // 손바닥을 위로 하고 말마디마다 안에서 바깥으로 폄
            case "설명": { float w = Ss(.5f - .75f * Mathf.Cos(t * 5.0f)); if (left > .30f) { A(s, V(.25f, -.90f, .34f - .10f * w), V(-.42f + .90f * w, .16f - .10f * w, .88f), .14f, 3.6f); P(s, V(.1f, .85f, .5f), .8f); } bo.y += (3 - 6 * w) * sd * e; hd.y -= 4 * sd * (w - .5f) * e; break; }
            // 두 손을 마주 보게 해서 이쪽저쪽에 놓아 보임
            case "두손설명": { float w = (float)System.Math.Tanh(2.6f * Sin(t * .62f)); for (int i = 0; i < 2; i++) if (left > .32f) { float z = (i == 0 ? 1 : -1) * w; A(i, V(.24f + .10f * z, -.90f, .34f), V(-.06f + .40f * z, .06f + .16f * Mathf.Abs(Mathf.Cos(t * 3.9f)), .94f), .10f, 3.4f); P(i, V(-1, .1f, .1f), .9f); } bo.y += 7 * w * e; hd.y += 5 * w * e; break; }
            // 한 손을 펴고 딴 손 검지로 짚어 가며 셈
            case "세기": { if (left > .26f) { A(o, V(.26f, -.90f, .36f), V(-.42f, .18f, .90f), .02f, 3.2f); P(o, V(.1f, .9f, -.5f)); float w = Sin(t * 2.1f); R(s, Was(o) + C * V(.012f * sd * Mathf.Floor(t * 2.1f), .058f + .034f * Mathf.Max(0, w), .020f) * k, V(1, -.8f, 0), .95f, 4.2f); a[s].point = true; } hd.x += 11 * e; break; }
            // 배를 잡고 앞으로 꺾임
            case "웃음": { float w = Sin(t * 4.4f); if (left > .30f) R(s, On_(1, s, -.020f, .690f, .130f), V(1.1f, -1, -.2f), .30f, 3.2f); bo.x += (15 + 2.5f * w) * e; hd.x -= (7 - 3 * w) * e; hp.y -= .035f * e; hp.z -= .03f * e; a[0].lift = a[1].lift = .010f * (1 + w) * e; break; }
            case "움찔": { for (int i = 0; i < 2; i++) if (t < .30f) A(i, V(.40f, -.84f, .36f), V(.16f, .30f, .94f), .2f, 5.2f); bo.x -= 9 * e; hd.x -= 4 * e; hp.z -= .05f * e; break; }
            case "한숨": { float u = Ss(t / .6f), d = Ss((t - .6f) / .35f) * Ss(left / .5f); a[0].lift = a[1].lift = .018f * u * (1 - Ss((t - .55f) / .3f)); bo.x += -4 * u * (1 - Ss((t - .55f) / .3f)) + 9 * d; hd.x += -6 * u * (1 - Ss((t - .55f) / .3f)) + 15 * d; hp.y -= .02f * d; break; }
            case "턱짓": { hd.x -= 13 * En(t, T, .14f, .3f); hd.y += 6 * sd * e; bo.x += 3 * e; break; }
            // 이만큼. 모았다가 크게 벌림
            case "크게": { for (int i = 0; i < 2; i++) { if (t < .22f) A(i, V(.30f, -.84f, .45f), V(-.38f, .30f, .87f), .1f, 4.4f); else if (left > .28f) A(i, V(.78f, -.44f, .44f), V(.56f, .52f, .64f), .02f, 3.8f); P(i, V(-.6f, 0, .8f), .8f); } bo.x -= 5 * e; hd.x -= 5 * e; break; }
            case "머리긁": { if (left > .32f) R(s, Meori(s, .158f, .165f + .013f * Sin(t * 4.6f), -.030f + .008f * Sin(t * 4.6f + .2f)), V(1, -.05f, .1f), .36f, 3.2f); P(s, V(-1, 0, 0), .8f); hd.z -= 7 * sd * e; hd.x += 5 * e; break; }
            case "코": { if (left > .24f) R(s, Ip(s, .016f + .030f * Sin(t * 2.4f), .004f, .020f), V(1, -.55f, .1f), .75f, 4); hd.x += 3 * e; hd.y -= 5 * sd * Sin(t * 2.4f) * e; break; }
            case "안경": { if (left > .26f) R(s, Ip(s, .012f, .014f + (t > .42f ? .012f : 0), .034f), V(.55f, -1, .1f), .95f, 3.8f); P(s, V(-.4f, 0, -1), .8f); a[s].point = true; hd.x += 3 * e; break; }
            case "내밀기": { if (left > .26f) { A(s, V(.22f, -.80f, .56f), V(.02f, .10f, .99f), .06f, 3.4f); P(s, V(0, 1, 0)); } bo.x += 4 * e; break; }
            case "귀막": { for (int i = 0; i < 2; i++) if (left > .3f) { R(i, Meori(i, .150f, .125f, .015f), V(1, -.1f, .1f), .05f, 3.8f); P(i, V(-1, 0, 0)); } hd.x += 9 * e; bo.x += 6 * e; hd.y += 6 * Sin(t * 2) * e; break; }
            case "이마": { if (left > .3f) { R(s, Ip(s, .012f, .115f, .012f), V(1, -.15f, .2f), .10f, 3.6f); } hd.x += 11 * e; bo.x += 4 * e; break; }
            // 귓속말. 손으로 입 옆을 가림
            case "비밀": { if (left > .3f) { R(s, Ip(s, .066f, .010f, .050f), V(1, -.8f, .1f), .06f, 3.4f); P(s, V(-1, 0, .2f)); } bo.x += 8 * e; hd.y -= 8 * sd * e; break; }
        }
    }

    // ── 버릇 ── 가만히 있을 때 바탕에 깔림. 숫자는 짧게는, 길게는
    static readonly Dictionary<string, Vector2> Beo = new Dictionary<string, Vector2> { { "발장난", new Vector2(1.8f, 3.4f) }, { "배배", new Vector2(2.4f, 4.4f) }, { "까닥", new Vector2(1.6f, 3f) }, { "뒷짐", new Vector2(4, 8) }, { "팔짱", new Vector2(5, 10) }, { "허리손", new Vector2(4, 8) }, { "한손허리", new Vector2(4, 8) }, { "팔흔들", new Vector2(2, 3.4f) }, { "옷자락", new Vector2(3, 6) }, { "배문질", new Vector2(2, 3.4f) }, { "하품", new Vector2(2.2f, 2.4f) }, { "머리넘김", new Vector2(1.2f, 1.4f) }, { "팔잡기", new Vector2(4, 8) }, { "두리번", new Vector2(1.6f, 2.8f) }, { "땅보기", new Vector2(1.6f, 3f) }, { "목긁", new Vector2(1.4f, 2f) }, { "다리긁", new Vector2(1.5f, 1.9f) } };
    float Heo => k > 1.25f ? .672f : .615f;      // 허리춤. 어른은 다리가 길어서 더 높음
    static readonly HashSet<string> Two = new HashSet<string> { "뒷짐", "팔짱", "옷자락", "팔흔들", "팔잡기" };      // 두 손을 다 쓰는 버릇. 손짓을 하면 풂
    void Beoreut(string q, float t, float T, int s)
    {
        float sd = s == 0 ? 1 : -1, e = En(t, T, .3f, .35f), left = T - t; int o = 1 - s; bool on = left > .2f;
        switch (q)
        {
            case "발장난": dig = e; folk.jDigF = s; folk.jDigW += Time_ * 10.5f; hd.x += 17 * e; break;
            // 몸을 비비 꼼. 팔은 힘 빼고 따라감
            case "배배": { float w = Sin(t * .55f) * e; bo.y += 19 * w; ti.y += 9 * w; hp.x += .02f * w; hd.y -= 5 * w; for (int i = 0; i < 2; i++) if (on) { float z = (i == 0 ? 1 : -1) * w; A(i, V(.20f, -.97f, -.02f - .26f * z), V(.10f - .10f * z, -.94f, .20f - .34f * z), -1, 2.0f); } break; }
            case "까닥": { float w = Mathf.Max(0, Sin(t * 1.15f)) * e; for (int i = 0; i < 2; i++) { tp[i].x += 17 * w; } hp.y += .055f * w; break; }
            case "뒷짐": { float w = Sin(t * .32f); if (on) for (int i = 0; i < 2; i++) R(i, On_(1, i, .030f, i == s ? .600f : .585f, -.140f), V(1, -.8f, -.55f), .5f, 2.2f); hp.x += .035f * w * e; ti.z += 3 * w * e; bo.x -= 3 * e; break; }
            case "팔짱": { if (on) { R(s, On_(2, s, -.075f, .790f, .140f), V(1.2f, -1, .15f), .45f, 2.4f); R(o, On_(2, o, -.045f, .745f, .160f), V(1.2f, -1, .15f), .55f, 2.4f); } bo.x -= 2 * e; ti.z += 2 * sd * e; break; }
            case "허리손": { if (on) for (int i = 0; i < 2; i++) R(i, On_(0, i, .150f, Heo, .035f), V(1, -.25f, -.35f), .55f, 2.5f); bo.x -= 3 * e; break; }
            case "한손허리": { if (on) R(s, On_(0, s, .150f, Heo, .035f), V(1, -.25f, -.35f), .55f, 2.5f); ti.z += 3 * sd * e; hp.x += .025f * sd * e; break; }
            // 두 팔을 앞뒤로 흔들다 앞에서 손뼉
            case "팔흔들": { float w = Sin(t * .95f - .25f); if (on) for (int i = 0; i < 2; i++) A(i, V(.20f - .22f * Mathf.Max(0, w), -.95f, .52f * w), V(.06f - .40f * Mathf.Max(0, w), -.80f, .58f * w + .18f), .25f, 3.4f); bo.x -= 3 * w * e; ti.x += 2 * w * e; break; }
            case "옷자락": { if (on) for (int i = 0; i < 2; i++) R(i, On_(1, i, .046f + .006f * Sin(t * 1.7f + i * .4f), .590f + .008f * Sin(t * 1.3f + i * .5f), .125f), V(.8f, -1, -.2f), .72f, 2.6f); hd.x += 9 * e; break; }
            case "배문질": { if (on) { R(s, On_(1, s, -.010f + .030f * Sin(t * 1.1f), .680f + .026f * Sin(t * 1.1f + .25f), .128f), V(1.1f, -1, -.2f), .08f, 3); P(s, V(0, 0, -1), .7f); } bo.x -= 3 * e; hd.x += 5 * e; break; }
            case "하품": { float u = Ss(t / .5f) * Ss(left / .6f); if (t > .15f && left > .5f) { R(s, Ip(s, .006f, -.028f, .040f), V(1, -.5f, .1f), .12f, 2.8f); P(s, V(0, 0, -1), .8f); } bo.x -= 6 * u; hd.x -= 11 * u; a[0].lift = a[1].lift = .014f * u; break; }
            case "머리넘김": { float u = Ss((t - .3f) / .5f); if (left > .28f) R(s, Meori(s, .150f, .150f - .035f * u, .075f - .085f * u), V(1, -.1f, .1f), .25f, 3.2f); hd.z += 5 * sd * e; hd.y -= 6 * sd * e; break; }
            // 한 손으로 딴 팔을 잡고 있음
            case "팔잡기": { if (on) { A(o, V(.10f, -.99f, .06f), V(-.10f, -.98f, .16f), .35f, 2.4f); R(s, Pal(o) + C * V(-.012f * sd, -.004f, .040f) * k, V(1, -.7f, -.1f), .6f, 2.6f); } hp.x += .03f * sd * e; ti.z += 2.5f * sd * e; break; }
            case "두리번": hd.y += 26 * Sin(t / T) * e; hd.x -= 2 * e; break;
            case "땅보기": hd.x += 18 * e; hd.y += 9 * sd * e; break;
            case "목긁": { if (on) R(s, Meori(s, .118f, .040f + .012f * Sin(t * 4), -.030f + .008f * Sin(t * 4)), V(1, -.1f, .1f), .35f, 3); P(s, V(-1, 0, 0), .7f); hd.z -= 5 * sd * e; hd.x += 5 * e; break; }
            case "다리긁": { if (on) R(s, On_(0, s, .125f, .400f + .020f * Sin(t * 3.6f), .060f), V(.8f, -.2f, -1), .4f, 3); bo.x += 15 * e; bo.z -= 9 * sd * e; hp.y -= .03f * e; hd.x += 8 * e; break; }
        }
    }

    // ── 고갯짓 ──
    void Gogae(string q, float t, float T, int s)
    {
        switch (q)
        {
            case "끄덕": hd.x += 13 * Mathf.Max(0, Mathf.Sin(t / .36f * Mathf.PI)) * Ss((T - t) / .1f + .2f); break;
            case "도리": hd.y += 17 * Sin(t * 2.0f) * En(t, T, .08f, .25f); break;
            case "갸웃": hd.z += 11 * (s == 0 ? 1 : -1) * En(t, T, .22f, .3f); hd.x += 2; break;
        }
    }

    // ── 시키기 ──
    public void Play(string q, float sec = 0, int side = -1, Vector3? to = null)
    {
        if (!ready) return; if (hanson) { side = 0; q = q switch { "으쓱" => "한손으쓱", "두손설명" => "설명", "팔짱" or "뒷짐" or "허리손" => "한손허리", "귀막" or "휘저음" => "한숨", _ => q }; }      // 왼손에 뭘 들고 있음
        int s = side >= 0 ? side : Random.value < .72f ? 0 : 1; if (to is Vector3 w && side < 0) { var d = transform.InverseTransformPoint(w); if (Mathf.Abs(d.x) > .15f) s = d.x > 0 ? 0 : 1; }
        if (q is "끄덕" or "도리" or "갸웃") { n = q; nt = 0; ns = s; nT = q == "끄덕" ? .36f * (Random.value < .55f ? 2 : 1) : q == "도리" ? 1.0f : Mathf.Max(.9f, sec); return; }
        if (q is "팔짱" or "허리손") { folk.Dong("Idle_FoldArms_Loop", sec > 0 ? sec : Random.Range(4f, 7f), Random.value); return; }
        if (Beo.TryGetValue(q, out var l)) { p = q; pt = 0; ps = s; pT = sec > 0 ? sec : Random.Range(l.x, l.y); return; }
        if (Bada(q, sec)) return; if (!Len.TryGetValue(q, out float T)) return; g = q; gt = 0; gs = s; aim = to; gT = q is "설명" or "두손설명" && sec > 0 ? Mathf.Clamp(sec, 1.1f, 3.2f) : T * Random.Range(.92f, 1.10f); if (!NoArm.Contains(q) && Two.Contains(p)) p = "";
    }
    // 팔을 계산해서 드는 손짓은 팔꿈치가 꺾여 보여서(2026-12-31 사용자) 사람이 만든 동작으로 바꿔 침. 손이 얼굴이나 배에 닿는 것만 그대로 둠
    bool Bada(string q, float sec)
    {
        switch (q)
        {
            case "설명": case "두손설명": case "세기": case "크게": case "으쓱": case "한손으쓱": case "나": case "주먹": case "콩콩": case "움찔": Mal(sec > 0 ? sec : 1.6f, .95f); return true;
            case "너": Mal(sec > 0 ? sec : 1.3f, .7f); return true;
            case "가리킴": case "내밀기": case "이리와": case "가자": folk.Dong("Interact", 1.15f, .06f, .95f, false, 1.15f); return true;
            case "손사래": case "휘저음": case "귀찮": Play("도리"); return true;
            case "이마": Play("한숨"); return true; case "코": Play("머리긁"); return true; case "비밀": Play("갸웃"); return true;      // 손끝이 허공에 떠 보여서 뺌
        }
        return false;
    }
    void Mal(float sec, float w) { if (!hanson && !(b && (b.Holds(0) || b.Holds(1)))) folk.Dong("Idle_Talking_Loop", Mathf.Clamp(sec, 1.1f, 6), Random.value, w, false, b && b.big ? .9f : Random.Range(1.0f, 1.2f)); }

    // 누구한테 말하나
    public void To(Vector3? w) { toP = w; if (g is "너" or "이리와") aim = w; }
    // 누가 툭 치거나 밀었음. d는 밀린 쪽
    public void Bump(Vector3 d, float k) { d = transform.InverseTransformDirection(d); vb += V(d.z, 0, -d.x) * (260 * k); vh += V(-d.z, 0, d.x) * (170 * k); vp += V(d.x, 0, d.z) * (1.5f * k); }
    public void Clear() { g = p = n = ""; talk = 0; rest = Random.Range(1f, 3f); }

    // ── 말하기 ── 글을 보고 어울리는 손짓 하나를 고름. 연달아 안 하고, 같은 것도 연달아 안 함
    float talk, st, tired, rest; readonly List<(float at, float k)> beat = new List<(float, float)>(); string was = "", wasP = ""; Vector3? toP; float hearT = 9; string hear = "";
    static readonly (Regex r, string[] g)[] Rule = new (string, string)[] {
        (@"^(응|어|그래|맞아|알았어|네|예)[.,!~ ]", "끄덕,끄덕,"), (@"(히히|하하|ㅋㅋ|키키|낄낄)", "웃음"), (@"(가자|가!|튀어|뛰어|나가자|출발|따라와|빨리 와|얼른)", "가자"), (@"(이리 ?와|일루|일로|와 봐|와봐|이리 줘)", "이리와"), (@"(내놔|줘 봐|줘!|주세요|돈 줘|이리 줘)", "내밀기"),
        (@"(저기|저거|저것|쟤|저쪽|저게|봐 봐|봐봐|봐라)", "가리킴,턱짓"), (@"(안 ?돼|안 ?해|싫어|아니야|아니거든|아냐|됐어|하지 ?마|없어[.!]|안 했어|몰라)", "손사래,도리,휘저음,도리,귀찮"), (@"(왜|뭐가|뭐야|어디|누가|누구|언제|어떻게|뭔데|무슨)", "으쓱,한손으쓱,갸웃,턱짓,"),
        (@"(^너|너 |니가|네가|너도|너네|넌 |너는|니 )", "너,턱짓,,"), (@"(내가|나는|난 |나도|내 거|나 )", "나,,,설명"), (@"(엄청|진짜|제일|완전|대박|이만|다 가|전부)", "크게,주먹,,"), (@"(하나|둘|셋|넷|다섯|열 |[0-9]|백 원|천 원|만 원|오십 원|몇 )", "세기,,,설명"), (@"(에이|휴|하아|아휴|어휴|망했|아깝)", "한숨,이마,휘저음") }.Select(x => (new Regex(x.Item1), x.Item2.Split(','))).ToArray();
    static readonly Dictionary<string, string[]> Mine = new Dictionary<string, string[]> { { "덕배", new[] { "발장난", "두리번", "까닥" } }, { "현우", new[] { "땅보기", "안경", "두리번" } }, { "지혜", new[] { "까닥", "두리번" } }, { "보라", new[] { "팔짱", "까닥", "두리번" } }, { "동수", new[] { "하품", "머리긁", "두리번" } }, { "덕순", new[] { "까닥", "발장난" } }, { "나", new[] { "발장난", "두리번", "머리긁" } }, { "우비", new[] { "까닥", "두리번" } }, { "민재", new[] { "팔짱", "두리번" } }, { "유나", new[] { "까닥", "두리번" } }, { "철민", new[] { "발장난", "두리번" } }, { "할머니", new[] { "두리번" } }, { "엄마", new[] { "팔짱", "두리번" } }, { "엄마티", new[] { "팔짱", "두리번" } }, { "아빠", new[] { "두리번", "머리긁" } } };

    public void Talk(string s, float sec, Vector3? to)
    {
        if (!ready) return; talk = sec; st = 0; toP = to; beat.Clear(); int c = 0; foreach (char x in s) if (x >= '가' && x <= '힣') c++; float d = sec / Mathf.Max(1, c); bool loud = s.EndsWith("!"); for (int i = Random.Range(0, 2); i < c; i += Random.Range(3, 6)) beat.Add((i * d, Random.Range(.55f, 1f) * (loud ? 1.5f : 1)));
        if (p is "하품" or "두리번" or "땅보기" or "발장난" && Random.value < .5f) p = ""; if (g != "") { tired = .6f; return; }      // 대본에 적힌 손짓이 먼저
        // 말 절반은 고개만. 길거나 힘준 말에만 손이 나감. 같은 애가 연달아 하지 않음
        string q = ""; foreach (var (re, gs_) in Rule) if (re.IsMatch(s)) { q = gs_[Random.Range(0, gs_.Length)]; break; } if (q is "끄덕" or "도리" or "갸웃" or "턱짓" or "손사래" or "휘저음" or "귀찮") { Play(q is "턱짓" ? "끄덕" : q, sec, -1, to); tired = Mathf.Max(0, tired - .35f); return; }
        if (soft || folk.Donging) return; float want = Mathf.InverseLerp(5, 20, c) * .75f + (loud ? .25f : 0) - tired; if (Random.value < want) { Mal(sec * Random.Range(.8f, 1.05f), Random.Range(.7f, 1f)); tired = .5f; } else tired = Mathf.Max(0, tired - .3f);
    }
    // 듣기. 조금 있다가 끄덕이거나 갸웃함
    public void Hear(string s, float sec, Vector3 from) { if (!ready) return; hear = s.EndsWith("?") ? Random.value < .25f ? "갸웃" : "" : s.EndsWith("!") && (from - transform.position).sqrMagnitude < 1.4f && Random.value < .25f ? "움찔" : Random.value < .30f ? "끄덕" : Random.value < .12f ? "갸웃" : ""; hearT = hear == "움찔" ? Random.Range(.1f, .3f) : Mathf.Max(.2f, sec - Random.Range(0f, .5f)); }

    [System.NonSerialized] public bool hanson, soft;      // 소곤소곤
    float Time_; void LateUpdate() => Step(Mathf.Min(Time.deltaTime, .05f));
    public void Step(float dt)
    {
        if (!ready || dt <= 0) return; Time_ = dt; bool gone = b && b.frozen || transform.up.y < .5f || act && act.hop > .01f; if (gone && (g != "" || p != "")) Clear();
        for (int i = 0; i < 2; i++) { var m = a[i]; m.want = 0; m.cur = -1; m.pw = m.lift = 0; m.point = false; an[i] = tp[i] = Vector3.zero; } bo = hd = hp = ti = Vector3.zero; dig = 0; float hop0 = hop; hop = 0; C = Fr(2); Ci = Quaternion.Inverse(C);
        bool walk = folk.speed > .3f, sat = folk.sit > .3f || act && act.want > .5f, free = !walk && !sat && !(b && (b.Going || b.doing != "" || b.body != "")); if (!free && p != "") p = "";
        // 가만히 있으면 제 버릇
        if (free && p == "" && g == "" && !folk.Donging && talk <= 0 && !gone) { rest -= dt; if (rest < 0) { rest = Random.Range(2.5f, 8f); var l = Mine.TryGetValue(b ? b.who : "", out var x) ? x : new[] { "두리번", "땅보기" }; string q; int tries = 0; do q = l[Random.Range(0, l.Length)]; while (q == wasP && ++tries < 6); wasP = q; Play(q); } }
        if ((hearT -= dt) < 0 && hear != "") { if (talk <= 0 && !gone) Play(hear); hear = ""; }
        if (p != "") { pt += dt; if (pt > pT) p = ""; else Beoreut(p, pt, pT, ps); } if (g != "") { gt += dt; if (gt > gT) g = ""; else Jit(g, gt, gT, gs); } if (n != "") { nt += dt; if (nt > nT) n = ""; else Gogae(n, nt, nT, ns); }
        // 말 장단. 힘주는 글자마다 고개랑 가슴이 조금씩 나갔다 옴
        if (talk > 0) { talk -= dt; st += dt; while (beat.Count > 0 && beat[0].at < st) { float w = beat[0].k; beat.RemoveAt(0); vh += V(95 * w, Random.Range(-60f, 60f) * w, Random.Range(-42f, 42f) * w); vb += V(26 * w, Random.Range(-16f, 16f) * w, 0); } float c = Mathf.Clamp01(st * 3) * Mathf.Clamp01(talk * 3); hd += V(-1.5f, 7 * (Mathf.PerlinNoise(Time.time * .8f + seed, seed) - .5f), 8 * (Mathf.PerlinNoise(seed, Time.time * .7f) - .5f)) * c; bo.x += 2.5f * c; }

        if (!walk) { if (mood == 4) { bo.x += 7; hd.x += 9; } else if (mood == 5) { bo.x += 3; hd.x += 3; } }      // 시무룩하면 어깨가 처지고, 째려볼 땐 고개를 조금 숙임
        // 용수철
        Sp(ref bo_, ref vb, bo, 2.2f, .62f, dt); Sp(ref hd_, ref vh, hd, 3.3f, .56f, dt); bool stand = !walk && !sat; Sp(ref hp_, ref vp, stand ? hp : Vector3.zero, 2.4f, .70f, dt); Sp(ref ti_, ref vt, stand ? ti : Vector3.zero, 2.3f, .66f, dt); folk.jHip = hp_; folk.jTilt = ti_; folk.jDig = Mathf.MoveTowards(folk.jDig, stand ? dig : 0, dt * 5);
        for (int i = 0; i < 2; i++) { Sp(ref an_[i], ref va[i], stand ? an[i] : Vector3.zero, 7, .8f, dt); Sp(ref tp_[i], ref vq[i], stand ? tp[i] : Vector3.zero, 4.5f, .8f, dt); folk.jAnk[i] = an_[i]; folk.jTip[i] = tp_[i]; } if (hop > 0 || hop0 > 0) folk.hop = hop * k;
        if (gone) { foreach (var m in a) m.on = false; bo_ = hd_ = vb = vh = Vector3.zero; for (int i = 0; i < 2 && mom; i++) { mom.Want[i] = -1; mom.SonW[i] = mom.Firm[i] = 0; mom.Jip[i] = false; } return; }

        // 몸통. 고개는 보던 데를 그대로 봄
        var R0 = transform.rotation; var Ri = Quaternion.Inverse(R0); float hand = 1 - Mathf.Clamp01(Mathf.Max(act ? Mathf.Max(act.reachW, act.reachW2) : 0, Mathf.Max(folk.grip[0].w, folk.grip[1].w))), kb = hand * (sat ? .5f : 1);
        var look = t[3].rotation; if (kb > 0) { t[1].rotation = R0 * Quaternion.Euler(bo_ * (.45f * kb)) * Ri * t[1].rotation; t[2].rotation = R0 * Quaternion.Euler(bo_ * (.55f * kb)) * Ri * t[2].rotation; t[3].rotation = Quaternion.Slerp(t[3].rotation, look, .85f); } t[3].rotation = Fr(3) * Quaternion.Euler(hd_) * r[3];

        // 팔. 숙인 자세에서는 가슴보다 바깥세상 쪽을 더 따름
        if (folk.hold) return; C = Fr(2); var fw = Vector3.ProjectOnPlane(C * Vector3.forward, Vector3.up); if (fw.sqrMagnitude > .01f) C = Quaternion.Slerp(C, Quaternion.LookRotation(fw), .5f); Ci = Quaternion.Inverse(C);
        for (int i = 0; i < 2; i++)
        {
            var m = a[i]; if (!m.H) continue; float busy = Mathf.Max(folk.grip[i].w, act ? i == 0 ? act.reachW : act.reachW2 : 0); if (busy > .05f || b && b.Holds(i)) m.want = 0; m.lw = Mathf.MoveTowards(m.lw, m.lift, dt * .12f); if (m.lw > 0) m.U.position += R0 * Vector3.up * (m.lw * k);
            Vector3 cu = Ci * (m.L.position - m.U.position).normalized, cf = Ci * (m.H.position - m.L.position).normalized; if (m.want > 0) { if (!m.on) { m.on = true; m.u = cu; m.f = cf; m.vu = m.vf = Vector3.zero; } m.off = 0; } else if (m.on && ((m.off += dt) > .80f || busy > .5f)) m.on = false;
            if (mom) { mom.Want[i] = m.on && m.want > 0 ? m.cur : -1; mom.Jip[i] = m.want > 0 && m.point; if (m.pw > 0) mom.Son[i] = mom.SonW[i] < .02f ? m.palm : Vector3.Slerp(mom.Son[i], m.palm, 1 - Mathf.Exp(-12 * dt)); mom.SonW[i] = Mathf.MoveTowards(mom.SonW[i], m.want > 0 ? m.pw : 0, dt * 6); mom.Firm[i] = Mathf.MoveTowards(mom.Firm[i], m.want > 0 ? .85f : 0, dt * 5); }
            if (!m.on) { Keep(m); continue; } bool up = m.want > 0; float hz = up ? m.hz : 2.2f; Sp(ref m.u, ref m.vu, up ? m.tu : cu, hz, up ? .70f : .62f, dt); Sp(ref m.f, ref m.vf, up ? m.tf : cf, hz * .92f, up ? .62f : .56f, dt); if (m.u.sqrMagnitude < .02f || m.f.sqrMagnitude < .02f) continue; float w = up ? 1 : 1 - Ss((m.off - .45f) / .35f);
            m.U.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(C * cu, C * m.u.normalized), w) * m.U.rotation; var nf = (m.H.position - m.L.position).normalized; m.L.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(nf, C * m.f.normalized), w) * m.L.rotation; Keep(m);
        }
        void Keep(Arm m) { m.hp = Ci * (m.H.position - t[2].position); m.ep = Ci * (m.L.position - t[2].position); }
    }
}
