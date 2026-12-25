using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// 모래 알갱이. 겉에 깔린 알은 모래가 흐르는 대로 구르고, 튄 알은 날아가 부딪히고 굴러 내려가 멈춤. 계산은 MoraeRule의 높이랑 흐름을 그대로 받아서 함
public class Sand
{
    const int Bed = 44000, Air = 3000, All = Bed + Air, NX = MoraeRule.NX, NZ = MoraeRule.NZ; const float Cell = MoraeRule.Cell, HX = MoraeRule.HX, HZ = MoraeRule.HZ;
    struct Grain { public float3 p, v; public quaternion q; public float size, grow; public int air; }
    NativeArray<Grain> g; NativeArray<float> h; NativeArray<float2> f; NativeArray<Matrix4x4> m; readonly int[] count = new int[NX * NZ]; readonly Mesh mesh; readonly Texture2D damp; readonly byte[] dampB = new byte[NX * NZ]; readonly Transform stage; int next, scan; Unity.Mathematics.Random r = new Unity.Mathematics.Random(77); readonly RenderParams rp;

    public Sand(Transform stage, Material mat)
    {
        this.stage = stage; damp = new Texture2D(NX, NZ, TextureFormat.R8, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; g = new NativeArray<Grain>(All, Allocator.Persistent); h = new NativeArray<float>(NX * NZ, Allocator.Persistent); f = new NativeArray<float2>(NX * NZ, Allocator.Persistent); m = new NativeArray<Matrix4x4>(All, Allocator.Persistent);
        // 각진 알. 여섯 꼭짓점을 조금씩 찌그러뜨림
        var c = new[] { new Vector3(.52f, .04f, .06f), new Vector3(-.48f, -.05f, .10f), new Vector3(.03f, .44f, -.05f), new Vector3(.06f, -.42f, .04f), new Vector3(-.05f, .06f, .50f), new Vector3(.08f, -.03f, -.46f) }; int[] t = { 0, 2, 4, 4, 2, 1, 1, 2, 5, 5, 2, 0, 4, 3, 0, 1, 3, 4, 5, 3, 1, 0, 3, 5 }; var v = new Vector3[24]; var tr = new int[24]; for (int i = 0; i < 24; i++) { v[i] = c[t[i]]; tr[i] = i; } mesh = new Mesh { vertices = v, triangles = tr, uv = new Vector2[24] }; mesh.RecalculateNormals(); if (Vector3.Dot(mesh.normals[0], v[0] + v[1] + v[2]) < 0) { System.Array.Reverse(tr); mesh.triangles = tr; mesh.RecalculateNormals(); }
        rp = new RenderParams(mat) { receiveShadows = true, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off };
        for (int i = 0; i < All; i++) g[i] = new Grain { size = Fine(), q = r.NextQuaternionRotation(), air = i < Bed ? 0 : 2 };
    }
    float Fine() => math.lerp(.0013f, .0031f, math.pow(r.NextFloat(), 2.0f)); public void Free() { if (damp) Object.Destroy(damp); if (g.IsCreated) { g.Dispose(); h.Dispose(); f.Dispose(); m.Dispose(); } }

    public void Lay(MoraeRule w) { h.CopyFrom(w.h); for (int i = 0; i < Bed; i++) { var x = g[i]; for (int k = 0; k < 40; k++) { x.p = new float3(r.NextFloat(-HX, HX), 0, r.NextFloat(-HZ, HZ)); float a = w.High(new Vector2(x.p.x, x.p.z)); if (a > .0015f || r.NextFloat() < .012f) break; } x.p.y = w.High(new Vector2(x.p.x, x.p.z)); x.v = 0; x.grow = 1; x.air = 0; g[i] = x; } for (int i = Bed; i < All; i++) { var x = g[i]; x.air = 2; g[i] = x; } }

    // 알 몇 개를 튀김
    public void Spray(Vector3 at, float wide, Vector3 v, float wild, int n, float size = 0) { for (int i = 0; i < n; i++) { int k = Bed + next; next = (next + 1) % Air; var x = g[k]; x.p = (float3)at + r.NextFloat3Direction() * r.NextFloat() * wide; x.p.y = math.max(x.p.y, at.y); x.v = (float3)v + r.NextFloat3Direction() * r.NextFloat() * wild; x.air = 1; x.grow = 1; x.size = size > 0 ? size * r.NextFloat(.6f, 1.3f) : Fine(); g[k] = x; } }

    [BurstCompile] struct Move : IJobParallelFor
    {
        public NativeArray<Grain> g; [ReadOnly] public NativeArray<float> h; [ReadOnly] public NativeArray<float2> f; [WriteOnly] public NativeArray<Matrix4x4> m; public float dt; public float4x4 w; public float zoom;
        float H(float2 p) { float x = math.clamp((p.x + HX) / Cell - .5f, 0, NX - 1.001f), y = math.clamp((p.y + HZ) / Cell - .5f, 0, NZ - 1.001f); int i = (int)x, j = (int)y, k = j * NX + i; x -= i; y -= j; return math.lerp(math.lerp(h[k], h[k + 1], x), math.lerp(h[k + NX], h[k + NX + 1], x), y); }
        static float Hash(int i) { uint n = (uint)i * 1597334677u; n ^= n >> 15; n *= 2246822519u; return (n & 65535) / 65535f; }
        public void Execute(int i)
        {
            var x = g[i]; if (x.air == 2) { m[i] = float4x4.Scale(0); return; } float2 p = x.p.xz; float s = x.size;
            if (x.air == 0)
            {
                int c = math.clamp((int)((p.y + HZ) / Cell), 0, NZ - 1) * NX + math.clamp((int)((p.x + HX) / Cell), 0, NX - 1); float2 u = f[c]; float L = math.length(u); if (L > 1.6f) u *= 1.6f / L; float2 d = u * Cell * (.45f + .9f * Hash(i)); p += d; p = math.clamp(p, new float2(-HX, -HZ) * .99f, new float2(HX, HZ) * .99f); float y = H(p); x.p = new float3(p.x, y < x.p.y ? math.max(y, x.p.y - .55f * dt) : y, p.y); float len = math.length(d); if (len > 1e-6f) x.q = math.mul(quaternion.AxisAngle(math.normalize(new float3(d.y, 0, -d.x)), math.min(1.2f, len / (s * .5f))), x.q); x.grow = math.min(1, x.grow + dt * 7);
            }
            else
            {
                x.v.y -= 9.8f * dt; x.p += x.v * dt; float y = H(x.p.xz) + s * .4f; if (x.p.y < y)
                {
                    float e = .004f; var n = math.normalize(new float3(H(x.p.xz - new float2(e, 0)) - H(x.p.xz + new float2(e, 0)), 2 * e, H(x.p.xz - new float2(0, e)) - H(x.p.xz + new float2(0, e)))); x.p.y = y; float vn = math.dot(x.v, n); var tan = x.v - n * vn; x.v = tan * math.exp(-dt * 9) + n * math.max(0, -vn) * .22f; if (math.length(x.v) < .035f && n.y > .80f) x.v = 0;
                }
                if (x.size > .0036f && math.length(x.v) < .05f) { x.grow -= dt * .35f; if (x.grow <= .3f) x.air = 2; }      // 뭉친 덩어리는 부서져서 모래에 섞임
                float sp = math.length(x.v); if (sp > .01f) x.q = math.mul(quaternion.AxisAngle(math.normalize(new float3(x.v.z, .01f, -x.v.x)), sp * dt / (s * .5f)), x.q);
            }
            g[i] = x; m[i] = math.mul(w, float4x4.TRS(x.p + new float3(0, s * .22f, 0), x.q, s * x.grow));
        }
    }
    public void Draw(MoraeRule w, float dt)
    {
        h.CopyFrom(w.h); f.Reinterpret<Vector2>().CopyFrom(w.flow); System.Array.Clear(w.flow, 0, w.flow.Length); Even(); new Move { g = g, h = h, f = f, m = m, dt = dt, w = (float4x4)stage.localToWorldMatrix }.Schedule(All, 512).Complete();
        for (int k = 0; k < dampB.Length; k++) dampB[k] = (byte)(Mathf.Clamp01(w.wet[k]) * 255); damp.SetPixelData(dampB, 0); damp.Apply(false); Shader.SetGlobalTexture("_SandWet", damp); Shader.SetGlobalMatrix("_SandInv", stage.worldToLocalMatrix); Shader.SetGlobalVector("_SandSize", new Vector4(2 * HX, 2 * HZ)); for (int a = 0; a < All; a += 1000) Graphics.RenderMeshInstanced(rp, mesh, 0, m, Mathf.Min(1000, All - a), a);
    }
    // 파인 데는 알이 비니까, 몰린 데 알을 옮겨다 새로 드러난 겉에 깔아 줌
    void Even()
    {
        int C(float3 p) => math.clamp((int)((p.z + HZ) / Cell), 0, NZ - 1) * NX + math.clamp((int)((p.x + HX) / Cell), 0, NX - 1); if (scan == 0) { System.Array.Clear(count, 0, count.Length); for (int i = 0; i < Bed; i++) count[C(g[i].p)]++; }
        for (int n = 0; n < 1500; n++) { int i = scan; scan = (scan + 1) % Bed; var x = g[i]; int c = C(x.p); if (count[c] < 9) { if (scan == 0) break; continue; } for (int k = 0; k < 14; k++) { int q = r.NextInt(NX * NZ); if (h[q] < .002f || count[q] > 4) continue; count[c]--; count[q]++; x.p = new float3((q % NX + r.NextFloat()) * Cell - HX, h[q], (q / NX + r.NextFloat()) * Cell - HZ); x.grow = 0; g[i] = x; break; } if (scan == 0) break; }
    }
}
