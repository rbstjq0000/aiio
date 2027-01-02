// 통 속에서 출렁이는 물. 통보다 조금 작은 모양을 그리고 물 높이 위는 잘라 냄. 잘린 데로 보이는 뒷면을 물 겉면처럼 칠함
// _Myeon: xyz 물 겉면이 보는 쪽(세상), w 그 쪽으로 잰 높이
Shader "Makcha/Tongmul"
{
    Properties { _Mul("물빛", Color) = (.55,.80,.92,1) _Myeon("물 겉면", Vector) = (0,1,0,0) _Jin("진하기", Range(0,1)) = .5 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-20" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Off ZWrite On Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Mul; float4 _Myeon; half _Jin; CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 c : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; };
            V Vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 Frag(V i, FRONT_FACE_TYPE f : FRONT_FACE_SEMANTIC) : SV_Target
            {
                clip(_Myeon.w - dot(i.w, _Myeon.xyz)); bool ap = IS_FRONT_VFACE(f, true, false); float3 N = ap ? normalize(i.n) : _Myeon.xyz, E = GetWorldSpaceNormalizeViewDir(i.w); Light L = GetMainLight(); half3 c = _Mul.rgb * (SampleSH(N) + L.color * (saturate(dot(N, L.direction)) * .5 + .15)); float3 H = normalize(L.direction + E); c += L.color * pow(saturate(dot(N, H)), 90) * .6;
                if (!ap) c = c * 1.25 + .05; half e = 1 - saturate(abs(_Myeon.w - dot(i.w, _Myeon.xyz)) * 400); return half4(c + e * .12 * ap, saturate(_Jin + (ap ? pow(1 - saturate(dot(N, E)), 2) * .4 : .2)));
            }
            ENDHLSL
        }
    }
}
