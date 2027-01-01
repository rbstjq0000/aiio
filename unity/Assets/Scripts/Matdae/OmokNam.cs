using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 공책 오목을 사람끼리, 그리고 연필로 직접 그리기. 누른 채 동그라미를 그리면 그린 그대로 종이에 남음. 칸에 안 맞는 줄은 낙서로 남고 저쪽 종이에도 보임
// 편지: 2 그은 줄(낙서), 3 뒀다, 4 몰래 하나 더, 5 시간 넘김, 6 두 번 뒀지(따지기), 7 따질 것 없음
public partial class Omok : IGugyeong
{
    readonly List<Vector2> geum = new List<Vector2>(); Vector2 geumAt; float geumT; static int Dwi(int i) => OmokRule.N * OmokRule.N - 1 - i; int NamI(int i) => nam.geoul ? Dwi(i) : i;
    static Vector2 Bok(Vector2 p) => p - Mid;

    // 누르고 있는 동안 한 줄. 떼면 어느 칸에 든 동그라미인지 봄. 안 맞으면 -1
    bool Geurigi(bool nul, out int i)
    {
        i = -1; if (nul) { if (geum.Count == 0) { geum.Add(cur); geumT = 0; Sfx.Play(ear, Ssak, .35f, 1.3f); } geumT += Time.deltaTime; Pencil(true, true); var p = geum[geum.Count - 1]; float d = (cur - p).magnitude; if (d > .0006f && geum.Count < 220) { ji.Line(p, cur, .00095f, Lead, .88f); geum.Add(cur); if (geum.Count % 7 == 0) Sfx.Play(ear, Ssak, Mathf.Clamp(.15f + d * 60, .15f, .5f), 1 + Mathf.Min(.5f, d * 60)); } return false; }
        if (geum.Count == 0) return false; Vector2 lo = geum[0], hi = lo; float len = 0; for (int k = 1; k < geum.Count; k++) { lo = Vector2.Min(lo, geum[k]); hi = Vector2.Max(hi, geum[k]); len += (geum[k] - geum[k - 1]).magnitude; } var c = (lo + hi) / 2; var s = hi - lo; i = Near_(c); float big = Mathf.Max(s.x, s.y), small = Mathf.Min(s.x, s.y); bool kok = len < .0025f, dong = len > .012f && big < .0150f && small > .0032f && (geum[0] - geum[geum.Count - 1]).magnitude < .0062f;
        if (!(kok || dong) || i < 0 || r.c[i] != 0 || (Of(i) - c).magnitude > .0068f) i = -1; dongO = dong; if (i < 0 && !kok) NamGeum(); return true;
    }
    bool dongO;
    void NamGeum() { if (nam != null) nam.Il(2, w => Jeomdeul(w)); }
    void Jeomdeul(System.IO.BinaryWriter w) { int st = Mathf.Max(1, geum.Count / 48 + 1), n = (geum.Count + st - 1) / st; w.Write((byte)n); for (int k = 0; k < geum.Count; k += st) nam.Jeom(w, Bok(geum[k])); }
    List<Vector2> Jeomdeul(System.IO.BinaryReader q) { var l = new List<Vector2>(); for (int n = q.ReadByte(); n > 0; n--) l.Add(Mid + nam.Jeom(q)); return l; }
    // 저쪽이 그은 줄을 따라 그림
    IEnumerator Ttara_(List<Vector2> l, float sec) { if (l.Count < 2) yield break; Sfx.Play(ear, Ssak, .5f, .95f); int k = 1; for (float t = 0; k < l.Count; t += Time.deltaTime) { int to = Mathf.Min(l.Count, 1 + Mathf.CeilToInt(t / sec * l.Count)); for (; k < to; k++) ji.Line(l[k - 1], l[k], .0011f, Red, .9f); Pen_(l[k - 1], 0); Pencil(true); yield return null; } }

    IEnumerator NamHis()
    {
        phase = "덕배 차례"; away = 0; him.Face(0); nam.bom = false; var at = new Vector2(.06f, .10f); float up = .012f; talk.Hint(); geum.Clear();
        while (true)
        {
            float dt = Time.deltaTime, k = 1 - Mathf.Exp(-dt * 18); if (nam.bom) { at = Vector2.Lerp(at, Mid + nam.son, k); up = Mathf.Lerp(up, nam.a, k); } Pen_(at, Mathf.Max(.001f, up)); Geurigi(Held, out _); if (!Held) { geum.Clear(); Pencil(true); }
            if (nam.il.Count > 0)
            {
                var (j, q) = nam.il.Dequeue(); if (j == 2) yield return Ttara_(Jeomdeul(q), .25f); else if (j == 4) { int e = NamI(q.ReadByte()); extra = e; var o = Of(e); for (int n = 0; n < 9; n++) ji.Line(o + R2(.0030f), o + R2(.0030f), .0016f, Red, .9f); r.Put(e, 2); }
                else if (j == 6) { phase = "들킴"; yield return Busted(namMol); namMol = -1; swi = 0; phase = "덕배 차례"; }
                else if (j == 5) { namMol = -1; lastWay = "시간 넘김"; break; }
                else if (j == 3)
                {
                    int i = NamI(q.ReadByte()); bool d = q.ReadBoolean(); var l = Jeomdeul(q); if (r.c[i] != 0) { nam.eogeut++; Debug.Log("[이야기] 오목 어긋남 " + Name(i)); } if (d) { yield return Ttara_(l, .22f); r.Put(i, 2); } else yield return Blot(i); Sfx.Play(ear, Kkuk, .4f); lastWay = Name(i); namMol = -1; if (!r.Five(i)) break;
                    // 몰래 둔 것으로 다섯을 만들었으면 따질 틈을 줌
                    if (extra >= 0 && r.line.Contains(extra)) { bool jap = false; talk.Hint("R", "두 번 뒀지"); for (float t = 0; t < 3.5f && !jap; t += Time.deltaTime) { Pencil(true); jap = Pad.Sneak; yield return null; } talk.Hint(); nam.Il((byte)(jap ? 6 : 7)); if (jap) { Malhae(0, "두번뒀지", true); int e = extra; extra = -1; r.line.Clear(); yield return new WaitForSeconds(.8f); yield return Erase(e, 1); swi = 1; } } break;
                }
            }
            yield return null;
        }
        him.reachW = 0; Momjit.Nip(him, 0, false); Bed(false);
    }
    int namMol = -1, swi = -1; static Vector2 R2(float r) => Random.insideUnitCircle * r;      // namMol 내가 몰래 둔 것, swi 한 번 쉴 쪽
    // 내가 둔 것을 보냄. 몰래 둔 것이 든 다섯이면 저쪽이 따지나 기다림
    IEnumerator NamDun(int i, bool gurin) { nam.Il(3, w => { w.Write((byte)NamI(i)); w.Write(gurin); if (gurin) Jeomdeul(w); else w.Write((byte)0); }); if (!r.Five(i) || namMol < 0 || !r.line.Contains(namMol)) yield break; byte d = 7; for (float t = 0; t < 7; t += Time.deltaTime) { Pencil(true); if (nam.il.Count > 0) { byte j = nam.il.Peek().j; if (j is 6 or 7) { nam.il.Dequeue(); d = j; break; } if (j != 2) break; nam.il.Dequeue(); } yield return null; } if (d == 6) { r.line.Clear(); int e = namMol; namMol = -1; yield return Busted(e); swi = 0; } }

    public void Gwan(List<GwanJeom> l) { if (!page || !pencil) return; l.Add(new GwanJeom { t = pencil, kind = 1, son = -1 }); l.Add(new GwanJeom { t = pen, kind = 2, son = -1 }); for (int i = 0; i < r.c.Length; i++) if (r.c[i] != 0) { var t = Dol(i); l.Add(new GwanJeom { t = t, kind = 2 + r.c[i], son = -1 }); } }
    readonly Dictionary<int, Transform> dolT = new Dictionary<int, Transform>(); Transform Dol(int i) { if (dolT.TryGetValue(i, out var t) && t) return t; t = new GameObject("오목 자리").transform; t.SetParent(stage, false); t.localPosition = At(Of(i), .0008f); return dolT[i] = t; }
    public GameObject GwanMal(int k) { if (k < 3) return Instantiate((k == 1 ? pencil : pen).gameObject); var o = new GameObject("오목 돌"); var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Destroy(g.GetComponent<Collider>()); g.transform.SetParent(o.transform, false); g.transform.localScale = new Vector3(.009f, .0002f, .009f); g.GetComponent<Renderer>().sharedMaterial = k == 3 ? leadMat : redMat; return o; }
    public void GwanMat(GameObject g, Vector2 mo) { } public int GwanSu(int w) => score[w]; public float GwanBan => .9f;
}
