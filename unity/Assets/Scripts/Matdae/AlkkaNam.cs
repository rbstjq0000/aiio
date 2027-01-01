using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 알까기를 사람끼리. 구르는 셈은 양쪽이 똑같이 하고, 친 쪽이 미리 굴려 본 끝자리를 같이 보내서 끝에 맞춤
// 편지: 3 고른 모양, 4 튕김(끝자리까지), 5 몰래 밀기, 6 걸렸다, 7 못 봤다
public partial class Alkka : IGugyeong
{
    const float Jehan = 20, Bulsi = .9f; float yaT; (Vector2 p, bool off)[] namKkeut; int NamI(int i) => nam.geoul ? (i + AlkkaRule.N) % (AlkkaRule.N * 2) : i;
    IEnumerator NamMoyang(int na, System.Action<int> f) { nam.Il(3, w => w.Write((byte)na)); while (nam.il.Count == 0) yield return null; var (j, r) = nam.il.Dequeue(); if (j != 3) { nam.eogeut++; yield break; } f(r.ReadByte()); }
    void NamSsem(int id, Vector2 d, float pw) { var c = rule.Copy(); c.Shoot(id, d, pw); c.Run(); nam.Il(4, w => { w.Write((byte)NamI(id)); nam.Jeom(w, d); w.Write(pw); for (int i = 0; i < AlkkaRule.N * 2; i++) { var s = c.all[NamI(i)]; nam.Jeom(w, s.p); w.Write(s.off); } }); }
    void NamMatchum() { if (namKkeut == null) return; for (int i = 0; i < namKkeut.Length; i++) { var s = rule.all[i]; var (p, off) = namKkeut[i]; if (s.off != off || !off && (s.p - p).magnitude > .002f) { nam.eogeut++; Debug.Log($"[이야기] 알까기 어긋남 {i} {s.p:0.000}/{p:0.000} {s.off}/{off}"); } if (off && !s.off) stone[i].localPosition = new Vector3(p.x, Ground + .0045f, p.y); s.off = off; if (!off) { s.p = p; stone[i].localPosition = On(p); } s.v = Vector2.zero; } namKkeut = null; }

    IEnumerator NamJeo()
    {
        phase = "1겨누기"; near = false; me.Go(An); him.Face(5); me.Face(0); Eye(true); cam.To(new Vector3(-.47f, .34f, 0), new Vector3(.12f, .05f, 0), 46, .5f, .10f); nam.bom = false; int id = -1; var d = Vector2.left; float nu = 0; talk.Hint("왼쪽 단추", "몰래 미는 거 잡기");
        while (true)
        {
            float dt = Time.deltaTime, k = 1 - Mathf.Exp(-dt * 16); if (nam.bom) { id = NamI(Mathf.Clamp((int)nam.b, 0, AlkkaRule.N * 2 - 1)); if (nam.son != Vector2.zero) d = Vector2.Lerp(d, nam.son.normalized, k).normalized; nu = Mathf.Lerp(nu, nam.a, k); }
            if (id >= 0 && !rule.all[id].off) { var at = rule.all[id].p; him.Go(Bend(Sit_(1, at)), 3); him.See(W(On(at))); me.See(W(On(at))); Finger(him, 1, at, d, nu, dt); ring.Set(at, .0165f, new Color(1, 1, 1, .5f)); cam.Focus(On(at)); } yaT -= dt; if (Click && yaT <= 0) { yaT = 1.5f; Snd("desk", .4f, 1.3f); me.Kick(3, 8); }
            if (nam.il.Count > 0)
            {
                var (j, r) = nam.il.Dequeue(); Bare(); talk.Hint(); if (j == 4) { int i = NamI(r.ReadByte()); var nd = nam.Jeom(r); float pw = r.ReadSingle(); var kk = new (Vector2, bool)[AlkkaRule.N * 2]; for (int n = 0; n < kk.Length; n++) { var p = nam.Jeom(r); kk[NamI(n)] = (p, r.ReadBoolean()); } namKkeut = kk; yield return Shoot(1, i, nd, pw); yield break; }
                if (j == 5) { bool jap = false; for (float t = 0; t < Bulsi && !jap; t += Time.deltaTime) { yield return null; yaT -= Time.deltaTime; if (Click && yaT <= 0) jap = true; } nam.Il((byte)(jap ? 6 : 7)); yield return NamMil(1, jap); yield break; }
            }
            yield return null;
        }
    }
    IEnumerator NamNudge() { nam.Il(5); phase = "밀기"; sneaks++; me.Go(Reach_, 3.4f, .8f); me.Face(5); byte d = 7; for (float t = 0; t < 4; t += Time.deltaTime) { if (nam.il.Count > 0) { d = nam.il.Dequeue().j; break; } yield return null; } son.Hide(); yield return NamMil(0, d == 6); }
    // w가 몰래 밀었음. 안 들켰으면 저쪽 알 하나가, 들켰으면 제 알 하나가 떨어짐
    IEnumerator NamMil(int w, bool jap)
    {
        float Rim(AlkkaRule.Stone s) => Mathf.Min(AlkkaRule.Hx - Mathf.Abs(s.p.x), AlkkaRule.Hz - Mathf.Abs(s.p.y)); int by = jap ? 1 - w : w; var b = Body(by); var o = Body(1 - by); var s0 = rule.all.Where(s => s.side == 1 - by && !s.off).OrderBy(s => Mathf.Round(Rim(s) * 1000)).ThenBy(s => NamI(s.id)).First();
        if (jap) { phase = "걸림"; Eye(false); hud.Big("반칙", 1.1f, Gold); Snd("desk", .8f); b.Go(Point_, 4, .6f); b.Face(6); b.See(o.Head.position); o.Face(3); StartCoroutine(Let(o)); o.Go(An); cam.To(new Vector3(0, .82f, -1.62f), new Vector3(0, .28f, 0), 38, 0); cam.Shake(.5f); yield return new WaitForSeconds(1.6f); }
        phase = "밀기"; Sit_(by, s0.p); b.Go(Reach_, 3); yield return Reach(b, W(On(s0.p, .04f)), .25f); yield return Off(s0, b); son.Hide(); StartCoroutine(Let(b)); Home(0); Home(1); b.Go(An); b.Face(jap ? 2 : 0); Count(); last = jap ? "밀다가 걸림" : "몰래 밀기"; yield return new WaitForSeconds(.5f); b.Face(0); o.Face(0); rule.turn = 1 - w;
    }

    public void Gwan(List<GwanJeom> l) { for (int i = 0; i < stone.Count; i++) if (stone[i] && stone[i].gameObject.activeSelf) l.Add(new GwanJeom { t = stone[i], kind = rule != null && rule.all[i].side == black ? 0 : 1, son = -1 }); }
    public GameObject GwanMal(int k) { var g = Part(k == 0 ? "al0" : "al1", Vector3.zero).gameObject; return g; } public void GwanMat(GameObject g, Vector2 mo) { } public int GwanSu(int w) => rule == null ? 0 : AlkkaRule.N - rule.Left(1 - w); public float GwanBan => .95f;
}
