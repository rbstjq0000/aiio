// 뿌연 유리 너머로 지나가는 사람 그림자. 유리에 가까울수록 또렷함. 사람 자리는 ChSeon.cs가 넣어 줌
Shader "Makcha/Geurimja"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off Offset -1, -1 Blend Zero SrcColor
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _GeuAt[4]; float4 _GeuBy[4];      // z 자리, 키, 번짐, 짙기 / 걸음 흔들림, 고개 기울기, 어깨너비
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            float Cap(float2 p, float2 a, float2 b, float r) { float2 q = p - a, d = b - a; return length(q - d * saturate(dot(q, d) / dot(d, d))) - r; }
            half4 frag(V i) : SV_Target
            {
                float m = 1;
                [loop] for (int k = 0; k < 4; k++)
                {
                    float4 a = _GeuAt[k], b = _GeuBy[k]; if (a.w <= 0) continue; float h = a.y, s = h / 1.68; float2 p = float2(i.w.z - a.x, i.w.y - b.x); float2 e = (p - float2(b.y * .10, h - .122 * s)) / (float2(.088, .114) * s); float d = (length(e) - 1) * .09 * s;
                    d = min(d, Cap(p, float2(b.y * .05, h - .26 * s), float2(0, h - .34 * s), .050 * s)); float w = b.z * s; d = min(d, Cap(p, float2(-w, h - .40 * s), float2(w, h - .40 * s), .070 * s)); float2 q = abs(p - float2(0, h - .74 * s)) - float2(w + .015 * s, .34 * s); d = min(d, length(max(q, 0)) + min(max(q.x, q.y), 0) - .05 * s);
                    m *= 1 - a.w * smoothstep(a.z, -a.z, d);
                }
                float3 c = lerp(float3(.20, .22, .27), 1, m); return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
