using UnityEngine;

// 몸이 다 움직인 다음(Momjit 55 뒤, 관절이랑 손맞춤 94, 95 앞)에 손에 든 것을 옮겨 줌. 놀이 코드에서 바로 옮기면 한 장씩 늦어서 손이랑 따로 놂
[DefaultExecutionOrder(93)]
public class DwiTtara : MonoBehaviour
{
    System.Action f; public static DwiTtara On(Component c, System.Action f) { var d = c.gameObject.AddComponent<DwiTtara>(); d.f = f; return d; }
    // 관절이랑 손맞춤까지 다 끝난 손에 붙일 땐 이쪽(팔이 고쳐지면서 손이 몇 cm 밀릴 때)
    public static DwiTtara Kkeut(Component c, System.Action f) { var d = c.gameObject.AddComponent<DwiKkeut>(); d.f = f; return d; }
    protected void LateUpdate() => f?.Invoke();

    // 두 어깨 가운데(몸 기준, 크기 안 곱한 것). 뛰거나 숙이면 윗몸이 발보다 앞에 있어서, 가슴 앞에 드는 것은 여기서 재야 배를 안 뚫음
    static readonly System.Collections.Generic.Dictionary<Acting, (Transform a, Transform b)> eo = new System.Collections.Generic.Dictionary<Acting, (Transform, Transform)>();
    public static Vector3 Eokkae(Acting k) { if (!eo.TryGetValue(k, out var q) || !q.a) { foreach (var t in k.GetComponentsInChildren<Transform>(true)) if (t.name == "ArmUL") q.a = t; else if (t.name == "ArmUR") q.b = t; eo[k] = q; } return k.transform.InverseTransformPoint((q.a.position + q.b.position) / 2); }
}

[DefaultExecutionOrder(97)] public class DwiKkeut : DwiTtara { }
