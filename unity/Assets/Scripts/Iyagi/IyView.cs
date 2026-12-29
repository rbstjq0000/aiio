#if DEVELOPMENT_BUILD || MAKCHA_TEST
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// 자리 고를 때 보는 사진. Iyagi.exe -iyagi 폴더 -view "Mun|Super" [-top "x z 반폭 높이;..."] [-eyes "x y z x y z 화각;..."]
// top은 그 높이에서 아래를 똑바로 내려다봄(위쪽이 +z, 오른쪽이 +x). 장면이 여럿이면 top이랑 eyes도 |로 나눔
public partial class IyTest
{
    static IEnumerator Views(Iyagi iy)
    {
        var sc = Arg("view", "").Split('|'); var top = Arg("top", "").Split('|'); var eye = Arg("eyes", "").Split('|'); iy.ui.gameObject.SetActive(false);
        for (int i = 0; i < sc.Length; i++)
        {
            yield return SceneManager.LoadSceneAsync(sc[i]); yield return new WaitForSecondsRealtime(.6f); foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) c.enabled = false; var main = Camera.main; var fc = Object.FindAnyObjectByType<FollowCam>(); if (fc) { fc.enabled = false; if (!main) main = fc.GetComponent<Camera>(); }
            float[] V(string s) => System.Array.ConvertAll(s.Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries), x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)); int k = 0;
            if (i < top.Length) foreach (var s in top[i].Split(';')) { if (s.Trim() == "") continue; var v = V(s); main.orthographic = true; main.orthographicSize = v[2]; main.nearClipPlane = .02f; main.transform.SetPositionAndRotation(new Vector3(v[0], v[3], v[1]), Quaternion.Euler(90, 0, 0)); yield return new WaitForSecondsRealtime(.25f); Pic($"top {sc[i]} {v[0]} {v[1]} {v[2]}"); yield return new WaitForSecondsRealtime(.15f); }
            main.orthographic = false; if (i < eye.Length) foreach (var s in eye[i].Split(';')) { if (s.Trim() == "") continue; var v = V(s); var p = new Vector3(v[0], v[1], v[2]); main.fieldOfView = v[6]; main.transform.SetPositionAndRotation(p, Quaternion.LookRotation(new Vector3(v[3], v[4], v[5]) - p)); yield return new WaitForSecondsRealtime(.25f); Pic($"eye {sc[i]} {k++}"); yield return new WaitForSecondsRealtime(.15f); }
        }
    }
}
#endif
