using UnityEngine;

// 이야기 노래. 장소가 아니라 장면 분위기로 고름. 대본의 @노래 이름 [크기], @노래 끔
// 장면이 바뀌어도 안 끊기고, 말할 땐 작아졌다가 말이 끝나면 커짐. 곡이 바뀔 땐 겹쳐서 넘어감
public class IyNorae : MonoBehaviour
{
    static IyNorae one; AudioSource a, b; string now = ""; float loud = 1, ka, kb, talk; public static string Now => one ? one.now : "";
    const float Big = .62f, Low = .40f;      // 말할 땐 이만큼으로

    public static void Teul(string n, float loud = 1)
    {
        if (!one) { var g = new GameObject("이야기 노래"); DontDestroyOnLoad(g); one = g.AddComponent<IyNorae>(); one.a = one.New(); one.b = one.New(); } SongLoop.iyagi = true; one.loud = loud; if (one.now == n) return; one.now = n;
        (one.a, one.b) = (one.b, one.a); (one.ka, one.kb) = (one.kb, one.ka); var c = n == "" || n == "끔" ? null : Resources.Load<AudioClip>("bgm/" + n); if (!c) { one.now = ""; one.a.clip = null; return; } one.a.clip = c; one.a.time = 0; one.ka = 0; one.a.Play();
    }
    public static void Kkeum() { if (one) { Destroy(one.gameObject); one = null; } SongLoop.iyagi = false; }
    AudioSource New() { var s = gameObject.AddComponent<AudioSource>(); s.ignoreListenerVolume = true; s.playOnAwake = false; s.loop = true; s.spatialBlend = 0; s.priority = 0; s.volume = 0; return s; }

    void Update()
    {
        float dt = Real.Dt; var iy = Iyagi.one; bool mal = iy && iy.Malhaneun && !Iyagi.game; talk = Mathf.MoveTowards(talk, mal ? 1 : 0, dt / (mal ? .5f : 1.8f)); ka = Mathf.MoveTowards(ka, a.clip ? 1 : 0, dt / 1.2f); kb = Mathf.MoveTowards(kb, 0, dt / 1.6f);
        float v = Big * loud * SongLoop.Keugi * Mathf.Lerp(1, Low, talk) * (Iyagi.game ? .8f : 1); a.volume = v * ka; b.volume = v * kb; if (kb <= 0 && b.isPlaying) b.Stop();
    }
}
