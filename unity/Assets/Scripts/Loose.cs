using System.Collections;
using UnityEngine;

// 바닥에 굴러다니는 것. 걷다가 부딪히면 밀리거나 차이고, E로 들고 E로 내려놓고 왼쪽 단추로 던짐
public class Loose : Thing
{
    public static Loose held; public Rigidbody rb; public string snd = "tok", up = "들기"; public float pitch = 1, half = .08f, force = 5.5f, kick = 1; public bool two; public Quaternion hold = Quaternion.identity; Collider[] cols; float quiet, w; bool busy; public System.Action<Loose> hit, thrown;
    public static Loose Make(string word, Transform look, Vector3 at, float mass, bool ball = false, float bounce = .3f)
    {
        var g = new GameObject(word); g.transform.position = at; look.SetParent(g.transform, false); var m = look.GetComponent<MeshFilter>().sharedMesh.bounds; var c = Vector3.Scale(m.center, look.localScale); look.localPosition = -c; var q = g.AddComponent<Loose>(); q.word = word; q.near = .75f; q.rb = g.AddComponent<Rigidbody>(); q.rb.mass = mass; q.rb.linearDamping = .1f; q.rb.angularDamping = .3f; q.rb.collisionDetectionMode = CollisionDetectionMode.Continuous; q.rb.interpolation = RigidbodyInterpolation.Interpolate; var s = Vector3.Scale(m.size, look.localScale); Collider k; if (ball) { var o = g.AddComponent<SphereCollider>(); o.radius = s.x / 2; k = o; } else { var o = g.AddComponent<BoxCollider>(); o.size = s; k = o; }
        k.material = new PhysicsMaterial { bounciness = bounce, dynamicFriction = .5f, staticFriction = .6f, bounceCombine = PhysicsMaterialCombine.Maximum }; q.cols = new[] { k }; q.half = Mathf.Max(s.x, s.z) / 2; g.transform.position = at + Vector3.up * (s.y / 2 + .01f); Chueok.list.Add(q); return q;
    }
    public override Vector3 Mark => transform.position + Vector3.up * .30f; public override float Far(Vector3 who) { if (held || busy) return 99; var d = transform.position - who; if (Mathf.Abs(d.y) > .9f) return 99; d.y = 0; return Mathf.Max(0, d.magnitude - half) + .06f; }
    void Solid(bool on) { rb.isKinematic = !on; foreach (var c in cols) c.enabled = on; }
    public override IEnumerator Use(Toucher t)
    {
        var me = Pocket.one.me; busy = true; rb.linearVelocity = rb.angularVelocity = Vector3.zero; Solid(false); var to = transform.position; var d = to - t.transform.position; d.y = 0; if (d.magnitude > .02f) yield return t.Go(to - d.normalized * (.30f + half * .5f), Quaternion.LookRotation(d).eulerAngles.y); bool low = to.y - t.transform.position.y < .45f; if (low) me.Go(Acting.Pick, 3.2f); var a = me.Palm;
        yield return Over(low ? .36f : .24f, u => { me.reach = Vector3.Lerp(a, to + t.transform.right * (two ? half * .8f : 0), Ease(u)); me.reachW = Mathf.Min(1, u * 2); if (two) { me.reach2 = to - t.transform.right * half * .8f; me.reachW2 = Mathf.Min(1, u * 2); } }); Sfx.Play(t.ear, "rustle", .25f, 1.2f); held = this; w = 0; me.Off(); var p0 = transform.position; var r0 = transform.rotation; yield return Over(.3f, u => { transform.SetPositionAndRotation(Vector3.Lerp(p0, Chest(t), Ease(u)), Quaternion.Slerp(r0, t.transform.rotation * hold, Ease(u))); Hands(t, 1); }); busy = false;
    }
    Vector3 Chest(Toucher t) => t.transform.TransformPoint(new Vector3(two ? 0 : .10f, .70f + (two ? .02f : 0), .23f + half * .6f)) + Vector3.up * Mathf.Sin(Time.time * 9) * .008f * Mathf.Min(1, t.body.speed);
    void Hands(Toucher t, float k) { w = Mathf.MoveTowards(w, k, Time.deltaTime * 6); var r = t.body.grip[0]; r.w = w; r.ext = .04f; r.spread = .9f; r.at = transform.position + t.transform.right * (two ? half * .85f : .01f) - Vector3.up * (two ? 0 : half * .5f); if (two) { var l = t.body.grip[1]; l.w = w; l.ext = .04f; l.spread = .9f; l.at = transform.position - t.transform.right * half * .85f; } }
    // 들고 다니는 동안. Toucher가 매번 불러 줌
    public void Carry(Toucher t)
    {
        transform.SetPositionAndRotation(Vector3.Lerp(transform.position, Chest(t), 1 - Mathf.Exp(-26 * Time.deltaTime)), Quaternion.Slerp(transform.rotation, t.transform.rotation * hold, 1 - Mathf.Exp(-14 * Time.deltaTime))); Hands(t, 1); t.talk.Hint("왼쪽 단추", "던지기", "E", "내려놓기"); if (Pad.Use) t.StartCoroutine(Lay(t)); else if (Pad.Click) t.StartCoroutine(Throw(t));
    }
    void Off(Toucher t) { t.talk.Hint(); t.body.grip[0].w = t.body.grip[1].w = 0; held = null; }
    public void Fall() { var t = Chueok.boy; if (t) Off(t); held = null; Solid(true); }
    IEnumerator Lay(Toucher t)
    {
        busy = t.walk.busy = true; var me = Pocket.one.me; t.body.speed = 0; me.Go(Acting.Pick, 3.2f); var to = t.transform.position + t.transform.forward * (.34f + half * .5f) + Vector3.up * (half * .6f + .03f); if (Physics.Raycast(to + Vector3.up * .7f, Vector3.down, out var h, 1.5f, ~0, QueryTriggerInteraction.Ignore)) to.y = h.point.y + half * .6f + .02f; var p = transform.position; Off(t); yield return Over(.32f, u => { transform.position = Vector3.Lerp(p, to, Ease(u)); me.reach = transform.position; me.reachW = 1; }); Solid(true); rb.linearVelocity = Vector3.zero; me.Off(); yield return new WaitForSeconds(.15f); busy = t.walk.busy = false;
    }
    IEnumerator Throw(Toucher t)
    {
        busy = t.walk.busy = true; var me = Pocket.one.me; t.body.speed = 0; var f = Vector3.ProjectOnPlane(t.cam.transform.forward, Vector3.up).normalized; var p0 = transform.position; me.Go(new Acting.Pose().Hip(.01f, -.03f, -.05f, -6, 22).Back(-6, 10, 0, -6, 12, 0).Hand(.20f, 1.02f, -.10f, two ? .02f : -.14f, two ? 1.0f : .74f, two ? -.02f : .24f).Foot(.03f, 0, -.10f, -.03f, 0, .10f).Tip(8, 0, 24, -4), 4); Off(t);
        yield return Over(.20f, u => { t.transform.rotation = Quaternion.RotateTowards(t.transform.rotation, Quaternion.LookRotation(f), 900 * Time.deltaTime); transform.position = Vector3.Lerp(p0, t.transform.TransformPoint(new Vector3(two ? .03f : .18f, 1.06f, -.06f)), Ease(u)); }); me.Go(new Acting.Pose().Hip(-.01f, -.06f, .08f, 18, -16).Back(12, -8, 0, 10, -10, 0).Hand(.02f, .80f, .42f, -.24f, .60f, -.08f).Foot(.03f, .01f, -.14f, -.04f, 0, .12f).Tip(34, 0, 10, 0), 6); Sfx.Play(t.ear, "hwik", .5f, 1.1f); var p1 = transform.position; yield return Over(.07f, u => transform.position = Vector3.Lerp(p1, t.transform.TransformPoint(new Vector3(.06f, 1.05f, .34f)), u)); Solid(true); rb.linearVelocity = (f * 1 + Vector3.up * (.42f - Mathf.Clamp(t.cam.pitch - 17, -14, 25) * .012f)) * force; rb.angularVelocity = t.transform.right * R_(4, 10); thrown?.Invoke(this); yield return new WaitForSeconds(.25f); me.Off(); yield return new WaitForSeconds(.12f); busy = t.walk.busy = false;
    }
    static float R_(float a, float b) => Random.Range(a, b);
    void OnCollisionEnter(Collision c) { float v = c.relativeVelocity.magnitude; if (v < .5f || Time.time < quiet) return; quiet = Time.time + .06f; Sfx.Play(Ear, snd, Mathf.Clamp01(v * .13f), pitch * R_(.92f, 1.08f)); hit?.Invoke(this); }
    AudioSource ear; AudioSource Ear { get { if (!ear) { ear = gameObject.AddComponent<AudioSource>(); ear.spatialBlend = .7f; ear.minDistance = 1.5f; } return ear; } }
    void OnDestroy() { if (held == this) held = null; }
}

// 걷다가 부딪힌 것 밀기, 차기
public class Bump : MonoBehaviour
{
    public Toucher t; float next; void OnControllerColliderHit(ControllerColliderHit h)
    {
        var r = h.rigidbody; if (!r || r.isKinematic || h.moveDirection.y < -.4f) return; var d = h.moveDirection; d.y = 0; if (d.sqrMagnitude < .01f) return; float v = t.body.speed; var q = r.GetComponent<Loose>(); float k = q ? q.kick : 1; if (v > 2.2f) { if (Time.time < next) return; next = Time.time + .25f; r.linearVelocity = d.normalized * v * 1.7f * k + Vector3.up * 1.5f * k; r.angularVelocity = Random.insideUnitSphere * 9; Sfx.Play(t.ear, "teok", .5f, 1.2f); } else { var u = d.normalized * v * 1.15f; u.y = r.linearVelocity.y; r.linearVelocity = Vector3.Lerp(r.linearVelocity, u, Mathf.Clamp01(1.4f / Mathf.Max(1, r.mass))); }
    }
}
