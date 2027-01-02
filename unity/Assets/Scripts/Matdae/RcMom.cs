using UnityEngine;

// 큰 무선 조종차가 굴러가는 셈. 바퀴 넷이 저마다 용수철로 떠 있고, 땅에 닿은 바퀴만 밀고 버팀. GongPan이 1초에 120번 부름
// 크기는 진짜대로 길이 42, 너비 30, 높이 21센티에 2킬로. 땅에서 무게 가운데까지 6센티
// 바퀴 차례는 0 앞오른쪽, 1 앞왼쪽, 2 뒤오른쪽, 3 뒤왼쪽
public class RcMom
{
    public class Ba { public Vector3 at; public float c, dol, dolV, mikk, him; public bool dat; }      // c 눌린 만큼, dol 돈 각도, mikk 옆으로 미끄러지는 빠르기, him 눌리는 힘
    public const float R = .0575f, Ap = .130f, Yeop = .115f, Hub = -.0475f, Wi = .10f, Nul = .030f; const float Kong = .045f, An_ = .100f; public static readonly Vector3 Keugi = new Vector3(.30f, .21f, .42f);
    public float gas, jo; public bool teo, mikkl, ttwi;      // 누르는 것: 앞뒤, 좌우, 터보, 미끄러지기, 뒤집혔을 때 폴짝
    public readonly Ba[] ba = { new Ba { at = new Vector3(Yeop, 0, Ap) }, new Ba { at = new Vector3(-Yeop, 0, Ap) }, new Ba { at = new Vector3(Yeop, 0, -Ap) }, new Ba { at = new Vector3(-Yeop, 0, -Ap) } };
    public float gak, jeon, gong, dwi, teoN = 1, kung, swim; public int dat; float dwiG = 1, nae = 1, ttwiT; public bool Dwijip => dwi > .6f; public static float Ppa = 4.2f, PpaT = 6.6f, PpaD = 2.4f;
    static readonly float[] sag = { .0100f, .0082f }, k_ = { 444, 657 }, dn = { 8.5f, 11.4f }, dp = { 14, 19 };

    public static void Jja(GameObject g, Rigidbody b, PhysicsMaterial mt)
    {
        mt.dynamicFriction = .35f; mt.staticFriction = .4f; mt.frictionCombine = PhysicsMaterialCombine.Average; b.mass = 2; b.centerOfMass = new Vector3(0, -.045f, -.013f); b.inertiaTensorRotation = Quaternion.identity; b.inertiaTensor = new Vector3(.036f, .050f, .018f); b.linearDamping = .02f; b.angularDamping = .4f; b.maxAngularVelocity = 24; b.maxDepenetrationVelocity = 1.5f;
        // 지붕은 둥글어서 뒤집히면 옆으로 구를 수 있음. 바퀴 자리 공은 미끄러워서 턱에 안 걸림
        var r = g.AddComponent<CapsuleCollider>(); r.direction = 2; r.radius = .050f; r.height = .20f; r.center = new Vector3(0, .050f, -.01f); r.sharedMaterial = mt; r.contactOffset = .002f; var mi = new PhysicsMaterial { bounciness = .15f, dynamicFriction = .12f, staticFriction = .12f, frictionCombine = PhysicsMaterialCombine.Minimum, bounceCombine = PhysicsMaterialCombine.Multiply };
        foreach (float x in new[] { -1f, 1f }) foreach (float z in new[] { -1f, 1f }) { var s = g.AddComponent<SphereCollider>(); s.radius = .046f; s.center = new Vector3(x * .100f, -.012f, z * .140f); s.sharedMaterial = mi; s.contactOffset = .002f; }
    }
    static float Gob(float a) => a < 3 ? Mathf.Lerp(0, .70f, a / 3) : a < 6 ? Mathf.Lerp(.70f, 1, (a - 3) / 3) : a < 10 ? 1 : a < 20 ? Mathf.Lerp(1, .82f, (a - 10) / 10) : a < 45 ? Mathf.Lerp(.82f, .66f, (a - 20) / 25) : Mathf.Lerp(.66f, .60f, (a - 45) / 45);      // 옆으로 미끄러지는 각도마다 버티는 힘
    static float Him(float u) => u < .3f ? Mathf.Lerp(.75f, 1, u / .3f) : u < .6f ? 1 : u < .85f ? Mathf.Lerp(1, .55f, (u - .6f) / .25f) : Mathf.Lerp(.55f, 0, (u - .85f) / .15f);
    static float Kkeok(float v) => v < 2 ? 30 : v < 3 ? Mathf.Lerp(30, 24, v - 2) : v < 5 ? Mathf.Lerp(24, 13, (v - 3) / 2) : Mathf.Lerp(13, 8, (v - 5) / 2);

    // mo는 모래 위인가
    public void Step(PhysicsScene ps, Rigidbody b, float h, bool mo)
    {
        ttwiT -= h; bool nul = gas != 0 || jo != 0 || ttwi; if (nul) b.WakeUp(); if (b.IsSleeping()) { foreach (var w in ba) w.dolV = 0; jeon = 0; return; }
        var q = b.rotation; var p = b.position; var up = q * Vector3.up; var fw = q * Vector3.forward; var vel = b.linearVelocity; jeon = Vector3.Dot(vel, fw); float sp = Mathf.Abs(jeon), to = jo * Kkeok(sp); gak = Mathf.MoveTowards(gak, to, (Mathf.Abs(to) > Mathf.Abs(gak) ? 210 : 340) * h);
        dwiG = Mathf.MoveTowards(dwiG, mikkl ? .35f : 1, h / (mikkl ? .02f : .45f)); nae = Mathf.MoveTowards(nae, 1, h / .2f); float jab = (mo ? .45f : 1) * nae, top = gas < 0 ? PpaD : teo ? PpaT : Ppa; if (mo) top *= .6f; int n = 0;
        for (int i = 0; i < 4; i++)
        {
            var w = ba[i]; int ap = i < 2 ? 0 : 1; float s0 = sag[ap]; float ss = Mathf.Sign(w.at.x); var o = p + q * new Vector3(ss * An_, Hub + Wi, w.at.z); float c0 = w.c; w.dat = false; w.him = 0; w.mikk = 0;
            bool dat_ = ps.SphereCast(o, Kong, -up, out var t, Wi + s0 + R - Kong, ~(1 << 4), QueryTriggerInteraction.Ignore); float gil = t.distance + Kong; if (!dat_ && ps.Raycast(o, -up, out t, Wi + s0 + R, ~(1 << 4), QueryTriggerInteraction.Ignore)) { dat_ = true; gil = t.distance; }      // 벽에 바짝 붙으면 공 모양은 처음부터 겹쳐서 못 재니 줄로 다시 잼
            if (dat_ && Vector3.Dot(t.normal, up) > .30f)
            {
                w.c = Mathf.Min(Wi + s0 - (gil - R), s0 + Nul + .012f); var hp = t.point + q * new Vector3(w.at.x - ss * An_, 0, 0); float cv = (w.c - c0) / h, f = k_[ap] * w.c + (cv > 0 ? dn[ap] : dp[ap]) * cv; if (w.c > s0 + Nul - .008f) f += 6000 * (w.c - s0 - Nul + .008f); f = Mathf.Clamp(f, 0, 60); w.him = f; w.dat = true; n++; b.AddForceAtPosition(up * f, hp);
                var dir = ap == 0 ? Quaternion.AngleAxis(gak + (gak * w.at.x > 0 ? gak * .1f : 0), up) * fw : fw; dir = Vector3.ProjectOnPlane(dir, t.normal).normalized; var side = Vector3.Cross(t.normal, dir); var v = b.GetPointVelocity(t.point); float vf = Vector3.Dot(v, dir), vs = Vector3.Dot(v, side), jan = f * jab * (ap == 0 ? 1.60f : 1.65f * dwiG); w.mikk = vs;
                float fs = -vs * .5f / h * (v.magnitude < .5f ? .3f : .6f), mx = jan * (v.magnitude < .5f ? 1 : Gob(Mathf.Atan2(Mathf.Abs(vs), Mathf.Abs(vf)) * Mathf.Rad2Deg)); fs = Mathf.Clamp(fs, -mx, mx); float ff;
                if (gas != 0 && (vf * gas > -.15f)) { ff = ap == 0 ? 0 : 5.5f * gas * Him(Mathf.Abs(vf) / top); if (Mathf.Abs(vf) > top) ff = -Mathf.Sign(vf) * 1.0f; } else if (gas != 0) ff = -Mathf.Sign(vf) * 4; else ff = -Mathf.Clamp(vf * .5f / h * .3f, -1, 1); if (mo) ff -= Mathf.Clamp(vf * .5f / h * .3f, -1.2f, 1.2f); float ha = Mathf.Sqrt(ff * ff + fs * fs); if (ha > jan && ha > 0) { ff *= jan / ha; fs *= jan / ha; }
                b.AddForceAtPosition(dir * ff + side * fs, hp + up * .012f); float dv = vf / R; if (ap == 1 && gas != 0 && sp < 1.2f) dv = Mathf.Lerp(gas * 22, dv, sp / 1.2f); w.dolV = Mathf.Lerp(w.dolV, dv, .5f);
            }
            else { w.c = Mathf.MoveTowards(w.c, -.010f, h * .9f); w.dolV = Mathf.MoveTowards(w.dolV, ap == 1 ? gas * top * 1.5f / R : w.dolV * .99f, h * 420); }
            w.dol = Mathf.Repeat(w.dol + w.dolV * h * Mathf.Rad2Deg, 360);
        }
        if (n >= 2 && gong > .12f) { nae = .6f; kung = Mathf.Clamp01(gong * 1.6f); } gong = n == 0 ? gong + h : 0; dat = n;
        if (n == 0 && up.y > -.2f)
        {
            // 공중. 가스를 밟으면 앞이 들리고 떼면 숙음. 거의 바로 선 채면 저절로 수평으로
            var a = Vector3.Cross(up, Vector3.up); if (up.y > .64f) b.AddTorque(a * 6 - Vector3.ProjectOnPlane(b.angularVelocity, Vector3.up) * (nul ? .6f : 2.5f), ForceMode.Acceleration); if (gas != 0) b.AddTorque(q * Vector3.right * -gas * 4, ForceMode.Acceleration);
        }
        dwi = up.y < .35f && vel.sqrMagnitude < .16f ? dwi + h : 0; if (ttwi && dwi > .25f && ttwiT < 0) { ttwiT = 1.6f; b.linearVelocity = vel + Vector3.up * 2.4f; /* 가까운 쪽으로 떠 있는 동안 딱 바로 설 만큼. 가끔은 모자라서 한 번 더 */ float ga = Vector3.Angle(up, Vector3.up) * Mathf.Deg2Rad; b.angularVelocity = fw * (Vector3.Dot(Vector3.Cross(up, Vector3.up), fw) >= 0 ? 1 : -1) * ga / .46f * Random.Range(.62f, 1.10f); dwi = 0; } ttwi = false;
        var av = b.angularVelocity; float y = Vector3.Dot(av, up); if (n > 0 && Mathf.Abs(y) > 7.5f) b.angularVelocity = av - up * (y - Mathf.Sign(y) * 7.5f);
        swim = !nul && vel.sqrMagnitude < .0006f && av.sqrMagnitude < .012f ? swim + h : 0; if (swim > .5f) { b.linearVelocity = b.angularVelocity = Vector3.zero; b.Sleep(); swim = 0; }
    }
}
