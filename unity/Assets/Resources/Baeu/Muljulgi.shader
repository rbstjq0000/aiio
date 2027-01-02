// 물총 물줄기. 줄(LineRenderer) 하나에 칠함. uv.x는 줄 따라(미터), uv.y는 너비. 가운데는 비치고 가장자리랑 빛 받는 데가 하얗게 반짝임
Shader "Makcha/Muljulgi"
{
    Properties { _Mul("물빛", Color) = (.80,.90,.97,1) _Gada("흐르는 빠르기", Float) = 9 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+10" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Mul; float _Gada; CBUFFER_END
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 c : SV_POSITION; float2 uv : TEXCOORD0; half4 k : COLOR; };
            V Vert(A i) { V o; o.c = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.k = i.c; return o; }
            float H(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float No(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(H(i), H(i + float2(1,0)), f.x), lerp(H(i + float2(0,1)), H(i + 1), f.x), f.y); }
            half4 Frag(V i) : SV_Target
            {
                float x = i.uv.x - _Time.y * _Gada, y = i.uv.y * 2 - 1; float n = No(float2(x * 9, y * 1.5 + 3)) * .6 + No(float2(x * 31, y * 3)) * .4; float e = 1 - abs(y + (n - .5) * .5); clip(e - .08); half3 L = SampleSH(float3(0, 1, 0)) + GetMainLight().color * .45;
                half ga = smoothstep(.55, .12, e), jul = smoothstep(.62, .78, n) * smoothstep(0, .5, e); half a = saturate(.30 + ga * .45 + jul * .5) * i.k.a * smoothstep(.06, .2, e); return half4(_Mul.rgb * L * (.75 + jul * .8 + ga * .25) * a, a);
            }
            ENDHLSL
        }
    }
}
