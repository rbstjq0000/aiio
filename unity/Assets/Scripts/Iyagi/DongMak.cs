#if EOL
using System.Collections.Generic;
using UnityEngine;

// 동네에서 몸이 물건에 안 박히고 맵 밖으로 안 나가게 막는 것. 전에는 장소마다 손으로 놓은 상자뿐이라 게양대 받침이나 학교 담은 그냥 지나갔음
// 물건은 공이 부딪히는 진짜 모양(Resources/Buditchim)을 몸한테도 그대로 씀. 4번 켜라서 카메라랑 장난감은 모름. 빠진 데 찾기는 dongS=ttul
public partial class Iyagi
{
    // 걸어 다녀도 되는 네모들(x0, x1, z0, z1). 적어 둔 장소는 이 밖을 통째로 막음. 나머지 장소는 장면에 놓인 벽으로 다 막혀 있음
    static readonly Dictionary<string, Vector4[]> MakTeul = new Dictionary<string, Vector4[]>
    {
        { "Maeul", new[] { new Vector4(-48.6f, 17.4f, -12.2f, 14.7f), new Vector4(-15.2f, 15.2f, 14, 39), new Vector4(17.3f, 29.2f, -11.9f, 40), new Vector4(26.75f, 69.85f, -12, 21.9f), new Vector4(29.1f, 69.85f, 21.8f, 40.2f), new Vector4(-48.6f, -17.35f, 14.6f, 17.75f), new Vector4(-26.1f, -23.5f, 17.7f, 18.5f), new Vector4(-76.05f, -17.95f, 18.35f, 54.65f) } },      // 상가 거리, 학원 마당, 사이 찻길, 단지 마당, 놀이터, 교문 앞 보도, 교문, 학교 운동장
        { "Gyo", new[] { new Vector4(-4.32f, 4.12f, -4.12f, 6.42f) } }, { "Oh", new[] { new Vector4(-3.42f, 3.42f, -3.82f, 3.82f) } }, { "Pc", new[] { new Vector4(-3.82f, 3.82f, -4.22f, 8.8f) } },
    };
    // 진짜 모양을 안 쓰는 장소에서 빠진 것(가운데, 크기)
    static readonly Dictionary<string, (Vector3, Vector3)[]> MakSangja = new Dictionary<string, (Vector3, Vector3)[]>
    {
        // 교실은 책상 사이가 좁아서 걸상 다리까지 막으면 못 다님. 풍금, 텔레비전 장, 걸상만
        { "Gyo", new[] { (new Vector3(0, -.5f, 6.4f), new Vector3(10, 1, 1.6f)), (new Vector3(-3.9f, .5f, -1), new Vector3(.58f, 1, 1.2f)), (new Vector3(3.3f, .9f, -3.6f), new Vector3(1, 1.8f, .84f)), (new Vector3(-2.75f, .4f, -1.38f), new Vector3(.38f, .8f, .34f)), (new Vector3(2.07f, .4f, -2.5f), new Vector3(.4f, .8f, .24f)) } },
        // 학원 마당 앞 연석 안쪽이 15cm 꺼져 있던 것. 연석은 아래 비탈로 올라감
        { "Maeul", new[] { (new Vector3(0, -.10f, 14.68f), new Vector3(30.4f, .2f, .66f)) } },
    };
    // 여럿이 같은 데로 들어올 때 내 몫의 자리. b에서 벽에 안 막히고 곧장 걸어갈 수 있는 데만 줄 세워서 n번째를 줌
    Vector3 Jarinae(Vector3 b, float yaw, int n)
    {
        b = Gil.Near(b); float y0 = Gil.Floor(b, b.y); if (y0 > -50) b.y = y0; var l = new List<Vector3>(); float yr = b.y; /* 계단에서 들어오는 데는 줄마다 바닥이 낮아지니 앞줄 높이에서 이어서 잼 */ for (int w = 7; w < 16; w += 8) { l.Clear(); yr = b.y; for (int z = 0; z < 14; z++) for (int x = 0; x < w; x++) { var p = b + Quaternion.Euler(0, yaw, 0) * new Vector3((x + 1) / 2 * (x % 2 == 0 ? .75f : -.75f), 0, z * .8f); float y = Gil.Floor(p, yr); if (y < -50) continue; if (x == 0) yr = y; p.y = y; if (!Gil.Open(p) || (p - b).sqrMagnitude > .01f && !Gil.Line(b, p) && !l.Exists(q => (q - p).sqrMagnitude < 3.3f && Gil.Line(q, p))) continue;      /* 문 앞이 좁으면 앞에 선 애 옆으로 돌아서 이어 섬 */ if (l.Count == n) return p; l.Add(p); } } return l.Count == 0 ? b : l[n % l.Count];
    }
    GameObject makO;
    // 바닥에 구멍이 있거나 밀려서 밑으로 빠지면 끝없이 떨어지지 않게 마지막으로 잘 서 있던 자리로 돌려놓음
    Vector3 seoP; float seoT; string seoS = "";
    void SeoT(float dt)
    {
        if (!me || dnGo || scene != seoS) { seoS = scene; seoT = 0; if (me) seoP = me.transform.position; return; } var p = me.transform.position;
        if (p.y < seoP.y - 5) { Note($"떨어짐 {scene} {p} 도로 {seoP}"); if (me.tt && me.tt.enabled) me.tt.Put(seoP, me.transform.eulerAngles.y); else me.Put(seoP, me.transform.eulerAngles.y, true); boy.cam.Jump(); return; }
        if ((seoT += dt) > .4f && me.cc && me.cc.enabled && me.cc.isGrounded) { seoT = 0; if (Gil.Open(p)) seoP = p; }
    }
    void MakNota(string s)
    {
        if (makO) Destroy(makO); makO = new GameObject("몸 막이"); var m = s == "Gyo" ? null : Resources.Load<Mesh>("Buditchim/" + s);      // 놀이터 기구는 손발 닿는 자리를 따로 적어 둬서 여기 안 들어 있음(MaeulGi는 공만 씀)
        if (m) { var g = New_("진짜 모양"); g.AddComponent<MeshCollider>().sharedMesh = m; }
        if (MakTeul.TryGetValue(s, out var da))
        {
            var xs = new List<float> { -130, 130 }; var zs = new List<float> { -130, 130 }; foreach (var r in da) { xs.Add(r.x); xs.Add(r.y); zs.Add(r.z); zs.Add(r.w); } xs.Sort(); zs.Sort();
            for (int i = 0; i + 1 < xs.Count; i++) for (int j = 0; j + 1 < zs.Count; j++)
            {
                float a = xs[i], b = xs[i + 1], c = zs[j], d = zs[j + 1]; if (b - a < .01f || d - c < .01f) continue; float x = (a + b) / 2, z = (c + d) / 2; bool an = false; foreach (var r in da) if (x > r.x && x < r.y && z > r.z && z < r.w) an = true; if (an) continue;
                var q = New_("맵 밖").AddComponent<BoxCollider>(); q.center = new Vector3(x, 5, z); q.size = new Vector3(b - a, 14, d - c);
            }
        }
        Gil.mom = true; if (MakSangja.TryGetValue(s, out var sj)) foreach (var (c, k) in sj) { var q = New_("물건").AddComponent<BoxCollider>(); q.center = c; q.size = k; }
        if (s == "Maeul") { Bital(new Vector3(-33, -.15f, 14.42f), new Vector3(-33, .012f, 14.80f), 31.2f); Bital(new Vector3(0, -.15f, 14.02f), new Vector3(0, .09f, 14.34f), 30.4f); Bital(new Vector3(8.7f, 0, 23.78f), new Vector3(8.7f, 2.1f, 26.98f), 1.5f); Bital(new Vector3(10.7f, 0, 36.82f), new Vector3(10.7f, 2.1f, 33.62f), 1.5f); Bital(UnGeot.P(0, 0, 11.96f), UnGeot.P(0, 1.52f, 15.48f), 2.16f); foreach (float x in new[] { -2.3f, 2.3f }) Bital(UnGeot.P(x, 0, -12.28f), UnGeot.P(x, 1.05f, -13.78f), 1.56f); }      /* 연석, 학원 계단 둘, 운동장 스탠드 계단, 조회대 계단 둘(디딤판 모서리를 잇는 줄) */
        if (s == "Pc") Bital(new Vector3(0, 0, 3.97f), new Vector3(0, 1.98f, 7.03f), 1.4f);
        if (s == "Maeul") foreach (var (x, z, w) in new[] { (-7f, 24.28f, 2.1f), (7.15f, 41.52f, 1.6f) }) foreach (int k in new[] { -1, 1 }) Bital(DanP(x, 0, z + k * .55f), DanP(x, .15f, z + k * .07f), w);      /* 놀이터 드나드는 데 턱 */
        if (s == "Maeul") foreach (float x in new[] { -9f, 9 }) { Bital(DanP(x, .15f, .42f), DanP(x, .40f, .07f), .96f); Bital(DanP(x, .18f, -.36f), DanP(x, .40f, -.05f), .96f); }      /* 현관 문턱 */
        Gil.Forget(); if (me && !Gil.Open(me.transform.position)) { me.Put(Gil.Near(me.transform.position), me.transform.eulerAngles.y); boy.cam.Jump(); }
        // 턱 앞 비탈. 눈에는 안 보이고 발만 올라감
        void Bital(Vector3 a, Vector3 b, float w) { var g = New_("비탈"); var d = b - a; g.transform.SetPositionAndRotation((a + b) / 2, Quaternion.LookRotation(d)); var q = g.AddComponent<BoxCollider>(); q.size = new Vector3(w, .1f, d.magnitude); q.center = Vector3.down * .05f; }
        GameObject New_(string n) { var g = new GameObject(n); g.layer = 4; g.transform.SetParent(makO.transform, false); return g; }
    }
}
#endif
