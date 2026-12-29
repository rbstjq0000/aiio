using TMPro;
using UnityEngine;

// 이야기에서 어느 장면에나 쓰는 그림이랑 글꼴. Resources/Baeu/art.asset 하나. 만드는 건 Editor/BuildIyagi.cs
public class IyArt : ScriptableObject
{
    public Sprite bubble, key, tail; public TMP_FontAsset font; public Material plain, puff; public AudioClip step; public Texture2D[] ti, geo, yang, ban; public Font ttf; public Material cut, tape, sheet, card; public Mesh[] shapes; public Mesh gin, dyang; public string[] ginBone, dyangBone; public Texture2D[] ginMap, dyangMap, ice;      // ice는 얼음 속에서 내다볼 때. 0 서리, 1~3 금
    static IyArt one; public static IyArt One => one ? one : one = Resources.Load<IyArt>("Baeu/art");
}
