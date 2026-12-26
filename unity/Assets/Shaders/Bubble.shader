// 비눗방울. 얇은 막 두께가 위에서 아래로 갈수록 두꺼워져서 무지개가 띠로 흐르고, 가장자리만 진하고 가운데는 맑음
// _Fat은 막 두께(새로 분 것 1, 오래되면 얇아져서 맑아짐), _Wob은 출렁이는 정도. 방울마다 돌려 둔 각도로 출렁임이 다르게 함
Shader "Makcha/Bubble"
{
    Properties { _Fat ("막 두께", Range(0,1)) = 1  _Wob ("출렁임", Range(0,1)) = .3  _Gain ("밝기", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+8" }
        Pass
        {
            Name "Film" Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Back
            HLSLPROGRAM
            #pragma vertex V
            #pragma fragment F
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Fat, _Wob, _Gain;
            CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct O { float4 c : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 o : TEXCOORD2; float h : TEXCOORD3; };
            O V(A i)
            {
                O o; float3x3 m = (float3x3)UNITY_MATRIX_M; float r = length(m[0]) + 1e-5; float h = frac(dot(m[1] / r, float3(12.99, 78.23, 37.72)) * 43.7) * 6.28, t = _Time.y;
                float3 d = normalize(i.p.xyz); float k = _Wob * (.045 * sin(t * 5.1 + h + d.y * 3) * (3 * d.y * d.y - 1) * .5 + .030 * sin(t * 7.3 + h * 2) * d.x * d.y * 2 + .018 * sin(t * 11 + h + d.z * 4));
                float3 q = i.p.xyz * (1 + k); o.w = TransformObjectToWorld(q); o.n = TransformObjectToWorldNormal(normalize(d - .5 * k * d.yzx)); o.o = d; o.h = h; o.c = TransformWorldToHClip(o.w); return o;
            }
            half4 F(O i) : SV_Target
            {
                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w)); float c = saturate(dot(n, v)), f = pow(1 - c, 2.6), t = _Time.y;
                float3 p = n * 2.6 + i.h; float sw = sin(p.x * 1.7 + t * .7 + sin(p.y * 2.1 - t * .5) * 1.3) * sin(p.z * 1.9 - t * .45 + sin(p.x * 1.3) * 1.1);
                float th = (.55 - .42 * n.y + .22 * sw) * lerp(.35, 1.25, _Fat), ph = th * 2.3 * sqrt(1 - (1 - c * c) * .56) + .12;
                float3 film = .5 - .5 * cos(6.2832 * ph * float3(1.0, 1.22, 1.52)); film = lerp(dot(film, .333).xxx, film, 1.25);
                Light l = GetMainLight(); float3 r = reflect(-v, n); half3 sky = DecodeHDREnvironment(SAMPLE_TEXTURECUBE_LOD(unity_SpecCube0, samplerunity_SpecCube0, r, 1.5), unity_SpecCube0_HDR); half3 amb = SampleSH(n) + l.color * .22;
                float s = pow(saturate(dot(r, l.direction)), 420) * 9 + pow(saturate(dot(reflect(-v, -n), l.direction)), 260) * 3.2;      // 앞면이랑 안쪽 면에 비친 해. 위아래로 둘 보임
                half3 o = film * amb * (f * 1.15 + .055 * _Fat) + sky * f * .50 + l.color * s; float a = saturate(f * .30 + .015 + s * .2);
                return half4(max(o, 0) * _Gain, a);
            }
            ENDHLSL
        }
    }
}
