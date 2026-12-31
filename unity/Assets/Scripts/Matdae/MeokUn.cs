using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 운동회 날 돗자리에서 산 장난감. 삑 부는 손나팔이랑, 불었다 놓으면 삐익 우는 닭털 풍선. 주머니에서 꺼내 놂
public partial class Meok
{
    static float Reed(float f, float t) { float y = 0; for (int h = 1; h < 15; h++) { float q = f * h, a = Mathf.Exp(-Mathf.Pow((q - 1150) / 620, 2)) + .55f * Mathf.Exp(-Mathf.Pow((q - 420) / 300, 2)) + .22f * Mathf.Exp(-Mathf.Pow((q - 2700) / 700, 2)); y += Mathf.Sin(6.2832f * q * t + h * .4f) * a; } return y; }
    static AudioClip Ppu => Clip("손나팔 뿌", 1, (x, r) => Reed(392, x) * .30f + Nz(r) * .03f); static AudioClip Ppik => Clip("닭털 삐익", 1, (x, r) => (Mathf.Sin(6.2832f * 880 * x + .9f * Mathf.Sin(6.2832f * 31 * x)) * .34f + Mathf.Sin(6.2832f * 1760 * x) * .13f + Mathf.Sin(6.2832f * 2640 * x) * .07f) + Nz(r) * .07f); static AudioClip Hu => Clip("풍선 불기", 1, (x, r) => { hu += (Nz(r) - hu) * .16f; return hu * .8f; }); static float hu;
    AudioSource horn; void Horn(AudioClip c, float v, float p) { if (!horn) { horn = gameObject.AddComponent<AudioSource>(); horn.loop = true; horn.playOnAwake = false; horn.spatialBlend = 0; } if (horn.clip != c) { horn.clip = c; horn.volume = 0; } if (v > 0 && !horn.isPlaying) horn.Play(); horn.volume = Mathf.MoveTowards(horn.volume, v, dt * 6); horn.pitch = p; if (v <= 0 && horn.volume <= 0 && horn.isPlaying) horn.Stop(); }

    // 손나팔이랑 닭털 풍선은 모델이 +z로 뻗어 있어서 빈 틀에 돌려 끼움
    // ── 손나팔 ── 누르는 동안 뿌. 마우스를 올리면 높은 소리. 운동회 날 삼삼칠로 불면 응원석이 따라 함
    IEnumerator Nanal()
    {
        step = "나팔"; t.cam.snug = 2.0f; var h = Prop((Mesh)null, null); Old("horn" + "ABC"[Purse.Won / 100 % 3], h).localRotation = Quaternion.Euler(0, 180, 0); var rest = new Vector3(.115f, .800f, .235f); var q0 = Quaternion.Euler(-24, 200, 0); yield return Out(h, rest, q0, Vector3.zero); used = false; Free(); t.talk.Hint("왼쪽 단추", "불기", "마우스 위아래", "높낮이", "G", "넣기");
        float x = 0, up = .35f, on = 0, quiet = 9, blow = 0; int puffs = 0, group = 0, noisy = 0; var beat = new List<int>(); int plan = 0; var three = new[] { .22f, .16f, .22f, .16f, .22f, .52f, .22f, .16f, .22f, .16f, .22f, .52f, .22f, .16f, .22f, .16f, .22f, .16f, .22f, .16f, .22f, .16f, .22f, .16f, .22f, .9f }; float next = .6f; bool auto = false;
        while (true)
        {
            yield return null; x += dt; up = Mathf.Clamp(up + Pad.Stroke().y * 2.4f, 0, 1); if (robot && (next -= dt) < 0) { if (plan >= three.Length) { if (plan > three.Length + 1) break; plan++; next = 1; auto = false; } else { auto = !auto; next = three[plan++]; } } bool puff = robot ? auto : x > .2f && Pad.Hit && !Pad.Dash; if (!robot && Pad.Bag) break;
            if (puff && on <= 0) { puffs++; if (quiet > .40f) { if (group > 0) beat.Add(group); group = 0; } group++; quiet = 0; Snd("jjeok", .10f, 1.8f); if (group == 7 && beat.Count > 1 && beat[beat.Count - 1] == 3 && beat[beat.Count - 2] == 3) { beat.Clear(); StartCoroutine(Yell()); } else if (Gwanjung.one) Gwanjung.one.clap[0] = 1; } on = puff ? on + dt : 0; if (!puff) quiet += dt; if (quiet > 1.4f && group > 0) { group = 0; beat.Clear(); if (Gwanjung.one) Gwanjung.one.clap[0] = 0; }
            blow = Mathf.MoveTowards(blow, puff ? 1 : 0, dt * 14); N.blow = blow * .75f; var lip = Lip + new Vector3(0, -.004f, .012f); float tilt = -8 - 34 * up; Set(h, Vector3.Lerp(rest, lip, E(blow > 0 || quiet < .5f ? Mathf.Min(1, blow + .55f) : 0)), Quaternion.Slerp(q0, Quaternion.Euler(-tilt, 180, 0) * Quaternion.Euler(0, 0, Mathf.Sin(x * 60) * 2 * blow), Mathf.Min(1, blow + (quiet < .5f ? .55f : 0)))); R(In(h, .004f, -.014f, -.075f)); b.lean = Mathf.Lerp(b.lean, -5 * blow * up, dt * 9);
            Horn(Ppu, puff ? .42f : 0, Mathf.Lerp(.78f, 1.42f, up) * (1 + .012f * Mathf.Sin(x * 38)) * Mathf.Lerp(.86f, 1, Mathf.Clamp01(on * 14))); if (on > 2.2f) { on = -.8f; N.blow = 0; t.MeHan("아, 볼따구 아파."); Horn(Ppu, 0, .8f); x = -.5f; }
            if (puff && on < dt * 1.5f && puffs % 5 == 4) { noisy++; var near = Folks(t.transform.position, 3.2f, false); if (near.Count > 0) { var a = near[Random.Range(0, near.Count)]; a.Kick(12, -60); if (noisy < 3) Ae(a, "나팔"); else Ae(a, "나팔그만"); } }
        }
        N.blow = 0; b.lean = 0; for (float k = 0; k < .15f; k += dt) { Horn(Ppu, 0, 1); yield return null; } if (Gwanjung.one) Gwanjung.one.clap[0] = 0; yield return Away(h); if (horn) horn.Stop();
    }
    IEnumerator Yell() { var g = Gwanjung.one; if (g) { yield return new WaitForSeconds(.25f); g.clap[0] = 0; g.Up(0, 1, 2.6f); t.MeHan("야, 저기서 다 따라 하잖아!"); yield return new WaitForSeconds(1.2f); g.Up(1, .7f, 1.6f); } else { yield return new WaitForSeconds(.3f); var near = Folks(t.transform.position, 7, false); foreach (var a in near) a.Face(2); if (near.Count > 0) Ae(near[0], "삼삼칠"); yield return new WaitForSeconds(1.4f); foreach (var a in near) a.Face(0); } }

    // ── 닭털 풍선 ── 누르고 있으면 불림. 크게 불수록 오래 우는데, 너무 불면 터짐. 놓으면 바람이 빠지면서 삐이익
    IEnumerator Dakteol()
    {
        step = "풍선"; t.cam.snug = 1.9f; var f = Prop((Mesh)null, null); Old("fbal", f).localPosition = new Vector3(0, 0, -.054f); var tail = new GameObject("풍선 자리").transform; tail.SetParent(f, false); tail.localPosition = new Vector3(0, 0, -.054f); tail.localRotation = Quaternion.Euler(0, 180, 0); made.Add(tail.gameObject); var limp = Old("limp", tail); var ball = Old("blow", tail); var skin = new Material(ball.GetComponent<Renderer>().sharedMaterial); ball.GetComponent<Renderer>().sharedMaterial = skin; float s = 0; var rest = new Vector3(.055f, .800f, .245f); var q0 = Quaternion.Euler(-10, 172, 0);
        void Look(float shake = 0) { bool flat = s < .10f; limp.gameObject.SetActive(flat); ball.gameObject.SetActive(!flat); float d = .155f * Mathf.Pow(Mathf.Max(.02f, s), .55f); ball.localScale = new Vector3(d, d, d * (.86f + .14f * Mathf.Clamp01(1.3f - s))) * (1 + shake * .03f * Mathf.Sin(Time.time * 70)); limp.localRotation = Quaternion.Euler(shake * 24 * Mathf.Sin(Time.time * 50), 0, 0); skin.SetColor("_BaseColor", Color.Lerp(Color.white, new Color(1.25f, 1.12f, 1.12f), Mathf.Clamp01(s))); } Look();
        yield return Out(f, rest, q0, Vector3.zero); used = false; Free(); void H() => t.talk.Hint("왼쪽 단추 꾹", "불기", "오른쪽 단추", "놓기", "G", "넣기"); H(); float x = 0, blow = 0, breath = 0, limit = Rn(1.08f, 1.32f); int n = 0; bool warned = false;
        while (true)
        {
            yield return null; x += dt; bool on = robot ? x > .4f && s < (n == 1 ? 3 : .55f + .3f * n) : x > .15f && Pad.Hit && !Pad.Dash; if (robot ? n >= 3 : Pad.Bag) break; if (on) { breath += dt; if (breath > 1.05f) { on = false; if (breath > 1.30f) breath = 0; } } else breath = 0; blow = Mathf.MoveTowards(blow, on ? 1 : 0, dt * 10); N.blow = blow * .95f; Horn(Hu, on ? .30f : 0, 1.2f - .4f * s); if (on && blow > .7f) s += dt * .40f / (.7f + s * .8f);
            var lip = Lip + new Vector3(0, -.004f, .006f); bool up = blow > 0 || x < .2f || breath > 0; Set(f, Vector3.Lerp(f.localPosition, up ? lip : rest, 1 - Mathf.Exp(-14 * dt)), Quaternion.Slerp(f.localRotation, up ? Quaternion.Euler(6, 180, 0) : q0, 1 - Mathf.Exp(-12 * dt))); R(In(f, .010f, -.006f, -.030f)); L(In(f, -.012f, -.004f, -.046f)); Look(s > .9f ? (s - .9f) * 4 : 0); if (s > .92f && !warned) { warned = true; Snd("creak", .25f, 1.7f); t.MeHan("어, 이거 터지는 거 아니야?"); }
            if (s > limit)
            {
                Horn(Hu, 0, 1); N.blow = 0; Snd("pop", 1, .7f); Snd("boom", .35f, 1.7f); Ch.Spray(W(f.localPosition + new Vector3(0, 0, .16f)), Vector3.up * .3f, 1.1f, 16, .022f, .8f, new Color(.92f, .25f, .22f, 1), true); ball.gameObject.SetActive(false); limp.gameObject.SetActive(false); me.Kick(12, -160); me.Face(3); t.cam.roll = 1.2f; foreach (var a in Folks(t.transform.position, 4)) { a.Kick(1, .8f); a.Face(3); } yield return new WaitForSeconds(.12f); t.cam.roll = 0; Say("으악!", "아, 이백 원 주고 산 건데."); yield return new WaitForSeconds(1.1f); me.Face(0); foreach (var a in Folks(t.transform.position, 5, false)) a.Face(0); Purse.Give(28, -1); if (Near(5)) Ae(him, "풍선터짐"); yield return Stash(f, 0); if (horn) horn.Stop(); if (Purse.Have(28) <= 0) yield break; f = null; break;
            }
            if (s > .15f && (robot ? !on && blow <= 0 && x > 1.2f : Pad.Undo))
            {
                // 바람 빠지기. 마우스를 올리면 주둥이를 당겨서 더 높은 소리
                step = "삐익"; float s0 = s, tt = 0, pull = .3f; n++; Horn(Hu, 0, 1); N.blow = 0; var who = Folks(W(new Vector3(0, 0, .9f)), 1.1f, false); if (who.Count > 0) { who[0].Face(1); who[0].Kick(12, -80); Ae(who[0], "바람맞음"); } int said = 0; t.talk.Hint("마우스 위로", "주둥이 당기기"); while (s > .02f)
                {
                    yield return null; tt += dt; pull = Mathf.Clamp01(pull + Pad.Stroke().y * 2.6f); if (robot) pull = .5f + .5f * Mathf.Sin(tt * 3); s -= dt * Mathf.Lerp(.34f, .17f, pull) * (.55f + .6f * s); float wob = 1 + .05f * Mathf.Sin(tt * 23) + .035f * Mathf.Sin(tt * 57); Horn(Ppik, .34f * Mathf.Clamp01(s * 5), Mathf.Lerp(.62f, 1.5f, pull) * wob * Mathf.Lerp(.72f, 1, Mathf.Clamp01(s * 2))); Set(f, new Vector3(.02f + .006f * Mathf.Sin(tt * 61), .905f + .006f * Mathf.Sin(tt * 49), .27f), Quaternion.Euler(-16 + 5 * Mathf.Sin(tt * 37), 180 + 6 * Mathf.Sin(tt * 43), 0)); R(In(f, .012f, -.006f, -.030f)); L(In(f, -.010f, .004f, -.052f - .02f * pull)); Look(1); if (said == 0 && tt > 1.6f) { said = 1; if (Near(5)) Ae(him, "풍선소리"); }
                }
                s = 0; Look(); Snd("jjeok", .25f, .8f); if (s0 > .85f) Say($"{Mathf.RoundToInt(tt)}초나 갔다."); if (who.Count > 0) who[0].Face(0); for (float k = 0; k < .2f; k += dt) { Horn(Ppik, 0, .6f); yield return null; } step = "풍선"; x = 0; warned = false; limit = Rn(1.08f, 1.32f); H();
            }
        }
        N.blow = 0; if (f) { if (s > .1f) { Snd("pusi", .4f, 1.4f); for (; s > 0; s -= dt * 3) { Look(1); yield return null; } s = 0; Look(); } yield return Away(f); } if (horn) horn.Stop();
    }
}
