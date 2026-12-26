using System.Collections;
using UnityEngine;

// 문방구 앞에 놓인 것들의 바탕. 평소 시점에서 주인공이 서서 손을 뻗음. 자리는 x 오른쪽, y 위, z 가게 쪽
public abstract class Jari : Thing
{
    public Transform owner; protected Toucher t; protected Vector2 cur; protected float dt => Time.deltaTime; protected bool Robot => Meok.robot; [System.NonSerialized] public string step = "", last = "";
    protected Vector3 W(Vector3 p) => transform.TransformPoint(p); protected Vector3 W(float x, float y, float z) => transform.TransformPoint(new Vector3(x, y, z)); protected Vector3 L(Vector3 p) => transform.InverseTransformPoint(p);
    protected virtual Vector3 Feet => new Vector3(0, 0, -.5f); public override float Far(Vector3 who) { var p = L(who) - Feet; return new Vector2(p.x, p.z).magnitude; }
    protected Transform Part(string n, bool bird = false, Transform up = null) { var g = new GameObject(n); g.transform.SetParent(up ? up : transform, false); g.AddComponent<MeshFilter>().sharedMesh = bird ? Stuff.One.Bird(n) : Stuff.One.Goods(n); g.AddComponent<MeshRenderer>().sharedMaterial = bird ? Stuff.One.birdMat : Stuff.One.goodsMat; return g.transform; }
    protected void Shot(Vector3 from, Vector3 to, float fov) { var p = W(from); t.cam.shot = new Pose(p, Quaternion.LookRotation(W(to) - p)); t.cam.shotFov = fov; t.cam.shooting = true; }
    protected void Boss(params string[] s) => t.talk.Tell(owner, s[Random.Range(0, s.Length)], false, true); protected void Snd(string n, float v = 1, float p = 1) => Sfx.Play(t.ear, n, v, p);
    // 마우스나 막대로 짚는 자리. 물건 위에서만 움직임
    protected void Point(float x0, float x1, float z0, float z1, float k = 1) { var d = Pad.Aim(dt) * 1.6f * k + Pad.Move * .5f * dt; cur = new Vector2(Mathf.Clamp(cur.x + d.x, x0, x1), Mathf.Clamp(cur.y + d.y, z0, z1)); }
    protected void Glide(Vector2 to, float v = .7f) => cur = Vector2.MoveTowards(cur, to, v * dt);
    protected Vector3[] now = new Vector3[2]; protected void Hand(int i, Vector3 at, float k = 20) { var g = t.body.grip[i]; if (g.w < .02f) now[i] = at; now[i] = Vector3.Lerp(now[i], at, 1 - Mathf.Exp(-k * dt)); g.at = now[i]; g.w = Mathf.MoveTowards(g.w, 1, dt * 5); g.ext = .045f; g.spread = .8f; } protected void Free(int i) => t.body.grip[i].w = Mathf.MoveTowards(t.body.grip[i].w, 0, dt * 5);
    protected Vector3 Me(float x, float y, float z) => t.transform.TransformPoint(new Vector3(x, y, z)); protected void Hud(bool on) { if (Wallet.one) Wallet.one.open = on; }
    // 왼손이 동전을 at에 넣음
    protected IEnumerator Coin(int won, Vector3 at, float arc = .05f, int hand = 1)
    {
        int n = won >= 500 ? 1 : won / 100; for (int i = 0; i < n; i++) { var c = Part(won >= 500 ? "c500" : "c100"); c.localScale = Vector3.one * 1.3f; var from = Me(hand == 1 ? -.12f : .12f, .74f, .20f); yield return Over(.20f, u => { c.position = Vector3.Lerp(Me(hand == 1 ? -.15f : .15f, .62f, .08f), Vector3.Lerp(from, at + Vector3.up * .05f, .7f), Ease(u)); c.rotation = Quaternion.Euler(60, u * 90, 0); Hand(hand, c.position); }); var a = c.position; yield return Over(.10f, u => { c.position = Vector3.Lerp(a, at, u); c.Rotate(500 * dt, 0, 0); }); Snd("coin", .6f, Random.Range(1, 1.2f)); if (won < 500 || true) { c.SetParent(transform, true); Destroy(c.gameObject, 1.6f); } }
        Purse.Money(-won);
    }
    protected IEnumerator Down() { Hud(false); t.talk.Hint(); t.cam.shooting = false; step = ""; yield return Over(.25f, u => { Free(0); Free(1); t.body.lean *= 1 - u; t.body.tiptoe *= 1 - u; }); }
}
