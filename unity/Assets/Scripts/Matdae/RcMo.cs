using UnityEngine;

// 무선 조종차 생김새랑 움직이는 데. 바퀴, 꺾이는 앞바퀴, 눌리는 용수철, 기우뚱하는 껍데기. 셈은 RcMom
[DefaultExecutionOrder(90)]
public class RcMo : MonoBehaviour
{
    public RcMom rc; public float gas, jo; public bool teo;      // 들려 있거나 셈이 없을 때도 가스를 밟으면 바퀴는 헛돎
    public Transform mom; readonly Transform[] ba = new Transform[4], chuk = new Transform[4], pal = new Transform[4], yong = new Transform[4]; Transform an; readonly float[] dol = new float[4]; float gak, heot, kiR, kiP; Vector3 anG, anV, was, wasV; public AudioSource so; public float Hoe => heot;

    // 모양은 blender/rc.py(rcx). 굽혀 나온 것은 앞뒤가 반대라 반 바퀴 돌려 씀
    static readonly Quaternion Ban = Quaternion.Euler(0, 180, 0);
    public static RcMo Make(int saek = 0)
    {
        var g = new GameObject("무선 조종차"); var o = g.AddComponent<RcMo>(); var s = Stuff.One; o.mom = s.Make("rcb", g.transform); o.mom.localRotation = Ban; o.an = s.Make("rcq", o.mom); o.an.localPosition = new Vector3(.034f, .027f, .098f);
        for (int i = 0; i < 4; i++)
        {
            bool ap = i < 2; var c = o.chuk[i] = new GameObject("축").transform; c.SetParent(g.transform, false); var b = o.ba[i] = new GameObject("바퀴").transform; b.SetParent(c, false); var w = s.Make(ap ? "rwf" : "rwr", b); var q = i % 2 == 0 ? Quaternion.identity : Ban; w.localRotation = q;
            o.pal[i] = s.Make(ap ? "rca0" : "rca1", g.transform); o.yong[i] = s.Make(ap ? "rcs0" : "rcs1", g.transform);
        }
        o.Nota(); o.Datda(); return o;
    }
    // 팔이랑 용수철을 바퀴 자리에 맞춰 잇기
    void Datda()
    {
        for (int i = 0; i < 4; i++)
        {
            bool ap = i < 2; float x = i % 2 == 0 ? 1 : -1, z = ap ? .130f : -.130f, c = chuk[i].localPosition.y; pal[i].localPosition = new Vector3(x * .034f, -.046f, z); pal[i].localRotation = Quaternion.Euler(0, 0, x * Mathf.Atan2(c + .046f, .081f) * Mathf.Rad2Deg) * (x > 0 ? Quaternion.identity : Ban);
            var a = mom.localRotation * new Vector3(-x * .046f, ap ? .015f : .039f, -z * (ap ? 1.008f : 1)); var b = new Vector3(x * (ap ? .076f : .074f), c + .005f, z); var d = a - b; yong[i].localPosition = a; yong[i].localRotation = Quaternion.FromToRotation(Vector3.up, d); yong[i].localScale = new Vector3(1, d.magnitude / (ap ? .060f : .078f), 1);
        }
    }
    void Nota() { for (int i = 0; i < 4; i++) { var a = RcMom_(i); chuk[i].localPosition = new Vector3(a.x, RcMom.Hub, a.z); } }
    static Vector3 RcMom_(int i) => new Vector3(i % 2 == 0 ? RcMom.Yeop : -RcMom.Yeop, 0, i < 2 ? RcMom.Ap : -RcMom.Ap);

    void LateUpdate()
    {
        float dt = Time.deltaTime; bool dat = rc != null; gak = dat ? rc.gak : Mathf.MoveTowards(gak, jo * 30, 210 * dt); heot = dat ? Mathf.Abs(rc.ba[2].dolV + rc.ba[3].dolV) * .5f * RcMom.R : Mathf.MoveTowards(heot, Mathf.Abs(gas) * (teo ? 8 : 5.5f), dt * 14); float l = 0, r = 0, f = 0, b = 0;
        for (int i = 0; i < 4; i++)
        {
            float c = dat ? rc.ba[i].c : -.006f; var a = RcMom_(i); float y = RcMom.Hub + c - (i < 2 ? .0100f : .0082f); chuk[i].localPosition = Vector3.Lerp(chuk[i].localPosition, new Vector3(a.x, y, a.z), 1 - Mathf.Exp(-40 * dt)); chuk[i].localRotation = Quaternion.Euler(0, i < 2 ? gak : 0, 0);
            if (dat) dol[i] = rc.ba[i].dol; else dol[i] = Mathf.Repeat(dol[i] + (i < 2 ? 0 : Mathf.Sign(gas) * heot / RcMom.R * Mathf.Rad2Deg * dt), 360); ba[i].localRotation = Quaternion.Euler(dol[i], 0, 0); if (i % 2 == 0) r += c; else l += c; if (i < 2) f += c; else b += c;
        }
        // 껍데기는 바퀴보다 조금 더 기울게. 작은 차라 그대로 두면 안 보임
        float k = 1 - Mathf.Exp(-18 * dt); kiR = Mathf.Lerp(kiR, Mathf.Clamp(Mathf.Atan2(l - r, RcMom.Yeop * 4) * Mathf.Rad2Deg * .8f, -7, 7), k); kiP = Mathf.Lerp(kiP, Mathf.Clamp(Mathf.Atan2(f - b - .0036f, RcMom.Ap * 4) * Mathf.Rad2Deg * .8f, -6, 6), k); mom.localRotation = Quaternion.Euler(kiP, 0, -kiR) * Ban; Datda(); Sori(dt);
        // 안테나. 차가 움직인 반대로 휘청했다가 몇 번 흔들리고 멎음
        if (dt > 0) { var v = (transform.position - was) / dt; var ac = (v - wasV) / dt; was = transform.position; wasV = v; if (ac.sqrMagnitude > 3600 || v.sqrMagnitude > 400) ac = Vector3.zero; ac = Quaternion.Inverse(mom.rotation) * ac; for (float h = Mathf.Min(dt, .05f); h > 0; h -= .008f) { float e = Mathf.Min(h, .008f); anV += (-anG * 620 - anV * 5 - new Vector3(ac.x, 0, ac.z) * 9) * e; anG += anV * e; } anG = Vector3.ClampMagnitude(anG, .7f); an.localRotation = Quaternion.Euler(anG.z * 57, 0, -anG.x * 57); }
    }

    // 모터 소리. 바퀴가 빨리 돌수록 높아짐. 가스를 떼면 기어 도는 소리만 작게 남았다 멎음
    float soK; void Sori(float dt)
    {
        if (!so) { if (heot < .15f || dt <= 0) return; var c = Sfx.Jin("rcmoto"); if (!c) return; so = gameObject.AddComponent<AudioSource>(); so.clip = c; so.loop = true; so.playOnAwake = false; so.spatialBlend = 1; so.dopplerLevel = .4f; so.rolloffMode = AudioRolloffMode.Linear; so.minDistance = 1.4f; so.maxDistance = 17; so.volume = 0; }
        bool nu = Mathf.Abs(rc != null ? rc.gas : gas) > .05f; float k = Mathf.Clamp01(heot / 1.1f) * (nu ? .34f : .15f); soK = Mathf.MoveTowards(soK, k, dt * (k > soK ? 2.6f : 1.5f)); so.volume = soK; so.pitch = Mathf.Lerp(so.pitch, .50f + heot * .135f + (nu ? .06f : 0), 1 - Mathf.Exp(-14 * dt)); if (soK > .002f) { if (!so.isPlaying) so.Play(); } else if (so.isPlaying) so.Pause();
    }

    // 조종기. 막대 둘은 누르는 대로 기욺. 왼쪽이 앞뒤, 오른쪽이 좌우
    public class Jogi { public Transform t, an; public readonly Transform[] mak = new Transform[2]; public void Nu(float gas, float jo, float dt) { float k = 1 - Mathf.Exp(-22 * dt); mak[0].localRotation = Quaternion.Slerp(mak[0].localRotation, Quaternion.Euler(gas * 25, 0, 0), k); mak[1].localRotation = Quaternion.Slerp(mak[1].localRotation, Quaternion.Euler(0, 0, -jo * 25), k); } }
    public static Jogi Jojonggi(Transform up)
    {
        var s = Stuff.One; var o = new Jogi { t = new GameObject("무선 조종기").transform }; o.t.SetParent(up, false); s.Make("rjg", o.t).localRotation = Ban;
        for (int i = 0; i < 2; i++) { var m = o.mak[i] = new GameObject("막대").transform; m.SetParent(o.t, false); m.localPosition = new Vector3(i == 0 ? -.048f : .048f, .023f, .001f); s.Make("rjm", m).localRotation = Ban; }
        o.an = new GameObject("안테나").transform; o.an.SetParent(o.t, false); o.an.localPosition = new Vector3(0, .018f, .067f); o.an.localRotation = Quaternion.Euler(28, 0, 0); s.Make("rja", o.an); return o;
    }
}
