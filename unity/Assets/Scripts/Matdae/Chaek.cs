using System.Collections;
using UnityEngine;

// 교실 책상에 마주 앉아서 하는 놀이의 바탕. 의자 빼고 앉기, 옆에서 보는 자리
// 판(stage)은 책상 윗면 한가운데. x가 덕배 쪽, 내 오른쪽이 -z
public abstract class Chaek : Noli
{
    public Transform chair0, chair1; Vector3 c0; protected override Acting.Pose Rest => Hak.Idle_; protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(stand + .02f, 0, -.55f) }; protected override float Big => .70f;
    protected override void Set() { c0 = chair0 ? chair0.localPosition : Vector3.zero; }
    protected override void Side(float sec) => cam.To(new Vector3(-.05f, .62f, SideZ), new Vector3(0, .24f, 0), 42, sec); protected virtual float SideZ => -1.55f;      // 앉는 거랑 끝난 걸 옆에서
    protected IEnumerator SitDown()
    {
        phase = "앉기"; var w0 = foot[0]; him.Go(Hak.Idle_, 2.4f, .85f); if (Mathf.Abs(w0.z) > .05f) { Side(.9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); if (chair0) chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); if (chair0) chair0.localPosition = c0; Snd("press", .4f); } else me.Go(Hak.Idle_, 2.4f, .85f);
    }
    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    protected override void Wipe() { pace = 1; hud.bigX = 0; if (chair0) chair0.localPosition = c0; me.reachW = me.reachW2 = him.reachW = him.reachW2 = 0; hud.Tag(); hud.Bar(0, -1); hud.Bar(1, -1); }
    protected static void Fingers(Acting a, float r, float l, float crisp = 0, float up = 0) { var m = a.GetComponentInChildren<Momjit>(); if (!m) return; m.Want[0] = r; m.Want[1] = l; m.crisp = crisp; m.Up[0] = m.Up[1] = up; }
}
