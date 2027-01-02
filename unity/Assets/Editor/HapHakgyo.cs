using System; using System.Collections.Generic; using System.Linq; using UnityEditor; using UnityEngine; using UnityEngine.SceneManagement;
// 바깥 한 맵(Maeul)에 학교 운동장을 붙임. 문방구 건너편에 서 있던 겉모양뿐인 학교를 걷고 운동회 장면(Un)의 학교를 반 바퀴 돌려 세움. 운동회 물건은 여기서 미리 뗌
// 노점 셋은 안 돌리고 교문 앞 길가로 옮김(장수가 학교 담을 등짐). 자리 숫자는 UnGeot.cs
public static partial class Gilkkeut
{
    static void Hakgyo(Scene sc)
    {
        var J = UnGeot.Ja; root = Ppuri(sc, "길끝").transform; mak = root.Find("맵 끝").gameObject; var g2 = Ppuri(sc, "골목2").transform; var hb = Ppuri(sc, "학원 상가").transform.Find("배경"); foreach (var n in new[] { "길목 4학년 교실", "길목 새싹초 운동장" }) UnityEngine.Object.DestroyImmediate(Ppuri(sc, n));
        // ── 있던 것 걷기 ──
        Jiwo(g2, "munS", b => true, 1); Jiwo(g2, "munRd", b => true, 1); Jiwo(g2, "먼 건물", b => b.min.x > -95 && b.min.z > 10, 1); Jiwo(root, "학교 운동장", b => true, 1); Jiwo(root, "이음 길", b => true, 1); Jiwo(root, "찻길", b => b.center.x < -60, 1); Gara_(g2, "mcurb", "남쪽", null, null, c => c.y > -8);
        Gara_(hb, "saD", "마을2", new[] { (-99f, -14.9f), (13.45f, 99f) }, q => true, c => !(c.x > 10.9f && c.y > -17 && c.z > 5.5f));      /* 학교 담에 걸치는 집은 통째로 빼고 전깃줄은 전봇대까지만 */
        // ── 학교 ──
        Hapchi(sc, "Un", Vector3.zero, n => n is "골목" or "어른들" or "길목 4학년 교실"); var h = new GameObject("학교").transform; var geo = Ppuri(sc, "골목4").transform; geo.name = "건물"; var eo = Ppuri(sc, "어른들").transform; var gil = Ppuri(sc, "길목 4학년 교실").transform;
        foreach (var n in new[] { "먼 땅", "앞길 보도" }) Jiwo(geo, n, b => true, 1); Jiwo(geo, "먼 건물", b => true, 8); Vector3 U(Vector3 c) => new Vector3(-c.x, c.z, -c.y); Gara_(geo, "unG", "평소", null, null, c => c.y > -17.1955f); Gara_(geo, "unT", "평소", null, null, c => !UnGeot.UnTt(U(c))); Gara_(geo, "unB", "평소", null, null, c => !UnGeot.UnBt(U(c)));
        // 막는 상자. 바닥은 마을 것을 쓰고, 앞담은 교문 자리를 틈
        var no = new GameObject("노점").transform; no.SetParent(h, false); { var w = geo.Find("막힌 데"); var g = new GameObject("막힌 데"); g.transform.SetParent(h, false); void B(Vector3 c, Vector3 k) { var q = g.AddComponent<BoxCollider>(); q.center = c; q.size = k; } foreach (var c in w.GetComponents<BoxCollider>()) { Vector3 b = c.center, k = c.size; if (b.y < 0 || UnGeot.Chi(b, k) || k.x > 30 && k.y < 1 || Mathf.Abs(k.x - 6.6f) < .05f && k.y > 1.3f) continue;      /* 스탠드랑 조회대는 올라가서 놀게 상자를 안 세움. 몸은 Buditchim 모양에 막힘 */ if (k.x > 50 && b.z > 15) { float a = UnGeot.GateX - 1.66f, e = UnGeot.GateX + 1.66f, z = J.z - b.z; B(new Vector3((J.x - 30 + a) / 2, b.y, z), new Vector3(a - J.x + 30, k.y, k.z)); B(new Vector3((e + J.x + 30) / 2, b.y, z), new Vector3(J.x + 30 - e, k.y, k.z)); } else if (UnGeot.Nojeom(b)) { var q = no.gameObject.AddComponent<BoxCollider>(); q.center = b; q.size = k; } else B(J + new Vector3(-b.x, b.y, -b.z), k); } UnityEngine.Object.DestroyImmediate(w.gameObject); }
        // 노점
        foreach (Transform t in geo.Cast<Transform>().Where(t => t.name.StartsWith("unS")).ToArray()) t.SetParent(no, true); foreach (var t in eo.Cast<Transform>().ToArray()) if (t.name is "선생님" or "ajeo7" or "ajeo8" or "lady") UnityEngine.Object.DestroyImmediate(t.gameObject); else t.SetParent(no, true); UnityEngine.Object.DestroyImmediate(eo.gameObject); no.position = UnGeot.No; foreach (var j in no.GetComponentsInChildren<Jit>()) JitOlgim(j, UnGeot.No);
        geo.SetParent(h, true); geo.SetPositionAndRotation(J, Quaternion.Euler(0, 180, 0)); foreach (var r in geo.GetComponentsInChildren<Renderer>()) Gabyeop(r.gameObject);
        gil.position = UnGeot.P(0, 0, -19.2f); { var w = new GameObject("나갈 자리").transform; w.SetParent(gil, false); w.position = UnGeot.P(0, 0, -20.6f); var rd = gil.GetComponent<Road>(); rd.walk = w; EditorUtility.SetDirty(rd); }
        // 교문 글씨. 안에서만 보이던 것을 길 쪽에도
        Jogak(h, "unB", "교문 글씨", c => Mathf.Abs(c.x - 20.2f) < .2f && c.y > -16.235f && c.y < -16.2f && c.z > .7f && c.z < 2.2f, J.x + 20.2f, J.z - 16.985f, 0, new Vector3(-20.2f, 0, 16.22f));
        // 길가 나무. 노점이랑 교문에 걸리는 것만 뺌
        Jiwo(geo, "mtree", b => b.center.z < J.z - 16 && b.center.x > -37, 1);
        // ── 앞길 ──
        Pan("찻길", -113, -17, 7, 14.8f, -.145f, Dol); Pan("학교 앞 보도", -113, -16.6f, 14.8f, 17.42f, 0, Bodo); Gak("연석", -113, -16.6f, 14.8f, 14.94f, .012f, .2f, Saek("MaYeon", "#b9b4a6")); Hoeng(UnGeot.GateX - 1.95f, UnGeot.GateX + 2f, 7.5f, 14.3f, -.122f, false); Pan_("마당 둘레", -150, -60, 14.8f, 60, -.05f, Saek("SgSide", "#a39a8c"));
        { var c = root.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(-70, -.5f, 37.4f); c.size = new Vector3(20, 1, 45.2f); }
        // 학교 뒤랑 서쪽은 옆 단지
        Makdong(-66, 77, 180); Makdong(-27, 79.5f, 180); Makdong(-87.5f, 36, 90); foreach (var (x, z, a, s) in new[] { (-80.2f, 24f, 30f, 1.1f), (-80.6f, 33f, 140f, 1.2f), (-80.0f, 43f, 260f, 1.05f), (-80.4f, 52f, 70f, 1.15f), (-60f, 67f, 10f, 1.2f), (-44f, 68.5f, 100f, 1.1f), (-30f, 67.5f, 220f, 1.2f), (-79f, 64f, 300f, 1.2f), (-15.5f, 62f, 40f, 1.1f), (-14.3f, 50.5f, 200f, 1.1f), (-13.9f, 44.6f, 320f, .95f) }) Put(root, "mtree", x, z, a, s);
    }
    // 세계 자리를 적어 둔 것은 묶음을 옮겨도 안 따라감
    static void JitOlgim(Jit j, Vector3 o) { if (o == Vector3.zero) return; j.stand += o; for (int i = 0; i < j.via.Length; i++) j.via[i] += o; for (int i = 0; i < j.deskVia.Length; i++) j.deskVia[i] += o; if (j.eye != Vector3.zero) j.eye += o; if (j.aim != Vector3.zero) j.aim += o; if (j.bin != Vector3.zero) j.bin += o; if (j.pan != Vector3.zero) j.pan += o; if (j.desk != Vector3.zero) j.desk += o; EditorUtility.SetDirty(j); }
}
