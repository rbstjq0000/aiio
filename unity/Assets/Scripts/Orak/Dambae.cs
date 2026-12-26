using UnityEngine;

// 피시방 어른. 화면 보며 자판 두드리다가 가끔 담배를 물고, 뿜고, 종이컵에 재를 텀. smoke가 꺼져 있으면 카운터에서 들어오는 애를 쳐다봄
public class Dambae : MonoBehaviour
{
    public Ajeossi man; public Transform screen; public bool smoke; public Material dot; Transform cig, tip, boy; ParticleSystem thin, puff; Renderer ember; float t, wait = 3, glow; int step; MaterialPropertyBlock b;
    Vector3 At(float x, float z, float y) => transform.TransformPoint(new Vector3(x, z, y));      // 오른쪽, 위, 앞
    void Start()
    {
        b = new MaterialPropertyBlock(); if (!smoke) return; cig = new GameObject("담배").transform; cig.SetParent(transform, false); void Stick(float from, float len, float r, Color c, bool e) { var q = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Destroy(q.GetComponent<Collider>()); q.transform.SetParent(cig, false); q.transform.localRotation = Quaternion.Euler(90, 0, 0); q.transform.localPosition = Vector3.forward * (from + len / 2); q.transform.localScale = new Vector3(r, len / 2, r); var m = q.GetComponent<Renderer>(); m.sharedMaterial = Stuff.One.Plain(c, .2f); m.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; if (e) ember = m; }
        Stick(0, .024f, .0092f, new Color32(214, 158, 88, 255), false); Stick(.024f, .040f, .009f, new Color32(240, 238, 230, 255), false); Stick(.064f, .005f, .0092f, new Color32(120, 60, 40, 255), true); tip = new GameObject("끝").transform; tip.SetParent(cig, false); tip.localPosition = Vector3.forward * .07f; thin = Make(tip, 9, 2.6f, .012f, .16f, .16f, .30f); puff = Make(transform, 0, 2.2f, .05f, .55f, .55f, .20f);
    }
    ParticleSystem Make(Transform at, float rate, float life, float size, float grow, float up, float alpha)
    {
        var p = new GameObject("연기").AddComponent<ParticleSystem>(); p.transform.SetParent(at, false); p.Stop(); var m = p.main; m.startLifetime = life; m.startSpeed = rate > 0 ? 0 : .55f; m.startSize = size; m.simulationSpace = ParticleSystemSimulationSpace.World; m.startColor = new Color(1, 1, 1, alpha); m.maxParticles = 80; m.playOnAwake = false; var e = p.emission; e.rateOverTime = rate; var s = p.shape; s.enabled = rate == 0; s.shapeType = ParticleSystemShapeType.Cone; s.angle = 9; s.radius = .008f;
        var z = p.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 1, 1, grow / size)); var f = p.forceOverLifetime; f.enabled = true; f.y = up * .35f; f.x = f.z = 0; var v = p.velocityOverLifetime; if (rate > 0) { v.enabled = true; v.y = up; v.x = v.z = 0; } var l = p.limitVelocityOverLifetime; l.enabled = rate == 0; l.limit = .12f; l.dampen = .08f; var n = p.noise; n.enabled = true; n.strength = rate > 0 ? .07f : .10f; n.frequency = .9f; n.scrollSpeed = .4f;
        var c = p.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(.8f, 0), new GradientAlphaKey(.5f, .4f), new GradientAlphaKey(0, 1) }); c.color = g; var r = p.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = dot; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.maxParticleSize = 2; p.Play(); return p;
    }
    void Update()
    {
        float dt = Time.deltaTime; if (!boy) { var q = FindAnyObjectByType<Toucher>(); if (q) boy = q.transform; } t += dt; man.lookW = 1; bool near = boy && (boy.position - transform.position).sqrMagnitude < (smoke ? 1.3f : 9); if (!screen || near && !smoke) { if (near) man.look = boy.position + Vector3.up * 1.05f; else man.look = At(-.35f + Mathf.Sin(t * .3f) * .3f, .95f, .9f); } else man.look = screen.position;
        float tap = Mathf.PerlinNoise(t * 1.3f, 2) > .45f ? Mathf.Sin(t * 19) * .006f : 0; man.leftW = 1; man.rightW = 1; if (!smoke) { man.left = At(-.16f, .86f + tap, .40f); man.right = At(.18f, .86f, .42f); return; }
        man.left = At(-.05f + Mathf.Sin(t * .7f) * .03f, .64f + Mathf.Abs(tap), .29f); var mouth = man.Head.position + transform.forward * .215f + Vector3.up * .055f; var rest = At(.27f, .70f, .27f); var cup = At(.33f, .74f, .42f); wait -= dt;
        switch (step)
        {
            case 0: man.right = rest; if (wait < 0) { step = 1; wait = 1.0f; } break; case 1: man.right = mouth + transform.right * .035f - Vector3.up * .035f; if (wait < 0) { step = 2; wait = 1.3f; } break; case 2: glow = Mathf.MoveTowards(glow, 1, dt * 2); if (wait < 0) { step = 3; wait = .9f; } break;
            case 3: man.right = rest; if (wait < 0) { step = 4; wait = 1.6f; puff.transform.SetPositionAndRotation(mouth, Quaternion.LookRotation(transform.forward + Vector3.down * .12f + transform.right * .25f)); } break; case 4: puff.transform.position = mouth; if (Random.value < dt * 26) puff.Emit(1); if (wait < 0) { step = 5; wait = 1.2f; } break; default: man.right = cup + Vector3.up * (Mathf.Repeat(t, .3f) < .12f ? -.012f : 0); if (wait < 0) { step = 0; wait = Random.Range(4f, 9f); } break;
        }
        if (step != 2) glow = Mathf.MoveTowards(glow, .25f, dt); b.SetColor("_BaseColor", Color.Lerp(new Color(.45f, .12f, .05f), new Color(5, 1.5f, .3f), glow)); ember.SetPropertyBlock(b);
    }
    void LateUpdate() { if (!cig) return; Transform hand = null; if (!hand_) foreach (var q in GetComponentsInChildren<Transform>()) if (q.name == "ArmLR") hand_ = q; hand = hand_; var p = hand.TransformPoint(man.gripR); bool up = step == 1 || step == 2; var d = up ? transform.forward + Vector3.down * .15f + transform.right * .15f : (transform.forward * .8f - transform.right * .5f + Vector3.up * .45f); cig.SetPositionAndRotation(p + Vector3.up * .035f - transform.right * .02f, Quaternion.Slerp(cig.rotation, Quaternion.LookRotation(d), 1 - Mathf.Exp(-9 * Time.deltaTime))); }
    Transform hand_;
}
