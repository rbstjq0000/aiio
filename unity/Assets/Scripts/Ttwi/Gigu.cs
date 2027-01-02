using System.Collections.Generic;
using UnityEngine;

// 놀이터 기구에서 잡고 디딜 데. 모양은 안 그리고 자리만 적어 둠. 판이 세워질 때 채우고, 몸은 TtwiTam.cs가 여기 보고 붙음
// 자리를 옮기면 셋을 같이 고칠 것: 모양은 Editor/BuildEol.cs, 막히는 자리는 EolMap.cs의 obs, 잡는 자리는 여기
public static class Gigu
{
    // 가로 살이 죽 놓인 것(구름사다리). o가 첫 살 가운데, f가 뻗은 쪽
    public class Sal { public Vector3 o, f; public int n; public float gap, half, r; public Vector3 R => Vector3.Cross(Vector3.up, f); public Vector3 At(float k, float x = 0) => o + f * (k * gap) + R * x; public float Len => (n - 1) * gap; }
    // 가로대 하나(철봉, 옆 난간). n은 건너다보는 쪽(어느 쪽이든 매달릴 수 있음)
    public class Bar { public Vector3 a, b; public float r; public Wi wi; public Vector3 D => (b - a).normalized; public Vector3 N => Vector3.Cross(D, Vector3.up); public float Len => (b - a).magnitude; public Vector3 At(float x) => a + D * Mathf.Clamp(x, .10f, Len - .10f); }
    // 세로 봉
    public class Bong { public Vector3 at; public float top, r; public Bar bar; }
    // 타고 오르는 면(사다리, 정글짐 옆). o는 발치 가운데, n은 바깥쪽, up은 타고 오르는 쪽(미끄럼틀 사다리는 누워 있음), ys는 살 높이
    public class Byeok { public Vector3 o, n, up = Vector3.up; public float half, r; public float[] ys; public Wi wi; public Sal sal; public Vector3 R => Vector3.Cross(n, Vector3.up); public float Top => ys[ys.Length - 1]; }
    // 올라설 수 있는 데. 줄(가로대) 위만 디딤. ax, az는 줄 사이. 안쪽에 더 높은 단이 있으면 hole
    public class Wi { public Vector3 o, f = Vector3.forward; public float hx, hz, ax, az, hole; public Vector3 R => Vector3.Cross(Vector3.up, f); public Vector2 In(Vector3 p) { var d = p - o; return new Vector2(Vector3.Dot(d, R), Vector3.Dot(d, f)); } public Vector3 Out(Vector2 q) => o + R * q.x + f * q.y;
        // 제일 가까운 줄 위 자리. line은 그 줄이 뻗은 쪽
        public Vector3 Snap(Vector3 p, out Vector3 line)
        {
            var q = In(p); q.x = Mathf.Clamp(q.x, -hx, hx); q.y = Mathf.Clamp(q.y, -hz, hz); float sx = ax > 0 ? Mathf.Clamp(Mathf.Round((q.x + hx) / ax) * ax - hx, -hx, hx) : q.x > 0 ? hx : -hx, sy = az > 0 ? Mathf.Clamp(Mathf.Round((q.y + hz) / az) * az - hz, -hz, hz) : q.y > 0 ? hz : -hz;
            if (Mathf.Abs(sx - q.x) < Mathf.Abs(sy - q.y)) { q.x = sx; line = f; } else { q.y = sy; line = R; } return Out(q);
        }
        // 가장 가까운 가장자리. n은 안쪽
        public float Edge(Vector3 p, out Vector3 at, out Vector3 n) { var q = In(p); float a = hx - Mathf.Abs(q.x), b = hz - Mathf.Abs(q.y); if (a < b) { float s = Mathf.Sign(q.x); n = -R * s; at = Out(new Vector2(hx * s, q.y)); return a; } else { float s = Mathf.Sign(q.y); n = -f * s; at = Out(new Vector2(q.x, hz * s)); return b; } }
    }
    // 뺑뺑이. w는 도는 빠르기(라디안/초. 위에서 봐서 시계 쪽이 +)
    public class Baeng
    {
        public Transform dol; public Vector3 at; public float w, rim = 1.10f, grip = .98f, floor = .335f; public readonly List<Ttwigi> on = new List<Ttwigi>(); public Ttwigi by; public int juin = -1; public bool namMil; /* 동네에서 마지막에 민 사람, 친구가 미는 중(DongGi) */ public float Yaw => dol.eulerAngles.y;
        public float Son(int k) => Yaw + 30 + 60 * k; public int Near(float a) => Mathf.RoundToInt(Mathf.DeltaAngle(Yaw + 30, a) / 60);      // 손잡이 여섯 개가 있는 쪽(도)
        public Vector3 P(float rel, float r, float y) { float a = (Yaw + rel) * Mathf.Deg2Rad; return at + new Vector3(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r); }
        public void Tick(float dt) { if (w == 0) return; dol.Rotate(0, w * Mathf.Rad2Deg * dt, 0, Space.World); w *= Mathf.Exp(-(on.Count > 0 || by ? .10f : .24f) * dt); w = Mathf.MoveTowards(w, 0, .05f * dt); }
    }
    // 그네. th는 흔들린 각(라디안. +z 쪽이 +)
    public class Geune
    {
        // th 앞뒤로 간 각도, tw 줄이 꼬인 각도(라디안. 세 바퀴면 19쯤). who가 탄 애, duo가 같이 탄 애, mil이 뒤에서 미는 애. push는 이번 장에 탄 애들이랑 미는 애가 보탠 힘, moi는 다리를 뻗으면 커지는 도는 무게
        public Transform t; public Vector3 at; public float th, om, len = 1.905f, tw, twV, push, moi = 1, seul = -9; public Ttwigi who, duo, mil; public int nam = -1; public float namS = 1, namMil; public bool namMot; /* 동네에서 친구가 탐(번호, 보는 쪽, 내가 민 힘, 밀 수 없음) */ GeuneJul jul; public Quaternion Rot => Quaternion.Euler(-th * Mathf.Rad2Deg, 0, 0); public Vector3 Seat => at + Rot * new Vector3(0, -len + GeuneJul.Up(tw), 0); public float Amp => Mathf.Sqrt(th * th + om * om / 5.3f);
        public Vector3 Jul(float side, float h) => at + Rot * GeuneJul.At(tw, side, h, out _);      // 줄을 잡을 자리. side는 +x 쪽이면 1
        public void Go(float dt, float slow)
        {
            om += (-9.8f / 1.85f * Mathf.Sin(th) - slow * om + push) * dt; th = Mathf.Clamp(th + om * dt, -1.35f, 1.35f); push = 0; Dol(dt); Nota();
        }
        // 꼬인 줄이 풀리는 힘은 반 바퀴만 넘으면 더 꼬아도 그대로임. 그래서 풀리는 내내 점점 빨라지다가, 다 풀리면 그 기세로 반대로 감김
        public void Dol(float dt) { if (Mathf.Abs(tw) + Mathf.Abs(twV) < .004f) { tw = twV = 0; return; } float a = Mathf.Abs(tw); twV += (-5.4f * Mathf.Sin(Mathf.Min(a, 1.5708f)) * Mathf.Sign(tw) / moi - (a < 1.6f && Mathf.Abs(twV) < 3 ? .9f : .10f) * twV) * dt; tw += twV * dt; }
        public void Nota() { t.rotation = Rot; if (jul == null) { if (Mathf.Abs(tw) < .01f) return; jul = new GeuneJul(t); } jul.Go(tw); }
        public void Tick(float dt) { if (nam >= 0) return; if (who == null) { moi = 1; Go(dt, .16f); } else Nota(); }
    }
    // 짚고 넘는 낮은 것
    public class Low { public Vector3 at; public float w, d, h; public bool tire; }

    public static readonly List<Sal> sals = new List<Sal>(); public static readonly List<Bar> bars = new List<Bar>(); public static readonly List<Bong> bongs = new List<Bong>(); public static readonly List<Byeok> byeoks = new List<Byeok>(); public static readonly List<Wi> wis = new List<Wi>(); public static readonly List<Baeng> baengs = new List<Baeng>(); public static readonly List<Geune> geunes = new List<Geune>(); public static readonly List<Low> lows = new List<Low>();
    public static bool Any => sals.Count + bongs.Count + bars.Count > 0;
    public static void Clear() { sals.Clear(); bars.Clear(); bongs.Clear(); byeoks.Clear(); wis.Clear(); baengs.Clear(); geunes.Clear(); lows.Clear(); dams.Clear(); Ttwigi.dam = false; }
    // 거리에서 애들이 저 혼자 넘고 오를 데. at은 그 앞 땅, n은 가는 쪽
    public class Dam { public Vector3 at, n; } public static readonly List<Dam> dams = new List<Dam>();

    // 가게 거리에서 애들이 넘고 오를 데. 마당 난간은 양쪽에서
    public static void Geori()
    {
        foreach (float x in new[] { -14.2f, -5.2f, .9f, 5.5f }) foreach (float s in new[] { 1f, -1f }) dams.Add(new Dam { at = new Vector3(x, 0, 14.6f - s * 1.35f), n = Vector3.forward * s });
    }
    public static void Tick(float dt) { foreach (var b in baengs) b.Tick(dt); foreach (var g in geunes) g.Tick(dt); }

    // 얼음땡 놀이터(Resources/Eol/Nori.prefab). root는 세워 둔 모양
    public static Vector3 Wonjeom;      // 놀이터가 옮겨 앉은 만큼
    public static void Nori(Transform root)
    {
        Clear(); var O = Wonjeom = root ? root.position : Vector3.zero; Vector3 V(float x, float y, float z) => O + new Vector3(x, y, z);      // 단지랑 이어 붙인 데서는 놀이터가 통째로 옮겨 앉음
        // 구름사다리. 끝 사다리는 아래 살 셋뿐이고 위가 트여 있음
        var k = new Sal { o = V(6.125f, 1.72f, -.875f), f = Vector3.forward, n = 10, gap = .35f, half = .35f, r = .0165f }; sals.Add(k); var kw = new Wi { o = V(6.125f, 1.737f, .70f), hx = .33f, hz = 1.575f, az = .35f }; wis.Add(kw);
        foreach (float s in new[] { -1f, 1f }) { byeoks.Add(new Byeok { o = V(6.125f, 0, .70f + s * 1.575f), n = new Vector3(0, 0, s), half = .30f, r = .018f, ys = new[] { .32f, .62f, .92f }, wi = kw, sal = k }); bars.Add(new Bar { a = V(6.125f + s * .35f, 1.72f, -.875f), b = V(6.125f + s * .35f, 1.72f, 2.275f), r = .031f, wi = kw }); }
        // 봉 넷이랑 위에 얹힌 가로대
        var top = new Bar { a = V(-1.225f, 2.45f, 4.725f), b = V(2.275f, 2.45f, 4.725f), r = .036f }; bars.Add(top); for (int i = 0; i < 4; i++) bongs.Add(new Bong { at = V(-.525f + .7f * i, 0, 4.725f), top = 2.45f, r = i is 1 or 2 ? .027f : .019f, bar = top });
        // 철봉 셋
        foreach (var (h, z) in new[] { (1.62f, -1.4f), (1.28f, -2.8f), (.96f, -4.2f) }) bars.Add(new Bar { a = V(-7, h, z), b = V(-7, h, z - 1.4f), r = .0165f });
        // 층층 정글짐. 일곱 칸 두 층, 다섯 칸 두 층, 세 칸 한 층, 꼭대기 한 칸. 바깥 반 폭 1.66, 1.18, .70, .22에 발 디디는 높이 .917, 1.817, 2.267, 2.717
        var c = V(10.4f, 0, 1.6f); Wi was = null; float y0 = 0; foreach (var (half, ys, hole) in new[] { (1.68f, new[] { .05f, .45f, .90f }, 1.20f), (1.20f, new[] { 1.35f, 1.80f }, .72f), (.72f, new[] { 2.25f }, .24f), (.24f, new[] { 2.70f }, 0f) })
        {
            float t = ys[ys.Length - 1]; was = new Wi { o = c + Vector3.up * (t + .017f), hx = half, hz = half, ax = .48f, az = .48f, hole = hole }; wis.Add(was);
            foreach (var n in new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left }) byeoks.Add(new Byeok { o = c + n * half + Vector3.up * y0, n = n, half = half - .10f, r = .0175f, ys = System.Array.ConvertAll(ys, q => q - y0), wi = was }); y0 = t;
        }
        if (root)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>()) { if (t.name == "dol") baengs.Add(new Baeng { dol = t, at = t.position }); if (t.name == "그네" && geunes.Count < 4) geunes.Add(new Geune { t = t, at = t.position }); }
        }
        lows.Add(new Low { at = V(.6f, 0, -4.6f), w = 3.7f, d = .20f, h = .387f, tire = true }); lows.Add(new Low { at = V(-2.2f, 0, 6.5f), w = 1.7f, d = .42f, h = .44f }); lows.Add(new Low { at = V(13.35f, 0, -1.2f), w = .42f, d = 1.7f, h = .44f }); foreach (float x in new[] { -6.1f, -4.9f }) lows.Add(new Low { at = V(x, 0, 2), w = .25f, d = 1.4f, h = .47f });
    }

    // 쇠봉 잡는 소리. 가늘수록 높음
    public static AudioClip Tong(int k) => Sfx.New("봉 통" + k, .34f, (t, r) => { float f = 330 * Mathf.Pow(2, k / 12f), s = 0; float[] q = { 1, 2.76f, 5.40f }; for (int i = 0; i < 3; i++) s += Mathf.Sin(6.2832f * f * q[i] * t) * Mathf.Exp(-t * (13 + 12 * i)) / (1 + i * 1.4f); return s * .24f + ((float)r.NextDouble() - .5f) * .8f * Mathf.Exp(-t * 95) + Mathf.Sin(6.2832f * 140 * t) * .34f * Mathf.Exp(-t * 48); });
    // 손바닥이 봉을 스침
    public static AudioClip Seuk => Sfx.New("봉 스윽", .30f, (t, r) => { sk += ((float)r.NextDouble() * 2 - 1 - sk) * .42f; return sk * .7f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .30f)); }); static float sk;
}
