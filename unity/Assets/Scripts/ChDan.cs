using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 은하아파트 단지에 있는 추억. 자리는 blender/danji.py 좌표
public static class ChDan
{
    public static readonly Vector3 DanJa = new Vector3(49.5f, 0, -5.1f);      // 바깥을 하나로 이은 맵(Maeul)에서 단지가 옮겨 앉은 만큼. 짜는 건 Editor/HapMaeul.cs
    public static Vector3 O; public static Vector3 V(float x, float y, float z = 0) => Ch.V(x, y, z) + O;
    public static Vector3 Ap(Vector3 b) => b - new Vector3(-O.x, -O.z, O.y);      // 블렌더 자리로 적은 것을 단지 안 자리로
    public static void Maeul(Toucher t) { O = DanJa; Lay(t); }
    public static void Lay(Toucher t)
    {
        Jeonhwa.Lay("Dan", t); Ch.Put<Bangbang>("방방 타기", V(-9.08f, -14.45f), V(-9.5f, -14.72f), .80f, .75f).face = 0;
        Ch.Put<Inra>("인라인 타기", V(6.4f, -10.3f), V(6.0f, -10.4f), .8f, .9f); Ch.Put<Kikbo>("현우 킥보드 타기", V(-2.75f, -14.35f), V(-2.5f, -13.75f), .75f, .80f); Ch.Put<Sodok>("소독차", V(17.4f, -8.4f), V(17.0f, -9.0f), .8f, .6f);
        foreach (float x in new[] { -9f, 9f }) { Ch.Put<Gyedan>("용수철 내려보내기", V(x + .50f, 2.30f, .18f), V(x + .50f, 2.05f, .18f), .85f, .9f).X = x; }
    }
    // 동네에서는 그 이름을 단 몸이 진짜 친구일 수 있음. 놀이기구가 끌고 가면 안 되니 없는 셈 침
    public static Acting Kid(string n)
    {
#if EOL && IYAGI
        if (Iyagi.dong) return null;
#endif
        foreach (var f in Object.FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) if (f.name == n) return f.GetComponent<Acting>(); return null; }
    public static bool racing;      // 바퀴 달린 것으로 달리는 중. 소독차가 안 들어옴
    public static readonly HashSet<Acting> taken = new HashSet<Acting>();      // 다른 데 불려 간 애
}

// ── 방방 ── 천이 제일 내려갔을 때 굴러야 높이 뜸. 떠 있을 때 W S로 돌고, 발로 떨어지게 제때 폄. 친구가 구른 다음에 바로 밟으면 뻥튀기
public class Bangbang : Ch
{
    new static Vector3 V(float x, float y, float z = 0) => ChDan.V(x, y, z);
    const float HW = 1.36f, HD = 1.06f, Top = .645f; const int NX = 31, NZ = 25; Transform root; Mesh cloth; Vector3[] v0, v1; Vector3 BC; AudioSource spring; Transform clock; bool on; Coroutine pal_;
    class Jump { public Acting me; public FolkAnim b; public Transform T; public float x, z, y, v, flip, av, yaw, cen = .6f, side, fall, still, peak, was; public bool air, used, early, ok = true; public int turns, dir = 1; public float boost, land, ace; }
    readonly Jump[] js = new Jump[2]; readonly float[] rip = new float[2], ripT = new float[2]; readonly Vector2[] ripP = new Vector2[2];

    void Start()
    {
        BC = V(-9.5f, -12.5f); root = Chu("bang"); root.SetParent(transform, true); root.SetPositionAndRotation(BC, Quaternion.identity); { var f = root.GetComponent<MeshFilter>(); var m = root.localToWorldMatrix; var g0 = f.sharedMesh; bool Flag(Vector3 q) => q.y > 2.075f && q.z > 1.1f; f.sharedMesh = Stuff.Cut(g0, p => { var q = m.MultiplyPoint3x4(p) - BC; return !Flag(q) && !(Mathf.Abs(q.x) < .08f && q.z > 1.1f && q.z < 1.3f && q.y < 2.02f && (q.y > .676f || q.y < .55f)); }); var fl = Instantiate(root.gameObject, root.parent); fl.name = "천 간판"; fl.transform.position = BC + Vector3.back * 2.42f; fl.GetComponent<MeshFilter>().sharedMesh = Stuff.Cut(g0, p => Flag(m.MultiplyPoint3x4(p) - BC)); }      // 들어가는 데를 막던 가운데 기둥은 빼고, 줄무늬 천은 뒤로 돌림
        Wall(BC + Vector3.up * .6f, new Vector3(3.14f, 1.2f, 2.54f)); Wall(BC + new Vector3(0, .2f, 1.42f), new Vector3(.84f, .4f, .56f));
        // 까만 천. 밟는 대로 꺼지게 앞뒤 두 겹
        int n = NX * NZ; v0 = new Vector3[n]; v1 = new Vector3[n * 2]; var uv = new Vector2[n * 2]; for (int j = 0; j < NZ; j++) for (int i = 0; i < NX; i++) { v0[j * NX + i] = new Vector3(Mathf.Lerp(-HW, HW, i / (NX - 1f)), Top, Mathf.Lerp(-HD, HD, j / (NZ - 1f))); uv[j * NX + i] = uv[n + j * NX + i] = new Vector2(i, j) * .2f; } var tr = new List<int>(); for (int j = 0; j < NZ - 1; j++) for (int i = 0; i < NX - 1; i++) { int a = j * NX + i, b_ = a + 1, c = a + NX, d = c + 1; tr.AddRange(new[] { a, c, b_, b_, c, d, n + a, n + b_, n + c, n + b_, n + d, n + c }); }
        cloth = new Mesh { name = "방방 천" }; for (int i = 0; i < n; i++) v1[i] = v1[i + n] = v0[i]; cloth.vertices = v1; cloth.uv = uv; cloth.triangles = tr.ToArray(); cloth.RecalculateNormals(); var g = new GameObject("천"); g.transform.SetParent(transform, true); g.transform.SetPositionAndRotation(BC, Quaternion.identity); g.AddComponent<MeshFilter>().sharedMesh = cloth; g.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(new Color32(26, 26, 30, 255), .32f);
        // 돈 통이랑 때릉 시계, 종이 상자에 쓴 값
        Transform Box(Vector3 p, Vector3 s, Color32 c, float yaw = 0) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Destroy(q.GetComponent<Collider>()); q.SetParent(transform, true); q.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); q.localScale = s; q.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(c, .2f); return q; }
        var K = transform.position; Box(K + Vector3.up * .22f, new Vector3(.40f, .44f, .30f), new Color32(196, 60, 44, 255), 8); Box(K + Vector3.up * .445f, new Vector3(.42f, .02f, .32f), new Color32(170, 46, 36, 255), 8); Wall(K + Vector3.up * .3f, new Vector3(.40f, .6f, .30f), 8); var can = Lump(new Color32(214, 190, 96, 255), new Vector3(.11f, .065f, .11f), true, .7f, transform); can.position = K + new Vector3(-.09f, .52f, .02f); var hole = Lump(new Color32(20, 18, 16, 255), new Vector3(.096f, .002f, .096f), true, .1f, transform); hole.position = can.position + Vector3.up * .066f;
        clock = new GameObject("시계").transform; clock.SetParent(transform, true); clock.position = K + new Vector3(.10f, .525f, .02f); var body = Lump(new Color32(200, 52, 48, 255), new Vector3(.12f, .025f, .12f), true, .7f, clock); body.localRotation = Quaternion.Euler(90, 0, 0); var fc = Lump(new Color32(250, 248, 238, 255), new Vector3(.10f, .003f, .10f), true, .4f, clock); fc.localRotation = Quaternion.Euler(90, 0, 0); fc.localPosition = new Vector3(0, 0, .024f); foreach (int s in new[] { -1, 1 }) { var bl = Lump(new Color32(226, 214, 170, 255), new Vector3(.045f, .035f, .045f), false, .85f, clock); bl.localPosition = new Vector3(s * .034f, .066f, 0); var ft = Lump(new Color32(60, 58, 56, 255), new Vector3(.012f, .02f, .012f), true, .5f, clock); ft.localPosition = new Vector3(s * .036f, -.062f, 0); }
        for (int i = 0; i < 2; i++) { var h = Lump(new Color32(24, 24, 26, 255), new Vector3(.006f, i == 0 ? .034f : .024f, .003f), false, .3f, clock); h.localRotation = Quaternion.Euler(0, 0, i * 110); h.localPosition = new Vector3(0, 0, .029f) + h.localRotation * Vector3.up * .014f; }
        var sign = Box(BC + new Vector3(-1.86f, .27f, 1.02f), new Vector3(.62f, .52f, .012f), new Color32(202, 164, 112, 255)); sign.rotation = Quaternion.Euler(-12, 0, 0); void Txt(string s, float y, float size, Color c) { var x = new GameObject("글씨").AddComponent<TMPro.TextMeshPro>(); x.font = Chueok.boy.talk.font; x.text = s; x.fontSize = size; x.color = c; x.alignment = TMPro.TextAlignmentOptions.Center; x.rectTransform.sizeDelta = new Vector2(.7f, .2f); x.transform.SetParent(transform, true); x.transform.rotation = sign.rotation * Quaternion.Euler(0, 180, 0); x.transform.position = sign.position + sign.rotation * new Vector3(0, y, .009f); } Txt("방방", .13f, 1.7f, new Color(.72f, .12f, .10f)); Txt("한 번 100원", -.02f, .85f, new Color(.10f, .12f, .20f)); Txt("신발 벗고 타기", -.15f, .62f, new Color(.10f, .12f, .20f));
        for (int i = 0; i < 2; i++) { var q = Chu("shoe", transform); q.SetPositionAndRotation(BC + new Vector3(.66f + i * .13f, .002f, 1.62f), Quaternion.Euler(0, 172 + i * 14, 0)); }
        spring = Loop(Sfx.New("방방 용수철", .9f, (x, r) => (Sin(212, x) * .10f + Sin(431, x) * .06f + Sin(967, x) * .02f) * (.5f + .5f * Sin(11, x)))); spring.volume = 0;
    }

    static float Tent(float px, float pz, float x, float z) { float a = x < px ? (x + HW) / Mathf.Max(.05f, px + HW) : (HW - x) / Mathf.Max(.05f, HW - px), b = z < pz ? (z + HD) / Mathf.Max(.05f, pz + HD) : (HD - z) / Mathf.Max(.05f, HD - pz); float m = Mathf.Clamp01(a) * Mathf.Clamp01(b); return m * Mathf.Sqrt(m); }
    void LateUpdate()
    {
        bool any = on || rip[0] > .002f || rip[1] > .002f; if (!any) return; float dt_ = Time.deltaTime; for (int k = 0; k < 2; k++) { var j = js[k]; float dep = j == null || !j.ok ? 0 : Mathf.Max(0, -j.y); if (dep > .01f) { rip[k] = dep; ripT[k] = 0; ripP[k] = new Vector2(j.x, j.z); } else { ripT[k] += dt_; rip[k] *= Mathf.Exp(-3.4f * dt_); } }
        float a0 = Amp(0), a1 = Amp(1); float Amp(int k) => ripT[k] == 0 ? rip[k] : rip[k] * Mathf.Cos(ripT[k] * 26) * .55f; int n = v0.Length; for (int i = 0; i < n; i++) { var p = v0[i]; float d0 = Mathf.Abs(a0) > .002f ? a0 * Tent(ripP[0].x, ripP[0].y, p.x, p.z) : 0, d1 = Mathf.Abs(a1) > .002f ? a1 * Tent(ripP[1].x, ripP[1].y, p.x, p.z) : 0; float d = Mathf.Abs(d0) > Mathf.Abs(d1) ? d0 : d1; p.y -= Mathf.Min(d, .60f); v1[i] = p; p.y -= .006f; v1[i + n] = p; } cloth.vertices = v1; cloth.RecalculateNormals(); cloth.RecalculateBounds();
    }

    static readonly Acting.Pose Rise = new Acting.Pose().Hip(0, 0, 0, -2).Back(-4, 0, 0, -4, 0, 0).Head(-6).Hand(.27f, 1.10f, .10f, -.27f, 1.10f, .10f).Elbow(.5f, .5f, .5f, .5f).Foot(.01f, .02f, .02f, -.01f, .03f, -.03f).Tip(30, 30),
        Sink = new Acting.Pose().Hip(0, -.05f, 0, 8).Back(4, 0, 0, 4, 0, 0).Head(6).Hand(.34f, .82f, .06f, -.34f, .82f, .06f).Elbow(.6f, .6f, .6f, .6f).Foot(.03f, .05f, .03f, -.03f, .05f, .01f).Tip(10, 10, 6, -6),
        Squash = new Acting.Pose().Hip(0, -.17f, -.05f, 24).Back(12, 0, 0, 8, 0, 0).Head(-10).Hand(.26f, .44f, -.10f, -.26f, .44f, -.10f).Elbow(.8f, .8f, .4f, .4f).Foot(.05f, 0, .03f, -.05f, 0, .01f).Tip(0, 0, 10, -10),
        Tuck = new Acting.Pose().Hip(0, .06f, 0, 14).Back(24, 0, 0, 22, 0, 0).Head(26).Hand(.12f, .56f, .27f, -.12f, .56f, .27f).Elbow(1.2f, 1.2f, .5f, .5f).Foot(.02f, .40f, .17f, -.02f, .40f, .17f).Tip(24, 24),
        Splat = new Acting.Pose().Hip(0, 0, 0, 0).Back(-6, 0, 0, -6, 0, 0).Head(-10).Hand(.40f, .92f, .02f, -.40f, .98f, .02f).Elbow(.4f, .4f, .4f, .4f).Foot(.12f, .06f, .04f, -.12f, .04f, -.02f).Tip(24, 24, 20, -20),
        Star = new Acting.Pose().Hip(0, .03f, 0, 26).Back(6, 0, 0, 6, 0, 0).Head(-8).Hand(.40f, .62f, .30f, -.40f, .62f, .30f).Elbow(.3f, .3f, .4f, .4f).Foot(.30f, .44f, .22f, -.30f, .44f, .22f).Tip(-10, -10, 20, -20);
    void Put_(Jump j) { float cen = j.cen; var up = BC + new Vector3(-j.x, Top + j.y + cen, j.z); var r = Quaternion.Euler(0, j.yaw, 0) * Quaternion.Euler(j.flip, 0, 0); j.T.SetPositionAndRotation(up - r * new Vector3(0, .6f, 0), r); }
    static AudioClip Boing => Sfx.New("방방 팅", .42f, (x, r) => { float f = 128 + 46 * Mathf.Exp(-x * 9); return (Sin(f, x) * .62f + Sin(f * 2.76f, x) * .16f * Mathf.Exp(-x * 12) + Sin(f * 5.4f, x) * .07f * Mathf.Exp(-x * 20)) * Mathf.Exp(-x * 8.5f) + Rnd(r) * .10f * Mathf.Exp(-x * 60); });

    // 한 사람 몫. 천은 용수철이고, 누른 때가 바닥에 가까울수록 세게 밀림
    void Step_(Jump j, Jump o, float dt, bool push, float spin, float lean, bool star, bool boy) { int n = Mathf.Clamp(Mathf.CeilToInt(dt / .008f), 1, 16); for (int i = 0; i < n; i++) Sub(j, o, dt / n, push && i == 0, spin, lean, star, boy); }      // 화면이 느려도 똑같이 튀게 잘게 나눔
    void Sub(Jump j, Jump o, float dt, bool push, float spin, float lean, bool star, bool boy)
    {
        float low = o != null && o.ok ? -Mathf.Max(0, -o.y) * Tent(o.x, o.z, j.x, j.z) : 0, pen = low - j.y; j.v -= 9.8f * dt; j.was = j.y;
        if (pen > 0)
        {
            if (j.air) { j.air = false; j.land = Time.time; j.used = j.early; if (j.early) j.boost = .22f; j.early = false; Down(j, boy); } j.v += (158 * pen - (j.fall > 0 ? 5.5f : 1.55f) * j.v) * dt; j.still = Mathf.Abs(j.v) < .5f ? j.still + dt : 0; if (j.still > .12f) j.used = false; if (push && !j.used && j.fall <= 0) { j.used = true; j.still = 0; float q = j.ace > 0 ? j.ace : Mathf.Clamp01(1 - Mathf.Abs(j.v) / 3.2f) * Mathf.Clamp01(pen / .14f); j.boost += .30f + 1.0f * q; if (o != null && o.ok && Mathf.Abs(o.land - j.land) < .16f && q > .35f) { j.boost += .55f; if (boy && Time.time > popped) { popped = Time.time + 9; Say("뻥튀기!", "현우야, 또 해 줘!"); } } if (boy && q > .7f) Snd(Boing, .25f, 1.5f); }
            if (j.v >= 0 && j.boost > 0 && pen < .12f) { j.v += j.boost; j.boost = 0; } j.v = Mathf.Min(j.v, 5.25f); j.flip = Mathf.MoveTowardsAngle(j.flip, 0, dt * (j.fall > 0 ? 0 : 420)); j.cen = Mathf.MoveTowards(j.cen, j.fall > 0 ? .13f : .6f, dt * 5);
        }
        else
        {
            if (!j.air) { j.air = true; j.used = false; j.v = Mathf.Min(j.v + j.boost, 5.25f); j.boost = 0; j.peak = 0; j.turns = 0; j.side = 0; j.av = 0; if (j.v > 1.2f) { Snd(Boing, Mathf.Clamp(j.v * .13f, .1f, boy ? .7f : .35f), R(.96f, 1.05f) - j.v * .02f); j.me.Go(Rise, 4.2f); } }
            j.peak = Mathf.Max(j.peak, j.y); if (push && j.v < 0) j.early = true; if (j.fall <= 0) { if (spin != 0 && j.v > -2.4f || spin != 0 && Mathf.Abs(j.av) > 10) { j.dir = spin > 0 ? 1 : -1; j.av = Mathf.MoveTowards(j.av, spin * 640, dt * 4600); j.me.Go(Tuck, 6); } else if (Mathf.Abs(j.av) > 1) { j.av = Mathf.MoveTowards(j.av, Mathf.Sign(j.av) * 55, dt * 5200); j.me.Go(Sink, 5); } else if (star) j.me.Go(Star, 6); else if (j.v < -.3f) j.me.Go(Sink, 3); j.flip += j.av * dt; j.side += j.av * dt; j.x += j.av / 640 * .30f * dt * (Mathf.DeltaAngle(j.yaw, 270) == 0 ? 1 : -1); }
        }
        j.x += lean * dt * (j.air ? .75f : .3f); j.x = Mathf.Lerp(j.x, j.x * .9f, dt); j.y += j.v * dt; if (j.y < -.56f) { j.y = -.56f; j.v = Mathf.Max(0, j.v); }
        if (j.fall > 0) { j.fall -= dt; if (j.fall <= 0) { j.me.Go(Squash, 3); j.used = false; } else if (j.fall < .45f) { j.cen = Mathf.MoveTowards(j.cen, .6f, dt * 1.6f); j.flip = Mathf.MoveTowardsAngle(j.flip, 0, dt * 260); j.me.Go(Squash, 3); } }
        if (!j.air && j.fall <= 0 && pen > .05f) j.me.Go(Squash, 5);
    }
    int spun, best; float high, popped; bool told;
    void Down(Jump j, bool boy)
    {
        if (j.fall > 0) return; float off = Mathf.DeltaAngle(j.flip, 0); int n = Mathf.RoundToInt(Mathf.Abs(j.side) / 360); bool edge = Mathf.Abs(j.x) > HW - .13f; if (j.v < -1.5f) Snd("teok", Mathf.Clamp(-j.v * .09f, .05f, .4f), .55f);
        if (Mathf.Abs(off) > 48 || edge) { j.fall = 1.35f; j.v *= .45f; j.av = j.boost = 0; j.flip = edge && Mathf.Abs(off) <= 48 ? 78 * j.dir : off < 0 ? 84 : -84; j.me.Go(Splat, 5); j.me.Kick(12, 90); Snd("kung", .35f, 1.3f); if (boy) { if (edge) { Say("아야, 스프링에 발 꼈어!"); t.talk.Hint("A D", "옆으로 가기", "W S", "돌기", "E", "내려가기"); j.x = Mathf.Sign(j.x) * (HW - .35f); } else Say("으악!", "아, 코 박았어."); var o = js[1]; if (o != null && o.ok && Random.value < .7f) StartCoroutine(Later(.7f, o.b, "머리로 떨어지면 키 안 큰대.", "고개를 먼저 숙여야 되는데.")); } return; }
        j.av = 0; if (n > 0) { bool clean = Mathf.Abs(off) < 18; if (boy) { spun += n; best = Mathf.Max(best, n); Snd("ting", .35f, clean ? 1.5f : 1.1f); if (n > 1) Say("두 바퀴!"); else if (!told || spun % 3 == 0) { told = true; Say($"{spun}바퀴!"); } var o = js[1]; if (n > 1 && o != null && o.ok) StartCoroutine(Later(.6f, o.b, "두 바퀴는 원래 안 되는 건데.", "방금 두 바퀴 맞지? 내가 셌어.")); } if (clean) j.boost += .40f; }
    }
    IEnumerator Later(float s, FolkAnim f, params string[] w) { yield return W(s); if (f) Tell(f, w); }

    // 계단 두 칸 밟고 올라감. 내려올 땐 거꾸로
    static readonly Vector3[] Way_ = { new Vector3(0, .22f, 1.53f), new Vector3(0, .42f, 1.26f) };
    IEnumerator Climb(Acting a, float x, float z)
    {
        var T_ = a.transform; var pts = new[] { BC + Way_[0], BC + Way_[1], BC + new Vector3(-x * .3f, Top, .80f), BC + new Vector3(-x, Top, z) }; foreach (var p in pts) { var s = T_.position; var d = p - s; d.y = 0; var r0 = T_.rotation; var r1 = d.sqrMagnitude > .001f ? Quaternion.LookRotation(d) : r0; float len = p == pts[3] ? .34f : .26f; a.Go(Dip, 5); for (float u = 0; u < 1; u += Time.deltaTime / len) { T_.position = Vector3.Lerp(s, p, Ease(u)) + Vector3.up * .10f * Mathf.Sin(u * Mathf.PI); T_.rotation = Quaternion.Slerp(r0, r1, u * 2); if (u > .3f) a.Go(Acting.Stand, 5); yield return null; } T_.position = p; Snd("tok", .25f, p.y > .6f ? .55f : .9f); }
    }
    IEnumerator Leave(Acting a, Vector3 to)
    {
        var T_ = a.transform; T_.rotation = Quaternion.Euler(0, T_.eulerAngles.y, 0); var pts = new[] { BC + new Vector3(0, Top, .80f), BC + Way_[1], BC + Way_[0], to }; foreach (var p in pts) { var s = T_.position; var d = p - s; d.y = 0; var r0 = T_.rotation; var r1 = Quaternion.LookRotation(d); a.Go(Dip, 5); for (float u = 0; u < 1; u += Time.deltaTime / .27f) { T_.position = Vector3.Lerp(s, p, Ease(u)) + Vector3.up * .08f * Mathf.Sin(u * Mathf.PI); T_.rotation = Quaternion.Slerp(r0, r1, u * 2); if (u > .3f) a.Go(Acting.Stand, 5); yield return null; } T_.position = p; Snd("tok", .25f, .8f); }
    }
    IEnumerator Buddy(Acting a)
    {
        ChDan.taken.Add(a); var home = a.transform.position; float hy = a.transform.eulerAngles.y; home.y = 0; Tell(a.folk, "둘이 타면 원래 더 높이 뛰는데.", "나 옆에서 조금만 뛰면 안 돼?"); yield return ChNol.Stroll(a, BC + new Vector3(0, 0, 2.25f), 180, 2.4f, 9); if (on) { yield return Climb(a, .72f, -.10f); var j = new Jump { me = a, b = a.folk, T = a.transform, x = .72f, z = -.10f, y = 0, v = 0, yaw = 90, ace = .62f }; a.hop = .012f; js[1] = j; float want = R(.45f, .8f), next = R(3, 6), tr = 0;
            while (on) { yield return null; float dt = Time.deltaTime; bool low = !j.air && !j.used; next -= dt; if (next < 0 && j.air && j.v > 1.5f && j.peak < .1f) { tr = 1; next = R(4, 8); want = R(.45f, .95f); } if (tr > 0 && (!j.air || Mathf.Abs(j.side) > 300)) tr = 0; Step_(j, js[0], dt, low && j.peak < want + .1f, tr > 0 && j.peak > .02f && want > .7f ? 1 : 0, (.78f - j.x) * 1.5f, tr > 0 && want <= .7f, false); Put_(j); }
            j.ok = false; a.hop = 0; j.flip = 0; j.cen = .6f; var q = a.transform; var p0 = q.position; for (float u = 0; u < 1; u += Time.deltaTime / .3f) { q.position = Vector3.Lerp(p0, BC + new Vector3(-j.x, Top, j.z), u); q.rotation = Quaternion.Euler(0, 90, 0); yield return null; } a.Go(Acting.Stand, 3); yield return W(2.4f); yield return Leave(a, BC + new Vector3(.2f, 0, 2.2f)); } js[1] = null; a.Off(); a.folk.speed = 0; yield return ChNol.Stroll(a, home, hy, 1.5f, 12); ChDan.taken.Remove(a);
    }

    float mouse_; protected override IEnumerator Do()
    {
        if (Purse.Won < 100) { Say("백 원 어디서 안 떨어지나."); yield return W(1); yield break; }
        // 백 원 넣기
        var can = transform.position + new Vector3(-.09f, .60f, .02f); T.rotation = Quaternion.LookRotation(new Vector3(can.x - T.position.x, 0, can.z - T.position.z)); me.Go(Acting.Pose.Mix(Acting.Stand, Acting.Lean, .25f), 3); var seon = T.position; var dal = can - T.forward * .33f; dal.y = seon.y; var coin = Lump(new Color32(206, 208, 206, 255), new Vector3(.024f, .001f, .024f), true, .9f); coin.position = me.Palm; yield return Over(.35f, u => { T.position = Vector3.Lerp(seon, dal, Ease(u));      // 깊이 숙이면 머리가 돈통에 박혀서, 팔이 닿는 데까지 다가가 살짝만 숙임
            me.reach = Vector3.Lerp(me.Palm, can + Vector3.up * .06f, Ease(u)); me.reachW = Ease(u); coin.position = me.Palm + Vector3.down * .02f; }); var c0 = coin.position; yield return Over(.14f, u => coin.position = Vector3.Lerp(c0, can + Vector3.down * .05f, u * u)); Destroy(coin.gameObject); Snd("tin", .4f, 1.6f); Purse.Money(-100); Dogam.Norida("방방", () => t && t.walk.busy); yield return Drop(.2f); me.Go(Acting.Stand, 4);
        mouse_ = 0; on = true; spun = best = 0; high = 0; told = false; js[0] = null; var kid = ChDan.Kid("hyun"); if (kid && !ChDan.taken.Contains(kid)) pal_ = StartCoroutine(Buddy(kid)); yield return Climb(me, -.55f, .05f);
        var eye = BC + new Vector3(.05f, 1.80f, 4.35f); void Cam(float y) { var a = BC + new Vector3(.02f, 1.20f + y * .72f, 0); var e = eye + Vector3.up * y * .18f; t.cam.shot = new Pose(e, Quaternion.LookRotation(a - e)); t.cam.shotFov = 38; t.cam.shooting = true; t.talk.low = true; } Cam(0);
        var j = new Jump { me = me, b = b, T = T, x = -.55f, z = .05f, yaw = 270 }; me.hop = .012f; js[0] = j; t.talk.Hint("Space", "발 구르기", "W S", "공중에서 돌기", "E", "내려가기"); Goal("방방", "바퀴", 5, 12, 20); float s = 0, cam = 0; bool rang = false; int trick = 0; bool flew = false, ready = false; j.v = 1.4f; j.y = .01f; spring.Play(); const float Len = 45;
        while (true)
        {
            yield return null; s += dt; bool push = Pad.Click, star = Pad.Hit && !Pad.Fire; float sp = Pad.Move.y > .3f ? 1 : Pad.Move.y < -.3f ? -1 : 0, ln = Pad.Move.x + Mathf.Clamp(mouse_ = Mathf.Clamp(mouse_ * Mathf.Exp(-6 * dt) + Pad.Stroke().x * 8, -1, 1), -1, 1);
            if (Robot) { push = !j.air && !j.used; j.ace = .9f; ln = Mathf.Clamp((-.5f - j.x) * 3, -1, 1); star = false; sp = 0; if (j.air && !flew) { trick++; ready = j.v > 3.3f; } flew = j.air; float need = Mathf.Abs(j.side); if (ready && j.air && trick % 3 != 0) { float turn = trick % 4 == 0 && need > 200 && j.v > .2f || need > 400 ? 683 : 325; sp = need < turn ? (j.av < -5 || j.av < 5 && trick % 2 == 0 ? -1 : 1) : 0; } else star = trick % 3 == 0 && j.air && j.y > .3f; }
            var o = js[1]; if (o != null && o.ok && o.x - j.x < .42f && j.x < o.x) { j.x = o.x - .42f; if (Random.value < dt * 1.5f) Tell(o.b, "야, 여기까지 내 자리야.", "너무 가까운데."); }
            Step_(j, o, dt, push, sp, ln, star, true); Put_(j); high = Mathf.Max(high, j.peak); if (j.peak > 1.15f && j.v < 0 && j.v > -.3f && Time.time > popped) { popped = Time.time + 9; Say("우와아!", "이층 베란다 보여!"); } cam = Mathf.Lerp(cam, Mathf.Max(0, j.y), dt * 5); Cam(cam); spring.volume = Mathf.Lerp(spring.volume, !j.air ? .22f * Mathf.Clamp01(-j.y * 3) : 0, dt * 18); spring.pitch = 1 - Mathf.Clamp(j.y, -.5f, 0) * .5f;
            if (!rang && s > Len) { rang = true; StartCoroutine(Ring()); Say("아, 벌써?", "아직 몇 번 안 뛰었는데."); } if (rang && s > Len + 1 && !j.air && j.fall <= 0 || s > 1 && (Pad.Use || Pad.Back) && j.fall <= 0) break; if (Robot && s > 26) { s = Mathf.Max(s, Len); }
        }
        // 잦아들 때까지 출렁
        for (float q = 0; q < .8f; q += dt) { yield return null; j.v *= Mathf.Exp(-5 * dt); Step_(j, js[1], dt, false, 0, 0, false, false); Put_(j); } spring.Stop(); on = false; j.ok = false; js[0] = null; me.hop = 0; Upright(); me.Go(Acting.Stand, 3); T.position = BC + new Vector3(-j.x, Top - .02f, j.z); yield return W(.15f); if (spun > 0) Beat("방방", spun, false, "바퀴", 5, 12, 20); else Say("다음엔 한 바퀴 꼭 돈다."); var end = stand; yield return Leave(me, end); Unshot(); yield return W(.2f); if (Random.value < .5f) t.MeHan("땅이 왜 이렇게 딱딱하지."); me.Off();
    }
    IEnumerator Ring() { var clip = Sfx.New("때릉", .9f, (x, r) => (Sin(1960, x) * .3f + Sin(2540, x) * .2f + Sin(3310, x) * .1f) * (Mathf.Repeat(x * 19, 1) < .5f ? 1 : .35f) * .5f); var p = clock.position; Sfx.Play(t.ear, clip, .35f); for (float q = 0; q < .9f; q += Time.deltaTime) { clock.position = p + new Vector3(Mathf.Sin(q * 170), 0, 0) * .004f; clock.rotation = Quaternion.Euler(0, 0, Mathf.Sin(q * 150) * 5); yield return null; } clock.SetPositionAndRotation(p, Quaternion.identity); }
}

// ── 소독차 ── 단지에 가끔 들어와 주차장을 한 바퀴 돌고 나감. 연기 속에서 따라 뛰면 얼마나 버텼는지 셈
public class Sodok : Ch
{
    readonly List<Vector3> path = new List<Vector3>(); readonly List<float> len = new List<float>(); float total, s, v, at0, at1, next, honk, chase, dens, fog0, white, shout; Transform car, nozzle, cab; readonly Transform[] wh = new Transform[4]; ParticleSystem smoke; AudioSource mo, bu; bool run, yelled, blind; Color fogC; Vector3 lastBoy; ParticleSystem.Particle[] ps = new ParticleSystem.Particle[400];
    public override float Far(Vector3 who) => Robot ? base.Far(who) : 99;
    // 이야기에서 부를 때. 저절로는 안 오고, 따라 뛰는 애들이랑 말은 이야기 쪽에서 함
    public static bool hush; public bool Dala => run; public float S => s; public float In => at0; public float Out => at1; public float V => v; public Vector3 Cha => car ? car.position : At(s); public void Oge(float before) { Begin(at0 - before); kids.Clear(); } public void Geotgi() { if (smoke) smoke.Clear(); dens = white = 0; }
    public Vector3 Gil(float q, float side) { var o = At(q); return o + Vector3.Cross(Vector3.up, (At(q + .6f) - At(q - .6f)).normalized) * side; } public float Gakka(Vector3 p) { float bd = 1e9f, o = at0; for (float q = at0; q < at1; q += .5f) { var e = At(q) - p; e.y = 0; if (e.sqrMagnitude < bd) { bd = e.sqrMagnitude; o = q; } } return o; }
    class Kid { public Acting a; public Vector3 home; public float yaw, near, lag, side, sp; public int st; }
    readonly List<Kid> kids = new List<Kid>();

    void Start()
    {
        t = Chueok.boy; b = t.body; void Go(float x, float y) { var p = ChDan.V(x, y); if (path.Count > 0) { var a = path[path.Count - 1]; float d = (p - a).magnitude; int n = Mathf.Max(1, Mathf.CeilToInt(d / .3f)); for (int i = 1; i < n; i++) Add(Vector3.Lerp(a, p, i / (float)n)); } Add(p); } void Add(Vector3 p) { if (path.Count > 0) total += (p - path[path.Count - 1]).magnitude; path.Add(p); len.Add(total); }
        void Arc(float cx, float cy, float r, float a0, float a1) { int n = 14; for (int i = 0; i <= n; i++) { float a = Mathf.Lerp(a0, a1, i / (float)n) * Mathf.Deg2Rad; Go(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r); } }
        Go(27.4f, 42); Arc(24.0f, -7.2f, 3.4f, 0, -90); at0 = total; Go(4.2f, -10.6f); Arc(4.2f, -8.2f, 2.4f, -90, -270); Go(14.5f, -5.8f); Go(19, -7.0f); at1 = total; Go(22.5f, -7.4f); Arc(23.8f, -11.0f, 3.6f, 90, 0); Go(27.4f, -58); next = R(13, 22); fog0 = RenderSettings.fogDensity; fogC = RenderSettings.fogColor;
    }
    Vector3 At(float q) { q = Mathf.Clamp(q, 0, total - .01f); int i = len.BinarySearch(q); if (i < 0) i = ~i; i = Mathf.Clamp(i, 1, path.Count - 1); return Vector3.Lerp(path[i - 1], path[i], Mathf.InverseLerp(len[i - 1], len[i], q)); }

    void Build()
    {
        var src = Chueok.Find("dcar2"); if (!src) { enabled = false; return; } var g = new GameObject("소독차 몸").transform; var m = Instantiate(src.gameObject, g).transform; m.localPosition = Vector3.zero; m.localRotation = src.transform.localRotation; if (src.transform.parent && src.transform.parent.name.StartsWith("차")) m.localRotation = src.transform.localRotation; else m.rotation = Quaternion.Euler(0, 0, 0); m.localScale = src.transform.lossyScale; foreach (var c in m.GetComponentsInChildren<Collider>()) Destroy(c); var mr = m.GetComponent<MeshRenderer>(); mr.lightmapIndex = -1; mr.gameObject.isStatic = false; mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; var mf = m.GetComponent<MeshFilter>();
        // 바퀴 넷은 굴러가게, 짐은 내려놓음. 블렌더 (x, y, z) = (-p.x, -p.z, p.y)
        bool Wh(Vector3 p, float y, int sd) { float q = -p.z - y, z = p.y - .31f; return -p.x * sd > .52f && q * q + z * z < .101f; } var o = Stuff.Carve(mf, p => Wh(p, -1.63f, 1), p => Wh(p, -1.63f, -1), p => Wh(p, 1.42f, 1), p => Wh(p, 1.42f, -1), p => Mathf.Abs(p.x) < .79f && -p.z > -.44f && -p.z < 2.31f && p.y > .82f);
        car = g; if (o != null) { Destroy(o[4].gameObject); for (int i = 0; i < 4; i++) { var h = new GameObject("바퀴").transform; h.SetParent(g, false); h.localPosition = new Vector3(i % 2 == 0 ? -.72f : .72f, .31f, i < 2 ? 1.63f : -1.42f); o[i].SetParent(h, true); wh[i] = h; } }
        var f = Chu("fog", g); f.localPosition = new Vector3(0, .81f, -.42f); nozzle = new GameObject("끝").transform; nozzle.SetParent(g, false); nozzle.localPosition = new Vector3(0, 1.31f, -2.36f); cab = new GameObject("기사").transform; cab.SetParent(g, false); cab.localPosition = new Vector3(-.4f, 1.75f, 1.6f);
        foreach (int k in new[] { -1, 1 }) { var x = new GameObject("글씨").AddComponent<TMPro.TextMeshPro>(); x.font = t.talk.font; x.text = "방역"; x.fontSize = 2.6f; x.color = new Color(.96f, .96f, .92f); x.alignment = TMPro.TextAlignmentOptions.Center; x.rectTransform.sizeDelta = new Vector2(1, .4f); x.transform.SetParent(g, false); x.transform.localPosition = new Vector3(k * .845f, .90f, 1.42f); x.transform.localRotation = Quaternion.Euler(0, -90 * k, 0); }
        var box = g.gameObject.AddComponent<BoxCollider>(); box.center = new Vector3(0, .95f, 0); box.size = new Vector3(1.74f, 1.9f, 4.8f); var rb = g.gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; g.gameObject.layer = 2;
        mo = g.gameObject.AddComponent<AudioSource>(); bu = g.gameObject.AddComponent<AudioSource>(); foreach (var a in new[] { mo, bu }) { a.loop = true; a.spatialBlend = .9f; a.minDistance = 3; a.maxDistance = 42; a.rolloffMode = AudioRolloffMode.Linear; a.dopplerLevel = 0; }
        float n0 = 0, n1 = 0; mo.clip = Sfx.New("트럭", 1, (x, r) => { n0 += (Rnd(r) - n0) * .10f; float q = Mathf.Repeat(x * 27, 1); return (Mathf.Exp(-q * 5) * Sin(54, x) * .7f + Sin(27, x) * .25f + n0 * .5f) * .8f; }); bu.clip = Sfx.New("연막", 1, (x, r) => { n1 += (Rnd(r) - n1) * .30f; float q = Mathf.Repeat(x * 74, 1); return (Mathf.Exp(-q * 4.2f) * (.75f + n1 * .8f) - .18f) * .62f + n1 * .22f; }); mo.volume = .55f; bu.volume = .42f;
        // 연기. 구름처럼 얼룩진 덩이를 그려서 씀
        var tx = new Texture2D(128, 128, TextureFormat.RGBA32, true); var px = new Color32[128 * 128]; for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++) { float dx = (x - 63.5f) / 64, dy = (y - 63.5f) / 64, d = Mathf.Sqrt(dx * dx + dy * dy), nz = 0, a = .5f, fr = 3.1f; for (int k = 0; k < 4; k++) { nz += a * Mathf.PerlinNoise(x / 128f * fr + 9.3f * k, y / 128f * fr + 4.7f * k); a *= .5f; fr *= 2.1f; } float e = Mathf.Clamp01((1 - d) * 1.9f); e = e * e * (3 - 2 * e); byte c = (byte)(222 + 33 * Mathf.Clamp01(nz * 1.3f + dy * .25f)); px[y * 128 + x] = new Color32(c, c, c, (byte)(255 * Mathf.Clamp01(e * Mathf.Clamp01(nz * 2.1f - .32f)))); } tx.SetPixels32(px); tx.Apply(true);
        smoke = new GameObject("소독 연기").AddComponent<ParticleSystem>(); smoke.Stop(); var mn = smoke.main; mn.playOnAwake = false; mn.loop = true; mn.maxParticles = 400; mn.simulationSpace = ParticleSystemSimulationSpace.World; mn.gravityModifier = -.004f; mn.startSpeed = 0; var em = smoke.emission; em.enabled = false; var sh = smoke.shape; sh.enabled = false; var co = smoke.colorOverLifetime; co.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(.9f, 0), new GradientAlphaKey(1, .15f), new GradientAlphaKey(.55f, .55f), new GradientAlphaKey(0, 1) }); co.color = gr; var si = smoke.sizeOverLifetime; si.enabled = true; si.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .16f, 0, 2.6f), new Keyframe(.3f, .62f), new Keyframe(1, 1))); var ro = smoke.rotationOverLifetime; ro.enabled = true; ro.z = new ParticleSystem.MinMaxCurve(-.35f, .35f); var lv = smoke.limitVelocityOverLifetime; lv.enabled = true; lv.limit = .28f; lv.dampen = .12f; var pr = smoke.GetComponent<ParticleSystemRenderer>(); pr.material = new Material(Stuff.One.puffMat); pr.material.SetTexture("_BaseMap", tx); pr.material.SetFloat("_SoftParticlesEnabled", 1); pr.maxParticleSize = 3; pr.sortMode = ParticleSystemSortMode.Distance;
    }

    void Begin(float from)
    {
        if (!car) Build(); if (!car) return; run = true; s = from; v = 3.4f; chase = 0; yelled = blind = false; honk = shout = 0; car.gameObject.SetActive(true); mo.Play(); bu.Play(); smoke.Play(); kids.Clear(); int i = 0; foreach (var n in new[] { "hyun", "eun", "soon" }) { var a = ChDan.Kid(n); if (!a || ChDan.taken.Contains(a)) continue; var k = new Kid { a = a, home = a.transform.position, yaw = a.transform.eulerAngles.y, lag = 3.4f + i * 1.25f, side = i % 2 == 0 ? .5f : -.55f }; k.home.y = 0; float bd = 1e9f; for (float q = at0; q < at1; q += .5f) { float d = (At(q) - k.home).sqrMagnitude; if (d < bd) { bd = d; k.near = q; } } kids.Add(k); i++; }
    }
    float carry;
    void Update()
    {
        if (!t) { enabled = false; return; }      // 거리에서 하는 잡기 놀이는 주인공이 따로라 소독차가 안 옴
        if (!run) { Haze(); if (ChDan.racing || hush) return; if (next > 0 && (next -= dt) <= 0) Begin(6); return; }
        float want = s < at0 - 7 || s > at1 + 9 ? 5.2f : 2.25f; var fw = car.forward; var bp = t.transform.position; var loc = car.InverseTransformPoint(bp); bool stop = Mathf.Abs(loc.x) < 1.15f && loc.z > 1.2f && loc.z < 4.4f; foreach (var k in kids) { var q = car.InverseTransformPoint(k.a.transform.position); if (Mathf.Abs(q.x) < 1.05f && q.z > 1.5f && q.z < 4.0f) stop = true; } if (stop) want = 0;
        v = Mathf.MoveTowards(v, want, dt * (stop ? 7 : 2.2f)); s += v * dt; honk -= dt; shout -= dt; if (stop && honk < 0) { honk = 2.6f; Sfx.Play(mo, Sfx.New("빵", .42f, (x, r) => (Sq(392, x) + Sq(494, x)) * .16f * Mathf.Clamp01(x * 60) * Mathf.Clamp01((.42f - x) * 20)), .8f); if (Random.value < .6f && !hush) t.talk.Tell(cab, new[] { "야, 비켜라!", "거 다친다! 나와!" }[Random.Range(0, 2)], false, true); }
        var p = At(s); var a = At(s + 1.5f); var c = At(s - 1.5f); var d = a - c; car.SetPositionAndRotation(p + Vector3.up * (.004f * Mathf.Sin(Time.time * 41)), Quaternion.LookRotation(d) * Quaternion.Euler(Mathf.Sin(Time.time * 7) * .15f, 0, Mathf.Sin(Time.time * 5.3f) * .2f)); foreach (var w in wh) if (w) w.localRotation = Quaternion.Euler(w.localEulerAngles.x, 0, 0) * Quaternion.Euler(v * dt / .31f * Mathf.Rad2Deg, 0, 0); mo.pitch = .85f + v * .09f;
        // 연기 뿜기. 단지 안이랑 길에서 다
        carry += dt * 17; while (carry > 1) { carry--; var bv = -car.forward * R(1.6f, 2.8f) + car.forward * v * .3f + Random.insideUnitSphere * .5f; smoke.Emit(new ParticleSystem.EmitParams { position = nozzle.position + Random.insideUnitSphere * .08f, velocity = bv, startSize = R(2.4f, 4.2f), startLifetime = R(5.5f, 9), rotation = R(0, 360), startColor = new Color(.95f, .96f, .97f, R(.42f, .62f)) }, 1); }
        Haze(); foreach (var k in kids) Chase(k);
        // 나는 얼마나 따라갔나
        float sp = (bp - lastBoy).magnitude / Mathf.Max(dt, .001f); lastBoy = bp; bool with = loc.z < -2 && loc.z > -7.5f && Mathf.Abs(loc.x) < 3.2f && s > at0 && s < at1; if (with && sp > .8f) chase += dt; if (loc.z < -2.3f && loc.z > -3.5f && Mathf.Abs(loc.x) < 1.2f && shout < 0 && !hush) { shout = 9; t.talk.Tell(cab, new[] { "떨어져라, 이놈들아!", "야, 매달리지 마!" }[Random.Range(0, 2)], false, true); }
        if (dens > .55f && !blind && !hush) { blind = true; Say("앞이 하나도 안 보여!", "야, 니네 어디 있어!"); } if (chase > 5 && !yelled && s > at0 + 14 && !hush) { yelled = true; var w = new GameObject("베란다").transform; w.position = ChDan.V(11.2f, -.6f, 6.6f); t.talk.Tell(w, "얘들아! 그거 마시면 안 돼!", false, true); Destroy(w.gameObject, 6); }
        if (s > at1 + 1 && chase > 0) { if (chase > 3 && !t.walk.busy && !hush) Beat("소독차", Mathf.Round(chase), false, "초", 6, 12, 17); chase = 0; } if (s >= total - .5f) { run = false; car.gameObject.SetActive(false); next = R(170, 260); }
    }
    static float Sq(float f, float x) => Mathf.Repeat(f * x, 1) < .5f ? 1 : -1;

    // 카메라가 연기 속이면 둘레가 하얘짐
    void Haze()
    {
        if (!smoke) return; if (Time.frameCount % 3 == 0) { int n = smoke.GetParticles(ps); var e = t.cam.transform.position; float q = 0; for (int i = 0; i < n; i++) { float z = ps[i].GetCurrentSize(smoke) * .5f, d = (ps[i].position - e).magnitude; if (d < z * 1.5f) q += (1 - d / (z * 1.5f)) * ps[i].GetCurrentColor(smoke).a / 255f; } white = Mathf.Clamp01(q * .55f); if (n == 0 && dens < .01f && !run) { RenderSettings.fogDensity = fog0; RenderSettings.fogColor = fogC; return; } }
        dens = Mathf.Lerp(dens, white, 1 - Mathf.Exp(-3.2f * dt)); RenderSettings.fogDensity = fog0 + .34f * dens * dens; RenderSettings.fogColor = Color.Lerp(fogC, new Color(.86f, .88f, .89f), Mathf.Clamp01(dens * 2.5f));
    }
    void OnDestroy() { RenderSettings.fogDensity = fog0; RenderSettings.fogColor = fogC; if (car) Destroy(car.gameObject); if (smoke) Destroy(smoke.gameObject); }

    void Chase(Kid k)
    {
        var q = k.a.transform; var f = k.a.folk; if (k.st == 0) { if (s > at0 - 6) { k.st = 1; if (k.lag < 3.6f) Tell(f, "소독차다!"); k.a.Off(); } return; }
        if (k.st == 1) { var d = car.position - q.position; d.y = 0; q.rotation = Quaternion.RotateTowards(q.rotation, Quaternion.LookRotation(d), 300 * dt); if (s > k.near + 1.5f) { k.st = 2; ChDan.taken.Add(k.a); } return; }
        if (k.st == 2)
        {
            float u = s - k.lag + .35f * Mathf.Sin(Time.time * 1.1f + k.lag * 3); if (u > at1 - 1.5f) { k.st = 3; f.speed = f.dash = 0; StartCoroutine(Home(k)); return; } var o = At(u); var dir = (At(u + .6f) - At(u - .6f)).normalized; o += Vector3.Cross(Vector3.up, dir) * (k.side + .25f * Mathf.Sin(Time.time * .9f + k.lag)); { var e = o - t.transform.position; e.y = 0; if (e.magnitude < .6f) o += (e.sqrMagnitude > .001f ? e.normalized : Vector3.right) * (.6f - e.magnitude); } var d = o - q.position; d.y = 0; float w = Mathf.Clamp(d.magnitude * 2.2f + (d.magnitude < 1 ? v * .75f : 0), 0, 3.6f); k.sp = Mathf.MoveTowards(k.sp, w, dt * 8); if (d.magnitude > .05f) { q.position += d.normalized * Mathf.Min(k.sp * dt, d.magnitude); q.rotation = Quaternion.RotateTowards(q.rotation, Quaternion.LookRotation(d.magnitude < .5f ? dir : d), 420 * dt); } f.speed = k.sp; f.dash = Mathf.Clamp01(k.sp - 1.6f); if (Random.value < dt * .10f) Tell(f, f.name switch { "hyun" => new[] { "나 안경에 김 서렸어!" }, "eun" => new[] { "같이 가! 나 하나도 안 보여!" }, _ => new[] { "오빠 어딨어!", "와아아!" } });
        }
    }
    IEnumerator Home(Kid k)
    {
        k.a.Go(Pant, 2.4f); if (k.lag < 3.6f) Tell(k.a.folk, k.a.name switch { "hyun" => new[] { "이거 원래 모기 잡는 약인데." }, "eun" => new[] { "나 머리에서 석유 냄새 나지?" }, _ => new[] { "아저씨, 내일 또 와요!" } }); for (int i = 0; i < 5; i++) { k.a.Kick(6, 22); yield return W(.42f); } k.a.Off(); yield return ChNol.Stroll(k.a, k.home, k.yaw, 1.4f, 26); ChDan.taken.Remove(k.a);
    }
    static readonly Acting.Pose Pant = new Acting.Pose().Hip(0, -.08f, -.07f, 34).Back(14, 0, 0, 10, 0, 0).Head(-16).Hand(.13f, .34f, .13f, -.13f, .34f, .13f).Elbow(.9f, .9f, .4f, .4f).Foot(.05f, 0, .03f, -.05f, 0, .01f).Tip(0, 0, 10, -10);

    // 시험할 때만. 차를 부르고 뒤를 따라 뜀
    protected override IEnumerator Do()
    {
        Begin(at0 - 12); T.rotation = Quaternion.LookRotation(Vector3.forward); while (s < at0 + 6) yield return null; float sp = 0; while (run && s < at1 + 2) { yield return null; var o = At(s - 4.6f); var d = o - T.position; d.y = 0; sp = Mathf.MoveTowards(sp, Mathf.Min(3, d.magnitude * 2), dt * 6); if (d.magnitude > .1f) { T.position += d.normalized * Mathf.Min(sp * dt, d.magnitude); T.rotation = Quaternion.RotateTowards(T.rotation, Quaternion.LookRotation(d), 400 * dt); } b.speed = sp; b.dash = Mathf.Clamp01(sp - 1.6f); } b.speed = b.dash = 0; yield return W(1.5f); T.position = stand;
    }
}
