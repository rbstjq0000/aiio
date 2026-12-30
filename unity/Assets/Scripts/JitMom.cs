using System.Collections;
using UnityEngine;

// 신발장 위에 엄마가 두고 간 천 원이랑 쪽지. 지폐 그림은 새로 그린 것(진짜 돈 그림 안 씀)
public partial class Jit
{
    Transform bill, memo;
    void Note()
    {
        if (!bill) { if (!Stuff.One) return; memo = Paper(new Vector2(.115f, .085f), 64, 48, (x, y) => y % 9 == 4 && x > 5 && x < 58 && y < 40 ? (x * 7 + y * 13) % 11 < 8 ? new Color32(70, 74, 96, 255) : new Color32(250, 246, 226, 255) : new Color32(250, 246, 226, 255), new Vector3(-.03f, .001f, -.03f), 12); bill = Paper(new Vector2(.151f, .076f), 80, 40, (x, y) => Won_(79 - x, 39 - y), new Vector3(.03f, .004f, .05f), -17); }
        bool on = Purse.Due; if (memo.gameObject.activeSelf != on) memo.gameObject.SetActive(on); if (!busy_ && bill.gameObject.activeSelf != on) bill.gameObject.SetActive(on);
    }
    bool busy_;
    static Color32 Won_(int x, int y)
    {
        bool rim = x < 3 || y < 3 || x > 76 || y > 36; float a = (x - 58) / 11f, b = (y - 20) / 13f, r = a * a + b * b; if (rim) return new Color32(232, 222, 226, 255); if (r < 1) return r > .78f ? new Color32(120, 84, 116, 255) : new Color32(206, 180, 200, 255);
        // 1000
        int n = x - 8, d = n / 8, k = n % 8; if (n >= 0 && n < 32 && y > 13 && y < 27 && k < 6) { bool ink = d == 0 ? k > 1 && k < 4 : k == 0 || k == 5 || y == 14 || y == 26; if (ink) return new Color32(92, 58, 92, 255); } return (x + y) % 6 == 0 ? new Color32(188, 156, 182, 255) : new Color32(202, 172, 194, 255);
    }
    Transform Paper(Vector2 size, int w, int h, System.Func<int, int, Color32> ink, Vector3 at, float turn_)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>()); g.transform.SetParent(transform, false); g.transform.SetLocalPositionAndRotation(at, Quaternion.Euler(0, turn_, 0)); g.transform.localScale = new Vector3(size.x, .0012f, size.y); var t = new Texture2D(w, h, TextureFormat.RGBA32, true) { filterMode = FilterMode.Bilinear }; var p = new Color32[w * h]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) p[y * w + x] = ink(x, y); t.SetPixels32(p); t.Apply(); var m = new Material(Stuff.One.Plain(new Color32(255, 255, 255, 255))); m.SetTexture("_BaseMap", t); g.GetComponent<Renderer>().material = m; return g.transform;
    }
    IEnumerator Mom()
    {
        busy_ = true; yield return Hand(bill.position + Vector3.up * .02f, .35f); Snd("sarak", .6f, 1.2f); t.talk.Tell(memo, new[] { "빵 사 먹고 숙제부터 해 놔. 엄마가.", "오락실 가지 말고 빵 사 먹어. 엄마가.", "엄마 좀 늦어. 배고프면 뭐 사 먹고 있어." }[Random.Range(0, 3)], false, true);
        bill.SetParent(null, true); var a = me.Palm; var c = t.transform; yield return Over(.45f, u => { me.reach = Vector3.Lerp(a, c.TransformPoint(new Vector3(.06f, 1.02f, .30f)), Ease(u)); bill.SetPositionAndRotation(me.Palm + Vector3.up * .035f, Quaternion.Slerp(bill.rotation, c.rotation * Quaternion.Euler(-68, 0, 0), Ease(u))); }); t.Look(bill.position); yield return W(1.6f);
        Purse.Took(); Snd("ting", .5f); t.talk.Hush(); yield return W(.2f); Say("앗싸, 천 원!", "천 원이면 오락이 열 판인데."); yield return W(.7f); a = me.reach; yield return Over(.3f, u => { me.reach = Vector3.Lerp(a, c.TransformPoint(new Vector3(.16f, .62f, .04f)), Ease(u)); bill.position = me.Palm + Vector3.up * .02f; }); bill.gameObject.SetActive(false); bill.SetParent(transform, false); bill.SetLocalPositionAndRotation(new Vector3(.03f, .004f, .05f), Quaternion.Euler(0, -17, 0)); bill.localScale = new Vector3(.151f, .0012f, .076f); busy_ = false; yield return Drop();
    }
}
