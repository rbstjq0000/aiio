using System.Collections;
using UnityEngine;

// 카세트 라디오. 라디오에서 노래 나올 때 빨간 단추로 녹음하고(디제이 말 안 섞이게), 볼펜에 꽂아 빙빙 돌려 감고, 들어 봄. 듣다가 씹히면 늘어진 테이프를 또 감음
// 노래는 Norae.cs. 녹음한 것은 저장됨("녹음")
public class Nok : Ch
{
    Transform box, tape, pen, needle, lid, plug; readonly Transform[] key = new Transform[6], reel = new Transform[2], pack = new Transform[2], hubs = new Transform[2]; AudioSource song, hiss, dj; LineRenderer film; const float Size = .9f; static float freq = 93; static bool stuffed, over; float needleX;
    // 노래 번호, 노래 시작에서 얼마 뒤부터 땄나(빼기면 디제이 말부터), 몇 초 땄나, 디제이가 노래 앞에서 몇 초까지 떠들었나
    static int took = -1; static float from, len, chat, wound; static float[] shift; static readonly int[] turn0 = new int[2]; static readonly float[] Tune_ = { 91, 98.4f }; bool loaded = true, playing, recording; float reelA; int press = -1; bool latch;
    static readonly string[][] Talk_ = { new[] { "안양 사시는 분인데 이름은 안 밝히셨네요.", "내일 시험인데 라디오 듣고 있대요. 얼른 주무세요." }, new[] { "오늘 신청곡이 많이 왔어요.", "그럼 한 곡 듣고 올게요." }, new[] { "친구랑 싸우고 사흘째 말을 안 한대요.", "먼저 미안하다고 하세요. 노래 틀어 드릴게요." }, new[] { "엽서에 그림까지 그려 주셨네요. 잘 그리셨어요.", "신청곡 나갑니다." } };
    const float Lead = 7.5f, Tail = 2.5f; static float Cycle(int k) => Lead + Norae.Len(k) + Tail;

    void Start()
    {
        Norae.Warm(); box = Chu("rad", transform, Size); var f = box.GetComponent<MeshFilter>(); var full = f.sharedMesh; bool Key(Vector3 c, int i) => c.y > .1895f && c.y < .205f && c.z > .014f && c.z < .046f && Mathf.Abs(-c.x - (-.085f + i * .034f)) < .0168f; f.sharedMesh = Stuff.Cut(full, c => { for (int i = 0; i < 6; i++) if (Key(c, i)) return false; return true; });
        for (int i = 0; i < 6; i++) { int k = i; key[i] = Chu("rad", box); key[i].GetComponent<MeshFilter>().sharedMesh = Stuff.Cut(full, c => Key(c, k)); Card(new Vector3(-(-.085f + i * .034f), .2004f, .030f), new Vector2(.022f, .022f), new Rect(1024 + new[] { 0, 1, 2, 3, 4, 5 }[i] * 128, 1200, 128, 128), key[i], Quaternion.Euler(90, 180, 0)); }
        Card(new Vector3(-.04f, .167f, .0722f), new Vector2(.205f, .026f), new Rect(1024, 1024, 1024, 160), box, Quaternion.Euler(0, 180, 0)); needle = Lump(new Color32(220, 40, 26, 255), new Vector3(.0022f, .026f, .0012f), false, .4f, box);
        lid = Chu("radl", box); lid.localPosition = new Vector3(0, .039f, .0700f); for (int i = 0; i < 2; i++) { reel[i] = Chu("hub", lid, 1.15f); reel[i].localPosition = new Vector3((i * 2 - 1) * -.0195f, .042f, .0030f); }
        tape = Chu("tape"); for (int i = 0; i < 2; i++) { hubs[i] = Chu("hub", tape, 1.05f); hubs[i].localPosition = new Vector3((i * 2 - 1) * -.0195f, .001f, 0); pack[i] = Lump(new Color32(74, 44, 26, 255), Vector3.one * .01f, false, .7f, tape); } pen = Chu("pen"); plug = Lump(new Color32(248, 246, 240, 255), new Vector3(.009f, .006f, .008f), false, .05f, tape); plug.localPosition = new Vector3(.041f, .0325f, 0); plug.gameObject.SetActive(false); tape.gameObject.SetActive(false); pen.gameObject.SetActive(false);
        var g = new GameObject("늘어진 테이프"); g.transform.SetParent(transform, false); film = g.AddComponent<LineRenderer>(); film.positionCount = N; film.widthMultiplier = .0036f; film.sharedMaterial = Stuff.One.Plain(new Color32(82, 48, 28, 255), .82f); film.numCornerVertices = 2; film.enabled = false;
        song = Loop(null); song.loop = false; hiss = Loop(Sfx.New("라디오 지직", 1.7f, (t, r) => { float x = Rnd(r); h1 += (x - h1) * .55f; return (x - h1) * .30f + (r.NextDouble() < .0016 ? Rnd(r) * .8f : 0) + Sin(1240 + 500 * Mathf.Sin(t * 7), t) * .012f; })); dj = gameObject.AddComponent<AudioSource>(); dj.spatialBlend = .8f; dj.maxDistance = 9; dj.rolloffMode = AudioRolloffMode.Linear;
        if (!Purse.memo && took < 0) { took = PlayerPrefs.GetInt("녹음", -1); from = PlayerPrefs.GetFloat("녹음앞", 0); len = PlayerPrefs.GetFloat("녹음길이", 0); chat = PlayerPrefs.GetFloat("녹음말", 0); wound = PlayerPrefs.GetFloat("감긴것", 1); stuffed = PlayerPrefs.GetInt("탭막음", 0) == 1; over = took >= 0; } if (took < 0) wound = 1; shift ??= new[] { 0f, 21f }; near = .5f; Dial(1);
    }
    static float h1; void Keep() { if (Purse.memo) return; PlayerPrefs.SetInt("녹음", took); PlayerPrefs.SetFloat("녹음앞", from); PlayerPrefs.SetFloat("녹음길이", len); PlayerPrefs.SetFloat("녹음말", chat); PlayerPrefs.SetFloat("감긴것", wound); PlayerPrefs.SetInt("탭막음", stuffed ? 1 : 0); PlayerPrefs.Save(); }
    static void Card(Vector3 p, Vector2 s, Rect px, Transform up, Quaternion r) { var q = new GameObject("그림").transform; q.SetParent(up, false); q.localPosition = p; q.localRotation = r; q.localScale = new Vector3(s.x, s.y, 1); q.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; q.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Print; Meok.Uv(q, new Rect(px.x / 2048, 1 - (px.y + px.height) / 2048, px.width / 2048, px.height / 2048)); }
    static Material print; public static Material Print { get { if (!print) { print = new Material(Stuff.One.plainMat); print.SetColor("_BaseColor", Color.white); print.SetTexture("_BaseMap", Stuff.One.jipb); print.SetFloat("_Smoothness", .3f); } return print; } }
    void Dial(float k) { needleX = Mathf.Lerp(needleX, Mathf.InverseLerp(88, 108, freq), k); needle.localPosition = new Vector3(-.04f + .1025f - .205f * (.108f + .82f * needleX), .167f, .0726f); }

    // 단추. 녹음이랑 재생은 눌리면 걸려 있고 멈춤을 누르면 튀어나옴
    void LateUpdate() { if (!box) return; float d = Mathf.Min(dt, .05f); for (int i = 0; i < 6; i++) { bool down = press == i || latch && (recording ? i <= 1 : i == 1); var p = key[i].localPosition; p.y = Mathf.MoveTowards(p.y, down ? -.0065f : 0, d * .14f); key[i].localPosition = p; } if (playing || recording) { reelA += d * 130 * Mathf.Max(.1f, song.pitch); for (int i = 0; i < 2; i++) reel[i].localRotation = Quaternion.Euler(0, 0, reelA * (i == 0 ? 1 : 1.3f)); } }
    IEnumerator Tap(int i, bool stay = false) { var at = box.TransformPoint(-(-.085f + i * .034f), .206f, .034f); yield return Hand(at + Vector3.up * .035f, .2f); press = i; yield return Over(.06f, u => me.reach = at + Vector3.up * (.035f - .042f * u)); Snd("tagak", .8f, i == 0 ? .8f : 1); if (!stay) { yield return W(.05f); press = -1; } }

    static readonly Acting.Pose Desk = new Acting.Pose().Hip(0, -.02f, .01f, 12).Back(8, 0, 0, 6, 0, 0).Head(12).Hand(.13f, .74f, .22f, -.12f, .72f, .20f).Elbow(1, 1, .2f, .2f).Foot(.02f, 0, .0f, -.02f, 0, .03f).Tip(0, 0, 8, -8),
        Wind_ = new Acting.Pose().Hip(0, -.02f, 0, 4).Back(6, 0, 0, 8, 0, 0).Head(16).Hand(.05f, .74f, .22f, -.10f, .66f, .20f).Elbow(1.3f, 1.2f, .5f, .5f).Foot(.03f, 0, 0, -.03f, 0, .02f).Tip(0, 0, 10, -10);
    void Eye() { t.cam.shot = new Pose(V(4.02f, -1.06f, 1.36f), Quaternion.identity); var at = V(4.80f, -.53f, .87f); t.cam.shot.rotation = Quaternion.LookRotation(at - t.cam.shot.position); t.cam.shotFov = 31; t.cam.shooting = true; t.talk.low = true; }

    // ── 방송 ── 시계대로 흘러감. 디제이가 떠들다가 노래, 끝나면 또 떠듦
    float Clock(int ch, out int k, out int round) { float all = 0; for (int i = 0; i < Norae.Count; i++) all += Cycle(i); float s = Time.time + shift[ch]; round = (int)(s / all) * Norae.Count; s %= all; k = 0; while (s > Cycle(k)) { s -= Cycle(k); k++; } round += k; k = (k + ch) % Norae.Count; return s - Lead; }      // 0이면 노래 시작
    static float Over_(int round, int ch) => ((round * 7 + ch * 3) % 4) switch { 0 => -.4f, 1 => 1.6f, 2 => .8f, _ => 2.4f };      // 디제이가 노래 앞을 얼마나 잡아먹나
    int saidR = -1, saidI; float tone;
    void Air(float vol)
    {
        float d = Mathf.Min(dt, .05f); int ch = Mathf.Abs(freq - Tune_[0]) < Mathf.Abs(freq - Tune_[1]) ? 0 : 1; float clear = Mathf.Clamp01(1.25f - Mathf.Abs(freq - Tune_[ch]) / .5f); hiss.volume = Mathf.Lerp(hiss.volume, vol * (.05f + .34f * (1 - clear)), 1 - Mathf.Exp(-16 * d)); float pos = Clock(ch, out int k, out int round), end = Over_(round, ch), L = Norae.Len(k);
        if (pos >= 0 && pos < L - .1f) { var c = Norae.Clip(k); if (song.clip != c || !song.isPlaying || Mathf.Abs(song.time - pos) > .35f) { song.clip = c; song.time = Mathf.Min(pos, c.length - .1f); song.pitch = 1; song.Play(); } song.volume = Mathf.Lerp(song.volume, vol * clear * (pos < end ? .22f : .55f), 1 - Mathf.Exp(-9 * d)); } else if (song.isPlaying) song.Stop();
        // 디제이 말 두 마디. 마지막 마디가 노래 앞을 덮음
        var w = Talk_[(round + ch) % Talk_.Length]; if (saidR != round * 2 + ch) { saidR = round * 2 + ch; saidI = 0; } if (clear > .5f && saidI < 2) { float at = saidI == 0 ? -Lead + .6f : end - 2.6f; if (pos > at + 2.2f) saidI++; else if (pos > at) { Dj(w[saidI], vol); saidI++; } }
    }
    void Dj(string s, float vol) { t.talk.Tell(mic, s, false, true); global::Voice.Say(dj, s, .52f, vol * .5f); } Transform mic => key[3];
    void Hush_() { song.Stop(); hiss.volume = 0; dj.Stop(); }

    protected override IEnumerator Do()
    {
        me.Go(Desk, 3); t.cam.near = 1; var a = T.position; var e = V(4.565f, -.36f); e.y = a.y; yield return Over(.3f, u => { T.position = Vector3.Lerp(a, e, Ease(u)); Eye(); }); hiss.Play(); hiss.volume = 0; if (took < 0) { int c0 = Mathf.Abs(freq - Tune_[0]) < Mathf.Abs(freq - Tune_[1]) ? 0 : 1; float now = Clock(c0, out _, out _); if (now > 5) for (int i = 0; i < 90 && !(now > -6 && now < -4); i++) { shift[c0] += 1; now = Clock(c0, out _, out _); } } int go = 1; if (Robot) freq = 89.4f;
        while (go > 0) { if (go == 1) { yield return Radio(); go = next; } else if (go == 2) { yield return TakeOut(); yield return Wind(); yield return PutIn(); go = 3; } else { yield return Listen(); go = next; } }
        Hush_(); hiss.Stop(); latch = false; t.talk.Hint(); Unshot(); yield return Drop(.2f); me.Go(Acting.Stand, 3); a = T.position; e = stand; e.y = a.y; yield return Over(.3f, u => T.position = Vector3.Lerp(a, e, Ease(u))); me.Off();
    }
    int next; void Hints() { if (recording) t.talk.Hint("왼쪽 단추", "녹음 멈추기"); else if (took < 0) t.talk.Hint("마우스", "주파수 맞추기", "왼쪽 단추", "녹음", "Esc", "그만"); else t.talk.Hint("왼쪽 단추", "녹음", "E", wound >= 1 ? "녹음 듣기" : "감아서 듣기", "Esc", "그만"); }

    // ① 라디오 듣다가 녹음
    IEnumerator Radio()
    {
        Eye(); me.Go(Desk, 3); Hints(); float s = 0, at = 0; Vector3 Knob() => box.TransformPoint(-.19f, .166f, .100f); int ch = 0, k = 0, r = 0; bool near_ = false; int step = 0; float grum = R(3, 6);
        while (true)
        {
            yield return null; s += dt; Air(1); Dial(1 - Mathf.Exp(-14 * dt)); float d = Pad.Stroke().x * 26 + Pad.Move.x * dt * 3.2f; if (Robot && step == 0) { d = dt * 1.1f * Mathf.Sign(Tune_[0] - freq); if (Mathf.Abs(freq - Tune_[0]) < .05f) { d = 0; if (Clock(0, out _, out int rr) > Over_(rr, 0) + .1f) step = 1; } }
            if (!recording) { freq = Mathf.Clamp(freq + d, 88, 108); tone += d * 140; me.reach = Vector3.Lerp(me.reachW < .05f ? Knob() : me.reach, Knob() + box.right * .006f * Mathf.Sin(tone * .05f) + Vector3.up * .006f * Mathf.Cos(tone * .05f), 1 - Mathf.Exp(-14 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 4); if (Mathf.Abs(d) > .01f && Time.frameCount % 7 == 0) Snd(Jjae.C, .04f, 2); } else me.reachW = Mathf.MoveTowards(me.reachW, 0, dt * 3);
            ch = Mathf.Abs(freq - Tune_[0]) < Mathf.Abs(freq - Tune_[1]) ? 0 : 1; near_ = Mathf.Abs(freq - Tune_[ch]) < .35f; float pos = Clock(ch, out k, out r); if (!recording && near_ && pos < 0 && (grum -= dt) < 0) { grum = 30; Say("아, 아저씨 말 진짜 많네.", "아저씨, 노래 좀 틀어 줘요."); }
            if (recording) { at += dt; b.arms = 0; me.Kick(12, 20 * dt * Mathf.Sin(Time.time * 6.4f * Mathf.PI)); if (at > Norae.Len(k) + 6) break; }
            if (Pad.Click && !Pad.Fire || Pad.Tap || Robot && (step == 1 || step == 2 && at > 6))
            {
                if (!recording)
                {
                    if (!stuffed) { yield return Tap(0, true); yield return Over(.18f, u => { var p = key[0].localPosition; p.y = -.0035f * Mathf.Abs(Mathf.Sin(u * 9)); key[0].localPosition = p; Air(1); }); Snd("tok", .5f, .7f); press = -1; Say("어, 이거 왜 안 눌러지지."); float w = 0; while (w < 1.1f) { yield return null; w += dt; Air(1); } yield return Stuffing(); Hints(); s = 0; if (Robot) step = 0; continue; }
                    if (!near_) { Say("지지직거리는 건 녹음해서 뭐 해.", "노래 나오는 데부터 찾아야지."); continue; }
                    yield return Tap(0, true); pos = Clock(ch, out k, out r); press = -1; recording = latch = true; took = k; from = pos; chat = Over_(r, ch); at = 0; step = 2; Hints(); if (!over) { over = true; Say("누나 테이프인데 하나쯤은 모르겠지."); }
                }
                else { yield return Tap(4); recording = latch = false; Snd("tagak", .6f, 1.3f); len = at; wound = 0; Keep(); string say = len < 6 ? "아, 벌써 눌러 버렸어." : from < chat - .15f ? "아, 아저씨 말 들어갔어." : from > Norae.Intro(took) + .6f ? "아, 앞에 잘렸어. 제일 좋은 데인데." : "딱 처음부터 나온다. 누나도 이건 못 하던데."; Say(say); if (say[0] == '딱') { Snd("win", .35f); me.Face(2); } next = 1; Hints(); at = 0; float w = 0; while (w < 1.2f) { yield return null; w += dt; Air(1); } me.Face(0); if (Robot) { next = 2; yield return Drop(.1f); break; } }
            }
            if (!recording && took >= 0 && Pad.Use) { next = wound >= 1 ? 3 : 2; yield return Drop(.15f); break; } if (s > .4f && Pad.Back) { if (recording) { recording = latch = false; len = at; wound = 0; Keep(); } next = 0; break; }
        }
        if (recording) { recording = latch = false; len = at; wound = 0; Keep(); Snd("tagak", .7f, 1.2f); next = 2; } Hush_();
    }

    // ② 뚜껑 열고 테이프 꺼내기. 늘어진 게 있으면 딸려 나옴
    IEnumerator Lid(bool open) { var a = lid.localRotation; var e = Quaternion.Euler(open ? 34 : 0, 0, 0); Snd(open ? "tagak" : "tok", .6f, open ? 1.25f : 1.1f); yield return Over(open ? .22f : .13f, u => lid.localRotation = Quaternion.Slerp(a, e, open ? 1 - (1 - u) * (1 - u) : u * u)); }
    Vector3 InBox => box.TransformPoint(0, .082f, .064f);
    IEnumerator TakeOut()
    {
        t.talk.Hint(); Hush_(); yield return Tap(4); yield return Lid(true); tape.gameObject.SetActive(true); plug.gameObject.SetActive(stuffed); tape.SetPositionAndRotation(InBox, box.rotation); Packs(); yield return Hand(InBox + box.forward * .02f + Vector3.up * .02f, .22f); if (slack > .02f) Hang(true); Snd("sabak", .35f, 1.4f); var a = tape.position; var e = T.TransformPoint(.05f, .78f, .22f); yield return Over(.3f, u => { tape.position = Vector3.Lerp(a, e, Ease(u)) + Vector3.up * .05f * Mathf.Sin(u * Mathf.PI); me.reach = tape.position - Vector3.up * .03f; });
    }
    // 뜯긴 탭 자리에 휴지 끼우기
    IEnumerator Stuffing()
    {
        yield return Drop(.1f); yield return TakeOut(); yield return Around(true); var q0 = tape.rotation; var q1 = T.rotation * Quaternion.Euler(0, 180, 0); t.talk.Hint("E", "휴지 끼우기"); Say("와, 누나가 나 못 쓰게 탭 떼 놨어."); float s = 0; yield return Over(.25f, u => { tape.SetPositionAndRotation(Vector3.Lerp(tape.position, T.TransformPoint(.02f, .76f, .23f), u), Quaternion.Slerp(q0, q1, u)); me.reach = tape.TransformPoint(-.045f, -.02f, .012f); });
        while (!Pad.Use && !Pad.Click && !(Robot && s > .8f)) { yield return null; s += dt; tape.position = T.TransformPoint(.02f, .76f, .23f); me.reach = tape.TransformPoint(-.045f, -.02f, .012f); } t.talk.Hint(); var hole = plug.localPosition; plug.gameObject.SetActive(true); Vector3 pocket = T.TransformPoint(-.10f, .48f, .06f); yield return Over(.25f, u => { me.reach2 = Vector3.Lerp(T.TransformPoint(-.14f, .60f, .05f), pocket, Ease(u)); me.reachW2 = Ease(u); plug.position = me.reach2; }); yield return Over(.34f, u => { me.reach2 = Vector3.Lerp(pocket, tape.TransformPoint(hole + new Vector3(0, .012f, .004f)), Ease(u)); plug.position = me.reach2; }); for (int i = 0; i < 3; i++) { Snd("sabak", .3f, 1.1f + i * .2f); yield return Over(.13f, u => { var c = hole + Vector3.up * (.010f - .0035f * (i + Mathf.Sin(u * Mathf.PI))); plug.localPosition = c; me.reach2 = tape.TransformPoint(c + new Vector3(0, .004f, .004f)); }); } plug.localPosition = hole; stuffed = true; Keep(); Say("덕배가 휴지 끼우면 된다 그랬어."); yield return Over(.2f, u => me.reachW2 = 1 - u); yield return Around(false); yield return PutIn();
    }
    // 책상을 등지고 돌아섬
    IEnumerator Around(bool front)
    {
        float a = T.eulerAngles.y, e = front ? 90 : 270; if (front) { var c = V(3.78f, -.58f, .93f); var at = V(4.52f, -.47f, .735f); t.cam.shot = new Pose(c, Quaternion.LookRotation(at - c)); t.cam.shotFov = 38; } else Eye(); me.Go(front ? Wind_ : Desk, 3); var p0 = T.InverseTransformPoint(tape.position); var q0 = Quaternion.Inverse(T.rotation) * tape.rotation; var from_ = T.position; var to = V(front ? 4.52f : 4.565f, front ? -.46f : -.36f); to.y = from_.y;
        yield return Over(.42f, u => { T.SetPositionAndRotation(Vector3.Lerp(from_, to, u), Quaternion.Euler(0, Mathf.LerpAngle(a, e, Ease(u)), 0)); if (tape.gameObject.activeSelf) { tape.SetPositionAndRotation(T.TransformPoint(p0), T.rotation * q0); me.reach = tape.position - Vector3.up * .03f; } Rope(); });
    }
    IEnumerator PutIn()
    {
        if (Mathf.Abs(Mathf.DeltaAngle(T.eulerAngles.y, 270)) > 20) yield return Around(false); var a = tape.position; var qa = tape.rotation; lid.localRotation = Quaternion.Euler(34, 0, 0); yield return Over(.34f, u => { tape.SetPositionAndRotation(Vector3.Lerp(a, InBox, Ease(u)) + Vector3.up * .05f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(qa, box.rotation, Ease(u))); me.reach = tape.position + Vector3.up * .02f + box.forward * .02f; }); Snd("tok", .5f, 1.3f); yield return W(.06f); tape.gameObject.SetActive(false); film.enabled = false; yield return Lid(false); yield return Drop(.15f);
    }

    // ③ 볼펜에 꽂아 돌리기. 마우스로 동그라미를 그리는 대로 테이프가 돎. 너무 빨리 돌리면 날아감. 거꾸로 돌리면 풀림
    const int N = 26; readonly Vector3[] fp = new Vector3[N], fv = new Vector3[N]; float slack; float spin, ang; const float Need = 22;      // 다 감는 데 스물두 바퀴
    void Packs() { for (int i = 0; i < 2; i++) { float k = i == 0 ? wound : 1 - wound, w = .0045f + .0065f * k; pack[i].localScale = new Vector3(w * 2, .0118f, .0133f); pack[i].localPosition = new Vector3((i * 2 - 1) * -.0118f, .001f, 0); } }
    Vector3 Tip_(int i) => tape.TransformPoint((i * 2 - 1) * .011f, -.032f, 0);
    void Hang(bool on) { film.enabled = on; for (int i = 0; i < N; i++) { fp[i] = Vector3.Lerp(Tip_(0), Tip_(1), i / (N - 1f)) + Vector3.down * slack * .5f * Mathf.Sin(i / (N - 1f) * Mathf.PI); fv[i] = Vector3.zero; } }
    void Rope()
    {
        if (!film.enabled) return; float d = Mathf.Min(dt, .034f); if (slack < .015f) { film.enabled = false; return; } int n = 4; float h = d / n, seg = slack / (N - 1); for (int q = 0; q < n; q++)
        {
            for (int i = 1; i < N - 1; i++) { fv[i] += Vector3.down * 9.8f * h; fv[i] *= Mathf.Exp(-2.2f * h); } var was = (Vector3[])fp.Clone(); for (int i = 1; i < N - 1; i++) fp[i] += fv[i] * h; fp[0] = Tip_(0); fp[N - 1] = Tip_(1);
            for (int c = 0; c < 9; c++) for (int i = 0; i < N - 1; i++) { var e = fp[i + 1] - fp[i]; float m = e.magnitude; if (m < 1e-5f) continue; var k = e * ((m - seg) / m); float wa = i == 0 ? 0 : 1, wb = i + 1 == N - 1 ? 0 : 1; if (wa + wb == 0) continue; fp[i] += k * (wa / (wa + wb)); fp[i + 1] -= k * (wb / (wa + wb)); }
            for (int i = 1; i < N - 1; i++) { if (fp[i].y < .012f) fp[i].y = .012f; if (h > 0) fv[i] = Vector3.ClampMagnitude((fp[i] - was[i]) / h, 6); }
        }
        film.SetPositions(fp);
    }
    IEnumerator Wind()
    {
        yield return Around(true); Snd("tok", .3f, 1.8f); var q0 = tape.rotation; pen.gameObject.SetActive(true); Vector3 P() => T.TransformPoint(.055f, .775f, .30f); pen.rotation = T.rotation * Quaternion.Euler(-4, -6, 0); Vector3 Hub(float a) => P() - pen.rotation * Quaternion.Euler(0, 0, a) * new Vector3(.0195f, .001f, 0); Quaternion Turn(float a) => pen.rotation * Quaternion.Euler(0, 0, a); ang = 90; spin = 0; var p0 = tape.position;
        // 주머니에서 볼펜 꺼내 톱니에 쏙
        yield return Over(.3f, u => { pen.position = Vector3.Lerp(T.TransformPoint(.12f, .46f, .08f), P() - pen.forward * .10f, Ease(u)); me.reach = pen.TransformPoint(0, 0, -.035f); me.reach2 = tape.position - Vector3.up * .025f; me.reachW2 = Ease(u); tape.SetPositionAndRotation(Vector3.Lerp(p0, Hub(ang) + pen.forward * .015f, Ease(u)), Quaternion.Slerp(q0, Turn(ang), Ease(u))); Rope(); });
        yield return Over(.2f, u => { pen.position = P() - pen.forward * .10f * (1 - Ease(u)); me.reach = pen.TransformPoint(0, 0, -.035f); tape.SetPositionAndRotation(Hub(ang) + pen.forward * .015f, Turn(ang)); Rope(); }); Snd("tagak", .4f, 1.8f); yield return Over(.15f, u => { me.reachW2 = 1 - u; tape.SetPositionAndRotation(Hub(ang) + pen.forward * .015f, Turn(ang)); Rope(); });
        t.talk.Hint("마우스", "빙빙 돌리기", "E", "그만 감기"); if (Best("감기") <= 0 && slack < .02f) Say("되감기 누르면 누나가 건전지 닳는대."); Goal("테이프", "초", 16, 11, 8); float s = 0, drive = 0, fast = 0, total = 0, tick = 0, back = 0, start = -1; var dir = Vector2.zero; float need0 = wound; bool moved = false;
        while (wound < 1 || slack > .015f)
        {
            yield return null; float d = Mathf.Min(dt, .05f); s += dt; var m = Pad.Stroke(); float want = 0; if (m.magnitude > .0004f) { var v = m.normalized; if (dir != Vector2.zero) want = -Vector2.SignedAngle(dir, v) / Mathf.Max(d, .004f); dir = Vector2.Lerp(dir, v, .6f).normalized; } else dir = Vector2.zero; if (Pad.Move.x != 0) want = Pad.Move.x * 900; if (Robot) want = s < 1 ? 0 : s > 3.2f && s < 4.2f && fell == 0 ? 2900 : 1250;
            drive = Mathf.Lerp(drive, Mathf.Clamp(want, -3600, 3600), 1 - Mathf.Exp(-(Mathf.Abs(want) > 1 ? 7 : 3.2f) * d)); spin = Mathf.Lerp(spin, drive, 1 - Mathf.Exp(-5.5f * d)); if (Mathf.Abs(spin) < 420) spin += -Mathf.Sin((ang - 90) * Mathf.Deg2Rad) * 1500 * d * (1 - Mathf.Abs(spin) / 420); ang += spin * d; float turns = spin * d / 360;      // 화면에서 시계 방향이 감는 쪽
            if (Mathf.Abs(spin) > 60 && start < 0) start = s; if (turns > 0) { moved = true; back = 0; if (slack > .015f) slack = Mathf.Max(.0f, slack - turns * .055f); else wound = Mathf.Min(1, wound + turns / Need); } else { back -= turns; if (slack < .7f && back > .6f) slack += -turns * .05f; if (slack > .03f && !film.enabled) Hang(true); if (back > 2.5f) { back = -4; Say("어, 더 풀리네. 이쪽 아니었나."); } }
            var jig = pen.rotation * new Vector3(Mathf.Sin(ang * Mathf.Deg2Rad), Mathf.Cos(ang * Mathf.Deg2Rad), 0) * Mathf.Min(.006f, Mathf.Abs(spin) * .000004f); pen.position = P() + jig; me.reach = pen.TransformPoint(0, 0, -.035f); me.reachW = 1; tape.SetPositionAndRotation(Hub(ang) + jig + pen.forward * (.015f + .010f * Mathf.Clamp01(fast * 2)), Turn(ang)); hubs[0].localRotation = Quaternion.Euler(0, 0, -ang); hubs[1].localRotation = Quaternion.Euler(0, 0, -ang * 1.4f); Packs(); Rope(); total += Mathf.Abs(spin) * d; if ((tick += Mathf.Abs(spin) * d) > 60) { tick %= 60; Snd(Jjae.C, .10f + .06f * Mathf.Min(1, Mathf.Abs(spin) / 1500), .9f + Mathf.Abs(spin) / 2600); } if (total > 360) { total -= 360; if (Mathf.Abs(spin) > 1100) Snd("hwik", .10f, 1.2f + Mathf.Abs(spin) / 4000); }
            // 너무 빠르면 볼펜에서 슬슬 밀려 나오다가 휙
            fast = Mathf.MoveTowards(fast, Mathf.Abs(spin) > 2050 ? 1 : 0, d * (Mathf.Abs(spin) > 2050 ? 1.9f : 1.2f)); if (fast >= 1) { fast = 0; yield return Fly(); start -= 0; t.talk.Hint("마우스", "빙빙 돌리기", "E", "그만 감기"); } if (Pad.Use && s > .5f || Pad.Back) break;
        }
        bool done = wound >= 1 && slack <= .015f; if (done && moved && need0 < .1f) { float sec = s - Mathf.Max(0, start); Snd("tok", .5f, 2); Record("감기", 1); if (!Robot || sec > 0) Beat("테이프", sec, true, "초", 16, 11, 8); } spin = 0; Keep(); film.enabled = slack > .02f && !done; if (done) slack = 0;
        var pt = tape.position; var qt = tape.rotation; yield return Over(.2f, u => { me.reach2 = Vector3.Lerp(T.TransformPoint(-.12f, .64f, .12f), tape.position - Vector3.up * .02f, Ease(u)); me.reachW2 = Ease(u); }); yield return Over(.24f, u => { pen.position = P() - pen.forward * .12f * Ease(u); me.reach = pen.TransformPoint(0, 0, -.035f); }); var pp = pen.position; yield return Over(.2f, u => { pen.position = Vector3.Lerp(pp, T.TransformPoint(.12f, .46f, .08f), Ease(u)); me.reach = pen.position; }); pen.gameObject.SetActive(false); yield return Over(.2f, u => { me.reach = Vector3.Lerp(T.TransformPoint(.12f, .46f, .08f), tape.position - Vector3.up * .03f, Ease(u)); me.reachW2 = 1 - Ease(u); tape.position = Vector3.Lerp(pt, T.TransformPoint(.05f, .76f, .24f), Ease(u)); });
    }
    int fell;
    IEnumerator Fly()
    {
        fell++; t.talk.Hint(); Snd("hwik", .6f, .8f); Say("어어!"); me.Face(3); var p = tape.position; float side = spin > 0 ? 1 : -1; var v = T.right * side * R(.5f, .9f) + T.forward * R(.35f, .6f) + Vector3.up * 1.7f; float w = spin * .6f; Vector3 ax = pen.forward; while (p.y > .012f || v.y > 0) { yield return null; v.y -= 9.8f * dt; p += v * dt; p.y = Mathf.Max(.010f, p.y); tape.SetPositionAndRotation(p, Quaternion.AngleAxis(w * dt, ax) * tape.rotation); Rope(); } slack = Mathf.Min(.6f, slack + .28f); Hang(true); Snd("teok", .6f, 1.8f); Snd("tagak", .4f, 1.5f); var flat = Quaternion.Euler(90, R(0, 360), 0); var q0 = tape.rotation; var slide = new Vector3(v.x, 0, v.z) * .10f; yield return Over(.16f, u => { tape.SetPositionAndRotation(p + slide * u + Vector3.up * .03f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(q0, flat, u)); Rope(); }); p = tape.position;
        yield return W(.25f); Say("아, 이거 언제 다시 다 감아.", "너무 신나게 돌렸나."); me.Face(4); var back = T.position; var yaw = T.rotation; var to = p - T.position; to.y = 0; var at = p - to.normalized * .32f; at.y = back.y; yield return Over(.34f, u => { T.SetPositionAndRotation(Vector3.Lerp(back, at, Ease(u)), Quaternion.Slerp(yaw, Quaternion.LookRotation(to), Ease(u))); pen.position = T.TransformPoint(.10f, .60f, .16f); me.reach = pen.TransformPoint(0, 0, -.035f); Rope(); }); me.Go(Acting.Squat, 3.2f); yield return Over(.34f, u => { me.reach2 = Vector3.Lerp(T.TransformPoint(-.14f, .5f, .12f), p + Vector3.up * .02f, Ease(u)); me.reachW2 = Ease(u); pen.position = T.TransformPoint(.12f, .42f, .2f); me.reach = pen.TransformPoint(0, 0, -.035f); Rope(); }); Snd("tok", .3f, 1.6f); me.Go(Wind_, 2.8f);
        me.Face(0); spin = 0; ang = 90; var qa = tape.rotation; yield return Over(.45f, u => { T.SetPositionAndRotation(Vector3.Lerp(at, back, Ease(u)), Quaternion.Slerp(Quaternion.LookRotation(to), yaw, Ease(u))); var c = T.TransformPoint(.055f, .775f, .30f); pen.SetPositionAndRotation(Vector3.Lerp(T.TransformPoint(.12f, .42f, .2f), c, Ease(u)), T.rotation * Quaternion.Euler(-4, -6, 0)); me.reach = pen.TransformPoint(0, 0, -.035f); var h = pen.position - pen.rotation * Quaternion.Euler(0, 0, ang) * new Vector3(.0195f, .001f, 0) + pen.forward * .015f; tape.SetPositionAndRotation(Vector3.Lerp(p, h, Ease(u)), Quaternion.Slerp(qa, pen.rotation * Quaternion.Euler(0, 0, ang), Ease(u))); me.reach2 = tape.position - Vector3.up * .025f; Rope(); }); Snd("tagak", .4f, 1.8f); yield return Over(.12f, u => me.reachW2 = 1 - u);
    }

    // ④ 듣기. 녹음한 그대로 나옴. 디제이 말도 같이. 가끔 씹힘
    IEnumerator Listen()
    {
        Eye(); me.Go(Desk, 3); t.talk.Hint("왼쪽 단추", "멈추기", "Esc", "그만"); yield return Tap(1, true); press = -1; playing = latch = true; yield return Drop(.2f); hiss.volume = 0; float p = 0, chew = chews == 0 && !(Robot && chews > 0) || Random.value < .22f ? R(4.5f, Mathf.Clamp(len * .6f, 5, 11)) : 999; if (len < 5.5f) chew = 999; var c = Norae.Clip(took); bool dj1 = false, dj2 = false; float L = Norae.Len(took), wow = 1; next = 1; song.pitch = 1;
        while (p < len)
        {
            yield return null; p += dt * wow; float at = from + p; hiss.volume = Mathf.Lerp(hiss.volume, .045f, dt * 5); if (at >= 0 && at < L - .1f) { if (song.clip != c || !song.isPlaying) { song.clip = c; song.time = at; song.Play(); } song.volume = at < chat ? .22f : .5f; } else if (song.isPlaying) song.Stop(); if (!dj1 && at < chat - .3f) { dj1 = true; Dj(chat - at > 2.4f ? "네, 그럼 노래 듣고 올게요." : "노래 틀어 드릴게요.", .8f); } if (!dj2 && at > L + .3f) { dj2 = true; Dj("네, 잘 들으셨나요.", .8f); } me.Kick(12, 26 * dt * Mathf.Sin(Time.time * 6.2f * Mathf.PI)); wound = 1 - p / Mathf.Max(len, 1);
            if (p > chew) { float w = 0; Say("어, 소리가 왜 이래."); me.Face(3); while (w < 1.3f) { yield return null; w += dt; wow = Mathf.Lerp(1, .35f, w / 1.3f) + .16f * Mathf.Sin(w * 31) * (w / 1.3f); song.pitch = Mathf.Max(.2f, wow); if (Time.frameCount % 9 == 0) Snd("sabak", .14f, 1.8f); } song.Stop(); Snd("tagak", .7f, .7f); chews++; slack = R(.42f, .56f); playing = latch = false; Say("아, 씹혔어! 누나 테이프인데.", "이 라디오는 왜 테이프를 먹어."); yield return W(.5f); me.Face(0); next = 2; song.pitch = 1; Keep(); yield break; } if (Pad.Click && p > .4f || Pad.Back || Robot && p > 5 && chews > 0) { if (Pad.Back) next = 0; break; }
        }
        song.Stop(); song.pitch = 1; hiss.volume = 0; yield return Tap(4); playing = latch = false; if (p >= len) { wound = 0; Say(from < chat - .15f ? "아, 아저씨 말만 안 들어갔으면 되는데." : "이거 누나가 맨날 따라 부르는 노래인데."); } else if (wound > .97f) wound = 1; Keep(); yield return Drop(.2f); if (Robot) next = 0;
    }
    static int chews;
}
