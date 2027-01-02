#if EOL
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// 얼음땡 판에서 하는 술래잡기랑 경찰과 도둑. 뛰기, 길 찾기, 덮치기, 카메라는 EolPan 것 그대로고 규칙만 다름
// 술래잡기: 얼음 없음. 잡히면 술래가 넘어가고 방금 술래는 잠깐 못 잡음. 90초. 끝날 때 술래가 꼴찌, 나머지는 술래였던 시간이 짧은 차례
// 경찰과 도둑: 경찰 둘, 도둑 넷. 잡히면 분필 네모에 갇히고 안 잡힌 도둑이 와서 손대면 다 나옴. 100초. 다 가두면 경찰, 하나라도 남으면 도둑이 이김
// 켜는 데는 Iyagi/IyJapgi.cs. nori, goteo, jangmyeon을 적고 이야기처럼 켜면 끝났을 때 deungsu, igim이 적힘
public partial class EolPan
{
    public static string nori = "", goteo = "상가", jangmyeon = "Nol"; public static bool geori, igim; public static int deungsu;      // nori는 "", "술래잡기", "경도". geori는 얼음땡을 점수랑 2분 그대로 이야기 틀에서
    public static void NoriKkeum() { nori = ""; goteo = "상가"; jangmyeon = "Nol"; geori = false; if (Iyagi.one && Iyagi.one.ui != null) Iyagi.one.ui.high = 0; }
    static bool Jab => nori != "" && !Kk; static bool Gd => nori == "경도"; static bool Dora => Jab || geori || Kk;
    // 만지면서 맞출 숫자
    const float SulT = 90, GyT = 100, Kan = 1.05f, Tal = 2.2f;      // 술래잡기 초, 경찰과 도둑 초, 감옥 반쪽, 풀려나서 안 잡히는 초
    static float JLen => Gd ? GyT : SulT; float Joim => Jab ? (Gd ? -.20f : .40f) + Mathf.InverseLerp(JLen - 30, JLen, heat) * .45f : 0;      // 끝 30초는 술래가 더 빨라짐

    // 한 사람 것. 경찰이 둘이라 덮치는 것도 따로 적어 두고 차례가 올 때 꺼내 씀
    class Jb
    {
        public bool cop, gat, ganeun, guhe, jik, piK, son; public float sul, jeom, sum = 1, gatT, ganT, gut, kkeok, piT, hop, pk, jk, sonT; public Kid pi; public Vector2 kkD, jkP; public bool Ppaem => cop || gat || ganeun;
        public Kid prey, tail, dull; public float act = -1, stun, pick, burst = -9, tailT, dullT, hopC, wiT; public int wiN; public bool lunged; public Vector2 way;
        public void Biugi() { cop = gat = ganeun = guhe = jik = piK = son = lunged = false; sul = jeom = gatT = ganT = gut = kkeok = piT = hop = pk = jk = sonT = stun = pick = tailT = dullT = hopC = wiT = 0; sum = 1; act = -1; burst = -9; pi = prey = tail = dull = null; }
    }
    Kid kk;      // 지금 꺼내 쓰는 경찰
    void Kkida(Kid c) { if (kk == c) return; Ppaeda(); kk = it = c; var j = c.j; act = j.act; stun = j.stun; pick = j.pick; burst = j.burst; tailT = j.tailT; dullT = j.dullT; hop = j.hopC; wiT = j.wiT; wiN = j.wiN; lunged = j.lunged; way = j.way; prey = j.prey; tail = j.tail; dull = j.dull; }
    void Ppaeda() { if (kk == null) return; var j = kk.j; j.act = act; j.stun = stun; j.pick = pick; j.burst = burst; j.tailT = tailT; j.dullT = dullT; j.hopC = hop; j.wiT = wiT; j.wiN = wiN; j.lunged = lunged; j.way = way; j.prey = prey; j.tail = tail; j.dull = dull; kk = null; }
    (float act, Kid prey, float stun, Vector2 way) Sang(Kid c) => Gd && kk != c ? (c.j.act, c.j.prey, c.j.stun, c.j.way) : (act, prey, stun, way);
    IEnumerable<Kid> Jap_ => Gd ? All.Where(k => k.j.cop) : it != null ? new[] { it } : new Kid[0]; static bool Na(Kid k) => !k.j.Ppaem; bool Uri(Kid k) => k.j.cop == me.j.cop;
    static float Chai(Kid a, Kid b) => Mathf.Abs(a.t.transform.position.y - b.t.transform.position.y);

    // ── 판 짜기 ──
    public static void SiMap() { if (siM != "") { goteo = siM; jangmyeon = "Nol"; } } void JSet() { int i = System.Array.FindIndex(EolMap.All, m => m.name == goteo); place = i < 0 ? 0 : i; if (!Jab && !Kk) return; lv = fair ? .5f : Boot.Test ? .35f : PlayerPrefs.GetFloat(nori + "세기", .30f); fixed_ = true; }
    IEnumerator JSijak()
    {
        if (siK > 0) { Real.Cap(siK); Application.targetFrameRate = -1; } tries++; score = 0; heat = t = 0; kk = null; igim = false; deungsu = 0; neD = null; Iyagi.one.ui.high = 150; foreach (var k in All) k.j.Biugi(); fc.enabled = true; if (Gd) { gam = Gam(M); Gamok(); } Rps(); counted = -1; yield return null; fc.Jump(); yield return null; yield return Iyagi.one.ui.Dark(false, .4f);
    }

    // 감옥 자리. 빈 데고, 네 쪽에서 다 들어올 수 있고, 모이는 데서 가까운 데. 맵을 보고 고름
    Vector2 gam; public static Vector2 Gam(EolMap m)
    {
        bool Bin(Vector2 p, float r)
        {
            if (!m.An(p, .3f + r)) return false; bool In(float x, float z, float w, float d) => Mathf.Abs(p.x - x) < w / 2 + r && Mathf.Abs(p.y - z) < d / 2 + r;
            foreach (var o in m.obs) if (o.h > 0 && (o.k == EolMap.K.Round ? (p - new Vector2(o.x, o.z)).magnitude < o.w / 2 + r : In(o.x, o.z, o.w, o.d))) return false; foreach (var q in m.pits) if (p.x > q.x0 - r && p.x < q.x1 + r && p.y > q.z0 - r && p.y < q.z1 + r) return false; foreach (var q in m.plats) if (In(q.x, q.z, q.w, q.d)) return false; foreach (var q in m.ramps) if (In(q.x, q.z, q.w, q.d)) return false; return m.Under(new Vector3(p.x, 0, p.y)) < 0;
        }
        var best = m.meet; float top = -1e9f; for (float x = -Mathf.Floor(m.hx); x <= m.hx; x += .5f) for (float z = -Mathf.Floor(m.hz); z <= m.hz; z += .5f)
        {
            var p = m.mid + new Vector2(x, z); float far = (p - m.meet).magnitude; if (far > 11 || !Bin(p, Kan + .2f)) continue; float s = -Mathf.Abs(far - 3) * .8f - (p - m.mil).magnitude * .12f; for (int i = 0; i < 4; i++) { var d = new Vector2(i == 0 ? 1 : i == 1 ? -1 : 0, i == 2 ? 1 : i == 3 ? -1 : 0); for (int k = 0; k < 4; k++) if (!Bin(p + d * (Kan + .5f + k * .7f), .30f)) { s -= 5 - k; break; } } if (s > top) { top = s; best = p; }
        }
        return best;
    }
    // 바닥에 분필로 그은 네모. 두 번 그어서 조금 어긋남
    void Gamok()
    {
        var up = new GameObject("감옥"); up.transform.SetParent(M.root.transform); var rnd = new System.Random(7); float R(float a) => ((float)rnd.NextDouble() - .5f) * 2 * a; var c = new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) };
        for (int n = 0; n < 2; n++) for (int i = 0; i < 4; i++) { var g = new GameObject("고리"); g.transform.SetParent(up.transform); g.transform.rotation = Quaternion.Euler(90, 0, 0); var r = g.AddComponent<LineRenderer>(); r.sharedMaterial = new Material(line); r.sharedMaterial.SetColor("_BaseColor", new Color(.96f, .95f, .90f, n == 0 ? .90f : .45f)); r.alignment = LineAlignment.TransformZ; r.widthMultiplier = n == 0 ? .075f : .045f; r.numCapVertices = 2; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var a = c[i] * (Kan + .1f) + new Vector2(R(.05f), R(.05f)) * (n + .4f); var b = c[(i + 1) % 4] * (Kan + .1f) + new Vector2(R(.05f), R(.05f)) * (n + .4f); var go = (b - a).normalized * .07f; a -= go; b += go; const int N = 14; r.positionCount = N + 1; r.widthCurve = new AnimationCurve(Enumerable.Range(0, N + 1).Select(q => new Keyframe(q / (float)N, .8f + R(.25f))).ToArray()); for (int q = 0; q <= N; q++) { var p = gam + Vector2.Lerp(a, b, q / (float)N) + new Vector2(R(.012f), R(.012f)); r.SetPosition(q, new Vector3(p.x, M.Lift(p) + .018f, p.y)); } }
        var w = new GameObject("고리").AddComponent<TextMeshPro>(); w.transform.SetParent(up.transform); w.font = IyArt.One.font; w.text = "감옥"; w.fontSize = 6.5f; w.alignment = TextAlignmentOptions.Center; w.color = new Color(.96f, .95f, .90f, .80f); w.rectTransform.sizeDelta = new Vector2(3, 1); w.transform.SetPositionAndRotation(new Vector3(gam.x, .02f, gam.y - Kan - .48f), Quaternion.Euler(90, 2, 0));
    }

    // ── 편 가르기 ── 엎어라 뒤집어라. 둘만 나온 쪽이 경찰. 판마다 바뀜
    static int jeonCop = -1; void JPyeo(int h)
    {
        myHand = h; bool cop = jeonCop < 0 ? Random.value < .4f : jeonCop == 0; jeonCop = cop ? 1 : 0; if (copE >= 0) cop = copE == 1; var l = kids.OrderBy(_ => Random.value).ToArray(); for (int i = 0; i < l.Length; i++) l[i].j.cop = i < (cop ? 1 : 2); me.j.cop = cop; shown = 1.7f; foreach (var k in All) { k.j.son = (k.j.cop == cop) == (h == 1); k.tapT = 0; k.t.tapAt = new Vector3(gam.x, .80f, gam.y); } Sfx.Play(ear, "hwak", .3f); ear.pitch = 1;
    }
    static int copE = -1; static float siK; static string siM = ""; static bool siG;      // 시험. siG는 시작하자마자 내가 잡힘. siM은 맵 이름 억지로. copE 0 도둑만, 1 경찰만. siK는 한 장에 몇 초(창 없이 빨리 돌릴 때 .04)
    void JCount()
    {
        st = St.Count; left = M.count; counted = -1; it = me.j.cop ? me : kids.First(k => k.j.cop); var spots = new List<Vector2>(); foreach (var k in All)
        {
            k.t.hold = k.j.cop; k.turnT = 0; k.j.pk = k.j.gut = Random.Range(0, .5f); if (k.j.cop) { Wanjang(k); Mood(k, 1); continue; } if (k == me) continue; var top = k.P; float far_ = -1; for (int i = 0; i < 24; i++) { var p = M.Hide(); var (x, y) = Of(p); if (map[x, y] > 0) continue; float s = Mathf.Min((p - gam).magnitude, M.hz * .8f); foreach (var q in spots) s = Mathf.Min(s, (q - p).magnitude * 1.3f); if (s > far_) { far_ = s; top = p; } } spots.Add(top); k.home = top;
        }
        Big(me.j.cop ? "내가 경찰!" : "내가 도둑!", me.j.cop ? Paran : Gold); fc.dist = farther; fc.pitch = 29; JAnnae(); JKa(me.j.cop ? "EolGyeong 경찰" : "EolGyeong");
    }
    static readonly Color Paran = new Color(.62f, .84f, 1); void JKa(string n) { var a = IyArt.One; Sibeom.Jjokji(a.font, a.bubble, n); }
    void JAnnae() { var ui = Iyagi.one.ui; if (me.j.gat) ui.Keys("왼쪽 단추", "친구 부르기"); else if (Gd ? me.j.cop : it == me) ui.Keys("Shift", "빨리 뛰기", "왼쪽 단추", "덮치기"); else ui.Keys("Shift", "빨리 뛰기", "Space", "넘기"); annT = 7; } float annT;
    // 경찰은 왼팔에 파란 완장
    void Wanjang(Kid k)
    {
        foreach (var n in new[] { "ArmUL", "ArmUR" }) { var a = k.t.GetComponentsInChildren<Transform>().FirstOrDefault(q => q.name == n); var b = a ? a.GetComponentsInChildren<Transform>().FirstOrDefault(q => q.name == n.Replace("U", "L")) : null; if (!b) return; var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder); var c = g.GetComponent<Collider>(); c.enabled = false; Destroy(c); g.name = "고리"; var m = new Material(box); m.SetColor("_BaseColor", new Color(.10f, .26f, .68f)); m.SetFloat("_Smoothness", .1f); g.GetComponent<Renderer>().sharedMaterial = m; g.transform.position = Vector3.Lerp(a.position, b.position, .52f); g.transform.up = (b.position - a.position).normalized; g.transform.localScale = new Vector3(.125f, .030f, .125f); g.transform.SetParent(a, true); }
    }

    // ── 한 박자 ──
    float simT, bureunT, chT;
    void JTick(float dt)
    {
        if (annT > 0 && (annT -= dt) <= 0) Iyagi.one.ui.Keys();
        if (st == St.Rps) { if (shown > 0) { shown -= dt; if (shown <= 0) JCount(); } else { left -= dt; int h = auto ? clock > .8f ? Random.Range(0, 2) : -1 : Key_(); if (h is 0 or 1) JPyeo(h); else if (left <= 0) JPyeo(Random.Range(0, 2)); } }
        else if (st == St.Count) { left -= dt; int n = Mathf.Clamp((int)((M.count - left) / (M.count / 10.3f)), 0, 9); if (n != counted) { counted = n; Say(it, Num[n], .5f); } if (left <= 0) { st = St.Play; t = 0; foreach (var k in All) if (k.j.cop) { k.t.hold = false; Mood(k, 5); } Hae(it, "간다", 1); if (siG && !me.j.cop) { Jaba(me, it); Jaba(kids.First(Na), it); } } }
        else if (st == St.Play)
        {
            t += dt; heat += dt; bool press = Press(); banT -= dt; if (banT <= 0) ban = null; bureunT -= dt;
            if (Gd) { if (me.j.cop) { Kkida(me); Breathe(dt); MyHand(press, dt); Ppaeda(); } else { it = Jap_.OrderBy(k => (k.P - me.P).magnitude).First(); Breathe(dt); if (me.j.gat && press && me.say <= 0) { Hae(me, "불러", 1); bureunT = 5; me.j.sonT = 1.6f; foreach (var k in kids) k.j.gut = Mathf.Min(k.j.gut, Random.Range(.1f, .5f)); } } GamTick(dt); }
            else { Breathe(dt); if (it == me) MyHand(press, dt); it.j.sul += dt; }
            // 가까우면 가슴이 뛰고, 끝 10초는 똑딱거림
            float g = Gd && (me.j.cop || me.j.gat) || it == me ? 9 : (it.P - me.P).magnitude; simT -= dt; if (g < 4.5f && simT <= 0) { simT = Mathf.Lerp(.40f, .85f, g / 4.5f); Sfx.Play(ear, "simjang", Mathf.Lerp(.55f, .2f, g / 4.5f)); } int cho = Mathf.CeilToInt(JLen - heat); if (cho != (int)chT) { chT = cho; if (cho is > 0 and <= 10) { Sfx.Play(ear, "click", .35f, cho % 2 == 0 ? 1.1f : .9f); ear.pitch = 1; } }
            if (Gd && !All.Any(Na)) JKkeut(true); else if (heat >= JLen) JKkeut(false);
        }
        else if (st == St.Over) JDa(5);
        foreach (var k in All) { k.t.mud = M.Mud(k.P); M.Live(k.t.transform.position, k.t.vel, dt); } M.Move(dt); Apart(); Rings(); JGori(); Eoleum.Fly(dt, M.plats.Length > 0 ? M.Lift : null); fc.near = M.Under(me.t.transform.position) >= 0 ? 1 : 0; fc.snug = 3.3f; M.Veil(cam.transform.position, me.t.transform.position, dt); if (Boot.Test && st == St.Play) JSeom(dt);
    }
    // 둘째 경찰 밑에도 고리. 경찰 고리는 파랑
    LineRenderer gori2; void JGori()
    {
        if (!Gd || ring == null || ring[1] == null) return; var l = Jap_.ToArray(); if (l.Length < 2 || st == St.Rps) { ring[1].enabled = false; return; } if (!gori2) { var g = Instantiate(ring[1].gameObject); g.name = "고리"; gori2 = g.GetComponent<LineRenderer>(); gori2.sharedMaterial = new Material(line); }
        for (int n = 0; n < 2; n++) { var r = n == 0 ? ring[1] : gori2; var c = l[n].t.transform.position; r.enabled = true; r.sharedMaterial.SetColor("_BaseColor", new Color(.16f, .42f, .95f)); r.positionCount = 41; for (int i = 0; i <= 40; i++) { float a = i / 40f * 6.2832f; var p = new Vector2(c.x + Mathf.Cos(a) * .46f, c.z + Mathf.Sin(a) * .46f); float y = M.Lift(p); r.SetPosition(i, new Vector3(p.x, (y < c.y + .4f && y > c.y - .5f ? y : c.y) + .03f, p.y)); } }
    }

    // ── 감옥 ──
    void Jaba(Kid k, Kid by)
    {
        Il($"잡힘 {Name[k.id]} ← {Name[by.id]}"); act = -1; stun = by == me ? .75f : .9f; prey = null; pick = 0; by.t.wind = by.t.lunge = 0; by.j.jeom++; by.j.pk = 0; swaps++; var j = k.j; j.ganeun = true; j.ganT = j.gatT = j.kkeok = 0; j.guhe = false; k.t.push = Vector3.zero; k.t.tired = false; k.t.wind = k.t.lunge = 0; Mood(k, 4); Mood(by, 2); Sfx.Play(ear, "ttak", .7f, .8f); ear.pitch = 1; StartCoroutine(Hit(.08f)); if (!All.Any(Na)) return;
        StartCoroutine(Nachung(.7f, () => { if (k.j.ganeun || k.j.gat) Hae(k, "잡힘", 1.3f); })); if (k == me) { me.t.cam = null; me.t.bot = () => Gaja(me); Iyagi.one.ui.Keys(); }
    }
    IEnumerator Nachung(float s, System.Action f) { yield return new WaitForSeconds(s); if (st == St.Play) f(); }
    void Nae() { if (auto) { me.t.bot = Bot; me.t.cam = null; } else { me.t.bot = null; me.t.cam = cam.transform; } }      // 내 손으로 돌려줌
    // 잡힌 애가 제 발로 감옥까지 감
    (Vector2, bool, bool, bool) Gaja(Kid k)
    {
        var j = k.j; if (!j.ganeun) return (Vector2.zero, false, false, false); j.ganT += Time.deltaTime; var d = gam - k.P; if (j.ganT > 9) k.t.Put(new Vector3(gam.x, .02f, gam.y), 0); else if (Mathf.Abs(d.x) > Kan - .35f || Mathf.Abs(d.y) > Kan - .35f) return Run_(Path(k.P, gam, false) - k.P, 4.5f);
        j.ganeun = false; j.gat = true; j.gatT = 0; j.jkP = k.P; j.jk = .6f; if (k == me) { Nae(); JAnnae(); } return (Vector2.zero, false, false, false);
    }
    // 갇힌 애. 안에서 서성이다가 우리 편이 보이면 그쪽 금까지 가서 손을 흔듦
    (Vector2, bool, bool, bool) Gatchim(Kid k)
    {
        float dt = Time.deltaTime; var j = k.j; j.jk -= dt; var f = All.Where(Na).OrderBy(q => (q.P - gam).magnitude).FirstOrDefault(); bool bom = f != null && (f.P - gam).magnitude < 9; if (j.jk <= 0) { j.jk = Random.Range(.8f, 2.2f); var d = bom ? (f.P - gam).normalized + new Vector2(Random.Range(-.5f, .5f), Random.Range(-.5f, .5f)) : new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)); j.jkP = gam + Vector2.ClampMagnitude(d, 1) * (Kan - .30f); if (bom && Random.value < .75f) j.sonT = Random.Range(1.2f, 2.2f); if (Random.value < .16f && k.say < -3 && Jap_.All(c => (c.P - gam).magnitude > 2.6f)) Hae(k, "갇힘", 1.3f); }
        var to = j.jkP - k.P; return to.magnitude < .14f ? (Vector2.zero, false, false, false) : Run_(to, 1.25f);
    }
    void GamTick(float dt)
    {
        foreach (var k in All) { var j = k.j; if (!j.gat) continue; j.gatT += dt; j.sonT -= dt; if (j.sonT > 0) { k.t.tap = Mathf.MoveTowards(k.t.tap, 1, dt * 7); var r = k.t.transform; k.t.tapAt = k.Head + Vector3.up * .38f + r.right * (.56f + .22f * Mathf.Sin(clock * 11 + k.id)) - r.forward * .04f; } else if (k.tapT < 0) k.t.tap = Mathf.MoveTowards(k.t.tap, 0, dt * 6); var p = k.P - gam; var q = new Vector2(Mathf.Clamp(p.x, -Kan + .08f, Kan - .08f), Mathf.Clamp(p.y, -Kan + .08f, Kan - .08f)); if ((q - p).sqrMagnitude > 1e-6f) k.t.GetComponent<CharacterController>().Move(new Vector3(q.x - p.x, 0, q.y - p.y)); }
        foreach (var f in All) { if (!Na(f)) continue; var q = All.Where(k => k.j.gat && k.j.gatT > .4f && (k.P - f.P).magnitude < Tag).OrderBy(k => (k.P - f.P).magnitude).FirstOrDefault(); if (q != null) { Talchul(f, q); return; } }
    }
    int talN; void Talchul(Kid f, Kid q)
    {
        var l = All.Where(k => k.j.gat).ToArray(); talN++; Il($"탈출 {Name[f.id]} {l.Length}명"); foreach (var k in l) { var j = k.j; j.gat = false; j.sum = 1; j.gut = Random.Range(2f, 4f); k.safe = Tal; k.t.tap = 0; k.turnT = 0; Mood(k, 2); } f.safe = Mathf.Max(f.safe, 1.2f); f.j.jeom += l.Length; f.j.guhe = false; foreach (var k in kids) k.j.guhe = false; f.tapT = 0; f.t.tapAt = q.t.transform.position + Vector3.up * .95f; bool uri = !me.j.cop; Big("탈출!", uri ? Gold : Paran); Sfx.Play(ear, Eoreum.Ttaeng, .5f, 1.12f); ear.pitch = 1; StartCoroutine(Hit(.07f));
        if (f == me || l.Contains(me)) { breath = Mathf.Min(1, breath + .5f); JAnnae(); } var c = Jap_.Where(k => k != me).OrderBy(k => (k.P - gam).magnitude).FirstOrDefault(); if (c != null) { c.j.stun = Mathf.Max(c.j.stun, .55f); StartCoroutine(Nachung(.6f, () => Hae(c, "탈출당함", 1.2f))); }
    }

    // ── 경찰 머리 ── 갇힌 애가 있으면 하나는 감옥 둘레를 돌면서 지키고 하나는 쫓음. 내가 멀리 가 있으면 짝이 지킴
    (Vector2, bool, bool, bool) JMind(Kid k)
    {
        if (st != St.Play && st != St.Count) return (Vector2.zero, false, false, false); if (k.j.ganeun) return Gaja(k); if (k.j.gat) return Gatchim(k); if (k.j.cop) { if (st == St.Count) return (Vector2.zero, false, false, false); Kkida(k); float l0 = lv; if (me.j.cop) lv = .12f; var r = Gyeongchal(k); lv = l0; Ppaeda(); return r; } return !Gd && k == it ? st == St.Count ? (Vector2.zero, false, false, false) : Chase() : Domang(k);
    }
    (Vector2, bool, bool, bool) Gyeongchal(Kid k)
    {
        float dt = Time.deltaTime; var j = k.j; if (prey != null && !Na(prey)) { prey = null; if (act >= 0) { act = -1; stun = .3f; } } if (stun > 0) return Chase(); if (act >= 0 && prey != null) return Chase(); act = -1; if (prey == null) dullT -= dt; j.pk -= dt;
        if (j.pk <= 0 || prey == null)
        {
            j.pk = .35f; var jj = Jap_.First(q => q != k); float mine = (k.P - gam).magnitude, his = (jj.P - gam).magnitude; bool any = All.Any(q => q.j.gat || q.j.ganeun); j.jik = any && (jj == me ? his > 3.5f || mine < his : !jj.j.jik && mine < his + 1 || j.jik); if (j.jik && jj != me) jj.j.jik = false; var was = prey;
            // 지키는 애는 감옥 가까이 온 애만 쫓고, 너무 끌려갔다 싶으면 돌아옴
            prey = All.Where(q => Na(q) && q.safe < .3f && (q != dull || dullT <= 0) && (!j.jik || (q.P - gam).magnitude < 4.6f && mine < 6.5f || (q.P - k.P).magnitude < 2.6f)).OrderBy(q => (q.P - k.P).magnitude - (q == was ? 1.2f : 0) + (Sang(jj).prey == q || jj == me && (q.P - me.P).magnitude < 3 ? 3 : 0) + Chai(q, k)).FirstOrDefault(); if (prey != null && prey != was && k.say < -9 && Random.value < .35f) Hae(k, "쫓기", 1);
        }
        if (prey != null) { pick = 1; return Chase(); }
        j.jk -= dt; if (j.jk <= 0 || (j.jkP - k.P).magnitude < .35f) { j.jk = Random.Range(1f, 2f); if (j.jik) { var f = All.Where(Na).OrderBy(q => (q.P - gam).magnitude).FirstOrDefault(); var d = f != null ? f.P - gam : k.P - gam; if (d.magnitude < .1f) d = Vector2.up; for (int i = 0; i < 6; i++) { j.jkP = gam + (Vector2)(Quaternion.Euler(0, 0, Random.Range(-80f, 80f)) * d.normalized) * Random.Range(2.0f, 3.0f); if (map[Of(j.jkP).Item1, Of(j.jkP).Item2] == 0) break; } } else for (int i = 0; i < 8; i++) { j.jkP = M.Hide(); if (map[Of(j.jkP).Item1, Of(j.jkP).Item2] == 0) break; } }
        return (j.jkP - k.P).magnitude < .35f ? (Vector2.zero, false, false, false) : Run_(Path(k.P, j.jkP, false) - k.P, j.jik ? 2.2f : 2.9f);
    }

    // ── 도망치는 머리 ── 얼음이 없으니 덮칠 때 꺾고, 숨을 아껴서 질주하고, 창턱을 넘음. 도둑이면 경찰이 딴 데 있을 때 구하러 감
    float Pihal(Kid k, Kid c) => k == me ? skill : Mathf.Clamp01((Gd ? c == me ? Mathf.Lerp(.55f, .95f, lv) : Uri(k) ? .58f : .50f : c == me ? Mathf.Lerp(.12f, .60f, lv) : .34f) + (k.se.nun - .5f) * .35f - .12f * heat / JLen);
    (Vector2, bool, bool, bool) Ga(Kid k, Vector2 v, float speed, bool jump = false) => k == me ? (v.normalized * (speed < 3.1f ? speed / 3.2f : 1), speed > 3.7f, false, jump) : Run_(v, speed, jump);
    (Vector2, bool, bool, bool) Domang(Kid k)
    {
        var none = (Vector2.zero, false, false, false); float dt = Time.deltaTime; var j = k.j; if (st == St.Count) return (k.home - k.P).magnitude < .35f ? none : Ga(k, Path(k.P, k.home, false) - k.P, 3.2f * k.pace + .3f);
        Kid c = null, c2 = null; float g = 99, g2 = 99; foreach (var q in Jap_) { float d = (q.P - k.P).magnitude + (Sang(q).stun > .5f ? 1.1f : 0) + (Chai(q, k) > 1.2f ? 1 : 0); if (d < g) { c2 = c; g2 = g; c = q; g = d; } else if (d < g2) { c2 = q; g2 = d; } } if (c == null) return none; float fast = Mathf.Lerp(1, 1.14f, heat / Ramp), S = k == me ? breath : j.sum; j.hop -= dt; if (k != me) j.sum = Mathf.Clamp01(j.sum + (k.t.vel.magnitude > 3.6f ? -dt / (Breath * (Gd && me.j.cop ? 1.7f : 1)) : dt / Rest * (k.t.vel.magnitude < 2 ? 1.2f : .7f)));
        // 덮치는 순간에 옆으로 꺾기
        if (j.kkeok > 0) { j.kkeok -= dt; return Ga(k, j.kkD, 4.8f); }
        foreach (var q in Jap_)
        {
            var (a, p, _, w) = Sang(q); bool nal = a >= 0 && k.safe <= 0 && (q == me ? (q.P - k.P).magnitude < 2.5f && Vector2.Dot(w.normalized, (k.P - q.P).normalized) > .6f : p == k); if (!nal) { if (j.pi == q) j.pi = null; continue; }
            if (j.pi != q) { j.pi = q; j.piK = Random.value < Pihal(k, q); j.piT = q == me ? Random.Range(.02f, .12f) : WindT * Mathf.Lerp(1.10f, .92f, q.se.geup) * Random.Range(.84f, 1.02f) + .01f; }
            if (j.piK && a >= j.piT) { j.piK = false; if (S < .12f) continue; var s = Vector2.Perpendicular((k.P - q.P).normalized); if (Vector2.Dot(s, F2(k.t.vel)) > 0) s = -s; if (!Clear(k.P, k.P + s * 1.2f)) s = -s; if (!Clear(k.P, k.P + s * .8f)) continue; j.kkeok = .34f; j.kkD = k.go = s; k.turnT = .1f; if (k != me) j.sum = Mathf.Max(0, j.sum - .18f); return Ga(k, s, 4.8f); }
        }
        // 구하러 가기. 지키는 애가 멀거나 딴 애를 쫓거나 내가 더 가까울 때만
        float ga = (gam - k.P).magnitude; if (Gd)
        {
            if (j.guhe && (!All.Any(q => q.j.gat) || g < 1.8f && ga > 2.2f)) { j.guhe = false; j.gut = Random.Range(1f, 2f); } j.gut -= dt;
            if (!j.guhe && j.gut <= 0) { j.gut = Random.Range(.4f, .9f); if (All.Any(q => q.j.gat)) { var w = Jap_.OrderBy(q => (q.P - gam).magnitude).First(); float jik = (w.P - gam).magnitude; var s = Sang(w); bool bul = bureunT > 0 && me.j.gat, teum = s.stun > .5f || jik > 3.8f || s.prey != null && s.prey != k && jik > 2.2f || ga < jik + .6f || ga < jik + 3 && Vector2.Dot((k.P - gam).normalized, (w.P - gam).normalized) < -.3f; if (teum && g > 2.5f && All.Count(q => q.j.guhe) < 2 && Random.value < (bul ? 1 : Mathf.Lerp(.30f, .80f, k == me ? skill : k.se.som))) { j.guhe = true; if (k != me && me.j.gat) Hae(k, "구하러", 1); } } }
            if (j.guhe) { var q = All.Where(q => q.j.gat).OrderBy(q => (q.P - k.P).magnitude).First(); return Ga(k, Path(k.P, q.P, false) - k.P, S > .2f && (ga < 5 || g < 4) ? 4.5f : 3.3f * Mathf.Max(.9f, k.pace)); }
        }
        // 약 올리기
        if (k != me) { if (k.yakT > 0) { k.yakT -= dt; if (g < 2.8f) k.yakT = 0; if (k.yakT > 0) return (-(k.P - c.P).normalized * (k.yakT > .85f ? .12f : 0), false, false, k.t.ground && k.yakT < .8f && k.yakT > .25f); k.yak = Random.Range(8f, 14f); } else if (k.yak > 0) k.yak -= dt; else if (Sang(c).prey != k && g > 3.3f && g < 7 && k.se.geop < .35f && S > .6f) { k.yakT = 1.05f; Hae(k, "약올림", 1.1f); if (c != me && Sang(c).act < 0 && Random.value < .6f) { if (Gd) { c.j.prey = k; c.j.pk = 1.2f; } else { prey = k; pick = 1.6f; } } } }
        float bom = Mathf.Lerp(3.7f, 5.2f, k == me ? .6f : k.se.geop) + (Gd && c == me ? 1.4f : 0); if (g < bom || Sang(c).prey == k && g < 6)
        {
            if (k.turnT <= 0)
            {
                k.turnT = .14f; float top = -99; var go = k.go; for (int i = 0; i < 16; i++)
                {
                    float a = i * 22.5f * Mathf.Deg2Rad; var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); float s = 0; if (!Clear(k.P, k.P + v * .7f)) { if (!Clear(k.P, k.P + v * 1.1f, true)) continue; s -= .25f; } else if (!Clear(k.P, k.P + v * 1.7f)) s -= 1.2f; else if (!Clear(k.P, k.P + v * 3)) s -= .45f;
                    var e = k.P + v * 1.6f; s += (e - c.P).magnitude * 1.3f - 1.1f * Mathf.Max(Mathf.Abs(e.x - M.mid.x) / M.hx, Mathf.Abs(e.y - M.mid.y) / M.hz) + Vector2.Dot(v, k.go) * .5f; if (c2 != null && g2 < 6) s += (e - c2.P).magnitude * .9f; foreach (var o in kids) if (o != k && Na(o)) s -= Mathf.Clamp01((2.6f - (o.P - e).magnitude) / 1.6f) * 1.3f; if (s > top) { top = s; go = v; }
                }
                k.go = go; k.home = k.P;
            } else k.turnT -= dt;
            if (j.hop <= 0 && k.t.ground && !Clear(k.P, k.P + k.go * .62f) && Clear(k.P, k.P + k.go * 1.1f, true)) j.hop = .5f; Mood(k, g < 3 ? 3 : 0); bool dal = g < (Gd && c == me ? 3.4f : 2.8f) && (k.t.vel.magnitude > 3.6f ? S > .04f : S > .35f); return Ga(k, k.go, dal ? Gd ? c == me ? 4.65f : 4.5f : 4.25f : (Gd && c == me ? 3.55f : 3.25f) * k.pace * fast, j.hop > .15f);
        }
        Mood(k, 0); k.turnT -= dt; if (S < .55f && g > bom + .8f) { k.t.pant = Mathf.MoveTowards(k.t.pant, .8f, dt * 6); return none; }      // 숨 고르기
        if (k.turnT <= 0)
        {
            k.turnT = Random.Range(1.2f, 3f); k.home = Random.value < .3f ? k.P : M.Hide(); if (map[Of(k.home).Item1, Of(k.home).Item2] > 0) k.home = k.P;
            // 갇힌 애가 있으면 감옥이 보이는 데서 틈을 봄
            if (Gd && All.Any(q => q.j.gat) && Random.value < .8f) { float top = -99; for (int i = 0; i < 12; i++) { var p = gam + (Vector2)(Quaternion.Euler(0, 0, i * 30 + Random.Range(-12f, 12f)) * Vector2.up) * Random.Range(4.8f, 7.0f); if (!M.An(p, .5f) || map[Of(p).Item1, Of(p).Item2] > 0) continue; float s = Mathf.Min((p - c.P).magnitude, 7) + (c2 != null ? Mathf.Min((p - c2.P).magnitude, 7) * .5f : 0) - (p - k.P).magnitude * .35f; if (s > top) { top = s; k.home = p; } } }
        }
        return (k.home - k.P).magnitude < .4f ? none : Ga(k, Path(k.P, k.home, false) - k.P, 2.2f);
    }

    // ── 끝 ──
    static readonly int[] Ne = { 0, 1, 3, 5 }; public static int[] neD;      // 파티에서 볼 것. 나, 덕배, 지혜, 동수 넷끼리만 따진 차례(0이 먼저)
    List<Kid> sunwi; bool dodukI; void JKkeut(bool da)
    {
        Ppaeda(); st = St.Over; hold = 0; act = -1; prey = null; foreach (var k in All) { k.t.hold = true; k.t.push = Vector3.zero; k.t.wind = k.t.lunge = 0; k.t.tired = false; } if (me.j.ganeun) { me.j.ganeun = false; Nae(); } Iyagi.one.ui.Keys(); Time.timeScale = 1;
        if (Gd) { dodukI = !da; bool W(Kid k) => k.j.cop != dodukI; igim = W(me); sunwi = All.OrderByDescending(W).ThenByDescending(k => k.j.jeom + (Na(k) ? .5f : 0)).ThenBy(k => k != me).ToList(); foreach (var k in All) Mood(k, W(k) ? 2 : 4); } else { igim = it != me; sunwi = All.OrderBy(k => k == it).ThenBy(k => k.j.sul).ThenBy(k => k != me).ToList(); foreach (var k in All) Mood(k, k == it ? 4 : 2); }
        deungsu = sunwi.IndexOf(me) + 1; neD = new int[4]; { int q = 0; foreach (var k in sunwi) { int i = System.Array.IndexOf(Ne, k.id); if (i >= 0) neD[i] = q++; } } if (!da) { Big(Name[Random.Range(1, 6)] + Pick("야, 밥 먹어!", "야! 들어와 밥 먹게!"), Gold); Sfx.Play(ear, "ting", .5f); } var last_ = Gd ? kids.Where(k => k.j.cop != dodukI).OrderByDescending(k => k.j.jeom).First() : it; StartCoroutine(Kkeutmal(last_, Gd)); Sfx.Play(ear, igim ? "win" : "lose", .5f);
        float by = Gd ? igim ? .07f : -.08f : deungsu <= 2 ? .06f : deungsu >= 5 ? -.07f : 0; if (!fair) { lv = Mathf.Clamp01(lv + by); if (!Boot.Test) PlayerPrefs.SetFloat(nori + "세기", lv); } Debug.Log($"[얼음땡] {nori} {t:0}초 나 {(Gd ? me.j.cop ? "경찰" : "도둑" : "")} {(igim ? "이김" : "짐")} {deungsu}등, 바뀜/잡음 {swaps} 탈출 {talN} 나 잡힘 {caught} 피함 {dodged} 세기 {lv:0.00}{(Gd ? dodukI ? " 도둑 승" : " 경찰 승" : "")} 술래 초 {string.Join(" ", sunwi.Select(k => Name[k.id] + (int)k.j.sul))}"); swaps = talN = caught = dodged = 0;
    }
    IEnumerator Kkeutmal(Kid k, bool i) { yield return new RealWait(1.3f); if (k != me) Hae(k, i ? "이김" : "짐", 1.8f); }
    void GeoriKkeut() { sunwi = All.OrderBy(k => k.j.sul).ThenBy(k => k != me).ToList(); deungsu = sunwi.IndexOf(me) + 1; igim = newBest; }
    void JDa(float sec) { if (st != St.Over || done) return; hold += Real.Dt; if (hold > (auto ? 3.2f : sec) || !auto && hold > 1.6f && (Pad.Click || Pad.Use)) done = true; }

    // 시험. 까닭 없이 서 있으면 적음
    readonly float[] jseom = new float[8]; void JSeom(float dt) { foreach (var k in All) { var s = Sang(k); bool bad = k.t.vel.magnitude < .3f && !k.j.gat && (k.j.cop || !Gd && k == it ? s.stun <= 0 : Jap_.Any(c => (c.P - k.P).magnitude < 2.2f && Sang(c).stun <= 0) && k.safe <= 0); ref float w = ref jseom[k.id]; float was = w; w = bad ? w + dt : 0; if (was < 1.2f && w >= 1.2f) Il($"[섬 {Name[k.id]} {k.P} {(k.j.cop ? "경찰" : "")} 노림 {(s.prey == null ? "없음" : Name[s.prey.id] + s.prey.P)} act {s.act:0.0} 감옥행 {k.j.ganeun} 구하러 {k.j.guhe} 칸 {map[Of(k.P).Item1, Of(k.P).Item2]}]"); } }

    // ── 시험 손 ── 잡는 쪽이면 가까운 애를 덮치고, 아니면 애들이랑 같은 머리로 도망
    (Vector2, bool, bool, bool) JBot()
    {
        var none = (Vector2.zero, false, false, false); if (st != St.Play && st != St.Count) return none; if (me.j.gat) { if (Random.value < Time.deltaTime * .4f) pressed = true; return Gatchim(me); } if (me.j.ganeun) return Gaja(me); bool sul = Gd ? me.j.cop : it == me; if (!sul) { if (st == St.Count && (me.home - me.P).magnitude < .1f) me.home = M.Hide(); return Domang(me); }
        if (st == St.Count) return none; var s = Sang(me); var q = All.Where(k => k != me && Na(k) && k != ban && k.safe <= 0).OrderBy(k => (k.P - me.P).magnitude + Chai(k, me)).FirstOrDefault(); if (q == null) return none; float r = (q.P - me.P).magnitude; if (r < Mathf.Lerp(1.2f, 1.9f, skill) && s.act < 0 && s.stun <= 0 && Random.value < Time.deltaTime * Mathf.Lerp(3, 14, skill)) pressed = true; var o = Path(me.P, q.P, false) - me.P; return (o.sqrMagnitude > .01f ? o.normalized : Vector2.zero, r < 4.5f && breath > .05f, false, false);
    }

    // ── 화면 ──
    void JGui(float w, float h)
    {
        if (!cam || Iyagi.one.ui.DarkNow > .6f) return; Rect Up(Kid k, float up) { var v = cam.WorldToScreenPoint(k.Head); return v.z > 0 ? new Rect(v.x - 250, h - v.y - 40 - up * h / 720, 500, 40) : new Rect(-999, -999, 1, 1); }
        if (st == St.Rps)
        {
            Text(new Rect(0, h * .05f, w, h * .09f), Gd ? "경찰과 도둑" : nori, 40, Color.white); if (shown <= 0) Text(new Rect(0, h * .84f, w, h * .06f), Gd ? "1  손바닥        2  손등" : "1  가위        2  바위        3  보", 30, Color.white); else if (Gd && shown < 1.5f) foreach (var k in All) Text(Up(k, 2), k.j.son ? "손등" : "손바닥", 25, k.j.cop ? Paran : Gold); return;
        }
        bool sul = Gd ? me.j.cop : it == me;
        if (st is St.Play or St.Count)
        {
            if (Gd) foreach (var k in All) if (k.j.cop && k != me && k.say <= 0) Text(Up(k, 2), "경찰", 21, Paran);
            if (st == St.Play) foreach (var c in Jap_) { var s = Sang(c); if (c != me && s.act >= 0 && s.act < WindT + .08f && s.prey != null && (!sul || Gd)) Text(Up(c, 34), "!", s.prey == me ? 58 : 32, Red); }
            if (!sul) foreach (var c in Jap_) Edge(c.t.transform.position + Vector3.up * .6f, Gd ? "경찰" : "술래", Gd ? Paran : Red, Sang(c).prey == me ? 34 : 24); else foreach (var k in All.Where(k => k != me && Na(k) && k != it).OrderBy(k => (k.P - me.P).magnitude).Take(2)) Edge(k.t.transform.position + Vector3.up * .6f, Name[k.id], Color.white, 22);
            if (Gd && !me.j.gat && All.Any(k => k.j.gat)) Edge(new Vector3(gam.x, .5f, gam.y), "감옥", Gold, 22);
            float to = Mathf.Max(0, JLen - heat); int n = Mathf.CeilToInt(to); bool soon = to < 10; Text(new Rect(0, h * .03f, w, h * .09f), $"{n / 60}:{n % 60:00}", soon ? 44 + 10 * Mathf.Repeat(to, 1) : 38, soon ? Red : Color.white);
            if (Gd) Text(new Rect(0, h * .115f, w, h * .05f), $"남은 도둑 {All.Count(Na)}명", 22, new Color(1, 1, 1, .92f)); else if (heat > 6) { int d = All.Count(k => k != me && k != it && (it == me || k.j.sul < me.j.sul - .01f)) + 1; Text(new Rect(0, h * .115f, w, h * .05f), $"{d}등", 24, it == me ? Red : d == 1 ? Gold : new Color(1, 1, 1, .92f)); }
        }
        float b = (Real.Now - bigAt) / 1.3f; if (b < 1) Text(new Rect(0, h * .22f, w, h * .16f), big, 54 * (1 + .4f * Mathf.Exp(-b * 16)), new Color(bigC.r, bigC.g, bigC.b, Mathf.Clamp01((1 - b) * 4)));
        if (st != St.Over || hold < 1.1f || sunwi == null) return; float a = Mathf.Clamp01((hold - 1.1f) * 4); GUI.color = new Color(0, 0, 0, .45f * a); GUI.DrawTexture(new Rect(0, h * .60f, w, h * .34f), Texture2D.whiteTexture); GUI.color = Color.white; Color C(Color c) => new Color(c.r, c.g, c.b, a);
        if (Gd) { Text(new Rect(0, h * .63f, w, h * .15f), dodukI ? "도둑 승!" : "경찰 승!", 66, C(dodukI ? Gold : Paran)); Text(new Rect(0, h * .81f, w, h * .07f), igim ? "이겼다!" : "졌다", 32, C(Color.white)); return; }
        Text(new Rect(0, h * .62f, w, h * .15f), deungsu + "등", 66, C(igim ? Gold : Red)); for (int i = 0; i < sunwi.Count; i++) { var k = sunwi[i]; Text(new Rect(w * (.5f + (i - 2.5f) * .13f) - 150, h * .80f, 300, h * .05f), $"{i + 1}  {Name[k.id]}", 25, C(k == me ? Gold : k == it ? Red : Color.white)); }
    }
}
#endif
