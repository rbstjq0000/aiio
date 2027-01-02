using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 놀이만 하기. 첫 화면에서 놀이를 골라 이야기 없이 바로 한 판. 손짓을 새로 짠 놀이만 여기 넣음(docs/손짓.md)
public partial class Iyagi
{
    // da가 꺼져 있으면 아직 짜는 중. 메뉴에는 안 나오고 시험(-pan 이름)으로만 켬
    static readonly (string n, bool da, System.Func<Iyagi, IEnumerator> go)[] Noldeul = {
        ("과자 따먹기", true, i => i.Undong_("Gwaja")),
        ("박 터뜨리기", true, i => i.Undong_("Bak")),
        ("이어달리기", true, i => i.Undong_("Ieo")),
        ("엄마 찾기", true, i => i.Undong_("Sonnim")),
        ("딱지치기", true, i => i.DdakN()),
        ("등 밟기", true, i => i.DeungN()),
        ("장난감", true, i => i.JangN()),
        ("뽑기 기계", true, i => i.PpopN()),
#if MAKCHA_TEST
        ("몸짓", false, i => i.MomjitN()),
        ("동네", false, i => i.DongneN()),
        ("주머니", false, i => i.JumeoniN()),
        ("상자", false, i => i.SangjaN()),
#endif
    };
    // 장면마다 들어 있는 놀이. foe를 비우면 원래 짝(덕배나 떼)이랑
    IEnumerator AmuN(string s, string n, string foe)
    {
        if (foe == "") { yield return Tte_(s, q => q.GetType().Name == n); yield break; } yield return Go(s, 0, s == "Un" ? -11 : 2, 180); var d = Nol<Duel>(q => q.GetType().Name == n); if (!d) { Note("놀이 없음 " + n); yield break; } var b = Spawn(Baeu.Model[foe], foe); Enlist(b); b.Put(d.stage.position + d.stage.right * .8f, 0); left.Add(b.gameObject); yield return null; yield return Nol_(d, foe);
    }
    // 지우개는 넷이 한 책상에. 마주 앉은 애 말고 둘을 더 불러 앉힘
    IEnumerator JiuN(string foe = "", int su = 4)
    {
        yield return Go("Gyo", 0, 2, 180); var d = Nol<global::Jiu>(q => true); if (!d) { Note("놀이 없음 지우개"); yield break; } var l = new List<string> { "덕배", "지혜", "동수" }; if (foe != "") { l.Remove(foe); l.Insert(0, foe); } var m = Spawn(Baeu.Model[l[0]], l[0]); Enlist(m); m.Put(d.stage.position + d.stage.right * .8f, 0); left.Add(m.gameObject); yield return null;
        yield return Nol_(d, l[0], 1.15f, () => { for (int i = 1; i < su - 1; i++) { var b = Spawn(Baeu.Model[l[i]], l[i]); if (!b) continue; b.Put(d.Seat1, d.Yaw1, true); b.frozen = true; left.Add(b.gameObject); d.deo.Add((b.act, l[i])); } d.Ready(); }); d.deo.Clear();
    }
#if MAKCHA_TEST
    // 표에 없는 놀이는 클래스 이름으로 켬(-pan Alkka [-foe 지혜]). 장면마다 들어 있는 놀이
    static readonly (string s, string n)[] Eodi_ = { ("Un", "Juldari Keungong Igak Jangae Gima Eungwon"), ("Nol", "Bi Cha Dak Eoreum Gyeong Jeong Jiok Jul Kkeut Malttuk Morae Mugunghwa Multong Myeong Ojing Pigu Sugeon Yoyo"), ("Geori", "Bolgrim Gicha Hamseong"), ("Gyo", "Chuk Gong Gongchaek Hak Jiu Kadeu Kkeun Milchi Omok Ssal Uteum"), ("Mun", "Byeong Dalgo Mini Muk Paeng"), ("Super", "Alkka") };
    // 애들 몸짓 한 줄로 세워 보기(NolSeong)
    IEnumerator MomjitN() { yield return Go("Un", 0, -11, 0); var b = new GameObject("몸짓 보기").AddComponent<NolSeong.Bogi>(); black = false; ui.Wipe(); StartCoroutine(ui.Dark(false, .2f)); yield return Run_(b); Destroy(b.gameObject); yield return Fade(true, .2f); }
#endif
#if DEVELOPMENT_BUILD || MAKCHA_TEST
    // 시험. 이름이 들어 있는 놀이를 여러 판
    public IEnumerator Nolgi_(string n, int beon) { ui.DarkCut(true); black = true; bool itda = false; foreach (var (s, l) in Eodi_) if ((" " + l + " ").Contains(" " + n + " ")) { itda = true; for (int i = 0; i < beon; i++) { yield return AmuN(s, n, IyTest.Arg("foe", "")); foreach (var d in FindObjectsByType<Duel>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (d.GetType().Name == n) Note($"{n} {d.GetType().GetField("last")?.GetValue(d)}"); } } if (!itda) { var y_ = NoriDa.Find(q => q.cls == n || q.name == n); if (y_ != null) { itda = true; for (int i = 0; i < beon; i++) { yield return Hanpan(y_, IyTest.Arg("foe", "")); Note($"한 판 {y_.name} 이김 {N("이김")} 비김 {N("비김")} 등수 {N("등수")}"); } } } if (!itda) foreach (var x in Noldeul) if (x.n.Contains(n)) for (int i = 0; i < beon; i++) { yield return x.go(this); foreach (var d in FindObjectsByType<Noli>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (d.last != "") Note($"{x.n} {d.last}"); } }
#endif
}
