using System.Collections.Generic;
using UnityEngine;

// 군대놀이 숫자랑 셈. 화면이랑 상관없는 것만 둠. 판은 Iyagi/DongGun.cs, 컴퓨터 친구 머리는 Iyagi/GunAe.cs
// 다 맞히면 .6초쯤에 눕고 보통은 1초 넘게 걸림. 맞고 나서 숨을 틈이 있어야 우기고 도망가는 재미가 남
public static class GunRule
{
    public const float Che = 100, Gan = .115f, Jang = 1.9f, Nuwo = 5, Ireu = .9f, UgiT = .85f, Boho = 1.6f, Sec = 240; public const int Tan = 30, Sol = 2, Goal = 30;
    public const float Meori = 44, Mom = 19, Dari = 13;      // 머리 셋, 몸 여섯, 다리 여덟
    public const float Geo = 2.45f, Ttwi = 4.15f, Jjo = 1.45f, Eop = .62f;      // 걷기, 뛰기, 쪼그려 걷기, 기어가기(초에 몇 미터)
    public const float NunS = 1.10f, NunJ = .74f, NunE = .36f, Gide = .30f;      // 눈 높이(서서, 앉아서, 엎드려서), 옆으로 내미는 만큼
    public const float SolV = 11.5f, SolT = 2.3f, SolR = 3.3f, PoR = 3.4f, PoT = 2.4f;      // 솔방울 던지는 빠르기, 터질 때까지, 닿는 데. 하늘에서 떨어지는 포탄도
    public static float Apeum(int part, float m) => (part == 1 ? Meori : part == 2 ? Dari : Mom) * Mathf.Lerp(1, .72f, Mathf.InverseLerp(16, 34, m));
    public static float Ppal(bool ttwi, bool jjo, bool eop, bool gyeo) => eop ? Eop : (jjo ? Jjo : ttwi ? Ttwi : Geo) * (gyeo && !jjo ? .62f : 1);

    // 퍼짐(도). 첫 발은 곧게 가고 이어 쏘면 벌어짐. v는 걷는 빠르기, yeol은 쏴서 달아오른 만큼 0~1
    public static float Peojim(bool gyeo, bool jjo, bool eop, float v, float yeol) => (gyeo ? .18f : 1.25f) * (eop ? .5f : jjo ? .72f : 1) + Mathf.Min(v, 4) * (gyeo ? .16f : .55f) + yeol * (gyeo ? .75f : 1.9f) * (eop ? .5f : jjo ? .75f : 1);
    // 튀는 것(도). x는 옆, y는 위. n은 이어 쏜 몇 번째
    public static Vector2 Twim(int n, bool gyeo, bool najeun) { float k = (gyeo ? .74f : 1) * (najeun ? .7f : 1); return new Vector2((.34f * Mathf.Sin(n * .62f + .5f) + .10f * Mathf.Sin(n * 2.3f)) * Mathf.Clamp01(n / 4f), n == 0 ? .34f : .52f * Mathf.Lerp(1, .42f, n / 12f)) * k; }

    // 반직선이 알약 모양(a-b, 굵기 r)에 닿나
    public static bool Alyak(Vector3 o, Vector3 d, Vector3 a, Vector3 b, float r, out float t)
    {
        t = 0; var ba = b - a; var oa = o - a; float baba = Vector3.Dot(ba, ba), bard = Vector3.Dot(ba, d), baoa = Vector3.Dot(ba, oa), rdoa = Vector3.Dot(d, oa), oaoa = Vector3.Dot(oa, oa), A = baba - bard * bard, B = baba * rdoa - baoa * bard, C = baba * oaoa - baoa * baoa - r * r * baba, h = B * B - A * C;
        if (A > 1e-7f && h >= 0) { t = (-B - Mathf.Sqrt(h)) / A; float y = baoa + t * bard; if (y > 0 && y < baba) return t > 0; var oc = y <= 0 ? oa : o - b; return Gong(oc, d, r, out t); } if (A <= 1e-7f) return Gong(oa, d, r, out t) || Gong(o - b, d, r, out t); return false;
    }
    public static bool Gong(Vector3 oc, Vector3 d, float r, out float t) { float b = Vector3.Dot(d, oc), h = b * b - (Vector3.Dot(oc, oc) - r * r); t = 0; if (h < 0) return false; t = -b - Mathf.Sqrt(h); return t > 0; }
}

// 날아가는 솔방울. 120분의 1초씩 끊어서 굴려서 어느 컴퓨터에서나 거의 같은 데 떨어짐
public class SolNal
{
    public Vector3 p, v; public Quaternion q = Quaternion.identity; public float t, teul; public int nu; public Transform t3; public bool ttang; float mo; Vector3 ax = Vector3.right;
    public System.Action<Vector3, float> tak;      // 부딪힌 자리랑 세기
    public void Step(float dt)
    {
        mo += dt; while (mo >= 1 / 120f)
        {
            mo -= 1 / 120f; t += 1 / 120f; v.y -= 9.8f / 120; var d = v / 120; float m = d.magnitude; if (m < 1e-6f) continue;
            if (Matmap.Raycast(p, d / m, out var h, m + .035f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore))
            {
                float vn = Vector3.Dot(v, h.normal); p = h.point + h.normal * .036f; if (vn < 0) { var vt = v - h.normal * vn; if (-vn > .7f) tak?.Invoke(h.point, -vn); v = vt * (-vn > .5f ? .72f : .985f) - h.normal * vn * (-vn > .5f ? .36f : 0); } ttang |= h.normal.y > .6f;
            }
            else p += d; var s = Vector3.Cross(Vector3.up, v); if (s.sqrMagnitude > .01f) ax = s.normalized; q = Quaternion.AngleAxis(Mathf.Min(v.magnitude, 9) * (ttang ? 1600 : 620) / 120 * (ttang ? .9f : 1), ax) * q;
        }
    }
    public void Geurim() { if (t3) t3.SetPositionAndRotation(p, q); }
}
