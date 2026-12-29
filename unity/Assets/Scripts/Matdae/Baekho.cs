using System.Collections.Generic;
using UnityEngine;

// 네발짐승이랑 새 몸(백호, 주작, 현무). 뼈를 자세대로 돌림. 각도는 옆에서 볼 때 +가 코를 드는 쪽, 다리는 +가 앞으로 뻗는 쪽. 연출은 Sasin.cs
public class Baekho : MonoBehaviour
{
    public class Pose { public float y, pitch; public readonly Dictionary<string, Vector3> d = new Dictionary<string, Vector3>(); public Pose(float y, float pitch) { this.y = y; this.pitch = pitch; } public Pose B(string n, float pit, float yaw = 0, float roll = 0) { d[n] = new Vector3(pit, yaw, roll); return this; } }
    // 웅크림, 울부짖으며 앞발 듦, 뛰어듦, 맞붙어 할큄
    public static readonly Pose Crouch = new Pose(-.13f, -7).B("Spine", -3).B("Chest", -4).B("Neck", 14).B("Head", 4).B("Jaw", -8).B("F1A", -30).B("F2A", 62).B("F3A", -26).B("F1B", -12).B("F2B", 42).B("F3B", -24).B("H1A", 34).B("H2A", -34).B("H3A", 10).B("H1B", 22).B("H2B", -26).B("H3B", 10).B("Tail1", 26).B("Tail2", 22).B("Tail3", 16);
    public static readonly Pose Roar = new Pose(-.10f, 6).B("Spine", 6).B("Chest", 8).B("Neck", 4, 4).B("Head", -30, 6, 8).B("Jaw", -44).B("F1A", 26, 0, 10).B("F2A", -8).B("F3A", -4).B("F1B", -10, 0, -8).B("F2B", 26).B("F3B", -12).B("H1A", 16).B("H2A", -34).B("H3A", 10).B("H1B", 20).B("H2B", -34).B("H3B", 8).B("Tail1", 34).B("Tail2", 26).B("Tail3", 20);
    public static readonly Pose Leap = new Pose(.08f, 14).B("Spine", 2).B("Chest", 4).B("Neck", -4).B("Head", -12).B("Jaw", -42).B("F1A", 78).B("F2A", -24).B("F3A", 10).B("F1B", 58).B("F2B", -14).B("F3B", 10).B("H1A", -52).B("H2A", 20).B("H3A", -34).B("H1B", -34).B("H2B", 4).B("H3B", -26).B("Tail1", 6).B("Tail2", 10).B("Tail3", 10);
    public static readonly Pose Claw = new Pose(.02f, 24).B("Spine", 8).B("Chest", 6).B("Neck", -10).B("Head", -26, -6).B("Jaw", -46).B("F1A", 84, 6).B("F2A", -26).B("F3A", 22).B("F1B", 44).B("F2B", -8).B("F3B", 18).B("H1A", -18).B("H2A", -12).B("H3A", 0).B("H1B", 26).B("H2B", -40).B("H3B", 8).B("Tail1", 20).B("Tail2", 26).B("Tail3", 24);

    // 주작. 날개는 x 비틀기, y 뒤로 젖히기, z 위로 들기. 왼쪽 오른쪽은 알아서 뒤집음
    static Pose Wing(Pose p, Vector3 a, Vector3 b, Vector3 c) { foreach (var q in "AB") { p.d["W1" + q] = a; p.d["W2" + q] = b; p.d["W3" + q] = c; } return p; }
    static readonly Pose JLow = Wing(new Pose(-.10f, -8).B("Neck", 10).B("Head", -4).B("Tail1", 10), new Vector3(0, 38, 24), new Vector3(0, 34, -26), new Vector3(0, 30, -20));
    static readonly Pose JRoar = Wing(new Pose(.06f, 26).B("Neck", 2).B("Head", -22).B("Jaw", -34).B("Tail1", 18).B("Tail2", 16).B("L1A", -24).B("L1B", -10).B("L2A", 20).B("L2B", 14), new Vector3(8, -6, 34), new Vector3(0, 6, 10), new Vector3(0, 8, 8));
    static readonly Pose JDive = Wing(new Pose(.02f, -34).B("Neck", 16).B("Head", 8).B("Jaw", -38).B("Tail1", 24).B("L1A", 62).B("L1B", 50).B("L2A", 20).B("L2B", 20), new Vector3(0, 34, 40), new Vector3(0, 22, 8), new Vector3(0, 16, 4));
    // 현무. 등에 감긴 뱀은 S1~S5랑 SHead
    static Pose Snake(Pose p, params float[] a) { for (int i = 0; i < 5; i++) p.d["S" + (i + 1)] = new Vector3(a[i], i % 2 == 0 ? 8 : -8, 0); return p; }
    static readonly Pose HLow = Snake(new Pose(-.10f, -4).B("Neck", -12).B("Head", 10).B("F1A", -14).B("F1B", -14).B("F2A", 24).B("F2B", 24).B("H1A", 14).B("H1B", 14).B("H2A", -24).B("H2B", -24), -24, -14, 8, 10, 6);
    static readonly Pose HRoar = Snake(new Pose(.02f, 14).B("Neck", 16).B("Head", -20).B("Jaw", -36).B("SHead", -14).B("SJaw", -46).B("F1A", 22).B("F1B", 6).B("F2A", -8).B("H1A", -12).B("H1B", -12), 10, 10, 6, -10, -12);
    static readonly Pose HDive = Snake(new Pose(.04f, -14).B("Neck", 10).B("Head", -14).B("Jaw", -40).B("SHead", -10).B("SJaw", -50).B("F1A", 46).B("F1B", 40).B("F2A", -20).B("F2B", -16).B("H1A", -30).B("H1B", -24), -18, -18, -12, -8, 4);
    public static readonly Pose[][] Acts = { null, new[] { JLow, JRoar, JDive }, new[] { Crouch, Roar, Leap }, new[] { HLow, HRoar, HDive } };      // 웅크림, 울부짖음, 덮침
    static readonly Vector3[] Look_ = { Vector3.zero, new Vector3(.063f, .021f, .073f), new Vector3(.104f, .052f, .076f), new Vector3(.104f, .023f, .110f) }; int kind;

    readonly List<(string n, Transform t, int up, Quaternion rest)> bones = new List<(string, Transform, int, Quaternion)>(); readonly Dictionary<string, Vector3> now = new Dictionary<string, Vector3>(); float y, pitch; Vector3 fw, side; Quaternion face; Transform rig, head;
    [System.NonSerialized] public Renderer body; [System.NonSerialized] public float clock, tremble, flap; public Vector3 Head => head.position; public Vector3 Mouth => head.position + transform.forward * .22f * transform.localScale.x;

    public static Baekho Make(Transform stage, GameObject model, Material[] mats, float size, int kind)
    {
        var b = new GameObject(Paengi.Names[kind]).AddComponent<Baekho>(); b.kind = kind; var g = Instantiate(model, b.transform); g.transform.localPosition = Vector3.zero; b.rig = g.transform; var all = new List<Transform>(); void Walk(Transform t) { all.Add(t); foreach (Transform c in t) Walk(c); } Walk(g.transform); Transform Find(string n) => all.Find(t => t.name == n);
        b.head = Find("Head"); var h = Find("Hips"); b.fw = Vector3.ProjectOnPlane(b.head.position - Find("Tail1").position, Vector3.up).normalized; b.side = Vector3.Cross(b.fw, Vector3.up); b.face = Quaternion.FromToRotation(b.fw, Vector3.forward); foreach (var t in all) if (t == h || t.IsChildOf(h)) b.bones.Add((t.name, t, b.bones.FindIndex(q => q.t == t.parent), t.rotation));
        b.body = g.GetComponentInChildren<SkinnedMeshRenderer>(); var s = (SkinnedMeshRenderer)b.body; s.sharedMaterials = mats; s.updateWhenOffscreen = true; s.quality = SkinQuality.Bone4; s.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; s.receiveShadows = false; s.sortingOrder = 1; s.enabled = false; b.transform.SetParent(stage, false); b.transform.localScale = Vector3.one * size; b.Set(Acts[kind][0], 1); return b;
    }
    public Vector3 Eye(Vector3 from) { var r = head.rotation * Quaternion.Inverse(bones.Find(b => b.n == "Head").rest); float k = transform.localScale.x; var q = head.position + r * (fw * Look_[kind].x + Vector3.up * Look_[kind].y) * k; var d = r * side; return q + d * (Vector3.Dot(from - q, d) > 0 ? 1 : -1) * Look_[kind].z * k; }
    // k만큼 그 자세로 다가감. 1이면 바로
    public void Set(Pose p, float k) { y = Mathf.Lerp(y, p.y, k); pitch = Mathf.Lerp(pitch, p.pitch, k); foreach (var b in bones) { now.TryGetValue(b.n, out var a); p.d.TryGetValue(b.n, out var c); now[b.n] = Vector3.Lerp(a, c, k); } }
    public void Lay()
    {
        // 모델 앞을 +z로 돌려놓고 뼈마다 어미 뼈가 돈 만큼 이어서 돌림
        var root = transform.rotation * face; rig.localRotation = face; rig.localPosition = new Vector3(0, y + .012f * Mathf.Sin(clock * 3.4f), 0); var turn = new Quaternion[bones.Count]; float br = Mathf.Sin(clock * 5) * 1.6f;
        for (int i = 0; i < bones.Count; i++)
        {
            var b = bones[i]; var a = now[b.n]; if (b.n == "Hips") a.x += pitch; if (b.n == "Chest") a.x += br; if (b.n[0] == 'W') { float m = b.n[2] == 'A' ? -1 : 1; a = new Vector3(a.x, a.y * m, (a.z + flap * (b.n[1] == '1' ? 26 : 12) * Mathf.Sin(clock * 15 - b.n[1] * .9f)) * m); } if (b.n[0] == 'S' && b.n.Length == 2) { a.x += Mathf.Sin(clock * 5 - i) * 5; a.y += Mathf.Cos(clock * 4.2f - i) * 7; } if (b.n.StartsWith("Tail")) { a.x += Mathf.Sin(clock * 4 - i) * 9; a.y += Mathf.Cos(clock * 3.1f - i) * 13; } if (tremble > 0) a += new Vector3(Mathf.PerlinNoise(clock * 31, i) - .5f, Mathf.PerlinNoise(i, clock * 29) - .5f, 0) * 9 * tremble;
            var q = Quaternion.AngleAxis(a.y, Vector3.up) * Quaternion.AngleAxis(a.x, side) * Quaternion.AngleAxis(a.z, fw); turn[i] = b.up < 0 ? q : turn[b.up] * q; b.t.rotation = root * turn[i] * b.rest;
        }
    }
}
