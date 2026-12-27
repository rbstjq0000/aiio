// 공책 낙서. 선만 있는 그림(_Line)이 색연필로 쓱쓱 칠해지고(_Col), 벌떡 일어나서 팔다리를 흔듦
// _Cell 그림판에서 자리(u, v, 크기), _A 색칠한 만큼, 번쩍, 진하기, 씨앗 / _B 기울기, 눌림, 걷는 세기, 걷는 박자 / _T 번쩍 색, 밝기
Shader "Makcha/Gong"
{
    Properties { _Line ("선", 2D) = "black" {}  _Col ("색칠", 2D) = "black" {}  _Rub ("칠한 데", 2D) = "black" {}  _Boil ("꼬물", Float) = 1  _Solid ("꽉 참", Float) = 0  [HideInInspector] _Src ("", Float) = 5 [HideInInspector] _Dst ("", Float) = 10 [HideInInspector] _ZW ("", Float) = 0 [HideInInspector] _AM ("", Float) = 0  _Cut ("오림", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_Line); SAMPLER(sampler_Line); TEXTURE2D(_Col); SAMPLER(sampler_Col); TEXTURE2D(_Rub); SAMPLER(sampler_Rub);
        CBUFFER_START(UnityPerMaterial)
            float4 _Line_ST, _Cell, _A, _B, _T; float _Boil, _Solid, _Cut;
        CBUFFER_END
        struct A_ { float4 p : POSITION; float2 uv : TEXCOORD0; };
        struct O { float4 c : SV_POSITION; float2 uv : TEXCOORD0; float3 w : TEXCOORD1; };
        float H(float2 p) { float3 q = frac(p.xyx * .1031); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }
        float N(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(H(i), H(i + float2(1, 0)), f.x), lerp(H(i + float2(0, 1)), H(i + 1), f.x), f.y); }
        O V(A_ i)
        {
            O o; float2 q = i.p.xy; float s = clamp(q.x * 9, -1, 1), lo = saturate((.30 - q.y) / .30), arm = saturate((abs(q.x) - .17) / .25) * smoothstep(.26, .46, q.y), ph = _B.w;
            q.x += sin(ph) * lo * s * .10 * _B.z; q.y += max(0, sin(ph) * s) * lo * .08 * _B.z; q.y += sin(ph + s * 1.2) * arm * .085 * _B.z; q.x += _B.x * q.y * q.y; float sq = max(.2, _B.y); q.y *= sq; q.x /= sqrt(sq);
            o.w = TransformObjectToWorld(float3(q, 0)); o.c = TransformWorldToHClip(o.w); o.uv = i.uv; return o;
        }
        half4 Pic(float2 uv, float2 dx, float2 dy)
        {
            float t = floor(_Time.y * 5 + _A.w * 3) + _A.w * 17; float2 b = (float2(N(uv * 7 + t * 5.3), N(uv * 7 + 40 - t * 3.7)) - .5) * .020 * _Boil; float2 q = clamp(uv + b, .004, .996), c = _Cell.xy + q * _Cell.z; dx *= _Cell.z; dy *= _Cell.z;
            half4 l = SAMPLE_TEXTURE2D_GRAD(_Line, sampler_Line, c, dx, dy), k = SAMPLE_TEXTURE2D_GRAD(_Col, sampler_Col, c, dx, dy); float line_ = abs(frac((uv.x - uv.y) * 9 + N(uv * 5) * .5) - .5) * 2, at = (uv.x + uv.y) * .42 + line_ * .16; float m = saturate((_A.x * 1.12 - at) * 14); m = max(m, SAMPLE_TEXTURE2D_LOD(_Rub, sampler_Rub, uv, 0).r);
            half4 o = lerp(l, k, m); o.a = max(o.a, _Solid); return o;
        }
        ENDHLSL
        Pass
        {
            Name "Gong" Tags { "LightMode"="UniversalForward" } Cull Off Blend [_Src] [_Dst] ZWrite [_ZW] AlphaToMask [_AM]
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #pragma target 4.5
            half4 F(O i) : SV_Target
            {
                half4 c = Pic(i.uv, ddx(i.uv), ddy(i.uv)); c.rgb = lerp(c.rgb, _T.rgb, _A.y) * _T.w; if (_Cut > .5) { c.a = saturate((c.a - .5) / max(fwidth(c.a), 1e-4) + .5) * _A.z; clip(c.a - .02); } else c.a *= _A.z; return c;
            }
            ENDHLSL
        }
        Pass
        {
            Name "Depth" Tags { "LightMode"="DepthOnly" } Cull Off ColorMask R
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #pragma target 4.5
            half4 F(O i) : SV_Target { clip(Pic(i.uv, ddx(i.uv), ddy(i.uv)).a * _A.z - .5); return i.c.z; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals" Tags { "LightMode"="DepthNormals" } Cull Off
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #pragma target 4.5
            half4 F(O i) : SV_Target { clip(Pic(i.uv, ddx(i.uv), ddy(i.uv)).a * _A.z - .5); return half4(normalize(GetWorldSpaceViewDir(i.w)), 0); }
            ENDHLSL
        }
    }
}
