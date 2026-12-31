using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 하루가 끝나면 펼치는 공책. 왼쪽은 일기랑 선생님 빨간 펜, 오른쪽은 장사 공책. 첫 화면은 일기장 표지
// 글씨 그림은 blender/ilgi.py가 뽑아서 Resources/Iyagi/그림에 둠(이야기 글이 든 거라 저장소엔 안 올라감)
public partial class Iyagi
{
    internal static Texture2D Gr(string n) => Resources.Load<Texture2D>("Iyagi/그림/" + n);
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
        yield return Write(Gr("일기" + d), book, lx, 1950, .22f, Skip); hurry = false; yield return Hold(.45f); bool jeon = Jeon.Contains(d); if (jeon) { yield return Jaguk(d, book, lx, Skip); hurry = false; yield return Hold(.45f); }
        var shop = Gr("장사" + d); if (shop) { yield return Write(shop, book, rx, 2200, .22f, Skip); int[] v = { (int)N("번돈"), (int)N("쓴돈"), (int)N("통"), Mathf.Max(0, 300000 - (int)N("통")) }; for (int i = 0; i < 4; i++) { Digits(v[i].ToString("#,0") + "원", book, new Vector2(rx + PageW / 2 - 90, PageH / 2 - (Top + Gap * (i * 2 + 1.5f))), 62, i); Sfx.Play(ear, "sarak", .22f, 1.5f); yield return Hold(.22f); } hurry = false; var fix = Gr("현우" + d); if (fix) { yield return Hold(.3f); yield return Write(fix, book, rx, 1500, .16f, Skip); hurry = false; } } yield return Hold(.3f);
        var red = Gr("빨강" + d); if (red) { yield return Write(red, book, lx, 1400, .16f, Skip); hurry = false; } yield return Hold(.25f); yield return Dojang(d, book, lx); if (!jeon) { yield return Hold(.7f); yield return Jaguk(d, book, lx, Skip); hurry = false; } yield return Hold(.3f);
        ui.Keys("E", "덮기"); float w = 0; while (!(Pad.Click || Pad.Use) && !(bot && (w += Real.Dt) > (fast ? .4f : 2))) yield return null; ui.Keys(); Sfx.Play(ear, "flap", .6f, .75f); for (float t = 0; t < .35f; t += Real.Dt) { g.alpha = 1 - t / .35f; yield return null; } Destroy(g.gameObject); Set("번돈", 0); Set("쓴돈", 0);
    }
    // ── 도장 ── 그늘이 먼저 내려앉고 꾹. 공책이 살짝 눌림
    IEnumerator Dojang(int d, Transform book, float x)
    {
        var t = Gr("도장" + d); if (!t) yield break; var at = new Vector2(x - PageW / 2 + 668, PageH / 2 - 860); var sh = Raw_("그늘", Gr("점"), book, at, Vector2.zero); bool q = bot && fast; for (float s = 0; s < (q ? .02f : .20f); s += Real.Dt) { float u = s / .20f; sh.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(620, 300, u * u); sh.color = new Color(.10f, .06f, .03f, .62f * u); yield return null; }
        Raw_("도장", t, book, at, new Vector2(192, 192)); sh.transform.SetAsLastSibling(); Sfx.Play(ear, "seal", .55f, .92f); for (float s = 0; s < (q ? .02f : .34f); s += Real.Dt) { float u = Mathf.Clamp01(s / .34f), k = Mathf.Clamp01((s - .09f) / .25f); book.localScale = Vector3.one * (1 - .010f * Mathf.Exp(-u * 7) * Mathf.Cos(u * 16)); sh.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(300, 640, k); sh.color = new Color(.10f, .06f, .03f, .62f * (1 - k)); yield return null; } book.localScale = Vector3.one; Destroy(sh.gameObject);
    }

    // ── 자국 ── 그날 밤이나 그다음에 공책에 생긴 일. 차례 그림이 어두운 데부터 드러남. 여기 적힌 날은 내기 전에 벌써 그랬던 것
    static readonly HashSet<int> Jeon = new HashSet<int> { 1, 4, 7, 8, 10, 11, 12 };
    static readonly HashSet<int> Meongjjeong = new HashSet<int> { 1, 2, 5, 12, 13 };      // 그날 저녁엔 멀쩡한 날
    void Kung(Transform book, float k) => StartCoroutine(Kung_(book, k)); static IEnumerator Kung_(Transform book, float k) { for (float s = 0; s < .32f; s += Real.Dt) { if (!book) yield break; float u = s / .32f; book.localScale = Vector3.one * (1 - k * Mathf.Exp(-u * 6) * Mathf.Cos(u * 18)); yield return null; } if (book) book.localScale = Vector3.one; }
    IEnumerator Jaguk(int d, Transform book, float x, System.Func<bool> skip)
    {
        if (Meongjjeong.Contains(d)) yield break; if (d == 2) { yield return Jjijeo(d, book, x, skip); yield break; } var t = Gr("자국" + d); var o = Gr("차례" + d); if (!t || !o || d == 9) yield break; if (d == 11) { yield return Write(Gr("덧글11"), book, x, 900, .22f, skip); yield return Hold(.8f); }
        // 걸리는 초, 가장자리 번짐, 젖은 테, 빠르기 모양(1 고르게, 2 처음에 확, .5 천천히 시작), 소리, 크기, 높이, 소리 사이
        var (sec, soft, wet, bend, snd, vol, hi, gap) = d switch { 1 => (2.6f, .10f, .22f, .75f, "soom", .30f, .8f, 1.25f), 3 => (2.3f, .015f, 0f, 1f, "scrape", .10f, 1.5f, .19f), 4 => (2.9f, .012f, 0f, 1f, "tok", .20f, 1.9f, .20f), 5 => (2.2f, .10f, .30f, 1.6f, "drip", .30f, .9f, .42f), 13 => (2.6f, .03f, .20f, 1f, "drip", .26f, 1.2f, .21f), 11 => (1.7f, .05f, 0f, 1f, "sabak", .30f, 1.3f, .13f), 6 => (3.2f, .012f, 0f, 1f, "sarak", .34f, 1.2f, .10f), 10 => (1.9f, .012f, 0f, 1f, "sarak", .34f, 1.6f, .08f), 7 => (.9f, .05f, 0f, 3f, "chak", .50f, .8f, 9f), 12 => (1.5f, .02f, 0f, 3f, "kung", .45f, 1.3f, 9f), 8 => (2.4f, .12f, 0f, .8f, "soom", .30f, .8f, 1.2f), _ => (2f, .05f, 0f, 1f, "sarak", .2f, 1f, .2f) };
        var m = Jm(o, soft); m.SetFloat("_Wet", wet); m.SetFloat("_T", 0); var r = Raw_("자국", t, book, new Vector2(x, 0), new Vector2(PageW, PageH)); r.material = m; float next = 0; bool pat = false; RawImage top = null; Color32[] map = null; int mw = 0, mh = 0; Vector2 tp = default; if (d == 3 && Gr("상_팽이") is Texture2D pt) { mw = 146; mh = 180; map = Ilgeo(o, mw, mh); top = Raw_("팽이", pt, book, new Vector2(x + 420, 160), new Vector2(150, 152)); tp = top.rectTransform.anchoredPosition; }
        for (float s = 0; s < sec; s += Real.Dt)
        {
            if (skip()) break; float u = s / sec, T = bend > 1 ? 1 - Mathf.Pow(1 - u, bend) : Mathf.Pow(u, 1 / bend); m.SetFloat("_T", T); if ((next -= Real.Dt) <= 0) { next = gap * Random.Range(.8f, 1.2f); Sfx.Play(ear, snd, vol * Random.Range(.75f, 1), hi * Random.Range(.93f, 1.07f)); if (d == 4 && Random.value < .3f) Sfx.Play(ear, "ppyak", .16f, Random.Range(1.2f, 1.4f)); } if (!pat && (d == 7 || d == 12)) { pat = true; Kung(book, d == 12 ? .018f : .012f); }
            if (top) { int k = (int)((T * (1 + 2 * soft) - soft) * 255), n = 0; Vector2 a = default; for (int y = 0; y < mh; y++) for (int w = 0; w < mw; w++) { int v = map[y * mw + w].r; if (v >= k - 7 && v <= k + 1) { a += new Vector2(w, y); n++; } } if (n > 0) { a /= n; tp = new Vector2(x + (a.x / mw - .5f) * PageW, (a.y / mh - .5f) * PageH); } top.rectTransform.anchoredPosition = Vector2.Lerp(top.rectTransform.anchoredPosition, tp, 1 - Mathf.Exp(-24 * Real.Dt)); top.rectTransform.localRotation = Quaternion.Euler(0, 0, s * -2100); top.rectTransform.localScale = new Vector3(1 + .04f * Mathf.Sin(s * 13), 1 + .04f * Mathf.Cos(s * 11), 1); }
            yield return null;
        }
        m.SetFloat("_T", 1); if (top) { if (!(bot && fast)) { Sfx.Play(ear, "wob", .3f, 1.2f); var p0 = top.rectTransform.anchoredPosition; for (float s = 0; s < .55f; s += Real.Dt) { float u = s / .55f; top.rectTransform.anchoredPosition = p0 + new Vector2(300 * u, -70 * u - 700 * u * u); top.rectTransform.localRotation = Quaternion.Euler(0, 0, -900 * s); yield return null; } } Destroy(top.gameObject); }
    }
    // 그림을 줄여서 읽어 옴
    static Color32[] Ilgeo(Texture t, int w, int h) { var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear); Graphics.Blit(t, rt); var was = RenderTexture.active; RenderTexture.active = rt; var q = new Texture2D(w, h, TextureFormat.RGBA32, false, true); q.ReadPixels(new Rect(0, 0, w, h), 0, 0); RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt); var c = q.GetPixels32(); Destroy(q); return c; }
    // 아래쪽을 북 뜯어서 접음. 오른쪽부터 뜯겨 내려오고 왼쪽 끝이 마지막에 떨어짐
    IEnumerator Jjijeo(int d, Transform book, float x, System.Func<bool> skip)
    {
        var t = Gr("자국" + d); var o = Gr("차례" + d); var c = Gr("조각" + d); var f = Gr("딱지" + d); if (!t || !o || !c || !f) yield break; const float Y = .3507f; float h = PageW * c.height / c.width; var m = Jm(o, .02f); m.SetFloat("_T", .012f); var r = Raw_("자국", t, book, new Vector2(x, 0), new Vector2(PageW, PageH)); r.material = m; var p = Raw_("조각", c, book, Vector2.zero, new Vector2(PageW, h)); p.rectTransform.pivot = new Vector2(0, 1); var at = new Vector2(x - PageW / 2, PageH / 2 - PageH * Y); p.rectTransform.anchoredPosition = at; float snd = 0; bool q = bot && fast;
        for (float s = 0; s < (q ? .02f : 1.05f); s += Real.Dt) { if (skip()) break; float u = s / 1.05f, w = u < .22f ? u * .5f : .11f + .89f * Mathf.Pow((u - .22f) / .78f, 1.5f); m.SetFloat("_T", Mathf.Max(.012f, w)); p.rectTransform.localRotation = Quaternion.Euler(0, 0, -15 * w * w); p.rectTransform.anchoredPosition = at + new Vector2(6 * w, -26 * w); if ((snd -= Real.Dt) <= 0) { snd = u < .22f ? .16f : .10f; Sfx.Play(ear, "rip", .30f + .25f * w, Random.Range(.85f, 1.15f)); } yield return null; }
        m.SetFloat("_T", 1); var from = p.rectTransform.anchoredPosition; var to = new Vector2(-150, -120); if (!q) for (int k = 0; k < 3; k++)      // 세 번 접으면 네모. 접을 때마다 반으로 줄어듦
            { Sfx.Play(ear, "fold", .40f, 1 + .12f * k); var s0 = p.rectTransform.localScale; var s1 = k == 0 ? new Vector3(.5f, 1, 1) : k == 1 ? new Vector3(.5f, .5f, 1) : new Vector3(.26f, .34f, 1); var r0 = p.rectTransform.localRotation; for (float s = 0; s < .17f; s += Real.Dt) { float u = Mathf.SmoothStep(0, 1, s / .17f); p.rectTransform.localScale = Vector3.Lerp(s0, s1, u); p.rectTransform.localRotation = Quaternion.Slerp(r0, Quaternion.identity, u); p.rectTransform.anchoredPosition = Vector2.Lerp(from, to + new Vector2(60, 60), (k + u) / 3); yield return null; } }
        Destroy(p.gameObject); var j = Raw_("딱지", f, book, new Vector2(rx_ + 210, -300), new Vector2(230, 230)); var a0 = new Vector2(0, -60); for (float s = 0; s < (q ? .02f : .30f); s += Real.Dt) { float u = s / .30f; j.rectTransform.anchoredPosition = Vector2.Lerp(a0, new Vector2(rx_ + 210, -300), u) + Vector2.up * (150 * 4 * u * (1 - u)); j.rectTransform.localScale = Vector3.one * (1 + .5f * 4 * u * (1 - u)); j.rectTransform.localRotation = Quaternion.Euler(0, 0, 200 * (1 - u) + 13); yield return null; } j.rectTransform.anchoredPosition = new Vector2(rx_ + 210, -300); j.rectTransform.localScale = Vector3.one; j.rectTransform.localRotation = Quaternion.Euler(0, 0, 13); Sfx.Play(ear, "ttak", .55f, .9f); Kung(book, .008f);
    }
    const float rx_ = PageW / 2 + 12;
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
        pyoji = true; IyNorae.Kkeum(); ui.DarkCut(true); black = true; game = false; free = false; var g = new GameObject("표지", typeof(RectTransform)).AddComponent<CanvasGroup>(); g.transform.SetParent(ui.root, false); Raw_("책상", Gr("책상"), g.transform, Vector2.zero, new Vector2(2100, 1181)); Raw_("일기장", Gr("표지"), g.transform, new Vector2(-330, 0), new Vector2(740, 1000)); g.alpha = 0; for (float t = 0; t < .6f; t += Real.Dt) { g.alpha = t / .6f; yield return null; } g.alpha = 1; bool can = Saved;
        while (true)
        {
            var l = new List<string>(); if (can) l.Add("이어서"); if (Jeojang.Isseum) l.Add("불러오기"); l.Add("처음부터"); l.Add("날 고르기"); l.Add("놀이만 하기"); if (Dogam.Isseum) l.Add("도감"); l.Add("설정"); l.Add("그만"); yield return Gol(l.ToArray()); string from = "01", set = ""; var q = l[Mathf.Clamp(ui.picked, 0, l.Count - 1)]; if (q is "설정" or "불러오기" or "도감") { Meomchum.Show(q); yield return null; while (Meomchum.On) yield return null; continue; } if (q == "그만") { Application.Quit(); yield break; }
            if (q == "놀이만 하기") { pyoji = false; yield return Nolgi(g); pyoji = true; continue; }
            if (q == "날 고르기")
            {
                var d = Nal_(); l.Clear(); foreach (var x in d) { var m = x.day.Split(' ')[0]; if (!l.Contains(m)) l.Add(m); } l.Add("뒤로"); yield return Gol(l.ToArray()); if (ui.picked >= l.Count - 1) continue;
                var dal = l[ui.picked] + " "; d = d.FindAll(x => x.day.StartsWith(dal)); l = d.ConvertAll(x => x.day); l.Add("뒤로"); yield return Gol(l.ToArray()); if (ui.picked >= d.Count) continue; from = d[ui.picked].f; set = d[ui.picked].set;
            }
            if (q != "이어서" && can) { yield return Gol("아니", "하던 데 지우고 시작"); if (ui.picked != 1) continue; }
            pyoji = false; Sfx.Play(ear, "flap", .5f, .8f); for (float t = 0; t < .5f; t += Real.Dt) { g.alpha = 1 - t / .5f; yield return null; } Destroy(g.gameObject); if (q == "이어서") { var (f, a) = Restore(); yield return Run(f, a); } else { var.Clear(); foreach (var x in set.Split(';')) { int i = x.IndexOf('='); if (i > 0) var[x.Substring(0, i)] = x.Substring(i + 1); } Purse.Biugi(); Purse.Money(200 - Purse.Won); yield return Run(from, ""); } yield break;
        }
    }
    IEnumerator End_() { IyNorae.Teul("끔"); if (!ui.Black) yield return Fade(true, 1.2f); over = true; PlayerPrefs.DeleteKey(Ki("자리")); yield return new RealWait(1); }
}
