using System.Collections.Generic;
using UnityEngine;

// 변신 로봇 「번개대장」 생김새랑 조각 움직임. 차 20.6센티 <-> 로봇 28센티. 모형은 blender/robo.py(rbx)이고 아래 Maj()가 거기 node()랑 같아야 함
// 숫자는 다 차로 있을 때 자리(센티. x 오른쪽, y 위, z 앞, 땅이 y 0). 로봇으로 세우면 차 앞이 위, 차 밑이 로봇 앞(Seum)
public class RoboMo : MonoBehaviour
{
    // 0 날개 들기, 1 뒤 당기기, 2 다리 벌리기, 3 발, 4 팔 들기, 5 코 돌리기, 6 지붕, 7 팔 내리기, 8 주먹, 9 그릴, 10 머리, 11 칼날, 12 칼 든 팔(도), 13 바퀴(도), 14 칼 든 팔 들기(도)
    public readonly float[] s = new float[15]; public int kalJari; public Pose kal;      // kalJari: 0 차 뒷날개, 1 밖에서 준 자리(kal. 이 물건 기준), 2 로봇 주먹
    public static readonly Quaternion Seum = Quaternion.Euler(-90, 0, 0), Ban = Quaternion.Euler(0, 180, 0); public const float Ki = .144f;      // Ki는 세웠을 때 발바닥에서 원점까지
    static readonly (string n, Vector3 p)[] Pyo = { ("rbp", default), ("rbn", C(0, 2.5f, 0)), ("rbg", C(0, 1, 10.2f)), ("rbh", C(0, 2.4f, 6.4f)), ("rbc", C(0, 4.15f, -1.5f)), ("rbk", C(4.3f, 5.1f, -9.45f)), ("rbj", C(4.3f, 5.1f, -9.45f)), ("rba", C(4.4f, 2.5f, 9)), ("rbf", C(4.4f, 4.1f, 3.425f)), ("rbs", C(4.4f, 2.5f, 0)), ("rbt", C(2.1f, 2.5f, -.4f)), ("rbl", C(2.1f, 2.5f, -6.9f)), ("rbo", C(2.6f, 1, -9.8f)) };
    readonly Dictionary<string, (Transform t, Vector3 p)> j = new Dictionary<string, (Transform, Vector3)>(); readonly Transform[] ba = new Transform[4];
    public static Vector3 C(float x, float y, float z) => new Vector3(x, y, z) * .01f;

    public static RoboMo Make(bool robo = false)
    {
        var g = new GameObject("변신 로봇"); var o = g.AddComponent<RoboMo>(); var q = Stuff.One;
        foreach (var (n, p) in Pyo) if (n is "rba" or "rbf" or "rbs" or "rbt" or "rbl" or "rbo") for (int i = 0; i < 2; i++) o.j[n + i] = (q.Make(n + i, g.transform), new Vector3(i == 0 ? p.x : -p.x, p.y, p.z)); else o.j[n] = (q.Make(n, g.transform), p);
        for (int i = 0; i < 4; i++) o.ba[i] = q.Make("rbw", g.transform); if (robo) o.Robo(); o.Maj(); return o;
    }
    public void Robo(float pal = 0) { for (int i = 0; i < 12; i++) s[i] = 1; s[12] = pal; kalJari = 2; }
    public void Cha() { for (int i = 0; i < s.Length; i++) s[i] = 0; kalJari = 0; }

    static Pose X(Pose a, Pose b) => new Pose(a.position + a.rotation * b.position, a.rotation * b.rotation); static Pose At(Vector3 p, Quaternion q) => new Pose(p - q * p, q); static Pose T(float x, float y, float z) => new Pose(C(x, y, z), Quaternion.identity); static Pose Q(Quaternion q) => new Pose(Vector3.zero, q);
    void Nota(string n, Pose a) { var (t, p) = j[n]; t.localPosition = a.position + a.rotation * p; t.localRotation = a.rotation * Ban; }
    public Pose Jumeok { get; private set; }      // 칼이 로봇 주먹에 쥐였을 때 자리
    // 조각을 다 제자리에
    public void Maj()
    {
        var I = Pose.identity; Nota("rbp", I); var n = At(C(0, 2.5f, 0), Quaternion.Euler(0, 0, 180 * s[5])); Nota("rbn", n); Nota("rbg", X(n, At(C(0, 1, 10.2f), Quaternion.Euler(90 * s[9], 0, 0)))); Nota("rbh", X(n, T(0, 0, 3.8f * s[10]))); Nota("rbc", T(0, 0, 6 * s[6]));
        for (int i = 0; i < 2; i++)
        {
            float q = i == 0 ? 1 : -1, u = Mathf.Min(1, s[4] * 3.3f), v = Mathf.Max(0, (s[4] - .3f) / .7f), kp = i == 1 ? s[12] : 0, kd = i == 1 ? s[14] : 0;
            var a = X(X(n, T(.8f * q * u, 0, 0)), At(C(4.4f * q, 2.5f, 9), Quaternion.Euler(kd, 0, 0) * Quaternion.Euler(0, -90 * q * (v - s[7]), 0))); Nota("rba" + i, a); var f = X(a, At(C(4.4f * q, 4.1f, 3.425f), Quaternion.Euler(kp, 0, 0))); Nota("rbf" + i, f); var h = X(f, T(0, 0, -1.5f * s[8])); Nota("rbs" + i, h); if (i == 1) Jumeok = X(X(h, new Pose(C(-4.4f, 2.5f, -1.74f), Quaternion.Euler(0, 0, -90) * Quaternion.Euler(90, 0, 0))), T(-4.3f, -5.1f, 9.45f));
            var t = At(C(2.1f * q, 2.5f, -.4f), Quaternion.Euler(0, -4 * q * s[2], 0)); Nota("rbt" + i, t); var l = X(t, T(0, 0, -4 * s[1])); Nota("rbl" + i, l); Nota("rbo" + i, X(l, At(C(2.6f * q, 1, -9.8f), Quaternion.Euler(-180 * s[3], 0, 0))));
            Ba(i, X(a, T(4.55f * q, 1.6f, 6)), i); Ba(2 + i, X(l, T(4.55f * q, 1.6f, -6.4f)), i);
        }
        var k = kalJari == 2 ? Jumeok : kalJari == 1 ? kal : T(0, 3 * s[0], 0); Nota("rbk", k); Nota("rbj", X(k, T(-5.5f * s[11], 0, 0)));
    }
    void Ba(int w, Pose a, int i) { ba[w].localPosition = a.position; ba[w].localRotation = a.rotation * Quaternion.Euler(s[13], 0, 0) * (i == 0 ? Ban : Quaternion.identity); }
    public static Pose Kal0 => T(0, 3, 0); public static Vector3 Kalmid => C(-1, 5.1f, -9.45f);

    // 바닥에서 굴러다니는 차. 간 만큼 바퀴가 돎
    bool gul; Vector3 gulP; public Transform Gulleo() { gul = true; gulP = transform.position; return transform; }
    void LateUpdate() { if (!gul) return; var p = transform.position; float d = Vector3.Dot(p - gulP, transform.forward); gulP = p; if (Mathf.Abs(d) < .0002f || Mathf.Abs(d) > .5f) return; s[13] = Mathf.Repeat(s[13] + d / .016f * Mathf.Rad2Deg, 360); for (int i = 0; i < 4; i++) ba[i].localRotation = Quaternion.Euler(s[13], 0, 0) * (i % 2 == 0 ? Ban : Quaternion.identity); }

    // 주머니, 바닥, 뽑기에서 쓰는 한 덩이. 로봇은 세워서
    public static void Hapchigi(bool robo, System.Action<Mesh, Matrix4x4> A) { var r = Make(robo); if (robo) r.transform.rotation = Seum; foreach (var f in r.GetComponentsInChildren<MeshFilter>()) A(f.sharedMesh, f.transform.localToWorldMatrix); r.gameObject.SetActive(false); Destroy_(r.gameObject); }
    static void Destroy_(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
}
