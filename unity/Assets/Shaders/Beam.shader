// 팽이에서 솟는 빛기둥. 위로 갈수록 벌어지고 옅어짐. 세로 줄이 흐르고 고리가 타고 오름
Shader "Makcha/Beam"
{
    Properties { [HDR] _Tint ("빛 색", Color) = (.25,.8,1,1) _On ("세기", Range(0,2)) = 1 _Clock ("시계", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+8" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off Blend One One
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint; float _On, _Clock;
            CBUFFER_END
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 w : TEXCOORD1; float3 n : TEXCOORD2; };
            V vert(float4 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(n); o.uv = uv; return o; }
            float H(float x) { return frac(sin(x * 91.7) * 4375.5); }
            half4 frag(V i) : SV_Target
            {
                float c = floor(i.uv.x * 46), s = step(.45, H(c)) * (.35 + .65 * frac(H(c + 7) + _Clock * (.6 + H(c + 3)) - i.uv.y * 1.4)); float r = pow(saturate(frac(i.uv.y * 2.2 - _Clock * 1.5)), 14); float y1 = saturate(1 - i.uv.y) + 1e-4, fade = pow(y1, 1.7), side = pow(abs(dot(normalize(i.n), GetWorldSpaceNormalizeViewDir(i.w))) + 1e-4, .8), scan = .7 + .3 * sin((i.w.y - _Clock * .1) * 520);
                return half4(_Tint.rgb * _On * fade * scan * (.10 + .30 * s * side + .55 * r + .9 * pow(y1, 14)), 1);
            }
            ENDHLSL
        }
    }
}
