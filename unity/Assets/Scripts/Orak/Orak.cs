using System.Collections;
using UnityEngine;

// 오락실 기계랑 피시방 자리. 앉아서 손잡이를 잡고 화면 속 게임(Pan)을 함. 아무도 안 하면 혼자 돌아가고, player가 있으면 그 애가 하는 중이라 못 앉음
public partial class Orak : Thing
{
    public string kind = "별똥대", body = "cab"; public Renderer screen; public Transform stick, wheel, mouse; public Transform[] btn = new Transform[0]; public Texture2D sheet; public TextAsset rects; public AudioSource speaker; public int price = 100; public FolkAnim player, mate; public Vector3 stand; public Vector3[] by = new Vector3[0];
    Pan g; PanBa ba; readonly System.Collections.Generic.Dictionary<string, Pan> disk = new System.Collections.Generic.Dictionary<string, Pan>(); Vector2 cur = new Vector2(128, 96), nudge; static float paid; public static void Free(float sec) => paid += sec; Texture2D tex; Vector3[] btn0; Quaternion wheel0; Vector3 mouse0; float late, lean, push, press, press2, over; bool mine; static readonly int Map = Shader.PropertyToID("_BaseMap"), Tiling = Shader.PropertyToID("_BaseMap_ST"); static readonly System.Collections.Generic.Dictionary<string, float> hard = new System.Collections.Generic.Dictionary<string, float>(); Toucher boy;
    public Pan Game => g; string now; string Best => (Debug.isDebugBuild ? "orak_test_" : "orak_") + (now ?? kind); bool Pc => body == "pcd"; bool Race => body == "race";
    float Gi => Pc ? 7 : Race ? 20 : 17;      // 앉아서 숙인 만큼. 오락기는 조이스틱까지 팔이 모자라서 더 숙임
    float SeatY => Race ? .80f : Pc ? .60f : .60f; float SeatZ => Race ? .37f : Pc ? .475f : .45f;

    void Awake()
    {
        Pan.Sheet(sheet, rects.text); g = Pan.New(kind, Mathf.Abs(transform.position.GetHashCode()) % 9973); tex = new Texture2D(Pan.W, Pan.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; var m = new MaterialPropertyBlock(); m.SetTexture(Map, tex); if (body == "cab") m.SetVector(Tiling, new Vector4(1.05f, 1.13f, -.025f, -.015f)); else if (Pc) m.SetVector(Tiling, PcTile); if (Pc) m.SetFloat("_Gain", .68f); screen.SetPropertyBlock(m);
        Wire(g); g.best = PlayerPrefs.GetInt(Best, 0); btn0 = System.Array.ConvertAll(btn, b => b.localPosition); if (wheel) wheel0 = Quaternion.Inverse(transform.rotation) * wheel.rotation; if (mouse) mouse0 = mouse.localPosition; late = (Mathf.Abs(transform.position.GetHashCode()) % 8) * .02f;
        if (g is PanBa pb) { ba = pb; ba.locked = true; ba.Play(); } else if (player) { g.Play(); g.t = 5; } else { g.Demo(); if (kind == "별똥대" || kind == "질주") for (int i = 0; i < 160; i++) g.Step(.03f, default); }
    }
    void Wire(Pan g)
    {
        g.bip = (a, b, c, d) => { if (mine) Sfx.Bip(speaker, a, b, c, d * 1.6f); else if (player || d > .1f) Sfx.Bip(speaker, a, b, c, d * (player ? .5f : .25f)); };
    }
    void OnDestroy() { if (sum != null) Sumgi(false); if (tex) Destroy(tex); }

    void Update()
    {
        bool su = mine && !Race && Camera.main && (Camera.main.transform.position - Shot.position).sqrMagnitude < .02f; if (su != (sum != null)) Sumgi(su);
        if (mine) { Geudae();
#if EOL
            NamBonae();
#endif
            return; }
#if EOL
        if (NamHaneun()) return;
#endif
        if (!boy) boy = FindAnyObjectByType<Toucher>(); float dt = Time.deltaTime, d = boy ? (boy.transform.position - transform.position).sqrMagnitude : 0; if (d > 80) return;
        if (player) { var i = g.Robot(); if (g.mode == Pan.Mode.Over) { if ((over += dt) > 3.5f) { over = 0; g.Play(); } } g.Step(dt, i); Sit(player, 1); Hands(player, 1, i, dt); if (player.look != screen.transform) { if (!player.look || player.look.name != "화면 눈길") { var q = new GameObject("화면 눈길").transform; q.position = screen.bounds.center; player.look = q; } player.lookRange = 9; player.lookTilt = 55; } } else g.Step(dt, default);
        if ((late -= dt) > 0) return; late = g == ba ? 1.5f : d < 9 ? 1 / 24f : 1 / 10f; if (screen.isVisible) Show();
    }
    // 서는 자리가 옆 물건 속이면 둘레 트인 데로 바꿈(레이싱 기계 오른쪽이 노래방 칸 벽이었음)
    void Teuin(Toucher t) { var cc = t.GetComponent<CharacterController>(); stand.y = t.transform.position.y; if (Kkim.Neolbi(stand, cc) >= Kkim.Jop) return; if (Kkim.Chatgi(stand, cc, out var to)) { stand = to; by = new Vector3[0]; } }
    void NamKkeut_()
    {
#if EOL
        NamBonae(true);
#endif
    }
    // 이마 자리에서 볼 땐 내 몸을 안 그림. 안 그러면 조금만 움직여도 내 머리가 화면을 가림
    System.Collections.Generic.List<(Renderer r, UnityEngine.Rendering.ShadowCastingMode m)> sum;
    void Sumgi(bool on) { if (!on) { foreach (var (q, m) in sum) if (q) q.shadowCastingMode = m; sum = null; return; } sum = new System.Collections.Generic.List<(Renderer, UnityEngine.Rendering.ShadowCastingMode)>(); var t = FindAnyObjectByType<Toucher>(); if (!t) return; foreach (var q in t.GetComponentsInChildren<Renderer>()) if (q.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly) { sum.Add((q, q.shadowCastingMode)); q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; } }
    void Show() { if (boardOn && g.mode == Pan.Mode.Demo) g.Board(rank, mark); else g.Draw(); Blit(); }
    void Blit() { var k = new Color32(4, 4, 6, 255); for (int i = 0; i < Pan.W; i++) g.px[i] = g.px[(Pan.H - 1) * Pan.W + i] = k; for (int i = 0; i < Pan.H; i++) g.px[i * Pan.W] = g.px[i * Pan.W + Pan.W - 1] = k; tex.SetPixels32(g.px); tex.Apply(false); }

    public override Vector3 Mark => At(0, -.36f, Race ? 1.25f : 1.12f);
    public override float Far(Vector3 who) { if (player) return 1e9f;
#if EOL
        if (nam >= 0) return 1e9f;
#endif
        return Mathf.Min(D(stand, who), D(At(0, -SeatY, 0), who)); } static float D(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    // 오락기는 이마 앞에서 봄. 뒤에서 보면 제 머리가 화면을 반이나 가림
    Pose Shot { get { var at = screen.bounds.center; var p = Race ? At(.0f, -1.30f, 1.66f) : Pc ? At(0, -.44f, 1.10f) : At(0, -.43f, 1.35f); return new Pose(p, Quaternion.LookRotation(at - transform.up * (Race ? .05f : Pc ? .02f : .07f) - p)); } }

    void Sit(FolkAnim b, float w) { var p = At(0, -SeatY, 0); p.y = b.transform.position.y; b.transform.SetPositionAndRotation(p, Quaternion.Euler(0, Yaw(0, 1), 0)); b.seat = SeatZ + .075f; b.sit = w; b.lean = Gi * w; }
    // 손잡이, 단추, 핸들, 마우스에 손을 붙임
    void Hands(FolkAnim b, float w, Pan.In i, float dt)
    {
        lean = Mathf.Lerp(lean, i.move.x, 1 - Mathf.Exp(-22 * dt)); push = Mathf.Lerp(push, i.move.y, 1 - Mathf.Exp(-22 * dt)); press = Mathf.MoveTowards(press, i.a ? 1 : 0, dt * 18); if (i.bd) press2 = 1; press2 = Mathf.MoveTowards(press2, 0, dt * 7); var l = b.grip[1]; var r = b.grip[0]; l.w = r.w = w; l.spread = r.spread = 1.0f;
        if (Race) { float a = -lean * 62; var c = At(0, -.215f, .905f); var n = At(0, -.62f, 1.09f) - c; var spin = Quaternion.AngleAxis(-a, n.normalized); wheel.rotation = spin * transform.rotation * wheel0; l.ext = r.ext = .05f; l.at = c + spin * (At(-.145f, -.235f, .925f) - c); r.at = c + spin * (At(.145f, -.235f, .925f) - c); b.kick = 0; return; }
        if (Pc && g.Mouse || Pc && g is PanTeuk) { nudge = Vector2.Lerp(nudge, g.Mouse ? new Vector2((i.m.x / Pan.W - .5f) * .085f, (.5f - i.m.y / Pan.H) * .06f) : Vector2.ClampMagnitude(i.d * .0022f, .03f), 1 - Mathf.Exp(-(g.Mouse ? 30 : 10) * dt)); var m0 = mouse.parent.TransformPoint(mouse0) + transform.rotation * new Vector3(nudge.x, 0, nudge.y); mouse.position = m0; l.ext = .085f; l.at = At(-.19f + lean * .018f, -.225f, .748f + .006f * (1 - Mathf.Abs(lean))); r.ext = .075f; r.at = m0 + Vector3.up * (.034f - .005f * (i.ho || i.a ? 1 : 0)); return; }
        if (Pc) { mouse.localPosition = mouse0; l.ext = .085f; l.at = At(-.19f + lean * .018f, -.225f, .748f + .006f * (1 - Mathf.Abs(lean))); r.ext = .085f; r.at = At(-.03f, -.255f, .748f + .012f * (1 - press)); return; }
        if (stick) stick.localRotation = Quaternion.Euler(-16 * push, 0, 16 * lean) ; l.ext = .055f; l.at = stick.position + stick.up * .082f; for (int k = 0; k < btn.Length; k++) btn[k].localPosition = btn0[k] - Vector3.up * .007f * (k == 1 ? press : k == 2 ? press2 : 0); r.ext = .085f; r.at = Vector3.Lerp(btn[1].position, btn[2].position, press2) + Vector3.up * (.024f * (1 - Mathf.Max(press, press2)) + .006f);
    }

    static readonly string[] Broke = { "백 원만 더 있으면.", "돈이 없네." }, Dead = { "아!", "아, 진짜.", "아 잠깐." }, Good = { "앗싸.", "오.", "됐다." }, Lost = { "아까비.", "한 판만 더.", "아, 죽었다.", "거의 다 했는데." }, Won = { "이겼다!", "깼다!", "앗싸, 이겼다." };
    static readonly string[] Beg = { "나 한 판만.", "야, 죽으면 나.", "옆에, 옆에!", "아 왜 거기로 가.", "나 이거 끝까지 가 봤는데.", "뒤에 온다." };
    public override IEnumerator Use(Toucher t)
    {
        if (t.Holding) { t.Me("다 먹고 하자."); yield break; } if (Purse.Won < price) { t.Me(price > 100 ? "돈이 모자라네." : Broke[Random.Range(0, 2)]); yield return new WaitForSeconds(.6f); yield break; }
        if (Pc) { yield return Room(t); yield break; }
        boy = t; var b = t.body; float face = Yaw(0, 1); Teuin(t); yield return t.Go(stand, face, by); var from = t.transform.position; var seat = At(0, -SeatY, 0); seat.y = from.y; b.seat = SeatZ + .075f; t.cam.near = .8f; Sfx.Play(t.ear, "creak", .16f, 1.3f);
        yield return Over(.42f, u => { t.transform.position = Vector3.Lerp(from, seat, Ease(u)); b.sit = Ease(Mathf.Clamp01(u * 1.25f)); b.hop = .05f * Mathf.Sin(u * Mathf.PI); }); b.hop = 0; t.cam.shot = Shot; t.cam.shotFov = Race ? 34 : 54; t.cam.shooting = t.talk.low = true; t.Look(screen.bounds.center); mine = true; Show();
        yield return Over(.3f, u => Hands(b, Ease(u), default, .02f)); Purse.Money(-price); Sfx.Play(t.ear, "coin", .7f); yield return new WaitForSeconds(.4f); if (hard.TryGetValue(kind, out var h)) g.Hard = h; string say = null; g.feel = s => say = s; g.Play(); t.talk.Hint(Keys()); float jolt = 0, talk = 3, beg = 7, tm = 0; bool told = false; var keys = g.Keys;
        while (true)
        {
            yield return null; float dt = Time.deltaTime; tm += dt; talk -= dt; beg -= dt; var i = Meok.robot ? g.Robot() : Read(); g.Step(dt, i); Hands(b, 1, i, dt); Show();
            if (say != null) { if (say == "아야") { jolt = 1; if (talk < 0) { t.Me(Dead); talk = 5; } } else if (say == "좋음" && talk < 0) { t.Me(Good); talk = 6; } else if (say == "불주먹" && talk < 0) { t.Me("불주먹!"); talk = 8; } else if (say == "이김" && g.mode == Pan.Mode.Play) { t.Me(Good); talk = 5; } say = null; }
            jolt = Mathf.MoveTowards(jolt, 0, dt * 4); b.hop = Mathf.Sin(jolt * Mathf.PI) * .03f; b.lean = Gi + 5 * (g.mode == Pan.Mode.Play ? Mathf.PerlinNoise(tm * .4f, 3) : 0); if (mate && beg < 0 && g.mode == Pan.Mode.Play) { beg = Random.Range(9f, 16f); t.talk.Tell(Head_(mate), Beg[Random.Range(0, Beg.Length)]); }
            if (g.mode == Pan.Mode.Over)
            {
                if (!told) { told = true; tm = 0; hard[kind] = g.Hard; t.Me(g.won ? Won : g.record ? new[] { "신기록이다!" } : Lost); if (g.record) { PlayerPrefs.SetInt(Best, g.best); PlayerPrefs.Save(); } t.talk.Hint("E", Pc ? "한 판 더" : "백 원 더 넣기", "Esc", "일어나기"); }
                if (tm > .5f && (Pad.Use || Meok.robot && tm > 1.5f && again-- > 0)) { if (!Pc && Purse.Won < price) { t.Me("돈 다 썼다."); yield return new WaitForSeconds(.8f); break; } if (!Pc) { Purse.Money(-price); Sfx.Play(t.ear, "coin", .7f); } told = false; g.Play(); t.talk.Hint(Keys()); } else if (Meok.robot && tm > 1.6f) break;
            }
            if (Pad.Back || Meok.robot && tm > Quit) break;
        }
        if (g.record && g.best > 0) { PlayerPrefs.SetInt(Best, g.best); PlayerPrefs.Save(); } g.feel = s => { }; g.Demo(); mine = false; NamKkeut_(); t.talk.Hint(); t.cam.shooting = t.talk.low = false; b.hop = 0; yield return Over(.25f, u => Hands(b, 1 - Ease(u), default, .02f)); b.grip[0].w = b.grip[1].w = 0;
        yield return Over(.4f, u => { t.transform.position = Vector3.Lerp(seat, from, Ease(u)); b.sit = 1 - Ease(u); b.lean = Gi * (1 - u); }); for (int k = by.Length - 1; k >= 0; k--) yield return t.Go(by[k], Yaw(0, 1));
    }
    // 피시방 자리. 오백 원에 삼십 분(진짜 시간으로 6분), 바탕화면에서 골라 켜고 몇 판이든 함. 시간이 다 되면 잠김
    static readonly string[] Up = { "아, 지금 이기고 있었는데!", "아 잠깐만, 이것만.", "벌써 삼십 분이야?" };
    IEnumerator Room(Toucher t)
    {
        boy = t; var b = t.body; float face = Yaw(0, 1); Teuin(t); yield return t.Go(stand, face, by); var from = t.transform.position; var seat = At(0, -SeatY, 0); seat.y = from.y; b.seat = SeatZ + .075f; t.cam.near = .8f; Sfx.Play(t.ear, "creak", .16f, 1.3f);
        yield return Over(.42f, u => { t.transform.position = Vector3.Lerp(from, seat, Ease(u)); b.sit = Ease(Mathf.Clamp01(u * 1.25f)); b.hop = .05f * Mathf.Sin(u * Mathf.PI); }); b.hop = 0; t.cam.shot = Shot; t.cam.shotFov = 47; t.cam.shooting = t.talk.low = true; t.Look(screen.bounds.center); mine = true; string say = null; float talk = 2, jolt = 0, tm = 0, whole = 0; int rounds = 0; bool told = false, stop = false; Show();
        yield return Over(.3f, u => Hands(b, Ease(u), new Pan.In { m = cur }, .02f)); if (paid < 60) { Purse.Money(-price); Sfx.Play(t.ear, "coin", .6f); t.Me("삼십 분이요."); paid = 1800; yield return new WaitForSeconds(.5f); } ba.locked = false; ba.left = paid; ba.Play(); g = ba; Sfx.Bip(speaker, 520, 780, .25f, .2f); void Desk() { g = ba; ba.Play(); now = null; tm = 0; t.talk.Hint("마우스", "두 번 눌러서 켜기", "Esc", "일어나기"); } Desk();
        while (!stop)
        {
            yield return null; float dt = Time.deltaTime; tm += dt; whole += dt; talk -= dt; paid = ba.left = Mathf.Max(g.Mukkim ? 1 : 0, ba.left - dt * 5); var i = Meok.robot ? g is PanBa ? ba.Hand() : g.Robot() : ReadPc(); if (Meok.robot) cur = i.m; g.Step(dt, i); Hands(b, 1, i, dt); Show(); if (say != null) { if (say == "아야") { jolt = 1; if (talk < 0) { t.Me(Dead); talk = 7; } } else if (say == "좋음" && talk < 0) { t.Me(Good); talk = 7; } say = null; } jolt = Mathf.MoveTowards(jolt, 0, dt * 4); b.hop = Mathf.Sin(jolt * Mathf.PI) * .02f; b.lean = Gi + 5 * (g == ba ? 0 : Mathf.PerlinNoise(tm * .4f, 3));
            if (ba.left <= 0 && !ba.locked)
            {
                bool mid = g != ba && g.mode == Pan.Mode.Play; Store(); g = ba; now = null; ba.locked = true; ba.Play(); Show(); Sfx.Bip(speaker, 400, 200, .4f, .25f); t.Me(mid ? Up[Random.Range(0, 2)] : Up[2]); t.talk.Hint("E", "오백 원 더 내기", "Esc", "일어나기"); yield return new WaitForSeconds(.5f);
                while (true) { yield return null; if (Pad.Use) { if (Purse.Won < price) { t.Me("돈 다 썼다."); yield return new WaitForSeconds(.8f); stop = true; break; } Purse.Money(-price); Sfx.Play(t.ear, "coin", .6f); t.Me("아저씨, 삼십 분 더요."); yield return new WaitForSeconds(.6f); paid = ba.left = 1800; ba.locked = false; Desk(); break; } if (Pad.Back || Meok.robot) { stop = true; break; } } continue;
            }
            if (g == ba) { if (ba.open != null) { now = ba.open; ba.open = null;
#if EOL
                if (Iyagi.PcDoe(now)) now = "대기 " + now;      // 동네에서는 친구들이랑 하는 대기실부터
#endif
                if (!disk.TryGetValue(now, out var n)) { disk[now] = n = Pan.New(now, Random.Range(0, 9999)); Wire(n); } g = n; g.best = PlayerPrefs.GetInt(Best, 0); if (hard.TryGetValue(now, out var h)) g.Hard = h; g.Keep = PlayerPrefs.GetString(Best + "_keep", ""); g.feel = s => say = s; g.Play(); told = false; tm = 0; cur = new Vector2(128, 90); t.talk.Hint(Keys()); } else if (Pad.Back || Meok.robot && rounds >= 2) break; continue; }
            if (g.mode == Pan.Mode.Over) { if (!told) { told = true; tm = 0; t.Me(g.won ? Won : g.record ? new[] { "신기록이다!" } : Lost); Store(); t.talk.Hint("E", "한 판 더", "Esc", "끄기"); } if (tm > .5f && Pad.Use) { told = false; tm = 0; g.Play(); t.talk.Hint(Keys()); } } if (g.Anbakkum) t.talk.Hint(Keys()); if (Pad.Back && !g.Dwiro() || Meok.robot && tm > Quit) { Store(); if (Meok.robot) { PanBa.next++; rounds++; } Desk(); }
        }
        Store(); g = ba; now = null; ba.locked = true; ba.Play(); mine = false; NamKkeut_(); t.talk.Hint(); t.cam.shooting = t.talk.low = false; b.hop = 0; yield return Over(.25f, u => Hands(b, 1 - Ease(u), new Pan.In { m = cur }, .02f)); b.grip[0].w = b.grip[1].w = 0; yield return Over(.4f, u => { t.transform.position = Vector3.Lerp(seat, from, Ease(u)); b.sit = 1 - Ease(u); b.lean = Gi * (1 - u); });
        void Store() { if (g == ba || now == null) return; g.Kkeum(); hard[now] = g.Hard; if (Purse.memo) return; if (g.best > 0) PlayerPrefs.SetInt(Best, g.best); if (g.Keep != "") PlayerPrefs.SetString(Best + "_keep", g.Keep); PlayerPrefs.Save(); }
    }
    Pan.In ReadPc()
    {
        var m = Pad.Ms; var i = new Pan.In { move = Pad.Move, m = cur, bd = Pad.Again }; Vector2 d = m == null ? default : m.delta.ReadValue(); if (g.Mouse) { cur += new Vector2(d.x, -d.y) * (Pan.H / (Screen.height * .62f)); cur = new Vector2(Mathf.Clamp(cur.x, 0, Pan.W - 1), Mathf.Clamp(cur.y, 0, Pan.H - 1)); i.m = cur; i.a = Pad.Fire; i.ad = Pad.Tap; } else { i.a = Pad.Hit; i.ad = Pad.Click; i.d = d; if (!(g is PanTeuk)) i.bd |= Pad.Undo; } if (m != null) { i.cl = m.leftButton.wasPressedThisFrame; i.ho = m.leftButton.isPressed; i.rc = m.rightButton.wasPressedThisFrame; } return i;
    }
    int again = 1; public static float Quit = 40; string[] Keys() { var k = g.Keys; var o = new string[k.Length + 2]; for (int i = 0; i < k.Length; i++) o[i] = i % 2 == 0 ? Pad.Name(k[i]) : k[i]; o[k.Length] = "Esc"; o[k.Length + 1] = "그만"; return o; }
    static Pan.In Read() => new Pan.In { move = Pad.Move, a = Pad.Hit, ad = Pad.Click, b = false, bd = Pad.Again || Pad.Undo };
    static Transform Head_(FolkAnim f) { foreach (var q in f.GetComponentsInChildren<Transform>()) if (q.name == "Head") return q; return f.transform; }
    public override bool Still(Toucher t, int k) => false;
}
