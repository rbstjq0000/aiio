#if EOL && MAKCHA_TEST
using System.Collections;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

// 시험 창 구경. -cctv 번호를 주면 화면을 작게 줄여서 1초에 몇 장씩 보냄. 받는 쪽은 unity/cctv.py(두 칸 창). 여러 창이 그래픽 메모리에 다 들어가게 그림도 작게 읽음(-yalp 몇 단계)
public class Cctv : MonoBehaviour
{
    const int W = 720, H = 405, Mun = 47301; static UdpClient u; static byte beon; static Cctv one; RenderTexture r; bool ilg; float t; static string dwi = "";
    static string Arg(string k) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-" + k); return i < 0 || i + 1 >= a.Length ? "" : a[i + 1]; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Kyeo()      // 코드만 끼운 파일에서는 저절로 안 불려서 IyTest도 부름
    {
        if (one) return;
        if (int.TryParse(Arg("yalp"), out int y)) { QualitySettings.globalTextureMipmapLimit = y; QualitySettings.antiAliasing = 0; }
        if (!int.TryParse(Arg("cctv"), out int n)) return; beon = (byte)n; try { u = new UdpClient(); u.Connect("127.0.0.1", Mun); } catch { u = null; return; }
        one = new GameObject("CCTV").AddComponent<Cctv>(); DontDestroyOnLoad(one.gameObject);
    }
    static void Bonae(char jong, byte[] b) { if (u == null || b.Length > 60000) return; var c = new byte[b.Length + 2]; c[0] = (byte)jong; c[1] = beon; System.Buffer.BlockCopy(b, 0, c, 2, b.Length); try { u.Send(c, c.Length); } catch { } }
    // 화면 위에 적을 글(지금 뭐 하나), 아래에 쌓일 글(이상한 것)
    public static void Ji(string s) { if (s == dwi) return; dwi = s; Bonae('J', Encoding.UTF8.GetBytes(s)); }
    public static void Isang(string s) => Bonae('I', Encoding.UTF8.GetBytes(s));
    IEnumerator Start()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) { while (true) { yield return new WaitForSecondsRealtime(2); var s = dwi; dwi = ""; Ji(s == "" ? " " : s); } }
        r = new RenderTexture(W, H, 0, RenderTextureFormat.ARGB32); var w8 = new WaitForEndOfFrame(); float j = 0; while (true)
        {
            yield return w8; if (ilg || (t -= Time.unscaledDeltaTime) > 0) continue; t = .1f; if ((j += .1f) > 2) { j = 0; var s = dwi; dwi = ""; Ji(s == "" ? " " : s); }
            ilg = true; var full = RenderTexture.GetTemporary(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32); ScreenCapture.CaptureScreenshotIntoRenderTexture(full); bool d = SystemInfo.graphicsUVStartsAtTop; Graphics.Blit(full, r, d ? new Vector2(1, -1) : Vector2.one, d ? new Vector2(0, 1) : Vector2.zero); RenderTexture.ReleaseTemporary(full);
            AsyncGPUReadback.Request(r, 0, TextureFormat.RGBA32, q => { ilg = false; if (q.hasError) return; Bonae('H', ImageConversion.EncodeArrayToJPG(q.GetData<byte>().ToArray(), UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_SRGB, W, H, 0, 64)); });
        }
    }
}
#endif
