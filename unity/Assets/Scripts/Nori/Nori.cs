using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

// 놀이 서른다섯 개를 고르고 돌리는 판. 놀이 하나하나는 Game을 물려받음
public class Nori : MonoBehaviour
{
    public class Info { public string name, place, how; public string[] keys; public Func<Game> make; public Info(string p, string n, string h, Func<Game> m, params string[] k) { place = p; name = n; how = h; make = m; keys = k; } }

    public static readonly string[] Places = { "골목", "학교", "놀이터", "시장", "시내", "바다", "뒷산" };
    public static readonly Info[] All =
    {
        new Info("골목", "딱지치기", "들뜬 모서리 바로 옆 바닥을 세게 치면 바람에 넘어감", () => new Ddakji(), "마우스", "겨누기", "누르기", "힘 모아 치기", "A D", "딱지 바꾸기"),
        new Info("골목", "구슬치기", "세모 안 구슬을 밖으로 쳐내면 내 것", () => new Marble(), "마우스", "뒤로 당겼다 놓기"),
        new Info("골목", "고무줄놀이", "발밑에 온 글자를 박자에 맞춰 누름. 갈수록 줄이 높아짐", () => new Gomujul(), "A D", "왼발 오른발", "Space", "넘기"),
        new Info("골목", "얼음땡", "잡힐 것 같으면 얼음. 얼면 친구가 땡 해 줄 때까지 못 움직임", () => new Ice(), "WASD", "달리기", "Space", "얼음"),
        new Info("골목", "지옥탈출", "술래가 지옥이라고 할 때 땅에 있으면 걸림. 깃발 다섯 개 다 모으기", () => new Hell(), "WASD", "달리기"),
        new Info("학교", "지우개 따먹기", "튕겨서 상대 지우개 위에 올라타면 이김. 책상에서 떨어지면 짐", () => new Eraser(), "마우스", "뒤로 당겼다 놓기"),
        new Info("학교", "공기놀이", "하나 던져 놓고 그사이에 바닥 돌을 쓸어 담은 뒤 받기", () => new Gonggi(), "마우스", "손", "누르기", "던지기, 줍기"),
        new Info("학교", "긴 줄넘기", "줄이 발밑에 올 때 뛰기. 노래가 시키는 것도 해야 함", () => new Rope(), "Space", "뛰기", "S", "땅 짚기", "A", "뒤로 돌기"),
        new Info("학교", "말뚝박기", "첫 애일수록 멀리 뛰어야 뒤에 탈 자리가 남음. 다 타면 버티기", () => new Horse(), "Space", "힘 모아 뛰기", "A D", "버티기"),
        new Info("학교", "승부차기", "다섯 번씩 차고 막음. 막을 때는 차는 애 몸이 기우는 쪽을 봄", () => new Penalty(), "마우스", "겨누기", "누르기", "차기", "A S D", "막기"),
        new Info("시장", "팽이치기", "줄을 감아 돌리고 부딪쳐서 먼저 쓰러뜨림", () => new Top(), "A D", "번갈아 감기", "WASD", "몰기", "Space", "채찍"),
        new Info("시장", "제기차기", "발 높이까지 떨어졌을 때 참. 가운데서 찰수록 곧게 올라감", () => new Jegi(), "A D", "움직이기", "Space", "차기"),
        new Info("시장", "묵찌빠 기계", "기계마다 버릇이 하나 있음. 알아내면 메달을 다 땀", () => new Mukjji(), "A", "묵", "S", "찌", "D", "빠"),
        new Info("시장", "달고나", "선을 따라 살살 긁음. 쉬지 않고 긁으면 금이 감", () => new Dalgona(), "마우스", "바늘", "누르기", "긁기"),
        new Info("시장", "숨 참기", "심장이 뛸 때마다 맞춰 누르면 숨이 덜 참. 웃긴 얼굴은 보지 말 것", () => new Breath(), "Space", "맞춰 누르기", "S", "눈 감기"),
        new Info("시내", "방구차 대작전", "연기로 모기를 잡음. 4,000점 넘기기", () => new Truck(), "A D", "운전", "Space", "연기"),
        new Info("시내", "대포 쏘기", "바람을 보고 각도랑 힘을 맞춤", () => new Cannon(), "W S", "각도", "A D", "움직이기", "Space", "힘 모아 쏘기"),
        new Info("시내", "발판 밟기", "화살표가 줄에 닿을 때 밟음", () => new Dance(), "WASD", "밟기"),
        new Info("시내", "인형 뽑기", "인형 한가운데를 잡아야 안 놓침. 여섯 번에 두 개", () => new Claw(), "WASD", "집게", "Space", "내리기"),
        new Info("시내", "미니카 경주", "곧은 길에서 밟고 굽은 길에서 뗌. 빠르면 튕겨 나감", () => new Minicar(), "A D", "부품 고르기", "Space", "달리기"),
        new Info("바다", "물수제비", "돌이 물에 닿는 순간 누르면 또 튐", () => new Skip(), "Space", "던지기, 튕기기"),
        new Info("바다", "비석치기", "던져서 맞히고, 발등에 얹고, 머리에 이고 가서 맞힘", () => new Biseok(), "Space", "멈추기", "W", "걷기", "A D", "중심 잡기"),
        new Info("바다", "모래 깃발", "번갈아 모래를 파냄. 깃발을 쓰러뜨리면 짐. 기운 쪽은 파지 말 것", () => new Flag(), "마우스", "팔 자리", "누르기", "파기"),
        new Info("바다", "땅따먹기", "세 번 튕겨서 내 땅으로 돌아오면 지나온 안쪽이 내 땅", () => new Land(), "마우스", "뒤로 당겼다 놓기"),
        new Info("바다", "물총 싸움", "셋을 먼저 흠뻑 적심. 물이 떨어지면 양동이로", () => new Water(), "WASD", "움직이기", "마우스", "겨누기", "누르기", "쏘기"),
        new Info("뒷산", "알까기", "상대 바둑알을 판 밖으로 떨어뜨림", () => new Alkkagi(), "마우스", "내 알을 잡고 당겼다 놓기"),
        new Info("뒷산", "윷놀이", "초록 칸에서 멈추면 윷이랑 모가 잘 나옴. 너무 세면 낙", () => new Yut(), "Space", "던지기, 고르기", "A D", "말 바꾸기"),
        new Info("뒷산", "깡통차기", "술래 몰래 가서 깡통을 참. 들키면 먼저 뛰어가는 쪽이 이김", () => new Can(), "WASD", "살금살금", "Space", "뛰기"),
        new Info("뒷산", "종이비행기", "코를 내려 빨라지고 들어서 떠오름. 흙바람을 타면 더 감", () => new Plane(), "Space", "던지기", "W S", "코 들기, 내리기"),
        new Info("뒷산", "포대 썰매", "바위랑 나무를 피해 먼저 내려감", () => new Sled(), "A D", "몸 기울이기", "Space", "엎드려 빨라지기"),
        new Info("놀이터", "정글짐", "꼭대기에 열다섯 셀 동안 앉으면 대장. 옆에 온 애는 간지럽혀서 떨어뜨림", () => new Jungle(), "WASD", "오르내리기", "Space", "간지럽히기"),
        new Info("놀이터", "경찰과 도둑", "도둑 다섯을 정글짐 밑에 가둠. 남은 도둑이 손대면 다 풀려남", () => new Cops(), "WASD", "달리기", "Space", "덕배 시키기"),
        new Info("놀이터", "무궁화 꽃이 피었습니다", "돌아보기 전에 멈춤. 등을 치면 줄까지 튐", () => new Mugung(), "W", "걷기", "Space", "뛰기", "A D", "중심 잡기, 달아나기"),
        new Info("놀이터", "오징어 놀이", "깨금발로 허리를 건넌 다음 밑으로 들어가 머리를 밟으면 만세", () => new Squid(), "WASD", "움직이기", "Space", "밀기"),
        new Info("놀이터", "그네", "뒤로 다 갔을 때 구르면 높이 올라감. 높을 때 신발을 날림", () => new Swing(), "Space", "구르기", "W", "신발 날리기"),
    };

    public Material lit, glow, glass; public TMP_FontAsset font; public Sprite paper; public Texture2D thumbs, sheet, back; public TextAsset rects; public Talk talk; public Camera cam; public Light sun; public AudioSource ear;
    [NonSerialized] public Game game; [NonSerialized] public int now; [NonSerialized] public bool fast, bot; In last;
    [NonSerialized] public Vector3 eye = new Vector3(0, 6, -8), look; [NonSerialized] public float fov = 40, shake; Vector3 eyeNow, lookNow; float slow, done; bool menu = true; int pick;

    // ── 재료 ──
    readonly Dictionary<Color32, Material>[] mats = { new Dictionary<Color32, Material>(), new Dictionary<Color32, Material>(), new Dictionary<Color32, Material>() };
    public Material Mat(Color c, int kind) { Color32 k = c; if (!mats[kind].TryGetValue(k, out var m) || !m) { mats[kind][k] = m = new Material(kind == 0 ? lit : kind == 1 ? glow : glass); m.SetColor("_BaseColor", c); } return m; }

    // ── 화면 글 ──
    static readonly Color Ink = new Color32(51, 34, 31, 255), Paper = new Color32(255, 250, 238, 255);
    RectTransform hud, list, end; TextMeshProUGUI top, left, right, big, title, how, foot, endBig, endSmall; RectTransform gauge, bar, sweet; float bigT, gaugeT; readonly List<(TextMeshProUGUI w, Vector3 at, float t)> pops = new List<(TextMeshProUGUI, Vector3, float)>(); readonly List<(RectTransform r, Image i, TextMeshProUGUI w)> cards = new List<(RectTransform, Image, TextMeshProUGUI)>();

    RectTransform Rect(string n, Transform p, Vector2 anchor, Vector2 pivot, Vector2 at, Vector2 size) { var r = new GameObject(n, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(p, false); r.anchorMin = r.anchorMax = anchor; r.pivot = pivot; r.anchoredPosition = at; r.sizeDelta = size; return r; }
    Image Pic(string n, Transform p, Vector2 anchor, Vector2 pivot, Vector2 at, Vector2 size, Color c, bool round = true) { var i = Rect(n, p, anchor, pivot, at, size).gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = false; if (round) { i.sprite = paper; i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.6f; } return i; }
    TextMeshProUGUI Word(Transform p, Vector2 anchor, Vector2 pivot, Vector2 at, Vector2 size, float px, Color c, TextAlignmentOptions al) { var w = Rect("글", p, anchor, pivot, at, size).gameObject.AddComponent<TextMeshProUGUI>(); w.font = font; w.fontSize = px; w.color = c; w.alignment = al; w.raycastTarget = false; w.textWrappingMode = TextWrappingModes.NoWrap; return w; }
    static readonly Vector2 Mid = new Vector2(.5f, .5f), Up = new Vector2(.5f, 1), Down = new Vector2(.5f, 0), LU = new Vector2(0, 1), RU = new Vector2(1, 1);
    void Edge(TextMeshProUGUI w) { w.fontMaterial.EnableKeyword("OUTLINE_ON"); w.fontMaterial.SetFloat("_FaceDilate", .34f); w.outlineWidth = .20f; w.outlineColor = Ink; }

    void Awake()
    {
        var go = new GameObject("놀이 화면", typeof(RectTransform)); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 5; var s = go.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1;
        hud = Rect("판", go.transform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero); hud.anchorMax = Vector2.one;
        var card = Pic("위", hud, Up, Up, new Vector2(0, -26), new Vector2(560, 72), Paper); top = Word(card.transform, Mid, Mid, new Vector2(0, 1), new Vector2(540, 70), 36, Ink, TextAlignmentOptions.Center);
        left = Word(Pic("왼쪽", hud, LU, LU, new Vector2(30, -26), new Vector2(200, 72), Paper).transform, Mid, Mid, new Vector2(0, 1), new Vector2(540, 160), 34, Ink, TextAlignmentOptions.Center); right = Word(Pic("오른쪽", hud, RU, RU, new Vector2(-30, -26), new Vector2(200, 72), Paper).transform, Mid, Mid, new Vector2(0, 1), new Vector2(540, 160), 34, Ink, TextAlignmentOptions.Center);
        big = Word(hud, Mid, Mid, new Vector2(0, 150), new Vector2(1600, 260), 110, Color.white, TextAlignmentOptions.Center); Edge(big);
        gauge = Pic("힘", hud, Down, Down, new Vector2(0, 132), new Vector2(620, 44), Paper).rectTransform; sweet = Pic("좋은 데", gauge, new Vector2(0, .5f), new Vector2(0, .5f), Vector2.zero, new Vector2(10, 26), new Color32(120, 196, 110, 255), false).rectTransform; bar = Pic("바늘", gauge, new Vector2(0, .5f), new Vector2(.5f, .5f), Vector2.zero, new Vector2(12, 56), new Color32(214, 62, 44, 255), false).rectTransform;
        end = Pic("끝", hud, Mid, Mid, new Vector2(0, 40), new Vector2(760, 300), Paper).rectTransform; endBig = Word(end, Mid, Mid, new Vector2(0, 54), new Vector2(720, 130), 92, Ink, TextAlignmentOptions.Center); endSmall = Word(end, Mid, Mid, new Vector2(0, -62), new Vector2(700, 110), 36, Ink, TextAlignmentOptions.Center);
        list = Rect("고르기", go.transform, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero); list.anchorMax = Vector2.one; var bg = Pic("바탕", list, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero, new Color32(238, 226, 198, 255), false).rectTransform; bg.anchorMax = Vector2.one; bg.offsetMin = bg.offsetMax = Vector2.zero;
        title = Word(list, LU, LU, new Vector2(66, -26), new Vector2(900, 60), 44, Ink, TextAlignmentOptions.Left); title.text = "놀이 서른다섯 개";
        for (int i = 0; i < All.Length; i++)
        {
            int col = Array.IndexOf(Places, All[i].place), row = 0; for (int j = 0; j < i; j++) if (All[j].place == All[i].place) row++;
            if (row == 0) Word(list, Up, Mid, new Vector2((col - 3) * 262, -114), new Vector2(250, 40), 28, new Color32(140, 84, 52, 255), TextAlignmentOptions.Center).text = All[i].place;
            var k = Pic(All[i].name, list, Up, Mid, new Vector2((col - 3) * 262, -222 - row * 170), new Vector2(250, 162), Paper);
            if (thumbs) { var th = Rect("그림", k.transform, Mid, Mid, new Vector2(0, 15), new Vector2(232, 118)).gameObject.AddComponent<RawImage>(); th.texture = thumbs; th.raycastTarget = false; th.uvRect = new Rect(col / 7f, 1 - (row + 1) / 5f, 1 / 7f, 1 / 5f); }
            var w = Word(k.transform, Down, Down, new Vector2(0, 5), new Vector2(240, 34), 23, Ink, TextAlignmentOptions.Center); w.enableAutoSizing = true; w.fontSizeMin = 14; w.fontSizeMax = 23; cards.Add((k.rectTransform, k, w));
        }
        how = Word(list, Down, Down, new Vector2(0, 44), new Vector2(1800, 44), 31, Ink, TextAlignmentOptions.Center); foot = Word(list, RU, RU, new Vector2(-66, -36), new Vector2(900, 50), 27, new Color32(120, 96, 78, 255), TextAlignmentOptions.Right); foot.text = "Space 하기    Esc 끄기";
        talk.roof = 118;
    }
    // 글자판이 먼저 켜진 다음에 고르는 화면
    void Start() => Menu();

    int Order(int i) { int col = Array.IndexOf(Places, All[i].place), row = 0; for (int j = 0; j < i; j++) if (All[j].place == All[i].place) row++; return row * 7 + col; }
    int At(int col, int row) { for (int i = 0; i < All.Length; i++) if (Order(i) == row * 7 + col) return i; return 0; }
    static string Key(int i) => (Debug.isDebugBuild ? "nori_test_" : "nori_") + All[i].name;

    public void Menu()
    {
        Clear(); menu = true; list.gameObject.SetActive(true); hud.gameObject.SetActive(false); talk.Hint();
        for (int i = 0; i < All.Length; i++) { int w = PlayerPrefs.GetInt(Key(i), 0); cards[i].w.text = All[i].name + (w > 0 ? $"  <size=18><color=#B8372A>{w}승</color></size>" : ""); }
    }

    void Clear() { if (game != null && game.root) Destroy(game.root.gameObject); game = null; foreach (var p in pops) Destroy(p.w.gameObject); pops.Clear(); bigT = 0; big.text = ""; slow = 0; shake = 0; }

    public void Begin(int i, int seed = -1)
    {
        Clear(); now = i; menu = false; list.gameObject.SetActive(false); hud.gameObject.SetActive(true); end.gameObject.SetActive(false); done = 0; last = default; Top(""); Left(""); Right(""); fov = 40;
        game = All[i].make(); game.n = this; game.rnd = new System.Random(seed < 0 ? Environment.TickCount : seed); game.root = new GameObject(All[i].name).transform; game.Make(); eyeNow = eye; lookNow = look; Aim(0);
        if (!fast) { talk.Hint(Hints(i)); Big(All[i].name, 1.1f); }
    }
    static string[] Hints(int i) { var k = new List<string>(All[i].keys); k.Add("Esc"); k.Add("그만"); return k.ToArray(); }

    // ── 손 ──
    In Read()
    {
        var i = new In { move = Pad.Move }; var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current;
        i.hold = Pad.Fire || m != null && m.leftButton.isPressed; if (k != null) { i.l = k.aKey.wasPressedThisFrame || k.leftArrowKey.wasPressedThisFrame; i.r = k.dKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame; i.u = k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame; i.d = k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame; }
        if (g != null) { i.l |= g.dpad.left.wasPressedThisFrame || g.leftStick.left.wasPressedThisFrame; i.r |= g.dpad.right.wasPressedThisFrame || g.leftStick.right.wasPressedThisFrame; i.u |= g.dpad.up.wasPressedThisFrame || g.leftStick.up.wasPressedThisFrame; i.d |= g.dpad.down.wasPressedThisFrame || g.leftStick.down.wasPressedThisFrame; }
        if (m != null) { var p = m.position.ReadValue(); i.ptr = new Vector2(p.x / Screen.width, p.y / Screen.height); var ray = cam.ScreenPointToRay(p); float y = game != null ? game.plane : 0; if (Mathf.Abs(ray.direction.y) > .001f) { float d = (y - ray.origin.y) / ray.direction.y; i.aim = ray.origin + ray.direction * Mathf.Clamp(d, 0, 200); } if (game != null && Mathf.Abs(ray.direction.z) > .001f) i.wall = ray.origin + ray.direction * Mathf.Clamp((game.wallZ - ray.origin.z) / ray.direction.z, 0, 200); }
        return i;
    }

    public void Step(float dt, In i) { i.down = i.hold && !last.hold; i.up = !i.hold && last.hold; last = i; game.t += dt; game.Tick(dt, i); }

    void Update()
    {
        if (fast) return; float dt = Mathf.Min(Time.deltaTime, .034f); var m = Mouse.current;
        if (menu)
        {
            var i = Read(); int col = Order(pick) % 7, row = Order(pick) / 7; if (i.l) col = (col + 6) % 7; if (i.r) col = (col + 1) % 7; if (i.u) row = (row + 4) % 5; if (i.d) row = (row + 1) % 5; if (i.l || i.r || i.u || i.d) { pick = At(col, row); Sfx.Play(ear, "click", .4f); }
            bool on = false; if (m != null) for (int q = 0; q < cards.Count; q++) if (RectTransformUtility.RectangleContainsScreenPoint(cards[q].r, m.position.ReadValue())) { on = true; if (m.delta.ReadValue().sqrMagnitude > .1f) pick = q; }
            for (int q = 0; q < cards.Count; q++) { bool p = q == pick; cards[q].i.color = p ? new Color32(255, 214, 120, 255) : Paper; float s = Mathf.Lerp(cards[q].r.localScale.x, p ? 1.07f : 1, 1 - Mathf.Exp(-16 * dt)); cards[q].r.localScale = new Vector3(s, s, 1); if (p) cards[q].r.SetAsLastSibling(); }
            how.text = All[pick].how; var kb = Keyboard.current; if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame) || on && m.leftButton.wasPressedThisFrame || Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame) { Sfx.Play(ear, "click", .8f); Begin(pick); return; }
            if (Pad.Back) Application.Quit(); return;
        }
        if (Pad.Back && !bot) { pick = now; Menu(); return; }
        if (slow > 0) { slow -= dt; dt *= .22f; }
        gaugeT -= dt; if (!game.over) Step(dt, bot ? game.Bot(dt) : Read()); game.Fly(dt);
        if (game.over)
        {
            if (done == 0) { if (game.win) { PlayerPrefs.SetInt(Key(now), PlayerPrefs.GetInt(Key(now), 0) + 1); PlayerPrefs.Save(); } Sfx.Play(ear, game.win ? "yay" : "aww", .6f); }
            done += dt; if (done > .9f && !end.gameObject.activeSelf) { end.gameObject.SetActive(true); endBig.text = game.win ? "이겼다" : "졌다"; endBig.color = game.win ? new Color32(184, 55, 42, 255) : new Color32(70, 84, 120, 255); endSmall.text = game.why; talk.Hint("Space", "한 판 더", "Esc", "목록"); }
            if (done > .9f) { float s = 1 + .12f * Mathf.Exp(-9 * (done - .9f)); end.localScale = new Vector3(s, s, 1); }
            if (done > 1.3f && !bot && Read() is var e && e.hold && !last.hold) { Begin(now); return; } if (done > .9f) last = Read();
        }
        Hud(dt); Aim(dt);
    }

    void Aim(float dt)
    {
        float k = dt == 0 ? 1 : 1 - Mathf.Exp(-7 * dt); eyeNow = Vector3.Lerp(eyeNow, eye, k); lookNow = Vector3.Lerp(lookNow, look, k); shake = Mathf.MoveTowards(shake, 0, dt * 1.6f * (shake + .2f)); cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, k);
        var off = shake > 0 ? new Vector3(Mathf.PerlinNoise(Time.time * 31, 0) - .5f, Mathf.PerlinNoise(0, Time.time * 31) - .5f) * shake : Vector3.zero; cam.transform.position = eyeNow; cam.transform.rotation = Quaternion.LookRotation(lookNow - eyeNow); cam.transform.position += cam.transform.rotation * off * (lookNow - eyeNow).magnitude * .12f;
    }

    void Hud(float dt)
    {
        gauge.gameObject.SetActive(gaugeT > 0); bigT -= dt; float a = Mathf.Clamp01(bigT * 4); big.alpha = a; big.rectTransform.localScale = Vector3.one * (1 + .25f * Mathf.Clamp01(bigT0 - bigT < .14f ? 1 - (bigT0 - bigT) / .14f : 0));
        for (int i = pops.Count - 1; i >= 0; i--) { var p = pops[i]; p.t += dt; pops[i] = p; var v = cam.WorldToViewportPoint(p.at); var s = hud.rect.size; p.w.rectTransform.anchoredPosition = new Vector2((v.x - .5f) * s.x, (v.y - .5f) * s.y + 40 + 90 * Mathf.Sqrt(p.t)); p.w.alpha = v.z < 0 ? 0 : Mathf.Clamp01((.95f - p.t) * 4); if (p.t > .95f) { Destroy(p.w.gameObject); pops.RemoveAt(i); } }
    }

    // ── 놀이가 부르는 것 ──
    float bigT0;
    public void Top(string s) => Card(top, s);
    public void Left(string s) => Card(left, s);
    public void Right(string s) => Card(right, s);
    // 글 길이에 맞춰 종이도 늘어남. 빈 글이면 종이째 숨김
    void Card(TextMeshProUGUI w, string s) { if (fast || w.text == s && s != "") return; w.text = s; var r = (RectTransform)w.transform.parent; r.gameObject.SetActive(s != ""); if (s == "") return; var z = w.GetPreferredValues(s); float x = Mathf.Max(96, z.x + 56); if (Mathf.Abs(x - r.sizeDelta.x) > 14 || x > r.sizeDelta.x) r.sizeDelta = new Vector2(x, z.y + 28); }
    public void Big(string s, float sec = .8f) { if (fast) return; big.text = s; bigT = bigT0 = sec; }
    public void Slow(float sec) { if (!fast) slow = sec; }
    public void Gauge(float v, float lo, float hi) { if (fast) return; gaugeT = .06f; const float w = 596; bar.anchoredPosition = new Vector2(12 + w * Mathf.Clamp01(v), 0); sweet.anchoredPosition = new Vector2(12 + w * lo, 0); sweet.sizeDelta = new Vector2(w * Mathf.Max(0, hi - lo), 26); }
    public void Pop(string s, Vector3 at, Color c) { if (fast) return; var w = Word(hud, Mid, Mid, Vector2.zero, new Vector2(700, 100), 62, c, TextAlignmentOptions.Center); Edge(w); w.text = s; pops.Add((w, at, 0)); }
    public string Screen4Test => $"{top.text} / {left.text} / {right.text}".Replace("\n", " ");
}
