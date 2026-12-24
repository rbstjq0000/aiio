// 사람 칠하기. 밝은 색, 그늘 색 두 장만 쓰고 뒤집은 껍데기로 테두리를 두름
// 모델에 같이 들어온 것: uv0 색 자리, uv1 얼굴 그림 자리, uv2 (테두리 굵기, 그늘 문턱). folk.py의 dress()가 넣음
Shader "Makcha/Cartoon"
{
    Properties
    {
        [MainTexture] _BaseMap ("밝은 색", 2D) = "white" {}
        _ShadeMap ("그늘 색", 2D) = "gray" {}
        _FaceMap ("얼굴", 2D) = "black" {}
        _BlinkMap ("눈 감은 얼굴", 2D) = "black" {}
        [HDR] _LitTint ("밝은 데 빛깔", Color) = (1,1,1,1)
        [HDR] _ShadeTint ("그늘 빛깔", Color) = (1,1,1,1)
        _FaceShade ("얼굴 그림 그늘", Color) = (.78,.60,.65,1)
        _LineColor ("테두리", Color) = (.2,.133,.122,1)
        _LineWidth ("테두리 굵기(m)", Float) = .0025
        _LinePixels ("테두리 최소 굵기(점)", Float) = 1.3
        _Gain ("화면 색 되돌리기", Float) = 1.5
        _Vivid ("진하기", Range(0,2)) = 1.25
        _Blink ("눈 감기", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_ShadeMap); TEXTURE2D(_FaceMap); SAMPLER(sampler_FaceMap); TEXTURE2D(_BlinkMap);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _LitTint, _ShadeTint, _FaceShade, _LineColor; float _LineWidth, _LinePixels, _Gain, _Vivid, _Blink;
        CBUFFER_END
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float2 face : TEXCOORD1; float2 ol : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID };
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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float4 uv : TEXCOORD2; float2 k : TEXCOORD3; UNITY_VERTEX_OUTPUT_STEREO };

            V vert(A i)
            {
                V o = (V)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n);
                o.uv = float4(i.uv, i.face); o.k = float2(i.ol.y, ComputeFogFactor(o.p.z)); return o;
            }

            // 화면에 마지막으로 입히는 밝기(+.5)·대비(14)·필름 색(ACES)을 거꾸로 풀어 둠. 그래야 그린 색이 그대로 나옴. BuildSuper.Post()를 바꾸면 여기도 맞출 것
            float3 Film(float3 y) { y = max(lerp(dot(y, float3(.2126, .7152, .0722)).xxx, y, _Vivid), 0); y = min(pow(max(y, 1e-4), .75), .945); float3 a = 2.51 - 2.43 * y, b = .03 - .59 * y; float3 x = (sqrt(b * b + .56 * a * y) - b) / (2 * a) * _Gain; return .18 * pow(max(x, 1e-5) / .18, 1 / 1.14) / 1.414; }

            half4 frag(V i, bool front : SV_IsFrontFace) : SV_Target
            {
                half3 lit = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).rgb, shade = SAMPLE_TEXTURE2D(_ShadeMap, sampler_BaseMap, i.uv.xy).rgb;
                half4 f = lerp(SAMPLE_TEXTURE2D(_FaceMap, sampler_FaceMap, i.uv.zw), SAMPLE_TEXTURE2D(_BlinkMap, sampler_FaceMap, i.uv.zw), step(.5, _Blink));
                lit = lerp(lit, f.rgb, f.a); shade = lerp(shade, f.rgb * _FaceShade.rgb, f.a);
                float3 n = normalize(i.n); if (!front && i.k.x > .2) n = -n;
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w), i.w, half4(1, 1, 1, 1), true, false);
                half x = saturate(dot(n, l.direction)) * smoothstep(.25, .75, l.shadowAttenuation), e = max(.012, fwidth(x) * .7);
                half3 c = Film(lerp(shade * _ShadeTint.rgb, lit * _LitTint.rgb, smoothstep(i.k.x - e, i.k.x + e, x)));
                return half4(MixFog(c, i.k.y), 1);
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
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            struct V { float4 p : SV_POSITION; float fog : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };

            V vert(A i)
            {
                V o = (V)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 w = TransformObjectToWorld(i.p.xyz); float px = 2 * (unity_OrthoParams.w > .5 ? 1 : abs(TransformWorldToView(w).z)) / (abs(UNITY_MATRIX_P._m11) * _ScreenParams.y);
                w += TransformObjectToWorldNormal(i.n) * i.ol.x * max(_LineWidth, _LinePixels * px); o.p = TransformWorldToHClip(w); o.fog = ComputeFogFactor(o.p.z); return o;
            }

            half4 frag(V i) : SV_Target { return half4(MixFog(_LineColor.rgb, i.fog), 1); }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            Cull Off ColorMask 0
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection, _LightPosition;

            float4 vert(A i) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(i); float3 w = TransformObjectToWorld(i.p.xyz), n = TransformObjectToWorldNormal(i.n);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 d = normalize(_LightPosition - w);
                #else
                float3 d = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(w, n, d)));
            }

            half4 frag() : SV_Target { return 0; }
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
            float4 vert(A i) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(i); return TransformObjectToHClip(i.p.xyz); }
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
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.p = TransformObjectToHClip(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
