using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 문방구 앞 좌판. 상자 여덟 칸에서 골라 집고 동전을 그릇에 넣음. 산 건 주머니로 가고, G로 꺼내서 뜯음
public class Jeom : Jari
{
    class Ware { public int k; public Transform t; public Vector3 at; public Quaternion r; public float up; } readonly List<Ware> all = new List<Ware>(); Transform dish; public static int order = -1;
    static readonly Vector3[] Size = { new Vector3(.062f, .125f, .009f), new Vector3(.075f, .145f, .008f), new Vector3(.092f, .024f, .010f), new Vector3(.066f, .030f, .013f), new Vector3(.074f, .066f, .0145f), new Vector3(.056f, .080f, .0185f), new Vector3(.068f, .088f, .012f), new Vector3(.022f, .068f, .0115f) };
    
    void Awake()
    {
        Part("dae"); dish = Part("dish"); dish.localPosition = new Vector3(.488f, .396f, -.165f); var rnd = new System.Random(4); float R_(float a, float b) => a + (b - a) * (float)rnd.NextDouble();
        for (int k = 0; k < 8; k++) { int col = k % 4, row = k / 4; var s = Size[k]; var o = new Vector3(-.330f + col * .220f, .400f + (1 - row) * .030f, .125f - row * .215f); int nx = Mathf.Max(1, Mathf.FloorToInt(.194f / (s.x + .003f))); bool flat = s.y < .05f; float lean = flat ? -10 : k == 5 || k == 7 ? -16 : -24, dz = flat ? s.y + .004f : k == 5 || k == 7 ? .040f : .030f; int nz = flat ? 5 : Mathf.Max(2, Mathf.FloorToInt((.180f - s.y * .92f) / dz) + 1); if (flat) nz = Mathf.FloorToInt(.178f / dz); for (int x = 0; x < nx; x++) for (int z = nz - 1; z >= 0; z--) { var w = new Ware { k = k, t = Part("p" + k) }; float depth = flat ? .178f - s.y : .178f - s.y * .92f; float pz = -depth / 2 + (nz == 1 ? 0 : (depth * z / (nz - 1))); w.at = o + new Vector3((x - (nx - 1) / 2f) * (s.x + .003f) + R_(-.001f, .001f), .004f + Mathf.Sin(-lean * Mathf.Deg2Rad) * s.y * .5f * (flat ? .4f : 1), pz + R_(-.002f, .002f)); w.r = Quaternion.Euler(lean, R_(-3, 3), R_(-1.5f, 1.5f)); w.t.localPosition = w.at; w.t.localRotation = w.r; all.Add(w); } }
    }
    protected override Vector3 Feet => new Vector3(0, 0, -.46f); public override Vector3 Mark => W(0, .80f, 0); static string Num(int n) => n == 100 ? "백" : n == 200 ? "이백" : n == 300 ? "삼백" : "오백";
    public override IEnumerator Use(Toucher t)
    {
        this.t = t; if (t.Holding) { t.Me("먹던 거 들고 들어가면 혼나는데."); yield break; }
        yield return t.Go(W(Feet), transform.eulerAngles.y); Shot(new Vector3(.98f, 1.42f, -.66f), new Vector3(-.02f, .50f, -.10f), 42); Hud(true); step = "고르기"; Boss("어 왔냐.", "오늘은 뭐 사게.", "만지작거리지 말고 하나 골라라."); cur = new Vector2(0, -.02f); Ware hot = null; int bought = -1; float x = 0; int robotBuys = 0; void Hint() { if (bought >= 0) t.talk.Hint("왼쪽 단추", "사기", "G", "뜯기", "E", "그만"); else t.talk.Hint("마우스", "고르기", "왼쪽 단추", "사기", "E", "그만"); } Hint();
        while (true)
        {
            x += dt; if (Robot) { var w = all.Find(q => q.k == Mathf.Max(0, order) && q.t.gameObject.activeSelf); if (w != null) Glide(new Vector2(w.at.x, w.at.z)); } else Point(-.44f, .44f, -.22f, .22f);
            Ware b = null; float bd = .09f; foreach (var w in all) if (w.t.gameObject.activeSelf) { float m = new Vector2(w.at.x - cur.x, w.at.z - cur.y).magnitude - (w == hot ? .010f : 0); if (m < bd) { bd = m; b = w; } } if (b != hot) { hot = b; if (b != null) Snd("rustle", .10f, 1.7f); }
            foreach (var w in all) { w.up = Mathf.Lerp(w.up, w == hot ? 1 : 0, 1 - Mathf.Exp(-16 * dt)); w.t.localPosition = w.at + new Vector3(0, .030f, -.014f) * w.up; w.t.localRotation = Quaternion.Slerp(w.r, w.r * Quaternion.Euler(-14, 0, 0), w.up); }
            float reach = Mathf.InverseLerp(-.22f, .2f, cur.y); t.body.lean = Mathf.Lerp(t.body.lean, 26 + 16 * reach, dt * 6); Hand(0, W(cur.x + .02f, .475f + .03f * reach, cur.y - .035f), 14); Free(1); t.Look(W(cur.x, .42f, cur.y)); if (hot != null) t.talk.Mark(hot.t.position + Vector3.up * .085f, Num(Purse.Price[hot.k]) + " 원", Purse.Names[hot.k]);
            bool buy = hot != null && x > .5f && (Robot ? robotBuys < 1 && new Vector2(hot.at.x - cur.x, hot.at.z - cur.y).magnitude < .02f && x > 1.4f : Pad.Click); if (buy)
            {
                x = 0; int k = hot.k, price = Purse.Price[k]; if (Purse.Won < price) { Snd("tok", .4f, .8f); Boss(Purse.Won == 0 ? "돈 없으면 못 산다." : $"{price - Purse.Won}원 모자란다.", "외상 안 된다."); if (Purse.Won < 100) { yield return new WaitForSeconds(1.7f); Boss("빈 병 주워다 슈퍼 갖다주면 돈 준다."); } continue; }
                step = "사기"; robotBuys++; var it = hot; hot = null; Snd(k == 5 || k == 7 ? "tok" : "rustle", .6f, 1.1f); t.talk.Hint(); Vector3 a = it.t.position; var q = it.t.rotation; var hold = Me(.11f, .80f, .25f); yield return Over(.34f, u => { float e = Ease(u); it.t.SetPositionAndRotation(Vector3.Lerp(a, hold, e) + Vector3.up * .05f * Mathf.Sin(u * 3.1f), Quaternion.Slerp(q, t.transform.rotation * Quaternion.Euler(-20, 0, 0) * Quaternion.LookRotation(Vector3.up, Vector3.back), e)); it.t.localScale = Vector3.one * Mathf.Lerp(1, 1.3f, e); Hand(0, it.t.position, 40); t.body.lean = Mathf.Lerp(t.body.lean, 14, dt * 8); });
                Boss($"{Num(price)} 원."); t.Look(dish.position); yield return Coin(price, dish.position + Vector3.up * .012f); Purse.Give(k, 1); bought = k; last = $"{Purse.Names[k]} 삼. 남은 돈 {Purse.Won}원"; var p0 = it.t.position; Snd("rustle", .4f, .9f); yield return Over(.3f, u => { it.t.position = Vector3.Lerp(p0, Me(.17f, .58f, .06f), Ease(u)); it.t.localScale = Vector3.one * 1.3f * (1 - Mathf.Clamp01(u * 4 - 3)); Hand(0, it.t.position, 40); Free(1); }); it.t.gameObject.SetActive(false); t.StartCoroutine(Refill(it)); step = "고르기"; Hint(); cur = new Vector2(it.at.x, it.at.z); continue;
            }
            if (Pad.Use || Pad.Back || Robot && robotBuys > 0 && x > 1.2f) break; if (bought >= 0 && Pad.Bag) { Pocket.next = bought; break; } yield return null;
        }
        if (Robot && bought >= 0) Pocket.next = bought; foreach (var w in all) if (w.t.gameObject.activeSelf) { w.up = 0; w.t.localPosition = w.at; w.t.localRotation = w.r; } yield return Down();
    }
    // 아저씨가 나중에 다시 채움
    IEnumerator Refill(Ware w) { yield return new WaitForSeconds(25); if (!w.t) yield break; w.t.localScale = Vector3.one; w.t.localPosition = w.at; w.t.localRotation = w.r; w.up = 0; w.t.gameObject.SetActive(true); }
}
