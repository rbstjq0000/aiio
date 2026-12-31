// 보리차 든 유리병. 뒷면 먼저, 앞면 나중. _Myeon은 물 높이(세상 기준 판)라 병을 기울여도 물은 반듯함
Shader "Makcha/Yuribyeong"
{
    Properties { _Myeon("물 높이", Vector) = (0,1,0,0) _Jin("진한 빛", Color) = (.30,.128,.030,1) _Yeon("옅은 빛", Color) = (.90,.56,.20,1) _Dot("오돌토돌", Float) = 1 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 _Myeon, _Jin, _Yeon; float _Dot; CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
        struct V { float4 c : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 o : TEXCOORD2; float2 uv : TEXCOORD3; };
        V Vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.o = i.p.xyz; o.uv = i.uv; return o; }
        half4 Yuri(V i, bool front)
        {
            float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w));
            // 겉에 찍힌 좁쌀. 홈이랑 목(uv.y가 0)에는 없음
            float2 g = i.uv.x > .5 ? i.o.xy : i.o.zy; g /= .0056; g.x += .5 * fmod(abs(floor(g.y)), 2); float2 f = frac(g) - .5; float r = length(f); float bump = _Dot * i.uv.y * smoothstep(.36, .10, r) * smoothstep(.02, .14, r);
            float3 side = i.uv.x > .5 ? TransformObjectToWorldDir(float3(1,0,0)) : TransformObjectToWorldDir(float3(0,0,1)), up = TransformObjectToWorldDir(float3(0,1,0)); n = normalize(n + (side * f.x + up * f.y) * bump * 1.5); if (!front) n = -n;
            float amb = saturate(dot(SampleSH(float3(0,1,0)), .333) * 1.15 + .30); Light l = GetMainLight(); float nv = saturate(dot(n, v)), fr = pow(1 - nv, 2.4), d = dot(_Myeon.xyz, i.w) - _Myeon.w;
            // 창이 비친 세로 빛줄기랑 작은 반짝임
            float3 vn = mul((float3x3)UNITY_MATRIX_V, n); float win = smoothstep(.10, .03, abs(vn.x + .56)) * smoothstep(-.35, .05, vn.y + .25) * .55 + smoothstep(.05, .015, abs(vn.x - .70)) * .30, glint = pow(saturate(dot(n, normalize(v + normalize(float3(-.35, .8, .3) + l.direction * .4)))), 60) * .7;
            float tea = step(d, 0), edge = smoothstep(.0028, .0006, abs(d));
            float3 ct = lerp(_Jin.rgb, _Yeon.rgb, saturate(fr * 1.25 + .16 + .10 * bump)), cg = lerp(float3(.66, .75, .73), float3(.95, .99, .98), fr); float at = .89 + .06 * fr, ag = (front ? .10 : .08) + .52 * fr + .10 * bump;
            if (!front) { ct = lerp(_Yeon.rgb * .95, float3(.95, .74, .40), saturate(-d * 6)); at = .80; }
            float3 c = lerp(cg, ct, tea) * amb; float a = lerp(ag, at, tea); c = lerp(c, _Yeon.rgb * 1.25 * amb, edge * .65); a = max(a, edge * .8);
            if (front) { c = lerp(c, 1, saturate(win * .62 * amb + glint)); a = saturate(a + win * .40 + glint); } return half4(c, saturate(a));
        }
        ENDHLSL
        Pass { Tags { "LightMode"="SRPDefaultUnlit" } Cull Front ZWrite Off HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment F
            half4 F(V i) : SV_Target { return Yuri(i, false); }
            ENDHLSL }
        Pass { Tags { "LightMode"="UniversalForward" } Cull Back ZWrite On HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment F
            half4 F(V i) : SV_Target { return Yuri(i, true); }
            ENDHLSL }
    }
}
