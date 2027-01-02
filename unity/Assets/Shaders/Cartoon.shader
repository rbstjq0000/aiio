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
        _PaintMap ("볼에 그린 그림", 2D) = "black" {}
        _OtM ("옷 자리", 2D) = "black" {}
        _OtP ("옷 무늬", 2D) = "black" {}
        _OtA ("윗옷. a가 1이면 칠함", Color) = (0,0,0,0)
        _OtB ("무늬. a는 몇 번 무늬", Color) = (0,0,0,0)
        _OtC ("바지", Color) = (0,0,0,0)
        _OtH ("머리", Color) = (0,0,0,0)
        _OtHb ("머리 그림 밝기", Float) = .18
        _Paint ("볼에 그림 있음", Range(0,1)) = 0
        [HDR] _LitTint ("밝은 데 빛깔", Color) = (1,1,1,1)
        [HDR] _ShadeTint ("그늘 빛깔", Color) = (1,1,1,1)
        _FaceShade ("얼굴 그림 그늘", Color) = (.78,.60,.65,1)
        _LineColor ("테두리", Color) = (.2,.133,.122,1)
        _LineWidth ("테두리 굵기(m)", Float) = .0025
        _LinePixels ("테두리 최소 굵기(점)", Float) = 1.3
        _Gain ("화면 색 되돌리기", Float) = 1.5
        _Vivid ("진하기", Range(0,2)) = 1.25
        _Blink ("눈 감기", Range(0,1)) = 0
        _Flush ("얼굴 빨개짐", Range(0,1)) = 0
        _Powder ("얼굴에 묻은 밀가루", Range(0,1)) = 0
        _Ga ("비침", Range(0,1)) = 0
        [HideInInspector] _UyuA ("", Vector) = (0,0,0,0)
        [HideInInspector] _UyuB ("", Vector) = (0,1,0,0)
        [HideInInspector] _UyuC ("", Vector) = (0,0,1,0)
        [HideInInspector] _Sum ("", Vector) = (0,0,0,0)
        [HideInInspector] _BagA ("", Vector) = (0,0,0,0)
        [HideInInspector] _BagB ("", Vector) = (0,1,0,1.2)
        [Toggle(_CROWD)] _Crowd ("응원석", Float) = 0
        [HideInInspector] _Dari0 ("", Vector) = (0,0,0,0)
        [HideInInspector] _Dari1 ("", Vector) = (0,0,0,0)
        [HideInInspector] _DariD0 ("", Vector) = (0,0,0,0)
        [HideInInspector] _DariD1 ("", Vector) = (0,0,0,0)
        [HideInInspector] _DariN0 ("", Vector) = (0,0,0,0)
        [HideInInspector] _DariN1 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiA0 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiA1 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiA2 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiA3 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiD0 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiD1 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiD2 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiD3 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiN0 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiN1 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiN2 ("", Vector) = (0,0,0,0)
        [HideInInspector] _MadiN3 ("", Vector) = (0,0,0,0)
        [HideInInspector] _Jeop ("", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap); TEXTURE2D(_ShadeMap); TEXTURE2D(_FaceMap); SAMPLER(sampler_FaceMap); TEXTURE2D(_BlinkMap); TEXTURE2D(_PaintMap); TEXTURE2D(_OtM); TEXTURE2D(_OtP); SAMPLER(sampler_OtM);
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST; half4 _LitTint, _ShadeTint, _FaceShade, _LineColor; float _LineWidth, _LinePixels, _Gain, _Vivid, _Blink, _Flush, _Powder, _Paint, _Crowd, _Ga; float4 _Dari0, _Dari1, _DariD0, _DariD1, _DariN0, _DariN1, _MadiA0, _MadiA1, _MadiA2, _MadiA3, _MadiD0, _MadiD1, _MadiD2, _MadiD3, _MadiN0, _MadiN1, _MadiN2, _MadiN3, _Jeop; half4 _OtA, _OtB, _OtC, _OtH; float _OtHb; float4 _UyuA, _UyuB, _UyuC, _BagA, _BagB, _Sum;      // 허벅지 둘(Otjarak): 엉덩이 자리랑 든 정도, 뻗은 쪽이랑 길이, 윗면이 보는 쪽이랑 사람 크기
        CBUFFER_END
        // 온 장면에 같이 쓰는 것. ChJip이 넣음. _Wind 머리 한가운데랑 세기, _WindDir 바람 쪽이랑 시간. _Dark 곱하는 색이랑 정도, _Torch 손전등 자리랑 세기, _TorchDir 비추는 쪽이랑 좁은 정도
        float4 _Wind, _WindDir, _Dark, _Torch, _TorchDir; float _Flat, _OtKkeum;      // _Flat 흐린 날. 해 그늘 대신 위가 밝고 아래가 살짝 어둡게
        // 머리카락 끝이 바람 부는 쪽으로 밀리면서 물결침. 얼굴 앞쪽은 안 움직임
        float3 Blow(float3 w)
        {
            if (_Wind.w <= 0) return w; float3 d = w - _Wind.xyz; float r = length(d); float k = smoothstep(.30, .16, r) * smoothstep(-.05, .06, d.y + dot(d, _WindDir.xyz) * .4); if (k <= 0) return w; float t = _WindDir.w;
            float a = sin(t * 23 + d.x * 46 + d.z * 38) * .5 + sin(t * 37 - d.y * 52) * .3 + sin(t * 9 + d.x * 17) * .4; float up = saturate(-dot(d, _WindDir.xyz) * 9); return w + (_WindDir.xyz * (.012 + .016 * a) + float3(0, .010 + .014 * a + up * (.020 + .012 * a), 0)) * k * _Wind.w;
        }
        // 얼굴 잡아 늘리기(Uteum). _EolAt 잡은 자리랑 반지름, _EolBy 끌려간 만큼. 얼굴 앞면만 늘어나고 손이랑 머리카락은 그대로
        float4 _EolAt[14], _EolBy[14]; float _EolN;
        float3 Stretch(float3 w, float2 face)
        {
            if (_EolN < .5 || face.x <= 0) return w; float3 o = 0; for (int i = 0; i < (int)_EolN; i++) { float k = 1 - saturate(distance(w, _EolAt[i].xyz) / _EolAt[i].w); o += _EolBy[i].xyz * (k * k * (3 - 2 * k)); } return w + o;
        }
        // 화면을 가리는 사람은 점점이 비움(Garim.cs)
        void Bium(float4 p) { if (_Ga > .01) clip(1 - _Ga - frac(52.9829189 * frac(dot(p.xy, float2(.06711056, .00583715)))) * .98 - .01); }
        struct A
        {
            float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float2 face : TEXCOORD1; float2 ol : TEXCOORD2;
            #if defined(_CROWD)
            float3 up : TEXCOORD3; float3 clap : TEXCOORD4; float4 who : TEXCOORD5;
            #else
            float4 hem : TEXCOORD3; float3 jeop : TEXCOORD4;
            #endif
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        // 다리를 들면 윗옷 자락이 허벅지 위로 밀려 올라가고 무릎 쪽으로 조금 늘어짐. h는 (밀리는 정도, 허벅지 두께, 옆 두께)
        float3 Jarak(float3 w, float4 h)
        {
            if (h.x <= 0 || _Dari0.w + _Dari1.w <= 0) return w;
            for (int i = 0; i < 2; i++)
            {
                float4 J = i ? _Dari1 : _Dari0, D = i ? _DariD1 : _DariD0, N = i ? _DariN1 : _DariN0; if (J.w <= 0) continue;
                float3 q = w - J.xyz; float t = dot(q, D.xyz), a = dot(q, cross(N.xyz, D.xyz)), s = dot(q, N.xyz), R = h.y * N.w, Q = h.z * N.w, g = .006 * N.w;
                float k = h.x * J.w * smoothstep(-.05 * N.w, .015 * N.w, t) * (1 - smoothstep(D.w * 1.14, D.w * 1.46, t)) * (1 - smoothstep(Q * 1.06, Q * 1.42, abs(a)));      // 옆구리까지 같이 밀어야 티랑 바지가 톱니처럼 안 엇갈림
                float e = a / (Q * 1.16), x = s - R * pow(saturate(1 - e * e * e * e), .25) - .003 * N.w; w += (N.xyz * min(.5 * (sqrt(x * x + 4 * g * g) - x), .17 * N.w) + D.xyz * min(max(-x, 0) * .35, .03 * N.w)) * k;
            }
            return w;
        }
        // 옷 밀기 셋. 끄기는 전역 _OtKkeum = 1(Otjarak.kkeum). 끄면 자락만 밀고 결도 옛것
        // hem.w의 정수 자리가 끝단 번호(1, 2 소매 3, 4 바지. 홀수가 L 뼈), 소수 자리가 끝단에 가까운 정도. 이때 hem.y는 아래 마디 두께, hem.z는 허벅지 살 두께
        // 팔꿈치랑 무릎을 접으면 끝단이 팔뚝이랑 종아리에 밀려 위로 올라감
        float3 Soja(float3 w, float4 h)
        {
            if (h.w < 1) return w; int id = (int)floor(h.w + .001); float m = saturate(h.w - id); if (m <= .001) return w;
            float4 J = id == 1 ? _MadiA0 : id == 2 ? _MadiA1 : id == 3 ? _MadiA2 : _MadiA3, D = id == 1 ? _MadiD0 : id == 2 ? _MadiD1 : id == 3 ? _MadiD2 : _MadiD3, N = id == 1 ? _MadiN0 : id == 2 ? _MadiN1 : id == 3 ? _MadiN2 : _MadiN3; if (J.w <= 0) return w;
            float3 q = w - J.xyz; float t = dot(q, D.xyz), a = dot(q, cross(N.xyz, D.xyz)), s = dot(q, N.xyz), R = h.y * N.w, g = .004 * N.w, e = a / (R * 1.15);
            float k = m * J.w * smoothstep(-.012 * N.w, .020 * N.w, t) * (1 - smoothstep(D.w * .60, D.w * .90, t)) * (1 - smoothstep(R * 1.15, R * 1.55, abs(a)));
            float x = s - R * sqrt(saturate(1 - e * e)) - .003 * N.w; return w + N.xyz * min(.5 * (sqrt(x * x + 4 * g * g) - x), .050 * N.w) * k;
        }
        // 앉으면 반바지 통이 허벅지 위에 얹히고 밑은 살에 붙고 옆으로 조금 퍼짐. 몫은 jeop.z
        float3 Eonda(float3 w, float4 h, float3 j)
        {
            if (j.z <= 0 || h.w < 3) return w; bool o = h.w >= 4; float4 J = o ? _Dari1 : _Dari0, D = o ? _DariD1 : _DariD0, N = o ? _DariN1 : _DariN0; if (N.w <= 0) return w;
            float g = j.z * smoothstep(.55, .95, 1 - abs(D.y)) * smoothstep(0, .35, N.y); if (g <= 0) return w;
            float3 q = w - J.xyz, S = cross(N.xyz, D.xyz); float s = dot(q, N.xyz), a = dot(q, S), R = h.z * N.w, to = s > 0 ? max(s * .68, min(s, R + .006 * N.w)) : max(s, -(R + .010 * N.w)); return w + N.xyz * (to - s) * g + S * a * .10 * g;
        }
        float3 Mil(float3 w, float4 h, float3 j) { if (_OtKkeum < .5) w = Soja(Eonda(w, h, j), h); return Jarak(w, h); }
        // 밀린 다음 결. 둘레 두 점도 똑같이 밀어 보고 다시 셈. 뒤집히면 옛 결
        float3 Gyeol(float3 w, float3 p, float3 n, float4 h, float3 j)
        {
            if (_OtKkeum > .5 || h.x <= 0 && h.w < 1) return n; float e = .004; float3 T = normalize(cross(n, abs(n.y) < .9 ? float3(0, 1, 0) : float3(1, 0, 0))), B = cross(n, T), c = cross(Mil(w + T * e, h, j) - p, Mil(w + B * e, h, j) - p); float l = length(c);
            return l < e * e * .1 || dot(c, n) <= 0 ? n : normalize(lerp(n, c / l, .8));
        }
        // 응원석(BuildUn). 앉은 모양에 만세랑 손뼉 모양을 얹어 둔 것. up이 일어나서 만세, clap이 손뼉, who는 (사람마다 다른 수, 편, 가로 자리, 엉덩이 높이)
        // _Gw0이 청군, _Gw1이 백군: 신난 정도(0~1), 손뼉(0~1), 파도 자리(x), 파도 세기. _GwT는 손뼉 박자(1마다 한 번 짝)
        float4 _Gw0, _Gw1; float _GwT;
        float3 Where(A i)
        {
            #if defined(_CROWD)
            float4 g = i.who.y < .5 ? _Gw0 : _Gw1; float s = i.who.x, t = _Time.y; float up = saturate(max(smoothstep(s * .62, s * .62 + .36, g.x), g.w * smoothstep(1.9, .2, abs(i.who.z - g.z)))), beat = .5 + .5 * cos(6.2832 * (_GwT + (s - .5) * .05)), c = g.y * (1 - up) * (.42 + .58 * beat);
            float3 p = i.p.xyz + i.up * up + i.clap * c; float h = saturate((p.y - i.who.w) * 1.4), far = saturate(length(i.up) - .45);
            p.x += (sin(t * (1.1 + s * .6) + s * 31) * .016 + sin(t * (6.4 + s * 1.8) + s * 19) * up * (.012 + .055 * far)) * h; p.z += sin(t * .9 + s * 47) * .010 * h; p.y += abs(sin(t * (6.0 + s * 1.6) + s * 13)) * .085 * up * g.x - beat * .012 * c * h; return p;
            #else
            return i.p.xyz;
            #endif
        }
        // 바가지를 쓰면 삐죽한 머리가 그 안으로 눌림(Iyagi/DongGun.cs). _BagA 테두리 한가운데랑 안쪽 반지름, _BagB 위쪽이랑 높이 몫. 양갈래처럼 옆으로 나간 머리는 그대로
        float3 Nulleo(float3 w)
        {
            if (_BagA.w <= 0) return w; float3 q = w - _BagA.xyz; float h = dot(q, _BagB.xyz), r = length(q - _BagB.xyz * h), R = _BagA.w; if (h <= 0 || r > R * (_BagB.w < 0 ? 2 : 1.4) || h > R * 2.2) return w;
            float k = length(float2(r, h * _BagB.w)); return k > R ? _BagA.xyz + q * lerp(1, R / k, smoothstep(0, .012, h)) : w;
        }
        // 꾸미기에서 딴 머리를 얹으면 제 머리는 안 그림(_Sum.x). _Sum.y는 제 머리띠나 안경. 옷 자리 그림에서 파랑이 머리, 하늘색이 그것들. 자리를 NaN으로 두면 그 세모는 통째로 버려짐
        float3 Sumgi(float3 w, float2 uv)
        {
            if (_Sum.x + _Sum.y < .5) return w; half3 m = SAMPLE_TEXTURE2D_LOD(_OtM, sampler_OtM, uv, 0).rgb; if (m.r < .4 && m.b > .6 && (m.g > .5 ? _Sum.y > .5 : _Sum.x > .5)) w = asfloat(~0u).xxx; return w;
        }
        float3 Seda(A i)
        {
            float3 w = TransformObjectToWorld(Where(i));
            #if !defined(_CROWD)
            w = Sumgi(Nulleo(Mil(w, i.hem, i.jeop)), i.uv);
            #endif
            return w;
        }
        float3 Seda(A i, out float3 n)
        {
            float3 w = TransformObjectToWorld(Where(i)); n = TransformObjectToWorldNormal(i.n);
            #if !defined(_CROWD)
            float3 p = Mil(w, i.hem, i.jeop); n = Gyeol(w, p, n, i.hem, i.jeop); w = Sumgi(Nulleo(p), i.uv);
            #endif
            return w;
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
            #pragma shader_feature_local_vertex _CROWD
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float4 uv : TEXCOORD2; float2 k : TEXCOORD3; float2 j : TEXCOORD4; UNITY_VERTEX_OUTPUT_STEREO };

            V vert(A i)
            {
                V o = (V)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.w = Stretch(Blow(Seda(i, o.n)), i.face); o.p = TransformWorldToHClip(o.w);
                #if !defined(_CROWD)
                o.j = i.jeop.xy;
                #else
                o.j = 0;
                #endif
                o.uv = float4(i.uv, i.face); o.k = float2(i.ol.y, ComputeFogFactor(o.p.z)); return o;
            }

            // 화면에 마지막으로 입히는 밝기(+.5)·대비(14)·필름 색(ACES)을 거꾸로 풀어 둠. 그래야 그린 색이 그대로 나옴. BuildSuper.Post()를 바꾸면 여기도 맞출 것
            float3 Film(float3 y) { y = max(lerp(dot(y, float3(.2126, .7152, .0722)).xxx, y, _Vivid), 0); y = min(pow(max(y, 1e-4), .75), .945); float3 a = 2.51 - 2.43 * y, b = .03 - .59 * y; float3 x = (sqrt(b * b + .56 * a * y) - b) / (2 * a) * _Gain; return .18 * pow(max(x, 1e-5) / .18, 1 / 1.14) / 1.414; }

            // 우유 뒤집어쓴 것(DongUyu.cs). _UyuA 머리뼈 자리랑 얼마나, _UyuB 머리 위쪽, _UyuC 머리 앞쪽. 머리는 정수리부터 줄줄 흐르고 몸은 방울방울. x 우유, y 우유 둘레 그늘
            half2 Uyu(float3 w, float2 uv)
            {
                float k = saturate(_UyuA.w), d; float3 q = w - _UyuA.xyz; float h = dot(q, _UyuB.xyz); float3 f = q - _UyuB.xyz * h;
                if (h > .015) { float a = atan2(dot(f, cross(_UyuB.xyz, _UyuC.xyz)), dot(f, _UyuC.xyz)) * 1.7507, c = floor(a), u = abs(frac(a) - .5) * 2, s = frac(sin(c * 12.99 + 3.1) * 437.5) * (abs(c + .5) < 1 ? .35 : 1); d = h - (.225 - k * lerp(.050, .165, s) * sqrt(saturate(1 - u * u * 1.25)) - k * .030); }
                else { float2 g = uv * 21; float2 c = floor(g); d = -1; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { float2 o = c + float2(x, y); float3 s = frac(sin(float3(dot(o, float2(127.1, 311.7)), dot(o, float2(269.5, 183.3)), dot(o, float2(419.2, 371.9)))) * 43758.5); d = max(d, (s.z > .42 ? s.z * .92 : .16) * k * saturate(1.25 + h * .9) - length((o + s.xy - g) * (.85 + .3 * s.yx))); } float e2 = max(fwidth(d), 1e-5); return half2(smoothstep(-e2 * .5, e2 * .5, d), smoothstep(-.09 - e2, -.05, d)); }
                float e = max(fwidth(d), 1e-5); e = min(e, .006); return half2(smoothstep(-e * .5, e * .5, d), smoothstep(-.007 - e, -.003, d));
            }

            half4 frag(V i, bool front : SV_IsFrontFace) : SV_Target
            {
                Bium(i.p); half3 lit = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv.xy).rgb, shade = SAMPLE_TEXTURE2D(_ShadeMap, sampler_BaseMap, i.uv.xy).rgb;
                // 꾸미기(Moseup.cs). 옷 자리마다 고른 색으로. 깃이랑 단은 조금 어둡게
                if (_OtA.a + _OtC.a + _OtH.a > .5)
                {
                    half3 m = SAMPLE_TEXTURE2D(_OtM, sampler_OtM, i.uv.xy).rgb, p = SAMPLE_TEXTURE2D(_OtP, sampler_OtM, i.uv.xy).rgb, gn = half3(.80, .74, .82); m = smoothstep(.35, .65, m); half ot = m.r, dan = m.r * m.g, ba = m.g * (1 - m.r) * (1 - m.b), me = m.b * (1 - m.r) * (1 - m.g);
                    half mu = _OtB.a > 2.5 ? p.b : _OtB.a > 1.5 ? p.g : _OtB.a > .5 ? p.r : 0; half3 a = lerp(_OtA.rgb, _OtB.rgb, smoothstep(.35, .65, mu) * (1 - dan)); a *= 1 - .22 * dan; ot *= _OtA.a; ba *= _OtC.a; half h = clamp(dot(lit, half3(.3, .59, .11)) / max(pow(_OtHb, 2.2), .004), .55, 2.2); half3 hs = _OtH.rgb * lerp(1, h, .55); me *= _OtH.a;
                    lit = lerp(lerp(lerp(lit, a, ot), _OtC.rgb, ba), hs, me); shade = lerp(lerp(lerp(shade, a * gn, ot), _OtC.rgb * gn, ba), hs * half3(.70, .64, .70), me);
                }
                half4 f = lerp(SAMPLE_TEXTURE2D(_FaceMap, sampler_FaceMap, i.uv.zw), SAMPLE_TEXTURE2D(_BlinkMap, sampler_FaceMap, i.uv.zw), step(.5, _Blink));
                lit = lerp(lit, f.rgb, f.a); shade = lerp(shade, f.rgb * _FaceShade.rgb, f.a);
                if (_Paint > .5) { half4 q = SAMPLE_TEXTURE2D(_PaintMap, sampler_FaceMap, i.uv.zw); q.a *= step(.001, i.uv.z); lit = lerp(lit, q.rgb, q.a); shade = lerp(shade, q.rgb * _FaceShade.rgb, q.a); }
                { half r = _Flush * step(.001, i.uv.z) * smoothstep(1.02, .45, i.uv.w); lit *= lerp(half3(1, 1, 1), half3(1.02, .66, .60), r); shade *= lerp(half3(1, 1, 1), half3(1.02, .66, .62), r); }
                if (_Powder > 0) { half2 q = i.uv.zw; half b = frac(sin(dot(floor(q * 46), half2(12.99, 78.23))) * 43758.5), r = step(.001, i.uv.z) * smoothstep(1.02 - .62 * _Powder, .86 - .72 * _Powder, distance(q, half2(.5, .30)) * 1.25 + (b - .5) * .16) * saturate(_Powder * 1.6); lit = lerp(lit, half3(.99, .98, .96), r * .93); shade = lerp(shade, half3(.86, .83, .88), r * .93); }
                // 물풍선 맞아 젖은 옷(_UyuA.w가 음수). 젖은 데만 진해지고 마르면서 얼룩이 줄어듦
                if (_UyuA.w < -.01) { float2 q = i.uv.xy; half3 m = smoothstep(.35, .65, SAMPLE_TEXTURE2D(_OtM, sampler_OtM, q).rgb); float n = .5 + .27 * sin(q.x * 47 + 2.1 * sin(q.y * 31)) + .21 * sin(q.y * 53 + 2.3 * sin(q.x * 37)); half j = smoothstep(0, .05, -_UyuA.w * 1.12 - n) * saturate(m.r + m.g + m.b * .55); half3 jj = lerp(half3(1, 1, 1), half3(.56, .60, .69), j); lit *= jj; shade *= jj; }
                if (_UyuA.w > .01) { half2 u = Uyu(i.w, i.uv.xy); lit = lerp(lerp(lit, half3(.66, .68, .78), u.y), half3(1, .995, .965), u.x); shade = lerp(lerp(shade, half3(.52, .52, .64), u.y), half3(.84, .84, .92), u.x); }
                float3 n = normalize(i.n); if (!front && i.k.x > .2) n = -n;
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w), i.w, half4(1, 1, 1, 1), true, false);
                half x = saturate(dot(n, l.direction)) * smoothstep(.25, .75, l.shadowAttenuation), e = max(.012, fwidth(x) * .7);
                half on = smoothstep(i.k.x - e, i.k.x + e, x); if (_Flat > 0) on = lerp(on, .34 + .56 * smoothstep(-.85, .55, n.y), _Flat);
                // 숙이거나 쪼그리면 배에 접힌 줄 셋. 가로로 살짝 처지고 옆구리에서 가늘어짐
                half jul = 0; if (_Jeop.x * i.j.y > .01 && _OtKkeum < .5) { float y = i.j.x, f = max(fwidth(y), 1e-5), d = abs(frac(y / .040) - .5) * .040, r = lerp(.0012, .0034, _Jeop.x) * i.j.y; jul = (1 - smoothstep(r, r + f, d)) * _Jeop.x * saturate(i.j.y * 1.5) * saturate(2 - f / .006); on *= 1 - .9 * jul; }
                half3 c = Film(lerp(shade * _ShadeTint.rgb * (1 - .10 * jul), lit * _LitTint.rgb, on));
                if (_Dark.w > 0) { half3 lamp = 0; if (_Torch.w > 0) { float3 q = _Torch.xyz - i.w; float far = length(q); q /= max(far, 1e-3); half s = smoothstep(.02, .10, dot(n, q)) * smoothstep(_TorchDir.w, _TorchDir.w + .12, dot(-q, _TorchDir.xyz)) * _Torch.w / (.35 + far * far * 5); lamp = Film(lit * half3(1, .93, .76)) * min(s, 1.25); } c = lerp(c, c * _Dark.rgb + lamp, _Dark.w); }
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
            #pragma shader_feature_local_vertex _CROWD
            #pragma fragment frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            struct V { float4 p : SV_POSITION; float fog : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };

            V vert(A i)
            {
                V o = (V)0; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 n, w = Stretch(Blow(Seda(i, n)), i.face); float px = 2 * (unity_OrthoParams.w > .5 ? 1 : abs(TransformWorldToView(w).z)) / (abs(UNITY_MATRIX_P._m11) * _ScreenParams.y);
                w += n * i.ol.x * max(_LineWidth, _LinePixels * px); o.p = TransformWorldToHClip(w); o.fog = ComputeFogFactor(o.p.z); return o;
            }

            half4 frag(V i) : SV_Target { Bium(i.p); return half4(MixFog(_LineColor.rgb * lerp(1, _Dark.rgb, _Dark.w), i.fog), 1); }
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
            #pragma shader_feature_local_vertex _CROWD
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            float3 _LightDirection, _LightPosition;

            float4 vert(A i) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(i); float3 w = Seda(i), n = TransformObjectToWorldNormal(i.n);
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
            #pragma shader_feature_local_vertex _CROWD
            #pragma fragment frag
            float4 vert(A i) : SV_POSITION { UNITY_SETUP_INSTANCE_ID(i); return TransformWorldToHClip(Seda(i)); }
            half frag(float4 p : SV_POSITION) : SV_Target { Bium(p); return p.z; }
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
            #pragma shader_feature_local_vertex _CROWD
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); o.p = TransformWorldToHClip(Seda(i, o.n)); return o; }
            half4 frag(V i) : SV_Target { Bium(i.p); return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
