using System.Collections.Generic;
using UnityEngine;

// 밥상. 방석에 앉아 젓가락이랑 숟가락으로 떠먹음. 말하는 사람은 안 먹고, 나머지는 집어서 입에 넣고 씹음. 먼 반찬은 몸을 숙여서 집음
public partial class Iyagi
{
    class Bapja { public Baeu b; public Transform sp, bit; public Nyam ny; public Momjit mj; public int st, k, n; public float t, wait, len; public Vector3 tip, dir, a, da; public int[] pick; public bool far, stop; public Baeu saw; }
    readonly List<Bapja> bap = new List<Bapja>(); bool bapStop;
    // 그릇 자리(가로, 상에서 높이, 세로)랑 음식 빛깔. 0 내 밥 1 내 국 2 엄마 밥 3 엄마 국 4 아빠 밥 5 아빠 국 6 계란 7 햄 8 나물 9 김치
    static readonly Vector3[] Chan0 = { new Vector3(.30f, .366f, -.85f), new Vector3(.16f, .356f, -.85f), new Vector3(.30f, .366f, -.39f), new Vector3(.16f, .356f, -.39f), new Vector3(.68f, .366f, -.39f), new Vector3(.54f, .356f, -.39f), new Vector3(.197f, .334f, -.61f), new Vector3(.05f, .334f, -.65f), new Vector3(.37f, .334f, -.62f), new Vector3(.55f, .334f, -.61f) };
    static Vector3[] Chan = (Vector3[])Chan0.Clone();
    static readonly Color32[] ChanC = { new Color32(248, 246, 238, 255), new Color32(150, 95, 45, 255), new Color32(248, 246, 238, 255), new Color32(150, 95, 45, 255), new Color32(248, 246, 238, 255), new Color32(150, 95, 45, 255), new Color32(246, 208, 84, 255), new Color32(236, 142, 128, 255), new Color32(92, 128, 56, 255), new Color32(196, 58, 30, 255) };

    // 다른 반찬. 구워진 접시 위에 넓은 접시를 덮어 놓음
    static readonly Color32 Gye = new Color32(246, 208, 84, 255), Haem = new Color32(236, 142, 128, 255), Namul = new Color32(92, 128, 56, 255), Kimchi = new Color32(196, 58, 30, 255);
    void Dubusang()
    {
        float y = Here_ + .306f; var r = new System.Random(5); float R(float a, float b) => Mathf.Lerp(a, b, (float)r.NextDouble()); var hin = Cm(new Color32(247, 246, 240, 255), .72f); var dish = Lathe(new[] { new Vector2(.040f, 0), new Vector2(.052f, .002f), new Vector2(.090f, .027f), new Vector2(.0975f, .0335f), new Vector2(.0955f, .0355f), new Vector2(.080f, .0315f), new Vector2(0, .0310f) }, 40); var sok = Cm(new Color32(252, 247, 232, 255), .35f); ChanC[6] = new Color32(250, 236, 200, 255); ChanC[7] = new Color32(206, 112, 62, 255);
        void Mo(Transform up, Vector3 p, Quaternion q, Vector3 s, Material top) { var g = new GameObject("두부").transform; g.SetParent(up, false); g.localPosition = p; g.localRotation = q; Box("속", Vector3.zero, s, sok, g); Pan_("겉", top, new Vector3(0, s.y / 2 + .0004f, 0), Quaternion.Euler(90, 0, 0), s.x * .995f, s.z * .995f, g); Pan_("옆", top, new Vector3(0, 0, -s.z / 2 - .0003f), Quaternion.identity, s.x * .99f, s.y * .5f, g); }
        for (int k = 0; k < 2; k++)
        {
            var c = Chan[6 + k]; var t = new GameObject(k == 0 ? "두부부침" : "두부조림").transform; left.Add(t.gameObject); t.position = new Vector3(c.x, y, c.z + (k == 0 ? .01f : -.005f)); Ob("접시", dish, hin, Vector3.zero, Quaternion.identity, Vector3.one, t); var top = Pm(k == 0 ? "두부부침" : "두부조림", k == 0 ? .35f : .6f);
            if (k == 1) Ob("국물", Stuff.One.Rod, Cm(new Color32(150, 52, 22, 255), .8f), new Vector3(0, .0316f, 0), Quaternion.identity, new Vector3(.136f, .0008f, .136f), t);
            for (int i = 0; i < 6; i++) { float a = i * 60 + (k == 0 ? 0 : 30); var q = Quaternion.Euler(0, a, 0); Mo(t, q * new Vector3(0, .0405f + .0022f * (i % 2), .044f), q * Quaternion.Euler(-9 + R(-2, 2), R(-5, 5), R(-2, 2)), new Vector3(.043f, .0125f, .036f), top); } Mo(t, new Vector3(.002f, .0515f, 0), Quaternion.Euler(0, 24, 2), new Vector3(.043f, .0125f, .036f), top);
        }
        var jji = new GameObject("찌개 두부").transform; left.Add(jji.gameObject); jji.position = new Vector3(-.07f, Here_ + .372f, -.64f); for (int i = 0; i < 9; i++) { float a = i * 2.4f, d = .062f * Mathf.Sqrt((i + .4f) / 9); Box("두부", new Vector3(Mathf.Cos(a) * d, R(-.004f, .003f), Mathf.Sin(a) * d), new Vector3(.024f, .015f, .024f), sok, jji, R(0, 90)); } for (int i = 0; i < 7; i++) { float a = i * 1.9f + .8f, d = R(.02f, .066f); Ob("파", Stuff.One.Rod, Cm(new Color32(116, 168, 74, 255), .3f), new Vector3(Mathf.Cos(a) * d, .010f, Mathf.Sin(a) * d), Quaternion.Euler(R(-14, 14), 0, R(-14, 14)), new Vector3(.009f, .0012f, .009f), jji); }
        foreach (var x in bap) x.pick = x.b.mine ? new[] { 6, 0, 7, 0, 6 } : x.b.who == "아빠" ? new[] { 5, 4, 6, 4, 7 } : new[] { 2, 8, 2, 7 };
    }

    void Bapsang()
    {
        Chan = (Vector3[])Chan0.Clone(); ChanC[6] = Gye; ChanC[7] = Haem; ChanC[8] = Namul; ChanC[9] = Kimchi; jipda = null; bap.Clear(); bapStop = false; foreach (var b in new List<Baeu>(All))
        {
            if (!b || !b.isActiveAndEnabled || !b.act || b.Flat || b.gone || b.body == "설거지") continue; b.Body("밥"); b.act.Snap(b.Anja(0)); var x = new Bapja { b = b, ny = Nyam.Of(b.folk), mj = b.GetComponentInChildren<Momjit>(), len = b.big ? .150f : .120f, wait = b.mine ? .9f : Random.Range(.2f, 1.8f) }; bool spoon = b.who == "아빠";
            x.pick = b.who switch { "나" => new[] { 0, 7, 0, 6, 0, 7 }, "엄마" => new[] { 2, 8, 2, 9 }, _ => new[] { 4, 5, 4, 9, 4, 8 } }; x.sp = new GameObject(spoon ? "숟가락" : "젓가락").transform; left.Add(x.sp.gameObject); var m = Stuff.One.Plain(new Color32(202, 206, 208, 255), .82f); var L = x.len * 2;
            Transform Part(Mesh mesh, Vector3 at, Vector3 size, Quaternion r) { var g = new GameObject("쇠").transform; g.SetParent(x.sp, false); g.localPosition = at; g.localRotation = r; g.localScale = size; g.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = m; return g; }
            // 위쪽(y)이 끝. 젓가락은 끝이 모이고, 나는 가위처럼 엇갈리게 잡음
            if (spoon) { Part(Stuff.One.Rod, new Vector3(0, -L * .5f, 0), new Vector3(.0085f, L * .40f, .0040f), Quaternion.identity); Part(Stuff.One.Ball, new Vector3(0, -.020f, 0), new Vector3(.034f, .050f, .010f), Quaternion.identity); }
            else foreach (float s in new[] { -1f, 1 }) { float a = b.mine ? -5.5f : 3.2f; var r = Quaternion.Euler(0, 0, a * s); Part(Stuff.One.Rod, new Vector3(s * .0035f, 0, s * .002f) + r * new Vector3(0, -L * .55f, 0), new Vector3(.0048f, L * .55f, .0048f), r); }
            x.bit = Part(Stuff.One.Ball, new Vector3(0, -.008f, .007f), Vector3.zero, Quaternion.identity); x.dir = Jeo(b, 0); x.tip = Shim(b); b.act.reachW = 1; bap.Add(x);
        }
        var late = new GameObject("밥 먹기").AddComponent<Late>(); left.Add(late.gameObject); late.go = Bap_;
    }
    // 손에서 끝으로 가는 쪽. 0 쉴 때, 1 그릇에 넣을 때, 2 입에 넣을 때(입을 안 가리게 앞쪽 아래에서)
    static Vector3 Jeo(Baeu b, int k) => k == 2 ? b.folk.HeadTurn * new Vector3(-.40f, .46f, -.79f).normalized : b.transform.rotation * (k == 0 ? new Vector3(-.50f, -.36f, .78f) : new Vector3(-.22f, -.74f, .63f)).normalized;
    static Vector3 Shim(Baeu b) { float t = Time.time * 1.3f + b.folk.seed * 5, say = b.Saying ? 1 : 0; return b.transform.TransformPoint(b.big ? new Vector3(.02f, .47f, .45f) : new Vector3(.01f, .425f, .315f)) + Vector3.up * (.006f * Mathf.Sin(t) + say * .022f * Mathf.Abs(Mathf.Sin(t * 4.1f))) + b.transform.right * (say * .014f * Mathf.Sin(t * 2.9f)); }
    void BapHold(Baeu b, float sec) { foreach (var x in bap) if (x.b == b) { x.wait = Mathf.Max(x.wait, sec); if (x.st is 1 or 2 or 3) Bapback(x); } }
    void Bapback(Bapja x) { x.bit.localScale = Vector3.zero; x.st = 5; x.t = 0; x.a = x.tip; x.da = x.dir; if (x.far) { x.far = false; x.b.act.Go(x.b.Anja(0), 2.4f, .9f); } if (x.saw && !x.b.pinned) x.b.Look(x.saw); x.saw = null; }
    void Bap_()
    {
        float dt = Time.deltaTime, y = Here_; foreach (var x in bap)
        {
            var b = x.b; if (!x.sp) continue; bool on = b && b.isActiveAndEnabled && b.body == "밥"; if (x.sp.gameObject.activeSelf != on) x.sp.gameObject.SetActive(on); if (!on) continue; x.t += dt; float u; var goal = Shim(b);
            switch (x.st)
            {
                case 0:
                    x.tip = Vector3.Lerp(x.tip, goal, 1 - Mathf.Exp(-9 * dt)); x.dir = Vector3.Slerp(x.dir, Jeo(b, 0), 1 - Mathf.Exp(-9 * dt)); if (bapStop || b.Saying) { x.wait = Mathf.Max(x.wait, .5f); break; } if ((x.wait -= dt) > 0) break;
                    x.k = x.pick[x.n++ % x.pick.Length]; x.st = 1; x.t = 0; x.a = x.tip; x.da = x.dir; x.saw = b.see; if (!b.pinned) b.Look(Chan[x.k] + Vector3.up * y); x.far = x.k > 5; if (x.far) b.act.Go(b.Anja(1), 2.4f, .9f); break;
                case 1: u = Mathf.Clamp01(x.t / (x.far ? .52f : .40f)); x.tip = Vector3.Lerp(x.a, Chan[x.k] + Vector3.up * (y + .012f), Ease_(u)) + Vector3.up * .045f * Mathf.Sin(u * Mathf.PI); x.dir = Vector3.Slerp(x.da, Jeo(b, 1), Ease_(u)); if (u >= 1) { x.st = 2; x.t = 0; Sfx.Play(ear, b.who == "아빠" ? "glass" : "tick", .07f, Random.Range(1.7f, 2.2f)); } break;
                case 2: u = Mathf.Clamp01(x.t / .20f); x.tip = Chan[x.k] + Vector3.up * (y + .012f - .022f * Mathf.Sin(u * Mathf.PI)); x.dir = Jeo(b, 1); if (u > .5f && x.bit.localScale.x == 0) { x.bit.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(ChanC[x.k], .3f); x.bit.localScale = x.k is 7 or 6 ? new Vector3(.026f, .020f, .012f) : new Vector3(.024f, .022f, .015f); jipda?.Invoke(x); } if (u >= 1) { x.st = 3; x.t = 0; x.a = x.tip; x.da = x.dir; if (x.far) { x.far = false; b.act.Go(b.Anja(0), 2.2f, .9f); } if (x.saw && !b.pinned) b.Look(x.saw); x.saw = null; } break;
                case 3: u = Mathf.Clamp01(x.t / .56f); x.tip = Vector3.Lerp(x.a, x.ny.Lips - x.ny.Way * .006f, Ease_(u)) + Vector3.up * .030f * Mathf.Sin(u * Mathf.PI); x.dir = Vector3.Slerp(x.da, Jeo(b, 2), Ease_(u)); x.ny.Come(x.tip, .75f); if (u >= 1) { x.ny.Bite(x.k is 1 or 3 or 5 ? Nyam.Myeon : x.k is 8 or 9 ? Nyam.Kkae : Nyam.Tteok, .55f); x.bit.localScale = Vector3.zero; x.st = 4; x.t = 0; } break;
                case 4: x.tip = x.ny.Lips; x.dir = Jeo(b, 2); if (x.t > .12f) { x.st = 5; x.t = 0; x.a = x.tip; x.da = x.dir; } break;
                default: u = Mathf.Clamp01(x.t / .42f); x.tip = Vector3.Lerp(x.a, goal, Ease_(u)); x.dir = Vector3.Slerp(x.da, Jeo(b, 0), Ease_(u)); if (u >= 1) { x.st = 0; x.wait = Mathf.Max(x.wait, b.mine ? Random.Range(.5f, 1.3f) : Random.Range(1.0f, 2.8f)); } break;
            }
            // 손이 쇠 가운데를 쥠. 쇠는 진짜 손끝에 붙음
            var act = b.act; act.reach = x.tip - x.dir * x.len; act.reachW = Mathf.MoveTowards(act.reachW, 1, dt * 4); act.grip++; if (x.mj) { Momjit.Nip(act); Momjit.Crisp(act, .6f); } var p = x.mj ? x.mj.Pinch(0) : act.Palm; x.sp.SetPositionAndRotation(p + x.dir * x.len, Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.up, x.dir).normalized, x.dir));
        }
    }
}
