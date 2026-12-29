// 흰 티로 구운 옷 그림에 손으로 칠한 티를 얹어 한 장으로 만듦(Iyagi.Ip). 앞판은 칠한 그림 그대로, 등이랑 소매는 평균 색
Shader "Hidden/Iyagi/TiIp"
{
    Properties { _MainTex ("흰 티 옷", 2D) = "white" {} _M ("옷본 자리", 2D) = "black" {} _Ti ("칠한 티", 2D) = "white" {} _Avg ("평균 색", Color) = (1,1,1,1) _Drip ("흘러내림", Float) = 0 _On ("칠한 티 있음", Float) = 1 }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #include "UnityCG.cginc"
            sampler2D _MainTex, _M, _Ti; float4 _Avg; float _Drip, _On;
            struct O { float4 p : SV_POSITION; float2 u : TEXCOORD0; };
            O V(appdata_img v) { O o; o.p = UnityObjectToClipPos(v.vertex); o.u = v.texcoord; return o; }
            float4 F(O i) : SV_Target
            {
                float3 c = tex2D(_MainTex, i.u).rgb; float3 m = tex2D(_M, i.u).rgb;
                float2 t = float2(.5 + (m.r - .5) * (.404 / .66), m.g * (.490 / .528)); float4 q = tex2D(_Ti, t); float3 ti = lerp(_Avg.rgb, q.rgb, step(.80, m.b) * step(.5, q.a));
                // 흠뻑 젖으면 물감이 아래로 몰려 얼룩덜룩해짐
                ti = lerp(ti, ti * (.72 + .5 * saturate(sin(t.x * 41 + sin(t.y * 23) * 1.6) * .5 + .5)) + float3(.10, .04, .04) * _Drip, _Drip * .55);
                c = lerp(c, c * ti / float3(.98, .968, .94), step(.30, m.b) * _On); float k = saturate(m.r * 1.5) * _Drip * (1 - step(.30, m.b)); c = lerp(c, c * float3(.93, .34, .34), k); return float4(c, 1);
            }
            ENDHLSL
        }
    }
}
