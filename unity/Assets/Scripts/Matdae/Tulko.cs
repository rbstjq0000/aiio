using System.Collections.Generic;
using UnityEngine;

// 시험용. 몸이 기구를 뚫고 들어가는지 잼. 보이는 모양 그대로 막을 씌우고, 몸 마디마다 통을 대 봐서 파고든 깊이를 적음(0.25~1, 1이면 뼈까지)
[DefaultExecutionOrder(150)]
public class Tulko : MonoBehaviour
{
    const int L = 30; public Acting me; public string word = ""; public System.Action<string> pic; readonly Dictionary<string, float[]> log = new Dictionary<string, float[]>(); int frames; Transform[] bone; Quaternion[] rest; Vector3[] at; readonly Collider[] buf = new Collider[8]; readonly List<GameObject> skin = new List<GameObject>(); readonly Dictionary<string, string> by = new Dictionary<string, string>(); readonly HashSet<string> shot = new HashSet<string>();
    static readonly string[] Skip = { "mind", "clov", "salv", "salf", "aca", "fox", "bug", "ant", "mudang", "덩이", "물줄기", "모래집", "공", "shoe", "bread" };
    // 이름, 뼈, 처음 자리 둘(몸 기준), 굵기. 손은 잡는 데라 안 봄
    static readonly (string n, int b, Vector3 a, Vector3 c, float r)[] P = {
        ("머리", 3, new Vector3(0, 1.10f, -.006f), new Vector3(0, 1.11f, -.006f), .128f), ("가슴", 2, new Vector3(-.045f, .80f, 0), new Vector3(.045f, .80f, 0), .078f), ("배", 1, new Vector3(-.04f, .68f, 0), new Vector3(.04f, .68f, 0), .090f), ("엉덩이", 0, new Vector3(-.045f, .55f, 0), new Vector3(.045f, .55f, 0), .080f),
        ("오른위팔", 4, new Vector3(.118f, .85f, -.012f), new Vector3(.150f, .735f, -.024f), .034f), ("왼위팔", 5, new Vector3(-.118f, .85f, -.012f), new Vector3(-.150f, .735f, -.024f), .034f), ("오른아래팔", 6, new Vector3(.150f, .735f, -.024f), new Vector3(.166f, .64f, .010f), .021f), ("왼아래팔", 7, new Vector3(-.150f, .735f, -.024f), new Vector3(-.166f, .64f, .010f), .021f),
        ("오른허벅지", 8, new Vector3(.060f, .50f, 0), new Vector3(.066f, .35f, .004f), .056f), ("왼허벅지", 9, new Vector3(-.060f, .50f, 0), new Vector3(-.066f, .35f, .004f), .056f), ("오른종아리", 10, new Vector3(.066f, .30f, 0), new Vector3(.066f, .11f, -.010f), .033f), ("왼종아리", 11, new Vector3(-.066f, .30f, 0), new Vector3(-.066f, .11f, -.010f), .033f), ("오른발", 12, new Vector3(.066f, .036f, -.012f), new Vector3(.070f, .032f, .085f), .028f), ("왼발", 13, new Vector3(-.066f, .036f, -.012f), new Vector3(-.070f, .032f, .085f), .028f) };
    public void Begin(string w)
    {
        for (int i = 0; i < 32; i++) Physics.IgnoreLayerCollision(L, i); /* 재는 막이 사람을 밀면 안 됨 */ word = w; frames = 0; log.Clear(); if (bone == null) me.Parts(out bone, out rest, out at); foreach (var g in skin) if (g) Destroy(g); skin.Clear();
        foreach (var f in FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)) { var m = f.sharedMesh; if (!m || !m.isReadable || m.vertexCount < 40 || f.GetComponentInParent<FolkAnim>() || f.GetComponentInParent<Rigidbody>() || (f.transform.position - me.transform.position).magnitude > 40 || System.Array.Exists(Skip, s => f.name.StartsWith(s) || m.name.StartsWith(s))) continue; var g = new GameObject("시험 막") { layer = L }; g.transform.SetParent(f.transform, false); g.AddComponent<MeshCollider>().sharedMesh = m; skin.Add(g); }
    }
    void LateUpdate()
    {
        if (word == "") return; frames++; Physics.SyncTransforms(); var T = me.transform; foreach (var p in P)
        {
            var q = bone[p.b].rotation * Quaternion.Inverse(rest[p.b]); var o = bone[p.b].position; Vector3 a = o + q * (p.a - at[p.b]), c = o + q * (p.c - at[p.b]); float d = 0; string who = ""; for (int i = 4; i >= 1; i--) { float r = p.r * i / 4f; int n = Physics.OverlapCapsuleNonAlloc(a, c, r, buf, 1 << L, QueryTriggerInteraction.Ignore); if (n == 0) break; d = (5 - i) / 4f; who = buf[0].transform.parent.name; } if (d < .5f || p.n.EndsWith("발") && d < .75f) continue;
            if (!log.TryGetValue(p.n, out var v)) log[p.n] = v = new float[2]; v[0] = Mathf.Max(v[0], d); v[1]++; by[p.n] = who; if (d >= .75f && shot.Add(word + p.n + (int)(Time.time / 1.5f))) pic?.Invoke("뚫음_" + p.n);
        }
    }
    // 숫자는 깊이가 아니라 몫. 1.00이면 그 팔다리 두께가 다 들어간 것
    public string End() { var s = ""; foreach (var k in log) if (k.Value[1] / Mathf.Max(1, frames) > .02f) s += $" {k.Key} {k.Value[0]:0.00}({100 * k.Value[1] / frames:0}% {by[k.Key]})"; var w = word; word = ""; return $"뚫음 {w}:{(s == "" ? " 없음" : s)}"; }
}
