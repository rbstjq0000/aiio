// 비치는 장난감 플라스틱. 물총 물통이랑 속에 전구가 든 번쩍 칼 날
// _Gil: 밑동에서 잰 거리 = x + y * (모양의 z). 그게 0보다 작은 데는 손잡이 속이라 안 그림. 빛은 밑동이 제일 밝고 끝으로 갈수록 어두움
Shader "Makcha/Tumyeong"
{
    Properties { _Mul("빛깔", Color) = (1,.4,.12,1) _Jin("진하기", Range(0,1)) = .34 [HDR] _Bit("전구 빛", Color) = (0,0,0,1) _Gil("밑동에서 거리", Vector) = (0,0,1,0) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial) half4 _Mul, _Bit; float4 _Gil; half _Jin; CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; };
        struct V { float4 c : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float d : TEXCOORD2; };
        V Vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.d = _Gil.x + _Gil.y * i.p.z; return o; }
        half4 Chil(V i, float dir)
        {
            clip(i.d + 1e-4); float3 N = normalize(i.n) * dir, E = GetWorldSpaceNormalizeViewDir(i.w); float nv = saturate(dot(N, E)); Light L = GetMainLight(TransformWorldToShadowCoord(i.w)); half f = pow(1 - nv, 3); half sh = L.shadowAttenuation;
            half3 dif = SampleSH(N) * .9 + L.color * sh * (saturate(dot(N, L.direction)) * .5 + .22); half3 c = _Mul.rgb * dif; half a = lerp(_Jin, .88, f); float3 H = normalize(L.direction + E); half sp = pow(saturate(dot(N, H)), 180) * 2.2 + pow(saturate(dot(N, H)), 24) * .12; half3 r = SampleSH(reflect(-E, N)) * (.05 + f * .75);
            half g = (.30 + .95 * exp(-i.d / max(.01, _Gil.z))) * (.72 + .5 * f); half3 e = _Bit.rgb * g; a = saturate(a + Luminance(_Bit.rgb) * g * .5);
            return half4(c * a + r * .8 + L.color * sh * sp + e, a);
        }
        ENDHLSL
        // 색유리처럼 뒤에 있는 것을 물들임. 빛을 얹기만 하면 밝은 데서 허옇게 보였음
        Pass { Tags { "LightMode"="SRPDefaultUnlit" } Cull Back ZWrite Off Blend DstColor Zero
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            half4 Frag(V i) : SV_Target { clip(i.d + 1e-4); half f = 1 - saturate(dot(normalize(i.n), GetWorldSpaceNormalizeViewDir(i.w))); return half4(lerp(half3(1, 1, 1), _Mul.rgb, saturate(.78 + f * .2)), 1); }
            ENDHLSL }
        Pass { Tags { "LightMode"="UniversalForward" } Cull Back ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            half4 Frag(V i) : SV_Target { return Chil(i, 1); }
            ENDHLSL }
    }
}
