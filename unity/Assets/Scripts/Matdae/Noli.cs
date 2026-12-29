using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 새 놀이들이 같이 쓰는 바탕. 조각 꺼내기, 점수, 다시 하기, 이기고 진 몸짓. 덕배가 두는 손(Brain)을 시험할 때도 같이 씀
public abstract class Noli : Duel
{
    public Mesh[] parts; public Material partMat; public Sprite[] marks; Sprite[] icons; [HideInInspector] public int[] score = new int[2]; [HideInInspector] public string last = ""; [HideInInspector] public int bouts; [HideInInspector] public bool botR; [System.NonSerialized] public UnityEngine.InputSystem.Key[] botK; readonly Dictionary<string, Mesh> mesh = new Dictionary<string, Mesh>();
    protected override void Start() { if (parts != null) foreach (var m in parts) mesh[m.name] = m; base.Start(); Set(); }
    protected virtual void Set() { }
    protected Mesh Shape(string n) => mesh[n];
    protected Transform Part(string n, Vector3 at, Material m = null, Transform p = null) => Put(n, mesh[n], m ? m : partMat, at, p);
    protected Transform Put(string n, Mesh g, Material m, Vector3 at, Transform p = null) { var o = new GameObject(n); o.transform.SetParent(p ? p : stage, false); o.transform.localPosition = at; o.AddComponent<MeshFilter>().sharedMesh = g; o.AddComponent<MeshRenderer>().sharedMaterial = m; return o.transform; }

    // 등 뒤 시점. 내 몸이 다 보이고, 큰 손이 할 일은 내 몸의 손이 함. V로 내 눈이랑 바꿈
    public static bool rear = true; protected bool behind;
    protected void Behind(bool on)
    {
        behind = on; if (!on) { son.ghost = left.ghost = null; me.reachW = me.reachW2 = 0; me.quick = 4; foreach (var r in me.GetComponentsInChildren<SkinnedMeshRenderer>()) r.enabled = !fp; return; }
        foreach (var r in me.GetComponentsInChildren<SkinnedMeshRenderer>()) r.enabled = true; cam.GetComponent<Camera>().nearClipPlane = .06f; son.Hide(); left.Hide(); son.ghost = p => { me.reach = p; me.reachW = Mathf.MoveTowards(me.reachW, 1, Time.deltaTime * 12); }; left.ghost = p => { me.reach2 = p; me.reachW2 = Mathf.MoveTowards(me.reachW2, 1, Time.deltaTime * 12); };
    }
    protected static bool Turned_ { get { var k = Pad.Kb; if (k == null || !k.vKey.wasPressedThisFrame) return false; rear = !rear; return true; } }

    protected virtual int Goal => 2; protected virtual bool Once => false;      // Once면 한 판만 하고 저절로 끝남(운동회를 순서대로 할 때)
    protected void Count() { if (marks != null && marks.Length > 1) for (int s = 0; s < 2; s++) { int w = s; hud.Set(s, Goal, s, i => new Color(1, 1, 1, i < score[w] ? 1 : .22f), 64); } }
    protected override IEnumerator Play()
    {
        hud.TagUp(true); while (true) { if (marks != null && marks.Length > 1 && hud.icons != marks) { icons = hud.icons; hud.icons = marks; } score[0] = score[1] = 0; Count(); me.Face(0); him.Face(0); yield return Match(); bouts++; if (story) winner = score[0] > score[1] ? 0 : score[0] < score[1] ? 1 : -1; if (Once || story) yield break; phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만하기"); while (!Pad.Use) yield return null; talk.Hint(); }
    }
    protected abstract IEnumerator Match();
    protected override void Clean() { if (icons != null) { hud.icons = icons; icons = null; } Wipe(); hud.TagUp(false); }
    protected virtual void Wipe() { }

    // 이기고 진 몸짓. 옆에서 둘 다 보이게
    protected virtual void Side(float sec) => cam.To(new Vector3(0, .84f, -1.85f), new Vector3(0, .42f, 0), 38, sec);
    protected IEnumerator Result(int w, string big, string[] his)
    {
        phase = "끝남"; Eye(false); Side(0); step[0] = step[1] = 0; if (w < 0) { hud.Big(big ?? "비겼다", 1.8f, Cream); Snd("ting", .6f); Say(1, his); yield return new WaitForSeconds(2); yield break; }
        var b = Body(w); var o = Body(1 - w); hud.Big(big ?? (w == 0 ? "이겼다" : "졌다"), 2, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); b.Go(Acting.Cheer, 3, .5f); b.Face(2); o.Go(Acting.Sulk); o.Face(4); b.See(o.Head.position); o.See(b.Head.position); StartCoroutine(Hop(b, 3)); yield return new WaitForSeconds(1.35f); Say(1, his); yield return new WaitForSeconds(1.5f);
    }

    // 두는 손. 어디로 옮길지(판 위 미터)랑 누를지. 덕배도 시험도 이걸 부름. skill 0~1
    public abstract void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel);
    protected static Vector2 Px(Vector2 to, float k = .3f, float max = 40) => Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / .0004f * k, max);      // 판 위에서 갈 거리를 마우스 움직임으로
    // 마우스가 화면에서 간 만큼이 바닥에서는 얼마인가. 카메라가 돌아가 있거나 비스듬해도 화면 방향 그대로. ax는 오른쪽 한 칸, ay는 위 한 칸(판의 x, z)
    protected void Floor(Vector3 at, float gain, out Vector2 ax, out Vector2 ay)
    {
        var c = cam.transform; var v = W(at) - c.position; var up = stage.up; float k = 2 * Mathf.Max(.2f, Vector3.Dot(v, c.forward)) * Mathf.Tan(cam.GetComponentInChildren<Camera>().fieldOfView * Mathf.Deg2Rad * .5f) / 1080 * gain, fall = Mathf.Min(Vector3.Dot(v, up), -.45f * v.magnitude);
        Vector2 F(Vector3 d) { d *= k; d -= v * (Vector3.Dot(d, up) / fall); d = stage.InverseTransformVector(d); return new Vector2(d.x, d.z); } ax = F(c.right); ay = F(c.up);
    }
    protected static Vector2 Turned(Vector2 aim) => new Vector2(aim.y, -aim.x);      // 마우스 위가 x, 오른쪽이 -z
    protected static float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f;
}
