using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// 가만히 있을 때 하는 버릇. 머리 긁고, 코 훔치고, 발로 바닥 긁고, 기지개 켬. 주인공이랑 옆에 있는 애들한테 저절로 붙음
// 놀이하는 중이거나 뭘 만지는 중에는 안 함
public class Buri : MonoBehaviour
{
    Acting a; Toucher t; bool mine; float idle, wait; Coroutine now; int last = -1; Vector3 was;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void First() { SceneManager.sceneLoaded += (s, m) => All(); All(); }
    public static bool quiet;      // 따로 자세를 잡아 주는 장면에서는 켜 둠
    static void All() { quiet = false; var t = FindAnyObjectByType<Toucher>(); if (!t) return; foreach (var a in FindObjectsByType<Acting>(FindObjectsSortMode.None)) if (!a.GetComponent<Buri>() && !a.folk.hold) { var b = a.gameObject.AddComponent<Buri>(); b.a = a; b.t = t; b.mine = a.folk == t.body; b.wait = b.mine ? 3.5f : Random.Range(.8f, 4); } }

    static readonly Acting.Pose Behind = new Acting.Pose().Hip(.012f, -.012f, 0, -2, 0, 2).Back(-3, 0, -1, -3, 0, -2).Head(2, 0, 3).Hand(.045f, .60f, -.135f, -.045f, .585f, -.135f).Elbow(.9f, .9f, -.5f, -.5f).Foot(.02f, 0, 0, -.02f, 0, .03f).Tip(0, 0, 8, -12),
        Behind2 = new Acting.Pose().Hip(-.014f, -.012f, 0, -2, 0, -2).Back(-3, 0, 1, -3, 0, 2).Head(2, 0, -3).Hand(.045f, .60f, -.135f, -.045f, .585f, -.135f).Elbow(.9f, .9f, -.5f, -.5f).Foot(.02f, 0, 0, -.02f, 0, .03f).Tip(0, 0, 8, -12),
        Up = new Acting.Pose().Hip(0, .010f, .01f, -8).Back(-9, 0, 0, -9, 0, 0).Head(-12).Hand(.10f, 1.32f, -.02f, -.10f, 1.32f, -.02f).Elbow(1.6f, 1.6f, .4f, .4f).Foot(.02f, 0, 0, -.02f, 0, 0).Tip(14, 14, 8, -8),
        ScufA = new Acting.Pose().Hip(-.030f, -.022f, 0, 7, 6, -2).Back(7, 0, 2, 6, 0, 2).Head(16).Hand(.15f, .58f, -.02f, -.16f, .60f, .02f).Elbow(.6f, .6f).Foot(.02f, .010f, .15f, -.02f, 0, 0).Tip(-6, 0, 10, -10),
        ScufB = new Acting.Pose().Hip(-.030f, -.022f, 0, 7, -4, -2).Back(7, 0, 2, 6, 0, 2).Head(16).Hand(.16f, .59f, .03f, -.16f, .60f, .02f).Elbow(.6f, .6f).Foot(.03f, .012f, -.09f, -.02f, 0, 0).Tip(26, 0, 14, -10),
        Shoe = new Acting.Pose().Hip(.01f, -.315f, -.07f, 24, 4).Back(26, 0, 0, 18, 0, 0).Head(6).Hand(.085f, .11f, .20f, .015f, .11f, .20f).Elbow(1.0f, 1.0f, .5f, .5f).Foot(.03f, 0, .10f, -.05f, 0, -.05f).Tip(0, 22, 6, -14),
        Lazy = new Acting.Pose().Hip(.034f, -.018f, 0, 3, -6, 5).Back(4, 4, -4, 4, 4, -5).Head(4, 0, 4).Hand(.18f, .60f, .02f, -.15f, .62f, .04f).Elbow(.6f, .8f).Foot(.01f, 0, 0, -.05f, 0, .05f).Tip(0, 4, 6, -20);

    void Update()
    {
        if (!a || !a.folk) return; bool moving = a.folk.speed > .05f || (transform.position - was).sqrMagnitude > 1e-6f; was = transform.position; bool off = moving || t.walk.busy && (mine || !Solo()) || mine && t.Holding || Trip.Busy || Time.timeScale < .9f;
        if (quiet) { idle = 0; if (now != null) { StopCoroutine(now); now = null; a.hop = 0; a.folk.hop = 0; a.reachW = a.reachW2 = 0; } return; }
        if (off) { idle = 0; if (now != null) { StopCoroutine(now); now = null; if (!t.walk.busy || !mine) a.Off(); a.hop = 0; a.folk.hop = 0; } return; }
        if (now != null) return; if (a.want > 0) { idle = 0; return; } idle += Time.deltaTime; if (idle < wait) return; idle = 0; wait = mine ? Random.Range(3f, 6.5f) : Random.Range(1.2f, 4.5f); int k; var l = Je(a.name); do k = l[Random.Range(0, l.Length)]; while (k == last); last = k; now = StartCoroutine(Do(k));
    }
    // 애마다 하는 버릇. 0 머리 긁기 1 코 훔치기 2 발로 바닥 3 기지개 4 뒷짐 5 신발 6 콩콩
    static int[] Je(string who) => who switch { "deok" => new[] { 1, 2, 6 }, "hyun" => new[] { 4, 5, 1 }, "eun" => new[] { 4, 6, 5 }, "bora" => new[] { 2, 6, 3 }, "dong" => new[] { 0, 3, 1 }, "soon" => new[] { 6, 2, 5 }, "min" => new[] { 4, 0, 3 }, "yun" => new[] { 6, 5, 4 }, "chul" => new[] { 6, 2, 5 }, "boy" => new[] { 2, 0, 3, 5 }, _ => new[] { 0, 1, 2, 3, 4, 5, 6 } };
    // 주인공이 혼자 뭘 만지는 중이면 옆 애들은 하던 대로 함. 놀이 중이면 멈춤
    static Duel[] duels; static float seen; static bool Solo() { if (Real.Now > seen || duels == null) { seen = Real.Now + 5; duels = FindObjectsByType<Duel>(FindObjectsSortMode.None); } foreach (var d in duels) if (d && d.phase != "" && d.phase != null) return false; return true; }

    IEnumerator Over(float s, System.Action<float> f) { for (float x = 0; x < s; x += Time.deltaTime) { f(x / s); yield return null; } f(1); }
    Vector3 At(float x, float y, float z) => transform.rotation * new Vector3(x, y, z); void Snd(string n, float v, float p = 1) { if (mine) Sfx.Play(t.ear, n, v, p); }
    IEnumerator Do(int k)
    {
        if (k == 0) { a.Go(Lazy, 1.6f, .9f); yield return new WaitForSeconds(.3f); yield return Rub(() => a.Head.position + At(.05f, .235f, -.02f), 5, .016f, 14, 1.0f); yield return new WaitForSeconds(.5f); }      // 머리 긁기
        else if (k == 1) { yield return Rub(() => a.folk.Mouth + At(.02f, .035f, .015f), 2, .035f, 9, .5f); }      // 코 훔치기
        else if (k == 2) { for (int i = 0; i < Random.Range(3, 6); i++) { a.Go(i % 2 == 0 ? ScufA : ScufB, 3.2f, .85f); if (i > 0) Snd("sabak", .12f, 1.2f); yield return new WaitForSeconds(.34f); } }      // 발로 바닥 긁기
        else if (k == 3) { a.Go(Up, 1.7f, .8f); yield return new WaitForSeconds(1.5f); }      // 기지개
        else if (k == 4) { for (int i = 0; i < 4; i++) { a.Go(i % 2 == 0 ? Behind : Behind2, 1.1f, .9f); yield return new WaitForSeconds(1.1f); } }      // 뒷짐 지고 흔들흔들
        else if (k == 5) { a.Go(Shoe, 2.2f, .9f); yield return new WaitForSeconds(.7f); for (int i = 0; i < 4; i++) { a.Kick(15, i % 2 == 0 ? .5f : -.5f); a.Kick(18, i % 2 == 0 ? -.5f : .5f); Snd("sabak", .08f, 1.5f); yield return new WaitForSeconds(.28f); } }      // 신발 찍찍이 붙이기
        else { a.Go(Acting.Stand, 3, .8f); for (int i = 0; i < Random.Range(2, 4); i++) { yield return Over(.10f, u => a.folk.hop = -.02f * Mathf.Sin(u * Mathf.PI)); yield return Over(.30f, u => a.hop = .10f * Mathf.Sin(u * Mathf.PI)); a.hop = 0; Snd("step", .5f); a.Kick(1, -.5f); yield return new WaitForSeconds(.12f); } }      // 제자리에서 콩콩
        a.Off(); yield return new WaitForSeconds(.4f); now = null;
    }
    // 손을 갖다 대고 문지름
    IEnumerator Rub(System.Func<Vector3> at, int n, float wide, float hz, float sec)
    {
        var p = a.Palm; yield return Over(.32f, u => { float e = Mathf.SmoothStep(0, 1, u); a.reach = Vector3.Lerp(p, at(), e) + At(.05f, 0, .05f) * Mathf.Sin(u * Mathf.PI); a.reachW = Mathf.Min(1, e * 1.6f); }); float s = 0; yield return Over(sec, u => { s += Time.deltaTime * hz; a.reach = at() + At(wide * Mathf.Sin(s), 0, 0); a.reachW = 1; }); yield return Over(.30f, u => a.reachW = 1 - Mathf.SmoothStep(0, 1, u));
    }
}
