using System;
using UnityEngine;

// 켤 때 한 번. 화면 속도를 모니터에 맞춰서 컴퓨터가 헛돌지 않게 함
// 시험으로 켠 창은 소리를 끄고, 초당 60장까지만 그리고, 화면 구석으로 치움. 쓰던 사람한테 방해 안 되게
// 구석으로 치워도 앞으로 튀어나오니 시험은 꼭 quiet.py로 켤 것(안 보이는 바탕화면). 거기선 마우스 자리를 못 읽어서 빨간 글씨가 뜨는 것도 끔
static class Boot
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Go()
    {
        if (Application.isEditor) return; QualitySettings.vSyncCount = 1; QualitySettings.maxQueuedFrames = 1; bool walk = false, test = false, bare = false; foreach (var a in Environment.GetCommandLineArgs()) { walk |= a == "-walktest"; bare |= a == "-clean"; test |= a == "-ddaktest" || a == "-matdae" || a == "-noritest" || a == "-ttwi" || a == "-eol" || a == "-iyagi"; }
        if (!walk && !test) return; Test = true; Clean = bare; Debug.developerConsoleEnabled = false; QualitySettings.vSyncCount = 0; Application.targetFrameRate = 60; AudioListener.volume = walk ? Low : 0; var d = Screen.mainWindowDisplayInfo; Screen.MoveMainWindowTo(d, new Vector2Int(d.width - 200, d.height - 140));
    }
    public static bool Test;       // 시험으로 켠 창. 마우스를 안 붙잡고, 맞춰 둔 속도랑 소리를 안 건드림
    public static bool Clean;      // -clean: 영상 찍을 때. 단추 안내, 돈, 점수, 이름표를 안 그림. 말풍선이랑 가운데 큰 글씨는 남김
    public const float Low = .02f;      // 걷기 시험은 소리가 나는지도 재서 아주 작게만
}
