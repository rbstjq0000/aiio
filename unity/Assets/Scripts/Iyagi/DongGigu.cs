#if EOL
using System.Collections;
using UnityEngine;

// 정글짐 같은 기구에 친구랑 같이 올라갔을 때. 규칙도 점수도 없음(2027-01-02 사용자: "그냥 자유롭게 놀수있게만 만드는거도 괜찮아 굳이 메인놀이로하는거보다")
// 단 위에서는 서로 안 겹치고 꼭대기는 한 자리. F로 옆 친구를 밀면 휘청하다 떨어짐. 앉아 있거나 휘청할 때 얼른 앉으면(Ctrl) 버팀. 떨어지는 것은 맞은 쪽 컴퓨터가 정함. 편지 89
public partial class Iyagi
{
    const float GiguBeot = .42f;      // 휘청하다 떨어지기까지. 이 안에 앉으면 버팀
    float giguT, giguB; Baeu giguNu; bool giguHwi;
    static void GiguGeolgi()
    {
        Jeonseon.Deutgi[89] = (from, r) => { var d = new Vector3(r.ReadSingle(), 0, r.ReadSingle()); if (NamB(from) is { } b && b && one && me) one.GiguMillim(b, d); };
        Ttwigi.maka = (a, w) => { if (!one || !me || a != me.tt || w.hx > .3f) return false; foreach (var n in nam.Values) if (n.b && GiguWi(n.b.transform.position, w)) return true; return false; };
        Ttwigi.milchi = (a, p, v) => { if (one && me && a == me.tt) foreach (var n in nam.Values) if (n.b) GiguBikim(p, n.b.transform.position, a.transform.right, ref v); return v; };
    }
    static void GiguKkeum() { Ttwigi.maka = null; Ttwigi.milchi = null; }
    static bool GiguWi(Vector3 p, Gigu.Wi w) => Mathf.Abs(p.y - w.o.y) < .35f && Ground(p - w.o).magnitude < .36f;
    // 앞에 누가 있으면 비집고 지나가느라 느려지고, 겹치면 서로 비킴
    static void GiguBikim(Vector3 a, Vector3 b, Vector3 right, ref Vector3 v) { var d = b - a; if (Mathf.Abs(d.y) > .2f) return; d.y = 0; float g = d.magnitude; if (g > .44f) return; if (g < .02f) { d = right; g = .02f; } else d /= g; float c = Vector3.Dot(v, d); if (c > 0) v -= d * c * .55f; if (g < .38f) v -= d * (.38f - g) * 5; }
    void Kkwang(float s) { StartCoroutine(G()); IEnumerator G() { var c = boy.cam; for (float t = 0; t < .22f && c; t += Time.deltaTime) { c.pitch += Mathf.Sin(t * 70) * s * 12 * (1 - t / .22f); yield return null; } } }
    bool GiguSeo => me.tt.tam is Ttwigi.TamKkok or Ttwigi.TamWi { Sitting: false };

    // 기구에 올라선 동안 F. 옆이나 한 단 위아래에 있는 친구
    void GiguF(float dt)
    {
        giguT -= dt; giguB = Time.time; giguNu = null; if (!GiguSeo || giguHwi || dnGo) return; float r = .95f; var p = me.transform.position; foreach (var n in nam.Values) { if (!n.b) continue; var d = n.b.transform.position - p; if (d.y is < -.6f or > .6f) continue; float g = Ground(d).magnitude; if (g < r) { r = g; giguNu = n.b; } }
        if (giguNu && Pad.Jit && giguT <= 0) { giguT = .9f; StartCoroutine(GiguMilgi(giguNu)); }
    }
    IEnumerator GiguMilgi(Baeu b)
    {
        var t = me.tt; var d = Jjog(me, b); int id = NamId(b); t.bom = Yaw_(d); for (float u = 0; u < .16f; u += Time.deltaTime) { if (!me || t.tam == null) break; t.lunge = Mathf.Clamp01((u - .05f) / .10f); yield return null; }
        if (me && t.tam != null && b && Ground(b.transform.position - me.transform.position).magnitude < 1.15f) { Jeonseon.Bonae(89, w => { w.Write(d.x); w.Write(d.z); }, id); Sfx.Play(boy.ear, "teok", .5f, 1.1f); Kkwang(.05f); }
        yield return new WaitForSeconds(.14f); while (me && t.lunge > 0) { t.lunge = Mathf.MoveTowards(t.lunge, 0, Time.deltaTime * 5); yield return null; } if (me) t.bom = null;
    }
    void GiguMillim(Baeu b, Vector3 d)
    {
        if (!Jikjeop || me.tt.tam == null) { NamMajeum(b, 1.5f); return; } if (d.sqrMagnitude < .01f) d = Jjog(b, me); d.Normalize(); Sfx.Play(boy.ear, "teok", .55f, .95f); NamEol(3, 1.3f); Kkwang(.09f); if (!giguHwi) StartCoroutine(GiguHwi(d));
    }
    IEnumerator GiguHwi(Vector3 d)
    {
        var t = me.tt; if (!GiguSeo) { if (t.tam is Ttwigi.TamWi) yield break; /* 앉아 있으면 버팀 */ GiguTteol(t, d); yield break; }
        giguHwi = true; for (float u = 0; u < GiguBeot && me && t.tam != null; u += Time.deltaTime) { t.hwi = Mathf.Clamp01(u / .10f); if (!GiguSeo) break; yield return null; } bool beot = me && !GiguSeo; if (me && !beot) GiguTteol(t, d); if (bot) Note($"기구 밀림 {(beot ? "버팀" : "떨어짐")} {me.transform.position:0.00}");
        while (me && t.hwi > 0) { t.hwi = Mathf.MoveTowards(t.hwi, 0, Time.deltaTime * 5); yield return null; } giguHwi = false;
    }
    void GiguTteol(Ttwigi t, Vector3 d) { if (t.tam == null) return; t.Naeri(d * 2.3f + Vector3.up * 1.7f); Sfx.Play(boy.ear, "hwik", .4f, .9f); DnMalhae(me, Malssi.Get("나", "기구밀림", "Dongne")); }

#if MAKCHA_TEST
    // 시험 dongS=gigu;dongSi=Nol. 진짜 글쇠로 정글짐 오르기. 혼자면 끝까지 올라가 앉고 뛰어내리기, 둘이면 밀기(세 번: 서서 맞기, 휘청할 때 앉기, 꼭대기에서 맞기)
    static void GK(params UnityEngine.InputSystem.Key[] k) => IyTest.Keys(k); const UnityEngine.InputSystem.Key kW_ = UnityEngine.InputSystem.Key.W, kSp = UnityEngine.InputSystem.Key.Space, kCt = UnityEngine.InputSystem.Key.LeftCtrl, kF_ = UnityEngine.InputSystem.Key.F, kSh = UnityEngine.InputSystem.Key.LeftShift;
    string GiguMal => !Jikjeop || me.tt.tam == null ? "땅 " + me.transform.position.y.ToString("0.00") : me.tt.tam.GetType().Name + (me.tt.tam is Ttwigi.TamWi { Sitting: true } ? " 앉음 " : " ") + me.transform.position.y.ToString("0.00");
    IEnumerator GiguOlla(float yaw, float y)
    {
        float t = 0; if (!Jikjeop) DnBom(true); yield return null; if (me.tt.tam == null) { var c = new Vector3(10.4f, 0, 1.6f) + EolMap.NolJa; var b = c - Quaternion.Euler(0, yaw, 0) * Vector3.forward * 2.1f; Lock(); me.Put(new Vector3(b.x, me.transform.position.y < .3f ? me.transform.position.y : Here_, b.z), yaw); Free(); boy.cam.yaw = yaw; yield return new WaitForSeconds(.3f); GK(kW_, kSp); yield return null; yield return null; }
        for (; t < 12; t += Time.deltaTime) { boy.cam.yaw = yaw; GK(kW_); var q = me.tt.tam; if (q is Ttwigi.TamKkok || q is Ttwigi.TamWi w && w.w.o.y > y - .05f) break; if (q == null && me.tt.ground && t > .6f && Mathf.Repeat(t, .5f) < .06f) GK(kW_, kSp); yield return null; } GK(); Note($"오름 {t:0.0}초 {GiguMal}"); yield return new WaitForSeconds(.5f);
    }
    IEnumerator GiguSiheom()
    {
        for (float t = 0; t < 5 && nam.Count == 0; t += Time.deltaTime) yield return null; bool dul = nam.Count > 0, b0 = Jeonseon.Bang; if (!dul)
        {
            yield return GiguOlla(0, 9); yield return new WaitForSeconds(4.5f); GK(kW_, kSp); yield return null; yield return null; GK(); yield return new WaitForSeconds(1.6f); Note("꼭대기에서 뜀 " + GiguMal); yield return GiguOlla(90, 1.8f); GK(kCt); yield return null; yield return null; GK(); yield return new WaitForSeconds(3); Note("앉기 " + GiguMal); GK(kCt); yield return null; yield return null; GK(); yield return new WaitForSeconds(2); Note("내려가기 " + GiguMal); yield break;
        }
        int dae = b0 ? 1 : 0; for (int n = 0; n < 3; n++)
        {
            if (b0) { yield return GiguOlla(0, n == 2 ? 9 : 2.26f); for (float t = 0; t < 14 && !giguHwi; t += Time.deltaTime) yield return null; Note($"밀림 {n} {giguHwi} {GiguMal}"); if (n == 1) { yield return new WaitForSeconds(.16f); GK(kCt); yield return null; yield return null; GK(); } yield return new WaitForSeconds(2.2f); Note($"밀린 다음 {n} {GiguMal}"); if (n == 1) { GK(kSp, kW_); yield return null; yield return null; GK(); } yield return new WaitForSeconds(2); }
            else
            {
                while (!NamB(dae) || NamB(dae).transform.position.y < 2) yield return null; if (!Jikjeop || me.tt.tam == null || me.transform.position.y < 2) yield return GiguOlla(90, 2.26f); yield return new WaitForSeconds(1); var b = NamB(dae);
                for (float t = 0; t < 8 && Ground(b.transform.position - me.transform.position).magnitude > .78f; t += Time.deltaTime) { var c = new Vector3(10.4f, 0, 1.6f) + EolMap.NolJa; Vector2 F(Vector3 v) => new Vector2(v.x - c.x, v.z - c.z); float a = Mathf.Atan2(F(me.transform.position).x, F(me.transform.position).y), e = Mathf.Atan2(F(b.transform.position).x, F(b.transform.position).y), de = Mathf.DeltaAngle(a * Mathf.Rad2Deg, e * Mathf.Rad2Deg); boy.cam.yaw = a * Mathf.Rad2Deg + 96 * Mathf.Sign(de); GK(kW_); yield return null; } GK();
                Note($"멀기 {(b.transform.position - me.transform.position):0.00} 보임 {(giguNu ? 1 : 0)} {GiguMal}"); yield return new WaitForSeconds(.4f); GK(kF_); yield return null; yield return null; GK(); yield return new WaitForSeconds(3); if (n == 2) yield return GiguOlla(boy.cam.yaw, 9);
            }
        }
    }
#endif
}
#endif
