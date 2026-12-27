using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Tab을 누르면 뜨는 놀이 고르기. 고르면 그 놀이가 있는 데로 데려다줌. 장면이 새로 열리면 갈 자리에 주인공을 세우는 것도 여기
public class Menu : MonoBehaviour
{
    [System.Serializable] public class Item { public string name, place, scene, spot; public Sprite pic; }
    public Item[] items; public Talk talk; public Toucher boy; public FollowCam cam; public Transform[] spots; public AudioSource ear; public Sprite paper, key;
    static readonly Color Ink = new Color32(51, 34, 31, 255), Soft = new Color32(134, 92, 70, 255); RectTransform root, tip; CanvasGroup all, tipG; RectTransform[] card; Vector2[] spot; int at; Vector2 cur; float show; public bool open; bool armed;

    int Wide => items.Length <= 8 ? 4 : items.Length <= 15 ? 5 : items.Length <= 18 ? 6 : 7; int Rows => (items.Length + Wide - 1) / Wide; float Small => Mathf.Min(.87f, 1760f / (392 * Wide), 850f / (352 * Rows));      // 많아지면 한 줄에 더 넣고 작게
    void Awake()
    {
        var c = gameObject.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 20; var s = gameObject.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; root = (RectTransform)transform;
        tip = Box(root, paper, new Vector2(286, 62)); tip.anchorMin = tip.anchorMax = tip.pivot = new Vector2(1, 1); tip.anchoredPosition = new Vector2(-28, -26); tipG = tip.gameObject.AddComponent<CanvasGroup>(); var k = Box(tip, key, new Vector2(74, 42)); k.anchoredPosition = new Vector2(-92, 0); Word(k, "Tab", 23, Ink).rectTransform.anchoredPosition = new Vector2(0, 3); Word(tip, "놀이 고르기", 27, Ink).rectTransform.anchoredPosition = new Vector2(38, 0);
        var g = new GameObject("고르기", typeof(RectTransform)); g.transform.SetParent(root, false); var gr = (RectTransform)g.transform; gr.anchorMin = Vector2.zero; gr.anchorMax = Vector2.one; gr.offsetMin = gr.offsetMax = Vector2.zero; all = g.AddComponent<CanvasGroup>(); all.alpha = 0; var d = Box(gr, null, Vector2.zero); d.anchorMin = Vector2.zero; d.anchorMax = Vector2.one; d.offsetMin = d.offsetMax = Vector2.zero; d.GetComponent<Image>().color = new Color32(30, 20, 22, 170);
        var head = Word(gr, "놀이 고르기", 62, new Color32(255, 247, 226, 255)); head.rectTransform.anchoredPosition = new Vector2(0, Rows > 2 ? 474 : 392); card = new RectTransform[items.Length]; spot = new Vector2[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            var r = card[i] = Box(gr, paper, new Vector2(400, 372)); int rows = (items.Length + Wide - 1) / Wide, row = i / Wide, n = Mathf.Min(Wide, items.Length - row * Wide); float z = Rows > 2 ? Small : 1; spot[i] = new Vector2((i % Wide - (Rows > 2 ? Wide - 1 : n - 1) / 2f) * 392 * z, ((rows - 1) * 176 - row * 352) * z - (Rows > 2 ? 40 : 14)); r.anchoredPosition = spot[i]; var p = Box(r, items[i].pic, new Vector2(356, 232)); p.anchoredPosition = new Vector2(0, 48); p.GetComponent<Image>().type = Image.Type.Simple; Word(r, items[i].name, 38, Ink).rectTransform.anchoredPosition = new Vector2(0, -104); Word(r, items[i].place, 25, Soft).rectTransform.anchoredPosition = new Vector2(0, -148);
        }
    }
    RectTransform Box(Transform p, Sprite s, Vector2 size) { var i = new GameObject("칸").AddComponent<Image>(); i.transform.SetParent(p, false); i.sprite = s; if (s && s.border != Vector4.zero) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1.25f; } i.raycastTarget = false; i.rectTransform.sizeDelta = size; return i.rectTransform; }
    TextMeshProUGUI Word(Transform p, string s, float size, Color c) { var w = new GameObject("글").AddComponent<TextMeshProUGUI>(); w.transform.SetParent(p, false); w.font = talk.font; w.fontSize = size; w.color = c; w.text = s; w.raycastTarget = false; w.textWrappingMode = TextWrappingModes.NoWrap; w.alignment = TextAlignmentOptions.Center; w.rectTransform.sizeDelta = new Vector2(800, size * 1.6f); return w; }

    void Start()
    {
        if (Trip.at == "") return; foreach (var s in spots) if (s.name == Trip.at) { var cc = boy.GetComponent<CharacterController>(); cc.enabled = false; boy.transform.SetPositionAndRotation(s.position, s.rotation); cc.enabled = true; cam.yaw = s.eulerAngles.y; cam.Jump(); } Trip.at = "";
    }

    void Update()
    {
        float dt = Real.Dt; bool free = !boy.walk.busy && !Trip.Busy; tipG.alpha = Mathf.MoveTowards(tipG.alpha, free && !open && !Boot.Clean ? 1 : 0, dt * 5); show = Mathf.MoveTowards(show, open ? 1 : 0, dt * 6); all.alpha = show;
        if (!open) { if (free && Pad.Menu) { open = true; armed = false; boy.walk.busy = cam.still = cam.locked = true; cur = spot[at]; talk.Hint("마우스", "고르기", "왼쪽 단추", "가기", "Tab", "닫기"); Sfx.Play(ear, "rustle", .5f, 1.2f); } }
        else
        {
            var lim = new Vector2((Wide - 1) * 392 / 2f * (Rows > 2 ? Small : 1) + 60, Rows > 2 ? (Rows - 1) * 176 * Small + 24 : 200); cur += Pad.Aim(dt) * 2600 + Pad.Move * dt * 1500; cur = new Vector2(Mathf.Clamp(cur.x, -lim.x, lim.x), Mathf.Clamp(cur.y, -lim.y - 14, lim.y)); int w = Pad.Wheel, n = at; if (w != 0) { n = (at + w + items.Length) % items.Length; cur = spot[n]; } else for (int i = 0; i < spot.Length; i++) if ((spot[i] - cur).magnitude < (spot[n] - cur).magnitude - (Rows > 2 ? 12 : 24)) n = i; if (n != at) { at = n; Sfx.Play(ear, "fold", .3f, 1.3f); } if (!Pad.Hit) armed = true;
            if (armed && Pad.Hit || Pad.Use) { open = false; talk.Hint(); Sfx.Play(ear, "ting", .5f); var q = items[at]; Trip.To(q.scene, q.spot, q.name, talk.font); }
            else if (Pad.Menu || Pad.Back) { open = false; talk.Hint(); StartCoroutine(Free()); }
        }
        for (int i = 0; i < card.Length; i++) { float to = Small * (i == at ? 1.10f : .96f); card[i].localScale = Vector3.one * Mathf.Lerp(card[i].localScale.x, to, 1 - Mathf.Exp(-14 * dt)); card[i].localRotation = Quaternion.Euler(0, 0, i == at ? Mathf.Sin(Real.Now * 3) * .8f : i * 37 % 5 - 2); }
    }
    System.Collections.IEnumerator Free() { yield return null; boy.walk.busy = false; cam.still = cam.locked = false; }
}
