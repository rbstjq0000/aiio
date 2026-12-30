using System.Collections;
using System.Linq;
using UnityEngine;

// 운동회 순서표. 여기서 E를 누르면 열 종목을 차례대로 함. 한 종목 끝날 때마다 점수판이 바뀌고, 박이 터지면 점심시간, 다 끝나면 본부석에서 도장을 공책으로 바꿈
// 중간에 그만두면 다음에 그 종목부터 이어서 함
public class UnDay : Thing
{
    public Jeomsu board; public Ajeossi sam; public Gwanjung gwan; public Undong[] games; public static int blue, white; Toucher t; Hud Hud_ => games[0].hud;
    static bool Memo => Purse.memo; static int Get(string k) => Memo ? 0 : PlayerPrefs.GetInt(k, 0); static void Put(string k, int v) { if (!Memo) PlayerPrefs.SetInt(k, v); }
    public static int From = -1; [System.NonSerialized] public string where = "";      // From은 시험에서 몇 번째부터 할지
    public override Vector3 Mark => At(0, 0, 1.86f); public override float Far(Vector3 who) { var d = who - At(0, -.85f, 0); d.y = 0; return Mathf.Max(0, d.magnitude - .35f); }
    static AudioClip Mic => Sfx.New("un마이크", .9f, (t, r) => Mathf.Sin(t * 6.2832f * (1180 + 30 * Mathf.Sin(t * 9))) * .20f * Mathf.Clamp01(t * 6) * Mathf.Clamp01((.62f - t) * 5) + (t < .03f || t > .70f && t < .73f ? ((float)r.NextDouble() - .5f) * .7f : 0));
    void Cam(Vector3 p, Vector3 look, float fov, bool cut = true) { t.cam.shot = new Pose(p, Quaternion.LookRotation(look - p)); t.cam.shotFov = fov; t.cam.shooting = true; if (cut) t.cam.Cut(); }
    static Vector3 P(float x, float y, float z = 0) => new Vector3(-x, z, -y);
    // 말은 Malssi/놀이/UnDay.txt에서. nugu는 글 속 {}에 들어갈 말
    void Mal(Acting a, string who, string when, string nugu = null, bool tail = true) { var s = Malssi.Neo(Malssi.Get(who, when, "UnDay"), nugu); if (s != "") t.talk.Tell(a.Head, s, false, tail); }

    public override IEnumerator Use(Toucher tt)
    {
        t = tt; yield return t.Go(At(0, -.85f, 0), 180); int i = From >= 0 ? From : Get("운동회칸"); if (i <= 0 || i >= games.Length) { i = Mathf.Max(0, From); blue = white = 0; Undong.Books = 0; } else { blue = Get("운동회청"); white = Get("운동회백"); Undong.Books = Get("운동회공책"); } board.Set(blue, white, true);
        Cam(At(-.10f, -1.02f, 1.20f), At(0, 0, 1.08f), 52, false); t.talk.Hint("E", i == 0 ? "운동회 시작" : games[i].word + "부터 이어서", "Esc", "그만"); where = "순서"; yield return null; while (!Pad.Use && From < 0) { if (Pad.Back) { t.cam.shooting = false; t.talk.Hint(); where = ""; yield break; } yield return null; } t.talk.Hint();
        Undong.series = true; bool quit = false; if (i == 0) yield return Open_();
        for (; i < games.Length; i++)
        {
            var g = games[i]; Put("운동회칸", i); Put("운동회청", blue); Put("운동회백", white); Put("운동회공책", Undong.Books); where = "방송"; Sfx.Play(t.ear, Mic, .35f); Cam(P(-7.6f, 8.2f, 1.7f), P(-11.2f, 13.4f, 3.0f), 40); Hud_.Show(true); Hud_.Big($"{i + 1}. {g.word}", 1.7f, new Color32(255, 247, 226, 255)); yield return new WaitForSeconds(1.7f); bool twice = i == games.Length - 1; if (twice) { Sfx.Play(t.ear, "ting", .5f); gwan.Up(0, .8f, 1.4f); gwan.Up(1, .8f, 1.4f); Hud_.Big("점수 두 배!", 1.5f, new Color32(255, 226, 92, 255)); yield return new WaitForSeconds(1.5f); } Hud_.Show(false);
            g.won = -1; where = g.word; yield return g.Use(t); if (g.won < 0) { quit = true; break; } int b = g.won > .9f ? 30 : g.won > .4f ? 20 : 10, w = 40 - b; if (g.place_ > 0) { b = g.place_ == 1 ? 30 : g.place_ == 2 ? 20 : 10; w = 40 - b; } if (twice) { b *= 2; w *= 2; } int lead = blue - white; blue += b; white += w; yield return Score(lead, i); if (i == 4) yield return Lunch();
        }
        if (!quit) { Put("운동회칸", 0); yield return Close(); } Undong.series = false; where = ""; Hud_.Show(false); t.cam.shooting = false; gwan.Calm(); t.talk.Hint(); if (From >= 0) Application.Quit();
    }

    IEnumerator Open_()
    {
        where = "개회"; var k = games[0].pals; Cam(P(9.5f, 3.2f, 2.0f), P(-2, -13, 1.1f), 58); gwan.Up(0, .9f, 3); StartCoroutine(Later(.8f, () => gwan.Up(1, .9f, 2.4f))); Sfx.Play(t.ear, Mic, .3f); Hud_.Show(true); Hud_.Big("새싹초 봄 운동회", 2.4f, new Color32(255, 226, 92, 255)); yield return new WaitForSeconds(2.6f); var d = games[0].him; Mal(d, "덕배", "개회"); Cam(d.transform.position + d.transform.forward * 1.7f + Vector3.up * 1.12f + d.transform.right * .3f, d.Head.position + Vector3.up * .02f, 36); d.Face(2); yield return new WaitForSeconds(2.6f); d.Face(0); Hud_.Show(false);
    }
    static string Su(int n) => (n >= 200 ? "이백" : n >= 100 ? "백" : "") + new[] { "", "십", "이십", "삼십", "사십", "오십", "육십", "칠십", "팔십", "구십" }[n / 10 % 10];
    IEnumerator Later(float s, System.Action f) { yield return new WaitForSeconds(s); f(); }

    // 점수판. 숫자가 촤르르 올라감
    IEnumerator Score(int lead, int i)
    {
        where = "점수"; t.body.speed = 0; Cam(P(13.4f, 9.9f, 1.75f), P(14.6f, 13.55f, 3.22f), 40); yield return new WaitForSeconds(.45f); board.Set(blue, white, false); while (board.Rolling) { Sfx.Play(t.ear, "tak", .14f, Random.Range(1.4f, 1.7f)); yield return new WaitForSeconds(.045f); } Sfx.Play(t.ear, "ting", .5f); int now = blue - white; gwan.Up(now > lead ? 0 : 1, .8f, 1.6f); yield return new WaitForSeconds(.35f);
        // 거의 덕배가 말하고, 사이사이 현우가 몇 점 차이인지 세거나 지혜가 물어봄
        var d = games[0].him; var k = games[0].pals; string ap = now > 0 ? "청앞" : "백앞"; int gap = Mathf.Abs(now), left = games.Length - 1 - i;
        if (now == 0) Mal(d, "덕배", "같음", null, false); else if (left == 0) Mal(d, "덕배", ap + "끝", null, false); else if (now * lead < 0) Mal(d, "덕배", now > 0 ? "청군뒤집음" : "백군뒤집음", null, false); else if (i % 5 == 1) Mal(k[0], "현우", gap <= 20 ? ap + "조금" : "점수", Su(gap), false); else if (i % 4 == 3) Mal(k[1], "지혜", ap, null, false); else Mal(d, "덕배", now > 0 && left == 1 ? "청앞막판" : ap, null, false);
        yield return new WaitForSeconds(2.0f);
    }

    // 점심시간. 돗자리에 둘러앉아 김밥
    static readonly Acting.Pose Sit = new Acting.Pose().Hip(0, -.450f, -.10f, -6).Back(14, 0, 0, 12, 0, 0).Head(-4).Hand(.075f, .36f, .27f, -.075f, .36f, .27f).Elbow(1.4f, 1.4f, .1f, .1f).Foot(.02f, 0, .19f, -.02f, 0, .19f).Tip(-4, -4, 12, -12);
    IEnumerator Lunch()
    {
        where = "점심"; Buri.quiet = true; yield return Trip.Dark(true); gwan.Calm(); Hud_.Show(true); var c = P(-22.4f, 4.4f); var who = new[] { games[0].me, games[0].him, games[0].pals[0], games[0].pals[1] }; var spots = new[] { P(-22.15f, 3.62f), P(-22.7f, 5.22f), P(-23.45f, 3.95f), P(-21.45f, 4.9f) }; var was = who.Select(a => (a.transform.position, a.transform.rotation)).ToArray(); var box = new[] { P(-22.70f, 4.42f, .16f), P(-22.13f, 4.33f, .16f) };
        for (int i = 0; i < 4; i++) { var b = who[i].transform; b.position = new Vector3(spots[i].x, b.position.y, spots[i].z); var f = c - spots[i]; f.y = 0; b.rotation = Quaternion.LookRotation(f); who[i].Snap(Sit); who[i].Face(0); }
        Cam(P(-20.55f, 3.15f, 1.12f), P(-22.6f, 4.45f, .52f), 46); yield return null; yield return Trip.Dark(false, .35f); Hud_.Big("점심시간", 1.5f, new Color32(255, 247, 226, 255)); yield return new WaitForSeconds(.8f); t.talk.Hint("E", "김밥 먹기"); var rice = Stuff.One.Plain(new Color32(32, 42, 34, 255), .5f); var white_ = Stuff.One.Plain(new Color32(248, 242, 228, 255), .4f); int ate = 0; float idle = 0; int said = 0, ja = Random.Range(2, 4);
        while (ate < 3)
        {
            idle += Time.deltaTime; if (said == 0 && idle > .6f) { said = 1; Mal(who[1], "덕배", "점심"); StartCoroutine(Bite(who[1], box[0], rice, white_)); } if (said > 0 && said < 3 && idle > said * 2.7f + .5f) { said++; Mal(who[ja], ja == 2 ? "현우" : "지혜", "점심"); StartCoroutine(Bite(who[ja], box[ja - 2], rice, white_)); ja = 5 - ja; }
            if (Pad.Use || Memo && idle > 1.5f + ate * 2.4f) { t.talk.Hint(); yield return Bite(who[0], box[1], rice, white_); ate++; if (ate < 3) t.talk.Hint("E", "하나 더"); } yield return null;
        }
        t.talk.Hint(); yield return new WaitForSeconds(1.6f); Mal(who[1], "덕배", "점심끝"); yield return new WaitForSeconds(1.5f); yield return Trip.Dark(true); Hud_.Show(false); for (int i = 0; i < 4; i++) { who[i].Off(); who[i].transform.SetPositionAndRotation(was[i].Item1, was[i].Item2); } Buri.quiet = false; yield return new WaitForSeconds(.4f); yield return Trip.Dark(false);
    }
    // 하나 집어서 입에 쏙
    IEnumerator Bite(Acting a, Vector3 box, Material nori, Material rice)
    {
        var n = Nyam.Of(a.folk); var g = new GameObject("김밥").transform; var o = new GameObject("김").transform; o.SetParent(g, false); o.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Rod; o.gameObject.AddComponent<MeshRenderer>().sharedMaterial = nori; o.localScale = new Vector3(.050f, .015f, .050f); var q = new GameObject("밥").transform; q.SetParent(g, false); q.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Rod; q.gameObject.AddComponent<MeshRenderer>().sharedMaterial = rice; q.localScale = new Vector3(.042f, .0156f, .042f); g.gameObject.SetActive(false); var at = box + new Vector3(Random.Range(-.08f, .08f), 0, Random.Range(-.05f, .05f)); a.See(at); Momjit.Nip(a);
        for (float x = 0; x < .42f; x += Time.deltaTime) { a.reach = Vector3.Lerp(a.Palm, at, x / .42f); a.reachW = Mathf.SmoothStep(0, 1, x / .3f); yield return null; } g.gameObject.SetActive(true); Sfx.Play(t.ear, "sarak", .2f, 1.4f); a.lookW = 0;
        for (float x = 0; x < .5f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .5f); var lip = n.Lips + a.transform.right * .02f; a.reach = Vector3.Lerp(at, lip, u) + Vector3.up * .05f * Mathf.Sin(u * Mathf.PI); g.position = a.reach; g.rotation = Quaternion.LookRotation(a.transform.forward) * Quaternion.Euler(90 * u, 0, 0); if (u > .4f) n.Come(g.position, 1); yield return null; }
        n.Bite(Nyam.Tteok, .8f); Destroy(g.gameObject); for (float x = 0; x < .35f; x += Time.deltaTime) { a.reachW = 1 - x / .35f; yield return null; } a.reachW = 0; Momjit.Nip(a, 0, false);
    }

    // 폐회식. 이긴 편 만세, 도장은 공책으로
    IEnumerator Close()
    {
        where = "폐회"; int w = blue > white ? 0 : blue < white ? 1 : -1; Cam(P(8.5f, 5.5f, 2.2f), P(-1, -13, 1.2f), 60); Hud_.Show(true); Hud_.Big(w == 0 ? "청군 우승!" : w == 1 ? "백군 우승!" : "비겼다", 2.4f, new Color32(255, 226, 92, 255)); Sfx.Play(t.ear, w == 1 ? "lose" : "win", .8f); if (w >= 0) gwan.Up(w, 1, 4); else { gwan.Up(0, 1, 4); gwan.Up(1, 1, 4); } yield return new WaitForSeconds(2.8f); int n = Undong.Books + (w == 0 ? 2 : 1); Undong.Books = 0;
        Buri.quiet = true; yield return Trip.Dark(true); var me = games[0].me; var him = games[0].him; void Set(Acting a, float x, float y, float yaw) { a.Off(); a.transform.SetPositionAndRotation(new Vector3(-x, a.transform.position.y, -y), Quaternion.Euler(0, yaw, 0)); } Set(me, 6.3f, 13.02f, 180); Set(him, 7.15f, 12.75f, 200); var rest = games[0].pals; var old = rest.Select(a => (a.transform.position, a.transform.rotation)).ToArray(); for (int i = 0; i < rest.Length; i++) { float x = 8.3f + .62f * (i % 4) + .2f * (i / 4), y = 12.9f - .7f * (i / 4) - .12f * (i % 3); Set(rest[i], x, y, Mathf.Atan2(x - 6.3f, y - 13.1f) * Mathf.Rad2Deg); rest[i].See(P(6.3f, 13.1f, 1.0f)); } var sheet = games[0].paperMat; var pile = new GameObject("받은 공책").transform; var paper = Stuff.One.Plain(new Color32(250, 246, 234, 255), .1f); int show = Mathf.Min(n, 12); for (int i = 0; i < show; i++) Book(pile, i, sheet, paper); pile.gameObject.SetActive(false); var top = P(6.3f, 13.62f, .765f); pile.position = top; pile.rotation = Quaternion.Euler(0, 180, 0);
        Cam(P(5.35f, 12.35f, 1.30f), P(6.42f, 13.45f, .92f), 44); yield return Trip.Dark(false); me.Go(Acting.Stand); me.See(top); him.Go(Acting.Stand); him.See(top); pile.gameObject.SetActive(true); for (int i = 0; i < show; i++) pile.GetChild(i).gameObject.SetActive(false); for (int i = 0; i < show; i++) { pile.GetChild(i).gameObject.SetActive(true); Sfx.Play(t.ear, "tuk", .35f, 1.1f + i * .03f); yield return new WaitForSeconds(.13f); } Hud_.Big($"공책 {n}권", 2.2f, new Color32(255, 247, 226, 255));
        for (float x = 0; x < .5f; x += Time.deltaTime) { me.reach = top + Vector3.right * -.09f; me.reach2 = top + Vector3.right * .09f; me.reachW = me.reachW2 = Mathf.SmoothStep(0, 1, x / .4f); yield return null; } var from = pile.position; me.Face(2); for (float x = 0; x < .6f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .6f); pile.position = Vector3.Lerp(from, me.transform.position + me.transform.forward * .27f + Vector3.up * .62f, u) + Vector3.up * .06f * Mathf.Sin(u * Mathf.PI); me.reach = pile.position - me.transform.right * -.105f + Vector3.up * .01f; me.reach2 = pile.position - me.transform.right * .105f + Vector3.up * .01f; yield return null; }
        me.lookW = 0; Mal(him, "덕배", w == 0 ? "폐회청" : w == 1 ? "폐회백" : "폐회비김"); him.See(pile.position); yield return new WaitForSeconds(3); int have = Get("공책") + n; Put("공책", have); yield return Trip.Dark(true); Destroy(pile.gameObject); me.Off(); me.Face(0); him.Off(); for (int i = 0; i < rest.Length; i++) { rest[i].lookW = 0; rest[i].transform.SetPositionAndRotation(old[i].Item1, old[i].Item2); } Buri.quiet = false; Hud_.Show(false); yield return Trip.Dark(false);
    }
    static void Book(Transform up, int i, Material sheet, Material paper)
    {
        var b = new GameObject("공책").transform; b.SetParent(up, false); b.localPosition = new Vector3(Mathf.Sin(i * 5.1f) * .006f, .006f + i * .0115f, Mathf.Cos(i * 3.7f) * .005f); b.localRotation = Quaternion.Euler(0, Mathf.Sin(i * 2.3f) * 5, 0); var c = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(c.GetComponent<Collider>()); c.transform.SetParent(b, false); c.transform.localScale = new Vector3(.156f, .011f, .220f); c.GetComponent<Renderer>().sharedMaterial = paper;
        var m = new Mesh(); float x0 = i % 2 == 0 ? 0 : .25f, u0 = 1 - (520 + 724) / 2048f, h = 724 / 2048f; m.vertices = new[] { new Vector3(-.078f, .0058f, -.110f), new Vector3(.078f, .0058f, -.110f), new Vector3(-.078f, .0058f, .110f), new Vector3(.078f, .0058f, .110f) }; m.uv = new[] { new Vector2(x0, u0), new Vector2(x0 + .25f, u0), new Vector2(x0, u0 + h), new Vector2(x0 + .25f, u0 + h) }; m.triangles = new[] { 0, 2, 1, 1, 2, 3 }; m.normals = Enumerable.Repeat(Vector3.up, 4).ToArray(); var q = new GameObject("표지"); q.transform.SetParent(b, false); q.AddComponent<MeshFilter>().sharedMesh = m; q.AddComponent<MeshRenderer>().sharedMaterial = sheet;
    }
}
