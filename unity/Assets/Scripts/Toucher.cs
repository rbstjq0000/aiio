using System.Collections;
using UnityEngine;

// 가까이 있는 물건을 찾아 E 표시를 띄우고, 누르면 그 물건한테 몸을 맡김. 손에 든 하드 먹는 것도 여기
public class Toucher : MonoBehaviour
{
    public Walker walk; public FolkAnim body, lady; public FollowCam cam; public Talk talk; public AudioSource ear; public Thing[] things;
    [HideInInspector] public Transform eye;       // 쳐다볼 자리
    float still; CharacterController cc; Transform oldLook; float oldRange, quiet; Thing near;

    // 손에 든 하드
    Transform stick, ice; float left; string prize; System.Action done;
    public bool Holding => stick || Meok.one && Meok.one.Busy; public float Left => left;

    void Awake() { cc = GetComponent<CharacterController>(); Eye(); }
    void Eye() { if (!eye) eye = new GameObject("눈길").transform; }

    void Update()
    {
        quiet -= Time.deltaTime; if (stick) Eat(Time.deltaTime); if (walk.busy) return; if (Loose.held) { Loose.held.Carry(this); return; }
        foreach (var q in things) if (q is Road g && g && g.isActiveAndEnabled) talk.Pyo(g.Mun, g.place);
        near = null; float best = 1e9f; foreach (var q in things) { if (!q) continue; float d = q.Far(transform.position); if (d >= q.near) continue; var to = q.Mark - transform.position; to.y = 0; d += to.sqrMagnitude < .02f ? 0 : Vector3.Angle(to, transform.forward) * .0022f; if (d < best) { best = d; near = q; } }
        if (!near) return; still = body.speed > .3f ? .7f : still - Time.deltaTime; if (Meok.one && Meok.one.Busy && still <= 0) return;      // 서서 먹는 동안은 표시를 안 띄움
        talk.Mark(near.Mark, "E", near.word); if (Pad.Use) StartCoroutine(Run(near));
    }

    [System.NonSerialized] public Thing jigeum;      // 지금 만지는 것
    public IEnumerator Run(Thing q)
    {
        var wonrae = transform.position; jigeum = q;
#if EOL
        if (Iyagi.dong && !(q is Road)) Iyagi.DnSonbiugi();
#endif
        if (Meok.one && Meok.one.Busy && !(q is Meok.Hand_ && Meok.one.Sits)) Meok.one.Stop(); if (Loose.held && !(q is Loose)) Loose.held.Fall(); walk.busy = true; cam.still = true; yield return Anjeon.Hae(q.Use(this));
        talk.Hint(); Unlook(); cam.shooting = false; cam.near = 0; body.speed = 0; body.lean = body.tiptoe = body.hop = body.sit = body.kick = 0; body.grip[1].w = 0; if (!Holding) body.grip[0].w = 0; cc.enabled = true; jigeum = null; if (Kkim.Ppaegi(cc, wonrae, $"{q.GetType().Name} {q.word}", out var ppa)) { yield return Go(ppa, transform.eulerAngles.y, new[] { ppa }); cc.enabled = true; Debug.Log($"[이야기] 빼낸 자리 {transform.position:0.00} 넓이 {Kkim.Neolbi(transform.position, cc):0.0}"); } walk.busy = false; yield return null; cam.still = false;
    }

    public void Look(Vector3 at) { Eye(); if (body.look != eye) { oldLook = body.look; oldRange = body.lookRange; } eye.position = at; body.look = eye; body.lookRange = 9; body.lookTilt = 55; }
    public void Unlook() { if (body.look == eye) { body.look = oldLook; body.lookRange = oldRange; } body.lookTilt = 24; }

    // to까지 걸어가서 yaw로 돌아섬. 중간에 피해 갈 데가 있으면 via
    public IEnumerator Go(Vector3 to, float yaw, Vector3? via = null) => Go(to, yaw, via is Vector3 m ? new[] { m } : new Vector3[0]);
    public IEnumerator Go(Vector3 to, float yaw, Vector3[] via)
    {
        cc.enabled = false; to.y = transform.position.y; float v = 0; if (via.Length == 0 && !Gil.Line(transform.position, to)) { var g = Gil.Find(transform.position, to); if (g.Count > 1) { g.RemoveAt(g.Count - 1); via = g.ToArray(); } }      // 상이나 의자를 뚫지 않고 돌아서 감
        foreach (var q in via)
        {
            var m = q; m.y = to.y; float mak = 0, gaji = 1e9f; bool Ga(out float f) { var e = m - transform.position; e.y = 0; f = e.magnitude; return f > .12f; }      // 무엇에 밀려서 못 가면 다음 자리로 넘어감
            while (Ga(out float f)) { if (f < gaji - .01f) { gaji = f; mak = 0; } else if ((mak += Time.deltaTime) > .8f) { Debug.Log($"[이야기] 걷다 막힘 {transform.position:0.00} 갈 데 {m:0.00} 남음 {f:0.00} 높이 {m.y - transform.position.y:0.00}"); break; } v = Mathf.MoveTowards(v, walk.walkSpeed, 7 * Time.deltaTime); Step(m, v); yield return null; }
        }
        for (float t = 0; t < 4 && (to - transform.position).magnitude > .012f; t += Time.deltaTime)
        {
            float d = (to - transform.position).magnitude; v = Mathf.MoveTowards(v, Mathf.Clamp(d * 4.5f, .25f, walk.walkSpeed), 7 * Time.deltaTime); Step(to, v, d < .22f ? yaw : (float?)null); yield return null;
        }
        transform.position = to; body.speed = 0;
        for (float t = 0; t < 1 && Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.y, yaw)) > 1; t += Time.deltaTime) { transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0, yaw, 0), 420 * Time.deltaTime); yield return null; }
        transform.rotation = Quaternion.Euler(0, yaw, 0);
    }

    void Step(Vector3 to, float v, float? yaw = null)
    {
        var d = to - transform.position; transform.position = Vector3.MoveTowards(transform.position, to, v * Time.deltaTime); body.speed = v;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, yaw is float y ? Quaternion.Euler(0, y, 0) : Quaternion.LookRotation(d), 480 * Time.deltaTime);
    }

    // 할머니가 한마디. 방금 했으면 가만히 있음
    public void Lady(bool must, params string[] s) { if (!lady || !must && (quiet > 0 || talk.Telling(false))) return; quiet = 9; talk.Tell(Head(lady), Pick(s)); }
    public void Me(params string[] s) => talk.Tell(Head(body), Pick(s), true);
    // 처음 한 번만 하는 혼잣말. 만질 때마다 중얼거리면 시끄러움
    static readonly System.Collections.Generic.HashSet<string> haetda = new System.Collections.Generic.HashSet<string>(); public void MeHan(params string[] s) { if (haetda.Add(s[0])) Me(s); }
    string last; string Pick(string[] s) { string p; do p = s[Random.Range(0, s.Length)]; while (s.Length > 1 && p == last); return last = p; }
    static Transform Head(FolkAnim f) { foreach (var t in f.GetComponentsInChildren<Transform>()) if (t.name == "Head") return t; return f.transform; }

    // ── 하드 ──
    public void Take(Transform stick, Transform ice, string taste, System.Action done)
    {
        this.stick = stick; this.ice = ice; this.done = done; left = 1; prize = Random.value < .25f ? "한 개 더" : "꽝"; bites = act = 0; next = 1.2f; raise = 0; fix = Vector3.zero;
        foreach (var q in new[] { stick, ice }) { q.gameObject.SetActive(true); q.SetParent(body.palm, true); q.localPosition = Vector3.zero; q.localRotation = Quaternion.identity; }
        ip?.Back(); ip = new Ip(ice, new Color(.97f, .985f, 1), .8f, .75f);
        this.taste = taste;
    }

    string taste; int bites, act; float next, raise, hold, tugT; Vector3 fix; Ip ip; const int Bites = 6;
    // 문 자리. 위에서부터 왼쪽, 오른쪽 귀퉁이 차례로
    Vector3 Spot(int i) => new Vector3(i % 2 == 0 ? -.013f : .013f, .092f - .031f * (i / 2) - (i % 2 == 0 ? 0 : .006f), 0);

    // 가슴 앞에 들고 다니다가 한 입. 입에 대고, 이로 물고 당기면 뚝 부러지고, 씹다가 이가 시림
    // 친구가 한 입. 내가 팔을 내밀면 친구가 고개를 내밀어 크게 베어 묾. 침 바르기는 내 입에 대고 한 번 핥음
    [System.NonSerialized] public bool lend;
    public IEnumerator Hanip(FolkAnim who, float size)
    {
        if (!stick || left <= .01f) yield break; lend = true; var g = body.grip[0]; var n = Nyam.Of(who); PoseHand(0, 1); Vector3 off = Vector3.zero, tip = new Vector3(0, .078f - .031f * (bites / 2), 0); bool bit = false;
        for (float t = 0; t < 2.4f && !bit; t += Time.deltaTime)
        {
            PoseHand(0, 1); var at = ice.TransformPoint(tip); n.Come(at, 1.15f); if (t > .15f) off += (n.Lips + n.Way * .010f - at) * (1 - Mathf.Exp(-7 * Time.deltaTime)); off = Vector3.ClampMagnitude(off, .42f); g.at += off; g.ext = .05f; g.spread = 1; if (t > .8f && (at - n.Lips).magnitude < .020f) bit = true; yield return null;
        }
        for (float t = 0; t < .30f; t += Time.deltaTime) { PoseHand(0, 1); g.at += off; n.Come(ice.TransformPoint(tip), 1.15f); n.tug = Mathf.Min(1, t / .22f); yield return null; }
        n.Snap(1); var p = ice.TransformPoint(tip); ip.Bite(p, Vector3.down, ice.right, .019f * size); ip.Bite(p + Vector3.down * .016f * size, Vector3.down, ice.right, .017f * size); n.Bite(Nyam.Eoreum, 1.3f); bites = Mathf.Min(Bites - 1, bites + Mathf.RoundToInt(2 * size)); left = 1 - bites / (float)Bites; var o0 = off;
        for (float t = 0; t < .5f; t += Time.deltaTime) { PoseHand(0, 1); g.at += o0 * (1 - Mathf.SmoothStep(0, 1, t / .5f)); yield return null; } act = 0; next = 2.6f; raise = 0; fix = Vector3.zero; lend = false;
    }
    public IEnumerator Halgi()
    {
        if (!stick) yield break; lend = true; var g = body.grip[0]; var n = Nyam.Of(body); Vector3 f = Vector3.zero; for (float t = 0; t < 1.7f; t += Time.deltaTime)
        {
            float up = Mathf.SmoothStep(0, 1, Mathf.Clamp01(t / .4f)) * Mathf.SmoothStep(0, 1, Mathf.Clamp01((1.7f - t) / .35f)); PoseHand(up, 1); float u = Mathf.Clamp01((t - .4f) / .85f); var at = ice.TransformPoint(new Vector3(0, Mathf.Lerp(.01f, .088f, Mathf.PingPong(u * 2, 1)), 0)); if (t > .3f && t < 1.35f) { n.Come(at, .5f); f += (n.Lips + n.Way * .012f - at) * (1 - Mathf.Exp(-12 * Time.deltaTime)); n.suck = .5f; } else { n.suck = 0; f = Vector3.Lerp(f, Vector3.zero, 1 - Mathf.Exp(-8 * Time.deltaTime)); } g.at += f; yield return null;
        }
        n.suck = 0; act = 0; next = 1.4f; raise = 0; fix = Vector3.zero; lend = false;
    }
    void Eat(float dt)
    {
        if (lend) return;
        var g = body.grip[0]; var n = Nyam.Of(body); hold = Mathf.MoveTowards(hold, 1, dt * 3); next -= dt; var at = ice.TransformPoint(Spot(Mathf.Min(bites, Bites - 1)));
        if (act == 0) { raise = Mathf.MoveTowards(raise, 0, dt * 2.6f); fix = Vector3.Lerp(fix, Vector3.zero, 1 - Mathf.Exp(-6 * dt)); if (next < 0 && left > 0 && !n.Full && hold >= 1) { act = 1; tugT = 0; } }
        else if (act == 1) { tugT += dt; raise = Mathf.MoveTowards(raise, 1, dt * 2.9f); if (raise > .4f) fix += (n.Lips + n.Way * .004f - at) * (1 - Mathf.Exp(-13 * dt)); n.Come(at, .85f); if (raise >= 1 && ((at - n.Lips).magnitude < .013f || tugT > 1.1f)) { act = 2; tugT = 0; Sfx.Play(ear, "tok", .2f, 1.8f); } }
        else
        {
            tugT += dt / .26f; n.tug = Mathf.Min(1, tugT * 1.2f) * .8f; fix += (Vector3.down * .030f + n.Way * .040f) * dt; if (tugT >= 1)
            {
                n.Snap(.8f); ip.Bite(at, Vector3.down, ice.right, .0165f); n.Bite(bites % 3 == 0 ? Nyam.Eoreum : Nyam.Eoreum2, .7f); bites++; left = 1 - bites / (float)Bites; if (bites == 1) Me(taste); if (left <= .01f) ice.gameObject.SetActive(false); act = 0; next = Random.Range(1.7f, 2.9f);
            }
        }
        if (next < 0 && left <= .01f)
        {
            if (prize != null) { Me(prize == "꽝" ? "꽝이다." : "어, 한 개 더!"); if (prize != "꽝") StartCoroutine(Won()); prize = null; next = 2.4f; }
            else { ip.Back(); stick.gameObject.SetActive(false); stick = null; hold = 0; g.w = 0; done?.Invoke(); return; }
        }
        PoseHand(raise, hold); g.at += fix * raise;
    }

    IEnumerator Won() { yield return new WaitForSeconds(1.6f); Lady(true, "또 나왔니?", "아이고, 삼백 원."); }

    public void PoseHand(float raise, float hold)
    {
        var g = body.grip[0]; g.w = hold; g.ext = .04f; g.spread = Mathf.Lerp(.5f, 1.1f, raise); var chest = transform.TransformPoint(new Vector3(.13f, body.sit > .5f ? .74f : .79f, .22f)); var mouth = body.Mouth + transform.rotation * new Vector3(.035f, -.10f - .05f * (1 - left), .075f);
        g.at = Vector3.Lerp(chest, mouth, Mathf.SmoothStep(0, 1, raise));
    }
}
