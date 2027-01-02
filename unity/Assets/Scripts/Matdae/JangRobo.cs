using System.Collections.Generic;
using UnityEngine;

// 변신 로봇. 종이 뽑기 2등(물건 47은 차로 접은 것, 48은 로봇으로 세운 것)
// 단추 없이 마우스가 곧 손: 다음에 움직일 조각이 꼼지락대면 그쪽으로 밂. 조각이 가는 길이 화면에서 어느 쪽인지 그 자리에서 셈하니 방향을 외울 게 없음. 끝까지 밀면 딱 붙음
// 차례: 날개 뽑아 입에 물기, 뒤 당기기, 발 꺾기, 두 팔 벌리기, 몸통 반 바퀴, 지붕 올리기, 팔 내리기, 머리 올리기, 칼 쥐여 주기. 차로 접을 땐 거꾸로
public partial class Jangnan
{
    public class NolRobo : Nol
    {
        struct Jb { public Vector3 p, n, f; public float g; public Jb(Vector3 p, Vector3 n, Vector3 f, float g = .35f) { this.p = p; this.n = n; this.f = f; this.g = g; } public static Jb L(Jb a, Jb b, float k) => new Jb(Vector3.Lerp(a.p, b.p, k), Vector3.Slerp(a.n, b.n, k), Vector3.Slerp(a.f, b.f, k), Mathf.Lerp(a.g, b.g, k)); public Jb Geoul => new Jb(new Vector3(-p.x, p.y, p.z), new Vector3(-n.x, n.y, n.z), new Vector3(-f.x, f.y, f.z), g); }
        // 한 마디. son은 0 오른손, 1 왼손, 2 두 손. gil은 미는 손이 가는 길(차 좌표 센티), jab은 잡고 있는 손, way는 화면에서 밀 쪽(0이면 길에서 셈함), tok은 가는 동안 딸깍거리는 수
        class Madi { public string n, kkeut; public int ja, son, tok; public System.Func<float, Jb> gil; public Jb jab; public Vector2 way; public System.Action<RoboMo, float> s; public float gakka = 1, se = 1, teum; }
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z); static float C01(float x) => Mathf.Clamp01(x);
        static readonly Jb Bat0 = new Jb(V(.6f, .5f, 7.4f), V(0, 1, 0), V(-1, .05f, .25f), .22f), Dari0 = new Jb(V(5.5f, .7f, -8.6f), V(-.80f, .60f, 0), V(-.60f, -.80f, .1f), .55f), Dari1 = Dari0.Geoul;
        static Jb Pal(float v) { float a = v * 90 * Mathf.Deg2Rad, c = Mathf.Cos(a), n = Mathf.Sin(a); return new Jb(V(4.4f + .8f * C01(v * 3) + 1.5f * c + 9.4f * n, 2.5f, 9 + 1.5f * n - 9.4f * c), V(-c, 0, -n), V(0, -1, 0), .45f); }      // 팔 끝을 쥔 손. v 1이면 옆으로 쭉 편 것
        static readonly Madi[] M = {
            new Madi { n = "날개", ja = 0, son = 1, gil = u => new Jb(V(2.0f, 5.9f + 3.2f * u, -9.4f), V(0, -1, 0), V(-1, 0, .1f), .55f), jab = Bat0, s = (r, u) => r.s[0] = u, kkeut = "tok" },
            new Madi { n = "당기기", ja = 0, son = 1, tok = 7, gil = u => new Jb(V(1.2f, 4.6f, -8.6f - 4 * u), V(0, -1, 0), V(-1, -.05f, 0), .5f), jab = Bat0, s = (r, u) => r.s[1] = u, kkeut = "clack" },
            new Madi { n = "발", ja = 1, son = 1, tok = 3, way = V(0, -1, 0), gil = u => new Jb(V(0, 2.4f - 4.2f * u, -15.6f - .4f * Mathf.Sin(u * 3.14f)), V(0, -.15f, 1), V(0, -1, -.1f), .2f), jab = new Jb(V(5.5f, .8f, 4.2f), V(-.80f, .60f, 0), V(-.60f, -.80f, .1f), .55f), s = (r, u) => { r.s[2] = C01(u * 4); r.s[3] = u; }, kkeut = "clack" },
            new Madi { n = "팔 벌리기", ja = 1, son = 2, tok = 6, way = V(0, 1, 0), gil = Pal, s = (r, u) => r.s[4] = u, kkeut = "clack" },
            new Madi { n = "몸통 돌리기", ja = 1, son = 1, tok = 9, way = V(-1, 0, 0), se = .8f, gakka = .96f, gil = u => { float a = 158 * u; return new Jb(Quaternion.Euler(0, 0, a) * V(-7.2f, 2.0f, 0) + V(0, 2.5f, 9.2f), Quaternion.Euler(0, 0, a * .50f) * V(.1f, -1, 0), V(.15f, -.1f, 1), .15f); }, jab = Dari0, s = (r, u) => r.s[5] = u, kkeut = "kung" },
            new Madi { n = "지붕", ja = 2, son = 0, tok = 5, way = V(0, 1, 0), gil = u => new Jb(V(-1.2f, 5.6f, -6.6f + 6 * u), V(0, .05f, 1), V(1, .1f, .1f), .25f), jab = new Jb(V(5.5f, 4.3f, -8.6f), V(-.80f, -.60f, 0), V(-.60f, .80f, .1f), .55f), s = (r, u) => r.s[6] = u, kkeut = "clack" },
            new Madi { n = "팔 내리기", ja = 1, son = 2, tok = 6, way = V(0, -1, 0), gil = u => Pal(1 - u), s = (r, u) => { r.s[7] = C01(u / .9f); r.s[8] = C01((u - .82f) / .18f); }, kkeut = "clack" },
            new Madi { n = "머리", ja = 1, son = 0, way = V(0, 1, 0), gakka = .74f, gil = u => new Jb(V(.7f, 6.3f, 8.4f + 4.4f * u), V(0, -1, 0), V(-.25f, 0, 1), .15f), jab = Dari1, s = (r, u) => { r.s[9] = C01(u / .4f); r.s[10] = C01((u - .22f) / .78f); }, kkeut = "clack" },
            new Madi { n = "칼", ja = 1, son = 0, way = V(0, -1, 0), gil = null, jab = Dari1, s = (r, u) => { }, kkeut = "tin" },
        };
        static readonly Quaternion[] Ja = { Quaternion.LookRotation(new Vector3(.90f, .03f, .42f), new Vector3(0, .86f, .50f)), Quaternion.Euler(0, 9, 0) * Quaternion.LookRotation(Vector3.up, Vector3.back), Quaternion.Euler(0, 152, 0) * Quaternion.LookRotation(Vector3.up, Vector3.back), Quaternion.LookRotation(new Vector3(.80f, .10f, .60f), new Vector3(0, .95f, .30f)) };      // 드는 쪽: 차, 세운 것, 세워서 등 보이기, 차 갖고 놀기
        const float pY = .86f, pZ = .262f; static readonly Vector3 Mid = C(0, 2.7f, 0); static Vector3 C(float x, float y, float z) => RoboMo.C(x, y, z);

        public bool robo; RoboMo mo; int beon, jjok = 1; float u, uV, gaT, saeT, sai = -1, nolT = -1, kkT, chok, dol, hwiT = 9, hanT, sijakT = -1, jal = -1, kamT, kkaT; bool won, kkal, nol; Vector3 At, ofs, ofsV, ofsG, vS; Quaternion Rt; Vector2 dir; float gilN = .2f; int tokN; bool kkok; readonly Jb[] was = new Jb[2], now = new Jb[2]; readonly float[] hT = new float[2]; readonly Hwi hwi = new Hwi(); Pose kalW; bool malH;
        public static float best = -1, ipF = .186f, ipY = -.004f; public NolRobo(bool robo) { this.robo = won = robo; }
        public override string Dan => nol ? robo ? "로봇놀이" : "차놀이" : M[beon].n; public override bool Swim => sai < 0;
        Vector3 W(Vector3 cm) => At + Rt * (cm * .01f - Mid); Pose Ttwieo => new Pose(At - Rt * Mid, Rt);

        public override void Sijak()
        {
            mo = RoboMo.Make(robo); if (robo) { mo.s[12] = 78; } var t = mo.transform; t.SetParent(j.transform, false); na.b.bo = j.Lens.transform.eulerAngles.y + 180; Rt = na.T.rotation * Ja[robo ? 1 : 0]; At = na.T.TransformPoint(new Vector3(0, pY - .25f, pZ - .06f)); beon = robo ? 8 : 0; u = robo ? 1 : 0; nol = robo; if (nol) nolT = 0; for (int i = 0; i < 2; i++) now[i] = was[i] = Jari(i); na.Jit("로봇 들기", Mom, .35f); j.Snd("rustle", na.P, .25f, 1.1f); gaT = .55f; Annae();
        }
        void Annae() { if (j.botG) return; var kk = only >= 0 ? new[] { "W A S D", "걷기", "E", "그만" } : new[] { "G", "넣기" }; j.t.talk.Hint(nol ? new[] { "F", robo ? "차로 접기" : "변신", kk[0], kk[1], kk[^2], kk[^1] }[..(only >= 0 ? 6 : 4)] : kk); }
        public override void Kkeut()
        {
            j.KamKkeut(); bool r = nol ? robo : jjok > 0 ? beon >= 5 : beon > 4; if (r != won && Purse.Have(won ? 48 : 47) > 0) { Purse.Give(won ? 48 : 47, -1); Purse.Give(r ? 48 : 47, 1); } if (mo) Destroy(mo.gameObject); na.bora = null; na.jit = ""; na.Pyo(null); na.Eol(0);
        }

        // ── 손 ── 미는 손은 길을 따라가고, 잡은 손은 그대로. 마디가 바뀌면 앞 자리에서 미끄러져 옴
        Jb Jari(int i)
        {
            if (nol) return robo ? i == 0 ? new Jb(V(1.2f, 7.0f, -1.0f), V(0, -1, 0), V(-.45f, 0, 1), .3f) : Dari1 : i == 0 ? Bat0 : new Jb(V(.6f, .5f, -7.0f), V(0, 1, 0), V(-1, .05f, -.25f), .22f);
            var m = M[beon]; if (m.son == 2) { var q = m.gil(u_); return i == 0 ? q : q.Geoul; } if (i != m.son) return m.jab; return m.gil != null ? m.gil(u_) : default;
        }
        float u_ => Mathf.Clamp01(u + chok);
        // 이 몸 기준 자리. 칼을 나르는 손은 칼을 따라감
        void Son_(Ttwigi.TamJang q, int i, float dt)
        {
            hT[i] += dt; Jb g = Jari(i); bool kalS = sai >= 0 ? i == (beon == 0 ? 1 : 0) : !nol && beon == 8 && i == 0; Vector3 p, n, f; var inv = Quaternion.Inverse(na.T.rotation);
            if (kalS) { var k = new Pose(mo.transform.position + mo.transform.rotation * mo.kal.position, mo.transform.rotation * mo.kal.rotation); var w = k.position + k.rotation * RoboMo.C(i == 0 ? -1.5f : 1.6f, 5.1f, -9.45f); p = na.T.InverseTransformPoint(w) + V(0, -.004f, .016f); n = V(i == 0 ? -.35f : .35f, .1f, -.93f).normalized; f = V(i == 0 ? -.85f : .85f, .45f, .1f); g.g = .55f; }
            else { p = na.T.InverseTransformPoint(W(g.p)); n = inv * (Rt * g.n); f = inv * (Rt * g.f); }
            var h = new Jb(p, n.normalized, f.normalized, g.g); float a = S(hT[i] / .26f); if (a < 1) { h = Jb.L(was[i], h, a); h.p += V(Sd(i) * .035f, 0, .01f) * Mathf.Sin(a * 3.1416f); } now[i] = h; na.Son(i, h.p, h.n, h.f, h.g, 0, V(Sd(i) * .75f, -.65f, -.15f));
        }
        void Omgim(int i) { was[i] = now[i]; hT[i] = 0; }

        // ── 몸 ── 들여다보다가 딸깍할 때마다 움찔, 다 되면 번쩍 들어 올림
        void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; float ha = nol && robo && jal >= 0 ? S(jal / .28f) * (1 - S((jal - 1.5f) / .5f)) : 0, kk = e.gr.To(0, 3.6f, .40f, dt), mir = nol ? 0 : (u - .5f) * 2;
            float dp = e.dp.To((nol ? 2 : 9) - 9 * ha, 2.8f, .6f, dt) - 7 * kk + .8f * Mathf.Sin(q.Sec * 2.1f), ey = e.ey.To(-.014f + .040f * ha, 3.2f, .5f, dt), dr = e.dr.To((!nol && M[beon].son < 2 ? (M[beon].son == 0 ? 1 : -1) * 2.5f * mir : 0) + ofs.x * -24, 2.6f, .5f, dt);
            q.Eong(ofs.x * .12f, ey, -.010f); q.Deung(dp, 0, dr); q.Gogae((nol ? 2 : 12) - 16 * ha - 5 * kk, 0, -dr * .4f); q.Bal(0, .042f, 0, .020f, Mathf.Max(0, ey) * 800, 13, .3f); q.Bal(1, .042f, 0, -.012f, Mathf.Max(0, ey) * 800, 13, .3f);
            // 물건 자리
            int jn = nol ? robo ? 1 : 3 : M[beon].ja; var to = na.T.rotation * Ja[jn]; if (nol) to = na.T.rotation * Nolgak() * Ja[jn]; Rt = Quaternion.Slerp(Rt, to, Ex(nol ? 16 : 11, dt)); var goal = V(0, pY + ey * .7f + (jn == 0 ? -.015f : nol || beon > 7 ? 0 : -.024f), pZ) + ofs + V(0, .165f, .02f) * ha; if (!nol && M[beon].son < 2) goal += V((M[beon].son == 0 ? 1 : -1) * .010f * mir, -.004f * kk, 0);
            var l = na.T.InverseTransformPoint(At); l = Vector3.SmoothDamp(l, goal, ref vS, nol ? .045f : .07f, 99, Mathf.Max(dt, .0001f)); At = na.T.TransformPoint(l); var t = mo.transform; t.SetPositionAndRotation(Ttwieo.position, Ttwieo.rotation); Kalja(dt); mo.Maj(); for (int i = 0; i < 2; i++) Son_(q, i, dt);
        }
        // ── 칼 ── 차에서 뽑으면 입에 물고 있다가, 마지막에 로봇 주먹에 쥐여 줌
        Pose Ip { get { var r = na.b.Turn(Jase.Head) * Quaternion.Euler(0, 0, 4) * Quaternion.LookRotation(Vector3.up, new Vector3(0, .1f, 1)); var mid = na.b.Spot(Jase.Head, new Vector3(0, ipY, ipF)); return new Pose(mid - r * RoboMo.Kalmid, r); } }
        Pose An(Pose w) { var t = mo.transform; var q = Quaternion.Inverse(t.rotation); return new Pose(q * (w.position - t.position), q * w.rotation); }
        static Pose Hp(Pose a, Pose b, float k, Vector3 up) { k = S(k); var q = Quaternion.Slerp(a.rotation, b.rotation, k); var m = Vector3.Lerp(a.position + a.rotation * RoboMo.Kalmid, b.position + b.rotation * RoboMo.Kalmid, k) + up * Mathf.Sin(k * 3.1416f); return new Pose(m - q * RoboMo.Kalmid, q); }
        void Kalja(float dt)
        {
            var ap = Quaternion.Inverse(mo.transform.rotation) * na.T.forward * .05f; if (sai >= 0 && beon == 0) { mo.kalJari = 1; mo.kal = Hp(RoboMo.Kal0, An(Ip), jjok > 0 ? sai / .42f : 1 - sai / .42f, ap); } else if (!nol && beon == 8) { mo.kalJari = 1; mo.kal = Hp(An(Ip), mo.Jumeok, u_, ap); mo.s[11] = 0; } else if (nol) mo.kalJari = robo ? 2 : 0; else if (beon == 0) mo.kalJari = 0; else { mo.kalJari = 1; mo.kal = An(Ip); }
        }

        // ── 한 장 ──
        public override void Haru()
        {
            kkaT += dt; if (j.geot.sqrMagnitude > .04f) j.Geotda(.85f); else na.b.gal = Vector3.zero;      /* 서 있을 때 Geotda를 부르면 화면이 나를 따라 빙빙 돎 */
            if (sijakT >= 0 && !nol) sijakT += dt; na.gr.x = Mathf.MoveTowards(na.gr.x, 0, 0); na.bora = At; bool f = !robot_ ? Pad.Kb != null && Pad.Kb.fKey.wasPressedThisFrame : botKey; botKey = false; if (jal >= 0) jal += dt; if (nol) { Nolgi_(f); Kamera_(); return; }
            ofsG = Vector3.zero; ofs = Vector3.SmoothDamp(ofs, Vector3.zero, ref ofsV, .09f, 99, dt); if (sai >= 0) { sai += dt; if (sai > .46f) { sai = -1; if (jjok > 0) { j.Snd("tok", na.P, .18f, 1.5f); Daeum(); } else gaT = .05f; } Kamera_(); return; }
            var m = M[beon]; if (gaT > 0) { gaT -= dt; Jjok(); Kamera_(); return; } Jjok(); float o = u, g = Vector2.Dot(j.gan, dir) / gilN * m.se * jjok; saeT += dt; if (Mathf.Abs(g) > .004f && g > 0) saeT = 0;
            if (kkal) { u = Mathf.MoveTowards(u, jjok > 0 ? 1 : 0, dt * (beon == 4 ? 4.2f : 7)); } else { u = Mathf.Clamp01(u + g * jjok); if (g > 0 && sijakT < 0) sijakT = 0; if (g < -.02f && u == o) { kkT += -g; if (kkT > .5f) { kkT = 0; j.Snd("tok", At, .10f, .8f); na.gr.x += .12f; } } if ((jjok > 0 ? u : 1 - u) > (beon == 4 ? .74f : .84f)) kkal = true; }
            // 딸깍딸깍. 톱니에 걸렸다 넘어가는 맛
            if (m.tok > 0) { int c = Mathf.FloorToInt(u * m.tok); if (c != tokN) { tokN = c; j.Snd("click", At, .20f, 1.45f + .05f * c * jjok + R(-.03f, .03f)); } }
            // 가만히 있으면 움직일 조각이 가는 쪽으로 꼼지락
            float w = saeT < .5f || kkal ? 0 : Mathf.Repeat(saeT - .5f, 1.25f); chok = Mathf.Lerp(chok, w > 0 && w < .5f ? jjok * .075f * Mathf.Abs(Mathf.Sin(w / .5f * 6.2832f)) : 0, Ex(30, dt)); m.s(mo, Tok(u_, m.tok)); na.Pyo("jip", .2f);
            if (kkal && (jjok > 0 ? u >= 1 : u <= 0)) Ttak();
            Kamera_();
        }
        static float Tok(float u, int n) { if (n <= 0 || u >= 1) return u; float x = u * n, i = Mathf.Floor(x), f = x - i; return (i + Mathf.Lerp(f, f * f * f, .55f)) / n; }
        // 지금 밀 쪽. 손이 가는 길을 화면에 비춰서
        void Jjok()
        {
            var m = M[beon]; var c = j.Lens; if (m.way != Vector2.zero || m.gil == null) { dir = m.way * jjok; gilN = m.son == 2 ? .24f : beon == 4 ? .30f : .20f; return; }
            Vector2 P(float x) { var v = c.WorldToViewportPoint(W(m.gil(x).p)); return new Vector2(v.x * c.aspect, v.y); } var d = (P(1) - P(0)) * jjok; gilN = Mathf.Clamp(d.magnitude, .13f, .34f); dir = d.normalized;
        }
        void Ttak()
        {
            var m = M[beon]; m.s(mo, u); bool keun = beon == 4 || beon == 7; j.Snd(m.kkeut, At, keun ? .6f : .42f, beon == 4 ? 1.15f : R(.97f, 1.05f)); if (keun) j.Snd("clack", At, .5f, .82f); j.Thud(keun ? .07f : .035f, keun ? .006f : .0022f); na.gr.x += keun ? 1.1f : .55f; kkal = false; chok = 0;
            if (beon == 0) { if (jjok > 0) { sai = 0; Omgim(1); } else Da(); return; } if (beon == 8 && jjok > 0) { Da(); return; } if (beon == 7 && jjok > 0) { for (int i = 0; i < 2; i++) Ch.Spray(mo.transform.TransformPoint(C(i == 0 ? .5f : -.5f, 2.5f - .9f, 12.1f)), na.T.forward * .25f, .35f, 5, .006f, .22f, new Color(.45f, 1, .70f, .9f), false); na.Eol(2); } Daeum();
        }
        void Daeum() { int w = beon; beon += jjok; if (beon < 0 || beon > 8) { Da(); return; } u = jjok > 0 ? 0 : 1; tokN = jjok > 0 ? 0 : M[beon].tok; saeT = 0; gaT = M[w].ja != M[beon].ja ? .22f : .07f; for (int i = 0; i < 2; i++) Omgim(i); if (M[w].ja != M[beon].ja) j.Snd("rustle", At, .08f, 1.5f); if (beon == 0 && jjok < 0) { sai = 0; } }
        // 다 됨
        void Da()
        {
            robo = jjok > 0; nol = true; nolT = 0; jal = 0; haem = true; for (int i = 0; i < 2; i++) Omgim(i); float t = sijakT; sijakT = -1; if (robo) { mo.Robo(); mo.s[11] = 0; mo.s[12] = 0; } else mo.Cha(); na.Eol(2); na.b.Kkuk(1.3f); hwiT = 9;
            if (robo) { bool sin = t > 0 && (best < 0 || t < best - .05f); if (sin) best = t; j.last = $"변신 {t:0.0}초"; if (!malH) { malH = true; j.Hae(na, 1, "로봇변신"); } else if (sin && best < 12) j.Hae(na, 1, "로봇신기록", Mathf.CeilToInt(t)); foreach (var e in ae) if (!e.na) { e.Eol(2); e.b.Kkuk(1.1f); } j.Hae(j.Malae(), 0, "로봇변신"); } Annae();
        }

        // ── 갖고 놀기 ── 마우스대로 들고 다님. 로봇은 휙 그으면 칼을 휘두르고, 차는 가는 쪽으로 코를 돌려 달림
        Quaternion Nolgak() { var v = Vector3.ClampMagnitude(ofsV, 1.2f); return robo ? Quaternion.Euler(v.y * -6 + 3, v.x * 12, -v.x * 20) : Quaternion.Euler(0, Mathf.Clamp(-v.x * 26, -40, 40), v.y * 26); }
        void Nolgi_(bool f)
        {
            nolT += dt; var c = j.gan; ofsG += V(-c.x * .36f, c.y * .36f, 0); ofsG = new Vector3(Mathf.Clamp(ofsG.x, -.13f, .13f), Mathf.Clamp(ofsG.y, -.10f, .17f), 0); ofsG.z = .04f - Mathf.Abs(ofsG.x) * .25f; var o = ofs; ofs = Vector3.SmoothDamp(ofs, ofsG, ref ofsV, .06f, 9, dt); float sp = ofsV.magnitude; hwiT += dt;
            if (robo)
            {
                mo.s[11] = Mathf.MoveTowards(mo.s[11], nolT > .12f ? 1 : 0, dt * 9); if (nolT > .12f && nolT - dt <= .12f) { j.Snd("tin", At, .30f, 1.25f); j.Snd("whoosh", At, .22f, 1.3f); }
                if (nolT > .6f && hwiT > .30f && hwi.Step(c, dt, c, 180, 1.15f, 5)) { hwiT = 0; j.Snd("whoosh", At, .26f + .16f * hwi.him, 1.15f + .3f * hwi.him); } float h = hwiT / .26f, a = h >= 1 ? 78 : h < .28f ? Mathf.Lerp(78, 118, S(h / .28f)) : Mathf.Lerp(118, 24, S((h - .28f) / .42f)); mo.s[12] = Mathf.Lerp(mo.s[12], a, Ex(h < 1 ? 45 : 9, dt)); mo.s[14] = Mathf.Lerp(mo.s[14], jal >= 0 && jal < 1.6f ? -46 : h < 1 ? Mathf.Lerp(-30, 22, S((h - .2f) / .5f)) : -8, Ex(h < 1 ? 40 : 9, dt));
            }
            else { dol += Mathf.Max(sp, 0) / .016f * Mathf.Rad2Deg * dt; mo.s[13] = Mathf.Repeat(dol, 360); if (sp > .5f && nolT > .5f && Time.time - na.said > 5) j.Hae(na, 0, "차놀이"); }
            if (jal > 2.2f) { jal = -1; na.Eol(0); } if (f && nolT > .3f) { nol = false; nolT = -1; jal = -1; jjok = robo ? -1 : 1; beon = robo ? 8 : 0; u = robo ? 1 : 0; tokN = jjok > 0 ? 0 : M[beon].tok; kkal = false; saeT = .2f; gaT = .12f; mo.s[13] = 0; mo.s[14] = 0; if (robo) { mo.s[11] = 0; mo.s[12] = 0; } for (int i = 0; i < 2; i++) Omgim(i); na.Eol(0); Annae(); }
        }
        // 카메라. 나랑 마주 봐서 얼굴이 위에 보이고 손에 든 것이 크게
        void Kamera_()
        {
            float k = nol ? 1.22f : M[beon].gakka; kamT = kamT <= 0 ? k : Mathf.Lerp(kamT, k, Ex(5, dt)); float az = 13 * Mathf.Deg2Rad, el = 13 * Mathf.Deg2Rad; var fw = Quaternion.Euler(0, na.b.bo ?? na.T.eulerAngles.y, 0); var c = na.P + fw * V(0, pY + .018f, pZ - .03f) + fw * ofs * .55f; if (!nol && beon == 7) c += Vector3.up * .05f; if (nol && robo) c += Vector3.up * .03f; var v = fw * V(Mathf.Sin(az) * Mathf.Cos(el), Mathf.Sin(el), Mathf.Cos(az) * Mathf.Cos(el)); j.Kamera(c + v * .74f * kamT, c, 34, 1.5f);
        }
        // ── 시험 손 ──
        bool robot_ => j.robot; bool botKey; float botT; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            botT += dt; if (nol) { float bk = Mathf.Repeat(botT, 1.3f) < .16f ? 3.2f : .35f; mv = new Vector2(Mathf.Cos(Mathf.Floor(botT / 1.3f) * 3.1416f) * bk, Mathf.Sin(botT * 3.1f) * .3f) * dt; if (nolT > 3.4f) { botKey = true; } if (nolT > 1 && nolT < 2.4f) go = new Vector2(1, .3f); return; } if (gaT > 0 || sai >= 0 || saeT < Mathf.Lerp(.5f, .10f, skill) && u == (jjok > 0 ? 0 : 1)) { mv = Vector2.zero; return; } mv = dir * Mathf.Lerp(.5f, 1.3f, skill) * dt;
        }
    }
}
