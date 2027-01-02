// 번쩍 칼이 지나간 자리. 더하기로만 얹음. 꼭짓점 투명도가 남은 정도이고 uv.y는 손잡이 쪽 0, 칼끝 1
Shader "Makcha/Kalgil"
{
    Properties { _Mul("빛깔", Color) = (1,.36,.12,1) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+20" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Mul; CBUFFER_END
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 c : SV_POSITION; float2 uv : TEXCOORD0; half4 k : COLOR; };
            V Vert(A i) { V o; o.c = TransformWorldToHClip(i.p.xyz); o.uv = i.uv; o.k = i.c; return o; }
            half4 Frag(V i) : SV_Target { half a = i.k.a * i.k.a, y = smoothstep(0, .35, i.uv.y) * (.45 + .55 * i.uv.y); return half4(_Mul.rgb * a * y * 1.5, a * y * .35); }
            ENDHLSL
        }
    }
}
