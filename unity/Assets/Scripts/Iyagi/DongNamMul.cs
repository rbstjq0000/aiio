#if EOL
using System.IO;
using UnityEngine;
using Mul = DongSesang.Mul;

// 동네 바닥에 있는 물건을 여럿이 똑같이 보게 하는 데. 마지막에 만진 사람 컴퓨터가 굴리고(jansu), 나머지는 그걸 따라감
// 편지: 20 물건 하나 통째로, 21 없어짐, 22 집음, 23 놓음(던지기, 차기, 굴리기도), 24 지금 자리, 31 말, 32 툭 침, 33 머리 위 이모티콘
public partial class Iyagi
{
    static int NamNum(string s) => s == "나" ? Jeonseon.Na : s != null && s.StartsWith("손님") ? int.Parse(s.Substring(2)) : -1; static string NamI(int id) => id < 0 ? "" : id == Jeonseon.Na ? "나" : "손님" + id;
    static Mul MulOf(int id) => se?.mul.Find(q => q.id == id); static bool MulBo_ => dong && Jeonseon.Itda && Jeonseon.Saram.Count > 0;
    static void MulGeolgi()
    {
        Jeonseon.Deutgi[20] = (from, r) => { if (se == null) return; int id = r.ReadInt32(), k = r.ReadInt32(); var m = MulOf(id); if (m == null) { m = new Mul { id = id, k = k }; se.mul.Add(m); } m.jangso = r.ReadString(); m.p = r.V3(); m.q = r.Qt(); m.juin = NamI(r.ReadSByte()); int d = r.ReadSByte(); m.jansu = r.ReadSByte(); if (d != Jeonseon.Na) m.deun = NamI(d); one?.MulMat(m); };
        Jeonseon.Deutgi[21] = (from, r) => MulEops(r.ReadInt32());
        Jeonseon.Deutgi[22] = (from, r) => { var m = MulOf(r.ReadInt32()); if (m == null || m.deun == "나" && from > Jeonseon.Na) return; m.deun = NamI(from); m.jansu = from; one?.MulMat(m); };      // 둘이 한꺼번에 집으면 번호 작은 쪽이 가짐
        Jeonseon.Deutgi[23] = (from, r) => { var m = MulOf(r.ReadInt32()); var p = r.V3(); var q = r.Qt(); var v = r.V3(); float him = r.ReadSingle(); bool nal = r.ReadBoolean(); if (m == null || m.deun == "나") return; m.deun = ""; m.jansu = from; m.p = p; m.q = q; one?.MulNoham(m, from, v, him, nal); };
        Jeonseon.Deutgi[24] = (from, r) => { var m = MulOf(r.ReadInt32()); bool deul = r.ReadBoolean(); var p = r.V3(); var q = r.Qt(); var v = deul ? default : r.V3(); if (m == null || m.deun == "나") return; m.jansu = from; if (!deul) { m.p = p; m.q = q; } one?.MulJari(m, deul, p, q, v); };
        Jeonseon.Deutgi[31] = (from, r) => { var s = r.ReadString(); int kind = r.ReadByte(); var b = NamB(from); if (b && one) one.DnMalhae(b, s, kind); };
        Jeonseon.Deutgi[33] = (from, r) => { int i = r.ReadByte(); var b = NamB(from); if (b && one && i < GamI.Length) { GamTteu.Tteu(one.ui.root, b, GamI[i], GamSaek[i], i == 7 ? 4 : 2.6f); Sfx.Play(b.ear, "pop", .22f, 1.25f); } };
        Jeonseon.Wasseo += id => { if (Jeonseon.Bang && se != null) foreach (var m in se.mul) MulDa(m, id); }; Jeonseon.Gasseo += id => MulJuinGam("손님" + id); Jeonseon.Kkeunkim += () => MulJuinGam("손님");
    }
    // 나간 사람 것은 그 사람 주머니로 돌아간 셈이라 여기서는 없앰
    static void MulJuinGam(string s) { if (se == null) return; foreach (var m in se.mul.FindAll(q => q.juin.StartsWith(s))) MulEops(m.id); foreach (var m in se.mul) if (m.deun.StartsWith(s)) m.deun = ""; }
    static void MulDa(Mul m, int to = -1) { if (MulBo_) Jeonseon.Bonae(20, w => { w.Write(m.id); w.Write(m.k); w.Write(m.jangso); w.Sseu(m.p); w.Sseu(m.q); w.Write((sbyte)NamNum(m.juin)); w.Write((sbyte)NamNum(m.deun)); w.Write((sbyte)m.jansu); }, to); }
    static void MulEops(int id) { var m = MulOf(id); if (m == null) return; se.mul.Remove(m); if (one) one.MulChiwo(one.gongDa.Find(q => q.m == m)); }
    void MulChiwo(Gong1 o) { if (o == null) return; if (o == sonGong) { sonGong = null; foreach (var g in me.folk.grip) g.w = 0; } if (dnBo == o) { dnBo = null; boy.cam.shooting = false; } if (o.g != null && gpan != null) gpan.Ppaegi(o.g); gongDa.Remove(o); if (o.t) Destroy(o.t.gameObject); }

    // 표에 적힌 대로 눈앞을 맞춤
    void MulMat(Mul m)
    {
        var o = gongDa.Find(q => q.m == m); if (namYeogi == "" || m.jangso != namYeogi || gpan == null) { MulChiwo(o); return; } if (o == null) { DnNoki(m); return; } if (m.deun == "") return; var b = m.deun == "나" ? me : NamB(NamNum(m.deun)); if (b && o.deun != b) { DnDeum(b, o); o.namP = null; }
    }
    void MulNoham(Mul m, int from, Vector3 v, float him, bool nal)
    {
        var o = gongDa.Find(q => q.m == m); if (o == null) { MulMat(m); return; } var b = NamB(from); bool deun = o.deun; o.deun = null; o.chan = b; o.chaT = 0; o.nal = nal; o.ga = false; if (o.g != null) gpan.Ppaegi(o.g); o.g = gpan.Neoki(m.id, m.k, m.p, v, m.q, o.t); o.g.him = him; if (b) gpan.Tong(o.g, b.transform); if (!deun && v.magnitude > 2) Sfx.Play(o.ear, m.k == -2 ? "sabak" : Du(o) ? "teok" : "tok", .35f + .03f * v.magnitude, 1);
    }
    void MulJari(Mul m, bool deul, Vector3 p, Quaternion q, Vector3 v)
    {
        var o = gongDa.Find(x => x.m == m); if (o == null) return; if (deul) { o.namP = p; o.namQ = q; return; } if (o.g == null || o.deun || !o.g.b) return; var d = p - o.g.b.position; float far = d.magnitude; if (far > .8f || v.sqrMagnitude < .0004f && far > .03f && o.g.meom > .3f) { o.g.b.position = p; o.g.b.rotation = q; } else if (far > .01f) o.g.b.position += d * .3f; if (v.sqrMagnitude > .0004f || far > .03f) o.g.V = v; o.g.b.rotation = Quaternion.Slerp(o.g.b.rotation, q, .35f);
    }
    void MulNota(Gong1 o) { if (!MulBo_ || o.g == null) return; o.m.jansu = Jeonseon.Na; o.m.p = o.g.b.position; o.m.q = o.g.b.rotation; Jeonseon.Bonae(23, w => { w.Write(o.m.id); w.Sseu(o.m.p); w.Sseu(o.m.q); w.Sseu(o.g.V); w.Write(o.g.him); w.Write(o.nal); }); }
    void MulJip(Gong1 o) { o.m.deun = "나"; o.m.jansu = Mathf.Max(0, Jeonseon.Na); if (MulBo_) Jeonseon.Bonae(22, w => w.Write(o.m.id)); }

    float mulT; void MulGori(float dt)
    {
        if (!MulBo_ || namYeogi == "" || (mulT -= dt) > 0) return; mulT = 1 / 14f; int na = Jeonseon.Na; bool cheot = true; foreach (var n in nam.Values) if (n.b && n.id < na) cheot = false;
        foreach (var o in gongDa)
        {
            var m = o.m; if (o.deun == me) { var t = me.transform; var p = t.InverseTransformPoint(o.t.position); var q = Quaternion.Inverse(t.rotation) * o.t.rotation; Jeonseon.Bonae(24, w => { w.Write(m.id); w.Write(true); w.Sseu(p); w.Sseu(q); }); continue; } if (o.deun || o.g == null || !o.g.b) continue;
            o.jabT -= mulT; if (m.jansu != na && o.jabT <= 0) { var j = NamB(m.jansu); float d = Ground(o.g.P - me.transform.position).magnitude; if (!j && cheot || d < .42f && o.g.V.magnitude > .15f && (!j || Ground(o.g.P - j.transform.position).magnitude > d + .3f)) { m.jansu = na; o.jabT = .7f; } } if (m.jansu != na) continue;
            bool gan = o.g.meom < .25f; if (!gan && o.meotT > 2) continue; o.meotT = gan ? 0 : o.meotT + 1; var v = gan ? o.g.V : Vector3.zero; m.p = o.g.P; m.q = o.g.b.rotation; Jeonseon.Bonae(24, w => { w.Write(m.id); w.Write(false); w.Sseu(m.p); w.Sseu(m.q); w.Sseu(v); });
        }
    }
    // 남이 든 것. 그 사람 화면에서 든 자리 그대로
    void MulNamDeum(Gong1 o, float dt) { var b = o.deun; var t = b.transform; var to = o.namP.HasValue ? t.TransformPoint(o.namP.Value) : SimDa(o.m.k) ? SimJari(b) : DnSonjari(b, Du(o)); var q = o.namP.HasValue ? t.rotation * o.namQ : t.rotation; float u = 1 - Mathf.Exp(-22 * dt); o.t.position = (o.t.position - to).sqrMagnitude > 1 ? to : Vector3.Lerp(o.t.position, to, u); o.t.rotation = Quaternion.Slerp(o.t.rotation, q, u); }
}
#endif
