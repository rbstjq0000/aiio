#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 친구 등에 몰래 쪽지 붙이기. 뒤에서 F를 꾹 누르면 고를 수 있음. 붙은 애 화면에는 안 나오고 나머지만 봄
// 엉덩이춤을 추거나 물풍선을 맞으면 떨어지고, 옆 친구가 떼 줄 수도 있음. 글은 Malssi/놀이/Dongne.txt의 "쪽지"
// 편지: 67 누구 등, 글 번호(-1이면 떨어짐)
public partial class Iyagi
{
    class Jjokji { public int geul = -1; public float t; public Baeu b; public Transform o; }
    static readonly SortedDictionary<int, Jjokji> jjok = new SortedDictionary<int, Jjokji>(); public static bool jjokNa; int botGol = -1;      // 시험. 내 등에 붙은 것도 내 화면에 보이게
    static void JjokGeolgi() { Jeonseon.Deutgi[67] = (from, r) => { int id = r.ReadByte(), g = r.ReadSByte(); if (one) one.JjokBakkum(id, g); else if (g < 0) jjok.Remove(id); else jjok[id] = new Jjokji { geul = g }; }; }
    static void JjokBonae(int id, int g, int to = -1) => Jeonseon.Bonae(67, w => { w.Write((byte)id); w.Write((sbyte)g); }, to);
    void JjokBakkum(int id, int g)
    {
        jjok.TryGetValue(id, out var q); if (g >= 0) { if (q != null && q.o) Destroy(q.o.gameObject); jjok[id] = new Jjokji { geul = g }; return; } if (q == null) return; jjok.Remove(id); var b = NamB(id);
        if (b && b.isActiveAndEnabled) StartCoroutine(JjokTteol(b, q.o ? q.o : JjokMandeul(b, q.geul))); else if (q.o) Destroy(q.o.gameObject);
    }
    // 내 등에 붙은 것을 내가 떨굼
    void JjokTeol() { if (!jjok.ContainsKey(Jeonseon.Na)) return; JjokBonae(Jeonseon.Na, -1); JjokBakkum(Jeonseon.Na, -1); StartCoroutine(After(.9f, () => { if (me) DnMalhae(me, Malssi.Get("나", "쪽지뗌", "Dongne"), 3); })); }
    void JjokT(float dt)
    {
        foreach (var p in jjok)
        {
            var q = p.Value; q.t += dt; var b = NamB(p.Key); if (q.b != b) { if (q.o) Destroy(q.o.gameObject); q.o = null; q.b = b; } if (b && !q.o && (p.Key != Jeonseon.Na || jjokNa)) q.o = JjokMandeul(b, q.geul);
            if (p.Key == Jeonseon.Na && q.t > 300 && !dnGo) { JjokTeol(); return; }      // 오 분이면 풀이 말라서 떨어짐
        }
    }
    // 어깨 너머로 등이 보이게 카메라를 비스듬히
    IEnumerator JjokKam(Baeu b) { var c = boy.cam; float a = Yaw_(Ground(b.transform.position - me.transform.position)), y0 = c.yaw, to = y0 + Mathf.DeltaAngle(y0, a + (Mathf.DeltaAngle(a, y0) >= 0 ? 42 : -42)); for (float t = 0; t < .6f; t += Time.deltaTime) { c.yaw = Mathf.Lerp(y0, to, Ease_(t / .6f)); yield return null; } c.yaw = to; }
    bool JjokDwi(Baeu b) => Vector3.Angle(b.transform.forward, Ground(me.transform.position - b.transform.position)) > 105;
    IEnumerator JjokButigi(Baeu b, int id)
    {
        var l = new List<string>(Malssi.All("나", "쪽지", "Dongne")) { "그만" }; if (botGol >= 0) ui.picked = botGol; else yield return Gol(l.ToArray()); int g = ui.picked; if (g < 0 || g >= l.Count - 1 || !b) yield break;
        // 살금살금 손을 뻗는 동안 돌아보면 들킴
        var t0 = JjokMandeul(b, g); t0.SetParent(null, true); var dae = t0.position; var ro = t0.rotation; float h = b.transform.position.y; var ba = b.transform; var ddae = ba.InverseTransformPoint(dae); var dro = Quaternion.Inverse(ba.rotation) * ro; StartCoroutine(JjokKam(b)); yield return NamDagaga(b, .52f); bool deul = false; float u = 0;
        while (u < 1 && b) { u += Time.deltaTime / .85f; dae = ba.TransformPoint(ddae); var son = Vector3.Lerp(Rest_(me, 0), dae - ba.forward * .03f, Ease_(u)); Son1(me, 0, son, Mathf.Clamp01(u * 3)); t0.SetPositionAndRotation(Vector3.Lerp(son + me.transform.forward * .05f, dae, Mathf.Clamp01(u * 4 - 3)), ba.rotation * dro); if (Ground(ba.position - me.transform.position).magnitude > 1.1f || !JjokDwi(b)) { deul = true; break; } yield return null; }
        Destroy(t0.gameObject); if (!b) yield break; if (deul) { NamEol(3, 1.4f); DnMalhae(me, Malssi.Get("나", "쪽지들킴", "Dongne"), 3); yield return Over_(.2f, k => Son1(me, 0, Rest_(me, 0), 1 - k)); yield break; }
        JjokBonae(id, g); JjokBakkum(id, g); Sfx.Play(boy.ear, "rustle", .2f, 1.3f); yield return Over_(.3f, k => Son1(me, 0, Vector3.Lerp(dae - ba.forward * .03f, Rest_(me, 0), Ease_(k)), 1 - k)); NamEol(2, 1.6f);
    }
    IEnumerator JjokTtegi(Baeu b, int id)
    {
        if (!jjok.TryGetValue(id, out var q) || !q.o) yield break; yield return NamDagaga(b, .55f); if (!b || !q.o) yield break; var p = q.o.position; yield return Over_(.28f, k => Son1(me, 0, Vector3.Lerp(Rest_(me, 0), p, Ease_(k)), k)); JjokBonae(id, -1); JjokBakkum(id, -1); Sfx.Play(boy.ear, "rustle", .35f, 1); DnMalhae(me, Malssi.Get("나", "쪽지떼줌", "Dongne"), 3); yield return Over_(.3f, k => Son1(me, 0, Vector3.Lerp(p, Rest_(me, 0), Ease_(k)), 1 - k));
    }
    // 등 한가운데 겉에 붙임. 몸마다 등이 달라서 그때 그 모양을 떠서 잼
    static Mesh jjokM; static readonly List<Vector3> jjokV = new List<Vector3>();
    Transform JjokMandeul(Baeu b, int g)
    {
        Transform ga = null; foreach (var t in b.GetComponentsInChildren<Transform>()) if (t.name == "Chest") ga = t; if (!ga) ga = b.transform; var T = b.transform; var c = T.InverseTransformPoint(ga.position); float y = c.y + .02f, z0 = 9, z1 = 9; jjokM ??= new Mesh();
        foreach (var s in b.GetComponentsInChildren<SkinnedMeshRenderer>()) { if (!s.enabled || !s.sharedMesh) continue; s.BakeMesh(jjokM, true); jjokM.GetVertices(jjokV); var w = T.worldToLocalMatrix * s.transform.localToWorldMatrix; foreach (var v0 in jjokV) { var v = w.MultiplyPoint3x4(v0); if (Mathf.Abs(v.x - c.x) > .06f) continue; if (Mathf.Abs(v.y - y - .05f) < .03f) z1 = Mathf.Min(z1, v.z); if (Mathf.Abs(v.y - y + .05f) < .03f) z0 = Mathf.Min(z0, v.z); } }
        if (z0 > 8) z0 = c.z - .12f; if (z1 > 8) z1 = z0; var o = new GameObject("쪽지").transform; var na = new Vector3(0, .10f, z1 - z0).normalized; o.SetPositionAndRotation(T.TransformPoint(new Vector3(c.x, y, Mathf.Min((z0 + z1) / 2, Mathf.Max(z0, z1) - .01f) - .012f - (b.TryGetComponent<KkuMom>(out var km) ? km.Deungkke : 0))), T.rotation * Quaternion.LookRotation(Vector3.Cross(Vector3.right, na), na) * Quaternion.Euler(0, 0, g % 2 == 0 ? 5 : -6));
        var f = new GameObject("종이").AddComponent<MeshFilter>(); f.transform.SetParent(o, false); f.sharedMesh = JjokJong(); f.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Cm(new Color32(250, 246, 226, 255), .05f);
        var cv = new GameObject("글씨").AddComponent<Canvas>(); cv.renderMode = RenderMode.WorldSpace; cv.transform.SetParent(o, false); cv.transform.localPosition = Vector3.back * .004f; cv.transform.localScale = Vector3.one * .001f; ((RectTransform)cv.transform).sizeDelta = new Vector2(190, 140); var q = Sonssi.New(cv.transform); var s0 = Malssi.All("나", "쪽지", "Dongne"); var gl = s0[Mathf.Clamp(g, 0, s0.Length - 1)]; var c0 = new Color32(38, 44, 92, 255);
        float k = gl.Length < 4 ? 88 : 50; int ju = gl.Length < 4 ? -1 : gl.LastIndexOf(' ', Mathf.Min(gl.Length - 1, gl.Length / 2 + 1)); if (ju < 0 && Sonssi.Neolbi(gl, k) > 168) k *= 168 / Sonssi.Neolbi(gl, k); else if (ju > 0) { float nb = Mathf.Max(Sonssi.Neolbi(gl[..ju], k), Sonssi.Neolbi(gl[(ju + 1)..], k)); if (nb > 168) k *= 168 / nb; }
        // 크레파스로 쓴 것처럼 굵게. 조금씩 어긋나게 여러 번 덧그음
        foreach (var d in new[] { Vector2.zero, new Vector2(1.4f, .6f), new Vector2(-1.2f, .9f), new Vector2(.3f, -1.5f), new Vector2(.5f, 1.6f) }) if (ju > 0) { q.Sseo(gl[..ju], new Vector2(0, k * .16f) + d, k, c0, .5f, 3); q.Sseo(gl[(ju + 1)..], new Vector2(0, -k * .92f) + d, k, c0, .5f, 3); } else q.Sseo(gl, new Vector2(0, -k * .34f) + d, k, c0, .5f, 3);
        o.SetParent(ga, true); return o;
    }
    // 네 귀가 조금 들뜬 종이. 앞뒤 다 보임
    static Mesh jjokJ; static Mesh JjokJong()
    {
        if (jjokJ) return jjokJ; const int N = 6; var v = new List<Vector3>(); var t = new List<int>(); for (int s = 0; s < 2; s++) { int o = v.Count; for (int j = 0; j <= N; j++) for (int i = 0; i <= N; i++) { float x = i / (float)N - .5f, y = j / (float)N - .5f; v.Add(new Vector3(x * .19f, y * .14f, -.010f * Mathf.Pow(Mathf.Abs(x) * 2, 3) * (y < 0 ? 1.4f : .5f) * Mathf.Abs(y) * 2)); } for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int a = o + j * (N + 1) + i, b = a + 1, c = a + N + 1, d = c + 1; if (s == 0) t.AddRange(new[] { a, c, b, b, c, d }); else t.AddRange(new[] { a, b, c, b, d, c }); } }
        jjokJ = new Mesh { name = "쪽지" }; jjokJ.SetVertices(v); jjokJ.SetTriangles(t, 0); jjokJ.RecalculateNormals(); return jjokJ;
    }
    // 팔랑팔랑 떨어져 바닥에 눕고, 한참 있다 사라짐
    IEnumerator JjokTteol(Baeu b, Transform o)
    {
        o.SetParent(null, true); var p = o.position; var r = o.rotation; float ba = Gil.Floor(p, b.transform.position.y); if (ba < -50) ba = b.transform.position.y; ba += .008f; var bak = -Ground(b.transform.forward).normalized; if (b == me) bak = Quaternion.Euler(0, 65, 0) * bak; var yeop = Vector3.Cross(Vector3.up, bak); float sec = Mathf.Clamp((p.y - ba) * 1.35f, .6f, 1.6f), yw = r.eulerAngles.y;
        for (float t = 0; t < sec && o; t += Time.deltaTime) { float u = t / sec, si = Mathf.Sin(u * 11); o.SetPositionAndRotation(Vector3.Lerp(p, new Vector3(p.x, ba, p.z) + bak * .34f, u) + yeop * (.09f * si * Mathf.Sin(u * Mathf.PI)), Quaternion.Slerp(r, Quaternion.Euler(90, yw + 24, 0), Ease_(u)) * Quaternion.Euler(0, 26 * Mathf.Cos(u * 11) * (1 - u), 0)); yield return null; }
        if (o) o.SetPositionAndRotation(new Vector3(p.x, ba, p.z) + bak * .34f, Quaternion.Euler(90, yw + 24, 0)); yield return new WaitForSeconds(25); if (o) Destroy(o.gameObject);
    }
}
#endif
