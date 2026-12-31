using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 이야기에 끼우는 놀이랑 소리, 놀다가 나오는 말. 놀이 하나가 끝나면 변수에 결과를 적어 두고 대본이 그걸로 갈림
public partial class Iyagi
{
    // ── 놀다가 나오는 말 ── Resources/Iyagi/말.txt. 묶음 이름 아래 한 줄에 하나
    static Dictionary<string, string[]> malbox;
    public static string[] Said(string g)
    {
        if (malbox == null) { malbox = new Dictionary<string, string[]>(); var t = Daebon("말"); string now = ""; var l = new List<string>(); if (t != null) foreach (var r in t.Replace("\r", "").Split('\n')) { var s = r.Trim(); if (s == "" || s[0] == '#') continue; if (s.StartsWith("==")) { if (now != "") malbox[now] = l.ToArray(); l.Clear(); now = s.Substring(2).Trim(); } else l.Add(s); } if (now != "") malbox[now] = l.ToArray(); }
        if (malbox.TryGetValue(g, out var q)) return q; Note("말 없음 " + g); return new[] { "" };
    }
    // 묶음에서 한 지 제일 오래된 말 하나. 앞에 "이름(표정): "이 있으면 그 애가 말함. 안 기다림
    public float Banter(string g, Baeu who = null, int kind = 0)
    {
        return Mal1(Duel.Fresh(Said(g)), who, kind);
    }
    // 그 자리에 있는 애 말만 추려서
    public float Banter2(string g)
    {
        var l = new List<string>(); foreach (var s in Said(g)) { int i = s.IndexOf(": "); if (i > 0) { var h = s.Substring(0, i); int p = h.IndexOf('('); if (p > 0) h = h.Substring(0, p); if (!Find(h)) continue; } l.Add(s); } return l.Count == 0 ? 0 : Mal1(Duel.Fresh(l.ToArray()), null, 0);
    }
    float Mal1(string s, Baeu who, int kind)
    {
        if (s == "") return 0; int mood = -1; int i = s.IndexOf(": "); if (i > 0 && i < 16) { var h = s.Substring(0, i); s = s.Substring(i + 2); int p = h.IndexOf('('); if (p > 0) { mood = Mood(h.Substring(p + 1, h.IndexOf(')') - p - 1)); h = h.Substring(0, p); } who = Find(h); if (!who) { float v_ = Read(s) + .3f; ui.Tell(null, s, kind, v_, "", voice.TryGetValue(h, out var vp) ? vp : me ? me.Top : Vector3.zero); Voice.Say(mouth, s, Baeu.Pitch(h), .16f); return v_; } }
        if (!who) return 0; s = Fill(s); if (mood >= 0) who.Face(mood); float v = Mathf.Max(who.Say(s, .22f), Read(s)) + .25f; ui.Tell(who.head ? who.head : who.transform, s, kind == 0 && s.EndsWith("!") && s.Length < 9 ? 3 : kind, v); return v;
    }

    // ── 소리 ──
    public static AudioClip Hamseong_() { var ph = new float[14]; var y1 = new float[3]; var y2 = new float[3]; return Sfx.New("iy함성", 3.6f, (t, r) => { float e = Mathf.SmoothStep(0, 1, t / .16f) * Mathf.Exp(-Mathf.Max(0, t - 1.0f) * .95f), s = 0; for (int i = 0; i < 14; i++) { float f = (i < 9 ? 185 + i * 13 : 330 + (i - 9) * 26) * (1 + .10f * Mathf.Min(1, t * 2.4f) - .05f * t + .012f * Mathf.Sin(t * (4 + i * .37f) + i)); ph[i] += f / 32000; ph[i] -= Mathf.Floor(ph[i]); s += ph[i] - .5f; } s = s * .20f + ((float)r.NextDouble() - .5f) * .9f; float o = 0; for (int i = 0; i < 3; i++) { float f = i == 0 ? 780 : i == 1 ? 1250 : 2650, q = i == 2 ? .985f : .982f, c = 2 * q * Mathf.Cos(6.2832f * f / 32000), y = s * (1 - q) * 1.6f + c * y1[i] - q * q * y2[i]; y2[i] = y1[i]; y1[i] = y; o += y * (i == 2 ? .35f : 1); } return Mathf.Clamp(o * 2.0f, -.9f, .9f) * e; }); }
    void Sori(string n)
    {
        AudioClip Ring() => Sfx.New("iy전화", 1.6f, (t, r) => { float g = Mathf.Repeat(t, .8f) < .62f && t < 1.45f ? 1 : 0, w = Mathf.Sign(Mathf.Sin(t * 6.2832f * 22)); return g * .30f * (Mathf.Sin(t * 6.2832f * (w > 0 ? 1080 : 1340)) + .5f * Mathf.Sin(t * 6.2832f * (w > 0 ? 2170 : 2690))) * Mathf.Clamp01(t * 80); });
        AudioClip Zzz() => Sfx.New("iy코골이", 2.6f, (t, r) => { float a = t < 1.3f ? Mathf.Sin(Mathf.Clamp01(t / 1.3f) * Mathf.PI) : .45f * Mathf.Sin(Mathf.Clamp01((t - 1.5f) / 1.0f) * Mathf.PI), n_ = (float)r.NextDouble() * 2 - 1, k = Mathf.Repeat(t * 29, 1); return a * ((1 - k) * (1 - k) * .55f * Mathf.Sin(k * 40) + n_ * (t < 1.3f ? .05f : .10f)) * .8f; });
        AudioClip Whis() => Sfx.New("iy호각", .6f, (t, r) => { float a = Mathf.Clamp01(t * 60) * Mathf.Clamp01((.6f - t) * 14), tr = 1 + .035f * Mathf.Sign(Mathf.Sin(t * 6.2832f * 34)); return (Mathf.Sin(t * 6.2832f * 2350 * tr) * .30f + ((float)r.NextDouble() * 2 - 1) * .05f) * a; });
        AudioClip Mic() => Sfx.New("iy마이크", .9f, (t, r) => Mathf.Sin(t * 6.2832f * (1180 + 30 * Mathf.Sin(t * 9))) * .20f * Mathf.Clamp01(t * 6) * Mathf.Clamp01((.62f - t) * 5) + (t < .03f || t > .70f && t < .73f ? ((float)r.NextDouble() - .5f) * .7f : 0));
        AudioClip Bell() => Sfx.New("iy종", 3.4f, (t, r) => { float o = 0; var f = new[] { 523.25f, 659.25f, 783.99f, 523.25f }; for (int i = 0; i < 4; i++) { float x = t - i * .62f; if (x > 0) o += (Mathf.Sin(x * 6.2832f * f[i]) + .35f * Mathf.Sin(x * 6.2832f * f[i] * 2.01f)) * Mathf.Exp(-x * 2.6f) * Mathf.Clamp01(x * 200) * .28f; } return o; });
        // 윗집 변기. 물이 확 내려가고 관으로 쪼르르. 벽을 타고 와서 먹먹함
        AudioClip Mul_() { float a = 0, b = 0; return Sfx.New("iy변기", 4.6f, (t, r) => { float w = (float)r.NextDouble() * 2 - 1, e = t < .12f ? t / .12f : t < 1.5f ? 1 : Mathf.Exp(-(t - 1.5f) * 1.1f), k = Mathf.Lerp(.16f, .05f, Mathf.Clamp01(t / 2.4f)); a += (w - a) * k; b += (a - b) * .3f; float g = Mathf.Sin(t * 6.2832f * (170 + 60 * Mathf.Sin(t * 11) * Mathf.Sin(t * 3.1f))) * .10f * Mathf.Clamp01((t - .7f) * 2) * Mathf.Exp(-Mathf.Max(0, t - 2.2f) * 1.2f); return (b * 1.9f + g) * e; }); }
        AudioClip Bara() { float a = 0; return Sfx.New("iy드라이기", 1.5f, (t, r) => { float w = (float)r.NextDouble() * 2 - 1; a += (w - a) * .35f; return a * .34f + .10f * Mathf.Sin(t * 6.2832f * 240) + .05f * Mathf.Sin(t * 6.2832f * 480) + .035f * Mathf.Sin(t * 6.2832f * 720); }); }
        AudioClip Jigeul() { float a = 0, b = 0, pop = 0; return Sfx.New("iy부침", 3.4f, (t, r) => { float w = (float)r.NextDouble() * 2 - 1; a += (w - a) * .7f; b += (a - b) * .25f; if (r.NextDouble() < .0011) pop = .5f + .5f * (float)r.NextDouble(); pop *= .985f; return ((a - b) * .16f + pop * w * .42f) * Mathf.Clamp01(t * 30) * Mathf.Clamp01((3.4f - t) * 30); }); }
        // 온 아파트가 같이 와아
        void P(string s, float v = .5f, float p = 1) => Sfx.Play(ear, s, v, p);
        switch (n)
        {
            case "초인종": Sfx.Bip(ear, 1320, 1320, .30f, .11f); StartCoroutine(After(.30f, () => Sfx.Bip(ear, 1050, 1050, .50f, .11f))); break; case "변기": Sfx.Play(ear, Mul_(), .75f); break; case "드라이기": Garak("드라이기", Bara(), .16f); break; case "열쇠": for (int i = 0; i < 4; i++) StartCoroutine(After(i * .09f, () => P("coin", .16f, Random.Range(1.3f, 1.8f)))); StartCoroutine(After(.45f, () => P("click", .5f, .7f))); break; case "부침": { var zi = Sfx.Ham("지글"); Garak("지글지글", zi ? zi : Jigeul(), zi ? .32f : .09f); } break;
            case "함성": { var wa = Sfx.Ham("집골"); Sfx.Play(ear, wa ? wa : Hamseong_(), .85f); break; } case "쿵쿵": for (int i = 0; i < 7; i++) StartCoroutine(After(i * .21f, () => P("kung", .55f, Random.Range(.50f, .60f)))); break; case "현관": P("click", .4f, .8f); StartCoroutine(After(.25f, () => P("kung", .5f, 1.1f))); break; case "눕기": P("rustle", .5f, .75f); StartCoroutine(After(.35f, () => P("creak", .16f, .8f))); break; case "멀리 애들": StartCoroutine(Far("nol", 9)); break;
            case "발": for (int i = 0; i < 4; i++) StartCoroutine(After(i * .34f, () => P("step", .5f, .8f))); break; case "툭": P("tok", .5f); break; case "딱지": P("ttak", .6f); break; case "코골이": Sfx.Play(ear, Zzz(), .8f); break; case "삐약": P("ppyak", .5f); break; case "전화": Sfx.Play(ear, Ring(), .6f); break;
            case "전화끊기": P("clack", .5f, .8f); break; case "봉지": P("rustle", .6f, 1.1f); break; case "호루라기": Sfx.Play(ear, Whis(), .5f); break; case "마이크": Sfx.Play(ear, Mic(), .5f); break; case "동전": P("coin", .6f); break; case "종": Sfx.Play(ear, Bell(), .5f); break; case "연필": P("sarak", .4f, 1.3f); break; case "서랍": P("desk", .5f); break; case "깡통": P("tin", .6f); break; case "문": P("shut", .5f); break; default: P(n); break;
        }
    }
    static IEnumerator After(float s, System.Action f) { yield return new WaitForSeconds(s); f(); }
    IEnumerator Far(string n, float sec) { var c = Resources.Load<AudioClip>("jari/" + n); if (!c) yield break; var a = Src(); a.clip = c; a.loop = true; var f = gameObject.AddComponent<AudioLowPassFilter>(); f.cutoffFrequency = 1400; a.Play(); for (float t = 0; t < sec; t += Time.deltaTime) { a.volume = .5f * Mathf.Clamp01(t / 1.5f) * Mathf.Clamp01((sec - t) / 1.5f); yield return null; } Destroy(a); Destroy(f); }

    // ── 장면을 떠날 때랑 들어올 때 ──
    void Leave()
    {
#if EOL
        EolPan.story = false;
#endif
        if (myEye) Nun(false); reds = false; drip_ = 0; IyUi.EolClean = false; Boot.Clean = false; ui.Keys(); ui.Ice(0, 0); ui.Way(default, 0); ui.low = ui.high = 0; ui.aside = null; Buri.quiet = false; foreach (var x in left) if (x) Destroy(x); left.Clear();
    }
    readonly List<GameObject> left = new List<GameObject>();      // 이 장면에 놓은 물건. 떠날 때 치움
    void Mom(Baeu b, string pose) { }
    void Dress() { }

    // 놀이가 처음 켜질 때 덕배를 자기 자리에 앉혀 버리니, 장면이 열리면 다 재워 두고 할 때만 깨움
    readonly Dictionary<Transform, (Vector3, Quaternion)> born = new Dictionary<Transform, (Vector3, Quaternion)>();
    void Asleep(Scene s, LoadSceneMode m) { born.Clear(); foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsInactive.Include, FindObjectsSortMode.None)) born[f.transform] = (f.transform.position, f.transform.rotation); foreach (var d in FindObjectsByType<Duel>(FindObjectsInactive.Include, FindObjectsSortMode.None)) d.enabled = false; foreach (var d in FindObjectsByType<Ddak>(FindObjectsInactive.Include, FindObjectsSortMode.None)) d.enabled = false; }
    void OnEnable() => SceneManager.sceneLoaded += Asleep; void OnDisable() => SceneManager.sceneLoaded -= Asleep;

    // ── 놀이 ──
    IEnumerator Nori(string k, string[] a, string r)
    {
        known = true; string A(int n) => n < a.Length ? a[n] : "";
        switch (k)
        {
#if DEVELOPMENT_BUILD || MAKCHA_TEST
            case "얼음땡" when IyTest.skip: known = true; if (r == "상가") { Suldae(new[] { "나", "덕배", "동수", "보라" }[picks++ % 4], picks % 5 == 0); play_ += 90; } return null;
            case "오락" when IyTest.skip: known = true; play_ += r == "기록" ? 330 : 40; if (r == "둘이") { Set("첫점수", 9300); var["이름"] = "DBK"; } if (r == "기록") { int left_ = (int)N("엄마돈"); Set("엄마돈", left_ - 900); Set("쓴엄마돈", 900); Set("기록", picks++ % 2); Set("덕배감", 1); } Set("점수", 9000); Set("판수", 3); return null;
#endif
#if DEVELOPMENT_BUILD || MAKCHA_TEST
            case "물풍선" when IyTest.skip: PungSkip(A(0)); return null; case "타자" when IyTest.skip: Set("타수", 120 + picks++ % 3 * 150); play_ += 5; return null; case "누르기" when IyTest.skip: play_ += 3; return null; case "소독차" when IyTest.skip: ui.Huin(true); play_ += 24; return Fade(true, .3f);
#endif
            case "컴퓨터": return Computer(A(0), A(1)); case "웹": Orak.dim = K("웹밝", Orak.dim); Pcd()?.Web(A(0)); return null; case "타자": return Taja(A(0)); case "누르기": return Nureugi(A(0)); case "물풍선": return Pung_(A(0), A(1) == "또"); case "소독차": return Sodokcha(); case "지갑": Set(A(0), Purse.Won); return null; case "열기": return Yeolgi(r); case "물건": Mulgeon(A(0), new Vector3(F(A(1)), F(A(2)), F(A(3))), F(A(4))); return null; case "집기": return Jipgi(F(A(0)), F(A(1)), F(A(2))); case "눈부심": ui.Huin(true); return null;
            case "놀이" when IyTest_ && A(0) != "병아리" && A(1) != "준비": if (A(0) == "흰머리") { int hn = new[] { 11, 16, 0, 7 }[picks++ % 4], hb = picks % 3; Set("흰머리", hn); Set("짧은거", hn / 4); Set("검은거", hb); Set("흰머리값", Mathf.Max(0, hn * 50 + hn / 4 * 50 - hb * 50)); play_ += 75; return Part("흰머리세기"); } Set("이김", picks++ % 2); if (A(0) == "등밟기") Set("등값", 200); play_ += 60; return null;
            case "툭": case "툭~": case "등짝": case "등짝~": case "밀기": case "밀기~": case "끌기": case "끌기~": case "조르기": case "어깨동무": case "손뼉": case "손뼉~": case "귓속말": case "귓속말~": case "폴짝": case "폴짝~": case "놀아": case "내려": case "내려~": case "그네밀기": case "같이타": return Dul(k, a);
            case "얼음땡": return Eol_(A(0)); case "상자": return Sangja(A(0));
            case "진열장": Jinyeoljang(F(A(0)), F(A(1))); return null;
            case "찾기": return Chatgi(A(0)); case "끝찾기": return null;
            case "좌판": Jwapan(A(0), F(A(1)), F(A(2)), a.Length > 3 ? F(a[3]) : 3, a.Length > 4 ? (int)F(a[4]) : 4); return null; case "흥정" when IyTest_: Set("판돈", A(0) == "티" ? 4800 : 1250); play_ += 60; return null; case "흥정": return Heungjeong(A(0)); case "다잃기": return Dailgi();
            case "티깔기": Kkalgi(); return null; case "흰티": Huin(); return null; case "티" when IyTest_: TiOf(a[0]); Set("티" + a[0], 1); play_ += 80; return null; case "티": return Ti_(a[0]); case "티걸기": TiGeolgi(); return null; case "빨간티": Reds(0); return null; case "땀": Reds(1); return null; case "웃기": return Utgi(a); case "분홍빨래": Ppallae(); return null; case "펴놓기": pyeo_ = Pan_("펴 놓은 종이", Pm(a[0], .05f), new Vector3(F(a[1]), Here_ + .004f, F(a[2])), Quaternion.Euler(90, F(a[3]), 0), F(a[4]), F(a[5])); return null;
            case "뜯기": return Tteutgi(); case "접기": return Jeopgi();
            case "팽이보기": return PaengiBogi(); case "끊긴팽이": Kkeunkin(F(A(0)), F(A(1))); return null; case "범인찾기": return Beomin(); case "붙이기": return Butigi();
            case "몰래": return Mollae(); case "밥상": Bapsang(); return null; case "교실손님": Ban(A(0)); return null; case "병아리상자": ByeongSang(true); return null; case "점수판": { var j = FindAnyObjectByType<Jeomsu>(); if (j) j.Set((int)F(A(0)), (int)F(A(1)), true); return null; } case "사장님": Sajang(F(A(0)), F(A(1)), F(A(2))); return null; case "신문": return Sinmun(A(0)); case "간이의자": Stool_(new Vector3(F(A(0)), Here_, F(A(1)))); return null; case "기침": return Gichim(); case "병아리나옴": return PipNaom(); case "병아리들기": PipDeul(); return null; case "체육복": case "사람들": if (k == "사람들") Hae(8.6f); return null; case "아침": Achim(); return null; case "돗자리": return Dotjari(); case "돗자리장사": return Jangsa(); case "운동회": return Undong_(a[0]); case "공책더미": Gongchaek(new Vector3(F(a[0]), Here_, F(a[1]))); return null;
            case "놀이": switch (A(0)) { case "딱지": return Ddakji(); case "팽이": return Paengi_(A(1)); case "알까기": return Nol_(Nol<Alkka>(), "덕배"); case "등밟기": return Deung_(); case "흰머리": if (A(1) == "준비") { HeunJunbi(); return null; } return Huinmeori(); case "병아리": return Dolbom(); case "공책": return Nol_(Nol<Gongchaek>(), "덕배"); case "얼굴그림": return Tte_("Geori", q => q is Bolgrim); case "응원": return Tte_("Geori", q => q is Hamseong); case "기차": return Tte_("Geori", q => q is Gicha); } break;
            case "공책들기": Gongdeul(A(0), A(1)); return null; case "공책놓기": return Gongnoh(new Vector3(F(A(0)), 0, F(A(1)))); case "표정": { var fb = Find(A(0)); if (fb) { fb.mood0 = Mathf.Max(0, Mood(A(1))); fb.Face(fb.mood0); } return null; } case "공책집기": return Gongjip(); case "펼침": Pyeolchim(A(0), true); return null; case "덮음": Pyeolchim(A(0), false); return null; case "나눠주기": return Nanwo(); case "걸기": return Geolgi(); case "공책놀이" when IyTest_: Set("이김", picks++ % 2); play_ += 70; HaeJida(); return null; case "공책놀이": return Gongnol(A(0), A(1)); case "따기": return Ttagi(A(0)); case "공책주기": case "공책받기": { bool to = k == "공책받기"; int m = (int)F(Fill(A(1))); if (IyTest_) { Gwonsu((int)N("권수") + (to ? m : -m)); Gongdeul("", ""); return null; } return Omgi(Find(Fill(A(0))), m, to); } case "해": Set("해", F(A(0))); Jeonyeok(F(A(0))); return null; case "하드" when IyTest_: play_ += 12; return null; case "하드": return Hade(); case "한입" when IyTest_: case "침" when IyTest_: return null; case "한입": return Hanip(A(0), A(1) == "" ? 1.5f : F(A(1))); case "침": return boy.Halgi(); case "하드끝": return Hadekkeut(); case "안찾음": Anchat(A(0)); return null;
            case "오락": return Orak_(r); case "저녁": Jeonyeok(F(A(0))); return null; case "하늘": return Haneul(A(0), F(A(1))); case "천둥": return Cheondung(A(0) == "" ? .8f : F(A(0))); case "순위표": Sunwipyo(A(0) != "켜기"); return null; case "건네": return Geonne(A(0), A(1), A(2)); case "내려놔": return Naeryeonwa(new Vector3(F(A(0)), 0, F(A(1)))); case "두부상": Dubusang(); return null; case "들기": Deulgi(A(0), A(1)); return null; case "셈": Set(A(0), N(A(0)) + F(Raw(Fill(A(1))))); return null; case "형들" when IyTest_: { int won_ = (int)N("엄마돈"); bool took = picks++ % 2 == 0; Set("뺏김", took ? won_ : 0); Set("양말", took ? 0 : won_); if (took) Set("엄마돈", 0); Set("엄마동전", 0); play_ += 45; return null; } case "형들": return Hyeongdeul(); case "매" when IyTest_: Set("매", new[] { 1, 3, 0 }[picks++ % 3]); play_ += 45; walkT += 15; return null; case "매": return Mae(); case "종아리": return Jongari(); case "이불속": return Ibulsok(); case "긴바지": return Ginbaji(); case "걸음": boy.walk.walkSpeed = 1.35f * F(A(0)); boy.walk.runSpeed = 2.9f * F(A(0)); return null; case "주머니": Purse.Money((int)F(A(0)) - Purse.Won); return null;
            case "수화기": return Suhwagi(A(0)); case "돗자리더미": Deomi(F(A(0)), F(A(1))); return null; case "밀가루": { var b = Find(A(0)); if (b && b.folk) b.folk.Powder(F(A(1))); return null; }
        }
        return Biga(k, a, r);      // 비 오는 날 것(IyBiga.cs)
    }
    // 집 전화. 가서 왼손으로 수화기를 듦. 이름을 비우면 내려놓음
    IEnumerator Suhwagi(string n)
    {
        Jeonhwa j = null; foreach (var q in FindObjectsByType<Jeonhwa>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (q.home) j = q; if (!j) { Note("집 전화 없음"); yield break; }
        if (n == "") { tong = null; j.Lend(null); yield return Wait(.75f, false); foreach (var o in All) if (o && o.body == "전화") o.Body(""); yield break; }
        var b = Find(n); if (!b) yield break; var p = j.stand; p.y = Here_; if (b.big) p.x -= .06f; if ((b.transform.position - p).sqrMagnitude > .04f) { b.Go(p, j.Face); yield return Till(b); } b.Body("전화"); j.Lend(b.act); tong = b; yield return Wait(.8f, false);
    }

#if DEVELOPMENT_BUILD || MAKCHA_TEST
    static bool IyTest_ => IyTest.skip;
#else
    const bool IyTest_ = false;
#endif

    // 얼음땡. 놀이터 장면을 통째로 빌려 씀
    // 상가에서 한 것은 술래가 누구로 끝났는지 적어 둠
    void Suldae(string n, bool all) { Set("내술래", n == "나" ? 1 : 0); Set("덕배술래", n == "덕배" ? 1 : 0); var["술래"] = n; Set("다얼림", all ? 1 : 0); }
    IEnumerator Eol_(string where)
    {
#if EOL
        EolPan.second = where == "상가"; EolPan.first = N("권수") > 0 ? "덕배" : "나"; if (ice_) ui.Task(""); else yield return Fade(true, .4f); foreach (var b in All) if (b && b.spawned) Destroy(b.gameObject); All.Clear(); me = null; Trip.at = ""; EolPan.story = true; EolPan.done = false; game = true; IyUi.EolClean = true; if (early != null && !EolPan.second) { early.allowSceneActivation = true; yield return early; } else yield return SceneManager.LoadSceneAsync("Nol"); early = null; scene = "Nol"; black = false; ui.Wipe(); float t = Time.realtimeSinceStartup; Dogam.Norida("EolPan", () => EolPan.story && !EolPan.done); while (!EolPan.done) yield return null; play_ += Time.realtimeSinceStartup - t; Note($"얼음땡 {Time.realtimeSinceStartup - t:0}초"); yield return Fade(true, .5f); foreach (var e in FindObjectsByType<EolPan>(FindObjectsSortMode.None)) e.enabled = false; game = false; boy = null; if (EolPan.second) Suldae(EolPan.last, EolPan.all_); EolPan.second = false; Leave();
#else
        yield break;
#endif
    }
    [System.NonSerialized] public float play_;

    // 오락실. 혼자는 내가 걸어가서 앉음
    IEnumerator Orak_(string how)
    {
        var o = Byeoldae(); if (!o) { Note("오락기 없음"); yield break; } bool nam = true; Dogam.Norida("별똥대", () => game || nam); nam = false; var deok = Find("덕배"); float t = 0;
        if (how == "혼자")
        {
            if (!free) Free(); if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; me.Go(o.stand, null); }
            while (true) { t += Time.deltaTime; bool near = Ne(o.Far(me.transform.position) < .85f); if (near) { boy.talk.Mark(o.Mark, "E", "앉기"); if (Pad.Use || gil && (t > 2 && !me.Going)) break; } ui.Way(o.Mark, t > 5 && !near ? 1 : 0); if (gil && t > 25) { Note("오락기까지 못 감"); break; } yield return null; }
            walkT += t; ui.Way(default, 0); Lock(); me.Halt(); ui.Task("");
        }
        if (how == "기록")
        {
            t = Time.realtimeSinceStartup; var d = new Orak.Don { bill = (int)N("엄마돈") }; if (o.rank == null) o.Rank_(Sunwi(), false); eye.Free(); game = true; yield return o.Girok(me, deok, this, d); game = false; Set("엄마돈", d.bill + d.pile * 100); Set("엄마동전", d.pile); Set("쓴엄마돈", d.used * 100); Set("기록", d.record ? 1 : 0); Set("덕배감", d.gone ? 1 : 0); Set("점수", o.final); if (o.named != "") var["새이름"] = o.named; play_ += Time.realtimeSinceStartup - t; Note($"오락 기록 {Time.realtimeSinceStartup - t:0}초, 점수 {o.final}, 엄마 동전 {d.used}, 기록 {d.record}"); black = true; yield break;
        }
        t = Time.realtimeSinceStartup; int mode = how == "혼자" ? 0 : how == "덕배" ? 1 : 2; if (mode == 1) yield return Fade(true, .3f); eye.Free(); game = true; yield return o.Story(mode, me, deok, this); game = false; Set("점수", o.final); Set("판수", Mathf.Max(1, o.waves)); play_ += Time.realtimeSinceStartup - t; Note($"오락 {how} {Time.realtimeSinceStartup - t:0}초, 점수 {o.final}"); black = true; if (mode == 2) { Set("첫점수", o.final); var["이름"] = o.named; }  if (mode == 2) yield break;
        var hyun = Find("현우"); if (mode == 0) { deok?.Put(o.Beside(.62f, -1.10f), o.Look_ + 210); hyun?.Put(o.Beside(-1.10f, -1.25f), o.Look_ + 60); me.Put(o.Beside(-.10f, -1.18f), o.Look_ + 150); } yield return Fade(false, .3f);
    }
}
