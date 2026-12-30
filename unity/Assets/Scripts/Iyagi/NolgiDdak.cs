using System.Collections;

// 「놀이만 하기」의 딱지치기. 슈퍼 앞에서 한 판
public partial class Iyagi { IEnumerator DdakN() { yield return Go("Super", -2.6f, 3.7f, 150); yield return Ddakji(); } }
