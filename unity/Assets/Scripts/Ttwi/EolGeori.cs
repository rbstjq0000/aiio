#if EOL
using System.Collections.Generic;
using UnityEngine;

// 가게 거리(장면 Maeul의 상가 쪽, 짜는 건 Editor/HapGeori.cs랑 HapMaeul.cs)에서 하는 술래잡기, 얼음땡, 경찰과 도둑 자리. 학원 상가 마당(EolSang)에 찻길이랑 은하상가 앞까지 이은 것
// 자리는 다 장면에 놓인 그대로라 판 가운데가 (0, 0)이 아님. 가운데는 mid
public partial class EolMap
{
    public Vector2 mid, mil; public string jang = ""; public (float x0, float x1, float z0, float z1, float h)[] pits = { };      // mil은 마당이 옮겨 간 만큼, jang은 이 장면 안에서만 되는 맵, pits는 꺼진 데(찻길)
    public static Vector3 Madang_ => new Vector3(0, 0, 26.8f);
    public static readonly Vector3 NolJa = new Vector3(47, 0, 26.8f);      // 동네 맵(장면 Maeul)에서 놀이터가 옮겨 앉은 만큼. ChDan.DanJa에 단지 안에서 놀이터가 앉은 자리(HapDanji.cs의 NolJari)를 더한 것
    static EolMap Geo()
    {
        var s = Sang(); float dz = Madang_.z; var o = new List<(K k, float x, float z, float w, float d, float h)>(); foreach (var q in s.obs) o.Add((q.k, q.x, q.z + dz, q.w, q.d, q.h));
        // 마당 둘레. 난간은 두 군데가 트임
        foreach (var (a, b) in new[] { (-15.2f, -7.67f), (-5.78f, 1.75f), (3.63f, 7.4f), (12.6f, 15.2f) }) o.Add((K.Wall, (a + b) / 2, 14.6f, b - a, .12f, .92f)); o.Add((K.Wall, -16.25f, 26.8f, 2.1f, 24.4f, 1.45f)); o.Add((K.Wall, 16.35f, 26.8f, 2.3f, 24.4f, 1.5f));
        // 길가에 세운 차
        o.Add((K.Car, 14.9f, 13.6f, 4.6f, 1.8f, 1.35f)); o.Add((K.Car, -2.4f, 13.6f, 4.6f, 1.8f, 1.5f)); o.Add((K.Car, -10.7f, 13.6f, 4.6f, 1.8f, 1.35f));
        // 은하상가 앞
        o.Add((K.Box, 1.65f, .45f, 1.1f, .6f, 1.4f)); o.Add((K.Box, 2.8f, .75f, 1.2f, .7f, .9f)); o.Add((K.Box, -3.05f, .6f, .7f, .7f, 1.8f)); o.Add((K.Low, .95f, 2.6f, 2.5f, 1.8f, .40f)); o.Add((K.Box, 7.3f, 3f, 1.4f, 1.4f, .7f)); o.Add((K.Box, 6.6f, .7f, 2f, 1.2f, .9f)); o.Add((K.Box, 4.9f, .6f, 1.1f, .6f, 1.4f)); o.Add((K.Box, 11.35f, .3f, .5f, .4f, 1f)); o.Add((K.Box, 10.55f, .4f, .7f, .4f, .9f)); o.Add((K.Box, -8.45f, .7f, 2.1f, .8f, .8f)); o.Add((K.Tree, -7.6f, 6.3f, .5f, .5f, 2.6f)); o.Add((K.Box, -2.2f, 2.1f, .9f, .8f, .5f));
        (float, float, float, float, Color)[] bang = System.Array.ConvertAll(s.rooms, r => (r.x, r.z + dz, r.w, r.d, r.c)); return new EolMap
        {
            name = "거리", dam = true, pre = s.pre, jang = "Maeul", mid = new Vector2(.1f, 19.45f), mil = new Vector2(0, dz), hx = 17.1f, hz = 19.3f, count = 6.5f, ease = 1.05f, meet = s.meet + new Vector2(0, dz), floor = s.floor, wall = s.wall, obs = o.ToArray(), rooms = bang,
            plats = System.Array.ConvertAll(s.plats, q => (q.x, q.z + dz, q.w, q.d, q.h)), ramps = System.Array.ConvertAll(s.ramps, q => (q.x, q.z + dz, q.w, q.d, q.h, q.up)), signs = new (string, float, float, float, float, Color)[0], pits = new[] { (-40f, 40f, 7.05f, 14.35f, .145f) }
        };
    }
    public Vector2 Mak(Vector2 p, float e = 0) => new Vector2(Mathf.Clamp(p.x, mid.x - hx + e, mid.x + hx - e), Mathf.Clamp(p.y, mid.y - hz + e, mid.y + hz - e));      // 판 안으로
    public bool An(Vector2 p, float e = 0) => Mathf.Abs(p.x - mid.x) <= hx - e && Mathf.Abs(p.y - mid.y) <= hz - e;

    // 돌아다니는 동네에서 마당이 막히게. 카메라랑 길 찾기도 알아야 해서 보통 켜에 세움
    public static void Madang()
    {
        if (GameObject.Find("마당 막힘")) return; var s = Sang(); var t = new GameObject("마당 막힘").transform; void B(float x, float y, float z, float a, float b, float c, string n = "막힘") { var q = new GameObject(n); q.transform.SetParent(t, false); q.transform.localPosition = new Vector3(x, y, z); q.AddComponent<BoxCollider>().size = new Vector3(a, b, c); }
        s.root = new GameObject("계단"); foreach (var o in s.obs) if (o.h > 0) { float y = s.Lift(new Vector2(o.x, o.z)); B(o.x, y + o.h / 2, o.z, Mathf.Max(o.w, .12f), o.h, Mathf.Max(o.d, .12f), Ireum(o.k, o.h)); } s.Steps(); s.root.transform.SetParent(t, false); foreach (Transform c in s.root.transform) c.gameObject.layer = 0;
        foreach (var r in Roofs) B(r.center.x, 2.75f, r.center.z, r.size.x, .3f, r.size.z); foreach (var (a, b) in new[] { (-15.2f, -7.67f), (-5.78f, 1.75f), (3.63f, 7.4f), (12.6f, 15.2f) }) B((a + b) / 2, .46f, -12.2f, b - a, .92f, .10f); B(-15.22f, .75f, 0, .2f, 1.5f, 24.4f); B(15.2f, .75f, 0, .2f, 1.5f, 24.4f); B(0, .8f, 12.22f, 31, 1.6f, .2f); foreach (float x in new[] { -15.3f, 15.3f }) B(x, 2, 0, .1f, 4, 24.6f); B(0, 2, 12.3f, 31, 4, .1f);
        t.position = Madang_; Physics.SyncTransforms(); Ttwigi.dam = true;
    }
}
#endif
