using System.Collections.Generic;
using UnityEngine;

// 걷는 나한테 길을 내줌. 애들 몸은 벽이 아님: 앞을 막고 섰으면 옆으로 비키고, 구석까지는 안 따라오고, 비킬 데가 없으면 스치고 지나감
public static class Bikyeo
{
    public static bool kkeum;      // 시험: 옛날처럼 막히게
    static int f = -1; static float gT, mak; static Vector3 was;
    public static Vector3 Ga { get; private set; }      // 내가 누르고 있는 쪽. 안 누르면 0
    public static bool Guseok { get; private set; }     // 내가 구석이나 좁은 데 있음
    static CharacterController cc; static readonly List<Collider> pass = new List<Collider>();
    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    // 둘레가 얼마나 막혔나. 열두 쪽 가운데
    public static int Makhin(Vector3 p, float r = .9f) { int n = 0; for (int i = 0; i < 12; i++) { var q = p + Quaternion.Euler(0, i * 30, 0) * Vector3.forward * r; if (!Gil.Open(q) || !Gil.Line(p, q)) n++; } return n; }

    public static void Jae()
    {
        if (f == Time.frameCount) return; f = Time.frameCount; var iy = Iyagi.one; var me = Iyagi.me; if (!iy || !me || !iy.Mine || Iyagi.game) { Ga = Vector3.zero; mak = 0; return; }
        float dt = Time.deltaTime; if (!cc || cc.gameObject != me.gameObject) cc = me.GetComponent<CharacterController>(); var m = Pad.Move; var c = iy.boy.walk.cam; var fw = c ? Flat(c.forward).normalized : Vector3.forward; Ga = m.sqrMagnitude > .04f && (!iy.boy.walk.busy || iy.Jik) ? (fw * m.y + Vector3.Cross(Vector3.up, fw) * m.x).normalized : Vector3.zero;
        var p = me.transform.position; if ((gT -= dt) < 0) { gT = .2f; Guseok = Makhin(p) >= 6; }
        float v = Flat(p - was).magnitude / Mathf.Max(dt, .001f); was = p; mak = Ga != Vector3.zero && v < .35f ? mak + dt : Mathf.Max(0, mak - dt * 2);
        for (int i = pass.Count - 1; i >= 0; i--) { var q = pass[i]; if (!q || Flat(q.bounds.center - p).magnitude > .62f) { Kki(q, false); pass.RemoveAt(i); } }
        if (mak > .6f && !kkeum && Dulleo(p)) { mak = 0; foreach (var b in Iyagi.All) if (b && b != me && b.isActiveAndEnabled && Flat(b.transform.position - p).magnitude < .72f) foreach (var q in b.GetComponentsInChildren<Collider>()) if (q is CapsuleCollider && !pass.Contains(q)) { Kki(q, true); pass.Add(q); } }
    }
    // 어른이나 앉은 사람한테 다 막혀서 나갈 데가 없나
    static bool Dulleo(Vector3 p)
    {
        bool man = false; for (int i = 0; i < 16; i++) { var d = Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward; if (!Gil.Line(p, p + d * .9f)) continue; bool sa = false; foreach (var b in Iyagi.All) if (b && b != Iyagi.me && b.isActiveAndEnabled) { var r = Flat(b.transform.position - p); float a = Mathf.Clamp(Vector3.Dot(r, d), 0, .9f); if ((r - d * a).magnitude < .47f) { sa = true; break; } } if (!sa) return false; man = true; } return man;
    }
    public static void Kki(Collider q, bool on) { if (q && cc && q != cc && q.enabled && cc.enabled && q.gameObject.activeInHierarchy) Physics.IgnoreCollision(cc, q, on); }
    public static void Reset() { pass.Clear(); mak = 0; gT = 0; Guseok = false; }

    // p가 내가 가는 길에서 얼마나 비켜난 자리인가. ahead는 앞으로 얼마나
    public static float Yeop(Vector3 p, out float ahead) { var r = Flat(p - Iyagi.me.transform.position); ahead = Vector3.Dot(r, Ga); return (r - Ga * ahead).magnitude; }
}

public partial class Baeu
{
    Vector3 biP, biGa; float biT, biV, biBu; CapsuleCollider biC; bool biCin, biIgn;
    const float Bi = .47f;
    // 비키는 중이면 참
    bool Bikida(float dt)
    {
        Bikyeo.Jae(); if (mine || Bikyeo.kkeum) return false; var iy = Iyagi.one; var me = Iyagi.me; if (!biCin) { biCin = true; biC = GetComponent<CapsuleCollider>(); }
        bool can = iy && me && iy.Mine && !Iyagi.game && !big && body == "" && keep == null && folk.sit < .1f && !Flat; if (can != biIgn || can && Time.frameCount % 20 == 0) { biIgn = can; Bikyeo.Kki(biC, can); } if (!can) { biT = 0; return false; }
        var p = transform.position; var r = p - me.transform.position; if (Mathf.Abs(r.y) > .9f) { biT = 0; return false; } r.y = 0; float n = r.magnitude; if (n > 3.2f && biT <= 0) return false; var ga = Bikyeo.Ga; float yeop = 9, ahead = 0; if (ga != Vector3.zero) yeop = Bikyeo.Yeop(p, out ahead);
        // 말 걸러 오는 건 안 피함. 따라다니던 애는 조금 일찍, 아닌 애는 몸이 닿으면
        bool mag = yeop < .56f && ahead > -.05f && ahead < (Bikyeo.Guseok ? 1.5f : follow ? .82f : .60f); biBu = mag ? biBu + dt : 0; bool busy = Going && !follow && !(lead && waits);
        if (mag && biBu > (follow || Bikyeo.Guseok ? .03f : .12f) && !(busy && n > .6f) && (biT <= 0 || Vector3.Dot(biGa, ga) < .8f)) { if (Jari(p, ga, out biP)) { biT = 1.6f; biGa = ga; if (act && act.want > .5f) { act.Off(); doing = ""; } } }
        // 겹치면 밀려남. 뒤가 벽이면 옆으로
        if (n < Bi) { var d = n > .02f ? r / n : ga != Vector3.zero ? Vector3.Cross(Vector3.up, ga) : transform.right; float k = (Bi - n) * (1 - Mathf.Exp(-16 * dt)); if (ga != Vector3.zero && Vector3.Dot(d, ga) > .3f) { var s = Vector3.Cross(Vector3.up, ga); if (Vector3.Dot(s, biT > 0 ? biP - p : d) < 0) s = -s; d = (d + s * .9f).normalized; } foreach (float a in new[] { 0f, 50, -50, 95, -95 }) { var q = p + Quaternion.Euler(0, a, 0) * d * k; if (!Gil.Free(q, .17f)) continue; p = q; p.y = Mathf.MoveTowards(p.y, Height(p), dt * 2); transform.position = p; break; } }
        if (biT <= 0) return false; biT -= dt; var to = biP - p; to.y = 0; float left = to.magnitude; biV = Mathf.MoveTowards(biV, left < .04f ? 0 : Mathf.Min(left * 6 + .4f, n < .75f ? 3.1f : 2.3f), dt * 14);
        if (left >= .04f) { var d = to / left; var q = p + d * Mathf.Min(biV * dt, left); q.y = Mathf.MoveTowards(p.y, Height(q), dt * 2.2f); transform.position = q; bool dwi = Vector3.Angle(transform.forward, d) > 105; transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dwi ? -d : d), 400 * dt); folk.backward = dwi; }
        else { folk.backward = false; if (biT > .55f) biT = .55f; Face_(me.transform.position - p, dt); }
        v = biV; folk.speed = biV; if (biT <= 0) { biV = 0; think = .3f; if (Going && !follow) { var g = Goal; way.Clear(); way.AddRange(Gil.Find(transform.position, g)); at = 0; } else if (follow) Halt_(); } return true;
    }
    // 비켜설 자리. 가까운 옆이 먼저, 옆이 다 막혔으면 앞쪽 트인 데로 물러남
    bool Jari(Vector3 p, Vector3 ga, out Vector3 to)
    {
        to = p; var m = Iyagi.me.transform.position; float best = 1e9f, far = -9; Vector3 back = p; var side = Vector3.Cross(Vector3.up, ga); float s0 = Vector3.Dot(p - m, side);
        foreach (float r in new[] { .4f, .65f, .95f, 1.3f, 1.8f, 2.4f }) for (int i = 0; i < 16; i++)
        {
            var q = p + Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward * r; if (!Gil.Open(q) || !Gil.Line(p, q)) continue; bool full = false; foreach (var b in Iyagi.All) if (b && b != this && !b.mine && b.isActiveAndEnabled) { var w = (b.biT > 0 ? b.biP : b.transform.position) - q; w.y = 0; if (w.sqrMagnitude < .23f) { full = true; break; } } if (full) continue;
            float y = Bikyeo.Yeop(q, out float a); if (a > far) { far = a; back = q; } var c = q - p; float u = Mathf.Clamp01(Vector3.Dot(m - p, c) / c.sqrMagnitude); var g = p + c * u - m; g.y = 0; if (g.magnitude < Mathf.Min(.44f, (p - m).magnitude - .02f)) continue;      // 나를 뚫고 건너가지는 않음
            if (a > -.35f && a < 2.4f && y < .66f) continue; float w_ = r + (Vector3.Dot(q - m, side) * s0 < 0 ? .5f : 0) + Bikyeo.Makhin(q, .5f) * .02f; if (w_ < best) { best = w_; to = q; }
        }
        if (best < 1e8f) return true; if (far > Vector3.Dot(p - m, ga) + .25f) { to = back; return true; } return false;
    }
    // 놀이터에서 저 혼자 노는 애. 몸만 안 걸리게 함
    void BikiTago(float dt)
    {
        Bikyeo.Jae(); var me = Iyagi.me; if (mine || !me || me == this || Bikyeo.kkeum || !cc) { if (!cc) cc = GetComponent<CharacterController>(); return; } if (Time.frameCount % 20 == 0) Bikyeo.Kki(cc, true); if (tt.tam != null || !tt.ground || !cc.enabled) return; var r = transform.position - me.transform.position; if (Mathf.Abs(r.y) > .8f) return; r.y = 0; float n = r.magnitude; if (n > .42f || n < .01f) return; var d = r / n; var ga = Bikyeo.Ga; if (Vector3.Dot(d, ga) > .3f) { var s = Vector3.Cross(Vector3.up, ga); d = (d + s * (Vector3.Dot(s, d) < 0 ? -.9f : .9f)).normalized; } cc.Move(d * ((.42f - n) * (1 - Mathf.Exp(-14 * dt))));
    }
}
