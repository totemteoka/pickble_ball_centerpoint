using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Trang xem trước kỹ năng và ô gợi ý kỹ năng cạnh bảng kết quả.
    public partial class Hud
    {
        Text shName, shWhat, shNeed, shBuyT; Image shIcon, shBuy;
        void BuildPreview()
        {
            var b = PageBox("supershow", "Preview", "supers"); CoinPill(b, new Vector2(324, 190)); var top = R("top", b, Mid, new Vector2(0, 190), new Vector2(400, 54)); Img(top, "round", new Color(0.02f, 0.08f, 0.14f, 0.88f)); top.SetAsFirstSibling(); Tall(top, 0, 385, 1, 450, 58); b.Find("Back").GetComponent<Image>().color = new Color(0.02f, 0.08f, 0.14f, 0.85f);
            for (int i = 0; i < 2; i++) { int k = i; Tall(Icon(b, i == 0 ? "<" : ">", new Vector2(i == 0 ? -170 : 170, 190), new Vector2(60, 46), null, Panel, () => Do(k == 0 ? "showprev" : "shownext"), 28), i == 0 ? -195 : 195, 385); }
            var box = R("info", b, Mid, new Vector2(-358, 52), new Vector2(216, 200)); Img(box, "round", new Color(0.02f, 0.08f, 0.14f, 0.85f));
            shIcon = Img(R("i", box, Mid, new Vector2(0, 68), Vector2.one * 46), "s_bolt", Gold); shName = Tx(box, "", 24, Gold, Mid, new Vector2(0, 28), new Vector2(200, 32), shadow: false); shWhat = Tx(box, "", 18, Color.white, Mid, new Vector2(0, -18), new Vector2(196, 56), shadow: false); Wrap(shWhat, 18); shNeed = Tx(box, "", 17, new Color(1, 1, 1, 0.8f), Mid, new Vector2(0, -72), new Vector2(196, 44), shadow: false); Wrap(shNeed, 17);
            Tall(box, 0, -318, 1, 460, 118); Tall(shIcon, -190, 20, 1.1f); Tall(shName, 30, 38); Tall(shWhat, 30, 4, 1, 370, 40); Tall(shNeed, 30, -36, 1, 370, 26);
            var y = Icon(b, "Buy", new Vector2(362, 80), new Vector2(208, 58), null, Gold, () => Do("showbuy"), 22); shBuy = y.GetComponent<Image>(); shBuyT = y.GetComponentInChildren<Text>(); Tall(y, 116, -412, 1, 226, 58); Tall(Icon(b, "Try it", new Vector2(362, 14), new Vector2(208, 58), null, Teal, () => Do("supertry"), 24), -116, -412, 1, 226, 58);
        }
        partial void BuildAds(); partial void BuildPacks(); partial void PackHint(int skill);
        public void ShowPreview(Progress p, int k)
        {
            PackHint(k); ShowSupers(p, at: k); var g = Supers.GearFor(k); shIcon.sprite = Sp(Supers.Info[k].icon); shName.text = Lang.T(Supers.Info[k].name); shWhat.text = Lang.T(Supers.Info[k].what);
            shNeed.text = string.Format(Lang.T("Level {0}"), Supers.LevelFor(k)) + (g.Length == 0 ? "" : " · " + Lang.T(g[0].name) + " + " + Lang.T(g[1].name)); shBuyT.text = skBuyT.text; shBuyT.color = skBuyT.color; shBuy.color = skBuy.color.a < 0.5f ? new Color(0.02f, 0.08f, 0.14f, 0.85f) : skBuy.color;
        }

        // ---------- Gợi ý sau trận ----------
        RectTransform offer; Image offerI; Text offerT; public int OfferAt { get; private set; } = -1;
        /// Ô nằm bên phải bảng kết quả khi cầm ngang, bên dưới khi cầm dọc; màn gần vuông không đủ chỗ thì ẩn.
        class OfferFit : MonoBehaviour { public RectTransform offer; public Hud hud; void LateUpdate() { var s = ((RectTransform)transform.parent).rect.size; float a = s.x / Mathf.Max(1, s.y); bool side = a > 1.32f, under = a < 0.68f; offer.gameObject.SetActive(hud.OfferAt >= 0 && (side || under)); offer.anchoredPosition = side ? new Vector2(332, 20) : new Vector2(0, -384); offer.sizeDelta = side ? new Vector2(226, 190) : new Vector2(400, 96); offer.GetChild(0).localPosition = side ? new Vector3(0, 48) : new Vector3(-150, 0); offer.GetChild(1).localPosition = side ? new Vector3(0, -18) : new Vector3(36, 20); offer.GetChild(2).localPosition = side ? new Vector3(0, -58) : new Vector3(36, -18); } }
        void BuildOffer(RectTransform card)
        {
            offer = R("offer", card, Mid, Vector2.zero, new Vector2(226, 190)); Img(offer, "round", new Color32(20, 110, 120, 245), true); offerI = Img(R("i", offer, Mid, Vector2.zero, Vector2.one * 64), "s_bolt", Gold);
            offerT = Tx(offer, "", 24, Color.white, Mid, Vector2.zero, new Vector2(206, 34), shadow: false); Tx(offer, "See it in action", 20, Gold, Mid, Vector2.zero, new Vector2(206, 28), shadow: false); offer.gameObject.AddComponent<Button>().onClick.AddListener(() => Do("peek")); var f = card.gameObject.AddComponent<OfferFit>(); f.offer = offer; f.hud = this; offer.gameObject.SetActive(false);
        }
        public void Offer(int k) { OfferAt = k; if (k < 0) return; offerI.sprite = Sp(Supers.Info[k].icon); offerT.text = Lang.T(Supers.Info[k].name); }
    }
}
