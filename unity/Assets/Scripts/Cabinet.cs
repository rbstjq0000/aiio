using System.Collections;
using UnityEngine;

// 오락기. 아무도 안 하면 혼자 돌아가고, 동전 넣으면 방구차 대작전을 진짜로 할 수 있음
public class Cabinet : Thing
{
    public Renderer screen; public Transform stick; public Transform[] btn; public Texture2D sheet, back; public TextAsset rects; public AudioSource speaker, song;
    Banggu game; Texture2D tex; Vector3[] btn0; float lean, press, late, songVol; static string Best => Debug.isDebugBuild ? "banggu_best_test" : "banggu_best"; static readonly int Map = Shader.PropertyToID("_BaseMap");
    public Banggu Game => game;

    void Awake() { Make(); btn0 = System.Array.ConvertAll(btn, b => b.localPosition); if (song) songVol = song.volume; game.bip = (a, b, c, d) => Sfx.Bip(speaker, a, b, c, d); game.best = PlayerPrefs.GetInt(Best, 0); }

    void Make()
    {
        if (game != null) return;
        game = new Banggu(sheet, back, rects.text); tex = new Texture2D(Banggu.W, Banggu.H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
        var m = new MaterialPropertyBlock(); m.SetTexture(Map, tex); screen.SetPropertyBlock(m);
    }

    void Update()
    {
        if (game.mode == Banggu.Mode.Demo) game.Step(Time.deltaTime, 0, false);
        if ((late -= Time.deltaTime) > 0) return; late = 1 / 45f; Show();
    }

    void Show() { game.Draw(); tex.SetPixels32(game.px); tex.Apply(false); }

    public override Vector3 Mark => At(0, -.30f, 1.13f);
    public override float Far(Vector3 who) { var p = At(0, -.62f, 0); return Vector2.Distance(new Vector2(p.x, p.z), new Vector2(who.x, who.z)); }

    Pose Shot { get { var p = At(.03f, -1.06f, 1.77f); return new Pose(p, Quaternion.LookRotation(At(0, -.05f, 1.205f) - p)); } }

    // 손잡이랑 단추에 손 올리기
    void Hands(Toucher t, float w)
    {
        stick.localRotation = Quaternion.Euler(0, 0, 20 * lean); for (int i = 0; i < 3; i++) if (btn0 != null) btn[i].localPosition = btn0[i] - Vector3.up * (i == 1 ? .009f * press : 0);
        var l = t.body.grip[1]; l.w = w; l.ext = .055f; l.spread = 1.1f; l.at = stick.position + stick.up * .085f; var r = t.body.grip[0]; r.w = w; r.ext = .085f; r.spread = 1.1f; r.at = btn[1].position + Vector3.up * (.022f * (1 - press) + .006f);
        t.body.lean = 9 * w; t.body.tiptoe = .55f * w;
    }

    public override IEnumerator Use(Toucher t)
    {
        if (t.Holding) { t.Me("다 먹고 하자.", "손 끈적한데."); yield break; }
        if (Purse.Won < 100) { t.Me("백 원도 없네.", "아, 백 원만 있으면."); yield break; }
        // 앞에 있는 의자를 비켜서 옆으로 돌아 들어감
        var p = transform.InverseTransformPoint(t.transform.position); Vector3? via = null; if (p.z > .78f && p.x > -.05f) via = At(.30f, -.80f, 0);
        yield return t.Go(At(0, -.545f, 0), Yaw(0, 1), via); t.cam.shot = Shot; t.cam.shotFov = 37; t.cam.shooting = t.talk.low = true; t.Look(screen.bounds.center);
        yield return Over(.35f, u => Hands(t, Ease(u))); Sfx.Play(t.ear, "coin", .7f); Purse.Money(-100); Dogam.Norida("방구차", () => t && t.walk.busy); yield return new WaitForSeconds(.45f);
        game.Play(); if (song) StartCoroutine(Duck(.18f)); float time = 0, hurt = 0; bool nag = false; int score = 0; t.talk.Hint("A D", "운전", "Space", "연기", "Esc", "그만"); if (Random.value < .4f) t.Lady(false, "백 원에 한 판이다, 얘.", "발로 차지 마라. 그거 비싼 거다.");
        while (true)
        {
            yield return null; float dt = Time.deltaTime; time += dt; bool on = game.mode == Banggu.Mode.Play, fire = on && Pad.Fire; float mx = on ? Pad.Move.x : 0; float shook = game.shake; game.Step(dt, mx, fire);
            lean = Mathf.Lerp(lean, mx, 1 - Mathf.Exp(-22 * dt)); press = Mathf.MoveTowards(press, fire ? 1 : 0, dt * 16); if (game.shake > shook) hurt = 1; hurt = Mathf.MoveTowards(hurt, 0, dt * 3.2f);
            Hands(t, 1); t.body.hop = Mathf.Sin(hurt * Mathf.PI) * .035f; score = game.score;
            if (time > 45 && !nag) { nag = true; t.Lady(false, "눈 나빠진다, 얘.", "그거 앉은 애마다 한나절이다."); }
            if (on && game.mode == Banggu.Mode.Over)
            {
                t.talk.Hint("E", "한 판 더", "Esc", "그만"); if (game.record) { PlayerPrefs.SetInt(Best, game.best); PlayerPrefs.Save(); }
                if (game.top) IceBox.gift = true; if (game.top) t.Lady(true, "어머, 일 등이 바뀌었네. 하드 하나 먹어라."); else if (game.record && score > 0) t.Me("이거 덕배한테 자랑해야지."); else if (Random.value < .5f) t.Me("거기서 연기를 왜 아꼈지.", "한 판이면 백 원인데.");
            }
            if (game.mode == Banggu.Mode.Over && Pad.Use && Purse.Won < 100) { Sfx.Play(t.ear, "tok", .4f, .8f); t.Me("어, 백 원도 안 남았네."); } else if (game.mode == Banggu.Mode.Over && Pad.Use) { Purse.Money(-100); Dogam.Norida("방구차", () => t && t.walk.busy); Sfx.Play(t.ear, "coin", .7f); game.Play(); time = 0; t.talk.Hint("A D", "운전", "Space", "연기", "Esc", "그만"); }
            if (Pad.Back) break;
        }
        if (game.record) { PlayerPrefs.SetInt(Best, game.best); PlayerPrefs.Save(); }
        game.Demo(); if (song) StartCoroutine(Duck(1)); t.talk.Hint(); t.cam.shooting = t.talk.low = false; lean = press = 0; yield return Over(.28f, u => Hands(t, 1 - Ease(u)));
    }

    IEnumerator Duck(float k) { float a = song.volume; yield return Over(.7f, u => song.volume = Mathf.Lerp(a, songVol * k, u)); }

    public override bool Still(Toucher t, int k)
    {
        Make(); if (k > 1) return false;
        if (k == 0) { for (int i = 0; i < 200; i++) game.Step(.03f, 0, false); Show(); t.transform.SetPositionAndRotation(At(0, -.545f, 0), Quaternion.Euler(0, Yaw(0, 1), 0)); lean = .8f; press = 1; Hands(t, 1); t.Look(screen.bounds.center); t.cam.transform.SetPositionAndRotation(At(-1.1f, -1.7f, 1.45f), Quaternion.LookRotation(At(0, -.35f, .95f) - At(-1.1f, -1.7f, 1.45f))); t.cam.GetComponent<Camera>().fieldOfView = 40; return true; }
        game.Play(); for (int i = 0; i < 260; i++) game.Step(.03f, Mathf.Sin(i * .07f), i % 40 < 26); Show(); t.transform.SetPositionAndRotation(At(0, -.545f, 0), Quaternion.Euler(0, Yaw(0, 1), 0)); lean = .8f; press = 1; Hands(t, 1); t.Look(screen.bounds.center); t.cam.transform.SetPositionAndRotation(Shot.position, Shot.rotation); t.cam.GetComponent<Camera>().fieldOfView = 37; return true;
    }
}
