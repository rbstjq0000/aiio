using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 물건 골라 들고 오기, 눈높이 장면, 누워서 보는 장면, 옷 갈아입기. 대사는 대본에 있고 여기는 라벨만 부름
public partial class Iyagi
{
    // ── 눈앞이 흐려짐, 눈꺼풀 ──
    Volume hrV; DepthOfField hrD; void Heurim(float k)
    {
        if (!hrV) { if (k <= 0) return; hrV = new GameObject("흐림").AddComponent<Volume>(); left.Add(hrV.gameObject); hrV.isGlobal = true; hrV.priority = 40; var pr = ScriptableObject.CreateInstance<VolumeProfile>(); hrV.profile = pr; hrD = pr.Add<DepthOfField>(); hrD.mode.Override(DepthOfFieldMode.Bokeh); hrD.bladeCount.Override(6); hrD.focusDistance.Override(.1f); hrD.aperture.Override(1); }
        hrD.focalLength.Override(Mathf.Lerp(1.2f, 15, k)); hrV.weight = k > .01f ? 1 : 0;
    }
    RawImage kkeop; Texture2D kkeopT; Color32[] kkeopC; const int KW = 160, KH = 90; void Nunkkeop(float k)      // 1 다 뜸, 0 감음
    {
        if (!kkeop) { if (k >= 1) return; kkeopT = new Texture2D(KW, KH, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; kkeopC = new Color32[KW * KH]; kkeop = new GameObject("눈꺼풀").AddComponent<RawImage>(); kkeop.transform.SetParent(ui.root, false); kkeop.texture = kkeopT; kkeop.raycastTarget = false; var r = kkeop.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; kkeop.transform.SetSiblingIndex(0); left.Add(kkeop.gameObject); }
        kkeop.enabled = k < 1; for (int y = 0; y < KH; y++) for (int x = 0; x < KW; x++) { float a = x * 2f / (KW - 1) - 1, b = y * 2f / (KH - 1) - 1, half = Mathf.Lerp(-.20f, 1.62f, k) * (1 - .36f * a * a), d = Mathf.Abs(b + .05f) - half; kkeopC[y * KW + x] = new Color32(16, 9, 8, (byte)(255 * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.20f, .04f, d)))); } kkeopT.SetPixels32(kkeopC); kkeopT.Apply();
    }
    static void Boim(Baeu b, bool on) { if (b) foreach (var r in b.GetComponentsInChildren<Renderer>()) r.enabled = on; }

    // 훌쩍거림. f0에서 f1로 올라가는 콧숨 두 번. 흑은 목소리가 섞여 끊기는 숨
    static float hb, hl, sp; static float Svf(float x, float f, float q) { float g = 2 * Mathf.Sin(Mathf.PI * f / 32000); hl += g * hb; hb += g * (x - hl - q * hb); return hb; }
    static AudioClip Hulj(string n, float f0, float f1) => Sfx.New("iy훌쩍" + n, .50f, (t, r) => { if (t <= 0) hb = hl = 0; float e = 0, f = f0, u = t / .11f, w = (t - .19f) / .24f; if (u < 1) { e = .7f * Mathf.Pow(Mathf.Sin(u * Mathf.PI), .8f); f = Mathf.Lerp(f0, f1, u); } else if (w is > 0 and < 1) { e = Mathf.Pow(Mathf.Sin(w * Mathf.PI), .8f); f = Mathf.Lerp(f0, f1, w); } return Svf((float)r.NextDouble() * 2 - 1, f, .55f) * e * .42f; });
    static AudioClip Heuk(int k) => Sfx.New("iy흑" + k, .60f, (t, r) => { if (t <= 0) hb = hl = sp = 0; float e = 0; void In(float a, float len, float v) { float u = (t - a) / len; if (u is > 0 and < 1) e = v * Mathf.Pow(Mathf.Sin(u * Mathf.PI), .7f); } In(0, .09f, .8f); In(k == 1 ? .15f : .12f, .08f, .5f); In(k == 2 ? .26f : .24f, .26f, .7f); sp += (430 - 110 * t) * (1 + .03f * Mathf.Sin(t * 38)) * (1 + .09f * (k - 1)) / 32000; float saw = 2 * (sp - Mathf.Floor(sp)) - 1; Svf(saw * .32f + ((float)r.NextDouble() * 2 - 1) * .30f, 1050, .60f); return (hb * .62f + hl * .26f) * e; });
    void Huneukkim(float v) => Sfx.Play(ear, Heuk(Random.Range(0, 3)), v, Random.Range(.96f, 1.05f));

    // ── 자루 달린 물건 ── 손잡이가 원점이고 끝이 위(+y), 넓은 쪽이 앞(-z)
    static readonly string[] MaeN = { "효자손", "자", "파리채", "구두주걱" }; static readonly float[] Apa = { .62f, .26f, .04f, 1 };
    Transform Maemul(int k)
    {
        var t = new GameObject(MaeN[k]).transform; left.Add(t.gameObject); var bam = Cm(new Color32(199, 154, 90, 255), .4f); switch (k)
        {
            case 0: Ob("대", Stuff.One.Rod, bam, new Vector3(0, .14f, 0), Quaternion.identity, new Vector3(.015f, .21f, .013f), t); Ob("굽은 데", Stuff.One.Rod, bam, new Vector3(0, .362f, -.013f), Quaternion.Euler(-44, 0, 0), new Vector3(.030f, .020f, .009f), t); for (int i = 0; i < 5; i++) Box("손가락", new Vector3((i - 2) * .0082f, .380f, -.036f), new Vector3(.0062f, .010f, .022f), bam, t); break;
            case 1: Box("자", new Vector3(0, .11f, 0), new Vector3(.0346f, .2996f, .0020f), Cm(new Color32(112, 190, 142, 255), .6f), t); Pan_("앞", Pm("자", .55f), new Vector3(0, .11f, -.0013f), Quaternion.Euler(0, 0, 90), .30f, .035f, t); Pan_("뒤", Pm("자", .55f), new Vector3(0, .11f, .0013f), Quaternion.Euler(0, 180, 90), .30f, .035f, t); break;
            case 2: { var pk = Cm(new Color32(232, 92, 128, 255), .45f); Ob("대", Stuff.One.Rod, pk, new Vector3(0, .115f, 0), Quaternion.identity, new Vector3(.0075f, .165f, .0055f), t); Ob("손잡이", Stuff.One.Rod, pk, new Vector3(0, -.010f, 0), Quaternion.identity, new Vector3(.017f, .055f, .010f), t); Pan_("망", Pm("파리채", .35f, true), new Vector3(0, .335f, 0), Quaternion.identity, .116f, .145f, t); break; }
            default: { var st = Cm(new Color32(178, 182, 188, 255), .88f); var l = Leaf.Make("쇠", st, st, 8, 16, (u, v) => { float s = 1 - v, a = (u - .5f) * 2, w = .0085f + .0125f * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.40f, .86f, s)) - .010f * Mathf.InverseLerp(.93f, 1, s) * Mathf.InverseLerp(.93f, 1, s); return new Vector3(a * w, -.02f + s * .37f, (1 - a * a) * -.0085f * Mathf.InverseLerp(.35f, .8f, s) - .010f * s * s); }); Keep_(l.transform, t); l.Draw(); Ob("손잡이", Stuff.One.Rod, Cm(new Color32(96, 56, 34, 255), .5f), new Vector3(0, .005f, -.001f), Quaternion.identity, new Vector3(.024f, .058f, .013f), t); break; }
        } return t;
    }
    static Vector3 Dat(Vector3 a, Vector3 d, float far) { float best = far; int k = Physics.RaycastNonAlloc(a, d, blk, far, ~(1 << 2 | 1 << 5), QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) if (blk[i].distance < best && !blk[i].collider.GetComponentInParent<FolkAnim>()) best = blk[i].distance; return a + d * best; }
    // 어느 쪽을 보고 서야 앞이 트였나. 되도록 want 쪽
    static float Teuin(Vector3 p, float want) { float best = -99, yaw = want; for (int i = 0; i < 24; i++) { float a = want + i * 15; var d = Quaternion.Euler(0, a, 0) * Vector3.forward; float n = Vector3.Distance(p, Dat(p + Vector3.up * 1.0f, d, 2.2f) - Vector3.up * 1.0f) * 1.2f - Mathf.Abs(Mathf.DeltaAngle(a, want)) / 90; if (n > best) { best = n; yaw = a; } } return yaw; }

    // 들고 있는 것. 손을 따라가고, 어깨에 멘 것처럼 살짝 기움
    Transform jwin; Late jwinL; void Jwida(Baeu b, Transform t, Quaternion q) { if (jwinL) Destroy(jwinL.gameObject); jwin = t; if (!t || !b) return; Mohjim(b, 0, .88f); jwinL = new GameObject("쥔 것").AddComponent<Late>(); left.Add(jwinL.gameObject); jwinL.go = () => { if (t && b) t.SetPositionAndRotation(SonJari(b, 0, b.transform.TransformPoint(.17f, .56f, .1f)), b.transform.rotation * q); }; }
    static readonly Quaternion Deulgo = Quaternion.Euler(118, 8, 0);

    static readonly Acting.Pose Daeboda = new Acting.Pose().Hip(0, -.012f, 0, 3).Back(7, 0, 0, 7, 0, 0).Head(9).Hand(.15f, .735f, .15f, -.045f, .705f, .285f).Elbow(1.2f, 1.2f, .2f, .2f).Foot(.02f, 0, 0, -.02f, 0, .01f).Tip(0, 0, 8, -8);
    bool maeOk; float maeT;
    // 왼손바닥에 대 보기. 마우스를 아래로 내린 빠르기 그대로 닿음
    IEnumerator Daebogi(int k, Transform t)
    {
        var z = me.transform; var act = me.act; var p = z.position; float yaw = Teuin(p, z.eulerAngles.y + 180); me.Turn(yaw); for (float w = 0; w < .9f && Mathf.Abs(Mathf.DeltaAngle(z.eulerAngles.y, yaw)) > 8; w += Time.deltaTime) yield return null; var fr = Quaternion.Euler(0, yaw, 0); eye.Fix(p + fr * new Vector3(.50f, 0, 1.24f) + Vector3.up * .74f, p + fr * new Vector3(.02f, 0, .10f) + Vector3.up * .87f, 38);
        var m = me.GetComponentInChildren<Momjit>(); act.Go(Daeboda, 3, .9f); m.Cup[1] = 1; m.Want[1] = .10f; m.Want[0] = .88f; Momjit.Crisp(me, .85f); float a = .60f, hurt = 0, sting = 0, lead = 0, t_ = 0, tapT = -1, bt = 0; int hits = 0; bool down = false, told = false; me.Look(z.TransformPoint(-.05f, .74f, .46f)); me.Pin(80); if (jwinL) Destroy(jwinL.gameObject); ui.Keys("마우스", "대 보기", "E", "이걸로", "Q", "딴 거"); maeOk = false;
        Vector3 Bd() => z.TransformPoint(-.045f - .02f * sting, .705f - .05f * lead - .03f * sting, .300f - .10f * sting) + z.right * (.010f * hurt * Mathf.Sin(t_ * 46)); jwinL = new GameObject("쥔 것").AddComponent<Late>(); left.Add(jwinL.gameObject); float lk = 0;
        jwinL.go = () => { lk = Mathf.MoveTowards(lk, 1, Time.deltaTime * 4); var h = SonJari(me, 0, z.TransformPoint(.15f, .73f, .15f)); var flat = (z.TransformPoint(-.045f, .735f, .300f) - z.TransformPoint(.150f, .735f, .150f)).normalized; float th = Mathf.Max(0, a) * 62 * Mathf.Deg2Rad; var d = flat * Mathf.Cos(th) + Vector3.up * Mathf.Sin(th); var n = Vector3.ProjectOnPlane(Vector3.up, d).normalized; var q = Quaternion.LookRotation(n, d); t.SetPositionAndRotation(h, Quaternion.Slerp(t.rotation, q, lk)); };
        while (true)
        {
            yield return null; float dt = Mathf.Max(Time.deltaTime, 1e-4f); t_ += dt; maeT += dt; float was = a; if (bot) { bt += dt; float c = Mathf.Repeat(bt, 1.5f); a = c < .9f ? Mathf.MoveTowards(a, .95f, dt * 2.4f) : Mathf.MoveTowards(a, 0, dt * (hits == 0 ? 7 : 12)); } else a += Pad.Stroke().y * 9;
            if (!bot && Pad.Click && tapT < 0) tapT = 0; if (tapT >= 0) { tapT += dt; a = tapT < .20f ? Mathf.MoveTowards(a, .85f, dt * 9) : Mathf.MoveTowards(a, 0, dt * 8.5f); if (tapT > .5f) tapT = -1; } a = Mathf.Clamp01(a); float v = (was - a) / dt; hurt = Mathf.MoveTowards(hurt, 0, dt * 1.7f); sting = Mathf.MoveTowards(sting, hurt > .45f ? 1 : 0, dt * (hurt > .45f ? 9 : 2.2f)); lead = Mathf.MoveTowards(lead, 0, dt * 5);
            if (a <= 0 && !down)
            {
                down = true; float s = Mathf.InverseLerp(1.0f, 10.5f, v), pain = Apa[k] * Mathf.Lerp(.25f, 1.1f, s); hits++; lead = s; switch (k) { case 0: Sfx.Play(me.ear, "slap", .18f + .5f * s, 1.05f); Sfx.Play(me.ear, "tok", .14f + .3f * s, 1.5f); break; case 1: Sfx.Play(me.ear, "slap", .22f + .72f * s, 1.42f); Sfx.Play(me.ear, "tick", .2f + .3f * s, 1.3f); break; case 2: Sfx.Play(me.ear, "chak", .10f + .28f * s, 1.5f); break; default: Sfx.Play(me.ear, "slap", .25f + .65f * s, .80f); Sfx.Play(me.ear, "tin", .08f + .18f * s, 1.7f); break; }
                if (pain > .34f) { hurt = Mathf.Clamp01(pain); act.Face(1); act.Kick(1, -.25f * pain); StartCoroutine(After(.55f, () => { if (me) me.Face(4); })); } if (!told && s > .10f) { told = true; StartCoroutine(After(.40f, () => { if (Lab("매" + k)) StartCoroutine(Part("매" + k)); })); }
            }
            if (a > .15f) down = false; act.reach = Vector3.Lerp(z.TransformPoint(.150f, .735f, .150f), z.TransformPoint(.170f, .815f, .095f), a); act.reach2 = Bd(); act.reachW = act.reachW2 = Mathf.MoveTowards(act.reachW, 1, dt * 4); act.grip++;
            if (t_ < .5f || parting) continue; if (Pad.Use || bot && hits > 1 && k is 1 or 2 && bt > 4) { maeOk = true; break; } if (Pad.Again || bot && hits > 1 && bt > 4) break; if (hits == 0 && t_ > 9 && !told) { told = true; ui.Keys("마우스", "아래로 내리기", "Space", "톡", "E", "이걸로", "Q", "딴 거"); }
        }
        ui.Keys(); m.Cup[1] = 0; m.Want[1] = Momjit.Auto; Momjit.Crisp(me, 0); act.Off(); act.reachW = act.reachW2 = 0; me.Look((Baeu)null); me.Face(0); Jwida(me, t, Deulgo);
    }
    IEnumerator Mae()
    {
        float y = Here_; var mom = Find("엄마"); var it = new Transform[4]; var home = new (Vector3 p, Quaternion q)[4]; var desk = Dat(new Vector3(-4.79f, y + 1.0f, .62f), Vector3.down, .6f); var wall = Dat(new Vector3(-.64f, y + 1.15f, -3.4f), Vector3.back, 1.6f); var sin_ = Dat(new Vector3(-1.2f, y + .74f, -3.36f), Vector3.left, 1.2f);
        home[0] = (new Vector3(2.15f, y + 1.18f, -.52f), Quaternion.LookRotation(Vector3.right, Vector3.down)); home[1] = (desk + Vector3.up * .0022f, Quaternion.LookRotation(Vector3.down, Quaternion.Euler(0, 24, 0) * Vector3.forward)); home[2] = (wall + new Vector3(0, .16f, .014f), Quaternion.LookRotation(Vector3.back, Vector3.down)); home[3] = (sin_ + new Vector3(.016f, .16f, 0), Quaternion.LookRotation(Vector3.left, Vector3.down));
        for (int i = 1; i < 4; i++) { it[i] = Maemul(i); it[i].SetPositionAndRotation(home[i].p, home[i].q); if (i > 1) Box("못", new Vector3(0, -.052f, i == 2 ? .002f : 0), new Vector3(.006f, .006f, .022f), Cm(new Color32(150, 150, 152, 255), .7f), it[i]); }
        ui.Task("매 골라 오기"); Free(); var gone = new bool[4]; int got = -1, tried = 0, step = 0; bool sis = false; float t = 0, still = 0; int[] order = { 2, 3, 1 }; maeT = 0; if (bot) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; }
        while (got < 0)
        {
            yield return null; float dt = Time.deltaTime; t += dt; still += dt; var p = me.transform.position; int n = -1; float best = 1.10f; for (int i = 0; i < 4; i++) { float d = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(home[i].p.x, home[i].p.z)); if (!gone[i] && d < best) { best = d; n = i; } }
            if (n >= 0) boy.talk.Mark(home[n].p + Vector3.up * .08f, "E", MaeN[n]); int far = -1; if (still > 11 && n < 0) { float b_ = 99; for (int i = 0; i < 4; i++) if (!gone[i] && (home[i].p - p).magnitude < b_) { b_ = (home[i].p - p).magnitude; far = i; } } ui.Way(far >= 0 ? home[far].p : default, far >= 0 ? 1 : 0);
            bool hit = n >= 0 && Pad.Use; if (bot) { int g = order[Mathf.Min(step, 2)]; if (!me.Going && still < 14) { var to = home[g].p; to.y = p.y; me.Go(to + (new Vector3(-.6f, p.y, -1.4f) - to).normalized * .5f, null); } hit = n == g || still > 14; if (still > 14) { Note("못 감 매 " + MaeN[g]); n = g; } } if (!hit) continue;
            // 다가가서 집음
            ui.Way(default, 0); Lock(); me.Halt(); var h = home[n].p; var d_ = Ground(h - me.transform.position); if (d_.magnitude > .40f) { me.Go(me.transform.position + d_ - d_.normalized * .36f, Yaw_(d_)); for (float w = 0; w < 1.6f && me.Going; w += Time.deltaTime) yield return null; me.Halt(); } me.Turn(Yaw_(Ground(h - me.transform.position))); me.Look(h); eye.Hold(); if (!it[n]) { it[n] = Maemul(n); it[n].gameObject.SetActive(false); } var th = it[n]; var from = me.transform.TransformPoint(.16f, .58f, .08f); Mohjim(me, 0, .3f);
            yield return Over_(.36f, u => Son1(me, 0, Vector3.Lerp(from, h, Ease_(u)), Mathf.Clamp01(u * 3))); th.gameObject.SetActive(true); Sfx.Play(me.ear, "tok", .35f, 1.2f); Vector3 a0 = h; var q0 = home[n].q; Mohjim(me, 0, .88f); var back_ = me.transform.TransformPoint(.16f, .72f, .20f); float k_ = 0; var la = new GameObject("집는 것").AddComponent<Late>(); left.Add(la.gameObject); la.go = () => th.SetPositionAndRotation(Vector3.Lerp(a0, SonJari(me, 0, back_), Ease_(Mathf.Clamp01(k_ * 2.4f))), Quaternion.Slerp(q0, me.transform.rotation * Deulgo, Ease_(k_))); yield return Over_(.34f, u => { k_ = u; Son1(me, 0, Vector3.Lerp(h, back_, Ease_(u)), 1); }); Destroy(la.gameObject); Son1(me, 0, back_, 0); Jwida(me, th, Deulgo);
            yield return Daebogi(n, th); step++; if (maeOk && n != 2) { got = n; break; } if (maeOk) { eye.End(); yield return Part("파리채"); gone[2] = true; }
            // 도로 갖다 놓음
            tried++; if (jwinL) Destroy(jwinL.gameObject); Mohjim(me, 0, Momjit.Auto); me.Turn(Yaw_(Ground(h - me.transform.position))); var a1 = th.position; var q1 = th.rotation; yield return Over_(.30f, u => { Son1(me, 0, Vector3.Lerp(back_, h, Ease_(u)), 1); th.SetPositionAndRotation(Vector3.Lerp(a1, home[n].p, Ease_(u)), Quaternion.Slerp(q1, home[n].q, Ease_(u))); }); Sfx.Play(me.ear, "tok", .25f, .95f); if (n == 0) th.gameObject.SetActive(false); Son1(me, 0, h, 0);
            if (!sis && tried > 0) { sis = true; eye.End(); if (Lab("누나말")) yield return Part("누나말"); } still = 0; Free(); if (bot) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; }
        }
        play_ += maeT; walkT += Mathf.Max(0, t); ui.Task(""); ui.Way(default, 0); Lock(); Set("매", got); var item = it[got]; maeK = got; Debug.Log($"[이야기] 매 {MaeN[got]}, 대 본 시간 {maeT:0}초, 다닌 시간 {t:0}초");
        // 갖다 드림
        if (mom)
        {
            var A = me.transform; var B = mom.transform; var n = Ground(A.position - B.position).normalized; eye.End(); me.Go(B.position + n * .74f, Yaw_(-n)); mom.Turn(Yaw_(n)); mom.Look(me); for (float w = 0; w < 9 && me.Going; w += Time.deltaTime) yield return null; me.Halt(); n = Ground(A.position - B.position).normalized; me.Turn(Yaw_(-n)); me.Look(mom); me.Face(4); eye.Of(mom, me); yield return new WaitForSeconds(.3f);
            Vector3 Out() => A.TransformPoint(.05f, .80f, .28f); Vector3 dir = (-n * .86f + Vector3.up * .34f).normalized; var qq = Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.up, dir).normalized, dir); if (jwinL) Destroy(jwinL.gameObject); float g_ = 0; var s0 = item.rotation; bool his = false; var la = new GameObject("건네는 것").AddComponent<Late>(); left.Add(la.gameObject); la.go = () => { var rot = Quaternion.Slerp(s0, qq, Ease_(g_)); item.SetPositionAndRotation(his ? SonJari(mom, 0, Out()) - dir * .21f : SonJari(me, 0, Out()), rot); };
            yield return Over_(.42f, u => { g_ = u; Son1(me, 0, Vector3.Lerp(A.TransformPoint(.16f, .60f, .12f), Out(), Ease_(u)), 1); if (u > .4f) Son1(mom, 0, Out() + dir * .21f, Ease_((u - .4f) / .6f)); }); yield return Over_(.18f, u => { Son1(me, 0, Out(), 1); Son1(mom, 0, Out() + dir * .21f, 1); }); his = true; Mohjim(me, 0, Momjit.Auto); Mohjim(mom, 0, .88f); Sfx.Play(mom.ear, "tok", .2f, 1.1f); var low = B.TransformPoint(.24f, .84f, .12f); yield return Over_(.40f, u => { Son1(me, 0, Out(), 1 - Ease_(u)); Son1(mom, 0, Vector3.Lerp(Out() + dir * .21f, low, Ease_(u)), 1); });
            Destroy(la.gameObject); var r0 = Quaternion.Inverse(B.rotation) * item.rotation; Vector3 off = item.position - SonJari(mom, 0, low); float e_ = 0; var lb = new GameObject("고쳐 쥠").AddComponent<Late>(); left.Add(lb.gameObject); lb.go = () => item.SetPositionAndRotation(SonJari(mom, 0, low) + off * (1 - Ease_(e_)), B.rotation * Quaternion.Slerp(r0, Quaternion.Euler(64, 6, 0), Ease_(e_))); yield return Over_(.30f, u => { e_ = u; Son1(mom, 0, low, 1 - Ease_(u)); }); Destroy(lb.gameObject); Jwida(mom, item, Quaternion.Euler(64, 6, 0));
        }
    }
    int maeK = 1;

    // ── 벽 ── 단추를 눌러 셈
    IEnumerator Jongari()
    {
        if (!black) yield return Fade(true, .35f); maeK = (int)N("매"); Boim(me, false); Boim(Find("엄마"), false); if (jwin) jwin.gameObject.SetActive(false); float y = Here_; var c = new Vector3(2.0f, y + 1.0f, -.98f); var w = Dat(new Vector3(1.4f, c.y, c.z), Vector3.right, 1.6f); Pan_("벽지", Pm("벽지", .06f), new Vector3(w.x - .006f, c.y - .02f, c.z), Quaternion.Euler(0, 90, 0), 1.24f, .70f);
        var eye0 = new Vector3(w.x - .56f, c.y + .02f, c.z + .03f); var to0 = new Vector3(w.x, c.y - .015f, c.z - .02f); eye.Fix(eye0, to0, 44); float jolt = 0, jv = 0, t = 0, wet = 0, wetTo = 0, side = 1, sob = 9; bool on = true; IEnumerator Heun() { while (on) { float dt = Time.deltaTime; t += dt; jv += (-jolt * 260 - jv * 17) * dt; jolt += jv * dt; wet = Mathf.MoveTowards(wet, wetTo, dt * .16f); Heurim(wet * (.82f + .18f * Mathf.Sin(t * 1.3f))); if (wetTo > .2f && (sob -= dt) < 0) { sob = Random.Range(1.5f, 2.9f); Sfx.Play(ear, Hulj("나", 1500, 3000), .22f + .2f * wetTo, Random.Range(.94f, 1.08f)); jv += .10f; } var o = new Vector3(0, .004f * Mathf.Sin(t * 1.7f) + jolt * .30f, 0); eye.Slide(eye0 + o + new Vector3(jolt * .55f, 0, side * jolt * .22f), to0 + o * .4f + new Vector3(0, -jolt * .10f, side * jolt * .35f)); yield return null; } }
        StartCoroutine(Heun()); yield return Fade(false, .6f); yield return new WaitForSeconds(1.1f); bool asked = false;
        void Tak() { side = -side; switch (maeK) { case 0: Sfx.Play(ear, "slap", .66f, 1.0f); Sfx.Play(ear, "tok", .3f, 1.4f); break; case 1: Sfx.Play(ear, "slap", .72f, 1.35f); break; default: Sfx.Play(ear, "slap", .8f, .82f); Sfx.Play(ear, "tin", .12f, 1.7f); break; } jv += 2.1f; }
        for (int i = 1; i < 5; i++)
        {
            Sfx.Play(ear, "hwik", .34f, .9f); yield return new WaitForSeconds(.17f); Tak(); wetTo = new[] { 0, .10f, .34f, .66f, 1 }[i]; yield return new WaitForSeconds(.45f); ui.Keys("Space", "세기"); float g = 0; int tap = 0; while (true) { yield return null; g += Time.deltaTime; if (i < 4) { if (Pad.Click || bot && g > (i == 2 ? 4.6f : .8f)) break; if (g > 3.8f && !asked && !parting && Lab("안세")) { asked = true; StartCoroutine(Part("안세")); } if (g > 9) break; } else { if (Pad.Click || bot && g > .7f + tap * .9f) { tap++; Huneukkim(.30f); jv += .25f; } if (tap >= 3 || g > 4.2f) break; } }
            ui.Keys(); while (parting) yield return null; if (i < 4) yield return Part(new[] { "", "하나", "둘", "셋" }[i]); yield return new WaitForSeconds(i < 4 ? Random.Range(.55f, .95f) : .2f);
        }
        yield return new WaitForSeconds(1.0f); Huneukkim(.2f); yield return new WaitForSeconds(2.0f); Sfx.Play(ear, maeK == 1 ? "tick" : "clack", .5f, maeK == 3 ? .9f : 1.1f); yield return new WaitForSeconds(.10f); Sfx.Play(ear, maeK == 3 ? "tin" : "tok", .25f, 1.2f); yield return new WaitForSeconds(1.0f); yield return Part("다섯"); yield return Fade(true, .6f); on = false; yield return null; Heurim(0); if (jwin) { Destroy(jwin.gameObject); jwin = null; } Jwida(null, null, default); play_ += 22;
    }

    // ── 누워서 ── E를 누르고 있으면 이불 끝이 들림
    IEnumerator Eotdeut(string l, AudioSource v, System.Func<float> open, Baeu mom)
    {
        if (!Lab(l)) yield break; for (int i = at[l] + 1; i < lines.Length; i++)
        {
            var s = lines[i]; if (s == "" || s[0] is '#' or '|') continue; if (s.StartsWith("==")) break; int c = s.IndexOf(": "); if (c < 0) continue; var n = s.Substring(0, c); int p = n.IndexOf('('); if (p > 0) n = n.Substring(0, p); var w = Fill(s.Substring(c + 2)); float sec = Read(w) + .2f, t = 0; said++; lineT += sec; Baeu who = mom && n == "엄마" ? mom : null; float len = Voice.Say(v, w, Baeu.Pitch(n), .30f); if (who) who.Say(w, 0); sec = Mathf.Max(sec, len + .15f); bool show = open() > .5f; void Draw_() => ui.Line(show ? Name(n) : "", show ? w : "……", sec - t + .2f); Draw_();
#if DEVELOPMENT_BUILD || MAKCHA_TEST
            if (bot) IyTest.Line(this, n, w);
#endif
            while (t < sec) { yield return null; t += Time.deltaTime; if (open() > .5f != show) { show = !show; Draw_(); } }
        }
    }
    IEnumerator Ibulsok()
    {
        if (!black) yield return Fade(true, .4f); float y = Here_, open = 0, want = 0, sob = 1.2f, wet = .9f, t = 0, jolt = 0, look = 0; bool hold = false, stop = false, cry = true; var mom = Find("엄마"); Boim(me, false); me.Halt(); boy.cam.roll = 0;
        Bam.Set(.90f, .13f, .25f); var rg = new GameObject("부엌 불"); left.Add(rg); var room = rg.AddComponent<Light>(); room.type = LightType.Point; room.color = new Color(1, .93f, .82f); room.intensity = 7.5f; room.range = 3.9f; room.shadows = LightShadows.None; rg.transform.position = new Vector3(-.35f, y + 2.15f, -2.55f); Bam.Torch(new Vector3(-.35f, y + 1.9f, -2.3f), Vector3.down, 1, -1); var g = new GameObject("문으로 든 빛"); left.Add(g); var sl = g.AddComponent<Light>(); sl.type = LightType.Spot; sl.color = new Color(1, .90f, .74f); sl.intensity = 16; sl.range = 4.4f; sl.spotAngle = 46; sl.innerSpotAngle = 30; sl.shadows = LightShadows.Soft; g.transform.position = new Vector3(-1.05f, y + 1.95f, -1.55f); g.transform.LookAt(new Vector3(-2.85f, y, .15f));
        Vector3 e0 = new Vector3(-2.90f, y + .170f, .70f), l0 = new Vector3(-2.33f, y + .335f, -.42f); var fw = Ground(l0 - e0).normalized; var rt = Vector3.Cross(Vector3.up, fw); eye.Fix(e0, l0, 48);
        // 베개는 뒤집을 거라 따로 얹음
        var bege = new GameObject("베개").transform; left.Add(bege.gameObject); bege.position = new Vector3(-2.90f, y + .118f, .84f); foreach (int s in new[] { 1, -1 }) { var pm = Pm(s > 0 ? "베개젖은" : "베개", .04f); var bl = Leaf.Make("베갯잇", pm, pm, 30, 22, (u, v) => { float a = Mathf.Abs(2 * u - 1), b = Mathf.Abs(2 * v - 1), h = .066f * Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(a, 2.6f)), .55f) * Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(b, 2.4f)), .5f), d = s > 0 ? .020f * Mathf.Exp(-((u - .5f) * (u - .5f) * 30 + (v - .5f) * (v - .5f) * 22)) : 0, w = .0040f * Mathf.Sin(u * 43 + v * 9) * Mathf.Sin(v * 31) * Mathf.Max(a, b) * (1 - .6f * a * b); return new Vector3((u - .5f) * .55f * (1 - .05f * b * b), s * (h + w - d * (1 - a) * 1.4f), (v - .5f) * .356f * (1 - .06f * a * a)); }); Keep_(bl.transform, bege); bl.transform.localPosition = Vector3.zero; bl.Draw(); }
        var ib = Leaf.Make("덮은 이불", Pm("이불속", .04f), Pm("이불별", .05f), 46, 18, (u, v) => { float a = Mathf.Lerp(-1.60f, 1.60f, u), k = Mathf.SmoothStep(0, 1, Mathf.Clamp01(v * 1.9f)), h = Mathf.Lerp(Mathf.Lerp(.035f, .345f, open), .43f, k), w = Mathf.Lerp(.47f, .56f, v), f = .012f * Mathf.Sin(a * 9 + v * 5) + .009f * Mathf.Sin(a * 17 - v * 9) + .014f * Mathf.Sin(a * 4 + t * .9f) * (1 - v); var q = rt * (Mathf.Sin(a) * w) + fw * (Mathf.Lerp(.33f, -.95f, v) + .05f * Mathf.Cos(a) * (1 - v) * (1 - open)); return new Vector3(q.x, Mathf.Max(.004f, Mathf.Cos(a) * h + f * Mathf.Clamp01(Mathf.Cos(a) * 3)), q.z); }); Keep_(ib.transform, null); ib.transform.position = new Vector3(e0.x, y, e0.z);
        var vg = new GameObject("문밖 말소리"); left.Add(vg); var va = vg.AddComponent<AudioSource>(); va.spatialBlend = 0; var low = vg.AddComponent<AudioLowPassFilter>(); bool bed = true; Vector2 lk = default; float nod = 0, nodTo = 0;
        var late = new GameObject("이불 속").AddComponent<Late>(); left.Add(late.gameObject); late.go = () =>
        {
            if (stop) return; float dt = Time.deltaTime; t += dt; open = Mathf.MoveTowards(open, hold ? want : want, dt * (want > open ? 2.6f : 3.4f)); float o = Ease_(open); low.cutoffFrequency = Mathf.Lerp(420, 9000, o * o); va.volume = Mathf.Lerp(.34f, 1, o); wet = Mathf.MoveTowards(wet, cry ? .10f : 0, dt * (cry ? .040f : .14f)); nod = Mathf.MoveTowards(nod, nodTo, dt * 11); Heurim(Mathf.Min(1, wet + .30f * jolt * (cry ? 1 : .4f))); if ((sob -= dt) < 0) { sob = Random.Range(1.6f, 3.2f) * (cry ? 1 : 2.6f); if (cry && Random.value < .45f) Huneukkim(.24f); else Sfx.Play(ear, Hulj("나", 1500, 3000), cry ? .30f : .16f, Random.Range(.94f, 1.08f)); jolt = cry ? 1 : .5f; } jolt = Mathf.MoveTowards(jolt, 0, dt * 3.6f);
            var m = bot ? new Vector2(8 * Mathf.Sin(t * .6f), 3 * Mathf.Sin(t * .4f)) : Pad.Look(dt) * .5f + (Vector2)lk; lk = Vector2.ClampMagnitude(m, 13); if (!bed) return; ib.Draw(); var pos = e0 + Vector3.up * (.010f * Mathf.Sin(jolt * Mathf.PI) * jolt + .003f * Mathf.Sin(t * 1.5f)); var d = Quaternion.AngleAxis(lk.x, Vector3.up) * Quaternion.AngleAxis(lk.y + nod, rt) * (l0 - e0); eye.Slide(pos, pos + d);
        };
        yield return Fade(false, 1.0f); yield return new WaitForSeconds(.6f); yield return Part("이불1"); Sfx.Play(va, "clack", .5f, .8f); yield return new WaitForSeconds(.7f); Sfx.Play(va, "glass", .3f, .8f);
        // 엿듣기
        IEnumerator Deul() { float b = 0; while (hold) { b += Time.deltaTime; want = (bot ? b > 1.2f && Mathf.Repeat(b, 9) < 7 : Nul_) ? 1 : 0; yield return null; } } hold = true; StartCoroutine(Deul()); ui.Keys("E 누르고 있기", "이불 들추기"); if (mom) mom.Look(new Vector3(.4f, y + 1, -1.1f)); yield return Eotdeut("엿듣기", va, () => open, mom); hold = false; ui.Keys(); ui.Wipe(); yield return null; want = 0; yield return new WaitForSeconds(.9f);
        // 문틈으로 하나 굴러옴
        want = .82f; voice["누나"] = new Vector3(-2.05f, y + 1.15f, -.50f); yield return new WaitForSeconds(.35f); yield return Part("누나왔다"); var yo = Sopum("요구르트"); yo.localScale = Vector3.one * 1.25f; Vector3 p0 = new Vector3(-2.36f, y + .0200f, -.46f), p1 = new Vector3(-2.64f, y + .0200f, .14f); nodTo = 8; var rd = (p1 - p0).normalized; var ax = Vector3.Cross(Vector3.up, rd); float went = 0, all = (p1 - p0).magnitude; int turns = 0; yo.SetPositionAndRotation(p0, Quaternion.LookRotation(rd, ax));
        yield return Over_(1.25f, u => { float s = 1 - Mathf.Pow(1 - u, 2.2f); went = s * all; float ang = went / .0235f * Mathf.Rad2Deg; if ((int)(ang / 150) != turns) { turns = (int)(ang / 150); Sfx.Play(ear, "tok", .16f * (1 - u * .6f), 2.0f + .1f * (turns % 2)); } yo.SetPositionAndRotation(p0 + rd * went + ax * (.03f * Mathf.Sin(u * 2.6f)), Quaternion.AngleAxis(ang, ax) * Quaternion.LookRotation(rd, ax) * Quaternion.Euler(0, 0, 0)); }); yield return Part("요구르트말"); ui.Keys("E", "가져오기"); for (float w = 0; !Pad.Use && !(bot && w > .8f) && w < 12; w += Time.deltaTime) yield return null; ui.Keys(); cry = false;
        // 이불 속으로 끌어당겨서 먹음. 깜깜하고 소리만 남
        var y0 = yo.position; yield return Over_(.34f, u => yo.position = Vector3.Lerp(y0, e0 + fw * .17f + Vector3.down * .13f, Ease_(u))); want = 0; nodTo = 0; Sfx.Play(ear, "rustle", .4f, .9f); yield return new WaitForSeconds(.55f); yo.gameObject.SetActive(false); Sfx.Play(ear, "stretch", .22f, 1.9f); yield return new WaitForSeconds(.40f); Sfx.Play(ear, "ttak", .16f, 2.0f); yield return new WaitForSeconds(.45f); for (int i = 0; i < 4; i++) { Sfx.Play(ear, Nyam.Sori("꿀꺽"), .30f, 1.25f + .04f * i); yield return new WaitForSeconds(i == 2 ? .62f : .36f); } Sfx.Play(ear, Hulj("나", 1500, 3000), .25f); yield return new WaitForSeconds(1.0f);
        // 베개 뒤집기
        want = .5f; ui.Keys("E", "베개 뒤집기"); for (float w = 0; !Pad.Use && !(bot && w > .8f) && w < 12; w += Time.deltaTime) yield return null; ui.Keys(); bed = false; var eA = e0; Vector3 eB = new Vector3(-2.90f, y + .56f, 1.16f), lB = new Vector3(-2.90f, y + .10f, .70f); ib.gameObject.SetActive(false); yield return Over_(.45f, u => { float k = Ease_(u); eye.Slide(Vector3.Lerp(eA, eB, k), Vector3.Lerp(eA + (l0 - e0) * .5f, lB, k)); }); Sfx.Play(ear, "flap", .35f, .8f); var b0 = bege.position; yield return Over_(.52f, u => { bege.position = b0 + Vector3.up * (.24f * Mathf.Sin(u * Mathf.PI)); bege.rotation = Quaternion.Euler(Ease_(u) * 180, 0, 6 * Mathf.Sin(u * Mathf.PI)); }); Sfx.Play(ear, "puff", .3f, .8f); Sfx.Play(ear, "teok", .20f, .7f); yield return new WaitForSeconds(.35f);
        Vector3 eC = new Vector3(-2.93f, y + .205f, .90f), lC = new Vector3(-3.42f, y + .34f, 1.62f); yield return Over_(.62f, u => { float k = Ease_(u); eye.Slide(Vector3.Lerp(eB, eC, k), Vector3.Lerp(lB, lC, k)); boy.cam.roll = 24 * k; }); Sfx.Play(ear, "sarak", .3f, .8f); yield return new WaitForSeconds(.8f);
        // 눈이 감김
        foreach (var (to, sec) in new[] { (.42f, .8f), (.85f, .6f), (.22f, 1.0f), (.60f, .9f), (0f, 1.5f) }) { float f = kkeop && kkeop.enabled ? look : 1; yield return Over_(sec, u => { look = Mathf.Lerp(f, to, Ease_(u)); Nunkkeop(look); Heurim(Mathf.Max(wet, 1 - look)); }); } stop = true; yield return new WaitForSeconds(2.0f);
        // 옆에 와서 앉음. 눈은 감고 있음
        if (mom) { mom.Body(""); mom.Put(new Vector3(-3.49f, y + .10f, 1.70f), 92, true); mom.Body("밥"); mom.Look(new Vector3(-2.9f, y + .15f, 1.8f)); mom.Pin(90); } me.Put(new Vector3(-2.90f, y + .06f, 1.40f), 180, true); me.Body("엎드림"); Boim(me, true); if (me.head) me.head.localScale = Vector3.one * .001f; lC = new Vector3(-3.42f, y + .56f, 1.60f); eye.Fix(eC, lC, 54); var yg = Sopum("연고"); if (mom) { var tb = new GameObject("쥔 연고").AddComponent<Late>(); left.Add(tb.gameObject); tb.go = () => { if (mom && yg) yg.SetPositionAndRotation(SonJari(mom, 1, mom.transform.position), mom.transform.rotation * Quaternion.Euler(0, 0, 70)); }; } Bam.Torch(new Vector3(-2.2f, y + 1.5f, -.3f), Vector3.down, .85f, -1); if (room) room.intensity *= .45f; yield return null; Sfx.Play(ear, "clack", .16f, .7f); for (int i = 0; i < 4; i++) { yield return new WaitForSeconds(.42f); Sfx.Play(ear, "step", .10f, .75f + .05f * (i % 2)); } yield return new WaitForSeconds(.7f); Sfx.Play(ear, "sarak", .34f, .75f); yield return new WaitForSeconds(1.1f); Sfx.Play(ear, "crank", .12f, 1.9f); yield return new WaitForSeconds(.22f); Sfx.Play(ear, "crank", .10f, 2.1f); yield return new WaitForSeconds(.5f); Sfx.Play(ear, "tick", .16f, .9f); yield return new WaitForSeconds(1.0f);
        float ee = 0, rub = 0, whole = 0, cold = 1.4f, sn = 3.2f, calm = 0, ph = 0; bool halt = false; ui.Keys("E 누르고 있기", "눈 뜨기");
        while (rub < 13 && whole < 34)
        {
            yield return null; float dt = Time.deltaTime; whole += dt; bool press = bot ? whole is > 3.5f and < 6.5f || whole is > 9.5f and < 11.2f : Nul_; ee = Mathf.MoveTowards(ee, press ? 1 : 0, dt * (press ? .55f : 1.5f)); Nunkkeop(Ease_(ee) * .92f); Heurim(Mathf.Max(0, 1 - 1.15f * Ease_(ee))); eye.Slide(eC + Vector3.up * (.003f * Mathf.Sin(whole * 1.2f)), lC); if (ee > .62f) { halt = true; calm = 1.3f; } else if (halt && ee < .25f && (calm -= dt) < 0) halt = false;
            if (!halt) { rub += dt; ph += dt * 2.1f; if ((cold -= dt) < 0) { cold = 1.5f; Sfx.Play(ear, "sabak", .055f, .62f); } if ((sn -= dt) < 0) { sn = Random.Range(3.0f, 4.6f); Sfx.Play(ear, Hulj("엄마", 950, 1900), .15f, Random.Range(.94f, 1.04f)); } } if (mom && mom.act) { mom.Look(halt ? eC : new Vector3(-2.9f, y + .15f, 1.8f)); mom.Pin(90); Son1(mom, 0, new Vector3(-2.97f + .030f * Mathf.Cos(ph), y + .265f, 1.80f + .06f * Mathf.Sin(ph)), 1); }
        }
        ui.Keys(); yield return Over_(.5f, u => { ee = Mathf.Lerp(ee, 0, u); Nunkkeop(ee * .92f); }); yield return new WaitForSeconds(.5f); if (N("병아리") > 0) { Sfx.Play(ear, "ppyak", .10f, .95f); yield return new WaitForSeconds(.9f); yield return Part("재우기"); } Sfx.Play(ear, "sarak", .36f, .7f); yield return new WaitForSeconds(1.0f); for (int i = 0; i < 3; i++) { Sfx.Play(ear, "step", .07f, .75f); yield return new WaitForSeconds(.46f); } Sfx.Play(ear, "clack", .10f, .65f); yield return Fade(true, .8f); boy.cam.roll = 0; Nunkkeop(1); Heurim(0); Bam.Set(0); if (me.head) me.head.localScale = Vector3.one; me.Body(""); play_ += 60; yield return Wait(.6f, false);
    }

    // ── 긴 바지 ── 장면마다 한 번씩 불러야 함
    IEnumerator Ginbaji()
    {
        var a = IyArt.One; var sk = me ? me.folk.GetComponentInChildren<SkinnedMeshRenderer>() : null; if (!sk || !a.gin) { Note("긴 바지 없음"); yield break; } var all = new Dictionary<string, Transform>(); foreach (var t in me.GetComponentsInChildren<Transform>(true)) if (!all.ContainsKey(t.name)) all[t.name] = t; var l = new Transform[a.ginBone.Length]; for (int i = 0; i < l.Length; i++) if (!all.TryGetValue(a.ginBone[i], out l[i])) Note("뼈 없음 " + a.ginBone[i]); sk.sharedMesh = a.gin; sk.bones = l; me.folk.Wear(a.ginMap[0], a.ginMap[1]); yield return null; yield return null;
    }
}
