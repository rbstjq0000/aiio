#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네에서 번쩍 칼(물건 50). 문방구 종이 뽑기 4등. 두 자루가 한 벌이라 한 자루는 친구한테 줌
//   왼쪽 단추를 누른 채 휙 그은 쪽으로 벰(왼쪽, 오른쪽, 내려치기). 톡 누르면 번갈아 벰
//   오른쪽 단추를 누르고 있으면 막기. 마우스를 민 쪽(왼쪽, 오른쪽, 위)으로 칼이 가고, 칼이 오는 쪽이랑 맞으면 쨍 하고 튕겨 냄. 튕긴 애는 잠깐 빔
//   불빛이 목숨. 맞을 때마다 어두워지다가 세 번째에 꺼지고 엉덩방아
// 맞혔나는 휘두른 쪽 화면에서 재고, 막았나는 맞는 쪽 컴퓨터가 정해서 모두한테 알림
// 편지 95 칼 모양(폄, 불, 무슨 짓), 96 벴음(맞는 사람한테), 97 어떻게 됐나(모두한테)
public partial class Iyagi
{
    enum Kt { Seo, Jeot, Hwi, Geo, Mak, Twi, Mat }      // 서기, 젖히기, 휘두르기, 거두기, 막기, 튕김, 맞음
    class Kal1 { public Baeu b; public Gong1 o; public KalMo k; public Kt st; public int dir, n = 3; public float t, w, ap, hoe, makW, geu, makK = 9, y; public bool kyeo; public Vector2 mak = Vector2.up; public readonly HashSet<object> ma = new HashSet<object>(); public Transform son; public Quaternion q; public Vector3 p; public bool fresh = true; public float Twi = .58f; }
    // 사람이 만든 동작 셋. 젖히는 데까지, 휘두르는 데까지, 거두는 동작이랑 거기서 쓸 데
    static readonly (string a, float c0, float c1, float c2, string b, float b0, float b1)[] KalP = { ("Sword_Regular_A", .02f, .175f, .31f, "Sword_Regular_A_Rec", .20f, .86f), ("Sword_Regular_B", .04f, .175f, .31f, "Sword_Regular_B_Rec", .10f, .86f), ("Sword_Attack", .10f, .33f, .52f, "Sword_Attack", .60f, 1.36f) };
    const float KalT1 = .20f, KalT2 = .13f, KalT3 = .42f, KalMeol = 1.28f, KalGak = 15; readonly Hwik[] kalHw = { new Hwik(), new Hwik(), new Hwik(), new Hwik() }; static readonly Vector2[] KalJjok = { Vector2.left, Vector2.right, Vector2.down, Vector2.up }; bool kalNul, kalGeu, kalMakN; float kalNulT, kalBoT; int kalBeon, kalF; string kalWas = "";
#if MAKCHA_TEST
    public static int kalBotB = -1; public static Vector2? kalBotM;      // 시험 손. 벨 쪽, 막을 쪽
#endif
    static bool KalNae(Baeu b) => b == me || NamId(b) < 0;      // 이 컴퓨터가 움직이는 사람인가
    Kal1 KalOf(Baeu b) { foreach (var o in gongDa) if (o.deun == b && b && o.dl != null && o.dl.k) { var s = o.dl.ks; if (s == null || s.b != b) s = o.dl.ks = new Kal1 { b = b, o = o, k = o.dl.k, son = Ppyeo_(b, "HandL") }; return s; } return null; }
    void KalGa(Kal1 s, Kt st) { s.st = st; s.t = 0; if (st == Kt.Hwi || st == Kt.Jeot) s.ma.Clear(); s.geu = 14; }
    void KalKyeo(Kal1 s, bool on) { if (s.kyeo == on) return; s.kyeo = on; s.geu = 14; s.n = 3; KalGa(s, Kt.Seo); if (!on) { s.mak = Vector2.up; Sfx.Play(s.b.ear, "clack", .28f, .8f); return; } Sfx.Play(s.b.ear, "clack", .42f, 1.5f); StartCoroutine(After(.07f, () => { if (s.b) Sfx.Play(s.b.ear, "clack", .36f, 1.8f); })); }
    void KalBegi(Kal1 s, int dir) { if (!s.kyeo) { KalKyeo(s, true); return; } if (!(s.st is Kt.Seo or Kt.Mak || s.st == Kt.Geo && s.t > .10f)) return; s.dir = dir; KalGa(s, Kt.Jeot); }
    static int KalMakJjok(Kal1 s) => s.mak.y > Mathf.Abs(s.mak.x) * .9f ? 2 : s.mak.x < -.25f ? 0 : s.mak.x > .25f ? 1 : 2;

    // ── 내 손 ──
    void KalSon(Gong1 o, float dt)
    {
        var s = KalOf(me); if (s == null) return; kalF = Time.frameCount; bool l = Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.rightTrigger.isPressed, r = Pad.Ms != null && Pad.Ms.rightButton.isPressed || Pad.Gm != null && Pad.Gm.leftTrigger.isPressed; var m = l || r ? Pad.Stroke() : Vector2.zero;
#if MAKCHA_TEST
        if (bot) { l = false; r = kalBotM.HasValue; if (r) s.mak = Vector2.MoveTowards(s.mak, kalBotM.Value, dt * 9); if (kalBotB >= 0) { KalBegi(s, kalBotB); kalBotB = -1; } }
#endif
        if (Pad.Noki) { StartCoroutine(DnNaeryeo(me, o, me.transform.forward, .2f)); return; } if (Pad.Bag && o.m.juin == "나") { DnNeoki(); return; }
        string h = s.kyeo ? "칼" : "칼 접음"; if (dnHint != h) { dnHint = h; if (o.m.juin == "나") boy.talk.Hint("누른 채 휙", "베기", "오른쪽 단추", "막기", "Q", "내려놓기", "G", "넣기"); else boy.talk.Hint("누른 채 휙", "베기", "오른쪽 단추", "막기", "Q", "내려놓기"); }
        if (r) { if (!s.kyeo) KalKyeo(s, true); s.mak = Vector2.ClampMagnitude(s.mak + m / .045f, 1); } kalMakN = r && s.kyeo;
        if (l && !r) { if (!kalNul) { kalNul = true; kalGeu = false; kalNulT = 0; foreach (var q in kalHw) q.Clear(); if (!s.kyeo) { KalKyeo(s, true); kalGeu = true; } } kalNulT += dt; for (int i = 0; i < 4; i++) if (kalHw[i].Step(m, KalJjok[i], dt)) { kalGeu = true; KalBegi(s, Mathf.Min(i, 2)); foreach (var q in kalHw) q.Clear(); break; } }
        else if (kalNul) { kalNul = false; if (!kalGeu && !r && kalNulT < .25f) KalBegi(s, kalBeon++ & 1); }
    }

    // ── 한 사람 몫 ── 나도 컴퓨터가 움직이는 애도 이걸로
    void KalSem(Kal1 s, bool mak, float dt)
    {
        s.t += dt; s.makK = s.st == Kt.Mak ? 0 : s.makK + dt; if (!s.kyeo) return; if (s.n < 3 && (s.hoe += dt) > 8) { s.n = 3; s.k.kkam = .2f; }      // 한참 안 맞으면 불이 도로 참
        if ((s.geu -= dt) <= 0) { KalKyeo(s, false); return; } switch (s.st)
        {
            case Kt.Seo: if (mak) KalGa(s, Kt.Mak); break;
            case Kt.Jeot: if (mak) KalGa(s, Kt.Mak); else if (s.t >= KalT1) { KalGa(s, Kt.Hwi); Sfx.Play(s.b.ear, "whoosh", .34f, s.dir == 2 ? 1.05f : 1.3f); } break;
            case Kt.Hwi: if (s.t > .035f) KalDa(s); if (s.st == Kt.Hwi && s.t >= KalT2) KalGa(s, Kt.Geo); break;
            case Kt.Geo: if (s.t >= KalT3) KalGa(s, Kt.Seo); else if (mak && s.t > .12f) KalGa(s, Kt.Mak); break;
            case Kt.Mak: s.geu = 14; if (!mak) KalGa(s, Kt.Seo); break;
            case Kt.Twi: if (s.t >= s.Twi) KalGa(s, Kt.Seo); break;
            case Kt.Mat: if (s.t >= .36f) KalGa(s, Kt.Seo); break;
        }
        s.makW = Mathf.MoveTowards(s.makW, s.st == Kt.Mak ? 1 : 0, dt * 10);
    }
    Vector3 KalAp(Kal1 s) => Quaternion.Euler(0, s.y, 0) * Vector3.forward;
    // 휘두르는 동안 칼이 지나가는 데에 누가 있나
    void KalDa(Kal1 s)
    {
        var A = s.b.transform.position; var f = KalAp(s); foreach (var v in All)
        {
            if (!v || v == s.b || !v.isActiveAndEnabled || v.frozen || s.ma.Contains(v)) continue; var d = v.transform.position - A; if (Mathf.Abs(d.y) > .75f) continue; d.y = 0; if (d.magnitude > KalMeol || Vector3.Angle(f, d) > (s.dir == 2 ? 36 : 60)) continue; if (KalByeok(A + Vector3.up * .8f, v.transform.position + Vector3.up * .8f, out _)) continue; s.ma.Add(v);
            if (KalNae(v)) KalPandan(v, s.b, s.dir); else { int id = NamId(v); byte dr = (byte)s.dir; Jeonseon.Bonae(96, w => w.Write(dr), id); }
        }
        foreach (var o in gongDa)
        {
            if (o == s.o || o.deun || o.g == null || !o.g.b || s.ma.Contains(o)) continue; var d = o.g.P - A; if (d.y < .0f || d.y > 1.5f) continue; d.y = 0; if (d.magnitude > KalMeol - .08f || Vector3.Angle(f, d) > 62) continue; s.ma.Add(o); if (s.b == me) MulNota(o); float kg = GongPan.Of(o.m.k).kg, v = Mathf.Lerp(8.5f, 2.2f, Mathf.InverseLerp(.05f, .9f, kg)); o.g.b.WakeUp(); o.g.V = s.dir == 2 ? f * v * .4f + Vector3.up * v * .25f : Quaternion.Euler(0, s.dir == 0 ? -16 : 16, 0) * f * v + Vector3.up * v * .36f; o.chan = s.b; o.chaT = 0; Sfx.Play(o.ear, Du(o) ? "teok" : "tok", .6f, 1.2f); s.k.kkam = .12f;
        }
        if (s.ma.Count == 0 && s.t > .07f && KalByeok(A + Vector3.up * .8f, A + Vector3.up * .8f + f * .72f, out var h)) { s.ma.Add(h.collider); s.k.kkam = .16f; Sfx.Play(s.b.ear, "tok", .5f, .9f); s.Twi = .34f; KalGa(s, Kt.Twi); }
    }
    static readonly RaycastHit[] kalHit = new RaycastHit[8]; static bool KalByeok(Vector3 a, Vector3 b, out RaycastHit h) { h = default; var d = b - a; int n = Physics.RaycastNonAlloc(a, d.normalized, kalHit, d.magnitude, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!kalHit[i].collider.GetComponentInParent<FolkAnim>()) { h = kalHit[i]; return true; } return false; }

    // ── 맞는 쪽이 정함 ── 0 맞음, 1 막음, 2 둘이 같이 휘둘러서 칼끼리 부딪힘
    void KalPandan(Baeu v, Baeu a, int dir)
    {
        if (!v || !a) return; var q = KalOf(v); var d = Ground(a.transform.position - v.transform.position); bool bom = q != null && q.kyeo && Quaternion.Angle(Quaternion.LookRotation(d.sqrMagnitude > .001f ? d : Vector3.forward), Quaternion.Euler(0, q.y, 0)) < 80; int res = bom && (q.st == Kt.Mak || q.makK < .09f) && KalMakJjok(q) == dir ? 1 : bom && (q.st == Kt.Hwi || q.st == Kt.Jeot && q.t > KalT1 - .07f) ? 2 : 0; int n = q == null || !q.kyeo ? -1 : res == 0 ? q.n - 1 : q.n; int vi = v == me ? NaB : NamId(v), ai = a == me ? NaB : NamId(a); KalGyeol(v, a, dir, res, n); if (MulBo_ && vi >= 0 && ai >= 0) Jeonseon.Bonae(97, w => { w.Write((sbyte)vi); w.Write((sbyte)ai); w.Write((byte)dir); w.Write((byte)res); w.Write((sbyte)n); });
    }
    void KalGyeol(Baeu v, Baeu a, int dir, int res, int n)
    {
        if (!v || !a || black) return; var q = KalOf(v); var s = KalOf(a); var d = Ground(v.transform.position - a.transform.position).normalized; bool vn = KalNae(v), an = KalNae(a); if (v == me || a == me) kalBoT = .12f;
        if (res > 0)
        {
            Sfx.Play(v.ear, "kalja", .62f, res == 1 ? 1 : .94f); if (q != null) q.k.kkam = .22f; if (s != null) s.k.kkam = .22f; if (an && s != null && s.kyeo) { s.Twi = res == 1 ? .62f : .40f; KalGa(s, Kt.Twi); a.jit?.Bump(-d, res == 1 ? .9f : .6f); } if (vn && q != null && q.kyeo) { if (res == 2) { q.Twi = .40f; KalGa(q, Kt.Twi); } v.jit?.Bump(d, .4f); } return;
        }
        Sfx.Play(v.ear, "teok", .5f, 1.25f); if (q != null && n >= 0) { q.n = n; q.hoe = 0; q.k.kkam = .26f; } if (n == 0 && an && s != null) s.n = 3; var yeop = Quaternion.Euler(0, dir == 0 ? -50 : dir == 1 ? 50 : 0, 0) * d; if (!vn) return; v.jit?.Bump(yeop, .9f); if (v == me) { if (!dnGo && free && !Jikjeop) StartCoroutine(Millida(d, .16f)); NamEol(n == 0 ? 3 : 1, .5f); } else { v.Face(1); StartCoroutine(After(.5f, () => { if (v) v.Face(0); })); }
        if (n < 0) { if (v == me) { me.Look(a); if (Time.time > kalMalT) { kalMalT = Time.time + 6; DnMalhae(me, Malssi.Get("나", "칼그냥맞음", "Dongne"), 3); } } return; } KalGa(q, Kt.Mat); if (n > 0) return;
        q.kyeo = false; q.n = 3; q.st = Kt.Seo; if (v == me) { if (!dnGo) StartCoroutine(DnBeolleong(d)); DnMalhae(me, Malssi.Get("나", "칼짐", "Dongne"), 3); } else StartCoroutine(KalAeJim(v, d));
    }
    float kalMalT;

    // ── 자세(40) ── 몸은 사람이 만든 동작, 막을 때만 칼 자리를 정하고 손이 따라감
    void KalMom(Kal1 s, float dt)
    {
        var f = s.b.folk; s.w = Mathf.MoveTowards(s.w, s.kyeo ? 1 : 0, dt * (s.kyeo ? 7 : 4)); f.koW = s.w; f.koS = s.st is Kt.Jeot or Kt.Mat ? .07f : s.st == Kt.Twi ? .05f : .13f; var P = KalP[s.dir]; float E(float x) => Mathf.Clamp01(x); switch (s.st)
        {
            case Kt.Jeot: f.ko = P.a; f.koU = Mathf.Lerp(P.c0, P.c1, 1 - Mathf.Pow(1 - E(s.t / KalT1), 2)); break;
            case Kt.Hwi: f.ko = P.a; f.koU = Mathf.Lerp(P.c1, P.c2, E(s.t / KalT2)); break;
            case Kt.Geo: if (s.t < .10f) { f.ko = P.a; f.koU = P.c2 + s.t * .6f; } else { f.ko = P.b == P.a ? P.b + " " : P.b; f.koU = Mathf.Lerp(P.b0, P.b1, E((s.t - .10f) / (KalT3 - .10f))); } break;
            case Kt.Twi: f.ko = P.a; f.koU = Mathf.Lerp(Mathf.Lerp(P.c1, P.c2, .45f), P.c1 + .01f, 1 - Mathf.Pow(1 - E(s.t / .16f), 2)); break;
            case Kt.Mat: f.ko = "Hit_Chest"; f.koU = s.t * .95f; break;
            case Kt.Mak: f.ko = "Sword_Block"; f.koU = .30f + .10f * E(s.t / .15f); break;
            default: f.ko = "Sword_Block"; f.koU = .40f; break;
        }
        f.ko = f.ko.TrimEnd(); if (!s.kyeo && s.w <= 0) f.ko = "";
    }
    void KalJari(Kal1 s, Transform R, Transform L, float ws, Vector3 sp, Quaternion sq)
    {
        var f = s.b.folk; var T = s.b.transform; float z = T.lossyScale.x; var h = f.sonF >= Time.frameCount - 1 ? f.sonQ : T.rotation; var F = f.sonF >= Time.frameCount - 1 ? f.SonF : Vector3.down; var q = Quaternion.LookRotation(h * Vector3.forward, -F); var p = s.son.position + F * (.040f * z) - h * Vector3.right * (.034f * z);
        // 들고 섰을 땐 가슴 앞에 비껴 세움. 뒤에서도 칼이 보여야 함
        s.ap = Mathf.MoveTowards(s.ap, s.kyeo && (s.st is Kt.Seo or Kt.Mak || s.st == Kt.Geo && s.t > KalT3 - .16f) ? 1 : 0, Time.deltaTime * (s.st == Kt.Jeot ? 12 : 7)); if (s.ap > 0 && s.makW < 1) { float e = Ease_(s.ap); var cq = Quaternion.Euler(0, s.y, 0); p = Vector3.Lerp(p, (R.position + L.position) / 2 + cq * new Vector3(.150f, -.225f + .004f * Mathf.Sin(Time.time * 2.6f), .165f) * z, e); q = Quaternion.Slerp(q, Quaternion.LookRotation(cq * new Vector3(.20f, .80f, .56f), cq * Vector3.back), e); }
        if (s.makW > 0) { float e = Ease_(s.makW), up = Mathf.Clamp01(s.mak.y), x = s.mak.x * (1 - up * .6f); var cq = Quaternion.Euler(0, s.y, 0); var mid = (R.position + L.position) / 2; var c = Vector3.Lerp(new Vector3(.075f + .115f * x, -.175f, .205f - .02f * Mathf.Abs(x)), new Vector3(.155f, .145f, .175f), up) * z; var di = Vector3.Slerp(new Vector3(.34f * x, .92f, .34f).normalized, new Vector3(-.94f, .13f, .26f).normalized, up); p = Vector3.Lerp(p, mid + cq * c, e); q = Quaternion.Slerp(q, Quaternion.LookRotation(cq * di, cq * Vector3.back), e); }
        if (ws < 1) { float u = Ease_(ws); q = Quaternion.Slerp(sq, q, u); p = Vector3.Lerp(sp, p, u); } s.o.t.SetPositionAndRotation(p + q * s.o.dl.mid, q); var a = s.b.act; a.reach = p; a.reachW = Mathf.Clamp01(ws * 2); Momjit.Crisp(s.b, s.kyeo ? 1 : .5f); Jwin.Jap(s.b, 0, s.o.t, -s.o.dl.mid, Vector3.forward, .0155f);
    }
    void KalJase(Kal1 s, float dt)
    {
        var w = boy.walk; if (kalF < Time.frameCount - 1) kalMakN = false; KalSem(s, kalMakN, dt); gyW = Mathf.MoveTowards(gyW, s.kyeo ? 1 : 0, dt * 4); gyMeol = 2.9f; gySide = .74f; gyUp = .10f; float yaw = boy.cam.yaw + KalGak * Ease_(gyW); var j = s.kyeo ? KalJeok(me, yaw) : null; float to = j ? Yaw_(Ground(j.transform.position - me.transform.position)) : yaw; s.y = !j ? yaw : Mathf.LerpAngle(s.y, to, 1 - Mathf.Exp(-(s.st is Kt.Seo or Kt.Geo ? 9 : 20) * dt)); w.gyeo = s.kyeo; w.gyeoB = 0; w.gyeoD = KalGak; w.gyeoY = s.y; w.sokdo = !s.kyeo ? 1 : s.st switch { Kt.Jeot or Kt.Hwi => .45f, Kt.Mak => .55f, Kt.Twi or Kt.Mat => .3f, _ => .9f };
        if (s.st == Kt.Hwi && s.t <= 0) { float far = j ? Ground(j.transform.position - me.transform.position).magnitude : 1; w.vel = KalAp(s) * (far > .85f ? 3.3f : .8f); } var f = me.folk; f.bitulW = s.w * (s.st is Kt.Seo or Kt.Mak or Kt.Geo ? 1 : .6f); f.bitul = f.bitulH = Mathf.DeltaAngle(me.transform.eulerAngles.y, s.y); f.bitulP = 0; KalMom(s, dt); GyeoCam(dt); var d = s.o.dl; KalJari(s, gyR, gyL, d.ws, d.sp + d.sq * -d.mid, d.sq);
    }
    void KalPul() { if (!me) return; me.folk.ko = ""; me.folk.koW = 0; boy.walk.gyeoB = 30; boy.walk.gyeoD = 0; kalNul = kalMakN = false; Momjit.Crisp(me, 0); }
    // 앞에 있는 제일 가까운 사람. 칼을 켠 사람이 먼저
    Baeu KalJeok(Baeu b, float yaw) { Baeu q = null; float best = 99; var f = Quaternion.Euler(0, yaw, 0) * Vector3.forward; foreach (var v in All) { if (!v || v == b || !v.isActiveAndEnabled || v.frozen) continue; var d = Ground(v.transform.position - b.transform.position); float n = d.magnitude; if (n > 2.1f || Vector3.Angle(f, d) > 58) continue; if (!(KalOf(v)?.kyeo ?? false)) n += 1.2f; if (n < best) { best = n; q = v; } } return q; }

    // ── 매 장 끝(100) ── 폄이랑 불, 지나간 빛
    void KalGeurim(Gong1 o, Deul1 d, float dt)
    {
        var k = d.k; var s = o.deun ? KalOf(o.deun) : null; bool on = s != null && s.kyeo; k.pyeo = Mathf.MoveTowards(k.pyeo, on ? 1 : 0, dt / (on ? .15f : .22f)); float b = !on ? 0 : s.n >= 3 ? 1 : s.n == 2 ? .60f : .30f + .12f * Mathf.Sin(Time.time * 31) * Mathf.Sin(Time.time * 13); k.bul = Mathf.MoveTowards(k.bul, b, dt * (on ? 7 : 4)); k.Gil_(dt); if (s != null && s.b == me && MulBo_) { string now = $"{s.kyeo}{s.n}{s.st}{s.dir}{KalMakJjok(s)}"; if (now != kalWas) { kalWas = now; int id = o.m.id; Jeonseon.Bonae(95, w => { w.Write(id); w.Write(s.kyeo); w.Write((byte)s.n); w.Write((byte)s.st); w.Write((byte)s.dir); w.Write(s.mak.x); w.Write(s.mak.y); }); } }
        if (s != null && s.b != me) s.y = s.b.transform.eulerAngles.y;
    }
    static void KalGeolgi()
    {
        Jeonseon.Deutgi[95] = (from, r) => { int id = r.ReadInt32(); bool on = r.ReadBoolean(); int n = r.ReadByte(), st = r.ReadByte(), dr = r.ReadByte(); var mk = new Vector2(r.ReadSingle(), r.ReadSingle()); MulMukhim(() => { var b = NamB(from); var s = one && b ? one.KalOf(b) : null; if (s == null || s.o.m.id != id) return; if (on != s.kyeo) one.KalKyeo(s, on); s.n = n; s.st = (Kt)st; s.dir = dr; s.mak = mk; }); };
        Jeonseon.Deutgi[96] = (from, r) => { int dr = r.ReadByte(); if (one && me && !one.black && !game) one.KalPandan(me, NamB(from), dr); };
        Jeonseon.Deutgi[97] = (from, r) => { int v = r.ReadSByte(), a = r.ReadSByte(), dr = r.ReadByte(), res = r.ReadByte(), n = r.ReadSByte(); if (one) one.KalGyeol(NamB(v), NamB(a), dr, res, n); };
    }

    // ── 컴퓨터가 움직이는 애 ── 놀이 모음에서 혼자 해 볼 때랑 시험
    readonly Dictionary<Baeu, (bool mak, Vector2 v)> kalAe = new Dictionary<Baeu, (bool, Vector2)>(); public static float kalHard = .35f;
    void KalAeJase(float dt)
    {
        if (!dong || kalAe.Count == 0) return; foreach (var b in kalAe.Keys) { if (!b) continue; var s = KalOf(b); if (s == null || s.o.won > 0) continue; var a = kalAe[b]; if (a.mak) s.mak = Vector2.MoveTowards(s.mak, a.v, dt * 9); KalSem(s, a.mak, dt); s.y = b.transform.eulerAngles.y; if (s.st == Kt.Hwi && b.cc && b.cc.enabled && me && Ground(me.transform.position - b.transform.position).magnitude > .75f) b.cc.Move(b.transform.forward * 1.9f * dt); KalMom(s, dt); Transform R = Ppyeo_(b, "ArmUL"), L = Ppyeo_(b, "ArmUR"); KalJari(s, R, L, 1, default, default); }
    }
    IEnumerator KalAeJim(Baeu b, Vector3 d) { kalAe.Remove(b); var s = KalOf(b); var o = s?.o; if (o != null) { b.act.reachW = 0; Jwin.No(b); b.folk.ko = ""; b.folk.koW = 0; DnNoha(o, o.t.position, d * 1.2f + Vector3.up * 1.4f); } yield return ChNeom(b, d); yield return KalDasi(b, o); }
    // 떨어뜨린 칼을 걸어가서 주워 들고 다시 덤빔
    IEnumerator KalDasi(Baeu b, Gong1 o)
    {
        yield return new WaitForSeconds(.5f); while (b && o != null && gongDa.Contains(o) && dong) { if (o.deun || o.g == null) { yield return new WaitForSeconds(.5f); continue; } if (Ground(o.g.P - b.transform.position).magnitude > .62f) { b.Go(o.g.P, null, true); for (float t = 0; t < .4f && b && o.g != null && Ground(o.g.P - b.transform.position).magnitude > .62f; t += Time.deltaTime) yield return null; continue; } b.Halt(); yield return DnJup(b, o); if (!b) yield break; if (o.deun == b) { kalAe[b] = (false, Vector2.up); StartCoroutine(KalMeori(b)); yield break; } yield return new WaitForSeconds(.4f); }
    }
    // 덕배랑 붙기. 솜씨는 kalHard
    IEnumerator KalMeori(Baeu b)
    {
        float gong = 2.2f, yeop = 1, yeT = 0, bo = -1, makT = 0; Kt was = Kt.Seo; int mk = 2; while (b && me && kalAe.ContainsKey(b))
        {
            var s = KalOf(b); if (s == null) yield break; var na = KalOf(me); float dt = Time.deltaTime; var d = Ground(me.transform.position - b.transform.position); float far = d.magnitude; if (s.st is Kt.Seo or Kt.Mak or Kt.Geo or Kt.Jeot) b.transform.rotation = Quaternion.RotateTowards(b.transform.rotation, Quaternion.LookRotation(d), 420 * dt); if (!s.kyeo && far < 4) KalKyeo(s, true); s.geu = 14;
            if (na != null && na.st == Kt.Jeot && was != Kt.Jeot) { bo = .10f + .13f * (1 - kalHard) + Random.Range(0, .06f); mk = Random.value < .30f + .5f * kalHard ? na.dir : Random.Range(0, 3); } was = na?.st ?? Kt.Seo; if (bo >= 0 && (bo -= dt) < 0 && far < 1.7f) makT = .42f; makT -= dt; kalAe[b] = (makT > 0, mk == 0 ? Vector2.left : mk == 1 ? Vector2.right : Vector2.up);
            gong -= dt; bool beol = na == null || dnGo; if (gong <= 0 && !beol && makT <= 0 && s.st == Kt.Seo) { if (far < 1.42f) { KalBegi(s, Random.Range(0, 3)); gong = Random.value < .35f ? .45f : Random.Range(.8f, 1.9f) * (1.35f - .6f * kalHard); } } if ((yeT -= dt) <= 0) { yeT = Random.Range(.6f, 1.5f); yeop = Random.value < .3f ? 0 : Random.value < .5f ? 1 : -1; }
            float want = gong < .35f && !beol ? 1.15f : 1.75f; var v = s.st is Kt.Seo or Kt.Mak or Kt.Geo ? d.normalized * Mathf.Clamp((far - want) * 3, -1, 1) * 1.25f + Vector3.Cross(Vector3.up, d.normalized) * yeop * .55f : Vector3.zero; if (b.cc && b.cc.enabled) b.cc.Move((v + Vector3.down * 2) * dt); else b.transform.position += v * dt; b.folk.speed = Mathf.MoveTowards(b.folk.speed, v.magnitude, dt * 6); b.folk.backward = Vector3.Dot(v, d) < -.1f; yield return null;
        }
        if (b) { b.folk.speed = 0; b.folk.backward = false; }
    }
    Gong1 KalDeulligi(Baeu b) { var m = se.Neoki(DeulMo.Kal, scene, b.transform.position, ""); var o = DnNoki(m); DnDeum(b, o); kalAe[b] = (false, Vector2.up); StartCoroutine(KalMeori(b)); return o; }
#if MAKCHA_TEST
    // 칼 시험. 0 세 쪽으로 베고 막기를 둘레에서, 1 덕배랑 붙기(평소 카메라), 2 두 창: 방장이 베고 손님은 반씩 막음, 3 공 치기랑 벽 치기
    IEnumerator KalSiheom()
    {
        yield return new WaitForSeconds(1.5f); if (Jikjeop) DnBom(false); int mode = dongW == "" ? 0 : int.Parse(dongW.Split('_')[0]); DnDeulgi(DeulMo.Kal); yield return new WaitForSeconds(.5f); void Bon(float y, float p = 8, float far = 2.1f) { var r = Quaternion.Euler(p, boy.cam.yaw + y, 0); var at = me.transform.position + Vector3.up * .80f; boy.cam.shot = new Pose(at + r * Vector3.back * far, r); boy.cam.shotFov = 42; boy.cam.shooting = true; } void Key(params UnityEngine.InputSystem.Key[] k) => IyTest.Keys(k.Length > 0 ? k : new[] { UnityEngine.InputSystem.Key.LeftAlt });
        if (mode == 0) { foreach (float y in new[] { 180f, 90, 0 }) { for (float t = 0; t < .5f; t += Time.deltaTime) { Bon(y); yield return null; } KalKyeo(KalOf(me), true); for (float t = 0; t < .5f; t += Time.deltaTime) { Bon(y); yield return null; } for (int i = 0; i < 3; i++) { kalBotB = i; for (float t = 0; t < .95f; t += Time.deltaTime) { Bon(y); yield return null; } } foreach (var v in new[] { Vector2.left, Vector2.up, Vector2.right }) for (float t = 0; t < .5f; t += Time.deltaTime) { kalBotM = v; Bon(y); yield return null; } kalBotM = null; } boy.cam.shooting = false; }
        if (mode == 1) { Come(new[] { "덕배", $"{me.transform.position.x + 2}", $"{me.transform.position.z + 1.5f}", "180" }); var b = Find("덕배"); KalDeulligi(b); for (float t = 0; t < 40; t += Time.deltaTime) { if (sonGong == null && !dnGo) { var q = gongDa.Find(x => x.dl?.k && !x.deun && x.g != null && x.m.juin == "나"); if (q != null) { me.transform.position = new Vector3(q.g.P.x, me.transform.position.y, q.g.P.z - .4f); yield return DnJup(me, q); } } var s = KalOf(me); var a = KalOf(b); var d = Ground(b.transform.position - me.transform.position); boy.cam.yaw = Mathf.MoveTowardsAngle(boy.cam.yaw, Yaw_(d) - KalGak, 200 * Time.deltaTime); boy.cam.pitch = 12; if (s != null && a != null && a.kyeo) { if (d.magnitude > 1.15f) Key(UnityEngine.InputSystem.Key.W); else Key(); if (a.st == Kt.Jeot && a.t > .12f && Random.value < .5f) kalBotM = a.dir == 0 ? Vector2.left : a.dir == 1 ? Vector2.right : Vector2.up; else if (a.st is not (Kt.Jeot or Kt.Hwi)) { kalBotM = null; if (d.magnitude < 1.3f && Random.value < Time.deltaTime * 1.6f) kalBotB = Random.Range(0, 3); } } else Key(); yield return null; } Key(); kalBotM = null; }
        if (mode == 2) { bool jang = NaB == 0; for (float t = 0; t < 34; t += Time.deltaTime) { Baeu b = null; foreach (var n in nam.Values) if (n.b) b = n.b; var s = KalOf(me); if (b && s != null) { var d = Ground(b.transform.position - me.transform.position); boy.cam.yaw = Yaw_(d) - KalGak; if (!s.kyeo) KalKyeo(s, true); if (jang) { if (d.magnitude > 1.1f) Key(UnityEngine.InputSystem.Key.W); else { Key(); if (Random.value < Time.deltaTime * 1.1f) kalBotB = Random.Range(0, 3); } } else { var a = KalOf(b); if (t % 12 < 6) kalBotM = a == null ? Vector2.up : a.dir == 0 ? Vector2.left : a.dir == 1 ? Vector2.right : Vector2.up; else kalBotM = null; } } yield return null; } Key(); kalBotM = null; }
        if (mode == 3) { var s = KalOf(me); KalKyeo(s, true); for (int i = 0; i < 6; i++) { var g = se.Neoki(33, scene, me.transform.position + KalAp(s) * .9f + Vector3.up * 1.3f, ""); var o = DnNoki(g); o.g.V = Vector3.up * 1.5f; yield return new WaitForSeconds(.16f); kalBotB = i % 3; yield return new WaitForSeconds(1.2f); Note($"공 {Ground(o.g.P - me.transform.position).magnitude:0.0}m"); } }
        yield return new WaitForSeconds(1); if (sonGong != null) { yield return DnNaeryeo(me, sonGong, me.transform.forward, .2f); yield return new WaitForSeconds(1); }
    }
#endif
}
#endif
