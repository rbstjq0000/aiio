// 상상할 때 세상을 덮는 만화영화 먹구름. 팽이판이랑 용이랑 덕배만 남음. 색은 딱딱 끊긴 네 톤, 구름은 한쪽으로 흐름
// 가운데에서 퍼지는 햇살 줄은 안 씀(욱일기로 보임)
Shader "Makcha/Storm"
{
    Properties { _On ("얼마나 덮였나", Range(0,1)) = 0 _Flash ("번개", Range(0,1)) = 0 _From ("시작한 자리(화면)", Vector) = (.5,.4,0,0) _Pan ("판 자리", Vector) = (0,0,0,0) _Him ("덕배 자리", Vector) = (0,0,0,0) _Clock ("시계", Float) = 0 _Gain ("화면 색 되돌리기", Float) = 1.5 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+1" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _From, _Pan, _Him; float _On, _Flash, _Clock, _Gain;
            CBUFFER_END
            float4 vert(float4 p : POSITION) : SV_POSITION { return float4(p.xy * 2, UNITY_NEAR_CLIP_VALUE, 1); }
            float H(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float Nz(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(H(i), H(i + float2(1, 0)), f.x), lerp(H(i + float2(0, 1)), H(i + 1), f.x), f.y); }
            float Fb(float2 p) { return Nz(p) * .55 + Nz(p * 2.1 + 7) * .29 + Nz(p * 4.3 + 3) * .16; }
            float3 Film(float3 y) { y = max(lerp(dot(y, float3(.2126, .7152, .0722)).xxx, y, 1.25), 0); y = min(pow(max(y, 1e-4), .75), .945); float3 a = 2.51 - 2.43 * y, b = .03 - .59 * y; float3 x = (sqrt(b * b + .56 * a * y) - b) / (2 * a) * _Gain; return .18 * pow(max(x, 1e-5) / .18, 1 / 1.14) / 1.414; }
            half4 frag(float4 sp : SV_POSITION) : SV_Target
            {
                float2 uv = sp.xy / _ScaledScreenParams.xy; float3 wp = ComputeWorldSpacePosition(uv, SampleSceneDepth(uv), UNITY_MATRIX_I_VP) - _Pan.xyz; float pan = length(wp.xz), him = length(wp.xz - _Him.xz + _Pan.xz);
                // 남기는 것: 팽이판, 그 위에 떠 있는 것(용), 덕배. 땅바닥이랑 멀리 있는 건 다 구름
                float keep = max(1 - smoothstep(.196, .204, pan), (1 - smoothstep(.62, .70, min(pan, him))) * smoothstep(.004, .012, wp.y)), far = 1 - keep; float2 q = float2(uv.x * _ScreenParams.x / _ScreenParams.y, uv.y);
                #if UNITY_UV_STARTS_AT_TOP
                if (_ProjectionParams.x > 0) q.y = 1 - q.y;
                #endif
                float2 c = float2(_From.x * _ScreenParams.x / _ScreenParams.y, _From.y); float grow = _On * 2.3, n0 = Nz(q * 7) * .22, open = smoothstep(grow, grow - .05, length(q - c) + n0), a = open * far; if (a < .004) discard;
                // 휘감겨 흐르는 구름. 네 톤으로 끊음
                float2 w = q * float2(1.5, 2.6) + float2(-_Clock * .32, _Clock * .05); w += (float2(Fb(w + 3), Fb(w + 11)) - .5) * 1.5; float f = Fb(w * 1.25), e = fwidth(f) * 1.2 + .004; float3 k = float3(.020, .012, .070); k = lerp(k, float3(.050, .026, .165), smoothstep(.40 - e, .40 + e, f)); k = lerp(k, float3(.105, .060, .320), smoothstep(.53 - e, .53 + e, f)); k = lerp(k, float3(.215, .175, .600), smoothstep(.655 - e, .655 + e, f));
                // 옆으로 휙휙 지나가는 바람 줄
                float row = floor(q.y * 46), sp1 = 1.6 + 2.2 * H(float2(row, 3)), x = q.x * .55 + _Clock * sp1 * .45 + H(float2(row, 9)) * 7, cell = floor(x), on = step(.86, H(float2(row, cell))), fx = frac(x), th = abs(frac(q.y * 46) - .5); k = lerp(k, float3(.45, .62, 1), on * step(th, .20 * sin(fx * 3.14159)) * .8);
                float edge = smoothstep(grow - .11, grow - .06, length(q - c) + n0) * step(_On, .98); k = lerp(k, float3(.70, .95, 1), edge); k = lerp(k, k * 1.6 + float3(.16, .20, .42), _Flash); return half4(Film(k), a);
            }
            ENDHLSL
        }
    }
}
