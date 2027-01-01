#if EOL
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 벨튀. 101호 초인종을 누르면 몇 초 뒤에 할아버지가 문을 벌컥 열고 나옴. 누른 애가 아니라 그때 눈에 보이는 애가 걸려서 현관 앞에 무릎 꿇고 손 들기
// 걸렸나는 저마다 제 몸만 봄. 누구를 쳐다보나는 누른 애가 보낸 씨앗으로 다 같이 똑같이 굴려서 따로 안 보냄
// 편지 69: 0 누름(씨앗, 몇 초 뒤), 1 걸림, 2 다 섬, 3 팔 내리다 들킴, 4 기다리는 동안 또 누름
public partial class Iyagi
{
    class BelPan { public int nu, ssi, dan, bom = -1; public float dwi, t; public readonly SortedSet<int> geol = new SortedSet<int>(), kkeut = new SortedSet<int>(); public Baeu hal; public Transform mun; }
    static BelPan bel; static float belJi = -99; static int belN; bool belNa, belPal;
    static readonly Vector3 BelBal = new Vector3(-7.45f, .18f, -3.55f), BelSeo = new Vector3(-8.75f, .18f, -3.25f), BelAp = new Vector3(-9, .18f, -.55f);
    static readonly Acting.Pose BelDeul = new Acting.Pose().Hip(0, -.332f, -.008f, 2).Back(-2, 0, 0, -3, 0, 0).Head(4).Hand(.225f, .775f, .03f, -.225f, .775f, .03f).Elbow(2.2f, 2.2f, 0, 0).Foot(0, .108f, -.44f, 0, .108f, -.44f).Tip(165, 165),
        BelNae = new Acting.Pose().Hip(0, -.338f, -.015f, 7).Back(9, 0, 0, 7, 0, 0).Head(8).Hand(.095f, .300f, .125f, -.095f, .300f, .125f).Elbow(1.2f, 1.2f, .3f, .3f).Foot(0, .108f, -.44f, 0, .108f, -.44f).Tip(165, 165);
    static void BelGeolgi()
    {
        bel = null; belN = 0; belJi = -99; Jit.bel = () => one ? one.BelNul() : false; Jeonseon.Deutgi[69] = (from, r) =>
        {
            byte k = r.ReadByte(); if (k == 0) { int s = r.ReadInt32(); float d = r.ReadSingle(); if (one && one.scene == "Dan" && bel == null) one.BelSijak(from, s, d); return; }
            if (bel == null || !one) return; if (k == 1) bel.geol.Add(from); else if (k == 2) bel.kkeut.Add(from); else if (k == 3) one.BelHon(from); else if (k == 4) one.BelDing();
        };
    }
    static void BelBonae(byte k) { if (MulBo_) Jeonseon.Bonae(69, w => w.Write(k)); }
    // 초인종 단추에 손이 닿은 때. 연달아 누를수록 언제 나올지 모름
    bool BelNul()
    {
        if (!dong || scene != "Dan") return false; if (bel != null) { if (bel.dan == 0) { BelDing(); BelBonae(4); } return true; } belN = Time.time - belJi < 80 ? belN + 1 : 0; float d = belN == 0 ? Random.Range(2.7f, 3.4f) : Random.Range(1.3f, 5.2f); int s = Random.Range(1, 1 << 30); if (MulBo_) Jeonseon.Bonae(69, w => { w.Write((byte)0); w.Write(s); w.Write(d); }); BelSijak(NaB, s, d);
        if (Random.value < .6f) StartCoroutine(After(.5f, () => DnMalhae(me, Malssi.Get("나", "벨튀", "Dongne")))); return true;
    }
    void BelDing() { var p = new GameObject("띵동").AddComponent<AudioSource>(); p.transform.position = new Vector3(-7.77f, 1.26f, -2.9f); p.spatialBlend = .8f; p.minDistance = 2.5f; p.maxDistance = 24; p.rolloffMode = AudioRolloffMode.Linear; Sfx.Bip(p, 1320, 1320, .3f, .12f); StartCoroutine(After(.3f, () => { if (p) Sfx.Bip(p, 1050, 1050, .5f, .12f); })); Destroy(p.gameObject, 2); }
    void BelSijak(int nu, int ssi, float dwi) { bel = new BelPan { nu = nu, ssi = ssi, dwi = dwi }; belJi = Time.time; BelDing(); StartCoroutine(BelHaeng(bel)); }
    string BelMal(BelPan b, string ttae, int k) { var l = Malssi.All("할아버지", ttae, "Dongne"); return l.Length == 0 ? "" : l[new System.Random(b.ssi + k).Next(l.Length)]; }
    void BelHon(int id) { if (bel?.hal) { var s = BelMal(bel, "벨튀 팔", bel.bom * 7 + id + (int)(Time.time - belJi)); if (NamB(id) is { } x) bel.hal.Look(x); DnMalhae(bel.hal, s); } }

    // 문짝은 구운 모형에 붙어 있어서 그 앞에 똑같은 것을 세워 여닫음. 안은 등 켜 놓은 마루
    Transform BelMun_()
    {
        var g = new GameObject("101호 문").transform; g.position = new Vector3(-7.935f, .18f, -3.55f); var cheol = Stuff.One.Plain(new Color32(127, 154, 148, 255), .5f); var teul = Stuff.One.Plain(new Color32(150, 148, 138, 255), .3f);
        Transform Sang(Transform p, Vector3 at, Vector3 k, Material m) { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(o.GetComponent<Collider>()); o.transform.SetParent(p, false); o.transform.localPosition = at; o.transform.localScale = k; o.GetComponent<Renderer>().sharedMaterial = m; return o.transform; }
        foreach (int s in new[] { -1, 1 }) Sang(g, new Vector3(.06f, 1.03f, s * .515f), new Vector3(.14f, 2.10f, .05f), teul); Sang(g, new Vector3(.06f, 2.085f, 0), new Vector3(.14f, .05f, 1.08f), teul);
        var t = new Texture2D(48, 96, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color[48 * 96];
        for (int y = 0; y < 96; y++) for (int x = 0; x < 48; x++)
        {
            float u = x / 47f, v = y / 95f, q = Mathf.Clamp01(1 - ((u - .5f) * (u - .5f) * 2.2f + (v - .86f) * (v - .86f) * .9f)); var c = v < .20f ? new Color(.46f, .30f, .17f) : new Color(.80f, .71f, .52f); if (v >= .20f && v < .235f) c = new Color(.38f, .26f, .16f); if (u > .62f && v > .05f && v < .44f) c = (v > .41f ? new Color(.58f, .40f, .24f) : new Color(.42f, .28f, .16f)) * (Mathf.Abs(u - .81f) < .012f ? .6f : 1); if (u < .30f && v > .20f && v < .80f) c = new Color(.50f, .36f, .22f) * (u > .27f ? .7f : 1); if (v < .09f && u > .12f && u < .55f) c = new Color(.50f, .22f, .18f); if (u > .44f && u < .56f && v > .58f && v < .74f) c = new Color(.93f, .90f, .82f) * (v > .69f ? .7f : 1); px[y * 48 + x] = c * (.35f + q * .95f); px[y * 48 + x].a = 1;
        }
        t.SetPixels(px); t.Apply(); var bm = new Material(Stuff.One.star); bm.SetTexture("_BaseMap", t); bm.SetColor("_BaseColor", Color.white); var bq = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(bq.GetComponent<Collider>()); bq.transform.SetParent(g, false); bq.transform.localPosition = new Vector3(0, 1.03f, 0); bq.transform.localRotation = Quaternion.Euler(0, 90, 0); bq.transform.localScale = new Vector3(.98f, 2.06f, 1); bq.GetComponent<Renderer>().sharedMaterial = bm; bq.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var h = new GameObject("경첩").transform; h.SetParent(g, false); h.localPosition = new Vector3(-.02f, 0, -.49f); Sang(h, new Vector3(0, 1.03f, .49f), new Vector3(.04f, 2.06f, .98f), cheol); Sang(h, new Vector3(-.045f, .97f, .87f), new Vector3(.06f, .05f, .05f), Stuff.One.Plain(new Color32(196, 190, 176, 255), .7f)); Sang(h, new Vector3(-.022f, 1.44f, .49f), new Vector3(.012f, .03f, .03f), Stuff.One.Plain(new Color32(40, 38, 36, 255), .4f));
        var l = new GameObject("마루 등").AddComponent<Light>(); l.transform.SetParent(g, false); l.transform.localPosition = new Vector3(-.45f, 1.5f, 0); l.type = LightType.Point; l.color = new Color(1, .84f, .60f); l.range = 3.2f; l.intensity = 0; l.shadows = LightShadows.None; g.gameObject.SetActive(false); return g;
    }
    // 할아버지 눈에 내가 보이나. 벽, 우편함, 화단 뒤에 숨으면 안 보임
    bool BelBoim(Baeu h) { var e = h.Top - Vector3.up * .16f; foreach (float y in new[] { 1.12f, .70f }) { var p = me.transform.position + Vector3.up * y; var d = p - e; float far = d.magnitude; d.y = 0; if (far > 7.5f || far > 1.6f && Vector3.Angle(d, h.Fore) > 82) continue; if (!Physics.Linecast(e, p, 1 << 4, QueryTriggerInteraction.Ignore)) return true; } return false; }

    IEnumerator BelHaeng(BelPan b)
    {
        bool Is() => dong && bel == b && scene == "Dan" && b.hal; var mun = b.mun = BelMun_(); var gy = mun.Find("경첩"); var deung = mun.GetComponentInChildren<Light>(true); var h = b.hal = Spawn("ajeo9", "할아버지"); if (!h) { bel = null; yield break; } Enlist(h); h.big = true; h.Put(BelBal, 270, true); h.gameObject.SetActive(false);
        IEnumerator Yeo(float a, float c, float sec) { for (float t = 0; t < sec && mun; t += Time.deltaTime) { float u = 1 - Mathf.Pow(1 - t / sec, 3); gy.localRotation = Quaternion.Euler(0, Mathf.Lerp(a, c, u), 0); deung.intensity = Mathf.InverseLerp(0, 70, Mathf.Lerp(a, c, u)) * 1.5f; yield return null; } if (mun) gy.localRotation = Quaternion.Euler(0, c, 0); }
        yield return new WaitForSeconds(b.dwi); if (!Is()) goto kkeut; mun.gameObject.SetActive(true); h.gameObject.SetActive(true); Sfx.Play(h.ear, "tagak", .8f, .7f); b.dan = 1; StartCoroutine(Yeo(0, 104, .34f)); Sfx.Play(h.ear, "creak", .5f, .8f); yield return null; if (!Is()) goto kkeut; h.GoGil(0, 1.5f, new Vector3(-8.3f, .18f, -3.5f), BelSeo); DnMalhae(h, BelMal(b, "벨튀 문", 1)); h.Face(5);
        // 이 동안 보이는 애는 걸림. 문이 열리자마자는 봐줌
        for (float t = 0; t < 2.7f && Is(); t += Time.deltaTime) { if (t > 1.9f) h.Look(new Vector3(-9 + Mathf.Sin((t - 1.9f) * 8) * 2.5f, 1.2f, 3)); if (t > .35f && !belNa && free && !dnGo && !game && !TteHaneun && me && BelBoim(h)) { belNa = true; b.geol.Add(NaB); BelBonae(1); StartCoroutine(BelBeol(b)); } yield return null; }
        for (float t = 0; t < .35f; t += Time.deltaTime) yield return null; if (!Is()) goto kkeut;
        if (b.geol.Count == 0) { h.Look((Vector3?)null); DnMalhae(h, BelMal(b, "벨튀 없음", 2)); h.Do("허리손", 1.6f); yield return new WaitForSeconds(2.1f); }
        else
        {
            b.dan = 2; DnMalhae(h, BelMal(b, "벨튀 잡음", 3)); h.Go(BelAp, 0); var g = new System.Random(b.ssi); yield return new WaitForSeconds(2.6f); var l = b.geol.ToList(); float s = 0;
            while (Is() && s < 40) { b.geol.RemoveWhere(q => q != NaB && !NamB(q)); if (b.geol.All(b.kkeut.Contains)) break; b.bom = l[g.Next(l.Count)]; float gi = 1.3f + (float)g.NextDouble() * 1.7f; if (b.kkeut.Contains(b.bom)) continue; var x = NamBa(b.bom); if (!x) { l.Remove(b.bom); if (l.Count == 0) break; continue; } h.Look(x); var d = x.transform.position - h.transform.position; h.Turn(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); for (float t = 0; t < gi; t += Time.deltaTime) { s += Time.deltaTime; yield return null; } }
            if (!Is()) goto kkeut; b.bom = -1; h.Look((Vector3?)null); DnMalhae(h, BelMal(b, "벨튀 끝", 4)); yield return new WaitForSeconds(1.5f);
        }
        if (!Is()) goto kkeut; b.dan = 3; h.Go(BelSeo); for (float t = 0; t < 5 && Is() && h.Going; t += Time.deltaTime) yield return null; if (!Is()) goto kkeut; h.GoGil(null, 1.2f, new Vector3(-8.2f, .18f, -3.5f), BelBal); for (float t = 0; t < 3 && Is() && h.Going; t += Time.deltaTime) yield return null; yield return Yeo(104, 0, .28f); if (Is()) Sfx.Play(h.ear, "shut", .8f, .8f); yield return new WaitForSeconds(.3f);
        kkeut: if (h) Off(h); if (mun) Destroy(mun.gameObject); if (bel == b) { bel = null; belJi = Time.time; }
    }

    // 걸린 애. 왼쪽 단추를 누르고 있으면 팔을 듦. 오래 들면 팔이 떨리다가 툭 떨어짐. 할아버지가 딴 애를 볼 때 몰래 내리고 쉬어야 함
    IEnumerator BelBeol(BelPan b)
    {
        bool Is() => dong && bel == b && scene == "Dan" && me; dnGo = true; if (Jikjeop) DnBom(false); DnSonbiugi(); if (JulTta) JulNoha(); else JulHaesan(); Lock(); me.folk.speed = 0; if (me.jit) me.jit.Play("움찔"); NamEol(3, 1.2f); yield return new WaitForSeconds(.5f); if (Is()) { me.Look(b.hal); DnMalhae(me, Malssi.Get("나", b.nu == NaB ? "벨튀 내가" : "벨튀 억울", "Dongne")); } yield return new WaitForSeconds(.8f);
        if (!Is()) goto kkeut; int n = b.geol.Count, k = b.geol.ToList().IndexOf(NaB); var at = new Vector3(-9 + (k - (n - 1) * .5f) * .66f, 0, 1.75f); at.y = Gil.Floor(at, .1f); if (at.y < -50) at.y = 0; me.Look((Baeu)null); me.Go(at, 0, true); for (float t = 0; t < 4.5f && Is() && me.Going; t += Time.deltaTime) yield return null; if (!Is()) goto kkeut; if (Ground(me.transform.position - at).magnitude > .3f) me.Put(at, 0); else me.Turn(0); yield return new WaitForSeconds(.3f);
        {
            var e = new Vector3(-8.35f, 1.30f, 5.3f); var m = new Vector3(-9, .88f, 1.2f); boy.cam.shot = new Pose(e, Quaternion.LookRotation(m - e)); boy.cam.shotFov = 34 + n * 2.2f; boy.cam.shooting = true; boy.talk.Hint("왼쪽 단추 꾹", "팔 들기"); me.act.Go(BelNae, 4); Sfx.Play(me.ear, "kung", .2f, 1.5f); bool deul = false; float him = 0, nam_ = 9, bomT = 0, ttuk = 0, mok = 0, s = 0; belPal = false;
            while (Is() && nam_ > 0 && s < 30)
            {
                yield return null; float dt = Time.deltaTime; s += dt; nam_ -= dt; ttuk -= dt; mok -= dt; bool nul = ttuk <= 0 && (Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Kb != null && Pad.Kb.spaceKey.isPressed || belPal); him = nul ? him + dt / 4.2f : Mathf.Max(0, him - dt / 1.5f); if (him > 1) { ttuk = .9f; him = .55f; nul = false; Sfx.Play(me.ear, "flap", .25f, .9f); NamEol(4, 1); }
                if (nul != deul) { deul = nul; me.act.Go(deul ? BelDeul : BelNae, deul ? 5 : 4, .8f); if (deul) Sfx.Play(me.ear, "hwik", .12f, 1.3f); } if (deul && him > .45f) { me.act.Kick(15, Random.Range(-1, 1f) * him * .9f); me.act.Kick(18, Random.Range(-1, 1f) * him * .9f); me.act.Kick(12, Random.Range(-1, 1f) * him * 30); }
                bomT = b.bom == NaB ? bomT + dt : 0; bool nat = me.act.Palm.y < me.Top.y - .16f; if (bomT > .5f && nat && mok <= 0 && s > 1) { mok = 2; nam_ = Mathf.Min(nam_ + 3, 12); BelBonae(3); BelHon(NaB); if (me.jit) me.jit.Bump(Vector3.forward, .25f); NamEol(3, 1); }
            }
        }
        kkeut: belNa = false; belPal = false; if (bel == b) { b.kkeut.Add(NaB); BelBonae(2); } boy.talk.Hint(); boy.cam.shooting = false; if (me) me.act.Off(); Free(); dnGo = false;
    }
#if MAKCHA_TEST
    // 친구가 하는 짓을 다른 창에서 지켜보기(손님 창에 dongS=ttabo, 방장 창에는 kki 같은 것). 나는 안 보이게 비켜 있고 화면만 친구를 따라다님
    IEnumerator TtaboSiheom()
    {
        while (!NamB(0)) yield return null; yield return new WaitForSeconds(.5f); if (Jikjeop) DnBom(false); dnGo = true; Lock(); foreach (var r in me.GetComponentsInChildren<Renderer>()) r.enabled = false; float a = 30, mak = 9, jT = 0; Vector3 c = default; var l = new[] { 30f, -30, 65, -65, 100, -100, 150, -150, 180 }; foreach (var k in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (k.name == "지갑") k.enabled = false;
        while (dong)
        {
            var b = NamB(0); if (!b) { yield return null; continue; } var f = b.transform.position; var m = b.transform.Find("x") ? f : f + Vector3.up * .62f; var hd = b.Top - Vector3.up * .15f; bool Mak(float y, out Vector3 e) { e = f + Quaternion.Euler(0, b.transform.eulerAngles.y + y, 0) * new Vector3(0, 0, 1.55f) + Vector3.up * 1.15f; return Physics.Linecast(hd, e, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) || Physics.CheckSphere(e, .08f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); }
            bool mk = Mak(a, out var ee); mak = mk ? mak + Time.deltaTime : 0; if (mak > .3f || (ee - c).sqrMagnitude > 9) { foreach (float y in l) if (!Mak(y, out var q)) { a = y; ee = q; mak = 0; break; } c = ee; } c = Vector3.Lerp(c, ee, 1 - Mathf.Exp(-14 * Time.deltaTime)); boy.cam.shot = new Pose(c, Quaternion.LookRotation((m + hd) / 2 - c)); boy.cam.shotFov = 48; boy.cam.shooting = true; if ((jT -= Time.deltaTime) < 0) { jT = 1; Note($"따라봄 자리 {f:0.00} 머리 {b.Top.y:0.00} 엉 {BelPpyeo(b)} 화면 {c:0.00}"); } me.transform.position = f + Vector3.up * -3; yield return null;
        }
    }
    // 자세 재 보기(dongS=jase). dongW에 "엉덩이y/z/숙임/발x/y/z/발끝"을 _로 이어 적으면 하나씩 옆이랑 앞에서 보여 줌
    IEnumerator JaseSiheom()
    {
        yield return new WaitForSeconds(1); Lock(); int i = 0; foreach (var s in dongW.Split('_'))
        {
            var v = s.Split('/').Select(q => float.Parse(q, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); var p = new Acting.Pose().Hip(0, v[0], v[1], v[2]).Hand(.225f, .775f, .03f, -.225f, .775f, .03f).Elbow(2.2f, 2.2f, 0, 0).Foot(v[3], v[4], v[5], -v[3], v[4], v[5]).Tip(v[6], v[6]); me.act.Go(p, 5); foreach (float y in new[] { 90f, 0 }) { var f = me.transform.position; var e = f + Quaternion.Euler(0, me.transform.eulerAngles.y + y + 12, 0) * new Vector3(0, .42f, 1.9f); boy.cam.shot = new Pose(e, Quaternion.LookRotation(f + Vector3.up * .36f - e)); boy.cam.shotFov = 30; boy.cam.shooting = true; yield return new WaitForSeconds(1.1f); IyTest.Pic($"jase_{i:00}_{y:0}"); Note($"자세 {i} {s} {BelPpyeo(me)}"); yield return new WaitForSeconds(.2f); } i++;
        }
        Note("자세 시험 끝");
    }
    // 시험(dongS=bel, Dan). 손님 하나가 누르고 튀고, 나머지는 현관 앞에 서 있음. dongW=sum이면 다 숨음
    static string BelPpyeo(Baeu b) { var a = NamMom.Ppyeo(b); var h = System.Array.Find(a, t => t.name == "Hips"); var f = System.Array.Find(a, t => t.name == "FootL"); var k = System.Array.Find(a, t => t.name is "LegLL" or "ShinL" or "LegL2"); return h ? $"[{h.parent.name} {h.parent.lossyScale.y:0.0} {h.parent.parent.name} 엉{h.position.y - b.transform.position.y:0.00} 발{f.position.y - b.transform.position.y:0.00}]" : "엉덩이 없음 " + string.Join(",", a.Take(8).Select(t => t.name)); }
    IEnumerator BelSiheom()
    {
        for (float t = 0; t < 25 && nam.Values.Count(q => q.b) < 1; t += Time.deltaTime) yield return null; yield return new WaitForSeconds(2); int na = Jeonseon.Na; Note($"친구 {nam.Values.Count(q => q.b)}"); int p0 = nam.Values.Count(q => q.b) > 0 ? 1 : 0;
        for (int k = 0; k < 2; k++)
        {
            if (na == p0) { me.Put(new Vector3(-8.3f, .18f, -2.76f), 90); boy.cam.yaw = 200; boy.cam.Jump(); yield return new WaitForSeconds(2); BelNul(); me.Go(new Vector3(-12.5f, 0, 1.1f), 0, true); } else { me.Put(new Vector3(-9 + (na - 1) * .7f, 0, 2.6f + na % 2 * .5f), 180); boy.cam.yaw = 200; boy.cam.Jump(); yield return new WaitForSeconds(2); } if (dongW == "sum" && na != p0) me.Go(new Vector3(-12.5f - na * .5f, 0, 1.1f), 0, true);
            for (float t = 0; t < 6 && bel == null; t += Time.deltaTime) yield return null; float u = 0; while (bel != null && u < 45) { u += .5f; yield return new WaitForSeconds(.5f); if (belNa) belPal = bel != null && (bel.bom == NaB || Random.value < .3f); if (bel != null && (int)(u * 2) % 4 == 0) Note($"벨튀 {bel.dan} 걸림 {string.Join(",", bel.geol)} 끝 {string.Join(",", bel.kkeut)} 봄 {bel.bom} 나 {belNa} {me.transform.position} 바닥 {Gil.Floor(me.transform.position, .1f):0.00} 엉 {me.folk.transform.position.y:0.00} 손 {me.act.Palm.y:0.00} 머리 {me.Top.y:0.00} 뼈 {string.Join(" ", nam.Where(q => q.Value.b).Select(q => BelPpyeo(q.Value.b)).Prepend(BelPpyeo(me)))} 할 {(bel.hal ? bel.hal.transform.position.ToString("0.0") : "")}"); } Note($"벨 끝 {u:0} free {free} dnGo {dnGo}"); yield return new WaitForSeconds(2);
        }
        Note("벨튀 시험 끝");
    }
#endif
}
#endif
