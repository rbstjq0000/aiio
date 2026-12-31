using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 골이 들어가면 온 동이 같이 와아 하고 집이 쿵쿵 울림. 윗집, 아랫집, 옆 동이 조금씩 늦게 터지고,
// 발 구르는 데 맞춰 상 위 그릇이 튀고 저금통이 달그락거리고 벽에 건 게 흔들림. 액자는 삐뚤어진 채로 남음
// 와아는 진짜 경기장 녹음(Audio/Resources/ham/골). 파일을 지우면 계산한 소리로 돌아감
[DefaultExecutionOrder(190)]
public class Ullim : MonoBehaviour
{
    public const float Sec = 5.2f;
    class Mul { public Transform t; public Vector3 pivot; public float hop, tilt, seed, rest, now, y, vy, a, va; public Vector3 axis; public bool hang; }
    readonly List<Mul> l = new List<Mul>(); readonly List<(Transform t, Vector3 p, Quaternion q)> back = new List<(Transform, Vector3, Quaternion)>(); float at = -99, jolt, vj, bx; int next; Transform cam; AudioSource[] src; bool strong; public static float most;

    // 발 구르는 때. 처음 1초는 여럿이 한꺼번에 뛰어서 촘촘하고 갈수록 성겨짐
    static (float t, float k)[] bal; static (float t, float k)[] Bal { get { if (bal != null) return bal; var r = new System.Random(11); var o = new List<(float, float)>(); for (int who = 0; who < 6; who++) { float t = .10f + .09f * who + .12f * (float)r.NextDouble(), step = .36f + .05f * (float)r.NextDouble(); int n = who < 3 ? 10 : 6; for (int i = 0; i < n && t < 4.6f; i++) { o.Add((t, (who < 2 ? 1 : .62f) * (1 - .10f * i * (.5f + .5f * (float)r.NextDouble())))); t += step * (.92f + .20f * (float)r.NextDouble()) * (1 + .03f * i); } } o.Sort((a, b) => a.Item1.CompareTo(b.Item1)); return bal = o.ToArray(); } }

    static AudioClip Kung => Sfx.New("울림 쿵쿵", Sec, (t, r) => { float s = 0; foreach (var (a, k) in Bal) { float x = t - a; if (x < 0 || x > .5f) continue; s += k * (Mathf.Sin(6.2832f * (47 * x + 38 * (1 - Mathf.Exp(-x * 34)) / 34)) * Mathf.Exp(-x * 11) + .30f * Mathf.Sin(6.2832f * 96 * x) * Mathf.Exp(-x * 26) + ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-x * 150) * .16f); } return (float)System.Math.Tanh(s * .85f) * .92f; });
    // 그릇이 상을 치는 소리랑 저금통 동전
    static AudioClip Dal => Sfx.New("울림 달그락", Sec, (t, r) => Ping(t, 3, 1700, 3300, 46, .085f, 5) * .55f);
    static AudioClip Jeo => Sfx.New("울림 동전", Sec, (t, r) => Ping(t, 4, 5200, 3600, 62, .11f, 9) * .34f);
    static float Ping(float t, int n, float lo, float wide, float fall, float late, int seed) { float s = 0; for (int e = 0; e < Bal.Length; e++) { var (a, k) = Bal[e]; if (k < .5f || t < a || t > a + .32f) continue; for (int i = 0; i < n; i++) { float h = Mathf.Repeat(Mathf.Sin((e * 13.7f + i * 7.3f + seed) * 91.17f) * 4375.5f, 1), g = Mathf.Repeat(h * 57.31f, 1), x = t - a - .012f - late * g; if (x < 0) continue; float f = lo + wide * h; s += k * (.4f + .6f * g) * (Mathf.Sin(6.2832f * f * x) + .45f * Mathf.Sin(6.2832f * f * 1.53f * x)) * Mathf.Exp(-x * fall); } } return s * .5f; }
    static float low; static AudioClip Chang => Sfx.New("울림 창문", Sec, (t, r) => { float e = 0; foreach (var (a, k) in Bal) { float x = t - a - .02f; if (x > 0 && x < .3f) e += k * Mathf.Exp(-x * 17); } low += ((float)r.NextDouble() * 2 - 1 - low) * .5f; float w = Mathf.Repeat(t * 118, 1) < .35f ? 1 : .25f; return low * w * Mathf.Min(1, e) * .42f; });

    public static Ullim Make(List<GameObject> left, Transform cam)
    {
        var g = new GameObject("집 울림"); left.Add(g); var u = g.AddComponent<Ullim>(); u.cam = cam; u.src = new AudioSource[9]; for (int i = 0; i < 9; i++) { var o = new GameObject("울림 소리").transform; o.SetParent(g.transform, false); var a = u.src[i] = o.gameObject.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 0; if (i > 2) o.gameObject.AddComponent<AudioLowPassFilter>(); }
        foreach (var o in left) if (o && o.name is "부침개 접시" or "간장") u.Add(o.transform, .016f, 3.5f); foreach (var o in left) if (o && o.name == "세탁소 달력") u.Add(o.transform, 0, 7, true, Vector3.forward);
        MeshFilter F(string n) { var q = GameObject.Find(n); return q ? q.GetComponentInChildren<MeshFilter>() : null; } var f = F("jipB");
        // 텔레비전 위 저금통이랑 사진틀, 벽에 건 상장. 붙박이에서 떼어 냄
        if (f) { bool In(Vector3 c, float x0, float x1, float y0, float y1, float z0, float z1) => c.x > x0 && c.x < x1 && c.y > y0 && c.y < y1 && c.z > z0 && c.z < z1; var o = Stuff.Carve(f, c => In(c, 1.80f, 2.05f, 1.088f, 1.30f, .62f, .84f), c => In(c, 1.80f, 2.05f, 1.088f, 1.32f, .27f, .49f), c => In(c, -2.20f, -2.12f, 1.44f, 1.80f, -1.38f, -1.02f)); if (o != null) { u.Add(o[0], .020f, 9); u.Add(o[1], .012f, 6); u.Add(o[2], 0, 7, true, Vector3.right, -4.5f); } Debug.Log("[울림] 떼어 낸 것 " + (o == null ? "없음" : string.Join(" ", System.Array.ConvertAll(o, q => q.GetComponent<MeshFilter>().sharedMesh.triangles.Length / 3)))); }
        f = F("jipC"); if (f) { var o = Stuff.Carve(f, c => c.x > 1.5f && c.x < 2.2f && c.y > 1.60f && c.y < 2.1f && c.z < -3.09f && c.z > -3.75f); if (o != null) u.Add(o[0], .010f, 1.6f); } return u;
    }
    void Add(Transform t, float hop, float tilt, bool hang = false, Vector3 axis = default, float rest = 0) { var b = new Bounds(t.position, Vector3.zero); bool any = false; foreach (var r in t.GetComponentsInChildren<Renderer>()) { if (any) b.Encapsulate(r.bounds); else { b = r.bounds; any = true; } } if (!any) return; l.Add(new Mul { t = t, hop = hop, tilt = tilt, hang = hang, axis = axis == default ? new Vector3(.7f, 0, .7f) : axis, rest = rest, seed = l.Count * 1.7f, pivot = t.InverseTransformPoint(new Vector3(b.center.x, hang ? b.max.y : b.min.y, b.center.z)) }); }

    // k는 세기. 온 동 소리는 여러 데서 조금씩 늦게 옴
    public void Go(float k)
    {
        at = Time.time; next = 0; strong = k > .8f; var real = Sfx.Ham("골"); var wa = real ? real : Iyagi.Hamseong_(); void P(int i, AudioClip c, float v, float pan, float late, float pitch, float cut) { var a = src[i]; a.Stop(); a.clip = c; a.volume = v * k * (real && c == real ? 1.3f : 1); a.panStereo = pan; a.pitch = pitch; if (i > 2) a.GetComponent<AudioLowPassFilter>().cutoffFrequency = cut; a.PlayDelayed(late); }
        P(0, Kung, .80f, 0, 0, 1, 0); P(1, Dal, .42f, -.15f, 0, 1, 0); P(2, Jeo, .30f, -.35f, 0, 1, 0); P(3, Chang, .34f, .5f, 0, 1, 5000);
        P(4, wa, .42f, 0, 0, 1.04f, 9000); P(5, wa, .36f, -.3f, .13f, .93f, 900); P(6, wa, .32f, .35f, .24f, 1.0f, 1100); P(7, wa, .27f, .8f, .46f, .97f, 1900); P(8, wa, .20f, -.8f, .82f, .90f, 1400);
    }
    void LateUpdate()
    {
        float s = Time.time - at, dt = Mathf.Min(Time.deltaTime, .05f); if (s > Sec + 4) return; bool hit = false; float push = 0; while (next < Bal.Length && s >= Bal[next].t) { push += Bal[next].k; next++; hit = true; }
        if (hit) { push = Mathf.Min(push, 1.6f) * (strong ? 1 : .7f); vj -= push; bx = Random.Range(-1f, 1f) * push; }
        for (float h; dt > 0; dt -= h) { h = Mathf.Min(dt, .008f); vj += (-jolt * 2600 - vj * 26) * h; jolt += vj * h; bx *= Mathf.Exp(-h * 9); foreach (var m in l) { if (m.hang) { m.va += (-(m.a - m.now) * 46 - m.va * 1.5f) * h; m.a += m.va * h; } else { m.vy -= 9.8f * h; m.y += m.vy * h; if (m.y < 0) { m.y = 0; m.vy = m.vy < -.25f ? -m.vy * .30f : 0; } } } }
        if (hit) foreach (var m in l) { float r = .6f + .8f * Mathf.PerlinNoise(m.seed, s * 7); if (m.hang) { m.va += (Mathf.PerlinNoise(m.seed + 9, s * 5) > .46f ? 1 : -1) * push * m.tilt * 1.5f * r; m.now = Mathf.Lerp(m.now, m.rest, .12f); } else if (m.y < .002f) m.vy = Mathf.Sqrt(2 * 9.8f * m.hop * push * r); }
        foreach (var m in l) { if (!m.t) continue; float a = m.hang ? m.a : m.y / Mathf.Max(.001f, m.hop) * m.tilt * Mathf.Sin(m.seed + Mathf.Floor(s * 3) * 2.1f), y = m.hang ? 0 : m.y; if (Mathf.Abs(a) < .02f && y < .0002f) continue; Keep(m.t); var p = m.t.TransformPoint(m.pivot); m.t.RotateAround(p, m.axis, a); m.t.position += Vector3.up * y; most = Mathf.Max(most, y); }
        if (cam && s < Sec) { Keep(cam); cam.position += Vector3.up * jolt * .30f; cam.rotation *= Quaternion.Euler(-jolt * 16, bx * .06f, bx * .16f); } if (back.Count > 0) StartCoroutine(Undo());
    }
    void Keep(Transform t) => back.Add((t, t.localPosition, t.localRotation)); IEnumerator Undo() { yield return new WaitForEndOfFrame(); foreach (var (t, p, q) in back) if (t) t.SetLocalPositionAndRotation(p, q); back.Clear(); }
}
