using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 딱지 접기. 가방에서 꺼낸 종이 다섯 장 가운데 세 장을 골라, 속에 신문지를 끼우고, 날개를 하나씩 접어 넣음
public partial class Ddak
{
    static readonly Vector3 Work = new Vector3(.03f, 0, -.045f);

    IEnumerator Folding()
    {
        phase = "접기"; deck.Clear(); me.Go(Acting.Squat); him.Go(Acting.Squat); him.Face(0); me.Face(0); Snd("rustle", .7f); if (seen.Count == 0) Say(1, "딱지 없어? 그럼 접어. 세 장."); Root(0, -.10f, .2f); Root(1, -.14f, .2f); cam.To(new Vector3(.02f, 1.02f, -1.02f), new Vector3(.02f, .20f, .06f), 40, .9f, .4f); cam.Focus(Work);
        var left = new List<Sheet>(); for (int i = 0; i < 5; i++) { var s = Sheet.Make(stage, i, sheetMat); s.curl = 1; s.transform.localPosition = new Vector3(-.9f, .3f, .1f); s.gameObject.SetActive(false); left.Add(s); }
        Vector3 Spot(int i, int n) { float x = .03f + (i - (n - 1) / 2f) * .205f; return new Vector3(x, Floor(x, .19f) + .003f, .195f + .012f * Mathf.Sin(i * 4)); }
        for (int i = 0; i < 5; i++) { left[i].gameObject.SetActive(true); StartCoroutine(Slide(left[i].transform, Spot(i, 5), Quaternion.Euler(0, i * 53 % 13 - 6, 0), .42f, .12f)); if (i % 2 == 0) Snd("fold", .4f, 1.1f); yield return new WaitForSeconds(.09f); }
        yield return new WaitForSeconds(.35f);
        while (deck.Count < 3)
        {
            // 종이 고르기
            phase = "고르기"; talk.Hint("마우스", "종이 고르기", "왼쪽 단추", "꺼내기"); float x = left[left.Count / 2].transform.localPosition.x; int at = left.Count / 2, was = -1; bool armed = false; me.grip++; me.reach = me.Palm;
            while (true)
            {
                x = Mathf.Clamp(x + Pad.Aim(Time.deltaTime).x * 1.7f, -.45f, .50f); int d = Pad.Wheel; if (d != 0) x = Spot(Mathf.Clamp(at + d, 0, left.Count - 1), left.Count).x; float Gap(int i) => Mathf.Abs(Spot(i, left.Count).x - x); int near = at; for (int i = 0; i < left.Count; i++) if (Gap(i) < Gap(near)) near = i; if (Gap(near) < Gap(at) - .035f) at = near;      // 살짝 스친 걸로는 안 바뀜
                if (at != was) { was = at; Snd("fold", .28f, 1.35f); hud.Tag(Rule.Names[left[at].print], Traits[left[at].print]); }
                for (int i = 0; i < left.Count; i++) { var t = left[i].transform; var p = Spot(i, left.Count); if (i == at) p += new Vector3(0, .055f, -.02f); t.localPosition = Vector3.Lerp(t.localPosition, p, 1 - Mathf.Exp(-14 * Time.deltaTime)); t.localRotation = Quaternion.Slerp(t.localRotation, Quaternion.Euler(i == at ? -16 : 0, i == at ? Mathf.Sin(Time.time * 3) * 2 : left[i].print * 53 % 13 - 6, 0), 1 - Mathf.Exp(-12 * Time.deltaTime)); left[i].curl = Mathf.MoveTowards(left[i].curl, i == at ? .3f : 1, Time.deltaTime * 5); }
                me.reach = Vector3.Lerp(me.reach, stage.TransformPoint(Spot(at, left.Count) + new Vector3(-.07f, .15f, -.03f)), 1 - Mathf.Exp(-9 * Time.deltaTime)); me.reachW = Mathf.MoveTowards(me.reachW, .92f, Time.deltaTime * 3.5f);      // 손으로 짚음
                me.See(left[at].transform.position); him.See(left[at].transform.position); if (!hitNow) armed = true; if (armed && Click) break; yield return null;
            }
            StartCoroutine(Let(me, .22f)); var s = left[at]; left.RemoveAt(at); Snd("rustle", .5f, 1.2f); for (int i = 0; i < left.Count; i++) StartCoroutine(Slide(left[i].transform, Spot(i, left.Count), Quaternion.Euler(0, left[i].print * 53 % 13 - 6, 0), .3f, 0));
            yield return Slide(s.transform, Work + Vector3.up * (Floor(Work.x, Work.z) + .003f), Quaternion.identity, .24f, .05f); yield return One(s);
        }
        foreach (var s in left) Destroy(s.gameObject); hud.Tag(); talk.Hint(); Snd("ting", .5f); yield return new WaitForSeconds(.35f); foreach (var t in made) if (t) Destroy(t.gameObject); made.Clear(); Root(0, 0, .2f); Root(1, 0, .2f);
    }
    readonly List<Ttakji> made = new List<Ttakji>();

    IEnumerator One(Sheet s)
    {
        phase = "접는 중"; var tr = s.transform; cam.To(new Vector3(.02f, 1.04f, -.96f), new Vector3(.02f, .12f, .02f), 40, .5f, .4f); me.Go(Acting.Fold, 2.8f, .85f); Root(0, -.05f, .2f);
        // 반으로 접어 띠를 만들고 십자로 겹침
        for (float t = 0; t < .16f; t += Time.deltaTime) { float u = t / .16f; tr.localScale = new Vector3(1 - .45f * u, 1, 1); yield return null; } Snd("fold", .7f); s.cross = true; s.curl = 0; for (int i = 0; i < 4; i++) s.fold[i] = .06f; s.Draw();
        for (float t = 0; t < .2f; t += Time.deltaTime) { float u = 1 - Mathf.Pow(1 - t / .2f, 3); tr.localScale = Vector3.one * Mathf.Lerp(.7f, 1, u); tr.localRotation = Quaternion.Euler(0, Mathf.Lerp(40, 0, u), 0); yield return null; } tr.localScale = Vector3.one; tr.localRotation = Quaternion.identity;
        // 신문지 끼우고, 날개 넷 접기
        bool armed = false; int n = 0; float wob = 0; var c = new Card(s.print);
        while (n < 4)
        {
            if (n == 0) { talk.Hint(s.stuff < 2 ? new[] { "왼쪽 단추", "접기", "E", "신문지 끼우기" } : new[] { "왼쪽 단추", "접기" }); hud.Tag(c.Name, s.stuff == 0 ? Traits[s.print] : s.stuff == 1 ? "신문지 1장 · 세지고, 조금 잘 넘어감" : "신문지 2장 · 아주 세지고, 잘 넘어감"); if (Pad.Use && s.stuff < 2) { s.stuff++; c.stuff = s.stuff; Snd("rustle", .8f, 1.1f); puffs.Dust(new Vector2(Work.x, Work.z), .12f, 4); wob = 1; } } else talk.Hint("왼쪽 단추", "접기");
            wob = Mathf.MoveTowards(wob, 0, Time.deltaTime * 4); tr.localScale = new Vector3(1 + .05f * wob, 1, 1 + .05f * wob); if (!hitNow) armed = true;
            for (int i = n; i < 4; i++) s.fold[i] = .07f + .03f * Mathf.Sin(Time.time * 2.2f + i * 1.6f) + (i == n ? .05f : 0);
            var dir = Quaternion.Euler(0, 90 - n * 90, 0) * Vector3.forward; me.reach = stage.TransformPoint(Work + dir * s.half * 1.8f + Vector3.up * .06f); me.grip++; me.reachW = Mathf.MoveTowards(me.reachW, .9f, Time.deltaTime * 5); me.See(tr.position); him.See(tr.position); cam.Focus(Work);
            if (armed && Click)
            {
                float from = s.fold[n]; me.Face(5); for (float t = 0; t < .15f; t += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, t / .15f); s.fold[n] = Mathf.Lerp(from, 1, u); me.reach = stage.TransformPoint(Work + dir * s.half * Mathf.Lerp(1.8f, -.3f, u) + Vector3.up * (.04f + .06f * Mathf.Sin(u * Mathf.PI))); yield return null; }
                s.fold[n] = 1; Snd("fold", .9f, .92f + .07f * n); cam.Shake(.12f); cam.Punch(.35f); n++; hitWas = hitNow;
            }
            yield return null;
        }
        // 꾹 눌러서 완성
        talk.Hint(); yield return new WaitForSeconds(.08f); me.reach = tr.position + Vector3.up * .05f; Snd("press", .9f); cam.Shake(.3f); puffs.Dust(new Vector2(Work.x, Work.z), .4f, 12); var k = Ttakji.Make(this, c, shapes[c.paper], cardMat); made.Add(k); k.ToStage(); k.transform.localPosition = Work + Vector3.up * (Floor(Work.x, Work.z) + c.Thick * .5f); Destroy(s.gameObject); deck.Add(c); me.Face(2);
        for (float t = 0; t < .30f; t += Time.deltaTime) { float u = t / .30f, q = 1 + .20f * Mathf.Exp(-u * 4) * Mathf.Cos(u * 16); k.transform.localScale = new Vector3(q, 2 - q, q); yield return null; } k.transform.localScale = Vector3.one; hud.Tag(c.Name, "완성 " + deck.Count + " / 3"); StartCoroutine(Let(me));
        yield return new WaitForSeconds(.25f); Heap(0, made.Count - 1, out var p, out var r); StartCoroutine(k.Fly(p, r, .35f, .14f)); me.Go(Acting.Squat); Root(0, -.10f, .2f); cam.To(new Vector3(.02f, 1.02f, -1.02f), new Vector3(.02f, .20f, .06f), 40, .5f, .4f); Snd("tok", .5f, 1.1f); yield return new WaitForSeconds(.18f); me.Face(0);
    }

    IEnumerator Slide(Transform t, Vector3 to, Quaternion r, float sec, float high) { var a = t.localPosition; var q = t.localRotation; for (float x = 0; x < sec; x += Time.deltaTime) { if (!t) yield break; float u = 1 - Mathf.Pow(1 - x / sec, 3); t.localPosition = Vector3.Lerp(a, to, u) + Vector3.up * high * 4 * u * (1 - u); t.localRotation = Quaternion.Slerp(q, r, u); yield return null; } if (t) { t.localPosition = to; t.localRotation = r; } }
}
