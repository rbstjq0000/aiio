using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 하루가 끝나면 펼치는 공책. 왼쪽은 일기랑 선생님 빨간 펜, 오른쪽은 장사 공책. 첫 화면은 일기장 표지
// 글씨 그림은 blender/ilgi.py가 뽑아서 Resources/Iyagi/그림에 둠(이야기 글이 든 거라 저장소엔 안 올라감)
public partial class Iyagi
{
    static Texture2D Gr(string n) => Resources.Load<Texture2D>("Iyagi/그림/" + n);
    const float PageW = 780, PageH = 960, Top = 150, Gap = 62;      // ilgi.py랑 같은 숫자
    static RawImage Raw_(string n, Texture t, Transform up, Vector2 at, Vector2 size) { var i = new GameObject(n).AddComponent<RawImage>(); i.transform.SetParent(up, false); i.texture = t; i.raycastTarget = false; i.rectTransform.sizeDelta = size; i.rectTransform.anchoredPosition = at; return i; }

    // 한 줄씩 왼쪽부터 드러남. 연필 소리가 같이 남
    IEnumerator Write(Texture2D t, Transform up, float x, float speed, float vol, System.Func<bool> skip, float wait = 0)
    {
        if (!t) yield break; int n = Mathf.CeilToInt(PageH / Gap); var used = Used(t, n); for (int i = 0; i < n; i++)
        {
            if (used[i].y <= used[i].x) continue; float y1 = i * Gap, h = Mathf.Min(Gap, PageH - y1); var r = Raw_("줄", t, up, Vector2.zero, Vector2.zero); r.rectTransform.pivot = new Vector2(0, 1); r.rectTransform.anchoredPosition = new Vector2(x - PageW / 2, PageH / 2 - y1); float a = used[i].x, b = used[i].y, sec = (b - a) * PageW / speed, s = 0, tick = 0;
            while (true) { float u = skip() ? 1 : Mathf.Clamp01(s / Mathf.Max(.01f, sec)); float w = Mathf.Lerp(a, b, u); r.uvRect = new Rect(0, 1 - (y1 + h) / PageH, w, h / PageH); r.rectTransform.sizeDelta = new Vector2(w * PageW, h); if (u >= 1) break; s += Real.Dt; tick -= Real.Dt; if (tick < 0) { tick = Random.Range(.09f, .17f); Sfx.Play(ear, "sarak", vol * Random.Range(.6f, 1), Random.Range(1.2f, 1.7f)); } yield return null; }
            if (wait > 0 && !skip()) yield return new RealWait(wait);
        }
    }
    // 줄마다 글씨가 있는 왼쪽 끝이랑 오른쪽 끝
    static Vector2[] Used(Texture2D t, int n)
    {
        var o = new Vector2[n]; var p = t.GetPixels32(); int w = t.width, h = t.height; for (int i = 0; i < n; i++) { int a = w, b = 0, y0 = Mathf.Max(0, (int)(h - (i + 1) * Gap / PageH * h)), y1 = Mathf.Min(h, (int)(h - i * Gap / PageH * h)); for (int y = y0; y < y1; y += 2) for (int x = 0; x < w; x += 2) if (p[y * w + x].a > 60) { if (x < a) a = x; if (x > b) b = x; } o[i] = b > a ? new Vector2(Mathf.Max(0, a - 8) / (float)w, Mathf.Min(w, b + 10) / (float)w) : Vector2.zero; } return o;
    }
    // 연필로 쓴 숫자. 오른쪽 끝을 맞춤
    void Digits(string s, Transform up, Vector2 right, float size, int row0 = 0)
    {
        var t = Gr("숫자"); if (!t) return; const string all = "0123456789,원-+"; float x = right.x; for (int i = s.Length - 1; i >= 0; i--) { int k = all.IndexOf(s[i]); if (k < 0) { x -= size * .4f; continue; } int v = (i * 7 + s.Length + row0) % 3; float w = size * (s[i] == ',' ? .34f : s[i] == '원' ? .95f : s[i] == '1' ? .46f : .62f); var r = Raw_("숫자", t, up, new Vector2(x - w / 2, right.y), new Vector2(size, size)); r.uvRect = new Rect(k / 14f, 1 - (v + 1) / 3f, 1 / 14f, 1 / 3f); x -= w; }
    }

    IEnumerator Ilgi(int d)
    {
        if (!ui.Black) yield return Fade(true, .45f); black = true; ui.Task(""); ui.TongShow(0, false); var g = new GameObject("공책", typeof(RectTransform)).AddComponent<CanvasGroup>(); g.transform.SetParent(ui.root, false); var r = (RectTransform)g.transform; g.alpha = 0; Raw_("책상", Gr("책상"), g.transform, Vector2.zero, new Vector2(2100, 1181)); var book = new GameObject("펼친 공책", typeof(RectTransform)).transform; book.SetParent(g.transform, false); Raw_("종이", Gr("공책"), book, Vector2.zero, new Vector2(1720, 1040)); float lx = -PageW / 2 - 12, rx = PageW / 2 + 12;
        bool hurry = false; bool Skip() { if (Pad.Click || Pad.Use || bot && fast) hurry = true; return hurry; } Sfx.Play(ear, "flap", .5f, .9f); for (float t = 0; t < .5f; t += Real.Dt) { g.alpha = t / .4f; book.localScale = Vector3.one * Mathf.Lerp(.94f, 1, Mathf.SmoothStep(0, 1, t / .5f)); yield return null; } g.alpha = 1; book.localScale = Vector3.one;
        yield return Write(Gr("일기" + d), book, lx, 1500, .22f, Skip); hurry = false; yield return Hold(.35f);
        var red = Gr("빨강" + d); if (red) { yield return Write(red, book, lx, 1150, .16f, Skip); hurry = false; } yield return Hold(.5f);
        var shop = Gr("장사" + d); if (shop) { yield return Write(shop, book, rx, 1700, .22f, Skip); int[] v = { (int)N("번돈"), (int)N("쓴돈"), (int)N("통"), Mathf.Max(0, 300000 - (int)N("통")) }; for (int i = 0; i < 4; i++) { Digits(v[i].ToString("#,0") + "원", book, new Vector2(rx + PageW / 2 - 90, PageH / 2 - (Top + Gap * (i * 2 + 1.5f))), 62, i); Sfx.Play(ear, "sarak", .22f, 1.5f); yield return Hold(.22f); } hurry = false; var fix = Gr("현우" + d); if (fix) { yield return Hold(.3f); yield return Write(fix, book, rx, 1500, .16f, Skip); hurry = false; } }
        ui.Keys("E", "덮기"); float w = 0; while (!(Pad.Click || Pad.Use) && !(bot && (w += Real.Dt) > (fast ? .4f : 2))) yield return null; ui.Keys(); Sfx.Play(ear, "flap", .6f, .75f); for (float t = 0; t < .35f; t += Real.Dt) { g.alpha = 1 - t / .35f; yield return null; } Destroy(g.gameObject); Set("번돈", 0); Set("쓴돈", 0);
    }
    IEnumerator Hold(float sec) { if (bot && fast) yield break; for (float t = 0; t < sec; t += Real.Dt) { if (Pad.Click || Pad.Use) break; yield return null; } }

    // ── 첫 화면 ──
    public IEnumerator Cover_() => Cover();
    // 날마다 시작 자리. 대본을 차례로 넘겨 보며 날짜를 모음. 중간부터 켤 때 있어야 하는 값은 대본 맨 위에 "# 바로: 통=600;병아리=1"
    static List<(string f, string day, string set)> Nal_()
    {
        var l = new List<(string, string, string)>(); string f = "01", t;
        while (f != "" && l.Count < 60 && (t = Daebon(f)) != null)
        {
            string day = "", next = "", set = ""; foreach (var r in t.Replace("\r", "").Split('\n')) { if (day == "" && (r.StartsWith("@날 ") || r.StartsWith("# 날: "))) day = r.Substring(r[0] == '@' ? 3 : 5).Trim(); else if (r.StartsWith("@다음 ")) next = r.Substring(4).Trim(); else if (r.StartsWith("# 바로: ")) set = r.Substring(6).Trim(); }
            var w = day.Split(' '); l.Add((f, w.Length > 2 ? $"{w[0]} {w[1]} {w[2]}" : day, set)); f = next;
        }
        return l;
    }
    IEnumerator Gol(params string[] l) => ui.Pick(l, null, new Vector2(470, 540 - l.Length * 39));
    IEnumerator Cover()
    {
        ui.DarkCut(true); black = true; game = false; free = false; var g = new GameObject("표지", typeof(RectTransform)).AddComponent<CanvasGroup>(); g.transform.SetParent(ui.root, false); Raw_("책상", Gr("책상"), g.transform, Vector2.zero, new Vector2(2100, 1181)); Raw_("일기장", Gr("표지"), g.transform, new Vector2(-330, 0), new Vector2(740, 1000)); g.alpha = 0; for (float t = 0; t < .6f; t += Real.Dt) { g.alpha = t / .6f; yield return null; } g.alpha = 1; bool can = bot ? N("하던데") > 0 : Saved;
        while (true)
        {
            var l = new List<string>(); if (can) l.Add("이어서"); l.Add("처음부터"); l.Add("날 고르기"); l.Add("설정"); l.Add("그만"); yield return Gol(l.ToArray()); string from = "01", set = ""; var q = l[Mathf.Clamp(ui.picked, 0, l.Count - 1)]; if (q == "설정") { Meomchum.Show(); yield return null; while (Meomchum.On) yield return null; continue; } if (q == "그만") { Application.Quit(); yield break; }
            if (q == "날 고르기")
            {
                var d = Nal_(); l.Clear(); foreach (var x in d) { var m = x.day.Split(' ')[0]; if (!l.Contains(m)) l.Add(m); } l.Add("뒤로"); yield return Gol(l.ToArray()); if (ui.picked >= l.Count - 1) continue;
                var dal = l[ui.picked] + " "; d = d.FindAll(x => x.day.StartsWith(dal)); l = d.ConvertAll(x => x.day); l.Add("뒤로"); yield return Gol(l.ToArray()); if (ui.picked >= d.Count) continue; from = d[ui.picked].f; set = d[ui.picked].set;
            }
            if (q != "이어서" && can) { yield return Gol("아니", "하던 데 지우고 시작"); if (ui.picked != 1) continue; }
            Sfx.Play(ear, "flap", .5f, .8f); for (float t = 0; t < .5f; t += Real.Dt) { g.alpha = 1 - t / .5f; yield return null; } Destroy(g.gameObject); if (q == "이어서") { var (f, a) = Restore(); yield return Run(f, a); } else { var.Clear(); foreach (var x in set.Split(';')) { int i = x.IndexOf('='); if (i > 0) var[x.Substring(0, i)] = x.Substring(i + 1); } Purse.Money(200 - Purse.Won); yield return Run(from, ""); } yield break;
        }
    }
    IEnumerator End_() { if (!ui.Black) yield return Fade(true, 1.2f); over = true; PlayerPrefs.DeleteKey("이야기.자리"); yield return new RealWait(1); }
}
