using System.Collections;

// 「놀이만 하기」의 등 밟기. 거실에 엎드린 아빠 등에서 한 판. 놀이가 자리를 잡은 다음에 화면을 밝힘
public partial class Iyagi
{
    IEnumerator DeungN() { yield return Go("Jip", -.05f, -1.30f, 180); Come(new[] { "아빠" }); yield return null; yield return null; StartCoroutine(DeungBalge()); yield return Deung_(); yield return Fade(true, .3f); }
    IEnumerator DeungBalge() { while (!(nori is Deung d) || d.Dan == "") yield return null; yield return null; ui.Wipe(); black = false; yield return ui.Dark(false, .3f); }
}
