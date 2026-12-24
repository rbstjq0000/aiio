using UnityEngine;

// 노래 한 곡 틀고 잠깐 쉬었다가 다시
[RequireComponent(typeof(AudioSource))]
public class SongLoop : MonoBehaviour
{
    public float first = 2, gapMin = 6, gapMax = 14;
    AudioSource a; float wait;

    void Start() { a = GetComponent<AudioSource>(); wait = first; }

    void Update()
    {
        if (a.isPlaying) return;
        wait -= Time.deltaTime;
        if (wait > 0) return;
        a.Play(); wait = Random.Range(gapMin, gapMax);
    }
}
