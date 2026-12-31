using System.Collections.Generic;
using UnityEngine;

// 요요. 마우스가 곧 요요 쥔 손. 아래로 휙이면 손바닥이 뒤집히면서 풀려 내려가 밑에서 헛돌고, 위로 톡이면 감기며 올라와 손바닥에 착
// 너무 오래 두면 힘이 빠져 축 늘어짐(왼손으로 잡고 돌돌 감음). 헛돌 때 손을 낮춰 바닥에 대면 강아지 산책, 옆으로 흔들면 그네가 되고 잘 흔들면 한 바퀴 돎
// 너무 세게 채면 이마에 콩. 덕배는 도는 걸 잡으려고 하고, 지혜는 산책 나온 요요를 부르고, 현우는 몇 초 돌았나 셈
public partial class Jangnan
{
    public class NolYoyo : Nol
    {
        // 손에 쥠, 손을 뒤집는 중, 내려감, 밑에서 헛돎, 올라옴, 힘 빠짐, 이마로 날아감, 도로 감기, 덕배가 잡음
        enum K { Son, Nae, Naeryeo, Jam, Olla, Him, Ima, Gam, Japhim }
        const float Len = .540f, R0 = .0283f, Swi = .74f, Dwi = .655f, Mit = .495f, Wi = .87f;      // 줄 길이, 요요 반지름, 쥐고 쉴 때랑 던진 다음 손 높이, 손이 갈 수 있는 제일 아래랑 위
        const int N = 22;
        K k; float t, him, L, vL, spin, spin0, slept, pi, tung0, gak, hy = Swi, hx, gan0, bul, floor, apo, bang, sw, geo, dogT, tilt, tugIn = -1, tugHim, jari, soT, swiT, kam, geotT, ky, wG, aA, aB, imaT, heot; bool jun, bonk, ddang, dogOn, cheot = true; Chul tung, meori, son;
        Vector3 p, v, H, Hw, A, up = Vector3.up, pw, dog, ctr, ctrA, ctrUp, p0, lh, lhN, lhZ, fw; Vector3[] pt, pq; Transform yo, go; Cord jul; Material julM; Transform fa, fb, ga_, gb_; AudioSource um, gul; readonly Hwi hwi = new Hwi(); int beon, dogN, dolN, imaN, japN; float best; readonly HashSet<Ae> bon = new HashSet<Ae>();
        public override string Dan => k switch { K.Son => "요요쥠", K.Nae or K.Naeryeo => "요요내려감", K.Jam => dogOn ? "요요산책" : "요요잠", K.Olla => "요요올라옴", K.Gam => "요요감기", K.Ima => "요요이마", K.Japhim => "요요잡힘", _ => "요요멈춤" }; public override bool Swim => k == K.Son;
        bool Dolgo => k is K.Naeryeo or K.Jam or K.Olla;

        // ── 이 물건 소리 ── 줄 풀리는 소리, 끝에서 탁, 손바닥에 착, 이마에 콩, 헛도는 소리, 바닥 구르는 소리
        static AudioClip Pul { get { float lo = 0; return Sfx.New("요요 풀림", .24f, (t, r) => { float u = t / .24f, g = Mathf.Repeat((70 + 150 * u) * t, 1); lo += (Nz(r) - lo) * .30f; return lo * 1.9f * (.16f + .34f * Mathf.Exp(-g * 6)) * Mathf.Sin(Mathf.Clamp01(u * 1.02f) * Mathf.PI) * .8f; }); } }
        static AudioClip Kkeut_ => Sfx.New("요요 끝", .16f, (t, r) => (Mathf.Sin(6.2832f * 1720 * t) * .30f + Mathf.Sin(6.2832f * 2630 * t) * .16f) * Mathf.Exp(-t * 85) + Nz(r) * .4f * Mathf.Exp(-t * 320) + Mathf.Sin(6.2832f * 240 * t) * .24f * Mathf.Exp(-t * 48));
        static AudioClip Chak => Sfx.New("요요 착", .20f, (t, r) => Nz(r) * .45f * Mathf.Exp(-t * 170) + Mathf.Sin(6.2832f * (610 - 700 * t) * t) * .42f * Mathf.Exp(-t * 60) + Mathf.Sin(6.2832f * 185 * t) * .45f * Mathf.Exp(-t * 34));
        static AudioClip Kong_ => Sfx.New("요요 이마", .24f, (t, r) => Mathf.Sin(6.2832f * (415 - 260 * t) * t) * .75f * Mathf.Exp(-t * 26) + Mathf.Sin(6.2832f * 1130 * t) * .20f * Mathf.Exp(-t * 70) + Nz(r) * .35f * Mathf.Exp(-t * 260));
        static AudioClip Um => Sfx.New("요요 돎", 1, (t, r) => (Mathf.Sin(6.2832f * 112 * t) * .30f + Mathf.Sin(6.2832f * 224 * t) * .17f + Mathf.Sin(6.2832f * 449 * t) * .08f) * (.72f + .28f * Mathf.Sin(6.2832f * 19 * t)) + Nz(r) * .012f);
        static AudioClip Gul { get { float lo = 0; return Sfx.New("요요 구름", 1, (t, r) => { float g = Mathf.Repeat(t * 27 + .1f * Mathf.Sin(6.2832f * 3 * t), 1); lo += (Nz(r) - lo) * .24f; return lo * 2.2f * (.10f + .42f * Mathf.Exp(-g * 7)) + Mathf.Sin(6.2832f * 146 * t) * .16f; }); } }
        AudioSource Dolgi(string n, AudioClip c) { var a = new GameObject(n).AddComponent<AudioSource>(); a.clip = c; a.loop = true; a.spatialBlend = 0; a.volume = 0; a.transform.SetParent(j.transform, false); return a; }

        public override void Sijak()
        {
            floor = na.P.y; ky = j.Lens.transform.eulerAngles.y; foreach (var x in na.f.GetComponentsInChildren<Transform>()) if (x.name == "FinAL") fa = x; else if (x.name == "FinBL") fb = x; yo = j.Mul("yo0"); go = j.Mul("yoh"); julM = new Material(St.Plain(new Color32(246, 242, 228, 255), .15f)); jul = new Cord(j.transform, julM, N, 6); pt = new Vector3[N]; pq = new Vector3[N]; um = Dolgi("요요 도는 소리", Um); gul = Dolgi("요요 구르는 소리", Gul);
            na.b.Sonba(0, out p, out _, out _); A = na.T.right; H = Hw = pw = p; for (int i = 0; i < N; i++) pt[i] = pq[i] = p; lh = new Vector3(-.17f, .55f, .1f); k = K.Son; hwi.Clear(); na.Jit("요요", Mom, .28f); j.Snd("tagak", na.P, .3f, 1.3f); ga = na.P; foreach (var e in ae) { if (e.na) continue; e.v = 1.8f; e.meot = .10f; e.gada = Jari(e); e.Eol(0); e.jit = ""; e.Seo("요요 구경"); }
        }
        public override void Kkeut()
        {
            j.KamKkeut(); foreach (var x in new[] { yo, go, um ? um.transform : null, gul ? gul.transform : null, jul?.go ? jul.go.transform : null }) if (x) Destroy(x.gameObject); if (julM) Destroy(julM); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); e.Eol(0); }
        }
        void K_(K n) { k = n; t = 0; hwi.Clear(); }

        // ── 몸 ── 손은 마우스 그대로. 등이랑 무릎은 용수철로 늦게 따라가서 던지고 챌 때 출렁임
        Vector3 Son_()
        {
            float z = hy > Swi ? Mathf.Lerp(.285f, .205f, S((hy - Swi) / .16f)) : Mathf.Lerp(.235f, .285f, S((hy - Mit) / .2f)); var w = na.T.InverseTransformDirection(j.CamR * hx); return new Vector3(.172f + w.x + .012f * bul, hy, z + w.z * .8f + .030f * sw);
        }
        void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; var h = Son_(); float low = S((.665f - h.y) / .17f), hi = S((h.y - .74f) / .16f), br = Mathf.Sin(q.Sec * 1.9f), sum = .004f * br; if (k == K.Gam) { low = 0; hi = 0; }
            float ey = e.ey.To(-.016f - .118f * low + .012f * hi, 3.8f, .46f, dt), dp = e.dp.To(5 + 21 * low - 6 * hi + (k == K.Gam ? 5 : 0), 3.4f, .48f, dt), dr = e.dr.To(-hx * 62, 3.0f, .42f, dt), ex = e.ex.To(hx * .20f, 2.8f, .45f, dt); var bx = na.T.InverseTransformDirection(j.CamR); meori.To(0, 3.4f, .30f, dt);
            q.Eong(ex * bx.x, ey + sum * .5f, ex * bx.z * .5f - .02f * low); q.Deung(dp + br * .7f, 7 * hi - 4 * low, dr * bx.x); q.Gogae(-dp * .35f - meori.x, 0, -dr * bx.x * .6f + 1.5f * Mathf.Sin(q.Sec * .8f)); float kk = Mathf.Max(0, ey) * 460; q.Bal(0, .048f + .02f * low, 0, .028f, kk, 13, .3f + .25f * low); q.Bal(1, .048f + .02f * low, 0, -.030f, kk, 14, .3f + .25f * low);

            // 요요 쥔 손. gak이 0이면 손바닥이 위, 1이면 아래. 손목은 안 꺾고 팔뚝만 돌아감
            float a = Mathf.Lerp(14, 171, S(gak)) * Mathf.Deg2Rad; var na_ = new Vector3(-Mathf.Sin(a) * .9f, Mathf.Cos(a), -.42f * hi * (1 - gak)); var son_ = Vector3.Slerp(new Vector3(-.12f, .16f + .75f * hi, 1 - .3f * hi), new Vector3(-.10f, -.10f + .35f * hi, 1), gak); var at = h + new Vector3(0, q.Bak * .006f + sum + son.x, 0);
            float jw = k == K.Son ? .27f * S(t / .07f) : Mathf.Lerp(.27f, 0, S(gak * 1.6f)); var el = new Vector3(.72f, -.70f, -.20f);
            if (wG > 0) { Gamson(out var g, out var gn, out var gz, out float gj); at = Vector3.Lerp(at, g, S(wG)); na_ = Vector3.Slerp(na_, gn, S(wG)); son_ = Vector3.Slerp(son_, gz, S(wG)); jw = Mathf.Lerp(jw, gj, S(wG)); }
            e.Son(0, at, na_, son_, jw, 0, el); if (jw < .05f) q.Pyeo(0);

            // 다른 손. 평소엔 옆에 늘어뜨리고, 이마를 맞으면 문지르고, 감을 땐 요요를 받침
            if (apo > .05f) { var hd = q.Turn(Jase.Head); float r = Mathf.Sin(apo * 23) * .014f; e.SonW(1, q.Spot(Jase.Head, new Vector3(-.012f + r, .185f, .156f)), hd * new Vector3(.10f, -.15f, -1), hd * new Vector3(.86f, .42f, .12f), .05f, .006f, new Vector3(-.8f, -.5f, .1f)); q.Pyeo(1); }
            else if (k == K.Gam) { e.Son(1, lh, lhN, lhZ, .42f, 0, new Vector3(-.72f, -.70f, -.15f)); }
            else { q.Nwa(1); float b = S(sw * 1.3f); q.Pal(1, Vector3.Slerp(new Vector3(-.26f, -.95f, -.08f - .1f * low), new Vector3(-.72f, -.66f, .10f), b), Vector3.Slerp(new Vector3(-.10f, -.80f, .52f), new Vector3(-.74f, -.12f, .55f), b)); }
        }
        // 감을 때 두 손 자리. 0~.3초 왼손이 요요를 잡아 올리고, .82초까지 오른손이 돌돌, 그다음 오른손에 얹음
        const float G1 = .30f, G2 = .84f, G3 = 1.06f; static readonly Vector3 Bat = new Vector3(-.050f, .640f, .262f);
        void Gamson(out Vector3 g, out Vector3 n, out Vector3 z, out float jw)
        {
            float b = S((t - G1 * .7f) / .12f), c = S((t - G2) / .13f), an = (t - G1) * 6.2832f * 5.2f; var y = Bat + new Vector3(0, .030f, .012f); var dol = y + new Vector3(.030f + .030f * Mathf.Cos(an), .066f + .017f * Mathf.Sin(an), .004f); var deul = new Vector3(.150f, .865f, .275f); g = Vector3.Lerp(Vector3.Lerp(deul, dol, b), new Vector3(.110f, .715f, .280f), c); n = Vector3.Slerp(new Vector3(-.35f, -.9f, 0), new Vector3(-.40f, .9f, 0), c); z = new Vector3(-.42f * (1 - c) - .12f * c, .02f, 1); jw = Mathf.Lerp(.30f, .27f, S((t - G2 - .1f) / .1f));
        }

        // ── 한 장 ── 손짓은 여기서, 요요가 움직이는 건 뼈를 놓은 다음(Late)
        public override void Haru()
        {
            t += dt; float h = j.Nopi(na.P + Vector3.up * .7f) * .9f; var g = j.gan; gan0 = Mathf.Lerp(gan0, g.magnitude / Mathf.Max(dt, .001f), Ex(25, dt)); if (apo > 0) apo -= dt; imaT -= dt; bul = Mathf.MoveTowards(bul, 0, dt * 4);
            // 던진 손이 그대로 바닥까지 내려가면 늘 땅에 닿으니, 던진 끝은 Dwi에서 받아 주고 손이 한 번 멎은 다음에야 더 내려감
            if (Dolgo && !jun && t > .10f && k == K.Jam && gan0 < .35f) jun = true; float mit = k is K.Son or K.Him ? .56f : k == K.Jam && jun ? Mit : Dwi; if (hy < mit) hy = Mathf.MoveTowards(hy, mit, dt * .9f); else hy = Mathf.Clamp(hy + g.y * h, mit, Wi); hx = Mathf.Clamp(hx + g.x * h, -.195f, .195f);
            swiT = gan0 < .12f ? swiT + dt : 0; if (swiT > .25f) { hx = Mathf.MoveTowards(hx, 0, dt * .12f); if (k is K.Son or K.Gam) hy = Mathf.MoveTowards(hy, Swi, dt * .45f); else if (k is K.Him && t > .3f) hy = Mathf.MoveTowards(hy, Dwi, dt * .3f); }
            gak = Mathf.MoveTowards(gak, k == K.Son && t > .14f || k == K.Gam && t > .5f ? 0 : 1, dt / (k == K.Nae ? .085f : k == K.Son ? .26f : .12f)); wG = Mathf.MoveTowards(wG, k == K.Gam ? 1 : 0, dt / .16f); son.To(0, 5.5f, .34f, dt);
            switch (k)
            {
                case K.Son:
                    if (hy > .66f) cheot = false; if (hwi.Step(g, dt, Vector2.down, 62, 1.35f, 6.2f) && t > .14f) Deonjim(hwi.him); else if (!cheot && hy < .590f && g.y < 0 && t > .3f && !hwi.Going && gan0 < 1.1f) Deonjim(0); break;
                case K.Nae: if (gak > .62f) { K_(K.Naeryeo); L = Mathf.Max(.030f, (p - H).magnitude); vL = Mathf.Lerp(.9f, 3.3f, him); j.Snd(Pul, p, .24f + .20f * him, Mathf.Lerp(.75f, 1.2f, him)); } break;
                case K.Naeryeo: case K.Jam: if (hwi.Step(g, dt, Vector2.up, 62, .95f, 6.4f)) { tugIn = .22f; tugHim = hwi.him; } else if (k == K.Jam && jun && hy > .83f && g.y > 0 && !hwi.Going && gan0 < .8f) { tugIn = .1f; tugHim = .1f; } if (k == K.Jam && tugIn > 0 && t > .03f) Dang(); tugIn -= dt; break;
                case K.Him: if (hwi.Step(g, dt, Vector2.up, 62, .95f, 6.4f) && apo <= 0 && t < .8f) { v += Vector3.up * (1.1f + .6f * hwi.him); son.v -= .3f; } if (apo <= 0 && (t > .50f && v.magnitude < 1.3f || t > 2)) { K_(K.Gam); p0 = p; lh = na.T.InverseTransformPoint(na.b.Spot(Jase.Chest, new Vector3(-.16f, -.28f, .14f))); j.Snd("sarak", na.P, .16f, 1.2f); } break;
                case K.Japhim: if (hwi.Step(g, dt, Vector2.up, 62, .95f, 6.4f)) Ppaetda(); break;
            }
            Geotgi(); Kam(); Sori(); Pyojeong(); Chingu(); j.last = $"요요 {beon}번 받음, 제일 오래 {best:0.0}초, 산책 {dogN}, 한 바퀴 {dolN}, 이마 {imaN}, 잡힘 {japN}, 힘빠짐 {himN}";
        }
        int himN;
        void Deonjim(float h_) { him = h_; K_(K.Nae); jun = false; cheot = true; tugIn = -1; slept = 0; aB = 0; dogOn = false; heot = 0; na.dp.v += 60 + 120 * him; na.ey.v -= .10f + .22f * him; bul = .6f; }
        // 위로 톡. 도는 힘이 남은 만큼 올라옴
        void Dang()
        {
            tugIn = -1; float s = spin; heot = s > .42f ? 0 : Len * (1 - s * 1.5f); if (heot > Len * .93f) { K_(K.Him); himN++; v += Vector3.up * .9f; return; } bonk = tugHim > .84f && imaT <= 0 && heot == 0 && !ddang && sw < .4f; vL = 1.55f + .16f * Mathf.Min(s, 5) + 1.15f * tugHim; L = Mathf.Min(L, (p - H).magnitude + .004f); K_(K.Olla); na.dp.v -= 45 + 60 * tugHim; na.ey.v += .16f + .20f * tugHim; j.Snd(Pul, p, .20f + .12f * tugHim, 1.15f + .25f * tugHim);
        }
        void Batda()
        {
            K_(K.Son); beon++; if (beon > 1 || slept > .5f) haem = true; j.Snd(Chak, H, .42f + .20f * tugHim, R(.96f, 1.05f)); j.Thud(.035f, .003f + .004f * tugHim); son.v -= .30f + .35f * tugHim; na.ey.v -= .10f; na.dp.v += 14; hy = Mathf.Min(hy, .82f); cheot = hy < .66f;
            if (slept > 1.6f) { na.Eol(2); eolT = .9f; } if (slept > best + .35f && slept > 2.4f) { foreach (var e in ae) if (!e.na && e.Beon == 2) j.Hae(e, 0, "요요기록", Mathf.FloorToInt(slept)); if (slept > 3.4f) foreach (var e in ae) if (!e.na && e != dk_) { e.Eol(2); e.b.Kkuk(-.5f); } } best = Mathf.Max(best, slept); hwi.Clear();
        }
        void Kkok()      // 이마에 콩
        {
            imaN++; imaT = 9; apo = 1.05f; K_(K.Him); L = Len; spin = 0; v = na.T.forward * .75f + Vector3.up * .55f + na.T.right * .35f; meori.v += 210; na.dp.v -= 95; na.Pyo("aya", 1.0f); j.Snd(Kong_, p, .62f); j.Thud(.075f, .009f); var w = j.Malae(dk_); j.Hae(w, 1, "요요이마"); foreach (var e in ae) if (!e.na && e != dk_ && e != dog_) { e.Eol(2); if (e.Beon is 0 or 1) Utda(e); }
        }

        // ── 걷기 ── 산책 중에는 요요가 끄는 쪽으로 따라감. WASD를 누르면 그쪽으로 데리고 감
        void Geotgi()
        {
            bool nu = j.geot.sqrMagnitude > .04f; j.Geotda(1.35f, 0); fw = Quaternion.Euler(0, ky, 0) * Vector3.forward; if (k is K.Gam or K.Ima or K.Japhim) na.b.gal = Vector3.zero;
            if (dogOn && k == K.Jam) { var to = nu ? (j.CamF * j.geot.y + j.CamR * j.geot.x).normalized : j.Teulan(na.P + dog * 1.1f) is var q && (q - na.P).magnitude > .8f ? (j.CamR * .93f - fw * .36f).normalized : dog; dog = Vector3.RotateTowards(dog, to, dt * 1.6f, 0); var d = p - na.P; d.y = 0; float lead = Vector3.Dot(d, dog); na.b.gal = ddT < .18f ? dog * Mathf.Clamp((lead - .20f) * 5, 0, .66f) : Vector3.zero; na.b.bo = Mathf.Atan2(dog.x, dog.z) * Mathf.Rad2Deg; }
            else if (na.b.gal == Vector3.zero) na.b.bo = ky + 180 - Mathf.Lerp(56, 12, S(sw * 1.2f));
            geotT = nu && !dogOn ? Mathf.Min(geotT + dt, .5f) : Mathf.MoveTowards(geotT, 0, dt * .8f);
        }
        // ── 카메라 ── 얼굴이랑 바닥까지 한 화면에. 걸으면 평소 카메라로 돌아감
        void Kam()
        {
            if (geotT > .22f) { j.KamKkeut(); kam = 0; ky = j.Lens.transform.eulerAngles.y; return; }
            soT = k == K.Son ? soT + dt : 0; kam = Mathf.MoveTowards(kam, k == K.Son && (T < 3 || soT > 3.5f) ? 0 : 1, dt / (k == K.Son ? .6f : .30f)); float s = S(kam), D = Mathf.Lerp(1.72f, 2.55f, s), y = Mathf.Lerp(.830f, .570f, s), Y = Mathf.Lerp(.66f, .82f, s); var c = na.P + na.T.forward * .06f; var from = na.P + Vector3.up; var to = c - fw * D; to.y = na.P.y + y + .08f; if (j.teul != null) to = j.Teulan(to); var d = to - from; float far = d.magnitude; if (Physics.SphereCast(from, .16f, d / far, out var r, far, j.cam.walls & ~(1 << 2), QueryTriggerInteraction.Ignore) && !r.collider.GetComponentInParent<FolkAnim>()) far = Mathf.Max(.8f, r.distance);
            j.Kamera(to, c + Vector3.up * y, Mathf.Clamp(2 * Mathf.Atan2(Y, Mathf.Max(.7f, far - .15f)) * Mathf.Rad2Deg, 28, 66), 1.7f);
        }
        float eolT; void Pyojeong()
        {
            if (eolT > 0 && (eolT -= dt) <= 0) na.Eol(0); if (apo <= 0) na.Pyo(k == K.Gam ? "jip" : k == K.Jam && (sw > .45f || ddang) ? "a" : null, .12f); na.bora = k == K.Son && soT > 1.2f && Mathf.Repeat(soT, 5) > 3 ? na.P - fw * 2 + Vector3.up * .95f : apo > .3f ? na.P + na.T.forward + Vector3.up * .8f : p + Vector3.up * .06f;
        }
        void Sori()
        {
            float s = k is K.Jam or K.Naeryeo or K.Olla ? Mathf.Clamp01(spin / 4.5f) : 0; um.volume = Mathf.Lerp(um.volume, s <= 0 ? 0 : (.025f + .075f * s) * (ddang ? .4f : 1), Ex(14, dt)); um.pitch = .62f + .75f * s + .10f * Mathf.Clamp01(v.magnitude / 5); if (um.volume > .002f && !um.isPlaying) um.Play(); if (um.volume <= .002f && um.isPlaying) um.Stop();
            gul.volume = Mathf.Lerp(gul.volume, ddT < .06f && k == K.Jam ? .05f + .16f * Mathf.Clamp01(new Vector2(v.x, v.z).magnitude / .8f) : 0, Ex(18, dt)); gul.pitch = .85f + .35f * Mathf.Clamp01(spin / 5); if (gul.volume > .002f && !gul.isPlaying) gul.Play(); if (gul.volume <= .002f && gul.isPlaying) gul.Stop();
        }

        // ── 요요 ── 손이랑 줄 끝을 잡은 다음 계산. 1/600초씩 나눔
        public override void Late()
        {
            na.b.Sonba(0, out var c, out var z, out var n); var f = (fb.position - fa.position).normalized; var fn = Vector3.ProjectOnPlane(n, f).normalized; var mid = Vector3.Lerp(fa.position, fb.position, .50f); go.SetPositionAndRotation(mid + fn * .0102f, Quaternion.LookRotation(f, -fn)); Hw = H; H = mid + fn * .0115f; if (T < dt * 2.5f) Hw = H; if ((H - Hw).magnitude > .5f) { Hw = H; p = H + Vector3.down * Mathf.Min(L, .3f); v = Vector3.zero; }
            ctr = c + n * (R0 + .003f) + z * .016f; ctrA = Vector3.Cross(n, z).normalized; if (Vector3.Dot(ctrA, na.T.right) < 0) ctrA = -ctrA; ctrUp = Vector3.ProjectOnPlane(H - ctr, ctrA).normalized; pw = p; Badak_();
            switch (k)
            {
                case K.Son: { float b = S(t / .06f); p = b < 1 ? Vector3.Lerp(p + (H - Hw), ctr, b) : ctr; A = Vector3.Slerp(A, ctrA, b); up = Vector3.Slerp(up, ctrUp, b); v = (p - pw) / Mathf.Max(dt, .002f); tilt = 0; pi += dt * 14 * Mathf.Sin(T * .9f); spin = 0; L = Mathf.Max(.02f, (p - H).magnitude); break; }
                case K.Nae: p = ctr; A = ctrA; up = ctrUp; L = Mathf.Max(.02f, (p - H).magnitude); v = Vector3.ClampMagnitude((p - pw) / Mathf.Max(dt, .002f), 2.5f); break;
                case K.Ima: { var hd = na.b.Turn(Jase.Head); var to = na.b.Spot(Jase.Head, new Vector3(.012f, .200f, .140f)) + hd * Vector3.forward * R0; float u = Mathf.Clamp01(t / .13f); p = Vector3.Lerp(p0, to, u) + (na.T.forward * .05f + Vector3.up * .05f) * (4 * u * (1 - u)); L = Mathf.Max(.10f, (p - H).magnitude + .03f); pi += 1500 * dt; if (u >= 1) Kkok(); break; }
                case K.Gam: Gamgi_(); break;
                case K.Japhim: { dk_.b.Sonba(dkI, out var dc, out var dz, out var dn); p = Vector3.Lerp(p, dc + dn * (.020f), Ex(40, dt)); A = Vector3.Slerp(A, dn, Ex(20, dt)); v = Vector3.zero; L = Len; break; }
                default: Doneun(); break;
            }
            Geuri();
        }
        void Badak_() { var o = new Vector3(p.x, Mathf.Max(p.y, na.P.y + .10f) + .22f, p.z); bul_ = Badak(o, floor); if (bul_ > na.P.y + .5f || bul_ < na.P.y - .6f) bul_ = na.P.y; }
        float bul_;
        void Doneun()
        {
            bool at = Dolgo; int m = Mathf.Clamp(Mathf.CeilToInt(dt / (1 / 600f)), 1, 40); float s = dt / m; var hv = (H - Hw) / Mathf.Max(dt, .002f); ddang = false; var cr = j.CamR; var hd = na.b.Spot(Jase.Head, new Vector3(0, .115f, 0)); float near = Mathf.Max(.028f, (ctr - H).magnitude); float rad = Mathf.Lerp(R0, .0185f, S(tilt / 80));
            for (int i = 1; i <= m; i++)
            {
                var h = Vector3.Lerp(Hw, H, i / (float)m); v.y -= 9.8f * s; v *= Mathf.Exp(-(k == K.Him ? 1.5f : .10f + .8f * (1 - S(sw * 5))) * s); if (k is K.Olla or K.Naeryeo) { var d0 = (p - h).normalized; var vt = Vector3.ProjectOnPlane(v - hv, d0); v -= vt * (1 - Mathf.Exp(-(k == K.Olla ? 7 : 12) * s)); } v -= fw * Vector3.Dot(v, fw) * (1 - Mathf.Exp(-(sw > .25f ? 5 : .8f) * s)) * (ddang ? 0 : 1);
                if (nom && k == K.Jam && hxv > .12f && .5f * v.sqrMagnitude + 9.8f * (p.y - h.y + L) < 9.8f * 2.62f * L) v += Vector3.ProjectOnPlane(v, (p - h).normalized).normalized * (15 * s);      // 넘어갈 만큼만 보탬
                switch (k)
                {
                    case K.Naeryeo: vL += 2.6f * s; L += vL * s; if (L >= Len) { L = Len; Kkeutkkaji(); } break;
                    case K.Olla: vL = Mathf.Max(.7f, vL - .9f * s); L -= vL * s; if (heot > 0 && L < heot) { heot = 0; K_(K.Him); himN++; v = Vector3.up * .3f; break; } if (L <= near) { L = near; if (bonk) { bonk = false; p0 = p; K_(K.Ima); } else Batda(); goto da; } break;
                    case K.Him: L = Mathf.MoveTowards(L, Len, (1 + (Len - L) * 6) * s); break;
                }
                float LL = L + (at ? tung.x : 0); if (dogOn && k == K.Jam) LL = Mathf.Max(LL, Mathf.Min(h.y - bul_ - rad + .004f, Len + .055f)); var q = p + v * s; var d = q - h; float l = d.magnitude; if (l < 1e-4f) { d = Vector3.down; l = 1; } bool pang = l > LL || k is K.Naeryeo or K.Olla; if (pang) q = h + d / l * LL;
                if (k == K.Naeryeo) { var e = Vector3.RotateTowards((q - h).normalized, (Vector3.down + na.T.forward * (.16f * him) + Vector3.ClampMagnitude(hv * .06f, .25f)).normalized, 9 * s, 0); q = h + e * LL; }
                // 바닥
                if (q.y < bul_ + rad) { q.y = bul_ + rad; ddang = true; float dy = h.y - q.y, r = Mathf.Sqrt(Mathf.Max(0, LL * LL - dy * dy)); var fl = new Vector3(q.x - h.x, 0, q.z - h.z); if (fl.magnitude > r && dy < LL) { fl = fl.normalized * r; q.x = h.x + fl.x; q.z = h.z + fl.z; } }
                // 머리랑 몸통, 다리는 밀어냄
                var o = q - hd; float hr = .172f + rad * .8f; if (o.sqrMagnitude < hr * hr) { float hit = -Vector3.Dot(v, o.normalized); q = hd + o.normalized * hr; if (hit > 1.6f && k == K.Jam && imaT < 6) { p = q; Kkok(); goto da; } }
                if (q.y < na.P.y + .92f) { var b = q - na.b.Spot(Jase.Hips, new Vector3(0, 0, .01f)); b.y = 0; b = na.T.InverseTransformDirection(b); float ex = b.x / (.135f + rad), ez = b.z / (.105f + rad), er = ex * ex + ez * ez; if (er < 1 && er > 1e-5f) { b /= Mathf.Sqrt(er); var w = na.b.Spot(Jase.Hips, new Vector3(0, 0, .01f)) + na.T.TransformDirection(b); q.x = w.x; q.z = w.z; } }
                var nv = Vector3.ClampMagnitude((q - p) / s, 7.5f);
                if (ddang)
                {
                    nv.y = Mathf.Min(nv.y, 0); if (k == K.Jam && spin > .10f && dogOn) { var fl = new Vector3(nv.x, 0, nv.z); fl = Vector3.MoveTowards(fl, dog * .92f, 5.5f * s); nv.x = fl.x; nv.z = fl.z; } else { float r = Mathf.Exp(-9 * s); nv.x *= r; nv.z *= r; }
                }
                p = q; v = nv;
            }
            da:
            // 벽은 못 뚫음
            var fr = new Vector3(H.x, Mathf.Max(p.y, bul_ + .05f), H.z); var dd = p - fr; if (dd.magnitude > .05f && Dolgo | k == K.Him && Physics.Raycast(fr, dd.normalized, out var w1, dd.magnitude + R0, j.cam.walls & ~(1 << 2), QueryTriggerInteraction.Ignore) && w1.normal.y < .6f) { p = w1.point + w1.normal * R0; v = Vector3.ProjectOnPlane(v, w1.normal) * .5f; if (dogOn) spin = Mathf.Min(spin, .5f); }
            if (k == K.Jam) { slept += dt; spin -= dt * (ddang ? 1.15f : 1 - .5f * S(sw * 1.4f)); if (spin <= 0) { spin = 0; K_(K.Him); himN++; dogOn = false; if (himN < 4) j.Hae(j.Malae(dk_), 0, "요요힘빠짐"); } }
            tung.To(0, 9, .30f, dt);
            // 옆으로 얼마나 크게 흔들리나, 한 바퀴 돌았나
            var u = p - H; float ang = Mathf.Atan2(Vector3.Dot(u, cr), -u.y) * Mathf.Rad2Deg; if (k == K.Jam) { float da_ = Mathf.DeltaAngle(aA, ang); if (u.magnitude > L * .9f) aB += da_; else aB = Mathf.MoveTowards(aB, 0, dt * 300); if (Mathf.Abs(aB) > 345) { aB = 0; dolN++; j.Snd("whoosh", p, .34f, 1.25f); if (dolN < 3 || dolN % 4 == 0) j.Hae(j.Malae(dk_), 0, "요요돌리기"); na.Eol(2); eolT = 1; } if (Mathf.Abs(ang) < 25 && Mathf.Abs(Vector3.Dot(v, cr)) < 1.4f) aB = 0; } else aB = 0; aA = ang; float e_ = .5f * v.sqrMagnitude + 9.8f * (u.y + L); sw = Mathf.Lerp(sw, k == K.Jam && !ddang ? Mathf.Clamp01((e_ - .30f) / 3.2f) : 0, Ex(k == K.Jam ? 5 : 7, dt)); if (k == K.Jam && !ddang) { float vv = Vector3.Dot(v, cr); if (Mathf.Abs(vv) > 2.3f && Mathf.Sign(vv) != hwT) { hwT = Mathf.Sign(vv); j.Snd("hwik", p, .10f + .05f * Mathf.Abs(vv), .8f + .10f * Mathf.Abs(vv)); } }
            hxv = Mathf.Lerp(hxv, Mathf.Abs(hx - hx0) / Mathf.Max(dt, .002f), Ex(5, dt)); hx0 = hx; ddT = ddang ? 0 : ddT + dt; if (k != K.Jam || ddang || sw < .3f) nom = false; else if (Mathf.Abs(ang) > 80) nom = true;
            // 바닥에 닿으면 산책 시작
            if (ddang && k == K.Jam && spin > .35f && !dogOn && sw < .35f) { dogOn = true; dogN++; dogT = 0; dog = na.T.forward; haem = true; j.Snd("tok", p, .26f, 1.4f); Bureum(); } if (dogOn) { dogT += dt; if (!ddang && hy > .63f) { dogOn = false; } if (ddang && (dustT -= dt) < 0) { dustT = .09f; Ch.Spray(new Vector3(p.x, bul_ + .006f, p.z), -dog * .35f + Vector3.up * .22f, .10f, 1, .008f, .35f, new Color(.80f, .72f, .58f, .55f), false); } }
            // 도는 모양. 줄이 위, 축은 옆. 그네를 타면 축이 카메라 쪽으로 돌아 원반이 보임. 힘이 빠지면 흔들흔들
            var ju = u.magnitude > L * .8f && !(k == K.Him && ddang) ? -u.normalized : Vector3.up; up = Vector3.Slerp(up, ju, Ex(40, dt)).normalized; var ax = dogOn ? Vector3.Cross(Vector3.up, dog) : Vector3.Slerp(na.T.right, -fw, S(sw * 1.4f)); A = Vector3.Slerp(A, ax.normalized, Ex(9, dt)); A = Vector3.ProjectOnPlane(A, up).normalized; if (A.sqrMagnitude < .5f) A = na.T.right;
            float ta = k == K.Him && ddang ? 78 : k == K.Jam && spin < 1.4f ? (1.4f - spin) * 9 * Mathf.Sin(T * 13) : 0; tilt = Mathf.Lerp(tilt, ta, Ex(ta == 78 ? 6 : 20, dt)); pi += dt * (k == K.Him ? v.magnitude * 90 : k == K.Naeryeo ? 1300 : Mathf.Lerp(260, 1980, Mathf.Clamp01(spin / 3.6f)));
        }
        float hwT, dustT, hxv, hx0, ddT; bool nom;
        void Kkeutkkaji() { K_(K.Jam); spin = spin0 = Mathf.Lerp(1.5f, 5.8f, Mathf.Pow(him, .85f)); tung.v = .22f + .10f * vL; v = Vector3.ProjectOnPlane(v, (p - H).normalized) * .4f; j.Snd(Kkeut_, p, .20f + .22f * him, 1); son.v -= .10f + .20f * him; na.ey.v -= .05f; }
        // 왼손이 잡아 올린 요요에 줄을 감음
        void Gamgi_()
        {
            na.b.Sonba(1, out var c, out var z, out var n); float a = S(t / (G1 * .75f)), b = S((t - G1 * .6f) / .16f), o = S((t - G2 - .06f) / .13f); var y = c + n * (R0 + .003f) + z * .010f; var tp = na.T.InverseTransformPoint(p) - new Vector3(.004f, .030f, .012f); var jup = new Vector3(-.015f, .40f, .285f); lh = Vector3.Lerp(Vector3.Lerp(lh, jup, Ex(20, dt)), Bat, Mathf.Max(b, 0)); lhN = Vector3.Slerp(new Vector3(.55f, .75f, 0), new Vector3(.30f, .95f, -.05f), b); lhZ = new Vector3(.30f, .05f, .95f); if (t > G2 + .12f) lh = Vector3.Lerp(lh, new Vector3(-.13f, .60f, .20f), S((t - G2 - .12f) / .12f));
            p = Vector3.Lerp(Vector3.Lerp(p0, y, a), ctr, o); var side = na.T.right; A = Vector3.Slerp(A, Vector3.Slerp(side, ctrA, o), Ex(14, dt)); up = Vector3.Slerp(up, Vector3.ProjectOnPlane(H - p, A).normalized, Ex(25, dt)); tilt = Mathf.Lerp(tilt, 0, Ex(16, dt)); float d = (p - H).magnitude; L = Mathf.Max(d * 1.01f, Mathf.Lerp(Len, .05f, S((t - .06f) / (G2 - .06f)))); if (t > G1 && t < G2) { pi -= dt * 420; int k1 = (int)((t - G1) * 10.4f), k0 = (int)((t - dt - G1) * 10.4f); if (k1 != k0) j.Snd(Gamgi, na.P, .30f, 1.1f + .06f * k1); } v = Vector3.zero; if (t >= G3) { K_(K.Son); t = .2f; cheot = false; j.Snd("tagak", na.P, .22f, 1.5f); hy = Mathf.Clamp(hy, .70f, .80f); gak = 0; }
        }

        // ── 그리기 ── 줄은 점으로. 팽팽하면 곧고 느슨하면 늘어짐
        void Geuri()
        {
            yo.SetPositionAndRotation(p, Quaternion.LookRotation(Vector3.Cross(A, up), up) * Quaternion.Euler(0, 0, tilt) * Quaternion.Euler(Mathf.Repeat(pi, 360), 0, 0)); var B = p + yo.rotation * Quaternion.Inverse(Quaternion.Euler(Mathf.Repeat(pi, 360), 0, 0)) * Vector3.up * .0072f; float len = Mathf.Max((B - H).magnitude, L - .006f), g = len / (N - 1); bool pang = (B - H).magnitude > len * .985f || k is K.Son or K.Nae;
            int m = Mathf.Clamp(Mathf.CeilToInt(dt / .008f), 1, 7); float s = Mathf.Max(dt, .0005f) / m; for (int i = 0; i < m; i++)
            {
                for (int x = 1; x < N - 1; x++) { var o = pt[x]; pt[x] += Vector3.ClampMagnitude((pt[x] - pq[x]) * .965f, .05f) + Vector3.down * (9.8f * s * s); pq[x] = o; } pt[0] = H; pt[N - 1] = B;
                for (int r = 0; r < 14; r++) { for (int x = 0; x < N - 1; x++) { var d = pt[x + 1] - pt[x]; float l = d.magnitude; if (l < g || l < 1e-6f) continue; d *= (l - g) / l; if (x == 0) pt[1] -= d; else if (x == N - 2) pt[x] += d; else { pt[x] += d * .5f; pt[x + 1] -= d * .5f; } } }
                for (int x = 1; x < N - 1; x++) if (pt[x].y < bul_ + .002f) pt[x].y = bul_ + .002f;
            }
            if (pang) for (int x = 1; x < N - 1; x++) { var q = Vector3.Lerp(H, B, x / (N - 1f)); pt[x] = Vector3.Lerp(pt[x], q, k is K.Son or K.Nae ? 1 : .65f); }
            var at = na.P; jul.go.transform.position = at; for (int i = 0; i < N; i++) geu[i] = pt[i] - at; float w = Mathf.Max(.00075f, .62f * j.Nopi(H) / Mathf.Max(400, Screen.height)); jul.Draw(geu, i => w);
        }
        readonly Vector3[] geu = new Vector3[N];

        // ── 애들 ── 저마다 구경하다가 덕배는 도는 요요를 잡으러 오고, 지혜는 산책 나온 요요를 부름
        static readonly Vector2[] ja = { new Vector2(-.60f, 1.00f), new Vector2(1.06f, .46f), new Vector2(.54f, 1.10f), new Vector2(-1.02f, .30f) }; Vector3 ga; float gaT, dkT, dkN = 7, dogA; int dk, dkI; Ae dk_, dog_;
        float beol; Vector3 Jari(Ae e) => j.Teulan(ga + j.CamR * (ja[e.Beon].x * (1 + .42f * beol)) + (fw == Vector3.zero ? j.CamF : fw) * (ja[e.Beon].y + .22f * beol));
        void Chingu()
        {
            gaT = na.b.gal == Vector3.zero ? gaT + dt : 0; if (gaT > .5f && na.Far(ga) > .6f) ga = na.P; if (ae.Count < 2) return; if (T > .9f && T - dt <= .9f) j.Hae(j.Malae(), 0, "요요봄");
            if (k == K.Jam && sw > .30f) beol = 1; else if (k != K.Jam) beol = Mathf.MoveTowards(beol, 0, dt * .5f);
            foreach (var e in ae)
            {
                if (e.na || e == dk_ || e == dog_) continue; e.bora = p + Vector3.up * .1f; if (e.jit == "요요 웃음" && e.si > 1.5f) { e.Eol(0); e.Seo("요요 구경", .25f); } if (e.gada == null) { e.Yaw(e.P + (na.P - e.P).normalized * .9f - fw * .45f); if (e.Far(Jari(e)) > .34f) { e.v = beol > .5f ? 2.1f : 1.5f; e.gada = Jari(e); } } if (k == K.Son && t > 1 && t - dt <= 1) e.Eol(0); e.Bikyeo(.66f);
            }
            Deok(); Jihye();
        }
        // 덕배. 옆에 와서 기다렸다가 요요가 헛돌면 쪼그려 손을 뻗음. 그 전에 위로 채면 헛손질
        Vector3 DkJari => na.P + j.CamR * .54f - fw * .31f;
        void Deok()
        {
            if (dk == 0) { dkN -= dt; if (dkN > 0 || beon < 1 || dogOn || na.b.gal != Vector3.zero || k == K.Him || apo > 0) return; foreach (var e in ae) if (!e.na && e.Beon == 0 && e != dog_) dk_ = e; if (dk_ == null) return; dk = 1; dkT = 0; dk_.v = 1.7f; dk_.meot = .07f; dk_.gada = DkJari; dk_.Pyo("heh", 6); dk_.jit = ""; dk_.Seo("요요 노림"); return; }
            var d = dk_; dkT += dt; d.bora = p; switch (dk)
            {
                case 1: if (na.b.gal != Vector3.zero || dogOn || sw > .5f || dkT > 11) { Dkga(9); return; } if (d.gada != null) return; d.Yaw(d.P - j.CamR); if (d.Far(DkJari) > .16f) { d.gada = DkJari; return; } if (k == K.Jam && slept > .25f && spin > .9f && !ddang) { dk = 2; dkT = 0; dkI = 0; Ppeotgi(d); } return;
                case 2: d.gada = null; d.Yaw(d.P - j.CamR); if (dogOn || sw > .55f) { Dkga(8); return; } if (k == K.Jam && dkT > .50f) { d.b.Sonba(0, out var c, out _, out _); if ((c - p).magnitude < .085f || dkT > .75f && (c - p).magnitude < .15f) { dk = 3; dkT = 0; japN++; K_(K.Japhim); spin = 0; dogOn = false; j.Snd("chak", p, .34f, 1.25f); j.Thud(.03f, .003f); d.Eol(2); j.Hae(d, 1, "요요잡음"); na.Eol(3); eolT = .9f; return; } if (dkT > 1.1f) { dk = 4; dkT = 0; } } else if (k != K.Jam) { dk = 4; dkT = 0; if (k == K.Olla) { d.Eol(3); j.Hae(d, 1, "요요놓침"); na.Eol(2); eolT = 1; foreach (var o in ae) if (!o.na && o != d && o != dog_) o.Eol(2); } } return;
                case 3: d.gada = null; if (k != K.Japhim) { dk = 4; dkT = 0; return; } if (dkT > 1.15f) Nwa_(0); return;
                case 4: d.gada = null; if (dkT > .55f) Dkga(R(10, 14)); return;
            }
        }
        void Dkga(float swi) { var d = dk_; d.Pyo(null); d.Eol(0); d.jit = ""; d.Seo("요요 구경", .3f); d.v = 1.7f; d.meot = .1f; d.gada = Jari(d); dk = 0; dk_ = null; dkN = swi; }
        void Nwa_(float up_) { K_(K.Him); himN++; L = Len; v = Vector3.up * up_ - j.CamR * .25f; dk = 4; dkT = 0; }
        // 덕배 손에서 쏙 빼냄
        void Ppaetda() { Nwa_(1.7f); j.Snd("pop", p, .25f, 1.2f); dk_.Eol(3); na.Eol(2); eolT = .8f; na.ey.v += .2f; }
        void Ppeotgi(Ae e) => e.Jit("요요 뻗기", (q, d) =>
        {
            float x = q.Sec, a = S(x / .34f) * (dk == 4 ? 1 - S((dkT - .1f) / .4f) : 1), g = dk == 4 ? 0 : S((x - .16f) / .36f); q.Eong(0, -.300f * a, -.035f * a); q.Deung(7 + 45 * a, 0, -8 * a); q.Gogae(-20 * a, 0, 0); q.Kkachi(0, .055f, .035f, .05f * a, 16); q.Kkachi(1, .055f, -.045f, .06f * a, 18); var to = e.T.InverseTransformPoint(p); if (dk == 3) to = new Vector3(.02f, .17f, .34f); if (dk == 4) to = new Vector3(.05f, .24f, .30f); var sh = new Vector3(.11f, .50f, .22f); to = sh + Vector3.ClampMagnitude(to - sh, .45f); var h = Vector3.Lerp(new Vector3(.13f, .40f, .24f), to + new Vector3(.018f, .012f, -.010f), dk is 3 or 4 ? 1 : g); hm = Vector3.Lerp(x < .05f ? h : hm, h, Ex(dk == 3 ? 9 : 26, d)); e.Son(0, hm, new Vector3(-.80f, -.40f, .30f), new Vector3(-.10f, -.62f, .78f), dk == 3 ? .75f : .10f, .004f, new Vector3(.85f, .1f, -.3f)); if (dk != 3) q.Pyeo(0); e.Son(1, new Vector3(-.095f, .300f, .200f), new Vector3(0, -1, .1f), new Vector3(.45f, 0, .9f), .1f, .02f, new Vector3(-.8f, -.3f, 0));
        }, .12f, true);
        Vector3 hm;
        // 지혜(없으면 말고). 앞에 쪼그려 앉아 손짓으로 부르다가 코앞까지 오면 폴짝 비킴
        void Bureum() { if (dog_ != null || na.b.gal != Vector3.zero) return; foreach (var e in ae) if (!e.na && e.Beon == 1) dog_ = e; if (dog_ == null) return; dogA = 0; var d = dog_; d.v = 2.9f; d.meot = .08f; d.gada = j.Teulan(na.P + (j.CamR * .93f - fw * .36f).normalized * 1.45f); d.jit = ""; d.Seo("요요 마중"); d.Eol(2); jh = 0; }
        int jh; void Jihye()
        {
            if (dog_ == null) return; var d = dog_; dogA += dt; d.bora = p; if (jh == 0) { if (!dogOn && dogA > .3f) { Jhga(); return; } if (d.gada == null) { jh = 1; dogA = 0; j.Hae(d, 1, "요요강아지"); Oneora(d); } else if (dogA > 1.6f) { d.gada = null; } return; }
            d.Yaw(p); float l = d.Far(p); if (jh == 1) { if (dogOn && l < .40f || d.Far(na.P) < .62f) { jh = 2; dogA = 0; d.Jit("요요 폴짝", (q, x) => { float a = q.Tteo || q.Sec < .1f ? 1 : 0; q.Eong(0, -.03f, 0); q.Deung(-4, 0, 0); q.Bal(0, .06f, .07f * a, .05f, 24 * a, 14, .5f); q.Bal(1, .06f, .07f * a, -.05f, 24 * a, 14, .5f); d.Moeum(Mathf.Sin(q.Sec * 14)); }, .07f, true); d.b.Ttwio(1.75f); var w = (d.P - na.P); w.y = 0; d.b.Millim(w.normalized * .9f + fw * 1.0f); d.Eol(3); j.Hae(d, 1, "요요비킴"); } else if (!dogOn || k != K.Jam) { if (dogA > .8f) Jhga(); } return; }
            if (dogA > .9f) { d.Eol(2); Jhga(); }
        }
        void Jhga() { var d = dog_; dog_ = null; d.jit = ""; d.Seo("요요 구경", .3f); d.v = 1.6f; d.meot = .1f; d.gada = null; d.Eol(0); if (gaT > .5f) ga = na.P; }
        void Oneora(Ae e) => e.Jit("요요 부르기", (q, d) =>
        {
            float x = q.Sec, a = S(x / .30f), w = Mathf.Sin(x * 11); q.Eong(0, -.272f * a, -.035f * a); q.Deung((25 + 2 * w) * a, 0, 0); q.Gogae(-6 * a, 0, 5 * Mathf.Sin(x * 3)); q.Kkachi(0, .045f, .015f, .055f * a, 16); q.Kkachi(1, .045f, -.015f, .055f * a, 16); for (int i = 0; i < 2; i++) { float s = Sd(i); e.Son(i, Vector3.Lerp(new Vector3(s * .12f, .55f, .20f), new Vector3(s * .075f, .245f + .012f * w * s, .335f), a), new Vector3(-s * .15f, .95f, -.1f), new Vector3(-s * .10f, .20f + .30f * w, .95f), .05f, 0, new Vector3(s * .8f, -.3f, 0)); q.Pyeo(i); }
        }, .14f, true);
        // 배 잡고 웃음
        void Utda(Ae e) => e.Jit("요요 웃음", (q, d) =>
        {
            float x = q.Sec, kk = S(x / .16f), b = Mathf.Abs(Mathf.Sin((x + e.seed) * 9.5f)); q.Eong(0, (-.034f - .014f * b) * kk, -.015f * kk); q.Deung((12 + 7 * b) * kk, 0, 0); q.Gogae((-6 - 6 * b) * kk, 0, 4 * kk); q.Bal(0, .04f, 0, .02f); q.Bal(1, .04f, 0, -.02f); for (int i = 0; i < 2; i++) { float s = Sd(i); e.Son(i, new Vector3(s * .045f, .600f + .035f * i, .168f + .012f * i), new Vector3(0, .1f, -1), new Vector3(-s, .10f, .05f), 0, .012f, new Vector3(.85f * s, -.45f, -.1f)); q.Pyeo(i); }
        }, .12f, true);

        // ── 시험 손 ── 휙 던지고, 잠재웠다 톡. 가끔 낮춰서 산책, 가끔 옆으로 흔듦. 솜씨가 없으면 살살 던지고 자꾸 늦음
        public static int sihm; float mt, mw, ms; int mk = -1;      // sihm은 시험 때만. 1 이마, 2 한 바퀴, 3 산책, 4 내내 재워 둠
        K mk0; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            if (k != mk0) { if (k == K.Son || k == K.Him) { mt = 0; mw = R(.35f, .9f); } if (k == K.Nae) { mk = beon == 0 ? 0 : beon % 4 == 1 ? 1 : beon % 4 == 3 ? 2 : 0; if (R(0, 1) > .35f + skill) mk = 0; if (sihm > 0) mk = sihm switch { 1 => 0, 2 => 2, 3 => 1, _ => 9 }; } mk0 = k; } mt += dt; float h = j.Nopi(na.P + Vector3.up * .7f) * .9f;
            if (k == K.Son) { if (mt < mw) { mv.y = (.80f - hy) * dt * 4 / h; return; } mv = new Vector2(R(-.2f, .2f), -1) * (Mathf.Lerp(2.4f, 6.0f, skill) * dt); return; }
            if (k == K.Naeryeo) { ms = 0; return; } if (k != K.Jam) return; if (ms > 0) { ms -= dt; mv.y = mw * dt; return; }
            if (mk == 0) { if (slept > spin0 * Mathf.Lerp(R(.3f, 1.3f), .62f, skill)) Tok(skill); return; } if (mk == 1) { if (slept < .30f) return; if (spin > .75f) mv.y = Mathf.Clamp(.530f - hy, -.5f * dt, .5f * dt) / h; else Tok(skill * .7f); return; }
            if (mk == 9 || slept < .15f) return; if (spin < .8f) { if (Mathf.Abs(aA) < 40) Tok(skill * .6f); return; } float vx = Vector3.Dot(v, j.CamR); mv.x = Mathf.Clamp((Mathf.Abs(vx) < .1f ? .15f : .185f * Mathf.Sign(vx)) - hx, -1.5f * dt, 1.5f * dt) / h;
        }
        void Tok(float s) { ms = .09f; mw = sihm == 1 || R(0, 1) > .60f + s * .45f ? 7.5f : R(2.2f, 4.2f); }
    }
}
