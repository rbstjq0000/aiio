using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// 4학년 3반 교실에 있는 추억 물건. 자리는 blender/gyo.py 좌표
public static class ChGyo
{
    public static void Lay(Toucher t)
    {
        Ch.Put<Punggeum>("풍금 치기", Ch.V(3.20f, 1.05f), Ch.V(2.80f, 1.05f), .55f, .95f);
        Ch.Put<Chilpan>("칠판에 낙서", Ch.V(-1.15f, 4.16f), Ch.V(-1.25f, 3.45f), .60f, 1.25f);
        Ch.Put<Tteol>("지우개 털기", Ch.V(-3.50f, 1.58f), Ch.V(-3.10f, 1.58f), .55f, .95f);
        Ch.Put<Uyu>("우유 마시기", Ch.V(3.36f, -1.72f), Ch.V(2.94f, -1.72f), .60f, .30f);
        Ch.Put<Kkadak>("의자 까딱하기", Ch.V(.33f, -2.36f), Ch.V(.86f, -2.44f), .50f, .55f);
        Ch.Put<Seonsaeng>("선생님 컴퓨터", Ch.V(1.97f, 2.70f), Ch.V(1.34f, 2.02f), .58f, 1.10f);
        Ch.Put<Maru>("마루 미끄럼", Ch.V(1.02f, -2.70f), Ch.V(1.02f, -3.42f), .50f, .35f);
    }
}

// ── 풍금 ── 발판을 밟아 바람을 넣어야 소리가 남. 안 밟으면 소리가 점점 죽음. 노래는 지은이 없거나 오래된 것만
public class Punggeum : Ch
{
    public override float Far(Vector3 who) => base.Far(who) * .5f - .1f;      // 바로 옆 책상 오목보다 먼저 잡히게
    static readonly Key[] White_ = { Key.A, Key.S, Key.D, Key.F, Key.G, Key.H, Key.J, Key.K, Key.L, Key.Semicolon }, Black_ = { Key.W, Key.E, Key.None, Key.T, Key.Y, Key.U, Key.None, Key.O, Key.P, Key.None }; const int C4 = 14;
    // 숫자는 도부터 센 반음. 20 넘게 묶은 것은 두 건반을 같이(앞 * 100 + 뒤)
    static readonly (string n, int[] v)[] Song = { ("비행기", new[] { 4, 2, 0, 2, 4, 4, 4, 2, 2, 2, 4, 4, 4, 4, 2, 0, 2, 4, 4, 4, 2, 2, 4, 2, 0 }), ("나비야", new[] { 7, 4, 4, 5, 2, 2, 0, 2, 4, 5, 7, 7, 7, 7, 4, 4, 4, 5, 2, 2, 0, 4, 7, 7, 4, 4, 4 }), ("작은 별", new[] { 0, 0, 7, 7, 9, 9, 7, 5, 5, 4, 4, 2, 2, 0 }), ("젓가락 행진곡", new[] { 507, 507, 507, 507, 507, 507, 407, 407, 407, 407, 407, 407, 211, 211, 211, 211, 209, 211, 12, 12, 12 }), ("엘리제", new[] { 16, 15, 16, 15, 16, 11, 14, 12, 9 }) };
    Transform org, dot, dot2; readonly Transform[] wh = new Transform[37], bl = new Transform[37], ped = new Transform[2]; readonly AudioSource[] voice = new AudioSource[17]; readonly float[] vol = new float[17], hold = new float[17]; static AudioClip reed; AudioSource wind;
    static float Scale(int i) => 12 * (i / 7) + new[] { 0, 2, 4, 5, 7, 9, 11 }[i % 7];

    void Start()
    {
        org = new GameObject("건반").transform; org.SetPositionAndRotation(V(3.38f, 1.05f), Quaternion.Euler(0, 90, 0)); org.SetParent(transform, true); Transform Box(string n, Vector3 p, Vector3 s, Color32 c, float sm) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Destroy(q.GetComponent<Collider>()); q.name = n; q.SetParent(org, false); q.localPosition = p; q.localScale = s; q.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(c, sm); return q; }
        for (int i = 0; i < 37; i++) { wh[i] = Box("흰", new Vector3(.43f - .0235f * i, .7985f, .216f), new Vector3(.0218f, .018f, .150f), new Color32(236, 231, 214, 255), .55f); if (i < 36 && i % 7 != 2 && i % 7 != 6) bl[i] = Box("검은", new Vector3(.418f - .0235f * i, .812f, .186f), new Vector3(.0124f, .016f, .091f), new Color32(24, 22, 20, 255), .6f); }
        for (int k = 0; k < 2; k++) ped[k] = Box("발판", new Vector3((k == 0 ? -1 : 1) * .12f, .115f, .245f), new Vector3(.165f, .02f, .205f), new Color32(40, 34, 30, 255), .25f);
        // 긴 의자
        var w = new Color32(104, 60, 34, 255); Box("의자", new Vector3(0, .425f, .60f), new Vector3(.62f, .030f, .28f), w, .5f); foreach (int a in new[] { -1, 1 }) foreach (int c in new[] { -1, 1 }) Box("다리", new Vector3(a * .28f, .205f, .60f + c * .11f), new Vector3(.034f, .41f, .034f), w, .35f); Box("가로대", new Vector3(0, .13f, .60f), new Vector3(.56f, .028f, .024f), w, .35f);
        // 가운데 여덟 칸에 붙여 놓은 도레미 종이
        for (int i = 0; i < 8; i++) { var c = Box("종이", new Vector3(.43f - .0235f * (C4 + i), .8080f, .262f), new Vector3(.017f, .0010f, .026f), new Color32(255, 246, 206, 255), .1f); c.SetParent(wh[C4 + i], true); var x = new GameObject("글씨").AddComponent<TMPro.TextMeshPro>(); x.font = t0.talk.font; x.text = "도레미파솔라시도"[i].ToString(); x.fontSize = .17f; x.color = i == 0 || i == 7 ? new Color(.78f, .16f, .12f) : new Color(.16f, .22f, .5f); x.alignment = TMPro.TextAlignmentOptions.Center; x.rectTransform.sizeDelta = new Vector2(.05f, .03f); x.transform.SetParent(org, false); x.transform.localPosition = new Vector3(.43f - .0235f * (C4 + i), .8090f, .262f); x.transform.localRotation = Quaternion.LookRotation(Vector3.down, Vector3.back); x.transform.SetParent(wh[C4 + i], true); }
        dot = Lump(new Color32(240, 60, 60, 255), new Vector3(.013f, .003f, .013f), false, .5f, org); dot2 = Lump(new Color32(240, 60, 60, 255), new Vector3(.013f, .003f, .013f), false, .5f, org); dot.gameObject.SetActive(false); dot2.gameObject.SetActive(false);
        Quaternion Q() => Quaternion.identity; _ = Q();
    }
    static Toucher t0 => Chueok.boy;
    static Transform KeyOf(int n, Transform[] wh, Transform[] bl) { for (int i = 0; i < 24; i++) { if (Scale(i) == n) return wh[C4 + i]; if (bl[C4 + i] && Scale(i) + 1 == n) return bl[C4 + i]; } return null; }
    void Tune_() { if (voice[0]) return; reed = Sfx.New("풍금", 1, (x, r) => { float a = Mathf.Repeat(262 * x, 1), c = Mathf.Repeat(263 * x, 1), s = 0; for (int k = 1; k < 9; k++) s += (Mathf.Sin(6.2832f * k * a) + .7f * Mathf.Sin(6.2832f * k * c)) * new[] { 0, 1, .52f, .62f, .30f, .26f, .12f, .14f, .06f }[k]; return s * .20f; }); for (int i = 0; i < 17; i++) { voice[i] = Loop(reed); voice[i].pitch = Mathf.Pow(2, i / 12f); voice[i].priority = 60; } wind = Loop(Sfx.New("풍금 바람", 1.1f, (x, r) => { n1 += (Rnd(r) - n1) * .10f; return n1 * .7f; })); }
    static float n1;

    static readonly Acting.Pose Play_ = new Acting.Pose().Hip(0, 0, 0, 4).Back(6, 0, 0, 6, 0, 0).Head(12).Hand(.09f, .84f, .25f, -.09f, .84f, .25f).Elbow(1.3f, 1.3f, .4f, .4f).Foot(.02f, .10f, .24f, -.02f, .10f, .24f).Tip(-14, -14);
    protected override IEnumerator Do()
    {
        Tune_(); var seat = org.TransformPoint(0, .44f, .56f); var look = Quaternion.LookRotation(-org.forward); Vector3 a = T.position; var ra = T.rotation; me.Go(Play_, 3); Momjit.Poke(me); Momjit.Poke(me, 1); yield return Over(.45f, u => { T.SetPositionAndRotation(Vector3.Lerp(a, seat - Vector3.up * (H - .095f), Ease(u)), Quaternion.Slerp(ra, look, u)); }); Snd("teok", .2f, .8f); foreach (var q in voice) { q.volume = 0; q.Play(); } wind.volume = 0; wind.Play();
        var aim = org.TransformPoint(.03f, .87f, .32f); var eye = org.TransformPoint(-.74f, 1.36f, .27f); t.cam.shot = new Pose(eye, Quaternion.LookRotation(aim - eye)); t.cam.shotFov = 36; t.cam.shooting = true; t.talk.low = true;
        int song = 0, at = 0, miss = 0, foot = 0, played = 0, late = -1; float air = 0, s = 0, idle = 0, sway = 0; var step = new float[2]; bool told = false, elise = false; sonik = false; Hint(song); var down = new bool[17]; var press = new List<int>(); Vector3 rh = org.TransformPoint(.0f, .845f, .25f), lh = org.TransformPoint(.16f, .845f, .25f), rt = rh, lt = lh; int rb = 0, chord = -1; float wait = 0;
        while (true)
        {
            yield return null; s += dt; idle += dt; press.Clear(); var kb = Pad.Kb; if (Pad.Back || Robot && s > 17) break;
            // 발판. 누를 때마다 발을 바꿔 가며 밟음
            bool pump = kb != null && kb.spaceKey.wasPressedThisFrame || Pad.Gm != null && Pad.Gm.rightTrigger.wasPressedThisFrame || Robot && s % .62f < dt; if (pump) { foot ^= 1; step[foot] = 1; air = Mathf.Min(1, air + .34f); Snd("sabak", .16f, .6f); } int on = 0;
            for (int i = 0; i < 17; i++)
            {
                bool k = false; int wi = -1; for (int q = 0; q < 10; q++) { if (Scale(q) == i) { k = kb != null && kb[White_[q]].isPressed; wi = q; } else if (Black_[q] != Key.None && Scale(q) + 1 == i) k = kb != null && kb[Black_[q]].isPressed; } if (Robot && s > 1) { var v = Song[song].v; int now = v[at]; k = (s % .42f < .26f) && (now == i || now > 99 && (now / 100 == i || now % 100 == i)); }
                if (k && !down[i]) press.Add(i); down[i] = k; hold[i] = Mathf.MoveTowards(hold[i], k ? 1 : 0, dt * 16); if (k) on++; vol[i] = Mathf.Lerp(vol[i], k ? Mathf.Clamp01(air * 2.4f) : 0, 1 - Mathf.Exp(-(k ? 22 : 13) * dt)); voice[i].volume = vol[i] * .34f; voice[i].pitch = Mathf.Pow(2, i / 12f) * (1 - .035f * Mathf.Clamp01(1 - air * 5)); var t_ = KeyOf(i, wh, bl); if (t_) { var p = t_.localPosition; p.y = (t_.name == "흰" ? .7985f : .812f) - .0085f * hold[i]; t_.localPosition = p; }
            }
            air = Mathf.Max(0, air - dt * (.05f + .16f * on)); wind.volume = Mathf.Lerp(wind.volume, (step[0] + step[1]) * .16f, dt * 10); for (int k = 0; k < 2; k++) { step[k] = Mathf.MoveTowards(step[k], 0, dt * 2.6f); ped[k].localRotation = Quaternion.Euler(26 - 20 * Mathf.Sin(step[k] * Mathf.PI), 0, 0); }
            if (press.Count > 0 && air < .04f && !told) { told = true; Say("아, 맞다. 발로 밟아야지."); }
            // 노래 따라 치기. 다음 누를 건반에 빨간 점
            foreach (int i in press) { idle = 0; played++; var v = Song[song].v; int now = v[at]; wait = .35f; bool two = now > 99; if (two ? now / 100 == i || now % 100 == i : now == i) { if (two && chord < 0) { chord = i; continue; } if (two && chord == i) continue; chord = -1; at++; if (at == v.Length) { at = 0; if (song == 4 && !elise) { elise = true; Say("여기까지밖에 몰라."); } else if (miss == 0) { Snd("win", .3f); Say("나 피아노 안 배웠는데 다 쳤다!"); } else Say("중간에 좀 이상했는데.", "이거 맞나?"); var pal = FindAnyObjectByType<Hak>(); if (pal && pal.him && Random.value < .6f) StartCoroutine(Hear(pal.him.folk)); miss = 0; if (Robot) { song = song == 0 ? 3 : 4; Hint(song); } } } else { miss++; chord = -1; } }
            if (!sonik && played >= 8) { sonik = true; Hint(song); } var nx = Song[song].v[at]; Dot_(dot, nx > 99 ? nx / 100 : nx); dot2.gameObject.SetActive(nx > 99); if (nx > 99) Dot_(dot2, nx % 100); if (Pad.Undo) { sonik = true; song = (song + 1) % Song.Length; at = miss = 0; chord = -1; Hint(song); Snd("tok", .2f, 1.4f); }
            // 손. 오른손이 치고, 둘을 같이 누르면 왼손도
            int hi = -1, lo = -1; for (int i = 0; i < 17; i++) if (down[i]) { if (lo < 0) lo = i; hi = i; } if (hi >= 0) { rb = hi; rt = Top(hi); late = hi; if (lo != hi) lt = Top(lo); else lt = org.TransformPoint(.18f, .845f, .25f); } else rt = Top(late < 0 ? 4 : late) + Vector3.up * .022f; rh = Vector3.Lerp(rh, rt, 1 - Mathf.Exp(-26 * dt)); lh = Vector3.Lerp(lh, lt, 1 - Mathf.Exp(-20 * dt)); Grab(rh, lh); me.See(rh); me.lookW = .5f; sway = Mathf.Lerp(sway, on > 0 ? Mathf.Sin(s * 2.4f) * 3 : 0, dt * 2); T.rotation = look * Quaternion.Euler(0, 0, sway); foreach (int i in press) me.Kick(12, 14); if (step[foot] > .9f) me.Kick(3, 8);
        }
        foreach (var q in voice) { q.Stop(); q.volume = 0; } wind.Stop(); dot.gameObject.SetActive(false); dot2.gameObject.SetActive(false); for (int i = 0; i < 17; i++) { hold[i] = vol[i] = 0; var k = KeyOf(i, wh, bl); var p = k.localPosition; p.y = k.name == "흰" ? .7985f : .812f; k.localPosition = p; } me.lookW = 0; Unshot(); yield return Drop(.2f); a = T.position; ra = T.rotation; me.Go(Acting.Stand, 3); yield return Over(.4f, u => T.SetPositionAndRotation(Vector3.Lerp(a, stand - Vector3.right * 0, Ease(u)), Quaternion.Slerp(ra, look, u))); me.Off();
    }
    Vector3 Top(int n) { var k = KeyOf(n, wh, bl); return org.TransformPoint(k.localPosition.x, (k.name == "흰" ? .807f : .822f) - .006f * hold[n], k.name == "흰" ? .262f : .232f); }
    void Dot_(Transform d, int n) { d.gameObject.SetActive(true); var k = KeyOf(n, wh, bl); d.localPosition = new Vector3(k.localPosition.x, k.localPosition.y + .0105f, k.name == "흰" ? .284f : .222f); }
    // 안내는 셋까지. 여덟 음쯤 치면 발판 대신 노래 바꾸기가 나옴
    bool sonik; void Hint(int i) { if (sonik) t.talk.Hint("A~K", "건반 누르기", "오른쪽 단추", Song[i].n, "Esc", "그만"); else t.talk.Hint("Space", "발판 밟기", "A~K", "건반 누르기", "Esc", "그만"); }
    IEnumerator Hear(FolkAnim f) { yield return W(.7f); Tell(f, "야, 나도 그거 칠 줄 알아. 나와 봐.", "그거 말고 아는 거 없냐?"); }
}

// ── 칠판 낙서 ── 의자 놓고 올라가서 그림. 마우스가 곧 분필. 그린 건 다시 올 때까지 남아 있음
public class Chilpan : Ch
{
    const int PW = 760, PH = 460; const float SW = .76f, SH = .46f, CX = -1.15f, CZ = 1.262f, Y0 = 4.1605f; static Color32[] px; static readonly Color32[] Col = { new Color32(244, 242, 234, 255), new Color32(246, 222, 96, 255), new Color32(240, 142, 166, 255), new Color32(136, 196, 236, 255) }; static readonly string[] Cn = { "하얀 분필", "노란 분필", "분홍 분필", "파란 분필" }; static float[] grain; static float ink;
    Texture2D tex; Transform chair, stick, er; AudioSource scr; Vector2 pen; bool dirty; int col;
    void Start()
    {
        if (px == null) { px = new Color32[PW * PH]; grain = new float[PW * PH]; for (int i = 0; i < grain.Length; i++) grain[i] = Random.value * .75f + .25f * Mathf.PerlinNoise(i % PW * .31f, i / PW * .31f); }
        tex = new Texture2D(PW, PH, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "낙서"; q.transform.SetParent(transform, true); q.transform.SetPositionAndRotation(V(CX, Y0, CZ), Quaternion.LookRotation(Vector3.back)); q.transform.localScale = new Vector3(SW, SH, 1); var r = q.GetComponent<Renderer>(); r.material = Stuff.One.puffMat; r.material.SetTexture("_BaseMap", tex); r.material.SetColor("_BaseColor", new Color(.80f, .82f, .80f, 1)); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; Put_();
        // 다른 데 있던 의자 하나를 끌어다 놓은 셈
        var c = Chueok.Find("chair"); if (c) { chair = Instantiate(c.gameObject).transform; chair.name = "올라설 의자"; chair.SetParent(null); chair.localScale = c.transform.lossyScale; chair.SetPositionAndRotation(V(-1.25f, 3.86f), Quaternion.Euler(0, 180, 0)); foreach (var m in chair.GetComponentsInChildren<MeshRenderer>()) { m.lightmapIndex = -1; m.gameObject.isStatic = false; } Wall(V(-1.25f, 3.86f, .2f), new Vector3(.34f, .4f, .34f)); }
        stick = Chu("chalk", transform); er = Chu("eras", transform); stick.gameObject.SetActive(false); er.position = V(-.62f, 4.10f, .998f); er.rotation = Quaternion.identity; scr = Loop(Sfx.New("분필", .8f, (x, r2) => { c1 += (Rnd(r2) - c1) * .5f; c2 += (c1 - c2) * .16f; return (c1 - c2) * (.5f + .5f * Mathf.Abs(Sin(37, x))) * .7f; }));
    }
    static float c1, c2; void OnDestroy() { if (tex) Destroy(tex); }
    void Put_() { tex.SetPixels32(px); tex.Apply(true); dirty = false; }
    Vector3 At(Vector2 p, float off = 0) => V(CX + p.x, Y0 - off, CZ + p.y);
    void Dab(Vector2 p, float press, bool rub, float dir)
    {
        float cx = (p.x / SW + .5f) * PW, cy = (p.y / SH + .5f) * PH; int rx = rub ? 58 : 5, ry = rub ? 24 : 5; for (int y = (int)cy - ry; y <= cy + ry; y++) for (int x = (int)cx - rx; x <= cx + rx; x++) { if (x < 0 || y < 0 || x >= PW || y >= PH) continue; int i = y * PW + x; if (rub) { float a = px[i].a; if (a > 0) { float k = grain[i] < .12f ? .93f : .66f; px[i].a = (byte)Mathf.Max(a * k - .6f, 0); dirty = true; } } else { float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / 4.6f; if (d > 1) continue; float a = (grain[i] < press ? 235 : 60) * Mathf.Clamp01((1 - d) * 3); if (a > px[i].a || a > 40 && !Same(px[i], Col[col])) { px[i] = new Color32(Col[col].r, Col[col].g, Col[col].b, (byte)Mathf.Max(a, px[i].a)); dirty = true; } } }
    }
    static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b;

    static readonly Acting.Pose Up_ = new Acting.Pose().Hip(0, -.01f, .02f, 2).Back(-2, 0, 0, -2, 0, 0).Head(-4).Hand(.14f, 1.0f, .22f, -.16f, .60f, .06f).Elbow(1, .8f).Foot(.01f, 0, .01f, -.01f, 0, -.01f).Tip(6, 6);
    protected override IEnumerator Do()
    {
        // 의자에 올라감
        var up = V(-1.25f, 3.90f, .405f); var a = T.position; var look = Quaternion.LookRotation(Vector3.back); me.Go(Dip, 4); yield return W(.16f); me.Go(Up_, 3); Snd("hwik", .3f, 1.3f); yield return Over(.36f, u => { T.position = Vector3.Lerp(a, up, Ease(u)) + Vector3.up * Mathf.Sin(u * Mathf.PI) * .13f; T.rotation = Quaternion.Slerp(T.rotation, look, u); }); Snd("teok", .4f, .7f); me.Kick(1, -.5f);
        var eye = V(-.02f, 2.85f, 1.52f); var aim = V(CX + .02f, 4.16f, CZ + .02f); t.cam.shot = new Pose(eye, Quaternion.LookRotation(aim - eye)); t.cam.shotFov = 29; t.cam.shooting = true; t.talk.low = true; pen = new Vector2(.02f, -.02f); col = 0; stick.gameObject.SetActive(true); Tint(); sonik = false; Hint(); float s = 0, was = 0, drew = 0, wiped = 0, pitch = 1, shift = 0; var old = pen; bool eras = false; scr.volume = 0; scr.Play(); Vector3 hand = me.Palm;
        while (true)
        {
            yield return null; s += dt; var d = Two_(Drag(At(pen), Vector3.forward), V(1, 0), Vector3.up) + Pad.Move * dt * .35f; bool on = Pad.Hit, rub = !Robot && Pad.Dash; if (Robot) { d = Vector2.zero; pen = Doodle(s - .7f, out on, out rub, out col); if (rub != eras || !Same(px[0], px[0])) { } Tint(); } pen += d; pen.x = Mathf.Clamp(pen.x, -SW / 2 + .02f, SW / 2 - .02f); pen.y = Mathf.Clamp(pen.y, -SH / 2 + .02f, SH / 2 - .02f); if (rub != eras) { eras = rub; stick.gameObject.SetActive(!rub); if (rub) { er.SetParent(null); Snd("tok", .2f, 1.2f); } else { er.position = V(-.62f, 4.10f, .998f); er.rotation = Quaternion.identity; } }
            float len = (pen - old).magnitude, v = len / Mathf.Max(dt, .001f); if (on || rub) { int n = Mathf.Max(1, Mathf.CeilToInt(len / (rub ? .012f : .0022f))); for (int i = 1; i <= n; i++) if (len > 1e-5f || !rub) Dab(Vector2.Lerp(old, pen, i / (float)n), Mathf.Clamp(.95f - v * .22f, .52f, .9f), rub, 0); if (rub) wiped += len; else drew += len; if (Random.value < v * dt * 16) Spray(At(pen, .01f) , Vector3.down * .12f, .03f, 1, .010f, .9f, new Color(1, 1, 1, .35f), false); }
            if (!sonik && drew > .8f) { sonik = true; Hint(); } if (dirty) Put_(); pitch = Mathf.Lerp(pitch, .85f + Mathf.Min(1, v * .7f), dt * 12); scr.pitch = rub ? .55f : pitch; scr.volume = Mathf.Lerp(scr.volume, (on || rub) ? Mathf.Min(.5f, v * (rub ? .35f : .8f)) : 0, dt * 22); if (on && !rub && v > 1.7f && s - was > 7 && Random.value < dt * 2.5f) { was = s; Snd(Sfx.New("끼익", .30f, (x, r) => Sin(2900 + 420 * Mathf.Sin(x * 23), x) * .26f * Mathf.Sin(Mathf.Clamp01(x / .30f) * Mathf.PI)), .5f); me.Kick(12, -120); me.Kick(1, .3f); Say("으으, 소름 돋아.", "으, 이 시려."); }
            shift = Mathf.Lerp(shift, Mathf.Clamp(pen.x * .42f, -.10f, .10f), 1 - Mathf.Exp(-7 * dt)); T.position = up + Vector3.left * shift; Momjit.Nip(me, 0, !rub); if (rub) { Kkida.Mil(me, 0); Kkida.Jwi(me, 0, .30f); } var tip = At(pen, on ? .001f : .022f); var sd = (Vector3.forward * .72f + Vector3.down * .50f + T.right * .34f).normalized; hand = Vector3.Lerp(hand, rub ? At(pen, .060f) + Vector3.down * .034f + T.right * .036f : tip + sd * .040f, 1 - Mathf.Exp(-40 * dt)); me.reach = hand; me.reachW = Mathf.Min(1, s * 4); me.See(At(pen)); me.lookW = .7f; old = pen;
            if (rub) { er.SetPositionAndRotation(At(pen, .002f), Quaternion.LookRotation(Vector3.up, Vector3.forward)); } else { stick.position = tip; stick.rotation = Quaternion.FromToRotation(Vector3.up, sd); if (on) Kkida.Makdae(me, 0, stick, tip, sd, 0); else Kkida.Butim(me, 0, stick, Vector3.up * .040f); }
            if (Pad.Again && !Robot) { col = (col + 1) % 4; Tint(); Hint(); Snd("tok", .2f, 1.8f); } if (s > .4f && (Pad.Use || Pad.Back) || Robot && s > 15) break;
        }
        scr.Stop(); me.lookW = 0; stick.gameObject.SetActive(false); er.position = V(-.62f, 4.10f, .998f); er.rotation = Quaternion.identity; Unshot(); yield return Drop(.2f); if (wiped > 1.5f && wiped > drew) Say("이거 주번이 하는 건데."); else if (drew > 1.2f) Say("누가 그렸냐고 하면 덕배라고 해야지.", "이거 선생님 오기 전에 지워야 되나."); ink += drew;
        me.Go(Dip, 4); yield return W(.12f); var e = stand; e.y = a.y; var p0 = T.position; Snd("hwik", .3f, 1.1f); yield return Over(.34f, u => T.position = Vector3.Lerp(p0, e, u) + Vector3.up * Mathf.Sin(u * Mathf.PI) * .10f * (1 - u * .4f)); yield return Land(e, .35f); if (drew > 2 && Random.value < .6f) { var pal = FindAnyObjectByType<Hak>(); if (pal && pal.him) Tell(pal.him.folk, "야, 그거 나 그린 거냐?", "나와 봐, 내가 더 잘 그려."); }
    }
    void Tint() { foreach (var r in stick.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = Stuff.One.Plain(Col[col], .1f); } bool sonik; void Hint() => t.talk.Hint(sonik ? "오른쪽 단추" : "왼쪽 단추", sonik ? "지우기" : "그리기", "Q", Cn[(col + 1) % 4], "E", "그만");      // 좀 그리고 나면 지우기로 바뀜
    // 시험할 때 그리는 것. 웃는 얼굴이랑 해, 끝에 조금 지움
    static Vector2 Doodle(float s, out bool on, out bool rub, out int col)
    {
        on = rub = false; col = 0; if (s < 0) return new Vector2(-.05f, .10f); Vector2 C(float x, float y, float r, float a) => new Vector2(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r * 1.05f); if (s < 3) { on = true; return C(-.05f, .01f, .13f, s / 3 * 6.5f); } if (s < 4) { on = s < 3.4f || s > 3.6f; float k = s < 3.5f ? 0 : 1; return new Vector2(-.10f + k * .10f, .055f - Mathf.Repeat(s, .5f) * .05f); } if (s < 5.5f) { on = s > 4.2f; return C(-.05f, .01f, .075f, 3.5f + Mathf.Clamp01((s - 4.2f) / 1.2f) * 2.3f); } if (s < 8) { col = 1; on = s > 5.7f; return C(.22f, .12f, .055f, (s - 5.7f) / 2.2f * 6.6f); }
        if (s < 10.5f) { col = 1; int k = (int)((s - 8) / .31f); float f = Mathf.Repeat(s - 8, .31f) / .31f; on = f > .25f; return C(.22f, .12f, .07f + f * .035f, k * .8f); } rub = true; float g = (s - 10.5f) / 3.5f; return new Vector2(-.16f + g * .22f, .10f - .09f * Mathf.PingPong(g * 6, 1) - .05f);
    }
}

// ── 칠판지우개 털기 ── 창가에서 두 개를 맞부딪침. 마우스 오른쪽이 벌리기, 왼쪽이 치기. 바람이 안으로 불 때 치면 뒤집어씀
public class Tteol : Ch
{
    readonly Transform[] er = new Transform[2]; Vector3 F => Vector3.right;
    void Start() { for (int i = 0; i < 2; i++) { er[i] = Chu("eras", transform); er[i].position = V(-3.50f, 1.50f + i * .15f, .796f); er[i].rotation = Quaternion.Euler(0, 90 + i * 9, 0); } }
    static readonly Acting.Pose Hold_ = new Acting.Pose().Hip(0, -.02f, 0, 5).Back(3, 0, 0, 3, 0, 0).Head(-2).Hand(.12f, .88f, .28f, -.12f, .88f, .28f).Elbow(1.2f, 1.2f, .5f, .5f).Foot(.03f, 0, .02f, -.03f, 0, -.02f).Tip(0, 0, 8, -8);
    protected override IEnumerator Do()
    {
        // 창밖 바람은 블렌더 -x, 유니티로는 오른쪽(+x)이 밖
        T.rotation = Quaternion.LookRotation(F); me.Go(Hold_, 3); yield return Hand(er[0].position + Vector3.up * .02f, .3f); Snd("sabak", .25f, 1.2f); var hp = T.position; var c = hp + F * .265f + Vector3.up * .85f; float gap = .16f, s = 0, v = 0, left = 1, wind = 1, turn = 2.2f, cough = 0, face = 0, whack = 0; bool shut = false; int hits = 0, bad = 0; var right = Vector3.Cross(Vector3.up, F); Vector3 p0 = er[0].position, p1 = er[1].position; var q0 = er[0].rotation; var q1 = er[1].rotation;
        void Jwil() { Kkida.Bada(me, 0, Vector3.left); Kkida.Bada(me, 1, Vector3.right); Kkida.Jwi(me, 0, .5f); Kkida.Jwi(me, 1, .5f); }
        void Set(float w) { for (int i = 0; i < 2; i++) { int k = i == 0 ? 1 : -1; var q = Quaternion.LookRotation(F, right * k) * Quaternion.Euler(0, 90, 0); var p = c + right * k * (gap / 2 + .001f); er[i].SetPositionAndRotation(Vector3.Lerp(i == 0 ? p0 : p1, p - right * k * -.0f, w), Quaternion.Slerp(i == 0 ? q0 : q1, q, w)); } Jwil(); var na = F * -.054f + Vector3.down * .034f; me.reach = er[0].position + (right * .058f + na) * w + Vector3.up * .02f * (1 - w); me.reach2 = er[1].position + (right * -.058f + na) * w + Vector3.up * .02f * (1 - w); me.reachW = 1; me.reachW2 = Mathf.Max(me.reachW2, w); }
        yield return Over(.4f, u => Set(Ease(u))); var eye = hp - F * .30f + right * 1.25f + Vector3.up * 1.22f; var aim = hp + F * .42f + Vector3.up * .90f; if (Physics.Linecast(hp + Vector3.up, eye, ~(1 << 2), QueryTriggerInteraction.Ignore)) eye = hp - F * .30f - right * 1.25f + Vector3.up * 1.22f; t.cam.shot = new Pose(eye, Quaternion.LookRotation(aim - eye)); t.cam.shotFov = 36; t.cam.shooting = true; t.talk.low = true; t.talk.Hint("마우스 좌우", "부딪치기", "E", "그만"); Goal("지우개", "초", 16, 11, 8); float side = Mathf.Sign(Vector3.Dot(t.cam.shot.rotation * Vector3.right, right)), clock = 0; bool began = false;
        while (true)
        {
            yield return null; s += dt; if (began) clock += dt; if ((turn -= dt) < 0) { wind = -wind; turn = wind > 0 ? R(2.0f, 3.4f) : R(.9f, 1.5f); if (wind < 0) Snd("hwik", .22f, .55f); } float was = gap; if (cough > 0) { cough -= dt; gap = Mathf.Lerp(gap, .10f, dt * 6); } else if (Robot) gap = Mathf.Max(0, Mathf.Lerp(.24f, -.03f, Mathf.PingPong(s * (wind > 0 ? 5.2f : 2f), 1))); else gap = Mathf.Clamp(gap + Vector2.Dot(Pad.Stroke(), Vector2.right) * 2.2f + (Pad.Move.x - (Pad.Fire ? 1 : 0)) * dt * 1.7f, 0, .26f); v = (was - gap) / Mathf.Max(dt, .001f); 
            if (gap <= .001f && !shut) { shut = true; began = true; hits++; float k = Mathf.Clamp01(v / 1.9f), out_ = left * (.03f + .17f * k * k); left -= out_; whack = 1; Snd(Sfx.New("지우개 탁", .13f, (x, r) => { e1 += (Rnd(r) - e1) * .34f; return (e1 * 1.2f + Sin(128 - 180 * x, x) * .7f) * Mathf.Exp(-x * 42); }), .3f + .7f * k, R(.93f, 1.08f)); me.Kick(12, 20 * k); int n = (int)(12 + 300 * out_); var dir = wind > 0 ? F * .85f + Vector3.up * .16f : -F * .55f + Vector3.up * .20f; Spray(c + Vector3.up * .02f, dir * (.6f + .5f * k), .30f + .30f * k, n, .13f, 1.7f, new Color(.90f, .885f, .85f, .34f), false); Spray(c, dir * .3f, .55f * k, n / 2, .016f, .9f, new Color(.95f, .94f, .90f, .8f), false); if (wind < 0) { face += out_ * 6; if (face > .5f) { face = 0; bad++; cough = 1.3f; me.Kick(12, 200); me.Kick(6, 120); Snd(Sfx.New("콜록", .22f, (x, r) => { e2 += (Rnd(r) - e2) * .22f; return e2 * 2.4f * Mathf.Exp(-x * 17) + Sin(300 - 400 * x, x) * .3f * Mathf.Exp(-x * 20); }), .8f); Say("콜록, 콜록!", "으, 눈에 들어갔어.", "바람 왜 이쪽으로 와."); StartCoroutine(Hack()); } } } if (gap > .03f) shut = false;
            whack = Mathf.MoveTowards(whack, 0, dt * 9); c = hp + F * (.265f + .01f * whack) + Vector3.up * (.85f + .004f * Mathf.Sin(s * 3)); Set(1); if (Random.value < dt * 5) Spray(c + right * R(-.6f, .6f) + F * (wind > 0 ? .1f : .7f) + Vector3.up * R(-.1f, .4f), F * wind * 1.1f, .08f, 1, .010f, 1.1f, new Color(1, 1, 1, .5f), false);
            if (left < .06f) { me.reachW2 = 1; t.MeHan("내 머리가 더 하얀데."); yield return Over(1.0f, u => Set(1)); if (!Beat("지우개", Mathf.Round(clock * 10) / 10, true, "초", 16, 11, 8)) { } break; } if (s > .5f && (Pad.Use || Pad.Back) || Robot && s > 20) break;
        }
        yield return Over(.3f, u => Set(1)); Vector3 a0 = er[0].position, a1 = er[1].position; var b0 = er[0].rotation; var b1 = er[1].rotation; var h0 = me.reach - a0; var h1 = me.reach2 - a1; yield return Over(.4f, u => { er[0].SetPositionAndRotation(Vector3.Lerp(a0, p0, Ease(u)), Quaternion.Slerp(b0, q0, u)); er[1].SetPositionAndRotation(Vector3.Lerp(a1, p1, Ease(u)), Quaternion.Slerp(b1, q1, u)); if (u < .8f) Jwil(); me.reach = er[0].position + Vector3.Lerp(h0, Vector3.up * .02f, u); me.reach2 = er[1].position + Vector3.Lerp(h1, Vector3.up * .02f, u); }); Unshot(); yield return Drop(.25f); me.Go(Acting.Stand, 3); yield return W(.15f); me.Off();
    }
    static float e1, e2; IEnumerator Hack() { for (int i = 0; i < 3; i++) { yield return W(.26f); me.Kick(6, 90); me.Kick(12, 130); Snd(Sfx.Clip("tok"), 0); } }
}

// ── 급식 우유 ── 흰 우유는 먹기 싫어서 초코 가루를 타 먹음. 덜 흔들면 가루가 씹힘
public class Uyu : Ch
{
    static int left = 11; readonly List<Transform> box = new List<Transform>(); Vector3 C => transform.position;
    void Start()
    {
        // 초록 플라스틱 우유 상자
        var root = new GameObject("우유 상자").transform; root.SetPositionAndRotation(C, Quaternion.Euler(0, 90, 0)); var g = new Color32(36, 128, 82, 255); void B(Vector3 p, Vector3 s_) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(q.GetComponent<Collider>()); q.transform.SetParent(root, false); q.transform.localPosition = p; q.transform.localScale = s_; q.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(g, .5f); }
        B(new Vector3(0, .008f, 0), new Vector3(.36f, .012f, .27f)); foreach (int k in new[] { -1, 1 }) { foreach (float y in new[] { .022f, .078f, .134f }) { B(new Vector3(0, y, k * .135f), new Vector3(.372f, y == .134f ? .022f : .016f, .010f)); B(new Vector3(k * .181f, y, 0), new Vector3(.010f, y == .134f ? .022f : .016f, .272f)); } for (int i = 0; i < 9; i++) B(new Vector3(-.16f + i * .04f, .074f, k * .135f), new Vector3(.007f, .12f, .008f)); for (int i = 0; i < 6; i++) B(new Vector3(k * .181f, .074f, -.10f + i * .04f), new Vector3(.008f, .12f, .007f)); }
        for (int i = 0; i < Mathf.Max(left, 0); i++) { var m = Chu("milk", root); m.localPosition = new Vector3(-.132f + i % 5 * .066f, .015f, -.082f + i / 5 * .074f); m.localRotation = Quaternion.Euler(0, R(-6, 6) + (i % 3 == 0 ? 90 : 0), 0); box.Add(m); } Wall(C + Vector3.up * .08f, new Vector3(.28f, .16f, .38f));
    }
    static readonly Acting.Pose Mix_ = new Acting.Pose().Hip(0, -.02f, 0, 2).Back(2, 0, 0, 3, 0, 0).Head(12).Hand(.10f, .80f, .24f, -.10f, .80f, .24f).Elbow(1.3f, 1.3f, .4f, .4f).Foot(.03f, 0, .02f, -.03f, 0, -.02f).Tip(0, 0, 10, -10);
    static readonly Acting.Pose Gulp = new Acting.Pose().Hip(0, -.01f, .02f, -3).Back(-6, 0, 0, -6, 0, 0).Head(-26).Hand(.10f, .80f, .24f, -.10f, .80f, .24f).Elbow(1.3f, 1.3f, .4f, .4f).Foot(.03f, 0, .02f, -.03f, 0, -.02f).Tip(0, 0, 10, -10);
    protected override IEnumerator Do()
    {
        if (box.Count == 0) { Say("누가 두 개 먹었지?"); yield return W(.8f); yield break; } var m = box[box.Count - 1]; box.RemoveAt(box.Count - 1); left--; yield return Squat_(m.position, .34f); yield return Hand(m.position + Vector3.up * .07f, .4f); Snd("sabak", .3f, 1.4f); m.SetParent(null, true); var a = m.position; var ra = m.rotation;
        // 일어서면서 옆으로 돌아섬. 손이랑 얼굴이 같이 보이게
        me.Go(Mix_, 2.6f); var y0 = T.eulerAngles.y; Vector3 L(float x, float y, float z) => T.TransformPoint(new Vector3(x, y, z)); var bk = T.position - T.forward * .12f; var p00 = T.position; yield return Over(.55f, u => { T.rotation = Quaternion.Euler(0, y0 + 74 * Ease(u), 0); T.position = Vector3.Lerp(p00, bk, u); m.position = Vector3.Lerp(a, L(.02f, .76f, .23f), Ease(u)); m.rotation = Quaternion.Slerp(ra, T.rotation, u); me.reach = m.position + Vector3.up * .055f + T.right * .038f; });
        var at = L(0, .90f, .16f); var eye = at + T.forward * 1.00f + T.right * .62f + Vector3.up * .26f; if (Physics.Linecast(at, eye, ~(1 << 2), QueryTriggerInteraction.Ignore)) eye = at + T.forward * 1.00f - T.right * .62f + Vector3.up * .26f; t.cam.shot = new Pose(eye, Quaternion.LookRotation(at - eye)); t.cam.shotFov = 32; t.cam.shooting = true; t.talk.low = true; Vector3 hold = new Vector3(.02f, .76f, .23f); Vector3 Yeop(float k, float h) => m.position + m.up * h + T.right * (k > 0 ? .045f : -.051f) - m.forward * .028f - Vector3.up * .006f; void Oen() { me.reach2 = Yeop(-1, .040f); Kkida.Bada(me, 1, Vector3.right); Kkida.Jwi(me, 1, .24f); } void Both(float w2 = 1) { me.reach = Yeop(1, .044f); Kkida.Bada(me, 0, Vector3.left); Kkida.Jwi(me, 0, .24f); Oen(); me.reachW = 1; me.reachW2 = w2; }
        // 입구 벌리기
        t.talk.Hint("왼쪽 단추", "입구 벌리기"); float s = 0; int tug = 0; float w = 0; while (tug < 2) { yield return null; s += dt; w = Mathf.MoveTowards(w, 1, dt * 5); Both(w); if (Pad.Click || Pad.Use || Robot && s > .6f) { s = 0; tug++; me.Kick(16, -.5f); Snd("sarak", .3f, .8f + tug * .3f); yield return Over(.14f, u => { m.localScale = new Vector3(1 + .06f * Mathf.Sin(u * Mathf.PI), 1, 1); Both(); }); } }
        var o = Chu("milko"); o.SetPositionAndRotation(m.position, m.rotation); Destroy(m.gameObject); m = o; Snd("tagak", .3f, 1.6f);
        // 초코 가루. 봉지를 기울인 만큼 쏟아짐
        var pk = Chu("choco"); float tip = 0, poured = 0, spill = 0; t.talk.Hint("마우스 아래로", "가루 붓기", "E", "그만"); s = 0; w = 0; yield return Over(.3f, u => Pk(Ease(u))); void Pk(float k) { var lip = m.position + m.up * .112f; pk.position = Vector3.Lerp(L(.18f, .60f, .10f), lip + T.right * (.052f - .012f * tip) + Vector3.up * (.045f + .012f * tip), k); pk.rotation = T.rotation * Quaternion.Euler(0, 0, -20 + 150 * tip); me.reach = pk.position + pk.up * -.036f; Momjit.Nip(me); Kkida.Butim(me, 0, pk, Vector3.up * -.036f); Oen(); me.reachW = 1; me.reachW2 = 1; } AudioSource sh = Loop(Sfx.New("가루", .7f, (x, r) => { f1 += (Rnd(r) - f1) * .7f; return f1 * .35f * (.6f + .4f * Rnd(r)); })); sh.volume = 0; sh.Play();
        while (true) { yield return null; s += dt; tip = Mathf.Clamp01(tip - Pad.Stroke().y * 4.5f - Pad.Move.y * dt * 1.2f + (Robot ? dt * (poured < .8f ? .7f : -2) : 0)); Pk(1); float flow = Mathf.Clamp01((tip - .45f) * 2.2f) * dt * .55f; if (poured + spill > 1.6f) flow = 0; if (poured < 1) poured += flow; else spill += flow; sh.volume = Mathf.Lerp(sh.volume, flow > 0 ? .3f : 0, dt * 14); if (flow > 0 && Random.value < dt * 60) { var mouth = pk.position + pk.up * .045f; Spray(mouth, Vector3.down * .3f + (poured >= 1 ? T.right * R(-.15f, .15f) : Vector3.zero), .02f, 2, .007f, .22f, new Color(.34f, .18f, .08f, 1), true); } if (spill > .12f && spill - flow <= .12f) Say("아, 넘친다!", "아, 이거 하나밖에 없는데!"); if (s > .4f && (Pad.Use || Pad.Click) || Robot && s > 3.2f || Pad.Back) break; }
        sh.Stop(); Destroy(sh); Vector3 pp = pk.position; yield return Over(.25f, u => { pk.position = Vector3.Lerp(pp, L(.17f, .52f, .02f), u); me.reach = pk.position; }); Destroy(pk.gameObject);
        // 입구 막고 흔들기
        float mix = 0, sp = 0, y = 0; if (poured > .05f) { t.talk.Hint("마우스 위아래", "흔들기", "E", "마시기"); s = 0; float vy = 0; bool top = false; while (true) { yield return null; s += dt; float my = Robot ? Mathf.Sin(s * 19) * .055f - y : Pad.Stroke().y * .9f + Pad.Move.y * dt * .6f; float was = y; y = Mathf.Clamp(y + my, -.055f, .055f); y = Mathf.Lerp(y, 0, dt * 2); vy = Mathf.Abs(y - was) / Mathf.Max(dt, .001f); sp = Mathf.Lerp(sp, vy, dt * 10); mix = Mathf.Min(1, mix + sp * dt * .42f); m.position = L(hold.x, hold.y + .04f + y, hold.z); m.rotation = T.rotation * Quaternion.Euler(y * 260, 0, 0); Both(); bool now = y > .03f; if (now != top) { top = now; if (sp > .25f) Snd(Sfx.New("찰랑", .16f, (x, r) => { f2 += (Rnd(r) - f2) * .2f; return f2 * 1.6f * Mathf.Sin(Mathf.Clamp01(x / .16f) * Mathf.PI) + Sin(330 + 500 * x, x) * .10f * Mathf.Exp(-x * 22); }), Mathf.Min(.6f, sp * .7f), R(.9f, 1.2f)); me.Kick(1, .06f); } if (sp > .9f && Random.value < dt * 2) Spray(m.position + m.up * .11f, Vector3.up * .7f, .4f, 3, .010f, .6f, new Color(.72f, .52f, .38f, 1), true); if (s > .4f && (Pad.Use || Pad.Click) || Robot && s > 2.6f || Pad.Back) break; } }
        // 마시기
        t.talk.Hint("왼쪽 단추 꾹", "마시기"); s = 0; float full = 1, up = 0, gulp = 0; yield return Over(.25f, u => { m.position = Vector3.Lerp(m.position, L(hold.x, hold.y, hold.z), u); Both(); }); me.lookW = 0;
        while (full > 0) { yield return null; s += dt; bool on = Robot ? s % 1.6f < 1.2f : Pad.Hit; up = Mathf.MoveTowards(up, on ? 1 : .25f, dt * 3.2f); me.Go(on ? Gulp : Mix_, 2.4f); float tilt = up * (52 + 42 * (1 - full)); var ip = Kkida.Ip(b, out var iw); var rot = T.rotation * Quaternion.Euler(-tilt, 0, 0); var spout = new Vector3(0, .106f, -.028f); m.rotation = rot; m.position = Vector3.Lerp(L(hold.x, hold.y, hold.z), ip + iw * .008f - Vector3.up * .018f * up - rot * spout, Ease(Mathf.Min(1, up * 1.5f))); Both(); Nyam.Of(b).suck = Mathf.MoveTowards(Nyam.Of(b).suck, up > .7f && on ? .45f : 0, dt * 5); if (up > .8f && on) { full -= dt * .30f; if ((gulp -= dt) < 0) { gulp = .34f; Nyam.Of(b).Gulp(.5f); } } if (Pad.Back || s > 16) break; }
        Nyam.Of(b).suck = 0; Nyam.Of(b).Look(8, 1.1f); me.Go(Mix_, 2.6f); yield return Over(.25f, u => { m.position = Vector3.Lerp(m.position, L(hold.x, hold.y - .05f, hold.z), u); m.rotation = Quaternion.Slerp(m.rotation, T.rotation, u); Both(); }); var mus = Lump(poured > .15f && mix > .35f ? new Color32(150, 98, 62, 255) : new Color32(250, 248, 240, 255), new Vector3(.034f, .009f, .010f), false, .3f, Head(b)); mus.position = b.Mouth + Vector3.up * .013f + T.forward * .001f; mus.rotation = T.rotation; Destroy(mus.gameObject, 9);
        Say(poured < .15f ? new[] { "흰 우유는 왜 맨날 주는 거야.", "으, 비려." } : mix < .45f ? new[] { "가루 씹혀.", "밑에 가루 다 남았다." } : poured > .95f ? new[] { "으, 너무 달아." } : new[] { "파는 거보다 맛있다.", "이러면 두 개도 먹겠는데." }); yield return W(.9f);
        // 납작하게 접어서 상자에 던져 넣음
        t.talk.Hint(); me.reachW2 = 1; Snd("sarak", .5f, .7f); yield return Over(.22f, u => { m.localScale = new Vector3(1.05f, 1 - .1f * u, 1 - .72f * u); Both(); }); var d = C - T.position; float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; var r0 = T.rotation; Unshot(); yield return Over(.3f, u => { T.rotation = Quaternion.Slerp(r0, Quaternion.Euler(0, yaw, 0), Ease(u)); m.position = L(.10f, .74f, .20f); m.rotation = T.rotation; me.reach = m.position + Vector3.up * .05f; me.reachW2 = 1 - u; }); me.Kick(1, -.3f); yield return Over(.12f, u => { m.position = L(.10f, .74f + .06f * u, .20f - .05f * u); me.reach = m.position + Vector3.up * .05f; }); Snd("hwik", .3f, 1.4f); var p0 = m.position; var p1 = C + new Vector3(R(-.05f, .05f), .06f, R(-.10f, .10f)); StartCoroutine(Drop(.2f)); yield return Over(.42f, u => { m.position = Vector3.Lerp(p0, p1, u) + Vector3.up * .22f * Mathf.Sin(u * Mathf.PI); m.rotation = Quaternion.Euler(u * 420, 40, u * 90); }); Snd("tok", .4f, 1.1f); m.rotation = Quaternion.Euler(86, R(0, 360), 0); me.Go(Acting.Stand, 3); yield return W(.25f); me.Off();
    }
    static float f1, f2;
}

// ── 의자 까딱하기 ── 뒷다리 두 개로 버팀. 마우스를 당기면 뒤로, 밀면 앞으로. 넘어가면 우당탕
public class Kkadak : Ch
{
    Transform chair; Vector3 home, piv; Quaternion hr;
    void Start() { float d = 9; foreach (var f in FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)) if (f.name == "chair" || f.sharedMesh && f.sharedMesh.name == "chair") { var q = f.transform.position - transform.position; q.y = 0; if (q.magnitude < d && f.gameObject.name != "올라설 의자") { d = q.magnitude; chair = f.transform; } } if (!chair || d > .8f) { Debug.LogWarning("까딱할 의자 없음"); off = true; return; } if (chair.parent && chair.parent.name.StartsWith("chair")) chair = chair.parent; home = V(.33f, -2.34f); hr = Quaternion.identity; chair.SetPositionAndRotation(home, hr); piv = home + Vector3.forward * .19f; }
    static readonly Acting.Pose Bal = new Acting.Pose().Hip(0, 0, 0, -4).Back(4, 0, 0, 6, 0, 0).Head(6).Hand(.30f, .80f, .10f, -.30f, .80f, .10f).Elbow(.9f, .9f, .7f, .7f).Foot(.03f, .20f, .34f, -.03f, .16f, .32f).Tip(-8, -8);
    static readonly Acting.Pose Flat_ = new Acting.Pose().Hip(0, 0, 0, 0).Back(2, 0, 0, 2, 0, 0).Head(14).Hand(.34f, .86f, -.02f, -.36f, .80f, .02f).Elbow(.7f, .7f, .8f, .8f).Foot(.05f, .24f, .32f, -.04f, .16f, .30f).Tip(10, -6);
    void Set(float deg, bool body = true) { var q = Quaternion.Euler(deg, 0, 0); chair.SetPositionAndRotation(piv + q * (home - piv), q * hr); if (body) { var seat = piv + q * (home + new Vector3(0, .405f, -.03f - .055f * Mathf.InverseLerp(18, 70, deg)) - piv); var rot = q * Quaternion.Euler(0, 180, 0); T.SetPositionAndRotation(seat - rot * new Vector3(0, H - .095f, 0), rot); } }
    protected override IEnumerator Do()
    {
        me.Go(Sit(.1f), 3); var a = T.position; var ra = T.rotation; Set(0); var e = T.position; var re = T.rotation; T.SetPositionAndRotation(a, ra); yield return Over(.45f, u => T.SetPositionAndRotation(Vector3.Lerp(a, e, Ease(u)), Quaternion.Slerp(ra, re, Ease(u)))); Snd("teok", .3f, .9f);
        var at = home + Vector3.up * .72f; var eye = at + new Vector3(-1.75f, .32f, .55f); if (Physics.Linecast(at, eye, ~(1 << 2), QueryTriggerInteraction.Ignore)) eye = at + new Vector3(-1.45f, .75f, 1.0f); t.cam.shot = new Pose(eye, Quaternion.LookRotation(at - eye)); t.cam.shotFov = 40; t.cam.shooting = true; t.talk.low = true; t.talk.Hint("마우스 앞뒤", "균형 잡기", "E", "그만"); Goal("까딱", "초", 4, 8, 15);
        float th = 0, w = 0, lean = 0, s = 0, up = 0, best = 0, nz = 0, cry = 3; bool air = false, fell = false; var desk = home + new Vector3(0, .66f, -.40f); int told = 0;
        while (true)
        {
            yield return null; s += dt; float d = -Pad.Stroke().y * 4.2f - Pad.Move.y * dt * 2.2f; lean = Mathf.Clamp(lean + d, -1, 1); lean = Mathf.Lerp(lean, 0, dt * .5f); if (Robot) lean = Mathf.Clamp(s > 7 ? 1 : air ? -(th - 15.5f) * .28f - w * .10f : .9f, -1, 1); nz = Mathf.Lerp(nz, R(-1, 1), dt * 2.2f); const float Bal_ = 15; float acc = (th - Bal_) * (4.2f + Mathf.Min(2.4f, up * .16f)) + lean * 92 + nz * 16; if (th <= 0 && acc < 0) { w = 0; th = 0; } else { w += acc * dt; w *= 1 - .7f * dt; th += w * dt; }
            if (th > 3 && !air) { air = true; up = 0; Snd(Squeak, .16f, 1.3f); } if (th <= 0) { if (air) { float hard = Mathf.Clamp01(-w / 60); Snd("kung", .25f + .4f * hard, 1.5f); me.Kick(1, -.5f * hard); me.Kick(12, 80 * hard); if (up > 1.5f) { best = up; break; } } th = 0; w = Mathf.Max(0, w); air = false; up = 0; } if (air) up += dt; Set(th); if (Mathf.Abs(w) > 22 && Random.value < dt * 5) Snd(Squeak, .08f, R(1.2f, 1.7f));
            float hold = Mathf.Clamp01(1 - th / 6); var hr_ = desk + Vector3.left * .11f; var hl = desk + Vector3.right * .11f; me.Go(air && th > 5 ? Bal : Sit(.1f), 4); me.reach = hr_; me.reach2 = hl; me.reachW = me.reachW2 = Mathf.MoveTowards(me.reachW, hold > .2f ? 1 : 0, dt * 7); me.Kick(19, 0); if (air) { int n = (int)(up / 5); if (n > told) { told = n; Say($"{n * 5}초!"); } } if ((cry -= dt) < 0 && air && (th > 23 || th < 6)) { cry = 5; Say("어, 어, 어!"); }
            if (th > 34) { fell = true; break; } if (s > .5f && (Pad.Use || Pad.Back) || Robot && s > 16) { best = up; break; }
        }
        me.reachW = me.reachW2 = 0; if (fell)
        {
            Say("으악!", "엄마야!"); me.Go(Acting.Shock, 5); Pose c0 = t.cam.shot; var e2 = home + new Vector3(-1.80f, 1.15f, 1.16f); var c1 = new Pose(e2, Quaternion.LookRotation(home + new Vector3(0, .47f, .36f) - e2)); float cu = 0; void Cam() { cu = Mathf.Min(1, cu + dt * 2.6f); t.cam.shot = new Pose(Vector3.Lerp(c0.position, c1.position, Ease(cu)), Quaternion.Slerp(c0.rotation, c1.rotation, Ease(cu))); t.cam.shotFov = Mathf.Lerp(40, 51, cu); }
            while (th < 84) { yield return null; w += 260 * dt; th += w * dt; Set(Mathf.Min(th, 84)); Cam(); } Snd("kung", 1, .9f); Snd("tin", .5f, .5f); me.Kick(12, 160); me.Kick(1, .5f); Dust(piv + Vector3.forward * .4f, 18); me.Go(Flat_, 3); var pal = FindAnyObjectByType<Hak>(); for (float q = 0; q < 1.1f; q += dt) { yield return null; Cam(); if (q > .4f && q - dt <= .4f && pal && pal.him) Tell(pal.him.folk, "푸하하! 야, 한 번만 더 해 봐!", "내가 그거 하지 말랬잖아."); }
            // 옆으로 굴러 일어남. 골반이 가는 길을 따라 몸을 세움
            var r0 = T.rotation; var h0 = T.position + r0 * new Vector3(0, H, 0); var side = new Vector3(stand.x - .04f, 0, piv.z - .02f); var rr = Quaternion.LookRotation(Vector3.right); var h1 = side + Vector3.up * H; me.Go(Acting.Squat, 3.2f); Snd("sabak", .4f, .8f); yield return Over(.62f, u => { float k = Ease(u); T.rotation = Quaternion.Slerp(r0, rr, k); T.position = Vector3.Lerp(h0, h1, k) + Vector3.up * .16f * Mathf.Sin(u * Mathf.PI) - T.rotation * new Vector3(0, H, 0); }); Snd("teok", .3f, 1); me.Go(Acting.Stand, 2.4f); yield return W(.35f); Say("아, 뒤통수. 혹 났나?", "야, 웃지 마."); yield return W(.4f);
            // 의자 세우기
            me.Go(Acting.Pick, 3); yield return Hand(chair.TransformPoint(0, .60f, .2f), .25f); yield return Over(.4f, u => { Set(84 * (1 - Ease(u)), false); me.reach = chair.TransformPoint(0, .66f, .21f); }); Snd("teok", .5f, .8f); yield return Drop(.2f);
        }
        else { if (th > 0) { while (th > 0) { yield return null; w -= 200 * dt; th = Mathf.Max(0, th + Mathf.Min(0, w) * dt); Set(th); } Snd("kung", .3f, 1.5f); } if (best > 1.5f) Beat("까딱", Mathf.Round(best * 10) / 10, false, "초", 4, 8, 15); yield return W(.3f); a = T.position; ra = T.rotation; me.Go(Acting.Stand, 3); yield return Over(.4f, u => T.SetPositionAndRotation(Vector3.Lerp(a, stand, Ease(u)), Quaternion.Slerp(ra, Quaternion.Euler(0, 180, 0), u))); }
        Unshot(); me.Go(Acting.Stand, 3); yield return W(.15f); me.Off();
    }
}

// ── 마루 미끄럼 ── 왁스 바른 마루. 테이프 붙인 줄 앞에서 미끄러지기 시작해야 함. 넘으면 무효
public class Maru : Ch
{
    const float X = 1.02f, Line = -.95f; readonly Transform[] tape = new Transform[6];
    void Start() { for (int i = 0; i < 6; i++) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Destroy(q.GetComponent<Collider>()); q.name = "테이프"; q.SetParent(transform, true); q.position = V(X + (i == 0 ? 0 : -.24f), Line + i * .8f, .0012f); q.rotation = Quaternion.Euler(0, i == 0 ? 1.5f : R(-6, 6), 0); q.localScale = new Vector3(i == 0 ? .66f : .16f, .0016f, .040f); q.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(i == 0 ? new Color32(34, 128, 88, 255) : new Color32(226, 210, 160, 255), .35f); } }
    static readonly Acting.Pose Slide_ = new Acting.Pose().Hip(0, -.11f, -.05f, 12, 24).Back(8, -8, 0, 8, -8, 0).Head(-8, -8).Hand(.34f, .74f, .06f, -.34f, .78f, .10f).Elbow(.6f, .6f, .6f, .6f).Foot(.02f, 0, -.13f, -.02f, 0, .15f).Tip(8, 0, 30, 10);
    protected override IEnumerator Do()
    {
        var f = Vector3.back; T.rotation = Quaternion.LookRotation(f); t.talk.Hint("A D", "번갈아 달리기", "Space", "미끄러지기", "E", "그만"); t.cam.near = 1; Goal("마루", "m", 2.4f, 3.3f, 4.1f); float v = 0, s = 0, y = -stand.z; int last = 0; bool slide = false, foul = false; t.MeHan("어제 우리 분단이 왁스칠했는데."); var cam0 = t.cam.dist; Eye(y);
        void Eye(float yy) { float z = yy - 1.75f, h = Mathf.Clamp01((-3.55f - z) / .8f); var p = V(X - .10f, Mathf.Max(z, -4.02f), Mathf.Lerp(1.30f, 1.95f, h)); var a = V(X, yy + 1.1f, .55f); t.cam.shot = new Pose(p, Quaternion.LookRotation(a - p)); t.cam.shotFov = 44; t.cam.shooting = true; t.talk.low = true; }
        while (!slide)
        {
            yield return null; s += dt; float mx = Pad.Move.x; int k = Robot ? (int)(s * 9) % 2 * 2 - 1 : mx > .3f ? 1 : mx < -.3f ? -1 : 0; if (k != 0 && k != last && s > .3f) { last = k; v = Mathf.Min(3.9f, v + .50f - v * .055f); } v = Mathf.Max(0, v - (.7f + v * .32f) * dt); y += v * dt; b.speed = v; b.dash = Mathf.Clamp01(v - 1.4f); T.position = V(X, y); Eye(y); if (v > 0 && (Pad.Fire || Robot && y > Line - .14f)) slide = true; if (y > Line + .04f) { foul = true; slide = true; } if (s > .4f && (Pad.Use || Pad.Back) || s > 14) { b.speed = b.dash = 0; Unshot(); yield break; }
        }
        // 미끄러짐. 몸이 좌우로 기울어서 A D로 버팀
        b.speed = b.dash = 0; me.Go(Slide_, 4.2f); Snd("hwik", .5f, 1.1f); t.talk.Hint("A D", "버티기"); var sc = Loop(Sfx.New("마루 미끄럼", 1, (x, r) => { g1 += (Rnd(r) - g1) * .28f; g2 += (g1 - g2) * .03f; return (g1 - g2) * .8f; })); sc.volume = 0; sc.Play(); float mouse_ = 0, y1 = y, tilt = R(-.12f, .12f), tw = 0, x0 = 0, nz = R(-1, 1); bool fall = false; float top = v;
        while (v > .05f)
        {
            yield return null; v = Mathf.Max(0, v - (1.45f + (y > 2.6f ? 1.4f : 0)) * dt); y += v * dt; nz = Mathf.Lerp(nz, R(-1, 1), dt * 3); float k = Robot ? Mathf.Clamp(-tilt * 5 - tw * 1.4f, -1, 1) : Mathf.Clamp(Pad.Move.x + (mouse_ = Mathf.Clamp(mouse_ * Mathf.Exp(-6 * dt) + Pad.Stroke().x * 8, -1.4f, 1.4f)), -1.4f, 1.4f); tw += (tilt * 7.5f + nz * 2.6f * Mathf.Min(1, v) + k * 5.4f) * dt; tw *= 1 - 1.1f * dt; tilt += tw * dt; x0 = Mathf.Clamp(x0 + tilt * v * dt * .22f, -.12f, .12f); float ax = X + x0 - .13f * Mathf.SmoothStep(0, 1, (y - 1.3f) / .9f); T.position = V(ax, y); T.rotation = Quaternion.LookRotation(f) * Quaternion.Euler(0, 0, -tilt * 34); Eye(Mathf.Min(y, 2.3f)); sc.volume = Mathf.Min(.5f, v * .2f); sc.pitch = .7f + v * .16f; if (Random.value < v * dt * 5) Dust(V(X + x0, y - .1f), 1); if (Mathf.Abs(tilt) > .95f) { fall = true; break; } if (y > 3.72f) { v = 0; Snd("kung", .5f, 1.2f); me.Kick(2, -1); me.Kick(12, 120); Say("아, 벽!"); break; }
        }
        sc.Stop(); Destroy(sc); float dist = Mathf.Max(0, y - Line); Upright(); if (fall) { yield return Tumble(f * v + Vector3.right * -tilt * .8f, Mathf.Abs(tilt) > 0 && Random.value < .5f, "으아!", "어어어!"); Say("실내화 벗고 하면 더 잘되는데.", "내 바지로 마루 다 닦았네."); } else { me.Go(Acting.Stand, 2.4f); yield return W(.35f); if (foul) Say("테이프를 왜 여기다 붙여 놨어.", "방금 건 빼고 다시 해야지."); else Beat("마루", Mathf.Round(dist * 10) / 10, false, "m", 2.4f, 3.3f, 4.1f); yield return W(.7f); me.Off(); } Unshot();
    }
    static float g1, g2;
}
