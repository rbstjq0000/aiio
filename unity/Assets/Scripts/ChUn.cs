using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 운동회 날 운동장에만 있는 것. 교문 옆 돗자리 장난감 장수. 먹는 노점은 JitUn, 산 장난감 갖고 놀기는 MeokUn
public static class ChUn
{
    public static Vector3 O;      // 바깥 한 맵에서는 노점이 교문 앞 길가로 옮겨 앉음
    public static void Lay(Toucher t) { Ch.Put<Dotjari>("장난감 돗자리", Ch.V(18.75f, -14.38f) + O, Ch.V(18.75f, -13.72f) + O, .85f, .55f).o = O; }
    public static void Maeul(Toucher t) { O = UnGeot.No; Lay(t); O = Vector3.zero; }
}

// ── 헬륨 풍선 ── 줄 끝에서 둥둥 떠 있음. 산 것은 손목에 묶여서 따라다님
[DefaultExecutionOrder(98)]      // 손이 다 자리 잡은 다음에 줄을 묶음
public class Pungseon : MonoBehaviour
{
    class B { public Transform t; public Cord line; public Vector3 p, v; public System.Func<Vector3> at; public float len, seed; public bool gone; } readonly List<B> all = new List<B>(); readonly Vector3[] pts = new Vector3[7]; public static readonly Color32[] Col = { new Color32(222, 48, 48, 255), new Color32(248, 200, 44, 255), new Color32(52, 120, 214, 255), new Color32(240, 122, 166, 255), new Color32(70, 176, 92, 255), new Color32(246, 142, 44, 255) }; static readonly Dictionary<int, Material> mats = new Dictionary<int, Material>(); static Pungseon mine; public static int Have => mine ? mine.all.FindAll(b => !b.gone).Count : 0;
    public static Material Mat(int k) { if (mats.TryGetValue(k, out var m) && m) return m; Stuff.One.Chu("heli", out var s); mats[k] = m = new Material(s); m.SetColor("_BaseColor", Col[k]); m.SetFloat("_Smoothness", .82f); return m; }
    public void Tie(int k, float len, System.Func<Vector3> at) { var g = Stuff.One.Make("heli", transform); g.GetComponent<Renderer>().sharedMaterial = Mat(k); var b = new B { t = g, line = new Cord(transform, Stuff.One.Plain(new Color32(240, 238, 230, 255), .2f), pts.Length, 5), at = at, len = len, seed = all.Count * 7.3f + Random.value * 5 }; b.line.go.GetComponent<MeshFilter>().sharedMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 400); b.p = at() + Vector3.up * len * .9f; all.Add(b); }
    // 손목에 묶기. 셋까지
    public static void Wear(Toucher t, Acting me, int k) { if (!mine) mine = new GameObject("내 풍선").AddComponent<Pungseon>(); Transform w = null; foreach (var q in me.GetComponentsInChildren<Transform>()) if (q.name == "HandL") w = q; if (!w) w = me.transform; int n = mine.all.Count; mine.Tie(k, .62f + .10f * (n % 3), () => me ? me.Palm : w.position); }
    public static void Free() { if (!mine) return; foreach (var b in mine.all) if (!b.gone) { b.gone = true; b.v = Vector3.up * .4f; } }
    void LateUpdate()
    {
        float dt = Mathf.Min(Time.deltaTime, .05f), T = Time.time; int n = Mathf.Max(1, Mathf.CeilToInt(dt / .012f)); float h = dt / n; for (int k = all.Count - 1; k >= 0; k--)
        {
            var b = all[k]; var a = b.at(); var wind = new Vector3(.30f * Mathf.Sin(T * .43f + 1) + .18f * Mathf.PerlinNoise(b.seed, T * .7f), 0, .22f * Mathf.Cos(T * .37f)) + new Vector3(Mathf.PerlinNoise(b.seed + 3, T * .9f) - .5f, 0, Mathf.PerlinNoise(b.seed + 9, T * .8f) - .5f) * .5f; if ((b.p - a).magnitude > 3 && !b.gone) { b.p = a + Vector3.up * b.len; b.v = Vector3.zero; }
            for (int i = 0; i < n; i++) { b.v += (Vector3.up * (b.gone ? 1.5f : 4.2f) + (wind - b.v) * (b.gone ? .9f : 1.9f)) * h; if (!b.gone) for (int j = 0; j < all.Count; j++) if (j != k && !all[j].gone) { var o = b.p - all[j].p; float q = o.magnitude; if (q < .27f && q > 1e-3f) b.v += o / q * (.27f - q) * 60 * h; } b.p += b.v * h; if (!b.gone) { var d = b.p - a; float l = d.magnitude; if (l > b.len) { d /= l; b.p = a + d * b.len; float out_ = Vector3.Dot(b.v, d); if (out_ > 0) b.v -= d * out_; } } }
            var up = b.gone ? Vector3.up + b.v * .1f : b.p - a; b.t.SetPositionAndRotation(b.p, Quaternion.FromToRotation(Vector3.up, up.normalized) * Quaternion.Euler(0, 20 * Mathf.Sin(T * .5f + b.seed), 0)); var end = b.gone ? b.p - Vector3.up * b.len * .8f - b.v * .1f : a; for (int i = 0; i < pts.Length; i++) { float u = i / (pts.Length - 1f); pts[i] = Vector3.Lerp(b.p, end, u) + (b.gone ? new Vector3(Mathf.Sin(T * 3 + u * 4) * .04f * u, 0, 0) : Vector3.down * (b.len - (b.p - a).magnitude) * .5f * Mathf.Sin(u * Mathf.PI)); } b.line.go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); b.line.Draw(pts, _ => .0012f); if (b.gone && b.p.y > 40) { Destroy(b.t.gameObject); Destroy(b.line.go); all.RemoveAt(k); }
        }
    }
    // 놀이하는 동안은 안 보이게
    public static void Hide(bool on) { if (mine && mine.gameObject.activeSelf == on) mine.gameObject.SetActive(!on); }
}

// ── 장난감 돗자리 ── 손나팔, 닭털 풍선, 헬륨 풍선. 산 건 주머니에, 헬륨은 손목에
public class Dotjari : Gage
{
    static readonly string[] Name = { "손나팔", "닭털 풍선", "헬륨 풍선" }; static readonly int[] Won = { 300, 200, 1000 }; readonly List<Transform>[] rows = { new List<Transform>(), new List<Transform>(), new List<Transform>() }; Pungseon bunch; Ajeossi man; [System.NonSerialized] public Vector3 o; static readonly Vector2[] At_ = { new Vector2(.49f, 0), new Vector2(-.02f, 0), new Vector2(-.60f, .10f) }; int heli;
    Vector3 G(float x, float y, float z = 0) => transform.position + new Vector3(x, z, y);      // 보는 사람 쪽 오른쪽이 x, 안쪽이 y. 사는 사람은 북쪽에 서서 남쪽을 봄
    void Start()
    {
        var jo = GameObject.Find("장난감 아저씨"); if (jo) { man = jo.GetComponent<Ajeossi>(); owner = man.Head; } var r = new System.Random(5); float Q(float a) => ((float)r.NextDouble() * 2 - 1) * a;
        for (int j = 0; j < 2; j++) for (int i = 0; i < 5; i++) { var g = Chu("horn" + "ABC"[(i + j) % 3], transform); g.position = G(.26f + .115f * i + Q(.008f), -.18f + .25f * j + Q(.01f), .050f); g.rotation = Quaternion.Euler(0, 180 + Q(9), 0) * Quaternion.Euler(9.5f, 0, 0); rows[0].Add(g); }
        for (int j = 0; j < 3; j++) for (int i = 0; i < 4; i++) { var g = Chu("fbal", transform, 1.3f); g.position = G(-.20f + .105f * i + Q(.012f), -.17f + .165f * j + Q(.012f), .026f); g.rotation = Quaternion.Euler(0, 180 + Q(24), 0); Chu("limp", g).localPosition = new Vector3(0, 0, -.054f); rows[1].Add(g); }
        bunch = new GameObject("풍선 묶음").AddComponent<Pungseon>(); bunch.transform.SetParent(null); var knot = Ch.V(19.37f, -15.22f, .24f) + o; for (int i = 0; i < 7; i++) { float q = i * .9f; var off_ = new Vector3(Mathf.Cos(q), 0, Mathf.Sin(q)) * .03f; bunch.Tie(i % 6, 1.15f + .085f * (i * 3 % 7), () => knot + off_); } cur = At_[0];
    }
    void LateUpdate() { if (t == null) t = Chueok.boy; if (t) Pungseon.Hide(!t.cam.enabled); }
    protected override IEnumerator Do()
    {
        Hud(true); if (t.Holding) { Say("다 먹고 와서 사야지."); yield return W(.8f); Hud(false); yield break; } Shot(transform.position + Vector3.up * .10f, .62f, -.62f, 1.10f, 46); if (man) { man.lookW = 1; } Boss("삑삑이 삼백 원, 풍선 이백 원.", Pocket.dongne ? "해 지면 접는다. 골라라." : "운동회 끝나면 없다. 골라라.", "불어 보지는 말고. 침 묻는다."); int hot = -1, bought = -1; float x = 0; int plan = 0; void H() { if (bought >= 0) t.talk.Hint("왼쪽 단추", "사기", "G", "갖고 놀기", "E", "그만"); else t.talk.Hint("마우스", "고르기", "왼쪽 단추", "사기", "E", "그만"); } H(); int buys = 0;
        while (true)
        {
            yield return null; x += dt; if (man) man.look = me.Head.position; if (Robot) cur = Vector2.MoveTowards(cur, At_[plan % 3], dt * 1.1f); else { var ax = G(1, 0) - G(0, 0); var ay = G(0, 1) - G(0, 0); Point(-.75f, .78f, -.38f, .30f, G(cur.x, cur.y), ax, ay); }
            int k = 0; float best = 9; for (int i = 0; i < 3; i++) { float d = Mathf.Abs(cur.x - At_[i].x); if (d < best) { best = d; k = i; } } if (k != hot) { hot = k; Snd("tok", .18f, 1.6f); } var spot = k < 2 && rows[k].Count > 0 ? Near_(k).position : G(At_[k].x, At_[k].y, .30f); Grip(0, Vector3.Lerp(spot, G(cur.x, cur.y, .10f), k == 2 ? 0 : .5f) + Vector3.up * .07f); me.Go(Reach_, 3); t.Look(spot); t.talk.Mark(spot + Vector3.up * (k == 2 ? .26f : .12f), Won[k] + "원", Name[k]);
            if (Robot ? x > 1.4f && buys >= 3 : x > .3f && (Pad.Use || Pad.Back)) break; if (bought >= 0 && Pad.Bag) { Pocket.next = bought; break; } if (!(Robot ? x > 1.5f : x > .3f && Pad.Click)) continue; x = 0; buys++; plan++;
            if (Purse.Won < Won[k]) { Snd("tin", .2f, .7f); if (k == 2) Say("풍선은 천 원이나 하네.", "천 원까지는 없는데."); else Say("돈이 모자라.", $"{Purse.Won}원밖에 없어."); continue; } if (k == 2 && Pungseon.Have >= 3) { Pungseon.Free(); Say("안 돼, 천 원짜린데!", "내 풍선!"); Boss("아이고, 다 날아가네."); yield return W(1.4f); continue; }
            t.talk.Hint(); yield return Coins(Won[k], G(.10f, .42f, .03f), 1); if (k == 2) { Boss("손 줘 봐. 묶어 줄게.", "꽉 묶었다. 안 날아간다."); var w = me.Head.position; yield return Over(.5f, u => { Grip(1, G(-.35f, .28f, .55f)); }); Snd("jjuk", .3f, 1.5f); Pungseon.Wear(t, me, heli++ % 6); yield return Over(.4f, u => Loose_(1)); t.MeHan("이거 달고 교실 들어가면 혼나나?"); H(); continue; }
            var g = Near_(k); rows[k].Remove(g); var a = g.position; var qa = g.rotation; Snd("rustle", .3f, 1.4f); yield return Over(.30f, u => { g.position = Vector3.Lerp(a, Me(.10f, .78f, .28f), Ease(u)); g.rotation = Quaternion.Slerp(qa, T.rotation * Quaternion.Euler(-30, 200, 0), Ease(u)); Grip(0, g.position + Vector3.up * .02f, 50); }); yield return Over(.28f, u => { g.position = Vector3.Lerp(Me(.10f, .78f, .28f), Me(.15f, .60f, .08f), Ease(u)); g.localScale = Vector3.one * (1 - Mathf.Clamp01(u * 3 - 2)); Grip(0, g.position, 50); }); Destroy(g.gameObject); bought = 27 + k; Purse.Give(bought, 1); if (rows[k].Count < 3) StartCoroutine(Fill(k)); Boss(k == 0 ? "귀에다 대고 불지 마라." : "살살 불어라. 터진다.", "주머니에 잘 넣어."); H();
        }
        if (man) man.lookW = 0; Loose_(0); Hud(false); Unshot();
    }
    static readonly Acting.Pose Reach_ = new Acting.Pose().Hip(0, -.22f, -.10f, 34).Back(18, 0, 0, 14, 0, 0).Head(-10).Hand(.12f, .30f, .36f, -.13f, .40f, .20f).Elbow(1.1f, 1.3f, .2f, .2f).Foot(.05f, 0, .02f, -.05f, 0, .02f).Tip(0, 0, 16, -16);
    Transform Near_(int k) { Transform b = null; float s = 99; foreach (var g in rows[k]) { var d = g.position - G(cur.x, cur.y); d.y = 0; if (d.magnitude < s) { s = d.magnitude; b = g; } } return b; }
    IEnumerator Fill(int k) { yield return W(20); while (mine) yield return null; for (int i = 0; i < 5; i++) { var g = Chu(k == 0 ? "horn" + "ABC"[i % 3] : "fbal", transform, k == 0 ? 1 : 1.3f); g.position = k == 0 ? G(.26f + .115f * i, .32f, .050f) : G(-.20f + .085f * i, .34f, .026f); g.rotation = Quaternion.Euler(0, 180 + R(-9, 9), 0) * Quaternion.Euler(k == 0 ? 9.5f : 0, 0, 0); if (k == 1) Chu("limp", g).localPosition = new Vector3(0, 0, -.054f); rows[k].Add(g); } }
}
