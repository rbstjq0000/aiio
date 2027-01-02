#if EOL && MAKCHA_TEST
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 시험 dongS=ttul: 걸어서 갈 수 있는 자리를 다 훑어서, 막는 상자는 없는데 보이는 모형에 몸이 박히는 데를 찾음. 그림으로 보기는 ttul.py
public partial class Iyagi
{
    // dongW가 dam일 때. 걸어 다니는 데마다 여덟 쪽으로 넘거나 오를 수 있나 재고, 몸 막이(4번 켜)가 없을 때랑 견줌. 넘어간 데서 도로 나올 수 있나도 봄
    void NeolbiHulteo()
    {
        var ja = new List<(float s, Vector3 p)>(); foreach (var r in MakTeul[scene]) for (float x = r.x + .3f; x < r.y; x += .3f) for (float z = r.z + .3f; z < r.w; z += .3f) { var p = new Vector3(x, Here_, z); if (!Pyeong(p)) continue; float s = 0; for (int k = 0; k < 24; k++) { var q = p + Quaternion.Euler(0, k * 45 + k / 8 * 15, 0) * Vector3.forward * (.7f + k / 8 * .5f); if (Pyeong(q) && Gil.Line(p, q)) s++; } float mi = 9; foreach (var m in munDa) mi = Mathf.Min(mi, Ground(m.jip - p).magnitude); foreach (var t in boy.things) if (t && Ground(t.transform.position - p).magnitude < 1.1f) s -= 3; ja.Add((s - Mathf.Max(0, mi - 2) * .3f - (mi < 1.3f ? 6 : 0), p)); } ja.Sort((a, b) => b.s.CompareTo(a.s)); for (int i = 0; i < 6 && i < ja.Count; i++) Note($"넓은 자리 {scene} {ja[i].p.x:0.0}/{ja[i].p.z:0.0} 점 {ja[i].s:0.0}"); foreach (var m in moimJari) Note($"모임 자리 {scene} {m.at.x:0.0}/{m.at.z:0.0} {m.w}");
        bool Pyeong(Vector3 p) { float y = Gil.Floor(p, Here_); return y > Here_ - .1f && y < Here_ + .1f && Gil.Open(new Vector3(p.x, y, p.z)); }
    }
    IEnumerator DamHulteo()
    {
        yield return null; var b0 = me.transform.position; if (scene == "Maeul") { int oh = 0, ohn = 0; for (float x = 5.6f; x < 7.4f; x += .2f) for (float z = 28.4f; z < 33; z += .2f) if (Physics.Raycast(new Vector3(x, 1.7f, z), Vector3.down, out var hx, 2) && hx.point.y > .4f) { ohn++; if (Ttwigi.DamJae(hx.point, Vector3.right, out _, out _) != null) oh++; } Note($"담 장독대 오를 수 있는 자리 {oh}/{ohn}"); } var gs = new Dictionary<string, (int n, Vector3 p, Vector3 f, string a, string b, float h)>(); int nn = 0, oo = 0, gat = 0; float tT = Time.realtimeSinceStartup; foreach (var r in MakTeul[scene]) for (float x = r.x + .2f; x < r.y; x += .3f) for (float z = r.z + .2f; z < r.w; z += .3f)
        {
            var p = new Vector3(x, 0, z); p.y = Gil.Floor(p, Here_); if (p.y < -50 || !Gil.Open(p)) continue; for (int k = 0; k < 8; k++)
            {
                var f = Quaternion.Euler(0, k * 45, 0) * Vector3.forward; Ttwigi.damKyeo = ~0; var a = Ttwigi.DamJae(p, f, out var to, out float h); Ttwigi.damKyeo = ~(1 << 4); var b = Ttwigi.DamJae(p, f, out var to2, out float h2); Ttwigi.damKyeo = ~0; if (a != null) { if (a == "넘기") nn++; else { oo++; if (p.y + h > 1.9f) Note($"담 높은 데 {p.x:0.0}/{p.z:0.0} 발 {p.y:0.00} 쪽 {k * 45} → {p.y + h:0.00}"); } }
                if (a == "넘기") { to.y = Gil.Floor(new Vector3(to.x, p.y, to.z), p.y); var w = Gil.Find(to, b0); if (Ground(w[w.Count - 1] - b0).magnitude > .6f) { gat++; Note($"담 갇힘 {p.x:0.0}/{p.z:0.0} 쪽 {k * 45} → {to.x:0.0}/{to.z:0.0} 높이 {h:0.00}"); } }
                if (a != b) { var key = $"{Mathf.Round(x / 2) * 2}/{Mathf.Round(z / 2) * 2} {b ?? "없음"}→{a ?? "없음"}"; gs.TryGetValue(key, out var q); if (q.n == 0) q = (0, p, f, a, b, b != null ? h2 : h); q.n++; gs[key] = q; }
            }
            if (Time.realtimeSinceStartup - tT > .05f) { yield return null; tT = Time.realtimeSinceStartup; }
        }
        foreach (var q in gs) Note($"담 다름 {q.Key} {q.Value.n}번 {q.Value.p.x:0.0}/{q.Value.p.z:0.0} 쪽 {Yaw_(q.Value.f):0} 높이 {q.Value.h:0.00}"); Note($"담 훑음 {scene} 넘기 {nn} 올라가기 {oo} 갇힘 {gat}"); yield break;
    }
    IEnumerator Gotjang(Vector3 to) { while (true) { boy.cam.yaw = Yaw_(Ground(to - me.transform.position)); IyTest.Keys(UnityEngine.InputSystem.Key.W); yield return null; } }
    IEnumerator TtulSiheom()
    {
        yield return new WaitForSeconds(4);
        // dongW에 x/z_x/z_...를 적으면 첫 자리에 서서 그다음 자리들로 자판을 눌러 걸어감. 발이 어디 있는지 적음
        if (dongW.Contains("/"))
        {
            nr ??= new System.Random(3); nanOn = true; bool cheot = true; foreach (var w0 in dongW.Split('_')) { var v = System.Array.ConvertAll(w0.Split('/'), F); var to = new Vector3(v[0], v.Length > 2 ? v[2] : Here_, v[1]); if (cheot) { cheot = false; me.Put(Gil.Near(to), 0); boy.cam.Jump(); yield return new WaitForSeconds(.5f); continue; } boy.cam.yaw = Yaw_(Ground(to - me.transform.position)); boy.cam.pitch = 14; bool got = v.Length > 2;      /* 높이까지 적으면 길 안 찾고 곧장 걸어감 */ var c = StartCoroutine(got ? Gotjang(to) : NanGa(() => to, .25f, 9)); float t = 0; while (Ground(to - me.transform.position).magnitude > .3f && (t += Time.deltaTime) < 9) { Note($"걸음 {me.transform.position.x:0.00} {me.transform.position.z:0.00} 높이 {me.transform.position.y:0.000} 빠르기 {boy.walk.vel.magnitude:0.0}"); yield return null; } Note($"닿음 {w0} {(t < 9 ? "됨" : "안 됨")} {me.transform.position}"); StopCoroutine(c); IyTest.Keys(); yield return new WaitForSeconds(.3f); } yield break;
        }
        if (dongW == "dam") { yield return DamHulteo(); yield break; }
        // neolbi면 여럿이 모여 서기 좋은 넓은 자리를 찾아 적음(붙어라 자리 정할 때)
        if (dongW == "neolbi") { dnGo = true; yield return null; NeolbiHulteo(); yield break; }
        // kam이면 걸어 다니는 데마다 여덟 쪽을 보면서 내 몸이 화면에 제대로 나오는지 잼
        // deul이면 길목마다 여덟이 한꺼번에 들어왔을 때 저마다 설 자리를 적음
        if (dongW == "deul")
        {
            dnGo = true; yield return null; var bada = me.transform.position; foreach (var mq in munDa) { var d = Ground(mq.at - mq.jip); if (d.magnitude < .3f) d = Ground(new Vector3(0, 0, 3) - mq.at); d.Normalize(); var l = new List<Vector3>(); for (int n = 0; n < 8; n++) l.Add(Jarinae(mq.at + d * 1.1f + Vector3.up * .1f, Yaw_(d), n)); int an = 0; float gak = 9; for (int i = 0; i < 8; i++) { var wB = Gil.Find(l[i], bada); if (Ground(wB[wB.Count - 1] - bada).magnitude > .4f) an++; for (int j = 0; j < i; j++) gak = Mathf.Min(gak, (l[i] - l[j]).magnitude); } Note($"들어온 자리 {scene} {mq.w}: {string.Join(" ", l.ConvertAll(qB => $"{qB.x:0.0}/{qB.z:0.0}"))} 못 나옴 {an} 제일 가까운 사이 {gak:0.00}"); }
            yield break;
        }
        // geot이면 아무 데서나 아무 데로 길을 찾아 진짜 몸으로 걸어 봄. 그림 없이 셈만 빨리 돌림
        if (dongW == "geot")
        {
            dnGo = true; yield return null; var cB = me.cc; var ja = new List<Vector3>(); var r1 = MakTeul.TryGetValue(scene, out var da1) ? da1 : new[] { new Vector4(-22, 22, -20, 26) }; foreach (var v in r1) for (float x = v.x + .3f; x < v.y; x += .8f) for (float z = v.z + .3f; z < v.w; z += .8f) { var p0 = new Vector3(x, Here_, z); if (Gil.Open(p0)) ja.Add(p0); }
            var rr = new System.Random(5); int eo = 0, mot = 0, da = 0; float rT0 = Time.realtimeSinceStartup; for (int i = 0; i < 1500 && Time.realtimeSinceStartup - rT0 < 30; i++)
            {
                var a = ja[rr.Next(ja.Count)]; var b = ja[rr.Next(ja.Count)]; if (Ground(a - b).magnitude < 3) continue; da++; me.Put(a, 0); if (!cB.enabled) cB.enabled = true; Physics.SyncTransforms(); var l = Gil.Find(a, b); if (Ground(l[l.Count - 1] - b).magnitude > .5f) { mot++; continue; } int k = 0; float t = 0, st = 0; var mp = a;
                while (k < l.Count && t < 90) { var p = me.transform.position; var d = Ground(l[k] - p); if (d.magnitude < .12f) { k++; continue; } cB.Move(d.normalized * Mathf.Min(3.3f / 30, d.magnitude) + Vector3.down * .12f); t += 1 / 30f; var qB = me.transform.position; if (Ground(qB - mp).magnitude > .2f) { mp = qB; st = 0; } else if ((st += 1 / 30f) > 1) { eo++; Note($"걸림 {qB.x:0.00}/{qB.z:0.00}/{qB.y:0.00} 갈 데 {l[k].x:0.00}/{l[k].z:0.00}/{l[k].y:0.00}"); break; } }
                if (i % 10 == 0) yield return null;
            }
            Note($"걸어 봄 {scene} 자리 {ja.Count} 간 길 {da} 걸림 {eo} 못 잇는 길 {mot}"); yield break;
        }
        if (dongW is "kam" or "kamgong")
        {
            dnGo = true; var fc = boy.cam; var cam = fc.GetComponent<Camera>(); int se1 = 0, nap = 0; var ja = new List<Vector3>(); var r0 = MakTeul.TryGetValue(scene, out var da0) ? da0 : new[] { new Vector4(-22, 22, -20, 26) }; foreach (var v in r0) for (float x = v.x + .5f; x < v.y; x += 1.1f) for (float z = v.z + .5f; z < v.w; z += 1.1f) { var p0 = new Vector3(x, Here_, z); if (Gil.Open(p0) && Gil.Floor(p0, Here_) is float fy && fy > -5) ja.Add(new Vector3(x, fy, z)); }
            foreach (float pc in new[] { 17f, 45, 62, -12 }) foreach (var p0 in ja) for (int k = 0; k < 8; k++)
            {
                me.Put(p0, k * 45); fc.yaw = k * 45; fc.pitch = pc; Physics.SyncTransforms(); fc.Jump(); if (dongW == "kamgong") for (int j = 0; j < 4; j++) { ChKam(fc, 1, .4f); fc.Jump(); } if (++se1 % 150 == 0) yield return null; var hd = me.head.position; var vh = cam.WorldToViewportPoint(hd); var vb = cam.WorldToViewportPoint(p0 + Vector3.up * .55f); float l = (cam.transform.position - hd).magnitude; if (vh.z > .2f && vh.x > .05f && vh.x < .95f && vh.y > .1f && vh.y < .98f && vb.y > .02f && vb.z > 0 && l > .85f) continue; nap++; Note($"화면 이상 {p0.x:0.0}/{p0.z:0.0} 쪽 {k * 45} 위아래 {pc} 머리 {vh.x:0.00}/{vh.y:0.00}/{vh.z:0.0} 몸 {vb.y:0.00} 거리 {l:0.00} 숙임 {cam.transform.eulerAngles.x:0}");
            }
            Note($"화면 훑음 {scene} 자리 {ja.Count} 잰 것 {se1} 이상 {nap}"); yield break;
        }
        dnGo = true; while (gpan == null) yield return null; var ps = Matmap.ps; const float K = .15f; var cc = me.GetComponent<CharacterController>(); float r = cc.radius * cc.transform.lossyScale.y; var buf = new Collider[24]; var hit = new RaycastHit[24];
        var bon = new Dictionary<Vector2Int, float>(); var q = new Queue<Vector2Int>(); Vector2Int Kn(Vector3 p) => new Vector2Int(Mathf.RoundToInt(p.x / K), Mathf.RoundToInt(p.z / K));
        bool Nae(Collider c) => c is CharacterController || c.GetComponentInParent<FolkAnim>() || c.attachedRigidbody && !c.attachedRigidbody.isKinematic;
        float Badak(Vector3 p) { int n = Physics.RaycastNonAlloc(p + Vector3.up * .22f, Vector3.down, hit, 1.2f, ~0, QueryTriggerInteraction.Ignore); float y = -99; for (int i = 0; i < n; i++) if (!Nae(hit[i].collider) && hit[i].point.y > y) y = hit[i].point.y; return y; }
        bool Bin(Vector3 p) { int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * (.20f + r), p + Vector3.up * 1.0f, r, buf, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (!Nae(buf[i])) return false; return true; }
        void Sijak(Vector3 p) { p = Gil.Near(p); var k = Kn(p); if (bon.ContainsKey(k)) return; bon[k] = p.y; q.Enqueue(k); }
        Sijak(me.transform.position); if (dongW == "da") foreach (var d in FindObjectsByType<Road>(FindObjectsSortMode.None)) if ((d.Mark - me.transform.position).magnitude < 60) Sijak(d.Mark);
        foreach (var m in munDa) Note($"길목 {m.sc} {m.w} 자리 {m.at} 문 {m.mun} 집 {m.jip} 넓이 {m.r}"); foreach (var c in FindObjectsByType<BoxCollider>(FindObjectsSortMode.None)) if (c.bounds.size.y > 1.4f && Mathf.Max(c.bounds.size.x, c.bounds.size.z) > 6 && c.gameObject.scene.buildIndex >= 0) Note($"큰 벽 {c.name} 켜 {c.gameObject.layer} x {c.bounds.min.x:0.0}~{c.bounds.max.x:0.0} z {c.bounds.min.z:0.0}~{c.bounds.max.z:0.0} 높이 {c.bounds.max.y:0.0}"); Note($"선 자리 {me.transform.position}"); int se_ = 0; var w = new System.IO.StreamWriter(System.IO.Path.Combine(IyTest.Arg("iyagi", "."), "ttul.txt"));
        while (q.Count > 0 && bon.Count < 400000)
        {
            var c = q.Dequeue(); float y = bon[c]; var p = new Vector3(c.x * K, y, c.y * K); float gi = 0; int mo = 0;
            /* 발이 묻힌 깊이. 위에서 내려다본 모형 윗면 */
            float top = y + 1.25f; for (int i = 0; i < 6 && top > y + .05f && ps.Raycast(new Vector3(p.x, top, p.z), Vector3.down, out var h, top - y - .04f, ~0, QueryTriggerInteraction.Ignore); i++) { if (h.normal.y > .3f) { gi = h.point.y - y; break; } top = h.point.y - .01f; }
            /* 몸통이 모형 살에 걸림 */
            int n = ps.OverlapCapsule(p + Vector3.up * .30f, p + Vector3.up * .95f, .09f, buf, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (buf[i].name == "맵") mo = 1;
            w.WriteLine($"{p.x:0.00} {p.z:0.00} {y:0.00} {gi:0.00} {mo}"); for (int i = 0; i < 4; i++) { var k = c + (i == 0 ? Vector2Int.right : i == 1 ? Vector2Int.left : i == 2 ? Vector2Int.up : Vector2Int.down); if (bon.ContainsKey(k)) continue; var t = new Vector3(k.x * K, y, k.y * K); float b = Badak(t); if (b < y - .6f || b > y + .19f) continue; t.y = b; if (!Bin(t)) continue; bon[k] = b; q.Enqueue(k); }
            if (++se_ % 4000 == 0) yield return null;
        }
        w.Close(); Note($"훑음 {scene} 칸 {bon.Count} 넓이 {bon.Count * K * K:0}제곱미터");
    }
}
#endif
