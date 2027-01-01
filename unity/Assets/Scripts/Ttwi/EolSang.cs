#if EOL
using System.Collections.Generic;
using UnityEngine;

// 넓은 맵. 모양은 Resources/Eol/Sang.prefab(짜는 건 Editor/BuildEol.cs, 모델은 blender/sae.py)이고 여기는 막히는 자리랑 높이만. pre를 지우면 회색 상자로 돌아감
// 학원 상가 한 채랑 둘레. 30 x 24미터로 놀이터의 세 배 가까이. 나중에 술래잡기랑 숨바꼭질도 여기서 함
// 상가 안은 복도 하나에 방마다 문이 둘씩이라 막다른 데가 없음. 세탁소는 옥상으로 올라가는 계단이 양쪽에 있고, 골목 쪽 상자를 밟고 뛰어내림
// plats는 올라설 수 있는 데, ramps는 계단(up: 0 북쪽으로 오름, 1 남쪽으로 오름)
public partial class EolMap
{
    public (float x, float z, float w, float d, float h)[] plats = { }; public (float x, float z, float w, float d, float h, int up)[] ramps = { }; public (string s, float x, float y, float z, float w, Color c)[] signs = { }; public (float x, float z, float w, float d, Color c)[] rooms = { }; public float count = 3.2f;
    public float Lift(Vector2 p)
    {
        float y = 0; foreach (var q in pits) if (p.x > q.x0 && p.x < q.x1 && p.y > q.z0 && p.y < q.z1) y = -q.h; foreach (var q in plats) if (Mathf.Abs(p.x - q.x) <= q.w / 2 && Mathf.Abs(p.y - q.z) <= q.d / 2) y = Mathf.Max(y, q.h);
        foreach (var q in ramps) if (Mathf.Abs(p.x - q.x) <= q.w / 2 && Mathf.Abs(p.y - q.z) <= q.d / 2) { float t = (p.y - q.z) / q.d + .5f; y = Mathf.Max(y, q.h * (q.up == 0 ? t : 1 - t)); } return y;
    }
    static EolMap Sang()
    {
        var o = new List<(K, float, float, float, float, float)>(); const float T = .16f, H = 2.5f;
        // 벽 한 줄. 문은 (가운데, 너비), 창은 너비가 음수(낮은 턱이 남아서 넘어 다님)
        void X(float z, float x0, float x1, params (float at, float w)[] holes) { float a = x0; foreach (var (at, w) in holes) { float e = Mathf.Abs(w) / 2; if (at - e > a) o.Add((K.Wall, (a + at - e) / 2, z, at - e - a, T, H)); if (w < 0) o.Add((K.Low, at, z, e * 2, T, .40f)); a = at + e; } if (x1 > a) o.Add((K.Wall, (a + x1) / 2, z, x1 - a, T, H)); }
        void Z(float x, float z0, float z1, params (float at, float w)[] holes) { float a = z0; foreach (var (at, w) in holes) { float e = Mathf.Abs(w) / 2; if (at - e > a) o.Add((K.Wall, x, (a + at - e) / 2, T, at - e - a, H)); if (w < 0) o.Add((K.Low, x, at, T, e * 2, .40f)); a = at + e; } if (z1 > a) o.Add((K.Wall, x, (a + z1) / 2, T, z1 - a, H)); }
        // 상가. 남쪽이 앞. 복도는 동서로 뚫림
        X(3, -10, 4, (-7.2f, 1.4f), (-3, 1.8f), (1, 1.4f)); X(6, -10, -4, (-5, 1.3f)); X(6, -2, 4, (3.1f, 1.3f)); X(7.6f, -10, 4, (-8.6f, 1.3f), (-3.3f, 1.2f), (-1.2f, 1.3f), (3, 1.3f)); X(10, -10, 4, (-6.4f, -1.4f), (-3.3f, 1.2f));
        Z(-10, 3, 10, (6.8f, 1.5f)); Z(4, 3, 10, (6.8f, 1.5f), (8.9f, -1.2f)); Z(-4, 3, 6); Z(-2, 3, 6); Z(-4.4f, 7.6f, 10); Z(-2.2f, 7.6f, 10);
        o.Add((K.Table, -8.7f, 4.6f, .7f, 1.2f, .72f)); o.Add((K.Table, -5.6f, 4.1f, 1.2f, .7f, .72f)); o.Add((K.Box, -7.4f, 5.6f, 1.8f, .5f, .95f)); o.Add((K.Shelf, -.6f, 4.6f, .45f, 1.5f, 1.5f)); o.Add((K.Shelf, 2.4f, 4.3f, .45f, 1.5f, 1.5f)); o.Add((K.Box, -9.58f, 5.6f, .6f, .6f, 1.8f)); o.Add((K.Box, 1.05f, 5.78f, 2.5f, .28f, 2.1f)); o.Add((K.Box, 3.78f, 4.15f, .28f, 2.0f, 2.1f));
        o.Add((K.Box, -5.0f, 9.0f, .6f, 1.3f, 1.15f)); o.Add((K.Box, -9.4f, 9.4f, .8f, .9f, 1.15f)); o.Add((K.Box, -7.6f, 9.0f, .16f, 1.7f, 1.6f)); o.Add((K.Box, -6.9f, 7.82f, .9f, .28f, .7f)); o.Add((K.Box, -2.5f, 8.8f, .46f, 1.7f, .6f)); o.Add((K.Desk, .2f, 8.9f, 1.2f, .7f, .66f)); o.Add((K.Desk, 2.2f, 9.0f, 1.0f, .7f, .66f));
        // 앞마당. 포장마차, 평상, 화단, 차, 전화 부스
        o.Add((K.Cart, -6.4f, -1.7f, 2.6f, 1.2f, 1.0f)); o.Add((K.Low, .4f, -1.5f, 1.9f, 1.4f, .38f)); o.Add((K.Tree, 3.5f, -2.6f, .5f, .5f, 2.6f)); o.Add((K.Low, -2.8f, -4.4f, 2.8f, 1.0f, .36f)); o.Add((K.Box, -.9f, 2.55f, .6f, .55f, 1.0f)); o.Add((K.Box, 3.3f, 2.5f, .66f, .7f, 1.36f)); o.Add((K.Booth, 6.0f, -5.4f, .95f, .95f, 2.15f)); o.Add((K.Van, -12.7f, -1.6f, 3.8f, 1.6f, 1.7f)); o.Add((K.Cart, -13.9f, 4.6f, .7f, 3.4f, .9f));
        foreach (float x in new[] { -5.4f, -2.7f, 0f, 4.2f }) o.Add((K.Car, x, -8.8f, 1.6f, 3.8f, 1.35f)); o.Add((K.Car, 13.5f, -4.6f, 1.6f, 3.8f, 1.35f)); o.Add((K.Box, 9.8f, -10.1f, 3.6f, .16f, 2.1f)); o.Add((K.Low, 9.8f, -10.7f, 2.8f, .4f, .40f));
        // 비디오 가게
        X(-5.4f, -14, -8.5f, (-11.2f, 1.4f)); X(-10.6f, -14, -8.5f, (-12.6f, -1.3f)); Z(-14, -10.6f, -5.4f); Z(-8.5f, -10.6f, -5.4f, (-9.5f, 1.3f)); o.Add((K.Shelf, -11.45f, -7.2f, 3.0f, .4f, 1.5f)); o.Add((K.Shelf, -11.45f, -8.9f, 3.0f, .4f, 1.5f));
        // 뒷골목이랑 옆 골목
        o.Add((K.Box, -8.2f, 11.6f, 1.7f, .7f, 1.1f)); o.Add((K.Box, .4f, 10.36f, .7f, .5f, 1.2f)); o.Add((K.Box, 2.4f, 10.34f, .8f, .45f, .7f)); o.Add((K.Low, 6.2f, 11.2f, 1.4f, .5f, .40f)); o.Add((K.Box, 4.42f, 4.6f, .65f, .8f, 1.8f)); o.Add((K.Low, 13.7f, 4.4f, .5f, 4.0f, .36f)); o.Add((K.Tree, -13.6f, 10.2f, .5f, .5f, 2.6f)); o.Add((K.Tree, 13.4f, -9.6f, .5f, .5f, 2.6f));
        // 옥상
        o.Add((K.Tank, 10.7f, 1.7f, 1.3f, 1.3f, 1.3f)); o.Add((K.Low, 8.2f, 5.6f, 1.2f, .5f, .36f)); o.Add((K.Box, 8.4f, 3.2f, .9f, .9f, .8f));
        var red = new Color(.75f, .22f, .18f); var blue = new Color(.18f, .36f, .62f); var green = new Color(.16f, .46f, .32f); var yel = new Color(.90f, .70f, .20f);
        return new EolMap
        {
            name = "상가", pre = "Eol/Sang", hx = 15, hz = 12, count = 5.6f, ease = 1.03f, meet = new Vector2(.6f, -4.9f), floor = new Color(.55f, .54f, .52f), wall = new Color(.50f, .46f, .42f), obs = o.ToArray(),
            plats = new[] { (-3f, 2.4f, 14f, 1.2f, .14f), (9.6f, 3.5f, 4.8f, 6f, 2.1f), (6.75f, 3.4f, .9f, 1.3f, 1.05f), (6.75f, 4.6f, .9f, 1.1f, .5f) }, ramps = new[] { (8.7f, -1.1f, 1.5f, 3.2f, 2.1f, 0), (10.7f, 8.1f, 1.5f, 3.2f, 2.1f, 1) },
            signs = new[] { ("은하분식", -7.2f, 2.75f, 2.88f, 3.4f, red), ("학원 상가", -3f, 2.75f, 2.88f, 2.6f, blue), ("문방구", 1f, 2.75f, 2.88f, 3.0f, green), ("피아노 학원", -8.6f, 2.2f, 7.48f, 1.9f, new Color(.45f, .30f, .55f)), ("속셈 학원", 1f, 2.2f, 7.48f, 1.9f, blue), ("떡볶이", -6.4f, 2.15f, -2.44f, 2.0f, red), ("비디오", -11.2f, 2.75f, -5.52f, 2.6f, yel), ("세탁소", 10.9f, 1.6f, .42f, 1.8f, blue), ("버스", 9.8f, 2.35f, -10.2f, 1.2f, green) },
            rooms = new[] { (-7f, 4.5f, 6f, 3f, new Color(.72f, .60f, .50f)), (1f, 4.5f, 6f, 3f, new Color(.60f, .66f, .60f)), (-3f, 6.8f, 14f, 1.6f, new Color(.66f, .66f, .64f)), (-3f, 4.5f, 2f, 3f, new Color(.66f, .66f, .64f)), (-7.2f, 8.8f, 5.6f, 2.4f, new Color(.66f, .54f, .42f)), (.9f, 8.8f, 6.2f, 2.4f, new Color(.62f, .52f, .40f)), (-11.25f, -8f, 5.5f, 5.2f, new Color(.52f, .50f, .58f)), (-3f, 11f, 29f, 1.9f, new Color(.48f, .47f, .45f)) }
        };
    }
    // 입힌 맵에서 올라서는 데랑 계단. 모양은 프리팹에 있고 부딪히는 것만
    void Steps()
    {
        foreach (var q in plats) Solid("올라서는 데", new Vector3(q.x, q.h / 2, q.z), new Vector3(q.w, q.h, q.d));
        foreach (var q in ramps) Wedge(q);
    }
    // 지붕 있는 데(상가, 비디오 가게). 안에 들어가면 카메라가 바짝 붙고, 그래도 천장 위로 올라가면 지붕이 걷힘
    public static readonly Bounds[] Roofs = { new Bounds(new Vector3(-3, 5, 6.5f), new Vector3(14, 12, 7)), new Bounds(new Vector3(-11.25f, 5, -8), new Vector3(5.5f, 12, 5.2f)) };
    public int Under(Vector3 p) { if (pre == null || plats.Length == 0) return -1; for (int i = 0; i < Roofs.Length; i++) { var b = Roofs[i]; if (Mathf.Abs(p.x - mil.x - b.center.x) < b.extents.x && Mathf.Abs(p.z - mil.y - b.center.z) < b.extents.z) return i; } return -1; }
    // 넓은 데서는 애들이 옥상이랑 가게 안으로도 숨으러 감
    public Vector2 Hide()
    {
        if (plats.Length > 0 && Random.value < .45f) { if (Random.value < .3f) { var r = plats[1]; return new Vector2(r.x + Random.Range(-.4f, .4f) * r.w, r.z + Random.Range(-.4f, .4f) * r.d); } var q = rooms[Random.Range(0, rooms.Length)]; return new Vector2(q.x + Random.Range(-.4f, .4f) * q.w, q.z + Random.Range(-.4f, .4f) * q.d); }
        return mid + new Vector2(Random.Range(-1f, 1f) * (hx - 1), Random.Range(-1f, 1f) * (hz - .9f));
    }
    static Font gul; static Material gulM;
    void Yard()      // 상가에만 있는 것: 방바닥, 올라서는 데, 계단, 간판, 바깥 건물
    {
        float e = .002f; foreach (var q in rooms) Cube(new Vector3(q.x, e += .0008f, q.z), new Vector3(q.w, .004f, q.d), q.c); var conc = new Color(.66f, .65f, .62f);
        foreach (var q in plats) { var g = Solid("올라서는 데", new Vector3(q.x, q.h / 2, q.z), new Vector3(q.w, q.h, q.d)); var r = Cube(new Vector3(q.x, q.h / 2, q.z), new Vector3(q.w, q.h, q.d), q.h > 1.5f ? new Color(.68f, .60f, .54f) : q.h > .3f ? new Color(.70f, .56f, .38f) : conc).GetComponent<Renderer>(); if (q.h > .8f) things.Add(new Thing { b = r.bounds, r = new[] { r }, was = new[] { r.sharedMaterial }, low = .3f }); if (q.h > 1.5f) Cube(new Vector3(q.x, q.h + .003f, q.z), new Vector3(q.w - .3f, .006f, q.d - .3f), new Color(.36f, .54f, .44f)); }
        foreach (var q in ramps)
        {
            Wedge(q);
            var rs = new List<Renderer>(); int n = 12; for (int i = 0; i < n; i++) { float t = (i + .5f) / n, h = q.h * (i + .55f) / n; rs.Add(Cube(new Vector3(q.x, h / 2, q.z + (q.up == 0 ? t - .5f : .5f - t) * q.d), new Vector3(q.w, h, q.d / n + .005f), i % 2 == 0 ? conc : conc * .93f).GetComponent<Renderer>()); }
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); things.Add(new Thing { b = b, r = rs.ToArray(), was = rs.ConvertAll(r => r.sharedMaterial).ToArray(), low = .3f });
        }
        if (signs.Length > 0 && !gul) { gul = Font.CreateDynamicFontFromOSFont(new[] { "Malgun Gothic Bold", "Malgun Gothic" }, 64); gulM = new Material(Resources.Load<Shader>("Eol/Gul")); Font.textureRebuilt += f => { if (f == gul) gulM.mainTexture = gul.material.mainTexture; }; }
        foreach (var q in signs)
        {
            var g = Cube(new Vector3(q.x, q.y, q.z), new Vector3(q.w, .52f, .08f), q.c); var r = g.GetComponent<Renderer>(); things.Add(new Thing { b = r.bounds, r = new[] { r }, was = new[] { r.sharedMaterial } });
            var t = new GameObject("글씨").AddComponent<TextMesh>(); t.transform.SetParent(root.transform); t.transform.position = new Vector3(q.x, q.y, q.z - .05f); t.font = gul; t.fontSize = 64; t.characterSize = .058f; t.fontStyle = FontStyle.Bold; t.anchor = TextAnchor.MiddleCenter; t.text = q.s; t.color = Color.white; var m = t.GetComponent<MeshRenderer>(); m.sharedMaterial = gulM; gulM.mainTexture = gul.material.mainTexture; words.Add((t, things[things.Count - 1]));
        }
        // 바깥. 상가 뒤랑 옆에 선 건물
        var win = new Color(.26f, .32f, .40f); foreach (var (x, z, w, d, h, c) in new[] { (-9f, 17f, 13f, 7f, 10f, new Color(.74f, .68f, .60f)), (5f, 17.5f, 12f, 7f, 13f, new Color(.66f, .64f, .62f)), (20f, 5f, 7f, 16f, 11f, new Color(.70f, .58f, .50f)), (-20.5f, 3f, 7f, 20f, 12f, new Color(.70f, .70f, .66f)), (20f, -12f, 7f, 12f, 8f, new Color(.62f, .62f, .60f)) }) { Cube(new Vector3(x, h / 2, z), new Vector3(w, h, d), c); for (float y = 2; y < h - 1; y += 2.8f) { Cube(new Vector3(x, y, z), new Vector3(w * .86f, 1.2f, d + .04f), win); Cube(new Vector3(x, y, z), new Vector3(w + .04f, 1.2f, d * .86f), win); } }
    }
    void Wedge((float x, float z, float w, float d, float h, int up) q)
    {
        // 속까지 막힌 쐐기. 얇은 판으로 하면 옆에서 밑으로 파고듦
        float x0 = q.x - q.w / 2, x1 = q.x + q.w / 2, lo = q.up == 0 ? q.z - q.d / 2 : q.z + q.d / 2, hi = q.up == 0 ? q.z + q.d / 2 : q.z - q.d / 2; var mesh = new Mesh { vertices = new[] { new Vector3(x0, 0, lo), new Vector3(x1, 0, lo), new Vector3(x0, 0, hi), new Vector3(x1, 0, hi), new Vector3(x0, q.h, hi), new Vector3(x1, q.h, hi) }, triangles = new[] { 0, 1, 2, 1, 3, 2, 0, 4, 1, 1, 4, 5, 2, 3, 4, 3, 5, 4, 0, 2, 4, 1, 5, 3 } };
        var g = new GameObject("계단") { layer = 2 }; g.transform.SetParent(root.transform); var mc = g.AddComponent<MeshCollider>(); mc.convex = true; mc.sharedMesh = mesh;
    }
    readonly List<(TextMesh t, Thing on)> words = new List<(TextMesh, Thing)>();
    GameObject Solid(string n, Vector3 at, Vector3 size) { var g = new GameObject(n) { layer = 2 }; g.transform.SetParent(root.transform); g.transform.position = at; g.AddComponent<BoxCollider>().size = size; return g; }
}
#endif
