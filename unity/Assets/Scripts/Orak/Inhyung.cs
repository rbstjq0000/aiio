using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 인형 뽑기. 집게를 옮겨서 떨구면 제일 가까운 인형을 잡음. 가운데를 잘 잡을수록 덜 미끄러지고, 꼭대기에서 덜컥할 때 많이 놓침. Q는 옆에 가서 들여다보기
public class Inhyung : Thing
{
    Transform hook, stick, btn, cable; readonly List<Rigidbody> dolls = new List<Rigidbody>(); Vector3 hook0, btn0; AudioSource motor; static readonly List<int> gone = new List<int>(); const float Hx = .27f, Hy = .25f, Floor_ = .825f; public Vector3 Stand => At(.02f, -.80f, 0); public int won;
    public override Vector3 Mark => At(.05f, -.46f, 1.02f); public override float Far(Vector3 who) { var p = Stand; return Vector2.Distance(new Vector2(p.x, p.z), new Vector2(who.x, who.z)); }
    static int Bag { get => PlayerPrefs.GetInt("inhyung", 0); set { if (!Purse.memo) PlayerPrefs.SetInt("inhyung", value); } }

    void Start()
    {
        foreach (var q in GetComponentsInChildren<Transform>()) { if (q.name == "hook") hook = q; else if (q.name == "stick") stick = q; else if (q.name == "btn0") btn = q; else if (q.name.StartsWith("doll")) { var b = q.gameObject.AddComponent<Rigidbody>(); b.mass = .1f; b.linearDamping = .4f; b.angularDamping = 2.5f; b.interpolation = RigidbodyInterpolation.Interpolate; b.sleepThreshold = .02f; var s = new GameObject("몸").transform; s.SetParent(q, true); s.position = q.position; Ball(s, Vector3.zero, .054f); dolls.Add(b); } }
        hook0 = hook.position; btn0 = btn.localPosition; motor = gameObject.AddComponent<AudioSource>(); motor.playOnAwake = false; motor.spatialBlend = 1; motor.minDistance = .8f; motor.maxDistance = 6; var box = new GameObject("상자").transform; box.SetParent(transform, false); void W(float x0, float x1, float y0, float y1, float z0, float z1) { var c = box.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(-(x0 + x1) / 2, (z0 + z1) / 2, -(y0 + y1) / 2); c.size = new Vector3(Mathf.Abs(x1 - x0), z1 - z0, Mathf.Abs(y1 - y0)); }
        W(-.5f, .5f, -.5f, .5f, .60f, Floor_ - .004f); W(-.6f, -.355f, -.5f, .5f, .8f, 1.7f); W(.355f, .6f, -.5f, .5f, .8f, 1.7f); W(-.5f, .5f, .335f, .6f, .8f, 1.7f); W(-.5f, .5f, -.6f, -.335f, .8f, 1.7f); W(-.362f, -.120f, -.112f, -.100f, .8f, .972f); W(-.132f, -.120f, -.34f, -.100f, .8f, .972f);
        cable = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform; Destroy(cable.GetComponent<Collider>()); cable.SetParent(transform, true); cable.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(new Color32(120, 122, 126, 255), .6f); Hang(new Vector2(-.24f, -.22f), 0);
        // 기계를 통째로 막아 둔 벽이랑은 안 부딪치게. 안 그러면 인형이 밀려나서 날아감
        foreach (var c in Physics.OverlapBox(At(0, 0, 1.2f), new Vector3(.5f, .6f, .5f), transform.rotation)) if (!c.transform.IsChildOf(transform)) { bak.Add(c); foreach (var d in dolls) foreach (var k in d.GetComponentsInChildren<Collider>()) Physics.IgnoreCollision(c, k); } cheoeum = dolls.Count;
        foreach (var d in dolls) d.AddForce(Random.insideUnitSphere * .02f, ForceMode.Impulse);
    }
    static void Ball(Transform s, Vector3 at, float r) { var c = s.gameObject.AddComponent<SphereCollider>(); c.radius = r; c.center = at; var d = s.gameObject.AddComponent<SphereCollider>(); d.radius = r * .84f; d.center = Quaternion.Inverse(s.rotation) * Vector3.up * .074f; }

    readonly List<Collider> bak = new List<Collider>(); int cheoeum;
    // 거의 다 뽑아 갔으면 주인이 도로 채움
    void Chaeum()
    {
        dolls.RemoveAll(d => !d); if (dolls.Count == 0 || dolls.Count > 4) return; int n0 = dolls.Count;
        for (int i = 0; dolls.Count < cheoeum; i++) { var d = Instantiate(dolls[i % n0].gameObject, dolls[i % n0].transform.parent).GetComponent<Rigidbody>(); d.name = dolls[i % n0].name; d.isKinematic = false; d.transform.SetPositionAndRotation(At(Random.Range(-.08f, .26f), Random.Range(-.04f, .22f), 1.02f + i * .035f), Random.rotation); d.linearVelocity = Vector3.zero; foreach (var c in bak) if (c) foreach (var k in d.GetComponentsInChildren<Collider>()) Physics.IgnoreCollision(c, k); dolls.Add(d); }
    }
    Vector2 spot; float down, swing, swingV; int grab = -1;
    // 레일 자리(xy)랑 내려간 길이
    void Hang(Vector2 p, float d) { spot = p; down = d; var top = At(p.x, p.y, 1.60f); hook.position = top - transform.up * d; hook.localRotation = Quaternion.Euler(0, 0, swing); cable.gameObject.SetActive(d > .01f); cable.position = top - transform.up * d * .5f; cable.localScale = new Vector3(.009f, d * .5f + .02f, .009f); }
    Vector3 Tip => hook.position - hook.up * .335f; Vector2 Flat(Vector3 w) { var p = transform.InverseTransformPoint(w); return new Vector2(-p.x, -p.z); }

    void Hands(FolkAnim b, float w, Vector2 m, float press) { stick.localRotation = Quaternion.Euler(-15 * m.y, 0, 15 * m.x); btn.localPosition = btn0 - Vector3.up * .008f * press; var l = b.grip[1]; var r = b.grip[0]; l.w = r.w = w; l.ext = .055f; r.ext = .085f; l.spread = r.spread = 1; l.at = stick.position + stick.up * .082f; r.at = btn.position + Vector3.up * (.03f * (1 - press) + .006f); b.lean = 10 * w; b.tiptoe = .4f * w; }
    void Cam(Toucher t, bool side) { var p = side ? At(-1.35f, -.70f, 1.36f) : At(.30f, -.66f, 1.60f); t.cam.shot = new Pose(p, Quaternion.LookRotation(At(side ? -.02f : .0f, 0, side ? 1.12f : 1.10f) - p)); t.cam.shotFov = side ? 42 : 58; t.cam.shooting = true; }
    // 집게가 철컥 오므라지고 벌어지는 소리
    static AudioClip Jip() => Sfx.New("집게", .22f, (s, r) => { float e = Mathf.Max(0, s - .035f), w = (float)r.NextDouble() * 2 - 1; return Mathf.Sin(6.2832f * s * 145) * .55f * Mathf.Exp(-s * 34) + w * .35f * Mathf.Exp(-s * 190) + (s > .035f ? (Mathf.Sin(6.2832f * e * 1870) * .30f + Mathf.Sin(6.2832f * e * 2790) * .18f) * Mathf.Exp(-e * 48) + w * .30f * Mathf.Exp(-e * 150) : 0); });
    IEnumerator Slide(FolkAnim b, float to, float speed, System.Action each = null) { motor.clip = Sfx.Clip("rail"); motor.loop = true; motor.volume = .16f; motor.pitch = .8f; motor.Play(); while (Mathf.Abs(down - to) > .002f) { yield return null; Hang(spot, Mathf.MoveTowards(down, to, speed * Time.deltaTime)); each?.Invoke(); } motor.Stop(); }

    public override IEnumerator Use(Toucher t)
    {
        if (t.Holding) { t.Me("다 먹고 하자."); yield break; } if (Purse.Won < 200) { t.Me("이백 원 없는데."); yield return new WaitForSeconds(.6f); yield break; }
        var b = t.body; yield return t.Go(Stand, Yaw(0, 1)); t.talk.low = true; bool side = false; Cam(t, side); t.Look(At(0, 0, 1.0f)); yield return Over(.3f, u => Hands(b, Ease(u), Vector2.zero, 0)); int games = 0;
        while (true)
        {
            Chaeum(); Purse.Money(-200); Sfx.Play(t.ear, "coin", .7f); yield return new WaitForSeconds(.35f); Sfx.Bip(motor, 660, 990, .18f, .2f); t.talk.Hint("W A S D", "움직이기", "Space", "내리기", "Q", "옆에서 보기"); float left = 15, tick = 0; Vector2 v = Vector2.zero, aim = Vector2.zero; bool quit = false; int pick = -1; if (Meok.robot) { float bd = 9; for (int i = 0; i < dolls.Count; i++) if (dolls[i]) { var f = Flat(dolls[i].position); float g = (f - new Vector2(.05f, .02f)).magnitude - dolls[i].position.y; if (g < bd && f.x > -.10f) { bd = g; pick = i; } } if (pick >= 0) aim = Flat(dolls[pick].position); }
            motor.clip = Sfx.Clip("rail"); motor.loop = true; motor.volume = 0; motor.pitch = 1.15f; motor.Play();
            while (left > 0)
            {
                yield return null; float dt = Time.deltaTime; left -= dt; var m = Pad.Move; if (Meok.robot) { var d = aim - spot; m = d.magnitude < .006f ? Vector2.zero : Vector2.ClampMagnitude(d * 22, 1); } if (side && !Meok.robot) m = new Vector2(-m.y, m.x) * -1;
                v = Vector2.MoveTowards(v, m * .17f, dt * .9f); swingV += (-swing * 90 - swingV * 2.2f - v.x * 40) * dt; swing = Mathf.Clamp(swing + swingV * dt, -9, 9); var p = spot + v * dt; Hang(new Vector2(Mathf.Clamp(p.x, -Hx, Hx), Mathf.Clamp(p.y, -Hy, Hy)), 0); Hands(b, 1, m, 0); motor.volume = Mathf.MoveTowards(motor.volume, v.magnitude > .02f ? .14f : 0, dt); t.Look(Tip);
                if (left < 5 && (tick -= dt) < 0) { tick = .5f; Sfx.Bip(t.ear, 880, 880, .05f, .10f); } if (Pad.Again || Pad.Undo) { side = !side; Cam(t, side); } if (Pad.Click || Meok.robot && m == Vector2.zero && left < 14) break; if (Pad.Back) { quit = true; break; }
            }
            motor.Stop(); if (quit) break; t.talk.Hint("Q", "옆에서 보기"); yield return Over(.08f, u => Hands(b, 1, Vector2.zero, u)); Sfx.Play(t.ear, "tok", .5f); StartCoroutine(Over(.2f, u => { swing *= .8f; }));
            // 내려감. 바로 밑 인형 등에 닿으면 멈춤
            float ground = Floor_ + .05f; foreach (var d in dolls) if (d && (Flat(d.position) - spot).magnitude < .06f) ground = Mathf.Max(ground, transform.InverseTransformPoint(d.position).y - .012f); foreach (var d in dolls) if (d) d.WakeUp();
            yield return Slide(b, Mathf.Clamp(1.60f - .335f - ground, 0, .42f), .42f, () => { if (Pad.Again) { side = !side; Cam(t, side); } foreach (var d in dolls) if (d) { var q = d.position - Tip; float far = new Vector2(q.x, q.z).magnitude; if (far > .035f && far < .085f && Mathf.Abs(q.y) < .06f) d.AddForce(new Vector3(q.x, 0, q.z).normalized * .012f, ForceMode.Impulse); } }); Hands(b, 1, Vector2.zero, 0); yield return new WaitForSeconds(.15f);
            grab = -1; float best = .068f; for (int i = 0; i < dolls.Count; i++) if (dolls[i]) { var q = dolls[i].worldCenterOfMass - Tip; float far = new Vector2(q.x, q.z).magnitude; if (Mathf.Abs(q.y) < .085f && far < best) { best = far; grab = i; } } Sfx.Play(motor, Jip(), .5f, .85f); yield return Over(.28f, u => hook.localScale = new Vector3(Mathf.Lerp(1, .80f, Ease(u)), 1, Mathf.Lerp(1, .80f, Ease(u))));
            float hold = 0; Vector3 off = Vector3.zero; Rigidbody got = null; if (grab >= 0) { got = dolls[grab]; got.isKinematic = true; off = got.position - hook.position; float upright = Vector3.Dot(got.rotation * Quaternion.Inverse(Rest(got)) * Vector3.up, Vector3.up); hold = 1.18f - best / .068f * .95f - (1 - Mathf.Abs(upright)) * .25f + Random.Range(-.08f, .12f); } float slip = 0;
            void Carry() { if (!got) return; slip += Mathf.Max(0, .55f - hold) * .17f * Time.deltaTime; got.MovePosition(hook.position + off - Vector3.up * slip); got.MoveRotation(Quaternion.AngleAxis(swing * .6f, transform.forward) * got.rotation); if (slip > .042f) Let(t); } void Let(Toucher q) { got.isKinematic = false; got.linearVelocity = Vector3.down * .1f; got = null; Sfx.Play(q.ear, "pusi", .3f); q.Me("야, 왜 놔!", "아까 그 형은 한 번에 뽑던데."); }
            yield return Slide(b, 0, .22f, Carry); swingV += 60; Sfx.Play(motor, "teok", .4f); if (got) { slip += Mathf.Max(0, .62f - hold) * .10f; hold -= .10f; } float wait = 0; while (wait < .35f) { yield return null; wait += Time.deltaTime; Swing(); Hang(spot, 0); Carry(); }
            // 구멍 위로
            motor.clip = Sfx.Clip("rail"); motor.volume = .14f; motor.pitch = 1.15f; motor.Play(); var hole = new Vector2(-.24f, -.22f); while ((spot - hole).magnitude > .004f) { yield return null; Swing(); Hang(Vector2.MoveTowards(spot, hole, .20f * Time.deltaTime), 0); Carry(); t.Look(Tip); } motor.Stop(); void Swing() { swingV += (-swing * 90 - swingV * 2.2f) * Time.deltaTime; swing = Mathf.Clamp(swing + swingV * Time.deltaTime, -9, 9); }
            yield return Over(.2f, u => hook.localScale = new Vector3(Mathf.Lerp(.80f, 1, u), 1, Mathf.Lerp(.80f, 1, u))); Sfx.Play(motor, Jip(), .4f, 1.1f); bool win = false; if (got) { var fell = got; got = null; fell.isKinematic = false; fell.linearVelocity = Vector3.zero; for (float s = 0; s < 1.2f && !win; s += Time.deltaTime) { yield return null; var f = Flat(fell.position); if (transform.InverseTransformPoint(fell.position).y < .93f && f.x < -.13f && f.y < -.11f) win = true; } if (win) { Sfx.Play(t.ear, "teok", .6f, .8f); yield return new WaitForSeconds(.25f); won++; Bag++; yield return Show(t, fell); } else t.Me("아, 저거 툭 치면 떨어지겠는데."); } else if (grab < 0) t.Me("아, 옆에서 보고 할걸.", "분명히 바로 위에 있었는데.");
            games++; t.talk.Hint("E", "한 판 더 200원", "Esc", "그만"); float idle = 0; bool more = false; while (true) { yield return null; idle += Time.deltaTime; if (Pad.Use || Meok.robot && idle > .6f && games < 2) { more = true; break; } if (Pad.Back || Meok.robot && idle > .6f) break; } if (!more) break; if (Purse.Won < 200) { t.Me("아, 이백 원 더 없나."); yield return new WaitForSeconds(.7f); break; } Cam(t, side); Hands(b, 1, Vector2.zero, 0);
        }
        if (Meok.robot) Debug.Log($"[맞대] 인형 {won}개 / {games}판"); t.talk.Hint(); t.talk.low = false; t.cam.shooting = false; yield return Over(.25f, u => Hands(b, 1 - Ease(u), Vector2.zero, 0)); b.grip[0].w = b.grip[1].w = 0;
    }
    readonly Dictionary<Rigidbody, Quaternion> rest = new Dictionary<Rigidbody, Quaternion>(); Quaternion Rest(Rigidbody r) { if (!rest.TryGetValue(r, out var q)) rest[r] = q = r.transform.parent.rotation; return q; }

    // 나온 인형을 꺼내서 머리 위로 번쩍
    IEnumerator Show(Toucher t, Rigidbody d)
    {
        var b = t.body; Destroy(d.GetComponent<Rigidbody>()); foreach (var c in d.GetComponentsInChildren<Collider>()) Destroy(c); var o = d.transform; var p = At(-.55f, -2.05f, 1.35f); t.cam.shot = new Pose(p, Quaternion.LookRotation(t.transform.position + Vector3.up * .98f - p)); t.cam.shotFov = 40; o.position = At(-.20f, -.42f, .38f); var a = b.grip[0].at; var l = b.grip[1].at;
        yield return Over(.35f, u => { b.lean = 10 + 38 * Ease(u); b.grip[0].at = Vector3.Lerp(a, o.position, Ease(u)); b.grip[1].w = 1 - u; }); float yaw0 = t.transform.eulerAngles.y; Sfx.Play(t.ear, "rustle", .4f); var from = o.position; t.Unlook(); var turn = Quaternion.Inverse(Rest(d)) * o.rotation;
        Vector3 Up(float side_) => t.transform.position + t.transform.rotation * new Vector3(side_, .98f, .25f); yield return Over(.5f, u => { float k = Ease(u); b.lean = 48 * (1 - k); t.transform.rotation = Quaternion.Euler(0, yaw0 + 165 * k, 0); o.position = Vector3.Lerp(from, Up(0) + Vector3.up * .02f, k); o.rotation = Quaternion.Slerp(o.rotation, t.transform.rotation * Quaternion.Euler(0, 180, 0), k); b.grip[0].at = o.position + t.transform.right * .06f; b.grip[1].at = o.position - t.transform.right * .06f; b.grip[1].w = k; });
        t.Me("앗싸, 이거 내 거다!", "누나가 또 달라 그러겠다."); for (float s = 0; s < 1.5f; s += Time.deltaTime) { yield return null; b.hop = Mathf.Abs(Mathf.Sin(s * 9)) * .07f * Mathf.Clamp01(1.4f - s); o.position = Up(0) + Vector3.up * (.02f + b.hop); b.grip[0].at = o.position + t.transform.right * .06f; b.grip[1].at = o.position - t.transform.right * .06f; } b.hop = 0;
        yield return Over(.35f, u => { float k = Ease(u); t.transform.rotation = Quaternion.Euler(0, yaw0 + 165 * (1 - k), 0); b.grip[0].w = b.grip[1].w = 1 - k; o.localScale = Vector3.one * (1 - k); }); Destroy(o.gameObject); t.transform.rotation = Quaternion.Euler(0, yaw0, 0);
    }
}
