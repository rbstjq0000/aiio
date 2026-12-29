#if PAENG
using System.Collections;
using UnityEngine;

// 팽이만 해 보는 파일. 켜면 문방구 앞에서 바로 덕배랑 붙음. Esc로 나왔으면 E로 다시
public class PaengPan : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Go() => new GameObject("팽이만").AddComponent<PaengPan>();
    IEnumerator Start()
    {
        var t = FindAnyObjectByType<Toucher>(); var p = FindAnyObjectByType<Paeng>(); t.things = new Thing[] { p }; foreach (var m in FindObjectsByType<Menu>(FindObjectsSortMode.None)) m.gameObject.SetActive(false); var cc = t.GetComponent<CharacterController>(); cc.enabled = false; var at = p.stage.TransformPoint(new Vector3(-p.stand - .25f, 0, 0)); at.y = t.transform.position.y; t.transform.SetPositionAndRotation(at, Quaternion.Euler(0, p.stage.eulerAngles.y + 90, 0)); cc.enabled = true; yield return new WaitForSeconds(.6f); t.StartCoroutine(t.Run(p));
    }
}
#endif
