using UnityEngine;

// 군대놀이에서 손에 드는 나뭇가지 총(모형 blender/gun.py의 gng, gnm), 솔방울 gnp, 바가지 철모 gnb·gnc. 원점은 오른손이 쥐는 자리, 앞이 +z
public class GunMo : MonoBehaviour
{
    public static readonly Vector3 Kkeut = new Vector3(0, .041f, .376f), Oen = new Vector3(0, .040f, .205f), Tanchang = new Vector3(.002f, .024f, .096f), Nun = new Vector3(0, .0785f, -.10f);      // 총구, 왼손 자리, 탄창 꽂는 데, 겨눌 때 눈높이
    public Transform t, mom, tan; public static Transform Jogak(string n, Transform up) { var r = new GameObject(n).transform; r.SetParent(up, false); var q = Stuff.One.Make(n, r); q.localRotation = Quaternion.Euler(0, 180, 0); return r; }
    public static GunMo Make(Transform up, string n) { var g = new GameObject(n); g.transform.SetParent(up, false); var m = g.AddComponent<GunMo>(); m.t = g.transform; m.mom = Jogak("gng", g.transform); m.tan = Jogak("gnm", g.transform); m.tan.localPosition = Tanchang; return m; }
    public Vector3 Chonggu => t.TransformPoint(Kkeut);
    public void Bogi(bool on) { foreach (var r in GetComponentsInChildren<MeshRenderer>(true)) r.enabled = on; }
    // 손에서 놓쳐서 떨어지는 총
    Vector3 v, w; bool nak; float nakY; public bool Nak => nak;
    public void Tteol(Vector3 v0, float y) { nak = true; v = v0; w = new Vector3(Random.Range(-240, 240f), Random.Range(-200, 200f), Random.Range(-260, 260f)); nakY = y; }
    public void Jup() { nak = false; }
    public void T(float dt)
    {
        if (!nak) return; v.y -= 9.8f * dt; var p = t.position + v * dt; t.rotation = Quaternion.Euler(w * dt) * t.rotation; if (p.y < nakY + .03f) { p.y = nakY + .03f; if (v.y < -1) { v.y *= -.25f; v.x *= .5f; v.z *= .5f; w *= .4f; } else { v = Vector3.zero; w = Vector3.zero; } var f = t.forward; f.y = 0; if (f.sqrMagnitude > .01f) t.rotation = Quaternion.Slerp(t.rotation, Quaternion.LookRotation(f, t.right.y > 0 ? Vector3.Cross(f, Vector3.up) : Vector3.Cross(Vector3.up, f)), 1 - Mathf.Exp(-14 * dt)); } t.position = p;
    }
}

// 내 눈으로 볼 때 화면 앞에 든 총이랑 두 손. 자리는 다 카메라에서 재고, 마우스를 돌리면 조금 늦게 따라오고, 걸으면 흔들리고, 쏘면 뒤로 밀림
public class GunSon
{
    public readonly GunMo mo; public readonly Son r, l; readonly Transform eye, sol; readonly Camera cam; Vector3 mil, milV; Vector2 neul, was; float gyeoW, ttW, jjW, byeok, geo, bob, na; public float Gyeo => gyeoW; Vector3 dolP;
    public static Son Keunson(Transform up, bool left) { var g = Object.Instantiate(Resources.Load<GameObject>("Baeu/keunson"), up); g.name = left ? "내 왼손" : "내 손"; var s = g.GetComponent<Son>(); s.left = left; g.SetActive(true); if (left && s.Bichin) s.Bichin.SetParent(up, true); return s; }
    static readonly Son.Pose Jwi = new Son.Pose { i = new Vector3(18, 48, 24), m = new Vector3(56, 78, 40), r = new Vector3(60, 80, 42), p = new Vector3(64, 80, 42), t1 = new Vector3(10, 4, 20), t2 = new Vector3(16, -14, -24), t3 = new Vector3(0, -12, -18) }, Batchim = new Son.Pose { i = new Vector3(42, 56, 30), m = new Vector3(44, 58, 32), r = new Vector3(46, 60, 34), p = new Vector3(50, 62, 34), t1 = new Vector3(12, 2, 8), t2 = new Vector3(10, -10, -12), t3 = new Vector3(0, -8, -10) };
    public static float k1 = .72f, k2 = .80f, adsG = 6.2f;      // 손 크기, 총 크기, 겨눌 때 총구를 드는 만큼
    public static Vector3 hipP = new Vector3(.128f, -.150f, .315f), hipR = new Vector3(-3.5f, -4.5f, -3), adsP = new Vector3(0, -.103f, .350f);

    public GunSon(Transform up, Camera c)
    {
        cam = c; eye = c.transform; mo = GunMo.Make(up, "내 눈 총"); foreach (var x in mo.GetComponentsInChildren<MeshRenderer>()) x.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r = Keunson(up, false); l = Keunson(up, true); Son.eye = eye; foreach (var s in new[] { r, l }) { s.Size(k1); s.elbow = .9f; Moseup.Nae.Pal(s); } r.side = 24; r.lift = 30; l.side = 62; l.lift = 62; sol = GunMo.Jogak("gnp", up); sol.gameObject.SetActive(false); geo = 9; mo.t.localScale = Vector3.one * k2;
    }
    public void Bogi(bool on) { mo.Bogi(on); if (!on) { r.Hide(); l.Hide(); sol.gameObject.SetActive(false); } }
    public void Chiwo() { foreach (var s in new[] { r, l }) { if (s && s.Bichin) Object.Destroy(s.Bichin.gameObject); if (s) Object.Destroy(s.gameObject); } if (mo) Object.Destroy(mo.gameObject); if (sol) Object.Destroy(sol.gameObject); }
    public void Ssom(bool gyeo) { milV += new Vector3(Random.Range(-.10f, .10f), .16f, -1.25f) * (gyeo ? .7f : 1); na = Random.Range(-1, 1f); }
    static float E(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float Ap(float u, float a, float b) => E((u - a) / (b - a));

    // jang은 장전한 만큼(0~1, 안 하면 -1), deon은 던지는 만큼(0 안 듦, 0~1 들고 있음, 1~2 휘두름), ireu는 친구를 깨우는 만큼
    public void T(float dt, float yaw, float pitch, float v, bool gyeo, bool ttwi, bool najeun, float jang, float deon, float ireu, float somi)
    {
        var d = new Vector2(Mathf.DeltaAngle(was.x, yaw), pitch - was.y); was = new Vector2(yaw, pitch); if (d.magnitude > 60) d = Vector2.zero; neul = Vector2.ClampMagnitude(Vector2.Lerp(neul + d * .09f, Vector2.zero, 1 - Mathf.Exp(-11 * dt)), 3.2f);
        gyeoW = Mathf.MoveTowards(gyeoW, gyeo && jang < 0 && deon <= 0 && ireu <= 0 ? 1 : 0, dt * 6.5f); ttW = Mathf.MoveTowards(ttW, ttwi ? 1 : 0, dt * 5); jjW = Mathf.MoveTowards(jjW, najeun ? 1 : 0, dt * 4); float g = E(gyeoW), s = E(ttW); geo = Mathf.Min(geo + dt, 9);
        bob += v * dt * (ttwi ? 2.5f : 2.9f); float bw = Mathf.Clamp01(v / 2.2f) * Mathf.Lerp(1, .16f, g); var hb = new Vector3(Mathf.Sin(bob * 1.5708f) * .009f, -Mathf.Abs(Mathf.Cos(bob * 1.5708f)) * .010f, 0) * bw * (1 + 1.6f * s);
        // 쏘면 뒤로 밀렸다 돌아오는 것. 용수철
        for (int i = 0; i < 4; i++) { float h = dt / 4; milV += (-mil * 520 - milV * 30) * h; mil += milV * h; }
        // 코앞이 벽이면 총을 들어 올림
        byeok = Mathf.MoveTowards(byeok, Matmap.Raycast(eye.position, eye.forward, out var hit, .72f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) ? Mathf.InverseLerp(.72f, .30f, hit.distance) : 0, dt * 6); float by = E(byeok) * (1 - g * .7f);
        var hip = hipP + new Vector3(-.012f, .012f, -.01f) * jjW; var P = Vector3.Lerp(hip, adsP, g); var R = Quaternion.Slerp(Quaternion.Euler(hipR), Quaternion.Euler(-adsG, 0, 0), g);
        P = Vector3.Lerp(P, new Vector3(.100f, -.165f, .300f), s); R = Quaternion.Slerp(R, Quaternion.Euler(-26, -52, 16), s); P += new Vector3(0, -.03f, -.06f) * by; R *= Quaternion.Euler(-48 * by, -14 * by, 0);
        // 장전: 총을 기울이고, 왼손이 가지 탄창을 뽑아 버리고, 새것을 꽂고 탁 침
        float jw = jang >= 0 ? Ap(jang, 0, .14f) * (1 - Ap(jang, .86f, 1)) : 0; P += new Vector3(-.020f, .022f, -.012f) * jw; R *= Quaternion.Euler(-13 * jw, 9 * jw, 26 * jw); if (jang > .70f && jang < .82f) P += Vector3.up * .010f * Mathf.Sin((jang - .70f) / .12f * 3.1416f);
        float dw = deon > 0 ? Mathf.Min(1, deon * 3) * (1 - Ap(deon, 1.55f, 2)) : 0; dw = Mathf.Max(dw, ireu > 0 ? 1 : 0); P += new Vector3(.030f, -.055f, -.02f) * E(dw); R *= Quaternion.Euler(6 * dw, 16 * dw, -14 * dw);
        P += hb + mil * .045f + new Vector3(-neul.x * .0016f, neul.y * .0016f, 0) * (1 - .6f * g); R = Quaternion.Euler(neul.y * .55f * (1 - .7f * g) - mil.z * -14 * (1 - .45f * g), -neul.x * .65f * (1 - .7f * g) + na * mil.z * 6, neul.x * .5f * (1 - .7f * g)) * R;
        if (somi > 0) P += Random.insideUnitSphere * .002f * somi; var E0 = eye.rotation; mo.t.SetPositionAndRotation(eye.position + E0 * P, E0 * R); var q = mo.t.rotation; Vector3 W(Vector3 a) => mo.t.TransformPoint(a);
        // 오른손. 손잡이 나무를 쥐고 검지는 곁가지에
        r.Palm(W(new Vector3(.020f, -.004f, -.006f)), q * new Vector3(-.12f, -.28f, 1).normalized, q * new Vector3(1, .05f, .10f).normalized, Jwi); r.Touch(0, W(new Vector3(.004f, .014f, .052f))); r.Touch(4, W(new Vector3(-.017f, .030f, .010f)));
        // 왼손
        var La = W(GunMo.Oen + new Vector3(0, -.020f, 0)); var Lf = q * new Vector3(.86f, .30f, .40f).normalized; var Lb = q * new Vector3(.25f, -1, .05f).normalized; var Lp = Batchim; var ty = GunMo.Tanchang; var tq = Quaternion.identity; bool tb = true;
        if (jang >= 0)
        {
            var tp = W(GunMo.Tanchang + new Vector3(0, -.055f, .012f)); var baekP = eye.position + E0 * new Vector3(-.17f, -.34f, .16f); float a = Ap(jang, .06f, .20f), b = Ap(jang, .24f, .38f), c_ = Ap(jang, .44f, .62f), e = Ap(jang, .84f, .98f); var hp = Vector3.Lerp(La, tp, a); hp = Vector3.Lerp(hp, baekP, b); hp = Vector3.Lerp(hp, tp, c_); hp = Vector3.Lerp(hp, La, e); var gf = q * new Vector3(.80f, .25f, .55f).normalized; var gb = q * new Vector3(-.55f, -.25f, -.75f).normalized; float gw = a * (1 - e); Lf = Vector3.Slerp(Lf, gf, gw); Lb = Vector3.Slerp(Lb, gb, gw); La = hp;
            if (jang > .66f && jang < .84f) La += q * Vector3.down * .035f * Mathf.Sin((jang - .66f) / .18f * 3.1416f); float ppop = jang < .24f ? 0 : jang < .62f ? 1 : 0; if (ppop > 0) { var hq = hp - tp; ty = GunMo.Tanchang + mo.t.InverseTransformVector(hq); tq = Quaternion.Euler(18 * Mathf.Max(b - c_, 0), 0, -22 * Mathf.Max(b - c_, 0)); tb = !(b >= 1 && c_ <= 0); }
        }
        mo.tan.localPosition = ty; mo.tan.localRotation = tq; mo.tan.gameObject.SetActive(tb);
        bool deul = deon > 0 && deon < 1.28f; if (sol.gameObject.activeSelf != deul) sol.gameObject.SetActive(deul);
        if (deon > 0) { float a = E(Mathf.Min(1, deon * 3)), b = Ap(deon, 1, 1.3f), e = Ap(deon, 1.55f, 2); var hold = eye.position + E0 * new Vector3(-.155f, -.055f, .235f); var twi = eye.position + E0 * new Vector3(-.04f, .00f, .42f); var hp = Vector3.Lerp(La, hold, a); hp = Vector3.Lerp(hp, twi, b); hp = Vector3.Lerp(hp, La, e); float w = a * (1 - e); Lf = Vector3.Slerp(Lf, E0 * Vector3.Slerp(new Vector3(.25f, .92f, -.10f), new Vector3(.25f, .25f, .9f), b).normalized, w); Lb = Vector3.Slerp(Lb, E0 * Vector3.Slerp(new Vector3(-.55f, .1f, -.8f), new Vector3(-.2f, .95f, -.3f), b).normalized, w); La = hp; if (deon < 1.28f) Lp = Son.Grab; }
        if (ireu > 0) { float u = Mathf.Abs(Mathf.Sin(ireu * 15)); La = eye.position + E0 * new Vector3(-.05f, -.16f - .05f * u, .30f + .05f * u); Lf = E0 * new Vector3(.25f, .1f, .95f).normalized; Lb = E0 * new Vector3(-.1f, 1, .1f).normalized; Lp = Son.Flat; }
        l.Palm(La, Lf, Lb, Lp); if (jang < 0 && deon <= 0 && ireu <= 0) l.Touch(4, W(GunMo.Oen + new Vector3(-.016f, .008f, .012f))); if (deul) sol.SetPositionAndRotation(La + Lb * -.030f, E0 * Quaternion.Euler(-20, 0, 15));
    }
    public Vector3 Chonggu => mo.Chonggu;
}
