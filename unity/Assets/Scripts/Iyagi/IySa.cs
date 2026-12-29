using System.Collections;
using UnityEngine;

// 걸상에 앉아 신문 보는 아저씨. 부르면 신문을 내리고 보고, 볼일이 끝나면 도로 올림. 가끔 신문을 탁 털어서 폄
public partial class Iyagi
{
    Baeu ajae; Leaf shin; float shinK, shinTo, shinJ, shinT; [System.NonSerialized] public float jolK, jolTo;      // 졸음. 신문이 내려오고 고개가 꾸벅거림
    const float ShinW = .60f, ShinH = .425f;
    void Sajang(float x, float z, float yaw)
    {
        var b = Find("오락실"); if (!b) { b = Spawn("ajeo3", "오락실"); if (!b) return; Enlist(b); } b.big = true; b.body = "의자"; ajae = b; shinK = shinTo = 1; shinJ = 0; shinT = 6; var q = Quaternion.Euler(0, yaw, 0); b.transform.SetPositionAndRotation(new Vector3(x, Here_ + .15f, z), q); Stool_(new Vector3(x, Here_, z) - q * Vector3.forward * .045f);
        // 밖에서 보이는 쪽이 앞. 두 쪽이 가운데서 접히고, 접힌 데가 바깥으로 나감
        shin = Leaf.Make("펴 든 신문", Pm("신문2", .04f), Pm("신문", .04f), 14, 6, (u, v) => { float a = (u - .5f) * 2, f = (Mathf.Lerp(34, 13, shinK) + 5 * shinJ) * Mathf.Deg2Rad, r = Mathf.Abs(a) * ShinW * .5f, w = (1 - shinK * .5f) * .010f * Mathf.Sin(a * 4 + v * 3) + .016f * shinJ * Mathf.Sin(v * 5 + a * 2); return new Vector3(Mathf.Sign(a) * r * Mathf.Cos(f), (.5f - v) * ShinH - .012f * (1 - a * a) * (1 - v), r * Mathf.Sin(f) + .020f * a * a * v + w); });
        Keep_(shin.transform, null); var late = new GameObject("신문 보기").AddComponent<Late>(); left.Add(late.gameObject); late.go = Sinmun_; Sinmun_();
    }
    IEnumerator Sinmun(string k) { if (!ajae) yield break; if (k == "털기") { shinJ = 1; Sfx.Play(ajae.ear, "rustle", .5f, .9f); yield break; } shinTo = k == "올림" ? 1 : 0; Sfx.Play(ajae.ear, "rustle", .4f, shinTo > 0 ? 1.1f : .95f); yield return Wait(.42f, false); }
    void Sinmun_()
    {
        if (!ajae || !shin) return; float dt = Time.deltaTime, t = Time.time; jolK = Mathf.MoveTowards(Mathf.Clamp01(jolK), jolTo, dt * (jolTo > 0 ? .16f : 5)); float kk = jolK * jolK, bow = kk * (.5f + .5f * Mathf.Pow(Mathf.Abs(Mathf.Sin(t * .75f)), 3)); shinK = Mathf.MoveTowards(shinK, shinTo * (1 - .55f * kk), dt * 2.6f); shinJ = Mathf.MoveTowards(shinJ, 0, dt * 3.4f); if (shinTo > .5f && jolK < .1f && !ajae.Saying && (shinT -= dt) < 0) { shinT = Random.Range(7, 13f); shinJ = 1; Sfx.Play(ajae.ear, "rustle", .22f, Random.Range(.85f, 1)); }
        var z = ajae.transform; var m = ajae.man; float k = Ease_(shinK), say = ajae.Saying ? 1 : 0; var c = Vector3.Lerp(new Vector3(0, .585f, .325f), new Vector3(0, .985f, .385f), k) + new Vector3(.003f * Mathf.Sin(t * .9f), .004f * Mathf.Sin(t * 1.7f) + .020f * shinJ + say * .004f * Mathf.Sin(t * 13), 0);
        shin.transform.SetPositionAndRotation(z.TransformPoint(c), z.rotation * Quaternion.Euler(Mathf.Lerp(66, 13, k) - 7 * shinJ, 0, 0) * Quaternion.Euler(0, 180, 0)); shin.Draw(); if (!m) return;
        // 두 손이 양쪽 가장자리 조금 아래를 쥠
        m.left = shin.transform.TransformPoint(shin.f(.985f, .66f)); m.right = shin.transform.TransformPoint(shin.f(.015f, .66f)); m.leftW = m.rightW = 1; m.lookW = 1; var to = ajae.see && ajae.see != ajae ? ajae.see.Top : me ? me.Top : z.TransformPoint(0, 1, 2); m.look = Vector3.Lerp(Vector3.Lerp(to + Vector3.up * say * .05f * Mathf.Sin(t * 9), z.TransformPoint(.10f * Mathf.Sin(t * .8f), .98f, .60f), k), z.TransformPoint(.03f, .30f, .42f), bow); if (jolK > .02f) ajae.Face(kk > .3f ? 1 : 0);
    }
}
