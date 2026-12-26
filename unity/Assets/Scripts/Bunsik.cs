using UnityEngine;

// 분식집 아주머니. 떡볶이 판을 젓다가 가까이 온 애를 봄. busy면 손은 Jit이 씀
public class Bunsik : MonoBehaviour
{
    public Ajeossi man; public Vector3 pan; [System.NonSerialized] public bool busy; Transform boy, tool, hand; float t;
    void Start() { tool = new GameObject("주걱").transform; var g = tool.gameObject; void P(Vector3 at, Vector3 size) { var q = new GameObject("나무").transform; q.SetParent(tool, false); q.localPosition = at; q.localScale = size; q.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Rod; q.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(new Color32(196, 156, 104, 255), .3f); } P(new Vector3(0, -.08f, 0), new Vector3(.016f, .13f, .012f)); P(new Vector3(0, -.22f, 0), new Vector3(.05f, .045f, .010f)); foreach (var q in GetComponentsInChildren<Transform>()) if (q.name == "ArmLR") hand = q; }
    void Update()
    {
        float dt = Time.deltaTime; t += dt; if (!boy) { var q = FindAnyObjectByType<Toucher>(); if (q) boy = q.transform; } bool near = boy && (boy.position - pan).sqrMagnitude < 3.2f; man.lookW = 1; man.look = near && Mathf.Repeat(t, 7) < 5 ? boy.position + Vector3.up * 1.05f : pan; man.rightW = man.leftW = 1; if (busy) return;
        float k = Mathf.SmoothStep(0, 1, Mathf.PingPong(t * .22f, 1) * 3 - 1); man.right = pan + Vector3.up * .235f + transform.right * (.07f * Mathf.Cos(t * 3.4f) * k) + transform.forward * (.05f * Mathf.Sin(t * 3.4f) * k - .05f); man.left = pan + transform.right * -.22f + Vector3.up * .10f - transform.forward * .22f;
    }
    void LateUpdate() { if (!hand) return; tool.SetPositionAndRotation(hand.TransformPoint(man.gripR), transform.rotation * Quaternion.Euler(-24, 0, -8)); }
}
