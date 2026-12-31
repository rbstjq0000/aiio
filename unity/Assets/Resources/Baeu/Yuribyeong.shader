// 보리차 든 두꺼운 유리병. 눈에서 나간 빛이 병 속을 지나가는 길을 짧게 따라가서, 지나온 보리차만큼 물들이고 뒤에 있는 것을 휘어 보이게 함
// 병 모양(Pok)은 Naengjang.cs의 At이랑 같아야 함. 뒤 그림은 카메라가 떠 둔 것(_CameraOpaqueTexture)을 씀
Shader "Makcha/Yuribyeong"
{
    Properties { _Myeon("물 높이", Vector) = (0,1,0,0) _Mul("보리차가 먹는 빛", Vector) = (8,22,64,0) _Dot("울퉁불퉁", Float) = 1 _Chang("비치는 창 밝기", Float) = 1 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Cull Back ZWrite On
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            CBUFFER_START(UnityPerMaterial) float4 _Myeon, _Mul; float _Dot, _Chang; CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 c : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 o : TEXCOORD2; float2 uv : TEXCOORD3; };
            V Vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.c = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.o = i.p.xyz; o.uv = i.uv; return o; }
            // 높이마다 (반폭, 반두께, 네모난 정도)
            float3 Pok(float y)
            {
                float3 r = lerp(float3(.0500, .0330, 3.6), float3(.0590, .0405, 4.4), smoothstep(0, .013, y)); r.xy *= lerp(.955, 1, saturate(y / .15));
                float t = saturate((y - .156) / .066), f = t < .34 ? t * t / .4794 : t < .75 ? (t - .17) / .705 : 1 - (1 - t) * (1 - t) / .3525; return lerp(r, float3(.0245, .0245, 2), f);
            }
            float So(float3 p) { float3 r = Pok(p.y); float k = pow(pow(abs(p.x) / r.x, r.z) + pow(abs(p.z) / r.y, r.z), 1 / r.z) - 1; return max(k * r.y, max(-p.y, p.y - .243)); }
            float3 Myeon(float3 p) { const float e = .0008; return normalize(float3(So(p + float3(e,0,0)) - So(p - float3(e,0,0)), So(p + float3(0,e,0)) - So(p - float3(0,e,0)), So(p + float3(0,0,e)) - So(p - float3(0,0,e))) + 1e-6); }
            float2 Ran(float2 p) { p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3))); return frac(sin(p) * 43758.5453); }
            // 물방울 맺힌 듯한 울퉁불퉁. 크기도 자리도 제각각. 기울기만 돌려줌
            float2 Ul(float2 g) { float2 c = floor(g), f = g - c, o = 0; for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) { float2 q = float2(x, y), r = Ran(c + q); float R = .30 + .42 * r.x; float2 d = f - q - .15 - .7 * Ran(c + q + 7.3); d.x *= .8 + .5 * r.y; float k = saturate(1 - dot(d, d) / (R * R)); o += d / R * k * k * 2.2; } return o; }
            // 부엌에서 비치는 것: 살 두 줄 있는 창, 천장, 어두운 바닥. 날카롭게 비쳐야 유리로 보임
            float3 Bichim(float3 r)
            {
                float3 c = lerp(float3(.10, .09, .075), float3(.52, .50, .45), smoothstep(-.25, .75, r.y)); float3 w = normalize(float3(-.42, .46, -.78)), x = normalize(cross(float3(0,1,0), w)), y = cross(w, x); float z = dot(r, w); float2 q = float2(dot(r, x), dot(r, y)) / max(z, .01);
                float in_ = z > 0 ? smoothstep(.40, .26, abs(q.x)) * smoothstep(.40, .24, abs(q.y)) : 0; float sal = lerp(.45, 1, smoothstep(.012, .055, abs(q.x))); c += in_ * sal * float3(3.6, 3.9, 4.1);
                float3 w2 = normalize(float3(.85, .30, .30)); float z2 = dot(r, w2); float2 q2 = float2(dot(r, normalize(cross(float3(0,1,0), w2))), r.y - w2.y) / max(z2, .01); c += (z2 > 0 ? smoothstep(.13, .10, abs(q2.x)) * smoothstep(.62, .55, abs(q2.y)) : 0) * float3(1.5, 1.4, 1.2); return c;
            }
            float3 Dwi(float2 uv) { return SampleSceneColor(clamp(uv, .002, .998)); }
            half4 Frag(V i) : SV_Target
            {
                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w)); bool ap = i.uv.x > .5; float2 g = (ap ? i.o.xy : i.o.zy) / .0052; float2 ul = Ul(g) * i.uv.y * _Dot;
                float3 sx = TransformObjectToWorldDir(ap ? float3(1,0,0) : float3(0,0,1)), sy = TransformObjectToWorldDir(float3(0,1,0)); float2 mul_ = float2(sin(i.o.y * 61 + i.o.x * 38) + .6 * sin(i.o.y * 133 - i.o.z * 90), sin(i.o.x * 74 + i.o.y * 47 + 1.3) + .5 * sin(i.o.y * 171 + 2)) * .022; float3 nb = normalize(n + (sx * ul.x + sy * ul.y) * .34 + sx * mul_.x + sy * mul_.y);
                float nv = saturate(dot(n, v)), amb = saturate(dot(SampleSH(float3(0,1,0)), .333) * 1.15 + .28); float3 ro = i.o, view = -v;
                // 유리에 들어가며 꺾인 다음 병 속을 지나감
                float3 rd = refract(view, nb, 1 / 1.36); if (dot(rd, rd) < .01) rd = view; float3 od = normalize(TransformWorldToObjectDir(rd)); float t = .003; [loop] for (int k = 0; k < 26; k++) { float s = So(ro + od * t); if (s > 0) break; t += clamp(-s * .85, .0016, .012); } bool mok = i.o.y > .226;
                float3 q = ro + od * t, wq = TransformObjectToWorld(q); float3 nq = TransformObjectToWorldNormal(Myeon(ro + od * (t - .001)));
                // 길 가운데 물에 잠긴 만큼
                float d0 = dot(_Myeon.xyz, i.w) - _Myeon.w, d1 = dot(_Myeon.xyz, wq) - _Myeon.w; float all = length(wq - i.w), L = d0 < 0 && d1 < 0 ? all : d0 > 0 && d1 > 0 ? 0 : all * (d0 < 0 ? d0 / (d0 - d1) : d1 / (d1 - d0)); if (mok) L = 0; bool teum = d0 * d1 < 0 && !mok;
                // 나가며 한 번 더 꺾임. 물이 차면 돋보기처럼 뒤가 좌우로 뒤집힘
                float ior = L > .001 ? 1.33 : 1.08; float3 out_ = refract(rd, -nq, ior); bool gat = dot(out_, out_) < .01; if (gat) out_ = reflect(rd, -nq); float3 far = wq + out_ * lerp(.10, .22, saturate(L * 20)); float4 hc = TransformWorldToHClip(far); float2 uv; { float4 sp = ComputeScreenPos(hc); uv = sp.xy / max(sp.w, .01); }
                float2 uv0 = GetNormalizedScreenSpaceUV(i.c); float2 vn = mul((float3x3)UNITY_MATRIX_V, nb).xy; bool mit = nq.y < -.5; if (mok || (gat && mit)) uv = uv0 - vn * .02; float3 back = Dwi(uv); if (gat && !mok && !mit) back = lerp(back, Bichim(out_) * amb, .40);
                // 빈 유리: 가운데는 말갛고 옆으로 갈수록 두꺼워서 푸르스름하게 어두움. 맨 가장자리엔 밝은 실선
                float duk = 1 - smoothstep(.10, .62, nv), bot = smoothstep(.016, .004, i.o.y); float3 yu = lerp(float3(.955, .975, .965), float3(.40, .52, .47), duk * .85); yu = lerp(yu, float3(.62, .74, .68), bot * .6); float3 c = back * yu;
                c *= exp(-_Mul.xyz * L * 1.0); c += float3(.60, .27, .055) * (1 - exp(-L * 26)) * .30 * amb;      // 보리차. 두꺼울수록 진하고, 속에서 번지는 빛 조금
                if (teum) { float3 wl = lerp(i.w, wq, saturate(d0 / (d0 - d1))); float3 op = TransformWorldToObject(wl); float edge = smoothstep(-.0042, -.0012, So(op)); float up = d0 > 0 ? 1 : .55; float3 mr = Bichim(reflect(view, float3(0,1,0))); float f = .03 + .97 * pow(1 - saturate(abs(v.y)), 5); c = lerp(c, mr * amb, f * .5 * up); c += edge * float3(.75, .46, .17) * .55 * amb * up; }
                float tti = smoothstep(.0016, .0004, abs(d0)) * (mok ? 0 : 1); c += tti * float3(.80, .52, .22) * .40 * amb;
                // 겉이랑 속 벽에 두 번 비침
                float fr = .045 + .955 * pow(1 - saturate(dot(nb, v)), 5); float3 r1 = reflect(-v, nb), r2 = reflect(-v, normalize(lerp(n, nb, .5) + sy * .03)); float3 b1 = Bichim(r1); c = lerp(c, b1 * amb, saturate(fr * 1.5)) + max(b1 - 1, 0) * .085 * _Chang * amb + max(Bichim(r2) - 1, 0) * .035 * _Chang * amb;
                float3 rq = refract(reflect(rd, -nq), -n, 1.36); c += max(Bichim(reflect(-v, -nq)) - 1, 0) * .040 * exp(-_Mul.xyz * L) * amb;
                Light l = GetMainLight(); float3 h = normalize(v + normalize(l.direction + float3(-.2, .5, -.3))); c += pow(saturate(dot(nb, h)), 320) * 2.2 * amb; c += smoothstep(.20, .08, nv) * smoothstep(.0, .07, nv) * .32 * amb * float3(.92, 1, .97) + bot * smoothstep(.35, .7, nb.y * .5 + .5) * .06; return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
