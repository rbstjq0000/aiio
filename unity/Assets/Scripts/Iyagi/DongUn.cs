#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네에서 가는 학교 운동장. 운동회 날 장면을 그대로 열고 운동회 물건이랑 구경꾼을 치운 다음 트랙 안에 골대 둘을 세움. 교문 옆 노점은 그대로 둠
public partial class Iyagi
{
    static readonly string[] UnChi = { "꾸밈", "응원석", "순서표" };
    static readonly string[] UnAe = { "eun", "dong", "min", "chul", "soon", "yun", "deok", "hyun", "bora", "jun" };
    void ChChiugi() { gol.Clear(); chKk.Clear(); mol = null; chHint = ""; chSik = 0; }
    void UnJunbi()
    {
        foreach (var n in UnChi) { var g = GameObject.Find(n); if (g) g.SetActive(false); } foreach (var q in every) if (q is Undong && q) q.gameObject.SetActive(false);
        var eo = GameObject.Find("어른들"); if (eo) foreach (Transform t in eo.transform) if (t.name is "ajeo7" or "ajeo8" or "lady" or "선생님") t.gameObject.SetActive(false);
        foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None)) if (f.transform.parent == null && f.transform != boy.transform && !f.GetComponent<NamMom>() && System.Array.IndexOf(UnAe, f.gameObject.name) >= 0) f.gameObject.SetActive(false);
        ChGoldae(new Vector3(-12.6f, Here_, 0), Vector3.right); ChGoldae(new Vector3(12.6f, Here_, 0), Vector3.left); Physics.SyncTransforms(); Gil.Forget();
    }
}
#endif
