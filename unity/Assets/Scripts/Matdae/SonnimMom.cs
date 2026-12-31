using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Q = Ttwigi.TamNol;

// 손님 찾기에 나오는 사람들 몸. 응원석 어른이 하는 짓, 가리키기, 당기기, 끌고 뛰기, 신발 고쳐 신기, 숨차기
// 다리는 사람이 만든 걷기랑 뛰기 그대로 두고 윗몸만 얹음. 손은 잡은 자리에 바로 붙고 몸통은 조금 늦게 딸려 옴
public partial class Sonnim
{
    static float Sn(float x) => Mathf.Sin(x); static float Cs(float x) => Mathf.Cos(x); static int Sd(int i) => i == 0 ? 1 : -1; static Vector3 V(float x, float y, float z) => new Vector3(x, y, z); static Vector2 Dol(Vector2 d, float a) { float c = Cs(a * Mathf.Deg2Rad), s = Sn(a * Mathf.Deg2Rad); return new Vector2(d.x * c + d.y * s, d.y * c - d.x * s); }      // 오른쪽으로 a도
    static void Eol(Saram s, int i) { if (s.m.a) s.m.a.Face(i); }
    // 뼈 자리 적어 두기. 걷는 동작에 얹는 자세는 몸이 놓이기 전에 손 자리를 정하니, 바로 앞 장에 놓인 자리를 몸 기준으로 적어 뒀다 씀. 10, 11은 무릎
    static readonly int[] Jeok = { Jase.Hips, Jase.Spine, Jase.Chest, Jase.Head, Jase.ArmU, Jase.ArmU + 3 };
    static void Jeogeo(Saram s)
    {
        if (s == null || !s.m || s.m.nol == null) return; var q = s.m.nol; var T = s.m.transform; var In = Quaternion.Inverse(T.rotation); if (s.bp == null) { s.bp = new Vector3[12]; s.bq = new Quaternion[12]; var l = s.f.GetComponentsInChildren<Transform>(true); s.mu = new[] { l.FirstOrDefault(x => x.name == "LegLL"), l.FirstOrDefault(x => x.name == "LegLR") }; }
        foreach (int i in Jeok) { s.bp[i] = T.InverseTransformPoint(q.Spot(i, Vector3.zero)); s.bq[i] = In * q.Turn(i); } for (int i = 0; i < 2; i++) if (s.mu[i]) { s.bp[10 + i] = T.InverseTransformPoint(s.mu[i].position); s.bq[10 + i] = Quaternion.identity; }
    }
    static Vector3 Ja(Saram s, int b, Vector3 off) => s.bp == null ? s.m.nol.Spot(b, off) : s.m.transform.TransformPoint(s.bp[b] + s.bq[b] * off); static Quaternion Do(Saram s, int b) => s.bp == null ? s.m.nol.Turn(b) : s.m.transform.rotation * s.bq[b];

    // ── 응원석 어른 ── 앉을 자리 넷, 설 자리 셋. 판마다 섞음
    static readonly (float x, float z, bool an)[] Jari_ = { (10.30f, -11.35f, false), (10.95f, -10.92f, true), (11.80f, -11.0f, true), (12.43f, -11.78f, false), (13.05f, -10.92f, true), (13.90f, -11.0f, true), (14.52f, -11.45f, false) };
    FolkAnim Bulleo(string model, string n)
    {
        var p = Resources.Load<GameObject>("Baeu/" + model); var g = Instantiate(p); g.name = n; set_.Add(g); var s = My.f.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial; if (g.TryGetComponent<Baeu>(out var b)) b.enabled = false; g.transform.position = W(V(26, 0, -9)); foreach (var r in g.GetComponentsInChildren<Renderer>()) { var m = r.sharedMaterials; for (int i = 0; i < m.Length; i++) if (m[i] && m[i].HasProperty("_LitTint")) { m[i] = new Material(m[i]); foreach (var k in new[] { "_LitTint", "_ShadeTint", "_FaceShade" }) if (s.HasProperty(k)) m[i].SetColor(k, s.GetColor(k)); } r.sharedMaterials = m; } return g.GetComponent<FolkAnim>();
    }
    void Eoreundeul()
    {
        Dap_ = dap >= 0 ? (int)dap : mom ? 0 : Random.Range(0, 4); var l = new List<Hubo>(); Hubo H(FolkAnim f, string n, float high, bool ans = false, float by = 0) { var h = new Hubo { f = f, n = n, high = high, dap = ans, pal = .49f, by = by }; l.Add(h); if (ans) Dap = h; return h; }
        if (Dap_ == 0) H(mom ? mom : Bulleo("ajeo14", "엄마"), "엄마", .80f, true);
        { var f = Bulleo("ajeo14", "닮은"); Ip(f, "닮은 옷", (h, s, v) => s > .24f && (h > 325 || h < 9) ? new Vector3(212, s * .95f, v * .92f) : Geudae); Eolgul(f, "ajeo8"); H(f, "닮은", .87f); }
        { var f = Bulleo("ajeo8", "노랑"); Ip(f, "노랑 옷", (h, s, v) => s > .15f && h > 320 ? new Vector3(44, s * 1.35f, v) : s > .3f && Sa_(h, 200, 235) ? new Vector3(24, s * .72f, v * .92f) : Geudae); Eolgul(f, "ajeo10"); H(f, "노랑", .74f); }
        { var f = Bulleo("ajeo18", "연두"); Ip(f, "연두 옷", (h, s, v) => s > .2f && (h < 17.5f || h > 345) && v > .42f ? new Vector3(158, s * .62f, v * .92f) : Geudae); Eolgul(f, "ajeo10"); H(f, "연두", .84f); }
        { var f = Bulleo("ajeo10", "앞치마"); Ip(f, "앞치마 옷", (h, s, v) => s > .42f && Sa_(h, 4, 18.5f) ? new Vector3(140, s * .6f, v * .8f) : s > .5f && Sa_(h, 36, 60) ? new Vector3(96, s * .55f, v) : Geudae); Eolgul(f, "ajeo8"); H(f, "앞치마", .80f); }
        if (Dap_ == 3) H(Bulleo("ajeo7", "빨간모자"), "빨간모자", .47f, true); else { var f = Bulleo("ajeo7", "파란모자"); Ip(f, "파란 옷", (h, s, v) => s > .45f && (h < 14 || h > 345) ? new Vector3(214, s * .82f, v * .92f) : s > .35f && Sa_(h, 200, 235) ? new Vector3(8, s * .9f, v * 1.1f) : Geudae); Eolgul(f, "ajeo16"); H(f, "파란모자", .50f); }
        H(guests[2], "할머니", .74f, Dap_ == 2, L(guests[2].transform.position).y);
        if (Dap_ == 1) { var f = Bulleo("ajeo16", "안경"); Eolgul(f, "ajeo9"); H(f, "안경", .55f, true).an_ = Angyeong(); }
        // 앉히기
        var seat = Enumerable.Range(0, 7).OrderBy(_ => Random.value).ToArray(); var at = new Hubo[7]; for (int i = 0; i < l.Count && i < 7; i++) { var h = l[i]; var j = Jari_[seat[i]]; h.an = j.an; h.p = new Vector2(j.x, j.z); h.yaw = h.yaw0 = Yw(new Vector2(R(-.24f, .16f), 1)); h.t = R(0, 9); h.jit = -1; at[seat[i]] = h; }
        foreach (var (a, b) in new[] { (1, 2), (4, 5) }) { var x = at[a]; var y = at[b]; if (x == null || y == null) continue; bool e = x.dap || y.dap; if (Random.value < (e ? .5f : .4f)) { x.jit = y.jit = 4; x.yeop = y; y.yeop = x; x.yaw = x.yaw0 = Yw(new Vector2(.45f, 1)); y.yaw = y.yaw0 = Yw(new Vector2(-.45f, 1)); } }
        var anj = new Queue<int>(new[] { 0, 1, 2 }.OrderBy(_ => Random.value)); var seon = new Queue<int>(new[] { 1, 6, 5 }.OrderBy(_ => Random.value)); if (Dap.jit < 0) { Dap.jit = Dap.an ? 2 : Random.value < .5f ? 3 : 5; if (Dap.an) anj = new Queue<int>(anj.Where(x => x != 2)); else seon = new Queue<int>(seon.Where(x => x != Dap.jit)); }
        foreach (var h in l.Take(7)) { if (h.jit < 0) { var qu = h.an ? anj : seon; h.jit = qu.Count > 0 ? qu.Dequeue() : 1; } if (h.jit == 5) h.yaw = h.yaw0 = Yw(new Vector2(R(-.5f, .5f), -1)); h.m = NolMom.On(h.f); hubo.Add(h); if (h.jit == 0) h.mul[0] = Buchae(); else if (h.jit == 2) { h.mul[0] = Gimbap(); h.mul[1] = Hana_(); } else if (h.jit == 3) h.mul[0] = Sajin(); HuboJse(h, "원래", .01f); Noh(h); }
        SinGi(Dap, Dap_ == 0);
        // 딴 애들이 찾는 사람. 저 옆에 서 있음
        void Jj(int i, FolkAnim f, string n, float high, float x, float z, string mal, float ap, float by = 0) { var s = new Saram { f = f, n = n, high = high, pal = .49f, by = by, m = NolMom.On(f), p = new Vector2(x, z), yaw = Yw(new Vector2(.35f, 1)) }; Noh(s); s.m.Gugyeong(i * 1.3f, .15f); s.jse = "구경"; var j = all[i]; j.b = s; j.p = s.p; j.mal = mal; j.ap = ap + 2.2f * hard + R(-.3f, .3f); j.start = Mathf.Lerp(6.8f, 3.4f, hard) + .5f * i + R(-.3f, .3f); }
        var ha = Bulleo("ajeo9", "할아버지"); Ip(ha, "할아버지 옷", (h, s, v) => v < .30f && s > .12f && h < 60 ? new Vector3(40, .04f, .42f + v * 1.7f) : s > .16f && Sa_(h, 100, 170) ? new Vector3(26, s * 1.05f, v * 1.12f) : Geudae); Eolgul(ha, "ajeo9", (h, s, v) => v < .52f && s < .42f ? new Vector3(40, .05f, .62f + v * .4f) : Geudae); Jj(1, ha, "할아버지", .52f, 9.15f, -10.35f, "나는 할아버지야!", 1.1f); SinGi(all[1].b, false);
        Jj(2, guests[1], "아주머니", .78f, 8.15f, -10.45f, "난 파마한 아줌마.", 1.3f, L(guests[1].transform.position).y);
        var aj = Bulleo("ajeo7", "아저씨"); Ip(aj, "초록 모자 옷", (h, s, v) => s > .45f && (h < 14 || h > 345) ? new Vector3(142, s * .62f, v * .74f) : s > .35f && Sa_(h, 200, 235) ? new Vector3(28, s * .8f, v) : Geudae); Eolgul(aj, "ajeo9"); Jj(3, aj, "아저씨", .46f, 7.05f, -10.40f, "초록 모자 아저씨래.", 1.0f);
        Deok.skill = Mathf.Clamp01(.10f + hard * .92f); kid[3].skill = Mathf.Clamp01(.25f + hard * .6f); kid[5].skill = Mathf.Clamp01(.05f + hard * .8f);
    }

    void HuboJse(Hubo h, string n, float ieo) { if (h.jse == n) return; h.jse = n; h.m.Jja((q, dt) => HuboJa(h, q, dt), (q, dt) => HuboSon(h, q, dt), ieo); if (n == "잡힘") Nae(h); if (n != "잡힘") h.ppok = false; }
    // 들고 있던 것을 내려놓음
    void Nae(Hubo h) { if (h.nae) return; for (int i = 0; i < 2; i++) if (h.mul[i]) { if (i == 1) h.mul[i].position = Vector3.down * 9; else { h.mul[i].SetPositionAndRotation(W(V(h.p.x + .28f, .035f, h.p.y + (h.an ? .30f : .16f))), Quaternion.Euler(h.jit == 0 ? 88 : 0, R(0, 360), 0)); } h.nae = true; } }
    public static float ilM = .34f;      // 딴 사람을 잡아당겼을 때 엉덩이가 들리는 만큼. 더 들면 티 자락으로 바지가 비어져 나옴
    void HuboGada(Hubo h, float dt)
    {
        h.t += dt; h.seeT += dt; if (h.wave > 0) h.wave += dt; bool jap = h.jse is "잡힘" or "도로", look = h == sel || jap || h.seeT < .4f; h.see = Mathf.MoveTowards(h.see, look ? 1 : 0, dt / (look ? .15f : .4f)); if (h.jse == "원래") h.dg = 0; h.ilC.To(!h.an ? 0 : h.jse == "잡힘" ? h.ppok ? ilM : .14f * h.dg : 0, h.ppok ? 4.2f : 2.6f, .52f, dt); h.dgC.To(h.dg, 4.6f, .5f, dt);
        float to = Yw(Me.p - h.p), want = h.yaw0; if (!h.an && (h.see > .4f || h.wave > 0)) want = h.yaw0 + Mathf.DeltaAngle(h.yaw0, to) * (jap || h.wave > 0 ? .9f : h.jit == 5 ? .62f : .25f); h.yaw = Mathf.MoveTowardsAngle(h.yaw, want, (jap ? 620 : 330) * dt); Noh(h);
        h.m.t.bogi = h.see > .3f || h.wave > 0 ? Me.m.Head : h.jit == 4 && h.yeop != null ? h.yeop.m.Head : (Vector3?)null; if (!jap) Eol(h, h.see > .4f ? h.dap && h.seeT > .5f ? 2 : 3 : h.jit is 4 or 1 ? 2 : 0);
    }
    void HuboJa(Hubo h, Q q, float dt)
    {
        var a = q.a; float t = h.t, g = h.dgC.x, see = h.see, il = h.an ? h.ilC.x : 1, sit = Mathf.Clamp(1 - il, -.1f, 1.1f), m = 1 - Mathf.Max(see, h.dg), b = Sn(t * 2.1f), y = Mathf.Clamp(Mathf.DeltaAngle(h.yaw, Yw(Me.p - h.p)), -120, 120); float p = 3 + 1.2f * b, yw = 0, r = 0;
        if (h.an)
        {
            a.hip = V(0, -.885f * sit - .02f, -.03f * sit); float da = sit > 1 ? sit : Mathf.Pow(Mathf.Max(0, sit), 2.2f); for (int i = 0; i < 2; i++) { float s = Sd(i); a.ankle[i] = Vector3.Lerp(a.ankle[i], V(-.235f * s, i == 0 ? .055f : .02f, i == 0 ? .39f : .29f), da); a.q[10 + i] = Quaternion.Slerp(a.q[10 + i], E(24, -46 * s, 48 * s), da); a.pole[i] = Vector3.Lerp(a.pole[i], V(1 * s, .46f, .30f), da); }
            p = Mathf.Lerp(p, 11 + 1.4f * b, sit);
        }
        else { float w = Mathf.Clamp(2.2f * Sn(t * .55f), -1, 1) * m; a.hip = V(.045f * w, -.014f, 0); r = -2.2f * w; }
        switch (h.jit)
        {
            case 1: p += (2 * Mathf.Abs(Sn(t * 9.5f)) + 2) * m; r += 3 * Sn(t * 4.75f) * m; break;
            case 2: p += 6 * m; break;
            case 3: p += (h.an ? 0 : 7) * m; break;
            case 4: { float d = h.yeop != null ? Mathf.DeltaAngle(h.yaw, Yw(h.yeop.p - h.p)) : 40, u = Mathf.Max(0, Sn(t * 1.35f + (h.p.x > 12.5f ? 0 : 3.1f))); yw += d * .42f * m; p += (3 + 6 * u * Mathf.Abs(Sn(t * 7))) * m; r -= Mathf.Sign(d) * 5 * m; break; }
            case 5: p += 4 * m; r += 3 * Sn(t * 2.7f) * m; break;
            case 6: p += 5 * m; yw += 16 * Sn(t * .7f) * m; break;
        }
        yw += y * .38f * see * (1 - g * .5f); if (h.wave > 0) { r += 4 * Sn(h.wave * 9); p -= 5; if (h.an) { a.hip.y += .05f; } }
        q.Deung(p, yw, r); q.Gogae(-2 + 3 * see, 0, 0);
        // 나한테 끌려오는 만큼 그쪽으로 기움
        if (g > .01f) { float ra = y * Mathf.Deg2Rad; var f = V(Sn(ra), 0, Cs(ra)); var ax = Vector3.Cross(Vector3.up, f); float[] k = { .45f, .75f, 1 }; for (int i = 0; i < 3; i++) a.q[i] = Quaternion.AngleAxis(27 * g * k[i], ax) * E(0, 20 * g * k[i]) * a.q[i]; a.hip += (f * (h.an ? .07f : .10f) * g + Vector3.up * (h.an ? 0 : -.03f) * g) / q.Dari0; }
        for (int i = 0; i < 2; i++) { float s = Sd(i); if (h.an) q.Pal(i, V(.34f * s, -.82f, .40f), V(-.10f * s, -.42f, .88f), Mathf.Clamp01(sit)); else q.Pal(i, V(.17f * s, -1, 0), V(.06f * s, -1, .18f), 1); }
    }
    // 부채 자루. 손목이 덜 돌아가면 자루가 손등에 얹히니, 다 움직인 손의 손바닥 한가운데로 옮김
    DwiTtara bcD; int bcF; Hubo bcH; Transform bcA;
    void Buchae(Hubo h, Transform A)
    {
        bcH = h; bcA = A; bcF = Time.frameCount; if (bcD) return; void Dae()
        {
            if (bcF != Time.frameCount || !bcA) return; var sm = bcH.f.GetComponentInChildren<Sonmat>(); var o = sm ? sm.son[0] : null; if (o == null || !o.h) return; var R = o.h.rotation * Quaternion.Inverse(o.rh); float s = o.s * sm.transform.lossyScale.x;
            bcA.position = o.h.position + R * o.palm * (.0205f * s + .008f) + R * o.z * (.040f * s);
        }
        DwiTtara.On(this, Dae); bcD = DwiTtara.Kkeut(this, Dae);      // 손가락 쥐기 전에 한 번, 다 끝나고 한 번
    }
    void HuboSon(Hubo h, Q q, float dt)
    {
        float t = h.t, u; bool busy = h.see < .5f && h.wave <= 0; var hd = q.Turn(Jase.Head); var A = h.mul[0]; var B = h.mul[1];
        if (h.jse == "잡힘") { q.Son(1, Na.G, q.To(.2f, -1, 0), Na.u, .55f, q.To(-.3f, -1, 0)); if (h.an) q.Nwa(0); else q.Nwa(0); return; }
        if (h.jse == "도로") { q.Nwa(1); q.Son(0, q.Spot(Jase.Chest, V(.02f, .02f, .165f)), q.Turn(Jase.Chest) * V(-.2f, 0, -1), q.Turn(Jase.Chest) * V(-.95f, .3f, 0), .2f, q.To(.8f, -.6f, .1f)); return; }
        if (h.wave > 0) { float w = Sn(h.wave * 9.5f); q.Son(0, q.Spot(Jase.ArmU, Vector3.zero) + q.To(.16f + .13f * w, .40f, .10f), q.To(0, .1f, 1), q.To(.35f * w, 1, 0), 0, q.To(1, -.2f, -.1f)); q.Nwa(1); if (A && !h.nae) Nae(h); return; }
        // 나? 하고 제 가슴을 짚음
        if (h.see > .6f && h.jit != 4 && !h.dap) q.Son(1, q.Spot(Jase.Chest, V(-.02f, .02f, .165f)), q.Turn(Jase.Chest) * V(.2f, 0, -1), q.Turn(Jase.Chest) * V(.95f, .3f, 0), .2f, q.To(-.8f, -.6f, .1f)); else if (h.jit is not (1 or 2 or 3)) q.Nwa(1);
        switch (h.nae ? -1 : h.jit)
        {
            case 0:
                {
                    float w = Sn(t * 8.2f) * (busy ? 1 : .15f); var at = q.Spot(Jase.Chest, V(.125f, -.02f, .265f)); var up = q.To(-.42f + .34f * w, .86f, .16f).normalized; q.Bong(0, at, up, q.To(-1, 0, .1f), .008f, q.To(.8f, -.7f, .1f)); if (A) A.SetPositionAndRotation(at, Quaternion.LookRotation(Vector3.ProjectOnPlane(q.To(.35f, .1f, 1), up), up)); Buchae(h, A); break;
                }
            case 1: { float w = Mathf.Abs(Sn(t * 9.5f)) * (busy ? 1 : .4f); var c = q.Spot(Jase.Chest, V(0, .03f, .285f)); for (int i = 0; i < 2; i++) { float s = Sd(i); if (i == 1 && !busy) continue; q.Son(i, c + q.To(s * (.006f + .13f * w), .01f * i, 0), q.To(-s, 0, .06f), q.To(-.10f * s, .72f, .69f), 0, q.To(.75f * s, -.65f, -.2f)); } break; }
            case 2:
                {
                    var tr = h.an ? q.Spot(Jase.Hips, V(-.04f, .19f, .33f)) : q.Spot(Jase.Chest, V(-.04f, -.10f, .30f)); q.Son(1, tr, q.To(0, 1, .1f), q.To(.75f, 0, .66f), .1f, q.To(-.9f, -.6f, -.1f)); if (A) A.SetPositionAndRotation(tr + Vector3.up * .012f, q.Me.rotation * Quaternion.Euler(0, 8, 0)); u = Mathf.Repeat(t / 2.6f, 1); if (!busy) u = .05f; var pick = tr + q.To(.045f, .070f, .01f); var lip = h.m.Lips + hd * V(.012f, -.010f, .030f); var rest = tr + q.To(.10f, .10f, .02f);
                    var at = u < .10f ? Vector3.Lerp(rest, pick, S(u / .10f)) : u < .17f ? pick : u < .36f ? Vector3.Lerp(pick, lip, S((u - .17f) / .19f)) : u < .48f ? lip : Vector3.Lerp(lip, rest, S((u - .48f) / .2f)); float hi = S(.17f, .36f, u) * (1 - S(.48f, .68f, u)); q.Son(0, at + Vector3.Lerp(q.To(.02f, .028f, -.01f), hd * V(.030f, -.022f, .020f), hi), Vector3.Slerp(q.To(-.2f, -1, .1f), hd * V(-.45f, .15f, -1), hi), Vector3.Slerp(q.To(-.5f, -.55f, .7f), hd * V(-.72f, .66f, .1f), hi), .35f, q.To(.75f, -.75f, 0)); if (B) { bool has = u > .10f && u < .44f && busy; B.SetPositionAndRotation(has ? at : Vector3.down * 9, q.Me.rotation * Quaternion.Euler(0, 78, 0)); } break;
                }
            case 3:
                {
                    u = Mathf.Repeat(t / 3.6f, 1); float hi = busy ? S(.08f, .20f, u) * (1 - S(.70f, .82f, u)) : 0; var c = Vector3.Lerp(q.Spot(Jase.Chest, V(0, .01f, .27f)), h.m.Lips + hd * V(0, .062f, .062f), hi); var ro = Quaternion.Slerp(q.Me.rotation * Quaternion.Euler(34, 0, 0), hd, hi); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Son(i, c + ro * V(.064f * s, -.006f, 0), ro * V(-s, 0, .05f), ro * V(-.05f * s, .55f, .83f), .45f, q.To(.75f * s, -.75f, 0), .008f); } if (A) A.SetPositionAndRotation(c, ro); break;
                }
            case 4:
                {
                    bool left = h.p.x > 12.5f; u = Mathf.Max(0, Sn(t * 1.35f + (left ? 0 : 3.1f))); if (busy && u > .15f) q.Son(0, Vector3.Lerp(q.Spot(Jase.Chest, V(.10f, .02f, .26f)) + q.To(.03f * Sn(t * 7), .04f * Sn(t * 9), 0), h.m.Lips + hd * V(.05f, -.015f, .055f), S(.35f, .8f, u)), hd * V(-.5f, .1f, -.9f), hd * V(-.55f, .8f, .1f), .12f, q.To(.8f, -.6f, 0)); else q.Nwa(0); break;
                }
            case 5: if (busy) { float w = Sn(t * 8); q.Son(0, q.Spot(Jase.ArmU, Vector3.zero) + q.To(.14f + .11f * w, .36f, .16f), q.To(0, .1f, 1), q.To(.35f * w, 1, 0), 0, q.To(1, -.3f, -.1f)); } else q.Nwa(0); break;
            case 6: q.Son(0, q.Spot(Jase.Head, V(.060f, .170f, .165f)), q.Turn(Jase.Head) * V(0, -1, -.15f), q.Turn(Jase.Head) * V(-1, .06f, .12f), 0, q.To(1, -.25f, .35f)); break;
            default: q.Nwa(0); break;
        }
    }

    // ── 쪽지 줍기 ── 푹 숙여 집고 일어나면서 폄. 나는 읽고 나서 뒤집어 보여 줌
    void JubJa(Saram s, Note n, Q q)
    {
        float t = s.t, d = S(t / .15f) * (1 - S(.21f, .52f, t)), r = S(.32f, .62f, t), f = s == Me ? S(1.02f, 1.22f, t) : 0, b = Sn(t * 5.3f); q.Eong(.014f * b * r, -.285f * d - .012f, -.085f * d); q.Deung(6 + 50 * d + 4 * r - 9 * f, -8 * d, 3 * f, .35f, .7f); q.Gogae(16 * d + 15 * r * (1 - f) - 3 * f, 0, -8 * f); q.Bal(0, .050f, 0, .09f * d, 0, 14, .5f); q.Kkachi(1, .050f, -.08f * d, .065f * d, 12);
    }
    void JubSon(Saram s, Note n, Q q)
    {
        float t = s.t, u = S(.19f, .52f, t), f = s == Me ? S(1.02f, 1.20f, t) : 0; var up0 = q.To(0, 0, 1); var g = W(V3(n.p, .012f)); var hd = q.Spot(Jase.Chest, V(0, -.01f, .205f)); var bo = q.Spot(Jase.Chest, V(.262f, .165f, .135f)); var c = Vector3.Lerp(Vector3.Lerp(g, hd, u) + Vector3.up * .05f * Sn(u * Mathf.PI), bo, f);
        // 글씨가 보는 쪽. 읽을 땐 나를, 보여 줄 땐 화면을
        float a = f * Mathf.PI; var no = Vector3.Slerp(Vector3.up, q.To(0, .50f, -.86f), u); var up = Vector3.Slerp(up0, q.To(0, .86f, .50f), u); if (f > 0) { var to = cam.transform.position - c; to.y *= .5f; var F = to.normalized; var r = Vector3.Cross(Vector3.up, F).normalized; no = (-F * Cs(a) - r * Sn(a) + Vector3.up * .5f * (1 - f)).normalized; up = Vector3.ProjectOnPlane(Vector3.up, no).normalized; }
        if (n.by == s) n.t.SetPositionAndRotation(c, Quaternion.LookRotation(up, no)); var side = q.To(1, 0, 0); var wr = Vector3.Lerp(side * .118f, -up * .078f - no * .012f, f);
        if (t < .19f) q.Son(0, Vector3.Lerp(q.Spot(Jase.Chest, V(.16f, -.15f, .20f)), g + q.To(.06f, .015f, 0), S(t / .15f)), Vector3.down, q.To(-.35f, -.25f, .9f), .1f, q.To(.7f, .1f, -.5f)); else q.Son(0, c + wr, Vector3.Slerp(q.To(-.55f, .25f, .8f), no, f), Vector3.Slerp(q.To(-.35f, .75f, .55f), up, f), .32f, q.To(.75f, -.75f, 0));
        if (t > .36f && f < .3f) q.Son(1, c - side * .118f, q.To(.55f, .25f, .8f), q.To(.35f, .75f, .55f), .32f, q.To(-.75f, -.75f, 0)); else q.Nwa(1);
    }

    // ── 가리키기 ── 팔이랑 검지는 마우스에 바로 붙고 윗몸은 조금 늦게 따라 돎
    Chul garY, garP; public static float garJ = 28;
    void GarikJa(Q q, float dt)
    {
        var d = L(JomAt) - V3(Me.p, Me.by); float y = Mathf.DeltaAngle(Me.yaw, Yw(new Vector2(d.x, d.z))), e = Mathf.Atan2(d.y - .85f, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg; garY.To(y, 4.2f, .55f, dt); garP.To(e, 4.2f, .55f, dt); float w = Mathf.Clamp(garY.x / 30, -1, 1); q.Eong(.035f * w, -.028f, .045f); q.Deung(13 - .25f * garP.x, garY.x * .62f + garJ, -3 * w, .25f, .65f); q.Gogae(-4, 0, 0); q.Bal(0, .055f, 0, .10f, 0, 8, .3f); q.Kkachi(1, .055f, -.12f, .030f + .015f * Mathf.Abs(w), 22); q.Pal(0, V(.30f, -.86f, -.30f), V(-.05f, -.30f, .95f));
    }
    void GarikSon(Q q) { var sh = q.Spot(Jase.ArmU + 3, Vector3.zero); var d = (JomAt - sh).normalized; q.Son(1, sh + d * .315f, Vector3.Slerp(Vector3.down, q.To(1, 0, 0), .35f), d, .96f, q.To(-.35f, -1, -.1f), .004f); q.Son(0, q.Spot(Jase.Hips, V(.165f, .055f, .05f)), q.To(-1, 0, 0), q.To(-.25f, -.35f, .9f), .3f, q.To(1, .1f, -.55f)); }

    // 가리키던 손을 뻗은 채 뛰어감
    void PpeodeoJa(Q q, Vector3 to) { Nup(q, 0, 10, 0, .02f, -.02f, 0); var sh = Ja(Me, Jase.ArmU + 3, Vector3.zero); var u = (to - sh).normalized; q.Son(1, sh + u * .30f, Vector3.Slerp(Vector3.down, q.To(1, 0, 0), .35f), u, .12f, q.To(-.35f, -1, -.1f)); }

    // ── 당기기 ── 눕히기. yo는 가는 쪽에서 오른쪽으로 튼 몸 각도, gi는 가는 쪽으로 눕는 각도, bi는 가슴을 더 튼 각도, dari는 다리를 가는 쪽으로 되돌리는 정도
    static readonly float[] Kg = { .45f, .75f, 1 }, Kb = { .30f, .65f, 1 };
    static void Nup(Q q, float yo, float gi, float bi, float hz, float hy, float dari)
    {
        var a = q.a; float r = yo * Mathf.Deg2Rad; var g = V(-Sn(r), 0, Cs(r)); var ax = Vector3.Cross(Vector3.up, g); for (int i = 0; i < 3; i++) a.q[i] = Quaternion.AngleAxis(gi * Kg[i], ax) * E(0, bi * Kb[i]) * a.q[i]; a.hip += (g * hz + Vector3.up * hy) / q.Dari0;
        if (dari > 0) { var un = E(0, -yo * dari); for (int i = 0; i < 2; i++) { var o = V(.125f * Sd(i), 0, 0); a.ankle[i] = un * (a.ankle[i] + o) - o; a.q[10 + i] = un * a.q[10 + i]; a.pole[i] = E(0, -yo * dari * .85f) * a.pole[i]; } }
    }
    // 두 손으로 어른 손을 위아래로 감싸 쥠
    void KkeulSon(Q q, Vector3 G, Vector3 u, float k) { q.Son(0, G + Vector3.up * .017f - u * .004f, V(0, -1, 0) + q.To(0, 0, -.15f), -u + Vector3.down * .06f, .72f, q.To(.35f, -1, -.25f), .006f); q.Son(1, G - Vector3.up * .017f + u * .050f, V(0, 1, 0) + q.To(0, 0, -.35f), -u + q.To(0, .05f, .10f), .72f, q.To(-.30f, -.75f, .75f), .006f); }
    // 오른손으로 어른 손을 쥠. 몸을 가는 쪽으로 틀면 왼손은 거기까지 안 닿으니 따로 놀게 둠
    void HanSon(Q q, Vector3 G, Vector3 sh) { var u = (G - sh).normalized; q.Son(0, G + Vector3.up * .010f + u * .004f, V(0, -1, 0) + q.To(0, 0, -.15f), u + Vector3.down * .06f, .74f, q.To(.30f, -1, .15f), .006f); }
    void DangSon(Q q)
    {
        HanSon(q, Na.G, q.Spot(Jase.ArmU, Vector3.zero)); float T = S(Na.T); var g = V(Na.u.x, 0, Na.u.z).normalized; var c = cam.transform.position - Me.m.Head; c.y = 0; c.Normalize(); q.Son(1, q.Spot(Jase.ArmU + 3, Vector3.zero) + Vector3.Lerp(g * .10f + c * .10f + V(0, -.21f, 0), g * .25f + V(0, .02f + .012f * Sn(q.Sec * 58) * Na.T, 0), T), Vector3.Lerp(-g, Vector3.down, T), Vector3.Lerp(c + V(0, .4f, 0), g + V(0, .15f, 0), T), Mathf.Lerp(.5f, .95f, T), Vector3.down - c * .2f);
    }
    public static float yoB = 57;
    void DangJa(Q q, float dt)
    {
        float T = Na.T, k = Na.tb.To(T, 5.2f, .5f, dt), tr = T > .5f ? Sn(q.Sec * 58) * (T - .5f) * 2.4f : 0; Nup(q, yoB, Mathf.Lerp(3, 31, k) + tr, Mathf.Lerp(20, 34, T), Mathf.Lerp(.02f, .15f, k), Mathf.Lerp(-.03f, -.105f, k), 0); q.Gogae(-4, 0, 0); float r = yoB * Mathf.Deg2Rad; var g = V(-Sn(r), 0, Cs(r)); var a = q.a; a.ankle[0] = (-g * (.09f + .05f * k) + V(.03f, 0, .02f)) / q.Dari0; a.ankle[1] = (g * (.08f + .02f * k) - V(.02f, 0, 0)) / q.Dari0; a.q[10] = E(-12 * k, -20); a.q[11] = E(0, -34); a.pole[0] = V(.2f, 0, 1).normalized; a.pole[1] = V(-.55f, 0, 1).normalized;
    }
    void SonGu(Hubo c, float T) { var Sa_ = c.m.nol.Spot(Jase.ArmU + 3, Vector3.zero); var Sk = Vector3.Lerp(Me.m.nol.Spot(Jase.ArmU, Vector3.zero), Me.m.nol.Spot(Jase.ArmU + 3, Vector3.zero), .42f); var w = Sk - Sa_; Na.u = w.normalized; Na.G = Sa_ + w * (c.pal / (c.pal + Me.pal)) + Vector3.down * .10f * (1 - T); }
    // 죄송합니다. 꾸벅
    void KkubeokJa(Q q) { float t = q.Sec, d = S(t / .16f) * (1 - S(.42f, .66f, t)); q.Eong(0, -.02f - .02f * d, -.06f * d); q.Deung(4 + 52 * d, 0, 0, .55f, .85f); q.Gogae(12 * d, 0, 0); q.Pal2(.12f, -1, .22f * d, .03f, -1, .30f * d + .1f); q.Bal(0, .03f, 0, .01f, 0, 6); q.Bal(1, .03f, 0, -.01f, 0, 6); }

    // ── 짝 자리 ── 어른은 제 길로 가고, 애는 당긴 만큼 앞으로 나가 있음. 어깨 사이가 두 팔 길이에 맞게 저절로 벌어짐
    void Jjakjari(Jjak j, float dt)
    {
        var a = j.a; var b = j.b; float T = j.T; var d = j.dir; Vector2 was = a.p; if (j.jong == 1)
        {
            b.p = j.p; b.v = d * j.v; b.yaw = Yw(d); a.p = b.p + Oreun(d) * .44f + d * .06f; a.v = Vector2.Lerp(a.v, b.v, 1 - Mathf.Exp(-dt * 12)); a.yaw = Yw(d); Noh(b); Noh(a); var A = b.m.nol.Spot(Jase.ArmU, Vector3.zero); var B = a.m.nol.Spot(Jase.ArmU + 3, Vector3.zero); j.G = Vector3.Lerp(A, B, .56f) + Wd(d) * (.09f + .04f * Sn(j.tt * 7.5f)) + Vector3.down * .30f; j.u = Vector3.down; return;
        }
        if (j.jong == 2)
        {
            b.p = j.p; b.v = d * j.v; b.yaw = Yw(d) + 6; float D2 = 1.02f + j.gyo; a.p = b.p - d * D2 + Oreun(d) * .10f; a.v = Vector2.Lerp(a.v, (a.p - was) / dt, 1 - Mathf.Exp(-dt * 12)); a.yaw = Yw(d); Noh(b); Noh(a); var A = b.m.nol.Spot(Jase.ArmU, Vector3.zero); var B = Vector3.Lerp(a.m.nol.Spot(Jase.ArmU, Vector3.zero), a.m.nol.Spot(Jase.ArmU + 3, Vector3.zero), .5f); var w2 = B - A; float f2 = w2.magnitude; j.gyo = Mathf.Clamp(j.gyo + ((b.pal + a.pal) * .97f - f2) * (1 - Mathf.Exp(-dt * 5)), -.4f, .3f); j.u = w2 / f2; j.G = A + j.u * (f2 * b.pal / (a.pal + b.pal)); return;
        }
        j.D = Mathf.Lerp(.52f, .78f, T) + j.gyo; b.p = j.p; b.v = d * j.v; b.yaw = Mathf.MoveTowardsAngle(b.yaw, Yw(d) + Mathf.Lerp(5, 13, T), 420 * dt); a.p = b.p + d * j.D; var nv = (a.p - was) / dt; a.v = Vector2.Lerp(a.v, Vector2.ClampMagnitude(nv, 4.4f), 1 - Mathf.Exp(-dt * 11)); a.yaw = Mathf.MoveTowardsAngle(a.yaw, Yw(d) + Mathf.Lerp(20, 36, T), 520 * dt); Noh(b); Noh(a);
        // 손 자리. 두 팔 길이로 만나는 데서 아래로 처진 쪽. 당기면 곧게 펴짐
        { var Sb_ = b.m.nol.Spot(Jase.ArmU + 3, Vector3.zero); var w = a.m.nol.Spot(Jase.ArmU, Vector3.zero) - Sb_; float f = w.magnitude, pa = Mathf.Lerp(.27f, .305f, T), pb = (b.pal + .03f) * Mathf.Lerp(.90f, .995f, T); j.gyo = Mathf.Clamp(j.gyo + ((pa + pb) * Mathf.Lerp(.94f, 1, T) - f) * (1 - Mathf.Exp(-dt * 11)), -.34f, .36f); j.u = w / f; float x = Mathf.Min((f * f + pb * pb - pa * pa) / (2 * f), pb), h = Mathf.Sqrt(Mathf.Max(0, pb * pb - x * x)); j.G = f > pa + pb ? Sb_ + j.u * (f * pb / (pa + pb)) : Sb_ + j.u * x + Vector3.ProjectOnPlane(Vector3.down, j.u).normalized * h; }
        if (b.sin != null) b.sin.slip = Mathf.Clamp01(j.slip);
        // 딸깍딸깍. 빠질수록 빨라짐
        if (j == Na && b.sin != null) { if (b.sin.kk > 0) { b.sin.kk = 0; Sfx.Play(ear, Ttalkkak, .22f + .55f * j.slip, .92f + .5f * j.slip); } j.ddal -= dt * Mathf.Lerp(1.4f, 7.5f, j.slip); if (j.slip > .12f && j.ddal < 0) { j.ddal = 1; Sfx.Play(ear, Ttalkkak, .12f + .40f * j.slip, .85f + .55f * j.slip); } }
        // 표정
        if (j == Na) { a.m.Pyo(T > .62f ? "him" : null); if (!j.done) a.k.a.Face(T < .3f ? 6 : 0); Eol(b, j.slip > .62f ? 3 : j.beot > 0 && T > .5f && Dap_ == 0 ? 5 : T > .55f || j.p.x < -2 ? 4 : 2); if (T > .55f && Random.value < dt * 14 * T) puffs.Dust(a.p - d * .12f, .20f + .14f * T, 1); }
        else { a.k.a.Face(j.T > .6f ? 6 : 2); if (j.jong == 0) Eol(b, j.slip > .5f ? 3 : 0); }
    }
    void Dwim(Jjak j, bool gijun = false)
    {
        if (j.st == 0) { j.st = 1; if (j == Na) j.st = 1; } j.tb.Put(j.T); j.gyo = 0; j.low = 0; j.kong = 0; if (j == Na) j.st = 1; if (j.b is Hubo h) { Nae(h); h.see = 0; } j.b.m.t.bogi = null; float ie = .30f;
        if (j.jong == 1) { Jse(j.a, "나란히", true, (q, d) => { Nup(q, 0, Mathf.Lerp(2, 9, j.T), 0, 0, -.01f, 0); var pk = Ja(j.a, Jase.ArmU + 3, Vector3.zero) + q.To(0, -.10f, -.02f); var pu = (j.G - pk).normalized; q.Son(1, j.G + q.To(.012f, 0, 0), Vector3.ProjectOnPlane(q.To(-1, 0, .3f), pu), pu + q.To(0, .1f, .25f), .6f, q.To(-.35f, -1, -.35f)); /* 손가락은 팔뚝이 간 쪽으로. 앞만 보게 했더니 손목이 직각으로 접혔음 */ j.a.m.t.bogi = Bol(j, .35f); }, null, ie); Jse(j.b, "나란히", true, (q, d) => { Nup(q, 0, Mathf.Lerp(1, 7, j.T), 0, 0, 0, 0); q.Son(0, j.G - q.To(.012f, 0, 0) * -1, q.To(1, 0, 0) * -1, q.To(.1f, -1, .25f), .6f, q.To(.5f, -.6f, -.6f)); j.b.m.t.bogi = Bol(j, .5f); }, null, ie); }
        else if (j.jong == 2) { Jse(j.a, "끌려감", true, (q, d) => { float w = Sn(j.tt * 9); Nup(q, 0, 24 + 5 * w, 0, .10f, -.06f, 0); KkeulSon(q, j.G, j.u, 1); j.a.m.t.bogi = Bol(j, .8f); }, null, ie); Jse(j.b, "끎", true, (q, d) => { float k = j.tb.To(j.T, 3, .5f, d); Nup(q, 6, Mathf.Lerp(4, 15, k), Mathf.Lerp(20, 34, k), .02f, -.02f, 1); q.Son(0, j.G, q.To(-.3f, -1, 0), j.u, .6f, q.To(.4f, -.9f, 0)); j.b.m.t.bogi = Bol(j, .4f); }, null, ie); }
        else { Jse(j.a, "끎", true, (q, d) => KkeulJa(j, q, d), null, .24f); Jse(j.b, "끌림", true, (q, d) => KkeullimJa(j, q, d), null, ie); }
        Jjakjari(j, .001f);
    }
    // 볼 데. 가는 쪽이랑 화면 사이. k가 클수록 화면
    Vector3 Bol(Jjak j, float k) { var h = j.a.m.Head; var c = cam.transform.position - h; return h + Wd(j.dir) * (1 - k) * 3 + c.normalized * k * 3; }

    void KkeulJa(Jjak j, Q q, float dt)
    {
        float T = j.T, yo = Mathf.DeltaAngle(Yw(j.dir), j.a.yaw), k = Mathf.Lerp(T, j.tb.x, .35f), w = Sn(j.tt * 47) * Mathf.Clamp01((T - .8f) * 5) * .8f; Nup(q, yo, Mathf.Lerp(7, 43, k) + w, Mathf.Lerp(36, 66, T) - yo, Mathf.Lerp(.01f, .18f, k), Mathf.Lerp(-.01f, -.085f, k), .85f); HanSon(q, j.G, Ja(j.a, Jase.ArmU, Vector3.zero));
        // 남은 손. 살살 갈 땐 뛰는 대로 휘젓고, 세게 끌 땐 앞으로 뻗어 허공을 긁음
        if (T > .50f) { float h = Sn(j.tt * 15), c = Cs(j.tt * 15); var ap = Wd(j.dir); q.Son(1, Ja(j.a, Jase.ArmU + 3, Vector3.zero) + ap * (.235f + .05f * h) + V(0, .015f + .075f * c, 0), Vector3.down, ap + V(0, .15f - .25f * h, 0), .35f + .3f * Mathf.Clamp01(-h), V(0, -1, 0) - ap * .3f); } else q.Nwa(1);
        // 안 따라오면 돌아보고, 당길 땐 앞이랑 화면 사이를 봄
        j.g1 = Mathf.MoveTowards(j.g1, T < .22f && !j.done ? 1 : 0, dt * 2.2f); j.a.m.t.bogi = j.g1 > .75f ? j.b.m.Head : Bol(j, .62f);
    }
    void KkeullimJa(Jjak j, Q q, float dt)
    {
        bool ha = j.b.n == "할아버지"; float k = j.tb.To(j.T, 2.7f, .38f, dt), yo = Mathf.DeltaAngle(Yw(j.dir), j.b.yaw), wo = Mathf.Clamp01((j.slip - .35f) / .5f); Nup(q, yo, Mathf.Lerp(8, 32, k) + (ha ? 9 : 0), Mathf.Lerp(12, 32, k), Mathf.Lerp(-.02f, -.06f, k), Mathf.Lerp(-.015f, -.065f, k) - (ha ? .035f : 0), .6f); for (int i = 4; i < 7; i++) q.a.q[i] = E(0, 0, 15) * q.a.q[i]; q.Son(1, j.G, V(0, -1, 0) + q.To(.25f, 0, 0), (j.G - Ja(j.b, Jase.ArmU + 3, Vector3.zero)).normalized, .55f, q.To(-.35f, -1, .1f));
        // 발을 콩콩 디뎌 신발을 도로 신음
        if (j.ppok > 0) { j.ppok = Mathf.Max(0, j.ppok - dt / .13f); q.a.ankle[0].y += .10f * Sn(j.ppok * Mathf.PI); q.a.hip.y += .03f * Sn(j.ppok * Mathf.PI); }
        // 남은 손. 세게 끌리면 모자를 붙잡음. 할아버지는 허리를 짚음
        if (ha) q.Son(0, Ja(j.b, Jase.Spine, V(.06f, -.02f, -.135f)), Do(j.b, Jase.Spine) * V(0, 0, 1), Do(j.b, Jase.Spine) * V(-.9f, -.3f, 0), .15f, q.To(1, .1f, -.5f));
        else { if (k > .60f) j.moja = .9f; else j.moja -= dt; if (j.moja > 0 && j == Na && (Dap_ == 0 || Dap_ == 3)) MojaSon(j, q); else q.Nwa(0); }
        j.b.m.t.bogi = ha ? Bol(j, .35f) : j.T < .3f ? Vector3.Lerp(j.a.m.Head, cam.transform.position, .5f) : cam.transform.position + Vector3.up * .30f;
    }
    // 모자가 날아갈까 봐 정수리를 손바닥으로 누름. 손가락은 머리 위로 넘어가고 팔꿈치는 옆으로 벌어짐. 얼굴은 안 가림
    public static float mjX = .055f, mjY = .360f, mjZ = .035f; Vector3 mojaP; Quaternion mojaQ; bool mojaOn; float mojaW; Transform[] mojaPal;
    void MojaSon(Jjak j, Q q) { mojaP = Ja(j.b, Jase.Head, Vector3.zero); mojaQ = Do(j.b, Jase.Head); mojaOn = true; q.Son(0, mojaP + mojaQ * V(mjX, mjY + (Dap_ == 3 ? .012f : 0) + .005f * Sn(j.tt * 15), mjZ), mojaQ * V(-.16f, -.98f, -.06f), mojaQ * V(-.92f, .16f, .34f), .10f, mojaQ * V(1, .15f, 0)); }
    // 뛰는 몸에 얹은 손은 머리를 한 장 늦게 따라가서 머리에 파묻힘. 뼈가 다 놓인 다음 지금 머리에 맞춰 팔을 다시 뻗음
    void MojaMat(Jjak j)
    {
        mojaW = Mathf.MoveTowards(mojaW, mojaOn ? 1 : 0, Time.deltaTime * 11); if (!mojaOn) return; mojaOn = false; if (mojaPal == null || !mojaPal[0] || !mojaPal[0].IsChildOf(j.b.f.transform)) { var l = j.b.f.GetComponentsInChildren<Transform>(true); mojaPal = new[] { "ArmUL", "ArmLL", "HandL" }.Select(n => l.First(x => x.name == n)).ToArray(); }
        var u = mojaPal[0]; var f = mojaPal[1]; var h = mojaPal[2]; var q = j.b.m.nol; float w = S(mojaW); var R = q.Turn(Jase.Head) * Quaternion.Inverse(mojaQ); Vector3 a = u.position, b = f.position, c = h.position, to = Vector3.Lerp(c, q.Spot(Jase.Head, Vector3.zero) + R * (c - mojaP), w) - a; var hq = Quaternion.Slerp(Quaternion.identity, R, w) * h.rotation;
        float A = (b - a).magnitude, C = (c - b).magnitude, L = Mathf.Clamp(to.magnitude, Mathf.Abs(A - C) + .02f, (A + C) * .998f), x = Mathf.Clamp((A * A + L * L - C * C) / (2 * A * L), -1, 1); var e = to.normalized; var pl = Vector3.ProjectOnPlane(b - a, e).normalized; u.rotation = Quaternion.FromToRotation(b - a, e * (A * x) + pl * (A * Mathf.Sqrt(1 - x * x))) * u.rotation; f.rotation = Quaternion.FromToRotation(h.position - f.position, a + e * L - f.position) * f.rotation; h.rotation = hq;
    }
    void Kongkong(Jjak j) { if (j == Na) { Sfx.Play(ear, Kkeum_, .55f, 1 + .12f * (1 - j.slip)); Rumble(.25f, .03f); } var f = j.b.p; puffs.Dust(f, .18f, 3); if (j.b.sin != null) j.b.sin.heel.v -= 160; }

    // ── 신발 벗겨짐 ── 섰다가, 깽깽이로 돌아가서, 신고, 도로 뛰어옴
    const float Ga = .24f, Gb = .90f, Gc = 1.30f;
    void Sinnal(Jjak j)
    {
        var s = j.b.sin; j.st = 2; j.g = 0; j.swim = false; j.ppok = 0; var d = j.dir; var c = L(cam.transform.position); var to = new Vector2(c.x, c.z) - j.b.p; j.to = j.b.p - d * .92f + Oreun(d) * .76f; j.f0 = j.b.p; j.yaw0 = j.b.yaw; var f = (to.normalized * .92f - d * .30f).normalized; j.yaw1 = Yw(f); j.f1 = j.to - Oreun(f) * .10f + f * .015f; j.f2 = j.a.p + d * .30f; if (s == null) return; s.off = true; s.t = 0; s.tong = 0; s.a = s.sin[0].position; s.q0 = s.sin[0].rotation; s.b = W(V3(j.to, 0)); s.q1 = Quaternion.Euler(0, j.yaw1 + 6.9f, 0); s.slip = 0; s.heel.Put(0);
    }
    void Sinneun(Jjak j, float dt)
    {
        j.g += dt; float g = j.g; var a = j.a; var b = j.b; j.T = Mathf.MoveTowards(j.T, 0, dt * 6); j.raw = 0; if (j.swim)
        {
            // 숨차서, 허리 아파서 잠깐 섬
            j.v = Mathf.MoveTowards(j.v, 0, dt * 7); j.p += j.dir * j.v * dt; b.p = j.p; b.v = j.dir * j.v; Noh(b); a.v = Vector2.MoveTowards(a.v, Vector2.zero, dt * 9); a.p += a.v * dt; if (g > .12f && j.jong == 0) { a.yaw = Mathf.MoveTowardsAngle(a.yaw, Yw(Dorabom(j, 46)), 620 * dt); Dongdong(j); } Noh(a); if (g > 1.55f && !j.gida) { j.swim = false; j.slip = 0; j.v = .8f; Eol(b, 0); Dwim2(j); } return;
        }
        // 애는 몇 걸음 더 가서 제자리에서 발을 구름
        Gagi(a, j.f2, 2.6f, dt, Yw(Dorabom(j, 46))); Dongdong(j); float hop; Vector2 p; if (g < Ga) { p = j.f0 + j.dir * .20f * S(g / Ga); b.y = 0; b.yaw = Mathf.LerpAngle(j.yaw0, j.yaw1, .25f * S(g / Ga)); }
        else if (g < Gb) { float u = (g - Ga) / (Gb - Ga) * 3; int n = Mathf.Min(2, (int)u); hop = u - n; float k = (n + S(.12f, .88f, hop)) / 3; p = Vector2.Lerp(j.f0 + j.dir * .20f, j.f1, k); b.y = .085f * Mathf.Max(0, Sn(Mathf.Clamp01((hop - .10f) / .80f) * Mathf.PI)); b.yaw = Mathf.LerpAngle(j.yaw0, j.yaw1, .25f + .75f * S(k * 1.6f)); if (n != j.dan) { j.dan = n; Sfx.Play(ear, "tok", .22f * Near(a.k), .8f); puffs.Dust(p, .16f, 2); } }
        else if (g < Gc) { p = j.f1; b.y = 0; b.yaw = j.yaw1; if (b.sin.off && g > Gb + .20f) { b.sin.off = false; b.sin.slip = .30f; b.sin.heel.Put(8); } if (!b.sin.off) b.sin.slip = Mathf.MoveTowards(b.sin.slip, 0, dt * 3); int n = g > Gb + .25f ? g > Gb + .35f ? 5 : 4 : 3; if (n != j.dan) { j.dan = n; if (n > 3) { Sfx.Play(ear, Kkeum_, .6f * Near(a.k), n == 4 ? 1 : 1.15f); puffs.Dust(p, .2f, 4); if (j == Na) Rumble(.3f, .04f); } } }
        else
        {
            // 도로 뛰어와서 손을 내밂
            b.y = 0; b.sin.slip = 0; Jse(b, "되돌아", true, (q, d) => { Nup(q, 0, 8, 0, 0, 0, 0); q.Son(1, Ja(b, Jase.Chest, V(-.12f, .02f, .40f)), q.To(.3f, -1, 0), q.To(.1f, 0, 1), .1f, q.To(-.6f, -.8f, 0)); b.m.t.bogi = cam.transform.position + Vector3.up * .2f; }, null, .2f); if (j == Na) Eol(b, 5); bool w = Gagi(b, a.p - j.dir * .62f, 3.9f, dt, Yw(j.dir), 20); if (w || g > Gc + 1.2f || (a.p - b.p).magnitude < .74f) { j.p = b.p; j.slip = 0; j.v = Mathf.Max(1.1f, b.v.magnitude * .6f); j.raw = 0; j.T = 0; j.tt = 0; Dwim2(j); if (j == Na) { Snd("chak", .3f, 1.1f); Thud(.03f); } } return;
        }
        b.p = p; b.v = Vector2.zero; Noh(b);
    }
    void Dwim2(Jjak j) { j.st = 1; j.b.y = 0; Dwim(j); }
    void KkaengJa(Jjak j, Q q, float dt)
    {
        float g = j.g; if (g < Gb)
        {
            float u = Mathf.Max(0, (g - Ga) / (Gb - Ga) * 3), hop = u - Mathf.Floor(u), air = g < Ga ? 0 : Mathf.Max(0, Sn(Mathf.Clamp01((hop - .10f) / .80f) * Mathf.PI)), sq = g < Ga ? S(g / Ga) * .6f : 1 - air, k = S(g / .16f), fl = Sn(g * 21); q.nul = .05f * air - .05f * sq * k; q.Eong(-.035f * k, -.075f * sq * k, .01f); q.Deung(10 + 9 * sq, 0, -7 * k + 3 * fl); q.Gogae(-2, 0, 5 * k); q.Bal(1, -.055f * k, 0, 0, 26 * air, 6, .15f); q.Bal(0, .01f, .235f * k, .02f + .05f * air, 24, 4, .55f); q.Pal(0, V(.86f, -.10f + .30f * air, .18f), V(.62f, .55f + .3f * air, .25f), k); q.Pal(1, V(-.86f, -.05f + .30f * air, .10f), V(-.66f, .50f + .3f * air, .20f), k); j.b.m.t.bogi = g < Ga * .8f ? cam.transform.position : W(V3(j.to, .02f)) * .22f + (cam.transform.position + Vector3.up * .25f) * .78f;
        }
        else
        {
            float t = g - Gb, d = S(t / .13f) * (1 - S(.24f, .38f, t)), st = Mathf.Max(0, Sn(Mathf.Clamp01((t - .19f) / .08f) * Mathf.PI)) + Mathf.Max(0, Sn(Mathf.Clamp01((t - .29f) / .09f) * Mathf.PI)); q.Eong(-.02f, -.21f * d - .01f, -.10f * d + .02f); q.Deung(6 + 58 * d, 6 * d, 0, .45f, .75f); q.Gogae(8 * d, 0, 0); q.Bal(1, .0f, 0, -.05f, 0, 8, .3f); q.Bal(0, 0, .11f * (1 - S(t / .17f)) + .09f * st, 0, 10 * st, 4, .35f); j.b.m.t.bogi = t < .26f ? j.b.sin.sin[0].position : cam.transform.position;
        }
    }
    void KkaengSon(Jjak j, Q q)
    {
        float t = j.g - Gb; if (t > .02f && t < .30f) { var f = j.b.sin.sin[0]; q.Son(0, f.position + f.rotation * V(.045f, .075f, -.055f), f.rotation * V(-.6f, -.8f, .2f), f.rotation * V(-.2f, -.9f, .45f), .35f, q.To(.8f, 0, -.4f)); } else q.Nwa(0); q.Nwa(1);
    }
    // 기다리는 애가 돌아설 쪽. 어른 쪽인데 화면에서 max도 넘게는 안 돌아섬
    Vector2 Dorabom(Jjak j, float max) { var c = L(cam.transform.position); var a = (new Vector2(c.x, c.z) - j.a.p).normalized; return Dol(a, -Mathf.Clamp(Vector2.SignedAngle(a, (j.b.p - j.a.p).normalized), -max, max)); }
    const float Dong = 4.4f;      // 발 구르는 빠르기(초에 몇 번)
    void Dongdong(Jjak j) { int n = (int)(j.a.m.nol.Sec * Dong); if (n == j.bal) return; j.bal = n; if (n < 1) return; Sfx.Play(ear, "step", .34f * Near(j.a.k), .95f + .1f * (n % 2)); puffs.Dust(j.a.p, .10f, 1); }
    // 빨리 신으라고 발을 구르며 손짓
    void GidarJa(Jjak j, Q q, float dt)
    {
        float t = q.Sec * Dong, w = Sn(t * Mathf.PI), v = Mathf.Clamp01(j.a.v.magnitude / 1.2f), k = S(q.Sec / .16f) * (1 - v * .6f), b = Mathf.Abs(w); q.Eong(.018f * w * k, -.040f + .050f * b * k, 0); q.Deung(9 - 5 * b, 5 * w, 3 * w); q.Gogae(-4, 0, -6 * w); for (int i = 0; i < 2; i++) { float l = Mathf.Max(0, Sn(t * Mathf.PI + i * Mathf.PI)); q.Bal(i, .045f, .175f * l * k, .055f * l, 20 * l, 12, .3f); } q.Pal(1, V(-.40f, -.86f, .10f), V(-.10f, .10f, .95f)); j.a.m.t.bogi = j.a.m.Head + Wd(Dorabom(j, 40)) * 2 + Vector3.down * .12f; if (j.a.k != null) j.a.k.a.Face(6);
    }
    void GidarSon(Jjak j, Q q) { float w = .5f - .5f * Cs(q.Sec * 13); var sh = q.Spot(Jase.ArmU, Vector3.zero); q.Son(0, sh + q.To(.13f, .20f - .13f * w, .20f + .02f * w), q.To(-.1f, -.8f + .5f * w, 1 - w), q.To(-.05f, 1 - 1.3f * w, .55f + .5f * w), .12f, q.To(1, -.4f, -.2f)); }
    // 덕배가 하는 걸 서서 봄
    void BomJa(Q q, Jjak j) { float t = q.Sec; q.Eong(.012f * Sn(t * 2.4f), -.018f, 0); q.Deung(5, 0, 2 * Sn(t * 2.4f)); q.Gogae(-3, 0, 3 * Sn(t * 1.7f)); q.Bal(0, .04f, 0, .02f, 0, 10); q.Bal(1, .04f, 0, -.02f, 0, 12); Me.m.t.bogi = Vector3.Lerp(j.a.m.Head, cam.transform.position, .25f); }
    // 딴 애가 멀뚱히 서서 봄
    void MeolJa(Jjak j, Q q) { float t = q.Sec + j.i * 1.9f, b = Mathf.Abs(Sn(t * 4.2f)); q.Eong(.012f * Sn(t * 2.1f), -.02f + .022f * b, 0); q.Deung(4, 0, 2 * Sn(t * 2.1f)); q.Gogae(-4, 0, 4 * Sn(t * 1.3f)); q.Bal(0, .04f, 0, .02f, 0, 10); q.Bal(1, .04f, 0, -.02f, 0, 12); j.a.m.t.bogi = j.st == 0 ? Me.m.Head : j.b.m.Head; }

    // ── 숨차기 ── 무릎 짚고 헉헉. 할아버지는 허리를 두드림
    void SumJa(Saram s, Q q)
    {
        float t = q.Sec, k = S(t / .28f), b = Sn(t * 7.6f); if (s.n == "할아버지") { q.Eong(0, -.05f, .02f); q.Deung(20 - 14 * k + 3 * b, 0, 3); q.Gogae(-10 * k, 0, 0); q.Bal(0, .03f, 0, .04f, 0, 14); q.Bal(1, .03f, 0, -.03f, 0, 14); return; }
        q.Eong(0, (-.085f - .010f * b) * k, -.13f * k); q.Deung(6 + (54 + 3.4f * b) * k, 0, 0, .62f, .84f); q.Gogae((14 - 4 * b) * k, 0, 0); q.Bal(0, .065f * k, 0, .03f, 0, 14, .35f); q.Bal(1, .065f * k, 0, -.02f, 0, 14, .35f); q.Pal2(.34f, -.92f, .20f, -.10f, -1, .05f, k);
    }
    void SumSon(Saram s, Q q)
    {
        if (s.n == "할아버지") { float w = Mathf.Max(0, Sn(q.Sec * 11)); q.Son(0, q.Spot(Jase.Spine, V(.055f, -.02f, -.135f - .06f * w)), q.Turn(Jase.Spine) * V(0, 0, 1), q.Turn(Jase.Spine) * V(-.9f, -.3f, 0), .9f, q.To(1, .1f, -.5f)); q.Son(1, q.Spot(Jase.Spine, V(-.075f, -.03f, -.125f)), q.Turn(Jase.Spine) * V(0, 0, 1), q.Turn(Jase.Spine) * V(.9f, -.3f, 0), .15f, q.To(-1, .1f, -.5f)); return; }
        if (q.Sec < .06f || s.bp == null) return; for (int i = 0; i < 2; i++) q.Son(i, Ja(s, 10 + i, V(.012f * Sd(i), .050f, .066f)), q.To(0, -.45f, -1), q.To(-.42f * Sd(i), -.86f, .20f), .22f, q.To(.95f * Sd(i), .25f, -.1f));
    }
    void Meomchum_(Jjak j, float dt)
    {
        var a = j.a; var b = j.b; if (j.g == 0) { j.T = 0; b.v = Vector2.zero; b.y = 0; if (j.jong == 1) b.m.Baksu(); else Jse(b, "숨", false, (q, d) => SumJa(b, q), (q, d) => SumSon(b, q), .3f); if (j.jong == 1) b.jse = "손뼉"; if (j != Na) { a.v = Vector2.zero; if (j.jong == 2) { a.m.Jim(); a.jse = "시무룩"; } else { a.m.Igim(.2f * j.i); a.jse = "만세"; } } b.m.t.bogi = null; }
        j.g += dt; b.yaw = Mathf.MoveTowardsAngle(b.yaw, Yw(j.dir) + (j == Na ? 22 : 60), dt * 200); Noh(b); if (j == Na) b.m.t.bogi = cam.transform.position + Vector3.up * .15f; if (j != Na) { a.yaw = Mathf.MoveTowardsAngle(a.yaw, Yw(new Vector2(-.3f, 1)), dt * 260); Noh(a); a.m.t.bogi = null; }
    }

    // 도장 찍으러 가기 전에 팔을 내려 둠. 안 내리면 바뀐 화면에 만세가 남음
    void Naerim(Note n) { var h = Me.m.nol; var t = Quaternion.Inverse(h.Turn(Jase.Hand)); var p = t * (n.t.position - h.Spot(Jase.Hand, Vector3.zero)); var r = t * n.t.rotation; Jse(Me, "내림", false, (q, d) => NaerimJa(q), (q, d) => { if (n.t.gameObject.activeSelf) n.t.SetPositionAndRotation(q.Spot(Jase.Hand, p), q.Turn(Jase.Hand) * r); }, .14f); }
    void NaerimJa(Q q) { float b = Sn(q.Sec * 9); q.Eong(0, -.012f, 0); q.Deung(4 + b, 0, 0); q.Gogae(-2, 0, 0); q.Bal(0, .02f, 0, .01f, 0, 10); q.Bal(1, .02f, 0, -.01f, 0, 10); q.Pal2(.13f, -1, .04f, .05f, -1, .22f); }
    // ── 보여 주기 ── 선생님한테 쪽지를 내밂
    void BoyeoJa(Q q) { float t = q.Sec, k = S(t / .2f), b = Mathf.Abs(Sn(t * 6.5f)); q.Eong(.01f, -.02f + .014f * b, .02f); q.Deung(4 + 5 * k, 10 * k, 0); q.Gogae(-9 * k, 0, 4 * Sn(t * 6.5f)); q.Bal(0, .04f, 0, .05f, 0, 10); q.Kkachi(1, .04f, -.04f, .03f * b, 12); }
    void BoyeoSon(Q q, Note n)
    {
        var c = q.Spot(Jase.Chest, V(.13f, .20f, .30f)); var F = (q.To(0, 0, 1) * .75f + (cam.transform.position - c).normalized * .55f).normalized; var up = Vector3.ProjectOnPlane(Vector3.up, F).normalized; n.t.SetPositionAndRotation(c, Quaternion.LookRotation(up, F)); q.Son(0, c - up * .075f - F * .012f, F, up, .32f, q.To(.7f, -.8f, 0)); q.Son(1, q.Spot(Jase.Chest, V(-.17f, .02f, .15f)) , q.To(1, .3f, 0), q.To(.1f, .5f, .8f), .8f, q.To(-.7f, -.8f, -.2f));
    }
}
