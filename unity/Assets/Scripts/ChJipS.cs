using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 째깍. 다이얼이나 톱니에서 나는 작은 소리
static class Jjae { public static AudioClip C => Sfx.New("째깍", .035f, (t, r) => ((float)r.NextDouble() * 2 - 1) * Mathf.Exp(-t * 420) * .8f + Mathf.Sin(t * 2700 * 6.283f) * Mathf.Exp(-t * 260) * .35f); }

// 장롱 스티커. 과자에서 모은 것을 꺼내 돌려 가며 붙이고 문질러 모서리를 눕힘. 살살 떼면 깨끗하고 확 떼면 찢어지거나 하얀 자국이 남음. 자국은 손톱으로 긁어냄
public class Jangrong : Ch
{
    const float DX = 4.065f, R_ = .042f, Hx = .21f, Lo = .76f, Hi = 1.17f; const int PX = 128, G = 14; static readonly int Map = Shader.PropertyToID("_BaseMap");
    class Sti { public int kind; public Vector2 at; public float rot, soft; public readonly float[] lift = new float[4]; public bool whole = true, old; public Color32[] px; public Texture2D tex; public Material m; public Transform t; public Mesh mesh; public float left = 1; }
    static readonly List<Sti> all = new List<Sti>(); static bool loaded; static string saved; static readonly Color32[][] art = new Color32[12][]; AudioSource scr; Transform mom; int pick = -1; float curve;

    static Vector3 Door(Vector2 p, float off) => V(DX + p.x, .425f - off, p.y); static readonly Quaternion Face_ = Quaternion.LookRotation(Vector3.back, Vector3.up);
    void Start()
    {
        near = .5f; scr = Loop(Sfx.New("긁적", 1.1f, (t, r) => { float x = Rnd(r); g1 += (x - g1) * .42f; g2 += (g1 - g2) * .12f; return (g1 - g2) * (.4f + .6f * Mathf.Abs(Mathf.Sin(t * 61))) * .8f; })); scr.volume = 0; mom = new GameObject("엄마 목소리").transform; mom.position = V(3.62f, .40f, 1.34f);
        all.Clear(); if (!loaded) { loaded = true; saved = Purse.memo ? "" : PlayerPrefs.GetString("장롱", ""); } if (saved == "") { Old(2, new Vector2(-.13f, 1.09f), -11, false); Old(8, new Vector2(.12f, .84f), 9, false); Old(5, new Vector2(.02f, 1.02f), 4, true); } else foreach (var w in saved.Split('|')) Load(w);
    }
    static float g1, g2;
    void Old(int k, Vector2 at, float rot, bool torn) { var s = New(k); s.at = at; s.rot = rot; s.old = true; for (int i = 0; i < 4; i++) s.lift[i] = i == k % 4 ? .35f : 0; for (int i = 0; i < s.px.Length; i++) { var c = s.px[i]; if (torn) { int x = i % PX, y = i / PX; bool keep = y < 46 + 9 * Mathf.PerlinNoise(x * .09f, 3) && x > 20; s.px[i] = keep ? c : Scrap(x, y, c.a, .7f); } else s.px[i] = new Color32((byte)(c.r * .93f + 12), (byte)(c.g * .90f + 14), (byte)(c.b * .78f + 22), c.a); } if (torn) s.whole = false; s.tex.SetPixels32(s.px); s.tex.Apply(); Put_(s); all.Add(s); Order(); }
    // 하얗게 남은 종이. 결이 있어서 고르지 않음
    static Color32 Scrap(int x, int y, byte a, float k) { float n = Mathf.PerlinNoise(x * .11f + 7, y * .05f) * .6f + Mathf.PerlinNoise(x * .33f, y * .27f + 9) * .4f; float v = Mathf.SmoothStep(0, 1, (n - (1 - k) * .62f) * 5); return new Color32(240, 236, 226, (byte)(a * Mathf.Clamp01(v) * .93f)); }

    static Color32[] Art(int k)
    {
        if (art[k] != null) return art[k]; var rt = RenderTexture.GetTemporary(PX, PX, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var was = RenderTexture.active; Graphics.Blit(Stuff.One.jang, rt, new Vector2(.125f, .125f), new Vector2((1024 + k % 4 * 256) / 2048f, 1 - (k / 4 + 1) * 256 / 2048f)); RenderTexture.active = rt; var x = new Texture2D(PX, PX, TextureFormat.RGBA32, false); x.ReadPixels(new Rect(0, 0, PX, PX), 0, 0); x.Apply(); RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt); var p = x.GetPixels32(); Destroy(x);
        for (int i = 0; i < p.Length; i++) { float dx = i % PX - PX / 2 + .5f, dy = i / PX - PX / 2 + .5f, d = Mathf.Sqrt(dx * dx + dy * dy); p[i].a = (byte)(255 * Mathf.Clamp01(PX * .485f - d)); } return art[k] = p;
    }
    static Sti New(int k)
    {
        var s = new Sti { kind = k, px = (Color32[])Art(k).Clone() }; s.tex = new Texture2D(PX, PX, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 8 }; s.tex.SetPixels32(s.px); s.tex.Apply(); s.m = new Material(Stuff.One.filmMat); s.m.SetColor("_BaseColor", Color.white); s.m.SetTexture(Map, s.tex); s.m.SetFloat("_Smoothness", .52f); s.m.SetFloat("_ZWrite", 1); s.t = new GameObject("스티커 " + k).transform; s.mesh = new Mesh(); s.mesh.MarkDynamic();
        int w = G + 1, n = w * w; var uv = new Vector2[n * 2]; var tr = new List<int>(); for (int y = 0; y <= G; y++) for (int x = 0; x <= G; x++) { int i = y * w + x; uv[i] = new Vector2(x / (float)G, y / (float)G); uv[n + i] = uv[i]; if (x < G && y < G) { tr.AddRange(new[] { i, i + w, i + 1, i + 1, i + w, i + w + 1 }); } } s.mesh.vertices = new Vector3[n * 2]; s.mesh.uv = uv; s.mesh.subMeshCount = 2; s.mesh.SetTriangles(tr, 0); for (int i = 0; i < tr.Count; i += 3) { (tr[i + 1], tr[i + 2]) = (tr[i + 2], tr[i + 1]); tr[i] += n; tr[i + 1] += n; tr[i + 2] += n; } s.mesh.SetTriangles(tr, 1);
        var back = new Material(s.m); back.SetTexture(Map, Round_); back.SetFloat("_Smoothness", .2f); s.t.gameObject.AddComponent<MeshFilter>().sharedMesh = s.mesh; s.t.gameObject.AddComponent<MeshRenderer>().sharedMaterials = new[] { s.m, back }; Bend(s, default, 9, 0); return s;
    }
    static Texture2D round; static Texture2D Round_ { get { if (!round) { round = new Texture2D(PX, PX, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var p = new Color32[PX * PX]; for (int i = 0; i < p.Length; i++) p[i] = new Color32(244, 242, 236, Art(0)[i].a); round.SetPixels32(p); round.Apply(); } return round; } }

    // 종이를 원통에 감은 것처럼 휨. d는 들리는 쪽, s0보다 바깥이 말려 올라감. 뗄 때는 접혀서 넘어감
    static Vector3 Roll(Vector3 p, Vector2 d, float s0, float r) { float s = p.x * d.x + p.y * d.y, e = s - s0; if (e <= 0) return p; float a = e / r, to = a < Mathf.PI ? r * Mathf.Sin(a) : -(e - Mathf.PI * r), up = a < Mathf.PI ? r * (1 - Mathf.Cos(a)) : 2 * r; float m = to - e; return new Vector3(p.x + d.x * m, p.y + d.y * m, p.z - up); }
    static readonly Vector2[] Cor = { new Vector2(.707f, .707f), new Vector2(-.707f, .707f), new Vector2(-.707f, -.707f), new Vector2(.707f, -.707f) };
    static void Bend(Sti s, Vector2 d, float s0, float arch)
    {
        int w = G + 1, n = w * w; var v = s.mesh.vertices; for (int y = 0; y <= G; y++) for (int x = 0; x <= G; x++) { var p = new Vector3((x / (float)G - .5f) * 2 * R_, (y / (float)G - .5f) * 2 * R_, 0); if (s0 < 5) p = Roll(p, d, s0, .0085f); else for (int c = 0; c < 4; c++) if (s.lift[c] > .01f) p = Roll(p, Cor[c], R_ * (1 - .62f * s.lift[c]), .020f); if (arch != 0) p.z -= arch * (1 - p.x * p.x / (R_ * R_)); int i = y * w + x; v[i] = p; v[n + i] = p + Vector3.forward * .00025f; } s.mesh.vertices = v; s.mesh.RecalculateNormals(); s.mesh.RecalculateBounds();
    }
    void Put_(Sti s) { int i = all.IndexOf(s); if (i < 0) i = all.Count; s.t.SetPositionAndRotation(Door(s.at, .0012f + i * .0004f), Face_ * Quaternion.Euler(0, 0, s.rot)); Bend(s, default, 9, 0); }
    void Order() { for (int i = 0; i < all.Count; i++) { int q = 3000 + i * 2; foreach (var m in all[i].t.GetComponent<MeshRenderer>().sharedMaterials) m.renderQueue = q; Put_(all[i]); } }
    static void Kill(Sti s) { all.Remove(s); if (s.t) Destroy(s.t.gameObject); Destroy(s.tex); Destroy(s.mesh); }

    // 저장. 자국은 32칸으로 줄여서
    void Keep() { var o = new List<string>(); foreach (var s in all) { string b64 = ""; if (!s.whole) { var q = new byte[1024]; for (int i = 0; i < 1024; i++) { int x = i % 32 * 4 + 2, y = i / 32 * 4 + 2; var c = s.px[y * PX + x]; bool white = c.r == 240 && c.g == 236; q[i] = (byte)((white ? 0 : 128) | c.a >> 1); } b64 = System.Convert.ToBase64String(q); } var f = System.Globalization.CultureInfo.InvariantCulture; o.Add(string.Join(",", s.kind, s.at.x.ToString("F3", f), s.at.y.ToString("F3", f), s.rot.ToString("F0", f), s.old ? 1 : 0, s.lift[0].ToString("F1", f), s.lift[1].ToString("F1", f), s.lift[2].ToString("F1", f), s.lift[3].ToString("F1", f), b64)); } saved = o.Count == 0 ? "-" : string.Join("|", o); if (!Purse.memo) { PlayerPrefs.SetString("장롱", saved); PlayerPrefs.Save(); } }
    void Load(string w)
    {
        var q = w.Split(','); if (q.Length < 10) return; var f = System.Globalization.CultureInfo.InvariantCulture; float F(int i) => float.Parse(q[i], f); var s = New(int.Parse(q[0])); s.at = new Vector2(F(1), F(2)); s.rot = F(3); s.old = q[4] == "1"; for (int i = 0; i < 4; i++) s.lift[i] = F(5 + i); if (s.old) for (int i = 0; i < s.px.Length; i++) { var c = s.px[i]; s.px[i] = new Color32((byte)(c.r * .93f + 12), (byte)(c.g * .90f + 14), (byte)(c.b * .78f + 22), c.a); }
        if (q[9] != "") { s.whole = false; var d = System.Convert.FromBase64String(q[9]); for (int y = 0; y < PX; y++) for (int x = 0; x < PX; x++) { int c = d[Mathf.Clamp((int)(y / 4f + Mathf.PerlinNoise(x * .3f, y * .3f) - .5f), 0, 31) * 32 + Mathf.Clamp((int)(x / 4f + Mathf.PerlinNoise(y * .3f, x * .3f + 5) - .5f), 0, 31)]; int i = y * PX + x; float a = (c & 127) * 2; if ((c & 128) == 0) s.px[i] = new Color32(240, 236, 226, (byte)Mathf.Min(s.px[i].a, a)); else s.px[i].a = (byte)Mathf.Min(s.px[i].a, a); } } s.tex.SetPixels32(s.px); s.tex.Apply(); all.Add(s); Order();
    }

    static readonly Acting.Pose Lean = new Acting.Pose().Hip(0, -.02f, .01f, 8).Back(6, 0, 0, 4, 0, 0).Head(6).Hand(.14f, .80f, .22f, -.13f, .44f, .10f).Elbow(1, .6f, .2f, .1f).Foot(.02f, 0, .02f, -.02f, 0, -.02f).Tip(0, 0, 8, -8);
    int Have(int from, int step) { for (int i = 1; i <= 12; i++) { int k = ((from + i * step) % 12 + 12) % 12; if (Purse.stick[k] > 0) return k; } return -1; } int Sum { get { int n = 0; _ = Purse.Sticks; foreach (int q in Purse.stick) n += q; return n; } }
    static readonly string[] Nm = { "쿵쾅이", "달멍이", "고철이", "흐물이", "개굴왕", "심통이", "먹물이", "땀돌이", "송이", "찌릿이", "꿀꿀이", "황금용" };
    Sti held; float turn; Vector2 pen = new Vector2(.02f, .98f);
    Sti Under(Vector2 p, float r = R_) { for (int i = all.Count - 1; i >= 0; i--) if (all[i].t.gameObject.activeSelf && Vector2.Distance(all[i].at, p) < r) return all[i]; return null; }
    void Hints(Sti u) { if (held != null) t.talk.Hint("왼쪽 단추", "붙이기", "A D", "돌리기", "Q", "넣기"); else if (u == null) t.talk.Hint("E", Sum > 0 ? $"스티커 꺼내기 {Sum}장" : "스티커 꺼내기", "Esc", "그만"); else if (u.whole) t.talk.Hint("왼쪽 단추 꾹", "문지르기", "오른쪽 단추 꾹", "살살 떼기", "Space", "입김 불기"); else t.talk.Hint("왼쪽 단추 꾹", "손톱으로 긁기", "Esc", "그만"); }

    protected override IEnumerator Do()
    {
        if (Robot && Sum == 0) { Purse.stick[4] = 2; Purse.stick[11] = 1; } me.Go(Lean, 3); void Eye(float x) { var cam = V(DX + .43f + x * .55f, -.17f, 1.09f); var see = V(DX + .015f + x * .55f, .425f, .95f); t.cam.shot = new Pose(cam, Quaternion.LookRotation(see - cam)); t.cam.shotFov = 39; t.cam.shooting = true; } float ex = pen.x; Eye(ex); t.talk.low = true; Sti u = null, last = null; bool wasHeld = false; float s = 0, breath = 0, moved = 0; int put = 0, bot = 0; float bt = 0; var flat = T.position.y; Vector2 old = pen; pen = new Vector2(.02f, .95f); me.reach = me.Palm; Hints(null); if (Sum == 0 && !Robot) Say("스티커 들어 있는 과자 사 올걸."); bool mid = false;
        while (true)
        {
            yield return null; float d = Mathf.Min(dt, .05f); s += dt; bt += dt; var m = Two_(Drag(Door(pen, 0), Vector3.forward), V(1, 0), Vector3.up) + (held == null ? Pad.Move * dt * .3f : new Vector2(0, Pad.Move.y) * dt * .3f); bool hit = Pad.Hit && !Pad.Fire, click = Pad.Click && !Pad.Fire, tear = Pad.Dash && !Shift, use = Pad.Use, put0 = Pad.Again, blow = Pad.Fire; float tw = held != null ? Pad.Move.x : 0; Vector2? to = null;
            if (Robot) { m = Vector2.zero; hit = click = tear = use = blow = false; switch (bot) { case 0: if (bt > .6f) { use = true; bot++; bt = 0; } break; case 1: to = new Vector2(-.02f, .90f); tw = bt < .7f ? 1 : 0; if (bt > 1.2f) { click = true; bot++; bt = 0; } break; case 2: hit = true; to = new Vector2(-.02f, .90f) + new Vector2(Mathf.Cos(bt * 7), Mathf.Sin(bt * 7)) * .024f; if (bt > 1.6f) { bot++; bt = 0; } break; case 3: to = new Vector2(-.13f, 1.09f); if (bt > .6f) { bot++; bt = 0; tear = true; } break; case 4: to = new Vector2(.12f, .84f); if (bt > .9f) { bot++; bt = 0; tear = true; } break; case 5: to = new Vector2(.02f, 1.02f) + new Vector2(Mathf.Sin(bt * 11) * .028f, -.026f + .052f * Mathf.PingPong(bt * .6f, 1)); hit = bt > .4f; if (bt > 4.5f) { bot++; } break; default: goto done; } if (to is Vector2 q0) pen = Vector2.MoveTowards(pen, q0, dt * .55f); }
            old = pen; pen += m; if (Robot) moved = .25f; pen.x = Mathf.Clamp(pen.x, -Hx, Hx); pen.y = Mathf.Clamp(pen.y, Lo, Hi); moved = Mathf.Lerp(moved, Robot && to == null ? 0 : Mathf.Max(m.magnitude / Mathf.Max(dt, .004f), Robot ? .3f : 0), 1 - Mathf.Exp(-16 * d)); u = held == null ? Under(pen) : null; if (u != last || held != null != wasHeld) { last = u; wasHeld = held != null; Hints(u); }
            Eye(ex = Mathf.Lerp(ex, pen.x, 1 - Mathf.Exp(-3 * d))); var fp = T.position; var want = V(DX + pen.x - .20f, .425f - .315f); want.y = flat; T.position = Vector3.Lerp(fp, want, 1 - Mathf.Exp(-5 * d)); float off = held != null ? .040f : hit && u != null ? .004f : .030f; var tip = Door(pen, off); if (held != null) tip += V(.016f, -.004f, -.030f); me.reach = Vector3.Lerp(me.reach, tip, 1 - Mathf.Exp(-20 * d)); me.reachW = Mathf.MoveTowards(me.reachW, 1, d * 5); me.See(Door(pen, 0), .5f); float vol = 0;
            if (use) { int k = held != null ? Have(held.kind, 1) : Have(pick, 1); if (k < 0) { Say("이제 없네. 과자 또 사 먹어야겠다."); } else { if (held != null) { if (k == held.kind) { Snd("tok", .2f, 1.4f); continue; } Kill(held); held = null; } else { me.reachW = 1; yield return Over(.16f, w => { me.reach = Vector3.Lerp(tip, T.TransformPoint(.14f, .50f, .06f), Ease(w)); }); } pick = k; held = New(k); foreach (var q in held.t.GetComponent<MeshRenderer>().sharedMaterials) q.renderQueue = 3060; Snd("sarak", .35f, 1.5f); Say(Nm[k] + "."); if (!Robot) turn = 0; Hints(null); } }
            if (held != null)
            {
                turn -= tw * 130 * d + Pad.Wheel * 9; curve = Mathf.Lerp(curve, .004f + .004f * Mathf.Clamp01(moved * 2), 6 * d); held.t.SetPositionAndRotation(me.reach - V(.016f, -.004f, -.030f), Face_ * Quaternion.Euler(4, -5, turn)); Bend(held, default, 9, -curve);
                if (put0) { Kill(held); held = null; Snd("sabak", .2f, 1.4f); continue; } if (click) { if (all.Count >= 14) { Say("자리가 없네. 하나 떼고 붙여야겠다."); continue; } var h = held; held = null; var a = h.t.position; var q = h.t.rotation; h.at = pen; h.rot = turn; Purse.Unstick(h.kind); for (int i = 0; i < 4; i++) h.lift[i] = R(.35f, .85f); yield return Over(.09f, w => { h.t.position = Vector3.Lerp(a, Door(h.at, .002f), w * w); me.reach = h.t.position + V(.016f, -.004f, -.030f); }); all.Add(h); Order(); Snd("teok", .45f, 1.5f); Keep(); put++; bt = 0; pen = h.at; if (put == 1) Say("좀 삐뚤어졌나.", "엄마가 여기까지는 안 보겠지."); else if (put == 3 && !Robot) { mid = true; } }
            }
            else if (u != null && u.whole && hit)
            {   // 문지르기. 손이 지나간 모서리가 누움
                bool up0 = false, up1 = false; var rel = Quaternion.Euler(0, 0, -u.rot) * (Vector3)(pen - u.at); for (int i = 0; i < 4; i++) { if (u.lift[i] > .01f) up0 = true; if (Vector2.Distance(rel, Cor[i] * R_ * .72f) < .021f) u.lift[i] = Mathf.Max(0, u.lift[i] - d * Mathf.Min(6, moved * 16)); if (u.lift[i] > .01f) up1 = true; } vol = Mathf.Min(.25f, moved * .5f); if (up0) Bend(u, default, 9, 0); if (up0 && !up1) { for (int i = 0; i < 4; i++) u.lift[i] = 0; Bend(u, default, 9, 0); Snd("tok", .5f, .8f); Snd("teok", .3f, 1.2f); Say("이러면 엄마도 못 떼겠지."); me.Kick(12, 30); Keep(); if (mid) { mid = false; t.talk.Tell(mom, "너 장롱에 또 뭐 붙이니?", false, true); } }
            }
            else if (u != null && !u.whole && hit)
            {   // 손톱으로 긁기
                float left = Scratch(u, pen, moved * d * 34); vol = Mathf.Min(.5f, moved * 1.4f); if (moved > .05f && Time.frameCount % 4 == 0) Spray(Door(pen, .006f), V(R(-.1f, .1f), -.12f, -.2f), .10f, 2, .0035f, .7f, new Color(.95f, .93f, .88f), true); if (left < .035f) { Kill(u); last = null; Keep(); Snd("win", .2f); Say("이제 엄마한테 안 혼나겠다."); Hints(null); if (Robot) { bot = 6; } }
            }
            else if (u != null && u.whole && tear) { scr.volume = 0; yield return Peel(u, bot == 5 ? .5f : .055f); last = null; Hints(null); bt = 0; moved = 0; continue; }
            else if (u != null && u.whole && blow) { breath += dt; me.reachW = Mathf.Lerp(me.reachW, 0, .2f); me.Face(6); if (breath > .15f && Time.frameCount % 5 == 0) Spray(b.Mouth + T.forward * .02f, (Door(u.at, 0) - b.Mouth) * 1.6f, .05f, 1, .03f, .5f, new Color(1, 1, 1, .22f), false); if (breath - dt <= 0) Snd(Voice("하아", 1.1f, 60, 0, .1f), .25f, 1.3f); if (breath > .9f && u.soft == 0) { u.soft = 1; t.MeHan("누나가 입김 불면 잘 떼진댔는데."); } }
            if (!blow && breath > 0) { breath = 0; me.Face(0); } scr.volume = Mathf.Lerp(scr.volume, vol, 1 - Mathf.Exp(-20 * d)); scr.pitch = u != null && u.whole ? .55f : 1 + moved * .3f; if (s > .5f && Pad.Back) break;
        }
        done: scr.volume = 0; if (held != null) { Kill(held); held = null; } me.lookW = 0; me.Face(0); t.talk.Hint(); Keep(); Unshot(); yield return Drop(.2f); me.Go(Acting.Stand, 3); var a0 = T.position; var e0 = stand; e0.y = a0.y; yield return Over(.3f, w => T.position = Vector3.Lerp(a0, e0, Ease(w))); me.Off();
    }
    static bool Shift { get { var k = Pad.Kb; return k != null && k.leftShiftKey.isPressed; } }

    float Scratch(Sti s, Vector2 p, float k)
    {
        var rel = Quaternion.Euler(0, 0, -s.rot) * (Vector3)(p - s.at); float cx = (rel.x / (2 * R_) + .5f) * PX, cy = (rel.y / (2 * R_) + .5f) * PX; int r = 15; if (k > .001f) for (int y = Mathf.Max(0, (int)cy - r); y < Mathf.Min(PX, cy + r); y++) for (int x = Mathf.Max(0, (int)cx - r); x < Mathf.Min(PX, cx + r); x++) { float q = 1 - ((x - cx) * (x - cx) + (y - cy) * (y - cy)) / (r * r); if (q <= 0) continue; int i = y * PX + x; if (s.px[i].a == 0) continue; float n = .3f + 1.4f * Mathf.PerlinNoise(x * .4f, y * .17f); s.px[i].a = (byte)Mathf.Max(0, s.px[i].a - 255 * k * q * n); }
        s.tex.SetPixels32(s.px); s.tex.Apply(); long sum = 0; for (int i = 0; i < s.px.Length; i += 3) sum += s.px[i].a; return sum / (255f * s.px.Length / 3 * .74f);
    }

    // 떼기. 손이 간 만큼 따라 떨어지는데, 빠르면 종이가 하얗게 남고 확 당기면 찢어짐
    static float Along(float m, float r) { float a = 0, z = 2 * R_ + .02f; for (int i = 0; i < 22; i++) { float e = (a + z) / 2, tip = e / r < Mathf.PI ? r * Mathf.Sin(e / r) : -(e - Mathf.PI * r); if (e - tip < m) a = e; else z = e; } return (a + z) / 2; }
    IEnumerator Peel(Sti s, float botV)
    {
        var rel = (Vector2)(Quaternion.Euler(0, 0, -s.rot) * (Vector3)(pen - s.at)); int c = 0; float far = -9; for (int i = 0; i < 4; i++) { float q = Vector2.Dot(rel, Cor[i]) + s.lift[i] * .02f; q -= Vector2.Dot((Vector2)(Quaternion.Euler(0, 0, s.rot) * (Vector3)Cor[i]), new Vector2(-1, 0)) * .012f; if (q > far) { far = q; c = i; } } var dir = Cor[c]; Vector2 wd = Quaternion.Euler(0, 0, s.rot) * (Vector3)dir; pen = s.at + wd * R_; t.talk.Hint("누른 채 반대쪽으로", "살살 떼기"); Snd("tagak", .25f, 2); const float r = .0085f; float e = 0, drag = 0, white = 0, area = 0, lim = (s.old ? .062f : .095f) * (s.soft > 0 ? 1.7f : 1), cr = 0; bool rip = false; var hand = (Color32[])s.px.Clone(); var left = (Color32[])s.px.Clone(); float half = PX * .5f; me.Face(5); float tm = 0;
        for (int i = 0; i < 4; i++) s.lift[i] = 0;
        while (e < 2 * R_)
        {
            yield return null; float d = Mathf.Min(dt, .05f); tm += dt; var m = Two_(Drag(Door(pen, 0), Vector3.forward), V(1, 0), Vector3.up) + Pad.Move * dt * .06f; if (Robot) m = -wd * botV * dt * (tm < .2f ? 0 : 1); else if (!Pad.Dash) { if (e < R_ * .5f) { me.Face(0); s.lift[c] = Mathf.Min(1, e / R_ * 1.5f); Put_(s); Snd("teok", .2f, 1.6f); yield break; } } drag = Mathf.Max(0, drag - Vector2.Dot(m, wd)); float want = Along(drag, r), gap = Mathf.Max(0, want - e), step = Mathf.Min(gap, gap * (1 - Mathf.Exp(-8 * d))), v = step / Mathf.Max(d, .001f); float e0 = e; e += step;
            // 지나간 띠를 하얗게 남길지
            float bad = Mathf.InverseLerp(lim, lim * 2.6f, v); if (step > 0) { float s1 = R_ - e0, s2 = R_ - e; for (int i = 0; i < left.Length; i++) { if (hand[i].a == 0) continue; int x = i % PX, y = i / PX; float q = ((x + .5f - half) * dir.x + (y + .5f - half) * dir.y) / PX * 2 * R_; if (q <= s1 && q > s2 || e0 == 0 && q > s2) { left[i] = bad <= 0 ? new Color32(240, 236, 226, 0) : Scrap(x, y, hand[i].a, bad); area++; white += left[i].a / 255f; } } }
            if (v > lim * 3.4f && e > R_ * .5f && e < R_ * 1.7f) { rip = true; break; } cr = Mathf.Lerp(cr, Mathf.Clamp01(v * 5), .3f); scr.volume = cr * .5f; scr.pitch = .7f + v * 2.2f; Bend(s, dir, R_ - e, 0); var tipL = Roll(new Vector3(dir.x, dir.y, 0) * R_ * .94f, dir, R_ - e, r); me.reach = Vector3.Lerp(me.reach, s.t.TransformPoint(tipL) + Vector3.forward * .006f, 1 - Mathf.Exp(-26 * d)); me.reachW = 1; pen = s.at + wd * (R_ - drag); var want2 = V(DX + pen.x - .20f, .425f - .315f); want2.y = T.position.y; T.position = Vector3.Lerp(T.position, want2, 1 - Mathf.Exp(-3 * d));
        }
        scr.volume = 0; pen.x = Mathf.Clamp(pen.x, -Hx, Hx); pen.y = Mathf.Clamp(pen.y, Lo, Hi);
        // 문에 남는 것이랑 손에 든 것으로 나눔
        float s0 = R_ - e; var piece = New(s.kind); for (int i = 0; i < left.Length; i++) { int x = i % PX, y = i / PX; float q = ((x + .5f - half) * dir.x + (y + .5f - half) * dir.y) / PX * 2 * R_ + (rip ? .004f * (Mathf.PerlinNoise(x * .16f, y * .16f) - .5f) * 2 : 0); if (rip && q < s0) { left[i] = s.px[i]; hand[i].a = 0; } } piece.px = hand; piece.tex.SetPixels32(hand); piece.tex.Apply(); piece.t.SetPositionAndRotation(s.t.position, s.t.rotation); foreach (var q in piece.t.GetComponent<MeshRenderer>().sharedMaterials) q.renderQueue = 3060; s.px = left; s.tex.SetPixels32(left); s.tex.Apply(); s.whole = false; Bend(s, default, 9, 0); float part = white / Mathf.Max(1, area); bool clean = !rip && part < .10f; if (clean) Kill(s);
        me.Face(rip ? 3 : clean ? 2 : 4); Snd(rip ? "rip" : "teok", rip ? .7f : .4f, rip ? 1.2f : 1.7f); if (rip) { me.Kick(12, 50); Say("아, 살살 뗄걸.", "아, 거의 다 뗐는데!"); } else if (clean) { Say("어, 이건 또 붙여도 되겠다."); Snd("win", .2f); } else Say("이거 손톱으로 긁으면 없어지나.", "아, 하얀 거 남으면 엄마가 아는데."); var p0 = piece.t.position; var q0 = piece.t.rotation; var up = me.reach + V(-.02f, -.10f, .03f); yield return Over(.28f, w => { var p = Vector3.Lerp(p0, up, Ease(w)); piece.t.SetPositionAndRotation(p, Quaternion.Slerp(q0, Face_ * Quaternion.Euler(14, -16, s.rot), Ease(w))); Bend(piece, dir, Mathf.Lerp(s0, R_ * .5f, Ease(w)), 0); me.reach = p + V(.018f, -.004f, -.026f); }); yield return W(.45f);
        yield return Over(.24f, w => { var p = Vector3.Lerp(up, T.TransformPoint(.14f, .50f, .06f), Ease(w)); piece.t.position = p; piece.t.localScale = Vector3.one * (1 - .4f * w); me.reach = p; }); Snd("sabak", .2f, 1.4f); Kill(piece); if (clean) { Purse.Stick(s.kind); } me.Face(0); Keep();
    }
}
