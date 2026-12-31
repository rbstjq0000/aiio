#if DEVELOPMENT_BUILD || MAKCHA_TEST
using System.Collections;
using System.IO;
using UnityEngine;

// 시험용. 받은 동작이 우리 애들 몸에서 어떻게 보이나. -dongbogi "이름,이름" 이면 한 동작에 여덟 장씩 찍음
public class DongBogi : MonoBehaviour
{
    public static IEnumerator Run(Iyagi iy, string dir, string list, string who)
    {
        yield return new WaitForSeconds(.5f); var a = who.Split(','); var l = new System.Collections.Generic.List<Baeu>(); foreach (var n in a) { var b = iy.Find(n); if (b) { b.still = true; l.Add(b); b.Look((Vector3?)null); if (b.jit) b.jit.enabled = false; } } foreach (var b in Iyagi.All) if (!l.Contains(b)) foreach (var r in b.GetComponentsInChildren<Renderer>()) r.enabled = false;
        for (int i = 0; i < l.Count; i++) { l[i].firm = true; l[i].transform.SetPositionAndRotation(new Vector3(4.2f + i * .85f, l[i].transform.position.y, 3.4f), Quaternion.Euler(0, 200, 0)); }
        var c = Camera.main; c.GetComponent<FollowCam>().enabled = false; float mid = 4.2f + (l.Count - 1) * .425f; int k = 0;
        foreach (var n in list.Split(','))
        {
            var d = Dongjak.Get(n); if (d == null) { Debug.Log("[동작] 없음 " + n); continue; } foreach (var b in l) { b.folk.DongEnd(); } yield return new WaitForSeconds(.6f); foreach (var b in l) b.folk.Dong(n, d.time + .6f);
            for (int i = 0; i < 8; i++) { yield return new WaitForSeconds(d.time / 8.5f); foreach (var b in l) b.transform.rotation = Quaternion.Euler(0, 200, 0); c.transform.position = new Vector3(mid, 1.15f, .9f); c.transform.LookAt(new Vector3(mid, .85f, 3.4f)); c.fieldOfView = 34; yield return new WaitForEndOfFrame(); var x = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(dir, $"dg_{k:00}_{i}_{n}.jpg"), x.EncodeToJPG(88)); Destroy(x); } k++;
        }
        Application.Quit();
    }
}
public partial class Iyagi { public IEnumerator DongBogi_(string dir, string list, string who) { yield return Go("Nol", 5, 1, 0); foreach (var n in who.Split(',')) Come(new[] { n, "5", "3", "180" }); black = false; ui.Wipe(); yield return ui.Dark(false, .1f); yield return DongBogi.Run(this, dir, list, who); } }
#endif
