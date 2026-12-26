using UnityEngine;

// 노래 한 곡 틀고 잠깐 쉬었다가 다시. 노래 옆에 그 장소 소리(Audio/Resources/jari/장면이름)도 작게 깖
[RequireComponent(typeof(AudioSource))]
public class SongLoop : MonoBehaviour
{
    public float first = 2, gapMin = 6, gapMax = 14;
    AudioSource a; float wait;

    public static bool maemi;      // 7월부터 켜면 바깥 장면에 매미가 겹침
    AudioSource jari, bug;

    void Start()
    {
        a = GetComponent<AudioSource>(); wait = first; if (name != "노래") return;
        var here = gameObject.scene.name.ToLowerInvariant(); jari = Bed(here); if (maemi && (here == "super" || here == "mun" || here == "nol" || here == "dan")) bug = Bed("maemi");
    }

    AudioSource Bed(string n)
    {
        var c = Resources.Load<AudioClip>("jari/" + n); if (!c) return null;
        var s = gameObject.AddComponent<AudioSource>(); s.clip = c; s.loop = true; s.spatialBlend = 0; s.priority = 200; s.volume = 0; s.Play(); return s;
    }

    void Update()
    {
        if (jari && jari.volume < 1) jari.volume = Mathf.MoveTowards(jari.volume, 1, Time.deltaTime * .5f); if (bug && bug.volume < 1) bug.volume = Mathf.MoveTowards(bug.volume, 1, Time.deltaTime * .3f);
        if (a.isPlaying) return;
        wait -= Time.deltaTime;
        if (wait > 0) return;
        a.Play(); wait = Random.Range(gapMin, gapMax);
    }
}
