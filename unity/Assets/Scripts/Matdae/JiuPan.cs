using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 지우개 판을 눈에 보이게. r에 적힌 자리를 그리기만 함. 앉은 애, 옆에서 보는 애, 혼자 하기가 다 이것 하나
// 지우개마다 임자 빛깔 종이 껍데기. 깔릴 때마다 껍데기에 볼펜 금이 하나씩. 딴 것은 옆 책상에 임자끼리 줄 세움
public class JiuPan : MonoBehaviour
{
    public static readonly Color[] Saek = { new Color32(222, 62, 52, 255), new Color32(44, 112, 214, 255), new Color32(246, 190, 36, 255), new Color32(56, 160, 84, 255), new Color32(236, 232, 222, 255) };      // 끝은 가운데 걸어 둔 것
    public JiuRule r; public int dan, na = -1, igin; public bool meolli; public float nam; public readonly Vector2[] gyeo = { Vector2.right, Vector2.left, Vector2.right, Vector2.left }; readonly Vector2[] bu = new Vector2[4]; public AudioSource ear; public Puffs puffs; public System.Action<JiuRule.Il, int> il;      // dan 0 준비, 1 하는 중, 2 끝. gyeo는 저마다 겨누는 쪽. il은 무슨 일이 났나(뒤의 것은 뺏기기 전 임자)
    class Mo { public Transform t, kk; public Renderer kr; public readonly List<GameObject> geum = new List<GameObject>(); public int ju = -9; } readonly List<Mo> mo = new List<Mo>(); Mesh[] parts; Material mat; readonly Material[] kkm = new Material[5]; Material meok; static Mesh[] kkeop; static Mesh geumM; readonly HashSet<int> nal = new HashSet<int>();      // nal은 지금 손에서 손으로 날아가는 것
    public Vector2 Bu(int s) => bu[s];      // 그 애가 겨누는 쪽(부드럽게)
    public static JiuPan Make(Transform stage, JiuRule r, Mesh[] parts, Material mat, AudioSource ear) { var g = new GameObject("지우개 판"); g.transform.SetParent(stage, false); var p = g.AddComponent<JiuPan>(); p.r = r; p.parts = parts; p.mat = mat; p.ear = ear; return p; }
    Material Kkm(int s) { if (kkm[s]) return kkm[s]; var m = kkm[s] = new Material(mat); var t_ = new Texture2D(64, 8, TextureFormat.RGB24, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 }; for (int x = 0; x < 64; x++) for (int y = 0; y < 8; y++) t_.SetPixel(x, y, x is > 5 and < 11 or > 52 and < 58 ? s == 4 ? new Color(.55f, .55f, .58f) : new Color(.97f, .96f, .92f) : Color.Lerp(Saek[s], Saek[s] * .9f, (x * 7 + y * 13) % 5 / 6f)); t_.Apply(); m.SetTexture("_BaseMap", t_); m.SetTexture("_BumpMap", null); m.SetColor("_BaseColor", Color.white); m.SetFloat("_Smoothness", .32f); m.DisableKeyword("_NORMALMAP"); return m; }
    // 가운데를 두른 종이 껍데기. 면마다 꼭짓점을 따로
    static Mesh Kkeop(int k)
    {
        kkeop ??= new Mesh[JiuRule.Kinds]; if (kkeop[k]) return kkeop[k]; var s = JiuRule.Size[k]; float x = s.x * .29f, y = s.y * .5f + .00035f, z = s.z * .5f + .00035f; var v = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>(); var c = new[] { new Vector2(y, -z), new Vector2(y, z), new Vector2(-y, z), new Vector2(-y, -z) };
        for (int i = 0; i < 4; i++) { var a = c[i]; var b = c[(i + 1) % 4]; int q = v.Count; v.Add(new Vector3(-x, a.x, a.y)); v.Add(new Vector3(x, a.x, a.y)); v.Add(new Vector3(x, b.x, b.y)); v.Add(new Vector3(-x, b.x, b.y)); u.Add(new Vector2(0, 0)); u.Add(new Vector2(1, 0)); u.Add(new Vector2(1, 1)); u.Add(new Vector2(0, 1)); t.AddRange(new[] { q, q + 3, q + 2, q, q + 2, q + 1 }); } var m = new Mesh { name = "지우개 껍데기" }; m.SetVertices(v); m.SetUVs(0, u); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds(); return kkeop[k] = m;
    }
    static Mesh GeumM() { if (geumM) return geumM; var v = new List<Vector3>(); var t = new List<int>(); for (int s = -1; s < 2; s += 2) { int q = v.Count; for (int i = 0; i < 6; i++) { float z = i / 5f - .5f, w = .0009f * (1 - Mathf.Abs(z) * .7f), x = Mathf.Sin(i * 2.1f) * .0006f; v.Add(new Vector3(x - w, s, z)); v.Add(new Vector3(x + w, s, z)); } for (int i = 0; i < 5; i++) { int a = q + i * 2; if (s > 0) t.AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3 }); else t.AddRange(new[] { a, a + 1, a + 2, a + 1, a + 3, a + 2 }); } } geumM = new Mesh { name = "볼펜 금" }; geumM.SetVertices(v); geumM.SetTriangles(t, 0); geumM.RecalculateNormals(); geumM.RecalculateBounds(); return geumM; }
    Mo Get(int i) { while (mo.Count <= i) mo.Add(new Mo()); var m = mo[i]; if (m.t) return m; int k = r.ji[i].jong; m.t = new GameObject("지우개" + i).transform; m.t.SetParent(transform, false); m.t.gameObject.AddComponent<MeshFilter>().sharedMesh = System.Array.Find(parts, p => p.name == "jk" + k); m.t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = mat; m.kk = new GameObject("껍데기").transform; m.kk.SetParent(m.t, false); m.kk.gameObject.AddComponent<MeshFilter>().sharedMesh = Kkeop(k); m.kr = m.kk.gameObject.AddComponent<MeshRenderer>(); return m; }
    void Geum(Mo m, int k, int n) { while (m.geum.Count > n) { Destroy(m.geum[m.geum.Count - 1]); m.geum.RemoveAt(m.geum.Count - 1); } while (m.geum.Count < n) { if (!meok) { meok = new Material(mat); meok.SetTexture("_BaseMap", null); meok.SetTexture("_BumpMap", null); meok.DisableKeyword("_NORMALMAP"); meok.SetColor("_BaseColor", new Color(.07f, .08f, .16f)); } var g = new GameObject("금"); g.transform.SetParent(m.t, false); g.AddComponent<MeshFilter>().sharedMesh = GeumM(); g.AddComponent<MeshRenderer>().sharedMaterial = meok; var s = JiuRule.Size[k]; g.transform.localPosition = new Vector3((m.geum.Count - .5f) * s.x * .17f, 0, 0); g.transform.localRotation = Quaternion.Euler(0, 9 - m.geum.Count * 7, 0); g.transform.localScale = new Vector3(1, s.y * .5f + .0006f, s.z * .74f); m.geum.Add(g); } }
    void Ipi(int i, int ju) { var m = Get(i); if (m.ju == ju) return; m.ju = ju; m.kk.gameObject.SetActive(ju != -1); if (ju != -1) m.kr.sharedMaterial = Kkm(ju < 0 ? 4 : ju); }
    // 필통 대신 옆 책상에 임자끼리 한 줄. 줄은 앉은 쪽에서 가까운 차례로
    static Vector3 Jul(int s, int i, int k) => new Vector3(-.135f + .090f * (s == 0 ? 0 : s == 2 ? 1 : s == 1 ? 3 : 2), JiuRule.Size[k].y / 2 + .001f, .355f + i * .047f); static readonly Quaternion Nup = Quaternion.identity;
    void Jari(int i, out Vector3 p, out Quaternion q) { var x = r.ji[i]; if (x.sang == 1) { p = x.p; q = x.q; return; } int c = 0; for (int j = 0; j < i; j++) if (r.ji[j].ju == x.ju && r.ji[j].sang == 0) c++; p = x.ju < 0 ? new Vector3(0, -5, 0) : Jul(x.ju, c, x.jong); q = Nup; }

    // ── 날마다 ── 책상 위 것은 셈한 자리 그대로, 손 얹은 것은 살짝 기울게
    void LateUpdate()
    {
        float dt = Time.deltaTime; if (r == null) return; for (int s = 0; s < 4; s++) bu[s] = s == na ? gyeo[s] : (Vector2)Vector3.Slerp(bu[s].sqrMagnitude < .01f ? gyeo[s] : bu[s], gyeo[s], 1 - Mathf.Exp(-16 * dt));
        for (int i = 0; i < r.ji.Count; i++)
        {
            var x = r.ji[i]; var m = Get(i); if (x.ju == -1) { m.t.gameObject.SetActive(false); continue; } if (nal.Contains(i)) continue; if (!m.t.gameObject.activeSelf) m.t.gameObject.SetActive(true); Ipi(i, x.ju); Geum(m, x.jong, x.geum); Jari(i, out var p, out var q); if (x.sang == 1 && x.bo > 0) p += Vector3.up * .0015f * (1 + Mathf.Sin(Time.time * 22)) * Mathf.Min(1, x.bo * 3); if (meolli && x.sang == 1 && (m.t.localPosition - p).sqrMagnitude < .01f) { float k = 1 - Mathf.Exp(-34 * dt); p = Vector3.Lerp(m.t.localPosition, p, k); q = Quaternion.Slerp(m.t.localRotation, q, k); } m.t.localPosition = p; m.t.localRotation = q;      /* 남의 컴퓨터가 굴리는 것은 띄엄띄엄 오니 이어 줌 */
        }
    }
    // 일이 났을 때. 셈하는 쪽이 부르거나 편지로 옴
    public void Nangi(JiuRule.Il e)
    {
        var x = r.ji[e.id]; var m = Get(e.id); int was = m.ju; switch (e.k)
        {
            case 0: case 2: case 3: Sori(e.k == 3 ? "tok" : "ttakbig", .45f, 1.15f); StartCoroutine(Nara(e, was)); break;
            case 1: if (ear) Sfx.Play(ear, Sfx.Jin("sarak"), .55f, 1.5f); StartCoroutine(Kkuk(m.t)); break; case 4: Sori("tok", .3f, .8f); break;
            case 5: Sori("flick", .6f, Random.Range(.95f, 1.08f)); break; case 6: Sori("sabak", .45f, Random.Range(1.3f, 1.5f)); break; case 8: StartCoroutine(Kkeonae(e.id)); break;
            case 7: if (e.him < .12f) break; Sori(e.wi >= 0 ? "press" : "tok", (e.wi >= 0 ? .5f : .28f) * (.3f + e.him), e.wi >= 0 ? .9f : 1.3f); if (e.him > .3f && e.p.y > -.1f) puffs?.Dust(new Vector2(e.p.x, e.p.z), .05f, 2); break;
        }
        il?.Invoke(e, was);
    }
    void Sori(string n, float v, float p) { if (ear) Sfx.Play(ear, n, v, p); }
    IEnumerator Kkuk(Transform q) { for (float a = 0; a < .22f; a += Time.deltaTime) { q.localScale = new Vector3(1, 1 - .25f * Mathf.Sin(a / .22f * Mathf.PI), 1); yield return null; } q.localScale = Vector3.one; }
    // 뺏긴 것이 통통 튀어 올라 새 임자 줄로. 껍데기는 내려앉을 때 바뀜
    IEnumerator Nara(JiuRule.Il e, int was) { int i = e.id; nal.Add(i); var t = Get(i).t; var a = e.p; if (a.y < -.1f) a = new Vector3(Mathf.Clamp(a.x, -.26f, .26f), -.08f, Mathf.Clamp(a.z, -.36f, .36f)); var o = t.localRotation; t.localScale = Vector3.one; for (float x = 0; x < .10f && e.k != 3; x += Time.deltaTime) { t.localPosition = a; yield return null; } yield return Ga(i, a, o, .50f, .20f); nal.Remove(i); Sori("tok", .4f, 1); }
    IEnumerator Kkeonae(int i) { nal.Add(i); Ipi(i, r.ji[i].ju); var t = Get(i).t; yield return Ga(i, t.localPosition.y < -1 ? new Vector3(0, .1f, .36f) : t.localPosition, t.localRotation, .34f, .12f); nal.Remove(i); Sori("tok", .3f, 1.1f); }
    IEnumerator Ga(int i, Vector3 a, Quaternion o, float sec, float high) { var t = Get(i).t; for (float x = 0; x < sec; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / sec); Jari(i, out var b, out var q); t.localPosition = Vector3.Lerp(a, b, u) + Vector3.up * high * 4 * u * (1 - u); t.localRotation = Quaternion.Slerp(o, q, u) * Quaternion.Euler(0, 360 * u, 0); yield return null; } }
    void OnDestroy() { foreach (var m in kkm) if (m) { Destroy(m.GetTexture("_BaseMap")); Destroy(m); } if (meok) Destroy(meok); }
}
