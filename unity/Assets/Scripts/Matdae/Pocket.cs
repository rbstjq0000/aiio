using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 주머니. G를 누르면 어디서나 산 물건을 꺼냄. 두 가지가 넘으면 손에 들고 골라 봄. 장면마다 저절로 생김
// 빈 병이랑 따라다니는 병아리, 병 바꾸는 할머니도 여기서 장면에 넣음
public class Pocket : MonoBehaviour
{
    public static bool dongne; public static Pocket one; public static int next = -1; static readonly Dictionary<string, int> visit = new Dictionary<string, int>(); Toucher t; public Acting me, him; Meok meok; bool picking;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void First() { SceneManager.sceneLoaded += (s, m) => Set_(); Set_(); }
    static void Set_()
    {
        var t = FindAnyObjectByType<Toucher>(); if (!t || !Stuff.One || one) return; Acting me = t.GetComponentInChildren<Acting>(true), him = null; foreach (var d in FindObjectsByType<Duel>(FindObjectsSortMode.None)) if (d.him && d.him != me) { if (!me) me = d.me; if (!him) him = d.him; }
        one = new GameObject("주머니").AddComponent<Pocket>(); one.t = t; one.me = me; one.him = him; Wallet.Make(t.talk); one.meok = Meok.On(t, me, him);
        string sc = SceneManager.GetActiveScene().name; visit.TryGetValue(sc, out int n); visit[sc] = n + 1; var l = new List<Thing>(t.things); if (n % 3 == 0 && !dongne) l.AddRange(Bottle.Scatter(sc)); if (t.lady) l.Add(Bottle.Shop(t.lady)); l.AddRange(Chueok.Set(sc, t)); t.things = l.ToArray(); if (Purse.chick >= 0 && !Dungji.Home) Pet.Call(Purse.chick, t);
    }
    // 소리는 처음 낼 때 만들어서 잠깐 멈춤. 한 장에 하나씩 미리 만들어 둠
    IEnumerator Start() { yield return new WaitForSeconds(1); foreach (var n in new[] { "rustle", "rip", "jjuk", "jjeok", "bite", "coin", "tagak", "ppi", "soom", "pusi", "pusi2", "ppung", "boom", "pop", "whoosh", "tong", "ppyak", "clack", "crank", "creak", "slap", "ting", "glass", "zip", "sabak", "fold" }) { Sfx.Clip(n); yield return null; yield return null; } }
    public static string Name_(int k) => k < 8 ? "p" + k : k == 8 ? "tang" : k == 9 ? "pring" : "frog";

    public static bool Open => one && one.picking; bool Seat => Bench.on && t.cam.still && t.body.sit > .9f;      // 고르는 중, 평상에 앉아 있음

    // 돈 표시가 화면마다 불러 줌
    public static bool yeolgi; public bool Nono => meok && meok.Busy;      // 놀이터에서는 이야기 쪽이 G를 받아서 켬
    public void Poll()
    {
        bool seat = Seat, idle = (!t.walk.busy || seat) && !picking; if (Wallet.one) Wallet.one.free = idle && !meok.Busy && Purse.All > 0; if (!idle || Trip.Busy || meok.Busy) return; if (next < 0 && !((Pad.Bag || yeolgi) && Purse.All > 0)) return; yeolgi = false; if (t.Holding) { next = -1; t.Me("손에 든 것부터 먹고."); return; }
        int k = next; next = -1; if (k < 0) { if (seat) { bool any = false; for (int i = 0; i < Purse.Kinds; i++) any |= Purse.Have(i) > 0 && Meok.Sit_(i); if (!any) { t.Me("앉아서 먹을 게 없네.", "먹을 거 없네."); return; } } StartCoroutine(Choose()); return; } meok.Begin(k);
    }
    // 손에 들어 보일 때 크기. 진짜 크기대로면 안 보여서 키움
    public static float Keugi(int k) => k switch { 30 => .34f, 33 => .62f, 34 => 1.5f, 35 => 1.9f, 36 => 1.8f, 37 => 1.7f, 38 => 1.1f, 39 => 1.2f, 40 => 1.15f, > 28 => .9f, < 8 => 1.6f, 8 or 10 => 2.2f, 9 => 2, 13 => .8f, 20 => 2.4f, 21 => 1.3f, 22 => 1.7f, 27 => 1, 28 => 1.5f, > 22 => 1.25f, > 13 => .85f, _ => 1.7f };
    // 주머니 화면. 고른 것은 손에 들어 보임
    public static System.Func<int, bool> deulgi;      // 동네에서는 진짜로 손에 들고 바닥에 내려놓을 수 있음
    IEnumerator Choose()
    {
        bool seat = Seat; picking = t.walk.busy = true; t.body.speed = 0; t.cam.near = 1; float yaw = seat ? t.transform.eulerAngles.y : t.cam.yaw + 180 - 32; var g = new GameObject("고르는 것").transform; g.SetParent(t.transform, false); var f = g.gameObject.AddComponent<MeshFilter>(); var fr = g.gameObject.AddComponent<MeshRenderer>(); int put = -1, pick = -1; t.talk.Hint(); Sfx.Play(t.ear, "rustle", .4f, 1.1f); Meomchum.Lock(false); var pan = PocketPan.Yeolgi(t, seat); float x = 0, pop = 0; while (true)
        {
            float d = Time.deltaTime; x += d; pop = Mathf.MoveTowards(pop, 1, d * 6); t.transform.rotation = Quaternion.RotateTowards(t.transform.rotation, Quaternion.Euler(0, yaw, 0), 540 * d); int k = pan.Got; if (put != k) { put = k; pop = 0; fr.enabled = k >= 0; if (k >= 0) { f.sharedMesh = Meok.Look_(k, out var fm); fr.sharedMaterials = fm; } }
            var h = t.body.grip[0]; h.w = Mathf.MoveTowards(h.w, k >= 0 ? 1 : 0, d * 6); if (k >= 0)
            {
                g.localScale = Vector3.one * Keugi(k) * Mathf.SmoothStep(.4f, 1, pop); g.localPosition = new Vector3(.02f, .90f, .29f); g.localRotation = Quaternion.Euler(12, Mathf.Sin(Time.time * 2) * 9, 0) * Sewo(k); if (k == 12 || k == 13 || k == 20 || k == 36 || k == 37) g.localPosition -= Vector3.up * .07f; else if (k == 21) g.localPosition -= Vector3.up * .04f; h.ext = .045f; h.spread = .8f; h.at = t.transform.TransformPoint(new Vector3(.07f, .86f, .28f));
            }
            int o = pan.Haru(Real.Dt); if (x > .15f && Meok.robot && x > 1.2f) o = pan.Got; if (o == -2 && x > .15f) break; if (o >= 0) { pick = o; break; } yield return null;
        }
        pan.Datgi(); Meomchum.Lock(true); Destroy(g.gameObject); t.talk.Hint(); t.cam.near = 0; t.body.grip[0].w = 0; picking = false; t.walk.busy = seat; if (pick >= 0 && pan.deul && deulgi != null) deulgi(pick); else if (pick >= 0) meok.Begin(pick); else { Sfx.Play(t.ear, "rustle", .25f, 1.3f); if (seat) { t.cam.near = 1; t.talk.Hint("E", "일어나기", "G", "꺼내 먹기"); } }
    }
    // 납작하게 누운 모형은 세워서 앞이 보이게
    static Quaternion Sewo(int k) => k == 11 ? Quaternion.LookRotation(Vector3.up, Vector3.forward) * Quaternion.Euler(0, 180, 0) : k < 8 || k == 9 || k == 35 || k == 39 ? Quaternion.LookRotation(Vector3.up, Vector3.forward) : k == 40 || k == 36 ? Quaternion.Euler(0, 180, 0) : k == 37 || k == 10 ? Quaternion.Euler(0, 140, 0) : k == 34 ? Quaternion.Euler(0, 70, 0) : Quaternion.identity;
}

// 길에 버려진 빈 병. 주워서 슈퍼 할머니한테 가져가면 소주병 40원, 맥주병 50원
public class Bottle : Thing
{
    int kind; Transform glass; bool gone, shop; FolkAnim lady; static readonly Dictionary<string, Vector2[]> spots = new Dictionary<string, Vector2[]> { { "Super", new[] { new Vector2(4.9f, -1.0f), new Vector2(-5.4f, -1.2f), new Vector2(7.8f, -1.4f), new Vector2(-7.4f, -1.4f), new Vector2(.9f, -6.2f) } }, { "Mun", new[] { new Vector2(6.55f, -.6f), new Vector2(-6.6f, -.5f), new Vector2(11.0f, -.6f), new Vector2(-10.9f, -.6f), new Vector2(5.7f, -3.9f), new Vector2(3.0f, -11.2f) } }, { "Nol", new[] { new Vector2(-9.4f, -9.2f), new Vector2(6.0f, -9.3f), new Vector2(-12.2f, 3.4f), new Vector2(9.4f, 9.0f), new Vector2(-3.4f, 10.0f) } } };
    public static IEnumerable<Thing> Scatter(string sc)
    {
        var o = new List<Thing>(); if (sc == "Sangga") { var g = new List<Vector2>(); foreach (var q in spots["Super"]) if (q.y > -4) g.Add(q); foreach (var q in spots["Mun"]) if (q.y > -4) g.Add(q - new Vector2(ChSang.MunJari.x, ChSang.MunJari.z)); spots[sc] = g.ToArray(); } if (!spots.TryGetValue(sc, out var s)) return o; var l = new List<Vector2>(s); for (int i = 0; i < (sc == "Sangga" ? 5 : 3) && l.Count > 0; i++)
        {
            int k = Random.Range(0, l.Count); var p = new Vector3(-l[k].x, 3, -l[k].y); l.RemoveAt(k); if (!Physics.Raycast(p, Vector3.down, out var hit, 6, ~0, QueryTriggerInteraction.Ignore) || hit.point.y > .3f) { i--; continue; } var b = new GameObject("빈 병").AddComponent<Bottle>(); b.kind = Random.value < .6f ? 0 : 1; b.word = "빈 병 줍기"; b.near = .8f; b.transform.position = hit.point; b.glass = new GameObject("병").transform; b.glass.SetParent(b.transform, false); b.glass.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Goods(b.kind == 0 ? "soju" : "beer"); b.glass.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.goodsMat; if (Random.value < .55f) { b.glass.localPosition = Vector3.up * (b.kind == 0 ? .0325f : .0365f); b.glass.localRotation = Quaternion.Euler(0, Random.value * 360, 0) * Quaternion.Euler(90, Random.value * 360, 0); } o.Add(b);
        }
        return o;
    }
    public static Thing Shop(FolkAnim lady) { var b = new GameObject("병 바꾸는 데").AddComponent<Bottle>(); b.shop = true; b.lady = lady; b.word = "빈 병 바꾸기"; b.near = .6f; b.transform.position = lady.transform.position; return b; }
    public override Vector3 Mark => shop ? transform.position + Vector3.up * 1.62f : transform.position + Vector3.up * .42f;
    public override float Far(Vector3 who) { if (gone || shop && Purse.Bottles == 0) return 99; var d = who - transform.position; d.y = 0; return shop ? Mathf.Max(0, d.magnitude - .95f) : d.magnitude; }
    static string Count(int n) => new[] { "", "하나", "둘", "셋", "넷", "다섯", "여섯", "일곱", "여덟", "아홉" }[Mathf.Clamp(n, 0, 9)];
    public override IEnumerator Use(Toucher t)
    {
        var me = Pocket.one.me; if (shop)
        {
            int a = Purse.bottle[0], b = Purse.bottle[1]; var d = t.transform.position - transform.position; d.y = 0; yield return t.Go(transform.position + d.normalized * .95f, Quaternion.LookRotation(-d).eulerAngles.y); t.Look(lady.transform.position + Vector3.up * 1.2f); t.Me("할머니, 병 가져왔어요."); yield return new WaitForSeconds(1.1f); for (int i = 0; i < a + b; i++) { Sfx.Play(t.ear, "glass", .6f, Random.Range(.55f, .75f)); yield return new WaitForSeconds(.16f); } int w = Purse.Sell(); t.Lady(true, (a > 0 ? "소주병 " + Count(a) : "") + (a > 0 && b > 0 ? ", " : "") + (b > 0 ? "맥주병 " + Count(b) : "") + $". {w}원이다, {w}원."); Sfx.Play(t.ear, "coin", .8f); yield return new WaitForSeconds(1.9f); yield return new WaitForSeconds(.6f); yield break;
        }
        gone = true; var to = transform.position; var v = to - t.transform.position; v.y = 0; yield return t.Go(to - v.normalized * .34f, Quaternion.LookRotation(v).eulerAngles.y); me.Go(Acting.Pick); for (float x = 0; x < .5f; x += Time.deltaTime) { me.reach = Vector3.Lerp(me.Palm, glass.position + glass.up * (kind == 0 ? .165f : .195f) + Vector3.up * .025f, x / .5f); me.reachW = x / .5f; yield return null; } Sfx.Play(t.ear, "glass", .5f, .7f); // 목을 쥐면 병은 손 밑으로 늘어짐
        var r0 = glass.rotation; var p0 = glass.position; float neck = kind == 0 ? .175f : .205f; me.Off(); for (float x = 0; x < .6f; x += Time.deltaTime) { float e = Mathf.SmoothStep(0, 1, x / .22f); var r1 = Quaternion.AngleAxis(9 * Mathf.Sin(x * 11) * (1 - x / .7f), t.transform.right) * t.transform.rotation; glass.rotation = Quaternion.Slerp(r0, r1, e); glass.position = Vector3.Lerp(p0, t.body.palm.position + t.transform.right * .025f - glass.up * neck, e); yield return null; } glass.gameObject.SetActive(false); Purse.Bottle(kind); if (Purse.Bottles == 1) t.Me("슈퍼 할머니 갖다주면 돈 주는데."); 
    }
}
