using System.Collections.Generic;
using UnityEngine;

// 중심 독수리. 마우스가 손끝. 부리 끝만 대고 있어도 안 떨어지고, 옮기면 날아가는 것처럼 기우뚱하다가 다시 섬. 확 움직이면 떨어져서 다른 손이 받음
// 왼쪽 단추는 날개 톡(빙글). 위로 톡 올리면 떠올랐다가 도로 앉음. 더 올리면 코끝으로 옮겨 타고, 코가 간지러워서 재채기하면 튀어 올라 머리에 앉음
// 애들은 손가락을 내밀어 달라고 하고, 옆에서 후 불고, 동수는 머리에 얹힌 줄 모르고 일어남
public partial class Jangnan
{
    public class NolDok : Nol
    {
        // 내 손끝, 내 코, 내 머리, 딴 애 손끝, 딴 애 머리, 허공, 왼손에 받음, 바닥, 줍는 중
        enum K { Son, Ko, Meo, Nam, NamM, Gong, Bat, Badak, Jup } K k; float t;
        public override string Dan => k switch { K.Son => tokT >= 0 ? "독수리톡" : kk > .3f ? "독수리코로" : "독수리손끝", K.Ko => jae >= 0 ? "독수리재채기" : "독수리코", K.Meo => "독수리머리", K.Nam => "독수리남손", K.NamM => "독수리남머리", K.Gong => nak ? "독수리떨어짐" : "독수리뜸", K.Bat => "독수리받음", K.Badak => "독수리바닥", _ => "독수리줍기" };
        public override bool Swim => (k == K.Son || k == K.Ko && jae < 0) && Mathf.Abs(yr) < 300 && jit is 0 or 1;

        // ── 손가락 뼈 ── 주먹에서 검지만 폄. 끝 자리는 손 뼈에서 잼
        class Ppyeo
        {
            public Transform h, a, b, lo; Quaternion ra, rb; Vector3 tip; public float w; public Vector3 off = new Vector3(.045f, 0, 0);      // off는 손바닥 가운데에서 검지 끝까지(손가락 쪽, 손바닥 쪽, 옆)
            public Ppyeo(FolkAnim f, int i)
            {
                string s = i == 0 ? "L" : "R"; var m = f.GetComponentInChildren<SkinnedMeshRenderer>(); var bs = m.bones; var bp = m.sharedMesh.bindposes; int I(string n) => System.Array.FindIndex(bs, x => x && x.name == n); int hi = I("Hand" + s), ai = I("IdxA" + s), bi = I("IdxB" + s), li = I("ArmL" + s); h = bs[hi]; a = bs[ai]; b = bs[bi]; if (li >= 0) lo = bs[li];
                ra = (bp[hi] * bp[ai].inverse).rotation; rb = (bp[ai] * bp[bi].inverse).rotation; var pa = (bp[hi] * bp[ai].inverse).GetPosition(); var pb = (bp[hi] * bp[bi].inverse).GetPosition(); tip = pa + (pb - pa) * 1.95f;
            }
            public void Pyeo() { if (w <= 0) return; a.localRotation = Quaternion.Slerp(a.localRotation, ra, w); b.localRotation = Quaternion.Slerp(b.localRotation, rb, w); }
            public Vector3 Tip => h.TransformPoint(tip); public Vector3 Fore => lo ? (h.position - lo.position).normalized : Vector3.up;
            public void Jae(Ttwigi.TamJang q, int i) { q.Sonba(i, out var c, out var z, out var n); var d = Tip - c; off = new Vector3(Vector3.Dot(d, z), Vector3.Dot(d, n), Vector3.Dot(d, Vector3.Cross(z, n))); }
        }
        readonly Dictionary<Ae, Ppyeo[]> pp = new Dictionary<Ae, Ppyeo[]>(); Ppyeo Pp(Ae e, int i) { if (!pp.TryGetValue(e, out var p)) pp[e] = p = new[] { new Ppyeo(e.f, 0), new Ppyeo(e.f, 1) }; return p[i]; }
        // 검지 끝을 x에. 손가락은 위로 세우되 팔뚝 쪽으로 조금 눕혀서 손목이 덜 꺾이게
        void Kkeut_(Ae e, int i, Vector3 x, Vector3 na_, Vector3 el, float nup = .38f, Vector3? jj = null)
        {
            var p = Pp(e, i); var z = jj ?? Vector3.Slerp(Vector3.up, p.Fore, nup); var n = na_.normalized; z = Vector3.ProjectOnPlane(z, n).normalized; var c = x - z * p.off.x - n * p.off.y - Vector3.Cross(z, n) * p.off.z; e.SonW(i, c, n, z, .88f, 0, el);
        }

        // ── 독수리 ── th는 기운 만큼(세상 x, z. 라디안), yaw는 부리가 보는 쪽 반대
        Transform dok; Vector2 th, tw; float yaw, yr; Vector3 piv, off, was, pv, bodyWas; int sae; float bv, grace; Vector3 gv, gw, gaso; Quaternion gq; bool nak, bad, meoro; int yeon; float gongT;
        const float Om = 6.4f, Neom = 50 * Mathf.Deg2Rad;
        // ── 손 ──
        float koG, gok, gop, goj, swi, hx, hy, kk, floor, seo, seoBest, geotT, camT, swim_, meoT; bool cam_; float cy; int nakN, badN, koN, tokN, gongN;
        float tokT = -1; bool tokD, tokQ, botTok; float koT, kx, acc, gaj = -1, jae = -1, jaeAt = 5; int jaeN; float gaman; Chul cx, cz, dn, br; Vector3 ltp, ltn, ltz; float ltc; bool ltS;
        Texture2D nun, nunIs; string pyo; readonly Dictionary<Ae, float> eolT = new Dictionary<Ae, float>();

        public override void Sijak()
        {
            floor = na.P.y; dok = j.Mul("dsm"); dok.name = "중심 독수리"; cy = j.Lens.transform.eulerAngles.y; yaw = cy + 40; sae = 3; hx = 0; hy = .01f; grace = .6f; ga = na.P; na.Jit("독수리 얹기", Mom, .3f); j.Snd("rustle", na.P, .25f, 1.4f); K_(K.Son); na.Eol(0);
            foreach (var e in ae) { if (e.na) continue; e.v = 1.8f; e.meot = .10f; e.gada = Jari(e); e.Eol(0); e.Seo("독수리 구경"); } jitT = 2.6f; jitN = cha;
        }
        public override void Kkeut() { if (dok) Destroy(dok.gameObject); j.KamKkeut(); if (nunIs) na.f.Over(null); nunIs = null; foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); e.Eol(0); } }
        void K_(K n) { k = n; t = 0; }
        // 새 자리에 앉음. 있던 데서 짧게 미끄러져 붙음
        void Anja(K n) { K_(n); off = piv - Jari_(); sae = 2; bv = 0; nak = false; }

        // 앉은 자리
        Vector3 Ko(Ae e) => e.b.Spot(Jase.Head, new Vector3(0, .100f, .132f)); Vector3 Meori_(Ae e) => e.b.Spot(Jase.Head, new Vector3(0, e.who == "현우" ? .327f : e.who == "덕배" ? .332f : e.who == "나" ? .362f : .378f, -.014f));
        Vector3 Jari_() => k switch { K.Ko => Ko(na), K.Meo => Meori_(na), K.Nam => Pp(nam, ni).Tip, K.NamM => Meori_(nam), _ => Pp(na, 0).Tip };
        static float Mul_(float x, float l) => l * (float)System.Math.Tanh(x / l);      // 끝에 가까울수록 뻑뻑하게

        // ── 내 몸 ──
        Vector3 Nun_() => na.P + na.T.right * (.110f - .04f * swi) + na.T.forward * (.200f - .035f * swi + .035f * S((hy - .01f) / .06f)) + j.CamR * (hx > 0 ? Mul_(hx, .16f) : Mul_(hx, .24f)) * (1 - .6f * swi) + Vector3.up * (.900f + (hy > 0 ? hy : Mul_(hy, .085f)) * (1 - swi) - .14f * swi + na.b.Bak * .007f);
        Vector3 KoY => Ko(na) + na.T.right * .010f + Vector3.up * .010f;      // 코 바로 옆 위
        Vector3 SonX()
        {
            var x = Nun_(); if (geon is Vector3 g) { var d = x - g; float l = new Vector2(Vector3.Dot(d, j.CamR), d.y).magnitude; x = Vector3.Lerp(x, g, S(1.25f - l / .10f)); } if (dang > 0 && nam != null) x = Vector3.Lerp(x, Pp(nam, ni).Tip, S(dang)); x = Vector3.Lerp(x, KoY, S(kk * 1.15f - .1f));
            var s = na.L(.112f, .87f, .01f); var w = x - Vector3.Slerp(Vector3.up, na.D(-.93f, -.10f, -.12f), S(kk * 1.3f)) * .080f - s; float l_ = Mathf.Lerp(.272f, .300f, kk); if (w.magnitude > l_) x += w.normalized * l_ - w; return x;
        }
        void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; float x = q.Sec, nl = k == K.Ko ? 1 : k is K.Son ? S(kk) : 0, jp = k == K.Jup ? S(t / .24f) * (1 - S((t - .34f) / .30f)) : 0, me = k == K.Meo || meoro && k == K.Gong ? 1 : 0; var lat = e.T.InverseTransformDirection(j.CamR); float gx = cx.To(k is K.Ko or K.Meo ? kx : hx * .16f, 8, .9f, dt), sum = Mathf.Sin(x * 2.1f);
            // 재채기. 에… 하고 젖혔다가 확 숙임
            float jh = 0, jk = 0, jd = 0; if (jae >= 0) { jh = S(jae / .85f) * (1 - S((jae - .95f) / .05f)); jk = S((jae - .95f) / .07f) * (1 - S((jae - 1.10f) / .32f)); jd = jh * Mathf.Sin(jae * 43) * .7f; }
            float ddu = k == K.Meo && gaj >= 0 ? S(gaj / .16f) : 0; float bw = cz.To(nl, 7, .8f, dt); if (jae >= .95f) bw *= 1 - S((jae - .95f) / .06f);
            q.Eong(lat.x * gx * .8f, -.012f - .030f * bw - .205f * jp - .05f * jk + .003f * sum + dn.To(0, 3.4f, .4f, dt), lat.z * gx * .5f + .035f * bw - .06f * jp - .03f * jk);
            q.Deung(3 - 19 * bw - 7 * jh + 40 * jk + 50 * jp + 12 * ddu + .8f * sum, (k == K.Son ? -hx * 95 : 0) * (1 - bw), -lat.x * gx * 46 - th.x * lat.x * 7 * bw); q.Gogae(-2, 0, 0); gok = Mathf.Max(Mathf.Max(bw, jae >= .9f && jae < 1.45f ? 1 - S((jae - 1.15f) / .3f) : 0), Mathf.Max(ddu, k == K.Meo || meoro ? .9f : 0)); gop = (-3 - 60 * bw - 6 * jh + 32 * jk + jd + 32 * ddu); goj = jd * .6f - lat.x * gx * 60;
            for (int i = 0; i < 2; i++) { q.Bal(i, .045f + .03f * bw + .02f * me, 0, i == 0 ? .02f + .07f * jp : -.02f - .06f * jp, 10 * jp * (i == 1 ? 1 : 0), 13, .28f + .3f * jp); }
            na.bora = bw > .25f || k == K.Meo || meoro && k == K.Gong && t < .5f ? (Vector3?)null : dok.position + Vector3.up * .015f;

            // 오른손. 검지를 세움. 코나 머리에 얹었을 땐 두 팔을 벌려 중심을 잡음
            bool beol = k is K.Ko or K.Meo || meoro && k == K.Gong; float hh = k == K.Ko && gaj >= 0 ? S(gaj / .18f) : 0; Pp(e, 0).w = Mathf.MoveTowards(Pp(e, 0).w, beol && gaj < 0 || k == K.Meo ? 0 : 1, dt / .10f);
            if (!beol || hh > 0) { var X = beol ? KoY : SonX(); if (hh is > 0 and < 1) X = Vector3.Lerp(e.L(.20f, .88f, .20f), X, hh); float yp = beol ? 1 : S(kk * 1.3f); Kkeut_(e, 0, X, Vector3.Slerp(e.D(-1, 0, .12f), e.D(-.05f, -.80f, .60f), yp), Vector3.Slerp(new Vector3(.42f, -1, -.05f), new Vector3(1, -.45f, .25f), yp), .40f, yp > 0 ? Vector3.Slerp(Vector3.Slerp(Vector3.up, Pp(e, 0).Fore, .40f), e.D(-.93f, -.10f, -.12f), yp) : (Vector3?)null); }
            else { float w = .020f * Mathf.Sin(x * 6.3f) + Mathf.Clamp(th.x, -.5f, .5f) * .10f; e.Son(0, new Vector3(.300f, .770f + w + .05f * me, .085f), new Vector3(.05f, -1, .05f), new Vector3(1, .10f, .35f), .02f, 0, new Vector3(.3f, -1, -.3f)); q.Pyeo(0); }
            // 왼손. 하는 일마다 자리를 주면 부드럽게 옮겨 감
            Vector3 p, n, z; float c; float hz = 13; Pp(e, 1).w = Mathf.MoveTowards(Pp(e, 1).w, tokT >= 0 ? 1 : 0, dt / .06f);
            if (tokT >= 0)
            {
                // 날개 끝을 바깥으로 톡. 닿는 때가 .075초
                float u = tokT < .075f ? S(tokT / .075f) * .5f : .5f + .5f * S((tokT - .075f) / .07f), ou = 1 - S((tokT - .15f) / .14f); var C = e.T.InverseTransformPoint(dok.position) + new Vector3(-.055f, .010f, Mathf.Lerp(-.045f, .040f, u)); z = new Vector3(.62f, .28f, .74f).normalized; n = Vector3.ProjectOnPlane(new Vector3(.25f, -.85f, .3f), z).normalized; var o = Pp(e, 1).off; p = C - z * o.x - n * o.y - Vector3.Cross(z, n) * o.z; p = Vector3.Lerp(new Vector3(-.120f, .745f, .175f), p, ou); c = .88f; hz = tokT < .16f ? 60 : 16;
            }
            else if (k == K.Gong && nak && !meoro || k == K.Bat && jwi == 0) { p = lb; n = new Vector3(.08f, 1, -.05f); z = Bz(); c = .10f; hz = k == K.Bat ? 40 : 20; }
            else if (k is K.Jup or K.Bat) { p = lb; n = new Vector3(0, -1, .05f); z = Bz(); c = .62f; hz = k == K.Bat ? 40 : 24; }
            else if (beol) { float w = .020f * Mathf.Sin(x * 6.3f + 2); p = new Vector3(-.300f, .770f - w - Mathf.Clamp(th.x, -.5f, .5f) * .10f + .05f * me, .085f); n = new Vector3(-.05f, -1, .05f); z = new Vector3(-1, .10f, .35f); c = .02f; hz = 9; }
            else { p = new Vector3(-.118f, .655f + .004f * sum, .190f); n = new Vector3(.62f, .75f, -.1f); z = new Vector3(.42f, .05f, .9f); c = .22f; hz = 9; }
            float ek = ltS ? Ex(hz, dt) : 1; ltS = true; ltp = Vector3.Lerp(ltp, p, ek); ltn = Vector3.Slerp(ltn, n, ek); ltz = Vector3.Slerp(ltz, z, ek); ltc = Mathf.Lerp(ltc, c, ek); e.Son(1, ltp, ltn, ltz, ltc, 0, new Vector3(-.55f, -.85f, -.15f)); if (beol && ltc < .06f) q.Pyeo(1);
        }
        Vector3 Bz() => new Vector3(.82f, .04f, .56f).normalized; Vector3 lb; int jwi;      // 왼손 자리(몸 기준), 0 손바닥에 얹음, 1 위에서 쥠
        // 왼손에 든 독수리. 부리가 손끝보다 앞으로 나와 있어서 검지에 바로 얹을 수 있음
        Vector3 Buri_(Vector3 palm) => jwi == 0 ? palm + Bz() * .078f + Vector3.up * .012f : palm + Bz() * .034f - Vector3.up * .030f;

        // ── 한 장 ──
        public override void Haru()
        {
            t += dt; grace -= dt; bool go = j.geot.sqrMagnitude > .04f, dul = k is K.Son or K.Ko or K.Meo or K.Nam or K.NamM; geotT = go ? Mathf.Max(0, geotT) + dt : Mathf.Min(0, geotT) - dt; Kam();
            float h = j.Nopi(na.P + Vector3.up); var g = j.gan * h; if (k is K.Bat or K.Jup or K.Badak || nak && k == K.Gong) hy = Mathf.MoveTowards(hy, Mathf.Min(hy, .02f), dt * .7f); gaman = g.magnitude > .0006f ? 0 : gaman + dt; bool tok = Pad.Click || botTok || Boot.Test && mak == 1 && R(0, 1) < dt * 2 || gaman > 5.5f && gaman - dt <= 5.5f; if (gaman > 11) gaman = .1f; botTok = false;
            switch (k)
            {
                case K.Ko:
                    koT += dt; if (gaj < 0) { kx = Mathf.Clamp(kx + g.x * .8f, -.085f, .085f); acc = Mathf.Clamp(acc - g.y, 0, .2f); if (acc > .055f && jae < .8f) { gaj = 0; jae = -1; } } else if ((gaj += dt) > .20f) { gaj = -1; hy = .125f; hx = 0; kk = 1; Anja(K.Son); Sori(Anjeum, .5f, 1.2f); break; }
                    if (tok && jae < 0 && gaj < 0) { na.b.Kkuk(1.5f); Tteo(new Vector3(0, .85f, 0)); yr += R(0, 1) < .5f ? 200 : -200; koro = true; }
                    if (jae < 0 && koT > jaeAt && gaj < 0) { jae = 0; Sori(Ee, .55f, 1); } if (jae >= 0) Jaechaegi(); break;
                case K.Meo:
                    kx = Mathf.Clamp(kx + g.x * .8f, -.085f, .085f); acc = Mathf.Clamp(acc - g.y, 0, .2f); if (gaj < 0 && (acc > .05f || t > 4.2f)) gaj = 0; if (gaj >= 0 && (gaj += dt) > .15f) { gaj = -1; Ppajim(Batkan(), true); } break;
                default:
                    hx = Mathf.Clamp(hx + g.x, -.30f, .22f); hy = Mathf.Clamp(hy + g.y, -.17f, .135f); break;
            }
            kk = k == K.Son && geon == null ? Mathf.InverseLerp(.070f, .118f, hy) : k == K.Ko ? 1 : 0;
            if (jae >= 0 && k != K.Ko) { jae += dt; if (jae > 1.5f) jae = -1; }
            // 톡
            if (kk > .25f) { tokT = -1; tokQ = false; } if (tok && k == K.Son && kk < .2f) { if (tokT < 0 || tokT > .16f) { tokT = 0; tokD = false; } else tokQ = true; } if (tokT >= 0) { tokT += dt; if (!tokD && tokT > .075f) { tokD = true; if (k == K.Son) { yr = Mathf.Min(yr + 430, 1500); tw += Seg(j.CamF) * .5f + Seg(j.CamR) * R(-.3f, .3f); tokN++; haem |= tokN > 1; Sori(Tok, .55f, R(.95f, 1.12f)); if (yr > 1100) Hae_("독수리빙글", 0); } } if (tokT > .30f) { tokT = -1; if (tokQ && k == K.Son) { tokT = 0; tokD = false; } tokQ = false; } }
            j.Geotda(k is K.Son ? 1.35f : k is K.Ko or K.Meo ? .75f : 1.1f, -9); swi = Mathf.MoveTowards(swi, k is K.Nam or K.NamM && jit != 3 ? 1 : 0, dt / .30f); if (!dul && k != K.Gong || jae > .5f) na.b.gal = Vector3.zero; if (k == K.Badak) Juuro();
            if (k == K.Son) { seo += dt; seoBest = Mathf.Max(seoBest, seo); if (seo > 3) haem = true; if (seo > 9 && seo - dt <= 9) Hae_("독수리오래", 0); }
            Pyojeong(); if (ae.Count > 1) Aedeul(); j.last = $"독수리 제일 오래 {seoBest:0}초, 톡 {tokN}, 띄우기 {gongN}, 코 {koN}, 재채기 {jaeN}, 떨어뜨림 {nakN}(받음 {badN})";
        }
        static Vector2 Seg(Vector3 v) => new Vector2(v.x, v.z); bool koro;

        // 코앞에서 봄. 걸으면 평소 카메라
        void Kam()
        {
            if (cam_ && geotT > .30f) { cam_ = false; j.KamKkeut(); } if (!cam_) { if (geotT > -.55f && T > .5f || geotT > 0) return; cam_ = true; cy = j.Lens.transform.eulerAngles.y; }
            var f = Quaternion.Euler(0, cy, 0) * Vector3.forward; var r = Quaternion.Euler(0, cy, 0) * Vector3.right; float low = k is K.Badak or K.Jup ? 1 : 0, near = jit == 0 ? 0 : 1; camT = Mathf.Lerp(camT, jit == 5 ? 2.3f : near, Ex(1.6f, dt)); swim_ = Mathf.Lerp(swim_, low, Ex(4, dt)); meoT = Mathf.Lerp(meoT, k == K.Meo || meoro || jae > .5f || jit == 5 && jt > 1.5f || jit == 8 && jt < .3f ? 1 : 0, Ex(6, dt)); float D = 1.20f + .18f * camT + .50f * swim_ + .14f * meoT; var c = na.P + r * (-.055f - .085f * camT); c.y = floor + .995f - .02f * camT - .25f * swim_ + .125f * meoT; var p = c - f * D; p.y += .25f; if (ae.Count > 1) p = j.Teulan(p); j.Kamera(p, c, 27, 2.1f + 2.5f * meoT);
        }

        // ── 물리 ── 손이 자리를 잡은 다음, 부리가 닿은 데가 진짜로 간 만큼 흔들림
        public override void Late()
        {
            foreach (var x in pp) for (int i = 0; i < 2; i++) { x.Value[i].Pyeo(); x.Value[i].Jae(x.Key.b, i); }
            if (gok > .01f) { var hb = na.f.HeadBone; var w = na.T.rotation * Quaternion.Euler(gop, 0, goj) * Quaternion.Inverse(na.b.Turn(Jase.Head)) * hb.rotation; hb.rotation = Quaternion.Slerp(hb.rotation, w, gok); }      // 걷는 몸은 고개를 앞으로 되돌려 놓으니 여기서 젖힘
            switch (k)
            {
                case K.Son: case K.Ko: case K.Meo: case K.Nam: case K.NamM: Seon(); break;
                case K.Gong: Gong(); break;
                case K.Bat: Badeun(); break;
                case K.Badak: Badak_(); break;
                case K.Jup: Jupgi(); break;
            }
            if (nun != nunIs) { nunIs = nun; na.f.Over(nun); }
        }
        Quaternion Rot() { float a = th.magnitude; var y = Quaternion.Euler(0, yaw, 0); return a < .0005f ? y : Quaternion.AngleAxis(a * Mathf.Rad2Deg, new Vector3(th.y, 0, -th.x) / a) * y; }
        void Heundeul_(float dt, Vector2 bias)
        {
            int n = Mathf.CeilToInt(dt / .004f); float s = dt / n, gy = Mathf.Clamp(yr * Mathf.Deg2Rad * .16f, -3.4f, 3.4f), c = 1.05f + .4f * Mathf.Abs(gy); for (int i = 0; i < n; i++) { var d = th - bias; float m = d.magnitude; var pull = m > .001f ? d / m * Mathf.Sin(Mathf.Min(m, 1.5f)) : d; tw += (-Om * Om * pull - tw * c + new Vector2(-tw.y, tw.x) * gy) * s; th += tw * s; } yr = Mathf.MoveTowards(yr * Mathf.Exp(-.40f * dt), 0, 16 * dt); yaw += yr * dt;
        }
        // 어디에 앉아 있을 때
        void Seon()
        {
            var a = Jari_(); var who = k is K.Nam or K.NamM ? nam : na; if (sae > 0) { sae--; was = a; pv = Vector3.zero; bodyWas = who.P; } var v = (a - was) / dt - (who.P - bodyWas) / dt * .62f; was = a; bodyWas = who.P; v = Vector3.ClampMagnitude(v, 4); var o = pv; pv = Vector3.Lerp(pv, v, Ex(26, dt)); var dv = Vector3.ClampMagnitude(pv - o, 1.6f); float ka = (grace > 0 ? .30f : .74f) * (k is K.Ko or K.Meo ? .8f : k == K.Son ? 1 : .6f); tw += Seg(dv) * (Om * Om / 9.8f * ka);
            // 가만있어도 바람에 살짝
            float now = Time.time; tw += new Vector2(Mathf.PerlinNoise(now * .55f, 3) - .5f, Mathf.PerlinNoise(7, now * .5f) - .5f) * (.85f * dt); bool co = k == K.Ko || k == K.Son && kk > .15f; float w = k is K.Ko or K.Meo || co ? na.T.eulerAngles.y + 180 : cy + 40 + 34 * Mathf.Sin(now * .23f); if (Mathf.Abs(yr) < 90 || co) yr += (Mathf.DeltaAngle(yaw, w) * (co ? 26 : 1.1f) - yr * (co ? 7 : .9f)) * dt;
            Heundeul_(dt, k == K.Ko ? Seg(na.T.forward) * .30f : Vector2.zero); off *= Mathf.Exp(-22 * dt); piv = a + off; dok.SetPositionAndRotation(piv, Rot());
            // 손끝이 갑자기 서거나 내려가면 붕 뜸
            float vy = Mathf.Max(-.5f, pv.y); bv = Mathf.Max(vy, bv - 9.8f * dt); if (k == K.Son && grace <= 0 && kk < .05f && bv - pv.y > .62f && off.magnitude < .01f) { gongN++; Tteo(new Vector3(pv.x * .5f, Mathf.Clamp(bv * 1.15f, .75f, 1.65f), pv.z * .5f)); return; }
            if (th.magnitude > Neom) { bool nae = k is K.Son or K.Ko or K.Meo; Ppajim(null, nae && nakN % 4 != 2 && na.b.gal == Vector3.zero || !nae); return; }
            koG = k == K.Son && kk > .90f ? koG + dt : 0; if (koG > .06f && ((piv - Ko(na)).magnitude < .034f || koG > .30f)) { Anja(K.Ko); koN++; haem = true; koT = 0; kx = 0; acc = 0; gaj = -1; jae = -1; jaeAt = jaeN == 0 ? 3.4f : R(4.5f, 9); th *= .5f; Sori(Anjeum, .5f, .9f); if (koN == 1) Hae_("독수리코", 1); foreach (var e in ae) if (!e.na && jit < 2) Useo(e, 2, 1.1f); }
        }
        // 붕 뜸
        void Tteo(Vector3 v) { K_(K.Gong); nak = false; koro = false; gv = v; gongT = 0; }
        // 미끄러져 떨어짐. to를 주면 거기로 떨어짐
        void Ppajim(Vector3? to, bool bat)
        {
            var d = th.magnitude > .05f ? new Vector3(th.x, 0, th.y).normalized : na.T.forward; gq = Rot(); K_(K.Gong); nak = true; meoro = false; gongT = 0; gaso = Vector3.zero; nakN++; seo = 0; yeon = 0; bad = bat; gv = d * .28f + new Vector3(pv.x, 0, pv.z) * .35f; gv = Vector3.ClampMagnitude(gv, .75f) + Vector3.up * .1f; if (to is Vector3 p) { float s = Ddae(p.y); var w = p - piv; w.y = 0; bool meol = w.magnitude > .32f; gaso = meol ? w * (1.3f / (s * s)) : Vector3.zero; gv = w / s * (meol ? .35f : 1) + Vector3.up * .1f; }      // 멀면 비스듬히 곧게 떨어져서 내 얼굴 앞을 안 지남
            var ax = Vector3.Cross(Vector3.up, d); gw = ax * R(5, 8) + Vector3.up * (yr * Mathf.Deg2Rad * .5f); jwi = 0; tokT = -1; tokQ = false; lb = ltp; Sori(Tok, .22f, .7f); if (jit > 1 || to == null) foreach (var e in ae) if (!e.na && e != nam) { e.Eol(3); eolT[e] = .5f; } if (jit == 5) { jit = 8; jt = 0; } if (jit == 2 || jit == 3) Jit_(0, 3); if (jit == 1) Jit_(0, 1.5f);
        }
        const float Jung = 7.6f; float Ddae(float y) { float h = Mathf.Max(.02f, piv.y - y); return (gv.y > .5f ? gv.y / Jung : .013f) + Mathf.Sqrt(2 * h / Jung); }
        Vector3 Batkan() => na.L(-.035f, .665f, .250f);
        void Gong()
        {
            gongT += dt; gv.y -= Jung * dt; piv += gv * dt; if (!koro && !meoro) { var hc = na.b.Spot(Jase.Head, new Vector3(0, .16f, 0)); var hd = piv - hc; float hl = hd.magnitude; if (hl is > .01f and < .19f) piv += Ex(24, dt) * (.19f - hl) * (hd / hl); }      // 얼굴은 비켜 감
            if (!nak)
            {
                // 도로 손끝(코, 머리)으로. 조금 비껴가도 따라감
                var a = meoro ? Meori_(na) : koro ? Ko(na) : Pp(na, 0).Tip; var d = a - piv; float dy = -d.y; d.y = 0; var h = new Vector3(gv.x, 0, gv.z); if (!meoro || dy > .04f) h += (d * (meoro ? 95 : 130) - h * 15) * dt; gv = new Vector3(h.x, gv.y, h.z); Heundeul_(dt, Vector2.zero); th *= Mathf.Exp(-1.5f * dt); dok.SetPositionAndRotation(piv, Rot());
                if (gv.y < .25f && dy < .003f && d.magnitude < (meoro ? .06f : .042f)) { bool m = meoro; float sp = -gv.y; meoro = false; Anja(m ? K.Meo : koro ? K.Ko : K.Son); grace = .12f; tw += new Vector2(d.x, d.z) * 24; Sori(Anjeum, .35f + .3f * sp, m ? .75f : 1.15f); if (m) { kx = 0; acc = 0; gaj = -1; dn.v -= .5f; Meoriwi(); } else if (!koro) { yeon++; haem = true; if (yeon == 3 || yeon == 7) { Hae_("독수리띄움", 1); } } koro = false; return; }
                if (gv.y < 0 && dy < -.05f || gongT > 1.6f) { meoro = false; gq = Rot(); gaso = Vector3.zero; nak = true; bad = true; jwi = 0; nakN++; seo = 0; yeon = 0; lb = ltp; gw = new Vector3(R(-4, 4), 0, R(-4, 4)); }
                return;
            }
            // 떨어지는 중. 왼손이 밑으로 감
            gv += gaso * dt;
            float an = gw.magnitude; if (an > .01f) gq = Quaternion.AngleAxis(an * Mathf.Rad2Deg * dt, gw / an) * gq; dok.SetPositionAndRotation(piv, gq); var L = na.T.InverseTransformPoint(piv + new Vector3(gv.x, 0, gv.z) * Mathf.Clamp(Ddae(floor + .665f), 0, .4f)); var z = Bz(); var want = new Vector3(L.x, .655f, L.z) - z * .070f; var box = new Vector3(Mathf.Clamp(want.x, -.19f, .07f), .655f, Mathf.Clamp(want.z, .15f, .25f)); if (!bad) box += new Vector3(-.05f, -.02f, -.04f); lb = Vector3.Lerp(lb, box, Ex(22, dt));
            if (bad && (gaso == Vector3.zero || piv.y < na.P.y + .84f)) { var bb = Buri_(box); var to = na.L(bb.x, bb.y, bb.z); to.y = piv.y; var h = to - piv; piv += h * Ex(9, dt); }      // 받을 때는 손 쪽으로 조금 끌림
            if (bad && piv.y < na.P.y + .655f + .030f) { badN++; K_(K.Bat); gwas = gq; pwas = piv; na.b.Kkuk(-.5f); Sori(Tok, .5f, .82f); Sori("tok", .22f, 1.5f); return; }
            float g = Badak(piv + Vector3.up * .2f, floor); if (piv.y < g + .016f) { piv.y = g + .016f; K_(K.Badak); bounce = Mathf.Clamp(-gv.y * .28f, 0, .9f); gv = new Vector3(gv.x, 0, gv.z) * .5f; var f = gq * Vector3.back; f.y = 0; yaw = Mathf.Atan2(-f.x, -f.z) * Mathf.Rad2Deg; Sori(Tak, .6f, 1); if (bad == false) Hae_("독수리떨어짐", 0); }
        }
        Quaternion gwas; Vector3 pwas; float bounce;
        // 왼손에 받아서 검지로 도로 옮김
        void Badeun()
        {
            float mu = jwi == 0 ? .16f : .02f, u = S((t - mu) / .30f); na.b.Sonba(1, out var c, out var z, out var n); var fz = na.T.TransformDirection(Bz()); var tip = Pp(na, 0).Tip; var tl = na.T.InverseTransformPoint(tip); var palm = jwi == 0 ? tl - Bz() * .078f - Vector3.up * .012f : tl - Bz() * .034f + Vector3.up * .030f; if (t - dt <= mu) lb0 = lb; if (t > mu) lb = Vector3.Lerp(lb0, palm, u);
            var b = jwi == 0 ? c + z * .078f + n * .012f : c + z * .034f + n * .030f; var q = Quaternion.LookRotation(-z, jwi == 0 ? n : -n); float s = S(t / .12f); piv = Vector3.Lerp(pwas, b, s); gq = Quaternion.Slerp(gwas, q, s); dok.SetPositionAndRotation(piv, gq);
            if (u >= 1 && (piv - tip).magnitude < .045f || t > mu + .8f) { var up = gq * Vector3.up; float a = Mathf.Min(Mathf.Acos(Mathf.Clamp(up.y, -1, 1)), .45f); th = Seg(up).normalized * a; tw = new Vector2(R(-1, 1), R(-1, 1)) * .8f; yaw = Mathf.Atan2(z.x, z.z) * Mathf.Rad2Deg + 180; yr = 0; Anja(K.Son); grace = .35f; Sori(Anjeum, .5f, 1.1f); }
        }
        Vector3 lb0;
        void Badak_()
        {
            float g = Badak(piv + Vector3.up * .2f, floor) + .014f; bounce -= Jung * dt; piv += (gv + Vector3.up * bounce) * dt; if (piv.y <= g) { piv.y = g; if (bounce < -.35f) { bounce *= -.30f; Sori(Tak, .28f, 1.15f); } else bounce = 0; gv *= Mathf.Exp(-9 * dt); } gq = Quaternion.Slerp(gq, Quaternion.Euler(0, yaw, 0), Ex(11, dt)); dok.SetPositionAndRotation(piv, gq);
        }
        // 떨어진 데로 가서 주움
        void Juuro() { na.Yaw(piv); float l = na.Far(piv); if (l > .40f && t < 2.2f && t > .15f) { var d = piv - na.P; d.y = 0; na.b.gal = d.normalized * Mathf.Min(1.6f, .4f + l * 2); } else if (t > .38f) { K_(K.Jup); jwi = 1; lb = ltp; } }
        void Jupgi()
        {
            var bz = na.T.TransformDirection(Bz()); if (t < .27f) { var at = na.T.InverseTransformPoint(piv + gq * new Vector3(0, .034f, .030f)); at = new Vector3(Mathf.Clamp(at.x, -.24f, .16f), Mathf.Max(at.y, .03f), Mathf.Clamp(at.z, .12f, .42f)); lb = Vector3.Lerp(new Vector3(-.12f, .55f, .20f), at, S(t / .24f)); pwas = piv; gwas = gq; }
            else { if (t - dt < .27f) { lb0 = lb; j.Snd("rustle", piv, .18f, 1.7f); } lb = Vector3.Lerp(lb0, new Vector3(-.09f, .74f, .22f), S((t - .30f) / .30f)); na.b.Sonba(1, out var c, out var z, out var n); float s = S((t - .27f) / .10f); piv = Vector3.Lerp(pwas, c + z * .034f + n * .030f, s); gq = Quaternion.Slerp(gwas, Quaternion.LookRotation(-z, -n), s); dok.SetPositionAndRotation(piv, gq); if (t > .62f) { K_(K.Bat); pwas = piv; gwas = gq; } }
        }

        // ── 재채기 ── 간질간질하다가 에취. 독수리는 튀어 올라 머리 위에
        void Jaechaegi()
        {
            float o = jae; jae += dt; if (o < .95f && jae >= .95f) { jaeN++; Sori(Chwi, .8f, 1); j.Thud(.05f, .010f); var m = na.m.Lips; Ch.Spray(m, na.T.forward * 1.6f + Vector3.up * .3f, .5f, 9, .006f, .35f, new Color(.92f, .97f, 1, .7f), true); K_(K.Gong); nak = false; meoro = true; gongT = 0; gv = Vector3.up * 2.75f + na.T.forward * .95f; yr = R(0, 1) < .5f ? 900 : -900; tw = new Vector2(R(-2, 2), R(-2, 2)); foreach (var e in ae) if (!e.na) Useo(e, 3, .7f); }
        }
        void Meoriwi() { Hae_("독수리머리", 1); foreach (var e in ae) if (!e.na && jit < 2) Useo(e, 2, 1.6f); }
        void Useo(Ae e, int f, float s) { e.Eol(f); eolT[e] = s; if (f == 2) e.b.Kkuk(.9f); }

        // ── 얼굴 ── 코에 얹으면 눈이 가운데로, 머리에 얹으면 눈이 위로
        void Pyojeong()
        {
            nun = null; string p = null; if (k == K.Ko || k == K.Son && kk > .55f) { if (jae > .3f) p = "him"; else nun = Nunal(0); } else if (jae >= .95f && jae < 1.3f) p = "him"; else if (k == K.Meo || meoro && k == K.Gong) nun = Nunal(1); else if (k == K.Gong && nak) p = "eo"; else if (k == K.Badak) p = "aya"; else if (k == K.Son && (yeon > 0 && t < .5f || kk > .05f)) p = null; else if (k == K.Son && seo > 1.5f && pv.magnitude > .12f) p = "jip"; if (nun) na.Pyo(null); else na.Pyo(p, p == "jip" ? .25f : .12f); foreach (var e in new List<Ae>(eolT.Keys)) if ((eolT[e] -= dt) <= 0) { eolT.Remove(e); e.Eol(0); }
        }
        static readonly Texture2D[] mol = new Texture2D[2];
        static Texture2D Nunal(int i)
        {
            if (mol[i]) return mol[i]; if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return null; var a = Ilgi(Geurim.Get("Eolgul/boy_eo")); var b = Ilgi(Geurim.Get(i == 0 ? "Eolgul/boy_meong" : "Eolgul/boy_eo")); if (a == null || b == null) return null; int w = a.width; float s = w / 1024f; var p = a.GetPixels32(); var q = b.GetPixels32(); for (int n = 0; n < p.Length; n++) if (n / w < w - 665 * s) p[n] = q[n];      // 코 밑은 입만 바꿈
            foreach (int m in new[] { -1, 1 })
            {
                Vector2 c = new Vector2(m < 0 ? 304 : 717, 1024 - 541) * s, u = c + (i == 0 ? new Vector2(-m * 33, -24) : new Vector2(-m * 10, 40)) * s; int r = (int)(92 * s); for (int y = -r; y <= r; y++) for (int x = -r; x <= r; x++) { int X = (int)c.x + x, Y = (int)c.y + y; float e = new Vector2(x / (60f * s), y / (71f * s)).magnitude; if (e > 1.02f || X < 0 || Y < 0 || X >= w || Y >= w) continue; float d = new Vector2((X - u.x) / (24 * s), (Y - u.y) / (30 * s)).magnitude, l = new Vector2((X - u.x + 7 * s) / (8 * s), (Y - u.y - 11 * s) / (9 * s)).magnitude; Color col = Color.Lerp(new Color32(44, 28, 24, 255), new Color32(255, 250, 240, 255), Mathf.Clamp01((d - 1) * 9 * s * 2)); if (l < 1 && d < 1) col = new Color32(255, 250, 240, 255); p[Y * w + X] = Color.Lerp(col, p[Y * w + X], Mathf.Clamp01((e - .97f) * 20)); }
            }
            var t = new Texture2D(w, w, TextureFormat.RGBA32, true, false) { name = "몰린 눈" + i, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(p); t.Apply(true, true); Destroy(a); Destroy(b); return mol[i] = t;
        }
        static Texture2D Ilgi(Texture2D x) { if (!x) return null; var rt = RenderTexture.GetTemporary(x.width, x.width, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Graphics.Blit(x, rt); var o = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(x.width, x.width, TextureFormat.RGBA32, false, false); t.ReadPixels(new Rect(0, 0, x.width, x.width), 0, 0, false); t.Apply(); RenderTexture.active = o; RenderTexture.ReleaseTemporary(rt); return t; }

        // ── 애들 ── 한 번에 하나만 다가옴. 1 손가락 내밀고 기다림, 2 제 손에 올림, 3 돌려줌, 4 동수가 옆에 쪼그림, 5 머리에 얹힌 채 일어남(8은 떨어진 뒤), 6 불러 옴, 7 후
        Vector3 ga; int jit, ni, jitN, jin; float jt, jitT, dang; Ae nam; Vector3? geon; Vector3 nt; bool ipS, malD; readonly List<Ae> dda = new List<Ae>();
        static readonly Vector2[] ja = { new Vector2(-.70f, .66f), new Vector2(.62f, .62f), new Vector2(.36f, 1.18f), new Vector2(-.40f, 1.22f) };
        Vector3 R_ => Quaternion.Euler(0, cy, 0) * Vector3.right; Vector3 F_ => Quaternion.Euler(0, cy, 0) * Vector3.forward; Vector3 Jari(Ae e) => j.Teulan(ga + R_ * ja[e.Beon].x + F_ * ja[e.Beon].y); const float Je = -1;
        bool Hae_(string w, int kind) { if (ae.Count < 2) return false; var e = j.Malae(); return j.Hae(e, kind, w); }
        void Jit_(int n, float swi = 0) { if (n == 0 && nam != null) { nam.gada = Jari(nam); nam.v = 1.6f; nam.Pyo(null); nam.Seo("독수리 구경"); Pp(nam, 0).w = Pp(nam, 1).w = 0; nam = null; jitT = swi; } jit = n; jt = 0; dang = 0; geon = null; malD = false; }
        void Aedeul()
        {
            bool geo = na.b.gal != Vector3.zero; if (!geo && geotT < -.6f && na.Far(ga) > .5f) { ga = na.P; foreach (var e in ae) if (!e.na && e != nam) { e.v = 1.8f; e.gada = Jari(e); } } if (geo && na.Far(ga) > .35f && jit is 1 or 4 or 6 or 7) Jit_(0, 2.5f);
            foreach (var e in ae) { if (e.na || e == nam) continue; e.bora = dok.position; if (e.gada == null) { e.Yaw(e.P + (na.P - e.P).normalized * .8f - F_ * .45f); if (e.Far(Jari(e)) > .40f && !geo) { e.v = 1.5f; e.gada = Jari(e); } } e.Bikyeo(.6f); if (yr > 700) e.b.dolda = 1; }
            if (T > 1.2f && T - dt <= 1.2f) Hae_("독수리봄", 0); jt += dt; if (jit == 0) { if ((jitT -= dt) > 0 || k != K.Son || kk > .1f || geo || na.Far(ga) > .6f) return; Goreugi(); return; }
            var a = nam; const float s = Je; a.bora = dok.position;
            switch (jit)
            {
                case 1: case 6: case 4:
                    if (a.gada != null) { if (jt > 3) Jit_(0, 1); else jin = 0; return; } if (jin == 0) { jin = 1; jt = 0; if (jit == 1) { a.Jit("독수리 달라", Naemil, .24f, true); j.Hae(a, 1, "독수리나도"); a.Eol(2); } else if (jit == 4) { a.Jit("독수리 쪼그림", Jjogeuri, .35f, true); a.Eol(0); } else { a.Jit("독수리 불기", Hubul, .25f, true); jit = 7; } }
                    if (jit == 7) return; if (jit == 1) a.Yaw(na.P - F_ * .10f); else a.Yaw(na.P - F_ * .02f);
                    nt = na.P + R_ * (s * .270f) - F_ * .175f + Vector3.up * .915f; if (jt < .3f) return; geon = jit == 1 ? Pp(a, ni).Tip : Meori_(a); if (k != K.Son) { if (jt > 9) Jit_(0, 2); return; }
                    if ((Pp(na, 0).Tip - geon.Value).magnitude < .030f && off.magnitude < .02f) { bool mo = jit == 4; Jit_(mo ? 5 : 2); Anja(mo ? K.NamM : K.Nam); grace = .25f; Sori(Anjeum, .5f, mo ? .8f : 1.1f); haem = true; hy = Mathf.Min(hy, .03f); if (!mo) { j.Hae(a, 1, "독수리받음"); a.Pyo(null); a.Eol(3); } else foreach (var e in ae) if (!e.na && e != a) Useo(e, 2, 1.4f); }
                    else if (jt > (jit == 1 ? 6.5f : 7)) Jit_(0, 2.5f); return;
                case 2:
                    if (jt > .7f && jt - dt <= .7f) a.Eol(2); if (jt > 2.4f) { if (a.who == "덕배" && jitN % 2 == 1 || a.who == "동수") { tw += Seg(R_) * (dt * 26 * -s); if (!malD) { malD = true; a.Eol(3); } } else { jit = 3; jt = 0; } } return;
                case 3: dang = Mathf.MoveTowards(dang, jt > .15f ? 1 : 0, dt / .55f); if ((Pp(na, 0).Tip - Pp(a, ni).Tip).magnitude < .030f && jt > .3f || jt > 1.6f) { Anja(K.Son); grace = .3f; hx = s * .06f; hy = 0; Sori(Anjeum, .5f, 1.1f); a.Eol(2); Jit_(0, 4); } return;
                case 5:
                    if (jt > .9f && !malD) { malD = true; j.Hae(a, 1, "독수리얹힘"); a.Eol(3); } if (jt > 3.7f) { foreach (var e in ae) if (!e.na && e != a) Useo(e, 2, 1.2f); var p = a; Ppajim(Batkan(), true); p.Eol(0); } return;
                case 8: if (jt > .9f) Jit_(0, 3); return;      // 떨어진 다음에 제자리로
                case 7:
                    a.Yaw(dok.position); if (jt < .62f) a.Pyo("a", .1f); else if (jt < 1.15f) { a.Pyo("meong", .1f); if (!ipS) { ipS = true; j.Snd("blow", a.P, .5f, 1.25f); Ch.Spray(a.m.Lips, (dok.position - a.m.Lips).normalized * .9f, .12f, 7, .010f, .30f, new Color(1, 1, 1, .22f), false); } var d = dok.position - a.m.Lips; if (k == K.Son && d.magnitude < .46f && jt < 1.05f) { float f = 1 - d.magnitude / .62f; tw += Seg(d.normalized) * (15 * f * dt); yr += 900 * f * dt * -s; } } else if (jt > 1.3f) { a.Pyo(null); a.Eol(2); j.Hae(a, 0, "독수리후"); Jit_(0, 3.6f); } return;
            }
        }
        void Goreugi()
        {
            var l = new List<Ae>(); foreach (var e in ae) if (!e.na && e.gada == null) l.Add(e); if (l.Count == 0) return; int w = jitN % 3; Ae a = null; if (w == 1) a = l.Find(e => e.who == "동수"); else if (w == 2) { l.RemoveAll(e => e.who is "동수" or "지혜"); if (l.Count > 0) a = l[Random.Range(0, l.Count)]; } else { l.RemoveAll(e => dda.Contains(e) || e.who == "동수"); if (l.Count > 0) a = jitN == 0 ? l.Find(e => e.who == "지혜") ?? l[0] : l[Random.Range(0, l.Count)]; else dda.Clear(); } jitN++; if (a == null) { jitT = .5f; return; }
            nam = a; jit = w == 1 ? 4 : w == 2 ? 6 : 1; jt = 0; jin = 0; ipS = malD = false; if (w == 0) dda.Add(a); const float s = Je; ni = 0; a.v = 2.1f; a.meot = .06f; a.gada = j.Teulan(na.P + R_ * (s * (w == 1 ? .66f : w == 2 ? .60f : .62f)) - F_ * (w == 1 ? .14f : w == 2 ? .10f : .07f)); a.jit = ""; a.Seo("독수리 간다", .2f);
        }
        // 손가락을 내밀고, 올려 주면 숨을 죽이고 들고 있음. 돌려줄 땐 내 손끝으로
        void Naemil(Ttwigi.TamJang q, float d)
        {
            var e = nam; if (e == null || !ReferenceEquals(e.b, q)) return; float x = q.Sec, s = Sd(ni), up = jit == 2 ? S(jt / .5f) : 0, w = Mathf.Sin(x * 1.7f), ho = jit == 1 ? .006f * Mathf.Sin(x * 7) : 0; q.Eong(0, -.018f + .003f * w, .012f); q.Deung(9 - 3 * up, 0, 1.5f * w); q.Gogae(3, 0, 0); q.Bal(0, .04f, 0, .03f, 0, 12); q.Bal(1, .04f, 0, -.02f, 0, 12); Pp(e, ni).w = Mathf.MoveTowards(Pp(e, ni).w, 1, d / .12f);
            var to = nt + Vector3.up * (ho + .045f * up) + (e.P - na.P).normalized * (.05f * up) + F_ * (.012f * w * up); if (jit == 3) to = Vector3.Lerp(to, Nun_(), .35f * S(jt / .5f)); var sh = e.L(s * .112f, .87f, .02f); var v = to - Vector3.up * .08f - sh; if (v.magnitude > .27f) to += v.normalized * .27f - v; Kkeut_(e, ni, to, e.D(-s, 0, .10f), e.D(.35f * s, -1, -.05f), .42f); q.Nwa(1 - ni);
        }
        // 쪼그려 앉아 땅만 봄. 머리에 얹히면 눈만 올려 뜨고 천천히 일어남
        void Jjogeuri(Ttwigi.TamJang q, float d)
        {
            var e = nam; float x = q.Sec, u = jit == 8 ? 1 : jit == 5 ? S((jt - 1.7f) / 1.5f) : 0, m = 1 - u; q.Eong(0, -.335f * m - .01f, -.045f * m); q.Deung(43 * m + 1.2f * Mathf.Sin(x * 1.9f) * m, 0, 0); q.Gogae((jit == 5 ? 6 : 20) * m, 0, 0); for (int i = 0; i < 2; i++) if (m > .04f) q.Kkachi(i, .045f, i == 0 ? .015f : -.015f, .055f * m, 16); else q.Bal(i, .04f, 0, 0); if (e == null) return; e.bora = jit is 5 or 8 ? (Vector3?)null : e.L(.05f, 0, .45f);
            for (int i = 0; i < 2; i++) { float s = Sd(i); if (m > .3f) e.Son(i, new Vector3(s * (.060f + .09f * u), .285f + .40f * u, .250f - .17f * u), new Vector3(-s * .5f, -.6f, -.5f), new Vector3(-s * .75f, -.1f, .6f), .2f, .004f, new Vector3(s, -.3f, -.1f)); else q.Nwa(i); }
        }
        // 숨을 들이쉬었다가 후
        void Hubul(Ttwigi.TamJang q, float d)
        {
            float a = S(jt / .55f), b = S((jt - .60f) / .10f) * (1 - S((jt - 1.12f) / .15f)); q.Eong(0, -.02f - .02f * b, -.02f * a + .06f * b); q.Deung(8 - 13 * a * (1 - b) + 15 * b, 0, 0); q.Gogae(4 - 8 * a * (1 - b) + 6 * b, 0, 0); q.Bal(0, .04f, 0, .05f, 0, 12); q.Bal(1, .04f, 0, -.05f, 0, 12); if (nam != null) { nam.Heori(0); nam.Heori(1); }
        }

        // ── 소리 ── 속 빈 얇은 플라스틱
        void Sori(AudioClip c, float v, float p) => j.Snd(c, dok.position, v, p); void Sori(string n, float v, float p) => j.Snd(n, dok.position, v, p);
        static AudioClip Tok => Sfx.New("독수리 톡", .10f, (t, r) => (Mathf.Sin(6.2832f * 1320 * t) * .42f + Mathf.Sin(6.2832f * 2510 * t) * .20f) * Mathf.Exp(-t * 70) + Nz(r) * .30f * Mathf.Exp(-t * 420));
        static AudioClip Anjeum => Sfx.New("독수리 앉음", .07f, (t, r) => Mathf.Sin(6.2832f * (760 - 1500 * t) * t) * .34f * Mathf.Exp(-t * 95) * Mathf.Clamp01(t * 900) + Nz(r) * .10f * Mathf.Exp(-t * 380));
        static AudioClip Tak => Sfx.New("독수리 바닥", .24f, (t, r) => { float s = 0; for (int i = 0; i < 3; i++) { float q = t - i * .052f; if (q > 0) s += (Mathf.Sin(6.2832f * (980 + 210 * i) * q) * .5f + Mathf.Sin(6.2832f * (2150 + 330 * i) * q) * .25f + Nz(r) * .35f * Mathf.Exp(-q * 300)) * Mathf.Exp(-q * 62) * (1 - i * .3f); } return Mathf.Clamp(s, -1, 1) * .8f; });
        static float c1, c2; static float Moeum(float p, float f1, float f2) { float s = 0; for (int i = 1; i < 12; i++) { float f = i, a = Mathf.Exp(-Mathf.Pow((i - f1) / .9f, 2)) + .5f * Mathf.Exp(-Mathf.Pow((i - f2) / 1.3f, 2)) + .10f / i; s += Mathf.Sin(6.2832f * p * f) * a; } return s; }
        static AudioClip Ee => Sfx.New("독수리 에에", .84f, (t, r) => { float u = t < .34f ? t / .34f : (t - .42f) / .42f; if (u is < 0 or > 1) return 0; float hi = t < .34f ? 0 : 1; c2 += (300 + 34 * hi + 60 * u * (1 + hi)) / 44100f; return Moeum(c2, 1.8f, 6.2f) * Mathf.Sin(u * Mathf.PI) * (.13f + .06f * hi) + Nz(r) * .05f * Mathf.Sin(u * Mathf.PI); });
        static AudioClip Chwi => Sfx.New("독수리 에취", .50f, (t, r) => { float x = Nz(r); c1 += (x - c1) * .50f; float a = t < .08f ? Mathf.Sin(t / .08f * Mathf.PI) : 0, b = t > .06f ? Mathf.Exp(-(t - .06f) * 11) * Mathf.Clamp01((t - .06f) * 90) : 0; return Mathf.Clamp(a * Moeum(t * 420, 1.6f, 5) * .30f + b * ((x - c1) * .85f + Moeum(t * (430 - 300 * t), 1, 4) * .16f), -.95f, .95f); });

        // ── 시험 손 ── 잘하는 손은 살살 돌아다니고 톡 치고 코에 올림. 서툰 손은 들쭉날쭉 확확
        float mt, mgo; int mk = boja; Vector2 mw; static int boja, cha; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            mt += dt; float h = j.Nopi(na.P + Vector3.up), v = Mathf.Lerp(.85f, .30f, skill); var at = new Vector2(hx, hy); if (mt > (mk == 3 ? 5.5f : 1.3f)) { mt = 0; mk++; if (mk > 8) mk = 0; mw = new Vector2(R(-.15f, .10f), R(-.05f, .05f)); if (mk is 1 or 5) botTok = true; if (mk == 6 && R(0, 1) < .7f) mgo = .9f; }
            if (k is K.Ko or K.Meo) { mv = new Vector2(Mathf.Cos(T * 2.3f) * .09f, k == K.Ko && koT > 7 ? -.2f : 0) * dt / h; return; } if (geon is Vector3 g && k == K.Son) { var d = g - Pp(na, 0).Tip; mw = at + new Vector2(Vector3.Dot(d, j.CamR), d.y); mk = 0; mt = 0; }
            else if (mk == 3 && jit is 0) { mw = new Vector2(.05f, .135f); v = .22f; } else if (mk is 1 or 5 && mt is > .45f and < .47f) botTok = true; else if (mk is 7 or 8) { mw.y = mt < .5f ? -.03f : mt < .60f ? .06f : -.02f; if (mt is > .5f and < .6f) v = 1.35f; }
            if (skill < .5f) { mw += Random.insideUnitCircle * (.8f * (1 - skill) * dt); v *= 1 + 1.6f * Mathf.Max(0, Mathf.Sin(T * 3.1f)); } mv = Vector2.ClampMagnitude(mw - at, v * dt) / h; if ((mgo -= dt) > 0) go = new Vector2(T % 10 < 5 ? .2f : -.2f, T % 10 < 5 ? 1 : -1);
        }
    }
}
