using UnityEngine;

// 진짜 시계. 게임 시간이 느려지거나 멈춰도 그대로 흐르는 것(카메라, 큰 글씨, 마우스 세기, 청룡 장면)은 다 이걸 봄
// 이어 찍는 동안에는 한 장이 몇 초 걸리든 정해 둔 만큼만 흐름. 그래야 찍은 것이 실제 하는 것이랑 똑같이 움직임
public static class Real
{
    static float shift, from, held = -1; static int first;
    public static float Dt => held >= 0 ? 0 : Time.captureDeltaTime > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
    public static float Now => held >= 0 ? held : Time.captureDeltaTime > 0 ? from + (Time.frameCount - first) * Time.captureDeltaTime : Time.unscaledTime + shift;
    // 멈춤 창이 떠 있는 동안은 진짜 시계도 섬
    public static void Stop(bool on) { if (on) held = Now; else { float n = held; held = -1; if (Time.captureDeltaTime > 0) { from = n; first = Time.frameCount; } else shift = n - Time.unscaledTime; } }
    // 한 장에 몇 초로 묶을지. 0이면 풀림
    public static void Cap(float dt) { float n = Now; Time.captureDeltaTime = dt; if (dt > 0) { from = n; first = Time.frameCount; } else shift = n - Time.unscaledTime; }
}

// 안에서 돌던 것이 예외로 죽어도 바깥 코루틴은 이어짐. 그냥 두면 까만 화면이나 못 걷는 몸으로 굳음
public static class Anjeon
{
    public static System.Collections.IEnumerator Hae(System.Collections.IEnumerator e)
    {
        var st = new System.Collections.Generic.Stack<System.Collections.IEnumerator>(); st.Push(e);
        while (st.Count > 0) { bool go; object c = null; try { var q = st.Peek(); go = q.MoveNext(); if (go) c = q.Current; } catch (System.Exception x) { Debug.LogException(x); yield break; } if (!go) { st.Pop(); continue; } if (c is System.Collections.IEnumerator n) { st.Push(n); continue; } yield return c; }
    }
}
public class RealWait : CustomYieldInstruction { readonly float to; public RealWait(float sec) => to = Real.Now + sec; public override bool keepWaiting => Real.Now < to; }
