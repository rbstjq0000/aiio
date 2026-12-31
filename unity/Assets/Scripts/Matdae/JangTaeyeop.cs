using System.Collections.Generic;
using UnityEngine;

// 태엽 병아리. 왼손에 올려놓고 오른손으로 열쇠를 잡음. 마우스로 동그라미를 그리는 만큼 열쇠가 돌고, 감을수록 뻑뻑해지다가 너무 감으면 손에서 미끄러져 도로 풀림
// 손을 멈추거나 아래로 내리면 땅에 내려놓음. 뒤뚱뒤뚱 걸어가는 걸 쪼그린 채로 따라가고, 이때부터 마우스는 바닥을 짚은 손. 앞을 막으면 버둥거리다 옆으로 돌고, 세게 치면 넘어져서 누운 채로 발만 구름
public partial class Jangnan
{
    public class NolTaeyeop : Nol
    {
        enum K { Gam, Naeryeo, Geot, Jup } K k; float t;      // 감기, 내려놓기, 걷기, 줍기
        const float Mm = .001f, Bal_ = 6.5f * Mm, Gage = 13f, Baq = 1500, Bbar = .086f, Dz = .355f, Dx = .135f;      // 발바닥까지, 다 감으면 걷는 시간, 다 감는 데 드는 각도, 걷는 빠르기, 쪼그린 나한테서 병아리까지
        Transform root, key; readonly Transform[] bal = new Transform[2]; Vector3[] kkok; readonly Vector3[] balK = new Vector3[8]; AudioSource gi_, tt; Dolligi dol; Hull hull;
        float g, gak, gwa, mikk, gamT, nun, nureum, malT, wT, arae, araeR, flo, hd, ph, v, huj, hwim, nt, makT, makW, seT, jjo, duck, ds, swT = 9, sw, np = .5f, bi = 30, tteo, vy, seon, muT; int kan, gamN, nemN, geotN, makN, han; bool nem, busy, nur, jada, gamda; Quaternion ki = Quaternion.identity, q0, q1; Vector3 p, F0, R0, hs, hv, kc, rg; float ha; Chul ax, ay, ar; Chul3 kf;
        public static bool jae; public static float honja = 5.5f, gd = -1; const float jz = .026f, jn = .028f, jo = .014f, Nup = 20, zx = -.80f, zy = .35f, zz = 0, nx = -.15f, ny = 1f, nz = -.4f, ux = -.55f;      // 시험 때 재는 것

        public override string Dan => k switch { K.Gam => mikk > 0 ? "병아리미끄러짐" : "병아리감기", K.Naeryeo => "병아리놓기", K.Jup => "병아리줍기", _ => seT > 0 ? "병아리세우기" : nem ? "병아리누움" : g <= 0 ? "병아리멈춤" : makW > .5f ? "병아리막기" : "병아리걷기" };
        public override bool Swim => k == K.Gam && mikk <= 0 || k == K.Geot && g <= 0;
        Vector3 Ap => Quaternion.Euler(0, hd, 0) * Vector3.forward; void K_(K n) { k = n; t = 0; }

        // ── 물건 ──
        class Hull { public Vector3[] v; }
        // 몸에서 바깥으로 나온 점만 추림. 넘어졌을 때 땅에 딱 닿게 하려고
        static Vector3[] Kkok(Mesh m, Vector3 off)
        {
            var s = new HashSet<int>(); var vs = m.vertices; for (int i = 0; i < 150; i++) { float y = 1 - 2 * (i + .5f) / 150, r = Mathf.Sqrt(1 - y * y), a = i * 2.39996f; var d = new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a)); int b = 0; float x = -9; for (int n = 0; n < vs.Length; n++) { float q = Vector3.Dot(vs[n], d); if (q > x) { x = q; b = n; } } s.Add(b); } var l = new Vector3[s.Count]; int c = 0; foreach (int i in s) l[c++] = vs[i] + off; return l;
        }
        static AudioClip Tok_ => Sfx.New("태엽 톡", .05f, (t, r) => (Nz(r) * .42f * Mathf.Exp(-t * 900) + Mathf.Sin(6.2832f * 3050 * t) * .36f * Mathf.Exp(-t * 300) + Mathf.Sin(6.2832f * 1720 * t) * .30f * Mathf.Exp(-t * 190)) * Mathf.Clamp01(t * 6000));
        static AudioClip Dal => Sfx.New("태엽 달달달", 1f, (t, r) => { float q = Mathf.Repeat(t, 1 / 46f); int k = (int)(t * 46); float a = k % 4 == 0 ? .62f : .34f + .10f * Mathf.Sin(k * 2.4f), f = 1180 + 260 * Mathf.Sin(k * 1.9f); return (Nz(r) * .5f * Mathf.Exp(-q * 700) + Mathf.Sin(6.2832f * f * q) * .55f * Mathf.Exp(-q * 330) + Mathf.Sin(6.2832f * 410 * q) * .35f * Mathf.Exp(-q * 190)) * a; });
        static AudioClip Bak_ => Sfx.New("태엽 발", .06f, (t, r) => (Nz(r) * .25f * Mathf.Exp(-t * 700) + Mathf.Sin(6.2832f * (760 * t - 1500 * t * t)) * .55f * Mathf.Exp(-t * 120)) * Mathf.Clamp01(t * 4000));
        AudioSource So(string n) { var a = new GameObject(n).AddComponent<AudioSource>(); a.transform.SetParent(j.transform, false); a.playOnAwake = false; a.spatialBlend = 0; return a; }
        void So_(AudioClip c, float v, float pi) { tt.pitch = pi; tt.PlayOneShot(c, v); }

        public override void Sijak()
        {
            root = new GameObject("태엽 병아리").transform; root.SetParent(j.transform, false); j.Mul("tbm", root); for (int i = 0; i < 2; i++) { bal[i] = j.Mul(i == 0 ? "tbf0" : "tbf1", root); bal[i].localPosition = new Vector3(9.2f * Mm * Sd(i), 0, 0); var b = bal[i].GetComponent<MeshFilter>().sharedMesh.bounds; for (int n = 0; n < 4; n++) balK[i * 4 + n] = new Vector3((n & 1) == 0 ? b.min.x : b.max.x, b.min.y, (n & 2) == 0 ? b.min.z : b.max.z); } key = j.Mul("tbk", root); key.localPosition = new Vector3(16.2f, 7.6f, 3) * Mm;
            { var l = new List<Vector3>(Kkok(root.GetChild(0).GetComponent<MeshFilter>().sharedMesh, Vector3.zero)); for (int i = 0; i < 8; i++) l.Add(new Vector3(29.5f, 7.6f + 8.9f * Mathf.Cos(i * .7854f), 3 + 8.9f * Mathf.Sin(i * .7854f)) * Mm); kkok = l.ToArray(); }
            gi_ = So("태엽 소리"); gi_.clip = Dal; gi_.loop = true; gi_.volume = 0; tt = So("톱니 소리"); dol = new Dolligi(.05f); flo = na.P.y; Jjok(); Sonja(); rg = na.P; K_(K.Gam); na.Jit("태엽", Mom, .3f); na.b.Kkuk(.2f); j.Snd("tagak", na.P, .25f, 1.7f);
            foreach (var e in ae) { if (e.na) continue; var c = new Chin(); chin[e] = c; e.v = 1.8f; e.meot = .09f; e.gada = Jari(e); e.Eol(0); e.Jit("태엽 구경", (q, d) => ChinMom(e, c, q, d), .3f); }
        }
        public override void Kkeut() { if (root) Destroy(root.gameObject); if (gi_) Destroy(gi_.gameObject); if (tt) Destroy(tt.gameObject); j.KamKkeut(); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); e.Eol(0); } na.b.gal = Vector3.zero; }
        void Jjok() { F0 = j.CamF; R0 = j.CamR; }

        // ── 손 하나가 갈 길 ── 할 일이 바뀌면 있던 데서 짧게 옮겨 감. 다 온 다음에는 준 자리에 딱 붙음
        class Gil
        {
            string n; Vector3 a0, n0, s0, a1, n1, s1, e0, e1; float u = 1, j0, j1;
            public void Ga(Ae e, int i, string nm, Vector3 at, Vector3 na, Vector3 so, float jwi, float rad, Vector3 el, float sec, float arc, float dt)
            {
                at = e.T.InverseTransformPoint(at); na = e.T.InverseTransformDirection(na); so = e.T.InverseTransformDirection(so); if (nm != n) { bool cheot = n == null; n = nm; a0 = a1; n0 = n1; s0 = s1; e0 = e1; j0 = j1; u = cheot ? 1 : 0; } u = Mathf.Min(1, u + dt / sec); float k = S(u);
                a1 = Vector3.Lerp(a0, at, k) + Vector3.up * (arc * Mathf.Sin(k * Mathf.PI)); n1 = Vector3.Slerp(n0, na, k); s1 = Vector3.Slerp(s0, so, k); e1 = Vector3.Slerp(e0, el, k); j1 = Mathf.Lerp(j0, jwi, k); if (u >= 1) { a1 = at; n1 = na; s1 = so; e1 = el; j1 = jwi; } e.Son(i, a1, n1, s1, j1, rad, e1);
            }
            public bool Da => u >= 1;
        }
        readonly Gil g0 = new Gil(), g1 = new Gil();

        // ── 손가락 ── 검지랑 엄지 끝을 열쇠에 갖다 댐
        readonly Transform[] ga_ = new Transform[3]; Vector3 vI, vT; float fL;
        void Sonja() { foreach (var x in na.T.GetComponentsInChildren<Transform>(true)) { if (x.name == "IdxAL") ga_[0] = x; else if (x.name == "IdxBL") ga_[1] = x; else if (x.name == "ThumbL") ga_[2] = x; } if (!ga_[0] || !ga_[1] || !ga_[2]) return; var d = ga_[1].position - ga_[0].position; fL = d.magnitude; vI = Quaternion.Inverse(ga_[0].rotation) * d.normalized; vT = vI; }
        void Jipge(Vector3 a, Vector3 b, float w)
        {
            if (w <= 0 || !ga_[2]) return; Transform A = ga_[0], B = ga_[1], C = ga_[2]; Quaternion a0 = A.rotation, b0 = B.rotation, c0 = C.rotation; Vector3 Tip() => B.position + B.rotation * vI * (fL * .95f);
            for (int i = 0; i < 6; i++) { B.rotation = Quaternion.FromToRotation(Tip() - B.position, a - B.position) * B.rotation; float be = Vector3.Angle(A.rotation * vI, B.rotation * vI); if (be > 84) B.rotation = Quaternion.Slerp(A.rotation * Quaternion.Inverse(a0) * b0, B.rotation, 84 / be); A.rotation = Quaternion.FromToRotation(Tip() - A.position, a - A.position) * A.rotation; }
            C.rotation = Quaternion.FromToRotation(C.rotation * vT, b - C.position) * C.rotation; if (w < 1) { var a1 = A.rotation; var b1 = B.rotation; A.rotation = Quaternion.Slerp(a0, a1, w); B.rotation = Quaternion.Slerp(b0, b1, w); C.rotation = Quaternion.Slerp(c0, C.rotation, w); }
        }

        // ── 내 몸 ──
        Vector3 Kd => na.T.TransformDirection(new Vector3(Mathf.Sin((bi + 4) * Mathf.Deg2Rad), 0, Mathf.Cos((bi + 4) * Mathf.Deg2Rad)));      // 열쇠가 보는 쪽. 화면 앞
        Vector3 Napjak => new Vector3(-.030f, .822f, .205f); Vector3 Nn => (Kd * .80f + Vector3.up * .60f).normalized; Vector3 Ns => Vector3.ProjectOnPlane(na.T.TransformDirection(.94f, .22f, .10f), Nn).normalized;
        void Deulim(Vector3 c, Vector3 n, out Vector3 at, out Quaternion r) { var u = Vector3.ProjectOnPlane(na.T.TransformDirection(ux, 1, 0), n).normalized; r = Quaternion.LookRotation(Vector3.Cross(n, u), u); at = c + n * (Nup * Mm) - u * (17 * Mm) + r * new Vector3(0, 0, 2) * Mm; }      // 왼손에 옆으로 눕힌 자리. 열쇠가 앞을 봄
        float Son1 => Mathf.Clamp01(k == K.Gam ? 1 : 0);
        void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; float s = S(jjo), L = q.Dari0; if (jjo > .02f) q.geot = 0; float w = Mathf.Clamp(2.2f * Mathf.Sin((q.Sec + e.seed) * .55f), -1, 1), tm = Mathf.Clamp01((g - .55f) * 2) * nun; var od = Quaternion.AngleAxis(-gak, Vector3.forward) * Vector3.up;      // od는 열쇠 날개가 도는 쪽(화면)
            float ex = e.ex.To(k == K.Gam ? -od.x * .010f * nun : 0, 3, .6f, dt), dy = e.dy.To(k == K.Gam ? od.x * 3 * nun : Mathf.Clamp(e.T.InverseTransformPoint(hs).x * 60 * sw, -14, 10), 3, .7f, dt), dp = e.dp.To(k == K.Gam ? 13 + 5 * tm + od.y * 1.5f * nun : 40, 3, .8f, dt);
            // 서서 감을 때랑 무릎 꿇고 엎드렸을 때를 섞음. 엎드린 채로 옮길 때는 기어감
            float d0 = Mathf.Sin(duck * 6.2832f) * ds; q.Eong(Mathf.Lerp(.020f * w + ex, d0 * .014f, s), Mathf.Lerp(-.014f, -.322f + .006f * Mathf.Abs(d0), s), Mathf.Lerp(-.012f, -.050f, s)); q.Deung(Mathf.Lerp(dp, 76, s), Mathf.Lerp(dy, -15 + dy, s), Mathf.Lerp(-1.5f * w, d0 * 3, s), Mathf.Lerp(.30f, .85f, s), Mathf.Lerp(.65f, .95f, s)); q.Gogae(Mathf.Lerp(12, 26, s), Mathf.Lerp(0, 8, s), Mathf.Lerp(3 + tm * 5, 6 - d0 * 4, s)); Mureup_(q, s, d0);
            Son_(q, dt);
        }
        // 무릎 꿇은 다리. d는 기어갈 때 앞뒤로 가는 만큼
        static void Mureup_(Ttwigi.TamJang q, float s, float d) { for (int i = 0; i < 2; i++) { float sg = Sd(i), o = Mathf.Sin(Mathf.Clamp01(s * 1.4f - i * .4f) * Mathf.PI) * .05f; q.Bal(i, Mathf.Lerp(.035f, .040f, s), Mathf.Lerp(0, .045f, s) + o + .012f * Mathf.Max(0, d * sg) * s, Mathf.Lerp(.02f * sg, -.262f + .035f * d * sg, s), Mathf.Lerp(0, 72, s), Mathf.Lerp(12, 6, s), Mathf.Lerp(.2f, .26f, s)); } }
        void Son_(Ttwigi.TamJang q, float dt)
        {
            var e = na; float bak = q.Bak * .005f; var up = Vector3.up; Vector3 W(float x, float y, float z) => e.T.TransformDirection(x, y, z);
            // 왼손. 손바닥에 병아리를 올려놓음. 내려놓은 뒤에는 무릎에
            float jt = .0011f * Mathf.Sin(Time.time * 61) * Mathf.Clamp01((g - .72f) * 4) * nun; bool jwim = k == K.Gam || k == K.Naeryeo && t < .20f || k == K.Jup && t > .22f;
            if (jwim) g1.Ga(e, 1, "올려놓기", e.T.TransformPoint(Napjak + new Vector3(jt, bak + jt, 0)), Nn, Ns, .34f, .001f, W(-.55f, -.8f, -.25f), .22f, 0, dt); else { var to = na.T.TransformPoint(-.135f, 0, .285f); to.y = flo; if (Far2(jip1, to) > .055f || jjo < .6f && k != K.Jup) { jip1 = to + na.b.Vel * .12f; jipN++; } g1.Ga(e, 1, jjo < .6f ? "짚기" : "짚기" + jipN, jip1, -up, W(.62f, 0, .78f), .02f, 0, W(-.75f, .15f, -.5f), jjo < .6f ? .26f : .15f, .025f, dt); q.Pyeo(1); }
            // 오른손
            if (k == K.Gam) { Jipja(out var at, out var n, out var z); g0.Ga(e, 0, "열쇠", at, n, z, .42f, 0, W(.62f, -.78f, -.10f), .20f, .01f, dt); }
            else if (k == K.Naeryeo && t < .56f || k == K.Jup && t < .62f || seT > 0) { var c = Kkokdae(); g0.Ga(e, 0, "집기", c, -up + W(.10f, 0, -.12f), W(-.30f, -.38f, .85f), .50f, 0, W(.75f, Mathf.Lerp(-.75f, .10f, S(jjo)), Mathf.Lerp(-.45f, -.3f, S(jjo))), k == K.Geot ? .12f : .16f, .03f, dt); }
            else if (sw > .5f) { Byeokson(out var at, out var n, out var z); g0.Ga(e, 0, "막기", at, n, z, .04f, 0, W(.80f, .05f, -.35f), .13f, .02f, dt); q.Pyeo(0); }
            else { var to = na.T.TransformPoint(.225f, 0, .285f); to.y = flo; if (Far2(jip0, to) > .055f || jjo < .6f) { jip0 = to + na.b.Vel * .12f; jipM++; } g0.Ga(e, 0, jjo < .6f ? "짚기" : "짚기" + jipM, jip0, -up, W(-.50f, 0, .86f), .02f, 0, W(.75f, .15f, -.5f), jjo < .6f ? .26f : .15f, .025f, dt); q.Pyeo(0); }
        }
        Vector3 jip0, jip1; int jipN, jipM;      // 엎드려 짚은 손
        // 병아리 머리 위. 위에서 덮어 집음
        Vector3 iat; Quaternion ir = Quaternion.identity; Vector3 Kkokdae() => iat + ir * new Vector3(0, 19, 0) * Mm + Vector3.up * (.030f) + na.T.TransformDirection(.002f, 0, -.012f);
        // 열쇠를 잡은 손. 손끝이 날개를 따라 작은 동그라미를 그림
        Vector3 Nalgae => key.position + root.rotation * Vector3.right * (10.5f * Mm) + key.rotation * Vector3.up * (5.5f * Mm);
        void Jipja(out Vector3 at, out Vector3 n, out Vector3 z)
        {
            na.b.Sonba(1, out _, out _, out _); Deulim(na.T.TransformPoint(Napjak + new Vector3(0, na.b.Bak * .005f, 0)), Nn, out var c, out var r); var P = c + r * (key.localPosition + new Vector3(10.5f * Mm, 0, 0) + Quaternion.AngleAxis(gak, Vector3.right) * Vector3.up * (5.5f * Mm)); var u = Quaternion.AngleAxis(gak, Vector3.right) * Vector3.up;
            z = na.T.TransformDirection(new Vector3(zx, zy + .10f * u.y, zz).normalized); n = na.T.TransformDirection(new Vector3(nx, ny, nz)); n = Vector3.ProjectOnPlane(n, z).normalized; var o = Vector3.Cross(n, z); if (o.y < 0) o = -o; at = P - z * jz - n * jn - o * jo;
        }
        static readonly Vector3 Eokkae = new Vector3(.118f, .264f, .205f);      // 엎드렸을 때 오른쪽 어깨
        // 바닥에 세운 손. 손바닥이 병아리를 보고, 손끝은 팔이 뻗은 쪽으로 내려서 땅에 닿음
        void Byeokson(out Vector3 at, out Vector3 n, out Vector3 z)
        {
            n = na.T.TransformDirection(-Mathf.Sin(ha * Mathf.Deg2Rad), 0, -Mathf.Cos(ha * Mathf.Deg2Rad)); var sh = na.T.TransformPoint(Eokkae); z = Vector3.ProjectOnPlane((hs - sh).normalized, n).normalized; z.y = Mathf.Min(z.y, -.30f); z = Vector3.ProjectOnPlane(z, n).normalized; at = new Vector3(hs.x, flo, hs.z) + Vector3.up * (.004f + .046f * -z.y);
        }
        Vector3 Bw => na.T.TransformDirection(Mathf.Cos(ha * Mathf.Deg2Rad), 0, -Mathf.Sin(ha * Mathf.Deg2Rad)); float Bh => Mathf.Lerp(.034f, .052f, Mathf.Clamp01(ha / 90));      // 막은 손이 뻗은 쪽이랑 반쪽 너비

        // ── 한 장 ──
        public override void Haru()
        {
            t += dt; bool geol = j.geot.sqrMagnitude > .04f; mikk -= dt; swT += dt; muT -= dt; if (geol && k != K.Naeryeo && k != K.Jup) { j.KamKkeut(); Jjok(); wT = .35f; } else wT -= dt;
            switch (k) { case K.Gam: Gamgi(geol); break; case K.Naeryeo: Noki(); break; case K.Geot: Geotgi(geol); break; default: Jupgi(); break; }
            Kam(); Sori(); Aedeul(); na.bora = k == K.Gam ? key.position : root.position + Vector3.up * .03f; j.last = $"태엽 {gamN}번 감음, {geotN}번 걸음, 넘어짐 {nemN}, 막음 {makN}"; haem |= geotN > 0 && k == K.Geot && t > 1;
#if MAKCHA_TEST
            if (jae && Time.frameCount % 12 == 0 && na.b.Sec > .3f) Debug.Log($"[태엽] {Dan} g {g:0.00} 모자람 {na.m.t.lack[0]:0.000} {na.m.t.lack[1]:0.000} 머리 {na.f.HeadBone.position.y - na.P.y:0.00} 앞 {na.T.InverseTransformPoint(na.f.HeadBone.position).z:0.00} 병아리 {na.T.InverseTransformPoint(p):0.000} 손 {na.T.InverseTransformPoint(hs):0.000} jjo {jjo:0.00} sw {sw:0.0}");
#endif
        }
        void Gamgi(bool geol)
        {
            j.Geotda(1.4f, bi); jjo = Mathf.MoveTowards(jjo, 0, dt / .40f); float a = t < .25f ? 0 : dol.Step(j.gan, dt); bool nu = Sonnol.Jwi && !j.robot; if (nu) nureum += dt;
            // 가만있으면 제가 살살 감아 봄. 손을 대면 바로 넘겨줌
            if (j.gan.sqrMagnitude > 1e-7f) { jada = false; seon = 0; } else seon += dt; if (seon > honja && g < .05f) jada = true; if (jada) { a = -dt * 300 * (.6f + .4f * Mathf.Sin(t * 6)); if (g > .34f) { jada = false; seon = 1; gamT = .8f; } }
            // 아래로 쭉 내리면 내려놓기
            float m = j.gan.magnitude; if (m > 0) { araeR += Mathf.Abs(a); if (araeR > 34 || j.gan.y > 0) { arae = 0; araeR = 0; } else if (-j.gan.y > Mathf.Abs(j.gan.x)) arae += m; }
            if (mikk > 0) { gak += dt * 1500 * gb * Mathf.Clamp01(mikk * 3); g = Mathf.MoveTowards(g, .45f, dt * 1.1f); nun = 0; ph += dt * 40; huj = 1; return; } huj = Mathf.MoveTowards(huj, 0, dt * 5);
            float ab = Mathf.Abs(a); if (ab > .01f) { float gin = g < 1 ? Mathf.Lerp(1, .52f, g * g) : 0, da = -a * gin; gak += da; g = Mathf.Min(1, g + Mathf.Abs(da) / Baq); gb = a > 0 ? 1 : -1; if (g >= 1) { if (!gamda) { gamda = true; So_(Tok_, .8f, .6f); na.Pyo("him", 9); } gwa += ab; if (gwa > 420) Mikkeul(); } } nun = Mathf.MoveTowards(nun, ab > .3f ? 1 : 0, dt * (ab > .3f ? 9 : 3)); if (ab > .3f) gamT = 0; else gamT += dt;
            int kn = Mathf.FloorToInt(gak / 26); if (kn != kan) { kan = kn; So_(Tok_, .20f + .22f * g, Mathf.Lerp(.86f, 1.28f, g) * R(.97f, 1.03f)); } if (g > .62f && nun > .5f) na.Pyo("him", .3f); if (g > .8f && muT < 0) { muT = 9; j.Hae(j.Malae(), 0, "병아리꽉"); }
            if (geol || g < .07f) { nur = nu; return; } bool tte = nur && !nu && nureum > .2f; nur = nu; if (tte || arae > .16f || gamT > (nu ? 9 : 1.0f)) Noa();
        }
        int gb = 1;
        void Mikkeul() { mikk = .55f; gwa = 0; gamda = false; na.Pyo("eo", .9f); na.b.Kkuk(1.2f); So_(Tok_, .9f, .75f); j.Hae(j.Malae(), 1, "병아리미끌"); foreach (var e in ae) if (!e.na) { e.Eol(3); e.b.Kkuk(.7f); } }
        void Noa()
        {
            gamN++; arae = araeR = nureum = 0; nur = false; gwa = 0; gamda = false; seon = 0; flo = Badak(na.P + Vector3.up * .4f, na.P.y); p = na.P - F0 * Dz - R0 * Dx; p.y = Badak(p + Vector3.up * .4f, flo); if (Mathf.Abs(p.y - flo) > .3f) p.y = flo; flo = p.y; hd = Mathf.Atan2(-F0.x, -F0.z) * Mathf.Rad2Deg + (geotN == 0 || R(0, 1) < .6f ? 1 : -1) * R(48f, 78f); hwim = R(4f, 13f) * (R(0, 1) < .5f ? -1 : 1); nem = false; ki = Quaternion.identity; makT = makW = 0; tteo = vy = 0; hs = p + R0 * -.10f + F0 * .02f; sw = 0; swT = 9; busy = true; gamT = 0; nemA = geotN == 0 || R(0, 1) < .38f ? R(.35f, .60f) * g : -1; rg = na.P; kf.Put(p); na.Pyo(null); K_(K.Naeryeo); foreach (var e in ae) if (!e.na) { e.Eol(0); e.v = 1.7f; e.gada = Jari(e); } j.Snd("rustle", na.P, .12f, 1.4f);
        }
        float nemA = -1; float U => k == K.Naeryeo ? S((t - .10f) / .40f) : k == K.Jup ? 1 - S((t - .16f) / .40f) : 1;      // 땅에 가까운 만큼
        void Noki()
        {
            na.b.gal = Vector3.zero; na.b.bo = Mathf.Atan2(-F0.x, -F0.z) * Mathf.Rad2Deg; jjo = Mathf.MoveTowards(jjo, 1, dt / .46f); Dora(1, true); if (t > .60f && busy) { busy = false; So_(Bak_, .5f, .8f); } if (t > .70f) { geotN++; K_(K.Geot); foreach (var e in ae) if (!e.na) e.gada = Jari(e); if (geotN == 1) j.Hae(j.Malae(), 0, "병아리첫걸음"); }
        }
        // 태엽이 풀리는 만큼 발이 구름. su는 세기, heot은 발이 땅에 안 닿음
        void Dora(float su, bool heot = false)
        {
            float f = g <= 0 ? 0 : g > .12f ? .62f + .38f * g : Mathf.Lerp(.10f, .665f, g / .12f); v = f * su; if (g > 0) { g -= dt / Gage * (.45f + .55f * f) * (heot ? .9f : 1); gak += gb * dt * v * 62; if (g <= 0) { g = 0; v = 0; So_(Tok_, .55f, .7f); Meomchum_(); } } huj = Mathf.MoveTowards(huj, g > 0 ? 1 : 0, dt * 9); float o = ph; ph += dt * v * 34 * (heot ? 1.25f : 1 + .25f * makW); if (g > 0 && Mathf.Floor(o / Mathf.PI) != Mathf.Floor(ph / Mathf.PI) && !heot && !nem) So_(Bak_, .10f + .05f * makW, R(.95f, 1.15f));
        }
        void Meomchum_() { seon = 0; if (nem) return; j.Hae(j.Malae(), 0, "병아리멈춤"); }

        void Geotgi(bool geol)
        {
            // 병아리한테 붙어 있기. 쪼그린 채로 오리걸음, 멀면 일어나서 걸어감
            var ga = p + F0 * Dz + R0 * Dx; ga.y = na.P.y; var d = ga - na.P; float l = d.magnitude; bool gakka = l < .24f; if (geol) { j.Geotda(1.4f, 12); jjo = Mathf.MoveTowards(jjo, 0, dt / .3f); }
            else { bool an = wT < 0 && gakka; jjo = Mathf.MoveTowards(jjo, an ? 1 : 0, dt / .38f); var to = l > (ds > .2f ? .008f : .030f) ? d / l * Mathf.Min(l * 3.2f, jjo > .1f ? .27f : 1.25f) : Vector3.zero; na.b.gal = wT > 0 ? Vector3.zero : to; na.b.bo = Mathf.Atan2(-F0.x, -F0.z) * Mathf.Rad2Deg; float sp = na.b.Vel.magnitude; ds = Mathf.MoveTowards(ds, jjo > .5f && to.sqrMagnitude > .0004f ? 1 : 0, dt * 6); if (jjo > .5f && ds > 0) duck += dt * Mathf.Clamp(sp * 9, 1.1f, 2.6f); }
            if (jjo < .5f) sw = 0;
            Sonmak(); if (seT > 0) { Sewo(); return; } if (tteo > .002f || vy != 0) { vy -= 9.8f * dt; tteo += vy * dt; if (tteo <= 0) { bool se = vy < -.55f; tteo = 0; vy = 0; So_(Bak_, .6f, .7f); if (se && !nem) Nemeo(Ap); } }
            if (nem) { nt += dt; Dora(1.15f, true); hd += dt * huj * v * 46 * Mathf.Sign(hwim); if (g > 0 && (nt > 2.6f && swT > 1.5f || nt > .55f && sw > .5f && Far2(hs, p) < .062f) && jjo > .9f) { seT = .001f; makN += 0; } if (nt > .9f && g <= 0 || nt > 7) seon += dt; }
            else
            {
                Dora(1); int n = Mathf.Max(1, Mathf.CeilToInt(dt * 60)); float h = dt / n; bool dat = false; for (int i = 0; i < n; i++) dat |= Naagi(h); makW = Mathf.MoveTowards(makW, dat ? 1 : 0, dt * (dat ? 8 : 4)); if (dat && v > .3f) { makT += dt; if (makT > .12f && makT - dt <= .12f) { makN++; j.Hae(j.Malae(), 0, "병아리막음"); } if (makT > 2.4f && R(0, 1) < dt * 1.2f) Nemeo(-Ap); } else makT = Mathf.Max(0, makT - dt * .5f); if (nemA > 0 && g > 0 && g < nemA && makW <= 0) { nemA = -1; Nemeo(R(0, 1) < .6f ? -Ap : Quaternion.Euler(0, hd, 0) * Vector3.right); } if (g <= 0) seon += dt;
            }
            if (g <= 0 && seon > .95f && jjo > .95f && l < .06f && wT < 0 && na.b.Vel.magnitude < .08f) { K_(K.Jup); seon = 0; sw = 0; }
        }
        static float Far2(Vector3 a, Vector3 b) { a -= b; a.y = 0; return a.magnitude; }
        // 조금씩 나아감. 벽, 울타리, 손에 닿았나 봄
        bool Naagi(float h)
        {
            hd += (hwim + 16 * Mathf.Sin(t * 1.3f + gamN)) * h * v; p += Ap * (Bbar * v * h * (1 - .75f * makW)); bool dat = false; if (sw > .5f && g0.Da) dat |= Mak(hs, Bw, Bh, hv, h); if (jjo > .9f) dat |= Mak(jip1, R0, .018f, Vector3.zero, h); foreach (var c in chin) if (c.Value.mak > .75f) dat |= Mak(c.Value.ms, c.Value.mw, .045f, Vector3.zero, h);
            var a = p + Vector3.up * .025f; if (Physics.Raycast(a, Ap, out var o, .034f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) { var n = o.normal; n.y = 0; if (n.sqrMagnitude > .1f) { Dol(n.normalized, h, 0); p += n.normalized * (.034f - o.distance); dat = true; } }
            var q = j.Teulan(p); if (Far2(q, p) > .0001f) { var n = q - p; n.y = 0; p.x = q.x; p.z = q.z; Dol(n.normalized, h, 0); dat = true; } float y = Badak(p + Vector3.up * .12f, p.y); if (Mathf.Abs(y - p.y) < .012f) p.y = Mathf.Lerp(p.y, y, .3f); else if (y > p.y) { Dol(-Ap, h, 0); p -= Ap * .004f; } else if (tteo <= 0) { tteo = p.y - y; p.y = y; vy = -.01f; } flo = p.y; return dat;
        }
        // 닿은 데를 따라 미끄러지며 방향이 틀어짐. 정면이면 제자리에서 버둥거리다 천천히 돎
        void Dol(Vector3 n, float h, float side) { var f = Ap; float b = -Vector3.Dot(f, n); if (b < -.15f) return; var tan = f + n * b; float m = tan.magnitude; if (m < .16f) { var r = Vector3.Cross(Vector3.up, n); float s = Mathf.Abs(side) > .004f ? Mathf.Sign(side) : Mathf.Sign(hwim); hd += h * 26 * s * (Vector3.Dot(r, Vector3.Cross(Vector3.up, n)) > 0 ? 1 : -1); return; } float an = Vector3.SignedAngle(f, tan / m, Vector3.up); hd += Mathf.Clamp(an, -1, 1) * Mathf.Min(Mathf.Abs(an), 175 * m * h); }
        bool Mak(Vector3 c, Vector3 w, float half, Vector3 hv, float h)
        {
            var d = p - c; d.y = 0; float x = Vector3.Dot(d, w), u = Mathf.Clamp(x, -half, half); var q = d - w * u; q.y = 0; float l = q.magnitude; const float Rr = .021f + .013f; if (l >= Rr) return false; var n = l > .0006f ? q / l : -Ap; float vn = Vector3.Dot(hv, n); if (vn > .85f && nt <= 0) { p += n * .02f; Nemeo(n); return true; } p += n * Mathf.Min(Rr - l, .9f * h + .0015f); var r = Vector3.Cross(Vector3.up, n); Dol(n, h, Vector3.Dot(w, r) * x); return true;
        }
        // 넘어짐. dir은 머리가 가는 쪽
        void Nemeo(Vector3 dir)
        {
            nem = true; nt = 0; nemN++; makT = 0; seon = 0; var a = Quaternion.Inverse(Quaternion.Euler(0, hd + 180, 0)) * dir; q0 = ki; q1 = Mathf.Abs(a.z) >= Mathf.Abs(a.x) ? a.z > 0 ? Quaternion.Euler(98, 0, 0) : Quaternion.Euler(-78, 0, 0) : a.x > 0 ? Quaternion.Euler(20, 0, -64) : Quaternion.Euler(24, 0, 92); So_(Bak_, .8f, .75f); na.Eol(2); na.Pyo(null); if (T > malT) { malT = T + 11; j.Hae(j.Malae(), 1, "병아리넘어짐"); } foreach (var e in ae) if (!e.na) { e.Eol(2); e.b.Kkuk(.5f); }
        }
        // 세우기. 덮어 잡아서 살짝 들었다가 바로 놓음
        void Sewo()
        {
            float o = seT; seT += dt; na.b.gal = Vector3.zero; Dora(1, true); if (seT > .16f) { float u = S((seT - .16f) / .24f); ki = Quaternion.Slerp(q1, Quaternion.identity, u); tteo = .030f * Mathf.Sin(u * Mathf.PI); } if (seT > .48f) { seT = 0; nem = false; nt = 0; tteo = 0; vy = 0; ki = Quaternion.identity; So_(Bak_, .5f, .85f); hs = p + R0 * -.085f + F0 * .015f; if (swT > 1) sw = 0; na.Eol(0); foreach (var e in ae) if (!e.na) e.Eol(0); } else if (seT > .3f && o <= .3f) swT = Mathf.Min(swT, 2);
        }
        // 마우스가 바닥 짚은 손. 화면에서 간 만큼 감
        void Sonmak()
        {
            np = Sonnol.Nopi(Mathf.Max(.3f, Vector3.Dot(p - j.Lens.transform.position, j.Lens.transform.forward)), j.Lens.fieldOfView); bool um = j.gan.magnitude > .0015f; if (um && jjo > .85f && seT <= 0) { if (sw < .5f && swT > .3f) { hs = p + R0 * -.095f - F0 * .005f; ha = 60; } swT = 0; sw = 1; } if (swT > 2.6f && makW < .1f) sw = 0; if (sw < .5f || seT > 0) { hv = Vector3.zero; return; }
            var o = hs; var mv = (R0 * j.gan.x + F0 * (j.gan.y * 1.35f)) * np; var l = na.T.InverseTransformPoint(hs + mv); { var c = new Vector3(Eokkae.x, 0, Eokkae.z); l.y = 0; l.z = Mathf.Max(l.z, .20f); l = c + Vector3.ClampMagnitude(l - c, .235f); } var to = na.T.TransformPoint(l); to.y = flo; int n = Mathf.Clamp(Mathf.CeilToInt((to - o).magnitude / .010f), 1, 14); hv = Vector3.Lerp(hv, (to - o) / dt, Ex(35, dt));
            if (g0.Da && !nem && nt <= 0) for (int i = 1; i <= n && !nem; i++) { hs = Vector3.Lerp(o, to, i / (float)n); if (i < n) Mak(hs, Bw, Bh, hv, dt / n); } hs = to;
            // 손바닥이 병아리를 보게. 안 되는 쪽이면 손등으로
            var dc = na.T.InverseTransformDirection(p - hs); dc.y = 0; if (dc.sqrMagnitude > .0002f) { float a = Mathf.Atan2(-dc.x, -dc.z) * Mathf.Rad2Deg; if (a > 135) a -= 180; if (a < -45) a += 180; if (a > 135) a = ha; ha = Mathf.MoveTowards(ha, Mathf.Clamp(a, -20, 98), dt * 420); }
        }
        void Jupgi()
        {
            na.b.gal = Vector3.zero; jjo = Mathf.MoveTowards(jjo, t > .16f ? 0 : 1, dt / .42f); v = 0; huj = Mathf.MoveTowards(huj, 0, dt * 6); if (t > .12f && t - dt <= .12f) So_(Bak_, .35f, 1.2f); if (t > .16f) ki = Quaternion.Slerp(ki, Quaternion.identity, Ex(12, dt)); if (t > .66f) { nem = false; nt = 0; ki = Quaternion.identity; na.Eol(0); foreach (var e in ae) if (!e.na) { e.Eol(0); e.gada = Jari(e); } K_(K.Gam); dol = new Dolligi(.05f); gamT = 0; seon = 1.5f; na.b.bo = null; }
        }

        // ── 소리 ──
        void Sori() { float a = mikk > 0 ? .55f : k == K.Gam ? 0 : g > 0 ? Mathf.Lerp(.10f, .26f, v) * (nem ? 1.25f : 1) : 0; gi_.volume = Mathf.Lerp(gi_.volume, a, Ex(18, dt)); gi_.pitch = mikk > 0 ? 1.9f : Mathf.Lerp(.45f, 1.08f, v) + .08f * makW; if (gi_.volume > .004f) { if (!gi_.isPlaying) gi_.Play(); } else if (gi_.isPlaying) gi_.Stop(); }

        // ── 카메라 ── 감을 때는 손이랑 얼굴, 걸을 때는 바닥에 붙어서 병아리랑 내 얼굴
        void Kam()
        {
            if (wT > 0 && k is K.Gam or K.Geot && (wT > 0 || jjo < .1f && Far2(p, na.P) > .6f && k == K.Geot)) return;
            if (k == K.Gam || k == K.Jup && t > .3f) { var c = na.P + Vector3.up * .893f - F0 * .14f + R0 * .045f; var o = j.Teulan(c - F0 * .74f); o.y = c.y + .05f; kf.Put(p); j.Kamera(o, c, 24.5f, 1.3f); }
            else { var c = kf.To(p, 1.1f, 1, dt) + R0 * .035f; var o = j.Teulan(c - F0 * .50f); o.y = flo + .200f; var l = c; l.y = flo + .216f; if (k == K.Naeryeo && t < .12f) return; j.Kamera(o, l, 61, k == K.Naeryeo ? 1.35f : 1.25f); }
        }

        // ── 애들 ── 앞에 둘은 옆에 쪼그려 앉고 뒤에 둘은 무릎 짚고 들여다봄. 병아리가 제 쪽으로 오면 손으로 막아 돌려보냄
        class Chin { public float jj, mak, t, gi, du; public readonly Vector3[] jp = new Vector3[2]; public readonly int[] jn = new int[2]; public Vector3 ms, mw; public Gil a = new Gil(), b = new Gil(); public int son; public bool hy; } readonly Dictionary<Ae, Chin> chin = new Dictionary<Ae, Chin>(); static readonly Vector2[] ja = { new Vector2(-.74f, .04f), new Vector2(.84f, .02f), new Vector2(.56f, .74f), new Vector2(-.36f, .68f) }, ja0 = { new Vector2(-.50f, .16f), new Vector2(.50f, .16f), new Vector2(.32f, .52f), new Vector2(-.34f, .52f) }; bool Yeop(Ae e) => e.Beon < 2;
        Vector3 Jari(Ae e) { var a = k == K.Gam ? ja0[e.Beon] : ja[e.Beon] - new Vector2(Dx, Dz); return j.Teulan(rg + R0 * a.x + F0 * a.y); }
        void Aedeul()
        {
            if (chin.Count == 0) return; if (Far2(rg, na.P) > (k == K.Geot ? .12f : .5f) && na.b.Vel.magnitude < .5f) { rg = na.P; foreach (var c in chin) if (c.Key.Far(Jari(c.Key)) > .10f) { c.Key.v = c.Value.jj > .5f ? .26f : 1.5f; c.Key.meot = .05f; c.Key.gada = Jari(c.Key); } }
            foreach (var (e, c) in chin)
            {
                e.bora = k == K.Gam ? key.position : root.position + Vector3.up * .03f; if (e.gada == null) e.Yaw(k == K.Gam ? na.P - F0 * .3f : p); bool an = (k == K.Naeryeo || k == K.Geot) && (e.gada == null || e.v < .3f) && jjo > .3f && t > .15f; c.jj = Mathf.MoveTowards(c.jj, an ? 1 : 0, dt / .42f); if (k == K.Gam) e.Bikyeo(.5f);
                // 막기
                float sx = e.Beon == 0 ? -1 : 1; bool on = Yeop(e) && (sw < .5f || Far2(hs, p) > .10f) && k == K.Geot && !nem && g > 0 && c.jj > .95f && Vector3.Dot(p - e.P, R0) * sx > -.46f && Vector3.Dot(Ap, R0) * sx > -.35f; if (on && c.mak <= 0) { c.ms = p + Ap * .075f + R0 * (sx * .02f); c.ms.y = flo; c.mw = Vector3.Cross(Vector3.up, Vector3.Slerp(Ap, R0 * sx, .4f)).normalized; c.son = e.T.InverseTransformPoint(c.ms).x > 0 ? 0 : 1; } if (e.Far(c.ms) > .46f) on = false; c.mak = Mathf.MoveTowards(c.mak, on ? 1 : 0, dt / (on ? .16f : .3f));
            }
        }
        void ChinMom(Ae e, Chin c, Ttwigi.TamJang q, float dt)
        {
            // 옆에 둘은 같이 엎드리고, 뒤에 둘은 쪼그려 앉음. 서 있을 때는 무릎 짚고 들여다봄
            bool yp = Yeop(e); float x = q.Sec + e.seed, s = S(c.jj), w = Mathf.Sin(x * 1.1f), hy = e.ez.To(Hyung(e) ? 1 : 0, 2.6f, .8f, dt), wd = Mathf.Sin(ph * .30f); if (c.jj > .02f) q.geot = 0; float gub = e.dp.To(yp ? 20 : 30, 2, .8f, dt), sp = e.b.Vel.magnitude; c.gi = Mathf.MoveTowards(c.gi, s > .5f && sp > .04f ? 1 : 0, dt * 5); c.du += dt * 1.5f; float d0 = Mathf.Sin(c.du * 6.2832f) * c.gi;
            if (yp) { q.Eong(Mathf.Lerp(.012f * w, d0 * .014f, s), Mathf.Lerp(-.038f, -.322f, s), -.05f); q.Deung(Mathf.Lerp(gub + w, 70 + w, s), 0, d0 * 3 * s, Mathf.Lerp(.35f, .85f, s), Mathf.Lerp(.75f, .95f, s)); q.Gogae(Mathf.Lerp(-4, 14, s), 0, 4 * Mathf.Sin(x * .8f)); Mureup_(q, s, d0); }
            else { q.Eong(Mathf.Lerp(.012f * w, -.045f * wd * hy, s), Mathf.Lerp(-.038f, -.340f + .012f * Mathf.Abs(wd) * hy, s), Mathf.Lerp(-.05f, -.085f, s)); q.Deung(Mathf.Lerp(gub + w, 34 + w - 14 * hy, s), 7 * wd * hy, -10 * wd * hy, Mathf.Lerp(.35f, .30f, s), Mathf.Lerp(.75f, .75f, s)); q.Gogae(Mathf.Lerp(-4, 4, s), 0, 4 * Mathf.Sin(x * .8f) + 6 * wd * hy); for (int i = 0; i < 2; i++) { float li = Mathf.Max(0, wd * Sd(i)) * hy; q.Bal(i, Mathf.Lerp(.045f, .050f, s), .055f * li + .02f * s, .02f * Sd(i), 14 * s, Mathf.Lerp(12, 22 + 12 * hy, s), Mathf.Lerp(.25f, .55f, s)); } }
            for (int i = 0; i < 2; i++)
            {
                float sg = Sd(i); Vector3 W(float a, float b, float d) => e.T.TransformDirection(a * sg, b, d); var gl = i == 0 ? c.a : c.b; if (c.mak > 0 && c.son == i) { var n = Vector3.Cross(Vector3.up, c.mw); if (Vector3.Dot(n, p - c.ms) < 0) n = -n; var pal = Vector3.Dot(n, e.T.TransformDirection(-sg, 0, -.6f)) > 0 ? n : -n; var z = Vector3.ProjectOnPlane((c.ms - e.T.TransformPoint(Eokkae.x * sg, Eokkae.y, Eokkae.z)).normalized, pal).normalized; gl.Ga(e, i, "막기", c.ms + Vector3.up * (.004f + .046f * Mathf.Max(.2f, -z.y)), pal, z, .04f, 0, W(.8f, .05f, -.35f), .15f, .02f, dt); q.Pyeo(i); }
                else if (hy > .3f) gl.Ga(e, i, "날개", e.T.TransformPoint(.225f * sg, .330f + .022f * wd * sg, .02f), W(.10f, -1, 0), W(.86f, .05f, .30f), 0, 0, W(.7f, -.1f, -.6f), .3f, 0, dt);
                else if (yp && s > .35f) { var to = e.T.TransformPoint(.140f * sg, 0, .275f); to.y = e.P.y; if (Far2(c.jp[i], to) > .06f || s < .6f) { c.jp[i] = to + e.b.Vel * .12f; c.jn[i]++; } gl.Ga(e, i, s < .6f ? "짚기" : "짚기" + c.jn[i], c.jp[i], Vector3.down, W(-.28f, 0, .95f), .02f, 0, W(.75f, .15f, -.5f), .2f, .025f, dt); q.Pyeo(i); }
                else if (e.Beon == 2 && s > .5f) { var h = q.Turn(Jase.Head); gl.Ga(e, i, "턱", q.Spot(Jase.Head, new Vector3(sg * .060f, -.012f, .080f)), h * new Vector3(-sg * .55f, .62f, -.55f), h * new Vector3(sg * .35f, .85f, .1f), .12f, .002f, W(.35f, -.8f, .3f), .3f, 0, dt); }
                else gl.Ga(e, i, "무릎", q.Mureup(i) + W(-.004f, Mathf.Lerp(.055f, .018f, s), Mathf.Lerp(.030f, .012f, s)), W(-.12f, -.72f, -.60f), W(-.40f, -.35f, .80f), .15f, .004f, W(.85f, .05f, -.30f), .3f, 0, dt);
            }
        }
        // 동수는 병아리 걸음을 따라 함
        bool Hyung(Ae e) { bool on = e.Beon == 3 && k == K.Geot && !nem && g > .12f && t > 2.0f && e.gada == null; if (on && chin.TryGetValue(e, out var c) && !c.hy) { c.hy = true; foreach (var o in ae) if (!o.na) o.Eol(2); } if (!on && chin.TryGetValue(e, out c)) c.hy = false; return on; }

        // ── 병아리 놓기 ── 손에 있을 땐 손바닥에, 땅에서는 제일 낮은 점이 땅에 닿게
        public override void Late()
        {
            float am = huj * (nem || k != K.Geot || seT > 0 ? .5f : 1), sn = Mathf.Sin(ph), cs = Mathf.Cos(ph); for (int i = 0; i < 2; i++) { float o = Sd(i) * sn, f = nem || k != K.Geot || seT > 0 ? 30 * o : o > 0 ? 24 * o : 5 * o; bal[i].localRotation = Quaternion.Euler(f * huj, 0, 0); } key.localRotation = Quaternion.Euler(gak, 0, 0);
            if (nem && seT <= 0) { float u = Mathf.Clamp01(nt / .26f), e = u * u; if (nt > .26f) e = 1 - .10f * Mathf.Exp(-(nt - .26f) * 16) * Mathf.Abs(Mathf.Sin((nt - .26f) * 24)); ki = Quaternion.Slerp(q0, q1, e) * Quaternion.Euler(0, 5 * sn * huj * u, 4 * cs * huj * u); }
            var hq = Quaternion.Euler(0, hd + 180, 0); Quaternion r; Vector3 at; { float mk = 1 + .5f * makW; var su = nem || seT > 0 ? Quaternion.identity : Quaternion.Euler(2.5f * Mathf.Sin(ph * 2) * am - 3 * makW * huj, 6 * cs * am, 7.5f * sn * am * mk); r = hq * ki * su; } float low = 9; foreach (var q in kkok) low = Mathf.Min(low, (r * q).y); for (int i = 0; i < 8; i++) low = Mathf.Min(low, (r * (bal[i / 4].localPosition + bal[i / 4].localRotation * balK[i])).y); at = new Vector3(p.x, p.y - low + Mathf.Max(0, tteo), p.z); if (makW > .1f) at += hq * new Vector3(.0012f * Mathf.Sin(ph * 1.7f), 0, .0015f * sn) * makW;
            if (k != K.Geot) { na.b.Sonba(1, out var c, out _, out var n); Deulim(c, n, out var a1, out var r1); if (mikk > 0) { a1 += Random.insideUnitSphere * .0012f; r1 *= Quaternion.Euler(0, 9 * sn, 7 * cs); } float u = k == K.Gam ? 0 : U; at = Vector3.Lerp(a1, at, u) + Vector3.up * (.02f * Mathf.Sin(u * Mathf.PI)); r = Quaternion.Slerp(r1, r, u); }
            iat = at; ir = r; if (k == K.Naeryeo && t < .60f || k == K.Jup) { na.b.Sonba(0, out var hc, out _, out _); var ka = Kkokdae(); float w = k == K.Naeryeo ? S((t - .14f) / .05f) * (1 - S((t - .52f) / .08f)) : S((t - .10f) / .06f) * (1 - S((t - .50f) / .12f)); at += (hc - ka) * w; }
            root.SetPositionAndRotation(at, r);
            if (k == K.Gam && g0.Da && mikk <= 0) jip = Mathf.MoveTowards(jip, 1, dt * 9); else jip = Mathf.MoveTowards(jip, 0, dt * 12); if (jip > 0) { na.b.Sonba(0, out _, out _, out var n0); var P = Nalgae; Jipge(P - n0 * .0045f, P + n0 * .0045f, jip); }
        }
        float jip;

        // 시험 손. 빙글빙글 감다가 멈춤. 걷는 동안에는 앞을 막았다 비켰다, 넘어지면 손을 갖다 댐
        float ma, mg = -1, mt, mc; Vector3 mto; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            if (gd > 0 && T > gd && T < gd + 2) { go = new Vector2(.4f, 1); return; }
            if (k == K.Gam) { if (mg < 0) mg = R(.30f, .55f) + .45f * skill * R(.7f, 1); if (g < mg && t > .3f) { ma -= dt * 6.2832f * Mathf.Lerp(1.1f, 2.2f, skill); float rr = .055f, sq = 1 - .45f * (1 - skill); mv = new Vector2(-Mathf.Sin(ma) * rr, Mathf.Cos(ma) * rr * sq) * (dt * 6.2832f * Mathf.Lerp(1.1f, 2.2f, skill)) * -1; } return; }
            mg = -1; if (k != K.Geot || jjo < .9f || g <= 0) { mt = 0; return; } mt += dt; if (nem && nt < .8f) return; float c = Mathf.Repeat(mt, 5.5f); if (!nem && (c < 1.2f || c > 3.6f && skill < .5f)) return; if (mc < 1.2f || c < mc) mto = p + Ap * .058f; mc = c; var to = nem ? p : c < 3.4f ? mto : p - R0 * .11f; var d = to - (sw > .5f ? hs : p - R0 * .095f); d.y = 0; d = Vector3.ClampMagnitude(d * Mathf.Min(1, dt * 7), .5f * dt); mv = new Vector2(Vector3.Dot(d, R0), Vector3.Dot(d, F0) / 1.35f) / np; if (mv.magnitude < .0016f && sw < .5f) mv = new Vector2(.002f, 0);
        }
    }
}
