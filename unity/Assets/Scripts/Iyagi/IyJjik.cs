using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

// 하다가 이상한 데서 F1. 그 순간 사진, 바로 앞 4초를 이어 붙인 사진, 어디서 누가 뭘 하고 있었는지 적은 글이 게임 옆 "이상한 데" 폴더에 남음
public class IyJjik : MonoBehaviour
{
    const int N = 16, W = 480, H = 270; const float Gap = .25f; readonly RenderTexture[] film = new RenderTexture[N]; int at, got; float t; RenderTexture full; bool busy; float told = -9; static readonly System.Collections.Generic.List<string> mal = new System.Collections.Generic.List<string>();
    public static string Pok => Path.Combine(Path.GetDirectoryName(Application.dataPath), "이상한 데");
    public static void Mal(string who, string s) { mal.Add(who + ": " + s); if (mal.Count > 6) mal.RemoveAt(0); }

    IEnumerator Start()
    {
        for (int i = 0; i < N; i++) film[i] = new RenderTexture(W, H, 0, RenderTextureFormat.ARGB32) { name = "지난 장면" }; var end = new WaitForEndOfFrame();
        while (true)
        {
            yield return end; if ((t += Time.unscaledDeltaTime) >= Gap && !busy) { t = 0; Grab(); Graphics.Blit(full, film[at], SystemInfo.graphicsUVStartsAtTop ? new Vector2(1, -1) : Vector2.one, SystemInfo.graphicsUVStartsAtTop ? new Vector2(0, 1) : Vector2.zero); at = (at + 1) % N; got = Mathf.Min(N, got + 1); RenderTexture.active = null; }
            if (want) { want = false; busy = true; Save(); busy = false; }
        }
    }
    void Grab() { if (!full || full.width != Screen.width || full.height != Screen.height) { if (full) full.Release(); full = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32); } ScreenCapture.CaptureScreenshotIntoRenderTexture(full); }
    public static bool want; void Update() { var k = Keyboard.current; if (k != null && k.f1Key.wasPressedThisFrame) want = true; }

    void Save()
    {
        try
        {
            Directory.CreateDirectory(Pok); var name = System.DateTime.Now.ToString("MMdd_HHmmss"); var p = Path.Combine(Pok, name); var x = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(p + "_지금.jpg", x.EncodeToJPG(90)); Destroy(x);
            var s = new Texture2D(W * 4, H * 4, TextureFormat.RGB24, false); for (int i = 0; i < got; i++) { RenderTexture.active = film[(at - got + i + N * 2) % N]; s.ReadPixels(new Rect(0, 0, W, H), i % 4 * W, (3 - i / 4) * H, false); } RenderTexture.active = null; s.Apply(); File.WriteAllBytes(p + "_앞4초.jpg", s.EncodeToJPG(84)); Destroy(s);
            File.WriteAllText(p + ".txt", Jeok(), new UTF8Encoding(true)); told = Time.unscaledTime;
        }
        catch (System.Exception e) { Debug.LogWarning("[찍기] " + e.Message); }
    }
    static string V(Vector3 v) => $"{v.x:0.00} {v.y:0.00} {v.z:0.00}";
    string Jeok()
    {
        var b = new StringBuilder(); var iy = Iyagi.one; if (iy) b.AppendLine($"{iy.Where}  장소 {iy.scene}  놀이 {(Iyagi.game ? Iyagi.nori ? Iyagi.nori.GetType().Name : "함" : "안 함")}  노래 {IyNorae.Now}"); var c = Camera.main; if (c) b.AppendLine($"카메라 {V(c.transform.position)} / {V(c.transform.eulerAngles)} / {c.fieldOfView:0}"); b.AppendLine();
        foreach (var m in mal) b.AppendLine(m); b.AppendLine(); foreach (var q in Iyagi.All) if (q) b.AppendLine($"{q.who}  {V(q.transform.position)} {q.transform.eulerAngles.y:0}  몸 {q.body} 짓 {q.doing} 손짓 {(q.jit ? q.jit.Now : "")} 동작 {(q.folk ? q.folk.DongN : "")} 빠르기 {(q.folk ? q.folk.speed : 0):0.0}{(q.frozen ? " 놀이중" : "")}"); b.AppendLine(); b.AppendLine($"화면 {Screen.width}x{Screen.height} {1 / Mathf.Max(.001f, Time.smoothDeltaTime):0}장"); return b.ToString();
    }
    GUIStyle st; void OnGUI() { if (Time.unscaledTime - told > 1.4f || busy) return; st ??= new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 40), alignment = TextAnchor.UpperCenter, normal = { textColor = Color.white } }; var r = new Rect(0, Screen.height * .03f, Screen.width, 60); var o = r; o.x += 1.5f; o.y += 1.5f; GUI.color = new Color(0, 0, 0, .8f); GUI.Label(o, "찍었다.", st); GUI.color = Color.white; GUI.Label(r, "찍었다.", st); }
}
