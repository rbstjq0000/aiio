using System.Collections;
using UnityEngine;

// 평상. 가까운 모서리에 걸터앉아 다리를 흔듦
public class Bench : Thing, Meok.Hand_
{
    public static bool on;      // 앉아 있는 동안. 주머니에서 과자를 꺼내 먹을 수 있음
    public Vector2 half = new Vector2(1.3f, .9f); public float top = .445f; Toucher boy; const float Out = .27f, In = .055f;

    // 제일 가까운 모서리에서 앉을 자리(at)랑 밖을 보는 쪽(n)
    bool Spot(Vector3 who, out Vector3 at, out Vector3 n, out float far)
    {
        var p = transform.InverseTransformPoint(who); at = n = Vector3.zero; far = 1e9f; bool ok = false;
        for (int i = 0; i < 4; i++)
        {
            var d = i == 0 ? Vector3.forward : i == 1 ? Vector3.back : i == 2 ? Vector3.right : Vector3.left; bool z = i < 2; float along = z ? p.x : p.z, len = (z ? half.x : half.y) - .28f; along = Mathf.Clamp(along, -len, len);
            if (i == 0 && Mathf.Abs(along - .72f) < .24f) along = along < .72f ? .48f : .96f;      // 부채 놓인 데는 비켜 앉음
            var e = z ? new Vector3(along, 0, d.z * half.y) : new Vector3(d.x * half.x, 0, along); var f = transform.TransformPoint(e + d * Out); float q = Vector2.Distance(new Vector2(f.x, f.z), new Vector2(who.x, who.z));
            if (q >= far || Physics.CheckCapsule(f + Vector3.up * .35f, f + Vector3.up * 1.0f, .16f, ~(1 << 2 | 1 << gameObject.layer))) continue;
            far = q; at = transform.TransformPoint(e - d * In); n = transform.TransformDirection(d); ok = true;
        }
        return ok;
    }

    public override Vector3 Mark { get { if (!boy) boy = FindAnyObjectByType<Toucher>(); return boy && Spot(boy.transform.position, out var at, out _, out _) ? at + Side() + Vector3.up * (top + .16f) : transform.position + Vector3.up; } }
    static Vector3 Side() { var c = Camera.main; return c ? c.transform.right * .52f : Vector3.zero; }   // 주인공 몸을 안 가리게 옆으로
    public override float Far(Vector3 who) => Spot(who, out _, out _, out var f) ? f : 1e9f;

    void Hands(Toucher t, float w, Vector3 at, Vector3 n, float lift)
    {
        var side = Vector3.Cross(Vector3.up, n);
        for (int i = Meok.one && Meok.one.Busy ? 2 : t.Holding ? 1 : 0; i < 2; i++) { var g = t.body.grip[i]; g.w = w; g.ext = .035f; g.spread = 1.4f; g.at = at + side * (i == 0 ? .185f : -.185f) + n * .015f + Vector3.up * (top + .035f + lift); }
    }

    public override IEnumerator Use(Toucher t)
    {
        if (!Spot(t.transform.position, out var at, out var n, out _)) yield break;
        float ground = t.transform.position.y; at.y = ground; var front = at + n * (Out + In); var b = t.body; float yaw = Mathf.Atan2(n.x, n.z) * Mathf.Rad2Deg; b.seat = top + .078f - (ground - transform.position.y); var lift = Vector3.up * (transform.position.y - ground);
        yield return t.Go(front, yaw); t.cam.near = 1;
        // 뒤로 손 짚고 폴짝
        yield return Over(.20f, u => { b.lean = 16 * Ease(u); Hands(t, Ease(u) * .8f, at + lift, n, 0); });
        bool sat = false;
        yield return Over(.42f, u => { t.transform.position = Vector3.Lerp(front, at, Ease(u)); b.sit = Ease(Mathf.Clamp01(u * 1.25f)); b.hop = Mathf.Sin(u * Mathf.PI) * .10f; b.lean = 16 * (1 - Ease(u)); Hands(t, .8f + .2f * u, at + lift, n, 0); if (u > .85f && !sat) { sat = true; Sfx.Play(t.ear, "creak", .55f, Random.Range(.9f, 1.1f)); } });
        b.hop = b.lean = 0; if (Purse.All > 0) t.talk.Hint("E", "일어나기", "G", "꺼내 먹기"); else t.talk.Hint("E", "일어나기"); float time = 0, say = Random.Range(2.5f, 5);
        if (Random.value < .6f) t.Lady(false, "거기 가시 있다. 살살 앉아라.", "신발 신고 올라가지 마라, 얘.", "앉았다 가라.", "학원 안 가니, 얘.");
        on = true; while (true)
        {
            yield return null; float dt = Time.deltaTime; time += dt; b.kick = Mathf.MoveTowards(b.kick, .55f + .45f * Mathf.PerlinNoise(time * .22f, 3), dt * .9f); Hands(t, 1, at + lift, n, 0);
            if ((say -= dt) < 0) { say = Random.Range(11, 20); if (!t.Holding && !(Meok.one && Meok.one.Busy)) t.Me("개미가 과자 부스러기 들고 간다.", "덕배는 왜 안 나오지.", "숙제 안 했는데.", "위에서 피아노 소리 난다. 지혜인가.", "벌써 밥하는 집 있네."); }
            if (Pocket.Open) { time = .2f; continue; } if (Pad.Use || Pad.Back || time > .5f && Pad.Move.sqrMagnitude > .3f) break;
        }
        on = false; t.talk.Hint(); t.cam.near = 0; float k0 = b.kick;
        yield return Over(.36f, u => { b.kick = k0 * (1 - u); t.transform.position = Vector3.Lerp(at, front, Ease(u)); b.sit = 1 - Ease(Mathf.Clamp01(u * 1.3f)); b.hop = Mathf.Sin(u * Mathf.PI) * .05f; b.lean = 14 * Mathf.Sin(u * Mathf.PI); Hands(t, 1 - Ease(u), at + lift, n, 0); });
        Sfx.Play(t.ear, "step", .5f); Sfx.Play(t.ear, "creak", .25f, 1.25f);
    }

    public override bool Still(Toucher t, int k)
    {
        if (k > 0) return false;
        Spot(transform.TransformPoint(new Vector3(-.3f, 0, 1.5f)), out var at, out var n, out _); t.transform.SetPositionAndRotation(at, Quaternion.LookRotation(n)); var b = t.body; b.seat = top + .078f; b.sit = 1; b.kick = .8f; Hands(t, 1, at, n, 0); return true;
    }
}
