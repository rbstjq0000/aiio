using System.IO;
using UnityEngine;

// 공책 RPG에 적힌 것. 레벨, 연필에 쓴 숫자, 돈, 캐쉬, 며칠째인지, 내가 그린 그림. 껐다 켜도 남음. 시험할 때는 저장 안 함
public static class GongGi
{
    public const int Days = 7, Items = 3;
    [System.Serializable] public class Data { public int day, level = 1, exp, gold = 1, cash, armor, job, debt, clear = -1, quest, loop, own = 1, wp, key, ver, wear, hat, ownW = 1, ownH = 1, up; public int[] face = { 0, 2, 1, 3, 1, 2 }; public int[] item = new int[Items]; public int[] stamp = new int[Days]; public int[] st = new int[3]; public int[] jae = new int[6]; public bool drawn, met; }
    // 싱글이랑 멀티(놀이 고르기, 파티)는 따로 적음. 시험할 때만 안 적음
    static Data d; static string at; static bool Sihyeom => Boot.Test || Iyagi.bot || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-matdae") >= 0 || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-walktest") >= 0; static string Key => !Purse.memo ? "공책RPG" : Sihyeom ? "" : "공책RPG멀티"; public static bool Multi => Purse.memo;
    public static Data D { get { if (guest) return d; var k = Key; if (d == null || k != at) { at = k; line = col = null; var s = k == "" ? "" : PlayerPrefs.GetString(k, ""); d = s == "" ? new Data { ver = 2 } : JsonUtility.FromJson<Data>(s); if (d.ver < 2) Olgi(d); } return d; } }
    // 상점이랑 능력치가 없던 때 하던 것. 오른 레벨만큼 능력치를 고루 줌
    static void Olgi(Data q) { q.ver = 2; for (int i = 0; i < 3; i++) q.st[i] = (q.level - 1 + 2 - i) / 3; q.gold *= Sc(q.day); q.exp = 0; }
    // 이야기에서 하는 건 따로. 하던 것도, 그려 둔 것도 안 건드림
    static bool guest; static Data kept; static Texture2D line0, col0; public static void Guest(bool on, bool geurim = false) { if (on == guest) return; if (on) { if (geurim) Mine(out _, out _); kept = D; line0 = line; col0 = col; d = new Data { met = true, ver = 2, drawn = geurim }; if (!geurim) line = col = null; } else { d = kept; line = line0; col = col0; } guest = on; }
    public static void Save() { if (guest || d == null || at == "") return; PlayerPrefs.SetString(at, JsonUtility.ToJson(d)); PlayerPrefs.Save(); }
    // 다음 탄. 레벨이랑 장비, 돈은 그대로 두고 처음 장부터. 괴물이 훨씬 셈
    public static void Daeum() { D.loop++; D.day = D.quest = D.key = 0; D.clear = -1; D.stamp = new int[Days]; Save(); }
    public static void New(int loop) { bool drawn = D.drawn; d = new Data { loop = loop, drawn = drawn, met = true, ver = 2 }; Save(); }

    // ── 직업 ── 번호는 먼저 있던 셋을 안 바꾸려고 궁수가 넷째
    public static readonly string[] JobN = { "백수", "검사", "법사", "도둑", "궁수" }, UpN = { "백수", "검왕", "대법사", "괴도", "명궁" }, JobArt = { "stick", "sword", "staff", "dagger", "nbow" }, JobDoes = { "", "제때 치면 더 아픔", "잉크가 두 배로 참", "돈을 더 주움", "멀리서 제때 쏘면 더 아픔" }; public static readonly int[] JobSeq = { 1, 4, 2, 3 }; public static string Job => (D.up > 0 ? UpN : JobN)[D.job]; public const int UpLv = 8, GiLv = 4;
    // 기술 둘. 앞 것은 잉크를 다 써서 색칠하는 필살기, 뒤 것은 굴리기 전에 쓰는 것
    public static readonly string[] Gi1 = { "필살기", "번개 베기", "불덩이", "폭탄 던지기", "화살비" }, Gi1Does = { "칠한 만큼 셈", "칠한 만큼 셈. 넷 중에 제일 아픔", "칠한 만큼 셈. 세 번 더 탐", "칠한 만큼 셈. 돈도 떨어짐", "칠한 만큼 셈. 다음 공격이 느려짐" }, Gi2 = { "", "기합", "얼음", "숨기", "연속 쏘기" }, Gi2Does = { "", "이번에 나온 숫자 두 배", "한 번 쉬게 함. 잇달아는 못 씀", "두 대 막음", "한 번 더 굴림" }; public static int Gi2Ink => (D.job == 2 ? 4 : 3) - D.up; public static bool Has2 => D.job > 0 && D.level >= GiLv;
    // 공책 돈. 장이 넘어갈수록 말도 안 되게 뜀. 만 억부터는 조
    static readonly int[] sc = { 1, 3, 8, 25, 80, 250, 800 }; public static int Sc(int day) => sc[Mathf.Clamp(day, 0, 6)]; public static string Uk(int n) => n < 10000 ? n + "억" : n / 10000 + "조" + (n % 10000 > 0 && n < 100000 ? " " + n % 10000 + "억" : "");
    // 잡으면 나오는 것
    public static readonly string[] Jae = { "지우개 가루", "박쥐 날개", "뼈 조각", "실내화 끈", "빨간 날개", "까만 뼈" }, JaeArt = { "crumb", "jwing", "jbone", "jlace", "jwing", "jbone" }; public static Color? JaeHue(int k) => k == 4 ? new Color(.85f, .12f, .10f) : k == 5 ? new Color(.12f, .10f, .16f) : (Color?)null;

    // ── 무기 ── 덕배가 그려서 내놓는 것. 처음 둘 말고는 진짜 물건이랑 바꾸거나(swap 물건 번호) 캐쉬로 삼. day째 장부터 나옴
    // way 때리는 법: 0 한 대, 1 두 번 따닥, 2 멀리서 쏘기, 3 눌러서 들었다 놓기, 4 불붙이기, 5 다섯 번 두드리기, 6 피 빨기, 7 세 번
    // 8 멀리서 한 발, 9 세 발, 10 두 발, 11 맞히면 잉크 하나 더, 12 맞히면 하트 하나. job은 잘 맞는 직업(비트). 맞으면 힘 둘 더
    public class Mugi { public string name, art, does, shot = "star"; public int atk, day, gold, cash, swap = -1, way, job, jae = -1, need; }
    public static readonly Mugi[] Arms = {
        new Mugi { name = "나뭇가지", art = "stick", does = "그냥 나뭇가지", swap = -1 },
        new Mugi { name = "십억짜리 칼", art = "sword", does = "그냥 비쌈", atk = 1, gold = 10, job = 2 },
        new Mugi { name = "쌍둥이 번개칼", art = "dual", does = "따닥. 두 번 때림", atk = 1, day = 1, cash = 5, swap = 15, way = 1, job = 10 },
        new Mugi { name = "얼음활", art = "bow", does = "제대로 맞히면 다음 공격이 느려짐", atk = 2, day = 2, cash = 6, swap = 4, way = 2, job = 16 },
        new Mugi { name = "톱니도끼", art = "axe", does = "들었다가 딱 맞춰 놓으면 두 배", atk = 2, day = 2, cash = 7, swap = 11, way = 3, job = 2 },
        new Mugi { name = "불꽃 대검", art = "fsword", does = "제대로 맞히면 불이 붙음", atk = 3, day = 3, cash = 8, swap = 6, way = 4, job = 2 },
        new Mugi { name = "레이저총", art = "laser", does = "박자 맞춰 다섯 발", atk = 2, day = 4, cash = 9, swap = 12, way = 5, job = 20, shot = "bolt" },
        new Mugi { name = "용이빨 낫", art = "scythe", does = "제대로 맞히면 하트 하나 참", atk = 4, day = 5, cash = 10, swap = 20, way = 6, job = 12 },
        new Mugi { name = "마왕검", art = "dsword", does = "세 번 벰. 진짜 셈", atk = 5, day = 6, cash = 14, swap = 13, way = 7, job = 30 },
        // 무기점에서 공책 돈으로. 셋째 줄부터는 재료도 있어야 됨
        new Mugi { name = "나무 활", art = "nbow", does = "멀리서 한 발", atk = 1, gold = 10, way = 8, job = 16, shot = "bolt" }, new Mugi { name = "요술 지팡이", art = "staff", does = "멀리서 한 발", atk = 1, gold = 10, way = 8, job = 4 }, new Mugi { name = "단검", art = "dagger", does = "두 번 찌름", atk = 1, gold = 10, way = 1, job = 8 },
        new Mugi { name = "백억짜리 대검", art = "gsword", does = "그냥 되게 비쌈", atk = 4, day = 2, gold = 100, job = 2, jae = 2, need = 2 }, new Mugi { name = "바람 활", art = "wbow", does = "두 발 쏨", atk = 3, day = 2, gold = 100, way = 10, job = 16, shot = "bolt", jae = 1, need = 2 }, new Mugi { name = "번개 지팡이", art = "tstaff", does = "제대로 맞히면 잉크 하나 더", atk = 3, day = 2, gold = 100, way = 11, job = 4, shot = "bolt", jae = 2, need = 2 }, new Mugi { name = "표창", art = "surik", does = "세 개 던짐", atk = 3, day = 2, gold = 100, way = 9, job = 8, shot = "surik", jae = 1, need = 2 },
        new Mugi { name = "용 잡는 칼", art = "ysword", does = "두 번 벰", atk = 5, day = 4, gold = 999, way = 1, job = 2, jae = 4, need = 3 }, new Mugi { name = "별똥별 활", art = "mbow", does = "세 발 쏨", atk = 5, day = 4, gold = 999, way = 9, job = 16, jae = 4, need = 3 }, new Mugi { name = "해골 지팡이", art = "sstaff", does = "제대로 맞히면 하트 하나 참", atk = 5, day = 4, gold = 999, way = 12, job = 4, shot = "fire", jae = 4, need = 3 }, new Mugi { name = "늑대 발톱", art = "claw", does = "세 번 할큄", atk = 5, day = 4, gold = 999, way = 7, job = 8, jae = 4, need = 3 } };
    public const int Cashed = 8; public static readonly int[,] Pan = { { 1, 9, 10, 11 }, { 12, 13, 14, 15 }, { 16, 17, 18, 19 } };      // 무기점에 놓인 차례. 줄은 비싼 순서, 칸은 JobSeq
    public static bool Fit(Mugi m) => D.job > 0 && (m.job >> D.job & 1) == 1; public static int Him(Mugi m) => m.atk + (Fit(m) ? 2 : 0);

    // ── 갑옷이랑 모자 ── heart 하트, him 힘, ink 처음에 차 있는 잉크, mak 처음에 막는 대수, don 돈
    public class Ot { public string name, art = "", does; public int day, gold, jae = -1, need, heart, him, ink, mak; public bool don; public float cb, eop; }
    public static readonly Ot[] Wears = { new Ot { name = "맨몸", does = "" }, new Ot { name = "골판지 갑옷", art = "boxv", does = "하트 하나", gold = 8, heart = 1 }, new Ot { name = "박쥐 망토", art = "batc", does = "하트 둘", day = 1, gold = 30, jae = 1, need = 2, heart = 2 }, new Ot { name = "뼈다귀 갑옷", art = "bonev", does = "하트 셋", day = 2, gold = 90, jae = 2, need = 3, heart = 3 }, new Ot { name = "불꽃 갑옷", art = "firev", does = "하트 넷", day = 4, gold = 900, jae = 4, need = 3, heart = 4 }, new Ot { name = "마왕 갑옷", art = "kingv", does = "하트 다섯", day = 5, gold = 3000, jae = 5, need = 4, heart = 5 } };
    public static readonly Ot[] Hats = { new Ot { name = "맨머리", does = "" }, new Ot { name = "빨간 머리띠", art = "band", does = "힘 하나", gold = 12, him = 1, cb = .32f, eop = .17f }, new Ot { name = "냄비 모자", art = "potm", does = "한 대 막고 시작", day = 1, gold = 40, jae = 0, need = 3, mak = 1, cb = .26f, eop = .13f }, new Ot { name = "도둑 복면", art = "mask", does = "돈 반 더", day = 2, gold = 120, jae = 1, need = 3, don = true, cb = .32f, eop = .25f }, new Ot { name = "마법 모자", art = "whood", does = "잉크 둘 차고 시작", day = 3, gold = 300, jae = 3, need = 3, ink = 2, cb = .08f, eop = .09f }, new Ot { name = "왕관", art = "crown", does = "힘 둘 하트 하나 잉크 하나", day = 5, gold = 5000, jae = 5, need = 3, him = 2, heart = 1, ink = 1, cb = .17f, eop = .04f } };
    public static Ot W => Wears[D.wear]; public static Ot M => Hats[D.hat]; public static bool OwnO(bool hat, int k) => ((hat ? D.ownH : D.ownW) >> k & 1) == 1;
    public static Mugi Now => Arms[D.wp]; public static bool Own(int k) => (D.own >> k & 1) == 1;
    // 캐쉬로 사는 나머지
    public static readonly (string name, string art, int cash, string does)[] Shop = { ("부활 물약", "potion", 3, "죽으면 한 번 살아남"), ("날개", "wing", 6, "두 번 뛰기"), ("레벨 카드", "star", 5, "레벨 하나 올림") };
    // 진짜 과자랑 장난감을 덕배한테 주면 받는 캐쉬. 백 원에 하나
    static readonly int[] worth = { 1, 1, 1, 1, 2, 2, 3, 2, 2, 3, 2, 2, 3, 8, 5, 5, 5, 5, 5, 5, 2, 5, 0, 5, 5, 5, 5, 3, 2, 12, 7, 4, 4, 20 }; public static int Worth(int k) => k < worth.Length ? worth[k] : 5;

    // ── 연필 면 ── 0은 꽝, 1~9는 숫자, 그 위는 특별한 면
    public const int Twice = 20, Heart = 21, Guard = 22, Fire = 23, Ink = 24; public static string Face(int f) => f == 0 ? "꽝" : f < 20 ? f.ToString() : f == Twice ? "두 배" : f == Heart ? "하트" : f == Guard ? "방패" : f == Fire ? "불" : "잉크";
    public static string Does(int f) => f == 0 ? "헛방" : f < 20 ? f + " 때림" : f == Twice ? "한 번 더 굴려서 두 배" : f == Heart ? "이 때리고 하트 하나 참" : f == Guard ? "이 때리고 한 대 막음" : f == Fire ? "삼 때리고 불붙임" : "이 때리고 잉크 둘 참";
    public static int Hits(int f) => f < 20 ? f : f == Fire ? 3 : f == Twice ? 0 : 2;

    // ── 내가 그린 그림 ── 선만 있는 것이랑 색칠한 것
    public const int Pix = 384; static Texture2D line, col; static string Ip => at == "공책RPG멀티" ? "멀티" : "나"; static string Dir => Path.Combine(Application.persistentDataPath, "공책");
    public static bool Mine(out Texture2D l, out Texture2D c)
    {
        _ = D; l = line; c = col; if (line) return true; if (guest || D == null || at == "" || !File.Exists(Path.Combine(Dir, Ip + "선.png"))) return false;
        Texture2D Load(string n) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, true); t.LoadImage(File.ReadAllBytes(Path.Combine(Dir, n))); t.wrapMode = TextureWrapMode.Clamp; return t; } l = line = Load(Ip + "선.png"); c = col = Load(Ip + "색.png"); Meori(); return true;
    }
    public static void Keep(Color32[] ln, Color32[] cl)
    {
        Texture2D Make(Color32[] p) { var t = new Texture2D(Pix, Pix, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(p); t.Apply(true); return t; } D.drawn = true; line = Make(ln); col = Make(cl); Meori(); Save(); if (guest || at == "") return; Directory.CreateDirectory(Dir); File.WriteAllBytes(Path.Combine(Dir, Ip + "선.png"), line.EncodeToPNG()); File.WriteAllBytes(Path.Combine(Dir, Ip + "색.png"), col.EncodeToPNG());
    }
    public static void Forget() { D.drawn = false; line = col = null; }
    // 그린 그림에서 머리 꼭대기. 모자를 거기 씌움. 가로는 가운데가 0, 세로는 발이 0
    public static Vector2 Kkok = new Vector2(0, .90f); static void Meori()
    {
        var p = col.GetPixels32(); int top = -1; float sum = 0; int n = 0; for (int y = col.height - 1; y >= 0; y--) { int c = 0; float sx = 0; for (int x = 0; x < col.width; x++) if (p[y * col.width + x].a > 128) { c++; sx += x; } if (top < 0 && c > 8) top = y; if (top >= 0) { sum += sx; n += c; if (top - y > col.height * .14f) break; } } Kkok = n > 0 ? new Vector2(sum / n / col.width - .5f, top / (float)col.height) : new Vector2(0, .90f);
    }
}
