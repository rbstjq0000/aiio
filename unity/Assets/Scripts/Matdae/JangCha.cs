using System.Collections.Generic;
using UnityEngine;

// 뒤로차. 쪼그려 앉아 바닥에 누르고 뒤로 끌면 드드득 감기고, 떼면 쌩. 끈 쪽 반대로 나감
// 앞에 과자 상자 접은 점프대가 하나 있고, 애들이 있으면 맞은편에 제 차를 들고 앉아서 정면으로 박음. 멀리 간 차는 딴 애가 도로 굴려 줌
public partial class Jangnan
{
    public class NolCha : Nol
    {
        // ── 차 한 대 ── st 0 손, 1 굴러감, 2 떠 있거나 뒹굶, 3 섬. p는 바퀴 밑 한가운데
        class Ca
        {
            public Transform g; public readonly Transform[] w = new Transform[4]; public Ae ju; public int st; public Vector3 p, v, av, u; public Quaternion r = Quaternion.identity; public float eng, s, yaw, dol, ws, gy, jam, ttu, na_, mak, nol, bi; public bool jeom, sso, garang; public AudioSource so; public Vector3 F => Quaternion.Euler(0, yaw, 0) * Vector3.forward; public bool Meom => st == 3; public bool Dwi => st == 3 && (r * Vector3.up).y < .7f;
        }
        const float S_ = ChaKi, Rw = .0065f * S_, Hx = .0104f, Hy = .0088f, Hz = .0192f, Hc = .0092f, Wb = .0145f * S_, Gil_ = .145f, Kkeut_ = .172f, A0 = 11.5f, Dt = .85f; static readonly Vector3 Inv = new Vector3(3 / (Hy * Hy + Hz * Hz), 3 / (Hx * Hx + Hz * Hz), 3 / (Hx * Hx + Hy * Hy));

        // ── 쪼그려 앉아 차를 쥔 애 ──
        class Jip
        {
            public Ae e; public Ca c; public bool jwi, bat; public Vector3 h, A, N, off, son = Vector3.down; public float lift = 1, gam, yaw, nae = 9, over, ta, tt, gar, sal, pw; public int tk, sg; public Transform i1, i2, th, f2; public Vector3 li, lt, lf, aL = Vector3.up; public Transform hd, i0, f1; public Quaternion q1, q2, q3, q4, q5; public float cu = -1; public Chul dp, dy, hz, gg; public bool cha;
        }
        enum K { Jap, Anj, Dal, Ga, Do, Geot } K k; float t; Ca nae_; Jip me; readonly List<Ca> cha = new List<Ca>(); readonly Dictionary<Ae, Sok> sok = new Dictionary<Ae, Sok>(); readonly Dictionary<Ae, Vector3[]> bal = new Dictionary<Ae, Vector3[]>();
        // dan은 애들이 하는 짓. 0 구경, 1 맞은편으로 감, 2 맞은편에서 기다림, 3 쐈음, 4 제 차 주우러, 5 내 차 주우러, 6 굴려 줄 참
        class Sok { public int dan; public float t, sse; public Jip m; public Ca c; public Vector3 jari; public int pan; public bool nol; public Vector3 C, X; public float hY; }
        Vector3 C0, F_, R_; float ya, yK; Transform dae; Mesh daeM; Material daeMat; Vector3 dp0, dpT; float daeT = 9, daeY, floor, seon, geoT; Vector3 dF, dR; bool isDae, daeSon; const float Dl = .125f, Dw = .046f, Dh = .033f;
        int su, jeomp, bak, dwi, garN; float meolli; bool dolju; float idle, bol, stopT; Ae mat; bool botOn, botJwi; readonly List<(float t, System.Action go)> itda = new List<(float, System.Action)>(); static readonly RaycastHit[] hit = new RaycastHit[12];
        public override string Dan => k switch { K.Anj => me.jwi ? "차감기" : "차들고", K.Dal => nae_.st == 2 ? "차떴다" : "차달림", K.Ga => "차주우러", K.Do => "차들고옴", K.Jap => "차집기", _ => "차걷기" }; public override bool Swim => k != K.Dal && !me.jwi || nae_.Meom;
        static AudioClip Kkarak => Sfx.New("뒤로차 톱니", .035f, (t, r) => Nz(r) * .55f * Mathf.Exp(-t * 520) + Mathf.Sin(6.2832f * 2650 * t) * .34f * Mathf.Exp(-t * 300) + Mathf.Sin(6.2832f * 1180 * t) * .30f * Mathf.Exp(-t * 190));
        static AudioClip Ttak => Sfx.New("뒤로차 헛돎", .06f, (t, r) => Nz(r) * .50f * Mathf.Exp(-t * 330) + Mathf.Sin(6.2832f * 1490 * t) * .42f * Mathf.Exp(-t * 130) + Mathf.Sin(6.2832f * 620 * t) * .36f * Mathf.Exp(-t * 105));
        static AudioClip Ssaeng { get { float lo = 0; return Sfx.New("뒤로차 쌩", 1, (t, r) => { float a = Mathf.Repeat(t * 170, 1), b = Mathf.Repeat(t * 41, 1); lo += (Nz(r) - lo) * .45f; return ((Mathf.Sin(6.2832f * a * 7) * .30f + lo * .75f) * Mathf.Exp(-a * 4.2f) + Mathf.Sin(6.2832f * 340 * t) * .10f) * (.78f + .22f * Mathf.Exp(-b * 5)); }); } }
        static AudioClip Kong => Sfx.New("뒤로차 박음", .11f, (t, r) => Nz(r) * .55f * Mathf.Exp(-t * 210) + Mathf.Sin(6.2832f * 860 * t) * .38f * Mathf.Exp(-t * 62) + Mathf.Sin(6.2832f * 2240 * t) * .22f * Mathf.Exp(-t * 95) + Mathf.Sin(6.2832f * (240 - 500 * t) * t) * .30f * Mathf.Exp(-t * 50));

        // ── 차 꺼내기 ──
        Ca Mandeul(int n, Ae ju)
        {
            var c = new Ca { ju = ju, g = new GameObject("뒤로차").transform }; c.g.SetParent(j.transform, false); var b = j.Mul("tca" + n, c.g); b.localScale = Vector3.one * S_; b.localPosition = Vector3.up * Rw; b.localRotation = Quaternion.Euler(0, 180, 0); float z = n == 0 ? .0145f : n == 1 ? .0150f : .0155f; for (int i = 0; i < 4; i++) { var w = c.w[i] = j.Mul("tcw", b); w.localPosition = new Vector3((i & 1) == 0 ? .0119f : -.0119f, 0, i < 2 ? -z : z); }
            c.so = c.g.gameObject.AddComponent<AudioSource>(); c.so.clip = Ssaeng; c.so.loop = true; c.so.spatialBlend = 0; c.so.volume = 0; c.so.playOnAwake = false; cha.Add(c); return c;
        }
        // 과자 상자 뜯어서 접은 점프대. 안쪽이 위로 오게 접고 크레파스로 화살표를 그음
        void DaeMandeul()
        {
            const int n = 12; var v = new List<Vector3>(); var uv = new List<Vector2>(); var tr = new List<int>(); void Pan(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, bool two = true) { for (int q = 0; q < (two ? 2 : 1); q++) { int o = v.Count; v.Add(a); v.Add(b); v.Add(c); v.Add(d); var x = q == 0 ? 0 : .5f; uv.Add(new Vector2(x + ua.x * .5f, ua.y)); uv.Add(new Vector2(x + ua.x * .5f, ub.y)); uv.Add(new Vector2(x + ub.x * .5f, ub.y)); uv.Add(new Vector2(x + ub.x * .5f, ua.y)); if (q == 0) tr.AddRange(new[] { o, o + 1, o + 2, o, o + 2, o + 3 }); else tr.AddRange(new[] { o, o + 2, o + 1, o, o + 3, o + 2 }); } }
            for (int i = 0; i < n; i++) { float a = i / (float)n, b = (i + 1f) / n; Vector3 P(float x, float q) => new Vector3(x, Do(q) + .0012f, q * Dl); Pan(P(-Dw, a), P(-Dw, b), P(Dw, b), P(Dw, a), new Vector2(0, a * .78f), new Vector2(1, b * .78f)); }
            Pan(new Vector3(-Dw, Dh + .0012f, Dl), new Vector3(-Dw, 0, Dl + .010f), new Vector3(Dw, 0, Dl + .010f), new Vector3(Dw, Dh + .0012f, Dl), new Vector2(0, .78f), new Vector2(1, 1));
            daeM = new Mesh { name = "점프대" }; daeM.SetVertices(v); daeM.SetUVs(0, uv); daeM.SetTriangles(tr, 0); daeM.RecalculateNormals(); daeM.RecalculateBounds();
            const int W = 256, H = 192; var tx = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "점프대" }; var px = new Color32[W * H]; Color ga = new Color(.72f, .60f, .44f), gb = new Color(.93f, .30f, .18f), gc = new Color(.99f, .82f, .20f), cr = new Color(.16f, .30f, .78f);
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                float a = (x % 128) / 128f, b = y / (float)H, nz = Mathf.PerlinNoise(x * .31f, y * .31f) * .10f + Mathf.PerlinNoise(x * .06f + 7, y * .9f) * .07f - .08f; Color c; if (x < 128) { c = ga * (1 + nz); float wob = .012f * Mathf.Sin(b * 23), L = Mathf.Min(Mathf.Abs(a - .5f + wob), 9), hd = Mathf.Abs(Mathf.Abs(a - .5f + wob) - (.60f - b) * .85f); bool ar = b > .14f && b < .58f && L < .035f || b > .40f && b < .60f && hd < .045f && Mathf.Abs(a - .5f) < .19f || (Mathf.Abs(a - .09f - wob) < .016f || Mathf.Abs(a - .91f + wob) < .016f) && b > .03f && b < .74f; if (ar && Mathf.PerlinNoise(x * .5f + 3, y * .5f) > .27f) c = Color.Lerp(c, cr, .82f); if (Mathf.Abs(b - .78f) < .012f) c *= .78f; }
                else { c = b < .30f ? gc : gb; if (b > .28f && b < .31f) c = Color.white; if (b > .42f && b < .62f && Mathf.Abs(a - .5f) < .30f) c = new Color(1, .95f, .85f); c *= 1 + nz * .6f; } if (a < .012f || a > .988f || b < .008f) c = ga * .86f; c.a = 1; px[y * W + x] = c;
            }
            tx.SetPixels32(px); tx.Apply(); daeMat = new Material(St.Plain(new Color32(255, 255, 255, 255), .12f)); daeMat.SetTexture("_BaseMap", tx); dae = j.Mul("점프대", daeM, daeMat);
        }
        static float Do(float q) { q = Mathf.Clamp01(q); return Dh * Mathf.Pow(q, 1.38f); } static readonly float Gakdo = Mathf.Atan(1.38f * Dh / Dl);
        // 점프대 위의 높이. 밖이면 -1
        float Dae(Vector3 q, out float z, out float x) { q -= dpT; z = Vector3.Dot(q, dF); x = Vector3.Dot(q, dR); return !isDae || daeSon || z < 0 || z > Dl || Mathf.Abs(x) > Dw ? -1 : daeY + Do(z / Dl); }

        Jip Son_(Ae e, Ca c)
        {
            var m = new Jip { e = e, c = c }; var s = e.f.GetComponentInChildren<SkinnedMeshRenderer>(); var bs = s.bones; var bp = s.sharedMesh.bindposes; int I(string n) { for (int i = 0; i < bs.Length; i++) if (bs[i] && bs[i].name == n) return i; return 0; } Vector3 Kk(string a, string b, float l, out Transform q) { var x = bp[I(a)].inverse; var y = bp[I(b)].inverse; q = bs[I(b)]; var d = y.GetPosition() - x.GetPosition(); return Quaternion.Inverse(x.rotation) * d.normalized * (l * Vector3.Distance(bs[I(a)].position, bs[I(b)].position)); }
            m.li = Kk("IdxAL", "IdxBL", .92f, out m.i2); m.lf = Kk("FinAL", "FinBL", .92f, out m.f2); m.th = bs[I("ThumbL")]; m.i0 = bs[I("IdxAL")]; m.f1 = bs[I("FinAL")]; m.hd = bs[I("HandL")];
            Quaternion Rr(string n) => bp[I(n)].inverse.rotation; var ih = Quaternion.Inverse(Rr("HandL")); m.q1 = ih * Rr("IdxAL"); m.q2 = ih * Rr("IdxBL"); m.q3 = ih * Rr("FinAL"); m.q4 = ih * Rr("FinBL"); m.q5 = ih * Rr("ThumbL"); m.lt = m.li * 2.1f; return m;
        }
        // 손끝으로 집는 모양. 검지는 반쯤 굽히고 엄지가 맞은편을 받침. 나머지 손가락은 조금 더 말아 넣음
        void Songarak(Jip m, float k)
        {
            m.e.b.Sonba(0, out _, out var z, out var n); var h = m.hd.rotation; var ax = m.li.normalized; void Bend(Transform q, Quaternion re, float a) { a *= Mathf.Deg2Rad; var r = h * re; q.rotation = Quaternion.Slerp(q.rotation, Quaternion.FromToRotation(r * ax, z * Mathf.Cos(a) + n * Mathf.Sin(a)) * r, k); }
            void Pyeo(float u) { Bend(m.i0, m.q1, 8 + 40 * u); Bend(m.i2, m.q2, 26 + 62 * u); Bend(m.f1, m.q3, 40 * u - 4); Bend(m.f2, m.q4, 14 + 46 * u); Bend(m.th, m.q5, 56); }
            // 차 폭만큼 벌어지는 굽힘을 처음 한 번 찾아 둠
            if (m.cu < 0) { float best = 9, bu = 0; for (float u = 0; u <= 1.001f; u += .05f) { Pyeo(u); Kkeutsil(m, out var a, out var b); float o = Mathf.Abs((a - b).magnitude - .0345f); if (o < best) { best = o; bu = u; } } m.cu = bu; } Pyeo(m.cu);
        }
        // 엄지 끝이랑 검지 끝. 둘 사이에 차가 끼임
        void Kkeutsil(Jip m, out Vector3 a, out Vector3 b) { a = m.i2.position + m.i2.rotation * m.li; b = m.th.position + m.th.rotation * m.lt; }

        public override void Sijak()
        {
            floor = Badak(na.P + Vector3.up * .4f, na.P.y); foreach (var e in ae) bal[e] = new Vector3[2]; DaeMandeul(); nae_ = Mandeul(0, na); me = Son_(na, nae_); me.cha = true; Jari_(na.P, j.cam.yaw); nae_.st = 0; j.Snd("rustle", na.P, .25f, 1.4f); Anj_(); mat = null; foreach (var e in ae) { if (e.na) continue; var s = new Sok { t = R(0, 1f) }; sok[e] = s; s.m = Son_(e, null); e.v = 1.9f; e.meot = .10f; e.Eol(0); } Gugyeongjari();
        }
        public override void Kkeut()
        {
            j.KamKkeut(); foreach (var c in cha) if (c.g) Destroy(c.g.gameObject); if (dae) Destroy(dae.gameObject); if (daeM) Destroy(daeM); if (daeMat) { Destroy(daeMat.mainTexture); Destroy(daeMat); } foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); e.Eol(0); } cha.Clear();
        }
        void K_(K n) { k = n; t = 0; }

        // ── 노는 자리 ── C0은 차를 놓을 데, ya는 화면이 보는 쪽
        void Jari_(Vector3 at, float yaw)
        {
            ya = yaw; yK = ya - 97; F_ = Quaternion.Euler(0, ya, 0) * Vector3.forward; R_ = Quaternion.Euler(0, ya, 0) * Vector3.right; C0 = at + Quaternion.Euler(0, yK, 0) * Mu; C0.y = Badak(C0 + Vector3.up * .3f, at.y); floor = C0.y; na.home = at;
            // 점프대 놓을 데. 막혀 있으면 조금 옆이나 앞으로 당겨 봄
            Vector3 o = C0, d = F_; bool ok = false; for (int i = 0; i < 6 && !ok; i++) { o = C0 + F_ * (i < 3 ? .62f : .46f) + R_ * (i % 3 == 0 ? -.10f : i % 3 == 1 ? .04f : -.22f); d = o - C0; d.y = 0; d.Normalize(); ok = !Physics.CheckSphere(o + Vector3.up * .10f + d * .06f, .085f, ~(1 << 2), QueryTriggerInteraction.Ignore) && Mathf.Abs(Badak(o + Vector3.up * .3f, floor) - floor) < .02f && !Physics.Linecast(C0 + Vector3.up * .10f, o + Vector3.up * .10f, ~(1 << 2), QueryTriggerInteraction.Ignore); } isDae = ok; dae.gameObject.SetActive(ok); if (ok) { dF = d; dR = Vector3.Cross(Vector3.up, d); dpT = o; dpT.y = daeY = Badak(o + Vector3.up * .3f, floor); dp0 = C0 + F_ * .16f + R_ * .03f; dp0.y = daeY; daeT = 0; daeSon = true; }
            me.yaw = ok ? Quaternion.LookRotation(d).eulerAngles.y : ya; me.h = C0; me.lift = 1;
        }
        static readonly Vector3 Mu = new Vector3(.110f, 0, .262f);
        void Anj_() { K_(K.Anj); na.gada = null; na.b.gal = Vector3.zero; me.jwi = false; me.gam = 0; me.lift = 1; me.ta = 0; idle = 0; na.Jit("차 앉기", (q, d) => Anja(me, q, d), .26f, true); }
        void Gugyeongjari() { foreach (var x in sok) { x.Value.jari = j.Teulan(C0 + x.Key.Beon switch { 0 => F_ * .74f - R_ * 1.04f, 1 => F_ * -.04f - R_ * .98f, 2 => F_ * .98f + R_ * .72f, _ => F_ * 1.62f + R_ * .62f }); if (x.Value.dan == 0) x.Key.gada = x.Value.jari; else if (x.Value.dan is 1 or 2 && (Mat_() - x.Value.C).magnitude > .1f) Gaja(x.Key, x.Value); } }

        // ── 쪼그려 앉은 몸 ── 손은 차에 붙고, 등이랑 엉덩이는 차가 간 만큼 조금 늦게
        void Anja(Jip m, Ttwigi.TamJang q, float dt)
        {
            var e = m.e; float w = S(q.Sec / .30f), x = q.Sec + e.seed; var l = e.T.InverseTransformPoint(m.h); bool cha_ = m.cha || m.nae < .5f || m.bat; if (!cha_) l = new Vector3(.11f, 0, .24f); float bo = m.ta > 0 ? S(m.ta / .5f) * (1 - S((m.ta - 2.1f) / .5f)) : 0; float nu = cha_ ? m.cha ? 1 - m.lift : m.bat ? 1 : .3f : 0; float gm = m.jwi ? m.gam : 0, tre = m.jwi && m.gam > .9f ? .5f * Mathf.Sin(x * 47) : 0;
            float dp = m.dp.To((cha_ ? 74 + 14 * nu + Mathf.Clamp((l.z - .24f) * 130, -4, 16) + 2 * gm - 24 * bo : 34) - 9 * m.sal + 34 * m.gar, 4.4f, .74f, dt), dy = m.dy.To(cha_ ? Mathf.Clamp((l.x - .11f) * 130, -20, 30) : 0, 3.4f, .6f, dt), hz = m.hz.To(cha_ ? Mathf.Clamp((l.z - .24f) * .8f, -.085f, .05f) : 0, 3.2f, .6f, dt); m.gar = Mathf.MoveTowards(m.gar, 0, dt * .9f); m.sal = Mathf.MoveTowards(m.sal, 0, dt * 2);
            float eo = m.gg.To(cha_ ? Mathf.Clamp((l.x - .11f) * .50f, -.06f, .07f) : 0, 3.4f, .7f, dt), nj = Mathf.InverseLerp(36, 78, dp); q.Eong(eo * w, (Mathf.Lerp(-.318f, -.300f, nj) + .004f * Mathf.Sin(x * 1.9f)) * w, (-.085f + hz) * w); q.Deung((dp + tre + 1.1f * Mathf.Sin(x * 1.9f)) * w, dy * w, (-3 - 9 * nj - Mathf.Clamp((l.x - .14f) * 120, 0, 14)) * w, Mathf.Lerp(.46f, .50f, nj), Mathf.Lerp(.78f, .86f, nj)); q.Gogae((-dp * .34f + 40 * m.gar) * w, 0, (5 + 7 * nj) * w); q.Bal(0, .070f, 0, .045f, 0, 24, .62f); q.Bal(1, .070f, 0, -.030f, 0, 26, .62f); for (int i = 0; i < 2; i++) q.a.pole[i] = new Vector3(.50f * Sd(i), .70f, .80f).normalized;      // 무릎은 위로. 골반까지 숙이면 다리가 뒤로 꺾임
            // 왼손은 무릎 위. 앉자마자는 점프대를 밀어 놓음
            var mu = q.Mureup(1) + Vector3.up * .036f; if (e.na && daeT < .55f && isDae) { float a = S(daeT / .16f) * (1 - S((daeT - .34f) / .20f)); var to = e.T.InverseTransformPoint(dp0 + F_ * (.10f * S((daeT - .10f) / .18f)) + Vector3.up * .035f); to = new Vector3(Mathf.Clamp(to.x, -.32f, 0), Mathf.Max(.03f, to.y), Mathf.Clamp(to.z, .05f, .30f)); mu = Vector3.Lerp(mu, e.T.TransformPoint(to), a); }
            if (q.Sec > .05f) e.SonW(1, mu, Vector3.down, e.T.TransformDirection(.35f, -.25f, .9f), .12f, .004f, new Vector3(-.9f, .15f, -.35f));
            // 오른손
            if (m.nae < 9) m.nae += dt; if (!m.cha && m.nae > .42f && !m.bat) { var mr = q.Mureup(0) + Vector3.up * .036f; e.SonW(0, mr, Vector3.down, e.T.TransformDirection(-.35f, -.25f, .9f), .12f, .004f, new Vector3(.9f, .15f, -.35f)); return; }
            var H = Quaternion.Euler(0, m.yaw, 0) * Vector3.right; var pref = (e.T.TransformDirection(-.70f, 0, -.72f)).normalized; float dd = Vector3.Dot(H, pref); if (m.sg == 0) m.sg = dd > 0 ? 1 : -1; else if (dd * m.sg < -.30f) m.sg = -m.sg; var N = (H * m.sg + Vector3.up * .16f).normalized; m.N = m.N == Vector3.zero ? N : Vector3.Slerp(m.N, N, Ex(16, dt)).normalized; var sh = m.h - e.T.TransformPoint(.11f, 0, .02f); sh.y = 0; var so = (Vector3.down * 1.15f + sh.normalized * .55f).normalized; m.son = Vector3.ProjectOnPlane(so, m.N).normalized;
            float up = m.cha ? m.lift * .030f - m.pw * .0015f : .05f + .06f * S(m.nae / .3f); var gp = m.h + Vector3.up * (up + .0105f); if (!m.cha && !m.bat) gp += Quaternion.Euler(0, m.yaw, 0) * Vector3.forward * .05f * S(m.nae / .12f); if (bo > 0) gp = Vector3.Lerp(gp, e.T.TransformPoint(.085f, .375f, .285f), bo); var hq = Jja_(m.aL, m.N, m.son); e.SonW(0, gp - hq * m.off, hq * Vector3.up, hq * Vector3.forward, .15f, 0, new Vector3(.95f, .30f, -.25f)); if (!m.cha && m.nae < .42f) q.Pyeo(0);
        }
        // 손끝 둘이 벌어진 쪽(a)이 차 옆구리(n)를 보게 손을 돌림. 손가락은 되도록 z 쪽
        static Quaternion Jja_(Vector3 a, Vector3 n, Vector3 z) => Quaternion.LookRotation(n, Vector3.ProjectOnPlane(z, n)) * Quaternion.Inverse(Quaternion.LookRotation(a, Vector3.ProjectOnPlane(Vector3.forward, a)));
        // 차를 들고 걸음
        void Deun(Jip m, Ttwigi.TamJang q, float dt) { var e = m.e; q.Deung(4, 0, 0); q.Nwa(1); m.N = e.T.TransformDirection(-.80f, -.45f, .10f).normalized; m.son = e.T.TransformDirection(-.25f, .10f, 1).normalized; m.sg = 0; e.SonW(0, e.T.TransformPoint(.150f, .640f + q.Bak * .010f, .215f), m.N, m.son, .15f, 0, new Vector3(.75f, -.75f, -.35f)); }
        // 쪼그려 구경. 애마다 손 두는 데가 다름
        void Bogi(Ae e) => e.Jit("차 구경", (q, dt) =>
        {
            float w = S(q.Sec / .4f), x = q.Sec + e.seed; if (q.Tteo) { q.Eong(0, -.18f, 0); q.Deung(6, 0, 0); q.Gogae(14); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Bal(i, .10f, .07f, .02f, 30, 22, .7f); q.Nwa(i); q.Pal(i, new Vector3(.95f * s, .25f, .1f), new Vector3(.45f * s, .9f, .1f)); } return; }
            q.Eong(.006f * Mathf.Sin(x * .8f), (-.300f + .004f * Mathf.Sin(x * 1.9f)) * w, -.075f * w); q.Deung((e.Beon == 3 ? 27 : 24) * w + 1.2f * Mathf.Sin(x * 1.7f), 0, 3 * Mathf.Sin(x * .6f)); q.Gogae(-6 * w, 0, 5 * Mathf.Sin(x * .5f)); q.Bal(0, .075f, 0, .03f, 0, 24, .5f); q.Bal(1, .075f, 0, 0, 0, 26, .5f); if (q.Sec < .22f) { q.Nwa(); return; }
            // 동수도 무릎에 팔을 걸침. 턱을 괴면 팔이 너무 접혀서 튐
            for (int i = 0; i < 2; i++) { float s = Sd(i); if (e.Beon == 3) e.SonW(i, q.Mureup(i) + Vector3.up * .030f + e.T.TransformDirection(-.030f * s, 0, .045f), e.T.TransformDirection(-.25f * s, -1, 0), e.T.TransformDirection(-.40f * s, -.55f, .75f), .22f, .004f, new Vector3(.9f * s, .10f, -.35f)); else if (e.Beon == 1) { var c = (q.Mureup(0) + q.Mureup(1)) / 2 + Vector3.up * .03f + e.T.forward * .02f; e.SonW(i, c + e.T.right * (s * .012f) + Vector3.up * (.012f * i), i == 0 ? Vector3.down : Vector3.down, e.T.TransformDirection(-s * .9f, 0, .35f), .15f, .004f, new Vector3(.9f * s, -.1f, .1f)); } else e.SonW(i, q.Mureup(i) + Vector3.up * .036f, Vector3.down, e.T.TransformDirection(-.3f * s, -.25f, .9f), .12f, .004f, new Vector3(.9f * s, .15f, -.35f)); }
        }, .35f);

        // ── 감기 ── d는 손이 바닥에서 간 만큼. 놓은 자리에서 뒤로 끈 길이가 그대로 감긴 만큼이고, 나갈 쪽은 끈 반대쪽
        void Gamgi(Jip m, Vector3 d, bool jwi)
        {
            float g0 = m.h.y; if (jwi && !m.jwi) { m.jwi = true; m.A = m.h; m.gam = 0; m.tk = 0; m.over = 0; j.Snd("tok", m.h, .22f, 1.9f); }
            m.lift = Mathf.MoveTowards(m.lift, m.jwi ? 0 : 1, dt / (m.jwi ? .05f : .14f)); m.pw = Mathf.MoveTowards(m.pw, m.jwi ? 1 : 0, dt * 12);
            if (m.jwi)
            {
                var o = m.h; m.h += d; var q = m.h - m.A; q.y = 0; float l = q.magnitude, ro = l > .001f ? Bin(m, m.A, q / l) : 9, gil = Mathf.Min(Gil_, ro * .92f), kk = Mathf.Min(Kkeut_, ro); if (l > kk) { m.over += l - kk; m.h = m.A + q * (kk / l); l = kk; } else if (l > gil) m.over += (m.h - o).magnitude; if (l > .010f) { float to = Quaternion.LookRotation(-q).eulerAngles.y; m.yaw = Mathf.LerpAngle(m.yaw, to, Ex(Mathf.Lerp(3, 40, Mathf.InverseLerp(.010f, .045f, l)), dt)); }
                m.gam = Mathf.Clamp01(l / gil); int n = (int)(m.gam * 21); if (n != m.tk) { if (n > m.tk) { m.c.dol += (n - m.tk) * 28; j.Snd(Kkarak, m.h, .30f + .16f * m.gam, .92f + .30f * m.gam + R(-.03f, .03f)); } m.tk = n; } if (m.over > .016f) { m.over = 0; j.Snd(Ttak, m.h, .42f, R(.96f, 1.05f)); m.tt = .05f; }
            }
            else { m.h += d; var q = m.e.T.InverseTransformPoint(m.h); if (m.cha && (q.z < .175f || q.x < -.10f || q.x > .25f || q.z > .36f) && q.sqrMagnitude < .4f) { q.x = Mathf.Clamp(q.x, -.10f, .25f); q.z = Mathf.Clamp(q.z, .175f, .36f); m.h = Vector3.MoveTowards(m.h, m.e.T.TransformPoint(q), d.magnitude + dt * .8f); } }
            m.tt = Mathf.Max(0, m.tt - dt); m.h.y = Mathf.Lerp(g0, Badak(m.h + Vector3.up * .25f, floor), Ex(30, dt));
        }
        // 그쪽으로 얼마나 끌 수 있나. 제 발을 밟거나 팔이 모자란 데까지는 못 감
        static float Bin(Jip m, Vector3 a, Vector3 u) { a = m.e.T.InverseTransformPoint(a); u = m.e.T.InverseTransformDirection(u); float r = 9; if (u.z < -.01f) r = Mathf.Min(r, (a.z - .168f) / -u.z); if (u.z > .01f) r = Mathf.Min(r, (.385f - a.z) / u.z); if (u.x < -.01f) r = Mathf.Min(r, (a.x + .125f) / -u.x); if (u.x > .01f) r = Mathf.Min(r, (.27f - a.x) / u.x); return Mathf.Max(r, .045f); }
        // 놓음
        void Ssoda(Jip m)
        {
            var c = m.c; m.jwi = false; m.cha = false; m.nae = 0; m.c = null; m.sal = 1; c.st = 1; c.p = m.h; c.yaw = m.yaw; c.eng = m.gam; c.s = .10f + .25f * m.gam; c.v = c.F * c.s; c.nol = 0; c.jeom = c.garang = false; c.gy = m.h.y; c.sso = true; c.u = m.h; c.bi = R(-1f, 1f) * 1.2f; c.na_ = 0; m.gam = 0; j.Snd("flick", m.h, .20f, 1.5f); for (int i = 0; i < 1 + (int)(c.eng * 3); i++) Heuk(c.p, -c.F * .4f, 2);
        }
        void Heuk(Vector3 p, Vector3 v, int n) => Ch.Spray(p + Vector3.up * .004f, v + Vector3.up * .15f, .18f, n, .012f, .35f, new Color(.80f, .70f, .52f, .55f), true);

        // ── 굴러가기 ── 태엽이 풀리는 동안 밀고, 다 풀리면 서서히 섬
        static float Mil(float eng) => A0 * eng; static float Mun(float s) => 2.1f + .30f * s * s;
        // 그만큼 감으면 얼마나 가나. d까지 걸리는 시간
        static float Geori(float g, float d, out float sec) { float x = 0, s = .10f + .25f * g, e = g; sec = 0; while (s > .02f && x < d && sec < 6) { const float h = .005f; s += (Mil(e) - Mun(s)) * h; e = Mathf.Max(0, e - s * h / Dt); x += s * h; sec += h; } if (x < d) sec += 9; return x; }
        void Gulleo(Ca c)
        {
            var f = c.F; c.na_ += dt; float max = Mathf.Abs(c.s) * dt + .024f; int n = Mathf.Clamp(Mathf.CeilToInt(dt / .004f), 1, 14); float h = dt / n, gy1 = Badak(c.p + f * (c.s * dt) + Vector3.up * .05f, c.p.y); if (c.s > .02f || c.eng > .02f) { int m = Matmap.SphereCastNonAlloc(c.p + Vector3.up * .0145f - f * .01f, .008f, f, hit, max + .01f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); float near = 9; Vector3 nn = default; for (int i = 0; i < m; i++) if (hit[i].distance > 0 && hit[i].normal.y < .5f && hit[i].distance < near) { near = hit[i].distance; nn = hit[i].normal; } if (near < 8) { nn.y = 0; Byeok(c, nn.normalized, null); if (c.st != 1) return; f = c.F; } }
            if (gy1 > c.gy + .011f) { Byeok(c, -f, null); if (c.st != 1) return; gy1 = c.gy; }
            for (int i = 0; i < n; i++)
            {
                float a = (c.eng > 0 ? Mil(c.eng) : 0) - Mathf.Sign(c.s) * Mun(c.s); if (c.mak > 0) { a = -c.s * 30; c.eng = Mathf.Max(0, c.eng - h * 1.3f); } float s0 = c.s; c.s += a * h; if (c.eng <= 0 && s0 * c.s <= 0) c.s = 0; if (c.eng > 0 && c.mak <= 0) c.eng = Mathf.Max(0, c.eng - Mathf.Max(.02f, Mathf.Abs(c.s)) * h / Dt); if (c.eng < .012f) c.eng = 0; c.yaw += c.bi * c.s * h; f = c.F; var o = c.p; float was = Dae(o, out _, out _); c.p += f * (c.s * h); float g = Mathf.Lerp(c.gy, gy1, (i + 1f) / n), nd = Dae(c.p, out var z, out var x);
                // 점프대. 앞에서 타면 올라가고, 옆이나 뒤에서 박으면 튕김
                var fr = c.p + f * (.017f * Mathf.Sign(c.s)); float fd = Dae(fr, out var fz, out var fx); if (was < 0 && nd < 0 && fd > g + .006f) { Byeok(c, fz > Dl * .8f && Mathf.Abs(fx) < Dw - .008f ? dF : dR * Mathf.Sign(fx), null); if (c.st != 1) return; c.p = o; continue; }
                if (was > g + .003f && nd < 0) { bool wi = Mathf.Abs(x) < Dw && z > Dl * .8f; Tteuda(c, was, wi, x); return; }
                if (nd > 0 && was < 0 && c.s > .5f) { j.Snd("tagak", c.p, .22f, 1.5f); daeT = Mathf.Max(daeT, 5); } c.p.y = Mathf.Max(g, nd > 0 ? nd + .0012f : -99);
            }
            if (gy1 < c.gy - .010f && Dae(c.p, out _, out _) < 0) { c.gy = gy1; Gang_(c, c.F * c.s, c.r * Vector3.right * 2.5f); return; } c.gy = gy1; float yf = Y(c.p + f * Wb), yb = Y(c.p - f * Wb), pt = -Mathf.Atan2(yf - yb, Wb * 2) * Mathf.Rad2Deg; float Y(Vector3 q) { float b = Dae(q, out var z, out var x); if (b < 0 && isDae && !daeSon && z > Dl && z < Dl + .02f && Mathf.Abs(x) < Dw) b = daeY + Dh; return Mathf.Max(c.gy, b); }
            float dd = c.s > .3f ? .5f * Mathf.Sin(c.na_ * 71) : 0; c.r = Quaternion.Slerp(c.r, Quaternion.Euler(pt + dd - 2.5f * Mathf.Clamp01(c.eng * 2), c.yaw, dd * .8f), Ex(34, dt)); c.v = f * c.s; c.ws = c.mak > 0 ? 30 : c.s / Rw; c.mak = Mathf.Max(0, c.mak - dt); if (c.s > .9f && R(0, 1) < dt * 26) Heuk(c.p - f * .018f, -f * .3f, 1);
            if (Mathf.Abs(c.s) < .02f && c.eng <= 0) { c.nol += dt; c.s = 0; if (c.nol > .05f) { c.st = 3; c.nol = 0; c.v = Vector3.zero; } } else c.nol = 0;
        }
        // 벽이나 발에 박음. n은 벽이 보는 쪽
        void Byeok(Ca c, Vector3 n, Ae who)
        {
            var v = c.F * c.s; float vn = -Vector3.Dot(v, n); if (vn <= 0) return; if (vn < .22f) { c.s = 0; if (c.eng > .02f) { c.mak = .06f; var ta = Vector3.Cross(Vector3.up, n); if (Vector3.Dot(ta, c.F) < 0) ta = -ta; c.yaw = Mathf.MoveTowardsAngle(c.yaw, Quaternion.LookRotation(ta).eulerAngles.y, 95 * dt); } return; }
            float k = Mathf.Clamp01(vn / 2.4f); j.Snd(Kong, c.p, .22f + .55f * k, R(.92f, 1.08f)); if (k > .45f && c == nae_) j.Thud(.04f, .006f * k); var o = v + n * vn * 1.36f; bool em = Vector3.Dot(c.F, -n) > .82f; if (vn > 1.15f && who == null || vn > 1.7f) { c.p += n * .006f; Gang_(c, o * .8f + Vector3.up * (.42f + .20f * vn), (Quaternion.Euler(0, c.yaw, 0) * Vector3.right) * (em ? R(7f, 12f) + 5 * vn : 5) + Vector3.up * R(-7f, 7f) + c.F * R(-6f, 6f)); if (c.eng > .5f) c.eng *= .7f; }
            else if (em) c.s = -.26f * vn; else { c.yaw = Quaternion.LookRotation(o.sqrMagnitude > .001f ? o : n).eulerAngles.y; c.s = o.magnitude * .8f; c.p += n * .003f; }
            if (c == nae_ && who == null && k > .5f) j.Hae(j.Malae(), 0, "차벽");
        }
        // 점프대 끝에서 뜸. 옆으로 떨어지면 기울어짐
        void Tteuda(Ca c, float y, bool wi, float x)
        {
            float a = Mathf.Atan2(Do(1) - Do(.86f), .14f * Dl); c.p.y = y; if (wi) { c.r = Quaternion.Euler(-a * Mathf.Rad2Deg * .8f, c.yaw, 0); float s = Mathf.Max(c.s, 0); Gang_(c, c.F * (s * Mathf.Cos(a)) + Vector3.up * (s * Mathf.Sin(a) * 1.18f), (Quaternion.Euler(0, c.yaw, 0) * Vector3.right) * (1.2f + .5f * s) + c.F * (Mathf.Abs(x) > Dw - .010f ? -Mathf.Sign(x) * 9 : 0)); c.jeom = true; c.u = c.p; c.nol = 0; if (s > .9f) { j.Snd("hwik", c.p, .20f, 1.7f); if (c == nae_) { na.b.Kkuk(.9f); na.Eol(3); foreach (var e in ae) if (!e.na) e.Eol(3); } } }
            else Gang_(c, c.F * c.s, c.F * (-Mathf.Sign(x) * 10));
        }
        void Gang_(Ca c, Vector3 v, Vector3 av) { c.st = 2; c.v = v; c.av = av; c.p += c.r * Vector3.up * Hc; c.nol = 0; c.ttu = 0; c.ws = Mathf.Max(20, Mathf.Abs(c.s) / Rw); c.s = 0; }
        // ── 뒹굴기 ── 네모난 상자 하나. 모서리 여덟이 바닥에 부딪힘. 여기서 p는 몸 한가운데
        void Gang(Ca c)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(dt / .0012f), 1, 42); float h = dt / n; var d = c.v * dt; float m = d.magnitude; if (m > .0005f) { int q = Matmap.SphereCastNonAlloc(c.p, .010f, d / m, hit, m + .010f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); for (int i = 0; i < q; i++) if (hit[i].distance > 0 && hit[i].normal.y < .5f) { var o = hit[i].normal; float vn = Vector3.Dot(c.v, o); if (vn < 0) { c.v -= o * vn * 1.35f; c.av = c.av * .7f + Random.insideUnitSphere * 4; if (vn < -.3f) j.Snd(Kong, c.p, Mathf.Min(.5f, -vn * .25f), 1.1f); } break; } }
            float gy = c.gy = Badak(c.p + Vector3.up * .05f, c.gy); bool dat = false; float him = 0; for (int i = 0; i < n; i++)
            {
                c.v.y -= 7.6f * h; c.p += c.v * h; float wl = c.av.magnitude; if (wl > 1e-4f) c.r = Quaternion.AngleAxis(wl * h * Mathf.Rad2Deg, c.av / wl) * c.r; var ir = Quaternion.Inverse(c.r); float deep = 0; bool bareu = (c.r * Vector3.up).y > .80f; var fw = c.r * Vector3.forward; for (int e = 0; e < 8; e++)
                {
                    var o = c.r * new Vector3((e & 1) == 0 ? Hx : -Hx, (e & 2) == 0 ? Hy : -Hc, (e & 4) == 0 ? Hz : -Hz); var w = c.p + o; float gg = gy; if (isDae) { float b = Dae(w, out _, out _); if (b > gg && c.p.y > b - .004f) gg = b; } float de = gg - w.y; if (de < 0) continue; dat = true; deep = Mathf.Max(deep, de); var vc = c.v + Vector3.Cross(c.av, o); if (vc.y >= 0) continue; var N = Vector3.up; float K_(Vector3 a) { var x = Vector3.Cross(o, a); x = c.r * Vector3.Scale(ir * x, Inv); return 1 + Vector3.Dot(Vector3.Cross(x, o), a); } float jn = -(1 + (vc.y < -.28f ? .34f : 0)) * vc.y / K_(N); him = Mathf.Max(him, -vc.y); var P = N * jn; var tv = vc; tv.y = 0; if (bareu && (e & 2) != 0) { var ff = fw; ff.y = 0; ff.Normalize(); tv -= ff * Vector3.Dot(tv, ff); } float tl = tv.magnitude; if (tl > 1e-4f) { var td = tv / tl; P -= td * Mathf.Min(.46f * jn, tl / K_(td)); } c.v += P; c.av += c.r * Vector3.Scale(ir * Vector3.Cross(o, P), Inv);
                }
                if (deep > 0) { c.p.y += deep; c.av *= 1 - 3.0f * h; } if (c.av.magnitude > 42) c.av = c.av.normalized * 42;
            }
            c.nol += dt; c.ttu += dt; if (dat && him > .30f && c.jam <= 0) { c.jam = .05f; j.Snd("tok", c.p, Mathf.Min(.40f, .06f + him * .16f), R(1.6f, 2.0f)); Heuk(new Vector3(c.p.x, gy, c.p.z), c.v * .2f, 2); } c.jam -= dt; if (c.eng > 0) c.eng = Mathf.Max(0, c.eng - dt * .85f); c.ws = c.eng > 0 ? 34 : c.ws * (1 - Mathf.Min(1, 2.2f * dt));
            float up = (c.r * Vector3.up).y; if (dat && up > .955f && Mathf.Abs(c.v.y) < .25f && c.av.magnitude < 6) { c.st = 1; c.p -= c.r * Vector3.up * Hc; c.p.y = Mathf.Max(gy, Dae(c.p, out _, out _)); var f = c.r * Vector3.forward; f.y = 0; c.yaw = Quaternion.LookRotation(f).eulerAngles.y; c.s = Vector3.Dot(c.v, f.normalized); if (c.jeom) Naeryeo(c); c.nol = 0; return; }
            if (dat && c.v.magnitude < .07f && c.av.magnitude < 1.3f && up < .9f) c.mak += dt; else c.mak = 0; if (c.mak > .12f || c.ttu > 5) { c.mak = 0; c.st = 3; c.nol = 0; c.p -= c.r * Vector3.up * Hc; if (c == nae_) { dwi++; na.Eol(4); } if (c == nae_ || c.eng > .05f) { var w = j.Malae(); j.Hae(w, 0, "차뒤집힘"); } }
        }
        void Naeryeo(Ca c)
        {
            c.jeom = false; if (c != nae_) return; var d = c.p - c.u; d.y = 0; float m = d.magnitude; if (m < .12f) { na.Eol(0); return; } jeomp++; haem = true; bool sin = m > meolli + .02f; meolli = Mathf.Max(meolli, m); na.Eol(2); bol = 1.3f; if (sin && jeomp > 1) { na.b.Kkuk(1.3f); foreach (var x in sok) if (R(0, 1) < .6f) x.Key.b.Kkuk(1.1f); }      /* 여태 제일 멀리 뜀 */
            foreach (var x in sok) x.Key.Eol(2); if (m > .28f) j.Hae(j.Malae(), 1, "차점프");
        }
        // 뒤집혀 섰어도 태엽이 남았으면 바퀴는 돎
        void Seom(Ca c) { c.nol += dt; if (c.eng > 0) { c.eng = Mathf.Max(0, c.eng - dt * .55f); c.ws = 34 * Mathf.Clamp01(c.eng * 4 + .2f); if (c.Dwi) { var a = c.r * Vector3.up; c.r = Quaternion.AngleAxis(dt * 24 * c.eng, Vector3.up) * c.r; } } else c.ws = Mathf.Max(0, c.ws - dt * 40); }

        // ── 차끼리 ──
        void Bakchi()
        {
            for (int a = 0; a < cha.Count; a++) for (int b = a + 1; b < cha.Count; b++)
            {
                Ca A = cha[a], B = cha[b]; if (A.st == 0 || B.st == 0 || A.st == 3 && B.st == 3) continue; var pa = A.p; var pb = B.p; if (A.st == 2) pa -= Vector3.up * Hc; if (B.st == 2) pb -= Vector3.up * Hc; var d = pb - pa; if (Mathf.Abs(d.y) > .020f) continue; d.y = 0; float l = d.magnitude; if (l < 1e-4f) { d = Vector3.right; l = 1; } var n = d / l; float Rr(Ca c) { var f = c.r * Vector3.forward; f.y = 0; f.Normalize(); return Mathf.Min(Hz / Mathf.Max(.01f, Mathf.Abs(Vector3.Dot(f, n))), Hx / Mathf.Max(.01f, Mathf.Sqrt(Mathf.Max(0, 1 - Vector3.Dot(f, n) * Vector3.Dot(f, n))))); }
                var va = A.st == 1 ? A.F * A.s : A.st == 3 ? Vector3.zero : A.v; var vb = B.st == 1 ? B.F * B.s : B.st == 3 ? Vector3.zero : B.v; float vn = Vector3.Dot(va - vb, n), gap = l - Rr(A) - Rr(B); if (gap > Mathf.Max(0, vn) * dt * .5f || vn <= .02f) continue; float ka = Vector3.Dot(va, n), kb = -Vector3.Dot(vb, n), J = .5f * 1.42f * vn, e = Mathf.Clamp01(vn / 3.6f); va -= n * J; vb += n * J; float yeop = Vector3.Dot(Vector3.Cross(Vector3.up, n), d.normalized);
                j.Snd(Kong, pa, .30f + .65f * e, R(.90f, 1.0f)); j.Snd("clack", pa, .15f + .35f * e, R(1.1f, 1.3f)); if (vn > .9f) { j.Thud(.045f + .05f * e, .004f + .010f * e); Ch.Spray((pa + pb) / 2 + Vector3.up * .012f, Vector3.up * .5f, .5f, 6 + (int)(8 * e), .010f, .35f, new Color(.95f, .90f, .75f, .9f), true); }
                bool fa = ka < kb + .30f, fb = kb < ka + .30f; void To(Ca c, Vector3 v, bool flip, Vector3 nn) { if (vn < .75f) { if (c.st == 1) { c.s = Vector3.Dot(v, c.F); c.eng *= .4f; } else if (c.st == 3) { Up_(c); Gang_(c, v + Vector3.up * .15f, Random.insideUnitSphere * 3); } return; } if (c.st == 2) { c.v = v; return; } Up_(c); Gang_(c, v * .9f + Vector3.up * (flip ? .55f + .24f * vn : .22f), Vector3.Cross(Vector3.up, nn) * (flip ? 10 + 4.5f * vn : 3) + Vector3.up * R(-9f, 9f) * (flip ? 1 : .4f) + nn * R(-7f, 7f) * (flip ? 1 : .2f)); c.eng *= .65f; }
                void Up_(Ca c) { } To(A, va, fa, -n); To(B, vb, fb, n); if (vn > .75f) { bak++; Bakatda(A, B, fa, fb); }
            }
        }
        void Bakatda(Ca A, Ca B, bool fa, bool fb)
        {
            var o = A == nae_ ? B : B == nae_ ? A : null; if (o == null) return; haem = true; bool nn = A == nae_ ? fa : fb, no = A == nae_ ? fb : fa; na.Eol(3); if (o.ju != na) { o.ju.Eol(3); o.ju.b.Kkuk(.7f); } na.b.Kkuk(.7f); foreach (var x in sok) x.Key.Eol(3); bol = 1.4f; itda.Add((.55f, () => { na.Eol(nn && !no ? 4 : 2); if (o.ju != na) { o.ju.Eol(no && !nn ? 4 : 2); if (bak % 2 == 1 || nn != no) j.Hae(o.ju, 1, nn && !no ? "차이김" : no && !nn ? "차짐" : "차둘다"); } }));
        }
        // ── 발이랑 가랑이 ──
        void Balchae(Ca c)
        {
            if (c.st != 1 || c.na_ < .05f) return; foreach (var x in bal)
            {
                if (x.Key.b.Tteo) continue; var a = x.Value[0]; var b = x.Value[1]; if (a == Vector3.zero || Mathf.Abs(a.y - c.p.y) > .12f) continue; for (int i = 0; i < 2; i++) { var q = c.p + c.F * .012f - x.Value[i]; q.y = 0; var fw = x.Key.T.forward; float z = Vector3.Dot(q, fw), y = Mathf.Max(0, Mathf.Abs(z) - .038f) * Mathf.Sign(z); var n = q - fw * (z - y); float l = n.magnitude; if (l > .040f || l < .001f) continue; n /= l; if (Vector3.Dot(c.F * c.s, n) >= 0) continue; float s = Mathf.Abs(c.s); Byeok(c, n, x.Key); if (s > .5f) { x.Key.b.Kkuk(.6f); x.Key.Eol(3); if (!x.Key.na) j.Hae(x.Key, 0, "차발"); } return; }
                var ab = b - a; ab.y = 0; float L = ab.magnitude; if (L < .08f || c.s < .15f) continue; var u = ab / L; var p0 = c.p - a; p0.y = 0; float al = Vector3.Dot(p0, u), si = Vector3.Dot(p0, Vector3.Cross(Vector3.up, u)), so = si - Vector3.Dot(c.F * c.s * dt, Vector3.Cross(Vector3.up, u)); if (al > .03f && al < L - .03f && si * so <= 0 && !c.garang) { c.garang = true; garN++; var e = x.Key; if (e.na) { me.gar = 1; na.Eol(3); itda.Add((.5f, () => na.Eol(2))); bol = 1.4f; } else { e.Eol(3); e.b.Kkuk(.9f); } j.Hae(e.na ? j.Malae() : e, 1, "차가랑이"); }
            }
        }

        // ── 한 장 ──
        // 차가 hY 쪽을 볼 때 옆에 쪼그려 앉을 자리. 몸은 차 오른쪽에서 차를 봄
        Vector3 Kk(Ae e, Vector3 c, float hY) => c - Quaternion.Euler(0, hY - 97, 0) * Mu; static void Mombo(Ae e, float hY) => e.Yaw(e.P + Quaternion.Euler(0, hY - 97, 0) * Vector3.forward);
        // 서 있는 차를 집으러 갈 땐 앞뒤 중에 가까운 쪽으로
        float Jipjjok(Ae e, Ca c) { var y = Quaternion.LookRotation(Vector3.ProjectOnPlane(c.r * Vector3.forward, Vector3.up) + Vector3.forward * .0001f).eulerAngles.y; return e.Far(Kk(e, c.p, y)) < e.Far(Kk(e, c.p, y + 180)) ? y : y + 180; }
        public override void Haru()
        {
            t += dt; for (int i = itda.Count - 1; i >= 0; i--) { var q = itda[i]; q.t -= dt; itda[i] = q; if (q.t <= 0) { itda.RemoveAt(i); q.go(); } } if (daeT < 9) daeT += dt; if (bol > 0 && (bol -= dt) <= 0) { na.Eol(0); foreach (var x in sok) x.Key.Eol(0); } var g = j.geot; bool geo = g.sqrMagnitude > .04f; bool jw = mak == 1 ? Mathf.PerlinNoise(T * 1.3f, 3) > .5f : botOn ? botJwi : Sonnol.Jwi;
            foreach (var c in cha) { if (c.st == 1) { Gulleo(c); Balchae(c); } else if (c.st == 2) Gang(c); else if (c.st == 3) Seom(c); } Bakchi();
            // 화면에서 간 만큼 바닥에서도. 위아래는 눕혀 보이니 조금만 더
            float N = j.Nopi(me.h); var d = R_ * (j.gan.x * N) + F_ * (j.gan.y * N * 1.25f); idle = j.gan.sqrMagnitude > 1e-7f || jw ? 0 : idle + dt; Kam();
            switch (k)
            {
                case K.Anj:
                    if (geo && !me.jwi) { Geotgi(); break; } na.b.gal = Vector3.zero; na.b.bo = yK; bool was = me.jwi; if (t < .30f) { me.h = C0; me.lift = 1; break; } Gamgi(me, d, jw); if (!me.jwi) { var q = me.h - C0; q.y = 0; if (q.magnitude > .075f) me.h = C0 + q * (Mathf.MoveTowards(q.magnitude, .075f, dt * 1.2f) / q.magnitude) + Vector3.up * (me.h.y - C0.y); if (idle > .7f) me.h = Vector3.Lerp(me.h, C0, Ex(2, dt)); }
                    na.bora = me.h + Vector3.up * .02f; na.Pyo(me.jwi && me.gam > .25f ? me.gam > .93f ? "him" : "jip" : null, .15f); if (idle > 4.2f) { me.ta += dt; if (me.ta > 2.6f) { me.ta = 0; idle = 0; } } else me.ta = 0;
                    if (was && !jw) { if (me.gam > .07f) { me.nae = 0; su++; if (me.gam > .2f) haem = haem || su > 1; Ssoda(me); na.Pyo(null); na.Eol(0); stopT = 0; dolju = false; K_(K.Dal); } else { me.jwi = false; me.gam = 0; } } break;
                case K.Dal:
                    na.b.bo = yK; na.bora = me.gar > .3f ? na.P - na.T.forward * .1f : nae_.p + Vector3.up * .03f; if (geo && t > .20f) { Geotgi(); break; }
                    { var q = nae_.p - me.h; q.y = 0; if (dolju && nae_.st == 1 && (nae_.p - C0).magnitude < .21f) { Jabat(); break; } } if (nae_.Meom) stopT += dt; else stopT = 0; if (stopT > (nae_.Dwi ? .75f : .30f) && !Gajyeooni()) { var q = nae_.p - C0; q.y = 0; var lq = na.T.InverseTransformPoint(nae_.p); if (lq.x is > -.12f and < .27f && lq.z is > .15f and < .37f && Mathf.Abs(nae_.p.y - C0.y) < .05f) { me.h = nae_.p; me.yaw = nae_.yaw; Jipda(); } else Gareo(); } break;
                case K.Jap:
                    // 손이 차에 닿으면 집음
                    na.b.gal = Vector3.zero; na.bora = nae_.p; Mombo(na, jY); if (nae_.st != 0) { me.h = nae_.p; if (t > .26f) { Kkeutsil(me, out var a, out var b); if (((a + b) / 2 - nae_.p).magnitude < .035f || t > .50f) { nae_.st = 0; me.c = nae_; me.cha = true; me.bat = false; me.lift = 0; me.yaw = nae_.yaw; me.tt = 0; j.Snd("tok", nae_.p, .16f, 2.1f); jiT = 0; } } }
                    else { jiT += dt; me.lift = Mathf.MoveTowards(me.lift, 1, dt / .12f); if (jiT > .16f) { if (geo) { Geotgi(); break; } var q = na.P - na.home; q.y = 0; if (sonBal) { sonBal = false; Jari_(na.P, j.cam.yaw); Gugyeongjari(); Anj_(); } else if (q.magnitude > .12f) { K_(K.Do); na.v = 2.6f; na.meot = .07f; na.gada = na.home; na.Jit("차 들고", (q2, d2) => Deun(me, q2, d2), .22f, true); } else { Anj_(); me.yaw = isDae ? Quaternion.LookRotation(dF).eulerAngles.y : ya; } } } break;
                case K.Ga:
                    na.bora = nae_.p; if (geo) { Geotgi(); break; } if (!nae_.Meom && nae_.st != 0) { if (na.gada != null) na.gada = Kk(na, nae_.p, jY); } else if (na.gada == null || t > 3.2f) { Jipda(); break; } break;
                case K.Do:
                    na.bora = null; if (geo) { Geotgi(); break; } if (na.gada == null || t > 3.5f) { if (t > 3.5f) { Jari_(na.P, j.cam.yaw); Gugyeongjari(); } na.gada = null; Anj_(); me.yaw = isDae ? Quaternion.LookRotation(dF).eulerAngles.y : ya; } break;
                case K.Geot:
                    j.Geotda(1.9f, 30); seon = geo ? 0 : seon + dt; na.bora = me.cha ? null : nae_.p + Vector3.up * .02f; if (geo) geoT += dt; if (me.cha) { if (seon > .26f) { Jari_(na.P, j.cam.yaw); Gugyeongjari(); Anj_(); } break; }
                    { var q = nae_.p - na.P; q.y = 0; if (geoT > .15f && q.magnitude < .46f && (nae_.Meom || nae_.st == 1 && nae_.s < .5f) || jw && nae_.Meom && q.magnitude < .46f) { sonBal = true; nae_.st = 3; nae_.s = 0; nae_.eng = 0; Gareo(); } else if (nae_.Meom && seon > (jw ? 0 : 1.0f)) { sonBal = true; Gareo(); } } break;
            }
            foreach (var e in ae) if (!e.na) Ae_(e, sok[e]); j.last = $"뒤로차 {su}번 쏨, 점프 {jeomp}번(제일 멀리 {meolli * 100:0}cm), 박기 {bak}번, 뒤집힘 {dwi}번, 가랑이 {garN}번, 손 틈 {bt * 1000:0}mm";
        }
        float jY, jiT, bt; bool sonBal;
        void Geotgi() { K_(K.Geot); na.gada = null; seon = geoT = 0; na.Pyo(null); na.Eol(0); me.jwi = false; me.gam = 0; me.bat = false; j.KamKkeut(); if (me.cha) na.Jit("차 들고", (q, d) => Deun(me, q, d), .24f, true); else na.Jit("그냥 걷기", (q, d) => { q.Nwa(); }, .24f, true); }
        void Gareo() { K_(K.Ga); jY = Jipjjok(na, nae_); na.v = 2.7f; na.meot = .09f; na.gada = Kk(na, nae_.p, jY); na.Jit("그냥 걷기", (q, d) => { q.Nwa(); }, .22f, true); }
        void Jipda() { if (k != K.Dal) { } else jY = ya; na.gada = null; na.b.gal = Vector3.zero; K_(K.Jap); me.bat = true; me.cha = false; me.h = nae_.p; me.yaw = nae_.yaw; me.nae = 9; if (na.jit != "차 앉기") { na.Jit("차 앉기", (q, d) => Anja(me, q, d), .22f, true); } }
        // 애가 굴려 준 차를 손으로 받음
        void Jabat() { var h = nae_.p; nae_.st = 0; nae_.eng = 0; nae_.s = 0; me.c = nae_; me.cha = true; me.h = h; me.lift = 0; me.jwi = false; me.gam = 0; me.nae = 9; me.yaw = Mathf.LerpAngle(nae_.yaw, nae_.yaw, 1); j.Snd("teok", h, .22f, 1.6f); na.b.Kkuk(-.5f); na.Eol(2); bol = .8f; dolju = false; K_(K.Anj); t = .31f; idle = 0; me.yaw = isDae ? Quaternion.LookRotation(dF).eulerAngles.y : ya; }

        // ── 카메라 ── 앉아 있을 땐 차랑 얼굴이 같이. 차가 달리면 낮게 따라가고, 주우러 갈 땐 조금 물러남
        void Kam()
        {
            if (k == K.Geot) return; var p = C0 - F_ * 1.26f - R_ * .50f + Vector3.up * .82f; var l = C0 + F_ * .12f - R_ * .27f + Vector3.up * .215f; float fov = 36, hz = 1.9f; if (k == K.Anj && me.ta > .1f && me.ta < 2.2f) { l += Vector3.up * .10f; fov = 37; hz = 1.4f; } if (k == K.Anj && me.jwi) { fov = 36 - 6 * S(me.gam * 1.4f); l = Vector3.Lerp(l, C0 + F_ * .13f - R_ * .24f + Vector3.up * .19f, S(me.gam * 1.4f)); }
            if (k == K.Dal) { var q = nae_.p - C0; q.y = 0; float a = S((q.magnitude - .30f) / .9f) * .92f; var c = nae_.p; c.y = floor; p += (F_ * .32f - R_ * .02f + Vector3.up * .14f) * S(a * 1.6f) + R_ * Vector3.Dot(q, R_) * .20f * a; l = Vector3.Lerp(l, c + Vector3.up * (nae_.Meom || nae_.st == 0 ? .17f : .09f), a); float far = Vector3.Distance(p, l); fov = Mathf.Lerp(fov, Mathf.Clamp(2 * Mathf.Atan((nae_.Meom || nae_.st == 0 ? .46f : .27f) / far) * Mathf.Rad2Deg, 15, 40), a); hz = Mathf.Lerp(1.7f, 2.3f, a); }
            // 딴 애가 주워다 굴려 주는 동안은 물러나서 다 같이 보임
            if (k == K.Dal && dolju) { var c = Vector3.Lerp(C0, nae_.p, .5f); c.y = floor; p = c - F_ * 1.62f - R_ * .34f + Vector3.up * .98f; l = c + F_ * .05f + Vector3.up * .22f; fov = 36; hz = 1.5f; }
            if (k is K.Ga or K.Do || k == K.Jap && (na.P - na.home).magnitude > .5f) { var c = k == K.Do ? Vector3.Lerp(na.P, na.home, .35f) : Vector3.Lerp(na.P, nae_.p, .5f); c.y = floor; p = c - F_ * 1.75f + Vector3.up * .80f; l = c + Vector3.up * .36f; fov = 38; hz = 1.35f; } j.Kamera(j.Teulan(p), l, fov, hz);
        }

        // ── 애들 ──
        bool Gajyeooni() { foreach (var x in sok.Values) if (x.dan is 5 or 6) return true; if (dolju || sok.Count == 0) return false; var d = nae_.p - C0; d.y = 0; if (d.magnitude < .85f) return false; Ae o = null; float b = d.magnitude - .30f; foreach (var x in sok) { if (x.Value.dan != 0) continue; float l = x.Key.Far(nae_.p); if (l < b) { b = l; o = x.Key; } } if (o == null) return false; dolju = true; var s = sok[o]; s.dan = 5; s.t = 0; o.v = 2.3f; o.meot = .08f; Dolligi_(o, s); o.Jit("차 주우러", (q, dt2) => { q.Nwa(); }, .25f, true); return true; }
        // 아직 가는 중인지. 딴 애한테 막혀 코앞에서 서 있으면 다 온 걸로 침
        static bool Ajik(Ae e, Sok s) => e.gada is Vector3 g && s.t < 3 && (s.t < .35f || e.Far(g) > .19f || e.b.gal.magnitude > .4f);
        // 내 차를 굴려 줄 자리. 점프대 뒤통수에 안 박게 비킴
        void Dolligi_(Ae e, Sok s) { s.C = nae_.p; s.hY = Quaternion.LookRotation(new Vector3(C0.x - s.C.x, 0, C0.z - s.C.z)).eulerAngles.y; e.gada = Kk(e, s.C, s.hY); }
        bool Makhim(Vector3 a, Vector3 b) { if (!isDae) return false; for (float u = 0; u < 1; u += .06f) { var q = Vector3.Lerp(a, b, u) - (dpT + dF * Dl / 2); q.y = 0; if (q.magnitude < .112f) return true; } return false; }

        void Ae_(Ae e, Sok s)
        {
            s.t += dt; var m = s.m; if (e.jit == "차 구경" && !e.b.Tteo) foreach (var c in cha) if (c.st == 1 && c.s > .55f) { var q = e.P - c.p; q.y = 0; float l = q.magnitude, a = Vector3.Dot(q, c.F); if (l < .10f + c.s * .16f && a > 0 && Vector3.Cross(q, c.F).magnitude < .13f) { e.b.Ttwio(1.75f); e.Eol(3); bol = Mathf.Max(bol, .8f); break; } }      // 차가 발로 오면 폴짝
            switch (s.dan)
            {
                case 0:
                    e.bora = k == K.Anj && !me.jwi ? na.m.Head * .35f + me.h * .65f : (nae_.st == 0 ? me.h : nae_.p) + Vector3.up * .03f; if (e.gada == null && !e.Bikyeo(.40f)) { if (e.Far(s.jari) > .40f && s.t > .5f) { e.v = 1.8f; e.gada = s.jari; e.Jit("차 걷기", (q, d2) => q.Nwa(), .25f); } else { e.Yaw(Vector3.Lerp(C0, dpT == Vector3.zero ? C0 : C0 + F_ * .5f, .5f) - F_ * .25f); if (e.jit != "차 구경") Bogi(e); } } else if (e.jit != "차 걷기") e.Jit("차 걷기", (q, d2) => q.Nwa(), .25f);
                    // 맞은편에 앉을 애 고르기. 처음은 덕배
                    if (mat == null && T > (su == 0 ? 5.5f : 2.5f) && e.Beon == matB % 4 && matOk()) { mat = e; s.pan = 0; if (s.c == null) s.c = Mandeul(e.Beon is 0 or 3 ? 2 : 1, e); s.c.st = 0; m.c = s.c; m.cha = true; Gaja(e, s); j.Hae(e, 1, "차하자"); } break;
                case 1: e.bora = null; if (!Ajik(e, s)) { e.gada = null; s.dan = 2; s.t = 0; s.nol = false; s.sse = -1; m.h = s.C; m.yaw = s.hY; m.lift = 1; m.cha = true; m.c = s.c; m.nae = 9; m.jwi = false; m.gam = 0; e.Jit("차 마주", (q, d2) => Anja(m, q, d2), .30f, true); } break;
                case 2:
                    // 내가 누르면 따라 누르고, 내가 끄는 만큼 끎. 놓으면 바로 따라 놓음
                    Mombo(e, s.hY); e.bora = me.jwi || k == K.Dal ? me.h : na.m.Head; if (s.t < .35f) break; var B = Quaternion.Euler(0, s.hY, 0) * Vector3.back; if (k == K.Anj) { bool ju = me.jwi; var to = s.C + B * (Mathf.Min(1.06f, me.gam * .96f + .04f * Mathf.Sin(T * 3)) * Gil_ * (ju ? 1 : 0)); if (ju && !m.jwi) { m.h = s.C; } var dv = to - m.h; dv.y = 0; Gamgi(m, Vector3.ClampMagnitude(dv, .9f * dt), ju); if (!ju && m.jwi) { m.jwi = false; m.gam = 0; } s.sse = -1; e.Pyo(m.gam > .6f ? "him" : null, .15f); }
                    else if (k == K.Dal && nae_.st == 1 && m.jwi && s.sse < 0) { s.sse = R(.02f, .07f); }
                    if (s.sse >= 0 && (s.sse -= dt) < 0) { Gyeonyang(e, s); Ssoda(m); e.Pyo(null); s.dan = 3; s.t = 0; s.pan++; } else if (k != K.Anj && !m.jwi) Gamgi(m, Vector3.zero, false); break;
                case 3: e.bora = s.c.p; if (s.c.Meom && s.t > 1.0f && (nae_.Meom || nae_.st == 0) && s.c.nol > .5f) { if (s.pan >= 2 && R(0, 1) < .75f || s.pan > 3) { mat = null; matB += R(0, 1) < .5f ? 1 : 2; s.dan = 4; } else s.dan = 4; s.t = 0; s.hY = Jipjjok(e, s.c); if (e.Far(Kk(e, s.c.p, s.hY)) < .09f) { e.gada = null; } else { e.v = 2.1f; e.meot = .08f; e.gada = Kk(e, s.c.p, s.hY); e.Jit("차 주우러", (q2, d2) => q2.Nwa(), .25f, true); } s.nol = false; } break;
                case 4:
                    e.bora = s.c.p; if (Ajik(e, s)) break; e.gada = null; if (Jipgi(e, s, s.c)) { if (mat == e) Gaja(e, s); else { s.dan = 0; s.t = 0; s.c.g.gameObject.SetActive(false); m.c = null; m.cha = false; e.gada = s.jari; e.v = 1.8f; e.Jit("차 걷기", (q, d2) => q.Nwa(), .25f, true); s.c.st = 3; cha.Remove(s.c); Destroy(s.c.g.gameObject); s.c = null; } } break;
                case 5:
                    e.bora = nae_.p; if (nae_.st == 0 && me.cha) { s.dan = 0; s.t = 0; m.bat = m.cha = false; m.c = null; break; } if (Ajik(e, s)) break; e.gada = null; if (Jipgi(e, s, nae_)) { s.dan = 6; s.t = 0; s.X = C0; for (float x = 0; x < .20f; x += .04f) if (!Makhim(s.C, C0 - R_ * x)) { s.X = C0 - R_ * x; break; } else if (!Makhim(s.C, C0 + R_ * x * .5f)) { s.X = C0 + R_ * x * .5f; break; } s.hY = Quaternion.LookRotation(new Vector3(s.X.x - s.C.x, 0, s.X.z - s.C.z)).eulerAngles.y; } break;
                case 6:
                    e.bora = s.t < .25f ? na.m.Head : m.h; Mombo(e, s.hY); float D = Vector3.Distance(new Vector3(s.C.x, 0, s.C.z), new Vector3(C0.x, 0, C0.z)); if (s.t < .28f) { m.h = Vector3.MoveTowards(m.h, s.C, dt * 1.2f); m.yaw = Mathf.MoveTowardsAngle(m.yaw, s.hY, dt * 700); m.lift = Mathf.MoveTowards(m.lift, .6f, dt * 6); s.sse = Mathf.Min(1, Geuneun(D + .10f)); break; }
                    { float ggeul = S((s.t - .28f) / .34f) * s.sse * Gil_; var to = s.C - Quaternion.Euler(0, s.hY, 0) * Vector3.forward * ggeul; var dv = to - m.h; dv.y = 0; Gamgi(m, dv, true); m.yaw = s.hY; if (s.t > .66f) { m.yaw = Quaternion.LookRotation(new Vector3(s.X.x - m.h.x, 0, s.X.z - m.h.z)).eulerAngles.y; m.gam = Mathf.Max(m.gam, s.sse); Ssoda(m); nae_.bi = 0; s.dan = 0; s.t = -.6f; j.Hae(e, 0, "차간다"); if (k == K.Dal) me.bat = false; } } break;
            }
        }
        int matB; bool matOk() => k is K.Anj or K.Dal && Badak(Mat_() + Vector3.up * .3f, floor) is var y && Mathf.Abs(y - floor) < .03f; Vector3 Mat_() => C0 + F_ * 1.16f - R_ * .42f;
        void Gaja(Ae e, Sok s) { s.dan = 1; s.t = 0; s.C = Mat_(); s.C.y = Badak(s.C + Vector3.up * .3f, floor); s.hY = Quaternion.LookRotation(new Vector3(C0.x - s.C.x, 0, C0.z - s.C.z)).eulerAngles.y; e.v = 2.0f; e.meot = .07f; e.gada = Kk(e, s.C, s.hY); e.Jit("차 들고", (q, d2) => Deun(s.m, q, d2), .25f, true); }
        // 그만큼 굴러가려면 얼마나 감나
        static float Geuneun(float d) { float a = .05f, b = 1; for (int i = 0; i < 12; i++) { float g = (a + b) / 2; if (Geori(g, 99, out _) < d) a = g; else b = g; } return b; }
        bool Jipgi(Ae e, Sok s, Ca c)
        {
            var m = s.m; if (!s.nol) { s.nol = true; s.t = 0; m.bat = true; m.cha = false; m.c = null; m.h = c.p; m.yaw = c.yaw; m.sg = 0; e.Jit("차 집기", (q, d2) => Anja(m, q, d2), .25f, true); } Mombo(e, s.hY); if (!m.cha) { m.h = c.p; if (s.t > .28f) { Kkeutsil(m, out var a, out var b); if (((a + b) / 2 - c.p).magnitude < .035f || s.t > .55f) { c.st = 0; c.eng = 0; m.c = c; m.cha = true; m.bat = false; m.lift = 0; j.Snd("tok", c.p, .12f, 2.1f); s.t = 0; } } return false; } m.lift = Mathf.MoveTowards(m.lift, 1, dt / .12f); if (s.t > .15f) { s.nol = false; return true; } return false;
        }
        // 내 차가 지나갈 길에서 만날 자리를 보고 겨눔
        void Gyeonyang(Ae e, Sok s)
        {
            var m = s.m; var A = nae_.p; var f = nae_.F; var B = m.h; float best = 9, al = Vector3.Angle(f, B - A); var X = A; if (al < 24) for (float x = .20f; x < 1.2f; x += .03f) { var q = A + f * x; Geori(Mathf.Max(.05f, nae_.eng), x, out float ta); Geori(Mathf.Max(.05f, m.gam), Vector3.Distance(q, B), out float tb); float o = Mathf.Abs(ta - tb); if (o < best) { best = o; X = q; } } if (best > 1) X = A; var d = X - B; d.y = 0; m.yaw = Quaternion.LookRotation(d).eulerAngles.y + R(-.8f, .8f);
        }

        // ── 뼈가 다 놓인 다음 ── 손에 든 차는 손끝에, 바닥에 누른 차는 바닥에
        public override void Late()
        {
            foreach (var x in bal) for (int i = 0; i < 2; i++) { var q = x.Key.b.Spot(Jase.Foot + i, new Vector3(0, -.05f, .035f)); x.Value[i] = q; } Butigi(me); foreach (var x in sok.Values) Butigi(x.m);
            if (isDae) { float u = S((daeT - .10f) / .42f); if (daeSon && daeT > .55f) { daeSon = false; } if (daeSon) { float o = 1 - Mathf.Pow(1 - Mathf.Clamp01((daeT - .10f) / .42f), 2.2f); if (daeT - dt < .12f && daeT >= .12f) j.Snd("sarak", dpT, .30f, .9f); dae.SetPositionAndRotation(Vector3.Lerp(dp0, dpT, o) + Vector3.up * .002f, Quaternion.LookRotation(dF) * Quaternion.Euler(0, -38 * (1 - o), 0)); dae.localScale = new Vector3(1, .25f + .75f * u, 1); } else { dae.SetPositionAndRotation(dpT + Vector3.up * .0008f, Quaternion.LookRotation(dF)); dae.localScale = Vector3.one; } }
            foreach (var c in cha)
            {
                var p = c.p; if (c.st == 2) p -= c.r * Vector3.up * Hc; c.g.SetPositionAndRotation(p, c.r); float ws = Mathf.Clamp(c.ws, -36, 36); c.dol -= ws * dt * Mathf.Rad2Deg; if (c.dol < -3600) c.dol += 3600; for (int i = 0; i < 4; i++) c.w[i].localRotation = Quaternion.Euler(c.dol, 0, 0);
                float v = c.st == 0 || c.st == 3 && c.eng <= 0 ? 0 : c.st == 1 ? Mathf.Clamp01(Mathf.Abs(c.s) / 2.2f) * (c.eng > 0 ? 1 : .55f) : Mathf.Clamp01(c.eng * 3) * .55f, far = 1 / (1 + .35f * Mathf.Max(0, Vector3.Distance(p, j.Lens.transform.position) - 1)); c.so.volume = Mathf.Lerp(c.so.volume, v * .34f * far, Ex(18, dt)); c.so.pitch = Mathf.Lerp(c.so.pitch, c.st == 1 ? .62f + .36f * Mathf.Abs(c.s) : 1.25f + .3f * c.eng, Ex(12, dt)); if (c.so.volume > .004f) { if (!c.so.isPlaying) c.so.Play(); } else if (c.so.isPlaying) c.so.Stop();
            }
        }
        void Butigi(Jip m)
        {
            if (m.cha || m.bat) Songarak(m, 1); else if (m.nae < .4f) Songarak(m, 1 - S(m.nae / .15f)); m.e.b.Sonba(0, out var c, out var z, out var n); Kkeutsil(m, out var a, out var b); var g = (a + b) / 2; var hq = Quaternion.LookRotation(z, n); if (m.cha || m.bat) { var off = Quaternion.Inverse(hq) * (g - c); m.off = m.off == Vector3.zero ? off : Vector3.Lerp(m.off, off, Ex(14, dt)); m.aL = Quaternion.Inverse(hq) * (b - a).normalized; if (m.e.na) bt = (a - b).magnitude; } if (!m.cha || m.c == null) return; var o = m.c; o.st = 0; o.ws = 0;
            var to = m.h + Vector3.up * (m.lift * .030f); var tr = Quaternion.Euler(m.tt > 0 ? -5 : -3 * m.gam, m.yaw, 0); float bu = 1 - S(m.lift); if (m.e.jit == "차 들고") { bu = 0; tr = Quaternion.LookRotation(z, -n + z * .0f); if (Vector3.Dot(tr * Vector3.up, Vector3.up) < 0) tr *= Quaternion.Euler(0, 0, 180); }
            else if (m.ta > 0) { float k = S(m.ta / .5f) * (1 - S((m.ta - 2.1f) / .5f)); bu *= 1 - k; o.ws = m.ta is > .7f and < 1.8f ? 20 * (1.8f - m.ta) : 0; }
            var hp = g - tr * Vector3.up * .0105f; o.p = Vector3.Lerp(hp, to, bu); o.r = Quaternion.Slerp(o.r, tr, Ex(m.jwi ? 60 : 22, dt)); o.gy = m.h.y; o.yaw = m.yaw;
        }

        // ── 시험 손 ── 잘하는 손은 곧게 끝까지 끌고 점프대랑 맞은편을 번갈아 겨눔. 서툰 손은 삐뚤빼뚤 덜 끎
        float mt, mg, ma; int mk; bool mgo; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            botOn = true; mt += dt; if (k != K.Anj || t < .35f) { if (botJwi) botJwi = false; mt = 0; mgo = false; if (k == K.Dal && su % 4 == 3 && t > .7f) { var q = nae_.p - na.P; go = new Vector2(Vector3.Dot(q, j.CamR), Vector3.Dot(q, j.CamF)).normalized; } else if (k == K.Geot && !me.cha) { var q = nae_.p - na.P; go = new Vector2(Vector3.Dot(q, j.CamR), Vector3.Dot(q, j.CamF)).normalized; } return; }
            if (!mgo) { if (mt < .45f) return; mgo = true; mt = 0; mg = Mathf.Lerp(R(.25f, .9f), R(.92f, 1.12f), skill); mk = su % 5; Ae o = mat; var to = mk == 4 ? na.P - F_ * .02f : mk % 2 == 0 && isDae || o == null || sok[o].dan != 2 ? isDae ? dpT + dF * .05f : C0 + F_ : sok[o].C; var q = to - me.h; ma = Mathf.Atan2(Vector3.Dot(q, R_), Vector3.Dot(q, F_)) + (1 - skill) * R(-.35f, .35f) + R(-.015f, .015f); botJwi = true; return; }
            float N = j.Nopi(me.h), T0 = Mathf.Lerp(.50f, .75f, skill), l = S(mt / T0) * mg * Gil_; var w = me.A - (R_ * Mathf.Sin(ma) + F_ * Mathf.Cos(ma)) * l - me.h; if (!me.jwi) return; mv = new Vector2(Vector3.Dot(w, R_) / N, Vector3.Dot(w, F_) / (N * 1.25f)); mv = Vector2.ClampMagnitude(mv, 1.6f * dt); if (mt > T0 + .14f) { botJwi = false; mgo = false; mt = -.2f; }
        }
    }
}
