using System.Collections.Generic;
using UnityEngine;

// 교실에 앉은 다른 애들. 이야기에는 안 끼고 자리만 채움. 걸상이 있는 데에 딱 앉힘
public partial class Iyagi
{
    readonly List<Transform> geol = new List<Transform>(); static bool Geol(string n) => n == "chair" || n.StartsWith("의자");
    // p에서 제일 가까운 걸상. 책상이랑 너무 붙은 건 배가 끼니까 덜 고름
    Transform Uija(Vector3 p, float far, bool front = false)      // front면 칠판을 보는 걸상만. 놀이하느라 돌려놓은 게 섞여 있음
    {
        if (geol.Count == 0 || !geol[0]) { geol.Clear(); foreach (var r in FindObjectsByType<Transform>(FindObjectsSortMode.None)) if (Geol(r.name) && !(r.parent && Geol(r.parent.name))) geol.Add(r); }
        Transform best = null; float b = far; foreach (var c in geol) { if (!c || front && Mathf.Abs(Mathf.DeltaAngle(c.eulerAngles.y, 0)) > 40) continue; var d = c.position - p; d.y = 0; if (d.magnitude < b) { b = d.magnitude; best = c; } } if (best || !front) return best;
        // 놀이 때문에 돌려놓은 걸상은 바로 놓고, 치운 자리에는 하나 갖다 놓음
        best = Uija(p, .50f); if (!best) { var s = geol.Find(c => c && c.name.StartsWith("의자")); if (!s) return null; best = Instantiate(s, s.parent); best.name = "의자 더"; geol.Add(best); left.Add(best.gameObject); } best.SetPositionAndRotation(new Vector3(p.x, best.position.y, p.z - .06f), Quaternion.identity); return best;
    }
    // 걸상에 앉을 때 걸상 한가운데로
    void Anchi(Baeu b, bool cls) { if (scene != "Gyo") return; var c = Uija(b.transform.position, .55f, cls); if (!c) { Note("걸상 없음 " + b.who); return; } float y = c.eulerAngles.y + 180; var p = c.position; p.y = Here_; b.Put(p + Quaternion.Euler(0, y, 0) * new Vector3(0, 0, .03f), y, true); }

    // 쉬는 시간이면 몇은 앉아 있고 둘은 서서 떠듦. 수업이면 다 앉아서 적음. (모델, 가로, 세로, 옷)
    void Ban(string mode)
    {
        bool cls = mode == "수업"; var l = cls ? new (string, float, float, int)[] { ("min", -2.73f, .50f, 0), ("yun", -.33f, -1.45f, 0), ("chul", 2.73f, .50f, 0), ("min", -.33f, 1.48f, 1), ("yun", -2.07f, 1.48f, 1), ("chul", .33f, 2.46f, 1), ("yun", 2.73f, 2.46f, 1), ("min", 2.07f, 1.48f, 1) } : new (string, float, float, int)[] { ("min", -2.07f, -.45f, 0), ("yun", 2.07f, -1.45f, 0), ("chul", -2.73f, 1.48f, 0) };
        foreach (var (m, x, z, w) in l)
        {
            var c = Uija(new Vector3(x, 0, z), .55f, cls); if (!c) { Note($"걸상 없음 {m} {x} {z}"); continue; } var b = Spawn(m, "손님"); if (!b) continue; left.Add(b.gameObject); float y = c.eulerAngles.y + 180; var p = c.position; p.y = Here_; var q = Quaternion.Euler(0, y, 0); b.Put(p + q * new Vector3(0, 0, .03f), y, true); b.folk.seed += x * 1.7f + z; b.Body(cls ? "필기" : "의자"); b.folk.sit = 1; b.Look(p + q * new Vector3(0, .62f, .5f)); b.Pin(999); if (w == 1 && IyArt.One.ban is { } a) { int i = m == "min" ? 0 : m == "yun" ? 2 : 4; if (a.Length > i + 1 && a[i]) b.folk.Wear(a[i], a[i + 1]); }
            if (cls) Gongchaek_(b);
        }
        if (cls) foreach (var b in All) if (b && b.body is "필기" or "의자" && b.who != "선생님") Gongchaek_(b);
    }
    // 칠판 귀퉁이 날짜. 구운 그림에는 다른 날이 적혀 있어서 지우개로 지우고 다시 쓴 것처럼 덮음
    void Nalja() { BunpilPan.Jiul(new Rect(1.38f, 1.33f, .38f, .50f)); var m = new Material(IyArt.One.tape); m.SetTexture("_BaseMap", Gr("칠판날짜")); m.SetColor("_BaseColor", Color.white); m.SetFloat("_Smoothness", .2f); Pan_("칠판 날짜", m, new Vector3(-1.565f, 1.581f, -4.162f), Quaternion.Euler(0, 180, 0), .36f, .48f); }

    // 책상 위 공책 한 권
    void Gongchaek_(Baeu b) { var t = b.transform; var at = t.TransformPoint(new Vector3(.03f, 0, .33f)); at.y = Here_ + .689f; Box("공책", at, new Vector3(.27f, .006f, .185f), Cm(new Color32(244, 241, 230, 255), .1f), null, t.eulerAngles.y + (b.folk.seed * 37 % 9 - 4)); Box("필통", t.TransformPoint(new Vector3(.17f, 0, .42f)) + Vector3.up * (Here_ + .696f - t.position.y), new Vector3(.19f, .026f, .058f), Cm(new[] { new Color32(70, 120, 196, 255), new Color32(226, 118, 150, 255), new Color32(84, 150, 92, 255), new Color32(232, 180, 60, 255) }[(int)(b.folk.seed * 7 + t.position.x * 3 + 90) % 4], .35f), null, t.eulerAngles.y + 6); }
}
