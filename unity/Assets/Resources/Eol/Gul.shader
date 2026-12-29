// 간판 글씨. 유니티에 딸린 글씨 셰이더는 벽을 뚫고 보여서 앞뒤를 가리는 것으로 새로 만듦
Shader "Makcha/Gul"
{
    Properties { _MainTex ("글자", 2D) = "white" {} _Color ("색", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" } ZWrite Off Cull Back Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex v
            #pragma fragment f
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _Color; struct A { float4 p : POSITION; float2 u : TEXCOORD0; float4 c : COLOR; }; struct V { float4 p : SV_POSITION; float2 u : TEXCOORD0; float4 c : COLOR; };
            V v(A i) { V o; o.p = UnityObjectToClipPos(i.p); o.u = i.u; o.c = i.c * _Color; return o; }
            float4 f(V i) : SV_Target { float4 c = i.c; c.a *= tex2D(_MainTex, i.u).a; return c; }
            ENDHLSL
        }
    }
}
