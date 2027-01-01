using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 팽이를 사람끼리. 도는 셈은 방장이 하고 들어온 쪽은 받은 대로 그림(판은 반 바퀴 돌려서). 당기는 건 각자 제 손
// 편지: 3 고른 팽이, 4 자리 잡음, 5 쐈다(자리, 세기, 삐뚠 정도), 6 필살기, 20 판 모양(1초에 60번)
public partial class Paeng : IGugyeong
{
    int namPan, namEv; float namT; readonly Queue<float[]> jul = new Queue<float[]>(); bool namSson, namJun;
    bool Kkok => nam != null && nam.geoul;      // 받아서 그리는 쪽

    IEnumerator NamGidari(byte j, System.Action<BinaryReader> f) { while (true) { while (nam.il.Count == 0) yield return null; var (k, r) = nam.il.Dequeue(); if (k == j) { f?.Invoke(r); yield break; } if (k != 6) { nam.eogeut++; Debug.Log($"[이야기] 팽이 어긋남 {j}/{k}"); } } }
    IEnumerator NamGoreum() { nam.Il(3, w => w.Write((byte)top[0].kind)); talk.Hint(); yield return NamGidari(3, r => { top[1] = Paengi.Of(r.ReadByte() % 4); view[1].Set(top[1]); view[1].Still(); Snd("click", .4f, .9f); }); Marks(); }

    // 구호부터 쏠 때까지. 늦게 당기면 저절로 약하게 나감
    IEnumerator NamSsogi()
    {
        nam.Il(4); var ja = new Vector2(.06f, 0); namJun = false; nam.bom = false; while (!namJun) { ja = NamJa(ja); Aim(0, aim, 0); Aim(1, ja, 0); ring.Set(aim, .030f, new Color(1, 1, 1, .35f)); NamBom(); yield return null; }
        phase = "쏘기"; ring.Hide(); talk.Hint("마우스", "슛에 확 당기기"); cam.To(new Vector3(-.47f, .53f, 0), new Vector3(.02f, .205f, 0), 52, .5f, .08f); const float beat = .56f; float t = -4 * beat, hp = 0; int said = 0; bool fired = false; string[] cry = { "셋!", "둘!", "하나!", "고~", "슛!" }, loud = { "셋!", "두울!", "하나!", "고오오", "슛!" };
        while (true)
        {
            float dt = Time.deltaTime; t += dt; clock = t; int s = Mathf.Clamp((int)((t + 4 * beat) / beat) + 1, 0, 5); if (s > said) { said = s; hud.Big(cry[s - 1], s == 5 ? .6f : .36f, s == 5 ? Gold : Cream); Voice.Say(mouth1, loud[s - 1], .94f); Voice.Say(mouth0, loud[s - 1], 1.10f); Snd(s == 5 ? "ttakbig" : "tok", s == 5 ? .5f : .6f); cam.Shake(s == 5 ? .30f : .10f); me.Face(s == 5 ? 6 : 5); him.Face(s == 5 ? 6 : 5); }
            if (!fired) Pull(dt, t < -.05f, out _); else over = Mathf.MoveTowards(over, .35f, dt * 5); nam.Son(aim, line, 0, dt); NamBom(); ja = NamJa(ja); hp = Mathf.Lerp(hp, namSson ? 1 : nam.a, 1 - Mathf.Exp(-dt * 20)); Aim(0, aim, line + over); if (!namSson) Aim(1, ja, hp); me.Go(line > .10f ? Rip : Set_, line > .10f ? 7 : 3, .75f); if (hp > .1f) him.Go(Dang, 6, .9f);
            if (!fired && (free_ && (line >= 1 || rest > .22f && line >= Mathf.Clamp01((drag - Stiff) / Long) - .01f && line > .12f) || t > 1.5f)) { fired = true; if (line < .12f) { u_ = Ref * .2f; sum = 0; } Fire(Mathf.Max(line, .12f)); }
            if (fired || namSson) Run(dt); if (fired && namSson) break; yield return null;
        }
        talk.Hint();
    }
    Vector2 NamJa(Vector2 j) => nam.bom ? Vector2.Lerp(j, nam.son, 1 - Mathf.Exp(-Time.deltaTime * 14)) : j;
    // 온 것 꺼내기
    void NamBom()
    {
        while (nam.il.Count > 0) { var (j, r) = nam.il.Peek(); if (j == 4) { nam.il.Dequeue(); namJun = true; } else if (j == 5) { nam.il.Dequeue(); var at = nam.Jeom(r); float pw = r.ReadSingle(), sk = r.ReadSingle(); var way = nam.Jeom(r); power1 = pw; if (!namSson) { namSson = true; Shot(1, at, pw, sk, way); } } else if (j == 6) { nam.il.Dequeue(); if (!Kkok && rule.Pil(1)) Arm(1); } else break; }
    }
    void NamSsem(Vector2 at, float pw, float sk, Vector2 way) => nam.Il(5, w => { nam.Jeom(w, at); w.Write(pw); w.Write(sk); nam.Jeom(w, way); });

    // ── 판 모양 주고받기 ──
    void NamBonae()
    {
        if (Kkok || (namT -= Real.Dt) > 0 && !rule.Over || namKkeut) return; namT = 1 / 60f; namKkeut = rule.Over; nam.Il(20, w => { w.Write(rule.t); foreach (var s in rule.s) { w.Write(s.p.x); w.Write(s.p.y); w.Write(s.v.x); w.Write(s.v.y); w.Write(s.w); w.Write(s.lean); w.Write((byte)((s.live ? 1 : 0) | (s.gone ? 2 : 0) | (s.dead ? 4 : 0) | s.pil << 3)); } w.Write((sbyte)rule.loser); w.Write(rule.rang); int n = Mathf.Min(rule.evs.Count - namEv, 40); w.Write((byte)n); for (int i = 0; i < n; i++) { var e = rule.evs[namEv + i]; w.Write((byte)e.kind); w.Write((byte)e.who); w.Write(e.at.x); w.Write(e.at.y); w.Write(e.way.x); w.Write(e.way.y); w.Write(e.power); } namEv += n; });
    }
    bool namKkeut; float namGan;      // namGan 내 쪽에서 흐른 때
    // 들어온 쪽. 받은 것을 때에 맞춰 꺼내고 사이는 빠르기로 메움
    void NamBatgi(float dt)
    {
        namGan += dt; while (nam.heu.Count > 0) { float tt = nam.heu.Peek().t; if (tt > namGan + .001f && nam.heu.Count < 9) break; if (tt > namGan) namGan = tt; NamIlgi(nam.heu.Dequeue().r); if (land.Count > 0) break; }
        foreach (var s in rule.s) { if (s.top == null || !s.live) continue; s.p += s.v * dt * .9f; s.th += s.w * dt; s.pre += (7 + 22 * (1 - s.K) * (1 - s.K)) * dt; }
    }
    void NamIlgi(BinaryReader r)
    {
        for (int i = 0; i < 2; i++) { var s = rule.s[1 - i]; s.p = -new Vector2(r.ReadSingle(), r.ReadSingle()); s.v = -new Vector2(r.ReadSingle(), r.ReadSingle()); s.w = r.ReadSingle(); s.lean = r.ReadSingle(); int f = r.ReadByte(); s.live = (f & 1) > 0; s.gone = (f & 2) > 0; s.dead = (f & 4) > 0; s.pil = f >> 3; } int l = r.ReadSByte(); rule.loser = l < 0 ? -1 : 1 - l; rule.rang = r.ReadBoolean();
        for (int n = r.ReadByte(); n > 0; n--) { var e = new PaengRule.Ev { kind = (PaengRule.Kind)r.ReadByte(), who = 1 - r.ReadByte(), at = -new Vector2(r.ReadSingle(), r.ReadSingle()), way = -new Vector2(r.ReadSingle(), r.ReadSingle()), power = r.ReadSingle() }; if (e.kind == PaengRule.Kind.Hit) e.who = 0; rule.evs.Add(e); See_(e); evAt = rule.evs.Count; }
    }
    void NamSae() { namPan++; namEv = 0; namT = 0; namGan = 0; namKkeut = namSson = namJun = false; if (Kkok) { nam.heu.Clear(); rule.turn += Mathf.PI; } }

    public void Gwan(List<GwanJeom> l) { for (int w = 0; w < 2; w++) if (view[w] && view[w].gameObject.activeSelf) l.Add(new GwanJeom { t = view[w].transform, kind = top[w].kind, son = -1 }); for (int w = 0; w < 2; w++) if (gun[w] && gun[w].gameObject.activeSelf) l.Add(new GwanJeom { t = gun[w], kind = 10 + w, son = -1 }); }
    public GameObject GwanMal(int k) { if (k >= 10) { var g = Instantiate(gun[k - 10].gameObject); g.SetActive(true); return g; } var v = TopView.Make(this, stage, Paengi.Of(k)); v.name = "구경 팽이"; return v.gameObject; } public void GwanMat(GameObject g, Vector2 mo) { } public int GwanSu(int w) => score[w]; public float GwanBan => 1.0f;
}
