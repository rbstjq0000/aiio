using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// ── 아빠 등 밟기 ── 엎드린 아빠 등 위에 올라서서, 쑤시다는 데를 찾아가 꾹 밟아 줌
// 손짓은 하나. 마우스가 곧 내 몸무게. 몸이 기울면 발이 살금살금 따라가고, 아픈 데서 누르고 있으면 무릎을 굽히며 꾹. 버티면 뚜둑
// 홱 움직이면 휘청하고, 더 기울면 미끄러져 엉덩방아. 아빠는 풀릴수록 졸려서, 잠들면 안 깨게 살살 내려와야 끝
// 몸은 NolMom, 손짓 기준은 docs/손짓.md. 아빠는 blender/ajeo.py의 ajeo6(서 있는 채로 만든 것을 여기서 눕히고 뼈를 직접 돌림)
public class Deung : Ch, ISiheom
{
    public static bool story, hush; public static int got; public static string last = "";      // 이야기에서는 돈을 대본이 줌
    public static float hard = .18f; public static int mak; public static float gam = .58f, se = 1.5f;      // 잘하면 조금씩 세짐. mak은 시험 때 막 흔드는 손(1 내내, 2 아빠가 잠든 다음 첫 번만), gam은 몸이 마우스를 따라가는 정도, se는 화면 안쪽으로 갈 때
    public const float X = .35f, Y = 1.82f; const float Up = .137f, Kan = .052f, Lim = .150f; const int Da = 5;      // 발 사이 반, 이만큼 기울면 미끄러짐, 풀 데
    Ajeossi dad; Vector3 O, Ax, Rt; bool on, called; NolMom m; string dan = ""; public string Dan => dan; Sibeom card; bool Yeon => card && tt_ < 20;      // 카드가 떠 있는 첫 군데. 천천히 해 보는 동안이라 안 떨어지고 때도 안 감

    static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float S(float a, float b, float x) => S((x - a) / (b - a)); static float Sn(float x) => Mathf.Sin(x); static float Sd(int i) => i == 0 ? 1 : -1;

    // ── 아빠 뼈 ──
    class Bbyeo { public Transform t; public Vector3 p0; public Quaternion q0; public Vector3 At(Vector3 p) => t.position + Do * (p - p0); public Quaternion Do => t.rotation * Quaternion.Inverse(q0); public void Put(Vector3 p, Quaternion q) => t.SetPositionAndRotation(p, q * q0); }
    Bbyeo B(string n) { foreach (var q in dad.GetComponentsInChildren<Transform>(true)) if (q.name == n) return new Bbyeo { t = q, p0 = q.position, q0 = q.rotation }; return null; }
    Bbyeo hip, spine, chest, head;
    class Pal { public Bbyeo u, l, h; public Bbyeo[] f = new Bbyeo[5]; public Vector3 z, na, cu, n0; public float A, C, len, w; public int sd; }      // sd는 어느 쪽 팔인가(-1 밥상 쪽, 1 부엌 쪽)
    readonly Pal[] pal = new Pal[2]; float sign;

    void Start()
    {
        foreach (var a in FindObjectsByType<Ajeossi>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (a.name == "아빠") dad = a; if (!dad) { Debug.LogWarning("아빠가 없음"); off = true; return; }
        dad.enabled = false; O = V(X, Y, Up); Ax = V(-1, 0); Rt = V(0, 1); dad.transform.SetPositionAndRotation(O, Quaternion.LookRotation(Vector3.down, Ax)); hip = B("Hips"); spine = B("Spine"); chest = B("Chest"); head = B("Head"); sign = Vector3.Dot(Quaternion.AngleAxis(80, Ax) * Vector3.down, -Rt) < 0 ? -1 : 1;
        foreach (var s in new[] { "L", "R" })
        {
            var p = new Pal { u = B("ArmU" + s), l = B("ArmL" + s), h = B("Hand" + s) }; int k = 0; foreach (var n in new[] { "IdxA", "IdxB", "FinA", "FinB", "Thumb" }) p.f[k++] = B(n + s); if (p.h == null || p.f[4] == null) continue; p.sd = Vector3.Dot(p.u.p0 - O, Rt) > 0 ? 1 : -1;
            p.z = (p.f[2].p0 - p.h.p0).normalized; var side = Vector3.ProjectOnPlane(p.f[0].p0 - p.f[2].p0, p.z).normalized; p.na = Vector3.Cross(side, p.z); if (Vector3.Dot(p.f[3].p0 - p.f[2].p0, p.na) < 0) p.na = -p.na; p.cu = Vector3.Cross(p.z, p.na); p.A = (p.l.p0 - p.u.p0).magnitude; p.C = (p.h.p0 - p.l.p0).magnitude; p.n0 = Vector3.Cross(p.l.p0 - p.u.p0, p.h.p0 - p.l.p0).normalized; p.len = (p.f[0].p0 - p.h.p0).magnitude + (p.f[1].p0 - p.f[0].p0).magnitude + .026f; pal[p.sd < 0 ? 0 : 1] = p;
        }
        sal = dad.GetComponentsInChildren<Renderer>(); mb = new MaterialPropertyBlock(); Deot(); Wall(O + Ax * .42f, new Vector3(1.72f, .26f, .36f)); air_ = Loop(Sum); air_.loop = false; kkeong = Loop(Kkeung); ko = Loop(Kko); ko.loop = false; bt = R(0, 2);
    }

    // 덧댄 것 둘. 고개가 돌아가 깃 속이 들여다보이는 데는 살로 메우고, 붕 뜬 티 끝은 바지 위로 늘어뜨림. 그림은 아빠 것을 같이 씀
    void Deot()
    {
        Vector3 At(float s, float x, float h) => O + Ax * s + Rt * x + Vector3.up * h;
        Cheon("목덜미", chest.t, 24, 14, (u, v) => { float a = u * 6.2832f, b_ = v * Mathf.PI, q = Mathf.Sin(b_); return At(.985f + .050f * Mathf.Cos(b_), .058f * q * Mathf.Sin(a), .012f + .062f * q * Mathf.Cos(a)); }, (u, v) => new Vector2(.755f, .16f), 0);
        Cheon("티 자락", hip.t, 40, 14, (u, v) => { float a = (u - .5f) * 3.5f, k = Mathf.Min(1, v / .8f), d = Mathf.Max(0, v - .8f) / .2f, s = .262f - .088f * k - .004f * Mathf.Sin(u * 31) * k + .016f * d, e = 2 / Mathf.Lerp(2.35f, 3, S(k)), sn = Mathf.Sin(a), cs = Mathf.Cos(a); return At(s, (Mathf.Lerp(.180f, .186f, k) - .006f * d) * Mathf.Sign(sn) * Mathf.Pow(Mathf.Abs(sn), e), (Mathf.Lerp(.160f, .122f, S(k)) - .008f * d) * Mathf.Sign(cs) * Mathf.Pow(Mathf.Abs(cs), e) + .0025f * Mathf.Sin(u * 42) * k); }, (u, v) => new Vector2(.5695f + (u - .5f) * .084f, .150f - Mathf.Min(1, v / .8f) * .026f), 1);
    }
    void Cheon(string n, Transform to, int a, int b_, System.Func<float, float, Vector3> at, System.Func<float, float, Vector2> uv, float line)
    {
        var p = new List<Vector3>(); var t_ = new List<Vector2>(); var l = new List<Vector2>(); var q = new List<int>(); for (int j = 0; j <= b_; j++) for (int i = 0; i <= a; i++) { p.Add(at(i / (float)a, j / (float)b_)); t_.Add(uv(i / (float)a, j / (float)b_)); l.Add(new Vector2(line, .32f)); if (i < a && j < b_) { int k = j * (a + 1) + i; q.AddRange(new[] { k, k + a + 1, k + 1, k + 1, k + a + 1, k + a + 2 }); } }
        var g = new GameObject(n); var me_ = new Mesh { name = n }; me_.SetVertices(p); me_.SetUVs(0, t_); me_.SetUVs(2, l); me_.SetTriangles(q, 0); me_.RecalculateNormals(); var no = me_.normals; int m_ = (a + 1) * (b_ / 3) + a / 2; if (Vector3.Dot(no[a > 30 ? m_ : m_ - a / 2], Vector3.up) < 0) { q.Reverse(); me_.SetTriangles(q, 0); me_.RecalculateNormals(); } me_.RecalculateBounds(); g.AddComponent<MeshFilter>().sharedMesh = me_; g.AddComponent<MeshRenderer>().sharedMaterial = sal[0].sharedMaterial; g.layer = sal[0].gameObject.layer; g.transform.SetParent(to, true);
    }

    // ── 아빠 다리 ── 모델에는 다리가 통째로 엉덩이뼈에 붙어 있음. 한 벌 베껴서 무릎 아래만 새 뼈에 붙임. 용쓰면 들리고 아프면 버둥
    readonly Bbyeo[] jong = new Bbyeo[2]; readonly Chul[] daC = new Chul[2]; SkinnedMeshRenderer daS; Mesh da0, da1; Transform[] db0, db1; bool daX;
    void Dari(bool on_)
    {
        if (on_ && !daX) { daX = true; try { Dari_(); } catch (System.Exception e) { Debug.LogWarning("아빠 다리를 못 나눔: " + e.Message); da1 = null; } } if (!da1) return; daS.sharedMesh = on_ ? da1 : da0; daS.bones = on_ ? db1 : db0;
    }
    void Dari_()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return; daS = dad.GetComponentInChildren<SkinnedMeshRenderer>(); da0 = daS.sharedMesh; db0 = daS.bones; int h = System.Array.IndexOf(db0, hip.t), n = da0.vertexCount; if (h < 0) return;
        const VertexAttribute P_ = VertexAttribute.Position, W_ = VertexAttribute.BlendWeight, I_ = VertexAttribute.BlendIndices; int wd = da0.GetVertexAttributeDimension(W_), id = da0.GetVertexAttributeDimension(I_); if (wd < 2 || id < 2 || da0.GetVertexAttributeFormat(P_) != VertexAttributeFormat.Float32) return;
        var me_ = new Mesh { name = da0.name + " 다리" }; me_.SetVertexBufferParams(n, da0.GetVertexAttributes()); var bf = new byte[da0.vertexBufferCount][]; for (int i = 0; i < bf.Length; i++) using (var g = da0.GetVertexBuffer(i)) { bf[i] = new byte[g.count * g.stride]; g.GetData(bf[i]); }
        int ps = da0.GetVertexAttributeStream(P_), po = da0.GetVertexAttributeOffset(P_), pt = da0.GetVertexBufferStride(ps), ws = da0.GetVertexAttributeStream(W_), wo = da0.GetVertexAttributeOffset(W_), wt = da0.GetVertexBufferStride(ws), is_ = da0.GetVertexAttributeStream(I_), io = da0.GetVertexAttributeOffset(I_), it = da0.GetVertexBufferStride(is_); var wf = da0.GetVertexAttributeFormat(W_); var jf = da0.GetVertexAttributeFormat(I_); int wz = wf == VertexAttributeFormat.Float32 ? 4 : wf == VertexAttributeFormat.UNorm8 ? 1 : 2, iz = jf == VertexAttributeFormat.UInt32 || jf == VertexAttributeFormat.SInt32 ? 4 : jf == VertexAttributeFormat.UInt16 || jf == VertexAttributeFormat.SInt16 ? 2 : 1;
        void Pw(int at, float v) { var b_ = bf[ws]; if (wz == 4) System.BitConverter.GetBytes(v).CopyTo(b_, at); else if (wz == 1) b_[at] = (byte)Mathf.RoundToInt(v * 255); else System.BitConverter.GetBytes(wf == VertexAttributeFormat.Float16 ? Mathf.FloatToHalf(v) : (ushort)Mathf.RoundToInt(v * 65535)).CopyTo(b_, at); } void Pi(int at, int v) { var b_ = bf[is_]; for (int k = 0; k < iz; k++) b_[at + k] = (byte)(v >> 8 * k); } int Gi_(int at) { int v = 0; for (int k = 0; k < iz; k++) v |= bf[is_][at + k] << 8 * k; return v; }
        var bp = new List<Matrix4x4>(da0.bindposes); var M = Matrix4x4.TRS(hip.p0, hip.q0, hip.t.lossyScale) * bp[h]; int top = bp.Count; var bs = new List<Transform>(db0); for (int i = 0; i < 2; i++) { var g = new GameObject("종아리" + i).transform; var at = O - Ax * .010f + Rt * (.118f * Sd(i)) - Vector3.up * .030f; g.position = at; jong[i] = new Bbyeo { t = g, p0 = at, q0 = Quaternion.identity }; bs.Add(g); bp.Add(Matrix4x4.TRS(at, Quaternion.identity, Vector3.one).inverse * M); }
        int cnt = 0; for (int i = 0; i < n; i++) { if (Gi_(i * it + io) != h) continue; int a = i * pt + po; var b_ = bf[ps]; var v = M.MultiplyPoint3x4(new Vector3(System.BitConverter.ToSingle(b_, a), System.BitConverter.ToSingle(b_, a + 4), System.BitConverter.ToSingle(b_, a + 8))) - O; float q = Vector3.Dot(v, Ax), k = 1 - S(-.065f, .060f, q); if (k <= 0) continue; cnt++; int w = i * wt + wo; Pw(w, 1 - k); Pw(w + wz, k); for (int j = 2; j < wd; j++) Pw(w + wz * j, 0); Pi(i * it + io + iz, top + (Vector3.Dot(v, Rt) > 0 ? 0 : 1)); }
        for (int i = 0; i < bf.Length; i++) me_.SetVertexBufferData(bf[i], 0, 0, bf[i].Length, i); using (var g = da0.GetIndexBuffer()) { var q = new byte[g.count * g.stride]; g.GetData(q); me_.SetIndexBufferParams(g.count, da0.indexFormat); me_.SetIndexBufferData(q, 0, 0, q.Length); } me_.subMeshCount = da0.subMeshCount; for (int i = 0; i < da0.subMeshCount; i++) me_.SetSubMesh(i, da0.GetSubMesh(i), MeshUpdateFlags.DontRecalculateBounds); me_.bindposes = bp.ToArray(); me_.bounds = da0.bounds; db1 = bs.ToArray(); if (cnt > 100) da1 = me_;
    }
    void Daris(float dt)
    {
        if (!da1 || jong[0] == null) return; float tt = Time.time; for (int i = 0; i < 2; i++)
        {
            float ph = i * Mathf.PI, to = 0; if (gut) to = 5 + 48 * nu * nu + 3 * Sn(tt * 49 + ph) * nu; if (us > 0) to = Mathf.Max(to, (15 + 13 * Sn(tt * 9 + ph)) * Mathf.Min(1, us * 2)); if (aya > .05f) to = Mathf.Max(to, (24 + 24 * Sn(tt * 16 + ph)) * Mathf.Min(1, aya * 1.6f)); if (ganji > 0) to = (34 + 32 * Sn(tt * 23 + ph)) * Mathf.Min(1, ganji * 2); if (jaeT > .98f && jaeT < 1.22f) to = 52 + 8 * Sd(i);
            float x = daC[i].To(to, 5.5f, .42f, dt); if (x < 0) { if (daC[i].v < -150) Snd("teok", .16f, R(.6f, .75f)); daC[i].x = x = 0; daC[i].v *= -.22f; } jong[i].Put(hip.At(jong[i].p0), Quaternion.AngleAxis(x, Rt) * hip.Do);
        }
    }

    // ── 등 위 자리 ── s는 발끝에서 머리 쪽(미터), x는 부엌 쪽. 뼈가 움직이면 살도 같이
    static readonly float[,] Back = { { .24f, .150f }, { .30f, .166f }, { .34f, .166f }, { .40f, .156f }, { .48f, .138f }, { .58f, .124f }, { .70f, .126f }, { .80f, .130f }, { .88f, .122f }, { .945f, .104f } };
    static float Hi(float s) { for (int i = 1; i < 10; i++) if (s < Back[i, 0] || i == 9) return Mathf.Lerp(Back[i - 1, 1], Back[i, 1], Mathf.InverseLerp(Back[i - 1, 0], Back[i, 0], s)); return .12f; }
    Vector3 On(Vector2 q) { float h = Hi(q.x) * Mathf.Pow(Mathf.Max(.05f, 1 - Mathf.Pow(Mathf.Min(1, Mathf.Abs(q.y) / .178f), 2.35f)), 1 / 2.35f); var p = O + Ax * q.x + Rt * q.y + Vector3.up * h; return Vector3.Lerp(Vector3.Lerp(hip.At(p), spine.At(p), S(.44f, .54f, q.x)), chest.At(p), S(.60f, .74f, q.x)); }
    Vector3 Gyeol(Vector2 q) { const float e = .025f; var n = Vector3.Cross(On(q + new Vector2(e, 0)) - On(q - new Vector2(e, 0)), On(q + new Vector2(0, e)) - On(q - new Vector2(0, e))).normalized; float a = Vector3.Angle(Vector3.up, n); return a > 20 ? Vector3.Slerp(Vector3.up, n, 20 / a) : n; }

    // ── 숨이랑 아픈 데 ──
    float bt, breath, jol, nulT, aya, ganji, siwon, us, jam, kkum; Chul nH, nS, nC, rol, hl, bol, hn; AudioSource air_, kkeong, ko; float Cyc => 2.7f + 1.1f * jol; const float In = .42f;
    static AudioClip Sum => Sfx.New("아빠 숨", 1.3f, (t, r) => { float x = (float)r.NextDouble() * 2 - 1; s1 += (x - s1) * .10f; s2 += (s1 - s2) * .10f; return s2 * 1.9f * Mathf.Sin(Mathf.Clamp01(t / 1.3f) * Mathf.PI) * (1 - .4f * t); }); static float s1, s2;
    float stuck; void Thud(float s) => stuck = Mathf.Max(stuck, s);

    void Update()
    {
        if (!dad || off) return; if (stuck > 0 && !Pad.mute) { stuck -= Real.Dt; Time.timeScale = stuck > 0 ? .02f : 1; }
        float was = bt; bt += dt * (ganji > 0 ? 2.2f : 1) / Cyc; if (bt >= 1) bt -= 1; breath = bt < In ? S(bt / In) : 1 - S((bt - In) / (1 - In)); if (was < In && bt >= In && jam < .5f && (on || (T_ - O).sqrMagnitude < 6)) { air_.volume = on ? .40f : .12f; air_.pitch = R(.94f, 1.05f); air_.Play(); }
        if (jam > .5f && kkaen < .5f && (malN <= 0 || !on)) { if (was > bt) { ko.volume = on ? .75f : .22f; ko.pitch = R(.95f, 1.04f); ko.Play(); if (on) t.talk.Tell(head.t, "드르렁…", false, true); } else if (on && was < In && bt >= In) t.talk.Tell(head.t, "푸우…", false, true); }
        aya = Mathf.MoveTowards(aya, 0, dt * 1.5f); ganji = Mathf.MoveTowards(ganji, 0, dt); siwon = Mathf.MoveTowards(siwon, 0, dt); us = Mathf.MoveTowards(us, 0, dt); kkum = Mathf.MoveTowards(kkum, 0, dt); Pyojeong(dt);
        if (on) Kam(dt); else if (!called && !hush && Chueok.boy && !Chueok.boy.walk.busy && (T_ - transform.position).sqrMagnitude < 2.6f) { called = true; Chueok.boy.talk.Tell(head.t, Random.value < .5f ? "등 좀 밟아 봐라." : "아들, 와서 등 좀 밟아.", false, true); }
    }
    Vector3 T_ => Chueok.boy.transform.position;
    void OnDisable() { Time.timeScale = 1; Shader.SetGlobalFloat("_EolN", 0); }

    void LateUpdate()
    {
        if (!dad || off) return; float d_ = Mathf.Max(dt, 1e-4f), tt = Time.time; bool wi = on && mo == 0;
        // 밟은 데가 꺼짐
        float s = wi ? Ga.x : .5f, wH = 1 - S(.40f, .54f, s), wC = S(.58f, .74f, s), l = (wi ? .005f * Sillim : 0) + .026f * kk + .012f * nu + nulT; nulT = Mathf.MoveTowards(nulT, 0, d_ * .12f); float a = nH.To(l * wH, 5, .34f, d_), b_ = nS.To(l * (1 - wH - wC), 5, .34f, d_), c = nC.To(l * wC, 5, .34f, d_), am = (.010f + .012f * jol) * breath, w = rol.To(0, 3.4f, .30f, d_) + (ganji > 0 ? Sn(tt * 23) * 5 * Mathf.Min(1, ganji * 2) : 0) + 1.6f * jol * breath + (us > 0 ? Sn(tt * 31) * 1.2f * Mathf.Min(1, us * 2) : 0);
        am += .034f * Jaeum + (Jaeum > 0 ? .003f * Sn(tt * 47) * Jaeum : 0); hip.Put(hip.p0 + Vector3.up * (am * .35f - a), Quaternion.AngleAxis(w * .8f, Ax)); spine.Put(spine.p0 + Vector3.up * (am * .7f - b_), Quaternion.AngleAxis(-w * .5f, Ax)); chest.Put(chest.p0 + Vector3.up * (am - c + (us > 0 ? .004f * Sn(tt * 31) : 0)), Quaternion.AngleAxis(w, Ax) * Quaternion.AngleAxis(-6 * aya, Rt));
        Daris(d_);
        // 고개. 뺨을 베개에 대고 이쪽을 봄. 아프면 번쩍 들고, 꾹 누르면 베개에 파묻힘
        float up = hl.To(Jaeum > 0 ? .25f + .75f * Jaeum : jaeT > .98f && jaeT < 1.3f ? -.1f : aya > .15f ? 1 : ganji > 0 ? .45f : malT > 0 ? .10f : 0, 4.2f, .42f, d_), q_ = bol.To(gut ? .45f + .95f * nu : wi ? .15f : 0, 4.5f, .26f, d_), n_ = hn.To(0, 2.6f, .28f, d_); head.Put(chest.At(head.p0) + Vector3.up * (.012f + .055f * up - .006f * q_) + Ax * (.012f * q_), Quaternion.AngleAxis(20 + 3 * Sn(tt * .37f), Vector3.up) * Quaternion.AngleAxis(sign * (88 + 4 * Sn(tt * .5f) - 8 * up), Ax) * Quaternion.AngleAxis(-13 * up + 5 * q_ + n_ + (us > 0 ? 2.2f * Sn(tt * 31) : 0), Rt)); Bol(q_);
        jumeok = Mathf.MoveTowards(jumeok, gut ? .45f + .55f * nu : aya > .3f && tak < 0 ? .8f : 0, d_ * 6); Takgye(d_); for (int i = 0; i < 2; i++) if (pal[i] != null) Paljit(pal[i], i, d_);
        if (on) Seo_(d_);
    }

    // ── 재채기 ── 에… 에… 하는 동안 가운데 서서 버틸 준비. 에취에 등이 들썩하고, 기운 쪽으로 더 쏠림
    float jaeT = -1, jaeAt; int jaeN; bool jaeH; float Jaeum => jaeT < 0 || jaeH ? 0 : S(jaeT / .95f);
    void Jaechae(float dt)
    {
        if (jaeT < 0) { if (done == jaeN && kkaem == 0 && stay > jaeAt && siwon <= 0 && aya <= 0 && ganji <= 0 && hwi < .3f) { jaeT = 0; jaeH = false; garT = 0; malN = 2; malT = .8f; t.talk.Tell(head.t, "에… 에…", false, true); Snd(Ee, .6f); m.Pyo("hek", 1.1f); } return; }
        jaeT += dt; if (!jaeH && jaeT > .98f) { jaeH = true; jaeN = done + (Random.value < .3f + hard * .5f ? 2 : 9); jaeAt = R(.6f, 1.6f); t.talk.Tell(head.t, "에취!", false, true); Snd(Chwi, .85f); Thud(.03f); heun = .8f; malT = .2f; hn.v += 330; nC.v += .9f; nS.v += .6f; nH.v += .3f; float g = Mathf.Abs(gi.y) > .012f ? Mathf.Sign(gi.y) : Random.value < .5f ? -1 : 1; rol.v += g * 150; giv += new Vector2(R(-.12f, .12f), g * Mathf.Lerp(.36f, .58f, Se_) * (1 + .5f * kk)) + gi * 1.5f; pop = Mathf.Max(pop, .6f); hopV = 1.75f; hop = .001f; m.Pyo("eo", .75f); }
        if (jaeT > 1.9f) { jaeT = -1; malN = 0; Mal(1, "어우, 미안. 코가 간지러워서.", "아, 코야. 안 넘어졌냐?"); tellT = Mathf.Max(tellT, .8f); }
    }
    float hop, hopV; float Ddeum => S(hop / .07f); void Hop(float dt) { if (hop <= 0) return; hop += hopV * dt; hopV -= 9.8f * dt; if (hop <= 0) { hop = 0; nulT = .020f; ang.v += 1.1f; heun = Mathf.Max(heun, .35f); Snd("kung", .22f, 1.9f); Snd("sabak", .16f, .7f); } }      // 등이 튕겨 올리면 두 발이 같이 떴다가 떨어짐

    // ── 볼 ── 베개에 눌린 쪽이 입 쪽으로 밀려 나옴. 웃음 참기에서 얼굴 늘리는 것이랑 같은 것
    static readonly Vector4[] ea = new Vector4[14], eb = new Vector4[14];
    void Bol(float k)
    {
        if (!on) { Shader.SetGlobalFloat("_EolN", 0); return; } var r = head.Do * head.q0; Vector3 P(float x, float y, float z) => head.t.position + head.Do * (O0 * new Vector3(x, y, z)); Vector3 D(float x, float y, float z) => head.Do * (O0 * new Vector3(x, y, z));
        void E(int i, Vector3 p, float rad, Vector3 d) { ea[i] = new Vector4(p.x, p.y, p.z, rad); eb[i] = d; } E(0, P(.070f, .085f, .078f), .075f, D(-.020f, .012f, .022f) * k); E(1, P(.018f, .078f, .106f), .055f, D(-.020f, .004f, .010f) * k); E(2, P(.060f, .135f, .090f), .060f, D(-.006f, .012f, .010f) * k); Shader.SetGlobalVectorArray("_EolAt", ea); Shader.SetGlobalVectorArray("_EolBy", eb); Shader.SetGlobalFloat("_EolN", 3);
    }
    Quaternion O0 => Quaternion.LookRotation(Vector3.down, Ax);      // 눕힌 돌림. 아빠 머리 기준 자리(오른쪽, 정수리, 앞)를 세상으로

    // ── 아빠 손 ── 등 뒤로 돌려 검지로 콕콕. 안 닿으면 허우적거리다 툭 내려놓음
    Vector2 garikim; float garT; int garS = -1; bool garM;      // 가리키는 데, 가리킨 지, 어느 팔, 못 닿는 데인가
    float tak = -1, jumeok; void Takgye(float dt) { if (tak < 0) return; float a = tak; tak += dt; for (int i = 1; i <= 3; i++) if (a < i * .19f && tak >= i * .19f) Snd("teok", .40f, R(.80f, .95f)); if (tak > .58f) tak = -1; }
    void Paljit(Pal p, int i, float dt)
    {
        bool me_ = garS == i && garT > 0; p.w = Mathf.MoveTowards(p.w, me_ ? 1 : 0, dt * (me_ ? 2.1f : 2.6f)); var c = chest.Do; if (p.w <= 0)
        {
            var f_ = (p.h.p0 - p.l.p0).normalized; var th = Quaternion.AngleAxis(i == 0 && tak >= 0 ? 30 * Mathf.Abs(Sn(tak / .19f * Mathf.PI)) : gut ? 1.5f * Sn(Time.time * 53) * nu : 0, Vector3.Cross(f_, Vector3.up).normalized); float g_ = i == 0 ? jumeok : jumeok * .8f; float[] an_ = { 40, 52, 44, 58 }; p.u.t.rotation = c * p.u.q0; p.l.t.rotation = c * th * p.l.q0; p.h.t.rotation = c * th * p.h.q0; for (int k = 0; k < 5; k++) p.f[k].t.rotation = c * th * Quaternion.AngleAxis(k < 4 ? an_[k] * g_ : 12 * g_, p.cu) * p.f[k].q0; return;
        }
        bool wi = garikim.x > .70f; float tt = Time.time, kok = garM ? 0 : Mathf.Max(0, Sn(tt * 11)) * .016f; var n = Gyeol(garikim); var tip = On(garikim) + n * (.010f + kok); Vector3 son, na, pole;
        if (wi) { son = (-Ax * .80f - Rt * p.sd * .25f + Vector3.down * (.42f + kok * 6)).normalized; na = (Vector3.down * .9f - Ax * .4f).normalized; pole = Ax * .9f + Rt * p.sd * .55f + Vector3.up * .75f; } else { son = (-Rt * p.sd * .80f - Ax * .42f + Vector3.down * (.30f + kok * 6)).normalized; na = (Vector3.up - Rt * p.sd * .2f).normalized; pole = Rt * p.sd * 1.0f + Vector3.up * .55f + Ax * .1f; }
        if (garM) { tip += Ax * .02f * Sn(tt * 9) + n * (.012f + .012f * Sn(tt * 13)); son = (son + Ax * .55f + Rt * .12f * Sn(tt * 9)).normalized; }
        var A = p.u.t.position; var W_ = tip - son * p.len; var d = W_ - A; float far = Mathf.Clamp(d.magnitude, Mathf.Abs(p.A - p.C) + .02f, (p.A + p.C) * .996f); var e = d.normalized; pole = Vector3.ProjectOnPlane(pole, e).normalized; float x = Mathf.Clamp((p.A * p.A + far * far - p.C * p.C) / (2 * p.A * far), -1, 1); var E = A + e * (p.A * x) + pole * (p.A * Mathf.Sqrt(1 - x * x)); W_ = A + e * far; var nn = Vector3.Cross(E - A, W_ - E).normalized;
        var qu = Quaternion.LookRotation(E - A, nn) * Quaternion.Inverse(Quaternion.LookRotation(p.l.p0 - p.u.p0, p.n0)); var ql = Quaternion.LookRotation(W_ - E, nn) * Quaternion.Inverse(Quaternion.LookRotation(p.h.p0 - p.l.p0, p.n0)); var qh = Quaternion.LookRotation(son, na) * Quaternion.Inverse(Quaternion.LookRotation(p.z, p.na)); var ax = (W_ - E).normalized; float tw = Vector3.SignedAngle(Vector3.ProjectOnPlane(ql * p.na, ax), Vector3.ProjectOnPlane(qh * p.na, ax), ax); ql = Quaternion.AngleAxis(tw * .5f, ax) * ql; float kw = p.w * 1.3f;      // 어깨가 먼저 가고 팔뚝, 손이 뒤따라옴. 얼굴 위로 안 넘기고 바닥 쪽으로 크게 돌려서 등 뒤로
        var mi_ = Quaternion.AngleAxis(26 * p.sd, Ax) * Quaternion.AngleAxis(100 * p.sd, Vector3.up) * c; Quaternion Gob(Quaternion q, float k) => Quaternion.Slerp(Quaternion.Slerp(c, mi_, k), Quaternion.Slerp(mi_, q, k), k);
        p.u.t.rotation = Gob(qu, S(kw)) * p.u.q0; p.l.t.rotation = Gob(ql, S(kw - .12f)) * p.l.q0; var hq = Gob(qh, S(kw - .30f)); p.h.t.rotation = hq * p.h.q0; float g = S((p.w - .3f) / .5f); float[] an = { -20, -46, 46, 100 }; for (int k = 0; k < 4; k++) p.f[k].t.rotation = hq * Quaternion.AngleAxis(an[k] * g, p.cu) * p.f[k].q0; p.f[4].t.rotation = hq * Quaternion.AngleAxis(24 * g, p.cu) * p.f[4].q0;
    }

    // ── 아빠 얼굴 ── 그림 넷(0 졸림, 1 눈 감고 오, 2 질끈, 3 함박웃음)에서 눈이랑 입을 따로 가져다 붙임
    Renderer[] sal; MaterialPropertyBlock mb; readonly RenderTexture[,] eol = new RenderTexture[4, 4]; int eNow = -1; float malT, kkamT = 2;
    void Eol(int nun, int ip)
    {
        int k = nun * 4 + ip; if (k == eNow || dad.faces == null || dad.faces.Length < 4) return; eNow = k; Texture x = nun == ip ? dad.faces[nun] : Seok(nun, ip); foreach (var r in sal) { r.GetPropertyBlock(mb); mb.SetTexture("_FaceMap", x); r.SetPropertyBlock(mb); }
    }
    Texture Seok(int nun, int ip)
    {
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return dad.faces[nun]; var o = eol[nun, ip]; if (o && o.IsCreated()) return o; const int N = 1024; RenderTexture New(bool mip) => new RenderTexture(N, N, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { useMipMap = mip, autoGenerateMips = false, filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 };
        if (!o) o = eol[nun, ip] = New(true); o.Create(); var was = RenderTexture.active; var q = New(false); int cut = (int)(N * .28f); Graphics.Blit(dad.faces[nun], q); Graphics.CopyTexture(q, 0, 0, 0, 0, N, N, o, 0, 0, 0, 0); Graphics.Blit(dad.faces[ip], q); Graphics.CopyTexture(q, 0, 0, 0, 0, N, cut, o, 0, 0, 0, 0); o.GenerateMips(); RenderTexture.active = was; q.Release(); Destroy(q); return o;
    }
    void Pyojeong(float dt)
    {
        malT -= dt; kkamT -= dt; bool beol = malT > 0 && Mathf.Repeat(Time.time * 7.3f, 1) < .55f; int nun = 0, ip = beol ? 1 : 0; if (jam > .5f) { nun = 1; ip = kkaen > .5f ? 0 : bt < In ? 1 : 0; if (kkaen > .5f) nun = 0; }
        else if (jaeT >= 0 && jaeT < 1.5f) { nun = jaeT > .5f ? 2 : 1; ip = jaeH ? (jaeT < 1.25f ? 1 : 2) : Mathf.Repeat(jaeT * 2.4f, 1) < .6f ? 1 : 2; } else if (aya > .15f) { nun = 2; ip = beol ? 1 : 2; } else if (ganji > 0) nun = ip = 3; else if (us > 0 && siwon < .9f) nun = ip = 3; else if (siwon > 0) { nun = 1; ip = siwon > .75f ? 1 : beol ? 1 : 3; } else if (gut) { nun = 2; ip = nu < .30f ? 2 : nu < .55f ? (Mathf.Repeat(Time.time * 5, 1) < .5f ? 2 : 1) : 1; } else if (hot > .5f) nun = 1; else if (kkamT < 0) { nun = 1; if (kkamT < -.10f - .8f * jol) kkamT = R(1.6f, 3.6f) * (1 - .55f * jol); }
        Eol(nun, ip);
    }

    // ── 몸무게 ── mu는 내 무게가 실린 데(마우스), 발은 그 밑으로 따라감. gi는 발보다 앞서간 만큼
    class Ba { public Vector2 p, a, b; public bool mat, ma, mb; public float u = 1, sec = .18f, hi; }
    readonly Ba[] bal = { new Ba(), new Ba() }; Vector2 mu, gi, giv; float kk, nu, sok, hot, tt_, yb, yb0, pop, need, gyun, gyunT; bool gut, mot, jwiW, nulr; int beon; int mo, done, combo, best, falls, ttan, kkaem, pops; Vector2 spot; Chul ybC; float Sillim => bal[0].mat && bal[1].mat ? 0 : bal[0].mat || bal[1].mat ? .5f : 1;
    Vector2 Ga => (bal[0].p + bal[1].p) * .5f; Vector3 Ttang(Vector2 p, bool mat) { if (!mat) return On(p); var q = O + Ax * p.x + Rt * p.y; q.y = .010f; return q; }
    void Ddi(int i, Vector2 to, bool mat, float sec, float hi) { var f = bal[i]; f.a = f.p; f.ma = f.mat; f.b = to; f.mb = mat; f.u = 0; f.sec = sec; f.hi = hi; }
    // 발이 지금 있는 데. 올라갈 땐 먼저 들고, 내려갈 땐 나중에 내림
    Vector3 Bal(Ba f) { if (f.u >= 1) return Ttang(f.p, f.mat); Vector3 a = Ttang(f.a, f.ma), b_ = Ttang(f.b, f.mb), q = Vector3.Lerp(a, b_, S(f.u)); float k = b_.y > a.y + .1f ? 1 - Mathf.Pow(1 - f.u, 3) : b_.y < a.y - .1f ? Mathf.Pow(f.u, 3) : S(f.u); q.y = Mathf.Lerp(a.y, b_.y, k) + f.hi * Sn(f.u * Mathf.PI); return q; }
    void BalTick(float dt) { for (int i = 0; i < 2; i++) { var f = bal[i]; if (f.u >= 1) continue; f.u = Mathf.Min(1, f.u + dt / f.sec); f.p = Vector2.Lerp(f.a, f.b, S(f.u)); f.mat = f.u < .5f ? f.ma : f.mb; if (f.u >= 1) { f.p = f.b; Balsori(f); } } }
    void Balsori(Ba f) { float v = Mathf.Clamp01(.18f / f.sec); Snd("sabak", (f.mat ? .10f : .07f) + .10f * v, R(.62f, .80f)); if (!f.mat) { nulT = Mathf.Max(nulT, .004f + .004f * v); giv *= .55f; } }

    // 마우스가 간 만큼을 등 위 자리로. 화면에서 간 쪽 그대로고 아래가 이쪽
    Vector3 kR = Vector3.right, kF = Vector3.forward; float kG = 1.7f;
    Vector2 Gan(Vector2 d) { var w = kR * d.x + kF * (d.y * se); return new Vector2(Vector3.Dot(w, Ax), Vector3.Dot(w, Rt)) * (kG * gam); }
    Vector2 Dwi(Vector2 v) { var w = (Ax * v.x + Rt * v.y) / (kG * gam); return new Vector2(Vector3.Dot(w, kR), Vector3.Dot(w, kF) / se); }

    float ph1, ph2, kumT; Vector2 Param(float t) => new Vector2(.55f * Sn(t * 1.7f + ph1) + .35f * Sn(t * 3.1f + ph2), .60f * Sn(t * 1.9f + ph2) + .45f * Sn(t * 3.7f + ph1));
    void Hana(float dt, bool son)
    {
        if (dt <= 0) return; tt_ += dt; var ms = Sonnol.Gan; bool jw = Sonnol.Jwi; if (Robot && Time.frameCount - siF > 2) { ms = default; jw = false; Siheom_(.7f, 9, ref ms, ref jw); ms /= 1080; } var d = son ? Gan(ms) : Vector2.zero; bool jwi = son && jw; sok = Mathf.Lerp(sok, d.magnitude / dt, 1 - Mathf.Exp(-dt / .07f));
        // 기울면 더 기욺. 반대로 버티면 섬
        float K = Mathf.Lerp(5.3f, 9.6f, Se_) + 1.8f * kk, pw = Mathf.Lerp(.11f, .33f, Se_) * (1 + .26f * done) * (1 + 1.7f * kk * (.4f + nu)); if (Yeon) { K *= .6f; pw *= .5f; kumT = R(3, 5); til += dt; } giv += (gi * K + Param(tt_) * pw) * dt; if (dan == "등" && (kumT -= dt) < 0) { kumT = R(3.6f, 6.4f) / (1 + .12f * done); float g = Random.value < .5f ? -1 : 1; rol.v += g * 95; giv.y += g * Mathf.Lerp(.09f, .25f, Se_); kkum = .4f; } giv *= Mathf.Exp(-dt * 3.0f);
        float far = Far; if (Vector2.Dot(d, gi) > 0) d *= 1 - .92f * S(.45f, .85f, far); if (Vector2.Dot(giv, d) < 0) giv += Vector2.ClampMagnitude(d * 3, giv.magnitude); mu += d + giv * dt; if (mu.x < .27f || mu.x > .91f) { mu.x = Mathf.Clamp(mu.x, .27f, .91f); giv.x = 0; }
        Hop(dt); if (dan == "등" && hop <= 0) Georeum(); BalTick(dt); GiSet(); if (Yeon && Far > .84f) { mu -= gi * (1 - .84f / Far); giv *= .3f; GiSet(); }
        if (dan == "등") Kkuk(jwi, dt); jwiW = jwi;
    }
    float Se_ => hard * Mathf.Pow(.80f, falls); float Far => new Vector2(gi.x / 1.3f, gi.y).magnitude / Lim;
    void GiSet() { var c = Ga; var g = mu - c; float dead = Mathf.Max(0, Mathf.Abs(bal[0].p.y - bal[1].p.y) * .5f - Kan); g.y -= Mathf.Clamp(g.y, -dead, dead); gi = g; }
    // 발은 한 번에 하나씩. 더 뒤처진 발이 먼저
    void Georeum()
    {
        if (kk > .12f || nulr || bal[0].u < 1 || bal[1].u < 1 || gi.magnitude < .026f) return; var c = mu + Vector2.ClampMagnitude(giv * .10f, .02f); int j = -1; float most = .016f; Vector2 to = default; for (int i = 0; i < 2; i++) { var h = c + new Vector2(0, Sd(i) * Kan); h.x = Mathf.Clamp(h.x, .27f, .92f); h.y = Mathf.Clamp(h.y, -.140f, .140f); var e = h - bal[i].p; float l = e.magnitude + (e.y * Sd(i) > 0 ? .010f : 0); if (l > most) { most = l; j = i; to = bal[i].p + Vector2.ClampMagnitude(e, .125f); } } if (j < 0) return; float q = Mathf.Clamp01(Far); Ddi(j, to, false, Mathf.Lerp(.20f, .125f, q), Mathf.Lerp(.040f, .055f, q));
    }

    // ── 꾹 ──
    float Meol(Vector2 p) => new Vector2((p.x - spot.x) / .062f, (p.y - spot.y) / .050f).magnitude;
    void Kkuk(bool jwi, float dt)
    {
        if (!jwi) mot = nulr = false; else if (!jwiW) nulr = done < Da + kkaem; bool se_ = jwi && !mot && (nulr || kk > 0); kk = Mathf.MoveTowards(kk, se_ && bal[0].u >= 1 && bal[1].u >= 1 ? 1 : 0, dt * 8.5f); float l = Meol(Ga); hot = Mathf.MoveTowards(hot, l < 1 && siwon <= 0 ? 1 : 0, dt * 5);
        if (nulr && kk > .5f) { nulr = false; Snd("press", .30f, .8f); if (l < 1.12f) { gut = true; gyun = gyunT = 0; } else Ttan(); }
        if (gut) { if (kk < .4f) { gut = false; if (nu > .30f) Mal(0, "아, 좀만 더 하지.", "아이, 다 풀릴라 그랬는데.", "어어, 떼지 말고 더."); } else { float b_ = Mathf.InverseLerp(.62f, .14f, Far); gyun += b_ * dt; gyunT += dt; nu += dt / need * Mathf.Lerp(.30f, 1.12f, b_); if (nu >= 1) Ttuduk(); } } else nu = Mathf.MoveTowards(nu, 0, dt * 2.4f);
        float v = gut ? .16f + .40f * nu : 0; if (v > 0 && !kkeong.isPlaying) kkeong.Play(); kkeong.volume = Mathf.MoveTowards(kkeong.volume, v, dt * 3); kkeong.pitch = .80f + .34f * nu + .03f * Sn(tt_ * 27) * nu; if (v <= 0 && kkeong.volume <= .01f) kkeong.Stop();
    }
    void Ttuduk()
    {
        float q = gyunT > 0 ? gyun / gyunT : 0; int n = Mathf.Clamp(1 + Mathf.RoundToInt(q * 2.4f) + (combo > 1 ? 1 : 0), 1, 5); pops += n; bool deo = --beon > 0; if (!deo) done++; combo++; best = Mathf.Max(best, combo); gut = false; mot = true; nu = 0; hot = 0; siwon = 1.7f; if (combo > 1) us = 1.5f; kkeong.Stop(); Snd(Crack(n), .9f, R(.95f, 1.05f)); Snd(Eoeo, .55f, R(.96f, 1.03f)); Thud(.055f + .008f * n); heun = .6f + .15f * n; pop = 1; giv *= .3f; nulT = .016f; hn.v += 60; bol.v += 5; m.Pyo("heh", 1.1f); if (card) { card.Jal(); card = null; }
        if (deo) { siwon = 1.1f; need *= 1.12f; malN = 0; Mal(1.2f, "어어, 거기 한 번 더.", "좋다. 한 번 더."); tells = 9; tellT = 2.6f; return; } jol = Mathf.Clamp01(done / (float)Da * .8f + tt_ / 90); Mal(1.2f, combo switch { 1 => new[] { "어어어, 시원하다.", "으어, 거기였네.", "어우, 이제 좀 살겠다." }, 2 => new[] { "와, 진짜 시원하다.", "아, 좋다." }, 3 => new[] { "야, 우리 아들 잘하네.", "캬, 거기다." }, _ => new[] { "으어어어.", "어으, 이제 좀 펴지네.", "아으, 좋다." } }); Sae();
    }
    // 딴 데를 눌렀음. 옆구리는 간지럽고 한가운데랑 어깨는 뼈
    void Ttan()
    {
        mot = true; ttan++; combo = 0; var c = Ga; bool yeop = Mathf.Abs(c.y) > .070f && c.x > .42f && c.x < .74f; if (yeop) { ganji = 1.1f; giv.y += (Random.value < .5f ? -1 : 1) * .20f; Snd(Hi_, .5f); Mal(1, "야, 간지러!", "옆구리 하지 마!", "푸하, 간지럽다고!"); }
        else if (Mathf.Abs(c.y) < .026f || c.x > .84f) { aya = 1; giv += new Vector2(R(-.10f, .10f), (Random.value < .5f ? -1 : 1) * .14f); tak = 0; Snd(Eok, .55f); Mal(1, "아야, 거긴 뼈야.", "윽, 뼈 말고.", "아야야!"); } else { Snd(Eok, .22f, .9f); Mal(.8f, "거긴 안 아퍼.", "거기 말고 딴 데.", "아니, 거기 아니고."); aya = .35f; }
    }

    // ── 쑤시는 데 ── 갈수록 멀고, 손이 안 닿는 데도 있음
    static readonly Vector2[] Gun = { new Vector2(.51f, .052f), new Vector2(.37f, .052f), new Vector2(.59f, .056f), new Vector2(.81f, .054f), new Vector2(.70f, .054f) }; readonly int[] cha = { 0, 1, 2, 3, 4 }; float jjok, tellT, stay, til; int tells;
    void Sae()
    {
        if (done >= Da + kkaem) return; int k = done < Da ? done : Random.Range(0, 3); jjok = -jjok; spot = Gun[cha[k]] + new Vector2(R(-.018f, .018f), R(-.008f, .008f)); spot.y *= jjok; beon = done < Da && (k == 2 || k == 4 && hard > .25f) ? 2 : 1; need = (1.15f + .13f * k) * Mathf.Lerp(.92f, 1.25f, hard); garikim = spot; garM = spot.x > .645f && spot.x < .745f; if (garM) garikim = new Vector2(.625f, spot.y); garS = spot.y < 0 ? 0 : 1; garT = 0; tells = 0; tellT = done == 0 ? .2f : 1.05f; stay = 0;
    }
    readonly HashSet<string> haen = new HashSet<string>(); float malN;
    // 아빠 말. 한 말은 그 판에서 또 안 함. 졸리면 끝을 흐림
    void Mal(float now, params string[] s)
    {
        if (malN > now) return; var l = new List<string>(); foreach (var x in s) if (!haen.Contains(x)) l.Add(x); if (l.Count == 0) return; var w = l[Random.Range(0, l.Count)]; haen.Add(w); malN = 1.0f + w.Length * .07f; malT = .15f + w.Length * .085f; t.talk.Tell(head.t, w, false, true);
    }
    void Alryeo(float dt)
    {
        malN -= dt; tellT -= dt; stay += dt; if (jaeT >= 0 || done >= Da + kkaem) return; if (garT > 0) { if (!Yeon) garT -= dt; if ((mu - garikim).magnitude < .090f || (bal[0].p - garikim).magnitude < .085f || (bal[1].p - garikim).magnitude < .085f) garT = 0; if (garT <= 0 && garM) { Snd("teok", .22f, .8f); Mal(1, "아이, 손이 안 닿네."); } }
        if (siwon > .7f || kk > .3f) return; bool jo = jol > .62f; if (hot > .5f && tells > 0 && tells != 9 && (done > 0 || stay > 1.7f)) { tells = 9; tellT = 2.2f; Snd(Eum, .22f, 1.05f); if (Yeon) Mal(1.6f, "어어, 거기. 거기 꾹 눌러 봐."); else if (jo) Mal(1.6f, "…거기.", "어… 거기."); else Mal(1.6f, "어어, 거기.", "그래, 거기다.", "어, 거기 맞아."); return; } if (tellT > 0) return; var d = spot - Ga;
        if (tells == 0) { tells = 1; garT = 2.6f; tellT = Yeon ? 4.2f : 2.4f; if (Yeon) Mal(9, "아들, 여기 허리부터. 천천히 해도 돼."); else if (done == 0) Mal(9, "어우, 너 무거워졌다. 여기 허리부터.", "너 언제 이렇게 컸냐. 여기부터 좀 밟아 봐."); else if (garM) Mal(1, "여기 말고 조금 더 어깨 쪽에.", "등 한가운데 거기, 손이 안 가네."); else if (jo) Mal(1, "여기도… 좀.", "…여기."); else Mal(1, "이번엔 여기 좀 밟아 봐.", "여기도 아까부터 쑤셔.", "그다음에 여기, 여기도."); return; }
        if (hot > .5f) { tellT = 2.4f; Mal(.5f, "거기를 꾹 좀 눌러 봐.", "괜찮으니까 세게 밟아.", "살살 말고 꾹."); return; }
        tellT = Yeon ? 3 : 1.9f; if (tells == 9) tells = 2; tells++; if (Mathf.Abs(d.x) > Mathf.Abs(d.y) * 1.1f) { if (d.x > 0) Mal(.4f, "아니, 어깨 쪽으로 더.", "목 쪽으로 조금만 더 와 봐.", "머리 쪽으로 더 올라와 봐.", spot.x > .76f ? "날개뼈 있는 데, 그 밑에." : "조금 더 어깨 쪽."); else Mal(.4f, "아니, 허리 쪽으로 더.", "엉덩이 쪽으로 조금만 더 가 봐.", "다리 쪽으로 더 내려가 봐.", spot.x < .42f ? "엉덩이 바로 위에 거기." : "조금 더 허리 쪽."); } else if (d.y > 0) Mal(.4f, "부엌 쪽으로 조금만.", "아니, 저쪽 옆에.", "옆으로, 싱크대 쪽."); else Mal(.4f, "밥상 쪽으로 조금만.", "아니, 이쪽 옆에.", "옆으로, 밥상 있는 데."); if ((tells > 4 || Yeon) && !garM) { tells = 1; garT = 1.6f; }
    }

    // ── 내 몸 ── 자리는 아빠 뼈를 놓은 다음에
    Chul cx, cz, ang, arA, hr; float yaw = 78, hwi, mi, moT; Vector3 tp; float ttSd, ttS; Quaternion Yaw => Quaternion.Euler(0, yaw, 0);
    void Seo_(float dt)
    {
        if (mo == 0)
        {
            var c = Ga; float a = Nop(0), b_ = Nop(1), to; int g = bal[0].u < 1 ? 0 : bal[1].u < 1 ? 1 : -1; if (g < 0) yb0 = to = Mathf.Min(a, b_); else { var f = bal[g]; float o = Nop(1 - g), e = Mathf.Min(o, Ttang(f.b, f.mb).y), s = Mathf.Min(o, Ttang(f.a, f.ma).y); to = Mathf.Lerp(s, e, S(f.u)); } yb = ybC.To(to, 9, 1, dt); if (Mathf.Abs(yb - to) > .25f) { yb = to; ybC.Put(to); }
            var p = O + Ax * c.x + Rt * c.y; p.y = yb + hop; T.SetPositionAndRotation(p, Yaw);
        }
        else T.SetPositionAndRotation(tp, Yaw);
        float Nop(int i) => Ttang(bal[i].p, bal[i].mat).y;
    }
    void Mom_(Ttwigi.TamNol q, float dt)
    {
        dt = Mathf.Max(dt, 1e-4f); moT += dt; if (mo == 1) { Tteo_(q, dt); return; } if (mo == 2) { Swit(q, dt); return; } var c = Ga; var gw = Quaternion.Inverse(T.rotation) * (Ax * (mu.x - c.x) + Rt * (mu.y - c.y)); float x = gw.x, z = gw.z, tt = Time.time, far = Far; hwi = Mathf.Lerp(hwi, dan == "등" || dan == "잠" && naer == 0 ? S(.52f, .86f, far) : 0, 1 - Mathf.Exp(-14 * dt)); ngi = Mathf.MoveTowards(ngi, dan == "잠" ? 1 : 0, dt * 2.5f); bool ga = dan == "등"; int g = bal[0].u < 1 ? 0 : bal[1].u < 1 ? 1 : -1; float st = g < 0 ? 0 : Sn(bal[g].u * Mathf.PI);
        // 엉덩이는 마우스에 바로 붙고 윗몸이랑 머리는 늦게 왔다가 살짝 지나침
        float ux = cx.To(x * (ga ? 1.85f : 1.2f), 2.5f, .40f, dt), uz = cz.To(z * 1.75f, 2.5f, .42f, dt), ro = Mathf.Atan2(ux - x, .36f) * Mathf.Rad2Deg, pi = Mathf.Atan2(uz - z, .36f) * Mathf.Rad2Deg; pop = Mathf.MoveTowards(pop, 0, dt * 2.6f); float tre = gut ? Sn(tt * 61) * .0028f * (.3f + nu) : 0, a = ang.To(.020f + .012f * st + .062f * kk + .085f * nu * kk + .030f * hwi + .024f * Jaeum + .030f * ngi, 6.5f, .46f, dt) - .030f * Sn(pop * Mathf.PI) * (pop > .5f ? 1 : .4f); float dd = Ddeum;
        q.nul = -.05f * kk * nu + .035f * Sn(pop * Mathf.PI); q.Eong(x + (g < 0 ? 0 : -Sd(g) * .012f * st) + tre, -a, z - .42f * Mathf.Max(0, a - .02f)); q.Deung(5 + pi + 150 * Mathf.Max(0, a - .02f) - 6 * pop, 0, -ro - (g < 0 ? 0 : Sd(g) * 2.5f * st), .35f, .7f);
        float hy = hr.To(-ro * .55f, 2.2f, .38f, dt); q.Gogae(17 + pi * .35f - (4 + 9 * nu) * kk - 14 * pop + 6 * hwi - 12 * dd, -8 + 5 * Sn(tt * .9f), hy);
        // 팔은 옆으로 벌려서 중심 잡기. 휘청하면 허우적, 누를 땐 아래로 힘
        float A = arA.To(Mathf.Clamp(-ro * 2.1f + x * 120, -48, 48), 3.0f, .34f, dt), fl = 50 * hwi * Sn(tt * 19), lat = Mathf.Abs(x) / (Mathf.Abs(x) + Mathf.Abs(z) + .01f); for (int i = 0; i < 2; i++)
        {
            float s = Sd(i), th = (-10 + 62 * dd - A * s * .9f + fl * s * lat + 4 * Sn(tt * 2.3f + i * 2) - 10 * a / .1f * (1 - hwi)) * Mathf.Deg2Rad, f2 = th + .34f; var u = new Vector3(Mathf.Cos(th) * s, Sn(th), .12f); var v = new Vector3(Mathf.Cos(f2) * s, Sn(f2), .20f); float w = hwi * (1 - lat), ph = tt * 15 * (z > 0 ? 1 : -1) + i * 2.2f; u = Vector3.Slerp(u, new Vector3(.45f * s, Sn(ph), Mathf.Cos(ph)), w); v = Vector3.Slerp(v, new Vector3(.35f * s, Sn(ph + .3f), Mathf.Cos(ph + .3f)), w);
            if (ngi > 0) { u = Vector3.Slerp(u.normalized, new Vector3(.80f * s, -.30f + .10f * Sn(tt * 3 + i), .30f).normalized, ngi * (1 - hwi)); v = Vector3.Slerp(v.normalized, new Vector3(.30f * s, .80f, .45f).normalized, ngi * (1 - hwi)); }
            float k = kk * (1 - hwi); u = Vector3.Slerp(u.normalized, new Vector3(.74f * s, -.62f, .26f).normalized, k * .85f); v = Vector3.Slerp(v.normalized, new Vector3(.34f * s, -.30f + .06f * Sn(tt * 57 + i), .86f).normalized, k * .85f); q.Pal(i, u, v); q.a.pole[i] = new Vector3((.24f + 2.6f * a) * s, 0, 1).normalized;
        }
        if (hwi > .5f) m.Pyo("eo", .12f); else if (gut) m.Pyo("him", .12f); else if (pop <= 0 && (ga && siwon < .4f && jaeT < 0 || dan == "잠" && kkaen < .4f)) m.Pyo("jip", .12f);
    }
    void Son_(Ttwigi.TamNol q, float dt)
    {
        if (mo == 1) { Tteo2(q, dt); return; } if (mo == 2) { Swit2(q); return; }
        for (int i = 0; i < 2; i++) { var f = bal[i]; bool mt = f.mat; var n = mt ? Vector3.up : Gyeol(f.p); if (f.u < 1) n = Vector3.Slerp(f.ma ? Vector3.up : Gyeol(f.a), f.mb ? Vector3.up : Gyeol(f.b), S(f.u)); var fw = Vector3.ProjectOnPlane(Quaternion.Euler(0, yaw + 9 * Sd(i), 0) * Vector3.forward, n).normalized; q.Dideum(i, Bal(f) + Vector3.up * (hop + (.075f + .03f * Sd(i)) * Ddeum), Quaternion.LookRotation(fw, n) * Quaternion.Euler(f.u < 1 ? 20 * Sn(f.u * Mathf.PI) : 0, 0, 0)); }
    }

    // ── 올라가기 ── 옆에 서서 한 발씩. sd는 어느 쪽에서
    IEnumerator Ollaga(float sd, float s)
    {
        mo = 0; gi = giv = Vector2.zero; kk = nu = 0; yaw = 78; int j = sd < 0 ? 0 : 1; for (int i = 0; i < 2; i++) { var f = bal[i]; f.p = new Vector2(s, sd * .335f + Sd(i) * Kan); f.mat = true; f.u = 1; } mu = Ga; ybC.Put(.01f); yield return Gida(.10f); Ddi(j, new Vector2(s + .02f, sd * .040f), false, .27f, .07f); float y0 = mu.y; for (float t = 0; t < .27f; t += dt) { mu.y = Mathf.Lerp(y0, sd * .20f, S(t / .27f)); BalTick(dt); GiSet(); yield return null; } BalTick(1); nulT = .018f; aya = Mathf.Max(aya, .30f); Snd(Eok, .30f, 1.06f);
        Ddi(1 - j, new Vector2(s, sd * .115f), false, .28f, .05f); y0 = mu.y; for (float t = 0; t < .28f; t += dt) { mu.y = Mathf.Lerp(y0, sd * .055f, S(t / .24f)); BalTick(dt); GiSet(); yield return null; } BalTick(1); nulT = .014f; mu = Ga; giv = Vector2.zero; GiSet();
    }
    IEnumerator Gida(float s) { for (float t = 0; t < s; t += dt) { BalTick(dt); GiSet(); yield return null; } }

    // ── 엉덩방아 ── 상 쪽이면 옆구리를 타고 미끄러져 방석에, 부엌 쪽이면 뒤로 벌러덩. 떨어지면서 다리가 번쩍 들리고 얼굴은 이쪽
    const float Naf = .46f; bool kung;
    IEnumerator Tteoreo()
    {
        falls++; combo = 0; need *= .90f; if (falls == 8 + done * 2) til = Mathf.Min(til, tt_ + falls * 2); dan = "떨어짐"; ttSd = Mathf.Abs(gi.y) > .02f ? Mathf.Sign(gi.y) : Mathf.Sign(Ga.y); ttS = Mathf.Clamp(Ga.x, .36f, .80f); gut = false; hot = 0; garT = 0; jaeT = -1; kkeong.Stop(); var p0 = T.position; float y0 = yaw; var to = O + Ax * ttS + Rt * ttSd * .43f; to.y = 0; var fr = new Vector3(p0.x + gi.x, 0, p0.z + Rt.z * gi.y); tp = fr; naH = p0.y; hwi = 0; mo = 1; moT = 0; m.Jja(Mom_, Son_, .10f); kung = false; m.Pyo("eo", .6f); Snd("hwik", .5f, .9f); t.talk.Tell(Head(b), falls % 2 == 1 ? "으악!" : "어어어!", false, true); float t_ = 0; kk = nu = hop = 0;
        while (t_ < Naf) { yield return null; t_ += dt; float u = Mathf.Clamp01(t_ / Naf); tp = Vector3.Lerp(fr, to, Mathf.Pow(u, .85f)); yaw = Mathf.Lerp(y0, 42, S(u)); }
        kung = true; moT = 0; tp = to; heun = 1; Snd("kung", .6f, 1.45f); Snd(Eok, .6f, .92f); aya = .8f; tak = 0; nulT = .012f; rol.v += ttSd * 130; hn.v -= 50; Dust(to + Vector3.up * .05f, 8); m.Pyo("aya", 1.1f); malN = 0; Mal(9, "야, 괜찮냐?", "윽, 아빠 허리 나간다.", "야, 조심 좀 해라.", "아, 깜짝이야."); yield return Gida(.85f); if (falls < 5) t.talk.Tell(Head(b), falls switch { 1 => "아빠가 움직였잖아.", 2 => "양말 땜에 미끄러워.", 3 => "아빠 등이 자꾸 물컹거려.", _ => "아 이번엔 진짜 안 떨어져." }, false, true); mi = 0; float y1 = yaw; for (float a = 0; a < .34f; a += dt) { mi = S(a / .34f); yaw = Mathf.Lerp(y1, 78, mi); yield return null; } mi = 1; m.Jja(Mom_, Son_, .16f); yield return Ollaga(ttSd, ttS); dan = "등"; mi = 0; tells = 0; tellT = .4f; kumT = R(3, 5);
    }
    float naH; float HipY(float u) { float h0 = .52f + naH, h1 = ttSd < 0 ? .150f : .115f, v = (h1 - h0 + 4.9f * Naf * Naf) / Naf, s = u * Naf; return h0 + v * s - 4.9f * s * s; }
    void Tteo_(Ttwigi.TamNol q, float dt)
    {
        float tt = Time.time, h1 = ttSd < 0 ? .150f : .115f; if (!kung)
        {
            float u = Mathf.Clamp01(moT / Naf), k = S(u * 1.5f), f_ = S(u * 1.9f), fl = Sn(tt * 26) * 34 * (1 - .6f * u), h = HipY(u); q.Eong(0, h - .52f, -.05f * k); q.Deung(-24 * k, 0, -ttSd * 34 * (1 - S(u * 1.3f))); q.Gogae(16 * k, 0, -ttSd * 10 * (1 - k)); for (int i = 0; i < 2; i++) { float s = Sd(i), th = (28 + 38 * k + fl * s) * Mathf.Deg2Rad; q.Pal(i, new Vector3(Mathf.Cos(th) * s, Sn(th), .1f), new Vector3(Mathf.Cos(th + .4f) * s, Sn(th + .4f), .2f)); q.Bal(i, .05f + .05f * k, Mathf.Lerp(h - .50f, h + .06f + .05f * s, f_), .44f * f_ + .02f * s, -30 * f_, 12); q.a.pole[i] = new Vector3(.3f * s, .9f, .5f).normalized; } return;
        }
        float b_ = Mathf.Exp(-moT * 7) * Mathf.Cos(moT * 26), up = mi, da = Mathf.Exp(-moT * 5.5f), hy = Mathf.Lerp(h1 - .52f, -.06f, up); q.nul = -.05f * b_; q.Eong(0, hy + .035f * Mathf.Abs(Sn(moT * 15)) * da, -.05f * (1 - up)); q.Deung(Mathf.Lerp(6 + 18 * b_, 24, Sn(up * Mathf.PI)) * (1 - .6f * up), 6 * Sn(tt * 5) * (1 - up), 0); q.Gogae(10 + 16 * b_ - 8 * up, 12 * Sn(tt * 7) * Mathf.Exp(-moT * 2), 7 * Sn(tt * 9) * Mathf.Exp(-moT * 1.5f));
        for (int i = 0; i < 2; i++) { float s = Sd(i), y = ttSd < 0 ? .05f : .27f, z = .34f + .04f * s + .06f * da; q.Bal(i, .06f * (1 - up) + .04f * da, Mathf.Lerp(y + (.19f + .05f * s) * da, 0, up), z * (1 - up), -26 * (1 - up), 16); q.a.pole[i] = Vector3.Slerp(new Vector3(.35f * s, .9f, .45f), new Vector3(.3f * s, 0, 1), up).normalized; q.Pal(i, Vector3.Slerp(new Vector3(.55f * s, -.70f, -.45f), new Vector3(.30f * s, -.95f, .1f), up), Vector3.Slerp(new Vector3(.25f * s, -.90f, -.25f), new Vector3(.12f * s, -.9f, .35f), up)); }
    }
    void Tteo2(Ttwigi.TamNol q, float dt) { q.Tte(0); q.Tte(1); if (!kung || mi > .1f) { q.Nwa(); return; } float w = Sn(moT * 15) * .02f; q.Son(1, q.Spot(Jase.Hips, new Vector3(-.105f, .02f + w, -.115f)), q.To(.25f, 0, 1), q.To(.35f, -.9f, 0), .15f, q.To(-1, .1f, -.5f)); q.Nwa(0); }

    // ── 살금살금 ── 코 고는 아빠 등에서 내려오기. 드르렁 하는 동안은 좀 빨라도 되고, 조용할 때 움직이면 깸
    float kkaen, naeS, ngi; int naer; bool quit; float Kosori => jam > .5f && kkaen < .5f && bt < In ? Mathf.Pow(Sn(bt / In * Mathf.PI), .6f) : 0;
    IEnumerator Jam()
    {
        dan = "잠"; jam = 1; naer = 0; kkaen = 0; gut = false; hot = 0; garT = 0; card?.Chiwo(); card = null; kkeong.Stop(); bt = .97f; malN = 0; bool eum = false, an = false; float gT = 0, anT = Sibeom.Cheoeum("등 내려가기") ? 1 : 5; while (naer < 2)
        {
            yield return null; if (Pad.Use || Pad.Back) { quit = true; yield break; } malN -= dt; gT += dt; if (gT > anT && !an) { an = true; t.talk.Hint("마우스", "살금살금 내려가기"); } Hana(dt, true); kk = Mathf.MoveTowards(kk, 0, dt * 6); nu = 0; float sd = mu.y < 0 ? -1 : 1, e = Mathf.Abs(mu.y), ga = Ga.x; bool ch = bal[0].u >= 1 && bal[1].u >= 1; if (gT < 1.0f) { mu.y = Mathf.Clamp(mu.y, -.10f, .10f); e = 0; }
            if (naer == 0 && ch) { if (e > .125f) { Ddi(sd < 0 ? 1 : 0, new Vector2(ga, sd * .335f), true, .50f, .03f); naer = 1; naeS = sd; mu.y = sd * .10f; } else Georeum(); }
            else if (naer == 1) { mu.y = Mathf.Clamp(mu.y * naeS, .06f, .31f) * naeS; mu.x = Mathf.Clamp(mu.x, ga - .06f, ga + .06f); if (ch && mu.y * naeS > .245f) { Ddi(naeS < 0 ? 0 : 1, new Vector2(ga + .02f, naeS * .232f), true, .50f, .05f); naer = 2; } }
            float han = .10f + .26f * Kosori; kkaen = gT < 1.0f ? 0 : Mathf.Clamp(kkaen + (sok > han ? .5f + (sok - han) * 5 : -.40f) * dt, 0, 1.2f); if (kkaen > .5f && !eum) { eum = true; Snd(Eum, .5f); ko.Stop(); malN = 0; Mal(9, "으음…", "음냐…"); hn.v += 60; m.Pyo("hek", .8f); } if (kkaen < .15f) eum = false; if (gT > 1.0f && naer == 0 && Far >= 1) kkaen = 2;
            if (kkaen >= 1 && kkaem < (done > 0 ? 2 : 1))
            {
                kkaem++; jam = 0; kkaen = 0; jol = .45f; ko.Stop(); t.talk.Hint(); aya = .5f; m.Pyo("eo", .7f); if (naer > 0) { int j = naeS < 0 ? 1 : 0; Ddi(j, new Vector2(Ga.x, naeS * .115f), false, .32f, .06f); float y0 = mu.y; for (float a = 0; a < .32f; a += dt) { mu.y = Mathf.Lerp(y0, naeS * .055f, a / .32f); BalTick(dt); GiSet(); yield return null; } BalTick(1); mu = Ga; }
                giv = Vector2.zero; GiSet(); malN = 0; Mal(9, "아빠 안 잔다. 한 번만 더.", "어, 안 잤어. 좀만 더 해."); dan = "등"; Sae(); tellT = 1.2f; til = Mathf.Max(til, tt_ + falls * 2 + 9); yield break;
            }
        }
        Sibeom.Bwatda("등 내려가기"); t.talk.Hint(); for (float y0 = mu.y, a = 0; bal[0].u < 1 || bal[1].u < 1; a += dt) { yield return null; mu.y = Mathf.Lerp(y0, naeS * .283f, S(a / .5f)); BalTick(dt); GiSet(); } mu = Ga; GiSet(); yield return Gida(.25f); tp = T.position; tp.y = 0; mo = 2; moT = 0; ko.Stop(); bt = 1 - .62f / Cyc; m.Jja(Mom_, Son_, .2f); m.Pyo("jip", 1.0f); Son_1(true); for (float a = 0, y0 = yaw; a < 2.7f; a += dt) { if (Pad.Use || Pad.Back) break; yaw = Mathf.Lerp(y0, 56, S(a / .4f)); if (a > .95f && a < 1.5f) m.Pyo("eo", .1f); else if (a > 1.6f) m.Pyo("heh", .3f); yield return null; } Son_1(false);
    }
    // 쉿. 까치발로 서서 입에 손가락
    void Swit(Ttwigi.TamNol q, float dt)
    {
        float k = S(moT / .30f), b_ = .5f + .5f * Sn(moT * 7), d_ = S((moT - 1.6f) / .3f), um = moT > .92f ? Mathf.Exp(-(moT - .92f) * 4) * S((moT - .92f) / .08f) : 0; q.nul = -.04f * um; q.Eong(.012f, -.045f * k + .018f * b_ * k - .035f * um, -.02f * k); q.Deung(13 * k - 12 * um, -6 * k, -3); q.Gogae(2 - 4 * k - 10 * um, -4, 7 * k + 5 * d_ * Sn(moT * 9)); for (int i = 0; i < 2; i++) q.Kkachi(i, .05f, .02f * Sd(i), (.030f + .022f * b_) * k); q.Pal(1, new Vector3(-.80f, -.35f, -.30f), new Vector3(-.75f, .20f, .10f), k); q.Pal(0, new Vector3(.45f, -.70f, .55f), new Vector3(-.45f, .75f, .50f), k);
    }
    void Swit2(Ttwigi.TamNol q) { q.Tte(0); q.Tte(1); var h = q.Turn(Jase.Head); if (moT > .10f && moT < 2.35f) q.Son(0, m.Lips + h * new Vector3(.002f, -.033f, .037f), h * new Vector3(-1, 0, .15f), h * new Vector3(-.06f, 1, -.08f), .92f, q.To(.7f, -.7f, .2f)); else q.Nwa(0); q.Nwa(1); }
    // 다른 손가락은 쥐고 검지만 폄. 뼈 처음 자리는 모델에 적힌 것에서 셈
    Late gu; void Son_1(bool on_)
    {
        if (gu) Destroy(gu.gameObject); gu = null; if (!on_) return; var sk = b.GetComponentInChildren<SkinnedMeshRenderer>(); var bs = sk.bones; var bp = sk.sharedMesh.bindposes; int I(string n) { for (int i = 0; i < bs.Length; i++) if (bs[i] && bs[i].name == n) return i; return -1; } int h = I("HandL"), a = I("IdxAL"), c = I("IdxBL"); if (h < 0 || a < 0 || c < 0) return;      // 사람 뼈 이름은 L이 자기 오른손
        var qa = (bp[h] * bp[a].inverse).rotation; var qc = (bp[a] * bp[c].inverse).rotation; var ta = bs[a]; var tc = bs[c]; float k = 0; gu = new GameObject("검지").AddComponent<Late>(); gu.go = () => { k = Mathf.MoveTowards(k, moT > .12f && moT < 2.3f ? 1 : 0, Time.deltaTime * 7); if (ta) { ta.localRotation = Quaternion.SlerpUnclamped(ta.localRotation, qa, k * 1.22f); tc.localRotation = Quaternion.SlerpUnclamped(tc.localRotation, qc, k * 1.12f); } };
    }

    // ── 카메라 ── 아빠 머리맡에서 비스듬히. 앞에 아빠 얼굴, 그 위로 선 내 온몸
    Vector3 kp, kl; float kf, heun; public static float kx = 1.80f, ky = .86f, kz = -.72f, lx = .24f, ly = .67f, kfov = 57;
    void Kam(float dt, bool cut = false)
    {
        _ = Sonnol.Gan; Vector3 p = new Vector3(kx, ky, kz), l = new Vector3(lx, ly, -1.80f); float f = kfov; var fw = l - p; fw.y = 0; kF = fw.normalized; kR = Vector3.Cross(Vector3.up, kF); kG = Sonnol.Nopi((O + Ax * .55f + Vector3.up * .6f - p).magnitude, f); l.x += (mu.x - .5f) * .25f; l.y += Mathf.Max(0, mu.x - .45f) * .30f; p.x += Mathf.Max(0, mu.x - .55f) * .25f; if (gut) { p += (l - p) * (.05f + .07f * nu); l.y -= .05f; } if (mo == 1) l += new Vector3(0, -.12f, -ttSd * .10f); if (dan == "잠" || dan == "끝") { float q = mo == 2 ? .10f + .08f * S(moT / 2.4f) : .06f; p += (l - p) * q; l.y -= q * .9f; }
        float k = cut ? 1 : 1 - Mathf.Exp(-dt * 3.4f); kp = Vector3.Lerp(kp, p, k); kl = Vector3.Lerp(kl, l, k); kf = Mathf.Lerp(kf, f, k); heun = Mathf.MoveTowards(heun, 0, Real.Dt * 3.2f); float tt = Real.Now; var j = (kR * Sn(tt * 71) + Vector3.up * Sn(tt * 83 + 1)) * (.012f * heun * heun); t.cam.shot = new Pose(kp + j, Quaternion.LookRotation(kl + j * 1.8f - kp)); t.cam.shotFov = kf; t.cam.shooting = true; t.talk.low = true; t.talk.pinned = head.t; t.talk.pinAt = new Vector2(-520, -30);
    }

    // ── 한 판 ──
    static string Day => System.DateTime.Now.ToString("yyyyMMdd") + "." + Nal.Now;
    static readonly System.Func<float, Vector3> Gil = u => u < .60f ? new Vector3(62 * Mathf.Sin(u / .60f * 6.2832f), 14 * Mathf.Sin(u / .60f * 12.5664f), 0) : new Vector3(0, 0, u > .66f && u < .95f ? 1 : 0);
    protected override IEnumerator Do()
    {
        if (!dad) yield break;
        called = on = true; quit = false; done = combo = best = falls = ttan = kkaem = pops = naer = 0; tt_ = jol = jam = kkaen = hot = siwon = us = aya = 0; haen.Clear(); malN = 0; jjok = Random.value < .5f ? -1 : 1; jaeT = -1; jaeN = R(0, 1) < .5f ? 2 : 3; jaeAt = R(.9f, 2.2f); ph1 = R(0, 6); ph2 = R(0, 6); kumT = R(5, 7); til = 54; for (int i = 1; i < 4; i++) cha[i] = i; for (int i = 3; i > 1; i--) { int j = Random.Range(1, i + 1); (cha[i], cha[j]) = (cha[j], cha[i]); } mo = 0; mi = 0; m = NolMom.On(b); eNow = -1; Dari(true); for (int i = 0; i < 2; i++) { var f = bal[i]; f.p = new Vector2(.32f, -.335f + Sd(i) * Kan); f.mat = true; f.u = 1; } mu = Ga; gi = giv = Vector2.zero; yaw = 78; ybC.Put(.01f); dan = "오름"; Kam(0, true); t.cam.Cut(); m.Jja(Mom_, Son_, .22f); Mal(9, "살살 올라와."); yield return Gida(.35f); yield return Ollaga(-1, .34f);
        if (Sibeom.Cheoeum("등")) card = Sibeom.Pyeo(t.talk, "등", "마우스로 몸 기울이기", "아픈 데서 꾹", Gil, 3.4f, true); dan = "등"; Sae();
        while (!quit)
        {
            yield return null; if (tt_ > 1.5f && (Pad.Use || Pad.Back)) { quit = true; break; } Hana(dt, true); Jaechae(dt); Alryeo(dt); if (Far >= 1) { yield return Tteoreo(); continue; }
            if ((done >= Da + kkaem || tt_ + falls * 2 > til) && siwon <= .5f && !gut) { yield return Jam(); if (quit || naer >= 2) break; }
        }
        yield return Kkeut();
    }
    IEnumerator Kkeut()
    {
        dan = "끝"; card?.Chiwo(); card = null; kkeong.Stop(); got = Mathf.Clamp(done, 0, Da); last = $"등 밟기 {done}군데, 떨어짐 {falls}, 딴 데 {ttan}, 깸 {kkaem}, 뚜둑 {pops}, 이어서 {best}, {tt_:0.0}초 솜씨 {hard:0.00}"; Debug.Log("[이야기] " + last); if (!quit) hard = Mathf.Clamp(hard + (falls == 0 && kkaem == 0 && done >= Da ? .13f : falls < 2 ? .03f : -.10f), .05f, .95f);
        if (quit)
        {
            float sd = naer > 0 ? naeS : -1; for (int k = 0; k < 2; k++) { int i = (sd < 0) == (k == 0) ? 1 : 0; if (bal[i].mat) continue; Ddi(i, new Vector2(Ga.x, sd * (k == 0 ? .335f : .232f)), true, .26f, .05f); float y0 = mu.y; for (float a = 0; a < .26f; a += dt) { mu.y = Mathf.Lerp(y0, sd * (k == 0 ? .20f : .283f), a / .26f); BalTick(dt); GiSet(); yield return null; } BalTick(1); } mu = Ga; GiSet();
        }
        else yield return Gida(.7f);
        on = false; mo = 0; m.Off(); t.talk.Hint(); t.talk.pinned = null; Eol(jam > .5f ? 1 : 0, 0); Shader.SetGlobalFloat("_EolN", 0); Time.timeScale = 1; var p = T.position; p.y = 0; T.SetPositionAndRotation(p, Quaternion.Euler(0, Vector3.Dot(p - O, Rt) > 0 ? 0 : 180, 0)); if (!quit && got > 0 && (!story || donT)) yield return Don(); if (quit || naer < 2) { ko.Stop(); jam = 0; } Unshot(); Dari(false); dan = "";
    }
    // 혼자 할 때. 잠결에 베개 옆에 동전을 내놓음. 하루에 한 번. donT는 시험 때 이야기에서도 여기까지 보기
    static string paid = ""; public static bool donT; static string Han(int w) => new[] { "", "백", "이백", "삼백", "사백", "오백" }[w / 100];
    IEnumerator Don()
    {
        if (paid == Day || !Purse.memo && PlayerPrefs.GetString("아빠용돈", "") == Day) yield break; int won = Mathf.Min(5, got) * 100; paid = Day; if (!Purse.memo) PlayerPrefs.SetString("아빠용돈", Day); float sd = Vector3.Dot(T.position - O, Rt) > 0 ? 1 : -1; var c = O + Ax * 1.02f + Rt * (.30f * sd); c.y = .02f; StartCoroutine(DonKam()); yield return t.Go(c - Ax * .10f + Rt * (.34f * sd), sd > 0 ? 0 : 180); t.talk.Tell(head.t, $"음… {Han(won)} 원… 가져가…", false, true); malT = 1.2f; yield return W(.6f); var coin = Lump(new Color32(206, 208, 206, 255), new Vector3(.026f, .0015f, .026f), true, .9f); coin.position = c; Snd("tin", .35f, 1.3f); me.Go(Acting.Squat, 3.4f); me.See(c); yield return Hand(c + Vector3.up * .02f, .4f); coin.SetParent(b.palm, true); Snd("ting", .4f); yield return W(.12f); me.Go(Acting.Stand, 3); yield return Drop(.3f); Destroy(coin.gameObject); Purse.Money(won); me.Off(); Say(won >= 300 ? "앗싸." : "애걔.");
    }

    IEnumerator DonKam() { var p = kp; var l = kl; float f = kf; for (float a = 0; t.cam.shooting && dan == "끝"; a += dt) { _ = Sonnol.Gan; float k = S(a / .7f); var q = Vector3.Lerp(p, new Vector3(2.12f, 1.02f, -.62f), k); t.cam.shot = new Pose(q, Quaternion.LookRotation(Vector3.Lerp(l, new Vector3(.62f, .46f, -1.40f), k) - q)); t.cam.shotFov = Mathf.Lerp(f, 54, k); yield return null; } }

    // ── 소리 ──
    static readonly float[,] Mo = { { 340, 1250, 2350 }, { 560, 980, 2450 }, { 730, 1160, 2480 } };      // 으, 어, 아
    static AudioClip Mok(string n, float sec, System.Func<float, float> f0, System.Func<float, float> mo, System.Func<float, float> env, float sum, float se_, bool dol = false)
    {
        var y1 = new double[3]; var y2 = new double[3]; float ph = 0, lp = 0; bool bon = false; float One(float t, System.Random r)
        {
            float u = t / sec; ph += f0(u) * (1 + .010f * Mathf.Sin(t * 31.4159f)) / 32000f; float g = Mathf.Repeat(ph, 1), src = (g < .46f ? Mathf.Sin(g / .46f * Mathf.PI) : 0) - .293f + ((float)r.NextDouble() * 2 - 1) * sum; lp += (src - lp) * .45f; float q = Mathf.Clamp(mo(u), 0, 1.999f), y = 0; int a = (int)q; q -= a; for (int i = 0; i < 3; i++) { float f = Mathf.Lerp(Mo[a, i], Mo[a + 1, i], q), bw = 80 + 45 * i; double e = System.Math.Exp(-System.Math.PI * bw / 32000), c = 2 * e * System.Math.Cos(6.283185307 * f / 32000), z = lp * (1 - e) + c * y1[i] - e * e * y2[i]; y2[i] = y1[i]; y1[i] = z; y += (float)z * (i == 0 ? 7 : i == 1 ? 5 : 3); } return y;
        }
        return Sfx.New("아빠 " + n, sec, (t, r) => { if (!bon) { bon = true; if (dol) for (int i = 0; i < 6400; i++) One(0, r); } return (float)System.Math.Tanh(One(t, r) * env(t / sec) * se_) * .9f; });
    }
    static float En(float u, float a, float b_) => Mathf.Clamp01(u / a) * Mathf.Clamp01((1 - u) / b_);
    static AudioClip Kkeung => Mok("끄응", 1, _ => 112, u => .25f + .10f * Mathf.Sin(u * 12.566f), _ => .9f, .03f, .115f, true);
    static AudioClip Eoeo => Mok("어어어", 1.35f, u => 172 - 74 * Mathf.Pow(u, .7f), u => .7f + .5f * Mathf.Sin(Mathf.Min(1, u * 2) * Mathf.PI * .5f), u => En(u, .05f, .5f) * (1 + .16f * Mathf.Sin(u * 40)), .10f, .15f);
    static AudioClip Eok => Mok("윽", .30f, u => 190 - 60 * u, u => .5f, u => En(u, .04f, .5f), .08f, .12f);
    static AudioClip Eum => Mok("으음", .85f, u => 105 + 22 * Mathf.Sin(u * 5), u => .05f, u => En(u, .15f, .4f) * .8f, .03f, .11f);
    static AudioClip Ee => Mok("에에", .95f, u => 128 + 70 * u, u => 1.1f + .5f * u, u => (Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.Min(u * 2, 1) * Mathf.PI)), .6f) + Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.Clamp01(u * 2 - 1) * Mathf.PI)), .5f)) * (.5f + .5f * u), .30f, .20f);
    static AudioClip Chwi => Sfx.New("아빠 에취", .62f, (t, r) => { float x = (float)r.NextDouble() * 2 - 1; c1 += (x - c1) * .55f; float a = t < .09f ? Mathf.Sin(t / .09f * Mathf.PI) : 0, b_ = t > .07f ? Mathf.Exp(-(t - .07f) * 9) * Mathf.Clamp01((t - .07f) * 90) : 0, g = Mathf.Repeat(t * 235, 1); return Mathf.Clamp(a * (g < .4f ? Mathf.Sin(g / .4f * Mathf.PI) : -.25f) * .7f + b_ * ((x - c1) * 1.1f + .35f * Mathf.Sin(t * 900) * Mathf.Exp(-t * 14)), -.95f, .95f); }); static float c1;
    static AudioClip Hi_ => Mok("푸하하", .95f, u => 205 - 50 * u, u => 1.6f, u => Mathf.Pow(Mathf.Max(0, Mathf.Sin(u * 3.1416f * 5)), .7f) * (1 - .5f * u), .14f, .22f);
    // 뼈 소리. 많을수록 뚜두두둑
    static AudioClip Crack(int n) => Sfx.New("뚜둑" + n, .22f + .07f * n, (t, r) => { float s = 0; w1 += ((float)r.NextDouble() - .5f - w1) * .42f; for (int i = 0; i < n + 1; i++) { float q = t - i * .052f - (i % 2) * .013f; if (q <= 0) continue; float f = 880 + 260 * ((i * 7) % 4) / 3f, v = i == n ? 1 : .62f + .1f * (i % 3); s += v * Mathf.Exp(-q * 200) * (Mathf.Sin(6.2832f * f * q) * .7f + w1 * 1.7f) + v * .42f * Mathf.Exp(-q * 62) * Mathf.Sin(6.2832f * 170 * q); } return Mathf.Clamp(s * .75f, -.95f, .95f); }); static float w1;
    // 코골이. 들이쉴 때 드르렁, 내쉴 때 푸우
    static AudioClip Kko => Sfx.New("아빠 코골이", 3.0f, (t, r) => { float x = (float)r.NextDouble() * 2 - 1; k1 += (x - k1) * .16f; k2 += (k1 - k2) * .05f; float a = t < 1.45f ? Mathf.Pow(Mathf.Sin(Mathf.Clamp01(t / 1.45f) * Mathf.PI), .8f) * (.35f + .65f * t / 1.45f) : 0, k = Mathf.Repeat(t * (31 - 5 * t), 1), b_ = t > 1.75f ? Mathf.Sin(Mathf.Clamp01((t - 1.75f) / 1.2f) * Mathf.PI) : 0; return Mathf.Clamp(a * ((1 - k) * (1 - k) * (.62f * Mathf.Sin(k * 34) + .30f * Mathf.Sin(k * 61)) + (k1 - k2) * 1.1f) + b_ * k1 * .55f * (.6f + .4f * Mathf.Sin(t * 88)), -.9f, .9f); }); static float k1, k2;

    // ── 시험 손 ── 조금 늦게 보고 조금 틀림. 솜씨 1이면 거의 안 흔들림. 물건을 다 만져 보는 시험에는 손이 안 붙으니 Hana가 바로 부름
    Vector2 seG, seV, err; float nxT, erT, nulR; bool nul_; int siF = -9;
    public void Siheom(float skill, float t, ref Vector2 mv, ref bool press) { siF = Time.frameCount; Siheom_(skill, t, ref mv, ref press); }
    void Siheom_(float skill, float t, ref Vector2 mv, ref bool press)
    {
        if (dan != "등" && dan != "잠") { nul_ = false; return; } float d_ = Mathf.Max(.002f, dt), lag = Mathf.Lerp(.38f, .06f, skill); seG = Vector2.Lerp(seG, gi, 1 - Mathf.Exp(-d_ / lag)); seV = Vector2.Lerp(seV, giv, 1 - Mathf.Exp(-d_ / lag)); Vector2 go;
        if (mak == 1 || mak == 2 && dan == "잠" && kkaem == 0) { if ((nxT -= d_) < 0) { nxT = R(.10f, .35f); err = Random.insideUnitCircle * 1.6f; nul_ = Random.value < .6f; } press = nul_; mv = Dwi(err * d_) * 1080; return; }
        if ((erT -= d_) < 0) { erT = R(.5f, 1.1f); err = new Vector2(R(-1, 1), R(-1, 1)) * Mathf.Lerp(.040f, .006f, skill); }
        if (dan == "잠") { float sd = naer > 0 ? naeS : mu.y < 0 ? -1 : 1; go = new Vector2(-seG.x * 3, sd * Mathf.Lerp(.27f, .17f, skill)); mv = Dwi(go * d_) * 1080; return; }
        if (t < Mathf.Lerp(.9f, .3f, skill)) return; if (mot) nul_ = false; if (kk > .2f || nul_) { go = -(seG * Mathf.Lerp(.6f, 6, skill) + seV * Mathf.Lerp(0, .7f, skill)) + err * 1.6f; press = nul_; } else if (tells == 0 || stay < Mathf.Lerp(1.5f, .6f, skill) || jaeT >= 0) go = -seG * 4; else { var to = spot + err * (tells > 1 || garT > 0 ? 1 : 1.8f) - mu; go = Vector2.ClampMagnitude(to * 5, Mathf.Lerp(.20f, .42f, skill)); if (Far > .5f) go = -seG * 6; if (Meol(Ga) < .8f && Far < .34f && siwon < 1.2f && tells > 0) { if ((nulR -= d_) < 0) { nul_ = true; press = true; } } else nulR = Mathf.Lerp(.45f, .12f, skill) * R(.7f, 1.3f); } mv = Dwi(go * d_) * 1080;
    }
}
