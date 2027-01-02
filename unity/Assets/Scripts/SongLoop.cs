using System.Collections.Generic;
using UnityEngine;

// 장소마다 곡을 깖(Audio/Resources/bgm). 한 곡 틀고 잠깐 쉬었다가 다음 곡. 놀이가 붙으면 놀이 곡으로 갈아탐. 그 장소 소리(jari)도 작게 깖
// 곡 파일은 저장소에 안 올림(다시 퍼뜨리면 안 되는 곡들). 파일이 없으면 그 장면에 원래 있던 노래가 나옴
// 크기는 '노래' 소리통 것을 그대로 따라감. 놀이나 오락기가 그걸 줄이면 새 곡도 같이 줄어듦
[RequireComponent(typeof(AudioSource))]
public class SongLoop : MonoBehaviour
{
    public float first = 2, gapMin = 6, gapMax = 14;
    AudioSource a; float wait;

    public static bool iyagi;      // 이야기에서는 노래를 대본이 고름(IyNorae). 여기선 장소 소리만
    public static float jam = 1;      // 군대놀이에서는 노래 대신 행진 북이 깔려서 잦아듦(GunSori)
    public static float Keugi => (one ? one.a.volume : .5f) * Seoljeong.Norae * jam;
    float Vol => a.volume * Seoljeong.Norae * jam;
    public static bool maemi;      // 7월부터 켜면 바깥 장면에 매미가 겹침
    AudioSource jari, bug;

    // 장소 곡. 둘이면 번갈아. 여기 없는 데(교실, 오락실, PC방)는 예전 노래
    static readonly Dictionary<string, string[]> Songs = new Dictionary<string, string[]> { { "super", new[] { "sakura" } }, { "mun", new[] { "mouse" } }, { "nol", new[] { "hammock" } }, { "dan", new[] { "haebaragi", "gita" } }, { "jip", new[] { "room", "gita" } } };
    // 앉아서 살살 하는 놀이는 개구리 피아노, 나머지 붙는 놀이는 장난감 행진곡
    static readonly HashSet<string> Light = new HashSet<string> { "Gong", "Dalgo", "Bi", "Yoyo", "Hak", "Jiu", "Morae", "Gongchaek" };
    static readonly Dictionary<string, int> turn = new Dictionary<string, int>(); static SongLoop one;
    readonly List<AudioClip> list = new List<AudioClip>(); AudioSource song, game, box; float songK, gameK, idle; string here = ""; Duel[] duels; Ddak[] ddaks; bool held;

    void Start()
    {
        a = GetComponent<AudioSource>(); wait = first; if (name == "새") { Destroy(gameObject); return; } if (name != "노래") return;
        // 장면에 들어 있던 옛 바람(쉬이이 하는 잡음)이랑 새(삐이 하는 소리)는 컴퓨터로 만든 것이라 치움(2027-01-01 사용자: "화이트노이즈랑 이상한 외계인소리"). 장소 소리는 진짜 녹음(jari)만
        foreach (var r in gameObject.scene.GetRootGameObjects()) if (r.name == "바람" && r.TryGetComponent<AudioSource>(out _)) Destroy(r);
        one = this; here = gameObject.scene.name.ToLowerInvariant(); if (here == "danji") here = "dan"; jari = Bed(here); if (maemi && (here == "super" || here == "mun" || here == "nol" || here == "dan")) bug = Bed("maemi");
        if (Songs.TryGetValue(here, out var names)) foreach (var n in names) { var c = Resources.Load<AudioClip>("bgm/" + n); if (c) list.Add(c); }
        if (list.Count == 0 && a.clip) list.Add(a.clip); a.Stop(); song = Pipe(false);
        duels = FindObjectsByType<Duel>(FindObjectsInactive.Include, FindObjectsSortMode.None); ddaks = FindObjectsByType<Ddak>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }

    AudioSource Bed(string n)
    {
        var c = Resources.Load<AudioClip>("jari/" + n); if (!c) return null;
        var s = gameObject.AddComponent<AudioSource>(); s.clip = c; s.loop = true; s.spatialBlend = 0; s.priority = 200; s.volume = 0; s.Play(); return s;
    }
    AudioSource Pipe(bool loop) { var s = gameObject.AddComponent<AudioSource>(); s.ignoreListenerVolume = true; s.playOnAwake = false; s.loop = loop; s.spatialBlend = 0; s.priority = 0; s.volume = 0; return s; }

    // 옛 물건을 찾았을 때 부름. 오르골이 한 번 나오고 하던 노래로 돌아감
    public static void Orgel()
    {
        if (!one) return; var c = Resources.Load<AudioClip>("bgm/orgel"); if (!c) return; if (!one.box) one.box = one.Pipe(false); one.box.clip = c; one.box.volume = one.Vol; one.box.Play();
    }

    // 지금 붙은 놀이 곡. 자리로 걸어가는 동안은 아직
    string Now()
    {
        foreach (var d in duels) if (d && d.phase != "" && d.phase != "걸어감") return Light.Contains(d.GetType().Name) ? "frog" : "toys";
        foreach (var d in ddaks) if (d && d.phase != "" && d.phase != "걸어감") return "toys"; return "";
    }

    void Update()
    {
        // 곡이 나오는 동안은 장소 소리를 줄임. 안 줄이면 노래만큼 커서 묻힘(재 보니 상가에서 노래 .036, 장소 소리 .034)
        float bed = iyagi || Plays(song) || Plays(game) || Plays(box) ? .45f : 1;
        if (jari) jari.volume = Mathf.MoveTowards(jari.volume, bed, Time.deltaTime * .5f); if (bug) bug.volume = Mathf.MoveTowards(bug.volume, bed, Time.deltaTime * .3f);
        if (iyagi && here != "") { foreach (var q in new[] { song, game }) if (q && q.isPlaying) q.Stop(); if (box && box.isPlaying) box.volume = Vol; held = false; return; }
        bool busy = here != "" && Mix();
        var s = song ? song : a; if (busy || s.isPlaying) return;
        wait -= Time.deltaTime;
        if (wait > 0) return;
        if (song) { if (list.Count == 0) return; turn.TryGetValue(here, out int i); song.clip = list[i % list.Count]; turn[here] = i + 1; songK = 1; song.volume = Vol; }
        s.Play(); wait = Random.Range(gapMin, gapMax);
    }

    static bool Plays(AudioSource s) => s && s.isPlaying;

    // 노래, 놀이 곡, 오르골을 서로 비켜 줌. 놀이 곡이나 오르골이 나오는 동안은 true
    bool Mix()
    {
        float dt = Time.unscaledDeltaTime; var want = Now();
        if (want != "" && !(game && game.isPlaying)) { var c = Resources.Load<AudioClip>("bgm/" + want); if (c) { if (!game) game = Pipe(true); game.clip = c; gameK = 0; game.volume = 0; game.Play(); } }
        idle = want != "" ? 0 : idle + dt; bool play = game && game.isPlaying, ring = box && box.isPlaying;
        if (play) { gameK = Mathf.MoveTowards(gameK, idle > .5f || ring ? 0 : 1, dt / (idle > .5f ? 1.4f : .7f)); game.volume = Vol * gameK; if (idle > .5f && gameK <= 0) { game.Stop(); play = false; } }
        if (ring) box.volume = Vol;
        bool hush = play && idle <= .5f || ring;
        songK = Mathf.MoveTowards(songK, hush ? 0 : 1, dt / (hush ? .7f : 1.6f)); song.volume = Vol * songK;
        if (hush && songK <= 0 && song.isPlaying) { song.Pause(); held = true; } else if (!hush && held) { song.UnPause(); held = false; }
        return hush || play;
    }
}
