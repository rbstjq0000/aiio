using UnityEngine;

// 지우개 판을 맡는 쪽. 남은 초를 세고, 컴퓨터 애들을 움직이고, 일이 나면 알림(nangi). 혼자 할 땐 내 컴퓨터에서, 동네에서는 모은 애 컴퓨터가 이것을 돌림
public class JiuJang
{
    public readonly JiuRule r; public readonly int n; public float nam, junbi = 1.6f; public int dan = -1, igin; public readonly JiuMeori[] meo; public System.Action<JiuRule.Il> nangi; public static float gil;      // dan -1 아직, 0 준비, 1 하는 중, 2 끝. gil은 시험에서 판 길이 못 박기. igin은 이긴 자리마다 한 자리씩
    public JiuJang(int n, uint ssi, JiuMeori[] meo = null, JiuRule ieo = null) { this.n = n; r = ieo ?? new JiuRule(ssi); this.meo = meo ?? new JiuMeori[n]; nam = gil > 0 ? gil : n == 2 ? 60 : n == 3 ? 75 : 90; }
    public void Sijak() { r.Nanum(n); dan = 0; Bonae(); }
    public bool Chigi(int s, Vector2 d, bool pok) => dan == 1 && r.Chigi(s, d, pok);
    public void Tick(float dt)
    {
        if (dan is < 0 or 2) return; r.Gada(dt); if (dan == 0) { if ((junbi -= dt) <= 0) dan = 1; Bonae(); return; }
        nam -= dt; for (int s = 0; s < n; s++) if (meo[s] is { } m && m.Haru(r, s, dt, out var d, out bool pok)) r.Chigi(s, d, pok); Bonae(); if (r.San > 1 && nam > 0) return; if (nam <= 0 && nam > -1.2f && r.ji.Exists(x => x.sang == 1 && x.ttwim)) return; Kkeutnam();      // 종 칠 때 떠 있던 것은 내려앉을 때까지
    }
    void Bonae() { foreach (var e in r.il) nangi?.Invoke(e); r.il.Clear(); }
    public void Kkeutnam() { dan = 2; int top = 1; for (int s = 0; s < n; s++) top = Mathf.Max(top, r.Myeot(s)); igin = 0; for (int s = 0; s < n; s++) if (r.Myeot(s) == top) igin |= 1 << s; }
    public void Chiwo() => r.Dispose();
}
