// 눈 감은 술래가 듣는 세상. 화면을 까맣게 덮고, 소리가 난 데서 물결이 퍼지면서 지나간 데 윤곽만 잠깐 보임
Shader "Makcha/Somun"
{
    Properties { _On ("세기", Range(0,1)) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+900" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _On;
            CBUFFER_END
            float4 _SomunAt[14]; float4 _SomunIn[14]; float4 _SomunMe;      // 자리랑 흐른 시간 / 색 셋이랑 퍼지는 거리
            struct V { float4 p : SV_POSITION; };
            V vert(float4 p : POSITION) { V o; o.p = float4(p.xy * 2, UNITY_NEAR_CLIP_VALUE, 1); return o; }
            float E(float2 uv) { return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams); }
            half4 frag(V i) : SV_Target
            {
                float2 uv = i.p.xy / _ScaledScreenParams.xy, px = 1.4 / _ScaledScreenParams.xy; float d = SampleSceneDepth(uv), e = LinearEyeDepth(d, _ZBufferParams); float3 w = ComputeWorldSpacePosition(uv, d, UNITY_MATRIX_I_VP);
                float l = abs(E(uv + float2(px.x, 0)) + E(uv - float2(px.x, 0)) - 2 * e) + abs(E(uv + float2(0, px.y)) + E(uv - float2(0, px.y)) - 2 * e); l = saturate(l / max(e, .2) * 46 - .12); float3 c = 0;
                [loop] for (int k = 0; k < 14; k++)
                {
                    float R = _SomunIn[k].w; if (R <= 0) continue; float q = distance(w, _SomunAt[k].xyz), r = _SomunAt[k].w * 7.5, a = (q - r) * 3.4, life = saturate(1 - _SomunAt[k].w / (.45 + R * .20)); float f = exp(-a * a), t = step(q, r) * exp(-max(0, r - q) * .55), s = saturate((R - q) / (R * .4 + .01));
                    c += _SomunIn[k].rgb * s * life * (f * (.22 + 1.1 * l) + t * (.035 + 1.25 * l));
                }
                float m = saturate(1.15 - distance(w.xz, _SomunMe.xz) / 1.35); c += float3(.30, .42, .62) * m * (l * .55 + .015); return half4(c * _On, _On * .988);
            }
            ENDHLSL
        }
    }
}
