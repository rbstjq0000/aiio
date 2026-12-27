// 전광판. 점마다 빨강 초록 파랑 전구가 박혀 있음. 멀면 섞여 보임
Shader "Makcha/Led"
{
    Properties { _MainTex ("화면", 2D) = "black" {} _Bright ("밝기", Float) = 2.2 _Res ("점 수", Vector) = (200,112,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial) float4 _MainTex_ST, _Res; float _Bright; CBUFFER_END
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0) { V o; o.p = TransformObjectToHClip(p.xyz); o.uv = uv; return o; }
            half4 frag(V i) : SV_Target
            {
                float2 q = i.uv * _Res.xy, c = floor(q), f = q - c; float3 col = SAMPLE_TEXTURE2D_LOD(_MainTex, sampler_MainTex, (c + .5) / _Res.xy, 0).rgb; col = col * col * (.4 + .6 * col);
                float w = max(fwidth(q.x), fwidth(q.y)); float3 d = float3(length(f - float2(.28, .34)), length(f - float2(.72, .34)), length(f - float2(.5, .72))); float3 m = smoothstep(.27, .15, d) * 4.6; m = lerp(m, 1, smoothstep(.18, .55, w));
                return half4(col * m * _Bright + .004, 1);
            }
            ENDHLSL
        }
    }
}
