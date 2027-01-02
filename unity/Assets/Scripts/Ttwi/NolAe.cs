using System.Collections.Generic;
using UnityEngine;

// 놀이터에서 저 혼자 노는 애. 기구를 하나 골라서 걸어가고, 붙어서 한참 놀다가, 내려서 딴 데로 감
// 여기서는 사람이 누르는 것(방향, Shift, Ctrl, Space)만 내놓고 몸은 Ttwigi가 움직임. 놀이터 판이랑 이야기에서 같이 씀
public class NolAe
{
    // 놀거리 하나. who는 하고 있는 애들(같은 기구끼리는 목록을 같이 씀)
    public class Il { public string n, jjok = ""; public int room = 1; public float w = 1; public System.Func<NolAe, Vector3> at; public System.Func<NolAe, float> yaw; public System.Func<NolAe, bool> busy; public System.Func<NolAe, float, (Vector2, bool, bool, bool)?> f; public List<NolAe> who = new List<NolAe>(); public string[] mal; public Gigu.Geune geu; }
    public static readonly List<Il> All = new List<Il>(); public static readonly List<NolAe> aes = new List<NolAe>(); static float malT;
    public Ttwigi t; public Il il; public bool on; public float age, len, r; public System.Func<Vector2, Vector2, Vector2> gil; public System.Action<string> mal; public string pin; public int id; float wait, going, tick, stuck; string was = ""; Vector3 last; bool said;
    public Vector3 At => t.transform.position; static Vector2 F(Vector3 v) => new Vector2(v.x, v.z); static Vector3 G(Vector3 v) => new Vector3(v.x, 0, v.z); static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; static bool Tok(float c, float at) => c >= at && c < at + .12f;
    public static (Vector2, bool, bool, bool) N(Vector3 d = default, bool run = false, bool down = false, bool jump = false) => (F(d), run, down, jump);

    public NolAe(Ttwigi t, System.Func<Vector2, Vector2, Vector2> gil, System.Action<string> mal) { this.t = t; this.gil = gil; this.mal = mal; id = aes.Count; aes.Add(this); wait = Random.Range(.1f, .8f); }
    public void Drop(float w) { if (il != null) { was = il.n; il.who.Remove(this); } il = null; on = false; wait = w; going = 0; said = false; }

    // 이야기에서 시킬 때. sal이면 말하기 좋게 살살, dan은 정글짐에서 앉을 단, naeri는 1 조용히 내려오기 2 뛰어내리기
    public bool sal; public int naeri; static float Dt => Ttwigi.Ppal > 0 ? Ttwigi.Ppal : Time.deltaTime; public void Sijak(Il q, float len, int dan, float r) { Drop(0); il = q; il.who.Add(this); on = said = true; age = 0; this.len = len; lv = dan; up = 0; this.r = r; naeri = 0; }
    public (Vector2, bool, bool, bool) Bot()
    {
        float dt = Dt; tick += dt; if (naeri > 0) return naeri == 2 ? Ttwieo() : Naeryeo(); if (t.Kkungdeong) return N(); if (il == null) { wait -= dt; if (wait > 0) return t.tam != null ? Naeryeo() : N(); if (t.tam != null) return Naeryeo(); Pick(); if (il == null) { wait = 1; return N(); } }
        if (!on)
        {
            if (t.tam != null) return Naeryeo(); going += dt; var to = il.at(this); var d = G(to - At); if (going > 16 || il.busy != null && il.busy(this)) { Drop(.6f); return N(); } stuck = (At - last).magnitude < .25f * dt ? stuck + dt : 0; last = At; if (stuck > 1.2f) { stuck = 0; Drop(.3f); return N(Quaternion.Euler(0, Random.Range(90, 270), 0) * d.normalized * .4f, true); }
            if (d.magnitude < .15f) { on = true; age = 0; r = Random.value; len = up = 0; return N(); } if (d.magnitude < .75f) return N(d.normalized * Mathf.Clamp(d.magnitude * 1.1f, .16f, .45f), true);
            var g = Dolla(F(At), gil(F(At), F(to)), il.geu) - F(At); return N(new Vector3(g.x, 0, g.y).normalized * ((d.magnitude > 3 ? 3.0f : 2.1f) / 4.9f), true);
        }
        age += dt; if (age < .22f) { t.transform.rotation = Quaternion.RotateTowards(t.transform.rotation, Quaternion.Euler(0, il.yaw(this), 0), dt * 700); return N(); }
        if (!said && il.mal != null && age > 2.2f + r * 2) { said = true; if (Time.time > malT && mal != null && Random.value < .7f) { malT = Time.time + 5.5f; var ml = il.n == "그네" && Geu == 2 ? Kko_ : il.n == "구경" && yeop != null && yeop.t.tam is Ttwigi.TamGeune ? Seumu_ : il.mal; mal(ml[Random.Range(0, ml.Length)]); } }
        var q = il.f(this, age - .22f); if (q != null) return q.Value; if (t.tam != null) return Naeryeo(); Drop(t.Hwicheong ? .1f : Random.Range(.4f, 1.8f)); return N();
    }

    // 뛰어내리기. 그네는 앞으로 갈 때, 위에 있으면 바깥으로
    (Vector2, bool, bool, bool) Ttwieo()
    {
        bool c = Mathf.Repeat(tick, .4f) < .12f; switch (t.tam)
        {
            case Ttwigi.TamGeune g: return g.Dol || g.th_ > .20f && g.om_ > .1f ? N(default, false, false, c) : N(Vector3.forward * (g.om_ >= 0 ? 1 : -1)); case Ttwigi.TamWi w: { w.w.Edge(At, out _, out var n); return w.Sitting ? N(default, false, false, c) : N(-n, false, false, c); } case Ttwigi.TamKkok: return N(default, false, false, c);
            case Ttwigi.TamBar b: return N(b.n * (b.om_ >= 0 ? 1 : -1), false, false, b.th_ > .28f && b.om_ > 0 && c); default: return Naeryeo();
        }
    }
    // 지금 있는 데서 땅까지 내려오기
    public (Vector2, bool, bool, bool) Naeryeo()
    {
        bool c = Mathf.Repeat(tick, .5f) < .12f; switch (t.tam)
        {
            case Ttwigi.TamWi w: { float far = w.w.Edge(At, out _, out var n); return N(-n, false, far < .30f && c); }
            case Ttwigi.TamKkok k: return N(-k.Fw); case Ttwigi.TamByeok y: return N(y.y.n); case Ttwigi.TamOlla: case Ttwigi.TamGureugi: case Ttwigi.TamNeom: case Ttwigi.TamNan: case Ttwigi.TamDam: return N(); case Ttwigi.TamTagi: case Ttwigi.TamEop: return N(default, false, false, c); case Ttwigi.TamGeune g: return g.Dol ? N(default, false, false, c) : N(default, false, true); case Ttwigi.TamDeung: case Ttwigi.TamDul: return N(default, false, true); case Ttwigi.TamBong: return N(default, false, true); default: return N(default, false, c);
        }
    }

    void Pick()
    {
        if (All.Count == 0) return; float sum = 0; Il got = null; foreach (var q in All) { if (pin != null ? q.n != pin : q.n == was) continue; if (q.who.Count >= q.room || q.busy != null && q.busy(this)) continue; float w = q.w * (q.n == "뺑뺑이 밀기" && Gigu.baengs.Exists(b => b.on.Count > 0) || q.n is "같이 타기" or "그네 밀기" && !aes.Exists(a => a.t == q.geu.who) ? 5 : 1) / (1 + G(q.at(this) - At).magnitude * .22f); sum += w; if (Random.value * sum < w) got = q; } if (got == null) return; il = got; il.who.Add(this); going = stuck = 0;
    }

    // ── 놀거리 짜기 ── 놀이터가 세워진 다음에 한 번
    public static void Jja(System.Func<bool> meOn = null)
    {
        All.Clear(); aes.Clear(); void Add(Il i) => All.Add(i);
        foreach (var s in Gigu.sals)
        {
            var on = new List<NolAe>(); foreach (int dn in new[] { 1, -1 }) { var f = s.f * dn; Add(new Il { n = "건너기", w = 1.2f, who = on, at = _ => G(s.At(dn > 0 ? 1.5f : s.n - 2.5f)), yaw = _ => Yaw(f), mal = new[] { "나 두 칸씩 간다!", "아 손 까졌어." }, f = (a, c) => c < 1.0f ? N(default, false, false, true) : a.t.tam == null ? null : N(f, false, false, a.r > .5f && c > 1.6f && Mathf.Repeat(c, 1.3f) < .1f) }); }
            Add(new Il { n = "위에 앉기", w = 1.1f, at = _ => G(s.At(4.5f)), yaw = _ => Yaw(s.f), mal = new[] { "야, 여기 올라와 봐. 하나도 안 무서워.", "여기서 우리 집 보인다." }, f = (a, c) => { if (a.len <= 0) a.len = Random.Range(11f, 20f); if (c < .8f) return N(default, false, false, true); if (Tok(c, 1.0f)) return N(default, false, false, true); if (c < 3.4f) return N(); if (c < 3.4f + a.r * 1.3f) return N(s.f * (a.r > .5f ? 1 : -1)); if (Tok(c, 5.0f)) return N(default, false, true); return c > a.len || a.t.tam == null ? null : N(); } });
        }
        // 정글짐. 비어 있는 단까지 올라가서 가장자리에 앉음
        var tier = new List<Gigu.Wi>(); foreach (var w in Gigu.wis) if (w.ax > 0) tier.Add(w);
        if (tier.Count > 0)
        {
            var on = new List<NolAe>(); foreach (var y in Gigu.byeoks) if (y.sal == null && y.o.y < .1f && y.wi != null) Add(new Il { n = "정글짐", jjok = y.n.z > .5f ? "북" : y.n.z < -.5f ? "남" : y.n.x > .5f ? "동" : "서", room = 2, w = .7f, who = on, at = a => G(y.o + y.n * .32f + y.R * ((a.id & 3) * .2f - .3f)), yaw = _ => Yaw(-y.n), mal = new[] { "내가 제일 높다!", "야, 땅 밟으면 죽는 거다.", "여기 쇠 냄새 되게 난다." }, f = (a, c) =>
            {
                if (a.len <= 0) { a.len = Random.Range(12f, 22f); a.lv = Mathf.Min(tier.Count - 1, on.Count > 1 ? Random.Range(0, 3) : Random.Range(0, 4)); } if (c < .3f) return N(default, false, false, c < .15f); if (a.t.tam == null) return null; if (c > a.len) return null; if (a.up > 0) { a.up += Dt; return Tok(a.up, .5f) ? N(default, false, true) : N(); }
                if (a.t.tam is Ttwigi.TamKkok) return N(); if (a.t.tam is Ttwigi.TamWi w && tier.IndexOf(w.w) >= a.lv) { if (w.age > .30f) a.up = .01f; return N(); } return N(-y.n);
            } });
        }
        foreach (var b in Gigu.bars) if (b.wi == null && b.r < .02f) Add(new Il { n = "철봉", w = .8f, at = a => G(b.At(b.Len / 2) - b.N * .30f), yaw = _ => Yaw(b.N), mal = new[] { "나 거꾸로도 할 줄 알아.", "손에서 쇠 냄새 난다." }, f = (a, c) =>
        {
            if (a.len <= 0) a.len = Random.Range(4f, 9f); if (c < .5f) return N(default, false, false, true); if (a.t.tam is not Ttwigi.TamBar q) return null; if (c > a.len + 3) return null; if (c < 1 || a.r < .25f && c < a.len) return N(); if (c > a.len && q.th_ > .28f && q.om_ > 0) return N(b.N, false, false, true); return N(b.N * (q.om_ >= 0 ? 1 : -1));
        } });
        foreach (var b in Gigu.bongs) { var on = new List<NolAe>(); foreach (float s in new[] { -1f, 1f }) Add(new Il { n = "봉", w = .5f, who = on, at = _ => G(b.at) + Vector3.forward * (.43f * s), yaw = _ => s < 0 ? 0 : 180, mal = new[] { "내가 먼저 꼭대기 찍는다!", "아, 미끄러워." }, f = (a, c) => { if (a.len <= 0) a.len = Random.Range(3.2f, 6.2f); return c < .3f ? N(default, false, false, c < .15f) : a.t.tam is not Ttwigi.TamBong ? null : c < a.len ? N(Vector3.forward * -s) : N(default, false, true); } }); }
        foreach (float d in new[] { 1f, -1f }) foreach (var g in Gigu.geunes)
        {
            var F_ = Vector3.forward * d; string jj = d > 0 ? "북" : "남", ap = d > 0 ? "남" : "북"; float yw = d > 0 ? 0 : 180; bool Tan(NolAe a) => g.who && g.who != a.t && !g.duo && !g.mil && g.who.tam is Ttwigi.TamGeune q && q.s == d && !q.Dol;
            // 그네. 앉아서, 서서, 줄 꼬아서, 같이 탈 애를 기다리면서
            Add(new Il { n = "그네", geu = g, jjok = jj, w = d > 0 ? 1.4f : .5f, busy = a => g.who && g.who != a.t, at = _ => G(g.at) - F_ * .36f, yaw = _ => yw, mal = new[] { "나 봐! 이제 하늘 닿는다!", "야, 내려올 때 배 간지러.", "이거 타고 신발 던지기 할래?" }, f = (a, c) =>
            {
                if (a.len <= 0) a.len = Random.Range(10f, 18f); if (c < .3f) return N(default, false, false, c < .15f); if (a.t.tam is not Ttwigi.TamGeune q) return null; int k = a.Geu; bool duo = g.duo; float s = c < .9f ? 0 : q.om_ >= 0 ? 1 : -1; a.gida = k == 3 && !duo && c < 11; if (!a.sal && !duo && !g.mil && c > 1.3f && Time.time > a.buT && (a.gida || k == 0 && a.r < .18f && c < 8)) { a.buT = Time.time + 2.6f; a.Bureu(a.gida ? "같이 타기" : "그네 밀기", g); }
                if (k == 2) { float tw = 3.6f + 3 * a.r, u = c - .8f; if (a.sal) u = Mathf.Repeat(u, tw + 9); else if (u > tw + 5) return null; return u < 0 || u > tw ? N() : (new Vector2((a.id & 1) == 0 ? 1 : -1, 0), false, false, false); }
                if (a.gida && Mathf.Abs(q.th_) > .06f || Time.time - g.seul < .2f) s = 0; if (c > a.len && !duo) { if (a.r >= .6f) return null; if (q.th_ > .26f && q.om_ > 0) return N(default, false, false, true); } if (a.sal && Mathf.Abs(q.th_) > .20f + .12f * a.r) s = 0; return N(Vector3.forward * s, k == 1 && c > 2 && !q.seo && Mathf.Repeat(c, .4f) < .2f);
            } });
            Add(new Il { n = "같이 타기", geu = g, jjok = ap, w = 2.2f, busy = a => !(Tan(a) && g.Amp < .34f && Gidar(g.who)), at = _ => G(g.at) + F_ * .72f, yaw = _ => yw + 180, mal = new[] { "내가 서서 구를게. 넌 꽉 잡고만 있어.", "이번엔 내가 설 거야. 너 아까 섰잖아.", "꽉 잡아. 이제 진짜 세게 구른다." }, f = (a, c) =>
            {
                if (a.len <= 0) a.len = Random.Range(9f, 15f); if (a.t.tam is not Ttwigi.TamDul q) return c > 3 || g.duo && g.duo != a.t ? null : N(default, false, false, Mathf.Repeat(c, .3f) < .12f); return c > a.len ? null : c < 1.4f || a.sal && Mathf.Abs(q.th_) > .28f ? N() : N(Vector3.forward * (q.om_ >= 0 ? 1 : -1));
            } });
            Add(new Il { n = "그네 밀기", geu = g, jjok = jj, w = 1.5f, busy = a => !(Tan(a) && g.who.tam is Ttwigi.TamGeune { seo: false } && !Gidar(g.who, true)), at = _ => G(g.at) - F_ * 2.0f, yaw = _ => yw, mal = new[] { "밀어 줄게. 대신 다음은 나다.", "백 번 밀어 주면 나 타는 거지?", "더 세게? 진짜 세게 민다?" }, f = (a, c) =>
            {
                if (a.len <= 0) a.len = Random.Range(8f, 14f); if (a.t.tam is not Ttwigi.TamDeung) return c > 1.5f ? null : N(default, false, false, Mathf.Repeat(c, .3f) < .12f); return c > a.len ? null : N(!a.sal && a.r > .4f && c > 3.5f ? Vector3.forward : default);
            } });
            if (d > 0) Add(new Il { n = "배로 타기", geu = g, w = .4f, busy = a => g.who && g.who != a.t || g.mil, at = _ => G(g.at) - F_ * 2.7f, yaw = _ => yw, mal = new[] { "야, 나 난다!", "아, 배 눌려." }, f = (a, c) =>
            {
                if (a.len <= 0) a.len = Random.Range(6f, 10f); if (a.t.tam is Ttwigi.TamEop q) return c > a.len ? null : N(Vector3.forward * (q.om_ >= -.05f ? 1 : -1)); return c > 1.8f ? null : N(Vector3.forward, false, false, c > .25f && g.at.z - a.At.z < 1.12f && Mathf.Repeat(c, .16f) < .08f);
            } });
        }
        foreach (var b in Gigu.baengs)
        {
            Vector3 Tan(NolAe a) => Vector3.Cross(Vector3.up, G(a.At - b.at).normalized); Vector3 By(float a, float r) => G(b.at) + Quaternion.Euler(0, a, 0) * Vector3.forward * r;
            Add(new Il { n = "뺑뺑이 밀기", w = 1.5f, busy = a => b.by && b.by != a.t, at = _ => By(180, 1.60f), yaw = _ => 90, mal = new[] { "꽉 잡아! 진짜 세게 돌린다!", "야, 나 혼자 밀잖아. 니들도 좀 내려서 밀어." }, f = (a, c) =>
            {
                if (a.len <= 0) a.len = Random.Range(6f, 10f); if (c < .3f) return N(default, false, false, c < .15f); if (a.t.tam is Ttwigi.TamMilgi) return c > a.len ? N(default, false, false, c < a.len + .12f) : N(Tan(a) * a.S(b), c > 1.6f); if (a.t.tam is Ttwigi.TamTagi) return c > a.len + 4 + a.r * 5 ? null : N(); return c < .6f ? N() : null;
            } });
            foreach (float at in new[] { 60f, 300f }) Add(new Il { n = "뺑뺑이 타기", w = 1.5f, at = _ => By(at, 1.55f), yaw = _ => at + 180, mal = new[] { "야, 그만! 그만! 토할 거 같아!", "더 세게 돌려도 돼! 하나도 안 무서워!", "누가 좀 밀어 봐." }, f = (a, c) =>
            {
                if (a.len <= 0) a.len = Random.Range(10f, 18f); if (c < .1f && a.t.tam == null) { a.t.Ta(new Ttwigi.TamTagi { b = b }); return N(); } return a.t.tam is not Ttwigi.TamTagi || c > a.len ? null : N();
            } });
        }
        foreach (var l in Gigu.lows) if (l.w > l.d && l.h < .46f) foreach (float s in new[] { -1f, 1f }) { if (l.at.z - Gigu.Wonjeom.z + s * -2.0f is var z0 && z0 is > 9.1f or < -7.1f || l.at.z - Gigu.Wonjeom.z + s * 1.4f is > 9.2f or < -7.2f) continue; Add(new Il { n = "넘기", w = .6f, at = a => new Vector3(l.at.x + ((a.id & 3) - 1.5f) * l.w * .22f, 0, l.at.z - s * 1.9f), yaw = _ => s > 0 ? 0 : 180, f = (a, c) => { float d = (l.at.z - a.At.z) * s; if (c > 2 || d < -1.3f && a.t.tam == null) return null; return N(Vector3.forward * s, false, false, d < 1.05f && d > .3f); } }); }
        foreach (var d in Gigu.dams) Add(new Il { n = "담 넘기", w = .7f, at = _ => d.at, yaw = _ => Yaw(d.n), f = (a, c) => { if (a.t.tam != null) return N(d.n); float q = Vector3.Dot(G(a.At - d.at), d.n); return q > 2.3f && a.t.ground || c > 4 ? null : N(d.n, false, false, q > .40f && q < 1.1f && Mathf.Repeat(c, .2f) < .1f); } });
        // 구경. 놀고 있는 애 옆에 서서 봄
        Add(new Il { n = "구경", room = 2, w = .5f, busy = a => a.Yeop() == null, at = a => { var q = a.Yeop(); return q == null ? a.At : Bikyeo(G(q.At) + G(a.At - q.At).normalized * 1.5f); }, yaw = a => { var q = a.Yeop(); return q == null ? 0 : Yaw(G(q.At - a.At)); }, mal = new[] { "나도 하자. 너 아까부터 했잖아.", "언제까지 탈 거야?", "내려와 봐, 나 진짜 한 번만." }, f = (a, c) => c > 3.5f + a.r * 3 ? null : N() });
    }
    // 그네. Geu는 타는 법(0 앉아서, 1 서서, 2 줄 꼬기, 3 같이 탈 애 기다리기. 이야기에서는 단으로 정함), gida는 지금 기다리는 중
    int Geu => sal ? lv : r < .28f ? 0 : r < .52f ? 1 : r < .70f ? 2 : 3; bool gida; static readonly string[] Seumu_ = { "야, 스무 번 다 탔잖아. 이제 나와.", "나 아까부터 줄 서 있었거든?" }, Kko_ = { "야, 건드리지 마. 나 지금 끝까지 꼬고 있어.", "이거 풀리면 진짜 어지럽다." };
    static bool Gidar(Ttwigi t, bool only = false) { foreach (var a in aes) if (a.t == t) return a.gida || !only && a.sal; return !only; }      // 저절로 노는 애가 아니면(나) 늘 같이 타도 됨
    // 타던 애가 부르면 딴 데로 가던 애가 방향을 틀어서 옴
    float buT; static readonly string[] Bureu1 = { "야, 바이킹 할 사람!", "이리 와 봐, 같이 타자!" }, Bureu2 = { "야, 나 좀 밀어 줘!", "뒤에서 한 번만 밀어 주라." };
    void Bureu(string what, Gigu.Geune g)
    {
        NolAe q = null; float m = 11; foreach (var a in aes) { if (a == this || a.on || a.sal || a.pin != null || a.naeri > 0 || a.t.tam != null || a.t.Kkungdeong || a.il != null && a.il.geu != null) continue; float d = G(a.At - At).magnitude; if (d < m) { m = d; q = a; } } if (q == null) return;
        foreach (var i in All) if (i.n == what && i.geu == g && i.who.Count < i.room && !i.busy(q)) { q.Drop(0); q.il = i; i.who.Add(q); q.stuck = 0; var ws = what == "같이 타기" ? Bureu1 : Bureu2; if (mal != null) mal(ws[Random.Range(0, ws.Length)]); malT = Time.time + 3; said = true; return; }
    }
    // 그네가 오가는 자리에는 안 섬
    static Vector3 Bikyeo(Vector3 p) { foreach (var g in Gigu.geunes) { var d = p - g.at; if (Mathf.Abs(d.x) < .72f && Mathf.Abs(d.z) < 2.6f) p.x = g.at.x + (g.at.x < 5.4f ? -.95f : .95f); } return p; }
    // 흔들리는 그네 앞은 돌아서 감
    static Vector2 Dolla(Vector2 p, Vector2 to, Gigu.Geune mine)
    {
        foreach (var g in Gigu.geunes)
        {
            if (g == mine || g.Amp < .18f) continue; var c = F(g.at); float w = .62f, h = 1.9f * Mathf.Sin(Mathf.Min(1.2f, g.Amp)) + .45f; Vector2 a = p - c, b = to - c; if (Mathf.Abs(a.x) < w && Mathf.Abs(a.y) < h) return c + new Vector2(Mathf.Sign(a.x) * (w + .3f), a.y);
            float t0 = 0, t1 = 1; bool hit = true; for (int i = 0; i < 2 && hit; i++) { float o = a[i], v = b[i] - a[i], e = i == 0 ? w : h; if (Mathf.Abs(v) < 1e-4f) { hit = Mathf.Abs(o) < e; continue; } float u0 = (-e - o) / v, u1 = (e - o) / v; if (u0 > u1) (u0, u1) = (u1, u0); t0 = Mathf.Max(t0, u0); t1 = Mathf.Min(t1, u1); hit = t0 < t1; } if (!hit) continue;
            float best = 1e9f; var at = to; foreach (float sx in new[] { -1f, 1f }) foreach (float sy in new[] { -1f, 1f }) { var q = c + new Vector2(sx * (w + .16f), sy * (h + .16f)); if (q.y is > 9.2f or < -7.2f) continue; float l = (q - p).magnitude + (q - to).magnitude + ((q - p).magnitude < .2f ? 9 : 0); if (l < best) { best = l; at = q; } } return at;
        }
        return to;
    }
    int lv; float up; NolAe yeop; float S(Gigu.Baeng b) => Mathf.Abs(b.w) > .3f ? Mathf.Sign(b.w) : 1;
    NolAe Yeop() { if (yeop != null && yeop.t.tam != null) return yeop; yeop = null; float m = 6; foreach (var q in aes) if (q != this && q.t.tam != null && !q.t.tam.over) { float d = G(q.At - At).magnitude; if (d < m) { m = d; yeop = q; } } return yeop; }
}
