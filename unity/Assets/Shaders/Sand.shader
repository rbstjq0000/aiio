// 모래. 알갱이 하나하나 색이 다르고, 막 파낸 속은 축축해서 진함. _GRAIN이면 굴러다니는 알갱이, 아니면 더미
// 축축한 자리는 Sand.cs가 _SandWet 그림으로 넘겨줌
Shader "Makcha/Sand"
{
    Properties
    {
        [MainTexture] _BaseMap ("모래 무늬", 2D) = "white" {}
        _Dry ("마른 색", Color) = (.62,.54,.41,1)
        _Damp ("축축한 색", Color) = (.255,.21,.158,1)
        [Toggle(_GRAIN)] _Grain ("알갱이", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_SandWet); SAMPLER(sampler_linear_clamp); float4x4 _SandInv; float4 _SandSize; float3 _LightDirection;
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _Dry, _Damp; float _Grain;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float H1(float3 p) { p = frac(p * float3(.1031, .1030, .0973)); p += dot(p, p.yzx + 33.33); return frac((p.x + p.y) * p.z); }
        float Val(float3 p) { float3 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(lerp(H1(i), H1(i + float3(1,0,0)), f.x), lerp(H1(i + float3(0,1,0)), H1(i + float3(1,1,0)), f.x), f.y), lerp(lerp(H1(i + float3(0,0,1)), H1(i + float3(1,0,1)), f.x), lerp(H1(i + float3(0,1,1)), H1(i + float3(1,1,1)), f.x), f.y), f.z); }
        float3 Stage(float3 w) { return mul(_SandInv, float4(w, 1)).xyz; }
        half Wet(float3 s) { return SAMPLE_TEXTURE2D_LOD(_SandWet, sampler_linear_clamp, s.xz / _SandSize.xy + .5, 0).r; }
        // 얇게 깔린 가장자리는 알이 듬성듬성해지다가 끊김
        void Edge(float3 s) { float h = s.y + .0025; clip(h - .0006 - H1(floor(s * 700) + 7) * .0030); }
        ENDHLSL

        Pass
        {
            Name "Sand"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma shader_feature_local _GRAIN
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 s : TEXCOORD2; nointerpolation float4 k : TEXCOORD3; float fog : TEXCOORD4; };
            V vert(A i)
            {
                V o = (V)0; UNITY_SETUP_INSTANCE_ID(i); o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.s = Stage(o.w); o.fog = ComputeFogFactor(o.p.z);
                #if defined(_GRAIN) && defined(UNITY_INSTANCING_ENABLED)
                float id = i.instanceID; o.k = float4(H1(float3(id, 3, 7)), H1(float3(id, 11, 5)), Wet(o.s), H1(float3(id, 2, 9)));
                #endif
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n); half3 c; half wet, spark;
                #if defined(_GRAIN)
                wet = i.k.z; half3 dry = lerp(_Dry.rgb * .80, _Dry.rgb * 1.22, i.k.x); dry = lerp(dry, half3(.90, .84, .72), step(.90, i.k.y)); dry = lerp(dry, half3(.42, .33, .25), step(i.k.y, .07)); c = lerp(dry, _Damp.rgb * lerp(.82, 1.25, i.k.x), wet * .88); spark = step(.93, i.k.w); n = normalize(n + float3(0, .55, 0));
                #else
                Edge(i.s); wet = Wet(i.s); float3 b = pow(abs(n), 4); b /= b.x + b.y + b.z; half3 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.s.xz * 4.1).rgb * b.y + SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.s.xy * 4.1).rgb * b.z + SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.s.zy * 4.1).rgb * b.x; half lum = dot(t, half3(.35, .45, .2)) / .46;
                float3 q = i.s * 760; float g = Val(q); float3 d = float3(Val(q + float3(.6,0,0)), Val(q + float3(0,.6,0)), Val(q + float3(0,0,.6))) - g; float fade = saturate(1.6 - length(fwidth(q)) * .55); n = normalize(n - d * .85 * fade); c = lerp(_Dry.rgb, _Damp.rgb, wet * .9) * lerp(1, lum, .55) * (1 + (g - .5) * .55 * fade); spark = step(.9965, H1(floor(q * .8))) * fade;
                #endif
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w), i.w, half4(1, 1, 1, 1)); half x = saturate(dot(n, l.direction)), sh = l.shadowAttenuation; float3 v = GetWorldSpaceNormalizeViewDir(i.w), hv = normalize(v + l.direction); half sp = pow(saturate(dot(n, hv)), 40) * (.06 + wet * .05 + spark * 1.5);
                half3 o = c * (l.color * x * sh + SampleSH(n)) + l.color * sp * sh * .35; return half4(MixFog(o, i.fog), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma shader_feature_local _GRAIN
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            struct V { float4 p : SV_POSITION; float3 s : TEXCOORD0; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); float3 w = TransformObjectToWorld(i.p.xyz); o.s = Stage(w); o.p = TransformWorldToHClip(ApplyShadowBias(w, TransformObjectToWorldNormal(i.n), _LightDirection)); 
                #if UNITY_REVERSED_Z
                o.p.z = min(o.p.z, UNITY_NEAR_CLIP_VALUE);
                #else
                o.p.z = max(o.p.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return o; }
            half4 frag(V i) : SV_Target {
                #if !defined(_GRAIN)
                clip(i.s.y + .0010);
                #endif
                return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma shader_feature_local _GRAIN
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 s : TEXCOORD1; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); float3 w = TransformObjectToWorld(i.p.xyz); o.s = Stage(w); o.p = TransformWorldToHClip(w); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target {
                #if !defined(_GRAIN)
                Edge(i.s);
                #endif
                return half4(normalize(i.n), 0); }
            ENDHLSL
        }
    }
}
