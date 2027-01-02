#if EOL
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// 이야기에서 놀이터에 갈 때, 얼음땡 하던 바로 그 놀이터로 갈아 끼움. 옛 놀이터 장면에서는 사람, 빛, 화면 글만 남김
// 기구는 진짜로 돌고 흔들려서 애들이 올라가 놀 수 있음(@놀아). 막히는 자리는 4번 켜에 둠. 길 찾기는 보고, 카메라는 비쳐 보이는 것이라 안 봄
[DefaultExecutionOrder(5)]
public class NolTeo : MonoBehaviour
{
    public const int Mak = 4; EolMap m; public static bool gaman;      // gaman은 옛 놀이터에 든 놀이를 할 때. 갈아 끼우면 그 놀이도 지워짐
    static readonly HashSet<string> Nam = new HashSet<string> { "boy", "deok", "hyun", "eun", "bora", "dong", "soon", "Main Camera", "해", "화면 색", "흐림", "튕긴 빛", "비침", "노래", "바람", "새", "화면 글", "놀이 화면", "놀이 고르기", "내 손", "내 왼손" };
    public static void Kkiugi()
    {
        if (gaman || IyTest_()) return;
        foreach (var g in SceneManager.GetActiveScene().GetRootGameObjects()) if (!Nam.Contains(g.name) && !g.GetComponent<Iyagi>() && !g.GetComponent<Canvas>() && !g.GetComponent<Light>() && !g.GetComponent<Pocket>() && !g.GetComponent<Meok>() && !g.GetComponent<Stuff>()) { g.SetActive(false); Destroy(g); }
        var m = EolMap.All[1]; m.Raise(Resources.Load<Material>("Eol/box"), Resources.Load<Material>("Eol/see")); m.root.AddComponent<NolTeo>().m = m;
        // 둘레 울타리. 들어오는 데(남쪽 왼편)는 터놓음
        foreach (Transform t in m.root.transform) if (t.name == "막힘") { t.gameObject.layer = Mak; var b = t.GetComponent<BoxCollider>(); if (b && b.size.x > 15 && t.position.z < 0) { b.enabled = false; foreach (var (x0, x1) in new[] { (m.mid.x - m.hx - .2f, -5.7f), (-3.3f, m.mid.x + m.hx + .2f) }) { var g = new GameObject("막힘") { layer = Mak }; g.transform.position = new Vector3((x0 + x1) / 2, 2, t.position.z); g.AddComponent<BoxCollider>().size = new Vector3(x1 - x0, 4, .2f); extra.Add(g.transform); } } }
        foreach (var f in FindObjectsByType<FollowCam>(FindObjectsInactive.Include, FindObjectsSortMode.None)) f.walls &= ~(1 << Mak); foreach (var t in extra) t.SetParent(m.root.transform); extra.Clear(); Gil.Forget(); NolAe.All.Clear(); NolAe.aes.Clear();
    }
    // 단지에 이어 붙인 놀이터(장면 Danji). 모양은 장면에 있으니 기구만 살리고 막히는 자리를 세움. 울타리는 장면 모양(Buditchim) 그대로라 넘어 다닐 수 있음
    public static void Danji()
    {
        var g = GameObject.Find("놀이터 모양"); if (!g) return; var r = new GameObject("놀이터 막힘"); var o = g.transform.position; r.AddComponent<NolTeo>().m = new EolMap { name = "단지" }; Gigu.Nori(g.transform); NolAe.All.Clear(); NolAe.aes.Clear(); Ttwigi.dam = true; var s = EolMap.All[1];
        T B<T>(float x, float y, float z) where T : Collider { var q = new GameObject("막힌 데") { layer = Mak }; q.transform.SetParent(r.transform, false); q.transform.position = o + new Vector3(x, y, z); return q.AddComponent<T>(); } void X(float x, float z, float w, float h, float d) => B<BoxCollider>(x, h / 2, z).size = new Vector3(w, h, d);
        foreach (var q in s.obs) if (q.h > 0) { if (q.k == EolMap.K.Round) { var c = B<CapsuleCollider>(q.x, .5f, q.z); c.radius = q.w / 2; c.height = 5; } else if (q.k == EolMap.K.Jungle) foreach (var (w, h) in new[] { (3.40f, .90f), (2.44f, 1.80f), (1.48f, 2.25f), (.52f, 2.70f) }) X(q.x, q.z, w, h, w); else X(q.x, q.z, q.w, q.h, q.d); }
        // 울타리 밖 회양목. 드나드는 데 둘은 터놓음
        foreach (var (a, b) in new[] { (-9.12f, -5.78f), (-3.28f, 14.12f) }) X((a + b) / 2, -8.54f, b - a, .58f, .70f); foreach (var (a, b) in new[] { (-9.12f, 8.58f), (10.80f, 14.12f) }) X((a + b) / 2, 10.54f, b - a, .58f, .70f); foreach (float x in new[] { -10.04f, 15.04f }) X(x, 1, .70f, .58f, 17.2f);
        foreach (var f in FindObjectsByType<FollowCam>(FindObjectsInactive.Include, FindObjectsSortMode.None)) f.walls &= ~(1 << Mak); Physics.SyncTransforms();
    }
    // 놀이터 놀이를 하나만 시험할 때(-pan)는 옛 놀이터를 그대로 둠. 갈아 끼우면 그 놀이도 같이 지워짐
    static bool IyTest_()
    {
#if MAKCHA_TEST && IYAGI
        return global::Jangnan.only < 0 && IyTest.Arg("pan", "") is not ("" or "장난감" or "몸짓" or "동네");
#else
        return false;
#endif
    }
    static readonly List<Transform> extra = new List<Transform>();
    void Update() { float dt = Mathf.Min(Time.deltaTime, .05f); foreach (var b in Iyagi.All) if (b && b.isActiveAndEnabled && !b.Tago) m.Live(b.transform.position, b.transform.forward * b.Speed, dt); m.Move(dt); }
    void OnDestroy() { Gigu.Clear(); NolAe.All.Clear(); NolAe.aes.Clear(); }
}
#else
public static class NolTeo { public static bool gaman; public static void Kkiugi() { } }
#endif
