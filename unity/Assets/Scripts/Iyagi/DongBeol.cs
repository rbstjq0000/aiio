#if EOL
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 떼 놀이 벌칙. 모을 때 "진 사람 등 두드리기"를 고르면, 끝나고 진 편에서 하나가 허리를 숙이고 나머지가 둘러서서 등을 두드림
// 두두두두 두드리다가 "하나, 둘, ……셋!"에 한꺼번에 팡. 셋은 언제 나올지 모름. 맞는 애도 셋 소리를 듣고 먼저 튀면 다들 허공을 침. 미리 움찔하면 못 튐
// 편지 81: 0 토닥(어느 손), 1 팡(셋 듣고 걸린 때), 2 튐(걸린 때), 3 움찔
public partial class Iyagi
{
    class Beol { public int dae; public float t0, set; public readonly Dictionary<int, float> pang = new Dictionary<int, float>(); public float twi = 9; public bool umjjil; }
    static Beol beolP; public static int tteBeol;      // tteBeol은 시험. 늘 벌칙을 걺
    static void BeolGeolgi()
    {
        Jeonseon.Deutgi[81] = (from, r) =>
        {
            int op = r.ReadByte(); float a = r.ReadSingle(); var b = beolP; if (b == null || !one || !me) return; if (float.IsNaN(a)) return;
            if (op == 0) one.BeolTodak(b, NamB(from), false); else if (op == 1) { b.pang[from] = a; one.BeolTodak(b, NamB(from), true); } else if (op == 2) b.twi = a; else if (op == 3) b.umjjil = true;
        };
    }
    static void BeolBonae(int op, float a = 0) { if (MulBo_) Jeonseon.Bonae(81, w => { w.Write((byte)op); w.Write(a); }); }
    // 누가 맞나. 진 사람 가운데 제일 못한 애
    static int BeolGoreugi(Han h) { if (tteBeol > 1) return tteBeol - 2; var l = h.g.FindAll(q => !q.igim); if (l.Count == 0 || l.Count == h.g.Count) return 255; int m = l.Min(q => q.jeom); l.RemoveAll(q => q.jeom > m); return l[Random.Range(0, l.Count)].id; }

    static readonly Acting.Pose BeolDae = new Acting.Pose().Hip(0, -.05f, -.10f, 52).Back(16, 0, 0, 12, 0, 0).Head(-34).Hand(.115f, .33f, .10f, -.115f, .33f, .10f).Elbow(.9f, .9f).Foot(.10f, 0, -.02f, -.10f, 0, .03f),
        BeolSeo = new Acting.Pose().Hip(0, -.05f, -.03f, 16).Back(9, 0, 0, 9, 0, 0).Head(6).Foot(.09f, 0, .05f, -.09f, 0, -.05f), BeolHeo = new Acting.Pose().Hip(0, -.12f, .10f, 38).Back(20, 0, 0, 14, 0, 0).Head(-18).Hand(.18f, .34f, .30f, -.18f, .34f, .30f).Foot(.09f, 0, .16f, -.09f, .03f, -.18f).Tip(0, 30);

    Transform BeolPpyeo(Baeu b, string n) { foreach (var t in NamMom.Ppyeo(b)) if (t.name == n) return t; return b.transform; }
    void BeolTodak(Beol b, Baeu who, bool keuge)
    {
        var d = b.dae == NaB ? me : NamB(b.dae); if (!d) return; bool mat = !keuge || b.twi > 8 || b.pang.TryGetValue(who == me ? NaB : who ? NamId(who) : -1, out float p) && p < b.twi; if (!mat) { Sfx.Play(who ? who.ear : d.ear, "hwik", .25f, .9f); return; }
        Sfx.Play(d.ear, "teok", keuge ? .7f : .28f, Random.Range(.9f, 1.15f) * (keuge ? .8f : 1)); if (keuge) Sfx.Play(d.ear, "kung", .35f, 1.5f); if (d != me || !me.act) return; float k = keuge ? 1 : .32f; me.act.Kick(1, -.9f * k); me.act.Kick(6, 90 * k); me.act.Kick(9, 70 * k); me.act.Kick(12, -120 * k + Random.Range(-30, 30f) * k);
    }

    // 폴짝폴짝 만세. 놀이가 시키는 것이라 안 끊김. 기다려도 되고 그냥 흘려도 됨
    IEnumerator Hwanho(float sec) { if (!me || gamKang) yield break; gamKang = true; DnGam(me, 0, (int)Gm.Manse); gamDa.TryGetValue(me, out var g); for (float t = 0; t < sec && dong && me; t += Time.deltaTime) yield return null; gamKang = false; if (g != null) g.kkeun = true; }

    IEnumerator BeolHagi(Han h, float t0)
    {
        if (NaB != h.beol && !NamB(h.beol)) yield break; var b = beolP = new Beol { dae = h.beol, t0 = t0, set = 7.0f + .55f + h.beolS / 255f * 1.35f }; bool nae = b.dae == NaB; bool Is() => dong && me && beolP == b && han is { dan: 3 } && (nae || NamB(b.dae)); float T() => Real.Now - b.t0;
        Note($"벌칙 시작 {System.DateTime.Now:ss.fff} t {T():0.00}"); yield return Fade(true, .2f); if (!me) yield break; for (float w = 0; w < .6f && gamDa.ContainsKey(me); w += Time.deltaTime) yield return null; if (me.jit) me.jit.Clear(); me.act.Off(); foreach (var g in me.folk.grip) g.w = 0; Lock(); DnKeys(); boy.walk.busy = true;
        var at = Gil.Near(h.n == TteN.Kkok ? new Vector3(-1.4f, 0, -3.4f) : h.at); at.y = Here_; float yaw = BeolYaw(at); var fw = Quaternion.Euler(0, yaw, 0) * Vector3.forward; var c = at + fw * .12f; var l = h.g.FindAll(q => q.id != b.dae && (q.id == NaB || NamB(q.id))).ConvertAll(q => q.id); l.Sort(); int k = l.IndexOf(NaB), nn = l.Count; float[] gak = nn switch { <= 2 => new float[] { 90, -90 }, 3 => new float[] { 90, -90, 180 }, 4 => new float[] { 66, -66, 126, -126 }, 5 => new float[] { 62, -62, 112, -112, 180 }, 6 => new float[] { 52, -52, 97, -97, 142, -142 }, _ => new float[] { 48, -48, 92, -92, 136, -136, 180 } }; float ga = gak[Mathf.Clamp(k, 0, gak.Length - 1)];
        var se_ = c + Quaternion.Euler(0, yaw + ga, 0) * Vector3.forward * (nn > 5 ? .58f : .52f); if (nae) { me.Put(at, yaw); me.act.Go(BeolDae, 9); } else { me.Put(se_, yaw + ga + 180); me.act.Go(BeolSeo, 9); } if (ttePan) ttePan.gameObject.SetActive(true);
        var e = c + Quaternion.Euler(0, yaw + (nae ? 7 : 12), 0) * Vector3.forward * (nae ? 1.62f : 1.75f) + Vector3.up * (nae ? .62f : 2.15f); eye.Fix(e, c + Vector3.up * (nae ? .66f : .62f), 50); ttePan?.Keuge(""); yield return null; yield return Fade(false, .2f);
        Baeu dae = nae ? me : NamB(b.dae); Transform ch = BeolPpyeo(dae, "Chest"), sp = BeolPpyeo(dae, "Spine"); float[] s = { 9, 9 }; int son_ = 0, was = 0; bool chim = false, twim = false; float botT = Random.Range(.1f, .5f), botS = Random.Range(.16f, .5f), botD = Random.value < .6f ? Random.Range(.12f, .38f) : 9, pT = 9;
        Vector3 Deung(int i) { float u = Mathf.Abs(ga) < 70 ? .95f : Mathf.Abs(ga) > 120 ? .2f : .6f; var p = Vector3.Lerp(sp.position, ch.position, u) + Vector3.up * .105f; return p + me.transform.right * (i == 0 ? .055f : -.055f) - me.transform.forward * .03f; }
        boy.talk.Hint(nae ? "Space" : "왼쪽 단추", nae ? "셋에 튀기" : "두드리기"); me.Face(nae ? 3 : 5);
        while (Is() && T() < b.set + .8f)
        {
            yield return null; if (!me) yield break; float dt = Time.deltaTime, t = T(); int dan = t < 6.2f ? 0 : t < 7.0f ? 1 : t < b.set ? 2 : 3; if (dan != was) { was = dan; Note($"벌칙 단계 {dan} {System.DateTime.Now:ss.fff} t {t:0.00} 셋 {b.set:0.00}"); ttePan?.Keuge(dan == 1 ? "하나" : dan == 2 ? "둘" : "셋!"); Sfx.Play(boy.ear, dan == 3 ? "tak" : "tok", dan == 3 ? .6f : .35f, dan == 3 ? 1.1f : .9f); }
            bool nul = Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame || Pad.Kb != null && Pad.Kb.spaceKey.wasPressedThisFrame || Pad.Gm != null && Pad.Gm.buttonSouth.wasPressedThisFrame;
#if MAKCHA_TEST
            if (bot) { botT -= dt; if (nae) nul = dan == 3 && !twim && t - b.set > botD; else if (dan == 0 && botT < 0) { botT = Random.Range(.09f, .22f); nul = true; } else if (dan == 3 && !chim && t - b.set > botS) nul = true; }
#endif
            if (nae) { if (nul && !twim && !b.umjjil) { if (dan == 3) { twim = true; b.twi = t - b.set; BeolBonae(2, b.twi); pT = 0; me.act.Go(new Acting.Pose().Hip(0, .04f, .02f, 6).Back(-4, 0, 0, -6, 0, 0).Head(-8).Hand(.34f, .96f, .06f, -.34f, .96f, .06f).Foot(.06f, .16f, .10f, -.06f, .05f, -.20f).Tip(-20, 40), 11); Sfx.Play(me.ear, "hwik", .35f, 1.2f); } else if (dan > 0) { b.umjjil = true; BeolBonae(3); me.act.Kick(1, .8f); me.act.Kick(12, 90); NamEol(4, .8f); } } if (twim && pT < .24f) { pT += dt; if (me.cc && me.cc.enabled) me.cc.Move(fw * 3.4f * dt); else me.transform.position += fw * 3.4f * dt; } continue; }
            if (nul && dan == 0) { s[son_] = 0; son_ ^= 1; BeolBonae(0); BeolTodak(b, me, false); } else if (nul && !chim && dan > 0) { chim = true; s[0] = s[1] = 0; if (dan == 3) { b.pang[NaB] = t - b.set; BeolBonae(1, t - b.set); StartCoroutine(After(.06f, () => BeolTodak(b, me, true))); } else { BeolBonae(0); BeolTodak(b, me, false); NamEol(4, .8f); } }
            for (int i = 0; i < 2; i++) { s[i] += dt; var d = Deung(i); bool kk = dan > 0 && !chim || chim && s[i] < .3f; float up = dan > 0 && !chim ? .30f : .17f; var wi = d + Vector3.up * up - me.transform.forward * .04f + me.transform.right * (dan > 0 && !chim ? i == 0 ? .10f : -.10f : 0); float u = s[i] < .06f ? s[i] / .06f : s[i] < (chim ? .28f : .09f) ? 1 : 1 - Ease_(Mathf.Clamp01((s[i] - (chim ? .28f : .09f)) / .14f)); Son1(me, i, Vector3.Lerp(wi, d, u), 1); Kkida.Jwi(me, i, .04f); Kkida.Bada(me, i, new Vector3(i == 0 ? -.25f : .25f, -1, .15f)); }
            me.Look(dae.transform.position + Vector3.up * .6f);
        }
        boy.talk.Hint(); if (me) { Son1(me, 0, Rest_(me, 0), 0); Son1(me, 1, Rest_(me, 1), 0); me.Look((Baeu)null); }
        if (Is())
        {
            int mat = b.pang.Count(q => q.Value < b.twi); Note($"벌칙 끝 맞은 이 {b.dae} 팡 {string.Join(" ", b.pang.OrderBy(q => q.Key).Select(q => q.Key + ":" + q.Value.ToString("0.00")))} 튐 {b.twi:0.00} 맞음 {mat}");
            if (nae) { if (mat > 0) { me.act.Go(BelNae, 6); Sfx.Play(me.ear, "kung", .25f, 1.3f); me.Face(3); DnMalhae(me, Malssi.Get("나", "등맞음", "Dongne"), 3); } else { me.act.Off(); me.Turn(yaw + 180); me.Face(5); DnMalhae(me, Malssi.Get("나", "등피함", "Dongne"), 3); StartCoroutine(Hwanho(1.5f)); } }
            else if (chim && b.pang.ContainsKey(NaB) && b.pang[NaB] >= b.twi) { me.act.Go(BeolHeo, 9); if (me.jit) me.jit.Bump(Vector3.forward, .4f); me.Face(4); if (k == 0) DnMalhae(me, Malssi.Get("나", "등헛침", "Dongne"), 3); } else { me.act.Off(); me.Face(mat > 0 ? 5 : 1); if (mat > 0) StartCoroutine(Hwanho(1.5f)); }
            var lk = c + Vector3.up * .5f + fw * .25f; yield return Over_(.45f, u => { u = Ease_(u); eye.Slide(Vector3.Lerp(e, e + (e - lk) * .42f, u), Vector3.Lerp(c + Vector3.up * .64f, lk, u)); }); yield return new WaitForSeconds(1.2f);
        }
        if (beolP == b) beolP = null; if (me) { me.act.Off(); me.Face(0); me.Look((Baeu)null); } eye.Free(me ? me.transform.eulerAngles.y : 0);
    }
    // 얼굴이 트인 쪽을 보게. 화면이 벽에 안 막히는 쪽을 여덟 군데에서 고름. 모두 같은 자리에서 재니 다 같은 답이 나옴
    float BeolYaw(Vector3 at) { float best = -1, y0 = 0; for (int i = 0; i < 8; i++) { float y = i * 45, m = 9; foreach (float d in new[] { 7f, 12 }) { var h = at + Vector3.up * .7f; var e = at + Quaternion.Euler(0, y + d, 0) * Vector3.forward * 2.9f + Vector3.up * 1.5f; m = Mathf.Min(m, Physics.Linecast(h, e, out var q, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !q.collider.GetComponentInParent<FolkAnim>() ? q.distance : 9); } foreach (float d in new[] { 0f, 90, 180, 270 }) if (!Gil.Open(at + Quaternion.Euler(0, y + d, 0) * Vector3.forward * .6f)) m -= .5f; if (m > best + .01f) { best = m; y0 = y; } } return y0; }
}
#endif
