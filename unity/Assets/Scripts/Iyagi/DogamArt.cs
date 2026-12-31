using UnityEngine;

// 도감에 띄울 모델 가운데 장면 안에만 있던 것. Editor/BuildIyagi.cs가 채움
public class DogamArt : ScriptableObject
{
    public Mesh[] pop, top; public Mesh ddak; public Material popMat, topMat, ddakMat; static DogamArt one; public static DogamArt One => one ? one : one = Resources.Load<DogamArt>("Dogam/mul");
}
