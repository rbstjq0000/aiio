// 화면에 붙이는 종이 그림. 차례 그림(_Order)이 어두운 데부터 하나씩 드러나거나(_Flip이 1이면 지워지거나) 함
// 가림 그림(_Mask)은 두 겹으로 흔들리는 그림자. _Dim이 1이면 가린 데를 어둡게, 0이면 가린 데만 안 보이게
Shader "Makcha/Jongi"
{
    Properties
    {
        _MainTex ("그림", 2D) = "white" {} _Order ("차례", 2D) = "black" {} _Mask ("가림", 2D) = "white" {}
        _T ("어디까지", Float) = 1 _Soft ("가장자리", Float) = .05 _Wet ("젖은 테", Float) = 0 _Flip ("거꾸로", Float) = 0
        _MaskA ("가림 세기", Float) = 0 _Dim ("그늘", Float) = 0 _By ("가림 자리", Vector) = (1,1,0,0) _By2 ("가림 둘째 자리", Vector) = (0,0,0,0) _Sway ("흔들림", Vector) = (0,0,0,0)
        _Add ("더하기", Float) = 0 _Src ("앞 섞기", Float) = 5 _Dst ("뒤 섞기", Float) = 10
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" } Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend [_Src] [_Dst]
        Pass
        {
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Order, _Mask; float _T, _Soft, _Wet, _Flip, _MaskA, _Dim, _Add; float4 _By, _By2, _Sway;
            struct A { float4 p : POSITION; float2 u : TEXCOORD0; float4 c : COLOR; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; float4 c : COLOR; };
            V v(A i) { V o; o.p = UnityObjectToClipPos(i.p); o.u = i.u; o.c = i.c; return o; }
            // 줄에 매달린 것이라 아래로 갈수록 많이 흔들림
            float shade(float2 u, float4 by, float ph) { float2 m = u * by.xy + by.zw; float d = 1 - u.y; m.x += _Sway.x * d * sin(_Sway.z + ph + m.x * 5) + _Sway.y * d; m.y += _Sway.x * .3 * d * sin(_Sway.z * 1.3 + ph); return tex2D(_Mask, m).r; }
            float4 f(V i) : SV_Target
            {
                float4 c = tex2D(_MainTex, i.u) * i.c; float o = tex2D(_Order, i.u).r, e = _T * (1 + 2 * _Soft) - _Soft, k = o > .997 ? 0 : 1 - smoothstep(e - _Soft, e + _Soft, o); c.a *= lerp(k, 1 - k, _Flip);
                c.rgb *= 1 - _Wet * saturate(1 - abs(o - e) / (_Soft * 2.4)) * step(o, .997);
                if (_MaskA > 0) { float q = shade(i.u, _By, 0); if (_By2.x > 0) q *= shade(i.u, _By2, 1.9); c.a *= lerp(1, _Dim > .5 ? 1 - q : q, _MaskA); }
                if (_Add > .5) c.rgb *= c.a; return c;
            }
            ENDHLSL
        }
    }
}
