using System.Collections;
using UnityEngine;

// 백 원 뽑기. 동전 넣고 손잡이를 돌리면 알이 떨어짐. 비틀어 까면 안에 든 게 나옴
public class Ppop : Jari
{
    Transform knob, a, b; float turn_; static readonly Vector3 Slot = new Vector3(.055f, 1.030f, -.016f), Hole = new Vector3(.125f, .870f, -.030f), Pivot = new Vector3(0, .985f, -.030f);
    void Awake() { knob = Part("knob"); knob.localPosition = Pivot; Knob(0); } void Knob(float d) => knob.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.back) * Quaternion.Euler(0, d, 0);
    protected override Vector3 Feet => new Vector3(.02f, 0, -.42f); public override Vector3 Mark => W(.15f, 1.62f, -.05f);
    void Ball(Vector3 p, Quaternion r, float gap = 0, float tw = 0) { a.SetPositionAndRotation(p + r * Vector3.up * gap, r); b.SetPositionAndRotation(p - r * Vector3.up * gap, r * Quaternion.Euler(180, tw, 0)); }
    public override IEnumerator Use(Toucher t)
    {
        this.t = t; if (t.Holding) { t.Me("손에 든 것부터 먹고."); yield break; } if (Purse.Won < 100) { t.Me("돈이 없네."); yield return new WaitForSeconds(1.2f); yield break; }
        yield return t.Go(W(Feet), transform.eulerAngles.y); Shot(new Vector3(-.98f, 1.16f, -.42f), new Vector3(.10f, .92f, -.24f), 42); Hud(true); while (true)
        {
            t.Look(W(Pivot)); step = "동전"; t.talk.Hint(); yield return Coin(100, W(Slot), 0, 0); Snd("click", .5f, 1.2f); step = "돌리기"; t.talk.Hint("왼쪽 단추", "누른 채 돌리기"); turn_ = 0; float tick = 0, v = 0; while (turn_ < 360)
            {
                bool on = Robot || Pad.Hit; v = Mathf.MoveTowards(v, on ? 330 : 0, dt * 1500); turn_ += v * dt; tick += v * dt; if (tick > 30) { tick = 0; Snd("clack", .55f, .62f + .1f * (turn_ / 360)); knob.localPosition = Pivot + Random.insideUnitSphere * .0012f; } Knob(turn_); float w = Mathf.Repeat(turn_, 120) / 120 * 1.6f - .8f; Hand(0, W(Pivot + new Vector3(Mathf.Sin(w) * .026f, Mathf.Cos(w) * .026f, -.038f)), 30); t.body.grip[0].roll = w * 40; t.body.lean = 8 + 3 * Mathf.Sin(turn_ * .05f); Free(1); yield return null;
            }
            t.body.grip[0].roll = 0; Snd("tok", .9f, .6f); Snd("crank", .4f, 1.1f); step = "나옴"; t.talk.Hint(); a = Part("half0"); b = Part("half1"); b.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(new[] { new Color32(255, 84, 110, 255), new Color32(255, 196, 40, 255), new Color32(60, 160, 240, 255), new Color32(70, 200, 110, 255), new Color32(170, 100, 230, 255) }[Random.Range(0, 5)], .85f); a.localScale = b.localScale = Vector3.one * 1.35f; var p = Hole + new Vector3(0, .030f, .02f); float vy = 0; t.Look(W(Hole)); yield return Over(.5f, u => { vy -= 5 * dt; p.y += vy * dt; if (p.y < Hole.y - .012f) { p.y = Hole.y - .012f; if (vy < -.15f) Snd("tagak", .7f, .7f); vy *= -.35f; } p.z = Mathf.Lerp(p.z, Hole.z - .02f, dt * 8); Ball(W(p), transform.rotation * Quaternion.Euler(u * 250, 30, u * 100)); Hand(0, W(Hole + new Vector3(.01f, -.01f, -.07f)), 12); });
            var from = W(p); var r0 = a.rotation; var r1 = t.transform.rotation * Quaternion.Euler(0, 0, 90); Vector3 C() => Me(0, .84f, .26f); yield return Over(.4f, u => { float e = Ease(u); Ball(Vector3.Lerp(from, C(), e), Quaternion.Slerp(r0, r1, e)); Hand(0, a.position + t.transform.right * .02f, 40); if (u > .5f) Hand(1, C() - t.transform.right * .03f); t.body.lean = 6; }); t.Look(C());
            step = "까기"; float told = 0; yield return Over(.6f, u => { told += dt; if (told > .13f) { told = 0; Snd("creak", .28f, 1.6f + u); } Ball(C() + Random.insideUnitSphere * .0010f, r1, .0014f * u, u * 100); Hand(0, C() + t.transform.right * .030f + Vector3.up * .012f * Mathf.Sin(u * 14), 40); Hand(1, C() - t.transform.right * .030f - Vector3.up * .012f * Mathf.Sin(u * 14), 40); }); Snd("pop", .9f, .9f); float z = Random.value; int k = z < .42f ? 8 : z < .72f ? 10 : z < .87f ? 9 : 6; var gift = Part(Pocket.Name_(k)); gift.localScale = Vector3.one * (k == 6 ? 1 : 1.7f); yield return Over(.2f, u => { a.position = C() + t.transform.right * .07f * u; b.position = C() - t.transform.right * .07f * u; Hand(0, a.position); Hand(1, b.position); gift.SetPositionAndRotation(C(), t.transform.rotation * Quaternion.Euler(-60, 0, 0)); }); Destroy(b.gameObject); Destroy(a.gameObject);
            step = "뽑았다"; Purse.Give(k, 1); last = Purse.Names[k] + " 나옴"; Snd(k == 9 || k == 6 ? "yay" : "ting", .6f); t.Me(k switch { 8 => "탱탱볼이다!", 9 => "반지네.", 10 => "개구리다!", _ => "오 뿡뿡탄!" }); bool more = Purse.Won >= 100, again = false; if (more) t.talk.Hint("왼쪽 단추", "한 번 더", "G", "갖고 놀기", "E", "그만하기"); else t.talk.Hint("G", "갖고 놀기", "E", "그만하기"); float x = 0; while (true) { x += dt; var g = Me(.03f, .95f + .02f * Mathf.Sin(Mathf.Min(x * 8, 3.14f)), .27f); gift.SetPositionAndRotation(g, t.transform.rotation * Quaternion.Euler(-50, x * 70, 0)); Hand(0, g + new Vector3(0, -.035f, 0)); Free(1); if (Pad.Use || Pad.Back || Robot && x > 1.8f) break; if (Pad.Bag) { Pocket.next = k; break; } if (more && x > .4f && Pad.Click) { again = true; break; } yield return null; }
            yield return Over(.22f, u => { gift.position = Vector3.Lerp(gift.position, Me(.17f, .60f, .06f), u); gift.localScale *= 1 - u * .3f; Hand(0, gift.position, 40); }); Destroy(gift.gameObject); if (!again) break;
        }
        Knob(0); yield return Down();
    }
}
