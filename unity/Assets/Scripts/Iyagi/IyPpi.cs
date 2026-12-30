using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 두 손에 들고 다니기, 소리 안 내고 걷기, 소리 덮기
public partial class Iyagi
{
    // ── 두 손에 든 병아리 ── 숨기면 등 뒤로 돌림
    Chick pip; Transform pipT; float pipHide, pipStir; const int PipHue = 0;
    Chick Pip_(Transform t, bool held) { var a = Src(); a.volume = 1; var q = new Chick(t, PipHue, a, 0) { lifted = held, wild = false, mute = true }; q.Volume(.12f); return q; }
    void PipDeul()
    {
        if (pipT) Destroy(pipT.gameObject); pipT = new GameObject("손에 든 병아리").transform; left.Add(pipT.gameObject); pip = Pip_(pipT, true); pipHide = pipStir = 0; me.keep = PipHold; PipHold(me, 0);
    }
    void PipHold(Baeu b, float dt)
    {
        if (pip == null || !pipT || !b.act) return; var z = b.transform; float h = Ease_(pipHide), swing = Mathf.Sin(h * Mathf.PI), sit = b.folk.sit > .5f ? 1 : 0, wig = pipStir * .008f; var c = Vector3.Lerp(new Vector3(0, .80f - .20f * sit, .245f + .05f * sit), new Vector3(.01f, .63f, -.205f), h) + new Vector3(.27f * swing + wig * Mathf.Sin(Time.time * 41), .03f * swing + wig * Mathf.Abs(Mathf.Sin(Time.time * 23)), 0);
        pipT.SetPositionAndRotation(z.TransformPoint(c), z.rotation * Quaternion.Euler(0, h < .5f ? 165 : 20, 0)); pip.p = Vector3.zero; pip.Tick(dt); var o = new Vector3(.034f, -.014f, h < .5f ? -.012f : .012f); b.act.reach = z.TransformPoint(c + o); b.act.reach2 = z.TransformPoint(c + new Vector3(-o.x, o.y, o.z)); b.act.reachW = b.act.reachW2 = 1; b.act.grip++;
    }
    void PipNae() { if (me) me.keep = null; Empty(me); if (pipT) Destroy(pipT.gameObject); pipT = null; pip = null; }
    void PipCry(AudioSource at, float v) { if (pip != null) pip.Flap(.6f); Sfx.Play(at, "ppyak", v, Random.Range(.96f, 1.08f)); }

    static AudioClip Mulsori => Sfx.New("iy설거지물", 2.4f, (t, r) => { float x = (float)r.NextDouble() * 2 - 1; mw1 += (x - mw1) * .42f; mw2 += (mw1 - mw2) * .08f; return (mw1 - mw2) * (.52f + .12f * Mathf.Sin(t * 2 * 6.2832f / 2.4f) + .07f * Mathf.Sin(t * 5 * 6.2832f / 2.4f)); }); static float mw1, mw2;

    // ── 소리 안 내고 걷기 ── 물소리가 나는 동안만 걸음. 물이 끊기면 돌아봄. 누르고 있으면 등 뒤로 숨기는데 오래 숨기면 답답해서 욺
    IEnumerator Mollae()
    {
        var mom = Find("엄마"); Set("들킴", 0); PipDeul(); if (!mom) { Set("들킴", 0); yield break; } var z = mom.transform; float yaw0 = z.eulerAngles.y; var w = boy.walk; float w0 = w.walkSpeed, r0 = w.runSpeed; w.walkSpeed = .60f; w.runSpeed = .95f; var tap = Src(); tap.clip = Mulsori; tap.loop = true; tap.volume = 0; tap.Play();
        var door = new Vector3(-2.26f, 0, -.39f); var goal = new Vector3(-3.05f, 0, -.35f); Free(); boy.things = Eopseum; eye.Toward(door); ui.Task("병아리 방에 갖다 놓기"); ui.Keys("왼쪽 단추 누르고 있기", "등 뒤로 숨기기"); if (gil) { w.busy = true; boy.GetComponent<CharacterController>().enabled = false; }
        int s = 0, looks = 0; float st = 0, len = 2.6f, t = 0, stuffy = 0, calm = 0, clink = 0; bool caught = false, heard = false, said_ = false;
        bool Sees() { var a = mom.head ? mom.head.position + Vector3.up * .08f : z.position + Vector3.up * 1.4f; var b = pipT.position; return !Physics.Linecast(a, b, ~(1 << 2), QueryTriggerInteraction.Ignore) || Blocked(a, b) == false; }
        while (true)
        {
            float dt = Time.deltaTime; t += dt; st += dt; bool press = Pad.Hit; pipHide = Mathf.MoveTowards(pipHide, press ? 1 : 0, dt * 6.5f); var p = me.transform.position; bool inRoom = p.x < -2.42f;
            // 답답하면 꼼지락거리다 욺
            stuffy = Mathf.Clamp01(stuffy + (pipHide > .5f ? dt / 3.1f : -dt * .55f)); pipStir = Mathf.InverseLerp(.45f, .95f, stuffy); if ((calm -= dt) < 0 && (stuffy >= 1 || boy.body.speed > .8f && Random.value < dt * 1.2f)) { calm = 1.1f; PipCry(me.ear, .55f); if (stuffy >= 1) stuffy = .55f; if (s != 0 && !inRoom) heard = true; }
            // 엄마. 0 설거지, 1 물 끄고 멈칫, 2 돌아봄, 3 도로 돌아섬
            tap.volume = Mathf.MoveTowards(tap.volume, s == 0 ? .34f : 0, dt * (s == 0 ? 1.2f : 4)); if (s == 0) { mom.doing = ""; if ((clink -= dt) < 0) { clink = Random.Range(.5f, 1.5f); Sfx.Play(mom.ear, "glass", .10f, Random.Range(.7f, 1.0f)); } if (st > len) { s = 1; st = 0; mom.doing = "멈춤"; Sfx.Play(mom.ear, "creak", .25f, 1.7f); } }
            else if (s == 1) { mom.doing = "멈춤"; if (st > (heard ? .30f : .72f)) { s = 2; st = 0; heard = false; looks++; said_ = false; var d = p - z.position; mom.Turn(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); mom.Look(me); len = Random.Range(1.5f, 2.3f); } }
            else if (s == 2)
            {
                mom.doing = "멈춤"; if (st > .34f && !inRoom) { if (pipHide < .55f && Sees()) { caught = true; break; } if (!said_ && st > .5f) { said_ = true; Banter(heard ? "몰래 소리" : "몰래 엄마", mom); len = Mathf.Max(len, 1.9f); } if (heard && !said_) heard = false; }
                if (st > len) { s = 3; st = 0; mom.Look((Baeu)null); mom.Turn(yaw0); }
            }
            else if (st > .55f) { s = 0; st = 0; len = Random.Range(1.5f, 3.2f); heard = false; }
            if (p.x < -2.72f) break; if (t > 9) ui.Way(p.x > -2.0f ? door + Vector3.up * .8f : goal + Vector3.up * .6f, 1);
            if (bot) { Hand_(default, s is 1 or 2); if (son) { if (s is 0 or 3) Aim(p.x > -2.0f ? door : goal); } else if (s is 1 or 2) { if (me.Going) me.Halt(); } else if (!me.Going) { me.Go(goal, null); me.pace = .5f; } if (t > 50) { Note("못 감 몰래"); break; } }
            yield return null;
        }
        Hand_(default); w.walkSpeed = w0; w.runSpeed = r0; tap.Stop(); Destroy(tap); ui.Way(default, 0); ui.Task(""); Lock(); me.Halt(); me.pace = 1; play_ += t; Set("들킴", caught ? 1 : 0); mom.doing = "멈춤"; if (caught) { mom.Face(5); float a0 = pipHide; me.Look(mom); yield return Over_(.16f, u => pipHide = Mathf.Lerp(a0, 1, u)); var d = z.position - me.transform.position; me.Turn(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); Sfx.Play(ear, "hwik", .3f); } else yield return Fade(true, .35f);
    }
    static readonly RaycastHit[] blk = new RaycastHit[12];
    // 사람 말고 벽이나 문이 사이에 있나
    static bool Blocked(Vector3 a, Vector3 b) { var d = b - a; float n = d.magnitude; int k = Physics.RaycastNonAlloc(a, d / n, blk, n - .05f, ~(1 << 2), QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) if (!blk[i].collider.GetComponentInParent<FolkAnim>() && !blk[i].collider.GetComponentInParent<Toucher>()) return true; return false; }

    // ── 기침 ── 울려고 할 때 맞춰서 덮음
    static AudioClip Kolrok(int k) => Sfx.New("iy콜록" + k, .42f, (t, r) => { float o = 0; foreach (var (at, v, f) in new[] { (0f, 1f, 620f), (.17f, .8f, 540f) }) { float x = t - at; if (x < 0) continue; float e = Mathf.Clamp01(x * 220) * Mathf.Exp(-x * 24); float nz = (float)r.NextDouble() * 2 - 1; kc += (nz - kc) * .34f; o += v * e * (kc * .9f + .55f * Mathf.Sin(6.2832f * (f + 60 * k) * x * (1 - x * 1.4f)) * Mathf.Exp(-x * 40) + .25f * Mathf.Sin(6.2832f * 270 * x)); } return o * .95f; }); static float kc;
    IEnumerator Gichim()
    {
        var mom = Find("엄마"); var dad = Find("아빠"); PipNae(); var g = new GameObject("병아리").transform; left.Add(g.gameObject); var q = Pip_(g, false); g.localScale = Vector3.one * 1.45f; pip = q; pipT = g; float y = Here_; var hide = new Vector3(-2.66f, y, .26f); var peek = new[] { new Vector3(-2.32f, y, -.12f), new Vector3(-2.20f, y, -.24f), new Vector3(-2.04f, y, -.34f), new Vector3(-1.86f, y, -.42f), new Vector3(-1.68f, y, -.48f), new Vector3(-1.50f, y, -.52f) }; void At(Vector3 p, float yaw) { q.p = g.InverseTransformPoint(p); q.yaw = yaw; } g.position = Vector3.zero; At(hide, 100);
        me.Look(mom); if (dad) dad.Look(mom); if (mom) mom.Look(me); eye.Fix(new Vector3(2.02f, 1.18f, -1.17f), new Vector3(-.85f, .37f, -.13f), 38); ui.Keys("Space", "기침하기"); var talk = Said("밥상"); int line = 0, good = 0, bad = 0, waste = 0; float t = 0, tk = .6f, cough = -9, peep = -9, next = 3.0f, quiet = 0, arm = 0, kick = 0; int n = 0, st = 0; var from = hide; var to = hide; float st0 = 0; bool judged = true; float botAt = -1; int kn = 0;
        while (true)
        {
            float dt = Time.deltaTime; t += dt; quiet -= dt;
            // 밥상 이야기
            if ((tk -= dt) < 0 && quiet <= 0 && line < talk.Length) { float v = Baeksu(talk[line++]); tk = v + .10f; }
            // 병아리. 0 숨음, 1 나오는 중, 2 고개 내밀고 숨 들이쉼, 3 울고 들어감
            q.Tick(dt); if (st == 0 && t > next && n < 6) { st = 1; st0 = t; to = peek[n]; q.To(g.InverseTransformPoint(to), .62f / 1.45f); Sfx.Play(ear, "sabak", .20f, 1.9f); } else if (st == 1 && (!q.Busy || t - st0 > 1.4f)) { st = 2; st0 = t; q.yaw = 100; q.gaze = .55f; q.Flap(.35f); botAt = t + .50f - .14f + (skill > .4f ? 0 : Random.Range(-.6f, .5f)); Sfx.Play(ear, "tick", .12f, 2.1f); }
            else if (st == 2 && t - st0 > .50f) { st = 3; st0 = t; peep = t; judged = false; n++; q.gaze = 0; Sfx.Play(ear, "ppyak", .50f, Random.Range(.98f, 1.06f)); q.Peep(1, 0); q.Flap(.5f); } else if (st == 3 && t - st0 > .75f) { st = 0; q.To(g.InverseTransformPoint(n >= 6 ? peek[5] : hide), .7f / 1.45f); next = t + Random.Range(1.5f, 3.6f); }
            // 기침
            if (son) Hand_(default, botAt > 0 && t > botAt); if ((Pad.Click || Pad.Use || gil && botAt > 0 && t > botAt) && t - cough > .55f) { botAt = -1; cough = t; kick = 1; arm = 1; Sfx.Play(me.ear, Kolrok(kn++ % 2), .75f, Random.Range(.96f, 1.06f)); BapHold(me, .9f); me.act.Kick(6, 170); me.act.Kick(9, 210); me.act.Kick(12, 120); me.Face(1); if (st == 0 && judged && t - peep > .9f) { waste++; if (waste is 3 or 6) { quiet = 1.2f; tk = 1.5f + Banter("기침 괜히"); } } }
            if (!judged && t - peep > .24f) { judged = true; bool cover = cough > peep - .52f && cough < peep + .22f; if (cover) good++; else { bad++; quiet = .4f; var l = Said("기침 들림 " + Mathf.Min(3, bad)); StartCoroutine(Dul(l)); tk = 1.9f * l.Length; quiet = tk; if (mom) mom.Look(new Vector3(-2.2f, .4f, -.4f)); StartCoroutine(After(1.4f, () => { if (mom) mom.Look(me); })); } }
            // 입 가린 손
            arm = Mathf.MoveTowards(arm, t - cough < .5f ? 1 : 0, dt * (t - cough < .5f ? 12 : 4)); if (kick > 0 && (kick -= dt * 2.4f) <= 0) me.Face(0); if (me.head) { me.act.reach2 = me.head.position + me.folk.HeadTurn * new Vector3(-.018f, .055f, .165f); me.act.reachW2 = arm; }
            if (n >= 6 && judged && t - peep > 1.2f || bad >= 3) break; if (t > 60) break; yield return null;
        }
        me.act.reachW2 = 0; me.Face(0); ui.Keys(); for (float k = 0; k < 3 && quiet > 0; k += Time.deltaTime) { quiet -= Time.deltaTime; q.Tick(Time.deltaTime); yield return null; } Set("기침", good); play_ += t; pipAt = g.TransformPoint(q.p); ui.Hush();
    }
    Vector3 pipAt;
    // 말 한 줄을 사람 찾아서 함. "이름(표정): 말"
    float Baeksu(string s) { int i = s.IndexOf(": "); if (i < 0) return 0; var h = s.Substring(0, i); var w = s.Substring(i + 2); int mood = 0, p = h.IndexOf('('); if (p > 0) { mood = Mood(h.Substring(p + 1, h.IndexOf(')') - p - 1)); h = h.Substring(0, p); } var b = Find(h); if (!b) return 0; b.Face(mood); float v = Mathf.Max(b.Say(w, .20f), Read(w)) + .2f; ui.Tell(b.head ? b.head : b.transform, w, 0, v); foreach (var o in All) if (o && o != b && !o.pinned) o.Look(b); return v; }
    IEnumerator Dul(string[] l) { foreach (var s in l) { yield return new WaitForSeconds(.15f); yield return new WaitForSeconds(Baeksu(s)); } }

    // ── 나옴 ── 옆까지 걸어 나와서 빤히 봄
    IEnumerator PipNaom()
    {
        if (pip == null || !pipT || me.keep != null) { PipNae(); pipT = new GameObject("병아리").transform; left.Add(pipT.gameObject); pip = Pip_(pipT, false); pipT.localScale = Vector3.one * 1.45f; pipAt = new Vector3(-1.50f, Here_, -.52f); pip.p = pipT.InverseTransformPoint(pipAt); }
        var q = pip; var g = pipT; float y = Here_; q.lifted = false; bapStop = true; foreach (var x in bap) if (x.st is 1 or 2 or 3) Bapback(x); eye.Fix(new Vector3(-.12f, .28f, -1.62f), new Vector3(-1.15f, .15f, -.72f), 36); foreach (var b in All) if (b) { b.Look(new Vector3(-.66f, .1f, -1.02f)); b.Pin(6); }
        IEnumerator Walk_() { foreach (var p in new[] { new Vector3(-1.10f, y, -.78f), new Vector3(-.66f, y, -1.02f) }) { q.To(g.InverseTransformPoint(p), .42f / 1.45f); for (float k = 0; k < 2.4f && g && (q.Busy || k < .1f); k += Time.deltaTime) { q.Tick(Time.deltaTime); yield return null; } } if (!g) yield break; q.yaw = 120; Sfx.Play(ear, "ppyak", .5f, 1.05f); q.Peep(1, 0); while (g) { q.Tick(Time.deltaTime); yield return null; } }
        StartCoroutine(Walk_()); yield return new WaitForSeconds(2.6f);
    }

    // ── 상자에 넣고 돌보기 ── 신발장 옆 상자. 잠들면 끝
    IEnumerator Dolbom()
    {
        PipNae(); var d = FindAnyObjectByType<Dungji>(FindObjectsInactive.Include); if (!d) { Note("놀이 없음 병아리"); yield break; } Dungji.Story(0, PipHue, false); yield return Run_(d); Set("병아리", 1);
    }
}
