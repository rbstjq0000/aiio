using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 도감에 쓸 기록. 처음 얻거나 해 본 날이랑 여태 몇 번인지, 놀던 순간 사진. 저장 칸이랑 상관없이 하나로 쌓임. 보는 화면은 DogamPan
public static class Dogam
{
    public class Jul { public string gal, name, nal; public int n; }
    static Dictionary<string, Jul> all; static string Fl => Path.Combine(Application.persistentDataPath, Iyagi.bot ? "시험도감.txt" : "도감.txt"); static string Sj(string n) => Path.Combine(Application.persistentDataPath, Iyagi.bot ? "시험도감" : "도감", n + ".jpg");
    public static bool Isseum { get { Load(); return all.Count > 0; } }
    static void Load() { if (all != null) return; all = new Dictionary<string, Jul>(); try { if (File.Exists(Fl)) foreach (var s in File.ReadAllLines(Fl)) { var q = s.Split('\t'); if (q.Length == 4 && int.TryParse(q[3], out int n)) all[q[0] + "\t" + q[1]] = new Jul { gal = q[0], name = q[1], nal = q[2], n = n }; } } catch (Exception e) { Debug.LogWarning("도감 못 읽음: " + e.Message); } }
    public static Jul Chatgi(string gal, string name) { Load(); return all.TryGetValue(gal + "\t" + name, out var j) ? j : null; }
    // 갈래: 물건, 스티커, 놀이, 장소, 사람. 놀이만 하기에서 한 것도 적음(날짜는 비워 두고, 이야기에서 처음 하면 그날로)
    public static void Jeok(string gal, string name)
    {
        var o = Iyagi.one; if (string.IsNullOrEmpty(name) || !o || o.Pyoji) return; Load(); var k = gal + "\t" + name; if (all.TryGetValue(k, out var j)) { bool nal = j.nal == "" && o.file != ""; if (nal) j.nal = o.file; if (gal is "장소" or "사람") { if (!nal) return; } else j.n++; } else all[k] = new Jul { gal = gal, name = name, nal = o.file, n = 1 };
        try { var s = new List<string>(); foreach (var q in all.Values) s.Add($"{q.gal}\t{q.name}\t{q.nal}\t{q.n}"); File.WriteAllLines(Fl, s); } catch (Exception e) { Debug.LogWarning("도감 못 적음: " + e.Message); }
    }

    // ── 놀이 ── 적고, 노는 동안 몇 번 찍어서 맨 나중 것을 남김. dol이 꺼지면 다 논 것. sai초 안에 또 부르면 같은 판으로 봄
    static int beon; static readonly Dictionary<string, float> eonje = new Dictionary<string, float>(); static readonly float[] Ttae = { 3, 9, 20, 40, 75 };
    public static void Norida(string name, Func<bool> dol, float sai = 0)
    {
        var o = Iyagi.one; if (!o || o.Pyoji) return; if (sai > 0 && eonje.TryGetValue(name, out float t) && Real.Now - t < sai) return; eonje[name] = Real.Now; Jeok("놀이", name); o.StartCoroutine(Jjik_(name, dol));
    }
    static IEnumerator Jjik_(string name, Func<bool> dol)
    {
        int b = ++beon, k = 0; float t = 0; yield return null; while (k < Ttae.Length)
        {
            yield return null; if (b != beon || !dol()) yield break; if (Iyagi.one.ui.Black || Pad.mute) continue; t += Real.Dt; if (t < Ttae[k]) continue; k++; var x = Jeojang.Jjik(512, 320); if (x == null) continue;
            try { var f = Sj(name); Directory.CreateDirectory(Path.GetDirectoryName(f)); File.WriteAllBytes(f, x); } catch (Exception e) { Debug.LogWarning("도감 사진 못 남김: " + e.Message); }
        }
    }
    public static Texture2D Sajin(string name) { try { var f = Sj(name); if (!File.Exists(f)) return null; var t = new Texture2D(2, 2) { wrapMode = TextureWrapMode.Clamp }; t.LoadImage(File.ReadAllBytes(f)); return t; } catch { return null; } }

    // ── 도감에 실린 것 ── Resources/Malssi/도감.txt
    public class Han { public string jjok, key, name, eodi, geul; public Jul got; public bool Nolda => jjok.StartsWith("놀이"); }
    public static List<Han> Moa()
    {
        var o = new List<Han>(); var t = Resources.Load<TextAsset>("Malssi/도감"); if (!t) return o; foreach (var r in t.text.Replace("\r", "").Split('\n')) { if (r == "" || r[0] == '#') continue; var q = r.Split('\t'); if (q.Length < 5) continue; var h = new Han { jjok = q[0], key = q[1], name = q[2], eodi = q[3], geul = q[4] }; h.got = h.key.StartsWith("놀이:") ? Chatgi("놀이", h.key.Substring(3)) : Chatgi(h.Nolda ? "놀이" : h.jjok == "스티커" ? "스티커" : "물건", h.key); o.Add(h); }
        return o;
    }
}
