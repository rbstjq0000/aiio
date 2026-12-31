using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Key = UnityEngine.InputSystem.Key;

// 화면 가득 나오는 상자랑 공책. 마우스가 곧 손끝임. 물건은 스치면 밀려나고, 종이는 끝부터 말려서 넘어감
// 여기는 움직이는 것만. 그림이랑 말은 Resources/Iyagi에 있음

// 넘어가는 종이의 한쪽 면이나 그 밑 그늘. u가 0이면 오른쪽에 누워 있고 1이면 왼쪽에 누움
public class Jang : MaskableGraphic
{
    const int N = 30; const float Far = 2700; static readonly float[] X = new float[N + 1], Z = new float[N + 1], A = new float[N + 1], K = new float[N + 1];
    public Texture tex; public int side; public float u, w, h; public bool rev; public override Texture mainTexture => tex ? tex : s_WhiteTexture;      // side 0 앞, 1 뒤, 2 그늘. rev면 거꾸로 넘어가는 중
    public static Jang Make(string n, Transform up, Texture t, int side, float w, float h) { var g = new GameObject(n, typeof(CanvasRenderer)).AddComponent<Jang>(); g.transform.SetParent(up, false); g.raycastTarget = false; g.tex = t; g.side = side; g.w = w; g.h = h; g.rectTransform.sizeDelta = new Vector2(w * 2, h); return g; }
    public void Set(float to, bool back) { if (u == to && rev == back) return; u = to; rev = back; SetVerticesDirty(); }
    // 잡아당긴 끝이 먼저 가고 책등 쪽은 늦게 따라감
    void Bend()
    {
        const float b = .52f; float px = 0, pz = 0; for (int i = 0; i <= N; i++) { float s = (float)i / N, q = Mathf.Clamp01(rev ? u * (1 + b) - b * s : u * (1 + b) - b * (1 - s)); A[i] = Mathf.PI * Mathf.SmoothStep(0, 1, q); if (i > 0) { float m = (A[i] + A[i - 1]) / 2; px += Mathf.Cos(m) * w / N; pz += Mathf.Sin(m) * w / N; } X[i] = px; Z[i] = pz; K[i] = Far / (Far - pz); }
    }
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); Bend(); float hh = h / 2; if (side == 2) { Shade(vh, hh); return; }
        for (int i = 0; i < N; i++)
        {
            float x0 = X[i] * K[i], x1 = X[i + 1] * K[i + 1]; if (x1 > x0 != (side == 0)) continue; int n = vh.currentVertCount; for (int j = i; j <= i + 1; j++)
            {
                float s = (float)j / N, a = A[j], l = side == 0 ? .80f + .20f * Mathf.Cos(a - .35f) : .82f + .18f * Mathf.Cos(a - Mathf.PI + .5f); l *= 1 - .10f * Mathf.Exp(-s * 16) * Mathf.Sin(a); var c = new Color(l, l * .995f, l * .98f, 1) * color; float t = side == 0 ? s : 1 - s;
                vh.AddVert(new Vector3(X[j] * K[j], hh * K[j]), c, new Vector2(t, 1)); vh.AddVert(new Vector3(X[j] * K[j], -hh * K[j]), c, new Vector2(t, 0));
            }
            vh.AddTriangle(n, n + 1, n + 3); vh.AddTriangle(n, n + 3, n + 2);
        }
    }
    void Shade(VertexHelper vh, float hh)
    {
        float hi = 0, r = 0, l = 0; for (int i = 0; i <= N; i++) { hi = Mathf.Max(hi, Z[i]); r = Mathf.Max(r, X[i]); l = Mathf.Min(l, X[i]); } if (hi < 1) return; float up = Mathf.Clamp01(hi / (w * .7f)); for (int k = 0; k < 2; k++)
        {
            float to = Mathf.Min(w, (k == 0 ? r : -l) + hi * .42f), a = .44f * Mathf.Pow(up, .6f) * Mathf.Clamp01((k == 0 ? r : -l) / (w * .25f) + .25f); if (to < 4) continue; int n = vh.currentVertCount; for (int i = 0; i <= 10; i++) { float q = i / 10f, x = q * to * (k == 0 ? 1 : -1), g = a * Mathf.Pow(1 - q, .8f); var c = new Color(.09f, .05f, .02f, g); vh.AddVert(new Vector3(x, hh), c, Vector2.zero); vh.AddVert(new Vector3(x, -hh), c, Vector2.zero); if (i > 0) { int m = n + i * 2; vh.AddTriangle(m - 2, m - 1, m + 1); vh.AddTriangle(m - 2, m + 1, m); } }
        }
    }
}

public partial class Iyagi
{
    // ── 바탕 ──
    static Material Jm(Texture order = null, float soft = .05f) { var m = new Material(Resources.Load<Shader>("Baeu/Jongi")); if (order) m.SetTexture("_Order", order); m.SetFloat("_Soft", soft); return m; }
    readonly Dictionary<string, Texture2D> pics = new Dictionary<string, Texture2D>(); Texture2D Pi(string n) { if (!pics.TryGetValue(n, out var t) || !t) { pics[n] = t = Gr(n); if (!t) Note("그림 없음 " + n); } return t; }
    IEnumerator Load_(IEnumerable<string> l) { foreach (var n in l) { if (pics.TryGetValue(n, out var t) && t) continue; var q = Resources.LoadAsync<Texture2D>("Iyagi/그림/" + n); yield return q; pics[n] = q.asset as Texture2D; } }
    RectTransform pan; bool desk, duji, bom, ready; string how_ = ""; public bool Desk => desk; AsyncOperation early;
    void PanMake() { var o = new GameObject("책상 위", typeof(RectTransform)); o.transform.SetParent(transform, false); pan = IyUi.Canvas_(o, 28); }
    void PanOff() { if (pan) Destroy(pan.gameObject); pan = null; ring = null; book = null; ice_ = null; sunM = dimM = null; desk = false; pics.Clear(); ui.keysAt = new Vector2(0, 40); ui.Keys(); motes.Clear(); if (amb) Destroy(amb.gameObject); }
    RawImage Img(string n, Vector2 at, Vector2 size, Transform up = null, Texture t = null) => Raw_(n, t ? t : Pi(n), up ? up : pan, at, size);
    static readonly Vector2 MyMal = new Vector2(-250, -492), MomMal = new Vector2(-560, 424), OutMal = new Vector2(560, 424);
    IEnumerator Deskmal(string n, string s) { float sec = Read(s), v = Voice.Say(mouth, s, n == "나" ? .72f : Baeu.Pitch(n), n == "나" ? .15f : n == "밖에서" ? .06f : .10f); sec = Mathf.Max(sec, v + .15f); ui.Tell(null, s, 5, sec + .15f, n == "나" ? "" : Name(n), n == "나" ? MyMal : n == "밖에서" ? OutMal : MomMal); yield return Wait(sec, false); }
    // 말 상자에서 꺼내 하나씩. 넘기는 중에 새 말이 나오면 앞 말은 그만둠
    int malN; IEnumerator Mal_(string box, float wait = 0) { int me_ = ++malN; if (wait > 0) yield return new RealWait(bot && fast ? .05f : wait); foreach (var l in Said(box)) { if (me_ != malN || !desk) yield break; int i = l.IndexOf(": "); if (i > 0) yield return Deskmal(l.Substring(0, i), l.Substring(i + 2)); } }

    // ── 손끝 ── 바탕화면 화살표만큼 감. 동그라미만 보임
    Vector2 cur, curV; RectTransform ring; float ringS = 1; static float PxK => 1.15f * 1080f / Screen.height;
    void Ring(Vector2 at) { cur = at; ring = Img("손끝", at, new Vector2(56, 56)).rectTransform; ring.GetComponent<RawImage>().color = new Color(1, 1, 1, .82f); }
    Vector2 Point(float dt) { var d = Pad.Aim(dt) / Ttara.Px * PxK; var h = ui.Half; var was = cur; cur += d; cur.x = Mathf.Clamp(cur.x, -h.x + 12, h.x - 12); cur.y = Mathf.Clamp(cur.y, -h.y + 12, h.y - 12); d = cur - was; curV = Vector2.Lerp(curV, d / Mathf.Max(dt, 1e-3f), 1 - Mathf.Exp(-20 * dt)); bool on = Pad.Ms != null && Pad.Ms.leftButton.isPressed; ringS = Mathf.MoveTowards(ringS, on ? .74f : 1, dt * 4); if (ring) { ring.SetAsLastSibling(); ring.anchoredPosition = cur; ring.localScale = Vector3.one * ringS; } return d; }
    void Bot_(Vector2 to, float speed, bool press = false) { if (bot) Hand_(Vector2.ClampMagnitude((to - cur) * .4f, speed * (fast ? 3 : 1) * Mathf.Min(Real.Dt, .05f)) / PxK, press); }

    // ── 볕이랑 먼지 ── 창가에 널린 것의 그림자가 볕 속에서 살랑거림. gust가 바람 세기
    Material sunM, dimM; float gust, gustTo, swayT; AudioSource amb;
    void Sway(float dt) { gust = Mathf.Lerp(gust, gustTo, 1 - Mathf.Exp(-(gustTo > gust ? 3.2f : .9f) * dt)); swayT += dt * (.8f + gust * 3.4f); var s = new Vector4(.012f + .060f * gust, .05f * gust * (1 + .4f * Mathf.Sin(swayT * .7f)), swayT, 0); if (sunM) sunM.SetVector("_Sway", s); if (dimM) dimM.SetVector("_Sway", s); }
    class Mote { public RawImage r; public Vector2 p, v; public float t, life, size, a; public bool stay; } readonly List<Mote> motes = new List<Mote>();
    void Puff(Vector2 at, Vector2 v, float size, float life, float a, bool stay = false) { Mote m = null; foreach (var q in motes) if (q.t >= q.life && !q.stay) { m = q; break; } if (m == null) { if (motes.Count > 90) return; m = new Mote { r = Img("점", at, Vector2.one * size) }; motes.Add(m); } m.p = at; m.v = v; m.size = size; m.life = life; m.a = a; m.t = 0; m.stay = stay; m.r.enabled = true; m.r.transform.SetAsLastSibling(); }
    void Motes(float dt)
    {
        var h = ui.Half; foreach (var m in motes) { if (m.t >= m.life) { if (!m.stay) { m.r.enabled = false; continue; } m.t = 0; m.p = new Vector2(Random.Range(-h.x, h.x), Random.Range(-h.y, h.y)); } m.t += dt; m.v = Vector2.Lerp(m.v, new Vector2(-150 * gust + 9 * Mathf.Sin(swayT + m.size * 9), 40 * gust - 5), 1 - Mathf.Exp(-(m.stay ? .8f : 2.6f) * dt)); m.p += m.v * dt; float u = m.t / m.life; m.r.rectTransform.anchoredPosition = m.p; m.r.rectTransform.sizeDelta = Vector2.one * m.size * (m.stay ? 1 : 1 + u * 1.6f); m.r.color = new Color(1, .96f, .86f, m.a * Mathf.Sin(Mathf.Min(1, u) * Mathf.PI)); }
    }

    // ── 상자 뒤지기 ── 위에 있는 게 많이 밀리고 밑에 깔린 건 조금 딸려 옴
    class Nom { public string n, snd; public RawImage r; public Vector2 p, v, size; public float a, w, rad, half, light, sndT; public bool hit; public Vector2 Axis => Quaternion.Euler(0, 0, a) * Vector2.up; }
    static readonly (string n, float x, float y, float a, string snd, float hi, float light)[] Noms =
    {
        ("일기장", 120, -46, -14, "flap", .8f, .5f), ("우유딱지", -330, -170, -24, "flap", 1.2f, 1.1f), ("뜯은딱지", -120, -205, 22, "flap", 1.1f, 1.1f), ("로봇", -205, 60, 24, "clack", .8f, .7f), ("미니카", -350, 120, -64, "rail", 1.2f, .9f), ("팩", 215, -235, 10, "clack", 1.0f, 1), ("테이프", 30, -250, -7, "tagak", 1.0f, 1), ("발사기", 285, 90, 52, "crank", 1.1f, .9f), ("손전등", 335, -120, -18, "clack", .7f, .8f),
        ("낙하산", -30, -90, 8, "rustle", 1.2f, 1.2f), ("용수철", 120, -100, 24, "ting", 1.1f, 1.1f), ("끈끈이", 60, 205, 78, "jjeok", 1.1f, .8f), ("피리", 95, 60, 96, "wood", 1.0f, 1), ("요요", -340, -30, 30, "tok", .9f, 1), ("알", -215, -250, -12, "ppi", 1.0f, 1.1f), ("고무왕", 235, -15, -16, "pop", .9f, 1.1f), ("공룡", 395, 245, 0, "pop", 1.2f, 1.2f), ("팽이", -180, 205, 0, "tagak", 1.3f, 1.1f),
    };
    const float CmPx = 21.4f, Edge = 3.4f * CmPx, InX = 540, InY = 384;
    static float Near(Nom q, Vector2 c, out Vector2 at) { var ax = q.Axis * q.half; float t = q.half < 1 ? 0 : Mathf.Clamp(Vector2.Dot(c - q.p, q.Axis), -q.half, q.half); at = q.p + q.Axis * t; return (c - at).magnitude - q.rad; }
    void Heti(List<Nom> l, Vector2 d, float dt)
    {
        float sp = d.magnitude / dt; int deep = 0; for (int i = l.Count - 1; i >= 0; i--)
        {
            var q = l[i]; float n = Near(q, cur, out var at); if (n < 22 && sp > 30)
            {
                float f = (deep == 0 ? 1 : deep == 1 ? .42f : .16f) * q.light; deep++; var away = (at - cur).sqrMagnitude > 9 ? (at - cur).normalized : q.p != cur ? (q.p - cur).normalized : Vector2.up; var to = (d / dt * .92f + away * sp * .34f) * Mathf.Min(1, f); q.v = Vector2.Lerp(q.v, to, 1 - Mathf.Exp(-26 * Mathf.Min(1.2f, f) * dt)); var arm = cur - q.p; q.w += (arm.x * d.y - arm.y * d.x) / (q.rad * q.rad + q.half * q.half * .8f + 900) * 34 * f;
                if (!q.hit || q.sndT <= 0 && sp > 420) { q.hit = true; q.sndT = Random.Range(.24f, .40f); float hi = 1; foreach (var z in Noms) if (z.n == q.n) hi = z.hi; Sfx.Play(ear, q.snd, Mathf.Clamp(sp / 5200, .05f, .24f) * (q.snd == "ppi" ? .35f : 1), hi * Random.Range(.92f, 1.08f)); }
            }
            q.sndT -= dt;
        }
        for (int i = 0; i < l.Count; i++)
        {
            var q = l[i]; q.v *= Mathf.Exp(-6.5f * dt); q.w *= Mathf.Exp(-6 * dt); q.w = Mathf.Clamp(q.w, -240, 240); q.p += q.v * dt; q.a += q.w * dt; if (q.v.sqrMagnitude > 900) for (int j = 0; j < i; j++) if ((l[j].p - q.p).sqrMagnitude < (q.rad + l[j].rad) * (q.rad + l[j].rad)) l[j].v += q.v * (dt * 1.5f * l[j].light);
            var e = q.Axis * q.half; for (int s = -1; s <= 1; s += 2) { var c = q.p + e * s; float ox = Mathf.Abs(c.x) + q.rad * .8f - InX, oy = Mathf.Abs(c.y) + q.rad * .8f - InY; if (ox > 0) { q.p.x -= ox * Mathf.Sign(c.x); if (q.v.x * c.x > 0) { if (Mathf.Abs(q.v.x) > 260 && q.sndT < .1f) { q.sndT = .2f; Sfx.Play(ear, "tok", .10f, .7f); } q.v.x *= -.18f; } q.w -= s * Mathf.Sign(c.x) * e.y * .02f; } if (oy > 0) { q.p.y -= oy * Mathf.Sign(c.y); if (q.v.y * c.y > 0) { if (Mathf.Abs(q.v.y) > 260 && q.sndT < .1f) { q.sndT = .2f; Sfx.Play(ear, "tok", .10f, .7f); } q.v.y *= -.18f; } } }
        }
    }
    // 맨 밑 것이 얼마나 드러났나. 점을 찍어 봐서 안 가린 몫
    static float Bom(List<Nom> l) { var q = l[0]; int n = 0, all = 0; for (int y = -3; y <= 3; y++) for (int x = -2; x <= 2; x++) { all++; var c = q.p + (Vector2)(Quaternion.Euler(0, 0, q.a) * new Vector3(x * (q.size.x / 2 - Edge) / 2.4f, y * (q.size.y / 2 - Edge) / 3.4f)); bool hid = false; for (int i = 1; i < l.Count && !hid; i++) hid = Near(l[i], c, out _) < -4; if (!hid) n++; } return (float)n / all; }
    static bool In(Nom q, Vector2 c) { var o = (Vector2)(Quaternion.Euler(0, 0, -q.a) * (c - q.p)); return Mathf.Abs(o.x) < q.size.x / 2 - Edge && Mathf.Abs(o.y) < q.size.y / 2 - Edge; }

    const float BookK = .90f, LeafW = 792; static readonly int[] Sunseo = { 1, 2, 3, 4, 5, 13, 11, 6, 10, 7, 12, 8 }; const int Stuck = 3;      // 쪽 차례. Stuck번째 장은 다음 장이랑 붙어 있음
    static readonly string[] Heu = { "상자", "햇빛", "가지그늘", "상자흐림", "옛표지", "먼지", "옛공책", "옛빈", "손끝", "점", "테두리", "잎앞", "잎뒤", "깨끗1", "깨끗장1", "되감1", "되감장1", "얼음칸", "색칠" };

    // how: 비우면 상자부터 끝까지(말은 대본에서 같이 흐름), "끝"은 다 될 때까지 기다림, "뒤"는 마지막 쪽을 펼친 데서, "덮기"는 까맣게 하고 치움
    IEnumerator Sangja(string how)
    {
        if (how != "끝") how_ = how;
        if (how == "끝") { while (duji) yield return null; yield break; }
        if (how == "덮기") { yield return Fade(true, .7f); PanOff(); yield break; }
        if (how == "뒤") { yield return Load_(new[] { "상자흐림", "옛공책", "옛9", "옛장9", "가지그늘", "테두리", "손끝", "점" }); Open_(); black = false; Bg("상자흐림"); book = Book(); book.r.anchoredPosition = new Vector2(0, 8); book.Show("옛9", "옛장9"); Over(); Ring(new Vector2(300, -120)); ui.DarkCut(true); yield return ui.Dark(false, .9f); StartCoroutine(Dwijang()); yield break; }
        var l = new List<string>(Heu); foreach (var d in Noms) l.Insert(3, "상_" + d.n); StartCoroutine(Load_(l)); duji = true; ready = false; while (!pics.ContainsKey("상자흐림")) yield return null; StartCoroutine(Duji());
    }
    void Open_() { PanMake(); desk = true; gust = gustTo = 0; }
    RawImage Bg(string n) { var h = ui.Half; float w = Mathf.Max(1920, h.x * 2) * 1.03f; return Img(n, Vector2.zero, new Vector2(w, w * 9 / 16)); }
    // 책 위로 지나가는 그림자랑 화면 가장자리 그늘
    void Over() { var h = ui.Half; dimM = Jm(); dimM.SetTexture("_Mask", Pi("가지그늘")); dimM.SetFloat("_MaskA", 1); dimM.SetFloat("_Dim", 1); dimM.SetVector("_By", new Vector4(.95f, .85f, .02f, .10f)); var d = Raw_("그림자", Texture2D.whiteTexture, pan, Vector2.zero, h * 2.06f); d.material = dimM; d.color = new Color(.16f, .09f, .05f, .30f); Img("테두리", Vector2.zero, h * 2.04f); }

    IEnumerator Duji()
    {
        bool did = bom = PlayerPrefs.GetInt(Ki("상자봄"), 0) == 1; Open_(); black = false; var view = new GameObject("상자 속", typeof(RectTransform)).GetComponent<RectTransform>(); view.SetParent(pan, false); view.localScale = Vector3.one * 1.015f; Img("상자", Vector2.zero, new Vector2(1920, 1080), view); if (ui.Half.x > 975) view.localScale = Vector3.one * (ui.Half.x * 1.015f / 960);
        var l = new List<Nom>(); foreach (var d in Noms) { var t = Pi("상_" + d.n); if (!t) continue; var size = new Vector2(t.width, t.height) * (CmPx / 30); var q = new Nom { n = d.n, snd = d.snd, p = new Vector2(d.x, d.y), a = d.a, light = d.light, size = size, r = Img("상_" + d.n, new Vector2(d.x, d.y), size, view) }; float w = size.x / 2 - Edge, h = size.y / 2 - Edge; q.rad = Mathf.Min(w, h); q.half = Mathf.Max(0, h - q.rad); if (w > h) q.half = 0; l.Add(q); }
        var sun = Img("햇빛", Vector2.zero, new Vector2(1920, 1080), view); sunM = Jm(); sunM.SetTexture("_Mask", Pi("가지그늘")); sunM.SetFloat("_MaskA", 1); sunM.SetFloat("_Add", 1); sunM.SetFloat("_Src", 1); sunM.SetFloat("_Dst", 1); sunM.SetVector("_By", new Vector4(.91f, .91f, .02f, .06f)); sun.material = sunM; Img("테두리", Vector2.zero, ui.Half * 2.04f); for (int i = 0; i < 22; i++) Puff(new Vector2(Random.Range(-900, 900), Random.Range(-500, 500)), Vector2.zero, Random.Range(4, 10), Random.Range(5, 11), Random.Range(.25f, .6f), true); foreach (var m in motes) m.t = Random.value * m.life;
        Ring(new Vector2(-380, -330)); amb = new GameObject("방 소리").AddComponent<AudioSource>(); amb.clip = Resources.Load<AudioClip>("jari/jip"); amb.loop = true; amb.volume = 0; amb.Play(); ui.keysAt = new Vector2(did ? 560 : 640, 34); ui.Keys(did ? new[] { "마우스", "뒤지기", "Q", "건너뛰기" } : new[] { "마우스", "뒤지기" }); ui.Melt(); StartCoroutine(ui.Dark(false, bot && fast ? .1f : 1.5f));
        // 뒤지기. 드러난 걸 누르거나 E
        float t0 = 0, see = 0, hot = 0, bt = 0; bool told = false; int bi = 0; var way = new[] { new Vector2(-60, 200), new Vector2(380, 150), new Vector2(-240, -40), new Vector2(330, -200), new Vector2(-80, -120), new Vector2(300, 60), new Vector2(60, -260), new Vector2(140, -40) }; quit = false;
        while (true)
        {
            float dt = Mathf.Clamp(Real.Dt, 0, .05f); if (dt <= 0) { yield return null; continue; } t0 += dt; if (bot) { bt += dt; var to = bi < way.Length ? way[bi] : l[0].p; Bot_(to, 1500, bi >= way.Length && (cur - to).magnitude < 30 && (int)(bt * 6) % 2 == 0); if (bi < way.Length && (cur - to).magnitude < 14) bi++; }
            var d = Point(dt); Heti(l, d, dt); Sway(dt); Motes(dt); amb.volume = Mathf.MoveTowards(amb.volume, .16f, dt * .1f); view.anchoredPosition = -cur * .012f; foreach (var q in l) { q.r.rectTransform.anchoredPosition = q.p; q.r.rectTransform.localRotation = Quaternion.Euler(0, 0, q.a); }
            bool top = In(l[0], cur - view.anchoredPosition); for (int i = 1; i < l.Count && top; i++) top = Near(l[i], cur, out _) > 0; see = Bom(l); if (!told && (see > .5f || t0 > 16)) { told = true; ui.Keys(did ? new[] { "E", "꺼내기", "Q", "건너뛰기" } : new[] { "E", "꺼내기" }); } hot = Mathf.MoveTowards(hot, top ? 1 : told ? .35f + .35f * Mathf.Sin(t0 * 4) : 0, dt * 5); l[0].r.rectTransform.localScale = Vector3.one * (1 + .035f * hot); if (ring) ring.GetComponent<RawImage>().color = Color.Lerp(new Color(1, 1, 1, .82f), new Color(1, .87f, .36f, 1), top ? 1 : 0);
            if (t0 > .8f && (top && Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame || Pad.Use && (told || top) || bot && t0 > (fast ? 2.2f : 14))) break; if (Sk) { quit = true; break; } yield return null;
        }
        if (quit) { yield return Quit_(); yield break; }
        PlayerPrefs.SetInt(Ki("상자봄"), 1); yield return Kkeonae(l, view);
    }
    bool quit; bool Sk => bom && Pad.Again; IEnumerator Quit_() { malN++; ui.Keys(); yield return Fade(true, .5f); PanOff(); duji = false; }

    // ── 꺼내서 먼지 털기 ──
    IEnumerator Kkeonae(List<Nom> l, RectTransform view)
    {
        ui.Keys(); Sfx.Play(ear, "rustle", .5f, .8f); Sfx.Play(ear, "scrape", .16f, 1.2f); var q0 = l[0]; var blur = Bg("상자흐림"); blur.transform.SetSiblingIndex(view.GetSiblingIndex() + 1); blur.color = new Color(1, 1, 1, 0); book = Book(); book.r.localScale = Vector3.one * BookK; var cover = Img("옛표지", new Vector2(404, 0), new Vector2(844, 1015), book.r); var dust = Img("먼지", new Vector2(404, 0), new Vector2(844, 1015), book.r); int mw = 140, mh = 168; var mt = new Texture2D(mw, mh, TextureFormat.R8, false) { wrapMode = TextureWrapMode.Clamp }; var mk = new byte[mw * mh]; for (int i = 0; i < mk.Length; i++) mk[i] = 255; mt.LoadRawTextureData(mk); mt.Apply(false); var dm = Jm(); dm.SetTexture("_Mask", mt); dm.SetFloat("_MaskA", 1); dust.material = dm; Over(); book.Base(false);
        // 밑에서 스르르 빠져나옴. 위에 있던 건 옆으로 밀려남
        foreach (var q in l) if (q != q0) { var o = q.p - q0.p; q.v += o.normalized * 620; q.w += Random.Range(-90, 90); } float k0 = 385f / 808 * view.localScale.x, sec = bot && fast ? .15f : .75f; var from = q0.p + view.anchoredPosition; float a0 = q0.a; q0.r.enabled = false; var rest = new Vector2(-404 * BookK, 6); for (float t = 0; t < sec; t += Real.Dt)
        {
            float dt = Mathf.Clamp(Real.Dt, 0, .05f), u = Mathf.Clamp01(t / sec), e = 1 - Mathf.Pow(1 - u, 3), k = Mathf.Lerp(k0, BookK, e); var rot = Quaternion.Euler(0, 0, a0 * (1 - e)); var mid = Vector2.Lerp(from, new Vector2(0, 6), e) + Vector2.up * 60 * Mathf.Sin(e * Mathf.PI); book.r.localScale = Vector3.one * k; book.r.localRotation = rot; book.r.anchoredPosition = mid - (Vector2)(rot * new Vector3(404 * k, 0)); blur.color = new Color(1, 1, 1, Mathf.SmoothStep(0, 1, u * 1.3f)); Heti(l, Vector2.zero, Mathf.Max(dt, 1e-3f)); foreach (var q in l) { q.r.rectTransform.anchoredPosition = q.p; q.r.rectTransform.localRotation = Quaternion.Euler(0, 0, q.a); } Point(dt); Sway(dt); Motes(dt); yield return null;
        }
        book.r.localScale = Vector3.one * BookK; book.r.localRotation = Quaternion.identity; book.r.anchoredPosition = rest; blur.color = Color.white; Destroy(view.gameObject); sunM = null; StartCoroutine(Mal_("표지", .3f)); StartCoroutine(Mirri()); ui.Keys(bom ? new[] { "마우스", "먼지 털기", "Q", "건너뛰기" } : new[] { "마우스", "먼지 털기" });
        // 손끝으로 쓴 데만 닦임. 반쯤 닦으면 나머지는 후 불어 버림
        float left_ = mk.Length * 255f, all = left_, snd = 0, t1 = 0; int leg = 0; while (left_ > all * .56f)
        {
            float dt = Mathf.Clamp(Real.Dt, 0, .05f); if (dt <= 0) { yield return null; continue; } t1 += dt; if (bot) { var to = new Vector2(leg % 2 == 0 ? -300 : 300, 380 - leg * 110); Bot_(to, 2200); if ((cur - to).magnitude < 16) leg++; if (leg > 7) leg = 0; } var was = cur; var d = Point(dt); Sway(dt); Motes(dt); snd -= dt; bool wiped = false; int st = Mathf.Max(1, Mathf.CeilToInt(d.magnitude / 14)); if (d.sqrMagnitude > 1) for (int s = 1; s <= st; s++)
            {
                var c = (Vector2.Lerp(was, cur, (float)s / st) - book.r.anchoredPosition) / BookK; float cx = c.x / 844 * mw + (.5f - 404f / 844) * mw, cy = (c.y / 1015 + .5f) * mh, r = 74f / 844 * mw / BookK; for (int y = Mathf.Max(0, (int)(cy - r)); y <= Mathf.Min(mh - 1, (int)(cy + r)); y++) for (int x = Mathf.Max(0, (int)(cx - r)); x <= Mathf.Min(mw - 1, (int)(cx + r)); x++) { float f = 1 - Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / r; if (f <= 0) continue; int i = y * mw + x, n = Mathf.Max(0, mk[i] - (int)(Mathf.Min(1, f * 1.8f) * 88)); left_ -= mk[i] - n; if (mk[i] != n) wiped = true; mk[i] = (byte)n; }
            }
            if (wiped) { mt.LoadRawTextureData(mk); mt.Apply(false); if (snd < 0) { snd = Random.Range(.09f, .16f); Sfx.Play(ear, "sabak", .10f, Random.Range(.8f, 1.15f)); } for (int i = 0; i < 2; i++) Puff(cur + Random.insideUnitCircle * 46, d / dt * .10f + Random.insideUnitCircle * 60, Random.Range(10, 30), Random.Range(.5f, 1.1f), Random.Range(.12f, .34f)); }
            if (t1 > .6f && Pad.Use || t1 > (bot && fast ? .4f : 14)) break; if (Sk) { yield return Quit_(); yield break; } yield return null;
        }
        ui.Keys(); Sfx.Play(ear, "blow", .42f, .9f); for (int i = 0; i < 46; i++) Puff(new Vector2(Random.Range(-340, 340), Random.Range(-420, 420)), new Vector2(Random.Range(200, 900), Random.Range(-160, 260)), Random.Range(12, 46), Random.Range(.5f, 1.2f), Random.Range(.10f, .30f)); for (float t = 0; t < .5f; t += Real.Dt) { float dt = Mathf.Clamp(Real.Dt, 0, .05f); dust.color = new Color(1, 1, 1, 1 - t / .5f); dust.rectTransform.anchoredPosition = new Vector2(404 + 60 * t, 0); Point(dt); Sway(dt); Motes(dt); yield return null; } Destroy(dust.gameObject); Destroy(mt);
        yield return Pyeo(cover, rest);
    }
    // 다음 장면을 미리 읽어 둠. 그림을 다 읽은 다음이어야 안 막힘
    IEnumerator Mirri() { var l = new List<string>(); foreach (var n in Sunseo) { l.Add("옛" + n); l.Add("옛장" + n); } l.Add("옛9"); yield return Load_(l); foreach (var n in Heu) while (!pics.ContainsKey(n)) yield return null; ready = true; }

    // ── 펼친 공책 ──
    class Leaf_ { public int k; public Jang f, b, s; public float u, v; public bool back, held, lump; public void Set(float to) { u = to; f.Set(u, back); b.Set(u, back); s.Set(u, back); } }
    class Chaek_
    {
        readonly Iyagi i; public readonly RectTransform r; readonly RawImage baseL, baseR; public readonly RawImage L, R; readonly RectTransform fly; public readonly List<Leaf_> go = new List<Leaf_>(); public int at; public Chaek_(Iyagi i)
        {
            this.i = i; r = new GameObject("공책", typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(i.pan, false); var t = i.Pi("옛공책"); baseL = i.Img("옛공책", new Vector2(-430, 0), new Vector2(860, 1040), r); baseL.uvRect = new Rect(0, 0, .5f, 1); baseR = i.Img("옛공책", new Vector2(430, 0), new Vector2(860, 1040), r); baseR.uvRect = new Rect(.5f, 0, .5f, 1); L = Raw_("왼쪽", null, r, new Vector2(-PageW / 2 - 12, 0), new Vector2(PageW, PageH)); R = Raw_("오른쪽", null, r, new Vector2(PageW / 2 + 12, 0), new Vector2(PageW, PageH)); L.enabled = R.enabled = false; fly = new GameObject("넘어가는 장", typeof(RectTransform)).GetComponent<RectTransform>(); fly.SetParent(r, false);
        }
        public void Base(bool left) { baseL.enabled = left; }
        public void Show(string l, string rr) { if (l != null) { L.texture = i.Pi(l); L.enabled = true; } if (rr != null) { R.texture = i.Pi(rr); R.enabled = true; } }
        public static string Ln(int k) => "옛" + Sunseo[k]; public static string Rn(int k) => "옛장" + (k < Sunseo.Length ? Sunseo[k] : 9);
        public Leaf_ Lift(int k, bool back, string f = null, string b = null, float w = LeafW, float h = PageH)
        {
            var q = new Leaf_ { k = k, back = back, u = back ? 1 : 0 }; f = f ?? (k == 0 ? "잎앞" : Rn(k)); b = b ?? (k == 0 ? "잎뒤" : k + 1 < Sunseo.Length ? Ln(k + 1) : "옛9"); q.s = Jang.Make("그늘", fly, null, 2, w, h); q.f = Jang.Make("앞", fly, i.Pi(f), 0, w, h); q.b = Jang.Make("뒤", fly, i.Pi(b), 1, w, h); q.f.u = q.b.u = q.s.u = q.u; q.f.rev = q.b.rev = q.s.rev = back; go.Add(q); Sort(); return q;
        }
        // 곧추선 장이 제일 위에
        public void Sort() { go.Sort((a, b) => Mathf.Abs(b.u - .5f).CompareTo(Mathf.Abs(a.u - .5f))); foreach (var q in go) q.s.transform.SetAsLastSibling(); foreach (var q in go) { q.f.transform.SetAsLastSibling(); q.b.transform.SetAsLastSibling(); } }
        public void Drop(Leaf_ q) { go.Remove(q); Object.Destroy(q.f.gameObject); Object.Destroy(q.b.gameObject); Object.Destroy(q.s.gameObject); }
    }
    Chaek_ book; Chaek_ Book() => new Chaek_(this);
    void Life(float dt) { Point(dt); Sway(dt); Motes(dt); }

    // 표지를 넘겨서 폄
    IEnumerator Pyeo(RawImage cover, Vector2 rest)
    {
        while (!pics.ContainsKey("옛2")) { Life(Mathf.Clamp(Real.Dt, 0, .05f)); yield return null; } float sec = bot && fast ? .3f : 1.05f; yield return Beat(bot && fast ? .05f : .35f); Sfx.Play(ear, "creak", .10f, 1.5f); Sfx.Play(ear, "flap", .5f, .7f); cover.enabled = false; book.Show(null, "옛빈"); var c = book.Lift(-1, false, "옛표지", "옛빈", 826, 1015); Leaf_ p = null; for (float t = 0; t < sec + .28f; t += Real.Dt)
        {
            float dt = Mathf.Clamp(Real.Dt, 0, .05f), u = Mathf.Clamp01(t / sec); c.Set(u); if (t > .26f && p == null) { p = book.Lift(-2, false, "옛빈", Chaek_.Ln(0)); book.Show(null, Chaek_.Rn(0)); Sfx.Play(ear, "flap", .4f, 1.1f); } if (p != null) p.Set(Mathf.Clamp01((t - .26f) / sec)); if (u >= 1) book.Base(true); book.Sort(); float e = Mathf.SmoothStep(0, 1, t / sec); book.r.anchoredPosition = Vector2.Lerp(rest, new Vector2(0, 8), e); Life(dt); yield return null;
        }
        book.Base(true); book.r.anchoredPosition = new Vector2(0, 8); book.Drop(c); if (p != null) book.Drop(p); book.Show(Chaek_.Ln(0), Chaek_.Rn(0)); yield return Ilkgi();
    }
    IEnumerator Beat(float sec) { for (float t = 0; t < sec; t += Real.Dt) { Life(Mathf.Clamp(Real.Dt, 0, .05f)); yield return null; } }

    // 읽기. 잡아서 끌면 손 따라 넘어가고, 누르기만 하면 혼자 넘어감. E나 D로 다음, A로 앞. 누르고 있으면 주르륵
    IEnumerator Ilkgi()
    {
        var b = book; int last = Sunseo.Length - 1, tries = 0; float stay = 0, hold = 0, pull = 0, bt = 0, side0 = 0, end = 0, peek = 0; bool peeled = false; var said_ = new HashSet<int>(); Leaf_ grab = null, rider = null, idle = null; Vector2 g0 = default; float gT = 0; const float Lim = .235f; int dragT = 0; ui.keysAt = new Vector2(690, 26); string[] ks = bom ? new[] { "E", "넘기기", "A", "앞 장", "Q", "건너뛰기" } : new[] { "E", "넘기기", "A", "앞 장" }; ui.Keys(ks);
        void Say_() { if (said_.Add(Sunseo[b.at])) StartCoroutine(Mal_("쪽 " + Sunseo[b.at], .1f)); }
        void Flap(float v = .4f) => Sfx.Play(ear, "flap", v * Random.Range(.8f, 1), Random.Range(.92f, 1.18f));
        while (true)
        {
            float dt = Mathf.Clamp(Real.Dt, 0, .05f); if (dt <= 0) { yield return null; continue; } if (ready && early == null) early = SceneManagerEarly(); if (Sk) { yield return Quit_(); yield break; } var ms = Pad.Ms; bool down = ms != null && ms.leftButton.wasPressedThisFrame, on = ms != null && ms.leftButton.isPressed; float mx = Pad.Move.x; bool next = Pad.Use || mx > .5f && side0 <= .5f, prev = mx < -.5f && side0 >= -.5f; side0 = mx; hold = Pad.Kb != null && (Pad.Kb.eKey.isPressed || Pad.Kb.dKey.isPressed) ? hold + dt : 0; if (hold > .55f) { hold = .43f; next = true; }
            if (bot && son && !fast) { bt += dt; float a = bt - 1.4f; bool hold_ = a > .25f && a < 1.05f; Bot_(a < .3f ? new Vector2(590, -150) : a < 1.05f ? new Vector2(-460, -60) : new Vector2(480, -140), a < .3f ? 2600 : 2300, hold_); if (a > 1.7f) { bt = 0; dragT++; } }
            else if (bot) { bt += dt; if (bt > (fast ? .12f : b.at == Stuck && !peeled ? .8f : 2.6f)) { bt = 0; E_(true); } else E_(false); if (!fast) Bot_(new Vector2(420 + 60 * Mathf.Sin(bt * 2), -120 + 40 * Mathf.Cos(bt * 3)), 600); }
            var was = cur; Life(dt);
            // 잡기. 살짝 들려 있던 장은 넘기기 시작하면 치우고 새로 듦
            float u0 = 0; if (idle != null && (next || prev || down && Mathf.Abs(cur.x) > 30)) { u0 = idle.u; b.Drop(idle); idle = null; b.Show(null, Chaek_.Rn(b.at)); } int fwd = 0; foreach (var q in b.go) if (!q.back && !q.lump && q != idle) fwd++; int top = b.at + fwd; bool rev = b.go.Exists(q => q.back);
            if (down && !rev) { if (cur.x > 30 && grab == null) { g0 = cur; gT = 0; next = true; } else if (cur.x < -30) prev = true; }
            if (next && grab == null && !rev && rider == null)
            {
                if (top < last) { bool stick = top == Stuck && !peeled; if (!stick || fwd == 0) { var q = b.Lift(top, false); q.Set(u0); if (down) { q.held = true; grab = q; } b.Show(null, Chaek_.Rn(top + 1)); if (stick) { rider = b.Lift(top + 1, false); rider.lump = true; b.Show(null, Chaek_.Rn(top + 2)); pull = 0; grab = q; q.held = down; ui.Keys("E", "떼기"); } Flap(); stay = 0; malN++; } }
                else if (fwd == 0 && tries < 3) { var q = b.Lift(last, false); q.Set(u0); b.Show(null, "옛빈"); q.lump = true; rider = q; pull = 0; grab = q; q.held = down; tries++; Sfx.Play(ear, "creak", .08f, 1.4f); }
            }
            else if (next && rider != null) { pull += 250; Sfx.Play(ear, "jjuk", .14f, Random.Range(.8f, 1)); }
            if (prev && fwd == 0 && rider == null && grab == null && b.at > 0 && !b.go.Exists(q => q.back && q.u > .55f)) { int k = b.at - 1; foreach (var q in b.go) if (q.back) k = Mathf.Min(k, q.k - 1); if (k >= 0) { b.Lift(k, true); b.Show(Chaek_.Ln(k), null); Flap(); stay = 0; malN++; } }
            // 끌기. 붙은 데는 조금 들리다 말고 버팀
            if (grab != null)
            {
                gT += dt; float du = (g0.x - cur.x) / (g0.x + LeafW * BookK * .9f); if (rider == null) { if (!on || !grab.held) { bool click = gT < .22f && (cur - g0).magnitude < 26; grab.held = false; grab.v = click || grab.u > .30f || curV.x < -900 ? 1 : -1; grab = null; } else grab.Set(Mathf.Lerp(grab.u, Mathf.Clamp01(du), 1 - Mathf.Exp(-24 * dt))); }
                else
                {
                    if (grab.held && !on) grab.held = false; float lim = grab.lump ? .15f : Lim, want; if (grab.held) { pull = Mathf.Max(0, (du - lim * .8f) * 1500); want = Mathf.Clamp01(du); } else { pull -= dt * 160; want = lim * .9f; } float hard = lim + (grab.lump ? .035f : .10f) * (1 - Mathf.Exp(-pull / 300)) + (pull > 20 ? .004f * Mathf.Sin(Real.Now * 46) : 0); grab.Set(Mathf.Lerp(grab.u, Mathf.Min(want, hard), 1 - Mathf.Exp(-14 * dt))); if (grab.u > lim * .82f && rider != grab && said_.Add(-1)) { Sfx.Play(ear, "jjeok", .16f, .7f); StartCoroutine(Mal_("붙음")); } if (rider != grab) rider.Set(Mathf.Min(grab.u * .94f, lim));
                    if (!grab.lump && pull > 560) { peeled = true; Sfx.Play(ear, "jjeok", .5f, .82f); Sfx.Play(ear, "rip", .22f, .8f); for (int i = 0; i < 9; i++) Puff(new Vector2(Random.Range(60, 460), Random.Range(-200, 220)), Random.insideUnitCircle * 220, Random.Range(5, 13), Random.Range(.5f, .9f), .7f); grab.v = 1; grab.held = false; rider.v = -1; rider = null; grab = null; ui.Keys(ks); }
                    else if (grab.lump && (pull > 420 || !grab.held && gT > .7f && pull < 60)) { Sfx.Play(ear, "teok", .22f, .8f); grab.v = -1.4f; grab.held = false; rider = null; grab = null; StartCoroutine(Mal_(tries == 1 ? "안떨어짐" : "안떨어짐2")); end = 0; }
                    else if (!grab.lump && !grab.held && pull < -40 && gT > 3) pull = 0;
                }
            }
            // 놓은 장이 마저 가거나 돌아옴
            for (int i = b.go.Count - 1; i >= 0; i--)
            {
                if (i >= b.go.Count) continue; var q = b.go[i]; if (q == grab || q == rider || q == idle) continue; if (q.v == 0) q.v = q.back ? -1 : 1; q.Set(Mathf.Clamp01(q.u + q.v * dt / (hold > 0 || fast && bot ? .36f : .62f))); if (q.v > 0 && q.u >= 1) { b.at = q.k + 1; b.Show(Chaek_.Ln(b.at), null); b.Drop(q); Sfx.Play(ear, "sarak", .10f, .7f); stay = 0; if (bot) bt = Mathf.Min(bt, 0); } else if (q.v < 0 && q.u <= 0) { if (q.back) b.at = q.k; b.Show(null, Chaek_.Rn(q.lump && q.k == last ? last : q.k)); b.Drop(q); if (q.back) stay = 0; }
            }
            b.Sort();
            // 가만있으면 손 있는 쪽 종이 끝이 살짝 들림
            if (b.go.Count == 0 || b.go.Count == 1 && idle != null) { stay += dt; if (stay > .55f) Say_(); float want = cur.x > 330 && b.at < last ? .030f + .040f * Mathf.Clamp01((cur.x - 330) / 420) : 0; peek = Mathf.Lerp(peek, want, 1 - Mathf.Exp(-7 * dt)); if (peek > .004f) { if (idle == null) { idle = b.Lift(b.at, false); b.Show(null, Chaek_.Rn(b.at + 1)); } idle.Set(peek); } else if (idle != null) { b.Drop(idle); idle = null; b.Show(null, Chaek_.Rn(b.at)); } } else { stay = 0; peek = 0; }
            if (b.at == last && b.go.Count == 0) { end += dt; if (tries >= 2 && end > 1.5f || tries >= 1 && end > 3.4f || end > 11) break; } yield return null;
        }
        if (bot) E_(false); ui.Keys(); if (idle != null) b.Drop(idle); yield return Baram();
    }
    AsyncOperation SceneManagerEarly() { if (IyTest_) { ready = false; return null; } var q = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Nol"); q.allowSceneActivation = false; return q; }

    // ── 바람 ── 장이 저절로 거꾸로 넘어감. 갈수록 빨라짐
    IEnumerator Baram()
    {
        var b = book; malN++; gustTo = 1; Sfx.Play(ear, "gust", .55f, .8f); if (ring) ring.gameObject.SetActive(false); int k = b.at - 1; bool q_ = bot && fast; var f = b.Lift(k, true); b.Show(Chaek_.Ln(k), null); for (float t = 0; t < (q_ ? .1f : .85f); t += Real.Dt) { float dt = Mathf.Clamp(Real.Dt, 0, .05f); f.Set(1 - (.05f + .055f * Mathf.Sin(t * 17) * Mathf.Clamp01(t * 2) + .05f * t)); Life(dt); if (Random.value < dt * 24) Leafy(); yield return null; }
        float gap = .30f, wait = gap, sp = 1 / .60f; k--; while (b.go.Count > 0)
        {
            float dt = Mathf.Clamp(Real.Dt, 0, .05f) * (q_ ? 3 : 1); wait -= dt; if (k >= 0 && wait <= 0) { b.Lift(k, true); b.Show(Chaek_.Ln(k), null); k--; gap = Mathf.Max(.075f, gap * .80f); wait = gap; sp = Mathf.Min(1 / .30f, sp * 1.10f); Sfx.Play(ear, "flap", Random.Range(.26f, .42f), Random.Range(.95f, 1.4f)); }
            for (int i = b.go.Count - 1; i >= 0; i--) { var q = b.go[i]; q.Set(Mathf.Clamp01(q.u - dt * sp)); if (q.u <= 0) { b.at = q.k; b.Show(null, Chaek_.Rn(q.k)); b.Drop(q); } } b.Sort(); Life(dt); if (Random.value < dt * 30) Leafy(); yield return null;
        }
        gustTo = .12f; yield return Saero();
    }
    void Leafy() => Puff(new Vector2(Random.Range(200, 1000), Random.Range(-500, 300)), new Vector2(-Random.Range(500, 1100), Random.Range(-60, 260)), Random.Range(4, 11), Random.Range(.6f, 1.3f), Random.Range(.3f, .7f));

    // ── 새것으로 ── 첫 장이 도로 말짱해지고, 그림 한 칸으로 다가감
    static readonly Vector2 KanAt = new Vector2(-PageW / 2 - 12 + 404 - PageW / 2, PageH / 2 - 726); const float KanW = 104;
    IEnumerator Saero()
    {
        var b = book; bool q_ = bot && fast; StartCoroutine(Far("nol", 16)); yield return Beat(q_ ? .05f : .9f); var talk = StartCoroutine(Mal_("밖")); yield return Beat(q_ ? .05f : 1.6f);
        var pl = Img("깨끗1", b.L.rectTransform.anchoredPosition, new Vector2(PageW, PageH), b.r); var pr = Img("깨끗장1", b.R.rectTransform.anchoredPosition, new Vector2(PageW, PageH), b.r); pl.material = Jm(Pi("되감1"), .10f); pr.material = Jm(Pi("되감장1"), .10f); void T(float t) { pl.material.SetFloat("_T", t); pr.material.SetFloat("_T", t); } T(0); Sfx.Play(ear, "soom", .22f, .7f); float sec = q_ ? .3f : 2.9f; for (float t = 0; t < sec; t += Real.Dt) { float u = t / sec; T(u * u * (3 - 2 * u)); if (amb) amb.volume = .16f * (1 - u); Life(Mathf.Clamp(Real.Dt, 0, .05f)); yield return null; } T(1); yield return Beat(q_ ? .05f : .5f);
        // 다가가기. 가까워지면 큰 그림으로 바꿔 끼움
        var big = Img("얼음칸", KanAt, new Vector2(KanW, KanW * 9 / 16), b.r); big.color = new Color(1, 1, 1, 0); float end = Mathf.Max(1920, ui.Half.x * 2) / KanW, s0 = b.r.localScale.x; var p0 = b.r.anchoredPosition + KanAt * s0; sec = q_ ? .3f : 2.1f; Sfx.Play(ear, "hwik", .12f, .5f); for (float t = 0; t < sec; t += Real.Dt) { float u = Mathf.Clamp01(t / sec), e = u * u * (3 - 2 * u), s = Mathf.Exp(Mathf.Lerp(Mathf.Log(s0), Mathf.Log(end), e * (.5f + .5f * u))); b.r.localScale = Vector3.one * s; b.r.anchoredPosition = p0 * (1 - Mathf.SmoothStep(0, 1, u * 1.35f)) - KanAt * s; big.color = new Color(1, 1, 1, Mathf.Clamp01((s - 3.2f) / 5)); if (u > .5f && cv_ord < 40) Lay_(40); Life(Mathf.Clamp(Real.Dt, 0, .05f)); yield return null; }
        Lay_(40); malN++; ui.Hush(.1f); foreach (Transform c in pan) Destroy(c.gameObject); motes.Clear(); ring = null; dimM = null; float w = Mathf.Max(1920, ui.Half.x * 2); ice_ = Img("얼음칸", Vector2.zero, new Vector2(w, w * 9 / 16)); duji = false; for (float t = 0; ice_ && !melting; t += Real.Dt) { ice_.rectTransform.localScale = Vector3.one * (1 + .05f * (1 - Mathf.Exp(-t * .35f))); yield return null; }
    }
    int cv_ord => pan ? pan.GetComponent<Canvas>().sortingOrder : 99; void Lay_(int n) { if (pan) pan.GetComponent<Canvas>().sortingOrder = n; } RawImage ice_; bool melting;
    // 그림이 색연필 획 하나씩 지워지면서 진짜 장면이 나옴. 그림이 없으면 그냥 밝아짐
    public IEnumerator Open_(float sec)
    {
        if (!pan || !ice_) { yield return ui.Dark(false, sec); yield break; } ui.DarkCut(false); melting = true; var m = Jm(Pi("색칠"), .045f); m.SetFloat("_Flip", 1); m.SetFloat("_T", 0); ice_.material = m; yield return null; float all = bot && fast ? .3f : 1.9f, snd = 0; for (float t = 0; t < all; t += Real.Dt) { float u = t / all; m.SetFloat("_T", u); snd -= Real.Dt; if (snd < 0 && u < .85f) { snd = Random.Range(.08f, .15f); Sfx.Play(ear, "sarak", Random.Range(.12f, .24f), Random.Range(.7f, 1.0f)); } yield return null; } melting = false; ice_ = null; PanOff();
    }

    // 마지막 쪽을 펼쳐 놓고 있을 때. 다음 장은 안 떨어짐
    IEnumerator Dwijang() { while (desk && pan) { float dt = Mathf.Clamp(Real.Dt, 0, .05f); if (bot && !fast) Bot_(new Vector2(420, -120), 300); Life(dt); yield return null; } }
}
