#if MAKCHA_TEST
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 시험 -gut 몇 군데: 구석마다 나를 세우고 애들이 나가는 길을 막게 한 다음, 자판으로 나와 봄. -gutyet이면 옛날처럼 안 비킴
public class GutTest : MonoBehaviour
{
    static bool film => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-gutfilm") > 0; static float fk; public static Vector3? ga; static Vector3 F(Vector3 v) { v.y = 0; return v; }
    public static void Sijak(int n, bool yet) { Bikyeo.kkeum = yet; var g = new GameObject("구석 시험"); DontDestroyOnLoad(g); g.AddComponent<GutTest>().StartCoroutine(Hae(n)); }
    static IEnumerator Hae(int want)
    {
        Iyagi iy; while (!(iy = Iyagi.one) || !Iyagi.me || !iy.Mine) { ga = Iyagi.me ? Iyagi.me.transform.position : Vector3.zero; yield return null; } ga = Iyagi.me.transform.position; yield return new WaitForSeconds(1); var me = Iyagi.me; var o = me.transform.position; ga = o;
        var l = new List<(Vector3 p, int m)>(); for (float x = -14; x <= 14; x += .5f) for (float z = -14; z <= 14; z += .5f) { var p = new Vector3(o.x + x, o.y, o.z + z); if (!Gil.Open(p)) continue; int m = Bikyeo.Makhin(p); if (m < 7 || m > 11) continue; l.Add((p, m)); }
        l = l.OrderByDescending(q => q.m).ToList(); var sp = new List<Vector3>(); var no_ = new List<Vector3>(); foreach (var q in l) { if (sp.Count >= want) break; if (!sp.All(s => F(s - q.p).magnitude > 1.6f) || !no_.All(s => F(s - q.p).magnitude > 1.2f)) continue; var w = Gil.Find(o, q.p); if (F(w[w.Count - 1] - q.p).magnitude > .1f) { no_.Add(q.p); if (no_.Count % 4 == 0) yield return null; } else sp.Add(q.p); } Iyagi.Note($"구석 후보 {l.Count}, 고름 {sp.Count}, 못 가는 데 {no_.Count}"); var ae = Iyagi.All.Where(b => b && b != me && !b.big && b.isActiveAndEnabled).OrderByDescending(b => b.follow == me).ThenBy(b => F(b.transform.position - o).magnitude).Take(2).ToList(); Iyagi.Note("구석 애들 " + string.Join(", ", ae.Select(b => $"{b.who} {b.transform.position}")) + $" 나 {o}"); int bad = 0; float sum = 0;
        for (int i = 0; i < sp.Count; i++)
        {
            if (!iy.Mine) { Iyagi.Note("구석 그만. 이야기가 넘어감"); break; } var p = sp[i]; var road = Gil.Find(p, o); float len = 0; var at = p; Vector3 On(float s) { var a = p; foreach (var q in road) { float d = F(q - a).magnitude; if (d >= s) return Vector3.Lerp(a, q, s / d); s -= d; a = q; } return a; } var first = F(On(.7f) - p).normalized; var side = Vector3.Cross(Vector3.up, first);
            ga = p; p.y = Gil.Floor(p, p.y) is var y0 && y0 > -50 ? y0 : p.y; Mom(me, p); for (int k = 0; k < ae.Count; k++) { if (!ae[k].Tago) { ae[k].Rise(); ae[k].Halt(); ae[k].Follow(me, k); } var q = p + first * .58f + side * (k == 0 ? -.22f : .24f); if (!Gil.Open(q)) q = p + first * (.55f + .3f * k); q.y = Gil.Floor(q, p.y) is var fy && fy > -50 ? fy : p.y; if (ae[k].Tago) Mom(ae[k], q); else ae[k].transform.position = q; } iy.boy.cam.yaw = Mathf.Atan2(first.x, first.z) * Mathf.Rad2Deg; for (float h = 0; h < 1.1f; h += Time.deltaTime) { Mom(me, p); yield return null; }
            IyTest.Pic($"구석{i}_앞"); var goal = On(2.6f); ga = goal; float t = 0, shot = .35f, tu = 0, clip = 0; while (t < 5 && iy.Mine && F(me.transform.position - p).magnitude < 1.7f && F(me.transform.position - goal).magnitude > .4f) { yield return null; t += Time.deltaTime; float nn = 9; foreach (var b in ae) if (b && b.isActiveAndEnabled) nn = Mathf.Min(nn, F(b.transform.position - me.transform.position).magnitude); if (nn < .30f) clip += Time.deltaTime; tu = Mathf.Max(tu, .47f - nn); if (film) { if ((fk += Time.deltaTime) > .08f) { fk = 0; IyTest.Pic($"구석{i}_{t:0.00}"); } } else if (t > shot && shot < 2) { IyTest.Pic($"구석{i}_{shot:0.0}"); shot += .5f; } }
            bool no = t >= 5; if (no) bad++; sum += t; Iyagi.Note($"구석 {i} {iy.scene} ({p.x:0.0} {p.z:0.0}) {(no ? "갇힘" : t.ToString("0.0") + "초")} 겹침 {tu * 100:0}cm {clip:0.0}초 높이 {me.transform.position.y - ae[0].transform.position.y:0.00}");
        }
        Iyagi.Note($"구석 다 봄 {iy.scene}: {sp.Count}군데, 갇힘 {bad}, 평균 {sum / Mathf.Max(1, sp.Count):0.0}초"); yield return new WaitForSeconds(.3f); Application.Quit();
    }
    void Update() { if (ga is Vector3 p) Iyagi.Aim(p); }
    static void Mom(Baeu b, Vector3 p) { var c = b.GetComponent<CharacterController>(); bool on = c.enabled; c.enabled = false; b.transform.position = p; c.enabled = on; }
}
#endif
