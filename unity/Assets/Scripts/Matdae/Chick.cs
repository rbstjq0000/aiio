using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 병아리 한 마리의 몸. 걷기, 쪼기, 물 마시기, 두리번, 졸기를 뼈 없이 조각을 돌려서 함. 자리는 p(부모 기준), 앞이 +z
// 자란 만큼(age) 몸이 다름: 0 솜털, 1 날개깃 난 것, 2 털이 삐죽삐죽한 것, 3 볏 난 어린 닭. 모델은 dak.py
public class Chick
{
    public static readonly Color[] Dye = { new Color(1.30f, .96f, .34f), new Color(1.15f, .58f, .72f), new Color(.42f, .74f, 1), new Color(.52f, .88f, .46f), new Color(1, .60f, .28f) }; public static readonly string[] Named = { "노란", "분홍", "파란", "초록", "주황" };
    // 나이마다 다른 치수. 몸 높이, 목이랑 머리랑 날개랑 다리 자리, 발목 높이, 앉을 때랑 쪼을 때 내려가는 만큼, 부리 끝
    class Fit { public float body, ankle, sink, k, drop, bill, size; public Vector3 neck, head, wing, leg; }
    static readonly Fit[] Fits = {
        new Fit { body = .0325f, neck = new Vector3(0, .0120f, .006f), head = new Vector3(0, .0155f, .0025f), wing = new Vector3(.0225f, .0025f, .004f), leg = new Vector3(.0085f, .0135f, -.001f), ankle = .0030f, sink = .0085f, k = 1, drop = .001f, bill = .0290f, size = 1.12f },
        new Fit { body = .0440f, neck = new Vector3(0, .0150f, .010f), head = new Vector3(0, .0200f, .0035f), wing = new Vector3(.0295f, .0040f, .006f), leg = new Vector3(.0110f, .0190f, -.001f), ankle = .0036f, sink = .0130f, k = 1.3f, drop = .004f, bill = .0355f, size = 1.08f },
        new Fit { body = .0680f, neck = new Vector3(0, .0210f, .019f), head = new Vector3(0, .0320f, .006f), wing = new Vector3(.0405f, .0070f, .012f), leg = new Vector3(.0165f, .0330f, -.002f), ankle = .0055f, sink = .0240f, k = 1.85f, drop = .011f, bill = .0440f, size = 1.04f },
        new Fit { body = .0960f, neck = new Vector3(0, .0300f, .027f), head = new Vector3(0, .0460f, .008f), wing = new Vector3(.0565f, .0100f, .018f), leg = new Vector3(.0230f, .0480f, -.003f), ankle = .0075f, sink = .0340f, k = 2.5f, drop = .018f, bill = .0515f, size = 1 } };
    readonly Fit f; public readonly int age; readonly float deep; public float Tall => (f.body + f.neck.y + f.head.y) * f.size; public float Size => f.k;
    public readonly Transform root; readonly Transform body, neck, head, bill, jaw, eyes, shut; readonly Transform[] wing = new Transform[2], leg = new Transform[2], foot = new Transform[2]; public Vector3 p; public float yaw, calm = .4f, joy, sleepy, cold, hot, gaze; public int hue; Vector3 goal; float speed, step, wait, peck, turn, tilt, chirp, open, flap, blink, sip, crow, clock; public bool lifted, sit, wild = true, mute; public AudioSource ear; float vol = .30f; int pecks;
    public System.Func<Vector3, Vector3> fence; public System.Action onSip;
    public Chick(Transform parent, int hue, AudioSource ear, int age = 0)
    {
        this.hue = hue; this.ear = ear; this.age = age = Mathf.Clamp(age, 0, 3); f = Fits[age]; var s = Stuff.One; root = new GameObject("병아리").transform; root.SetParent(parent, false); var mb = new MaterialPropertyBlock(); var dye = Color.Lerp(Dye[hue], new Color(1.02f, .99f, .92f), age * .34f); mb.SetColor("_BaseColor", dye); mb.SetColor("_EmissionColor", dye * .16f);
        // 물들인 털은 갓난 솜털뿐. 새로 나는 깃은 흰색이라 크면서 물이 빠짐
        Transform N(string n, Transform up, Vector3 at, bool dyed) { var t = new GameObject(n).transform; t.SetParent(up, false); t.localPosition = at; t.gameObject.AddComponent<MeshFilter>().sharedMesh = s.Chu("s" + age + n, out var m); var r = t.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = dyed || n == "bf" ? s.fluff : m; if (dyed) r.SetPropertyBlock(mb); return t; }
        body = N("body", root, new Vector3(0, f.body, 0), true); N("bf", body, Vector3.zero, false); neck = N("neck", body, f.neck, true); head = N("head", neck, f.head, true); bill = N("bill", head, Vector3.zero, false); jaw = N("jaw", head, Vector3.zero, false); eyes = N("eyes", head, Vector3.zero, false); shut = N("shut", head, Vector3.zero, false); N("comb", head, Vector3.zero, false); { float hr = f.bill / 1.29f; var o = new GameObject("입속").transform; o.SetParent(head, false); o.localPosition = new Vector3(0, -.17f * hr, .90f * hr); o.localScale = new Vector3(.30f, .15f, .36f) * hr; o.gameObject.AddComponent<MeshFilter>().sharedMesh = s.Ball; o.gameObject.AddComponent<MeshRenderer>().sharedMaterial = s.Plain(new Color32(176, 58, 52, 255), .3f); }
        for (int i = 0; i < 2; i++) { float x = i == 0 ? 1 : -1; wing[i] = N("wing", body, new Vector3(x * f.wing.x, f.wing.y, f.wing.z), true); if (i == 0) wing[i].localScale = new Vector3(-1, 1, 1); leg[i] = N("leg", root, new Vector3(x * f.leg.x, f.leg.y, f.leg.z), false); foot[i] = N("foot", root, new Vector3(x * f.leg.x, 0, f.leg.z), false); }
        wait = Random.value * 2; blink = Random.value * 3; chirp = Random.Range(.5f, 4); clock = Random.value * 9; root.localScale = Vector3.one * f.size;
        // 부리 끝이 바닥에 딱 닿을 만큼만 숙이게 미리 맞춰 둠
        { float lo = .2f, hi = 1.4f; for (int i = 0; i < 24; i++) { float m = (lo + hi) / 2; if (Low(m) > .003f) lo = m; else hi = m; } deep = lo; }
    }
    const float PA = 60, PB = 44, PC = -8; float Low(float t) { var r1 = Quaternion.Euler(PA * t, 0, 0); var r2 = r1 * Quaternion.Euler(PB * t, 0, 0); var r3 = r2 * Quaternion.Euler(PC * t, 0, 0); return f.body - f.drop * t + (r1 * f.neck + r2 * f.head + r3 * new Vector3(0, -.13f * f.bill, f.bill)).y; }
    float Pitch => age switch { 0 => 1, 1 => .90f, 2 => .70f, _ => 1 };
    public void Volume(float v) => vol = v;
    public void Peep(float pitch = 1, float v = 1) { if (ear && !mute) { if (age < 3) Sfx.Play(ear, "ppyak", vol * v, pitch * Pitch * Random.Range(.94f, 1.08f)); else Sfx.Play(ear, Cluck, vol * v * 1.2f, pitch * Random.Range(.90f, 1.12f)); } open = 1; }
    float hum; public void Peep_(float dt) { if ((hum -= dt) > 0) return; hum = Random.Range(.5f, 1.1f); Peep(.86f, .45f); }      // 쓰다듬을 때 작게
    static AudioClip Cluck => Sfx.New("꼬꼬", .13f, (t, r) => { float g = 430 - 1500 * t, e = Mathf.Clamp01(t * 90) * Mathf.Exp(-t * 26); float w = Mathf.Sin(6.2832f * g * t); return (w * .5f + Mathf.Sin(12.566f * g * t) * .32f + Mathf.Sin(18.85f * g * t) * .2f + ((float)r.NextDouble() - .5f) * .25f * Mathf.Exp(-t * 60)) * e; });
    // 어린 수탉이 처음 우는 소리. 꼬, 끼, 오에서 목소리가 갈라짐
    static float ph; public static AudioClip Kkokkio => Sfx.New("꼬끼오", 1.75f, (t, r) =>
    {
        float f0, e; if (t < .02f) ph = 0; if (t < .20f) { f0 = 430 + 500 * t; e = Mathf.Sin(t / .20f * Mathf.PI); } else if (t < .26f) { f0 = 560; e = 0; } else if (t < .48f) { f0 = 640 + 900 * (t - .26f); e = Mathf.Sin((t - .26f) / .22f * Mathf.PI) * 1.1f; } else { float u = (t - .48f) / 1.27f; f0 = Mathf.Lerp(900, 560, u * u) * (u > .34f && u < .44f ? .52f : 1) + 26 * Mathf.Sin(t * 58) * u; e = Mathf.Clamp01(u * 14) * Mathf.Pow(1 - u, .8f) * (u > .34f && u < .44f ? .55f : 1); }
        ph += f0 / 32000; float q = 0; for (int k = 1; k < 7; k++) q += Mathf.Sin(6.2832f * ph * k) * (k == 1 ? .5f : k == 2 ? .8f : k == 3 ? .7f : .3f / (k - 2)); return (q * .24f + ((float)r.NextDouble() - .5f) * .10f) * e;
    });
    public void Crow() { crow = 1.8f; speed = 0; peck = 0; wait = 2; if (ear) Sfx.Play(ear, Kkokkio, Mathf.Min(1, vol * 2.2f), Random.Range(.97f, 1.04f)); } public bool Crowing => crow > 0;
    public void To(Vector3 g, float v) { goal = g; speed = v; wait = 0; peck = 0; sip = 0; } public bool Busy => speed > 0; public float Speed => speed; public void Eat() { peck = .9f; speed = 0; wait = 1.2f; pecks = 0; } public void Sip() { sip = 1.25f; speed = 0; wait = 1.4f; } public bool Sipping => sip > 0; public bool Eating => peck > 0;
    public void Fright(Vector3 from, float k) { calm = Mathf.Max(0, calm - k * .5f); var d = p - from; d.y = 0; To(p + d.normalized * Random.Range(.10f, .20f), .42f); flap = 1; Peep(1.25f); } public void Flap(float v = 1) => flap = v;
    public void Tick(float dt)
    {
        clock += dt; chirp -= dt * (1 + cold * 5); if (chirp < 0) { chirp = Random.Range(1.2f, 5.5f) * (1 + sleepy * 3); if (sleepy < .7f && crow <= 0) { Peep(1 + cold * .14f, .7f + cold * .3f); if (Random.value < .4f) chirp = .16f; } } open = Mathf.MoveTowards(open, 0, dt * 8); flap = Mathf.MoveTowards(flap, 0, dt * 1.8f); crow = Mathf.Max(0, crow - dt); blink -= dt; if (blink < -.10f) blink = Random.Range(1.5f, 4); bool closed = blink < 0 || sleepy > .6f || joy > .55f || crow > 0 && crow < 1.3f; eyes.gameObject.SetActive(!closed); shut.gameObject.SetActive(closed);
        float moving = 0, K = f.k, stride = 1.5f * (f.leg.y - f.ankle); if (!lifted)
        {
            if (speed > 0) { var g = fence != null ? fence(goal) : goal; var d = g - p; d.y = 0; float L = d.magnitude; if (L < .008f * K) speed = 0; else { float want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; yaw = Mathf.MoveTowardsAngle(yaw, want, 620 * dt); float al = Mathf.Max(0, Mathf.Cos(Mathf.DeltaAngle(yaw, want) * Mathf.Deg2Rad)); float s = Mathf.Min(L, speed * al * dt); p += d / L * s; step += s / stride / f.size; moving = Mathf.Clamp01(speed * al * 5 / K); } }
            else if (wild && crow <= 0) { wait -= dt; if (wait < 0) { float r = Random.value; if (sit) { wait = Random.Range(1, 3); turn = Random.Range(-40, 40); } else if (r < .42f) To(p + Quaternion.Euler(0, yaw + Random.Range(-90, 90), 0) * Vector3.forward * Random.Range(.04f, .14f), Random.Range(.07f, .16f) * Mathf.Sqrt(K)); else if (r < .75f) { peck = .9f; wait = 1.2f; pecks = 0; } else { turn = Random.Range(-55, 55); wait = Random.Range(.5f, 1.4f); } } }
            peck = Mathf.Max(0, peck - dt);
        }
        // 물 한 모금 머금고 하늘 쳐다보기
        float dip = 0, sky = 0; if (sip > 0) { float was = sip; sip = Mathf.Max(0, sip - dt); float u = 1.25f - sip; dip = Mathf.Clamp01(Mathf.Min(u / .22f, (.46f - u) / .14f)); sky = Mathf.Clamp01(Mathf.Min((u - .44f) / .16f, (1.22f - u) / .16f)); if (was > .85f && sip <= .85f) onSip?.Invoke(); if (sky > .5f) open = Mathf.Max(open, .35f + .35f * Mathf.Sin(u * 26)); } sky = Mathf.Max(sky, gaze); float cry = crow > 0 ? Mathf.Clamp01(Mathf.Min((1.8f - crow) * 7, crow * 4)) : 0; if (cry > .5f) open = 1.7f; if (hot > .4f) open = Mathf.Max(open, .5f + .4f * Mathf.Sin(clock * 24));
        float pk = peck > 0 ? Mathf.Pow(Mathf.Max(0, Mathf.Sin((.9f - peck) / .9f * Mathf.PI * 3)), 2) : 0; if (pk > .9f && pecks < Mathf.FloorToInt((.9f - peck) / .3f) + 1) { pecks++; if (ear) Sfx.Play(ear, "tagak", vol * .25f, 2.2f); } pk = Mathf.Max(pk, dip * .86f) * deep; turn = Mathf.Lerp(turn, 0, dt * .6f); tilt = Mathf.Lerp(tilt, turn, 1 - Mathf.Exp(-14 * dt)); float w = Mathf.Sin(step * Mathf.PI), down = sit || lifted ? 1 : sleepy, huddle = cold * (1 - moving);
        float shiver = huddle * .0007f * K * Mathf.Sin(clock * 88); root.localPosition = p; root.localRotation = Quaternion.Euler(0, yaw, 0) * lean; float spread = .20f * w * w * f.leg.y * moving; body.localPosition = new Vector3(shiver, f.body - f.sink * down - f.drop * pk - spread + Mathf.Abs(w) * .0022f * K * moving, 0);
        body.localRotation = Quaternion.Euler(pk * PA + 3 * moving + Mathf.Sin(Time.time * 3 + yaw) * 1.2f * (1 - moving) - 12 * sky - 26 * cry, 0, w * 6 * moving); body.localScale = Vector3.one * (1 + .07f * huddle); float bob = moving * Mathf.Sin(step * 2 * Mathf.PI) * .0022f * K; float still = Mathf.Sin(clock * 1.9f + yaw) * 2;
        float tuck = Mathf.Max(Mathf.Max(sleepy, huddle), lifted ? .3f : 0); neck.localRotation = Quaternion.Euler(pk * PB + still * .6f - 10 * sky - 10 * cry, tilt * .25f * (1 - pk), 0); neck.localScale = new Vector3(1, 1 - .22f * tuck + .16f * cry, 1); head.localPosition = f.head + new Vector3(0, -.003f * K * tuck - .002f * K * joy, bob); head.localRotation = Quaternion.Euler(pk * PC + sleepy * 22 - joy * 12 - 40 * sky - 8 * cry, tilt * .85f * (1 - pk), tilt * .22f + joy * 14 * Mathf.Sin(Time.time * 1.7f));
        { float op = Mathf.Min(open, 1.25f); bill.localRotation = Quaternion.Euler(-4.5f * op, 0, 0); jaw.localRotation = Quaternion.Euler(8.5f * op, 0, 0); }
        for (int i = 0; i < 2; i++)
        {
            float x = i == 0 ? 1 : -1, g = flap * (30 + 34 * Mathf.Sin(clock * (age < 2 ? 46 : 34))) + 3 * joy + (hot > 0 ? hot * (20 + 3 * Mathf.Sin(clock * 9)) : 0) + 10 * huddle * .3f; wing[i].localRotation = Quaternion.Euler(0, 0, x * g) * Quaternion.Euler(0, x * 4, 0);
            // 발은 땅을 딛고 다리가 거기까지 뻗음. 앞으로 나가는 발만 듦
            float len = f.leg.y - f.ankle, fz = -x * w * .72f * len * moving, up = Mathf.Max(0, -x * Mathf.Cos(step * Mathf.PI)) * .30f * len * moving; var hip = new Vector3(x * f.leg.x, f.leg.y - f.sink * down - spread - f.drop * pk * .5f, f.leg.z); var fo = new Vector3(hip.x * (1 - .25f * moving), up, f.leg.z + fz + (down > .5f ? .3f * len : 0)); if (lifted) fo.y = hip.y - f.ankle - .45f * len; foot[i].localPosition = fo; foot[i].localRotation = Quaternion.Euler(lifted ? 55 : up / len * 130, x * 9, 0); var v = fo + Vector3.up * f.ankle - hip; leg[i].localPosition = hip; leg[i].localRotation = Quaternion.FromToRotation(Vector3.down, v); leg[i].localScale = new Vector3(1, Mathf.Max(.08f, v.magnitude / len), 1);
        }
    }
    public Quaternion lean = Quaternion.identity; public Vector3 Top => body.TransformPoint(new Vector3(0, .024f * f.k, -.002f)); public Vector3 Crown => head.TransformPoint(new Vector3(0, .023f * Mathf.Pow(f.k, .65f), -.002f)); public Vector3 Beak => head.TransformPoint(new Vector3(0, 0, f.bill)); public Transform Body => body;
}

// 내 병아리. 어디 가든 뒤에 졸졸 따라옴. E로 쪼그려 앉아 쓰다듬고 좁쌀 줌
public class Pet : Jari
{
    static Pet one; Chick q; readonly List<Vector3> trail = new List<Vector3>(); float stop, tail; bool on; readonly List<Transform> seed = new List<Transform>();
    public static void Call(int hue, Toucher t, Vector3? from = null)
    {
        if (one || !Pocket.one) return;
#if IYAGI
        if (Iyagi.one) return;      // 이야기에서는 안 따라다님. 거기 나오는 병아리는 대본대로만
#endif
        Dungji.Out(true); var g = new GameObject("내 병아리"); one = g.AddComponent<Pet>(); one.word = "병아리"; one.near = .95f; one.t = t; var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 0; one.q = new Chick(null, hue, a, Dungji.Age) { wild = false }; one.q.p = Ground(from ?? t.transform.position - t.transform.forward * .5f); one.q.Volume(.07f); t.things = new List<Thing>(t.things) { one }.ToArray(); }
    // 상자에 넣을 때 데려감
    public static Chick Take(out Vector3 at) { at = Vector3.zero; if (!one) return null; var q = one.q; at = q.p; one.t.things = System.Array.FindAll(one.t.things, x => x != one); q.root.SetParent(null, true); Destroy(one.gameObject); one = null; return q; } public static bool Near(Vector3 w, float r) => one && (one.q.p - w).magnitude < r; public static bool Here => one;
    static Vector3 Ground(Vector3 p) => Physics.Raycast(p + Vector3.up * .6f, Vector3.down, out var h, 2, ~0, QueryTriggerInteraction.Ignore) && h.point.y < p.y + .35f ? h.point : p;
    public override Vector3 Mark => q.p + Vector3.up * .30f; public override float Far(Vector3 w) { if (q == null || stop < .8f) return 99; var d = w - q.p; d.y = 0; return d.magnitude + .25f; }
    void LateUpdate()
    {
        if (q == null || on || !t) return; float dt = Mathf.Min(Time.deltaTime, .05f); var w = t.transform.position; if (trail.Count == 0 || (trail[trail.Count - 1] - w).magnitude > .12f) trail.Add(w); while (trail.Count > 60) trail.RemoveAt(0); float d = new Vector2(w.x - q.p.x, w.z - q.p.z).magnitude; if (d > 6) { q.p = Ground(w - t.transform.forward * .6f); trail.Clear(); trail.Add(w); }
        float far = .50f + .05f * q.Size; if (d > far) { while (trail.Count > 1 && (trail[0] - q.p).magnitude < .30f) trail.RemoveAt(0); var g = trail[0]; if ((g - q.p).magnitude > d) g = w; q.To(new Vector3(g.x, q.p.y, g.z), Mathf.Clamp((d - .30f) * 1.9f, .15f, 3.2f)); stop = 0; } else { if (d < far - .13f && q.Busy) q.To(q.p, 0); stop += dt; if (stop > 1 && Random.value < dt * .4f) q.Eat(); } tail -= dt; if (tail < 0) { tail = .12f; q.p.y = Mathf.Lerp(q.p.y, Ground(q.p).y, .6f); } q.Tick(dt);
    }
    public override IEnumerator Use(Toucher t)
    {
        on = true; step = "돌보기"; var me = Pocket.one.me; var p = q.p; var v = p - t.transform.position; v.y = 0; if (v.magnitude < .05f) v = t.transform.forward; v.Normalize(); float rise = 0; yield return t.Go(p - v * (.38f + .02f * q.Size), Quaternion.LookRotation(v).eulerAngles.y); me.Go(Acting.Squat); t.cam.near = 1; q.To(q.p, 0); q.yaw = Quaternion.LookRotation(-v).eulerAngles.y; Side(p, v); t.talk.Hint("왼쪽 단추", "좁쌀 주기", "E", "일어나기"); float x = 0, drop = 0, peck = 0; int ate = 0; bool told = false; var hand = p + Vector3.up * .2f; seed.Clear();
        while (true)
        {
            x += dt; rise = Mathf.MoveTowards(rise, 1, dt * 3); bool feed = Meok.robot ? x > 2.6f && x < 4 : Pad.Hit; if (x > .5f && (Meok.robot ? x > 6 : Pad.Use || Pad.Back)) break; Vector3 to; if (feed) { to = p - v * .02f + t.transform.right * .10f + Vector3.up * (.17f + .01f * Mathf.Sin(x * 30)); drop -= dt; if (drop < 0 && seed.Count < 60) { drop = .06f; var g = new GameObject("좁쌀").transform; g.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Ball; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(new Color32(236, 196, 92, 255), .3f); g.localScale = Vector3.one * .005f; var r = Random.insideUnitCircle * .035f; t.StartCoroutine(Drop(g, hand - Vector3.up * .04f, p.y + .002f, new Vector3(r.x, 0, r.y))); seed.Add(g); if (Random.value < .4f) Sfx.Play(t.ear, "sabak", .12f, 2.2f); } q.joy = Mathf.MoveTowards(q.joy, 0, dt * 2); }
            else { bool food = seed.Count > 0; float k = x * 5; to = food ? p + t.transform.right * .16f + Vector3.up * .14f - v * .1f : q.Crown - v * .010f * Mathf.Sin(k) + Vector3.up * (.035f + .006f * Mathf.Cos(k)); q.joy = Mathf.MoveTowards(q.joy, food ? 0 : 1, dt * .7f); q.sit = q.joy > .6f; if (q.joy > .9f && !told) { told = true; t.Me("귀엽다.", "어, 존다."); } }
            peck -= dt; if (seed.Count > 0 && !q.Busy && peck <= 0) { Transform n = null; float b = 9; foreach (var s in seed) if (s && s.position.y < p.y + .01f) { float m = (s.position - q.p).magnitude; if (m < b) { b = m; n = s; } } if (n) { var g = n.position; var d = g - q.p; d.y = 0; q.sit = false; float rb = .045f + .034f * (q.Size - 1); if (d.magnitude > rb + .017f) q.To(new Vector3(g.x, q.p.y, g.z) - d.normalized * rb, .22f * Mathf.Sqrt(q.Size)); else { q.Eat(); peck = .75f; q.yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; for (int i = seed.Count - 1, c = 0; i >= 0 && c < 4; i--) if ((seed[i].position - g).magnitude < .03f + .01f * q.Size) { Destroy(seed[i].gameObject); seed.RemoveAt(i); ate++; c++; } if (ate > 16 && ate < 21) { ate = 30; t.Me("잘 먹네."); } } } }
            hand = Vector3.Lerp(hand, to, 1 - Mathf.Exp(-12 * dt)); me.reach = hand; me.reachW = rise; me.See(q.p + Vector3.up * .05f); q.Tick(dt); last = $"좁쌀 {ate}"; yield return null;
        }
        foreach (var s in seed) if (s) Destroy(s.gameObject, 3); seed.Clear(); q.joy = 0; q.sit = false; t.cam.near = 0; t.cam.shooting = false; t.talk.low = false; me.lookW = 0; me.Off(); t.talk.Hint(); step = ""; trail.Clear(); on = false; yield return new WaitForSeconds(.25f);
    }
    // 얼굴이랑 병아리가 같이 보이게 옆에서. 막힌 쪽은 피하고, 다 막혔으면 평소대로
    void Side(Vector3 p, Vector3 v)
    {
        var at = p - v * .17f + Vector3.up * .33f; var r = Vector3.Cross(Vector3.up, v); foreach (float s in new[] { -1f, 1f }) { var c = at + r * s * 1.25f + v * .62f + Vector3.up * .36f; if (Physics.Linecast(at, c, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue; t.cam.shot = new Pose(c, Quaternion.LookRotation(at - c)); t.cam.shotFov = 40; t.cam.shooting = true; t.talk.low = true; return; }
    }
    static IEnumerator Drop(Transform s, Vector3 a, float y, Vector3 off) { float v = 0; s.position = a; while (s && s.position.y > y) { v += 9 * Time.deltaTime; s.position = new Vector3(a.x + off.x * Mathf.InverseLerp(a.y, y, s.position.y), Mathf.Max(y, s.position.y - v * Time.deltaTime), a.z + off.z * Mathf.InverseLerp(a.y, y, s.position.y)); yield return null; } }
}
