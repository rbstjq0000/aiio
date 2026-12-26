using UnityEngine;

// 진짜 시계. 게임 시간이 느려지거나 멈춰도 그대로 흐르는 것(카메라, 큰 글씨, 마우스 세기, 청룡 장면)은 다 이걸 봄
// 이어 찍는 동안에는 한 장이 몇 초 걸리든 정해 둔 만큼만 흐름. 그래야 찍은 것이 실제 하는 것이랑 똑같이 움직임
public static class Real
{
    static float shift, from; static int first;
    public static float Dt => Time.captureDeltaTime > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
    public static float Now => Time.captureDeltaTime > 0 ? from + (Time.frameCount - first) * Time.captureDeltaTime : Time.unscaledTime + shift;
    // 한 장에 몇 초로 묶을지. 0이면 풀림
    public static void Cap(float dt) { float n = Now; Time.captureDeltaTime = dt; if (dt > 0) { from = n; first = Time.frameCount; } else shift = n - Time.unscaledTime; }
}

public class RealWait : CustomYieldInstruction { readonly float to; public RealWait(float sec) => to = Real.Now + sec; public override bool keepWaiting => Real.Now < to; }
