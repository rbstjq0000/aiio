using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 고무 딱지를 사람끼리. 씨앗이 같으면 구르는 것도 똑같아서 한 일만 오감. 석 장씩 들고 시작하고, 둘이 든 모양은 같고 빛깔만 다름
// 편지(NamPan): 2 내려침(딱지, 자리, 모은 시간, 견줄 수), 3 깔 딱지, 4 밟을래, 5 그래 밟아. 밟기는 칠 사람이 받아 줘야 밟힘. 벌써 쳤으면 늦은 것
public partial class Ddak
{
    NamPan gn => rubber ? Duel.nam : null;
    class NamSeat : Seat { public override void Tick(Rule r, int me, float dt) { } }

    IEnumerator GnGidari(byte j, System.Action<BinaryReader> f) { while (true) { while (gn.il.Count == 0) yield return null; var (k, r) = gn.il.Dequeue(); if (k == 4) continue; if (k != j) { gn.eogeut++; Debug.Log($"[이야기] 고무 딱지 어긋남 {j}/{k}"); continue; } f(r); yield break; } }
    static void NamPae(int ssi, out Card[] a, out Card[] b) { var g = new System.Random(ssi); var p = new List<int> { 6, 7, 8, 9, 10 }; var h = new List<int> { 0, 1, 2, 3, 4, 5, 6 }; int Ppop(List<int> l) { int i = g.Next(l.Count), v = l[i]; l.RemoveAt(i); return v; } a = new Card[3]; b = new Card[3]; for (int i = 0; i < 3; i++) { int k = Ppop(p); a[i] = new Card(k) { hue = Ppop(h) }; b[i] = new Card(k) { hue = Ppop(h) }; } }

    IEnumerator NamMatch()
    {
        var n = gn; NamPae(n.ssi, out var a, out var b); rule = n.geoul ? Rule.Dollin((uint)n.ssi, a, b, 1 - n.sun) : new Rule((uint)n.ssi, a, b) { turn = n.sun }; seat[0] = new Human(); seat[1] = new NamSeat(); held[0] = held[1] = -1; wetTold = false; Home(); met = true;
        for (int i = 0; i < rule.all.Count; i++) card[i] = Ttakji.Make(this, rule.all[i], shapes[rule.all[i].paper], cardMat); for (int w = 0; w < 2; w++) for (int k = 0; k < rule.hand[w].Count; k++) { Heap(w, k, out var p, out var q); var t = card[rule.hand[w][k]]; t.ToStage(); t.transform.localPosition = p; t.transform.localRotation = q; }
        hud.Hands(rule); me.Face(0); him.Face(0); me.See(him.Head.position); him.See(me.Head.position); cam.To(new Vector3(0, .98f, -3.15f), new Vector3(0, .74f, 0), 35, 0); phase = "인사"; yield return new WaitForSeconds(.3f);
        bool da = false; while (rule.Winner < 0) { if (rule.Last && !da) { da = true; yield return DaMeok(); } if (rule.ground < 0) yield return Lay(1 - rule.turn); yield return Turn(rule.turn); } yield return Finish(rule.Winner);
    }
    // 뺏고 뺏기느라 안 끝나면 이번에 넘기는 사람이 다 가짐
    IEnumerator DaMeok() { phase = "마지막"; talk.Hint(); cam.To(new Vector3(0, .84f, -2.55f), new Vector3(0, .74f, 0), 37, .4f); hud.Big("다 먹기!", 1.4f, new Color32(255, 214, 74, 255)); Snd("ttak", .5f); cam.Shake(.2f); me.Go(Acting.Coil); him.Go(Acting.Coil); me.Face(5); him.Face(5); me.See(him.Head.position); him.See(me.Head.position); yield return new WaitForSeconds(1.3f); me.Face(0); him.Face(0); }

    // 저쪽이 밟겠다고 했나. 한 번 깔린 동안 두 번까지
    bool GnBalb() { while (gn.il.Count > 0) { var (j, _) = gn.il.Dequeue(); if (j == 4 && rule.stomps < Rule.Foul - 1) { gn.Il(5); return true; } } return false; }
    // 내가 겨누는 동안 저쪽이랑 구경하는 애한테 보일 몸이랑 손
    void GnNae(Seat s, float d, float t)
    {
        gn.Son(s.aim, d, s.card, Time.deltaTime); me.Go(d < .05f ? Acting.Aim : d < .5f ? Acting.Pose.Mix(Acting.Aim, Acting.Wind1, d * 2) : Acting.Pose.Mix(Acting.Wind1, Acting.Wind2, d * 2 - 1), 4.2f, .72f); me.Face(d > .05f ? 6 : 5); float na = Jehan - t; if (na < 6 && na > 0) hud.Tag($"{Mathf.CeilToInt(na)}");
    }

    // 저쪽이 치는 차례. 나는 내 딱지를 밟아 둘 수 있음
    IEnumerator NamTurn()
    {
        phase = "1겨누기"; var s = seat[1]; s.Begin(rule, 1); s.card = rule.hand[1].Contains(s.card) ? s.card : rule.hand[1][0]; gn.bom = false; me.Go(Acting.Watch, 2.2f); me.Face(0); him.Face(5); Look(1, At(rule.at)); View(1, .7f); yield return new WaitForSeconds(.1f); yield return Take(1, s.card); him.Go(Acting.Aim, 2.8f, .78f); bool bulT = false; float balT = 0;
        while (true)
        {
            float dt = Time.deltaTime, k = 1 - Mathf.Exp(-dt * 16); if (gn.bom) { s.aim = Vector2.Lerp(s.aim, rule.at + Vector2.ClampMagnitude(gn.son - rule.at, Rule.Reach), k); s.hold = Mathf.Lerp(s.hold, Mathf.Clamp01(gn.a) * Rule.Full, k); int c = Mathf.RoundToInt(gn.b); if (rule.hand[1].Contains(c)) s.card = c; } if (s.hold < .01f) s.hold = 0;
            if (s.card != held[1] && !swap) StartCoroutine(Take(1, s.card)); float p = Mathf.Clamp01(s.hold / Rule.Full); if (p > 0) { him.Go(p < .5f ? Acting.Pose.Mix(Acting.Aim, Acting.Wind1, p * 2) : Acting.Pose.Mix(Acting.Wind1, Acting.Wind2, p * 2 - 1), 4.2f, .72f); him.Face(6); if (pull == 0) Snd("pull", .45f); pull = 1; } else { if (!swap) him.Go(Acting.Aim); him.Face(5); pull = 0; } cam.Near(p);
            ring.Set(s.aim, Mathf.Lerp(.074f, .040f, p), new Color(1, 1, 1, .5f)); if (!swap) him.See(At(s.aim, .02f)); me.See(At(rule.at)); cam.Focus(new Vector3(rule.at.x, .02f, rule.at.y));
            if (bulT && (balT += dt) > 1.5f) bulT = false; if (!bulT && rule.stomps < Rule.Foul - 1) { talk.Mark(At(rule.at) + Vector3.up * .10f, "E", "밟기"); if (Pad.Use) { bulT = true; balT = 0; gn.Il(4); } }
            if (gn.il.Count > 0 && !swap)
            {
                var (j, r) = gn.il.Dequeue(); if (j == 5) { Eye(false); ring.Hide(); yield return Stomp(0); phase = "1겨누기"; him.Go(Acting.Aim); View(1, .5f); bulT = false; continue; }
                if (j == 2)
                {
                    int id = r.ReadByte(); var hit = gn.Jeom(r); float hd = r.ReadSingle(); int hap = r.ReadInt32(); if (hap != rule.Hap || !rule.hand[1].Contains(id)) { gn.eogeut++; Debug.Log($"[이야기] 고무 딱지 어긋남 {hap}/{rule.Hap} {id}"); if (!rule.hand[1].Contains(id)) id = rule.hand[1][0]; } if (held[1] != id) yield return Take(1, id);
                    pull = 0; talk.Hint(); s.aim = hit; yield return Strike(1, id, hit, hd); Eye(false); yield break;
                }
                if (j != 4) { gn.eogeut++; Debug.Log("[이야기] 고무 딱지 어긋남 j" + j); }
            }
            yield return null;
        }
    }
}
