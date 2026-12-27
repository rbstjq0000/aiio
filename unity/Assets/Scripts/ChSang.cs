using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 상가랑 문방구 앞에 있는 추억. 슈퍼 과자 진열대, 문방구 문 앞 콩알탄 상자, 종이 뽑기판. 사서 노는 건 Meok(MeokMun, MeokGwa)
public static class ChSang
{
    public static void Lay(Toucher t) { Ch.Put<Dolju>("주먹 기계", Ch.V(9.92f, -.50f), Ch.V(9.92f, -1.62f), .72f, 1.5f); Ch.Put<Jinyeol>("과자 고르기", Ch.V(-1.62f, -.42f), Ch.V(-1.62f, -1.03f), .66f, 1.52f); }
    public static void Mun(Toucher t)
    {
        Ch.Put<Ppopgi>("종이 뽑기", Ch.V(-3.80f, -.030f, .93f), Ch.V(-3.80f, -.40f), .62f, .52f);
        Ch.Put<Sangja>("콩알탄이랑 비눗방울", Ch.V(.30f, -.66f), Ch.V(.17f, -1.09f), .62f, .80f);
        Ch.Put<Sangja>("낙하산이랑 용수철", Ch.V(3.12f, -.74f), Ch.V(2.99f, -1.17f), .62f, .80f).set = 1;
        Ch.Put<Sangja>("조립 로보", Ch.V(3.92f, -.80f), Ch.V(3.92f, -1.22f), .62f, .80f).set = 2;
        Ch.Put<Chukgu>("축구 물건", Ch.V(6.28f, -.40f), Ch.V(6.28f, -.94f), .66f, .72f);
        Ch.Put<Mokma>("말 타기", Ch.V(4.62f, -.84f), Ch.V(4.93f, -1.80f), .75f, 1.15f);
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
    protected static string Num(int n) => n == 100 ? "백" : n == 200 ? "이백" : n == 300 ? "삼백" : "오백";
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
        Hud(true); if (t.Holding) { Say("손에 든 것부터 먹고."); yield return W(.8f); Hud(false); yield break; } Shot(transform.position + Vector3.up * .82f, .78f, -1.62f, .58f, 38); t.Lady(false, "뭐 먹을래.", "밥은 먹었니.", "골라 봐라."); Bag hot = null, got = null; float x = 0; bool told = false; Vector2 P(Bag q) { var d = q.at - transform.position; return new Vector2(-d.x, d.y); } int wantK = Robot ? Random.Range(0, 6) : -1; void H() => t.talk.Hint("마우스", "고르기", "왼쪽 단추", "집기", "E", "그만 보기"); H();
        while (true)
        {
            x += dt; if (Robot) { var g = all.Find(q => q.k == wantK && q.t.gameObject.activeSelf); if (g != null) cur = Vector2.MoveTowards(cur, P(g), .8f * dt); } else Point(-.56f, .56f, .28f, 1.24f, transform.position + new Vector3(-cur.x, cur.y, 0), Vector3.left, Vector3.up);
            Bag b_ = null; float bd = .20f; foreach (var q in all) if (q.t.gameObject.activeSelf) { float m = (P(q) - cur).magnitude - (q == hot ? .02f : 0); if (m < bd) { bd = m; b_ = q; } } if (b_ != hot) { hot = b_; if (hot != null) Snd("rustle", .16f, 1.4f); }
            foreach (var q in all) { q.up = Mathf.Lerp(q.up, q == hot ? 1 : 0, 1 - Mathf.Exp(-14 * dt)); q.t.position = q.at + new Vector3(0, .022f, .045f) * q.up; q.t.rotation = Quaternion.Euler(9 * q.up, 0, 0); }
            float low = Mathf.InverseLerp(.70f, .32f, cur.y), top = Mathf.InverseLerp(.95f, 1.25f, cur.y); b.lean = Mathf.Lerp(b.lean, 12 + 26 * low, dt * 6); b.crouch = Mathf.Lerp(b.crouch, .30f * low, dt * 6); b.tiptoe = Mathf.Lerp(b.tiptoe, top, dt * 6); var aim = transform.position + new Vector3(-cur.x, cur.y - .06f, .30f); Grip(0, aim + T.right * .03f, 14); Loose_(1); t.Look(aim); if (hot != null) t.talk.Mark(hot.t.position + Vector3.up * .17f, "오백 원", Purse.Names[14 + hot.k]);
            if (hot != null && x > .35f && (Robot ? hot.k == wantK && (P(hot) - cur).magnitude < .02f && x > 1.2f : Pad.Click))
            {
                x = 0; if (Purse.Won < 500) { Snd("rustle", .4f, .9f); if (told) t.Lady(true, "외상은 안 돼, 얘.", "엄마한테 달라 그래라."); else Say("오백 원 없는데.", $"돈이 {Purse.Won}원밖에 없네."); told = true; yield return W(1.2f); if (Robot) break; continue; }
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
            Shot(Vector3.Lerp(T.position, L, .5f) + Vector3.up * .95f, 1.55f, -.25f, .22f, 40); t.Look(L + Vector3.up * 1.2f); Say("할머니, 이거요.", "이거 주세요."); for (float s = 0; s < .9f; s += dt) { Hold(); yield return null; } t.Lady(true, "오백 원.", "오백 원이다."); for (float s = 0; s < .7f; s += dt) { Hold(); yield return null; }
            // 왼팔로 안고 오른손으로 동전
            StartCoroutine(One()); IEnumerator One() { while (!paid) { T_.SetPositionAndRotation(Hug() - T.right * .03f, Up()); Grip(1, T_.TransformPoint(new Vector3(-.02f, -.05f, .05f)), 40); yield return null; } } yield return Coins(500, L + (T.position - L).normalized * .24f + Vector3.up * .82f, 0); paid = true; yield return W(.15f); t.Lady(true, got.k == 3 ? "이 조심해라, 딱딱하다." : got.k == 4 ? "별사탕 들었나 봐라." : "봉지 아무 데나 버리지 마라.", "그거 잘 나간다.", "밥 먹기 전에 다 먹지 마라.");
        }
        else Purse.Money(-500);
        Purse.Give(14 + got.k, 1); Hud(false); if (Robot) yield return W(.6f); Unshot(); t.talk.Hint("왼쪽 단추", "바로 뜯기", "E", "들고 가기"); bool now_ = Robot; for (float s = 0; !Robot && s < 6; s += dt) { Hold(); if (Pad.Click) { now_ = true; break; } if (s > .3f && (Pad.Use || Pad.Back || Pad.Move.sqrMagnitude > .3f)) break; yield return null; }
        t.talk.Hint(); if (now_) { Pocket.next = 14 + got.k; for (float s = 0; s < .12f; s += dt) { Hold(); yield return null; } } else { var q0 = T_.position; yield return Over(.3f, u => { T_.position = Vector3.Lerp(q0, Me(.12f, .62f, -.08f), Ease(u)); T_.localScale = Vector3.one * (1 - Mathf.Clamp01(u * 3 - 2)); Grip(0, T_.position, 40); Loose_(1); }); Say("이따 먹어야지.", "평상 가서 먹어야지."); } Destroy(T_.gameObject); b.grip[0].w = b.grip[1].w = 0;
    }
    IEnumerator Fill(Bag q) { yield return W(35); if (!q.t) yield break; while (mine) yield return null; q.up = 0; q.t.SetPositionAndRotation(q.at, q.r); q.t.gameObject.SetActive(true); }
}

// ── 문 앞 종이 상자 ── 콩알탄이랑 비눗방울. 값은 종이에 써 붙임
public class Sangja : Gage
{
    public int set; int K0 => set == 0 ? 11 : set == 1 ? 20 : 23; int Kn => set == 2 ? 4 : 2;      // 0은 콩알탄이랑 비눗방울, 1은 낙하산이랑 용수철, 2는 조립 로봇 네 가지
    static readonly Color32 Card_ = new Color32(190, 150, 100, 255), In_ = new Color32(164, 126, 82, 255); readonly List<(int k, Transform t, Vector3 at)> all = new List<(int, Transform, Vector3)>(); const float Lift = .40f;
    void Start()
    {
        Keeper(); var o = new GameObject("상자").transform; o.SetParent(transform, false); var rnd = new System.Random(7); float Q(float a) => ((float)rnd.NextDouble() * 2 - 1) * a;
        // 받침 상자를 뒤집어 놓고 그 위에 얕은 상자
        Box(new Vector3(0, .195f, 0), new Vector3(.44f, .39f, .30f), Card_, o, Quaternion.Euler(0, 2, 0)); Box(new Vector3(0, .30f, .1512f), new Vector3(.44f, .045f, .001f), new Color32(214, 190, 146, 255), o, Quaternion.Euler(0, 2, 0), .5f); Box(new Vector3(0, Lift + .004f, 0), new Vector3(.50f, .006f, .30f), In_, o, Quaternion.identity); foreach (int s in new[] { -1, 1 }) { Box(new Vector3(s * .25f, Lift + .030f, 0), new Vector3(.006f, .06f, .306f), Card_, o, Quaternion.identity); Box(new Vector3(0, Lift + .030f, s * .150f), new Vector3(.50f, .06f, .006f), Card_, o, Quaternion.identity); } Box(new Vector3(0, Lift + .030f, 0), new Vector3(.005f, .055f, .30f), Card_, o, Quaternion.identity);
        if (set == 1) { Toys(Q); return; } if (set == 2) { Robos(Q); return; } for (int y = 0; y < 3; y++) for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) { if (y == 2 && (i + j) % 3 == 0) continue; var g = Chu("kongb", transform, 1.12f); var p = new Vector3(.030f + .058f * i + .002f, Lift + .009f + y * .0185f, .100f - .064f * j) + new Vector3(Q(.001f), 0, Q(.001f)); g.localPosition = p; g.localRotation = Quaternion.Euler(0, Q(5) + 180 * 0, 0); all.Add((11, g, p)); }
        for (int i = 0; i < 5; i++) for (int j = 0; j < 5; j++) { var g = Chu("bubj", transform, 1.3f); var p = new Vector3(-.035f - .045f * i, Lift + .008f, .115f - .056f * j); g.localPosition = p; g.localRotation = Quaternion.Euler(0, Q(24), 0); all.Add((12, g, p)); }
        Card(new Vector3(.122f, Lift - .055f, .166f), new Vector2(.185f, .090f), new Rect(1024, 1240, 512, 250), transform, Quaternion.Euler(-6, 0, -2)); Card(new Vector3(-.122f, Lift - .058f, .166f), new Vector2(.185f, .090f), new Rect(1536, 1240, 512, 250), transform, Quaternion.Euler(-6, 0, 2)); Card(new Vector3(.125f, Lift + .125f, -.146f), new Vector2(.19f, .093f), new Rect(1024, 1490, 512, 250), transform, Quaternion.Euler(-4, 0, 3)); Box(new Vector3(.125f, Lift + .06f, -.150f), new Vector3(.010f, .12f, .003f), new Color32(200, 170, 120, 255), transform, Quaternion.identity); Wall(transform.position + Vector3.up * .25f, new Vector3(.50f, .5f, .32f)); cur = new Vector2(-.12f, 0);
    }
    // 상자를 세워서 겹쳐 꽂아 둠. 앞에 것부터 팔림
    void Robos(System.Func<float, float> Q)
    {
        for (int k = 0; k < 4; k++) for (int j = 0; j < (k == 3 ? 2 : 4); j++) { var g = new GameObject("로보 상자").transform; g.SetParent(transform, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Jorip.Lid(k); g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Jorip.Ink_; var p = new Vector3(.183f - .122f * k + Q(.003f), Lift + .042f, .088f - .044f * j); g.localPosition = p; g.localRotation = Quaternion.Euler(-24, Q(3), 0); all.Add((23 + k, g, p)); }
        { var c = Card(new Vector3(0, Lift - .056f, .166f), new Vector2(.205f, .100f), new Rect(0, 0, 512, 250), transform, Quaternion.Euler(-6, 0, 1)); c.GetComponent<MeshRenderer>().sharedMaterial = Jorip.Ink_; c.GetComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; Meok.Uv(c, new Rect(800 / 2048f, 1 - 1990 / 2048f, .25f, 250 / 2048f)); } Wall(transform.position + Vector3.up * .25f, new Vector3(.50f, .5f, .32f)); cur = new Vector2(-.12f, 0);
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
        Hud(true); if (t.Holding) { Say("손에 든 것부터 먹고."); yield return W(.8f); Hud(false); yield break; } Shot(transform.position + Vector3.up * (Lift + .10f) + T.right * .02f, .70f, -.80f, .84f, 38); if (set == 0) Boss("콩알탄 새로 들어왔다.", "골라 봐라.", "그거 재밌다."); else if (set == 2) Boss("본드 없어도 된다.", "번개는 두 개 남았다.", "골라 봐라."); else Boss("그거 계단에서도 내려간다.", "골라 봐라.", "낙하산은 밖에서 던져라."); int hot = -1, bought = -1, buys = 0; float x = 0; void H() { if (bought >= 0) t.talk.Hint("왼쪽 단추", "사기", "G", "방금 산 것 갖고 놀기", "E", "그만 보기"); else t.talk.Hint("마우스", "고르기", "왼쪽 단추", "사기", "E", "그만 보기"); } H(); var up = new float[all.Count]; int wantK = Jeom.order >= K0 && Jeom.order < K0 + Kn ? Jeom.order : K0 + Random.Range(0, Kn); var goal = all.Find(q => q.k == wantK).at;
        while (true)
        {
            // cur는 보는 사람 쪽 오른쪽이 +
            x += dt; if (Robot) cur = Vector2.MoveTowards(cur, new Vector2(-goal.x, -goal.z), .5f * dt); else Point(-.23f, .23f, -.12f, .12f, transform.TransformPoint(new Vector3(-cur.x, Lift + .03f, -cur.y)), -transform.right, -transform.forward); var c = new Vector3(-cur.x, 0, -cur.y); int n = -1; float bd = .07f; for (int i = 0; i < all.Count; i++) { if (!all[i].t.gameObject.activeSelf) continue; var d = all[i].at - c; float yy = d.y; d.y = 0; float m = d.magnitude - yy * .25f; if (m < bd) { bd = m; n = i; } } if (n != hot) { hot = n; if (n >= 0) Snd(all[n].k == 11 || all[n].k == 20 ? "tok" : "tagak", .10f, 1.8f); }
            for (int i = 0; i < all.Count; i++) { up[i] = Mathf.Lerp(up[i], i == hot ? 1 : 0, 1 - Mathf.Exp(-16 * dt)); if (all[i].t.gameObject.activeSelf) all[i].t.localPosition = all[i].at + Vector3.up * .026f * up[i]; } b.lean = Mathf.Lerp(b.lean, 32, dt * 6); b.crouch = Mathf.Lerp(b.crouch, .22f, dt * 6); var aim = transform.TransformPoint(c + Vector3.up * (Lift + .10f)); Grip(0, aim, 14); Loose_(1); t.Look(aim); if (hot >= 0) t.talk.Mark(all[hot].t.position + Vector3.up * .14f, Num(Purse.Price[all[hot].k]) + " 원", Purse.Names[all[hot].k]);
            if (hot >= 0 && x > .4f && (Robot ? buys < 1 && all[hot].k == wantK && x > 1.3f : Pad.Click))
            {
                x = 0; int k = all[hot].k, price = Purse.Price[k]; if (Purse.Won < price) { Snd("tok", .4f, .8f); Boss(Purse.Won == 0 ? "돈도 없이 왔냐." : $"{price - Purse.Won}원 더 있어야지.", "돈 갖고 와라."); if (Robot) { yield return W(1.2f); break; } continue; } buys++; var g = all[hot].t; int id = hot; var a = g.position; var q = g.rotation; t.talk.Hint(); Snd(k == 11 || k == 20 ? "tok" : "tagak", .5f, 1.2f); var s0 = g.localScale; yield return Over(.34f, u => { float e = Ease(u); g.position = Vector3.Lerp(a, Me(.10f, .82f, .25f), e) + Vector3.up * .06f * Mathf.Sin(u * 3.1f); g.rotation = Quaternion.Slerp(q, T.rotation * (k == 11 ? Quaternion.Euler(-60, 180, 0) : Quaternion.Euler(-10, 160, 0)), e); g.localScale = s0 * (1 + .25f * e); Grip(0, g.position, 40); b.lean = Mathf.Lerp(32, 12, e); b.crouch = .22f * (1 - e); });
                Boss($"{Num(price)} 원."); yield return Coins(price, owner ? transform.TransformPoint(new Vector3(0, Lift + .04f, -.06f)) : aim); Purse.Give(k, 1); bought = k; if (set == 2) Boss("확 뜯지 말고 살살 비틀어라.", "스티커 삐뚤면 못 뗀다."); else if (set == 1) Boss(k == 20 ? "지붕에 올리면 못 꺼낸다." : "엉키면 못 푼다.", k == 20 ? "살살 감아야 펴진다." : "동생 주지 마라, 다 망가뜨린다."); else Boss(k == 11 ? "사람한테 던지지 말고." : "옷에 흘리지 마라.", k == 11 ? "가게 앞에서 던지면 혼난다." : "먹는 거 아니다."); a = g.position; yield return Over(.28f, u => { g.position = Vector3.Lerp(a, Me(.17f, .58f, .06f), Ease(u)); g.localScale = s0 * 1.25f * (1 - Mathf.Clamp01(u * 4 - 3)); Grip(0, g.position, 40); Loose_(1); }); g.gameObject.SetActive(false); g.localScale = s0; g.localPosition = all[id].at; g.rotation = q; hot = -1; H(); continue;
            }
            if (Pad.Use || Pad.Back || Robot && buys > 0 && x > 1) break; if (bought >= 0 && Pad.Bag) { Pocket.next = bought; break; } yield return null;
        }
        Hud(false); if (Robot && bought >= 0) Pocket.next = bought; for (int i = 0; i < all.Count; i++) all[i].t.localPosition = all[i].at; t.talk.Hint(); yield return Over(.25f, u => { Loose_(0); Loose_(1); b.lean *= 1 - u; b.crouch *= 1 - u; });
    }
}

// ── 종이 뽑기판 ── 백 장이 미리 섞여 있고, 고른 자리가 곧 결과. 손가락으로 끝을 잡아당겨 떼고 살살 펴 봄. 뜯은 자리는 다음에 와도 그대로
public class Ppopgi : Gage
{
    const float BW = .40f, BH = .80f, CW = 88 / 1024f * BW, CH = 134 / 2048f * BH; static int seed = -1; public static int aim = -1; static bool[] gone; int[] prize; Transform body, robot, cross; Mesh sheet, hot; Transform hotT; readonly List<GameObject> torn = new List<GameObject>(); static readonly string[] Prize = { "왕로봇", "비눗방울", "콩알탄", "탱탱볼", "사탕" };
    static readonly Color32[] Tone = { new Color32(255, 232, 138, 255), new Color32(255, 200, 212, 255), new Color32(191, 226, 255, 255), new Color32(200, 240, 184, 255) };
    Vector2 Cell(int i) => new Vector2((34 + i % 10 * 95.6f + 44) / 1024 * BW - BW / 2, BH / 2 - (574 + i / 10 * 143 + 67) / 2048f * BH);      // 보는 사람 오른쪽이 +x
    static Rect Px(int i) => new Rect(34 + i % 10 * 95.6f, 574 + i / 10 * 143, 88, 134);

    void Start()
    {
        Keeper(); near = .62f; Load(); body = new GameObject("판").transform; body.SetParent(transform, false); Box(new Vector3(0, 0, .004f), new Vector3(BW + .02f, BH + .02f, .016f), new Color32(170, 122, 72, 255), body, Quaternion.identity); Card(new Vector3(0, 0, .0126f), new Vector2(BW, BH), new Rect(0, 0, 1024, 2048), body, Quaternion.identity);
        // 못이랑 끈, 위 선반에 1등 로봇
        Box(new Vector3(0, BH / 2 + .035f, .050f), new Vector3(.30f, .012f, .11f), new Color32(150, 104, 60, 255), body, Quaternion.identity); foreach (int s in new[] { -1, 1 }) Box(new Vector3(s * .11f, BH / 2 + .012f, .03f), new Vector3(.012f, .04f, .06f), new Color32(150, 104, 60, 255), body, Quaternion.identity);
        robot = Chu("robot", body, .92f); robot.localPosition = new Vector3(0, BH / 2 + .042f, .058f); robot.localRotation = Quaternion.Euler(0, -8, 0); var paper = new GameObject("종이들"); paper.transform.SetParent(body, false); paper.AddComponent<MeshFilter>().sharedMesh = sheet = new Mesh { name = "뽑기 종이" }; paper.AddComponent<MeshRenderer>().sharedMaterial = Meok.Paper; hotT = new GameObject("떼는 종이").transform; hotT.SetParent(body, false); hotT.gameObject.AddComponent<MeshFilter>().sharedMesh = hot = new Mesh { name = "떼는 종이" }; hotT.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Meok.Paper; hot.MarkDynamic();
        cross = new GameObject("1등 나감").transform; cross.SetParent(body, false); foreach (int s in new[] { -1, 1 }) Box(new Vector3((.5f - 118 / 1024f) * BW, BH / 2 - 400 / 2048f * BH, .0135f), new Vector3(.009f, .105f, .0006f), new Color32(30, 30, 40, 255), cross, Quaternion.Euler(0, 0, s * 38)); Draw_();
    }
    // 판을 섞음. 1등 하나, 2등 넷, 3등 여덟, 4등 열다섯, 나머지는 꽝. 처음 보는 판은 벌써 몇 장 뜯겨 있고, 올 때마다 다른 애들이 한두 장씩 뜯어 감
    void Load()
    {
        bool saved = seed >= 0; if (!saved && !Purse.memo && PlayerPrefs.HasKey("뽑기씨앗")) { seed = PlayerPrefs.GetInt("뽑기씨앗"); string s = PlayerPrefs.GetString("뽑기뜯음", ""); gone = new bool[100]; for (int i = 0; i < Mathf.Min(100, s.Length); i++) gone[i] = s[i] == '1'; saved = true; }
        int left = 0; if (saved) { Mix(); for (int i = 0; i < 100; i++) if (!gone[i]) left++; if (left < 12 || gone[System.Array.IndexOf(prize, 0)] && left < 70) saved = false; } if (!saved) { seed = Random.Range(0, 1000000); gone = new bool[100]; Mix(); left = 100; } int take = saved ? Random.Range(0, 3) : Random.Range(12, 19); for (int k = 0; k < 400 && take > 0; k++) { int i = Random.Range(0, 100); if (gone[i] || prize[i] < 2) continue; gone[i] = true; take--; } Save();
    }
    void Mix() { var r = new System.Random(seed); prize = new int[100]; for (int i = 0; i < 100; i++) prize[i] = i < 1 ? 0 : i < 5 ? 1 : i < 13 ? 2 : i < 28 ? 3 : 4; for (int i = 99; i > 0; i--) { int j = r.Next(i + 1); (prize[i], prize[j]) = (prize[j], prize[i]); } }
    static void Save() { if (Purse.memo) return; var s = new char[100]; for (int i = 0; i < 100; i++) s[i] = gone[i] ? '1' : '0'; PlayerPrefs.SetInt("뽑기씨앗", seed); PlayerPrefs.SetString("뽑기뜯음", new string(s)); PlayerPrefs.Save(); }

    // 종이 한 장. p만큼 아래에서부터 말려 올라옴
    static readonly List<Vector3> vs = new List<Vector3>(); static readonly List<Vector2> us = new List<Vector2>(); static readonly List<int> ts = new List<int>(); const int NY = 14;
    Vector3 Strip(int i, float p, float side = 0)
    {
        var c = Cell(i); var px = Px(i); float top = c.y + CH / 2, rad = .0085f, a = 1 - p; Vector3 end = default; int s0 = vs.Count; for (int f = 0; f < 2; f++) for (int j = 0; j <= NY; j++) { float s = j / (float)NY, y, z; if (s <= a) { y = s * CH; z = .0011f + .0034f * Mathf.Sin(s * Mathf.PI) * (1 - p * .6f); } else { float l = (s - a) * CH, th = Mathf.Min(l / rad, 2.3f), ex = l - th * rad; y = a * CH + rad * Mathf.Sin(th) + ex * Mathf.Cos(th); z = .0011f + rad * (1 - Mathf.Cos(th)) + ex * Mathf.Sin(th); } for (int k = 0; k < 3; k++) { float w = (k - 1) * CW / 2; var v = new Vector3(-(c.x + w + side * Mathf.Max(0, s - a)), top - y, .0126f + z + (k == 1 ? .0006f : 0)); vs.Add(v); us.Add(new Vector2((px.x + px.width * k / 2f) / 2048, 1 - (px.y + px.height * s) / 2048)); if (j == NY && k == 1) end = v; } }
        int n = (NY + 1) * 3; for (int f = 0; f < 2; f++) for (int j = 0; j < NY; j++) for (int k = 0; k < 2; k++) { int q = s0 + f * n + j * 3 + k; if (f == 0) { ts.Add(q); ts.Add(q + 1); ts.Add(q + 3); ts.Add(q + 1); ts.Add(q + 4); ts.Add(q + 3); } else { ts.Add(q); ts.Add(q + 3); ts.Add(q + 1); ts.Add(q + 1); ts.Add(q + 3); ts.Add(q + 4); } } return end;
    }
    static void Into(Mesh m) { m.Clear(); m.SetVertices(vs); m.SetUVs(0, us); m.SetTriangles(ts, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); vs.Clear(); us.Clear(); ts.Clear(); }
    void Draw_(int skip = -1) { for (int i = 0; i < 100; i++) if (!gone[i] && i != skip) Strip(i, 0); Into(sheet); foreach (var g in torn) Destroy(g); torn.Clear(); for (int i = 0; i < 100; i++) if (gone[i]) { var c = Cell(i); torn.Add(Card(new Vector3(-c.x, c.y, .0131f), new Vector2(CW, CH), new Rect(1028 + (i * 7 + i / 10) % 4 * 96, 1082, 88, 138), body, Quaternion.identity).gameObject); } bool out_ = gone[System.Array.IndexOf(prize, 0)]; robot.gameObject.SetActive(!out_); cross.gameObject.SetActive(out_); }

    protected override IEnumerator Do()
    {
        if (t.Holding) { Say("손에 든 것부터 먹고."); yield return W(.8f); yield break; } if (Purse.Won < 100) { Say("백 원만 있으면 뽑는데."); yield return W(.5f); Boss("돈 없으면 구경만 해라."); yield return W(1.2f); yield break; }
        Hud(true); Boss("백 원에 한 장.", "잘 골라라.", "1등 아직 있다."); int pulls = 0, blank = 0; while (true)
        {
            // 고르기
            Shot(transform.position - Vector3.up * .06f, .84f, -.74f, .38f, 40); t.talk.Hint("마우스", "고르기", "왼쪽 단추", "누른 채 당겨서 떼기", "E", "그만하기"); int at = -1, wantI = -1; float x = 0, p = 0, tick = 0; if (Robot) do wantI = Random.Range(0, 100); while (gone[wantI] || (aim >= 0 && pulls == 0 ? prize[wantI] != aim : prize[wantI] == 0)); Vector3 end = default; float swing = 0; bool quit = false, held = false;
            while (true)
            {
                x += dt; if (!held) { if (Robot) cur = Vector2.MoveTowards(cur, Cell(wantI), .35f * dt); else Point(-BW / 2 + .02f, BW / 2 - .02f, -BH / 2 + .03f, .17f, transform.TransformPoint(new Vector3(-cur.x, cur.y, 0)), -transform.right, transform.up); int n = -1; float bd = .045f; for (int i = 0; i < 100; i++) if (!gone[i]) { float m = (Cell(i) - cur).magnitude - (i == at ? .004f : 0); if (m < bd) { bd = m; n = i; } } if (n != at) { at = n; Draw_(at); Snd("sarak", .16f, 1.7f); p = 0; } p = Mathf.MoveTowards(p, at >= 0 ? .16f : 0, dt * 1.6f); }
                bool press = Robot ? x > .5f && (Cell(wantI) - cur).magnitude < .003f : Pad.Hit; if (!held && at >= 0 && press && x > .25f) { held = true; Snd("rustle", .25f, 1.8f); t.talk.Hint("마우스", "당기기"); }
                if (held) { var d = Robot ? new Vector2(.02f * Mathf.Sin(x * 9), -.24f * dt) : Pad.Aim(dt); float pull = Mathf.Max(0, -d.y) + Mathf.Abs(d.x) * .45f - Mathf.Max(0, d.y) * .5f; swing = Mathf.Lerp(swing, Mathf.Clamp(d.x * 9, -.4f, .4f), dt * 8); float was = p; p = Mathf.Clamp(p + pull * 4.2f, .16f, 1.01f); if (p > was && (tick -= p - was) < 0) { tick = .07f; Snd("jjeok", .10f + .16f * p, 1.5f + .5f * p); } if (p > 1) break; if (!Robot && !Pad.Hit) { held = false; x = .1f; t.talk.Hint("마우스", "고르기", "왼쪽 단추", "누른 채 당겨서 떼기", "E", "그만하기"); } }
                if (at >= 0) { end = Strip(at, p, swing * p); Into(hot); hotT.gameObject.SetActive(true); } else hotT.gameObject.SetActive(false); float low = Mathf.InverseLerp(0, -.36f, cur.y); b.crouch = Mathf.Lerp(b.crouch, .42f * low, dt * 6); b.lean = Mathf.Lerp(b.lean, 4 + 8 * low, dt * 6); var finger = at >= 0 ? body.TransformPoint(end) : body.TransformPoint(new Vector3(-cur.x, cur.y, .03f)); Grip(0, finger + T.right * .010f - T.forward * .012f, held ? 40 : 18); Loose_(1); t.Look(finger); if (at >= 0 && !held) t.talk.Mark(body.TransformPoint(new Vector3(-Cell(at).x, Cell(at).y + .050f, .02f)), "백 원", $"{at + 1}번"); if (!held && (Pad.Use || Pad.Back)) { quit = true; break; } yield return null;
            }
            if (quit) break; pulls++; int won = prize[at]; gone[at] = true; Save(); Snd("rip", .7f, 1.7f); hotT.gameObject.SetActive(false); Draw_(); Purse.Money(-100); Snd("coin", .4f, 1.1f); t.talk.Hint();

            // 접힌 종이를 두 손에 들고 살살 폄. 카메라는 어깨 너머로
            const float SW = .094f, SH = .1382f; var slip = new GameObject("접힌 종이").transform; var hinge = new GameObject("접힌 데").transform; hinge.SetParent(slip, false); var px = new Rect(1024 + won * 204, 768, 204, 150); var lowr = Card(new Vector3(0, -SH / 4, 0), new Vector2(SW, SH / 2), new Rect(px.x, px.y + 150, 204, 150), slip, Quaternion.identity); var upr = Card(new Vector3(0, SH / 4, 0), new Vector2(SW, SH / 2), px, hinge, Quaternion.identity); foreach (var q in new[] { lowr, upr }) { var back = new GameObject("뒤").transform; back.SetParent(q, false); back.localRotation = Quaternion.Euler(0, 180, 0); back.localPosition = new Vector3(0, 0, .003f); back.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; back.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(Tone[(at % 10 + at / 10 * 3) % 4], .15f); }
            var hold = new Vector3(0, .875f, .245f); Quaternion Rot() => T.rotation * Quaternion.LookRotation(new Vector3(.42f, .62f, -.60f), new Vector3(-.12f, .74f, .62f)); float open = 0; void Pose_(Vector3 c) { slip.SetPositionAndRotation(c, Rot()); hinge.localRotation = Quaternion.Euler(176 * (1 - open), 0, 0); } var from = Now(0); yield return Over(.36f, u => { Pose_(Vector3.Lerp(from, Me(hold.x, hold.y, hold.z), Ease(u))); slip.localScale = Vector3.one * Mathf.Lerp(.55f, 1, u); Grip(0, slip.TransformPoint(new Vector3(-.052f, -.060f, -.008f)), 50); if (u > .3f) Grip(1, slip.TransformPoint(new Vector3(.050f, -.03f, -.006f)), 30); b.crouch *= 1 - .2f * u; b.lean *= 1 - .2f * u; }); b.crouch = b.lean = 0;
            { var c = Me(hold.x, hold.y + .005f, hold.z); var eye = Me(.40f, 1.15f, -.06f); t.cam.shot = new Pose(eye, Quaternion.LookRotation(c - eye)); t.cam.shotFov = 34; } t.Look(slip.position); t.talk.Hint("마우스", "위로 밀어서 펴기"); float idle = 0, peek = 0; bool said = false; while (open < 1)
            {
                float was = open; idle += dt; if (Robot) open += dt * (open < .35f ? .30f : .9f); else { float d = Pad.Aim(dt).y + Pad.Move.y * .25f * dt; if (Pad.Hit) d = Mathf.Max(d, .16f * dt); open = Mathf.Clamp(open + d * 3.2f, 0, 1); } if (open > .72f) open = Mathf.MoveTowards(open, 1, dt * 3.5f); if (open - was > .0001f && (peek -= open - was) < 0) { peek = .10f; Snd("sarak", .18f, 1.3f + open); } if (!said && open > .22f) { said = true; Say(blank > 1 ? "이번엔 진짜." : "제발.", "1등 1등.", "꽝만 아니어라."); }
                Pose_(Me(hold.x, hold.y, hold.z)); Grip(0, slip.TransformPoint(new Vector3(-.052f, -.060f, -.008f)), 50); Grip(1, hinge.TransformPoint(new Vector3(.046f, .062f, .004f)), 50); yield return null;
            }
            open = 1; Pose_(Me(hold.x, hold.y, hold.z)); t.talk.Hint(); Snd("press", .3f, 1.3f); yield return W(.28f);

            // 결과
            blank = won == 4 ? blank + 1 : 0; if (won == 0) { me.Face(3); yield return W(.5f); me.Face(2); Say("1등! 1등이다!"); Snd("win", .8f); Snd("yay", .6f); StartCoroutine(Fuss()); } else if (won == 1) { me.Face(2); Say("와 2등!"); Snd("yay", .5f); } else if (won == 2) { me.Face(2); Say("오 콩알탄!"); Snd("ting", .6f); } else if (won == 3) { Say("탱탱볼이네.", "4등."); Snd("ting", .4f, .9f); } else { me.Face(4); Say(blank > 2 ? "또 꽝이야." : "꽝이네.", blank > 2 ? "꽝만 있는 거 아냐?" : "에이."); Snd("tok", .5f, .6f); } yield return W(.9f);
            Boss(won == 0 ? "허, 그게 나왔네. 자, 가져가라." : won == 1 ? "자, 2등." : won == 2 ? "자, 콩알탄 한 통." : won == 3 ? "색깔은 못 고른다." : "자, 사탕."); var gift = won == 0 ? Chu("robot") : won == 1 ? Chu("bubj", null, 1.6f) : won == 2 ? Chu("kongb", null, 1.6f) : Goods(won == 3 ? "tang" : "c" + Random.Range(0, 4), null, won == 3 ? 1.8f : 2.2f); if (won == 0) robot.gameObject.SetActive(false); if (won == 0) Shot(T.position + T.forward * .12f + Vector3.up * 1.10f, 1.22f, -.50f, .06f, 46); else Shot(T.position + T.forward * .16f + Vector3.up * .92f, .82f, -.42f, .22f, 40); var start = won == 0 ? robot.position : T.position + T.right * .62f + T.forward * .15f + Vector3.up * .98f; var s1 = slip.position; var goal = new Vector3(.01f, won == 0 ? .74f : .86f, .26f);
            yield return Over(.5f, u => { float e = Ease(u); gift.position = Vector3.Lerp(start, T.TransformPoint(goal), e) + Vector3.up * .08f * Mathf.Sin(u * 3.1f); gift.rotation = T.rotation * Quaternion.Euler(0, 180 * (1 - e) + 12, 0); slip.position = Vector3.Lerp(s1, Me(-.16f, .60f, .07f), Ease(Mathf.Clamp01(u * 1.8f))); slip.localScale = Vector3.one * Mathf.Clamp01(3 - u * 5); Grip(1, u < .5f ? slip.position : gift.position - T.right * .035f + Vector3.up * (won == 0 ? .10f : 0), 40); Grip(0, gift.position + T.right * .035f + Vector3.up * (won == 0 ? .10f : 0), 26); }); Destroy(slip.gameObject); Snd(won == 4 ? "tagak" : "teok", .4f, 1.4f);
            if (won == 4) { yield return Over(.30f, u => { gift.position = Vector3.Lerp(T.TransformPoint(goal), b.Mouth, Ease(u)); Grip(0, gift.position + T.right * .012f, 60); Loose_(1); }); Destroy(gift.gameObject); Snd("tagak", .5f, 1.6f); me.Face(0); yield return W(.25f); }
            else { Purse.Give(won == 0 ? 13 : won == 1 ? 12 : won == 2 ? 11 : 8, 1); yield return Over(won == 0 ? 2.6f : .9f, u => { float h = won == 0 ? Mathf.Clamp01(Mathf.Sin(u * Mathf.PI) * 1.8f) : 0; gift.SetPositionAndRotation(T.TransformPoint(goal + new Vector3(0, .36f * h, .02f * h)), T.rotation * Quaternion.Euler(0, 12 + 150 * u, 0)); Grip(0, gift.position + T.right * .045f + Vector3.up * (won == 0 ? .10f : 0), 60); Grip(1, gift.position - T.right * .045f + Vector3.up * (won == 0 ? .10f : 0), 60); if (h > 0) t.Look(gift.position + Vector3.up * .2f); }); var g1 = gift.position; var k0 = gift.localScale; yield return Over(.26f, u => { gift.position = Vector3.Lerp(g1, Me(.17f, .58f, .06f), Ease(u)); gift.localScale = k0 * (1 - Mathf.Clamp01(u * 4 - 3)); Grip(0, gift.position, 50); Loose_(1); }); Destroy(gift.gameObject); me.Face(0); if (won == 0) { Draw_(); Boss("이제 뭐로 장사하냐.", "판 새로 갈아야겠다."); } }
            if (Robot ? pulls >= 2 : Purse.Won < 100) { if (!Robot) Say("돈 다 썼다."); yield return W(.6f); break; } if (blank == 3) Boss("원래 잘 안 나온다.", "옆에 거 떼 봐라.");
        }
        hotT.gameObject.SetActive(false); Draw_(); Hud(false); t.talk.Hint(); yield return Over(.25f, u => { Loose_(0); Loose_(1); b.lean *= 1 - u; b.crouch *= 1 - u; });
    }
    // 1등이 나오면 둘레 애들이 난리
    IEnumerator Fuss() { yield return W(.5f); int i = 0; foreach (var a in FindObjectsByType<Acting>(FindObjectsSortMode.None)) { if (a == me || !a.folk || (a.transform.position - T.position).magnitude > 9) continue; StartCoroutine(Jump_(a, i++)); } } IEnumerator Jump_(Acting a, int i) { var back = a.Keep(); yield return W(i * .15f); a.Face(3); a.See(me.Head.position); a.Go(Acting.Shock, 4, .4f); Tell(a.folk, i == 0 ? "진짜 1등?" : "대박이다!", i == 0 ? "야 1등 나왔어!" : "나 한 번만 만져 보자."); yield return W(1.2f); a.Go(Acting.Cheer, 3.4f, .4f); a.Face(2); for (int k = 0; k < 3; k++) for (float s = 0; s < .34f; s += dt) { a.hop = .12f * 4 * (s / .34f) * (1 - s / .34f); yield return null; } a.hop = 0; a.Face(0); back(); }
}
