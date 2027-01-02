using UnityEngine;

// 운동회 날 학교를 평소 운동장으로. 바깥 한 맵을 짤 때(Editor/HapHakgyo.cs)랑 동네(DongUn.cs)가 같이 씀
public static class UnGeot
{
    // 바깥 한 맵(Maeul)에서 운동장 한가운데. 학교는 길을 보게 반 바퀴 돌아앉음
    public static readonly Vector3 Ja = new Vector3(-47, 0, 34.6f), No = new Vector3(-2.6f, 0, 1.85f); public const float GateX = -24.8f;      // No는 교문 앞 길가로 뺀 노점이 옮겨 앉은 만큼(안 돌림)
    public static Vector3 P(float x, float y, float z) => new Vector3(Ja.x - x, y, Ja.z - z);      // 운동장 자리(옛 Un 장면의 x, z)를 마을 자리로
    public static bool An(Vector3 p, float e = 0) => p.z > 17.4f + e && p.x < -17.2f;      // 학교 안

    // 떼어 낼 것. 자리는 블렌더 숫자(x, y, 높이)
    public static bool UnTt(Vector3 c) { float x = -c.x, y = -c.z, z = c.y; return Mathf.Abs(x) < 3.6f && y > 13.55f && y < 13.735f && z > 3.0f && z < 3.9f || Mathf.Abs(x) > 3.95f && Mathf.Abs(x) < 10.6f && y > 12.6f || y < -9; }
    static readonly Vector2[] UnDot = { new Vector2(-22.6f, -5.2f), new Vector2(-22.9f, -.4f), new Vector2(-22.4f, 4.4f), new Vector2(22.8f, -4.4f), new Vector2(22.5f, .6f), new Vector2(22.9f, 5.6f) };
    public static bool UnBt(Vector3 c) { if (c.y > .6f) return false; foreach (var q in UnDot) if (Mathf.Abs(-c.x - q.x) < 1.75f && Mathf.Abs(-c.z - q.y) < 1.4f) return true; return false; }
    // 떼어 낸 것을 막던 상자
    public static bool Chi(Vector3 b, Vector3 k) { float x = -b.x, y = -b.z; if (k.x > 8 || k.z > 8) return false; foreach (var q in UnDot) if (Mathf.Abs(x - q.x) < .3f && Mathf.Abs(y - q.y) < .3f) return true; return Mathf.Abs(Mathf.Abs(x) - 7.35f) < .2f && y > 13.4f && y < 15 || Mathf.Abs(Mathf.Abs(x) - 9) < .2f && y < -10.8f && y > -11.8f; }
    public static bool Nojeom(Vector3 b) => b.x < -18.2f && b.x > -29.1f && b.z > 13.4f && b.z < 15.8f;
}
