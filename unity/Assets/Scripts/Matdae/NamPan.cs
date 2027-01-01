using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 마주 보고 하는 놀이(Duel)를 딴 컴퓨터 사람이랑 할 때 오가는 것. 둘 다 제 화면에서는 늘 x가 모자란 쪽(왼쪽)에 앉음. 들어온 쪽(geoul)은 판을 반 바퀴 돌려서 봄
// 1은 손이 어디 있나(잃어버려도 되는 것), 9는 나감, 나머지는 한 일이라 온 차례대로 하나씩 꺼내 씀. 오가는 자리랑 각도는 늘 방장 쪽 것. 결과는 보낸 쪽이 셈한 대로 따름
public class NamPan
{
    public int foe, ssi, sun; public bool geoul, gatda, nagam; public int eogeut; public Vector2 son; public float a, b, jagi = 1 / 25f; public bool bom; public readonly Queue<(byte j, BinaryReader r)> il = new Queue<(byte, BinaryReader)>(); public readonly Queue<(float t, BinaryReader r)> heu = new Queue<(float, BinaryReader)>(); float t;      // sun은 0이면 내가 먼저
    public static Action<int, Action<BinaryWriter>> bonae;      // (누구한테, 쓸 것). 전선은 밖에서 걸어 줌
    public Vector2 D(Vector2 v) => geoul ? -v : v; public float G(float d) => geoul ? d + 180 : d;
    public void Bada(BinaryReader r) { byte j = r.ReadByte(); if (j == 9) { gatda = true; return; } if (j == 1) { son = D(new Vector2(r.ReadSingle(), r.ReadSingle())); a = r.ReadSingle(); b = r.ReadSingle(); bom = true; return; } if (j == 20) { heu.Enqueue((r.ReadSingle(), r)); return; } il.Enqueue((j, r)); }
    public void Son(Vector2 p, float a, float b, float dt) { if ((t -= dt) > 0) return; t = jagi; bonae?.Invoke(foe, w => { var v = D(p); w.Write((byte)1); w.Write(v.x); w.Write(v.y); w.Write(a); w.Write(b); }); }
    public void Il(byte j, Action<BinaryWriter> f = null) => bonae?.Invoke(foe, w => { w.Write(j); f?.Invoke(w); });
    public void Jeom(BinaryWriter w, Vector2 v) { v = D(v); w.Write(v.x); w.Write(v.y); } public Vector2 Jeom(BinaryReader r) => D(new Vector2(r.ReadSingle(), r.ReadSingle()));
    public void Gak(BinaryWriter w, float d) => w.Write(G(d)); public float Gak(BinaryReader r) => G(r.ReadSingle());
}
