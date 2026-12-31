// 도감에 붙일 물건을 작은 그림으로 찍을 때만 씀. 장면 빛이랑 상관없이 늘 같은 빛. 보는 자리랑 물건 자리는 DogamPan이 직접 넣어 줌
Shader "Makcha/DogamMul"
{
    Properties { _BaseMap ("그림", 2D) = "white" {} _BaseColor ("색", Color) = (1,1,1,1) _Smooth ("반들", Float) = .4 _Metal ("쇠", Float) = 0 }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Pass
        {
            Cull Off ZWrite On ZTest LEqual Blend Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            sampler2D _BaseMap; float4 _BaseMap_ST; float4 _BaseColor; float _Smooth, _Metal; float4x4 _DgM, _DgV, _DgP;
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float2 uv : TEXCOORD1; float3 v : TEXCOORD2; };
            V vert(A i) { V o; float4 v = mul(_DgV, mul(_DgM, float4(i.p.xyz, 1))); o.p = mul(_DgP, v); o.v = v.xyz; o.n = mul((float3x3)_DgV, mul((float3x3)_DgM, i.n)); o.uv = i.uv * _BaseMap_ST.xy + _BaseMap_ST.zw; return o; }
            float4 frag(V i) : SV_Target
            {
                float3 e = normalize(-i.v), n = normalize(i.n); if (dot(n, e) < 0) n = -n;
                float3 c = tex2D(_BaseMap, i.uv).rgb * _BaseColor.rgb;
                float3 L = normalize(float3(-.45, .75, .62)), F = normalize(float3(.85, .10, .45)); float a = saturate(dot(n, L) * .62 + .38), b = saturate(dot(n, F));
                float3 lit = float3(1.16, 1.12, 1.04) * a * a + float3(.20, .24, .30) * b + float3(.24, .23, .25) + float3(.10, .09, .08) * saturate(-n.y);
                float3 h = normalize(L + e); float s = pow(saturate(dot(n, h)), lerp(8, 120, _Smooth)) * lerp(.05, .75, _Smooth), r = pow(1 - saturate(dot(n, e)), 3) * .22;
                float sky = smoothstep(-.2, .6, reflect(-e, n).y);
                float3 o = c * lit * (1 - .45 * _Metal) + (s + r) * lerp(float3(1, 1, 1), c, _Metal) + c * _Metal * sky * .8;
                return float4(o, 1);
            }
            ENDHLSL
        }
    }
}
