using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 공책 RPG. 덕배가 종합장에 그려 온 판을 나한테 시켜 줌. 몽당연필을 세워 손끝으로 누르고, 뒤로 당겼다가 탁 밀면 연필이 미끄러지면서 선이 그어짐
// 선에 걸린 괴물이 다치고, 선이 멈춘 데로 내가 옮겨 감. 한 장 넘길 때마다 하나씩 얻고, 다섯째 장이 마왕. R로 몰래 하트 그리기
public class Rpg : Noli
{
    public Material[] art; public Material pageMat, coverMat, steelMat, pencilMat, woodMat, leadMat, redMat; public Texture2D blank; public Mesh quad; public Transform chair0, chair1; Vector3 c0; [HideInInspector] public RpgRule rule;
    enum A { Hero, Mon, Rock = 6, Heart, Sword, Shield, Pencil, Door } Texture2D tex; Color32[] clean, px; Transform page, sheet, pencil, pen; Material sheetMat, pageM; const int TW = 1024, TH = 728; const float W2 = .1765f, H2 = .1255f; bool dirty;
    class Doodle { public Transform t; public MeshRenderer r; public int art; public float size, show = 1, want = 1, punch; public Vector2 p; public RpgRule.Mon m; public readonly List<Doodle> pip = new List<Doodle>(); public float fade = 1; } readonly List<Doodle> all = new List<Doodle>(); Doodle hero; readonly List<Doodle> life = new List<Doodle>(); MaterialPropertyBlock b; [HideInInspector] public string now = ""; Vector2 d; float handOut = 1, sneak, look, lookT; bool eyes; int warns, boil;
    protected override string[] Hello => new[] { "내가 만든 게임 해 볼래? 마왕까지 있다." }; protected override string[] Again => new[] { "마왕 더 세게 고쳐 놨다.", "이번엔 못 깰걸." }; protected override Acting.Pose Rest => Hak.Idle_; protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(stand + .02f, 0, -.55f) }; protected override float Big => .92f;
    static Vector3 At(Vector2 p, float y = 0) => new Vector3(p.y, .0125f + y, -p.x); static readonly Quaternion Face_ = Quaternion.LookRotation(Vector3.down, Vector3.right); static readonly string[] Room_ = { "첫째 장", "둘째 장", "셋째 장", "넷째 장", "마지막 장" };

    // ── 만들어 두는 것 ── 종합장, 스프링, 몽당연필, 빨간 볼펜
    static Mesh Tube(params (float r, float y)[] s) { const int N = 6; var v = new List<Vector3>(); var f = new List<int>(); for (int k = 0; k + 1 < s.Length; k++) for (int i = 0; i < N; i++) { float a = i * Mathf.PI / 3, c = (i + 1) * Mathf.PI / 3; Vector3 P(float g, (float r, float y) q) => new Vector3(Mathf.Cos(g) * q.r, q.y, Mathf.Sin(g) * q.r); int n = v.Count; v.AddRange(new[] { P(a, s[k]), P(a, s[k + 1]), P(c, s[k + 1]), P(c, s[k]) }); f.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); } var m = new Mesh(); m.SetVertices(v); m.SetTriangles(f, 0); m.uv = new Vector2[v.Count]; m.RecalculateNormals(); m.RecalculateBounds(); return m; }
    static Mesh Loop() { const int A = 18, B = 6; var v = new List<Vector3>(); var f = new List<int>(); for (int i = 0; i <= A; i++) for (int j = 0; j <= B; j++) { float a = i * 2 * Mathf.PI / A, c = j * 2 * Mathf.PI / B, r = .0085f + .0007f * Mathf.Cos(c); v.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, Mathf.Sin(c) * .0007f)); if (i < A && j < B) { int k = i * (B + 1) + j; f.AddRange(new[] { k, k + B + 1, k + 1, k + 1, k + B + 1, k + B + 2 }); } } var m = new Mesh(); m.SetVertices(v); m.SetTriangles(f, 0); m.uv = new Vector2[v.Count]; m.RecalculateNormals(); m.RecalculateBounds(); return m; }
    Transform Stick(string n, float len, Material body, float r) { var o = new GameObject(n).transform; o.SetParent(stage, false); Put("심", Tube((.0001f, 0), (r * .30f, .0045f)), leadMat, Vector3.zero, o); Put("나무", Tube((r * .30f, .0045f), (r, .014f)), woodMat, Vector3.zero, o); Put("몸", Tube((r, .014f), (r, len), (0, len)), body, Vector3.zero, o); return o; }
    protected override void Set()
    {
        b = new MaterialPropertyBlock(); var cube = GameObject.CreatePrimitive(PrimitiveType.Cube); var cm = cube.GetComponent<MeshFilter>().sharedMesh; Destroy(cube); void Box(string n, Vector3 at, Vector3 s, Material m) { var o = Put(n, cm, m, at); o.localScale = s; } Box("겉장", new Vector3(0, .0012f, 0), new Vector3(.258f, .0020f, .360f), coverMat); Box("종이 뭉치", new Vector3(0, .0070f, 0), new Vector3(.251f, .0098f, .353f), woodMat);
        clean = blank.GetPixels32(); px = (Color32[])clean.Clone(); tex = new Texture2D(TW, TH, TextureFormat.RGBA32, true) { anisoLevel = 8 }; tex.SetPixels32(px); tex.Apply(); pageM = new Material(pageMat); pageM.SetTexture("_BaseMap", tex); page = Put("펼친 장", quad, pageM, new Vector3(0, .0121f, 0)); page.localRotation = Face_; page.localScale = new Vector3(W2 * 2, H2 * 2, 1); sheetMat = new Material(pageMat); sheet = new GameObject("넘기는 장").transform; sheet.SetParent(stage, false); sheet.localPosition = new Vector3(H2, .0128f, 0); var s_ = Put("종이", quad, sheetMat, new Vector3(-H2, 0, 0), sheet); s_.localRotation = Face_; s_.localScale = page.localScale; sheet.gameObject.SetActive(false);
        var lo = Loop(); for (int i = 0; i < 26; i++) Put("스프링", lo, steelMat, new Vector3(H2 - .001f, .0085f, (i - 12.5f) * .0134f)); pencil = Stick("몽당연필", .078f, pencilMat, .0040f); pen = Stick("빨간 볼펜", .125f, redMat, .0042f); Bed(); c0 = chair0.localPosition; Cover();
    }
    void Bed() { pencil.localPosition = new Vector3(-.02f, .0040f, -.215f); pencil.localRotation = Quaternion.Euler(0, 10, 90); pen.localPosition = new Vector3(.09f, .0042f, .235f); pen.localRotation = Quaternion.Euler(0, -14, 90); }
    void Cover() { Wash(); Hearts(); foreach (var (k, u, v, s) in new[] { ((int)A.Mon + 4, .0f, .022f, .105f), ((int)A.Hero, -.105f, -.045f, .060f), ((int)A.Mon + 1, .110f, .045f, .050f), ((int)A.Mon + 0, .115f, -.050f, .048f) }) Draw_(k, new Vector2(u, v), s); }

    // ── 낙서 ──
    Doodle Draw_(int k, Vector2 p, float size, RpgRule.Mon m = null) { var o = Put("낙서", quad, art[k * 2], At(p)); o.localRotation = Face_; o.localScale = Vector3.one * size; var r = o.GetComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var x = new Doodle { t = o, r = r, art = k, size = size, p = p, m = m }; all.Add(x); if (m != null) for (int i = 0; i < m.max; i++) x.pip.Add(Draw_((int)A.Heart, p, .0105f)); return x; }
    void Rub(Doodle x) { if (x == null) return; foreach (var q in x.pip) Rub(q); if (x.t) Destroy(x.t.gameObject); all.Remove(x); } void Wash() { foreach (var x in all.ToArray()) if (x.t) Destroy(x.t.gameObject); all.Clear(); life.Clear(); hero = null; System.Array.Copy(clean, px, px.Length); dirty = true; }
    protected override void Idle() => Tick(Time.deltaTime);
    protected override void Tick(float dt)
    {
        if (b == null || !page) return; boil = (int)(Time.time * 4.5f); int i = 0; foreach (var x in all) { i++; x.show = Mathf.MoveTowards(x.show, x.want, dt * 4); x.punch = Mathf.MoveTowards(x.punch, 0, dt * 4); if (x.m != null) for (int k = 0; k < x.pip.Count; k++) { var q = x.pip[k]; q.p = x.p + new Vector2((k - (x.pip.Count - 1) / 2f) * .0112f, x.size * .50f + .004f); q.want = x.want > 0 && k < x.m.hp ? 1 : 0; } x.t.localPosition = At(x.p, .0004f + i * .00001f); x.t.localScale = Vector3.one * (x.size * Mathf.Lerp(.7f, 1, x.show) * (1 + .35f * x.punch)); x.r.sharedMaterial = art[x.art * 2 + (boil + i) % 2]; b.SetColor("_BaseColor", new Color(.86f, .86f, .86f, Mathf.Clamp01(x.show * x.fade))); x.r.SetPropertyBlock(b); }
        if (dirty) { dirty = false; tex.SetPixels32(px); tex.Apply(true); }
    }
    // 종이에 선 긋기. 연필은 거칠게, 볼펜은 진하게
    void Ink(Vector2 a, Vector2 c, float wide, Color32 k, float dark, bool rough)
    {
        Vector2 T(Vector2 p) => new Vector2((p.x / W2 * .5f + .5f) * TW, (p.y / H2 * .5f + .5f) * TH); Vector2 s = T(a), e = T(c); float r = wide / (W2 * 2) * TW; int n = Mathf.Max(1, (int)((e - s).magnitude / .8f)); for (int i = 0; i <= n; i++) { var p = Vector2.Lerp(s, e, i / (float)n); int R = Mathf.CeilToInt(r); for (int y = -R; y <= R; y++) for (int x = -R; x <= R; x++) { int X = (int)p.x + x, Y = (int)p.y + y; if (X < 0 || Y < 0 || X >= TW || Y >= TH) continue; float w = Mathf.Clamp01(r + .5f - new Vector2(X + .5f - p.x, Y + .5f - p.y).magnitude) * dark; if (rough) { int h = (X * 73856093 ^ Y * 19349663) & 255; w *= h < 90 ? .10f : .62f; } ref var o = ref px[Y * TW + X]; o.r = (byte)(o.r + (k.r - o.r) * w); o.g = (byte)(o.g + (k.g - o.g) * w); o.b = (byte)(o.b + (k.b - o.b) * w); } } dirty = true;
    }
    static readonly Color32 Lead = new Color32(58, 58, 64, 255), Red = new Color32(204, 40, 44, 255);
    void Hearts() { foreach (var x in life) Rub(x); life.Clear(); if (rule == null) return; for (int i = 0; i < rule.cap; i++) { var x = Draw_((int)A.Heart, new Vector2(-.160f + i * .0195f, .1080f), .0195f); x.fade = i < rule.hp ? 1 : .18f; life.Add(x); } for (int i = 0; i < rule.shield; i++) life.Add(Draw_((int)A.Shield, new Vector2(.160f - i * .0195f, .1080f), .0195f)); }

    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    void Eyes(float sec, float close = 0) => cam.To(Vector3.Lerp(new Vector3(-.225f, .300f, 0), new Vector3(-.17f, .22f, 0), close), new Vector3(.004f, .012f, 0), 50, sec);
    void Grip(Vector2 lean, bool on)
    {
        var at = At(rule.me); var ax = (Vector3.up * .078f + new Vector3(lean.y, 0, -lean.x) * 1.15f).normalized; pencil.localPosition = at; pencil.localRotation = Quaternion.FromToRotation(Vector3.up, ax); if (!on) { son.Hide(); return; } var top = at + ax * .0785f; handOut = Mathf.MoveTowards(handOut, 0, Time.deltaTime * 5); son.Put(W(top + (Vector3.up * .03f + Vector3.left * .05f) * handOut), stage.TransformDirection(new Vector3(1, 0, .30f)), Son.Point, -6, 34, Son.Point);
    }

    protected override IEnumerator Match()
    {
        phase = "앉기"; now = ""; var w0 = foot[0]; if (Mathf.Abs(w0.z) > .05f) { cam.To(new Vector3(.02f, .62f, -1.55f), new Vector3(0, .20f, 0), 40, .9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); chair0.localPosition = c0; Snd("press", .4f); }
        me.Go(Hak.Idle_); him.Go(Hak.Idle_); rule = new RpgRule(Random.Range(1, 99999)); warns = 0; sneak = 0; Cover(); Eye(true); son.Hide(); Eyes(.5f); if (!met) { met = true; Say(1, "연필 세워서 튕기면 그게 칼이다. 종이 밖으로 나가면 하트 깎인다."); yield return new WaitForSeconds(2.0f); } else { Say(1, "자, 처음부터."); yield return new WaitForSeconds(.9f); }
        for (int n = 0; n < RpgRule.Rooms && !rule.Dead; n++)
        {
            yield return Turn_(n); while (!rule.Clear && !rule.Dead) { yield return Mine(); if (rule.Clear || rule.Dead) break; yield return His(); } if (rule.Dead) break; last = $"{Room_[n]} 넘김, 하트 {rule.hp}, {rule.turns}번"; if (n < RpgRule.Rooms - 1) { hud.Big(Room_[n] + " 끝!", .9f, Gold); Snd("yay", .4f, 1.2f); yield return new WaitForSeconds(.8f); yield return Gift(); }
        }
        yield return End(rule.Dead ? 1 : 0);
    }
    IEnumerator End(int w)
    {
        now = ""; phase = "끝남"; talk.Hint(); hud.Tag(); score[w] = 1; score[1 - w] = 0; last = w == 0 ? $"마왕 잡음, 하트 {rule.hp}" : $"{Room_[rule.room]}에서 짐"; if (w == 0) { hud.Big("마왕 잡음!", 2, Gold); Snd("win", .8f); cam.Shake(.4f); Eyes(.3f, .6f); yield return new WaitForSeconds(1.6f); } else { hud.Big("게임 오버", 1.8f, Pale); Snd("lose", .7f); yield return new WaitForSeconds(1.3f); }
        Eye(false); cam.To(new Vector3(.02f, .56f, -1.50f), new Vector3(0, .24f, 0), 39, .6f); (w == 0 ? me : him).Go(Hak.Eager); me.Face(w == 0 ? 2 : 4); him.Face(w == 0 ? 3 : 2); me.See(him.Head.position); him.See(me.Head.position); if (w == 0) Say(1, "말도 안 돼. 마왕 피 백으로 고친다.", "내일 2탄 그려 온다. 기다려."); else Say(1, "으하하! 내 마왕 세지?", rule.room == 0 ? "야, 첫 장에서 죽는 게 어딨어." : "거의 다 왔었는데."); yield return new WaitForSeconds(2);
    }

    // 새 장. 종이를 넘기고 덕배가 괴물을 하나씩 그려 넣음
    IEnumerator Turn_(int n)
    {
        phase = "넘기기"; now = ""; son.Hide(); Bed(); var old = new Texture2D(TW, TH, TextureFormat.RGBA32, false); old.SetPixels32(px); old.Apply(); sheetMat.SetTexture("_BaseMap", old); sheet.gameObject.SetActive(true); sheet.localRotation = Quaternion.identity; rule.Room(n); Wash(); Hearts(); Eyes(.4f); Snd("fold", .6f, .8f); StartCoroutine(Reach(him, W(new Vector3(-.02f, .05f, .10f)), .2f));
        for (float x = 0; x < .62f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .62f); sheet.localRotation = Quaternion.Euler(0, 0, -186 * u); him.reach = sheet.GetChild(0).TransformPoint(new Vector3(-.3f, -.45f, 0)); yield return null; } sheet.gameObject.SetActive(false); Destroy(old); hud.Tag(Room_[n], n == RpgRule.King ? "마왕" : string.Join(", ", rule.mons.Select(m => RpgRule.Name[m.kind]).Distinct()));
        foreach (var (p, r) in rule.rocks) { var x = Draw_((int)A.Rock, p, r * 2.9f); x.show = 0; } if (rule.heart is Vector2 h) { var x = Draw_((int)A.Heart, h, .027f); x.show = 0; x.punch = .01f; got = x; } else got = null; hero = Draw_((int)A.Hero, rule.me, .050f); hero.show = 0; Say(1, new[] { "지우개똥이 나타났다! 제일 약한 거다.", "박쥐는 빠르다. 근데 눈이 나빠.", "뼈다귀는 두 번 맞아야 죽는다.", "식판대왕이다. 세 방짜리다.", "드디어 마왕 등장! 피 여덟 개!" }[n]);
        foreach (var m in rule.mons) yield return Born(m); StartCoroutine(Let(him)); Bed(); if (n == RpgRule.King) { cam.Shake(.25f); Snd("thunder", .4f, .9f); yield return new WaitForSeconds(.6f); }
    }
    Doodle got; IEnumerator Born(RpgRule.Mon m) { var x = Draw_((int)A.Mon + m.kind, m.p, m.R * 2.9f, m); x.show = x.want = 0; foreach (var q in x.pip) q.show = 0; Snd("rustle", .35f, 1.5f); float T = m.kind == RpgRule.King ? .9f : .38f; for (float t = 0; t < T; t += Time.deltaTime) { x.want = 1; x.show = t / T; Pen_(m.p + new Vector2(Mathf.Cos(t * 34), Mathf.Sin(t * 29)) * m.R * .8f); yield return null; } }
    void Pen_(Vector2 p, float lean = .5f) { var ax = new Vector3(lean, 1, .30f).normalized; pen.localPosition = At(p); pen.localRotation = Quaternion.FromToRotation(Vector3.up, ax); him.reachW = Mathf.MoveTowards(him.reachW, 1, Time.deltaTime * 8); him.reach = W(At(p) + ax * .055f); }

    // 내 차례. 당겼다가 탁
    IEnumerator Mine()
    {
        phase = "0튕기기"; now = "튕기기"; Eyes(.35f); talk.Hint("왼쪽 단추", "누른 채 당겼다가 탁 밀기", "R", "몰래 하트 그리기"); d = Vector2.zero; bool armed = false; var path = new Queue<(float t, Vector2 v)>(); float go = -1, wait = 0; Vector2 push = default, dir; float pow, idle = 0; him.Face(0);
        while (true)
        {
            float dt = Time.deltaTime, un = Time.unscaledDeltaTime, t = Time.unscaledTime; var st = Pad.Stroke(); wait += dt; idle += dt; path.Enqueue((t, st)); while (t - path.Peek().t > .030f) path.Dequeue(); if (!Held) armed = true; bool on = armed && Held && sneak <= 0; Peek(dt); Sneak_(dt);
            if (go >= 0) { go += un; push += st; if (go >= .040f) { float fast = Mathf.InverseLerp(Mathf.Log(.25f), Mathf.Log(1.1f), Mathf.Log(Mathf.Max(.01f, push.magnitude / (go + .03f)))); pow = d.magnitude / .05f * Mathf.Lerp(.55f, 1, fast); float off = Mathf.Clamp(Vector2.SignedAngle(-d, push) * .6f, -24, 24) + Bell() * Mathf.Clamp01((idle - 2.5f) / 3) * 5; dir = Quaternion.Euler(0, 0, off) * (Vector3)(-d.normalized); how = Mathf.Abs(off) > 6 ? off > 0 ? "왼쪽으로 샘" : "오른쪽으로 샘" : ""; break; } }
            else if (on) { var s = Vector2.zero; foreach (var q in path) s += q.v; if (d.magnitude > .007f && s.magnitude > .0068f && Vector2.Dot(s, d) < 0) { go = 0; push = s; } else d = Vector2.ClampMagnitude(d + st * .75f, .05f); } else { d = Vector2.MoveTowards(d, Vector2.zero, dt * .3f); idle = 0; }
            Grip(d + Random.insideUnitCircle * (.0006f * d.magnitude / .05f), sneak <= 0); yield return null;
        }
        talk.Hint(); yield return Slide(rule.Mine(dir, pow)); if (how != "" && rule.turns > 0) { }
    }
    string how = "";
    // 연필이 미끄러지며 선이 그어짐. 맞은 데서 잠깐 멈칫
    IEnumerator Slide(RpgRule.Line l)
    {
        phase = "0긋기"; now = ""; handOut = 0; Snd("rustle", .7f, 1.9f); Snd("whoosh", .25f, 1.7f); float at = 0, far = l.p.Count; int k = 0, hit = 0; bool heart = false; var rolls = new List<Vector2> { l.p[0] };
        while (k < l.p.Count - 1)
        {
            float u = at / far; at = Mathf.Min(far - 1, at + Time.deltaTime * Mathf.Lerp(420, 110, u)); int to = Mathf.Max(k, (int)at); if (at >= far - 1) to = l.p.Count - 1;
            while (k < to)
            {
                k++; Ink(l.p[k - 1], l.p[k], .00115f, Lead, .9f, true); if (l.knock.Contains(k)) { Snd("tok", .6f, 1.5f); cam.Shake(.05f); } if (l.heart == k && !heart) { heart = true; Snd("ting", .6f, 1.4f); if (got != null) got.want = 0; hud.Big("하트!", .7f, Gold); Hearts(); }
                if (hit < l.hits.Count && l.hits[hit].at <= k) { Lay(l, k); yield return Hurt(l.hits[hit++]); }
            }
            Lay(l, k); yield return null;
        }
        if (l.off) { hud.Big("종이 밖!", 1, Pale); Snd("aww", .4f); Rumble(.4f, .1f); Hearts(); Say(1, "나갔다! 하트 하나 깎는다.", "종이 밖은 낭떠러지다."); yield return new WaitForSeconds(.5f); } else if (l.hits.Count == 0) { Say(1, "헛방!", how != "" ? how.Contains("왼") ? "왼쪽으로 샜네." : "오른쪽으로 샜네." : "살짝 빗나갔다."); yield return new WaitForSeconds(.25f); } else if (l.hits.Count > 1) { hud.Big(l.hits.Count + "마리 한 번에!", 1, Gold); Snd("yay", .5f); yield return new WaitForSeconds(.4f); }
        var h0 = hero.p; for (float x = 0; x < .22f; x += Time.deltaTime) { hero.p = Vector2.Lerp(h0, rule.me, Mathf.SmoothStep(0, 1, x / .22f)); yield return null; } hero.p = rule.me; Hearts(); handOut = .6f;
    }
    void Lay(RpgRule.Line l, int k) { var p = l.p[k]; var q = (p - l.p[Mathf.Max(0, k - 4)]).normalized; float u = k / (float)l.p.Count; hero.p = p; pencil.localPosition = At(p); pencil.localRotation = Quaternion.FromToRotation(Vector3.up, (Vector3.up * Mathf.Lerp(1, .25f, u) + new Vector3(-q.y, 0, q.x) * Mathf.Lerp(.5f, 1.3f, u)).normalized); if (u < .5f) son.Put(W(At(l.p[0], .058f)) + stage.TransformDirection(new Vector3(l.p[Mathf.Min(l.p.Count - 1, 8)].y - l.p[0].y, 0, -(l.p[Mathf.Min(l.p.Count - 1, 8)].x - l.p[0].x))) * 2.2f, stage.TransformDirection(new Vector3(1, 0, .3f)), Son.Point, -6, 30, Son.Point); else son.Hide(); }
    IEnumerator Hurt(RpgRule.Hit h)
    {
        var x = all.First(o => o.m == h.m); x.punch = 1; Snd(h.core ? "ttak" : "clack", .8f, h.core ? 1.1f : 1.4f); cam.Shake(h.core ? .30f : .14f); cam.Punch(h.core ? .6f : .25f); Rumble(h.core ? .7f : .4f, .1f); hud.Big(h.core ? $"정통! {h.dmg}" : $"{h.dmg}", .55f, h.core ? Gold : Cream); pace = h.dead ? .12f : .3f; yield return new WaitForSecondsRealtime(h.dead ? .16f : .07f); pace = 1;
        if (!h.dead) { if (h.m.kind == RpgRule.King && h.m.hp <= h.m.max / 2 && !mad) { mad = true; Say(1, "마왕이 화났다! 이제 두 번씩 공격한다!"); } yield break; }
        // 잡은 건 볼펜으로 찍찍 그어 버림. 낙서는 종이에 남음
        mad &= h.m.kind != RpgRule.King; x.fade = .38f; float r = h.m.R * .95f; for (int k = 0; k < 2; k++) { Vector2 a = h.m.p + new Vector2(k == 0 ? -r : r, r), c = h.m.p + new Vector2(k == 0 ? r : -r, -r); for (int i = 0; i < 6; i++) { Ink(Vector2.Lerp(a, c, i / 6f), Vector2.Lerp(a, c, (i + 1) / 6f) + Random.insideUnitCircle * .0008f, .0013f, Red, .9f, false); } } foreach (var q in x.pip) q.want = 0; x.m = null; Snd("scrape", .3f, 2);
    }
    bool mad;
    IEnumerator His()
    {
        phase = "1공격"; now = ""; son.Hide(); Eyes(.3f); him.See(page.position); foreach (var m in rule.mons.ToArray())
        {
            if (m.dead) continue; if (rule.Calls(m)) { var c = rule.Call(m); if (c != null) { Say(1, "마왕이 졸개를 불렀다!", "나와라, 지우개똥!"); yield return Born(c); continue; } }
            for (int n = rule.Moves(m); n > 0 && !rule.Dead; n--) { var x = all.First(o => o.m == m); var p0 = m.p; var l = rule.His(m); for (float t = 0; t < .24f; t += Time.deltaTime) { Pen_(p0); x.punch = Mathf.Max(x.punch, .3f * t / .24f); yield return null; } Snd("scrape", .25f, 1.8f); for (float a = 0; a < l.p.Count - 1;) { int k0 = (int)a; a = Mathf.Min(l.p.Count - 1, a + Time.deltaTime * 210); for (int i = k0; i < (int)a; i++) Ink(l.p[i], l.p[i + 1], .0008f, Red, .85f, false); Pen_(l.p[(int)a]); yield return null; }
                if (l.hits.Count > 0) { hero.punch = 1; if (l.shield) { Snd("tin", .6f, 1.2f); hud.Big("막았다!", .8f, Gold); Say(1, "아, 방패 괜히 줬네."); } else { Snd("hit", .7f); Snd("ttak", .5f, .8f); cam.Shake(.35f); Rumble(.7f, .15f); hud.Big("으악!", .7f, Pale); him.Face(2); } Hearts(); yield return new WaitForSeconds(.4f); } for (float t = 0; t < .16f; t += Time.deltaTime) { x.p = Vector2.Lerp(p0, m.p, t / .16f); yield return null; } x.p = m.p; }
            if (rule.Dead) break;
        }
        StartCoroutine(Let(him)); Bed(); him.Face(0); yield return new WaitForSeconds(.1f);
    }
    // 한 장 넘길 때마다 셋 중 하나
    IEnumerator Gift()
    {
        phase = "고르기"; now = "고르기"; Wash(); Hearts(); son.Hide(); Bed(); var pool = new List<int> { 0, 1, 2, 3 }; pool.RemoveAt(Random.Range(0, 4)); var say = new[] { ("긴 칼", "한 번에 하나씩 더 깎임"), ("하트", "하트 한 칸 늘고 둘 참"), ("방패", "한 번 막아 줌"), ("새 연필", "선이 더 길게 나감") }; var kind = new[] { A.Sword, A.Heart, A.Shield, A.Pencil }; var card = pool.Select((g, i) => Draw_((int)kind[g], new Vector2((i - 1) * .098f, -.005f), .070f)).ToList(); foreach (var c in card) c.show = 0; Say(1, "하나만 골라라.", "보물 상자다. 하나만."); talk.Hint("휠", "고르기", "왼쪽 단추", "정하기");
        yield return Pick(3, 1, .05f, (a, dt) => { for (int i = 0; i < 3; i++) { card[i].size = Mathf.Lerp(card[i].size, i == a ? .092f : .062f, 1 - Mathf.Exp(-14 * dt)); card[i].fade = i == a ? 1 : .55f; } }, a => { hud.Tag(say[pool[a]].Item1, say[pool[a]].Item2); Snd("click", .4f, 1.5f); });
        int s = pool[picked]; if (s == 0) rule.cut++; else if (s == 1) { rule.cap++; rule.hp = Mathf.Min(rule.cap, rule.hp + 2); } else if (s == 2) rule.shield++; else rule.len += .045f; card[picked].punch = 1; Snd("ting", .6f, 1.2f); hud.Tag(); talk.Hint(); Hearts(); yield return new WaitForSeconds(.4f);
    }
    // 덕배가 가끔 딴 데를 봄. 그때 하트를 그리면 안 걸림
    void Peek(float dt) { if ((lookT -= dt) < 0) { eyes = !eyes; lookT = eyes ? Random.Range(1.6f, 3f) : Random.Range(1.3f, 2.2f); if (!eyes) Snd("creak", .15f, 1.5f); } look = Mathf.MoveTowards(look, eyes ? 1 : 0, dt * 5); him.See(Vector3.Lerp(W(new Vector3(.3f, .5f, 1.2f)), page.position, look), 1); }
    void Sneak_(float dt)
    {
        if (sneak > 0) { sneak -= dt; if (life.Count > rule.hp) { life[rule.hp].fade = Mathf.Lerp(1, .18f, sneak / 1.1f); if (Time.frameCount % 7 == 0) Snd("rustle", .12f, 2); } if (look > .7f && sneak < .8f) { sneak = 0; warns++; Hearts(); hud.Big("걸렸다!", 1, Pale); Snd("aww", .4f); if (warns > 1) { rule.hp = Mathf.Max(1, rule.hp - 1); Hearts(); Say(1, "또 그렸지! 벌로 하트 하나 압수!"); } else Say(1, "야! 하트 네가 그리는 게 어딨어!"); } else if (sneak <= 0) { rule.hp = Mathf.Min(rule.cap, rule.hp + 1); Hearts(); Snd("ting", .3f, 1.6f); } }
        else if (Pad.Sneak && rule.hp < rule.cap) { sneak = 1.1f; hud.Tag("몰래 그리는 중", "덕배 눈치 보기"); StartCoroutine(After(1.2f, () => hud.Tag())); }
    }
    protected override void Wipe() { StopAllCoroutines(); now = ""; mad = false; sneak = 0; pace = 1; if (chair0) chair0.localPosition = c0; hud.Tag(); him.reachW = 0; sheet.gameObject.SetActive(false); rule = null; Bed(); Cover(); }

    // 시험용 손
    Vector2 bd; float bp, bt = 99; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        if (now == "고르기") { press = t > 1 && Mathf.Repeat(t, .4f) < .1f; bt = 99; return; } if (now != "튕기기") { bt = 99; return; } if (t < bt) { var (q, p) = rule.Best(skill); bd = Quaternion.Euler(0, 0, Bell() * Mathf.Lerp(24, 2, skill)) * (Vector3)q; bp = Mathf.Clamp(p + Bell() * Mathf.Lerp(.35f, .04f, skill), .15f, 1); } bt = t; press = t > .45f; float f = Time.unscaledDeltaTime / .0004f; if (t > .55f && t < 1.05f) mv = -bd * (.05f * bp / .75f / .5f * f); else if (t > 1.15f) mv = bd * (1.0f * f);
    }
}
