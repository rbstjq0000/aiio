// 해 질 무렵 하늘. 그림 파일 없이 색이랑 구름을 식으로 만듦
Shader "Makcha/DuskSky"
{
    Properties
    {
        _Top ("위", Color) = (.36,.56,.86,1)
        _Mid ("가운데", Color) = (.95,.82,.76,1)
        _Low ("아래", Color) = (1,.76,.56,1)
        _SunCol ("해", Color) = (1,.72,.42,1)
        _SunDir ("해 자리", Vector) = (.6,.4,.6,0)
        _Cloud ("구름", Range(0,1)) = .6
        _Exposure ("밝기", Range(0,4)) = 1.15
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            half4 _Top, _Mid, _Low, _SunCol; float4 _SunDir; half _Cloud, _Exposure;
            struct v2f { float4 pos : SV_POSITION; float3 d : TEXCOORD0; };
            v2f vert(float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.d = v.xyz; return o; }

            float hash(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y);
            }
            float fbm(float2 p) { float a = .5, s = 0; for (int i = 0; i < 6; i++) { s += a * noise(p); p = mul(float2x2(1.6, 1.2, -1.2, 1.6), p); a *= .5; } return s; }

            half4 frag(v2f i) : SV_Target
            {
                float3 d = normalize(i.d), sun = normalize(_SunDir.xyz);
                float h = saturate(d.y), g = saturate(dot(d, sun));
                float3 c = lerp(_Low.rgb, _Mid.rgb, smoothstep(0, .16, h)); c = lerp(c, _Top.rgb, smoothstep(.08, .62, h));
                c = lerp(c, _SunCol.rgb * 1.15, pow(g, 5) * .55);
                // 구름은 해 쪽 아랫면이 밝고 위쪽은 보랏빛
                float2 p = d.xz / (h + .16) * 1.05 + 3.7;
                float n = fbm(p * float2(.8, 1.7)), n2 = fbm(p * float2(.8, 1.7) + sun.xz * .22);
                float m = smoothstep(.47, .78, n) * smoothstep(.015, .16, h) * _Cloud;
                float lit = saturate((n - n2) * 3.2 + .45);
                float3 cl = lerp(float3(.66, .60, .62), float3(1.25, .92, .72), lit) + _SunCol.rgb * pow(g, 8) * .6;
                c = lerp(c, cl, m);
                c += _SunCol.rgb * (pow(g, 90) * .9 + smoothstep(.9994, .9997, g) * 6);
                c = lerp(c, _Low.rgb * .55, smoothstep(0, -.12, d.y));
                return half4(min(c * _Exposure, 8), 1);
            }
            ENDHLSL
        }
    }
}
