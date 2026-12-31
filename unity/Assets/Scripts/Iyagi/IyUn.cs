using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// 떼 놀이 끼우기, 돗자리 깔기
public partial class Iyagi
{
    // ── 떼 놀이 ── 장면을 새로 열어 애들이 원래 자리에 있는 채로 시작. 끝나면 대본이 장면을 또 엶
    IEnumerator Tte_(string s, System.Func<Duel, bool> which, System.Action<Duel> ready = null, System.Action<Duel> after = null)
    {
        float[] at = s switch { "Un" => new[] { 0f, -11.0f, 0 }, "Geori" => new[] { 0f, 4.6f, 180 }, _ => new[] { 0f, 2f, 180 } }; yield return Go(s, at[0], at[1], at[2]); foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (f != boy.body && f.name is "deok" or "hyun" or "eun" or "bora" or "dong" or "soon" && born.TryGetValue(f.transform, out var h)) { f.transform.SetPositionAndRotation(h.Item1, h.Item2); f.gameObject.SetActive(true); } Duel g = null; foreach (var q in FindObjectsByType<Duel>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (which(q)) g = q; if (!g) { Note("놀이 없음 " + file + ":" + pc); Set("이김", 0); yield break; }
        me.frozen = true; g.enabled = true; yield return null; yield return null; ready?.Invoke(g); yield return Play_(g, () => g.phase, () => g.winner); after?.Invoke(g); me.frozen = false; foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) if (f != boy.body && f.name is "deok" or "hyun" or "eun" or "bora" or "dong" or "soon") f.gameObject.SetActive(false);
    }
    IEnumerator Undong_(string n) => Tte_("Un", q => q is Undong && q.GetType().Name == n, g => { Undong.series = true; ((Undong)g).won = -1; if (g is Sonnim) { var m = Spawn("ajeo14", "엄마"); if (m) { m.enabled = false; Sonnim.mom = m.folk; left.Add(m.gameObject); } } }, g => { Undong.series = false; Sonnim.mom = null; var u = (Undong)g; Set("등수", u.place_); Set("이김", u.won > .5f ? 1 : 0); });

    // ── 해 ── 아침에는 낮게 누워 있다가 열한 시쯤이면 원래 자리에 옴
    Light sunL; Quaternion sunQ; Color sunC; float sunI; const float Late = 11;
    void Hae(float hour)
    {
        if (!sunL) { foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) sunL = l; if (!sunL) return; sunQ = sunL.transform.rotation; sunC = sunL.color; sunI = sunL.intensity; }
        float k = Mathf.InverseLerp(6, Late, hour); var e = sunQ.eulerAngles; float lift = Mathf.Lerp(UnLift, Mathf.DeltaAngle(0, e.x), k), yaw = e.y + Mathf.Lerp(UnTurn, 0, k); sunL.transform.rotation = Quaternion.Euler(lift, yaw, 0); sunL.color = Color.Lerp(new Color(1, .80f, .58f), sunC, Mathf.SmoothStep(0, 1, k * 1.6f)); sunL.intensity = sunI * Mathf.Lerp(.80f, 1, k);
    }
    const float UnTurn = -70, UnLift = 28;
    Vector3 SunAt(float hour) { var e = sunQ.eulerAngles; float k = Mathf.InverseLerp(6, Late, hour); return Quaternion.Euler(Mathf.Lerp(UnLift, Mathf.DeltaAngle(0, e.x), k), e.y + Mathf.Lerp(UnTurn, 0, k), 0) * Vector3.back; }
    // 그늘 재기. 해 쪽에서 바닥을 찍어 보면 해한테 보이는 데가 땡볕이고 나뭇잎에 가린 데가 그늘이라, 화면에 지는 그림자랑 똑같음
    const int HN = 21, HP = 384; const float HW = 12.5f; readonly bool[][] lits = new bool[HN][]; readonly Matrix4x4[] litM = new Matrix4x4[HN]; bool lit;
    void HaeJae()
    {
        lit = false; var src = Resources.Load<Material>("Baeu/code"); if (!sunL || !src) return; var hide = new List<Renderer>(); var tree = new Vector3(TreeX, Here_, TreeZ); foreach (var r in FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None)) if (r.enabled && (r.bounds.center - tree).magnitude < 16) { hide.Add(r); r.enabled = false; }
        var m = new Material(src); m.SetColor("_BaseColor", new Color(1, 0, 1)); var pan = Pan_("재는 바닥", m, tree + Vector3.up * .035f, Quaternion.Euler(90, 0, 0), 17, 17); var rt = new RenderTexture(HP, HP, 24, RenderTextureFormat.ARGB32); var px = new Texture2D(HP, HP, TextureFormat.RGBA32, false); var c = new GameObject("해 쪽 카메라").AddComponent<Camera>(); c.enabled = false; c.targetTexture = rt; c.aspect = 1; c.orthographic = true; c.orthographicSize = HW; c.nearClipPlane = .1f; c.farClipPlane = 90; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.blue; c.cullingMask = ~(1 << 5); c.allowMSAA = c.allowHDR = false; var d = c.GetUniversalAdditionalCameraData(); d.renderPostProcessing = d.renderShadows = false; d.antialiasing = AntialiasingMode.None;
        bool fog = RenderSettings.fog; RenderSettings.fog = false; for (int k = 0; k < HN; k++) { var to = SunAt(6 + k * .25f); c.transform.SetPositionAndRotation(tree + to * 45, Quaternion.LookRotation(-to, Vector3.up)); c.Render(); var was = RenderTexture.active; RenderTexture.active = rt; px.ReadPixels(new Rect(0, 0, HP, HP), 0, 0, false); RenderTexture.active = was; var q = px.GetPixels32(); var b = lits[k] = new bool[HP * HP]; for (int i = 0; i < b.Length; i++) b[i] = q[i].r > 170 && q[i].g < 80 && q[i].b > 170; litM[k] = c.projectionMatrix * c.worldToCameraMatrix; }
        RenderSettings.fog = fog; lit = true; foreach (var r in hide) if (r) r.enabled = true; Destroy(pan.gameObject); Destroy(c.gameObject); rt.Release(); Destroy(rt); Destroy(px); Destroy(m);
    }
    // 그 시간에 그늘인가. 0이면 땡볕, 1이면 다 그늘
    float Shade(Vector3 c, float yaw, float hour)
    {
        if (!lit) return 0; int k = Mathf.Clamp(Mathf.RoundToInt((hour - 6) / .25f), 0, HN - 1), n = 0, dark = 0; var q = Quaternion.Euler(0, yaw, 0); for (int i = -3; i <= 3; i++) for (int j = -3; j <= 3; j++) { var p = c + q * new Vector3(i * MatW * .15f, 0, j * MatH * .15f); p.y = Here_ + .035f; var v = litM[k].MultiplyPoint(p); int x = (int)((v.x * .5f + .5f) * HP), y = (int)((v.y * .5f + .5f) * HP); if (x < 0 || y < 0 || x >= HP || y >= HP) continue; n++; if (!lits[k][y * HP + x]) dark++; } return n == 0 ? 0 : dark / (float)n;
    }

    void Achim() { Hae(6); HaeJae(); foreach (var g in FindObjectsByType<Gwanjung>(FindObjectsSortMode.None)) g.gameObject.SetActive(false); foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) if (f != boy.body && !All.Exists(b => b && b.folk == f)) f.gameObject.SetActive(false); foreach (var a in FindObjectsByType<Ajeossi>(FindObjectsSortMode.None)) a.gameObject.SetActive(false); }

    // ── 돗자리 ── E로 네 장을 깖. 깐 자리는 저장해 뒀다가 팔 때 다시 놓음
    const float MatW = 1.9f, MatH = 1.35f; readonly List<Transform> mats = new List<Transform>();
    Transform Mat_(int i, Vector3 p, float yaw, float open = 1)
    {
        float by = Gil.Floor(p, p.y); if (by > -50) p.y = by;      // 내가 스탠드에 올라서 있을 때 깔면 돗자리가 공중에 떴음
        var t = new GameObject("돗자리").transform; left.Add(t.gameObject); t.SetPositionAndRotation(p + Vector3.up * (.012f + .002f * i), Quaternion.Euler(0, yaw, 0)); float k = open; int seed = i * 7; var l = Leaf.Make("자리", Pm("돗자리" + (i % 4 + 1), .35f), Pm("돗자리" + (i % 4 + 1), .35f), 14, 44, (u, v) => { float o = opens.TryGetValue(t, out var q) ? q : 1, len = MatH * o, y = v * MatH, roll = .055f; float wave = .006f * Mathf.PerlinNoise(u * 5 + seed, v * 6) ; if (y <= len) return new Vector3((u - .5f) * MatW, wave, MatH * .5f - y); float a = (y - len) / roll; float r = roll * Mathf.Lerp(1, .45f, Mathf.Clamp01(a / 14)); return new Vector3((u - .5f) * MatW, roll - Mathf.Cos(a) * r, MatH * .5f - len - Mathf.Sin(a) * r); });
        l.transform.SetParent(t, false); opens[t] = k; l.Draw(); mats.Add(t); return t;
    }
    readonly Dictionary<Transform, float> opens = new Dictionary<Transform, float>();
    static bool Ttang(Vector3 p) => p.x < 29.0f && p.z < 15.7f;      // 담 안쪽만
    // 접어서 쌓아 둔 돗자리 넷. 한 장 깔 때마다 하나씩 없어짐
    readonly List<Transform> deomi = new List<Transform>(); void Deomi(float x, float z) { deomi.Clear(); for (int i = 3; i >= 0; i--) { int k = 3 - i; var b = Box("접은 돗자리", new Vector3(x + Random.Range(-.03f, .03f), Here_ + .022f + k * .043f, z + Random.Range(-.03f, .03f)), new Vector3(.50f, .036f, .37f), Pm("돗자리" + (i + 1), .35f), null, 20 + Random.Range(-14f, 14f)); for (int j = 0; j < 2; j++) { var e = Box("겹", new Vector3(0, -.26f + j * .52f, .012f), new Vector3(1.012f, .10f, 1.0f), Cm(new Color32(214, 220, 226, 255), .4f), b); e.localRotation = Quaternion.identity; } deomi.Add(b); } }
    IEnumerator Dotjari()
    {
        mats.Clear(); opens.Clear(); var tree = new Vector3(TreeX, Here_, TreeZ); var deok = Find("덕배"); var hyun = Find("현우"); Free(); boy.things = Eopseum; eye.Toward(tree); ui.Task("돗자리 네 장 깔기"); if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; } float t = 0; int said_ = 0; var spots = new List<Vector3>(); if (deok) deok.Follow(me, 0);
        // 시험 손: 솜씨가 좋으면 나중에 그늘 질 데, 아니면 지금 그늘인 데
        if (bot) { var c = new List<(float s, Vector3 p)>(); for (int i = -6; i <= 6; i++) for (int j = -5; j <= 5; j++) { var p = tree + new Vector3(i * .8f, 0, j * .8f); if (!Ttang(p) || !Gil.Open(p)) continue; c.Add((Shade(p, 0, skill > .5f ? Late : 6) + Random.value * .02f, p)); } c.Sort((a, b) => b.s.CompareTo(a.s)); foreach (var q in c) { if (spots.Count >= 4) break; if (!spots.Exists(o => Mathf.Abs(o.x - q.p.x) < MatW + .1f && Mathf.Abs(o.z - q.p.z) < MatH + .1f)) spots.Add(q.p); } }
        var gm = new Material(IyArt.One.tape); gm.SetFloat("_Smoothness", .1f); var ghost = Pan_("깔 자리", gm, tree, Quaternion.Euler(90, 0, 0), MatW, MatH); left.Add(ghost.gameObject);
        if (hyun) { hyun.Follow(null, 0); StartCoroutine(Yeogi(hyun, tree)); }
        while (mats.Count < 4)
        {
            float dt = Time.deltaTime; t += dt; var z = me.transform; float yaw = Mathf.Round(z.eulerAngles.y / 15) * 15; var p = z.position + Quaternion.Euler(0, yaw, 0) * Vector3.forward * 1.15f; p.y = Here_; bool ok = Ttang(p) && (p - tree).magnitude < 11; foreach (var m in mats) if (Over2(p, yaw, m)) ok = false; if (ok) for (int i = 0; i < 9 && ok; i++) if (!Gil.Open(p + Quaternion.Euler(0, yaw, 0) * new Vector3((i % 3 - 1) * MatW * .42f, 0, (i / 3 - 1) * MatH * .42f))) ok = false;
            ghost.SetPositionAndRotation(p + Vector3.up * .03f, Quaternion.Euler(90, yaw + 180, 0)); gm.SetTexture("_BaseMap", Gr("돗자리" + (mats.Count + 1))); gm.SetColor("_BaseColor", ok ? new Color(1, 1, 1, .55f) : new Color(1, .35f, .30f, .28f)); if (ok) boy.talk.Mark(p + Vector3.up * .25f, "E", $"돗자리 깔기 {mats.Count + 1}/4"); bool hit = Pad.Use;
            if (son && spots.Count > mats.Count) { var g = spots[mats.Count]; Aim(g); if ((z.position - g).magnitude < .35f && !ok) spots[mats.Count] = tree + new Vector3(Random.Range(-4f, 4f), 0, Random.Range(-4f, 4f)); if (t > 90) { Note("못 깖 돗자리 자판"); hit = true; ok = true; } }
            if (gil && spots.Count > mats.Count) { var g = spots[mats.Count]; if (!me.Going) { if ((z.position - g - Vector3.back * 1.15f).magnitude < .35f) { me.Turn(0); if (Mathf.Abs(Mathf.DeltaAngle(z.eulerAngles.y, 0)) < 6) { hit = ok; if (!ok) spots[mats.Count] = tree + new Vector3(Random.Range(-4f, 4f), 0, Random.Range(-4f, 4f)); } } else me.Go(g + Vector3.back * 1.15f, 0, true); } if (t > 45) { Note("못 깖 돗자리"); hit = true; ok = true; } }
            if (hit && ok)
            {
                bool f0 = free; boy.walk.busy = true; me.Halt(); var a = me.act; int n = mats.Count; if (deomi.Count > 0) { if (deomi[deomi.Count - 1]) Destroy(deomi[deomi.Count - 1].gameObject); deomi.RemoveAt(deomi.Count - 1); } var m = Mat_(n, p, yaw + 180, .02f); var leaf = m.GetComponentInChildren<Leaf>(); a.Go(Acting.Squat); yield return new WaitForSeconds(.18f); Sfx.Play(ear, "flap", .5f, .7f); Sfx.Play(ear, "rustle", .45f, .9f); yield return Over_(.42f, u => { opens[m] = Mathf.Lerp(.02f, 1.02f, 1 - (1 - u) * (1 - u)); leaf.Draw(); a.reach = m.TransformPoint(new Vector3(.18f, .08f, MatH * .5f - MatH * opens[m] * .35f)); a.reach2 = m.TransformPoint(new Vector3(-.18f, .08f, MatH * .5f - MatH * opens[m] * .35f)); a.reachW = a.reachW2 = Mathf.Min(1, u * 4) * (1 - u * u); a.grip++; });
                opens[m] = 1; leaf.Draw(); Sfx.Play(ear, "teok", .3f, 1.2f); a.reachW = a.reachW2 = 0; a.Off(); Set($"자리{n}x", p.x); Set($"자리{n}z", p.z); Set($"자리{n}y", yaw + 180); boy.walk.busy = gil; bool now = Shade(p, yaw, 6) > .5f;
                if (deok && !now && said_ < 2) { said_++; Banter("돗자리 덕배 땡볕", deok); } else if (deok && now && Random.value < .5f) Banter("돗자리 덕배", deok);
            }
            yield return null;
        }
        Destroy(ghost.gameObject); walkT += t; yield return new WaitForSeconds(1.2f); ui.Task(""); Lock(); if (deok) deok.Follow(null, 0); if (hyun) hyun.Look((Baeu)null); yield return Fade(true, .5f);
    }
    // 구경하는 애는 해 반대쪽에 서 있음
    IEnumerator Yeogi(Baeu h, Vector3 tree)
    {
        Vector3 best = tree; float top = -1; for (int i = -6; i <= 6; i++) for (int j = -6; j <= 6; j++) { var p = tree + new Vector3(i * .6f, 0, j * .6f); if (!Ttang(p) || !Gil.Open(p)) continue; float s = Shade(p, 0, Late) - Shade(p, 0, 6) * .5f - (p - tree).magnitude * .02f; if (s > top) { top = s; best = p; } } h.Go(best, 200); while (h && h.Going) yield return null; yield return new WaitForSeconds(.6f); if (h) { h.Look(me); Banter("돗자리 현우", h); } yield return new WaitForSeconds(6); if (h && mats.Count < 4) Banter("돗자리 현우", h);
    }
    static bool Over2(Vector3 p, float yaw, Transform m) { var q = m.InverseTransformPoint(p); float a = Mathf.Abs(Mathf.DeltaAngle(yaw, m.eulerAngles.y)) % 180; bool side = a > 45 && a < 135; float w = side ? MatH : MatW, h = side ? MatW : MatH; return Mathf.Abs(q.x) < (MatW + w) * .5f - .05f && Mathf.Abs(q.z) < (MatH + h) * .5f - .05f; }

    // 사람들 앉히고 해를 빨리 돌림. 그늘이 비켜난 자리는 물어 줌
    class Sonni { public FolkAnim f; public Baeu b; public int mat; public bool shade, granny; }
    IEnumerator Jangsa()
    {
        mats.Clear(); opens.Clear(); var def = new[] { new Vector2(-3.1f, -.4f), new Vector2(-1.3f, 1.7f), new Vector2(-.6f, -2.3f), new Vector2(-3.2f, -2.5f) }; for (int i = 0; i < 4; i++) { if (!var.ContainsKey($"자리{i}x")) { Set($"자리{i}x", TreeX + def[i].x); Set($"자리{i}z", TreeZ + def[i].y); Set($"자리{i}y", 0); } Mat_(i, new Vector3(N($"자리{i}x"), Here_, N($"자리{i}z")), N($"자리{i}y")); }
        Hae(8.6f); HaeJae(); var (cp, cl) = Jari_(); eye.Fix(cp, cl, 42); black = false; yield return Fade(false, .4f); var cr = ui.Chip("8:40", 40, IyUi.Ink, out var clock); cr.anchorMin = cr.anchorMax = new Vector2(.5f, 1); cr.anchoredPosition = new Vector2(0, -62); ui.dodge = cr;
        // 손님. 한 자리에 하나씩
        var who = new List<Sonni>(); string[] md = { "ajeo8", "lady", "ajeo10", "ajeo9" }; for (int i = 0; i < 4; i++) { var b = Spawn(md[i], "손님" + i); if (!b) continue; var m = mats[i]; b.big = true; if (b.act) b.act.tall = 1.45f; b.knee = i == 2; var d = cp - m.position; b.Put(m.position, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + (i % 2 == 0 ? 24 : -24)); Enlist(b); b.gameObject.SetActive(false); who.Add(new Sonni { b = b, f = b.folk, mat = i, granny = md[i] == "lady" }); }
        int won = 0; foreach (var s in who) { yield return new WaitForSeconds(.42f); s.b.gameObject.SetActive(true); s.b.Body(s.granny || s.mat == 0 || !s.b.act ? "뻗고" : "밥"); if (s.b.body == "뻗고") s.b.folk.sit = 1; Sfx.Play(ear, "coin", .6f, Random.Range(.95f, 1.1f)); won += 500; Plus_(s.b.transform.position + Vector3.up * 1.05f, "+500"); }
        yield return new WaitForSeconds(.6f); float h = 8.66f; var back_ = new HashSet<Sonni>(); int egg = 0; float tick = 0, gap = 0, t = 0; var end = mats.ConvertAll(m => Shade(m.position, m.eulerAngles.y, Late)); bool Left() { foreach (var s in who) if (!back_.Contains(s) && end[s.mat] <= .45f) return true; return false; }
        for (; t < 7.5f || Left() && t < 20; t += Time.deltaTime)
        {
            h = Mathf.Lerp(8.66f, Late, Ease_(t / 7.5f)); Hae(h); clock.text = $"{(int)h}:{(int)(h % 1 * 60):00}"; gap -= Time.deltaTime; if ((tick -= Time.deltaTime) > 0 || gap > 0) { yield return null; continue; } tick = .2f;
            // 땡볕이 되면 한 사람씩 따짐
            foreach (var s in who)
            {
                if (back_.Contains(s) || h < 9.4f) continue; var m = mats[s.mat]; if (Shade(m.position, m.eulerAngles.y, h) > .45f || end[s.mat] > .45f) continue; back_.Add(s); gap = 1.7f; if (s.granny) { egg = 1; gap = 2.4f; Banter("돗자리 할머니", s.b); break; }
                won -= 500; s.b.Rise(); s.b.Face(5); s.b.Do("허리손", 6); Banter("돗자리 땡볕", s.b); Sfx.Play(ear, "coin", .4f, .7f); Plus_(s.b.transform.position + Vector3.up * .9f, "-500"); break;
            }
            yield return null;
        }
        yield return new WaitForSeconds(back_.Count > 0 ? 1.7f : .8f); Destroy(cr.gameObject); int good = 4 - back_.Count + egg; Set("그늘수", good); Set("자리돈", won); play_ += 14; ui.Hush(); foreach (var s in who) if (s.b) Off(s.b); Lock();
    }
    // 네 자리가 다 보이면서 제일 가까운 데. 나무는 뒤쪽에 두고 담 밖으로 안 나감
    (Vector3 p, Vector3 l) Jari_()
    {
        var c = Vector3.zero; foreach (var m in mats) c += m.position / mats.Count; var to = c + Vector3.up * .45f; var tree = new Vector3(TreeX, Here_, TreeZ); var need = new List<Vector3>(); foreach (var m in mats) { for (int i = 0; i < 4; i++) need.Add(m.TransformPoint(new Vector3((i % 2 - .5f) * MatW, 0, (i / 2 - .5f) * MatH))); need.Add(m.position + Vector3.up * 1.62f); }
        float ty = Mathf.Tan(19.5f * Mathf.Deg2Rad), tx = Mathf.Tan(21 * Mathf.Deg2Rad) * 1.70f, best = -99; var at = c + new Vector3(-6.2f, 5.6f, -6.4f);
        for (int i = 0; i < 24; i++) for (int e = 0; e < 4; e++)
        {
            float a = i * 15 * Mathf.Deg2Rad, el = (22 + e * 8) * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Sin(a) * Mathf.Cos(el), Mathf.Sin(el), Mathf.Cos(a) * Mathf.Cos(el)); float d = 4; for (; d < 12; d += .4f) { var q0 = to + dir * d; var r = Quaternion.Inverse(Quaternion.LookRotation(-dir)); bool fit = true; foreach (var n in need) { var v = r * (n - q0); if (v.z < .5f || Mathf.Abs(v.x) > v.z * tx || Mathf.Abs(v.y) > v.z * ty) { fit = false; break; } } if (fit) break; }
            var q = to + dir * d; if (d >= 12 || q.x > 29.2f || q.z > 15.8f || Nunal.Full(q)) continue; float s = -d * .11f - e * .10f + .5f * Vector3.Dot(new Vector3(-dir.x, 0, -dir.z).normalized, (tree - c).normalized); foreach (var m in mats) { var h = m.position + Vector3.up * .8f - q; bool ok = true; for (float t = .3f; t < h.magnitude - .5f && ok; t += .15f) ok = !Nunal.Full(q + h.normalized * t); if (ok) s += 1; } if (s > best) { best = s; at = q; }
        }
        return (at, to);
    }
    void Plus_(Vector3 at, string s) => StartCoroutine(Plus__(at, s));
    IEnumerator Plus__(Vector3 at, string s) { var r = ui.Chip(s, 34, s[0] == '-' ? IyUi.Red : IyUi.Ink, out _); r.anchorMin = r.anchorMax = Vector2.zero; var g = r.gameObject.AddComponent<CanvasGroup>(); var cam = boy.cam.GetComponent<Camera>(); var cs = ui.root.rect.size; for (float t = 0; t < 1.3f && r; t += Time.deltaTime) { var v = cam.WorldToViewportPoint(at + Vector3.up * (.22f * t)); r.anchoredPosition = new Vector2(v.x * cs.x, v.y * cs.y); g.alpha = Mathf.Clamp01((1.3f - t) * 4); float k = Mathf.Min(1, t * 9); r.localScale = Vector3.one * Mathf.LerpUnclamped(.6f, 1, 1 + (k - 1) * (k - 1) * (2.7f * (k - 1) + 1.7f)); yield return null; } if (r) Destroy(r.gameObject); }
    const float TreeX = 27.2f, TreeZ = 10.0f;

    // ── 상으로 받은 공책 ── 애들 가운데 쌓아 둠
    void Gongchaek(Vector3 at) { var g = new GameObject("공책 더미").transform; left.Add(g.gameObject); g.position = at; for (int i = 0; i < 8; i++) { var b = Box("공책", new Vector3(Random.Range(-.012f, .012f), .004f + i * .0072f, Random.Range(-.012f, .012f)), new Vector3(.182f, .0066f, .257f), Cm(new Color32(246, 244, 236, 255), .2f), g, Random.Range(-9f, 9f)); Pan_("겉장", Pm("상공책", .3f), new Vector3(0, .52f, 0), Quaternion.Euler(90, 0, 0), 1, 1, b); } }
}
