#if EOL
using System.Collections;
using UnityEngine;

// 문방구 종이 뽑기판을 다 같이 뜯기. 판은 방장이 깔고, 누가 뜯으면 모두한테서 그 자리가 뜯겨 나감. 높은 등수가 나오면 다들 앎
// 편지 75: 0 판 통째로(씨앗, 뜯은 자리), 1 방금 뜯은 자리랑 등수
public partial class Iyagi
{
    static void PpopBonae(int to = -1) { if (Ppopgi.Gone == null || Ppopgi.Ssiat < 0) return; Jeonseon.Bonae(75, w => { w.Write((byte)0); w.Write(Ppopgi.Ssiat); var g = Ppopgi.Gone; for (int i = 0; i < 100; i++) w.Write(g[i]); }, to); }
    static void PpopGeolgi()
    {
        Jeonseon.Wasseo += id => { if (Jeonseon.Bang) PpopBonae(id); }; Jeonseon.Jangdoem += () => PpopBonae();
        Jeonseon.Deutgi[75] = (from, r) =>
        {
            if (r.ReadByte() == 0) { int s = r.ReadInt32(); var g = new bool[100]; for (int i = 0; i < 100; i++) g[i] = r.ReadBoolean(); if (from == Jeonseon.Jang) Ppopgi.Kkalgi(s, g); return; }
            int a = r.ReadByte(), d = r.ReadByte(); Ppopgi.Namtteut(a); if (d < 5 && one) one.PpopAl(from, d);
        };
    }
    static void PpopSaero() { Ppopgi.Biugi(); Ppopgi.gachi = true; Ppopgi.jangin = () => HaruJang; Ppopgi.saepan = () => PpopBonae(); Ppopgi.bonae = (i, w) => Jeonseon.Bonae(75, q => { q.Write((byte)1); q.Write((byte)i); q.Write((byte)w); }); }
    static void PpopKkeum() { Ppopgi.Biugi(); Ppopgi.gachi = false; Ppopgi.saepan = null; Ppopgi.bonae = null; }
    // 옆에서 높은 등수를 뽑으면 본 애들이 다 돌아봄
    void PpopAl(int nu, int w)
    {
        var b = NamB(nu); if (!b || !me || Ground(b.transform.position - me.transform.position).magnitude > 9) return; var s = w == 0 ? "나 1등 뽑았다!" : $"와 {w + 1}등!"; b.Say(s, .22f); ui.Tell(b.head, s, 3, Read(s) + .8f, ""); Sfx.Play(boy.ear, "yay", w == 0 ? .7f : .4f);
        if (!free || dnGo) return; NamEol(3, 1.6f); me.Look(b); var m = Malssi.Get("나", "남이뽑음", "Dongne"); StartCoroutine(After(1.3f, () => { if (me && free && !dnGo) DnMalhae(me, m); }));
    }
    // 시험(dongS=jongi). 창마다 차례로 두 장씩. 첫 장 등수는 dongW로 정함. 다 뜯은 다음 창끼리 판이 같은지 적음
    IEnumerator JongiSiheom()
    {
        yield return new WaitForSeconds(2.5f); Meok.robot = true; Purse.memo = true; var q = Nol<Ppopgi>(); if (!q) { Note("뽑기판 없음"); yield break; } int na = Mathf.Max(0, Jeonseon.Na); if (Purse.Won < 1000) Purse.Money(1000); string Pan() { int h = 0, n = 0; for (int i = 0; i < 100; i++) if (Ppopgi.Gone[i]) { n++; h = h * 31 + i; } return $"판 {Ppopgi.Ssiat} 뜯긴 것 {n} 맞추기 {h}"; }
        Note("처음 " + Pan()); { var w = q.transform.position + q.transform.forward * 1.1f + q.transform.right * (na * .9f - .4f); w.y = Here_; me.Put(w, Yaw_(-q.transform.forward)); boy.cam.yaw = Yaw_(-q.transform.forward); boy.cam.Jump(); } if (na == 0) { var c = q.transform.position; var f = q.transform.forward; var r = q.transform.right; eye.Fix(c + f * 2.3f - r * .25f + Vector3.up * .55f, c + Vector3.up * .55f, 50); yield return new WaitForSeconds(.9f); eye.Free(Yaw_(-f)); } yield return new WaitForSeconds(na * 15); Ppopgi.aim = na == 0 ? (int.TryParse(dongW, out int a) ? a : 0) : -1; dnGo = true; yield return boy.Run(q); dnGo = false; Note($"나온 것{Ppopgi.nawa} 돈 {Purse.Won} {Pan()} 걷기 {free}"); yield return new WaitForSeconds(Mathf.Max(1, 34 - na * 15)); Note("끝 " + Pan());
    }
    // 거의 다 뜯긴 판은 아무도 안 뜯은 지 좀 되면 아저씨가 새것으로 바꿔 걺
    void PpopT() { if (HaruJang && Ppopgi.Dadoen && Time.time - Ppopgi.machim > 20) { Ppopgi.machim = Time.time; Ppopgi.Saepan(); } }
}
#endif
