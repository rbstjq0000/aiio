// 사람을 가둔 얼음덩어리. 뒷면 먼저, 앞면 나중에 그려서 두께가 보임. 금은 _Hit 자리에서 번짐
Shader "Makcha/Ice"
{
    Properties { _Grow("자란 만큼", Float) = 1 _Crack("금 간 만큼", Float) = 0 _Hit("손 댄 자리", Vector) = (0,.9,0,0) _Fade("진하기", Float) = 1 _Tall("키", Float) = 1.5 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha ZWrite Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial) float _Grow, _Crack, _Fade, _Tall; float4 _Hit; CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
        struct V { float4 c : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 o : TEXCOORD2; float2 uv : TEXCOORD3; };
        V Vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.o = i.p.xyz; o.uv = i.uv; return o; }
        float3 Ran(float3 p) { p = float3(dot(p, float3(127.1, 311.7, 74.7)), dot(p, float3(269.5, 183.3, 246.1)), dot(p, float3(113.5, 271.9, 124.6))); return frac(sin(p) * 43758.5453); }
        // 조각난 금. 두 조각 사이 틈에 가까울수록 0
        float Seam(float3 p) { float3 c = floor(p), f = p - c; float a = 9, b = 9; for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) { float3 g = float3(x, y, z); float d = length(g + Ran(c + g) - f); if (d < a) { b = a; a = d; } else if (d < b) b = d; } return b - a; }
        half4 Ice(V i, bool front)
        {
            float edge = _Grow * (_Tall + .15) + (Ran(floor(i.o * 14)).x - .5) * .12; clip(edge - i.o.y);
            float3 n = normalize(i.n) * (front ? 1 : -1), v = normalize(GetWorldSpaceViewDir(i.w)); Light l = GetMainLight(); float f = pow(1 - saturate(dot(n, v)), 2.2), s = pow(saturate(dot(n, normalize(v + l.direction))), 40);
            float line_ = smoothstep(.90, .985, i.uv.x), low = saturate(1 - i.o.y / .32), top = saturate((i.o.y - _Tall * .82) / .25), grain = Ran(floor(i.o * 40)).y;
            float seam = Seam(i.o * 3.1), near_ = _Crack * 2.1 - length(i.o - _Hit.xyz), hair = smoothstep(.035, .01, seam) * .16, crack = smoothstep(.075, .02, seam) * smoothstep(0, .12, near_);
            float lit = .62 + .38 * saturate(dot(n, l.direction)); float3 c = lerp(float3(.42, .76, .96), float3(.90, .98, 1), saturate(f + top * .5 + low * .3)) * lit; float a = front ? .17 + .42 * f : .20 + .12 * f;
            a += (low * .30 + top * .16) * (.7 + .5 * grain) + hair; c = lerp(c, 1, saturate(line_ * .75 + s + crack)); a = saturate(a + line_ * (front ? .45 : .18) + s * .8 + crack * (front ? .95 : .5)); return half4(c, saturate(a * _Fade));
        }
        ENDHLSL
        Pass { Tags { "LightMode"="SRPDefaultUnlit" } Cull Front HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment F
            half4 F(V i) : SV_Target { return Ice(i, false); }
            ENDHLSL }
        Pass { Tags { "LightMode"="UniversalForward" } Cull Back HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment F
            half4 F(V i) : SV_Target { return Ice(i, true); }
            ENDHLSL }
    }
}
