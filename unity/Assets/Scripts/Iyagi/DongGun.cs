#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 떼 놀이: 군대놀이. 나뭇가지 총이랑 솔방울 수류탄으로 파랑 편, 빨강 편이 붙는 데스매치. 둘부터 여덟까지, 많아야 4:4. 시작하면 하늘이 상상으로 바뀌고(Matdae/GunHaneul.cs) 동네는 그대로
// 숫자는 Matdae/GunRule.cs, 총이랑 내 손은 GunMo.cs, 불빛이랑 먼지는 GunBul.cs, 화면은 GunHwa.cs, 몸 자세는 FolkGun.cs, 컴퓨터 친구 머리는 GunAe.cs
// 맞혔는지는 쏜 쪽 화면에서 재고, 몇 대 맞았는지는 맞은 쪽이, 점수는 장이 셈함. 쓰러진 친구를 건드려 살리면 상대가 딴 1점이 도로 없어지고, 한 판에 한 번은 "안 맞았거든?" 하고 우길 수 있음
public partial class Iyagi
{
    class Gun1
    {
        public int id, pyeon, tan = GunRule.Tan, sol = GunRule.Sol, iss, ja, ppal, nu = 255; public string who = ""; public Baeu b; public bool bot, juk, gyeo, ttwi, ugim, nOk, po; public GunMo mo; public Transform ba, eR, eL, son, chest, hips; public readonly Transform[] leg = new Transform[6]; public GunMeori ae;
        public float che = GunRule.Che, boho, jugT, ssonT = 9, yeol, jang = -1, dolT = 9, deon, ireu, gide, gideTo, yaw, pitch, w, gW = 1, aW, malT, meomT; public Vector3 nP, v, meomP; public Quaternion nQ = Quaternion.identity;
    }
    static readonly List<Gun1> gunDa = new List<Gun1>(); static readonly Dictionary<int, Baeu> gunBot = new Dictionary<int, Baeu>(); static Transform gunUp; GunBul gunBul; GunSon gunSon; GunHwa gunHwa; GunHaneul gunHa; readonly List<(SolNal s, int by)> gunSol = new List<(SolNal, int)>(); readonly List<(Vector3 p, float t, Transform k)> gunPo = new List<(Vector3, float, Transform)>();
    bool gunFp, gunKk, gunMyeo; float gunYaw, gunPitch, gunNun = GunRule.NunS, gunGi, gunTw, gunSH, gunNear = .1f, gunFov = 60, gunJag, gunBonT, gunPoT, gunRoll, gunIT; readonly List<(Renderer r, UnityEngine.Rendering.ShadowCastingMode m)> gunGa = new List<(Renderer, UnityEngine.Rendering.ShadowCastingMode)>(); float gunW0, gunR0; public static float gunHard = -1;
    bool GunHaneun => han is { n: TteN.Gun, dan: 1 or 2 } h && h.Na != null; static Baeu GunB(int id) => id == NaB ? me : gunBot.TryGetValue(id, out var b) ? b : NamB(id); static Gun1 GunOf(int id) { foreach (var s in gunDa) if (s.id == id) return s; return null; } Gun1 GunNa => GunOf(NaB); static string GunI(Gun1 s) => s == null ? "" : s.id == NaB ? "나" : s.who != "" ? s.who : s.id + 1 + "번";
    static readonly LayerMask GunM = ~(1 << 2 | 1 << 4);

    // ── 자리 ── 파랑(0)은 남쪽, 빨강(1)은 북쪽. 살아날 땐 상대가 먼 데로
    static (Vector3 p, float y)[] GunJa(string s, int p) => s switch
    {
        "Un" => p == 0 ? new[] { (UnGeot.P(17, 0, 0), 90f), (UnGeot.P(16, 0, 6), 90f), (UnGeot.P(16, 0, -6), 90f) } : new[] { (UnGeot.P(-17, 0, 0), 270f), (UnGeot.P(-16, 0, -6), 270f), (UnGeot.P(-16, 0, 6), 270f) },
        "Sangga" => p == 0 ? new[] { (new Vector3(-41, 0, 4), 90f), (new Vector3(-38, 0, 8), 90f), (new Vector3(-40, 0, -3), 90f) } : new[] { (new Vector3(11, 0, 5), 270f), (new Vector3(9, 0, 20), 180f), (new Vector3(12, 0, -2), 270f) },
        _ => p == 0 ? new[] { (DanP(0, 0, 3.4f), 0f), (DanP(-15, 0, 9), 30f), (DanP(14.5f, 0, 9.5f), 330f) } : new[] { (DanP(2, 0, 44), 180f), (DanP(-13, 0, 43), 150f), (DanP(13, 0, 43.4f), 210f) }
    };
    static Vector3 GunGaun(string s) => s == "Un" ? UnGeot.Ja : s == "Sangga" ? new Vector3(-15, 0, 6) : DanP(0, 0, 24); string GunGu => han?.jangso ?? Guyeok;
    (Vector3, float) GunJari(int p, int i, bool cheoeum)
    {
        var l = GunJa(GunGu, p); var o = l[0]; if (!cheoeum)
        {
            // 살아나는 자리. 상대한테 안 보이면서 너무 멀지도 않게. 몇 안 되면 더 가까이서(안 그러면 서로 찾아다니다 끝남)
            bool jeok = gunDa.Count <= 4; float want = jeok ? 17 : 26, best = -999; void Jae((Vector3 p, float y) q) { float d = 40, k = Random.Range(0, 5f); var up = Vector3.up * (Here_ + .9f); foreach (var t in gunDa) if (t.pyeon != p && !t.juk && t.b) { d = Mathf.Min(d, Ground(t.b.transform.position - q.p).magnitude); if (GunBoim(t.b.transform.position + Vector3.up * .9f, Ground(q.p) + up)) k -= 14; } k -= Mathf.Abs(d - want) * (d < want ? 1.8f : 1); if (k > best) { best = k; o = q; } } foreach (var q in l) Jae(q); if (jeok) foreach (var q in GunJa(GunGu, 1 - p)) Jae(q);
        } var r = Quaternion.Euler(0, o.y, 0) * Vector3.right; var at = o.p + r * ((i + 1) / 2 * (i % 2 == 0 ? 1 : -1) * 1.25f); at.y = Here_; return (Gil.Near(at), o.y);
    }
    void GunSeum(Han h, Gi na)
    {
        int i = 0; foreach (var q in h.g) { if (q == na) break; if (q.pyeon == na.pyeon) i++; } var (p, y) = GunJari(na.pyeon, i, true); me.Put(p, y); gunYaw = y; gunPitch = 0; ttePan.Yeokhal(na.pyeon == 0 ? "파랑" : "빨강", na.pyeon); ttePan.Pyeon(new Color32(214, 74, 58, 255), true);
    }

    // ── 편지 ── 99 쐈다, 100 쓰러졌다, 101 솔방울 던졌다, 102 펑, 103 지금 어떤지, 104 친구를 살렸다, 105 포탄 떨어진다, 106 안 맞았거든
    static void GunGeolgi()
    {
        bool Ha(out Iyagi i) { i = one; return i && i.han is { n: TteN.Gun, dan: 2 } && gunUp; }
        Jeonseon.Deutgi[99] = (from, r) => { var e = r.V3(); int w = r.ReadByte(), pt = r.ReadByte(), m = r.ReadByte(); bool gulk = (pt & 8) != 0, mak = (pt & 16) != 0; if (Ha(out var i)) i.GunNamSso(from, e, w, pt & 7, m, gulk, mak); };
        Jeonseon.Deutgi[100] = (from, r) => { int by = r.ReadByte(), pt = r.ReadByte(); if (Ha(out var i)) i.GunJeom(by, from, pt); };
        Jeonseon.Deutgi[101] = (from, r) => { var p = r.V3(); var v = r.V3(); if (Ha(out var i)) i.GunDeonjim(from, p, v); };
        Jeonseon.Deutgi[102] = (from, r) => { var p = r.V3(); if (Ha(out var i)) { int k = i.gunSol.FindIndex(q => q.by == from); if (k >= 0) { if (i.gunSol[k].s.t3) Destroy(i.gunSol[k].s.t3.gameObject); i.gunSol.RemoveAt(k); } /* 먼저 던진 것이 먼저 터짐 */ i.GunPung(p, from, 1); } };
        Jeonseon.Deutgi[103] = (from, r) => { int b = r.ReadByte(); float che = r.ReadByte(), y = r.ReadUInt16() / 182f, pi = r.ReadSByte(); var p = r.V3(); var q = r.Qt(); var s = GunOf(from); if (s == null) return; bool j = (b & 1) != 0; s.che = che; s.gyeo = (b & 2) != 0; s.ja = b >> 2 & 3; s.jang = (b & 16) != 0 ? .5f : -1; s.boho = (b & 32) != 0 ? 1 : 0; s.ttwi = (b & 64) != 0; s.yaw = y; s.pitch = pi; s.nP = p; s.nQ = q; s.nOk = true; if (j && !s.juk) one?.GunNeomeo(s); else if (!j && s.juk) { s.juk = false; s.mo?.Jup(); } };
        Jeonseon.Deutgi[104] = (from, r) => { int w = r.ReadByte(); if (Ha(out var i)) i.GunSallim(from, w); };
        Jeonseon.Deutgi[105] = (from, r) => { var p = r.V3(); if (Ha(out var i)) i.GunPotan(p); };
        Jeonseon.Deutgi[106] = (from, r) => { int by = r.ReadByte(); if (Ha(out var i)) i.GunMuhyo(from, by); };
    }
    void GunSangtae(Gun1 s, float dt)
    {
        if ((gunBonT -= dt) > 0) return; gunBonT = .085f; int b = (s.juk ? 1 : 0) | (s.gyeo ? 2 : 0) | s.ja << 2 | (s.jang >= 0 ? 16 : 0) | (s.boho > 0 ? 32 : 0) | (s.ttwi ? 64 : 0); Jeonseon.Bonae(103, w => { w.Write((byte)b); w.Write((byte)Mathf.Clamp(s.che, 0, 255)); w.Write((ushort)(Mathf.Repeat(s.yaw, 360) * 182)); w.Write((sbyte)Mathf.Clamp(s.pitch, -90, 90)); w.Sseu(s.nP); w.Sseu(s.nQ); });
    }

    // ── 차리고 치우기 ──
    void GunChaerim(Han h)
    {
        gunUp = new GameObject("군대놀이").transform; gunUp.gameObject.AddComponent<GunAp>(); gunUp.gameObject.AddComponent<GunDwi>(); gunDa.Clear(); gunSol.Clear(); gunPo.Clear(); GunSori.Yeol(gunUp); gunBul = new GunBul(gunUp); gunHwa = GunHwa.Yeol(boyTalk.font); gunHa = new GunHaneul(gunUp, gunBul, GunGaun(h.jangso)); gunHa.bihaenggi += GunBihaeng; gunKk = false; gunTw = gunSH = gunRoll = gunIT = 0; gunPoT = 16; gunNun = GunRule.NunS; gunW0 = boy.walk.walkSpeed; gunR0 = boy.walk.runSpeed; if (gunHard < 0) gunHard = PlayerPrefs.GetFloat("군대솜씨", .28f);
        foreach (var q in h.g) gunDa.Add(new Gun1 { id = q.id, pyeon = q.pyeon, bot = gunBot.ContainsKey(q.id) });
    }
    // 사람이 늦게 들어와도 몸이 생기는 대로 총이랑 바가지를 줌
    void GunJjak(Gun1 s)
    {
        if (s.b) return; s.b = GunB(s.id); if (!s.b) return; var b = s.b; if (s.ba) Destroy(s.ba.gameObject); if (s.mo) Destroy(s.mo.gameObject); s.who = b == me ? "나" : b.who ?? ""; s.eR = Ppyeo_(b, "ArmUL"); s.eL = Ppyeo_(b, "ArmUR"); s.son = Ppyeo_(b, "HandL"); s.chest = Ppyeo_(b, "Chest"); s.hips = Ppyeo_(b, "Hips"); int i = 0; foreach (var n in new[] { "LegUL", "LegLL", "FootL", "LegUR", "LegLR", "FootR" }) s.leg[i++] = Ppyeo_(b, n); s.mo = GunMo.Make(gunUp, "나뭇가지 총"); s.ba = GunBagaji(b, s.pyeon); s.yaw = b.transform.eulerAngles.y; s.nOk = false; if (s.bot) { s.ae ??= new GunMeori(); b.Halt(); b.kkeul = _ => { }; }
#if MAKCHA_TEST
        if (bot && b == me && gunSonK == 0) s.ae ??= new GunMeori();
#endif
    }
    public static float gunBaK = 1.16f, gunBaY = .205f, gunBaZ = .012f, gunBaG = -7;      // 바가지 크기, 머리뼈에서 높이, 앞뒤, 숙임
    static Transform GunBagaji(Baeu b, int p)
    {
        if (!b.head) return null; var r = b.GetComponentInChildren<SkinnedMeshRenderer>(true); var q = Quaternion.identity; if (r && r.sharedMesh) { int i = System.Array.IndexOf(r.bones, b.head); if (i >= 0) q = Quaternion.Inverse(b.transform.rotation) * r.transform.rotation * r.sharedMesh.bindposes[i].inverse.rotation; } var t = GunMo.Jogak(p == 0 ? "gnc" : "gnb", b.head); t.name = "바가지"; float k = b.head.lossyScale.x; q = Quaternion.Inverse(q); t.localRotation = q * Quaternion.Euler(gunBaG, 0, 0) * Quaternion.Euler(0, 180, 0); t.localPosition = q * new Vector3(0, gunBaY, gunBaZ) / k; t.localScale = Vector3.one * (gunBaK / k); return t;
    }
    void GunChiwo()
    {
        Pad.bagMak = false; if (!gunUp) return; GunNun(false); GunNoki(); if (gunHa != null) gunHa.Kkeut(); gunHa = null; foreach (var s in gunDa) { if (s.b) s.b.folk.Bagaji(Vector3.zero, Vector3.up, 0); if (s.ba) Destroy(s.ba.gameObject); if (s.b && s.bot) { s.b.kkeul = null; } } gunDa.Clear(); gunSol.Clear(); gunPo.Clear(); gunSon?.Chiwo(); gunSon = null; gunBul?.Chiwo(); gunBul = null; GunSori.Kkeut(); if (gunHwa) Destroy(gunHwa.gameObject); gunHwa = null; if (gunUp) Destroy(gunUp.gameObject); gunUp = null;
    }
    // 몸에 걸어 둔 것을 풂
    void GunNoki()
    {
        foreach (var s in gunDa) { if (!s.b) continue; var f = s.b.folk; if (s.b != me && !s.bot) continue; if (s.b.act) s.b.act.reachW = s.b.act.reachW2 = 0; Jwin.No(s.b); f.ko = ""; f.koW = 0; f.koR = f.jjoR = false; f.eop = f.gide = f.crouch = 0; f.bitulW = 0; f.backward = false; s.b.Face(0); } if (!boy) return; var w = boy.walk; w.gyeo = false; w.sokdo = 1; if (gunW0 > 0) { w.walkSpeed = gunW0; w.runSpeed = gunR0; } w.busy = false;
    }
    void GunNun(bool on)
    {
        if (gunFp == on || !boy) return; gunFp = on; var c = boy.cam; var cam = c.GetComponent<Camera>(); if (on) { gunNear = Mathf.Max(.05f, cam.nearClipPlane); gunFov = 60; cam.nearClipPlane = .02f; c.enabled = false; gunGa.Clear(); void Sum(GameObject g) { foreach (var r in g.GetComponentsInChildren<Renderer>(true)) if (r is not ParticleSystemRenderer) { gunGa.Add((r, r.shadowCastingMode)); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; } } Sum(me.gameObject); if (GunNa?.mo) Sum(GunNa.mo.gameObject); gunSon ??= new GunSon(gunUp, cam); gunSon.Bogi(true); Son.eye = cam.transform; }
        else { foreach (var (r, m) in gunGa) if (r) r.shadowCastingMode = m; gunGa.Clear(); cam.nearClipPlane = gunNear; gunSon?.Bogi(false); c.yaw = gunYaw; c.pitch = Mathf.Clamp(gunPitch, 4, 30); c.Back(cam.transform.position, cam.transform.rotation, cam.fieldOfView); }
    }
    void GunDallajim(Han a, Han b)
    {
        if (b.dan == 3 && (a?.dan ?? 0) is 1 or 2) { gunKk = true; foreach (var s in gunDa) { if (s.mo && !s.mo.Nak && s.b) s.mo.Tteol(Vector3.up * .5f, s.b.transform.position.y); if (s.juk) { s.juk = false; } if (s.bot && s.b) { s.b.Face(b.Of(s.id) is { igim: true } ? 2 : 4); } } GunNun(false); GunNoki(); foreach (var (s, _) in gunSol) if (s.t3) Destroy(s.t3.gameObject); gunSol.Clear(); foreach (var q in gunPo) if (q.k) Destroy(q.k.gameObject); gunPo.Clear(); if (b.Na is { } na && !bot && gunBot.Count > 0) PlayerPrefs.SetFloat("군대솜씨", gunHard = Mathf.Clamp(gunHard + (na.igim ? .09f : -.10f), .05f, .95f)); Note($"군대놀이 끝 {b.jeom[0]}:{b.jeom[1]} 남은 {b.t:0} " + string.Join(" ", b.g.ConvertAll(q => $"{q.id}:{q.jeom}/{q.cha}"))); }
        if (a != null && b.dan == 2 && a.dan == 2) for (int i = 0; i < 2; i++) if (b.jeom[i] > a.jeom[i]) ttePan?.Jeom(i); if (b.dan == 2 && (a?.dan ?? 0) == 1) gunHwa?.Beonjjeok(.85f);
    }

    // ── 점수 ── 맞은 쪽이 알리면 다 같이 적고, 점수는 장만 고침
    void GunJeom(int by, int id, int part)
    {
        var s = GunOf(id); var k = GunOf(by); if (s == null) return; if (k != null && k.pyeon == s.pyeon) k = null; s.nu = by; gunHwa?.Nugu(id, GunI(k), k?.pyeon ?? 0, GunI(s), s.pyeon, part); if (k != null && k.id == NaB) { gunHwa?.X(true); GunSori.Na("jabeum", null, .55f); GunMal(k, "잡음", .5f); } else if (k is { bot: true }) GunMal(k, "잡음", .6f); var h = han; if (h == null || !h.Jang) return;
        TteBakkum(h, () => { if (h.Of(id) is { } q) q.cha = (byte)Mathf.Min(99, q.cha + 1); if (k == null || h.Kk(id)) return; h.jeom[k.pyeon]++; if (h.Of(by) is { } g) g.jeom++; if (h.jeom[k.pyeon] >= GunRule.Goal) TtePan(h, x => x.pyeon == k.pyeon); });
    }
    void GunMureugi(int id, int by, bool gae) { var h = han; var s = GunOf(id); if (h == null || !h.Jang || h.dan != 2 || s == null || h.Kk(id)) return; int p = 1 - s.pyeon; if (GunOf(by) is not { } k || k.pyeon == s.pyeon) return; TteBakkum(h, () => { h.jeom[p] = Mathf.Max(0, h.jeom[p] - 1); if (gae && h.Of(by) is { } g) g.jeom = Mathf.Max(0, g.jeom - 1); }); }
    void GunMuhyo(int id, int by) { gunHwa?.Muhyo(id); GunMureugi(id, by, true); var s = GunOf(id); if (by == NaB && s != null) GunMal(GunNa, "무효당함", 1); }
    void GunSallim(int by, int id)
    {
        var s = GunOf(id); if (s == null) return; if (s.b == me || s.bot) { if (!s.juk) return; GunIreona(s, 60); GunMal(s, "살아남", 1); } GunMureugi(id, s.nu, false); if (s.b) GunSori.Na("sallim", s.b.transform.position, .6f, 1, 25); var h = han; if (h != null && h.Jang && h.Of(by) is { } g) TteBakkum(h, () => g.jeom++);
    }

    // ── 쏘기 ──
    static bool GunMap(Vector3 o, Vector3 d, float far, out RaycastHit h) { float g = 0; for (int i = 0; i < 4; i++) { if (!Matmap.Raycast(o + d * g, d, out h, far - g, GunM, QueryTriggerInteraction.Ignore)) return false; if (h.collider.name is not ("맵 끝" or "맵 밖") && h.distance > .001f) { h.distance += g; return true; } g += h.distance + .02f; if (g >= far) break; } h = default; return false; }
    static Vector3 GunMeoriP(Gun1 t) => t.b.head && t.chest ? t.b.head.position + (t.b.head.position - t.chest.position).normalized * .085f : t.b.transform.position + Vector3.up; static Vector3 GunGaseum(Gun1 t) => t.chest && t.hips ? Vector3.Lerp(t.hips.position, t.chest.position, .8f) : t.b.transform.position + Vector3.up * .7f;
    static bool GunMat(Gun1 t, Vector3 o, Vector3 d, float far, out float k, out int part)
    {
        k = far; part = -1; if (!t.b || !t.chest) return false; const float J = .018f; var c = GunGaseum(t) - o; float al = Vector3.Dot(c, d); if (al < -1 || (c - d * al).sqrMagnitude > 1.7f) return false; if (GunRule.Gong(o - GunMeoriP(t), d, .135f + J, out float u) && u < k) { k = u; part = 1; } var ap = (t.chest.position - t.hips.position).normalized; if (GunRule.Alyak(o, d, t.hips.position, t.chest.position + ap * .07f, .118f + J, out u) && u < k) { k = u; part = 0; } for (int i = 0; i < 2; i++) { if (GunRule.Alyak(o, d, t.leg[i * 3].position, t.leg[i * 3 + 1].position, .066f + J, out u) && u < k) { k = u; part = 2; } if (GunRule.Alyak(o, d, t.leg[i * 3 + 1].position, t.leg[i * 3 + 2].position, .055f + J, out u) && u < k) { k = u; part = 2; } } return part >= 0;
    }
    void GunSso(Gun1 s, Vector3 o, Vector3 d, Vector3 chong)
    {
        float far = 95; bool mak = GunMap(o, d, far, out var h); var n = -d; if (mak) { far = h.distance; n = h.normal; } Gun1 w = null; int part = 0; foreach (var t in gunDa) if (t.pyeon != s.pyeon && !t.juk && t.boho <= 0 && GunMat(t, o, d, far, out float k, out int pp)) { far = k; w = t; part = pp; } var e = o + d * far; float ap = w != null ? GunRule.Apeum(part, far) : 0; s.iss++; bool gulk = s.iss % 3 == 0; GunBoim_(s, chong, e, n, w != null, mak, gulk);
        if (!s.bot) Jeonseon.Bonae(99, q => { q.Sseu(e); q.Write((byte)(w?.id ?? 255)); q.Write((byte)(part | (gulk ? 8 : 0) | (mak && w == null ? 16 : 0))); q.Write((byte)Mathf.RoundToInt(ap)); }); if (w == null) return; if (s.b == me) { gunHwa?.X(false); GunSori.Na("majhim", null, part == 1 ? .5f : .34f, part == 1 ? 1.35f : 1); } if (w.b == me || w.bot) GunApeum(w, s.id, part, ap, o);
    }
    void GunNamSso(int from, Vector3 e, int w, int part, int ap, bool gulk, bool mak) { var s = GunOf(from); if (s == null || !s.b) return; var c = s.mo ? s.mo.Chonggu : s.b.transform.position + Vector3.up * .9f; s.ssonT = 0; GunBoim_(s, c, e, (c - e).normalized, w < 255, mak, gulk); if (w == NaB && GunNa is { } na) GunApeum(na, from, part, ap, c); }
    static readonly Color GunPa = new Color(.55f, .85f, 1.25f), GunPpa = new Color(1.3f, .72f, .30f);
    void GunBoim_(Gun1 s, Vector3 c, Vector3 e, Vector3 n, bool mom, bool mak, bool gulk)
    {
        bool nae = s.b == me; s.ssonT = 0; gunBul.Chonggu(c, (e - c).normalized, nae && gunFp); gunBul.Bitjul(c, e, s.pyeon == 0 ? GunPa : GunPpa, gulk); if (mom) gunBul.Mom(e, n); else if (mak) { gunBul.Majeum(e, n, n.y > .7f); if (Random.value < .5f || !nae) GunSori.Na(n.y > .7f || Random.value < .6f ? "heuk" : "ting", e, .34f, Random.Range(.9f, 1.15f), 22); } GunSori.Na("chong", nae && gunFp ? null : c, nae ? .46f : .62f, nae ? 1 : s.pyeon == 0 ? 1.03f : .95f, 75);
        if (!nae && boy && GunNa is { juk: false } na && s.pyeon != na.pyeon) { var o = boy.cam.transform.position; var d = e - c; float u = Mathf.Clamp(Vector3.Dot(o - c, d) / Mathf.Max(.01f, d.sqrMagnitude), 0, 1); float m = (c + d * u - o).magnitude; if (m < 1.1f && u > .1f && u < .999f) { GunSori.Na("swing", o + (c + d * u - o).normalized * .6f, .5f, Random.Range(.9f, 1.2f), 8); gunSH = Mathf.Max(gunSH, .25f); } }
    }

    // ── 맞기 ──
    void GunApeum(Gun1 t, int by, int part, float ap, Vector3 o)
    {
        if (t.juk || t.boho > 0 || gunKk || ap <= 0) return; t.che -= ap; t.dolT = 0; if (t.b == me) { var d = o - boy.cam.transform.position; gunHwa?.Cha(Mathf.DeltaAngle(gunYaw, Yaw_(Ground(d)))); gunSH = Mathf.Max(gunSH, .5f + ap * .012f); gunPitch -= Random.Range(.3f, 1.1f); gunRoll += Random.Range(-1, 1f) * 2.4f; GunSori.Na("apa", null, .5f); if (t.che > 0) { me.Face(4); if (t.che < 45) GunMal(t, "맞음", .5f); } } else if (t.ae != null) { t.ae.Nolla(by); if (t.che > 0 && t.che < 50) GunMal(t, "맞음", .3f); } if (t.che <= 0) GunJugeum(t, by, part, o);
    }
    void GunJugeum(Gun1 t, int by, int part, Vector3 o)
    {
        t.che = 0; GunNeomeo(t); t.nu = by; GunJeom(by, t.id, part); if (!t.bot) Jeonseon.Bonae(100, w => { w.Write((byte)by); w.Write((byte)part); }); t.jang = -1; t.deon = 0; t.ja = 0; t.gyeo = t.ttwi = false; t.gideTo = 0; GunMal(t, "죽음", 1); if (t.b != me) return; gunJag = 0; boy.walk.busy = true; me.folk.speed = 0; me.Face(1);
    }
    void GunNeomeo(Gun1 t) { t.juk = true; t.jugT = 0; if (t.mo && t.b) { t.mo.Tteol(t.b.transform.forward * .7f + Vector3.up * 1.6f + Random.insideUnitSphere * .5f, t.b.transform.position.y); GunSori.Na("sseureojim", t.b.transform.position, .5f, 1, 26); } }
    void GunIreona(Gun1 t, float che) { t.juk = false; t.che = che; t.boho = GunRule.Boho; t.dolT = 9; t.ireu = 0; t.mo?.Jup(); t.w = 0; t.b.Face(0); if (t.b == me) { boy.walk.busy = false; if (gunUp && !gunSam) GunNun(true); gunNun = .3f; } }
    void GunDasi(Gun1 t) { var (p, y) = GunJari(t.pyeon, t.id % 4, false); t.b.Put(p, y); if (t.bot) t.b.kkeul = _ => { }; t.yaw = y; t.pitch = 0; t.tan = GunRule.Tan; t.sol = GunRule.Sol; t.ae?.Bium(); if (t.b == me) { gunYaw = y; gunPitch = 0; } GunIreona(t, GunRule.Che); }
    void GunUgigi(Gun1 t) { t.ugim = true; int by = t.nu; GunIreona(t, 35); t.boho = .9f; GunMal(t, "우김", 1, true); gunHwa?.Muhyo(t.id); if (!t.bot) Jeonseon.Bonae(106, w => w.Write((byte)by)); GunMureugi(t.id, by, true); if (by == NaB) StartCoroutine(After(.9f, () => { if (GunNa is { } na) GunMal(na, "무효당함", 1); })); }

    // ── 솔방울이랑 포탄 ──
    void GunDeonjim(int by, Vector3 p, Vector3 v) { var k = new SolNal { p = p, v = v, t3 = GunMo.Jogak("gnp", gunUp) }; k.t3.name = "솔방울"; k.tak = (q, n) => GunSori.Na("tak", q, Mathf.Clamp(n * .06f, .1f, .4f), 1.2f, 18); gunSol.Add((k, by)); if (Vector3.Distance(p, boy.cam.transform.position) < 30 && GunOf(by) is { } s && GunNa is { juk: false } na && s.pyeon != na.pyeon) gunSolA = 1.2f; }
    float gunSolA;
    void GunPung(Vector3 p, int by, float k)
    {
        gunBul.Pung(p, k); GunSori.Na("pung", p, k > 1 ? 1 : .9f, k > 1 ? .86f : 1.05f, 130); float R = k > 1 ? GunRule.PoR : GunRule.SolR; var eye = boy.cam.transform.position; gunSH = Mathf.Max(gunSH, 2.6f * k * Mathf.Clamp01(1 - (p - eye).magnitude / 24)); var bs = GunOf(by); foreach (var t in gunDa)
        {
            if (!t.b || t.juk || t.b != me && !t.bot) continue; var c = GunGaseum(t); float m = (c - p).magnitude; if (m > R || bs != null && bs != t && bs.pyeon == t.pyeon) continue; if (GunMap(p + Vector3.up * .25f, (c - p - Vector3.up * .25f).normalized, Mathf.Max(.05f, m - .25f), out _)) continue; float ap = Mathf.Lerp(135, 22, Mathf.Pow(Mathf.InverseLerp(.7f, R, m), .8f)) * (t.ja == 2 ? .62f : 1) * (bs == t ? .7f : 1); GunApeum(t, by, k > 1 ? 4 : 3, ap, p);
        }
    }
    void GunPotan(Vector3 p) { var g = new GameObject("포탄").transform; g.SetParent(gunUp, false); var b = new GameObject("알"); b.transform.SetParent(g, false); b.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Ball; var r = b.AddComponent<MeshRenderer>(); r.sharedMaterial = Stuff.One.Plain(new Color32(46, 44, 46, 255), .5f); b.transform.localScale = new Vector3(.34f, .34f, .95f); g.position = p + Vector3.up * 80; gunPo.Add((p, 0, g)); GunSori.Na("hwiik", p, .85f, 1, 60); if (GunNa is { juk: false } na && Ground(p - me.transform.position).magnitude < 9) { GunMal(na, "포탄", 1); } else foreach (var s in gunDa) if (s.bot && !s.juk && Ground(p - s.b.transform.position).magnitude < 7) { GunMal(s, "포탄", 1); break; } foreach (var s in gunDa) s.ae?.Potan(p); }
    void GunBihaeng() { if (gunKk || GunNa is not { juk: false } na) return; gunSH = Mathf.Max(gunSH, .9f); Gun1 m = null; float d = 16; foreach (var s in gunDa) if (s.bot && !s.juk && s.pyeon == na.pyeon) { float k = Ground(s.b.transform.position - me.transform.position).magnitude; if (k < d) { d = k; m = s; } } GunMal(m ?? na, "비행기", 1); }

    // 장이 하는 일: 한 자리에만 있는 애한테 포탄, 가끔 아무 데나. 끝나 갈수록 자주
    void GunJang(Han h, float dt)
    {
        if (!gunUp) return; Vector3? po = null; foreach (var s in gunDa) { if (!s.b || s.juk) { s.meomT = 0; continue; } var p = s.b.transform.position; if (Ground(p - s.meomP).magnitude > 3.2f) { s.meomP = p; s.meomT = 0; } else if ((s.meomT += dt) > 15) { s.meomT = 6; po = p + Ground(Random.insideUnitSphere) * .8f; } } if ((gunPoT -= dt) < 0) { gunPoT = h.t < 45 ? Random.Range(2.6f, 5) : Random.Range(8, 15f); po ??= Gil.Near(GunGaun(h.jangso) + Ground(Random.insideUnitSphere) * 17 + Vector3.up * Here_); } if (po is { } q) { q.y = Mathf.Max(Gil.Floor(q, Here_), Here_ - .3f); Jeonseon.Bonae(105, w => w.Sseu(q)); GunPotan(q); }
    }

    // 말. 내 말은 화면 아래에 작게, 친구들 화면엔 말풍선으로
    float gunMalT;
    void GunMal(Gun1 s, string ttae, float p, bool kkok = false)
    {
        if (s == null || !s.b || Time.time < s.malT && !kkok && ttae != "죽음" || Random.value > p) return; if (s.b != me && !s.bot) return; if (s.bot) { var ct = boy.cam.transform; var d = s.b.transform.position - ct.position; float mm = d.magnitude; if (mm > 17 || mm > 4 && Vector3.Dot(ct.forward, d) < mm * .55f || Time.time < gunMalT) return; gunMalT = Time.time + 1.5f; } var m = Malssi.Get(s.bot ? s.who : "나", ttae, "Gun"); if (m == "") return; s.malT = Time.time + (ttae == "죽음" ? .5f : 3.2f); if (s.b == me) { if (MulBo_) Jeonseon.Bonae(31, w => { w.Write(m); w.Write((byte)3); }); gunHwa?.Mal(m); } else DnMalhae(s.b, m, 3);
    }
}
#endif
