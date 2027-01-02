using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// 지우개 따먹기. 한 책상에 둘에서 넷. 차례 없이 아무 때나 튕김(2027-01-02에 새로 짬)
// 마우스가 곧 검지 끝. 내 지우개 둘레를 돌아다니며 어느 쪽에서 누를지 고름. 왼쪽 단추는 꼬리를 눌러 폴짝(올라타면 뺏음), 오른쪽 단추는 뒤에서 밀기(책상 밖으로 떨구기, 떼어 놓기)
// 튕기면 손이 뒤로 빠졌다가 다시 얹힐 때까지 못 침. 헛친 애를 그때 덮치는 놀이
// 셈은 JiuJang, 그림은 JiuPan, 여기는 앉아서 보고 누르는 것만. 혼자 하면 나머지 자리는 컴퓨터 애들, 동네에서는 tong이 이어 줌
public class Jiu : Duel
{
    public Material rubberMat; public Mesh[] parts; public Transform chair0, chair1; public Sprite[] marks; [HideInInspector] public string last = ""; Vector3 c0, c1; Transform chair2, chair3;
    [System.NonSerialized] public readonly List<(Acting a, string who)> deo = new List<(Acting, string)>();      // 나랑 마주 앉은 애 말고 더 앉은 애들(혼자 할 때)
    [System.NonSerialized] public int na, n = 2; [System.NonSerialized] public JiuPan pan; JiuJang jang; public static float hard = .35f; int games; Ring ring; JiuJeom jeom; readonly string[] irum = new string[4]; 
    public interface ITong { int Na { get; } int N { get; } string Irum(int s); JiuRule R { get; } void Pan(JiuPan p); void Gyeo(Vector2 d); void Chigi(Vector2 d, bool pok); bool Kkeut { get; } } public static ITong tong;      // 동네에서 사람끼리 할 때

    protected override string[] Hello => new[] { "야, 너 필통에 지우개 몇 개 있냐?", "야, 지우개 갖고 와 봐. 내가 다 따 줄게." }; protected override string[] Again => new[] { "너 지우개 새로 샀냐? 앉아 봐.", "야, 지우개 한 판만 더 하자." };
    protected override Acting.Pose Rest => Hak.Idle_; float Z(int s) => JiuRule.Yeop(s, n); int Ma => n <= 2 ? 1 - na : na ^ 1;
    protected override Vector3 Stand_(int w) { int s = w == 0 ? na : Ma; return new Vector3(JiuRule.Jjok(s) * stand, 0, Z(s)); } protected override float Turn(int w) => JiuRule.Jjok(w == 0 ? na : Ma) < 0 ? 90 : -90; protected override Vector3 Fore(int w) => new Vector3(-JiuRule.Jjok(w == 0 ? na : Ma), 0, 0);
    protected override Vector3? Via(Vector3 from) => new Vector3(JiuRule.Jjok(na) * stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(JiuRule.Jjok(Ma) * (stand + .02f), 0, -.55f) };
    protected override void Start() { base.Start(); Chaeksang.On(this); c0 = chair0.localPosition; c1 = chair1.localPosition; }
    protected override Vector3 Arm => n <= 2 ? new Vector3(.155f, -.36f, .02f) : new Vector3(.155f, -.60f, -.04f);
    public void Ready() { if (tong != null) { n = tong.N; na = tong.Na; } else { n = Mathf.Clamp(2 + deo.Count, 2, 4); na = 0; } }      // 앉는 자리는 시작하기 전에 정해져야 함
    Acting Mom(int s) => s == na ? me : tong != null ? null : s == Ma ? him : deo[(s == 2 ? 0 : 1)].a;
    static Acting.Pose[] sugi; static Acting.Pose Sugi(float k) { if (sugi == null) { sugi = new Acting.Pose[7]; for (int i = 0; i < 7; i++) { float u = i / 6f; var p = Hak.Sit(Mathf.Lerp(0, 34, u), .74f, .30f); p.v[2] += -.03f + .15f * u; p.v[1] += .05f * u * u; p.Head(-Mathf.Lerp(4, 30, u)); p.Hand(.13f, .735f, .30f, -.15f, .745f, .24f + .10f * u); sugi[i] = p; } } return sugi[Mathf.Clamp(Mathf.RoundToInt(k * 6), 0, 6)]; }      // 멀리 누를수록 책상 위로 몸을 숙임. 왼손은 책상을 짚음

    protected override void Keep() { if (fp) return; for (int i = -1; i < 2; i++) Garim.Bom(W(new Vector3(i * .32f, .22f, 0)));      /* 옆에 서서 보던 애가 카메라 앞을 막으면 비쳐 보이게 */ for (int s = 0; s < n; s++) { var b = Mom(s); if (b && b.gameObject.activeInHierarchy) { var h = b.Head.position; Add(h + Vector3.up * .27f); Add(h + cam.transform.right * .16f); Add(h - cam.transform.right * .16f); } } Add(W(new Vector3(0, 0, .2f)), .8f); Add(W(new Vector3(0, 0, -.25f)), .8f); }
    void Bom(float sec) { float j = JiuRule.Jjok(na); if (n <= 2) cam.To(new Vector3(j * .44f, .64f, 0), new Vector3(j * .030f, 0, 0), 41, sec, .03f); else cam.To(new Vector3(j * .36f, .90f, Z(na) * .22f), new Vector3(j * .035f, 0, Z(na) * .09f), 35, sec, .03f); }      // 높은 데서 내려다봄. 낮으면 애들 머리랑 등이 책상을 덮음

    protected override IEnumerator Play()
    {
        phase = "앉기"; Ready(); var w0 = foot[0]; cam.To(new Vector3(.02f, .66f, -1.60f), new Vector3(0, .20f, 0), 42, .9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); Uija(); var s0 = Stand_(0); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(s0.x, w0.y, s0.z), u); yield return null; } foot[0] = new Vector3(s0.x, w0.y, s0.z); Snd("press", .4f); hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null);
        foreach (var (a, _) in deo) { a.Face(0); a.Go(Hak.Idle_, 4, .3f); } for (int s = 0; s < n; s++) irum[s] = tong != null ? tong.Irum(s) : s == na ? "나" : s == Ma ? foe : deo[s == 2 ? 0 : 1].who;
        while (true)
        {
            phase = "시작"; winner = story ? -2 : winner; me.Face(0); him.Face(0); met = true; Chiwo(); if (tong == null) jang = new JiuJang(n, (uint)Random.Range(1, int.MaxValue), Meoridel()); pan = JiuPan.Make(stage, tong != null ? tong.R : jang.r, parts, rubberMat, ear); pan.na = na; pan.puffs = puffs; pan.il = Nangi; if (jang != null) jang.nangi = pan.Nangi; ring ??= new Ring(stage, ringMat, (x, z) => .0015f, 1); if (!jeom) jeom = JiuJeom.Make(hud, pan, irum, na); else jeom.pan = pan;
            if (tong != null) tong.Pan(pan); else { jang.Sijak(); if (games == 0) Malhae(Random.value < .25f ? 0 : 1, "꺼냄"); } gyeo = new Vector2(-JiuRule.Jjok(na), 0); Eye(true); cam.Cut(); Bom(0); talk.Hint("마우스", "누를 쪽 고르기", "왼쪽 단추", "폴짝", "오른쪽 단추", "밀기"); while (pan.dan == 0 && !(tong != null && tong.Kkeut)) yield return null; phase = "치기"; hud.Big("시작!", .7f); while (pan.dan == 1 && !(tong != null && tong.Kkeut)) yield return null; talk.Hint();
            int ig = pan.igin; int w = (ig >> na & 1) == 0 ? 1 : (ig & ig - 1) != 0 ? -1 : 0; last = $"{(w == 0 ? "이김" : w < 0 ? "비김" : "짐")} {string.Join(" ", Enumerable.Range(0, n).Select(s => irum[s] + pan.r.Myeot(s)))} 친 것 {chin}"; chin = 0; yield return Finish(w, ig); winner = w; if (story || tong != null) yield break; phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만"); while (!Pad.Use) yield return null; talk.Hint(); winner = -2;
        }
    }
    // 옆에서 보는 애 화면에 책상이랑 지우개만 차림
    public JiuPan Gugyeong(JiuRule r, int su) { if (!sijak) { c0 = chair0.localPosition; c1 = chair1.localPosition; } n = su; Uija(); return JiuPan.Make(stage, r, parts, rubberMat, ear); } public void GugyeongKkeut() { n = 2; chair0.localPosition = c0; chair1.localPosition = c1; if (chair2) chair2.gameObject.SetActive(false); if (chair3) chair3.gameObject.SetActive(false); }
    JiuMeori[] Meoridel() { var m = new JiuMeori[n]; for (int s = 0; s < n; s++) if (s != na) { var g = Seonggyeok.Of(irum[s]); m[s] = new JiuMeori(Random.Range(1, 1 << 30)) { sil = Mathf.Clamp01(hard + (g.som - .5f) * .5f), geup = g.geup, nun = Mathf.Clamp01(g.nun * Mathf.Lerp(.4f, 1.1f, hard)) }; } return m; }
    void Uija() { chair0.localPosition = c0 + stage.InverseTransformVector(Vector3.zero); var l = new[] { chair0, chair1, chair2, chair3 }; if (n > 2 && !chair2) l[2] = chair2 = Instantiate(chair0, chair0.parent); if (n > 3 && !chair3) l[3] = chair3 = Instantiate(chair1, chair1.parent); for (int s = 0; s < 4; s++) if (l[s]) { l[s].gameObject.SetActive(s < n); var p = L(l[s].position); var b = L((s % 2 == 0 ? chair0 : chair1).parent.TransformPoint(s % 2 == 0 ? c0 : c1)); l[s].position = W(new Vector3(b.x, b.y, n <= 2 ? b.z : Z(s))); } }

    // ── 치기 ── gyeo는 지우개가 갈 쪽. 손끝은 그 반대쪽 가장자리에
    Vector2 gyeo, sonV; int chin; [System.NonSerialized] public Vector2 dwi; bool rWas; float[] ppaen = new float[4];      // dwi는 지우개 가운데서 본 손끝, ppaen은 막 치고 손이 빠진 만큼
    float naOut; bool KeomManBun() { for (int s = 0; s < n; s++) if (s != na && jang.meo[s] == null) return false; return true; }      // 나 말고는 다 컴퓨터인가
    protected override void Tick(float dt)
    {
        if (!pan) return; if (jang != null) { jang.Tick(dt); pan.dan = jang.dan; pan.nam = jang.nam; pan.igin = jang.igin; for (int s = 0; s < n; s++) if (jang.meo[s] is { } m && m.gyeo != Vector2.zero) pan.gyeo[s] = m.gyeo; }
        if (jang != null && pan.dan == 1 && pan.r.Myeot(na) == 0 && KeomManBun()) { if ((naOut += dt) > 2.5f) { naOut = 0; jang.Kkeutnam(); } } else naOut = 0;      // 혼자 할 때 내 것이 하나도 안 남으면 끝
        var x = pan.r.Panui(na); bool r = Pad.Ms != null && Pad.Ms.rightButton.isPressed || Pad.Gm != null && Pad.Gm.leftShoulder.isPressed, rc = r && !rWas; rWas = r; bool gy = fp && pan.dan < 2 && x != null; if (gy)
        {
            if (dwi.sqrMagnitude < 1e-6f) dwi = new Vector2(JiuRule.Jjok(na) * .03f, 0); dwi += Slide2(x.P + dwi, .012f, Pad.Stroke()); if (dwi.magnitude > .042f) dwi = dwi.normalized * .042f; if (dwi.magnitude > .006f) gyeo = -dwi.normalized; pan.gyeo[na] = gyeo; tong?.Gyeo(gyeo); bool doe = pan.dan == 1 && x.swi <= 0;
            if (doe && (Click || rc)) { chin++; if (jang != null) jang.Chigi(na, gyeo, !rc); else tong?.Chigi(gyeo, !rc); Rumble(.35f, .05f); cam.Punch(.35f); }
            var to = x.P + gyeo * JiuRule.Meori(x, !r); bool bak = Mathf.Abs(to.x) > JiuRule.Hx || Mathf.Abs(to.y) > JiuRule.Hz; if (x.p.y < .03f) ring.Set(to, .020f, bak ? new Color(1, .35f, .25f, doe ? .85f : .3f) : new Color(1, 1, 1, doe ? .8f : .25f)); else ring.Hide();
        }
        else ring?.Hide();
        if (fp) { foreach (var y in pan.r.ji) if (y.sang == 1) Garim.Bom(W(new Vector3(y.p.x, .02f, y.p.z))); Garim.Bom(W(new Vector3(0, .02f, .15f))); Garim.Bom(W(new Vector3(0, .02f, -.15f))); }
        for (int s = 0; s < n; s++) { var b = Mom(s); if (b && phase != "끝남" && phase != "끝") Pal(s, b, dt); } if (fp) Keunson(x, gy, dt);
    }
    // 손끝 자리. 다 얹혔으면 꼬리 끝, 막 쳤으면 뒤로 쑥 빠졌다가 돌아옴
    Vector3 Kkeut_(int s, JiuRule.Ji x, out float nul)
    {
        var d = pan.Bu(s); if (d.sqrMagnitude < .01f) d = new Vector2(-JiuRule.Jjok(s), 0); d.Normalize(); float u = x.swi <= 0 ? 0 : Mathf.Clamp01(x.swi / x.swiM), g = x.swi <= 0 ? 0 : Mathf.SmoothStep(0, 1, Mathf.Min((1 - u) * 7, 1)) * Mathf.SmoothStep(0, 1, Mathf.Min(u * 3.2f, 1)); nul = x.swi > 0 && u > .93f ? 1 : 0; var p = x.P - d * (JiuRule.Gajang(x, d) * .84f); float y = Mathf.Min(x.p.y, .03f) + JiuRule.Size[x.jong].y * .5f + .003f; var q = new Vector3(p.x, y, p.y); return q + new Vector3(JiuRule.Jjok(s) * .075f - d.x * .02f, .055f, -d.y * .02f) * g;
    }
    // 애들 팔
    void Pal(int s, Acting b, float dt)
    {
        var x = pan.r.Panui(s); if (x == null || pan.dan == 2) { if (b.reachW > 0) b.reachW = Mathf.MoveTowards(b.reachW, 0, dt * 4); b.Go(Hak.Idle_); return; } var p = Kkeut_(s, x, out float nu); int j = JiuRule.Jjok(s); float mal = Mathf.Clamp01((JiuRule.Hx - p.x * j) / (JiuRule.Hx * 2)); b.Go(Sugi(Mathf.Clamp01(mal * 1.2f - .22f)), 7, .15f); Momjit.Poke(b); b.grip++; var to = W(p); b.reach = b.reachW < .05f ? to : Vector3.Lerp(b.reach, to, 1 - Mathf.Exp(-26 * dt)); b.reachW = Mathf.MoveTowards(b.reachW, 1, dt * 4); b.See(W(new Vector3(x.p.x, .02f, x.p.z)));
    }
    Vector3 sonP; void Keunson(JiuRule.Ji x, bool gy, float dt) { int j = JiuRule.Jjok(na); if (!gy) { son.Hide(); sonP = Vector3.zero; return; } var p = Kkeut_(na, x, out float nu); sonP = sonP == Vector3.zero ? p : Vector3.Lerp(sonP, p, 1 - Mathf.Exp(-38 * dt)); son.bend = 10; son.Put(W(sonP), Wd(new Vector2(-j, .15f * -j)), Son.Press, -24, 24, Son.Press); float ga = 0; var ca = cam.transform.InverseTransformPoint(W(sonP)); foreach (var y in pan.r.ji) if (y != x && y.sang == 1) { var c = cam.transform.InverseTransformPoint(W(y.p)); float ux = (c.x / c.z - ca.x / ca.z), uy = (c.y / c.z - ca.y / ca.z); if (uy < .02f && uy > -.6f) ga = Mathf.Max(ga, Mathf.InverseLerp(.15f, .09f, Mathf.Abs(ux + uy * .45f)) * .6f); } son.Bichim(ga); }
    void Nangi(JiuRule.Il e, int was)
    {
        if (e.k == 7) { if (e.wi >= 0 && e.him > .3f) cam.Shake(.10f * e.him); return; } if (e.k is 5 or 6) { if (Mom(e.ju) is { } c) c.Kick(3, 12); return; } if (e.k == 8) { if (e.ju == na) dwi = Vector2.zero; return; }
        bool nae = e.ju == na && e.k != 1, jal = was == na && e.k != 1; if (e.k is 0 or 2) cam.Punch(nae || jal ? 1.2f : .5f); if (nae) { Snd("coin", .22f, 1.3f); Rumble(.7f, .09f); } if (e.k != 1) for (int s = 0; s < n; s++) if (Mom(s) is { } b) { if (s == e.ju) b.Face(2); else if (s == was) b.Face(4); }
        if (tong == null && Random.value < .6f) { if (e.k == 1) Mal(was, "걸침당함"); else if (e.k == 4) Mal(was, "떨어짐"); else if (Random.value < .5f) Mal(e.ju, "땀"); else Mal(was, "뺏김"); }
    }
    // 여럿이라 누가 하는 말인지 따로 고름. 내 말은 잘 안 함
    void Mal(int s, string when) { if (s < 0 || tong != null || Real.Now < malHu || s == na && Random.value < .6f) return; var b = Mom(s); if (!b) return; var t = Malssi.Neo(Malssi.Get(irum[s], when, Nori_), "너"); if (t == "") return; malHu = Real.Now + 3.2f; talk.Tell(b.Head, t, s == na, true); } float malHu;

    IEnumerator Finish(int w, int ig)
    {
        phase = "끝남"; games++; hard = Mathf.Clamp(hard + (w == 0 ? .09f : -.06f), .05f, 1); ring.Hide(); hud.Tag(); if (Jong) Sfx.Play(ear, Jong, .5f); yield return new WaitForSeconds(.9f); for (int s = 0; s < n; s++) if (Mom(s) is { } b) { b.reachW = 0; b.grip++; } Eye(false); cam.Cut(); cam.To(new Vector3(.02f, .64f, -1.62f), new Vector3(0, .24f, 0), 42, 0); cam.To(new Vector3(.02f, .60f, -1.50f), new Vector3(0, .24f, 0), 41, 3);
        hud.Big(w == 0 ? "이겼다!" : w < 0 ? "비겼다" : "졌다", 2, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); for (int s = 0; s < n; s++) if (Mom(s) is { } b) { bool up = (ig >> s & 1) != 0; b.Go(up ? Hak.Yay : Hak.Droop, 3, .5f); b.Face(up ? 2 : 4); } if (tong == null) StartCoroutine(Kkeutmal(w == 0 ? 0 : 1, null, .6f)); for (int i = 0; i < 3; i++) { puffs.Bits(new Vector2(Random.Range(-.2f, .2f), 0), 12); yield return new WaitForSeconds(.45f); } yield return new WaitForSeconds(1.9f);
    }
    static AudioClip Jong => Sfx.Jin("jong") is { } a && a ? a : Sfx.Jin("glass");
    void Chiwo() { jang?.Chiwo(); jang = null; if (pan) Destroy(pan.gameObject); pan = null; }
    protected override void Clean() { Chiwo(); if (jeom) Destroy(jeom.gameObject); jeom = null; ring?.Hide(); foreach (var (a, _) in deo) if (a) { a.reachW = 0; a.Off(); a.Face(0); } n = 2; na = 0; chair0.localPosition = c0; chair1.localPosition = c1; if (chair2) chair2.gameObject.SetActive(false); if (chair3) chair3.gameObject.SetActive(false); }
    void OnDestroy() => Chiwo();
    void LateUpdate() { if (!on) return; if (deo.Count > 0) for (int i = 0; i < deo.Count; i++) { int s = 2 + i; deo[i].a.transform.SetPositionAndRotation(W(new Vector3(JiuRule.Jjok(s) * stand, foot[1].y, Z(s))), Quaternion.Euler(0, stage.eulerAngles.y + (JiuRule.Jjok(s) < 0 ? 90 : -90), 0)); } }
}
