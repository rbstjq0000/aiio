using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 콩알탄, 비눗방울, 왕로봇. 주머니에서 꺼내서 걸어 다니며 놂. 과자 봉지는 MeokGwa.cs
public partial class Meok
{
    static readonly Quaternion Flip = Quaternion.Euler(0, 180, 0);      // chua 모델은 글씨 위쪽이 -z
    Transform Old(string n, Transform up = null) { var g = St.Chu(n, out var m); return Prop(g, m, up); } Vector3 W(Vector3 p) => t.transform.TransformPoint(p); Vector3 Loc(Vector3 p) => t.transform.InverseTransformPoint(p); static float Rn(float a, float b) => Random.Range(a, b); static float Nz(System.Random r) => (float)r.NextDouble() * 2 - 1;
    static AudioClip Clip(string n, float sec, System.Func<float, System.Random, float> f) => Sfx.New(n, sec, f); void Snd(AudioClip c, float v = 1, float p = 1) => Sfx.Play(t.ear, c, v, p); void Snd(AudioClip c, Vector3 at, float v, float p = 1) => Sfx.Play(t.ear, c, v / (1 + .16f * Vector3.Distance(at, t.cam.transform.position)), p);

    // 주머니에서 고를 때 보여 줄 모양
    public static Mesh Look_(int k, out Material[] m)
    {
        var s = Stuff.One; Material q; Mesh g; switch (k) { case 11: g = s.Chu("kongb", out q); break; case 12: g = s.Chu("bubj", out q); break; case 13: g = s.Chu("robot", out q); break; case 20: g = s.Chu("sold", out q); break; case 21: g = Yongsu.Still; q = Yongsu.Mat; break; case 22: g = s.Chu("egg", out q); break; case 27: g = s.Chu("hornA", out q); break; case 28: g = s.Chu("fbal", out q); break; case 33: g = s.Chu("gong", out q); break; case 29: case 30: case 31: case 32: m = new[] { Cloth(k) }; return Still_(k); default: if (k > 22) { m = new[] { Jorip.Ink_ }; return Jorip.Lid(k - 23); } if (k > 13) { g = Bong.Still(k - 14); m = Bong.Mats; return g; } g = s.Goods(Pocket.Name_(k)); q = s.goodsMat; break; }
        m = new[] { q }; return g;
    }

    // ── 둘레 사람들 ── 놀라거나 코 막기. 하던 자세를 적어 뒀다가 돌려놓음
    static readonly Dictionary<Acting, float> calm = new Dictionary<Acting, float>(); static float scold; public static int scared; int rage, bangs;
    List<Acting> Folks(Vector3 at, float far, bool rest = true) { var o = new List<Acting>(); foreach (var a in FindObjectsByType<Acting>(FindObjectsSortMode.None)) { if (a == me || !a.folk || ChDan.taken.Contains(a)) continue; var d = a.transform.position - at; d.y = 0; if (d.magnitude > far || rest && calm.TryGetValue(a, out float c) && Time.time < c) continue; o.Add(a); } return o; }
    void Tell(Acting a, params string[] s) => t.talk.Tell(a.Head, s[Random.Range(0, s.Length)], false, true);
    // 가게 앞에서 시끄럽게 굴면 주인이 한마디
    void Scold(Vector3 at, string[] boss, string[] lady) { if (Time.time < scold) return; if (t.lady && Vector3.Distance(t.lady.transform.position, at) < 5) { scold = Time.time + 16; t.Lady(true, lady); return; } var j = FindAnyObjectByType<Jeom>(); if (j && j.owner && Vector3.Distance(j.owner.position, at) < 7) { scold = Time.time + 16; t.talk.Tell(j.owner, boss[Random.Range(0, boss.Length)], false, true); } }
    void Startle(Vector3 p, float far) { bool said = false; foreach (var a in Folks(p, far)) { calm[a] = Time.time + 2.6f; scared++; t.StartCoroutine(Jolt(a, p, !said)); said = true; } }
    IEnumerator Jolt(Acting a, Vector3 p, bool say)
    {
        var back = a.Keep(); yield return new WaitForSeconds(Rn(.04f, .10f)); a.Face(3); a.Go(Acting.Shock, 5, .35f); t.StartCoroutine(Hop(a)); if (say) Tell(a, "아 깜짝아!", "엄마야!", "야아!"); yield return new WaitForSeconds(.75f); a.Go(Acting.Hips, 3); a.Face(5); a.See(me.Head.position); if (say) Tell(a, "하지 마라 진짜.", "너 죽을래?", "발에 던지면 어떡해.");
        yield return new WaitForSeconds(.9f); if (a == him && !robot2 && ++rage % 2 == 0) yield return Back_(a); a.Face(0); back();
    }
    bool robot2;
    // 덕배도 하나 뺏어서 내 발 앞에 던짐
    IEnumerator Back_(Acting a) { Tell(a, "너도 맞아 봐라.", "나도 있거든?"); a.Go(Acting.Stand); var d = t.transform.position - a.transform.position; d.y = 0; t.StartCoroutine(Face(a.transform, Quaternion.LookRotation(d), .2f)); Vector3 A(float x, float y, float z) => a.transform.TransformPoint(new Vector3(x, y, z)); yield return For(.24f, u => { a.reach = Vector3.Lerp(A(.17f, .61f, .06f), A(.22f, 1.08f, -.08f), E(u)); a.reachW = E(u); }); bool shot = false; yield return For(.12f, u => { a.reach = Vector3.Lerp(A(.22f, 1.08f, -.08f), A(.08f, .92f, .32f), u); if (u > .5f && !shot) { shot = true; Snd("whoosh", .3f, 1.7f); t.StartCoroutine(Grain(a.Palm, t.transform.position + d.normalized * -.22f + Random.insideUnitSphere * .08f, () => { me.Face(3); t.StartCoroutine(Leap(.10f)); Say("앗 깜짝아.", "으악!"); })); } }); yield return new WaitForSeconds(.35f); a.Face(2); a.reachW = 0; yield return new WaitForSeconds(.8f); me.Face(0); }
    IEnumerator Leap(float h) { yield return For(.30f, u => b.hop = h * 4 * u * (1 - u)); b.hop = 0; }

    // 몇 걸음 걸어감. 걷는 동안 꺼 둔 몸통 충돌체를 다시 켬
    IEnumerator To_(Vector3 p, float yaw) { yield return t.Go(p, yaw); t.GetComponent<CharacterController>().enabled = true; }

    // ── 콩알탄 ── 하나 집어 던지거나, 꾹 눌러 한 움큼 쥐고 뿌리거나, 떨어뜨려 놓고 밟음. 카메라가 보는 데로 날아감
    static AudioClip Crack => Clip("콩알탄 딱", .22f, (x, r) => { float n = Nz(r), a = Mathf.Exp(-x * 120), b = x > .009f ? Mathf.Exp(-(x - .009f) * 70) * .34f : 0; return Mathf.Clamp((n * .95f + Mathf.Sin(6.2832f * 3100 * x) * .35f) * a * 1.3f + n * b + Mathf.Sin(6.2832f * (260 - 500 * x) * x) * Mathf.Exp(-x * 42) * .42f, -1, 1); });
    static readonly List<Transform> soot = new List<Transform>(); static int sootAt; static Material sootMat;
    // 만화처럼 뾰족뾰족 번쩍. 두세 장만 보이고 사라짐. 바닥도 같이 환해짐
    static Mesh spike; static Material hotA, hotB;
    IEnumerator Flash(Vector3 p, float big)
    {
        if (!spike) { var v = new List<Vector3> { Vector3.zero }; var tr = new List<int>(); var q = new System.Random(5); float U(float a, float b) => Mathf.Lerp(a, b, (float)q.NextDouble()); for (int i = 0; i < 9; i++) { float a = (i + U(-.28f, .28f)) * 6.2832f / 9, h = (i + .5f) * 6.2832f / 9, R = U(.66f, 1.1f), r = U(.36f, .46f); v.Add(new Vector3(Mathf.Cos(a) * R, Mathf.Sin(a) * R)); v.Add(new Vector3(Mathf.Cos(h) * r, Mathf.Sin(h) * r)); } for (int i = 0; i < 18; i++) { int a = 1 + i, c = 1 + (i + 1) % 18; tr.AddRange(new[] { 0, a, c, 0, c, a }); } spike = new Mesh { name = "번쩍" }; spike.SetVertices(v); spike.SetUVs(0, v.ConvertAll(_ => new Vector2(.5f, .5f))); spike.SetTriangles(tr, 0); spike.RecalculateBounds(); }
        if (!hotA) { hotA = new Material(St.puffMat); hotA.SetTexture("_BaseMap", null); hotB = new Material(hotA); hotA.SetColor("_BaseColor", new Color(1.35f, .48f, .06f, 1)); hotB.SetColor("_BaseColor", new Color(1.7f, 1.55f, 1.05f, 1)); hotB.renderQueue = hotA.renderQueue + 1; }
        var g = new GameObject("번쩍").transform; foreach (var (m, k) in new[] { (hotA, 1f), (hotB, .62f) }) { var c = new GameObject("별").transform; c.SetParent(g, false); c.localScale = Vector3.one * k; c.localRotation = Quaternion.Euler(0, 0, k * 40); c.gameObject.AddComponent<MeshFilter>().sharedMesh = spike; var o = c.gameObject.AddComponent<MeshRenderer>(); o.sharedMaterial = m; o.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        var l = g.gameObject.AddComponent<Light>(); l.type = LightType.Point; l.color = new Color(1, .82f, .50f); l.range = 1.3f * big; l.shadows = LightShadows.None; float roll = Rn(0, 360); g.position = p; for (float x = 0; x < .10f; x += dt) { float u = x / .10f; g.rotation = t.cam.transform.rotation * Quaternion.Euler(0, 0, roll); g.localScale = Vector3.one * big * .115f * Mathf.Lerp(.75f, 1.15f, Mathf.Sqrt(u)); l.intensity = 1.5f * big * (1 - u * u); yield return null; } Destroy(g.gameObject);
    }
    void Bang(Vector3 p, Vector3 n, float big = 1)
    {
        Snd(Crack, p, .95f * big, Rn(.88f, 1.18f)); t.StartCoroutine(Flash(p + n * .035f, big)); Ch.Spray(p + n * .03f, n * .45f + Vector3.up * .25f, .24f, 5, .13f * big, .85f, new Color(.93f, .93f, .95f, .62f), false); Ch.Spray(p, n * 1.9f, 1.3f, 6, .014f, .22f, new Color(1, .70f, .22f, 1), true); Ch.Spray(p, n * 1.5f, .9f, 5, .011f, .45f, new Color(1, .99f, .95f, 1), true);
        // 그을린 자국. 마흔 개까지 남고 오래된 것부터 지워짐
        if (!sootMat) { sootMat = new Material(St.puffMat); sootMat.SetColor("_BaseColor", new Color(.07f, .06f, .06f, .55f)); } if (soot.Count > 0 && !soot[0]) { soot.Clear(); sootAt = 0; } Transform s; if (soot.Count < 40) { s = new GameObject("그을음").transform; s.gameObject.AddComponent<MeshFilter>().sharedMesh = St.basic[2]; s.gameObject.AddComponent<MeshRenderer>().sharedMaterial = sootMat; s.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; soot.Add(s); } else s = soot[sootAt++ % 40]; s.SetPositionAndRotation(p + n * .003f, Quaternion.LookRotation(-n) * Quaternion.Euler(0, 0, Rn(0, 360))); s.localScale = Vector3.one * Rn(.07f, .12f) * big;
        Startle(p, .95f); if (++bangs % 7 == 6) Scold(p, new[] { "가게 앞에서 던지지 마라.", "시끄럽다 이놈아.", "저짝 가서 해라 저짝." }, new[] { "아이고 깜짝이야.", "간 떨어지겠다, 얘.", "저리 가서 해라, 저리." });
    }
    // 알 하나가 날아가서 닿으면 터짐. 먹다 그만둬도 날아가던 건 끝까지 감
    IEnumerator Grain(Vector3 p, Vector3 to, System.Action hit = null)
    {
        var g = St.Make("kong", null, 2.1f); float T = Mathf.Clamp(Vector3.Distance(p, to) / 8.5f, .14f, .8f), x = 0; var v = (to - p) / T + Vector3.up * 4.9f * T; while (x < 3)
        {
            float d = Mathf.Min(dt, .05f); x += d; v += Vector3.down * 9.8f * d; var s = v * d; bool body = Physics.Raycast(p, s, out var h, s.magnitude + .01f, ~(1 << 2), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<Toucher>(); if (body) { Bang(h.point, h.normal); hit?.Invoke(); break; }
            p += s; if (p.y < -.2f) { Bang(new Vector3(p.x, 0, p.z), Vector3.up); hit?.Invoke(); break; } g.position = p; g.Rotate(700 * d, 300 * d, 0); yield return null;
        }
        Destroy(g.gameObject);
    }
    // 화면 한가운데가 가리키는 데. 너무 멀거나 하늘이면 앞쪽 바닥
    Vector3 Spot_() { var c = t.cam.transform; var o = c.position; var f = c.forward; float skip = Mathf.Max(0, Vector3.Dot(W(new Vector3(0, .9f, 0)) - o, f)) + .3f; var p = Physics.Raycast(o + f * skip, f, out var h, 14, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : o + f * (skip + 5); var d = p - t.transform.position; float y = d.y; d.y = 0; if (d.magnitude > 7) { d = d.normalized * 7; y = 0; } if (d.magnitude < .7f) d = (d.magnitude < .05f ? t.transform.forward : d.normalized) * .7f; return t.transform.position + d + Vector3.up * Mathf.Clamp(y, 0, 2.5f); }

    static readonly Acting.Pose Knee = new Acting.Pose().Hip(-.02f, -.012f, -.01f, -4).Back(4, 0, 0, 4, 0, 0).Head(14).Foot(.0f, .19f, .13f, -.02f, 0, 0).Tip(-6, 0, 4, -6), Tread = new Acting.Pose().Hip(.01f, -.055f, .05f, 10).Back(8, 0, 0, 6, 0, 0).Head(16).Foot(.0f, 0, .15f, -.02f, 0, -.02f).Tip(0, 14, 4, -6), Tuck = new Acting.Pose().Hip(0, -.02f, 0, 6).Back(10, 0, 0, 8, 0, 0).Head(14).Foot(.0f, .10f, .05f, 0, .10f, .05f).Tip(14, 14, 4, -4), Both = new Acting.Pose().Hip(0, -.13f, -.03f, 22).Back(12, 0, 0, 8, 0, 0).Head(10).Foot(.02f, 0, .06f, -.02f, 0, .06f).Tip(0, 0, 8, -8);
    IEnumerator Kong()
    {
        step = "뚜껑"; bool fresh = Purse.kong <= 0; Purse.Kong_(0); var box = Old("kongb"); yield return Out(box, C, Q(0) * Flip, new Vector3(-.030f, .004f, 0)); if (fresh) { yield return For(.30f, u => { Turn(); L(In(box, .018f, .020f, -.022f)); R(In(box, -.030f, .004f, 0)); }); Snd("fold", .5f, 1.5f); }
        var at = new Vector3(-.10f, .80f, .22f); var lie = Q(0, 64) * Flip; var p0 = box.localPosition; var r0 = box.localRotation; yield return For(.22f, u => { Set(box, Vector3.Lerp(p0, at, E(u)), Quaternion.Slerp(r0, lie, E(u))); L(In(box, 0, -.004f, .010f)); R(In(box, .010f, .035f, 0)); });
        step = "던지기"; Free(); t.cam.near = 0; int all = 0, was = scared, turn = 0; float x = 0; float dy = 0, low = 0; void Hold() { dy = Mathf.MoveTowards(dy, low, dt * 1.5f); Set(box, at + Vector3.up * dy, lie); L(In(box, 0, -.004f, .010f)); box.localPosition += Vector3.up * me.hop; } var rest = new Vector3(.13f, .80f, .20f); var fist = new List<Transform>(); void Fist() { for (int i = 0; i < fist.Count; i++) if (fist[i]) { fist[i].localPosition = now[0] + new Vector3(((i * 7) % 5 - 2) * .008f, .012f + (i % 3) * .007f, .012f + (i % 2) * .010f); } }
        t.talk.Hint("왼쪽 단추", "던지기 (꾹 누르면 한 움큼)", "오른쪽 단추", "밟기", "G", "넣기");
        while (Purse.kong > 0)
        {
            x += dt; Hold(); R(rest); yield return null; bool go = robot ? x > .7f && turn % 4 != 2 && turn < 6 : x > .10f && Pad.Hit && !Pad.Dash, tr = robot ? x > .7f && turn % 4 == 2 : x > .10f && Pad.Undo; if (robot ? turn >= 6 && x > 2 : Pad.Bag) break;
            if (go)
            {
                int want_ = turn == 1 || turn == 4 ? 7 : 1, n = 0; float h = 0; turn++; while (robot ? n < want_ : Pad.Hit || n == 0) { h += dt; Hold(); int m = Mathf.Min(1 + (int)(h / .15f), Mathf.Min(8, Purse.kong)); if (m > n) { n = m; Snd("rustle", .22f, 1.7f + .08f * n); var g = Old("kong"); g.localScale = Vector3.one * 2.1f; fist.Add(g); } R(In(box, .004f, .030f, 0) + new Vector3(.010f * Mathf.Sin(h * 26), .006f * Mathf.Sin(h * 41), 0)); Fist(); yield return null; }
                var to = robot && him && turn > 3 && Near(7) ? him.transform.position + him.transform.forward * .3f : robot ? W(new Vector3(.2f, 0, 2.6f)) : Spot_(); var d = to - t.transform.position; d.y = 0; bool walk = b.speed > .3f; if (!t.cam.still) { t.walk.busy = true; b.speed = 0; } facing = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; var a = now[0]; var hi = new Vector3(.21f, 1.10f, -.10f);
                yield return For(.13f, u => { Turn(); Turn(); Hold(); R(Vector3.Lerp(a, hi, E(u))); Fist(); b.lean = -9 * u; }); Snd("whoosh", .35f, 1.5f); int left = n; float span = n > 1 ? .20f + .055f * n : 0; yield return For(.09f, u => { Turn(); Hold(); R(Vector3.Lerp(hi, new Vector3(.08f, .98f, .33f), u)); b.lean = Mathf.Lerp(-9, 15, u); Fist(); if (u > .45f && left > 0) { left = 0; for (int i = 0; i < n; i++) { var off = i == 0 ? Vector2.zero : Random.insideUnitCircle * span; t.StartCoroutine(Late(i * Rn(.004f, .014f), Grain(W(now[0]) + Random.insideUnitSphere * .02f, to + new Vector3(off.x, 0, off.y)))); } foreach (var g in fist) Drop(g); fist.Clear(); } });
                Purse.Kong_(-n); all += n; yield return For(.12f, u => { Hold(); b.lean = 15 * (1 - E(u)); R(Vector3.Lerp(new Vector3(.08f, .98f, .33f), rest, E(u))); }); if (!t.cam.still) t.walk.busy = false; x = 0; last = $"콩알탄 {all}알, 놀란 애 {scared - was}";
            }
            if (tr)
            {
                turn++; if (!t.cam.still) t.walk.busy = true; b.speed = 0; var spots = new List<Transform>(); float h = 0; while (spots.Count == 0 || (robot ? spots.Count < 3 : Pad.Dash && spots.Count < Mathf.Min(6, Purse.kong)))
                { h += dt; Hold(); int i = spots.Count; if (h > i * .17f) { var g = Old("kong"); g.SetParent(null, true); g.localScale = Vector3.one * 2.1f; spots.Add(g); var to = W(new Vector3((i % 2 == 0 ? .055f : -.055f) + Rn(-.02f, .02f), 0, .21f + .035f * (i / 2))); to = Physics.Raycast(to + Vector3.up * .5f, Vector3.down, out var hh, 1, ~(1 << 2), QueryTriggerInteraction.Ignore) ? hh.point : to; t.StartCoroutine(Fall1(g, W(new Vector3(.08f, .72f, .24f)), to + Vector3.up * .010f)); Snd("tagak", .12f, 2.2f); } R(new Vector3(.08f, .76f, .24f)); yield return null; }
                yield return new WaitForSeconds(.20f); step = "밟기"; pose = true; bool one = spots.Count == 1; if (one) { me.Go(Knee, 4.2f, .7f); yield return For(.20f, _ => { Hold(); R(rest); }); low = -.05f; me.Go(Tread, 8, .8f); yield return For(.075f, _ => { Hold(); R(rest); }); } else { low = -.17f; me.Go(Both, 4.5f, .8f); yield return For(.16f, _ => { Hold(); R(rest + Vector3.up * dy); }); low = -.03f; me.Go(Tuck, 6, .8f); yield return For(.32f, u => { Hold(); R(rest + Vector3.up * dy); me.hop = .20f * 4 * u * (1 - u); }); me.hop = 0; low = -.17f; me.Go(Both, 7, .7f); }
                Snd("tok", .5f, .55f); me.Kick(1, -1.2f); int k = 0; foreach (var g in spots) { if (g) Bang(g.position, Vector3.up, one ? 1.25f : 1.05f); Drop(g); if (++k % 2 == 0) yield return new WaitForSeconds(Rn(.012f, .03f)); } Purse.Kong_(-spots.Count); all += spots.Count; yield return For(.22f, _ => { Hold(); R(rest + Vector3.up * dy); }); low = 0; me.Go(Acting.Stand, 3); yield return For(.12f, _ => { Hold(); R(rest + Vector3.up * dy); }); me.Off(); yield return For(.45f, _ => { Hold(); R(rest + Vector3.up * dy); }); pose = false; me.reachW = me.reachW2 = 0; if (!t.cam.still) t.walk.busy = false; step = "던지기"; x = 0; last = $"콩알탄 {all}알, 놀란 애 {scared - was}";
            }
        }
        t.talk.Hint(); if (Purse.kong <= 0) { Say("다 던졌다."); yield return Stash(box, 1); } else { want[0] = 0; yield return Away2(box); } last = $"콩알탄 {all}알, 놀란 애 {scared - was}, 남은 것 {Purse.kong}"; yield return new WaitForSeconds(.3f);
    }
    IEnumerator Late(float s, IEnumerator e) { if (s > 0) yield return new WaitForSeconds(s); yield return e; }
    IEnumerator Fall1(Transform g, Vector3 a, Vector3 p) { float y = 0; var v = 0f; g.position = a; while (g && a.y - y > p.y) { v += 9.8f * dt; y += v * dt; float u = Mathf.Clamp01(y / Mathf.Max(.01f, a.y - p.y)); g.position = new Vector3(Mathf.Lerp(a.x, p.x, u), Mathf.Max(p.y, a.y - y), Mathf.Lerp(a.z, p.z, u)); yield return null; } if (g) { g.position = p; Snd("tagak", .10f, 2.6f); } }
    // 왼손에 든 것을 왼쪽 주머니에
    IEnumerator Away2(Transform p, float sec = .3f) { var a = p.localPosition; var q = p.localRotation; var k = p.localScale; yield return For(sec, u => { float e = E(u); Set(p, Vector3.Lerp(a, new Vector3(-.155f, .60f, .08f), e), q); p.localScale = k * (1 - Mathf.Clamp01(u * 4 - 3)); L(p.localPosition); }); Drop(p); want[1] = 0; }

    // ── 뿡뿡탄 터진 다음 ── 둘레 사람이 다 코를 막고 난리. Ppung이 부름
    IEnumerator Stink(Acting a, Vector3 q, bool say)
    {
        calm[a] = Time.time + 5; var back = a.Keep(); yield return new WaitForSeconds(Rn(.05f, .25f)); a.Face(3); a.Go(Acting.Shock, 4, .4f); if (say) Tell(a, "아 냄새! 너지!", "아 누구야!", "으 똥 냄새!"); yield return new WaitForSeconds(.45f); var away = a.transform.position - q; away.y = 0; float side = Vector3.Dot(a.transform.right, away) > 0 ? 1 : -1; a.Go(new Acting.Pose().Hip(0, -.03f, -.05f, -6, side * 14).Back(-8, side * 10, 0, -6, side * 8, 0).Head(-4, side * 26).Hand(.03f, 1.0f, .2f, -.16f, .94f, .24f).Elbow(1.4f, 1, .2f, .4f).Foot(.05f, 0, -.05f, -.05f, 0, .03f), 3.4f);
        for (float x = 0; x < 2.6f; x += dt) { a.reach = a.folk.Mouth + a.transform.rotation * new Vector3(.012f, .030f, .030f); a.reachW = Mathf.Clamp01(x * 5); a.reach2 = a.transform.TransformPoint(new Vector3(-.17f + .10f * Mathf.Sin(x * 19), .98f, .27f)); a.reachW2 = Mathf.Clamp01(x * 5) * Mathf.Clamp01((2.4f - x) * 5); yield return null; }
        a.Face(5); if (say && a != him) Tell(a, "아 진짜 더러워.", "저리 가."); a.reachW = a.reachW2 = 0; yield return new WaitForSeconds(.9f); a.Face(0); back();
    }
    int Stinks(Vector3 q) { var l = Folks(q, 3.4f, false); for (int i = 0; i < l.Count; i++) t.StartCoroutine(Stink(l[i], q, i == 0)); if (l.Count == 0 || Random.value < .5f) t.StartCoroutine(Late(1.5f, Boss_(q))); return l.Count; }
    IEnumerator Boss_(Vector3 q) { scold = 0; Scold(q, new[] { "누가 뀌었냐.", "어우, 문 닫아야겠다.", "야 이놈아 저리 가라." }, new[] { "아이고, 이게 무슨 냄새야.", "뭐 썩는 냄새 난다.", "얘, 화장실 가라." }); yield break; }

    // ── 비눗방울 ── 살살 오래 불면 크게 하나, 톡톡 불면 자잘하게, 휘두르거나 들고 뛰면 줄줄이. 친구들이 터뜨리러 옴
    static AudioClip Puh => Clip("비눗방울 후", .9f, (x, r) => { puh += (Nz(r) - puh) * .22f; puh2 += (puh - puh2) * .03f; return (puh - puh2) * .55f; }); static float puh, puh2;
    IEnumerator Bub()
    {
        step = "뚜껑"; bool fresh = Purse.soap <= 0; Purse.Soap_(0); var g0 = St.Chu("bubj", out var bm); var jar = Prop(Stuff.Cut(g0, v => v.y < .0694f), bm); var cap = Prop(Stuff.Cut(g0, v => v.y >= .0694f), bm, jar); var soapy = Prop(St.Rod, St.Plain(new Color32(196, 232, 244, 255), .95f), jar); soapy.localPosition = new Vector3(0, .0560f, 0); soapy.localScale = new Vector3(.0245f, .0004f, .0245f); var wall = Prop(St.Rod, St.Plain(new Color32(40, 120, 150, 255), .3f), jar); wall.localPosition = new Vector3(0, .0565f, 0); wall.localScale = new Vector3(.0252f, .0002f, .0252f);
        var jp = new Vector3(-.075f, .765f, .245f); yield return Out(jar, C - new Vector3(0, .05f, 0), Quaternion.Euler(8, 0, 0), new Vector3(-.018f, .040f, 0)); yield return For(.42f, u => { Turn(); cap.localRotation = Quaternion.Euler(0, 420 * u, 0); cap.localPosition = Vector3.up * .010f * u; R(In(jar, .006f + .004f * Mathf.Sin(u * 30), .078f, -.004f)); L(In(jar, 0, .034f, .010f)); }); Snd("pop", .35f, 1.6f); StartCoroutine(Stash(cap, 0)); var j0 = jar.localPosition; yield return For(.3f, u => { Set(jar, Vector3.Lerp(j0, jp, E(u)), Quaternion.identity); L(In(jar, 0, .034f, .010f)); }); yield return new WaitForSeconds(.15f);
        var wand = Old("wand"); float film = 0, wet = 0, x = 0, idle = 0; int made_ = 0; float best = 0; var skin = new Material(St.bubMat); var bub = Prop(St.Ball, skin); bub.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; bub.localScale = Vector3.zero; var pane = Prop(St.basic[2], skin, wand); pane.localPosition = new Vector3(0, .073f, 0); pane.localScale = Vector3.zero; var hold = new Vector3(.12f, .78f, .25f); void Jar() { Set(jar, jp, Quaternion.identity); L(In(jar, 0, .034f, .010f)); } Vector3 Ring() => wand.localPosition + wand.localRotation * new Vector3(0, .073f * S, 0); void Wand(Vector3 p, Quaternion q) { Set(wand, p, q); R(p + q * new Vector3(0, .012f, 0)); }
        // 통에 넣었다 뺌. 막대를 뒤집어 고리부터
        IEnumerator Dip() { step = "찍기"; var a = wand.localPosition; var qa = wand.localRotation; var down = Quaternion.Euler(0, 0, 180); var top = jp + new Vector3(0, (.0694f + .092f) * S, 0); yield return For(.17f, u => { Jar(); Wand(Vector3.Lerp(a, top, E(u)), Quaternion.Slerp(qa, down, E(u))); }); yield return For(.30f, u => { Jar(); Wand(top - Vector3.up * .050f * S * Mathf.Sin(Mathf.Min(1, u * 1.05f) * Mathf.PI) + new Vector3(.002f * Mathf.Sin(u * 40), 0, 0), down); }); Snd("chal", .25f, 1.8f); Ch.Spray(W(top - Vector3.up * .09f * S), Vector3.zero, .15f, 5, .008f, .4f, new Color(.85f, .95f, 1, .8f), true); film = 1; Purse.Soap_(-1); yield return For(.18f, u => { Jar(); Wand(Vector3.Lerp(top, hold, E(u)), Quaternion.Slerp(down, Quaternion.identity, E(u))); }); step = "불기"; }
        Set(wand, new Vector3(.15f, .60f, .10f), Quaternion.identity); Free(); yield return For(.25f, u => { Jar(); Wand(Vector3.Lerp(new Vector3(.15f, .60f, .10f), hold, E(u)), Quaternion.identity); }); yield return Dip(); t.talk.Hint("왼쪽 단추", "불기", "오른쪽 단추", "휘두르기", "G", "넣기"); int turn = 0;
        while (true)
        {
            x += dt; idle += dt; Jar(); Wand(Vector3.Lerp(wand.localPosition, hold, dt * 9), Quaternion.Slerp(wand.localRotation, Quaternion.identity, dt * 9)); pane.localScale = Vector3.one * .023f * (film > .05f ? 1 : 0); bub.localScale = Vector3.zero; if (idle > 1.4f) t.cam.near = 0; yield return null;
            bool blow = robot ? x > .5f && turn % 3 != 2 : x > .05f && Pad.Hit && !Pad.Dash, swing = robot ? x > .5f && turn % 3 == 2 : x > .05f && Pad.Undo; if (robot ? turn >= 7 : Pad.Bag) break; if (!blow && !swing) continue; if (Purse.soap <= 0 && film <= .05f) break; if (film <= .05f) { yield return Dip(); if (!robot && !(swing ? Pad.Dash : Pad.Hit)) { x = 0; continue; } } x = idle = 0; turn++;
            if (swing)
            {
                step = "휘두르기"; float s = 0, em = 0; bool run = !robot && b.speed > .6f; while (run ? Pad.Dash && film > 0 : s < .62f)
                {
                    s += dt; em += dt; Jar(); float u = Mathf.Clamp01(s / .62f), a = run ? 74 + 8 * Mathf.Sin(s * 5) : Mathf.Lerp(82, -58, E(u)); var arm = new Vector3(.112f, .93f, 0) + Quaternion.Euler(0, a, 0) * new Vector3(0, .05f + .06f * Mathf.Sin(u * Mathf.PI), .285f); var o = Ring(); Wand(Vector3.Lerp(wand.localPosition, arm, Mathf.Min(1, dt * 26)), Quaternion.Slerp(wand.localRotation, Quaternion.Euler(18, a + 90, 0), dt * 14)); b.lean = run ? 0 : 6 * Mathf.Sin(u * Mathf.PI); float gap = run ? .045f : .034f; if (em > gap && s > .08f) { em = 0; var v = run ? t.transform.forward * b.speed * .12f : t.transform.TransformDirection((Ring() - o) / Mathf.Max(dt, .004f)) * .16f + t.transform.forward * .22f; Bubbles.Add(t, W(Ring()), v + Vector3.up * .16f + Random.insideUnitSphere * .10f, Rn(.012f, .036f)); made_++; film -= run ? .035f : .05f; }
                    yield return null;
                }
                b.lean = 0; film = run ? Mathf.Max(0, film) : 0; Snd("whoosh", .2f, 1.4f); step = "불기"; last = $"비눗방울 {made_}개, 제일 큰 것 {best * 200:0}cm"; continue;
            }
            // 불기. 막대를 입 앞에 대고, 누르고 있으면 부풂. 너무 불면 얼굴 앞에서 터짐
            float r = .008f, sec = 0, lim = Rn(.088f, .122f), em2 = 0; bool pop = false, still_ = !robot && Pad.Move.sqrMagnitude > .1f; facing = t.cam.yaw + 180 - 46; if (!still_) { t.cam.near = 1; t.cam.snug = 2.35f; } float goal = turn % 3 == 1 ? .085f : .0f; var from = wand.localPosition; var up = Quaternion.Euler(-4, 0, 0); Vector3 Lip() => Mouth + new Vector3(0, -.073f * S - .002f, .040f); yield return For(.14f, u => { if (!still_) Turn(); Jar(); Wand(Vector3.Lerp(from, Lip(), E(u)), Quaternion.Slerp(wand.localRotation, up, u)); }); bool tap = robot ? goal <= 0 : !Pad.Hit;
            if (tap)
            {
                // 톡 불었음. 자잘한 게 한 줄로
                step = "톡톡"; for (int i = 0; i < 4 && film > 0; i++) { yield return For(.075f, u => { if (!still_) Turn(); Jar(); Wand(Lip(), up); Loop2(.5f, 1.25f); }); Bubbles.Add(t, W(Ring() + Vector3.forward * .02f), t.transform.forward * Rn(.75f, 1.15f) + Random.insideUnitSphere * .14f + Vector3.up * .10f, Rn(.012f, .026f)); made_++; film -= .13f; Snd(Tik, .10f, 1.8f); }
                Loop2(0); step = "불기"; last = $"비눗방울 {made_}개, 제일 큰 것 {best * 200:0}cm"; continue;
            }
            step = "크게"; while (robot ? r < goal : Pad.Hit)
            {
                sec += dt; r += dt * Mathf.Lerp(.030f, .050f, Mathf.Clamp01(sec * .7f)) * (1.15f - r * 4.5f); if (r > lim) { pop = true; break; } float edge = Mathf.InverseLerp(lim * .72f, lim, r); if (!still_) Turn(); Jar(); Wand(Lip() + Random.insideUnitSphere * .0016f * edge, up); Loop2(.35f + .25f * edge, .95f + r * 2); var c = Ring() + new Vector3(0, -.006f * edge, .004f + r * .95f); Set(bub, c, Quaternion.Euler(20, 40, 10)); bub.localScale = new Vector3(1 - .05f * edge * Mathf.Sin(sec * 17), 1 + .05f * edge * Mathf.Sin(sec * 17), 1 + .10f * (1 - r / lim)) * r * 2; skin.SetFloat("_Wob", .25f + .75f * edge); pane.localScale = Vector3.zero; if ((em2 -= dt) < 0) { em2 = .12f; }
                b.lean = 3; yield return null;
            }
            Loop2(0); b.lean = 0; bub.localScale = Vector3.zero; film = 0; if (pop) { Bubbles.Splat(t, W(bub.localPosition), r); me.Face(1); Say("앗 따거.", "으, 비눗물 튀었어.", "아 조금만 더 불걸."); step = "터짐"; yield return For(.9f, u => { Jar(); Wand(Vector3.Lerp(wand.localPosition, hold, dt * 6), Quaternion.identity); }); me.Face(0); step = "불기"; continue; }
            Bubbles.Add(t, W(bub.localPosition), t.transform.forward * .34f + Vector3.up * .10f, r); made_++; if (r > best) { best = r; if (r > .055f) { float old = robot ? 0 : PlayerPrefs.GetFloat("추억비눗방울", 0); if (r > old && r > .08f) { if (!robot) PlayerPrefs.SetFloat("추억비눗방울", r); Say("이거 봐, 이만해!", "와 내 머리만 하다."); } else Say("오 크다.", "올라간다."); Smile(); } } step = "불기"; last = $"비눗방울 {made_}개, 제일 큰 것 {best * 200:0}cm";
        }
        Loop2(0); t.talk.Hint(); Drop(bub); if (Purse.soap <= 0) { Say("다 썼네.", "물 타면 또 되나?"); StartCoroutine(Away(wand)); yield return Stash(jar, 1); } else { StartCoroutine(Away(wand)); yield return Away2(jar); } yield return new WaitForSeconds(.4f);
    }
    void Loop2(float v, float p = 1) { if (!loop) { loop = gameObject.AddComponent<AudioSource>(); loop.loop = true; loop.playOnAwake = false; } if (loop.clip != Puh) { loop.clip = Puh; loop.volume = 0; loop.Play(); } if (!loop.isPlaying && v > 0) loop.Play(); loop.volume = v; loop.pitch = p; if (v <= 0) loop.Stop(); }
    public static AudioClip Tik => Clip("방울 톡", .06f, (x, r) => (Mathf.Sin(6.2832f * (1500 - 9000 * x) * x) * .7f + Nz(r) * .35f) * Mathf.Exp(-x * 130));

    // ── 왕로봇 ── 바닥에 세우면 뒤뚱뒤뚱 걸어감. 단추를 누르면 주먹을 쏨
    static AudioClip Beep => Clip("로봇 삐리", .42f, (x, r) => { int k = (int)(x / .07f); float f = new[] { 880, 1175, 988, 1319, 880, 1568 }[k % 6], q = Mathf.Repeat(x, .07f); return Mathf.Sign(Mathf.Sin(6.2832f * f * x)) * .16f * Mathf.Clamp01((.066f - q) * 200); });
    static AudioClip Cog => Clip("로봇 태엽", .5f, (x, r) => { float q = Mathf.Repeat(x, .05f); return Nz(r) * Mathf.Exp(-q * 160) * .4f + Mathf.Sin(6.2832f * 92 * x) * .06f; });
    // 조립 로봇 상자. 밖에서는 흔들어 보고 그림만 봄. 만드는 건 집 책상(ChJorip)
    IEnumerator Sangja_(int k)
    {
        step = "로보 상자"; var x = Prop(Jorip.Lid(k), Jorip.Ink_); var at = C + new Vector3(0, .02f, .02f); var see = Quaternion.Euler(-14, 180, 0); yield return Out(x, at, see, new Vector3(-.05f, -.02f, 0)); x.localScale = Vector3.one; void Hold(Vector3 p, Quaternion q) { Set(x, p, q); R(p + q * new Vector3(-.052f, -.012f, 0)); L(p + q * new Vector3(.052f, -.012f, 0)); } yield return For(1.0f, u => { Hold(at, see); Turn(); }); bool have = false; yield return For(1.1f, u => { float w = Mathf.Sin(u * 34) * Mathf.Sin(u * Mathf.PI); Hold(at + new Vector3(.030f * w, .10f * E(Mathf.Clamp01(u * 5)) * E(Mathf.Clamp01(5 - u * 5)), 0), see * Quaternion.Euler(0, 0, 9 * w)); if (Mathf.Abs(w) > .8f && !have) { have = true; Snd("tagak", .35f, Rn(1.2f, 1.6f)); } else if (Mathf.Abs(w) < .3f) have = false; }); if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Jip") Say("책상에서 만들어야지."); else Say("집에 가서 만들어야지.", "빨리 집에 가고 싶다.", "여기서 뜯으면 부품 잃어버려."); yield return For(1.0f, u => Hold(at, see)); yield return For(.3f, u => { Hold(Vector3.Lerp(at, Hip, E(u)), see); x.localScale = Vector3.one * Mathf.Clamp01(3 - u * 3); });
    }
    IEnumerator Robo()
    {
        step = "로봇"; if (!t.cam.still) facing = t.cam.yaw + 72; var k = Old("robot"); k.localScale = Vector3.one; yield return Out(k, C - new Vector3(0, .13f, -.02f), Quaternion.Euler(0, 12, 0), new Vector3(.030f, .10f, 0)); k.localScale = Vector3.one; Snd(Beep, .6f); yield return For(.8f, u => { Set(k, C - new Vector3(0, .13f, -.02f), Quaternion.Euler(0, 12 + 40 * Mathf.Sin(u * 6), 0)); R(k.localPosition + new Vector3(.045f, .10f, 0)); L(k.localPosition + new Vector3(-.045f, .10f, 0)); Turn(); }); want[1] = 0; var f = t.transform.forward; k.SetParent(null, true); var p0 = k.position; me.reach = p0 + Vector3.up * .20f; me.reachW = 1; want[0] = 0; me.Go(Acting.Squat); var at = t.transform.position + f * .42f; var r0 = k.rotation; yield return For(.6f, u => { k.SetPositionAndRotation(Vector3.Lerp(p0, at, E(u)), Quaternion.Slerp(r0, Quaternion.LookRotation(f), u)); me.reach = k.position + Vector3.up * .20f; me.See(k.position); }); Snd("tok", .4f, 1.3f); me.Off(); yield return new WaitForSeconds(.3f);
        Free(); t.cam.near = 0; t.talk.Hint("왼쪽 단추", "주먹 쏘기", "G", "줍기"); float yaw = Quaternion.LookRotation(f).eulerAngles.y, s = 0, tick = 0, cool = 0; int shots = 0; bool told = false; var p = at; while (robot ? s < 6 : !Pad.Bag)
        {
            s += dt; cool -= dt; bool go = cool < 0; if (go) { var fw = Quaternion.Euler(0, yaw, 0) * Vector3.forward; if (Physics.Raycast(p + Vector3.up * .1f, fw, .22f, ~(1 << 2), QueryTriggerInteraction.Ignore) || !Physics.Raycast(p + fw * .12f + Vector3.up * .1f, Vector3.down, .2f, ~(1 << 2), QueryTriggerInteraction.Ignore)) yaw += 150 * dt; else p += fw * .16f * dt; if ((tick -= dt) < 0) { tick = .5f; Snd(Cog, p, .7f); } } float ph = s * 9; k.SetPositionAndRotation(p + Vector3.up * .006f * Mathf.Abs(Mathf.Sin(ph)) * (go ? 1 : 0), Quaternion.Euler(0, yaw, go ? 6 * Mathf.Sin(ph) : 0));
            if (robot ? s > 1.5f && shots < 2 && cool < -1 : Pad.Click && cool < 0) { shots++; cool = .7f; Snd(Beep, p, .9f); t.StartCoroutine(Fist_(p + Quaternion.Euler(0, yaw, 0) * new Vector3(.065f, .108f, .03f), Quaternion.Euler(0, yaw, 0) * Vector3.forward)); if (shots == 1) Say("주먹 발사!", "받아라!"); }
            if (!told && him && (him.transform.position - p).magnitude < 3 && s > 2.5f) { told = true; Tell(him, "와 그거 1등 아냐?", "나 한 번만.", "나도 하나만 해 보자."); } t.Look(p + Vector3.up * .15f); if ((p - t.transform.position).magnitude > 9) break; yield return null;
        }
        t.Unlook(); t.talk.Hint(); if (!t.cam.still) { var d = p - t.transform.position; d.y = 0; t.walk.busy = true; yield return To_(p - d.normalized * .40f, Quaternion.LookRotation(d).eulerAngles.y); } me.Go(Acting.Pick); for (float x = 0; x < .45f; x += dt) { me.reach = Vector3.Lerp(me.Palm, p + Vector3.up * .20f, x / .45f); me.reachW = x / .45f; yield return null; } me.Off(); k.SetParent(t.transform, true); var a = k.localPosition; var q = k.localRotation; yield return For(.4f, u => { Set(k, Vector3.Lerp(a, new Vector3(.12f, .62f, .16f), E(u)), Quaternion.Slerp(q, Quaternion.identity, u)); R(k.localPosition + new Vector3(.03f, .16f, 0)); }); yield return Away(k); last = $"로봇 주먹 {shots}번";
    }
    IEnumerator Fist_(Vector3 p, Vector3 f) { var g = Prop(St.Ball, St.Plain(new Color32(240, 192, 42, 255), .8f)); g.SetParent(null, true); g.localScale = Vector3.one * .04f; float v = 3.2f, y = .6f; for (float x = 0; x < 2.5f; x += dt) { y -= 5 * dt; var s = (f * v + Vector3.up * y) * dt; if (Physics.Raycast(p, s, out var h, s.magnitude + .02f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { if (h.normal.y > .7f) { y = Mathf.Abs(y) * .4f; v *= .7f; s = Vector3.zero; } else { f = Vector3.Reflect(f, h.normal); f.y = 0; v *= .4f; var a = h.collider.GetComponentInParent<Acting>(); if (a && a != me) { Tell(a, "아야.", "아 뭐야."); a.Kick(6, -40); } s = Vector3.zero; } Snd("tok", .3f, 1.8f); } p += s; if (!g) yield break; g.position = p; yield return null; } if (g) Destroy(g.gameObject); }
}

// 떠다니는 비눗방울. 바람에 밀리다가 저절로 터지거나, 부딪히거나, 애들이 손뼉 쳐서 터뜨림
public class Bubbles : MonoBehaviour
{
    class B { public Transform t; public Vector3 p, v; public float r, age, life, seed; public Acting by; } static Bubbles one; readonly List<B> all = new List<B>(); Toucher t; Acting me; Material small, big; float look; int frame; readonly HashSet<Acting> on = new HashSet<Acting>(); public static int caught; public static int Count => one ? one.all.Count : 0;
    public static void Add(Toucher t, Vector3 p, Vector3 v, float r)
    {
        if (!one) { one = new GameObject("비눗방울들").AddComponent<Bubbles>(); one.t = t; one.me = Pocket.one ? Pocket.one.me : null; one.small = new Material(Stuff.One.bubMat); one.small.SetFloat("_Wob", .22f); one.small.SetFloat("_Fat", .8f); one.big = new Material(Stuff.One.bubMat); one.big.SetFloat("_Wob", .62f); } if (one.all.Count > 150) one.Pop(one.all[0]);
        var g = new GameObject("방울").transform; g.SetParent(one.transform, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Ball; var q = g.gameObject.AddComponent<MeshRenderer>(); q.sharedMaterial = r > .045f ? one.big : one.small; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.SetPositionAndRotation(p, Random.rotation); g.localScale = Vector3.one * r * 2; one.all.Add(new B { t = g, p = p, v = v, r = r, life = Random.Range(6, 13) + r * 40, seed = Random.value * 99 });
    }
    public static void Splat(Toucher t, Vector3 p, float r) { Ch.Spray(p, Vector3.down * .1f, r * 7 + .3f, 6 + (int)(r * 160), .009f, .35f, new Color(.86f, .95f, 1, .85f), true); Sfx.Play(t.ear, Meok.Tik, Mathf.Clamp01(.35f + r * 6) / (1 + .2f * Vector3.Distance(p, t.cam.transform.position)), Mathf.Lerp(1.5f, .6f, r / .1f)); }
    void Pop(B b) { Splat(t, b.p, b.r); if (b.t) Destroy(b.t.gameObject); all.Remove(b); }
    void Update()
    {
        if (!t) return; float dt = Mathf.Min(Time.deltaTime, .05f), T = Time.time; frame++; var wind = new Vector3(.11f * Mathf.Sin(T * .31f) + .05f, 0, .07f * Mathf.Cos(T * .23f)); var me_ = t.transform.position; for (int i = all.Count - 1; i >= 0; i--)
        {
            var b = all[i]; b.age += dt; var n = new Vector3(Mathf.PerlinNoise(b.seed, T * .5f) - .5f, Mathf.PerlinNoise(b.seed + 9, T * .45f) - .46f, Mathf.PerlinNoise(b.seed + 21, T * .5f) - .5f) * .40f; var goal = wind + n + Vector3.down * (.012f + b.r * .5f); b.v = Vector3.Lerp(b.v, goal, 1 - Mathf.Exp(-1.7f * dt)); b.p += b.v * dt; b.t.position = b.p;
            if (b.age > b.life) { Pop(b); continue; } if ((frame + i) % 3 == 0 && b.age > .12f && Physics.CheckSphere(b.p, b.r * .85f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { Pop(b); continue; }
            if (b.age > .7f) { var d = b.p - me_; float h = d.y; d.y = 0; if ((b.p - me_ - Vector3.up * 1.10f).magnitude < .13f + b.r || h < 1 && h > 0 && d.magnitude < .13f + b.r) Pop(b); }
        }
        if ((look -= dt) > 0 || all.Count < 2 || on.Count >= 3) return; look = .35f; foreach (var a in FindObjectsByType<Acting>(FindObjectsSortMode.None)) { if (a == me || !a.folk || on.Contains(a) || ChDan.taken.Contains(a) || t.cam.still) continue; var b = Next(a.transform.position, a.transform.position, 3.6f); if (b == null) continue; StartCoroutine(Chase(a)); break; }
    }
    B Next(Vector3 at, Vector3 home, float far) { B o = null; float best = far; foreach (var b in all) { if (b.by || b.age < .9f || b.p.y > 1.62f || b.p.y < .35f) continue; var d = b.p - at; d.y = 0; var h = b.p - home; h.y = 0; if (h.magnitude > 4 || d.magnitude > best) continue; best = d.magnitude; o = b; } return o; }
    IEnumerator Chase(Acting a)
    {
        on.Add(a); var T = a.transform; var home = T.position; float yaw = T.eulerAngles.y, s = 0, sp = 0; var back = a.Keep(); var f = a.folk; a.Off(); a.Face(2); int n = 0; bool host = Pocket.one && a == Pocket.one.him; if (Random.value < .7f) t.talk.Tell(a.Head, new[] { "어 비눗방울이다.", "내가 다 터뜨린다.", "저거 내 거!" }[Random.Range(0, 3)], false, true);
        while (s < 9 && !(host && t.cam.still))
        {
            var b = Next(T.position, home, 4.5f); if (b == null) { s += .1f; f.speed = 0; sp = 0; yield return new WaitForSeconds(.1f); if (s > 1.2f) break; continue; } b.by = a; float w = 0; bool hop = false; while (s < 9 && all.Contains(b) && !(host && t.cam.still))
            {
                float dt = Time.deltaTime; s += dt; var d = b.p - T.position; d.y = 0; float m = d.magnitude; var to = d.normalized; bool block = m > .3f && Physics.Raycast(T.position + Vector3.up * .5f, to, .38f, ~(1 << 2), QueryTriggerInteraction.Ignore); var gap = me ? me.transform.position - T.position : Vector3.one * 9; gap.y = 0; block |= gap.magnitude < .42f && Vector3.Dot(gap, to) > 0; sp = Mathf.MoveTowards(sp, block || m < .27f ? 0 : Mathf.Clamp(m * 3, .5f, 2.5f), 9 * dt); T.position += to * Mathf.Min(sp * dt, Mathf.Max(0, m - .24f)); f.speed = sp; if (m > .05f) T.rotation = Quaternion.RotateTowards(T.rotation, Quaternion.LookRotation(to), 560 * dt); a.See(b.p);
                bool near = m < .55f; w = Mathf.MoveTowards(w, near ? 1 : 0, dt * 6); a.reach = b.p + T.right * (.05f + b.r * .6f) * (2 - w); a.reach2 = b.p - T.right * (.05f + b.r * .6f) * (2 - w); a.reachW = a.reachW2 = w; if (near && !hop && b.p.y > 1.16f) { hop = true; StartCoroutine(Hop(f)); } if (block && s > 2 && m > .6f) break; if (near && w >= 1 && (a.Palm - b.p).magnitude < b.r + .11f) { n++; caught++; Sfx.Play(t.ear, "slap", .22f, 1.5f); Pop(b); if (n == 1 || n == 4) t.talk.Tell(a.Head, new[] { "잡았다!", "터졌다!", "하나 더 불어 봐." }[Random.Range(0, 3)], false, true); break; } yield return null;
            }
            if (all.Contains(b)) b.by = null; for (float x = 0; x < .22f; x += Time.deltaTime) { a.reachW = a.reachW2 = Mathf.MoveTowards(a.reachW, 0, Time.deltaTime * 6); f.speed = sp = Mathf.MoveTowards(sp, 0, Time.deltaTime * 9); yield return null; }
        }
        a.reachW = a.reachW2 = a.lookW = 0; f.speed = 0; f.hop = 0; if (!(host && t.cam.still)) { yield return ChNol.Stroll(a, home, yaw, 1.4f); } a.Face(0); if (!(host && t.cam.still)) back(); on.Remove(a);
    }
    static IEnumerator Hop(FolkAnim f) { for (float x = 0; x < .36f; x += Time.deltaTime) { float u = x / .36f; f.hop = .15f * 4 * u * (1 - u); yield return null; } f.hop = 0; }
}
