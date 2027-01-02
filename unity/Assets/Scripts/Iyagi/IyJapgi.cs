using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 얼음땡 판에서 하는 놀이 셋(술래잡기, 경찰과 도둑, 얼음땡)을 이야기 없이 한 판. 판은 Ttwi/EolJapgi.cs
// nori는 "술래잡기", "경도", 비우면 얼음땡. 맵이랑 장면을 바꾸려면 부르기 전에 EolPan.goteo, EolPan.jangmyeon을 적음. 끝나면 다 처음대로 돌아가고 변수 이김, 등수만 남음
public partial class Iyagi
{
    IEnumerator Japgi_(string nori)
    {
#if EOL
        EolPan.SiMap(); if (nori == "얼음땡") nori = ""; EolPan.nori = nori; EolPan.geori = nori == ""; EolPan.second = EolPan.done = false; var s = EolPan.jangmyeon;
        if (!ui.Black) yield return Fade(true, .3f); black = true; foreach (var b in All) if (b && b.spawned) Destroy(b.gameObject); All.Clear(); me = null; boy = null; Trip.at = ""; EolPan.story = true; game = true; IyUi.EolClean = true; yield return SceneManager.LoadSceneAsync(s); scene = s; ui.Wipe(); ui.DarkCut(true); IyNorae.Teul("toys", .7f); black = false;
        float t = Time.realtimeSinceStartup; if (nori == "정글짐") Dogam.Norida("정글짐", () => EolPan.story && !EolPan.done); if (nori == "") Dogam.Norida("EolPan", () => EolPan.story && !EolPan.done); while (!EolPan.done) yield return null; play_ += Time.realtimeSinceStartup - t; Note($"{(nori == "" ? "얼음땡" : nori)} {Time.realtimeSinceStartup - t:0}초");
        bool i = EolPan.igim; int d = EolPan.deungsu; yield return Fade(true, .4f); foreach (var e in FindObjectsByType<EolPan>(FindObjectsSortMode.None)) e.enabled = false; Time.timeScale = 1; IyNorae.Kkeum(); game = false; EolPan.NoriKkeum(); EolPan.done = false; Sibeom.Da(); Leave(); Set("이김", i ? 1 : 0); Set("비김", 0); Set("등수", d);
#else
        yield break;
#endif
    }
}
