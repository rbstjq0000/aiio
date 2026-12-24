// 오락기 화면. 점을 또렷하게 키우고 가로줄이랑 가장자리 어둠을 얹음
Shader "Makcha/Crt"
{
    Properties { [MainTexture] _BaseMap ("화면", 2D) = "black" {} _Gain ("밝기", Float) = 1.15 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial) float4 _BaseMap_ST, _BaseMap_TexelSize; float _Gain; CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
        struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; };
        V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.n = TransformObjectToWorldNormal(i.n); return o; }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 frag(V i) : SV_Target
            {
                float2 size = float2(256, 192), q = i.uv * size, w = max(fwidth(q), 1e-4); q = floor(q) + saturate((frac(q) - .5) / min(w, 1) + .5) ;
                float3 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, q / size).rgb;
                float line1 = lerp(1, .84 + .16 * cos((i.uv.y * size.y) * 6.28318), saturate(1.2 - w.y * 2));
                float2 e = i.uv * 2 - 1; float dark = saturate(1 - .20 * dot(e * e, e * e));
                return half4(pow(max(c, 0), 1.06) * line1 * dark * _Gain + .006, 1);
            }
            ENDHLSL
        }
        Pass { Tags { "LightMode"="DepthOnly" } ColorMask R Cull Off HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment f2
            half f2(V i) : SV_Target { return i.p.z; }
            ENDHLSL }
        Pass { Tags { "LightMode"="DepthNormals" } Cull Off HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment f3
            half4 f3(V i) : SV_Target { return half4(normalize(i.n), 0); }
            ENDHLSL }
    }
}
