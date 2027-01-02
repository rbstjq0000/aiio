using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 딱지를 딴 컴퓨터 사람이랑 칠 때. 둘 다 제 화면에서는 왼쪽에 앉음. 들어온 쪽(geoul)은 판이 좌우로 뒤집혀 보이고 규칙은 씨앗이 같아서 똑같이 굴러감
// 오가는 것은 손이 어디 있나(1)랑 한 일(2 번쩍, 3 도로 내림, 4 내려침, 5 그만 먹기, 6 바닥 쳐서 놀래킴, 9 나감). 자리는 늘 방장 쪽 좌우로 적어 보냄
public partial class Ddak : IGugyeong
{
    // ── 옆에서 구경하는 사람한테 보일 것 ──
    public void Gwan(List<GwanJeom> l) { if (rubber) { foreach (var c in card.Values) if (c && c.gameObject.activeSelf) l.Add(Jeom_(c, (sbyte)(c.transform.parent == stage ? -1 : c.transform.parent == me.folk.palm ? 0 : 1))); return; } if (!saeng) return; foreach (var q in jang) if (q.Value && q.Value.gameObject.activeSelf) l.Add(Jeom_(q.Value, -1)); foreach (var s in sa) if (s != null && s.t && s.t.gameObject.activeSelf) l.Add(Jeom_(s.t, (sbyte)(s.t.transform.parent == stage ? -1 : s.w))); }
    static GwanJeom Jeom_(Ttakji t, sbyte son) => new GwanJeom { t = t.transform, son = son, mo = t.Mo, kind = t.card.paper | t.card.stuff << 4 | t.card.flat << 8 | t.card.hue << 12 | (t.card.wet ? 1 << 20 : 0) };
    public GameObject GwanMal(int k) { var t = Ttakji.Make(this, new Card(k & 15, k >> 4 & 15, k >> 8 & 15, (k >> 20 & 1) > 0) { hue = k >> 12 & 15 }, shapes[k & 15], cardMat); t.transform.SetParent(stage, false); return t.gameObject; }
    public void GwanMat(GameObject g, Vector2 mo) => g.GetComponent<Ttakji>().Mo_(mo); public int GwanSu(int w) => rubber ? rule == null ? 0 : rule.hand[w].Count : ssu == null ? 0 : ssu.Meok(w); public float GwanBan => 1.35f;

    public static DdakNam nam;
    public class DdakNam
    {
        public class Il { public byte j; public Vector2 p; public float top, gak; public bool bal; public int beon, hap; }
        public int foe, ssi, sun, eogeut; public bool geoul, gatda, nagam; public Vector2 son; public readonly Queue<Il> il = new Queue<Il>(); public bool nollam; float t;
        Vector2 D(Vector2 v) => geoul ? new Vector2(-v.x, v.y) : v;
        public void Bada(BinaryReader r)
        {
            byte j = r.ReadByte(); if (j == 9) { gatda = true; return; } if (j == 6) { nollam = true; return; } var p = D(new Vector2(r.ReadSingle(), r.ReadSingle())); if (j == 1) { son = p; return; } il.Enqueue(new Il { j = j, p = p, top = r.ReadSingle(), beon = r.ReadInt32(), hap = r.ReadInt32(), gak = r.ReadSingle() * (geoul ? -1 : 1), bal = r.ReadBoolean() });
        }
        public void Son(Vector2 p, float dt) { if ((t -= dt) > 0) return; t = 1 / 25f; Jeonseon.Bonae(60, w => { var v = D(p); w.Write((byte)1); w.Write(v.x); w.Write(v.y); }, foe); }
        public void Han(byte j, Vector2 p, float top, int beon, int hap, float gak, bool bal) => Jeonseon.Bonae(60, w => { var v = D(p); w.Write(j); w.Write(v.x); w.Write(v.y); w.Write(top); w.Write(beon); w.Write(hap); w.Write(gak * (geoul ? -1 : 1)); w.Write(bal); }, foe);
        public void Nolla() => Jeonseon.Bonae(60, w => w.Write((byte)6), foe);
    }
    // 저쪽 손. 보낸 차례대로만 하고, 아직 딱지가 날고 있으면 기다림
    DdakNam.Il namIl; Vector2 namV;
    void NamGoreum(Sa s, float dt, out Vector2 v, out bool nul) { nul = false; var q = nam.il.Count > 0 ? nam.il.Peek() : null; var to = q != null ? q.p : nam.son; if (nam.son == Vector2.zero && q == null) to = s.h; v = Vector2.ClampMagnitude((to - s.h) * 16, 6); if (q == null || nal.Exists(x => x.mak) || (q.p - s.h).magnitude > .02f) return; nam.il.Dequeue(); if (q.beon != ssu.chim || q.hap != Hap_()) { nam.eogeut++; Debug.Log($"[이야기] 딱지 어긋남 {q.beon}/{ssu.chim} {q.hap}/{Hap_()}"); } s.h = q.p; v = Vector2.zero; nul = q.j is 2 or 5; nam.son = q.p; }
    // 치켜든 다음. 내려쳤으면 맞은 자리랑 빠르기를 그대로 씀
    void NamDeul(Sa s, out bool nul) { nul = true; if (s.ssak) return; if (nam.il.Count == 0) { s.h = Vector2.Lerp(s.h, nam.son, .3f); return; } var q = nam.il.Peek(); if (q.j == 3) { nam.il.Dequeue(); nul = false; return; } if (q.j != 4 || s.up < .8f) return; nam.il.Dequeue(); s.hit = q.p; s.top = q.top; if (q.bal) Kkeok_(s, 0, true, 0); s.dae = q.bal; s.gak = q.gak; s.ssak = true; if (s.kko) { s.kko.Clear(); s.kko.emitting = true; } Sfx.Play(s.m.Ear, "whoosh", .46f, 1.1f); }
    int Hap_() { int a = ssu.turn == 0 ? 0 : 1, n = 0; foreach (var j in ssu.Badak) n += (int)(Mathf.Round(Mathf.Abs(j.p.x) * 1000) + Mathf.Round(j.p.y * 1000) * 7) + j.c.paper * 31; return n * 4 + ssu.Meok(a) * 2 + ssu.Meok(1 - a); }
    // 저쪽이 바닥을 쳐서 내가 놀람
    float namDeul; void NamNolla(Sa s) { if (!nam.nollam) return; nam.nollam = false; sa[1].tak = 0; if (s.mode != Deul || s.ssak || s.nol > 0) return; s.nol = 1; float k = (1 - Mathf.InverseLerp(.18f, .60f, namDeul)) * Mathf.Pow(.55f, nolP); if (k < .14f) { Nat(s, "heh", .7f); return; } nolP++; float b = Random.value * 6.283f; s.nolp = new Vector2(Mathf.Cos(b), Mathf.Sin(b) * .6f) * (.012f + .085f * k); Nat(s, "eo", .9f); }
}
