// 청룡. 곧게 편 모델을 길(뼈대 점 96개)을 따라 휘게 함. 색은 만화영화처럼 두 톤, 굵은 테두리, 가장자리 파란 빛
// 모델에 같이 들어온 것: uv1 (무엇인지 + 나부끼는 정도, 다리 뿌리 자리), uv2 (테두리 굵기, 그늘 문턱). blender/yong.py가 넣음
Shader "Makcha/Yong"
{
    Properties
    {
        [MainTexture] _BaseMap ("밝은 색", 2D) = "white" {}
        _ShadeMap ("그늘 색", 2D) = "gray" {}
        _LineColor ("테두리", Color) = (.10,.06,.13,1)
        _LineWidth ("테두리 굵기(m)", Float) = .0019
        _LinePixels ("테두리 최소 굵기(점)", Float) = 2.2
        [HDR] _Rim ("가장자리 빛", Color) = (.62,.95,1,1)
        _Gain ("화면 색 되돌리기", Float) = 1.5
        _Vivid ("진하기", Range(0,2)) = 1.25
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_ShadeMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _LineColor, _Rim; float _LineWidth, _LinePixels, _Gain, _Vivid;
        CBUFFER_END
        #define N 96
        // 자리, 가는 쪽, 등 쪽. w는 그 자리에서 몸이 얼마나 나왔나(0이면 팽이 속). 스크립트가 매 화면 넣음
        float4 _P[N], _F[N], _U[N]; float4 _Body;      // 머리 쪽 부호, 몸 길이, 입 벌린 각도, 시계
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float2 way : TEXCOORD1; float2 ol : TEXCOORD2; };

        void Bone(float f, out float4 p, out float3 fw, out float3 u, out float3 r)
        {
            float i = clamp(f / _Body.y, 0, 1) * (N - 1), k = floor(min(i, N - 2)), t = i - k; p = lerp(_P[k], _P[k + 1], t); fw = normalize(lerp(_F[k].xyz, _F[k + 1].xyz, t)); u = lerp(_U[k].xyz, _U[k + 1].xyz, t); u = normalize(u - fw * dot(u, fw)); r = cross(u, fw);
        }
        void Turn(inout float2 v, float a) { float s, c; sincos(a, s, c); v = float2(v.x * c - v.y * s, v.x * s + v.y * c); }

        // 곧은 모델의 자리랑 결을 휜 자리로. 돌려주는 건 판 기준 자리
        static float thick;      // 가늘어진 데는 테두리도 가늘게
        float3 Bend(A i, out float3 n)
        {
            float s = _Body.x; float3 q = float3(i.p.x * s, i.p.y, -i.p.z * s), m = float3(i.n.x * s, i.n.y, -i.n.z * s); float mode = floor(i.way.x + .001), fx = frac(i.way.x + .001) / .9, tm = _Body.w, at = q.x;
            if (mode == 2) { float2 v = q.xy - float2(_Body.y + .030, -.016), w = m.xy; Turn(v, -_Body.z); Turn(w, -_Body.z); q.xy = v + float2(_Body.y + .030, -.016); m.xy = w; }
            if (mode == 3) { at = i.way.y; float a = sin(tm * 7 + at * 9 + (q.z > 0 ? 0 : 2.4)) * .38; float2 v = q.xy - float2(at, -.02), w = m.xy; Turn(v, a); Turn(w, a); q.xy = v + float2(at, -.02); m.xy = w; }
            if (mode == 1 || mode == 2) at = _Body.y;
            float wave = fx * .050; q.y += sin(tm * 9 - q.x * 16 + q.z * 9) * wave; q.z += cos(tm * 7.3 - q.x * 13 + q.y * 11) * wave * .8;
            float over = min(0, at); at = max(at, 0); float4 p; float3 f, u, r; Bone(at, p, f, u, r); float along = mode >= 1 ? q.x - at : over + max(0, q.x - _Body.y);
            thick = p.w; n = normalize(f * m.x + u * m.y + r * m.z); return p.xyz + (f * along + u * q.y + r * q.z) * p.w;
        }
        ENDHLSL

        Pass
        {
            Name "Paint"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 uv : TEXCOORD2; };
            V vert(A i) { V o; float3 n, q = Bend(i, n); o.w = TransformObjectToWorld(q); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(n); o.uv = float3(i.uv, i.ol.y); return o; }
            // Cartoon.shader랑 같음
            float3 Film(float3 y) { y = max(lerp(dot(y, float3(.2126, .7152, .0722)).xxx, y, _Vivid), 0); y = min(pow(max(y, 1e-4), .75), .945); float3 a = 2.51 - 2.43 * y, b = .03 - .59 * y; float3 x = (sqrt(b * b + .56 * a * y) - b) / (2 * a) * _Gain; return .18 * pow(max(x, 1e-5) / .18, 1 / 1.14) / 1.414; }
            half4 frag(V i, bool front : SV_IsFrontFace) : SV_Target
            {
                half3 lit = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).rgb, shade = SAMPLE_TEXTURE2D(_ShadeMap, sampler_BaseMap, i.uv.xy).rgb; float3 n = normalize(i.n), v = GetWorldSpaceNormalizeViewDir(i.w); if (!front) n = -n;
                // 빛은 늘 카메라 왼쪽 위에서. 그래야 어느 쪽을 봐도 만화영화처럼 두 톤이 갈림
                float3 l = normalize(UNITY_MATRIX_V[1].xyz * .85 - UNITY_MATRIX_V[0].xyz * .45 + v * .35); float x = dot(n, l) * .5 + .5, e = max(.010, fwidth(x) * .7), k = smoothstep(i.uv.z - e, i.uv.z + e, x); half3 c = lerp(shade, lit, k);
                float r = 1 - saturate(dot(n, v)), g = max(.02, fwidth(r)); c = lerp(c, _Rim.rgb, smoothstep(.70 - g, .70 + g, r) * step(dot(n, UNITY_MATRIX_V[0].xyz), -.25) * .85); return half4(Film(c), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Line"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(A i) : SV_POSITION { float3 n, q = Bend(i, n), w = TransformObjectToWorld(q); float px = 2 * abs(TransformWorldToView(w).z) / (abs(UNITY_MATRIX_P._m11) * _ScreenParams.y); w += TransformObjectToWorldNormal(n) * i.ol.x * thick * max(_LineWidth, _LinePixels * px); return TransformWorldToHClip(w); }
            half4 frag() : SV_Target { return half4(_LineColor.rgb, 1); }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            Cull Off ColorMask R
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(A i) : SV_POSITION { float3 n; return TransformObjectToHClip(Bend(i, n)); }
            half frag(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; float3 n; o.p = TransformObjectToHClip(Bend(i, n)); o.n = TransformObjectToWorldNormal(n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
