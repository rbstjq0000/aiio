using System.Collections;
using UnityEngine;

// 딴 데로 가는 길목이나 문. E를 누르면 걸어 나감
public class Road : Thing
{
    public string scene, spot, place; public Transform walk;      // walk는 걸어 나갈 자리
    public override Vector3 Mark => transform.position + Vector3.up * 1.5f;
    public override float Far(Vector3 who) { var d = who - transform.position; d.y = 0; return d.magnitude; }
    public override IEnumerator Use(Toucher t) { Trip.To(scene, spot, place, t.talk.font); if (walk) { var d = walk.position - t.transform.position; yield return t.Go(walk.position, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); } while (true) yield return null; }
}
