using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 고무 딱지 뽑기. 문방구 앞 기계에 백 원을 넣고 세 번 돌린 다음, 쭈그려 앉아 알을 하나씩 깜. 뭐가 나올지는 까 봐야 앎
public partial class Ddak
{
    public Transform machine; public Material shellMat; static Mesh half;

    // 기계 앞에 서서 드르륵 세 번
    IEnumerator Crank(Toucher t)
    {
        yield return t.Go(machine.position, machine.eulerAngles.y); var g = t.body.grip[0]; var knob = machine.TransformPoint(new Vector3(.03f, .78f, .34f)); t.Look(knob);
        for (int k = 0; k < 3; k++)
        {
            Snd("coin", .6f, 1 + .05f * k); for (float x = 0; x < .72f; x += Time.deltaTime) { float u = x / .72f; g.w = Mathf.MoveTowards(g.w, 1, Time.deltaTime * 5); g.at = knob + machine.rotation * new Vector3(Mathf.Cos(u * 9) * .03f, Mathf.Sin(u * 9) * .03f, 0); if (x < .12f && x + Time.deltaTime >= .12f) Snd("crank", .8f, Random.Range(.95f, 1.05f)); yield return null; } Snd("tok", .6f, 1.5f); Snd("clack", .3f, 1.4f);
        }
        for (float x = 0; x < .2f; x += Time.deltaTime) { g.w = 1 - x / .2f; yield return null; } g.w = 0; t.Unlook();
    }

    static Mesh Half()
    {
        if (half) return half; const int N = 20, M = 7; var v = new List<Vector3>(); var t = new List<int>(); for (int j = 0; j <= M; j++) for (int i = 0; i <= N; i++) { float a = i * 2 * Mathf.PI / N, b = j * Mathf.PI / 2 / M; v.Add(new Vector3(Mathf.Cos(a) * Mathf.Cos(b), Mathf.Sin(b), Mathf.Sin(a) * Mathf.Cos(b)) * .024f); if (j < M && i < N) { int p = j * (N + 1) + i; t.AddRange(new[] { p, p + N + 1, p + 1, p + 1, p + N + 1, p + N + 2 }); } } half = new Mesh { vertices = v.ToArray(), triangles = t.ToArray() }; half.RecalculateNormals(); return half;
    }
    Transform Shell(Color c, bool up, Transform p) { var o = new GameObject("껍데기"); o.transform.SetParent(p, false); o.transform.localRotation = Quaternion.Euler(58, 0, 0) * (up ? Quaternion.identity : Quaternion.Euler(180, 0, 0));      // 색 있는 쪽이 보는 쪽으로 기울어 놓임
         o.AddComponent<MeshFilter>().sharedMesh = Half(); var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = shellMat; var b = new MaterialPropertyBlock(); b.SetColor("_BaseColor", c); r.SetPropertyBlock(b); return o.transform; }

    readonly List<GameObject> egg = new List<GameObject>();
    IEnumerator Drawing()
    {
        phase = "접기"; deck.Clear(); foreach (var e in egg) if (e) Destroy(e); egg.Clear(); foreach (var t in made) if (t) Destroy(t.gameObject); made.Clear(); me.Go(Acting.Squat); him.Go(Acting.Squat); him.Face(0); me.Face(2); Root(0, -.10f, .2f); Root(1, -.14f, .2f); cam.To(new Vector3(.02f, .84f, -.92f), new Vector3(.02f, .18f, .05f), 38, .9f, .4f); cam.Focus(Work); Say(1, "뭐 나왔어? 빨리 까 봐.", "세 개나 뽑았어? 까 봐, 까 봐.");
        Vector3 Spot(int i) { float x = .03f + (i - 1) * .13f; return new Vector3(x, Floor(x, .10f) + .024f, .10f); } for (int i = 0; i < 3; i++) { var g = new GameObject("알"); g.transform.SetParent(stage, false); Shell(Color.Lerp(Ttakji.Jelly[Random.Range(0, 7)], Color.white, .1f), false, g.transform); Shell(new Color(1, 1, 1, .16f), true, g.transform); egg.Add(g); StartCoroutine(Roll(g.transform, new Vector3(-.5f, .03f, .05f), Spot(i), .45f)); Snd("clack", .3f, 1.3f + .1f * i); yield return new WaitForSeconds(.13f); }
        yield return new WaitForSeconds(.4f); var pool = new List<int> { 6, 7, 8, 9, 10 };
        cam.To(new Vector3(.03f, .56f, -.66f), new Vector3(.03f, .05f, .07f), 34, .7f, .4f);
        for (int i = 0; i < 3; i++)
        {
            phase = "접는 중"; talk.Hint("왼쪽 단추", "알 까기"); var e = egg[i].transform; bool armed = false; me.grip++; me.reach = me.Palm; while (true) { me.reach = Vector3.Lerp(me.reach, e.position + Up(.045f), 1 - Mathf.Exp(-10 * Time.deltaTime)); me.reachW = Mathf.MoveTowards(me.reachW, 1, Time.deltaTime * 4); e.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 16) * 5); me.See(e.position); him.See(e.position); if (!hitNow) armed = true; if (armed && Click) break; yield return null; }
            int p = Random.value < .10f ? 11 : pool[Random.Range(0, pool.Count)]; pool.Remove(p); var c = new Card(p) { hue = p == 11 ? Random.Range(0, 2) * 5 : Random.Range(0, 8) }; Snd("pop", .9f, Random.Range(.95f, 1.1f)); cam.Punch(.8f); cam.Shake(.2f); puffs.Bits(new Vector2(e.localPosition.x, e.localPosition.z), 5); StartCoroutine(Burst(e)); var k = Make(c); k.transform.localPosition = e.localPosition; StartCoroutine(k.Fly(Work + Up(Floor(Work.x, Work.z) + c.Thick * .6f), Quaternion.Euler(0, Random.Range(-20, 20), 0), .30f, .10f)); yield return new WaitForSeconds(.30f); Snd("boing", .5f);
            hud.Tag(Ttakji.Hues[c.hue] + " " + c.Name, Traits[p]); if (p == 11) { hud.Big("왕딱지!", 1.0f, new Color32(255, 214, 74, 255)); Snd("win", .5f, 1.2f); me.Face(2); him.Face(3); Say(1, "뭐야, 왕딱지 나왔어? 백 원에?"); yield return new WaitForSeconds(1.0f); }
            // 뒤에 동전 박기
            armed = false; talk.Hint("왼쪽 단추", i < 2 ? "다음 알" : "다 됐다", "E", "뒤에 십 원 박기"); for (float x = 0; x < .3f; x += Time.deltaTime) { float q = 1 + .22f * Mathf.Exp(-x * 14) * Mathf.Cos(x * 45); k.transform.localScale = new Vector3(q, 2 - q, q); yield return null; } k.transform.localScale = Vector3.one; cam.Focus(Work); bool put = false;
            while (true) { me.reach = Vector3.Lerp(me.reach, k.transform.position + Up(.05f), 1 - Mathf.Exp(-9 * Time.deltaTime)); me.See(k.transform.position); him.See(k.transform.position); if (Pad.Use && !put) { put = true; c.stuff = 1; var was = k.transform.localRotation; var wp = k.transform.localPosition; made.Remove(k); Destroy(k.gameObject); k = Make(c); k.transform.localPosition = wp; for (float x = 0; x < .34f; x += Time.deltaTime) { float u = x / .34f; k.transform.localRotation = was * Quaternion.Euler(0, 0, 360 * u); k.transform.localPosition = wp + Up(.05f * 4 * u * (1 - u)); yield return null; } k.transform.localRotation = was; k.transform.localPosition = wp; Snd("coin", .8f, .9f); Snd("press", .6f); hud.Tag(Ttakji.Hues[c.hue] + " " + c.Name, "동전 박음 · 묵직해짐, 대신 조금 잘 들림"); talk.Hint("왼쪽 단추", i < 2 ? "다음 알" : "다 됐다"); him.Face(2); if (deck.TrueForAll(q => q.stuff == 0)) Say(1, "오, 너도 그거 아냐?"); } if (!hitNow) armed = true; if (armed && Click) break; yield return null; }
            deck.Add(c); Heap(0, deck.Count - 1, out var hp, out var hq); StartCoroutine(k.Fly(hp, hq, .3f, .08f)); Snd("tok", .4f, 1.3f); him.Face(0); me.Face(0); hud.Tag(); yield return new WaitForSeconds(.12f);
        }
        talk.Hint(); StartCoroutine(Let(me)); yield return new WaitForSeconds(.35f); foreach (var e in egg) if (e) Destroy(e); egg.Clear(); foreach (var t in made) if (t) Destroy(t.gameObject); made.Clear(); Root(0, 0, .2f); Root(1, 0, .2f);
    }
    Ttakji Make(Card c) { var k = Ttakji.Make(this, c, shapes[c.paper], cardMat); made.Add(k); k.ToStage(); return k; }
    IEnumerator Roll(Transform t, Vector3 a, Vector3 b, float sec) { for (float x = 0; x < sec; x += Time.deltaTime) { if (!t) yield break; float u = 1 - Mathf.Pow(1 - x / sec, 2); t.localPosition = Vector3.Lerp(a, b, u); t.localRotation = Quaternion.Euler(0, 0, 900 * (1 - u)); yield return null; } if (t) { t.localPosition = b; t.localRotation = Quaternion.identity; } }
    IEnumerator Burst(Transform e) { var a = e.GetChild(0); var b = e.GetChild(1); var p = new[] { a.localPosition, b.localPosition }; Vector3 va = new Vector3(-.35f, .7f, .25f), vb = new Vector3(.3f, .95f, .35f); for (float x = 0; x < .7f; x += Time.deltaTime) { if (!e) yield break; va.y -= 5 * Time.deltaTime; vb.y -= 5 * Time.deltaTime; if (a.localPosition.y < -.010f && va.y < 0) va = new Vector3(va.x * .4f, -va.y * .35f, va.z * .4f); if (b.localPosition.y < -.010f && vb.y < 0) vb = new Vector3(vb.x * .4f, -vb.y * .35f, vb.z * .4f); a.localPosition += va * Time.deltaTime; b.localPosition += vb * Time.deltaTime; a.Rotate(400 * Time.deltaTime * (1 - x), 0, 200 * Time.deltaTime * (1 - x)); b.Rotate(-300 * Time.deltaTime * (1 - x), 0, 260 * Time.deltaTime * (1 - x)); yield return null; } }
}
