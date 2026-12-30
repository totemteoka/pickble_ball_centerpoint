using UnityEngine;
using UnityEngine.UI;

namespace Pickle.View
{
    /// Logo sân: khung hai lớp và một hình ở giữa. Dùng chung cho màn hình và biển trên cổng 3D.
    public class ClubLogo : MonoBehaviour
    {
        Image rim, back, mark;
        public static ClubLogo Create(Transform parent, Vector2 at, float size)
        {
            var g = new GameObject("logo", typeof(RectTransform)); var l = g.AddComponent<ClubLogo>(); var r = (RectTransform)g.transform; r.SetParent(parent, false); r.anchoredPosition = at; r.sizeDelta = Vector2.one * size;
            Image I(float k) { var q = new GameObject("i", typeof(RectTransform)).AddComponent<Image>(); var t = q.rectTransform; t.SetParent(r, false); t.anchorMin = Vector2.one * (0.5f - k / 2); t.anchorMax = Vector2.one * (0.5f + k / 2); t.offsetMin = t.offsetMax = Vector2.zero; q.raycastTarget = false; return q; }
            l.rim = I(1); l.back = I(0.87f); l.mark = I(0.52f); return l;
        }
        public void Set(int[] v) { rim.sprite = back.sprite = UI.Hud.Sp(Club.Shapes[v[0]]); mark.sprite = UI.Hud.Sp(Club.Symbols[v[1]]); back.color = MeshKit.Hex(Club.Colors[v[2]]); rim.color = mark.color = MeshKit.Hex(Club.Colors[v[3]]); }
    }

    /// Biển trên cổng mang tên và logo của bạn.
    public class ClubSign : MonoBehaviour
    {
        ClubLogo logo; Text title; Image board, edge;
        public static ClubSign Create(Transform parent)
        {
            var c = new GameObject("Sign", typeof(Canvas), typeof(CanvasScaler)); var s = c.AddComponent<ClubSign>(); c.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace; c.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 3; var r = (RectTransform)c.transform; r.SetParent(parent, false); r.sizeDelta = new Vector2(860, 200); r.localScale = Vector3.one * 0.01f; r.localPosition = new Vector3(0, 3.55f, -10.42f);
            Image B(string n, Vector2 size) { var i = new GameObject(n, typeof(RectTransform)).AddComponent<Image>(); i.transform.SetParent(r, false); i.rectTransform.sizeDelta = size; i.sprite = UI.Hud.Sp("round"); i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 0.6f; return i; }
            s.edge = B("edge", new Vector2(800, 172)); s.board = B("board", new Vector2(778, 150)); s.logo = ClubLogo.Create(r, new Vector2(-290, 6), 218);
            s.title = new GameObject("name", typeof(RectTransform)).AddComponent<Text>(); var t = s.title.rectTransform; t.SetParent(r, false); t.anchoredPosition = new Vector2(96, 0); t.sizeDelta = new Vector2(530, 130); s.title.font = Resources.Load<Font>("Fonts/PickleWide"); s.title.alignment = TextAnchor.MiddleCenter; s.title.resizeTextForBestFit = true; s.title.resizeTextMinSize = 20; s.title.resizeTextMaxSize = 84; s.title.color = Color.white; return s;
        }
        public void Set(Club c, string name, int style) { var (m, n) = Decor.Paint[2][style]; board.color = MeshKit.Hex(m); edge.color = MeshKit.Hex(n); logo.Set(c.logo); title.text = name; }
    }
}
