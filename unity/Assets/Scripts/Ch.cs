using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 추억의 물건이랑 놀이기구 바탕. 장면에 미리 안 넣어 두고, 장면이 열릴 때 Chueok.Set이 놓음. 자리는 블렌더 좌표(V가 바꿔 줌)
// 하나 더 만들려면: Ch를 물려받아 Do()를 쓰고, 장면별 놓는 함수(ChNol.Lay 같은 것)에서 Put<T>()
public abstract class Ch : Thing
{
    public Vector3 stand; public float high = .4f, face = 999; public Vector3[] via = new Vector3[0]; public bool off;
    protected Toucher t; protected Acting me; protected FolkAnim b; protected bool mine; protected static float dt => Time.deltaTime; protected static bool Robot => Meok.robot; protected Transform T => t.transform; protected float H = .5f;
    public static Vector3 V(float x, float y, float z = 0) => new Vector3(-x, z, -y);
    public float Face { get { if (face < 900) return face; var d = transform.position - stand; return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; } }
    public override Vector3 Mark => transform.position + Vector3.up * high;
    public override float Far(Vector3 who) { if (off) return 99; var d = who - stand; d.y = 0; return d.magnitude; }
    public static A Put<A>(string word, Vector3 at, Vector3 stand, float near = .75f, float high = .4f) where A : Ch { var o = new GameObject(word).AddComponent<A>(); o.transform.position = at; var d = stand - at; d.y = 0; if (d.sqrMagnitude > 1e-4f) o.transform.rotation = Quaternion.LookRotation(d); o.word = word; o.stand = stand; o.near = near; o.high = high; Chueok.list.Add(o); return o; }

    protected virtual bool Walks => true; protected virtual bool Wide => false; protected abstract IEnumerator Do();      // Wide면 카메라가 기구에 안 걸림
    public override IEnumerator Use(Toucher t)
    {
        this.t = t; b = t.body; me = Pocket.one && Pocket.one.me ? Pocket.one.me : t.GetComponent<Acting>(); var back = me.Keep(); mine = true; t.cam.ghost = Wide; if (Walks) yield return t.Go(stand, Face, via); if (H == .5f) foreach (var q in b.GetComponentsInChildren<Transform>()) if (q.name == "Hips") H = Mathf.Clamp(q.position.y - T.position.y, .4f, .7f);
        yield return Do(); mine = false; t.cam.ghost = false; t.talk.Hint(); back(); me.hop = 0; me.quick = 4; me.shake = 0; b.arms = b.crouch = b.dash = b.sit = b.kick = b.lean = 0; b.fold[0] = b.fold[1] = 0; b.still = false; b.grip[0].w = b.grip[1].w = 0; t.cam.shooting = false; t.talk.low = false; if (t.cam.roll != 0 && !Dizz.On_) t.cam.roll = 0; Upright();
    }
    protected void Upright() { T.rotation = Quaternion.Euler(0, T.eulerAngles.y, 0); }

    // ── 자주 쓰는 짓 ──
    protected void Say(params string[] s) => t.Me(s); protected void Snd(string n, float v = 1, float p = 1) => Sfx.Play(t.ear, n, v, p); protected void Snd(AudioClip c, float v = 1, float p = 1) => Sfx.Play(t.ear, c, v, p); protected static WaitForSeconds W(float s) => new WaitForSeconds(s); protected static float R(float a, float b) => UnityEngine.Random.Range(a, b);
    protected IEnumerator Hand(Vector3 at, float s = .3f) { var a = me.Palm; yield return Over(s, u => { me.reach = Vector3.Lerp(a, at, Ease(u)); me.reachW = Ease(Mathf.Min(1, u * 2)); }); }
    protected IEnumerator Drop(float s = .25f) { float k = me.reachW, k2 = me.reachW2; yield return Over(s, u => { me.reachW = k * (1 - Ease(u)); me.reachW2 = k2 * (1 - Ease(u)); }); }
    protected void Grab(Vector3 r, Vector3 l, float w = 1) { me.reach = r; me.reach2 = l; me.reachW = me.reachW2 = w; }
    protected bool Out(float s, float robot, float least = .4f) => s > least && (Pad.Use || Pad.Back) || Robot && s > robot;
    protected IEnumerator Until(float least = .4f, Action each = null) { float s = 0; bool free = false; while (true) { yield return null; s += dt; each?.Invoke(); free |= Pad.Move.sqrMagnitude < .1f; if (s > least && (Pad.Use || Pad.Back || free && Pad.Move.sqrMagnitude > .3f) || Robot && s > least + 1.6f) yield break; } }
    protected static Transform Chu(string n, Transform up = null, float k = 1) => Stuff.One.Make(n, up, k);
    protected static Transform Lump(Color32 c, Vector3 size, bool rod = false, float smooth = .4f, Transform up = null) { var g = new GameObject("덩이").transform; g.SetParent(up, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = rod ? Stuff.One.Rod : Stuff.One.Ball; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(c, smooth); g.localScale = size; return g; }
    protected static void Wall(Vector3 at, Vector3 size, float yaw = 0) { var g = new GameObject("막힘"); g.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0)); g.AddComponent<BoxCollider>().size = size; }
    protected AudioSource Loop(AudioClip c, float vol = 0) { var a = gameObject.AddComponent<AudioSource>(); a.clip = c; a.loop = true; a.volume = vol; a.spatialBlend = .8f; a.minDistance = 1.2f; a.maxDistance = 14; a.rolloffMode = AudioRolloffMode.Linear; a.playOnAwake = false; return a; }
    protected static Transform Head(FolkAnim f) { foreach (var q in f.GetComponentsInChildren<Transform>()) if (q.name == "Head") return q; return f.transform; }
    protected void Tell(FolkAnim f, params string[] s) => t.talk.Tell(Head(f), s[UnityEngine.Random.Range(0, s.Length)], false, true);
    // 손에 든 것. 손바닥에 붙여 줌
    protected void Stick(Transform q, Vector3 at, Quaternion turn) { q.SetParent(b.palm, false); q.localPosition = at; q.localRotation = turn; }

    // 앉아서 타는 것. ext가 1이면 다리를 앞으로 쭉, -1이면 접음. seat 자리에 엉덩이가 얹히게 몸을 옮김
    protected static Acting.Pose Sit(float ext, float back = -4, float lean = 0) { float y = ext > 0 ? .26f + .17f * ext : .26f, z = ext > 0 ? .22f + .19f * ext : .22f + .17f * ext; return new Acting.Pose().Hip(0, 0, 0, back, 0, lean).Back(-back * .3f, 0, 0, -back * .3f, 0, 0).Hand(.14f, .60f, .16f, -.14f, .60f, .16f).Elbow(1, 1, .3f, .3f).Foot(.01f, y, z, -.01f, y, z).Tip(ext * 10, ext * 10); }
    protected void Ride(Vector3 seat, Quaternion rot, float hip = 0) { me.hop = .012f; T.SetPositionAndRotation(seat - rot * new Vector3(0, H + hip - .070f, 0), rot); }
    protected static readonly Acting.Pose Hang = new Acting.Pose().Hip(0, 0, 0, 0).Back(-2, 0, 0, -2, 0, 0).Head(-14).Hand(.13f, 1.26f, .02f, -.13f, 1.26f, .02f).Elbow(.4f, .4f, 0, 0).Foot(.01f, .02f, .03f, -.01f, .03f, -.02f).Tip(34, 34),
        Kneel = new Acting.Pose().Hip(0, -.315f, -.05f, 14).Back(12, 0, 0, 10, 0, 0).Head(6).Hand(.10f, .26f, .26f, -.10f, .26f, .26f).Elbow(1.2f, 1.2f, .3f, .3f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78),
        Butt = new Acting.Pose().Hip(0, -.40f, 0, -14).Back(8, 0, 0, 10, 0, 0).Head(8).Hand(.20f, .10f, -.16f, -.20f, .10f, -.16f).Elbow(1, 1, .6f, .6f).Foot(.05f, .02f, .34f, -.05f, .02f, .30f).Tip(-14, -14, 14, -14),
        Dip = new Acting.Pose().Hip(0, -.17f, -.06f, 24).Back(12, 0, 0, 8, 0, 0).Head(-8).Hand(.24f, .52f, .10f, -.24f, .52f, .10f).Foot(.04f, 0, .03f, -.04f, 0, .02f).Tip(0, 0, 12, -12);
    // 땅에 내려서기. 세게 떨어지면 무릎이 굽음
    protected IEnumerator Land(Vector3 to, float hard = .4f) { T.position = to; me.hop = 0; me.Go(hard > .75f ? Acting.Squat : Dip, 5); Snd("tok", .35f + hard * .4f, .6f); Dust(to, (int)(6 + hard * 14)); yield return W(.12f + .3f * hard); me.Off(); yield return W(.12f); }
    protected static void Dust(Vector3 p, int n = 8) => Spray(p + Vector3.up * .03f, Vector3.up * .35f, .55f, n, .13f, .7f, new Color(.86f, .80f, .70f, .34f), false);
    protected static Vector3 Floor(Vector3 p) { p.y += 1; return Physics.Raycast(p, Vector3.down, out var h, 4, ~0, QueryTriggerInteraction.Ignore) ? h.point : new Vector3(p.x, 0, p.z); }

    // 알갱이. fall이면 물방울처럼 떨어지고 아니면 연기처럼 떠 있음
    static readonly ParticleSystem[] air = new ParticleSystem[2];
    public static void Spray(Vector3 p, Vector3 v, float spread, int n, float size, float life, Color c, bool fall)
    {
        int k = fall ? 1 : 0; if (!air[k]) { var g = new GameObject(fall ? "튀는 것" : "떠 있는 것").AddComponent<ParticleSystem>(); g.Stop(); var m = g.main; m.playOnAwake = false; m.loop = false; m.maxParticles = 3000; m.simulationSpace = ParticleSystemSimulationSpace.World; m.gravityModifier = fall ? 1 : -.02f; var e = g.emission; e.enabled = false; var sh = g.shape; sh.enabled = false; var o = g.colorOverLifetime; o.enabled = true; var q = new Gradient(); q.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(fall ? .9f : .5f, .6f), new GradientAlphaKey(0, 1) }); o.color = q; if (!fall) { var z = g.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .5f, 1, 2f)); } g.GetComponent<ParticleSystemRenderer>().sharedMaterial = Stuff.One.puffMat; air[k] = g; }
        for (int i = 0; i < n; i++) air[k].Emit(new ParticleSystem.EmitParams { position = p, velocity = v + UnityEngine.Random.insideUnitSphere * spread, startSize = size * R(.6f, 1.3f), startLifetime = life * R(.7f, 1.2f), startColor = c }, 1);
    }

    // 기록. 이번이 제일 좋으면 참
    protected static float Best(string k) => PlayerPrefs.GetFloat("추억" + k, 0); static readonly Dictionary<string, float> memo = new Dictionary<string, float>();
    protected static bool Record(string k, float v) { if (Purse.memo) { memo.TryGetValue(k, out float o); if (v <= o) return false; memo[k] = v; return o > 0; } float was = Best(k); if (v <= was) return false; PlayerPrefs.SetFloat("추억" + k, v); return was > 0; }

    // ── 소리 ──
    static float Saw(float f, float t) => Mathf.Repeat(f * t, 1) * 2 - 1; protected static float Sin(float f, float t) => Mathf.Sin(6.2831853f * f * t); protected static float Rnd(System.Random r) => (float)r.NextDouble() * 2 - 1;
    public static AudioClip Squeak => Sfx.New("쇠삐걱", .34f, (t, r) => { float f = 520 + 260 * Mathf.Sin(t * 9.2f), e = Mathf.Sin(Mathf.Clamp01(t / .34f) * Mathf.PI); return (Mathf.Sin(6.2832f * f * t + 2.5f * Mathf.Sin(6.2832f * f * .5f * t)) * .22f + Sin(1850, t) * .05f) * e * (.6f + .4f * Mathf.Sin(t * 170)); });
    // 애 목소리로 길게 "아". flap이 있으면 선풍기 날개에 잘린 것처럼 떨리고, ring이 있으면 관 속처럼 울림
    public static AudioClip Voice(string n, float sec, float f0, float flap = 0, float ring = 0, bool loop = false)
    {
        double a1 = 0, a2 = 0, b1 = 0, b2 = 0, c1 = 0, c2 = 0; const float rate = 32000; var line = new float[4200]; int at = 0; float ph = 0; float Res(float x, float f, float bw, ref double y1, ref double y2) { double q = Math.Exp(-Math.PI * bw / rate), k = 2 * q * Math.Cos(2 * Math.PI * f / rate), y = x * (1 - q) + k * y1 - q * q * y2; y2 = y1; y1 = y; return (float)y; }
        return Sfx.New("목소리" + n, sec, (t, r) => { float wob = 1 + .012f * Mathf.Sin(t * 34) + (loop ? 0 : -.06f * t / sec); ph += f0 * wob / rate; float g = Mathf.Repeat(ph, 1), src = (g < .42f ? Mathf.Sin(g / .42f * Mathf.PI) : 0) - .27f + Rnd(r) * .03f; float y = Res(src, 980, 110, ref a1, ref a2) * 9 + Res(src, 1520, 130, ref b1, ref b2) * 7 + Res(src, 3300, 260, ref c1, ref c2) * 4; float e = loop ? 1 : Mathf.Clamp01(t * 22) * Mathf.Clamp01((sec * (ring > 0 ? .35f : 1) - t) * 9); if (flap > 0) e *= .35f + .65f * Mathf.Pow(.5f + .5f * Sin(flap, t), 1.6f); y *= e * .34f; if (ring > 0) { float w = y + line[at] * ring; line[at] = w; at = (at + 1) % line.Length; y = w; } return Mathf.Clamp(y, -.9f, .9f); });
    }
    public static AudioClip Water => Sfx.New("물 틂", 1.6f, (t, r) => { float x = Rnd(r); wl += (x - wl) * .34f; wl2 += (wl - wl2) * .06f; return (wl - wl2) * .7f + Sin(420 + 160 * Mathf.Sin(t * 27) + 90 * Mathf.Sin(t * 61), t) * .05f; }); static float wl, wl2;
}

// 장면이 열리면 물건을 놓고, 만질 수 있는 것 목록에 더함
public static class Chueok
{
    public static readonly List<Thing> list = new List<Thing>(); public static Toucher boy;
    public static List<Thing> Set(string scene, Toucher t)
    {
        list.Clear(); boy = t; if (!t.gameObject.GetComponent<Bump>()) t.gameObject.AddComponent<Bump>().t = t; if (Stuff.One.chua == null || Stuff.One.chua.Length == 0) return list;
        try { switch (scene) { case "Nol": ChNol.Lay(t); break; case "Gyo": ChGyo.Lay(t); break; case "Jip": ChJip.Lay(t); break; case "Dan": ChDan.Lay(t); break; case "Super": ChSang.Lay(t); break; case "Mun": ChSang.Mun(t); break; case "Oh": ChOh.Lay(t); break; case "Pc": ChOh.Pc(t); break; } } catch (Exception e) { Debug.LogException(e); }
        return new List<Thing>(list);
    }
    public static MeshFilter Find(string n) { foreach (var f in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)) if (f.sharedMesh && (f.name == n || f.sharedMesh.name == n)) return f; Debug.LogWarning("장면에 없음: " + n); return null; }
}

// 어지러움. 화면이 기울고 똑바로 못 걸음
public class Dizz : MonoBehaviour
{
    static Dizz one; float left, all; Toucher t; public static bool On_ => one && one.left > 0;
    public static void On(Toucher t, float sec) { if (!one) one = t.gameObject.AddComponent<Dizz>(); one.t = t; one.left = one.all = Mathf.Clamp(sec, 0, 7); }
    void Update()
    {
        if (left <= 0) return; left -= Time.deltaTime; float k = Mathf.Clamp01(left / Mathf.Max(1.5f, all * .7f)) * Mathf.Clamp01(all / 3), s = Time.time; t.cam.roll = k * 11 * Mathf.Sin(s * 1.9f); t.walk.drift = k * .95f * new Vector2(Mathf.Sin(s * 1.5f + 1), Mathf.Cos(s * 1.1f)); if (!t.walk.busy) { t.body.arms = k * .55f; t.body.lean = k * 7 * Mathf.Sin(s * 2.3f); } if (left <= 0) { t.cam.roll = 0; t.walk.drift = Vector2.zero; if (!t.walk.busy) t.body.arms = t.body.lean = 0; }
    }
}
