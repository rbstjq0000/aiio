// 종합장에 붙은 것. 오려 낸 스티커처럼 하얀 테랑 그늘을 둘러 줌. 아직 없는 것(_Eop)은 연필로 테두리만 뜬 자국
Shader "Makcha/DogamSeutikeo"
{
    Properties { [PerRendererData] _MainTex ("그림", 2D) = "black" {} _Eop ("없음", Float) = 0 _Te ("테 굵기", Float) = .022 }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            sampler2D _MainTex; float _Eop, _Te;
            struct A { float4 p : POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; };
            V vert(A i) { V o; o.p = UnityObjectToClipPos(i.p); o.c = i.c; o.uv = i.uv; return o; }
            float G(float2 u) { float2 k = step(0, u) * step(u, 1); return tex2Dlod(_MainTex, float4(u, 0, 0)).a * k.x * k.y; }
            float Ring(float2 u, float r) { float m = 0; for (int i = 0; i < 20; i++) { float q = i * .314159; m = max(m, G(u + float2(cos(q), sin(q)) * r)); } return m; }
            float Soft(float2 u, float r) { float m = 0; for (int i = 0; i < 12; i++) { float q = i * .5236; m += G(u + float2(cos(q), sin(q)) * r) + G(u + float2(cos(q + .26), sin(q + .26)) * r * .5); } return m / 24; }
            float H(float2 p) { return frac(sin(dot(p, float2(12.99, 78.23))) * 43758.5); }
            float4 frag(V i) : SV_Target
            {
                float4 t = tex2D(_MainTex, i.uv); float al = i.c.a;
                if (_Eop > .5)
                {
                    float2 w = i.uv + .004 * float2(sin(i.uv.y * 31), cos(i.uv.x * 27)); float a0 = G(w), er = 1; for (int k = 0; k < 12; k++) { float q = k * .5236; er = min(er, G(w + float2(cos(q), sin(q)) * .013)); }
                    float line_ = saturate(a0 - er); float gr = .55 + .45 * H(floor(i.uv * 190)); float hat = smoothstep(.55, .9, sin((i.uv.x + i.uv.y) * 150 + sin(i.uv.y * 17) * 1.2)) * a0; float a = saturate(line_ * .62 * gr + hat * .13 * gr + a0 * .05) * al; return float4(float3(.10, .095, .12) * a, a);
                }
                float ring = Ring(i.uv, _Te), sh = Soft(i.uv + float2(-.010, .018), _Te * 1.7); float3 o = t.rgb + float3(.96, .95, .92) * saturate(ring - t.a); float a = max(ring, t.a); float s = sh * .42 * (1 - a); return float4(o, a + s) * al;
            }
            ENDHLSL
        }
    }
}
