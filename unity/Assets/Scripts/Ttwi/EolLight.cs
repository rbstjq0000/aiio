using UnityEngine;

// 얼음땡 놀이터의 해. 네 시 반쯤, 동쪽 상가 위로 비스듬히 들어옴. 다른 곳은 장면에 있던 빛 그대로
public static class EolLight
{
    static bool kept; static Quaternion turn; static Color sun, sky, mid, ground, haze; static float power, fog;
    public static void Set(bool on)
    {
        var s = RenderSettings.sun; if (!s) s = Object.FindAnyObjectByType<Light>(); if (!s) return;
        if (!kept) { kept = true; turn = s.transform.rotation; sun = s.color; power = s.intensity; sky = RenderSettings.ambientSkyColor; mid = RenderSettings.ambientEquatorColor; ground = RenderSettings.ambientGroundColor; haze = RenderSettings.fogColor; fog = RenderSettings.fogDensity; }
        s.transform.rotation = on ? Quaternion.LookRotation(-new Vector3(.70f, .54f, -.44f)) : turn; s.color = on ? new Color(1, .93f, .82f) : sun; s.intensity = on ? 2.55f : power;
        RenderSettings.ambientSkyColor = on ? new Color(.66f, .72f, .82f) : sky; RenderSettings.ambientEquatorColor = on ? new Color(.74f, .73f, .71f) : mid; RenderSettings.ambientGroundColor = on ? new Color(.44f, .40f, .34f) : ground; RenderSettings.fogColor = on ? new Color(.84f, .85f, .85f) : haze; RenderSettings.fogDensity = on ? .0042f : fog;
    }
}
