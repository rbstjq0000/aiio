// 만국기. 줄이 살살 흔들리고 깃발마다 따로 펄럭임
// uv1: x 줄에서 내려온 만큼(0~1), y 깃발마다 다른 수, z 줄이 처진 만큼(0~1). 법선은 깃발이 보는 쪽
Shader "Makcha/Manguk"
{
    Properties { [MainTexture] _BaseMap ("그림", 2D) = "white" {} _Tint ("빛깔", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST; half4 _Tint; CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float3 k : TEXCOORD1; };
        float3 Wind(float3 w, float3 n, float3 k, out float bend)
        {
            float t = _Time.y, gust = .62 + .38 * sin(t * .6 + w.x * .09 + w.z * .05); w.x += k.z * .16 * sin(t * 1.15 + w.z * .16 + w.x * .3) * gust; w.y += k.z * .09 * sin(t * 1.7 + w.z * .22 + w.x * .5);
            float a = .55 * gust + .30 * sin(t * (6.2 + k.y) + k.y * 17 - k.x * 2.4) + .16 * sin(t * (10.4 + k.y * 2) + k.y * 41 - k.x * 4); bend = a * k.x; w += n * bend * .17; w.y += k.x * bend * bend * .07; return w;
        }
        ENDHLSL
        Pass
        {
            Name "Paint" Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 uv : TEXCOORD2; };
            V vert(A i) { V o; float b; float3 n = TransformObjectToWorldNormal(i.n); o.w = Wind(TransformObjectToWorld(i.p.xyz), n, i.k, b); o.p = TransformWorldToHClip(o.w); o.n = normalize(n + float3(0, 1, 0) * b * .7); o.uv = float3(i.uv, ComputeFogFactor(o.p.z)); return o; }
            half4 frag(V i, bool front : SV_IsFrontFace) : SV_Target
            {
                half3 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).rgb * _Tint.rgb; Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); float3 n = normalize(i.n); half d = dot(n, l.direction); half lit = lerp(.62, 1, abs(d)) * lerp(.45, 1, l.shadowAttenuation);      // 얇은 천이라 뒤에서도 빛이 비침
                return half4(MixFog(c * (l.color * lit * .30 + SampleSH(float3(0, 1, 0)) * .55), i.uv.z), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster" Tags { "LightMode"="ShadowCaster" } Cull Off ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            float3 _LightDirection;
            float4 vert(A i) : SV_POSITION { float b; float3 n = TransformObjectToWorldNormal(i.n), w = Wind(TransformObjectToWorld(i.p.xyz), n, i.k, b); return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w, n, _LightDirection))); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly" Tags { "LightMode"="DepthOnly" } Cull Off ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(A i) : SV_POSITION { float b; return TransformWorldToHClip(Wind(TransformObjectToWorld(i.p.xyz), TransformObjectToWorldNormal(i.n), i.k, b)); }
            half frag(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; float b; float3 n = TransformObjectToWorldNormal(i.n); o.p = TransformWorldToHClip(Wind(TransformObjectToWorld(i.p.xyz), n, i.k, b)); o.n = n; return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
