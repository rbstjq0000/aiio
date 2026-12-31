using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// 윗옷 자락. 다리를 들면 허벅지가 티를 뚫고 나오던 것을 막으려고, 사람을 들여올 때 윗옷 꼭짓점마다 (얼마나 밀릴지, 허벅지 두께, 옆 두께, 0)을 uv3에 적어 둠. 소매랑 반바지 끝은 Kkeut, 배에 접히는 줄 자리는 uv4. 미는 건 Cartoon.shader의 Jarak(), 다리 자리를 알려 주는 건 Otjarak.cs
// 사람 모델을 다시 들여오기: ./shot.sh jarak -
public static class Jarak
{
    static readonly string[] Mom = { "Hips", "Spine", "Chest" };
    public static string Sew(GameObject g, bool write = true)
    {
        var log = ""; foreach (var s in g.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var m = s.sharedMesh; var bn = s.bones; if (!m || bn.Any(b => !b)) continue; int B(string n) => System.Array.FindIndex(bn, b => b.name == n); int hi = B("Hips"), ul = B("LegUL"), ur = B("LegUR"), kl = B("LegLL"), kr = B("LegLR"); if (hi < 0 || ul < 0 || ur < 0 || kl < 0 || kr < 0) continue;
            var M = g.transform.worldToLocalMatrix * bn[hi].localToWorldMatrix * m.bindposes[hi]; var v = m.vertices.Select(q => M.MultiplyPoint3x4(q)).ToArray(); var w = m.boneWeights; Vector3 At(int b) => g.transform.InverseTransformPoint(bn[b].position); Vector3[] J = { At(ul), At(ur) }, K = { At(kl), At(kr) }; float jy = J[0].y, sc = (J[0] - K[0]).magnitude / .195f;
            float W(BoneWeight b, params int[] l) => (l.Contains(b.boneIndex0) ? b.weight0 : 0) + (l.Contains(b.boneIndex1) ? b.weight1 : 0) + (l.Contains(b.boneIndex2) ? b.weight2 : 0) + (l.Contains(b.boneIndex3) ? b.weight3 : 0); var tor = Mom.Select(B).ToArray(); var on = w.Select(b => W(b, tor) > .97f).ToArray();
            // 높이마다 제일 바깥 자리
            const int H = 44, A = 40; float lo = jy - .10f * sc, st = .010f * sc; var far = new float[H + 1, A]; int Hi(float y) => Mathf.FloorToInt((y - lo) / st); int An(Vector3 q) => Mathf.Clamp((int)((Mathf.Atan2(q.x, q.z) / Mathf.PI * .5f + .5f) * A), 0, A - 1); float Ra(Vector3 q) => new Vector2(q.x, q.z).magnitude;
            for (int i = 0; i < v.Length; i++) { if (!on[i]) continue; int h = Hi(v[i].y); if (h < 0 || h >= H) continue; int a = An(v[i]); far[h, a] = Mathf.Max(far[h, a], Ra(v[i])); }
            var ring = new float[H]; for (int h = 0; h < H; h++) { int n = 0; for (int a = 0; a < A; a++) if (far[h, a] > 0) { ring[h] += far[h, a]; n++; } ring[h] = n > A / 2 ? ring[h] / n : 0; }
            log += $"\n{g.name} {s.name} {v.Length}점 엉덩이 {jy:F3} 크기 {sc:F2} 고리 " + string.Join(" ", ring.Take(26).Select(x => (x * 1000).ToString("F0")));
            float[] R = { 0, 0 }; for (int side = 0; side < 2; side++) { var d = (K[side] - J[side]).normalized; int b0 = side == 0 ? ul : ur; float sx = Mathf.Sign(J[side].x); for (int i = 0; i < v.Length; i++) { if (W(w[i], b0) < .45f) continue; var q = v[i] - J[side]; float t = Vector3.Dot(q, d); if (t < -.02f * sc || t > .12f * sc) continue; q -= d * t; R[0] = Mathf.Max(R[0], q.z); R[1] = Mathf.Max(R[1], q.x * sx); } }
            // 자락 끝. 바깥 둘레가 갑자기 넓어지는 데. 뚜렷하지 않으면(바지에 넣어 입었거나 치마) 건드리지 않음
            int hem = -1; float jump = .011f * sc; for (int h = 4; h < 20; h++) if (ring[h] > 0 && ring[h + 1] - ring[h] > jump) { jump = ring[h + 1] - ring[h]; hem = h + 1; }
            log += $" 허벅지 앞 {R[0]:F3} 옆 {R[1]:F3} 자락 {(hem < 0 ? "없음" : (lo + hem * st).ToString("F3"))}"; bool eo = sc > 1.5f; if (eo) { if ((J[0] - K[0]).normalized.y < .9f) hem = -1; else if (hem < 0) for (int h = 1; h < H - 1 && hem < 0; h++) if (ring[h] > 0 && ring[h - 1] <= 0) hem = h; }      // 어른은 윗옷이 엉덩이를 덮어서 제일 아래가 곧 자락. 앉은 채로 만든 사람은 그대로 둠
            // 이어진 덩어리마다 제일 낮은 데를 봄. 자락보다 위에서 시작하는 덩어리(티, 밑단, 그림)만 밀림. 바지 허리춤은 더 밑에서 시작함
            var id = new Dictionary<Vector3Int, int>(); var of = new int[v.Length]; for (int i = 0; i < v.Length; i++) { var c = Vector3Int.RoundToInt(v[i] * 10000); if (!id.TryGetValue(c, out of[i])) id[c] = of[i] = id.Count; } var up = Enumerable.Range(0, id.Count).ToArray(); int Top(int a) { while (up[a] != a) a = up[a] = up[up[a]]; return a; } var tr = m.triangles; for (int i = 0; i < tr.Length; i += 3) { int a = Top(of[tr[i]]); up[Top(of[tr[i + 1]])] = a; up[Top(of[tr[i + 2]])] = a; }
            var low = new float[id.Count]; var mom = new bool[id.Count]; System.Array.Fill(low, 9); for (int i = 0; i < v.Length; i++) { int a = Top(of[i]); low[a] = Mathf.Min(low[a], v[i].y); mom[a] |= on[i]; }
            // 소매 끝이랑 반바지 끝. 옷을 넣어 입은 사람도 해야 해서 자락 찾기보다 먼저
            var kk = Kkeut(ref log, v, w, W, B, At, of, Top, low, J, K, R[0], sc, eo, out var jj); if (write && kk != null) { m.boneWeights = w; if (hem < 0 || R[0] < .03f || sc > 1.2f && !eo) { m.SetUVs(3, kk); if (jj.Any(q => q != default)) m.SetUVs(4, jj); } }
            if (hem < 0 || !write || R[0] < .03f || sc > 1.2f && !eo) continue;
            var tta = new float[v.Length]; if (eo) { log += Neo(tta, m, M, v, w, W, of, Top, low, mom, on, lo + hem * st, jy, sc, hi, ul, ur, kl, kr, B("FootL"), B("FootR")); w = m.boneWeights; }
            float y0 = lo + hem * st - .012f * sc, y1 = jy + .25f * sc, y2 = jy + .33f * sc; var uv = new Vector4[v.Length]; int n_ = 0;
            for (int i = 0; i < v.Length; i++)
            {
                int a = Top(of[i]); if (!on[i] || !mom[a] || low[a] < y0 || v[i].y > y2) continue; uv[i] = new Vector4((1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(y1, y2, v[i].y))) * (1 - .9f * tta[i]), (R[0] + .002f) / sc, (R[1] + .002f) / sc, 0); n_++;
            }
            // 반바지 밑단이 종아리를 따라가면 무릎을 접을 때 살이 바지를 뜯고 나옴. 무릎 위에서 끝나는 바지는 허벅지만 따라가게
            int nb = 0; for (int i = 0; i < v.Length; i++) { int a = Top(of[i]); if (low[a] < K[0].y - .06f * sc) continue; var b = w[i]; int T(int q) => q == kl ? ul : q == kr ? ur : q; if (W(b, kl, kr) <= 0) continue; b.boneIndex0 = T(b.boneIndex0); b.boneIndex1 = T(b.boneIndex1); b.boneIndex2 = T(b.boneIndex2); b.boneIndex3 = T(b.boneIndex3); w[i] = b; nb++; } if (nb > 0) m.boneWeights = w;
            // 배에 접히는 줄 자리. 배 앞쪽에 가로로 셋, 가운데가 살짝 처짐. 어른은 없음
            int ch_ = B("Chest"); if (jj != null) for (int i = 0; i < v.Length; i++) if (kk[i].w > 0 && uv[i].x <= 0) uv[i] = kk[i]; jj ??= new Vector3[v.Length]; if (!eo && ch_ >= 0) { float ba = (jy + At(ch_).y) / 2 - .050f * sc; for (int i = 0; i < v.Length; i++) { if (uv[i].x <= 0) continue; float x = v[i].x / sc, y = (v[i].y - ba) / sc - 1.2f * x * x, f = v[i].z / Mathf.Max(1e-4f, new Vector2(v[i].x, v[i].z).magnitude); jj[i].x = y; jj[i].y = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.15f, .75f, f)) * Mathf.Clamp01(y / .008f) * Mathf.Clamp01((.120f - y) / .008f); } }
            if (jj.Any(q => q != default)) m.SetUVs(4, jj); m.SetUVs(3, uv);      // 어른은 비어 있어서 안 적음. 파일 커지는 것 아낌
            log += $" 바지 {nb}"; log += $" 적은 점 {n_}"; log += Mak(m, M, v, w, W, hi, ul, ur, J, sc, i => low[Top(of[i])] < lo + hem * st - .05f * sc);
        }
        return log;
    }
    // 짧은 소매랑 반바지 끝. uv3의 y는 밀고 들어오는 살(팔뚝, 종아리) 두께, z는 허벅지 살 두께, w는 끝단 번호(1, 2 소매 3, 4 바지. 홀수가 L 뼈)에 끝에 가까운 정도를 더한 것. uv4의 z는 앉을 때 허벅지에 얹힐 정도
    // 소매가 아래팔을 조금 따라가던 것도 여기서 뗌. 팔을 접으면 소매 끝이 팔꿈치랑 같이 접혀서 구겨졌음. 긴소매랑 어른 바지는 그대로 둠
    static Vector4[] Kkeut(ref string log, Vector3[] v, BoneWeight[] w, System.Func<BoneWeight, int[], float> W, System.Func<string, int> B, System.Func<int, Vector3> At, int[] of, System.Func<int, int> Top, float[] low, Vector3[] J, Vector3[] K, float tong, float sc, bool eo, out Vector3[] jj)
    {
        var uv = new Vector4[v.Length]; jj = new Vector3[v.Length]; var top = new int[v.Length]; for (int i = 0; i < v.Length; i++) top[i] = Top(of[i]); float Off(Vector3 q, Vector3 d) => (q - d * Vector3.Dot(q, d)).magnitude; float Most(List<float> l, float no) { if (l.Count < 8) return no; l.Sort(); return l[(int)(l.Count * .92f)]; }
        for (int s = 0; s < 2; s++)
        {
            string c = s == 0 ? "L" : "R"; int au = B("ArmU" + c), al = B("ArmL" + c), hn = B("Hand" + c); if (au < 0 || al < 0 || hn < 0) continue; var a = new[] { au, al }; Vector3 sh = At(au), el = At(al), wr = At(hn), du = (el - sh).normalized, df = (wr - el).normalized; float lf = (wr - el).magnitude;
            var far = new Dictionary<int, float>(); for (int i = 0; i < v.Length; i++) { if (W(w[i], a) < .3f) { if (W(w[i], new[] { hn }) > .3f) far[top[i]] = 9; continue; } float t = Vector3.Dot(v[i] - el, du); if (!far.TryGetValue(top[i], out var f) || t > f) far[top[i]] = t; }
            var fat = new List<float>(); float end = -9; foreach (var f in far.Values) if (f < .012f * sc) end = Mathf.Max(end, f); for (int i = 0; i < v.Length; i++) { if (!far.TryGetValue(top[i], out var f) || f < .012f * sc) continue; float t = Vector3.Dot(v[i] - el, df); if (t > .01f * sc && t < lf * .5f) fat.Add(Off(v[i] - el, df)); }
            if (end < -(el - sh).magnitude * .55f || fat.Count < 8) { log += $" 소매{c} 없음"; continue; } float r = Mathf.Clamp(Most(fat, .030f * sc), .020f * sc, .040f * sc); int n = 0, nw = 0;
            for (int i = 0; i < v.Length; i++)
            {
                if (!far.TryGetValue(top[i], out var f) || f >= .012f * sc || W(w[i], a) < .3f) continue; var b = w[i]; if (W(b, new[] { al }) > 0) { int T(int q) => q == al ? au : q; b.boneIndex0 = T(b.boneIndex0); b.boneIndex1 = T(b.boneIndex1); b.boneIndex2 = T(b.boneIndex2); b.boneIndex3 = T(b.boneIndex3); w[i] = b; nw++; }
                float m = Mathf.SmoothStep(0, 1, 1 + (Vector3.Dot(v[i] - el, du) - end) / (.045f * sc)) * .98f; if (m > .002f) { uv[i] = new Vector4(0, r / sc, 0, 1 + s + m); n++; }
            }
            log += $" 소매{c} 끝 {end:F3} 팔 {r:F3} 점 {n} 뗀 것 {nw}";
        }
        if (eo) return uv; for (int s = 0; s < 2; s++)
        {
            string c = s == 0 ? "L" : "R"; int ul = B("LegU" + c), kl = B("LegL" + c), fo = B("Foot" + c); if (fo < 0) continue; var a = new[] { ul, kl }; Vector3 d = (K[s] - J[s]).normalized, ds = (At(fo) - K[s]).normalized; float len = (K[s] - J[s]).magnitude, ls = (At(fo) - K[s]).magnitude; bool Ba(int i) => low[top[i]] >= K[s].y - .06f * sc && low[top[i]] < J[s].y - .05f * sc && W(w[i], a) > .3f; bool Sal(int i) => low[top[i]] < K[s].y - .10f * sc && W(w[i], a) > .5f;
            var th = new List<float>(); var ca = new List<float>(); float end = -9; for (int i = 0; i < v.Length; i++) { if (Ba(i)) end = Mathf.Max(end, Vector3.Dot(v[i] - J[s], d)); else if (Sal(i)) { float t = Vector3.Dot(v[i] - J[s], d); if (t > len * .4f && t < len * .9f) th.Add(Off(v[i] - J[s], d)); t = Vector3.Dot(v[i] - K[s], ds); if (t > .02f * sc && t < ls * .5f) ca.Add(Off(v[i] - K[s], ds)); } }
            if (end < len * .45f || ca.Count < 8) { log += $" 반바지{c} 없음"; continue; } float rt = Mathf.Min(Most(th, tong * .8f), tong), rc = Mathf.Clamp(Most(ca, .044f * sc), .030f * sc, .060f * sc); int n = 0;
            for (int i = 0; i < v.Length; i++) { if (!Ba(i)) continue; float t = Vector3.Dot(v[i] - J[s], d), m = Mathf.SmoothStep(0, 1, 1 + (t - end) / (.045f * sc)) * .98f; uv[i] = new Vector4(0, rc / sc, rt / sc, 3 + s + m); jj[i].z = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.35f, 1, t / end)) * Mathf.InverseLerp(.3f, .9f, W(w[i], a)); n++; }
            log += $" 반바지{c} 끝 {end:F3}/{len:F3} 허벅지 {rt:F3} 종아리 {rc:F3} 점 {n}";
        }
        return uv;
    }
    // 어른 옷. 바지 허리춤이 윗옷보다 넓어서 서 있기만 해도 옆으로 비어져 나와 있던 것. 자락은 살짝 넓히고, 옷 속에 든 바지는 안으로 넣고, 엉덩이를 덮는 자락은 다리를 따라가게
    static string Neo(float[] tta, Mesh m, Matrix4x4 M, Vector3[] v, BoneWeight[] w, System.Func<BoneWeight, int[], float> W, int[] of, System.Func<int, int> Top, float[] low, bool[] mom, bool[] on, float hy, float jy, float sc, int hi, int ul, int ur, int kl, int kr, int fl, int fr)
    {
        const int A = 60, H = 40; float st = .010f * sc, y0 = hy - 2 * st, up = .120f * sc, gap = .0040f * sc; var ot = new bool[v.Length]; var cnt = new Dictionary<int, int>(); for (int i = 0; i < v.Length; i++) { int a = Top(of[i]); ot[i] = mom[a] && on[i] && low[a] > hy - .012f * sc; if (ot[i] && low[a] < hy + .010f * sc) cnt[a] = cnt.TryGetValue(a, out var c) ? c + 1 : 1; }
        if (cnt.Count == 0) return " 옷 없음"; int sh = cnt.OrderByDescending(q => q.Value).First().Key; var leg = new[] { hi, ul, ur, kl, kr, fl, fr }; float An(Vector3 q) => Mathf.Repeat(Mathf.Atan2(q.x, q.z) / (2 * Mathf.PI), 1) * A; float Ra(Vector3 q) => new Vector2(q.x, q.z).magnitude;
        var S = new float[H, A]; for (int i = 0; i < v.Length; i++) { if (Top(of[i]) != sh) continue; int h = Mathf.FloorToInt((v[i].y - y0) / st); if (h < 0 || h >= H) continue; int a = (int)An(v[i]) % A; S[h, a] = Mathf.Max(S[h, a], Ra(v[i])); }
        for (int n = 0; n < 6; n++) for (int h = 0; h < H; h++) for (int a = 0; a < A; a++) if (S[h, a] <= 0) { float l = S[h, (a + A - 1) % A], r = S[h, (a + 1) % A], u = h + 1 < H ? S[h + 1, a] : 0, d = h > 0 ? S[h - 1, a] : 0; S[h, a] = l > 0 && r > 0 ? (l + r) / 2 : Mathf.Max(u, d); }
        float Sr(float y, float a) { float f = Mathf.Clamp((y - y0) / st - .5f, 2, H - 1.01f); int h = (int)f; float g = f - h; int b = (int)a % A, c = (b + 1) % A; float t = a - Mathf.Floor(a); b = (int)(a + A - .5f) % A; c = (b + 1) % A; t = Mathf.Repeat(a - .5f, 1); return Mathf.Lerp(Mathf.Lerp(S[h, b], S[h, c], t), Mathf.Lerp(S[h + 1, b], S[h + 1, c], t), g); }
        var P = new float[A]; for (int i = 0; i < v.Length; i++) if (!ot[i] && Mathf.Abs(v[i].y - hy) < .014f * sc && W(w[i], leg) > .9f) { int a = (int)An(v[i]) % A; P[a] = Mathf.Max(P[a], Ra(v[i])); }
        var D = new float[A]; for (int a = 0; a < A; a++) if (P[a] > 0) D[a] = Mathf.Clamp(P[a] + gap - Sr(hy, a + .5f), 0, .018f * sc); for (int n = 0; n < 2; n++) { var q = (float[])D.Clone(); for (int a = 0; a < A; a++) D[a] = Mathf.Max(q[a], Mathf.Max(q[(a + 1) % A], q[(a + A - 1) % A])); } for (int n = 0; n < 6; n++) { var q = (float[])D.Clone(); for (int a = 0; a < A; a++) D[a] = (q[a] * 2 + q[(a + 1) % A] + q[(a + A - 1) % A]) / 4; }
        float De(float y, float a) { int b = (int)(a + A - .5f) % A; return Mathf.Lerp(D[b], D[(b + 1) % A], Mathf.Repeat(a - .5f, 1)) * (1 - Mathf.SmoothStep(0, 1, (y - hy) / up)); }
        int n0 = 0, n1 = 0; float most = 0; var I = M.inverse; var p = m.vertices; for (int i = 0; i < v.Length; i++)
        {
            float y = v[i].y, r = Ra(v[i]); if (y < hy - .03f * sc || y > hy + .20f * sc || r < 1e-4f) continue; float a = An(v[i]), to = r; if (ot[i]) { to = r + De(y, a); if (to > r + 1e-5f) n0++; } else if (W(w[i], leg) > .9f) { float k = Mathf.SmoothStep(0, 1, (y - (hy - .022f * sc)) / (.022f * sc)); to = Mathf.Lerp(r, Mathf.Min(r, Sr(Mathf.Max(y, hy), a) + De(Mathf.Max(y, hy), a) - gap * Mathf.Lerp(1, 3.4f, Mathf.SmoothStep(0, 1, (y - hy) / (.035f * sc)))), k); if (to < r - 1e-5f) { n1++; most = Mathf.Max(most, r - to); } }
            if (to == r) continue; v[i] = new Vector3(v[i].x * to / r, y, v[i].z * to / r); p[i] = I.MultiplyPoint3x4(v[i]);
        }
        m.vertices = p; m.RecalculateBounds();
        // 엉덩이 관절 밑으로 내려온 자락은 그쪽 허벅지를 따라감. 가운데는 덜 따라가서 앉으면 앞에 늘어져 가랑이를 덮음
        int n2 = 0; if (hy < jy - .03f * sc) for (int i = 0; i < v.Length; i++) { if (!ot[i]) continue; float f = Mathf.SmoothStep(0, 1, (jy + .012f * sc - v[i].y) / (jy + .012f * sc - hy)) * Mathf.Lerp(.20f, 1, Mathf.SmoothStep(0, 1, (Mathf.Abs(v[i].x) - .012f * sc) / (.036f * sc))); if (f <= .001f) continue; tta[i] = f; float s = Mathf.SmoothStep(0, 1, v[i].x / (.10f * sc) * Mathf.Sign(V0(m, M, ul).x) * .5f + .5f); w[i] = new BoneWeight { boneIndex0 = hi, weight0 = 1 - f, boneIndex1 = ul, weight1 = f * s, boneIndex2 = ur, weight2 = f * (1 - s) }; n2++; } m.boneWeights = w;
        return $" 어른 자락 {hy:F3} 넓힘 {D.Max():F3}({n0}) 넣음 {most:F3}({n1}) 따라감 {n2}";
    }
    static Vector3 V0(Mesh m, Matrix4x4 M, int b) => M.MultiplyPoint3x4(m.bindposes[b].inverse.GetColumn(3));
    // 바지 밑 막기. 허리춤이랑 바지통이 따로라서 다리를 크게 벌리면 그 사이가 까맣게 뚫려 보임. 엉덩이만 따라가는 둥근 덩어리를 안에 하나 넣어 둠. 가만히 서 있으면 안 보임
    static string Mak(Mesh m, Matrix4x4 M, Vector3[] v, BoneWeight[] w, System.Func<BoneWeight, int[], float> W, int hi, int ul, int ur, Vector3[] J, float sc, System.Func<int, bool> pants)
    {
        float jy = J[0].y, x1 = 0, zb = 0, zf = 0, best = -1; int src = -1; var hip = new[] { hi }; var leg = new[] { ul, ur }; for (int i = 0; i < v.Length; i++)
        {
            float y = v[i].y - jy; if (y > -.030f * sc && y < .010f * sc && W(w[i], hip) > .9f) { x1 = Mathf.Max(x1, Mathf.Abs(v[i].x)); zb = Mathf.Min(zb, v[i].z); zf = Mathf.Max(zf, v[i].z); }
            if (y > -.10f * sc && y < -.05f * sc && W(w[i], leg) > .5f && -v[i].z > best && pants(i)) { best = -v[i].z; src = i; }      // 엉덩이 뒤쪽 바지 빛깔
        }
        if (src < 0 || x1 < .04f || zf - zb < .06f) return " 밑 없음"; var c = new Vector3(0, jy - .006f * sc, (zb + zf) / 2); var r = new Vector3(x1 * .88f, .056f * sc, (zf - zb) * (sc > 1.5f ? .34f : .43f)); var I = M.inverse; const int U = 22, V = 12; int n0 = v.Length;
        var ch = new List<Vector4>[8]; for (int k = 0; k < 8; k++) { var l = new List<Vector4>(); m.GetUVs(k, l); if (l.Count == n0) ch[k] = l; } var dim = Enumerable.Range(0, 8).Select(k => m.GetVertexAttributeDimension(UnityEngine.Rendering.VertexAttribute.TexCoord0 + k)).ToArray();
        var p = m.vertices.ToList(); var nr = m.normals.ToList(); var tg = m.tangents.ToList(); var co = m.colors32.ToList(); var bw = w.ToList(); int sub = 0; for (int s = 0; s < m.subMeshCount; s++) if (System.Array.IndexOf(m.GetTriangles(s), src) >= 0) { sub = s; break; } var tris = Enumerable.Range(0, m.subMeshCount).Select(s => m.GetTriangles(s).ToList()).ToArray();
        for (int j = 0; j <= V; j++) for (int i = 0; i <= U; i++)
        {
            float a = i * Mathf.PI * 2 / U, b = j * Mathf.PI / V; var d = new Vector3(Mathf.Sin(b) * Mathf.Cos(a), Mathf.Cos(b), Mathf.Sin(b) * Mathf.Sin(a)); p.Add(I.MultiplyPoint3x4(c + Vector3.Scale(d, r))); var n = I.MultiplyVector(new Vector3(d.x / r.x, d.y / r.y, d.z / r.z)).normalized; if (nr.Count >= n0) nr.Add(n); if (tg.Count >= n0) { var t = Vector3.Cross(n, Mathf.Abs(n.x) < .8f ? Vector3.right : Vector3.up).normalized; tg.Add(new Vector4(t.x, t.y, t.z, 1)); } if (co.Count >= n0) co.Add(co[src]);
            bw.Add(new BoneWeight { boneIndex0 = hi, weight0 = 1 }); for (int k = 0; k < 8; k++) if (ch[k] != null) ch[k].Add(k is 3 or 4 ? Vector4.zero : ch[k][src]);
        }
        for (int j = 0; j < V; j++) for (int i = 0; i < U; i++)
        {
            int a = n0 + j * (U + 1) + i, b = a + 1, e = a + U + 1, f = e + 1; void T(int q, int s, int t) { var g = Vector3.Cross(p[s] - p[q], p[t] - p[q]); if (g.sqrMagnitude < 1e-14f) return; if (Vector3.Dot(g, nr.Count > n0 ? nr[q] : p[q]) < 0) (s, t) = (t, s); tris[sub].Add(q); tris[sub].Add(s); tris[sub].Add(t); } T(a, b, e); T(b, f, e);
        }
        if (p.Count > 65535) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; m.SetVertices(p); if (nr.Count == p.Count) m.SetNormals(nr); if (tg.Count == p.Count) m.SetTangents(tg); if (co.Count == p.Count) m.SetColors(co); m.boneWeights = bw.ToArray();
        for (int k = 0; k < 8; k++) if (ch[k] != null) { if (dim[k] == 2) m.SetUVs(k, ch[k].Select(q => new Vector2(q.x, q.y)).ToList()); else if (dim[k] == 3) m.SetUVs(k, ch[k].Select(q => (Vector3)q).ToList()); else m.SetUVs(k, ch[k]); } for (int s = 0; s < tris.Length; s++) m.SetTriangles(tris[s], s); return $" 밑 {r.x:F3} {r.z:F3} 모양 {m.blendShapeCount}";
    }
    public static void Run()
    {
        // 이름을 적으면 그 사람만(./shot.sh jarak - ajeo13,ajeo11). 앞에 ?를 붙이면 다시 들이지 않고 잰 것만 적음
        var a = System.Environment.GetCommandLineArgs(); int k = System.Array.IndexOf(a, "-only"); string only = k >= 0 && k + 1 < a.Length ? a[k + 1] : "all"; bool ask = only.StartsWith("?"); var who = only.TrimStart('?').Split(','); bool every = who[0] is "all" or "";
        var l = AssetDatabase.FindAssets("t:Model", new[] { "Assets/Art" }).Select(AssetDatabase.GUIDToAssetPath).Where(ArtImport.IsFolk).Where(p => every || who.Contains(System.IO.Path.GetFileNameWithoutExtension(p))).ToList(); if (!ask) foreach (var p in l) AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
        foreach (var p in l) { var g = AssetDatabase.LoadAssetAtPath<GameObject>(p); Debug.Log("[Shot]" + Sew(g, false).Replace("\n", " ")); var s = g.GetComponentInChildren<SkinnedMeshRenderer>(); var u = new List<Vector4>(); if (s) s.sharedMesh.GetUVs(3, u); Debug.Log($"[Shot] {p} 자락 점 {u.Count(q => q.x > 0)}"); } EditorApplication.Exit(0);
    }
}
