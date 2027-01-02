using System.IO;
using UnityEditor;
using UnityEngine;

// 블렌더에서 뽑은 것 불러오는 규칙.
// 사람은 이름_C 밝은 색, 이름_S 그늘 색, 이름_F 얼굴, 이름_B 눈 감은 얼굴. 나머지는 이름_C 색, 이름_N 결, 이름_M은 빨강=쇠 초록=그늘 파랑=매끈함. 유니티는 매끈함을 투명 자리에서 읽어서 옮겨 줌
public class ArtImport : AssetPostprocessor
{
    bool Ours => assetPath.StartsWith("Assets/Art/") || assetPath.StartsWith("Assets/Resources/Nyam/") || assetPath.StartsWith("Assets/Resources/Uteum/") || assetPath.StartsWith("Assets/Resources/Eolgul/") || assetPath.StartsWith("Assets/Resources/Sibeom/");
    public override uint GetVersion() => 7;

    void OnPreprocessModel()
    {
        if (!Ours) return;
        var m = (ModelImporter)assetImporter;
        bool folk = IsFolk(assetPath);
        m.materialImportMode = ModelImporterMaterialImportMode.None;
        m.importCameras = m.importLights = m.importVisibility = m.importBlendShapes = false;
        m.importNormals = ModelImporterNormals.Import;
        m.importTangents = ModelImporterTangents.CalculateMikk;
        m.importAnimation = false;
        m.animationType = folk ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.None;
        m.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
        m.bakeAxisConversion = folk || Loose(assetPath);
        m.isReadable = Loose(assetPath) || assetPath.Contains("/jeom/") || assetPath.Contains("/byeong/") || assetPath.Contains("/dcar2/") || Chueok(assetPath);   // 딱지는 게임 안에서 종이를 휘어야 해서 꼭짓점을 읽음
        m.meshCompression = ModelImporterMeshCompression.Off;
    }

    // 윗옷 자락 자리 적어 두기(Jarak). 벌써 들여온 사람은 ./shot.sh jarak - 로 다시
    void OnPostprocessModel(GameObject g) { if (Ours && IsFolk(assetPath)) Debug.Log("[자락]" + Jarak.Sew(g)); }

    // 벌써 들여온 것까지 줄이기. ./shot.sh slim -
    public static void Slim()
    {
        var l = new System.Collections.Generic.List<string>(); foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" })) { var p = AssetDatabase.GUIDToAssetPath(g); if (!Path.GetFileNameWithoutExtension(p).EndsWith("_M") || AssetImporter.GetAtPath(p) is not TextureImporter t) continue; if (t.GetPlatformTextureSettings("Standalone").maxTextureSize > 2048) l.Add(p); }
        AssetDatabase.StartAssetEditing(); try { foreach (var p in l) AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate); } finally { AssetDatabase.StopAssetEditing(); } AssetDatabase.SaveAssets(); Debug.Log("[Slim] " + l.Count); EditorApplication.Exit(0);
    }

    void OnPreprocessTexture()
    {
        if (!Ours) return;
        var t = (TextureImporter)assetImporter;
        var n = Path.GetFileNameWithoutExtension(assetPath);
        t.maxTextureSize = 4096; t.anisoLevel = 8; t.mipmapEnabled = true; t.streamingMipmaps = true;
        t.wrapMode = TextureWrapMode.Clamp;
        t.alphaSource = TextureImporterAlphaSource.None;
        if (n.EndsWith("_N")) t.textureType = TextureImporterType.NormalMap;
        else if (n.EndsWith("_M")) { t.sRGBTexture = false; t.alphaSource = TextureImporterAlphaSource.FromGrayScale; }
        bool face = assetPath.Contains("/Eolgul/") || assetPath.Contains("/Sibeom/") || n.EndsWith("_B") || n.StartsWith("pul_") || n.StartsWith("cham_") || n.Length > 3 && (n.EndsWith("_F") || n[n.Length - 3] == '_' && n[n.Length - 2] == 'F'); if (face) { t.alphaSource = TextureImporterAlphaSource.FromInput; t.alphaIsTransparency = true; }
        var p = t.GetPlatformTextureSettings("Standalone");
        p.overridden = true; p.maxTextureSize = n.EndsWith("_M") ? 2048 : 4096;      // 반들거림이랑 그늘은 반만 해도 눈에 안 띔. 다 크게 두면 뽑은 파일이 4기가를 넘어서 안 켜짐
        p.format = n.EndsWith("_N") ? TextureImporterFormat.BC5 : n.EndsWith("_C") || n.EndsWith("_S") ? TextureImporterFormat.DXT1 : face ? TextureImporterFormat.BC7 : TextureImporterFormat.DXT5;
        if (n.EndsWith("_ti_M")) { p.format = TextureImporterFormat.RGB24; t.mipmapEnabled = t.streamingMipmaps = false; t.anisoLevel = 1; if (n.StartsWith("boy") || n.StartsWith("deok")) p.maxTextureSize = 1024; }      // 옷본 자리는 줄이면 그림이 삐뚤어짐
        t.SetPlatformTextureSettings(p);
    }

    void OnPostprocessTexture(Texture2D tex)
    {
        if (!Ours || !Path.GetFileNameWithoutExtension(assetPath).EndsWith("_M")) return;
        for (int m = 0; m < tex.mipmapCount; m++)
        {
            var c = tex.GetPixels32(m);
            for (int i = 0; i < c.Length; i++) c[i].a = c[i].b;
            tex.SetPixels32(c, m);
        }
    }

    public static bool IsFolk(string path) => path.Contains("/boy/") || path.Contains("/boy_gin/") || path.Contains("/deok_yang/") || path.Contains("/lady/") || path.Contains("/deok/") || path.Contains("/hyun/") || path.Contains("/eun/") || path.Contains("/bora/") || path.Contains("/dong/") || path.Contains("/soon/") || path.Contains("/min/") || path.Contains("/yun/") || path.Contains("/chul/") || path.Contains("/jun/") || path.Contains("/ajeo") || path.Contains("/baekho/") || path.Contains("/jujak/") || path.Contains("/hyeonmu/") || path.Contains("/son/");
    internal static bool Chueok(string p) { foreach (var n in new[] { "chua", "chub", "chuc", "chud", "chue", "chuf", "chug", "nolx", "nolz", "gyox", "jorip", "gyo", "jipC", "nolA", "geune", "gyo_prop", "stand", "unP", "unQ", "geoQ", "jeonx", "danE", "geoT", "jipB", "unT", "unB", "jna", "jnb", "jnc", "rcx", "rbx", "dlx", "gnx" }) if (p.Contains($"/{n}/")) return true; return false; }      // 게임 안에서 떼어 내거나 비트는 것
    static bool Loose(string path) => path.Contains("/ddakji/") || path.Contains("/paeng/") || path.Contains("/yong/") || path.Contains("/gomu/") || path.Contains("/jiu/") || path.Contains("/baduk/") || path.Contains("/mini/") || path.Contains("/nolja/") || path.Contains("/dalja/") || path.Contains("/muk/") || path.Contains("/yoki/") || path.Contains("/cha/") || path.Contains("/bi/") || path.Contains("/jna/") || path.Contains("/jnb/") || path.Contains("/jnc/") || path.Contains("/rcx/") || path.Contains("/rbx/") || path.Contains("/dlx/");
}
