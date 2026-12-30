using System.Collections;
using UnityEngine;
using Q = Ttwigi.TamNol;

// 애마다 다른 몸짓(docs/말투.md 성격표. 2026-12-30 사용자: 각자 캐릭터성에 맞는 행동). NolMom에 얹어서 씀
// Igim 이겼을 때, Jim 졌을 때, Gidarim 차례를 기다릴 때, Eung 응원할 때. si는 옆 애랑 박자가 안 겹치게 주는 숫자
// 다 같이 하는 만세, 손뼉은 NolPo. 한 줄로 세워 보기는 -pan 몸짓
public static class NolSeong
{
    static float Sd(int i) => i == 0 ? 1 : -1; static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float Sn(float x) => Mathf.Sin(x); static float Ab(float x) => Mathf.Abs(Mathf.Sin(x)); static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // ── 손 놓는 자리 ── 그 뼈가 움직인 만큼 따라감. 오른손 기준으로 적고 왼손은 뒤집음
    static void Dae(Q q, int i, int bone, Vector3 at, Vector3 na, Vector3 son, float jwi, Vector3 elbow) { float s = Sd(i); var r = q.Turn(bone); Vector3 M(Vector3 v) => V(v.x * s, v.y, v.z); q.Son(i, q.Spot(bone, M(at) * q.Me.lossyScale.y), r * M(na), r * M(son), jwi, q.Me.rotation * M(elbow), 0, bone); }
    static void Heori(Q q, int i) => Dae(q, i, Jase.Hips, V(.158f, .080f, .030f), V(-1, -.15f, .10f), V(-.25f, -.35f, .90f), .35f, V(1, .15f, -.55f));
    static void Paljjang(Q q) { Dae(q, 0, Jase.Chest, V(-.070f, .015f, .150f), V(.1f, -.1f, -1), V(-1, .12f, .05f), .35f, V(1.1f, -1, .2f)); Dae(q, 1, Jase.Chest, V(-.040f, -.035f, .172f), V(.1f, -.1f, -1), V(-1, .10f, .05f), .35f, V(1.1f, -1, .2f)); }
    static void Ipgarim(Q q, int i) => Dae(q, i, Jase.Head, V(.014f, .046f, .175f), V(-.1f, 0, -1), V(-.60f, .75f, 0), .15f, V(1, -.7f, .2f));
    static void Baejapgi(Q q, int i, float y = .035f, float x = -.005f) => Dae(q, i, Jase.Spine, V(x, y, .145f), V(0, 0, -1), V(-1, .05f, .05f), .15f, V(1.1f, -1, -.2f));
    static void Sonnapal(Q q, int i) => Dae(q, i, Jase.Head, V(.074f, .056f, .165f), V(-1, 0, -.30f), V(-.10f, .60f, .75f), .12f, V(1, -.6f, .1f));
    // 손은 있는 자리 그대로 두고 쥐거나 손바닥만 돌림
    static void Jumeok(Q q, int i) { int b = Jase.Hand + Jase.Side * i; var r = q.Turn(b); q.Son(i, q.Spot(b, V(0, -.045f, 0)), r * V(-Sd(i), 0, 0), r * V(0, -1, 0), 1); } static void Jumeok(Q q) { Jumeok(q, 0); Jumeok(q, 1); }
    static void Badak(Q q, int i, Vector3 na, Vector3 son, float jwi = 0) { int b = Jase.Hand + Jase.Side * i; float s = Sd(i); q.Son(i, q.Spot(b, V(0, -.045f, 0)), q.Me.rotation * V(na.x * s, na.y, na.z), q.Me.rotation * V(son.x * s, son.y, son.z), jwi); }
    // 이 자세를 sec초 한 다음에 이어서. 그 사이에 딴 자세로 바뀌었으면 그만둠
    static void Daeum(NolMom m, float sec, System.Action f) { var n = m.nol; var j = n.jja; IEnumerator Go() { yield return new WaitForSeconds(sec); if (m && m.on && m.nol == n && n.jja == j) f(); } m.StartCoroutine(Go()); }
    static void Seo_(Q q, float wide = .045f, float out_ = 12) { q.Bal(0, wide, 0, .02f, 0, out_); q.Bal(1, wide, 0, -.02f, 0, out_ + 3); }

    // ── 옛 놀이에 붙이기 ── 배우(Acting)로 움직이던 애를 그 자리에서 이 몸으로 바꿔 끼고 이김이나 짐을 시킴. yaw를 주면 그쪽으로 돌아섬. 놀이를 치울 때 Geodwo
    static readonly System.Collections.Generic.List<(NolMom m, Quaternion q)> mo = new System.Collections.Generic.List<(NolMom, Quaternion)>();
    public static NolMom Kkeut(Acting a, bool igim, float si = 0, float? yaw = null)
    {
        if (!a || !a.folk) return null; var t = a.folk.transform; var m = a.folk.GetComponent<NolMom>(); if (!m || !m.on) { var q = t.rotation; m = NolMom.On(a.folk); mo.Add((m, q)); } if (yaw is float y) t.rotation = Quaternion.Euler(0, y, 0); if (igim) m.Igim(si); else m.Jim(si); return m;
    }
    public static void Geodwo() { foreach (var (m, q) in mo) if (m) { m.Off(); m.transform.rotation = q; } mo.Clear(); }
    public static bool Itda(Acting a) { foreach (var (m, _) in mo) if (m && m.f == a.folk) return true; return false; }

    // ── 이김 ──
    public static void Igim(this NolMom m, float si = 0)
    {
        m.Pyo(null); float yaw = m.transform.eulerAngles.y; var p0 = m.transform.position; m.Eol(2); switch (m.who)
        {
            // 덕배. 허리에 손 얹고 배 내밀고 껄껄
            case "deok": m.Jja((q, dt) => { float t = q.Sec + si, k = S(q.Sec / .24f), h = Ab(t * 10.5f) * (.45f + .55f * S(Sn(t * 1.7f) * 2 + .6f)); q.Eong(0, (-.010f + .014f * h) * k, .040f * k); q.Deung((-10 - 3 * h) * k, 7 * Sn(t * 1.3f) * k, 0, .5f, .8f); q.Gogae((-15 + 7 * h) * k, 10 * Sn(t * 1.3f) * k, 0); q.Bal(0, .075f, 0, .01f, 0, 20); q.Bal(1, .075f, 0, -.01f, 0, 22); q.Pal2(.80f, -.58f, -.18f, -.62f, -.62f, .48f, k); }, (q, dt) => { Heori(q, 0); Heori(q, 1); }, .16f); break;
            // 현우. 안경 올리고, 뒷짐 지고 끄덕끄덕
            case "hyun": m.Eol(0); m.Jja((q, dt) => { float t = q.Sec, a = S(t / .22f) * S((1.0f - t) / .20f), n = t > 1.05f ? S((t - 1.05f) / .2f) * Mathf.Max(0, Sn((t - 1.05f) * 7.6f)) * (Mathf.Repeat(t - 1.05f, 2.5f) < .83f ? 1 : 0) : 0; q.Eong(.015f * Sn(t * 1.1f), -.012f, .01f); q.Deung(2 - 4 * a + 3 * n, 0, 0); q.Gogae(3 - 9 * a + 15 * n, 5 * Sn(t * .8f), 4 * Sn(t * 1.1f)); Seo_(q, .035f); }, (q, dt) => { if (q.Sec < .82f) { float u = q.Sec > .42f && q.Sec < .62f ? .012f : 0; Dae(q, 0, Jase.Head, V(.022f, .056f + u, .188f), V(-.15f, 0, -1), V(-.35f, .92f, 0), .62f, V(1, -.8f, .1f)); q.Nwa(1); } else if (q.Sec < 1.0f) q.Nwa(0); else q.Dwitjim(); }, .18f); Daeum(m, 1.0f, () => { }); break;
            // 지혜. 손뼉 치면서 통통
            case "eun": m.Baksu(si, .16f); break;
            // 보라. 주먹을 끌어당기며 한 발 나섬. 두 번 하고 턱 들고 섬
            case "bora": m.Eol(6); m.Jja((q, dt) =>
            {
                const float T = .78f; float t = q.Sec, u = Mathf.Min(t, T * 2 - .01f); int n = Mathf.FloorToInt(u / T); u = u / T - n; float up = S(u / .24f) * (1 - S((u - .28f) / .10f)), dn = S((u - .28f) / .10f), sh = Mathf.Exp(-Mathf.Max(0, u - .38f) * 14) * Sn(u * 60) * dn; q.nul = .035f * up - .03f * dn * Mathf.Exp(-Mathf.Max(0, u - .34f) * 9);
                q.Eong(0, .012f * up - .055f * dn, .05f * dn); q.Deung(-7 * up + 9 * dn + 2 * sh, -16 * up + 12 * dn, 0); q.Gogae(-6 * up - 5 * dn + 2 * sh, 6 * up, 0); q.Bal(0, .05f, 0, .12f, 0, 10); q.Bal(1, .06f, 0, -.09f, 0, 24);
                q.Pal(0, Vector3.Lerp(V(.36f, .30f, .80f), V(.26f, -.95f, -.24f), dn), Vector3.Lerp(V(.02f, .97f, .20f), V(-.05f, .46f + .05f * sh, .88f), dn), S(t / .12f)); q.Pal(1, V(-.30f, -.93f, -.10f), V(-.02f, .10f, 1), S(t / .15f));
            }, (q, dt) => Jumeok(q), .12f); Daeum(m, 1.56f, () => { m.Eol(2); m.Jja((q, dt) => { float t = q.Sec; q.Eong(.030f, -.014f, .01f); q.Deung(-6, 9 * Sn(t * 1.2f), 3); q.Gogae(-10, 12 * Sn(t * 1.2f), 0); q.Bal(0, .05f, 0, .05f, 0, 12); q.Bal(1, .07f, 0, -.03f, 0, 26); }, (q, dt) => { Heori(q, 0); q.Nwa(1); }, .26f); }); break;
            // 동수. 뭘 이겼는지 몰라서 머리 긁적, 그러다 헤벌쭉
            case "dong": m.Eol(0); m.Pyo("meong", 1.7f); m.Jja((q, dt) => { float t = q.Sec, k = S(t / .35f), b = S((t - 1.7f) / .3f); q.Eong(.024f, -.016f + .010f * b * Ab(t * 5), 0); q.Deung(5 * k, 9 * Sn(t * 1.0f), 0); q.Gogae((5 - 8 * b) * k, 14 * Sn(t * 1.0f + .4f), (14 - 6 * b) * k); q.Bal(0, .06f, 0, .02f, 0, 18); q.Bal(1, .06f, 0, -.01f, 0, 20); q.Pal(1, V(-.20f, -1, .06f), V(-.06f, -1, .22f), k); }, (q, dt) => { float w = Sn(q.Sec * 15) * S(q.Sec / .3f); q.Son(0, q.Spot(Jase.Head, V(.094f + .010f * w, .190f + .012f * w, -.040f)), q.Turn(Jase.Head) * V(-.75f, -.55f, .1f), q.Turn(Jase.Head) * V(-.55f, .75f, -.25f), .30f, q.To(1, .25f, .1f)); }, .3f); Daeum(m, 1.7f, () => m.Eol(2)); break;
            // 덕순. 두 손 들고 폴짝폴짝 한 바퀴
            case "soon": m.Jja((q, dt) =>
            {
                const float T = .40f; float t = q.Sec, f = t / T; int n = Mathf.FloorToInt(f); float u = f - n, a = Mathf.Clamp01((u - .28f) / .72f), y = 4 * a * (1 - a), sq = u < .28f ? Sn(u / .28f * Mathf.PI) : 0, k = S(t / .12f); int r = n % 8; q.Me.rotation = Quaternion.Euler(0, yaw + (r < 4 ? 90 * (r + S(a)) : 0), 0);
                q.nul = (.05f * y * (a < .5f ? 1 : .3f) - .06f * sq) * k; q.Eong(0, (.15f * y - .08f * sq) * k, 0); q.Deung(4 + 8 * sq - 8 * y, 0, 5 * (n % 2 == 0 ? 1 : -1) * y); q.Gogae(-10 * y + 4 * sq, 0, 9 * (n % 2 == 0 ? 1 : -1)); for (int i = 0; i < 2; i++) { float s = Sd(i), w = .18f * Sn(t * 27 + i); q.Bal(i, .04f, .15f * y * k + (i == n % 2 ? .07f * y : 0), -.05f * y * (i == n % 2 ? 1 : 0), 42 * y, 12, .35f); q.Pal(i, V((.55f + .25f * sq) * s, .85f - .6f * sq, .08f), V((.25f + w) * s, .95f, .05f), k); }
            }, null, .12f); break;
            // 민재. 팔짱 끼고 다 안다는 듯이 끄덕
            case "min": m.Jja((q, dt) => { float t = q.Sec, k = S(t / .3f), n = Mathf.Max(0, Sn((t - .4f) * 4.6f)) * S((t - .4f) / .2f); q.Eong(.030f * k, -.014f, 0); q.Deung((-5 + 3 * n) * k, -8 * k, -2 * k); q.Gogae((-7 + 15 * n) * k, 10 * k, 0); q.Bal(0, .05f, 0, .06f, 0, 20); q.Bal(1, .05f, 0, -.02f, 0, 12); q.Pal2(.42f, -.85f, .30f, -.85f, .25f, .45f, k); }, (q, dt) => Paljjang(q), .22f); break;
            // 유나. 입 가리고 웃느라 몸이 꺾임
            case "yun": m.Jja((q, dt) => { float t = q.Sec + si, k = S(q.Sec / .25f), w = Ab(t * 11), g = .5f + .5f * Sn(t * 1.9f); q.Eong(-.015f, (-.030f - .035f * g + .012f * w) * k, -.04f * k); q.Deung((13 + 19 * g + 3 * w) * k, 9 * Sn(t * 1.3f), 0, .45f, .75f); q.Gogae((6 + 6 * g + 5 * w) * k, 0, 9 * Sn(t * 1.6f)); q.Bal(0, .03f, 0, .03f, 0, 2, .05f); q.Bal(1, .03f, .05f * S(Sn(t * 3.8f) * 3 - 1.6f), -.02f, 20 * S(Sn(t * 3.8f) * 3 - 1.6f), 2, .05f); }, (q, dt) => { Ipgarim(q, 0); Baejapgi(q, 1); }, .2f); break;
            // 철민. 두 팔 벌리고 비행기처럼 빙글
            case "chul": { float a0 = -yaw * Mathf.Deg2Rad; const float R = .16f; m.Jja((q, dt) => { float t = q.Sec, k = S(t / .22f), a = a0 + 4.6f * t - 4.6f * .10f * (1 - Mathf.Exp(-t * 10)); q.Dongjak_("Jog_Fwd_Loop", Mathf.Repeat(t * 1.9f + si, 1), false, k, .3f); q.Deung(17 * k, 0, 17 * k); q.Gogae(-6 * k, 0, 8 * k); q.Pal(0, V(.95f, .32f, -.10f), V(.95f, .30f, -.05f), k); q.Pal(1, V(-.95f, -.30f, -.10f), V(-.95f, -.26f, -.05f), k); q.Me.SetPositionAndRotation(p0 + V(Mathf.Cos(a) - Mathf.Cos(a0), 0, Mathf.Sin(a) - Mathf.Sin(a0)) * R, Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0)); }, null, .16f); break; }
            // 나. 진짜 이겼나 두리번거리다가 만세
            default: m.Eol(3); m.Jja((q, dt) => { float t = q.Sec, e = S(t / .12f), d = Sn(t * 8.4f); q.nul = .03f * e * (1 - S((t - .1f) / .2f)); q.Eong(0, -.022f * e, -.012f * e); q.Deung(-4 * e, 13 * d * e, 0); q.Gogae(-4 * e, 30 * d * e, 0); Seo_(q); q.Pal2(.46f, -.84f, .20f, .12f, .46f, .86f, e); }, (q, dt) => Jumeok(q), .12f); Daeum(m, .78f, () => { m.Eol(2); m.Manse(si); }); break;
        }
    }

    // ── 짐 ──
    public static void Jim(this NolMom m, float si = 0)
    {
        m.Pyo(null); float yaw = m.transform.eulerAngles.y; m.Eol(4); switch (m.who)
        {
            // 덕배. 두 팔을 엇갈렸다 쫙 벌리며 무효. 그러고는 허리에 손
            case "deok": m.Eol(5); m.Jja((q, dt) => { const float T = .56f; float t = q.Sec, u = Mathf.Repeat(t / T, 1), k = S(t / .14f), w = u < .34f ? 1 - S(u / .30f) : S((u - .34f) / .28f); q.Eong(0, -.030f + .018f * w, .03f); q.Deung(9 - 7 * w, 5 * Sn(t * 5.6f), 0); q.Gogae(2 - 5 * w, 17 * Sn(t * 11.2f), 0); q.Bal(0, .065f, 0, .04f, 0, 18); q.Bal(1, .065f, 0, -.03f, 0, 20); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Pal(i, V((.10f + .62f * w) * s, -.60f + .12f * w, .68f - .22f * w), V((-.78f + 1.62f * w) * s, .10f, .60f), k); } }, (q, dt) => { Badak(q, 0, V(0, -1, .15f), V(-.2f, .05f, 1)); Badak(q, 1, V(0, -1, .15f), V(-.2f, .05f, 1)); }, .12f);
                Daeum(m, 1.72f, () => m.Jja((q, dt) => { float t = q.Sec, j = Ab(t * 6.2f) * S(Sn(t * 2.1f) * 3 + 1); q.Eong(-.02f, -.016f, .02f); q.Deung(6 + 2 * j, 10, 0); q.Gogae(-3 + 5 * j, -8, 0); q.Bal(0, .06f, 0, .05f, 0, 16); q.Bal(1, .06f, 0, -.02f, 0, 22); q.Pal(0, V(.30f, -.66f, .68f), V(-.05f, -.30f + .34f * j, .95f)); }, (q, dt) => { Badak(q, 0, V(-.5f, -.85f, 0), V(-.05f, -.2f, 1), .5f); Heori(q, 1); }, .24f)); break;
            // 현우. 고개 갸웃하고 손가락으로 셈
            case "hyun": m.Eol(0); m.Pyo("meong", 1.2f); m.Jja((q, dt) => { float t = q.Sec, k = S(t / .3f), n = S((t - 1.3f) / .3f); q.Eong(-.02f, -.014f, 0); q.Deung((7 + 4 * n) * k, 0, 0); q.Gogae((8 + 18 * n) * k, -6 * n, (15 - 7 * n) * k); Seo_(q, .03f); q.Pal(1, V(-.24f, -.90f, .36f), V(.42f, .20f, .88f), S((t - 1.0f) / .3f)); }, (q, dt) =>
                { if (q.Sec < 1.0f) return; Badak(q, 1, V(-.1f, .92f, -.35f), V(-.45f, .25f, .85f)); float t = q.Sec - 1.0f, w = Mathf.Max(0, Sn(t * 8.2f)); q.Son(0, q.Spot(Jase.Hand + Jase.Side, V(0, -.045f, 0)) + q.To(.012f * (Mathf.FloorToInt(t * 1.3f) % 4) - .012f, .062f + .035f * w, -.012f), q.To(-.2f, -1, .1f), q.To(-.55f, -.45f, .70f), .62f, q.To(1, -.8f, 0)); }, .3f); break;
            // 지혜. 손사래 치고, 몇 대 몇인지 허공에 셈
            case "eun": m.Jja((q, dt) => { float t = q.Sec, k = S(t / .2f), w = Sn(t * 17), c = S((t - 1.25f) / .25f), n = Mathf.Max(0, Sn((t - 1.4f) * 7.2f)) * c; q.Eong(.028f, -.014f, 0); q.Deung(3 - 5 * (1 - c), 0, 2); q.Gogae(2 - 6 * c, 15 * Sn(t * 8.6f) * (1 - c) + 8 * c, 5); q.Bal(0, .03f, 0, .04f, 0, 6); q.Bal(1, .03f, 0, -.02f, 0, 16); q.Pal(0, Vector3.Lerp(V(.40f, -.72f, .56f), V(.32f, -.66f, .68f), c), Vector3.Lerp(V(.05f + .44f * w, .86f, .44f), V(-.05f, .82f - .45f * n, .58f), c), k); }, (q, dt) => { float c = S((q.Sec - 1.25f) / .25f); Badak(q, 0, Vector3.Lerp(V(0, .1f, 1), V(-.8f, -.2f, .5f), c), Vector3.Lerp(V(.2f * Sn(q.Sec * 17), 1, .1f), V(-.05f, .8f, .5f), c), .55f * c); Heori(q, 1); }, .16f); break;
            // 보라. 발 쾅쾅 구르고, 팔짱 끼고 홱 돌아섬
            case "bora": m.Eol(5); m.Jja((q, dt) => { const float T = .25f; float t = q.Sec; int n = Mathf.FloorToInt(t / T); float u = t / T - n, up = Sn(Mathf.Clamp01(u * 1.3f) * Mathf.PI), hit = u > .77f ? 1 - (u - .77f) / .23f : 0; int i = n % 2; q.Eong(-.02f * Sd(i), -.020f - .030f * hit, 0); q.Deung(9 + 3 * hit, 8 * Sd(i) * up, 0); q.Gogae(1 + 6 * hit, 0, 5 * Sd(i)); for (int j = 0; j < 2; j++) q.Bal(j, .05f, j == i ? .17f * up : 0, j == i ? .05f * up : 0, j == i ? 10 * up : 0, 10); q.Pal2(.36f, -.92f, -.16f, .20f, -.78f, .58f, S(t / .12f)); }, (q, dt) => Jumeok(q), .1f);
                Daeum(m, 1.5f, () => m.Jja((q, dt) => { float t = q.Sec, k = S(t / .30f), n = Mathf.Max(0, Sn(t * 9)) * S(t / .6f); q.Me.rotation = Quaternion.Euler(0, yaw - 66 * k, 0); q.Eong(.03f, -.014f, 0); q.Deung(-3, 0, 2); q.Gogae(-9, -10 * k, 0); q.Bal(0, .05f, 0, .07f, -15 * n, 14); q.Bal(1, .04f, 0, -.02f, 0, 14); q.Pal2(.42f, -.85f, .30f, -.85f, .25f, .45f, k); }, (q, dt) => Paljjang(q), .2f)); break;
            // 동수. 그 자리에 털썩 앉아서 배 문질문질
            case "dong": m.Pyo("meong"); m.Jja((q, dt) => { float t = q.Sec, f = Mathf.Clamp01((t - .10f) / .32f), b = t > .42f ? Mathf.Exp(-(t - .42f) * 9) * Ab((t - .42f) * 15) : 0; f *= f; q.nul = -.05f * b; q.Eong(0, -.418f * f + .035f * b, -.11f * f); q.Deung(10 * f + 9 * b + 1.5f * Sn(t * 1.8f), 0, 2 * Sn(t * 1.1f)); q.Gogae(9 * f + 10 * b, 5 * Sn(t * .8f), 7 * f); q.Bal(0, .10f, -.030f * f + .05f * b, .285f * f, -64 * f, 24, .5f); q.Bal(1, .11f, -.030f * f + .04f * b, .265f * f, -60 * f, 28, .5f); q.Pal(1, V(-.34f, -.90f, .05f), V(-.16f, -.88f, .40f), f); }, (q, dt) => { if (q.Sec < .55f) { q.Nwa(0); return; } float w = q.Sec * 5; Baejapgi(q, 0, .072f + .024f * Mathf.Cos(w), .000f + .030f * Sn(w)); }, .12f); break;
            // 덕순. 돌아서서 눈 비비며 훌쩍
            case "soon": m.Pyo("ul"); m.Jja((q, dt) => { float t = q.Sec, k = S((t - .25f) / .45f), w = Mathf.Pow(Ab(t * 3.6f), 3); q.Me.rotation = Quaternion.Euler(0, yaw + 118 * k, 0); q.Eong(0, -.022f - .010f * w, -.012f); q.Deung(12 + 4 * w, 0, 0); q.Gogae(19 - 5 * w, 0, 4 * Sn(t * 1.5f)); float st = k > 0 && k < 1 ? Ab(t * 14) * .04f : 0; q.Bal(0, .02f, st, .01f, 0, 0); q.Bal(1, .02f, .04f - st > .02f && k > 0 && k < 1 ? .03f : 0, -.01f, 0, 0); }, (q, dt) => { float w = Sn(q.Sec * 13) * .008f; for (int i = 0; i < 2; i++) Dae(q, i, Jase.Head, V(.052f + (i == 0 ? w : -w), .108f, .172f), V(-.1f, -.1f, -1), V(-.55f, .80f, 0), .92f, V(1, -.9f, .1f)); }, .25f); break;
            // 민재. 목덜미 긁적이며 딴 데 봄
            case "min": m.Eol(0); m.Jja((q, dt) => { float t = q.Sec, k = S(t / .35f); q.Eong(-.028f * k, -.014f, 0); q.Deung(6 * k, 8 * k, -2 * k); q.Gogae((3 + 5 * Sn(t * .9f)) * k, 24 * k, -7 * k); q.Bal(0, .04f, .006f, .07f + .025f * Sn(t * 4.6f), 12, 8); q.Bal(1, .04f, 0, -.02f, 0, 14); q.Pal(0, V(.20f, -1, .02f), V(.05f, -1, .18f), k); }, (q, dt) => { float w = Sn(q.Sec * 17) * S(q.Sec / .3f); q.Son(1, q.Spot(Jase.Head, V(-.060f - .010f * w, .040f + .010f * w, -.122f)), q.Turn(Jase.Head) * V(.35f, .1f, .9f), q.Turn(Jase.Head) * V(.85f, .35f, .1f), .28f, q.To(-1, .30f, .1f)); }, .3f); break;
            // 유나. 주저앉아서 입 가리고 무릎 탁탁 치며 웃음
            case "yun": m.Eol(2); m.Jja((q, dt) => { float t = q.Sec, f = S(t / .38f), w = Ab(t * 10.5f); q.Eong(0, (-.285f - .014f * w) * f, -.055f * f); q.Deung((37 + 5 * w) * f, 6 * Sn(t * 1.7f), 0, .5f, .8f); q.Gogae((9 + 8 * w) * f - 14 * f * S(Sn(t * 1.4f) * 3 - 1.4f), 0, 8 * Sn(t * 1.7f)); q.Kkachi(0, .055f, .03f, .055f * f, 20); q.Kkachi(1, .055f, -.02f, .055f * f, 20); }, (q, dt) => { Ipgarim(q, 0); if (q.Sec < .3f) { Baejapgi(q, 1, .045f); return; } float h = Mathf.Max(0, Sn(q.Sec * 13)) * S(Sn(q.Sec * 1.4f) * 3 + 2); var kn = q.Mureup(1); q.Son(1, kn + q.To(-.006f, .040f + .085f * h, .006f), q.To(0, -1, -.15f), q.To(.10f, -.10f, 1), .1f, q.To(-1, .1f, -.3f)); }, .2f); break;
            // 철민. 두 팔 휘젓다가 벌렁 뒤로 넘어가고, 꼴까닥
            case "chul": m.Pyo("aya"); m.Jja((q, dt) =>
            {
                const float F0 = .42f, F1 = .80f; float t = q.Sec, a = S(t / .16f), f = Mathf.Clamp01((t - F0) / (F1 - F0)), b = t > F1 ? Mathf.Exp(-(t - F1) * 7.5f) * Ab((t - F1) * 13) : 0, d = S((t - 1.75f) / .14f), kick = Sn(Mathf.Clamp01((t - 1.45f) / .32f) * Mathf.PI); f *= f; q.nul = -.04f * b; float low = Mathf.Lerp(.35f, 1, f), mid = Mathf.Lerp(.68f, 1, f);
                q.Eong(.012f * Sn(t * 17) * a * (1 - f), -.022f * a * (1 - f) - .418f * f + .045f * b, .02f * a * (1 - f) - .20f * f); q.Deung((-15 * a * (1 - f) + 4 * Sn(t * 15) * (1 - f)) - 86 * f + 9 * b, 0, 0, low, mid); q.Gogae(-12 * a * (1 - f) - 82 * f + 22 * b, 30 * d, 0);
                for (int i = 0; i < 2; i++) { float s = Sd(i), z = t * 15 + i * 2.2f; q.Bal(i, Mathf.Lerp(.05f, .105f, f), -.030f * f + .15f * b + (i == 0 ? .12f * kick : 0), .242f * f - (i == 0 ? .05f * kick : 0), -72 * f, 11 + 16 * f, .35f); var u0 = V(.80f * s, .35f + .55f * Sn(z), .30f * Mathf.Cos(z)); var u1 = V(.93f * s, -.14f, -.32f); var f1 = V(.80f * s, -.06f, -.60f); q.Pal(i, Vector3.Lerp(u0, u1, f), Vector3.Lerp(u0 + V(0, .3f, .1f), f1, f), a); }
            }, null, .12f); Daeum(m, 1.75f, () => { m.Pyo(null); m.Eol(1); }); break;
            // 나. 고개를 푹 떨궜다가 뒤통수 긁적
            default: m.Simuruk(si, .3f); Daeum(m, 1.25f, () => { m.Eol(0); m.Geukjeok(si); }); break;
        }
    }

    // ── 기다림 ── 차례를 기다리거나 구경할 때
    public static void Gidarim(this NolMom m, float si = 0)
    {
        switch (m.who)
        {
            // 덕배. 한 손 허리, 가끔 삿대질하며 훈수
            case "deok": m.Jja((q, dt) => { float t = q.Sec + si, h = S(Sn(t * 1.25f) * 4 - 2), j = Ab(t * 6.5f) * h; q.Eong(.026f, -.014f, .02f * h); q.Deung(3 + 5 * h, -6 * h, 0); q.Gogae(-3 + 4 * j, 6 * Sn(t * .6f), 0); q.Bal(0, .055f, 0, .05f, 0, 16); q.Bal(1, .055f, 0, -.02f, 0, 20); q.Pal(0, Vector3.Lerp(V(.22f, -.97f, .05f), V(.30f, -.45f, .82f), h), Vector3.Lerp(V(.05f, -.95f, .25f), V(-.02f, .16f + .22f * j, .98f), h)); }, (q, dt) => { if (Sn((q.Sec + si) * 1.25f) > .5f) Badak(q, 0, V(-.6f, -.8f, 0), V(-.05f, .1f, 1), .5f); else q.Nwa(0); Heori(q, 1); }); break;
            // 현우. 뒷짐 지고 목 빼고 봄
            case "hyun": m.Jja((q, dt) => { float t = q.Sec + si; q.Eong(.014f * Sn(t * .7f), -.012f, -.01f); q.Deung(9 + 1.5f * Sn(t * 1.6f), 0, 0); q.Gogae(-5, 9 * Sn(t * .55f), 7 * Sn(t * .8f)); Seo_(q, .03f); }, (q, dt) => q.Dwitjim()); break;
            // 지혜. 뒷짐 지고 뒤꿈치 까닥까닥
            case "eun": m.Jja((q, dt) => { float t = q.Sec + si, u = .5f + .5f * Sn(t * 4.2f); u *= u; q.Eong(0, -.010f + .050f * u, .012f * u); q.Deung(1 - 3 * u, 6 * Sn(t * .7f), 0); q.Gogae(-2, 10 * Sn(t * .7f), 5 * Sn(t * 1.05f)); q.Kkachi(0, .02f, .01f, .055f * u, 4); q.Kkachi(1, .02f, -.01f, .055f * u, 4); }, (q, dt) => q.Dwitjim()); break;
            // 보라. 팔짱 끼고 발끝 탁탁
            case "bora": m.Jja((q, dt) => { float t = q.Sec + si, n = Mathf.Max(0, Sn(t * 11)); q.Eong(-.028f, -.014f, 0); q.Deung(-2, 0, -2); q.Gogae(-4, 7 * Sn(t * .8f), 6); q.Bal(0, .05f, 0, .08f, -17 * n, 16); q.Bal(1, .04f, 0, -.02f, 0, 12); q.Pal2(.42f, -.85f, .30f, -.85f, .25f, .45f); }, (q, dt) => Paljjang(q)); break;
            // 동수. 쪼그려 앉아서 턱 괴고 있음
            case "dong": m.Jja((q, dt) => { float t = q.Sec + si, k = S(q.Sec / .5f); q.Eong(0, -.300f * k, -.075f * k); q.Deung((25 + 1.5f * Sn(t * 1.4f)) * k, 0, 0, .5f, .8f); q.Gogae((-1 + 2 * Sn(t * .9f)) * k, 6 * Sn(t * .5f), 5 * k); q.Bal(0, .075f, 0, .03f, 0, 24, .5f); q.Bal(1, .075f, 0, .0f, 0, 26, .5f); }, (q, dt) => { for (int i = 0; i < 2; i++) Dae(q, i, Jase.Head, V(.088f, -.006f, .092f), V(-.55f, .80f, -.1f), V(-.05f, .45f, -.9f), .1f, V(.5f, -1, .5f)); }, .4f); break;
            // 덕순. 한 손 번쩍 들고 폴짝
            case "soon": m.Jja((q, dt) => { float t = q.Sec + si, c = Mathf.Repeat(t, 1.7f), a = Mathf.Clamp01((c - .16f) / .34f), y = c < .5f ? 4 * a * (1 - a) : 0, sq = c < .16f ? Sn(c / .16f * Mathf.PI) : 0; q.Eong(.01f, .10f * y - .05f * sq, 0); q.Deung(2 + 5 * sq - 4 * y, 0, 3); q.Gogae(-7, 8 * Sn(t * 1.1f), 4); for (int i = 0; i < 2; i++) q.Bal(i, .03f, .10f * y, .01f * Sd(i), 34 * y, 6); q.Pal(0, V(.28f, .95f, .10f), V(.05f + .16f * Sn(t * 9), 1, .05f)); q.Pal(1, V(-.22f, -.97f, .06f), V(-.1f, -.95f, .25f)); }); break;
            // 민재. 한 손 허리, 먼 데 봄
            case "min": m.Jja((q, dt) => { float t = q.Sec + si; q.Eong(.032f, -.016f, 0); q.Deung(0, 4 * Sn(t * .5f), 3); q.Gogae(-6 + 3 * Sn(t * .7f), 26 * Sn(t * .42f), -3); q.Bal(0, .04f, 0, .01f, 0, 10); q.Bal(1, .06f, 0, .05f, 0, 26); }, (q, dt) => { Heori(q, 0); q.Nwa(1); }); break;
            // 유나. 입 가리고 키득
            case "yun": m.Jja((q, dt) => { float t = q.Sec + si, g = S(Sn(t * 1.5f) * 3 - .8f), w = Ab(t * 12) * g; q.Eong(-.018f, -.014f - .020f * g + .008f * w, 0); q.Deung(4 + 11 * g + 2 * w, 7 * Sn(t * .8f), 0); q.Gogae(3 + 6 * g + 3 * w, 9 * Sn(t * .8f), 7 * g); Seo_(q, .022f, 4); }, (q, dt) => { Ipgarim(q, 0); Baejapgi(q, 1, .02f); }); break;
            // 철민. 제자리에서 통통 튀며 주먹질
            case "chul": m.Jja((q, dt) => { float t = q.Sec + si, b = Ab(t * 8.4f); int n = Mathf.FloorToInt(t * 3.1f); float u = t * 3.1f - n, p = n % 5 == 4 ? 0 : S(u / .28f) * (1 - S((u - .38f) / .4f)); int i = n % 2; q.Eong(0, -.030f + .028f * b, .02f * p); q.Deung(8, (i == 0 ? -15 : 15) * p, 0); q.Gogae(-3, 0, 0); q.Kkachi(0, .045f, -.05f, .030f * b, 14); q.Kkachi(1, .045f, .06f, .030f * b, 6); for (int j = 0; j < 2; j++) { float s = Sd(j), z = j == i ? p : 0; q.Pal(j, Vector3.Lerp(V(.36f * s, -.88f, .30f), V(.05f * s, -.12f, 1), z), Vector3.Lerp(V(-.12f * s, .72f, .68f), V(-.10f * s, .05f, 1), z)); } }, (q, dt) => Jumeok(q)); break;
            // 나. 발끝으로 바닥 긁기
            default: m.Jja((q, dt) => { float t = q.Sec + si, w = Sn(t * 5.0f); q.Eong(-.030f, -.016f, 0); q.Deung(7, 5 * w, -2); q.Gogae(15 + 5 * Sn(t * .7f), 9 * Sn(t * .7f), 0); q.Bal(0, .035f, .010f + .008f * Mathf.Cos(t * 5.0f), .055f + .055f * w, 16, 6); q.Bal(1, .03f, 0, -.01f, 0, 14); q.Pal(0, V(.18f, -1, -.05f * w), V(.05f, -1, .18f)); q.Pal(1, V(-.18f, -1, .08f * w), V(-.05f, -1, .2f)); }); break;
        }
    }

    // ── 응원 ──
    public static void Eung(this NolMom m, float si = 0)
    {
        switch (m.who)
        {
            // 덕배. 한 팔을 머리 위에서 빙빙
            case "deok": m.Jja((q, dt) => { float t = q.Sec + si, w = t * 13, h = Ab(t * 6.5f); q.Eong(.012f * Sn(t * 6.5f), -.026f + .026f * h, 0); q.Deung(2, -5, 3 * Sn(t * 6.5f)); q.Gogae(-8 + 3 * h, 0, 4 * Sn(t * 6.5f)); q.Bal(0, .065f, 0, .03f, 0, 18); q.Bal(1, .065f, 0, -.03f, 0, 20); q.Pal(0, V(.42f + .10f * Mathf.Cos(w), .82f, .22f + .10f * Sn(w)), V(.45f * Mathf.Cos(w), .85f, .45f * Sn(w))); }, (q, dt) => { Jumeok(q, 0); Heori(q, 1); }, .22f); break;
            // 현우. 한 손만 입에 대고 소리침
            case "hyun": m.Jja((q, dt) => { float t = q.Sec + si, h = S(Sn(t * 3.3f) * 3); q.Eong(0, -.014f - .010f * h, .02f * h); q.Deung(3 + 7 * h, 6, 0); q.Gogae(-4 - 6 * h, -6, 0); Seo_(q, .04f); }, (q, dt) => { Sonnapal(q, 0); q.Nwa(1); }, .24f); break;
            // 지혜. 손뼉
            case "eun": m.Baksu(si); break;
            // 보라. 두 주먹을 번갈아 내지름
            case "bora": m.Jja((q, dt) => { float t = q.Sec + si, w = Sn(t * 11), h = Mathf.Abs(w); q.Eong(0, -.030f + .030f * h, 0); q.Deung(6 - 4 * h, 10 * w, 0); q.Gogae(-7, -4 * w, 0); q.Kkachi(0, .045f, .03f, .035f * h); q.Kkachi(1, .045f, -.03f, .035f * h); for (int i = 0; i < 2; i++) { float s = Sd(i), z = Mathf.Max(0, w * s); q.Pal(i, V(.42f * s, -.30f + 1.1f * z, .55f - .2f * z), V(.06f * s, .85f + .15f * z, .45f - .4f * z)); } }, (q, dt) => Jumeok(q), .2f); break;
            // 동수. 두 팔 들고 느릿느릿 좌우로
            case "dong": m.Jja((q, dt) => { float t = q.Sec + si, w = Sn(t * 3.1f); q.Eong(.040f * w, -.018f, 0); q.Deung(0, 0, -7 * w); q.Gogae(-4, 0, -6 * w); q.Bal(0, .07f, 0, .01f, 0, 18); q.Bal(1, .07f, 0, -.01f, 0, 18); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Pal(i, V(.36f * s + .35f * w, .90f, .10f), V(.05f * s + .50f * w, .95f, .05f)); } }, null, .3f); break;
            // 덕순. 폴짝폴짝 뛰면서 두 손 흔들기
            case "soon": m.Manse(si, .10f, .2f); break;
            // 민재. 머리 위로 손뼉
            case "min": { float was = 0; m.Jja((q, dt) => { float t = q.Sec + si, b = Ab(t * 8); q.Eong(0, -.018f + .016f * b, 0); q.Deung(-2, 0, 3 * Sn(t * 4)); q.Gogae(-7, 0, 4 * Sn(t * 4)); Seo_(q); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Pal(i, V((.42f + .30f * b) * s, .86f, .22f), V((-.45f + .75f * b) * s, .92f, .10f)); } }, (q, dt) => { float w = Sn((q.Sec + si) * 8); for (int i = 0; i < 2; i++) Badak(q, i, V(-1, 0, 0), V(-.05f, 1, .1f)); if (w * was < 0 && q.Sec > .3f) Sfx.Play(m.Ear, "clap", .08f, Random.Range(.9f, 1.05f)); was = w; }, .24f); break; }
            // 유나. 웃으면서 두 주먹 콩콩
            case "yun": m.Jja((q, dt) => { float t = q.Sec + si, w = Sn(t * 13); q.Eong(0, -.028f + .018f * Mathf.Abs(w), 0); q.Deung(9 + 4 * Mathf.Abs(w), 0, 5 * Sn(t * 2)); q.Gogae(-3, 0, 9 * Sn(t * 2)); Seo_(q, .025f, 4); for (int i = 0; i < 2; i++) { float s = Sd(i), z = w * s; q.Pal(i, V(.30f * s, -.72f, .60f), V(-.12f * s, .42f + .42f * z, .85f)); } }, (q, dt) => Jumeok(q), .2f); break;
            // 철민. 로켓 주먹
            case "chul": m.Jja((q, dt) => { const float T = .52f; float t = q.Sec + si; int n = Mathf.FloorToInt(t / T); float u = t / T - n, a = Mathf.Clamp01((u - .30f) / .60f), y = 4 * a * (1 - a), sq = u < .30f ? Sn(u / .30f * Mathf.PI) : 0; int i = n % 2; q.nul = .05f * y - .05f * sq; q.Eong(0, .13f * y - .075f * sq, 0); q.Deung(8 * sq - 5 * y, (i == 0 ? -10 : 10) * y, 0); q.Gogae(-14 * y, 0, 0); for (int j = 0; j < 2; j++) { float s = Sd(j), z = j == i ? S(u / .4f) : 0; q.Bal(j, .05f, .13f * y + (j == i ? 0 : .06f * y), -.04f * y, 36 * y, 12, .3f); q.Pal(j, Vector3.Lerp(V(.40f * s, -.86f, .20f), V(.10f * s, 1, .06f), z), Vector3.Lerp(V(-.05f * s, .55f, .80f), V(0, 1, .02f), z)); } }, (q, dt) => Jumeok(q), .16f); break;
            // 나. 두 손 입에 대고 소리침
            default: m.Jja((q, dt) => { float t = q.Sec + si, h = S(Sn(t * 4.2f) * 3); q.nul = .015f * h; q.Eong(0, -.016f + .012f * h, .015f * h); q.Deung(1 + 7 * h, 6 * Sn(t * 1.1f), 0); q.Gogae(-4 - 7 * h, 0, 0); q.Kkachi(0, .04f, .02f, .030f * h); q.Kkachi(1, .04f, -.02f, .030f * h); }, (q, dt) => { Sonnapal(q, 0); Sonnapal(q, 1); }, .24f); break;
        }
    }

#if MAKCHA_TEST
    // 시험. 애들 열을 한 줄로 세워 놓고 이김, 짐, 기다림, 응원을 차례로. 자리는 운동장 트랙 위
    public class Bogi : Thing, ISiheom
    {
        public string Dan { get; set; } = ""; public Toucher boy; static readonly string[] L = { "boy", "deok", "hyun", "eun", "bora", "dong", "soon", "min", "yun", "chul" }; public static int only = -1;      // 이 애만 크게. -1이면 앞 다섯, -2면 뒤 다섯. -jeong "NolSeong+Bogi.only=3"
        public override Vector3 Mark => transform.position; public override float Far(Vector3 w) => 99;
        public void Siheom(float skill, float t, ref Vector2 mv, ref bool press) { }
        public override IEnumerator Use(Toucher t)
        {
            var c = t.cam; var all = new System.Collections.Generic.List<NolMom>(); var o = new Vector3(0, t.transform.position.y, -5.5f); for (int i = 0; i < L.Length; i++) foreach (var f in Object.FindObjectsByType<FolkAnim>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (f.name == L[i] || i == 0 && f == t.body) { f.gameObject.SetActive(true); foreach (var b in f.GetComponentsInChildren<MonoBehaviour>()) if (b is Buri) b.enabled = false; var m = NolMom.On(f); m.Put(o + V((i - 4.5f) * .86f, 0, 0), 180); all.Add(m); break; }
            c.still = c.shooting = true; foreach (var f in Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) if (!all.Exists(x => x.f == f)) f.gameObject.SetActive(false); float cx = only >= 0 ? (only - 4.5f) * .86f : only == -1 ? -2.15f : 2.15f; var p0 = o + (only >= 0 ? V(cx + .5f, 1.05f, -2.5f) : V(cx, 1.05f, -4.6f)); var l0 = o + V(cx, .60f, 0); c.shot = new Pose(p0, Quaternion.LookRotation(l0 - p0)); c.shotFov = only >= 0 ? 34 : 30; c.Cut(); yield return new WaitForSeconds(.3f);
            foreach (var (n, g, s) in new (string, System.Action<NolMom, float>, float)[] { ("이김", Igim, 3.4f), ("짐", Jim, 3.6f), ("기다림", Gidarim, 3.2f), ("응원", Eung, 2.8f) }) { foreach (var m in all) { m.Pyo(null); m.Eol(0); m.Put(o + V((System.Array.IndexOf(L, m.who == L[0] ? L[0] : m.who) - 4.5f) * .86f, 0, 0), 180); m.Seo(); } yield return new WaitForSeconds(.35f); Dan = n; for (int i = 0; i < all.Count; i++) { if (n == "응원") all[i].Eol(2); g(all[i], i * .23f); } yield return new WaitForSeconds(s); }
            Dan = "끝"; foreach (var m in all) m.Off(); c.still = c.shooting = false;
        }
    }
#endif
}
