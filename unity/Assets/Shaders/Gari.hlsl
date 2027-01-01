// 카메라랑 봐야 할 사람 사이에 낀 것을 점점이 비움. 자리는 Garim.cs가 넣음
#ifndef GARI_INCLUDED
#define GARI_INCLUDED
float4 _Gari[8]; float4 _GariN;      // _Gari 볼 자리랑 비울 굵기, _GariN (몇 개, 코앞에서 지울 거리, 이보다 낮은 데는 안 비움, 0)

float GariJeom(float2 p) { return frac(52.9829189 * frac(dot(p, float2(.06711056, .00583715)))); }
void GariClip(float4 pos)
{
    if (_GariN.x < .5 || unity_OrthoParams.w > .5) return;
    float3 w = ComputeWorldSpacePosition(pos.xy / _ScaledScreenParams.xy, pos.z, UNITY_MATRIX_I_VP), c = _WorldSpaceCameraPos, v = w - c; float a = 1;
    if (_GariN.y > 0) a = smoothstep(_GariN.y * .55, _GariN.y, length(v));
    if (w.y > _GariN.z)
    for (int i = 0; i < (int)_GariN.x; i++)
    {
        float3 d = _Gari[i].xyz - c; float n = length(d); d /= max(n, 1e-3); float t = dot(v, d), left = n - t; if (t <= 0 || left < .38) continue;      // 손에 들고 있는 것은 안 지움
        float r = _Gari[i].w * lerp(.55, 1, saturate(t / n)) * min(1, t * 1.4), far = length(v - d * t);      // 카메라 쪽은 좁고 사람 쪽은 넓은 대롱
        a = min(a, max(smoothstep(r * .72, r * 1.25, far), 1 - smoothstep(.38, .56, left)));
    }
    clip(a - GariJeom(pos.xy) * .98 - .01);
}
#endif
