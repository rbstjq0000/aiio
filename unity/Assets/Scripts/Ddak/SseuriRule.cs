using System.Collections.Generic;
using UnityEngine;

// 딱지 판쓸이 규칙이랑 머리. 화면, 소리, 카메라는 하나도 모름. 자리는 판 기준 미터(x 나에서 덕배 쪽, y가 판의 z)
// 딱지마다 들린 변이 하나 있음. 내 딱지를 그 변 바로 옆 바닥에 내려치면 넘어가면서 들린 변 반대쪽으로 한 뼘 날아가고, 내려앉은 데 있던 딱지도 같은 식으로 넘어감
// 넘긴 건 이번 차례 더미에 쌓임. 못 넘기면 더미가 도로 바닥에 깔림. 멈추면 내 것이 됨. 차례가 바뀔 때마다 모자란 만큼 새로 깔고, 먼저 정한 만큼 먹으면 이김
public class SseuriRule
{
    public class Jang { public int i, lift, at = -1; public Card c; public Vector2 p; public float yaw, gap; public int Gap => c.King ? 2 : 1; public float Half => c.Half; }      // at은 -1 바닥, 0 1 이번 차례 더미, 2 3 먹은 것. gap은 벌어진 만큼(.2 납작 ~ 1 활짝)
    public class Nam { public Jang j; public Vector2 from, to, dir; public int by = -1, dan; }                  // 넘어간 것 하나. by는 누가 내려앉아서 넘겼나(-1이면 친 바람), dan은 몇 번째 물결인지
    public class Chin { public readonly List<Nam> nam = new List<Nam>(); public readonly List<Jang> deul = new List<Jang>(); public int val; public Vector2 at; public bool yak; }     // 한 번 친 것. deul은 넘어가진 않고 들썩인 것

    // 만져 볼 숫자. Bit 치는 딱지 한가운데가 들린 변에서 떨어져야 하는 만큼(딱지 반폭이 .066이라 네모를 들린 변에 딱 붙이면 한가운데), Yak 이보다 느리면 친 것도 아님, Ga 칠 자리 가장자리에서 넘기는 데 드는 빠르기, Ppyeom 날아가는 거리, Dae 내려앉은 데서 두 딱지 반폭 더한 것의 이만큼 안이면 맞은 것
    // Tteol 치켜든 손이 흔들리는 폭(미터)이랑 이어 넘길 때마다 느는 폭, Ppal 그 빠르기(라디안/초), Eok 두 장 이어지는 몫, Se 세 장 넘게 이어지는 몫, Nap 납작한 몫
    public static float Bit = .070f, Yak = 2.0f, Ga = 3.6f, Ppyeom = .20f, Dae = .74f, Tteol0 = .003f, Tteol1 = .007f, Ppal0 = 4.6f, Ppal1 = 1.1f, Eok = .26f, Se = .08f, Nap = .34f, Neo = .8f;
    public static readonly Vector2 Lo = new Vector2(-.50f, -.32f), Hi = new Vector2(.50f, .01f), SLo = new Vector2(-.55f, -.34f), SHi = new Vector2(.55f, .12f), TLo = new Vector2(-.57f, -.41f), THi = new Vector2(.57f, .19f);      // 딱지 까는 데, 손이 가서 칠 수 있는 데, 날아가 내려앉아도 되는 데

    public readonly List<Jang> all = new List<Jang>(); public readonly List<Jang> saero = new List<Jang>(); public int turn, chim, iBeon; public readonly int pan, goal;      // iBeon은 이번 차례에 몇 번 넘겼는지, chim은 이 판에서 친 횟수, saero는 방금 새로 깐 것
    readonly System.Random r; float R() => (float)r.NextDouble(); float R(float a, float b) => a + (b - a) * (float)r.NextDouble();
    public static Vector2 Dir(float deg) => new Vector2(Mathf.Sin(deg * Mathf.Deg2Rad), Mathf.Cos(deg * Mathf.Deg2Rad));
    public static Vector2 Deul(Jang j) => Dir(j.yaw + j.lift * 90);

    // cards는 맨 처음에 까는 것, goal은 몇 장 먼저 먹으면 이기는지
    public SseuriRule(int seed, IList<Card> cards, int goal, bool geoul = false) { this.geoul = geoul; r = new System.Random(seed); this.goal = goal; pan = cards.Count; foreach (var c in cards) all.Add(new Jang { i = all.Count, c = c }); Kkalgi(); Dwijib(); saero.AddRange(all); }
    // 딴 컴퓨터랑 칠 때 한쪽은 판을 좌우로 뒤집어 봄. 새로 까는 셈만 바로 놓고 함
    readonly bool geoul; void Dwijib() { if (!geoul) return; foreach (var j in all) { j.p.x = -j.p.x; j.yaw = -j.yaw; j.lift = (4 - j.lift) % 4; } }

    public IEnumerable<Jang> Badak { get { foreach (var j in all) if (j.at < 0) yield return j; } }
    int Se_(int at) { int n = 0; foreach (var j in all) if (j.at == at) n++; return n; } int Hap(int at) { int n = 0; foreach (var j in all) if (j.at == at) n += j.Gap; return n; }
    public int Nameun => Se_(-1); public int Deomi(int w) => Hap(w); public int DeomiJang(int w) => Se_(w); public int Meok(int w) => Hap(w + 2);
    public int Igim => Meok(0) >= goal ? 0 : Meok(1) >= goal ? 1 : -1;

    // ── 들린 변 옆 칠 자리 ── 치는 딱지 한가운데가 올 자리. 벌어질수록 넓음. a는 들린 변에서 바깥으로 나간 만큼, b는 변을 따라 비낀 만큼
    static float ALo(Jang j) => Bit - .0055f - .019f * j.gap * Neo; static float AHi(Jang j) => Bit + .0055f + .019f * j.gap * Neo; static float BHi(Jang j) => .016f + .030f * j.gap * Neo + (j.Half - .065f);
    public static Vector2 Jari(Jang j) => j.p + Deul(j) * (j.Half + (ALo(j) + AHi(j)) / 2);
    public static float Neolbi(Jang j) => (AHi(j) - ALo(j)) / 2;      // 칠 자리 너비 반쪽
    // 0보다 크면 넘어감. 1이면 딱 한가운데
    public static float Matna(Jang j, Vector2 s, bool bal = false) { var v = s - j.p; var l = Deul(j); float a = Vector2.Dot(v, l) - j.Half, b = Mathf.Abs(Vector2.Dot(v, new Vector2(l.y, -l.x))), m = (ALo(j) + AHi(j)) / 2, w = Neolbi(j) * (bal ? BalNeo : 1); return Mathf.Min(1 - Mathf.Abs(a - m) / w, 1 - b / (BHi(j) * (bal ? BalNeo : 1))); }
    // 그 자리에서 넘기는 데 드는 빠르기. 딱 맞으면 가볍게 쳐도 넘어가고, 비끼면 있는 힘껏 쳐야 겨우. 자리가 먼저고 힘은 그다음
    public static float Need(float m) => Mathf.Lerp(Ga, Yak, m);
    // 손목을 꺾은 만큼(gak -1~1) 날아가는 쪽이 돌아감. 발을 대면(bal) 걸려서 잘 일어서는 대신 그 자리에 넘어져서 이어지지 않음
    public static float BalNeo = 1.55f, Kkeokk = 42; static Vector2 Dol(Vector2 v, float deg) { float a = deg * Mathf.Deg2Rad, c = Mathf.Cos(a), n = Mathf.Sin(a); return new Vector2(v.x * c + v.y * n, v.y * c - v.x * n); } static Vector2 Gadwo(Vector2 p) => new Vector2(Mathf.Clamp(p.x, TLo.x, THi.x), Mathf.Clamp(p.y, TLo.y, THi.y));

    // ── 치면 어떻게 되나 ── 판은 안 바꿈. top은 친 빠르기(1초에 화면 높이의 몇 배). Yak보다 느리면 활짝 벌어진 것만 제자리에서 넘어가고 안 날아감
    public Chin Bogi(Vector2 s, float top = 9, float gak = 0, bool bal = false)
    {
        bool yak = top < Yak; var h = new Chin { at = s, yak = yak }; var gone = new HashSet<Jang>(); var q = new List<Nam>();
        foreach (var j in Badak) { float m = Matna(j, s, bal); if (m <= 0 || (yak ? j.gap <= .75f || q.Count > 0 : top < Need(m))) continue; gone.Add(j); var d = Dol(-Deul(j), gak * Kkeokk); q.Add(new Nam { j = j, from = j.p, dir = d, to = Gadwo(j.p + d * (yak ? .03f : bal ? .05f : Ppyeom)) }); }
        for (int k = 0; k < q.Count; k++)
        {
            var n = q[k]; h.nam.Add(n); h.val += n.j.Gap; if (yak || bal) continue;
            foreach (var j in Badak) if (!gone.Contains(j) && (j.p - n.to).magnitude < (j.Half + n.j.Half) * Dae) { gone.Add(j); var d = -Deul(j); q.Add(new Nam { j = j, from = j.p, dir = d, to = j.p + d * Ppyeom, by = n.j.i, dan = n.dan + 1 }); }
        }
        foreach (var j in Badak) if (!gone.Contains(j) && (j.p - s).magnitude < .17f) h.deul.Add(j);
        return h;
    }

    // ── 진짜로 침 ── 넘긴 건 더미로. 하나도 못 넘기면 false를 돌려주고, 들썩인 것은 더 벌어짐(다음 사람이 쉬워짐)
    public bool Chigi(Chin h) { chim++; if (h.nam.Count > 0) { iBeon++; foreach (var n in h.nam) n.j.at = turn; return true; } if (h.yak) return false; foreach (var j in h.deul) j.gap = Mathf.Min(1, j.gap + .22f); return false; }
    // 그만 먹기. 더미가 내 것이 되고 차례가 넘어감
    public void Geuman() { Dwijib(); Geuman_(); Dwijib(); } void Geuman_() { foreach (var j in all) if (j.at == turn) j.at = turn + 2; if (Igim < 0) Neom(); }
    // 못 넘김. 더미가 도로 깔림. 새로 깐 것들을 돌려줌
    public List<Jang> Dojil() { Dwijib(); var l = Dojil_(); Dwijib(); return l; } List<Jang> Dojil_() { var l = new List<Jang>(); foreach (var j in all) if (j.at == turn) { j.at = 9; l.Add(j); } foreach (var j in l) Noki(j, R(.45f, 1)); Neom(); return l; }
    void Neom() { turn = 1 - turn; iBeon = 0; Chaeugi(); }
    // 모자란 만큼 새로 깖. 왕딱지는 판에 하나만
    void Chaeugi() { saero.Clear(); for (int n = Nameun; n < pan; n++) { bool king = r.NextDouble() < .16f; foreach (var j in all) if (j.c.King && j.at < 2) king = false; var q = new Jang { i = all.Count, c = new Card(king ? 5 : Jongi()), at = 9 }; all.Add(q); Noki(q, king ? R(.3f, .45f) : r.NextDouble() < Nap ? R(.22f, .36f) : R(.5f, 1)); saero.Add(q); } }

    // 판에 제일 적은 종이로. 같은 것만 잔뜩 깔리지 않게
    int Jongi() { int k = r.Next(5), best = 99, w = 0; for (int t = 0; t < 5; t++) { int p = (k + t) % 5, n = 0; foreach (var j in Badak) if (j.c.paper == p) n++; if (n < best) { best = n; w = p; } } return w; }

    // 들린 변 고르기. 손이 못 가는 데거나 화면 밖으로 날아가는 쪽은 뺌
    static bool In_(Vector2 p, Vector2 a, Vector2 b) => p.x >= a.x && p.x <= b.x && p.y >= a.y && p.y <= b.y;
    bool Byeon(Jang j) { int k = r.Next(4); for (int t = 0; t < 4; t++) { j.lift = (k + t) % 4; if (Mathf.Abs(Deul(j).x) > .7f && Deul(j).y > -.12f && In_(Jari(j), SLo, SHi) && In_(j.p - Deul(j) * Ppyeom, TLo, THi)) return true; } return false; }      // 들리는 쪽은 늘 왼쪽 아니면 오른쪽(살짝 뒤까지). 앞으로 들리면 낮은 카메라에서 옆날만 보이고, 뒤로 들리면 벌어진 데가 안 보임

    // ── 처음 깔기 ── 여러 번 던져 보고, 이어 넘어가는 줄이 있으면서 다 한 줄은 아닌 판을 고름
    void Kkalgi()
    {
        float best = -99; var keep = new List<(Vector2 p, float yaw, int lift, float gap)>(); int n = all.Count;
        for (int t = 0; t < 4000 && (t < 200 || keep.Count == 0); t++)
        {
            foreach (var j in all) j.at = 9; bool ok = true; var gaps = new List<float>(); for (int i = 0; i < n; i++) gaps.Add(i < n * (.98f - Nap) * .5f ? R(.85f, 1) : i < n * (.98f - Nap) ? R(.50f, .72f) : R(.22f, .36f)); for (int i = n - 1; i > 0; i--) { int k = r.Next(i + 1); (gaps[i], gaps[k]) = (gaps[k], gaps[i]); }
            foreach (var j in all) { if (!Bin(j)) { ok = false; break; } j.at = -1; j.yaw = R(-36, 36); j.gap = j.c.King ? R(.30f, .42f) : gaps[j.i]; if (!Byeon(j)) { ok = false; break; } } if (!ok) continue;
            int two = 0, three = 0; foreach (var j in all) { int c = Bogi(Jari(j)).nam.Count; if (c == 2) two++; else if (c > 2) three++; } float s = -Mathf.Abs(two - n * Eok) - 1.4f * Mathf.Abs(three - n * Se) + R(0, .5f); if (s > best) { best = s; keep.Clear(); foreach (var j in all) keep.Add((j.p, j.yaw, j.lift, j.gap)); }
        }
        for (int i = 0; i < n; i++) { var j = all[i]; j.at = -1; (j.p, j.yaw, j.lift, j.gap) = keep[i]; }
    }
    // 빈 데 하나 찾기. 넉넉한 데가 없으면 그중 제일 떨어진 데. 겹칠 수밖에 없으면 false
    bool Bin(Jang j) { float best = 0; for (int k = 0; k < 90; k++) { var p = new Vector2(R(Lo.x, Hi.x), R(Lo.y, Hi.y)); float m = 9; foreach (var o in all) if (o != j && o.at < 0) m = Mathf.Min(m, (o.p - p).magnitude / (o.Half + j.Half)); if (m <= best) continue; best = m; j.p = p; if (m > 1.32f) break; } return best > 1.10f; }
    // 한 장 더 놓기. 열에 넷은 이어 넘어가는 자리로(그 딱지가 날아가서 닿거나, 딴 것이 날아와서 닿게)
    void Noki(Jang j, float gap)
    {
        j.gap = gap; float want = R(); Vector2 bp = Vector2.zero; float by = 0, bs = -99; int bl = 1; for (int t = 0, m = 0; t < 10 && m < 400; m++) { bool bin = Bin(j); j.yaw = R(-36, 36); if (!Byeon(j)) continue; t++; j.at = -1; int c = Bogi(Jari(j)).nam.Count; j.at = 9; float s = (c < 4 ? c : 1 - c) - (bin ? 0 : 6); if (s > bs) { bs = s; bp = j.p; by = j.yaw; bl = j.lift; } if (bin && (want > Eok + Se && c < 4 || c == 2 && want > Se || c == 3)) break; }
        j.p = bp; j.yaw = by; j.lift = bl; j.at = -1;
    }

    // ── 머리 ── 덕배랑 시험 손이 같이 씀. sol은 솜씨(0~1)
    public class Su { public float gak; public bool bal; public Jang j; public Vector2 s; public float val, pro, ev; }
    // 이어서 넘길수록 치켜든 손이 크게, 빨리 떨림. 앞은 흔들리는 폭(미터), 뒤는 빠르기(라디안/초)
    public static float Tteollim(int n) => Tteol0 + Tteol1 * n; public static float Ppareugi(int n) => Ppal0 + Ppal1 * n;
    // 그만큼 떨릴 때 때를 맞춰 내려쳐도 비끼는 만큼. 솜씨는 때 맞추기
    public static float Bikkim(float sol, int n) { float a = Tteollim(n); return Mathf.Min(a * .72f, a * Ppareugi(n) * .46f * Mathf.Lerp(.15f, .05f, sol)); }
    // 이만큼 서툴면 넘길 가망이 얼마나 되나
    public static float Gamang(Jang j, float sol, int n, bool bal = false) { float e = .58f * Mathf.Lerp(.016f, .005f, sol), k = Bikkim(sol, n), s = Mathf.Sqrt(e * e + k * k), w = Neolbi(j) * (bal ? BalNeo : 1); return Mathf.Clamp01(1 - Mathf.Exp(-1.15f * Mathf.Pow(w / s, 1.25f))); }
    public Su Goreum(float sol, System.Random q)
    {
        Su best = null; foreach (var j in Badak) for (int g = -2; g <= 3; g++) { if (g != 0 && g != 3 && sol < .25f) continue; bool bal = g == 3; float gak = bal ? 0 : g * .5f; var s = Jari(j); var h = Bogi(s, 9, gak, bal); if (h.nam.Count == 0) continue; float see = q.NextDouble() < .35f + .65f * sol ? h.val : j.Gap; var u = new Su { j = j, s = s, val = h.val, pro = Gamang(j, sol, iBeon, bal), gak = gak, bal = bal }; u.ev = see * u.pro * (1 + (float)(q.NextDouble() - .5) * .5f * (1 - sol)); if (best == null || u.ev > best.ev) best = u; }
        return best;
    }
    // 더 칠까 멈출까. yok은 욕심(1이면 딱 셈대로, 크면 더 침)
    public bool Deo(Su s, float yok)
    {
        int t = Deomi(turn); if (t == 0) return true; if (s == null) return false; if (Meok(turn) + t >= goal) return false;
        return s.val * s.pro * yok > t * (1 - s.pro) * 1.05f;
    }
}
