using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 명장면 따라 하기. 텔레비전에서 본 골을 놀이터 골대에서 흉내 냄. 나 세 번, 덕배 세 번
// 넣을 때: 현우가 띄운 공 밑으로 뛰어가 가슴으로 받고(닿는 순간 왼쪽 단추), 달려드는 애를 제치고, 왼쪽 단추 누른 채 휙 차기. 높은 공은 Space로 떠서 머리로
// 골키퍼가 뛰어나오면 다리가 벌어짐. 그 사이로 넣으면 한 골 더 쳐 줌. 넣고 나면 애들이 덮치러 옴. 그 전에 세리머니를 끝내면 한 점 더
// 막을 때: 좌우로 움직이다 마우스를 옆으로 휙 하면 몸을 날림. Space를 누르고 있으면 다리를 오므림
public class Myeong : Ddwi
{
    public static float hard = .3f; const float GX = 6.2f, GH = 1.5f, GT = 2.0f, BR = .105f, G = 9.8f;
    protected override string[] Hello => new[] { "어제 그 골 봤지? 그거 하자.", "내가 그 선수 할게. 너는 골키퍼." }; protected override string[] Again => new[] { "아까 그건 연습이었어.", "이번엔 진짜 똑같이 넣는다." };
    protected override Vector3 Behind => new Vector3(2.75f, 1.22f, -.17f); protected override float Shoulder_ => .34f; protected override Vector2 Yard => new Vector2(2.4f, 0); protected override int Goal => 1; protected override void Keep() { }
    protected override Vector3 Stand_(int w) => new Vector3(-.4f, 0, w == 0 ? .4f : -.4f); public override Vector3 Mark => W(new Vector3(-.2f, 1.0f, 0));

    Transform ball; Vector3 bp, bv, spin; Kid owner, att, def, gk; int mode, res, kind, nutmeg; float modeT, loose; bool perfect, headed; Vector2 land; float ta; readonly float[] roll = new float[12], rollTo = new float[12]; LineRenderer ring; readonly Hwik hw = new Hwik(), hl = new Hwik(), hr = new Hwik(); int style; readonly HashSet<int> done = new HashSet<int>(); int touched; Vector2 shotDir; float wind;
    class St { public float chest = -9, hop = -1, lunge = -1, tell = -1, stun, dive = -1, diveS, react = -1, shoot = -1, fake, legs, think; public Vector2 to; public bool closed; public int plan; } readonly St[] st = new St[12]; St S(Kid k) => st[k.id];
    static AudioClip Tuk => Sfx.New("공 가슴", .22f, (t, r) => Mathf.Sin(6.2832f * (130 * t - 160 * t * t)) * .9f * Mathf.Exp(-t * 26) + ((float)r.NextDouble() - .5f) * .4f * Mathf.Exp(-t * 80)); static AudioClip Ppeong => Sfx.New("공 뻥", .30f, (t, r) => Mathf.Sin(6.2832f * (185 * t - 210 * t * t)) * 1.0f * Mathf.Exp(-t * 19) + ((float)r.NextDouble() - .5f) * .9f * Mathf.Exp(-t * 70)); static AudioClip Ttaeng => Sfx.New("골대 땡", .9f, (t, r) => (Mathf.Sin(6.2832f * 512 * t) * .4f + Mathf.Sin(6.2832f * 1243 * t) * .25f + Mathf.Sin(6.2832f * 2310 * t) * .14f) * Mathf.Exp(-t * 6) + ((float)r.NextDouble() - .5f) * .5f * Mathf.Exp(-t * 90)); static AudioClip Jjok => Sfx.New("쪽", .16f, (t, r) => Mathf.Sin(6.2832f * (900 + 2600 * t) * t) * .5f * Mathf.Exp(-Mathf.Pow((t - .05f) / .022f, 2)) + ((float)r.NextDouble() - .5f) * .4f * Mathf.Exp(-t * 60));

    protected override IEnumerator Rounds()
    {
        if (!ball) { ball = Part("ball", Vector3.zero); if (Purse.Have(33) > 0) { ball.GetComponent<MeshFilter>().sharedMesh = Stuff.One.Chu("gong", out var gm); ball.GetComponent<MeshRenderer>().sharedMaterial = gm; } var o = new GameObject("떨어질 자리"); o.transform.SetParent(stage, false); o.transform.localRotation = Quaternion.Euler(90, 0, 0); ring = o.AddComponent<LineRenderer>(); ring.useWorldSpace = false; ring.loop = true; ring.alignment = LineAlignment.TransformZ; ring.positionCount = 36; ring.widthMultiplier = .035f; ring.sharedMaterial = ridgeMat; ring.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; } ball.gameObject.SetActive(true); ring.enabled = false; score[0] = score[1] = 0; Fresh_(); done.Clear(); for (int i = 0; i < 12; i++) { st[i] = new St(); roll[i] = rollTo[i] = 0; } hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); Eye(true); cam.Cut(); int golden = 0;
        for (int n = 0; n < 3; n++)
        {
            for (int side = 0; side < 2; side++)
            {
                kind = n == 0 ? 0 : n == 1 ? 1 : Random.Range(0, 2); if (n == 2 && side == 0) yield return Choose(); yield return Scene_(side, n); int got = 0; if (res == 1) { got = 1 + (nutmeg > 0 || perfect && !headed || headed ? 1 : 0); score[side] += got; Tag_(n, side); if (side == 0) { Purse.Goal_(); if (nutmeg > 0) golden++; } int bonus = 0; yield return Sere(side == 0 ? My : Deok, b => bonus = b); score[side] += bonus; Tag_(n, side); } else yield return Sad(side); if (side == 1 && n == 2) break;
            }
        }
        bool win = score[0] >= score[1]; int a = score[0], b_ = score[1]; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {a}:{b_} 다리 사이 {golden}, 세리머니 {done.Count}"; ball.gameObject.SetActive(false); score[0] = win ? 1 : 0; score[1] = win ? 0 : 1; phase = "끝"; talk.Hint(); hud.Tag($"나 {a}   덕배 {b_}", "명장면 따라 하기"); yield return Finale(win, win ? a == b_ ? "비겨도 내가 이김" : "이겼다!" : "졌다", k => k.id == 1 ? !win : k.id == 0 ? win : true, win ? new[] { "그 선수는 원래 다리가 길어. 나랑 달라.", "공이 물렁해서 그래. 새 공이면 다 들어갔어." } : new[] { "봤냐? 텔레비전에 나와야 돼, 나.", "사인해 줄까? 종이 갖고 와." });
    }
    void Tag_(int n, int side) => hud.Tag($"나 {score[0]}   덕배 {score[1]}", side == 0 ? new[] { "가슴으로 받아 넣기", "머리로 넣기" }[kind] : "내가 골키퍼");
    protected override void Wipe() { if (ball) ball.gameObject.SetActive(false); if (ring) ring.enabled = false; hud.Cards(null); foreach (var k in kid) { k.a.reachW = k.a.reachW2 = 0; k.f.hop = 0; } base.Wipe(); }
    IEnumerator Choose() { phase = "고르기"; hud.Tag($"나 {score[0]}   덕배 {score[1]}", "마지막. 마음대로"); talk.Hint("A D", "고르기", "E", "이걸로"); float t = 0; while (true) { t += Time.deltaTime; if (Down(Key.A) || Down(Key.D)) { kind = 1 - kind; Snd("tok", .4f, 1.2f); } hud.Cards(new[] { "가슴으로 받아 넣기", "머리로 넣기" }, kind); View(Time.deltaTime); stroke = Pad.Stroke(); yield return null; if (t > .2f && (Pad.Use || Pad.Click || Meok.robot && t > .6f)) break; } hud.Cards(null); talk.Hint(); Snd("press", .4f); }

    // ── 한 장면 ──
    IEnumerator Scene_(int side, int n)
    {
        att = side == 0 ? My : Deok; def = side == 0 ? Deok : kid[5]; gk = side == 0 ? kid[5] : My; res = 0; nutmeg = 0; perfect = headed = false; mode = 0; owner = null; touched = 0; hw.Clear(); hl.Clear(); hr.Clear(); wind = 0; for (int i = 0; i < 12; i++) { st[i] = new St(); rollTo[i] = 0; } phase = "자리 잡기"; Tag_(n, side); talk.Hint(); float z = n % 2 == 0 ? 1 : -1; var cr = kid[2]; var hf = new Vector2(3.6f, -3.9f * z); lookP = 0;
        var at = new Dictionary<int, Vector2> { [att.id] = new Vector2(.4f, kind == 0 ? 1.3f * z : .2f), [def.id] = new Vector2(3.5f, .3f * z), [gk.id] = new Vector2(GX - .45f, 0), [2] = hf - new Vector2(0, -.45f * -z), [3] = new Vector2(-1.4f, 3.4f), [4] = new Vector2(-2.1f, 3.0f), [6] = new Vector2(-1.7f, 3.9f) }; bp = new Vector3(hf.x, BR, hf.y); bv = Vector3.zero; for (float t = 0; t < 3.4f; t += Time.deltaTime) { float dt = Time.deltaTime; bool all = true; stroke = Pad.Stroke(); foreach (var k in kid) { var to = at.TryGetValue(k.id, out var q) ? q : new Vector2(-2.4f, 2.2f - k.id * .3f); bool near = (to - k.m.p).magnitude < .14f; if (!near) all = false; k.want = near ? Vector2.zero : (First(k.m.p, to, .14f) < 0 ? (to - k.m.p).normalized : Route(k.m.p, to)) * Mathf.Min(3.4f, .6f + (to - k.m.p).magnitude * 3); Drive(k, dt, 14); var look = k == cr ? new Vector2(1, 1.2f * z) : k == gk ? new Vector2(-1, 0) : k.id == 3 || k.id == 4 || k.id == 6 ? new Vector2(1, -.8f) : new Vector2(1, 0); Aim(k.m, near ? look : k.want, dt, 10); Settle_(k, dt); Pose(k, dt); } Bump(.17f); float aim = side == 0 ? 0 : Mathf.PI; lookY += Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, aim * Mathf.Rad2Deg) * Mathf.Deg2Rad * (1 - Mathf.Exp(-5 * dt)); Ball_(0); MyEye(); if (all && t > .5f) break; yield return null; }
        if (side == 0) { if (kind == 0) talk.Hint("W A S D", "공 밑으로", "왼쪽 단추", "가슴으로 받기", "누른 채 휙", "차기"); else talk.Hint("W A S D", "공 밑으로", "Space", "떠서 머리로", "마우스", "보낼 쪽 보기"); } else talk.Hint("W A S D", "움직이기", "마우스 옆으로 휙", "몸 날리기", "Space", "다리 오므리기"); phase = "띄우기"; Tell(cr, side == 0 ? new[] { "간다, 받아!", "하나, 둘, 올린다!" } : new[] { "덕배야 받아라!", "이번엔 똑바로 올린다." }); for (float t = 0; t < .7f; t += Time.deltaTime) { Tick_(true); yield return null; }
        // 띄움. 떨어질 데랑 걸리는 시간을 정하고 거기 맞춰 참
        float T = kind == 0 ? 1.45f - .15f * (side == 0 ? hard : 0) : 1.40f, h = kind == 0 ? .84f : 1.40f; land = kind == 0 ? new Vector2(R(2.0f, 2.9f), R(.5f, 1.5f) * z) : new Vector2(R(3.7f, 4.4f), R(-.5f, .9f) * z); cr.a.Kick(1, -.8f); Sfx.Play(ear, Ppeong, .6f); Lob(land, h, T); mode = 0; modeT = 0; phase = side == 0 ? "넣기" : "막기"; float life = 0, fin = 0;
        while (fin < .55f && life < 13) { life += Time.deltaTime; if (res != 0) fin += Time.deltaTime; Tick_(false); yield return null; } if (res == 0) res = 3; ring.enabled = false; phase = res == 1 ? "골" : "놓침";
    }
    void Lob(Vector2 to, float h, float T) { var d = to - new Vector2(bp.x, bp.z); bv = new Vector3(d.x / T, (h - bp.y) / T + .5f * G * T, d.y / T); spin = new Vector3(bv.z, 0, -bv.x) * -3; ta = T; owner = null; loose = 0; }
    // 공이 내려오면서 그 높이를 지날 때까지 남은 시간이랑 자리
    bool Fall(float h, out float t, out Vector2 at) { float d = bv.y * bv.y + 2 * G * (bp.y - h); t = 0; at = new Vector2(bp.x, bp.z); if (d < 0) return false; t = (bv.y + Mathf.Sqrt(d)) / G; at += new Vector2(bv.x, bv.z) * t; return t > 0; }
    float ChestH(Kid k) => .84f * k.scale; float HeadH(Kid k) => 1.14f * k.scale + k.f.hop;

    void Settle_(Kid k, float dt) { roll[k.id] = Mathf.MoveTowards(roll[k.id], 0, dt * 5); k.f.crouch = Mathf.MoveTowards(k.f.crouch, 0, dt * 3); k.f.hop = Mathf.MoveTowards(k.f.hop, 0, dt * 2); k.f.fold[0] = k.f.fold[1] = 0; k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 5); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 0, dt * 5); }
    void Tick_(bool calm)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); modeT += dt; loose += dt; if (mode == 0) Fall(kind == 0 ? .84f : 1.40f, out ta, out land); foreach (var k in kid)
        {
            var s = S(k); k.want = Vector2.zero; s.stun -= dt; if (!calm && res == 0) { if (k == att) { if (k == My) Mine(dt); else HisRun(k, s, dt); } else if (k == def) Defend(k, s, dt); else if (k == gk) { if (k == My) MyKeep(dt); else Keeper(k, s, dt); } } else if (k == My) Turn_(); if (s.stun > 0) k.want = Vector2.zero; if (s.lunge >= 0) { s.lunge += dt; k.want = s.to * Mathf.Lerp(5.4f, 1.5f, s.lunge / .42f); if (s.lunge > .42f) { s.lunge = -1; s.stun = .75f - .25f * hard; } }
            if (s.dive >= 0) { s.dive += dt; k.want = new Vector2(0, s.diveS) * (s.dive < .34f ? 3.3f : 0); rollTo[k.id] = s.dive < .95f ? 1 : 0; if (s.dive > 1.2f) { s.dive = -1; } } else rollTo[k.id] = 0; roll[k.id] = Mathf.MoveTowards(roll[k.id], rollTo[k.id], dt * (rollTo[k.id] > 0 ? 5.5f : 3)); if (s.hop >= 0) { s.hop += dt / .52f; float u = s.hop; k.f.hop = .36f * 4 * u * (1 - u); k.f.fold[0] = k.f.fold[1] = Mathf.Sin(Mathf.Clamp01(u) * 3.1416f) * .35f; if (u >= 1) { s.hop = -1; k.f.hop = 0; k.f.fold[0] = k.f.fold[1] = 0; Snd("step", .5f * Near(k), .8f); puffs.Dust(k.m.p, .4f, 5); } }
            Drive(k, dt, s.lunge >= 0 || s.dive >= 0 ? 40 : k == gk ? 17 : 15); k.m.p.x = Mathf.Clamp(k.m.p.x, -4.2f, k == gk ? GX - .12f : GX - .3f); k.m.p.y = Mathf.Clamp(k.m.p.y, -4.4f, 4.4f); var look = new Vector2(bp.x, bp.z) - k.m.p; if (k == My && k == att) Aim(k.m, wind > .1f || k.want.sqrMagnitude < .2f ? Ahead : k.want, dt, 14); else if (k == gk || k == def && s.lunge < 0) Aim(k.m, look, dt, 12); else Aim(k.m, k.want.sqrMagnitude > .3f ? k.want : look, dt, 11);
            s.chest += dt; k.f.crouch = Mathf.MoveTowards(k.f.crouch, s.tell >= 0 ? .16f : k == gk && s.dive < 0 ? s.closed ? .22f : .13f : 0, dt * 5); k.f.lean = Mathf.Lerp(k.f.lean, s.chest < .3f ? -20 : s.lunge >= 0 ? -24 : k == att && wind > .1f || s.shoot >= 0 ? 6 : 0, 1 - Mathf.Exp(-16 * dt)); k.f.lookWide = 160; k.f.lookRange = 14; k.f.look = ball; Pose(k, dt); if (roll[k.id] > .001f) Tilt_(k, s);
            // 손. 골키퍼는 벌리고 있다가 날 때 공 쪽으로, 가슴으로 받을 땐 팔을 벌림
            if (k == gk) { var T = k.a.transform; float wide_ = .34f; var a = T.position + (T.right * wide_ + Vector3.up * (.62f - k.f.crouch * .3f) + T.forward * .22f) * k.scale; var b = T.position + (-T.right * wide_ + Vector3.up * (.62f - k.f.crouch * .3f) + T.forward * .22f) * k.scale; if (roll[k.id] > .05f) { var to = W(new Vector3(bp.x, Mathf.Clamp(bp.y, .15f, 1.5f), bp.z)); var c = T.position + T.up * 1.22f * k.scale; to = c + Vector3.ClampMagnitude(to - c, .25f); a = Vector3.Lerp(a, to + T.right * .07f, roll[k.id]); b = Vector3.Lerp(b, to - T.right * .07f, roll[k.id]); } k.a.reach = a; k.a.reach2 = b; k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, .92f, dt * 8); }
            else if (s.chest < .34f) { var T = k.a.transform; k.a.reach = T.position + (T.right * .40f + Vector3.up * .66f - T.forward * .02f) * k.scale; k.a.reach2 = T.position + (-T.right * .40f + Vector3.up * .66f - T.forward * .02f) * k.scale; k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, 1, dt * 14); } else { k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 6); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 0, dt * 6); }
        }
        Bump(.17f); Ball_(dt); bool show = mode == 0 && ta > 0 && att != null && !calm; ring.enabled = show; if (show) { float r = .16f + .40f * Mathf.Clamp01(ta / 1.4f); for (int i = 0; i < 36; i++) { float a = i / 36f * 6.2832f; ring.SetPosition(i, new Vector3(land.x + Mathf.Cos(a) * r, land.y + Mathf.Sin(a) * r, -.012f)); } }
        // 카메라. 공이 뜨면 조금 올려다봄
        if (My == att && mode == 0 && !calm && stroke.sqrMagnitude < 1e-6f) { var d = new Vector2(bp.x, bp.z) - My.m.p; lookP = Mathf.Lerp(lookP, Mathf.Clamp(Mathf.Atan2(bp.y - 1.3f, Mathf.Max(1.6f, d.magnitude)) * .55f, -.1f, .5f), 1 - Mathf.Exp(-4 * dt)); } else if (mode != 0) lookP = Mathf.Lerp(lookP, 0, 1 - Mathf.Exp(-2.4f * dt)); MyEye();
    }
    // 몸 날림. 발을 축으로 옆으로 누움
    void Tilt_(Kid k, St s) { var T = k.a.transform; float u = Mathf.SmoothStep(0, 1, roll[k.id]); var ax = stage.TransformDirection(new Vector3(1, 0, 0)); T.rotation = Quaternion.AngleAxis(s.diveS * -76 * u, ax) * T.rotation; T.position += Vector3.up * (.12f * Mathf.Sin(Mathf.Clamp01(s.dive / .5f) * Mathf.PI) + .10f * u); }

    // ── 공 ──
    void Ball_(float dt)
    {
        if (dt > 0) { if (owner != null) { var f = owner.m.v.magnitude > .5f ? owner.m.v.normalized : owner.m.Fore; float st_ = .33f + .05f * Mathf.Sin(Time.time * 11) * Mathf.Clamp01(owner.m.Speed / 2); var to = owner.m.p + f * st_; var was = new Vector2(bp.x, bp.z); var now = Vector2.Lerp(was, to, 1 - Mathf.Exp(-15 * dt)); bp = new Vector3(now.x, Mathf.MoveTowards(bp.y, BR, dt * 3), now.y); var v = (now - was) / dt; bv = new Vector3(v.x, 0, v.y); spin = new Vector3(bv.z, 0, -bv.x) / BR; if (v.magnitude > 1.2f && Time.time - step > .30f) { step = Time.time; Sfx.Play(ear, Tuk, .16f * Near(owner), 1.7f); } } else Fly(dt); }
        ball.localPosition = bp; if (dt > 0) ball.Rotate(stage.TransformDirection(spin) * 57 * dt, Space.World);
    }
    float step;
    void Fly(float dt)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(dt / .004f)); float h = dt / n; for (int i = 0; i < n; i++)
        {
            var was = bp; bv -= bv * (bv.magnitude * .012f * h); bv.y -= G * h; bp += bv * h; if (bp.y < BR) { bp.y = BR; if (bv.y < -.6f) { Snd("tong", Mathf.Clamp01(-bv.y * .12f), 1); puffs.Dust(new Vector2(bp.x, bp.z), .3f, 3); bv.y *= -.55f; bv.x *= .86f; bv.z *= .86f; } else bv.y = 0; var g2 = new Vector2(bv.x, bv.z); g2 = Vector2.MoveTowards(g2, Vector2.zero, 1.5f * h); bv.x = g2.x; bv.z = g2.y; spin = new Vector3(bv.z, 0, -bv.x) / BR; }
            // 쇠 골대. 기둥 둘이랑 가로대
            for (int q = 0; q < 3; q++) { var c = q < 2 ? new Vector3(GX, Mathf.Clamp(bp.y, 0, GT), q == 0 ? -GH : GH) : new Vector3(GX, GT, Mathf.Clamp(bp.z, -GH, GH)); var o = bp - c; float l = o.magnitude; if (l < BR + .04f && l > 1e-4f) { o /= l; bp = c + o * (BR + .04f); float vn = Vector3.Dot(bv, o); if (vn < 0) { if (-vn > 1) { Sfx.Play(ear, Ttaeng, Mathf.Clamp01(-vn * .09f), R(.96f, 1.04f)); cam.Shake(.15f); if (mode == 2 && res == 0) hud.Big("골대!", .8f, Pale); } bv -= o * vn * 1.6f; } } }
            if (res == 0) { if (Touch(h)) continue; if (was.x < GX && bp.x >= GX) { if (Mathf.Abs(bp.z) < GH && bp.y < GT) { res = 1; Goal_(); } else if (mode == 2 || headed) { res = 3; } } } if (bp.x > GX + .85f) { bp.x = GX + .85f; bv = new Vector3(-Mathf.Abs(bv.x) * .06f, bv.y * .4f, bv.z * .2f); Snd("rustle", .3f, .7f); } if (Mathf.Abs(bp.z) > 5.2f || bp.x < -5) { if (res == 0) res = 3; bv *= .2f; }
        }
        if (res == 0 && mode == 2 && modeT > 2.6f) res = 3;
    }
    void Goal_() { Snd("win", .5f, 1.1f); cam.Punch(.35f); Rumble(.8f, .2f); bool my = att == My; hud.Big(nutmeg > 0 ? "다리 사이로 골!" : headed ? "머리로 골!" : perfect ? "받아서 바로 골!" : "골!", 1.2f, my ? Gold : Pale); if (my) Shout(My, "으아아아!"); else Shout(Deok, "골! 골이다!"); Shout(kid[3], "와아!"); gk.a.Face(4); }

    // 몸에 닿음
    bool Touch(float h)
    {
        foreach (var k in new[] { att, def, gk })
        {
            var s = S(k); var d = new Vector2(bp.x, bp.z) - k.m.p; float r = d.magnitude; if (k == gk)
            {
                if (mode != 2 && !headed) { if (r < .40f && bp.y < .9f && loose > .1f) { Grab_(k); return true; } continue; } var way = new Vector2(bv.x, bv.z); float x = k.m.p.x - bp.x; if (Mathf.Abs(x) > .16f || bv.x < 0) continue; float dz = bp.z - k.m.p.y, u = roll[k.id], sd = dz * s.diveS; bool body = u > .3f ? sd > -.22f && sd < 1.20f * k.scale && Mathf.Abs(bp.y - Mathf.Lerp(.55f, .30f + .25f * Mathf.Clamp01(s.dive * 2), Mathf.Clamp01(sd))) < .44f : Mathf.Abs(dz) < .25f && bp.y < 1.22f * k.scale || Mathf.Abs(dz) < .50f && bp.y > .35f && bp.y < 1.0f; if (!body) continue; if (u < .3f && bp.y < .32f && Mathf.Abs(dz) < .14f && s.legs > .5f && !s.closed) { if (nutmeg == 0) { nutmeg = 1; Snd("sarak", .5f, 1.4f); } continue; }
                float v = bv.magnitude; res = 2; saved_ = true; Sfx.Play(ear, Ppeong, .7f, 1.25f); cam.Shake(.25f); puffs.Dust(k.m.p, .8f, 8); if (v < 9 && Mathf.Abs(dz) < .3f && u < .3f) { bv = new Vector3(-1.2f, 1.2f, bv.z * .1f); } else bv = new Vector3(-bv.x * .35f, 2.2f, bv.z * .3f + Mathf.Sign(dz) * 1.6f); hud.Big(k == My ? "막았다!" : "막혔다", 1, k == My ? Gold : Pale); if (k == My) { Thud(.07f); Rumble(.7f, .15f); Tell(Deok, "아! 그걸 막냐!", "야 손 썼잖아! 아, 골키퍼지."); } else Tell(k, "봤지? 내가 막았어!", "아야, 배에 맞았어."); return true;
            }
            if (k == att && mode == 0)
            {
                if (kind == 0) { if (bv.y > 0 || bp.y > ChestH(k) + .06f || bp.y < ChestH(k) - .16f || r > .44f) continue; Trap(k, s, r); return true; }
                float hh = HeadH(k); var hc = new Vector3(k.m.p.x + k.m.Fore.x * .05f, hh, k.m.p.y + k.m.Fore.y * .05f); if ((bp - hc).magnitude > BR + .155f || s.hop < 0) continue; HeadIt(k, s, hc); return true;
            }
            if (k == def && mode == 0 && kind == 1) { var hc = new Vector3(k.m.p.x, HeadH(k), k.m.p.y); if ((bp - hc).magnitude > BR + .14f || s.hop < 0) continue; bv = new Vector3(-4.5f, 3, R(-2, 2)); Sfx.Play(ear, Tuk, .8f); res = 4; hud.Big(att == My ? "덕배가 먼저 머리에 댐" : "동수가 걷어 냄", 1, att == My ? Pale : Gold); return true; }
            if (r < .36f && bp.y < .42f && loose > .12f && mode < 2) { if (k == att && new Vector2(bv.x - k.m.v.x, bv.z - k.m.v.y).magnitude < 7.5f) { Own(k); return true; } if (k == def && (s.lunge >= 0 || s.stun <= 0)) { Steal(k); return true; } }
        }
        return false;
    }
    bool saved_; void Own(Kid k) { owner = k; mode = 1; modeT = 0; touched++; Sfx.Play(ear, Tuk, .3f, 1.5f); }
    void Grab_(Kid k) { res = 2; owner = null; bv = new Vector3(-.5f, .6f, 0); Snd("press", .7f); hud.Big(k == My ? "덮쳤다!" : "골키퍼가 덮침", 1, k == My ? Gold : Pale); k.a.Go(Flop, 3, .6f); if (k == My) Rumble(.6f, .12f); }
    void Steal(Kid k) { res = 4; owner = null; bv = new Vector3(R(-4, -2.5f), 1.6f, R(-2.5f, 2.5f)); mode = 2; modeT = 0; Sfx.Play(ear, Ppeong, .6f, 1.1f); hud.Big(att == My ? "뺏겼다" : "동수가 뺏음!", 1, att == My ? Pale : Gold); if (att == My) { Tell(k, "어딜 가려고!", "내 다리가 좀 빨라."); cam.Shake(.2f); } }
    // 가슴으로 받기. 누른 때랑 닿은 때가 가까울수록 발 앞에 뚝 떨어짐
    void Trap(Kid k, St s, float r)
    {
        float late = s.chest; bool my = k == My; var f = k.m.Fore; mode = 1; modeT = 0; loose = 0; touched++; Sfx.Play(ear, Tuk, .9f); if (late < .15f && r < .34f) { bv = new Vector3(f.x * .7f + k.m.v.x * .6f, 1.1f, f.y * .7f + k.m.v.y * .6f); perfect = true; if (my) { hud.Big("가슴에 착!", .8f, Gold); Thud(.08f); Rumble(.5f, .08f); } }
        else if (late < .32f) { bv = new Vector3(f.x * 1.9f + k.m.v.x * .5f, 1.9f, f.y * 1.9f + k.m.v.y * .5f); if (my) hud.Tag($"나 {score[0]}   덕배 {score[1]}", late < .15f ? "공 밑으로 더 갔어야 됨" : "조금 일찍 내밈"); } else { var o = new Vector2(R(-1, 1), R(-1, 1)).normalized; bv = new Vector3(f.x * 1.5f + o.x * 2.6f, 2.4f, f.y * 1.5f + o.y * 2.6f); if (my) { hud.Big("퉁!", .6f, Pale); Rumble(.3f, .1f); } } puffs.Dust(k.m.p, .2f, 2);
    }
    void HeadIt(Kid k, St s, Vector3 hc)
    {
        headed = true; mode = 2; modeT = 0; loose = 0; bool my = k == My; float top = 1 - Mathf.Abs(s.hop - .5f) * 1.6f, off = (new Vector2(bp.x, bp.z) - new Vector2(hc.x, hc.z)).magnitude; var d = my ? Ahead : shotDir; float v = 6.4f + 4.2f * top + k.m.Speed * .7f - off * 5; var aim = new Vector3(d.x, 0, d.y); bv = aim * v + Vector3.up * Mathf.Clamp(-bp.y * v / Mathf.Max(1.4f, GX - bp.x) * .55f + 1.2f, -4.5f, 2.2f); spin = new Vector3(bv.z, 0, -bv.x) * 4; Sfx.Play(ear, Tuk, 1, 1.3f); k.a.Kick(1, -1.2f); if (my) { Thud(.08f); Rumble(.6f, .1f); hud.Big(top > .7f ? "정통!" : "스쳤다", .6f, top > .7f ? Gold : Pale); } React();
    }
    // 찬 순간. dir은 바닥 방향, pw는 세기
    void Shoot(Kid k, Vector2 dir, float pw, float bend)
    {
        owner = null; mode = 2; modeT = 0; loose = 0; float v = 6.5f + 9.5f * pw, up = 1.5f + 15 * pw * pw; bp = new Vector3(bp.x, BR + .02f, bp.z); bv = (F3(dir.normalized) * Mathf.Cos(up * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(up * Mathf.Deg2Rad)) * v; spin = new Vector3(bv.z, 0, -bv.x) * 3; Sfx.Play(ear, Ppeong, .55f + .45f * pw, 1.15f - .25f * pw); k.a.Kick(1, -1.4f); puffs.Dust(k.m.p, .6f, 6); if (k == My) { cam.Shake(.12f + .2f * pw); Rumble(.4f + .5f * pw, .1f); wind = 0; } React();
    }
    void React() { var s = S(gk); if (gk == My) return; float sk = Mathf.Clamp01(.30f + .55f * hard), x = Mathf.Max(.05f, gk.m.p.x - bp.x), t = x / Mathf.Max(1, bv.x), z = bp.z + bv.z * t, y = bp.y + bv.y * t - .5f * G * t * t, dz = z - gk.m.p.y; s.react = Mathf.Lerp(.30f, .15f, sk) + R(0, .08f); s.diveS = Mathf.Abs(dz) < .30f ? 0 : Mathf.Sign(dz); if (Random.value < .10f * (1 - sk)) s.diveS = -s.diveS; s.plan = y > 1.5f ? 1 : 0; }

    // ── 내가 넣을 때 ──
    void Mine(float dt)
    {
        var s = S(My); bool hold = owner == My && Pad.Hit && !Down(Key.Space) && !Pad.Dash; if (!hold) Turn_(); My.want = Keys(owner == My ? 3.15f : 3.7f); if (mode == 0 && kind == 0 && MouseHit && s.chest > .5f) { s.chest = 0; Snd("sabak", .3f, 1.3f); } if (mode == 0 && kind == 1 && Down(Key.Space) && s.hop < 0) { s.hop = 0; Snd("sabak", .4f, 1.1f); }
        if (owner != My) { wind = Mathf.MoveTowards(wind, 0, dt * 6); hw.Clear(); return; } wind = Mathf.MoveTowards(wind, hold ? 1 : 0, dt * 8); if (hold) My.want *= .55f; if (hold && hw.Step(stroke, Vector2.up, dt)) { float a = hw.side * .62f; var d = Ahead; var ri = Right_; Shoot(My, d * Mathf.Cos(a) - ri * -Mathf.Sin(a), hw.power, hw.side); }
    }
    // 달려드는 애. 움찔한 다음 내가 갈 데로 몸을 던짐. 그때 확 꺾으면 지나쳐 감
    void Defend(Kid k, St s, float dt)
    {
        if (s.stun > 0 || s.lunge >= 0) { if (s.lunge >= 0 && owner == att && (new Vector2(bp.x, bp.z) - k.m.p).magnitude < .40f) Steal(k); return; } var goal = new Vector2(GX, 0); if (s.tell >= 0) { s.tell += dt; k.want = Vector2.zero; if (s.tell > .30f - .08f * hard) { s.tell = -1; s.lunge = 0; var to = att.m.p + att.m.v * Mathf.Lerp(.22f, .32f, hard) + att.m.Fore * .2f; s.to = (to - k.m.p).normalized; Snd("sabak", .6f * Near(k), .8f); puffs.Dust(k.m.p, .6f, 6); touchedPast = false; } return; }
        if (mode == 0) { if (kind == 1) { if (Fall(1.40f, out float t, out var at) && t > 0) { k.want = (at + new Vector2(.42f, .10f) - k.m.p) * 3; k.want = Vector2.ClampMagnitude(k.want, 2.7f + .5f * hard); if (s.hop < 0 && t < Mathf.Lerp(.16f, .25f, hard) + R(-.04f, .04f) && (at - k.m.p).magnitude < .8f) s.hop = 0; } } else { var to = land + (goal - land).normalized * 1.5f; k.want = Vector2.ClampMagnitude((to - k.m.p) * 3, 2.4f); } return; }
        if (mode == 2) return; if (owner == null) { k.want = (new Vector2(bp.x, bp.z) - k.m.p).normalized * (2.7f + .6f * hard); return; } var a = att.m.p; float d = (a - k.m.p).magnitude; var spot = a + (goal - a).normalized * .7f; k.want = Vector2.ClampMagnitude((spot - k.m.p) * 4, 2.7f + .7f * hard); if (d < 1.15f && modeT > .25f) { s.tell = 0; if (att == My) Shout(k, "내 공!", "어딜!"); }
    }
    bool touchedPast;
    void Keeper(Kid k, St s, float dt)
    {
        var goal = new Vector2(GX, 0); var b = new Vector2(bp.x, bp.z); if (s.react >= 0) { s.react -= dt; if (s.react < 0 && s.diveS != 0 && s.plan == 0) { s.dive = 0; Snd("hwak", .5f, .9f); } return; } if (s.dive >= 0 || mode == 2) return; float d = (goal - b).magnitude, out_ = mode == 1 && owner == att && d < 4.2f ? Mathf.Lerp(.5f, Mathf.Clamp(d - 1.25f, .5f, 2.4f), Mathf.InverseLerp(4.2f, 3.0f, d)) : .5f; var to = goal + (b - goal).normalized * out_; to.y = Mathf.Clamp(to.y, -GH + .2f, GH - .2f); k.want = Vector2.ClampMagnitude((to - k.m.p) * 4, 2.2f + .8f * hard); s.legs = Mathf.MoveTowards(s.legs, out_ > .9f || k.want.magnitude > 1 ? 1 : 0, dt * 5); s.closed = false;
    }

    // ── 덕배가 넣을 때 ──
    void HisRun(Kid k, St s, float dt)
    {
        var goal = new Vector2(GX, 0); float sk = Mathf.Clamp01(.42f + .5f * hard); if (mode == 0) { float h = kind == 0 ? ChestH(k) : 1.40f; if (Fall(h, out float t, out var at)) { k.want = Vector2.ClampMagnitude((at - k.m.p) * 5, 3.6f); if (kind == 0) { if (t < .09f + (1 - sk) * .10f && s.chest > .5f) s.chest = 0; } else if (s.hop < 0 && t < .255f + R(-.05f, .05f) * (1 - sk)) { s.hop = 0; float z = My.m.p.y > 0 ? -1 : 1; if (Random.value < .25f) z = -z; shotDir = (goal + new Vector2(0, z * R(.6f, 1.2f)) - at).normalized; } } return; }
        if (owner == null) { k.want = (new Vector2(bp.x, bp.z) - k.m.p).normalized * 3.4f; return; } if (owner != k) return; if (s.shoot >= 0) { s.shoot += dt; k.want = k.m.v * .3f; wind = 0; if (s.shoot > .36f) { s.shoot = -1; if (s.fake > 0) { s.fake = -1; s.think = .25f; Snd("sabak", .4f, 1.4f); return; } var g = S(My); bool through = !g.closed && g.dive < 0 && Mathf.Abs(My.m.p.x - bp.x) < 3.4f && Random.value < .30f + .3f * hard; float pw; Vector2 to; if (through) { to = My.m.p + My.m.v * .15f; pw = R(.15f, .35f); } else { float side = g.dive >= 0 ? -g.diveS : My.m.p.y > R(-.12f, .12f) ? -1 : 1; to = goal + new Vector2(0, side * R(.75f, 1.65f - .35f * sk)); pw = R(.35f, .62f + .2f * hard); } Shoot(k, (to - new Vector2(bp.x, bp.z)).normalized, pw, 0); } return; }
        s.think -= dt; var d = goal - k.m.p; bool near = d.magnitude < 3.3f || modeT > 3.6f; var dv = S(def); var want = (goal + new Vector2(-1, Mathf.Sin(Time.time * 1.1f) * 1.2f) - k.m.p).normalized; if (dv.tell >= 0 || dv.lunge >= 0) { var q = k.m.p - def.m.p; want = (Turn90(q.normalized) * (Vector2.Dot(Turn90(q.normalized), new Vector2(0, -def.m.p.y + .01f)) > 0 ? 1 : -1) + new Vector2(.5f, 0)).normalized; } k.want = want * (2.5f + .5f * sk); if (near && s.think < 0 && d.x > .6f) { s.shoot = 0; if (s.fake == 0 && Random.value < .22f + .3f * hard) { s.fake = 1; Shout(k, "슛!", "간다!"); } else if (Random.value < .5f) Shout(k, "슛!"); }
    }
    void MyKeep(float dt)
    {
        var s = S(My); s.closed = On(Key.Space) && s.dive < 0; My.want = s.dive >= 0 ? Vector2.zero : Keys(s.closed ? 1.5f : 3.0f); s.legs = 1; if (s.dive >= 0) { hl.Clear(); hr.Clear(); return; } bool l = hl.Step(stroke, Vector2.left, dt), r = hr.Step(stroke, Vector2.right, dt); if (l || r) { var way = Right_ * (r ? 1 : -1); s.diveS = Mathf.Sign(way.y); s.dive = 0; Snd("hwak", .6f, .9f); hl.Clear(); hr.Clear(); }
        if (stroke.sqrMagnitude < 1e-6f) { var d = new Vector2(bp.x, bp.z) - My.m.p; float to = Mathf.Atan2(-d.y, d.x), df = Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad; lookY += Mathf.Clamp(df, -.5f, .5f) * (1 - Mathf.Exp(-1.6f * dt)); } else if (Mathf.Abs(stroke.x) / Mathf.Max(dt, 1e-3f) < Hwik.Least * .7f) Turn_(.6f);
    }

    // ── 넣고 나서 ── 애들이 덮치러 옴. 다 끝내면 한 점 더. 했던 건 안 쳐 줌
    // 옆에서 덮쳐서 머리를 마구 헝클어 놓음
    static readonly Acting.Pose Deopchi = new Acting.Pose().Hip(0, -.13f, .03f, 26).Back(16, 0, 0, 12, 0, 0).Head(-22).Hand(.13f, .62f, .40f, -.13f, .62f, .40f).Elbow(.8f, .8f, .5f, .5f).Foot(.07f, 0, .12f, -.07f, 0, -.12f).Tip(0, 12, 12, -12);
    IEnumerator Deop(Kid q, Kid k, int sd)
    {
        var f = Dir(k.m.yaw); var to = k.m.p + new Vector2(-f.y, f.x) * sd * .44f + f * .04f; var a = q.m.p; bool was = q.set; q.set = true; q.a.Go(Deopchi, 6); q.a.Face(2);
        for (float t = 0; t < 1.15f; t += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, t / .20f); q.m.p = Vector2.Lerp(a, to, u); q.m.v = Vector2.zero; var d = k.m.p - q.m.p; q.m.yaw = Mathf.Atan2(d.y, d.x); q.f.speed = 0; Pose(q, Time.deltaTime); var h = k.a.Head.position + Vector3.up * .16f; var r = q.a.transform.right; q.a.reach = h + r * .07f + r * .035f * Mathf.Sin(t * 26); q.a.reach2 = h - r * .07f + r * .035f * Mathf.Sin(t * 26 + 1); q.a.reachW = q.a.reachW2 = Mathf.Clamp01((t - .12f) * 8) * Mathf.Clamp01((1.15f - t) * 6); if (sd > 0 && t > .3f) k.a.Kick(2, Mathf.Sin(t * 26) * .8f); yield return null; }
        q.a.reachW = q.a.reachW2 = 0; q.a.Off(); q.set = was;
    }
    static readonly string[] Sn = { "반지", "비행기", "무릎", "쉿" }; static readonly float[] Sl = { 1.10f, 1.50f, .85f, .90f };
    static readonly Acting.Pose[] Sp = { new Acting.Pose().Hip(0, -.01f, 0, -3).Back(-3, 0, 0, -4, 0, 0).Head(-4).Hand(.36f, .92f, .05f, -.012f, .895f, .205f).Elbow(.6f, 1.6f, .3f, .6f).Foot(.04f, 0, .03f, -.03f, 0, -.02f).Tip(0, 0, 10, -8), new Acting.Pose().Hip(0, -.03f, .04f, 14).Back(6, 0, 0, 4, 0, 0).Head(-12).Hand(.46f, .84f, -.04f, -.46f, .84f, -.04f).Elbow(.1f, .1f, .5f, .5f).Foot(.03f, 0, .02f, -.03f, 0, 0).Tip(0, 0, 8, -8), new Acting.Pose().Hip(0, -.36f, .02f, -16).Back(-8, 0, 0, -9, 0, 0).Head(-14).Hand(.30f, .74f, .10f, -.30f, .74f, .10f).Elbow(1.0f, 1.0f, .5f, .5f).Foot(.09f, .03f, -.34f, -.09f, .03f, -.34f).Tip(60, 60, 14, -14), new Acting.Pose().Hip(0, -.01f, 0, 2).Back(2, 0, 0, 2, 0, 0).Head(2).Hand(.012f, .905f, .205f, -.15f, .60f, .05f).Elbow(1.7f, .5f, .5f, .4f).Foot(.05f, 0, .02f, -.04f, 0, 0).Tip(0, 0, 10, -8) };
    IEnumerator Sere(Kid k, System.Action<int> bonus)
    {
        bool my = k == My; phase = my ? "세리머니" : "덕배 세리머니"; int pick = -1, doneN = 0; float t = 0, go = -1, plan = R(1.0f, 1.9f); var chase = my ? new[] { kid[2], kid[3], kid[4], kid[6], kid[5] } : new[] { My }; bool caught = false; foreach (var q in kid) { var s = st[q.id] = new St(); q.a.Off(); q.a.Face(q == k || q.id == 2 || q.id == 3 || q.id == 4 ? 2 : 0); q.f.lean = 0; } var run = k.m.v.magnitude > .5f ? k.m.v.normalized : new Vector2(0, k.m.p.y > 0 ? 1 : -1); if (my) { talk.Hint("1 2 3 4", "세리머니", "W A S D", "애들 피해 도망"); } else { hud.Tag($"나 {score[0]}   덕배 {score[1]}", "세리머니 하기 전에 붙잡기"); talk.Hint("W A S D", "덕배 붙잡기"); } int hisPick = Random.value < .6f ? 0 : Random.Range(1, 4); var spot = new Vector2(R(1.5f, 4.5f), (k.m.p.y > 0 ? 1 : -1) * 3.6f);
        while (t < 6)
        {
            float dt = Time.deltaTime; t += dt; stroke = Pad.Stroke(); if (my && pick < 0) { hud.Cards(Sn.Select((q, i) => done.Contains(i) ? q + " (했음)" : q).ToArray(), -1); int key = -1; if (Pad.Kb != null) for (int i = 0; i < 4; i++) if (Pad.Kb[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) key = i; if (Meok.robot && (chase.Min(q => (q.m.p - k.m.p).magnitude) > 3.0f || t > 4)) key = Enumerable.Range(0, 4).FirstOrDefault(i => !done.Contains(i)); if (key >= 0) { pick = key; go = 0; hud.Cards(null); talk.Hint(); } } if (!my && pick < 0 && t > plan) { pick = hisPick; go = 0; }
            foreach (var q in kid)
            {
                q.want = Vector2.zero; if (q == k) { if (go < 0) q.want = my ? Keys(3.5f) : (spot - q.m.p).magnitude > .3f ? (First(q.m.p, spot, .14f) < 0 ? (spot - q.m.p).normalized : Route(q.m.p, spot)) * 3.0f : Vector2.zero; else if (pick == 1) q.want = (my ? Keys(3.3f) : Dir(t * 2.2f) * 2.6f); else if (pick == 2 && go < .55f) q.want = q.m.Fore * Mathf.Lerp(3.6f, 0, go / .55f); }
                else if (q == My) q.want = Keys(3.5f); else if (chase.Contains(q) && t > (my ? .60f : .35f) && !caught) { var to = k.m.p - q.m.p; q.want = to.magnitude < .3f ? Vector2.zero : (First(q.m.p, k.m.p, .14f) < 0 ? to.normalized : Route(q.m.p, k.m.p)) * (2.10f + .10f * (q.id % 3) + .55f * hard); }
                Drive(q, dt, 14); q.m.p.x = Mathf.Clamp(q.m.p.x, -4, GX - .3f); q.m.p.y = Mathf.Clamp(q.m.p.y, -4.3f, 4.3f); if (q.want.sqrMagnitude > .3f) Aim(q.m, q.want, dt, 13); Settle_(q, dt); if (q == k && go >= 0 && pick == 2 && go < .55f && Time.frameCount % 4 == 0) puffs.Dust(q.m.p, .5f, 3); if (q == k && go >= 0 && pick != 1) q.f.speed = 0; Pose(q, dt); if (q == k && go >= 0 && pick != 1) { q.f.speed = 0; q.f.dash = 0; }
            }
            Bump(.16f); if (!my || go < 0 || pick == 1) Turn_(); if (go >= 0) { if (go == 0) { k.a.Go(Sp[pick], pick == 2 ? 6 : 4, .55f); k.a.Face(pick == 0 ? 1 : pick == 3 ? 5 : 2); if (pick == 3) Momjit.Poke(k.a); if (pick == 2) { Snd("sarak", .8f, .7f); } lookYs = lookY; } float g0 = go; go += dt; if (pick == 0 && g0 < .62f && go >= .62f) { Sfx.Play(ear, Jjok, .8f); k.a.Kick(1, .8f); } if (pick == 3 && g0 < .4f && go >= .4f) Voice.Say(k.mouth, "쉿", k.high, .4f); if (pick == 1 && g0 < .1f && go >= .1f) Voice.Say(k.mouth, "부우우웅", k.high, .4f); if (go > Sl[pick]) { doneN = 1; break; } }
            foreach (var q in chase) if (t > .5f && (q.m.p - k.m.p).magnitude < .50f) { caught = true; break; } if (caught) break;
            if (go >= 0 && (my || true) && pick != 1) { var f = k.m.Fore; var p = k.m.p + f * 1.65f + Turn90(f) * .35f; Glide(new Vector3(p.x, 1.0f, p.y), new Vector3(k.m.p.x, .78f, k.m.p.y), 46, .45f); glid = true; } else { if (glid) { glid = false; cam.Cut(); } MyEye(); } Ball_(dt); yield return null;
        }
        hud.Cards(null); talk.Hint(); if (doneN > 0) { bool fresh = !my || done.Add(pick); if (fresh) { bonus(1); hud.Big(my ? $"{Sn[pick]}! 한 점 더" : $"덕배 {Sn[pick]}", 1.0f, my ? Gold : Pale); Snd("ting", .6f, 1.2f); } else { hud.Big("그건 아까 했잖아", 1.0f, Pale); } if (my) Tell(kid[3], pick == 0 ? Purse.ring ? new[] { "그거 사탕 반지잖아!", "그거 녹는다, 야." } : new[] { "으, 누구한테 하는 거야?", "반지도 없으면서." } : pick == 1 ? new[] { "야 멈춰! 부딪친다!", "비행기가 왜 뒤뚱거려?" } : pick == 2 ? new[] { "너 바지 빵꾸 났다.", "무릎 안 아파?" } : new[] { "우리 안 떠들었는데?", "뭐가 쉿이야!" }); else Tell(Deok, hisPick == 0 ? new[] { "이거 원래 넷째 손가락에 하는 거야.", "쪽! 봤지, 똑같지?" } : new[] { "어때, 텔레비전이랑 똑같지?" }); }
        else if (caught) { if (my) { hud.Big("깔렸다!", 1.0f, Pale); Tell(kid[2], "내가 올려 준 거야!", "잡았다!"); } else { hud.Big("못 하게 막았다!", 1.0f, Gold); Tell(Deok, "야 놔! 나 이거 해야 된단 말이야!", "아 세리머니 아직 안 했어!"); } k.a.Go(my ? Flop : Acting.Sulk, 3.4f, .6f); Snd("kung", .5f); puffs.Dust(k.m.p, .8f, 8); Rumble(.5f, .15f); if (my) { int n = 0; foreach (var q in chase) StartCoroutine(Deop(q, k, n++ % 2 == 0 ? 1 : -1)); } } if (pick == 1) k.a.Face(2);
        for (float x = 0; x < 1.5f; x += Time.deltaTime) { float dt = Time.deltaTime; stroke = Pad.Stroke(); foreach (var q in kid) { q.want = Vector2.zero; Drive(q, dt, 14); Pose(q, dt); } if (glid) { var f = k.m.Fore; var p = k.m.p + f * 1.65f + Turn90(f) * .35f; Glide(new Vector3(p.x, 1.0f, p.y), new Vector3(k.m.p.x, .78f, k.m.p.y), 46, .45f); } else MyEye(); Ball_(dt); yield return null; } foreach (var q in kid) { q.a.Off(); q.a.Face(0); } if (glid) { glid = false; cam.Cut(); }
    }
    float lookYs; bool glid;
    IEnumerator Sad(int side) { if (res == 3) hud.Big(side == 0 ? "빗나갔다" : "덕배 헛발질", .9f, side == 0 ? Pale : Gold); if (res == 3) { if (side == 1) Tell(Deok, "바람 불었어, 방금!", "공이 찌그러져서 그래."); else Tell(Deok, "하하, 어디로 차냐!", "옆집 할머니네 가겠다."); } att.a.Face(4); for (float t = 0; t < 1.5f; t += Time.deltaTime) { Tick_(true); yield return null; } att.a.Face(0); foreach (var k in kid) k.a.Off(); }

    // ── 시험 손 ──
    float bt, bs; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; press = false; float dt = Time.deltaTime; if (phase == "덕배 세리머니") { mv = LookTo((Deok.m.p - My.m.p).normalized); Press((Deok.m.p - My.m.p).normalized); return; } if (phase == "세리머니") { var away = Vector2.zero; foreach (var q in kid) if (q != My && q != Deok) { var e = My.m.p - q.m.p; away += e.normalized / Mathf.Max(.2f, e.sqrMagnitude); } var c = new Vector2(1.5f, 0) - My.m.p; away = away.normalized + c * (c.magnitude > 2.6f ? .55f : .10f); mv = LookTo(away.normalized); Press(away.normalized); return; } if (phase == "넣기" && res == 0)
        {
            var goal = new Vector2(GX, 0); if (mode == 0) { float h = kind == 0 ? ChestH(My) : 1.40f; if (Fall(h, out float ft, out var at)) { var d = at + (kind == 1 ? new Vector2(-.05f, 0) : Vector2.zero) - My.m.p; if (d.magnitude > .10f) Press(d.normalized); if (kind == 0) { if (bs == 0) bs = R(-1, 1) * (1 - skill) * .22f + .06f; if (ft < Mathf.Max(.02f, bs)) press = true; } else { mv = LookTo((goal + new Vector2(0, gk.m.p.y > 0 ? -.95f : .95f) - at).normalized); if (bs == 0) bs = .26f + R(-1, 1) * (1 - skill) * .20f; if (ft < bs) kSpace = true; } } bt = 0; return; }
            bs = 0; if (owner == null) { if (mode == 1) Press((new Vector2(bp.x, bp.z) - My.m.p).normalized); return; } var s = S(Deok); var w = (goal - My.m.p).normalized; if ((s.tell >= 0 && s.tell > .30f * (1 - skill) || s.lunge >= 0) && skill > .15f) { var q = (My.m.p - Deok.m.p).normalized; w = (Turn90(q) * (My.m.p.y > 0 ? -1 : 1) * Mathf.Sign(Turn90(q).y) + new Vector2(.3f, 0)).normalized; } float dg = (goal - My.m.p).magnitude; bool go = dg < 3.0f + 1.2f * (1 - skill); var aim = S(gk).legs > .5f && (gk.m.p - My.m.p).magnitude < 2.6f && skill > .5f ? gk.m.p + gk.m.v * .1f : goal + new Vector2(0, gk.m.p.y > 0 ? -1.0f : 1.0f); var dir = (aim - new Vector2(bp.x, bp.z)).normalized; if (!go) { mv = LookTo(w); Press(w); bt = 0; return; } bt += dt; float off = Mathf.Abs(Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg)); if (bt < .45f && off > 2.5f && !Pad.Hit) { mv = LookTo(dir) * 2; Press(w); return; } press = true; if (bt > .6f) mv = Flick.Hand(aim == goal ? .5f : S(gk).legs > .5f && skill > .5f ? .25f : .55f, Bell() * Mathf.Lerp(.35f, .06f, skill), Vector2.up); if (bt > 1.2f) bt = 0; return;
        }
        bs = 0; if (phase == "막기" && res == 0) { var s = S(My); var b = new Vector2(bp.x, bp.z); var goal = new Vector2(GX, 0); if (mode == 2 || headed) { float x = My.m.p.x - bp.x; if (x > 0 && bv.x > 1 && s.dive < 0) { float ft = x / bv.x, z = bp.z + bv.z * ft - My.m.p.y; bt += dt; if (bt > Mathf.Lerp(.34f, .14f, skill)) { if (Mathf.Abs(z) > .28f) mv = Flick.Hand(.5f, 0, (Vector2.Dot(Right_, new Vector2(0, Mathf.Sign(z))) > 0 ? Vector2.right : Vector2.left)); else kSpace = true; } } return; } bt = 0; var to = goal + (b - goal).normalized * (mode == 1 ? 1.1f : .5f); to.y = Mathf.Clamp(to.y, -1.1f, 1.1f); var d = to - My.m.p; if (d.magnitude > .15f) Press(d.normalized); kSpace = S(Deok).shoot >= 0 && Random.value < skill; }
    }
}
