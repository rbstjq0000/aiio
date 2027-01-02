#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 사람끼리 모여서 걸고 놀기. "붙어라"를 외치면 딴 사람 화면에 뜨고, E로 붙으면 둘 다 거는 창(GeolPan)이 열림. 각자 걸고 둘 다 준비하면 시작. 이긴 쪽이 다 가져감
// 편지: 40 외침(그만두기도), 41 붙을래, 42 그래 아니면 안 돼, 43 내가 건 것, 44 시작, 45 그만. 놀이 안에서 오가는 것은 60(Ddak의 DdakNam)
public partial class Iyagi
{
    static readonly Dictionary<int, int> namOechim = new Dictionary<int, int>(); static int namButeo = -1, namDae = -1, geolSsi, geolP1, geolP2, geolDap, bakkuNu = -1, bakkuDap; static float bakkuT; static bool namOkay, namDap, geolKkeut; static GeolMok geolNe = new GeolMok();      // namOechim 누가 몇 번 자리에서 외치는 중, namDae 지금 마주한 사람
    static void GeolGeolgi()
    {
        Jeonseon.Deutgi[40] = (from, r) => { int j = r.ReadSByte(); namJari.Remove(from); if (j < 0) namOechim.Remove(from); else namOechim[from] = j; if (j <= -10) namJari[from] = -10 - j; };      // -10보다 작으면 그 자리에 마주 앉음
        Jeonseon.Deutgi[41] = (from, r) => { bool ok = namButeo == -1 && one && one.dnMoim != null && one.dnMoim.na && one.dnMoim.dae == me; if (ok) namButeo = from; Jeonseon.Bonae(42, w => w.Write(ok), from); };
        Jeonseon.Deutgi[42] = (from, r) => { namOkay = r.ReadBoolean(); namDap = true; };
        Jeonseon.Deutgi[43] = (from, r) => { if (from == namDae) geolNe = GeolMok.Ilgi(r); }; Jeonseon.Deutgi[44] = (from, r) => { if (from == namDae) { geolSsi = r.ReadInt32(); geolP1 = r.ReadInt32(); geolP2 = r.ReadInt32(); } }; Jeonseon.Deutgi[39] = (from, r) => { if (from == namDae) geolDap = r.ReadBoolean() ? 1 : -1; };
        Jeonseon.Deutgi[46] = (from, r) => { bool on = r.ReadBoolean(); if (on) { bakkuNu = from; bakkuT = 9; var b = NamB(from); if (b && one) { Sfx.Play(one.boy.ear, "tok", .35f, 1.3f); if (one.free && !one.dnGo) me.Look(b); } } else if (bakkuNu == from) bakkuT = 0; }; Jeonseon.Deutgi[47] = (from, r) => { if (from == namDae) bakkuDap = r.ReadBoolean() ? 1 : -1; }; Jeonseon.Deutgi[45] = (from, r) => { if (from == namDae) geolKkeut = true; };
        Jeonseon.Deutgi[60] = (from, r) => { if (Ddak.nam != null && from == Ddak.nam.foe) Ddak.nam.Bada(r); else if (Duel.nam != null && from == Duel.nam.foe) Duel.nam.Bada(r); }; NamPan.bonae = (to, f) => Jeonseon.Bonae(60, f, to);
        void Gam(int id) { namOechim.Remove(id); namJari.Remove(id); if (id == namDae) geolKkeut = true; if (Ddak.nam != null && Ddak.nam.foe == id) Ddak.nam.gatda = true; if (Duel.nam != null && Duel.nam.foe == id) Duel.nam.gatda = true; } Jeonseon.Gasseo += Gam; Jeonseon.Kkeunkim += () => { namOechim.Clear(); namJari.Clear(); geolKkeut = true; if (Ddak.nam != null) Ddak.nam.gatda = true; if (Duel.nam != null) Duel.nam.gatda = true; };
    }
    static bool NamDoe(Nori1 x) => x != null && x.cls is "Ddak" or "Hak" or "Jiu" or "Omok" or "Alkka" or "Chuk" or "Paeng" or "Gomu";      // 사람끼리 되는 놀이

    // ── 내가 외침 ── 누가 붙을 때까지 엄지를 내밀고 있음
    IEnumerator NamOechim(Jari j)
    {
        if (dnMoim != null) yield break; TteNaga(); if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); var m = dnMoim = new Moim { j = j, x = j.x, dae = me, na = true }; namButeo = -1; me.Turn(boy.cam.yaw + 108); yield return new WaitForSeconds(.2f);
        int ji = moimJari.IndexOf(j); void Oe() => Jeonseon.Bonae(40, w => w.Write((sbyte)ji)); DnMalhae(me, Malssi.Neo(Malssi.Get("나", "붙어라", "Dongne"), j.x.name), 3); Oe(); yield return DnEomjiNaem(me, m, 0); float oeT = 0, malT_ = 0; bool geuman = false;
        while (dong && namButeo < 0) { DnDanda(m); boy.talk.Hint("E", "그만두기"); if (Pad.Use && !bot) { geuman = true; break; } if ((oeT += Time.deltaTime) > 2) { oeT = 0; Oe(); } if ((malT_ += Time.deltaTime) > 14) { malT_ = 0; DnMalhae(me, Malssi.Neo(Malssi.Get("나", "붙어라", "Dongne"), j.x.name), 3); } yield return null; }
        boy?.talk.Hint(); Jeonseon.Bonae(40, w => w.Write((sbyte)(geuman || !dong ? -1 : -10 - ji))); int foe = namButeo; if (!geuman) { namButeo = -2; GeolJunbi(foe); float gan = 0; for (float t = 0; t < 6 && !geolKkeut && gan < .6f; t += Time.deltaTime) { DnDanda(m); var b = NamB(foe); if (b) { me.Look(b); if (Ground(b.transform.position - me.transform.position).magnitude < .85f) gan += Time.deltaTime; } yield return null; } }
        Momjit.Eomji_(me, 0, 0); Son1(me, 0, Rest_(me, 0), 0); dnMoim = null; if (!geuman) { yield return Geolgi(foe, j, true); Jeonseon.Bonae(40, w => w.Write((sbyte)-1)); } namButeo = -1; if (boy) { Free(); dnGo = false; }
    }
    static void GeolJunbi(int foe) { namDae = foe; geolNe = new GeolMok(); geolSsi = 0; geolKkeut = false; }

    // ── 남이 외치는 데 붙음 ── 뭘 눌렀으면 true
    bool NamMoimE(Vector3 p)
    {
        foreach (var q in namOechim) { var b = NamB(q.Key); if (!b || q.Value >= moimJari.Count || GuBappa(moimJari[q.Value])) continue; var j = moimJari[q.Value]; if (Ground(b.transform.position - p).magnitude > 2) { boy.talk.Pyo(b.transform.position + Vector3.up * 1.75f, j.x != null ? j.x.name : ""); continue; } dnWi = true; boy.talk.Mark(b.transform.position + Vector3.up * 1.62f, "E", (j.x != null ? j.x.name : "") + " 붙기"); if (!Pad.Use && !namBut) return false; namBut = false; StartCoroutine(NamButgi(q.Key, j)); return true; } return false;
    }
    bool namBut;
    IEnumerator NamButgi(int dae, Jari j)
    {
        TteNaga();         if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); GeolJunbi(dae); namDap = namOkay = false; Jeonseon.Bonae(41, null, dae); for (float t = 0; t < 3 && !namDap; t += Time.deltaTime) yield return null; var b = NamB(dae); if (!namOkay || !b) { namDae = -1; Free(); dnGo = false; yield break; }
        var m = new Moim { j = j, x = j.x, dae = b }; var d = Nae(b, .10f, 0, .30f) + b.transform.forward * .34f; d.y = me.transform.position.y; if (!Gil.Open(d)) d = Gil.Near(d); me.Go(d, Yaw_(Ground(b.transform.position - d))); for (float t = 0; t < 3 && me.Going; t += Time.deltaTime) yield return null; me.Halt(); me.Look(b); Momjit.Eomji_(me, 0, 1); var p0 = Rest_(me, 0); DnMalhae(me, Malssi.Get("나", "붙음", "Dongne")); yield return Over_(.3f, u => { if (b) Son1(me, 0, Vector3.Lerp(p0, DnEomjiJari(m, 1), Ease_(u)), Mathf.Clamp01(u * 2)); }); Sfx.Play(boy.ear, "tok", .3f, 1.2f); for (float t = 0; t < .5f && b; t += Time.deltaTime) { Son1(me, 0, DnEomjiJari(m, 1), 1); yield return null; }
        Momjit.Eomji_(me, 0, 0); Son1(me, 0, Rest_(me, 0), 0); yield return Geolgi(dae, j, false); if (boy) { Free(); dnGo = false; }
    }

    // ── 걸고 놀기 ──
    IEnumerator Geolgi(int foe, Jari j, bool jang) { namNoli = NamB(foe); yield return Anjeon.Hae(Geolgi_(foe, j, jang)); NamNoliKkeut(); namDae = -1; }
    IEnumerator Geolgi_(int foe, Jari j, bool jang)
    {
        var b = NamB(foe); if (!b || geolKkeut) yield break; if (GuMeonjeo(j, jang ? NaB : foe)) { Jeonseon.Bonae(45, null, foe); yield break; } me.Look(b); var pan = GeolPan.Yeolgi(boy, j.x.name, ui.root); int bo = -1; float bot_ = 0; int ssi = 0;
        while (true)
        {
            yield return null; if (!boy) { pan.Datgi(); yield break; } int r = pan.Haru(Time.deltaTime, geolNe); if (bot) GeolBot(pan, bot_ += Time.deltaTime); if (pan.nae.beon != bo) { bo = pan.nae.beon; Jeonseon.Bonae(43, pan.nae.Sseugi, foe); } if (r == -1 || geolKkeut) { if (!geolKkeut) Jeonseon.Bonae(45, null, foe); pan.Datgi(); Sfx.Play(boy.ear, "rustle", .3f, .9f); namDae = -1; yield break; }
            if (jang && GeolDa(pan)) { ssi = Random.Range(1, 1 << 30); yield return GeolSijak(pan, foe, ssi); if (geolDap > 0) break; } if (!jang && GeolBada(pan, foe)) { ssi = geolSsi; break; }
        }
        // 건 것은 주머니에서 먼저 나감. 하다 나가면 못 돌려받음
        var na = pan.nae; var ne = geolNe; na.Jumeoni(-1); DnJeojang(); Note($"건 것 나 {na} / 친구 {ne}"); yield return new WaitForSeconds(.7f); pan.Datgi(); int hp = haruPan; if (!b || geolKkeut) { na.Jumeoni(1); DnJeojang(); yield break; } float cy = boy.cam.yaw; var nm = b.GetComponent<NamMom>(); nm.Nolgi(true); dnNolda = true; string who = b.who;
        bool dk = j.d is Ddak { rubber: false }; int sun = (ssi & 1) == (jang ? 0 : 1) ? 0 : 1; if (dk) Ddak.nam = new Ddak.DdakNam { foe = foe, ssi = ssi, geoul = !jang, sun = sun }; else Duel.nam = new NamPan { foe = foe, ssi = ssi, geoul = !jang, sun = sun }; var st = GuStage(j);
        if (!jang) NamBonaeM.bakkum = q => { var p = st.InverseTransformPoint(q.position); p.x = -p.x; if (!dk) p.z = -p.z; else p.x -= 2 * ((Ddak)j.d).SonX(); return new Pose(st.TransformPoint(p), Quaternion.Euler(0, dk ? 2 * st.eulerAngles.y - q.rotation.eulerAngles.y : q.rotation.eulerAngles.y + 180, 0)); };      // 딱지는 좌우로 뒤집고, 나머지는 반 바퀴 돌림
        if (jang) GuSijak(j, foe); yield return dk ? Ddakji(who) : Nol_(j.d, who); GuKkeut(N("이김") > 0 ? 0 : N("비김") > 0 || (dk ? Ddak.nam?.nagam : Duel.nam?.nagam) == true ? -1 : 1); var dn = Ddak.nam; var dp = Duel.nam; if (N("이김") == 0 && (dk ? dn.nagam : dp.nagam)) { Jeonseon.Bonae(60, w => w.Write((byte)9), foe); for (float t = 0; t < 1 && !(dk ? dn.gatda : dp.gatda); t += Time.unscaledDeltaTime) yield return null; } Ddak.nam = null;      // 둘이 같이 그만뒀나 잠깐 봄
        Duel.nam = null; NamBonaeM.bakkum = null; dnNolda = false; bool nagam = N("이김") == 0 && (dk ? dn.nagam : dp.nagam); if (nm) nm.Nolgi(false); bool gat = hp == haruPan, igim = N("이김") > 0 && Jeonseon.Itda && gat, bigim = !igim && (N("비김") > 0 || !Jeonseon.Itda || nagam && (dk ? dn.gatda : dp.gatda));
        if (igim) { haruIgim++; na.Jumeoni(1); ne.Jumeoni(1); GaepDwae(ne.don); } else if (bigim && gat) na.Jumeoni(1);      // 비겼으면 제 것만 도로. 그새 새 판이 됐으면(haruPan) 지난 판 것은 없던 일
        DnJeojang(); Note($"{(igim ? "땀" : "잃음")}{(nagam ? " 나감" : "")}{((dk ? dn.gatda : dp.gatda) ? " 상대 나감" : "")} 돈 {Purse.Won} 맞춤 {(dk ? dn.eogeut : dp.eogeut)}"); black = false; if (!boy) yield break; me.transform.rotation = Quaternion.Euler(0, cy, 0); boy.cam.yaw = cy; boy.cam.Jump(); Lock(); if ((!na.Bin || !ne.Bin) && !bigim && gat) { pan = GeolPan.Yeolgi(boy, j.x.name, ui.root); yield return pan.Gajyeo(na, ne, igim); pan.Datgi(); } namDae = -1;
    }
    // 둘 다 준비하면 장이 "이 판 그대로 시작"이라고 보내고, 받은 쪽이 그새 안 바꿨으면 그래. 그래야 둘이 본 것이 똑같음
    static bool GeolDa(GeolPan p) => p.nae.Junbi(geolNe) && geolNe.Junbi(p.nae);
    static IEnumerator GeolSijak(GeolPan p, int foe, int ssi) { geolDap = 0; int a = geolNe.pan, b = p.nae.pan; Jeonseon.Bonae(44, w => { w.Write(ssi); w.Write(a); w.Write(b); }, foe); for (float t = 0; t < 4 && geolDap == 0 && !geolKkeut; t += Time.deltaTime) yield return null; }
    static bool GeolBada(GeolPan p, int foe) { if (geolSsi == 0) return false; bool ok = p.nae.pan == geolP1 && geolNe.pan == geolP2 && GeolDa(p); Jeonseon.Bonae(39, w => w.Write(ok), foe); if (!ok) geolSsi = 0; return ok; }

    // ── 바꾸기 ── 옆 사람한테 F 꾹 → 바꾸기. 거는 창에 각자 올리고 둘 다 준비하면 서로 바뀜. 한쪽이 돈만 올리면 사고파는 것
    IEnumerator BakkuHaja(Baeu b, int id)
    {
        GeolJunbi(id); bakkuDap = 0; Jeonseon.Bonae(46, w => w.Write(true), id); DnMalhae(me, Malssi.Get("나", "바꾸자", "Dongne")); DnKeys("F", "그만"); me.Look(b); float t = 0; for (; t < 9 && bakkuDap == 0 && b && !geolKkeut && !(t > .4f && Pad.Jit); t += Time.deltaTime) yield return null; DnKeys(); if (bakkuDap <= 0 || !b || geolKkeut) { Jeonseon.Bonae(46, w => w.Write(false), id); namDae = -1; yield break; } yield return Bakku(b, id, true);
    }
    IEnumerator BakkuBatgi(Baeu b, int id) { if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys(); if (sonGong != null) DnNoha(sonGong, sonGong.t.position, Vector3.zero); GeolJunbi(id); Jeonseon.Bonae(47, w => w.Write(true), id); yield return NamDagaga(b, .70f); if (b) yield return Bakku(b, id, false); me.Look((Baeu)null); Free(); dnGo = false; }
    IEnumerator Bakku(Baeu b, int foe, bool jang) { namNoli = b; yield return Anjeon.Hae(Bakku_(b, foe, jang)); NamNoliKkeut(); namDae = -1; }
    IEnumerator Bakku_(Baeu b, int foe, bool jang)
    {
        me.Look(b); var pan = GeolPan.Yeolgi(boy, "바꾸기", ui.root); int bo = -1; float bot_ = 0;
        while (true)
        {
            yield return null; if (!boy) { pan.Datgi(); yield break; } int r = pan.Haru(Time.deltaTime, geolNe); if (bot) GeolBot(pan, bot_ += Time.deltaTime); if (pan.nae.beon != bo) { bo = pan.nae.beon; Jeonseon.Bonae(43, pan.nae.Sseugi, foe); } if (r == -1 || geolKkeut) { if (!geolKkeut) Jeonseon.Bonae(45, null, foe); pan.Datgi(); Sfx.Play(boy.ear, "rustle", .3f, .9f); namDae = -1; yield break; }
            if (jang && GeolDa(pan)) { yield return GeolSijak(pan, foe, 1); if (geolDap > 0) break; } if (!jang && GeolBada(pan, foe)) break;
        }
        var na = pan.nae; var ne = geolNe; na.Jumeoni(-1); ne.Jumeoni(1); DnJeojang(); Note($"바꿈 나 {na} / 친구 {ne} 돈 {Purse.Won}"); if (!na.Bin || !ne.Bin) yield return pan.Bakkwijyeo(); pan.Datgi(); namDae = -1; if (!b) yield break; me.Turn(Yaw_(Jjog(me, b))); var m = NamJung(b) - Vector3.up * .16f; var s = me.transform.right * .05f; yield return Over_(.28f, u => Son1(me, 0, Vector3.Lerp(Rest_(me, 0), m + s, Ease_(u)), u)); Sfx.Play(boy.ear, "rustle", .35f, 1.2f); me.Face(2); yield return Over_(.34f, u => Son1(me, 0, Vector3.Lerp(m + s, Nae(me, .15f, .42f, .05f), Ease_(u)), 1)); Son1(me, 0, Rest_(me, 0), 0); yield return new WaitForSeconds(.3f); me.Face(0);
    }
    int geolB; void GeolBot(GeolPan p, float t) { int s = (int)(t / .55f); if (s == geolB || s < 3) return; geolB = s; if (s < 6) p.Nota(p.Amu()); else if (s == 6) p.Don(200); else if (!p.nae.Junbi(geolNe)) p.Junbi(); }
}
#endif

