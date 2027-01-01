#if EOL
using System.Collections.Generic;
using UnityEngine;

// 남이 하는 오락을 옆에서 보기(2027-01-01 사용자: "게임하는거 주변에서 볼수있게안댐?"). 하는 사람 게임 화면을 그대로 보내서 이쪽 기계 화면에도 똑같이 나옴. 지나가다 그냥 보이고, E를 누르면 바짝 붙어서 봄
// 편지 65: 어느 기계, 화면 한 장(256x192). 빈 것이면 일어난 것. 남이 하는 기계에는 못 앉음
public partial class Orak
{
    static readonly List<Orak> da = new List<Orak>(); int nam = -1; float namT, bonaeT, olT; Texture2D namTex; byte[] namB; static bool geol;
    void OnEnable() { da.Add(this); if (geol) return; geol = true; Jeonseon.Deutgi[65] = (from, r) => { string s = r.ReadString(); int k = r.ReadInt32(), n = r.ReadInt32(); var b = r.ReadBytes(n); foreach (var o in da) if (o && o.Beonho == k && s == Jangso) { if (n == 0) { if (o.nam == from) o.NamKkeut(); } else if (n == 1) { o.nam = from; o.namT = Time.unscaledTime; } else { o.nam = from; o.namT = Time.unscaledTime; o.namB = b; } } }; Jeonseon.Gasseo += id => { foreach (var o in da) if (o && o.nam == id) o.NamKkeut(); }; }
    void OnDisable() { da.Remove(this); if (mine && g != null) g.Kkeum(); }
    static string Jangso => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name; int Beonho => Mathf.RoundToInt(transform.position.x * 20) * 4001 + Mathf.RoundToInt(transform.position.z * 20);
    public static Orak NamE(int id) { foreach (var o in da) if (o && o.nam == id) return o; return null; }
    void NamKkeut() { nam = -1; namB = null; Kki(tex); }
    void Kki(Texture t) { var m = new MaterialPropertyBlock(); screen.GetPropertyBlock(m); m.SetTexture(Map, t); screen.SetPropertyBlock(m); }
    // 보는 쪽. 남이 하는 중이면 받은 화면만 띄움
    bool NamHaneun() { if (nam < 0) return false; if (Time.unscaledTime - namT > 4) { NamKkeut(); return false; } if (namB != null) { if (!namTex) namTex = new Texture2D(2, 2, TextureFormat.RGB24, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave }; namTex.LoadImage(namB); namTex.wrapMode = TextureWrapMode.Clamp; namB = null; Kki(namTex); } return true; }
    // 하는 쪽. 한 장이 10킬로바이트쯤이라 1초에 열두 번. 가까이 서 있는 애한테만. 나머지한테는 앉아 있다는 것만 1초에 한 번
    void NamBonae(bool kkeut = false) { if (!Jeonseon.Itda || !kkeut && (bonaeT -= Time.unscaledDeltaTime) > 0) return; bonaeT = .08f; void B(byte[] b, int to) => Jeonseon.Bonae(65, w => { w.Write(Jangso); w.Write(Beonho); w.Write(b.Length); w.Write(b); }, to); if (kkeut) { B(new byte[0], -1); return; } if ((olT -= .08f) <= 0) { olT = 1; B(new byte[1], -1); } byte[] d = null; foreach (var n in Iyagi.nam.Values) if (n.b && NamE(n.id) == null && (n.b.transform.position - transform.position).sqrMagnitude < 36) B(d ??= tex.EncodeToJPG(68), n.id); }
    // 어깨너머로 보는 자리. 앉은 애 머리를 비켜 선 쪽에서
    public void Eokkae(FollowCam c, Vector3 who) { float s = Vector3.Dot(who - At(0, -SeatY, 0), At(1, 0, 0) - At(0, 0, 0)) < 0 ? -1 : 1; var at = screen.bounds.center; var p = At(s * .30f, -.74f, 1.66f); c.shot = new Pose(p, Quaternion.LookRotation(at - transform.up * .03f - p)); c.shotFov = 42; c.shooting = true; }
}
#endif
