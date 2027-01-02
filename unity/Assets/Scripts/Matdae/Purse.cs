using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 주머니. 용돈이랑 산 물건, 주운 빈 병이 들어 있음. 껐다 켜도 남음. 시험할 때(memo)는 저장 안 함
public static class Purse
{
    public static readonly string[] Names = { "달대롱", "쫀쫀이", "빨노초파", "삑삑이", "두근초코", "후후풍선", "뿡뿡탄", "시원껌", "탱탱볼", "반지", "개구리", "콩알탄", "비눗방울", "왕로봇", "달구름콘", "파삭감자", "콩콩볼", "땅콩딱지", "옥수수별", "쌀알톡톡", "낙하산 병정", "무지개 용수철", "콩알이", "독수리 로보", "대포 로보", "드릴 로보", "번개 로보", "손나팔", "닭털 풍선", "두건", "태극기 망토", "빨간 장갑", "코 마스크", "새 축구공", "요요", "끈끈이 손", "태엽 병아리", "뒤로차", "딱딱이", "중심 독수리", "물 고리 게임기", "물풍선", "왕구슬", "본드 풍선", "와장창 라면", "보석 반지", "무선 조종차", "변신 로봇", "변신 로봇", "펌프 물총", "번쩍 칼", "스티로폼 비행기" };
    public static readonly int[] Price = { 100, 100, 100, 100, 200, 200, 300, 200, 0, 0, 0, 200, 300, 0, 500, 500, 500, 500, 500, 500, 200, 500, 0, 500, 500, 500, 500, 300, 200, 2000, 1000, 500, 500, 5000, 1000, 100, 500, 100, 500, 300, 1000, 100, 300, 200, 500, 200, 0, 0, 0, 0, 0, 0 }; public const int Kinds = 52;
    // 뜯어 놓고 쓰는 것. 콩알탄은 남은 알, 비눗방울은 찍을 수 있는 번. 과자 속 스티커는 열두 가지
    public const int Kong = 50, Dips = 30; public static int kong, soap; public static readonly int[] stick = new int[12]; public static int Sticks { get { Load(); int n = 0; foreach (int q in stick) if (q > 0) n++; return n; } }
    public static void Kong_(int d) { Load(); if (kong <= 0) kong = Kong; kong = Mathf.Max(0, kong + d); if (kong == 0) have[11] = Mathf.Max(0, have[11] - 1); Save(); } public static void Soap_(int d) { Load(); if (soap <= 0) soap = Dips; soap = Mathf.Max(0, soap + d); if (soap == 0) have[12] = Mathf.Max(0, have[12] - 1); Save(); }
    // 여태 넣은 골. 새 공은 열 골 넣은 애한테만 팜
    static int goals = -1; public static int Goals { get { if (goals < 0) goals = memo ? 0 : PlayerPrefs.GetInt("골", 0); return goals; } } public static void Goal_() { goals = Goals + 1; if (!memo) { PlayerPrefs.SetInt("골", goals); PlayerPrefs.Save(); } }
    public static void Unstick(int k) { Load(); stick[k] = Mathf.Max(0, stick[k] - 1); Save(); }
    public static bool Stick(int k) { Load(); bool fresh = stick[k]++ == 0; Dogam.Jeok("스티커", k.ToString()); Save(); return fresh; }
    static int won = -1; static readonly int[] have = new int[Kinds]; public static readonly int[] bottle = new int[2]; public static int chick = -1, tape = -1; public static bool wound = true, seen; public static bool ring; public static bool memo; public static event System.Action Changed;
    // 저장 칸에 넣을 글 한 줄로 묶고, 다시 풂. 돈은 따로 적음
    public static string Mukgi() { Load(); var l = new List<int>(have); l.AddRange(bottle); l.AddRange(stick); l.AddRange(new[] { chick, ring ? 1 : 0, tape, wound ? 1 : 0, seen ? 1 : 0, kong, soap }); return Kinds + "/" + string.Join(",", l); }
    public static void Pulgi(string s) { if (s == "") return; Load(); int c = s.IndexOf('/'); if (c < 0 || !int.TryParse(s.Substring(0, c), out int kinds)) return; var q = System.Array.ConvertAll(s.Substring(c + 1).Split(','), int.Parse); if (q.Length < kinds + 21) return; for (int i = 0; i < Kinds; i++) have[i] = i < kinds ? q[i] : 0; int k = kinds; for (int i = 0; i < 2; i++) bottle[i] = q[k++]; for (int i = 0; i < 12; i++) stick[i] = q[k++]; chick = q[k++]; ring = q[k++] == 1; tape = q[k++]; wound = q[k++] == 1; seen = q[k++] == 1; kong = q[k++]; soap = q[k++]; Save(); }
    public static void Biugi() => Pulgi("0/" + string.Join(",", new int[14]) + ",-1,0,-1,1,0,0,0");      // 처음부터 할 때
    public static void Changed_() => Changed?.Invoke();
    static void Load() { if (won >= 0) return; won = memo ? 3000 : PlayerPrefs.GetInt("용돈", 1000); if (memo) return; for (int i = 0; i < Kinds; i++) have[i] = PlayerPrefs.GetInt("물건" + i, 0); for (int i = 0; i < 2; i++) bottle[i] = PlayerPrefs.GetInt("병" + i, 0); chick = PlayerPrefs.GetInt("병아리", -1); ring = PlayerPrefs.GetInt("반지낌", 0) == 1; tape = PlayerPrefs.GetInt("비디오", -1); wound = PlayerPrefs.GetInt("감음", 1) == 1; seen = PlayerPrefs.GetInt("봤음", 0) == 1; kong = PlayerPrefs.GetInt("콩알", 0); soap = PlayerPrefs.GetInt("비눗물", 0); for (int i = 0; i < 12; i++) stick[i] = PlayerPrefs.GetInt("스티커" + i, 0); }
    static void Save() { Changed?.Invoke(); if (memo) return; PlayerPrefs.SetInt("용돈", won); for (int i = 0; i < Kinds; i++) PlayerPrefs.SetInt("물건" + i, have[i]); for (int i = 0; i < 2; i++) PlayerPrefs.SetInt("병" + i, bottle[i]); PlayerPrefs.SetInt("병아리", chick); PlayerPrefs.SetInt("반지낌", ring ? 1 : 0); PlayerPrefs.SetInt("비디오", tape); PlayerPrefs.SetInt("감음", wound ? 1 : 0); PlayerPrefs.SetInt("봤음", seen ? 1 : 0); PlayerPrefs.SetInt("콩알", kong); PlayerPrefs.SetInt("비눗물", soap); for (int i = 0; i < 12; i++) PlayerPrefs.SetInt("스티커" + i, stick[i]); PlayerPrefs.Save(); }
    // 엄마가 신발장 위에 두고 가는 천 원. 하루에 한 번, 돈이 떨어지면 오 분 뒤에 또. 이야기가 붙으면 날짜는 거기 걸로 바꿀 것
    static float took = -999; static string Today => System.DateTime.Now.ToString("yyyyMMdd") + "." + Nal.Now;
    public static bool Due { get { if (memo) return took < 0; return PlayerPrefs.GetString("용돈날", "") != Today || Won < 300 && Time.realtimeSinceStartup - took > 300 && took > 0 || Won < 300 && took < 0; } }
    public static void Took() { took = Time.realtimeSinceStartup; if (!memo) PlayerPrefs.SetString("용돈날", Today); Money(1000); }
    // 빌린 비디오. -1이면 없음. 되감았는지도 적어 둠
    public static void Tape(int k, bool w) { Load(); if (k != tape) seen = false; tape = k; wound = w; Save(); }
    public static int Won { get { Load(); return won; } } public static void Money(int d) { Load(); won = Mathf.Max(0, won + d); Save(); }
    public static int Have(int k) { Load(); return have[k]; } public static void Give(int k, int d) { Load(); have[k] = Mathf.Max(0, have[k] + d); if (d > 0) Dogam.Jeok("물건", Names[k]); Save(); }
    public static int All { get { Load(); int n = 0; foreach (int h in have) n += h; return n; } }
    public static int Bottles { get { Load(); return bottle[0] + bottle[1]; } } public static int Worth => bottle[0] * 40 + bottle[1] * 50; public static void Bottle(int k) { Load(); bottle[k]++; Save(); } public static int Sell() { Load(); int w = Worth; bottle[0] = bottle[1] = 0; won += w; Save(); return w; }
    public static void Chick(int c) { Load(); chick = c; Save(); } public static void Ring(bool on) { Load(); ring = on; Save(); } public static string Write(int n) => n.ToString("#,0") + "원";
}

// 오른쪽 위에 뜨는 돈. 바뀌거나 물건 살 때만 보임. 아래에는 주머니에 든 것
public class Wallet : MonoBehaviour
{
    public static Wallet one; public bool open; float left, show, shown = -1; TextMeshProUGUI money, bag; RectTransform r, r2; CanvasGroup g, g2; float pop; static readonly Color Ink = new Color32(51, 34, 31, 255);
    public static void Make(Talk talk)
    {
        var o = new GameObject("지갑", typeof(RectTransform)); var c = o.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 11; var s = o.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; one = o.AddComponent<Wallet>(); one.r = one.Paper(talk, -34, 54, out one.money, Geul.Keun, out one.g); one.r2 = one.Paper(talk, -86, 40, out one.bag, Geul.Jag, out one.g2); Purse.Changed += one.Poke; one.shown = Purse.Won; one.left = 3;
    }
    public bool Shown => show > .2f; public Rect Area(Vector2 h) => new Rect(h.x - 36 - r.sizeDelta.x, h.y - 126, r.sizeDelta.x, 92);      // 화면에서 차지한 자리
    void OnDestroy() => Purse.Changed -= Poke;
    void Poke() { left = 3.2f; pop = 1; }
    RectTransform Paper(Talk t, float y, float h, out TextMeshProUGUI w, float size, out CanvasGroup g) { var q = new GameObject("글 자리", typeof(RectTransform)).GetComponent<RectTransform>(); q.SetParent(transform, false); q.anchorMin = q.anchorMax = q.pivot = new Vector2(1, 1); q.anchoredPosition = new Vector2(-36, y); q.sizeDelta = new Vector2(200, h); g = q.gameObject.AddComponent<CanvasGroup>(); g.alpha = 0; w = new GameObject("글").AddComponent<TextMeshProUGUI>(); w.transform.SetParent(q, false); w.font = t.font; w.fontSize = size; w.color = Ink; w.raycastTarget = false; w.textWrappingMode = TextWrappingModes.NoWrap; w.alignment = TextAlignmentOptions.Right; w.rectTransform.anchorMin = w.rectTransform.anchorMax = w.rectTransform.pivot = new Vector2(1, .5f); w.rectTransform.sizeDelta = new Vector2(600, h); Geul.Hin(w); return q; }
    void Update()
    {
        if (Pocket.one) Pocket.one.Poll(); float dt = Real.Dt; left -= dt; bool nolgo = Ddak.nam != null || Duel.nam != null; if (nolgo) left = 0; /* 점수판이랑 같은 자리라 놀이 중에는 안 보임 */ pop = Mathf.MoveTowards(pop, 0, dt * 3); shown = Mathf.MoveTowards(shown, Purse.Won, Mathf.Max(200, Mathf.Abs(Purse.Won - shown) * 5) * dt); show = Mathf.MoveTowards(show, (open && !nolgo) || left > 0 ? 1 : 0, dt * (nolgo ? 14 : 5)); g.alpha = show; r.localScale = Vector3.one * (1 + .10f * Mathf.Sin(pop * Mathf.PI));
        money.text = Purse.Write(Mathf.RoundToInt(shown / 10) * 10); r.sizeDelta = new Vector2(money.preferredWidth, 54); int n = Purse.All, b = Purse.Bottles; bag.text = (n > 0 ? $"{Pad.Name("G")} 주머니 {n}" : "") + (n > 0 && b > 0 ? "   " : "") + (b > 0 ? $"빈 병 {b}" : ""); r2.sizeDelta = new Vector2(bag.preferredWidth, 40); g2.alpha = Mathf.MoveTowards(g2.alpha, (n > 0 || b > 0) && (left > 0 || open && !nolgo) ? 1 : 0, dt * (nolgo ? 14 : 4)); if (Boot.Clean) g.alpha = g2.alpha = 0;
    }
    [System.NonSerialized] public bool free;      // 걸어 다니는 중
}
