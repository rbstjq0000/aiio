using System;
using System.Collections.Generic;
using UnityEngine;

// 손에 든 물건을 진짜 손에 맞춤. 손은 준 자리에 조금 늦게 가서, 놀이가 셈한 자리에 그냥 두면 손이랑 따로 놂
// 놀이가 부른 장에만 듣고, 안 부르면 저절로 풀림
[DefaultExecutionOrder(54)]
public class Kkida : MonoBehaviour
{
    Momjit mom; readonly int[] bf = { -9, -9 }, uf = { -9, -9 }, wf = { -9, -9 }; readonly bool[] b = new bool[2], u = new bool[2], w = new bool[2]; readonly float[] wv = new float[2]; readonly List<Action> dwi = new List<Action>();
    static Kkida Of(Component c) { var m = c ? c.GetComponentInChildren<Momjit>() : null; if (!m) return null; if (!m.TryGetComponent<Kkida>(out var k)) { k = m.gameObject.AddComponent<Kkida>(); k.mom = m; m.gameObject.AddComponent<KkidaD>().k = k; } return k; }

    // 손바닥이 볼 쪽(몸 기준). 0이 오른손
    public static void Bada(Component c, int i, Vector3 v) { var k = Of(c); if (!k) return; k.mom.Son[i] = v; k.bf[i] = Time.frameCount; }
    // 손끝을 위로 세워서 손바닥으로 누름
    public static void Mil(Component c, int i) { var k = Of(c); if (k) k.uf[i] = Time.frameCount; }
    // 손가락 쥔 정도
    public static void Jwi(Component c, int i, float v) { var k = Of(c); if (!k) return; k.mom.Want[i] = k.wv[i] = v; k.wf[i] = Time.frameCount; k.w[i] = true; }
    // 이번 장에 손이 다 움직인 다음 한 번
    public static void Dwi(Component c, Action f) { var k = Of(c); if (k) k.dwi.Add(f); else f(); }
    // 엄지랑 검지 사이
    public static Vector3 Jip(Component c, int i = 0) => Of(c).mom.Pinch(i);
    // 막대기. 끝은 그대로 두고 손가락 사이를 지나게 기울임. mid는 끝에서 물건 원점까지, dir은 원래 가려던 쪽, an은 손바닥 쪽으로 더 넣는 몫
    public static void Makdae(Component c, int i, Transform t, Vector3 tip, Vector3 dir, float mid, float an = 0) => Dwi(c, () => { if (!t) return; var g = Vector3.Lerp(Jip(c, i), Of(c).mom.Hand(i), an); var d = Vector3.RotateTowards(dir, (g - tip).normalized, .7f, 0); t.position = tip + d * mid; t.rotation = Quaternion.FromToRotation(dir, d) * t.rotation; });
    // 물건에서 본 자리 at이 손가락 사이에 오게 옮김
    public static void Butim(Component c, int i, Transform t, Vector3 at) => Dwi(c, () => { if (t) t.position += Vector3.ClampMagnitude(Jip(c, i) - (t.position + t.rotation * at), .12f); });

    // 관절까지 다 고친 뒤 진짜 입술이 있던 데(지난 장, 몸 기준). 고개를 많이 젖히면 놀이가 셈한 입이랑 몇 cm씩 다름
    public static Vector3 Ip(FolkAnim f, out Vector3 way) { var n = Nyam.Of(f); if (!f.TryGetComponent<KkidaIp>(out var k)) { k = f.gameObject.AddComponent<KkidaIp>(); k.n = n; } if (k.f < Time.frameCount - 2) { way = n.Way; return n.Lips; } way = f.transform.TransformDirection(k.w); return f.transform.TransformPoint(k.p); }

    void LateUpdate()
    {
        for (int i = 0; i < 2; i++)
        {
            int n = Time.frameCount; float s = Time.deltaTime * 7; bool on = bf[i] == n; if (on) b[i] = true; if (b[i]) { mom.SonW[i] = on ? Mathf.MoveTowards(mom.SonW[i], 1, s) : 0; b[i] = on; }
            on = uf[i] == n; if (on) u[i] = true; if (u[i]) { mom.Up[i] = Mathf.MoveTowards(mom.Up[i], on ? 1 : 0, s); u[i] = on || mom.Up[i] > 0; } if (w[i] && wf[i] < n) { mom.Want[i] = Momjit.Auto; w[i] = false; } else if (w[i]) mom.Want[i] = wv[i];      /* Sonjit(53)이 지운 것을 도로 적음 */
        }
    }
    public void Na() { foreach (var f in dwi) f(); dwi.Clear(); }
}
// 뼈가 다 움직인 뒤, 관절이랑 손 맞춤(94, 95) 앞
[DefaultExecutionOrder(92)] public class KkidaD : MonoBehaviour { public Kkida k; void LateUpdate() => k.Na(); }
[DefaultExecutionOrder(98)] public class KkidaIp : MonoBehaviour { public Nyam n; public Vector3 p, w; public int f = -9; void LateUpdate() { p = transform.InverseTransformPoint(n.Lips); w = transform.InverseTransformDirection(n.Way); f = Time.frameCount; } }
