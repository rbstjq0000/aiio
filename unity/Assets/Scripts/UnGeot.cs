using UnityEngine;

// 운동회 날 학교를 평소 운동장으로. 동네(DongUn.cs)랑 맵 모양 뜨기(Editor/Buditchim.cs)가 같이 씀
public static class UnGeot
{
    // 떼어 낼 것. 자리는 블렌더 숫자(x, y, 높이)
    public static bool UnTt(Vector3 c) { float x = -c.x, y = -c.z, z = c.y; return Mathf.Abs(x) < 3.6f && y > 13.55f && y < 13.735f && z > 3.0f && z < 3.9f || Mathf.Abs(x) > 3.95f && Mathf.Abs(x) < 10.6f && y > 12.6f || y < -9; }
    static readonly Vector2[] UnDot = { new Vector2(-22.6f, -5.2f), new Vector2(-22.9f, -.4f), new Vector2(-22.4f, 4.4f), new Vector2(22.8f, -4.4f), new Vector2(22.5f, .6f), new Vector2(22.9f, 5.6f) };
    public static bool UnBt(Vector3 c) { if (c.y > .6f) return false; foreach (var q in UnDot) if (Mathf.Abs(-c.x - q.x) < 1.75f && Mathf.Abs(-c.z - q.y) < 1.4f) return true; return false; }
    public static void Geodgi()
    {
        foreach (var (n, want) in new (string, System.Func<Vector3, bool>)[] { ("unT", UnTt), ("unB", UnBt) }) { var g = GameObject.Find(n); var f = g ? g.GetComponentInChildren<MeshFilter>() : null; if (!f) continue; var o = Stuff.Carve(f, want); if (o != null) foreach (var t in o) { if (Application.isPlaying) Object.Destroy(t.gameObject); else Object.DestroyImmediate(t.gameObject); } }
        // 떼어 낸 것을 막던 상자도 치움
        var mak = GameObject.Find("막힌 데"); if (mak) foreach (var c in mak.GetComponents<BoxCollider>()) { var b = c.center; float x = -b.x, y = -b.z; if (c.size.x > 8 || c.size.z > 8) continue; bool dot = false; foreach (var q in UnDot) if (Mathf.Abs(x - q.x) < .3f && Mathf.Abs(y - q.y) < .3f) dot = true; if (dot || Mathf.Abs(Mathf.Abs(x) - 7.35f) < .2f && y > 13.4f && y < 15 || Mathf.Abs(Mathf.Abs(x) - 9) < .2f && y < -10.8f && y > -11.8f) c.enabled = false; }
    }
}
