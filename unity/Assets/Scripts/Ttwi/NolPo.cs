using UnityEngine;
using Q = Ttwigi.TamNol;

// 여러 놀이가 같이 쓰는 몸짓. NolMom에 얹어서 씀. 만세, 손뼉, 시무룩, 구경, 뒷짐, 머리 긁기
public static class NolPo
{
    static float Sd(int i) => i == 0 ? 1 : -1; static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float Sn(float x) => Mathf.Sin(x);

    // 만세 하면서 팔짝팔짝. si는 애마다 다른 박자, high는 뛰는 높이
    public static void Manse(this NolMom m, float si = 0, float high = .17f, float ieo = .16f) => m.Jja((q, dt) =>
    {
        const float T = .47f; float u = Mathf.Repeat((q.Sec + si) / T, 1), a = Mathf.Clamp01((u - .30f) / .70f), y = 4 * a * (1 - a), sq = u < .30f ? Sn(u / .30f * Mathf.PI) : 0, k = S(q.Sec / .14f);
        q.nul = (.055f * y * (a < .5f ? 1 : .3f) - .06f * sq) * k; q.Eong(0, (high * y - .080f * sq) * k, .01f); q.Deung(3 + 9 * sq - 9 * y, 5 * Sn((q.Sec + si) * 6.7f)); q.Gogae(-11 * y + 3 * sq, 0, 7 * Sn((q.Sec + si) * 6.7f)); for (int i = 0; i < 2; i++) { float s = Sd(i), w = .16f * Sn((q.Sec + si) * 26.7f + i); q.Bal(i, .045f, high * y * k, (.03f - .05f * y) * s, 38 * y, 14, .32f); q.Pal(i, new Vector3((.50f + .20f * sq) * s, .90f - .55f * sq, .10f), new Vector3((.20f + w) * s, .97f, .06f + .2f * sq), k); }
    }, null, ieo);

    // 손뼉. 가슴 앞에서 두 손바닥이 진짜로 맞음
    public static void Baksu(this NolMom m, float si = 0, float ieo = .24f)
    {
        float was = 0; m.Jja((q, dt) => { float t = q.Sec + si, b = Mathf.Abs(Sn(t * 11)); q.Eong(.012f * Sn(t * 5.5f), -.014f + .014f * b, 0); q.Deung(5 + 2 * b, 0, 3 * Sn(t * 5.5f)); q.Gogae(-3 + 4 * b, 0, 5 * Sn(t * 5.5f)); }, (q, dt) =>
        {
            float t = q.Sec + si, w = Mathf.Abs(Sn(t * 11)), k = S(q.Sec / .22f); var c = q.Spot(Jase.Chest, new Vector3(0, .055f, .235f)); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Son(i, c + q.To(s * (.004f + .105f * w), .01f * i, 0), q.To(-s, 0, .06f), q.To(-.10f * s, .72f, .69f), 0, q.To(.75f * s, -.65f, -.2f)); }
            if (Sn(t * 11) * was < 0 && k > .9f) Sfx.Play(m.Ear, "clap", .10f, Random.Range(.95f, 1.15f)); was = Sn(t * 11);
        }, ieo);
    }

    // 시무룩. 어깨가 처지고 고개를 떨굼
    public static void Simuruk(this NolMom m, float si = 0, float ieo = .45f) => m.Jja((q, dt) =>
    {
        float k = S(q.Sec / .5f), b = Sn((q.Sec + si) * 1.9f), h = Mathf.Exp(-Mathf.Pow((q.Sec - .75f) / .28f, 2)); q.Eong(.03f, -.020f - .010f * k, -.012f); q.Deung(16 * k + 1.6f * b - 7 * h, 0, 3); q.Gogae((25 * k + b) - 16 * h, 6 * Sn((q.Sec + si) * .9f) * k, -3); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Bal(i, .03f, 0, .025f * s, 0, i == 0 ? 6 : 16); q.Pal(i, new Vector3(.13f * s, -1, .22f * k + .05f * h), new Vector3(.03f * s, -1, .30f * k), 1); }
    }, null, ieo);

    // 구경. 짝다리로 서서 까딱까딱. jup은 고개를 빼고 보는 정도
    public static void Gugyeong(this NolMom m, float si = 0, float jup = .5f, float ieo = .3f) => m.Jja((q, dt) =>
    {
        float t = q.Sec + si; q.Eong(.030f * Mathf.Clamp(2.4f * Sn(t * .62f), -1, 1), -.012f, -.02f * jup); q.Deung(4 + 9 * jup + 1.2f * Sn(t * 2.3f), 3 * Sn(t * .7f), -2 * Mathf.Clamp(2.4f * Sn(t * .62f), -1, 1)); q.Gogae(-7 * jup, 0, 3 * Sn(t * .9f)); q.Bal(0, .035f, 0, .03f, 0, 10); q.Bal(1, .035f, 0, -.02f, 0, 14);
    }, null, ieo);

    // 주먹 흔들며 응원
    public static void Eungwon(this NolMom m, float si = 0, float ieo = .22f) => m.Jja((q, dt) =>
    {
        float t = q.Sec + si, w = Sn(t * 12.5f), h = Mathf.Max(0, w); q.Eong(0, -.030f + .036f * h, 0); q.Deung(8 - 5 * h, 8, 0); q.Gogae(-8 * h, -4, 4 * Sn(t * 6.2f)); q.Kkachi(0, .035f, .02f, .035f * h); q.Kkachi(1, .035f, -.02f, .035f * h); q.Pal(0, new Vector3(.45f, .50f + .45f * h, .30f), new Vector3(.08f, 1, .10f - .25f * (1 - h)), 1); q.Pal(1, new Vector3(-.42f, -.82f, -.18f), new Vector3(-.08f, .12f + .15f * h, 1), 1);
    }, null, ieo);

    // 뒤통수 긁적
    public static void Geukjeok(this NolMom m, float si = 0, float ieo = .3f) => m.Jja((q, dt) =>
    {
        q.Eong(.02f, -.012f, 0); q.Deung(7, -5, 3); q.Gogae(9, 10, 8); q.Pal(1, new Vector3(-.16f, -1, .06f), new Vector3(-.05f, -1, .2f), 1);
    }, (q, dt) => { float w = Sn(q.Sec * 19) * S(q.Sec / .3f); q.Son(0, q.Spot(Jase.Head, new Vector3(.075f + .012f * w, .145f + .010f * w, -.120f)), q.Turn(Jase.Head) * new Vector3(-.42f, -.42f, .8f), q.Turn(Jase.Head) * new Vector3(-.75f, .65f, .1f), .30f, q.To(1, .35f, .1f)); }, ieo);
}
