using System.Collections.Generic;
using UnityEngine;

// 물 고리 게임기. 단추를 꾹 누르면 물살이 솟아 고리들이 떠오르고, 기울여서 막대에 걺. 톡톡 누르면 살랑, 꾹 누르면 확. 다 걸면 신나게 흔들어 쏟고 다시
// 세게 누르면 걸어 둔 것까지 들썩여서 마지막 하나가 제일 어려움. 너무 흔들면 물 마개로 물이 찍 새서 얼굴에 맞음. 들여다보던 덕배랑 머리도 부딪힘
public partial class Jangnan
{
    public class NolMul : Nol
    {
        Mulsok s; Transform D, dan_, yuri; readonly Transform[] gori = new Transform[Mulsok.N]; readonly float[] pi = new float[Mulsok.N], ze = new float[Mulsok.N]; static readonly Color32[] Saek8 = { new Color32(240, 90, 160, 255), new Color32(250, 210, 40, 255), new Color32(70, 190, 90, 255), new Color32(236, 60, 52, 255), new Color32(250, 210, 40, 255), new Color32(240, 90, 160, 255), new Color32(70, 190, 90, 255), new Color32(236, 60, 52, 255) };
        float gi, gi0, noP, noV, nul0, sel, keut = -1, heun = -1, heunK, sae = -1, geoT, camK = 1, haT, wit, ju, wasL; int sugo, beon, ssot, saen, hanaMal; bool nul, geot; Vector3 dir, ga; Heundeul hx = new Heundeul(.12f), hy = new Heundeul(.07f); float hT; int hN; AudioSource so; Transform eomji, eomL; Vector3 eomTip, eomTipL; Ae kkong; float kkT = -1; int kkS; bool kkHaem;
        public override string Dan => sae >= 0 ? "물고리샘" : kkT >= 0 ? "물고리박치기" : heun >= 0 ? "물고리흔들기" : keut >= 0 ? "물고리다걸음" : nul ? "물고리누름" : "물고리"; public override bool Swim => sae < 0 && heun < 0 && kkT < 0;
        // 게임기를 드는 자리(몸 기준)랑 카메라
        const float pX = -.010f, pY = .870f, pZ = .270f, pTil = 33, cAz = -82, cEl = 33, cFar = .51f, cFov = 30, cOx = .030f, cOy = .024f, pYaw = 66;
        static readonly Vector2[] ja = { new Vector2(.05f, .82f), new Vector2(.50f, .16f), new Vector2(.50f, .66f), new Vector2(.82f, .42f) }; Vector3 Jari(Ae e) { var f = Quaternion.LookRotation(dir); return j.Teulan(ga + f * new Vector3(ja[e.Beon].x, 0, ja[e.Beon].y)); } bool Yeoreot => ae.Count > 1;
        // 자리로 가는 길. 카메라랑 게임기 사이로는 안 지나가고 앞이나 뒤로 돌아감
        Vector3 Gil(Ae e)
        {
            var f = Quaternion.LookRotation(dir); var p = Quaternion.Inverse(f) * (e.P - ga); if (p.x > 0) return Jari(e); float z = p.z > .25f ? 1.25f : -.75f; bool an = p.x > -1.05f && p.z > -.25f && p.z < .85f; return j.Teulan(ga + f * new Vector3(an ? p.x : .15f, 0, z));
        }

        public override void Sijak()
        {
            s = new Mulsok(Random.Range(0, 9999)); D = j.Mul("mgo"); mD = D.GetComponent<Renderer>().material; mD.SetFloat("_Smoothness", .22f); dan_ = j.Mul("mgb", D); yuri = j.Mul("mgw", D); var gm = new Material(St.filmMat); gm.SetColor("_BaseColor", new Color(.90f, .96f, 1, .055f)); gm.SetFloat("_Smoothness", .98f); gm.renderQueue = 3030; yuri.GetComponent<Renderer>().sharedMaterial = mY = gm; Geurimja(yuri, false); St.Chu("mgr", out var m0); for (int i = 0; i < gori.Length; i++) { gori[i] = j.Mul("mgr", D); gori[i].GetComponent<Renderer>().sharedMaterial = Saek(m0, Saek8[i]); Geurimja(gori[i], false); ze[i] = 9.2f; } GeopumMandeulgi();
            so = new GameObject("물고리 소리").AddComponent<AudioSource>(); so.clip = Ppogeul; so.loop = true; so.spatialBlend = 0; so.volume = 0; eomji = Ppyeo("ThumbL", out eomTip); eomL = Ppyeo("ThumbR", out eomTipL); ga = na.P; dir = -j.CamR; na.b.bo = Quaternion.LookRotation(dir).eulerAngles.y; na.Jit("물고리 들기", Mom, .35f); j.Snd("rustle", na.P, .2f, 1.5f); j.Snd(Chullang, na.P, .22f); foreach (var e in ae) if (!e.na) { e.gi = 0; e.v = 1.9f; e.meot = .09f; e.gada = Jari(e); e.Eol(0); Gugyeong(e); } haT = .9f;
        }
        public override void Kkeut() { j.KamKkeut(); if (D) Destroy(D.gameObject); if (gm_) Destroy(gm_.gameObject); if (so) Destroy(so.gameObject); if (gmat) Destroy(gmat); if (mD) Destroy(mD); if (mY) Destroy(mY); if (gg) Destroy(gg); if (gtex) Destroy(gtex); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); e.Eol(0); } }
        // 엄지 뼈랑 그 끝(뼈 기준)
        Transform Ppyeo(string n, out Vector3 tip)
        {
            tip = new Vector3(0, .034f, 0); Transform o = null; foreach (var r in na.f.GetComponentsInChildren<SkinnedMeshRenderer>()) { int k = System.Array.FindIndex(r.bones, b => b && b.name == n); if (k < 0) continue; o = r.bones[k]; var g = r.sharedMesh; if (!g.isReadable) continue; var w = g.boneWeights; var v = g.vertices; var bp = g.bindposes[k]; float best = 0; for (int i = 0; i < v.Length; i++) if (w[i].boneIndex0 == k && w[i].weight0 > .7f) { var p = bp.MultiplyPoint3x4(v[i]); if (p.magnitude > best) { best = p.magnitude; tip = p; } } } return o;
        }

        // ── 몸 ── 게임기를 두 손으로 양옆에서 받쳐 들고 들여다봄. 기울이면 몸이 같이 기울고, 꾹 누르면 어깨에 힘이 들어감
        Vector3 At; Quaternion Rt; void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; float r = gi, d = s.dan, ho = keut >= 0 ? Mathf.Abs(Mathf.Sin(keut * 8.5f)) * Mathf.Clamp01(1.5f - keut) : 0, ap = kkT >= 0 && kkS == 0 ? S(kkT / 1.1f) : 0, dwi = e.gp.To(sae >= 0 ? S(sae / .08f) * (1 - S((sae - .75f) / .3f)) : 0, 5.5f, .55f, dt), kk = e.gr.To(0, 3.4f, .38f, dt);
            float ex = e.ex.To(-r * .0009f, 2.6f, .5f, dt), ey = e.ey.To(-.020f - .012f * d + .040f * ho - .010f * Mathf.Abs(r) / 40, 3.6f, .45f, dt), dp = e.dp.To(8 + 3 * d + 13 * ap - 4 * ho, 3.2f, .5f, dt) - 9 * dwi - 11 * kk + .8f * Mathf.Sin(q.Sec * 2.1f), dr = e.dr.To(-r * .20f, 2.6f, .48f, dt);
            q.Eong(ex, ey, -.012f - .03f * dwi); q.Deung(dp, 0, dr); q.Gogae(3 + 11 * ap - 9 * dwi - 10 * kk, dwi > .02f ? 16 * dwi * Mathf.Sin(sae * 27) : 0, -dr * .3f - r * .10f); float up = Mathf.Max(0, ey) * 700; q.Bal(0, .040f, 0, .020f, up, 13, .3f); q.Bal(1, .040f, 0, -.012f, up, 13, .3f);
            // 게임기 자리. 손놀림이 그대로 감
            At = e.T.TransformPoint(new Vector3(pX + ex * .5f, pY + noP + ey * .8f - naer.To(.060f * ap, 3, .7f, dt) + q.Bak * .004f, pZ - .010f * dwi)); Rt = e.T.rotation * Quaternion.Euler(pTil, pYaw, 0) * Quaternion.Euler(0, 0, -r);
            for (int i = 0; i < 2; i++) { float sd = Sd(i); var h = i == 0 ? hR : hL; var rt = Rt * Quaternion.Euler(0, 0, r * hU); e.SonW(i, At + Rt * (new Vector3(sd * h[0], h[1], h[2])), rt * new Vector3(-sd * h[3], h[8], -h[4]), rt * new Vector3(-sd * h[5], h[6], h[7]), h[9], 0, new Vector3(sd * h[10], h[11], h[12])); }
        }
        // 손: 손바닥 자리 셋, 손바닥이 보는 쪽(안, 앞), 손가락 쪽(안, 위, 뒤), 손바닥 위아래, 쥔 만큼
        const float hU = .35f; static readonly float[] hR = { 0.044f, -0.045f, 0.009f, 0.95f, 0.1f, 0.1f, 0.7f, 0.6f, 0f, 0.45f, 0.6f, -1f, -0.2f }, hL = { 0.01f, -0.063f, 0.004f, 0f, 0.1f, -0.2f, 0.1f, 0.95f, 1f, 0.15f, 0.3f, -1f, -0.1f };
        // 구경하는 애들. 갈수록 더 들여다봄
        void Gugyeong(Ae e) => e.Jit("물고리 구경", (q, dt) =>
        {
            bool dc = e == kkong; float x = q.Sec + e.seed, k = e.dp.To(dc && kkS == 0 ? 1.05f : dc && kkS == 1 ? -.3f : e.gada != null ? .1f : e.gi, 1.6f, .7f, dt), w = Mathf.Sin(x * 1.1f); int n = e.Beon; float nc = dc ? .45f : 1; q.Eong(.016f * w, -.018f - .085f * k * nc, -.055f * k * nc); q.Deung(5 + 27 * k + 1.2f * Mathf.Sin(x * 2.2f), 2 * w, -2 * w); q.Gogae(-3 - (dc ? -9 : 5) * k, 0, 3 * Mathf.Sin(x * .8f)); q.Bal(0, .045f, 0, .03f, 0, 12); q.Bal(1, .045f, 0, -.02f, 0, 13);
            if (dc && kkS == 1) { float a = S((kkT - .02f) / .14f); var h = q.Turn(Jase.Head); e.SonW(0, Vector3.Lerp(e.L(.16f, .60f, .12f), q.Spot(Jase.Head, new Vector3(.030f, .165f + .006f * Mathf.Sin(kkT * 17), .150f)), a), h * new Vector3(-.2f, -.25f, -.95f), h * new Vector3(-.80f, .50f, .1f), .1f, .006f, new Vector3(.75f, -.5f, .1f)); q.Pal(1, new Vector3(-.16f, -1, .05f), new Vector3(-.06f, -1, .24f)); return; }
            if (n == 0) { e.Heori(0); e.Heori(1); } else if (n == 1) q.Dwitjim(); else if (n == 2) { for (int i = 0; i < 2; i++) { float sd = Sd(i); e.SonW(i, q.Mureup(i) + e.D(-sd * .004f, .050f + .05f * (1 - k), .048f), e.D(0, -.55f, -.8f), e.D(-sd * .25f, -.75f, .5f), .25f, .008f, new Vector3(sd, -.1f, -.3f)); } } else { q.Nwa(); q.Pal2(.16f, -1, .06f, .04f, -1, .26f); }
        }, .3f);

        // ── 한 장 ──
        bool Nul() { if (Time.frameCount - botF <= 1) return botP; if (mak == 1) return Mathf.PerlinNoise(T * 5, 3) > .5f; return Sonnol.Jwi; }
        public override void Haru()
        {
            if (haT > 0) haT -= dt; bool was = nul; nul = Nul() && haT <= .5f && heun < 0 && sae < 0; if (nul && !was) { nul0 = T; beon++; j.Snd("tagak", At, .16f, 1.7f); } if (!nul && was) j.Snd("tagak", At, .08f, 2.1f);
            // 기울기랑 들썩임. 마우스가 간 만큼 그대로
            gi0 = gi; gi = Mathf.Clamp(gi + j.gan.x * 118, -46, 46); float o = noP; noP = Mathf.Clamp(noP + j.gan.y * .20f, -.030f, .034f); float gx = gi, gy = noP;
            Heundeulgi(ref gx, ref gy); float v = (noP - o) / dt; s.Tuk(-(v - noV) * 165); noV = v; s.Haru(nul, gi, dt); Geolrim(); Kkong(); Sae_();
            Geotgi(); if (camK > .5f && T > .45f) Kamera_();
            float J = Mathf.Clamp01(s.J / 420), hw = heun >= 0 ? .5f : 0; so.volume = Mathf.Lerp(so.volume, Mathf.Clamp01(J * .75f + hw + s.E * .0012f) * .60f, Ex(J > .1f ? 24 : 7, dt)); so.pitch = 1.12f - .22f * s.dan + .10f * J; if (so.volume > .002f && !so.isPlaying) so.Play(); else if (so.volume < .001f && so.isPlaying) so.Pause();
            na.bora = At + Rt * new Vector3(0, .004f, 0); if (sae < 0 && !(kkT >= 0 && kkS == 1)) na.Pyo(keut >= 0 ? null : wit > 0 ? "heh" : Gakkai_() ? "jip" : null, .2f); wit -= dt;
            foreach (var e in ae) if (!e.na) { e.bora = At; if (e.u > 0 && (e.u -= dt) <= 0) e.Eol(0); int n = s.Geollin; e.gi = Mathf.Lerp(.50f, 1, n / 8f); if (e == kkong && kkT >= 0) continue; if (e.gada != null && geoT > .4f) e.gada = Gil(e); if (e.gada == null) { e.Yaw(At); if (e.Far(Jari(e)) > .16f && geoT > .4f) { e.v = 1.5f; e.gada = Gil(e); } } }
            j.last = $"물고리 단추 {beon}번, 건 것 {sugo}개, 다 걸기 {ssot}번, 물 샘 {saen}번";
        }
        // 막대 바로 위에 떠 있는 고리가 있나
        bool Gakkai_() { for (int i = 0; i < Mulsok.N; i++) { if (s.geon[i] >= 0) continue; var m = s.Mid(i); for (int p = 0; p < 3; p++) if (m.y > Mulsok.Ty[p] - 1 && m.y < Mulsok.Ty[p] + 13 && Mathf.Abs(m.x - Mulsok.Px[p]) < 8) return true; } return false; }
        // 고리가 걸리고 빠짐
        void Geolrim()
        {
            int n = s.Geollin; if (s.keol >= 0 && T > .8f) { int p = Mathf.Max(0, s.geon[s.keol]); sugo++; j.Snd(Ttok, At, .5f, (p == 0 ? .90f : p == 1 ? 1.12f : 1) * R(.98f, 1.03f)); wit = .5f; if (beon > 1) haem = true; var w = j.Malae(kkong); if (n == 7 && hanaMal == 0) { hanaMal = 1; if (j.Hae(w, 1, "물고리하나")) wit = 0; } else if (w != null && R(0, 1) < .35f) j.Hae(w, 0, "물고리걸림"); foreach (var e in ae) if (!e.na && e.u <= 0 && R(0, 1) < .5f) { e.Eol(2); e.u = .7f; } }
            if (s.ppa >= 0 && heun < 0 && kkT < 0) { sel = T; if (n >= 4 && Yeoreot) j.Hae(j.Malae(), 0, "물고리빠짐"); } if (keut >= 0) return; if (n < Mulsok.N) { ju = 0; return; } ju += dt; if (ju < .55f) return;
            keut = 0; ssot++; haem = true; j.Thud(.05f); j.Snd("clap", na.P, Yeoreot ? .3f : 0, 1.1f); j.Snd(Chullang, At, .4f, 1.2f); for (int i = 0; i < 80; i++) Geopum(new Vector2(R(-28, 28), R(-34, -20)), R(.4f, 1.7f), 0, R(60, 150)); na.Eol(2); na.b.Kkuk(1.4f); foreach (var e in ae) if (!e.na) { e.Eol(2); e.u = 2.4f; e.b.Kkuk(1.2f); } j.Hae(j.Malae(), 1, "물고리다");
        }
        // 흔들기. 손으로 마구 흔들거나, 다 건 다음엔 저절로 흔들어 쏟음
        void Heundeulgi(ref float gx, ref float gy)
        {
            hT += dt; if (hT > .45f) hN = 0; bool k = hx.Step(j.gan.x, dt); k |= hy.Step(j.gan.y, dt); if (k) { hN = hT < .24f ? hN + 1 : 0; hT = 0; if (hN >= 4 && haT <= 0) { s.Heundeul(55); heunK += .16f; Mulbang(3); if (keut >= .6f && heun < 0) heun = .5f; } } heunK = Mathf.Max(0, heunK - dt * .12f);
            if (keut >= 0) { keut += dt; if (keut > 2.5f && heun < 0) heun = 0; } if (heun < 0) return; float o = heun; heun += dt; float a = S(heun / .12f) * (1 - S((heun - 1.05f) / .2f)); gi = Mathf.Lerp(gi, 15 * Mathf.Sin(heun * 25) * a, Ex(30, dt)); noP = Mathf.Lerp(noP, .026f * Mathf.Sin(heun * 38) * a, Ex(40, dt)); if ((int)(heun / .09f) != (int)(o / .09f) && a > .3f) { s.Heundeul(95); Mulbang(5); if ((int)(heun / .18f) != (int)(o / .18f)) j.Snd(Chullang, At, .30f, R(1.1f, 1.4f)); na.Eol(2); }
            if (heun > 1.25f) { heun = -1; keut = -1; hanaMal = 0; na.Eol(0); heunK = 1.2f; }
        }
        void Mulbang(int n) { for (int i = 0; i < n; i++) Geopum(new Vector2(R(-27, 27), R(-10, 28)), R(.4f, 1.3f), 0, R(30, 80)); }
        // 마개로 물이 찍. 너무 흔들었을 때. 세 번까지만
        void Sae_()
        {
            if (sae < 0) { if (heunK > 1 && saen < 3 && heun < 0 && kkT < 0) { heunK = 0; saen++; sae = 0; j.Snd(Jjik_, At, .55f); na.Pyo("aya", 1.15f); s.level = Mathf.Max(24, s.level - 3.4f); foreach (var e in ae) if (!e.na) { e.Eol(2); e.u = 1.6f; } } else return; }
            float o = sae; sae += dt; var p = At + Rt * new Vector3(.021f, .062f, .008f); var to = na.b.Spot(Jase.Head, new Vector3(.01f, .085f, .15f)); if (sae < .34f) { float t = .16f; var v = (to - p) / t + Vector3.up * (4.9f * t); Ch.Spray(p, v * .94f, .16f, Mathf.Max(1, (int)(dt * 230)), .0065f, .19f, new Color(.80f, .92f, 1, .75f), true); if (sae > .12f) Ch.Spray(to, (p - to).normalized * .5f + Vector3.up * .3f, .55f, 1 + (int)(dt * 90), .006f, .32f, new Color(.86f, .95f, 1, .8f), true); } if (sae > .34f && sae < .85f) Ch.Spray(to + Random.insideUnitSphere * .05f, na.T.right * (Mathf.Cos(sae * 27) * .8f) + Vector3.up * .2f, .35f, (int)(dt * 70 + R(0, 1)), .006f, .3f, new Color(.86f, .95f, 1, .8f), true);
            if (o < .4f && sae >= .4f) j.Hae(j.Malae(), 1, "물고리샘"); if (sae > 1.15f) { sae = -1; na.Pyo(null); }
        }
        // 들여다보던 덕배랑 이마를 콩. 게임기가 덜컥해서 걸어 둔 고리가 몇 개 빠짐
        void Kkong()
        {
            if (kkT < 0) { if (kkHaem || !Yeoreot || T < 7 || s.Geollin < 6 || s.Geollin > 7 || heun >= 0 || sae >= 0 || keut >= 0 || nul || geot || camK < .5f) return; foreach (var e in ae) if (e.Beon == 0 && !e.na && e.gada == null && e.Far(Jari(e)) < .25f) kkong = e; if (kkong == null) return; kkHaem = true; kkT = 0; kkS = 0; kkong.v = 1.0f; kkong.meot = .03f; kkong.gada = na.P + dir * .45f + na.T.right * .02f; return; }
            kkT += dt; var h = kkong; if (kkS == 0) { h.Yaw(na.P); h.bora = At; float d = Vector3.Distance(h.f.HeadBone.position, na.f.HeadBone.position); if (d < .325f && kkT > .3f || kkT > 1.5f) { bool dat = d < .40f; kkS = 1; kkT = 0; if (!dat) { kkT = -1; h.gada = null; kkong = null; return; } h.gada = null; j.Thud(.07f, .010f); j.Snd(Kong_, na.P, .8f); na.Pyo("aya", 1.1f); h.Pyo("aya", 1.2f); na.gr.v += 26; h.b.Millim(dir * .9f); s.Heundeul(75); s.Tuk(100); foreach (var e in ae) if (!e.na && e != h) { e.Eol(2); e.u = 1.8f; } } return; }
            if (kkT - dt < .45f && kkT >= .45f) j.Hae(h, 1, "물고리박치기"); if (kkT > 1.5f) { kkT = -1; kkong = null; h.Pyo(null); h.v = 1.4f; h.meot = .09f; h.gada = Jari(h); }
        }
        // 걸으면 카메라는 평소대로 등 뒤. 서면 다시 어깨 너머로
        void Geotgi()
        {
            geot = j.geot.sqrMagnitude > .04f; if (geot) { if (camK > .5f) { camK = 0; var a = j.Lens.transform.eulerAngles; j.cam.yaw = a.y; j.KamKkeut(); } geoT = 0; na.b.gal = Vector3.ClampMagnitude(j.CamF * j.geot.y + j.CamR * j.geot.x, 1) * (Pad.Dash ? 2.6f : 1.4f); return; }
            geoT += dt; na.b.gal = Vector3.zero; if (geoT < .45f) { na.b.bo = na.T.eulerAngles.y; return; } if (camK < .5f) { camK = 1; dir = -j.CamR; ga = na.P; } na.b.bo = Quaternion.LookRotation(dir).eulerAngles.y;
        }
        void Kamera_()
        {
            var r = Vector3.Cross(Vector3.up, dir); var c = na.P + dir * pZ + r * pX + Vector3.up * (pY + noP * .3f); float az = cAz * Mathf.Deg2Rad, el = cEl * Mathf.Deg2Rad; var v = (r * Mathf.Sin(az) - dir * Mathf.Cos(az)) * Mathf.Cos(el) + Vector3.up * Mathf.Sin(el); bool nb = sae >= 0 || kkT >= 0; var look = c + (nb ? Vector3.up * .035f - dir * .030f : Vector3.zero) + Vector3.Cross(Vector3.up, -v).normalized * cOx + Vector3.up * cOy; j.Kamera(look + v * cFar, look, cFov + (nb ? 4 : 0), nb ? 2.2f : 1.3f);
        }

        // ── 그리기 ──
        public override void Late()
        {
            if (!D) return; D.SetPositionAndRotation(At, Rt); dan_.localPosition = new Vector3(.022f, -.054f, -.0015f + .0025f * s.dan); for (int i = 0; i < gori.Length; i++)
            {
                var m = s.Mid(i); var d = s.b[i] - s.a[i]; float sp = s.Vel(i).magnitude; bool tteo = s.geon[i] < 0 && s.dada[i] <= 0; pi[i] = Mathf.Lerp(pi[i], tteo ? (18 + 26 * Mathf.Sin(T * 2.3f + i * 1.9f)) * Mathf.Clamp01(sp / 30) : 0, Ex(tteo ? 5 : 11, dt)); ze[i] = Mathf.Lerp(ze[i], s.geon[i] >= 0 ? 9.4f : m.y < -21 ? 7.6f : 9 + 1.1f * Mathf.Sin(T * 1.7f + i * 2.4f), Ex(6, dt)); gori[i].localPosition = new Vector3(m.x, m.y, ze[i]) * .001f; gori[i].localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg) * Quaternion.Euler(-pi[i], 0, 0);
            }
            Eomji(eomji, eomTip, new Vector3(.0215f, -.0545f, -.0095f + .0028f * s.dan - (nul ? 0 : .0035f))); Eomji(eomL, eomTipL, new Vector3(-.0300f, -.050f, -.0135f)); GeopumHaru();
        }
        void Eomji(Transform t, Vector3 tip, Vector3 at) { if (!t) return; var p = t.position; Vector3 a = t.TransformPoint(tip) - p, b = D.TransformPoint(at) - p; t.rotation = Quaternion.FromToRotation(a, b) * t.rotation; }

        // 거품이랑 물줄기, 물 낯. 판 하나에 다 그림. 자리는 게임기 안 mm
        struct Bang { public Vector3 p; public float r, sp, t, w; public int k; } readonly List<Bang> bang = new List<Bang>(); const int Most = 170; Transform gm_; Mesh gg; Material gmat, mD, mY; Texture2D gtex; Vector3[] gv = new Vector3[(Most + 14) * 4], gn = new Vector3[(Most + 14) * 4]; readonly Vector2[] gu = new Vector2[(Most + 14) * 4]; float naO, naI;
        void Geopum(Vector2 p, float r, int k, float sp) { if (bang.Count < Most) bang.Add(new Bang { p = new Vector3(p.x, p.y, R(3.5f, 14)), r = r, sp = sp, k = k, w = R(0, 9) }); }
        void GeopumMandeulgi()
        {
            var x = new Texture2D(128, 64, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "거품" }; var c = new Color32[128 * 64]; for (int y = 0; y < 64; y++) for (int i = 0; i < 128; i++) { float a; if (i < 64) { float u = (i - 31.5f) / 30, v = (y - 31.5f) / 30, m = Mathf.Sqrt(u * u + v * v); a = m > 1 ? 0 : .13f + .62f * Mathf.Exp(-Mathf.Pow((m - .82f) / .11f, 2)); float hl = new Vector2(u + .34f, v - .36f).magnitude; a = Mathf.Max(a, Mathf.Clamp01(1.35f - hl * 4.6f)); if (m > .93f) a *= Mathf.Clamp01((1 - m) / .07f); } else if (i > 118 && y < 9) a = .30f; else { float u = (i - 90) / 18f, v = (y - 34) / 24f; a = .55f * Mathf.Exp(-u * u * 1.6f) * Mathf.Clamp01(1 - v * v); } c[y * 128 + i] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(a))); } x.SetPixels32(c); x.Apply(); gtex = x;
            gmat = new Material(St.filmMat); gmat.SetTexture("_BaseMap", x); gmat.SetColor("_BaseColor", Color.white); gmat.SetFloat("_Smoothness", .2f); gmat.renderQueue = 3015; gg = new Mesh { name = "거품" }; gg.MarkDynamic(); gg.vertices = gv; gg.normals = gn; gg.uv = gu; var t = new int[(Most + 14) * 6]; for (int i = 0; i < Most + 14; i++) { int q = i * 4, z = i * 6; t[z] = q; t[z + 1] = q + 1; t[z + 2] = q + 2; t[z + 3] = q; t[z + 4] = q + 2; t[z + 5] = q + 3; } gg.triangles = t; gg.bounds = new Bounds(Vector3.zero, Vector3.one * .3f); gm_ = j.Mul("거품", gg, gmat, D); Geurimja(gm_, false);
        }
        void Pan(ref int n, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 no, float u0, float v0, float u1, float v1) { int q = n++ * 4; gv[q] = a * .001f; gv[q + 1] = b * .001f; gv[q + 2] = c * .001f; gv[q + 3] = d * .001f; for (int i = 0; i < 4; i++) gn[q + i] = no; gu[q] = new Vector2(u0, v0); gu[q + 1] = new Vector2(u0, v1); gu[q + 2] = new Vector2(u1, v1); gu[q + 3] = new Vector2(u1, v0); }
        void GeopumHaru()
        {
            // 살창에서 나옴. 가만히 있어도 하나씩 뽀글
            naO += dt * (s.J * .60f + (nul && s.dan < 1 ? 40 : 0)); while (naO > 1) { naO -= 1; Geopum(new Vector2(20 + R(-4.4f, 4.4f), R(-33.5f, -31)), R(0, 1) < .12f ? R(1.1f, 1.8f) : R(.35f, .95f), 0, R(40, 95)); } naI += dt * (s.J * .055f); while (naI > 1) { naI -= 1; Geopum(new Vector2(20 + R(-3, 3), R(-32, -26)), R(1.5f, 2.5f), 1, 0); } if (R(0, 1) < dt * 1.3f) { int i = Random.Range(0, Mulsok.N); var m = s.Mid(i); Geopum(m + new Vector2(R(-4, 4), 1.5f), R(.35f, .8f), 0, R(24, 45)); }
            var L = j.Lens.transform; Vector3 rt = D.InverseTransformDirection(L.right), up = D.InverseTransformDirection(L.up), no = (D.InverseTransformDirection(-L.forward) + D.InverseTransformDirection(Vector3.up) * .8f).normalized; float g = s.gi * Mathf.Deg2Rad; var wi = new Vector2(-Mathf.Sin(g), Mathf.Cos(g)); int n = 0; for (int i = bang.Count - 1; i >= 0; i--)
            {
                var b = bang[i]; b.t += dt; var p = new Vector2(b.p.x, b.p.y); var u = s.Mulsal(p); p += (u * (b.k == 1 ? .95f : .72f) + wi * b.sp + new Vector2(Mathf.Sin(b.t * 13 + b.w) * 9, 0)) * dt; p.x = Mathf.Clamp(p.x, -29.2f, 29.2f); p.y = Mathf.Max(p.y, -34); float top = Mathf.Min(34.5f, s.Myeon(p.x, s.gi)); bool wit = p.y > top - b.r * .5f; if (wit) p.y = top - b.r * .5f; b.p.x = p.x; b.p.y = p.y; if (b.k == 1 ? b.t > .34f || wit : wit && b.t > .1f && R(0, 1) < dt * 5 || b.t > 6) { bang[i] = bang[bang.Count - 1]; bang.RemoveAt(bang.Count - 1); continue; } bang[i] = b;
                if (b.k == 1) { float l = 5 + u.magnitude * .022f, w = b.r * Mathf.Sin(Mathf.Clamp01(b.t / .34f) * Mathf.PI); var z = new Vector3(u.x, u.y, 0).normalized; var y = new Vector3(z.y, -z.x, 0) * w; z *= l; Pan(ref n, b.p - z - y, b.p + z - y, b.p + z + y, b.p - z + y, no, .52f, .12f, .90f, .95f); } else { float r = b.r * Mathf.Clamp01(b.t * 12 + .3f); Pan(ref n, b.p - (rt + up) * r, b.p + (up - rt) * r, b.p + (rt + up) * r, b.p + (rt - up) * r, no, .002f, 0, .498f, 1); }
            }
            // 물 낯. 앞 유리에서 뒷벽까지
            float d = s.gi + chul.To(0, 2.3f, .16f, dt); chul.v -= (gi - gi0) * 9; Vector3 nw = D.InverseTransformDirection(Vector3.up); Vector3 Q(float x, float z) => new Vector3(x, Mathf.Clamp(s.Myeon(x, d), -34, 34.6f), z); const int K = 12; for (int i = 0; i < K; i++) { float x0 = Mathf.Lerp(-29.7f, 29.7f, i / (float)K), x1 = Mathf.Lerp(-29.7f, 29.7f, (i + 1f) / K); Vector3 a = Q(x0, 1), b = Q(x0, 16.5f), c = Q(x1, 16.5f), e = Q(x1, 1); if (a.y > 34.5f && e.y > 34.5f) continue; Pan(ref n, a, b, c, e, nw, .96f, .04f, .98f, .08f); }
            for (int i = n * 4; i < gv.Length; i++) gv[i] = Vector3.zero; gg.vertices = gv; gg.normals = gn; gg.uv = gu;
        }
        Chul chul, naer;

        // ── 소리 ── 물속에서 뽀글거림(끊김 없이 돎), 고리가 막대에 톡, 찰랑, 마개로 찍, 이마 콩
        static AudioClip Ppogeul { get { var l = new List<(float t, float f, float a, float d)>(); var q = new System.Random(3); for (int i = 0; i < 46; i++) { float u = (float)q.NextDouble(); l.Add(((i + (float)q.NextDouble()) / 46 * 1.6f, 300 + 900 * u * u + 140 * (float)q.NextDouble(), .15f + .20f * (float)q.NextDouble() * (1 - u * .5f), 34 + 46 * u)); } float lo = 0, lo2 = 0; return Sfx.New("물고리 뽀글", 1.6f, (t, r) => { float y = 0; for (int i = 0; i < l.Count; i++) { var b = l[i]; float x = t - b.t; if (x < 0) x += 1.6f; if (x > .11f) continue; y += b.a * Mathf.Sin(6.2832f * b.f * x * (1 + 2.6f * x)) * Mathf.Min(1, x * 500) * Mathf.Exp(-x * b.d); } lo += (Nz(r) - lo) * .06f; lo2 += (lo - lo2) * .06f; return y + lo2 * .9f; }); } }
        static AudioClip Ttok => Sfx.New("물고리 톡", .16f, (t, r) => Mathf.Sin(6.2832f * 830 * t) * .42f * Mathf.Exp(-t * 58) + Mathf.Sin(6.2832f * 1960 * t) * .20f * Mathf.Exp(-t * 95) + Mathf.Sin(6.2832f * 310 * t) * .22f * Mathf.Exp(-t * 34) + Nz(r) * .22f * Mathf.Exp(-t * 420));
        static AudioClip Chullang { get { float a = 0, b = 0; return Sfx.New("물고리 찰랑", .42f, (t, r) => { float n = Nz(r), k = .05f + .10f * Mathf.Exp(-t * 9); a += (n - a) * k; b += (a - b) * .02f; float e = Mathf.Sin(Mathf.Clamp01(t / .05f) * 1.5708f) * Mathf.Exp(-t * 7.5f); return ((a - b) * 1.5f * (1 + .5f * Mathf.Sin(t * 74)) + .22f * Mathf.Sin(6.2832f * (420 + 500 * t) * t) * Mathf.Exp(-t * 16) + .16f * Mathf.Sin(6.2832f * (640 + 900 * t) * Mathf.Max(0, t - .09f)) * (t > .09f ? Mathf.Exp(-(t - .09f) * 24) : 0)) * e; }); } }
        static AudioClip Jjik_ { get { float a = 0; return Sfx.New("물고리 찍", .46f, (t, r) => { float n = Nz(r); a += (n - a) * .30f; float e = Mathf.Clamp01(t / .012f) * (t < .32f ? 1 : Mathf.Exp(-(t - .32f) * 34)); return ((n - a) * .34f + .20f * Mathf.Sin(6.2832f * (1500 + 900 * Mathf.Exp(-t * 18)) * t)* Mathf.Exp(-t * 26)) * e * (.75f + .25f * Mathf.Sin(t * 260)); }); } }
        static AudioClip Kong_ => Sfx.New("물고리 콩", .24f, (t, r) => Mathf.Sin(6.2832f * (265 - 210 * t) * t) * .72f * Mathf.Exp(-t * 26) + Mathf.Sin(6.2832f * 690 * t) * .26f * Mathf.Exp(-t * 62) + Nz(r) * .30f * Mathf.Exp(-t * 300));

        // 시험 손. 가라앉는 고리를 막대 쪽으로 기울이고 다 내려오면 또 누름
        int botF = -9; float botM; bool botP; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go) { botF = Time.frameCount; botP = s.Meori(skill, dt); botM = Mathf.Lerp(botM, s.Mok, Ex(11, dt)); mv = new Vector2(Mathf.Clamp(botM - gi, -170 * dt, 170 * dt) / 118, 0); if (keut >= 0 || heun >= 0 || sae >= 0) botP = false; }

        // <물속>
        // 물속 셈. 자리는 게임기 창 한가운데서 mm(x 오른쪽, y 위). 고리는 옆에서 본 막대 하나로 침(양 끝 점 둘이 11mm로 이어짐). 물에 눌리면 넓은 쪽으로 천천히, 모로 서면 빨리 가라앉음
        public class Mulsok
        {
            public const int N = 8; public static readonly float[] Px = { -19, 0, 19 }, By = { -21, -7, -14 }, Ty = { 0, 15, 8 }; const float L = 11, G = 330, Kn = 8.2f, Kt = 3.0f; const float Ap = 1.2f; const float Dop = 40;
            public readonly Vector2[] a = new Vector2[N], b = new Vector2[N], va = new Vector2[N], vb = new Vector2[N]; readonly Vector2[] oa = new Vector2[N], ob = new Vector2[N]; public readonly int[] geon = new int[N]; public readonly float[] geonT = new float[N], dada = new float[N];      // geon은 걸린 막대, geonT는 걸린 지 몇 초, dada는 어디 닿아 있음
            public float dan, J, C, E, W, gi, level = 31.5f, t; float giV; System.Random r = new System.Random(5); public int keol, ppa;      // dan은 단추가 눌린 만큼, J 물살, C 도는 물, E 어수선한 물, W 게임기가 돌 때 뒤처지는 물, gi 기운 각도(+가 오른쪽 아래)
            public Vector2 Mid(int i) => (a[i] + b[i]) / 2; public Vector2 Vel(int i) => (va[i] + vb[i]) / 2; public int Geollin { get { int n = 0; for (int i = 0; i < N; i++) if (geonT[i] > .35f) n++; return n; } } float R(float x, float y) => x + (float)r.NextDouble() * (y - x);
            public Mulsok(int seed) { r = new System.Random(seed); int[] at = { 1, 1, 0, -1, -1, -1, -1, -1 }; for (int i = 0, k = 0; i < N; i++) { geon[i] = -1; Vector2 m; float g = 0; if (at[i] >= 0) { m = new Vector2(Px[at[i]], By[at[i]] + 1 + 2 * k++); if (i == 1) k = 0; } else { m = new Vector2(-21 + (i - 3) * 11.5f, -26 + R(0, 9)); g = R(-.3f, .3f); } var d = new Vector2(Mathf.Cos(g), Mathf.Sin(g)) * L / 2; a[i] = m - d; b[i] = m + d; } }
            public Vector2 Mulsal(Vector2 p)
            {
                float y = p.y + 35, x = p.x - 20 + y * .20f, w = 8.5f + .15f * y, X = (p.x + 30) / 60 * Mathf.PI, Y = y / 70 * Mathf.PI, up = J * Mathf.Exp(-x * x / (w * w)) * Mathf.Clamp01((36 - p.y) / 22); var u = new Vector2(-up * .20f, up);
                u.x += C * Mathf.Sin(X) * Mathf.Cos(Y); u.y -= C * 1.17f * Mathf.Cos(X) * Mathf.Sin(Y); u.x += E * Mathf.Sin(p.y * .13f + t * 3.1f + 1) * Mathf.Cos(p.x * .09f - t * 2.3f); u.y += E * Mathf.Sin(p.x * .14f - t * 2.7f) * Mathf.Cos(p.y * .06f + t * 1.9f); u += new Vector2(-p.y, p.x) * W; return u;
            }
            // 흔들림. 물이 어수선해지면서 걸린 것도 빠짐
            public void Heundeul(float k) { E = Mathf.Min(230, E + k); if (k > 20) for (int i = 0; i < N; i++) { var v = new Vector2(R(-1, 1), geon[i] >= 0 ? R(1.4f, 3.2f) : R(.3f, 1.2f)) * k * .5f; va[i] += v; vb[i] += v + new Vector2(0, R(-1, 1) * k * .3f); } }
            // 게임기를 위아래로 탁 움직임. 물보다 무거워서 고리만 조금 늦게 따라옴
            public void Tuk(float v) { v = Mathf.Clamp(v, -110, 110); for (int i = 0; i < N; i++) { va[i].y += v; vb[i].y += v; } }
            // 물 높이. 게임기를 기울여도 물은 반듯함. 빈 데(넓이 그대로)는 높은 구석으로 몰림
            public float Myeon(float x, float d) { float k = Mathf.Tan(Mathf.Clamp(d, -55, 55) * Mathf.Deg2Rad), m = Mathf.Abs(k), bin = Mathf.Max(1, 35 - level) * 60, c = level; if (m * 30 > 35 - level) c = 35 + 30 * m - m * Mathf.Min(60, Mathf.Sqrt(2 * bin / m)); return c + x * k; }
            public void Haru(bool nul, float to, float dt)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt(dt / .0034f)); float h = dt / n, g0 = gi; keol = ppa = -1;
                for (int q = 0; q < n; q++)
                {
                    t += h; float o = gi; gi = Mathf.Lerp(g0, to, (q + 1f) / n); float gv = (gi - o) / h * Mathf.Deg2Rad; W = Mathf.Clamp(W + (gv - giV) * .55f, -6, 6) * Mathf.Exp(-h / .40f); giV = gv;
                    if (nul && dan < 1) { dan = Mathf.Min(1, dan + h / .42f); J += (190 + 330 * dan - J) * Mathf.Min(1, h / .045f); C += J * h * .85f; E += J * h * .42f; } else { if (!nul) dan = Mathf.Max(0, dan - h / .20f); J *= Mathf.Exp(-h / .30f); } C *= Mathf.Exp(-h / .75f); E *= Mathf.Exp(-h / .65f);
                    Hana(h);
                }
            }
            void Hana(float h)
            {
                float s = Mathf.Sin(gi * Mathf.Deg2Rad), c = Mathf.Cos(gi * Mathf.Deg2Rad); var g = new Vector2(s, -c) * G;
                for (int i = 0; i < N; i++)
                {
                    var d = (b[i] - a[i]).normalized; var nn = new Vector2(-d.y, d.x); float sh = geon[i] >= 0 && E < 130 ? .22f : 1; Vector2 wa = Mulsal(a[i]) * sh - va[i], wb = Mulsal(b[i]) * sh - vb[i], w = (wa + wb) / 2; float m = w.magnitude, f = m > .01f ? Vector2.Dot(d, w) / m : 0, ap = Ap * f, ex = 1 + m / 160;      // 앞서가는 끝이 물에 더 눌림. 그래서 팔랑거리면서 누움
                    va[i] += (g + (nn * (Vector2.Dot(wa, nn) * Kn * (1 + ap)) + d * (Vector2.Dot(wa, d) * Kt)) * ex) * h; vb[i] += (g + (nn * (Vector2.Dot(wb, nn) * Kn * (1 - ap)) + d * (Vector2.Dot(wb, d) * Kt)) * ex) * h;
                    if (geon[i] < 0 && Dop > 0) { var md = Mid(i); for (int p = 0; p < 3; p++) { float u = md.y - Ty[p], ex_ = Px[p] - md.x; if (u > -1 && u < 13 && Mathf.Abs(ex_) < 8.5f) { float q = ex_ * Dop * (Geollin > 5 ? 1.7f : 1) * h; va[i].x += q; vb[i].x += q; } } }      // 막대 끝 바로 위까지 왔으면 아주 조금 끌어 줌
                    va[i] = Vector2.ClampMagnitude(va[i], 420); vb[i] = Vector2.ClampMagnitude(vb[i], 420); oa[i] = a[i]; ob[i] = b[i]; a[i] += va[i] * h; b[i] += vb[i] * h; dada[i] = Mathf.Max(0, dada[i] - h * 8);
                }
                for (int k = 0; k < 4; k++)
                {
                    for (int i = 0; i < N; i++) { var d = b[i] - a[i]; float l = d.magnitude; if (l < .01f) { d = Vector2.right; l = 1; } d *= (l - L) / l / 2; a[i] += d; b[i] -= d; }
                    for (int i = 0; i < N; i++) for (int j = i + 1; j < N; j++) Gyeop(i, j);
                    for (int i = 0; i < N; i++) { geon[i] = Kkin(i); Byeok(ref a[i], i); Byeok(ref b[i], i); for (int p = 0; p < 3; p++) Makdae(i, p); }
                }
                for (int i = 0; i < N; i++)
                {
                    var na = (a[i] - oa[i]) / h; var nb = (b[i] - ob[i]) / h; float k = dada[i] > .9f ? 1 - Mathf.Min(1, 3.2f * h) : 1; va[i] = na * k; vb[i] = nb * k;
                    int p = geon[i]; bool on = p >= 0 && Mid(i).y < Ty[p] - 3.5f; float was = geonT[i]; geonT[i] = on ? geonT[i] + h : 0; if (on && was < .12f && geonT[i] >= .12f) keol = i; if (!on && was > .35f) ppa = i;
                }
            }
            // 막대가 고리 구멍에 들어와 있나
            int Kkin(int i) { for (int p = 0; p < 3; p++) { float x = Px[p], u = a[i].x - x, w = b[i].x - x; if (u * w >= 0) continue; float y = Mathf.Lerp(a[i].y, b[i].y, u / (u - w)); if (y > By[p] - .5f && y < Ty[p] + .3f) return p; } return -1; }
            void Byeok(ref Vector2 p, int i)
            {
                var o = p; p.y = Mathf.Min(p.y, Mathf.Clamp(Myeon(Mathf.Clamp(p.x, -29, 29), gi) - 1.6f, -20, 34)); float cx = 23, cy = 28; float qx = Mathf.Abs(p.x) - cx, qy = Mathf.Abs(p.y) - cy; if (qx > 0 && qy > 0) { float m = Mathf.Sqrt(qx * qx + qy * qy); if (m > 6) { p.x = Mathf.Sign(p.x) * (cx + qx * 6 / m); p.y = Mathf.Sign(p.y) * (cy + qy * 6 / m); } } else { p.x = Mathf.Clamp(p.x, -29, 29); p.y = Mathf.Clamp(p.y, -34, 34); }
                if (o.y < p.y - .0001f || o.x != p.x) dada[i] = 1;
            }
            void Makdae(int i, int p)
            {
                float x = Px[p]; if (geon[i] == p) { float y = By[p] + 1; if (a[i].y < y) { a[i].y = y; dada[i] = 1; } if (b[i].y < y) { b[i].y = y; dada[i] = 1; } }
                else { Vector2 u = new Vector2(x - 4.8f, By[p] - .85f), w = new Vector2(x + 4.8f, By[p] - .85f); Bakat(ref a[i], ref b[i], u, w, 1.85f, i); }
                Jeom(ref a[i], x, p, i); Jeom(ref b[i], x, p, i);
            }
            void Jeom(ref Vector2 q, float x, int p, int i) { float y = Mathf.Clamp(q.y, By[p], Ty[p] - 1.3f), rr = 2.25f; var d = q - new Vector2(x, y); float m = d.magnitude; if (m >= rr) return; if (m < .001f) { d = Vector2.right; m = 1; } q += d * ((rr - m) / m); dada[i] = Mathf.Max(dada[i], .8f); }
            void Bakat(ref Vector2 p, ref Vector2 q, Vector2 u, Vector2 w, float rr, int i) { Gakkai(p, q, u, w, out float s, out float z, out var d); float m = d.magnitude; if (m >= rr) return; if (m < .02f) { d = (p + q) / 2 - (u + w) / 2; d = new Vector2(0, d.y >= 0 ? 1 : -1); m = 0; } else d /= m; d *= rr - m; float k = (1 - s) * (1 - s) + s * s; p += d * ((1 - s) / k); q += d * (s / k); dada[i] = 1; }
            void Gyeop(int i, int j)
            {
                var e = (a[i] + b[i] - a[j] - b[j]) / 2; if (e.sqrMagnitude > 170) return; Gakkai(a[i], b[i], a[j], b[j], out float s, out float z, out var d); float m = d.magnitude; if (m >= 2) return; if (m < .02f) { var n = b[j] - a[j]; n = new Vector2(-n.y, n.x).normalized; d = Vector2.Dot(n, e) >= 0 ? n : -n; m = 0; } else d /= m; d *= (2 - m) / 2; float k = (1 - s) * (1 - s) + s * s, l = (1 - z) * (1 - z) + z * z; a[i] += d * ((1 - s) / k); b[i] += d * (s / k); a[j] -= d * ((1 - z) / l); b[j] -= d * (z / l); dada[i] = dada[j] = Mathf.Max(.95f, Mathf.Max(dada[i], dada[j]));
            }
            // 두 토막에서 제일 가까운 데. d는 뒤엣것에서 앞엣것 쪽
            static void Gakkai(Vector2 p, Vector2 q, Vector2 u, Vector2 w, out float s, out float z, out Vector2 d)
            {
                Vector2 x = q - p, y = w - u, r = p - u; float A = Vector2.Dot(x, x), D = Vector2.Dot(y, y), F = Vector2.Dot(y, r), c = Vector2.Dot(x, r), B = Vector2.Dot(x, y), n = A * D - B * B; s = n > 1e-4f * A * D ? Mathf.Clamp01((B * F - c * D) / n) : .5f; z = (B * s + F) / D; if (z < 0) { z = 0; s = Mathf.Clamp01(-c / A); } else if (z > 1) { z = 1; s = Mathf.Clamp01((B - c) / A); } d = p + x * s - (u + y * z);
            }

            // ── 시험 손 ── 가라앉는 고리를 막대 위로 기울여 보내고, 다 내려오면 다시 누름
            float st, nT = .4f, nD, mok, sil; public float Mok => mok; public bool Meori(float skill, float dt)
            {
                st += dt; if (nT > 0) { nT -= dt; if (nT <= 0) { nD = Mathf.Lerp(R(.05f, .45f), R(.13f, .27f), skill); st = 0; sil = R(-1, 1) * (1 - skill) * 26; } }
                int tt = -1; float bestT = 9; bool tteo = false; mok = 0; for (int i = 0; i < N; i++) { if (geon[i] >= 0) continue; var m = Mid(i); if (Vel(i).magnitude < 9 || m.y < -24) continue; if (m.y > -14) tteo = true; for (int p = 0; p < 3; p++) { float up = m.y - Ty[p]; if (up < 1) continue; float ex = Px[p] - m.x, z = up / 38; float jal = Mathf.Abs(ex) / 22 + z * .5f; if (jal < bestT) { bestT = jal; tt = i; mok = Mathf.Clamp(ex / Mathf.Max(.12f, z) * 1.15f, -38, 38); } } }
                if (nD > 0) { nD -= dt; if (nD <= 0) st = 0; mok = Mathf.Lerp(mok, 8, .5f); return true; } mok += sil; if (tt < 0) { float x = 0; int k = 0; for (int i = 0; i < N; i++) if (geon[i] < 0) { x += Mid(i).x; k++; } mok = k > 0 ? Mathf.Clamp((14 - x / k) * 1.8f, -6, 34) : 0; }
                if (nT <= 0 && (!tteo && st > .55f || st > 2.6f)) nT = R(.02f, .25f + .5f * (1 - skill)); return false;
            }
        }
        // </물속>
    }
}
