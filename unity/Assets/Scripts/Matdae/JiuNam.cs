using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 지우개 따먹기를 사람끼리. 물리는 컴퓨터마다 조금씩 달라서 친 쪽이 굴러간 길을 통째로 보내고 저쪽은 그대로 틂
// 편지: 3 고른 지우개, 4 쳤다(길까지), 5 몰래 무릎, 6 걸렸다, 7 못 봤다, 8 걸쳐서 다시 놓은 자리, 10 판에 놓은 자리
public partial class Jiu : IGugyeong
{
    const float Jehan = 20, Bulsi = .9f; float yaT; static readonly Quaternion Ban = Quaternion.Euler(0, 180, 0);
    Vector3 JaD(Vector3 v) => nam.geoul ? new Vector3(-v.x, v.y, -v.z) : v; Quaternion JaD(Quaternion q) => nam.geoul ? Ban * q : q; int Jjok(int w) => nam.geoul ? 1 - w : w;      // 오가는 것은 늘 방장 쪽 자리
    void Put_(BinaryWriter w, JiuRule.Put p) { var v = JaD(p.p); var q = JaD(p.q); w.Write(v.x); w.Write(v.y); w.Write(v.z); w.Write(q.x); w.Write(q.y); w.Write(q.z); w.Write(q.w); }
    void Put_(BinaryReader r, JiuRule.Put p) { p.p = JaD(new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle())); p.q = JaD(new Quaternion(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle())); }
    IEnumerator Gidari(byte j, System.Action<BinaryReader> f) { while (nam.il.Count == 0) yield return null; var (k, r) = nam.il.Dequeue(); if (k != j) { nam.eogeut++; Debug.Log($"[이야기] 지우개 어긋남 {j}/{k}"); } else f(r); }

    // 둘 다 고를 때까지 기다렸다가 방장이 놓은 자리에 같이 놓음
    IEnumerator NamNoki(int k) { nam.Il(3, w => w.Write((byte)k)); kind[1] = -1; yield return Gidari(3, r => kind[1] = r.ReadByte()); if (kind[1] < 0 || !own[1].Contains(kind[1])) kind[1] = own[1][0]; }
    IEnumerator NamJari() { if (!nam.geoul) nam.Il(10, w => { Put_(w, rule.put[0]); Put_(w, rule.put[1]); }); else yield return Gidari(10, r => { Put_(r, rule.put[1]); Put_(r, rule.put[0]); }); }
    IEnumerator NamDasi(int w) { if (w == 0) nam.Il(8, q => Put_(q, rule.put[0])); else yield return Gidari(8, r => Put_(r, rule.put[1])); }

    static short Sz(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v * 20000), -32767, 32767); static sbyte Qz(float v) => (sbyte)Mathf.Clamp(Mathf.RoundToInt(v * 127), -127, 127);
    void NamSsem(JiuRule.Play_ b, Vector2 d, float far, int style) => nam.Il(4, w =>
    {
        nam.Jeom(w, d); w.Write(far); w.Write((byte)style); int n = b.p[0].Count; w.Write((ushort)n); for (int s = 0; s < 2; s++) { int k = Jjok(s); for (int i = 0; i < n; i += 2) { var v = JaD(b.p[k][i]); var q = JaD(b.q[k][i]); w.Write(Sz(v.x)); w.Write(Sz(v.y)); w.Write(Sz(v.z)); w.Write(Qz(q.x)); w.Write(Qz(q.y)); w.Write(Qz(q.z)); w.Write(Qz(q.w)); } Put_(w, rule.put[k]); w.Write(b.off[k]); }
        w.Write((sbyte)(b.top < 0 ? -1 : Jjok(b.top))); w.Write((sbyte)(b.lean < 0 ? -1 : Jjok(b.lean))); w.Write((byte)b.knocks.Count); foreach (var c in b.knocks) { w.Write(c.t); w.Write(c.k); w.Write((byte)Jjok(c.who)); w.Write(c.each); }
    });
    JiuRule.Play_ NamIlgi(BinaryReader r, out Vector2 d, out float far, out int style)
    {
        var b = new JiuRule.Play_(); d = nam.Jeom(r); far = r.ReadSingle(); style = r.ReadByte(); int n = r.ReadUInt16(); for (int s = 0; s < 2; s++) { int k = Jjok(s); for (int i = 0; i < n; i += 2) { var v = JaD(new Vector3(r.ReadInt16() / 20000f, r.ReadInt16() / 20000f, r.ReadInt16() / 20000f)); var q = JaD(new Quaternion(r.ReadSByte(), r.ReadSByte(), r.ReadSByte(), r.ReadSByte()).normalized); if (i > 0) { b.p[k].Add((b.p[k][i - 2] + v) / 2); b.q[k].Add(Quaternion.Slerp(b.q[k][i - 2], q, .5f)); } b.p[k].Add(v); b.q[k].Add(q); } Put_(r, rule.put[k]); b.off[k] = r.ReadBoolean(); }
        int t = r.ReadSByte(), l = r.ReadSByte(); b.top = t < 0 ? -1 : Jjok(t); b.lean = l < 0 ? -1 : Jjok(l); for (int c = r.ReadByte(); c > 0; c--) b.knocks.Add(new JiuRule.Knock { t = r.ReadSingle(), k = r.ReadSingle(), who = Jjok(r.ReadByte()), each = r.ReadBoolean() }); return b;
    }
    IEnumerator NamJeo()
    {
        phase = "1겨누기"; near = false; Eye(true); him.Face(5); me.Face(0); him.Go(Bow); me.Go(Lap); var from = F(rule.put[1].p); var foe = F(rule.put[0].p); cam.To(new Vector3(-.47f, .36f, 0), new Vector3(.10f, .06f, 0), 50, .5f, .10f); nam.bom = false; var p0 = rule.put[1]; var d = (foe - from).normalized; float nu = 0; me.See(W(new Vector3(from.x, .02f, from.y))); him.See(W(new Vector3(foe.x, 0, foe.y))); talk.Hint("왼쪽 단추", "무릎 치는 거 잡기");
        while (true)
        {
            float dt = Time.deltaTime, k = 1 - Mathf.Exp(-dt * 16); if (nam.bom) { d = Vector2.Lerp(d, nam.son.normalized, k).normalized; nu = Mathf.Lerp(nu, nam.a, k); way = nam.b > .5f ? 1 : 0; } Thumb(him, 1, d, nu, dt); Tilt(p0, d, rule.Span(1, d), way == 0 ? nu : 0); him.Face(nu > .05f ? 6 : 5); cam.Near(nu * .4f); cam.Focus(new Vector3(from.x, .03f, from.y)); yaT -= dt; if (Click && yaT <= 0) { yaT = 1.5f; Snd("desk", .4f, 1.3f); me.Go(Hak.Eager, 5, .6f); }
            if (nam.il.Count > 0)
            {
                var (j, r) = nam.il.Dequeue(); cam.Near(0); talk.Hint(); if (j == 4) { onda = NamIlgi(r, out var nd, out float far, out int st); way = Mathf.Min(1, st); how = ""; yield return Shoot(1, nd, far, st); yield break; }
                if (j == 5) { bool jap = false; for (float t = 0; t < Bulsi && !jap; t += Time.deltaTime) { yield return null; yaT -= Time.deltaTime; if (Click && yaT <= 0) jap = true; } nam.Il((byte)(jap ? 6 : 7)); if (jap) { yield return Georlim(1); yield break; } while (nam.il.Count == 0) yield return null; continue; }
            }
            yield return null;
        }
    }
    IEnumerator NamKnee()
    {
        nam.Il(5); phase = "무릎"; son.Hide(); StartCoroutine(Let(me)); me.Face(6); me.Go(Hak.Back_, 4, .7f); byte d = 7; for (float t = 0; t < 4; t += Time.deltaTime) { if (nam.il.Count > 0) { d = nam.il.Dequeue().j; break; } yield return null; } if (d == 6) yield return Georlim(0); else yield return Knee(false);
    }
    // 들킴. 한 번 더 치는 것은 저쪽
    IEnumerator Georlim(int w)
    {
        phase = "걸림"; var me = Body(w); var him = Body(1 - w); Snd("desk", .6f, .8f); Eye(false); hud.Big("반칙", 1.1f, Gold); him.Go(Hak.Accuse, 4, .6f); him.Face(6); him.See(me.Head.position); me.Face(3); me.Go(Lap, 4, .3f); cam.To(new Vector3(0, .50f, -1.45f), new Vector3(0, .26f, 0), 38, 0); yield return new WaitForSeconds(2); me.Face(4); yield return new WaitForSeconds(.7f); him.Face(0); me.Face(0); last = "무릎 쓰다 걸림"; rule.turn = 1 - w;
    }

    public void Gwan(List<GwanJeom> l) { for (int k = 0; k < JiuRule.Kinds; k++) if (thing[k]) l.Add(new GwanJeom { t = thing[k], kind = k, son = -1 }); }
    public GameObject GwanMal(int k) { var o = new GameObject("구경 지우개"); var m = new GameObject("모양"); m.transform.SetParent(o.transform, false); m.AddComponent<MeshFilter>().sharedMesh = thing[k].GetComponentInChildren<MeshFilter>().sharedMesh; m.AddComponent<MeshRenderer>().sharedMaterial = rubberMat; return o; }
    public void GwanMat(GameObject g, Vector2 mo) { } public int GwanSu(int w) => won[w].Count; public float GwanBan => .95f;
}
