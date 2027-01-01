#if EOL
using UnityEngine;

// 우유 뒤집어쓴 몸(DongUyu.cs). 머리뼈가 다 움직인 다음에 적어야 흐른 자국이 머리에 붙어 있음. 남의 몸은 92, 마지막 자세 고치기가 97
[DefaultExecutionOrder(98)] public class UyuMut : MonoBehaviour
{
    public float k, mul; public bool ssit;      // 우유, 물풍선에 젖은 만큼, 물에 씻기는 중
    FolkAnim f; void Awake() => f = GetComponent<FolkAnim>() ?? GetComponentInChildren<FolkAnim>();
    void LateUpdate() { if (!f) return; mul = Mathf.MoveTowards(mul, 0, Time.deltaTime / 22); f.Uyu(k > .02f ? k : -Mathf.Min(1, mul * 1.4f)); if (k <= 0 && mul <= 0) Destroy(this); }
    public static UyuMut Of(FolkAnim f) { var u = f.GetComponent<UyuMut>(); return u ? u : f.gameObject.AddComponent<UyuMut>(); }
}
#endif
