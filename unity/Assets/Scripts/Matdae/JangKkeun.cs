using System.Collections.Generic;
using UnityEngine;

// 끈끈이 손. 검지에 고리를 끼고 휙 하면 그쪽에서 붙을 만한 데(애들 뒤통수, 종이, 벽, 천장, 바닥)로 쭉 늘어나 착 붙음. 당기면 손목부터 떨어지다 쩍 하고 돌아옴
// 살살 떼면 손바닥으로 얌전히 돌아오고, 확 잡아채면 내 얼굴에 붙음. 종이나 잎은 딸려 옴. 붙었던 애는 피하기도 하고, 덕배는 제 머리에 붙은 걸 잡아 늘였다가 놓아 버림
public partial class Jangnan
{
    public class NolKkeun : Nol
    {
        // 손에 매달림, 날아감, 붙음, 돌아옴, 내 손바닥에 붙음, 덕배가 잡음
        enum K { Son, Nal, But, Dora, Bat, Jap } K k; float t;
        public override string Dan => k switch { K.Son => "끈끈이손", K.Nal => "끈끈이날아감", K.But => mu == Mu.Na ? "끈끈이얼굴" : "끈끈이붙음", K.Dora => "끈끈이돌아옴", K.Bat => "끈끈이받음", _ => "끈끈이잡힘" };
        public override bool Swim => k == K.Son && t > .2f || k == K.But && t > 3 && ten < .1f;
        enum Mu { Ttang, Byeok, Cheon, Mul, Chin, Na }      // 붙은 데. 바닥, 벽, 천장, 가벼운 것, 애, 내 얼굴
        const float L0 = .085f, Gil = .036f; const int N = 16, GX = 7, GZ = 8; static float Nun(float a, float b, float x) => Mathf.Clamp01((x - a) / (b - a));
        void K_(K n) { k = n; t = 0; }

        // ── 말랑한 손이랑 줄 ──
        Transform root, son, gori; Mesh g; Vector3[] ov, vv; Cord jul; MaterialPropertyBlock mb; Renderer rr; readonly Vector3[] r = new Vector3[N + 1], ro = new Vector3[N + 1]; Vector3 ring, p1, v1, p2, v2, up0; Vector3 wp; Quaternion wq = Quaternion.identity; float an_, me; Chul nul, hwi_; float nulTo; readonly float[] ht = new float[GX * GZ], ht0 = new float[GX * GZ]; AudioSource neul; float neulV;
        // 붙은 자리. an에 매달리고, 없으면 세상에 박힘
        Transform an; Vector3 al; Quaternion aq = Quaternion.identity; Mu mu; Ae nuga; float butT, base_, ten, tenV, peel, slide, L; int peelN; Mul_ deulgo; Vector3 want;
        Vector3 AP => an ? an.TransformPoint(al) : al; Quaternion AQ => an ? an.rotation * aq : aq;
        void Geolgi(Transform t, Vector3 p, Quaternion q) { an = t; al = t ? t.InverseTransformPoint(p) : p; aq = t ? Quaternion.Inverse(t.rotation) * q : q; }

        // ── 내 손 ── h는 손바닥이 있을 자리(몸 기준). 마우스가 간 만큼 바로 감
        Vector3 h = Swim_; static readonly Vector3 Swim_ = new Vector3(.175f, .855f, .255f), Eokkae = new Vector3(.112f, .87f, 0); float swit, ppeot, bat, batTo, face = 78, kam, seon = 9, tteugeop; Vector3 ppeotTo; Chul3 pung; readonly Hwi hwi = new Hwi(); int deonjim, ttem, eolgul, juum; Mu last_ = Mu.Ttang; Ae lastA; bool kai; Vector3 gan_;
        class Chin { public int n; public float t = 9, mil, neut; public bool dolm; } readonly Dictionary<Ae, Chin> chin = new Dictionary<Ae, Chin>(); Ae pihae; float japJ, japN; Ae jap; Vector3 ga; float ut;

        static readonly Dictionary<string, AudioClip[]> sori = new Dictionary<string, AudioClip[]>();
        void Sori(string n, Vector3 at, float v, float p = 1)
        {
            if (sori.Count == 0) { var l = new Dictionary<string, List<AudioClip>>(); foreach (var c in Resources.LoadAll<AudioClip>("sori/Kkeun")) { int i = c.name.LastIndexOf('_'); if (i < 1) continue; var q = c.name.Substring(0, i); if (!l.ContainsKey(q)) l[q] = new List<AudioClip>(); l[q].Add(c); } foreach (var q in l) sori[q.Key] = q.Value.ToArray(); if (sori.Count == 0) sori[""] = null; }
            if (sori.TryGetValue(n, out var a) && a != null) j.Snd(a[Random.Range(0, a.Length)], at, v, p * R(.96f, 1.04f)); else j.Snd(n, at, v, p);
        }

        public override void Sijak()
        {
            var m0 = St.Chu("kks0", out var m); root = j.Mul("끈끈이 손", null, null); g = Object.Instantiate(m0); g.MarkDynamic(); g.bounds = new Bounds(Vector3.zero, Vector3.one * .6f); ov = m0.vertices; vv = new Vector3[ov.Length]; son = j.Mul("손", g, m, root); rr = son.GetComponent<Renderer>(); mb = new MaterialPropertyBlock(); gori = j.Mul("kkg", root); jul = new Cord(root, St.Plain(new Color32(92, 206, 66, 255), .72f), N + 1);
            neul = new GameObject("늘어나는 소리").AddComponent<AudioSource>(); neul.transform.SetParent(root); neul.clip = Sfx.Clip("stretch"); neul.loop = true; neul.spatialBlend = 0; neul.volume = 0;
            ga = na.P; ring = na.L(.17f, .85f, .33f); p1 = ring + Vector3.down * L0; p2 = p1 + Vector3.down * Gil; for (int i = 0; i <= N; i++) r[i] = ro[i] = Vector3.Lerp(ring, p1, i / (float)N); up0 = -j.CamF; na.Jit("끈끈이 들기", Mom, .28f); j.Snd("rustle", na.P, .3f, 1.4f); Kkalgi();
            foreach (var e in ae) { if (e.na) continue; chin[e] = new Chin(); e.v = 1.8f; e.meot = .10f; e.gada = Jari(e); e.Eol(0); e.Seo("끈끈이 구경"); } K_(K.Son);
        }
        public override void Kkeut()
        {
            j.KamKkeut(); if (root) Destroy(root.gameObject); if (g) Destroy(g); if (gm) Destroy(gm); foreach (var q in mul) { if (q.o) Destroy(q.o.gameObject); if (q.g) Destroy(q.g); } mul.Clear(); foreach (var e in ae) { e.bora = null; e.gada = null; e.jit = ""; e.Pyo(null); e.Eol(0); }
        }

        // ── 몸 ── 던지면 윗몸이 따라 나가고, 줄이 팽팽하면 뒤로 버팀. 툭 떨어지면 휘청
        Chul ds, hw, hh; void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; bool naj = k == K.But && mu is Mu.Ttang or Mu.Mul; float dn = ppeot > 0 || k == K.Nal ? 1 : 0, tt = k == K.But && mu != Mu.Na || k == K.Jap ? tenV : 0, low = Mathf.Clamp01((.62f - h.y) / .3f);
            float dp = e.dp.To(4 + 9 * dn + 16 * low - (naj ? 4 : 15) * tt, 3.6f, .42f, dt), dy = e.dy.To(-13 * dn + 9 * tt, 3.4f, .45f, dt), ez = e.ez.To(.030f * dn - .055f * tt, 3.4f, .40f, dt), ey = e.ey.To(-.012f - .035f * tt - .02f * low - .01f * dn, 3.8f, .45f, dt), hd = hw.To(0, 3.6f, .38f, dt);
            float x = q.Sec, su = Mathf.Sin(x * 2.1f); q.Eong(.006f * Mathf.Sin(x * .9f), ey, ez); q.Deung(dp + .8f * su, dy, 0); q.Gogae(-dp * .35f + hd, 0, ds.To(k == K.Son ? 5 : 0, 2, .6f, dt));
            q.Bal(0, .045f + .012f * tt, 0, -.030f - .045f * tt, 0, 14, .3f + .3f * tt); q.Bal(1, .045f + .012f * tt, 0, .035f + .06f * tt, 0, 12, .3f + .4f * tt);
            // 오른손
            var a = h + pung.x; a.y += q.Bak * .006f; var z = (a - new Vector3(.185f, .66f, .02f)).normalized; var far = (a - Eokkae).normalized; z = Vector3.Slerp(z, far, Nun(.27f, .36f, (a - Eokkae).magnitude)); var na_ = Vector3.Slerp(new Vector3(-.40f, -1, z.y > .6f ? .5f : 0), new Vector3(.22f, 1, -.35f), S(bat)); e.Son(0, a, na_, z, bat > .3f ? 0 : Mathf.Lerp(.42f, .15f, k == K.Nal ? 1 : 0), .004f, new Vector3(.50f, -.82f, -.28f)); if (bat > .3f) q.Pyeo(0);
            // 왼손. 버틸 때는 뒤로 벌리고, 얼굴에 붙으면 놀라서 들림
            float nol = mu == Mu.Na && k == K.But ? S(q.Sec > 0 ? t / .12f : 0) * (1 - S((t - .9f) / .5f)) : 0; hh.To(nol, 4, .6f, dt); float n = Mathf.Clamp01(hh.x); var u_ = Vector3.Slerp(new Vector3(-.20f, -1, -.06f - .35f * tt), new Vector3(-.62f, -.72f, .10f), Mathf.Max(n, tt * .5f)); var f_ = Vector3.Slerp(new Vector3(-.10f, -.92f, .34f), new Vector3(-.30f, .70f, .62f), Mathf.Max(n, tt * .35f)); q.Pal(1, u_, f_);
        }

        // ── 마우스 ──
        void Sonmok()
        {
            var at = na.T.TransformPoint(h); float n = j.Nopi(at); var g2 = j.gan * n; gan_ = g2; Vector3 D = j.CamF; if (k is K.But or K.Jap && mu != Mu.Na) { D = wp - at; D.y = 0; D = D.sqrMagnitude > .01f ? D.normalized : j.CamF; } bool jab = k is K.But or K.Jap;
            // 붙어 있으면 마우스를 내리는 게 곧 당기기. 팽팽할수록 손이 덜 감
            var w = j.CamR * g2.x + (Vector3.up * (jab ? Mathf.Lerp(.45f, -.30f, (at.y - wp.y - .1f) / .4f) : .72f) + D * (jab ? 1 : .55f)) * g2.y; if (jab) w *= 1.35f * (1 - .50f * Mathf.Clamp01(ten)); h += na.T.InverseTransformDirection(w); swit = j.gan.sqrMagnitude > 1e-7f ? 0 : swit + dt;
            if (ppeot > 0) { ppeot -= dt; h = Vector3.Lerp(h, na.T.InverseTransformPoint(ppeotTo), Ex(34, dt)); }
            else if (k == K.Son && swit > .12f || k == K.Bat) h = Vector3.Lerp(h, Swim_, Ex(k == K.Bat ? 7 : 3.2f, dt)); else if (k == K.Dora && !kai) h = Vector3.Lerp(h, new Vector3(.17f, .87f, .29f), Ex(6, dt)); else if (k == K.But && mu == Mu.Na && swit > .3f) h = Vector3.Lerp(h, Swim_, Ex(2, dt));
            Mukgi(); pung.To(Vector3.zero, 5, .32f, dt); bat = Mathf.MoveTowards(bat, batTo, dt * 7);
        }
        // 손이 갈 수 있는 데. 팔 길이 안, 몸통 밖
        void Mukgi() { h.x = Mathf.Clamp(h.x, -.06f, .40f); h.y = Mathf.Clamp(h.y, .44f, 1.10f); if (h.y > .93f) h.x = Mathf.Max(h.x, .15f + (h.y - .93f) * .5f); h.z = Mathf.Max(h.z, h.x > .19f ? .02f : .15f); var d = h - Eokkae; float l = d.magnitude; if (l > .372f) h = Eokkae + d * (.372f / l); else if (l < .20f) h = Eokkae + d * (.20f / Mathf.Max(l, .01f)); h.z = Mathf.Max(h.z, h.x > .19f ? .02f : .13f); }

        // ── 어디로 갈지 ── 휙 한 쪽에서 붙을 만한 것을 알아서 고름. 방금 붙인 데는 조금 뒤로 미룸
        struct Got { public Mu mu; public Ae e; public Mul_ m; public Vector3 p, n; public float c; }
        const float Reach = 2.05f;
        // 휙 한 쪽을 세상 쪽으로. 똑바로 앞으로 가면 내 등에 다 가려서, 위로 휙은 비스듬히 오른쪽 앞, 왼쪽으로 휙이면 왼쪽 앞
        Vector3 Jjok(Vector2 jj) { float a = Mathf.Clamp(Mathf.Atan2(jj.x, Mathf.Max(jj.y, .01f)) * Mathf.Rad2Deg, -90, 90), y = a > -26 ? 58 + (a + 26) * .27f : -64 + (a + 26) * .34f; return Quaternion.AngleAxis(y, Vector3.up) * j.CamF; }
        void Deonjida(Vector2 jj, float him)
        {
            var A = Jjok(jj); var from = na.L(.10f, .90f, .12f); var b = new Got { c = 99 };
            float Gak(Vector3 p) { p -= from; p.y = 0; return Vector3.Angle(A, p) / 45; } void Dae(Got q) { if (q.c < b.c) b = q; }
            foreach (var e in ae) { if (e.na) continue; var hp = e.f.HeadBone.position + Vector3.up * .10f; float d = (hp - from).magnitude, a = Gak(hp); if (d > Reach || d < .45f || a > 1.15f || Mak(from, hp, out _)) continue; Dae(new Got { mu = Mu.Chin, e = e, p = hp, c = a - .30f + (lastA == e ? .55f : 0) + chin[e].n * .04f }); }
            foreach (var m in mul) { float d = (m.p - from).magnitude, a = Gak(m.p); if (m == deulgo || m.tteo || d > Reach || a > 1.1f || Mak(from, m.p + Vector3.up * .05f, out _)) continue; Dae(new Got { mu = Mu.Mul, m = m, p = m.p, n = Vector3.up, c = a - .12f + (last_ == Mu.Mul ? .5f : 0) }); }
            for (int i = 0; i < 7; i++) for (int o = -1; o < 3; o++) { float ya = (i % 2 * 2 - 1) * ((i + 1) / 2) * 13; var d = Quaternion.AngleAxis(ya, Vector3.up) * A; d = (d + Vector3.up * (o * .20f)).normalized; if (!Physics.Raycast(from, d, out var x, Reach, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) || x.distance < .40f || Mathf.Abs(x.normal.y) > .45f || x.collider.GetComponentInParent<FolkAnim>()) continue; Dae(new Got { mu = Mu.Byeok, p = x.point, n = x.normal, c = Mathf.Abs(ya) / 45 + .06f + Mathf.Abs(o - .6f) * .05f + (last_ == Mu.Byeok ? .30f : 0) }); }
            // 벽을 마주 보고 위로 휙 하면 앞에 있는 그 벽. 등에 안 가리게 조금 오른쪽
            if (jj.y > .75f) for (int i = 0; i < 3; i++) { var d = (Quaternion.AngleAxis(38 + i * 9, Vector3.up) * j.CamF + Vector3.up * (.05f + .07f * i)).normalized; if (Physics.Raycast(from, d, out var x, Reach, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && x.distance > .40f && Mathf.Abs(x.normal.y) < .45f && !x.collider.GetComponentInParent<FolkAnim>()) Dae(new Got { mu = Mu.Byeok, p = x.point, n = x.normal, c = .22f + i * .03f + (last_ == Mu.Byeok ? .30f : 0) }); }
            if (jj.y > .85f && him > .30f && Physics.Raycast(from, (Vector3.up * 2.4f + A).normalized, out var ch, 2.2f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && ch.normal.y < -.5f) Dae(new Got { mu = Mu.Cheon, p = ch.point, n = ch.normal, c = .12f + (last_ == Mu.Cheon ? .9f : 0) });
            { var p = na.P + A * R(.85f, 1.15f); if (Mak(from, p + Vector3.up * .06f, out var x)) p = x.point + x.normal * .06f; if (Physics.Raycast(new Vector3(p.x, from.y, p.z), Vector3.down, out var y, 3, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) Dae(new Got { mu = Mu.Ttang, p = y.point, n = y.normal, c = .95f }); else Dae(new Got { mu = Mu.Ttang, p = new Vector3(p.x, na.P.y, p.z), n = Vector3.up, c = 1 }); }
            Nallim(b, A);
        }
        static bool Mak(Vector3 a, Vector3 b, out RaycastHit x) => Physics.Linecast(a, b, out x, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !x.collider.GetComponentInParent<FolkAnim>();

        Vector3 from0; Quaternion q0; float sec; Got got; Vector3 bit;
        void Nallim(Got b, Vector3 A)
        {
            got = b; deonjim++; last_ = b.mu; lastA = b.e; pihae = null; Tteoreo(); var hd = na.T.TransformPoint(h); mu = b.mu; nuga = b.e;
            if (b.mu == Mu.Chin)
            {
                Vector3 p = b.p, n = -A, d = A; bool ok = false; float no = R(.035f, .075f), ga_ = R(.095f, .120f); for (int i = 0; i < 5 && !ok; i++) { var gy = b.p + Vector3.up * no - j.CamF * (ga_ - i * .018f); d = (gy - hd).normalized; ok = Pyomyeon(b.e, gy - d * .4f, d, .56f, out p, out n) && Vector3.Dot(n, d) < -.30f; }      // 입 말고 볼이나 뒤통수, 화면에서 보이는 쪽
                if (!ok) { p = b.p - d * .13f; n = -d; } var c = chin[b.e];
                // 한 번 당한 애가 이쪽을 보고 있으면 수그려서 피함
                bool bom = Vector3.Dot(b.e.T.forward, (na.P - b.e.P).normalized) > .2f; if (c.n > 0 && bom && c.t > 2 && R(0, 1) < (b.e.Beon == 1 ? .6f : b.e.Beon == 3 ? .1f : .3f)) { pihae = b.e; Geolgi(null, b.p + d * .30f + Vector3.up * .04f, Quaternion.LookRotation(d)); }
                else { var y = Vector3.ProjectOnPlane(Vector3.up + Vector3.Cross(n, Vector3.up) * R(-.5f, .5f), n).normalized; Geolgi(b.e.f.HeadBone, p, Quaternion.LookRotation(y, n)); Gubi(b.e); }
            }
            else
            {
                var n = b.n; var y = Vector3.ProjectOnPlane(b.mu is Mu.Ttang or Mu.Mul ? A + Vector3.Cross(A, Vector3.up) * R(-.3f, .3f) : Vector3.up + Vector3.Cross(n, Vector3.up) * R(-.45f, .45f) + A * .1f, n).normalized; Geolgi(null, b.p + n * (b.m != null ? .003f : .0005f), Quaternion.LookRotation(y, n)); Gubi(null, b.m != null);
            }
            var to = pihae != null ? al : AP; var dir = (to - na.L(.112f, .87f, 0)).normalized; ppeot = .11f; ppeotTo = na.L(.112f, .87f, 0) + dir * .365f; from0 = wp; q0 = wq; sec = .085f + .085f * (to - hd).magnitude; bit = Vector3.Cross(dir, Vector3.up) * R(-.10f, .10f) + Vector3.up * R(.03f, .09f); batTo = 0; K_(K.Nal); Sori("hwik", hd, .6f, 1.05f); na.b.bo = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; face = Mathf.DeltaAngle(j.Lens.transform.eulerAngles.y, na.b.bo.Value); kam = 1; seon = 0; na.Eol(6);
        }

        // ── 닿은 데 모양 ── 사람 몸은 그 순간 겉가죽을 떠서 세모마다 재고, 벽이랑 바닥은 물리로 잼. 끈끈이가 거기 맞춰 휨
        // 머리는 뼈에 딱 붙어 있어서 애마다 한 번만 뜨고, 머리 기준 자리로 적어 둠
        Mesh gm; readonly Dictionary<Ae, List<Vector3>> meori = new Dictionary<Ae, List<Vector3>>(); readonly List<(Vector3 a, Vector3 b, Vector3 c)> gakka = new List<(Vector3, Vector3, Vector3)>(); static readonly List<Vector3> tv = new List<Vector3>(); static readonly List<int> ti = new List<int>();
        List<Vector3> Tteugi(Ae e)
        {
            if (meori.TryGetValue(e, out var l)) return l; l = new List<Vector3>(); if (!gm) gm = new Mesh(); var hb = e.f.HeadBone; var w0 = Matrix4x4.TRS(hb.position, hb.rotation, Vector3.one).inverse; var mid = w0.MultiplyPoint3x4(hb.position + hb.rotation * Quaternion.Inverse(hb.rotation) * (Vector3.up * .13f));
            foreach (var s in e.f.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (!s.enabled || !s.sharedMesh) continue; s.BakeMesh(gm, true); gm.GetVertices(tv); var w = w0 * s.transform.localToWorldMatrix; for (int i = 0; i < tv.Count; i++) tv[i] = w.MultiplyPoint3x4(tv[i]);
                for (int i = 0; i < gm.subMeshCount; i++) { gm.GetTriangles(ti, i); for (int o = 0; o < ti.Count; o += 3) { var x = tv[ti[o]]; if ((x - mid).sqrMagnitude > .0676f) continue; l.Add(x); l.Add(tv[ti[o + 1]]); l.Add(tv[ti[o + 2]]); } }
            }
            meori[e] = l; return l;
        }
        static bool Semo(Vector3 o, Vector3 d, Vector3 a, Vector3 b, Vector3 c, out float s)
        {
            s = 0; var e1 = b - a; var e2 = c - a; var p = Vector3.Cross(d, e2); float k = Vector3.Dot(e1, p); if (k < 1e-10f) return false; var q = o - a; float u = Vector3.Dot(q, p); if (u < 0 || u > k) return false; var r = Vector3.Cross(q, e1); float v = Vector3.Dot(d, r); if (v < 0 || u + v > k) return false; s = Vector3.Dot(e2, r) / k; return s > 0;
        }
        bool Pyomyeon(Ae e, Vector3 o, Vector3 d, float max, out Vector3 p, out Vector3 n)
        {
            p = n = Vector3.zero; var l = Tteugi(e); var hq = e.f.HeadBone.rotation; var hp = e.f.HeadBone.position; var iq = Quaternion.Inverse(hq); o = iq * (o - hp); d = iq * d; gakka.Clear();
            float b = max; int hit = -1; for (int i = 0; i < l.Count; i += 3) if (Semo(o, d, l[i], l[i + 1], l[i + 2], out float s) && s < b) { b = s; hit = i; } if (hit < 0) return false; p = o + d * b;
            for (int i = 0; i < l.Count; i += 3) { var x = l[i]; if ((x - p).sqrMagnitude > .0064f) continue; var y = l[i + 1]; var z = l[i + 2]; gakka.Add((hp + hq * x, hp + hq * y, hp + hq * z)); var m = (x + y + z) / 3 - p; if (m.sqrMagnitude < .0009f) { var c = Vector3.Cross(y - x, z - x); if (Vector3.Dot(c, d) < 0) n += c; } } n = hq * (n.sqrMagnitude > 0 ? n.normalized : -d); p = hp + hq * p; return true;
        }
        // 손바닥 밑을 바둑판으로 재서 높낮이를 적어 둠
        void Gubi(Ae e, bool pyeong = false, bool ieo = false)
        {
            var o = AP; var q = AQ; var n = q * Vector3.up; for (int i = 0; i < GX; i++) for (int l = 0; l < GZ; l++)
            {
                var p = o + q * new Vector3(Mathf.Lerp(-.018f, .023f, i / (GX - 1f)), 0, Mathf.Lerp(-.004f, .046f, l / (GZ - 1f)) - .021f); float v = -.014f;
                if (pyeong) v = 0; else if (e != null) { float s0 = 9; foreach (var x in gakka) if (Semo(p + n * .04f, -n, x.a, x.b, x.c, out float s) && s < s0) s0 = s; if (s0 < .07f) v = Mathf.Clamp(.04f - s0, -.020f, .022f); } else if (Physics.Raycast(p + n * .035f, -n, out var x, .06f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) v = Mathf.Clamp(.035f - x.distance, -.018f, .02f);
                ht0[i + l * GX] = v;
            }
            for (int i = 0; i < GX; i++) for (int l = 0; l < GZ; l++) { float s = ht0[i + l * GX] * 2, w = 2; void A(int a, int b) { if (a < 0 || b < 0 || a >= GX || b >= GZ) return; s += ht0[a + b * GX]; w++; } A(i - 1, l); A(i + 1, l); A(i, l - 1); A(i, l + 1); ht[i + l * GX] = ieo ? Mathf.Lerp(ht[i + l * GX], s / w, .3f) : s / w; }
        }
        float Nop(float x, float z) { float a = Mathf.Clamp((x + .018f) / .041f * (GX - 1), 0, GX - 1.001f), b = Mathf.Clamp((z + .004f) / .050f * (GZ - 1), 0, GZ - 1.001f); int i = (int)a, l = (int)b; a -= i; b -= l; i += l * GX; return Mathf.Lerp(Mathf.Lerp(ht[i], ht[i + 1], a), Mathf.Lerp(ht[i + GX], ht[i + GX + 1], a), b); }

        // ── 착 ──
        void Chak_()
        {
            var p = AP; ppeot = 0; butT = 0; peel = 0; peelN = 0; slide = 0; ten = tenV = 0; nul.v += 26; base_ = (p - ring).magnitude; K_(K.But); var n = AQ * Vector3.up; for (int i = 1; i < N; i++) ro[i] += (n + Random.insideUnitSphere * .6f) * .004f;
            Sori("chak", p, .95f, mu == Mu.Ttang ? .95f : 1.02f); if (mu is Mu.Ttang) { me = Mathf.Min(1, me + .10f); Ch.Spray(p, Vector3.up * .15f, .25f, 5, .03f, .45f, new Color(.80f, .70f, .52f, .35f), false); }
            j.Thud(.030f, mu is Mu.Chin or Mu.Na ? .010f : .006f);
            if (mu == Mu.Mul) { deulgo = got.m; deulgo.tteo = false; juum++; var q = AQ; deulgo.lq = Quaternion.Inverse(q) * deulgo.q; deulgo.lp = Quaternion.Inverse(q) * (deulgo.p - p) + Vector3.forward * .021f; }
            if (mu == Mu.Chin) Matda(nuga); else if (mu == Mu.Na) { eolgul++; hw.v -= 190; na.Eol(1); na.Pyo(null); na.b.Kkuk(-.9f); foreach (var e in ae) if (!e.na && e != jap) Utda(e, R(0, .25f)); j.Hae(j.Malae(), 1, "끈끈이얼굴"); face = 128; } else na.Eol(0); j.last = $"끈끈이 {deonjim}번 던짐, {ttem}번 뗌, 얼굴에 {eolgul}번, 주움 {juum}번";
        }
        // 물건 떨어뜨리기
        void Tteoreo() { if (deulgo == null) return; deulgo.tteo = true; deulgo.v = v1 * .15f + na.D(0, .3f, .25f); deulgo.sp = R(-1f, 1f); deulgo = null; }

        // ── 떼기 ──
        void Butge()
        {
            butT += dt; L = (Vector3.Lerp(wp, son.TransformPoint(Mokjari), .0f) - ring).magnitude; base_ = Mathf.Min(base_, L); float o = ten; ten = Mathf.Clamp01((L - base_) / (mu == Mu.Na ? .13f : mu is Mu.Ttang or Mu.Mul ? .15f : .19f)); tenV = Mathf.Lerp(tenV, ten, Ex(16, dt)); float v = Mathf.Max(0, ten - o) / dt;
            neulV = Mathf.Lerp(neulV, Mathf.Clamp01(v * .22f) * (.25f + .5f * ten), Ex(18, dt)); float auto = mu switch { Mu.Cheon => 2.3f, Mu.Na => 1.7f, Mu.Chin => 3.4f, Mu.Byeok => 6.5f, _ => 8 };
            // 쥐어짜듯 버티다가 손목부터 차례로. 확 당기면 빨리 떨어지고 살살 당기면 천천히
            float p0 = peel; if (ten > .22f) peel += ((ten - .22f) * 3.1f + Mathf.Max(0, ten - .95f) * 22) * dt * (mu is Mu.Mul ? .85f : 1) * Mathf.Clamp01(butT / .12f); else peel = Mathf.Max(0, peel - dt * .35f); if (butT > auto) peel += dt * (mu == Mu.Na ? .9f : .7f); int n = (int)(peel * 5); if (n > peelN) { peelN = n; Sori("jjuk", wp, .30f + .08f * n, 1.15f - .05f * n); }
            // 흘러내림. 벽은 슬슬, 얼굴은 코 밑으로
            if (mu is Mu.Byeok or Mu.Na or Mu.Chin && nuga != null && nuga.Beon == 3 && butT > 1) { float sp = mu == Mu.Byeok ? .012f + .020f * Mathf.Min(3, butT) * Mathf.Clamp01(butT - .7f) : .024f * Mathf.Clamp01((butT - .35f) * 2); Mikkeul(sp * dt * (1 - .6f * ten)); if (k != K.But) return; }
            if (mu == Mu.Na && ten > .3f) hwi_.v += 0; if (peel >= 1) Tte();
        }
        float gubiT; void Mikkeul(float d)
        {
            slide += d; var q = AQ; var n = q * Vector3.up; var dn = Vector3.ProjectOnPlane(Vector3.down, n).normalized; var p = AP + dn * d; Geolgi(an, p, q); if ((gubiT -= dt) > 0) return; gubiT = .08f;
            if (mu == Mu.Byeok) { if (!Physics.Raycast(p + n * .05f, -n, out var x, .09f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) { Tte(true); return; } Geolgi(null, x.point + n * .0005f, q); Gubi(null, false, true); if (slide > .5f || p.y < na.P.y + .10f) Tte(true); }
            else if (Pyomyeon(mu == Mu.Na ? na : nuga, p + n * .06f, -n, .12f, out var y, out var m)) { var m2 = Vector3.Slerp(n, m, .35f); Geolgi(an, y, Quaternion.LookRotation(Vector3.ProjectOnPlane(q * Vector3.forward, m2), m2)); Gubi(na, false, true); }
        }
        // 쩍. him이 세면 내 얼굴로
        void Tte(bool jeojeollo = false)
        {
            float him = tenV; ttem++; na.haem_(this); Sori("jjeok", wp, .55f + .45f * him, 1.08f - .10f * him); nul.v -= 14; j.Thud(jeojeollo ? 0 : .035f + .03f * him, .005f + .012f * him); if (mu != Mu.Na) { na.dp.v += 60 * him; na.ez.v -= .5f * him; pung.v += new Vector3(.02f, .25f, -.9f) * him; }
            bool eol = false; if (mu == Mu.Chin && nuga != null) Apa(nuga); var was = mu; if (was != Mu.Na) { if (was == Mu.Cheon) eol = true; else if (!jeojeollo) { hwak = him > .90f && peelT < .42f; eol = hwak && R(0, 1) < .75f && ttem - eolAt > 1 || him > .6f && ttem - eolAt > 4; } }
            Dora_(eol); na.Eol(eol ? 3 : 0); if (was == Mu.Na) { na.Pyo(eolgul % 2 == 0 ? "heh" : "aya", 1.0f); }
        }
        float peelT; bool hwak; int eolAt = -1;
        void Dora_(bool eol) { kai = eol; if (eol) eolAt = ttem; from0 = wp; q0 = wq; an = null; sec = .13f + .06f * (wp - ring).magnitude; if (!eol) batTo = 1; bit = new Vector3(R(-.05f, .05f), R(-.04f, .10f), 0) + j.CamR * R(-.06f, .06f); eolp = new Vector3(R(-.028f, .028f), R(.085f, .150f), 0); K_(K.Dora); swing = R(-1f, 1f); }
        Vector3 eolp; float swing;

        // ── 한 장 ──
        public override void Haru()
        {
            t += dt; Mueot(); Sonmok(); j.Geotda(k is K.But or K.Nal ? 1.1f : 1.65f); bool seo = na.b.gal == Vector3.zero; seon = seo ? seon + dt : 0; if (seo) { if (k == K.Son && t > .7f && (face < 38 || face > 112)) face = 78; na.b.bo = j.Lens.transform.eulerAngles.y + face; } peelT = ten > .1f ? peelT + dt : 0; if (k is not (K.But or K.Jap)) { neulV = Mathf.Lerp(neulV, 0, Ex(20, dt)); tenV = Mathf.Lerp(tenV, 0, Ex(9, dt)); ten = 0; }
            if (k == K.Son)
            {
                batTo = 0; if (t < .16f) hwi.Clear(); else if (hwi.Step(j.gan, dt, Vector2.up, 118, 1.35f)) { Deonjida(hwi.jjok, hwi.him); } if (me > 0 && t > 1) me = Mathf.Max(0, me - dt * .02f);
            }
            else hwi.Clear(); if (k == K.But) Butge(); if (k == K.Bat && t > .34f) { batTo = 0; K_(K.Son); p1 = wp; p2 = wp + wq * Vector3.forward * Gil; v1 = v2 = na.D(.30f, .25f, .20f); } if (k == K.Jap) Japhim();
            neul.volume = neulV * .55f; neul.pitch = .85f + .55f * tenV; if (neulV > .01f && !neul.isPlaying) neul.Play(); else if (neulV < .004f && neul.isPlaying) neul.Stop();
            na.bora = k == K.But && mu == Mu.Na ? na.m.Head + na.T.forward * 1.2f + Vector3.up * .02f : k == K.Son ? wp + Vector3.up * .02f : wp; Aedeul(); Kam();
        }

        // ── 카메라 ── 가까이서. 붙으면 붙은 데까지 한 화면에. 걸으면 평소대로
        float km; void Kam()
        {
            if (seon < (km > 0 || kam > 0 ? .25f : .45f) && na.b.gal != Vector3.zero) { j.KamKkeut(); return; } if (na.b.gal != Vector3.zero) { j.KamKkeut(); return; } if (seon < .3f && k == K.Son) return;
            bool meol = k is K.Nal or K.But or K.Jap && mu != Mu.Na; kam = Mathf.MoveTowards(kam, meol ? 1 : 0, dt * (meol ? 5 : .9f)); km = Mathf.Lerp(km, S(kam), Ex(meol ? 7 : 3, dt)); if (meol) want = Vector3.Lerp(want == Vector3.zero || t < .05f && k == K.Nal ? pihae != null ? al : AP : want, k == K.Jap ? jap.m.Head : pihae != null ? al : AP, k == K.Nal ? 1 : Ex(4, dt));
            var F = j.CamF; var Rr = j.CamR; var c = na.P + Vector3.up * .90f + na.T.forward * .10f; var d = want - c; float dx = Vector3.Dot(d, Rr), dz = Vector3.Dot(d, F); var mid = c + (Rr * (dx * .48f) + Vector3.up * (d.y * .42f) + F * (Mathf.Min(0, dz) * .5f)) * km; float D = 1.50f + km * (.10f + Mathf.Abs(dx) * .36f + Mathf.Abs(d.y) * .40f); var p = mid - F * D + Vector3.up * (.05f + .10f * km); { var q = j.Teulan(p); p = new Vector3(q.x, p.y, q.z); } j.Kamera(p, mid, 37, 1.5f);
        }

        // ── 그리기 ──
        static readonly Vector3 Mok = new Vector3(0, .0022f, -.0015f); Vector3 Mokjari; Vector3 dang; float hwim;
        public override void Late()
        {
            Gori(); if (T > .1f) foreach (var e in ae) if (!meori.ContainsKey(e)) { Tteugi(e); break; } float d2 = Mathf.Min(dt, .05f); nul.To(0, 9, .30f, d2);
            switch (k)
            {
                case K.Son: Daerong(d2); break;
                case K.Nal: Nara(); break;
                case K.But: case K.Jap: { wq = AQ; if (k == K.Jap && japS > 0) { jap.b.Sonba(japI, out var c, out var z, out var n); wq = Quaternion.LookRotation((z + n * .1f).normalized, n); wp = c + n * .004f - wq * Vector3.forward * .010f; } else wp = AP - wq * Vector3.forward * .021f; break; }
                case K.Dora: Doraogi(); break;
                case K.Bat: { na.b.Sonba(0, out var c, out var z, out var n); var x = Vector3.Cross(n, z); var f = (z * .75f - x * .6f).normalized; wq = Quaternion.Slerp(wq, Quaternion.LookRotation(f, n), Ex(30, d2)); wp = Vector3.Lerp(wp, c + n * .010f - f * .018f, Mathf.Clamp01(t * 16)); p1 = wp; break; }
            }
            if (k == K.Nal || k == K.Dora) wp = Dollim(wp, .205f, k == K.Dora && kai ? 1 - S((t / sec - .65f) / .3f) : 1);
            Bitgi(d2); Julgi(d2); if (deulgo != null && !(k == K.But && mu == Mu.Mul && peel < .05f)) { deulgo.p = wp + wq * (deulgo.lp - Vector3.up * .001f); deulgo.q = wq * deulgo.lq; deulgo.o.SetPositionAndRotation(deulgo.p, deulgo.q); }
        }
        // 날아가거나 돌아오는 길에 내 머리가 있으면 비켜서 감
        Vector3 Dollim(Vector3 x, float cap, float w = 1) { if (cap <= 0 || w <= 0) return x; var c = na.f.HeadBone.position + Vector3.up * .13f; var d = x - c; float m = d.magnitude; if (m >= cap) return x; return Vector3.Lerp(x, c + (d + na.T.forward * .03f + Vector3.down * .02f).normalized * cap, w); }
        // 고리. 검지 첫 마디에 끼움. 줄이 나가는 쪽으로 돌아감
        Transform ia, ib; Vector3 gd = Vector3.down; void Gori()
        {
            if (!ia) foreach (var x in na.f.GetComponentsInChildren<Transform>(true)) { if (x.name == "IdxAL") ia = x; if (x.name == "IdxBL") ib = x; } if (!ia || !ib) { na.b.Sonba(0, out ring, out _, out _); return; }
            var ax = (ib.position - ia.position).normalized; var c = Vector3.Lerp(ia.position, ib.position, .55f); var to = (k == K.Son ? p1 : wp) - c; to = Vector3.ProjectOnPlane(to, ax); if (to.sqrMagnitude > 1e-6f) gd = Vector3.Slerp(gd, to.normalized, Ex(22, Mathf.Max(dt, .001f))); gd = Vector3.ProjectOnPlane(gd, ax).normalized; ring = c + gd * .0158f; gori.SetPositionAndRotation(ring - ax * .0015f, Quaternion.LookRotation(gd, ax));
        }
        // 손끝에 매달려 대롱대롱. 줄은 짧은 용수철, 손은 손목이랑 손끝 두 점
        void Daerong(float d)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(d * 480), 1, 40); float s = d / n; for (int i = 0; i < n; i++)
            {
                var a = Vector3.down * 9.8f; var q = p1 - ring; float l = q.magnitude; if (l > .7f) { p1 = ring + q * (.7f / l); l = .7f; } if (l > 1e-5f) q /= l; else q = Vector3.down; float e = l - L0; v1 += (a - q * (Mathf.Max(0, e) * 1500 + (e > 0 ? Vector3.Dot(v1, q) * 9 : 0))) * s; v2 += a * s; var go = p1 + q * Gil - p2; v2 += go * 700 * s; v1 -= go * 130 * s; float dr = Mathf.Exp(-3.4f * s), d2 = Mathf.Exp(-6.5f * s); v1 *= dr; v2 *= d2; var o1 = p1; var o2 = p2; p1 += v1 * s; p2 += v2 * s; var x = p2 - p1; float m = x.magnitude; if (m > 1e-5f) { x *= (m - Gil) / m; p1 += x * .55f; p2 -= x * .45f; } v1 = (p1 - o1) / s; v2 = (p2 - o2) / s; v1 = Vector3.ClampMagnitude(v1, 14); v2 = Vector3.ClampMagnitude(v2, 14);
            }
            float fl = na.P.y + .006f; if (p1.y < fl) p1.y = fl; if (p2.y < fl) p2.y = fl; var f = (p2 - p1).normalized; float w = 24 * Mathf.Sin(T * 1.25f) + Vector3.Dot(v2, j.CamR) * 22; up0 = Quaternion.AngleAxis(w, Vector3.up) * -j.CamF; var u = Vector3.ProjectOnPlane(up0, f); if (u.sqrMagnitude < .01f) u = Vector3.ProjectOnPlane(wq * Vector3.up, f); wq = Quaternion.Slerp(wq, Quaternion.LookRotation(f, u), Ex(26, d)); wp = p1; hwim = Mathf.Lerp(hwim, Mathf.Clamp(Vector3.Dot(v2 - v1, wq * Vector3.up) * -2.5f, -1, 1), Ex(14, d));
        }
        void Nara()
        {
            const float mo = .045f; if (t < mo) { Daerong(Mathf.Min(dt, .05f)); from0 = wp; q0 = wq; return; } float u = Mathf.Clamp01((t - mo) / sec); var to = pihae != null ? al : AP; var q = pihae != null ? Quaternion.LookRotation((to - from0).normalized, Vector3.up) : AQ; var n = q * Vector3.up; var end = pihae != null ? to : to - q * Vector3.forward * .021f; float e = 1 - Mathf.Pow(1 - u, 1.25f); var dir = (end - from0).normalized; wp = Vector3.Lerp(from0, end, e) + bit * (4 * u * (1 - u)) + (pihae != null ? Vector3.zero : n * (.05f * S(u * 1.4f) * (1 - S((u - .72f) / .28f)))); var fq = Quaternion.LookRotation(dir, Vector3.Cross(dir, Quaternion.AngleAxis(200 * u, dir) * j.CamR)); wq = u < .55f ? Quaternion.Slerp(q0, fq, S(u / .3f)) : Quaternion.Slerp(fq, q, S((u - .55f) / .40f)); hwim = .6f * Mathf.Sin(u * 14);
            if (u < 1) return; if (pihae == null) { Chak_(); return; } nul.v -= 10; mu = Mu.Ttang; j.Hae(pihae, 1, "끈끈이피함"); j.Snd("whoosh", wp, .25f, 1.5f); ttem++; Dora_(R(0, 1) < .55f); an = null;
        }
        void Doraogi()
        {
            float u = Mathf.Clamp01(t / sec), e = Mathf.Pow(u, 1.55f); Vector3 end; Quaternion q; if (kai) { end = na.b.Spot(Jase.Head, new Vector3(eolp.x, eolp.y, .165f)); var hd = na.b.Turn(Jase.Head); q = Quaternion.LookRotation(hd * new Vector3(swing * .7f, 1, 0), hd * Vector3.forward); end -= q * Vector3.forward * .021f; } else { na.b.Sonba(0, out var c, out var z, out var n); q = Quaternion.LookRotation((z * .75f - Vector3.Cross(n, z) * .6f).normalized, n); end = c + n * .012f - q * Vector3.forward * .018f; }
            wp = Vector3.Lerp(from0, end, e) + bit * (4 * e * (1 - e)); var tu = Quaternion.AngleAxis(420 * swing * e, (end - from0).normalized); wq = u < .7f ? Quaternion.Slerp(q0, tu * Quaternion.LookRotation((from0 - end).normalized, q0 * Vector3.up), S(u / .25f)) : Quaternion.Slerp(wq, q, S((u - .7f) / .3f)); hwim = -.5f * Mathf.Cos(u * 11); if (u < 1) return;
            if (kai) { mu = Mu.Na; nuga = na; var hd = na.b.Turn(Jase.Head); var o = na.b.Spot(Jase.Head, new Vector3(eolp.x, eolp.y, .36f)); var d = hd * new Vector3(0, -.05f, -1).normalized; if (!Pyomyeon(na, o, d, .4f, out var p, out var n)) { p = o + d * .22f; n = -d; } Geolgi(na.f.HeadBone, p, Quaternion.LookRotation(Vector3.ProjectOnPlane(hd * new Vector3(swing * .6f, 1, 0), n).normalized, n)); Gubi(na); if (deulgo != null) for (int i = 0; i < ht.Length; i++) ht[i] = ht[i] * .6f + .003f; Chak_(); wq = AQ; wp = AP - wq * Vector3.forward * .021f; return; }
            K_(K.Bat); nul.v += 20; Sori("chak", wp, .42f, 1.25f); pung.v += new Vector3(0, -.35f, -.55f); na.b.Kkuk(-.25f); if (deulgo != null) { na.Pyo("heh", .9f); j.Snd("rustle", wp, .3f, 1.4f); j.Hae(j.Malae(), 0, "끈끈이주움"); } else if (R(0, 1) < .4f) na.Eol(2);
        }
        // 말랑한 손 모양. 눌려서 납작하게 퍼지고, 닿은 데 높낮이를 따라 눕고, 당기면 손목부터 들려서 늘어남
        void Bitgi(float d)
        {
            float bu = k is K.But || k == K.Jap && japS <= 0 ? 1 : 0; an_ = Mathf.MoveTowards(an_, bu, d * 14); float q = Mathf.Clamp(nul.x, -.6f, .9f) + .20f * an_, te = Mathf.Clamp01(tenV), f = Mathf.Clamp01(peel * 1.05f) * bu; if (k == K.Jap && japS > 0) f = 0; var pull = Quaternion.Inverse(wq) * (ring - wp).normalized; pull.y = Mathf.Max(pull.y, .12f); float len = (.010f + .060f * te) * Mathf.Clamp01(f * 3); if (bu > 0 && peel < .02f) f = te * .12f; dang = pull * len; float hx = 1 + .20f * q, hy = 1 - .50f * q, hz_ = 1 + .16f * q + (k is K.Nal or K.Dora ? .22f : 0);
            for (int i = 0; i < ov.Length; i++) vv[i] = Hwi_(ov[i], f, te, hx, hy, hz_); g.vertices = vv; son.SetPositionAndRotation(wp, wq); Mokjari = Hwi_(Mok, f, te, hx, hy, hz_); mb.SetColor("_BaseColor", Color.Lerp(Color.white, new Color(.70f, .66f, .56f), me * .8f)); rr.SetPropertyBlock(mb);
        }
        Vector3 Hwi_(Vector3 o, float f, float te, float hx, float hy, float hz_)
        {
            float s = Mathf.Clamp01((o.z + .0027f) / .0469f), z = .021f + (o.z - .021f) * hz_, x = o.x * hx, y = o.y * hy; if (an_ > .01f) y += Nop(x, z) * an_; if (an_ < .99f) y += hwim * s * s * .016f * (1 - an_); if (f <= .001f) return new Vector3(x, y, z);
            float fr = f * 1.12f - .10f * Mathf.Sin(o.x * 300 + 1) * s, l = Mathf.Clamp01((fr - s) / Mathf.Max(fr, .05f)); l = l * l * (1.6f - .6f * l); x *= 1 - .45f * l * te; y = Mathf.Lerp(y, y * (1 - .35f * te), l); return new Vector3(x, y, z) + dang * l;
        }
        // 줄. 점을 이어서 출렁이게. 늘어난 만큼 가늘어짐
        void Julgi(float d)
        {
            var end = wp + wq * Mokjari; int n = Mathf.Clamp(Mathf.CeilToInt(d * 240), 1, 12); float s = d / n, D = (end - ring).magnitude, seg = Mathf.Max(L0 * .97f, D * (1 + .035f * (1 - tenV) * (k == K.But ? 1 : .3f))) / N, dr = Mathf.Exp(-(k == K.But ? 5 : 11) * s); if (n > 0 && d > 0) for (int c = 0; c < n; c++)
            {
                for (int i = 1; i < N; i++) { var o = r[i]; var v = (r[i] - ro[i]) * dr; if (v.sqrMagnitude > .01f) v = v.normalized * .1f; r[i] += v + Vector3.down * (9.8f * s * s); ro[i] = o; } r[0] = ring; r[N] = end; for (int q = 0; q < 10; q++) { for (int i = 0; i < N; i++) { var x = r[i + 1] - r[i]; float l = x.magnitude; if (l < 1e-6f) continue; x *= (l - seg) / l; if (i == 0) r[1] -= x; else if (i == N - 1) r[i] += x; else { r[i] += x * .5f; r[i + 1] -= x * .5f; } } }
                for (int i = 1; i < N; i++) { var x = ((r[i - 1] + r[i + 1]) * .5f - r[i]) * .35f; r[i] += x; ro[i] += x * .8f; }      // 굵기가 있어서 실처럼 꺾이지 않음
            }
            float mr = mu == Mu.Na || kai && k == K.Dora ? .125f : .175f; for (int i = 1; i < N; i++) r[i] = Dollim(r[i], mr);
            r[0] = ring; r[N] = end; float th = .00125f / Mathf.Sqrt(Mathf.Clamp(D / L0, .8f, 6)); float fat = Mathf.Lerp(1.25f, 2.3f, Nun(1.1f, 2.4f, Vector3.Distance(wp, j.Lens.transform.position))); jul.go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); jul.Draw(r, i => th * fat + (i > N - 3 ? .0005f * (i - N + 3) : i < 2 ? .0004f * (2 - i) : 0));
        }

        // ── 가벼운 것 ── 쪽지, 마른 잎, 껌 종이. 둘레에 널려 있음
        class Mul_ { public Transform o; public Mesh g; public Vector3 p, v, lp; public Quaternion q, lq; public bool tteo; public float sp, sh, tt; } readonly List<Mul_> mul = new List<Mul_>();
        void Kkalgi() { for (int i = 0; i < 5; i++) { var m = new Mul_(); int kd = i; m.o = Jongi(kd, out m.g); m.sh = i; mul.Add(m); Nota(m, na.P, i); } }
        void Nota(Mul_ m, Vector3 c, int i) { var d = Quaternion.AngleAxis(new[] { 62, -62, 84, 38, -84 }[i % 5] + R(-7, 7), Vector3.up) * j.CamF; float l = R(.70f, 1.05f); if (Physics.Raycast(c + Vector3.up * .3f, d, out var x, l + .15f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) l = Mathf.Max(.35f, x.distance - .15f); var p = c + d * l; p.y = Badak(p + Vector3.up * .6f, c.y); if (Mathf.Abs(p.y - c.y) > .5f) p.y = c.y; m.p = p + Vector3.up * .0025f; m.q = Quaternion.Euler(0, R(0, 360), 0); m.tteo = false; m.v = Vector3.zero; m.o.SetPositionAndRotation(m.p, m.q); }
        void Mueot()
        {
            for (int i = 0; i < mul.Count; i++)
            {
                var m = mul[i]; if (m == deulgo) continue; if (m.tteo) { m.tt += dt; m.v = Vector3.Lerp(m.v, new Vector3(Mathf.Sin(m.tt * 5 + i) * .35f, -.55f, Mathf.Cos(m.tt * 4.1f) * .25f), Ex(5, dt)); m.p += m.v * dt; m.q = Quaternion.Euler(28 * Mathf.Sin(m.tt * 6), m.q.eulerAngles.y + 120 * m.sp * dt, 24 * Mathf.Cos(m.tt * 5)); float b = Badak(m.p + Vector3.up * .15f, na.P.y); if (m.p.y < b + .004f) { m.p.y = b + .0025f; m.q = Quaternion.Euler(0, m.q.eulerAngles.y, 0); m.tteo = false; m.tt = 0; } m.o.SetPositionAndRotation(m.p, m.q); }
                else if (na.Far(m.p) > 3.6f && k == K.Son && Vector3.Dot(m.p - na.P, j.CamF) < 0) Nota(m, na.P + j.CamF * .8f, i);
            }
        }
        static Transform Jong(Transform up, string n, Mesh g, Material[] m) { var o = new GameObject(n).transform; o.SetParent(up, false); o.gameObject.AddComponent<MeshFilter>().sharedMesh = g; o.gameObject.AddComponent<MeshRenderer>().sharedMaterials = m; return o; }
        // 얇은 것 하나. 앞뒤 두 겹이고 살짝 휘어 있음
        Transform Jongi(int kd, out Mesh g)
        {
            const int A = 8, B = 10; bool ip = kd is 1 or 3; float W = kd switch { 0 => .070f, 1 => .042f, 2 => .034f, 3 => .036f, _ => .055f }, H = kd switch { 0 => .092f, 1 => .070f, 2 => .062f, 3 => .058f, _ => .080f }; var v = new List<Vector3>(); var n = new List<Vector3>(); var t0 = new List<int>(); var t1 = new List<int>(); float s = kd * 1.7f;
            float Wi(float u, float w) { float x = (u - .5f) * 2, z = (w - .5f) * 2; return ip ? .006f * x * x + .005f * z * z * Mathf.Sin(s + 1) : .007f * Mathf.Max(0, x * Mathf.Sin(s) + z * Mathf.Cos(s) - .35f) * 2 + .0012f * Mathf.Sin(x * 3 + s) + .0012f; } Vector3 P(float u, float w) { float k = ip ? Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp(w, .0f, 1)), .75f) * (1.15f - .35f * w) : 1; return new Vector3((u - .5f) * W * k, Wi(u, w), (w - .5f) * H); }
            void Pan(float u0, float u1, float w0, float w1, int a, int b, float up, List<int> l) { for (int f = 0; f < 2; f++) { int o = v.Count; float e = f == 0 ? up : -up; for (int i = 0; i <= a; i++) for (int k = 0; k <= b; k++) { float u = Mathf.Lerp(u0, u1, i / (float)a), w = Mathf.Lerp(w0, w1, k / (float)b); var p = P(u, w); var x = P(u + .02f, w) - P(u - .02f, w); var z = P(u, Mathf.Min(1, w + .02f)) - P(u, Mathf.Max(0, w - .02f)); var m = Vector3.Cross(z, x).normalized; if (m.sqrMagnitude < .5f || m.y < 0) m = Vector3.up; v.Add(p + m * e); n.Add(f == 0 ? m : -m); } for (int i = 0; i < a; i++) for (int k = 0; k < b; k++) { int q = o + i * (b + 1) + k; if (f == 0) l.AddRange(new[] { q, q + 1, q + b + 1, q + 1, q + b + 2, q + b + 1 }); else l.AddRange(new[] { q, q + b + 1, q + 1, q + 1, q + b + 1, q + b + 2 }); } } }
            Pan(0, 1, 0, 1, A, B, .0002f, t0); if (ip) { Pan(.485f, .515f, .03f, .97f, 1, B, .0006f, t1); } else if (kd == 2) Pan(0, 1, .36f, .64f, A, 2, .0006f, t1); else for (int i = 1; i < 8; i++) { float w = i / 8f; Pan(.06f, kd == 0 && i == 6 ? .55f : .94f, w - .006f, w + .006f, A, 1, .0006f, t1); }
            g = new Mesh { name = "종이" + kd }; g.SetVertices(v); g.SetNormals(n); g.subMeshCount = 2; g.SetTriangles(t0, 0); g.SetTriangles(t1, 1); g.RecalculateBounds(); Color32 a0 = kd switch { 0 => new Color32(238, 236, 226, 255), 1 => new Color32(168, 116, 52, 255), 2 => new Color32(206, 212, 216, 255), 3 => new Color32(126, 146, 58, 255), _ => new Color32(244, 226, 150, 255) }, a1 = kd switch { 0 => new Color32(150, 176, 210, 255), 1 => new Color32(118, 76, 34, 255), 2 => new Color32(222, 70, 96, 255), 3 => new Color32(170, 176, 96, 255), _ => new Color32(190, 150, 90, 255) }; return Jong(j.transform, "종이", g, new[] { St.Plain(a0, kd == 2 ? .75f : .15f), St.Plain(a1, .15f) });
        }

        // ── 애들 ── 덕배랑 지혜는 나를 보고, 현우랑 동수는 저희끼리 딴 데 봄(뒤통수가 이쪽)
        static readonly Vector2[] ja = { new Vector2(-1.02f, .36f), new Vector2(-.60f, 1.12f), new Vector2(1.20f, .22f), new Vector2(.84f, 1.00f) }; Vector3 Jari(Ae e) => j.Teulan(ga + j.CamR * ja[e.Beon].x + j.CamF * ja[e.Beon].y);
        // 맞은 애. 목을 움츠리고, 당기면 머리가 끌려옴. 동수는 한참 뒤에 앎
        void Matda(Ae e)
        {
            var c = chin[e]; c.n++; c.t = 0; c.dolm = false; e.gada = null; e.b.gal = Vector3.zero; bool neu = e.Beon == 3; c.neut = neu ? 1.1f : 0; if (e.Beon == 0 && c.n >= 2 && jap == null) { japN = 0; jap = e; mu = Mu.Chin; K_(K.Jap); japS = 0; japJ = 0; japI = Mathf.Abs(e.T.InverseTransformPoint(wp).x) < .02f || e.T.InverseTransformPoint(wp).x > 0 ? 0 : 1; e.Yaw(na.P); e.Eol(5); e.Jit("끈끈이 잡기", (q, d) => Jap_(e, q, d), .14f); return; }
            if (!neu) { e.Pyo("a", .9f); e.Eol(3); e.b.Kkuk(-1.2f); } e.Jit("끈끈이 맞음", (q, d) => Umchil(e, q, d), .09f); j.Hae(e, 1, neu ? "끈끈이늦게" : "끈끈이붙음");
            foreach (var o in ae) if (!o.na && o != e) Utda(o, R(.15f, .5f));
        }
        void Umchil(Ae e, Ttwigi.TamJang q, float d)
        {
            var c = chin[e]; float x = q.Sec - c.neut, a = S(x / .10f), dn = Mathf.Exp(-Mathf.Pow((x - .12f) / .16f, 2)), te = nuga == e && k == K.But ? tenV : 0; var w = e.T.InverseTransformDirection((na.P - e.P).normalized); float gp = e.gp.To(te, 5, .45f, d);
            q.Eong(w.x * .02f * gp, -.010f - .035f * dn * a, w.z * .03f * gp); q.Deung(6 * a + w.z * 7 * gp + 7 * dn * a, 0, -w.x * 7 * gp); q.Gogae(-4 * a + w.z * 17 * gp + 8 * dn * a, 5 * Mathf.Sin(q.Sec * 5) * a * (1 - gp), -w.x * 19 * gp); q.Bal(0, .055f, 0, .02f, 0, 13, .35f); q.Bal(1, .055f, 0, -.02f, 0, 13, .35f);
            if (a < .02f) { q.Nwa(); q.Pal2(.14f, -1, .04f, .06f, -1, .22f); } else for (int i = 0; i < 2; i++) { float s = Sd(i); q.Pal(i, Vector3.Slerp(new Vector3(.14f * s, -1, .04f), new Vector3(.52f * s, -.80f, -.05f), a), Vector3.Slerp(new Vector3(.06f * s, -1, .22f), new Vector3(.18f * s, .62f + .1f * Mathf.Sin(q.Sec * 13 + i), .62f), a)); }
        }
        // 떨어진 다음. 머리를 문지르며 돌아봄
        void Apa(Ae e)
        {
            var c = chin[e]; c.t = 0; c.dolm = true; e.Pyo("aya", 1.1f); int i = e.T.InverseTransformPoint(wp).x >= 0 ? 0 : 1; var at = e.f.HeadBone.InverseTransformPoint(wp); var n0 = Quaternion.Inverse(e.f.HeadBone.rotation) * (wq * Vector3.up); e.Yaw(na.P); e.Jit("끈끈이 문지름", (q, d) =>
            {
                float x = q.Sec, a = S(x / .20f), w = Mathf.Sin(x * 17); q.Eong(0, -.018f, 0); q.Deung(9 * a, 0, 0); q.Gogae(9 * a, 0, -5 * Sd(i)); q.Bal(0, .045f, 0, .02f); q.Bal(1, .045f, 0, -.02f); var h2 = q.Turn(Jase.Head); float s = Sd(i); var o = q.Spot(Jase.Head, new Vector3(s * .118f, .185f + .012f * w, -.035f + .016f * w)); float ne = S((x - 1.22f) / .42f); var o1 = Vector3.Lerp(e.L(s * .2f, .75f, .15f), o, a); var o2 = e.L(s * .225f, .63f, .13f); if (ne > 0) o1 = Vector3.Lerp(Vector3.Lerp(o1, e.L(s * .30f, .90f, .16f), ne), Vector3.Lerp(e.L(s * .30f, .90f, .16f), o2, ne), ne);      // 다 문지르면 옆으로 돌려 내림. 머리에서 바로 놓으면 팔꿈치가 뒤집힘
                e.SonW(i, o1, Vector3.Slerp(h2 * new Vector3(-s * .85f, -.52f, .1f), e.D(-s, 0, .05f), ne), Vector3.Slerp(h2 * new Vector3(-s * .50f, .75f, -.35f), e.D(s * .05f, -.55f, .85f), ne), 0, .004f, new Vector3(s, .02f - .5f * ne, -.3f)); q.Pal(1 - i, new Vector3(-.16f * s, -1, .05f), new Vector3(-.05f * s, -.9f, .3f));
            }, .16f); j.Hae(e, 0, "끈끈이뗌"); if (e == jap) jap = null;
        }
        void Utda(Ae e, float late) { if (e.jit is "끈끈이 맞음" or "끈끈이 문지름" or "끈끈이 잡기" or "끈끈이 피함") return; e.Eol(2); var c = chin[e]; c.mil = 1.5f + late; if (R(0, 1) < .5f) return; e.Jit("끈끈이 웃음", (q, d) => { float x = q.Sec, a = S((x - late) / .2f), w = Mathf.Sin(x * 19); q.Eong(0, -.02f * a + .006f * w * a, 0); q.Deung((13 + 3 * w) * a, 0, 3 * a); q.Gogae(-8 * a + 2 * w * a, 0, 0); q.Bal(0, .045f, 0, .02f); q.Bal(1, .045f, 0, -.02f); e.Son(0, Vector3.Lerp(new Vector3(.17f, .62f, .14f), new Vector3(.045f, .655f, .150f), a), new Vector3(-.15f, 0, -1), new Vector3(-1, -.1f, .1f), 0, .012f, new Vector3(.8f, -.5f, .1f)); q.Pal(1, new Vector3(-.18f, -1, .05f), new Vector3(-.05f, -.8f, .45f)); }, .2f); }
        void Pihada(Ae e) { chin[e].t = 0; e.Eol(3); e.Jit("끈끈이 피함", (q, d) => { float x = q.Sec, a = S(x / .11f) * (1 - S((x - .55f) / .25f)); q.Eong(0, -.17f * a, -.03f * a); q.Deung(8 + 34 * a, 0, 0); q.Gogae(14 * a, 0, 0); q.Bal(0, .06f, 0, .02f, 0, 14, .3f + .5f * a); q.Bal(1, .06f, 0, -.03f, 0, 14, .3f + .5f * a); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Pal(i, Vector3.Slerp(new Vector3(.16f * s, -1, .05f), new Vector3(.45f * s, .10f, .85f), a), Vector3.Slerp(new Vector3(.05f * s, -.9f, .35f), new Vector3(-.45f * s, .80f, -.25f), a)); } }, .06f); }

        // ── 덕배가 잡음 ── 제 머리에 붙은 걸 떼어 들고 뒤로 물러나며 쭉 늘였다가 놓음. 그 전에 내가 확 당기면 빠져나옴
        float japS; int japI; void Jap_(Ae e, Ttwigi.TamJang q, float d)
        {
            float x = q.Sec, a = S(x / .30f), b = S((x - .36f) / .22f), c = Mathf.Clamp01((x - .62f) / .9f), nw = japS > 1 ? S((japS - 1) / .12f) : 0; float s = Sd(japI); q.Eong(0, -.02f - .035f * c * (1 - nw), -.05f * c * (1 - nw)); q.Deung(5 - 13 * c * (1 - nw), 0, 0); q.Gogae(3 * c, 0, 0); q.Bal(0, .055f, 0, -.02f - .04f * c, 0, 14, .4f); q.Bal(1, .055f, 0, .05f + .04f * c, 0, 14, .4f);
            var hd = e.T.InverseTransformPoint(AP); var n = e.T.InverseTransformDirection(AQ * Vector3.up); var g1 = hd + n * .006f; var g2 = new Vector3(s * .10f, .845f, .235f - .045f * c); var p = Vector3.Lerp(Vector3.Lerp(new Vector3(s * .19f, .66f, .16f), g1, a), g2, b); var pn = Vector3.Slerp(-n, new Vector3(-s * .55f, -.35f, -.75f), b); var pz = Vector3.Slerp(new Vector3(-s * .45f, .85f, .1f), new Vector3(-s * .35f, .85f, .40f), b); e.Son(japI, p, pn, pz, nw > 0 ? 0 : .55f * a, .006f, new Vector3(s * .85f, -.5f, -.1f)); if (nw > 0) q.Pyeo(japI); q.Pal(1 - japI, new Vector3(-.35f * s, -.85f, -.25f * c), new Vector3(-.45f * s, -.55f, .45f));
        }
        void Japhim()
        {
            var e = jap; base_ = Mathf.Min(base_, (wp - ring).magnitude); L = (wp - ring).magnitude; float o = ten; ten = Mathf.Clamp01((L - base_) / .45f); tenV = Mathf.Lerp(tenV, ten, Ex(14, dt)); neulV = Mathf.Lerp(neulV, Mathf.Clamp01(Mathf.Max(0, ten - o) / dt * .25f) * (.3f + .5f * ten), Ex(18, dt)); e.Yaw(na.P); e.bora = na.m.Head;
            if (japS <= 0) { if (t > .36f) { japS = .01f; peel = 0; Sori("jjeok", wp, .5f, 1.1f); nul.v += 14; e.Eol(2); e.Pyo("heh", 9); j.Hae(e, 1, "끈끈이잡음"); base_ = (wp - ring).magnitude; } return; }
            if (japS < 1) { var d = e.P - na.P; d.y = 0; e.gada = null; for (int i = 0; i < 3; i++) if (t > .66f + i * .34f && t - dt <= .66f + i * .34f && d.magnitude < 1.75f) { e.b.Ttwio(.85f); e.b.Millim(d.normalized * 1.75f); } var D = wp - na.T.TransformPoint(h); D.y = 0; japJ = Mathf.Max(0, japJ + Mathf.Max(0, -Vector3.Dot(j.CamR * gan_.x + D.normalized * gan_.y, D.normalized)) - dt * .10f); if (t > .7f && japJ > .26f) { japS = 1; ttem++; e.gada = null; e.Pyo("eo", .9f); e.Eol(4); e.b.Millim((na.P - e.P).normalized * .9f); j.Hae(e, 1, "끈끈이뺏김"); Sori("jjeok", wp, .9f, .95f); j.Thud(.05f, .014f); wq = AQ_(); Dora_(false); na.Pyo("heh", 1); Kkeutjap(e); return; } if (t > 1.75f) { japS = 1; ttem++; e.gada = null; Sori("jjeok", wp, .8f, 1); j.Hae(e, 1, "끈끈이놓음"); wq = AQ_(); Dora_(true); Kkeutjap(e); } }
        }
        Quaternion AQ_() => wq; void Kkeutjap(Ae e) { e.b.gal = Vector3.zero; chin[e].t = 0; chin[e].mil = 1.4f; japS = 1.001f; }

        void Aedeul()
        {
            // 걸어가다 애들이 카메라 앞을 막으면 바로 비킴
            foreach (var e in ae) { if (e.na || e == jap || nuga == e && k == K.But) continue; var d = e.P - na.P; float z = Vector3.Dot(d, j.CamF), x = Vector3.Dot(d, j.CamR); if (z < .02f && z > -2.6f && Mathf.Abs(x) < .85f && e.jit is not "끈끈이 맞음") { ga = na.P + na.b.Vel * .35f; e.v = 2.8f; e.gada = j.Teulan(na.P + j.CamR * ((x >= 0 ? 1 : -1) * 1.05f) + j.CamF * Mathf.Max(.25f, z + .5f)); } }
            if (seon > .5f && na.Far(ga) > .7f) { ga = na.P; foreach (var e in ae) if (!e.na && e != jap) { e.v = 1.6f; e.gada = Jari(e); } } if (japS > 1) { japS += dt; if (japS > 1.5f) { japS = 0; if (jap != null) { jap.Pyo(null); jap.Eol(2); jap = null; } } }
            foreach (var e in ae)
            {
                if (e.na) continue; var c = chin[e]; c.t += dt; if (e == jap) continue; if (c.neut > 0 && e.jit == "끈끈이 맞음" && c.t > c.neut && c.t - dt <= c.neut) { e.Eol(3); e.Pyo("eo", 1); }
                if (k == K.Nal && pihae == e && t > .02f && e.jit != "끈끈이 피함") Pihada(e); bool mat = nuga == e && k == K.But && mu == Mu.Chin; if (c.mil > 0 && (c.mil -= dt) <= 0) { e.Eol(0); if (e.jit is "끈끈이 웃음" or "끈끈이 잡기") e.Seo("끈끈이 구경"); } if (e.jit is "끈끈이 문지름" && c.t > 1.7f || e.jit == "끈끈이 피함" && c.t > .95f || e.jit == "끈끈이 맞음" && !mat && c.t > 2) { e.Seo("끈끈이 구경"); e.Eol(0); }
                if (mat) { e.bora = c.t > .5f + c.neut ? e.P + e.T.forward * .8f + Vector3.up * 1.5f : null; continue; } bool ttan = e.Beon >= 2 && (c.n == 0 || c.t > 7) && !(k is K.But && mu is Mu.Na or Mu.Chin); if (ttan) { var o = Cha_(e); e.bora = o != null ? o.m.Head : null; if (e.gada == null) e.Yaw(e.Beon == 3 ? e.P + j.CamF + j.CamR * .5f : o != null ? o.P + j.CamF * .8f : e.P + j.CamF); } else { e.bora = k == K.Son || mu == Mu.Na ? na.m.Head : wp; if (e.gada == null) e.Yaw(na.P); }
                if (e.gada == null && e.Far(Jari(e)) > .45f && c.t > 2) { e.v = 1.5f; e.gada = Jari(e); } if (e.jit is "끈끈이 구경") e.Bikyeo(.6f);
            }
            if (deonjim == 0 && T > 1.2f && T - dt <= 1.2f) j.Hae(j.Malae(), 0, "끈끈이봄"); if (deonjim > 6 && k == K.Son && t > .5f && ut <= 0) { ut = 14; j.Hae(j.Malae(), 0, "끈끈이달라"); } ut -= dt;
        }
        Ae Cha_(Ae e) { foreach (var o in ae) if (!o.na && o != e && o.Beon == 5 - e.Beon) return o; return null; }

        // ── 시험 손 ── 솜씨가 좋으면 천천히 떼고, 나쁘면 확 잡아챔
        float mt, mg, mx; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            mt += dt; if (k == K.Son) { if (mg <= 0) { mg = R(.45f, .8f) + (1 - skill) * .4f; mt = 0; mx = deonjim % 3 == 0 ? R(-.25f, .25f) : deonjim % 3 == 1 ? R(.4f, 1.3f) : R(-1.4f, -.6f); } if (deonjim % 7 == 6 && mt < 1.1f && deonjim > 5) { mg = 1.5f; go = new Vector2(.8f, .5f); return; } if (mt > mg && t > .25f) { mv = new Vector2(Mathf.Sin(mx), Mathf.Cos(mx)) * Mathf.Lerp(1.9f, 3.4f, skill) * dt; if (mt > mg + .25f) mg = 0; } }
            else { mg = 0; if (k == K.But && t > .30f) mv.y = -Mathf.Lerp(1.6f, .38f, skill) * dt; if (k == K.Jap && t > .75f && skill > .6f && deonjim % 2 == 0) mv.y = -.75f * dt; }
        }
    }
}
