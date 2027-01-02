using UnityEngine;

// 꼭대기 대장에서만 쓰는 몸. 단추로 손 짚고 오르기(son), 남의 발목 잡기(japS), 잡혀서 기우뚱(giu), 끌려 떨어지기(Tteoreo). 규칙은 KkokRule.cs, 켜고 끄는 데는 KkokMom.cs
public partial class Ttwigi
{
    [System.NonSerialized] public bool son; [System.NonSerialized] public int sonQ, sonH; [System.NonSerialized] public float sonD = .4f, sonMi;      // 짚은 것이 몇 번 밀렸나, 막 짚은 손(0 오른손, 1 왼손), 한 번에 드는 초, 미끄러지고 멈칫하는 초
    [System.NonSerialized] public int japS = -1; [System.NonSerialized] public Vector3 japAt; float japK; int japW_ = -1;      // 발목 잡은 손이랑 그 발목 자리
    [System.NonSerialized] public float giu; float giuX, tteoG, dasiY = 99;      // 기운 만큼(1이면 오른쪽으로 넘어감), 끌려 떨어질 때 당기는 힘, 이보다 높은 데는 안 걸림
    public Vector3 BalP(int i) => b[Jase.Foot + i].t.position;      // 발목. 0이 오른발
    public void SonKkeun() { son = false; sonQ = 0; sonMi = 0; japS = -1; giu = 0; down = false; }

    // 단추로 손 짚기. y는 새로 붙을 벽(벌써 붙어 있으면 null)
    public void SonJip(int h, float d, Gigu.Byeok y) { if (y != null) Ta(new TamByeok { y = y }); sonH = h; sonD = d; sonQ = Mathf.Min(2, sonQ + 1); }
    // 끌려서 거기로 떨어짐. 중간에 있는 단에는 안 걸림
    public void Tteoreo(Vector3 to) { const float G = 13, V = 1.5f; var p = transform.position; float h = Mathf.Max(.05f, p.y - to.y), s = (V + Mathf.Sqrt(V * V + 2 * G * h)) / G; var v = (to - p) / s; v.y = V; if (tam != null) Naeri(v); else { vel = new Vector3(v.x, 0, v.z); vy = V; ground = false; } tteoG = G; dasiY = to.y + .15f; japT = s + .3f; }

    // 발 차서 털기. 발은 제자리로 돌아옴
    public void BalTeol(int i) { var f = limb[2 + i]; if (f.w > .3f) f.Go(f.at, .30f, Vector3.up * .16f - transform.forward * .10f); }

    // 잡은 손은 그 발목에. 기구가 정해 둔 손 자리보다 나중에 덮어씀
    void SonJap(float dt)
    {
        if (japS != japW_) { if (japW_ >= 0 && tam is not TamByeok) limb[japW_].Off(); japW_ = japS; japK = 0; } if (japS < 0) return; japK = Mathf.MoveTowards(japK, 1, dt / .12f); var l = limb[japS]; if (l.w <= .01f) l.at = b[6 + 3 * japS].t.position; var to = japAt; var d = japAt - b[4 + 3 * japS].t.position; d.y *= .3f; l.bb = -1; l.bar = Vector3.up; l.palm = d.normalized; l.lay = 0; l.rad = .030f; l.pole = Vector3.zero; l.speed = 12; l.at = l.from = l.to = Vector3.Lerp(l.at, to, Ease(japK)); l.u = 1; l.want = 1; l.w = Mathf.Max(l.w, japK); l.grip = Mathf.Max(l.grip, japK);
    }
    // 기운 몸이랑 잡으러 뻗은 몸을 자세 위에 얹음
    void SonPose(Jase p)
    {
        giuX = Mathf.Lerp(giuX, giu, 1 - Mathf.Exp(-16 * Mathf.Min(Time.deltaTime, .05f))); if (Mathf.Abs(giuX) > .004f)
        {
            float g = giuX, a = Mathf.Abs(g), w = Mathf.Sin(Time.time * (10 + 7 * a)), sd = Mathf.Sign(g); bool mae = tam is TamByeok or TamOlla or TamBar; p.hip.x += g * (mae ? .16f : .30f); p.hip.y -= .05f * a; var q = Quaternion.Euler(0, 0, -g * (mae ? 11 : 20)); p.q[0] = q * p.q[0]; p.q[1] = Quaternion.Euler(4 * a * w, 0, -g * (mae ? 9 : 20)) * p.q[1]; p.q[2] = Quaternion.Euler(6 * a * w, 0, -g * (mae ? 4 : 12)) * p.q[2]; p.q[3] = Quaternion.Euler(0, 0, g * 12) * p.q[3];
            if (!mae) for (int i = 0; i < 2; i++) { if (i == japS) continue; float s = Sd_(i), o = s * sd; /* 기운 반대쪽 팔을 높이 들고, 기운 쪽 팔은 아래로 휘저음 */ float y = o < 0 ? Mathf.Lerp(-.1f, .95f, a) + .25f * a * w : Mathf.Lerp(0, -.35f, a) + .5f * a * w; Arm(p, i, new Vector3(.85f * s, y, .15f + .3f * a * Mathf.Cos(Time.time * 13 + i)).normalized, new Vector3(.70f * s, y + .25f, .30f).normalized, Mathf.Clamp01(a * 2.2f), Mathf.Clamp01(a * 2.2f)); }
        }
        if (japS < 0 || tam is TamByeok or TamOlla) return; float k = Ease(japK), h = japAt.y - transform.position.y, nat = Mathf.Clamp01((.86f - h) / .5f), s_ = Sd_(japS); p.hip.y -= (.10f + .26f * nat) * k; p.q[0] = Quaternion.Euler(12 * nat * k, 0, 0) * p.q[0]; p.q[1] = Quaternion.Euler((6 + 20 * nat) * k, -10 * s_ * k, 0) * p.q[1]; p.q[2] = Quaternion.Euler((4 + 18 * nat) * k, -12 * s_ * k, 0) * p.q[2]; p.q[3] = Quaternion.Euler(-(18 + 26 * nat) * k, 0, 0) * p.q[3]; Arm(p, 1 - japS, new Vector3(-.75f * s_, -.35f, -.25f).normalized, new Vector3(-.60f * s_, .05f, .45f).normalized, k, k);
    }
    static float Sd_(int i) => i == 0 ? 1 : -1;
}
