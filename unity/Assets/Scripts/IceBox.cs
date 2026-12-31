using System.Collections;
using UnityEngine;

// 아이스크림 통. 오른쪽 뚜껑을 젖히고 셋 중에 하나 골라 꺼냄
public class IceBox : Thing
{
    public Transform lid, stick; public Transform[] bars, pops; public ParticleSystem mist; public Light glow;
    static readonly string[] Names = { "눈꽃바", "수박얼음", "딸기구름" }, Taste = { "아, 이 시려.", "수박씨는 초콜릿이네.", "이거 딸기 치약 맛 나는데." };
    const float X = .282f, Top = .82f, Y = -.545f, Open = 74; int sel = 1, eaten; float open; Transform home; Vector3[] rest; Quaternion[] turn; float[] up = new float[3];

    void Awake() { Rest(); if (glow) glow.intensity = 0; stick.gameObject.SetActive(false); foreach (var p in pops) p.gameObject.SetActive(false); }
    void Rest() { if (rest != null) return; home = bars[0].parent; rest = System.Array.ConvertAll(bars, b => b.localPosition); turn = System.Array.ConvertAll(bars, b => b.localRotation); }

    public override Vector3 Mark => At(X, -.12f, 1.16f);
    public override float Far(Vector3 who) { var p = At(X, Y, 0); return Vector2.Distance(new Vector2(p.x, p.z), new Vector2(who.x, who.z)); }

    Vector3 Handle { get { float a = open * Open * Mathf.Deg2Rad, r = .53f; return At(X, .295f - r * Mathf.Cos(a) + .04f * Mathf.Sin(a), .852f + r * Mathf.Sin(a) + .04f * Mathf.Cos(a)); } }

    void Lid(float u) { open = u; lid.localRotation = Quaternion.Euler(-Open * u, 0, 0); if (glow) glow.intensity = .16f * u; }

    void Rim(Toucher t, float w, int from = 0) { for (int i = from; i < 2; i++) { var g = t.body.grip[i]; g.w = w; g.ext = .045f; g.spread = 1.2f; g.at = At(X + (i == 0 ? .17f : -.17f), -.315f, .862f); } }

    void Bars(float dt)
    {
        for (int i = 0; i < 3; i++) { up[i] = dt <= 0 ? (i == sel ? 1 : 0) : Mathf.Lerp(up[i], i == sel ? 1 : 0, 1 - Mathf.Exp(-14 * dt)); bars[i].localPosition = rest[i] + new Vector3(0, .062f, -.0f) * up[i]; bars[i].localRotation = Quaternion.Slerp(turn[i], Quaternion.Euler(34, 0, 0), up[i]); }
    }

    Pose Shot { get { var p = At(1.02f, -.86f, 1.80f); return new Pose(p, Quaternion.LookRotation(At(.27f, -.02f, .74f) - p)); } }

    public override IEnumerator Use(Toucher t)
    {
        if (t.Holding) { t.Me("하나 먹고 있는데."); yield break; }
        var b = t.body; Rest(); yield return t.Go(At(X, Y, 0), Yaw(0, 1)); t.cam.shot = Shot; t.cam.shotFov = 36; t.cam.shooting = true; t.Look(At(X, .0f, .75f));
        var g = b.grip[0]; g.ext = .05f; g.spread = .9f; g.roll = 0; Momjit.Crisp(b, 1);      // 손이 늦으면 뚜껑이 혼자 열림
        yield return Over(.32f, u => { g.at = Handle; g.w = Ease(u); b.lean = 12 * Ease(u); b.tiptoe = .35f * Ease(u); });
        Sfx.Play(t.ear, "seal", .8f); mist.Play();
        yield return Over(.62f, u =>
        {
            // 처음엔 고무가 붙어서 안 열리다가 확 젖혀짐. 손은 닿는 데까지만 밀고 뗌
            Lid(Mathf.Pow(Ease(u), 1.5f)); if (u < .5f) g.at = Handle; g.w = 1 - Ease(Mathf.Clamp01((u - .45f) / .4f)); b.tiptoe = .35f + .65f * Mathf.Sin(u * Mathf.PI);
        });
        Momjit.Crisp(b, 0); if (gift) t.Lady(false, "하나만 꺼내라.", "맨 밑에 게 제일 시원하다, 얘.", "휘젓지 마라. 다 녹는다."); else t.Lady(false, "하나만 꺼내라.", "맨 밑에 게 제일 시원하다, 얘.", "휘젓지 마라. 다 녹는다.", "이백 원이다, 얘. 이백 원."); float at = b.tiptoe;
        yield return Over(.26f, u => { Rim(t, Ease(u)); b.lean = Mathf.Lerp(12, 27, Ease(u)); b.tiptoe = Mathf.Lerp(at, .75f, Ease(u)); });
        t.talk.Hint("A D", "고르기", "E", "꺼내기", "Esc", "닫기"); float time = 0; bool took = false, moved = false, nag = false;
        while (true)
        {
            yield return null; time += Time.deltaTime; Bars(Time.deltaTime); Rim(t, 1); t.talk.Mark(bars[sel].position + Vector3.up * .07f, "E", Names[sel]); t.eye.position = Vector3.Lerp(t.eye.position, bars[sel].position, 1 - Mathf.Exp(-7 * Time.deltaTime));
            float m = Pad.Move.x; if (Mathf.Abs(m) < .4f) moved = false; else if (!moved) { moved = true; int s = Mathf.Clamp(sel + (m > 0 ? 1 : -1), 0, 2); if (s != sel) { sel = s; Sfx.Play(t.ear, "rustle", .25f, 1.5f); } }
            if (time > 6.5f && !nag) { nag = true; t.Lady(true, "문 열어 놓지 마라. 전기세 나간다.", "아직도 고르니.", "냉기 다 나간다, 얘."); }
            if (Pad.Use) { if (gift || Purse.Won >= Won_) { took = true; break; } Sfx.Play(t.ear, "tok", .4f, .8f); t.Me(Purse.Won == 0 ? "돈 없는데." : $"{Won_ - Purse.Won}원 모자라네."); time = 0; }
            if (Pad.Back || Pad.Move.y < -.6f) break;
        }
        t.talk.Hint(); mist.Stop();
        if (took)
        {
            var bar = bars[sel]; yield return Over(.24f, u => { Rim(t, 1, 1); g.w = 1; g.at = Vector3.Lerp(At(X + .17f, -.315f, .862f), bar.position + Vector3.up * .03f, Ease(u)); b.lean = Mathf.Lerp(27, 36, Ease(u)); b.tiptoe = Mathf.Lerp(.75f, 1, Ease(u)); });
            Sfx.Play(t.ear, "rustle", .5f); bar.SetParent(b.palm, true); var p0 = bar.localPosition; var q0 = bar.localRotation; var from = g.at;
            yield return Over(.40f, u => { float e = Ease(u); g.at = Vector3.Lerp(from, t.transform.TransformPoint(new Vector3(.10f, .86f, .24f)), e); bar.localPosition = Vector3.Lerp(p0, Vector3.zero, e); bar.localRotation = Quaternion.Slerp(q0, Quaternion.Euler(0, 0, 90), e); b.lean = Mathf.Lerp(36, 14, e); b.tiptoe = 1 - e; Rim(t, 1 - e, 1); });
        }
        // 뚜껑 닫기. 왼손이 끌어내림
        var h = b.grip[1]; h.ext = .05f; h.spread = .9f; h.at = At(X - .1f, -.05f, 1.15f); float l0 = b.lean, o0 = open;
        yield return Over(.20f, u => { h.w = Ease(u); if (!took) g.w = 1 - Ease(u); b.lean = Mathf.Lerp(l0, 20, Ease(u)); });
        yield return Over(.34f, u => { Lid(o0 * (1 - u * u)); h.at = open < .55f ? Handle + At(-.1f, 0, 0) - At(0, 0, 0) : h.at; b.lean = Mathf.Lerp(20, 12, u); });
        Sfx.Play(t.ear, "shut", .9f); yield return Over(.22f, u => { h.w = 1 - Ease(u); b.lean = 12 * (1 - Ease(u)); }); t.cam.shooting = false;
        if (!took) { for (float s = 0; s < .2f; s += Time.deltaTime) { int k = sel; sel = -1; Bars(Time.deltaTime); sel = k; yield return null; } Put(); yield break; }
        // 봉지 뜯기
        t.Unlook(); var me = bars[sel]; int which = sel; Sfx.Play(t.ear, "rustle", .9f); var c = t.transform;
        yield return Over(.5f, u => { g.at = c.TransformPoint(new Vector3(.06f, .84f, .23f + .012f * Mathf.Sin(u * 40))); h.w = Ease(Mathf.Clamp01(u * 4)) * (1 - Ease(Mathf.Clamp01(u * 4 - 3))); h.ext = .05f; h.at = c.TransformPoint(new Vector3(-.02f - .05f * u, .86f + .05f * u, .24f)); });
        Dogam.Jeok("물건", Names[which]); if (gift) gift = false; else { Purse.Money(-Won_); Sfx.Play(t.ear, "coin", .6f); } me.gameObject.SetActive(false); me.SetParent(home, false); Put(); eaten++;
        t.Take(stick, pops[which], Taste[which], () => { stick.SetParent(home, false); pops[which].SetParent(home, false); me.gameObject.SetActive(true); });
        if (eaten % 3 == 0) t.Lady(false, "그러다 배탈 난다, 얘.", "오늘 벌써 몇 개째니."); else if (Random.value < .5f) t.Lady(false, "막대기 버리지 마라. 하나 더 나올지 아니.", "흘리지 말고 먹어라, 얘.");
    }

    const int Won_ = 200; public static bool gift;      // 오락기 일 등 하면 할머니가 하나 그냥 줌
    void Put() { for (int i = 0; i < 3; i++) { bars[i].localPosition = rest[i]; bars[i].localRotation = turn[i]; up[i] = 0; } }

    public override bool Still(Toucher t, int k)
    {
        if (k > 1) return false; Rest(); var b = t.body;
        if (k == 0) { t.transform.SetPositionAndRotation(At(X, Y, 0), Quaternion.Euler(0, Yaw(0, 1), 0)); Lid(1); sel = 1; Bars(0); Rim(t, 1); b.lean = 27; b.tiptoe = .75f; t.Look(bars[1].position); t.cam.transform.SetPositionAndRotation(Shot.position, Shot.rotation); t.cam.GetComponent<Camera>().fieldOfView = 36; return true; }
        t.transform.SetPositionAndRotation(At(.95f, -.72f, 0), Quaternion.Euler(0, 10, 0)); t.Take(stick, pops[0], "", null); t.PoseHand(1, 1); return true;
    }
}
