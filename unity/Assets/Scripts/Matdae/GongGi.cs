using System.IO;
using UnityEngine;

// 공책 RPG에 적힌 것. 레벨, 연필에 쓴 숫자, 돈, 캐쉬, 며칠째인지, 내가 그린 그림. 껐다 켜도 남음. 시험할 때는 저장 안 함
public static class GongGi
{
    public const int Days = 7, Items = 3;
    [System.Serializable] public class Data { public int day, level = 1, exp, gold = 1, cash, armor, job, debt, clear = -1, quest, loop, own = 1, wp, key; public int[] face = { 0, 1, 1, 2, 2, 3 }; public int[] item = new int[Items]; public int[] stamp = new int[Days]; public bool drawn, met; }
    static Data d; public static Data D { get { if (d == null) { var s = Purse.memo ? "" : PlayerPrefs.GetString("공책RPG", ""); d = s == "" ? new Data() : JsonUtility.FromJson<Data>(s); } return d; } }
    // 이야기에서 하는 건 따로. 하던 것도, 그려 둔 것도 안 건드림
    static bool guest; static Data kept; static Texture2D line0, col0; public static void Guest(bool on) { if (on == guest) return; if (on) { kept = D; line0 = line; col0 = col; d = new Data { met = true }; line = col = null; } else { d = kept; line = line0; col = col0; } guest = on; }
    public static void Save() { if (guest) return; if (!Purse.memo) { PlayerPrefs.SetString("공책RPG", JsonUtility.ToJson(D)); PlayerPrefs.Save(); } }
    public static void New(int loop) { bool drawn = D.drawn; d = new Data { loop = loop, drawn = drawn, met = true }; Save(); }

    // ── 무기 ── 덕배가 그려서 내놓는 것. 처음 둘 말고는 진짜 물건이랑 바꾸거나(swap 물건 번호) 캐쉬로 삼. day째 장부터 나옴
    // way 때리는 법: 0 한 대, 1 두 번 따닥, 2 멀리서 쏘기, 3 눌러서 들었다 놓기, 4 불붙이기, 5 다섯 번 두드리기, 6 피 빨기, 7 세 번
    public class Mugi { public string name, art, does; public int atk, day, gold, cash, swap, way; }
    public static readonly Mugi[] Arms = {
        new Mugi { name = "나뭇가지", art = "stick", does = "그냥 나뭇가지", swap = -1 },
        new Mugi { name = "십억짜리 칼", art = "sword", does = "한 대에 일 더", atk = 1, gold = 10, swap = -1 },
        new Mugi { name = "쌍둥이 번개칼", art = "dual", does = "따닥. 두 번 때림", atk = 1, day = 1, cash = 5, swap = 15, way = 1 },
        new Mugi { name = "얼음활", art = "bow", does = "제대로 맞히면 다음 공격이 느려짐", atk = 2, day = 2, cash = 6, swap = 4, way = 2 },
        new Mugi { name = "톱니도끼", art = "axe", does = "들었다가 딱 맞춰 놓으면 두 배", atk = 2, day = 2, cash = 7, swap = 11, way = 3 },
        new Mugi { name = "불꽃 대검", art = "fsword", does = "제대로 맞히면 불이 붙음", atk = 3, day = 3, cash = 8, swap = 6, way = 4 },
        new Mugi { name = "레이저총", art = "laser", does = "박자 맞춰 다섯 발", atk = 2, day = 4, cash = 9, swap = 12, way = 5 },
        new Mugi { name = "용이빨 낫", art = "scythe", does = "제대로 맞히면 하트 하나 참", atk = 4, day = 5, cash = 10, swap = 20, way = 6 },
        new Mugi { name = "마왕검", art = "dsword", does = "세 번 벰. 진짜 셈", atk = 5, day = 6, cash = 14, swap = 13, way = 7 } };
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
    public const int Pix = 384; static Texture2D line, col; static string Dir => Path.Combine(Application.persistentDataPath, "공책");
    public static bool Mine(out Texture2D l, out Texture2D c)
    {
        l = line; c = col; if (line) return true; if (guest || Purse.memo || !File.Exists(Path.Combine(Dir, "나선.png"))) return false;
        Texture2D Load(string n) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, true); t.LoadImage(File.ReadAllBytes(Path.Combine(Dir, n))); t.wrapMode = TextureWrapMode.Clamp; return t; } l = line = Load("나선.png"); c = col = Load("나색.png"); return true;
    }
    public static void Keep(Color32[] ln, Color32[] cl)
    {
        Texture2D Make(Color32[] p) { var t = new Texture2D(Pix, Pix, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(p); t.Apply(true); return t; } line = Make(ln); col = Make(cl); D.drawn = true; Save(); if (guest || Purse.memo) return; Directory.CreateDirectory(Dir); File.WriteAllBytes(Path.Combine(Dir, "나선.png"), line.EncodeToPNG()); File.WriteAllBytes(Path.Combine(Dir, "나색.png"), col.EncodeToPNG());
    }
    public static void Forget() { line = col = null; D.drawn = false; }
}
