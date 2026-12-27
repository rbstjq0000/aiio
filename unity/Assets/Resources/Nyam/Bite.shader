// 베어 문 음식. _Bites(물건 안 자리, 크기는 세상 미터)를 도려내고, 뚫린 데로 보이는 뒷면을 속살로 칠함
Shader "Makcha/Bite"
{
    Properties { [MainTexture] _BaseMap ("그림", 2D) = "white" {}  _BaseColor ("색", Color) = (1,1,1,1)  _In ("속살", Color) = (.95,.9,.8,1)  _Grain ("속살 결", Range(0,1)) = .5  _Gloss ("윤기", Range(0,1)) = .4 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); float3 _LightDirection; float4 _Bites[32]; float _Num;
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _BaseColor, _In; float _Grain, _Gloss;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
        struct O { float4 c : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float2 uv : TEXCOORD2; float3 o : TEXCOORD3; };
        float H1(float3 p) { p = frac(p * float3(.1031, .1030, .0973)); p += dot(p, p.yzx + 33.33); return frac((p.x + p.y) * p.z); }
        float Val(float3 p) { float3 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(lerp(H1(i), H1(i + float3(1,0,0)), f.x), lerp(H1(i + float3(0,1,0)), H1(i + float3(1,1,0)), f.x), f.y), lerp(lerp(H1(i + float3(0,0,1)), H1(i + float3(1,0,1)), f.x), lerp(H1(i + float3(0,1,1)), H1(i + float3(1,1,1)), f.x), f.y), f.z); }
        // 제일 가까운 이빨 자국까지. 음수면 먹힌 데
        float Far(float3 w) { float d = 1; [loop] for (int i = 0; i < (int)_Num; i++) { float3 q = TransformObjectToWorld(_Bites[i].xyz); d = min(d, distance(q, w) - _Bites[i].w); } return d + (Val(w * 900) - .5) * .0016; }
        O V(A i) { O o; o.w = TransformObjectToWorld(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv * _BaseMap_ST.xy + _BaseMap_ST.zw; o.o = i.p.xyz; o.c = TransformWorldToHClip(o.w); return o; }
        ENDHLSL
        Pass
        {
            Name "Bite" Tags { "LightMode"="UniversalForward" } Cull Off
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #pragma target 4.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            half4 F(O i, bool front : SV_IsFrontFace) : SV_Target
            {
                float d = Far(i.w); clip(d); float3 v = normalize(GetWorldSpaceViewDir(i.w)), n = normalize(i.n); half3 a; float g = _Gloss;
                float3 m = i.w * 420; float gr = Val(m) * .6 + Val(m * 2.7) * .4;
                if (front) { a = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).rgb * _BaseColor.rgb; a = lerp(_In.rgb * .92, a, saturate(d / .0011)); }
                else { n = normalize(v + float3(gr - .5, Val(m + 9) - .5, Val(m + 21) - .5) * 1.1 * _Grain); a = _In.rgb * lerp(1, .72 + .5 * gr, _Grain); g *= .5; }
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w)); float nl = saturate(dot(n, l.direction)); float3 h = normalize(l.direction + v); float s = pow(saturate(dot(n, h)), exp2(2 + 8 * g)) * g * 1.1; half3 sky = SampleSH(n);
                half3 o = a * (sky + l.color * (nl * .82 + .10) * lerp(.35, 1, l.shadowAttenuation)) + l.color * s * nl * l.shadowAttenuation; float3 r = reflect(-v, n); o += DecodeHDREnvironment(SAMPLE_TEXTURECUBE_LOD(unity_SpecCube0, samplerunity_SpecCube0, r, 6 - 5 * g), unity_SpecCube0_HDR) * g * .05;
                return half4(o, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Shadow" Tags { "LightMode"="ShadowCaster" } Cull Off ColorMask 0
            HLSLPROGRAM
            #pragma vertex S
            #pragma fragment F
            #pragma target 4.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            O S(A i) { O o = V(i); o.c = TransformWorldToHClip(ApplyShadowBias(o.w, o.n, _LightDirection)); 
                #if UNITY_REVERSED_Z
                o.c.z = min(o.c.z, UNITY_NEAR_CLIP_VALUE);
                #else
                o.c.z = max(o.c.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return o; }
            half4 F(O i) : SV_Target { clip(Far(i.w)); return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "Depth" Tags { "LightMode"="DepthOnly" } Cull Off ColorMask R
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #pragma target 4.5
            half4 F(O i) : SV_Target { clip(Far(i.w)); return i.c.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } Cull Off
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #pragma target 4.5
            half4 F(O i, bool front : SV_IsFrontFace) : SV_Target { clip(Far(i.w)); return half4(front ? normalize(i.n) : normalize(GetWorldSpaceViewDir(i.w)), 0); }
            ENDHLSL
        }
    }
}
