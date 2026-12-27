using System.Collections;
using UnityEngine;

// 게임 속 날짜. 하루가 지나야 바뀌는 것(공책 RPG 다음 장, 엄마 쪽지)은 다 이걸 봄. 집에서 자면 하루가 감. 이야기가 붙으면 이야기에서 Next를 부를 것
public static class Nal
{
    static int now = -1; public static event System.Action Turned;
    public static int Now { get { if (now < 0) now = Purse.memo ? 0 : PlayerPrefs.GetInt("날", 0); return now; } }
    public static void Next(int n = 1) { now = Now + n; if (!Purse.memo) { PlayerPrefs.SetInt("날", now); PlayerPrefs.Save(); } Turned?.Invoke(); }
    // 깜깜해졌다가 다음 날. 자리는 부르는 쪽에서 옮김
    public static IEnumerator Sleep(System.Action mid = null) { yield return Trip.Dark(true, .7f); Next(); mid?.Invoke(); yield return new RealWait(1.1f); yield return Trip.Dark(false, .8f); }
}
