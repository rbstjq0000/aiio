using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

// 그 애 연필 글씨. 구워 둔 글자표(blender/dogam.py)에서 한 글자씩 떼어 이어 붙임. 같은 글자도 세 벌이라 조금씩 다름
public class Sonssi : MaskableGraphic
{
    struct Ja { public Vector2 at; public float k, rot; public int kan; public Color32 c; }
    readonly List<Ja> ja = new List<Ja>(); static Texture2D tex; static Dictionary<char, (int i, float adv)> pyo; static float C, S; static int cols, beol, W, H;
    public override Texture mainTexture => tex ? tex : base.mainTexture;
    static void Ilgi() { if (pyo != null) return; pyo = new Dictionary<char, (int, float)>(); tex = Resources.Load<Texture2D>("Dogam/글자"); var t = Resources.Load<TextAsset>("Dogam/글자"); if (!t) return; var l = t.text.Replace("\r", "").Split('\n'); var q = l[0].Split(' '); C = int.Parse(q[0]); S = int.Parse(q[1]); cols = int.Parse(q[2]); beol = int.Parse(q[3]); W = int.Parse(q[4]); H = int.Parse(q[5]); for (int i = 1; i < l.Length; i++) if (l[i].Length > 1) pyo[l[i][0]] = (i - 1, float.Parse(l[i].Substring(1), CultureInfo.InvariantCulture)); }
    public static Sonssi New(Transform up) { Ilgi(); var g = new GameObject("손글씨").AddComponent<Sonssi>(); g.transform.SetParent(up, false); g.raycastTarget = false; g.rectTransform.sizeDelta = Vector2.zero; return g; }
    public void Biwo() { ja.Clear(); SetVerticesDirty(); }

    static float Adv(char c) => c == ' ' ? .36f : (pyo.TryGetValue(c, out var q) ? q.adv : .6f) * 1.12f; public static float Neolbi(string s, float size) { Ilgi(); float w = 0; foreach (var c in s) w += Adv(c); return w * size; }
    // at은 밑줄 자리. al은 0 왼쪽, .5 가운데, 1 오른쪽
    public void Sseo(string s, Vector2 at, float size, Color c, float al = 0, int ssi = -1)
    {
        float x = at.x - Neolbi(s, size) * al; int h = ssi >= 0 ? ssi : s.Length * 7 + (int)Mathf.Abs(at.y); float R(int n) { h = h * 1103515245 + 12345 + n; return ((h >> 16) & 1023) / 1023f; } foreach (var q in s) { if (q != ' ' && pyo.TryGetValue(q, out var p)) ja.Add(new Ja { at = new Vector2(x, at.y + (R(1) - .5f) * size * .07f), k = size / S * (.95f + .10f * R(2)), rot = (R(3) - .5f) * 7, kan = p.i * beol + (int)(R(4) * .999f * beol), c = c }); x += Adv(q) * size; }
        SetVerticesDirty();
    }
    // 폭에 맞춰 낱말째 줄을 바꿈. 몇 줄 썼는지 돌려줌
    public int Jul(string s, Vector2 at, float size, float w, float gap, Color c)
    {
        int n = 0; string l = ""; void Na() { if (l == "") return; Sseo(l, at + Vector2.down * gap * n, size, c); n++; l = ""; } foreach (var q in s.Split(' ')) { var t = l == "" ? q : l + " " + q; if (l != "" && Neolbi(t, size) > w) { Na(); l = q; } else l = t; } Na(); return n;
    }
    protected override void OnPopulateMesh(VertexHelper v)
    {
        v.Clear(); if (!tex) return; foreach (var j in ja)
        {
            float a = -.11f * C * j.k, b = a + C * j.k, y1 = .74f * C * j.k, y0 = y1 - C * j.k, co = Mathf.Cos(j.rot * Mathf.Deg2Rad), si = Mathf.Sin(j.rot * Mathf.Deg2Rad), u = j.kan % cols * C / W, t = 1 - j.kan / cols * C / H, du = C / W, dt = C / H; int o = v.currentVertCount; Vector3 P(float x, float y) => new Vector3(j.at.x + x * co - y * si, j.at.y + x * si + y * co); Color32 c = j.c * color; v.AddVert(P(a, y0), c, new Vector2(u, t - dt)); v.AddVert(P(a, y1), c, new Vector2(u, t)); v.AddVert(P(b, y1), c, new Vector2(u + du, t)); v.AddVert(P(b, y0), c, new Vector2(u + du, t - dt)); v.AddTriangle(o, o + 1, o + 2); v.AddTriangle(o, o + 2, o + 3);
        }
    }
}
