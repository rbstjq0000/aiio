using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 공책 더미. 안고 걸으면 위쪽이 늦게 따라와서 흔들림. 안은 팔은 몸이 움직인 다음에 자리를 잡고(10), 더미는 팔이 뻗은 다음에 얹힘(58)
[DefaultExecutionOrder(10)]
public class Gwondeomi : MonoBehaviour
{
    public const float Tk = .0074f; public readonly List<Transform> l = new List<Transform>(); readonly List<Vector3> off = new List<Vector3>();
    public System.Func<(Vector3 p, Quaternion q)> at; public Baeu hug; Vector3 was, v0, rel; Vector2 a, v; float sq, sv, w; bool set;
    public int Count => l.Count;
    public static Gwondeomi Make(string n) { var g = new GameObject(n); var d = g.AddComponent<Gwondeomi>(); g.AddComponent<Late>().go = d.Sit; return d; }
    Vector3 Loc(int i) { float k = i / 20f; k *= k; var o = i < off.Count ? off[i] : Vector3.zero; return new Vector3(o.x + a.x * k, (i + .5f) * Tk * (1 - .12f * sq), o.z + a.y * k); }
    public Vector3 Top(int more = 0) => transform.TransformPoint(Loc(Mathf.Max(0, l.Count + more)));
    public void Put(Transform b) { b.SetParent(transform, true); l.Add(b); off.Add(new Vector3(Random.Range(-.010f, .010f), Random.Range(-6f, 6f), Random.Range(-.010f, .010f))); sv += 7; }
    public Transform Pop() { int i = l.Count - 1; var b = l[i]; l.RemoveAt(i); off.RemoveAt(i); b.SetParent(null, true); return b; }
    // 안기. 가슴 앞에 받치고, 가슴뼈를 따라다님
    public void Hug(Baeu b, float sec = 0)
    {
        Drop(); hug = b; if (!b) return; Transform ch = null; foreach (var t in b.GetComponentsInChildren<Transform>()) if (t.name == "Chest") ch = t; float k = Mathf.Clamp(b.tall / 1.33f, .8f, 1.3f); var o = ch.InverseTransformPoint(b.transform.TransformPoint(0, .640f * k, .200f * k)); set = false; w = 0;
        var f0 = transform.position; var q0 = transform.rotation; float t0 = Time.time; at = () => { var p = ch.TransformPoint(o); var q = Quaternion.Euler(0, b.transform.eulerAngles.y + 90, 0); if (sec <= 0) return (p, q); float u = Mathf.SmoothStep(0, 1, (Time.time - t0) / sec); return (Vector3.Lerp(f0, p, u) + Vector3.up * .06f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(q0, q, u)); }; Cup(b, .92f);
    }
    public void Drop() { if (hug && hug.act) { hug.act.reachW = hug.act.reachW2 = 0; hug.act.grip++; Cup(hug, 0); } hug = null; }
    static void Cup(Baeu b, float k) { var m = b.GetComponentInChildren<Momjit>(); if (m) for (int i = 0; i < 2; i++) { m.Cup[i] = k; m.Want[i] = k > 0 ? .14f : Momjit.Auto; } }
    void LateUpdate()
    {
        if (!hug || !hug.act || !hug.isActiveAndEnabled) return; w = Mathf.MoveTowards(w, 1, Time.deltaTime * 5); var q = hug.transform.rotation; var c = set ? hug.transform.TransformPoint(rel) : at().p; float s = Mathf.Clamp(hug.tall / 1.33f, .8f, 1.3f);
        hug.act.reach = c + q * new Vector3(.100f * s, -.012f, -.020f); hug.act.reach2 = c + q * new Vector3(-.100f * s, -.012f, -.020f); hug.act.reachW = hug.act.reachW2 = w; hug.act.grip++;
    }
    void Sit()
    {
        if (at == null) return; var (p, q) = at(); float dt = Mathf.Max(Time.deltaTime, 1e-4f); if (!set) { was = p; v0 = Vector3.zero; a = v = Vector2.zero; set = true; } var ve = (p - was) / dt; was = p; if (ve.sqrMagnitude > 40) ve = v0; var ac = Quaternion.Inverse(q) * ((ve - v0) / dt); v0 = ve;
        int n = Mathf.CeilToInt(dt * 90); for (int i = 0; i < n; i++) { float h = dt / n; v += (new Vector2(Mathf.Clamp(-ac.x, -12, 12), Mathf.Clamp(-ac.z, -12, 12)) * .34f - a * 95 - v * 8.5f) * h; a += v * h; sv += (-sq * 520 - sv * 26) * h; sq += sv * h; } a = Vector2.ClampMagnitude(a, .045f); sq = Mathf.Clamp(sq, -.6f, 1.2f);
        transform.SetPositionAndRotation(p, q); if (hug) rel = hug.transform.InverseTransformPoint(p); for (int i = 0; i < l.Count; i++) if (l[i]) { l[i].localPosition = Vector3.Lerp(l[i].localPosition, Loc(i), 1 - Mathf.Exp(-30 * dt)); l[i].localRotation = Quaternion.Slerp(l[i].localRotation, Quaternion.Euler(0, off[i].y, 0), 1 - Mathf.Exp(-24 * dt)); }
    }
}

// 물건을 걸고 하는 판. 가진 공책은 품에 안고 다니고, 걸면 판 옆에 쌓임. 따면 한 권씩 얹히고 잃으면 위에서부터 빠져나감. 변수 권수, 판
public partial class Iyagi
{
    static Mesh gwonM; static readonly string[] Geot = { "상공책", "상공책2", "상공책3", "상공책4", "상공책5" }; Gwondeomi gwon; int geot;
    // 얇은 겉장 두 장 사이에 속지. 등은 왼쪽
    static Mesh GwonMesh()
    {
        if (gwonM) return gwonM; const float W = .091f, H = .0033f, L = .1285f; var v = new List<Vector3>(); var u = new List<Vector2>(); var n = new List<Vector3>(); var a = new List<int>(); var b = new List<int>();
        void Q(Vector3 p, Vector3 up, Vector3 nn, float r, Rect uv, List<int> t) { int i = v.Count; var x = Vector3.Cross(up.normalized, -nn) * r; v.AddRange(new[] { p - x - up, p + x - up, p + x + up, p - x + up }); for (int k = 0; k < 4; k++) n.Add(nn); u.AddRange(new[] { new Vector2(uv.xMin, uv.yMin), new Vector2(uv.xMax, uv.yMin), new Vector2(uv.xMax, uv.yMax), new Vector2(uv.xMin, uv.yMax) }); t.AddRange(new[] { i, i + 3, i + 2, i, i + 2, i + 1 }); }
        var full = new Rect(0, 0, 1, 1); var band = new Rect(.012f, .3f, .02f, .4f); var f = Vector3.forward; var e = Vector3.up; var s = Vector3.right; const float C = .00045f, I = .0011f;
        Q(e * H, f * L, e, W, full, a); Q(-e * H, f * L, -e, W, band, a); foreach (int k in new[] { 1, -1 }) { float y = k * (H - C); Q(e * y + s * W, e * C, s, L, band, a); Q(e * y + f * L, e * C, f, W, band, a); Q(e * y - f * L, e * C, -f, W, band, a); } Q(-s * W, e * H, -s, L, band, a);
        float ph = H - C * 2; Q(s * (W - I), e * ph, s, L - I, full, b); Q(f * (L - I), e * ph, f, W - I, full, b); Q(-f * (L - I), e * ph, -f, W - I, full, b);
        gwonM = new Mesh { name = "공책" }; gwonM.SetVertices(v); gwonM.SetNormals(n); gwonM.SetUVs(0, u); gwonM.subMeshCount = 2; gwonM.SetTriangles(a, 0); gwonM.SetTriangles(b, 1); gwonM.RecalculateBounds(); return gwonM;
    }
    Transform Gong_() { var g = new GameObject("공책"); g.AddComponent<MeshFilter>().sharedMesh = GwonMesh(); g.AddComponent<MeshRenderer>().sharedMaterials = new[] { Pm(Geot[geot++ % Geot.Length], .32f), Cm(new Color32(240, 237, 226, 255), .12f) }; left.Add(g); return g.transform; }
    Gwondeomi Gwon_(string n, int k) { var d = Gwondeomi.Make(n); left.Add(d.gameObject); for (int i = 0; i < k; i++) d.Put(Gong_()); return d; }
    static readonly string[] Su1 = { "", "한", "두", "세", "네", "다섯", "여섯", "일곱", "여덟", "아홉" }, Su10 = { "", "열", "스물", "서른", "마흔", "쉰", "예순" };
    // 권 앞에 붙는 말. 스물은 뒤에 붙는 게 없으면 스무
    public static string Su_(int n) => n <= 0 ? "빈" : n >= 60 ? "예순" : n == 20 ? "스무" : Su10[n / 10] + Su1[n % 10];
    void Gwonsu(int n) { Set("권수", Mathf.Max(0, n)); ui.Gwon(Mathf.Max(0, n), true); }

    // 품에 안기. 이름이 있으면 그 애가 몇 권 안고 있음
    void Gongdeul(string who, string n)
    {
        if (who is "" or "나") { if (gwon) { gwon.Drop(); foreach (var t in gwon.l) if (t) Destroy(t.gameObject); Destroy(gwon.gameObject); gwon = null; } int k = (int)N("권수"); ui.Gwon(k, true); if (k > 0) { gwon = Gwon_("내 공책", Mathf.Min(k, 40)); gwon.Hug(me); } return; }
        var b = Find(who); if (!b) return; if (his_.TryGetValue(b, out var o) && o) { o.Drop(); Destroy(o.gameObject); } his_.Remove(b); int m = (int)F(Fill(n)); gajin[who] = m; if (m > 0) { var d = his_[b] = Gwon_(who + " 공책", m); d.Hug(b); }
    }
    readonly Dictionary<Baeu, Gwondeomi> his_ = new Dictionary<Baeu, Gwondeomi>(); readonly Dictionary<string, int> gajin = new Dictionary<string, int>();
    // 옆에 내려놓기. 놓은 데는 위에서 내려다보고 잰 높이
    IEnumerator Gongnoh(Vector3 p) { if (!gwon) yield break; if (Physics.Raycast(new Vector3(p.x, Here_ + 1.1f, p.z), Vector3.down, out var h, 1.4f, ~(1 << 2))) p.y = h.point.y; else p.y = Here_; me.Look(p); var f = gwon.transform.position; var q = gwon.transform.rotation; gwon.Drop(); float u_ = 0; gwon.at = () => (Vector3.Lerp(f, p, Ease_(u_)) + Vector3.up * .10f * Mathf.Sin(u_ * Mathf.PI), Quaternion.Slerp(q, Quaternion.Euler(0, 24, 0), Ease_(u_))); if (me.act) me.act.Go(Acting.Lean, 3, .85f); yield return Over_(.42f, u => { u_ = u; Son1(me, 0, gwon.transform.position + me.transform.right * .10f, 1 - u * u); Son1(me, 1, gwon.transform.position - me.transform.right * .10f, 1 - u * u); }); u_ = 1; Empty(me); if (me.act) me.act.Off(); Sfx.Play(ear, Chak(), .5f, .8f); me.Look((Baeu)null); yield return new WaitForSeconds(.15f); }

    // 내려놓은 것을 도로 안음
    IEnumerator Gongjip()
    {
        if (!gwon) { Gongdeul("", ""); yield break; } var p = gwon.transform.position; me.Turn(Yaw_(Ground(p - me.transform.position))); me.Look(p); if (me.act) me.act.Go(Acting.Lean, 3, .85f); yield return Over_(.34f, u => { Son1(me, 0, gwon.transform.position + me.transform.right * .10f, u); Son1(me, 1, gwon.transform.position - me.transform.right * .10f, u); }); gwon.Hug(me, .42f); if (me.act) me.act.Off(); Sfx.Play(ear, "sarak", .12f, 1.2f); yield return new WaitForSeconds(.45f); me.Look((Baeu)null);
    }
    // 공책을 활짝 펴서 앞으로 들어 보여 줌. 낙서한 쪽이 보는 사람 쪽
    Transform pyeo; void Pyeolchim(string who, bool on)
    {
        if (pyeo) { Destroy(pyeo.gameObject); pyeo = null; } var b = Find(who); if (!b) return; for (int i = 0; i < 2; i++) Momjit.Nip(b, i, on); Empty(b); if (!on) return; Sfx.Play(b.ear, "sarak", .3f, .9f); float t0 = Time.time;
        var l = Leaf.Make("펼친 공책", Pm("낙서공책", .2f), Pm("상공책", .32f), 18, 1, (u, v) => { float x = (u - .5f) * 2, a = Mathf.Abs(x); return new Vector3(x * .176f, (.5f - v) * .257f, .020f * (1 - a) * (1 - a) - .010f * Mathf.Sin(a * Mathf.PI)); }); l.Draw(); pyeo = l.transform; left.Add(l.gameObject);
        var late = l.gameObject.AddComponent<Late>(); late.go = () => { if (!b) return; float u = Mathf.SmoothStep(0, 1, (Time.time - t0) / .35f); var z = b.transform; var c = z.TransformPoint(0, Mathf.Lerp(.60f, .735f, u), Mathf.Lerp(.18f, .245f, u)); l.transform.SetPositionAndRotation(c, z.rotation * Quaternion.Euler(-10 + 1.2f * Mathf.Sin(Time.time * 1.7f), 180, 1.5f * Mathf.Sin(Time.time * 1.1f))); Son1(b, 0, l.transform.TransformPoint(-.172f, -.045f, 0), u); Son1(b, 1, l.transform.TransformPoint(.172f, -.045f, 0), u); };
    }
    // 술래가 다 한 권씩 냄
    IEnumerator Nanwo() { foreach (var n in new[] { "보라", "현우", "지혜", "동수", "덕배" }) { if (N("권수") <= 0) break; var b = Find(n); if (!b) continue; if (IyTest_) Gwonsu((int)N("권수") - 1); else yield return Omgi(b, 1, false); } if (IyTest_) Gongdeul("", ""); }

    static AudioClip Chak() => Sfx.New("iy공책", .13f, (t, r) => ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 95) * .55f + Mathf.Sin(t * 6.2832f * 190) * Mathf.Exp(-t * 52) * .5f);

    // ── 걸기 ── 가진 만큼만 고름
    IEnumerator Geolgi() { int n = (int)N("권수"); var c = new List<int>(); foreach (int k in new[] { 1, 3, 5 }) if (k <= n) c.Add(k); if (c.Count < 2) { Set("판", 1); yield break; } yield return Choose(c.ConvertAll(k => Su_(k) + " 권").ToArray()); Set("판", c[Mathf.Clamp((int)N("고름"), 0, c.Count - 1)]); }

    // ── 걸고 한 판 ── 둘이 건 것은 판 옆에 쌓아 두고, 내 나머지는 내 뒤에 놓음
    System.Action<Transform> gongReady;
    IEnumerator Gongnol(string what, string foe)
    {
        int k = (int)N("판"); if (gwon) gwon.Drop(); var put = new List<GameObject>(); var foe_ = Find(foe); if (foe_ && his_.TryGetValue(foe_, out var hd) && hd) { hd.Drop(); Destroy(hd.gameObject); his_.Remove(foe_); }
        gongReady = st =>
        {
            void Pile(Gwondeomi d, Vector3 loc, float yaw) { var p = st.TransformPoint(loc); if (Physics.Raycast(new Vector3(p.x, Here_ + .9f, p.z), Vector3.down, out var h, 1.4f, ~(1 << 2))) p.y = h.point.y; else p.y = Here_; var q = Quaternion.Euler(0, st.eulerAngles.y + yaw, 0); d.at = () => (p, q); }
            var (a, b, c) = what == "팽이" ? (new Vector3(-.62f, 0, .62f), new Vector3(.62f, 0, .62f), new Vector3(-1.02f, 0, .46f)) : what == "알까기" ? (new Vector3(-.16f, 0, .62f), new Vector3(.16f, 0, .62f), new Vector3(-.62f, 0, .72f)) : (new Vector3(-.16f, 0, .80f), new Vector3(.16f, 0, .80f), new Vector3(-.70f, 0, .74f));
            var mine = Gwon_("건 공책", k); var other = Gwon_("걔가 건 공책", k); put.Add(mine.gameObject); put.Add(other.gameObject); Pile(mine, a, 8); Pile(other, b, -14); if (gwon) { for (int i = 0; i < k && gwon.Count > 0; i++) Destroy(gwon.Pop().gameObject); Pile(gwon, c, 30); } HaeJida();
        };
        IEnumerator g = what switch { "팽이" => Paengi_(foe), "알까기" => Nol_(Nol<Alkka>(), foe), _ => Ddakji(foe) }; yield return g; gongReady = null; foreach (var o in put) if (o) Destroy(o);
    }
    // 놀이 하나 할 때마다 해가 조금씩 기움
    void HaeJida() { float k = Mathf.Max(N("해"), Mathf.Min(.36f, N("해") + (scene == "Mun" ? .06f : .075f))); Set("해", k); Jeonyeok(k); }

    // ── 주고받기 ── 상대가 옆구리에 끼고 한 권씩 옮김. 따면 내 더미에 얹고, 잃으면 내 것을 위에서부터 가져감
    IEnumerator Omgi(Baeu o, int k, bool toMe)
    {
        if (!o || k <= 0) yield break; int n = (int)N("권수"); if (!toMe) k = Mathf.Min(k, n); if (k <= 0) yield break; if (!gwon) { gwon = Gwon_("내 공책", 0); gwon.Hug(me); } if (gwon.hug != me) gwon.Hug(me);
        bool stay = o.who == "할머니"; float s = Mathf.Clamp(o.tall / 1.33f, .8f, 1.35f), far = stay ? .62f : .50f; me.Halt(); o.Halt(); o.Rise(); var d = Ground(o.transform.position - me.transform.position); if (d.magnitude > far + .06f || d.magnitude < far - .10f) { var m = d.normalized; if (stay) me.Go(o.transform.position - m * far, Yaw_(m)); else o.Go(me.transform.position + m * far, Yaw_(-m)); for (float t = 0; t < 4 && (o.Going || me.Going); t += Time.deltaTime) yield return null; d = Ground(o.transform.position - me.transform.position); }
        float y = Yaw_(d); me.Turn(y); if (!stay) o.Turn(y + 180); me.Look(o); o.Look(me.transform.position + Vector3.up * .7f + d.normalized * .2f); o.Pin(k * .5f + 2); eye.Of(o, me); yield return new WaitForSeconds(.25f);
        gajin.TryGetValue(o.who, out int have); if (his_.TryGetValue(o, out var held) && held) { held.Drop(); foreach (var t in held.l) if (t) Destroy(t.gameObject); Destroy(held.gameObject); his_.Remove(o); } if (toMe) have = Mathf.Max(have, k); var his = Gwon_("걔 공책", have); gajin[o.who] = have + (toMe ? -k : k); Vector3 Yeop() => o.transform.TransformPoint(-.215f * s, .585f * s, .055f * s); his.at = () => (Yeop(), o.transform.rotation); Vector3 Swi() => o.transform.TransformPoint(.16f * s, .62f * s, .10f * s); yield return Over_(.26f, u => { Son1(o, 1, Yeop() + Vector3.down * .012f, Ease_(u)); Son1(o, 0, Swi(), Ease_(u)); });
        Transform b = null; var late = new GameObject("옮기는 공책").AddComponent<Late>(); left.Add(late.gameObject); late.go = () => { if (b) b.SetPositionAndRotation(Vector3.Lerp(b.position, SonJari(o, 0, b.position) + o.transform.forward * .06f, 1 - Mathf.Exp(-40 * Time.deltaTime)), Quaternion.Slerp(b.rotation, gwon.transform.rotation, 1 - Mathf.Exp(-16 * Time.deltaTime))); }; Vector3 hand = Swi();
        for (int i = 0; i < k; i++)
        {
            float sec = Mathf.Lerp(.20f, .085f, Mathf.Min(1, i / 7f)); var A = toMe ? his : gwon; var B = toMe ? gwon : his; if (A.Count == 0) break; Vector3 Off(Gwondeomi g) => g == gwon ? -me.transform.forward * -.05f : o.transform.right * .06f; var h0 = hand; yield return Over_(sec * .75f, u => { hand = Vector3.Lerp(h0, A.Top(-1) + Off(A) + Vector3.up * .02f, Ease_(u)); Son1(o, 0, hand, 1); Son1(o, 1, Yeop() + Vector3.down * .012f, 1); });
            b = A.Pop(); Sfx.Play(ear, "sarak", .10f, 1.5f); var h1 = hand; yield return Over_(sec, u => { hand = Vector3.Lerp(h1, B.Top() + Off(B) + Vector3.up * .02f, Ease_(u)) + Vector3.up * .05f * Mathf.Sin(u * Mathf.PI); Son1(o, 0, hand, 1); Son1(o, 1, Yeop() + Vector3.down * .012f, 1); }); B.Put(b); b = null; Sfx.Play(ear, Chak(), .42f, toMe ? 1 + .06f * i : 1.1f - .04f * i); n += toMe ? 1 : -1; Gwonsu(n);
        }
        var h2 = hand; yield return Over_(.24f, u => { Son1(o, 0, Vector3.Lerp(h2, Swi(), u), 1 - Ease_(u)); if (his.Count == 0) Son1(o, 1, Yeop() + Vector3.down * .012f, 1 - Ease_(u)); }); Destroy(late.gameObject);
        if (his.Count == 0) { Destroy(his.gameObject); Empty(o); } else { his_[o] = his; if (o.act) his.Hug(o, .3f); else { foreach (var t in his.l) if (t) Destroy(t.gameObject); Destroy(his.gameObject); his_.Remove(o); Son1(o, 1, Yeop(), 0); } } if (gwon.Count == 0) { gwon.Drop(); Destroy(gwon.gameObject); gwon = null; }
        me.Look(o); eye.Hold();
    }
    IEnumerator Ttagi(string foe) { int k = (int)N("판"); bool win = N("이김") > 0; if (IyTest_) { Gwonsu((int)N("권수") + (win ? k : -k)); Gongdeul("", ""); yield break; } Gongdeul("", ""); yield return Omgi(Find(foe), k, win); }

    // ── 통에서 하드 하나 ── 진짜 통을 열고 골라서 꺼냄
    IEnumerator Hade() { var box = FindAnyObjectByType<IceBox>(FindObjectsInactive.Include); if (!box) { Note("통 없음"); yield break; } IceBox.gift = true; boy.lend = false; yield return Run_(box); IceBox.gift = false; me.act?.Off(); }
    // 한 입만. 내가 내밀면 와서 베어 묾
    IEnumerator Hanip(string who, float size)
    {
        var o = Find(who); if (!o || !boy.Holding) { Note("한 입 못 함"); yield break; } var d = Ground(o.transform.position - me.transform.position); var n = d.sqrMagnitude > .01f ? d.normalized : me.transform.forward; if (d.magnitude > .60f) { o.Go(me.transform.position + n * .52f, Yaw_(-n)); for (float t = 0; t < 4 && o.Going; t += Time.deltaTime) yield return null; } me.Turn(Yaw_(n)); o.Turn(Yaw_(-n)); me.Look(o); o.Look(me.transform.position + Vector3.up * .9f + n * .3f); o.Pin(6); eye.One(o); yield return new WaitForSeconds(.25f); yield return boy.Hanip(o.folk, size); me.Look(o);
    }
    // 다 먹을 때까지 기다림. 너무 오래면 그만
    IEnumerator Hadekkeut() { for (float t = 0; t < 14 && boy && boy.Holding; t += Time.deltaTime) yield return null; if (me) me.Face(0); }
    void Anchat(string l) { foreach (var k in new List<string>(found)) if (k.EndsWith(":" + l)) found.Remove(k); }
}
