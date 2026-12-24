using System.Collections;
using UnityEngine;

// 만질 수 있는 물건. 자리는 블렌더에서 만든 그대로(앞 -y, 위 z) 적고 At()이 바꿔 줌
public abstract class Thing : MonoBehaviour
{
    public string word = "보기"; public float near = 1;
    protected Vector3 At(float x, float y, float z) => transform.TransformPoint(new Vector3(-x, z, -y));
    protected float Yaw(float x, float y) { var d = At(x, y, 0) - At(0, 0, 0); return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }

    public abstract Vector3 Mark { get; }                  // E 표시가 뜰 자리
    public abstract float Far(Vector3 who);                // 서야 할 자리까지 얼마나 먼지. 못 쓰면 아주 큰 수
    public abstract IEnumerator Use(Toucher t);
    public virtual bool Still(Toucher t, int k) => false;  // 멈춘 사진 찍을 때 자세 잡기. 더 없으면 false

    protected static float Ease(float u) => Mathf.SmoothStep(0, 1, u);

    protected static IEnumerator Over(float sec, System.Action<float> f) { for (float t = 0; t < sec; t += Time.deltaTime) { f(t / sec); yield return null; } f(1); }
}
