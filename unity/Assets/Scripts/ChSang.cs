using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 상가랑 문방구 앞에 있는 추억. 슈퍼 과자 진열대, 문방구 문 앞 콩알탄 상자, 종이 뽑기판. 사서 노는 건 Meok(MeokMun, MeokGwa)
public static class ChSang
{
    public static readonly Vector3 MunJari = new Vector3(-33, 0, 2.6f);      // 거리(Sangga)에서 문방구가 옮겨 간 만큼
    static Vector3 O; static Vector3 V(float x, float y, float z = 0) => Ch.V(x, y, z) + O;
    public static void Geori(Toucher t) { O = Vector3.zero; Lay(t); O = MunJari; Mun(t); FollowCam.gari.Add(new Bounds(V(.05f, -1.02f, 1.55f), new Vector3(7.3f, 1.35f, .20f))); O = Vector3.zero; }
    public static void Lay(Toucher t) { Ch.Put<Dolju>("주먹 기계", V(9.92f, -.50f), V(9.92f, -1.62f), .72f, 1.5f); Ch.Put<Jinyeol>("과자 고르기", V(-1.62f, -.42f), V(-1.62f, -1.03f), .66f, 1.52f); }
    public static void Mun(Toucher t)
    {
        Ch.Put<Ppopgi>("종이 뽑기", V(-3.80f, -.030f, .93f), V(-3.80f, -.40f), .62f, .52f);
        Ch.Put<Sangja>("콩알탄이랑 비눗방울", V(.30f, -.66f), V(.17f, -1.09f), .62f, .80f);
        Ch.Put<Sangja>("낙하산이랑 용수철", V(3.12f, -.74f), V(2.99f, -1.17f), .62f, .80f).set = 1;
        Ch.Put<Sangja>("조립 로보", V(3.92f, -.80f), V(3.92f, -1.22f), .62f, .80f).set = 2;
        Ch.Put<Sangja>("요요랑 딱딱이", V(2.06f, -.74f), V(1.95f, -1.17f), .60f, .80f).set = 3;
        Ch.Put<Sangja>("태엽 병아리랑 독수리", V(-.42f, -.80f), V(-.50f, -1.23f), .60f, .80f).set = 4;
        Ch.Put<Sangja>("구슬이랑 물풍선", V(-1.22f, -.82f), V(-1.30f, -1.25f), .60f, .80f).set = 5;
        Ch.Put<Sangja>("부숴 먹는 라면", V(-2.00f, -.82f), V(-1.84f, -1.56f), .60f, .80f).set = 6;
        Ch.Put<Chukgu>("축구 물건", V(6.28f, -.40f), V(6.28f, -.94f), .66f, .72f);
        Ch.Put<Mokma>("말 타기", V(4.62f, -.84f), V(4.93f, -1.80f), .75f, 1.15f);
    }
}

// 가게에서 사는 것 바탕. 마우스로 짚기, 동전 내기, 주인 말
public abstract class Gage : Ch
{
    protected Transform owner; protected Vector2 cur; readonly Vector3[] now = new Vector3[2]; readonly List<GameObject> junk = new List<GameObject>(); string boss;
    protected void Boss(params string[] s) { if (!owner) return; string p; do p = s[Random.Range(0, s.Length)]; while (s.Length > 1 && p == boss); boss = p; t.talk.Tell(owner, p, false, true); }
    protected void Keeper() { if (!owner) { var j = FindAnyObjectByType<Jeom>(); if (j) owner = j.owner; } } protected void Hud(bool on) { if (Wallet.one) Wallet.one.open = on; } protected Vector3 Me(float x, float y, float z) => T.TransformPoint(new Vector3(x, y, z));
    protected void Point(float x0, float x1, float y0, float y1, Vector3 at, Vector3 ax, Vector3 ay) { var d = Two_(Drag(at, Vector3.Cross(ax, ay)), ax, ay) + Pad.Move * .5f * dt; cur = new Vector2(Mathf.Clamp(cur.x + d.x, x0, x1), Mathf.Clamp(cur.y + d.y, y0, y1)); }
    protected void Grip(int i, Vector3 at, float k = 22) { var g = b.grip[i]; if (g.w < .02f) now[i] = at; now[i] = Vector3.Lerp(now[i], at, 1 - Mathf.Exp(-k * dt)); g.at = now[i]; g.w = Mathf.MoveTowards(g.w, 1, dt * 5); g.ext = .045f; g.spread = .8f; } protected Vector3 Now(int i) => now[i];
    protected void Loose_(int i) => b.grip[i].w = Mathf.MoveTowards(b.grip[i].w, 0, dt * 5);
    protected static Transform Goods(string n, Transform up = null, float k = 1) { var g = new GameObject(n).transform; g.SetParent(up, false); g.localScale = Vector3.one * k; g.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Goods(n); g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.goodsMat; return g; }
    protected static Transform Box(Vector3 p, Vector3 s, Color32 c, Transform up, Quaternion r, float smooth = .15f) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Destroy(q.GetComponent<Collider>()); q.SetParent(up, false); q.localPosition = p; q.localRotation = r; q.localScale = s; q.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(c, smooth); return q; }
    // 종이 한 장. px는 jang.png에서 자리(왼쪽 위부터). 보이는 쪽이 +z
    protected static Transform Card(Vector3 p, Vector2 s, Rect px, Transform up, Quaternion r) { var q = new GameObject("종이").transform; q.SetParent(up, false); q.localPosition = p; q.localRotation = r * Quaternion.Euler(0, 180, 0); q.localScale = new Vector3(s.x, s.y, 1); q.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; q.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Meok.Paper; Meok.Uv(q, new Rect(px.x / 2048, 1 - (px.y + px.height) / 2048, px.width / 2048, px.height / 2048)); return q; }
    // 주머니에서 동전 꺼내 at에 놓음
    protected IEnumerator Coins(int won, Vector3 at, int hand = 1)
    {
        float s = hand == 1 ? -1 : 1; string n = won >= 500 ? "c500" : "c100"; int k = won >= 500 ? won / 500 : won / 100; for (int i = 0; i < k; i++) { var c = Goods(n, null, 1.35f); yield return Over(.20f, u => { c.position = Vector3.Lerp(Me(s * .15f, .62f, .08f), Vector3.Lerp(Me(s * .10f, .80f, .22f), at + Vector3.up * .05f, .72f), Ease(u)); c.rotation = Quaternion.Euler(60, u * 90, 0); Grip(hand, c.position, 40); }); var a = c.position; yield return Over(.10f, u => { c.position = Vector3.Lerp(a, at, u); c.Rotate(500 * dt, 0, 0); }); Snd("coin", .6f, R(1, 1.2f)); Destroy(c.gameObject, .4f); } Purse.Money(-won);
    }
    protected static string Num(int n) => n == 100 ? "백" : n == 200 ? "이백" : n == 300 ? "삼백" : n == 1000 ? "천" : "오백";
}

// ── 슈퍼 과자 진열대 ── 앞줄 봉지를 골라 할머니한테 가져가서 냄. 평상에 앉아서도 먹음
public class Jinyeol : Gage
{
    class Bag { public int k; public Transform t; public Vector3 at; public Quaternion r; public float up; public bool high; } readonly List<Bag> all = new List<Bag>();
    static readonly int[,] kind = { { 0, 3, 2, 4, 1 }, { 5, 1, 0, 2, 4 }, { 2, 4, 3, 5, 0 } }; static readonly int[] hang = { 1, 0, 5, 3 };
    protected override bool Wide => false;
    // 한 덩어리로 구운 진열대에서 앞줄 봉지만 떼어 냄. 붙어 있는 세모끼리 묶은 다음 봉지만 한 것을 칸마다 앞에서부터 고름
    void Start()
    {
        var f = Chueok.Find("stand"); if (!f || !f.sharedMesh.isReadable) { Debug.LogWarning("진열대 봉지를 못 떼어 냄"); off = true; return; } var src = f.sharedMesh; var v = src.vertices; var tr = src.triangles; var m = f.transform.localToWorldMatrix; int n = v.Length; var id = new int[n]; for (int i = 0; i < n; i++) id[i] = i; int Root(int a) { while (id[a] != a) a = id[a] = id[id[a]]; return a; } var weld = new Dictionary<Vector3, int>(n); for (int i = 0; i < n; i++) if (weld.TryGetValue(v[i], out int o)) id[Root(i)] = Root(o); else weld[v[i]] = i; for (int i = 0; i < tr.Length; i += 3) { int a = Root(tr[i]); id[Root(tr[i + 1])] = a; id[Root(tr[i + 2])] = a; }
        var lo = new Dictionary<int, Vector3>(); var hi = new Dictionary<int, Vector3>(); for (int i = 0; i < n; i++) { int r = Root(i); var w = m.MultiplyPoint3x4(v[i]) - transform.position; w = new Vector3(-w.x, w.y, w.z); if (lo.TryGetValue(r, out var l)) { lo[r] = Vector3.Min(l, w); hi[r] = Vector3.Max(hi[r], w); } else lo[r] = hi[r] = w; }
        // 자리: 옆(보는 사람 오른쪽이 +), 높이, 앞(+)
        var seat = new List<(int root, Vector3 c)>[19]; for (int i = 0; i < 19; i++) seat[i] = new List<(int, Vector3)>(); float X(int c) => -.58f + .125f + c * .227f; foreach (var q in lo) { var s = hi[q.Key] - q.Value; var c = (hi[q.Key] + q.Value) / 2; if (s.x < .13f || s.x > .29f || s.y < .18f || s.y > .34f || s.z > .22f) continue; int at = -1; if (c.y > 1.12f && c.z < -.10f) { int h = Mathf.RoundToInt((c.x + .58f - .16f) / .28f); if (h >= 0 && h < 4) at = 15 + h; } else { int col = Mathf.RoundToInt((c.x + .58f - .125f) / .227f), row = c.y < .54f ? 0 : c.y < .89f ? 1 : 2; if (col >= 0 && col < 5 && Mathf.Abs(c.x - X(col)) < .06f) at = row * 5 + col; } if (at >= 0) seat[at].Add((q.Key, c)); }
        var pick = new Dictionary<int, int>(); var mid = new Vector3[19]; for (int i = 0; i < 19; i++) { seat[i].Sort((a, b) => b.c.z.CompareTo(a.c.z)); int k = Mathf.Min(2, seat[i].Count); for (int j = 0; j < k; j++) { pick[seat[i][j].root] = i; mid[i] += seat[i][j].c / k; } }
        var parts = Stuff.Carve(f, 19, (tri, c) => pick.TryGetValue(Root(tr[tri]), out int w) ? w : -1); for (int i = 0; i < 19; i++) { if (seat[i].Count == 0) { Debug.LogWarning("빈 칸 " + i); Destroy(parts[i].gameObject); continue; } var c = transform.position + new Vector3(-mid[i].x, mid[i].y, mid[i].z); var p = new GameObject("봉지").transform; p.SetParent(transform, true); p.position = c; p.rotation = Quaternion.identity; parts[i].SetParent(p, true); all.Add(new Bag { k = i < 15 ? kind[i / 5, i % 5] : hang[i - 15], t = p, at = c, r = Quaternion.identity, high = i >= 15 }); }
        cur = new Vector2(0, .72f); var tag = Card(new Vector3(0, 1.455f, -.235f), new Vector2(.34f, .166f), new Rect(1536, 1490, 512, 250), transform, Quaternion.Euler(0, 0, 1.5f)); tag.name = "딱지";
    }
    protected override IEnumerator Do()
    {
        Hud(true); if (t.Holding) { Say("이거 다 먹고 골라야지."); yield return W(.8f); Hud(false); yield break; } Shot(transform.position + Vector3.up * .82f, .78f, -1.62f, .58f, 38); t.Lady(false, "뭐 먹을래. 봉지 꾹꾹 누르지 말고.", "밥은 먹고 과자 먹니, 얘.", "느이 엄마는 오늘 안 오니?"); Bag hot = null, got = null; float x = 0; bool told = false; Vector2 P(Bag q) { var d = q.at - transform.position; return new Vector2(-d.x, d.y); } int wantK = Robot ? Random.Range(0, 6) : -1; void H() => t.talk.Hint("마우스", "고르기", "왼쪽 단추", "집기", "E", "그만"); H();
        while (true)
        {
            x += dt; if (Robot) { var g = all.Find(q => q.k == wantK && q.t.gameObject.activeSelf); if (g != null) cur = Vector2.MoveTowards(cur, P(g), .8f * dt); } else Point(-.56f, .56f, .28f, 1.24f, transform.position + new Vector3(-cur.x, cur.y, 0), Vector3.left, Vector3.up);
            Bag b_ = null; float bd = .20f; foreach (var q in all) if (q.t.gameObject.activeSelf) { float m = (P(q) - cur).magnitude - (q == hot ? .02f : 0); if (m < bd) { bd = m; b_ = q; } } if (b_ != hot) { hot = b_; if (hot != null) Snd("rustle", .16f, 1.4f); }
            foreach (var q in all) { q.up = Mathf.Lerp(q.up, q == hot ? 1 : 0, 1 - Mathf.Exp(-14 * dt)); q.t.position = q.at + new Vector3(0, .022f, .045f) * q.up; q.t.rotation = Quaternion.Euler(9 * q.up, 0, 0); }
            float low = Mathf.InverseLerp(.70f, .32f, cur.y), top = Mathf.InverseLerp(.95f, 1.25f, cur.y); b.lean = Mathf.Lerp(b.lean, 12 + 26 * low, dt * 6); b.crouch = Mathf.Lerp(b.crouch, .30f * low, dt * 6); b.tiptoe = Mathf.Lerp(b.tiptoe, top, dt * 6); var aim = transform.position + new Vector3(-cur.x, cur.y - .06f, .30f); Grip(0, aim + T.right * .03f, 14); Loose_(1); t.Look(aim); if (hot != null) t.talk.Mark(hot.t.position + Vector3.up * .17f, "오백 원", Purse.Names[14 + hot.k]);
            if (hot != null && x > .35f && (Robot ? hot.k == wantK && (P(hot) - cur).magnitude < .02f && x > 1.2f : Pad.Click))
            {
                x = 0; if (Purse.Won < 500) { Snd("rustle", .4f, .9f); if (told) t.Lady(true, "외상은 안 돼, 얘.", "오백 원이다, 오백 원. 느이 엄마한테 달라 그래라."); else Say("오백 원 없는데.", $"돈이 {Purse.Won}원밖에 없네."); told = true; yield return W(1.2f); if (Robot) break; continue; }
                got = hot; break;
            }
            if (Pad.Use || Pad.Back || Robot && x > 9) break; yield return null;
        }
        if (got == null) { foreach (var q in all) { q.up = 0; q.t.SetPositionAndRotation(q.at, q.r); } Hud(false); yield return Over(.25f, u => { Loose_(0); Loose_(1); b.lean *= 1 - u; b.crouch *= 1 - u; b.tiptoe *= 1 - u; }); yield break; }

        // 봉지를 꺼내 안고 할머니한테
        t.talk.Hint(); var bag = new Bong(null, got.k); bag.Shape(); var T_ = bag.t; var p0 = got.t.position; got.t.gameObject.SetActive(false); T_.SetPositionAndRotation(p0, Quaternion.Euler(9, 0, 0)); Snd("rustle", .7f, 1); Vector3 Hug() => Me(-.01f, .77f, .20f); Quaternion Up() => T.rotation * Quaternion.Euler(-8, 0, 3); void Hold() { T_.SetPositionAndRotation(Hug(), Up()); Grip(0, T_.TransformPoint(new Vector3(.085f, -.02f, .01f)), 60); Grip(1, T_.TransformPoint(new Vector3(-.085f, -.05f, .01f)), 60); }
        yield return Over(.16f, u => { T_.position = p0 + new Vector3(0, .02f, .10f) * Ease(u); Grip(0, T_.TransformPoint(new Vector3(.05f, .06f, .03f)), 40); }); var p1 = T_.position; var r1 = T_.rotation; yield return Over(.42f, u => { float e = Ease(u); T_.SetPositionAndRotation(Vector3.Lerp(p1, Hug(), e), Quaternion.Slerp(r1, Up(), e)); Grip(0, T_.TransformPoint(new Vector3(.085f, -.02f, .01f)), 60); if (u > .4f) Grip(1, T_.TransformPoint(new Vector3(-.085f, -.05f, .01f)), 30); b.lean *= 1 - .2f * u; b.crouch *= 1 - .2f * u; b.tiptoe *= 1 - .2f * u; }); b.lean = b.crouch = b.tiptoe = 0; StartCoroutine(Fill(got)); Unshot(); t.Unlook();
        bool paid = false; if (t.lady)
        {
            var L = t.lady.transform.position; var d = T.position - L; d.y = 0; d.z = Mathf.Max(d.z, .3f); var to = L + d.normalized * .80f; bool there = false; IEnumerator Walk() { yield return t.Go(to, Quaternion.LookRotation(L - to).eulerAngles.y); there = true; } StartCoroutine(Walk()); while (!there) { Hold(); yield return null; }
            Shot(Vector3.Lerp(T.position, L, .5f) + Vector3.up * .95f, 1.55f, -.25f, .22f, 40); t.Look(L + Vector3.up * 1.2f); Say("할머니, 이거요.", "이거 주세요."); for (float s = 0; s < .9f; s += dt) { Hold(); yield return null; } t.Lady(true, "오백 원이다, 오백 원.", "그건 오백 원이다, 얘. 오백 원."); for (float s = 0; s < .7f; s += dt) { Hold(); yield return null; }
            // 왼팔로 안고 오른손으로 동전
            StartCoroutine(One()); IEnumerator One() { while (!paid) { T_.SetPositionAndRotation(Hug() - T.right * .03f, Up()); Grip(1, T_.TransformPoint(new Vector3(-.02f, -.05f, .05f)), 40); yield return null; } } yield return Coins(500, L + (T.position - L).normalized * .24f + Vector3.up * .82f, 0); paid = true; yield return W(.15f); t.Lady(true, got.k == 3 ? "그거 딱딱하다, 얘. 흔들리는 이 없니?" : got.k == 4 ? "별사탕만 골라 먹지 마라, 얘." : "봉지는 저기 통에다 버려라.", "그거 느이 엄마도 어제 사 갔다.", "그거 먹고 밥 안 먹으면 느이 엄마한테 이른다.");
        }
        else Purse.Money(-500);
        Purse.Give(14 + got.k, 1); Hud(false); if (Robot) yield return W(.6f); Unshot(); t.talk.Hint("왼쪽 단추", "바로 뜯기", "E", "들고 가기"); bool now_ = Robot; for (float s = 0; !Robot && s < 6; s += dt) { Hold(); if (Pad.Click) { now_ = true; break; } if (s > .3f && (Pad.Use || Pad.Back || Pad.Move.sqrMagnitude > .3f)) break; yield return null; }
        t.talk.Hint(); if (now_) { Pocket.next = 14 + got.k; for (float s = 0; s < .12f; s += dt) { Hold(); yield return null; } } else { var q0 = T_.position; yield return Over(.3f, u => { T_.position = Vector3.Lerp(q0, Me(.12f, .62f, -.08f), Ease(u)); T_.localScale = Vector3.one * (1 - Mathf.Clamp01(u * 3 - 2)); Grip(0, T_.position, 40); Loose_(1); }); t.MeHan("평상 가서 먹어야지. 덕배 오기 전에."); } Destroy(T_.gameObject); b.grip[0].w = b.grip[1].w = 0;
    }
    IEnumerator Fill(Bag q) { yield return W(35); if (!q.t) yield break; while (mine) yield return null; q.up = 0; q.t.SetPositionAndRotation(q.at, q.r); q.t.gameObject.SetActive(true); }
}

// ── 문 앞 종이 상자 ── 콩알탄이랑 비눗방울. 값은 종이에 써 붙임
public class Sangja : Gage
{
    public int set; int[] Ks => set switch { 0 => new[] { 11, 12 }, 1 => new[] { 20, 21 }, 2 => new[] { 23, 24, 25, 26 }, 3 => new[] { 34, 38, 40 }, 4 => new[] { 36, 39 }, 5 => new[] { 41, 42, 43 }, _ => new[] { 44, 45 } };      // 0은 콩알탄이랑 비눗방울, 1은 낙하산이랑 용수철, 2는 조립 로봇 네 가지, 3은 요요랑 딱딱이랑 물 고리 게임기, 4는 태엽 병아리랑 중심 독수리(뽑기 알에는 안 들어가는 크기)
    static readonly Color32 Card_ = new Color32(190, 150, 100, 255), In_ = new Color32(164, 126, 82, 255); readonly List<(int k, Transform t, Vector3 at)> all = new List<(int, Transform, Vector3)>(); const float Lift = .40f;
    void Start()
    {
        Keeper(); var o = new GameObject("상자").transform; o.SetParent(transform, false); var rnd = new System.Random(7); float Q(float a) => ((float)rnd.NextDouble() * 2 - 1) * a;
        // 받침 상자를 뒤집어 놓고 그 위에 얕은 상자
        Box(new Vector3(0, .195f, 0), new Vector3(.44f, .39f, .30f), Card_, o, Quaternion.Euler(0, 2, 0)); Box(new Vector3(0, .30f, .1512f), new Vector3(.44f, .045f, .001f), new Color32(214, 190, 146, 255), o, Quaternion.Euler(0, 2, 0), .5f); Box(new Vector3(0, Lift + .004f, 0), new Vector3(.50f, .006f, .30f), In_, o, Quaternion.identity); foreach (int s in new[] { -1, 1 }) { Box(new Vector3(s * .25f, Lift + .030f, 0), new Vector3(.006f, .06f, .306f), Card_, o, Quaternion.identity); Box(new Vector3(0, Lift + .030f, s * .150f), new Vector3(.50f, .06f, .006f), Card_, o, Quaternion.identity); } Box(new Vector3(0, Lift + .030f, 0), new Vector3(.005f, .055f, .30f), Card_, o, Quaternion.identity);
        if (set == 1) { Toys(Q); return; } if (set == 2) { Robos(Q); return; } if (set >= 5) { Sae(Q); return; } if (set >= 3) { Keun(Q); return; } for (int y = 0; y < 3; y++) for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) { if (y == 2 && (i + j) % 3 == 0) continue; var g = Chu("kongb", transform, 1.12f); var p = new Vector3(.030f + .058f * i + .002f, Lift + .009f + y * .0185f, .100f - .064f * j) + new Vector3(Q(.001f), 0, Q(.001f)); g.localPosition = p; g.localRotation = Quaternion.Euler(0, Q(5) + 180 * 0, 0); all.Add((11, g, p)); }
        for (int i = 0; i < 5; i++) for (int j = 0; j < 5; j++) { var g = Chu("bubj", transform, 1.3f); var p = new Vector3(-.035f - .045f * i, Lift + .008f, .115f - .056f * j); g.localPosition = p; g.localRotation = Quaternion.Euler(0, Q(24), 0); all.Add((12, g, p)); }
        Card(new Vector3(.122f, Lift - .055f, .166f), new Vector2(.185f, .090f), new Rect(1024, 1240, 512, 250), transform, Quaternion.Euler(-6, 0, -2)); Card(new Vector3(-.122f, Lift - .058f, .166f), new Vector2(.185f, .090f), new Rect(1536, 1240, 512, 250), transform, Quaternion.Euler(-6, 0, 2)); Card(new Vector3(.125f, Lift + .125f, -.146f), new Vector2(.19f, .093f), new Rect(1024, 1490, 512, 250), transform, Quaternion.Euler(-4, 0, 3)); Box(new Vector3(.125f, Lift + .06f, -.150f), new Vector3(.010f, .12f, .003f), new Color32(200, 170, 120, 255), transform, Quaternion.identity); Wall(transform.position + Vector3.up * .25f, new Vector3(.50f, .5f, .32f)); cur = new Vector2(-.12f, 0);
    }
    // 상자를 세워서 겹쳐 꽂아 둠. 앞에 것부터 팔림
    void Robos(System.Func<float, float> Q)
    {
        for (int k = 0; k < 4; k++) for (int j = 0; j < (k == 3 ? 2 : 4); j++) { var g = new GameObject("로보 상자").transform; g.SetParent(transform, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Jorip.Lid(k); g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Jorip.Ink_; var p = new Vector3(.183f - .122f * k + Q(.003f), Lift + .042f, .088f - .044f * j); g.localPosition = p; g.localRotation = Quaternion.Euler(-24, Q(3), 0); all.Add((23 + k, g, p)); }
        { var c = Card(new Vector3(0, Lift - .056f, .166f), new Vector2(.205f, .100f), new Rect(0, 0, 512, 250), transform, Quaternion.Euler(-6, 0, 1)); c.GetComponent<MeshRenderer>().sharedMaterial = Jorip.Ink_; c.GetComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; Meok.Uv(c, new Rect(800 / 2048f, 1 - 1990 / 2048f, .25f, 250 / 2048f)); } Wall(transform.position + Vector3.up * .25f, new Vector3(.50f, .5f, .32f)); cur = new Vector2(-.12f, 0);
    }
    // 칸을 나눈 상자. 요요는 비스듬히 겹쳐 놓고, 딱딱이는 줄째로, 게임기는 뒤로 기대 세워 둠
    void Keun(System.Func<float, float> Q)
    {
        var gap = new Material(Meok.Paper); gap.SetTexture("_BaseMap", Geurim.Get("Dogam/값표")); void Gap(int i, float x, float w, float r) { var c = Card(new Vector3(x, Lift - .056f, .166f), new Vector2(w, w * .488f), new Rect(0, 0, 512, 250), transform, Quaternion.Euler(-6, 0, r)); c.GetComponent<MeshRenderer>().sharedMaterial = gap; c.GetComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; Meok.Uv(c, new Rect(i % 2 * .5f, 1 - (i / 2 * 250 + 250) / 768f, .5f, 250 / 768f)); }
        if (set == 3) { Gap(0, .165f, .150f, -2); Gap(1, .004f, .150f, 1.5f); Gap(2, -.160f, .150f, -1); } else { Gap(3, .122f, .185f, 2); Gap(4, -.122f, .185f, -1.5f); }
        void Nota(int k, Vector3 p, Quaternion r, float s) { var g = new GameObject(Purse.Names[k]).transform; g.SetParent(transform, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Meok.Look_(k, out var ms); g.gameObject.AddComponent<MeshRenderer>().sharedMaterials = ms; g.localScale = Vector3.one * s; p += new Vector3(Q(.002f), 0, Q(.002f)); g.localPosition = p; g.localRotation = r; all.Add((k, g, p)); }
        if (set == 4) { for (int i = 0; i < 3; i++) for (int j = 0; j < 4; j++) Nota(36, new Vector3(.205f - .066f * i, Lift + .012f, .100f - .064f * j), Quaternion.Euler(0, Q(16), 0), 1); for (int j = 0; j < 3; j++) Nota(39, new Vector3(-.110f, Lift + .050f + .012f * j, .085f - .080f * j), Quaternion.Euler(-10, Q(5), 0), 1); } else {
        for (int i = 0; i < 2; i++) for (int j = 0; j < 4; j++) Nota(34, new Vector3(.205f - .070f * i, Lift + .026f, .105f - .066f * j), Quaternion.Euler(0, Q(10), 62), 1); for (int j = 0; j < 4; j++) Nota(38, new Vector3(.062f, Lift + .022f, .102f - .064f * j), Quaternion.Euler(0, Q(8), 90), .9f); for (int i = 0; i < 2; i++) for (int j = 0; j < 3; j++) Nota(40, new Vector3(-.075f - .098f * i, Lift + .044f, .072f - .074f * j), Quaternion.Euler(52, 180 + Q(3), 0), 1); }
        Wall(transform.position + Vector3.up * .25f, new Vector3(.50f, .5f, .32f)); cur = new Vector2(-.12f, 0);
    }
    // 물풍선, 왕구슬, 본드 풍선 / 부숴 먹는 라면, 보석 반지 사탕
    void Sae(System.Func<float, float> Q)
    {
        void Nota(int k, Vector3 p, Quaternion r, float s) { var g = new GameObject(Purse.Names[k]).transform; g.SetParent(transform, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Meok.Look_(k, out var ms); g.gameObject.AddComponent<MeshRenderer>().sharedMaterials = ms; g.localScale = Vector3.one * s; p += new Vector3(Q(.002f), 0, Q(.002f)); g.localPosition = p; g.localRotation = r; all.Add((k, g, p)); }
        if (set == 5) { for (int i = 0; i < 2; i++) for (int j = 0; j < 4; j++) Nota(41, new Vector3(.205f - .066f * i, Lift + .024f, .104f - .066f * j), Quaternion.Euler(80 + Q(14), Q(60), 0), .58f); for (int j = 0; j < 4; j++) Nota(42, new Vector3(.050f, Lift + .008f, .102f - .064f * j), Quaternion.Euler(0, Q(180), 0), 1); for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) Nota(43, new Vector3(-.050f - .066f * i, Lift + .014f, .092f - .088f * j), Quaternion.Euler(0, Q(8), 0), 1); }
        else { for (int j = 0; j < 5; j++) Nota(44, new Vector3(.120f, Lift + .050f, .104f - .046f * j), Quaternion.Euler(-66, 180 + Q(3), 0), 1); for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) Nota(45, new Vector3(-.040f - .052f * i, Lift + .018f, .100f - .064f * j), Quaternion.Euler(-20, Q(30), 0), 1.25f); }
        Wall(transform.position + Vector3.up * .25f, new Vector3(.50f, .5f, .32f)); cur = new Vector2(-.12f, 0);
    }
    void Toys(System.Func<float, float> Q)
    {
        // 병정은 접은 낙하산을 등에 붙이고 줄 맞춰 섬. 용수철은 두 층
        for (int i = 0; i < 5; i++) for (int j = 0; j < 4; j++) { var g = new GameObject("병정").transform; g.SetParent(transform, false); Chu("sold", g, 1.15f); var c = Chu("chute", g, 1); c.localScale = new Vector3(.30f, .50f, .30f); c.localPosition = new Vector3(0, .012f, -.014f); var p = new Vector3(.030f + .046f * i, Lift + .009f, .105f - .066f * j) + new Vector3(Q(.002f), 0, Q(.002f)); g.localPosition = p; g.localRotation = Quaternion.Euler(0, Q(14), 0); all.Add((20, g, p)); }
        for (int y = 0; y < 2; y++) for (int i = 0; i < 2; i++) for (int j = 0; j < 3; j++) { if (y == 1 && i == 1 && j == 0) continue; var g = new GameObject("용수철").transform; g.SetParent(transform, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Yongsu.Still; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Yongsu.Mat; g.localScale = new Vector3(1, .72f, 1); var p = new Vector3(-.066f - .102f * i, Lift + .009f + .051f * y, .096f - .094f * j) + new Vector3(Q(.002f), 0, Q(.002f)); g.localPosition = p; g.localRotation = Quaternion.Euler(0, Q(180), 0); all.Add((21, g, p)); }
        Card(new Vector3(.122f, Lift - .055f, .166f), new Vector2(.185f, .090f), new Rect(1024, 1740, 512, 250), transform, Quaternion.Euler(-6, 0, 2)); Card(new Vector3(-.122f, Lift - .058f, .166f), new Vector2(.185f, .090f), new Rect(1536, 1740, 512, 250), transform, Quaternion.Euler(-6, 0, -1)); Wall(transform.position + Vector3.up * .25f, new Vector3(.50f, .5f, .32f)); cur = new Vector2(-.12f, 0);
    }
    protected override IEnumerator Do()
    {
        Hud(true); if (t.Holding) { Say("먹던 거 마저 먹고 사야지."); yield return W(.8f); Hud(false); yield break; } Shot(transform.position + Vector3.up * (Lift + .10f) + T.right * .02f, .70f, -.80f, .84f, 38); if (set == 0) Boss("콩알탄 새로 들어왔다.", "콩알탄 흔들지 마라. 터지면 니가 사는 거다."); else if (set == 2) Boss("본드 없어도 된다.", "번개는 두 개 남았다.", "뜯지 말고 겉에만 봐라."); else if (set == 5) Boss("물 넣는 건 저기 수돗가 가서 해라.", "본드는 먹는 거 아니다.", "구슬 입에 넣지 마라."); else if (set == 6) Boss("그거 끓여 먹는 거 아니다.", "반지는 하나씩만 껴라.", "부수는 건 사고 나서."); else if (set == 4) Boss("태엽 너무 감으면 끊어진다.", "독수리 날개 잡고 돌리지 마라."); else if (set == 3) Boss("그 게임기 물 새는 거 아니다.", "요요 줄은 백 원에 따로 판다.", "딱딱이 그거 손등 맞으면 아프다."); else Boss("그거 계단에서도 내려간다.", "늘여 보는 건 사고 나서 해라.", "낙하산은 밖에서 던져라."); int hot = -1, bought = -1, buys = 0; float x = 0; void H() { if (bought >= 0) t.talk.Hint("왼쪽 단추", "사기", "G", "갖고 놀기", "E", "그만"); else t.talk.Hint("마우스", "고르기", "왼쪽 단추", "사기", "E", "그만"); } H(); var up = new float[all.Count]; int wantK = System.Array.IndexOf(Ks, Jeom.order) >= 0 ? Jeom.order : Ks[Random.Range(0, Ks.Length)]; var goal = all.Find(q => q.k == wantK).at;
        while (true)
        {
            // cur는 보는 사람 쪽 오른쪽이 +
            x += dt; if (Robot) cur = Vector2.MoveTowards(cur, new Vector2(-goal.x, -goal.z), .5f * dt); else Point(-.23f, .23f, -.12f, .12f, transform.TransformPoint(new Vector3(-cur.x, Lift + .03f, -cur.y)), -transform.right, -transform.forward); var c = new Vector3(-cur.x, 0, -cur.y); int n = -1; float bd = .07f; for (int i = 0; i < all.Count; i++) { if (!all[i].t.gameObject.activeSelf) continue; var d = all[i].at - c; float yy = d.y; d.y = 0; float m = d.magnitude - yy * .25f; if (m < bd) { bd = m; n = i; } } if (n != hot) { hot = n; if (n >= 0) Snd(all[n].k == 11 || all[n].k == 20 ? "tok" : "tagak", .10f, 1.8f); }
            for (int i = 0; i < all.Count; i++) { up[i] = Mathf.Lerp(up[i], i == hot ? 1 : 0, 1 - Mathf.Exp(-16 * dt)); if (all[i].t.gameObject.activeSelf) all[i].t.localPosition = all[i].at + Vector3.up * .026f * up[i]; } b.lean = Mathf.Lerp(b.lean, 32, dt * 6); b.crouch = Mathf.Lerp(b.crouch, .22f, dt * 6); var aim = transform.TransformPoint(c + Vector3.up * (Lift + .10f)); Grip(0, aim, 14); Loose_(1); t.Look(aim); if (hot >= 0) t.talk.Mark(all[hot].t.position + Vector3.up * .14f, Num(Purse.Price[all[hot].k]) + " 원", Purse.Names[all[hot].k]);
            if (hot >= 0 && x > .4f && (Robot ? buys < 1 && all[hot].k == wantK && x > 1.3f : Pad.Click))
            {
                x = 0; int k = all[hot].k, price = Purse.Price[k]; if (Purse.Won < price) { Snd("tok", .4f, .8f); Boss(Purse.Won == 0 ? "돈도 없이 왔냐." : $"{price - Purse.Won}원 더 있어야지.", "돈 갖고 와라."); if (Robot) { yield return W(1.2f); break; } continue; } buys++; var g = all[hot].t; int id = hot; var a = g.position; var q = g.rotation; t.talk.Hint(); Snd(k == 11 || k == 20 ? "tok" : "tagak", .5f, 1.2f); var s0 = g.localScale; float big = k == 39 || k == 40 ? 1 : 0;      // 큰 것(독수리, 게임기)은 얼굴에 파묻혀서 가슴 앞으로 내림
                Momjit.Crisp(me, 1); /* 손이 늦게 따라오면 물건만 먼저 떠오름 */ yield return Over(.34f, u => { float e = Ease(u); g.position = Vector3.Lerp(a, Me(.10f + .05f * big, .82f - .09f * big, .25f + .01f * big), e) + Vector3.up * .06f * Mathf.Sin(u * 3.1f); g.rotation = Quaternion.Slerp(q, T.rotation * (k == 11 ? Quaternion.Euler(-60, 180, 0) : Quaternion.Euler(-10, 160, 0)), e); g.localScale = s0 * (1 + .25f * e); Grip(0, g.position + (k == 40 ? (T.right * .052f - T.up * .030f - T.forward * .012f) * e : Vector3.zero) /* 게임기는 등을 뚫지 않게 오른쪽 모서리를 쥠 */, 40); b.lean = Mathf.Lerp(32, 12, e); b.crouch = .22f * (1 - e); });
                Boss($"{Num(price)} 원."); yield return Coins(price, owner ? transform.TransformPoint(new Vector3(0, Lift + .04f, -.06f)) : aim); Purse.Give(k, 1); bought = k; if (set == 5) Boss(k == 41 ? "사람 얼굴에는 던지지 마라." : k == 42 ? "하수구 조심해라." : "머리에 붙으면 못 뗀다."); else if (set == 6) Boss(k == 44 ? "가루 흘리지 마라." : "먹고 이 닦아라."); else if (set == 4) Boss(k == 36 ? "물에 넣지 마라. 녹슨다." : "부리만 대면 된다."); else if (set == 3) Boss(k == 40 ? "물 다 마르면 수돗물 넣어라." : k == 38 ? "교실에서 하면 선생님한테 뺏긴다." : "유리창 앞에서 하지 마라."); else if (set == 2) Boss("확 뜯지 말고 살살 비틀어라.", "스티커 삐뚤면 못 뗀다."); else if (set == 1) Boss(k == 20 ? "지붕에 올리면 못 꺼낸다." : "엉키면 나한테 갖고 오지 마라.", k == 20 ? "살살 감아야 펴진다." : "동생 주지 마라, 다 망가뜨린다."); else Boss(k == 11 ? "사람한테 던지지 말고." : "옷에 흘리지 마라.", k == 11 ? "가게 앞에서 던지면 혼난다." : "먹는 거 아니다."); a = g.position; yield return Over(.28f, u => { g.position = Vector3.Lerp(a, Me(.17f, .58f, .06f), Ease(u)); g.localScale = s0 * 1.25f * (1 - Mathf.Clamp01(u * 4 - 3)); Grip(0, g.position, 40); Loose_(1); }); Momjit.Crisp(me, 0); g.gameObject.SetActive(false); g.localScale = s0; g.localPosition = all[id].at; g.rotation = q; hot = -1; H(); continue;
            }
            if (Pad.Use || Pad.Back || Robot && buys > 0 && x > 1) break; if (bought >= 0 && Pad.Bag) { Pocket.next = bought; break; } yield return null;
        }
        Hud(false); if (Robot && bought >= 0) Pocket.next = bought; for (int i = 0; i < all.Count; i++) all[i].t.localPosition = all[i].at; t.talk.Hint(); yield return Over(.25f, u => { Loose_(0); Loose_(1); b.lean *= 1 - u; b.crouch *= 1 - u; });
    }
}

// ── 종이 뽑기판 ── 백 장이 미리 섞여 있고, 고른 자리가 곧 결과. 뜯은 자리는 다음에 와도 그대로
// 손짓은 하나. 마우스가 곧 손가락이라 대고 싶은 딱지에 대고, 누른 채 아래로 끈 만큼 윗귀퉁이부터 벗겨짐. 등수는 뒤에 찍혀 있어서 벗긴 만큼 밑동부터 보임. 마구 흔들면 종이가 손에서 빠짐
// 자리는 다 판 앞에 선 사람이 보는 대로. x 오른쪽, y 판 한가운데에서 위로, z 판에서 앞으로. 몸은 NolMom, 손짓 기준은 docs/손짓.md
public class Ppopgi : Gage, ISiheom
{
    // 등수마다 나오는 물건(Purse 번호, -1은 그 자리에서 먹는 사탕)이랑 장수. 꽝은 없고 아래로 갈수록 같은 것이 여러 장(2027-01-02 사용자). 판 그림은 blender/labels13.py의 DUNG이랑 차례가 같아야 함
    public static readonly (int k, int n)[] Dung = { (46, 1), (48, 1), (DeulMo.Chong, 1), (DeulMo.Kal, 1), (DeulMo.Bi, 1), (13, 1), (40, 1), (34, 2), (36, 2), (21, 2), (39, 2), (12, 4), (20, 5), (11, 6), (43, 7), (10, 9), (35, 11), (41, 13), (8, 16), (-1, 14) }; const int Sa = 19, Keun = 5;      /* Keun 등까지는 큰 상품. 선반이랑 벽에 진짜로 걸려 있고, 나오면 머리 위로 번쩍 듦 */
     static string Ireum(int w) => w == Sa ? "사탕" : Purse.Names[Dung[w].k];
    // 동네에서는 한 판을 다 같이 뜯음. 판은 방장이 깔고 뜯은 자리만 주고받음(Iyagi/DongPpop.cs)
    public static bool gachi; public static System.Func<bool> jangin; public static System.Action<int, int> bonae; public static System.Action saepan; public static Ppopgi one; public static float machim = -99; public static int Ssiat => seed; public static bool[] Gone => gone; public static void Biugi() { seed = -1; gone = null; prize = null; }
    public static void Kkalgi(int s, bool[] g) { seed = s; gone = g ?? new bool[100]; Mix(); if (one) { System.Array.Clear(one.hal, 0, 100); one.Draw_(one.held ? one.at : -1); } }
    public static void Saepan() { seed = Random.Range(0, 1000000); gone = new bool[100]; Mix(); Ae(Random.Range(12, 19)); Kkalgi(seed, gone); saepan?.Invoke(); }
    public static void Namtteut(int i) { if (gone == null || i < 0 || i > 99 || gone[i]) return; gone[i] = true; machim = Time.time; if (one) { one.hal[i] = 0; one.Draw_(one.held && one.at != i ? one.at : -1); } }
    static void Ae(int take) { for (int k = 0; k < 400 && take > 0; k++) { int i = Random.Range(0, 100); if (gone[i] || prize[i] < Keun) continue; gone[i] = true; take--; } } public static bool Dadoen { get { if (gone == null || prize == null) return false; int left = 0; foreach (var x in gone) if (!x) left++; return left < 12 || gone[System.Array.IndexOf(prize, 0)] && left < 70; } }
    void OnEnable() => one = this; void OnDisable() { if (one == this) one = null; }
    const float BW = .40f, BH = .80f, CW = 88 / 1024f * BW, CH = 134 / 2048f * BH, Nop = .93f; static int seed = -1; public static int aim = -1, jang; static bool[] gone; public static FolkAnim gu; public static bool mak, jeok; public static string nawa = "", golla = "";      // aim 첫 장 등수(시험), jang 이만큼 뜯으면 저절로 끝, gu 옆에서 구경하는 애, mak 막 흔드는 손, golla 뜯을 자리 번호 "3,55"(시험)
    static int[] prize; readonly float[] hal = new float[100]; readonly Transform[] cross = new Transform[20], wi = new Transform[Keun]; Transform body, hotT, jangT; Mesh sheet, hot, jangM; readonly List<GameObject> torn = new List<GameObject>();      // hal은 뜯다 만 길이
    public static float sx = -.20f, sz = .36f, sy = 28, ehy = 56, bx = -.135f, by = .020f, bz = .115f, gx = -.42f, gz = .52f, gy = 50;      // 선 자리랑 방향, 고개, 딱지에서 본 입 자리, 구경하는 애
    public static float cx = .60f, cy = .13f, cz = .54f, lx = -.12f, ly = .04f, lz = .10f, fv = 40, tx = .40f, ty = .09f, tz = .36f, mx = -.068f, my = .005f, mz = .06f, fu = 36, fu2 = 28.5f, ox = .80f, oy = 1.10f, oz = .72f, ux = -.12f, uy = 1.03f, uz = .40f, fo = 38;      // 고를 때, 뜯을 때, 보여 줄 때 화면
    static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float Sn(float f, float x) => Mathf.Sin(6.2832f * f * x); static float Rn(System.Random r) => (float)r.NextDouble() * 2 - 1; static float Ex(float k, float x) => Mathf.Exp(-k * x); static Vector3 V3(float x, float y, float z) => new Vector3(x, y, z);
    Vector2 Cell(int i) => new Vector2((34 + i % 10 * 95.6f + 44) / 1024 * BW - BW / 2, BH / 2 - (574 + i / 10 * 143 + 67) / 2048f * BH); static Rect Px(int i) => new Rect(34 + i % 10 * 95.6f, 574 + i / 10 * 143, 88, 134);
    Vector3 B(float x, float y, float z) => transform.TransformPoint(V3(-x, y, .0137f + z)); Vector3 Bp(float x, float y, float z) => body.TransformPoint(V3(-x, y, .0137f + z)); Vector3 D_(float x, float y, float z) => transform.TransformDirection(V3(-x, y, z).normalized); float Yaw => transform.eulerAngles.y + 180;

    // ── 소리 ──
    static float jw; static AudioClip Jjijik() { float a = 0; return Sfx.New("딱지 찌직", .11f, (x, r) => { if (r.NextDouble() < 620 / 32000.0) a = .5f + .5f * (float)r.NextDouble(); a *= .985f; float n = Rn(r), y = (n - jw) * a; jw = n; return y * .62f * Mathf.Clamp01(x * 900) * Mathf.Clamp01((.11f - x) * 40); }); }
    static AudioClip Tok_ => Sfx.New("딱지 톡", .16f, (x, r) => Mathf.Sin(6.2832f * (430 * x - 700 * x * x)) * .60f * Ex(42, x) + Sn(1250, x) * .16f * Ex(70, x) + Rn(r) * .5f * Ex(190, x) + Rn(r) * .08f * Ex(22, x));
    static AudioClip Palrak => Sfx.New("딱지 팔락", .26f, (x, r) => Rn(r) * .55f * Mathf.Pow(Mathf.Abs(Sn(11, x)), 3) * Ex(9, x));
    static AudioClip Dugeun => Sfx.New("두근", .42f, (x, r) => { float A(float q, float v) => q < 0 ? 0 : v * Mathf.Sin(6.2832f * (64 * q - 40 * q * q)) * Ex(19, q) * Mathf.Clamp01(q * 160); return A(x, .9f) + A(x - .15f, .62f); });
    static AudioClip Ppigeok => Sfx.New("판 삐걱", .26f, (x, r) => { float q = Mathf.Repeat(44 * x + 90 * x * x, 1); return (Sn(640, x) * .30f + Sn(418, x) * .34f + Rn(r) * .10f) * Ex(5, q) * Mathf.Sin(Mathf.Clamp01(x / .26f) * Mathf.PI); });
    static AudioClip Ima => Sfx.New("이마에 딱", .1f, (x, r) => Sn(880, x) * .5f * Ex(60, x) + Sn(1720, x) * .22f * Ex(85, x) + Rn(r) * .35f * Ex(260, x));

    // ── 판 ──
    void Start()
    {
        Keeper(); near = .62f; Load(); body = new GameObject("판").transform; body.SetParent(transform, false); Box(new Vector3(0, 0, .004f), new Vector3(BW + .02f, BH + .02f, .016f), new Color32(170, 122, 72, 255), body, Quaternion.identity); Card(new Vector3(0, 0, .0126f), new Vector2(BW, BH), new Rect(0, 0, 1024, 2048), body, Quaternion.identity);
        // 위 선반에 1등 조종차랑 2등 로봇, 그 위 벽에 물총이랑 칼, 맨 위에 비행기를 줄로 매달아 놓음. 판은 들썩여도 이것들은 안 움직임
        var na = new Color32(150, 104, 60, 255); Box(new Vector3(0, BH / 2 + .050f, .19f), new Vector3(.50f, .016f, .38f), na, transform, Quaternion.identity); foreach (int s in new[] { -1, 1 }) { Box(new Vector3(s * .21f, BH / 2 - .02f, .012f), new Vector3(.022f, .13f, .022f), na, transform, Quaternion.identity); Box(new Vector3(s * .21f, BH / 2 - .006f, .10f), new Vector3(.018f, .018f, .20f), na, transform, Quaternion.Euler(-28, 0, 0)); }
        wi[0] = Jinyeol(46, .085f, .058f, .195f, Quaternion.Euler(0, 16, 0), true); wi[1] = Jinyeol(48, -.155f, .058f, .17f, Quaternion.Euler(0, -8, 0), true); wi[2] = Jinyeol(DeulMo.Chong, 0, .50f, .07f, Quaternion.Euler(0, 90, 0), false); wi[3] = Kal2(transform, 27); wi[3].localPosition = new Vector3(-.02f, BH / 2 + .82f, .05f); wi[4] = Jinyeol(DeulMo.Bi, 0, 1.06f, .46f, Quaternion.Euler(8, 24, -10), false); foreach (float s in new[] { -.16f, .16f }) Box(wi[4].localPosition + wi[4].localRotation * new Vector3(s, .07f, -.02f) + Vector3.up * .5f, new Vector3(.0016f, 1, .0016f), new Color32(236, 236, 230, 255), wi[4], Quaternion.identity).SetPositionAndRotation(transform.TransformPoint(wi[4].localPosition + wi[4].localRotation * new Vector3(s, .07f, -.02f) + Vector3.up * .5f), transform.rotation); (_, sheet) = Mesh_("종이들", body); (hotT, hot) = Mesh_("떼는 종이", body); (jangT, jangM) = Mesh_("뗀 종이", transform); hot.MarkDynamic(); jangM.MarkDynamic(); hotT.gameObject.SetActive(false); jangT.gameObject.SetActive(false);
        // 다 나간 등수는 매직으로 죽 그어 놓음. 그림은 가위표, 글씨는 줄 하나
        for (int i = 0; i < 20; i++) { var g = cross[i] = new GameObject(i + 1 + "등 나감").transform; g.SetParent(body, false); var ink = new Color32(30, 30, 40, 255); if (i < 5) { foreach (int s in new[] { -1, 1 }) Box(new Vector3((.5f - (118 + i * 197) / 1024f) * BW, BH / 2 - 304 / 2048f * BH, .0135f), new Vector3(.006f, .066f, .0006f), ink, g, Quaternion.Euler(0, 0, s * (40 + i * 3))); } else Box(new Vector3((.5f - (40 + (i - 5) / 5 * 324 + 150) / 1024f) * BW, BH / 2 - (411 + (i - 5) % 5 * 33) / 2048f * BH, .0135f), new Vector3(.100f, .0032f, .0006f), ink, g, Quaternion.Euler(0, 0, (i * 37 % 5 - 2) * .9f)); } Draw_();
    }
    // 걸어 둔 큰 상품. 가운데를 (x, 판 위로 y, 벽에서 z)에. an이면 y에 바닥이 닿게
    Transform Jinyeol(int k, float x, float y, float z, Quaternion q, bool an) { var g = Mul(k, transform); var b = g.GetComponent<MeshFilter>().sharedMesh.bounds; var c = q * b.center; float lo = c.y; if (an) for (int i = 0; i < 8; i++) lo = Mathf.Min(lo, (q * (b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)))).y); g.localRotation = q; g.localPosition = new Vector3(x - c.x, BH / 2 + y - lo, z - c.z); return g; }
    // 칼 두 자루를 엇갈려 놓은 것. 손잡이 둘이 아래 양쪽, 날이 위에서 만남. gak은 누운 각
    static Transform Kal2(Transform up, float gak) { var o = new GameObject("칼 두 자루").transform; o.SetParent(up, false); for (int i = 0; i < 2; i++) { var g = Mul(DeulMo.Kal, o); float s = i == 0 ? 1 : -1; g.localRotation = Quaternion.LookRotation(new Vector3(-s * Mathf.Cos(gak * Mathf.Deg2Rad), Mathf.Sin(gak * Mathf.Deg2Rad), 0), Vector3.forward); g.localPosition = g.localRotation * new Vector3(0, 0, -.30f) + new Vector3(0, 0, i * .03f); } return o; }
    // 작은 상품을 받침에 딱 앉게
    Transform Seonban(int k, float x, float yaw) { var g = Mul(k, body); var b = g.GetComponent<MeshFilter>().sharedMesh.bounds; g.localRotation = Quaternion.Euler(0, yaw, 0); if (b.size.y < b.size.z * .6f && b.size.y < b.size.x * .6f) { g.localRotation = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(-78, 0, 0); } float lo = 9; for (int i = 0; i < 8; i++) lo = Mathf.Min(lo, (g.localRotation * (b.center + Vector3.Scale(b.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i & 4) / 2 - 1)))).y); var c = g.localRotation * b.center; g.localPosition = new Vector3(x - c.x, BH / 2 + .0415f - lo, .055f - c.z); return g; }
    static Transform Mul(int k, Transform up) { var g = new GameObject(Purse.Names[k]); g.transform.SetParent(up, false); g.AddComponent<MeshFilter>().sharedMesh = Meok.Look_(k, out var ms); g.AddComponent<MeshRenderer>().sharedMaterials = ms; return g.transform; }
    static (Transform, Mesh) Mesh_(string n, Transform up) { var g = new GameObject(n).transform; g.SetParent(up, false); var m = new Mesh { name = n }; g.gameObject.AddComponent<MeshFilter>().sharedMesh = m; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Meok.Paper; return (g, m); }
    // 판을 섞음. 처음 보는 판은 벌써 몇 장 뜯겨 있고, 올 때마다 다른 애들이 한두 장씩 뜯어 감
    void Load()
    {
        if (gachi) { if (seed < 0 && jangin()) Saepan(); else if (seed < 0) { seed = 0; gone = new bool[100]; Mix(); seed = -1; } else Mix(); return; } bool saved = seed >= 0; if (!saved && !Purse.memo && PlayerPrefs.HasKey("뽑기씨앗")) { seed = PlayerPrefs.GetInt("뽑기씨앗"); string s = PlayerPrefs.GetString("뽑기뜯음", ""); gone = new bool[100]; for (int i = 0; i < Mathf.Min(100, s.Length); i++) gone[i] = s[i] == '1'; saved = true; }
        int left = 0; if (saved) { Mix(); for (int i = 0; i < 100; i++) if (!gone[i]) left++; if (left < 12 || gone[System.Array.IndexOf(prize, 0)] && left < 70) saved = false; } if (!saved) { seed = Random.Range(0, 1000000); gone = new bool[100]; Mix(); left = 100; } Ae(saved ? Random.Range(0, 3) : Random.Range(12, 19)); Save();
    }
    static void Mix() { var r = new System.Random(seed); prize = new int[100]; int o = 0; for (int w = 0; w < 20; w++) for (int q = 0; q < Dung[w].n; q++) prize[o++] = w; for (int i = 99; i > 0; i--) { int j = r.Next(i + 1); (prize[i], prize[j]) = (prize[j], prize[i]); } }
    static void Save() { if (Purse.memo || gachi) return; var s = new char[100]; for (int i = 0; i < 100; i++) s[i] = gone[i] ? '1' : '0'; PlayerPrefs.SetInt("뽑기씨앗", seed); PlayerPrefs.SetString("뽑기뜯음", new string(s)); PlayerPrefs.Save(); }
    // 놀이만 할 때 진짜 판을 빼 두었다가 도로 넣음
    public static (int, bool[], int) Ppaedugi() { var a = (seed, gone, aim); seed = -1; gone = null; return a; } public static void Dollyeo((int, bool[], int) a) { (seed, gone, aim) = a; if (gone != null) Mix(); }

    // ── 종이 ── 붙은 딱지. D는 윗귀퉁이부터 벗겨진 길이, ta는 당겨진 정도(-1 도로 덮임, 0 늘어짐, 1 팽팽), sk는 옆으로 쏠린 만큼
    static readonly List<Vector3> vs = new List<Vector3>(), ns = new List<Vector3>(); static readonly List<Vector2> us = new List<Vector2>(); static readonly List<int> ts = new List<int>(); const float Pa = .20f, Pb = .66f, S0 = .05f, W0 = .12f;      // 등수 글씨가 찍힌 데(위에서부터), 손끝이 잡는 데
    static float Gi(float d) => Mathf.Lerp(34, 6, Mathf.Clamp01(d / (CH * .42f))) * Mathf.Deg2Rad; static readonly float Dm = CW * Mathf.Sin(6 * Mathf.Deg2Rad) + CH * Mathf.Cos(6 * Mathf.Deg2Rad);
    static Vector3 Jeom_(float s, float w, float d, float ta, float sk, out Vector3 n)
    {
        float g = Gi(d), sg = Mathf.Sin(g), cg = Mathf.Cos(g), qx = w * CW, qy = s * CH, u = qx * sg + qy * cg, e = qx * cg - qy * sg, l = d - u, z = .0005f, a = 0; if (l > 0)
        {
            float r = ta >= 0 ? Mathf.Lerp(.0060f, .0022f, ta) : Mathf.Lerp(.0060f, .016f, -ta), top = ta >= 0 ? Mathf.Lerp(2.42f, 3.02f, ta) : Mathf.Lerp(2.42f, .35f, -ta); a = Mathf.Min(l / r, top); float x = l - a * r; u = d - r * Mathf.Sin(a) - x * Mathf.Cos(a); z += r * (1 - Mathf.Cos(a)) + x * Mathf.Sin(a); n = V3(sg * Mathf.Sin(a), -cg * Mathf.Sin(a), Mathf.Cos(a)); e += sk * Mathf.Pow(l / Mathf.Max(.001f, d), 1.4f);
        }
        else { float k = Mathf.Clamp01(-l / .008f); z += .0021f * Mathf.Sin(s * Mathf.PI) * k; n = V3(0, .13f * Mathf.Cos(s * Mathf.PI) * k, 1).normalized; } return V3(u * sg + e * cg, -(u * cg - e * sg), z);
    }
    static float Naerin(float d, float ta) => -Jeom_(S0, W0, d, ta, 0, out _).y - S0 * CH;      // 잡은 데가 내려온 만큼
    Vector2 Gwi0(int i) { var c = Cell(i); return new Vector2(c.x - CW / 2 + W0 * CW, c.y + CH / 2 - S0 * CH); } Vector3 Gwi(int i) { var c = Cell(i); var p = Jeom_(S0, W0, D, ta, sk, out _); return V3(c.x - CW / 2 + p.x, c.y + CH / 2 + p.y, p.z); }
    static float[] Jul(int n) { var l = new List<float> { Pa, Pb }; for (int i = 0; i <= n; i++) l.Add(i / (float)n); l.Sort(); return l.ToArray(); } static readonly float[] Jul0 = Jul(5), Jul1 = Jul(34);
    static Vector2 Ap(int i, float s, float w) { var p = Px(i); return new Vector2((p.x + p.width * w) / 2048, 1 - (p.y + p.height * s) / 2048); }
    static Vector2 Dwi(int won, float s, float w, float mid) { float t = 1 - s, y = mid > Pb ? t / (1 - Pb) : mid > Pa ? (t - 1 + Pb) / (Pb - Pa) : (t - 1 + Pa) / Pa; if (mid > Pb || mid < Pa) won = 20; float x0 = won < 18 ? 1024 + won % 6 * 170 : 1412 + (won - 18) * 170, y0 = won < 18 ? 768 + won / 6 * 100 : 1080; return new Vector2((x0 + 2 + 165 * w) / 2048, 1 - (y0 + 2 + 95 * y) / 2048); }
    static void Nemo(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 na, Vector3 nc, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud) { int q = vs.Count; vs.Add(a); vs.Add(b); vs.Add(c); vs.Add(d); ns.Add(na); ns.Add(na); ns.Add(nc); ns.Add(nc); us.Add(ua); us.Add(ub); us.Add(uc); us.Add(ud); bool f = Vector3.Dot(Vector3.Cross(b - a, c - a), na) > 0; ts.Add(q); ts.Add(f ? q + 1 : q + 2); ts.Add(f ? q + 2 : q + 1); ts.Add(q + 1); ts.Add(f ? q + 3 : q + 2); ts.Add(f ? q + 2 : q + 3); }
    void Jongi(int i, float d, float ta, float sk, float[] jul, int nx)
    {
        var c = Cell(i); Vector3 P(float s, float w, out Vector3 n) { var p = Jeom_(s, w, d, ta, sk, out n); n.x = -n.x; return V3(-(c.x - CW / 2 + p.x), c.y + CH / 2 + p.y, .0137f + p.z); }
        for (int j = 0; j + 1 < jul.Length; j++) { float s0 = jul[j], s1 = jul[j + 1], mid = (s0 + s1) / 2; if (s1 - s0 < 1e-4f) continue; for (int k = 0; k < nx; k++) { float w0 = k / (float)nx, w1 = (k + 1) / (float)nx; var a = P(s0, w0, out var na); var b = P(s0, w1, out _); var e = P(s1, w0, out var nc); var f = P(s1, w1, out _); Nemo(a, b, e, f, na, nc, Ap(i, s0, w0), Ap(i, s0, w1), Ap(i, s1, w0), Ap(i, s1, w1)); if (d <= 0) continue; float o = .00025f; int g = prize[i]; Nemo(a - na * o, b - na * o, e - nc * o, f - nc * o, -na, -nc, Dwi(g, s0, w0, mid), Dwi(g, s0, w1, mid), Dwi(g, s1, w0, mid), Dwi(g, s1, w1, mid)); } }
    }
    // 뗀 종이. 등수가 +z를 봄
    void Jang_(int i, float bend)
    {
        Vector3 P(float s, float w, out Vector3 n) { float q = s - .5f; n = V3(0, -2 * bend * q / CH, 1).normalized; return V3((.5f - w) * CW, q * CH, bend * q * q); } int g = prize[i];
        for (int j = 0; j + 1 < Jul0.Length; j++) { float s0 = Jul0[j], s1 = Jul0[j + 1], mid = (s0 + s1) / 2; if (s1 - s0 < 1e-4f) continue; var a = P(s0, 0, out var na); var b = P(s0, 1, out _); var e = P(s1, 0, out var nc); var f = P(s1, 1, out _); Nemo(a, b, e, f, na, nc, Dwi(g, s0, 0, mid), Dwi(g, s0, 1, mid), Dwi(g, s1, 0, mid), Dwi(g, s1, 1, mid)); Nemo(a - na * .0003f, b - na * .0003f, e - nc * .0003f, f - nc * .0003f, -na, -nc, Ap(i, s0, 0), Ap(i, s0, 1), Ap(i, s1, 0), Ap(i, s1, 1)); } Into(jangM);
    }
    static void Into(Mesh m) { m.Clear(); m.SetVertices(vs); m.SetNormals(ns); m.SetUVs(0, us); m.SetTriangles(ts, 0); m.RecalculateTangents(); m.RecalculateBounds(); vs.Clear(); ns.Clear(); us.Clear(); ts.Clear(); }
    void Draw_(int skip = -1) { if (!sheet || gone == null) return; for (int i = 0; i < 100; i++) if (!gone[i] && i != skip) Jongi(i, hal[i], -.3f, 0, hal[i] > 0 ? Jul1 : Jul0, hal[i] > 0 ? 3 : 1); Into(sheet); foreach (var g in torn) Destroy(g); torn.Clear(); for (int i = 0; i < 100; i++) if (gone[i] || hal[i] > 0 || i == skip) { var c = Cell(i); torn.Add(Card(new Vector3(-c.x, c.y, .0131f), new Vector2(CW, CH), new Rect(1028 + (i * 7 + i / 10) % 4 * 96, 1082, 88, 138), body, Quaternion.identity).gameObject); } if (!cross[0]) return; for (int w = 0; w < 20; w++) { bool ok = false; for (int i = 0; i < 100 && !ok; i++) ok = !gone[i] && prize[i] == w; cross[w].gameObject.SetActive(!ok); if (w < Keun) wi[w].gameObject.SetActive(ok); } }

    // ── 손짓 ── 마우스가 간 만큼 손가락이 감
    Vector2 gan; bool jwi; float danT; string dan_ = "", step = ""; public string Dan => step; int want = -1; float kkok;
    void Sonip() { if (dan_ != step) { dan_ = step; danT = 0; } danT += dt; if (!Robot || Iyagi.nori == this) { gan = Sonnol.Gan; jwi = Sonnol.Jwi; return; } var mv = Vector2.zero; jwi = false; Siheom(.6f, danT, ref mv, ref jwi); gan = mv / 1080; }
    Vector2 Hwa(Vector3 w) { var v = Quaternion.Inverse(t.cam.shot.rotation) * (w - t.cam.shot.position); return new Vector2(v.x, v.y) / (Mathf.Max(.05f, v.z) * 2 * Mathf.Tan(t.cam.shotFov * .5f * Mathf.Deg2Rad)); }
    Vector2 Gan_(Vector3 p) { var w = Ttara.On(t.cam.shot.position, t.cam.shot.rotation, t.cam.shotFov, B(p.x, p.y, p.z), transform.forward, gan * .432f); return new Vector2(-Vector3.Dot(w, transform.right), w.y); }
    public void Siheom(float skill, float s, ref Vector2 mv, ref bool press)
    {
        float d = Mathf.Max(.001f, Real.Dt); if (step == "고르기")
        {
            if (want < 0 || gone[want]) { var g_ = golla.Split(','); if (golla != "" && jangsu < g_.Length && !gone[int.Parse(g_[jangsu])]) want = int.Parse(g_[jangsu]); else for (int k = 0; k < 900; k++) { want = Random.Range(0, 100); if (!gone[want] && (aim >= 0 && jangsu == 0 ? prize[want] == aim : prize[want] != 0)) break; } } var c = Cell(want); var v = (Hwa(B(c.x, c.y, .006f)) - Hwa(B(cur.x, cur.y, .006f))) * 1080; mv = Vector2.ClampMagnitude(v * .35f, Mathf.Lerp(420, 1300, skill) * d); kkok = v.magnitude < 8 && at == want ? kkok + d : 0; press = kkok > .06f && s > .45f;
        }
        else if (step == "뜯기") { press = true; if (mak) { float q = Mathf.Floor(s * 11); mv = new Vector2(Mathf.PerlinNoise(q * 3.7f, .3f) - .5f, Mathf.PerlinNoise(.7f, q * 5.3f) - .5f) * (9000 * d); } else mv = new Vector2(26 * Mathf.Sin(s * 5), -Mathf.Lerp(130, 420, skill) * (.45f + .9f * Mathf.Abs(Mathf.Sin(s * 4.1f))) * (al_ > .12f && al_ < .5f ? .45f : 1)) * d; }
    }

    // ── 고르고 뜯기 ── D 벗겨진 길이, F 손가락이 가려는 데. 종이는 안 늘어나서 다 당겨지면 조금씩 찌직 뜯김
    int at = -1, jangsu, blank; float D, ta, sk, nolT, dugT, ppa, jjT, ppT, peek; Vector2 F; bool held, need, geuman, illi; readonly float[] mung = new float[2]; int mu; float st;
    IEnumerator Tteutgi_()
    {
        step = "고르기"; hs = 0; gs = 0; at = -1; held = false; st = 0; need = true; geuman = false; want = -1; float x = 0, lift = 0; bool m1 = false, m2 = false; while (true)
        {
            float d = dt; x += d; Sonip(); if (at >= 0 && gone[at]) { bool jam = held; held = false; at = -1; hs = 0; step = "고르기"; need = true; Draw_(); t.talk.Hint("왼쪽 단추", "뜯기", "E", "그만"); if (jam) Say("야, 내가 뜯고 있었잖아."); } if (!jwi) need = false; if (!held)
            {
                cur += Gan_(V3(cur.x, cur.y, .006f)); cur = new Vector2(Mathf.Clamp(cur.x, -BW / 2 + .012f, BW / 2 - .012f), Mathf.Clamp(cur.y, -.375f, .19f)); int k = -1; float bd = .045f; for (int i = 0; i < 100; i++) if (!gone[i]) { float q = (Cell(i) - cur).magnitude - (i == at ? .004f : 0); if (q < bd) { bd = q; k = i; } } if (k != at) { at = k; lift = 0; Draw_(at); Snd("sarak", .13f, R(1.6f, 1.9f)); }
                lift = Mathf.Min(1, lift + d / .12f); if (at >= 0) { D = Mathf.Max(hal[at], .0098f * S(lift)); ta = Mathf.Lerp(-.8f, -.40f + .10f * Mathf.Sin(Time.time * 9), S(lift)); sk = 0; } peek = Mathf.Lerp(peek, 0, 1 - Ex(6, d));
                if (jwi && !need && at >= 0 && x > .15f) { held = true; if (jeok) Debug.Log($"[뜯] 잡음 {at} 바람 {want} cur {cur} x {x:0.00}"); step = "뜯기"; hs = 1; nolT = ppa = 0; dugT = .3f; F = Gwi0(at) - new Vector2(0, Naerin(D, ta)); { var r_ = new System.Random(seed + at * 7); mung[0] = Dm * (.26f + .10f * (float)r_.NextDouble()); mung[1] = Dm * (.60f + .10f * (float)r_.NextDouble()); mu = D > mung[1] ? 2 : D > mung[0] ? 1 : 0; } t.talk.Hint(); Snd("tok", .18f, 1.9f); if (jangsu == 0 && !card && Sibeom.Cheoeum("뜯기")) card = Sibeom.Pyeo(t.talk, "뜯기", "딱지 잡고", "누른 채 아래로", Sibeom.Kkeulgi, 2.0f, true); } if (!m1 && gu && x > .7f && jangsu > 0) { m1 = true; Mal("맨 밑에 거 해 봐.", "그 옆에 거 해 봐.", "나 같으면 딴 거 한다."); }
                if (x > .3f && (Pad.Use || Pad.Back)) { geuman = true; yield break; }
            }
            else
            {
                var g = Gan_(Gwi(at)); F += g; var o = Gwi0(at); ppa = Mathf.Lerp(ppa, -g.y / Mathf.Max(.001f, d), 1 - Ex(14, d)); nolT = Mathf.Max(0, nolT + Mathf.Abs(g.x) * .5f + Mathf.Max(0, g.y) - .10f * d); F = new Vector2(Mathf.Clamp(F.x, o.x - .016f, o.x + .016f), Mathf.Min(F.y, o.y + .004f)); float y = o.y - F.y, can = .75f * d + .001f; int rip = 0; bool tuk = false;
                while (can > 0 && D < Dm)
                {
                    bool m_ = mu < 2 && D > mung[mu]; float th = D > Dm - .007f ? .010f : m_ ? .013f : jjT; st = Mathf.Lerp(st, m_ || D > Dm - .007f ? Mathf.Clamp01((y - Naerin(D, 1)) / th) : 0, .5f); if (Naerin(D, 1) + th >= y) break; if (m_) { mu++; tuk = true; D += .007f; } float q = R(.0030f, .0056f); D += q; can -= q; rip++; jjT = R(0, .0022f);
                }
                if (st > .45f && ppT <= 0) { ppT = .5f; Snd(Ppigeok, .30f, R(.95f, 1.15f)); } ppT -= d; if (tuk) { st = 0; Meom(.035f); Snd(Jjijik(), .95f, .72f); Snd(Tok_, .30f, .8f); shk = Mathf.Max(shk, .0045f); Tteol(.4f, .07f); bdx.v += 16; bdz.v -= 14; him.v -= 3; }
                if (rip > 0) { Snd(Jjijik(), Mathf.Clamp(.30f + 2.2f * ppa, .3f, .95f), R(.85f, 1.1f) + .25f * Mathf.Clamp01(ppa * 3)); shk = Mathf.Max(shk, .0010f + .0016f * D / Dm); Tteol(.12f + .2f * D / Dm, .04f); him.v += 1.6f; if (card && D > Dm * .3f) card.Jal(); }
                float a = -1, b_ = 1; for (int i = 0; i < 14; i++) { float c = (a + b_) / 2; if (Naerin(D, c) < y) a = c; else b_ = c; } ta = (a + b_) / 2; sk = 0; sk = F.x - Gwi(at).x; peek = Mathf.Lerp(peek, D / Dm, 1 - Ex(8, d)); float al = (D - .015f) / CH;
                if (al > .10f && ppa < .16f && (dugT -= d) < 0) { dugT = Mathf.Lerp(.60f, .34f, al); Snd(Dugeun, .30f + .45f * al, 1); him.v += 1.2f; } if (!m2 && gu && al > .34f && ppa < .16f) { m2 = true; if ((prize[at] == 0 || prize[at] is > 8 and < 19 && Random.value < .5f) && !illi) { illi = true; Mal("어? 1등 아냐?"); }      /* 1만 보이면 1등인지 11등인지 모름 */ else if (Random.value < .5f) Mal("몇 등이냐?", "야, 손 치워 봐. 안 보이잖아."); }
                if (D >= Dm) yield break; if (nolT > .085f || !jwi) { bool pp = jwi; if (jeok) Debug.Log($"[뜯] 놓음 {jwi} nolT {nolT:0.000} D {D:0.0000} y {y:0.0000} t {danT:0.00}"); hal[at] = D; held = false; hs = 0; step = "고르기"; x = 0; cur = Gwi(at); if (pp) { need = true; Snd(Palrak, .7f); m.Pyo("aya", .4f); shk = .004f; } st = 0; t.talk.Hint("왼쪽 단추", "뜯기", "E", "그만"); }
            }
            m.Pyo(held ? st > .35f ? "him" : al_ > .16f ? "eo" : "jip" : null); if (gm) gm.Pyo(held && al_ > .16f ? "eo" : null); if (at >= 0) { Jongi(at, D, ta, sk, Jul1, 4); Into(hot); } hotT.gameObject.SetActive(at >= 0); Han(); yield return null;
        }
    }
    float al_ => (D - .015f) / CH; void Mal(params string[] s) { if (!gm) return; t.talk.pinned = hs == 1 ? gu.HeadBone : null; t.talk.pinAt = new Vector2(-t.talk.Half.x + 210, t.talk.Half.y - 190); t.talk.Tell(gu.HeadBone, Duel.Fresh(s), false, true); }

    // ── 나옴 ── 돌아서서 보여 줌. 꽝이면 사탕이 날아와 이마에 맞고, 뭐가 나오면 받아서 듦
    int won; float kt, gk; bool itda, said, gave, matda, jap_; Transform gift; Vector3 jp0, ga, gb; Quaternion jq0; IEnumerator Nagi()
    {
        int i = at; won = prize[i]; nawa += $" {won + 1}등"; gone[i] = true; hal[i] = 0; machim = Time.time; Save(); bonae?.Invoke(i, won); Purse.Money(-100); Dogam.Norida("종이 뽑기", () => t && t.walk.busy); Meom(.06f); Snd(Tok_, .9f); Snd("coin", .3f, 1.2f); Tteol(.5f, .09f); shk = .006f; { var g_ = Gwi(i); jp0 = m.t.transform.InverseTransformPoint(Bp(g_.x, g_.y, g_.z)); } jq0 = Quaternion.LookRotation(D_(.2f, .25f, 1), Vector3.up); bdx.v += 26; bdz.v -= 20; st = 0; t.talk.pinned = null; Draw_(); hotT.gameObject.SetActive(false); jangT.gameObject.SetActive(true); jangsu++; held = false; at = -1;
        step = "뽑았다"; hs = 2; gs = 1; kt = gk = 0; said = gave = matda = jap_ = false; cPal.Put(0); m.Pyo("eo"); m.Eol(3); if (gm) gm.Pyo("eo"); var r = Seo_(cur.x); Dora(m, p0, V3(Mathf.Clamp(r.x, -.20f, -.10f), 0, won == 4 ? .90f : won < Keun ? .68f : .42f), 97); if (gm) Dora(gm, p1, V3(-.53f, 0, .68f), 72); m.Jja(Mom4, Son4, .20f); float T0 = won == 0 ? .95f : .50f, T1 = T0 + (won == 0 ? 1.2f : won == Sa ? .55f : .75f); int k_ = Dung[won].k; itda = won >= Keun && k_ >= 0 && Purse.Have(k_) > 0; while (true)
        {
            float d = dt; kt += d; Sonip(); Jang_(i, .030f * Mathf.Exp(-kt * 5) * Mathf.Sin(kt * 40) + .012f); if (!said && kt > T0) { said = true; blank = won == Sa ? blank + 1 : 0; if (won == Sa) { m.Pyo("ul"); m.Eol(4); Snd("aww", .35f); Say(blank > 1 ? "아 또 사탕이야." : "아, 그 옆에 거 뜯을걸.", blank > 1 ? "사탕만 있는 거 아냐?" : "내 백 원……."); gs = 2; if (gm) gm.Pyo("heh"); } else { m.Pyo(null); m.Eol(itda ? 0 : 2); Snd(won == 0 ? "win" : "yay", won == 0 ? .8f : .4f); if (won == 0) { Snd("yay", .6f); Say("나 1등 뽑았다!"); StartCoroutine(Fuss()); } else if (won < Keun) { Snd("yay", .5f); Say($"와 {won + 1}등!"); StartCoroutine(Fuss()); } else if (itda) Say("아 이거 집에 있는데.", "또 이거야?"); else if (won < 10) Say($"오 {Ireum(won)}!"); else Say($"{won + 1}등은 뭐 줘요?", $"아저씨, {won + 1}등이요."); gs = 3; } }
            if (!gave && kt > T1)
            {
                gave = true; gk = 0; if (owner) { t.talk.pinned = owner; t.talk.pinAt = new Vector2(t.talk.Half.x - 210, 60); } Boss(won == 0 ? "허, 그게 나왔네." : won == 3 ? "두 자루니까 하나는 친구 줘라." : won < Keun ? $"{won + 1}등 하나밖에 없는 건데." : k_ is 8 or 42 or 45 ? "색깔은 못 고른다." : $"자, {Ireum(won)}."); gift = won == 3 ? Kal2(null, 58) : Gaun(k_ < 0 ? Goods(new[] { "c0", "c2", "c3" }[Random.Range(0, 3)], null, 2.2f) : Mul(k_, null)); if (won < Keun) wi[won].gameObject.SetActive(false); var c = t.cam.shot; ga = c.position + c.rotation * V3(won < Keun ? .78f : .50f, .02f, won < Keun ? .80f : .62f); if (k_ >= 0) Purse.Give(k_, won == 3 ? 2 : 1); Snd("hwik", .22f, 1.5f);
            }
            if (gave) { gk += d; if (Seonmul(d)) break; } Han(); yield return null;
        }
        if (gm) { if (won == Sa) Mal("하나만 더 뜯어 봐. 내가 골라 줄게.", "그러니까 나 시켰으면 됐잖아."); else Mal("야, 그거 나랑 바꾸자.", "내가 옆에 있어서 나온 거잖아."); } for (float s = 0; s < (won == Sa ? .5f : .7f); s += dt) { Han(); yield return null; }
        t.talk.pinned = null; if (gift) Destroy(gift.gameObject); gift = null; jangT.gameObject.SetActive(false); m.Pyo(null); m.Eol(0); m.t.bogi = null; if (gm) gm.Pyo(null);
    }
    static Transform Gaun(Transform g) { var r = g.GetComponentInChildren<Renderer>(); var o = new GameObject("받은 것").transform; o.SetPositionAndRotation(r ? r.bounds.center : g.position, Quaternion.identity); g.SetParent(o, true); return o; }
    Vector3 Ima_ => m.Head + m.t.transform.forward * .165f + Vector3.up * .045f; Vector3 Sonba(float x, float y, float z) => m.t.transform.TransformPoint(V3(x, y, z)); // 큰 상품마다 드는 법: 놓인 방향, 두 손 사이 반, 손에서 물건 가운데까지, 손바닥으로 받치나
    (Quaternion q, float sa, float ol, bool bat) Deul_ => won switch { 0 => (Quaternion.Euler(0, 90, 0), .115f, .118f, true), 1 => (Quaternion.identity, .055f, .11f, false), 2 => (Quaternion.Euler(0, 90, 0), .125f, .085f, true), 3 => (Quaternion.identity, .159f, .254f, false), _ => (Quaternion.identity, .034f, .045f, false) };
    float Hoe => (won == 1 ? 26 : 9) * Mathf.Sin(gk * 3); Vector3 Pal1 => won < Keun ? Sonba(0, Mathf.Lerp(.80f, 1.30f, cPal.x), Mathf.Lerp(.27f, .10f, cPal.x)) : Sonba(-.10f, Mathf.Lerp(.80f, .97f, cPal.x), .25f);
    // 날아오는 것. 다 끝나면 참
    bool Seonmul(float d)
    {
        var g = gift; if (won == Sa)
        {
            const float A = .34f, Bb = .36f; if (gk < A) { float u = gk / A; g.position = Vector3.Lerp(ga, Ima_, u) + Vector3.up * .10f * 4 * u * (1 - u); g.Rotate(900 * d, 600 * d, 0, Space.Self); m.t.bogi = u > .4f ? g.position : (Vector3?)null; return false; } if (!matda) { matda = true; gb = Ima_; m.Pyo("aya"); Snd(Ima, .8f); Snd("tok", .4f, 1.3f); him.v -= 9; shk = .005f; Tteol(.5f, .08f); Meom(.05f); m.t.bogi = null; if (gm) gs = 2; }
            float v = Mathf.Clamp01((gk - A) / Bb); if (v < 1) { g.position = Vector3.Lerp(gb, Pal1 + Vector3.up * .02f, v) + Vector3.up * .11f * 4 * v * (1 - v); g.Rotate(500 * d, 300 * d, 0, Space.Self); return false; } if (!jap_) { jap_ = true; Snd("teok", .35f, 1.5f); m.Pyo("meong"); } float w = Mathf.Clamp01((gk - A - Bb - .32f) / .24f); g.position = Vector3.Lerp(Pal1 + Vector3.up * .02f, m.Lips, S(w)); if (w >= 1 && g.gameObject.activeSelf) { g.gameObject.SetActive(false); Snd("tagak", .4f, 1.6f); m.Pyo("heh"); } ip1 = w; return gk > A + Bb + .32f + .24f + .1f;
        }
        bool kn = won < Keun; var du = Deul_; float T = kn ? .55f : .42f, k = Mathf.Clamp01(gk / T); if (k < 1) { g.position = Vector3.Lerp(ga, Pal1 + Vector3.up * (kn ? du.ol * .6f : .03f), S(k)) + Vector3.up * (kn ? .04f : .12f) * 4 * k * (1 - k); g.rotation = m.t.transform.rotation * Quaternion.Euler(0, (kn ? 70 : 180) * (1 - k) + (kn ? 0 : 12), kn ? 0 : 260 * (1 - k)) * (kn ? du.q : Quaternion.identity); m.t.bogi = g.position; return false; } if (!jap_) { jap_ = true; Snd("teok", .45f, kn ? 1 : 1.35f); him.v -= kn ? 5 : 3; if (!kn) m.t.bogi = null; } bool bo = kn && gk < T + .50f; m.t.bogi = bo ? g.position : (Vector3?)null; cPal.To(bo ? 0 : 1, 2.4f, .55f, d); g.SetPositionAndRotation(Pal1 + Vector3.up * (kn ? du.ol * Mathf.Lerp(.6f, 1, cPal.x) : .035f), m.t.transform.rotation * (kn ? Quaternion.Euler(0, Hoe, 0) * du.q : Quaternion.Euler(0, 12 + 30 * Mathf.Sin(gk * 3), 0))); return gk > T + (won == 0 ? 2.9f : kn ? 2.3f : .75f);
    }
    float ip1;

    // ── 몸 ──
    NolMom m, gm; int hs, gs, hsW = -1; Chul him, cUp, cHim, cPal, g0, g1, g2; Chul3 foc; readonly Vector3[] hp = new Vector3[2], hn = new Vector3[2], hz = new Vector3[2]; readonly float[] hg = new float[2], hk = { 400, 400 };
    class Pol { public Vector3 a, b; public float ya, yb, t = 1; public float J => t < 1 ? 4 * t * (1 - t) : 0; } readonly Pol p0 = new Pol(), p1 = new Pol(); void Dora(NolMom w, Pol p, Vector3 to, float yaw) { p.a = w.t.transform.position; p.b = B(to.x, 0, to.z); p.b.y = p.a.y; p.ya = w.t.transform.eulerAngles.y; p.yb = Yaw + yaw; p.t = 0; }
    void Pol_(NolMom w, Pol p, float d) { if (!w || p.t >= 1) return; p.t = Mathf.Min(1, p.t + d / .30f); w.t.transform.SetPositionAndRotation(Vector3.Lerp(p.a, p.b, S(p.t)), Quaternion.Euler(0, Mathf.LerpAngle(p.ya, p.yb, S(p.t)), 0)); if (p.t >= 1) Snd("tok", .18f, w == m ? .7f : .6f); }
    // 오른쪽 아래는 옆에 선 나무 매대가 가림. 그때는 카메라가 매대 안쪽(x .335)으로 붙음
    static float Mae(float y) => S((-.02f - y) / .05f);
    static Vector3 Seo_(float x) => V3(Mathf.Clamp(x + sx, -.34f, -.02f), 0, sz);
    // 고르고 뜯는 몸. 딱지 높이만큼 까치발을 들거나 허리를 굽히거나 쪼그림. 입이 딱지 코앞에 가 있음
    void Mom3(Ttwigi.TamNol q, float d)
    {
        var c = held && at >= 0 ? Cell(at) : cur; var f = foc.To(V3(c.x, c.y, 0), 2.5f, .8f, d); float lo = Mathf.Clamp01((-.08f - f.y) / .22f), my_ = by - .055f * lo, h = 1.045f - (Nop + f.y + my_), up = Mathf.Clamp(-h, 0, .10f), k = Mathf.Clamp01(h / .30f), dr = Mathf.Max(0, h - .085f * k), sq = Mathf.Clamp01((dr - .10f) / .22f), e = him.To(0, 5, .35f, d), p = cHim.To(held ? peek : 0, 3, .8f, d), w = Mathf.Sin(Time.time * 2.1f), kk = Mathf.Max(0, up + .055f * sq + .05f * p0.J);
        q.Eong(.008f * w, up * .97f - .012f - dr + .05f * p0.J, -.01f - .13f * k - .02f * sq); q.Deung(Mathf.Lerp(12, 33, k) + 3 * p + e, -4 * p, 2 * w); q.Gogae(-Mathf.Lerp(6, 24, k) - 12 * sq + 5 * p - .6f * e, ehy - sy + 16 * Mae(f.y) * Mathf.Clamp01((f.x + .06f) / .15f), 4 * w * (1 - p) - 5 * p); for (int i = 0; i < 2; i++) { q.Kkachi(i, .04f + .03f * sq, i == 0 ? -.02f : .02f, kk, 12 + 14 * sq); float s = i == 0 ? 1 : -1; q.a.pole[i] = V3(Mathf.Lerp(.2f, .9f, sq) * s, 0, 1).normalized; }
        q.ip = B(f.x + bx + .012f * p, f.y + my_, bz - .010f * p); q.ipW = 1;
    }
    void Dae(Ttwigi.TamNol q, int i, Vector3 a, Vector3 n, Vector3 z, float g, Vector3 el, float d) { float s = 1 - Mathf.Exp(-hk[i] * d); hk[i] = Mathf.Min(400, hk[i] + d * 420); hp[i] = Vector3.Lerp(hp[i], a, s); hn[i] = Vector3.Slerp(hn[i], n, s); hz[i] = Vector3.Slerp(hz[i], z, s); hg[i] = Mathf.Lerp(hg[i], g, s); q.Son(i, hp[i], hn[i], hz[i], hg[i], el); }
    void Bakkum(Ttwigi.TamNol q) { if (hsW == hs) return; if (hsW < 0) for (int i = 0; i < 2; i++) { hp[i] = q.Spot(Jase.Hand + 3 * i, Vector3.zero); hn[i] = Vector3.down; hz[i] = q.To(0, 0, 1); } hsW = hs; hk[0] = hk[1] = 16; }
    // 엄지랑 검지가 만나는 데가 tip에 가게. 손바닥 한가운데에서 9mm 앞, 14mm 안쪽, 19mm 검지 쪽
    void Kkeut(Ttwigi.TamNol q, int i, Vector3 tip, Vector3 n, Vector3 z, float g, Vector3 el, float d) { n = Vector3.ProjectOnPlane(n, z).normalized; Dae(q, i, tip - z * .009f - n * .014f - Vector3.Cross(n, z) * (i == 0 ? .019f : -.019f), n, z, g, el, d); }
    void Son3(Ttwigi.TamNol q, float d)
    {
        Bakkum(q); var c = held && at >= 0 ? Gwi(at) : V3(cur.x, cur.y, .012f); float p = held ? D / Dm : 0; if (held && hk[0] > 120) hk[0] = 400; var zz = D_(.24f, Mathf.Lerp(.72f, .86f, p), Mathf.Lerp(-.62f, -.45f, p)); Kkeut(q, 0, Bp(c.x, c.y, c.z) - zz * .010f, D_(-.75f, Mathf.Lerp(-.15f, .05f, p), -.55f), zz, held ? .32f : .24f, q.To(.65f, -.75f, -.1f), d);
        var f = foc.x; float w = S((-.16f - f.y) / .10f); Dae(q, 1, Bp(Mathf.Max(f.x - .30f, -.215f), f.y - .18f + .33f * w, .002f), D_(0, 0, -1), D_(.2f, 1, 0), 0, q.To(-.75f, -.65f, 0), d);
    }
    // 돌아서서 보여 주는 몸
    void Mom4(Ttwigi.TamNol q, float d)
    {
        float e = him.To(0, 5, .3f, d), sil = said && won == Sa ? 1 : 0, joa = said && won < Sa && !itda ? 1 : 0, k = cHim.To(sil, 2.4f, .7f, d), y = kt - (won == 0 ? .95f : .50f), h = joa > 0 ? Mathf.Abs(Mathf.Sin(Mathf.Clamp(y, 0, won == 0 ? 3.2f : .8f) / .4f * 3.1416f)) : 0, pop = Mathf.Exp(-kt * 6), up = cUp.To(0, 3, .8f, d);
        q.Eong(.012f * Mathf.Sin(kt * 5) * joa, .07f * p0.J + .065f * h - .030f * k, -.01f); q.Deung(5 - 9 * pop - 4 * h + 11 * k - .5f * e, 0, 3 * k); q.Gogae(1 - 8 * pop - 6 * h + 15 * k + 1.9f * e, 0, 5 * h * joa + 6 * k); for (int i = 0; i < 2; i++) q.Bal(i, .04f, .06f * p0.J + .065f * h, i == 0 ? .02f : -.02f, 24 * p0.J + 26 * h, 14, .3f);
    }
    void Son4(Ttwigi.TamNol q, float d)
    {
        Bakkum(q); float a = S(kt / .30f), sil = cHim.x, b2 = gave ? S(gk / .20f) : 0; bool ro_ = won < Keun; var du = Deul_; var rq = m.t.transform.rotation * Quaternion.Euler(0, jap_ ? Hoe : 0, 0); Vector3 Jul_(float s) => Pal1 + rq * new Vector3(s * du.sa, 0, 0); Vector3 Sn_(float s) => du.bat ? rq * new Vector3(-s * .30f, .95f, 0) : rq * new Vector3(-s, .1f, 0); Vector3 Sz_(float s) => du.bat ? rq * new Vector3(s * .25f, .05f, .95f) : rq * new Vector3(0, won == 3 ? .25f : .5f, .9f); float sg = won == 3 ? .92f : du.bat ? .12f : .30f; hk[0] = 400; var tip = q.Me.TransformPoint(Vector3.Lerp(Vector3.Lerp(jp0, V3(.036f, .845f, .285f), a), V3(.14f, .57f, .18f), won == Sa ? S(sil) : b2) + Vector3.up * .04f * Mathf.Sin(a * 3.1416f)); var rot = Quaternion.Slerp(jq0, Quaternion.LookRotation((t.cam.shot.position - tip).normalized, Vector3.up) * Quaternion.Euler(-8, 0, 3), a); float sc = Mathf.Lerp(1, 2.0f, a) * (won < Sa ? 1 - S((gk - .1f) / .25f) : 1), hw = CW * sc / 2 - .005f, hh = CH * sc / 2 - .012f * sc / 2; var pos = tip - rot * V3(hw, -hh, 0); jangT.SetPositionAndRotation(pos, rot); jangT.localScale = Vector3.one * Mathf.Max(.001f, sc);
        Kkeut(q, 0, tip, q.To(-.75f, .1f, -.4f), q.To(-.25f, .75f, .6f), .34f, q.To(.8f, -.6f, 0), d);
        if (!gave && !(won == Sa && said)) Kkeut(q, 1, Vector3.Lerp(q.Me.TransformPoint(-.12f, .72f, .2f), pos + rot * V3(-hw, -hh, 0), S((kt - .10f) / .22f)), q.To(.75f, .1f, -.4f), q.To(.25f, .75f, .6f), .34f, q.To(-.8f, -.6f, 0), d);
        else if (won == Sa) { var p = Vector3.Lerp(Pal1, m.Lips - q.To(.03f, .05f, -.02f), S(ip1)); Dae(q, 1, gave ? p : q.Me.TransformPoint(-.16f, .60f, .10f), gave ? Vector3.up * .92f + q.To(0, 0, .35f) : q.To(1, 0, 0), gave ? q.To(.80f, .05f, .55f) : q.To(.5f, .1f, .85f), gave ? 0 : .2f, q.To(-.85f, -.5f, 0), d); }
        else Dae(q, 1, ro_ ? Jul_(-1) : Pal1, ro_ ? Sn_(-1) : Vector3.up * .92f + q.To(0, 0, .35f), ro_ ? Sz_(-1) : q.To(.80f, .05f, .55f), ro_ ? sg : 0, q.To(-.85f, -.5f, 0), d); if (ro_ && gave) Dae(q, 0, Jul_(1), Sn_(1), Sz_(1), sg, q.To(.85f, -.5f, 0), d);
    }
    // 구경하는 애. 0 같이 들여다봄, 1 종이 봄, 2 킥킥, 3 부러움
    void Gu_(Ttwigi.TamNol q, float d)
    {
        var c = foc.x; float h = hs < 2 ? Mathf.Max(0, .90f - (Nop + c.y + .10f)) : 0, k = Mathf.Clamp01(h / .25f), su = g0.To(hs < 2 ? 14 + 14 * k + 6 * peek : gs == 2 ? 6 : 20, 2.5f, .7f, d), dr = g1.To(Mathf.Max(0, h - .07f * k), 2.5f, .8f, d), kk = Mathf.Max(0, g2.To(hs < 2 ? Mathf.Clamp(-(.90f - Nop - c.y - .10f), 0, .07f) : gs == 3 ? .05f : 0, 2.5f, .7f, d)), w = gs == 2 ? Mathf.Abs(Mathf.Sin(Time.time * 13)) : 0, y = q.Sec * 1.1f;
        q.Eong(.012f * Mathf.Sin(y), kk * .95f - .012f - dr - .018f * w + .05f * p1.J, -.08f * k); q.Deung(su + 5 * w, 0, 3 * Mathf.Sin(y * .7f)); q.Gogae(-su * .4f - 4 * w, 0, 5 * Mathf.Sin(y * .9f)); for (int i = 0; i < 2; i++) q.Kkachi(i, .04f, i == 0 ? .03f : -.03f, kk + .05f * p1.J, 12); gm.t.bogi = hs < 2 ? B(c.x, c.y, 0) : gs == 1 ? jangT.position : gs == 3 && gift ? Vector3.Lerp(gift.position, t.cam.shot.position, .3f) : m.Head;
    }
    void GuSon(Ttwigi.TamNol q, float d) { if (hs == 2) for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; if (gs == 2) q.Son(i, q.Spot(Jase.Spine, V3(.05f * s, .035f, .125f)), q.To(-.2f * s, 0, -1), q.To(-s, .1f, -.1f), .1f, q.To(.8f * s, -.4f, .1f)); else q.Son(i, q.Spot(Jase.Chest, V3(.075f * s, .02f, .17f)), q.To(-.8f * s, 0, -.4f), q.To(-.2f * s, .9f, .3f), .8f, q.To(.8f * s, -.6f, 0)); } else for (int i = 0; i < 2; i++) { float s = i == 0 ? 1 : -1; q.Son(i, q.To(.12f * s, .50f - .3f * g1.x, .16f) + q.Me.position, q.To(0, -.8f, -.5f), q.To(-.1f * s, -.5f, .8f), .2f, q.To(.9f * s, 0, -.2f)); } }

    // 못에 걸린 판이라 당기는 만큼 들썩임
    Chul bdx, bdz; void Pan_(float d) { bdx.To(-.7f * st, 5.5f, .20f, d); bdz.To(-.45f * st, 6.5f, .20f, d); var q = Quaternion.Euler(Mathf.Clamp(bdx.x, -1.6f, .5f), 0, Mathf.Clamp(bdz.x, -1.2f, 1.2f)); var o = V3(0, BH / 2, 0); body.localRotation = q; body.localPosition = o - q * o; }

    // ── 한 장 ──
    float meom, shk, tteT; Vector3 kp, kl; float kf; Sibeom card; void Meom(float s) => meom = Mathf.Max(meom, s); void Tteol(float k, float s) { if (Pad.Gm == null) return; Pad.Gm.SetMotorSpeeds(.5f * k, .9f * k); tteT = s; }
    void Han(bool cut = false)
    {
        float r = Real.Dt; if (meom > 0) { meom -= r; Time.timeScale = meom > 0 ? .02f : 1; } if (tteT > 0 && (tteT -= r) <= 0) Pad.Gm?.SetMotorSpeeds(0, 0); if (hs < 2 && p0.t >= 1) { var c = held && at >= 0 ? Cell(at) : cur; var s = Seo_(c.x); if (Mathf.Abs(s.x - Vector3.Dot(m.t.transform.position - transform.position, -transform.right)) > .085f) { Dora(m, p0, s, sy); if (gm) Dora(gm, p1, V3(s.x + gx - sx, 0, gz), gy); } } Pol_(m, p0, dt); Pol_(gm, p1, dt); Pan_(dt);
        Vector3 p, l; float f, v = hs == 1 ? 4.5f : hs == 0 ? 3.5f : 6; if (hs == 2) { p = V3(ox, oy - Nop, oz); l = V3(ux, uy - Nop, uz); f = fo; if (won < Keun) { float zz = won == 4 ? .50f : .30f; p.z += zz; l.z += zz - .04f; if (!gave) l.y -= .05f; } if (won < Keun && gave) { f += won == 3 ? 30 : 23; l.y += won == 3 ? .30f : .20f; } } else if (hs == 1) { var c = Cell(Mathf.Max(0, at)); float e = S(peek); float x = c.x + tx - .08f * e, w = Mae(c.y) * Mathf.Max(0, x - .335f); p = V3(x - w, Mathf.Max(c.y + ty, .91f - Nop + .25f * Mathf.Max(0, c.x)), tz - .03f * e + .10f * w); l = V3(c.x + mx + .004f * e - .06f * w, c.y + my, mz); f = Mathf.Lerp(fu, fu2, e) + 30 * w; } else { var c = new Vector2(cur.x * .35f, -.10f + .5f * (cur.y + .10f) - .35f * Mathf.Max(0, -.10f - cur.y)); float x = c.x + cx, w = Mae(cur.y) * S((cur.x + .055f) / .06f) * Mathf.Max(0, x - .335f); p = V3(x - w, Mathf.Max(c.y + cy, 1.08f - Nop + .25f * Mathf.Max(0, cur.x)), cz + .20f * w); l = V3(c.x + lx - .05f * w, c.y + ly, lz); f = fv + 18 * w; }
        float k = cut ? 1 : 1 - Mathf.Exp(-v * r); kp = Vector3.Lerp(kp, p, k); kl = Vector3.Lerp(kl, l, k); kf = Mathf.Lerp(kf, f, k); shk = Mathf.Lerp(shk, 0, 1 - Mathf.Exp(-9 * r)); var o = Random.insideUnitSphere * shk; var P = B(kp.x + o.x, kp.y + o.y, kp.z + o.z); t.cam.shot = new Pose(P, Quaternion.LookRotation(B(kl.x + o.y * .5f, kl.y + o.z * .5f, kl.z) - P)); t.cam.shotFov = kf; t.cam.shooting = true; if (cut) t.cam.Cut();
    }
    // 화면을 가리고 선 애는 노는 동안만 안 그림
    readonly List<Renderer> garim = new List<Renderer>(); void Garim() { foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) { if (f == b || f == gu) continue; foreach (var c in new[] { B(cx, 0, cz), B(ox, 0, oz), B(.3f, 0, .5f) }) { var d = f.transform.position - c; d.y = 0; if (d.magnitude > .55f) continue; foreach (var r in f.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; garim.Add(r); } break; } } }

    protected override bool Walks => false;
    protected override IEnumerator Do()
    {
        if (gone == null) yield break; if (t.Holding) { Say("손에 이거 들고는 못 뜯는데."); yield return W(.8f); yield break; } if (Purse.Won < 100) { yield return t.Go(stand, Face); Say("백 원만 있으면 뽑는데."); yield return W(.5f); Boss("돈 없으면 구경만 해라."); yield return W(1.2f); yield break; }
        cur = new Vector2(.01f, .07f); foc.Put(V3(cur.x, cur.y, 0)); var s0 = Seo_(cur.x); yield return t.Go(B(s0.x, -Nop, s0.z), Yaw + sy); Hud(true); Garim(); m = NolMom.On(b); hsW = -1; hs = 0; him.Put(0); cHim.Put(0); p0.t = p1.t = 1; peek = 0; m.Jja(Mom3, Son3, .22f); if (gu) { gm = NolMom.On(gu); gm.Put(B(s0.x + gx - sx, -Nop, gz), Yaw + gy); gm.Jja(Gu_, GuSon, .2f); } else gm = null; if (!gu) Boss("백 원에 한 장이다.", "뜯고 나서 무르기 없다."); jangsu = blank = 0; illi = false; Han(true); while (true)
        {
            t.talk.Hint("왼쪽 단추", "뜯기", "E", "그만"); yield return Tteutgi_(); t.talk.Hint(); if (geuman) break; yield return Nagi(); if (jang > 0 && jangsu >= jang || Robot && Iyagi.nori != this && jangsu >= 2) break; if (Purse.Won < 100) { Say("아, 그게 마지막 백 원이었네."); for (float s = 0; s < .9f; s += dt) { Han(); yield return null; } break; }
            hs = 0; var r = Seo_(cur.x); Dora(m, p0, r, sy); if (gm) Dora(gm, p1, V3(r.x + gx - sx, 0, gz), gy); m.Jja(Mom3, Son3, .22f);
        }
        step = "끝"; m.Seo(.2f); if (gm) gm.Seo(.2f); for (float s = 0; s < .18f; s += dt) { Han(); yield return null; }
        if (card) card.Chiwo(); Time.timeScale = 1; meom = 0; Pad.Gm?.SetMotorSpeeds(0, 0); hotT.gameObject.SetActive(false); jangT.gameObject.SetActive(false); Draw_(); bdx.Put(0); bdz.Put(0); st = 0; Pan_(0); t.talk.pinned = null; if (gm) { gm.t.bogi = null; gm.Off(); gm = null; } m.t.bogi = null; m.Off(); foreach (var r in garim) if (r) r.enabled = true; garim.Clear(); step = ""; t.cam.shooting = false; t.cam.Cut(); Hud(false); t.talk.Hint();
    }
    // 1등이 나오면 둘레 애들이 난리
    IEnumerator Fuss() { yield return W(.5f); int i = 0; foreach (var a in FindObjectsByType<Acting>(FindObjectsSortMode.None)) { if (a == me || !a.folk || (a.transform.position - T.position).magnitude > 9) continue; StartCoroutine(Jump_(a, i++)); } } IEnumerator Jump_(Acting a, int i) { var back = a.Keep(); yield return W(i * .15f); a.Face(3); a.See(me.Head.position); a.Go(Acting.Shock, 4, .4f); Tell(a.folk, i == 0 ? $"진짜 {won + 1}등?" : "저거 진짜 주는 거였어?", i == 0 ? $"야 {won + 1}등 나왔어!" : "나 한 번만 만져 보자."); yield return W(1.2f); a.Go(Acting.Cheer, 3.4f, .4f); a.Face(2); for (int k = 0; k < 3; k++) for (float s = 0; s < .34f; s += dt) { a.hop = .12f * 4 * (s / .34f) * (1 - s / .34f); yield return null; } a.hop = 0; a.Face(0); back(); }
}
