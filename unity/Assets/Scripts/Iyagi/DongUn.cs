#if EOL
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 동네의 학교 운동장. 바깥 한 맵(Maeul)에 붙어 있고(Editor/HapHakgyo.cs) 트랙 안에 골대 둘만 여기서 세움. 멀티에서 운동회는 뺌(2027-01-01 사용자)
public partial class Iyagi
{
    void ChChiugi() { gol.Clear(); chKk.Clear(); mol = null; chHint = ""; chSik = 0; }
    void UnJunbi() { ChGoldae(UnGeot.Ja + Vector3.left * 12.6f, Vector3.right); ChGoldae(UnGeot.Ja + Vector3.right * 12.6f, Vector3.left); Physics.SyncTransforms(); Gil.Forget(); }      // 0번이 서쪽(청군 골대)
}
#endif
