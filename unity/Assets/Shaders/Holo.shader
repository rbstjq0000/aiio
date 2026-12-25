// 상상 속 사신. 팽이에서 솟는 홀로그램. 두 톤 만화 색 위에 빛나는 가장자리, 가로 줄, 아래에서 위로 그려지는 선(_Cut)
// _BEND가 켜지면(청룡) 곧게 편 모델을 뼈대 점 96개를 따라 휘게 함. 백호는 진짜 뼈를 씀
// 모델에 같이 들어온 것: uv1 (0 몸 1 머리 2 턱 3 다리 + 나부끼는 정도, 다리 뿌리 자리), uv2 (테두리 굵기, 그늘 문턱). blender/sasin.py가 넣음
// _Z가 켜진 재질은 깊이만 먼저 찍음. 그래야 비쳐 보여도 속이 안 겹쳐 보임
Shader "Makcha/Holo"
{
    Properties
    {
        [MainTexture] _BaseMap ("밝은 색", 2D) = "white" {}
        _ShadeMap ("그늘 색. 밝은 색이랑 같은 데는 빛남", 2D) = "gray" {}
        [HDR] _Tint ("빛 색", Color) = (.25,.80,1,1)
        _LineColor ("테두리", Color) = (.01,.02,.07,1)
        _LineWidth ("테두리 굵기(m)", Float) = .0016
        _LinePixels ("테두리 최소 굵기(점)", Float) = 1.8
        _Gain ("화면 색 되돌리기", Float) = 1.5
        _Wash ("빛에 물든 정도", Range(0,1)) = 1
        _Cut ("여기까지 그려짐(세계 높이)", Float) = 99
        _Low ("솟는 자리 높이", Float) = 0
        _Glitch ("지직거림", Range(0,1)) = 0
        _Ink ("0 보통, 1 검은 그림자, 2 흰 그림자", Float) = 0
        _Clock ("시계", Float) = 0
        [Toggle(_BEND)] _Bendy ("휨", Float) = 0
        _ColorOut ("색 찍기", Float) = 15
        _ZOut ("깊이 찍기", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+11" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_ShadeMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _LineColor, _Tint; float _LineWidth, _LinePixels, _Gain, _Wash, _Cut, _Low, _Glitch, _Ink, _Clock, _Bendy, _ColorOut, _ZOut;
        CBUFFER_END
        #define N 96
        // 자리, 가는 쪽, 등 쪽. w는 그 자리에서 몸이 얼마나 나왔나(0이면 팽이 속)
        float4 _P[N], _F[N], _U[N]; float4 _Body;      // 머리 쪽 부호, 몸 길이, 입 벌린 각도
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float2 way : TEXCOORD1; float2 ol : TEXCOORD2; };
        float H(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
        void Turn(inout float2 v, float a) { float s, c; sincos(a, s, c); v = float2(v.x * c - v.y * s, v.x * s + v.y * c); }
        void Bone(float f, out float4 p, out float3 fw, out float3 u, out float3 r)
        {
            float i = clamp(f / _Body.y, 0, 1) * (N - 1), k = floor(min(i, N - 2)), t = i - k; p = lerp(_P[k], _P[k + 1], t); fw = normalize(lerp(_F[k].xyz, _F[k + 1].xyz, t)); u = lerp(_U[k].xyz, _U[k + 1].xyz, t); u = normalize(u - fw * dot(u, fw)); r = cross(u, fw);
        }
        // 모델 자리랑 결을 세계로. thick은 가늘어진 만큼(테두리도 같이 가늘게)
        void Place(A i, out float3 w, out float3 n, out float thick)
        {
            float mode = floor(i.way.x + .001), fx = frac(i.way.x + .001) / .9, tm = _Clock; thick = 1;
            #if _BEND
            float s = _Body.x; float3 q = float3(i.p.x * s, i.p.y, -i.p.z * s), m = float3(i.n.x * s, i.n.y, -i.n.z * s); float at = q.x;
            if (mode == 2) { float2 c = float2(_Body.y + .038, -.020), v = q.xy - c, x = m.xy; Turn(v, -_Body.z); Turn(x, -_Body.z); q.xy = v + c; m.xy = x; }
            if (mode == 3) { at = i.way.y; float a = sin(tm * 6 + at * 9 + (q.z > 0 ? 0 : 2.4)) * .34; float2 v = q.xy - float2(at, -.02), x = m.xy; Turn(v, a); Turn(x, a); q.xy = v + float2(at, -.02); m.xy = x; }
            if (mode == 1 || mode == 2) at = _Body.y;
            q.y += sin(tm * 8 - q.x * 14 + q.z * 9) * fx * .060; q.z += cos(tm * 6.3 - q.x * 12 + q.y * 11) * fx * .045;
            float over = min(0, at); at = max(at, 0); float4 p; float3 f, u, r; Bone(at, p, f, u, r); float along = mode >= 1 ? q.x - at : over + max(0, q.x - _Body.y);
            thick = p.w; n = TransformObjectToWorldNormal(normalize(f * m.x + u * m.y + r * m.z)); w = TransformObjectToWorld(p.xyz + (f * along + u * q.y + r * q.z) * p.w);
            #else
            w = TransformObjectToWorld(i.p.xyz); n = TransformObjectToWorldNormal(i.n); w += float3(0, sin(tm * 8 + w.x * 11 + w.z * 9), 0) * fx * .055 + UNITY_MATRIX_V[0].xyz * cos(tm * 6.3 + w.y * 13) * fx * .035;
            #endif
            float row = floor(w.y * 34 + floor(tm * 22) * 7), g = H(float2(row, floor(tm * 22))); w += UNITY_MATRIX_V[0].xyz * (g > .62 ? g - .8 : 0) * _Glitch * .55;
        }
        void Clip(float3 w) { clip(_Cut + (H(floor(w.xz * 70)) - .5) * .05 - w.y); }
        // Cartoon.shader랑 같음. 화면 보정을 거꾸로 풀어서 그린 색 그대로 나오게
        float3 Film(float3 y) { y = max(lerp(dot(y, float3(.2126, .7152, .0722)).xxx, y, 1.25), 0); y = min(pow(max(y, 1e-4), .75), .945); float3 a = 2.51 - 2.43 * y, b = .03 - .59 * y; float3 x = (sqrt(b * b + .56 * a * y) - b) / (2 * a) * _Gain; return .18 * pow(max(x, 1e-5) / .18, 1 / 1.14) / 1.414; }
        ENDHLSL

        Pass
        {
            Name "Paint"
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite [_ZOut] ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorOut]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _BEND
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 uv : TEXCOORD2; };
            V vert(A i) { V o; float k; Place(i, o.w, o.n, k); o.p = TransformWorldToHClip(o.w); o.uv = float3(i.uv, i.ol.y); return o; }
            half4 frag(V i, bool front : SV_IsFrontFace) : SV_Target
            {
                Clip(i.w); if (_Ink > .5) return half4(_Ink > 1.5 ? float3(3, 3, 3) : 0, 1);
                half3 lit = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).rgb, shade = SAMPLE_TEXTURE2D(_ShadeMap, sampler_BaseMap, i.uv.xy).rgb; float3 n = normalize(i.n), v = GetWorldSpaceNormalizeViewDir(i.w); if (!front) n = -n; float up = i.w.y - _Low;
                float glow = (1 - smoothstep(.02, .07, dot(abs(lit - shade), 1))) * smoothstep(.10, .30, max(lit.r, max(lit.g, lit.b)));
                float3 l = normalize(UNITY_MATRIX_V[1].xyz * .85 - UNITY_MATRIX_V[0].xyz * .45 + v * .35); float x = dot(n, l) * .5 + .5, e = max(.010, fwidth(x) * .7), k = smoothstep(i.uv.z - e, i.uv.z + e, x); half3 c = lerp(shade, lit, k);
                float br = (frac(up * .55 - _Clock * .55) - .5) * 14, rim = pow(1 - saturate(dot(n, v)) + 1e-4, 2.4), scan = .5 + .5 * sin((i.w.y - _Clock * .10) * 520), bar = exp(-br * br), beat = .85 + .15 * sin(_Clock * 9 - up * 7);
                c = lerp(c, c * _Tint.rgb * 1.25 + _Tint.rgb * .05, .30 * _Wash); c *= lerp(.84, 1.06, scan); float3 o = Film(min(c, 1)); o += _Tint.rgb * (rim * .55 * _Wash + bar * .16) + lit * glow * beat * 1.15;
                float edge = smoothstep(.10, 0, _Cut - i.w.y); o += (_Tint.rgb + .5) * edge * 2.6; return half4(clamp(o, 0, 12), lerp(.45, .95, saturate(up * 3.2)) * (1 - .10 * (1 - scan)));
            }
            ENDHLSL
        }

        Pass
        {
            Name "Line"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front ZWrite [_ZOut] ColorMask [_ColorOut]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _BEND
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(A i) { V o; float3 n; float k; Place(i, o.w, n, k); float px = 2 * abs(TransformWorldToView(o.w).z) / (abs(UNITY_MATRIX_P._m11) * _ScreenParams.y); o.w += n * i.ol.x * k * max(_LineWidth, _LinePixels * px); o.p = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i) : SV_Target { Clip(i.w); if (_Ink > 1.5) return half4(3, 3, 3, 1); return half4(_LineColor.rgb, 1); }
            ENDHLSL
        }
    }
}
