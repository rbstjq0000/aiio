// 물이 튄 자국. 벽이든 땅이든 밑에 있는 것을 어둡게만 함. 꼭짓점 빛깔의 투명도가 젖은 만큼이고, 마르면서 가장자리부터 줄어듦
Shader "Makcha/Jeojeun"
{
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-60" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off Offset -2, -2 Blend DstColor Zero Stencil { Ref 37 Comp NotEqual Pass Replace }      // 겹쳐도 한 번만 어두워지게(여러 번 튄 데가 까맣게 타 보였음)
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 c : SV_POSITION; float2 uv : TEXCOORD0; half4 k : COLOR; };
            V Vert(A i) { V o; o.c = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.k = i.c; return o; }
            float H(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float No(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(H(i), H(i + float2(1,0)), f.x), lerp(H(i + float2(0,1)), H(i + 1), f.x), f.y); }
            half4 Frag(V i) : SV_Target { float2 q = i.uv * 2 - 1; float r = length(q) + (No(q * 3.1 + i.k.r * 50) - .5) * .55 + (No(q * 9 + i.k.r * 90) - .5) * .18; clip(.80 - r - (1 - i.k.a) * .7); half a = smoothstep(.80, .70, r + (1 - i.k.a) * .7); return half4(lerp(half3(.80,.79,.79), half3(.66,.65,.66), a), 1); }
            ENDHLSL
        }
    }
}
