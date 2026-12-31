using System.Collections.Generic;
using UnityEngine;

// 튀는 개구리. 쪼그려 앉아 꽁무니판을 누르고 아래로 끌면 코가 들림. 떼면 폴짝. 많이 끌수록 높고 짧게, 살짝이면 낮고 멀리. 너무 끌면 손가락이 미끄러져서 엉뚱한 데로 튐
// 앞에 놓은 뽑기 알 반쪽에 넣기, 딴 개구리 등에 올라타기. 덕배랑 지혜도 제 개구리를 꺼내 옆에서 튕기고, 덕배 것은 자꾸 내 개구리 등에 올라탐
public partial class Jangnan
{
    public class NolGae : Nol
    {
        const float G = 7f, Ka = .008f, TongH = .0242f, TongR = .0245f, Kkeul = .15f; static readonly Vector3 Up = Vector3.up; static readonly Color32[] Pan = { new Color32(108, 200, 26, 255), new Color32(20, 103, 216, 255), new Color32(255, 116, 16, 255) };
        static readonly Vector3 PanJ = new Vector3(0, .0017f, .0142f), Dwi = new Vector3(0, 0, .0165f);

        // ── 개구리 하나 ── c는 몸 한가운데. st 0 앉음, 1 손에 듦, 2 공중, 3 가라앉는 중, 4 통 안, 5 딴 개구리 등, 6 이마
        class Gg
        {
            public Transform root, pan; public Vector3 c, v, ap, dan; public Quaternion q = Quaternion.identity; public int st, tong; public float nul, kko, spin, t, floor, tteol, tteolT = 9; public Vector3 axis; public bool dwi, neom; public Gg mit, wi; public Ae ima; public float jip; public Vector3 jipP; public Quaternion jipQ;
            public Quaternion Yaw => Quaternion.LookRotation(-ap); public Vector3 Bal => new Vector3(c.x, floor, c.z);
            // 앉은 자리에 놓음
            public void Nwa(Vector3 at, Vector3 dir, float f) { floor = f; ap = dir; at.y = f; c = at + Up * Ka; q = Yaw; st = 0; kko = nul = 0; dwi = neom = false; v = Vector3.zero; }
            // 기운 채로 바닥에 닿을 때 가운데 높이
            public static float Nop(Quaternion q) => Mathf.Abs((q * Vector3.right).y) * .017f + Mathf.Abs((q * Up).y) * Ka + Mathf.Abs((q * Vector3.forward).y) * .017f;
            // 꽁무니를 누르면 뒷발을 딛고 코가 들림
            public Vector3 Root(out Quaternion r) { float w = tteolT < .5f ? tteol * Mathf.Exp(-tteolT * 11) * Mathf.Sin(tteolT * 62) : 0; r = q; if (st == 0) { r = Yaw * Quaternion.Euler(kko + w, 0, dwi ? 180 : 0); if (!dwi) return Bal + Yaw * Dwi - r * Dwi + Up * Mathf.Max(0, -w) * .0002f; } else if (w != 0) r = q * Quaternion.Euler(w, 0, w * .4f); return c - r * new Vector3(0, Ka, 0); }
            public Vector3 PanRoot => root.TransformPoint(PanJ); public Vector3 PanZ => pan.forward; public Vector3 PanY => pan.up;
            public void Geuri(float dt)
            {
                tteolT += dt; var p = Root(out var r); root.SetPositionAndRotation(p, r); float y0 = (r * PanJ).y + p.y - floor, b = -4; if (nul > 0) { float want = Mathf.Lerp(y0 + .001f, .0006f, nul); b = Mathf.Asin(Mathf.Clamp((y0 - want) / .0112f, -.9f, .95f)) * Mathf.Rad2Deg - kko; } else if (tteolT < .3f && st == 2) b = 18 * Mathf.Exp(-tteolT * 16) * Mathf.Sin(tteolT * 120); pan.localRotation = Quaternion.Euler(b, 0, 0);
            }
        }
        // ── 뽑기 알 반쪽 ── 밑이 둥글어서 건드리면 오뚝이처럼 까딱거림
        class Tong_ { public Transform t; public Vector3 p, v; public Chul x, z; public float hx, hz, floor; public bool son; public Gg an; public float jip; public Vector3 jipP; public Quaternion Q => Quaternion.Euler(x.x, 0, z.x); public void Cha_(Vector3 d, float k) { x.v += d.z * k; z.v -= d.x * k; } }

        // ── 개구리를 튕기는 애 ── 나도 덕배도 지혜도 똑같음. st -1 서 있음, 0 노림, 1 누름, 2 날아가는 걸 봄, 3 집으러 감, 4 옮김, 6 이마에 붙음
        class Sa
        {
            public Ae e; public Gg g; public Vector3 home, seat, ap, X, X0, z = Vector3.forward; public int st = -1; public float t, c, wait, jip, joy, sec, goal, him; public bool deulgo; public Vector3 a = new Vector3(.03f, 0, .02f); public float ma = .02f, jwi = .5f; public Transform ia, ib, th; public readonly Queue<(object o, Vector3 d)> il = new Queue<(object, Vector3)>(); public object jap; public Vector3 dest, off; public int beon;
            public float jjo, far; public Gg nam; public Vector3 real; public Vector2 bal; public float balT;
        }

        readonly List<Gg> gg = new List<Gg>(); Tong_ tong; Sa me; readonly List<Sa> sa = new List<Sa>(); readonly Dictionary<Ae, float> no = new Dictionary<Ae, float>(); Vector3 S0, R, F; float floor, seoT, hx = -.012f, hy = .022f, dist = .16f, ridge; bool anj, sseot, botJwi, eolHaen, imaHaen; int jeokN = -1, panT, tuk, gol, deung, tan, geo, eolN, dwiN, kan; Gg pa; bool pan; Vector3 dukJ; float imaT; Ae imaE; Vector3 ki; Material tongM;
        public override string Dan => me == null ? "" : me.st switch { -1 => "개구리들고", 0 => "개구리노림", 1 => "개구리누름", 2 => "개구리폴짝", 6 => "개구리얼굴", _ => "개구리집음" };
        public override bool Swim => me == null || me.st <= 0 || me.st == 3;
        bool Jwi => Sonnol.Jwi || botJwi || Jangnan.mak == 1 && Mathf.Repeat(Time.time, .9f) < .45f;

        static AudioClip Ttok => Sfx.New("개구리 톡", .16f, (x, r) => (((float)r.NextDouble() * 2 - 1) * .55f * Mathf.Exp(-x * 900) + Mathf.Sin(6.2832f * (1850 - 2600 * x) * x) * .42f * Mathf.Exp(-x * 95) + Mathf.Sin(6.2832f * 640 * x) * .30f * Mathf.Exp(-x * 46) + Mathf.Sin(6.2832f * 3400 * x) * .16f * Mathf.Exp(-x * 160)) * .8f);
        static AudioClip Tak => Sfx.New("개구리 탁", .10f, (x, r) => (((float)r.NextDouble() * 2 - 1) * .40f * Mathf.Exp(-x * 700) + Mathf.Sin(6.2832f * 1320 * x) * .38f * Mathf.Exp(-x * 120) + Mathf.Sin(6.2832f * 2470 * x) * .22f * Mathf.Exp(-x * 170)) * .8f);
        static AudioClip Dal => Sfx.New("뽑기 알 달그락", .30f, (x, r) => { float s = 0; for (int i = 0; i < 4; i++) { float q = x - new[] { 0, .055f, .105f, .165f }[i]; if (q < 0) continue; s += (Mathf.Sin(6.2832f * (910 + 60 * i) * q) * .42f + Mathf.Sin(6.2832f * 2140 * q) * .24f) * Mathf.Exp(-q * 105) * new[] { 1, .6f, .38f, .2f }[i]; } return s * .85f; });
        static AudioClip Geurk => Sfx.New("꽁무니 긁힘", .03f, (x, r) => (((float)r.NextDouble() * 2 - 1) * .3f * Mathf.Exp(-x * 500) + Mathf.Sin(6.2832f * 1500 * x) * .25f * Mathf.Exp(-x * 260)) * .7f);

        static float RR(float c) => Mathf.Lerp(.315f, .055f, Mathf.Clamp01(c)); static float HH(float c) => Mathf.Lerp(.075f, .20f, Mathf.Clamp01(c)); static float Cc(float r) => Mathf.InverseLerp(.315f, .055f, r);
        Gg Mandeul(int k) { var g = new Gg { root = j.Mul("gga" + k), floor = floor }; g.pan = j.Mul("ggt", g.root); g.pan.localPosition = PanJ; var r = g.pan.GetComponent<MeshRenderer>(); r.sharedMaterial = Saek(r.sharedMaterial, Pan[k]); g.root.name = "개구리 " + k; gg.Add(g); return g; }
        Sa Saram(Ae e, Gg g)
        {
            var s = new Sa { e = e, g = g, c = .3f }; foreach (var x in e.T.GetComponentsInChildren<Transform>(true)) { if (x.name == "IdxAL") s.ia = x; if (x.name == "IdxBL") s.ib = x; if (x.name == "ThumbL") s.th = x; } sa.Add(s); s.z = e.T.forward; return s;
        }

        public override void Sijak()
        {
            floor = na.P.y; tong = new Tong_ { t = j.Mul("aal1"), floor = floor }; var r = tong.t.GetComponent<MeshRenderer>(); r.sharedMaterial = Saek(r.sharedMaterial, new Color32(255, 205, 60, 255)); me = Saram(na, Mandeul(0)); Tam(me.g); Deulgi(me); j.Snd("rustle", na.P, .3f, 1.5f); seoT = .2f;
            foreach (var e in ae) { if (e.na) continue; no[e] = R_(0, 2f); if (e.Beon < 2) { var s = Saram(e, Mandeul(e.Beon + 1)); Deulgi(s); } e.Eol(0); }
        }
        static float R_(float a, float b) => Random.Range(a, b);
        public override void Kkeut() { pa = null; foreach (var g in gg) if (g.root) Destroy(g.root.gameObject); gg.Clear(); if (tong != null && tong.t) Destroy(tong.t.gameObject); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); e.Eol(0); e.b.Nwa(); } sa.Clear(); j.KamKkeut(); }

        void Tam(Gg g) { if (g.wi != null) Naeryeo(g.wi); g.st = 4; g.mit = null; tong.an = g; g.t = 0; g.kko = g.nul = 0; g.neom = false; }
        void Naeryeo(Gg w) { Ttejo(w); w.st = 2; w.t = 0; w.v = Vector3.zero; w.spin = 0; w.axis = Vector3.right; foreach (var s in sa) if (s.g == w && s.st == 0) { s.st = 2; s.t = 0; s.sec = 0; } }
        void Ttejo(Gg g) { if (g.mit != null) { g.mit.wi = null; g.mit = null; } if (tong.an == g) tong.an = null; }
        // 서서 들고 있음. 통에 개구리를 넣어 듦
        void Deulgi(Sa s)
        {
            s.st = -1; s.t = 0; s.jjo = 0; s.il.Clear(); s.joy = 0; if (s == me) { if (pan || pa != null) { if (pa != null) { if (pa.wi != null) Naeryeo(pa.wi); gg.Remove(pa); Destroy(pa.root.gameObject); pa = null; pan = false; } else Deungkkeut(); } if (s.g.st != 4) Tam(s.g); tong.son = true; tong.jip = 0; tong.jipP = tong.t.position; s.jap = tong; s.off = TongOff(s); anj = false; } else { Ttejo(s.g); if (s.g.wi != null) Naeryeo(s.g.wi); Jip(s, s.g); }
            s.e.Jit("개구리 들기", (q, d) => { q.Eong(0, -.010f, 0); q.Deung(5, 0, 0); s.X = s.e.L(.115f, .60f + q.Bak * .006f, .275f); Oreun(s, q, 0); }, .28f);
        }
        void Jip(Sa s, Gg g) { Ttejo(g); if (g.wi != null) Naeryeo(g.wi); g.st = 1; g.jip = 0; g.jipP = g.c; g.jipQ = g.q; g.kko = g.nul = 0; s.jap = g; s.off = -Up * .002f; }
        Vector3 TongOff(Sa s) { var d = s.e.P - tong.p; d.y = 0; return -(d.sqrMagnitude > .001f ? d.normalized : -s.e.T.forward) * .021f - Up * .006f; }

        // ── 자리 잡기 ── 카메라 오른쪽으로 튀게. 막힌 데면 조금씩 돌려 봄
        void Anja()
        {
            float y0 = j.Lens.transform.eulerAngles.y; int mask = ~(1 << 2 | 1 << 4); floor = na.P.y; foreach (float d in new[] { 0f, 30, -30, 60, -60, 90, -90, 130, -130, 180 })
            {
                var q = Quaternion.Euler(0, y0 + d, 0); R = q * Vector3.right; F = q * Vector3.forward; var fw = R * .80f - F * .60f; S0 = na.P + fw * .250f - (R * .6f + F * .8f) * .045f; var a = na.P + Up * .25f; bool mak = Physics.Linecast(a, S0 + R * .42f + Up * .05f, mask, QueryTriggerInteraction.Ignore) || Physics.Linecast(S0 + Up * .04f, S0 + R * .42f + Up * .04f, mask, QueryTriggerInteraction.Ignore) || Physics.Linecast(na.P + Up * .5f, S0 + R * .15f - F * 1.0f + Up * .55f, mask, QueryTriggerInteraction.Ignore); if (!mak) break;
            }
            floor = Badak(S0 + Up * .4f, na.P.y); if (Mathf.Abs(floor - na.P.y) > .06f) floor = na.P.y; S0.y = floor; anj = true; na.b.bo = Mathf.Atan2((R * .8f - F * .6f).x, (R * .8f - F * .6f).z) * Mathf.Rad2Deg; me.home = S0; me.ap = R; me.seat = na.P; me.st = 4; me.t = 0; me.sec = .62f; me.X0 = me.X; me.dest = TongJ(dist); me.il.Clear(); me.il.Enqueue((me.g, S0)); na.Jit("개구리 앉음", (q, d) => Mom(me, q, d), .42f); hx = -.012f; hy = .022f;
            foreach (var e in ae) { if (e.na) continue; var w = j.Teulan(Jari(e)); e.v = e.Beon == 0 ? 2.3f : 1.6f; e.meot = .07f; no[e] = 0; if (e.Far(w) > .10f) { var s = Nuga(e); if (s != null && s.st >= 0) Deulgi(s); else if (s == null) e.Seo("개구리 옴"); e.gada = w; } }
        }
        static readonly Vector2[] ja = { new Vector2(.40f, .77f), new Vector2(.83f, .25f), new Vector2(1.14f, .54f), new Vector2(-.30f, .88f) }; Vector3 Jari(Ae e) => S0 + R * ja[e.Beon].x + F * ja[e.Beon].y; Vector3 TongJ(float d) => S0 + R * d + Up * TongH; Sa Nuga(Ae e) { foreach (var s in sa) if (s.e == e) return s; return null; }

        // 표정은 한 박자만 짓고 풂
        readonly Dictionary<Ae, float> pyo = new Dictionary<Ae, float>(); void Eo(Ae e, int k) { e.Eol(k); pyo[e] = 1.6f; }
        public override void Haru()
        {
            bool go = j.geot.sqrMagnitude > .05f; seoT = go ? 0 : seoT + dt; if (go && anj && me.st != 6) { foreach (var g in gg) if (g == me.g && g.st == 2) g.st = 3; Deulgi(me); na.Pyo(null); na.Eol(0); j.KamKkeut(); }
            if (!anj) { j.Geotda(1.6f, 34); na.bora = null; if (seoT > .38f && na.b.Vel.magnitude < .25f && !na.b.Tteo) Anja(); } else { na.b.gal = Vector3.zero; Kam(); }
            foreach (var e in ae) if (pyo.TryGetValue(e, out float p) && p > 0 && !(e.na && me.st == 6)) { pyo[e] = p - dt; if (p <= dt) e.Eol(0); } for (int i = 0; i < gg.Count; i++) Umjik(gg[i]); Tong(); foreach (var s in sa) Saram_(s); foreach (var e in ae) if (!e.na) Chingu(e); int n = tuk + gol * 100 + deung * 7919 + tan * 13331 + eolN * 104729; if (n != jeokN) { jeokN = n; j.last = $"개구리 {tuk}번 튕김, 통에 {gol}번, 등에 {deung}번(내 등에 {tan}번, 같이 날림 {geo}번), 뒤집힘 {dwiN}번, 얼굴 {eolN}번"; }
        }
        // 낮게 옆에서. 현우 이마로 날아갈 땐 그쪽까지, 좋아할 땐 얼굴이 다 들어오게
        void Kam() { bool hw = imaE != null || me.g.st == 2 && me.g.ima != null && !me.g.ima.na, nop = me.joy > 0 || me.st == 6; var c = S0 + R * .14f; j.Kamera(c - F * .80f + Up * .57f, c + F * .10f + (hw ? R * .30f + Up * .36f : Up * (nop ? .265f : .195f)), hw ? 50 : nop ? 49 : 46, T < 3 ? 1.9f : hw ? 1.7f : 1.2f); }

        // ── 손 하는 일 ──
        void Saram_(Sa s)
        {
            s.t += dt; var e = s.e; bool nae = s == me; if (nae && !anj) return; if (!nae && s.st < 0) { if (e.gada == null && anj && e.Far(j.Teulan(Jari(e))) < .16f && Deul(e)) Anja_(s); return; } if (!nae) e.b.gal = e.gada == null ? Vector3.zero : e.b.gal; var g = s.g;
            // 쪼그린 채로 물건 쪽으로 다가갔다 돌아옴
            { var to = s.seat; if (s.st is 3 or 4 && s.t < 9) { var o = s.X - e.L(.10f, 0, .30f); o.y = 0; var w = e.P + o; w.y = s.seat.y; to = s.seat + Vector3.ClampMagnitude(w - s.seat, nae ? .24f : .38f); if (s.st == 4 && s.jap == (object)g) to = s.seat; if (e.Beon == 0 && !nae) { float x = Vector3.Dot(to - S0, R); if (x < .26f) to += R * (.26f - x); } } var d = to - e.P; d.y = 0; var want = d.magnitude < .012f ? Vector3.zero : Vector3.ClampMagnitude(d * 8, .62f); e.b.Millim(want - Vector3.ProjectOnPlane(e.b.Vel, Up) + want.normalized * Mathf.Min(13 * dt, want.magnitude)); }
            if (nae) Naeson(s); else if (s.st == 0) { s.wait -= dt; if (pan && e.Beon == 0) s.wait = 2; if ((g.Bal - s.home).magnitude > .05f && g.wi == null && me.st is not (3 or 4)) { Chiwo(s); return; } e.bora = s.wait < .4f ? g.c : me.g.c; s.X = Vector3.Lerp(s.X, Kkong(g, .3f) + Up * (.022f + .006f * Mathf.Sin(T * 3 + e.seed)) - s.ap * .004f, Ex(12, dt)); if (s.wait < 0 && Gyeonyang(s)) { s.st = 1; s.t = 0; s.c = 0; s.joy = 0; } } else if (s.st == 1) { s.c = s.goal * S((s.t - .08f) / .22f); Nulleo(s); if (s.t > .36f) Twit(s); }
            if (s.st == 2) { e.bora = g.c; s.X = Vector3.Lerp(s.X, s.home + Up * (.085f + .03f * s.joy) - s.ap * .05f, Ex(9, dt)); bool da = g.st is 0 or 4 or 5 && s.t > .5f && (nae || g.mit != me.g); if (s.joy > 0) s.joy = Mathf.Max(0, s.joy - dt * 1.5f); if (da) { s.sec += dt; if (s.sec > (g.st is 4 or 5 ? nae ? .95f : 1.7f : g.dwi ? .55f : .22f) || nae && Jwi && s.sec > .3f && !sseot) if (nae || me.st is not (3 or 4) && me.g.st != 4) Chiwo(s); } if (s.t > 4 && g.st is 2 or 3) { g.st = 0; Chiwo(s); } }
            else if (s.st == 3)
            {
                object o = s.jap; var at = Jip0(s, o); float u = S(s.t / s.sec); s.X = Vector3.Lerp(s.X0, at, u) + Up * (.030f * Mathf.Sin(u * Mathf.PI)); e.bora = at; if (s.t >= s.sec && (e.b.Dam(0) > .9f && (s.real - at).magnitude < .035f || s.t > s.sec + .45f)) { s.st = 4; s.t = 0; s.X0 = s.X; s.sec = Mathf.Clamp(Vector3.Distance(at, s.dest) * 1.1f + .16f, .22f, .50f); if (o is Gg h) { Jip(s, h); if (nae || h.floor != floor) h.floor = floor; } else { tong.son = true; tong.jip = 0; tong.jipP = tong.p; s.off = TongOff(s); } j.Snd(Tak, at, .10f, 1.35f); }
            }
            else if (s.st == 4)
            {
                float u = S(s.t / s.sec); var to = s.dest - s.off + (s.jap is Gg ? Up * Ka : Vector3.zero); s.X = Vector3.Lerp(s.X0, to, u) + Up * (.055f * Mathf.Sin(u * Mathf.PI)); e.bora = s.X; if (s.jap is Gg h) h.dan = s.ap; if (s.t >= s.sec && ((s.real - to).magnitude < .02f || s.t > s.sec + .35f)) { Noki(s); Daeum(s); }
            }
            else if (s.st == 6) Eolgul(s);
        }
        bool Deul(Ae e) => e.b.Vel.magnitude < .3f && !e.b.Tteo;
        // 애들이 쪼그려 앉아 제 개구리를 꺼내 놓음
        void Anja_(Sa s) { var e = s.e; var d = S0 + R * .12f - e.P; d.y = 0; d.Normalize(); e.b.bo = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; s.seat = e.P; s.home = e.P + d * .250f + Vector3.Cross(Up, d) * .05f; s.home.y = floor; s.ap = (S0 - s.home).normalized; s.ap.y = 0; s.st = 4; s.t = 0; s.sec = .7f; s.X0 = s.X; s.dest = s.home; s.wait = R_(2.2f, 4); e.Jit("개구리 앉음", (q, d2) => Mom(s, q, d2), .45f); }

        // 다음 할 일. 없으면 다시 노림
        void Daeum(Sa s) { if (s.il.Count == 0) { s.st = 0; s.t = 0; s.jap = null; s.e.Eol(0); s.e.Pyo(null); if (s == me) { hx = -.012f; hy = .03f; } return; } var (o, d) = s.il.Dequeue(); s.st = 3; s.t = 0; s.jap = o; s.dest = d; s.X0 = s.X; s.sec = Mathf.Clamp(Vector3.Distance(s.X, Jip0(s, o)) * 1.0f + .12f, .18f, .42f); }
        Vector3 Jip0(Sa s, object o) { if (o is Gg g) return g.c + Up * .002f; var d = s.e.P - tong.p; d.y = 0; return tong.p + d.normalized * .021f + Up * .006f; }
        void Noki(Sa s) { if (s.jap is Gg g) { g.Nwa(s.dest, s.ap, floor); g.tteol = 5; g.tteolT = 0; j.Snd(Tak, g.c, .20f, 1.1f); } else if (s.jap is Tong_) { tong.son = false; tong.p = s.dest; tong.x.v += R_(-60, 60); tong.z.v += 90; j.Snd(Dal, tong.p, .16f, 1.25f); } }
        // 튄 개구리를 치우고 다시 놓을 차례를 짬
        void Chiwo(Sa s)
        {
            s.il.Clear(); s.sec = 0; s.joy = 0; var g = s.g; if (s == me) { sseot = true; if (g.st == 4) { dist = Dist(); s.il.Enqueue((tong, TongJ(dist))); } else if (tong.an == null && (new Vector2(tong.p.x - TongJ(dist).x, tong.p.z - TongJ(dist).z).magnitude > .02f)) s.il.Enqueue((tong, TongJ(dist))); }
            if (Vector3.Distance(g.c, s.home) > .75f || Mathf.Abs(g.c.y - floor) > .2f && g.st == 0) { g.c = s.e.L(.14f, .30f, .12f); Jip(s, g); s.st = 4; s.t = 0; s.sec = .5f; s.X0 = s.X; s.dest = s.home; s.il.Clear(); return; }      // 못 가는 데로 갔으면 주머니에서 하나 더
            if (s == me && pa != null && pa.st != 0 || s == me && pa != null && !pa.root.gameObject.activeSelf) { s.il.Enqueue((g, s.home)); pa.root.gameObject.SetActive(true); s.X = Vector3.Lerp(s.X, s.e.L(.15f, .30f, .14f), .5f); pa.c = s.X; Jip(s, pa); s.st = 4; s.t = 0; s.sec = .5f; s.X0 = s.X; s.dest = S0 + R * .150f; j.Snd("rustle", na.P, .2f, 1.5f); return; }
            s.il.Enqueue((g, s.home)); Daeum(s); s.wait = R_(2.4f, 4.6f);
        }
        // ── 등에 올라타기 ── 세 번 넣을 때마다 통 앞에 딴 개구리를 하나 놓음. 덕배가 있으면 제 것을 갖다 놓고, 혼자면 주머니에서 하나 더 꺼냄
        void Deungpan()
        {
            if (pan || pa != null) return; pan = true; panT = tuk; foreach (var s in sa) if (s != me && s.e.Beon == 0 && s.st >= 0) { dukJ = s.home; s.home = S0 + R * .150f; if (s.st == 0) Chiwo(s); return; } pa = Mandeul(1); pa.root.gameObject.SetActive(false); pa.c = na.P;
        }
        void Deungkkeut() { pan = false; foreach (var s in sa) if (s != me && s.e.Beon == 0) { s.home = dukJ; s.wait = R_(2.5f, 4); } }
        float Dist() { kan++; if (pan && pa == null && tuk - panT >= 5) Deungkkeut(); if (pan || pa != null) return .240f + R_(-.012f, .018f); float a = new[] { .13f, .19f, .25f, .16f, .22f }[kan % 5]; return a + R_(-.012f, .012f); }

        // ── 꽁무니 ──
        Vector3 Kkong(Gg g, float c) => g.PanRoot + g.PanZ * Mathf.Lerp(.0035f, .0108f, Mathf.Clamp01(c)) + g.PanY * .0020f;
        // 손끝이 꽁무니판을 누름. 개구리는 코를 듦
        void Nulleo(Sa s) { var g = s.g; float u = S(s.t / .08f); g.nul = u * Mathf.Lerp(.55f, 1, Mathf.Clamp01(s.c * 1.4f)); float d = Mathf.Clamp01(s.c); g.kko = u * Mathf.Lerp(5, 36, d) + (s.c > .15f ? .7f * d * Mathf.Sin(s.t * 58) : 0); g.Geuri(0); s.X = Vector3.Lerp(s.X, Kkong(g, s.c) + Up * .0042f, u < 1 ? Ex(40, dt) : 1); s.e.bora = g.c; }
        // 내 손. 안 누르면 마우스 간 만큼 꽁무니 위를 떠다니고, 누르고 끌면 판이 휨
        void Naeson(Sa s)
        {
            if (!Jwi) sseot = false; var g = s.g; if (s.st == 0)
            {
                float m = Sonnol.Nopi(Vector3.Dot(g.c - j.Lens.transform.position, j.Lens.transform.forward), j.Lens.fieldOfView); hx = Mathf.Clamp(hx + j.gan.x * m, -.055f, .055f); hy = Mathf.Clamp(hy + j.gan.y * m, .002f, .085f); if (j.gan == Vector2.zero) { hx = Mathf.Lerp(hx, -.004f, Ex(1.2f, dt)); hy = Mathf.Lerp(hy, .018f, Ex(1.2f, dt)); }
                var top = Kkong(g, .5f); float low = hx > .006f ? (hx < .044f ? .0165f : .004f) : hx > -.010f ? .0035f : -.001f; if (hy < low) { if (hx > .006f && g.tteolT > .25f && j.gan.sqrMagnitude > 0) { g.tteol = 3; g.tteolT = 0; j.Snd(Geurk, g.c, .22f, .8f); } hy = low; }
                s.X = top + R * hx + Up * (hy + .0035f + .0012f * Mathf.Sin(T * 2.6f)) - F * .001f; na.bora = g.c; if (Jwi && !sseot && s.t > .04f) { sseot = true; s.st = 1; s.t = 0; s.c = 0; s.joy = 0; ridge = 0; na.Pyo("jip"); }
            }
            else if (s.st == 1)
            {
                s.c = Mathf.Clamp(s.c + (-j.gan.y - .35f * j.gan.x) / Kkeul, 0, 1.2f); if ((int)(s.c * 5.5f) != (int)ridge) { ridge = s.c * 5.5f; j.Snd(Geurk, g.c, .20f, .9f + .5f * s.c); } Nulleo(s); if (s.c > .8f) na.Pyo("him"); else na.Pyo("jip"); if (s.c > 1.12f && s.t > .1f) Mikkeul(s); else if (!Jwi && s.t > .10f) Twit(s);
            }
        }
        // 애들이 어디로 튕길지. 덕배는 내 개구리 등, 지혜는 통
        bool Gyeonyang(Sa s)
        {
            Vector3 to; var g = s.g; if (g.st != 0) return false; if (s.e.Beon == 0) { if (me.st != 0 || me.g.wi != null || me.g.st != 0) return false; to = me.g.c; s.nam = me.g; } else { if (tong.an != null || tong.son || me.st == 1) return false; to = tong.p; s.nam = null; } to -= g.c; to.y = 0; float d = to.magnitude; s.ap = g.ap = to / d; g.q = g.Yaw; s.goal = .45f; s.far = d + R_(-1, 1) * (s.beon < 1 ? .01f : s.e.Beon == 0 ? .055f : .065f); return true;
        }

        // ── 폴짝 ──
        void Nalda(Gg g, Vector3 vel, float sp) { g.Root(out var r); g.c = g.root.position + r * new Vector3(0, Ka, 0); g.q = r; g.st = 2; g.t = 0; g.v = vel; g.spin = sp; g.axis = g.Yaw * Vector3.right; g.nul = 0; g.kko = 0; g.tteolT = 0; g.tteol = 0; }
        void Twit(Sa s)
        {
            var g = s.g; float c = Mathf.Clamp01(s.c), far = RR(c), h = HH(c); if (s != me) { far = s.far; h = s.nam != null ? .105f : .14f; } var dir = g.ap; var to = g.Bal + dir * far; bool nae = s == me; Vector3? mok = null; if (nae && !tong.son) mok = tong.p; if (s.e.Beon == 1 && !nae) mok = tong.p; if (s.nam != null) mok = s.nam.c; if (nae) foreach (var o in gg) if (o != g && o.st == 0 && o.mit == null && Mathf.Abs(Vector3.Distance(o.Bal, to)) < .05f) mok = o.c;
            if (mok is Vector3 k) { k.y = to.y; var d = k - to; if (d.magnitude < .040f) to += d * .86f; }      // 조금 빗나간 건 봐줌
            float y1 = mok != null ? .022f : 0, vy = Mathf.Sqrt(2 * G * h), T_ = (vy + Mathf.Sqrt(Mathf.Max(.01f, vy * vy - 2 * G * y1))) / G; var v = (to - g.Bal) / T_ + Up * vy; float ko = g.kko, dol = c > .80f ? 360 : 0; if (nae && dol > 0 && R_(0, 1) < .35f) dol = 190; Tteona(g, v); Nalda(g, v, (dol - 12 - ko) / T_);
            s.st = 2; s.t = 0; s.sec = 0; s.beon++; j.Snd(Ttok, g.c, nae ? .85f : .5f, Mathf.Lerp(1.1f, .88f, c)); s.X += Up * .012f - dir * .006f;
            if (nae) { tuk++; if (tuk >= 2) haem = true; j.Thud(.03f, .0035f); na.Pyo(h > .13f ? "eo" : null, .5f); na.b.Kkuk(-.25f); if (c < .10f && mok != null && Vector3.Distance(to, tong.p) > .05f && !imaHaen) foreach (var e in ae) if (!e.na && e.Beon == 2 && no[e] > .5f) { imaHaen = true; Ima(g, e, .58f); break; } }
        }
        // 등에 얹힌 놈도 같이 날아감
        void Tteona(Gg g, Vector3 v) { var w = g.wi; if (w == null) return; Ttejo(w); w.axis = Quaternion.Euler(0, R_(0, 360), 0) * Vector3.right; var q = w.q; w.st = 2; w.t = 0; w.v = Up * 1.9f; foreach (var s in sa) if (s.g == w) { var d = s.home - w.c; d.y = 0; w.v += (d * R_(.75f, 1.05f) + new Vector3(R_(-.04f, .04f), 0, R_(-.04f, .04f))) / .54f; } w.spin = 760; w.q = q; geo++; foreach (var s in sa) if (s.g == w) { s.st = 2; s.t = 0; s.sec = 0; Eo(s.e, 3); j.Hae(s.e, 0, "개구리날아감"); } if (me.g == g) Eo(na, 2); }
        // 너무 끌어서 손가락이 미끄러짐. 뒤로 홱 뒤집혀 내 이마에 붙거나 제자리에서 핑그르르
        void Mikkeul(Sa s)
        {
            var g = s.g; tuk++; sseot = true; Tteona(g, g.ap); s.st = 2; s.t = 0; s.sec = 0; j.Snd(Ttok, g.c, .95f, .78f); j.Thud(.045f, .006f); if (!eolHaen || R_(0, 1) < .4f) { eolHaen = true; Ima(g, na, .40f); s.st = 6; na.Pyo("eo", .5f); return; } na.Pyo("eo", .6f); Nalda(g, g.ap * R_(.02f, .10f) + Up * 1.9f, R_(0, 1) < .5f ? 1050 : 760);
        }
        // 이마로 날아감
        Vector3 ImaJ(Ae e, out Quaternion q) { var h = e.b.Turn(Jase.Head); var n = h * new Vector3(0, .38f, 1).normalized; var u = h * new Vector3(0, 1, -.38f).normalized; q = Quaternion.LookRotation(-u, n); return e.b.Spot(Jase.Head, new Vector3(0, .158f, .148f)) + n * Ka; }
        void Ima(Gg g, Ae e, float sec) { Nalda(g, Vector3.zero, 0); g.ima = e; g.dan = g.c; g.jip = sec; g.jipQ = g.q; }

        void Umjik(Gg g)
        {
            g.t += dt; if (g.st == 2 && g.ima != null)
            {
                float u = Mathf.Clamp01(g.t / g.jip); var to = ImaJ(g.ima, out var q); float h = Mathf.Max(.10f, .30f - (to.y - g.dan.y) * .45f); g.c = Vector3.Lerp(g.dan, to, u) + Up * (h * 4 * u * (1 - u)); g.q = Quaternion.Slerp(g.jipQ, q, S(u * 1.1f - .1f)) * Quaternion.Euler(360 * (1 - u), 0, 0); if (u < 1) return;
                g.st = 6; g.t = 0; g.tteol = 14; g.tteolT = 0; j.Snd("tok", g.c, .6f, 1.5f); j.Snd(Tak, g.c, .4f, .8f); j.Thud(.06f, .006f); var e = g.ima; e.b.Kkuk(-.5f); e.Pyo("aya", 1.0f); if (e.na) { eolN++; me.t = 0; var w = j.Malae(); j.Hae(w, 1, "개구리얼굴"); foreach (var x in ae) if (!x.na) Eo(x, 2); } else { imaE = e; imaT = 0; na.Pyo(null); Eo(na, 3); j.Hae(e, 1, "개구리이마"); } return;
            }
            if (g.st == 6) { g.c = ImaJ(g.ima, out g.q); return; }
            if (g.st == 3) { bool wi = (g.q * Up).y >= 0; var f = Vector3.ProjectOnPlane(g.q * Vector3.back, Up); f = f.sqrMagnitude > .01f ? f.normalized : g.ap; var to = wi ? Quaternion.LookRotation(-f) : Quaternion.LookRotation(-f, Vector3.down); g.q = Quaternion.Slerp(g.q, to, Ex(20, dt)); g.c.y = Mathf.Lerp(g.c.y, g.floor + Gg.Nop(g.q), Ex(40, dt)); g.v *= Mathf.Exp(-14 * dt); g.c += new Vector3(g.v.x, 0, g.v.z) * dt; if (g.t > .22f) { g.st = 0; g.ap = f; g.dwi = !wi; if (!wi) { dwiN += g == me.g ? 1 : 0; if (g == me.g) j.Hae(j.Malae(), 0, "개구리뒤집힘"); } } return; }
            if (g.st == 0 && g.dwi) { g.kko = 0; g.q = g.Yaw * Quaternion.Euler(0, 0, 180); g.c.y = g.floor + Ka; return; }
            if (g.st != 2) return; float fl = Badak(g.c + Up * .06f, g.floor); g.floor = Mathf.Abs(fl - g.floor) < .002f ? g.floor : fl; float left = dt; { var hv = new Vector3(g.v.x, 0, g.v.z); if (hv.sqrMagnitude > .001f && Physics.Raycast(g.c, hv, out var hit, hv.magnitude * dt + .020f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && Mathf.Abs(hit.normal.y) < .6f) { g.v = Vector3.Reflect(g.v, hit.normal) * .5f; j.Snd(Tak, g.c, .4f, 1.1f); } }
            while (left > 0 && g.st == 2)
            {
                float h = Mathf.Min(left, 1 / 240f); left -= h; g.v.y -= G * h; g.c += g.v * h; g.q = Quaternion.AngleAxis(g.spin * h, g.axis) * g.q; if (g.t > .06f && Buditchim(g)) break; float n = Gg.Nop(g.q); if (g.c.y > g.floor + n || g.v.y > 0) continue; g.c.y = g.floor + n; float hit = -g.v.y; g.v.x *= .42f; g.v.z *= .42f; j.Snd(Tak, g.c, Mathf.Clamp01(hit * .22f), R_(.92f, 1.12f)); if (hit > .75f) { g.v.y = hit * .27f; float ti = (g.q * Up).y; g.spin = Mathf.Sign(g.spin) * Mathf.Min(120, Mathf.Abs(g.spin) * .25f); } else { g.st = 3; g.t = 0; g.tteol = 7; g.tteolT = 0; }
            }
        }
        // 통이랑 딴 개구리에 닿음
        bool Buditchim(Gg g)
        {
            if (!tong.son) { var d = g.c - tong.p; float y = g.c.y - tong.p.y; d.y = 0; float l = d.magnitude; if (y < .014f && y > -.022f && g.v.y < 0 && l < .017f && tong.an == null) { Goal(g); return true; } if (y < .012f && l < TongR + .013f) { var n = l > .001f ? d / l : -g.ap; float w = Vector3.Dot(g.v, n); if (w < 0) { bool wi = y > .002f; g.v -= n * (w * 1.35f); g.v = new Vector3(g.v.x * .55f, wi ? .55f : Mathf.Max(0, g.v.y * .3f), g.v.z * .55f); g.spin = -g.spin * .4f + (wi ? 240 : 0); tong.v = -n * .16f; tong.Cha_(-n, wi ? 420 : 260); j.Snd(Dal, tong.p, .45f, R_(.95f, 1.1f)); } } }
            if (g.v.y < 0) foreach (var o in gg)
            {
                if (o == g || o.st != 0 || o.wi != null || o.dwi) continue; var d = g.c - o.c; float y = d.y; d.y = 0; if (y > .019f || y < .006f || d.magnitude > .020f) continue; g.st = 5; g.mit = o; o.wi = g; g.t = 0; g.dan = o.root.InverseTransformDirection(Vector3.ProjectOnPlane(g.q * Vector3.back, Up).normalized); g.jipP = g.c; g.jipQ = g.q; o.tteol = 9; o.tteolT = 0; g.tteol = 8; g.tteolT = 0; j.Snd(Tak, g.c, .5f, .85f);
                if (g == me.g) { deung++; if (pan) { if (pa == null) Deungkkeut(); else pan = false; } me.joy = 1; Eo(na, 2); na.Pyo(null); foreach (var s in sa) if (s.g == o) { Eo(s.e, 3); s.wait = Mathf.Max(s.wait, 2.6f); } } else foreach (var s in sa) if (s.g == g) { s.joy = 1; Eo(s.e, 2); if (o == me.g) tan++; j.Hae(s.e, 0, "개구리등"); if (o == me.g) Eo(na, 3); } return true;
            }
            return false;
        }
        void Goal(Gg g)
        {
            g.st = 4; g.t = 0; tong.an = g; g.jipP = tong.t.InverseTransformPoint(g.c); g.jipQ = Quaternion.Inverse(tong.t.rotation) * g.q; tong.Cha_(g.ap, 330); tong.v = g.ap * .06f; j.Snd(Dal, tong.p, .8f); if (g == me.g) { gol++; me.joy = 1; j.Thud(.05f, .005f); na.Pyo(null); Eo(na, 2); na.b.Kkuk(.35f); j.Hae(j.Malae(), 0, "개구리골"); if (gol % 3 == 0) Deungpan(); foreach (var e in ae) if (!e.na) { Eo(e, gol % 2 == 1 ? 3 : 2); e.b.Kkuk(.2f); no[e] = Mathf.Max(no[e], 1); } }
            else foreach (var s in sa) if (s.g == g) { s.joy = 1; Eo(s.e, 2); j.Hae(s.e, 1, "개구리애골"); }
        }
        void Tong() { var g = tong; g.v *= Mathf.Exp(-7 * dt); if (!g.son) { g.p += new Vector3(g.v.x, 0, g.v.z) * dt; g.p.y = floor + TongH; } g.x.To(0, 2.3f, .16f, dt); g.z.To(0, 2.3f, .16f, dt); g.x.x = Mathf.Clamp(g.x.x, -38, 38); g.z.x = Mathf.Clamp(g.z.x, -38, 38); }

        // ── 이마에 붙음 ── 눈을 모으고 있다가 고개를 숙이면 떨어짐
        void Eolgul(Sa s) { var g = s.g; if (g.st == 2) { na.bora = g.c; s.X = Vector3.Lerp(s.X, s.home + Up * .10f - s.ap * .04f, Ex(9, dt)); s.t = 0; return; } na.bora = null; s.him = S(s.t / .12f) * (1 - S((s.t - 1.05f) / .25f)); s.X = Vector3.Lerp(s.X, na.L(.16f, .36f, .27f), Ex(7, dt)); if (s.t > .7f) Eo(na, 3); if (s.t > 1.12f) { s.him = 0; g.ima = null; g.st = 2; g.t = 0; g.v = na.T.forward * .20f + Up * .25f; g.spin = 420; g.axis = na.T.right; s.st = 2; s.t = 0; s.sec = 0; na.Pyo("heh", .8f); foreach (var e in ae) if (!e.na) e.Eol(0); } }

        // ── 몸 ──
        void Mom(Sa s, Ttwigi.TamJang q, float dt)
        {
            var e = s.e; float L = q.Dari0, k = L / .39f, x = q.Sec + e.seed; var p = e.T.InverseTransformPoint(s.X); float far = new Vector2(p.x - .12f, p.z).magnitude, jo = S(s.joy * 1.6f), br = Mathf.Sin(x * 2.1f), him = s.him; if (s.st == 1) jo = 0;
            bool kn = e.Beon != 1 || e.na; float dp = e.dp.To(Mathf.Lerp((kn ? 86 : 74) + Mathf.Clamp((far - .24f) * 110, -8, 14), kn ? 70 : 48, jo) - 14 * him, 3.0f, .62f, dt), ex = e.ex.To(Mathf.Clamp(p.x - .10f, -.10f, .10f) * .35f, 3, .6f, dt), ez = e.ez.To(Mathf.Clamp((far - .24f) * .6f, -.01f, .08f), 3, .6f, dt), dy = e.dy.To(-Mathf.Clamp(p.x - .07f, -.15f, .15f) * -90 - 7 * (1 - jo), 3, .6f, dt); float ho = jo * Mathf.Abs(Mathf.Sin(q.Sec * 13)) * .018f, sp = e.b.Vel.magnitude; s.balT = sp > .05f ? s.balT + dt * 3.4f : 0; float nu = s.st == 1 ? .006f : 0;
            if (kn)
            {
                // 무릎 꿇고 엎드리다시피. 발끝은 세움
                q.Eong(ex, (-.278f + .003f * br + .035f * jo) * k + ho - nu, (-.045f + ez) * k); q.Deung(dp + .8f * br, dy, 0, .55f, .85f); q.Gogae(-dp * .46f - 10 * him, -dy * .5f, 0); for (int i = 0; i < 2; i++) { float sd = Sd(i), w = sp > .05f ? Mathf.Max(0, Mathf.Sin((s.balT + i * .5f) * 6.2832f)) : 0; q.Bal(i, .030f, .055f * k + .015f * w, (-.155f + (i == 0 ? -.01f : .01f)) * k, 58, 8, .2f); q.a.pole[i] = new Vector3(.22f * sd, -.55f, 1).normalized; }
            }
            else { q.Eong(ex, (-.315f + .003f * br) * k + ho - nu, (-.075f + ez) * k); q.Deung(dp + .8f * br, dy, 0, .5f, .8f); q.Gogae(-dp * .60f - 10 * him, -dy * .5f, 0); for (int i = 0; i < 2; i++) q.Bal(i, .078f, sp > .05f ? .030f * Mathf.Max(0, Mathf.Sin((s.balT + i * .5f) * 6.2832f)) : 0, i == 0 ? .035f : .005f, 0, 24, .55f); }
            if (jo > .25f && s.st == 2) { if (kn) Jip_(e, ex, ez); for (int i = 0; i < (kn ? 1 : 2); i++) { float sd = Sd(i); q.Nwa(i); q.Pal(i, new Vector3(.62f * sd, .55f, .30f), new Vector3((.10f + .12f * Mathf.Sin(q.Sec * 24 + i)) * sd, 1, .10f), 1); } return; }
            Oreun(s, q, dt); if (kn) Jip_(e, ex, ez); else { var m = q.Mureup(1); e.SonW(1, m + Up * .034f * k + e.D(.012f, 0, .012f), -Up, e.D(.42f, -.18f, .88f), .10f, .012f, new Vector3(-.85f, -.25f, -.3f)); }
        }
        // 왼손으로 바닥을 짚음
        void Jip_(Ae e, float ex, float ez) { var a = e.L(-.125f - ex, 0, .175f + ez); a.y = floor + .050f; e.SonW(1, a, e.D(.10f, -.50f, -.85f), e.D(.12f, -.85f, .50f), 0, 0, new Vector3(-1, .15f, -.35f)); e.b.Pyeo(1); }
        // 오른손. 노리고 누를 땐 검지 끝이, 들 땐 손가락 끝이 X에 감
        void Oreun(Sa s, Ttwigi.TamJang q, float dt)
        {
            bool deul = s.st is -1 or 3 or 4; s.jip = Mathf.MoveTowards(s.jip, deul ? 1 : 0, dt / .14f); if (s.st == -1) s.jip = 1; float u = S(s.jip); var e = s.e; float pit = Mathf.Lerp(36, 50, u); if (s.st == -1) pit = 40; var fw = e.T.forward; var z = Quaternion.AngleAxis(pit, e.T.right) * fw; var n = Quaternion.AngleAxis(pit + 90, e.T.right) * fw; z = Quaternion.AngleAxis(-14, Up) * z; n = Quaternion.AngleAxis(-14, Up) * n; var sd = Vector3.Cross(n, z);
            s.jwi = Mathf.Lerp(.95f, .30f, u); Madi(1 - u, out float a1, out float a2); var tip = z * s.a.x + n * s.a.y + sd * s.a.z + Dir(a1, z, n) * s.ma + Dir(a1 + a2, z, n) * s.ma * .92f; var at = s.X - tip; e.SonW(0, at, n, z, s.jwi, 0, new Vector3(.75f, -.15f, -.55f));
        }
        static void Madi(float u, out float a1, out float a2) { a1 = Mathf.Lerp(34, 12, u); a2 = Mathf.Lerp(34, 14, u); } static Vector3 Dir(float a, Vector3 z, Vector3 n) => z * Mathf.Cos(a * Mathf.Deg2Rad) + n * Mathf.Sin(a * Mathf.Deg2Rad);
        public override void Late()
        {
            foreach (var s in sa)
            {
                s.e.b.Sonba(0, out var c, out var z, out var n); var cw = Vector3.Cross(z, n).normalized; float w = s.e.b.Dam(0), u = 1 - S(s.jip); s.real = c + z * .05f + n * .02f;
                // 누르는 손은 검지를 펴고, 집는 손은 검지를 굽혀 끝으로 집음
                if (!s.ia || w < .3f) continue; var sd = Vector3.Cross(n, z); var o = s.ia.position - c; s.a = new Vector3(Vector3.Dot(o, z), Vector3.Dot(o, n), Vector3.Dot(o, sd)); s.ma = (s.ib.position - s.ia.position).magnitude; if (s.joy > .15f && s.st == 2) continue;
                { Madi(u, out float a1, out float a2); var d = (s.ib.position - s.ia.position).normalized; float a = Vector3.SignedAngle(z, Vector3.ProjectOnPlane(d, cw), cw); var r1 = s.ib.rotation; float k = Mathf.Lerp(24, 66, s.jwi), k2 = Mathf.Lerp(36, 150, s.jwi); s.ia.rotation = Quaternion.AngleAxis(a1 - a, cw) * s.ia.rotation; s.ib.rotation = Quaternion.AngleAxis(a1 + a2 - k2, cw) * r1; var tip = s.ib.position + Dir(a1 + a2, z, n) * s.ma * .92f; s.real = tip; }
            }
            // 손에 든 것
            if (tong.son) { tong.jip += dt; tong.p = Vector3.Lerp(tong.jipP, me.real + TongOff(me), S(tong.jip / .10f)); } tong.t.SetPositionAndRotation(tong.p, tong.Q);
            foreach (var s in sa) if (s.jap is Gg g && g.st == 1) { g.jip += dt; float u = S(g.jip / .10f); g.c = Vector3.Lerp(g.jipP, s.real + s.off, u); var f = s.ap.sqrMagnitude > .1f && s.st == 4 ? s.ap : s.e.T.forward; g.q = Quaternion.Slerp(g.jipQ, Quaternion.LookRotation(-f), S(g.jip / .22f)); }
            foreach (var g in gg)
            {
                if (g.st == 4) { float u = S(g.t / .10f); var to = new Vector3(0, .0028f, -.001f); var q = Quaternion.Inverse(tong.Q) * Quaternion.LookRotation(-(me.ap.sqrMagnitude > .1f ? me.ap : na.T.forward)) * Quaternion.Euler(-34, 0, 0); g.c = tong.t.TransformPoint(Vector3.Lerp(g.jipP, to, u)); g.q = tong.t.rotation * Quaternion.Slerp(g.jipQ, q, u); }
                if (g.st == 5) { float u = S(g.t / .09f); var o = g.mit; var f = o.root.TransformDirection(g.dan); var up = o.root.up; f = Vector3.ProjectOnPlane(f, up).normalized; g.c = Vector3.Lerp(g.jipP, o.root.TransformPoint(new Vector3(0, .0135f, .001f)) + up * Ka, u); g.q = Quaternion.Slerp(g.jipQ, Quaternion.LookRotation(-f, up), u); g.floor = o.floor; }
                if (g.st == 6 && g.ima != null) g.c = ImaJ(g.ima, out g.q); g.Geuri(dt);
            }
        }

        // ── 구경하는 애 ── 현우랑 동수. 개구리 따라 고개가 감
        void Chingu(Ae e)
        {
            var s = Nuga(e); if (!anj) { e.bora = na.m.Head; return; } if (s != null) { if (s.st < 0) e.bora = me.g.c; return; } e.bora = me.g.c; e.b.gal = e.gada == null ? Vector3.zero : e.b.gal; if (e.gada != null) return; no[e] += dt; var d = S0 + R * .10f - e.P; e.b.bo = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            if (e == imaE) { imaT += dt; if (e.jit != "개구리 이마") e.Jit("개구리 이마", Matda, .06f); e.bora = null; if (imaT > .95f && me.g.ima == e) { var g = me.g; g.ima = null; g.st = 2; g.t = 0; var to = S0 + R * .10f - g.c; float T_ = .62f; g.v = new Vector3(to.x / T_, (to.y + .5f * G * T_ * T_) / T_, to.z / T_); g.spin = 620; g.axis = e.T.right; me.t = 0; me.sec = 0; j.Snd("whoosh", g.c, .15f, 1.7f); } if (imaT > 1.5f) { imaE = null; e.Eol(0); na.Eol(0); } return; }
            if (e.jit != "개구리 구경") { if (e.Beon == 2) e.Jit("개구리 구경", (q, dt) => { float x = q.Sec + e.seed, k = q.Dari0 / .39f; q.Eong(0, (-.300f + .003f * Mathf.Sin(x * 2)) * k, -.070f * k); q.Deung(27 + 1.2f * Mathf.Sin(x * 1.7f), 0, 0, .5f, .8f); q.Gogae(-4, 0, 3 * Mathf.Sin(x * .7f)); for (int i = 0; i < 2; i++) { float sd = Sd(i); q.Bal(i, .070f, 0, .015f, 0, 22, .5f); e.SonW(i, q.Mureup(i) + Up * .034f, -Up, e.D(-sd * .45f, -.1f, .88f), .1f, .012f, new Vector3(sd, -.3f, -.2f)); } }, .4f); else e.Jit("개구리 구경", (q, dt) => { float x = q.Sec + e.seed; q.Eong(0, -.060f, -.055f); q.Deung(36 + 1.5f * Mathf.Sin(x * 1.6f), 0, 2 * Mathf.Sin(x * .6f)); q.Gogae(-8, 0, 0); for (int i = 0; i < 2; i++) { float sd = Sd(i); q.Bal(i, .055f, 0, .01f, 0, 14, .3f); e.SonW(i, q.Mureup(i) + e.D(sd * .01f, .055f, .040f), e.D(0, -.35f, -1), e.D(-sd * .25f, -.9f, .3f), .1f, .008f, new Vector3(sd, .1f, -.3f)); } }, .4f); }
        }
        void Matda(Ttwigi.TamJang q, float dt)
        {
            var e = imaE; if (e == null) { q.Eong(0, -.3f, -.07f); return; } float x = q.Sec, a = S(x / .07f) * (1 - S((x - .80f) / .10f)), b = S((x - .84f) / .09f) * (1 - S((x - 1.05f) / .3f)), k = q.Dari0 / .39f; q.Eong(0, -.300f * k, (-.070f - .030f * a) * k); q.Deung(24 - 20 * a + 14 * b, 0, 0, .5f, .8f); q.Gogae(-20 * a + 22 * b, 0, 4 * a * Mathf.Sin(x * 9)); for (int i = 0; i < 2; i++) { float sd = Sd(i); q.Bal(i, .070f, 0, .015f, 0, 22, .5f); e.Son(i, new Vector3(sd * (.17f + .03f * a), .40f + .07f * a, .20f), new Vector3(-sd * .3f, -.3f, 1), new Vector3(sd * .3f, .95f, .1f), 0, 0, new Vector3(sd, -.5f, -.1f)); q.Pyeo(i); }
        }

        // 시험 손. 통까지 거리를 보고 그만큼 끌었다 뗌. 솜씨가 나쁘면 덜 끌거나 더 끎
        float mc = -1, mw = .5f; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            if (me == null) return; if (me.st == 0) { botJwi = false; if (me.t < .1f) { mc = -1; mw = R_(.25f, .7f); } if (me.t < mw) { mv = new Vector2(Mathf.Sin(T * 7) * .10f, Mathf.Cos(T * 5) * .12f) * dt; return; } if (mc < 0) { mc = Mathf.Clamp(Cc((pan || pa != null) && tuk % 2 == 0 ? .150f : Vector3.Dot(tong.p - S0, R)) + R_(-1, 1) * (1 - skill) * .42f, 0, 1.0f); if (tuk is 3 or 11 || R_(0, 1) < .10f * (1.2f - skill)) mc = 1.2f; if (tuk == 6) mc = 0; } botJwi = true; return; }
            if (me.st != 1) { botJwi = false; return; } float d = mc - me.c; mv.y = -Mathf.Clamp(d, 0, 2.6f * dt) * Kkeul; if (d < .004f && me.t > .35f) botJwi = false;
        }
    }
}
