#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 놀이터 그네랑 뺑뺑이를 다 같이. 그네는 탄 애가, 뺑뺑이는 마지막에 민 애가 임자라서 그쪽 셈을 따라감. 친구가 탄 그네는 뒤에서 밀어 줄 수 있음
// 편지 80: 0 그네(번호, 때, 흔들린 것, 꼬인 것, 어느 쪽 보나), 1 그네에서 내림, 2 뺑뺑이(번호, 때, 돈 각도, 빠르기, 미는 중), 3 그네 밀어 줌
public partial class Iyagi
{
    class GiJ { public float t, th, om, tw, twV; } class GiB { public float t, yaw, w; }
    static readonly List<GiJ>[] giG = { new List<GiJ>(), new List<GiJ>(), new List<GiJ>(), new List<GiJ>() }; static readonly GiB[] giB = { new GiB(), new GiB(), new GiB(), new GiB() }; static readonly bool[] giTa = new bool[4]; float giSi, giMi;
    static float GiTtae(int from, float si) => nam.TryGetValue(from, out var n) && n.m ? n.m.Ttae(si) : Time.realtimeSinceStartup;
    static void GiGeolgi()
    {
        Jeonseon.Deutgi[80] = (from, r) =>
        {
            byte k = r.ReadByte(); int i = r.ReadByte(); if (!one || one.scene != "Danji" || !NamB(from)) return; if (k == 2)
            {
                float si = r.ReadSingle(), yaw = r.ReadSingle(), w = r.ReadSingle(); bool mi = r.ReadBoolean(); if (i >= Gigu.baengs.Count) return; var b = Gigu.baengs[i]; if (b.by && from > Jeonseon.Na) return; if (b.juin == Jeonseon.Na && !mi) return; b.juin = from; b.namMil = mi; giB[i].t = GiTtae(from, si); giB[i].yaw = yaw; giB[i].w = w; b.w = w; return;
            }
            if (i >= Gigu.geunes.Count) return; var g = Gigu.geunes[i]; if (k == 3) { float v = r.ReadSingle(); if (me && me.tt && g.who == me.tt) { g.om += v; one.giMilT = 1; } return; }
            float s = r.ReadSingle(); var j = new GiJ { t = GiTtae(from, s), th = r.ReadSingle(), om = r.ReadSingle(), tw = r.ReadSingle(), twV = r.ReadSingle() }; if (k == 1) { if (g.nam != from) return; g.nam = -1; g.th = j.th; g.om = j.om; g.tw = j.tw; g.twV = j.twV; giG[i].Clear(); return; }
            byte f = r.ReadByte(); if (me && me.tt && g.who == me.tt) { if (from > Jeonseon.Na) return; me.tt.Naeri(Vector3.back * .4f, true); }      // 둘이 한꺼번에 앉으면 번호 작은 쪽
            if (g.nam != from) giG[i].Clear(); g.nam = from; g.namS = (f & 1) > 0 ? 1 : -1; g.namMot = (f & 2) > 0; giG[i].Add(j); if (giG[i].Count > 12) giG[i].RemoveAt(0);
        };
    }
    float giMilT;
    void GiT(float dt)
    {
        if (scene != "Danji" || !MulBo_ || !me) return; float now = Time.realtimeSinceStartup; bool bo = (giSi -= dt) <= 0; if (bo) giSi = .05f; giMi -= dt;
        for (int i = 0; i < Gigu.geunes.Count && i < 4; i++)
        {
            var g = Gigu.geunes[i]; bool na = me.tt && g.who == me.tt; int i_ = i; if (na) { giTa[i] = true; g.nam = -1; if (bo) { var q = me.tt.tam as Ttwigi.TamGeune; var e = me.tt.tam as Ttwigi.TamEop; byte f = (byte)(((q?.s ?? e?.s ?? 1) > 0 ? 1 : 0) | (q == null || q.Dol || g.duo ? 2 : 0)); Jeonseon.Bonae(80, w => { w.Write((byte)0); w.Write((byte)i_); w.Write(now); w.Write(g.th); w.Write(g.om); w.Write(g.tw); w.Write(g.twV); w.Write(f); }); } }
            else if (giTa[i]) { giTa[i] = false; Jeonseon.Bonae(80, w => { w.Write((byte)1); w.Write((byte)i_); w.Write(now); w.Write(g.th); w.Write(g.om); w.Write(g.tw); w.Write(g.twV); }); }
            if (g.nam < 0) { g.namMil = 0; continue; } var l = giG[i]; if (!NamB(g.nam) || l.Count > 0 && now - l[l.Count - 1].t > 2) { g.nam = -1; l.Clear(); continue; }
            if (g.namMil != 0 && giMi <= 0) { giMi = .08f; float v = g.namMil; g.namMil = 0; Jeonseon.Bonae(80, w => { w.Write((byte)3); w.Write((byte)i_); w.Write(v); }, g.nam); }
            float t = now - NamMom.Neut; while (l.Count > 2 && l[1].t <= t) l.RemoveAt(0); if (l.Count == 0) continue; var a = l[0]; var c = l.Count > 1 ? l[1] : a; float u = c == a ? 0 : Mathf.Clamp01((t - a.t) / Mathf.Max(.001f, c.t - a.t)); g.th = Mathf.Lerp(a.th, c.th, u); g.om = Mathf.Lerp(a.om, c.om, u); g.tw = Mathf.Lerp(a.tw, c.tw, u); g.twV = a.twV; g.Nota();
        }
        for (int i = 0; i < Gigu.baengs.Count && i < 4; i++)
        {
            var b = Gigu.baengs[i]; int i_ = i; bool mi = me.tt && b.by == me.tt; if (mi) { b.juin = Jeonseon.Na; b.namMil = false; } if (b.juin == Jeonseon.Na) { if (bo && (b.w != 0 || mi)) Jeonseon.Bonae(80, w => { w.Write((byte)2); w.Write((byte)i_); w.Write(now); w.Write(b.Yaw); w.Write(b.w); w.Write(mi); }); continue; }
            if (b.juin < 0) continue; var q = giB[i]; if (now - q.t > 1.2f) { b.juin = -1; b.namMil = false; continue; } bool ta = me.tt && b.on.Contains(me.tt); float yaw = q.yaw + q.w * Mathf.Rad2Deg * (now - (ta ? 0 : NamMom.Neut) - q.t), d = Mathf.DeltaAngle(b.Yaw, yaw); b.dol.Rotate(0, d * (1 - Mathf.Exp(-9 * dt)), 0, Space.World);
        }
    }
#if MAKCHA_TEST
    // 시험(dongS=gi, Nol). 방장이 그네를 타고 손님이 뒤에서 밀어 줌. 다음은 방장이 뺑뺑이를 돌리고 손님이 올라탐
    IEnumerator GiSiheom()
    {
        yield return new WaitForSeconds(2.5f); bool na = Jeonseon.Na == 0; if (!Jikjeop) DnBom(true); dnGo = true; yield return null; var g = Gigu.geunes[1]; var ba = new Vector3(g.at.x, Here_, g.at.z); boy.cam.yaw = 250; if (na) { me.Put(ba + Vector3.back * .12f, 0); yield return null; me.tt.Ta(new Ttwigi.TamGeune { g = g }); } else if (Jeonseon.Na == 1) { me.Put(ba + Vector3.back * 1.5f + Vector3.right * 1.2f, 0); for (float t = 0; t < 4 && g.nam < 0; t += Time.deltaTime) yield return null; Note($"친구가 탄 그네 {g.nam} 쪽 {g.namS}"); me.Put(ba + Vector3.back * .8f, 0); yield return new WaitForSeconds(.3f); me.tt.Ta(new Ttwigi.TamDeung { g = g }); } boy.cam.Jump();
        for (int i = 0; i < 12; i++) { yield return new WaitForSeconds(1); Note($"그네 {g.th:0.00} 크기 {g.Amp:0.00} 친구 {g.nam} 밂 {(g.mil ? 1 : 0)} 손님 앉은 자리랑 그네 {(NamB(0) && !na ? (NamB(0).transform.position - g.Seat).magnitude : 0):0.00}"); }
        if (me.tt.tam != null) me.tt.Naeri(Vector3.zero, true); yield return new WaitForSeconds(1.5f); Note($"내린 다음 친구 {g.nam}"); var b = Gigu.baengs[0]; var bb = new Vector3(b.at.x, Here_, b.at.z); if (na) { me.Put(bb + Vector3.back * 1.45f, 0); yield return null; me.tt.bot = () => (Vector2.up, true, false, false); me.tt.Ta(new Ttwigi.TamMilgi { b = b }); } else { me.Put(bb + Quaternion.Euler(0, 120 * Jeonseon.Na, 0) * Vector3.back * 1.45f, 0); yield return new WaitForSeconds(2); me.tt.Ta(new Ttwigi.TamTagi { b = b }); }
        boy.cam.Jump(); for (int i = 0; i < 10; i++) { yield return new WaitForSeconds(1); Note($"뺑뺑이 각도 {b.Yaw:0} 빠르기 {b.w:0.0} 임자 {b.juin} 미는 중 {b.namMil}"); } me.tt.bot = null; if (me.tt.tam != null) me.tt.Naeri(Vector3.zero, true); dnGo = false; Note("기구 끝");
    }
#endif
}
#endif
