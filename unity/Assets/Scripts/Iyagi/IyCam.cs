using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// 이야기 카메라. 말하는 애 얼굴이 보이고 아무것도 안 가리는 자리를 여럿 재서 고름. 지금 자리에서 보이면 안 옮김
// 한 화면을 오래 둠(2026-12-31 사용자: "장면도 너무 휙휙바뀌고"). 말하는 애가 화면 안에 있으면 옆모습이라도 그대로 두고, 바꿀 땐 길이 트였으면 끊지 않고 옮겨 감
// 셈으로 먼저 추리고, 좋은 것부터 작은 그림으로 진짜 찍어 봐서 얼굴이 나오는 걸로 정함(Choose)
[DefaultExecutionOrder(-10)]
public class IyCam : MonoBehaviour
{
    enum K { Free, Auto, One, Two, Many, Back, Fix } K kind = K.Free; readonly List<Baeu> who = new List<Baeu>(); FollowCam cam; Vector3 pos, look, want; float fov = 36, age, side = 1, push, check; Baeu said; float lost; readonly List<Baeu> spoke = new List<Baeu>();
    // 지금 화면이 보여 주려는 사람들
    public void Boryeo(List<Baeu> l) { if (kind == K.Free) return; foreach (var b in who) if (b) l.Add(b); if (l.Count == 0 && said) l.Add(said); }
    public bool Shooting => kind != K.Free; public bool Fixed => kind == K.Fix; public bool Manual => kind is not (K.Free or K.Auto); static readonly RaycastHit[] hits = new RaycastHit[16];

    public void Bind(FollowCam c) { cam = c; kind = K.Free; who.Clear(); spoke.Clear(); said = talker = null; }
    // 걷기로 넘어갈 때는 미끄러지지 않고 바로 끊음. 안 그러면 사람 머리를 뚫고 지나감. 등 뒤가 막혔으면 트인 쪽으로 조금 돌려서 시작
    float freed = -9; public void Free(float? yaw = null)
    {
        Shown(); kind = K.Free; if (!cam) return; cam.locked = false; cam.shooting = false; cam.still = false; if (yaw is float y) { cam.yaw = y; cam.pitch = 14; } if (cam.target && cam.enabled) { Roomy(); if (!Teuim(cam.transform.position, Quaternion.Euler(cam.pitch, cam.yaw, 0) * Vector3.back * 3 + cam.target.position + cam.aim)) cam.Jump(); } freed = Time.time;
    }
    // 카메라가 여기서 저기로 미끄러져 가도 벽이나 머리를 안 뚫나
    static bool Teuim(Vector3 a, Vector3 b) { float n = (b - a).magnitude; if (n < .05f) return true; if (n > 4.6f || Wall(a, b, .10f)) return false; for (float t = .15f; t < 1; t += .14f) { var p = Vector3.Lerp(a, b, t); if (Crowd(p, .40f)) return false; } return true; }
    // 화면 안에 있나. 고개가 어디를 보든 상관없음
    bool An(Baeu s, float edge = .86f) { if (!s || !s.isActiveAndEnabled) return false; var h = Head(s); var l = Quaternion.Inverse(Quaternion.LookRotation(want - pos)) * (h - pos); if (l.z < .4f) return false; float t = Mathf.Tan(fov * .5f * Mathf.Deg2Rad); return Mathf.Abs(l.y / l.z / t) < edge && Mathf.Abs(l.x / l.z / t / 1.78f) < edge && !Hid(pos, s); }
    float Deung(Baeu s) { var c = pos - Head(s); c.y = 0; return Vector3.Dot(Fore(s), c.normalized); }      // 얼굴이 이쪽이면 1, 등이면 -1
    bool Dwae(Baeu s) => An(s) && (age < 3.5f || Deung(s) > -.30f);
    void Roomy()
    {
        var from = cam.target.position + cam.aim; float best = -9, by = cam.yaw; foreach (float a in new[] { 0f, 22, -22, 44, -44, 66, -66, 90, -90, 120, -120 }) { var back = Quaternion.Euler(cam.pitch, cam.yaw + a, 0) * Vector3.back; float far = 2.6f; int k = Physics.SphereCastNonAlloc(from, .14f, back, hits, far, ~(1 << 2 | 1 << 4 | 1 << 5), QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) if (hits[i].distance > .01f && !hits[i].collider.GetComponentInParent<FolkAnim>()) far = Mathf.Min(far, hits[i].distance); far = Nunal.Far(from, back, far); bool head = Crowd(from + back * far, .85f) || Crowd(from + back * (far - .6f), .6f); float s = far - Mathf.Abs(a) * .012f - (head ? 1.2f : 0);      // 남의 뒤통수 바로 뒤도 피함
            if (s > best + .01f) { best = s; by = cam.yaw + a; } if (a == 0 && far > 2.3f && !head) break; } cam.yaw = by;
    }
    // 막 풀려났으면 갈 데가 앞에 보이게
    public void Toward(Vector3 to) { if (kind != K.Free || !cam || Time.time - freed > .25f) return; var d = to - cam.target.position; if (new Vector2(d.x, d.z).sqrMagnitude < .3f) return; cam.yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; cam.pitch = 14; Roomy(); cam.Jump(); }
    public void Auto() { if (kind == K.Auto) return; kind = K.Auto; who.Clear(); said = null; }
    public void Hold() { if (kind == K.Free) { kind = K.Auto; who.Clear(); said = null; First(); } }
    void First() { var l = Near(Iyagi.me, null); if (l.Count > 0) Pick(l, l[0]); }

    // 가려졌나. 사람은 벽이 아님
    static bool Wall(Vector3 a, Vector3 b, float fat = .06f) { if (Nunal.Between(a, b)) return true; var d = b - a; float n = d.magnitude; int k = Physics.SphereCastNonAlloc(a, fat, d / n, hits, n - .12f, ~(1 << 2 | 1 << 4 | 1 << 5), QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) if (hits[i].distance > .01f && !hits[i].collider.GetComponentInParent<FolkAnim>()) return true; return false; }
    static bool Inside(Vector3 p) { if (Crowd(p, .46f)) return true; if (Iyagi.one.Where_ == "Jip" && (p.z < -4.26f || p.x > 2.10f)) return true;      // 집 창밖으로는 안 나감
        if (Nunal.Near(p)) return true; foreach (var c in Physics.OverlapSphere(p, .16f, ~(1 << 2 | 1 << 4 | 1 << 5), QueryTriggerInteraction.Ignore)) if (!c.GetComponentInParent<FolkAnim>()) return true; return false; }
    static bool Kkim(Vector3 p) { if (Crowd(p, .40f) || Nunal.Full(p)) return true; foreach (var c in Physics.OverlapSphere(p, .08f, ~(1 << 2 | 1 << 4 | 1 << 5), QueryTriggerInteraction.Ignore)) if (!c.GetComponentInParent<FolkAnim>()) return true; return false; }      // 비집고 들어갈 틈만 되나
    // 누구 머리가 카메라 코앞에 있나
    static bool Crowd(Vector3 p, float r) { foreach (var b in Iyagi.All) if (b && b.isActiveAndEnabled) { var d = Head(b) - p; if (d.sqrMagnitude < r * r) return true; d.y = 0; if (d.magnitude < r * .8f && p.y < Head(b).y + .1f && !b.Flat) return true; } return false; }
    static Vector3 Head(Baeu b) => b.head ? b.head.position + (b.Flat ? Vector3.zero : Vector3.up * .10f) : b.transform.position + Vector3.up;
    static Vector3 Fore(Baeu b) => b.Fore;

    static List<Baeu> Near(Baeu a, List<Baeu> also) { var l = new List<Baeu>(); if (!a) return l; l.Add(a); if (also != null) foreach (var b in also) if (b && b != a && b.isActiveAndEnabled && (b.transform.position - a.transform.position).sqrMagnitude < 14 && !l.Contains(b)) l.Add(b); if (l.Count < 2) { Baeu n = null; float best = 16; foreach (var b in Iyagi.All) { if (b == a || !b || !b.isActiveAndEnabled) continue; float d = (b.transform.position - a.transform.position).sqrMagnitude; if (d < best) { best = d; n = b; } } if (n) l.Add(n); } return l; }

    // 말 한마디. 지금 자리에서 얼굴이 안 보이면 자리를 옮김
    public void Line(Baeu s)
    {
        if (!s || kind == K.Free) return; talker = s; spoke.Remove(s); spoke.Insert(0, s); if (spoke.Count > 4) spoke.RemoveAt(4);
        if (Dwae(s)) { said = s; lost = 0; return; }
        if (kind is K.One or K.Two or K.Many && who.Contains(s)) { if (age < 2.2f) return; if (kind == K.One) One_(s); else { var k = kind; Pick(new List<Baeu>(who), s); kind = k; } return; }
        if (kind is K.One or K.Two or K.Many) { if (age < 1.6f) return; kind = K.Auto; }
        if (kind != K.Auto) return; said = s; lost = 0; Again(s);
    }
    Baeu talker; float turned; public static int bakkwim; void Again(Baeu s) { var l = Near(s, spoke); while (l.Count > 4) l.RemoveAt(l.Count - 1); lost = 0; Pick(l, s); }
    bool Sees(Baeu s, float least = -9)
    {
        var h = Head(s); var d = h - pos; var q = Quaternion.LookRotation(want - pos); var l = Quaternion.Inverse(q) * d; if (l.z < .4f) return false; float t = Mathf.Tan(fov * .5f * Mathf.Deg2Rad), y = l.y / l.z / t, x = l.x / l.z / t / 1.78f; if (Mathf.Abs(x) > .84f || Mathf.Abs(y) > .80f) return false; var c = -d; c.y = 0; return Vector3.Dot(Fore(s), c.normalized) > (least > -2 ? least : kind is K.Two or K.Many ? -.12f : .12f) && !Hid(pos, s) && !Crowd(pos, .42f);
    }
    // 다른 사람 몸에 가렸나
    static bool Hid(Vector3 from, Baeu s) { var h = Head(s) - from; float n = h.magnitude; foreach (var b in Iyagi.All) { if (b == s || !b || !b.isActiveAndEnabled) continue; var q = Head(b) - from; float k = Vector3.Dot(q, h / n); if (k < .05f || k > n - .15f) continue; var r = q - h / n * k; float side = new Vector2(r.x, r.z).magnitude; if (side < .21f && r.y > -.16f) return true; } return false; }

    // ── 고를 자리들 ──
    struct Cand { public float s, f; public Vector3 p, l; } static readonly List<Cand> pot = new List<Cand>();
    static float Size(List<Baeu> l, Vector3 mid) { float r = 0; foreach (var b in l) r = Mathf.Max(r, (Head(b) - mid).magnitude); return r; }
    void Pick(List<Baeu> l, Baeu star)
    {
        l.Remove(star); l.Insert(0, star); var mid = Vector3.zero; foreach (var b in l) mid += Head(b); mid /= l.Count; float r = Size(l, mid); float f = l.Count == 1 ? 32 : 36; var axis = l.Count > 1 ? Head(l[1]) - Head(l[0]) : Fore(l[0]); axis.y = 0; axis.Normalize(); bool first = who.Count == 0, even = kind is K.Two or K.Many; pot.Clear();      // 대본이 둘셋을 같이 잡은 건 한 명 등 뒤 말고 얼굴이 다 보이는 옆자리로
        int teun = 0; for (int beon = 0; beon < 2 && teun < 3; beon++, f = 52)      // 둘째 바퀴는 방이 꽉 차서 트인 자리가 없을 때. 바짝 붙어서 넓게 잡음. 안 그러면 벽 밖 자리를 고름
        foreach (float k in beon == 0 ? new[] { 1.4f, 1.15f, 1.75f, .95f } : new[] { .85f, .70f, .55f }) for (int a = 0; a < 24; a++) foreach (float up in new[] { .06f, .42f, .95f })
        {
            float d = Mathf.Max(1.25f, r * 1.25f + (l.Count == 1 ? 1.15f : 1.30f)) * k; var dir = Quaternion.Euler(0, a * 15, 0) * Vector3.forward; var p = mid + dir * d + Vector3.up * up; if (beon == 0 ? Inside(p) : Kkim(p)) continue; if (!Wall(p, Head(star))) teun++; else if (beon == 1) continue; float s = -Mathf.Abs(k - 1.4f) * .9f - (up > .9f ? 1.1f : up * .5f); var q = Quaternion.LookRotation(mid - p); float t = Mathf.Tan(f * .5f * Mathf.Deg2Rad);
            foreach (var b in l) { var h = Head(b); var to = p - h; to.y = 0; float face = Vector3.Dot(Fore(b), to.normalized), w = b == star ? 1.9f : 1.0f; s += even ? (b == star ? 1.7f : 1.4f) * (1 - 1.3f * Mathf.Pow(Mathf.Max(0, .35f - face), 1.5f)) : w * Mathf.Clamp(face, -.5f, .82f); if (Wall(p, h)) s -= b == star ? 2.6f : 1.0f; if (Hid(p, b)) s -= b == star ? 2.6f : .8f; var v = Quaternion.Inverse(q) * (h - p); if (v.z < .3f || Mathf.Abs(v.x / v.z / t / 1.78f) > .80f || Mathf.Abs(v.y / v.z / t) > .74f) s -= b == star ? 3 : 1.2f; }
            float zs = (Quaternion.Inverse(q) * (Head(star) - p)).z; foreach (var b in Iyagi.All) { if (b == star || !b || !b.isActiveAndEnabled) continue; var h = Head(b); var v = Quaternion.Inverse(q) * (h - p); if (v.z < .25f || v.z > zs * .82f || v.z > 2.2f) continue; var to = p - h; to.y = 0; float x = Mathf.Abs(v.x / v.z / t / 1.78f); if (x < .74f && Vector3.Dot(Fore(b), to.normalized) < .15f) s -= 1.5f * (1 - x) * Mathf.Clamp01((2.3f - v.z) / 1.1f); }
            float sd = Vector3.Cross(axis, dir).y; if (!first && Mathf.Sign(sd) != side) s -= .8f; if (!first) s -= Mathf.Min(1, (p - pos).magnitude * .22f); pot.Add(new Cand { s = s, p = p, l = mid + Vector3.up * .05f, f = f });
        }
        var c = Choose(l); var bd = c.p - mid; side = Mathf.Sign(Vector3.Cross(axis, bd).y); if (side == 0) side = 1; who.Clear(); who.AddRange(l); Set(c.p, c.l, c.f, true); push = 0;
    }
    // 카메라가 머릿속에 들어가는 자리에서는 그 사람을 안 그림. 다음 컷으로 넘어가면 저절로 풀림
    static readonly List<Renderer> gone = new List<Renderer>(); static void Shown() { foreach (var r in gone) if (r) r.forceRenderingOff = false; gone.Clear(); }
    public void Garim(Baeu b) { if (!b) return; foreach (var r in b.GetComponentsInChildren<Renderer>()) if (r.enabled && !r.forceRenderingOff) { r.forceRenderingOff = true; gone.Add(r); } }
    Vector3 gP; Quaternion gQ; float gF, gT; const float Mikk = 1.15f;
    public bool ttak;      // 이번만 안 미끄러지고 딱 바꿈. 대본의 @컷 끝에 "딱"
    void Set(Vector3 p, Vector3 l, float f, bool cut)
    {
        Shown(); var q = Quaternion.LookRotation(l - p); bool shot = cam && cam.shooting; var from = cam ? cam.transform : null; bool slide = cut && !ttak && from && !Iyagi.one.ui.Black && Teuim(from.position, p) && Quaternion.Angle(from.rotation, q) < 75; gT = 0; ttak = false; if (slide) { gP = from.position; gQ = from.rotation; gF = cam.GetComponent<Camera>().fieldOfView; gT = Mikk; }
        bakkwim++; pos = p; look = want = l; fov = f; age = 0; check = .5f; if (cam) { Send(); if (cut) cam.Cut(); }
    }

    // ── 진짜로 보이나 ── 사람마다 한 가지 색으로 칠해서 작게 찍고, 얼굴 자리에 그 색이 얼마나 있나 봄
    const int PW = 96, PH = 54; static Camera probe; static RenderTexture prt; static Texture2D ptx; static Material[] dye; public static int bad, shots; static readonly List<(Renderer, Material[], MaterialPropertyBlock)> kept = new List<(Renderer, Material[], MaterialPropertyBlock)>();
    static bool Ready_()
    {
        if (probe) return true; if (dye == null) { var a = Resources.Load<Material>("Baeu/code"); if (!a) return false; dye = new Material[4]; var c = new[] { new Color(1, 0, 1), new Color(0, 1, 0), new Color(0, 1, 1), new Color(1, 1, 0) }; for (int i = 0; i < 4; i++) { dye[i] = new Material(a); dye[i].SetColor("_BaseColor", c[i]); } prt = new RenderTexture(PW, PH, 24, RenderTextureFormat.ARGB32); ptx = new Texture2D(PW, PH, TextureFormat.RGBA32, false); }
        probe = new GameObject("재는 카메라").AddComponent<Camera>(); DontDestroyOnLoad(probe.gameObject); probe.enabled = false; probe.targetTexture = prt; probe.aspect = 16f / 9; probe.clearFlags = CameraClearFlags.SolidColor; probe.backgroundColor = Color.blue; probe.cullingMask = ~(1 << 5); probe.allowMSAA = false; probe.allowHDR = false; var d = probe.GetUniversalAdditionalCameraData(); d.renderPostProcessing = false; d.renderShadows = false; d.antialiasing = AntialiasingMode.None; return true;
    }
    static void Dye(List<Baeu> l) { kept.Clear(); foreach (var b in Iyagi.All) { if (!b || !b.isActiveAndEnabled) continue; int i = l.IndexOf(b); var m = dye[i < 0 || i > 2 ? 3 : i]; foreach (var r in b.GetComponentsInChildren<Renderer>()) { var o = r.sharedMaterials; var n = new Material[o.Length]; for (int k = 0; k < n.Length; k++) n[k] = m; MaterialPropertyBlock w = null; if (r.HasPropertyBlock()) { w = new MaterialPropertyBlock(); r.GetPropertyBlock(w); r.SetPropertyBlock(null); } kept.Add((r, o, w)); r.sharedMaterials = n; } } }      // 갈아입힌 옷 그림이 남아 있으면 칠한 색이 안 나와서 못 잼
    static void Undye() { foreach (var (r, o, w) in kept) if (r) { r.sharedMaterials = o; if (w != null) r.SetPropertyBlock(w); } kept.Clear(); }
    static void Shoot(Vector3 p, Quaternion q, float f, float far) { shots++; probe.transform.SetPositionAndRotation(p, q); probe.fieldOfView = f; probe.nearClipPlane = .05f; probe.farClipPlane = far; bool fog = RenderSettings.fog; RenderSettings.fog = false; probe.Render(); RenderSettings.fog = fog; var was = RenderTexture.active; RenderTexture.active = prt; ptx.ReadPixels(new Rect(0, 0, PW, PH), 0, 0, false); RenderTexture.active = was; }
    static int Code(Color32 c) => c.r > 200 && c.b > 200 && c.g < 50 ? 0 : c.g > 200 && c.r < 50 && c.b < 50 ? 1 : c.g > 200 && c.b > 200 && c.r < 50 ? 2 : c.r > 200 && c.g > 200 && c.b < 50 ? 3 : -1;
    // star는 첫 사람 얼굴이 보이는 몫, shut은 코앞에서 화면을 막은 몫
    static float Rate(List<Baeu> l, Vector3 p, Quaternion q, float f, out float star, out float shut)
    {
        Shoot(p, q, f, 40); star = shut = 0; float sum = 0, t = Mathf.Tan(f * .5f * Mathf.Deg2Rad), dist = 2; int others = 0; var px = ptx.GetRawTextureData<Color32>(); int over = 0; for (int i = 0; i < px.Length; i++) if (Code(px[i]) == 3) over++;
        for (int i = 0; i < l.Count && i < 3; i++)
        {
            var v = Quaternion.Inverse(q) * (Head(l[i]) - p); float k = 0; if (v.z > .25f) { float cx = (v.x / v.z / t / 1.7778f * .5f + .5f) * PW, cy = (v.y / v.z / t * .5f + .5f) * PH, r = Mathf.Max(1.5f, .115f / v.z / t * .5f * PH); int all = 0, on = 0; for (int y = Mathf.FloorToInt(cy - r); y <= cy + r; y++) for (int x = Mathf.FloorToInt(cx - r); x <= cx + r; x++) { float dx = x + .5f - cx, dy = y + .5f - cy; if (dx * dx + dy * dy > r * r) continue; all++; if (x >= 0 && y >= 0 && x < PW && y < PH && Code(px[y * PW + x]) == i) on++; } k = all > 0 ? on / (float)all : 0; }
            if (i == 0) { star = k; dist = Mathf.Max(.8f, v.z); } else { sum += k; others++; }
        }
        Shoot(p, q, f, dist * .55f); px = ptx.GetRawTextureData<Color32>(); int near = 0; for (int i = 0; i < px.Length; i++) if (!(px[i].b > 240 && px[i].r < 12 && px[i].g < 12)) near++; shut = near / (float)px.Length;
        return 3.4f * star + (others > 0 ? 1.0f * sum / others : 0) - Mathf.Max(0, shut - .16f) * 7 - Mathf.Max(0, over / (float)px.Length - .22f) * 3 - (star < .5f ? 5 : 0);
    }
    static readonly List<Vector3> tried = new List<Vector3>();
    Cand Choose(List<Baeu> l)
    {
        if (pot.Exists(c => !Wall(c.p, Head(l[0])))) pot.RemoveAll(c => Wall(c.p, Head(l[0]))); if (pot.Count == 0) { var h = Head(l[0]); return new Cand { p = h + Fore(l[0]) * 1.2f, l = h, f = 34 }; } pot.Sort((a, b) => b.s.CompareTo(a.s)); if (!Ready_()) return pot[0]; Dye(l); Cand best = pot[0]; float top = -99, star = 0; tried.Clear();
        foreach (var c in pot) { if (tried.Count >= 16) break; bool same = false; foreach (var t in tried) if ((t - c.p).sqrMagnitude < .12f) { same = true; break; } if (same) continue; tried.Add(c.p); float s = c.s + Rate(l, c.p, Quaternion.LookRotation(c.l - c.p), c.f, out float see, out float shut); if (s > top) { top = s; best = c; star = see; } if (see > .80f && shut < .16f) break; }
        Undye(); if (star < .5f) { bad++; Iyagi.Note($"얼굴 가림 {l[0].who} {star:0.00} {Iyagi.one.Where}"); } return best;
    }
    // 지금 이 자리에서 보이나
    float Now(Baeu b) { if (!Ready_()) return 1; var l = new List<Baeu> { b }; Dye(l); Rate(l, pos, Quaternion.LookRotation(look - pos), fov, out float see, out _); Undye(); return see; }

    // 앞에 뭐가 있어서 몸이 안 보이나. 등을 돌린 것은 가린 게 아님
    bool Mitgarim(Baeu b) => Wall(pos, Head(b)) || Hid(pos, b) || Deung(b) > .2f && Now(b) < .28f;

    // ── 대본에서 고른 자리 ──
    public void One(Baeu b) { if (Shooting && b && age < 3.2f && An(b, .7f) && !Iyagi.one.ui.Black && kind != K.Fix) return; One_(b); }
    void One_(Baeu b)
    {
        var h = Head(b); var f = Fore(b); pot.Clear(); var other = Iyagi.me && b != Iyagi.me ? (Head(Iyagi.me) - h).normalized : f; float d = b.big ? 1.45f : 1.28f; bool flat = b.Flat, up_ = b.transform.up.y < .5f;
        foreach (float a in new[] { 22f, -22f, 36f, -36f, 8f, -8f, 54f, -54f, 72f, -72f, 90, -90, 115, -115, 140, -140 }) foreach (float k in new[] { 1f, .84f, 1.2f, 1.5f }) foreach (float up in flat ? new[] { .10f, .40f, .80f } : new[] { -.02f, .34f })
        {
            var p = h + Quaternion.Euler(0, a, 0) * f * d * k + Vector3.up * up; float s = -Mathf.Abs(Mathf.Abs(a) - 24) * (up_ ? .002f : .018f) - Mathf.Abs(k - 1) - (up_ ? Mathf.Abs(up - .8f) * 2 : flat ? Mathf.Abs(up - .10f) : Mathf.Max(0, up) * 1.2f); if (Inside(p)) continue; if (Wall(p, h)) s -= 2; if (Hid(p, b)) s -= 2; if (Vector3.Dot(Quaternion.Euler(0, a, 0) * f, other) > .90f) s -= .3f; pot.Add(new Cand { s = s, p = p, l = h + Vector3.up * (flat ? 0 : .06f), f = 31 });
        }
        var l = new List<Baeu> { b }; var c = Choose(l); kind = K.One; who.Clear(); who.Add(b); push = .028f; Set(c.p, c.l, c.f, true);
    }
    public void Of(params Baeu[] l)
    {
        var a = new List<Baeu>(); foreach (var b in l) if (b) a.Add(b); if (a.Count == 0) return; if (a.Count == 1) { One(a[0]); return; } if (kind is K.Auto or K.Two or K.Many && !Iyagi.one.ui.Black && a.TrueForAll(b => An(b, .8f))) { kind = a.Count == 2 ? K.Two : K.Many; return; } kind = a.Count == 2 ? K.Two : K.Many; who.Clear(); Pick(a, a[0]); push = .012f;
    }
    public void Back() { var m = Iyagi.me; if (!m) return; var h = Head(m); var f = Fore(m); kind = K.Back; who.Clear(); push = 0; float d = 1.75f; while (d > .7f && Wall(h, h - f * d + Vector3.up * .30f)) d -= .15f; Set(h - f * d + Vector3.up * .30f + Vector3.Cross(Vector3.up, f) * .34f, h + f * 3 - Vector3.up * .25f, 40, true); }
    public void Fix(Vector3 p, Vector3 l, float f) { kind = K.Fix; who.Clear(); push = .010f; Set(p, l, f, true); }
    // 못 박은 카메라에서 보는 데만 살살 옮기기, 툭 흔들기
    // 끊지 않고 자리를 옮김. 내 눈으로 볼 때 몸을 기울이는 것
    public void Slide(Vector3 p, Vector3 l) { if (kind == K.Fix) { pos = p; look = want = l; push = 0; } }
    public void Tilt(Vector3 l) { if (kind == K.Fix) look = Vector3.Lerp(look, l, 1 - Mathf.Exp(-3.5f * Time.deltaTime)); }
    float bump; public void Bump(float k) => bump = k;
    public void End() { kind = K.Auto; who.Clear(); said = null; if (spoke.Count > 0 && spoke[0]) Line(spoke[0]); else First(); }

    void Send() { if (!cam) return; var q = Quaternion.LookRotation(look - pos); if (gT > 0) { gT -= Time.deltaTime; float u = Mathf.SmoothStep(0, 1, 1 - gT / Mikk); cam.shot = new Pose(Vector3.Lerp(gP, pos, u), Quaternion.Slerp(gQ, q, u)); cam.shotFov = Mathf.Lerp(gF, fov, u); cam.shooting = cam.locked = true; return; } bump = Mathf.MoveTowards(bump, 0, Time.deltaTime * .5f); cam.shot = new Pose(pos + q * new Vector3(0, bump * Mathf.Sin(age * 60), Mathf.Min(age * push, .20f)), q); cam.shotFov = fov; cam.shooting = true; cam.locked = true; }
    // 혼자 잡힌 애가 걸어가면 카메라도 같이 감. 안 그러면 얼굴이 카메라를 뚫음
    Vector3 trail; Baeu trailOf; void Trail() { var b = kind == K.One && who.Count > 0 ? who[0] : null; if (b && trailOf == b && b.Going) { var m = b.transform.position - trail; m.y = 0; if (m.sqrMagnitude is > 1e-9f and < .04f && !Wall(Head(b), pos + m)) { pos += m; look += m; want += m; } } trailOf = b; if (b) trail = b.transform.position; }
    void LateUpdate()
    {
        if (kind == K.Free || !cam || Iyagi.game) return; float dt = Time.deltaTime; age += dt; Trail(); if (kind is K.One or K.Two or K.Many or K.Auto && age > .35f && Crowd(pos, .44f)) check = 0; if (kind == K.Auto && said && said.isActiveAndEnabled && age > 3) { lost = Dwae(said) ? 0 : lost + dt; if (lost > 1.3f) Again(said); }
        if (kind is K.Two or K.Many && talker && talker.isActiveAndEnabled && who.Contains(talker) && age > 3) { turned = Dwae(talker) ? 0 : turned + dt; if (turned > 1.3f) { turned = 0; var k = kind; Pick(new List<Baeu>(who), talker); kind = k; } } else turned = 0;
        if (kind is K.Auto or K.One or K.Two or K.Many && (check -= dt) < 0)
        {
            check = 2.4f; var s = kind == K.Auto && said && said.isActiveAndEnabled ? said : who.Count > 0 ? who[0] : null; if (!s && kind == K.Auto) s = Iyagi.me; if (s && s.isActiveAndEnabled && (Crowd(pos, .40f) || age > 1.5f && Mitgarim(s))) { if (kind == K.One) One_(s); else if (kind == K.Auto) Again(s); else { var a = new List<Baeu>(who); a.RemoveAll(b => !b || !b.isActiveAndEnabled); if (a.Count > 0) { var k = kind; Pick(a, a[0]); kind = k; } } }
        }
        if (who.Count > 1) who.RemoveAll(b => !b || b != said && said && (b.transform.position - said.transform.position).sqrMagnitude > 20); if (who.Count > 0) { var m = Vector3.zero; int n = 0; foreach (var b in who) if (b && b.isActiveAndEnabled) { m += Head(b); n++; } if (n > 0) { want = m / n + Vector3.up * (kind == K.One ? .06f : .05f); if ((want - look).magnitude > .05f) look = Vector3.Lerp(look, want, 1 - Mathf.Exp(-3.2f * dt)); } } Send();
    }
}
