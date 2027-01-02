#if EOL
using System.IO;
using UnityEngine;
using Mul = DongSesang.Mul;

// 동네 바닥에 있는 물건을 여럿이 똑같이 보게 하는 데. 마지막에 만진 사람 컴퓨터가 굴리고(jansu), 나머지는 그걸 따라감
// 임자가 바뀔 때마다 beon이 오름. 늦게 온 앞 임자 편지는 번호가 낮아서 버리고, 둘이 한꺼번에 가져가서 번호가 같으면 MulSeo가 작은 쪽(어느 화면에서나 같은 답)이 가짐
// 남의 몸을 .1초 늦게 그리니(NamMom.Neut) 물건 편지도 그만큼 묵혔다 씀. 그래야 발이랑 공, 손이랑 공이 맞음
// 편지: 20 물건 하나 통째로, 21 없어짐, 22 집음, 23 놓음(던지기, 차기, 굴리기도), 24 지금 자리, 31 말, 32 툭 침, 33 머리 위 이모티콘
public partial class Iyagi
{
    static int NamNum(string s) => s == "나" ? Jeonseon.Na : s != null && s.StartsWith("손님") ? int.Parse(s.Substring(2)) : -1; static string NamI(int id) => id < 0 ? "" : id == Jeonseon.Na ? "나" : "손님" + id;
    static Mul MulOf(int id) => se?.mul.Find(q => q.id == id); static bool MulBo_ => dong && Jeonseon.Itda && Jeonseon.Saram.Count > 0;
    static int MulSeo(int nu, int bn) => (nu + bn * 3) & 7;
    static bool MulMatna(Mul m, int from, int bn) => bn > m.beon || bn == m.beon && (from == m.jansu || MulSeo(from, bn) < MulSeo(m.jansu, bn));
    static void MulGajim(Mul m, bool kkok = false) { int na = Mathf.Max(0, Jeonseon.Na); if (kkok || m.jansu != na) m.beon++; m.jansu = na; }
    static readonly System.Collections.Generic.Queue<(float t, System.Action f)> mulMuk = new System.Collections.Generic.Queue<(float, System.Action)>(); static void MulMukhim(System.Action f) => mulMuk.Enqueue((Time.realtimeSinceStartup + NamMom.Neut, f));
    public static void MulPulgi(bool da = false) { while (mulMuk.Count > 0 && (da || mulMuk.Peek().t <= Time.realtimeSinceStartup)) { var f = mulMuk.Dequeue().f; if (se == null) continue; try { f(); } catch (System.Exception e) { Debug.LogException(e); } } }
    static void MulGeolgi()
    {
        Jeonseon.Deutgi[20] = (from, r) =>
        {
            if (se == null) return; int id = r.ReadInt32(), k = r.ReadInt32(); var js = r.ReadString(); var p = r.V3(); var q = r.Qt(); int ju = r.ReadSByte(), d = r.ReadSByte(), ja = r.ReadSByte(), bn = r.ReadInt32(); se.Seda(id); void F()
            {
                var m = MulOf(id); if (m == null) { m = new Mul { id = id, k = k }; se.mul.Add(m); } else if (ja != m.jansu ? !MulMatna(m, ja, bn) : bn < m.beon) return; m.jangso = js; m.p = p; m.q = q; m.juin = NamI(ju); m.jansu = ja; m.beon = bn; if (d != Jeonseon.Na) m.deun = NamI(d); one?.MulMat(m);
            }
            if (MulOf(id) == null) F(); else MulMukhim(F);
        };
        Jeonseon.Deutgi[21] = (from, r) => { int id = r.ReadInt32(); MulMukhim(() => MulEops(id)); };
        Jeonseon.Deutgi[22] = (from, r) => { int id = r.ReadInt32(), bn = r.ReadInt32(); MulMukhim(() => { var m = MulOf(id); if (m == null || !MulMatna(m, from, bn)) return; m.deun = NamI(from); m.jansu = from; m.beon = bn; one?.MulMat(m); }); };
        Jeonseon.Deutgi[23] = (from, r) => { int id = r.ReadInt32(), bn = r.ReadInt32(); var p = r.V3(); var q = r.Qt(); var v = r.V3(); float him = r.ReadSingle(), hw = r.ReadSingle(), dd = r.ReadSingle(); bool nal = r.ReadBoolean(); MulMukhim(() => { var m = MulOf(id); if (m == null || !MulMatna(m, from, bn)) return; m.deun = ""; m.jansu = from; m.beon = bn; m.p = p; m.q = q; one?.MulNoham(m, from, v, him, nal, hw, dd); }); };
        Jeonseon.Deutgi[24] = (from, r) =>
        {
            int id = r.ReadInt32(), bn = r.ReadInt32(); bool deul = r.ReadBoolean(); var p = r.V3(); var q = r.Qt(); var v = deul ? default : r.V3(); float hw = deul ? 0 : r.ReadSingle(), dd = deul ? 0 : r.ReadSingle(); MulMukhim(() =>
            {
                var m = MulOf(id); if (m == null || !MulMatna(m, from, bn)) return; m.jansu = from; m.beon = bn; if (deul) { if (NamB(from) is { } hb && hb) m.p = DeulMo.Da(m.k) ? hb.transform.position + Vector3.up * .6f : hb.transform.TransformPoint(p); if (NamNum(m.deun) != from) { m.deun = NamI(from); one?.MulMat(m); } } else { m.p = p; m.q = q; if (m.deun != "") { m.deun = ""; one?.MulNoham(m, from, v, 0, false, hw, dd); return; } } one?.MulJari(m, deul, p, q, v, hw, dd);
            });
        };
        Jeonseon.Deutgi[31] = (from, r) => { var s = r.ReadString(); int kind = r.ReadByte(); var b = NamB(from); if (b && one) one.DnMalhae(b, s, kind); };
        Jeonseon.Deutgi[33] = (from, r) => { int i = r.ReadByte(); var b = NamB(from); if (b && one && i < GamI.Length) { GamTteu.Tteu(one.ui.root, b, GamI[i], GamSaek[i], i == 7 ? 4 : 2.6f); Sfx.Play(b.ear, "pop", .22f, 1.25f); } };
        Jeonseon.Wasseo += id => { MulPulgi(true); if (Jeonseon.Bang && se != null) foreach (var m in se.mul) MulDa(m, id); }; Jeonseon.Gasseo += id => { MulPulgi(true); MulJuinGam("손님" + id); }; Jeonseon.Kkeunkim += () => MulJuinGam("손님");
    }
    // 나간 사람 것은 그 사람 주머니로 돌아간 셈이라 여기서는 없앰
    static void MulJuinGam(string s) { if (se == null) return; foreach (var m in se.mul.FindAll(q => q.juin.StartsWith(s))) MulEops(m.id); foreach (var m in se.mul) if (m.deun.StartsWith(s)) { m.deun = ""; one?.MulMat(m); } }
    static void MulDa(Mul m, int to = -1) { if (MulBo_) Jeonseon.Bonae(20, w => { w.Write(m.id); w.Write(m.k); w.Write(m.jangso); w.Sseu(m.p); w.Sseu(m.q); w.Write((sbyte)NamNum(m.juin)); w.Write((sbyte)NamNum(m.deun)); w.Write((sbyte)m.jansu); w.Write(m.beon); }, to); }
    static void MulEops(int id) { var m = MulOf(id); if (m == null) return; se.mul.Remove(m); if (one) one.MulChiwo(one.gongDa.Find(q => q.m == m)); }
    void MulChiwo(Gong1 o) { if (o == null) return; if (o == sonGong) { sonGong = null; foreach (var g in me.folk.grip) g.w = 0; } if (dnBo == o) { dnBo = null; boy.cam.shooting = false; } if (o.g != null && gpan != null) gpan.Ppaegi(o.g); gongDa.Remove(o); if (o.t) Destroy(o.t.gameObject); }

    // 표에 적힌 대로 눈앞을 맞춤
    void MulMat(Mul m)
    {
        var o = gongDa.Find(q => q.m == m); if (namYeogi == "" || m.jangso != namYeogi || gpan == null || m.deun.StartsWith("손님") && !NamB(NamNum(m.deun))) { MulChiwo(o); return; }      // 들고 딴 데로 간 것은 여기서 안 그림
        if (o == null) { DnNoki(m); return; } if (m.deun == "") return; var b = m.deun == "나" ? me : NamB(NamNum(m.deun)); if (b && o.deun != b) { DnDeum(b, o); o.namP = null; }
    }
    void MulNoham(Mul m, int from, Vector3 v, float him, bool nal, float hwi, float ddeu)
    {
        var o = gongDa.Find(q => q.m == m); if (o == null) { MulMat(m); return; } var b = NamB(from); bool deun = o.deun; if (o == sonGong) { sonGong = null; foreach (var g in me.folk.grip) g.w = 0; } var was = o.t.position; o.deun = null; o.chan = b; o.chaT = 0; o.nal = nal; o.ga = false; if (o.g != null) gpan.Ppaegi(o.g); o.g = gpan.Neoki(m.id, m.k, m.p, v, m.q, o.t); o.g.him = him; o.g.hwi = hwi; o.g.ddeu = ddeu; if ((was - m.p).sqrMagnitude < 2.6f) o.g.eot = was - m.p; if (b) gpan.Tong(o.g, b.transform); if (v.magnitude > 5 && o.chGi > 0) { ChKkori(o, o.chGi); o.chGi = 0; } else if (v.magnitude > 9 && o.chKk is < 1 or > 4) ChKkori(o, hwi != 0 ? 6 : 5); if (!deun && v.magnitude > 2) Sfx.Play(o.ear, m.k == -2 ? "sabak" : Du(o) ? "teok" : "tok", .35f + .03f * v.magnitude, 1);
    }
    void MulJari(Mul m, bool deul, Vector3 p, Quaternion q, Vector3 v, float hwi, float ddeu)
    {
        var o = gongDa.Find(x => x.m == m); if (o == null) return; if (deul) { o.namP = p; o.namQ = q; return; } if (o.g == null || o.deun || !o.g.b) return; bool seo = v.sqrMagnitude < .0004f; if (seo && (p - o.g.b.position).magnitude < .03f) return; o.g.hwi = hwi; o.g.ddeu = ddeu; gpan.Olgim(o.g, p); o.g.V = v; if (o.g.j.bi) gpan.OlgimQ(o.g, q); else o.g.b.rotation = seo ? q : Quaternion.Slerp(o.g.b.rotation, q, .35f);
    }
    void MulNota(Gong1 o) { if (o.g == null) return; MulGajim(o.m); if (!MulBo_) return; o.m.p = o.g.b.position; o.m.q = o.g.b.rotation; Jeonseon.Bonae(23, w => { w.Write(o.m.id); w.Write(o.m.beon); w.Sseu(o.m.p); w.Sseu(o.m.q); w.Sseu(o.g.V); w.Write(o.g.him); w.Write(o.g.hwi); w.Write(o.g.ddeu); w.Write(o.nal); }); }
    void MulJip(Gong1 o) { o.m.deun = "나"; MulGajim(o.m, true); if (MulBo_) Jeonseon.Bonae(22, w => { w.Write(o.m.id); w.Write(o.m.beon); }); }

    float mulT; int mulB; void MulGori(float dt)
    {
        if (!MulBo_ || namYeogi == "" || (mulT -= dt) > 0) return; mulT = 1 / 28f; bool ban = (++mulB & 1) == 0; int na = Jeonseon.Na; bool cheot = true; foreach (var n in nam.Values) if (n.b && n.id < na) cheot = false;
        foreach (var o in gongDa)
        {
            var m = o.m; o.jabT -= 1 / 28f; if (m.k == Rc && o == rcO && o.g == null) { RcBonae(o); continue; } if (!ban && (o.deun || o.g == null || o != mol && o != rcO && o.g.V.sqrMagnitude < 9)) continue;      // 몰고 가는 공이랑 빠른 공만 두 배로 자주
            if (o.deun == me) { var t = me.transform; var p = t.InverseTransformPoint(o.t.position); var q = Quaternion.Inverse(t.rotation) * o.t.rotation; if (o.dl != null) { if (!o.dl.rok) continue; p = o.dl.rp; q = o.dl.rq; } Jeonseon.Bonae(24, w => { w.Write(m.id); w.Write(m.beon); w.Write(true); w.Sseu(p); w.Sseu(q); }); continue; } if (o.deun || o.g == null || !o.g.b) continue;
            if (m.jansu != na && o.jabT <= 0 && RcJu(m) < 0) { var j = NamB(m.jansu); float d = Ground(o.g.P - me.transform.position).magnitude; if (!j && cheot || d < .42f && o.g.V.magnitude > .15f && (!j || Ground(o.g.P - j.transform.position).magnitude > d + .3f)) { MulGajim(m); o.jabT = .7f; } } if (m.jansu != na) continue;
            bool gan = o.g.meom < .25f; if (!gan && o.meotT > 2) continue; o.meotT = gan ? 0 : o.meotT + 1; if (o.g.rc != null) { RcBonae(o); continue; } var v = gan ? o.g.V : Vector3.zero; m.p = o.g.P; m.q = o.g.b.rotation; Jeonseon.Bonae(24, w => { w.Write(m.id); w.Write(m.beon); w.Write(false); w.Sseu(m.p); w.Sseu(m.q); w.Sseu(v); w.Write(o.g.hwi); w.Write(o.g.ddeu); });
        }
    }
    // 남이 든 것. 그 사람 화면에서 든 자리 그대로
    void MulNamDeum(Gong1 o, float dt) { if (o.dl != null && o.namP.HasValue) return; /* 손뼈에 붙는 것은 DeulKkeut가 */ var b = o.deun; var t = b.transform; var to = o.namP.HasValue ? t.TransformPoint(o.namP.Value) : SimDa(o.m.k) ? SimJari(b) : DnSonjari(b, Du(o)); var q = o.namP.HasValue ? t.rotation * o.namQ : t.rotation; float u = 1 - Mathf.Exp(-22 * dt); o.t.position = (o.t.position - to).sqrMagnitude > 1 ? to : Vector3.Lerp(o.t.position, to, u); o.t.rotation = Quaternion.Slerp(o.t.rotation, q, u); }
}
#endif
