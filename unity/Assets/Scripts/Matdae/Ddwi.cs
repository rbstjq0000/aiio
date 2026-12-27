using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 술래잡기처럼 뛰는 놀이가 같이 쓰는 것. 길 고르기, 숨, 등 뒤 카메라, 넘기, 끝나고 줄 서기, 시험 손
public abstract class Ddwi : Tte
{
    protected class Legs { public float wind = 1, glance, stuck; public Vector2 dir, goal; }
    protected readonly Legs[] leg = new Legs[12]; protected static float R(float a, float b) => Random.Range(a, b);
    protected static bool MouseHit => Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame || Pad.Gm != null && Pad.Gm.rightTrigger.wasPressedThisFrame;
    protected static bool MouseOn => Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.rightTrigger.isPressed;
    protected static bool Down(Key k) => Pad.Kb != null && Pad.Kb[k].wasPressedThisFrame; protected static bool On(Key k) => Pad.Kb != null && Pad.Kb[k].isPressed;
    protected static new Vector2 Dir(float a) => new Vector2(Mathf.Cos(a), Mathf.Sin(a)); protected static Vector2 Turn90(Vector2 d) => new Vector2(-d.y, d.x);
    protected static float Gap(Kid a, Kid b) => (a.m.p - b.m.p).magnitude;
    protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => 2; protected override float Big => .88f;
    protected override Vector3 Stand_(int w) => new Vector3(0, 0, w == 0 ? .4f : -.4f); protected override float Turn(int w) => 90; public override Vector3 Mark => Here ? base.Mark : W(new Vector3(0, .9f, 0));
    public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x, p.z - .4f).magnitude - .9f); }
    protected override Vector3 Behind => new Vector3(2.35f, 1.10f, -.24f);

    // 열여섯 쪽을 다 재 보고 제일 나은 쪽으로. 벽이랑 무서운 애를 피함
    protected Vector2 Steer(Kid k, Vector2 want, float fear, IEnumerable<Kid> foes)
    {
        var r = leg[k.id]; var p = k.m.p; Vector2 best = Vector2.zero; float bs = -99; for (int i = 0; i < 16; i++)
        {
            var d = Dir(i / 16f * 6.2832f); float s = Vector2.Dot(d, want) + Vector2.Dot(d, r.dir) * .30f; for (int w = 0; w < walls.Count; w++) { var q = walls[w]; bool In(Vector2 x, float g) => Mathf.Abs(x.x - q.x) < q.z + g && Mathf.Abs(x.y - q.y) < q.w + g; if (In(p + d * .45f, .24f)) s -= 3; else if (In(p + d * 1.1f, .28f)) s -= 1.3f; else if (fear > 0 && In(p + d * 2.2f, .3f)) s -= .5f; }
            s -= Fence(p + d * 1.2f); if (fear > 0 && foes != null) foreach (var c in foes) { var to = p + d * 1.2f - (c.m.p + c.m.v * .3f); s -= fear / Mathf.Max(.25f, to.sqrMagnitude); } if (s > bs) { bs = s; best = d; }
        }
        r.dir = best; return best;
    }
    protected virtual float Fence(Vector2 p) => 0;      // 나가면 안 되는 데. 클수록 싫어함
    protected void Breath(Kid k, bool dash, float dt) { var r = leg[k.id]; r.wind = Mathf.Clamp01(r.wind + dt * (dash ? -.21f : k.m.Speed > 1 ? .085f : .30f)); }
    // 막혀서 못 가고 있으면 넘거나 빠져나감
    protected void Hurdle(Kid k, float dt) { var r = leg[k.id]; if (k.Busy || k.want.magnitude < 1.8f) { r.stuck = 0; return; } r.stuck = k.m.Speed < 1.1f ? r.stuck + dt : 0; if (r.stuck > .22f || Random.value < dt * 1.5f) { if (Leap_(k, k.want.normalized)) r.stuck = 0; } }
    // 가만있지 않는 고개. at이 있으면 그쪽을 힐끔힐끔
    protected void Peer(Kid k, Kid at, float dt, bool always = false) { var r = leg[k.id]; r.glance -= dt; if (r.glance < -.55f) r.glance = R(.5f, 1.3f); if (!always && r.glance > 0) at = null; k.f.lookWide = 180; k.f.lookRange = 14; k.f.look = at?.a.Head; }

    // 매 장 불러도 되는 카메라. cam.To를 매 장 부르면 늘 출발점이라 안 움직임. sec은 따라붙는 데 걸리는 시간
    Vector3 gp, gl, gpv, glv; float gf, gfv; int gAt = -9; protected void Glide(Vector3 p, Vector3 look, float fov, float sec = .3f, bool cut = false)
    {
        if (cut || Time.frameCount - gAt > 3) { if (cut) { gp = p; gl = look; gf = fov; } else { gp = L(cam.transform.position); gl = gp + (stage.InverseTransformDirection(cam.transform.forward)) * (look - p).magnitude; gf = cam.GetComponentInChildren<Camera>().fieldOfView; } gpv = glv = Vector3.zero; gfv = 0; }
        gAt = Time.frameCount; float dt = Mathf.Max(1e-4f, Time.deltaTime), h = sec * .5f; gp = Vector3.SmoothDamp(gp, p, ref gpv, h, 60, dt); gl = Vector3.SmoothDamp(gl, look, ref glv, h * .8f, 60, dt); gf = Mathf.SmoothDamp(gf, fov, ref gfv, h, 400, dt); cam.To(gp, gl, gf, 0, 0);
    }
    protected bool hold_; protected float still_; protected override void After_(float dt) => View(dt);
    // 뛰면 카메라가 슬슬 등 뒤로 돌아옴. 마우스로 둘러보는 동안은 그대로
    protected void View(float dt, float swing = 1) { still_ = stroke.sqrMagnitude > 1e-6f ? 0 : still_ + dt; if (!hold_ && still_ > .5f && My.m.Speed > 1.6f && !Behind_) { float to = Mathf.Atan2(-My.m.v.y, My.m.v.x); lookY += Mathf.Clamp(Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad, -1, 1) * Mathf.Min(1, dt * 1.7f * swing); lookP = Mathf.MoveTowards(lookP, 0, dt * .4f); } MyEye(); Hands(dt, false); }
    protected void Settle(Kid k) { k.f.crouch = k.f.hop = k.f.lean = 0; k.f.fold[0] = k.f.fold[1] = 0; k.pass.t = -1; k.f.look = null; k.f.lookWide = 100; k.a.reachW = k.a.reachW2 = 0; k.f.still = false; }
    protected void Fresh_() { foreach (var k in kid) { if (k.m.down) Up(k); k.a.Off(); k.a.Face(0); k.set = false; Settle(k); leg[k.id] = new Legs(); } }
    // 손으로 툭
    protected IEnumerator Pat(Kid k, System.Func<Vector3> at, float sec = .34f) { for (float x = 0; x < sec; x += Time.deltaTime) { float u = x / sec; k.a.reach = at(); k.a.reachW = Mathf.Sin(Mathf.Min(1, u * 1.15f) * Mathf.PI); yield return null; } k.a.reachW = 0; }
    protected Vector3 Chest(Kid k) => k.a.transform.position + Vector3.up * .78f;

    // 끝나고 다 같이 줄 서서 좋아하거나 시무룩
    protected virtual IEnumerator Finale(bool win, string big, System.Func<Kid, bool> glad, string[] says)
    {
        phase = "끝남"; cam.roll = 0; Eye(false); son.Hide(); left.Hide(); var c = Yard; int n0 = 0, n1 = 0; float Lane(bool f) { int q = f ? n0++ : n1++; return (q % 2 == 0 ? -1 : 1) * ((q + 1) / 2) * .46f + (f ? 0 : .23f); } int glads = 0; foreach (var k in kid) if (glad(k)) glads++; bool lone = kid.Count > 4 && glads == kid.Count - 1; for (int i = 0; i < kid.Count; i++) { Settle(kid[i]); kid[i].f.speed = 0; if (kid[i].m.down) Up(kid[i]); kid[i].m.Stand(c + new Vector2(glad(kid[i]) ? .15f : lone ? .55f : -.45f, lone && !glad(kid[i]) ? -(glads - 1) / 2 * .46f - .60f : Lane(glad(kid[i]))), 0); Pose(kid[i], .1f); }
        cam.To(new Vector3(c.x + 3.3f, 1.2f, .3f + c.y), new Vector3(c.x, .74f, c.y), 42, 0, .4f); hud.Big(big, 1.35f, win ? Gold : Pale); Snd(win ? "win" : "lose", .8f); foreach (var k in kid) { bool up = glad(k); k.a.Go(up ? Acting.Cheer : Acting.Sulk, 3, .5f); k.a.Face(up ? 2 : 4); if (up) StartCoroutine(Hop(k.a, 3)); } yield return new WaitForSeconds(1.4f); Say(1, says); yield return new WaitForSeconds(1.7f);
    }
    protected virtual Vector2 Yard => Vector2.zero;
    // 시험 손이 그쪽을 보게 하는 마우스
    protected Vector2 LookTo(Vector2 d, float pitch = 0) { float a = Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, Mathf.Atan2(-d.y, d.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad; return new Vector2(Mathf.Clamp(a / (2.6f * .0004f) * .2f, -90, 90), Mathf.Clamp((pitch - lookP) / (2.2f * .0004f) * .2f, -60, 60)); }
}
