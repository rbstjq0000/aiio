using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 야광별. 불 끄고 이불에 누우면 천장 별이 빛남. 손가락으로 별을 이어 별자리를 짓고 이름을 붙임. 빛은 점점 흐려지고 손전등을 비추면 다시 밝아짐
public class Byeol : Ch
{
    // 천장에 붙어 있는 자리(블렌더 x, y), 크기, 돌아간 각도. jip.py의 jipA가 붙인 그대로
    static readonly float[] Sky = { 2.629f, -1.785f, .033f, 2.933f, -1.785f, .028f, 2.954f, -.026f, .041f, 2.823f, -2.043f, .048f, 3.076f, -1.175f, .032f, 3.105f, -1.493f, .038f, 4.889f, .248f, .032f, 4.684f, -.277f, .028f, 4.352f, -1.557f, .040f, 2.699f, -1.159f, .031f, 4.152f, .241f, .049f, 4.984f, .112f, .031f, 3.063f, .479f, .039f, 2.830f, -.982f, .047f, 4.980f, -1.549f, .035f, 3.667f, .109f, .038f, 2.837f, .652f, .025f, 3.405f, -.102f, .046f, 3.796f, .108f, .030f, 4.071f, -.319f, .023f, 2.931f, -.070f, .041f, 4.442f, -1.387f, .043f, 3.437f, -2.069f, .033f, 3.52f, -1.02f, .044f, 3.30f, -.62f, .036f, 4.02f, -1.72f, .040f, 3.86f, -1.98f, .030f };
    class Star { public int kind = -1; public Vector3 at; public float size, lit, tw; public Transform t, halo; public Material m, h; } readonly List<Star> all = new List<Star>(); class Sign { public List<int> s = new List<int>(); public string name; public LineRenderer line; public float show; } readonly List<Sign> signs = new List<Sign>();
    Transform room, torch, sw, curtain, fallen; Light lamp; Transform ring; const float Top = 2.366f; static bool loaded; static string saved = "";
    // 달이랑 행성. 그때 팔던 플라스틱 세트에 든 것: 초승달, 혜성, 은하, 유성은 민짜 연두, 행성 아홉은 색을 입힌 것(명왕성까지). 그림판 번호, 자리, 지름, 기울기. 그림은 labels15.py
    static readonly float[] Big = { 0, 3.33f, -1.76f, .190f, 8, 1, 4.68f, -1.80f, .170f, 0, 2, 3.40f, .34f, .160f, 15, 3, 4.42f, -.62f, .130f, -10, 4, 3.74f, -1.58f, .058f, 0, 5, 4.28f, -2.02f, .084f, 0, 6, 3.62f, -1.30f, .090f, -12, 7, 3.30f, -.88f, .072f, 9, 8, 4.00f, -1.26f, .205f, 5, 9, 2.68f, -1.46f, .280f, 0, 10, 4.74f, -1.14f, .124f, 0, 11, 2.68f, -.50f, .118f, 0, 12, 4.94f, -1.96f, .046f, 0 };
    const string Order = "수금지화목토천해명"; const int First = 4; static readonly string[] Nm = { "달", "혜성", "은하수", "별똥별", "수성", "금성", "지구", "화성", "목성", "토성", "천왕성", "해왕성", "명왕성" };
    static readonly Color Green = new Color(.62f, 1, .42f);

    void Start()
    {
        room = new GameObject("천장 별").transform; for (int i = 0; i < Sky.Length; i += 3) { var s = new Star { at = V(Sky[i], Sky[i + 1], Top), size = Sky[i + 2], lit = R(.8f, 1), tw = R(0, 9) }; s.t = Chu("gstar", room, s.size / .017f); s.t.position = s.at; s.t.rotation = Quaternion.Euler(90, i * 37, 0); s.m = new Material(Stuff.One.star); s.t.GetComponent<Renderer>().sharedMaterial = s.m; s.t.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; s.halo = Quad(room, s.at + Vector3.down * .004f, s.size * 6, out s.h); all.Add(s); }
        // 행성은 낮에도 붙어 있는 게 보임. 불을 끄면 그 위에 빛나는 그림이 켜짐
        var day = new Material(Stuff.One.filmMat); day.SetColor("_BaseColor", Color.white); day.SetTexture("_BaseMap", Stuff.One.yagwang); day.SetFloat("_Smoothness", .45f); for (int i = 0; i < Big.Length; i += 5)
        {
            int k = (int)Big[i]; var s = new Star { kind = k, at = V(Big[i + 1], Big[i + 2], Top), size = Big[i + 3] * .5f, lit = R(.8f, 1), tw = R(0, 9) }; var up = Quaternion.LookRotation(Vector3.up, Vector3.back) * Quaternion.Euler(0, 0, Big[i + 4]); var r = new Rect(k % 8 / 8f, .75f - k / 8 * .25f, .125f, .25f); var o = Quad(null, V(Big[i + 1], Big[i + 2], 2.3745f), Big[i + 3], out _); o.name = "야광 행성 " + k; o.rotation = up; o.GetComponent<Renderer>().sharedMaterial = day; Meok.Uv(o, new Rect(r.x, r.y - .5f, r.width, r.height));
            s.t = Quad(room, s.at, Big[i + 3], out s.m); s.t.rotation = up; s.m.SetTexture("_BaseMap", Stuff.One.yagwang); s.m.renderQueue = 3010; Meok.Uv(s.t, r); s.halo = Quad(room, s.at + Vector3.down * .004f, Big[i + 3] * 2.1f, out s.h); all.Add(s);
        }
        room.gameObject.SetActive(false); ring = Quad(null, Vector3.zero, .16f, out var rm); rm.SetColor("_BaseColor", new Color(2.6f, 2.5f, 2.1f, .13f)); ring.gameObject.SetActive(false); sw = Chu("swit"); sw.position = transform.position; sw.rotation = transform.rotation;
        // 창에 치는 커튼. 걷혀 있는 것 사이를 덮음
        curtain = new GameObject("커튼").transform; var g = new Mesh(); const int nx = 72, ny = 6; var v = new Vector3[(nx + 1) * (ny + 1)]; var tr = new List<int>(); for (int y = 0; y <= ny; y++) for (int x = 0; x <= nx; x++) { float a = x / (float)nx, c = y / (float)ny; v[y * (nx + 1) + x] = V(3.42f + .86f * a, -2.285f + .022f * Mathf.Sin(a * 46) * (.6f + .4f * c), 2.07f - 1.33f * c); if (x < nx && y < ny) { int q = y * (nx + 1) + x; foreach (int k in new[] { q, q + 1, q + nx + 1, q + 1, q + nx + 2, q + nx + 1, q, q + nx + 1, q + 1, q + 1, q + nx + 1, q + nx + 2 }) tr.Add(k); } }
        g.vertices = v; g.triangles = tr.ToArray(); g.normals = System.Array.ConvertAll(v, _ => Vector3.back); g.RecalculateBounds(); curtain.gameObject.AddComponent<MeshFilter>().sharedMesh = g; cloth = new Material(Stuff.One.star); curtain.gameObject.AddComponent<MeshRenderer>().sharedMaterial = cloth; curtain.gameObject.SetActive(false);
        torch = Chu("torch"); torch.gameObject.SetActive(false); lamp = new GameObject("손전등 빛").AddComponent<Light>(); lamp.type = LightType.Spot; lamp.spotAngle = 26; lamp.innerSpotAngle = 12; lamp.range = 5; lamp.color = new Color(1, .93f, .78f); lamp.intensity = 0; lamp.shadows = LightShadows.None; lamp.enabled = false;
        if (!loaded) { loaded = true; if (!Purse.memo) saved = PlayerPrefs.GetString("별자리", ""); } foreach (var w in saved.Split(';')) { var q = w.Split(':'); if (q.Length != 2) continue; var c = new Sign { name = q[0] }; foreach (var n in q[1].Split(',')) if (int.TryParse(n, out int k) && k < all.Count) c.s.Add(k); if (c.s.Count > 1) signs.Add(c); }
        Glow(0);
    }
    Material cloth; static Transform Quad(Transform up, Vector3 p, float size, out Material m) { var q = new GameObject("빛무리").transform; q.SetParent(up, false); q.position = p; q.rotation = Quaternion.LookRotation(Vector3.up, Vector3.forward); q.localScale = Vector3.one * size; q.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; var r = q.gameObject.AddComponent<MeshRenderer>(); m = new Material(Stuff.One.puffMat); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return q; }
    void Save() { var o = new List<string>(); foreach (var q in signs) o.Add(q.name + ":" + string.Join(",", q.s)); saved = string.Join(";", o); if (!Purse.memo) { PlayerPrefs.SetString("별자리", saved); PlayerPrefs.Save(); } }
    // 별 밝기. 켠 직후엔 환하고 갈수록 흐려짐
    void Glow(float dark) { foreach (var s in all) { float k = dark * (.22f + .78f * s.lit) * (.93f + .07f * Mathf.Sin(Time.time * 2.1f + s.tw)); if (s.kind < 0) s.m.SetColor("_BaseColor", Green * (5.2f * k) + new Color(.02f, .03f, .02f)); else { var c = s.kind < First ? Green * (3.4f * k) : new Color(1, 1, 1) * (2.1f * k); c.a = Mathf.Clamp01(dark * 3); s.m.SetColor("_BaseColor", c); } s.h.SetColor("_BaseColor", new Color(Green.r * 2.6f, Green.g * 2.6f, Green.b * 2.6f, (s.kind < 0 ? .20f : .10f) * k)); } if (forehead != null) forehead.SetColor("_BaseColor", Color.Lerp(new Color(.78f, .86f, .66f), Green * 4.6f, dark)); }
    static Material forehead;

    static readonly Acting.Pose Flat_ = new Acting.Pose().Hip(0, 0, -.02f, 0).Back(-2, 0, 0, -2, 0, 0).Head(4).Hand(.24f, .46f, .05f, -.20f, .56f, .12f).Elbow(1.2f, 1.2f, .1f, .1f).Foot(.03f, 0, .0f, -.04f, .0f, .05f).Tip(30, 34, 14, -14);
    static readonly Vector3 Bed = V(2.90f, -1.40f, .06f); Vector3 Foot => Bed + V(0, -.72f, .105f); Quaternion Lie => Quaternion.LookRotation(Vector3.up, V(0, 1, 0)); Vector3 Sho => T.TransformPoint(.112f, .872f, .02f);
    // 머리맡 바닥에서 올려다봄. 처음엔 누운 아이가 같이 보이고, 조금 있으면 눈길이 천장으로 올라감(rise). 가리키는 데가 화면 밖이면 고개를 더 듦
    float rise, zoom, stare; int seen;
    void Eye(Vector3 pen, float k) { float r = Ease(rise); var p = Vector3.Lerp(V(3.36f, .22f, .40f), V(3.34f, -.42f, .30f), r); var f0 = Vector3.Lerp(V(-.24f, -.90f, .37f).normalized, V(.05f, -.60f, .80f).normalized, r).normalized; var f1 = (pen - p).normalized; float a = Vector3.Angle(f0, f1), lim = 31 - 5 * r - 17 * Ease(zoom); var f = a > lim ? Vector3.Slerp(f0, f1, (a - lim) / a) : f0; f = Vector3.Slerp(f0, f, 1); var q = Quaternion.LookRotation(f, V(0, -.02f, 1)); t.cam.shot = new Pose(p, k >= 1 ? q : Quaternion.Slerp(t.cam.shot.rotation, q, k)); t.cam.shotFov = 76 - 10 * r - 26 * Ease(zoom); t.cam.shooting = true; t.talk.low = true; }

    protected override IEnumerator Do()
    {
        // 스위치 끄고, 덮개 한 번 치고, 누움
        yield return Hand(transform.position + transform.forward * .012f, .24f); Snd("tagak", .8f, .9f); Bam.Set(.35f); yield return W(.15f); yield return Drop(.2f); yield return Over(.28f, u => Kkam.A = u); Snd("hwik", .5f, .7f); Snd("flap", .5f, 1.3f); var from = T.position; var r0 = T.rotation; b.still = true; t.Unlook(); T.SetPositionAndRotation(Foot, Lie); me.Snap(Flat_); curtain.gameObject.SetActive(true); room.gameObject.SetActive(true); foreach (var s in all) s.lit = Mathf.Max(s.lit, .9f); Bam.Set(1, 1.3f, -2.25f); cloth.SetColor("_BaseColor", new Color(.10f, .19f, .34f)); rise = zoom = stare = 0; Eye(V(3.2f, -1.6f, Top), 1); t.cam.Cut(); Draw(); foreach (var c in signs) c.show = 2.5f; yield return W(.45f);
        yield return Over(1.1f, u => { Kkam.A = 1 - Ease(u); Glow(Ease(u)); }); if (signs.Count == 0) Say("우와, 별 다 켜졌다.", "우주다, 우주."); else Say($"{signs[^1].name}, 잘 있네."); yield return Gaze();
        t.talk.Hint(); ring.gameObject.SetActive(false); torch.gameObject.SetActive(false); lamp.enabled = false; Bam.Torch(Vector3.zero, Vector3.up, 0); foreach (var q in signs) if (q.line) q.line.enabled = false; yield return Over(.3f, u => Kkam.A = u); me.reachW = me.reachW2 = 0; T.SetPositionAndRotation(from, r0); b.still = false; me.Snap(Acting.Stand); Bam.Set(0); curtain.gameObject.SetActive(false); room.gameObject.SetActive(false); Unshot(); t.cam.Jump(); Glow(0); Snd("tagak", .7f, 1.1f); yield return W(.1f); yield return Over(.35f, u => Kkam.A = 1 - u); Kkam.A = 0; me.Off(); if (forehead != null && !shown) { shown = true; Say("이마에 붙은 거 엄마 보여 줘야지."); }
    }
    static bool shown;

    void Draw() { foreach (var q in signs) Line(q, 1); }
    void Line(Sign q, float k)
    {
        if (!q.line) { var g = new GameObject("별자리 " + q.name); g.transform.SetParent(room, false); q.line = g.AddComponent<LineRenderer>(); q.line.sharedMaterial = new Material(Stuff.One.puffMat); q.line.sharedMaterial.SetTexture("_BaseMap", null); q.line.sharedMaterial.renderQueue = 3005; q.line.widthMultiplier = .0060f; q.line.numCapVertices = 3; q.line.numCornerVertices = 3; q.line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        q.line.positionCount = q.s.Count; for (int i = 0; i < q.s.Count; i++) q.line.SetPosition(i, all[q.s[i]].at + Vector3.up * .003f); q.line.sharedMaterial.SetColor("_BaseColor", new Color(2.6f, 3.2f, 3.6f, k)); q.line.enabled = k > .01f;
    }
    // 별 몇 개를 어떻게 이었나로 이름이 갈림
    string Name(List<int> s)
    {
        bool loop = s.Count > 3 && s[0] == s[^1]; int n = new HashSet<int>(s).Count, ball = s.FindAll(i => all[i].kind >= First).Count; bool moon = s.Exists(i => all[i].kind == 0); var c = n == 2 && ball == 2 ? new[] { "자전거자리", "안경자리", "아령자리" } : moon && n < 6 ? new[] { "송편자리", "달팽이자리", "눈썹자리" } : n == 2 ? new[] { "젓가락자리", "작대기자리", "빼빼로자리".Replace("빼빼로", "볼펜") } : n == 3 ? loop ? new[] { "삼각김밥자리", "옷걸이자리", "세모자리" } : new[] { "부메랑자리", "코자리", "기역자리" } : n == 4 ? loop ? new[] { "딱지자리", "방석자리", "네모자리" } : new[] { "숟가락자리", "국자자리", "번개자리" } : n == 7 && !loop ? new[] { "북두칠성자리" } : loop ? new[] { "감자자리", "똥자리", "덕배 얼굴자리", "호빵자리" } : new[] { "뱀자리", "라면자리", "지렁이자리", "콧물자리" };
        for (int i = 0; i < 12; i++) { var q = c[Random.Range(0, c.Length)]; if (!signs.Exists(z => z.name == q)) return q; } return c[0];
    }

    // 수성부터 차례로 이으면 외우면서 이음. 틀리면 막힘
    int Nine(List<int> s) { if (s.Count > 9) return 0; for (int i = 0; i < s.Count; i++) if (all[s[i]].kind != First + i) return 0; return s.Count; }
    void Call(List<int> s) { int n = Nine(s); if (n > 0) { Say(Order[n - 1] + "."); return; } if (s.Count > 2 && Nine(s.GetRange(0, s.Count - 1)) == s.Count - 1 && all[s[^1]].kind >= First) Say("어, 다음이 이거 아닌데.", "아, 까먹었다."); }

    IEnumerator Gaze()
    {
        var p = V(3.35f, -1.1f, Top); var now = new Sign(); LineRenderer rubber = null; int hot = -1; float s = 0, drop = forehead != null ? 999 : R(13, 22), quiet = R(9, 14), power = 0; bool dim = false; if (Robot) drop = 2.5f; Hints(0); ring.gameObject.SetActive(true); me.reach = me.Palm; float bot = 0; int bi = 0; var plan = new int[9]; for (int i = 0; i < 9; i++) plan[i] = Sky.Length / 3 + First + i; float since = 0;
        void Hints(int k) { if (k == 0) t.talk.Hint("마우스", "가리키기", "왼쪽 단추", "별 잇기", "오른쪽 단추", "손전등", "E", "일어나기"); else t.talk.Hint("왼쪽 단추", "다음 별", "Space", "다 이었다", "Q", "지우기"); }
        while (true)
        {
            yield return null; float d = Mathf.Min(dt, .05f); s += dt; var m = Pad.Stroke() * 4.6f + Pad.Move * dt * 1.5f; var cr = t.cam.shot.rotation; var rx = cr * Vector3.right; rx.y = 0; var uy = cr * Vector3.up; uy.y = 0; p += rx.normalized * m.x + uy.normalized * m.y; bool on = Pad.Dash && !Input_Shift;
            if (Robot) { bot += dt; if (bi == plan.Length && now.s.Count == 0) since += dt; if (bi < plan.Length && s > 1.2f) { p = Vector3.MoveTowards(p, all[plan[bi]].at, dt * 2.4f); } else if (since > 5) { on = since < 8; p = Vector3.MoveTowards(p, V(3.1f + 1.4f * Mathf.PingPong(s * .4f, 1), -1.4f, Top), dt * 1.5f); } else if (since > .3f) p = Vector3.MoveTowards(p, all[plan[since < 2.6f ? 4 : 5]].at, dt * 2); } p.x = Mathf.Clamp(p.x, V(5.05f, 0).x, V(2.45f, 0).x); p.z = Mathf.Clamp(p.z, V(0, .72f).z, V(0, -2.15f).z); p.y = Top; rise = Mathf.MoveTowards(rise, s > 1.6f ? 1 : 0, d * .55f); Eye(p, 1 - Mathf.Exp(-4 * d));
            // 손가락. 가까운 별에 슬쩍 붙음
            int near_ = -1; float best = .17f; for (int i = 0; i < all.Count; i++) { float q = Vector3.Distance(all[i].at, p); if (q < best) { best = q; near_ = i; } } if (near_ != hot) { hot = near_; if (hot >= 0) Snd(Jjae.C, .06f, 2.2f); } var at = hot >= 0 ? Vector3.Lerp(p, all[hot].at, .7f) : p; ring.position = Vector3.Lerp(ring.position, at + Vector3.down * .012f, 1 - Mathf.Exp(-22 * d)); ring.localScale = Vector3.one * Mathf.Lerp(ring.localScale.x, hot >= 0 ? Mathf.Max(.30f, all[hot].size * 3.6f) : .15f, 1 - Mathf.Exp(-14 * d));
            bool big = hot >= 0 && all[hot].kind >= 0; stare = big ? stare + d : 0; zoom = Mathf.MoveTowards(zoom, stare > .45f ? 1 : 0, d * .9f); if (stare > 1.3f && now.s.Count == 0 && (seen >> all[hot].kind & 1) == 0) { seen |= 1 << all[hot].kind; Say("저건 " + Nm[all[hot].kind] + "."); } var dir = (at - Sho).normalized; me.reach = Vector3.Lerp(me.reach, Sho + dir * .285f, 1 - Mathf.Exp(-13 * d)); me.reachW = Mathf.MoveTowards(me.reachW, 1, d * 3); me.See(at, .8f);
            // 손전등. 비춘 별은 빛을 먹어서 더 밝아짐
            power = Mathf.MoveTowards(power, on ? 1 : 0, d * 8); if (on && !lamp.enabled) { lamp.enabled = true; torch.gameObject.SetActive(true); Snd("tagak", .5f, 1.7f); } if (power <= 0 && lamp.enabled) { lamp.enabled = false; torch.gameObject.SetActive(false); Snd("tagak", .4f, 1.5f); } if (lamp.enabled) { torch.position = me.reach + dir * .03f; torch.rotation = Quaternion.LookRotation(dir, T.forward); lamp.transform.SetPositionAndRotation(torch.position + dir * .10f, Quaternion.LookRotation(dir)); lamp.intensity = 13 * power; }
            float sum = 0; foreach (var q in all) { float f = lamp.enabled ? Vector3.Angle(q.at - lamp.transform.position, dir) : 99; if (f < 14) q.lit = Mathf.Min(1.25f, q.lit + d * 1.5f * power * (1 - f / 16)); else q.lit = Mathf.Max(.06f, q.lit * Mathf.Exp(-d / 34)); sum += q.lit; } if (!dim && sum / all.Count < .42f) { dim = true; Say("별이 흐려졌다.", "약 떨어졌나."); } Glow(1);
            foreach (var q in signs) { q.show = Mathf.MoveTowards(q.show, q.s.Contains(hot) ? 1.2f : 0, d * .8f); Line(q, .10f + .55f * Mathf.Clamp01(q.show)); }
            if (now.s.Count > 0) { if (!rubber) { Line(now, .9f); rubber = now.line; } Line(now, .9f); rubber.positionCount = now.s.Count + 1; rubber.SetPosition(now.s.Count, ring.position); }
            bool click = Pad.Click && !Pad.Fire, end = Pad.Tap; if (Robot && bi < plan.Length && hot == plan[bi] && Vector3.Distance(p, all[hot].at) < .02f && bot > .5f) { bot = 0; click = true; bi++; } if (Robot && bi == plan.Length && now.s.Count > 1 && bot > .4f) end = true;
            if (click && hot >= 0 && (now.s.Count == 0 || now.s[^1] != hot)) { bool close = now.s.Count > 2 && hot == now.s[0]; now.s.Add(hot); Call(now.s); Snd("ting", .30f, .8f + .09f * now.s.Count); all[hot].lit = Mathf.Min(1.25f, all[hot].lit + .25f); Spray(all[hot].at + Vector3.down * .02f, Vector3.down * .06f, .22f, 7, .014f, .8f, new Color(4, 5, 3, .8f), false); if (now.s.Count == 1) Hints(1); if (close || now.s.Count >= 12 || Nine(now.s) == 9) end = true; } else if (click && hot >= 0 && now.s.Count > 1) end = true;
            if (Pad.Again && now.s.Count > 0) { now.line.enabled = false; Destroy(now.line.gameObject); now = new Sign(); rubber = null; Hints(0); Snd("sabak", .2f, 1.6f); }
            if (end && now.s.Count > 1) { bool nine = Nine(now.s) == 9; now.name = nine ? Order : Name(now.s); if (nine) signs.RemoveAll(q => { if (q.name != Order) return false; Destroy(q.line.gameObject); return true; }); rubber.positionCount = now.s.Count; now.line.gameObject.name = "별자리 " + now.name; now.show = 3; signs.Add(now); if (signs.Count > 8) { Destroy(signs[0].line.gameObject); signs.RemoveAt(0); } Save(); Say(nine ? "수금지화목토천해명! 다 외웠다." : now.name + "."); me.Face(2); Snd("win", nine ? .4f : .22f); foreach (int i in now.s) { all[i].lit = 1.25f; Spray(all[i].at + Vector3.down * .02f, Vector3.down * .05f, .3f, 5, .016f, 1, new Color(4, 5, 3.4f, .8f), false); } now = new Sign(); rubber = null; Hints(0); quiet = R(8, 14); yield return Over(.7f, _ => { Glow(1); }); me.Face(0); }
            if ((drop -= dt) < 0 && now.s.Count == 0) { drop = 999; yield return Fall(); Hints(0); } if ((quiet -= dt) < 0 && now.s.Count == 0) { quiet = R(14, 24); Say("외계인은 뭐 하고 놀까.", "목성이 제일 크다.", "명왕성은 왜 저렇게 쪼그매.", "잠 안 온다.", "토성에서 미끄럼 타면 재밌겠다."); }
            if (s > .6f && (Pad.Use || Pad.Back) || Robot && since > 8.5f) break;
        }
        if (now.line) Destroy(now.line.gameObject); me.lookW = 0;
    }
    static bool Input_Shift { get { var k = UnityEngine.InputSystem.Keyboard.current; return k != null && k.leftShiftKey.isPressed; } }

    // 풀이 말라서 하나가 이마에 떨어짐. 그냥 붙이고 있음
    IEnumerator Fall()
    {
        t.talk.Hint(); ring.gameObject.SetActive(false); lamp.enabled = false; torch.gameObject.SetActive(false); yield return Drop(.2f); { var c = V(3.30f, -1.66f, .66f); var q = V(2.91f, -1.03f, .30f); t.cam.shot = new Pose(c, Quaternion.LookRotation(q - c)); t.cam.shotFov = 46; } var h = Head(b); Vector3 Brow() => b.Mouth + T.up * .085f + T.forward * -.012f; var g = Chu("gstar", null, 1.55f); forehead = new Material(Stuff.One.star); g.GetComponent<Renderer>().sharedMaterial = forehead; var a = V(2.93f, -.74f, Top); var q0 = Quaternion.Euler(90, 0, 0); Snd("sabak", .25f, 2); float s = 0, y = a.y, v = 0; while (y > Brow().y + .004f) { yield return null; s += dt; v += 9.8f * .55f * dt; y -= v * dt; var e = Brow(); var p = Vector3.Lerp(a, e, Mathf.InverseLerp(a.y, e.y, y)); p.y = Mathf.Max(y, e.y); g.SetPositionAndRotation(p + new Vector3(.03f * Mathf.Sin(s * 11), 0, .02f * Mathf.Cos(s * 9)), q0 * Quaternion.Euler(Mathf.Sin(s * 13) * 40, s * 200, Mathf.Cos(s * 11) * 40)); Glow(1); }
        g.SetParent(h, true); g.position = Brow(); g.rotation = Quaternion.LookRotation(T.forward, T.up) * Quaternion.Euler(-14, 0, 8); Snd("teok", .4f, 2.2f); me.Face(1); me.Kick(12, 60); Say("아야!"); yield return W(.7f); me.Face(3); var tp = Brow() + T.right * .01f + T.forward * .03f; yield return Hand(tp, .35f); Snd("tok", .25f, 2); yield return W(.4f); me.Face(2); Say("이마에 딱 붙었다."); yield return W(1.1f); me.Face(0); yield return Drop(.2f); Eye(V(3.2f, -1.6f, Top), 1); ring.gameObject.SetActive(true);
    }
}
