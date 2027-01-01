#if EOL
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

// 구경할 때 하는 사람 화면 같이 보기(2027-01-01 사용자: "3인칭으로 구경하기 힘든 놀이들은 구경하기 누르면 둘러싸서 관전"). 공책 RPG나 공기처럼 판이 작은 것도 어깨너머로 보는 것처럼 보임
// 보겠다는 사람이 있을 때만, 하는 쪽이 제 화면을 작게 줄여 1초에 여덟 번 보냄. 규칙은 하나도 안 보내니 어떤 놀이든 됨
// 편지: 62 화면 한 장, 63 나 이거 하는 중(이름, 자리. 빈 이름이면 끝), 64 볼래(1)·그만 볼래(0)
public partial class Iyagi
{
    class Hwa { public string w; public Vector3 at; public string s; } static readonly Dictionary<int, Hwa> hwaDa = new Dictionary<int, Hwa>(); static readonly HashSet<int> hwaBo = new HashSet<int>(); static int hwaNu = -1; static Texture2D hwaT; static float hwaOn; const int HwaW = 448, HwaH = 252; float hwaSi; bool hwaIlg; RenderTexture hwaR; string hwaNae = "";
    static void HwaGeolgi()
    {
        Jeonseon.Deutgi[62] = (from, r) => { int n = r.ReadInt32(); var b = r.ReadBytes(n); if (from != hwaNu) return; if (!hwaT) hwaT = new Texture2D(2, 2, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp }; hwaT.LoadImage(b); hwaOn = Time.unscaledTime; };
        Jeonseon.Deutgi[63] = (from, r) => { var w = r.ReadString(); var s = r.ReadString(); var p = r.V3(); if (w == "") hwaDa.Remove(from); else hwaDa[from] = new Hwa { w = w, s = s, at = p }; }; Jeonseon.Deutgi[64] = (from, r) => { if (r.ReadByte() > 0) hwaBo.Add(from); else hwaBo.Remove(from); };
        Jeonseon.Gasseo += id => { hwaDa.Remove(id); hwaBo.Remove(id); }; Jeonseon.Kkeunkim += () => { hwaDa.Clear(); hwaBo.Clear(); }; Jeonseon.Wasseo += id => one?.HwaAl(id);
    }
    void HwaAl(int to = -1) { var w_ = hwaNae; var s_ = scene; var p_ = me ? me.transform.position : Vector3.zero; Jeonseon.Bonae(63, w => { w.Write(w_); w.Write(s_); w.Sseu(p_); }, to); }
    void HwaT_(float dt)
    {
        string n = (dnNolda || game) && dong ? nori ? NoriI(nori) : "놀이" : ""; if (n == "" && dong && boy && boy.jigeum is Orak or Inhyung or Gige && boy.cam.shooting) { n = boy.jigeum.word; if (n.EndsWith(" 하기")) n = n.Substring(0, n.Length - 3); } if (n != hwaNae) { hwaNae = n; if (n == "") hwaBo.Clear(); HwaAl(); } if (n == "" || hwaBo.Count == 0 || hwaIlg || (hwaSi -= Time.unscaledDeltaTime) > 0 || ui.Black) return; hwaSi = .12f; StartCoroutine(HwaJjik());
    }
    static string NoriI(Thing d) { string c = d is Ddak k ? k.rubber ? "Gomu" : "Ddak" : d.GetType().Name; foreach (var x in NoriDa) if (x.cls == c) return x.name; return "놀이"; }
    IEnumerator HwaJjik()
    {
        hwaIlg = true; yield return new WaitForEndOfFrame(); if (!hwaR) hwaR = new RenderTexture(HwaW, HwaH, 0, RenderTextureFormat.ARGB32); var full = RenderTexture.GetTemporary(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32); ScreenCapture.CaptureScreenshotIntoRenderTexture(full); bool dwi = SystemInfo.graphicsUVStartsAtTop; Graphics.Blit(full, hwaR, dwi ? new Vector2(1, -1) : Vector2.one, dwi ? new Vector2(0, 1) : Vector2.zero); RenderTexture.ReleaseTemporary(full);
        AsyncGPUReadback.Request(hwaR, 0, TextureFormat.RGBA32, q => { hwaIlg = false; if (q.hasError || hwaBo.Count == 0) return; var b = ImageConversion.EncodeArrayToJPG(q.GetData<byte>().ToArray(), UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, HwaW, HwaH, 0, 62); foreach (int id in new List<int>(hwaBo)) Jeonseon.Bonae(62, w => { w.Write(b.Length); w.Write(b); }, id); });
    }

    // ── 보는 쪽 ── 가까이 가서 E. 둘레 빈자리에 서거나 앉고, 화면 한쪽에 하는 사람 화면이 종이에 붙은 것처럼 뜸. F로 크게 작게
    bool HwaE(Vector3 p)
    {
        foreach (var q in hwaDa) { if (q.Value.s != scene || GuHana(q.Key)) continue; var b = NamB(q.Key); if (!b) continue; var d = Ground(b.transform.position - p); if (d.magnitude > 5) continue; if (d.magnitude > 2.3f) boy.talk.Pyo(b.Top + Vector3.up * .34f, q.Value.w, true); if (d.magnitude > 2.3f || sonGong != null || TteHaneun) continue; dnWi = true; boy.talk.Mark(p + Vector3.up * 1.55f, "E", "구경하기"); if (!Pad.Use && !guBot) return false; guBot = false; StartCoroutine(HwaBogi(q.Key, b.transform.position)); return true; } return false;
    }
    // 둘러서는 자리. 하는 사람 앞이랑 등 바로 뒤는 비우고 양옆이랑 비스듬한 뒤부터. 가까운 줄은 앉고 먼 줄은 섬
    static readonly (float a, float r, bool an)[] HwaJari = { (115, .95f, true), (-115, .95f, true), (70, 1.05f, true), (-70, 1.05f, true), (140, 1.35f, false), (-140, 1.35f, false), (95, 1.45f, false), (-95, 1.45f, false), (165, 1.6f, false) };
    (Vector3 p, bool an) HwaBin(Baeu b) { var c = b.transform.position; float y = b.transform.eulerAngles.y; (Vector3, bool) best = (Vector3.zero, false); float s = 99; foreach (var (a, r, an) in HwaJari) { var q = c + Quaternion.Euler(0, y + a, 0) * Vector3.forward * r; if (!Gil.Open(q)) continue; bool cha = false; foreach (var o in All) if (o && o != me && o != b && Ground(o.transform.position - q).magnitude < .5f) cha = true; if (cha) continue; float d = Ground(me.transform.position - q).magnitude + (an ? 0 : .8f); if (d < s) { s = d; best = (q, an); } } return s > 90 ? (me.transform.position, true) : best; }
    RectTransform hwaK; bool hwaKeun; RectTransform HwaPan() { var g = new GameObject("같이 보는 화면", typeof(RectTransform)).GetComponent<RectTransform>(); g.SetParent(ui.root, false); var jo = g.gameObject.AddComponent<Image>(); jo.color = new Color(.98f, .965f, .92f); jo.raycastTarget = false; var t = new GameObject("그림", typeof(RectTransform)).GetComponent<RectTransform>(); t.SetParent(g, false); t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = new Vector2(14, 14); t.offsetMax = new Vector2(-14, -14); var i = t.gameObject.AddComponent<RawImage>(); i.raycastTarget = false; i.color = new Color(.2f, .18f, .17f); return g; }
    IEnumerator HwaBogi(int id, Vector3 c)
    {
        var b = NamB(id); if (!b) yield break; if (Jikjeop) DnBom(false); dnGo = true; Lock(); DnKeys("F", "크게 작게", "왼쪽 단추", "한마디", "E", "그만 보기"); var (p, an) = HwaBin(b); me.Go(p, Yaw_(Ground(c - p))); for (float t = 0; t < 2.5f && me.Going; t += Time.deltaTime) yield return null; me.Halt(); me.Turn(Yaw_(Ground(c - me.transform.position))); if (an) me.Body("쪼그림"); hwaNu = id; hwaOn = -9; var gi = Orak.NamE(id); if (gi) { gi.Eokkae(boy.cam, me.transform.position); DnKeys("왼쪽 단추", "한마디", "E", "그만 보기"); } else Jeonseon.Bonae(64, w => w.Write((byte)1), id); hwaK = HwaPan(); hwaK.gameObject.SetActive(!gi); var im = hwaK.GetComponentInChildren<RawImage>(); float k = 0, mal = 0; hwaKeun = true;
        for (float t = 0; dong && boy && hwaDa.ContainsKey(id) && !TteHaneun; t += Time.deltaTime) { float dt = Time.deltaTime; k = Mathf.Lerp(k, hwaKeun ? 1 : 0, 1 - Mathf.Exp(-12 * dt)); hwaK.sizeDelta = Vector2.Lerp(new Vector2(500, 292), new Vector2(1180, 676), k); hwaK.anchoredPosition = Vector2.Lerp(new Vector2(670, -330), new Vector2(330, 30), k); hwaK.localRotation = Quaternion.Euler(0, 0, -1.2f); if (hwaT && Time.unscaledTime - hwaOn < 3) { im.texture = hwaT; im.color = Color.white; } me.Look(b); mal -= dt; if (t > .4f && (Pad.Use || Pad.Back || Pad.Move.magnitude > .4f)) break; if (!gi && Pad.Jit) { hwaKeun = !hwaKeun; Sfx.Play(boy.ear, "rustle", .3f, 1.2f); } if ((Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame || bot && t > 2) && mal <= 0) { mal = bot ? 8 : 1.1f; DnMalhae(me, Malssi.Get("나", "응원", "Dongne")); } yield return null; }
        Jeonseon.Bonae(64, w => w.Write((byte)0), id); hwaNu = -1; if (gi && boy) boy.cam.shooting = false; if (hwaK) Destroy(hwaK.gameObject); if (!boy || !me) yield break; me.Rise(); me.Look((Baeu)null); DnKeys(); Free(); dnGo = false;
    }
}
#endif
