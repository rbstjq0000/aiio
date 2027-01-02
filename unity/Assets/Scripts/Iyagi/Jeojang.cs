using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// 이야기 저장 칸. 대본의 @저장을 지날 때마다 '저절로' 자리에 남고, 멈춤 창에서 저장을 누르면 그걸 고른 칸에 옮겨 적음
// 그래서 불러오면 그 장소에 막 들어선 데부터. 돈이랑 주머니에 든 것도 그때 것으로 돌아감
public static class Jeojang
{
    public const int Kan = 6;      // 0은 저절로, 1부터 5는 직접
    [Serializable] public class Han { public string jari = "", byeonsu = "", mulgeon = "", nal = "", got = "", ttae = ""; public int don; }
    static string Dir => Path.Combine(Application.persistentDataPath, Iyagi.bot ? "시험저장" : "저장"); static string F(int i, string e) => Path.Combine(Dir, i + e);

    public static Han Bogi(int i) { try { return File.Exists(F(i, ".json")) ? JsonUtility.FromJson<Han>(File.ReadAllText(F(i, ".json"))) : null; } catch (Exception e) { Debug.LogWarning("저장 못 읽음: " + e.Message); return null; } }
    public static bool Isseum { get { for (int i = 1; i < Kan; i++) if (File.Exists(F(i, ".json"))) return true; return false; } }
    public static Texture2D Sajin(int i) { try { if (!File.Exists(F(i, ".jpg"))) return null; var t = new Texture2D(2, 2); t.LoadImage(File.ReadAllBytes(F(i, ".jpg"))); return t; } catch { return null; } }
    // 쓰다가 꺼져도 옛것이 남게, 옆에 다 쓴 다음 바꿔 놓음
    static void Sseo(string f, byte[] b) { Directory.CreateDirectory(Dir); File.WriteAllBytes(f + ".새", b); if (File.Exists(f)) File.Delete(f); File.Move(f + ".새", f); }
    public static bool Sseugi(int i, Han h, byte[] jpg)
    {
        try { h.ttae = DateTime.Now.ToString("M월 d일 H:mm"); Sseo(F(i, ".json"), System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(h))); if (jpg != null) Sseo(F(i, ".jpg"), jpg); else if (File.Exists(F(i, ".jpg"))) File.Delete(F(i, ".jpg")); return true; } catch (Exception e) { Debug.LogWarning("저장 못 함: " + e.Message); return false; }
    }
    // 지금 화면을 작게
    public static byte[] Jjik(int w = 320, int h = 180)
    {
        var c = Camera.main; if (!c) return null; var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); var was = c.targetTexture; var act = RenderTexture.active; try { c.targetTexture = rt; c.Render(); RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); var b = t.EncodeToJPG(82); UnityEngine.Object.Destroy(t); return b; } catch { return null; } finally { c.targetTexture = was; RenderTexture.active = act; RenderTexture.ReleaseTemporary(rt); }
    }
}

public partial class Iyagi
{
    static readonly Dictionary<string, string> Got = new Dictionary<string, string> { { "Nol", "놀이터" }, { "Super", "상가" }, { "Mun", "문방구" }, { "Sangga", "상가" }, { "Oh", "오락실" }, { "Dan", "단지" }, { "Maeul", "동네" }, { "Jip", "우리 집" }, { "Gyo", "교실" }, { "Pc", "피시방" }, { "Un", "운동장" }, { "Geori", "큰길" } };
    public bool Haneun => file != "";      // 이야기를 하는 중인지(첫 화면이 아닌지)
    bool pyoji; public bool Pyoji => pyoji;      // 첫 화면이 떠 있는지
    static bool ieo; public static bool Bulleoneun { get; private set; }

    // 저장된 자리가 어느 날 어디인지. 대본에서 그 라벨 다음에 처음 나오는 장면을 봄
    static (string nal, string got) Eodi(string jari)
    {
        var q = jari.Split(':'); string nal = "", got = ""; var t = Daebon(q[0]); if (t == null) return ("", ""); bool on = q.Length < 2 || q[1] == ""; foreach (var r in t.Replace("\r", "").Split('\n')) { var s = r.Trim(); if (nal == "" && (s.StartsWith("@날 ") || s.StartsWith("# 날: "))) { var w = s.Substring(s[0] == '@' ? 3 : 5).Trim().Split(' '); nal = w.Length > 2 ? $"{w[0]} {w[1]} {w[2]}" : string.Join(" ", w); } if (s.StartsWith("==") && q.Length > 1 && s.Substring(2).Trim() == q[1]) on = true; if (on && got == "" && s.StartsWith("@장면 ")) got = Got.TryGetValue(s.Split(' ')[1], out var g) ? g : ""; if (nal != "" && got != "") break; }
        return (nal, got);
    }
    public static (string nal, string got) Nalja(string f) => Eodi(f);      // 대본 번호가 며칠인지
    static Jeojang.Han Jigeum() { var h = new Jeojang.Han { jari = PlayerPrefs.GetString(Ki("자리"), ""), byeonsu = PlayerPrefs.GetString(Ki("변수"), ""), mulgeon = PlayerPrefs.GetString(Ki("물건"), ""), don = PlayerPrefs.GetInt(Ki("용돈"), 0) }; (h.nal, h.got) = Eodi(h.jari); return h; }
    // 고른 칸에 적음
    public static bool Jeogeo(int i, byte[] jpg) => Saved && Jeojang.Sseugi(i, Jigeum(), jpg);
    public static Jeojang.Han JeoKan(int i) { if (i > 0) return Jeojang.Bogi(i); return Saved ? Jigeum() : null; }

    // 칸에 든 걸 지금 자리로 옮기고 이야기를 새로 켬. i가 -1이면 첫 화면으로. 멈춤 창이 화면을 까맣게 덮은 동안 부름
    public static IEnumerator Bulleo(int i)
    {
        if (i > 0) { var h = Jeojang.Bogi(i); if (h == null) yield break; PlayerPrefs.SetString(Ki("자리"), h.jari); PlayerPrefs.SetString(Ki("변수"), h.byeonsu); PlayerPrefs.SetString(Ki("물건"), h.mulgeon); PlayerPrefs.SetInt(Ki("용돈"), h.don); PlayerPrefs.Save(); }
        Bulleoneun = true; ieo = i >= 0; var o = one; var pre = o ? o.early : null; if (pre != null) { pre.allowSceneActivation = true; while (!pre.isDone) yield return null; }
        while (Trip.Busy) yield return null; if (o) { o.StopAllCoroutines(); o.eye.StopAllCoroutines(); foreach (var r in o.gameObject.scene.GetRootGameObjects()) if (r.name is "오가는 길" or "재는 카메라" or "이야기 노래") Destroy(r); o.gameObject.SetActive(false); Destroy(o.gameObject); }
        CheotKkeum(); IyNorae.Kkeum(); game = false; me = null; nori = null; All.Clear(); aimF = 0; Duel.story = Deung.story = Deung.hush = false; Geim.story = null; EolKkeum(); IyUi.EolClean = false; Boot.Clean = false; Buri.quiet = false; Pad.geuman = false; Trip.at = ""; Sibeom.Da(); Real.Cap(0); Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync("Super"); yield return null; one = new GameObject("이야기").AddComponent<Iyagi>(); DontDestroyOnLoad(one.gameObject); for (int k = 0; k < 4; k++) yield return null; Bulleoneun = false;
    }
    static void EolKkeum()
    {
#if EOL
        EolPan.story = EolPan.done = false; EolPan.NoriKkeum();
#endif
    }
}
