using System.Collections;
using UnityEngine;

// 「놀이만 하기」의 뽑기. 문방구 앞에서 백 원 뽑기 몇 번 하고 종이 뽑기판으로. 돈이랑 물건, 뽑기판은 끝나면 도로 돌려놓음
public partial class Iyagi
{
    static int ppopE;      // 시험 때 하나만. 1 기계, 2 종이
    IEnumerator PpopN()
    {
        int won = Purse.Won; var have = new int[Purse.Kinds]; for (int i = 0; i < have.Length; i++) have[i] = Purse.Have(i); bool memo = Purse.memo; Kadeu_(); Purse.memo = true; var pan = Ppopgi.Ppaedugi(); Ppop.nawa = Ppopgi.nawa = "";
        yield return Go("Mun", ppopE == 2 ? 4.05f : -.98f, .95f, ppopE == 2 ? 190 : 212); Purse.Money(1000 - Purse.Won); foreach (int k in Ppop.Naol) { Purse.Give(k, -Purse.Have(k)); var g = Meok.Look_(k, out _); if (g) { float r = Ppop.Ssaneun(g) * 1000, w = Ppop.Alsok * 1000; Note($"알에 {(k == 35 ? "접어 넣음" : r <= w ? "들어감" : "안 들어감!")} {Purse.Names[k]} {r * 2:0}mm / 알 속 {w * 2:0}mm"); } } Come(new[] { "덕배", ppopE == 2 ? "4.5" : "-.65", "1.05", ppopE == 2 ? "205" : "230" }); var deok = Find("덕배");
        if (ppopE != 2) { Ppop.han = 3; Ppop.gu = deok.folk; yield return PpopE_(Nol<Ppop>()); Ppop.han = 0; Ppop.gu = null; }
        if (ppopE != 1) { if (ppopE != 2) { me.Put(new Vector3(3.99f, 0, .39f), 208, true); deok.Put(new Vector3(4.5f, 0, 1.05f), 205, true); yield return null; } Ppopgi.jang = 2; Ppopgi.gu = deok.folk; yield return PpopE_(Nol<Ppopgi>()); Ppopgi.jang = 0; Ppopgi.gu = null; }
        Note($"뽑기 기계:{Ppop.nawa} 종이:{Ppopgi.nawa} 남은 돈 {Purse.Won}"); Purse.Money(won - Purse.Won); for (int i = 0; i < have.Length; i++) Purse.Give(i, have[i] - Purse.Have(i)); Ppopgi.Dollyeo(pan); Purse.memo = memo; Kadeu_();
    }
    // 까만 동안 놀이 화면이 다 잡히면 밝아지고, 끝나는 순간 어두워짐. 사이에 딴 데가 안 비침
    IEnumerator PpopE_(Thing d) { if (!d) yield break; StartCoroutine(PpopB_((ISiheom)d)); yield return Run_(d); yield return Fade(true, .05f); }
    IEnumerator PpopB_(ISiheom h) { while (h.Dan == "") yield return null; yield return null; yield return null; ui.Wipe(); black = false; yield return ui.Dark(false, .3f); while (h.Dan is not ("끝" or "")) yield return null; yield return ui.Dark(true, .16f); black = true; }
    // 저장을 막아 둔 동안에도 벌써 본 손짓 카드는 다시 안 뜨고, 그동안 해 본 것은 풀고 나서 적음
    static void Kadeu_() { foreach (var n in new[] { "뽑기", "뜯기" }) if (!Sibeom.Cheoeum(n)) Sibeom.Bwatda(n); }
}
