using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 손가락 축구를 사람끼리. 막는 사람 손가락이 진짜로 움직이니까 막혔는지는 막는 쪽이 정함
// 편지: 4 튕김, 5 어떻게 됐나(막는 쪽이 보냄)
public partial class Chuk : IGugyeong
{
    const float Jehan = 18; int NamI(int i) => nam.geoul && i > 0 ? 3 - i : i;
    void NamMak() => nam.Son(new Vector2(0, r.keep[0]), 0, -1, Time.deltaTime);      // 내 골키퍼 손가락
    void NamKyeolgwa() => nam.Il(5, w => { for (int i = 0; i < 3; i++) { int k = NamI(i); nam.Jeom(w, r.p[k]); w.Write(r.off[k]); } w.Write(r.crossed); w.Write(r.touched); w.Write(r.fell); w.Write(r.blocked); w.Write((sbyte)(nam.geoul ? -r.goal : r.goal)); });
    IEnumerator NamGidari()
    {
        for (float t = 0; t < 8 && nam.il.Count == 0; t += Time.deltaTime) yield return null; if (nam.il.Count == 0) yield break; var (j, q) = nam.il.Dequeue(); if (j != 5) { nam.eogeut++; yield break; } var from = (Vector2[])r.p.Clone(); var to = new Vector2[3]; for (int i = 0; i < 3; i++) { int k = NamI(i); to[k] = nam.Jeom(q); r.off[k] = q.ReadBoolean(); if (!r.off[k]) coin[k].gameObject.SetActive(true); } r.crossed = q.ReadBoolean(); r.touched = q.ReadBoolean(); r.fell = q.ReadBoolean(); r.blocked = q.ReadBoolean(); int g = q.ReadSByte(); r.goal = nam.geoul ? -g : g;
        float far = 0; for (int i = 0; i < 3; i++) if (!r.off[i]) far = Mathf.Max(far, (from[i] - to[i]).magnitude); if (far > .004f) Debug.Log($"[이야기] 손가락 축구 맞춤 {far * 1000:0}mm"); for (float t = 0; t < .12f && far > .0005f; t += Time.deltaTime) { for (int i = 0; i < 3; i++) r.p[i] = Vector2.Lerp(from[i], to[i], t / .12f); Place(0); yield return null; } for (int i = 0; i < 3; i++) { r.p[i] = to[i]; r.v[i] = Vector2.zero; } Place(0);
    }
    IEnumerator NamHis()
    {
        shot_ = false; cam.To(new Vector3(-.50f, .36f, 0), new Vector3(.06f, .02f, 0), 48, .4f, .1f); talk.Hint("마우스", "손가락으로 막기"); nam.bom = false; int id = -1; var d = Vector2.left; float nu = 0;
        while (true)
        {
            float dt = Time.deltaTime, k = 1 - Mathf.Exp(-dt * 18); if (nam.bom && nam.b >= 0) { id = NamI(Mathf.Clamp((int)nam.b, 0, 2)); if (nam.son != Vector2.zero) d = Vector2.Lerp(d, nam.son.normalized, k).normalized; nu = Mathf.Lerp(nu, nam.a, k); } if (id >= 0) { r.id = id; Finger(r.p[id], d, nu, dt); him.See(W(On(r.p[id]))); ring.Set(r.p[id], .0170f, new Color(1, 1, 1, .5f)); Gate_(id, .5f); } Guard(0, dt); NamMak();
            if (nam.il.Count > 0) { var (j, q) = nam.il.Dequeue(); if (j == 4) { int i = NamI(q.ReadByte()); var nd = nam.Jeom(q); float pw = q.ReadSingle(); Bare(); how = ""; yield return Go_(i, nd, pw); NamKyeolgwa(); if (r.goal == 0) him.Face(0); yield break; } nam.eogeut++; } yield return null;
        }
    }
    public void Gwan(List<GwanJeom> l) { foreach (var c in coin) if (c && c.gameObject.activeSelf) l.Add(new GwanJeom { t = c, kind = 0, son = -1 }); for (int i = 0; i < posts.Count; i++) if (posts[i].gameObject.activeSelf) l.Add(new GwanJeom { t = posts[i], kind = 1 + i, son = -1 }); }
    public GameObject GwanMal(int k) { var g = Instantiate((k == 0 ? coin[0] : posts[k - 1]).gameObject); g.SetActive(true); return g; } public void GwanMat(GameObject g, Vector2 mo) { } public int GwanSu(int w) => score[w]; public float GwanBan => .95f;
}
