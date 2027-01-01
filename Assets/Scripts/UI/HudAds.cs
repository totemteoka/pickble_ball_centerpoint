#if PICKLE_ADS
using UnityEngine;
using UnityEngine.UI;

namespace Pickle.UI
{
    /// Các nút "xem video để nhận thưởng" và hàng mua gói bỏ quảng cáo. Nút nào cũng có hình tivi để biết trước là sẽ xem video.
    public partial class Hud
    {
        RectTransform adX2, adLend, adBoost, naRow; Text adX2T, adBoostT, naBuyT; Image naBuy; int adPay;
        RectTransform VideoBtn(Transform p, Vector2 at, Vector2 size, System.Action act, out Text t, int font = 20)
        {
            float i = Mathf.Min(38, size.y * 0.62f); var r = R("video", p, Mid, at, size); Img(r, "round", Plum, true); Img(R("i", r, new Vector2(0, 0.5f), new Vector2(10, 0), Vector2.one * i), "c_tv", Color.white);
            t = Tx(r, "", font, Color.white, Mid, new Vector2(i * 0.5f + 2, 0), new Vector2(size.x - i - 26, size.y - 6), shadow: false); r.gameObject.AddComponent<Button>().onClick.AddListener(() => act()); r.gameObject.SetActive(false); return r;
        }
        /// Ô nhân đôi xu nằm đối diện ô gợi ý kỹ năng: bên trái bảng khi cầm ngang, phía trên khi cầm dọc.
        class SideFit : MonoBehaviour { public RectTransform r; void LateUpdate() { var s = ((RectTransform)transform.parent).rect.size; float a = s.x / Mathf.Max(1, s.y); bool side = a > 1.32f; r.anchoredPosition = side ? new Vector2(-332, 20) : new Vector2(0, 364); } }
        partial void BuildAds()
        {
            var c = (RectTransform)resTitle.transform.parent; adX2 = VideoBtn(c, new Vector2(-332, 20), new Vector2(232, 76), () => Do("adcoins"), out adX2T, 22); c.gameObject.AddComponent<SideFit>().r = adX2;
            var sh = pages["supershow"].GetComponentInChildren<BoxFit>(true).transform; adLend = VideoBtn(sh, new Vector2(362, -118), new Vector2(208, 58), () => Do("adskill"), out var lt); Say(lt, "Use in next match"); Tall(adLend, 116, -226, 1, 226, 50); if (shPack) Tall(shPack, -116, -226, 1, 226, 50);
            var cb = pages["club"].GetComponentInChildren<BoxFit>(true).transform; adBoost = VideoBtn(cb, new Vector2(-10, -132), new Vector2(178, 40), () => Do("adclub"), out adBoostT, 18); Tall(adBoost, 156, -60, 0.86f); adBoost.SetSiblingIndex(clubFrame.GetSiblingIndex() + 1);
        }
        void Say(Text t, string s) { relabel.Add(() => t.text = Lang.T(s)); t.text = Lang.T(s); }
        static void On(RectTransform r, bool on) { if (r.gameObject.activeSelf != on) r.gameObject.SetActive(on); }
        public void AdCoins(int n) { On(adX2, n > 0); if (n > 0 && n != adPay || n > 0 && adX2T.text == "") adX2T.text = "+" + n + " " + Lang.T("more coins"); adPay = n; }
        public void AdSkill(bool on) => On(adLend, on);
        public void AdClub(bool on, int left) { On(adBoost, on); if (on) adBoostT.text = left > 0 ? "x2  ·  " + left / 60 + ":" + (left % 60).ToString("00") : Lang.T("Double coins"); }

#if PICKLE_PACKS
        partial void BuildNoAds(RectTransform b, RectTransform note, RectTransform back)
        {
            naRow = R("noads", b, Mid, new Vector2(-113, -164), new Vector2(700, 50)); Img(naRow, "round", new Color32(12, 44, 76, 245), true); Img(Fill("l", naRow), "round_line", new Color(1, 1, 1, 0.25f)); Tall(naRow, 0, -322, 1, 464, 74);
            var a = Tx(naRow, "Remove ads", 23, Gold, Mid, new Vector2(-248, 0), new Vector2(180, 34), TextAnchor.MiddleLeft, shadow: false); Tall(a, -78, 16, 1, 280, 30); var w = Tx(naRow, "No more pop-up ads. Reward videos stay optional.", 16, Pale, Mid, new Vector2(10, 0), new Vector2(330, 40), TextAnchor.MiddleLeft, shadow: false); Wrap(w, 16); Tall(w, -72, -14, 1, 292, 40);
            var y = Icon(naRow, "Buy", new Vector2(264, 0), new Vector2(156, 40), null, Gold, () => Do("packbuy:noads"), 21); naBuy = y.GetComponent<Image>(); naBuyT = y.GetComponentInChildren<Text>(); Tall(y, 154, 0, 1, 140, 48);
            note.anchoredPosition = new Vector2(0, -204); note.sizeDelta = new Vector2(920, 24); back.anchoredPosition = new Vector2(356, -164); Tall(note, 0, -384, 1, 450, 44); Tall(back, 0, -428, 1, 300, 44);
        }
        partial void NoAds(bool own, string price) { bool sell = !own && price != null; naBuy.color = own ? Teal : sell ? Gold : new Color(1, 1, 1, 0.25f); naBuyT.color = sell ? Ink : Color.white; naBuyT.text = sell ? price : Lang.T(own ? "Owned" : "Coming soon"); }
#endif
    }
}
#endif
