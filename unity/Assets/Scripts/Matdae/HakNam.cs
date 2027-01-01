using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 학종이를 사람끼리. 친 쪽이 셈한 결과를 그대로 보냄. 몰래 부는 것은 저쪽이 못 보고 지나가야 됨: 부는 동안(.9초) 저쪽이 왼쪽 단추를 누르면 걸림
// 편지: 4 손뼉(친 결과까지), 5 몰래 불기 시작, 6 걸렸다, 7 못 봤다
public partial class Hak : IGugyeong
{
    const float Jehan = 22, Bulsi = .9f; float yaT;      // 한 번 치는 데 쓸 수 있는 시간
    void NamSsem(HakRule.Blow b, float k) => nam.Il(4, w => { nam.Jeom(w, b.at); w.Write(gak); w.Write(k); w.Write((byte)b.moves.Count); foreach (var m in b.moves) { w.Write((byte)m.id); w.Write(m.won); nam.Jeom(w, m.to); nam.Gak(w, m.yaw1); nam.Gak(w, m.ddeg); nam.Gak(w, m.lift1); w.Write(m.gap1); w.Write(m.high); w.Write(m.sec); w.Write(m.wait); } });
    HakRule.Blow NamIlgi(System.IO.BinaryReader r, out float k)
    {
        var b = new HakRule.Blow { at = nam.Jeom(r) }; gak = r.ReadSingle(); k = r.ReadSingle(); b.ddeg = HakRule.Ap(1) + gak; for (int n = r.ReadByte(); n > 0; n--) { int id = r.ReadByte(); var s = rule.all[id]; var m = new HakRule.Move { id = id, won = r.ReadBoolean(), to = nam.Jeom(r), yaw1 = nam.Gak(r), ddeg = nam.Gak(r), lift1 = nam.Gak(r), gap1 = r.ReadSingle(), high = r.ReadSingle(), sec = r.ReadSingle(), wait = r.ReadSingle(), from = s.at, yaw0 = s.yaw, lift0 = s.lift, gap0 = s.gap, lvl0 = s.lvl }; m.yaw1 = s.yaw + Mathf.DeltaAngle(s.yaw, m.yaw1); if (m.won) b.won++; b.moves.Add(m); }
        var c = rule.Bogi(b.at, b.ddeg, k); if (c.won != b.won || c.moves.Count != b.moves.Count) { nam.eogeut++; Debug.Log($"[이야기] 학종이 어긋남 {b.won}/{c.won} {b.moves.Count}/{c.moves.Count}"); } return b;
    }
    IEnumerator NamJeo()
    {
        phase = "1겨누기"; near = false; aim = new Vector2(.14f, 0); gak = draw = 0; me.Go(Idle_); him.Go(Eager); him.Face(5); me.Face(0); nam.bom = false; cam.To(new Vector3(-.38f, .40f, 0), new Vector3(.05f, .03f, 0), 52, .5f, .08f); talk.Hint("왼쪽 단추", "몰래 부는 거 잡기");
        while (true)
        {
            float dt = Time.deltaTime, k = 1 - Mathf.Exp(-dt * 16); if (nam.bom) { aim = Vector2.Lerp(aim, nam.son, k); gak = Mathf.Lerp(gak, nam.a, k); draw = Mathf.Lerp(draw, nam.b, k); } yeo = nam.bom ? rule.Bogi(aim, HakRule.Ap(1) + gak) : null; Son2(1, aim, draw); him.See(W(new Vector3(aim.x, .02f, aim.y))); me.See(W(new Vector3(aim.x, .02f, aim.y))); him.Go(draw > .1f ? Lift : Eager, 3.4f, .8f); yaT -= dt; if (Click && yaT <= 0) { yaT = 1.5f; Snd("desk", .4f, 1.3f); me.Go(Eager, 5, .6f); }
            if (nam.il.Count > 0)
            {
                var (j, r) = nam.il.Dequeue(); if (j == 4) { var b = NamIlgi(r, out float h); aim = b.at; draw = h; yeo = null; talk.Hint(); yield return Chigi(1, h, b); yield break; }
                if (j == 5) { bool jap = false; yeo = null; him.Go(Down, 3.4f, .8f); him.See(W(Vector3.zero)); StartCoroutine(Let(him)); for (float t = 0; t < Bulsi && !jap; t += Time.deltaTime) { yield return null; yaT -= Time.deltaTime; if (Click && yaT <= 0) jap = true; } nam.Il((byte)(jap ? 6 : 7)); talk.Hint(); yield return Puff(1, jap, true); yield break; }
            }
            yield return null;
        }
    }
    IEnumerator NamPuff()
    {
        nam.Il(5); phase = "불기"; yeo = null; me.Go(Down, 3.4f, .8f); me.Face(6); me.See(W(Vector3.zero)); StartCoroutine(Let(me)); cam.To(new Vector3(-.26f, .17f, 0), new Vector3(.02f, .012f, 0), 50, .24f, .05f); byte d = 7; for (float t = 0; t < 4; t += Time.deltaTime) { if (nam.il.Count > 0) { d = nam.il.Dequeue().j; break; } yield return null; } yield return Puff(0, d == 6, true);
    }

    // ── 옆에서 구경하는 사람한테 보일 것 ── mo는 (휜 만큼, 들린 쪽). 한쪽 귀만 들린 것은 10을 더함
    readonly Dictionary<GameObject, Paper> gwan = new Dictionary<GameObject, Paper>();
    public void Gwan(List<GwanJeom> l) { if (rule == null) return; void D(Paper p) { if (p.g) l.Add(new GwanJeom { t = p.t, kind = p.print, son = -1, mo = p.Mo }); } foreach (var p in paper.Values) D(p); foreach (var q in won) foreach (var p in q) D(p); }
    public GameObject GwanMal(int k) { foreach (var g in new List<GameObject>(gwan.Keys)) if (!g) gwan.Remove(g); var p = new Paper(this, k); gwan[p.g] = p; return p.g; }
    public void GwanMat(GameObject g, Vector2 mo) { if (gwan.TryGetValue(g, out var p)) { p.Mo = mo; p.Shade(); } } public int GwanSu(int w) => Got(w); public float GwanBan => .95f;
}
