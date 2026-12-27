using UnityEngine;

// 미끄럼틀 위 점수판. 청군 셋, 백군 셋 자리
public class Jeomsu : MonoBehaviour
{
    public MeshRenderer[] cell; Mesh[] digit; float a, b; int ta, tb; [System.NonSerialized] public float speed = 90;
    void Awake() { digit = new Mesh[10]; for (int i = 0; i < 10; i++) { float x = i / 10f, w = .125f, h = .31f; var m = digit[i] = new Mesh(); m.vertices = new[] { new Vector3(-w, -h), new Vector3(w, -h), new Vector3(-w, h), new Vector3(w, h) }; m.uv = new[] { new Vector2(x, 0), new Vector2(x + .1f, 0), new Vector2(x, 1), new Vector2(x + .1f, 1) }; m.triangles = new[] { 0, 2, 1, 1, 2, 3 }; m.RecalculateNormals(); } Set(PlayerPrefs.GetInt("운동회청", 0), PlayerPrefs.GetInt("운동회백", 0), true); }
    public bool Rolling => Mathf.Abs(a - ta) > .5f || Mathf.Abs(b - tb) > .5f;
    public void Set(int blue, int white, bool now) { ta = blue; tb = white; if (now) { a = blue; b = white; } Draw(); }
    void Update() { if (!Rolling) return; a = Mathf.MoveTowards(a, ta, Time.deltaTime * speed); b = Mathf.MoveTowards(b, tb, Time.deltaTime * speed); Draw(); }
    void Draw() { if (digit == null) return; for (int s = 0; s < 2; s++) { int v = Mathf.RoundToInt(s == 0 ? a : b); for (int i = 0; i < 3; i++) { int d = v / (i == 0 ? 100 : i == 1 ? 10 : 1); cell[s * 3 + i].enabled = d > 0 || i == 2; cell[s * 3 + i].GetComponent<MeshFilter>().sharedMesh = digit[d % 10]; } } }
}
