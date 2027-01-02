using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 파티. 나, 덕배, 지혜, 동수 넷이 세 판, 다섯 판, 여덟 판(2027-01-01 「멀티 계획」). 판마다 카드 석 장이 나오고 꼴찌가 하나 고름. 점수는 종합장에 바를 정 자로 셈. 마지막 판은 두 배
// 지금은 컴퓨터 친구들이랑만. 온라인이 붙으면 셋 자리에 사람이 들어옴
public partial class Iyagi
{
    static readonly string[] Patiae = { "나", "덕배", "지혜", "동수" }; readonly int[] jum = new int[4]; readonly List<string> patiHan = new List<string>();
    static readonly Color Yeonpil = new Color32(58, 52, 60, 255), Ppalgang = new Color32(206, 58, 48, 255);
    RectTransform pati, jeomR, kaR; [System.NonSerialized] public bool patiKkeut; public IEnumerator Pati_(int n) => Pati(n);      // 시험용

    IEnumerator Pati(int pan)
    {
        Geuneul(false); yield return DwiNaga(); Ttaro(true); bool dasi = true; while (dasi)
        {
            for (int i = 0; i < 4; i++) jum[i] = 0; patiHan.Clear(); int na = Random.Range(0, 4); Paetda();
            for (int n = 0; n < pan; n++)
            {
                bool kkeut = n == pan - 1; pyoji = true; IyNorae.Teul("mouse", .6f); if (n > 0) na = Kkol(); Jeomsu_(n, kkeut); ui.DarkCut(false); yield return Gorugi(na, n == pan - 1); if (golNori == null) { yield return ui.Dark(true, .3f); Destroy(pati.gameObject); Ttaro(false); yield break; }
                var x = golNori; patiHan.Add(x.name); int foe = Random.Range(1, 4); yield return ui.Dark(true, .35f); pati.gameObject.SetActive(false); pyoji = false; yield return Hanpan(x, x.jong == 2 ? Patiae[foe] : ""); Lock(); var eot = Maegigi(x, foe); if (kkeut) for (int i = 0; i < 4; i++) eot[i] *= 2;
                Note($"파티 {n + 1}/{pan} {x.name} {string.Join(" ", eot)}"); pati.gameObject.SetActive(true); IyNorae.Teul("mouse", .6f); Jeomsu_(n, kkeut); ui.DarkCut(false); yield return new RealWait(.5f); yield return Geutgi(eot); yield return new RealWait(.9f);
            }
            yield return ui.Dark(true, .4f); Destroy(pati.gameObject); yield return Sisang(); pyoji = true; yield return Charim("", "한 번 더", "그만"); dasi = golla == 0; yield return ui.Dark(true, .3f); black = true; eye.Free(); foreach (var b in All) if (b && b.folk.TryGetComponent<NolMom>(out var m)) m.Off();
        }
        Ttaro(false); Deungsu_(false);
    }
    // 꼴찌. 똑같으면 아무나
    int Kkol() { int m = Mathf.Min(jum); var l = new List<int>(); for (int i = 0; i < 4; i++) if (jum[i] == m) l.Add(i); return l[Random.Range(0, l.Count)]; }

    // ── 점수 매기기 ── 둘이 하는 것은 이긴 쪽 3, 진 쪽 1, 비기면 둘씩. 나머지 둘도 한 짝. 등수가 있으면 3 2 1 0. 편으로 하는 것은 나랑 지혜, 덕배랑 동수
    int[] Maegigi(Nori1 x, int foe)
    {
        var e = new int[4]; bool igim = N("이김") > 0, bigim = N("비김") > 0; int deung = (int)N("등수");
        if (x.jong == 2) { e[0] = bigim ? 2 : igim ? 3 : 1; e[foe] = bigim ? 2 : igim ? 1 : 3; var l = new List<int>(); for (int i = 1; i < 4; i++) if (i != foe) l.Add(i); bool q = Random.value < .5f; e[l[0]] = q ? 3 : 1; e[l[1]] = q ? 1 : 3; }
#if EOL
        else if (x.cls is "EolSul" or "Kkok" && EolPan.neD != null) for (int i = 0; i < 4; i++) e[i] = 3 - EolPan.neD[i];      // 놀이 끝에 뜬 등수 그대로
#endif
        else if (deung > 0) { int[] j = { 3, 2, 1, 0 }; int my = Mathf.Clamp(deung, 1, 4) - 1; e[0] = j[my]; var l = new List<int>(); for (int i = 0; i < 4; i++) if (i != my) l.Add(j[i]); for (int i = 1; i < 4; i++) { int k = Random.Range(0, l.Count); e[i] = l[k]; l.RemoveAt(k); } }
        else { int u = bigim ? 2 : igim ? 3 : 1, t = bigim ? 2 : igim ? 1 : 3; e[0] = e[2] = u; e[1] = e[3] = t; }
        return e;
    }

    // ── 종합장 ── 책상 위에 펴 놓은 종합장. 왼쪽이 점수, 오른쪽이 카드 석 장
    void Paetda()
    {
        pati = new GameObject("파티", typeof(RectTransform)).GetComponent<RectTransform>(); pati.SetParent(ui.root, false); IyUi.Fill(pati); pati.SetAsFirstSibling(); var c = Gr("책상"); var q = Raw_("책상", c, pati, Vector2.zero, new Vector2(2600, 1462)); if (!c) q.color = new Color32(168, 120, 78, 255); Raw_("종합장", Resources.Load<Texture2D>("Dogam/종합장"), pati, new Vector2(0, -6), new Vector2(1720, 1040));
        jeomR = new GameObject("점수", typeof(RectTransform)).GetComponent<RectTransform>(); jeomR.SetParent(pati, false); kaR = new GameObject("카드", typeof(RectTransform)).GetComponent<RectTransform>(); kaR.SetParent(pati, false);
    }
    static float Jul(int i) => 196 - i * 168; readonly Sonssi[] su = new Sonssi[4]; readonly RectTransform[] jeong = new RectTransform[4];
    void Jeomsu_(int pan, bool kkeut)
    {
        foreach (Transform c in jeomR) Destroy(c.gameObject); foreach (Transform c in kaR) Destroy(c.gameObject); var g = Sonssi.New(jeomR); g.Sseo("점수판", new Vector2(-742, 372), 66, Yeonpil); g.Sseo(kkeut ? "마지막 판" : $"{pan + 1}판", new Vector2(-70, 376), 46, kkeut ? Ppalgang : Yeonpil, 1); int best = Mathf.Max(jum);
        for (int i = 0; i < 4; i++)
        {
            var s = Sonssi.New(jeomR); s.Sseo(Patiae[i], new Vector2(-742, Jul(i)), 62, i == 0 ? Ppalgang : Yeonpil); su[i] = Sonssi.New(jeomR); su[i].Sseo(jum[i].ToString(), new Vector2(-76, Jul(i)), 60, jum[i] == best && best > 0 ? Ppalgang : Yeonpil, 1);
            var r = jeong[i] = new GameObject("바를 정", typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(jeomR, false); r.anchoredPosition = new Vector2(-512, Jul(i) + 22); for (int k = 0; k < jum[i]; k++) Hoek(i, k); var j = ui.Pic("밑줄", null, jeomR); j.GetComponent<Image>().color = new Color(.35f, .30f, .32f, .22f); j.anchoredPosition = new Vector2(-409, Jul(i) - 34); j.sizeDelta = new Vector2(668, 2.5f);
        }
    }
    // 바를 정 자 한 획. 위, 가운데 세로, 오른쪽 가로, 왼쪽 세로, 아래 순서
    RectTransform Hoek(int i, int k)
    {
        int ja = k / 5; float x = ja % 5 * 68, y = ja < 5 ? 0 : -58; var (a, b) = (k % 5) switch { 0 => (new Vector2(-24, 26), new Vector2(24, 27)), 1 => (new Vector2(0, 26), new Vector2(1, -26)), 2 => (new Vector2(2, 2), new Vector2(20, 3)), 3 => (new Vector2(-16, 6), new Vector2(-15, -26)), _ => (new Vector2(-28, -26), new Vector2(28, -27)) }; float H(int n) => Mathf.Sin((i * 37 + k * 11 + n) * 7.7f) * 1.8f; a += new Vector2(x + H(1), y + H(2)); b += new Vector2(x + H(3), y + H(4));
        var r = ui.Pic("획", null, jeong[i]); r.GetComponent<Image>().color = i == 0 ? new Color(.76f, .24f, .20f, .92f) : new Color(.24f, .22f, .26f, .90f); r.pivot = new Vector2(0, .5f); r.anchoredPosition = a; r.sizeDelta = new Vector2((b - a).magnitude, 5.2f); r.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg); return r;
    }
    // 얻은 만큼 한 획씩 그음
    IEnumerator Geutgi(int[] e)
    {
        int m = Mathf.Max(e); for (int k = 0; k < m; k++) { bool geu = false; for (int i = 0; i < 4; i++) if (k < e[i]) { var r = Hoek(i, jum[i]); jum[i]++; StartCoroutine(Geu(r)); su[i].Biwo(); su[i].Sseo(jum[i].ToString(), new Vector2(-76, Jul(i)), 60, Yeonpil, 1); geu = true; } if (geu) Sfx.Play(ear, "sarak", .42f, Random.Range(1.2f, 1.45f)); yield return new RealWait(.26f); }
        int b = Mathf.Max(jum); for (int i = 0; i < 4; i++) if (jum[i] == b) { su[i].Biwo(); su[i].Sseo(jum[i].ToString(), new Vector2(-76, Jul(i)), 60, Ppalgang, 1); }
    }
    IEnumerator Geu(RectTransform r) { float w = r.sizeDelta.x; for (float t = 0; t < 1 && r; t += Real.Dt / .13f) { r.sizeDelta = new Vector2(w * Mathf.SmoothStep(0, 1, t), r.sizeDelta.y); yield return null; } if (r) r.sizeDelta = new Vector2(w, r.sizeDelta.y); }

    // ── 고르기 ── 안 한 것 가운데 석 장. 여럿이 하는 것 두 장에 둘이 하는 것 한 장(마지막 판은 셋 다 여럿이)
    IEnumerator Gorugi(int na, bool kkeut)
    {
        golNori = null; var l = new List<Nori1>(); void Ppopa(int jong) { var q = NoriDa.FindAll(x => x.pati && x.jong == jong && !patiHan.Contains(x.name) && !l.Contains(x) && !l.Exists(y => y.jang == x.jang && l.Count < 3 && Random.value < .7f)); if (q.Count == 0) q = NoriDa.FindAll(x => x.pati && !l.Contains(x)); l.Add(q[Random.Range(0, q.Count)]); } Ppopa(4); Ppopa(kkeut ? 4 : 2); Ppopa(4); if (Random.value < .5f) (l[0], l[1]) = (l[1], l[0]);
        var g = Sonssi.New(kaR); g.Sseo(Patiae[na] + " 차례", new Vector2(118, 372), 58, na == 0 ? Ppalgang : Yeonpil); if (kkeut) g.Sseo("두 배", new Vector2(742, 376), 46, Ppalgang, 1); var go = new Gorum(ui.root) { dwiro = true }; go.at = 0; var tape = Resources.Load<Texture2D>("Dogam/테이프"); var c = new RectTransform[3]; Vector2[] at = { new Vector2(268, 176), new Vector2(596, 30), new Vector2(276, -204) }; float[] gi = { 3.2f, -3.6f, -2.2f };
        for (int i = 0; i < 3; i++) { int n = i; c[i] = Kadeu1(l[i], kaR, at[i], 1.34f, gi[i], out _); Raw_("테이프", tape, c[i], new Vector2(0, 102), new Vector2(92, 30)).rectTransform.localRotation = Quaternion.Euler(0, 0, -gi[i] * 1.6f); float s = 0; go.k.Add(new Gorum.Kan { r = c[i], half = new Vector2(165, 138), tto = (y, dt) => { s = Mathf.Lerp(s, y ? 1 : 0, 1 - Mathf.Exp(-dt * 16)); c[n].localScale = Vector3.one * (1.34f + .13f * s); c[n].localRotation = Quaternion.Euler(0, 0, gi[n] * (1 - .8f * s)); } }); c[i].localScale = Vector3.zero; }
        for (int i = 0; i < 3; i++) { Sfx.Play(ear, "flap", .4f, 1.1f + .1f * i); for (float t = 0; t < 1; t += Real.Dt / .18f) { c[i].localScale = Vector3.one * 1.34f * (1 + .25f * (1 - t)) * Mathf.Clamp01(t * 6); yield return null; } }
        go.bakkwim = _ => Sfx.Play(ear, "fold", .22f, 1.35f); if (na == 0 && !bot) { while (true) { Meomchum.maus = true; int p = go.Dol(Real.Dt); if (p >= 0) { golNori = l[p]; break; } if (p == -2) { yield return Charim("파티", "계속하기", "그만두기"); if (golla == 1) yield break; } yield return null; } }
        else { int p = Random.Range(0, 3), n = Random.Range(2, 5); float t = 0; int k = 0; while (true) { float dt = Real.Dt; t += dt; for (int i = 0; i < 3; i++) go.k[i].tto(i == go.at, dt); if (t > .42f) { t = 0; if (++k >= n && go.at == p) break; go.at = k >= n - 1 ? p : (go.at + Random.Range(1, 3)) % 3; Sfx.Play(ear, "fold", .22f, 1.35f); } yield return null; } golNori = l[p]; }
        Meomchum.maus = false; Sfx.Play(ear, "flap", .5f, .95f); int gol = l.IndexOf(golNori); for (float t = 0; t < .55f; t += Real.Dt) { for (int i = 0; i < 3; i++) if (i != gol) c[i].localScale = Vector3.one * 1.34f * Mathf.Clamp01(1 - t * 4); else c[i].localScale = Vector3.one * (1.47f + .12f * Mathf.Sin(Mathf.Clamp01(t / .3f) * Mathf.PI)); yield return null; }
    }

    // ── 시상 ── 놀이터에 넷이 등수대로 서서 이긴 애는 좋아하고 진 애는 분해함
    RectTransform deungR; void Deungsu_(bool on) { if (deungR) Destroy(deungR.gameObject); deungR = null; if (on) { deungR = new GameObject("등수", typeof(RectTransform)).GetComponent<RectTransform>(); deungR.SetParent(ui.root, false); IyUi.Fill(deungR); } }
    IEnumerator Sisang()
    {
        var s = new List<int> { 0, 1, 2, 3 }; s.Sort((a, b) => jum[b] != jum[a] ? jum[b].CompareTo(jum[a]) : a.CompareTo(b)); int D(int i) { int n = 1; foreach (int q in jum) if (q > jum[i]) n++; return n; }
        NolTeo.gaman = false; yield return Go("Nol", 0, -1.6f, 180); float[] x = { .30f, -.55f, 1.12f, -1.38f }; float[] z = { -1.95f, -1.55f, -1.5f, -1.2f }; Buri.quiet = true; Jeonyeok(.30f); ui.TongShow(0, false); for (int i = 0; i < 4; i++) { var n = Patiae[s[i]]; if (n == "나") me.Put(new Vector3(x[i], Here_, z[i]), 180); else Come(new[] { n, x[i].ToString(System.Globalization.CultureInfo.InvariantCulture), z[i].ToString(System.Globalization.CultureInfo.InvariantCulture), "180" }); } yield return null; yield return null;
        me.frozen = true; eye.Fix(new Vector3(-.55f, Here_ + 1.18f, -5.0f), new Vector3(-.55f, Here_ + .80f, -1.6f), 40); IyNorae.Teul("gati", .7f); for (int i = 0; i < 4; i++) { var b = Find(Patiae[s[i]]); if (!b) continue; b.frozen = true; var m = NolMom.On(b.folk); b.transform.rotation = Quaternion.Euler(0, 180, 0); if (D(s[i]) == 1) m.Igim(i * .3f); else m.Jim(i * .3f); } yield return new WaitForSeconds(.2f);
        Deungsu_(true); for (int i = 0; i < 4; i++) { var q = new GameObject("자리", typeof(RectTransform)).GetComponent<RectTransform>(); q.SetParent(deungR, false); q.anchorMin = q.anchorMax = new Vector2(0, .5f); int e = D(s[i]); Geul_($"{e}등", q, new Vector2(150, 330 - i * 84), e == 1 ? 58 : 46, e == 1 ? Norang : Heuin); Geul_(Patiae[s[i]], q, new Vector2(292, 330 - i * 84), e == 1 ? 58 : 46, s[i] == 0 ? new Color(1, .74f, .66f) : Heuin); Geul_(jum[s[i]].ToString(), q, new Vector2(470, 330 - i * 84), e == 1 ? 58 : 46, Heuin); }
        Geuneul(true); geuneul.rectTransform.SetAsFirstSibling(); ui.Wipe(); black = false; yield return ui.Dark(false, .5f); Sfx.Jjak(); Note("파티 끝 " + string.Join(" ", jum)); yield return new WaitForSeconds(1.2f); patiKkeut = true;
    }
}
