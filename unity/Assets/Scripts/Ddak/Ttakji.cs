using UnityEngine;

// 딱지 한 장의 겉모습. 어디로 튀고 뒤집히는지는 Rule이 정해 주고, 여기선 그대로 따라 그리면서 종이가 휘고 떠는 것만 보탬
public class Ttakji : MonoBehaviour
{
    [HideInInspector] public Card card; [HideInInspector] public float gap, flutter; Vector3 lift = Vector3.forward;   // 들뜬 쪽(판 기준)
    public static readonly Color[] Jelly = { new Color(.36f, .86f, .16f), new Color(1, .46f, .06f), new Color(1, .28f, .58f), new Color(.52f, .30f, .92f), new Color(.12f, .50f, 1), new Color(.94f, .12f, .14f), new Color(1, .84f, .08f), new Color(.86f, .93f, .95f) }; public static readonly string[] Hues = { "형광 초록", "주황", "분홍", "보라", "파랑", "빨강", "노랑", "투명" };
    Mesh mesh; Vector3[] src, now, nor, nn; float curl, curl0, shown = -1, fat, soak; float restU = 1, restT, time, spin; Vector3 shownDir, p0, p1; Quaternion q0, q1; Rule.Track track; Vector3 up0; Transform stage; Ddak game;
    public Vector2 Mo => new Vector2(shown, Mathf.Atan2(lift.x, lift.z)); public void Mo_(Vector2 m) { curl = m.x; lift = new Vector3(Mathf.Sin(m.y), 0, Mathf.Cos(m.y)); gap = flutter = 0; restU = 1; holdT = 1; track = null; }      // 구경하는 화면에서 종이 휜 모양 따라 하기
    public bool Flying => track != null; public float Turned => Vector3.Angle(up0, transform.localRotation * Vector3.up); public float Clock => time;

    public static Ttakji Make(Ddak g, Card card, Mesh shape, Material m)
    {
        var o = new GameObject("딱지 " + card.Name); var t = o.AddComponent<Ttakji>(); t.game = g; t.stage = g.stage; t.card = card; t.mesh = Instantiate(shape); t.mesh.MarkDynamic(); t.mesh.bounds = new Bounds(Vector3.zero, Vector3.one * card.Half * 3); o.AddComponent<MeshFilter>().sharedMesh = t.mesh; o.AddComponent<MeshRenderer>().sharedMaterial = m;
        t.src = shape.vertices; t.nor = shape.normals; if (card.Rubber) { var b = shape.bounds; float k = card.Half * 2 / Mathf.Max(b.size.x, b.size.z), h = card.Thick / b.size.y; for (int i = 0; i < t.src.Length; i++) { var q = t.src[i] - b.center; t.src[i] = new Vector3(q.x * k, q.y * h, q.z * k); } var pb = new MaterialPropertyBlock(); var c = Jelly[card.hue]; c.a = card.hue == 7 ? .42f : .80f; pb.SetColor("_BaseColor", c); pb.SetColor("_EmissionColor", c * .16f); o.GetComponent<Renderer>().SetPropertyBlock(pb); if (card.stuff > 0) t.Coin(g); } t.now = new Vector3[t.src.Length]; t.nn = new Vector3[t.src.Length]; return t;
    }

    // 뒤에 박아 넣은 동전
    void Coin(Ddak g) { var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Destroy(c.GetComponent<Collider>()); c.name = "동전"; c.transform.SetParent(transform, false); c.transform.localPosition = new Vector3(0, -card.Thick * .42f, 0); c.transform.localScale = new Vector3(.0226f, .0007f, .0226f); c.GetComponent<Renderer>().sharedMaterial = g.coinMat; }
    float squash, squashV, yWas; int beat;   // 말랑하게 눌렸다 퍼지는 정도

    // 손에 쥠. sec를 주면 있던 자리에서 손으로 빨려 들듯 옮겨 감
    Vector3 ha; Quaternion hq; float holdT = 1, holdSec; int slot; Vector3 Grip => new Vector3(-.016f - .012f * slot, .002f, .016f + card.Half * .60f); static readonly Quaternion GripR = Quaternion.Euler(0, 0, -90);
    public void Hold(Transform palm, float sec = 0, int slot = 0)   // slot은 겹쳐 쥘 때 몇 번째인지
    {
        this.slot = slot;         track = null; restU = 1; gap = curl = flutter = 0; transform.SetParent(palm, sec > 0); transform.localScale = Vector3.one; ha = transform.localPosition; hq = transform.localRotation; holdSec = sec; holdT = sec > 0 ? 0 : 1; if (sec <= 0) { transform.localPosition = Grip; transform.localRotation = GripR; }
    }

    public void ToStage() { holdT = 1; transform.SetParent(stage, true); transform.localScale = Vector3.one; }

    public void Play(Rule.Track t) { ToStage(); track = t; time = 0; restU = 1; flutter = 0; yWas = 0; beat = 0; up0 = t.r[0] * Vector3.up; Follow(); }

    void Follow()
    {
        float x = Mathf.Min(time / Rule.Tick, track.p.Count - 1.001f); int i = Mathf.Max(0, (int)x); float u = x - i; var p = Vector3.Lerp(track.p[i], track.p[i + 1], u); p.y += game.Floor(p.x, p.z);
        var r = Quaternion.Slerp(track.r[i], track.r[i + 1], u); spin = Quaternion.Angle(track.r[i], track.r[i + 1]) / Rule.Tick; if (card.Rubber) { float vy = (track.p[i + 1].y - track.p[i].y) / Rule.Tick; if (yWas < -.25f && vy > yWas + .3f) { squashV += (vy - yWas) * 9; if (beat++ < 5) Sfx.Play(game.ear, "boing", Mathf.Clamp01(-yWas * .45f), Random.Range(.9f, 1.25f)); } yWas = vy; } transform.localPosition = p; transform.localRotation = r;
    }

    // 손이나 바닥에서 딴 데로 포물선을 그리며 옮겨 감
    public System.Collections.IEnumerator Fly(Vector3 to, Quaternion r, float sec, float high)
    {
        ToStage(); track = null; restU = 1; gap = flutter = 0; Vector3 a = transform.localPosition; var q = transform.localRotation;
        for (float t = 0; t < sec; t += Time.deltaTime) { if (!this) yield break; float u = t / sec; transform.localPosition = Vector3.Lerp(a, to, u) + Vector3.up * high * 4 * u * (1 - u); transform.localRotation = Quaternion.Slerp(q, r, Mathf.SmoothStep(0, 1, u)); yield return null; }
        if (!this) yield break; transform.localPosition = to; transform.localRotation = r;
    }

    public bool Done => track == null || time >= track.Sec;

    // 바닥에 자리 잡음. 종이가 도로 펴지면서 한쪽이 스르르 들뜸
    public void Lie(Vector2 at, float yaw, bool face, float gap, float side, float sec)
    {
        ToStage(); track = null; this.gap = gap; float a = (yaw + side * 90) * Mathf.Deg2Rad; lift = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); p0 = transform.localPosition; q0 = transform.localRotation; p1 = new Vector3(at.x, Rule.Lie(card, gap) + game.Floor(at.x, at.y), at.y);
        q1 = Quaternion.AngleAxis(Rule.Tilt(gap), Vector3.Cross(lift, Vector3.up)) * Quaternion.Euler(0, yaw, 0) * (face ? Quaternion.identity : Quaternion.Euler(0, 0, 180)); if (!face) { var alt = Quaternion.AngleAxis(Rule.Tilt(gap), Vector3.Cross(lift, Vector3.up)) * Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(180, 0, 0); if (Quaternion.Angle(q0, alt) < Quaternion.Angle(q0, q1)) q1 = alt; }
        restT = Mathf.Max(.01f, sec); restU = 0; curl0 = curl; if (sec <= 0) { restU = 1; transform.localPosition = p1; transform.localRotation = q1; curl = .0040f + .0065f * gap; }      // 0이면 그 장에 바로 바닥에 붙음. 소리랑 딱 맞아야 친 것 같음
    }

    void Update()
    {
        float dt = Time.deltaTime, c; if (holdT < 1) { holdT = Mathf.Min(1, holdT + dt / holdSec); float u = Mathf.SmoothStep(0, 1, holdT); transform.localPosition = Vector3.Lerp(ha, Grip, u); transform.localRotation = Quaternion.Slerp(hq, GripR, u); }
        if (track != null) { time += dt; Follow(); curl = Mathf.MoveTowards(curl, 0, dt * .06f); c = curl + Mathf.Sin(time * 70) * .0045f * Mathf.Clamp01(spin / 500); }
        else
        {
            if (restU < 1) { restU = Mathf.Min(1, restU + dt / restT); float u = 1 - Mathf.Pow(1 - restU, 3); transform.localPosition = Vector3.Lerp(p0, p1, u); transform.localRotation = Quaternion.Slerp(q0, q1, u); curl = Mathf.Lerp(curl0, .0040f + .0065f * gap, u); } else if (gap <= 0) curl = Mathf.MoveTowards(curl, 0, dt * .30f);
            c = curl; if (gap > 0 && restU >= 1) c += flutter * .0025f;      // 접은 딱지는 빳빳함. 가만히 있을 땐 안 움직임(2027-01-02 사용자: "펄럭거리는게 너무 과한거같음")
        }
        if (card.Rubber) { squashV += (-squash * 1700 - squashV * 16) * Mathf.Min(dt, .02f); squash = Mathf.Clamp(squash + squashV * Mathf.Min(dt, .02f), -.35f, .35f); if (track != null) c = 0; var up = Mathf.Abs(transform.up.y); transform.localScale = new Vector3(1 + squash * .5f, 1 - squash * up, 1 + squash * .5f); Bend(c * .7f); return; }
        Bend(c); float want = card.wet ? 1 : 0; if (soak != want) { soak = Mathf.MoveTowards(soak, want, dt * 1.5f); var b = new MaterialPropertyBlock(); b.SetColor("_BaseColor", Color.Lerp(Color.white, new Color(.56f, .55f, .60f), soak)); GetComponent<Renderer>().SetPropertyBlock(b); }
    }

    // 들뜬 쪽을 말아 올림
    void Bend(float c)
    {
        var d = transform.parent == stage ? Quaternion.Inverse(transform.localRotation) * lift : Vector3.forward; d.y = 0; d.Normalize(); if (fat == card.Fat && Mathf.Abs(c - shown) < .00004f && (d - shownDir).sqrMagnitude < 1e-4f) return; shown = c; shownDir = d; float s = transform.up.y >= 0 ? c : -c, h = card.Half; if (fat != card.Fat) fat = card.Fat;
        for (int i = 0; i < src.Length; i++)
        {
            var p = src[i]; p.y *= card.Rubber ? 1 : fat; float t = Mathf.Max(0, (p.x * d.x + p.z * d.z) / h * .8f + .2f); p.y += s * t * t; now[i] = p; float k = s * 1.6f * t / h; var n = nor[i]; nn[i] = new Vector3(n.x - d.x * k * n.y, n.y + k * (n.x * d.x + n.z * d.z), n.z - d.z * k * n.y);
        }
        mesh.vertices = now; mesh.normals = nn;
    }

    void OnDestroy() { Destroy(mesh); }
}
