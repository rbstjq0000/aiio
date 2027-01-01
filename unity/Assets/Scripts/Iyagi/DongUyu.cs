#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 떼 놀이: 우유 폭탄 돌리기. 상한 우유갑을 머리 위로 든 애가 쫓아가서 떠넘김. 갑이 점점 부풀다가 터지면 든 애가 뒤집어쓰고 빠짐. 하나 남을 때까지
// 판(Han)에서 mu는 든 애 번호(UyuNo면 아직 아무도), muT는 지난 초, muS는 터지는 초. 셈은 장이 하고, 넘기기는 편지 54의 11번 부탁
// 빠진 애도 돌아다니면서 밀치고 물풍선을 던질 수 있음
public partial class Iyagi
{
    const int UyuNo = 255; public static float uyuSec; static int UyuSan(Han h) { int n = 0; foreach (var q in h.g) if (q.sang == 0) n++; return n; }
    static void UyuJang(Han h)
    {
        bool bin = h.mu == UyuNo; int san = UyuSan(h); if (h.g.Count < 2 || san < 2 && (!bin || h.muT > 2.4f)) { TteBakkum(h, () => TtePan(h, q => q.sang == 0)); return; }
        if (!bin && h.Of(h.mu) is not { sang: 0 }) { TteBakkum(h, () => { h.mu = UyuNo; h.muT = 1.4f; }); return; }      // 들고 나갔으면 다시 뽑음
        if (bin) { if (h.muT > (san == h.g.Count ? 1.2f : 3.0f)) TteBakkum(h, () => { var l = h.g.FindAll(q => q.sang == 0); var x = l[Random.Range(0, l.Count)]; h.mu = x.id; x.ban = .5f; h.muT = 0; h.muS = uyuSec > 0 ? uyuSec : Mathf.Lerp(9, 15, (san - 2) / 5f) * Random.Range(.75f, 1.2f); }); }
        else if (h.muT >= h.muS) TteBakkum(h, () => { h.Of(h.mu).sang = 3; h.mu = UyuNo; h.muT = 0; });
    }
    static void UyuButak(Han h, Gi g, Gi b, int op) { if (op != 11 || b == null || b == g || h.mu != g.id || b.sang != 0 || g.ban > 0 || b.ban > 0) return; TteBakkum(h, () => { h.mu = b.id; b.ban = .5f; g.ban = 1.3f; }); }      // 방금 준 애한테는 1.3초 동안 도로 못 줌

    // ── 내가 하는 것 ── 들었으면 머리 위로 치켜들고 뜀. 빠졌으면 딴 애들처럼 돌아다님
    bool uyuDeun; bool UyuSon(Han h, Gi na, bool nul)
    {
        if (na.sang != 0) { if (uyuDeun) UyuNaeryeo(); return false; } if (h.dan != 2 || h.mu != NaB) { if (uyuDeun) UyuNaeryeo(); DnKeys(); return true; }
        uyuDeun = true; if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); DnKeys(Ks, "떠넘기기"); if (!dnGo) { float u = Mathf.Clamp01(h.muT / Mathf.Max(1, h.muS)); Son1(me, 0, Nae(me, .07f, 1.20f, .05f) + me.transform.right * (Mathf.Sin(Time.time * (10 + 22 * u)) * .008f * u), 1); Kkida.Jwi(me, 0, .22f); Kkida.Bada(me, 0, Vector3.up); }
        if (nul && tteCha <= 0) StartCoroutine(TteChigi(h, true)); return true;
    }
    void UyuNaeryeo() { uyuDeun = false; if (me) Son1(me, 0, Rest_(me, 0), 0); }
    string UyuSu(Han h) => h.n == TteN.Uyu && h.dan == 2 ? UyuSan(h) + "명" : null;

    // ── 눈에 보이는 것 ──
    void UyuDallajim(Han a, Han b)
    {
        if (b.dan == 9 || b.dan == 3) { if (uyuGap && b.dan == 9) Destroy(uyuGap.gameObject); if (uyuDeun) UyuNaeryeo(); } if (a == null || b.dan is not (2 or 3) || a.mu == b.mu) return; if (!uyuGap) { uyuGap = new GameObject("우유 폭탄").AddComponent<UyuGap>(); uyuGap.i = this; }
        var nu = b.mu == UyuNo ? null : b.mu == NaB ? me : NamB(b.mu); var ap = a.mu == UyuNo ? null : a.mu == NaB ? me : NamB(a.mu);
        if (b.mu != UyuNo) { if (nu) Bichum.Honja(() => Sfx.Play(nu.ear, a.mu == UyuNo ? "tok" : "chak", .5f, 1)); if (nu == me) { Sfx.Play(boy.ear, "sabak", .5f, .8f); NamEol(3, 1.5f); if (me.jit) me.jit.Bump(Vector3.up, .5f); DnMalhae(me, Malssi.Get("나", "우유받음", "Dongne"), 3); ttePan?.Yeokhal("우유", 1); } else if (ap == me) NamEol(2, 1.4f); return; }
        if (b.Of(a.mu) is not { sang: 3 } || !ap) return; UyuPeong(ap); if (ap == me) StartCoroutine(UyuMajeum());
    }
    void UyuPeong(Baeu b)
    {
        var bd = UyuJaguk(b.transform.position); var p = b.transform.position + Vector3.up * 1.22f; Bichum.Honja(() => { var hin = new Color(.99f, .98f, .93f, 1); for (int k = 0; k < 9; k++) { Ch.Spray(p, Quaternion.Euler(0, k * 40, 0) * Vector3.forward * 1.6f + Vector3.up * Random.Range(.8f, 2.8f), .8f, 9, .060f, 1.2f, hin, true); Ch.Spray(p, Quaternion.Euler(0, k * 40 + 20, 0) * Vector3.forward * 1.1f + Vector3.up * Random.Range(.2f, 1.6f), .6f, 5, .100f, 1.1f, hin, true); } for (int k = 0; k < 3; k++) Ch.Spray(p, Vector3.up * .2f, .9f, 8, .34f, .55f, new Color(.99f, .98f, .93f, .9f), false); Sfx.Play(b.ear, "splash", 1, .85f); Sfx.Play(b.ear, "teok", .9f, .7f); Sfx.Play(boy.ear, Sfx.Ham("애들" + Random.Range(0, 2)), .45f); });
        StartCoroutine(UyuHeureum(b)); var d = Ground(me.transform.position - b.transform.position); if (b != me && d.magnitude < 2) { NamEol(3, 1.4f); if (me.jit) me.jit.Bump(d.sqrMagnitude > .01f ? d.normalized : me.transform.forward, .7f); }
    }
    // 얼굴이랑 옷이 허옇게. 판이 없어질 때까지 뚝뚝 떨어짐
    IEnumerator UyuHeureum(Baeu b)
    {
        float k = 1; var mut = UyuMut.Of(b.folk); mut.ssit = false; for (float t = 0; b && (han is { n: TteN.Uyu } || t < 6); t += Time.deltaTime) { mut.k = mut.ssit ? Mathf.MoveTowards(mut.k, 0, Time.deltaTime * 1.6f) : Mathf.Min(1, t / .12f); if (t < 14 && Random.value < Time.deltaTime * 9 * (1 - t / 14)) { var o = b.transform.position + Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward * .13f + Vector3.up * Random.Range(.4f, 1.15f); Bichum.Honja(() => Ch.Spray(o, Vector3.down * .4f, .05f, 2, .014f, .5f, new Color(.99f, .98f, .93f, .95f), true)); } yield return null; }
        for (; b && k > 0; k -= Time.deltaTime / 3) { mut.k = mut.ssit ? Mathf.MoveTowards(mut.k, 0, Time.deltaTime * 1.6f) : Mathf.Max(.02f, k); yield return null; } if (mut) mut.k = 0;
    }
    IEnumerator UyuMajeum() { tteMeom = true; if (Jikjeop) DnBom(false); dnGo = true; boy.walk.busy = true; me.folk.speed = 0; UyuNaeryeo(); DnKeys(); ttePan?.Yeokhal("터짐", 1); var f = me.transform.forward; var p = me.transform.position; bool ap = false; float cy = boy.cam.yaw; foreach (float gk in new[] { 0, 35f, -35, 70, -70 }) { var e = Quaternion.Euler(0, gk, 0) * f; bool mak = !Gil.Open(p + e * .8f) || !Gil.Open(p + e * 1.5f); foreach (var n in nam.Values) if (n.b) { var q = Ground(n.b.transform.position - p); float a = Vector3.Dot(q, e); mak |= a is > .1f and < 3 && (q - e * a).magnitude < .5f; } if (mak) continue; ap = true; eye.Fix(p + e * 2.0f + Vector3.up * .86f, p + Vector3.up * .66f, 44); break; }      /* 뒤집어쓴 얼굴은 저도 보고 웃게 앞에서 */ StartCoroutine(After(.45f, () => { if (me) DnMalhae(me, Malssi.Get("나", "우유터짐", "Dongne"), 3); })); NamEol(3, 2.4f); yield return ChNeom(me, -f); if (!me) yield break; yield return new WaitForSeconds(.9f); if (ap && boy) { eye.Free(cy); boy.cam.Jump(); } if (!tteMeom) yield break; tteMeom = false; boy.walk.busy = false; dnGo = false; }

    // 바닥에 튄 자국
    Transform uyuBadak; Transform UyuJaguk(Vector3 c)
    {
        if (!uyuBadak) uyuBadak = new GameObject("우유 자국").transform; var g = new GameObject("우유 자국").transform; g.SetParent(uyuBadak, false); var v = new List<Vector3>(); var t = new List<int>(); float s = Random.value * 9;
        void Dung(Vector3 o, float r, int n) { int k = v.Count; v.Add(o); for (int i = 0; i < n; i++) { float a = i * 6.2832f / n, q = r * (1 + .11f * Mathf.Sin(a * 4 + s) + .07f * Mathf.Sin(a * 7 + s * 2) + .04f * Mathf.Sin(a * 13 + s * 3)); v.Add(o + new Vector3(Mathf.Cos(a) * q, 0, Mathf.Sin(a) * q)); } for (int i = 0; i < n; i++) { t.Add(k); t.Add(k + 1 + (i + 1) % n); t.Add(k + 1 + i); } }
        Dung(Vector3.zero, .42f, 90); for (int i = 0; i < 11; i++) { float a = i * .5712f + s, r = Random.Range(.66f, 1.15f); Dung(new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r), Random.Range(.025f, .085f), 22); } for (int i = 0; i < v.Count; i++) { var w = c + v[i]; float y = Gil.Floor(w, c.y); v[i] = new Vector3(w.x, (y > -50 && Mathf.Abs(y - c.y) < .2f ? y : c.y) + .010f, w.z); }
        var m = new Mesh { name = "우유 자국" }; m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); g.gameObject.AddComponent<MeshFilter>().sharedMesh = m; var mr = g.gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = Cm(new Color32(252, 250, 240, 255), .55f); mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return g;
    }

    UyuGap uyuGap;
    // 우유갑. 든 애 손 위에서 부풀고 떪. 얼마나 남았나는 숫자로 안 알려 줌
    [DefaultExecutionOrder(95)] class UyuGap : MonoBehaviour
    {
        public Iyagi i; Transform t; Vector3 ap; int nu = -1; float o = 1, ph, kim; AudioSource ear;
        void Start() { t = Stuff.One.Make("milk"); t.SetParent(transform, false); foreach (var c in t.GetComponentsInChildren<Collider>()) Destroy(c); ear = gameObject.AddComponent<AudioSource>(); ear.spatialBlend = 1; ear.minDistance = 1.5f; ear.maxDistance = 18; ear.playOnAwake = false; transform.localScale = Vector3.zero; }
        void LateUpdate()
        {
            var h = i ? i.han : null; if (h == null || h.n != TteN.Uyu) { Destroy(gameObject); return; } var b = h.dan != 2 || h.mu == UyuNo ? null : h.mu == NaB ? me : NamB(h.mu); if (!b || !b.isActiveAndEnabled) { transform.localScale = Vector3.zero; nu = -1; return; }
            float dt = Time.deltaTime, u = Mathf.Clamp01(h.muT / Mathf.Max(1, h.muS)); var p = b.folk.palm.position + Vector3.up * .03f; if (nu != h.mu) { ap = nu < 0 ? p + Vector3.up * .3f : transform.position; o = 0; nu = h.mu; } o = Mathf.MoveTowards(o, 1, dt / .16f); transform.position = Vector3.Lerp(ap, p, o) + Vector3.up * (Mathf.Sin(o * 3.14f) * .12f);
            float was = ph; ph += dt * Mathf.Lerp(.9f, 7.5f, u * u); float s = Mathf.Abs(Mathf.Sin(ph * 3.14f)), keu = 1 + .75f * u * u + .16f * (.25f + u) * s; transform.localScale = new Vector3(keu * (1 + .2f * u), 1 + .35f * u * u + .05f * s, keu * (1 + .2f * u)) * 1.25f; transform.rotation = b.transform.rotation * Quaternion.Euler(Mathf.Sin(ph * 9) * 9 * u, 24, Mathf.Sin(ph * 11 + 1) * 11 * u);
            if (Mathf.Floor(ph) > Mathf.Floor(was)) Bichum.Honja(() => Sfx.Play(ear, "tok", .16f + .34f * u, .62f + .75f * u)); if ((kim -= dt) < 0) { kim = Mathf.Lerp(.5f, .12f, u); var q = transform.position + Vector3.up * .08f; Bichum.Honja(() => Ch.Spray(q, Vector3.up * .22f, .06f, 1, .09f + .07f * u, 1, new Color(.80f, .84f, .50f, .34f), false)); }
        }
    }
#if MAKCHA_TEST
    bool UyuBot(Han h, Gi na)
    {
        if (na.sang != 0) { if (Random.value < .02f) botS = Random.Range(-180, 180f); boy.cam.yaw = botS; IyTest.Keys(UnityEngine.InputSystem.Key.W); return false; } bool sul = h.mu == NaB; Baeu o = null; float r = 99; foreach (var (g, b) in TteDa_()) { if (b == me || g.sang != 0 || !sul && g.id != h.mu) continue; float d = Ground(b.transform.position - me.transform.position).magnitude; if (d < r) { r = d; o = b; } }
        if (!o) { IyTest.Keys(); return false; } var v = Ground(o.transform.position - me.transform.position) * (sul ? 1 : -1); if (!sul) { v = v.normalized * Mathf.Max(0, 7 - r) + Ground(h.at - me.transform.position) * .35f + Quaternion.Euler(0, 90, 0) * v.normalized * Mathf.Sin(Time.time * .7f + NaB) * 2; if (r > 6.5f && v.magnitude < 1.5f) { IyTest.Keys(); return false; } }
        if (Ground(me.transform.position - botP).magnitude > .4f) { botP = me.transform.position; botT = Time.time; } if (Time.time - botT > .8f) v = Quaternion.Euler(0, NaB % 2 == 0 ? 75 : -75, 0) * v; boy.cam.yaw = Yaw_(v); IyTest.Keys(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift); return sul && r < 1.35f && Random.value < .2f;
    }
#endif
}
#endif
