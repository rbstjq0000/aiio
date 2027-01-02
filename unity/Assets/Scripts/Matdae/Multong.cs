using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 물총 싸움. 셋이서 한 편, 덕순이는 대야 앞에서 바가지로 아무나한테 뿌림
// 큰 물총은 펌프질을 해야 멀리 나감(휠이나 R). 쏠수록 힘이 빠져서 쫄쫄 나오다가 물통이 비면 대야에서 채워야 함
// 대야 옆이 제일 위험함. 덕순이가 막 뿌리고 나서 다시 뜰 때가 채울 틈
// 쫄딱 젖으면 물총은 못 쓰고 바가지를 듦. 가까이서 끼얹으면 한 번에 왕창 젖음. 한 편이 다 젖으면 끝
public class Multong : Ddwi
{
    public static float hard = .3f; public Transform basin; public Material dropMat;
    protected override string[] Hello => new[] { "엄마 대야 몰래 갖고 나왔다. 빨리 해야 돼.", "야, 더워 죽겠다. 물총 싸움 하자." }; protected override string[] Again => new[] { "어차피 젖었는데 한 판 더 하자.", "대야 갖다 놓기 전에 한 판만 더 하자." };
    protected override Vector3 Behind => new Vector3(2.0f, 1.16f, -.18f);
    protected override float Shoulder_ => .46f;
    class Gun { public int side; public bool big, soaked, kkak, full; public float wet, tank = 1, press, on, cool, pump, hit, fill, tick, react, wind = -1, str, fuss; public Vector2 goal, dir = Vector2.right; public Kid prey; public Transform body, slide, cup; public float pitch, wantPitch; public Renderer[] skin, br; public Color lit, shade; public bool wFire, wPump, wFill, wThrow; public Quaternion q; public bool qOk; public Momjit mj; public float bl, ru, nae; }
    readonly Gun[] gu = new Gun[7]; Gun Of(Kid k) => gu[k.id]; Gun Me_ => gu[0]; Vector2 pool; float time, girl; bool dry_; int splashes, soaks, pumps, refills;
    struct Drop { public Vector3 p, v; public int by; public float t; } readonly List<Drop> drops = new List<Drop>(); ParticleSystem jet, spot; readonly ParticleSystem.Particle[] pt = new ParticleSystem.Particle[600]; MaterialPropertyBlock mpb;
    static AudioClip Chik => Sfx.New("mtchik", .16f, (t, r) => { float n = (float)r.NextDouble() - .5f; return n * .8f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .16f)) + Mathf.Sin(6.2832f * (2100 * t + 9 * Mathf.Sin(t * 190))) * .05f * Mathf.Exp(-t * 9); });
    static AudioClip Syuk => Sfx.New("mtsyuk", .17f, (t, r) => ((float)r.NextDouble() - .5f) * .55f * Mathf.Exp(-t * 16) * (1 + .6f * Mathf.Sin(6.2832f * 95 * t)) + Mathf.Sin(6.2832f * (240 * t + 520 * t * t)) * .20f * Mathf.Exp(-t * 14) + Mathf.Sin(6.2832f * 900 * t) * .18f * Mathf.Exp(-t * 90));
    static AudioClip Chwak => Sfx.New("mtchwak", .42f, (t, r) => { float n = (float)r.NextDouble() - .5f; return n * 1.2f * Mathf.Exp(-t * 11) * (1 - .5f * Mathf.Exp(-t * 90)) + Mathf.Sin(6.2832f * (520 * t + 6 * Mathf.Sin(t * 60))) * .10f * Mathf.Exp(-t * 13) + n * .3f * Mathf.Exp(-Mathf.Abs(t - .16f) * 30); });
    static AudioClip Kkol => Sfx.New("mtkkol", .20f, (t, r) => Mathf.Sin(6.2832f * (260 * t + 900 * t * t)) * .5f * Mathf.Exp(-t * 15) + Mathf.Sin(6.2832f * (410 * t + 700 * t * t)) * .22f * Mathf.Exp(-t * 20));

    Vector2 lo, hi; protected override float Fence(Vector2 p) { float o = Mathf.Max(Mathf.Max(lo.x + .25f - p.x, p.x - hi.x + .25f), Mathf.Max(lo.y + .25f - p.y, p.y - hi.y + .25f)); return o > 0 ? 2.5f + o * 4 : 0; }
    ParticleSystem New(string n, bool flat) { var g = new GameObject(n); g.transform.SetParent(transform, false); var p = g.AddComponent<ParticleSystem>(); p.Stop(); var a = p.main; a.playOnAwake = false; a.loop = false; a.simulationSpace = ParticleSystemSimulationSpace.World; a.maxParticles = 600; a.startSpeed = 0; a.startLifetime = flat ? 9 : 1; var e = p.emission; e.enabled = false; var s = p.shape; s.enabled = false; var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = flat ? puffMat : dropMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; if (flat) { r.renderMode = ParticleSystemRenderMode.HorizontalBillboard; r.sortingOrder = 1; var c = p.colorOverLifetime; c.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, .02f), new GradientAlphaKey(.8f, .6f), new GradientAlphaKey(0, 1) }); c.color = gr; } else { r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = .022f; r.lengthScale = 1.6f; r.sortingOrder = 3; } return p; }

    protected override IEnumerator Rounds()
    {
        foreach (var k in kid) if (k.name == "덕순이") k.name = "덕순"; if (!jet) { jet = New("물줄기", false); spot = New("물자국", true); mpb = new MaterialPropertyBlock(); } { var a = L(Ch.V(-11.0f, -6.6f, 0)); var b = L(Ch.V(1.6f, 4.3f, 0)); lo = new Vector2(Mathf.Min(a.x, b.x), Mathf.Min(a.z, b.z)); hi = new Vector2(Mathf.Max(a.x, b.x), Mathf.Max(a.z, b.z)); } var q = L(basin.position); pool = new Vector2(q.x, q.z);
        for (int i = 0; i < 7; i++) { var g = gu[i] = new Gun { side = i == 0 || i == 2 || i == 3 ? 0 : 1, kkak = i == 6, big = i < 2 || i == 3 || i == 4 }; leg[i] = new Legs(); g.skin = kid[i].a.GetComponentsInChildren<Renderer>(); var m = g.skin[0].sharedMaterial; g.lit = m.GetColor("_LitTint"); g.shade = m.GetColor("_ShadeTint"); if (!g.kkak) { g.body = Part(g.big ? "gunB" : "gunA", Vector3.zero); if (g.big) { g.slide = Part("pumpB", Vector3.zero, null, g.body); g.slide.localPosition = Vector3.zero; } } g.cup = Scoop(); g.cup.gameObject.SetActive(g.kkak); }
        score[0] = score[1] = 0; Count(); lookY = lookP = 0; cam.Cut(); Eye(true); int n = 0; splashes = soaks = pumps = refills = 0; while (score[0] < 2 && score[1] < 2) { n++; yield return Bout(n); } bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); Store();
        yield return Finale(win, win ? "이겼다!" : "졌다", k => Of(k).kkak ? win : (Of(k).side == 0) == win, null); foreach (var k in kid) { Of(k).wet = 0; Dye(k); }
    }
    Transform Scoop() { var g = new GameObject("바가지").transform; g.SetParent(stage, false); void B(Mesh m, Color32 c, Vector3 at, Vector3 s, float nup = 0) { var o = new GameObject("x"); o.transform.SetParent(g, false); o.transform.localPosition = at; o.transform.localRotation = Quaternion.Euler(nup, 0, 0); o.transform.localScale = s; o.AddComponent<MeshFilter>().sharedMesh = m; o.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(c, .5f); } B(Stuff.One.Ball, new Color32(214, 62, 52, 255), Vector3.zero, new Vector3(.20f, .13f, .20f)); B(Stuff.One.Rod, new Color32(150, 205, 228, 255), Vector3.up * .045f, new Vector3(.165f, .012f, .165f)); B(Stuff.One.Rod, new Color32(200, 52, 44, 255), new Vector3(0, .02f, -.138f), new Vector3(.026f, .046f, .026f), 90); return g; }
    void Store() { foreach (var g in gu) if (g != null) { if (g.mj) { g.mj.SonW[1] = 0; Jwin.No(g.mj); } if (g.body) Destroy(g.body.gameObject); if (g.cup) Destroy(g.cup.gameObject); } drops.Clear(); if (jet) jet.Clear(); }
    protected override void Wipe() { if (gu[0] != null && gu[0].skin != null) foreach (var k in kid) { Of(k).wet = 0; Dye(k); } Store(); base.Wipe(); }
    // 젖을수록 옷이 어둡고 파래짐
    void Dye(Kid k) { var g = Of(k); if (g.skin == null) return; if (g.wet < .01f) { foreach (var r in g.skin) r.SetPropertyBlock(null); return; } var w = Color.Lerp(Color.white, new Color(.60f, .70f, .84f), Mathf.Min(1, g.wet)); mpb.SetColor("_LitTint", g.lit * w); mpb.SetColor("_ShadeTint", g.shade * w); foreach (var r in g.skin) r.SetPropertyBlock(mpb); }

    IEnumerator Bout(int n)
    {
        phase = "모임"; talk.Hint(); hint_ = -1; dry_ = false; Fresh_(); drops.Clear(); wide = 1.15f; foreach (var k in kid) { var g = Of(k); g.wet = g.press = 0; g.tank = 1; g.soaked = g.full = false; g.wind = -1; g.cool = 0; g.prey = null; g.goal = Vector2.zero; Dye(k); if (g.body) g.body.gameObject.SetActive(true); g.cup.gameObject.SetActive(g.kkak); if (k != My) k.skill = g.side == 0 ? Skills[k.id] : Mathf.Clamp01(Skills[k.id] + (hard - .35f) * .8f); }
        hud.Tag($"{n}번째 판", "우리 편 현우, 지혜"); float mid = (lo.y + hi.y) / 2; var at = new[] { new Vector2(lo.x + 2.0f, mid), new Vector2(hi.x - 1.4f, mid), new Vector2(lo.x + 1.4f, mid + 1.6f), new Vector2(lo.x + 1.4f, mid - 1.6f), new Vector2(hi.x - 1.2f, mid + 1.6f), new Vector2(hi.x - 1.2f, mid - 1.6f), pool + new Vector2(.55f, 0) }; yield return Gather(k => Free_(at[k.id]), k => k.id == 6 ? 0 : Of(k).side == 0 ? 0 : 180, 3.8f, 7);
        phase = "물총"; time = 75; girl = 2; int won = -1; hud.Big("쏴!", .8f, Gold); Snd("ding", .4f); bool rush = false;
        while (won < 0) { time -= Time.deltaTime; if (!rush && time < 20) { rush = true; var o = kid.Where(k => (k.id == 1 || k.id == 3 || k.id == 4) && !Of(k).soaked).OrderBy(k => Random.value).FirstOrDefault(); if (o != null) Malhae(o, "막판", true); } Tick_(false); int a = kid.Count(k => !Of(k).kkak && Of(k).side == 0 && !Of(k).soaked), b = kid.Count(k => !Of(k).kkak && Of(k).side == 1 && !Of(k).soaked); hud.Tag($"우리 {a} : {b} 덕배네", $"{Mathf.CeilToInt(time)}초" + (Me_.soaked ? "" : $"   물 {Mathf.CeilToInt(Me_.tank * 100)}%")); if (a == 0) won = 1; else if (b == 0) won = 0; else if (time <= 0) won = kid.Where(k => !Of(k).kkak && Of(k).side == 0).Sum(k => Of(k).wet) <= kid.Where(k => !Of(k).kkak && Of(k).side == 1).Sum(k => Of(k).wet) ? 0 : 1; yield return null; }
        score[won]++; Count(); last = $"{n}판 {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} 남은 {time:0}초, 내가 맞힘 {splashes}, 적심 {soaks}, 펌프 {pumps}, 채움 {refills}, 내 옷 {Me_.wet:0.0}"; phase = "쉼"; talk.Hint(); hud.Big($"{score[0]} 대 {score[1]}", 1.4f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f); foreach (var k in kid) k.a.Face(Of(k).kkak || Of(k).side == won ? 1 : 4); for (float t = 0; t < 1.8f; t += Time.deltaTime) { Tick_(true); yield return null; }
    }
    Vector2 Free_(Vector2 p) { for (int i = 0; i < 40 && Inside(p, .3f); i++) p += Dir(i * 2.4f) * .12f * i * .3f; return p; }
    int hint_ = -1; void Hints() { int h = Me_.soaked ? Me_.full ? 1 : 2 : Me_.tank < .15f ? 3 : 0; if (h == hint_) return; hint_ = h; if (h == 1) talk.Hint("왼쪽 단추", "끼얹기"); else if (h == 2) talk.Hint("E", "대야에서 뜨기"); else if (h == 3) talk.Hint("E", "대야에서 채우기", "왼쪽 단추", "쏘기"); else talk.Hint("왼쪽 단추", "쏘기", "휠", "펌프질", "Space", "빨리 뛰기"); }

    // ── 물 ──
    Vector3 Muzzle(Kid k) { var g = Of(k); return g.body.position + g.body.forward * ap * (g.big ? .26f : .13f) * k.scale + g.body.up * .024f; }
    void Shoot(Kid k, float dt)
    {
        var g = Of(k); if (g.tank <= 0 || g.soaked || g.fill > 0) return; if (!g.big && (g.on += dt) % .42f > .20f) return; g.str += dt * 52; float v = g.big ? Mathf.Lerp(2.4f, 9.6f, Mathf.Sqrt(g.press)) : 6.4f; g.tank = Mathf.Max(0, g.tank - dt * (g.big ? .078f : .095f)); g.press = Mathf.Max(0, g.press - dt * .26f); var d = g.body.forward * ap; var m = Muzzle(k); while (g.str > 1) { g.str -= 1; if (drops.Count < 560) drops.Add(new Drop { p = m + d * v * Random.value * dt, v = d * v * R(.96f, 1.03f) + Random.insideUnitSphere * v * .018f + k.a.transform.TransformDirection(Vector3.zero), by = k.id }); }
        g.cool -= dt; if (g.cool <= 0) { g.cool = .11f; Sfx.Play(ear, Chik, (.10f + .22f * (g.big ? g.press : .6f)) * Near(k), R(.9f, 1.12f) + (g.big ? .25f * (1 - g.press) : .3f)); if (k == My) Rumble(.12f, .05f); }
    }
    void Pump(Kid k) { var g = Of(k); if (!g.big || g.soaked || g.pump > .3f || g.press > .99f) return; g.pump = 1; g.press = Mathf.Min(1, g.press + .15f); Sfx.Play(ear, Syuk, .45f * Near(k), .85f + .4f * g.press); if (k == My) { pumps++; Rumble(.25f, .04f); if (g.press > .99f) Snd("tok", .25f, 1.5f); } }
    void Flow(float dt)
    {
        int n = 0; for (int i = drops.Count - 1; i >= 0; i--)
        {
            var d = drops[i]; d.t += dt; d.v += Vector3.down * 9.8f * dt; d.v *= Mathf.Exp(-.35f * dt); d.p += d.v * dt; bool gone = d.t > 1.8f; var q = L(d.p); var p = new Vector2(q.x, q.z); float h = d.p.y - stage.position.y;
            if (h < .01f) { gone = true; if (Random.value < .5f) Wet_(d.p, R(.10f, .22f)); if (Random.value < .12f) puffs.Water(new Vector3(q.x, .02f, q.z), 1); }
            else { for (int w = 0; w < walls.Count && !gone; w++) { var b = walls[w]; if (h < tall[w] && Mathf.Abs(p.x - b.x) < b.z && Mathf.Abs(p.y - b.y) < b.w) gone = true; } if (d.t > .02f) foreach (var k in kid) { if (k.id == d.by || gone) continue; float top = 1.22f * k.scale - k.f.crouch + k.f.hop; if (h > top || (k.m.p - p).sqrMagnitude > .042f) continue; gone = true; Soak(k, .0037f, kid[d.by]); if (Random.value < .35f) puffs.Water(q, 2); } }
            if (gone) { drops[i] = drops[drops.Count - 1]; drops.RemoveAt(drops.Count - 1); } else drops[i] = d;
        }
        foreach (var d in drops) { if (n >= pt.Length) break; float s = .042f + .045f * d.t; pt[n].position = d.p; pt[n].velocity = d.v; pt[n].startSize = s; pt[n].startColor = new Color(.80f, .93f, 1, .92f); pt[n].startLifetime = 1; pt[n].remainingLifetime = .9f; n++; } jet.SetParticles(pt, n);
    }
    void Wet_(Vector3 at, float s) { var e = new ParticleSystem.EmitParams { position = new Vector3(at.x, stage.position.y + .012f, at.z), startSize = s * 1.6f, startColor = new Color(.30f, .21f, .11f, .75f), applyShapeToPosition = false, rotation = R(0, 360) }; spot.Emit(e, 1); }
    void Soak(Kid k, float a, Kid by)
    {
        var g = Of(k); if (g.kkak) { g.fuss = .5f; return; } if (g.soaked || phase != "물총") return; if (by != null && Of(by).side == g.side && !Of(by).kkak) a *= .4f; g.wet += a; g.hit = .5f; if (by == My && g.side == 1) splashes++; Dye(k); if (g.fuss <= 0) { g.fuss = R(.8f, 1.6f); k.a.Face(3); k.a.Kick(1, .5f); if (k != My && Random.value < .4f) Oechyeo(k, "젖음"); if (k == My) { cam.Shake(.12f); Rumble(.35f, .1f); Snd("splash", .22f, 1.4f); } }
        if (g.wet >= 1) { g.wet = 1; g.soaked = true; g.full = false; g.fill = 0; g.body.gameObject.SetActive(false); g.cup.gameObject.SetActive(true); Sfx.Play(ear, Chwak, .8f * Near(k)); k.a.Face(4); if (by == My) { soaks++; Snd("ting", .5f); } else if (k == My) Snd("aww", .5f); if (k != My) Malhae(k, "쫄딱", by == My); else if (by != null) StartCoroutine(After(.5f, () => Malhae(by, "나쫄딱", true))); }
    }
    // 바가지로 끼얹기. 가깝고 앞에 있을수록 많이 젖음
    void Splash(Kid k, float a)
    {
        var g = Of(k); g.full = false; g.wind = -1; var f = k.m.Fore; Sfx.Play(ear, Chwak, .9f * Near(k), R(.92f, 1.08f)); k.a.Kick(1, -.7f); var o = W(new Vector3(k.m.p.x, .85f, k.m.p.y)); var fw = stage.TransformDirection(F3(f)); for (int i = 0; i < 70 && drops.Count < 590; i++) drops.Add(new Drop { p = o + fw * .3f, v = Quaternion.AngleAxis(R(-24, 24), Vector3.up) * fw * R(2.6f, 5.6f) + Vector3.up * R(.6f, 2.2f), by = k.id, t = .3f });
        foreach (var e in kid) { if (e == k || Of(e).kkak || !g.kkak && Of(e).side == g.side) continue; var d = e.m.p - k.m.p; float q = d.magnitude; if (q > 2.0f || Vector2.Dot(d.normalized, f) < .72f) continue; Soak(e, a * Mathf.Lerp(1, .35f, q / 2.0f), k); } for (int i = 0; i < 8; i++) Wet_(o + fw * R(.6f, 2) + Random.insideUnitSphere * .4f, R(.2f, .5f)); if (k == My) { cam.Shake(.3f); Rumble(.7f, .12f); }
    }

    // ── 한 박자 ──
    void Tick_(bool calm)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); if (!calm) Hints(); foreach (var k in kid)
        {
            var g = Of(k); k.want = Vector2.zero; g.wFire = g.wPump = g.wFill = g.wThrow = false; g.hit -= dt; g.fuss -= dt; g.tick -= dt; g.react -= dt; g.pump = Mathf.MoveTowards(g.pump, 0, dt * 7); if (g.fuss <= 0 && !g.soaked && !calm) k.a.Face(0);
            if (k == My) { Turn_(MouseOn ? .8f : 1); if (!calm) { My.want = Keys(On(Key.Space) && leg[0].wind > .05f ? 4.3f : 3.1f); g.wFire = MouseOn; g.wPump = Down(Key.R) || Pad.Ms != null && Mathf.Abs(Pad.Ms.scroll.ReadValue().y) > .1f; g.wFill = Pad.Kb != null && Pad.Kb.eKey.isPressed || Pad.Gm != null && Pad.Gm.buttonWest.isPressed; g.wThrow = MouseHit; g.pitch = Mathf.Lerp(g.pitch, lookP + .10f, 1 - Mathf.Exp(-22 * dt)); Breath(My, My.want.magnitude > 3.5f, dt); Hurdle(My, dt); } }
            else if (!calm) Think(k, dt);
            bool near = (k.m.p - pool).magnitude < .95f; bool fill = g.wFill && near && !g.kkak && (g.soaked ? !g.full : g.tank < .97f); if (fill) { if (g.fill == 0 && k != My && Random.value < .3f) Malhae(k, "물뜨러"); k.want = Vector2.zero; g.fill += dt; if (Time.frameCount % 13 == 0) Sfx.Play(ear, Kkol, .30f * Near(k), R(.85f, 1.2f)); if (g.soaked) { if (g.fill > .55f) { g.full = true; Snd("splash", .3f * Near(k), 1.1f); } } else { g.tank = Mathf.Min(1, g.tank + dt * .60f); if (g.tank >= 1 && k == My) refills++; } } else g.fill = 0;
            if (g.wPump) Pump(k); if (g.wFire && !fill && !calm) Shoot(k, dt); else { g.str = 0; g.on = 0; } if (g.soaked && g.full && g.wThrow && g.wind < 0) g.wind = 0; if (g.wind >= 0) { g.wind += dt; if (g.wind > (g.kkak ? .55f : .16f)) Splash(k, g.kkak ? .20f : .30f); k.want *= .3f; }
            Drive(k, dt, 14); if (k == My) Aim(My.m, MouseOn || My.want.sqrMagnitude < .2f || g.wind >= 0 ? Ahead : My.want, dt, 14); else Aim(k.m, fill ? pool - k.m.p : g.wFire || g.wPump && g.prey != null || g.wind >= 0 || g.kkak ? g.dir : k.want, dt, 9);
            k.f.crouch = Mathf.MoveTowards(k.f.crouch, fill ? .26f : 0, dt * 2.2f); k.f.lean = Mathf.Lerp(k.f.lean, fill ? 22 : g.wind > .1f ? -8 : 0, 1 - Mathf.Exp(-12 * dt)); if (k != My) { k.f.lookWide = 160; k.f.lookRange = 14; k.f.look = g.prey?.a.Head; } Pose(k, dt); Hold(k, dt, fill);
        }
        if (Me_.tank > .4f) dry_ = false; else if (!calm && !dry_ && Me_.tank <= .01f && !Me_.soaked) { dry_ = true; var o = kid.Where(k => Of(k).side == 1 && !Of(k).kkak && !Of(k).soaked).OrderBy(k => Gap(k, My)).FirstOrDefault(); if (o != null && Gap(o, My) < 3.5f) Malhae(o, "물없음"); }
        Bump(); Flow(dt); Kkak(dt, calm); hold_ = MouseOn; View(dt); foreach (var k in kid) Hold(k, 0, Of(k).fill > 0);
    }
    // 물총이랑 바가지. 어깨에서 재서 듦(발에서 재면 뛸 때 윗몸이 앞으로 나와서 배 속에 들어감). 큰 물총은 팔이 짧아 펌프까지 안 닿으니 왼쪽 어깨를 앞으로 내밀고, 뛸 땐 가슴 앞에 비껴 듦
    // 카메라가 어깨 옆에 있어서, 화면 한가운데 있는 것까지의 거리에 맞춰 총을 안쪽으로 틂
    float gyeoZ = 4; Vector3 Gyeonyang(Vector3 e, Vector3 d, float dt)
    {
        float z = 5; foreach (var o in kid) { if (o == My || Of(o).side == Me_.side || Of(o).kkak) continue; var q = new Vector3(o.m.p.x, .8f, o.m.p.y) - AimFrom; float u = Vector3.Dot(q, AimDir); if (u > 1.2f && u < z && (q - AimDir * u).magnitude < .5f) z = u; }
        gyeoZ = Mathf.Lerp(gyeoZ, z, 1 - Mathf.Exp(-12 * dt)); var a = W(AimFrom + AimDir * gyeoZ) - e; a.y = 0; var b = d; b.y = 0; return Quaternion.AngleAxis(Mathf.Clamp(Vector3.SignedAngle(b, a, Vector3.up), -25, 25), Vector3.up) * d;
    }
    float ap;      // 총구 쪽이 모형에서 +z인지 -z인지. 거꾸로 알고 놓아서 총구가 내 배를 보고 있었음
    void Hold(Kid k, float dt, bool fill)
    {
        var g = Of(k); var a = k.a; var T = a.transform; float s = k.scale; if (!g.mj) g.mj = k.f.GetComponentInChildren<Momjit>(); bool gun = g.body && !g.soaked; if (ap == 0 && g.body) { var b = g.body.GetComponent<MeshFilter>().sharedMesh.bounds; ap = Mathf.Sign(b.center.z); }
        if (dt > 0 || !g.qOk) { float r = Mathf.Clamp01((k.m.Speed - 2.2f) / 1.5f) * (g.wFire ? 0 : 1); g.ru = Mathf.MoveTowards(g.ru, r, dt * 7); g.bl = Mathf.MoveTowards(g.bl, gun && g.big && phase != "모임" ? (1 - g.ru) * 38 : 0, dt * 200); g.q = T.rotation; g.qOk = true; T.rotation = g.q * Quaternion.Euler(0, g.bl, 0); }
        Vector3 R_ = g.q * Vector3.right, F = g.q * Vector3.forward, e = T.TransformPoint(DwiTtara.Eokkae(a)); if (gun)
        {
            float run = g.ru; var d = Quaternion.AngleAxis(-g.pitch * Mathf.Rad2Deg * (1 - run) + (fill ? 38 : 0) + (g.big ? -20 : 16) * run, R_) * F; if (g.big) d = Quaternion.AngleAxis(-38 * run, Vector3.up) * d; if (k == My && third && run < .5f) d = Gyeonyang(e, d, dt); var p = e + (Vector3.up * (-.065f - (fill ? .10f : 0)) + F * Mathf.Lerp(.215f, g.big ? .170f : .20f, run) + R_ * (g.big ? Mathf.Lerp(.015f, .055f, run) : .075f)) * s; if (g.br == null) g.br = g.body.GetComponentsInChildren<Renderer>(); foreach (var r in g.br) r.forceRenderingOff = g.skin[0].forceRenderingOff; if (g.wFire) p += Random.insideUnitSphere * .0016f; g.body.SetPositionAndRotation(p, Quaternion.LookRotation(d * ap, Quaternion.AngleAxis(run * -14, d) * Vector3.up)); g.body.localScale = Vector3.one * s; float pu = Mathf.Sin(g.pump * Mathf.PI); if (g.slide) g.slide.localPosition = new Vector3(0, 0, -ap * (.015f + .024f * pu)); var U = g.body.up; var Ri = g.body.right * ap;
            a.reach = p + (-d * (g.big ? .057f : .040f) - U * .036f + Ri * .019f) * s; a.reachW = 1; if (g.big) { a.reach2 = p + (d * (.106f - .024f * pu) - U * .034f - Ri * .020f) * s; a.reachW2 = 1; if (g.mj) { g.mj.Son[1] = Quaternion.Inverse(T.rotation) * (U * .6f + Ri * .8f); g.mj.SonW[1] = .6f; } } else { a.reachW2 = Mathf.MoveTowards(a.reachW2, 0, dt * 5); Jwin.Jap(a, 0, g.body, new Vector3(0, -.028f, -.042f * ap), new Vector3(0, .95f, .24f * ap), .0135f); }
        }
        else { if (g.body) Jwin.No(a, 0); if (g.mj) g.mj.SonW[1] = 0; float w = g.wind < 0 ? 0 : Mathf.Clamp01(g.wind / (g.kkak ? .45f : .12f)); var q = g.q * Quaternion.Euler(fill ? 40 : -10 * w, 0, 0); var p = e + (Vector3.up * (fill ? -.30f : Mathf.Lerp(-.12f, -.02f, w)) + F * (fill ? .17f : Mathf.Lerp(.17f, .0f, w)) + R_ * Mathf.Lerp(.09f, .25f, w)) * s; g.cup.SetPositionAndRotation(p + q * new Vector3(0, -.02f, .150f) * s, q); g.cup.localScale = Vector3.one * s; g.cup.GetChild(1).gameObject.SetActive(g.full || g.kkak && g.cool <= 0); a.reach = p + R_ * .012f * s; a.reachW = 1; a.reachW2 = Mathf.MoveTowards(a.reachW2, 0, dt * 5); }
    }
    // 자리로 걸어가는 동안에도 들고 감. 안 하면 물총이 바닥이나 있던 자리에 떠 있음
    void LateUpdate() { if (phase == "모임" && gu[0] != null && gu[0].body) foreach (var k in kid) { var g = Of(k); g.bl = 0; if (g.body) { if (k.a.reachW < .5f) g.nae = .22f; g.nae -= Time.deltaTime; g.body.gameObject.SetActive(g.nae <= 0); } Hold(k, Time.deltaTime, false); } }
    // 덕순이. 대야 옆에 서서 가까이 온 사람한테 뿌리고 다시 뜸
    void Kkak(float dt, bool calm)
    {
        var k = kid[6]; var g = Of(k); girl -= dt; g.cool -= dt; if (calm) return; var t = kid.Where(q => q != k && !Of(q).soaked).OrderBy(q => (q.m.p - k.m.p).sqrMagnitude).FirstOrDefault(); if (t == null) return; var d = t.m.p - k.m.p; if (g.wind < 0) g.dir = d.normalized; g.prey = t; if (girl <= 0 && g.wind < 0 && d.magnitude < 1.65f) { g.wind = 0; girl = 3.4f; g.cool = 2.6f; if (Random.value < .3f) Malhae(k, t == Deok ? "오빠한테" : "물벼락"); }
    }

    // ── 애들 머리 ──
    float Range(Gun g) => g.big ? 1.2f + 3.4f * Mathf.Sqrt(g.press) : 2.5f;
    void Think(Kid k, float dt)
    {
        var g = Of(k); if (g.kkak) { var to = pool + new Vector2(.62f, .1f) - k.m.p; k.want = to.magnitude > .12f ? to.normalized * Mathf.Min(1.6f, to.magnitude * 4) : Vector2.zero; return; } if (!g.soaked && g.big && g.tank <= .02f || !g.soaked && !g.big && g.tank <= .02f || g.soaked && !g.full || g.fill > 0) { var d = pool - k.m.p; float hot = girl; if (d.magnitude < .85f) { g.wFill = true; return; } bool wait = hot < .5f && d.magnitude < 2.4f && k.skill > .4f && Of(kid[6]).wind < 0; k.want = Steer(k, wait ? Turn90(d.normalized) : d.normalized, .5f, kid.Where(q => !Of(q).kkak && Of(q).side != g.side)) * (wait ? 1.6f : 3.4f); g.dir = k.want.normalized; Hurdle(k, dt); return; }
        var foes = kid.Where(q => !Of(q).kkak && Of(q).side != g.side && !Of(q).soaked).ToList(); if (foes.Count == 0) return; if (g.prey == null || Of(g.prey).soaked || g.tick <= 0) { g.tick = R(1.2f, 2.6f); g.prey = foes.OrderBy(q => Gap(k, q) + (See(k.m.p, q.m.p, .8f) ? 0 : 2) - Of(q).wet * 1.2f + R(0, 1.5f)).First(); g.goal = Dir(R(0, 6.28f)); g.react = Mathf.Lerp(.5f, .1f, k.skill); }
        var e = g.prey; var to_ = e.m.p - k.m.p; float gap = to_.magnitude; bool see = See(k.m.p, e.m.p, .8f); float rng = Range(g); if (g.soaked) { k.want = Steer(k, to_ / gap, 0, null) * 3.5f; g.dir = to_ / gap; if (gap < 1.35f) g.wThrow = true; Hurdle(k, dt); return; }
        bool dryUp = g.big && g.press < .25f; if (g.big && (dryUp || g.press < .8f && (!see || gap > rng + .4f)) && Random.value < dt * Mathf.Lerp(3.5f, 6.5f, k.skill)) g.wPump = true;
        // 가까우면 옆으로 돌면서 쏘고, 맞고 있거나 힘이 없으면 물러남
        float keep = Mathf.Min(rng * .72f, 2.5f); var side = Turn90(to_ / gap) * (Vector2.Dot(g.goal, Turn90(to_)) > 0 ? 1 : -1); bool back = dryUp && gap < 3.4f || g.hit > 0 && g.wet > Of(e).wet + .15f; var way = back ? -to_ / gap + side * .5f : gap > keep + .4f || !see ? to_ / gap + side * .25f : gap < keep - .5f ? -to_ / gap * .6f + side : side; k.want = Steer(k, way.normalized, back ? .8f : .12f, foes) * (back ? 3.7f : see && gap < rng ? 2.0f : 3.0f); if (back) Hurdle(k, dt);
        g.dir = Vector2.Lerp(g.dir, (to_ + e.m.v * Mathf.Lerp(0, .22f, k.skill)).normalized, 1 - Mathf.Exp(-Mathf.Lerp(3, 9, k.skill) * dt)).normalized; float v = g.big ? Mathf.Lerp(2.4f, 9.6f, Mathf.Sqrt(g.press)) : 6.4f, fly = gap / Mathf.Max(1, v); float up = .5f * 9.8f * fly * fly - .10f; g.wantPitch = Mathf.Clamp(Mathf.Atan2(up, gap), -.35f, .45f) + Mathf.Sin(Time.time * 3 + k.id * 2) * Mathf.Lerp(.10f, .02f, k.skill); g.pitch = Mathf.Lerp(g.pitch, g.wantPitch, 1 - Mathf.Exp(-8 * dt)); if (see && gap < rng * 1.1f && g.react <= 0 && g.tank > 0 && Vector2.Dot(g.dir, k.m.Fore) > .85f - .3f) g.wFire = !(dryUp && gap > 1.6f);
    }

    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kR = kQ = kE = false; if (phase != "물총" || Me_ == null) return; var g = Me_; float sk = My.skill; My.skill = skill; var dir = g.dir; float p = g.pitch; Think(My, Time.deltaTime); My.skill = sk; var want = My.want; My.want = Vector2.zero; g.pitch = p; kR = g.wPump; kE = g.wFill; press = g.wFire || g.wThrow; if (want.magnitude > .3f) Press(want.normalized); mv = LookTo(g.dir, g.wantPitch - .10f);
    }
}
