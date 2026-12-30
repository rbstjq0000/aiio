using System.Collections.Generic;
using UnityEngine;

// 비눗방울. 채가 곧 손. 살살 고르게 저으면 막이 뒤로 부풀고, 끝에서 멈칫하거나 꺾으면 떨어져 나감. 커질수록 빨리 움직이면 터짐
// 빨리 짧게 흔들면 자잘한 게 줄줄이. 천천히 동그랗게 돌리면 끊기지 않아 제일 커짐. 너무 끌면 애들이 와서 터뜨림
public partial class Jangnan
{
    public class NolBang : Nol
    {
        class Bang { public Transform g; public Vector3 p, v; public float r, age, life, seed, chul; public Ae who; }
        // dan은 하는 짓(0 구경, 1 방울 쫓아가 손뼉, 2 터뜨리고 웃음, 3 붙어 있는 걸 터뜨리러 살금살금, 4 얼굴에 튀어서 닦음)
        class Sok { public int dan; public float t, next; public Bang b; public Vector3 jari, c; public bool jja; }
        const float K = 2.2f, Go = .0253f; readonly List<Bang> all = new List<Bang>(); readonly Dictionary<Ae, Sok> sok = new Dictionary<Ae, Sok>(); Transform jar, soapy, wand, pane, film; Material skin, small, big; float hx = -.26f, hy = .02f, L, R_, wet, dip = -1, teojin, jal, best, monT, shake, jul; Vector3 ring, was, vf, vs, dir, wup = Vector3.up, norm; bool first = true; int su, keun; float sut; Transform mul;
        public override string Dan => dip >= 0 ? "방울찍기" : teojin > 0 ? "방울터짐" : R_ > .045f ? "방울크게" : "방울젓기"; public override bool Swim => R_ < .045f && dip < 0;
        static readonly Vector2[] ja = { new Vector2(-1.16f, .22f), new Vector2(1.16f, .24f), new Vector2(.80f, 1.12f), new Vector2(-.78f, 1.15f) }; Vector3 ga; float gaT, floor; Vector3 Jari(Ae e) => j.Teulan(ga + j.CamR * ja[e.Beon].x + j.CamF * ja[e.Beon].y);
        // 막이 지나온 길로 크기를 정함. 1미터쯤 저으면 머리만 해짐
        static float Keugi(float l) => .086f * Mathf.Pow(l / .7f, .46f); static float Haneul(float r) => Mathf.Lerp(2.3f, .80f, Mathf.InverseLerp(.05f, .20f, r));

        public override void Sijak()
        {
            floor = na.P.y; ga = na.P; mul = new GameObject("비눗방울 놀이").transform; var g0 = Stuff.One.Chu("bubj", out var bm); jar = j.Mul("통", Stuff.Cut(g0, v => v.y < .0694f), bm); jar.localScale = Vector3.one * K; soapy = j.Mul("비눗물", Stuff.One.Rod, Stuff.One.Plain(new Color32(196, 232, 244, 255), .95f), jar); soapy.localPosition = new Vector3(0, .0560f, 0); soapy.localScale = new Vector3(.0245f, .0004f, .0245f); wand = j.Mul("wand"); wand.localScale = Vector3.one * K;
            skin = new Material(Stuff.One.bubMat); skin.SetFloat("_Wob", .35f); skin.SetFloat("_Gain", 1.5f); small = new Material(skin); small.SetFloat("_Wob", .22f); small.SetFloat("_Fat", .8f); big = new Material(skin); big.SetFloat("_Wob", .55f); film = j.Mul("막", Stuff.One.Ball, skin); pane = j.Mul("고리 막", Stuff.One.basic[2], skin, wand); pane.localPosition = new Vector3(0, .073f, 0); foreach (var g in new[] { film, pane }) { g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.localScale = Vector3.zero; }
            na.Jit("방울 젓기", Mom, .3f); dip = 0; dir = j.CamR; norm = j.CamR; foreach (var e in ae) { if (e.na) continue; var s = new Sok { jari = Jari(e), next = R(.2f, .9f) }; sok[e] = s; e.v = 1.8f; e.meot = .10f; e.gada = s.jari; e.Eol(0); e.Seo("방울 구경"); } monT = 5;
        }
        public bool Mareum => wet <= 0 && dip < 0;      // 채가 말랐음
        public override void Kkeut() { foreach (var b in all) if (b.g) Destroy(b.g.gameObject); foreach (var g in new[] { jar, wand, film, mul }) if (g) Destroy(g.gameObject); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); } }

        // ── 내 몸 ── 오른손에 채, 왼손에 통. 채가 가는 쪽으로 엉덩이랑 어깨가 따라감
        Vector3 Chae() { var o = na.P - j.CamF * .235f + Vector3.up * (.835f + hy); return o + j.CamR * hx; }
        void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; var at = e.T.InverseTransformPoint(Chae()); float x = at.x, y = at.y, d = dip >= 0 ? Mathf.Sin(Mathf.Clamp01(dip / .56f) * Mathf.PI) : 0; float dy = e.dy.To(Mathf.Lerp(-36, 20, Mathf.InverseLerp(-.34f, .34f, x)) * (1 - d) - 16 * d, 3.2f, .5f, dt), dr = e.dr.To(-x * 24 * (1 - d), 2.8f, .45f, dt), dp = e.dp.To(Mathf.Lerp(20, -7, Mathf.InverseLerp(.52f, 1.02f, y)) * (1 - d) + 8 * d, 3, .5f, dt), ex = e.ex.To(x * .20f * (1 - d), 2.8f, .5f, dt), ey = e.ey.To(-.018f - .10f * Mathf.InverseLerp(.72f, .50f, y) + .012f * Mathf.InverseLerp(.95f, 1.15f, y), 3.2f, .5f, dt);
            q.Eong(ex, ey, 0); q.Deung(dp, dy, dr); q.Gogae(-dp * .4f, -dy * .4f, -dr * .6f); q.Bal(0, .050f, Mathf.Max(0, -ex - .03f) * .5f, .015f, Mathf.Max(0, -ex - .02f) * 260, 14, .35f); q.Bal(1, .050f, Mathf.Max(0, ex - .03f) * .5f, -.015f, Mathf.Max(0, ex - .02f) * 260, 12, .35f);
            // 통
            var jp = Vector3.Lerp(new Vector3(-.150f, .640f, .185f), new Vector3(-.050f, .690f, .235f), d) + new Vector3(ex * .6f, ey * .5f + q.Bak * .006f, 0); e.Son(1, jp, new Vector3(1, .05f, .25f), new Vector3(-.15f, .10f, 1), .42f, .036f, new Vector3(-.75f, -.65f, -.2f));
            // 채. 찍을 때는 고리를 아래로 해서 통에
            float th = Mathf.Lerp(-72, 60, Mathf.InverseLerp(-.28f, .36f, x)) * Mathf.Deg2Rad; var na_ = e.T.TransformDirection(-Mathf.Cos(th), 0, Mathf.Sin(th)); var so = e.T.TransformDirection(Mathf.Sin(th), 0, Mathf.Cos(th)); var p = Chae(); if (dip >= 0) { float a = S(dip / .15f), b = 1 - S((dip - .38f) / .18f), k = Mathf.Min(a, b), pl = Mathf.Sin(Mathf.Clamp01((dip - .15f) / .23f) * Mathf.PI); var top = Ip() + Vector3.up * (.150f - .115f * pl); p = Vector3.Lerp(p, top, k); na_ = Vector3.Slerp(na_, e.T.TransformDirection(-.75f, .05f, -.65f), k); so = Vector3.Slerp(so, e.T.TransformDirection(-.6f, -.45f, .65f), k); }
            e.SonW(0, p, na_, so, .86f, .010f, new Vector3(.75f, -.65f, -.15f));
        }
        Vector3 Ip() { na.b.Sonba(1, out var c, out _, out var n); return c + n * .036f + Vector3.up * (.0694f * K - .070f); }

        // ── 떨어져 나감 ──
        Bang Add(Vector3 p, Vector3 v, float r)
        {
            if (sok.Count == 0) { Bubbles.Add(j.t, p, v, r); su++; return new Bang { p = p }; }      // 딴 데서 꺼냈을 땐 원래 떠다니던 것. 둘레에 있던 애들이 터뜨리러 옴
            if (all.Count > 70) Teo(all[0], null); var g = new GameObject("방울").transform; g.SetParent(mul, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Ball; var q = g.gameObject.AddComponent<MeshRenderer>(); q.sharedMaterial = r > .045f ? big : small; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.SetPositionAndRotation(p, Random.rotation); g.localScale = Vector3.one * r * 2; var b = new Bang { g = g, p = p, v = v, r = r, life = R(6f, 9f) + r * 12, seed = R(0, 99) }; all.Add(b); su++; return b;
        }
        void Teo(Bang b, Ae who) { Bubbles.Splat(j.t, b.p, b.r); if (b.r > .07f) { Ch.Spray(b.p, Vector3.down * .5f, b.r * 9, 10 + (int)(b.r * 90), .013f, .5f, new Color(.86f, .95f, 1, .9f), true); j.Snd("pop", b.p, .5f, Mathf.Lerp(1.1f, .6f, b.r / .2f)); } if (b.g) Destroy(b.g.gameObject); all.Remove(b); if (b.who != null && sok.TryGetValue(b.who, out var s) && s.b == b) s.b = null; }
        void Tteona()
        {
            var b = Add(Jungsim(R_), Vector3.ClampMagnitude(vs, 1.1f) * .55f + Vector3.up * .20f, R_); b.chul = 1; bool sin = R_ > best + .008f; if (R_ > .075f) { keun++; haem = true; j.Thud(.03f); } j.Snd("pop", b.p, .34f, Mathf.Lerp(1.7f, .8f, R_ / .18f)); na.Pyo(null); na.Eol(R_ > .08f ? 2 : 0); sut = .9f; if (R_ > .08f) haem = true;
            if (R_ > .078f) { var w = j.Malae(); if (R_ > .155f) j.Hae(w, 1, "방울왕"); else if (R_ > .125f) j.Hae(w, 1, "방울큼"); else if (sin && best > .05f) j.Hae(w, 1, "방울더큼"); else j.Hae(w, 0, "방울보통"); foreach (var x in sok) if (x.Value.dan == 0) { x.Key.Eol(2); x.Key.b.Kkuk(1.1f); } }
            best = Mathf.Max(best, R_); wet -= .12f + R_ * 1.6f; for (int i = R_ > .06f ? (int)R(1, 3.9f) : 0; i > 0; i--) Add(ring + Random.insideUnitSphere * .02f, vs * .35f + Random.insideUnitSphere * .22f + Vector3.up * .12f, R(.012f, .026f)); L = 0; R_ = 0; jal = .16f;
        }
        // 막이 터짐. who가 있으면 그 애가 터뜨린 것
        void Peong(Ae who)
        {
            var c = Jungsim(R_); Bubbles.Splat(j.t, c, R_); Ch.Spray(c, -dir * .4f, R_ * 9, 8 + (int)(R_ * 90), .013f, .45f, new Color(.86f, .95f, 1, .9f), true); j.Snd("pop", c, .6f, .8f); j.Thud(.05f, .012f); teojin = .55f; na.Pyo("aya", .6f); wet = 0; if (who == null && R_ > .06f) j.Hae(j.Malae(), 0, "방울터짐"); L = 0; R_ = 0;
        }
        bool hun; Vector3 Jungsim(float r) => ring - dir * (r > Go ? Mathf.Sqrt(r * r - Go * Go) * 1.06f : 0);

        public override void Haru()
        {
            gaT = na.b.gal == Vector3.zero ? gaT + dt : 0; if (gaT > .5f && na.Far(ga) > .6f) { ga = na.P; foreach (var x in sok) x.Value.jari = Jari(x.Key); } if (sok.Count > 0) { var c = Vector3.Lerp(ga, na.P, .7f); var p = j.Teulan(c - j.CamF * 3.45f); p.y = floor + .96f; j.Kamera(p, p + j.CamF * 3.45f, 33.5f, 2.4f); }
            float h = j.Nopi(na.P + Vector3.up); hx = Mathf.Clamp(hx + j.gan.x * h, -.40f, .40f); hy = Mathf.Clamp(hy + j.gan.y * h, -.26f, .27f); j.Geotda(.85f, 20); if (na.b.gal == Vector3.zero) na.b.bo = j.Lens.transform.eulerAngles.y + 180 - 16 - hx * 40; na.bora = R_ > .05f ? Jungsim(R_) : wand.position + wup * .16f; if (sut > 0 && (sut -= dt) <= 0) na.Eol(0); if (teojin > 0) teojin -= dt; if (teojin <= 0) na.Pyo(R_ > .06f ? "jip" : null, .15f);
            if (dip >= 0) { float o = dip; dip += dt; if (o < .27f && dip >= .27f) { j.Snd("chal", na.P, .4f, 1.6f); Ch.Spray(Ip() + Vector3.up * .02f, Vector3.up * .3f, .3f, 6, .009f, .4f, new Color(.85f, .95f, 1, .8f), true); wet = 1; j.sseo?.Invoke(1); } if (dip > .56f) { dip = -1; jal = .10f; L = R_ = 0; } } else if (wet <= 0 && teojin <= .25f && !(j.mot?.Invoke() ?? false)) { dip = 0; L = R_ = 0; }
            if (!hun && T > 8 && best < .105f && teojin <= 0 && dip < 0) { hun = true; j.Mal(j.Malae(), 1, "천천히 빙빙 돌려 봐!"); }      // 큰 걸 아직 못 만들었으면 한 번만 알려 줌
            Bangul(); foreach (var e in ae) if (!e.na) Ae_(e, sok[e]); j.last = $"비눗방울 {su}개(큰 것 {keun}개), 제일 큰 것 {best * 200:0}cm";
        }
        // 떠다니는 방울
        void Bangul()
        {
            float now = Time.time; for (int i = all.Count - 1; i >= 0; i--)
            {
                var b = all[i]; b.age += dt; b.chul = Mathf.Max(0, b.chul - dt * .9f); var n = new Vector3(Mathf.PerlinNoise(b.seed, now * .5f) - .5f, (Mathf.PerlinNoise(b.seed + 9, now * .45f) - .5f) * .7f, Mathf.PerlinNoise(b.seed + 21, now * .5f) - .5f) * .34f; float bx = Vector3.Dot(b.p - na.P, j.CamR); var goal = n + j.CamR * (b.age < 3 && Mathf.Abs(bx) < 1.1f ? (bx >= 0 ? .24f : -.24f) : .05f * Mathf.Sin(now * .4f)) + j.CamF * (b.age < 2 ? .06f : 0) + Vector3.up * (b.age < 2.4f ? .115f - b.r * .25f : -.055f - b.r * .15f); b.v = Vector3.Lerp(b.v, goal, Ex(b.r > .06f ? 1.5f : 2.0f, dt)); b.p += b.v * dt; float w = b.chul * .20f * Mathf.Sin(b.age * 19); b.g.position = b.p; b.g.localScale = new Vector3(1 + w, 1 - w, 1 + w * .5f) * b.r * 2; if (b.age > b.life || b.p.y - b.r < floor + .01f || b.age > .4f && (i + Time.frameCount) % 4 == 0 && Physics.CheckSphere(b.p, b.r * .8f, ~(1 << 2), QueryTriggerInteraction.Ignore)) Teo(b, null);
            }
        }
        bool Je(Ae e, Vector3 p) => Vector3.Dot(p - na.P, j.CamR) * ja[e.Beon].x > 0; int Jjotneun() { int n = all.Count > 7 ? -1 : 0; foreach (var x in sok.Values) if (x.dan is 1 or 3) n++; return n; }
        Bang Goreugi(Ae e) { if (Jjotneun() >= 2) return null; Bang o = null; float best_ = 3.4f; foreach (var b in all) { if (b.who != null || b.age < (b.r > .115f ? 1.7f : b.r > .06f ? .8f : .35f) || !Je(e, b.p) || Mathf.Abs(Vector3.Dot(b.p - na.P, j.CamR)) < .60f || b.p.y > floor + 1.62f || b.p.y < floor + .35f) continue; bool mak = false; foreach (var o2 in ae) mak |= o2 != e && !o2.na && o2.Far(b.p) < .42f; if (mak) continue; float d = e.Far(b.p) - b.r * 5; var h = b.p - ga; h.y = 0; if (h.magnitude > 2.6f || d > best_) continue; best_ = d; o = b; } return o; }

        void Ae_(Ae e, Sok s)
        {
            s.t += dt; s.next -= dt; var c = Jungsim(R_); switch (s.dan)
            {
                case 0:
                    e.bora = R_ > .05f ? c : ring; if (e.jit is "방울 손뼉" or "방울 닦기" && s.t > .32f) e.Seo("방울 구경", .22f); if (e.gada == null) { e.Yaw(e.P + (na.P - e.P).normalized * .9f - j.CamF * .55f); if (e.Far(s.jari) > .35f) { e.v = 1.5f; e.gada = s.jari; } } e.Bikyeo(.62f); if (s.next > 0) return; s.next = .12f; var b = Goreugi(e); if (b != null) { s.dan = 1; s.b = b; b.who = e; s.t = 0; e.v = 2.5f; e.Eol(2); e.jit = ""; Salgeum(e, false); if (T > 3) j.Hae(e, 0, "방울간다"); return; }
                    // 오래 끌면 살금살금 와서 터뜨림
                    monT -= dt / 4; if (e.Beon is 0 or 1 && R_ > .108f && monT <= 0 && Je(e, c)) { foreach (var x in sok.Values) if (x.dan == 3) return; monT = 6; s.dan = 3; s.t = 0; e.v = 1.25f; e.Pyo("heh", 2); e.jit = ""; Salgeum(e, true); } return;
                case 1:
                case 3:
                    var at = s.dan == 3 ? c : s.b != null ? s.b.p : default; float r = s.dan == 3 ? R_ : s.b?.r ?? 0; if (s.dan == 3 ? R_ < .05f : s.b == null) { if (!s.jja || s.t > .3f) Geuman(e, s, .25f); return; } e.bora = at; if (s.jja) { s.c = at; if (s.t >= .19f) Jjak(e, s, at, r); return; }
                    float st = .27f + r * .35f; var geon = at + (j.CamF * .62f + j.CamR * (ja[e.Beon].x > 0 ? .78f : -.78f)) * st; float l = e.Far(geon); if (l > .15f) { e.gada = geon; e.v = s.dan == 3 ? 1.35f : at.y > floor + 1.45f ? 1.2f : 2.5f; if (s.t > (s.dan == 3 ? 3.5f : 4)) Geuman(e, s, .5f); return; } if (at.y > floor + 1.50f + r) return; e.gada = null; e.Yaw(at); s.jja = true; s.t = 0; s.c = at; if (at.y > floor + 1.10f) e.b.Ttwio(Mathf.Lerp(1.3f, 2.5f, Mathf.InverseLerp(1.1f, 1.5f, at.y - floor))); Sonppyeok(e, s, r); return;
                case 2: e.bora = na.m.Head; if (s.t > .8f) Geuman(e, s, R(.1f, .5f)); return;
                case 4: if (s.t > .95f) { e.Eol(2); s.dan = 2; s.t = 0; e.Seo("방울 구경"); } return;
            }
        }
        void Geuman(Ae e, Sok s, float swi) { if (s.b != null && s.b.who == e) s.b.who = null; s.b = null; s.dan = 0; s.jja = false; s.t = 0; s.next = swi; e.Eol(0); e.Pyo(null); e.Seo("방울 구경", .22f); }
        // 두 손을 들고 감. 몰래 갈 땐 몸을 숙임
        void Salgeum(Ae e, bool mol) => e.Jit(mol ? "방울 살금" : "방울 쫓기", (q, d) =>
        {
            float k = S(q.Sec / .2f), w = Mathf.Sin((q.Sec + e.seed) * 13) * .012f; q.Eong(0, (mol ? -.07f : -.02f) * k, 0); q.Deung((mol ? 20 : 3) * k, 0, 0); q.Gogae((mol ? -12 : -8) * k, 0, 0); for (int i = 0; i < 2; i++) { float s = Sd(i); e.Son(i, new Vector3(s * .135f, (mol ? .800f : .965f) + w * s, .215f), new Vector3(-s, .05f, .15f), new Vector3(0, .85f, .5f), 0, .003f, new Vector3(s * .85f, -.6f, 0)); q.Pyeo(i); }
        }, .16f, true);
        // 두 손을 벌렸다가 짝
        void Sonppyeok(Ae e, Sok s, float r) => e.Jit("방울 손뼉", (q, d) =>
        {
            float x = q.Sec, k = S(x / .09f), o = 1 - S((x - .12f) / .065f), after = S((x - .34f) / .2f); q.Eong(0, -.022f + .03f * k, .03f * k); q.Deung(Mathf.Lerp(-7, 11, 1 - o) * k, 0, 0); q.Gogae(-7 * k, 0, 0); q.Bal(0, .04f, 0, .05f, 0, 14); q.Bal(1, .04f, 0, -.04f, 0, 14); var m = e.b.Spot(Jase.Chest, new Vector3(0, .06f, .05f)); var c = m + Vector3.ClampMagnitude(s.c - m, .275f); for (int i = 0; i < 2; i++) { float sd = Sd(i); e.SonW(i, c + e.T.right * sd * (.016f + (Mathf.Min(r, .13f) * .9f + .085f) * o) - Vector3.up * .16f * after, e.T.TransformDirection(-sd, 0, .06f), e.T.TransformDirection(-sd * .05f, .80f, .60f), 0, .003f, new Vector3(sd * .85f, -.5f, 0)); q.Pyeo(i); }
        }, .07f, true);
        void Jjak(Ae e, Sok s, Vector3 at, float r)
        {
            s.jja = false; j.Snd("clap", at, .4f, R(1.15f, 1.35f)); if (s.dan == 3) { Peong(e); s.dan = 2; s.t = 0; e.Pyo(null); e.Eol(2); j.Hae(e, 1, "방울장난"); return; } var b = s.b; e.b.Sonba(0, out var c, out _, out _); if ((c - b.p).magnitude > r + .20f || r < .03f && R(0, 1) < .28f) { b.v += Vector3.up * .5f + (b.p - e.P).normalized * .25f; b.who = null; s.b = null; s.dan = 0; s.t = 0; s.next = .25f; e.Eol(3); return; }
            Teo(b, e); s.b = null; s.t = 0; if (r > .095f) { s.dan = 4; j.Thud(.03f, .008f); e.Eol(1); Dakgi(e); j.Hae(e, 1, "방울튐"); foreach (var x in sok) if (x.Key != e && x.Value.dan == 0) { x.Key.Eol(2); x.Value.dan = 2; x.Value.t = 0; } } else { s.dan = 0; s.next = .22f; s.t = 0; if (r > .05f) j.Hae(e, 0, "방울잡음"); }
        }
        // 얼굴에 튄 걸 닦음
        void Dakgi(Ae e) => e.Jit("방울 닦기", (q, d) =>
        {
            float x = q.Sec, k = S(x / .16f) * (1 - S((x - .75f) / .2f)), w = Mathf.Sin(x * 24); q.Eong(0, -.03f * k, -.01f * k); q.Deung(13 * k, 0, 0); q.Gogae(8 * k, 9 * w * k, 0); q.Bal(0, .04f, 0, .02f); q.Bal(1, .04f, 0, -.02f); var h = q.Turn(Jase.Head); for (int i = 0; i < 2; i++) { float sd = Sd(i); e.SonW(i, q.Spot(Jase.Head, new Vector3(sd * (.078f + .012f * w), .100f + .010f * w * sd, .178f)), h * new Vector3(-sd * .35f, 0, -1), h * new Vector3(-sd * .45f, .85f, .1f), .55f, .012f, new Vector3(sd * .8f, -.6f, 0)); }
        }, .10f, true);

        // ── 채랑 막 ── 손이 자리를 잡은 다음 고리가 실제로 간 만큼 부풂
        public override void Late()
        {
            na.b.Sonba(1, out var c1, out _, out var n1); jar.SetPositionAndRotation(c1 + n1 * .036f - Vector3.up * .070f, Quaternion.identity); na.b.Sonba(0, out var c, out _, out var n); float k = dip >= 0 ? Mathf.Min(S(dip / .15f), 1 - S((dip - .38f) / .18f)) : 0; var lean = Vector3.ClampMagnitude(vs * -.10f, .16f); wup = Vector3.Slerp(wup, k > .01f ? Vector3.Slerp((Vector3.up + lean).normalized, (Vector3.down + na.T.right * .02f).normalized, k) : (Vector3.up + lean + j.CamR * hx * .35f).normalized, Ex(30, dt)).normalized;
            var nw = vs.magnitude > .10f ? vs.normalized : norm; if (Vector3.Dot(nw, norm) < 0) nw = -nw; norm = Vector3.Slerp(norm, nw, Ex(9, dt)); var f = Vector3.ProjectOnPlane(norm - j.CamF * .42f, wup).normalized; wand.SetPositionAndRotation(c + n * .010f - wup * .020f, Quaternion.LookRotation(f, wup)); was = ring; ring = wand.position + wup * .073f * K; if (first) { was = ring; first = false; }
            float sd = Mathf.Max(dt, .002f); var v = (ring - was) / sd; if (dt < .0005f) v = vs; vf = Vector3.Lerp(vf, v, Ex(30, dt)); var old = vs; vs = Vector3.Lerp(vs, v, Ex(8, dt)); float sp = vf.magnitude, sl = vs.magnitude; if (sl > .10f) dir = Vector3.Slerp(dir, vs / sl, Ex(12, dt)).normalized; jal -= dt;
            if (dip < 0 && wet > 0 && jal <= 0 && teojin <= 0)
            {
                bool meom = R_ > .045f && sl > .22f && Vector3.Dot(vf, vs / sl) < sl * .30f;
                if (meom) Tteona();
                else if (R_ > .055f && (sp > Haneul(R_) || R_ > .075f && sp - sl > Mathf.Lerp(.95f, .50f, R_ / .2f))) Peong(null);
                else if (sp > 1.25f && R_ < .055f) { L = 0; R_ = 0; jul += sp * dt; if (jul > .085f) { jul = 0; float r = R(.011f, .026f); Add(ring + Random.insideUnitSphere * .01f, vs * .22f + Random.insideUnitSphere * .16f + Vector3.up * .10f, r); wet -= .030f; if (su > 5) haem = true; j.Snd("tok", ring, .10f, R(2.0f, 2.8f)); } }
                else if (sl > .10f) { L += sl * dt; wet -= sl * dt * .10f; if (wet <= 0 && R_ > .06f) wet = .01f; }
                else L = Mathf.Max(0, L - dt * (.10f + L * 1.1f));
                if (L > 0) R_ = Mathf.Min(.24f, Keugi(L)); if (L <= 0) R_ = 0;
            }
            // 막 그리기. 얕을 땐 볼록한 막, 커지면 고리에 걸린 공
            bool on = dip < 0 && wet > 0 && teojin <= 0; pane.localScale = Vector3.one * (on ? .023f : 0); if (!on || L <= 0) film.localScale = Vector3.zero; else { float dep = Go * Mathf.Clamp01(R_ / Go), r = Mathf.Max(R_, Go), st = 1 + .16f * Mathf.Clamp01(sl), tr = sp / Haneul(Mathf.Max(R_, .05f)); film.SetPositionAndRotation(R_ < Go ? ring : Jungsim(R_), Quaternion.LookRotation(dir, Vector3.up)); film.localScale = R_ < Go ? new Vector3(Go * 1.02f, Go * 1.02f, dep) * 2 : new Vector3(1 / Mathf.Sqrt(st), 1 / Mathf.Sqrt(st), st) * (r * 2 * (1 + .025f * tr * Mathf.Sin(Time.time * 31))); skin.SetFloat("_Wob", Mathf.Clamp01(.30f + .7f * Mathf.InverseLerp(.55f, 1, tr))); }
        }

        // 시험 손. 잘하는 손은 살살 가다가 끝에서 꺾고 가끔 동그랗게, 못하는 손은 빠르고 들쭉날쭉
        float mx, my, mt, ms = 1, mv_; int mk; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            mt += dt; float h = j.Nopi(na.P + Vector3.up); if (dip >= 0 || teojin > 0) { mt = 0; mk = R(0, 1) < .30f ? 2 : R(0, 1) < .25f * skill ? 1 : 0; mv_ = Mathf.Lerp(1.7f, .62f, skill) * R(.85f, 1.2f); return; } float v = Mathf.Min(mv_, Haneul(R_) * Mathf.Lerp(1.3f, .72f, skill)) * (1 + (1 - skill) * .5f * Mathf.Sin(T * 9)); if (mk == 2) { v = 2.2f; if (mt > 1.4f) { mk = 0; mt = 0; } }
            Vector2 d; if (mk == 1) { float a = mt * v / .22f; d = new Vector2(Mathf.Cos(a), -Mathf.Sin(a)) * v; if (R_ > .19f || mt > 6) mk = 0; } else { if (hx * ms > .36f || mk == 2 && hx * ms > .16f) { ms = -ms; } d = new Vector2(ms * v, mk == 2 ? 0 : -hy * 1.2f + .10f * Mathf.Sin(T * 2)); } mv = d * dt / h;
        }
    }
}
