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
        _Over ("흐림", Range(0,1)) = 0
        _Halo ("햇무리", Range(0,1)) = 0
        _Bow ("무지개", Range(0,1)) = 0
        _BowDir ("무지개 가운데. 해 반대쪽", Vector) = (0,-.2,-1,0)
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
            half4 _Top, _Mid, _Low, _SunCol; float4 _SunDir, _BowDir; half _Cloud, _Exposure, _Over, _Halo, _Bow;
            struct v2f { float4 pos : SV_POSITION; float3 d : TEXCOORD0; };
            v2f vert(float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.d = v.xyz; return o; }

            float hash(float2 p) { p = frac(p * float2(123.34, 345.45)); p += dot(p, p + 34.345); return frac(p.x * p.y); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y);
            }
            float fbm(float2 p) { float a = .5, s = 0; for (int i = 0; i < 6; i++) { s += a * noise(p); p = mul(float2x2(1.6, 1.2, -1.2, 1.6), p); a *= .5; } return s; }

            // 0 보라에서 1 빨강까지
            float3 spec(float x) { return float3(smoothstep(.42, .80, x) + .38 * smoothstep(.24, .0, x), smoothstep(.10, .48, x) * (1 - smoothstep(.70, .98, x)), 1 - smoothstep(.28, .58, x)); }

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
                float far = acos(clamp(dot(d, sun), -1, 1)) * 57.2958;      // 해에서 몇 도 떨어졌나
                if (_Halo > 0) cl += (.5 + .5 * cos(6.2832 * (n * 5 + float3(0, .33, .67))) - .4) * .55 * _Halo * smoothstep(20, 7, far);      // 해 옆 구름이 알록달록
                c = lerp(c, cl, m);
                if (_Over > 0)      // 온통 구름. 해가 어디 있는지 모름
                {
                    float3 o = lerp(_Low.rgb, _Mid.rgb, smoothstep(0, .22, h)); o = lerp(o, _Top.rgb, smoothstep(.12, .75, h));
                    float2 q = d.xz / (h + .22) * .85 + 9.1; float n3 = fbm(q * float2(.7, 1.2)); o *= .80 + .40 * smoothstep(.25, .75, n3); c = lerp(c, o, _Over);
                }
                float open = 1 - _Over; c += _SunCol.rgb * open * (pow(g, 90) * .9 + smoothstep(.9994, .9997, g) * 6);
                if (_Halo > 0)      // 해 둘레 22도에 동그라미. 안쪽은 조금 어둡고 테두리는 불그스름
                {
                    c = lerp(c, float3(.76, .84, .95) + _SunCol.rgb * pow(g, 60) * .5, .62 * _Halo * smoothstep(62, 12, far)); float ring = smoothstep(20.7, 21.9, far) * (1 - smoothstep(22.2, 25.6, far)); c *= 1 - .13 * _Halo * (1 - smoothstep(19.6, 21.8, far)) * smoothstep(3, 9, far);
                    c += lerp(float3(1, .74, .58), float3(.86, .94, 1.05), smoothstep(21.6, 23.6, far)) * ring * .34 * _Halo;
                }
                if (_Bow > 0)      // 무지개는 해 반대쪽 42도. 안쪽 하늘이 조금 밝고 바깥에 흐린 게 하나 더
                {
                    float b = acos(clamp(dot(d, normalize(_BowDir.xyz)), -1, 1)) * 57.2958, up = smoothstep(-.02, .05, d.y); c *= 1 + .16 * _Bow * (1 - smoothstep(37, 41, b)) * up;
                    c += spec((b - 40.0) / 2.8) * smoothstep(39.6, 40.6, b) * (1 - smoothstep(42.2, 43.2, b)) * .40 * _Bow * up;
                    c += spec((54.6 - b) / 3.6) * smoothstep(50.6, 51.8, b) * (1 - smoothstep(53.4, 54.8, b)) * .10 * _Bow * up;
                }
                c = lerp(c, _Low.rgb * .55, smoothstep(0, -.12, d.y));
                return half4(min(c * _Exposure, 8), 1);
            }
            ENDHLSL
        }
    }
}
