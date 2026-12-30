using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 말씨. 누가, 어떤 때, 무슨 놀이에서 하는 말인지로 찾음(2026-12-30 사용자: 애들마다 하는 짓, 말, 말투를 다 다르게)
// 글은 Resources/Malssi/<이름>.txt(그 애가 늘 하는 말. "== 때")랑 Resources/Malssi/놀이/<클래스>.txt(그 놀이에서만 하는 말. "== 때 이름"). 한 줄에 하나, #은 적어 두는 말
// 둘을 합쳐서 한 지 제일 오래된 말을 고름. 맞는 말이 없으면 빈 글을 돌려주고 그러면 말을 안 함. 아무나 해도 되는 말은 안 둠. 때 이름이랑 성격표는 docs/말투.md
public static class Malssi
{
    static readonly Dictionary<string, Dictionary<string, List<string>>> box = new Dictionary<string, Dictionary<string, List<string>>>();
    // 시험할 때(-geurim 폴더)는 새로 안 뽑아도 폴더 글을 바로 읽음
    public static string Geul(string n) { var d = Geurim.Dir; if (d != null) { var f = d + "/Malssi/" + n + ".txt"; if (File.Exists(f)) return File.ReadAllText(f); } var t = Resources.Load<TextAsset>("Malssi/" + n); return t ? t.text : ""; }
    static Dictionary<string, List<string>> Pa(string n)
    {
        if (box.TryGetValue(n, out var d)) return d; box[n] = d = new Dictionary<string, List<string>>(); List<string> l = null;
        foreach (var r in Geul(n).Split('\n')) { var s = r.Trim('\r', ' ', '\t', '\ufeff'); if (s == "" || s[0] == '#') continue; if (s.StartsWith("==")) { s = s.Substring(2).Trim(); if (!d.TryGetValue(s, out l)) d[s] = l = new List<string>(); } else l?.Add(s); } return d;
    }
    public static string[] All(string who, string when, string nori = null) { var l = new List<string>(); if (nori != null && Pa("놀이/" + nori).TryGetValue(when + " " + who, out var a)) l.AddRange(a); if (Pa(who).TryGetValue(when, out var b)) l.AddRange(b); return l.ToArray(); }
    public static string Get(string who, string when, string nori = null) { var l = All(who, when, nori); return l.Length == 0 ? "" : Duel.Fresh(l); }
    // 글 속의 {}는 이름, {야}는 부르는 이름(덕배야, 덕순아), {이}는 뒤에 토씨가 붙는 이름(덕배, 덕순이)
    static bool Bat(string n) { char c = n.Length > 0 ? n[n.Length - 1] : 'a'; return c >= 0xAC00 && c <= 0xD7A3 && (c - 0xAC00) % 28 != 0; }
    public static string I(string n) => Bat(n) ? n + "이" : n; public static string Ya(string n) => n + (Bat(n) ? "아" : "야");
    public static string Neo(string s, string n) => string.IsNullOrEmpty(s) || s.IndexOf('{') < 0 ? s : n == null ? "" : s.Replace("{}", n).Replace("{야}", Ya(n)).Replace("{이}", I(n));
    public static bool Itda(string who, string when, string nori = null) => All(who, when, nori).Length > 0;
}
