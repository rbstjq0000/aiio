using System.Collections.Generic;
using UnityEngine;

// 탱탱볼. 아래로 휙 내리치면 바닥에 튀어 눈높이 위로 솟고, 떨어지는 데에 손을 대면 폭 잡힘. 세게 칠수록 높이 감. 비스듬히 치면 그쪽 애한테 감
// 떠 있는 동안 오른손을 왼손에 갖다 대면 손뼉이 짝 남(튀겨 놓고 손뼉 치고 받기). 놓치면 통통통 굴러가고, 가까이 가면 허리 숙여 주움
// 덕배는 옆에 와서 가로채 가서는 한 바퀴 돌며 뽐내다가 제 머리에 맞음
public partial class Jangnan
{
    public class NolTang : Nol
    {
        // 손에 듦, 튀거나 구름, 줍는 중
        enum K { Son, Nal, Jup }
        // dan은 하는 짓(0 구경, 1 공에 맞음, 2 주우러 감, 3 던져 줌, 4 뺏으려고 옆에 와 있음, 5 가로챔, 6 들고 물러남, 7 세게 튀김, 8 한 바퀴 돎, 9 웃음, 10 줍는 중)
        class Sok { public int dan, sil, ma; public float t, sik = -9; public Vector3 look, jari = Vector3.one * 99; public float yaw, jariT = -9; public Renderer[] rs; public bool sum; }
        const float Rb = .0135f, G = 9.8f; K k; Ae ju; Transform gong, geu; TrailRenderer jul; Material julM, geuM; Vector3 p, v, dol, kick, ga; Quaternion rot = Quaternion.identity; bool kk, gul; float t, nal, rest, nulT = 9, jipK = 1, hx = -.25f, hy = .84f, floor, gaT, geoT, still, cup, topS = 1.5f, botS, grabbed = 9, sonVy, pend; Vector2 sonV, pendW; Vector3 at0, jip0; readonly Hwi hwi = new Hwi(); readonly Dictionary<Ae, Sok> sok = new Dictionary<Ae, Sok>(); Chul mu, lmu;
        int beon, bad, ieo, su, choego, tung; float aw, jjakT = 9, nextDeok = 9, meonT; bool jjakOk = true, alryeo, kam; Ae naega; List<FolkAnim> nam = new List<FolkAnim>();
        public override string Dan => k switch { K.Son => ju == na ? "탱탱들고" : "탱탱딴애", K.Jup => "탱탱줍기", _ => gul ? "탱탱구름" : "탱탱튐" }; public override bool Swim => k == K.Son && ju == na;

        // ── 소리 ── 고무가 땅에 튀는 탱, 손바닥에 폭 들어오는 착
        static AudioClip Taeng => Sfx.New("탱탱볼 탱", .15f, (x, r) => (Mathf.Sin(6.2832f * (560 * x + 2.2f * (1 - Mathf.Exp(-x * 60)))) * Mathf.Exp(-x * 34) * .52f + Mathf.Sin(6.2832f * 1310 * x) * Mathf.Exp(-x * 75) * .20f + Nz(r) * Mathf.Exp(-x * 520) * .22f) * Mathf.Clamp01(x * 2500));
        static AudioClip Chak => Sfx.New("탱탱볼 착", .12f, (x, r) => (Nz(r) * Mathf.Exp(-x * 95) * .50f + Mathf.Sin(6.2832f * (170 - 300 * x) * x) * Mathf.Exp(-x * 42) * .55f) * Mathf.Clamp01(x * 1800));

        public override void Sijak()
        {
            floor = na.P.y; ga = na.P; gong = j.Mul("ttb0"); julM = new Material(St.filmMat); julM.SetColor("_BaseColor", new Color(.40f, .66f, 1, .50f)); geuM = new Material(St.filmMat); geuM.SetColor("_BaseColor", new Color(.05f, .05f, .08f, .42f)); foreach (var m in new[] { julM, geuM }) if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0);
            jul = new GameObject("지나간 자리").AddComponent<TrailRenderer>(); jul.transform.SetParent(j.transform, false); jul.sharedMaterial = julM; jul.time = .055f; jul.minVertexDistance = .01f; jul.widthCurve = new AnimationCurve(new Keyframe(0, .023f), new Keyframe(1, .004f)); jul.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; jul.emitting = false; geu = j.Mul("공 그림자", St.Rod, geuM); Geurimja(geu, false); geu.localScale = Vector3.zero;
            k = K.Son; ju = na; na.Jit("탱탱 놀기", Mom, .3f); foreach (var e in ae) { if (e.na) continue; sok[e] = new Sok { t = R(0, 1) }; e.v = 1.8f; e.meot = .10f; e.gada = Jari(e); e.Eol(0); e.Seo("탱탱 구경"); }
            if (sok.Count == 0) foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) if (f != na.f && (f.transform.position - na.P).magnitude < 8) nam.Add(f);
        }
        public override void Kkeut() { j.KamKkeut(); foreach (var g in new[] { gong, geu, jul ? jul.transform : null }) if (g) Destroy(g.gameObject); Destroy(julM); Destroy(geuM); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); e.Eol(0); } foreach (var x in sok) if (x.Value.sum) foreach (var r in x.Value.rs) if (r) r.forceRenderingOff = false; }

        // ── 자리 ── 내 손이 다니는 면은 내 앞에 화면이랑 나란히 서 있음. 공도 되도록 이 면에서 튐
        static readonly Vector2[] ja = { new Vector2(-1.18f, .20f), new Vector2(1.18f, .24f), new Vector2(.86f, 1.06f), new Vector2(-.84f, 1.10f) }; static readonly Vector2[] jb = { new Vector2(0, 1.40f), new Vector2(1.55f, .75f), new Vector2(-1.55f, .75f), new Vector2(.30f, 1.95f), new Vector2(-1.0f, 1.85f), new Vector2(1.1f, 1.80f), new Vector2(1.30f, -.05f), new Vector2(-1.30f, -.05f) };
        // 저마다 서는 자리. 벽이나 화단이면 빈 데로. 나한테 너무 붙지 않게
        Vector3 Jari(Ae e)
        {
            var s = sok[e]; if (Time.time < s.jariT) return s.jari; s.jariT = Time.time + .6f; Vector3 A(Vector2 a) => j.Teulan(ga + j.CamR * a.x + j.CamF * a.y); var o = A(ja[e.Beon]); if (!Joeun(e, o)) foreach (var a in jb) { var q = A(a); if (Joeun(e, q)) { o = q; break; } } return s.jari = o;
        }
        bool Joeun(Ae e, Vector3 a) { var d = a - na.P; d.y = 0; if (d.magnitude < .86f || !Teo(a)) return false; foreach (var x in sok) if (x.Key != e && Vector3.ProjectOnPlane(x.Value.jari - a, Vector3.up).magnitude < .60f) return false; return true; }
        // 나랑 그 자리 사이에 막힌 게 없고 설 만한지
        bool Teo(Vector3 a) { var q = new Vector3(a.x, floor + .40f, a.z); var o = na.P + Vector3.up * .40f; int n = Matmap.SphereCastNonAlloc(o, .10f, (q - o).normalized, hb, (q - o).magnitude, Mak, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!hb[i].collider.GetComponentInParent<FolkAnim>()) return false; n = Matmap.OverlapSphereNonAlloc(q, .20f, cb, Mak, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!cb[i].GetComponentInParent<FolkAnim>()) return false; return true; } static readonly RaycastHit[] hb = new RaycastHit[16]; static readonly Collider[] cb = new Collider[16];
        // 카메라랑 나 사이로는 안 지나감. 내 뒤로 돌아가고, 그래도 화면을 막으면 잠깐 안 그림
        void Dolla(Ae e, Sok s)
        {
            if (s.dan is not (5 or 7 or 8) && !(k == K.Jup && ju == e)) { float x = X(e.P), z = Z(e.P), gx = e.gada is Vector3 g ? X(g) : x; float sx = x >= 0 ? 1 : -1; if (z < -.50f && Mathf.Abs(x) < 1.7f && s.dan is 0 or 9 && z < -.50f) { var a = na.P + j.CamR * (sx * 1.25f) + j.CamF * .45f; if (!Teo(a)) a = na.P + j.CamR * (-sx * 1.25f) + j.CamF * .45f; e.v = 2.7f; e.gada = a; } else if (e.gada != null && z < .55f && x * gx < 0 && Mathf.Abs(x) > .2f) e.gada = na.P + j.CamR * (sx * .45f) + j.CamF * .95f; }
            var c = j.Lens.transform.position; var q = e.P - c; q.y = 0; float l = q.magnitude, my = na.Far(new Vector3(c.x, na.P.y, c.z)); bool sum = l < (s.sum ? 1.15f : .95f) && my > l + .3f; if (sum == s.sum) return; s.sum = sum; foreach (var r in s.rs ??= e.T.GetComponentsInChildren<Renderer>()) if (r) r.forceRenderingOff = sum;
        }
        Vector3 Pl(float x, float y) => na.P + j.CamR * x - j.CamF * .235f + Vector3.up * y; float X(Vector3 a) => Vector3.Dot(a - na.P, j.CamR); float Z(Vector3 a) => Vector3.Dot(a - na.P, j.CamF);
        static Vector3 Baro(Vector3 a, Vector3 b, float T) => (b - a) / T + Vector3.up * (.5f * G * T);      // a에서 b까지 T초에 날아가는 빠르기
        // 떨어지면서 y 높이를 지날 때의 x랑 남은 시간. 바닥에 한 번 튀는 것까지
        bool Yecheuk(float y, out float x, out float s) { x = X(p); s = 0; float vy = v.y, py = p.y - floor, vx = Vector3.Dot(v, j.CamR); if (gul) return false; if (vy < 0 && (kk || py < y)) { float d = (vy + Mathf.Sqrt(vy * vy + 2 * G * Mathf.Max(0, py))) / G; x += vx * d; s += d; vy = kk ? kick.y : (-vy + G * d) * .82f; if (kk) vx = Vector3.Dot(kick, j.CamR); py = 0; } float q = vy * vy - 2 * G * (y - py); if (q < 0) return false; float e = (vy + Mathf.Sqrt(q)) / G; x += vx * e; s += e; return true; }

        // ── 내 몸 ── 오른손은 마우스 그대로. 낮추면 허리랑 무릎이 접히고, 올리면 까치발
        void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; float g = S(q.geot), u = Mathf.InverseLerp(.47f, 1.24f, hy), s = S(u); bool deun = k == K.Son && ju == na; var at = e.T.InverseTransformPoint(Pl(hx, hy)); at.x = Mathf.Clamp(at.x, -.30f, .40f); at.z = Mathf.Clamp(at.z, .12f, .29f) - .105f * S((hy - .92f) / .30f) - .02f * (1 - s); at.y = hy - mu.x; { float my = S((at.y - .84f) / .10f); if (deun) at.x = Mathf.Max(at.x, Mathf.Lerp(-.4f, .215f, my)); else if (Mathf.Abs(at.x) < .22f) at.z = Mathf.Lerp(at.z, .285f, my * S((.22f - Mathf.Abs(at.x)) / .06f)); }      // 얼굴 앞은 비켜서 듦
            if (g > 0 && deun) at = Vector3.Lerp(at, new Vector3(.185f, .64f + q.Bak * .012f, .165f), g * .85f);
            float x = at.x, dp = e.dp.To(Mathf.Lerp(33, -6, s), 4.4f, .46f, dt), dy = e.dy.To(Mathf.Lerp(-30, 16, Mathf.InverseLerp(-.30f, .30f, x)), 3.6f, .5f, dt), dr = e.dr.To(-x * 20, 3, .45f, dt), ex = e.ex.To(x * .17f, 3, .5f, dt), ey = e.ey.To(Mathf.Lerp(-.078f, .002f, S(u * 1.5f)), 4.4f, .46f, dt);
            q.Eong(ex, ey, Mathf.Lerp(-.045f, .008f, s)); q.Deung(dp, dy, dr); q.Gogae(-dp * .45f, -dy * .45f, -dr * .5f); float up = S((u - .86f) / .14f) * .045f; for (int i = 0; i < 2; i++) { float bz = i == 0 ? -.02f : .035f, bl = Mathf.Max(0, (i == 0 ? -ex : ex) - .025f); if (up > .004f) q.Kkachi(i, .045f, bz, up); else q.Bal(i, .050f, bl * .5f, bz, bl * 260, 13, .32f + .2f * (1 - s)); }
            if (k == K.Nal && gul && g > .2f) { q.Nwa(); return; }
            // 오른손. 칠 때는 손바닥이 아래랑 앞을 보고, 받을 때는 위로 뒤집음
            float a = Mathf.Lerp(-42, 84, u) * Mathf.Deg2Rad, ox = Mathf.Clamp((x - .17f) * 1.7f, -.75f, .35f); var n0 = new Vector3(0, -Mathf.Cos(a), Mathf.Sin(a)); var z0 = new Vector3(ox * .8f, Mathf.Sin(a), Mathf.Cos(a)); float hi = S((hy - .84f) / .36f), lo = S((.62f - hy) / .15f); var n1 = Vector3.Slerp(new Vector3(-.12f, 1, .10f + .25f * lo), new Vector3(-.10f, .45f, .90f), hi); var z1 = Vector3.Slerp(new Vector3(ox, .05f - .35f * lo, 1), new Vector3(ox * .5f, .95f, -.30f), hi);
            // 손뼉. 왼손 가까이 가면 손바닥이 왼손을 봄
            var L = Oen(q); float m = aw * S(1 - (Vector2.Distance(at, L) - .055f) / .085f); var n = Vector3.Slerp(Vector3.Slerp(n0, n1, S(cup)), new Vector3(-1, .05f, -.05f), m); var z = Vector3.Slerp(Vector3.Slerp(z0, z1, S(cup)), new Vector3(-.10f, .72f, .68f), m); if (m > 0) { at.z = Mathf.Lerp(at.z, L.z, m); at.x = Mathf.Max(at.x, Mathf.Lerp(-.4f, L.x + .004f, m)); }
            float jw = deun ? Mathf.Lerp(.62f, .46f, cup) : k == K.Nal ? .10f * (1 - m) : .4f; e.Son(0, at, n, z, jw, deun ? Rb : .004f, Vector3.Slerp(new Vector3(.80f, -.62f, -.32f), Vector3.Lerp(new Vector3(1, -.18f, .12f), new Vector3(.62f, -.78f, .05f), cup), s)); if (!deun && k == K.Nal) q.Pyeo(0);
            // 왼손. 공이 떠 있으면 가슴 앞에 펴고 기다림
            if (aw > .02f) { var l = Vector3.Lerp(new Vector3(-.175f, .50f, .06f), L, S(aw)); e.Son(1, l, Vector3.Slerp(new Vector3(1, -.2f, 0), new Vector3(1, .10f, -.02f), aw), Vector3.Slerp(new Vector3(0, -1, .3f), new Vector3(.10f, .72f, .68f), aw), 0, .003f, new Vector3(-.80f, -.60f, -.2f)); q.Pyeo(1); }
            else { q.Nwa(1); if (g < .5f) q.Pal(1, new Vector3(-.26f - .12f * (1 - s), -1, -.10f + .10f * (1 - s)), new Vector3(-.05f, -1, .32f + .25f * (1 - s))); }
        }
        // 왼손 자리. 오른손이 밀고 오면 비켜 줌
        Vector3 Oen(Ttwigi.TamJang q) => new Vector3(-.080f - lmu.x, .755f + (q != null ? q.Bak * .006f : 0), .222f);

        // ── 남이 하는 몸 ── e.u가 손 높이(0 다 내리침, 1 머리 옆으로 치켜듦)
        void Chida(Ae e, Ttwigi.TamJang q, float dt)
        {
            float u = Mathf.Clamp(e.u, -.06f, 1.06f), d = 1 - u, s = S(u), dp = e.dp.To(Mathf.Lerp(33, -8, s), 5, .42f, dt), dy = e.dy.To(Mathf.Lerp(-15, 18, s), 4.6f, .45f, dt), ey = e.ey.To(Mathf.Lerp(-.105f, .004f, s), 5, .45f, dt); q.Eong(.012f, ey, Mathf.Lerp(.02f, -.02f, u)); q.Deung(dp, dy, Mathf.Lerp(-5, 6, u)); q.Gogae(-dp * .5f, -dy * .5f, 0); q.Bal(0, .045f, 0, -.045f, 0, 16, .35f); q.Bal(1, .045f, 0, .055f, 0, 10, .35f + .2f * d);
            float a = Mathf.Lerp(-50, 86, u) * Mathf.Deg2Rad; e.Son(0, new Vector3(.245f - .08f * d, Mathf.Lerp(.47f, 1.15f, u) + q.Bak * .008f, -.02f + .20f * d + .13f * Mathf.Sin(Mathf.Clamp01(d) * Mathf.PI)), new Vector3(0, -Mathf.Cos(a), Mathf.Sin(a)), new Vector3(-.10f, Mathf.Sin(a), Mathf.Cos(a)), .60f, Rb, new Vector3(1, .1f - .3f * u, -.42f)); q.Pal(1, new Vector3(-.34f, -1, .05f), new Vector3(-.10f, -.55f, .75f));
        }
        void Jupgi(Ae e, Ttwigi.TamJang q, float dt)
        {
            float x = q.Sec, d = S(x / .26f) * (1 - S((x - .36f) / .26f)); q.Eong(0, -.03f - .235f * d, -.02f - .075f * d); q.Deung(6 + 58 * d, 0, -7 * d); q.Gogae(-18 * d, 0, 0); q.Bal(0, .05f, 0, .09f * d, 0, 12, .3f + .3f * d); q.Kkachi(1, .05f, -.08f * d, .055f * d); var g = e.T.InverseTransformPoint(p); g = new Vector3(Mathf.Clamp(g.x, -.03f, .24f), Mathf.Max(g.y, Rb), Mathf.Clamp(g.z, .16f, .40f)); float o = S((x - .36f) / .26f); var h = x < .36f ? Vector3.Lerp(new Vector3(.19f, .60f, .14f), g + Vector3.up * .05f * (1 - S((x - .16f) / .14f)), S(x / .24f)) : Vector3.Lerp(at0, new Vector3(.19f, .72f, .22f), o); if (x < .36f) at0 = h;
            e.Son(0, h, new Vector3(-.1f, -1 + 1.9f * o, .15f), new Vector3(-.1f, -.45f * (1 - o), 1), x < .26f ? .15f : .6f, Rb, new Vector3(.9f, .1f - .5f * o, -.3f)); q.Pal(1, new Vector3(-.36f, -.9f, .25f * d), new Vector3(.1f, -.7f, .7f));
        }
        // 공에 맞음. 머리면 두 손을 머리에, 몸이면 폴짝 뛰며 맞은 데를 잡음
        void Majeum(Ae e, bool mori, bool dwi) => e.Jit("탱탱 맞음", (q, dt) =>
        {
            float x = q.Sec, dn = Mathf.Exp(-Mathf.Pow((x - .10f) / .09f, 2)), w = Mathf.Sin((x + e.seed) * 26) * Mathf.Exp(-x * 2.5f), o = S(x / .1f); q.Eong(0, -.030f - .055f * dn, 0); q.Deung((mori ? 13 : dwi ? -7 : 20) * o + 9 * dn, 0, 4 * w); q.Gogae(mori ? 10 : 0, 0, 5 * w); for (int i = 0; i < 2; i++) { float f = Mathf.Max(0, Mathf.Sin(x * 15 + i * Mathf.PI)) * (x < .8f ? 1 : 0); q.Bal(i, .045f, .035f * f, 0, 18 * f, 12, .35f); }
            if (mori) { e.Meorison(w); return; } for (int i = 0; i < 2; i++) { float s = Sd(i); if (dwi) e.Son(i, new Vector3(s * .070f, .490f, -.135f), new Vector3(0, .1f, 1), new Vector3(-s * .35f, -.90f, 0), 0, .006f, new Vector3(s, -.05f, -.55f)); else e.Son(i, new Vector3(s * .035f, .600f - .035f * i, .172f), new Vector3(0, .05f, -1), new Vector3(-s, .08f, .05f), 0, .010f, new Vector3(.85f * s, -.45f, -.1f)); q.Pyeo(i); }
        }, .06f, true);
        void Utda(Ae e, Vector3 to) => e.Jit("탱탱 웃음", (q, dt) =>
        {
            float x = q.Sec, o = S(x / .18f), b = Mathf.Abs(Mathf.Sin((x + e.seed) * 9.5f)); var a = e.T.InverseTransformDirection(to - e.P); a.y = 0; a = a.normalized; int i = a.x > 0 ? 0 : 1; float s = Sd(i); q.Eong(0, (-.028f - .014f * b) * o, -.012f * o); q.Deung((9 + 7 * b) * o, a.x * 8 * o, 0); q.Gogae((-4 - 6 * b) * o, 0, a.x * 5 * o); q.Bal(0, .035f, 0, .02f); q.Bal(1, .035f, 0, -.02f);
            e.Son(i, new Vector3(s * .175f + a.x * .110f, .775f + .012f * b, .08f + Mathf.Max(0, a.z) * .19f), new Vector3(-s * .3f, .75f, .1f), new Vector3(a.x, .22f, Mathf.Max(.1f, a.z)), 0, .006f, new Vector3(.7f * s, -.7f, 0)); q.Pyeo(i); e.Son(1 - i, new Vector3(-s * .035f, .600f, .172f), new Vector3(0, .1f, -1), new Vector3(s, .12f, .05f), 0, .012f, new Vector3(-.85f * s, -.45f, -.1f)); q.Pyeo(1 - i);
        }, .12f, true);
        // 뺏으려고 노림. 무릎을 굽히고 두 손을 들고 까딱까딱
        void Norim(Ae e) => e.Jit("탱탱 노림", (q, dt) => { float x = q.Sec + e.seed, b = Mathf.Sin(x * 7); q.Eong(.012f * Mathf.Sin(x * 3.5f), -.055f + .010f * b, -.01f); q.Deung(11, 0, 2 * b); q.Bal(0, .065f, 0, .03f, 0, 15, .4f); q.Bal(1, .065f, 0, -.03f, 0, 15, .4f); for (int i = 0; i < 2; i++) { float s = Sd(i); e.Son(i, new Vector3(s * .165f, .790f + .012f * b * s, .215f), new Vector3(-s * .4f, .6f, .6f), new Vector3(s * .1f, .85f, .5f), .1f, .004f, new Vector3(.8f * s, -.75f, -.1f)); } }, .2f);
        void Garo(Ae e) => e.Jit("탱탱 가로챔", (q, dt) => { float x = q.Sec, o = S(x / .10f); q.Eong(0, -.02f, 0); q.Deung(-4 * o, 14 * o, 0); q.Bal(0, .05f, 0, -.02f, 20 * o); q.Bal(1, .05f, 0, .04f, 20 * o); bool jm = k == K.Son && ju == e; var a = e.T.InverseTransformPoint(p); var h = new Vector3(Mathf.Clamp(a.x, -.10f, .36f), Mathf.Clamp(a.y, .75f, 1.22f), Mathf.Clamp(a.z, .10f, .30f)); if (jm) h = Vector3.Lerp(at0, new Vector3(.17f, .78f, .20f), S((x - at1) / .3f)); else { at0 = h; at1 = x; } e.Son(0, h, new Vector3(-.2f, .35f, .85f), new Vector3(-.05f, .95f, -.2f), jm ? .6f : .05f, Rb, new Vector3(1, -.3f, 0)); q.Pal(1, new Vector3(-.5f, -.8f, 0), new Vector3(-.3f, -.1f, .9f)); }, .08f, true); float at1;
        void Dolgi(Ae e) => e.Jit("탱탱 한바퀴", (q, dt) => { float x = q.Sec, a = S(x / .12f) * (1 - S((x - .74f) / .2f)), h = S((x - .85f) / .2f), w = Mathf.Sin(x * 12) * (1 - S((x - .85f) / .5f)); q.Eong(.012f * w * h, -.03f, 0); q.Deung(3, 0, 5 * w * h); q.Gogae(-6 * h, 0, 6 * w * h); q.Bal(0, .045f, 0, .02f); q.Bal(1, .045f, 0, -.02f); for (int i = 0; i < 2; i++) { float s = Sd(i); if (h > .3f) e.Heori(i); else { q.Nwa(i); q.Pal(i, new Vector3(.95f * s, -.5f + .35f * a, 0), new Vector3(.95f * s, -.35f + .5f * a, .1f)); } } }, .12f, true);

        // ── 공 ──
        void Nota(Vector3 from, Vector3 vv) { p = from; v = vv; k = K.Nal; ju = null; t = nal = rest = 0; tung = 0; gul = false; dol = Random.onUnitSphere * R(8, 26); jul.Clear(); }
        void Nalda(float d)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(d / .008f), 1, 8); float h = d / n; for (int i = 0; i < n && k == K.Nal; i++)
            {
                if (gul)
                {
                    if (!Matmap.Raycast(p + Vector3.up * .06f, Vector3.down, out var b, .14f, Mak, QueryTriggerInteraction.Ignore)) gul = false; else { p.y = b.point.y + Rb; if (b.normal.y < .995f) v += Vector3.ProjectOnPlane(Vector3.down * G, b.normal) * (.35f * h); v.y = 0; float far = na.Far(p); v = Vector3.MoveTowards(v, Vector3.zero, h * (.55f + 3 * Mathf.Clamp01((far - 1.7f) * .8f))); }
                }
                else v.y -= G * h;
                var m = v * h; float l = m.magnitude; if (l < 1e-6f) continue;
                if (Matmap.Raycast(p, m / l, out var c, l + Rb, Mak, QueryTriggerInteraction.Ignore) && Vector3.Dot(c.normal, m) < 0) { p = c.point + c.normal * (Rb + .0004f); Twim(c.normal); } else p += m; if (nal > .12f) Momdae();
            }
            if (p.y < floor - 3 || (p - na.P).magnitude > 9 || rest > 9 && (p - na.P).magnitude > 1.3f) { p = na.P - j.CamF * .8f + Vector3.up * .6f; v = Vector3.zero; gul = false; jul.Clear(); }      // 딴 데로 빠졌을 때
        }
        static int Mak => ~(1 << 2 | 1 << 4);
        void Twim(Vector3 n)
        {
            float vn = -Vector3.Dot(v, n); var vt = v + n * vn; bool ba = n.y > .5f; if (vn > .25f) { float f = Mathf.Clamp01(vn / 7); j.Snd(Taeng, p, .10f + .62f * f, Mathf.Lerp(.86f, 1.10f, f) * (ba ? 1 : .92f) + R(-.02f, .02f)); nulT = 0; } if (vn > 5.5f && ba) Ch.Spray(p, Vector3.up * .25f, .35f, 5, .014f, .35f, new Color(.80f, .72f, .56f, .5f), false);
            if (ba && kk && vn > .8f) { kk = false; tung++; v = kick; dol = Random.onUnitSphere * R(10, 32); return; }
            if (ba)
            {
                tung++; float up = vn * Mathf.Lerp(.60f, .82f, Mathf.InverseLerp(1.2f, 4, vn)), T = 2 * up / G; vt = vt * .90f + j.CamR * (R(-.22f, .22f) * Mathf.Clamp01(vn / 4)); float x = X(p), z = -.235f - Z(p); if (Mathf.Abs(x) < .9f && Mathf.Abs(z) < .6f && up > 2) vt = j.CamR * Mathf.Clamp(Vector3.Dot(vt, j.CamR), -.8f, .8f) + j.CamF * (z / T * .8f);      // 내 앞에서 튀는 공은 앞뒤로는 덜 벗어남
                v = vt + n * up; dol = Vector3.Cross(n, vt) / Rb * .5f + Random.onUnitSphere * 6; if (up < .42f) { gul = true; v.y = 0; } return;
            }
            v = vt * .92f + n * vn * .84f;
        }
        // 사람 몸에 부딪힘
        void Momdae()
        {
            foreach (var e in ae) { if (e == naega && nal < .55f || e.na && nal < .4f) continue; if (sok.TryGetValue(e, out var s) && (Time.time - s.sik < .7f || s.dan is 3 or 5 or 7)) continue; if (Dat(e.P, e.m.Head, e.na ? .100f : .125f, out var n, out bool mori)) Maja(e, n, mori); if (k != K.Nal) return; }
            foreach (var f in nam) if (f && Dat(f.transform.position, f.HeadBone.position + Vector3.up * .11f, .13f, out var n, out _)) { v = Vector3.Reflect(v, n) * .7f; p += n * .01f; j.Snd("tok", p, .3f, 1.3f); }
        }
        bool Dat(Vector3 P, Vector3 H, float r, out Vector3 n, out bool mori) { mori = true; n = p - H; if (n.magnitude < .150f + Rb && Vector3.Dot(n, v) < 0) { n.Normalize(); return true; } mori = false; n = p - P; float y = n.y; n.y = 0; if (y < .05f || y > H.y - P.y - .12f || n.magnitude > r + Rb || Vector3.Dot(n, v) >= 0) return false; n = n.sqrMagnitude < 1e-5f ? Vector3.forward : n.normalized; return true; }
        void Maja(Ae e, Vector3 n, bool mori)
        {
            float sp = -Vector3.Dot(v, n); j.Snd("tok", p, .22f + .08f * Mathf.Min(5, sp), mori ? 1.05f : .8f); p += n * .01f; if (sp < 1.1f || gul) { v = Vector3.Reflect(v, n) * .45f; v.y = gul ? 0 : v.y; return; }
            kk = false; if (e.na) { v = Vector3.Reflect(v, n) * .5f; na.b.Kkuk(-.8f); na.Pyo("aya", .6f); return; }
            // 맞은 애는 펄쩍, 공은 내 쪽으로 도로 튐
            var s = sok[e]; bool jarang = s.dan == 8; s.dan = 1; s.t = 0; s.sik = Time.time; e.gada = null; e.Pyo("aya", mori ? 1.1f : .8f); Majeum(e, mori, Vector3.Dot(n, e.T.forward) < -.1f); if (mori) e.b.Kkuk(-1.6f); else e.b.Ttwio(1.7f); j.Snd("boing", p, .16f, 1.5f); j.Thud(.06f, .014f); j.Hae(e, 1, jarang ? "탱탱제머리" : mori ? "탱탱머리" : "탱탱엉덩이"); naega = null; float sx = Mathf.Sign(X(e.P)); v = Baro(p, Pl(sx * R(.14f, .30f), .92f), R(.62f, .74f)); nal = 0; tung = 1; if (jarang || mori) haem = true;
            foreach (var o in ae) if (o != e) { if (o.na) { o.Pyo(null); o.Eol(2); usT = 1.3f; } else if (sok[o].dan is 0 or 9) { sok[o].dan = 9; sok[o].t = 0; sok[o].look = e.P; o.gada = null; o.Eol(2); Utda(o, e.P); } } if (jarang && !e.na) j.Hae(j.Malae(e), 1, "탱탱웃김");
        }
        float usT;
        // 내가 내리침. him은 세기, w는 손이 간 쪽
        void Deonji(float him, Vector2 w)
        {
            beon++; Jeok(); haem = beon > 1 || bad > 0; float H = Mathf.Lerp(1.24f, 2.55f, him), sl = w.x; var from = gong.position; from += -j.CamF * (-.235f - Z(from)) * -.5f; float h0 = Mathf.Max(.15f, from.y - floor), vi = Mathf.Sqrt(2 * G * H) * 1.12f, v0 = Mathf.Max(2.4f, Mathf.Sqrt(Mathf.Max(0, vi * vi - 2 * G * h0))), t1 = (-v0 + Mathf.Sqrt(v0 * v0 + 2 * G * h0)) / G, tu = Mathf.Sqrt(2 * H / G), td = Mathf.Sqrt(2 * Mathf.Max(.05f, H - .85f) / G), x0 = X(from);
            Ae who = null; if (Mathf.Abs(sl) > .60f) { float best = 9; foreach (var e in ae) { float x = X(e.P); if (e.na || x * sl < .3f || sok[e].dan is 1 or 5) continue; float d = e.Far(na.P); if (d < best && d < 2.6f) { best = d; who = e; } } }
            if (who != null) { var q = Vector3.Lerp(from, who.P, .45f); q.y = floor + Rb; float y = R(0, 1) < .45f ? who.m.Head.y - floor : R(.48f, .72f), T2 = .20f + .10f * (1 - him); Nota(from, (q - from) / t1); v.y = -v0; kick = Baro(q, new Vector3(who.P.x, floor + y, who.P.z), T2); }
            else { float dx = sl * (Mathf.Abs(sl) > .60f ? 1.5f : .36f) + R(-.11f, .11f) * (.5f + 1.7f * him), tx = Mathf.Abs(sl) > .60f ? x0 + dx : Mathf.Clamp(x0 + dx, -.40f, .38f), v1 = sl * .5f; Nota(from, j.CamR * v1 + Vector3.down * v0); kick = j.CamR * ((tx - x0 - v1 * t1) / (tu + td)) + j.CamF * ((-.235f - Z(from)) / tu) + Vector3.up * Mathf.Sqrt(2 * G * H); }
            kk = true; naega = na; su = 0; jjakOk = false; grabbed = 9; j.Snd("whoosh", p, .16f + .2f * him, 1.5f); na.b.Kkuk(-.5f - .5f * him); na.Pyo(null); na.Eol(0); foreach (var x in sok) if (x.Value.dan == 0) x.Key.Eol(him > .75f ? 3 : 0);
        }
        // 폭 잡힘
        void Bada()
        {
            float sp = Mathf.Min(7, v.magnitude); k = K.Son; ju = na; t = 0; bad++; ieo++; kk = false; jip0 = p; jipK = 0; grabbed = 0; mu.v += .28f * sp; still = 0; hwi.Clear(); pend = 0; j.Snd(Chak, p, .45f + .06f * sp, R(.95f, 1.06f)); j.Thud(.045f, .006f); na.b.Kkuk(-.35f - .08f * sp); na.Pyo(null); na.Eol(2); usT = 1.0f; if (bad >= 1) haem = true;
            if (su > 0) { bool sin = su > choego; choego = Mathf.Max(choego, su); if (su >= 2) { var o = j.Malae(); j.Hae(o, sin ? 1 : 0, sin && su > 2 ? "탱탱손뼉많이" : "탱탱손뼉", su); foreach (var e in ae) if (!e.na && sok[e].dan == 0 && R(0, 1) < .6f) { e.Eol(2); e.b.Kkuk(1); } } } else if (ieo == 3) j.Hae(j.Malae(), 0, "탱탱잘함");
            else if (!alryeo && bad >= 4 && choego == 0) { alryeo = true; foreach (var e in ae) if (!e.na && e.Beon == 1) j.Hae(e, 1, "탱탱손뼉쳐봐"); } foreach (var x in sok) if (x.Value.dan == 4) { x.Value.sil++; j.Hae(x.Key, 0, "탱탱아깝"); } Jeok();
        }
        void Jeok() => j.last = $"탱탱볼 {beon}번 튀김, {bad}번 받음, 손뼉 많게는 {choego}번";

        public override void Haru()
        {
            t += dt; nal += dt; nulT += dt; grabbed += dt; jjakT += dt; jipK = Mathf.MoveTowards(jipK, 1, dt / .07f); mu.To(0, 4.2f, .5f, dt); lmu.To(0, 5, .4f, dt); if (usT > 0 && (usT -= dt) <= 0) na.Eol(0); gaT = na.b.gal == Vector3.zero ? gaT + dt : 0; if (gaT > .5f && na.Far(ga) > .6f && k == K.Son) ga = na.P;
            // 손. 마우스가 간 만큼 그대로
            float h = j.Nopi(Pl(0, .9f)); var d = j.gan * h; hx = Mathf.Clamp(hx + d.x, -.42f, .42f); hy = Mathf.Clamp(hy + d.y, .47f, 1.26f); sonV = Vector2.Lerp(sonV, d / dt, Ex(30, dt)); sonVy = sonV.y; still = d.sqrMagnitude > 1e-7f || geoT > 0 ? 0 : still + dt; bool nae = k == K.Son && ju == na; if (k == K.Nal && !gul && still > .15f && hy < .72f) hy = Mathf.MoveTowards(hy, .72f, dt * .9f);      // 내리친 다음 가만있으면 허리를 펴고 기다림
            j.Geotda(k == K.Nal ? 2.7f : 1.7f, 0); geoT = j.geot.sqrMagnitude > .04f ? geoT + dt : 0; foreach (var e in ae) { if (e.na) continue; var q = e.P - na.P; q.y = 0; float l = q.magnitude; if (l < .70f && l > .01f) { q /= l; na.b.gal -= q * Mathf.Max(0, Vector3.Dot(na.b.gal, q)) * Mathf.Clamp01((.70f - l) / .14f); } }      // 애들 몸을 뚫고 걷지 않게
            if (k == K.Jup && ju == na) { na.b.gal = Vector3.zero; na.b.bo = null; var g = p - na.P; g.y = 0; float l = g.magnitude; if (l > .05f) { na.b.bo = Mathf.Atan2(g.x, g.z) * Mathf.Rad2Deg - 17; if (t < .24f) na.b.gal = g / l * Mathf.Clamp((l - .33f) * 6, -.22f, .9f); } } else if (na.b.gal == Vector3.zero) { bool meol = k == K.Nal && (gul || na.Far(p) > 1.1f && tung > 1) && na.Far(p) > .5f; if (meol) na.Yaw(p); else na.b.bo = j.Lens.transform.eulerAngles.y + 180 - 14 - hx * 38; }
            na.bora = nae ? still > 2.2f || grabbed < .6f ? p : Pl(hx * .8f, .25f + .6f * Mathf.InverseLerp(.5f, 1.2f, hy)) - j.CamF * .3f : ju != null && ju != na ? ju.m.Head : p; cup = Mathf.MoveTowards(cup, k == K.Nal && nal > .06f || nae && sonVy > -.9f && hy < .93f && (grabbed < .55f || still > 1.7f) ? 1 : 0, dt * (nae && sonVy < -.9f ? 14 : 7)); aw = Mathf.MoveTowards(aw, k == K.Nal && !gul && !Deokgong && nal > .08f && geoT < .25f && na.Far(p) < 1.3f ? 1 : 0, dt / .16f);
            if (nae) Deulgo(); else if (k == K.Nal) Tteum(); else if (k == K.Jup) Jum(); foreach (var e in ae) if (!e.na) Ae_(e, sok[e]); Kam();
        }
        bool Deokgong => k == K.Nal && naega != null && !naega.na && sok[naega].dan == 8;      // 덕배가 뽐내며 튀긴 공
        void Deulgo()
        {
            if (pend > 0) { pend -= dt; hy = Mathf.Max(.47f, hy - dt * 3.5f); if (pend <= 0 || hy < .60f) { pend = 0; Deonji(pendH, pendW); } return; }
            if (t > .12f && hwi.Step(j.gan, dt, Vector2.down, 66, 1.5f, 6.2f)) { pend = hy > .66f ? .045f : .001f; pendH = hwi.him; pendW = hwi.jjok; } else if (t > .25f && hy < .50f && sonVy < -.35f) { pend = .001f; pendH = 0; pendW = Vector2.down; }      // 살살 내려도 조금은 튐
            // 가만있으면 손바닥에서 톡톡 던졌다 받음
            float s = still - 2.4f; if (s > 0) { float o = Mathf.Repeat(s - dt, 1.15f), n = Mathf.Repeat(s, 1.15f); if (n < o && s > dt || s <= dt) { mu.v -= .35f; } if (o < .29f && n >= .29f) { mu.v += .45f; j.Snd(Chak, p, .16f, 1.3f); } }
        }
        float pendH; float Tok { get { float s = still - 2.4f; if (s <= 0) return 0; float u = Mathf.Repeat(s, 1.15f) / .29f; return u < 1 ? .41f * u * (1 - u) : 0; } }
        Vector3 rel; bool relOk;
        void Tteum()
        {
            var a0 = p; Nalda(dt); if (k != K.Nal) return; rot = Quaternion.AngleAxis(dol.magnitude * dt * Mathf.Rad2Deg, dol.normalized) * rot; if (gul) dol = Vector3.Cross(Vector3.up, v) / Rb; rest = gul && v.magnitude < .5f ? rest + dt : 0;
            // 손뼉
            if (aw > .7f) { var at = na.T.InverseTransformPoint(Pl(hx, hy)); var L = Oen(null); float c = Vector2.Distance(at, L); if (at.x < L.x + .03f && Mathf.Abs(at.y - L.y) < .10f) c = Mathf.Min(c, .04f); if (c > .105f) jjakOk = true; if (c < .062f && jjakOk && p.y - floor > .55f) { jjakOk = false; su++; jjakT = 0; lmu.v += .55f; j.Snd("clap", na.P + Vector3.up * .8f, .42f, R(1.02f, 1.14f)); na.b.Kkuk(.35f); } }
            // 손에 닿았나. 화면에서 보이는 대로 봄
            float hyy = hy; bool gakk = na.Far(p) < .85f && !gul; var r = new Vector3(X(p) - hx, p.y - floor - hyy, 0); if (gakk) { var r0 = relOk ? rel : r; var s = r - r0; float u = s.sqrMagnitude > 1e-8f ? Mathf.Clamp01(-Vector3.Dot(r0, s) / s.sqrMagnitude) : 0; float m = (r0 + s * u).magnitude; bool nari = v.y < .3f && !kk && (naega != na || tung > 0), oreum = v.y > 0 && !kk && nal > .12f && hy > .72f && r0.y < 0; if (m < .092f && (nari || oreum) && nal > .1f) { relOk = false; Bada(); return; } } rel = r; relOk = gakk;
            if (kk == false && tung == 3 && ieo > 0 && naega == na) ieo = 0;
            // 가까이 가면 저절로 주움
            if (nal > .5f && p.y - na.P.y < .16f && Mathf.Abs(v.y) < 1.4f && v.magnitude < 1.7f) { meonT = gul && na.Far(p) < 1.3f ? meonT + dt : 0; if (na.Far(p) < .50f + Mathf.Max(0, meonT - 3) * .5f && !Gajjok()) { Jupda(na); return; } } else if (rest > 4 && p.y - na.P.y >= .16f) { v = Vector3.ProjectOnPlane(na.P - p, Vector3.up).normalized * .9f + Vector3.up * .8f; gul = false; rest = 0; }      // 높은 데 올라앉으면 굴러 내려옴
        }
        bool Gajjok() { foreach (var x in sok) if (x.Value.dan == 2 && x.Key.Far(p) < .45f) return true; return false; }
        void Jupda(Ae e) { k = K.Jup; ju = e; if (!e.na) sok[e].dan = 10; t = 0; v = Vector3.zero; meonT = 0; e.gada = null; e.b.gal = Vector3.zero; e.Jit("탱탱 줍기", (q, d) => Jupgi(e, q, d), .14f, true); foreach (var x in sok) if (x.Value.dan == 2 && x.Key != e) { x.Value.dan = 0; x.Key.gada = null; x.Key.Seo("탱탱 구경"); } }
        void Jum()
        {
            if (t > .33f && t - dt <= .33f) { jip0 = p; jipK = 0; j.Snd(Chak, p, .22f, 1.25f); } if (t < .64f) return; k = K.Son; t = 0; pend = 0; hwi.Clear(); if (ju == na) { hx = Mathf.Clamp(X(na.L(.19f, 0, .22f)), -.3f, .1f); hy = .74f; grabbed = 0; na.Jit("탱탱 놀기", Mom, .2f); } else { var s = sok[ju]; s.dan = 3; s.ma = 0; s.t = 0; ju.u = .5f; var e = ju; e.Jit("탱탱 들기", (q, d) => Chida(e, q, d), .2f, true); }
        }

        // ── 애들 ──
        void Ae_(Ae e, Sok s)
        {
            s.t += dt; if (e.gada == null && s.dan is 0 or 4 or 9) e.Bikyeo(.60f); Dolla(e, s); if (e.gada == null && (s.dan is 0 or 9 || s.dan == 1 && s.t > .25f)) { var q = e.P - na.P; q.y = 0; float l = q.magnitude; if (l < .66f && l > .01f) { e.v = 1.5f; e.meot = .04f; var a = na.P + q / l * .88f; if (Teo(a)) e.gada = a; } } switch (s.dan)      // 너무 붙으면 한 발 물러남
            {
                case 0:
                    e.bora = ju != null && k == K.Son ? ju == na && still < 2 ? p : ju.m.Head : p; if (e.gada == null) { e.Yaw(e.P + (na.P - e.P).normalized * .9f - j.CamF * .6f); if (na.Far(ga) < .75f && e.Far(Jari(e)) > .40f && !gul) { e.v = 1.6f; e.gada = Jari(e); } }
                    // 굴러가서 멈춘 공. 내가 안 가면 가까운 애가 주워서 던져 줌
                    if (k == K.Nal && (rest > 1.1f && na.Far(p) > .75f || rest > 2.6f) && geoT <= 0 && !Meonjeo() && Gakkaun() == e) { s.dan = 2; s.t = 0; e.v = 2.2f; e.meot = .30f; e.gada = p; e.jit = ""; e.Seo("탱탱 주우러"); break; }
                    // 덕배는 해 보고 싶어서 옆에 붙음
                    if (e.Beon == 0 && T > nextDeok && k == K.Son && ju == na && bad >= 2 && Teo(na.P - j.CamR * .74f - j.CamF * .10f)) { s.dan = 4; s.t = 0; s.sil = 0; e.v = 2; e.meot = .08f; j.Hae(e, 1, "탱탱나도"); Norim(e); } break;
                case 1: if (s.t > 1.15f && !e.b.Tteo) { s.dan = 0; e.Pyo(null); e.Eol(0); e.Seo("탱탱 구경"); e.v = 1.6f; } break;
                case 2:
                    e.bora = p; if (k != K.Nal) { s.dan = 0; e.gada = null; e.Seo("탱탱 구경"); break; } e.gada = p; if (e.Far(p) < .36f && gul) { e.Yaw(p); Jupda(e); } else if (s.t > 6) { s.dan = 0; e.gada = null; rest = 0; } break;
                case 3:
                    // 주웠음. 옆으로 비켜서 한 번 튀겨 줌
                    if (s.ma == 3) { if (s.t > .45f) { s.dan = 0; e.Seo("탱탱 구경"); } break; } if (k != K.Son || ju != e) { s.dan = 0; e.gada = null; e.Seo("탱탱 구경"); break; } e.bora = na.m.Head; if (s.ma == 0) { float xx = X(e.P); s.ma = 1; if (Mathf.Abs(xx) < .60f && Z(e.P) > -.1f) { e.v = 1.8f; e.meot = .12f; e.gada = na.P + j.CamR * ((xx >= 0 ? 1 : -1) * .85f) + j.CamF * .05f; } }
                    if (s.ma == 1) { if (e.gada != null && s.t < 2) break; s.ma = 2; s.t = 0; e.gada = null; } e.Yaw(na.P); e.u = s.t < .50f ? Mathf.Lerp(.5f, 1, S(s.t / .40f)) : Mathf.Lerp(1, -.05f, (s.t - .50f) / .10f); if (s.t > .30f && s.t - dt <= .30f) j.Hae(e, 0, "탱탱받아"); if (s.t >= .56f) { Neomgim(e); s.t = 0; s.ma = 3; } break;
                case 10: e.bora = p; if (k == K.Nal) { s.dan = 0; e.Seo("탱탱 구경"); } break;      // 줍는 중
                case 4: Yeop(e, s); break;
                case 5: Garochae(e, s); break;
                case 6: e.bora = s.t < .8f ? na.m.Head : e.P + e.T.forward + Vector3.up * .3f; if (e.gada == null || s.t > 2.2f) { e.gada = null; e.Yaw(e.P - j.CamF - j.CamR * ja[e.Beon].x * .15f); if (e.jit != "탱탱 들기") { e.u = .5f; e.Jit("탱탱 들기", (q, d) => Chida(e, q, d), .2f); j.Hae(e, 1, "탱탱자랑"); e.Eol(0); e.Pyo("heh", 1.5f); s.dan = 7; s.t = 0; } } break;
                case 7:
                    e.bora = e.P + e.T.forward * .5f + Vector3.up * .4f; { float x = s.t - .35f; if (x > 0) e.u = x < .42f ? Mathf.Lerp(.5f, 1.04f, S(x / .34f)) : Mathf.Lerp(1.04f, -.05f, (x - .42f) / .085f); if (x >= .48f) { Sege(e); s.dan = 8; s.t = 0; s.yaw = e.T.eulerAngles.y; } } break;
                case 8: if (s.t > .10f && e.jit != "탱탱 한바퀴") Dolgi(e); { float x = S((s.t - .12f) / .72f); e.b.dolda = 3; e.b.bo = s.yaw + 360 * x; e.bora = s.t < 1.0f ? e.P + e.T.forward * 2 + Vector3.up : na.m.Head; } if (s.t > 2.6f) { s.dan = 0; e.Seo("탱탱 구경"); } break;      // 못 맞고 지나갔을 때
                case 9: e.bora = s.look + Vector3.up * .9f; e.Yaw(e.P + (s.look - e.P).normalized * .5f - j.CamF * .8f); if (s.t > 1.5f) { s.dan = 0; e.Eol(0); e.Seo("탱탱 구경"); } break;
            }
        }
        bool Meonjeo() { foreach (var x in sok) if (x.Value.dan is 2 or 3 or 10) return true; return false; } Ae Gakkaun() { Ae o = null; float b = 99; foreach (var x in sok) if (x.Value.dan == 0 && x.Key.Far(p) < b) { b = x.Key.Far(p); o = x.Key; } return o; }
        Vector3 SonP(Ae e) { e.b.Sonba(0, out var c, out var z, out var n); return c + n * Rb + z * .012f; }
        // 나한테 한 번 튀겨서 넘겨줌
        void Neomgim(Ae e) { var a = SonP(e); float sx = X(e.P) >= 0 ? 1 : -1; var to = Pl(sx * R(.16f, .30f), .92f); var q = Vector3.Lerp(a, to, .48f); q.y = floor + Rb; Nota(a, Vector3.zero); const float t1 = .17f; v = (q - a) / t1 + Vector3.up * (.5f * G * t1); float H = R(1.12f, 1.30f), T2 = Mathf.Sqrt(2 * H / G) + Mathf.Sqrt(2 * (H - .92f) / G); kick = (to - q) / T2; kick.y = Mathf.Sqrt(2 * G * H); kk = true; naega = e; su = 0; jjakOk = false; j.Snd("whoosh", a, .2f, 1.5f); }
        // 덕배가 뽐내느라 세게 튀김. 제 머리로 도로 떨어짐
        void Sege(Ae e) { var a = SonP(e); var q = a + e.T.forward * .02f; q.y = floor + Rb; Nota(a, Vector3.zero); v = (q - a) / .07f; float H = 2.35f, y = e.m.Head.y - floor + .12f, T2 = Mathf.Sqrt(2 * H / G) + Mathf.Sqrt(2 * (H - y) / G); var to = e.P - e.T.forward * -.015f; kick = (to - q) / T2; kick.y = Mathf.Sqrt(2 * G * H); kk = true; naega = e; j.Snd("whoosh", a, .35f, 1.35f); e.b.Kkuk(-.8f); foreach (var o in ae) if (o != e && (o.na || sok[o].dan == 0)) o.Eol(3); usT = .8f; }
        // 옆에 와서 노림. 내가 튀기면 떨어지는 데로 가서 먼저 채 감. 내가 손을 높이 뻗으면 내가 먼저
        void Yeop(Ae e, Sok s)
        {
            float sd = -1; e.bora = p; var at = na.P + j.CamR * (sd * .74f) - j.CamF * .10f; if (k == K.Nal && !kk && Yecheuk(1.16f, out float x, out float left) && nal > .15f && left < .62f && Mathf.Abs(x) < .5f && X(e.P) < 0) { at = na.P + j.CamR * Mathf.Min(-.44f, x - .22f) - j.CamF * .16f; e.v = 2.6f; if (left < .16f && v.y < 0 && x - X(e.P) < .52f) { s.dan = 5; s.t = 0; e.gada = null; e.b.Ttwio(1.35f); Garo(e); return; } } else e.v = 2;
            if (e.Far(at) > .10f) e.gada = at; else { e.gada = null; e.Yaw(na.P - j.CamF * .5f); } if (k == K.Son && ju != na || s.t > 11 || s.sil >= 3 || !Teo(at)) { s.dan = 0; nextDeok = T + 9; e.gada = Jari(e); e.Eol(4); e.Seo("탱탱 구경"); }
        }
        void Garochae(Ae e, Sok s)
        {
            e.bora = p; if (k == K.Nal && s.t < .5f) { float y = p.y - floor; var h = e.T.InverseTransformPoint(p); if (y < 1.21f && y > .7f && new Vector2(h.x - .10f, h.z - .18f).magnitude < .40f) { k = K.Son; ju = e; t = 0; kk = false; jip0 = p; jipK = 0; ieo = 0; j.Snd(Chak, p, .5f, .95f); j.Thud(.04f); e.Pyo("heh", 1.6f); na.Pyo("eo", .9f); j.Hae(e, 1, "탱탱뺏음"); foreach (var o in ae) if (!o.na && o != e) o.Eol(3); } return; }
            if (k == K.Son && ju == e) { if (s.t < .55f || e.b.Tteo) return; s.dan = 6; s.t = 0; nextDeok = T + 22; e.v = 2.1f; e.meot = .12f; e.gada = Jari(e) - j.CamF * .1f; e.Jit("탱탱 들고감", (q, d) => { q.Deung(5); e.Son(0, new Vector3(.18f, .70f + q.Bak * .01f, .19f), new Vector3(-.3f, .9f, .1f), new Vector3(-.2f, .1f, 1), .6f, Rb, new Vector3(.8f, -.7f, -.2f)); }, .2f); return; } s.dan = 4; s.sil++; s.t = 4; Norim(e);
        }

        // ── 카메라 ── 바닥부터 공 꼭대기까지 한 화면에. 멀리 굴러가면 나랑 공이 같이 보이게 물러남. 들고 걸을 때는 평소대로
        void Kam()
        {
            bool nae = k == K.Son && ju == na; if (nae && geoT > .35f) { if (kam) { kam = false; j.KamKkeut(); } return; } if (!kam && nae && gaT < .35f && T > .3f) return; kam = true;
            float top = 1.44f; if (k == K.Nal && !gul && na.Far(p) < 1.6f) { float vy = kk ? kick.y : Mathf.Max(0, v.y), y0 = kk ? 0 : p.y - floor; top = Mathf.Max(top, y0 + vy * vy / (2 * G) + .14f); } topS = Mathf.Lerp(topS, top, Ex(top > topS ? 5 : .7f, dt)); botS = Mathf.Lerp(botS, nae && t > 1.6f && still > 1.2f ? .22f : -.07f, Ex(nae ? .8f : 6, dt));
            float bx = k == K.Nal || k == K.Jup ? X(p) : ju != na ? X(ju.P) : 0, bz = k == K.Nal ? Z(p) : 0, far = Mathf.Max(0, Mathf.Abs(bx) - (ju != null && ju != na || Deokgong ? .55f : .95f)); var c = na.P + j.CamR * (Mathf.Sign(bx) * far * .5f); float D = Mathf.Lerp(2.5f, 3.45f, Mathf.InverseLerp(1.44f, 2.7f, topS)) - .35f * Mathf.InverseLerp(-.07f, .22f, botS) + Mathf.Min(1.6f, far * .75f) + Mathf.Clamp(-bz - .5f, 0, 1.4f); var q = j.Teulan(c - j.CamF * D); D = Mathf.Max(1.2f, Vector3.Dot(c - q, j.CamF)); float y = .86f; q.y = floor + y; float a = Mathf.Atan2(botS - y, D), z = Mathf.Atan2(topS - y, D), m = (a + z) / 2; j.Kamera(q, q + (j.CamF * Mathf.Cos(m) + Vector3.up * Mathf.Sin(m)) * D, Mathf.Clamp((z - a) * Mathf.Rad2Deg + 1.5f, 30, 58), 1.9f);
        }

        public override void Late()
        {
            var at = p; bool son = k == K.Son || k == K.Jup && t > .33f; if (son && ju != null) { at = SonP(ju); if (jipK < 1) at = Vector3.Lerp(jip0, at, S(jipK)); if (ju == na && k == K.Son) at += Vector3.up * Tok; if (k == K.Son) p = at; }
            float n = nulT < .07f && k == K.Nal ? .16f * Mathf.Sin(nulT / .07f * Mathf.PI) : 0; gong.SetPositionAndRotation(at, rot); gong.localScale = new Vector3(1 + n * .5f, 1 - n, 1 + n * .5f); jul.transform.position = at; jul.emitting = k == K.Nal && v.magnitude > 2.4f; var b = Badak(at + Vector3.up * .02f, floor); float h = at.y - b, r = Mathf.Lerp(.030f, .062f, h / 1.6f); geu.SetPositionAndRotation(new Vector3(at.x, b + .004f, at.z), Quaternion.identity); geu.localScale = son ? Vector3.zero : new Vector3(r, .0004f, r);
        }

        // 시험 손. 떨어질 데를 보고 손을 대고, 잘하면 그 사이 손뼉도 침. 서툴면 엉뚱한 데로 감
        float mt, mw = .5f, me, mhx; int mk, mj; Vector2 mp; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            float h = j.Nopi(Pl(0, .9f)); Vector2 To(float x, float y, float sp) => Vector2.ClampMagnitude(new Vector2(x - hx, y - hy), sp * dt) / h; mt += dt; if (k == K.Son && ju == na)
            {
                if (mk != 1) { mk = 1; mt = 0; mw = R(.35f, .8f); mhx = R(-.32f, -.18f); mj = R(0, 1) < (skill < .15f ? 1 : .16f) ? 1 : 0; me = R(-1f, 1f) * (1 - skill) * .30f; mp.x = R(.25f, .55f + .45f * skill); } if (mt < mw) mv = To(mhx, 1.02f, 1.6f); else { float s = Mathf.Lerp(2.2f, 6.8f, mp.x); mv = new Vector2(mj == 1 ? -1.0f : R(-.08f, .08f), -1).normalized * s * dt; } if (mt > mw + .5f) mk = 0; return;
            }
            mk = 0; if (k != K.Nal || Deokgong) return; if (gul || na.Far(p) > .95f && nal > 1.0f) { var d = p - na.P; if (skill > .15f && gul && nal > 1.2f + (1 - skill)) go = new Vector2(Vector3.Dot(d, j.CamR), Vector3.Dot(d, j.CamF)).normalized; return; }
            if (skill < .15f) { mv = To(.35f, .5f, 1); return; }      // 하나도 안 받는 손. 굴러간 공을 애들이 주워 주는지 볼 때
            if (!Yecheuk(.86f, out float x, out float left)) return; if (left > .52f && skill > .5f && nal > .1f && ju == null) { var l = na.L(-.080f, 0, .222f); float lx = X(l); bool n = Mathf.Repeat(nal, .26f) < .13f; mv = To(n ? lx - .005f : lx - .17f, .755f, 2.4f); return; } mv = To(x + me, .86f, Mathf.Lerp(.9f, 2.6f, skill)); if (Mathf.Abs(x) > .44f) go = new Vector2(Mathf.Sign(x), 0);
        }
    }
}
