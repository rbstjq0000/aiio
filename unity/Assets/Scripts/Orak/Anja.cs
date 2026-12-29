using UnityEngine;

// 피시방에 앉아서 하고 있는 애. 화면에 빠져서 마우스를 이리저리 끌고, 가끔 몸이 같이 기움
public class Anja : MonoBehaviour
{
    public FolkAnim body; public Transform desk, screen; float t; Vector3 m;
    Vector3 At(float x, float y, float z) => desk.TransformPoint(new Vector3(-x, z, -y));
    void Start() { t = body.seed * 7; var p = At(0, -.60f, 0); p.y = body.transform.position.y; var f = At(0, 1, 0) - At(0, 0, 0); f.y = 0; body.transform.SetPositionAndRotation(p, Quaternion.LookRotation(f)); body.seat = .55f; body.sit = 1; body.look = screen; body.lookRange = 3; }
    // 이야기에서 그 애를 불러 쓸 때. 안 떼면 딴 데 서 있어도 손이 이 자판으로 뻗음
    public void Alone() { enabled = false; body.sit = body.lean = 0; body.grip[0].w = body.grip[1].w = 0; body.look = null; }
    void Update()
    {
        t += Time.deltaTime; float n(float s, float k) => Mathf.PerlinNoise(t * s, k) - .5f; body.lean = 9 + 9 * n(.35f, 1); m = Vector3.Lerp(m, new Vector3(n(1.1f, 5), n(1.1f, 9), 0) * .09f, 1 - Mathf.Exp(-14 * Time.deltaTime)); var l = body.grip[1]; var r = body.grip[0]; l.w = r.w = 1; l.spread = r.spread = 1; l.ext = r.ext = .03f; bool tap = n(.8f, 3) > -.05f;
        l.at = At(-.15f, -.15f, .775f + (tap ? Mathf.Abs(Mathf.Sin(t * 13)) * .008f : 0)); r.at = At(.33f + m.x, -.13f + m.y, .785f);
    }
}
