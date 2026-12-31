using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 문방구 앞 병아리 상자. 쪼그려 앉아서 한 마리 골라 두 손에 올리고 쓰다듬음. 오백 원 내면 데려감
public class Byeong : Jari
{
    readonly List<Chick> all = new List<Chick>(); const float X = .285f, Z = .185f, Y = .0125f; Chick held; AudioSource ear;
    void Awake() { ear = gameObject.AddComponent<AudioSource>(); ear.playOnAwake = false; ear.spatialBlend = 1; ear.minDistance = 1.2f; ear.maxDistance = 12; Part("cbox", true); for (int i = 0; i < 11; i++) { var q = new Chick(transform, i < 6 ? 0 : 1 + (i - 6) % 4, ear) { p = new Vector3(Random.Range(-X, X), Y, Random.Range(-Z, Z)), yaw = Random.value * 360 }; q.fence = g => new Vector3(Mathf.Clamp(g.x, -X, X), Y, Mathf.Clamp(g.z, -Z, Z)); q.Volume(.35f); all.Add(q); } }
    protected override Vector3 Feet => new Vector3(0, 0, -.44f); public override Vector3 Mark => W(0, .52f, 0);
    void Update() { float d = Mathf.Min(Time.deltaTime, .05f); foreach (var a in all) { if (a == held) continue; foreach (var b in all) if (a != b && b != held) { var v = a.p - b.p; v.y = 0; float m = v.magnitude; if (m < .052f && m > .0001f) a.p = a.fence(a.p + v / m * (.052f - m) * .5f); } a.Tick(d); } }
    public override IEnumerator Use(Toucher t)
    {
        this.t = t; if (t.Holding) { t.Me("이거부터 다 먹고."); yield break; }
        var me = Pocket.one.me; yield return t.Go(W(Feet), transform.eulerAngles.y); Shot(new Vector3(.62f, .80f, .52f), new Vector3(.02f, .30f, -.22f), 42); Hud(true); me.Go(Acting.Squat); bool have = Purse.chick >= 0; if (!have) Boss("한 마리 오백 원이다. 주무르지 말고.", "오백 원이다. 가져가면 못 바꾼다."); else Boss("저번 건 잘 크지?", "너는 저번에 샀지. 보기만 해라."); cur = new Vector2(0, -.08f); float x = 0; bool gone = false; int rob = 0; void Hint() => t.talk.Hint("마우스", "고르기", "왼쪽 단추", "들어 보기", "E", "일어나기"); Hint(); step = "고르기"; Chick near = null; while (!gone)
        {
            x += dt; var c0 = cur; if (Robot) { if (near != null) Glide(new Vector2(near.p.x, near.p.z), .3f); } else Point(-.27f, .27f, -.18f, .17f, .8f); float nd = 1; near = null; foreach (var q in all) { float m = new Vector2(q.p.x - cur.x, q.p.z - cur.y).magnitude; if (m < nd) { nd = m; near = q; } if (m < .11f && (cur - c0).magnitude / Mathf.Max(.001f, dt) > .9f && q.Speed < .3f) q.Fright(new Vector3(cur.x, 0, cur.y), 1); }
            me.reach = Vector3.Lerp(me.reach, W(cur.x, .115f, cur.y - .02f), 1 - Mathf.Exp(-16 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 4); me.See(W(cur.x, .02f, cur.y)); if (near != null && nd < .09f) t.talk.Mark(W(near.p) + Vector3.up * .11f, "왼쪽 단추", Chick.Named[near.hue] + " 병아리"); if (Pad.Use || Pad.Back || Robot && rob > 0) break; if (!(x > .4f && nd < .09f && (Robot ? x > 1.2f && nd < .03f : Pad.Click))) { yield return null; continue; }
            // 들어 올림
            rob++; held = near; held.Peep(1.1f); held.lifted = true; held.wild = false; step = "손바닥"; t.talk.Hint(); var from = held.root.position; Vector3 Lap() => Me(0, .385f, .365f); yield return Over(.5f, u => { float e = Ease(u); Hold(me, Vector3.Lerp(from, Lap(), e) + Vector3.up * .05f * Mathf.Sin(u * 3.1f), Mathf.LerpAngle(held.yaw, 150, u)); });
            if (have) t.talk.Hint("왼쪽 단추 꾹", "쓰다듬기", "E", "내려놓기"); else t.talk.Hint("왼쪽 단추 꾹", "쓰다듬기", "G", "데려가기 500원", "E", "내려놓기"); float pet = 0, y = 0; bool told = false, buy = false; while (true)
            {
                y += dt; bool on = Robot ? y > .4f : Pad.Hit; held.joy = Mathf.MoveTowards(held.joy, on ? 1 : 0, dt * (on ? .8f : .25f)); Hold(me, Lap() + Vector3.up * .002f * Mathf.Sin(Time.time * 2), 150); if (on) { Batda(me, 0, 1); pet += dt; me.reach = Vector3.Lerp(me.reach, held.Crown + t.transform.forward * .022f * Mathf.Sin(pet * 6) + Vector3.up * (.030f + .006f * Mathf.Cos(pet * 6)), 1 - Mathf.Exp(-18 * dt)); if (Random.value < dt * 1.2f) held.Peep(.92f, .5f); if (pet > 1.6f && !told) { told = true; t.MeHan("심장 되게 빨리 뛴다.", "얘 나 좋아하나 봐."); } }
                if (Pad.Use || Pad.Back) break; if (!have && (Robot ? y > 3 : Pad.Bag)) { if (Purse.Won >= 500) { buy = true; break; } Boss($"{500 - Purse.Won}원 모자란다."); } yield return null;
            }
            t.talk.Hint(); if (buy) { step = "사기"; Boss("밥풀 주지 말고 좁쌀 줘라."); Snd("coin", .8f); Purse.Money(-500); var k = held; var a = k.root.position; yield return Over(.5f, u => { Hold(me, Vector3.Lerp(a, Me(.05f, .03f, .20f), Ease(u)), 180); }); Batda(me, 0, 0); all.Remove(k); held = null; Purse.Chick(k.hue); last = Chick.Named[k.hue] + " 병아리 데려감"; Pet.Call(k.hue, t, k.root.position); Destroy(k.root.gameObject); t.Me("엄마한테는 주웠다 그래야지.", "이름은 뭐로 하지?"); yield return new WaitForSeconds(1.2f); gone = true; }
            else { var k = held; var a = k.root.position; var to = new Vector3(Random.Range(-.1f, .1f), Y, -.05f); yield return Over(.45f, u => Hold(me, Vector3.Lerp(a, W(to), Ease(u)), 0)); k.p = to; k.lifted = false; k.wild = true; k.joy = 0; held = null; last = $"쓰다듬기 {pet:0}초"; me.reachW2 = 0; Batda(me, 0, 0); Hint(); step = "고르기"; x = 0; }
        }
        me.lookW = 0; me.Off(); yield return Down();
    }
    // 손바닥을 위로 펴서 받칠지. 병아리가 얼굴에 파묻히고 주먹 위에 떠 있던 것
    static void Batda(Acting me, float r, float l) { var m = me.GetComponentInChildren<Momjit>(); if (!m) return; m.Cup[0] = r; m.Cup[1] = l; m.Want[0] = r > 0 ? .30f : Momjit.Auto; m.Want[1] = l > 0 ? .30f : Momjit.Auto; }
    // 두 손을 모아 받침
    void Hold(Acting me, Vector3 at, float yaw) { held.p = L(at); held.yaw = Mathf.LerpAngle(held.yaw, yaw, dt * 8); held.Tick(dt); Batda(me, 1, 1); me.reach = Vector3.Lerp(me.reach, at + t.transform.right * .026f - Vector3.up * .024f, 1 - Mathf.Exp(-22 * dt)); me.reach2 = at - t.transform.right * .026f - Vector3.up * .024f; me.reachW = 1; me.reachW2 = Mathf.MoveTowards(me.reachW2, 1, dt * 6); me.See(at); }
}
