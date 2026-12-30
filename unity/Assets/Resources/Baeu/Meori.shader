// 코앞에서 보는 머리카락이랑 머리 밑살. 가닥 하나가 넓은 띠라서 안에 가는 올을 여러 줄 그음
// 점 색의 알파: 0 까만 머리, .5 흰 머리, 1 밑살. 법선 자리에는 올이 뻗은 쪽(밑살은 진짜 법선)이 들어 있음
Shader "Makcha/Meori"
{
    Properties
    {
        _Lamp ("등", Color) = (1,.94,.84,1) _Tv ("화면 빛", Color) = (0,0,0,0) _LDir ("등 쪽", Vector) = (.3,.9,-.2,0) _TDir ("화면 쪽", Vector) = (.9,.2,0,0)
        _Son ("손끝", Vector) = (0,-9,0,.05) _Skin ("밑살", Color) = (.66,.47,.38,1) _Dan ("세기", Float) = 1 [NoScaleOffset] _Su ("숱", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" } Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Lamp, _Tv, _LDir, _TDir, _Son, _Skin; float _Dan;
            CBUFFER_END
            TEXTURE2D(_Su); SAMPLER(sampler_Su);
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 u : TEXCOORD0; float2 k : TEXCOORD1; float4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD1; float2 u : TEXCOORD0; float2 k : TEXCOORD2; float3 w : TEXCOORD3; float4 c : COLOR; };
            V v(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldDir(i.n); o.u = i.u; o.k = i.k; o.c = i.c; return o; }
            float h1(float n) { return frac(sin(n * 91.345 + 3.17) * 47453.55); } float h2(float2 n) { return frac(sin(dot(n, float2(127.1, 311.7))) * 43758.5453); }
            float hair(float3 T, float3 L, float3 E, float p) { float3 H = normalize(L + E); float d = dot(T, H); return pow(max(1e-4, sqrt(saturate(1 - d * d))), p); }
            float4 f(V i) : SV_Target
            {
                float3 E = normalize(_WorldSpaceCameraPos - i.w), L = normalize(_LDir.xyz), D = normalize(_TDir.xyz), T = normalize(i.n);
                // 손 밑은 그늘짐
                float2 g = float2(length(i.w - _Son.xyz), 0); float sh = lerp(.60, 1, smoothstep(_Son.w * .15, _Son.w, g.x));
                if (i.c.a > .8)
                {
                    // 밑살. 머리카락 난 구멍이 점점이
                    float2 q = i.u * 620, c = floor(q); float2 o = float2(h2(c), h2(c + 7.7)) * .6 + .2; float d = length(frac(q) - o), dot_ = smoothstep(.30, .10, d) * step(.45, h2(c + 3.1));
                    float n = saturate(dot(T, L)) * .5 + .5; float ima = smoothstep(.150, .172, i.u.y); float3 s = lerp(_Skin.rgb, float3(.98, .80, .70), ima) * i.c.rgb * lerp(1, .52, dot_ * (1 - ima)) * (.55 + .5 * n) * _Lamp.rgb + _Tv.rgb * _Skin.rgb * saturate(dot(T, D)) * .5;
                    // 머리카락이 덮은 데는 까맣고, 헤친 데만 살이 보임
                    float su = SAMPLE_TEXTURE2D(_Su, sampler_Su, i.u / .8 + .5).r; s = lerp(s, float3(.020, .0125, .0092) * (.7 + .6 * h2(floor(i.u * 900))), smoothstep(.30, 1.5, su)); return float4(s * sh * _Dan, 1);
                }
                bool huin = i.c.a > .3; float lines = i.k.y; float x = i.u.x * lines, id = floor(x), fx = frac(x) * 2 - 1, r = h1(id + i.k.x * 53), r2 = h1(id * 3.3 + i.k.x * 17);
                // 끝으로 갈수록 올마다 다른 데서 끊김
                if (!huin) { clip(1 - .42 * r - i.u.y + .02); clip(1.04 - abs(fx) - smoothstep(.5, 1, i.u.y) * .55 * r2); }
                float round_ = sqrt(saturate(1 - fx * fx)), sL = sqrt(saturate(1 - dot(T, L) * dot(T, L))), sD = sqrt(saturate(1 - dot(T, D) * dot(T, D)));
                float3 col = i.c.rgb * lerp(.62, 1.34, r) * lerp(.55, 1, round_);
                float a = hair(T, normalize(L + (r2 - .5) * .09), E, huin ? 26 : 90), b = hair(T, normalize(D + (r - .5) * .2), E, 34);
                a = smoothstep(.22, .92, a);
                float3 o_ = col * (.42 + .72 * sL * sL) * _Lamp.rgb + col * _Tv.rgb * sD * 1.6 + (huin ? float3(.34, .34, .36) * (i.c.a < .45 ? .16 : 1) : float3(.17, .122, .088) * lerp(.55, 1.35, r)) * a * round_ * _Lamp.rgb + _Tv.rgb * b * (huin ? .30 : .10);
                return float4(o_ * sh * _Dan, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="DepthOnly" } ColorMask R
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p : POSITION; }; struct V { float4 p : SV_POSITION; }; V v(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); return o; } float4 f(V i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
