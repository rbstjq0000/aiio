using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// 거리응원 차림. 볼에 그린 그림, 코 마스크, 두건, 등에 두른 태극기. 나랑 덕배가 씀. 장면이 바뀌어도 그대로고, 볼 그림은 자고 나면 지워짐
// 모양은 BuildGeo.Dress가 머리랑 몸을 재서 Resources/Geo에 적어 둠
public class Chajang : MonoBehaviour
{
    public const int Mask = 1, Dugeon = 2, Mangto = 4, Glove = 8, N = 512; static readonly int[] tone = new int[2]; static readonly string[] Who = { "boy", "deok" }; static readonly int[] wear = new int[2]; static readonly Texture2D[] face = new Texture2D[2]; static readonly int[] day = { -1, -1 }; static bool read;
    static string At(int w) => Path.Combine(Application.persistentDataPath, "볼그림" + w + ".png");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Boot() { SceneManager.sceneLoaded += (s, m) => { if (Iyagi_) Da(); Put(); }; Nal.Turned += () => { for (int w = 0; w < 2; w++) Wash(w); }; Put(); }
    // 이야기에서는 딴 데서 그린 그림이나 차림이 안 따라옴. 장면이 바뀌면 다 벗음
#if IYAGI
    const bool Iyagi_ = true;
#else
    const bool Iyagi_ = false;
#endif
    static bool Memo => Iyagi_ || Purse.memo; static void Da() { read = true; for (int w = 0; w < 2; w++) { wear[w] = 0; face[w] = null; day[w] = -1; } }
    static void Read() { if (read) return; read = true; if (Memo) return; for (int w = 0; w < 2; w++) { wear[w] = PlayerPrefs.GetInt("차림" + w, 0); tone[w] = PlayerPrefs.GetInt("마스크색" + w, 0); day[w] = PlayerPrefs.GetInt("볼그림날" + w, -1); if (day[w] == Nal.Now && File.Exists(At(w))) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; if (t.LoadImage(File.ReadAllBytes(At(w)))) face[w] = t; } } }
    public static bool On(int w, int k) { Read(); return (wear[w] & k) != 0; }
    public static void Set(int w, int k, bool on) { Read(); wear[w] = on ? wear[w] | k : wear[w] & ~k; if (!Memo) { PlayerPrefs.SetInt("차림" + w, wear[w]); PlayerPrefs.Save(); } Put(); }
    // 볼에 그린 것. 그림을 그대로 받아 둠
    public static void Face(int w, Texture2D t) { Read(); face[w] = t; day[w] = Nal.Now; if (!Memo) { File.WriteAllBytes(At(w), t.EncodeToPNG()); PlayerPrefs.SetInt("볼그림날" + w, day[w]); PlayerPrefs.Save(); } Put(); }
    public static bool Drawn(int w) { Read(); return face[w]; }
    public static void Wash(int w) { Read(); face[w] = null; day[w] = -1; if (!Memo && File.Exists(At(w))) File.Delete(At(w)); Put(); }

    // 이 장면에 있는 나랑 덕배한테 입힘
    public static void Put() { Read(); for (int w = 0; w < 2; w++) { var o = GameObject.Find(Who[w]); var f = o ? o.GetComponent<FolkAnim>() : null; if (!f) continue; f.Paint(face[w]); var c = o.GetComponent<Chajang>(); if (!c) { if (wear[w] == 0) continue; c = o.AddComponent<Chajang>(); c.w = w; } c.Dress(); } }

    int w; readonly GameObject[] on = new GameObject[4]; Transform cape; Vector3 was; float blow; static readonly string[] Bone = { "Head", "Head", "Chest", "" }, Shape = { "mask", "dugeon", "mangto", "janggap" };
    public GameObject Piece(int k) => on[k == Mask ? 0 : k == Dugeon ? 1 : k == Mangto ? 2 : 3];
    void Dress() { for (int i = 0; i < 4; i++) { bool want = (wear[w] & 1 << i) != 0; if (want && !on[i]) on[i] = Make(transform, w, i); if (on[i]) on[i].SetActive(want); if (i == 0 && on[0]) on[0].GetComponent<Renderer>().sharedMaterial = Skin(0, tone[w]); } cape = on[2] ? on[2].transform : null; }
    static Material Skin(int i, int t) => Resources.Load<Material>("Geo/" + Shape[i] + (i == 0 && t > 0 ? t.ToString() : ""));
    // 마스크 색. 0 검정, 1 빨강, 2 상앗빛
    public static int Tone(int w) { Read(); return tone[w]; } public static void Tone(int w, int t) { Read(); tone[w] = t; if (!Memo) PlayerPrefs.SetInt("마스크색" + w, t); Put(); }
    public static GameObject Make(Transform body, int w, int i)
    {
        var sm = Resources.Load<Mesh>($"Geo/{Who[w]}_{Shape[i]}"); if (!sm) return null; if (i == 3) { var s = body.GetComponentInChildren<SkinnedMeshRenderer>(); var g = new GameObject("장갑"); g.transform.SetParent(s.transform, false); var r = g.AddComponent<SkinnedMeshRenderer>(); r.sharedMesh = sm; r.bones = s.bones; r.rootBone = s.rootBone; r.localBounds = s.localBounds; r.sharedMaterial = Skin(3, 0); return g; }
        Transform b = null; foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name == Bone[i]) { b = t; break; } if (!b) return null; var o = new GameObject(new[] { "코 마스크", "두건", "망토" }[i]); o.transform.SetParent(b, false); o.AddComponent<MeshFilter>().sharedMesh = sm; o.AddComponent<MeshRenderer>().sharedMaterial = Skin(i, 0); return o;
    }
    // 망토 자락. 걸으면 뒤로 들리고 서면 내려앉음
    Mesh cloth; Vector3[] rest, now; float swing, swingV; void LateUpdate()
    {
        if (!cape || !cape.gameObject.activeInHierarchy) return; float dt = Mathf.Min(.05f, Time.deltaTime); if (!cloth) { var f = cape.GetComponent<MeshFilter>(); cloth = Instantiate(f.sharedMesh); cloth.MarkDynamic(); f.sharedMesh = cloth; rest = cloth.vertices; now = new Vector3[rest.Length]; was = transform.position; } var v = (transform.position - was) / Mathf.Max(dt, 1e-4f); was = transform.position; if (v.magnitude > 9) v = Vector3.zero; float want = Mathf.Clamp(Vector3.Dot(v, transform.forward) * .085f, -.02f, .26f) + Mathf.Clamp(-v.y * .05f, -.02f, .10f); swingV += ((want - swing) * 60 - swingV * 9) * dt; swing += swingV * dt; var back = cape.InverseTransformDirection(-transform.forward); var up = cape.InverseTransformDirection(Vector3.up); var ri = cape.InverseTransformDirection(transform.right); float top = -9; foreach (var p in rest) top = Mathf.Max(top, Vector3.Dot(p, up)); float t = Time.time, live = .35f + Mathf.Clamp01(v.magnitude * .5f);
        for (int i = 0; i < rest.Length; i++) { var p = rest[i]; float d = Mathf.Clamp01((top - Vector3.Dot(p, up)) / .50f), x = Vector3.Dot(p, ri); if (Vector3.Dot(p, back) < 0) d = 0; float a = d * d * (3 - 2 * d) * .4f + d * d * .6f; now[i] = p + back * (Mathf.Max(0, swing) * a + .012f * live * d * (1 + Mathf.Sin(t * 5.2f + x * 14 - d * 5))) + up * (Mathf.Max(0, swing) * a * .35f); } cloth.vertices = now; cloth.RecalculateNormals();
    }
}
