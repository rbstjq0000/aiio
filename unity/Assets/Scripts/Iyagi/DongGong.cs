#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네의 공이랑 굴러다니는 것. 줍기, 던지기, 차기, 받기. 나도 애들도 같은 길을 씀
//   손짓은 하나: 왼쪽 단추를 누른 채 앞으로 휙. 들었으면 던지고 발 앞에 있으면 참. 민 빠르기가 그대로 세기
public partial class Iyagi
{
    class Gong1 { public DongSesang.Mul m; public GongPan.Gong g; public Transform t; public Baeu deun, chan; public float chaT = 9, won; public bool ga, nal; public AudioSource ear; public float ws, jabT, meotT, wiT; public Vector3 wiP; public bool wi; public Vector3? namP; public Quaternion namQ; public int chKk, chGi; public Gol1 golE; public Deul1 dl; }      // chan 마지막에 차거나 던진 사람, ga 누가 주우러 가는 중, nal 던져서 날아가는 중
    readonly List<Gong1> gongDa = new List<Gong1>(); Gong1 sonGong; readonly Hwik dnHw = new Hwik(); bool dnNul; float dnNulT;

    Gong1 DnNoki(DongSesang.Mul m)
    {
        var jo = GongPan.Of(m.k); Transform t; if (SimDa(m.k)) t = SimMul_(m.k); else if (m.k == Rc) t = RcMo.Make().transform; else if (m.k == 47) t = RoboMo.Make().Gulleo(); else if (DeulMo.Da(m.k)) t = DeulMo.Make(m.k); else if (m.k == -1) t = ChNol.Ball(new Color32(214, 64, 52, 255), .17f); else if (m.k == -2) t = Stuff.One.Make("milk"); else { var g = new GameObject(Purse.Names[m.k]); g.AddComponent<MeshFilter>().sharedMesh = Meok.Look_(m.k, out var mt); g.AddComponent<MeshRenderer>().sharedMaterials = mt; t = g.transform; }
        // 가운데가 공 한가운데에 오게
        var up = new GameObject("굴러다니는 것").transform; var bb = SimDa(m.k) || m.k == Rc || m.k == 47 || DeulMo.Da(m.k) ? default : t.GetComponent<MeshFilter>().sharedMesh.bounds; t.SetParent(up, false); float k = 1; if (jo.r > 0) k = jo.r * 2 / Mathf.Max(.0001f, bb.size.x * t.localScale.x); t.localScale *= k; t.localPosition = -Vector3.Scale(m.k is 47 or 48 || DeulMo.Da(m.k) ? jo.mid : bb.center, t.localScale);
        var o = new Gong1 { m = m, t = up }; if (DeulMo.Da(m.k)) o.dl = DeulJunbi(o, t, jo.mid); o.ear = up.gameObject.AddComponent<AudioSource>(); o.ear.spatialBlend = .75f; o.ear.minDistance = 1.8f; o.ear.maxDistance = 30; gongDa.Add(o); var nb = m.deun == "나" ? me : NamB(NamNum(m.deun)); if (nb) { up.position = m.p; DnDeum(nb, o); } else { if (!m.deun.StartsWith("손님")) m.deun = ""; float y = Gil.Floor(m.p, Here_); var p = m.p; p.y = Mathf.Max(p.y, (y > -50 ? y : Here_) + .15f); o.g = gpan.Neoki(m.id, m.k, p, Vector3.zero, m.q, up); } return o;
    }
    static readonly Dictionary<int, (string s, float p)> DnSori = new Dictionary<int, (string, float)> { { -1, ("tok", .72f) }, { 33, ("teok", .95f) }, { 8, ("tok", 1.7f) }, { -2, ("sabak", 1.5f) }, { Rc, ("rcbak", 1) } };
    void DnKung(GongPan.Gong g, float v) { var o = gongDa.Find(q => q.g == g); if (o == null) return; var (s, p) = DnSori.TryGetValue(o.m.k, out var so) ? so : ("clack", 1.5f); Sfx.Play(o.ear, s, Mathf.Clamp01(v * .075f) * .7f, p * Random.Range(.94f, 1.07f)); }
    Gong1 DnGakka(float r) { Gong1 o = null; var p = me.transform.position; foreach (var q in gongDa) { if (q.deun || q.g == null || SimDa(q.m.k) || q.m.k == Rc) continue; var d = q.g.P - p; if (d.y > 1.1f || d.y < -.5f || q.g.him > 0 && q.g.gt < .8f) continue; d.y = 0; if (d.magnitude < r) { r = d.magnitude; o = q; } } return o; }

    // ── 손에 들기 ──
    static bool Du(Gong1 o) => SimDa(o.m.k) || o.m.k is Rc or 47 or 48 or DeulMo.Chong || GongPan.Of(o.m.k).r > .05f; static float Ban(Gong1 o) { if (SimDa(o.m.k)) return .108f; if (o.m.k == Rc) return .135f; if (o.m.k is 47 or 48) return .064f; if (o.m.k == DeulMo.Chong) return .05f; var j = GongPan.Of(o.m.k); return j.r > 0 ? j.r : Mathf.Clamp(j.box.x / 2, .008f, .05f); }
    Vector3 DnSonjari(Baeu b, bool du = true) => Nae(b, du ? 0 : .11f, du ? .70f : .74f, du ? .27f : .22f);
    void DnDeum(Baeu b, Gong1 o) { if (gpan == null) return; if (o.g != null) { gpan.Ppaegi(o.g); o.g = null; } o.deun = b; o.nal = false; o.ws = 0; if (b == me) { sonGong = o; MulJip(o); Sibeom_("동네던지기"); } else if (sonGong == o) { sonGong = null; foreach (var g in me.folk.grip) g.w = 0; } }
    void DnNoha(Gong1 o, Vector3 p, Vector3 v) { if (gpan == null) return; var b = o.deun; o.deun = null; if (b) { foreach (var g in b.folk.grip) g.w = 0; if (b == me) sonGong = null; o.chan = b; } o.chaT = 0; o.g = gpan.Neoki(o.m.id, o.m.k, p, v, o.t.rotation, o.t); if (o.dl?.b) { o.g.ddeu = o.dl.el; o.g.hwi = o.dl.ru; } if (b) gpan.Tong(o.g, b.transform); if (b == me) { o.m.deun = ""; MulNota(o); } }
    void DnDeul(Gong1 o, float dt)
    {
        var b = o.deun; if (b && b != me && NamId(b) >= 0) { MulNamDeum(o, dt); return; } if (!b || !b.isActiveAndEnabled) { if (MulBo_ && o.m.deun.StartsWith("손님")) { MulChiwo(o); return; } o.deun = null; o.m.deun = ""; if (sonGong == o) sonGong = null; if (o.g == null) o.g = gpan.Neoki(o.m.id, o.m.k, o.t.position + Vector3.up * .05f, Vector3.zero, o.t.rotation, o.t); return; } if (o.won > 0 || o.dl != null) return; bool du = Du(o); o.ws = Mathf.MoveTowards(o.ws, 1, dt * 5); var to = (SimDa(o.m.k) ? SimJari(b) : DnSonjari(b, du)) + Vector3.up * (Mathf.Sin(Time.time * 9) * .008f * Mathf.Min(1, b.folk.speed)); o.t.position = Vector3.Lerp(o.t.position, to, 1 - Mathf.Exp(-24 * dt)); o.t.rotation = Quaternion.Slerp(o.t.rotation, b.transform.rotation, 1 - Mathf.Exp(-10 * dt)); DnJapgi(b, o, o.t.position, o.ws);
    }
    void DnJapgi(Baeu b, Gong1 o, Vector3 p, float w) { bool du = Du(o); float h = Ban(o); var r = b.folk.grip[0]; r.w = w; r.ext = .04f; r.spread = .9f; r.at = p + b.transform.right * (du ? h * .88f : .012f) - Vector3.up * (du ? h * .1f : h * .4f); if (du) { var l = b.folk.grip[1]; l.w = w; l.ext = .04f; l.spread = .9f; l.at = p - b.transform.right * h * .88f - Vector3.up * h * .1f; } }

    IEnumerator DnJup(Baeu b, Gong1 o)
    {
        if (o.deun || o.g == null) yield break; bool na = b == me; if (na) { if (Jikjeop) DnBom(false); dnGo = true; boy.walk.busy = true; b.folk.speed = 0; } var d = Ground(o.g.P - b.transform.position); if (d.magnitude > .05f) b.transform.rotation = Quaternion.LookRotation(d); b.act.Go(Acting.Pick, 3.4f); bool ok = false; var a = b.act.Palm;
        for (float t = 0; t < .30f; t += Time.deltaTime) { if (!b) yield break; if (o.deun || o.g == null) break; float u = Ease_(t / .30f); DnJapgi(b, o, Vector3.Lerp(a, o.g.P, u), Mathf.Min(1, u * 2)); if (Ground(o.g.P - b.transform.position).magnitude > 1.1f) break; ok = t > .2f; yield return null; }
        if (ok && !o.deun && o.g != null) { Sfx.Play(b.ear, "tok", .16f, 1.3f); DnDeum(b, o); o.ws = 1; } else foreach (var g in b.folk.grip) g.w = 0; b.act.Off(); yield return new WaitForSeconds(.12f); if (na) { boy.walk.busy = false; dnGo = false; }
    }
    // from에서 to까지 포물선으로 가는 빠르기. ppa가 크면 낮고 빠르게
    static Vector3 DnPo(Vector3 from, Vector3 to, float ppa) { var d = to - from; float T = Mathf.Clamp(Ground(d).magnitude / (5.5f * ppa) + .16f, .28f, 1.4f); return new Vector3(d.x / T, d.y / T + 4.9f * T, d.z / T); }
    IEnumerator DnDeonjim(Baeu b, Gong1 o, Vector3 v)
    {
        if (o.deun != b) yield break; bool na = b == me; if (na) { dnGo = true; boy.walk.busy = true; b.folk.speed = 0; } bool du = Du(o); o.won = 1; var f = Ground(v).sqrMagnitude > .01f ? Ground(v).normalized : b.transform.forward; var p0 = o.t.position; b.act.Go(new Acting.Pose().Hip(.01f, -.03f, -.05f, -6, 22).Back(-6, 10, 0, -6, 12, 0).Hand(.20f, 1.02f, -.10f, du ? .02f : -.14f, du ? 1.0f : .74f, du ? -.02f : .24f).Foot(.03f, 0, -.10f, -.03f, 0, .10f).Tip(8, 0, 24, -4), 4.6f);
        yield return Over_(.18f, u => { if (!b) return; b.transform.rotation = Quaternion.RotateTowards(b.transform.rotation, Quaternion.LookRotation(f), 900 * Time.deltaTime); o.t.position = Vector3.Lerp(p0, Nae(b, du ? .03f : .18f, 1.06f, -.04f), Ease_(u)); DnJapgi(b, o, o.t.position, 1); }); if (!b) yield break;
        b.act.Go(new Acting.Pose().Hip(-.01f, -.06f, .08f, 18, -16).Back(12, -8, 0, 10, -10, 0).Hand(.02f, .80f, .42f, -.24f, .60f, -.08f).Foot(.03f, .01f, -.14f, -.04f, 0, .12f).Tip(34, 0, 10, 0), 6.5f); Sfx.Play(b.ear, "whoosh", .28f, 1.25f); var p1 = o.t.position; yield return Over_(.06f, u => { if (b) { o.t.position = Vector3.Lerp(p1, Nae(b, .05f, 1.04f, .36f), u); DnJapgi(b, o, o.t.position, 1 - u * .5f); } }); if (!b) yield break; if (o.deun != b) { o.won = 0; b.act.Off(); if (na) { boy.walk.busy = false; dnGo = false; } yield break; }      // 그사이 뺏김
        DnNoha(o, o.t.position, v); o.nal = true; o.won = 0; o.g.b.angularVelocity = b.transform.right * Random.Range(4f, 12f); if (na) MulNota(o); yield return new WaitForSeconds(.24f); if (b) b.act.Off(); if (na) { boy.walk.busy = false; dnGo = false; }
    }
    // 작은 장난감은 멀리서 보면 안 보여서 카메라가 낮게 붙어 따라감. 걸으면 풀림
    Gong1 dnBo; float dnBoT, dnBoY; Vector3 dnBoP; static bool Jageun(Gong1 o) => GongPan.Of(o.m.k).r < .05f && GongPan.Of(o.m.k).box.magnitude < .25f;
    void DnBogi(Gong1 o) { if (!Jageun(o)) return; dnBo = o; dnBoT = 0; dnBoP = o.t.position; dnBoY = me.transform.eulerAngles.y - 38; }
    void DnBoda(float dt)
    {
        if (dnBo == null) return; dnBoT += dt; var o = dnBo; bool geot = !dnGo && Pad.Move.magnitude > .3f; if (!o.t || geot || dnBoT > 9 || o.deun == null && o.g != null && o.g.meom > 1.6f && dnBoT > 2.2f || black || game || Jikjeop) { dnBo = null; boy.cam.shooting = false; return; }
        dnBoP = Vector3.Lerp(dnBoP, o.t.position, 1 - Mathf.Exp(-9 * dt)); var r = Quaternion.Euler(27, dnBoY, 0); var c = dnBoP + Vector3.up * .05f; float far = .60f + Mathf.Min(.45f, GongPan.Of(o.m.k).box.magnitude * 2.2f) + Mathf.Clamp(Ground(dnBoP - me.transform.position).magnitude * .25f, 0, .5f); if (Physics.SphereCast(c, .08f, r * Vector3.back, out var h, far, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>()) far = Mathf.Max(.45f, h.distance); boy.cam.shot = new Pose(c + r * Vector3.back * far, r); boy.cam.shotFov = 38; boy.cam.shooting = true;
    }
    // 내려놓기. 쪼그려 바닥에 대고 놓음. 스스로 가는 것은 민 만큼 감겨서 앞으로 감
    IEnumerator DnNaeryeo(Baeu b, Gong1 o, Vector3 f, float him)
    {
        if (o.deun != b || gpan == null) yield break; bool na = b == me; if (na) { dnGo = true; boy.walk.busy = true; b.folk.speed = 0; } o.won = 1; if (na) DnBogi(o); var j = GongPan.Of(o.m.k); f = Ground(f).normalized; b.act.Go(Acting.Pick, 3.0f); var p0 = o.t.position; var q0 = o.t.rotation; bool nup = o.dl?.c; /* 물총은 옆으로 눕혀 놓음 */ var q1 = Quaternion.LookRotation(f) * (nup ? Quaternion.Euler(0, 0, 84) : Quaternion.identity); var qm = Quaternion.LookRotation(f); float hu = j.ga == 1 ? .06f + .10f * him : 0; Vector3 Jari() { var p = b.transform.position + f * .30f + b.transform.right * .06f; float y = Gil.Floor(p, b.transform.position.y); p.y = (y > -50 ? y : b.transform.position.y) + (j.r > 0 ? j.r : nup ? j.box.x / 2 + .012f : j.box.y / 2) + .002f; return p; } bool ak = Physics.Linecast(b.transform.position + Vector3.up * .25f, b.transform.position + Vector3.up * .25f + f * .36f, ~(1 << 2), QueryTriggerInteraction.Ignore); if (ak) f *= .55f;
        yield return Over_(.42f, u => { if (!b) return; b.transform.rotation = Quaternion.RotateTowards(b.transform.rotation, qm, 700 * Time.deltaTime); u = Ease_(u); o.t.SetPositionAndRotation(Vector3.Lerp(p0, Jari(), u), Quaternion.Slerp(q0, q1, u)); DnJapgi(b, o, o.t.position, 1); }); if (!b) yield break;
        if (hu > 0) { Sfx.Play(b.ear, "tagak", .3f, 1.6f); yield return Over_(.16f + .14f * him, u => { if (b) { o.t.position = Jari() - f * hu * Ease_(u); DnJapgi(b, o, o.t.position, 1); } }); if (!b) yield break; }
        o.won = 0; DnNoha(o, o.t.position, Vector3.zero); o.g.him = j.ga == 4 ? him == .2f ? 0 : Mathf.Max(.1f, him) : j.ga > 0 ? Mathf.Clamp01(.25f + .75f * him) : 0; if (na) MulNota(o); Sfx.Play(b.ear, "tok", .22f, 1.5f); yield return new WaitForSeconds(.12f); foreach (var g in b.folk.grip) g.w = 0; b.act.Off(); yield return new WaitForSeconds(.2f); if (na) { boy.walk.busy = false; dnGo = false; }
    }
    // 차기. 다리를 뒤로 뺐다 앞으로. 발이 닿는 순간 공이 나감
    IEnumerator DnChaneun(Baeu b, Gong1 o, Vector3 v, System.Action<Gong1> dwi = null)
    {
        if (o.g == null) yield break; bool na = b == me; if (na) { dnGo = true; boy.walk.busy = true; b.folk.speed = 0; } var f = Ground(v).normalized; float s = Mathf.InverseLerp(3, 12, v.magnitude); var fo = b.folk; b.act.Kick(1, .5f); float T = .12f + .05f * s; for (float t = 0; t < T; t += Time.deltaTime) { b.transform.rotation = Quaternion.RotateTowards(b.transform.rotation, Quaternion.LookRotation(f), 1000 * Time.deltaTime); fo.fold[0] = .22f * Mathf.Sin(t / T * 1.57f); fo.lean = -5 * t / T; yield return null; if (!b) yield break; }
        if (o.g != null && o.g.b && Ground(o.g.P - b.transform.position).magnitude < .95f) { o.g.V = v; gpan.Tong(o.g, b.transform); o.g.b.angularVelocity = Vector3.Cross(Vector3.up, f) * v.magnitude / Mathf.Max(.03f, Ban(o)) * .5f; o.chan = b; o.chaT = 0; o.nal = false; Sfx.Play(o.ear, o.m.k == -2 ? "sabak" : Du(o) ? "teok" : "tok", .35f + .5f * s, 1.12f - .22f * s); dwi?.Invoke(o); if (na) MulNota(o); } b.act.Kick(1, -1.5f - s);
        for (float t = 0; t < .2f; t += Time.deltaTime) { float u = t / .2f; fo.fold[0] = Mathf.Lerp(.22f, -.20f, Mathf.Min(1, u * 2.5f)) * (1 - Mathf.Clamp01(u * 2 - 1)); fo.lean = Mathf.Lerp(-5, 4, u) * (1 - u); yield return null; if (!b) yield break; } fo.fold[0] = 0; fo.lean = 0; if (na) { boy.walk.busy = false; dnGo = false; }
    }

    // ── 내 손 ──
    void DnSon(float dt, Gong1 o)
    {
        if (sonGong?.dl != null) { if (!dnGo) DeulSon(dt); return; }
        if (SimJung) { if (dnHint != "") { dnHint = ""; boy.talk.Hint(); } return; }
        bool nul = Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.rightTrigger.isPressed; if (!nul) { if (dnNul && dnNulT < .22f && sonGong != null && dnNulT > 0) StartCoroutine(DnNaeryeo(me, sonGong, me.transform.forward, .2f)); dnNul = false; dnNulT = 0; dnHw.Clear(); }
        // 날아오는 것 받기. 누르고 있으면 손에 들어옴
        if (nul && sonGong == null) foreach (var q in gongDa) if (q.g != null && q.nal && (q.chan != me || q.dl?.b && q.chaT > .7f) && Ground(q.g.P - me.transform.position).magnitude < (q.dl?.b ? 1.05f : .75f) && q.g.P.y > Here_ + .3f && q.g.P.y < Here_ + (q.dl?.b ? 1.85f : 1.6f)) { if (Jikjeop) DnBom(false); DnBatgi(me, q); return; }
        int ga_ = sonGong != null ? GongPan.Of(sonGong.m.k).ga : 0; var h = ga_ > 0 ? "굴리기" : sonGong != null ? "던지기" : o != null && !Jageun(o) ? "차기" : ""; if (h != dnHint) { dnHint = h; if (h == "") boy.talk.Hint(); else if (sonGong != null) { var hw = ga_ == 1 ? "뒤로 당겼다 놓기" : ga_ == 2 ? "걸리기" : ga_ == 3 ? "폴짝" : h; if (sonGong.m.k < 0 || sonGong.m.juin != "나") boy.talk.Hint("누른 채 휙", hw, "톡", "내려놓기"); else boy.talk.Hint("누른 채 휙", hw, "톡", "내려놓기", "G", "넣기"); } else boy.talk.Hint("누른 채 휙", h); } if (sonGong != null && Pad.Bag) { DnNeoki(); return; }
        if (!nul || sonGong == null && (o == null || Jageun(o))) return; if (!dnNul) { dnNul = true; dnNulT = 0; dnHw.Clear(); } dnNulT += dt; if (!dnHw.Step(Pad.Stroke(), Vector2.up, dt)) return; float pw = dnHw.power, sd = dnHw.side; dnNul = false; dnNulT = -9; var f = Quaternion.Euler(0, boy.cam.yaw + sd * 34, 0) * Vector3.forward;
        if (Jikjeop) DnBom(false); if (sonGong != null && ga_ > 0) StartCoroutine(DnNaeryeo(me, sonGong, f, pw)); else if (sonGong != null) { float up = Mathf.Lerp(16, 30, pw) - Mathf.Clamp(boy.cam.pitch - 17, -14, 25) * .7f; StartCoroutine(DnDeonjim(me, sonGong, (f * Mathf.Cos(up * .01745f) + Vector3.up * Mathf.Sin(up * .01745f)) * Mathf.Lerp(3.5f, 12, pw) * (sonGong.m.k == Rc ? .4f : sonGong.m.k is 47 or 48 ? .6f : 1))); } else { float up = 5 + 24 * pw * pw; StartCoroutine(DnChaneun(me, o, (f * Mathf.Cos(up * .01745f) + Vector3.up * Mathf.Sin(up * .01745f)) * Mathf.Lerp(3.2f, 13.5f, pw))); }
    }
    // 가게나 기계를 만지기 시작하면 손부터 비움. 내 작은 장난감은 주머니로, 공은 발 뒤에. 안 그러면 든 공이 상자를 가리고 손이 겹침. 심부름 쟁반은 그대로
    public static void DnSonbiugi()
    {
        var i = one; var o = i ? i.sonGong : null; if (o == null || i.SimJung || o.won > 0) return; if (o.m.k >= 0 && o.m.juin == "나") { i.DnNeoki(); return; }
        var p = me.transform.position; var d = -me.transform.forward; foreach (float a in new[] { 0f, 55, -55, 100, -100 }) { var q = Quaternion.Euler(0, a, 0) * -me.transform.forward; if (Gil.Open(p + q * .45f)) { d = q; break; } } i.DnNoha(o, p + d * .40f + Vector3.up * (Ban(o) + .06f), Vector3.zero); o.chan = null;
    }
    string dnHint = ""; void Sibeom_(string s) { }
    void DnBatgi(Baeu b, Gong1 o) { DnDeum(b, o); o.ws = 1; Sfx.Play(b.ear, "chak", .35f, .9f); if (b.jit) b.jit.Bump(-b.transform.forward, .35f); }
    // 도로 주머니에. 큰 고무공이랑 우유갑은 주머니에 안 들어감
    void DnNeoki() { var o = sonGong; if (o == null || o.m.k < 0 || o.m.juin != "나") return; if (MulBo_) { int id = o.m.id; Jeonseon.Bonae(21, w => w.Write(id)); } if (o.dl?.c) chMul = o.dl.c.mul; foreach (var g in me.folk.grip) g.w = 0; sonGong = null; se.mul.Remove(o.m); gongDa.Remove(o); Destroy(o.t.gameObject); Purse.Give(o.m.k, 1); Sfx.Play(boy.ear, "rustle", .35f, 1.3f); boy.talk.Hint(); dnHint = ""; }
    // 주머니에서 공을 꺼내면 혼자 노는 판 말고 진짜로 손에 듦
    static bool DnGaro(int k) => (k is 8 or 33 || DeulMo.Da(k)) && DnDeulgi(k) || k == Rc && RcKkeonae(); static bool DnDeulgi(int k) { if (!dong || one == null || gpan == null || !GongPan.Doe(k)) return false; var i = one; if (i.sonGong != null) return true; Purse.Give(k, -1); var m = se.Neoki(k, i.scene, me.transform.position, "나"); m.deun = "나"; MulDa(m); DnJeojang(); i.DnNoki(m); Sfx.Play(i.boy.ear, "rustle", .3f, 1.2f); return true; }

    // ── 매 장 ──
    void DnGong(float dt)
    {
        RcT(dt); if (gol.Count > 0) ChGolT(dt); gpan.Step(dt); if (!black && !game && gpan.bak.Count > 0) foreach (var (bg, bk, bp, bv) in gpan.bak) DnBak(bg, bk, bp, bv); gpan.Geurim(); RcCam(dt); foreach (var q in gongDa) ChKkoriT(q); MulGori(dt); DnBoda(dt); for (int i = gongDa.Count - 1; i >= 0; i--) { var o = gongDa[i]; o.chaT += dt; if (o.deun || o.g == null) { if (o.deun && o.deun != me && o.m.juin == "나" && o.won <= 0) boy.talk.Pyo(o.deun.transform.position + Vector3.up * 1.78f, "내 것"); DnDeul(o, dt); continue; } if (o.nal && o.g.ttang && o.chaT > .5f) o.nal = false; if (!black && !game) DnBaneung(o, dt); DnWiE(o, dt); }
    }
    // 손이 안 닿는 데 얹힌 것은 이름이 떠서 밑에서도 찾음
    void DnWiE(Gong1 o, float dt)
    {
        var p = o.t.position; if (p.y < Here_ + 1.7f || (p - o.wiP).sqrMagnitude > .0016f) { o.wiP = p; o.wiT = 0; o.wi = false; return; } float a = o.wiT; o.wiT += dt; if (a < 1.5f && o.wiT >= 1.5f) o.wi = gpan.gal != null && !gpan.gal(p); if (o.wi && !black && !game && !dnGo && Ground(p - me.transform.position).magnitude < 9) boy.talk.Pyo(p + Vector3.up * .32f, o.m.k < 0 ? o.g.j.n : Purse.Names[o.m.k]);
    }
    // 굴러가던 것이 내 몸에 부딪힘. 남이 굴리던 것이면 그 순간부터 내가 굴림(안 그러면 몸으로 막은 공이 도로 지나감). 세게 맞으면 움찔, 대포알이면 벌렁
    void DnBak(GongPan.Gong g, float kk, Vector3 at, Vector3 v)
    {
        var o = gongDa.Find(q => q.g == g); if (o != null && o.g.rc != null) { RcBak(o, at, v); return; } if (o == null || o.deun || o == mol || o.chan == me && o.chaT < .5f) return; var d = at - me.transform.position; float h = d.y; d.y = 0; if (h < -.1f || h > 1.45f || d.magnitude > .17f + Mathf.Max(Ban(o), .03f) + .09f || Vector3.Dot(v, d) > 0) return;
        if (MulBo_ && o.m.jansu != Jeonseon.Na) { MulNota(o); o.jabT = .7f; } float s = v.magnitude; bool keun = Du(o);
#if MAKCHA_TEST
        if (nanOn) Note($"몸에 닿음 {o.g.j.n} 빠르기 {s:0.0} 세기 {kk:0.0} 높이 {h:0.00}");
#endif
        if (o.dl?.b) { GalKong(o, d, h, s); return; } if (kk < 3 || s < (keun ? 4.5f : 7)) return; var mil = -d.normalized; SimKkwang(mil, keun ? .17f : .06f); Sfx.Play(o.ear, keun ? "teok" : "tok", .6f, keun ? 1.15f : 1.5f); if (me.jit) me.jit.Bump(mil, keun ? Mathf.Clamp(s * .1f, .4f, 1.3f) : .2f);
        if (dnGo || !free || Jikjeop || !keun) { NamEol(3, .8f); return; } if (s > 11 && h > .2f) StartCoroutine(DnBeolleong(mil)); else { me.jit?.Play("움찔"); NamEol(3, 1); }
    }
    IEnumerator DnBeolleong(Vector3 mil) { dnGo = true; boy.walk.busy = true; me.folk.speed = 0; ChNoa(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, mil); yield return ChNeom(me, mil); if (!me) yield break; boy.walk.busy = false; dnGo = false; }
    // 굴러오거나 날아오면 옆에 있던 애가 받아서 되차거나 되던짐. 멈춰 있으면 제일 놀고 싶은 애가 가서 참
    void DnBaneung(Gong1 o, float dt)
    {
        var p = o.g.P; float v = o.g.V.magnitude; if (o.chaT > .35f && v > .7f) foreach (var a in ae)
            {
                if (!DnHanga(a) || a.b == o.chan && o.chaT < 1.2f) continue; var d = p - a.b.transform.position; float h = d.y; d.y = 0; if (d.magnitude > .60f || h > 1.35f || h < -.2f) continue;
                if (o.nal && h > .4f && v < 9 && Random.value < .35f + Seonggyeok.Of(a.s.who).som * .6f) { DnBatgi(a.b, o); StartCoroutine(DnBadun(a, o)); return; }
                if (v > 5 && h > .30f) { o.g.V = d.normalized * v * .28f + Vector3.up * 1.4f; Sfx.Play(o.ear, "teok", .6f, 1.2f); var dir = -d.normalized; if (a.b.jit) a.b.jit.Bump(dir, 1.1f); a.b.Face(3); o.chaT = 0; StartCoroutine(DnMajeum(a, o.chan)); return; }
                o.g.V *= .12f; a.gong = o; StartCoroutine(DnDoe(a, o)); return;
            }
        if (o.ga || o.g.motga || o.g.him > 0 || !(GongPan.Of(o.m.k).r > 0 || o.m.k == -2) || o.g.meom < .5f && v > .9f) return; float me_ = Ground(p - me.transform.position).magnitude; if (me_ < 1.3f && o.g.meom < 5) return; if (o.g.meom < .5f) return; Ae who = null; float best = .12f; foreach (var a in ae) { if (!DnHanga(a) || a.jil < .25f) continue; float far = Ground(p - a.b.transform.position).magnitude; if (far > 11) continue; float s = a.jil * (.4f + Seonggyeok.Of(a.s.who).geup) * (1.3f - far / 11) * (o.m.k == -2 ? .35f : 1); if (s > best) { best = s; who = a; } } if (who != null && Random.value < dt * 1.6f) StartCoroutine(DnGaseo(who, o));
    }
    bool DnHanga(Ae a) => a.b && a.b.isActiveAndEnabled && !a.bappa && !a.b.Tago && !a.b.frozen && a.b.kkeul == null && a.il != "나가기" && a.il != "모임";
    // 누구한테 보낼까. 방금 준 사람이 먼저, 멀면 가까운 딴 애
    Baeu DnBadeul(Ae a, Gong1 o) { bool Ok(Baeu b) => b && b != a.b && b.isActiveAndEnabled && !b.Tago && Ground(b.transform.position - a.b.transform.position).magnitude is > 1.2f and < 13; if (Ok(o.chan) && Random.value < .75f) return o.chan; Baeu q = null; float best = 99; foreach (var b in All) if (Ok(b) && !b.big) { float d = Ground(b.transform.position - a.b.transform.position).magnitude * Random.Range(.6f, 1.4f) * (b == me ? .55f : 1); if (d < best) { best = d; q = b; } } return q; }
    // 데굴데굴 굴러가서 그 사람 앞에서 서게. 앞에 턱이나 낮은 것이 있으면 띄워서 넘김
    Vector3 DnBaljul(Gong1 o, Vector3 d) { d.y = 0; float far = d.magnitude; var p = o.g.P; bool teok = gpan != null && !gpan.Teum(p, p + d.normalized * Mathf.Min(far, 3)); return d.normalized * (Mathf.Sqrt(2.3f * far) + 1.1f) * (teok ? .85f : 1) + Vector3.up * (teok ? 3.1f : Mathf.Min(1.6f, .3f + far * .12f)); }
    IEnumerator DnDoe(Ae a, Gong1 o)
    {
        a.bappa = true; a.b.Halt(); a.b.follow = null; a.jil -= .10f; a.b.Look(o.t.position); var to = DnBadeul(a, o); yield return new WaitForSeconds(Random.Range(.22f, .5f)); if (!a.b) yield break; if (o.g != null && !o.deun && Ground(o.g.P - a.b.transform.position).magnitude < .85f) { var d = to ? Ground(to.transform.position - o.g.P) : a.b.transform.forward * 5; if (to) a.b.Look(to); d = Quaternion.Euler(0, Random.Range(-14f, 14f) * (1.1f - Seonggyeok.Of(a.s.who).som), 0) * d; yield return DnChaneun(a.b, o, o.m.k == 8 ? DnBaljul(o, d) * .8f : DnBaljul(o, d)); if (to == me) DnMal(a, "공받아", .4f); } if (!a.b) yield break; yield return new WaitForSeconds(.3f); a.bappa = false; a.il = ""; a.t = Random.Range(.6f, 2.5f); a.gong = null;
    }
    IEnumerator DnBadun(Ae a, Gong1 o) { a.bappa = true; a.b.Halt(); a.jil -= .10f; a.b.Face(2); var to = DnBadeul(a, o); if (to) { a.b.Look(to); a.b.Turn(Yaw_(Ground(to.transform.position - a.b.transform.position))); } yield return new WaitForSeconds(Random.Range(.5f, 1.4f)); if (!a.b) yield break; a.b.Face(0); if (o.deun == a.b) { if (to == me) DnMal(a, "공받아", .5f); yield return DnDeonjim(a.b, o, to ? DnPo(DnSonjari(a.b) + Vector3.up * .3f, to.transform.position + Vector3.up * .85f, 1) : a.b.transform.forward * 3 + Vector3.up * 3); } if (!a.b) yield break; a.bappa = false; a.il = ""; a.t = Random.Range(.6f, 2); }
    IEnumerator DnGaseo(Ae a, Gong1 o)
    {
        o.ga = true; a.bappa = true; a.b.follow = null; a.b.Rise(); var to = DnBadeul(a, o); Vector3 was = Vector3.one * 99; bool deon = o.m.k == 8 || o.m.k == -1 && Random.value < .5f; float t = 0; for (; t < 7; t += Time.deltaTime) { if (!a.b || o.g == null || o.deun) break; var p = o.g.P; var d = to ? Ground(to.transform.position - p).normalized : a.b.transform.forward; if ((p - was).sqrMagnitude > .12f || !a.b.Going) { was = p; var g = p - d * .40f; if (!Gil.Open(g)) g = Gil.Near(p); a.b.Go(g, Yaw_(d), true); a.b.Look(p); } if (Ground(p - a.b.transform.position).magnitude < .56f) break; yield return null; }
        if (a.b && o.g != null && !o.deun && t < 7) { a.b.Halt(); a.jil -= .10f; if (deon) { yield return DnJup(a.b, o); if (a.b && o.deun == a.b) { o.ga = false; yield return DnBadun(a, o); } } else { var d = to ? Ground(to.transform.position - o.g.P) : a.b.transform.forward * 5; if (to) a.b.Look(to); yield return DnChaneun(a.b, o, DnBaljul(o, d)); if (to == me) DnMal(a, "공받아", .5f); } } o.ga = false; if (!a.b) yield break; a.bappa = false; a.il = ""; a.t = Random.Range(.5f, 1.5f);
    }
    IEnumerator DnMajeum(Ae a, Baeu nu) { a.bappa = true; a.b.Halt(); a.b.follow = null; yield return new WaitForSeconds(.25f); if (!a.b) yield break; if (nu && nu != a.b) a.b.Look(nu); DnMal(a, "맞음", 1); yield return new WaitForSeconds(.9f); if (!a.b) yield break; a.b.Face(0); a.bappa = false; a.il = ""; a.t = 1; if (nu && nu != a.b && Random.value < Seonggyeok.Of(a.s.who).geup * .7f) DnJjotda(a, nu, 7); }
}
#endif
