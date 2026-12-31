using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 비 오는 날 집 뒷부분. 정전이랑 손전등, 등 밟고 두꺼비집 올리기, 부침개 먹으며 축구 보기, 발자국 걸레질. 앞부분은 IyBiga.cs
public partial class Iyagi
{
    IEnumerator Jeong(string k, string[] a)
    {
        string A(int n) => n < a.Length ? a[n] : ""; float X(int n) => F(A(n));
        switch (k)
        {
            case "정전": Jeongjeon(); return null; case "손전등": return Sonjeon(); case "두꺼비집" when IyTest_: play_ += 25; Bulkyeo(); return null; case "두꺼비집": return Dukkeobi(); case "등위": Deungwi(); return null;
            case "부침개": Buchimgae(); return null; case "풀먹기": if (A(0) == "한장") Hanjang(); else bapStop = false; return null; case "남은장": StartCoroutine(Nameunjang(Find(A(0)))); return null;
            case "축구": Chukgu(A(0)); return null; case "전광판": { var j = FindAnyObjectByType<Jeongwang>(); if (j) { j.half1 = X(2) < 46; j.Reset_((int)X(0), (int)X(1), X(2)); j.rate = 0; } return null; } case "울림": Ullyeo(A(0) == "" ? 1 : X(0)); return null; case "때려": return Ttaeryeo(Find(A(0)), new Vector3(X(1), X(2), X(3)));
            case "걸레질": Geolle(); return null; case "걸레시작": geolGo = true; ui.Keys("마우스", "문지르기"); return null; case "발자국": BalJa(new Vector3(F(A(0)), Here_ + .004f, F(A(1))), F(A(2)), F(A(3)), 1); return null; case "걸레끝": return GeolleEnd();
        }
        known = false; return null;
    }

    // ── 정전 ── 해가 있어도 비 오는 날 불 나간 거실만큼 어둡게. 구운 빛은 노출로 줄임
    void Jeongjeon()
    {
        foreach (var n in new[] { "드라이기", "계단 물" }) { var o = left.Find(q => q && q.name == n); if (o) Destroy(o); } var g = FindAnyObjectByType<Geim>(); if (g && g.On) g.Kkeuda(); if (tvR) tvR.enabled = tvL.enabled = false; Bam.Set(Nt("정전", .94f), Nt("정전사람", .20f), Nt("정전노출", .35f)); Set("불", 0); if (!black) { Sfx.Play(ear, "clack", .5f, .5f); Sfx.Play(ear, "tagak", .3f, .6f); } if (bi_) bi_.volume = .46f;
        if (file == "13" && label == "두꺼비집") Jeondeung(() => Find("현우"), () => me ? Vector3.Lerp(dukk ? dukk.position : DukZ, me.Top, .35f) : DukZ);
    }
    void Bulkyeo() { Set("불", 1); Bam.Set(0); Shader.SetGlobalVector("_Dark", new Vector4(.90f, .925f, .965f, 1)); if (jeonL) { left.Remove(jeonL.gameObject); Destroy(jeonL.gameObject); Destroy(jeon.gameObject); Bam.Torch(Vector3.zero, Vector3.up, 0); } if (bi_) bi_.volume = .34f; }

    // 손전등. 든 사람 오른손에 붙고 to를 비춤
    Transform jeon; Late jeonL; void Jeondeung(System.Func<Baeu> who, System.Func<Vector3> to)
    {
        jeon = Stuff.One.Make("torch"); left.Add(jeon.gameObject); jeonL = new GameObject("손전등 든 손").AddComponent<Late>(); left.Add(jeonL.gameObject); var l = new GameObject("손전등 빛").AddComponent<Light>(); l.transform.SetParent(jeonL.transform, false); l.type = LightType.Spot; l.spotAngle = 62; l.innerSpotAngle = 20; l.range = 9; l.color = new Color(1, .93f, .78f); l.intensity = Nt("전등", 16); l.shadows = LightShadows.Soft; l.shadowNearPlane = .1f; var soft = new GameObject("튕긴 빛").AddComponent<Light>(); soft.transform.SetParent(jeonL.transform, false); soft.type = LightType.Point; soft.range = 2.6f; soft.color = new Color(1, .90f, .74f); soft.intensity = Nt("전등튕김", .55f); soft.shadows = LightShadows.None; var dir = Vector3.forward; float se = -1;
        jeonL.go = () =>
        {
            var b = who(); if (!b || !b.act) return; var z = b.transform; float t = Time.time; var h = z.TransformPoint(.14f, .68f, .22f); Son1(b, 0, h, 1); Mohjim(b, 0, .8f); var p = SonJari(b, 0, h); var goal = to() - p; goal += (z.right * Mathf.Sin(t * 1.3f) + Vector3.up * Mathf.Sin(t * 1.9f)) * .05f * goal.magnitude; dir = Vector3.Slerp(dir, goal.normalized, 1 - Mathf.Exp(-9 * Time.deltaTime)).normalized; var q = Quaternion.LookRotation(dir); jeon.SetPositionAndRotation(p, q); l.transform.SetPositionAndRotation(p + dir * .10f, q);
            float far = 3; if (Physics.Raycast(p + dir * .12f, dir, out var hit, 6, ~(1 << 2 | 1 << 5), QueryTriggerInteraction.Ignore)) far = hit.distance; float se1 = Nt("전등", 13) * Mathf.Clamp(Mathf.Pow(far / 3.1f, 2.5f), .055f, 1.15f); se = se < 0 ? se1 : Mathf.Lerp(se, se1, 1 - Mathf.Exp(-5 * Time.deltaTime)); l.intensity = se; soft.transform.position = p + dir * Mathf.Max(.25f, far - Mathf.Min(1.1f, far * .6f)); soft.intensity = Nt("전등튕김", .55f) * Mathf.Clamp(far / 3, .22f, 1); Bam.Torch(p + dir * .1f, dir, Nt("전등사람", 3.2f), .72f);
        };
    }
    // 손전등 들고 현관까지. 애들이 뒤에 붙어 오면서 서로 밟음
    IEnumerator Sonjeon()
    {
        var to = new Vector3(-1.20f, Here_, -2.80f); int slot = 0; Jeondeung(() => me, () => { var c = boy.cam.transform; return me.transform.position + Vector3.up * .55f + Vector3.ProjectOnPlane(c.forward, Vector3.up).normalized * 3.2f + Vector3.up * Mathf.Clamp(c.forward.y + .20f, -.5f, .6f) * 3; }); Sfx.Play(ear, "tagak", .5f, 1.2f); yield return Wait(.5f, false); foreach (var n in new[] { "덕배", "현우", "보라" }) { var b = Find(n); if (!b) continue; b.frozen = false; b.Body(""); b.Follow(me, slot++); }
        me.Body(""); if (!free) Free(); boy.things = Eopseum; eye.Toward(to); float t = 0, bab = 1.6f; var was = me.transform.position; if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; me.Go(to, null); me.pace = .7f; }
        while (true) { yield return null; float dt = Time.deltaTime; t += dt; float d = Jul_(me.transform.position, to, new Vector3(-1.35f, 0, -4.0f)), v = Ground(me.transform.position - was).magnitude; was = me.transform.position; if (v > .3f * dt) bab -= dt; if (bab < 0) { bab = Random.Range(1.9f, 2.8f); Banter2("밟힘"); } ui.Way(new Vector3(-1.0f, 1.3f, -4.1f), t > 5 ? 1 : 0); if (d < .60f && Bin) break; if (gil && t > 25) { Note("못 감 두꺼비집"); break; } }
        me.pace = 1; walkT += t; ui.Way(default, 0); Lock(); me.Halt(); ui.Task("");
    }

    // ── 두꺼비집 ── 엎드린 등 위에서 마우스로 중심 잡으면서 그대로 위로 밈(A, D도 됨). 세게 밀수록 몸이 흔들리고, 떨어지면 다시
    static readonly Vector3 DeungP = new Vector3(-1.13f, 0, -4.10f); float DeungH => Nt("등높이", .335f); Vector3 Deung0 => new Vector3(-.925f, DeungH, -4.06f);
    static readonly Acting.Pose Olryeo = new Acting.Pose().Hip(0, .012f, 0, -2).Back(-3, 0, 0, -3, 0, 0).Head(-22).Hand(.06f, 1.12f, .16f, -.30f, .80f, .05f).Elbow(1.4f, .7f, .2f, .5f).Foot(.030f, 0, .010f, -.030f, 0, -.020f).Tip(10, 10, 14, -14);
    void DeokNe(Baeu d) { d.frozen = false; d.Put(DeungP, 90, true); d.Body("네발"); d.act.Snap(Baeu.Jase_("네발")); d.Pin(60); d.Look(DeungP + new Vector3(.9f, .05f, .25f)); }
    void Deungwi() { var d = Find("덕배"); if (!d) return; DeokNe(d); me.frozen = false; me.Put(Deung0, 176, true); me.act.Snap(Olryeo); me.act.Go(Olryeo, 3); Son1(me, 0, Jap(1), 1); if (dukl) dukl.localPosition = new Vector3(.085f, .030f, .035f); }
    Vector3 Jap(float lev) => (dukk ? dukk.position : DukZ) + new Vector3(.085f, Mathf.Lerp(-.028f, .030f, lev), .058f);
    IEnumerator Dukkeobi()
    {
        var d = Find("덕배"); if (!d || !dukk) { Note("두꺼비집 없음"); yield break; } float t0 = Time.time; dukl.localPosition = new Vector3(.085f, -.028f, .035f); d.Go(new Vector3(-1.0f, 0, -3.35f), 180); yield return Till(d); d.frozen = true; yield return Georeo(d, 1.1f, new Vector3(-1.13f, 0, -3.9f), DeungP); d.folk.speed = 0; d.frozen = false; d.Put(DeungP, 90, true); d.Body("네발"); d.Look(DeungP + new Vector3(.9f, .05f, .25f)); d.Pin(90); yield return Wait(.7f, false);
        var z = me.transform; float hard = 1, lev = 0; int falls = 0; var eyeP = (new Vector3(.16f, 1.46f, -2.62f), new Vector3(-.92f, 1.06f, -4.20f)); eye.Fix(eyeP.Item1, eyeP.Item2, 42); me.frozen = true;
        while (true)
        {
            // 올라서기
            me.act.Off(); yield return Georeo(me, 1.2f, new Vector3(-.90f, 0, -3.66f)); me.folk.speed = 0; var p0 = z.position; var q0 = z.rotation; var q1 = Quaternion.Euler(0, 176, 0); me.act.Go(Olryeo, 3, .8f); yield return Over_(.42f, u => { z.SetPositionAndRotation(Vector3.Lerp(p0, Deung0, Ease_(u)) + Vector3.up * .10f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(q0, q1, Ease_(u))); }); d.act.Kick(1, -.5f); d.act.Kick(6, 40); Sfx.Play(ear, "pusi", .3f, .8f); Banter("등"); ui.Keys("마우스", "안 떨어지게 위로 밀기");
            float roll = 0, rv = Random.Range(-.3f, .3f), t = 0, say = Random.Range(3.5f, 5), push = 0, tick = 0, sd = Random.Range(0, 50f); bool off = false;
            while (lev < 1)
            {
                yield return null; float dt = Mathf.Min(Time.deltaTime, .05f); t += dt; tick -= dt; var sv = Pad.Stroke() / Ttara.Px; float m = Pad.Move.x, up = Mathf.Max(0, sv.y), mx = Mathf.Clamp(sv.x, -70, 70); if (bot) { float e = roll + rv * .30f, m_ = Mathf.Abs(e) > .10f ? -Mathf.Sign(e) : 0, up_ = t > 1.1f && Mathf.Abs(roll) < .45f ? 620 * dt * Mathf.Lerp(.8f, 1.2f, skill) : 0; if (son) Hand_(new Vector2(m_ * 920 * dt, up_)); else { m = m_; up = up_; } } if (t < .5f) up = mx = 0; rv += mx * .005f;
                float wob = (Mathf.PerlinNoise(sd + t * .9f, 1) - .5f) * 3.4f; int n = Mathf.CeilToInt(dt / .008f); float h = dt / n; for (int i = 0; i < n; i++) { rv += (3.2f * roll + (wob + push * Mathf.Sin(t * 13) * 5) * hard + m * 4.6f) * h; rv *= Mathf.Exp(-1.5f * h); roll += rv * h; } push = Mathf.MoveTowards(push, Mathf.Clamp01(up / Mathf.Max(.001f, dt) / 1500), dt * 7);
                float was = lev; lev = Mathf.Max(0, lev + Mathf.Min(up, 760 * dt) / Mathf.Lerp(520, 860, lev) - (up < .5f ? dt * .75f : dt * .15f)); if (lev > was && tick < 0) { tick = .11f; Sfx.Play(ear, "tick", .10f + .10f * lev, .6f + lev * .5f); }
                dukl.localPosition = new Vector3(.085f, Mathf.Lerp(-.028f, .030f, lev), .035f); float lean = roll * 13; z.SetPositionAndRotation(Deung0 + z.right * roll * .05f + Vector3.up * .006f * Mathf.Sin(t * 9) * (1 + push * 2), q1 * Quaternion.Euler(0, 0, -lean)); Son1(me, 0, Jap(lev) + Vector3.up * .004f * Mathf.Sin(t * 31) * push, 1); me.act.reach2 = z.TransformPoint(-.30f - .05f * Mathf.Abs(roll), .84f + .16f * roll, .05f); me.act.reachW2 = Mathf.Clamp01(Mathf.Abs(roll) * 2.2f); if (Random.value < dt * (2 + 5 * Mathf.Abs(roll))) d.act.Kick(3 + Random.Range(0, 3), Random.Range(-16f, 16f)); d.act.shake = .006f + .010f * Mathf.Abs(roll); me.folk.say = Mathf.MoveTowards(me.folk.say, me.Saying ? 1 : 0, dt * 5);
                if ((say -= dt) < 0) { say = Random.Range(3.2f, 4.6f); Banter("등"); } if (Mathf.Abs(roll) > 1) { off = true; break; } if (t > 40) lev = 1;
            }
            if (!off) break; falls++; hard *= .72f; lev = 0; ui.Keys(); Empty(me); float s = Mathf.Sign(roll); Sfx.Play(ear, "flap", .4f, .8f); var a = z.position; var qa = z.rotation; var land = new Vector3(-.92f - s * .10f, 0, -3.66f); me.act.Go(Acting.Shock, 4); yield return Over_(.34f, u => z.SetPositionAndRotation(Vector3.Lerp(a, land, u) + Vector3.up * (.05f * Mathf.Sin(u * Mathf.PI) - 0), Quaternion.Slerp(qa, Quaternion.Euler(0, 190, 0), u))); z.SetPositionAndRotation(land, Quaternion.Euler(0, 190, 0)); me.act.Go(Acting.Squat, 3.4f, .5f); me.act.Kick(1, -1.2f); eye.Bump(.03f); Sfx.Play(ear, "kung", .45f, 1.1f); dukl.localPosition = new Vector3(.085f, -.028f, .035f); Banter("등떨어짐"); d.act.shake = 0; yield return Wait(.9f, false);
        }
        if (son) { Key_(); Hand_(default); } ui.Keys(); d.act.shake = 0; dukl.localPosition = new Vector3(.085f, .030f, .035f); Sfx.Play(ear, "clack", .7f, .6f); Sfx.Play(ear, "kung", .3f, 1.6f); z.SetPositionAndRotation(Deung0, Quaternion.Euler(0, 176, 0)); me.frozen = false; me.Put(Deung0, 176, true); yield return Wait(.10f, false); Bulkyeo(); play_ += Time.time - t0; Note($"두꺼비집 {Time.time - t0:0}초, 떨어짐 {falls}"); yield return Wait(.5f, false);
    }

    // ── 부침개 ── 상 위 그릇을 치우고 큰 접시에 여섯 장. 집을 때마다 한 조각씩 없어짐
    readonly List<List<Transform>> jang = new List<List<Transform>>(); System.Action<Bapja> jipda; static readonly Vector3 Sang = new Vector3(.35f, .306f, -.62f);
    static Mesh Jeonjo(float r, float a0, float a1, float h)
    {
        const int n = 7; var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); Vector3 P(float a, float y) => new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r); void V_(Vector3 p) { v.Add(p); uv.Add(new Vector2(.5f + p.x / r * .485f, .5f + p.z / r * .485f)); } void Q(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { int k = v.Count; V_(a); V_(b); V_(c); V_(d); t.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
        int o = v.Count; V_(new Vector3(0, h, 0)); for (int i = 0; i <= n; i++) V_(P(Mathf.Lerp(a0, a1, i / (float)n), h * (.72f + .28f * Mathf.Abs(Mathf.Sin(i * 2.3f + a0 * 5))))); for (int i = 0; i < n; i++) t.AddRange(new[] { o, o + i + 2, o + i + 1 }); for (int i = 0; i < n; i++) { float x = Mathf.Lerp(a0, a1, i / (float)n), y = Mathf.Lerp(a0, a1, (i + 1f) / n); Q(P(x, 0), P(x, h * .8f), P(y, h * .8f), P(y, 0)); } Q(new Vector3(0, 0, 0), new Vector3(0, h, 0), P(a0, h * .8f), P(a0, 0)); Q(P(a1, 0), P(a1, h * .8f), new Vector3(0, h, 0), new Vector3(0, 0, 0));
        var m = new Mesh { name = "부침개 조각" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); return m;
    }
    void Buchimgae()
    {
        float y = Here_; Bapsang(); bapStop = true; for (int i = 0; i < 4; i++) { float a = i * Mathf.PI / 2 + .4f; Chan[6 + i] = new Vector3(Sang.x + Mathf.Cos(a) * .070f, .352f, Sang.z + Mathf.Sin(a) * .070f); ChanC[6 + i] = new Color32(206, 146, 62, 255); } foreach (var x in bap) { int k = 6; float best = 9; for (int i = 6; i < 10; i++) { float d = Ground(Chan[i] - x.b.transform.position).sqrMagnitude; if (d < best) { best = d; k = i; } } x.pick = new[] { k, k, k }; }
        var hin = Cm(new Color32(244, 244, 238, 255), .72f); var pan = new GameObject("부침개 접시").transform; left.Add(pan.gameObject); pan.position = new Vector3(Sang.x, y + Sang.y, Sang.z); Ob("접시", Lathe(new[] { new Vector2(.080f, 0), new Vector2(.096f, .003f), new Vector2(.150f, .020f), new Vector2(.160f, .0235f), new Vector2(.158f, .0255f), new Vector2(.140f, .0215f), new Vector2(0, .0175f) }, 48), hin, Vector3.zero, Quaternion.identity, Vector3.one, pan);
        foreach (var (dx, dz) in new[] { (.30f, .06f), (-.31f, -.05f) }) { var j = new GameObject("간장").transform; left.Add(j.gameObject); j.position = new Vector3(Sang.x + dx, y + Sang.y, Sang.z + dz); Ob("종지", Lathe(new[] { new Vector2(.022f, 0), new Vector2(.026f, .002f), new Vector2(.038f, .020f), new Vector2(.036f, .021f), new Vector2(.024f, .006f), new Vector2(0, .005f) }, 26), hin, Vector3.zero, Quaternion.identity, Vector3.one, j); Ob("간장", Stuff.One.Rod, Cm(new Color32(44, 22, 12, 255), .92f), new Vector3(0, .0125f, 0), Quaternion.identity, new Vector3(.058f, .0006f, .058f), j); }
        jang.Clear(); var m = Pm("부침개", .34f); var rr = new System.Random(3); for (int i = 0; i < 6; i++) { var g = new GameObject("부침개").transform; g.SetParent(pan, false); g.localPosition = new Vector3(((float)rr.NextDouble() - .5f) * .012f, .0195f + i * .0052f, ((float)rr.NextDouble() - .5f) * .012f); g.localRotation = Quaternion.Euler(0, rr.Next(360), 0); var l = new List<Transform>(); for (int j = 0; j < 8; j++) l.Add(Ob("조각", Jeonjo(.128f + .006f * (float)rr.NextDouble(), j * Mathf.PI / 4, (j + 1) * Mathf.PI / 4, .0062f), m, Vector3.zero, Quaternion.identity, Vector3.one, g)); jang.Add(l); }
        // 접시에서 김이 모락모락
        jipda = x => { if (jang.Count < 2) return; var top = jang[jang.Count - 1]; var at_ = Chan[x.k]; int k = -1; float best = 9; for (int i = 0; i < top.Count; i++) { var c = top[i].TransformPoint(top[i].GetComponent<MeshFilter>().sharedMesh.bounds.center); float d = Ground(c - at_).sqrMagnitude; if (d < best) { best = d; k = i; } } if (k >= 0) { Destroy(top[k].gameObject); top.RemoveAt(k); } if (top.Count == 0) { jang.RemoveAt(jang.Count - 1); foreach (int i in new[] { 6, 7, 8, 9 }) Chan[i].y -= .0052f; } };
    }
    void Hanjang() { bapStop = true; while (jang.Count > 1) { foreach (var t in jang[jang.Count - 1]) Destroy(t.gameObject); jang.RemoveAt(jang.Count - 1); } }
    // 다들 만세 부르는 동안 하나 남은 걸 접어서 먹음
    IEnumerator Nameunjang(Baeu b)
    {
        if (!b || !b.act || jang.Count == 0) yield break; var x = bap.Find(q => q.b == b); if (x != null) { bap.Remove(x); if (x.sp) x.sp.gameObject.SetActive(false); } var one_ = jang[0]; var g = one_[0].parent; g.SetParent(null, true); left.Add(g.gameObject); var ny = Nyam.Of(b.folk); var c = g.position; b.Look(c); b.Pin(30); b.act.Go(b.Anja(1), 2.4f, .9f); var h = b.transform.TransformPoint(.10f, .37f, .24f); yield return Over_(.40f, u => Son1(b, 0, Vector3.Lerp(h, c + Vector3.up * .01f, Ease_(u)), Ease_(u))); b.act.Go(b.Anja(0), 2.4f, .9f); var q0 = g.rotation; Vector3 off = g.position - SonJari(b, 0, c);
        for (float t = 0; t < .62f; t += Time.deltaTime) { float u = t / .62f; ny.Come(ny.Lips, 1.1f); Son1(b, 0, Vector3.Lerp(c, ny.Lips + ny.Way * .05f - Vector3.up * .03f, Ease_(u)), 1); g.SetPositionAndRotation(SonJari(b, 0, c) + off * (1 - u), Quaternion.Slerp(q0, b.transform.rotation * Quaternion.Euler(-70, 0, 0), u)); g.localScale = new Vector3(Mathf.Lerp(1, .50f, u), Mathf.Lerp(1, 3, u), Mathf.Lerp(1, .62f, u)); yield return null; }
        jang.Clear(); Destroy(g.gameObject); for (int i = 0; i < 3; i++) ny.Bite(Nyam.Tteok, .62f); for (float t = 0; t < 9 && b; t += Time.deltaTime) { ny.blow = Mathf.Lerp(ny.blow, t < 7 ? .8f : 0, Time.deltaTime * 6); if (t > .3f) b.act.reachW = Mathf.MoveTowards(b.act.reachW, 0, Time.deltaTime * 4); b.Look(b.transform.position + b.transform.forward * 1.6f + Vector3.up * .5f); b.Pin(3); yield return null; } if (b) ny.blow = 0;
    }

    // ── 축구 ── 텔레비전에 나오는 경기. 처음엔 지직
    Jeongwang gyeonggi; Texture2D jijik; AudioSource jijA; void Chukgu(string how)
    {
        TvPan(); if (!tvR) return; tvR.enabled = tvL.enabled = true;
        if (how == "지직") { if (!jijik) jijik = new Texture2D(96, 72, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point }; tvR.material.SetTexture("_BaseMap", jijik); var px = new Color32[96 * 72]; var lt = new GameObject("지직").AddComponent<Late>(); left.Add(lt.gameObject); float next = 0; lt.go = () => { if ((next -= Time.deltaTime) > 0) return; next = .04f; float bar = Mathf.Repeat(Time.time * .7f, 1) * 72; for (int y = 0; y < 72; y++) { bool lo = Mathf.Abs(y - bar) < 6; for (int x = 0; x < 96; x++) { byte c = (byte)(Random.value * (lo ? 90 : 215)); px[y * 96 + x] = new Color32(c, c, (byte)Mathf.Min(255, c + 12), 255); } } jijik.SetPixels32(px); jijik.Apply(false); tvL.color = Color.white * Random.Range(.7f, .9f); }; float n = 0; jijA = Garak("지직 소리", Sfx.New("iy지직", 1.1f, (t, r) => { n += ((float)r.NextDouble() * 2 - 1 - n) * .6f; return n * .34f; }), .07f); return; }
        if (!gyeonggi) { var g = new GameObject("경기"); g.SetActive(false); left.Add(g); gyeonggi = g.AddComponent<Jeongwang>(); gyeonggi.face = tvR; gyeonggi.sheet = Resources.Load<Texture2D>("Geo/led"); gyeonggi.rects = Resources.Load<TextAsset>("Geo/led"); gyeonggi.half1 = true; gyeonggi.rate = 6; g.SetActive(true); gyeonggi.Reset_(0, 1, 25); }
        if (how == "켜기") { var o = left.Find(q => q && q.name == "지직"); if (o) Destroy(o); if (jijA) Destroy(jijA.gameObject); tvR.material.SetTexture("_BaseMap", gyeonggi.Tex); tvL.color = new Color(.62f, .92f, .62f); Garak("중계", Sfx.Ham("중계") is var gw && gw ? gw : Sfx.New("iy중계", 3.2f, (t, r) => { mid_ += ((float)r.NextDouble() * 2 - 1 - mid_) * .06f; return mid_ * .9f * (1 + .25f * Mathf.Sin(t * 1.9635f)) * Mathf.Clamp01(t * 30) * Mathf.Clamp01((3.2f - t) * 30); }), .10f); } else if (how == "공격") { if (gyeonggi.score[0] > 0) gyeonggi.clock = 40 * 60 + 40; gyeonggi.Attack(); } else if (how == "골") { gyeonggi.Shoot(1); StartCoroutine(After(.42f, () => Ullyeo(1))); }
    }
    float mid_; Ullim ull; void Ullyeo(float k) { if (!ull) ull = Ullim.Make(left, Camera.main ? Camera.main.transform : null); ull.Go(k); }      // 온 동이 와아 하고 집이 쿵쿵
    IEnumerator Ttaeryeo(Baeu b, Vector3 p) { if (!b || !b.act) yield break; b.Look(p); b.Pin(6); var x = bap.Find(q => q.b == b); if (x != null) { x.stop = true; if (x.sp) x.sp.gameObject.SetActive(false); bap.Remove(x); } var z = b.transform; var h = z.TransformPoint(.20f, .55f, .22f); b.act.Go(b.Anja(1), 3, .8f); for (int i = 0; i < 2; i++) { yield return Over_(.24f, u => Son1(b, 0, Vector3.Lerp(h, p + Vector3.up * .14f, Ease_(u)), Ease_(Mathf.Clamp01(u * 2 + i)))); yield return Over_(.06f, u => Son1(b, 0, p + Vector3.up * .14f * (1 - u), 1)); Sfx.Play(ear, "teok", .6f, .7f); Sfx.Play(ear, "kung", .25f, 1.6f); h = p + Vector3.up * .05f; } yield return Over_(.30f, u => Son1(b, 0, Vector3.Lerp(p, z.TransformPoint(.20f, .40f, .20f), Ease_(u)), 1 - Ease_(u))); Empty(b); b.act.Go(b.Anja(0), 2.4f, .9f); }

    // ── 걸레질 ── 젖은 발자국. 걸레를 밀면 옅어짐. 엄마 말이 도는 동안 계속
    class Bal_ { public Transform t; public Material m; public float a = 1; } readonly List<Bal_> bal = new List<Bal_>(); bool geolGo; Transform geolR; Vector3 geolP; float geolT, geolAll; Late geolL;
    void Geolle()
    {
        bal.Clear(); geolGo = false; geolT = geolAll = 0; float y = Here_ + .004f; var r = new System.Random(11); float R(float a, float b) => Mathf.Lerp(a, b, (float)r.NextDouble()); foreach (var (x0, z0, x1, z1, s) in new[] { (-1.40f, -2.76f, -.30f, -1.10f, 1f), (-1.22f, -2.66f, .10f, -1.62f, .84f), (-1.05f, -2.80f, .16f, -2.44f, .76f), (-1.46f, -2.40f, -1.06f, -1.16f, .92f), (.12f, -2.56f, -.86f, -1.22f, .80f), (-.42f, -2.74f, -1.36f, -1.74f, .72f) })
        {
            var a = new Vector3(x0, y, z0); var b = new Vector3(x1, y, z1); var d = (b - a).normalized; var side = Vector3.Cross(Vector3.up, d); int n = Mathf.RoundToInt((b - a).magnitude / .30f); for (int i = 0; i <= n; i++) { bool rt = i % 2 == 0; BalJa(Vector3.Lerp(a, b, i / (float)n) + side * (rt ? .062f : -.062f) + new Vector3(R(-.02f, .02f), 0, R(-.02f, .02f)), Yaw_(d) + (rt ? 8 : -8) + R(-7, 7), rt ? s : -s, R(.75f, 1)); }
        }
        var c = Cm(new Color32(126, 156, 178, 255), .12f); var c2 = Cm(new Color32(108, 136, 158, 255), .12f); float push = 0; var leaf = Leaf.Make("걸레", c, c2, 22, 16, (u, v) => { float a = (u - .5f) * 2, b = (v - .5f) * 2; float h = .010f + .008f * Mathf.Sin(a * 5 + b * 3) * Mathf.Cos(b * 6 - a * 2) + .010f * push * Mathf.Max(0, b); return new Vector3(a * .118f + .010f * Mathf.Sin(b * 5), Mathf.Max(.002f, h), b * .085f + .008f * Mathf.Sin(a * 6)); }); geolR = new GameObject("걸레").transform; left.Add(geolR.gameObject); Keep_(leaf.transform, geolR); geolP = new Vector3(-.66f, Here_ + .004f, -2.02f); var z = me.transform; me.frozen = true; me.act.Go(Baeu.Jase_("네발"), 3, .9f); var fw = new Vector3(-.35f, 0, -1).normalized; Vector3 was = geolP; float snd = 0; z.SetPositionAndRotation(geolP - fw * .40f, Quaternion.LookRotation(fw)); eye.Fix(new Vector3(.62f, 1.72f, -.92f), new Vector3(-.60f, .17f, -2.14f), 52);
        geolL = new GameObject("걸레질").AddComponent<Late>(); left.Add(geolL.gameObject); geolL.go = () =>
        {
            float dt = Time.deltaTime; geolT += dt; if (geolGo && !black)
            {
                Vector3 mv = default; if (bot) { Bal_ to = null; float bd = 99; foreach (var q in bal) { if (q.a < .12f) continue; float e = Ground(q.t.position - geolP).magnitude; if (e < bd) { bd = e; to = q; } } mv = to == null ? Vector3.zero : Vector3.ClampMagnitude(Ground(to.t.position + new Vector3(Mathf.Sin(geolT * 15), 0, Mathf.Cos(geolT * 15)) * .06f - geolP), 1.5f * dt); if (son) { var c_ = boy.cam.GetComponent<Camera>(); var s_ = (Vector2)(c_.WorldToScreenPoint(geolP + mv) - c_.WorldToScreenPoint(geolP)) * (1080f / Screen.height); Hand_(s_); } } if (!gil) mv = Ttara.On(boy.cam.GetComponent<Camera>(), geolP, Vector3.up, Pad.Stroke()); mv = Vector3.ClampMagnitude(mv, 3.2f * dt); geolP += mv; geolP.x = Mathf.Clamp(geolP.x, -1.62f, .55f); geolP.z = Mathf.Clamp(geolP.z, -2.84f, -.98f);
                float v = mv.magnitude; push = Mathf.Lerp(push, Mathf.Clamp01(v / dt / 1.2f), 1 - Mathf.Exp(-12 * dt)); if (v > .0005f) { bool wet = false; foreach (var q in bal) { if (q.a <= 0) continue; float e = Ground(q.t.position - geolP).magnitude; if (e < .15f) { q.a = Mathf.Max(0, q.a - v * 3.4f * Mathf.InverseLerp(.16f, .06f, e)); Bal1(q); wet = true; } } snd -= v; if (snd < 0) { snd = .16f; Sfx.Play(ear, "sabak", wet ? .20f : .11f, wet ? .8f : 1.1f); } }
            }
            var d = Vector3.Lerp(fw, Ground(geolP - (z.position)).normalized, .55f).normalized; z.position = Vector3.Lerp(z.position, new Vector3(geolP.x, z.position.y, geolP.z) - d * .42f, 1 - Mathf.Exp(-7 * dt)); z.rotation = Quaternion.Slerp(z.rotation, Quaternion.LookRotation(Ground(geolP - z.position).normalized), 1 - Mathf.Exp(-7 * dt)); geolR.SetPositionAndRotation(geolP, z.rotation); leaf.Draw(); me.act.reach = geolP + Vector3.up * .035f; me.act.reachW = 1; me.act.reach2 = z.TransformPoint(-.13f, .025f, .27f); me.act.reachW2 = 1; me.act.grip++; me.folk.say = Mathf.MoveTowards(me.folk.say, me.Saying ? 1 : 0, dt * 5);
        };
    }
    void BalJa(Vector3 p, float yaw, float s, float k) { var m = new Material(IyArt.One.tape); m.SetTexture("_BaseMap", Gr("발자국")); m.SetFloat("_Smoothness", .88f); var t = Pan_("발자국", m, p + Vector3.up * bal.Count * .00004f, Quaternion.Euler(90, yaw, 0), .082f * s, .192f * Mathf.Abs(s)); left.Add(t.gameObject); bal.Add(new Bal_ { t = t, m = m, a = k }); Bal1(bal[bal.Count - 1]); }
    static void Bal1(Bal_ b) => b.m.SetColor("_BaseColor", new Color(1, 1, 1, Mathf.SmoothStep(0, 1, b.a) * .85f));
    IEnumerator GeolleEnd() { float n = 0; foreach (var b in bal) n += b.a > .12f ? 1 : 0; for (float t = 0; t < 12; t += Time.deltaTime) { int k = 0; foreach (var b in bal) if (b.a > .12f) k++; if (k <= bal.Count * .08f) break; yield return null; } play_ += geolT; int rest = bal.FindAll(b => b.a > .12f).Count; Note($"걸레질 {geolT:0}초, 말 끝났을 때 {n}개, 남은 자국 {rest}/{bal.Count}"); ui.Keys(); geolGo = false; yield return Wait(.6f, false); }
}
